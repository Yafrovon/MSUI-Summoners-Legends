using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    // Anchors on the 1002 x 668 continent charts, keyed by permanent source ID.
    static readonly Vector2[] RegionPins=[
        new(465,475),new(586,334),new(457,375),new(424,73),new(475,401),
        new(436,148),new(413,525),new(467,206),new(560,369),new(417,211),
        new(532,355),new(544,473),new(432,319),new(471,519),new(508,277),
        new(536,315),new(466,210),new(537,495),new(477,187),new(535,246),
        new(415,385),new(478,567),new(558,444),new(568,438),new(549,506),
        new(442,462),new(566,577),new(549,214),new(489,418),new(606,256),
        new(545,547),new(510,552),new(509,183),new(503,440),new(506,143),
        new(510,514),new(536,143),new(586,164),new(429,573),new(577,142)];

    void OpenAtlas()
    {
        bool west=Kalimdor.Contains(Book.SourceArea(area));
        int index=Enumerable.Range(0,area).Count(i=>Kalimdor.Contains(Book.SourceArea(i))==west);
        Atlas(west,index/7*7);
    }

    void Leader(Vector2 pin,Vector2 end,bool reached)
    {
        Drawing(0,0,c=>{
            Color ink=reached?Gold:new("c4c2b6");
            c.DrawLine(pin,end,new("251607"),5,true);
            c.DrawLine(pin,end,ink,2,true);
            c.DrawCircle(pin,8,new("311907"),true,-1,true);
            c.DrawCircle(pin,5,ink,true,-1,true);
        });
    }

    void Atlas(bool west,int start)
    {
        Reset("atlas");
        Chart(west?"kalimdor":"azeroth");
        var regions=Enumerable.Range(0,Book.Regions.Length).Where(i=>Kalimdor.Contains(Book.SourceArea(i))==west).ToArray();
        Button("Eastern Kingdoms",825,104,236,54,()=>Atlas(false,0),!west,true,19);
        Button("Kalimdor",1068,104,191,54,()=>Atlas(true,0),west);
        int frontier=Math.Min(Book.Regions.Length-1,p.Frontier(tier)/7);
        var visible=regions.Skip(start).Take(7).ToArray();
        Vector2 Anchor(int id)=>RegionPins[Book.SourceArea(id)]*new Vector2(873f/1002,592f/668)+new Vector2(-10,72);
        // Separate the labels from nearby pins, keeping north-to-south order on each bank.
        foreach(bool left in new[]{true,false}){
            var bank=visible.Where(id=>(Anchor(id).X<435)==left).OrderBy(id=>Anchor(id).Y).ToArray();
            int last=74;
            for(int i=0;i<bank.Length;i++){
                int id=bank[i];
                var pin=Anchor(id);
                int y=Math.Clamp((int)pin.Y,last+68,568-(bank.Length-1-i)*68);
                last=y;
                int x=left?17:545;
                bool open=new Trip(Mode.Campaign,id,1,tier).Open(p);
                Leader(pin,new(left?x+240:x,y),open);
                Button("",x,y-29,242,58,()=>{area=id;Map();},id==frontier);
                Text(Book.Regions[id].Name,x+4,y-27,234,54,19,open?Cream:Dim,true);
            }
        }
        foreach(var (id,i) in visible.Select((id,i)=>(id,i))){
            int y=174+i*64,done=p.ClearedAt(id,tier);
            var region=Book.Regions[id];
            Button("",825,y,434,58,()=>{area=id;Map();},id==area);
            ImageAt(GlyphIcon(region.Set),835,y+9,40,40);
            Text($"{id+1}.  {region.Name}",886,y+2,258,30,18,done==7?Green:Cream);
            Text($"{region.Set}   •   {done}/7 stages",887,y+29,254,26,16,Dim);
            Medal(1150,y+28,11,p.RegionStars(id,tier)>0);
            Text($"{p.RegionStars(id,tier)}/21",1167,y,77,58,18,Gold,true);
        }
        Button("‹",825,635,74,57,()=>Atlas(west,start-7),false,start>0,30);
        Text($"{Tiers[tier]}   •   {p.Progress[tier]}/{Book.Regions.Length*7}",905,635,272,57,20,Gold,true);
        Button("›",1184,635,75,57,()=>Atlas(west,start+7),false,start+7<regions.Length,30);
        Button($"Continue   ›   {Book.Regions[frontier].Name}",167,627,468,64,()=>{area=frontier;Map();},true);
    }

    int raidArea=20;
    void Raids(int selected)
    {
        bool reuse=page=="raids"&&raidArea==selected;
        raidArea=selected;
        var t=new Trip(Mode.Raid,selected,1,tier);
        Reset("raids",reuse);
        if(!reuse){
            valley=new Valley();AddChild(valley);valley.Setup(media,3,portrait:true,workshop:true);
            bool dragon=selected is 21 or 22;
            valley.AddUnit(-1,t.BossModel,School.Fire,new(1.32f,dragon?1.21f:.99f,0),dragon?1.35f:1.85f,1.09f,true);
            if(selected==25){
                // The tentacle crown opens far wider in idle than in the bind pose.
                var crown=valley.Figures[-1];
                crown.Scale=Vector3.One*.52f;
                crown.Position+=Vector3.Up*.31f;
                crown.RotationDegrees=new(24,0,0);
            }
            if(dragon)valley.AddChild(new OmniLight3D{Position=new(.64f,1.97f,1.36f),OmniRange=3.2f,
                LightColor=new("ffe4cb"),LightEnergy=2.3f});
        }
        Fill(0,0,818,720,new("071624"));
        // Crop the same ocean margins from each chart to keep both landmasses visible.
        void Continent(string art,int x,string title){
            if(media.Texture(art) is {} atlas){
                var land=new AtlasTexture{Atlas=atlas,Region=new Rect2(302,0,464,668),FilterClip=true};
                Put(new TextureRect{Texture=land,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
                    MouseFilter=MouseFilterEnum.Ignore},x,80,408,640);
            }
            Wash(x,80,408,144,"06101bf9","06101b00");
            Wash(x,590,408,130,"07162400","071624e6");
            Text(title,x,90,408,49,25,Gold,true);
            JewelLine(x+204,141,131);
        }
        Continent("kalimdor",0,"Kalimdor");
        Continent("azeroth",408,"Eastern Kingdoms");
        Fill(407,80,2,640,new("7c5827"));
        Fill(816,80,2,640,Amber);
        AdventureBar();
        // Shared entrances at Blackrock and Ahn'Qiraj fan out to separate targets.
        void Site(int id,int x,int y,int px,int py){
            var raid=new Trip(Mode.Raid,id,1,tier);
            bool active=id==selected,won=p.Wins.Contains(raid.Key),open=raid.Open(p);
            Leader(new(px,py),new(x,y),open);
            void Pick()=>Raids(id);
            MapSeal(x,y,"",true,active,won,!open,Pick);
            Button("",x-90,y+38,180,51,Pick,active);
            Text(raid.Title,x-89,y+38,178,51,18,active?Gold:won?Green:open?Cream:Dim,true);
        }
        Site(21,260,333,233,518);
        Site(24,112,451,108,672);
        Site(25,284,592,108,672);
        Site(26,649,221,654,213);
        Site(22,710,371,577,489);
        Site(20,513,374,577,489);
        Site(23,648,584,590,605);

        Wash(818,80,462,149,"391e2afa","170f1900");
        Wash(818,344,462,86,"07132100","071321");
        Fill(818,430,462,290,new("071321"));
        Trim(824,86,450,628,31);
        Text(t.Title,837,85,422,54,29,Gold,true);
        Difficulties(839,142,421,()=>Raids(selected));
        Text($"{t.BossName}   •   Lv {t.Level}",840,391,418,41,25,Gold,true);
        Text("3 squads of 3   •   5 waves",841,431,416,31,18,Dim,true);
        Text("At half health\n"+Battle.RaidPhases[selected-20],840,464,418,48,17,Cream,true)
            .AutowrapMode=TextServer.AutowrapMode.WordSmart;
        JewelLine(1048,523,183);
        ImageAt(GlyphIcon(t.Set),845,538,40,40);
        Text(t.Set+"   •   All slots",897,537,193,35,17,Gold);
        Text(Glyph.RaidOdds(tier),843,581,410,30,17,Dim,true);
        var looks=Book.RaidLooks[selected-20];
        ImageAt("mark-look",1097,538,40,40);
        Text($"{looks.Count(p.Skins.Contains)}/{looks.Length} looks",1143,537,120,35,17,Gold,true);
        int gate=56+(selected-20)*7;
        string label=t.Open(p)?"Select squads   ›":p.Progress[0]<gate?$"Normal clears   {p.Progress[0]} / {gate}":$"Clear {Tiers[tier-1]} first";
        Button(label,840,624,419,66,()=>Choose(t),true,t.Open(p));
    }
}
