using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    static void TempestStudies()
    {
        foreach(var piece in new Sculptor[]{
            new("book:Gorum","stepping discharge",(v,c)=>v.SteppingBolt(c),.109f),
            new("book:Banto","charging grass",(v,c)=>v.GrassCurrent(c),.079f),
            new("book:Vaeros","serrated ridge",(v,c)=>v.JaggedRidge(c),.14f),
            new("book:Rime","undercutting floe",(v,c)=>v.ShelfIce(c),.114f)
        })ReplaceStudy(piece);
    }

    float SteppingBolt(Casting c,int? repeat=null)
    {
        float hit=c.Contact,start=hit-1.32f;
        c.Beats(start+.39f,hit-.46f,hit+.245f,hit+.92f);
        var f=c.Stage(start,c.Centre);
        var (hand,d,side)=HcFrame(c);
        var brass=Rgb(.77f,.36f,.08f);var white=Rgb(1,.93f,.74f);var cobalt=Rgb(.16f,.39f,.96f);
        var mouth=hand+d*.35f-SZ*.19f;
        // Keep the leader connected to the snout as the neck rolls forward.
        var root=W(Places[c.Who.Id]-c.Centre)+d*.71f+SZ*1.02f;
        var tip=root.Lerp(mouth,.55f)+SZ*.14f;
        Brief(f.Limb("Ignition",root,tip,.104f,white,Surface.Plasma,.94f),.72f,.53f);
        Brief(f.Limb("Ignition",tip,mouth,.093f,white,Surface.Plain,.98f),.766f,.437f);
        Brief(f.Light("Charge point",root,1.22f,white,Surface.Spark,.85f),.56f,.58f,.21f);
        for(int j=0;j<3;j++){
            float offset=j*.161f;
            var path=HcBend(mouth+side*(j-1)*.73f+SZ*.71f,mouth,d*.53f);
            HcWake(f,"Gathering charge",path,.14f+offset,.39f,13,.33f,white,brass);
        }
        HcLamp(f.Hub("Conductor",mouth),c,white,3.51f,2.84f,.28f,1.1f);
        var last=mouth;
        int n=0;
        foreach(int m in c.Marks.Concat(repeat.HasValue&&c.Marks.Contains(repeat.Value)?[repeat.Value]:Array.Empty<int>())){
            var end=HcChest(c,m);
            bool extra=n==c.Marks.Length;
            if(extra)last=end+SZ*2.46f+side*.44f;
            float time=extra?1.61f:1.32f-.136f*(c.Marks.Length-1-n);
            float jump=n==0?.306f:.127f;
            var a=last;
            for(int i=1;i<=13;i++){
                float u=i/13f, at=time-jump+u*jump;
                var b=last.Lerp(end,u)+(SZ*(.48f*MathF.Sin(i*2.7f+n))+side*(.34f*MathF.Cos(i*5.1f)))*MathF.Sin(MathF.PI*u);
                var wire=Brief(f.Limb("White core",a,b,.079f,white,Surface.Plain,.98f),at,.21f);
                wire.Natural=true;
                Brief(f.Limb("Corona sheath",a,b,.224f,cobalt,Surface.Plasma,.42f),at-.012f,.29f).Natural=true;
                if(i%3==0){
                    var q=b+(b-a)*.53f+SZ*(i%2==0?.54f:-.52f);
                    Brief(f.Limb("Leader",b,q,.067f,brass,Surface.Plain,.93f,Shape.Cone),at+.035f,.2f);
                    Brief(f.Light("Ion",q,.52f,white,Surface.Spark,.93f),at+.066f,.21f);
                }
                a=b;
            }
            Brief(f.Light("Terminal",end,extra?2.82f:2.13f,white,Surface.Starburst,.92f),time,.264f,.13f);
            HcLamp(f.Hub("Arc lamp",end),c,cobalt,3.53f,2.9f,time-.061f,time+.229f);
            Kits.Particles(this,421,"impact",0,7,Places[m]+Vector3.Up,c.Clock.Real(start+time),c.K,c.Tone);
            if(extra)Quake(c,start+time,.083f,.12f);
            last=end;n++;
        }
        Kits.Sound(this,421,"cast",c.Clock.Real(hit-.56f),-15);
        Kits.Sound(this,421,"impact",c.Clock.Real(hit),-11);
        return hit-.49f;
    }

    float GrassCurrent(Casting c)
    {
        float hit=c.Contact,start=hit-1.27f;
        c.Beats(start+.37f,hit-.79f,hit+.12f,hit+.86f);
        var f=c.Stage(start,c.Centre);
        var (hand,forward,side)=HcFrame(c);
        var citron=Rgb(.86f,.99f,.22f);var grass=Rgb(.17f,.43f,.09f);var blue=Rgb(.29f,.88f,.96f);
        var foot=W(Places[c.Who.Id]-c.Centre)+forward*1.15f+SZ*.12f;
        var left=W(Places[c.Marks.First()]-c.Centre);var right=W(Places[c.Marks.Last()]-c.Centre);
        var axis=(right-left).Length()>.1f?(right-left).Normalized():side;
        var zap=HcBend(hand,foot,side*.51f);
        HcWake(f,"Earthing",zap,.13f,.27f,12,.61f,citron,grass);
        for(int i=0;i<=12;i++){
            float u=i/12f, at=.37f+.9f*u;
            var p=foot.Lerp(left-axis*.87f+SZ*.128f,u);
            var q=foot.Lerp(right+axis*.87f+SZ*.128f,u);
            var prev=p;
            for(int j=1;j<=7;j++){
                var point=p.Lerp(q,j/7f)+SZ*(.13f+.26f*MathF.Sin(i*2.62f+j*7.4f));
                Brief(f.Limb("Ripple",prev,point,.14f,blue,Surface.Mint,.94f),at,.24f,.09f);
                var root=point with{Z=.104f};
                var blade=f.Limb("Bristling grass",root,root-forward*.45f+SZ*(.49f+.13f*(j%3)),.108f,grass,Surface.Leaf,kind:Shape.Cone);
                Brief(blade,at,.42f,.11f);
                blade.Hinge=side;blade.Turn.Add((0,-41));blade.Turn.Add((.14f,19));blade.Turn.Add((.42f,58));
                if((j+i)%3==0){
                    var seed=Brief(f.Light("Charged seed",point,.49f,citron,Surface.Spark,.99f),at+.064f,.35f);
                    seed.Travel=SZ*.83f+forward*.19f;
                }
                prev=point;
            }
            if(i%3==0)HcLamp(f.Hub("Verdant belt",(p+q)*.5f+SZ*.32f),c,citron,3.43f,2.12f,at,at+.23f);
        }
        foreach(int m in c.Marks){
            var target=W(Places[m]-c.Centre)+SZ*.13f;
            var trail=Brief(f.Floor("Lost momentum",target,2.36f,blue,Surface.Slipstream,.93f),1.19f,.58f,.18f);
            trail.Travel=-forward*.78f;
            Brief(f.Light("Upstroke",target+SZ*.48f,1.71f,citron,Surface.Spark,.97f),1.26f,.38f,.2f);
            var back=HcBend(target+SZ*.57f,foot+SZ*.66f,SZ*1.44f);
            HcWake(f,"Reclaimed current",back,1.31f,.45f,19,.84f,blue,citron);
            var bead=HcRide(f,"Bar drain",back,0,1.31f,.45f);
            Brief(On(f.Light("Stolen static",back(0),1.66f,citron,Surface.Spark,.98f),bead),1.29f,.57f,.12f);
        }
        for(int k=0;k<3;k++){
            var surge=Brief(f.Floor("Haste wake",foot-forward*(.64f*k)+SZ*.04f,3.63f,citron,Surface.Slipstream,.93f),1.69f+.061f*k,.49f,.18f);
            surge.Travel=forward*1.42f;
        }
        Kits.Sound(this,421,"cast",c.Clock.Real(start+.37f),-14);
        Kits.Sound(this,100,"cast",c.Clock.Real(hit-.16f),-15);
        return hit-.88f;
    }

    float JaggedRidge(Casting c,int? strongest=null)
    {
        float hit=c.Contact,start=hit-1.38f;
        c.Beats(start+.42f,hit-.5f,hit+.36f,hit+.97f);
        var f=c.Stage(start,c.Centre);
        var face=HcCam(c);var side=face.Cross(SZ);
        var glacier=Rgb(.079f,.28f,.51f);var aqua=Rgb(.12f,.71f,.91f);var white=Rgb(.94f,.98f,1);
        var a=W(Places[c.Marks.First()]-c.Centre);var b=W(Places[c.Marks.Last()]-c.Centre);
        var dir=a.DistanceTo(b)<.11f?side:(b-a).Normalized();
        a-=dir*.96f;b+=dir*.96f;
        for(int i=0;i<=14;i++){
            float u=i/14f;
            var bed=a.Lerp(b,u)+face*.77f+SZ*.12f;
            Brief(f.Floor("Shear fault",bed,2.65f,glacier,Surface.Fracture,.96f),.22f+u*.48f,2.11f-u*.44f,.18f);
            for(int j=0;j<2;j++){
                float at=j==0?.95f+u*.29f:1.39f+(1-u)*.17f;
                var root=bed+face*(j==0?.31f:-1.34f);
                var end=root+dir*(j==0?.55f:-.49f)+SZ*(1.17f+.46f*(i%4));
                var piece=f.Hub("Calving tooth",root);
                piece.StartAt=at;
                piece.Path.Add(root-SZ*2.89f);piece.PathAt.Add(0);
                piece.Path.Add(root);piece.PathAt.Add(.142f);
                piece.Path.Add(root);piece.PathAt.Add(.39f);
                piece.Path.Add(root-SZ*2.91f);piece.PathAt.Add(.61f);
                HcGrow(On(f.Limb("Blue tooth",root,end,.63f,glacier,Surface.Mint,kind:Shape.Cone),piece),at,.12f,at+.7f);
                HcGrow(On(f.Limb("Polished edge",root+face*.196f,end,.174f,aqua,Surface.Ivory,kind:Shape.Cone),piece),at,.13f,at+.7f);
                var snow=Brief(f.Light("Ice spray",end,.76f,white,Surface.Spark,.84f),at+.134f,.27f,.24f);
                snow.Travel=dir*.51f+SZ*.18f;
                if(i%4==0)HcLamp(piece,c,aqua,2.82f,1.27f,at+.056f,at+.36f);
            }
        }
        foreach(int m in c.Marks){
            if(m==strongest)CrackGuard(f,HcChest(c,m)+face*1.66f+SZ*1.87f,face,1.38f);
            HcBurst(c,Places[m]+Vector3.Up*.73f,hit,.73f,7);
            HcBurst(c,Places[m]+Vector3.Up*.51f,hit+.32f,.89f,8);
        }
        Kits.Sound(this,116,"cast",c.Clock.Real(hit-.63f),-13);
        Kits.Sound(this,116,"impact",c.Clock.Real(hit),-11);
        Kits.Sound(this,116,"impact",c.Clock.Real(hit+.32f),-13);
        Quake(c,hit+.32f,.12f,.146f);
        return hit-.73f;
    }

    static void CrackGuard(Sculpt f,Vector3 chest,Vector3 face,float at)
    {
        var bronze=Rgb(.96f,.61f,.18f);
        var flash=Brief(f.Light("Armor split",chest,1.87f,bronze,Surface.Starburst,.96f),at,.36f,.12f);
        flash.Sparks=(bronze,16,1.96f,.85f);
        // Plates that sat on the body tear loose. Nothing hangs in front of it beforehand.
        var side=SZ.Cross(face).Normalized();
        for(int i=0;i<8;i++){
            float turn=i*.785f+.31f;var way=(side*MathF.Cos(turn)+SZ*MathF.Sin(turn)).Normalized();var seat=chest+way*(.23f+.13f*(i%3));
            var plate=f.Ovoid("Torn plate",seat,face,.43f-.04f*(i%3),.14f,bronze,Surface.Bronze);
            HcSpan(plate,at-.01f,at+.57f,.13f);
            plate.Path.AddRange([seat,seat+way*.71f+SZ*.23f,seat+way*1.27f-SZ*1.04f]);
            plate.PathAt.AddRange([0,.14f,.55f]);
            plate.Natural=true;
        }
    }

    float ShelfIce(Casting c,int? slowed=null)
    {
        float hit=c.Contact,start=hit-1.4f;
        c.Beats(start+.36f,hit-.65f,hit+.144f,hit+.98f);
        var f=c.Stage(start,c.Centre);
        var (hand,d,side)=HcFrame(c);
        var deep=Rgb(.043f,.16f,.28f);var ice=Rgb(.31f,.73f,.89f);var foam=Rgb(.87f,.98f,1);
        HcCharge(f,c,hand,ice,foam,.47f);
        if(c.Marks.Length>1){
            var from=W(Places[c.Marks[0]]-c.Centre)+SZ*.16f;
            var to=W(Places[c.Marks[^1]]-c.Centre)+SZ*.16f;
            for(int i=0;i<10;i++){
                var root=from.Lerp(to,i*.1f)+d*(.25f*MathF.Sin(i*3.64f));
                var edge=from.Lerp(to,(i+1)*.1f)+d*(.25f*MathF.Sin((i+1)*3.64f));
                HcGrow(f.Limb("Fault",root,edge,.22f,ice,Surface.Mint),.62f+i*.053f,.13f,2.38f);
            }
        }
        foreach(int m in c.Marks){
            if(m==slowed)CrackGuard(f,HcChest(c,m)+HcCam(c)*.48f,HcCam(c),1.43f);
            var ground=W(Places[m]-c.Centre)+SZ*.098f;
            var course=HcBend(hand,ground-d*1.09f,-SZ*1.16f);
            HcWake(f,"Freezing breath",course,.31f,.63f,16,.78f,ice,deep);
            Brief(f.Floor("Open water",ground,3.81f,deep,Surface.Wave,.94f),.65f,1.79f,.11f);
            for(int j=0;j<9;j++){
                float a=MathF.Tau*j/9f,at=.716f+.046f*j;
                var r=side*MathF.Cos(a)+d*MathF.Sin(a);
                var startPoint=ground+r*1.46f;
                var end=ground+r*.78f+SZ*(.088f*(j%3));
                var sheet=f.Hub("Pressure plate",startPoint);
                sheet.StartAt=at;
                sheet.Path.Add(startPoint-SZ*.46f);sheet.PathAt.Add(0);
                sheet.Path.Add(end);sheet.PathAt.Add(1.41f-at);
                sheet.Path.Add(end+SZ*(.35f+.22f*(j%3)));sheet.PathAt.Add(1.53f-at);
                sheet.Path.Add(end-SZ*.73f);sheet.PathAt.Add(2.04f-at);
                sheet.Hinge=SZ.Cross(r).Normalized();
                sheet.Turn.AddRange([(0,0),(1.35f-at,4),(1.54f-at,44),(1.98f-at,0)]);
                HcGrow(On(f.Ovoid("Blue shelf",startPoint,SZ,1.12f,.36f,ice,Surface.Mint),sheet),at,.25f,2.24f);
                HcGrow(On(f.Ovoid("Snow cap",startPoint+SZ*.146f,SZ,1.01f,.091f,foam,Surface.Ivory),sheet),at+.14f,.21f,2.16f);
                var frost=Brief(f.Light("Hoar",end+SZ*.43f,.84f,ice,Surface.Smoke,.68f),1.38f,.59f,.29f);
                frost.Travel=r*.66f+SZ*.49f;
            }
            HcLamp(f.Hub("Freezing edge",ground+SZ*.41f),c,ice,3.71f,1.92f,.91f,1.83f);
            Kits.Particles(this,116,"impact",2,6,Places[m],c.Clock.Real(hit),c.K,c.Tone);
        }
        Kits.Sound(this,116,"cast",c.Clock.Real(start+.36f),-14);
        Kits.Sound(this,116,"impact",c.Clock.Real(hit),-10);
        return hit-1.03f;
    }
}
