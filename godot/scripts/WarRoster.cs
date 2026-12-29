using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    int journalKind,schoolIndex;
    static Color Tint(School school)=>new(Elements[(int)school]);
    static Color Quality(Glyph g)=>new(Rarity[(int)g.Grade]);
    void SelectUnit(int by,Action refresh)
    {
        var ranked=p.Units.Ranked().Select(x=>x.Id).ToArray();
        unit=ranked[(Array.IndexOf(ranked,unit)+ranked.Length+by)%ranked.Length];
        refresh();
    }
    void Cycle(Ally a,int x,int y,int width,Action refresh)
    {
        Button("‹",x,y,58,54,()=>SelectUnit(-1,refresh),size:32);
        Text(a.Name,x+60,y,width-120,54,a.Name.Length>=19&&width<400?18:24,Tint(a.School),true);
        Button("›",x+width-58,y,58,54,()=>SelectUnit(1,refresh),size:32);
    }
    void Roster()
    {
        reviewFromJournal=false;
        Reset("roster");Scene(p.Camp,portrait:true);
        var a=p.Unit(unit);
        var f=Fighter.Create(a,p.Worn(unit));
        new ArcaneCircle(valley,ScrollKind.Arcane,growth:true).Study(a,Tint(a.School),roster:true);
        Button(fromCollection?"‹  Allies":"‹  Camp",24,22,150,53,fromCollection?Collection:Home);
        Button("Summon",189,22,176,53,Summon,true);
        Button(p.Residents.GetValueOrDefault(p.Camp)?.Contains(unit)==true?"Unpin resident":"Pin at camp",382,22,228,53,()=>{p.Pin(unit);Save();Roster();});
        if(growthDemo){
            Button("Reset preview",25,91,167,50,()=>{p=Profile.Start(173);StartGrowthTour();},size:17);
            void Example(string name,int x,int id)=>Button(name,x,91,130,50,()=>{unit=id;Roster();},id==unit,p.Units.Any(x=>x.Id==id),size:17);
            Example("Wolf",199,3);Example("Dragon",336,4);Example("Wizard",473,5);
        }
        Box(664,22,594,675);
        Cycle(a,688,40,546,Roster);
        Text($"{a.School}  /  {a.Family.Name}",695,91,404,32,19,Gold,true);
        StarRow(1107,107,a.Stars,8);
        Text($"{f.Category}   •   {f.Job}   /   {a.Role}",695,120,530,26,16,Tint(a.School),true);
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
        IconButton("mark-glyphs","Glyphs",696,490,247,56,()=>OpenGear(Roster),true);
        Button(a.Locked?"Unlock":"Lock",963,490,258,56,()=>{a.Locked=!a.Locked;Save();Roster();});
        IconButton("mark-stone",a.Stars>=6?"Max stars":$"Evolve   {p.Essence}/{3*a.Stars} stones",696,557,247,55,
            ()=>StudyGrowth(a,Investment.Evolution),false,a.Stars<6,18);
        IconButton(RewardIcon(new(RewardKind.Shard,1,a.School)),a.Awakened?"Awakened":$"Awaken   {p.Shards[(int)a.School]}/5 shards",963,557,258,55,
            ()=>StudyGrowth(a,Investment.Awakening),false,!a.Awakened,18);
        IconButton("mark-trainer",a.Training==6?"Fully trained":$"Train skills    +{a.Training} / 6",696,623,247,54,
            ()=>StudyGrowth(a,Investment.Training),false,a.Training<6,18);
        IconButton("mark-look",a.Trophy?"Awakened look":"Raid look",963,623,258,54,()=>{a.Trophy=!a.Trophy;Save();Roster();},false,p.Skins.Contains(a.Kind)&&a.Awakened,18);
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
        Button("Collection journal",378,596,220,55,()=>{journalKind=a.Kind;schoolIndex=(int)a.School;OpenJournal(a.Awakened?1:0);},size:19);
    }
    int filter,slotFilter;
    void Glyphs()
    {
        Reset("glyphs");Header($"Glyphs   {p.Bag.Count} / {p.Storage}",glyphBack);
        var surplus=p.Bag.Where(g=>p.CanSell(g)&&g.Stars<=5&&g.Grade<=Grade.Rare).ToHashSet();
        Button("Sell spare glyphs",518,15,209,49,()=>{
            int price=surplus.Sum(g=>g.SalePrice);
            Confirm($"Sell {surplus.Count} spare glyphs for {price} gold?",
                "Only unequipped Common to Rare glyphs with at most five stars.\nSaved builds, favorites and locked glyphs are protected.",
                ()=>{p.SellGlyphs(surplus.Select(g=>g.Id).ToArray());Save();Glyphs();},Glyphs);
        },false,surplus.Count>0,18);
        var a=p.Unit(unit);
        Box(22,99,408,596);Cycle(a,36,114,380,Glyphs);
        var equipped=p.Worn(unit).ToList();
        Loadout(a,equipped);
        Button("Save build",42,578,174,48,()=>{p.Builds[unit]=equipped.Select(g=>g.Id).ToArray();Save();Glyphs();Toast("Build saved");});
        Button("Apply",228,578,181,48,()=>{
            var pieces=p.Builds[unit].Select(id=>p.Bag.FirstOrDefault(g=>g.Id==id)).ToArray();
            if(pieces.Contains(null)){Toast("A saved glyph is missing");return;}
            var owners=pieces.Where(g=>g!.Owner!=0&&g.Owner!=unit).Select(g=>p.Unit(g!.Owner).Name);
            Confirm("Apply saved build","Replace current slots. Moving from   "+string.Join(", ",owners.DefaultIfEmpty("inventory")),()=>{p.Apply(unit);Glyphs();},Glyphs);
        },false,p.Builds.ContainsKey(unit));
        Button("Roster",42,637,129,43,()=>OpenCollection(true));
        Button("Suggest gear",180,637,229,43,()=>{
            var proposed=p.Recommend(unit);
            var changes=proposed.Where(g=>g.Owner!=unit).ToArray();
            if(changes.Length==0){Toast("No improvement found among spare glyphs");return;}
            var old=Fighter.Create(a,equipped);var next=Fighter.Create(a,proposed);
            var slots=string.Join(", ",changes.Select(g=>g.Slot));
            string sets=string.Join("   ",next.Sets.Where(s=>s.Value>0).Select(s=>s.Key.ToString()).DefaultIfEmpty("None"));
            Confirm($"Equip {a.Name}   /   {next.Job}",
                $"Change slots {slots} using spare glyphs.   Sets   {sets}\nHP {next.Max-old.Max:+0;-0;0}   ATK {next.Atk-old.Atk:+0;-0;0}   DEF {next.Def-old.Def:+0;-0;0}   SPD {next.Speed-old.Speed:+0;-0;0}   Crit {next.Crit-old.Crit:+0;-0;0}%",
                ()=>{foreach(var g in changes)p.Equip(g.Id,unit);Save();Glyphs();EventSound("equip");},Glyphs);
        },false,p.Repeat==null,18);
        BagTiles();
        Box(826,99,430,596);
        if(glyph==0){GlyphSource();return;}
        var selected=p.Item(glyph);
        BagDetail(selected);
        void ApplyGlyph(){
            p.Equip(selected.Id,selected.Owner==unit?0:unit);Save();Glyphs();EventSound("equip");
        }
        bool transfer=selected.Owner!=0&&selected.Owner!=unit;
        Button(selected.Owner==unit?"Remove":transfer?"Move from "+p.Unit(selected.Owner).Name:"Equip",846,424,387,49,()=>{
            if(!transfer){ApplyGlyph();return;}
            var other=p.Unit(selected.Owner);
            var (now,removed)=p.Compare(other.Id,selected,true);
            string broken=now.Sets.GetValueOrDefault(selected.Set)>removed.Sets.GetValueOrDefault(selected.Set)
                ?$"Loses {selected.Set}   •   {Book.SetBenefits[(int)selected.Set]}":"Keeps all active set bonuses";
            Confirm($"Move {selected.Set} to {a.Name}?",
                $"{other.School} {other.Name}   •   Level {other.Level} will lose this glyph.\n{broken}\nHP {removed.Max-now.Max:+0;-0;0}    ATK {removed.Atk-now.Atk:+0;-0;0}    DEF {removed.Def-now.Def:+0;-0;0}    Speed {removed.Speed-now.Speed:+0;-0;0}",
                ApplyGlyph,Glyphs);
        },true,size:transfer?18:21);
        int goal=Math.Min(15,selected.Level+3);
        void Improve(int level){
            EnhanceGlyph(selected,level);
        }
        if(selected.Level==15)Text("Fully enhanced",846,485,387,51,20,Gold,true);
        else{
            if(goal<15)Button($"+{goal}   {selected.Cost(goal)}g",846,485,185,51,()=>Improve(goal),false,p.Gold>=selected.Cost(goal),18);
            Button((goal<15?"":"Enhance ")+$"+15   {selected.Cost(15):N0}g",goal<15?1042:846,485,goal<15?191:387,51,()=>Improve(15),false,p.Gold>=selected.Cost(15),goal<15?18:19);
        }
        IconButton("mark-lock",selected.Locked?"Unlock":"Lock",846,548,114,51,()=>{selected.Locked=!selected.Locked;Save();Glyphs();},size:17);
        Button(selected.Favorite?"Unstar":"Favorite",968,548,127,51,()=>{selected.Favorite=!selected.Favorite;Save();Glyphs();},size:17);
        Button("Sell",1103,548,130,51,()=>Confirm("Sell glyph?",$"Receive {selected.SalePrice} gold.",()=>{
            p.SellGlyphs(selected.Id);Save();Glyphs();EventSound("coin",-8);
        },Glyphs),false,p.CanSell(selected),17);
        Button("Campaign",846,612,185,61,()=>{area=Array.FindIndex(Book.Regions,r=>r.Set==selected.Set);tier=0;Map();});
        Button("Dungeon",1042,612,191,61,()=>{
            int i=Array.FindIndex(Book.Instances,t=>t.Set==selected.Set&&t.Mode==Mode.Dungeon);
            Floors(i);
        });
    }
    bool reviewFromJournal;
    void LeaveWorkshop(){if(reviewFromJournal)Journal();else Roster();}
}
