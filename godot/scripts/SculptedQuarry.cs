using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record QuarryOutcome(int Attacker,bool Success,bool Hurt,bool Shield,bool Awakened);
    public QuarryOutcome? QuarryStudy;

    // Reserve the hand for the study before frame zero. Keep the actual
    // attachment and its animated transform, including through the retreat.
    public void FreeQuarryHand(int id){
        if(weapons.TryGetValue(id,out var item))item.Visible=false;
    }

    // Build along Z with zero at the fist. A swing only stretches the shaft
    // along its axis, leaving the width and the socket fixed.
    Sculpt QuarryGrip(Casting c,float reach,Func<float,Vector3,Vector3> aim)
    {
        var actor=Figures[c.Who.Id];
        var grip=actor.GetChild<Node3D>(0).FindChild("Attachment_1",true,false) as Node3D;
        var f=c.Stage(0,Vector3.Zero);
        f.Socket=grip??actor;
        f.Rig=(_,t)=>{
            var fist=grip?.GlobalPosition??actor.GlobalPosition+Vector3.Up*.93f;
            var span=(aim(t,fist)-fist).LimitLength(reach*1.23f);
            var axis=span.LengthSquared()>.0001f?span.Normalized():Vector3.Up;
            var n=(Math.Abs(axis.Y)>.97f?Vector3.Back:Vector3.Up).Cross(axis).Normalized();
            f.Frame.GlobalTransform=new(new Basis(n,axis.Cross(n),axis*Math.Max(.034f,span.Length()/reach)),fist);
        };
        return f;
    }


    float CobbleFist(Casting c)
    {
        c.Beats(.41f,.58f,.91f,1.59f);
        var m=c.Marks[0];var aim=HcWorld(m);
        var iron=new Color("354153");var gold=new Color("edbb45");var sand=new Color("bb8652");
        var s=QuarryGrip(c,.71f,(t,hand)=>(hand+Vector3.Up*.58f+K9Dir(c)*.36f).Lerp(aim,Ease(t,.57f,.78f)));
        Brief(s.Light("Dust in palm",SZ*.11f,1.67f,gold,Surface.Spark,.98f),.05f,.61f);
        var stone=s.Hub("Cobble",default);
        stone.Sizes.AddRange([(0,.001f),(.13f,.001f),(.41f,1)]);
        for(int i=-1;i<=1;i+=2){
            var at=SZ*.71f+SX*.195f*i;
            HcSpan(On(s.Ovoid("Basalt",at,SX,.785f,.51f,iron,Surface.Runestone),stone),.14f,.796f,0);
            HcSpan(On(s.Ovoid("Seam",at-SX*.11f*i,SX,.809f,.125f,gold,Surface.Bronze),stone),.22f,.796f,0);
        }
        HcSpan(On(s.Limb("Knuckles",default,SZ*.53f,.28f,sand,Surface.Bark),stone),.13f,.804f,.02f);
        var f=c.Stage(0,c.Centre,0,1/BasicScale);
        var p=HcChest(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        for(int i=-1;i<=1;i+=2){
            var rest=x*i*1.11f+face*.37f+SZ*.13f;
            var half=Brief(f.Ovoid("Half",p,x,.85f,.43f,iron,Surface.Masonry),.78f,.414f,1);
            half.SwingDegrees=251*i;half.FadeOut=.038f;
            Arc(half,p+x*i*.22f,rest,.49f,8);
            Slivers(f,rest,x*i,.48f,5,sand,1.15f,.105f);
            Brief(f.Light("Sand",rest,1.91f,sand,Surface.Smoke,.91f),1.09f,.59f);
        }
        Brief(f.Light("Strike",p+face*.42f,2.97f,gold,Surface.Starburst,.98f),.75f,.26f);
        HcBurst(c,aim,.78f,1.07f,6);
        if(QuarryStudy?.Success==true)PlateLoss(f,c,m,.81f,gold);
        return .58f;
    }

    float KnottedClub(Casting c)
    {
        c.Beats(.49f,.79f,1.14f,2.06f);
        var m=c.Marks[0];var aim=HcWorld(m,.79f);
        var wood=new Color("5f301c");var stone=new Color("424968");var rim=new Color("fbbe39");
        var dir=K9Dir(c);
        var club=QuarryGrip(c,2.06f,(t,hand)=>{
            var lift=hand+Vector3.Up*1.91f+dir*.32f;
            var post=hand+Vector3.Up*.79f+dir*.89f;
            return lift.Lerp(aim,Ease(t,.73f,.98f)).Lerp(post,Ease(t,1.07f,1.31f));
        });
        var core=club.Hub("Haft",default);
        core.Sizes.AddRange([(0,.001f),(.13f,.001f),(.49f,1),(1.09f,1),(1.39f,.001f)]);
        Brief(club.Light("Kindle",default,2.07f,rim,Surface.Spark,.94f),.035f,.55f);
        HcSpan(On(club.Limb("Hickory",-SZ*.18f,SZ*1.86f,.244f,wood,Surface.Bark),core),.13f,1.4f);
        HcSpan(On(club.Ovoid("Knot",SZ*1.88f,SZ,.96f,1.34f,wood,Surface.Bark),core),.205f,1.4f);
        for(int i=0;i<8;i++){
            var a=SZ*(1.72f+i%2*.48f);var d=SX.Rotated(SZ,i*Mathf.Tau/8);
            HcSpan(On(club.Limb("Flint",a+d*.32f,a+d*.86f,.327f,stone,Surface.Runestone,kind:Shape.Cone),core),.26f+.023f*i,1.012f,.022f);
        }
        foreach(float z in new[]{1.42f,1.98f,2.34f}){
            var band=club.Add("Paint",Shape.Torus,SZ*z,.47f,.47f,rim,Surface.Mint);
            band.Thickness=.12f;HcSpan(On(band,core),.21f,1.39f);
        }
        Brief(club.Streak("Ash",SZ*2.46f,default,1.44f,rim,.96f),1.04f,.44f);
        Brief(club.Light("Reclaim",default,2.59f,rim,Surface.Spark,.98f),1.14f,.48f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var p=HcChest(c,m)+SZ*.26f;
        Brief(f.Light("Blow",p+face*.52f,3.39f,rim,Surface.Starburst,.97f),.96f,.24f);
        for(int i=0;i<8;i++){
            var r=face.Rotated(SZ,i*Mathf.Tau/8);var b=r*(1.12f+i%2*.38f)+SZ*.088f;
            var spike=Brief(f.Add("Broken flint",Shape.Cone,p,.29f,.61f,stone,Surface.Runestone),.98f,.47f,1);
            spike.SwingDegrees=336;spike.FadeOut=.048f;
            Arc(spike,p,b,.54f,10);
            Slivers(f,b,r,.39f,3,stone,1.38f,.091f);
        }
        if(QuarryStudy?.Success==true){
            var stun=Figures[m].CreateTween();stun.TweenInterval(c.Clock.Real(1.07f));
            stun.TweenCallback(Callable.From(()=>Reel(m,false)));
            for(int i=0;i<6;i++){
                var toe=face.Rotated(SZ,i*Mathf.Tau/6)*.81f;
                HcWake(f,"Drain",HcBend(p,toe,SZ.Cross(toe)*.51f),1.06f+.035f*i,.56f,9,.89f,rim,wood);
            }
        }
        Brief(f.Floor("Dent",SZ*.084f,3.49f,stone,Surface.Fracture,.87f),.98f,1.02f).Blend=Blend.Alpha;
        return .79f;
    }

    void Challenge(Casting c,Sculpt f,int m,float t,Color light)
    {
        var a=HcChest(c,m);var b=HcChest(c,c.Who.Id);
        var path=HcBend(a,b,HcCam(c)*1.68f+SZ*.77f);
        var dark=new Color("692725");
        for(int j=0;j<14;j++){
            float start=t+j*.038f;
            var mark=Brief(f.Streak("Glare",path(j/15f),path((j+2)/15f),.61f,light,.96f),start,.37f,.13f);
            mark.Natural=true;
            if(j%3==0)Brief(f.Light("Spat",path(j/15f),.77f,dark,Surface.Smoke,.65f),start,.57f);
        }
        Brief(f.Light("Provoke",b,1.96f,light,Surface.Starburst,.94f),t+.48f,.41f);
    }

    float AntlerPick(Casting c)
    {
        c.Beats(.39f,.52f,1.27f,2.23f);
        var earth=new Color("58352a");var blue=new Color("88e8ff");var bone=new Color("b99766");
        var foot=c.Source+K9Dir(c)*1.54f;
        var pick=QuarryGrip(c,2.04f,(t,hand)=>{
            var peak=hand+Vector3.Up*2.01f;
            return peak.Lerp(foot+Vector3.Up*.24f,Ease(t,.455f,.68f)).Lerp(hand+Vector3.Up*.14f,Ease(t,.79f,1.11f));
        });
        var horn=pick.Hub("Elk",default);
        horn.Sizes.AddRange([(0,.001f),(.095f,.001f),(.384f,1)]);
        Brief(pick.Light("Call",default,2.38f,blue,Surface.Spark,.93f),.019f,.61f);
        void Bone(Vector3 a,Vector3 b,float w,float when,Color tint,bool tip=false)
        {
            var p=On(pick.Limb("Tine",a,b,w,tint,Surface.Ivory,kind:tip?Shape.Cone:Shape.Cylinder),horn);
            HcSpan(p,when,1.096f,.071f);
        }
        Bone(-SZ*.2f,SZ*1.84f,.21f,.09f,earth);
        for(int d=-1;d<=1;d+=2){
            var a=SZ*1.77f;var b=a+SX*d*.63f+SZ*.23f;
            Bone(a,b,.264f,.16f,bone);
            Bone(b,b+SX*d*.53f-SZ*.51f,.204f,.24f,bone,true);
            Bone(b,b+SX*d*.35f+SZ*.27f,.174f,.29f,blue,true);
        }
        Brief(pick.Light("Return",default,2.84f,blue,Surface.Spark,.92f),.76f,.57f);
        var f=c.Stage(0,c.Centre);var start=W(foot-c.Centre)+SZ*.087f;
        Brief(f.Floor("Bite",start,2.69f,earth,Surface.Fracture,.9f),.63f,.82f).Blend=Blend.Alpha;
        Slivers(f,start,SZ.Cross(HcCam(c)),.96f,11,bone,.66f,.138f);
        foreach(int m in c.Marks){
            var end=HcFoot(c,m);var x=SZ.Cross(HcCam(c));
            for(int j=0;j<16;j++){
                float u=j/16f;
                var p=start.Lerp(end+SZ*.092f,u)+x*(MathF.Sin(j*4.12f)*.24f);
                float t=.657f+.024f*j;
                Brief(f.Floor("Furrow",p,1.58f,earth,Surface.Fracture,.99f),t,.67f,.18f).Blend=Blend.Alpha;
                var dust=Brief(f.Light("Chalk",p,1.39f,j%3==0?blue:bone,Surface.Smoke,.81f),t,.58f);
                dust.Travel=SZ*.54f;
            }
            var slab=c.Stage(.77f,Places[m]);
            Ground(slab,default,2.98f,earth,blue,false,1.43f);
            for(int j=-1;j<=1;j++){
                var at=x*(.68f*j);
                var rack=K9Rise(slab,"Shale",at,2.31f,.15f+.024f*j,.178f,.65f+.051f*j,.38f);
                var tooth=On(slab.Add("Plate",Shape.BevelBlock,at+SZ*.47f,.93f,1.82f-Math.Abs(j)*.51f,earth,Surface.Masonry,new(9,j*24,22)),rack);
                tooth.Natural=true;
                On(slab.Ovoid("Salt",at+SZ*.96f,SZ,.88f,.32f,bone,Surface.Masonry),rack);
            }
            Slivers(f,end+SZ*.51f,x,1.32f,9,bone,1.05f,.143f);
            HcBurst(c,HcWorld(m),1.05f,1.08f,5);
            slab.Lasts(1.47f);
        }
        if(QuarryStudy?.Success==true)Challenge(c,f,c.Marks[0],1.17f,blue);
        return .52f;
    }

    float PaintSlab(Casting c)
    {
        float release=F93Taunt(c,true);
        if(QuarryStudy?.Success==true){
            var f=c.Stage(0,c.Centre);
            Challenge(c,f,c.Marks[0],1.18f,new Color("ffd150"));
        }
        return release;
    }

    float FlintSkip(Casting c)
    {
        c.Beats(.47f,.73f,1.76f,2.51f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var foot=HcFoot(c,c.Who.Id)+W(K9Dir(c))*.86f;
        var grey=new Color("47353d");var gold=new Color("efb86c");var fire=new Color("fa6a1e");
        var p=HcChest(c,c.Marks[0])+face*.19f;
        Brief(f.Floor("Source",foot+SZ*.08f,2.34f,fire,Surface.Fracture,.98f),.02f,1.14f);
        Vector3 Path(float u){
            var at=foot.Lerp(p with{Z=0},u)+face*(1.52f*Crest(u));
            float height=u<.42f?.31f+.84f*MathF.Cos(u/.42f*Mathf.Pi*.5f):
                u<.78f?.31f+.71f*Crest((u-.42f)/.36f):.31f+(p.Z-.31f)*Ease(u,.78f,1);
            return at+SZ*height;
        }
        var blade=HcTour(f,"Spall",t=>t<.73f?foot.Lerp(Path(0),Ease(t,.07f,.46f)):Path(Math.Min(1,(t-.73f)/.87f)),0,1.65f);
        blade.Hinge=SZ;blade.Turn.AddRange([(0,0),(.72f,212),(1.6f,1664)]);
        blade.Sizes.AddRange([(0,.001f),(.14f,.18f),(.46f,1)]);
        for(int i=-1;i<=1;i++){
            var flake=On(f.Add("Flint",Shape.BevelBlock,foot+x*i*.39f,1.14f-.15f*i,.28f,grey,Surface.Masonry,new(7,i*12,19*i)),blade);
            HcSpan(flake,.125f+.04f*i,1.635f,.032f);
            HcSpan(On(f.Ovoid("Flame stripe",foot+x*i*.39f+SZ*.14f,SZ,.83f,.08f,i==0?fire:gold,Surface.Bronze),blade),.18f+.033f*i,1.633f,.04f);
        }
        foreach(float u in new[]{.42f,.78f}){
            float t=.73f+.87f*u;
            var at=Path(u) with{Z=.08f};
            Slivers(f,at,x,.64f,6,gold,t,.098f);
            Brief(f.Floor("Skid",at,1.82f,grey,Surface.Fracture,.94f),t,.57f).Blend=Blend.Alpha;
        }
        HcWake(f,"Sparks",Path,.73f,.87f,22,.79f,fire,gold);
        Brief(f.Light("Break",p,3.54f,fire,Surface.Starburst,.94f),1.568f,.38f);
        PlateLoss(f,c,c.Marks[0],1.6f,gold);
        Slivers(f,p,x,1.61f,17,grey,1.58f,.22f);
        HcBurst(c,HcWorld(c.Marks[0]),1.6f,1.32f,8);
        return .73f;
    }

    float BellySlam(Casting c)
    {
        c.Beats(.61f,1.11f,1.88f,2.66f);
        bool hurt=QuarryStudy?.Hurt==true;
        var f=c.Stage(0,c.Centre);var d=K9Dir(c);var side=d.Cross(Vector3.Up);
        var blue=new Color("71eafa");var rust=new Color("bf3927");var stone=new Color("775342");var sand=new Color("e6cba8");
        var dest=c.Centre-d*.44f;
        Vector3 Body(float t){
            float q=Math.Clamp((t-.44f)/1.16f,0,1);
            float jump=Math.Clamp((t-1.02f)/.62f,0,1);
            var at=c.Source.Lerp(dest,q*q*(2-q))+side*(1.18f*Crest(q));
            at+=Vector3.Up*(.98f*4*jump*(1-jump)-.14f*Crest(t/.5f));
            at-=d*1.61f*Ease(t,1.599f,1.91f);
            at+=Vector3.Up*(.48f*Crest((t-1.62f)/.34f));
            return at.Lerp(c.Source,Ease(t,1.99f,2.61f));
        }
        Basis Pose(float t){
            float throwBack=Ease(t,.99f,1.56f)*(1-Ease(t,1.61f,1.96f));
            float turn=Ease(t,1.83f,2.06f)*(1-Ease(t,2.49f,2.64f));
            return new Basis(Vector3.Up,turn*Mathf.Pi)*new Basis(side,-.33f*Crest(t/.47f)+.53f*throwBack);
        }
        Perform(c,2.65f,Body,Pose);
        HuntingStride(c,.39f,1.09f,2.13f);HuntingStride(c,1.98f,2.59f,1.82f);
        if(hurt){
            for(int j=0;j<2;j++)
                Brief(f.Light("Pulse",HcChest(c,c.Who.Id)+HcCam(c)*.4f,2f+j*.32f,rust,Surface.Corona,.97f),.06f+.208f*j,.36f,.38f).Natural=true;
        }
        for(int i=0;i<9;i++){
            float t=.39f+i*.085f;
            var toe=W(Body(t)-c.Centre)+W(side)*(.26f*(i%2==0?1:-1));
            var puff=Brief(f.Light("Stride",toe+SZ*.19f,1.33f,sand,Surface.Smoke,.82f),t,.48f);
            puff.Travel=SZ*.42f-W(d)*.55f;
        }
        var front=HcCam(c);var x=SZ.Cross(front);
        for(int j=0;j<18;j++){
            float t=1.02f+j*.031f;
            var at=W(Body(t)-c.Centre)+SZ*.86f+W(d)*.62f;
            var shell=Brief(f.Light("Pressure",at,2.29f,blue,Surface.Corona,.19f),t,.113f,.73f);
            shell.Travel=W(d)*.38f;
        }
        var p=HcChest(c,c.Marks[0])+front*.54f;
        Brief(f.Light("Wallop",p,hurt?4.26f:3.13f,blue,Surface.Starburst,.99f),1.568f,.26f);
        HcBurst(c,HcWorld(c.Marks[0]),1.6f,hurt?1.86f:1.26f,9);
        for(int i=-1;i<=1;i+=2){
            for(int j=0;j<7;j++){
                var toe=x*i*(.13f+.32f*j)+SZ*.14f;
                var dust=Brief(f.Light("Displace",toe,1.55f,sand,Surface.Smoke,.76f),1.59f+.027f*j,.55f,.15f);
                dust.Travel=x*i*1.14f+SZ*(.69f-j*.073f);
            }
            Slivers(f,p-SZ*.56f,x*i,1.57f,9,stone,1.62f,.133f);
        }
        Brief(f.Floor("Backstep",W(Body(1.96f)-c.Centre)+SZ*.083f,2.59f,sand,Surface.Wave,.73f),1.91f,.58f);
        return 1.1f;
    }

    float PryBar(Casting c)
    {
        c.Beats(.52f,1.01f,1.36f,2.29f);
        var iron=new Color("312635");var rust=new Color("bf7731");var edge=new Color("fff3a2");var jade=new Color("62dfaf");
        var aim=HcWorld(c.Marks[0]);var face=HcCam(c);var x=SZ.Cross(face);
        var d=K9Dir(c);var side=d.Cross(Vector3.Up);
        var bar=QuarryGrip(c,2.17f,(t,hand)=>{
            var lift=hand+Vector3.Up*.6f+d*.65f;
            var under=aim-d*.46f-Vector3.Up*.64f;
            var seat=aim-d*.23f+Vector3.Up*.93f+side*.62f;
            var tip=lift.Lerp(under,Ease(t,.58f,.76f)).Lerp(seat,Ease(t,.77f,.985f))
                .Lerp(aim,Ease(t,1.002f,1.2f)).Lerp(lift,Ease(t,1.26f,1.59f));
            return hand+(tip-hand).LimitLength(2.55f);
        });
        var tool=bar.Hub("Crook",default);
        tool.Sizes.AddRange([(0,.001f),(.14f,.001f),(.51f,1),(1.29f,1),(1.59f,.001f)]);
        Brief(bar.Light("Forge",default,2.73f,jade,Surface.Spark,.96f),.037f,.6f);
        Vector3[] bow=[-SZ*.27f,SZ*.37f,SZ*1.62f,SZ*2.05f+SY*.27f,SZ*2.37f,SZ*2.19f-SY*.45f];
        for(int j=0;j<5;j++){
            HcSpan(On(bar.Limb("Iron",bow[j],bow[j+1],j==4?.19f:.248f,j==0?rust:iron,Surface.Bronze),tool),.16f+.043f*j,1.6f);
            HcSpan(On(bar.Streak("Edge",bow[j]+SX*.12f,bow[j+1]+SX*.12f,.36f,edge,.92f),tool),.184f+.043f*j,1.59f);
        }
        Brief(bar.Streak("Reel",SZ*2.36f,default,.92f,jade,.96f),1.23f,.41f);
        Brief(bar.Light("Cool",default,3.15f,jade,Surface.Starburst,.97f),1.37f,.45f);
        var f=c.Stage(0,c.Centre);
        var p=HcChest(c,c.Marks[0])+face*.66f;
        if(QuarryStudy is {Shield:true} state){
            var screen=f.Hub("Shield",p);
            screen.Hinge=face;screen.Turn.AddRange([(0,0),(.78f,0),(.974f,52)]);
            screen.Path.AddRange([p,p,p+SZ*.71f+x*.65f]);screen.PathAt.AddRange([0,.74f,.975f]);
            screen.Sizes.AddRange([(0,.04f),(.28f,1)]);
            Brief(f.Light("Ward",p,3.3f,jade,Surface.Corona,.91f),.012f,.82f);
            for(int k=-4;k<=4;k++){
                float radius=Math.Abs(k)/4f;
                var mid=p+x*(k*.229f)+face*(.21f*(1-radius));
                var top=mid+SZ*(1.13f-.25f*radius);
                var toe=mid-SZ*(1.23f-.71f*radius);
                var tile=On(f.Limb("Plank",toe,top,.31f,radius==1?iron:jade,Surface.Mint,.84f),screen);
                tile.Blend=Blend.Alpha;HcSpan(tile,.06f+.12f*radius,.975f,.027f);
                foreach(var rim in new[]{top,toe}){
                    HcSpan(On(f.Ovoid("Rivet",rim,face,.253f,.22f,edge,Surface.Bronze),screen),.18f+.08f*radius,.965f,.022f);
                    var start=rim+SZ*.71f+x*.65f;
                    var r=(rim-p).Normalized();
                    var glass=Brief(f.Streak("Fray",start,start+r*.59f,.79f,jade,.97f),.936f,.41f);
                    glass.Travel=r*.89f-SZ*.54f;
                }
            }
            Brief(f.Light("Strip",p+SZ*.71f+x*.65f,3.32f,jade,Surface.Starburst,.98f),.904f,.23f);
            if(state.Awakened)HcWake(f,"Haste",HcBend(p,HcChest(c,c.Who.Id),face*1.92f),1.28f,.74f,19,1.29f,jade,edge);
        }
        Brief(f.Streak("Knock",p+SZ*1.01f,p-SZ*.75f,.88f,edge,.96f),1.128f,.32f);
        HcBurst(c,aim,1.2f,1.24f,7);
        Slivers(f,p,x,1.32f,9,rust,1.2f,.116f);
        return .83f;
    }

    float Heckle(Casting c)
    {
        c.Beats(.67f,1.04f,1.73f,2.63f);
        var f=c.Stage(0,c.Centre);var x=SZ.Cross(HcCam(c));var face=HcCam(c);
        var chalk=new Color("efbb66");var shadow=new Color("5e3826");var sun=new Color("fff6bc");
        var a=SpMouth(c);var b=HcChest(c,c.Marks[0])+face*.43f;
        var arc=HcBend(a,b,face*2.25f+x*1.07f);
        Brief(f.Light("Gargle",a,3.31f,chalk,Surface.Smoke,.94f),.08f,1.15f);
        var shout=HcRide(f,"Rasp",arc,.12f,1.04f,.56f);
        shout.Hinge=face;shout.Turn.AddRange([(0,0),(.89f,192),(1.48f,816)]);
        shout.Sizes.AddRange([(0,.04f),(.53f,1),(.89f,.77f),(1.45f,1.19f)]);
        for(int i=0;i<13;i++){
            var d=x.Rotated(face,i*Mathf.Tau/13);
            var tip=a+d*(i%3==0?1.31f:1.04f);
            var rock=On(f.Limb("Gravel",a+d*.45f,tip,.271f,i%2==0?chalk:shadow,Surface.Masonry,kind:Shape.Cone),shout);
            HcGrow(rock,.176f+.025f*i,.14f,1.65f,.035f);
            HcSpan(On(f.Streak("Roar",a+d*.24f,tip,.56f,sun,.92f),shout),.19f+.025f*i,1.72f);
        }
        HcWake(f,"Scorn",arc,1.04f,.56f,17,1.49f,chalk,shadow);
        Brief(f.Light("Spit",b,3.36f,sun,Surface.Starburst,.98f),1.57f,.26f);
        Slivers(f,b,x,1.32f,16,shadow,1.6f,.142f);
        Brief(f.Light("Dust",b,2.46f,chalk,Surface.Smoke,.85f),1.6f,.74f).Travel=-SZ*.68f;
        if(QuarryStudy?.Success==true){
            Challenge(c,f,c.Marks[0],1.75f,sun);
        }
        return 1.04f;
    }

    float LooseRock(Casting c)
    {
        c.Beats(.52f,1.19f,1.78f,2.67f);
        if(QuarryStudy is not {Success:true} state)return 1.19f;
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var stone=new Color("553c48");var violet=new Color("b863f8");var core=new Color("ffd58a");
        int m=state.Attacker;var start=HcChest(c,m);var chest=HcChest(c,c.Who.Id);
        var bolt=HcBend(start,chest,face*1.97f);
        var fire=Figures[m].CreateTween();
        fire.TweenCallback(Callable.From(()=>Play(m,"AttackUnarmed",1.6f,.06f)));
        fire.TweenInterval(c.Clock.Real(.67f));
        fire.TweenCallback(Callable.From(()=>Play(m,"Stand")));
        Brief(f.Light("Charge",start,2.39f,core,Surface.Spark,.96f),.02f,.39f);
        HcWake(f,"Critical",bolt,.21f,.43f,17,1.17f,core,stone);
        Brief(f.Light("Wound",chest,3.92f,core,Surface.Starburst,.99f),.615f,.34f);
        var react=Figures[c.Who.Id].CreateTween();
        react.TweenInterval(c.Clock.Real(.64f));
        react.TweenCallback(Callable.From(()=>Play(c.Who.Id,"CombatWound",1.47f,.032f)));
        react.TweenInterval(c.Clock.Real(1.46f)-c.Clock.Real(.64f));
        react.TweenCallback(Callable.From(()=>Play(c.Who.Id,"Stand")));
        var crown=HcFoot(c,m)+SZ*3.21f+face*.24f;
        HcWake(f,"Backlash",HcBend(chest,crown,face*2.62f),.66f,.311f,16,1.09f,violet,stone);
        var seam=Brief(f.Floor("Rift",crown,3.75f,violet,Surface.Fracture,.99f),.84f,.967f,.17f);
        seam.SpinDegreesPerSecond=38;
        Brief(f.Light("Breach",crown,3.62f,violet,Surface.Smoke,.94f),.849f,1.03f);
        var mass=HcTour(f,"Loose stone",t=>crown.Lerp(start,MathF.Pow(Math.Clamp((t-1.19f)/.41f,0,1),2)),0,1.671f);
        mass.Hinge=face;mass.Turn.AddRange([(0,0),(1.21f,14),(1.61f,125)]);
        mass.Sizes.AddRange([(0,.001f),(.92f,.001f),(1.19f,1)]);
        for(int i=-1;i<=1;i++){
            var chip=On(f.Add("Crag",Shape.BevelBlock,crown+x*(.52f*i),1.17f,1.87f-.49f*Math.Abs(i),stone,Surface.Masonry,new(13,19*i,29)),mass);
            HcSpan(chip,1.033f+.031f*i,1.637f,.029f);
            HcSpan(On(f.Streak("Vein",crown+x*(.43f*i),crown+x*(.69f*i)-SZ*.78f,.61f,violet,.95f),mass),1.11f,1.68f);
        }
        Brief(f.Light("Smash",start,4.27f,violet,Surface.Starburst,.97f),1.558f,.36f);
        Slivers(f,start,x,2.03f,24,stone,1.58f,.272f);
        for(int i=-2;i<=2;i++){
            var dust=Brief(f.Light("Grit",HcFoot(c,m)+SZ*.26f+x*.45f*i,2.29f,stone,Surface.Smoke,.79f),1.59f+.02f*i,.86f);
            dust.Travel=x*(.68f*i)+SZ*.61f;
        }
        HcBurst(c,HcWorld(m),1.6f,1.27f,10);
        return 1.19f;
    }
}
