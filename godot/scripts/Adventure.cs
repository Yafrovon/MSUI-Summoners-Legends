using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    // The activity bar stays in place across the five destination screens.
    // A dungeon's Tier is its floor index. Never carry it into difficulty tabs.
    void ReturnToDestination()
    {
        switch(trip.Mode){
            case Mode.Campaign:OpenRegion();break;
            case Mode.Dungeon:ReturnToFloors();break;
            case Mode.Raid:tier=trip.Tier;Raids(trip.Area);break;
            case Mode.Sanctuary:tier=trip.Tier;Sanctuaries();break;
            case Mode.Arena:Arena();break;
            default:if(trip.Mode==Mode.World)tier=trip.Tier;Challenges();break;
        }
    }

    void AdventureBar()
    {
        MenuBar();
        Button(page=="atlas"?"‹  Region":"‹  Camp",18,12,134,54,page=="atlas"?Map:Home);
        void Tab(int index,string name,string icon,Action go,bool active)
        {
            int x=174+index*218;
            var b=Button("",x,5,216,72,go);
            b.AddThemeStyleboxOverride("normal",new StyleBoxEmpty());
            if(active){
                Wash(x,4,216,72,"9a482000","c06523b5");
                Fill(x+3,74,210,3,Gold);
                Drawing(x+108,77,c=>Diamond(c,Vector2.Zero,10,6,Gold));
            }
            ImageAt("mark-"+icon,x+14,20,40,40);
            Text(name,x+59,9,151,61,22,active?Gold:Cream,true);
        }
        Tab(0,"Scenario","adventure",Map,page is "map" or "atlas");
        Tab(1,"Dungeons","expeditions",Modes,page=="floors");
        Tab(2,"Raids","look",()=>Raids(raidArea),page=="raids");
        Tab(3,"Sanctuaries","circle",Sanctuaries,page=="sanctuaries");
        Tab(4,"Challenges","trophy",Challenges,page=="challenges");
    }

    void Difficulties(int x,int y,int width,Action redraw)
    {
        int step=(width+6)/3;
        for(int i=0;i<Tiers.Length;i++){
            int id=i;
            Button(Tiers[i],x+step*i,y,step-6,51,()=>{tier=id;redraw();},tier==id,size:20);
        }
    }

    void Chart(string texture)
    {
        Fill(0,0,1280,720,new("081624"));
        ImageAt(texture,-10,72,873,592);
        Wash(0,79,810,102,"050d19af","050d1900");
        Wash(0,492,810,176,"0a132000","081624");
        Wash(710,80,104,586,"08162400","081624",true);
        Fill(807,80,473,640,new("081624"));
        Wash(807,80,473,640,"28475c9e","07131e00");
        Fill(805,80,2,640,new("b08c55"));
        Trim(811,85,464,630,28);
        AdventureBar();
    }

    void MapLock(int x,int y)
    {
        Drawing(x,y,c=>{
            c.DrawCircle(Vector2.Zero,14,new("071422"),true,-1,true);
            c.DrawCircle(Vector2.Zero,13,new("baa07a"),false,1,true);
            c.DrawArc(new(0,-3),5,Mathf.Pi,Mathf.Tau,16,Cream,2.5f,true);
            c.DrawRect(new(-7,-3,14,11),Cream);
            c.DrawCircle(new(0,1),2,new("432e1f"));
            c.DrawLine(new(0,1),new(0,5),new("432e1f"),2);
        });
    }

    // Round map targets have a wider invisible hit area. A single action owns
    // both the artwork and the corresponding row in the stage list.
    void MapSeal(int x,int y,string number,bool boss,bool active,bool cleared,bool locked,Action go)
    {
        int r=boss?33:27;
        var b=Button("",x-39,y-39,78,78,go);
        foreach(string state in new[]{"normal","hover","pressed"})b.AddThemeStyleboxOverride(state,new StyleBoxEmpty());
        var seal=Drawing(x,y,c=>{
            Color rim=active?Gold:cleared?Aqua:locked?new("aa9b80"):Amber;
            if(active){
                for(int i=0;i<8;i++)c.DrawCircle(Vector2.Zero,r+5+i*2,new("ffba301a"));
                Diamond(c,new(0,-r-17),11,14,new("552606"));
                Diamond(c,new(0,-r-18),9,11,Gold);
            }
            c.DrawCircle(new(0,3),r+4,new("170f0ad4"),true,-1,true);
            c.DrawCircle(Vector2.Zero,r+2,rim,true,-1,true);
            c.DrawCircle(Vector2.Zero,r,new("221819"),true,-1,true);
            c.DrawCircle(Vector2.Zero,r-3,new(boss?"84291c":active?"ad4718":cleared?"12535b":"26303b"),true,-1,true);
            c.DrawArc(Vector2.Zero,r-4,0,Mathf.Tau,48,rim,1,true);
            foreach(int side in new[]{-1,1})Diamond(c,new(side*(r+1),0),7,4,rim);
            if(boss){
                // Ivory skull cut into the red boss seal.
                c.DrawCircle(new(0,-4),15,Cream,true,-1,true);
                c.DrawRect(new(-9,6,18,10),Cream);
                foreach(int side in new[]{-1,1}){
                    c.DrawCircle(new(side*6,-3),4.6f,new("461710"),true,-1,true);
                    c.DrawLine(new(side*3,11),new(side*3,16),new("461710"),2);
                }
                Diamond(c,new(0,5),2,3,new("461710"));
            }
            if(b.IsHovered())c.DrawArc(Vector2.Zero,r+6,0,Mathf.Tau,64,Cream,3,true);
        });
        b.MouseEntered+=seal.QueueRedraw;
        b.MouseExited+=seal.QueueRedraw;
        if(!boss)Text(number,x-25,y-27,50,54,27,active?Gold:Cream,true);
        if(locked)MapLock(x+21,y+21);
        if(active){
            var pulse=Drawing(x,y,c=>c.DrawArc(Vector2.Zero,r+4,0,Mathf.Tau,64,new("ffea9f"),2,true));
            var wave=pulse.CreateTween().SetLoops();
            wave.TweenProperty(pulse,"scale",Vector2.One*1.45f,1.4).From(Vector2.One);
            wave.Parallel().TweenProperty(pulse,"modulate:a",0f,1.4).From(.9f);
        }
    }

    void Map()
    {
        Reset("map");
        var region=Book.Regions[area];
        Chart(region.Map);
        Button("World map",21,98,169,54,OpenAtlas);
        if(area<Book.StoryCount)IconButton("mark-chronicle","Stories",621,98,161,54,()=>RoadBook(area));
        Button("‹",825,101,55,55,()=>{area--;Map();},false,area>0,32);
        Button("›",1205,101,55,55,()=>{area++;Map();},false,area+1<Book.Regions.Length,32);
        Text($"REGION  {area+1} / {Book.Regions.Length}",886,91,312,28,15,Dim,true);
        Text(region.Name,883,115,319,47,region.Name.Length>17?24:28,Gold,true);
        Difficulties(825,172,435,Map);

        Vector2[] nodes=area==0?
            [new(489,311),new(382,206),new(330,374),new(369,501),new(620,401),new(686,519),new(132,497)]:
            [new(106,397),new(288,514),new(435,391),new(214,282),new(374,175),new(563,272),new(691,215)];
        int done=p.ClearedAt(area,tier);
        Drawing(0,0,c=>{
            for(int i=1;i<nodes.Length;i++){
                var a=nodes[i-1];var z=nodes[i];
                int steps=Mathf.RoundToInt(a.DistanceTo(z)/14);
                for(int j=1;j<steps;j++){
                    float f=(float)j/steps;
                    var spot=a.Lerp(z,f);
                    // The return to Hogger passes south of the mine.
                    if(area==0&&i==6)spot.Y+=58*Mathf.Sin(Mathf.Pi*f);
                    c.DrawCircle(spot,4.6f,new("371d10de"),true,-1,true);
                    c.DrawCircle(spot,2.7f,i<=done?Gold:new("e2bc89"),true,-1,true);
                }
            }
        });
        for(int i=0;i<7;i++){
            var t=new Trip(Mode.Campaign,area,i+1,tier);
            bool open=t.Open(p),cleared=i<done,next=open&&!cleared&&i==done,boss=i==6;
            int stars=p.StarsFor(t),x=(int)nodes[i].X,y=(int)nodes[i].Y;
            void Enter(){
                if(open){Choose(t);return;}
                if(tier>0&&p.ClearedAt(area,tier-1)<t.Stage)
                    Toast($"Clear {t.Title} on {Tiers[tier-1]} first");
                else{
                    int first=Math.Min(p.Frontier(tier),Book.Regions.Length*7-1);
                    Toast($"Clear {Book.Regions[first/7].Stages[first%7]} on {Tiers[tier]} to advance");
                }
            }
            MapSeal(x,y,t.Stage.ToString(),boss,next,cleared,!open,Enter);
            if(cleared)for(int j=0;j<3;j++)Medal(x+(j-1)*22,y+(boss?35:29),11,j<stars);
            if(boss){
                Box(x-96,y+48,192,36,"401611f2","f0b66b");
                Text(t.Title,x-94,y+48,188,36,17,Gold,true);
            }
            int top=237+i*66;
            Button("",825,top,435,60,Enter,next);
            if(boss)Wash(827,top+2,429,55,"bc321e99","69212400",true);
            Text(t.Stage.ToString(),832,top,43,60,24,boss?Gold:open?Cream:Dim,true);
            Fill(877,top+13,1,34,new("c5995f80"));
            Text(t.Title,891,top+2,273,32,t.Title.Length>20?19:21,boss||next?Gold:open?Cream:Dim);
            Text(boss?"Boss   •   All slots":"Slot "+new[]{"I","II","III","IV","V","VI"}[i],892,top+31,258,26,16,boss?Amber:Dim);
            if(cleared)for(int j=0;j<3;j++)Medal(1166+j*25,top+30,11,j<stars);
            else if(!open)MapLock(1192,top+30);
            else Text("Next",1157,top,76,60,19,Gold,true);
            if(open)Text("›",1225,top,30,60,28,Gold,true);
        }
        Fill(0,589,805,131,new("081624f5"));
        Fill(0,589,805,1,Amber);
        ImageAt(GlyphIcon(region.Set),22,603,48,48);
        Text($"{region.Set}   •   {Book.SetBenefits[(int)region.Set]}",82,599,334,30,18,Gold);
        Text("Common to Rare",82,627,320,26,16,Dim);
        Portrait(region.Native,22,657,48,Book.NativeSchool(area),false);
        Text(Book.Families[region.Native].Name,82,655,314,29,18,Cream);
        Text("Local recruit",82,682,310,25,16,Dim);
        int earned=p.RegionStars(area,tier);
        Medal(498,616,14,true);
        Text($"{earned} / 21 stars",524,593,229,45,21,Gold);
        for(int i=0;i<2;i++){
            int rank=i,need=14+i*7;
            bool claimed=p.Collected(area,tier,rank),ready=!claimed&&earned>=need;
            int x=397+i*198;
            Button("",x,641,189,63,()=>{
                if(p.ClaimRegion(area,tier,rank)){Save();Map();EventSound("open",-5);Toast("Received "+Profile.Prize(tier,rank));}
            },ready,ready);
            RewardArt(Profile.RegionPrize(tier,rank),x+10,654,37);
            Text(ready?"Claim":$"{need} stars",x+53,642,131,28,17,ready?Gold:Dim,true);
            Text(claimed?"Claimed":Profile.Prize(tier,rank),x+49,668,137,30,16,claimed?Green:Cream,true);
        }
    }
}
