using ScrollsAndSlots.Game.Core;

/// <summary>Transparent synthetic farm target: choose each core piece from 256 legal Rare rolls, no gems/grinds.</summary>
internal static class PlannedRuneBuild
{
    public static PlayerProfile Equip(PlayerProfile profile, GameContent content)
    {
        var replacements = new Dictionary<string,ItemInstance>();
        ulong seed=41001;
        foreach(var summon in profile.Summons)
        {
            bool attacker=summon.MemberId.StartsWith("gnome-",StringComparison.Ordinal);
            bool multi=summon.MemberId.StartsWith("gnome-female-mage",StringComparison.Ordinal);
            var oldItems=profile.EquipmentBySummon[summon.Id].Values.Distinct().Select(id=>profile.Inventory.Single(i=>i.Id==id));
            foreach(var old in oldItems)
            {
                if(!RuneEquipment.IsCore(old.Slot))continue;
                int number=RuneEquipment.RuneNumber(old.Slot);
                string set=number<=4 ? (attacker ? (multi?"onslaught":"fury") : "celerity") : "focus";
                StatKind preferred=old.Slot switch {
                    GearSlot.Feet=>StatKind.Speed,
                    GearSlot.Head=>attacker?StatKind.CritRate:StatKind.HitPointsPercent,
                    GearSlot.Shoulder=>attacker?StatKind.AttackPowerPercent:StatKind.HitPointsPercent,
                    GearSlot.Hands=>StatKind.AttackPower,GearSlot.Chest=>StatKind.Defense,_=>StatKind.HitPoints };
                double Score(ItemInstance item)
                {
                    if(item.MainStat.Kind!=preferred)return -1e9;
                    return item.Substats.Concat(item.Innate is {} innate?[innate]:Array.Empty<StatRoll>()).Sum(r=>r.Value*(r.Kind switch {
                        StatKind.Speed=>2,StatKind.Hit=>1.8,
                        StatKind.HitPointsPercent=>attacker?.9:1.5,StatKind.DefensePercent=>attacker?.6:1.2,
                        StatKind.CritRate=>attacker?1.4:.05,StatKind.CritDamage=>attacker?.9:.05,
                        StatKind.AttackPowerPercent=>attacker?1.4:.1,StatKind.HitPoints=>.005,
                        StatKind.Defense=>.06,StatKind.AttackPower=>attacker?.07:.01,_=>.1 }));
                }
                var candidates=Enumerable.Range(0,256).Select(_=>
                {
                    var item=GearSystems.AddRollProperties(ItemRoller.Roll(content.Items[old.DefinitionId],6,ItemQuality.Rare,seed++,content.GearRules),content,set);
                    return ItemUpgrader.UpgradeTo(item,12,content.GearRules);
                }).ToArray();
                replacements[old.Id]=candidates.OrderByDescending(Score).First() with {Id=old.Id,Locked=true};
            }
        }
        var result=profile with { Inventory=profile.Inventory.Select(i=>replacements.GetValueOrDefault(i.Id,i)).ToArray() };
        PlayerProfileRules.Validate(result,content);
        return result;
    }
}
