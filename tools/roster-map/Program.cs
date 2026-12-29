using System.Text.Json;
using War;

// Export the effective kits, including additions and conditional fourth slots.
// Never consult player saves. A trigger is one passive, even when it also has a trait label.
if(args.FirstOrDefault()=="trial"){ BalanceTrial.Run(int.Parse(args[1]),args.Length>2?int.Parse(args[2]):172901);return; }
if(args.FirstOrDefault()=="catalog"){ LiveCatalog.Export();return; }
var result = new List<object>();
foreach (int k in CollectionIndex.Families)
foreach (School school in Enum.GetValues<School>()) {
    var p = Profile.Start(173);
    var a = p.Recruit(k,school);
    var preview=p.PreviewInvestment(a,Investment.Awakening);
    var f=preview.Now;
    var t=f.Trait;
    var fourth=f.Fourth;
    var slots=Enumerable.Range(0,f.Slots).Select(i=>new {
        slot=i+1, name=f.Skill(i), type=i==3?fourth!.Kind.ToString():"Active",
        rule=i switch{1=>f.Second.ToString(),2=>f.Signature.ToString(),_=>f.Skill(i)},
        rest=i switch{0=>0,1=>2,2=>f.Signature.Rest(),_=>fourth!.Cooldown},
        basis=i==3&&fourth!.Kind!=Book.FourthKind.Active?"":f.StatLabel(i),
        effect=f.Describe(i), alternate=f.Alternate(i),
        bonus=i==2?f.Bonus:""
    }).ToArray();
    string[] Effects(Fighter actor)=>CollectionIndex.Effects.Skip(1).Where(e=>actor.MatchSlot(e)>=0).ToArray();
    result.Add(new {
        id=k, family=a.Family.Name, stars=a.Stars, element=school.ToString(), name=f.Name,
        role=f.Role,build=f.Build.ToString(),f.Job,slots,
        leader=t.Name,area=t.Activity, leaderStat=t.Stat, leaderPct=t.Percent, passive=t.Passive,
        upgrade=f.Gift.Slot+1, detail=f.Gift.Change, fallback=f.Gift.Change.EndsWith("also grants 15% attack bar."),
        before=Effects(preview.Was), after=Effects(f), original=a.Model, model=f.Model,
        gearBefore=preview.Was.Speed,gearAfter=f.Speed
    });
}
if(result.Count!=500)throw new InvalidOperationException("Review changes to family count");
Console.WriteLine(JsonSerializer.Serialize(result));
