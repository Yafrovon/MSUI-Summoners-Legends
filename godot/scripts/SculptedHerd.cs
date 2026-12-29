using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record HerdCase(int Wolf,bool Awake,bool Success,bool Afflicted);
    public HerdCase? HerdStudy;
    static readonly Color Prairie=new("945735"),OakYoke=new("63343e"),SunGrass=new("ffbd54"),BuffaloIvory=new("fff2cb"),WindHide=new("77e4fe"),RustRed=new("ee4f33");

    static Sculpt PrairieFloor(Casting c,float end)
    {
        var f=c.Stage(0,default);f.Tone=null;f.Lasts(end);
        var axes=f.Frame.Basis;f.Rig=(_,_)=>f.Frame.GlobalTransform=new(axes,c.Centre);
        f.AimAfterMotion=true;
        return f;
    }

    // The runners have their own gait and orientation. Only the mesh shader
    // and the clock belong to this cast. Keep the caller's skin untouched.
    void HerdRunner(Sculpt f,Casting c,int id,bool spirit,int rank)
    {
        float hit=spirit?1.05f:1.6f;
        float born=spirit?.162f:.312f;
        float gone=hit+(spirit?.476f:.549f);
        var path=spirit?c.Facing.Normalized():(Places[id]-c.Source).Normalized();
        var middle=Places[id];
        float size=spirit?.676f:1.187f;
        var start=spirit?middle-path*4.734f:c.Source+path*2.214f+Vector3.Up.Cross(path)*(rank==0?1.693f:-1.693f);
        var finish=middle+path*(spirit?2.762f:2.154f);
        var who=Figures[c.Who.Id].GetChild<Node3D>(0);
        var beast=(Node3D)who.Duplicate();
        f.AddChild(beast);
        beast.Scale=who.Scale*size;beast.Rotation=new(0,Heading(middle-start),0);
        var coat=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/herd.gdshader")}.Worn();
        coat.SetShaderParameter("hide_color",spirit?new Color("834025"):new Color("472338"));
        coat.SetShaderParameter("rim_color",spirit?BuffaloIvory:SunGrass);
        foreach(var part in beast.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
            part.MaterialOverride=coat;part.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
        }
        var driver=beast.FindChildren("*","AnimationPlayer",true,false).OfType<AnimationPlayer>().First();
        string run=driver.GetAnimationList().First(clip=>clip.EndsWith("Run",StringComparison.OrdinalIgnoreCase));
        driver.Play(run);driver.Pause();
        float cycle=driver.GetAnimation(run).Length;
        var state=f.Hub("Dust runner",default);
        state.Animate=(_,t)=>{
            beast.Visible=t>=born&&t<gone;
            if(!beast.Visible)return;
            float u=Math.Clamp((t-born)/(hit-born),0,1);
            float sail=Math.Clamp((t-hit)/(gone-hit),0,1);
            beast.GlobalPosition=start.Lerp(middle,u).Lerp(finish,sail);
            driver.Seek((rank*.17f+(t-born)*(spirit?1.642f:1.894f))%cycle,true);
            coat.SetShaderParameter("phase",t+.33f*rank);
            coat.SetShaderParameter("strength",Ease(t,born,born+.219f)*(1-Ease(t,hit+.071f,gone)));
        };
        int steps=spirit?8:14;
        for(int j=0;j<steps;j++){
            float u=j/(float)(steps-1);
            float when=born+(gone-born)*u;
            var q=when<hit?start.Lerp(middle,(when-born)/(hit-born)):middle.Lerp(finish,(when-hit)/(gone-hit));
            var at=W(q-c.Centre)+SZ*.313f;
            var cloud=Brief(f.Light("Hoof dust",at,spirit?1.421f:1.773f,spirit?j%2==0?SunGrass:RustRed:Prairie,Surface.Smoke,.408f),when-.051f,.517f);
            cloud.Travel=SZ*1.271f-W(path)*.539f;
            if(j%2==0)Slivers(f,at,W(path),1.348f,4,spirit?SunGrass:Prairie,when,.114f);
        }
    }

    float YokeBreak(Casting c)
    {
        c.Beats(.289f,.561f,.924f,1.727f);var f=PrairieFloor(c,1.727f);
        int m=c.Marks[0];var actor=Figures[c.Who.Id];var dir=W(K9Dir(c));var side=SZ.Cross(dir);
        var face=HcCam(c);var aim=HcChest(c,m)+face*.235f;
        Vector3 Neck()=>W(actor.GlobalPosition-c.Centre)+SZ*1.246f+dir*.683f;
        foreach(int s in new[]{-1,1}){
            Vector3 Harness()=>Neck()+side*.496f*s;
            Vector3 Swing(float t)=>Neck().Lerp(aim,Ease(t,.452f,.774f))+side*1.334f*Crest(Ease(t,.373f,.773f));
            Vector3 End(float t)=>Swing(t)+side.Rotated(SZ,-1.483f*(1-Ease(t,.375f,.782f)))*s*1.849f;
            var strap=f.Hub("Hide strap",default);
            strap.Animate=(p,t)=>{
                p.Node.Position=Harness();
                var d=Swing(t).Lerp(End(t),.576f)-p.Node.Position;
                Seat(p,t,.013f,.209f,.808f,1.067f,HcTurnTo(SZ,d)*Basis.FromScale(new(1,1,Math.Max(.019f,d.Length()))));
            };
            On(f.Limb("Hide",default,SZ,.229f,OakYoke,Surface.Bark),strap);
            var beam=f.Hub("Broken end",default);
            beam.Animate=(p,t)=>{
                float u=Ease(t,.782f,1.271f);
                var a=Swing(t);var d=End(t)-a;
                var rest=HcFoot(c,m)+face*.884f+side*s*.356f+SZ*.201f;
                p.Node.Position=a.Lerp(rest,u)+SZ*(Crest(u)*.473f-.473f*Ease(t,1.277f,1.604f));
                Seat(p,t,.091f,.329f,1.394f,1.61f,new Basis(side,u*2.054f)*HcTurnTo(SZ,d));
            };
            On(f.Limb("Timber",default,SZ*1.889f,.472f,Prairie,Surface.Plank),beam);
            for(int i=0;i<3;i++)Rim(f,beam,SZ*(1.116f+i*.232f),SZ,.536f,.127f,i==0?OakYoke:SunGrass);
            On(f.Limb("Pin",SZ*.215f+SY*.434f,SZ*.215f-SY*.434f,.251f,BuffaloIvory,Surface.Ivory),beam);
            Slivers(f,HcFoot(c,m)+side*s*1.379f,face,1.167f,10,Prairie,1.228f);
        }
        Slivers(f,aim,side,2.246f,15,SunGrass,.774f);
        HcBurst(c,HcWorld(m),.78f,4.387f,13);
        if(HerdStudy!.Success){
            PlateLoss(f,c,m,.853f,RustRed);
        }
        return .561f;
    }

    float SpiritRun(Casting c)
    {
        c.Beats(.327f,.598f,1.197f,2.141f);var f=PrairieFloor(c,2.141f);
        var mouth=SpMouth(c);
        for(int j=0;j<3;j++){
            var cry=Brief(f.Light("Bellow",mouth,2.231f,SunGrass,Surface.Wave,.931f),.033f+j*.142f,.599f,.12f);
            cry.Travel=W(c.Facing)*1.482f;cry.GrowTo=1.997f;
        }
        int rank=0;
        foreach(int m in c.Marks){
            HerdRunner(f,c,m,true,rank++);
            Brief(f.Floor("Passing",HcFoot(c,m)+SZ*.094f,2.926f,WindHide,Surface.Sundial,.535f),.978f,.719f);
        }
        return .598f;
    }

    void HoofHollow(Sculpt f,Vector3 floor,Vector3 dir,float at,float end,float width)
    {
        var side=SZ.Cross(dir);
        var bed=HcGrow(f.Floor("Hoof",floor+SZ*.091f,width*1.423f,OakYoke,Surface.Veil,.942f),at,.123f,end,.261f);
        bed.Blend=Blend.Alpha;
        for(int j=-1;j<=1;j++){
            var q=floor+dir*width*(.441f-.134f*Math.Abs(j))+side*width*j*.357f;
            HcGrow(f.Ovoid("Nail mark",q+SZ*.043f,SZ,.402f*width,.116f,OakYoke,Surface.Masonry),at+.036f,.044f,end,.177f);
        }
        Slivers(f,floor+SZ*.163f,side,width,7,Prairie,at,.16f);
    }
    float PillarNail(Casting c)
    {
        c.Beats(.394f,.667f,1.224f,2.106f);var f=PrairieFloor(c,2.106f);
        var dir=W(K9Dir(c));var side=SZ.Cross(dir);var pad=HcFoot(c,c.Who.Id)+dir*3.223f;
        var foot=f.Hub("Forefoot",default);
        var face=HcCam(c);
        for(int j=0;j<17;j++){
            var a=pad+side.Rotated(SZ,j*2.397f)*1.216f;
            var cloud=Brief(f.Light("Dust",a,2.551f,Prairie,Surface.Smoke,.588f),.018f+.013f*j,.587f);
            cloud.Travel=SZ*(3.283f+j%3*.477f);
            var spent=Brief(f.Light("Fall",a+SZ*3.496f,2.275f,SunGrass,Surface.Smoke,.516f),.913f+.023f*j,.644f);
            spent.Travel=-SZ*2.899f;
        }
        foot.Animate=(p,t)=>{
            float punch=Ease(t,.538f,.724f),lift=Ease(t,.804f,1.216f);
            p.Node.Position=pad+SZ*(2.341f*(1-punch)+lift*1.751f);
            Seat(p,t,.148f,.406f,.991f,1.376f,new Basis(side,-.229f*(1-punch+lift)));
        };
        On(f.Ovoid("Heel",SZ*.576f,SZ,2.236f,1.325f,new("85828a"),Surface.Masonry),foot);
        var ankle=SZ*1.071f-dir*.366f;
        var knee=SZ*2.731f-dir*.782f;
        On(f.Limb("Shank",ankle-SZ*.49f,knee,1.426f,new("736b74"),Surface.Masonry),foot);
        for(int k=0;k<7;k++){
            var ray=dir.Rotated(SZ,k*.898f);
            On(f.Ovoid("Scute",ankle+ray*.628f+SZ*(.366f+.144f*(k%3)),knee-ankle,.581f,1.669f,k%2==0?new Color("757078"):new Color("b68f6d"),Surface.Masonry),foot);
        }
        Rim(f,foot,knee-SZ*.294f,(knee-ankle).Normalized(),1.682f,.246f,SunGrass);
        for(int j=-1;j<=1;j++){
            var toe=(dir+face*.733f).Normalized().Rotated(SZ,j*.754f);
            On(f.Ovoid("Toe",toe*1.014f+SZ*.649f,toe,.919f,1.528f,new("8b665a"),Surface.Masonry),foot);
            On(f.Ovoid("Nail",toe*1.666f+SZ*.415f,toe,.754f,.838f,BuffaloIvory,Surface.Ivory),foot);
        }
        HoofHollow(f,pad,dir,.711f,1.872f,2.574f);
        Slivers(f,pad+SZ*2.163f,face,2.696f,18,Prairie,1.143f,.361f);
        var ring=Brief(f.Floor("Tremor",pad+SZ*.147f,2.585f,SunGrass,Surface.Wave,.823f),.707f,.406f);
        ring.Sizes.AddRange([(0,.592f),(.144f,1.53f),(.387f,1.798f)]);
        // The outward edge follows the enemy rank. A full radial shock
        // passed through our own line before it reached the far guard.
        var near=HcFoot(c,c.Marks[0]);var far=HcFoot(c,c.Marks[^1]);
        for(int j=0;j<36;j++){
            float u=j/35f;
            var target=near.Lerp(far,1.963f*u-.4815f)+SZ*.164f+dir*(Crest(u)*1.062f-.717f+.282f*MathF.Sin(24*j));
            var ray=(target-pad).Normalized();
            var a=pad+ray*1.384f;
            var sod=Brief(f.Ovoid("Flattening grass",a,ray+SZ*.163f,.211f,.561f+.316f*(j%3),j%2==0?Prairie:new Color("729630"),Surface.Folio),.719f,.492f);
            sod.Path.AddRange([a,target+SZ*(.144f+.235f*(j%4)),target+ray*1.354f-SZ*.562f]);
            sod.PathAt.AddRange([0,.331f,.484f]);
            var edge=Brief(f.Light("Moving crest",a,1.351f,SunGrass,Surface.Smoke,.428f),.719f,.483f);
            edge.Path.AddRange([a,target+SZ*(.284f+.226f*(j%3)),target+ray*1.383f]);
            edge.PathAt.AddRange([0,.331f,.482f]);
        }
        foreach(int m in c.Marks){
            var q=HcFoot(c,m);bool heavy=HerdStudy!.Awake;
            HcBurst(c,Places[m],1.05f,heavy?5.443f:3.674f,12);
            Slivers(f,q+SZ*.247f,dir,heavy?2.289f:1.448f,heavy?22:11,Prairie,1.052f,heavy?.317f:.185f);
        }
        return .667f;
    }
    float CallTimber(Casting c)
    {
        c.Beats(.356f,.566f,1.225f,2.194f);var f=PrairieFloor(c,2.194f);
        var x=SZ.Cross(HcCam(c));var face=HcCam(c);var dir=W(c.Facing).Normalized();
        var pad=HcFoot(c,c.Who.Id)+dir*3.216f+x*.538f;
        Brief(f.Streak("Breath",SpMouth(c),pad+SZ*1.261f,1.381f,SunGrass,.832f),.011f,.706f);
        for(int j=0;j<8;j++){
            var q=pad+x.Rotated(SZ,j*.783f)*.976f+SZ*.483f;
            var puff=Brief(f.Light("Up",q,2.732f,SunGrass,Surface.Smoke,.641f),.014f+.027f*j,.516f);
            puff.Travel=SZ*1.453f;
            var dust=Brief(f.Light("Down",q+SZ*.157f,2.858f,Prairie,Surface.Smoke,.672f),1.237f+j*.03f,.584f);
            dust.Travel=SZ*1.526f;
        }
        var stand=f.Hub("Cradle",default);
        stand.Animate=(p,t)=>{
            p.Node.Position=pad-SZ*1.841f*(1-Ease(t,.067f,.36f)+Ease(t,1.335f,1.793f));
        };
        foreach(int s in new[]{-1,1})foreach(int k in new[]{-1,1}){
            var a=x*s*.84f+face*k*.662f;
            On(f.Limb("Trestle",a,-a*.24f+SZ*1.502f,.206f,OakYoke,Surface.Plank),stand);
        }
        var horn=On(f.Hub("Horn",default),stand);
        horn.Animate=(p,t)=>{
            p.Node.Position=SZ*1.287f;
            Seat(p,t,.119f,.357f,1.323f,1.653f,new Basis(face,.426f*Ease(t,.331f,.667f)*(1-Ease(t,1.153f,1.472f))));
        };
        Vector3 Curve(int j)=>x*(j-6)*.261f+SZ*(.008f*j*j-.487f);
        for(int i=0;i<12;i++){
            var a=Curve(i);var b=Curve(i+1);
            float width=.163f+.008f*i*i;
            On(f.Limb("Horn",a,b,width,BuffaloIvory,Surface.Ivory),horn);
            if(i%3==2)Rim(f,horn,b,(b-a).Normalized(),width+.126f,.179f,SunGrass);
        }
        On(f.Ovoid("Bell",Curve(12),Curve(12)-Curve(11),.865f,.088f,OakYoke,Surface.Bark),horn);
        var mouth=pad+SZ*1.287f+Curve(12).Rotated(face,.426f);
        for(int j=0;j<3;j++){
            var blast=Brief(f.Light("Call",mouth,1.693f,BuffaloIvory,Surface.Wave,.819f),.553f+.157f*j,.567f);
            blast.Travel=x*1.284f+SZ*1.111f;blast.GrowTo=2.284f;
        }
        foreach(int m in c.Marks){
            var q=HcFoot(c,m);
            var puff=Brief(f.Light("Dust",q-dir*2.83f,2.744f,SunGrass,Surface.Smoke,.717f),.737f,.713f);
            puff.Travel=dir*4.105f+SZ*.741f;
            for(int j=m==c.Who.Id?1:0;j<2;j++){
                var p=HcCrown(c,m)+SZ*1.359f+x*(j-.5f)*1.236f;
                Vector3[] outline=[p-x*.371f+SZ*.413f,p+x*.371f+SZ*.413f,p-x*.371f-SZ*.413f,p+x*.371f-SZ*.413f,p-x*.371f+SZ*.413f];
            }
        }
        return .566f;
    }

    float WarBarding(Casting c)
    {
        c.Beats(.719f,1.057f,1.796f,2.789f);
        var f=PrairieFloor(c,2.789f);var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcCrown(c,c.Who.Id)+SZ*.226f;
        foreach(int m in c.Marks){
            var centre=HcChest(c,m)+W(c.Facing)*1.224f;
            for(int j=-2;j<=2;j++){
                float offset=j*.626f;float delay=Math.Abs(j)*.083f;
                var plate=f.Hub("Barding",default);
                var to=centre+x*offset+face*.191f*Math.Abs(j);
                var peg=a+x*(offset*.838f)+SZ*.214f;
                var flag=HcCrown(c,m)+SZ*1.051f+x*(j<0?-1:1)*.89f;
                plate.Animate=(p,t)=>{
                    float slide=Ease(t,.661f+delay,1.596f),close=Ease(t,1.694f+delay,2.232f);
                    var q=peg.Lerp(to,slide)+SZ*1.317f*Crest(slide);
                    p.Node.Position=q.Lerp(flag,close);
                    Seat(p,t,.219f+delay,.688f+delay,1.805f+delay,2.318f,new Basis(SZ,(1-slide)*1.366f+offset*.302f));
                };
                var rivet=Brief(f.Light("Rivet",peg,1.316f,SunGrass,Surface.Spark,.866f),.025f+delay,.568f);
                rivet.Travel=SZ*.106f;
                On(f.Ovoid("Barding",default,SZ,.834f,2.241f,j%2==0?OakYoke:Prairie,Surface.Bronze),plate);
                for(int s=-1;s<=1;s+=2){
                    var r=face*.361f+SZ*.477f*s;
                    On(f.Ovoid("Peg",r,face,.248f,.206f,BuffaloIvory,Surface.Mint),plate);
                    On(f.Limb("Trim",x*.341f*s-SZ*.804f,x*.341f*s+SZ*.804f,.11f,SunGrass,Surface.Bronze),plate);
                }
                On(f.Limb("Hinge",-x*.392f+face*.409f,x*.392f+face*.409f,.193f,SunGrass,Surface.Mint),plate);
            }
            Brief(f.Light("Latch",centre,2.982f,WindHide,Surface.Wave,.941f),1.538f,.53f);
        }
        return 1.057f;
    }
    float HerdBreak(Casting c)
    {
        c.Beats(.694f,1.143f,1.779f,2.851f);var f=PrairieFloor(c,2.851f);
        var start=HcFoot(c,c.Who.Id);var dir=W(K9Dir(c));var side=SZ.Cross(dir);
        HoofHollow(f,start+dir*1.239f,dir,.018f,1.286f,1.653f);
        for(int i=-6;i<=6;i++){
            var a=start+dir*2.531f+side*i*.431f+SZ*.46f;
            var bank=Brief(f.Light("Rising bank",a,3.202f,i%2==0?Prairie:SunGrass,Surface.Smoke,.288f),.05f+.031f*Math.Abs(i),.691f);
            bank.Travel=SZ*1.637f+dir*.767f;
        }
        int rank=0;
        foreach(int m in c.Marks){
            HerdRunner(f,c,m,false,rank++);
            HcBurst(c,HcWorld(m),1.6f,5.143f,12);
            HoofHollow(f,HcFoot(c,m),dir,1.568f,2.591f,2.522f);
        }
        return 1.143f;
    }
    float DoubleHoof(Casting c)
    {
        c.Beats(.407f,.741f,1.38f,2.493f);
        var f=PrairieFloor(c,2.493f);var dir=W(K9Dir(c));var side=SZ.Cross(dir);
        var start=HcFoot(c,c.Who.Id);
        int rank=0;
        foreach(int m in c.Marks){
            var end=HcFoot(c,m);
            var turn=rank++==0?1:-1;
            for(int j=0;j<=10;j++){
                float u=j*.1f;float when=.124f+j*.1076f;
                float v=u<.736f?.683f*Ease(u,0,.736f):.683f+.317f*Ease(u,.736f,1);
                var q=start.Lerp(end,v)+side*turn*(1-v)*.677f+dir*(1-v)*.822f;
                int n=j;var sod=Brief(f.Ovoid("Torn grass",q,SZ,1.317f,.512f,j%2==0?Prairie:new Color("878e45"),Surface.Masonry),when,.733f);
                sod.Animate=(p,t)=>{
                    float lift=Ease(t,0,.516f);
                    p.Node.Position=q+side*turn*.853f*lift+SZ*(Crest(lift)*(.481f+.157f*(n%3))-.492f*lift);
                    p.Node.Basis=new Basis(dir,4*lift*turn);
                };
                HoofHollow(f,q,dir,when,when+.886f,j==10?2.142f:1.248f);
            }
            HcBurst(c,Places[m],1.2f,4.929f,13);
        }
        return .741f;
    }

    float HideCarry(Casting c)
    {
        c.Beats(.717f,1.118f,1.806f,2.859f);
        var f=PrairieFloor(c,2.859f);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0];var pad=HcFoot(c,m);
        var shoulder=HcChest(c,c.Who.Id);
        float Lift(float t)=>Ease(t,1.279f,1.63f)*(1-Ease(t,1.703f,2.013f));
        var wolf=Figures[m].GetChild<Node3D>(0);var rest=wolf.Position;
        var ride=wolf.CreateTween();
        ride.TweenMethod(Callable.From<float>(s=>wolf.Position=rest+Vector3.Up*.868f*Lift(c.Clock.Map(s))),0f,c.Clock.Real(2.083f),c.Clock.Real(2.083f));
        if(HerdStudy!.Afflicted){
            Slivers(f,HcChest(c,m)+face*.3f,x,1.737f,11,RustRed,1.586f);
        }
        var cloth=f.Hub("Litter",default);
        cloth.Animate=(p,t)=>{
            float u=Ease(t,.129f,1.017f)*(1-Ease(t,2.077f,2.644f));
            var deck=pad+SZ*(.117f+.868f*Lift(t));
            p.Node.Position=shoulder.Lerp(deck,u)+SZ*Crest(u)*1.831f;
            var spread=Ease(t,.517f,1.236f)*(1-Ease(t,1.984f,2.486f));
            var dir=(x*.867f+face*.497f).Normalized();
            Seat(p,t,.037f,.298f,2.439f,2.687f,new Basis(dir,SZ.Cross(dir)*(.118f+.882f*spread),SZ));
        };
        foreach(int s in new[]{-1,1}){
            var edge=SY*s*.939f+SZ*.314f;
            On(f.Limb("Pole",edge-SX*2.088f,edge+SX*2.088f,.239f,OakYoke,Surface.Plank),cloth);
            foreach(int j in new[]{-1,1})
                On(f.Limb("Grip",edge+SX*j*1.337f,edge+SX*j*1.836f,.322f,SunGrass,Surface.Bronze),cloth);
        }
        for(int i=-7;i<=7;i++){
            var q=SY*i*.128f+SZ*(.0063f*i*i);
            On(f.Limb("Hide",q-SX*1.354f,q+SX*1.354f,.222f,i%5==0?SunGrass:Prairie,Surface.Bark),cloth);
        }
        Brief(f.Light("Lift",pad+SZ*.778f,2.738f,WindHide,Surface.Corona,.769f),1.527f,.446f);
        return 1.118f;
    }
    float CallReply(Casting c)
    {
        c.Beats(.746f,1.166f,1.781f,2.776f);
        var f=PrairieFloor(c,2.776f);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0],wolf=HerdStudy!.Wolf;
        var src=HcChest(c,m);var to=HcChest(c,wolf)+face*.53f;
        for(int j=0;j<7;j++){
            var a=src.Lerp(to,j/7f);
            Brief(f.Streak("Taunt",a,a+(to-src)/7f,.518f,RustRed,.948f),.022f+j*.052f,.229f);
        }
        var dir=W(K9Dir(c));var start=HcFoot(c,c.Who.Id)+dir*1.591f;
        HoofHollow(f,start,dir,.651f,2.156f,2.669f);
        Brief(f.Floor("Resonance",start+SZ*.135f,3.296f,WindHide,Surface.Fracture,.966f),.671f,1.416f);
        var target=HcFoot(c,m);
        for(int j=0;j<16;j++){
            float u=j/15f;var a=start.Lerp(target,u)+face*Crest(u)*1.558f+SZ*.097f;
            float at=.819f+.781f*u;
            Brief(f.Floor("Pulse",a,2.111f+1.586f*u,WindHide,Surface.Wave,.745f),at,.396f);
            if(j%3==0)Slivers(f,a,x,1.364f,6,OakYoke,at,.155f);
        }
        HcBurst(c,Places[m],1.6f,5.764f,13);
        Brief(f.Floor("Fissure",target+SZ*.115f,4.976f,SunGrass,Surface.Fracture,.94f),1.561f,.973f);
        Slivers(f,target,x,2.57f,18,Prairie,1.597f,.246f);
        Slivers(f,to,x,1.651f,10,RustRed,1.891f,.143f);
        Brief(f.Light("Free",to,2.511f,WindHide,Surface.Wave,.894f),1.841f,.613f);
        return 1.166f;
    }
}
