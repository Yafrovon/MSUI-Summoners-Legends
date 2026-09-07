using Godot;
using ScrollsAndSlots.Game.Core;
using System.Text.Json;
namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    public async Task AuditBuffs(GameContent content, string directory, bool aspectOnly)
    {
        if (_zone is { IsHome: true } home && CampaignPresentation.Scene(home, 1) is { } scene)
            if (!TravelTo(scene, GameApp.DefaultPacksRoot())) throw new InvalidOperationException("Buff QA scene unavailable.");
        var members = new[] { "warrior-fire", "dwarf-male-priest-light", "troll-male-hunter-earth" }
            .Select(id => content.Families.Values.SelectMany(f => f.Members).Single(m => m.Id == id)).ToArray();
        var team = members.Select((m, i) => new CombatUnitTemplate { Id = "buff-qa-" + i, DisplayName = m.DisplayName,
            Element = m.Element, Visual = m.Visual, Stats = m.Stats, SkillKit = content.Kit(m.SkillKitId) }).ToArray();
        EndBattle(); SetRoster(team); ShowStage(1); _liveStage = 1; FrameBattleCamera();
        for (int f = 0; f < 4; f++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
        var recipes = content.SpellPresentation.Variants.Where(r =>
        {
            var member = content.Families[r.FamilyId].Members.Single(m => m.Id == r.MemberId);
            var skill = content.Kit(member.SkillKitId).Skills.Single(s => s.Id == r.SkillId);
            return skill.Target.Scope is SkillTargetScope.Self or SkillTargetScope.SingleAlly or SkillTargetScope.AllAllies;
        }).Where(r => !aspectOnly || r.SkillId == "skill-troll-male-hunter-earth-3")
          .GroupBy(r => r.SourceSpellId + "/" + string.Join(';', r.PhaseSources.OrderBy(p => p.Key).Select(p => p.Key + "=" + p.Value)))
          .Select(g => g.FirstOrDefault(r => r.Element == Element.Earth) ?? g.First()).ToArray();
        var reports = new List<object>(); _liveSpeed = 1;
        foreach (var recipe in recipes)
        {
            var captures = new List<string>();
            float minFacing = 1, minUp = 1, minSourceFacing = 1, maxSocketError = 0; int billboardSamples = 0, socketSamples = 0;
            bool finite = true;
            foreach (float yawOffset in new[] { 0f, 65f })
            {
                _scheduled.Clear();
                foreach (Node child in _effectRoot!.GetChildren()) child.Free();
                _camera!.LookAtFocus(GroundedStageFocus(1), 13.5f, StageYawDegrees(1) + 30 + yawOffset, 32);
                for (int target = 0; target < _summons.Count; target++)
                {
                    var recipient = _summons[target];
                    foreach (string phase in new[] { "cast", "impact", "aura" })
                        EmitRecipientSpell(recipient, recipe, phase, false);
                }
                double elapsed = 0; int frame = 0;
                foreach (double at in new[] { .06, .17, .4, .7 })
                {
                    while (elapsed < at) { await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); elapsed += GetProcessDeltaTime(); }
                    await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                    foreach (var motion in PackGltf.FindNodes<SpellSourceMotion>(_effectRoot))
                    foreach (var alignment in motion.BillboardAlignment())
                    {
                        finite &= float.IsFinite(alignment.X) && float.IsFinite(alignment.Y);
                        minFacing = Math.Min(minFacing, alignment.X); minUp = Math.Min(minUp, alignment.Y); billboardSamples++;
                    }
                    foreach (var follower in PackGltf.FindNodes<SpellSocketFollower>(_effectRoot))
                    {
                        if (follower.Socket is null) continue;
                        maxSocketError = Math.Max(maxSocketError, follower.GlobalPosition.DistanceTo(follower.Socket.GlobalTransform * follower.SocketOffset));
                        Vector3 viewer = _camera!.GlobalPosition - follower.GlobalPosition; viewer.Y = 0;
                        if (viewer.LengthSquared() > .001f)
                            minSourceFacing = Math.Min(minSourceFacing, follower.GlobalBasis.X.Normalized().Dot(viewer.Normalized()));
                        socketSamples++;
                    }
                    string path = Path.Combine(directory, recipe.SourceSpellId + "-" + (int)yawOffset + "-" + frame++ + ".jpg");
                    using var image = GetViewport().GetTexture().GetImage(); image.SaveJpg(path, .85f); captures.Add(path);
                }
            }
            reports.Add(new { recipe.SkillId, recipe.SourceSpellId, captures, billboardSamples, socketSamples, minFacing, minUp, minSourceFacing, maxSocketError,
                passed = finite && minFacing > .995f && minUp > .995f && minSourceFacing > .995f && maxSocketError < .01f });
            File.WriteAllText(Path.Combine(directory, "audit.json"), JsonSerializer.Serialize(reports));
            GD.Print($"Buff audit {reports.Count}/{recipes.Length}: {recipe.SourceSpellId}");
        }
        _scheduled.Clear(); foreach (Node child in _effectRoot!.GetChildren()) child.Free();
    }
}


