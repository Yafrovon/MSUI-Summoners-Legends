using System.Text.Json;
using ScrollsAndSlots.Game.Core;
internal static class RuneBalanceProbe
{
    public static int Run(string root,string output)
    {
        var c=GameContentLoader.Load(root);
        string[][] rosters=[
            ["night-elf-male-druid-earth","dwarf-male-priest-light","gnome-female-mage-water","tauren-male-shaman-water","troll-male-hunter-earth"],
            ["night-elf-male-druid-earth","dwarf-male-priest-light","gnome-male-mage-water","tauren-male-shaman-water","troll-male-hunter-earth"],
            ["gnome-female-mage-water","gnome-female-mage-fire","gnome-female-mage-dark","dwarf-male-priest-light","dwarf-female-priest-water"],
            ["warrior-fire","dwarf-male-priest-light","troll-male-hunter-earth","gnome-female-mage-water","tauren-male-shaman-water"]
        ];
        var rows=new List<object>();
        foreach(var (roster,index) in rosters.Select((r,i)=>(r,i+1)))
        {
            var summons=roster.Select((id,i)=>OwnedSummonRules.Create(c,id,"u"+i) with { CurrentGrade=6,Level=60,Awakened=true,
                SkillLevels=c.Kit(OwnedSummonRules.Definition(c,id).Member.SkillKitId).Skills.ToDictionary(x=>x.Id,x=>1+c.Training.Skills.GetValueOrDefault(x.Id,[]).Count) }).ToArray();
            var p=new PlayerProfile { ProfileId="balance-probe",Summons=summons,Team=summons.Select(x=>x.Id).ToArray() };
            p=PlannedRuneBuild.Equip(AuthoredPartyGear.Equip(p,c,6,12,77621,true),c);
            foreach(double scale in new[]{1d,.85,.7})
            foreach(var a in c.Activities.Activities.Where(x=>x.Kind==ActivityKind.Dungeon))
            foreach(var priority in new[]{AutoTargetPriority.Boss,AutoTargetPriority.Support})
            {
                int wins=0,turns=0;
                for(ulong seed=1;seed<=20;seed++)
                {
                    var run=new ActiveEncounter { Id="probe",ActivityId=a.Id,Floor=10,Seed=seed,ContentFingerprint=c.Fingerprint,ProfileFingerprint="probe" };
                    var original=DungeonEncounters.Create(p,c,run,a);
                    var waves=original.EnemyWaveTemplates.Select(w=>(IReadOnlyList<CombatUnitTemplate>)w.Select(u=>u with {
                        Stats=u.Stats with { MaxHealth=(int)Math.Round(u.Stats.MaxHealth*scale),Attack=(int)Math.Round(u.Stats.Attack*scale) } }).ToArray()).ToArray();
                    var session=new BattleSession(original.PlayerTemplates,waves,c.Effects,c.CombatRules,seed);
                    var result=session.RunAuto(priority);wins+=result.Victory?1:0;turns+=result.Turns;
                }
                rows.Add(new {party=index,roster,scale,activity=a.Id,priority=priority.ToString(),wins,trials=20,averageTurns=turns/20d});
                Console.WriteLine($"Party {index} {a.Id} {priority} scale {scale}: {wins}/20");
                File.WriteAllText(output,JsonSerializer.Serialize(new { c.Fingerprint, note="Isolated diagnostic. Scale changes enemy HP/ATK only in memory; source content unchanged.", rows },new JsonSerializerOptions{WriteIndented=true}));
            }
        }
        return 0;
    }
}
