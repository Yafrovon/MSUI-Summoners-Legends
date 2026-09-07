namespace ScrollsAndSlots.Game.Core;

public sealed record DungeonGuidePage(string Mechanics, string Strategy, IReadOnlyList<string> StarterMembers);

/// <summary>Player guidance shares the live floor contract and member catalogue.</summary>
public static class DungeonGuide
{
    public static readonly IReadOnlyList<string> StarterExpansion = ["warrior-fire", "dwarf-male-priest-light", "troll-male-hunter-earth", "gnome-female-mage-water", "tauren-male-shaman-water"];
    public static readonly IReadOnlyList<string> MultiHit = ["gnome-female-mage-water", "gnome-female-mage-fire", "gnome-female-mage-dark", "dwarf-male-priest-light", "dwarf-female-priest-water"];
    public static DungeonGuidePage For(GameContent content, ActivityDefinition activity, int floorNumber)
    {
        var floor = content.DungeonEncounters.Floors.SingleOrDefault(f => f.ActivityId == activity.Id && f.Floor == floorNumber);
        if (floor is null)
            return new("Raid: three parties, with the first two members of each party on the frontline. Boss phases punish weak sustain.",
                "Use durable frontline units, attack break, defense break, team recovery and cleanse in each party. Helpers are ordinary combatants and can lose. Review the raid's frontline and phase skills before raising the floor.", StarterExpansion);
        var boss = floor.Waves[^1].Single(f => f.Role == DungeonRole.Boss);
        var b = floor.Boss;
        boss = boss with { Stats = DungeonEncounters.EffectiveStats(content,activity,floorNumber,boss) };
        string mechanics = $"Floor {floorNumber}: HP {boss.Stats.MaxHealth:N0} · ATK {boss.Stats.Attack:N0} · DEF {boss.Stats.Defense:N0} · SPD {boss.Stats.Speed}\n" +
            $"RES {boss.Stats.Resistance}% · ordinary-effect ACC target {Math.Max(0, boss.Stats.Resistance - content.CombatRules.MinimumResistancePercent)}% (minimum resist chance remains).\n\n";
        string strategy;
        IReadOnlyList<string> team = StarterExpansion;
        switch (b.Kind)
        {
            case BossKind.Giant:
                mechanics += $"Area attacks and a retaliation every {b.CounterHits} received hits. Multi-hit attacks advance the counter on every hit.";
                strategy = "Maintain attack break on the boss and defense break on your target. Strip its attack buff, keep the party healthy before retaliation, and use defense/tempo support. Boss focus often avoids long crystal cycles; remove a dangerous crystal when survival requires it. Three multi-hit mages are a poor default here.";
                break;
            case BossKind.Dragon:
                mechanics += $"Damage increases by {b.DamagePerDebuffPercent}% per harmful effect on the victim. Below {b.RageHealthPercent}% HP, attack rises by {b.RageAttackPercent}%. Killing a crystal triggers retaliation.";
                strategy = "Cleanse DOTs before the boss acts. Strip its immunity, maintain breaks, and save recovery for the low-health phase. Support focus trades cleaner boss turns for crystal-death retaliation; stabilize the party before killing one.";
                break;
            case BossKind.Lich:
                mechanics += $"A {b.BarrierHits}-hit barrier protects the boss. Speed is capped at {b.SpeedCap}; attack-bar manipulation is disabled. The boss steals an ally, destroys maximum HP and can revive.";
                strategy = "Use many hits per rotation to remove the barrier before breaks and damage. Bring recovery and a way to recover the stolen ally; defeat that ally without losing the rest of your party. Speed beyond the cap cannot solve this fight. Develop the starter expansion on lower floors, then recruit the multi-hit alternatives.";
                team = MultiHit;
                break;
            default:
                mechanics += "Keeper damage grows as allies die; keeper kills can grant another turn. Protect the cleanser and avoid a chain of deaths.";
                strategy = "Bring attack/defense break, team recovery and cleanse. Handle the crystals below when they prevent progress. Farm a lower floor if the party cannot recover between keeper turns.";
                break;
        }
        foreach (var crystal in floor.Waves[^1].Where(f => f.Role != DungeonRole.Boss))
            mechanics += "\n\n" + (crystal.Role switch
            {
                DungeonRole.AttackCrystal => "Attack crystal: buffs the boss. Remove the buff or defeat the crystal.",
                DungeonRole.DefenseCrystal => "Defense crystal: breaks party defense. Cleanse before area damage.",
                DungeonRole.PoisonCrystal => "Poison crystal: applies DOTs. Cleanse or remove the crystal.",
                DungeonRole.ImmunityCrystal => "Immunity crystal: cleanses/protects the boss. Strip immunity before debuffs.",
                DungeonRole.BombCrystal => $"Bomb crystal: delayed bombs deal {b.CrystalBombDamage:N0} damage. Cleanse before detonation.",
                DungeonRole.ShockCrystal => "Shock crystal: stuns. Keep your cleanser available.",
                DungeonRole.HealBlockCrystal => "Healing-denial crystal: blocks healing. Cleanse before recovery.",
                DungeonRole.HealingCrystal => "Healing crystal: restores the boss. Remove it when boss damage cannot outrun healing.",
                DungeonRole.InvincibleCrystal => "Invincibility crystal: protects the boss. Strip or defeat the crystal.",
                DungeonRole.WardCrystal => "Ward crystal: increases defense. Strip and apply defense break.",
                DungeonRole.LifeCrystal => $"Life crystal: deals {b.CrystalLifePercent}% of target maximum HP. HP alone cannot counter it.",
                DungeonRole.AssaultCrystal => "Assault crystal: attacks the weakest ally. Stabilize low-health members.",
                _ => "Support enemy: inspect its skills and remove it if it disrupts the party."
            });
        return new(mechanics, strategy, team);
    }
}
