using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private string? _inspectedBattleSkill;
    private string? _skillBarActor;
    private string? _armedBattleSkill;

    private void BuildBattleSkills(ActiveEncounter run, BattleSession session, IReadOnlyList<BattleChoice> choices)
    {
        if (_chosenSkill is not { } current || !PrivateLocalTurn(current.ActorId)) return;
        if (_skillBarActor != current.ActorId) { _skillBarActor = current.ActorId; _inspectedBattleSkill = null; }
        string ownedId = run.Coop is { } privateRun ? CooperativeRaids.LocalOwnedId(privateRun, current.ActorId) : current.ActorId;
        OwnedSummon owned = _profile.Summons.Single(x => x.Id == ownedId);
        SkillKit kit = SummonTraining.Kit(_content, owned);
        BattleUnitView actor = session.Units.Single(x => x.Id == current.ActorId);
        int index = 0;
        foreach (SkillDefinition skill in kit.Skills)
        {
            BattleChoice? choice = choices.FirstOrDefault(x => x.SkillId == skill.Id);
            int cooldown = actor.Cooldowns.GetValueOrDefault(skill.Id);
            bool available = choice is not null && !_autoEncounter && !_encounterVisualBusy && !_coopPending;
            var button = new Button
            {
                Name = "BattleSkill" + skill.Slot,
                Position = new Vector2((_leftHandedBattleControls ? 32 : 1248 - kit.Skills.Count * 74) + index * 74, 628), Size = new Vector2(64, 64),
                TooltipText = skill.DisplayName, FocusMode = FocusModeEnum.All,
                Icon = _spellIcons?.Get(_content.Presentation(owned.MemberId, skill.Id)),
                ExpandIcon = true, IconAlignment = HorizontalAlignment.Center,
            };
            // An unavailable skill remains inspectable; only a valid BattleChoice can select it.
            foreach (string state in new[] { "normal", "hover", "pressed", "focus" })
                button.AddThemeStyleboxOverride(state, new StyleBoxFlat
                {
                    BgColor = new Color("#12100e"), BorderColor = state == "hover" || state == "focus" || current.SkillId == skill.Id ? Gold : new Color("#746d62"),
                    BorderWidthLeft = 2, BorderWidthRight = 2, BorderWidthTop = 2, BorderWidthBottom = 2,
                    ContentMarginLeft = 4, ContentMarginRight = 4, ContentMarginTop = 4, ContentMarginBottom = 4,
                });
            if (_frameXmlUi is not null)
                foreach (string state in new[] { "normal", "hover", "pressed", "focus" })
                    button.AddThemeStyleboxOverride(state, new StyleBoxTexture
                    {
                        Texture = _frameXmlUi.ActionSlot, TextureMarginLeft = 5, TextureMarginRight = 5, TextureMarginTop = 5, TextureMarginBottom = 5,
                        ContentMarginLeft = 5, ContentMarginRight = 5, ContentMarginTop = 5, ContentMarginBottom = 5,
                        ModulateColor = current.SkillId == skill.Id ? new Color(1.6f, 1.25f, .6f) : state is "hover" or "focus" ? new Color(1.6f, 1.6f, 1.6f) : Colors.White,
                    });
            Color iconColor = cooldown > 0 ? new Color(.25f, .25f, .25f) : available ? Colors.White : new Color(.55f, .55f, .55f);
            foreach (string state in new[] { "normal", "hover", "pressed", "focus" }) button.AddThemeColorOverride("icon_" + state + "_color", iconColor);
            button.Pressed += () =>
            {
                _inspectedBattleSkill = _inspectedBattleSkill == skill.Id ? null : skill.Id;
                if (available) _armedBattleSkill = skill.Id;
                if (available) _chosenSkill = choice;
                ShowView(GameView.Battle);
            };
            AddOverlay(button);
            if (cooldown > 0)
            {
                Label counter = AddLabel(cooldown.ToString(), new Rect2(button.Position, button.Size), 32, Colors.White, bold: true, align: HorizontalAlignment.Center);
                counter.AddThemeColorOverride("font_outline_color", Colors.Black); counter.AddThemeConstantOverride("outline_size", 6);
            }
            index++;
        }

        if (kit.Skills.FirstOrDefault(x => x.Id == _inspectedBattleSkill) is not { } inspected) return;
        int remaining = actor.Cooldowns.GetValueOrDefault(inspected.Id);
        float panelX = _leftHandedBattleControls ? 26 : 824;
        AddPanel(new Rect2(panelX, 363, 430, 252), new Color("#100e0df5"), Gold, 1, 8);
        AddLabel(inspected.DisplayName, new Rect2(panelX+21, 380, 340, 32), 22, Gold);
        AddButton("X", new Rect2(panelX+377, 380, 30, 30), () => { _inspectedBattleSkill = null; ShowView(GameView.Battle); });
        var description = new RichTextLabel
        {
            Position = new Vector2(panelX+21, 421), Size = new Vector2(386, 142),
            Text = BattleSkillDescription(inspected), ScrollActive = true,
        };
        description.AddThemeFontSizeOverride("normal_font_size", 16);
        description.AddThemeColorOverride("default_color", Parchment);
        AddOverlay(description);
        string hint = inspected.IsPassive ? "Passive · activates automatically" : remaining > 0 ? $"Ready in {remaining} turn{(remaining == 1 ? "" : "s")}" :
            _autoEncounter ? "Pause auto to choose a target" : _encounterVisualBusy ? "Action in progress…" :
            choices.Any(x => x.SkillId == inspected.Id) ? "Choose a highlighted target" : "No valid target";
        AddLabel(hint, new Rect2(panelX+21, 573, 386, 24), 14, Gold);
    }

    private string BattleSkillDescription(SkillDefinition skill)
    {
        string target = skill.Target.Scope switch
        {
            SkillTargetScope.SingleEnemy => "one enemy", SkillTargetScope.AllEnemies => "all enemies",
            SkillTargetScope.RandomEnemy => "random enemies", SkillTargetScope.Self => "yourself",
            SkillTargetScope.SingleAlly => "one ally", SkillTargetScope.AllAllies => "all allies", _ => "random allies",
        };
        var lines = new List<string>();
        if (skill.Damage is { } damage)
        {
            string scaling = damage.Stat switch { DamageStat.MaxHealth => "maximum HP", DamageStat.Defense => "defense", DamageStat.Speed => "speed", _ => "attack" };
            lines.Add($"Attack {target}{(skill.HitCount > 1 ? $" {skill.HitCount} times" : "")}. Damage scales with {scaling}.");
            if (damage.TargetMaxHealthPercent > 0) lines.Add("Damage also increases with the target's maximum HP.");
            if (damage.SpeedDivisor > 0) lines.Add("Damage increases further with speed.");
        }
        foreach (EffectApplication application in skill.Effects)
        {
            EffectDefinition effect = _content.Effect(application.EffectId);
            int turns = application.DurationTurns ?? effect.DefaultDurationTurns;
            double? magnitude = application.Magnitude ?? effect.Magnitude;
            if (application.RecoveryBonusPercent > 0) magnitude *= 1 + application.RecoveryBonusPercent / 100.0;
            string recipient = application.ApplyTo switch { EffectApplyTo.Self => "yourself", EffectApplyTo.CasterTeam => "all allies", EffectApplyTo.EnemyTeam => "all enemies", _ => target };
            lines.Add($"{application.ChancePercent}% chance: {effect.DisplayName} on {recipient}{(turns > 0 ? $" for {turns} turn{(turns == 1 ? "" : "s")}" : "")}{(magnitude is > 0 ? $" ({magnitude:0.##}{(effect.MagnitudeUnit.ToString().Contains("Percent") ? "%" : "")})" : "")}. {effect.Description.Replace("the authored percentage of the recipient maximum health", "a percentage of the target's maximum HP").Replace("the authored amount of attack bar", "attack bar")}");
        }
        if (skill.FinalHitAllEnemies) lines.Add("The final hit strikes all enemies.");
        if (skill.DrainDamagePercent > 0) lines.Add($"Recover HP equal to {skill.DrainDamagePercent}% of damage dealt.");
        if (skill.IsPassive) lines.Add("Activates " + (skill.PassiveTrigger switch
        {
            PassiveTrigger.BattleStart => "at the start of battle.", PassiveTrigger.TurnStart => "at the start of your turn.",
            PassiveTrigger.AfterAttack => "after attacking.", PassiveTrigger.AfterBeingHit => "after being hit.", _ => "on death.",
        }));
        if (skill.CooldownTurns > 0) lines.Add($"Cooldown: {skill.CooldownTurns} turns.");
        return string.Join("\n\n", lines);
    }
}
