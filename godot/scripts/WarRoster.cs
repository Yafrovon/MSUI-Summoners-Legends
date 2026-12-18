using Godot;
using War;
using Arpg.Client.Vfx;
namespace ScrollsAndSlots;

public partial class WarGame
{
    int journalKind,schoolIndex;
    static string Stars(int n)=>new string('*',n);
    static Color Tint(School school)=>new(Elements[(int)school]);
    static Color Quality(Glyph g)=>new(Rarity[(int)g.Grade]);
    void SelectUnit(int by,Action refresh)
    {
        unit=p.Units[(p.Units.FindIndex(x=>x.Id==unit)+p.Units.Count+by)%p.Units.Count].Id;
        refresh();
    }
    void Cycle(Ally a,int x,int y,int width,Action refresh)
    {
        Button("‹",x,y,58,54,()=>SelectUnit(-1,refresh),size:32);
        Text(a.Name,x+60,y,width-120,54,24,Tint(a.School),true);
        Button("›",x+width-58,y,58,54,()=>SelectUnit(1,refresh),size:32);
    }
    void Summon()
    {
        Reset("summon");Scene(p.Camp,portrait:true);
        Box(706,36,538,646);
        Text("Summoning circle",735,54,470,70,35,Gold);
        Text("Standard     /     Fire, Water, Wind",736,145,477,40);
        Button($"Open scroll   •   {p.Scrolls} left",735,199,470,64,()=>OpenScroll(false),true,p.Scrolls>0);
        Text("Lunar     /     Light, Dark",736,288,477,40);
        Button($"Open lunar scroll   •   {p.Moon} left",735,334,470,64,()=>OpenScroll(true),true,p.Moon>0);
        Text("Both pools    5*  1%     4*  11%     3*  63%     2*  25%",728,409,500,55,17,Dim,true);
        Text("Fusion    /    Light Wind Spirit",736,490,480,33,22,Gold);
        Text("3 shards per element and 10 growth stones",736,530,480,35,18,Dim);
        Button("Fuse",735,589,470,60,()=>{unit=p.Fuse().Id;Save();Roster();},false,p.Shards.All(x=>x>=3)&&p.Essence>=10);
        Button("‹  Camp",26,23,146,56,Home);
        var a=p.Unit(unit);
        valley.AddUnit(a.Id,a.Model,a.School,new(-1.8f,0,0),1.6f,2.55f);
        Box(116,560,463,98);
        Text($"{a.School}   /   {a.Family.Name}   {Stars(a.Stars)}",130,570,435,39,25,Tint(a.School),true);
        Button("Inspect ally",237,610,220,42,Roster);
    }
    void OpenScroll(bool lunar)
    {
        unit=p.Summon(lunar).Id;Save();Summon();Reveal();
    }
    void Reveal()
    {
        Cue(5,true);
        var effect=new VfxNode{Position=valley.Places[unit]};valley.AddChild(effect);
        var pal=VfxPalette.For("Holy");
        VfxBuild.Pillar(effect,pal,1.3f,5,0,1.4f);
        VfxBuild.Shockwave(effect,pal,3,.32f,.9f);
        VfxBuild.Particles(effect,pal,new Burst{Amount=110,Direction=Vector3.Up,Spread=35,Gravity=5,Lifetime=1.6f},Vector3.Zero,0);
    }
    void Roster()
    {
        reviewFromJournal=false;
        Reset("roster");Scene(p.Camp,portrait:true);
        var a=p.Unit(unit);
        var f=Fighter.Create(a,p.Worn(unit));
        valley.AddUnit(unit,a.Model,a.School,new(-1.8f,0,0),1.65f,2.55f);
        Button("‹  Camp",24,22,150,53,Home);
        Button("Summon",189,22,176,53,Summon,true);
        Button(p.Residents.GetValueOrDefault(p.Camp)?.Contains(unit)==true?"Unpin resident":"Pin at camp",382,22,228,53,()=>{p.Pin(unit);Save();Roster();});
        Box(664,22,594,675);
        Cycle(a,688,40,546,Roster);
        Text($"{a.School}  /  {a.Family.Name}   {Stars(a.Stars)}",695,91,530,32,19,Gold,true);
        Text($"{f.Category}   •   {f.Job}   /   {a.Family.Role}",695,120,530,26,16,Tint(a.School),true);
        Text($"Level {a.Level} / {a.Stars*10}      XP  {a.XP} / {a.Need}      Skill +{a.Training}",690,141,540,40,20,Cream,true);
        Fill(704,189,508,7,new("334554"));Fill(704,189,508f*(a.Level==a.Stars*10?1:a.XP/(float)a.Need),7,Green);
        Text($"HP   {f.Max}       ATK   {f.Atk}       DEF   {f.Def}       SPD   {f.Speed}",680,212,553,42,21,Gold,true);
        Text($"Crit {f.Crit}%     DMG {f.Damage}%     Acc {f.Accuracy}%     Res {f.Resist}%",680,254,553,40,19,Dim,true);
        var gift=f.Gift;
        for(int i=0;i<3;i++){
            int slot=i;
            Button("",696,304+53*i,533,52,()=>Workshop(f,slot));
            Ability(f,i,701,307+53*i,46);
            Text("›",1181,305+53*i,42,49,28,Gold,true);
            Text(f.StatLabel(i),1060,305+53*i,125,26,15,Gold,true);
            Text(f.Skill(i)+(a.Awakened&&gift.Slot==i?"   +":""),760,305+53*i,300,26,17,a.Awakened&&gift.Slot==i?Gold:Cream);
            Text(f.Describe(i),760,330+53*i,459,23,15,Dim);
        }
        Text((a.Awakened?"Active   ":"Awaken   ")+gift.Change,696,464,537,24,15,Gold,true);
        Button("Glyphs",696,490,247,56,Glyphs,true);
        Button(a.Locked?"Unlock":"Lock",963,490,258,56,()=>{a.Locked=!a.Locked;Save();Roster();});
        Button($"Evolve   {p.Essence}/{3*a.Stars} stones",696,557,247,55,()=>{
            Confirm("Evolve "+a.Name,$"Spend {a.Stars*3} growth stones to raise the cap to {(a.Stars+1)*10}.",()=>{p.Evolve(a);Roster();Reveal();},Roster);
        },false,a.Level==a.Stars*10&&a.Stars<6&&p.Essence>=3*a.Stars,18);
        Button(a.Awakened?"Awakened":$"Awaken   {p.Shards[(int)a.School]}/5 shards",963,557,258,55,()=>{
            Confirm("Awaken "+a.Name,$"Spend 5 {a.School} shards for a new appearance.\nHP, ATK and DEF scaling each gain 15 points.\n{gift.Change}",()=>{p.Awaken(a);Roster();Reveal();},Roster);
        },false,!a.Awakened&&p.Shards[(int)a.School]>=5,18);
        var twin=p.Units.FirstOrDefault(b=>b!=a&&b.Kind==a.Kind&&!p.Protected(b));
        Button(twin!=null?"Train with duplicate":$"Train   /   {p.Trainers} trainers",696,623,247,54,()=>{
            Confirm("Train "+a.Name,twin!=null?$"Consume {twin.School} {twin.Name} at level {twin.Level} for +1 skill.":"Consume one universal trainer for +1 skill.",
                ()=>{p.Train(a,twin);Roster();},Roster);
        },false,a.Training<6&&(twin!=null||p.Trainers>0),18);
        Button(a.Trophy?"Awakened look":"Raid look",963,623,258,54,()=>{a.Trophy=!a.Trophy;Save();Roster();},false,p.Skins.Contains(a.Kind)&&a.Awakened,18);
        var t=f.Trait;
        if(t.Passive!=""){
            Box(48,476,567,98);
            Ability(f,4,63,493,60);
            Text($"Passive   •   {t.Passive}",136,481,460,30,19,Gold);
            Text(t.Trigger,136,509,464,59,16,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        Box(48,580,567,89);
        Ability(f,3,63,595,60);
        Text($"Leader   •   {t.Name}\n{t.Activity}   {t.Bonus}",134,590,245,67,17,Green);
        Button("Collection journal",378,596,220,55,()=>{journalKind=a.Kind;schoolIndex=(int)a.School;OpenJournal();},size:19);
    }
    int filter,slotFilter;
    void Glyphs()
    {
        Reset("glyphs");Header($"Glyphs   /   {p.Bag.Count} of {p.Storage}");
        var surplus=p.Bag.Where(g=>g.Owner==0&&!g.Locked&&!g.Favorite&&g.Stars<=5&&g.Grade<=Grade.Rare&&
            !p.Builds.Values.Any(ids=>ids.Contains(g.Id))).ToHashSet();
        Button("Sell spare glyphs",518,15,209,49,()=>{
            int price=surplus.Sum(g=>g.Stars*110);
            Confirm($"Sell {surplus.Count} spare glyphs for {price} gold?",
                "Only unequipped Common to Rare glyphs with at most five stars.\nSaved builds, favorites and locked glyphs are protected.",
                ()=>{p.Bag.RemoveAll(surplus.Contains);p.Gold+=price;Glyphs();},Glyphs);
        },false,surplus.Count>0,18);
        var a=p.Unit(unit);
        Box(22,99,408,596);Cycle(a,36,114,380,Glyphs);
        var equipped=p.Worn(unit).ToList();
        for(int i=1;i<=6;i++){
            int s=i;
            var item=equipped.FirstOrDefault(g=>g.Slot==i);
            Button(item==null?$"{i}     Empty":$"{i}    {item.Set} +{item.Level}    {item.Main.Label()} {item.Value}",42,179+(i-1)*58,367,50,()=>{
                slotFilter=s;filter=0;glyph=item?.Id??0;offset=0;Glyphs();
            },slotFilter==i,true,19);
        }
        var active=equipped.GroupBy(g=>g.Set).Where(g=>g.Count()>=g.Key.Pieces()).Select(g=>g.Key.ToString());
        Text("Sets    "+string.Join("  ",active),42,527,364,40,18,Green);
        Button("Save build",42,578,174,48,()=>{p.Builds[unit]=equipped.Select(g=>g.Id).ToArray();Save();Glyphs();Toast("Build saved");});
        Button("Apply",228,578,181,48,()=>{
            var pieces=p.Builds[unit].Select(id=>p.Bag.FirstOrDefault(g=>g.Id==id)).ToArray();
            if(pieces.Contains(null)){Toast("A saved glyph is missing");return;}
            var owners=pieces.Where(g=>g!.Owner!=0&&g.Owner!=unit).Select(g=>p.Unit(g!.Owner).Name);
            Confirm("Apply saved build","Replace current slots. Moving from   "+string.Join(", ",owners.DefaultIfEmpty("inventory")),()=>{p.Apply(unit);Glyphs();},Glyphs);
        },false,p.Builds.ContainsKey(unit));
        Button("Roster",42,637,129,43,Roster);
        Button("Suggest gear",180,637,229,43,()=>{
            var proposed=p.Recommend(unit);
            var changes=proposed.Where(g=>g.Owner!=unit).ToArray();
            if(changes.Length==0){Toast("No improvement found among spare glyphs");return;}
            var old=Fighter.Create(a,equipped);var next=Fighter.Create(a,proposed);
            var slots=string.Join(", ",changes.Select(g=>g.Slot));
            string sets=string.Join("   ",next.Sets.Where(s=>s.Value>0).Select(s=>s.Key.ToString()).DefaultIfEmpty("None"));
            Confirm($"Equip {a.Name}   /   {next.Job}",
                $"Change slots {slots} using spare glyphs.   Sets   {sets}\nHP {next.Max-old.Max:+0;-0;0}   ATK {next.Atk-old.Atk:+0;-0;0}   DEF {next.Def-old.Def:+0;-0;0}   SPD {next.Speed-old.Speed:+0;-0;0}   Crit {next.Crit-old.Crit:+0;-0;0}%",
                ()=>{foreach(var g in changes)p.Equip(g.Id,unit);Save();Glyphs();},Glyphs);
        },false,p.Repeat==null,18);
        Box(445,99,366,596);
        Button(slotFilter==0?"All slots":"Slot "+slotFilter,458,114,145,45,()=>{slotFilter=(slotFilter+1)%7;offset=0;Glyphs();},size:18);
        Button(new[]{"All","Favorites","Locked","Free","Epic +"}[filter],614,114,178,45,()=>{filter=(filter+1)%5;offset=0;Glyphs();},size:18);
        var list=p.Bag.Where(x=>(slotFilter==0||x.Slot==slotFilter)&&(filter switch{1=>x.Favorite,2=>x.Locked,3=>x.Owner==0,4=>x.Grade>=Grade.Epic,_=>true})).Reverse().ToArray();
        offset=Math.Clamp(offset,0,Math.Max(0,(list.Length-1)/7*7));
        if(!list.Any(g=>g.Id==glyph))glyph=list.ElementAtOrDefault(offset)?.Id??0;
        int y=174;
        foreach(var g in list.Skip(offset).Take(7)){
            Button("",459,y,338,58,()=>{glyph=g.Id;Glyphs();},glyph==g.Id);
            ImageAt(GlyphIcon(g.Set),468,y+7,44,44);
            Text($"{g.Slot}   {g.Set}    +{g.Level}    {Stars(g.Stars)}",520,y,270,30,17,Quality(g));
            Text($"{g.Main.Label()} +{g.Value}   {(g.Owner==0?"":p.Unit(g.Owner).Name)}   {(g.Favorite?"*":"")}",520,y+25,270,29,16,Dim);
            y+=64;
        }
        Button("‹",459,632,80,48,()=>{offset-=7;glyph=0;Glyphs();},false,offset>0);
        Text($"{offset/7+1} / {Math.Max(1,(list.Length+6)/7)}",550,632,145,48,20,Dim,true);
        Button("›",711,632,85,48,()=>{offset+=7;glyph=0;Glyphs();},false,offset+7<list.Length);
        Box(826,99,430,596);
        if(glyph==0){
            Text("Find glyphs in the campaign",842,283,397,65,22,Gold,true);
            Button("Adventure",900,376,276,58,Map,true);return;
        }
        var selected=p.Item(glyph);
        Text($"{selected.Grade}  {selected.Set}   +{selected.Level}",847,108,390,58,26,Quality(selected));
        Text($"{selected.Set.Pieces()} pieces   /   {Book.SetBenefits[(int)selected.Set]}",847,162,390,36,19,Dim);
        Text($"{selected.Main.Label()}   +{selected.Value}",847,207,392,42,26,Gold);
        Text(selected.Innate!=null?"Innate    "+selected.Innate:"",847,255,390,32,19,Green);
        for(int i=0;i<selected.Lines.Count;i++)Text(selected.Lines[i].ToString(),847+i%2*195,292+i/2*38,190,38,19);
        var current=Fighter.Create(a,equipped);
        var after=Fighter.Create(a,equipped.Where(g=>g.Slot!=selected.Slot).Concat(selected.Owner==unit?[]:[selected]));
        Text($"HP {after.Max-current.Max:+0;-0;0}   ATK {after.Atk-current.Atk:+0;-0;0}   DEF {after.Def-current.Def:+0;-0;0}   SPD {after.Speed-current.Speed:+0;-0;0}",842,374,390,35,17,Green,true);
        Button(selected.Owner==unit?"Remove":selected.Owner!=0?"Move from "+p.Unit(selected.Owner).Name:"Equip",846,424,387,49,()=>{
            p.Equip(glyph,selected.Owner==unit?0:unit);Save();Glyphs();
        },true);
        int goal=Math.Min(15,selected.Level+3);
        void Improve(int level){
            var rolls=selected.Enhance(level,ref p.Gold);p.Upgrades++;Save();Glyphs();Toast("Enhanced   "+string.Join("   /   ",rolls));
        }
        Button($"+{goal}   {selected.Cost(goal)}g",846,485,185,51,()=>Improve(goal),false,selected.Level<15&&p.Gold>=selected.Cost(goal),18);
        Button($"+15   {selected.Cost(15)}g",1042,485,191,51,()=>Improve(15),false,selected.Level<15&&p.Gold>=selected.Cost(15),18);
        Button(selected.Locked?"Unlock":"Lock",846,548,114,51,()=>{selected.Locked=!selected.Locked;Save();Glyphs();},size:17);
        Button(selected.Favorite?"Unstar":"Favorite",968,548,127,51,()=>{selected.Favorite=!selected.Favorite;Save();Glyphs();},size:17);
        Button("Sell",1103,548,130,51,()=>Confirm("Sell glyph?",$"Receive {selected.Stars*110} gold.",()=>{
            p.Gold+=selected.Stars*110;p.Bag.Remove(selected);Glyphs();
        },Glyphs),false,!selected.Locked&&!selected.Favorite&&selected.Owner==0&&!p.Builds.Values.Any(ids=>ids.Contains(glyph)),17);
        Button("Campaign",846,612,185,61,()=>{area=Array.FindIndex(Book.Regions,r=>r.Set==selected.Set);tier=0;Map();});
        Button("Dungeon",1042,612,191,61,()=>{
            int i=Array.FindIndex(Book.Instances,t=>t.Set==selected.Set&&t.Mode==Mode.Dungeon);
            Floors(i);
        });
    }
    bool reviewFromJournal;
    void LeaveWorkshop(){if(reviewFromJournal)Journal();else Roster();}
}
