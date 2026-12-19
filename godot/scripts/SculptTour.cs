using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // One forced cast per rebuilt spell, for frame bursts and review films. The
    // first thirteen play on the reference routes where they are met. Every other
    // registered cast is given to a party member on Northshire Vineyards, found by
    // searching the roster for a member who knows it. Nothing here touches a real
    // run or its rewards.
    record SculptCase(string Key,Mode Mode,int Area,int Wave,bool Party,int Kind,int Model,School School,int Slot);
    static readonly SculptCase[] RouteCases=[
        new("kind:0",Mode.Campaign,0,1,true,0,0,School.Fire,2),
        new("kind:22",Mode.Campaign,0,1,false,22,0,School.Light,2),
        new("kind:4",Mode.Campaign,0,1,true,4,0,School.Wind,2),
        new("kind:6",Mode.Campaign,0,1,true,6,0,School.Water,2),
        new("kind:12",Mode.Dungeon,3,1,false,12,0,School.Dark,2),
        new("kind:11",Mode.Dungeon,3,2,false,11,0,School.Water,2),
        new("boss:3222",Mode.Dungeon,3,2,false,0,3222,School.Dark,2),
        new("boss:2353",Mode.Dungeon,3,4,false,0,2353,School.Dark,2),
        new("kind:17",Mode.Raid,20,1,false,17,0,School.Water,2),
        new("kind:19",Mode.Raid,20,1,false,19,0,School.Fire,2),
        new("kind:16",Mode.Raid,20,3,false,16,0,School.Fire,2),
        new("boss:12110",Mode.Raid,20,3,false,0,12110,School.Fire,2),
        new("boss:11121",Mode.Raid,20,5,false,0,11121,School.Fire,2),
    ];
    // Hits that land on one foe. The rest strike the whole opposing side or bless the whole party.
    static readonly HashSet<string> SingleTarget=["kind:22","kind:12","rule:Bash","rule:Rip","rule:Drain","rule:Strip",
        "rule:Execute","rule:Ambush","rule:Pounce"];
    SculptCase[]? sculptCases;
    SculptCase[] SculptCases()
    {
        if(sculptCases!=null)return sculptCases;
        var cases=RouteCases.ToList();
        var schools=Enum.GetValues<School>();
        foreach(var key in Valley.SculptedKeys.Where(k=>cases.All(c=>c.Key!=k))){
            SculptCase? found=null;
            for(int kind=0;kind<Book.Families.Length&&found==null;kind++)
                foreach(var school in schools){
                    var f=new Fighter{Id=1,Hp=1,Kind=kind,School=school};
                    int slot=Enumerable.Range(0,3).FirstOrDefault(s=>Valley.CastKey(f,s)==key,-1);
                    if(slot<0)continue;
                    found=new(key,Mode.Campaign,0,1,true,kind,0,school,slot);break;
                }
            cases.Add(found??throw new InvalidDataException($"No member of the roster casts {key}"));
        }
        return sculptCases=cases.ToArray();
    }
    void SculptTour()
    {
        paused=true;
        float speed=Math.Clamp(float.Parse(Arg("speed","1"),System.Globalization.CultureInfo.InvariantCulture),.5f,3);
        int span=speed<1?300:140;
        int tick=(frames-1)%span,number=(frames-1)/span;
        var all=SculptCases();
        // Film one case by index or key, a run of them from an index, or the whole set.
        int only=Arg("key")!=""?Array.FindIndex(all,c=>c.Key==Arg("key")):int.Parse(Arg("case","-1"));
        if(Arg("key")!=""&&only<0)throw new InvalidDataException("Unknown cast "+Arg("key"));
        int from=int.Parse(Arg("from","0")),count=int.Parse(Arg("count","100000"));
        int total=only>=0?1:Math.Min(count,all.Length-from);
        if(number>=total){GD.Print($"SCULPT PASS {total} of {all.Length}");CloseGame();return;}
        number=only>=0?only:from+number;
        var study=all[number];
        if(tick==0){
            p.Progress[0]=280;
            while(p.Units.Count<9)p.Recruit(p.Units.Count,School.Wind);
            var lead=p.Recruit(study.Party?study.Kind:0,study.School);
            lead.Awakened=true;
            trip=study.Mode==Mode.Campaign?new Trip(Mode.Campaign,study.Area,1):new Trip(study.Mode,study.Area);
            var party=p.Party(trip).ToList();
            if(study.Party){party.Remove(lead.Id);party[0]=lead.Id;}
            fight=p.Begin(trip,party.ToArray());
            while(fight.Wave<study.Wave){
                foreach(var f in fight.Fighters.Where(x=>x.Enemy))f.Hp=0;
                fight.NextWave();
            }
            ShowWave();
        }
        if(tick==14){
            var b=fight!;
            var actor=study.Party?b.Fighters.First(f=>!f.Enemy&&f.Kind==study.Kind):
                b.Fighters.First(f=>f.Enemy&&(study.Model!=0?f.Model==study.Model:f.Kind==study.Kind&&!f.Boss&&!f.MidBoss));
            // Each member's school selects its branch. Force the one this case was found with.
            actor.School=study.School;
            int slot=study.Slot;
            if(Valley.CastKey(actor,slot)!=study.Key||Valley.Subject(actor,slot)==null)
                throw new InvalidDataException($"{study.Key} is not what {actor.Name} casts in slot {slot}");
            bool helps=Valley.Support(actor,slot);
            var hits=b.Fighters.Where(f=>f.Alive&&f.Enemy==(helps?actor.Enemy:!actor.Enemy))
                .Select(f=>new Hit(f.Id,helps?-150:150,helps?actor.Skill(slot):"")).ToList();
            // Basics, the listed rules and every three-hit family signature strike one foe.
            if(slot==0||SingleTarget.Contains(study.Key)||slot==2&&!actor.IndependentBoss&&actor.Signature==Technique.Frenzy)hits=hits.Take(1).ToList();
            sculptState=study.Key switch{"rule:Pounce" or "rule:Bash" or "rule:Prison" or "rule:Ambush"=>1,"rule:Nova"=>2,"rule:Web"=>3,
                _=>slot==2&&!actor.IndependentBoss&&actor.Signature==Technique.Freeze?2:0};
            ActionLog cast=new(actor.Id,slot,actor.Skill(slot),hits);
            var beat=Valley.Timing(actor,cast,false);
            GD.Print($"SCULPT {number} {study.Key} {Valley.Subject(actor,slot)} · {actor.Skill(slot)} by {actor.Name} targets={hits.Count} contact={beat.Contact/speed:F2} length={beat.Length/speed:F2}");
            valley.Strike(actor,cast,beat.Length/speed,false);
            sculptHit=tick+(int)MathF.Round(beat.Contact/speed*30);
            sculptCast=cast;
        }
        if(tick==sculptHit&&sculptCast!=null){
            foreach(var hit in sculptCast.Hits.Where(h=>h.Amount>0))valley.Play(hit.Target,"CombatWound");
            float jolt=Jolt(sculptCast,fight!.Fighters.Single(f=>f.Id==sculptCast.Actor));
            valley.Shake(jolt,Tremor(jolt));
            int state=sculptState;
            if(state!=0)foreach(var hit in sculptCast.Hits)valley.Mark(hit.Target,state);
        }
    }
    int sculptHit=-1,sculptState;
    ActionLog? sculptCast;
}
