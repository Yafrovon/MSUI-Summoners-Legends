using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    Action? glyphBack;
    int typeFilter=-1;
    const int GlyphPage=16;
    void OpenGear(Action? back,int selected=0)
    {
        glyphBack=back;
        typeFilter=-1;slotFilter=filter=offset=0;glyph=selected;
        Glyphs();
    }
    void Wheel(Ally a,int cx,int cy,int radius,int size,int chosen,Action<int> select,Glyph? prize=null)
    {
        var worn=p.Worn(a.Id).ToArray();
        Vector2 Point(int i,float r)=>Vector2.Up.Rotated(i*Mathf.Pi/3)*r;
        Drawing(cx,cy,c=>{
            c.DrawCircle(Vector2.Zero,radius+8,new("0a1322"));
            foreach(float r in new[]{radius+9f,radius+5f,radius-12f,radius*.54f}){
                c.DrawArc(Vector2.Zero,r,0,Mathf.Tau,96,new(r==radius+5?"ce9b55":"765632"),1.35f,true);
            }
            for(int i=0;i<60;i++){
                var tip=Vector2.Up.Rotated(i*Mathf.Tau/60);
                c.DrawLine(tip*(radius-10),tip*(radius-(i%5==0?0:6)),new("936f41"),1.2f,true);
                if(i%10==5)Diamond(c,tip*(radius+7),4,5,Gold);
            }
            for(int i=0;i<6;i++){
                c.DrawLine(Point(i,radius),Point(i+2,radius),new("916c3988"),1.5f,true);
                c.DrawLine(Point(i,.5f*radius),Point(i,radius),new("ad8751"),2,true);
            }
            foreach(var group in worn.GroupBy(g=>g.Set)){
                if(group.Count()<group.Key.Pieces())continue;
                var members=group.ToArray();
                for(int i=1;i<members.Length;i++)
                    c.DrawLine(Point(members[i-1].Slot-1,radius),Point(members[i].Slot-1,radius),Aqua,2,true);
            }
        });
        int half=(int)(radius*.31f);
        Box(cx-half-4,cy-half-4,half*2+8,half*2+8,"152333","bf9358",6);
        Portrait(a.Kind,cx-half,cy-half,half*2,a.School,a.Awakened);
        Trim(cx-half-2,cy-half-2,half*2+4,half*2+4,14);
        for(int i=0;i<6;i++){
            int slot=i+1;
            var pos=Point(i,radius);
            int x=cx+(int)pos.X-size/2,y=cy+(int)pos.Y-size/2;
            bool active=chosen==slot;
            var current=worn.FirstOrDefault(g=>g.Slot==slot);
            var item=prize?.Slot==slot?prize:current;
            var b=Button("",x,y,size,size,()=>select(slot));
            b.AddThemeStyleboxOverride("normal",Style(new(active?"583617":"101f31"),active?Gold:item!=null?Quality(item):new("8d714a"),active?3:1,10));
            if(item!=null){
                ImageAt(GlyphIcon(item.Set),x+5,y+5,size-10,size-10);
                Box(x+1,y+1,24,24,"071421f8","ad8751",5);
                Text(slot.ToString(),x+1,y,24,25,16,Gold,true);
                Fill(x+size-36,y+size-23,33,20,new("03101bed"));
                Text("+"+item.Level,x+size-36,y+size-24,34,21,15,Quality(item),true);
            }else{
                Text(slot.ToString(),x,y,size,size,27,active?Gold:Dim,true);
            }
            if(active)Trim(x-2,y-2,size+4,size+4,21);
        }
    }
    void Loadout(Ally a,List<Glyph> equipped)
    {
        Wheel(a,226,346,130,78,slotFilter,s=>{
            slotFilter=slotFilter==s?0:s;filter=0;typeFilter=-1;
            glyph=equipped.FirstOrDefault(g=>g.Slot==s)?.Id??0;
            offset=0;Glyphs();
        });
        var active=equipped.GroupBy(g=>g.Set).ToArray();
        int step=Math.Min(124,360/Math.Max(1,active.Length));
        if(active.Length==0)Text("Choose a slot to find a glyph",41,522,369,45,18,Dim,true);
        for(int i=0;i<active.Length;i++){
            var group=active[i];int n=group.Count(),need=group.Key.Pieces();
            int x=226-active.Length*step/2+i*step;
            Button("",x,522,step-3,46,()=>{typeFilter=(int)group.Key;slotFilter=filter=offset=glyph=0;Glyphs();});
            bool compact=step<84;
            ImageAt(GlyphIcon(group.Key),x+(compact?4:8),compact?534:530,compact?22:30,compact?22:30);
            Text($"{n}/{need}",x+(compact?26:37),522,step-(compact?29:40),46,compact?14:17,n>=need?Green:Dim,true);
        }
    }
    void Types()
    {
        Reset("glyph-types");Header("Glyph types",Glyphs);
        var types=Enum.GetValues<War.Set>();
        for(int i=0;i<types.Length;i++){
            var set=types[i];
            int x=28+i%2*619,y=100+i/2*77;
            int count=p.Bag.Count(g=>g.Set==set&&(slotFilter==0||g.Slot==slotFilter));
            Button("",x,y,606,69,()=>{typeFilter=(int)set;offset=glyph=filter=0;Glyphs();},i==typeFilter);
            ImageAt(GlyphIcon(set),x+11,y+8,53,53);
            Text(set.ToString(),x+77,y+4,241,32,22,Gold);
            Text($"{set.Pieces()} pieces    •    {Book.SetBenefits[i]}",x+77,y+35,396,27,17,Cream);
            Text(count.ToString(),x+493,y,91,69,23,count>0?Green:Dim,true);
        }
        Text(slotFilter==0?"All slots":"Only slot "+slotFilter,50,642,344,52,20,Dim);
        Button("All types",488,643,304,54,()=>{typeFilter=-1;offset=glyph=filter=0;Glyphs();},true);
    }
    void BagTiles()
    {
        Box(445,99,366,596);
        Button(typeFilter==-1?"All types   ›":(War.Set)typeFilter+"   ›",458,114,180,49,Types,typeFilter!=-1,size:18);
        Button(new[]{"All","Favorites","Locked","Free","Epic +"}[filter]+"   ›",647,114,150,49,()=>{
            filter=(filter+1)%5;offset=glyph=0;Glyphs();
        },filter!=0,size:17);
        var list=p.Bag.Where(x=>(slotFilter==0||x.Slot==slotFilter)&&(typeFilter<0||(int)x.Set==typeFilter)&&
            (filter switch{1=>x.Favorite,2=>x.Locked,3=>x.Owner==0,4=>x.Grade>=Grade.Epic,_=>true}))
            .OrderBy(g=>g.Set).ThenBy(g=>g.Slot).ThenByDescending(g=>g.Grade).ThenByDescending(g=>g.Stars)
            .ThenByDescending(g=>g.Level).ThenByDescending(g=>g.Id).ToList();
        int index=list.FindIndex(g=>g.Id==glyph);
        if(index>=0)offset=index/GlyphPage*GlyphPage;
        offset=Math.Clamp(offset,0,Math.Max(0,(list.Count-1)/GlyphPage*GlyphPage));
        if(index<0)glyph=list.ElementAtOrDefault(offset)?.Id??0;
        Text((slotFilter==0?"All slots":"Slot "+slotFilter)+"   •   "+list.Count+(list.Count==1?" glyph":" glyphs"),459,169,206,42,17,Dim);
        Button("Reset",672,168,124,43,()=>{slotFilter=filter=offset=glyph=0;typeFilter=-1;Glyphs();},size:16);
        for(int i=0;i<Math.Min(GlyphPage,list.Count-offset);i++){
            int x=460+i%4*85,y=221+i/4*100;
            var g=list[i+offset];bool active=g.Id==glyph;
            var b=Button("",x,y,79,93,()=>{glyph=g.Id;Glyphs();});
            b.AddThemeStyleboxOverride("normal",Style(new(active?"604622":"0c1a29"),active?Gold:Quality(g),active?3:1,6));
            ImageAt(GlyphIcon(g.Set),x+8,y+6,63,63);
            Fill(x+3,y+3,21,22,new("020b15f0"));
            Text(g.Slot.ToString(),x+2,y+1,23,26,16,Cream,true);
            Fill(x+41,y+48,34,21,new("020b15f0"));
            Text("+"+g.Level,x+41,y+47,34,23,15,Quality(g),true);
            StarRow(x+39-(g.Stars-1)*5.5f,y+80,g.Stars,4);
            if(g.Owner!=0)Portrait(p.Unit(g.Owner).Kind,x+51,y+4,24,p.Unit(g.Owner).School,p.Unit(g.Owner).Awakened);
            if(g.Locked)ImageAt("mark-lock",x+5,y+46,21,21);
            if(g.Favorite)Medal(x+14,y+35,8,true);
            if(active)Trim(x-2,y-2,83,97,19);
        }
        if(list.Count==0)Text("No matching glyphs",465,333,329,67,21,Dim,true);
        Button("‹",459,632,80,48,()=>{offset-=GlyphPage;glyph=0;Glyphs();},false,offset>0);
        Text($"{offset/GlyphPage+1} / {Math.Max(1,(list.Count+GlyphPage-1)/GlyphPage)}",550,632,145,48,20,Dim,true);
        Button("›",711,632,85,48,()=>{offset+=GlyphPage;glyph=0;Glyphs();},false,offset+GlyphPage<list.Count);
    }
    void GlyphSource()
    {
        int region=typeFilter<0?0:Array.FindIndex(Book.Regions,r=>(int)r.Set==typeFilter);
        var target=new Trip(Mode.Campaign,region,Math.Max(1,slotFilter));
        bool open=target.Open(p);
        ImageAt(GlyphIcon(target.Set),1000,147,80,80);
        Text($"{target.Set}    •    Slot {target.Stage}",842,235,398,43,25,Gold,true);
        Text($"{target.Set.Pieces()} pieces    •    {Book.SetBenefits[(int)target.Set]}",842,278,398,34,18,Aqua,true);
        JewelLine(1040,331,173);
        Text("Possible main stats",843,346,396,37,19,Amber,true);
        Text(string.Join("   •   ",Glyph.Allowed[target.Stage-1].Select(s=>s.Label())),848,385,385,65,19,Cream,true)
            .AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Text(Book.Regions[region].Name+"    /    "+target.Stage,841,462,400,34,19,Dim,true);
        Text(target.Title,840,495,402,40,22,Cream,true);
        Text(open?"Stage number matches slot on stages 1–6":$"Normal clears required    •    {target.Index}",842,539,396,35,17,Dim,true);
        Button(open?"Choose party":"Continue campaign",874,595,333,62,()=>{
            tier=0;area=open?region:Math.Min(Book.Regions.Length-1,p.Frontier(0)/7);
            if(open)Choose(target);else Map();
        },true);
    }
    void Substats(Glyph g,int x,int y,int width,int stride)
    {
        Text($"SUBSTATS   {g.Lines.Count}/4",x,y,width,26,16,Gold);
        string other=g.Innate!=null?"Innate   •   "+g.Innate:
            g.Lines.Count==4&&g.Level<12?$"One improves at +{(g.Level/3+1)*3}":"";
        if(other!="")Text(other,x+133,y,width-133,26,15,Aqua,true);
        for(int i=0;i<4;i++){
            int left=x+(i%2)*(width/2),top=y+27+i/2*stride;
            var line=g.Lines.ElementAtOrDefault(i);
            Fill(left,top,width/2-4,stride-2,new(line!=null?"18364a":"101f30"));
            Fill(left,top,3,stride-2,line!=null?Aqua:new("526475"));
            if(line==null){
                int unlock=3*(g.Level/3+1+i-g.Lines.Count);
                Text($"Unlocks at +{unlock}",left+11,top,width/2-18,stride-2,16,Dim);
            }else{
                Text(line.Stat.Label().TrimEnd('%'),left+10,top,width/2-73,stride-2,17,Cream);
                string suffix=line.Stat==Stat.Speed?"":"%";
                Text("+"+line.Value+suffix,left+width/2-64,top,58,stride-2,18,Green,true);
            }
        }
    }
    void BagDetail(Glyph g)
    {
        ImageAt(GlyphIcon(g.Set),846,116,62,62);
        Text($"{g.Set}   +{g.Level}",921,107,312,46,25,Quality(g));
        Text($"{g.Grade}  •  Slot {g.Slot}",922,150,203,30,17,Cream);
        StarRow(1133,165,g.Stars,7);
        Text($"{g.Set.Pieces()} pieces   •   {Book.SetBenefits[(int)g.Set]}",847,184,390,32,18,Aqua);
        Text($"{g.Main.Label()}   +{g.Value}",847,218,200,42,25,Gold);
        Text(g.Level<15?$"At +15    +{g.ValueAt(15)}":"At maximum",1058,219,179,39,17,Dim,true);
        Substats(g,847,253,387,29);
        var (current,after)=p.Compare(unit,g,g.Owner==unit);
        string[] stats=["HP","ATK","DEF","SPD","Crit","DMG","Res","Acc"];
        int[] changes=[after.Max-current.Max,after.Atk-current.Atk,after.Def-current.Def,after.Speed-current.Speed,
            after.Crit-current.Crit,after.Damage-current.Damage,after.Resist-current.Resist,after.Accuracy-current.Accuracy];
        var diff=changes.Select((n,i)=>n==0?"":$"{stats[i]} {n:+0;-0}").Where(t=>t.Length>0);
        var lost=current.Sets.Keys.Where(s=>current.Sets[s]>after.Sets.GetValueOrDefault(s));
        var gained=after.Sets.Keys.Where(s=>after.Sets[s]>current.Sets.GetValueOrDefault(s));
        string setDelta=string.Join("   ",lost.Select(s=>"−"+s).Concat(gained.Select(s=>"+"+s)));
        string action=g.Owner==unit?"On removal":"On equip";
        Text(setDelta==""?action:action+"   •   "+setDelta,844,350,393,27,16,lost.Any()?new("ffa189"):Amber,true);
        Text(string.Join("    ",diff.DefaultIfEmpty("No stat change")),843,376,393,45,16,changes.Any(n=>n<0)?Cream:Green,true)
            .AutowrapMode=TextServer.AutowrapMode.WordSmart;
    }
    void SlotDetail(Ally a,int slot)
    {
        var g=p.Worn(a.Id).SingleOrDefault(i=>i.Slot==slot);
        Reset("glyph-slot",true);
        Fill(0,0,1280,720,new("040916cd"));
        Inlay(257,81,766,561);
        Text($"{a.Name}    •    Slot {slot}",278,111,722,50,29,Gold,true);
        JewelLine(640,184,327);
        if(g==null){
            Text("Empty slot",303,239,674,67,27,Cream,true);
            Text("Possible main stats",297,327,686,38,21,Amber,true);
            Text(string.Join("   •   ",Glyph.Allowed[slot-1].Select(s=>s.Label())),299,373,682,75,20,Cream,true);
        }else{
            ImageAt(GlyphIcon(g.Set),327,214,103,103);
            Text($"{g.Grade} {g.Set}   +{g.Level}",466,211,492,42,26,Quality(g));
            StarRow(476,275,g.Stars);
            Text($"{g.Main.Label()}  +{g.Value}",466,297,450,42,23,Gold);
            Text($"{g.Set.Pieces()} pieces   •   {Book.SetBenefits[(int)g.Set]}",328,352,631,36,21,Aqua);
            Substats(g,327,395,624,38);
        }
        Button("‹   Compare drop",433,537,414,65,()=>InspectDrop(inspected,wearer),true);
    }
}
