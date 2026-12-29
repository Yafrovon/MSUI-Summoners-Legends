using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record OrchardCase(string Mode,bool Awake,int Blue){
        public bool Off=>Mode=="off";
        public bool Resist=>Mode=="resist";
        public bool Single=>Mode=="single";
    }
    public OrchardCase? OrchardStudy;
    static readonly Color SpurPink=new("f1345d"),BayLeaf=new("4e893e"),RotSap=new("b1e536"),Oxblood=new("852432");
    static void LiveVine(Sculpt f,Func<float,float,Vector3> line,int sections,float at,float end,float width,Color tone,int spacing=4){
        for(int j=0;j<sections;j++){
            float u=j/(float)sections,step=1f/sections;
            var bark=f.Limb("Vine",default,SZ,width*(1-.38f*u),tone,Surface.Bark);
            HcSpan(bark,at,end,.067f);
            bark.Animate=(part,age)=>{
                float t=age+at;
                var a=line(u,t);var b=line(u+step,t);
                part.Node.Position=a;
                var delta=b-a;
                part.Node.Visible=delta.LengthSquared()>.0001f;
                if(part.Node.Visible)part.Node.Basis=K2Aimed(delta*1.079f);
            };
            if(spacing<=0||j%spacing!=1)continue;
            int turn=(j/spacing)%2==0?1:-1;
            var spur=f.Limb("Spur",default,SZ,.918f*width,WhiteEdge,Surface.Ivory,kind:Shape.Cone);
            HcSpan(spur,at,end,.059f);
            spur.Animate=(part,age)=>{
                var a=line(u,age+at);var v=line(u+step,age+at)-a;
                part.Node.Visible=v.LengthSquared()>.001f;
                if(!part.Node.Visible)return;
                part.Node.Position=a;
                var side=v.Cross(SX).Normalized();
                if(side.LengthSquared()<.01f)side=SY;
                part.Node.Basis=K2Aimed((side*turn-v.Normalized()*.54f)*Math.Min(width*1.702f,v.Length()*1.311f));
            };
        }
    }
    float RamAugur(Casting c){
        float go=F20HcRamHorn(c);var f=DrillFloor(c,1.682f);int m=c.Marks[0];
        var horn=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Horn"));horn.Tone=null;
        var coil=horn.Pieces.First(p=>p.Name=="Horn");coil.Scale=1.628f;
        var face=HcCam(c);var side=SZ.Cross(face);
        var hand=coil.Origin;
        Vector3 Bend(int i){
            float a=i*.731f-2.127f;
            return hand+(side*MathF.Cos(a)+SZ*MathF.Sin(a))*(.694f-.054f*i)+face*(i-4)*.068f;
        }
        horn.Pieces.RemoveAll(p=>p.Name.StartsWith("Horn ")&&p.Name!="Horn burst"||p.Name.StartsWith("Smoulder "));
        for(int i=0;i<9;i++){
            float width=.409f-.028f*i;
            var line=horn.Limb("Ram curl",Bend(i),Bend(i+1),width,WhiteEdge,Surface.Ivory,kind:i==8?Shape.Cone:Shape.Cylinder);
            HcGrow(On(line,coil),.054f+i*.019f,.085f,.661f,.039f);
            var ring=horn.Ovoid("Ram ridge",Bend(i),Bend(i+1)-Bend(i),width+.032f,.17f,i%3==0?LionGold:MoonShade,Surface.Bronze);
            HcGrow(On(ring,coil),.051f+i*.019f,.085f,.656f,.041f);
        }
        var mouth=Bend(0);
        HcSpan(On(horn.Ovoid("Mouth",mouth,face,.326f,.162f,MoonShade,Surface.Runestone),coil),.053f,.66f);
        var plume=On(horn.Light("Smoke",mouth,.914f,MoonViolet,Surface.Smoke,.797f),coil);
        Brief(plume,.075f,.584f);plume.Travel=-side*.536f+SZ*.297f;
        DenTrail(f,HcCrown(c,c.Who.Id),coil.Origin,SZ*.482f,MoonViolet,.007f,.193f,1.269f);
        foreach(var p in horn.Pieces){

            if(p.Name.StartsWith("Broken horn")){p.Lavish=false;p.Scale=1.753f;p.Colour=WhiteEdge;}
            if(p.Name.StartsWith("Hoof ")){
                p.Origin=HcFoot(c,m)+face*1.209f+side*(p.Name.EndsWith("-1")?-.389f:.389f)+SZ*.095f;
                p.Scale=1.821f;p.Euler+=new Vector3(0,31,0);
            }
        }
        return go;
    }

    float RoseCanker(Casting c){
        float go=F20CankerRose(c);var f=DrillFloor(c,2.166f);
        var bush=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Hip 0"));bush.Tone=null;
        var bed=W(bush.Position-c.Centre)+SZ*.104f;
        DenTrail(f,HcFrame(c).Hand,bed,SZ*.729f,RotSap,.001f,.154f,1.039f);
        foreach(var p in bush.Pieces){
            if(p.Name=="Rise")p.Sizes.AddRange([(0,.819f),(.346f,1.194f),(.991f,1.194f),(1.415f,.513f),(1.842f,.039f)]);
            if(p.Name.StartsWith("Cane ")||p.Name.StartsWith("Arch ")){
                p.Width*=1.803f;
                p.Hinge=SY;p.Turn.AddRange([(0,0),(1.042f-p.StartAt,0),(1.466f-p.StartAt,p.Name[^1]%2==0?71:-72)]);
            }
            if(p.Name.StartsWith("Husk ")||p.Name.StartsWith("Split "))p.Origin*=1.194f;
            if(p.Name.StartsWith("Hip ")||p.Name.StartsWith("Husk ")){
                p.Scale=1.672f;p.Surface=Surface.Mint;p.Colour=SpurPink;p.Lavish=false;
            }
            if(p.Name.StartsWith("Leaf ")){p.Scale=1.314f;p.Lavish=false;}
            if(p.Name.StartsWith("Ground "))p.Alpha*=.406f;
            if(p.Name.StartsWith("Rot mote ")){p.Scale=1.649f;p.Colour=RotSap;}
        }
        int i=0;
        foreach(var m in c.Marks){
            var name="Hip "+(i++%6);
            var bud=bush.Pieces.Single(p=>p.Name==name);
            var pos=bed+bud.Origin*1.194f;
            Slivers(f,bed,SZ,1.663f,6,BayLeaf,1.324f+i*.116f,.248f);
            Slivers(f,pos,HcCam(c),.973f,6,SpurPink,.794f,.122f);
            DenTrail(f,pos,HcChest(c,m),SZ*.863f,RotSap,.812f,.236f,.908f);
        }
        return go;
    }
    float RiverCord(Casting c){
        c.Beats(.491f,.667f,1.121f,2.092f);
        var go=F20BriarLash(c);var state=OrchardStudy!;
        var old=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Whip"));
        old.Pieces.RemoveAll(p=>p.Name=="Whip"||p.Name.StartsWith("Reed ")||p.Name.StartsWith("Pearl thorn ")||
            (state.Off&&(p.Name.StartsWith("Ward")||p.Name.StartsWith("Sink ")||p.Name.StartsWith("Drop ")||p.Name is "Puddle" or "Ripple" or "Whirl")));
        foreach(var p in old.Pieces){
            if(p.Name=="Ward"){p.StartAt=.003f;p.Scale=1.573f;SpUntil(p,.207f,.026f);}
            if(p.Name.StartsWith("Ward half")||p.Name.StartsWith("Sink ")){p.StartAt-=.184f;p.Scale=1.417f;p.Lavish=false;}
        }
        int m=c.Marks[0];var f=DrillFloor(c,2.11f);var x=SZ.Cross(HcCam(c));var hand=MoonSocket(f,c,1);
        var chest=HcChest(c,m);var n=HcCam(c);
        Vector3 Whip(float u,float t){
            var a=hand();float open=Ease(t,.273f,.738f)*(1-Ease(t,1.075f,1.513f));
            var v=x.Rotated(n,u*10.59f+t*8.44f);
            var coil=a+(v*.817f+SZ*.312f)*u;
            var hook=chest+x.Rotated(SZ,6.91f*(u-.624f)/.376f+1.113f)*(.796f-.369f*Ease(t,.797f,.98f))+SZ*(u-.742f);
            var edge=chest+x.Rotated(SZ,1.113f)*(.796f-.369f*Ease(t,.797f,.98f))-SZ*.118f;
            var line=u>.624f?hook:a.Lerp(edge,u/.624f)+SZ*Crest(u/.624f)*(.336f+.21f*MathF.Sin(t*14));
            return a.Lerp(coil.Lerp(line,open),Ease(t,.038f,.244f)*(1-Ease(t,1.361f,1.611f)));
        }
        LiveVine(f,Whip,34,.034f,1.622f,.266f,Oxblood,3);
        Vector3 Vein(float u,float t){
            float amount=Ease(t,.071f,.286f)*(1-Ease(t,1.345f,1.594f));
            return Whip(u,t)+(SZ*MathF.Cos(28*u+t*8)*.127f+n*.144f)*amount;
        }
        LiveVine(f,Vein,36,.042f,1.612f,.117f,RotSap,0);
        var tip=Brief(f.Light("Catch",default,1.417f,LionGold,Surface.Corona,.918f),.147f,1.347f,.142f);
        tip.Animate=(p,t)=>p.Node.Position=Whip(1,t+.147f);
        SocketLight(f,hand,.021f,.316f,RotSap);
        SocketLight(f,hand,1.293f,1.621f,AquaEdge);
        if(!state.Off)Slivers(f,chest,x,1.656f,9,AquaEdge,.786f);
        Brief(f.Light("Whip tip",chest,2.732f,WhiteEdge,Surface.Starburst,.96f),.932f,.26f);
        return go;
    }

    float RindCup(Casting c){
        float go=F20HcGourd(c);var f=DrillFloor(c,2.52f);int m=c.Marks[0];
        var cup=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Gourd"));cup.Tone=null;
        var shell=cup.Pieces.First(p=>p.Name=="Gourd");
        var hand=MoonSocket(f,c,1);
        Vector3 Cord(float u,float t){
            var a=hand();var b=shell.Origin;
            return a.Lerp(a.Lerp(b,u)-SZ*Crest(u)*.389f,Ease(t,.003f,.197f)*(1-Ease(t,1.888f,2.106f)));
        }
        LiveVine(f,Cord,8,.002f,2.12f,.092f,SpurPink,0);
        foreach(var p in cup.Pieces){
            if(p.Name.StartsWith("Wisp ")||p.Name.StartsWith("Cut star ")){p.Lavish=false;p.Scale=1.518f;}
            if(p.Name.StartsWith("Cord")||p.Name.StartsWith("Knot"))p.Width*=1.75f;
            if(p.Name.StartsWith("Wisp ")||p.Name.StartsWith("Spirit trail ")||p.Name.StartsWith("Swallowed ")){
                p.StartAt+=.12f;
            }
            if(p.Name.StartsWith("Cut star ")||p.Name.StartsWith("Star beam ")||p.Name is "Stopped" or "Stopper ring" or "Stopper")
                p.StartAt+=.151f;
        }
        return go;
    }

    float BitterPipes(Casting c){
        float go=F20MockingPipes(c);var f=DrillFloor(c,2.526f);
        var pipes=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Pipes"));pipes.Tone=null;
        var n=HcCam(c);var x=SZ.Cross(n);
        var shift=n*2.396f-x*1.417f;
        pipes.Position+=new Vector3(shift.X,0,-shift.Y);
        pipes.Rotation=new Vector3(0,Mathf.Atan2(n.Y,n.X),0);
        var root=W(pipes.Position-c.Centre)+SZ*.083f;
        DenTrail(f,HcCrown(c,c.Who.Id),root,SZ*.556f,RotSap,.007f,.176f,1.082f);
        foreach(var part in pipes.Pieces){
            if(part.Name=="Pipes")part.Sizes.AddRange([(0,.131f),(.271f,1),(1.264f,1),(1.565f,.086f)]);
            if(part.Name.StartsWith("Mouth "))part.StartAt=.183f+.03f*(part.Name[^1]-'0');
            if(part.Name.StartsWith("Reed ")){
                part.Sizes.AddRange([(0,.17f),(.187f,1)]);
                part.Colour=LionGold;part.Surface=Surface.Ivory;
            }
            if(part.Name.StartsWith("Sour note")){part.Lavish=false;part.Scale=1.257f;}
        }
        foreach(var s in c.Stages)s.Pieces.RemoveAll(p=>p.Name.StartsWith("Hush ")||p.Name.StartsWith("Jeer "));
        for(int j=0;j<3;j++){
            float at=.529f+j*.124f;
            var stem=root+SZ*(4.063f-j*.433f)+x*((j-1)*.619f);
            Brief(f.Light("Note",stem,1.664f,RotSap,Surface.Corona,.921f),at-.069f,.342f);
            foreach(var m in c.Marks)
                DenTrail(f,stem,HcChest(c,m),x*(j-1)*.914f+SZ*.573f,RotSap,at,1.05f-at,.681f);
        }
        foreach(var m in c.Marks){
            HcBurst(c,HcWorld(m),1.05f,2.412f,7);
        }
        return go;
    }

    float HedgeGate(Casting c){
        var go=F20ThornGarden(c);var f=DrillFloor(c,2.931f);
        var maze=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Ring 0"));maze.Tone=null;
        DenTrail(f,HcFrame(c).Hand,SZ*.163f,SZ*.294f,RotSap,.011f,.35f,1.31f);
        maze.Pieces.RemoveAll(p=>p.Name.StartsWith("Drinker")||p.Name.StartsWith("Mote "));
        foreach(var p in maze.Pieces.ToArray()){
            if(p.Name.Contains("racks")||p.Name=="Break ring")p.Alpha*=.214f;
            if(p.Name.StartsWith("Ground "))p.Alpha*=.254f;
            if(p.Name.StartsWith("Cane ")){
                p.Width=.269f;
                if(p.Name[^1]=='2'||p.Name[^1]=='5'){
                    p.Sizes.Clear();HcGrow(p,1.094f,.184f,2.347f);
                    p.Colour=Oxblood;p.Hinge=SZ;
                    p.Turn.AddRange([(0,58),(.094f,47),(.185f,0)]);
                }
            }
            if(p.Name.StartsWith("Thorn ")){p.Width=.208f;p.Lavish=false;}
            if(p.Name.StartsWith("Rose ")){
                p.Scale=.824f;p.Colour=LionGold;p.Surface=Surface.Mint;
                for(int j=0;j<5;j++){
                    var v=SX.Rotated(SZ,j*1.2566f);
                    var petal=On(maze.Ovoid("Rose petal",p.Origin+v*.214f,v,.238f,.397f,j%2==0?SpurPink:Oxblood,Surface.Mint),p.Parent!);
                    HcGrow(petal,1.204f,.141f,2.296f);
                    petal.Sizes.AddRange([(.659f,1),(.947f,.083f)]);
                }
            }
            if(p.Name.StartsWith("Ring "))p.Path[2]=-SZ*1.614f;
        }
        foreach(int m in c.Marks){
            if((m==OrchardStudy!.Blue)!=OrchardStudy.Off){
                int start=f.Pieces.Count;
                foreach(var part in f.Pieces.Skip(start))part.Origin+=SZ*.092f;
                start=f.Pieces.Count;
                foreach(var part in f.Pieces.Skip(start))part.Origin-=SZ*.208f;
            }
        }
        return go;
    }

    float BinderRoots(Casting c){
        c.Beats(.631f,1.082f,1.781f,2.816f);
        var f=DrillFloor(c,2.839f);var m=c.Marks[0];var n=HcCam(c);var x=SZ.Cross(n);
        var toe=HcFoot(c,m)+SZ*.108f;var chest=HcChest(c,m)+n*.294f;
        foreach(int d in new[]{-1,1}){
            var root=toe+x*d*1.437f;
            DenTrail(f,HcFrame(c).Hand,root,SZ*.942f+x*d*1.642f,RotSap,.064f,.403f,1.129f);
            Brief(f.Floor("Sprout",root,2.132f,BayLeaf,Surface.Fracture,.931f),.381f,1.989f);
            Vector3 Knot(float u,float t){
                float v=u*Ease(t,.401f,1.217f)*(1-Ease(t,1.944f,2.564f));
                float turn=Ease(t,1.142f,1.602f)*(1-Ease(t,1.721f,2.193f));
                float a=d*(v*9.512f+1.004f+turn);
                var curve=x*MathF.Cos(a)+n*MathF.Sin(a);
                var reach=1.46f-.717f*turn;
                var twist=chest+curve*reach+SZ*(v*.986f-.328f+.335f*MathF.Sin(v*9.11f+d*1.52f));
                return root.Lerp(twist,Math.Clamp(v*3.71f,0,1));
            }
            LiveVine(f,Knot,35,.404f,2.587f,.241f,d==1?BayLeaf:Oxblood,3);
            var hook=f.Limb("Hook",default,SZ,.353f,WhiteEdge,Surface.Ivory,kind:Shape.Cone);
            HcSpan(hook,.415f,2.552f);
            hook.Animate=(p,t)=>{
                var end=Knot(1,t+.415f);
                p.Node.Position=end;
                p.Node.Basis=K2Aimed((chest-end).Normalized()*.783f);
            };
            Slivers(f,root,x,.974f,6,BayLeaf,2.397f);
        }
        HcBurst(c,HcWorld(m),1.6f,4.391f,13);
        Brief(f.Light("Bind",chest,3.148f,WhiteEdge,Surface.Starburst,.934f),1.538f,.339f);
        return 1.082f;
    }
    float PollenWind(Casting c){
        c.Beats(.647f,1.024f,1.741f,2.769f);
        var f=DrillFloor(c,2.769f);var x=SZ.Cross(HcCam(c));var hand=HcFrame(c).Hand;
        var sprout=hand+SZ*1.169f;
        Brief(f.Light("Seed light",hand,2.372f,RotSap,Surface.Corona,.884f),.003f,.716f);
        foreach(int m in c.Marks){
            int d=m==OrchardStudy!.Blue?1:-1;
            var wound=HcChest(c,m);
            for(int j=0;j<28;j++){
                float angle=j*2.411f;
                var offset=x*MathF.Cos(angle)+SZ*MathF.Sin(angle);
                var mid=sprout+x*d*1.41f+offset*(.287f+.057f*j);
                var arch=SZ*.764f+x*d*1.357f+offset*.792f;
                var seed=f.Ovoid("Seed",hand,SZ,.118f+.038f*(j%3),.24f,j%2==0?LionGold:WhiteEdge,Surface.Mint);
                float at=.019f+.014f*j;float fly=.826f+.009f*j;
                HcSpan(seed,at,1.844f);
                seed.Path.AddRange([hand,mid,mid]);
                seed.PathAt.AddRange([0,.741f-at,fly-at]);
                for(int k=1;k<=10;k++){
                    float u=k/10f;
                    seed.Path.Add(mid.Lerp(wound+offset*.238f,u)+arch*Crest(u));
                    seed.PathAt.Add(fly-at+u*(1.6f-fly));
                }
                seed.Path.Add(wound+offset*1.413f-SZ*.287f);seed.PathAt.Add(1.839f-at);
                if(j%3==1){
                    var silk=f.Limb("Filament",hand,hand+offset*.539f,.044f,WhiteEdge,Surface.Mint);
                    HcSpan(silk,at,1.758f);
                    silk.Path.AddRange(seed.Path);silk.PathAt.AddRange(seed.PathAt);
                    silk.SpinDegreesPerSecond=187*d;
                }
            }
            var cloud=Brief(f.Light("Dust",sprout,3.026f,RotSap,Surface.Smoke,.722f),.597f,1.238f);
            cloud.Path.AddRange([sprout,sprout+x*d*1.39f,wound,wound+SZ*.786f]);
            cloud.PathAt.AddRange([0,.332f,1.003f,1.234f]);
            HcBurst(c,HcWorld(m),1.6f,2.641f,8);
            int count=OrchardStudy.Off?0:OrchardStudy.Resist?(d==1?1:0):2;
            for(int i=0;i<count;i++){
                var stain=Brief(f.Light("Stain",wound+x*(.374f-i*.719f),1.261f,RotSap,Surface.Veil,.827f),1.609f+.105f*i,.713f);
                stain.Blend=Blend.Alpha;
            }
        }
        return .691f;
    }

    float ScorchFlowers(Casting c){
        c.Beats(.755f,1.125f,1.774f,2.742f);
        var f=DrillFloor(c,2.774f);var n=HcCam(c);var x=SZ.Cross(n);
        var flame=HcCrown(c,c.Who.Id)+SZ*.754f;
        DenTrail(f,HcFrame(c).Hand,flame,SZ*.313f,LionGold,.011f,.226f);
        Brief(f.Light("Sun",flame,3.259f,LionGold,Surface.Starburst,.932f),.134f,1.718f);
        foreach(int m in c.Marks){
            bool selected=OrchardStudy!.Off!=(m==OrchardStudy.Blue);
            var root=HcFoot(c,m)+n*.723f+SZ*.128f;
            var head=root+SZ*1.372f;
            DenTrail(f,flame,root,SZ*1.169f,LionGold,.206f,.346f);
            Brief(f.Floor("Drought",root,2.759f,LionGold,Surface.Fracture,.949f),.454f,1.841f);
            var stem=HcGrow(f.Limb("Stem",root,head,.216f,BayLeaf,Surface.Bark),.511f,.322f,2.147f);
            stem.Sizes.AddRange([(1.136f,1),(1.533f,.021f)]);
            var bud=f.Hub("Pistil",head);
            bud.Sizes.AddRange([(0,.014f),(.645f,.018f),(.988f,1),(1.546f,1),(1.831f,.032f)]);
            On(f.Ovoid("Core",head,n,.734f,.341f,selected?RotSap:LionGold,Surface.Mint),bud);
            if(selected)HaloLoop(f,head,n,2.691f,.104f,RotSap,.91f,1.572f);
            for(int j=0;j<11;j++){
                var v=x.Rotated(n,j*.5712f);
                float at=.686f+.023f*j;var basePetal=head+v*.626f;
                var petal=f.Ovoid("Petal",basePetal,v,.431f,1.087f,j%2==0?SpurPink:WhiteEdge,Surface.Ivory);
                HcGrow(petal,at,.278f,2.152f+.028f*j,.268f);
                var end=head+x*(1.523f+.579f*(j%3))+v*.734f;
                petal.Path.AddRange([head,basePetal,basePetal,end+SZ*.841f,end-SZ*.988f]);
                petal.PathAt.AddRange([0,.274f,1.302f+.029f*j-at,1.864f-at,2.212f-at]);
                var dry=f.Limb("Chaff",basePetal,basePetal+v*.612f,.176f,LionGold,Surface.Ivory,kind:Shape.Cone);
                HcGrow(dry,1.302f+.029f*j,.214f,2.313f,.292f);
                dry.Path.AddRange([basePetal,end+SZ*.841f,end-SZ*1.263f+x*.489f]);
                dry.PathAt.AddRange([0,1.864f-dry.StartAt,2.297f-dry.StartAt]);dry.SwingDegrees=398;
                petal.Hinge=n;petal.Turn.AddRange([(0,0),(1.307f-at,0),(2.21f-at,316)]);
                petal.Sizes.AddRange([(1.406f-at,1),(2.159f-at,.046f)]);
            }
            for(int j=-2;j<=2;j++){
                var at=head+SZ*j*.297f;
                var wind=Brief(f.Streak("Hot air",at-x*.917f,at+x*.688f,.167f,LionGold,.788f),1.132f+.068f*(j+2),.694f);
                wind.Travel=x*2.669f;
            }
            HcBurst(c,HcWorld(m),1.6f,3.42f,8);
        }
        return .313f;
    }

    float HungFruit(Casting c){
        c.Beats(.739f,1.184f,1.794f,2.965f);
        var f=DrillFloor(c,2.965f);var n=HcCam(c);var x=SZ.Cross(n);
        var state=OrchardStudy!;int m=c.Marks[0];int count=state.Off||state.Awake?0:state.Single?1:2;
        var wound=HcChest(c,m);var hand=MoonSocket(f,c,1);
        var top=wound+n*.719f+SZ*1.019f;
        var stalk=HcGrow(f.Limb("Stalk",wound,top,.319f,Oxblood,Surface.Bark),.018f,.366f,2.243f);
        stalk.Sizes.AddRange([(1.643f,1),(2.106f,.021f)]);
        Brief(f.Light("Parasite",wound,2.264f,SpurPink,Surface.Smoke,.716f),.009f,1.737f);
        Vector3 Pull(float t)=>hand().Lerp(top,Ease(t,.433f,1.194f)*(1-Ease(t,1.593f,2.194f)))+SZ*.993f*Crest(Ease(t,1.588f,2.193f));
        Vector3 Tether(float u,float t){
            var a=hand();
            return a.Lerp(Pull(t),u)+SZ*Crest(u)*(.369f+1.214f*(1-Ease(t,.764f,1.521f)))*Ease(t,.261f,.696f)*(1-Ease(t,1.649f,2.238f));
        }
        LiveVine(f,Tether,27,.261f,2.251f,.173f,Oxblood,5);
        SocketLight(f,hand,.139f,.577f,SpurPink);
        var hook=f.Hub("Hook",top);
        hook.Animate=(p,t)=>p.Node.Position=Pull(t);
        hook.Sizes.AddRange([(0,.012f),(.214f,.016f),(.489f,1),(1.146f,1),(1.456f,.869f),(2.119f,1),(2.374f,.014f)]);
        for(int j=0;j<12;j++){
            Vector3 Point(int k)=>top+x.Rotated(n,k*.42f)*.529f;
            On(f.Limb("Barb",Point(j),Point(j+1),.179f,WhiteEdge,Surface.Ivory,kind:j==11?Shape.Cone:Shape.Cylinder),hook);
        }
        for(int j=0;j<count;j++){
            var q=top+x*(j-(count-1)*.5f)*1.247f;
            HcGrow(f.Limb("Twig",top,q+SZ*.352f,.177f,BayLeaf,Surface.Bark),.277f,.222f,1.681f);
            var fruit=f.Hub("Fruit",q);
            fruit.Sizes.AddRange([(0,.012f),(.232f,.019f),(.823f,1.134f),(1.431f,1),(2.123f,.824f),(2.286f,.018f)]);
            fruit.Animate=(p,t)=>p.Node.Position=Pull(Math.Max(1.25f,t))+q-top;
            On(f.Ovoid("Flesh",q,SZ,1.042f,1.147f,SpurPink,Surface.Mint),fruit);
            On(f.Limb("Leaf",q+SZ*.519f,q+SZ*.72f+x*.41f,.294f,BayLeaf,Surface.Bark,kind:Shape.Cone),fruit);
            On(f.Light("Juice",q,1.674f,MoonViolet,Surface.Corona,.681f),fruit);
            Slivers(f,q,x,1.262f,6,SpurPink,1.593f,.174f);
        }
        HcBurst(c,HcWorld(m),1.6f,2.885f+count*1.074f,8+count*4);
        Brief(f.Light("Tear",wound,2.115f+count*.733f,WhiteEdge,Surface.Starburst,.915f),1.549f,.324f);
        if(count>0){
            int id=c.Who.Id;
            SocketLight(f,hand,2.081f,2.416f,RotSap);
            GreenRise(f,c,id,2.179f);
        }
        return .476f;
    }
}
