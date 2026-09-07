using System.Text.Json;
using ScrollsAndSlots.Game.Core;

// Calibrated action durations; movement still varies with the combatants and formation.
internal sealed class PresentationTiming
{
    private readonly Dictionary<string,SkillDefinition> _skills;
    private readonly Dictionary<string,BattleActionPresentation> _actions;
    private readonly Dictionary<string,double> _seconds=[];
    public int CalibratedSkills=>_seconds.Count;
    public PresentationTiming(GameContent content,string root)
    {
        _skills=content.SkillKits.Values.Concat(content.DungeonEncounters.Kits.Values).SelectMany(x=>x.Skills).GroupBy(x=>x.Id).ToDictionary(x=>x.Key,x=>x.First());
        _actions=content.SpellPresentation.Variants.ToDictionary(x=>x.SkillId,x=>x.Action);
        string file=Path.Combine(Path.GetFullPath(root),"..","docs","refinement-action-timing.json");
        if(!File.Exists(file))return;
        using var document=JsonDocument.Parse(File.ReadAllText(file));
        foreach(var row in document.RootElement.EnumerateArray())
            if(row.GetProperty("passed").GetBoolean())
                _seconds[row.GetProperty("skillId").GetString()!]=(row.GetProperty("duration").GetDouble()-.12)*row.GetProperty("speed").GetInt32()+.12;
    }
    public static int Inspect(string root,string input)
    {
        var content=GameContentLoader.Load(root);var timing=new PresentationTiming(content,root);
        using var document=JsonDocument.Parse(File.ReadAllText(input));var sample=document.RootElement;
        var battle=sample.GetProperty("outcome").GetProperty("Battle").Deserialize<BattleResult>()!;
        double measured=sample.GetProperty("seconds").GetDouble(),estimate=timing.Estimate(battle,sample.GetProperty("speed").GetInt32());
        Console.WriteLine(JsonSerializer.Serialize(new {measuredSeconds=measured,estimatedCombatSeconds=estimate,estimatedWithResultAllowance=estimate+2,ratioWithResultAllowance=measured/(estimate+2),timing.CalibratedSkills,
            note="Measured time includes UI input, render scheduling, result transition and polling. Estimate excludes those overheads."},new JsonSerializerOptions {WriteIndented=true}));return 0;
    }
    private static IEnumerable<CombatEvent[]> Actions(IReadOnlyList<CombatEvent> events)
    {
        var group=new List<CombatEvent>();
        foreach(var e in events)
        {
            if(group.Count>0&&(group[0].Wave,group[0].Turn,group[0].ActorId,group[0].SkillId)!=(e.Wave,e.Turn,e.ActorId,e.SkillId))
            {yield return group.ToArray();group.Clear();}
            group.Add(e);
        }
        if(group.Count>0)yield return group.ToArray();
    }
    public double Estimate(BattleResult battle,int speed=1)
    {
        double seconds=0;
        foreach(var group in Actions(battle.Events))
        {
            string id=group[0].SkillId??"";
            var skill=_skills.GetValueOrDefault(id);
            var action=_actions.GetValueOrDefault(id)??BattleActionPresentation.For(skill);
            int beats=group.GroupBy(x=>(x.TargetSide,x.TargetOrder)).Max(x=>skill is not null&&skill.Damage is null?Math.Max(1,x.Count(e=>e.Damage!=0)):x.Count());
            double one;
            if(_seconds.TryGetValue(id,out double measured))
            {
                // A final hit can be omitted when its target dies. Remove that hit's release/impact interval.
                int missing=(skill?.HitCount??beats)-beats;
                one=Math.Max(.12,measured-missing*(2*action.HitSpacing+(action.Style is "shoot" or "throw" or "cast" or "channel"?action.ProjectileSeconds:0)));
            }
            else
            {
                bool close=skill is not null&&action.Style is "melee" or "sweep"&&group.Any(x=>x.ActorSide!=x.TargetSide);
                double travel=close?16/action.RunSpeed:0; // Representative 8 m approach and return; camera/rig dependent.
                double projectile=skill is not null&&!close&&action.Style is "shoot" or "throw" or "cast" or "channel"?action.ProjectileSeconds:0;
                one=travel+action.Windup+(2*beats-1)*action.HitSpacing+beats*projectile+(skill is null?0:action.Recovery)+.12;
            }
            seconds+=(one-.12)/speed+.12;
        }
        int decisions=battle.Events.Where(x=>x.ActorSide==0).Select(x=>(x.Wave,x.Turn,x.ActorOrder,x.ActorId)).Distinct().Count();
        return seconds+(decisions+1)*.65/speed;
    }
}
