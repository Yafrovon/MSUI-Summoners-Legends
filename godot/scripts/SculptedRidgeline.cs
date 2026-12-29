using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    // One enemy is impaired. The other is a control for effects with exclusions.
    public sealed record RidgeCase(int Host,bool Success,bool Awakened);
    public RidgeCase? RidgeStudy {get;set;}

    float HighSpark(Casting c)
    {
        float launch=F75HcThunderbolt(c);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (hand,_,_)=HcFrame(c);
        var jaw=SpMouth(c);
        var x=SZ.Cross(HcCam(c));var blue=new Color("8ad9ff");
        int m=c.Marks[0];var p=HcChest(c,m);var foot=HcFoot(c,m);
        for(int k=-1;k<=1;k+=2){
            var end=hand+x*k*.41f;
            Scored(f,"Neck static",[jaw-SZ*.64f+x*k*.41f,jaw,jaw.Lerp(end,.43f)+SZ*.43f,end],.125f,blue,.041f,.18f,.19f);
            HcGrow(f.Limb("Flashing horn",end,hand,.16f,blue,Surface.Plasma,.93f),.19f,.08f,.527f);
            var tip=foot+x*k*1.32f+SZ*.07f;
            var piece=f.Limb("Broken fork",p,p+x*.64f,.15f,new Color("efb443"),Surface.Bronze,kind:Shape.Cone);
            Arc(piece,p,tip,.77f,9);Brief(piece,.711f,.49f);piece.SwingDegrees=428*k;
            Brief(f.Light("Grounding",tip,1.56f,blue,Surface.Spark,.97f),1.083f,.31f);
        }
        if(RidgeStudy?.Success==true){
            var slow=Brief(f.Floor("Drag",foot+SZ*.154f,2.72f,blue,Surface.Accretion,.97f),.81f,.78f);
            slow.SpinDegreesPerSecond=-117;
            HcGrow(f.Streak("Ankle lock",foot+SZ*.51f-x*.68f,foot+x*.68f+SZ*.39f,.67f,blue,.9f),.832f,.18f,1.48f);
        }
        return launch;
    }

    float HailSplit(Casting c)
    {
        c.Beats(.427f,.571f,1.179f,2.14f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);var jaw=SpMouth(c);
        var white=new Color("e3f8ff");var cold=new Color("67bcf1");var dark=new Color("2a3e6a");
        var centre=face*3.24f-x*.88f;
        var apex=centre+SZ*.84f;
        HcCharge(f,c,jaw,cold,white,.54f);
        var roll=HcBend(jaw,apex,face*.73f+SZ*1.27f);
        var packed=HcRide(f,"Packed snow",roll,0,.533f,.246f);
        HcLamp(packed,c,cold,5.6f,2.36f,.09f,.821f);
        packed.Hinge=x;packed.Turn.AddRange([(0,0),(.531f,54),(.789f,282)]);
        HcGrow(On(f.Ovoid("Ice core",jaw,SZ,1.49f,1.61f,dark,Surface.Runestone),packed),.12f,.284f,.808f,.035f);
        Brief(f.Light("Condensation",jaw,3.52f,white,Surface.Smoke,.96f),.02f,.62f).Sparks=(cold,44,1.79f,.67f);
        for(int i=0;i<17;i++){
            var r=x.Rotated(SZ,2.39f*i);
            float h=i*.12f-1;
            var patch=jaw+(r*MathF.Sqrt(MathF.Max(0,1-h*h))+SZ*h)*.61f;
            var lump=On(f.Ovoid("Crust",patch,SZ,.84f,.85f,i%3==0?cold:white,Surface.Ivory),packed);
            HcGrow(lump,.073f+i*.017f,.139f,.798f,.043f);
            lump.Path.AddRange([jaw+r*1.43f,patch]);lump.PathAt.AddRange([0,.143f]);
        }
        HcWake(f,"Powder trail",roll,.533f,.246f,12,1.27f,white,cold);
        Brief(f.Light("Snow burst",apex,3.03f,white,Surface.Smoke,.94f),.741f,.55f);
        Slivers(f,apex,x,1.66f,12,white,.769f,.21f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);var p=foot+SZ*.54f;
            var skid=HcBend(apex,p,x*(m==c.Marks[0]?.85f:-.764f)-SZ*.17f);
            var ball=HcRide(f,"Roll",skid,0,.779f,.271f);
            ball.Hinge=x;ball.Turn.AddRange([(.776f,0),(1.05f,392)]);
            for(int j=0;j<7;j++){
                var pt=apex+x.Rotated(face,j*2.4f)*.37f;
                HcGrow(On(f.Ovoid("Packed clump",pt,SZ,.72f,.86f,j%2==0?white:cold,Surface.Ivory),ball),.762f,.085f,1.084f,.038f);
                var at=skid(j/7f) with { Z=.108f };
                Brief(f.Floor("Rut",at,1.72f,cold,Surface.Wave,.78f),.774f+j*.039f,.67f);
            }
            HcWake(f,"Wake",skid,.78f,.27f,7,1.09f,white,dark);
            HcBurst(c,Places[m]+Vector3.Up*.72f,1.05f,1.09f,11);
            Slivers(f,p,x,1.44f,13,cold,1.04f,.21f);
            Brief(f.Light("Splinter",p,2.95f,white,Surface.Starburst,.93f),1.023f,.26f);
            Brief(f.Floor("Slush",foot+SZ*.09f,2.94f,cold,Surface.Fracture,.88f),1.042f,1.061f);
            if(RidgeStudy is {Success:true} state&&m==state.Host){
                Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up*.6f,c.Clock.Real(1.05f),c.K,c.Tone);
                for(int i=0;i<8;i++){
                    var r=face.Rotated(SZ,i*Mathf.Tau/8);
                    var root=foot+r*.57f;
                    float h=1.28f-.71f*r.Dot(face)+.19f*(i%2);
                    var lockIce=K9Rise(f,"Frozen calf",root,h+.4f,1.091f+i*.014f,.17f,1.57f,.247f);
                    On(f.Limb("Rime",root-SZ*.38f,root+SZ*h+r*.46f,.57f,cold,Surface.Mint,kind:Shape.FacetedBlade),lockIce);
                    On(f.Streak("Ice cap",root+face*.24f,root+SZ*h+r*.46f,.29f,white,.96f),lockIce);
                }
            }
        }
        return .533f;
    }

    float Altitude(Casting c)
    {
        c.Beats(.501f,.783f,1.19f,2.039f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var x=SZ.Cross(HcCam(c));var (a,d,_)=HcFrame(c);
        var air=new Color("c4eaff");var storm=new Color("4d6685");var gold=new Color("ffbb46");
        HcCharge(f,c,a,storm,air,.37f);
        int angle=1;
        foreach(int m in c.Marks){
            int sign=angle;angle=-angle;
            var foot=HcFoot(c,m);var head=foot+SZ*(SpEyes(m)+.43f);
            var crown=head+SZ*.89f;
            var baseAt=HcFoot(c,c.Who.Id)+x*sign*1.7f;
            var rise=HcBend(baseAt,crown,x*sign*1.44f+SZ*1.33f);
            HcWake(f,"Updraft",rise,.073f,.583f,17,1.03f,air,storm);
            var draft=HcRide(f,"Current",rise,0,.073f,.583f);
            HcLamp(draft,c,air,5.3f,2.52f,.1f,.81f);
            HcSpan(On(f.Ovoid("Air pocket",baseAt,SZ,.53f,.93f,air,Surface.Plasma),draft),.08f,.797f).Sparks=(air,19,1.32f,.41f);
            var wick=Brief(f.Light("Failing fire",head,1.78f,gold,Surface.Flame,.95f),.25f,.82f);
            wick.Sizes.AddRange([(0,.21f),(.27f,1.16f),(.61f,.78f),(.709f,1.24f),(.82f,.02f)]);
            var fall=HcRide(f,"Low pressure",u=>crown.Lerp(foot,u*u),0,.78f,.27f);
            fall.Hinge=SZ;fall.Turn.AddRange([(.48f,0),(1.186f,sign*289)]);
            for(int j=0;j<7;j++){
                var r=x.Rotated(SZ,j*Mathf.Tau/7);
                var vane=On(f.Limb("Gale",crown+SZ*.37f+r*1.08f,crown-SZ*.96f+r*.59f,.35f,air,Surface.Mint,kind:Shape.FacetedBlade),fall);
                HcGrow(vane,.493f+.04f*j,.17f,1.107f,.086f);
                var sweep=On(f.Streak("Pressure",crown+r*1.24f,crown-SZ*.94f+r*.56f,.81f,air,.86f),fall);
                HcSpan(sweep,.523f+.03f*j,1.152f);
                var mist=Brief(f.Light("Driven mist",foot+SZ*.25f,1.58f,air,Surface.Smoke,.64f),1.037f,.51f);
                mist.Travel=r*1.67f;
            }
            HcBurst(c,Places[m]+Vector3.Up*.31f,1.05f,.81f,8);
            Brief(f.Light("Snuffed",head,1.51f,storm,Surface.Smoke,.89f),1.05f,.53f).Travel=SZ*.78f;
            if(RidgeStudy is not {Success:true} state)continue;
        }
        return .375f;
    }

    float BellVacuum(Casting c)
    {
        c.Beats(.381f,.791f,1.24f,2.154f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var muzzle=SpMouth(c);int m=c.Marks[0];var foot=HcFoot(c,m);
        var face=HcCam(c);var x=SZ.Cross(face);var glass=new Color("85ecd7");var blue=new Color("486495");
        var jaw=muzzle+x*2.31f+SZ*.42f;
        HcWake(f,"Exhale",HcBend(muzzle,jaw,SZ*.39f),.017f,.131f,8,.83f,glass,blue);
        float h=SpEyes(m)+.42f;
        var seat=foot+SZ*(h*.5f);
        var high=seat+SZ*1.39f;
        var lob=HcBend(jaw,high,face*2.47f+x*1.42f+SZ*.62f);
        HcCharge(f,c,jaw,glass,Colors.White,.39f);
        var jar=HcTour(f,"Bell jar",t=>t<.791f?lob(Mathf.SmoothStep(.39f,.79f,t)):high.Lerp(seat,Mathf.SmoothStep(.79f,1.05f,t)),0,1.74f);
        jar.Sizes.AddRange([(0,.001f),(.084f,.001f),(.41f,.86f),(.76f,1),(1.21f,1),(1.52f,.07f)]);
        HcLamp(jar,c,glass,5,2.51f,.026f,1.73f);
        var shell=HcSpan(On(f.Ovoid("Glass bubble",jaw,SZ,2.49f,h+.75f,glass,Surface.Plasma,.39f),jar),.03f,1.563f);
        shell.UvScroll=new(.4f,.62f);shell.Sparks=(glass,31,1.64f,.53f);
        for(int i=0;i<3;i++){
            float z=i==0?-h*.5f:i==1?h*.39f:h*.61f;float radius=i==0?1.08f:i==1?.787f:.373f;
            var ring=On(f.Add("Glass rim",Shape.Torus,jaw+SZ*z,radius*2,radius*2,blue,Surface.Bronze),jar);
            ring.Thickness=.112f;ring.Segments=23;
            HcSpan(ring,.119f+i*.056f,1.49f,.068f);
        }
        for(int j=0;j<10;j++){
            var r=face.Rotated(SZ,Mathf.Tau*j/10);
            var side=On(f.Limb("Rib",jaw-SZ*h*.49f+r*1.04f,jaw+SZ*h*.4f+r*.77f,.094f,glass,Surface.Mint),jar);
            HcGrow(side,.169f+.011f*j,.118f,1.483f,.054f);
        }
        HcSpan(On(f.Ovoid("Stopper",jaw+SZ*h*.63f,SZ,.64f,.41f,blue,Surface.Runestone),jar),.268f,1.186f);
        HcWake(f,"Glass haze",lob,.39f,.4f,12,.98f,glass,blue);
        HcBurst(c,Places[m]+Vector3.Up*.09f,1.05f,.75f,7);
        Brief(f.Floor("Seal",foot+SZ*.109f,3.44f,glass,Surface.Wave,.92f),1.01f,.59f);
        var drawn=HcBend(seat+SZ*h*.58f,muzzle,face*3.04f+x*1.85f+SZ*.29f);
        var spark=HcRide(f,"Stolen turn",drawn,0,1.179f,.561f);
        HcLamp(spark,c,glass,4.65f,2.1f,1.128f,1.801f);
        for(int i=-1;i<=1;i++){
            var p=drawn(0)+x*.19f*i;
            HcSpan(On(f.Ovoid("Compressed wind",p,SZ,.55f,.73f,glass,Surface.Mint),spark),1.159f,1.76f);
            var swirl=Brief(f.Floor("Intake",seat+SZ*.26f*i,2.86f,glass,Surface.Accretion,.94f),1.109f+.077f*i,.57f);
            swirl.GrowTo=.09f;swirl.SpinDegreesPerSecond=-277;
        }
        HcWake(f,"Wind",drawn,1.18f,.56f,14,1.14f,glass,blue);
        Brief(f.Light("Intake",muzzle,3.84f,glass,Surface.Spark,.98f),1.692f,.372f);
        return .394f;
    }

    float WingPiston(Casting c)
    {
        c.Beats(.349f,.521f,1.18f,2.03f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0];var p=HcChest(c,m);
        var white=new Color("f8ecc9");var blue=new Color("568bc2");var iron=new Color("343445");
        var (jaw,d,_)=HcFrame(c);var a=jaw+d*.91f+SZ*.51f;
        HcCharge(f,c,a,white,blue,.521f);
        foreach(int k in new[]{-1,1})
            HcWake(f,"Wing tip",HcBend(jaw-d*1.12f+x*k*1.76f+SZ*1.14f,a,SZ*.76f),.036f,.31f,11,1.18f,white,blue);
        var arc=HcBend(a,p-d*.72f,face*1.526f+x*.99f);
        var ram=HcRide(f,"Compressed air",arc,0,.521f,.529f);
        ram.Hinge=d;ram.Turn.AddRange([(.1f,0),(1.09f,321)]);
        ram.Sizes.AddRange([(.141f,.02f),(.437f,1.26f),(.92f,.87f),(1.05f,1.19f)]);
        HcLamp(ram,c,white,5.61f,2.34f,.117f,1.22f);
        var nose=HcSpan(On(f.Ovoid("Nose",a+d*.47f,d,1.56f,.77f,blue,Surface.Plasma,.73f),ram),.18f,1.122f);
        nose.Sparks=(white,25,1.86f,.62f);
        for(int j=0;j<11;j++){
            var r=SZ.Rotated(d,j*Mathf.Tau/11);
            var vane=On(f.Limb("Pinion",a+r*.42f+d*.674f,a+r*1.18f-d*(1.42f+.23f*(j%3)),.32f,j%2==0?white:blue,Surface.Mint,kind:Shape.FacetedBlade),ram);
            HcGrow(vane,.182f+.017f*j,.103f,1.106f,.042f);
            var strip=Brief(f.Streak("Flyaway",p+r*.34f,p+r*.91f-d,.57f,white,.94f),1.039f,.48f);
            strip.Travel=r*1.13f+d*1.477f;
        }
        HcWake(f,"Wake",arc,.521f,.529f,13,1.64f,white,blue);
        if(RidgeStudy?.Success==true){
            Brief(f.Light("Veil",p+face*.46f,2.71f,blue,Surface.Spark,.98f),.022f,.91f);
            for(int i=-2;i<=2;i++){
                var q=p+face*.52f+x*i*.35f;
                var ward=f.Limb("Ward",q-SZ*.76f,q+SZ*.82f,.38f,iron,Surface.Bronze,kind:Shape.FacetedBlade);
                HcGrow(ward,.104f+i*.017f,.12f,.969f,.107f);
                ward.Path.AddRange([q,q,q+x*i*.76f+SZ*1.38f]);ward.PathAt.AddRange([0,.59f,.797f]);
                ward.SwingDegrees=i*32;
            }
            Brief(f.Light("Rip",p,3.17f,blue,Surface.Starburst,.92f),.728f,.19f);
            PlateLoss(f,c,m,1.19f,white);
        }
        HcBurst(c,HcWorld(m),1.05f,1.16f,13);
        Brief(f.Light("Ram",p,3.52f,white,Surface.Starburst,.97f),1.029f,.32f);
        Slivers(f,p,x,2.07f,14,blue,1.054f,.139f);
        return .521f;
    }

    float RidgeFlight(Casting c)
    {
        c.Beats(.64f,1.084f,1.77f,2.736f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.73f);
        var dir=K9Dir(c);var face=HcCam(c);var x=SZ.Cross(face);
        var right=new Vector3(x.X,0,-x.Y);
        var bank=c.Centre-dir*4.53f+right*1.74f+new Vector3(face.X,0,-face.Y)*2.54f;
        var air=new Color("bff6d8");var rock=new Color("4d4449");var gold=new Color("fecb61");
        var home=W(c.Source-c.Centre);
        bool penalty=RidgeStudy is {Success:true,Awakened:true};
        Vector3 Flight(float t){
            float u=Ease(t,.253f,1.18f);
            var approach=c.Source.Lerp(bank+right*.82f,u)+Vector3.Up*(u+1.19f*Crest(u));
            var pass=Ease(t,1.12f,1.782f);float retreat=Ease(t,1.73f,2.57f);
            return approach.Lerp(bank+Vector3.Up*.67f-right*2.17f,pass).Lerp(c.Source,retreat)+Vector3.Up*Crest(retreat)*1.37f;
        }
        Perform(c,2.66f,Flight,t=>{
            float turn=Ease(t,.79f,1.38f)-Ease(t,1.71f,2.37f);
            float roll=Ease(t,.48f,1.21f)-Ease(t,1.24f,1.76f);
            return new Basis(Vector3.Up,-.82f*turn)*new Basis(dir,.64f*roll-.34f*turn);
        });
        var opening=Camera.Transform;
        if(c.K>.99f){
            var track=CreateTween();
            track.TweenMethod(Callable.From<float>(t=>{
                float ease=Ease(t,.013f,.64f)-Ease(t,1.74f,2.67f);
                Camera.Position=opening.Origin+(Vector3.Up*1.31f+opening.Basis.Z*1.81f)*ease;
            }),0f,2.68f,2.68f);
            track.TweenCallback(Callable.From(()=>Camera.Transform=opening));
        }
        var ridge=c.Stage(.19f,c.Centre);ridge.Tone=null;ridge.Lasts(2.211f);
        for(int i=-3;i<=3;i++){
            var root=W(bank-c.Centre)+x*(i*1.07f);
            float h=1.47f+.429f*MathF.Cos(i*17);
            float t=.078f+.086f*(3-i);
            Brief(ridge.Floor("Fissure",root+SZ*.1f,2.77f,rock,Surface.Fracture,.97f),t-.21f,2.33f-t);
            var rib=K9Rise(f,"Ridge",root,2.12f,t+.214f,.226f,1.564f+.036f*(3-i),.314f);
            Forged(f,rib,"Slate",[-SZ*.51f,SZ*.33f,SZ*h+x*.34f],face,'K',.56f,rock,Surface.Masonry);
            Brief(f.Light("Wind under wing",root+SZ*.36f,2.24f,air,Surface.Smoke,.86f),t,.611f).Travel=SZ*.71f;
        }
        foreach(int k in new[]{-1,1}){
            Vector3 Tip(float u)=>W(Flight(.18f+u*1.84f)-c.Centre)+x*(k*1.72f)+SZ*(1.11f+.72f*Crest(u));
            HcWake(f,"Wake",Tip,.18f,1.84f,24,.84f,air,rock);
            for(int j=0;j<17;j++)
                Brief(f.Streak("Trailing vane",Tip(j/17f),Tip((j+1)/17f),.51f,air,.89f),.18f+.108f*j,.34f);
        }
        var strike=W(Flight(1.386f)-c.Centre)+SZ*.64f;
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            var rake=HcBend(strike,p,face*.41f+SZ*.54f);
            HcWake(f,"Wing slash",rake,1.386f,.214f,12,1.53f,air,rock);
            for(int i=-1;i<=1;i++){
                var tip=p+x*i*.29f;
                HcGrow(f.Streak("Talon",tip+SZ*1.52f+x*.89f,tip-SZ*.64f-x*.41f,.53f,air,.94f),1.472f,.14f,1.841f);
            }
            HcBurst(c,HcWorld(m),1.6f,1.31f,13);
            Slivers(f,p,x,1.76f,13,rock,1.608f);
        }
        if(RidgeStudy?.Success==true){
            var aim=home+face*1.24f+SZ*1.36f;
            var route=HcBend(HcChest(c,RidgeStudy.Host),aim,face*2.34f+SZ*1.66f);
            HcWake(f,"Shelter",route,1.64f,.692f,17,1.271f,gold,rock);
            var ward=HcGrow(f.Ovoid("Protection",aim,face,2.63f,.56f,air,Surface.Plasma,.56f),2.216f,.29f,3.61f,.14f);
            ward.UvScroll=new(.3f,.6f);
            for(int j=0;j<8;j++){
                var d=SZ.Rotated(face,j*Mathf.Tau/8);
                var next=d.Rotated(face,Mathf.Tau/8);
                HcGrow(f.Limb("Shield rim",aim+d*1.36f,aim+next*1.36f,.124f,gold,Surface.Mint),2.278f+.031f*j,.14f,3.63f);
            }
            if(penalty)Brief(f.Light("Cleanse",aim+SZ*1.1f,3.17f,air,Surface.Starburst,.9f),2.36f,.33f);
        }
        return 1.39f;
    }

    float RisingCrest(Casting c)
    {
        c.Beats(.751f,1.144f,1.774f,2.697f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.71f);
        var face=HcCam(c);var x=SZ.Cross(face);
        var jaw=SpMouth(c);int m=c.Marks[0];var p=HcChest(c,m);
        var seat=face*4.35f-x*2.36f-W(K9Dir(c))*3.13f;
        var gold=new Color("f7b730");var salt=new Color("fff6db");var bronze=new Color("72321e");
        HcCharge(f,c,jaw,gold,salt,.46f);
        HcWake(f,"Breath",HcBend(jaw,seat,SZ*1.36f),.087f,.391f,13,1.37f,gold,bronze);
        var bed=c.Stage(.24f,c.Centre);bed.Tone=null;bed.Lasts(2.42f);
        Ground(bed,seat,5.17f,bronze,gold,false,2.42f);
        var fan=K9Rise(f,"Rising fan",seat,5.4f,.391f,.439f,1.942f,.404f);
        fan.Hinge=face;fan.Turn.AddRange([(.73f,-31),(1.18f,-52),(1.52f,7),(1.734f,22),(2.11f,-13)]);
        for(int i=-5;i<=5;i++){
            float h=4.23f-.474f*Math.Abs(i);
            var spike=On(f.Hub("Crown",seat),fan);spike.Hinge=face;
            spike.Turn.AddRange([(.51f,0),(.92f+.028f*Math.Abs(i),i*13),(1.74f,i*13),(2.07f,i*2)]);
            var tip=SZ*h+x*.48f;
            Forged(f,spike,"Hammered plate",[-SZ*.41f,SZ*.84f,SZ*h*.7f-x*.33f,tip],face,'K',.461f,i%2==0?gold:bronze,Surface.Bronze);
            var edge=face*.31f;
            Forged(f,spike,"Gilding",[edge,edge+SZ*h*.71f-x*.31f,edge+tip],face,'V',.099f,gold,Surface.Bronze);
            var q=seat+edge+SZ*h*.64f-x*.24f;
            On(f.Ovoid("Inset",q,face,.31f,.26f,bronze,Surface.Runestone),spike);
            Brief(On(f.Light("Spark",seat+tip,1.52f,gold,Surface.Starburst,.94f),spike),1.19f+.022f*i,.43f);
        }
        var bottom=seat+x*1.53f+SZ*.19f;
        var crest=HcBend(bottom,p,-SZ*.53f+face*.36f);
        var stroke=HcRide(f,"Lift",crest,0,1.32f,.28f);
        HcLamp(stroke,c,gold,6,3.21f,1.226f,1.81f);
        HcWake(f,"Pressure",crest,1.32f,.28f,16,1.57f,gold,bronze);
        for(int j=-3;j<=3;j++){
            var r=bottom+x*.264f*j;
            HcGrow(On(f.Limb("Edge",r,r+SZ*1.47f+x*j*.173f,.26f,salt,Surface.Mint,kind:Shape.FacetedBlade),stroke),1.239f+.013f*j,.139f,1.69f);
            var ray=Brief(f.Streak("Spray",p+x*j*.21f,p+SZ*1.31f+x*j*.43f,.57f,gold,.93f),1.56f,.41f);
            ray.Travel=SZ*.73f;
        }
        HcBurst(c,HcWorld(m),1.6f,1.32f,17);
        Brief(f.Light("Lift",p,3.18f,salt,Surface.Starburst,.98f),1.576f,.32f);
        if(RidgeStudy?.Success==true)Challenge(c,f,m,1.74f,gold);
        // The dragon's own hide hardens in the light it raised.
        WardShell(f,c,c.Who.Id,gold,1.938f,2.84f);
        return .46f;
    }

    float CliffHunter(Casting c)
    {
        c.Beats(.718f,1.073f,1.754f,2.738f);
        if(RidgeStudy is not {Success:true} state)return 1.073f;
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.74f);
        var face=HcCam(c);var x=SZ.Cross(face);
        int m=state.Host;var p=HcChest(c,m);var jaw=SpMouth(c);
        var wing=HcFoot(c,c.Who.Id)+x*1.3f+SZ*.61f;
        var shade=new Color("372545");var night=new Color("9953d4");var light=new Color("97ffed");
        var mark=p+SZ*1.12f;
        Brief(f.Floor("Haste",HcFoot(c,m)+SZ*.12f,2.68f,light,Surface.Accretion,.92f),.04f,1.651f).SpinDegreesPerSecond=192;
        HcWake(f,"Alert",HcBend(mark,wing,face*2.51f),.153f,.31f,17,.74f,light,shade);
        Brief(f.Light("Hook shadow",wing,3.36f,night,Surface.Smoke,.96f),.311f,.823f);
        var bank=p+face*3.84f+x*2.39f+SZ*.77f;
        Vector3 Hunt(float t)=>t<=1.327f?wing.Lerp(bank,Ease(t,1.073f,1.327f))+SZ*1.11f*Crest((t-1.073f)/.254f):
            bank.Lerp(p-x*.16f,Ease(t,1.327f,1.601f));
        var claw=HcTour(f,"Hook",Hunt,0,1.712f);
        claw.Hinge=face;claw.Turn.AddRange([(.31f,94),(.974f,-24),(1.326f,-39),(1.623f,83)]);
        claw.Sizes.AddRange([(0,.0001f),(.33f,.0001f),(.366f,.04f),(.861f,.93f),(1.28f,1.17f),(1.63f,.87f),(1.783f,.001f)]);
        HcLamp(claw,c,night,5.86f,3.24f,.38f,1.72f);
        for(int i=-1;i<=1;i++){
            var o=x*i*.79f;
            var tip=o-x*.56f-SZ*(.951f-.23f*Math.Abs(i));
            Forged(f,claw,"Talon",[SZ*1.57f,o+SZ*.82f,o+x*.163f,tip],face,'K',.337f,shade,Surface.Runestone);
            var edge=face*.24f;
            Forged(f,claw,"Amethyst",[edge+SZ*1.59f,edge+o+SZ*.82f,edge+o+x*.19f,edge+tip],face,'V',.112f,night,Surface.Mint);
            Brief(On(f.Light("Claw fire",wing+tip,1.41f,night,Surface.Flame,.95f),claw),.68f,1.059f).Sparks=(night,23,1.521f,.51f);
            var cut=p+x*i*.31f;
            HcGrow(f.Streak("Rip",cut+SZ*.81f+x*.68f,cut-SZ*.91f-x*.66f,.57f,night,.98f),1.511f,.111f,1.954f);
        }
        HcWake(f,"Pursuit",u=>Hunt(1.07f+.53f*u),1.07f,.53f,21,1.49f,night,shade);
        HcBurst(c,HcWorld(m),1.6f,1.22f,13);
        Brief(f.Light("Theft",p,3.74f,light,Surface.Starburst,.98f),1.569f,.37f);
        Slivers(f,p,x,1.41f,14,shade,1.609f,.186f);
        var route=HcBend(p,jaw,face*2.54f+x*1.27f+SZ*.83f);
        for(int i=-1;i<=1;i++){
            var speed=HcRide(f,"Stolen haste",route,0,1.61f+.037f*i,.586f);
            var q=p+x*i*.29f+SZ*(.17f*i*i);
            HcGrow(On(f.Ovoid("Quick wind",q,x,.31f,.67f,light,Surface.Plasma),speed),1.576f,.077f,2.284f);
            HcGrow(On(f.Light("Quick light",q,1.21f,light,Surface.Corona,.83f),speed),1.576f,.077f,2.284f);
        }
        HcWake(f,"Snatched",route,1.61f,.586f,12,1.16f,light,shade);
        return 1.073f;
    }
}
