using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record BasilCase(string Mode,bool Awake,int Blue){
        public bool Resist=>Mode=="resist";
        public bool Off=>Mode=="off";
    }
    public BasilCase? BasilStudy;
    static readonly Color EyeSap=new("c9fc35"),JadeScale=new("246446"),GraySalt=new("a58370"),SlateLip=new("453848");
    Vector3 LowSnout(Casting c)=>HcFoot(c,c.Who.Id)+W(K9Dir(c))*1.021f+SZ*.832f;

    float VenomLook(Casting c){
        var go=F26HcStoneGaze(c);var f=DrillFloor(c,1.735f);int m=c.Marks[0];
        var lid=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Eye"));lid.Tone=null;
        lid.Pieces.RemoveAll(p=>p.Name.StartsWith("Slab ")||p.Name.StartsWith("Stone "));
        var eye=lid.Pieces.First(p=>p.Name=="Eye");
        eye.Scale=1.239f;
        foreach(var p in lid.Pieces){
            if(p.Name is "Lid -1" or "Lid 1")
                for(int j=2;j<=3;j++)p.Path[j]=p.Origin+(p.Path[j]-p.Origin)*.591f;
            if(p.Name=="Iris ring"){p.Thickness=.128f;p.Scale=1.276f;p.Surface=Surface.Mint;}
            if(p.Name=="Pupil")p.Width=.213f;
            if(p.Name=="Ball"){p.Surface=Surface.Ivory;p.Blend=Blend.Solid;p.Colour=JadeScale;}
            if(p.Name is "Gleam" or "Eye shine")p.Alpha*=.318f;
        }
        DenTrail(f,LowSnout(c),eye.Origin,SZ*.473f,EyeSap,.013f,.223f,.923f);
        var chest=HcChest(c,m);
        DenTrail(f,eye.Origin,chest,SZ*.036f,EyeSap,.591f,.127f,1.397f);
        Slivers(f,chest,HcCam(c),1.375f,11,EyeSap,.722f,.169f);
        Brief(f.Light("Lid closes",eye.Origin,2.173f,EyeSap,Surface.Corona,.686f),1.038f,.318f);
        return go;
    }

    float MarbleBlind(Casting c){
        float go=F26StoneGaze(c);var state=BasilStudy!;
        var f=DrillFloor(c,2.318f);int m=c.Marks[0],id=c.Who.Id;
        var n=HcCam(c);var x=SZ.Cross(n);var from=LowSnout(c);var face=HcCrown(c,m)-SZ*.331f;
        var stare=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Stare"));
        stare.Tone=null;
        stare.Pieces.RemoveAll(p=>p.Name.StartsWith("Gaze ")||p.Name.StartsWith("Eye ")||p.Name=="Stare"||
            (state.Resist&&(p.Name.StartsWith("Blindfold")||p.Name.StartsWith("Dark")||p.Name.StartsWith("Flake"))));
        foreach(int d in new[]{1,-1}){
            var a=from+x*d*.337f;var b=face+x*d*.239f+SZ*d*.147f;
            Brief(f.Light("Eye",a,1.238f,EyeSap,Surface.Iris,.974f),.041f,1.514f);
            for(int i=0;i<15;i++){
                float u=i/15f;
                Vector3 Point(float v)=>a.Lerp(b,v)+(x*.249f*d+SZ*(.62f*d-.442f)+n*.429f)*Crest(v);
                var ray=f.Limb("Beam",Point(u),Point(u+.067f),.121f,EyeSap,Surface.Mint);
                HcGrow(ray,.719f+u*.294f,.052f,1.495f-u*.262f,.095f);
            }
            DenTrail(f,a,b,(x*.249f*d+SZ*(.62f*d-.442f)+n*.429f),WhiteEdge,.732f,.316f,.633f);
        }
        Brief(f.Light("Glare",face,2.279f,EyeSap,Surface.Starburst,.971f),1.014f,.27f);
        if(!state.Resist){
            Slivers(f,face,x,1.271f,9,GraySalt,1.713f);
        }
        if(!state.Off){
            DenTrail(f,HcChest(c,id)+n*.4f,HcChest(c,m)+n*.4f,-SZ*1.317f,MoonRed,1.103f,.426f,1.042f);
        }
        return go;
    }

    float QuarryShot(Casting c){
        float go=F26HcStoneSpit(c);int m=c.Marks[0];var state=BasilStudy!;
        var f=DrillFloor(c,2.114f);
        var spit=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Maw"));spit.Tone=null;
        var origin=spit.Pieces.First(p=>p.Name=="Maw").Origin;
        var delta=LowSnout(c)-origin;
        if(state.Off)spit.Pieces.RemoveAll(p=>p.Name.StartsWith("Ward ")||p.Name is "Stripped" or "Break ring");
        foreach(var p in spit.Pieces){
            if(p.Name.StartsWith("Ward plate")||p.Name=="Ward band"){
                p.StartAt=.018f;SpUntil(p,.785f,.057f);p.Alpha=.854f;
            }
            if(p.Name.StartsWith("Ward shard")||p.Name is "Ward broken" or "Break ring")p.StartAt-=.194f;
            if(p.Name=="Hawk"||p.Name=="Maw"||p.Name.StartsWith("Spittle "))p.Origin+=delta;
            if(!p.Name.StartsWith("Stone ")&&!p.Name.StartsWith("Chip "))continue;
            int k=p.Name[^1]-'0';
            p.Lavish=k>=7;p.Scale=k<7?1.936f:1.242f;
            p.Surface=Surface.Masonry;p.Colour=k%2==0?new Color("938264"):new Color("d9ceac");p.Segments=6;
            p.Origin+=delta;
            var ground=HcFoot(c,c.Who.Id)+SpScatter(k,1.162f)+SZ*.087f;
            p.Path[0]=ground;p.Path[1]=p.Origin;p.PathAt[1]=.312f;
            for(int j=2;j<=9;j++){
                float u=(j-1)/8f;
                p.Path[j]+=delta*(1-u)+SpScatter(k,.712f)*Crest(u);
                p.PathAt[j]=.616f+.261f*u+.015f*(k%4);
            }
            p.Path.Insert(2,p.Origin);p.PathAt.Insert(2,.595f);
            p.Sizes.AddRange([(1.287f,1),(1.591f,.014f)]);
        }
        DenTrail(f,LowSnout(c),HcChest(c,m),SZ*.176f,EyeSap,.556f,.304f,1.106f);
        Slivers(f,HcChest(c,m),HcCam(c),1.291f,9,GraySalt,1.052f);
        return go;
    }

    float TileBile(Casting c){
        var go=F26ToxicHide(c);var state=BasilStudy!;
        var f=DrillFloor(c,2.266f);var n=HcCam(c);var x=SZ.Cross(n);
        var dome=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Flesh"));
        dome.Position+=K9Dir(c)*.919f;
        var bed=W(dome.Position-c.Centre)+SZ*.128f;
        dome.Pieces.RemoveAll(p=>p.Name.StartsWith("Pool ")||p.Name.StartsWith("Sting ")||p.Name.StartsWith("Taint ring ")||
            p.Name.StartsWith("Ichor run ")||p.Name.StartsWith("Ichor bead ")||p.Name.StartsWith("Haze "));
        DenTrail(f,LowSnout(c),bed,SZ*1.186f,LionGold,.012f,.167f,1.343f);
        Brief(f.Floor("Seep",bed,3.61f,JadeScale,Surface.Accretion,.865f),.158f,1.923f);
        foreach(var p in dome.Pieces.Where(p=>p.Name.StartsWith("Flap "))){
            var open=p.Turn[2];p.Turn[2]=(open.At,-71);
        }
        foreach(int m in c.Marks){
            var a=bed+SZ*.782f;var b=HcFoot(c,m)+SZ*.197f;
            var arc=SZ*1.318f+x*(m==state.Blue?1.162f:-1.162f);
            DenTrail(f,a,b,arc,LionGold,.718f,.332f,1.119f);
            for(int k=0;k<14;k++){
                float u=k/14f;
                Vector3 Jet(float v)=>a.Lerp(b,v)+arc*Crest(v);
                HcGrow(f.Limb("Ichor",Jet(u),Jet(u+.074f),.158f,LionGold,Surface.Mint),.697f+u*.33f,.075f,1.152f+u*.261f,.149f);
            }
            Brief(f.Floor("Scald",b,2.641f,LionGold,Surface.Wave,.934f),1.036f,.708f);
            Slivers(f,b,x,1.208f,8,LionGold,1.046f);
            if(state.Off)continue;
        }
        return go;
    }

    float GraniteSleep(Casting c){
        float go=F26StoneLull(c);
        var s=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Rise 0"));s.Tone=null;
        var f=DrillFloor(c,2.25f);var n=HcCam(c);var x=SZ.Cross(n);
        foreach(var p in s.Pieces){
            if(p.Name.StartsWith("Ground ")||p.Name.StartsWith("Hush ")||p.Name.Contains("cracks",StringComparison.OrdinalIgnoreCase))p.Alpha*=.23f;
            if(p.Name.StartsWith("Staple ")){p.Scale=1.481f;p.Colour=LionGold;p.Surface=Surface.Mint;}
            if(p.Name.StartsWith("Rise ")){
                var pos=p.Origin with{Z=.128f};
                DenTrail(f,LowSnout(c),pos,SZ*.487f,GraySalt,.014f,.173f+.031f*(p.Name[^1]-'0'),.886f);
                Brief(f.Floor("Fault",pos,1.813f,WhiteEdge,Surface.Fracture,.838f),.15f,1.824f);
                Slivers(f,pos,x,1.183f,6,GraySalt,1.557f);
            }
            if(!p.Name.StartsWith("Link ")&&!p.Name.StartsWith("Pin "))continue;
            var low=p.Path[3];
            if(p.Name.StartsWith("Link ")){
                p.Width=.873f;p.Height=.873f;p.Thickness=.184f;
                if(p.Name[^1]%2==0){p.Colour=GraySalt;p.Surface=Surface.Ivory;}
            }
            int j=p.Name[^1]-'0';var anchor=s.Pieces.Single(a=>a.Name=="Rise "+(p.Name[^3]-'0'+(j<=4?0:2))).Origin;
            p.Path[4]=low;p.PathAt[4]=1.066f-p.StartAt;
            p.Path.AddRange([anchor+SZ*.149f,anchor-SZ*.517f]);
            p.PathAt.AddRange([1.397f-p.StartAt+.021f*Math.Abs(4-j),1.566f-p.StartAt]);
            SpUntil(p,1.591f,.085f);
        }
        foreach(int m in c.Marks){
            HcBurst(c,HcWorld(m),1.05f,2.624f,8);
        }
        return go;
    }

    float StonyLikeness(Casting c){
        var go=SculptStoneBasilisk(c);var f=DrillFloor(c,2.983f);var m=c.Marks[0];
        var x=SZ.Cross(HcCam(c));
        var likeness=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Bust"));
        var sweep=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Eye 1"));
        likeness.Tone=null;sweep.Tone=null;
        if(BasilStudy!.Resist)likeness.Pieces.Clear();
        else{
            likeness.Pieces.RemoveAll(p=>p.Name.StartsWith("Ground glow")||p.Name=="Stone ring"||p.Name=="Break ring");
            foreach(var p in likeness.Pieces.Where(p=>p.Name.StartsWith("Slab ")))p.Width*=1.218f;
            // Build the stone head from the collar while the outer staves close.
            var cap=likeness.Pieces.Single(p=>p.Name=="Bust");
            cap.Path[0]=cap.Origin-SZ*.757f;
            cap.Sizes.AddRange([(0,.032f),(.184f,1.092f),(.423f,1.023f),(.809f,1),(.993f,.219f)]);
            foreach(var p in likeness.Pieces){
                if(p.Name=="Head"){p.Height=.975f;p.Width=.83f;p.Colour=GraySalt;}
                if(p.Name.StartsWith("Stave ")){
                    var v=p.Origin with{Z=0};v=v.Normalized();
                    p.Path[3]-=v*.213f;p.Path[4]-=v*.213f;
                }
                if(p.Name.StartsWith("Slab ")){p.Surface=Surface.Masonry;p.Colour=GraySalt;}
            }
            foreach(int d in new[]{1,-1}){
                var arm=cap.Origin+SY*d*.708f;
                var elbow=arm+SY*d*.243f-SZ*.777f;
                On(HcSpan(likeness.Limb("Arm",arm,elbow,.463f,GraySalt,Surface.Masonry,kind:Shape.BevelBlock),1.021f,2.126f),cap);
                On(HcSpan(likeness.Limb("Cuff",elbow,elbow-SY*d*.699f-SZ*.317f+SX*.649f,.431f,SlateLip,Surface.Masonry,kind:Shape.BevelBlock),1.024f,2.129f),cap);
                On(HcSpan(likeness.Ovoid("Stare",cap.Origin+SZ*.587f+SY*d*.149f+SX*.397f,SY,.116f,.187f,EyeSap,Surface.Mint),1.186f,1.821f),cap);
                var path=HcFoot(c,m)+x*d*1.161f;
                DenTrail(f,path,HcCrown(c,m)+SZ*.529f,x*d*.498f,EyeSap,1.185f,.411f,.859f);
            }
        }
        var chest=HcChest(c,m);
        HcBurst(c,HcWorld(m),1.6f,3.414f,10);
        Brief(f.Light("Strike",chest,2.581f,EyeSap,Surface.Starburst,.858f),1.542f,.314f);
        return go;
    }

    float Sediment(Casting c){
        c.Beats(.65f,1.135f,1.78f,2.727f);
        var f=DrillFloor(c,2.756f);var n=HcCam(c);var x=SZ.Cross(n);
        var src=HcFoot(c,c.Who.Id);var tip=LowSnout(c)+SZ*.743f;
        DenTrail(f,src-W(K9Dir(c))*.942f+SZ*.47f,tip,SZ*.619f,GraySalt,.009f,.398f,1.643f);
        foreach(int m in c.Marks){
            int dir=m==BasilStudy!.Blue?1:-1;
            var p=HcCrown(c,m)+n*.584f+SZ*.682f;
            DenTrail(f,tip,p,SZ*.421f+x*dir*.647f,GraySalt,.388f,.347f,1.244f);
            for(int j=-6;j<=6;j++){
                var a=p+x*(.201f*j)+SZ*(.341f-.015f*j*j);
                var b=a-SZ*(1.512f-.021f*j*j);
                int distance=Math.Abs(j);float born=.676f+distance*.042f;
                var veil=f.Limb("Silt",a,b,.337f,j%3==0?new Color("605273"):new Color("5b5269"),Surface.Masonry,.954f);
                veil.Blend=Blend.Alpha;veil.UvScroll=new(0,-1.831f);
                var lid=f.Ovoid("Lash",b,x,.243f,.341f,j%2==0?LionGold:WhiteEdge,Surface.Mint);
                if(j%2==0){
                    var seam=f.Limb("Vein",a+n*.181f,b+n*.181f,.062f,WhiteEdge,Surface.Mint);
                    HcGrow(seam,1.268f+.021f*distance,.261f,1.791f,.165f);
                }
                foreach(var piece in new[]{veil,lid}){
                    HcSpan(piece,born,2.151f,.252f);
                    piece.Animate=(part,t)=>{
                        float time=t+born;float fall=Ease(time,1.083f+.016f*distance,1.606f);
                        float peel=Ease(time,1.688f,2.147f);
                        var edge=a.Lerp(b,fall*(1-.95f*peel))+x*(dir*peel*.839f)+SZ*(1.13f*peel);
                        if(part==lid)part.Node.Position=edge;
                        else{
                            part.Node.Position=a+x*(dir*peel*.839f)+SZ*peel;
                            part.Node.Position+=SZ*(.13f*peel);
                            part.Node.Scale=new(1,1,Math.Max(.034f,fall)*(1-.95f*peel));
                        }
                    };
                }
                if(j%3==0)Brief(f.Light("Powder",b,1.478f,GraySalt,Surface.Smoke,.687f),1.586f,.606f).Travel=x*dir*.931f;
            }
            Slivers(f,HcChest(c,m),x,1.862f,9,GraySalt,1.588f);
            HcBurst(c,HcWorld(m),1.6f,3.447f,9);
        }
        return .381f;
    }

    float VeinMirror(Casting c){
        c.Beats(.829f,1.122f,1.721f,2.769f);
        var f=DrillFloor(c,2.784f);var n=HcCam(c);var x=SZ.Cross(n);
        var m=BasilStudy!.Blue;var foe=HcChest(c,m);
        var hurt=HcChest(c,c.Who.Id)+n*.59f;
        DenTrail(f,foe,hurt,SZ*.733f,TornSeal,.039f,.388f,1.372f);
        FuryReaction(c,c.Who.Id,.429f,.107f);
        for(int i=0;i<8;i++){
            var d=x.Rotated(n,i*.7854f);
            HcGrow(f.Limb("Critical",hurt+d*.227f,hurt+d*(i%2==0?1.415f:.798f),.282f,i%2==0?LionGold:TornSeal,Surface.Mint,kind:Shape.Cone),.401f,.089f,.684f);
        }
        var hinge=f.Hub("Hinge",hurt);hinge.Hinge=x;
        hinge.Turn.AddRange([(0,76),(.441f,76),(.947f,-13),(1.14f,0),(1.35f,0),(1.775f,76)]);
        hinge.Sizes.AddRange([(0,.023f),(.42f,.066f),(.918f,1),(1.348f,1),(1.816f,.018f)]);
        var mirror=hurt+SZ*1.027f;
        On(f.Ovoid("Mirror",mirror,n,1.947f,.212f,SteelBlue,Surface.Ivory),hinge);
        for(int d=-1;d<=1;d+=2){
            var a=hurt+n*.128f;var b=mirror+n*.124f+x*d*1.018f;var crown=mirror+SZ*1.335f+n*.127f;
            var bend=b+SZ*.47f-x*d*.128f;
            On(f.Limb("Heel",a,b,.226f,GraySalt,Surface.Bronze),hinge);
            On(f.Limb("Rim",b,bend,.219f,LionGold,Surface.Mint),hinge);
            On(f.Limb("Tip",bend,crown,.236f,LionGold,Surface.Mint),hinge);
            for(int j=0;j<4;j++){
                var root=mirror+x*d*(.471f+.088f*j)-SZ*(.663f-.289f*j);
                On(f.Limb("Scute",root,root+x*d*.596f+SZ*.425f,.342f,SteelBlue,Surface.Ivory,kind:Shape.Cone),hinge);
            }
        }
        for(int k=-2;k<=2;k++){
            var p=mirror+n*.156f+x*(k*.217f);
            var d=(x*.219f+SZ*.483f)*(1-.103f*Math.Abs(k));
            On(HcGrow(f.Limb("Flash",p-d,p+d,.133f,WhiteEdge,Surface.Mint),.859f+.057f*k,.1f,1.254f),hinge);
        }
        DenTrail(f,mirror,foe,SZ*.297f,AquaEdge,1.148f,.446f,1.393f);
        Brief(f.Light("Turn",mirror,3.381f,WhiteEdge,Surface.Starburst,.928f),1.082f,.386f);
        Brief(f.Light("Answer",foe,2.191f,AquaEdge,Surface.Corona,.84f),1.571f,.374f);
        if(!BasilStudy.Resist){
            for(int j=-3;j<=3;j++){
                var p=HcFoot(c,m)+x*.246f*j;
                var pick=f.Limb("Rime",p,p+SZ*(1.948f-.139f*j*j)+x*.181f*j,.509f,AquaEdge,Surface.Veil,.73f,kind:Shape.Cone);
                HcGrow(pick,1.591f+.021f*Math.Abs(j),.149f,2.483f,.218f);
            }
            Slivers(f,foe,x,1.438f,11,WhiteEdge,2.298f,.157f);
        }
        return 1.093f;
    }

    float RayFault(Casting c){
        c.Beats(.642f,.982f,1.794f,2.864f);
        var f=DrillFloor(c,2.864f);var n=HcCam(c);var x=SZ.Cross(n);
        var state=BasilStudy!;var m=c.Marks[0];var src=LowSnout(c);
        var p=HcChest(c,m)+n*.559f;
        if(state.Awake){
            var q=HcChest(c,m)+HcCam(c)*.41f;
            DenTrail(f,src,q,SZ*.512f,WhiteEdge,.165f,.423f,1.09f);
            Slivers(f,q,x,1.157f,11,LionGold,.588f);
        }
        Brief(f.Light("Pinhole",src,1.528f,LionGold,Surface.Starburst,.935f),.024f,1.747f);
        for(int j=0;j<3;j++){
            var r=f.Streak("Bore",src,p,j==0?.247f:.446f,j==0?WhiteEdge:LionGold,j==0?.978f:.534f);
            Brief(r,.841f+j*.207f,.507f,.138f);
        }
        DenTrail(f,src,p,SZ*.018f,LionGold,.629f,.352f,1.193f);
        for(int i=0;i<6;i++){
            var d=x.Rotated(n,i*1.0472f+.18f);var side=n.Cross(d);
            var start=p+d*.081f;
            for(int k=0;k<5;k++){
                var arm=start+d*.336f+side*(k%2==0?.195f:-.158f);
                float a=.924f+.052f*i+.064f*k;
                HcGrow(f.Limb("Fissure",start,arm,.202f,SlateLip,Surface.Runestone),a,.059f,1.952f);
                HcGrow(f.Limb("Core",start+n*.098f,arm+n*.098f,.116f,LionGold,Surface.Mint),a+.026f,.041f,1.916f);
                if(k==2)HcGrow(f.Limb("Hairline",arm,arm+(d+side)*.423f,.114f,WhiteEdge,Surface.Mint),a+.055f,.085f,1.812f);
                start=arm;
            }
            Slivers(f,start,d,.731f,4,GraySalt,1.598f+.031f*i,.16f);
        }
        HcBurst(c,HcWorld(m),1.6f,4.191f,15);
        return .611f;
    }

    float CrawlStone(Casting c){
        c.Beats(.648f,1.106f,1.807f,2.814f);
        var f=DrillFloor(c,2.814f);var n=HcCam(c);var x=SZ.Cross(n);
        var start=HcFoot(c,c.Who.Id)+W(K9Dir(c))*.749f+SZ*.084f;
        Brief(f.Floor("Stamp",start,2.623f,GraySalt,Surface.Wave,.927f),.034f,.587f);
        foreach(int m in c.Marks){
            bool slow=BasilStudy!.Off!=(m==BasilStudy.Blue);
            int dir=m==BasilStudy.Blue?1:-1;
            var toe=HcFoot(c,m)+SZ*.043f;
            Vector3 At(float u)=>start.Lerp(toe,u)+x*(dir*1.543f*Crest(u))+SZ*.036f;
            for(int i=0;i<13;i++){
                float u=i/12f;var a=At(u);var d=(At(u+.035f)-a).Normalized();var side=SZ.Cross(d);
                float t=.144f+1.367f*u,sz=i==12?1.312f:.465f+.296f*u;
                var slab=f.Hub("Step",a);slab.Hinge=side;
                slab.Turn.AddRange([(0,76),(t,76),(t+.182f,-18),(t+.375f,4),(t+.779f,0)]);
                slab.Path.AddRange([a-SZ*1.733f,a-SZ*1.733f,a+SZ*sz*.519f,a-SZ*.147f,a-SZ*2.398f]);
                slab.PathAt.AddRange([0,t,t+.132f,t+.427f,t+.823f]);
                On(f.Limb("Tooth",a-d*.382f,a+d*.261f+SZ*sz,.731f+.321f*u,i%2==0?SlateLip:GraySalt,Surface.Masonry,kind:Shape.FacetedBlade),slab);
                for(int s=-1;s<=1;s+=2){
                    var v=side*.337f*s;
                    On(f.Limb("Strata",a+v-d*.091f,a+v+d*.323f+SZ*(sz*.829f),.109f,LionGold,Surface.Mint),slab);
                }
                if(i%3==0)Slivers(f,a,side,.997f,6,GraySalt,t+.171f,.118f);
                On(f.Limb("Rim",a+d*.237f+SZ*sz-side*.34f,a+d*.237f+SZ*sz+side*.34f,.139f,LionGold,Surface.Mint),slab);
                Brief(f.Floor("Split",a,1.61f,GraySalt,Surface.Fracture,.867f),t,.796f);
            }
            HcBurst(c,HcWorld(m),1.6f,3.176f,9);
            if(!slow)continue;
        }
        return .117f;
    }
}
