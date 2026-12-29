using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record SnowOutcome(int Prey,int[] Party,bool Success,bool Wounded);
    public SnowOutcome? SnowStudy;

    float ScentKill(Casting c)
    {
        if(SnowStudy is not {} state)return c.Contact;
        c.Beats(.71f,1.02f,1.74f,2.47f);
        var f=c.Stage(0,c.Source);
        var fallen=W(Places[state.Prey]-c.Source);
        var forward=fallen.Normalized();
        var side=forward.Cross(SZ);
        var nose=forward*1.27f+SZ*.93f;
        var blood=new Color("c62035");// Toned, so this only names a place on the wheel far from the blood: gold in Fire, sea foam in Water, fel in Dark.
        var hot=new Color("7dff5a");
        Brief(f.Floor("Loss",fallen+SZ*.08f,2.22f,blood,Surface.Fracture,.89f),.28f,1.24f,.26f);
        for(int i=-1;i<=1;i++){
            Vector3 Ribbon(float u)=>fallen.Lerp(nose,u)+HcCam(c)*2.28f*Crest(u)+SZ*(.26f*(1-u)+.61f*Crest(u))+
                side*(Crest(u)*(i*.66f+.56f*MathF.Sin(u*7)));
            for(int j=0;j<16;j++){
                var start=.74f+.048f*j+.035f*i;
                Brief(f.Streak("Scent",Ribbon(j/17f),Ribbon((j+2)/17f),.31f,i==0?hot:blood,.86f),start,.24f,.4f);
                Brief(f.Light("Drop",Ribbon(j/17f),.45f,blood,Surface.Smoke,.8f),start,.28f);
            }
        }
        Brief(f.Light("Inhale",nose,1.88f,hot,Surface.Starburst,.82f),1.53f,.35f,.2f);
        for(int i=-1;i<=1;i+=2){
            var eye=nose+side*(.21f*i)+SZ*.14f;
            Brief(f.Light("Eye",eye,.54f,hot,Surface.Spark,.98f),1.6f,.49f);
            Brief(f.Streak("Muscle",eye,eye-forward*2.4f+side*i*.45f,.41f,hot,.95f),1.64f,.53f,.4f).Travel=-forward*.86f;
        }
        Brief(f.Floor("Lift",SZ*.1f,3.4f,hot,Surface.Wave,.88f),1.65f,.61f,.24f);
        return 1.02f;
    }

    float EmberPounce(Casting c)
    {
        c.Beats(.52f,.85f,1.56f,2.28f);
        GiantLens(c,false);
        var f=c.Stage(0,c.Centre);
        var d=HcCam(c);var x=SZ.Cross(d);
        var (_,forward,left)=HcFrame(c);
        var guard=HcChest(c,c.Marks[0])+d*.46f;
        var red=new Color("cb3822");var gold=new Color("fff093");
        if(SnowStudy is {Success:true}){
            var tear=guard+SZ*1.65f+x*1.34f;
            var ward=HcRide(f,"Guard",HcBend(guard,tear,SZ*.47f),.13f,.71f,.32f);
            for(int i=0;i<8;i++){
                float a=i*MathF.PI/4;
                Vector3 Shell(float b)=>guard+(x*MathF.Cos(b)+SZ*MathF.Sin(b))*.92f;
                var facet=On(f.Streak("Scale",Shell(a),Shell(a+.8f),.32f,gold,.97f),ward);
                HcGrow(facet,.19f,.21f,1.07f,.07f);
            }
            var hook=guard-x*1.6f-SZ*.71f;
            Scored(f,"Pick",[hook,guard+SZ*.3f,guard-x*.41f,tear],.19f,red,.57f,.44f,.22f,Surface.Plasma);
            Slivers(f,tear,x,1.29f,10,gold,1.01f,.14f);
            HcWake(f,"Haste",HcBend(tear,W(c.Source-c.Centre)+SZ*.84f,d*.93f),1.48f,.54f,16,.8f,gold,red);
        }
        for(int n=0;n<2;n++){
            int sign=n==0?1:-1;float h=1.2f+.26f*n;
            for(int j=-1;j<=1;j++){
                Vector3 Cut(float u)=>guard+x*(sign*3.45f*(u-.49f)+j*.43f)+SZ*(1.37f-2.05f*u+.22f*j)+d*(.64f*Crest(u));
                var points=Enumerable.Range(0,12).Select(k=>Cut(k/11f)).ToArray();
                Scored(f,"Cut",points,.101f,red,h-.12f,.26f,.21f,Surface.Plasma);
                for(int i=0;i<10;i++)Brief(f.Streak("Fire",points[i],points[i+2],.45f,gold,.92f),h-.12f+.026f*i,.23f);
                Slivers(f,Cut(1),forward+left*j,.94f,4,red,h+.09f,.1f);
            }
            HcBurst(c,HcWorld(c.Marks[0]),h,.84f,5);
        }
        Quake(c,1.46f,.094f,.14f);
        return .85f;
    }

    float SnowSprint(Casting c)
    {
        c.Beats(.48f,1.03f,1.76f,2.61f);
        var f=c.Stage(0,c.Centre);
        var dir=K9Dir(c);
        var side=Vector3.Up.Cross(dir);
        var ice=new Color("6affcf");var cold=new Color("8fd060");
        Vector3 Course(float t){
            float outwards=Ease(t,.27f,1.59f);
            float back=Ease(t,1.69f,2.57f);
            return c.Source.Lerp(c.Centre-dir*.85f,outwards*(1-back))+
                side*(2.09f*Crest(outwards)-1.8f*Crest(back))+Vector3.Up*(.63f*Crest((t-1.11f)/.6f));
        }
        Perform(c,2.59f,Course,t=>new Basis(Vector3.Up,.41f*Crest((t-.23f)/1.21f)+MathF.PI*Ease(t,1.55f,1.81f)*(1-Ease(t,2.41f,2.57f))));
        HuntingStride(c,.15f,2.54f,1.77f);
        for(int i=0;i<14;i++){
            float t=.24f+.085f*i;
            var foot=W(Course(t)-c.Centre)+W(side)*(.34f*(2*(i%2)-1));
            Brief(f.Floor("Track",foot with {Z=.09f},1.25f,ice,Surface.Pawprint,.82f),t,.5f);
            Brief(f.Light("Snow",foot+SZ*.51f,1.78f,ice,Surface.Smoke,.73f),t,.61f,.3f).Travel=-W(dir)*.94f;
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            for(int j=0;j<5;j++){
                Vector3 CrestLine(float u)=>W(Course(1.05f)-c.Centre).Lerp(p,u)+SZ*(.25f+j*.28f*Crest(u))
                    +W(side)*(.14f*(j-2))+W(dir)*(.84f*Crest(u));
                for(int k=0;k<10;k++)
                    Brief(f.Streak("Bow",CrestLine(k*.09f),CrestLine(k*.09f+.19f),.43f,j%2==0?ice:cold,.92f),1.03f+k*.053f,.28f);
            }
            HcBurst(c,HcWorld(m),1.60f,1.09f,6);
            Brief(f.Light("Spray",p,2.83f,ice,Surface.Smoke,.81f),1.56f,.63f,.3f).Travel=SZ*1.29f;
        }
        if(SnowStudy is {} state){
            var drain=HcChest(c,state.Prey);
            var origin=W(Course(1.92f)-c.Centre)+SZ*.82f;
            HcWake(f,"Steal",HcBend(drain,origin,SZ*.95f),1.61f,.31f,9,.72f,ice,cold);
            foreach(int ally in state.Party){
                var to=HcChest(c,ally);
                HcWake(f,"Slipstream",HcBend(origin,to,HcCam(c)*.88f),1.88f,.43f,11,.76f,ice,cold);
                Brief(f.Floor("Wind",to with {Z=.11f},2.8f,ice,Surface.Wave,.96f),2.26f,.44f,.17f);
            }
        }
        return 1.03f;
    }

    float WhiteFang(Casting c)
    {
        c.Beats(.68f,1.01f,1.74f,2.53f);
        var f=c.Stage(0,c.Centre);
        var (_,v,side)=HcFrame(c);
        var start=W(c.Source-c.Centre)+v*1.51f+SZ*1.04f;
        var face=HcCam(c);var across=SZ.Cross(face);
        var end=HcChest(c,c.Marks[0]);
        var pale=new Color("fff7cd");var ice=new Color("79bddd");
        HcCharge(f,c,start,ice,pale,.83f);
        var cold=Brief(f.Light("Condensation",start,2.69f,pale,Surface.Smoke,.81f),.1f,.98f,.17f);
        cold.Travel=SZ*.54f;
        var flight=HcBend(start,end,SZ*1.17f+face*2.84f+across*1.29f);
        var carrier=HcRide(f,"Lunar tooth",flight,.34f,1.01f,.59f,v);
        HcLamp(carrier,c,ice,2.64f,.68f,.27f,1.71f);
        for(int i=0;i<4;i++){
            float a=-1.76f+.65f*i;
            Vector3 Bend(float t)=>v*t+SZ*(.27f-.25f*t*t);
            var part=Forged(f,carrier,"Ivory",[Bend(a),Bend(a+.19f),Bend(a+.42f),Bend(a+.69f)],side,'J',.31f-i*.072f,new Color("92afc5"),Surface.Ivory);
            HcGrow(part,.39f+.077f*i,.19f,1.86f-.073f*i,.04f);
            var ridge=On(f.Streak("Edge",start+Bend(a),start+Bend(a+.73f),.58f,ice,.94f),carrier);
            HcGrow(ridge,.39f+.077f*i,.21f,1.92f-.073f*i,.071f);
            Slivers(f,end-v*(.56f*(3-i))+SZ*(.37f*(3-i)),v,1.01f,6,pale,1.81f-.068f*i,.126f);
        }
        HcWake(f,"Vapor",flight,1.01f,.59f,17,.96f,pale,ice);
        float mark=SnowStudy is {Success:true}?1.04f:1.72f;
        var at=end+face*.54f+SZ*.93f;
        for(int i=-1;i<=1;i+=2){
            var barb=at+across*i*1.07f+SZ*.93f;
            Scored(f,"Mark",[at-SZ*.68f,barb,at+SZ*.26f],.195f,new Color("ff983d"),mark,.16f,.83f,Surface.Mint);
            Brief(f.Streak("Cut",at-SZ*.61f,barb,.46f,pale,.94f),mark+.09f,.88f);
        }
        Brief(f.Light("Shear",end,3.56f,pale,Surface.Starburst,.93f),1.57f,.36f,.21f);
        HcBurst(c,HcWorld(c.Marks[0]),1.6f,1.24f,10);
        return 1.01f;
    }

    float LongWinter(Casting c)
    {
        c.Beats(.68f,1.09f,1.8f,2.66f);
        GiantLens(c,false);
        var f=c.Stage(0,c.Centre);
        var (_,v,side)=HcFrame(c);
        var source=W(c.Source-c.Centre)+v*1.46f+SZ*1.02f;
        var foot=SZ*.093f;
        var ink=new Color("311952");var rim=new Color("d3c5ff");
        var axis=SZ.Cross(HcCam(c));
        Vector3 Slot(float t)=>source.Lerp(foot,t) with {Z=.09f+.94f*MathF.Pow(1-t,6)};
        for(int i=-1;i<=1;i++){
            var seam=Enumerable.Range(0,13).Select(k=>Slot(k/12f)+side*(i*.22f+.18f*MathF.Sin(k*2))).ToArray();
            Scored(f,"Night",seam,.092f,ink,.12f,.87f,.94f,Surface.Plain);
            for(int j=0;j<11;j++)Brief(f.Streak("Creep",seam[j],seam[j+2],.29f,rim,.73f),.16f+.078f*j,.45f);
        }
        Brief(f.Floor("Under ice",foot,5.39f,ink,Surface.Veil,.98f),.83f,1.8f,.17f).Blend=Blend.Alpha;
        Brief(f.Floor("Mouth",foot+SZ*.019f,5.07f,rim,Surface.Fracture,.96f),.94f,1.77f,.21f);
        bool weak=SnowStudy is {Wounded:true};
        for(int j=-1;j<=0;j++)
        for(int i=-1;i<=1;i+=2){
            var root=foot+axis*i*1.49f+HcCam(c)*j*.79f;
            var hub=f.Hub("Wedge",root);
            float rise=1.05f+.063f*(j+1);
            hub.Path.AddRange([root-SZ*3,root-SZ*3,root,root-axis*i*.29f,root,root-SZ*3]);
            hub.PathAt.AddRange([0,rise,rise+.25f,1.6f,1.94f,2.31f]);
            hub.Hinge=SZ.Cross(axis);
            hub.Turn.AddRange([(0,0),(rise+.25f,i*19),(1.6f,-i*28),(1.89f,-i*22),(2.14f,0)]);
            var peak=SZ*((weak?2.72f:1.99f)-Math.Abs(j)*.53f)-axis*i*.35f;
            var elbow=peak*.57f+axis*i*.25f;
            Forged(f,hub,"Ice rib",[-SZ*.84f,SZ*.4f,elbow,peak*.89f,peak],HcCam(c),'J',.31f,new Color("715597"),Surface.Runestone);
            for(int k=0;k<3;k++){
                var low=peak*(.09f+.14f*k)+HcCam(c)*.12f;
                var tip=low+axis*i*(.91f-.18f*k)+SZ*(.88f+.12f*k);
                var crystal=On(f.Limb("Fractured spur",root+low,root+tip,.45f-.064f*k,
                    k==1?ink:new Color("8b9ccc"),Surface.Runestone,kind:Shape.Cone),hub);
                crystal.Natural=true;crystal.Segments=5;
                On(f.Streak("Rime",root+low+HcCam(c)*.21f,root+tip,.23f,rim,.91f),hub);
            }
            var haze=Brief(f.Light("Hoar",root+SZ*.42f,2.07f,rim,Surface.Smoke,.63f),rise-.17f,1.29f,.23f);
            haze.Travel=SZ*.69f;
            var edge=HcCam(c)*.29f;
            Vane(f,hub,"Knife",[edge-SZ*.45f,edge+peak*.61f,edge+peak],HcCam(c),.11f,rim,Surface.Mint);
            On(f.Streak("Flint",root+edge,root+edge+peak,.41f,rim,.94f),hub);
            Slivers(f,root+SZ*.23f,axis*i,.86f,5,ink,1.27f+.03f*j,.13f);
            Scored(f,"Branch",[foot,root,root+axis*i*.71f+side*.43f,root+axis*i*1.34f],.122f,rim,1.69f,.51f,.49f,Surface.Plasma);
        }
        HcBurst(c,HcWorld(c.Marks[0]),1.6f,1.25f,9);
        Quake(c,1.6f,weak?.176f:.108f,.19f);
        return 1.09f;
    }
}
