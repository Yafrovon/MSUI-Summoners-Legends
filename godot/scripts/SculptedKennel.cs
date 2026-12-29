using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record KennelCase(int Focus,bool Awake,bool Success,bool Trigger);
    public KennelCase? KennelStudy;
    static readonly Color Tartar=new("ffdb85"),CanineRust=new("ce6434"),Fever=new("caff40"),
        CanineGum=new("992946"),DogBone=new("ffe1c0"),BlackFur=new("34283e");

    // Follow the head joint even when a fast attack has already started its swing.
    Sculpt DogJaw(Casting c,float length,out Func<Vector3> tip)
    {
        var head=Figures[c.Who.Id].GetChild<Node3D>(0).FindChild("Attachment_17",true,false) as Node3D
             ??throw new InvalidDataException("Missing hound head");
        var forward=W(K9Dir(c));
        tip=()=>W(head.GlobalPosition-c.Centre)+forward*.287f;
        var f=c.Stage(0,default);
        f.Tone=null;f.Lasts(length);f.Socket=head;f.AimAfterMotion=true;
        var basis=f.Frame.Basis;
        f.Rig=(_,_)=>f.Frame.GlobalTransform=new(basis,c.Centre);
        return f;
    }


    float WireFang(Casting c)
    {
        c.Beats(.431f,.604f,.916f,1.743f);
        int m=c.Marks[0];var f=DogJaw(c,1.743f,out var jaw);
        var d=W(K9Dir(c));var side=SZ.Cross(d);
        var stop=HcChest(c,m)-d*.216f+side*.227f;
        var muzzle=f.Hub("Cage",default);
        Brief(f.Streak("Bite back",stop+SZ*.828f,stop-SZ*.511f,.562f,CanineRust,.786f,Surface.Slipstream),.743f,.218f,.193f);
        muzzle.Animate=(p,t)=>{
            float reach=Ease(t,.526f,.748f)*(1-Ease(t,.853f,1.041f));
            p.Node.Position=jaw().Lerp(stop-d*.76f,reach);
            Seat(p,t,.148f,.47f,.856f,1.141f,Basis.Identity);
        };
        var glint=Brief(f.Light("Rust",default,1.67f,Tartar,Surface.Corona,.883f),.004f,.527f);
        glint.Animate=(p,t)=>p.Node.Position=jaw();
        glint.Sparks=(CanineRust,27,.688f,.877f);
        Rim(f,muzzle,-d*.068f,d,1.139f,.166f,BlackFur);
        foreach(int s in new[]{-1,1}){
            var leaf=On(f.Hub("Hinge",default),muzzle);
            leaf.Hinge=side;leaf.Turn.AddRange([(0,0),(.413f,s*7),(.611f,-s*47),(.699f,-s*41),(.78f,0),(.86f,-s*7),(1.027f,-s*46)]);
            Vector3 Rail(float u,int i)=>d*(u*1.278f)+side*(i*.433f)+SZ*s*(.361f+.118f*MathF.Sin(u*MathF.PI));
            for(int i=-1;i<=1;i++){
                for(int j=0;j<3;j++)
                    On(f.Limb("Wire",Rail(j/3f,i),Rail((j+1)/3f,i),.159f,i==0?Wick:CanineRust,Surface.Bronze),leaf);
                On(f.Limb("Latch",Rail(1,i),Rail(1,i)-SZ*s*.35f,.213f,DogBone,Surface.Ivory,1,Shape.Cone),leaf);
            }
            foreach(float u in new[]{.16f,.677f,1})
                On(f.Limb("Brace",Rail(u,-1),Rail(u,1),.128f,BlackFur,Surface.Bronze),leaf);
            On(f.Ovoid("Pin",side*s*.548f,side,.392f,.267f,Tartar,Surface.Bronze),muzzle);
            Slivers(f,stop,side*s,1.271f,7,CanineRust,.821f,.207f);
        }
        HcBurst(c,HcWorld(m),.78f,4.17f,8);
        Brief(f.Light("Clamp",stop,2.31f,Tartar,Surface.Starburst,.924f),.753f,.26f,.239f);
        // The gauge is attached to the moving actor until he gets home.
        return .604f;
    }

    float FeverHowl(Casting c)
    {
        var when=F67HcHowl(c);var test=KennelStudy!;
        // Preserve the hand-built rolling deck but let its heaps flow together.
        var canopy=c.Stages[0];
        canopy.Tone=null;
        foreach(var part in canopy.Pieces.Where(p=>p.Kind==Shape.Sphere&&p.Name.StartsWith("Cap "))){
            part.Colour=part.Name=="Cap shade"?new Color("243f37"):new Color("9de24d");
            part.Surface=Surface.Plasma;part.Blend=Blend.Alpha;
            part.Alpha=.478f;part.UvScroll=new(.451f,.196f);
            part.Height*=.772f;
        }
        var f=WakeRoom(c,2.05f);var face=HcCam(c);var x=SZ.Cross(face);
        foreach(int id in c.Marks){
            bool extra=id==test.Focus;
            // The fever catches in the chest: a hot seed, and a second one in whoever it favours.
            var p=HcChest(c,id)+face*.44f;
            for(int j=0;j<(extra?2:1);j++){
                var color=j==0?Tartar:Binding;var at=p+SZ*(.27f*j);
                HcGrow(f.Ovoid("Fever seed",at,SZ,.41f-.07f*j,.47f-.07f*j,color,Surface.Plasma),1.041f+.069f*j,.123f,1.972f);
                HcGrow(f.Light("Fever light",at,1.77f+.31f*j,color,Surface.Corona,.78f),1.057f+.069f*j,.131f,1.963f,.19f);
            }
            Slivers(f,p,x,1.14f,extra?9:5,Tartar,1.113f,.167f);
        }
        return when;
    }
    float RattleBreath(Casting c)
    {
        var when=F67HcRotBreath(c);var test=KennelStudy!;
        var breath=c.Stages[0];breath.Tone=null;
        foreach(var bone in breath.Pieces.Where(p=>p.Name.StartsWith("Knuckle")||p.Name.StartsWith("Bone shaft"))){
            bone.Colour=DogBone;bone.Width*=1.47f;
        }
        var mist=WakeRoom(c,2.05f);
        foreach(int id in c.Marks){
            var path=HcBend(SpMouth(c),HcFoot(c,id)+SZ*.37f,-SZ*.339f);
            HcWake(mist,"Vapour",path,.509f,.538f,15,1.81f,new Color("f2ff52"),new Color("527143"));
        }
        if(!test.Success)return when;
        var f=WakeRoom(c,2.05f);
        return when;
    }

    // Each bite takes one side of the fruit. Leave the stem rooted until
    // both lips have peeled back, then draw the remaining cane into the split.
    float RindBite(Casting c)
    {
        c.Beats(.481f,.635f,1.166f,2.149f);
        int m=c.Marks[0];var f=DogJaw(c,2.149f,out var jaw);
        var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,m)+face*.523f-W(K9Dir(c))*.405f;var root=HcFoot(c,m)+x*.862f;
        Brief(f.Floor("Root slit",root+SZ*.063f,1.656f,CanineGum,Surface.Fracture,.901f),.015f,1.653f,.159f);
        var cane=f.Hub("Marble vine",root);
        cane.Sizes.AddRange([(0,.003f),(.353f,1),(1.031f,1),(1.432f,.013f)]);
        var elbow=root+SZ*(p.Z+.782f);
        On(f.Limb("Trunk",root,elbow,.184f,DogBone,Surface.Ivory),cane);
        On(f.Limb("Bough",elbow,p+SZ*.607f,.172f,Tartar,Surface.Bronze),cane);
        for(int s=-1;s<=1;s+=2){
            var edge=p+x*(s*.269f);
            var fruit=f.Hub("Wedge",edge);float bite=s<0?.72f:.98f;
            fruit.Sizes.AddRange([(0,.002f),(.234f,.018f),(.493f,1),(bite,1),(bite+.24f,.011f)]);
            fruit.Animate=(b,t)=>b.Node.Position=edge.Lerp(jaw(),Ease(t,bite,bite+.207f));
            On(f.Ovoid("Pith",edge,x,1.377f,.879f,DogBone,Surface.Ivory),fruit);
            for(int j=0;j<6;j++){
                var ray=SZ.Rotated(x,j*Mathf.Tau/6);
                var hinge=edge+ray*.588f;
                var peel=On(f.Limb("Peel",hinge-x*s*.242f,hinge+x*s*.426f,.329f,new Color("eb8a28"),Surface.Bronze),fruit);
                peel.Hinge=ray.Cross(x);peel.Turn.AddRange([(0,0),(bite-.077f,0),(bite+.136f,s*76)]);
            }
            Brief(f.Light("Bite",edge,2.088f,Wick,Surface.Starburst,.896f),bite-.023f,.204f,.272f);
            for(int j=0;j<9;j++){
                var pip=Brief(f.Ovoid("Pip",edge,SZ,.142f,.243f,Fever,Surface.Mint),bite+.009f*j,.737f);
                Arc(pip,edge,p+SpScatter(j,.547f)-SZ*.429f,.189f+j*.076f,9);
            }
        }
        FuryReaction(c,m,.72f,.063f);
        HcBurst(c,HcWorld(m),.98f,4.141f,7);
        return .635f;
    }

    float SepticCord(Casting c)
    {
        c.Beats(.611f,.792f,1.388f,2.521f);
        int m=c.Marks[0];var f=DogJaw(c,2.521f,out var jaw);
        var face=HcCam(c);var x=SZ.Cross(face);var target=HcChest(c,m)+face*.434f;
        var saliva=Brief(f.Light("Infection",default,1.592f,Fever,Surface.Corona,.779f),.066f,.894f);
        saliva.Animate=(p,t)=>p.Node.Position=jaw();
        foreach(float hit in new[]{.903f,1.2f}){
            Vector3 Grip(float t){
                float reach=Ease(t,hit-.105f,hit)*(1-Ease(t,hit+.017f,hit+.135f));
                return jaw().Lerp(target,reach*.837f);
            }
            for(int i=-1;i<=1;i++){
                int n=i;
                var puncture=target+x*(i*.319f);
                var fang=f.Hub("Canine",default);
                if(n==0)RunningLine(f,(t,u)=>jaw().Lerp(Grip(t),u),5,.219f,Tartar,hit-.113f,hit+.138f);
                fang.Animate=(p,t)=>{
                    p.Node.Position=Grip(t)+x*(n*.295f)+SZ*(.061f+.115f*n*n);
                    Seat(p,t,hit-.185f,hit-.056f,hit+.089f,hit+.207f,Basis.Identity);
                };
                On(f.Limb("Tooth",SZ*.641f,-SZ*.284f,.333f,DogBone,Surface.Ivory,1,Shape.Cone),fang);
                RunningLine(f,(t,u)=>{
                    float pull=1-Ease(t,hit+.169f,hit+.308f);
                    return Grip(t).Lerp(puncture,pull*u)-SZ*(.293f*Crest(u)*pull);
                },7,.174f,n==0?Tartar:Fever,hit,hit+.32f);
            }
            Brief(f.Light("Clamp",target,2.574f,hit<1?Fever:Tartar,Surface.Starburst,.911f),hit-.011f,.217f,.231f);
            HcBurst(c,HcWorld(m),hit,hit<1?3:5,7);
        }
        FuryReaction(c,m,.903f,.071f);
        return .792f;
    }

    float ShearVeil(Casting c)
    {
        c.Beats(.633f,1.046f,1.78f,2.741f);
        int m=c.Marks[0];var f=WakeRoom(c,2.741f);
        var face=HcCam(c);var x=SZ.Cross(face);var jaw=SpMouth(c);
        var skin=HcChest(c,m)+face*.571f;
        var start=skin-x*.929f+SZ*.458f;
        var end=skin+x*2.614f+face*1.063f+SZ*.457f;
        var hook=f.Hub("Hook",jaw);
        hook.Path.AddRange([jaw,jaw,jaw.Lerp(start,.511f)+SZ*1.409f,start,skin+SZ*.784f,end,end-SZ*.724f]);
        hook.PathAt.AddRange([0,.529f,.764f,1.037f,1.221f,1.497f,1.853f]);
        hook.Sizes.AddRange([(0,.001f),(.339f,1),(1.482f,1),(1.819f,.011f)]);
        var hookTip=jaw+x*.521f;
        On(f.Limb("Ivory",jaw-x*.772f,hookTip,.322f,DogBone,Surface.Ivory),hook);
        On(f.Limb("Barb",hookTip,jaw+x*.178f-SZ*.669f,.345f,CanineRust,Surface.Bronze,1,Shape.Cone),hook);
        ShotLight(f,c,hook,default,Glowglass,.056f,1.827f,1.76f).Surface=Surface.Corona;
        HcWake(f,"Wake",HcBend(jaw,start,SZ*1.397f),.519f,.507f,19,1.387f,Glowglass,DeepSea);
        var cover=f.Hub("Stolen",skin);
        cover.Path.AddRange([skin,skin,end,end-SZ*.642f]);
        cover.PathAt.AddRange([0,1.16f,1.47f,1.994f]);
        cover.Sizes.AddRange([(0,.019f),(.142f,1),(1.312f,1),(1.574f,.158f),(1.671f,.005f)]);
        Rim(f,cover,default,face,2.39f,.114f,Glowglass);
        On(f.Ovoid("Regeneration",skin,(SZ+x).Normalized(),.655f,1.455f,Vow,Surface.Mint),cover);
        On(f.Limb("Leaf vein",skin+face*.291f-SZ*.377f-x*.297f,skin+face*.291f+SZ*.337f+x*.331f,.119f,DeepSea,Surface.Bronze),cover);
        for(int j=0;j<9;j++){
            var a=skin+x*((j-4)*.251f);
            var lift=SZ*(.626f+.493f*MathF.Sin((j+1)*.312f));
            var strip=HcGrow(f.Limb("Sheath",a-lift,a+lift,.291f,Glowglass,Surface.Plasma,.484f),.217f+.039f*j,.16f,2.088f+j*.028f,.559f);
            strip.Path.AddRange([a,a,end+SpScatter(j,.987f),end+SpScatter(j,1.39f)-SZ*1.129f]);
            strip.PathAt.AddRange([0,1.229f-.033f*j-strip.StartAt,1.545f-strip.StartAt,2.085f-strip.StartAt]);
            strip.Hinge=face;strip.Turn.AddRange([(0,0),(1.04f-strip.StartAt,0),(1.582f-strip.StartAt,72+j*15)]);
            strip.UvScroll=new(0,1.047f);
            strip.Sizes.AddRange([(1.427f-strip.StartAt,1),(2.051f-strip.StartAt,.017f)]);
        }
        Brief(f.Streak("Cut",skin-x*1.73f+SZ*1.156f,skin+x*1.022f-SZ*.942f,.988f,DogBone,.967f,Surface.Slipstream),1.55f,.343f,.213f);
        Brief(f.Light("Bare",skin,2.441f,Binding,Surface.Starburst,.901f),1.593f,.394f,.177f);
        HcBurst(c,HcWorld(m),1.6f,4.281f,11);
        return 1.046f;
    }

    // A pair of galloping shapes condenses from the plume. Each forepaw
    // reaches as its opposite hind leg folds, with a suspended leap at the end.
    float RushPack(Casting c)
    {
        c.Beats(.658f,1.055f,1.788f,2.731f);
        var f=WakeRoom(c,2.731f);var test=KennelStudy!;
        int self=c.Who.Id;
        var origin=HcFoot(c,self);var face=HcCam(c);var x=SZ.Cross(face);
        var fog=Brief(f.Floor("Heat",origin+SZ*.106f,4.78f,Fever,Surface.Accretion,.811f),.034f,1.218f,.177f);
        fog.SpinDegreesPerSecond=70;
        foreach(int id in c.Marks){
            int i=Array.IndexOf(c.Marks,id);
            var end=HcFoot(c,id);
            var dir=(end-origin).Normalized();var side=SZ.Cross(dir);
            var source=origin+side*(i==0?-1.354f:1.354f)+dir*.896f;
            var finish=end-dir*.698f;
            var route=HcBend(source,finish,side*(i==0?-.609f:.609f));
            var body=f.Hub("Runner",source);
            body.Animate=(p,t)=>{
                float u=Ease(t,.542f,1.633f);
                p.Node.Position=route(u)+SZ*(.055f+.184f*MathF.Abs(MathF.Sin(14*t))+.693f*Crest((t-1.283f)/.395f))+dir*(2.794f*Ease(t,1.593f,2.024f));
                Seat(p,t,.324f+i*.121f,.863f,1.619f,1.94f,new Basis(dir,side,SZ).Scaled(Vector3.One*1.064f));
            };
            Piece Dog(Piece p)=>On(p,body);
            Dog(f.Ovoid("Ribcage",source+SZ*.749f,SX,.773f,1.755f,BlackFur,Surface.Ivory));
            var heat=Dog(f.Ovoid("Mantle",source+SZ*.789f,SX,.926f,1.987f,Fever,Surface.Plasma,.435f));
            heat.UvScroll=new(-.75f,.16f);
            for(int rib=0;rib<4;rib++)Rim(f,body,SZ*.731f+SX*(.391f-rib*.27f),SX,.742f-rib*.034f,.111f,DogBone);
            for(int j=0;j<7;j++){
                var plume=source-SX*(.097f*j)+SZ*(.947f+.077f*j);
                var light=Dog(f.Light("Mantle smoke",plume,1.496f,Fever,Surface.Smoke,.368f));
                light.UvScroll=new(-.518f,.156f);
            }
            Dog(f.Limb("Spine",source-SX*.792f+SZ*.997f,source+SX*.872f+SZ*1.203f,.168f,Fever,Surface.Mint));
            var skull=source+SX*.908f+SZ*1.014f;
            Dog(f.Ovoid("Skull",skull,SX,.701f,.797f,BlackFur,Surface.Ivory));
            Dog(f.Limb("Snout",skull,skull+SX*.625f-SZ*.171f,.318f,DogBone,Surface.Ivory));
            Dog(f.Limb("Tail",source-SX*.659f+SZ*.872f,source-SX*1.826f+SZ*1.383f,.294f,Fever,Surface.Plasma,.85f,Shape.Cone));
            for(int s=-1;s<=1;s+=2){
                Dog(f.Limb("Ear",skull+SY*s*.182f,skull+SY*s*.268f+SZ*.683f-SX*.341f,.312f,BlackFur,Surface.Ivory,1,Shape.Cone));
                Dog(f.Ovoid("Eye",skull+SY*s*.238f+SX*.294f+SZ*.092f,SY,.184f,.153f,Fever,Surface.Mint));
                for(int j=-1;j<=1;j+=2){
                    var joint=source+SX*j*.49f+SY*s*.236f+SZ*.666f;
                    var leg=Dog(f.Hub("Stride",joint));int phase=s*j,fore=j;
                    leg.Animate=(p,t)=>p.Node.Basis=new Basis(SY,.87f*phase*MathF.Sin(15*t)-fore*.459f);
                    On(f.Limb("Leg",joint,joint-SZ*.757f,.228f,DogBone,Surface.Ivory),leg);
                    On(f.Ovoid("Pad",joint-SZ*.74f+SX*.13f,SX,.197f,.471f,Fever,Surface.Mint),leg);
                }
            }
            HcWake(f,"Fever",u=>route(u)+SZ*.613f,.666f,.945f,16,1.886f,Fever,new Color("65794a"));
            Brief(f.Light("Crash",HcChest(c,id),2.784f,Fever,Surface.Starburst,.869f),1.579f,.391f);
            HcBurst(c,HcWorld(id),1.6f,4.017f,8);
            if(test.Success){
                float at=1.987f+.177f*i;
                HcWake(f,"Backwash",HcBend(HcChest(c,id),HcChest(c,self),SZ*.996f),1.691f,at-1.691f,13,1.281f,Vow,DeepSea);
                if(i==0)GreenRise(f,c,self,at-.08f);
            }
        }
        if(test.Awake&&!test.Success){
            WardShell(f,c,self,Glowglass,1.924f,2.729f);
        }
        return 1.055f;
    }

    float StrawTrap(Casting c)
    {
        if(KennelStudy?.Trigger!=true)return 0;
        c.Beats(.731f,1.121f,1.788f,2.711f);
        int m=c.Marks[0];var f=WakeRoom(c,2.711f);
        var face=HcCam(c);var x=SZ.Cross(face);var p=HcFoot(c,m);
        GreenRise(f,c,m,.033f);
        var bed=Brief(f.Floor("Hollow",p+SZ*.081f,3.359f,BlackFur,Surface.Veil,.942f),.311f,2.228f,.115f);
        bed.Blend=Blend.Alpha;
        var split=Brief(f.Floor("Gap",p+SZ*.113f,3.724f,Tartar,Surface.Fracture,.833f),.358f,2.186f,.131f);
        split.SpinDegreesPerSecond=63;
        for(int s=-1;s<=1;s+=2){
            var root=p+x*s*.222f+SZ*.114f;
            var jaw=f.Hub("Wicker jaw",root);
            jaw.Sizes.AddRange([(0,.001f),(.439f,.009f),(.967f,1),(1.826f,1),(2.319f,.003f)]);
            jaw.Hinge=face;
            jaw.Turn.AddRange([(0,0),(.873f,s*6),(1.19f,s*49),(1.448f,s*61),(1.595f,s*89),(1.728f,s*73),(2.114f,s*7)]);
            for(int j=-5;j<=5;j++){
                var basePoint=root+face*(j*.176f);
                var tip=basePoint+x*s*(2.114f-j*j*.026f)+SZ*.114f;
                var bend=basePoint.Lerp(tip,.561f)-SZ*.117f;
                On(f.Limb("Reed",basePoint,bend,.172f,j%2==0?Tartar:CanineRust,Surface.Bark),jaw);
                On(f.Limb("Straw",bend,tip,.154f,Tartar,Surface.Bark),jaw);
                if(j%2==0)On(f.Limb("Thorn",tip,tip+SZ*.817f-x*s*.214f,.312f,DogBone,Surface.Ivory,1,Shape.Cone),jaw);
                var loose=Brief(f.Limb("Chaff",p,p+SZ*.698f,.076f,Tartar,Surface.Bark),1.643f+.017f*(5+j),.781f);
                Arc(loose,p+SZ*1.701f,p+x*s*(1.478f+j*.128f)+face*j*.359f,.681f,8);
                loose.SpinDegreesPerSecond=399;
            }
            for(int k=0;k<4;k++){
                var r=root+x*s*(.39f+k*.301f);
                On(f.Limb("Weave",r-face*.908f,r+face*.908f,.116f,BlackFur,Surface.Bark),jaw);
            }
        }
        HcBurst(c,HcWorld(m),1.6f,4.657f,9);
        Brief(f.Light("Bite",HcChest(c,m),2.946f,CanineGum,Surface.Starburst,.917f),1.584f,.372f);
        return 1.121f;
    }

    float FrothJaw(Casting c)
    {
        c.Beats(.58f,.944f,1.375f,2.508f);
        int m=c.Marks[0];var f=DogJaw(c,2.508f,out var jaw);
        var target=HcChest(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        var foam=f.Hub("Foam",default);
        foam.Animate=(p,t)=>{
            var swing=x*(.231f*MathF.Sin(27*t));
            p.Node.Position=(jaw()+swing).Lerp(target,Ease(t,1.003f,1.191f));
            Seat(p,t,.061f,.765f,1.193f,1.391f,Basis.Identity);
        };
        for(int i=0;i<22;i++){
            var a=SpScatter(i,.558f);
            float width=.236f+i%5*.066f;
            var bubble=On(f.Ovoid("Spit",a,SZ,width,width,i%4==0?Fever:DogBone,Surface.Plasma,.542f),foam);
            bubble.UvScroll=new(.916f,.727f);
            if(i%3==0)bubble.Blend=Blend.Alpha;
            bubble.Sizes.AddRange([(0,.02f),(.328f+i*.026f,1)]);
            var ray=x.Rotated(SZ,i*2.39996f);
            var spray=Brief(f.Ovoid("Spatter",target,SZ,width*.491f,width*.572f,i%3==0?Fever:DogBone,Surface.Mint),1.188f+.004f*i,.612f);
            Arc(spray,target,target+ray*(.557f+.271f*(i%6))-SZ*.83f,.473f+.237f*(i%5),9);
            spray.GrowTo=.123f;
        }
        Brief(f.Light("Pop",target,3.574f,Wick,Surface.Starburst,.878f),1.168f,.31f,.172f);
        HcBurst(c,HcWorld(m),1.2f,5.19f,12);
        return .944f;
    }
}
