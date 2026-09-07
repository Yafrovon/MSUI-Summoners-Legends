using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    // Called only by the opt-in, isolated-profile live QA adapter. Uses the same
    // choreography as real combat; synthetic events do not mutate a profile.
    public async Task<object> AuditPresentation(GameContent content, string skillId, string capture, int speed, string? weaponId = null, IReadOnlyList<string>? gear = null, AppearanceReference? appearance = null)
    {
        var recipe = content.SpellPresentation.Variants.Single(x => x.SkillId == skillId);
        var family = content.Families[recipe.FamilyId];
        var member = family.Members.Single(x => x.Id == recipe.MemberId);
        var kit = content.Kit(member.SkillKitId);
        var skill = kit.Skills.Single(x => x.Id == skillId);
        weaponId ??= family.StartingWeaponId;
        var unit = new CombatUnitTemplate { Id = "qa-actor", DisplayName = member.DisplayName,
            Element = member.Element, Visual = appearance is null ? member.Visual : member.Visual! with { Appearance = appearance }, Stats = member.Stats, SkillKit = kit, GearVisualIds = gear ?? (weaponId is null ? [] : [content.Items[weaponId].Id]) };
        return await AuditAction(content, unit, skill, recipe, capture, speed, false);
    }

    public async Task<IReadOnlyList<object>> AuditBossPresentations(GameContent content, string directory, int speed)
    {
        var results = new List<object>();
        var cases = new List<(SkillKit Kit, VisualReference? Visual)>();
        foreach (var binding in content.DungeonEncounters.Kits)
        {
            var floor = content.DungeonEncounters.Floors.First(x => x.Boss.Kind == binding.Key);
            var fallbackId = floor.Waves[^1].Single(x => x.Role == DungeonRole.Boss).MemberId;
            var fallback = content.Families.Values.SelectMany(x => x.Members).Single(x => x.Id == fallbackId).Visual;
            cases.Add((binding.Value, content.Activities.Activities.Single(x => x.Id == floor.ActivityId).BossVisual ?? fallback));
        }
        cases.Add((content.Raids.Kit with { Skills = [..content.Raids.Kit.Skills, content.Raids.Roar, content.Raids.Transition] },
            content.Activities.Activities.First(x => x.Kind == ActivityKind.Raid).BossVisual));
        foreach (var (kit, visual) in cases)
        foreach (var skill in kit.Skills)
        {
            var unit = new CombatUnitTemplate { Id = "qa-boss", DisplayName = kit.DisplayName, Element = Element.Fire,
                Visual = visual, SkillKit = kit, IsBoss = true };
            var recipe = content.SpellPresentation.Variants.First(x => x.Element == unit.Element) with
            { SkillId = skill.Id, SourceSpellId = skill.SourceSpellId, Action = BattleActionPresentation.For(skill), PhaseSources = new Dictionary<string, int>() };
            results.Add(await AuditAction(content, unit, skill, recipe, Path.Combine(directory, skill.Id + ".png"), speed, true));
        }
        return results;
    }

    private async Task<object> AuditAction(GameContent content, CombatUnitTemplate unit, SkillDefinition skill,
        SpellPresentationVariant recipe, string capture, int speed, bool boss)
    {
        // Introductory stages deliberately live outside the home region. The preview must
        // select the same terrain slice as a real encounter before interpreting its anchors.
        if (_zone is { IsHome: true } homeZone && CampaignPresentation.Scene(homeZone, 1) is { } scene && scene.Id != homeZone.Id)
            if (!TravelTo(scene, GameApp.DefaultPacksRoot())) throw new InvalidOperationException("Cannot load presentation QA scene.");
        string skillId = skill.Id;
        var player = boss ? content.StarterTeam[0] : unit;
        EndBattle(); SetRoster([player, player with { Id = "qa-ally" }]); ShowStage(1);
        _liveStage = 1; _liveSpeed = speed; _liveId = "presentation-qa";
        foreach(var summon in _summons) { summon.Character?.SetCombatReady(true);summon.Character?.Play("Stand"); }
        _liveWaves = boss ? [[unit]] : [[unit with { Id = "qa-target" }, unit with { Id = "qa-target-2" }]];
        SpawnLiveWave(1); FrameBattleCamera();
        if (_banner is not null) _banner.Visible = false;
        _liveTemplates.Clear(); _liveTemplates[unit.Id] = unit;
        _liveSpells.Clear(); _liveSpells[skillId] = recipe;
        _liveSnapshot = [];
        foreach (var actor in _summons) actor.Target = null;
        for (int i = 0; i < 3; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Combatant body = boss ? _enemies[0]! : _summons[0]; Vector3 home = body.Body.Position; Vector3 facing = body.Body.Rotation;
        bool ally = skill.Target.Scope is SkillTargetScope.Self or SkillTargetScope.SingleAlly or SkillTargetScope.AllAllies;
        bool all = skill.Target.Scope is SkillTargetScope.AllAllies or SkillTargetScope.AllEnemies;
        var events = new List<CombatEvent>();
        for (int hit = 0; hit < Math.Max(1, skill.HitCount); hit++)
        for (int target = 0; target < (all ? 2 : 1); target++)
            events.Add(new CombatEvent(1, 1, unit.Id, "qa-target", skill.Damage is null ? 0 : ally ? -10 : 10, 100,
                false, false, false, ActorSide: boss ? 1 : 0, TargetSide: ally ? (boss ? 1 : 0) : (boss ? 0 : 1), TargetOrder: skill.Target.Scope == SkillTargetScope.SingleAlly ? 1 : target, SkillId: skill.Id));
        double duration = PlayLiveAction(events.ToArray()); _liveRemaining = duration;
        var held = body.Character is null ? [] : PackGltf.FindNodes<Node3D>(body.Character.Root).Where(x => x.HasMeta("gear_slot")).ToArray();
        int heldVisibleMinimum = held.Count(x => x.Visible);
        Vector3 gestureHome=body.Character?.Root.Position??Vector3.Zero;float gestureMoved=0;
        float moved = 0; int visualPeak = 0, particlePeak = 0; var clips = new HashSet<string>();
        var frameTimes = new List<double>(); double elapsed = 0; bool captured = false, releaseCaptured = false, sideCaptured = false; int pixelColors = 0;
        ulong before = Time.GetTicksUsec();
        while (elapsed < duration + .25 || _liveRemaining > 0)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            ulong now = Time.GetTicksUsec(); double dt = (now - before) / 1000000.0; before = now;
            elapsed += GetProcessDeltaTime(); frameTimes.Add(dt * 1000);
            if (_liveId != "presentation-qa" || elapsed > duration + 8)
                throw new InvalidOperationException("Presentation audit was interrupted or did not settle.");
            moved = Math.Max(moved, body.Body.Position.DistanceTo(home));
            if(body.Character is { } gestureRig)gestureMoved=Math.Max(gestureMoved,gestureRig.Root.Position.DistanceTo(gestureHome));
            heldVisibleMinimum = Math.Min(heldVisibleMinimum, held.Count(x => x.Visible));
            if (body.Character?.Current is { } clip) clips.Add(clip);
            int visual = _effectRoot is null ? 0 : PackGltf.FindNodes<MeshInstance3D>(_effectRoot).Count(x => !x.HasMeta("presentation_shadow"));
            int particles = _effectRoot is null ? 0 : PackGltf.FindNodes<CpuParticles3D>(_effectRoot).Count();
            visualPeak = Math.Max(visualPeak, visual); particlePeak = Math.Max(particlePeak, particles);
            if (!releaseCaptured && elapsed > duration * .25)
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using Image releaseImage = GetViewport().GetTexture().GetImage();
                releaseImage.SaveJpg(Path.ChangeExtension(capture, "release.jpg"), .82f); releaseCaptured = true;
            }
            if (!sideCaptured && elapsed > duration * .68 && _camera is not null)
            {
                _camera.LookAtFocus(_camera.Focus, _camera.Distance, Mathf.RadToDeg(_camera.Yaw) + 60, Mathf.RadToDeg(_camera.Pitch));
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using Image sideImage = GetViewport().GetTexture().GetImage();
                sideImage.SaveJpg(Path.ChangeExtension(capture, "side.jpg"), .82f); sideCaptured = true;
            }
            if (!captured && elapsed > duration * .45 && visual + particles > 0)
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using Image image = GetViewport().GetTexture().GetImage(); image.SavePng(capture); pixelColors = CaptureColors(image); captured = true;
            }
        }
        if (!captured)
        {
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using Image image = GetViewport().GetTexture().GetImage(); image.SavePng(capture); pixelColors = CaptureColors(image);
        }
        bool melee = recipe.Action.Style is "melee" or "sweep" && !ally;
        float returnError = body.Body.Position.DistanceTo(home), facingError = body.Body.Rotation.DistanceTo(facing);
        string chosen = ActionAnimation(body, recipe.Action);
        return new { skillId, member = recipe.MemberId, sourceSpellId = skill.SourceSpellId, element = unit.Element.ToString(),
            style = recipe.Action.Style, chosen, available = body.Character?.Animations, clips = clips.ToArray(),
            duration, elapsed, speed, releaseCaptured, sideCaptured, moved, gestureMoved, returnError, facingError, visualPeak, particlePeak, pixelColors, capture,
            weapons = unit.GearVisualIds, appearance = unit.Visual?.Appearance, camera = BattleCameraName, heldCount = held.Length, heldVisibleMinimum, heldRestored = held.All(x => x.Visible),
            passed = pixelColors > 64 && body.Character is not null && clips.Contains(chosen) && (!melee || moved > .5f) &&
                (chosen != "Stand" || gestureMoved > .1f) && returnError < .05f && facingError < .05f && visualPeak + particlePeak > 0 &&
                (unit.GearVisualIds.Count == 0 || held.Length > 0) && held.All(x => x.Visible),
            averageMs = frameTimes.Average(), worstMs = frameTimes.Max() };
    }
    private static int CaptureColors(Image image)
    {
        image.Convert(Image.Format.Rgba8);byte[] pixels=image.GetData();var colors=new HashSet<int>();
        int step=Math.Max(4,(pixels.Length/4096)&~3);
        for(int i=0;i+3<pixels.Length;i+=step)colors.Add(pixels[i]<<16|pixels[i+1]<<8|pixels[i+2]);
        return colors.Count;
    }

}
