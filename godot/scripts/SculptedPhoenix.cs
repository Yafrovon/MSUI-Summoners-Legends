using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    // Install by key after the studies. Keep the earlier experiments callable.
    static void PhoenixStudies()
    {
        foreach(var piece in new Sculptor[]{
            new("book:Astra","fissured heartcoal",(v,c)=>v.Heartcoal(c),0),
            new("book:Calida","solar membrane",(v,c)=>v.SunWard(c),0),
            new("book:Elya","reverse cinderfall",(v,c)=>v.SootRain(c),0),
            new("book:Oriol","wingtip updraft",(v,c)=>v.ReturnWing(c),0),
            new("book:Veyra","collapsing bier",(v,c)=>v.Pyre(c),.136f)
        })ReplaceStudy(piece);
    }
    static void ReplaceStudy(Sculptor piece)
    {
            var old=BookEffects[piece.Key];
            string spare="shelf:"+piece.Key;
            BookEffects.Add(spare,old with {Key=spare});
            BookEffects[piece.Key]=piece;
    }

    // Death exposes a fragile live centre. Never play a return from this event.
    float Heartcoal(Casting c)
    {
        float hit=c.Contact,start=hit-1.39f;
        c.Beats(start+.31f,hit-.54f,hit+.18f,hit+1.1f);
        var f=c.Stage(start,Places[c.Who.Id]);
        // Remain in the fallen slot beyond the preview's last frame, including fast playback.
        const float waiting=5.2f;
        f.Lasts(waiting);
        var face=HcCam(c);var side=SZ.Cross(face);
        var red=Rgb(.97f,.16f,.037f);var amber=Rgb(1,.63f,.08f);
        var black=Rgb(.104f,.061f,.052f);
        Ground(f,Vector3.Zero,2.77f,black,red,false,2.51f);
        var core=SZ*.82f;
        for(int j=0;j<12;j++){
            float a=j*MathF.PI/6;
            var r=side*MathF.Cos(a)+face*MathF.Sin(a);
            var foot=core+r*.29f-SZ*.25f;
            var cap=core+r*.48f+SZ*(.06f+.35f*(1+MathF.Sin(j*4)));
            var shell=f.Hub("Separated clinker",foot);
            shell.Path.Add(foot+r*1.13f+SZ*(1.63f+j*.075f));shell.PathAt.Add(0);
            shell.Path.Add(foot);shell.PathAt.Add(.86f+j*.011f);
            shell.Path.Add(foot+r*.19f-SZ*.15f);shell.PathAt.Add(1.42f);
            HcGrow(On(f.Limb("Carbon husk",foot,cap,.287f,black.Lerp(red,.064f*(j%3)),Surface.Masonry,kind:Shape.Cone),shell),j*.035f,.26f,waiting).Natural=true;
            HcGrow(On(f.Limb("Glowing fault",foot+r*.129f,cap+r*.026f,.048f,red,Surface.Plasma,.84f),shell),.97f+j*.014f,.22f,waiting);
            var grit=f.Ovoid("Clinker dust",foot,SZ,.12f,.22f,black,Surface.Masonry);
            Arc(grit,foot,r*1.18f+SZ*.11f,.54f);
            Brief(grit,1.08f+.021f*j,.76f);
        }
        HcGrow(f.Ovoid("Banked ember",core,SZ,.75f,.95f,amber,Surface.Plasma),.92f,.33f,waiting);
        for(int j=0;j<9;j++){
            float t=1.25f+j*.398f;
            var breath=Brief(f.Light("Heartbeat",core+face*.51f,1.53f,amber,Surface.Flame,.81f),t,.51f,.16f);
            breath.Sparks=(red,19,.96f,.71f);
            HcLamp(f.Hub("Breathing light",core),c,red,3.11f,2.72f,t,t+.37f);
        }
        Kits.Sound(this,133,"impact",c.Clock.Real(hit-.28f),-15);
        return hit-.64f;
    }

    // Seal the ward into the breast. Its application does not trigger a rescue.
    float SunWard(Casting c)
    {
        float hit=c.Contact,start=hit-1.38f;
        c.Beats(start+.42f,hit-.62f,hit+.15f,hit+.9f);
        var f=c.Stage(start,c.Centre);
        var (hand,forward,side)=HcFrame(c);
        var eye=HcCam(c);var x=eye.Cross(SZ);
        var gold=Rgb(1,.66f,.17f);var pearl=Rgb(1,.94f,.71f);var umber=Rgb(.41f,.17f,.04f);
        var center=HcChest(c,c.Marks[0]);
        HcCharge(f,c,hand,gold,pearl,.59f);
        Brief(f.Floor("Nest",center-SZ*(center.Z-.08f),2.6f,gold,Surface.Slipstream,.67f),.48f,1.97f,.15f);
        var seal=center+eye*.41f;
        var clasp=Brief(f.Light("Ward seal",seal,1.83f,pearl,Surface.Spark,.94f),1.57f,.95f,.16f);
        clasp.Sparks=(gold,16,.86f,.55f);
        for(int j=0;j<2;j++){
            float sign=j==0?1:-1;
            var path=HcBend(hand,center+SZ*1.18f,side*sign*1.3f+SZ*.73f);
            var hub=HcRide(f,"Stream of gold",path,0,.32f,.67f);
            HcGrow(On(f.Ovoid("Liquid pearl",hand,forward,.36f,.48f,pearl,Surface.Ivory),hub),.2f,.23f,1.14f);
            HcWake(f,"Molten run",path,.32f,.67f,14,.39f,gold,umber);
        }
        for(int k=0;k<10;k++){
            float a=k*MathF.Tau/10;
            var r=x*MathF.Cos(a)+eye*MathF.Sin(a);
            Vector3 Shell(float u)=>center+SZ*(1.24f*MathF.Cos(MathF.PI*u))+r*(MathF.Sin(MathF.PI*u)*(.72f+.36f*u));
            for(int j=0;j<8;j++){
                var p=Shell(j/8f);var q=Shell((j+1)/8f);
                float t=.91f+j*.057f;
                var mid=(p+q)*.5f;
                float fold=1.62f+(7-j)*.044f;
                var rib=HcRide(f,"Winding into seal",HcBend(mid,seal,r.Cross(SZ)*.32f),0,fold,.32f);
                HcGrow(On(f.Limb("Albumen",p,q,.143f,pearl,Surface.Silk,.28f),rib),t,.117f,fold+.37f);
                if(k%2==0)HcGrow(On(f.Limb("Sun rib",p,q,.051f,gold,Surface.Bronze),rib),t,.14f,fold+.39f);
            }
        }
        var crown=center+SZ*1.23f;
        var drop=HcRide(f,"Setting the seal",HcBend(crown,seal,eye*.47f),0,1.87f,.36f);
        HcGrow(On(f.Ovoid("Yolk",crown,SZ,.41f,.54f,gold,Surface.Mint),drop),.876f,.2f,2.34f);
        Brief(f.Light("Crown",center+SZ*1.28f,2.06f,pearl,Surface.Starburst,.77f),1.29f,.62f,.14f);
        HcLamp(f.Hub("Shell lamp",center),c,gold,3.27f,2.4f,.92f,2.17f);
        Kits.Sound(this,17,"cast",c.Clock.Real(hit-.27f),-12);
        return hit-.86f;
    }

    float SootRain(Casting c,IReadOnlyDictionary<int,int>? poisons=null)
    {
        float hit=c.Contact,start=hit-1.33f;
        c.Beats(start+.54f,hit-.43f,hit+.21f,hit+.99f);
        var f=c.Stage(start,c.Centre);
        var turquoise=Rgb(.16f,.84f,.93f);var silver=Rgb(.77f,.93f,1);
        var soot=Rgb(.067f,.087f,.15f);
        var face=HcCam(c);var span=face.Cross(SZ);
        var (hand,_,side)=HcFrame(c);
        HcCharge(f,c,hand,turquoise,silver,.5f);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);
            var path=HcBend(hand,chest,side*.62f+SZ*1.33f);
            HcWake(f,"Cool wind",path,.36f,.66f,13,.5f,turquoise,soot);
            int removed=poisons!=null&&poisons.TryGetValue(m,out int n)?Math.Clamp(n,0,2):0;
            for(int j=0;j<removed;j++){
                var p=chest+span*(j==0?-.49f:.49f)+face*.19f;
                var q=p+span*(j==0?-.36f:.36f)+SZ*1.41f;
                var course=HcBend(p,q,face*.32f);
                var carrier=HcRide(f,"Venom rising",course,0,.62f+j*.14f,.58f);
                HcGrow(On(f.Ovoid("Poison bead",p,SZ,.31f,.49f,Rgb(.34f,.57f,.07f),Surface.Plasma),carrier),.19f,.23f,1.25f+j*.14f).Natural=true;
                Brief(f.Light("Cleansed",q,1.19f,silver,Surface.Starburst,.81f),1.18f+j*.14f,.49f,.16f);
            }
            for(int j=0;j<17;j++){
                var r=span*MathF.Cos(2.4f*j)+face*MathF.Sin(2.4f*j);
                var p=chest+r*(.43f+.072f*(j%6))-SZ*(.41f+.083f*(j%4));
                var chip=f.Limb("Falling up",p,p+span*.107f+SZ*.19f,.095f,soot,Surface.Bark,kind:Shape.Cone);
                chip.Travel=SZ*1.78f+r*.42f;
                chip.SpinDegreesPerSecond=j%2==0?182:-152;
                Brief(chip,.56f+.046f*j,.81f);
                var glint=Brief(f.Light("Blue ash",p+chip.Travel*.62f,.61f,j%2==0?turquoise:Rgb(.24f,.36f,1),Surface.Spark,.85f),1.02f+.046f*j,.53f);
                glint.Travel=chip.Travel*.38f;
            }
            HcLamp(f.Hub("Soothing blue",chest),c,turquoise,2.46f,1.68f,.94f,1.77f);
            Kits.Particles(this,139,"impact",0,6,Places[m],c.Clock.Real(hit),c.K,c.Tone);
        }
        Kits.Sound(this,139,"cast",c.Clock.Real(hit-.38f),-12);
        return hit-.86f;
    }

    // The ally has already returned. A long asymmetric wing banks behind
    // their back, leaving its last two quills as a protective visor.
    float ReturnWing(Casting c)
    {
        float hit=c.Contact,start=hit-1.25f;
        c.Beats(start+.49f,hit-.63f,hit+.15f,hit+.86f);
        var f=c.Stage(start,c.Centre);
        var (hand,forward,side)=HcFrame(c);
        var back=-HcCam(c);var x=SZ.Cross(back);
        var chest=HcChest(c,c.Marks[0]);var end=chest+back*.49f;
        var jade=Rgb(.07f,.56f,.37f);var ivory=Rgb(.89f,.96f,.58f);var sea=Rgb(.063f,.28f,.24f);
        var course=HcBend(hand,end,SZ*1.31f+side*.82f);
        var keel=HcRide(f,"Banking wing",course,0,.39f,.79f);
        HcCharge(f,c,hand,jade,ivory,.51f);
        var clasp=chest-back*.56f+SZ*.36f;
        keel.Path.Add(end);keel.PathAt.Add(1.26f);
        keel.Path.Add(clasp);keel.PathAt.Add(1.67f);
        keel.Animate=(p,t)=>{
            float curl=Math.Clamp((t-1.26f)/.41f,0,1);
            p.Node.Basis=new Basis(back,Math.Clamp((t-.35f)*2.63f-1.3f,-1.3f,.82f)+curl*1.43f).Scaled(Vector3.One*(1-.93f*curl*curl));
        };
        var plume=Brief(f.Light("Pinion clasp",clasp,2.05f,ivory,Surface.Spark,.83f),1.24f,1.16f,.13f);
        plume.Sparks=(jade,17,.83f,.59f);
        for(int i=0;i<11;i++){
            float u=i*.1f;
            var root=hand+x*(u*1.12f-.47f)+SZ*(.74f*MathF.Sin(u*2.53f));
            var tip=root+x*(.58f+.83f*u)+SZ*(.22f+u*1.03f);
            var shaft=On(f.Limb("Hollow quill",root,tip,.073f,ivory,Surface.Ivory,kind:Shape.Cone),keel);
            HcGrow(shaft,.033f*i,.26f,1.76f);
            var vane=On(f.Ovoid("Swept vane",root.Lerp(tip,.49f),(tip-root).Normalized(),.246f,root.DistanceTo(tip),i%3==0?sea:jade,Surface.Feather),keel);
            HcGrow(vane,.032f*i+.06f,.22f,1.71f);
            Brief(On(f.Light("Gilded tip",tip,.44f,ivory,Surface.Spark,.73f),keel),.47f+.047f*i,.61f);
        }
        HcWake(f,"Vortex",course,.39f,.79f,21,.58f,jade,sea);
        for(int i=0;i<2;i++){
            float s=i==0?1:-1;
            var p=chest+x*s*.93f-back*.48f;
            var q=chest+SZ*.41f-back*.59f;
            var pin=f.Limb("Crossed pinion",p,q,.183f,ivory,Surface.Feather,kind:Shape.Cone);
            HcGrow(pin,1.21f,.27f,2.06f);
            pin.Travel=(q-p)*.5f;
            var curl=Brief(f.Floor("Gale",SZ*.17f,2.84f,jade,Surface.Slipstream,.88f),1.04f+i*.12f,.62f,.14f);
            curl.Travel=forward*1.36f+SZ*.25f;
        }
        HcLamp(keel,c,jade,3.07f,2.12f,.26f,1.43f);
        Kits.Sound(this,100,"cast",c.Clock.Real(hit-.45f),-17);
        return hit-.86f;
    }

    float Pyre(Casting c)
    {
        float hit=c.Contact,start=hit-1.48f;
        c.Beats(start+.67f,hit-.53f,hit+.16f,hit+.97f);
        var f=c.Stage(start,c.Centre);
        var black=Rgb(.109f,.071f,.14f);var bark=Rgb(.34f,.16f,.14f);
        var red=Rgb(1,.168f,.048f);var honey=Rgb(1,.65f,.12f);
        var face=HcCam(c);var x=face.Cross(SZ);
        var foot=face*1.36f+SZ*.12f;
        Ground(f,foot,3.81f,black,red,false,2.47f);
        for(int level=0;level<5;level++){
            var axis=level%2==0?x:face;var normal=axis.Cross(SZ);
            for(int j=0;j<2;j++){
                float s=j==0?1:-1,at=.13f+.115f*level+.039f*j;
                var p=foot+SZ*(level*.269f+.11f)+normal*s*.566f;
                var pole=f.Hub("Buckling rail",p);
                pole.StartAt=at;
                pole.Path.Add(p-SZ*(.29f+level*.27f));pole.PathAt.Add(0);
                pole.Path.Add(p);pole.PathAt.Add(.31f);
                pole.Path.Add(p);pole.PathAt.Add(1.14f+.031f*level-at);
                pole.Path.Add(foot+normal*s*(.75f+.13f*level)+SZ*.06f);pole.PathAt.Add(1.57f-at);
                pole.Path.Add(foot+normal*s*.54f-SZ*.56f);pole.PathAt.Add(2.02f+.026f*level-at);
                var flare=Brief(f.Light("Draining coals",foot+normal*s*(.65f+.13f*level)+SZ*.22f,1.48f,honey,Surface.Flame,.62f),1.55f+.038f*level,.63f,.13f);
                flare.Sparks=(red,8,1.1f,.53f);
                pole.Hinge=normal;pole.Turn.Add((1.08f-at,0));pole.Turn.Add((1.46f-at,s*(11+level*8)));pole.Turn.Add((1.63f-at,s*6));
                var u=p-axis*1.13f;var v=p+axis*1.13f;
                HcGrow(On(f.Limb("Charred timber",u,v,.317f,level%2==0?bark:black,Surface.Bark),pole),at,.11f,2.24f).Natural=true;
                HcGrow(On(f.Limb("Smouldering pore",u+SZ*.143f,v+SZ*.143f,.064f,red,Surface.Plasma,.94f),pole),.69f+.088f*level,.21f,2.25f);
                var fire=Brief(On(f.Light("Hungry tongues",p+SZ*.41f+face*.16f,1.67f,red,Surface.Flame,.72f),pole),.79f+.081f*level,1.29f,.07f);
                fire.Travel=SZ*.78f;
                fire.Sparks=(honey,19,1.67f,.84f);
            }
        }
        HcLamp(f.Hub("Burning heart",foot+SZ*.81f),c,red,4.83f,3.64f,.74f,2.08f);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);
            var path=HcBend(foot+SZ*1.14f,chest,SZ*.78f);
            HcWake(f,"Collapse front",path,1.13f,.35f,12,.59f,red,black);
            HcBurst(c,Places[m]+Vector3.Up,hit,.91f,10);
            Brief(f.Light("Flashover",chest,2.83f,honey,Surface.Starburst,.89f),1.45f,.33f,.2f);
            Kits.Particles(this,133,"impact",3,7,Places[m]+Vector3.Up,c.Clock.Real(hit),c.K,c.Tone);
        }
        Kits.Sound(this,133,"cast",c.Clock.Real(hit-1.07f),-14);
        Kits.Sound(this,133,"impact",c.Clock.Real(hit),-11);
        return hit-.67f;
    }
}
