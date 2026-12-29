using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record FenCase(int Blue,int Wolf,int[] Slowed,bool Awake,bool Success,bool Trigger);
    public FenCase? FenStudy;
    static readonly Color Loam=new("41272a"),Silt=new("895436"),Duckweed=new("8ac945"),
        MireGold=new("ffdc66"),FenIce=new("83f4ff"),Firefly=new("d6ff64"),InkMud=new("24152e");
    // Damp rim remains after the last root has slipped beneath it.
    static void FenPool(Sculpt f,Vector3 p,float width,float t,float end,Color tint)
    {
        var peat=Brief(f.Floor("Silt",p+SZ*.085f,width,Loam,Surface.Veil,.98f),t,end-t,.135f);
        peat.Blend=Blend.Alpha;peat.FadeOut=.256f;
        peat.Sizes.AddRange([(0,.02f),(.183f,1),(end-t-.267f,1),(end-t,.26f)]);
        var ripple=Brief(f.Floor("Bog water",p+SZ*.092f,width*.96f,tint,Surface.Wave,.81f),t+.023f,end-t-.034f,.125f);
        ripple.UvScroll=new(.121f,.36f);ripple.SpinDegreesPerSecond=81;ripple.FadeOut=.35f;
        for(int j=0;j<9;j++){
            var at=p+SX.Rotated(SZ,j*2.4f)*width*(.192f+.029f*(j%4));
            var b=Brief(f.Ovoid("Gas",at,SZ,.24f+.074f*(j%3),.353f,Loam,Surface.Mint,.68f),t+.068f+j*.063f,.36f,.24f);
            b.Travel=SZ*(.337f+.28f*(j%3));
        }
    }

    static void FenSpray(Sculpt f,Vector3 p,Vector3 bias,float t,int count,float reach)
    {
        for(int i=0;i<count;i++){
            var radial=SX.Rotated(SZ,i*2.399f);
            var end=(p+bias+radial*(reach*(.39f+.159f*(i%5)))) with{Z=-.26f};
            var path=HcLob(p,end,.341f+.372f*(i%5));
            var splash=HcRide(f,"Spray",path,t,t+.004f,.295f+.041f*(i%6),SZ);
            var drop=On(f.Ovoid("Droplet",p,SZ,.119f+.034f*(i%4),.296f+.147f*(i%3),i%4==0?MireGold:Silt,Surface.Mint),splash);
            drop.Segments=6;
        }
    }



    float BogTalons(Casting c)
    {
        c.Beats(.4f,.554f,.936f,1.761f);
        int m=c.Marks[0];var cam=HcCam(c);var x=HcAcross(cam);
        var aim=HcWorld(m,.613f);var dir=K9Dir(c);
        var grip=GraniteGrip(c,1.576f,(t,h)=>{
            var tip=aim+Camera.GlobalTransform.Basis.X*(Ease(t,.684f,.878f)-.5f)*2.52f;
            return (h+Vector3.Up*.977f+dir*.856f).Lerp(tip,Ease(t,.576f,.751f));
        });
        grip.Tone=null;grip.Lasts(1.356f);
        Brief(grip.Light("Sap",default,2.37f,Firefly,Surface.Spark,.958f),.027f,.647f,.156f).Sparks=(Duckweed,19,1.261f,.551f);
        for(int i=-1;i<=1;i++){
            var a=SX*i*.252f;var b=SX*i*.686f+SZ*1.039f;var tip=b+SZ*.561f-SY*.374f;
            HcGrow(grip.Limb("Bogwood",a,b,.347f,InkMud,Surface.Bark),.094f,.201f,.827f,.034f);
            HcGrow(grip.Limb("Hook",b-SZ*.15f,tip,.315f,Loam,Surface.Bark,kind:Shape.FacetedBlade),.186f,.199f,.838f,.035f);
            HcGrow(grip.Limb("Sap line",a-SY*.157f,b-SY*.151f,.15f,Firefly,Surface.Mint),.167f,.184f,.856f);
            HcGrow(grip.Limb("Shard tip",b.Lerp(tip,.257f),tip,.32f,MireGold,Surface.Mint,kind:Shape.FacetedBlade),.213f,.149f,.838f,.029f);
        }
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(1.761f);
        var p=HcChest(c,m)*.759f+cam*.47f;var d=W(dir);
        FenPool(f,d*.783f,3.342f,.593f,1.681f,Duckweed);
        for(int i=-1;i<=1;i++){
            var r=x*i*.253f;
            Brief(f.Streak("Rake",p+r-x*.638f+SZ*.604f,p+r+x*.561f-SZ*.472f,.391f,Firefly,.991f),.765f,.271f);
            var path=HcLob(p+r,d*.926f+r*1.76f-SZ*.621f,.44f);
            var shard=HcRide(f,"Spur",path,.793f,.808f,.411f);
            HcSpin(shard,x,13f);
            On(f.Limb("Broken claw",p+r-SZ*.27f,p+r+SZ*.367f,.211f,Loam,Surface.Bark,kind:Shape.FacetedBlade),shard);
        }
        FenSpray(f,p,d*.727f,.776f,17,.803f);
        return .554f;
    }

    float BankHammer(Casting c)
    {
        c.Beats(.61f,.744f,1.137f,2.184f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.184f);
        var cam=HcCam(c);var (hand,d,x)=HcFrame(c);
        var root=d*2.54f;var crown=root+SZ*2.85f;
        HcWake(f,"Slurry",HcBend(hand,root,x*1.529f),.016f,.257f,22,1.031f,MireGold,Loam);
        FenPool(f,d*1.176f,7.129f,.102f,2.167f,MireGold);
        var arm=f.Hub("Slam",root);
        arm.Path.AddRange([root-SZ*5,root,root,root,root-SZ*5]);
        arm.PathAt.AddRange([.214f,.59f,.742f,1.113f,1.697f]);
        arm.Hinge=SZ.Cross(-d).Normalized();
        arm.Turn.AddRange([(.36f,-7),( .826f,0),(.995f,67),(1.315f,84)]);
        On(f.Limb("Forearm",root-SZ,crown,1.268f,Silt,Surface.Bark),arm).Segments=9;
        On(f.Ovoid("Palm",crown,SZ,2.04f,1.946f,Loam,Surface.Bark),arm);
        for(int j=0;j<4;j++){
            var a=crown+x*(j-1.5f)*.51f+SZ*.324f;
            var b=a+SZ*(.96f-.066f*Math.Abs(j-1.5f));
            var finger=On(f.Hub("Curl",a),arm);finger.Hinge=arm.Hinge;
            finger.Turn.AddRange([(.498f,0),(.74f,81)]);
            On(f.Limb("Finger",a,b,.58f,Silt,Surface.Bark),finger);
            On(f.Ovoid("Knuckle",b,SZ,.607f,.618f,Silt,Surface.Masonry),finger);
            On(f.Limb("Fold",b,b-d*.697f,.566f,Loam,Surface.Bark),finger);
            On(f.Limb("Cord",b,b+SZ*.106f,.62f,MireGold,Surface.Mint),finger);
        }
        On(f.Limb("Thumb",crown+x*.91f,crown-d*1.168f+SZ*.245f,.683f,Silt,Surface.Bark),arm);
        for(int i=0;i<7;i++){
            var q=root+SZ*(.719f+.197f*i);
            On(f.Limb("Reed",q,q+SZ*.113f,1.349f,i%2==0?Duckweed:MireGold,Surface.Bark),arm);
        }
        var p=HcChest(c,m);
        Brief(f.Light("Splat",p+cam*.813f,4.16f,MireGold,Surface.Spark,.965f),.968f,.286f);
        FenSpray(f,p,default,.979f,37,2.557f);
        for(int j=0;j<11;j++){
            var a=SX.Rotated(SZ,Mathf.Tau*j/11)*.694f;
            var cake=K9Rise(f,"Cake",a,.92f,.974f,.082f,1.42f+.019f*j,.265f);
            On(f.Ovoid("Clod",a,SZ,.718f,1.161f+.231f*(j%3),Silt,Surface.Masonry),cake);
        }
        if(FenStudy?.Success==true){
            var t=CreateTween();t.TweenInterval(c.Clock.Real(1.046f));t.TweenCallback(Callable.From(()=>Reel(m,false)));
        }
        return .744f;
    }

    float SedgeRampart(Casting c)
    {
        c.Beats(.593f,.833f,1.263f,2.181f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.181f);
        var d=W(c.Facing).Normalized();var x=d.Cross(SZ);
        var start=HcFrame(c).Hand;var wall=d*2.476f;
        HcCharge(f,c,start,Duckweed,Firefly,.284f);
        HcWake(f,"Draw",HcBend(start,wall,SZ*.462f),.03f,.184f,9,1.28f,Duckweed,Loam);
        for(int i=-4;i<=4;i++){
            var basePt=wall+x*i*1.07f-d*(.049f*i*i);
            float delay=.053f*Math.Abs(i);
            FenPool(f,basePt,2.47f,.035f+delay,2.106f,Duckweed);
            for(int j=0;j<2;j++){
                var a=basePt+SZ*(.093f+j*.543f)+x*(j*.195f);
                var sod=K9Rise(f,"Sod",a,1.289f,.226f+delay+.117f*j,.156f,1.376f+delay-.083f*j,.245f);
                var block=On(f.Limb("Peat",a-x*.56f,a+x*.56f,.808f,Loam,Surface.Bark),sod);
                block.Segments=6;
                On(f.Limb("Grass",a-SZ*.042f,a+SZ*.392f,1.131f,j==0?Silt:Duckweed,Surface.Leaf),sod).Segments=7;
                if(j==0)continue;
                var reed=On(f.Hub("Bent reed",a),sod);reed.Hinge=x;
                reed.Turn.AddRange([(.618f+delay,-57),(.814f+delay,i*4),(1.221f,0),(1.523f,71)]);
                var tip=a+SZ*(1.084f+.141f*((i+5)%3))+x*.16f;
                HcGrow(On(f.Limb("Stem",a,tip,.115f,Duckweed,Surface.Leaf),reed),.46f+delay,.216f,1.95f);
                HcGrow(On(f.Ovoid("Cattail",tip,SZ,.239f,.689f,MireGold,Surface.Bark),reed),.576f+delay,.188f,1.92f);
            }
        }
        foreach(int m in c.Marks){
            var a=HcChest(c,m);var b=wall+x*x.Dot(a)+SZ*1.073f;
            HcWake(f,"Sheen",HcLob(b,a,.61f),.791f,.259f,10,1.03f,Firefly,Duckweed);
            WardShell(f,c,m,Firefly,1.05f,1.988f);
            if(FenStudy?.Awake==true){
                var shell=Brief(f.Ovoid("Shield",a,SZ,3.093f,3.158f,FenIce,Surface.Mint,.319f),1.125f,.937f,.18f);
                shell.Blend=Blend.Alpha;
            }
        }
        return .833f;
    }

    float JellyBloom(Casting c)
    {
        c.Beats(.291f,.409f,1.251f,2.201f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.201f);
        var (hand,d,x)=HcFrame(c);var cam=HcCam(c);
        HcCharge(f,c,hand,Duckweed,Firefly,.391f);
        foreach(int m in c.Marks){
            bool poison=m==FenStudy?.Blue;var p=HcChest(c,m);
            var seed=hand+x*(poison?-.791f:.791f)+SZ*.579f;
            var end=HcCrown(c,m)+SZ*1.193f;
            HcWake(f,"Release",HcBend(hand,seed,SZ*.241f),.04f,.179f,7,1.334f,Firefly,Loam);
            var sac=HcRide(f,"Drift",HcLob(seed,end,.717f),.116f,.409f,.508f);
            sac.Sizes.AddRange([(0,.031f),(.196f,.727f),(.666f,1),(.882f,1.176f),(1.063f,.017f)]);
            var cap=On(f.Ovoid("Bell",seed,SZ,2.311f,1.143f,Duckweed,Surface.Mint,.809f),sac);
            cap.Blend=Blend.Alpha;
            On(f.Ovoid("Spore core",seed-SZ*.227f,SZ,1.06f,.89f,Firefly,Surface.Mint),sac);
            for(int j=0;j<16;j++){
                var r=SX.Rotated(SZ,j*Mathf.Tau/16);var hem=seed+r*1.009f-SZ*(.191f+.11f*(j%2));
                On(f.Ovoid("Scallop",hem,r,.458f,.607f,j%2==0?Firefly:Duckweed,Surface.Leaf),sac);
                if(j%4!=0)continue;
                var thread=On(f.Hub("Stinger",hem),sac);thread.Hinge=x;
                thread.Turn.AddRange([(.187f,0),(.451f,65),(.709f,49),(.951f,-9)]);
                var prev=hem;
                for(int i=1;i<=6;i++){
                    var next=hem-r*(.199f*MathF.Sin(i*.91f))-SZ*(i*.217f);
                    On(f.Limb("Thread",prev,next,.089f,Firefly,Surface.Mint),thread);prev=next;
                }
            }
            for(int j=0;j<21;j++){
                var a=end+SX.Rotated(SZ,j*2.4f)*(.28f+.147f*(j%5));
                var spore=Brief(f.Light("Pollen",a,.543f,Firefly,Surface.Spark,.964f),.903f+.009f*j,.369f,.179f);
                spore.Travel=-SZ*3.763f;
            }
            Brief(f.Light("Burst",p+cam*.524f,3.61f,Firefly,Surface.Spark,.974f),1.032f,.312f);
            if(FenStudy is not {Success:true} test)continue;
            if(poison){
                int n=test.Awake?3:2;
            }
        }
        return .409f;
    }

    float PitchCold(Casting c)
    {
        c.Beats(.879f,1.249f,1.823f,2.815f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.815f);
        int m=c.Marks[0];var p=HcChest(c,m);
        var cam=HcCam(c);var x=HcAcross(cam);var (hand,d,side)=HcFrame(c);
        StrataShot(c,Places[m],11.93f);
        bool slow=FenStudy?.Slowed.Contains(m)==true;
        var mark=HcCrown(c,m)+SZ*.646f;
        HcCharge(f,c,hand,FenIce,InkMud,.322f);
        var path=HcBend(hand,x*.412f,-side*1.428f);
        HcWake(f,"Pitch",path,.071f,.485f,24,1.461f,FenIce,InkMud);
        FenPool(f,default,5.841f,.398f,2.807f,FenIce);
        var tar=K9Rise(f,"Blister",default,2.871f,.554f,.518f,1.363f,.289f);
        On(f.Ovoid("Tar",default,SZ,3.262f,3.221f,InkMud,Surface.Mint),tar);
        for(int i=0;i<12;i++){
            var r=SX.Rotated(SZ,i*Mathf.Tau/12);
            Vector3 Vein(int j)=>r.Rotated(SZ,.113f*(j%2))*1.65f*MathF.Cos(j*.221f)+SZ*1.627f*MathF.Sin(j*.221f);
            for(int j=0;j<6;j++){
                var line=On(f.Limb("Frost vein",Vein(j),Vein(j+1),.087f,FenIce,Surface.Mint),tar);
                HcGrow(line,.833f+.049f*j+.031f*(i%3),.082f,1.714f);
            }
            var root=r*1.407f;var top=r*.552f+SZ*(2.365f+.277f*(i%4));
            var shard=K9Rise(f,"Glaze",root,3.804f,1.438f,.191f,2.005f+.028f*(i%3),.381f);
            shard.Hinge=SZ.Cross(r);shard.Turn.AddRange([(1.71f,0),(1.996f,0),(2.288f,41)]);
            var glass=On(f.Limb("Ice",root-SZ*.43f,top,.918f,FenIce,Surface.Mint,.65f,Shape.FacetedBlade),shard);
            glass.Blend=Blend.Alpha;
            On(f.Limb("Edge",root,top,.097f,new Color("e7ffff"),Surface.Mint),shard);
        }
        Brief(f.Light("Lock",p+cam*1.319f,4.713f,FenIce,Surface.Starburst,.955f),1.571f,.327f);
        FenSpray(f,p,default,1.539f,20,2.319f);
        return 1.249f;
    }

    // Bend the leading edge over the body of the wave. The two wells instead
    // use local polar coordinates so each mouth drains toward its own victim.
    static ShaderMaterial FenWater(Sculpt f,Vector3 pos,Vector3 right,Vector3 ahead,bool bore)
    {
        using var tool=new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        int n=bore?28:1;
        for(int i=0;i<=n;i++)for(int j=0;j<=n;j++){
            float u=(float)i/n,v=(float)j/n;
            tool.SetUV(new Vector2(u,v));
            tool.AddVertex(pos+right*(2*u-1)+ahead*(bore?MathF.Sin(v*3.79f)*.991f+v*.326f:2*v-1)+SZ*.151f);
        }
        for(int i=0;i<n;i++)for(int j=0;j<n;j++){
            int a=i*(n+1)+j,b=a+n+1;
            tool.AddIndex(a);tool.AddIndex(b);tool.AddIndex(a+1);
            tool.AddIndex(a+1);tool.AddIndex(b);tool.AddIndex(b+1);
        }
        var mesh=tool.Commit();var mat=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/mire.gdshader")}.Worn();
        mat.SetShaderParameter("bore",bore);
        f.Frame.AddChild(new MeshInstance3D{Mesh=mesh,MaterialOverride=mat,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        f.TreeExiting+=()=>{mesh.Dispose();mat.Dispose();};
        return mat;
    }

    float FenBreaker(Casting c)
    {
        c.Beats(.551f,.783f,1.818f,2.781f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.781f);
        var (hand,d,x)=HcFrame(c);var cam=HcCam(c);var start=HcFoot(c,c.Who.Id)+d*1.762f;
        FurnaceShot(c,c.Centre,7.36f,14.58f,1.661f,.879f);
        HcCharge(f,c,hand,FenIce,Duckweed,.355f);
        HcWake(f,"Uplift",HcBend(hand,start,x*.553f),.027f,.221f,13,1.17f,FenIce,Loam);
        Vector3 Roll(float t)=>start.Lerp(-d*1.218f,Ease(t,.783f,1.6f))+d*(1.924f*Ease(t,1.6f,1.847f)-2.936f*Ease(t,1.844f,2.382f));
        var front=c.Stage(0,c.Centre);front.Lasts(2.74f);
        var water=FenWater(front,default,x*5.731f,d*1.398f,true);
        front.Rig=(_,t)=>{front.Frame.Position=front.Frame.Basis*Roll(t);water.SetShaderParameter("age",t);};
        for(int i=-9;i<=9;i++){
            var r=x*(i*.477f);
            var drift=HcTour(f,"Driftwood",t=>{
                float u=t+.293f;
                float z=(2.369f-.009f*i*i+.174f*MathF.Sin(i+u*10))*Ease(u,.274f,.644f)*(1-Ease(u,1.653f,2.143f));
                return Roll(u)+r+d*(1.423f+.295f*MathF.Sin(u*6+i))+SZ*(z-.153f);
            },.293f,2.224f);
            var a=drift.Origin;
            HcSpin(drift,x,6+i*.114f);
            On(f.Ovoid("Scum",a,x,.437f,.921f,i%3==0?Duckweed:Silt,Surface.Bark),drift);
            if(i%2==0)On(f.Limb("Rush",a-d*.718f,a+d*.62f,.145f,MireGold,Surface.Leaf),drift);
            var spray=Brief(On(f.Light("Foam",a,1.714f,FenIce,Surface.Smoke,.79f),drift),.351f,1.893f,.146f);
            spray.Sparks=(FenIce,7,1.112f,.418f);
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            bool slowed=FenStudy?.Slowed.Contains(m)==true;
            FenSpray(f,p,d*.593f,1.564f,22,1.546f);
            Brief(f.Light("Crash",p+cam*.591f,3.17f,FenIce,Surface.Spark,.976f),1.561f,.334f);
        }
        return .783f;
    }

    float SiltDrain(Casting c)
    {
        c.Beats(.731f,1.026f,1.789f,2.884f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.884f);
        var cam=HcCam(c);var right=HcAcross(cam);var (hand,d,x)=HcFrame(c);
        FurnaceShot(c,c.Centre,12.581f,9.816f,1.21f,.539f);
        HcCharge(f,c,hand,Firefly,Duckweed,.337f);
        foreach(int m in c.Marks){
            var p=HcFoot(c,m);
            HcWake(f,"Gas",HcBend(hand,p,x*(m==c.Marks[0]?1.61f:-1.61f)),.037f,.426f,19,1.06f,Firefly,Loam);
            var swirl=c.Stage(0,c.Centre);swirl.Lasts(2.826f);
            var mat=FenWater(swirl,p,SX*2.669f,SY*2.669f,false);
            swirl.Rig=(_,t)=>mat.SetShaderParameter("age",t);
            for(int i=0;i<5;i++){
                float phase=i*Mathf.Tau/5;
                var axis=SX.Rotated(SZ,phase);
                var root=p+axis*1.974f;
                var spiral=f.Hub("Inrush",p);
                spiral.Hinge=SZ;spiral.Turn.AddRange([(.306f,0),(1.063f,-42),(1.607f,-156),(2.214f,-233)]);
                var last=root-SZ*.479f;
                for(int j=1;j<=7;j++){
                    var next=p+axis.Rotated(SZ,j*.148f)*(2.04f-.155f*j)+SZ*(.186f+.392f*MathF.Sin(j*.57f));
                    var a=On(f.Hub("Gnarled root",last),spiral);
                    float open=.516f+.031f*j,close=1.721f+.031f*(7-j);
                    a.Path.AddRange([last-SZ*1.121f,last,last,last-axis*.446f-SZ*1.363f]);
                    a.PathAt.AddRange([open,open+.232f,close,close+.283f]);
                    On(f.Limb("Knot",last,next,.318f,Silt,Surface.Bark),a).Segments=6;
                    On(f.Limb("Moss",last+SZ*.139f,next+SZ*.139f,.079f,Firefly,Surface.Mint),a);
                    last=next;
                }
            }
            for(int i=0;i<8;i++){
                var a=p+SX.Rotated(SZ,i*.785f)*1.42f+SZ*1.489f;
                Brief(f.Streak("Draw",a,p+SZ*.137f,.446f,Firefly,.926f),1.424f,.421f);
            }
            Brief(f.Light("Gulp",p+SZ*.42f,3.671f,Firefly,Surface.Spark,.928f),1.561f,.321f);
            // Silt goes on clinging to the shins after the drain shuts.
            for(int k=0;k<7;k++){
                var o=SX.Rotated(SZ,k*.898f);
                HcGrow(f.Ovoid("Clinging silt",p+o*(.51f+.07f*(k%3))+SZ*(.24f+.11f*(k%2)),SZ,.47f,.61f,k%3==0?MireGold:Silt,Surface.Bark),1.644f+.021f*k,.113f,2.734f);
            }
        }
        return 1.026f;
    }

    float RushBasket(Casting c)
    {
        c.Beats(.864f,1.158f,1.812f,2.814f);
        if(FenStudy is not {Trigger:true} test)return 0;
        int wolf=test.Wolf;
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.814f);
        var cam=HcCam(c);var p=HcChest(c,wolf);var flag=HcCrown(c,wolf)+SZ*.29f;
        var start=HcChest(c,test.Blue);var d=(start-p) with {Z=0};d=d.Normalized();
        var x=d.Cross(SZ);var foot=HcFoot(c,wolf)+d*1.671f;
        var stop=foot+SZ*1.557f;
        StrataShot(c,Places[wolf].Lerp(Places[test.Blue],.26f),13.962f);
        HcWake(f,"Unbind",HcBend(flag,stop,SZ*.481f),.876f,.217f,11,1.367f,FenIce,MireGold);
        HcWake(f,"Catch",HcBend(HcFrame(c).Hand,foot,SZ*.838f),.09f,.335f,21,1.063f,Firefly,Duckweed);
        FenPool(f,foot,5.749f,.247f,2.812f,Firefly);
        var fan=K9Rise(f,"Screen",foot,4.416f,.418f,.497f,1.934f,.545f);
        for(int j=-5;j<=5;j++){
            var a=foot+x*j*.132f;
            var b=foot+x*j*.426f+SZ*(3.419f-.221f*Math.Abs(j));
            var lean=On(f.Hub("Sway",a),fan);lean.Hinge=x;
            lean.Turn.AddRange([(.891f,16),(1.398f,0),(1.59f,0),(1.681f,-12),(1.839f,1),(2.378f,-53)]);
            On(f.Limb("Rush",a-SZ*.339f,b,.243f,Duckweed,Surface.Leaf),lean);
            On(f.Ovoid("Seed head",b,(b-a).Normalized(),.36f,.647f,MireGold,Surface.Bark),lean);
            for(int k=0;k<6;k++){
                var knot=a.Lerp(b,.224f+k*.123f);
                var offset=d*(k%2==0?.151f:-.151f);
                var band=On(f.Limb("Wattle",knot-x*.235f+offset,knot+x*.235f+offset,.263f,k%2==0?Silt:Loam,Surface.Bark),lean);
                HcGrow(band,.493f+.064f*k,.137f,2.62f);
            }
        }
        var arrow=HcRide(f,"Missile",HcLob(start,stop,.732f),.098f,.356f,1.244f,-d);
        arrow.Sizes.AddRange([(0,.06f),(.158f,1)]);
        arrow.Path.AddRange([stop,stop-SZ*4.716f]);arrow.PathAt.AddRange([1.835f,2.38f]);
        On(f.Limb("Bolt",start,start+d*1.744f,.153f,InkMud,Surface.Bark),arrow);
        On(f.Limb("Point",start+d*.619f,start,.394f,LavaVein,Surface.Mint,kind:Shape.Cone),arrow);
        Brief(f.Light("Incoming",start,2.753f,LavaVein,Surface.Spark,.956f),.016f,.483f);
        Brief(f.Light("Parry",stop+cam*.761f,4.831f,MireGold,Surface.Starburst,.986f),1.552f,.412f).Sparks=(MireGold,31,2.488f,.479f);
                var shield=Brief(f.Ovoid("Shell",p,SZ,3.23f,3.376f,MireGold,Surface.Mint,.295f),1.327f,1.416f,.134f);
        shield.Blend=Blend.Alpha;
        return 1.158f;
    }

    float DrownPalm(Casting c)
    {
        c.Beats(.732f,.959f,1.384f,2.643f);
        int m=c.Marks[0];var dir=K9Dir(c);var point=HcWorld(m,.374f);
        var grip=GraniteGrip(c,1.781f,(t,h)=>(h+Vector3.Up*1.422f+dir*.43f).Lerp(point,Ease(t,.961f,1.17f)));
        grip.Tone=null;grip.Lasts(1.601f);
        var violet=new Color("c386ff");
        Brief(grip.Light("Gather",default,3.641f,violet,Surface.Spark,.984f),.054f,.691f,.057f);
        HcGrow(grip.Ovoid("Palm",SZ*.546f,SZ,1.781f,1.376f,InkMud,Surface.Mint),.163f,.339f,1.317f,.096f);
        for(int i=0;i<5;i++){
            var r=SX.Rotated(SZ,i*1.257f);var a=r*.411f+SZ*.474f;
            var b=r*1.187f+SZ*1.26f;var tip=r*.753f+SZ*1.922f;
            HcGrow(grip.Limb("Finger",a,b,.512f,Loam,Surface.Bark),.279f,.26f,1.296f,.106f);
            HcGrow(grip.Limb("Tip",b,tip,.439f,InkMud,Surface.Mint),.446f,.206f,1.303f,.079f);
            HcGrow(grip.Limb("Web",a+r*.211f,b+r*.209f,.149f,violet,Surface.Mint),.366f,.291f,1.331f);
        }
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.643f);
        var p=HcChest(c,m);var cam=HcCam(c);
        FenPool(f,default,6.622f,.611f,2.474f,violet);
        Brief(f.Light("Crush",p+cam*.779f,4.884f,violet,Surface.Starburst,.982f),1.179f,.337f);
        FenSpray(f,p,default,1.201f,33,2.721f);
        for(int i=0;i<19;i++){
            var r=SX.Rotated(SZ,i*Mathf.Tau/19);var a=r*1.118f;var b=r*(1.58f+.436f*MathF.Sin(i*2.31f))+SZ*(1.474f+.668f*MathF.Sin(i*4.823f));
            var jet=K9Rise(f,"Crown",a,3.5f,1.156f,.16f,1.397f+.019f*(i%4),.353f);
            On(f.Limb("Sludge",a-SZ*.56f,b,.972f,InkMud,Surface.Mint,kind:Shape.Cone),jet);
            On(f.Limb("Glint",a+cam*.261f,b,.114f,violet,Surface.Mint),jet);
            var bead=On(f.Ovoid("Lip",b,r,.26f,.281f,violet,Surface.Mint),jet);
            bead.StartAt=1.226f;bead.Travel=r*.576f+SZ*.395f;
        }
        if(FenStudy is not {} test)return .959f;
        var chest=HcChest(c,c.Who.Id)+cam*.448f;
        for(int i=0;i<test.Slowed.Length;i++){
            int other=test.Slowed[i];var origin=HcFoot(c,other)+SZ*.67f;
            float t=1.341f+i*.15f;
            var flow=HcLob(origin,chest,2.138f+i*.783f);
            HcWake(f,"Draw back",flow,t,.674f,26,1.039f,Firefly,Duckweed);
            var sap=HcRide(f,"Return",flow,t,t+.01f,.664f);
            HcGrow(On(f.Ovoid("Drop",origin,SZ,.691f,.741f,Firefly,Surface.Mint),sap),t,.114f,t+.727f);
        }
        return .959f;
    }
}
