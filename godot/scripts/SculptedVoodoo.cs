using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public OrchardCase? VoodooStudy;
    static readonly Color SaltTeal=new("28f4bf"),FeverSun=new("fcba4b"),DeepIndigo=new("3a187a");
    static void TurnMask(Sculpt s,Vector3 local,Vector3 n){
        s.Position+=new Vector3(local.X,local.Z,-local.Y);
        s.Rotation=new(0,Mathf.Atan2(n.Y,n.X),0);s.Tone=null;
    }
    void IdolSpark(Sculpt f,Casting c,Vector3 destination,float t,Color hue){
        var hand=MoonSocket(f,c,0);
        SocketLight(f,hand,.008f,t+.089f,hue);
        DenTrail(f,hand(),destination,SZ*.492f,hue,.015f,t-.015f,1.172f);
    }
    float BoneFetish(Casting c){
        float go=BasicHex(c);int m=c.Marks[0];var f=DrillFloor(c,1.614f);
        var shrine=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Fetish"));shrine.Tone=null;
        var hub=shrine.Pieces.First(p=>p.Name=="Fetish");
        hub.GrowFrom=1;hub.Scale=2.17f;hub.SwingDegrees=0;
        hub.Sizes.AddRange([(0,.072f),(.136f,1),(.354f,.914f),(.406f,.278f)]);
        hub.Hinge=SZ;hub.Turn.AddRange([(0,-72),(.112f,-151),(.298f,-117),(.392f,-82)]);
        var n=HcCam(c);var x=SZ.Cross(n);
        IdolSpark(f,c,HcFrame(c).Hand,.28f,RotSap);
        foreach(var p in shrine.Pieces){
            if(p.Name=="Head"){p.Surface=Surface.Carving;p.Colour=Oxblood;}
            if(p.Name.StartsWith("Bead"))p.Colour=WhiteEdge;
            if(p.Name.StartsWith("Eye glow")){p.Colour=RotSap;p.Scale=1.364f;}
            if(p.Name.StartsWith("Eye "))p.Scale*=1.334f;
            if(p.Name=="Jaw"){p.Scale=1.453f;p.Colour=WhiteEdge;p.Hinge=SY;p.Turn.AddRange([(0,0),(.197f,45),(.339f,58),(.39f,0)]);}
        }
        var chest=HcChest(c,m);
        Slivers(f,chest,x,1.773f,8,Oxblood,.716f,.259f);
        Slivers(f,chest,SZ,1.169f,5,WhiteEdge,.739f,.341f);
        return go;
    }
    float StewingPot(Casting c){
        float go=SculptPlague(c);var f=DrillFloor(c,2.216f);
        var pot=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Brew"));pot.Tone=null;
        var bed=W(pot.Position-c.Centre);var lip=bed+SZ*2.416f;
        IdolSpark(f,c,bed+SZ*.163f,.231f,FeverSun);
        foreach(var s in c.Stages)s.Pieces.RemoveAll(p=>p.Name.StartsWith("No mending ")||p.Name.StartsWith("Miasma "));
        foreach(var p in pot.Pieces){
            if(p.Name.StartsWith("Bubble ")){p.Scale=1.427f;p.Lavish=false;}
            if(p.Name=="Ladle")p.Width*=1.638f;
            if(p.Name.StartsWith("Lick "))p.Colour=FeverSun;
            if(p.Name.StartsWith("Spill "))p.Sizes.AddRange([(.391f,1),(.753f,.031f)]);
        }
        var state=VoodooStudy!;
        foreach(var m in c.Marks){
            bool poison=!state.Off&&(!state.Resist||m==state.Blue);
            bool block=!state.Off&&(!state.Resist||m!=state.Blue);
            var x=SZ.Cross(HcCam(c))*(m==state.Blue?1:-1);
            var target=HcChest(c,m);
            DenTrail(f,lip,target,SZ*1.276f+x*.657f,RotSap,.704f,.346f,1.14f);
            HcBurst(c,HcWorld(m),1.05f,3.106f,9);
        }
        return go;
    }
    float BubbleFish(Casting c){
        var go=F2HcPuffer(c);var f=DrillFloor(c,2.163f);
        var pod=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Puffer"));pod.Tone=null;
        var fish=pod.Pieces.First(p=>p.Name=="Puffer");fish.Scale=1.246f;
        var ahead=HcFrame(c).Ahead;
        var face=HcCam(c);
        var pose=fish.Animate!;
        fish.Animate=(p,t)=>{
            pose(p,t);
            var look=ahead.Lerp(face,.777f*(1-Ease(t,.543f,.726f))+.246f).Normalized();
            p.Node.Basis=HcTurnTo(ahead,look)*p.Node.Basis;
        };
        var outflow=fish.Path.Last();
        IdolSpark(f,c,fish.Origin,.187f,AquaEdge);
        foreach(var p in pod.Pieces){
            if(p.Name.StartsWith("Eye ")||p.Name.StartsWith("Pupil ")){p.Lavish=false;p.Scale=1.37f;}
            if(p.Name.StartsWith("Pupil ")){
                int d=p.Name.EndsWith("-1")?-1:1;
                p.Origin+=(HcFrame(c).Left*d+ahead*.6f+SZ*.3f).Normalized()*.061f+ahead*.031f;
                p.Scale=1.754f;
            }
            if(p.Name=="Lips"){p.Scale=1.741f;p.Colour=SpurPink;}
            if(p.Name.StartsWith("Prickle ")){p.Width*=1.573f;p.Colour=WhiteEdge;p.Lavish=false;}
            if(p.Name.StartsWith("Bubble ")){p.Scale=1.321f;p.Colour=SaltTeal;p.Lavish=false;}
            if(p.Name.StartsWith("Pop ")){p.Scale=1.83f;p.Lavish=false;}
        }
        Brief(f.Light("Brine",outflow,2.617f,AquaEdge,Surface.Starburst,.911f),1.45f,.377f);
        Slivers(f,outflow,SZ,1.331f,11,SaltTeal,1.521f,.343f);
        return go;
    }
    float AxeOfTeeth(Casting c){
        float go=F2MaskSplitter(c);int m=c.Marks[0];var f=DrillFloor(c,2.104f);var state=VoodooStudy!;
        var old=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Hatchet"));
        var axe=old.Pieces.First(p=>p.Name=="Hatchet");
        var x=SZ.Cross(HcCam(c));var aim=HcChest(c,m);
        var at=HcFoot(c,m)+W(K9Dir(c))*1.25f+x*1.155f+SZ*.18f;
        var hand=MoonSocket(f,c,0);
        SocketLight(f,hand,.009f,.55f,FeverSun);
        DenTrail(f,hand(),HcFrame(c).Hand,SZ*.418f,WhiteEdge,.041f,.416f,.968f);
        axe.GrowFrom=1;axe.Sizes.AddRange([(0,.053f),(.116f,1.673f),(.353f,1.483f),(.663f,1.591f),(1.149f,1.591f),(1.288f,.046f)]);
        for(int i=0;i<=8;i++)axe.PathAt[i]=.119f+.292f*i/8;
        var side=W(K9Dir(c)).Cross(x).Z;
        axe.Path[^1]+=SY*side*1.155f+SZ*.284f;
        var crack=old.Pieces.Single(p=>p.Name=="Bite");crack.Origin+=SY*side*1.155f;
        axe.Path.Insert(9,SZ*aim.Z);axe.PathAt.Insert(9,.6f);
        axe.Turn.Clear();axe.Turn.AddRange([(0,0),(.118f,0),(.411f,737),(.6f,802),(.74f,879)]);
        foreach(var p in old.Pieces){
            if(p.Name.StartsWith("Ward half")){
                p.PathAt[1]=.41f;p.PathAt[2]=.572f;p.PathAt[3]=.818f;
                p.Turn.Clear();p.Hinge=SX;
                p.Turn.AddRange([(0,0),(.411f,0),(.823f,p.Origin.Y>0?-81:81)]);
                p.Sizes.AddRange([(0,1.245f),(.498f,1.245f),(.927f,.032f)]);
            }
            if(p.Name.StartsWith("Tusk")){p.Colour=new Color("f1ba74");p.Width*=1.238f;}
            if(p.Name=="Haft"){p.Width*=1.948f;p.Colour=Oxblood;}
            if(p.Name is "Split" or "Cleave"||p.Name.StartsWith("Splinter "))p.StartAt-=.187f;
        }
        if(state.Off)old.Pieces.RemoveAll(p=>p.Name.StartsWith("Ward half")||p.Parent?.Name.StartsWith("Ward half")==true||
            p.Name.StartsWith("Splinter ")||p.Name is "Split" or "Cleave");
        Brief(f.Light("Strike",aim,2.81f,WhiteEdge,Surface.Starburst,.92f),1.014f,.257f);
        HcBurst(c,HcWorld(m),1.05f,3.91f,11);
        Slivers(f,at,x,1.517f,7,FeverSun,1.567f,.231f);
        Brief(f.Light("Unwind",at+SZ*.513f,2.46f,SaltTeal,Surface.Accretion,.84f),1.49f,.458f).SpinDegreesPerSecond=418;
        return go;
    }
    float StrawPin(Casting c){
        float go=F2VoodooBrand(c);int m=c.Marks[0];var f=DrillFloor(c,2.265f);
        var doll=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Doll"));
        var n=HcCam(c);var x=SZ.Cross(n);var state=VoodooStudy!;
        var bed=n*3.061f-x*5.45f;
        TurnMask(doll,bed-W(doll.Position-c.Centre),n.Rotated(SZ,.306f));
        IdolSpark(f,c,bed,.167f,MoonViolet);
        foreach(var p in doll.Pieces){
            if(p.Name.StartsWith("Pin ")){p.Width=.126f;p.Colour=WhiteEdge;p.Sizes.AddRange([(0,.091f),(.063f,1),(1.189f-p.StartAt,1),(1.449f-p.StartAt,.044f)]);}
            if(p.Name.StartsWith("Bead ")){p.Scale=1.714f;p.Colour=SpurPink;SpUntil(p,1.314f,.152f);}
            if(p.Name.StartsWith("Stitch ")){p.Width=.095f;p.Lavish=false;}
        }
        foreach(var s in c.Stages)s.Pieces.RemoveAll(p=>p.Name.StartsWith("Tie ")||state.Resist&&p.Name.StartsWith("Brand "));
        var q=bed+SZ*1.977f+n*.599f;
        DenTrail(f,q,HcChest(c,m),SZ*.531f,SpurPink,.907f,.145f,1.239f);
        Slivers(f,q,x,1.642f,11,FeverSun,1.368f,.251f);
        HcBurst(c,HcWorld(m),1.05f,2.816f,8);
        return go;
    }
    void FrayCharm(Sculpt f,Casting c,int m,float at,Vector3 sink,bool spare){
        var n=HcCam(c);var x=SZ.Cross(n);
        var chest=HcChest(c,m)+n*.638f;
        for(int i=0;i<=(spare?1:0);i++){
            var p=chest+x*i*1.548f;float until=i==0?at:2.588f;
            HcGrow(f.Ovoid("Borrowed guard",i==0?HcChest(c,m):p,SZ,i==0?2.41f:.57f,i==0?2.97f:.71f,AquaEdge,Surface.Plasma,i==0?.273f:.71f),.013f,.108f,until,.141f).UvScroll=new(.57f,-.413f);

        }
        Slivers(f,chest,x,1.246f,7,AquaEdge,at,.241f);
        DenTrail(f,chest,sink,SZ*.371f,AquaEdge,at,.249f,.714f);
    }
    float NoonMask(Casting c){
        float go=SculptTrollMagi(c);var f=DrillFloor(c,2.89f);var state=VoodooStudy!;
        var n=HcCam(c);var x=SZ.Cross(n);
        var mask=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Jaw"));
        var bed=HcFoot(c,c.Marks.FirstOrDefault(m=>m!=state.Blue,c.Marks[0]))+n*5.392f-x*3.493f;
        TurnMask(mask,bed-W(mask.Position-c.Centre),n);
        mask.Scale*=.911f;
        foreach(var s in c.Stages)s.Pieces.RemoveAll(p=>p.Name.StartsWith("Voice")||p.Name.StartsWith("Stitch ")||p.Name.StartsWith("Seam ")||p.Name.StartsWith("Hush "));
        var sun=bed+SZ*2.087f-n*.522f;
        IdolSpark(f,c,bed,.386f,DeepIndigo);
        var shade=f.Ovoid("Black sun",sun,n,4.591f,.173f,MoonShade,Surface.Runestone);
        HcGrow(shade,.341f,.521f,2.636f,.163f);shade.Sizes.AddRange([(1.677f,1),(2.272f,.033f)]);
        HaloLoop(f,sun,n,4.603f,.089f,FeverSun,.721f,2.026f);
        foreach(var p in mask.Pieces){
            if(p.Name.StartsWith("Eye fire")||p.Name.StartsWith("Eye glow")){
                p.Sizes.AddRange([(0,.169f),(.692f,1.354f),(1.268f,1.582f),(1.334f,.016f)]);
            }
            if(p.Name.StartsWith("Plank ")){
                p.Hinge=SX;
                p.Turn.AddRange([(0,0),(1.322f,0),(1.971f,p.Origin.Y<0?21:-21)]);
            }
        }
        foreach(var m in c.Marks){
            bool blue=m==state.Blue;
            var eye=bed+SZ*2.421f+x*(blue?.53f:-.53f);
            if(!state.Off)FrayCharm(f,c,m,1.186f,eye,!blue);
            Slivers(f,eye,x,1.986f,9,FeverSun,1.599f,.231f);
        }
        return go;
    }
    float RedBasin(Casting c){
        float go=F2BloodRite(c);var f=DrillFloor(c,2.953f);var state=VoodooStudy!;
        var tray=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Bowl"));tray.Tone=null;
        var foot=tray.Pieces.First(p=>p.Name=="Rise").Origin-W(c.Centre);
        var lip=foot+SZ*2.866f;
        IdolSpark(f,c,foot+SZ*.146f,.346f,SpurPink);
        foreach(var p in tray.Pieces){
            if(p.Name.StartsWith("Blood bead ")){p.Scale=1.647f;p.Colour=SpurPink;}
            if(p.Name.StartsWith("Cord ")){
                p.Width=.141f;p.Surface=Surface.Mint;p.Colour=Oxblood;
                p.Sizes.AddRange([(1.441f-p.StartAt,1),(1.659f-p.StartAt,.014f)]);
            }
        }
        bool empty=state.Off||state.Awake;
        foreach(int m in c.Marks){
            bool blue=m==state.Blue;
            if(!empty&&(!state.Resist||!blue)){
                FrayCharm(f,c,m,1.233f,lip,false);
            }
            DenTrail(f,HcChest(c,m),lip,SZ*.528f,SpurPink,1.59f,.317f,1.239f);
        }
        var id=c.Who.Id;
        GreenRise(f,c,id,2.144f);
        int gauge=f.Pieces.Count;
        foreach(var p in f.Pieces.Skip(gauge))p.Origin-=SZ*.14f+SZ.Cross(HcCam(c))*2.328f;
        return go;
    }
    float PaintedBreath(Casting c){
        c.Beats(.691f,.88f,1.811f,2.958f);
        var f=DrillFloor(c,2.958f);var n=HcCam(c);var x=SZ.Cross(n);int id=c.Who.Id,m=c.Marks[0];
        var a=HcFoot(c,id)+SZ*(SpEyes(id)*.946f)+n*.336f;var b=HcChest(c,m);
        Vector3 Curve(float t){
            float z=Ease(t,.644f,1.601f)-Ease(t,1.627f,2.246f);
            return a.Lerp(b,z)+SZ*(.735f+MathF.Sin(z*10.114f)*.582f)*Crest(z)
                +x*(1.237f-2.491f*Ease(t,1.474f,1.793f))*Crest(z);
        }
        Brief(f.Light("Mouth",a,2.484f,SaltTeal,Surface.Smoke,.85f),.005f,.855f).GrowFrom=.046f;
        var skull=HcTour(f,"Breath",Curve,0,2.515f);
        skull.Sizes.AddRange([(0,.018f),(.45f,.856f),(.714f,1.143f),(1.447f,.969f),(1.621f,1.381f),(2.161f,.913f),(2.378f,.027f)]);
        var spirit=On(f.Ovoid("Snout",a,n,1.261f,.912f,DeepIndigo,Surface.Plasma,.743f),skull);
        spirit.Blend=Blend.Alpha;
        On(f.Light("Breath fire",a,2.967f,SaltTeal,Surface.Smoke,.583f),skull);
        foreach(int d in new[]{-1,1}){
            var eye=a+n*.538f+x*.282f*d+SZ*.099f;
            On(f.Ovoid("Eye",eye,x,.191f,.396f,SaltTeal,Surface.Mint),skull);
            On(f.Limb("Tusk",eye-SZ*.209f,eye-SZ*.717f+x*d*.186f,.213f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),skull);
            On(f.Limb("Paint",eye+SZ*.103f,eye+SZ*.386f+x*d*.234f,.19f,FeverSun,Surface.Mint),skull);
        }
        for(int i=1;i<=21;i++){
            int j=i;float delay=.026f*i;
            float size=1.783f-.062f*i;
            var smoke=Brief(f.Light("Breath fog",a,size,i%3==0?MoonViolet:SaltTeal,Surface.Smoke,.508f),.179f+delay,2.181f,.328f);
            smoke.Animate=(p,t)=>p.Node.Position=Curve(t+.179f)+SZ*MathF.Sin(.619f*j+9*t)*.228f;
        }
        for(int j=0;j<4;j++){
            int strand=j;
            Vector3 Brush(float u,float t){
                float lag=u*.576f;var q=Curve(Math.Max(0,t-lag));
                float phase=t*7.8f-u*9.7f+strand*1.571f;
                float spread=(1-u)*.618f*Ease(t,.237f,.611f)*(1-Ease(t,2.128f,2.618f));
                return q+(SZ*MathF.Sin(phase)+x*MathF.Cos(phase))*spread;
            }
            for(int i=0;i<26;i++){
                float u=i/26f;
                var paint=f.Limb("Brush stroke",default,SZ,(1.1f-u)*(strand==1?.142f:.089f),
                    j==1?FeverSun:j==2?WhiteEdge:SaltTeal,Surface.Plasma,.872f);
                HcSpan(paint,.309f,2.736f,.196f);
                paint.Animate=(p,t)=>{
                    t+=.309f;
                    var q=Brush(u,t);
                    var delta=Brush(u+1/26f,t)-q;
                    p.Node.Position=q;p.Node.Visible=delta.LengthSquared()>.0002f;
                    if(p.Node.Visible)p.Node.Basis=K2Aimed(delta*1.124f);
                };
            }
        }
        Brief(f.Light("Bite",b,3.21f,WhiteEdge,Surface.Starburst,.904f),1.537f,.307f);
        HcBurst(c,HcWorld(m),1.6f,3.932f,12);
        GreenRise(f,c,id,2.201f);
        return .621f;
    }
    float StolenSong(Casting c){
        c.Beats(.588f,.91f,1.734f,2.917f);
        var f=DrillFloor(c,2.917f);var n=HcCam(c);var x=SZ.Cross(n);
        var mouth=HcFoot(c,c.Who.Id)+SZ*SpEyes(c.Who.Id);
        foreach(int m in c.Marks){
            bool blue=m==VoodooStudy!.Blue;
            bool main=blue!=VoodooStudy.Off;
            var throat=HcFoot(c,m)+SZ*(SpEyes(m)*.834f)+n*.327f;
            for(int j=0;j<3;j++){
                int k=j;float start=.074f+j*.164f;
                Color hue=j==1?FeverSun:WhiteEdge;
                var ripple=f.Hub("Voice",mouth);
                ripple.StartAt=start;
                ripple.Animate=(p,t)=>{
                    t+=start;
                    float u=Ease(t,.608f+start*.711f,1.573f);
                    var q=mouth.Lerp(throat,u)+x*(blue?1:-1)*Crest(u)*1.084f;
                    p.Node.Position=q;
                    float fade=Ease(t,start,start+.36f)*(1-Ease(t,1.578f,1.658f));
                    float w=(.591f+k*.262f)*fade;
                    var side=new Basis(x,n,SZ);
                    var scale=new Vector3(w,w,w*(1-.956f*Ease(t,1.298f,1.599f)));
                    p.Node.Basis=side*Basis.FromScale(new Vector3(Math.Max(.002f,scale.X),Math.Max(.002f,scale.Y),Math.Max(.002f,scale.Z)))*side.Transposed();
                };
                On(HaloLoop(f,mouth,n,2.422f,.173f,hue,start,1.663f),ripple);
                for(int i=-3;i<=3;i++){
                    float h=.296f+.281f*((i+5)%3);
                    var p=mouth+x*i*.239f;
                    var line=On(f.Limb("Chant",p-SZ*h,p+SZ*h,.079f,hue,Surface.Mint),ripple);
                    line.Animate=(l,t)=>l.Node.Scale=Vector3.One*(.661f+.297f*MathF.Sin(t*24+h*8));
                }
            }
            Brief(f.Light("Hush",throat,1.934f,WhiteEdge,Surface.Corona,.914f),1.512f,.243f);
        }
        return .586f;
    }
    float FenceOfBone(Casting c){
        float go=F2SpiritCage(c);var f=DrillFloor(c,2.869f);
        var post=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Knot"));
        post.Scale*=.872f;
        IdolSpark(f,c,SZ*.109f,.436f,FeverSun);
        foreach(var p in post.Pieces){
            if(p.Name.StartsWith("Stake ")){
                p.Colour=Oxblood;p.Width=.387f;p.PathAt[2]=1.462f;p.PathAt[3]=1.803f;
            }
            if(p.Name.StartsWith("Knot"))SpUntil(p,1.552f,.149f);
            if(p.Name.StartsWith("Lashing ")||p.Name.StartsWith("Stay ")){
                p.Width=.121f;p.Colour=FeverSun;p.Lavish=false;
                p.Sizes.AddRange([(1.28f-p.StartAt,1),(1.463f-p.StartAt,.031f)]);
            }
            if(p.Name.Contains("racks"))p.Alpha*=.248f;
        }
        foreach(var m in c.Marks){
            bool low=VoodooStudy!.Off&&m==VoodooStudy.Blue;
            int i=f.Pieces.Count;
            foreach(var p in f.Pieces.Skip(i))p.Origin-=SZ*.221f;
        }
        return go;
    }
    float PactVeins(Casting c){
        c.Beats(.617f,1.158f,1.758f,2.763f);
        var f=DrillFloor(c,2.772f);var n=HcCam(c);var x=SZ.Cross(n);int m=c.Marks[0];
        var chest=HcChest(c,m)+n*.474f;
        foreach(int d in new[]{1,-1}){
            var hand=DrillHand(c,d>0?1:0);
            DenTrail(f,chest,hand(),SZ*.917f+x*d*1.365f,RotSap,.016f,.447f,.873f);
            var knot=Brief(f.Light("Hand knot",default,1.439f,RotSap,Surface.Corona,.692f),.374f,1.615f);
            knot.Animate=(p,_)=>p.Node.Position=hand();
            for(int i=-1;i<=1;i++){
                int j=i;
                Vector3 VowBranch(float u,float t){
                    var a=hand();float v=u*Ease(t,.426f,.934f)*(1-Ease(t,1.611f,2.136f));
                    Vector3 elbow=a+x*d*.788f+SZ*.517f;
                    float wave=.129f*MathF.Sin(v*14-t*15)*Crest(v);
                    a+=SZ*wave;elbow+=x*wave;
                    return v<.492f?a.Lerp(elbow,v/.492f):elbow.Lerp(a+x*d*(1.622f+.388f*j)+SZ*(1.256f-.639f*j),(v-.492f)/.508f);
                }
                LiveVine(f,VowBranch,6,.416f,2.143f,.206f,j==0?WhiteEdge:RotSap,0);
                var flare=Brief(f.Light("Pulse",default,1.068f,RotSap,Surface.Spark,.914f),.411f,1.603f);
                flare.Animate=(p,t)=>p.Node.Position=VowBranch(1,t+.411f);
            }
            DenTrail(f,hand(),chest,x*d*1.717f+SZ*.414f,RotSap,1.143f,.456f,1.183f);
        }
        for(int i=0;i<5;i++){
            var v=x.Rotated(n,i*1.25664f);
            var cut=f.Limb("Fifth",chest+v*.434f,chest+v*1.186f,i==4?.518f:.269f,i==4?WhiteEdge:RotSap,Surface.Mint,kind:Shape.Cone);
            HcGrow(cut,1.594f,.095f,2.136f,.196f);
            cut.Travel=v*.769f;
        }
        Brief(f.Light("Accent",chest,2.914f,SaltTeal,Surface.Starburst,.938f),1.545f,.368f);
        return .461f;
    }
}
