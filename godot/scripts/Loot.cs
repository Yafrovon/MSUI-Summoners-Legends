using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    int inspected,wearer;
    Batch? summary;
    string summaryReason="";
    bool topOnly;
    void ReturnToLoot()
    {
        if(summary!=null)BatchPage();
        else Results();
    }
    void InspectDrop(int id,int chosen=0)
    {
        var g=p.Bag.Find(i=>i.Id==id);
        if(g==null){ReturnToLoot();return;}
        inspected=id;
        int[] team=summary?.Team??scorecard.Select(f=>f.Id).ToArray();
        int Pieces(int who)=>p.Worn(who).Count(i=>i.Slot!=g.Slot&&i.Set==g.Set)+1;
        bool Completes(int who)=>Pieces(who)%g.Set.Pieces()==0&&!p.Worn(who).Any(i=>i.Slot==g.Slot&&i.Set==g.Set);
        wearer=chosen!=0?chosen:g.Owner!=0?g.Owner:team.OrderByDescending(Completes)
            .ThenBy(who=>p.Worn(who).Any(i=>i.Slot==g.Slot)).First();
        var ally=p.Unit(wearer);
        var old=p.Worn(wearer).FirstOrDefault(i=>i.Slot==g.Slot);
        var (before,after)=p.Compare(wearer,g);
        bool worn=g.Owner!=0;
        int n=Pieces(wearer),need=g.Set.Pieces();
        bool active=n>=need;
        Reset("drop",true);
        Fill(0,0,1280,720,new("020810c7"));
        Inlay(58,35,1164,648);
        Button("‹   Rewards",90,62,163,52,ReturnToLoot,size:19);
        Text("Glyph inspection",281,54,720,62,32,Gold,true);
        Text($"{p.Gold:N0} gold",993,61,190,49,20,Gold,true);
        JewelLine(640,130,537);
        Wheel(ally,309,274,96,64,g.Slot,s=>SlotDetail(ally,s),g);
        Text("Drop",99,157,102,32,17,Dim);
        Text($"Slot {g.Slot}",98,188,102,32,21,Gold);
        StarRow(422,177,g.Stars,6);
        Text("Inspect current slots",96,396,429,24,15,Dim,true);
        Text($"{g.Grade} {g.Set}  +{g.Level}",99,420,425,30,21,Quality(g),true);
        Text($"{g.Main.Label()} +{g.Value}   •   +15   {g.Main.Label()} +{g.ValueAt(15)}",95,449,437,27,18,Gold,true);
        Text(g.Level<15?$"Enhance to +15   •   {g.Cost(15):N0} gold":"Fully enhanced",93,475,440,24,16,Dim,true);
        Substats(g,100,500,430,28);
        Fill(550,159,1,414,new("796442"));
        int index=Array.IndexOf(team,wearer);
        int start=index/3*3;
        if(team.Length>3){
            Button("‹",578,154,43,79,()=>InspectDrop(id,team[(start+team.Length-1)%team.Length]),size:26);
            Button("›",1148,154,43,79,()=>InspectDrop(id,team[(start+3)%team.Length]),size:26);
        }
        for(int i=start;i<Math.Min(start+3,team.Length);i++){
            int who=team[i],x=team.Length>3?628+(i-start)*173:578+i*206,w=team.Length>3?166:198;
            var a=p.Unit(who);
            Button("",x,154,w,79,()=>InspectDrop(id,who),who==wearer,!worn||who==wearer);
            Portrait(a.Kind,x+7,164,42,a.School,a.Awakened);
            Text(a.Name,x+54,157,w-57,48,w<190?14:16,Tint(a.School)).AutowrapMode=TextServer.AutowrapMode.WordSmart;
            Text(g.Owner==who?"Equipped":Completes(who)?"Completes set":$"{a.School}   •   Lv {a.Level}",
                x+3,205,w-6,25,15,Completes(who)?Green:Cream,true);
        }
        Text(old==null?$"{ally.Name}    •    Slot {g.Slot} empty":old.Id==id?$"Equipped by {ally.Name}":
            $"Replaces {old.Grade} {old.Set} +{old.Level}   •   {old.Main.Label()} +{old.Value}",578,244,617,37,19,Cream,true);
        string setText=$"{g.Set}   {n}/{need}    •    "+(active?Book.SetBenefits[(int)g.Set]:$"{need} grant {Book.SetBenefits[(int)g.Set]}");
        Text(setText,573,279,624,34,21,active?Green:Gold,true);
        if(old!=null&&old.Set!=g.Set&&before.Sets.GetValueOrDefault(old.Set)>after.Sets.GetValueOrDefault(old.Set))
            Text($"Loses {old.Set}   •   {Book.SetBenefits[(int)old.Set]}",577,313,612,30,17,new("ff9b7d"),true);
        else Text(worn?"Current stats":"Current    ›    After equipping",577,313,612,30,16,Dim,true);
        int[] Stats(Fighter f)=>[f.Max,f.Atk,f.Def,f.Speed,f.Crit,f.Damage,f.Resist,f.Accuracy];
        var from=Stats(before);var to=Stats(after);
        string[] names=["HP","ATK","DEF","Speed","Crit %","Crit DMG %","Resist %","Accuracy %"];
        for(int i=0;i<8;i++){
            int x=582+i/4*311,y=352+i%4*53;
            int delta=to[i]-from[i];
            Color hue=delta>0?Green:delta<0?new("ff9d82"):Dim;
            Fill(x,y,298,46,new(i%2==0?"173046":"102438"));
            Text(names[i],x+10,y,96,46,16,Cream);
            int lead=i==0?57:105;
            Text(worn?$"{from[i]}":$"{from[i]}  ›  {to[i]}",x+lead,y,221-lead,46,18,hue,true);
            if(delta!=0)Text($"{delta:+0;-0}",x+222,y,74,46,16,hue,true);
        }
        IconButton("mark-lock",g.Locked?"Unlock":"Lock",104,593,175,56,()=>{
            g.Locked=!g.Locked;Save();InspectDrop(id,wearer);
        },size:19);
        IconButton("mark-gold",$"Sell   {g.SalePrice}g",294,593,230,56,()=>{
            page="sale";
            Confirm("Sell this glyph?",$"{g.Grade} {g.Set}   •   Slot {g.Slot}\nReceive {g.SalePrice} gold. This cannot be undone.",()=>{
                p.SellGlyphs(id);Save();EventSound("coin",-8);
                outcome=$"Sold {g.Set}   •   +{g.SalePrice} gold";ReturnToLoot();
            },()=>InspectDrop(id,wearer));
        },false,p.CanSell(g),19);
        Button(worn?"Back to rewards":"Equip on "+ally.Name,580,593,607,56,()=>{
            if(worn){ReturnToLoot();return;}
            if(!p.Bag.Contains(g)||g.Owner!=0)throw new InvalidOperationException("Check current owner");
            p.Equip(id,wearer);unit=wearer;Save();EventSound("equip",-6);
            int change=after.Max-before.Max;
            outcome=CompletesAfterEquip(before,after,g.Set)?
                $"{g.Set} {n}/{need}   •   {Book.SetBenefits[(int)g.Set]}"+(change!=0?$"   •   HP {before.Max} › {after.Max}":""):
                $"{ally.Name}   •   {g.Set} {n}/{need}   •   {g.Main.Label()} +{g.Value}";
            if(trip is {Scenario:true,Area:0,Stage:1}&&n==1)
                outcome=$"ATK {before.Atk} › {after.Atk}    •    Find slot 2 at Echo Ridge Mine";
            ReturnToLoot();
        },true);
    }
    static bool CompletesAfterEquip(Fighter before,Fighter after,Set set)=>
        after.Sets.GetValueOrDefault(set)>before.Sets.GetValueOrDefault(set);

    void InspectPrize(Reward item,int pos=0)
    {
        var looks=(summary?.Items??p.Last!.Items).Where(i=>i.Kind==RewardKind.Look).ToArray();
        bool look=item.Kind==RewardKind.Look,recruit=item.Kind==RewardKind.Recruit;
        if(look)pos=Math.Max(0,Array.IndexOf(looks,item));
        if(recruit&&!p.Units.Any(a=>a.Id==item.UnitId)){Toast("This recruit has left your roster");return;}
        Reset("prize",true);
        Fill(0,0,1280,720,new("040915ce"));
        Inlay(182,91,916,539);
        Button("‹   Rewards",212,117,165,52,ReturnToLoot,size:18);
        Text(look?"Raid appearances":recruit?"New companion":"Reward details",388,114,504,57,32,Gold,true);
        JewelLine(640,192,393);
        int kind=look?looks[pos].Family:item.Family;
        if(look||recruit){
            var actor=recruit?p.Unit(item.UnitId):null;
            var pane=Put(new SubViewportContainer{MouseFilter=MouseFilterEnum.Ignore},235,227,325,348);
            var view=new SubViewport{Size=new(325,348),OwnWorld3D=true};
            pane.AddChild(view);
            var window=new Valley();view.AddChild(window);
            window.Setup(media,p.Camp,portrait:true);
            window.AddUnit(1,actor?.Model??Book.Families[kind].Models[2],actor?.School??School.Light,new(-.85f,0,0),1.54f,2.6f);
            Portrait(kind,595,228,62);
            Text(Book.Families[kind].Name,674,223,375,63,25,Cream);
            if(look){
                Text("Unlocked for this family",599,309,446,42,22,Green);
                Text("Awaken a member of this family, then choose Raid look in Allies.",600,353,415,106,21,Dim)
                    .AutowrapMode=TextServer.AutowrapMode.WordSmart;
                Button("‹",599,501,83,59,()=>InspectPrize(looks[(pos+looks.Length-1)%looks.Length]));
                Text($"{pos+1} / {looks.Length}",695,501,207,59,22,Gold,true);
                Button("›",930,501,83,59,()=>InspectPrize(looks[(pos+1)%looks.Length]));
            }else{
                StarRow(612,332,actor!.Stars,13);
                Text($"{actor.School}   •   {actor.Role}",598,366,446,52,23,Tint(actor.School));
                Button("View in Allies",599,501,413,59,()=>{unit=actor.Id;Roster();},true);
            }
            return;
        }
        string purpose=item.Kind switch{
            RewardKind.Normal=>"Call a 1–3 star Fire, Water or Wind ally at the summoning circle.",
            RewardKind.Arcane=>"Call a 3–5 star Fire, Water or Wind ally at the summoning circle.",
            RewardKind.Lunar=>"Call a 3–5 star Light or Dark ally at the summoning circle.",
            RewardKind.Stone=>"Spend three stones per star to evolve an ally at its level cap.",
            RewardKind.Trainer=>"Train an ally once without consuming a duplicate.",
            RewardKind.Shard=>$"Spend five {item.School} shards to awaken a {item.School} ally.",
            RewardKind.Rating=>"Defeat rivals in the Arena to increase your rating.",
            RewardKind.Gold=>"Enhance glyphs or upgrade buildings in camp.",_=>item.Name};
        RewardArt(item,554,224,172);
        Text(item.Label,277,403,726,60,33,Gold,true);
        Text(purpose,307,461,666,80,22,Cream,true).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Button("Done",488,548,304,54,ReturnToLoot,true);
    }

    void OpenSummary(Batch batch,string reason)
    {
        summary=batch;summaryReason=reason;trip=batch.Trip;
        prizePage=0;topOnly=false;outcome="";
        BatchPage();
    }
    void BatchPage()
    {
        var b=summary!;
        Reset("summary");Header("Repeat   /   "+summaryReason);
        Text(b.Trip.Title,37,97,746,49,29,Gold);
        Text($"{b.Done} wins   •   {b.Drops.Count} glyphs",39,146,302,37,20,Cream);
        ImageAt("mark-gold",343,148,33,33);
        Text($"{b.Gold:N0} gold",387,146,191,37,20,Gold);
        ImageAt("mark-xp",595,148,33,33);
        Text($"{b.Xp:N0} XP per ally up to cap",640,146,334,37,18,Aqua);
        Button(topOnly?"Show all":"Epic or better",985,107,257,54,()=>{topOnly=!topOnly;prizePage=0;BatchPage();},topOnly,size:19);
        var gear=b.Drops.Select(id=>p.Bag.Find(g=>g.Id==id)).OfType<Glyph>()
            .OrderByDescending(g=>g.Grade).ThenByDescending(g=>g.Stars).Where(g=>!topOnly||g.Grade>=Grade.Epic).ToArray();
        int total=gear.Length+(topOnly?0:b.Items.Length);
        prizePage=Math.Clamp(prizePage,0,Math.Max(0,(total-1)/8));
        if(total==0)Text(topOnly?"No Epic or Legendary drops":"No items to inspect",130,277,1019,62,24,Dim,true);
        for(int i=0;i<8&&prizePage*8+i<total;i++){
            int index=prizePage*8+i,x=37+i%2*613,y=198+i/2*86;
            if(index<gear.Length){
                var g=gear[index];
                Button("",x,y,591,77,()=>InspectDrop(g.Id));
                ImageAt(GlyphIcon(g.Set),x+12,y+10,56,56);
                Text($"{g.Grade} {g.Set}   •   Slot {g.Slot}",x+83,y+4,346,37,21,Quality(g));
                StarRow(x+93,y+55,g.Stars,8);
                Text($"{g.Main.Label()}   +{g.Value}",x+236,y+37,211,34,19,Cream);
                Text(g.Owner!=0?"Equipped":g.Locked?"Locked":index==0?"Top drop":"Inspect   ›",x+443,y,136,77,18,index==0?Gold:Dim,true);
            }else{
                var item=b.Items[index-gear.Length];
                Button("",x,y,591,77,()=>InspectPrize(item));
                RewardArt(item,x+12,y+10,56);
                Text(item.Kind==RewardKind.Look?"Raid look   •   "+Book.Families[item.Family].Name:item.Label,x+82,y,471,77,21,Gold);
            }
        }
        Text(outcome==""&&b.Lost&&p.Last is {} loss?$"Wave {loss.Wave}   •   {loss.Foe} dealt {loss.FoeDamage:N0} direct damage":outcome,36,542,1208,45,21,Green,true);
        Button("Camp",37,614,165,59,Home);
        Button("Glyphs",217,614,179,59,OpenBag);
        Button("‹",496,614,72,59,()=>{prizePage--;BatchPage();},false,prizePage>0);
        Text($"{prizePage+1} / {Math.Max(1,(total+7)/8)}",573,614,117,59,22,Cream,true);
        Button("›",695,614,72,59,()=>{prizePage++;BatchPage();},false,(prizePage+1)*8<total);
        Button("Return to party",884,614,358,59,()=>Choose(trip),true);
    }
}
