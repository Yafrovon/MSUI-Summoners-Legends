using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record BearCase(int Blue,string Outcome,bool Awakened){
        public bool Resist=>Outcome=="resist";
        public bool Limited=>Outcome=="off";
    }
    public BearCase? BearStudy;
    static readonly Color Honeycomb=new("ffb43e"),HoneyBark=new("99502c"),NewPine=new("54b54a"),
        HoneyFur=new("643525"),HoneyCream=new("ffe2a2"),SplitIce=new("aae6ff");

    float HoneyRend(Casting c)
    {
        c.Tone=null;
        c.Beats(.523f,.668f,.927f,1.846f);
        float go=F7BearSwipe(c);
        int m=c.Marks[0];
        var f=DrillFloor(c,1.839f);
        var raw=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Strip 0"));
        // Bring the slab through the earth earlier so the eye sees the uncut face.
        raw.Offset=.307f;raw.Lasts(1.383f);
        foreach(var p in raw.Pieces.ToArray()){
            if(p.Name.StartsWith("Strip ")){
                int i=p.Name[^1]-'0';
                var outwards=p.Path[3];
                p.PathAt.Clear();p.PathAt.AddRange([0,.283f,.473f,.783f,1.212f]);
                p.Path[^1]=outwards-SZ*3.221f;
                p.Turn.Clear();p.Turn.AddRange([(0,0),(.473f,0),(.941f,(i<2?-1:1)*(74+12*(i%2)))]);
                var a=p.Origin-SX*.197f;
                On(raw.Limb("Sap line",a+SZ*.151f,a+SZ*(1.892f-.251f*(i%2)),.092f,Honeycomb,Surface.Mint),p);
            }else if(p.Name.StartsWith("Bark "))p.Colour=iBark(p);
            else if(p.Name.StartsWith("Moss "))p.Colour=NewPine;
            else if(p.Name!="Stain"&&p.Parent==null)p.StartAt+=.333f;
        }
        Color iBark(Piece p)=>p.Name.EndsWith('1')||p.Name.EndsWith('3')?HoneyBark:PitTimber;
        var foot=HcFoot(c,m);var dir=W(c.Line.Normalized());
        DenTrail(f,foot-dir*4.287f+SZ*.186f,foot+dir*.751f,SZ*.151f,Honeycomb,.043f,.302f);
        Brief(f.Floor("Opened grain",foot+dir*.562f+SZ*.097f,4.281f,Honeycomb,Surface.Fracture,.903f),.241f,1.447f,.19f);
        HcBurst(c,HcWorld(m),.78f,2.941f,7);
        return go;
    }

    float BerryGuard(Casting c)
    {
        c.Tone=null;
        var go=F7BoughShield(c);var f=DrillFloor(c,2.227f);
        bool extra=BearStudy!.Awakened;
        var wood=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Boss berry"));
        var bud=c.Stages.First(a=>a.Pieces.Any(p=>p.Name.StartsWith("Bud hoop")));
        var back=wood.Hub("Sink",default);
        back.Path.AddRange([default,default,-SZ*3.961f]);back.PathAt.AddRange([0,1.031f,1.689f]);
        foreach(var p in wood.Pieces.ToArray()){
            if(p==back||p.Name is "Leaf shade" or "Root ring" or "Woven")continue;
            On(p,back);
            if(p.Name.Contains("eaf"))p.Colour=NewPine;
            if(p.Name.StartsWith("Hoop"))p.Colour=HoneyBark;
            if(p.Name.Contains("erry"))p.Colour=MoonRed;
        }
        foreach(var p in bud.Pieces.Where(p=>p.Name.StartsWith("Bud ")&&p.Path.Count>1)){
            if(p.Parent!=null)continue;
            p.PathAt.Clear();
            for(int k=0;k<p.Path.Count;k++)p.PathAt.Add(p.Duration*k/(p.Path.Count-1));
            var end=p.Path[^1];
            p.Path.AddRange([end,end-SZ*2.436f]);p.PathAt.AddRange([p.Duration+.142f,p.Duration+.568f]);
        }
        foreach(int m in c.Marks){
            if(!extra)continue;
        }
        return go;
    }

    float RoaringPads(Casting c)
    {
        c.Tone=null;
        var go=F7HcDeepGrowl(c);
        var breath=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Breath 0"));
        foreach(var p in breath.Pieces){
            if(p.Name.StartsWith("Breath "))p.Alpha*=.397f;
            if(p.Name.StartsWith("Stamp"))p.Origin-=HcCam(c)*.704f;
            if(p.Name.StartsWith("Paw ")){
                for(int j=0;j<p.Path.Count;j++)p.Path[j]-=HcCam(c)*.704f;
                p.Sizes.Clear();p.Sizes.AddRange([(0,.041f),(.098f,1.197f),(.153f,1.285f),(.515f,1.221f),(.84f,.012f)]);
                p.Path[^1]-=SZ*.339f;
            }
            if(p.Name.StartsWith("Claw ")||p.Name.StartsWith("Toe "))p.Sizes.AddRange([(.433f,1),(.653f,.063f)]);
        }
        var f=DrillFloor(c,2.246f);
        return go;
    }

    float BlackSlate(Casting c)
    {
        c.Beats(.713f,.843f,1.207f,2.142f);
        var go=F7PawSlam(c);
        var lever=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Lever"));
        lever.Offset=.291f;lever.Lasts(1.624f);
        var edge=new Color("bdff54");
        var hinge=lever.Pieces.Single(p=>p.Name=="Lever");
        hinge.Turn.Clear();hinge.Turn.AddRange([(0,0),(.321f,-83),(.5f,-96),(.689f,-150),(.761f,-144),(.959f,-158)]);
        hinge.Path.AddRange([hinge.Origin-SZ*.452f,hinge.Origin,hinge.Origin,hinge.Origin-SZ*2.616f]);
        hinge.PathAt.AddRange([0,.196f,.933f,1.457f]);
        foreach(var p in lever.Pieces.ToArray()){
            if(p.PathAt.Count==3){
                int k=p.Name[p.Name.StartsWith("Slate")?6:5]-'0';
                p.PathAt[1]=.689f;p.PathAt[2]=.922f;
                p.Path[2]+=SY*((k-1)*.732f)+SX*((k-1)*.287f);
            }
            if(p.Name.StartsWith("Slate " )&&p.Parent==hinge){
                p.Colour=p.Name.EndsWith('1')?SteelBlue:GuardSteel;
                var rim=On(lever.Add("Vein",Shape.Torus,p.Origin-SZ*.133f,p.Width*.921f,p.Width*.921f,edge,Surface.Mint),hinge);
                rim.Segments=6;rim.Thickness=.082f;
                var lip=On(lever.Add("Bright lip",Shape.Torus,p.Origin+SZ*.134f,p.Width*.937f,p.Width*.937f,edge,Surface.Mint),hinge);
                lip.Segments=6;lip.Thickness=.098f;
                lip.Path.AddRange(p.Path.Select(a=>a+SZ*.134f));lip.PathAt.AddRange(p.PathAt);
                rim.Path.AddRange(p.Path.Select(a=>a-SZ*.133f));rim.PathAt.AddRange(p.PathAt);
            }
            if(p.Name.StartsWith("Moss "))p.Colour=BrassLug;
            if(p.StartAt>=.274f)p.StartAt+=.389f;
        }
        int m=c.Marks[0];
        var f=DrillFloor(c,2.142f);
        var foot=HcFoot(c,m);
        DenTrail(f,foot-W(c.Line.Normalized())*4.68f+SZ*.208f,foot+SZ*.183f,SZ*.225f,edge,.04f,.29f);
        Brief(f.Floor("Fault",foot+SZ*.108f,4.964f,edge,Surface.Fracture,.951f),.266f,1.617f,.29f);
        HcBurst(c,HcWorld(m),.98f,3.586f,9);
        return go;
    }

    float SplitTrunk(Casting c)
    {
        c.Tone=null;
        var go=SculptForestBear(c);
        var tree=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Fall"));
        var fall=tree.Pieces.Single(p=>p.Name=="Fall");
        foreach(var p in tree.Pieces){
            if(p.Name.StartsWith("Bough"))p.Colour=p.Name.EndsWith('0')?NewPine:new Color("297056");
            if(p.Name.StartsWith("Trunk"))p.Colour=HoneyBark;
            if(p.Name=="Rise")p.Path[^1]=-SZ*3.548f;
        }
        for(int j=0;j<5;j++){
            var r=SX.Rotated(SZ,j*1.257f)*.289f;
            On(tree.Limb("Heart split",r+SZ*.643f,r*.633f+SZ*3.112f,.086f,Honeycomb,Surface.Mint),fall);
        }
        // The second blow tears out a second, paler heart at each end of the log.
        var f=DrillFloor(c,2.517f);
        foreach(var p in tree.Pieces.Where(p=>p.Parent==fall&&p.Name.StartsWith("Bough"))){
            float side=p.Origin.X<0?-1:1;
            p.Path.AddRange([p.Origin,p.Origin,p.Origin+SX*.818f*side+SY*1.127f*side,p.Origin+SX*1.732f*side+SY*1.279f*side]);
            p.PathAt.AddRange([0,1.308f-p.StartAt,1.559f-p.StartAt,1.936f-p.StartAt]);
            p.Sizes.AddRange([(0,1),(1.367f-p.StartAt,1),(1.866f-p.StartAt,.01f)]);
        }
        DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.255f,W(tree.Position-c.Centre)+SZ*.13f,SZ*.321f,Honeycomb,.024f,.294f);
        foreach(int m in c.Marks){
            var q=HcFoot(c,m);
            HcBurst(c,HcWorld(m),1.195f,3.156f,6);
            Brief(f.Light("Split heart",q+SZ*.737f,3.987f,Honeycomb,Surface.Starburst,.919f),1.574f,.298f);
            Brief(f.Floor("Second crack",q+SZ*.148f,3.958f,Honeycomb,Surface.Fracture,.985f),1.584f,.653f);
            Slivers(f,q+SZ*.53f,SX,1.782f,13,HoneyBark,1.59f,.28f);
            HcBurst(c,HcWorld(m),1.59f,3.843f,8);
            FuryReaction(c,m,1.59f,.135f);
        }
        return go;
    }

    float SnowHollow(Casting c)
    {
        c.Beats(.857f,1.244f,1.786f,3.097f);
        var f=DrillFloor(c,3.097f);int id=c.Who.Id;
        var n=HcCam(c);var x=SZ.Cross(n);var q=HcFoot(c,id);
        var snow=new Color("96b2db");
        Brief(f.Floor("Frost",q+SZ*.083f,5.634f,SplitIce,Surface.Accretion,.854f),.055f,2.654f,.163f).GrowFrom=1.529f;
        for(int j=0;j<29;j++){
            int k=j;float a=k*2.4f;
            var d=x*MathF.Cos(a)+n*MathF.Sin(a);
            var start=q+d*(1.118f+.616f*(j%3))+SZ*(2.846f+.329f*(j%4));
            var flake=Brief(f.Ovoid("Snow",start,SZ,.137f,.161f,snow,Surface.Mint),.077f*(j%21),.984f,.068f);
            flake.Travel=q+d*1.615f-start;
        }
        for(int layer=0;layer<3;layer++)for(int j=0;j<=9;j++){
            float a=Mathf.Lerp(-2.013f-.063f*layer,2.013f+.063f*layer,j/9f);
            var dir=x*MathF.Sin(a)-n*MathF.Cos(a);
            var baseAt=q+dir*(1.464f-.232f*layer);
            var hub=f.Hub("Bank",default);
            float at=.127f+.271f*layer+.047f*Math.Abs(5-j),height=.257f+layer*.697f;
            float shed=2.099f-.077f*layer+.069f*(j%3);
            hub.Animate=(p,t)=>{
                float lift=Ease(t,at,at+.519f),drop=Ease(t,shed,shed+.432f);
                p.Node.Position=baseAt+dir*drop*.824f+SZ*(height-(height+1.493f)*(1-lift+drop));
            };
            On(f.Ovoid("Blue snow",default,SZ,1.257f,1.064f,new Color("577ca6"),Surface.Ivory),hub);
            On(f.Ovoid("Powder",SZ*.306f,SZ,1.221f,.756f,snow,Surface.Ivory),hub);
            if(layer==2&&Math.Abs(j-5)>=3)On(f.Limb("Icicle",n*.55f+SZ*.299f,n*.55f-SZ*.643f,.267f,SplitIce,Surface.Mint,kind:Shape.Cone),hub);
        }
        var before=f.Pieces.Count;GreenRise(f,c,id,1.6f);
        foreach(var p in f.Pieces.Skip(before).Where(p=>p.Parent==null))
            p.Animate=(part,t)=>part.Node.Position+=n*.964f;
        // The regular idle has no sleep clip. Let the shoulder and head
        // settle under the shelf, then lift them as the roof breaks.
        var body=Figures[id].GetChild<Node3D>(0);
        var rest=body.Transform;
        f.Hub("Curl",default).Animate=(_,t)=>{
            float u=Ease(t,1.61f,1.863f)*(1-Ease(t,2.228f,2.513f));
            body.Transform=new(rest.Basis*new Basis(Vector3.Right,.283f*u),rest.Origin-Vector3.Up*.26f*u);
        };
        f.TreeExiting+=()=>{if(IsInstanceValid(body))body.Transform=rest;};
        return c.Contact;
    }

    float RiverPaw(Casting c)
    {
        c.Beats(.723f,.921f,1.391f,2.642f);
        var f=DrillFloor(c,2.642f);int id=c.Who.Id,m=c.Marks[0];
        var n=HcCam(c);var x=SZ.Cross(n);
        var target=HcChest(c,m);var home=HcFoot(c,id);
        var start=target-x*1.193f+n*4.247f;
        Vector3 Body()=>W(Figures[id].GlobalPosition-c.Centre)+SZ*1.091f;
        for(int i=0;i<13;i++){
            var foot=home.Lerp(target with{Z=.069f},i/12f)+n*1.148f*Crest(i/12f);
            Brief(f.Floor("Stream",foot+SZ*.097f,2.871f,DeepSea,Surface.Smoke,.863f),.082f+i*.063f,1.141f,.162f).Blend=Blend.Alpha;
            Brief(f.Floor("Current",foot+SZ*.12f,2.569f,MoonIce,Surface.Wave,.973f),.115f+i*.063f,1.176f,.211f);
        }
        for(int j=0;j<18;j++){
            int k=j;float a=(j-5)*2.401f;
            bool toe=j<4;
            var offset=toe?x*((j-1.5f)*.663f)+SZ*(1.31f-.368f*Math.Abs(j-1.5f)):
                j==4?-SZ*.06f:(x*MathF.Cos(a)+SZ*.617f*MathF.Sin(a))*(.714f+.129f*(k%3))+n*.156f;
            float w=toe?.674f:j==4?1.594f:.498f;
            var r=SX.Rotated(SZ,a);
            var baseAt=(start with{Z=.086f})+r*(1.673f+.478f*(k%3));
            var p=f.Hub("Pebble",default);
            p.Animate=(b,t)=>{
                float lift=Ease(t,.157f+.021f*k,.746f+.009f*k),swing=Ease(t,.917f,1.206f);
                float fall=Ease(t,1.232f,1.764f+.06f*(k%4));
                var high=start.Lerp(target+n*.337f,swing)+SZ*(.691f*(1-swing)+.456f*Crest(swing))+x*.721f*Crest(swing)+offset.Rotated(n,(1-swing)*.697f);
                var end=HcFoot(c,m)+r*1.736f-SZ*w;
                b.Node.Position=baseAt.Lerp(high,lift).Lerp(end,fall)+SZ*(.623f*Crest(lift)+.938f*Crest(fall));
                Seat(b,t,.138f+.02f*k,.384f+.021f*k,1.703f,1.996f,new Basis(n,6.283f*(lift+fall)));
            };
            On(f.Ovoid("Water worn",default,n,w,w*.793f,k==4?DeepSea:SteelBlue,Surface.Runestone),p);
            On(f.Ovoid("Shine",n*(w*.377f),n,w*.681f,.134f,k<=4?AquaEdge:SplitIce,Surface.Mint),p);
            if(toe)On(f.Limb("Claw",SZ*.301f,SZ*.744f-n*.22f,.237f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),p);
        }
        bool caught=BearStudy!.Limited;
        if(caught)HcGrow(f.Ovoid("Absorb",target,SZ,2.915f,3.413f,MoonIce,Surface.Plasma,.49f),.526f,.13f,1.529f,.32f);
        HcBurst(c,HcWorld(m),1.2f,3.852f,12);
        Brief(f.Floor("Splash",HcFoot(c,m)+SZ*.086f,4.876f,SplitIce,Surface.Wave,.875f),1.19f,.874f,.212f);
        if(!caught){
            for(int i=0;i<7;i++){
                int k=i;
                var drop=Brief(f.Ovoid("Return",target,SZ,.347f,.453f,Vow,Surface.Mint),1.254f+.032f*k,.713f,.141f);
                drop.Animate=(p,t)=>{
                    float u=Ease(t,0,.638f);
                    p.Node.Position=target.Lerp(Body(),u)+(SZ*(.73f+.248f*(k%3))+n*(1.364f+.174f*k))*Crest(u);
                };
            }
            var span=f.Pieces.Count;GreenRise(f,c,id,1.963f);
            foreach(var p in f.Pieces.Skip(span).Where(p=>p.Parent==null))
                p.Animate=(piece,t)=>piece.Node.Position+=Body()-SZ*1.091f-home;
        }
        return c.Contact;
    }

    float HangingHide(Casting c)
    {
        c.Beats(.728f,1.113f,1.743f,2.882f);var f=DrillFloor(c,2.882f);
        int m=c.Marks[0];
        var n=HcCam(c);var x=SZ.Cross(n);
        var from=HcChest(c,c.Who.Id)+SZ*.639f;
        var q=HcChest(c,m)-n*1.845f+x*.816f+SZ*1.251f;
        var clasp=q-SZ*.151f;
        DenTrail(f,from,q,SZ*1.783f,HoneyCream,.027f,.602f);
        DenTrail(f,clasp,from,SZ*1.318f,Honeycomb,2.094f,.628f);
        var h=f.Hub("Hide",default);
        h.Animate=(b,t)=>{
            b.Node.Position=q;
            Seat(b,t,.483f,.813f,1.984f,2.309f,Basis.Identity);
        };
        On(f.Ovoid("Head",SZ*.558f,n,1.464f,1.224f,HoneyFur,Surface.Bark),h);
        On(f.Ovoid("Snout",n*.597f+SZ*.282f,n,.892f,.69f,HoneyCream,Surface.Ivory),h);
        On(f.Ovoid("Nose",n*.914f+SZ*.416f,n,.391f,.264f,GuardSteel,Surface.Runestone),h);
        for(int s=-1;s<=1;s+=2){
            On(f.Ovoid("Ear",SZ*1.094f+x*.537f*s,n,.492f,.463f,HoneyBark,Surface.Bark),h);
            On(f.Ovoid("Eye",SZ*.736f+x*.348f*s+n*.546f,n,.163f,.145f,LionGold,Surface.Mint),h);
        }
        for(int j=0;j<17;j++){
            float u=(j-8)/8f;
            var rib=f.Hub("Fur",default);
            rib.Animate=(p,t)=>{
                float open=Ease(t,.689f+.376f*Math.Abs(u),1.144f+.291f*Math.Abs(u))*(1-Ease(t,1.751f,2.186f));
                p.Node.Position=q+x*(u*open*1.763f)+n*(.364f*u*u+.136f*MathF.Sin(6*t+u*4)*open);
                Seat(p,t,.562f+.404f*Math.Abs(u),1.154f+.283f*Math.Abs(u),1.755f,2.203f,new Basis(n,-u*.527f*open));
            };
            var top=SZ*(.367f-.254f*u*u);var foot=-SZ*(1.846f-.431f*u*u);
            On(f.Limb("Pelt",top,foot,.421f,j%3==0?HoneyBark:HoneyFur,Surface.Bark),rib);
            On(f.Limb("Fringe",foot+SZ*.321f,foot-SZ*(.364f+.181f*(j%2)),.414f,HoneyCream,Surface.Ivory,kind:Shape.Cone),rib);
            On(f.Limb("Braid",top+n*.223f,top+n*.223f-SZ*.274f,.226f,LionGold,Surface.Bronze),rib);
            if(Math.Abs(j-8)==8){
                On(f.Ovoid("Paw",foot,n,.943f,.713f,HoneyBark,Surface.Bark),rib);
                for(int k=-1;k<2;k++){
                    var p=foot+x*k*.263f-SZ*.294f;
                    On(f.Limb("Claw",p,p-SZ*.521f,.259f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),rib);
                }
            }
        }
        HaloLoop(f,clasp+n*.639f,n,.784f,.145f,LionGold,1.226f,2.127f);
        Brief(f.Light("Lock",clasp+n*.747f,3.776f,HoneyCream,Surface.Starburst,.889f),1.549f,.391f);
        var ward=HcChest(c,m);
        DenTrail(f,clasp,ward,n*.427f,LionGold,1.37f,.242f);
        for(int k=0;k<20;k++){
            float u=k/20f;
            HcGrow(f.Ovoid("Link",from.Lerp(ward,u)+SZ*2.337f*Crest(u)-n*1.149f*Crest(u),SX,.192f,.211f,MoonIce,Surface.Mint),1.56f+u*.37f,.12f,2.693f);
        }
        return c.Contact;
    }

    float BloodFan(Casting c)
    {
        c.Beats(.937f,1.194f,1.841f,2.873f);
        var f=DrillFloor(c,2.873f);var s=BearStudy!;
        var n=HcCam(c);var x=SZ.Cross(n);
        int id=c.Who.Id,m=s.Blue;
        var a=HcChest(c,id);var b=HcChest(c,m);
        DenTrail(f,b,a,n*1.062f+SZ*.096f,Honeycomb,.036f,.402f);
        FuryReaction(c,id,.438f,.057f);
        HcBurst(c,HcWorld(id),.438f,2.537f,5);
        var rear=Figures[id].CreateTween();
        rear.TweenInterval(c.Clock.Real(.755f));
        rear.TweenCallback(Callable.From(()=>Play(id,"AttackUnarmed",1.528f/c.K,.066f)));
        var origin=a+x*1.184f+n*.519f;
        var dark=new Color("580e33");var red=new Color("dc1a36");
        for(int j=0;j<13;j++){
            int k=j;float u=(k-6)/6f;
            Vector3 At(float t){
                float bleed=Ease(t,.459f+.018f*k,.968f+.012f*k);
                var start=a.Lerp(origin,bleed)+SZ*.846f*bleed+x*.516f*u;
                float flight=Ease(t,1.147f+.071f*Math.Abs(u),1.594f);
                // Lift over the friendly line, compress the lower edge in
                // the crossing, then bend below the other guard.
                float late=Ease(flight,.163f,.559f);
                var arch=SZ*(.224f*u+1.432f-1.704f*late)+n*(2.748f*late+.682f*Ease(flight,.248f,.39f)*(1-Ease(flight,.47f,.627f)))+x*.981f;
                var dest=b+n*.194f+x*u*.481f;
                return start.Lerp(dest,flight)+arch*Crest(flight)+SZ*(u*.861f*bleed*(1-flight));
            }
            for(int l=0;l<4;l++){
                float delay=l*.012f;
                var streak=f.Limb("Wake",default,SZ,.25f-l*.042f,l==0?red:dark,Surface.Mint);
                streak.Animate=(p,t)=>{
                    var tip=At(t-delay);var v=At(t-delay-.017f)-tip;
                    p.Node.Position=tip;
                    Seat(p,t,1.154f,1.274f,1.571f,1.672f,HcTurnTo(SZ,v).ScaledLocal(new(1,1,Math.Max(.002f,v.Length()))));
                };
            }
            for(int j2=0;j2<5;j2++){
                int tail=j2;
                float size=(.574f-.067f*tail)*(1-.282f*Math.Abs(u));
                var drop=Brief(f.Ovoid("Blood",default,SZ,size,size*1.256f,tail==0?new Color("ff4f37"):tail==1?red:dark,tail==0?Surface.Mint:Surface.Bark),
                    .467f+.019f*k,1.284f-.019f*k,.11f);
                drop.GrowFrom=.162f;drop.GrowTo=1.241f;
                drop.Animate=(p,t)=>p.Node.Position=At(t+p.StartAt-tail*.013f);
            }
            var end=HcFoot(c,m)+SX.Rotated(SZ,k*2.4f)*(1.048f+.366f*(k%3));
            var spray=Brief(f.Ovoid("Spatter",default,SZ,.277f,.458f,red,Surface.Mint),1.589f,.541f,.087f);
            Arc(spray,b,end,.587f+.276f*(k%3));
            var stain=Brief(f.Floor("Stain",end+SZ*.11f,.819f,dark,Surface.Veil,.962f),2.023f,.614f,.263f);
            stain.Blend=Blend.Alpha;stain.GrowTo=.139f;
        }
        HcBurst(c,HcWorld(m),1.6f,4.287f,12);
        return c.Contact;
    }
}
