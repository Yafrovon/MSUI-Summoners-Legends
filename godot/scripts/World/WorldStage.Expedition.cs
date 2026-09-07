using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private string? _expeditionId;
    public void PresentExpedition(ActiveEncounter run, PlayerProfile profile, GameContent content, ActivityDefinition activity)
    {
        if (!IsReady || _region is null || (_expeditionId == run.Id && _enemies.Count > 0)) return;
        EndBattle();
        _expeditionId = run.Id;
        SetRoster(run.WorldBossRoster.Order(StringComparer.Ordinal).Select(id => ProfileActions.Unit(profile, content, id)).ToArray());
        ShowStage(1);
        _liveStage = 1;
        _liveWaves = [[new CombatUnitTemplate { Id = "world-boss", DisplayName = activity.BossName ?? activity.DisplayName,
            Element = Element.Water, Visual = activity.BossVisual, IsBoss = true }]];
        _liveSpells.Clear(); foreach (var presentation in content.SpellPresentation.Variants) _liveSpells[presentation.SkillId] = presentation;
        SpawnLiveWave(1);
        ShowBanner(activity.BossName ?? activity.DisplayName, 2);
        _camera?.LookAtFocus(GroundedStageFocus(1), 48, StageYawDegrees(1), 32);
    }

    public void PresentContribution(int index)
    {
        if (index < 0 || index >= _summons.Count || _enemies.Count == 0) return;
        Summon summon = _summons[index];
        if (_enemies[0] is not { } boss) return;
        SkillDefinition? skill = _roster[index].SkillKit?.Skills.FirstOrDefault(x => x.Slot == 1);
        SpellPresentationVariant? recipe = skill is null ? null : _liveSpells.GetValueOrDefault(skill.Id);
        if (skill is null) return;
        Choreograph([new CombatEvent(1, 1, _roster[index].Id, "world-boss", 0, 1, false, false, false,
            ActorOrder: index, TargetSide: 1, SkillId: skill.Id)], skill, recipe);
    }
}
