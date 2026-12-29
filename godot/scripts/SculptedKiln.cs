using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    // Tour fixture. A naturally expiring poison has a different bearer from its owner.
    public sealed record KilnCase(int Host,bool Success,bool Awakened);
    public KilnCase? KilnStudy { get; set; }
    static readonly Color BasaltGlass=new("30202a"), KilnRed=new("fa4812"), KilnGold=new("ffdc7c");

    static void VenomDrops(Sculpt f,Vector3 foot,Vector3 x,float start,float end)
    {
        var poison=new Color("acff4c");
        for(int j=0;j<6;j++){
            var p=foot+x*(j%2==0?.53f:-.51f)+SZ*(.23f+.15f*(j%3));
            var bubble=f.Ovoid("Toxin",p,SZ,.32f,.38f,poison,Surface.Mint);
            float t=start+j*.067f;
            HcSpan(bubble,t,end-.048f*(j%3),.07f);
            bubble.Travel=SZ*(.91f+.3f*(j%3));bubble.GrowFrom=.08f;
            var vapour=Brief(f.Light("Poison vapor",p,1.15f,poison,Surface.Smoke,.69f),t,.43f);
            vapour.Travel=SZ*.76f;
        }
    }


    float CinderEye(Casting c)
    {
        c.Beats(.258f,.37f,.84f,1.54f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var (hand,d,_)=HcFrame(c);var chest=HcChest(c,m);var at=chest-d*1.39f+face*.57f+SZ*.31f;
        var path=HcBend(hand,at,face*1.51f+SZ*.49f);
        HcCharge(f,c,hand,KilnRed,KilnGold,.37f);
        Brief(f.Light("Glass bead",hand,2.31f,KilnRed,Surface.Spark,.99f),0,.45f);
        var eye=HcRide(f,"Swinging pendant",path,0,.37f,.284f);
        eye.Hinge=face;eye.Turn.AddRange([(0,37),(.33f,-29),(.6f,13),(.72f,0)]);
        eye.Sizes.AddRange([(0,.012f),(.27f,1),(.67f,1.25f),(.86f,1.08f),(1.07f,.04f)]);
        HcLamp(eye,c,KilnRed,5,3.3f,.04f,1.12f);
        HcSpan(On(f.Ovoid("Amber",hand,face,1.13f,.53f,KilnRed,Surface.Plasma),eye),.08f,1.09f);
        HcSpan(On(f.Ovoid("Iris",hand+face*.22f,face,.78f,.19f,KilnGold,Surface.Mint),eye),.184f,1.06f);
        HcSpan(On(f.Ovoid("Slit",hand+face*.34f,SZ,.215f,.78f,BasaltGlass,Surface.Runestone),eye),.21f,1.02f);
        for(int i=0;i<16;i++){
            float a=i*Mathf.Tau/16;
            var radial=x*MathF.Cos(a)*.81f+SZ*MathF.Sin(a)*.57f;
            var b=On(f.Ovoid("Obsidian lid",hand+radial,face,.37f,.43f,BasaltGlass,Surface.Runestone),eye);
            HcSpan(b,.075f+.007f*i,1.033f,.045f);
            b.Path.AddRange([hand+radial with{Z=0},hand+radial,hand+radial,hand+radial with{Z=0}]);
            b.PathAt.AddRange([0,.17f,.64f,.82f]);
        }
        for(int j=0;j<4;j++)
            HcSpan(On(f.Ovoid("Pendant chain",hand+SZ*(.78f+.19f*j),SZ,.154f,.21f,KilnGold,Surface.Bronze),eye),.12f+.03f*j,.915f,.07f);
        HcWake(f,"Scoria",path,.37f,.284f,11,1.07f,KilnGold,BasaltGlass);
        HcGrow(f.Limb("Glare",at,chest,.18f,KilnGold,Surface.Plasma),.65f,.07f,.91f);
        Brief(f.Light("Flash",chest,3.13f,KilnGold,Surface.Starburst,.97f),.697f,.28f);
        HcBurst(c,HcWorld(m),.72f,1,9);
        var floor=at with{Z=.1f};
        Brief(f.Floor("Scorched eye",floor,2.78f,KilnRed,Surface.Fracture,.95f),.731f,.79f);
        for(int i=-2;i<=2;i++){
            var p=at+x*i*.31f;
            var drip=f.Ovoid("Melting chain",p,SZ,.19f,.52f,KilnGold,Surface.Plasma,.94f);
            float t=.797f+.036f*Math.Abs(i);
            HcSpan(drip,t,t+.41f,.057f);
            drip.Path.AddRange([p,p-SZ*.32f,floor+x*i*.24f]);drip.PathAt.AddRange([0,.18f,.4f]);
        }
        if(KilnStudy?.Success==true)VenomDrops(f,HcFoot(c,m),x,.772f,1.45f);
        return .37f;
    }

    float QuenchedDome(Casting c)
    {
        c.Beats(.35f,.813f,1.19f,2.14f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (a,d,_)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var frost=new Color("83eaff");var ice=new Color("4679a6");
        var centre=face*4.67f-d*1.41f+x*1.13f;
        var arc=HcLob(a,centre,1.94f);
        HcCharge(f,c,a,KilnRed,KilnGold,.321f);
        var ember=HcRide(f,"Cinder",arc,0,.321f,.262f);
        HcLamp(ember,c,KilnRed,5.7f,3,.14f,.65f);
        var coal=HcGrow(On(f.Ovoid("Melt",a,SZ,.94f,.84f,KilnRed,Surface.Plasma),ember),.095f,.18f,.632f);
        coal.Sparks=(KilnGold,19,1.19f,.54f);
        HcWake(f,"Hot trail",arc,.321f,.262f,10,1.05f,KilnRed,BasaltGlass);
        var crater=c.Stage(.412f,c.Centre);crater.Tone=null;crater.Lasts(1.69f);
        Ground(crater,centre,4.4f,BasaltGlass,KilnRed,false,1.69f);
        var dome=K9Rise(f,"Thermal bulge",centre,2.24f,.53f,.31f,.94f,.26f);
        HcSpan(On(f.Ovoid("Magma",centre,SZ,3.63f,3.36f,KilnRed,Surface.Plasma),dome),.51f,1.23f);
        HcGrow(On(f.Ovoid("Quench",centre,SZ,3.73f,3.47f,frost,Surface.Plasma),dome),.733f,.17f,1.24f);
        for(int i=0;i<12;i++){
            float theta=i*Mathf.Tau/12;
            var r=x.Rotated(SZ,theta);
            var top=centre+r*1.3f+SZ*1.11f;
            var slab=K9Rise(f,"Floating crust",top,2.8f,.54f+.017f*(i%3),.283f,1.19f+.012f*(i%4),.36f);
            slab.Hinge=r.Cross(SZ);slab.Turn.AddRange([(.83f,0),(1.07f,-72),(1.32f,-101)]);
            Forged(f,slab,"Crust",[r*.39f-SZ*1.26f,Vector3.Zero,SZ*.52f-r*.59f,SZ*.64f-r*1.05f],SZ.Cross(r),'K',.444f,BasaltGlass,Surface.Masonry);
        }
        Brief(f.Light("Thermal shock",centre+SZ*1.87f,4.85f,frost,Surface.Starburst,.97f),.88f,.38f);
        for(int j=0;j<18;j++){
            var r=x.Rotated(SZ,j*Mathf.Tau/18);
            var steam=Brief(f.Light("Front",centre+SZ*.73f,2.02f,j%2==0?frost:new Color("98d6fb"),Surface.Smoke,.59f),.88f,.62f);
            steam.Travel=r*(c.Spread+1.91f)+SZ*.58f;
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);var foot=HcFoot(c,m);
            HcWake(f,"Shock",HcBend(centre+SZ*.8f,p,SZ*.8f),.883f,.167f,8,1.31f,frost,ice);
            Brief(f.Light("Contact",p,3.18f,frost,Surface.Starburst,.95f),1.024f,.31f);
            HcBurst(c,HcWorld(m),1.05f,1,8);
            if(KilnStudy is not {Success:true} outcome)continue;
            if(m==outcome.Host){
                Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up,c.Clock.Real(1.05f),c.K,c.Tone);
                Brief(f.Floor("Rime",foot+SZ*.11f,3.12f,frost,Surface.Fracture,.92f),1.037f,1.13f);
                for(int i=0;i<7;i++){
                    var r=face.Rotated(SZ,i*Mathf.Tau/7);var q=foot+r*.68f;
                    var h=1.54f-.89f*r.Dot(face);
                    var tooth=K9Rise(f,"Frozen",q,h+.44f,1.1f,.18f,1.59f,.28f);
                    Forged(f,tooth,"Ice",[-SZ*.34f,SZ*h*.46f,SZ*h+r*.41f],SZ.Cross(r),'K',.38f,ice,Surface.Mint);
                    On(f.Streak("Rime edge",q+r*.27f,q+SZ*h+r*.41f,.41f,frost,.97f),tooth);
                }
            }
        }
        return .321f;
    }

    float SulphurVent(Casting c)
    {
        c.Beats(.53f,.89f,1.23f,2.12f);
        var (a,d,_)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var gas=new Color("e3de43");var acid=new Color("89882a");
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var centre=-d*3.64f+face*.61f-x*1.27f;
        var shot=HcBend(a,centre,face*.84f);
        HcCharge(f,c,a,acid,gas,.212f);
        var seed=HcRide(f,"Clinker",shot,0,.212f,.218f);
        HcLamp(seed,c,acid,5,3,.08f,.49f);
        var core=HcGrow(On(f.Ovoid("Sulfur",a,SZ,.69f,.83f,gas,Surface.Mint),seed),.067f,.1f,.451f);
        core.Sparks=(gas,21,1,.47f);
        HcWake(f,"Breath",shot,.212f,.218f,8,.97f,acid,BasaltGlass);
        var earth=c.Stage(.317f,c.Centre);earth.Tone=null;earth.Lasts(1.84f);
        Ground(earth,centre,3.93f,acid,gas,false,1.84f);
        for(int i=0;i<11;i++){
            var r=x.Rotated(SZ,Mathf.Tau*i/11);
            float h=.94f-.53f*r.Dot(face)+.16f*MathF.Sin(i*5);
            var p=centre+r*.91f;
            var lip=K9Rise(f,"Chimney",p,2.1f,.405f+.014f*i,.187f,1.243f+.017f*i,.298f);
            Forged(f,lip,"Crag",[-SZ*.31f+r*.71f,SZ*h*.38f+r*.42f,SZ*h-r*.11f],SZ.Cross(r),'K',.51f,BasaltGlass,Surface.Masonry);
            Forged(f,lip,"Deposit",[SZ*h*.69f+r*.32f,SZ*h-r*.05f,SZ*h*.84f-r*.35f],SZ.Cross(r),'V',.22f,gas,Surface.Mint);
        }
        var throat=Brief(f.Floor("Fuming",centre+SZ*.12f,2.12f,gas,Surface.Accretion,.97f),.452f,1.16f);
        throat.SpinDegreesPerSecond=147;
        for(int i=0;i<3;i++){
            var puff=Brief(f.Light("Chuff",centre+SZ*.48f,1.57f+i*.59f,gas,Surface.Smoke,.91f),.58f+i*.14f,.37f);
            puff.Travel=SZ*(.56f+i*.28f);
        }
        HcLamp(f.Hub("Pressure",centre+SZ*.75f),c,gas,6,2.09f,.53f,1.44f);
        foreach(int m in c.Marks){
            var p=HcFoot(c,m);var chest=HcChest(c,m);
            var w=HcBend(centre+SZ*.73f,p+SZ*.26f,x*(m==c.Marks[0]?1.23f:-1.23f));
            HcWake(f,"Cloud",w,.89f,.16f,11,1.67f,gas,acid);
            for(int i=0;i<7;i++){
                var dust=Brief(f.Light("Low gas",w(i/7f),2.16f,gas,Surface.Smoke,.76f),.89f+i*.024f,.66f);
                dust.Travel=d*1.14f+SZ*.31f;
                dust.SpinDegreesPerSecond=i%2==1?118:-116;
            }
            Brief(f.Light("Breathless",chest,2.85f,gas,Surface.Spark,.98f),1.02f,.31f);
            HcBurst(c,HcWorld(m),1.05f,.74f,6);
            if(KilnStudy is not {Success:true} state)continue;
            if(m==state.Host)VenomDrops(f,p,x,1.16f,2.01f);

        }
        return .212f;
    }

    float FoundryPour(Casting c)
    {
        c.Beats(.258f,.377f,1.203f,2.14f);
        int m=c.Marks[0];var chest=HcChest(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        var (hand,d,_)=HcFrame(c);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var clay=new Color("a44d32");var steel=new Color("8996be");
        var plate=chest+face*.53f;
        var above=plate+SZ*1.83f-x*1.01f;
        var bed=plate with{Z=.1f};
        var arc=HcLob(hand,above,.86f);
        HcCharge(f,c,hand,KilnRed,KilnGold,.377f);
        var ladle=HcRide(f,"Crucible",arc,0,.377f,.286f);
        ladle.Hinge=face;ladle.Turn.AddRange([(0,13),(.56f,0),(.742f,-73),(1.01f,-99),(1.28f,-136)]);
        ladle.Sizes.AddRange([(0,.031f),(.326f,1.15f),(.673f,1.33f)]);
        HcLamp(ladle,c,KilnRed,6,2.7f,.12f,1.42f);
        var heat=Brief(On(f.Light("Firing",hand,2.54f,KilnRed,Surface.Spark,.89f),ladle),.03f,1.43f,.27f);
        heat.Sparks=(KilnGold,27,1,.58f);
        HcSpan(On(f.Limb("Kiln clay",hand+SZ*.55f,hand-SZ*.61f,1.06f,clay,Surface.Masonry,kind:Shape.Cone),ladle),.09f,1.29f,.04f);
        HcSpan(On(f.Ovoid("Melt",hand+SZ*.43f,SZ,.99f,.29f,KilnGold,Surface.Plasma),ladle),.138f,1.274f);
        for(int i=-1;i<=1;i+=2){
            var jaw=face*i*.47f;
            var rod=On(f.Limb("Tongs",hand+jaw,hand-jaw*.31f-x*1.36f,.14f,BasaltGlass,Surface.Runestone),ladle);
            HcGrow(rod,.098f,.11f,1.308f,.031f);
            HcSpan(On(f.Streak("Hot grip",hand+jaw,hand-x*1.38f,.49f,KilnRed,.95f),ladle),.05f,1.379f);
        }
        HcWake(f,"Fire",arc,.377f,.286f,11,1.19f,KilnGold,clay);
        if(KilnStudy?.Success==true){
            Brief(f.Light("Ward",plate,3.37f,steel,Surface.Spark,.99f),.032f,.84f);
            for(int j=-2;j<=2;j++){
                var p=plate+x*j*.35f;
                var down=bed+x*j*.58f;
                var armor=f.Add("Steel lamella",Shape.BevelBlock,p,.42f,1.78f-.24f*Math.Abs(j),steel,Surface.Bronze,Aim(SZ));
                HcGrow(armor,.119f+.018f*Math.Abs(j),.16f,.961f,.067f);
                armor.Path.AddRange([p,p,down]);armor.PathAt.AddRange([0,.567f,.782f]);
                armor.Sizes.AddRange([(0,.08f),(.14f,1),(.566f,1),(.8f,.036f)]);
                var slag=Brief(f.Light("Running steel",p,1.57f,KilnRed,Surface.Flame,.98f),.694f,.39f);
                slag.Travel=down-p;
            }
        }
        var lip=above+x*.76f;
        Brief(f.Floor("Slag",bed,3.7f,KilnRed,Surface.Fracture,.83f),.706f,1.34f);
        HcGrow(f.Limb("Trickle",lip,plate,.142f,KilnGold,Surface.Plasma),.656f,.052f,.888f);
        for(int j=0;j<8;j++){
            var start=lip+face*.1f*j;
            var drop=f.Ovoid("Molten iron",start,SZ,.364f,.773f,KilnGold,Surface.Plasma);
            float t=.871f+.031f*j;
            HcSpan(drop,t,t+.4f,.046f);
            drop.Path.AddRange([start,chest,bed+SpScatter(j,.81f)]);drop.PathAt.AddRange([0,.179f,.399f]);
        }
        HcBurst(c,HcWorld(m),1.05f,1.26f,14);
        Brief(f.Light("Branded",chest,3.52f,KilnGold,Surface.Starburst,.93f),1.021f,.33f);
        Brief(f.Light("Shatter",above,3.31f,KilnRed,Surface.Flame,.89f),1.204f,.42f);
        Slivers(f,above,x,1.73f,21,clay,1.24f,.23f);
        if(KilnStudy?.Success==true)PlateLoss(f,c,m,1.21f,KilnGold);
        return .377f;
    }
    // Follow the caster to the action, then give the result back to the battle camera.
    void FurnaceShot(Casting c,Vector3 destination,float height,float reach,float lift,float panStart=.28f)
    {
        if(c.K<.99f)return;
        var opening=Camera.Transform;
        var depth=opening.Basis.Z with{Y=0};depth=depth.Normalized();
        var sunlight=GetChildren().OfType<DirectionalLight3D>().FirstOrDefault();
        var level=sunlight?.LightEnergy??1;
        var track=CreateTween();
        track.TweenMethod(Callable.From<float>(t=>{
            float pan=Mathf.SmoothStep(panStart,1.59f,t);
            float weight=Mathf.SmoothStep(.04f,.88f,t)*(1-Mathf.SmoothStep(1.87f,2.63f,t));
            var target=c.Source.Lerp(destination,.21f+.79f*pan)+Vector3.Up*lift;
            var eye=target+depth*(reach+2.39f*(1-pan))+Vector3.Up*height;
            Camera.Transform=opening.InterpolateWith(new Transform3D(Basis.Identity,eye).LookingAt(target,Vector3.Up),weight);
            if(sunlight!=null)sunlight.LightEnergy=level*(1-.39f*weight);
        }),0f,2.65f,2.65f);
        track.TweenCallback(Callable.From(()=>{Camera.Transform=opening;if(sunlight!=null)sunlight.LightEnergy=level;}));
    }

    float LavaTrack(Casting c)
    {
        c.Beats(.54f,1.18f,1.83f,2.82f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.82f);
        var (hand,d,side)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0];var foot=HcFoot(c,m);var chest=HcChest(c,m);
        var source=HcFoot(c,c.Who.Id);
        var begin=source+face*.61f-x*.63f;
        var mid=source.Lerp(foot,.58f)-x*.83f-face*.96f;
        var turn=foot+x*2.71f+face*3.18f;
        Vector3 Path(float u){
            var a=begin.Lerp(mid,u);var b=mid.Lerp(turn,u);var e=turn.Lerp(foot,u);
            return a.Lerp(b,u).Lerp(b.Lerp(e,u),u)+side*MathF.Sin(u*Mathf.Tau)*1.18f;
        }
        FurnaceShot(c,Places[m].Lerp(c.Source,.11f),11.38f,8.67f,1.78f);
        HcCharge(f,c,hand,KilnRed,KilnGold,.22f);
        HcWake(f,"Scorch",HcBend(hand,begin,-x*.87f),.046f,.176f,8,.9f,KilnRed,BasaltGlass);
        var st=new SurfaceTool();st.Begin(Mesh.PrimitiveType.TriangleStrip);
        for(int i=0;i<=88;i++){
            float u=i/88f;
            var tangent=(Path(u+.001f)-Path(u-.001f)).Normalized();
            var bank=SZ.Cross(tangent);
            float radius=1.19f+.22f*MathF.Sin(u*18)+.42f*u;
            for(int k=-1;k<=1;k+=2){
                st.SetUV(new Vector2(u,(k+1)*.5f));
                st.AddVertex(Path(u)+bank*radius*k+SZ*.125f);
            }
        }
        var river=st.Commit();st.Dispose();
        var liquid=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/lava_track.gdshader")}.Worn();
        f.Frame.AddChild(new MeshInstance3D{Mesh=river,MaterialOverride=liquid,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        f.TreeExiting+=()=>{river.Dispose();liquid.Dispose();};
        f.Rig=(_,t)=>liquid.SetShaderParameter("age",t);
        var front=HcTour(f,"Flow",t=>Path(Math.Clamp((t-.208f)/1.322f,0,1))+SZ*.23f,0,1.63f);
        HcLamp(front,c,KilnRed,6.47f,4.32f,.16f,1.69f);
        var fire=Brief(On(f.Light("Head",begin+SZ*.23f,2.1f,KilnGold,Surface.Flame,.91f),front),.204f,1.46f);
        fire.Sparks=(KilnGold,46,2.32f,.91f);
        for(int j=1;j<=26;j++){
            float u=j/27f;
            var bank=SZ.Cross(Path(u+.01f)-Path(u-.01f)).Normalized()*(j%2==0?1:-1);
            var p=Path(u)+bank*(.69f+.23f*u);
            float start=.208f+1.322f*u,stop=1.76f+.73f*(1-u);
            var crust=K9Rise(f,"Fault",p,1.04f,start,.13f,stop,.16f);
            var edge=On(f.Add("Uplift",Shape.BevelBlock,p,.51f+.34f*(j%3),.53f+.21f*(j%4),BasaltGlass,Surface.Masonry,new(14,j*33,25)),crust);
            edge.Natural=true;
            Brief(f.Light("Lava",p-bank*.32f+SZ*.23f,1.61f,KilnRed,Surface.Flame,.87f),start,.326f).Travel=SZ*(j%4*.32f);
            if(j%3==0){
                var ash=Brief(f.Light("Sultry air",p,2.26f,BasaltGlass,Surface.Smoke,.68f),start,.871f);
                ash.Travel=SZ*1.38f-x*.42f;ash.Blend=Blend.Alpha;
            }
        }
        var crater=c.Stage(1.323f,c.Centre);crater.Tone=null;crater.Lasts(1.47f);
        Ground(crater,foot,4.41f,KilnRed,BasaltGlass,false,1.47f);
        for(int j=0;j<13;j++){
            var r=x.Rotated(SZ,j*Mathf.Tau/13);
            float h=2.43f+MathF.Cos(j*4)*.79f-1.23f*r.Dot(face);
            var root=foot+r*.62f;
            var geyser=K9Rise(f,"Fountain",root,h+.75f,1.47f+.01f*j,.19f,1.87f+.012f*j,.36f);
            var tip=r*(1.15f+.11f*(j%3))+SZ*h;
            Forged(f,geyser,"Lava",[-SZ*.63f,SZ*.51f,SZ*h*.71f+r*.29f,tip,tip+r*.46f-SZ*.32f],SZ.Cross(r),'J',.39f,KilnRed,Surface.Mint);
            var streak=On(f.Streak("Flare",root+SZ*.23f+face*.28f,root+tip,.81f,KilnGold,.95f),geyser);
            streak.Sparks=(KilnRed,14,1.38f,.61f);
            Brief(On(f.Light("Crest",root+tip,2.4f,KilnRed,Surface.Flame,.85f),geyser),1.58f,.59f);
        }
        HcBurst(c,HcWorld(m),1.6f,2.19f,25);
        Kits.Particles(this,133,"impact",3,7,Places[m]+Vector3.Up,c.Clock.Real(1.6f),c.K,c.Tone);
        Brief(f.Light("Breach",chest,5.38f,KilnGold,Surface.Starburst,.94f),1.569f,.37f);
        Slivers(f,chest,x,2.36f,22,BasaltGlass,1.6f,.28f);
        if(KilnStudy?.Success==true)VenomDrops(f,foot+face*.61f,x,1.98f,2.74f);
        return .22f;
    }
    float SteamVessels(Casting c)
    {
        c.Beats(.71f,.96f,1.74f,2.77f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(3.51f);
        var face=HcCam(c);var x=SZ.Cross(face);var (a,d,_)=HcFrame(c);
        var water=new Color("54d6e9");var dark=new Color("182835");var brass=new Color("bf7843");
        FurnaceShot(c,c.Centre,6.79f,13.64f,1.69f,.91f);
        HcCharge(f,c,a,water,KilnRed,.78f);
        var hearth=HcGrow(f.Ovoid("Coal",a,SZ,.78f,1.1f,KilnRed,Surface.Plasma),.08f,.3f,.831f);
        hearth.Sparks=(KilnGold,34,1.38f,.7f);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i];float sign=i%2==0?1:-1;
            var foot=HcFoot(c,m);
            var p=foot+face*.64f+x*.83f*sign+SZ*.71f;
            var start=a+x*sign*1.61f+SZ*1.31f;
            Vector3 Whirlpool(float t)=>a.Lerp(start,t)+face.Rotated(x,t*Mathf.Tau*1.5f)*MathF.Sin(Mathf.Pi*t)*1.39f;
            HcWake(f,"Steam",Whirlpool,.16f,.395f,17,1.24f,water,dark);
            var jet=HcRide(f,"Water",Whirlpool,0,.16f,.395f);
            HcSpan(On(f.Ovoid("Spray",a,SZ,.67f,.63f,water,Surface.Plasma),jet),.172f,.64f);
            var arc=HcBend(start,p,x*sign*.88f+SZ*(1.87f+.56f*i));
            var bubble=HcRide(f,"Suspended boiler",arc,0,.96f,.64f);
            bubble.Hinge=face;bubble.Turn.AddRange([(.46f,84*sign),(.89f,0),(1.47f,sign*353),(1.6f,sign*360)]);
            bubble.Sizes.AddRange([(0,.01f),(.43f,.01f),(.77f,1.33f),(1.44f,1.21f),(1.6f,.82f),(1.72f,.97f)]);
            HcLamp(bubble,c,water,4.41f,2.06f,.43f,1.87f);
            var envelope=HcSpan(On(f.Ovoid("Boiling membrane",start,SZ,1.9f,1.96f,water,Surface.Plasma,.38f),bubble),.434f,1.71f,.17f);
            envelope.Sparks=(water,28,1.87f,.48f);
            envelope.UvScroll=new(.71f,1.73f);
            Piece Seat(Piece piece,float t){
                // The armed state stays until the preview is unloaded. The timer
                // belongs to the recipient and does not advance on this cast.
                var b=On(piece,bubble);b.StartAt=t;b.FadeOut=0;
                return b;
            }
            if(KilnStudy?.Success==true){
                Seat(f.Ovoid("Tank",start,SZ,1.21f,1.47f,dark,Surface.Runestone),.59f);
                foreach(float z in new[]{-.4f,.36f}){
                    var band=Seat(f.Add("Brass hoop",Shape.Torus,start+SZ*z,1.07f,1.07f,brass,Surface.Bronze),.61f);
                    band.Thickness=.094f;band.Segments=22;
                }
                Seat(f.Limb("Valve",start+SZ*.51f,start+SZ*.86f,.34f,brass,Surface.Bronze),.67f);
                for(int n=-1;n<=1;n+=2){
                    var q=start+face*.61f+x*n*.235f;
                    Seat(f.Ovoid("Timer rivet",q,face,.432f,.204f,brass,Surface.Bronze),.66f);
                    var pip=Seat(f.Ovoid("Armed",q+face*.14f,face,.304f,.117f,KilnGold,Surface.Mint),1.612f+.082f*n+.083f);
                    pip.GrowFrom=.1f;pip.Duration=.124f;
                    Brief(On(f.Light("Latch",q+face*.15f,.83f,KilnGold,Surface.Spark,.84f),bubble),pip.StartAt,.245f);
                }
            }
            HcWake(f,"Boiling",arc,.96f,.64f,15,1.13f,water,Colors.White);
            for(int k=0;k<9;k++){
                float t=1.559f+.036f*k;
                var steam=Brief(f.Light("Steam release",p+SZ*.71f,1.63f,Colors.White,Surface.Smoke,.435f),t,.747f);
                steam.Travel=SZ*(1.82f+.37f*(k%3))+x*sign*(.32f+.18f*k);
                steam.SpinDegreesPerSecond=sign*118;
            }
        }
        return .96f;
    }
    float SearingWind(Casting c)
    {
        c.Beats(.76f,1.13f,1.79f,2.72f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.72f);
        var (hand,d,_)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var ash=new Color("66514a");var air=new Color("85edce");
        var tail=HcFoot(c,c.Who.Id)+face*.43f+SZ*.14f;
        var baseAt=tail.Lerp(Vector3.Zero,.51f);
        var axis=(HcFoot(c,c.Marks[0])-HcFoot(c,c.Marks[^1])).Normalized();
        if(axis.LengthSquared()<.1f)axis=x;
        if(axis.Dot(x)<0)axis=-axis;
        FurnaceShot(c,c.Centre,7.47f,13.11f,1.49f,.48f);
        HcCharge(f,c,hand,air,KilnGold,.66f);
        foreach(int k in new[]{-1,1}){
            var gust=HcBend(tail,baseAt+axis*k*(c.Spread+1.52f),x*k*1.44f+SZ*.53f);
            HcWake(f,"Sweep",gust,.09f,.61f,16,1.71f,air,ash);
            var eddy=HcRide(f,"Dry wind",gust,0,.09f,.61f);
            HcSpan(On(f.Light("Cinder",tail,1.71f,KilnGold,Surface.Spark,.92f),eddy),.11f,.75f).Sparks=(air,27,1.27f,.56f);
        }
        for(int i=-7;i<=7;i++){
            float u=i/7f;
            var start=baseAt+axis*u*(c.Spread+1.64f);
            var end=axis*u*(c.Spread+1.63f);
            float h=3.11f+.63f*MathF.Sin(i*2.4f)+.71f*(1-u*u);
            float rise=.38f+.27f*Math.Abs(u);
            Vector3 Curl(float t,int k){
                float gather=Mathf.SmoothStep(rise,rise+.4f,t);
                float press=Mathf.SmoothStep(1.13f+.137f*Math.Abs(u),1.6f,t);
                float breakUp=Mathf.SmoothStep(1.604f,2.32f,t);
                float a=k*(t*7.6f+i*.47f+MathF.Sin(41*i)*1.34f);
                return start.Lerp(end,press)+d*((.67f+.31f*MathF.Sin(i*5.724f))*MathF.Cos(a)*gather+breakUp*2.81f)
                    +SZ*(.24f+gather*(h*(k==1?.78f:.31f)+.67f*MathF.Sin(a))*(1-.84f*breakUp))
                    +axis*(k*.47f*breakUp);
            }
            foreach(int k in new[]{-1,1}){
                var cloud=HcTour(f,"Tumbling ash",t=>Curl(t,k),0,2.34f);
                var soot=HcSpan(On(f.Light("Soot",cloud.Origin,2.91f,k==1?ash:BasaltGlass,Surface.Smoke,.79f),cloud),rise,2.28f+.11f*u,.6f);
                soot.FadeIn=.281f;soot.Blend=Blend.Alpha;soot.SpinDegreesPerSecond=146*k;
                var fire=HcSpan(On(f.Light("Rolling flame",cloud.Origin+face*.49f,2.47f,k==1||i%3!=1?KilnRed:KilnGold,Surface.Flame,.56f),cloud),1.12f+.22f*Math.Abs(u),1.98f,.36f);
                fire.FadeIn=.21f;fire.SpinDegreesPerSecond=k*69;
                if(i%2==0)fire.Sparks=(KilnRed,22,1.22f,.51f);
                var grit=On(f.Limb("Char",cloud.Origin+face*.66f+x*.52f*MathF.Cos(i*18+k),cloud.Origin+face*.67f+SZ*(.187f+.19f*MathF.Sin(i*14+k)),.069f,ash,Surface.Masonry,kind:Shape.Cone),cloud);
                HcSpan(grit,rise+.03f,2.15f,.28f);grit.SpinDegreesPerSecond=271*k;
                if(i%5==0&&k==1)HcLamp(cloud,c,KilnRed,5.1f,2.09f,1.15f,1.91f);
            }
            var path=HcTour(f,"Bow",t=>start.Lerp(end,Mathf.SmoothStep(1.12f+.09f*Math.Abs(u),1.6f,t)),0,1.68f);
            var root=path.Origin;
            path.Hinge=axis;path.Turn.AddRange([(.71f,-29),(1.2f,9),(1.57f,42)]);
            var tongue=On(f.Streak("Jet",root+SZ*.32f,root+SZ*h+d*.69f,.91f,KilnRed,.93f),path);
            HcSpan(tongue,1.093f+.14f*Math.Abs(u),1.724f,.11f);tongue.FadeIn=.24f;
            var flake=f.Add("Ash fall",Shape.FacetedBlade,end+SZ*h,.086f,.19f,BasaltGlass,Surface.Masonry,new(4,18*i,0));
            HcSpan(flake,1.591f,2.57f,.21f);flake.SpinDegreesPerSecond=i*73;
            Arc(flake,end+SZ*h,end+d*2.76f+SZ*.06f,.46f,10);flake.Duration=.91f;
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);var foot=HcFoot(c,m);
            Brief(f.Light("Sear",p,3.94f,KilnGold,Surface.Starburst,.97f),1.57f,.35f);
            HcBurst(c,HcWorld(m),1.6f,1.23f,11);
            if(KilnStudy is not {Success:true} state)continue;
            if(!(m==state.Host))for(int k=0;k<3;k++){
                var slow=Brief(f.Floor("Drag",foot+SZ*(.14f+.23f*k),2.64f-k*.37f,air,Surface.Accretion,.93f),1.736f+.068f*k,.83f);
                slow.SpinDegreesPerSecond=-164+k*43;
            }
        }
        return .64f;
    }
    float BurningFuse(Casting c)
    {
        c.Beats(.62f,.89f,1.78f,2.73f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(3.56f);
        var (hand,_,_)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0];
        var p=HcChest(c,m)+face*.5f;
        var ink=new Color("4d1a38");
        FurnaceShot(c,Places[m],6.11f,11.84f,.81f,1.23f);
        HcCharge(f,c,hand,KilnGold,Colors.White,.89f);
        var spine=HcBend(hand,p,face*2.81f+SZ*1.31f+x*3.77f);
        Vector3 Strand(float t,int sign){
            var n=(p-hand).Normalized();
            float width=MathF.Pow(MathF.Max(0,MathF.Sin(t*Mathf.Pi)),.64f)*.803f;
            return spine(t)+SZ.Rotated(n,sign*Mathf.Pi+t*18.85f)*width*(sign==0?1:.79f);
        }
        Brief(f.Light("Ignition",hand,3.34f,KilnGold,Surface.Spark,.97f),.063f,.84f).Sparks=(KilnGold,46,1.25f,.79f);
        for(int j=0;j<37;j++){
            float u=j/37f;float alive=.105f+.712f*u;
            for(int k=0;k<2;k++){
                float burn=.89f+.71f*u+.047f*k;
                var a=Strand(u,k);var b=Strand((j+1)/37f,k);
                HcGrow(f.Limb("Braided wick",a,b,k==0?.185f:.143f,k==0?KilnGold:ink,k==0?Surface.Mint:Surface.Runestone),alive,.08f,burn+.037f,.028f);
                if(k==0)HcSpan(f.Streak("Lit braid",a,b,.451f,KilnRed,.69f),alive,burn+.013f,.04f);var glare=Brief(f.Streak("Coil",a,b,k==0?.46f:.32f,k==0?KilnGold:KilnRed,.98f),burn-.074f,.237f);
                glare.Travel=(a-spine(u))*.53f;
                if(j%3==0){
                    var spark=Brief(f.Light("Spitting wire",a,1.39f,KilnRed,Surface.Flame,.96f),burn,.27f);
                    spark.Travel=x*(k==0?1:-1)*.81f+SZ*.91f;
                }
            }
        }
        var flame=HcTour(f,"Racing match",t=>Strand(Math.Clamp((t-.89f)/.71f,0,1),0),0,1.63f);
        HcLamp(flame,c,KilnGold,6,3.45f,.39f,1.71f);
        var star=Brief(On(f.Light("White coal",hand,2.38f,Colors.White,Surface.Starburst,.98f),flame),.823f,.857f);
        star.Sparks=(KilnGold,78,2.37f,.83f);
        HcWake(f,"Spiral smoke",u=>Strand(u,0),.89f,.71f,26,.91f,KilnRed,ink);
        Brief(f.Light("Spark struck",p,4.38f,KilnGold,Surface.Starburst,.98f),1.569f,.33f);
        HcBurst(c,HcWorld(m),1.6f,1.68f,13);
        Slivers(f,p,x,1.9f,19,KilnRed,1.6f,.147f);
        var q=p+SZ*1.35f-x*.94f;
        var dial=f.Hub("Delay",q);
        dial.Hinge=face;dial.Turn.AddRange([(1.71f,0),(2.35f,360)]);
        for(int j=0;j<11;j++){
            var r=SZ.Rotated(face,Mathf.Tau*j/12);
            HcGrow(f.Limb("Clock tooth",q+r*.77f,q+r*(j%3==0?1.16f:1.01f),.139f,KilnGold,Surface.Mint),1.645f+.021f*j,.093f,2.52f,.17f);
        }
        HcGrow(On(f.Limb("Turn stolen",q,q+SZ*.83f,.19f,KilnGold,Surface.Mint,kind:Shape.Cone),dial),1.716f,.1f,2.49f);
        var charge=p+face*.23f;
        var core=f.Ovoid("Primed",charge,SZ,.88f,.97f,ink,Surface.Runestone);
        core.StartAt=1.6f;core.GrowFrom=.1f;core.Duration=.132f;core.FadeOut=0;
        var wick=f.Limb("Short fuse",charge,charge+SZ*.65f+x*.33f,.16f,KilnRed,Surface.Bronze);
        wick.StartAt=1.66f;wick.FadeOut=0;
        var sparkEnd=f.Light("One turn",charge+SZ*.65f+x*.33f,1.41f,KilnGold,Surface.Starburst,.94f);
        sparkEnd.StartAt=1.72f;sparkEnd.FadeOut=0;sparkEnd.Sparks=(KilnRed,9,.61f,.28f);
        return .89f;
    }
    float Backburn(Casting c)
    {
        c.Beats(.56f,1.11f,1.81f,2.73f);
        if(KilnStudy is not {Success:true} state)return 1.11f;
        int m=state.Host;FurnaceShot(c,Places[m],6.63f,12.21f,.84f,1.12f);
        var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,m);var (a,_,_)=HcFrame(c);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.73f);
        var green=new Color("c4fc66");var night=new Color("432147");var ember=new Color("fa3e79");
        var q=p+SZ*.98f+face*.32f;
        var drop=HcSpan(f.Ovoid("Spent dose",q,SZ,.79f,.91f,green,Surface.Mint),0,.35f,.052f);
        drop.Sizes.AddRange([(0,.56f),(.24f,1.12f),(.34f,.045f)]);
        Brief(f.Light("Last toxin",q,2.28f,green,Surface.Smoke,.89f),.01f,.48f);
        Brief(f.Light("Pop",q,1.97f,green,Surface.Starburst,.99f),.291f,.22f).Sparks=(green,28,.71f,.45f);
        var stolen=HcBend(q,a,face*1.85f+SZ*1.24f);
        HcWake(f,"Spent vapor",stolen,.327f,.49f,17,1.31f,green,night);
        var soul=HcRide(f,"Inhale",stolen,0,.327f,.49f);
        HcLamp(soul,c,green,4.31f,1.63f,.3f,.79f);
        HcSpan(On(f.Ovoid("Last breath",q,SZ,.54f,.62f,green,Surface.Plasma),soul),.334f,.842f);
        HcCharge(f,c,a,night,ember,1.1f);
        var front=HcBend(a,p,face*1.38f+SZ*.84f);
        var spark=HcRide(f,"Flashback",front,0,1.11f,.306f);
        HcLamp(spark,c,ember,5.13f,3.29f,.779f,1.76f);
        for(int k=0;k<7;k++){
            var r=x.Rotated(SZ,k*Mathf.Tau/7);
            var tongue=On(f.Limb("Inverted flame",a+r*.53f+SZ*.75f,a-r*.21f-SZ*1.02f,.58f,k%2==0?night:ember,Surface.Mint,kind:Shape.Cone),spark);
            HcGrow(tongue,.711f+k*.041f,.161f,1.594f,.099f);
            Brief(On(f.Light("Fire",a+r*.53f,1.51f,ember,Surface.Flame,.83f),spark),.846f+k*.028f,.68f).Sparks=(ember,13,1.42f,.49f);
        }
        HcWake(f,"Black draft",front,1.11f,.31f,22,1.38f,ember,night);
        for(int j=0;j<17;j++){
            var r=SZ.Rotated(face,Mathf.Tau*j/17);
            var far=p+r*(2.22f+.34f*MathF.Cos(j*7))+.44f*face;
            if(far.Z<.2f)far.Z=.2f;
            var seam=HcBend(far,p,face.Cross(r)*.96f);
            float go=1.31f+.06f*MathF.Sin(j*8);
            var swallow=HcRide(f,"Reverse draft",seam,0,go,1.6f-go);
            var piece=HcSpan(On(f.Light("Collapse",far,2.21f,night,Surface.Smoke,.88f),swallow),go-.064f,1.69f);
            piece.Blend=Blend.Alpha;piece.FadeIn=.097f;
            HcSpan(On(f.Streak("Cinder",far,far+r*.69f,.52f,ember,.93f),swallow),go,1.62f,.065f);
        }
        Brief(f.Light("Implosion",p,4.74f,ember,Surface.Starburst,.97f),1.584f,.264f);
        HcBurst(c,HcWorld(m),1.6f,1.28f,8);
        for(int j=-4;j<=4;j++){
            var dust=Brief(f.Light("Ash",p+x*j*.29f,1.48f,night,Surface.Smoke,.68f),1.653f+.037f*Math.Abs(j),.76f);
            dust.Blend=Blend.Alpha;dust.Travel=-SZ*.72f+face*.32f;
        }
        return 1.11f;
    }
}
