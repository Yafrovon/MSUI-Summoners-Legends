using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    // Water: the hollow stone is the plug in a rising spout. It drains
    // through the opening at the crest, then falls with all that weight.
    float DeepAnchor(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.91f,hit-.51f,hit+.19f,hit+1.04f);
        GiantLens(c,false);
        var (hand,d,left)=HcFrame(c);
        var near=HcCam(c);var side=SZ.Cross(near);
        var f=c.Stage(0,c.Centre);
        var black=new Color("163443");var stone=new Color("5b7178");var salt=new Color("9ef6f1");
        var gold=new Color("d98733");var sea=new Color("0c73ac");
        var basePoint=-side*2.16f+near*1.74f;
        HcCharge(f,c,hand,sea,salt,.52f);
        HcWake(f,"Flood",HcBend(hand,basePoint,left*.82f),.29f,.42f,17,.79f,salt,sea);
        Ground(f,basePoint,5.49f,black,sea,true,2.61f);
        float Jet(float t)=>Mathf.SmoothStep(.41f,1.02f,t)*(1-Mathf.SmoothStep(1.31f,hit,t));
        Vector3 Location(float t){
            float drop=Math.Clamp((t-hit+.375f)/.375f,0,1);
            float drain=Mathf.SmoothStep(hit+.17f,hit+.59f,t);
            return basePoint.Lerp(-side*.48f+near*.57f,drop*drop)+SZ*(-1.59f+4.22f*Mathf.SmoothStep(.34f,1.07f,t)
                -1.98f*drop*drop-drain*2.23f);
        }
        var anchor=f.Hub("Stone mooring",Vector3.Zero);
        anchor.Animate=(p,t)=>{
            p.Node.Position=Location(t);
            p.Node.Basis=new Basis(near,.28f*MathF.Sin(t*7.8f))*new Basis(side,-.41f)*new Basis(SZ,1.53f*(1-Mathf.SmoothStep(.21f,1.08f,t)));
        };
        var eye=On(f.Add("Hewn granite eye",Shape.Torus,SZ*.34f,1.99f,1.99f,stone,Surface.Masonry,Aim(near)),anchor);
        eye.Thickness=.47f;eye.Segments=9;eye.Natural=true;
        var liner=On(f.Add("Bronze lining",Shape.Torus,SZ*.34f+near*.24f,1.49f,1.49f,gold,Surface.Bronze,Aim(near)),anchor);
        liner.Thickness=.16f;liner.Natural=true;
        foreach(int s in new[]{-1,1}){
            var r=side*s;
            Forged(f,anchor,"Stone foot",[-SZ*.59f-r*.24f,-SZ*.46f+r*.62f,-SZ*.36f+r*1.04f,r*1.83f+SZ*.32f],
                near,'K',.45f,black,Surface.Masonry);
            Forged(f,anchor,"Gold seam",[near*.31f-SZ*.42f,near*.31f+r*1.02f-SZ*.24f,near*.27f+r*1.65f+SZ*.21f],
                near,'P',.068f,gold,Surface.Bronze);
            for(int i=0;i<3;i++){
                var at=r*(.92f+i*.22f)-SZ*(.49f-.092f*i);
                On(f.Limb("Teeth",at,at-SZ*.67f,.27f,stone,Surface.Masonry,kind:Shape.Cone),anchor).Natural=true;
            }
        }
        for(int j=0;j<14;j++){
            float angle=j*MathF.Tau/14;
            var r=side.Rotated(SZ,angle);
            var spout=f.Hub("Spout",basePoint);
            spout.Animate=(p,t)=>{
                float rise=Jet(t);
                p.Node.Basis=new Basis(SZ,t*3.97f).Scaled(new(.65f+.33f*rise,.65f+.33f*rise,MathF.Max(.001f,rise)));
                p.Node.Position-=SZ*(1-rise)*.34f;
            };
            var tip=r*.93f+SZ*(2.3f+.21f*MathF.Sin(5*j));
            Forged(f,spout,"Jet",[r*1.16f,r*.44f+SZ*.85f,tip,tip+r*.68f-SZ*.57f],SZ.Cross(r),
                'V',.35f,j%3==0?salt:sea,Surface.Mint);
            var lip=On(f.Ovoid("Spray",basePoint+tip,r,.16f,.48f,salt,Surface.Ivory),spout);
            lip.Sparks=(salt,7,.85f,.71f);
            var chip=f.Add("Sea glass",Shape.BevelBlock,basePoint+SZ*.29f,.23f,.32f,j%2==0?salt:sea,Surface.Mint);
            chip.SpinDegreesPerSecond=421;
            Arc(chip,chip.Origin,basePoint+r*2.57f,.94f+.25f*(j%4));
            Brief(chip,hit,.51f+.06f*(j%3));
        }
        HcLamp(anchor,c,salt,4.87f,3.11f,.73f,hit+.31f);
        Brief(f.Floor("Impact swell",SZ*.18f,7.52f,salt,Surface.Wave,1.12f),hit-.01f,.59f,.22f);
        HcBurst(c,c.Centre+Vector3.Up*.36f,hit,1.62f,16);
        foreach(var ally in Places.Where(p=>(p.Key<0)==c.Who.Enemy)){
            var plate=HcChest(c,ally.Key)+near*.62f;
            var path=HcBend(Location(hit),plate,SZ*1.17f);
            HcWake(f,"Return current",path,hit,.43f,17,.72f,salt,sea);
            for(int j=-1;j<=1;j++){
                var tile=plate+side*(j*.37f);
                var scale=f.Ovoid("Armor scale",tile+SZ*(.18f*Math.Abs(j)),SZ,.68f,1.14f,j==0?salt:sea,Surface.Mint);
                HcGrow(scale,hit+.43f+.047f*(j+1),.14f,hit+1.05f,.18f);
            }
        }
        return .43f;
    }

    float WeighAnchor(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.76f,hit-.48f,hit+.19f,hit+.94f);
        var (hand,d,left)=HcFrame(c);
        var f=c.Stage(0,c.Centre);
        var jade=new Color("1d8072");var gust=new Color("cdff91");var copper=new Color("b96d27");
        var iron=new Color("122d37");
        // Look into the funnel from above, then follow the stolen light home.
        if(!c.Clock.Fast){
            var original=Camera.Transform;
            var follow=CreateTween();
            follow.TweenMethod(Callable.From<float>(real=>{
                float t=c.Clock.Map(real);
                float focus=Mathf.SmoothStep(.09f,.94f,t)*(1-Mathf.SmoothStep(hit,hit+.71f,t));
                var pivot=c.Centre+Vector3.Up*1.56f-K9Dir(c)*.84f;
                var boom=new Vector3(.51f,5.3f,9.66f).Rotated(Vector3.Up,.35f*t-.51f);
                Camera.Transform=original.InterpolateWith(new Transform3D(Basis.Identity,pivot+boom).LookingAt(pivot,Vector3.Up),focus);
            }),0f,c.Clock.Real(hit+.73f),c.Clock.Real(hit+.73f));
            follow.TweenCallback(Callable.From(()=>Camera.Transform=original));
        }
        var shell=new CylinderMesh{TopRadius=1,BottomRadius=1,Height=1,CapTop=false,CapBottom=false,Rings=28,RadialSegments=40};
        var gale=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/windlass.gdshader")}.Worn();
        gale.SetShaderParameter("pull",new Vector2(-d.X,d.Y));
        f.Frame.AddChild(new MeshInstance3D{Mesh=shell,Basis=new Basis(SX,SZ,-SY),MaterialOverride=gale,
            ExtraCullMargin=6,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        f.TreeExiting+=()=>{gale.Dispose();shell.Dispose();};
        var clock=f.Hub("Wind time",Vector3.Zero);
        clock.Animate=(_,t)=>{
            gale.SetShaderParameter("lift",Mathf.SmoothStep(.45f,1.17f,t));
            gale.SetShaderParameter("snap",Mathf.SmoothStep(hit-.16f,hit+.28f,t));
            gale.SetShaderParameter("age",t);
        };
        HcCharge(f,c,hand,jade,gust,.63f);
        var cone=HcBend(hand,SZ*.31f,left*2.04f+SZ*.63f);
        HcWake(f,"Crosswind",cone,.28f,.5f,16,.81f,gust,jade);
        Ground(f,Vector3.Zero,5.15f,iron,jade,true,2.51f);
        // The foot of the gale comes off the tether at contact. Its crown
        // flicks upwind, carrying a strip of light back towards the hand.
        Vector3 Funnel(float t,float u){
            float lift=Mathf.SmoothStep(.45f,1.17f,t);
            float flick=Mathf.SmoothStep(hit-.16f,hit+.28f,t);
            var lean=-d*(u*u*(1+2.19f*flick));
            float radius=(.82f+u*u*1.91f)*(.46f+.54f*lift);
            var r=left.Rotated(SZ,u*9.72f+t*(5.41f+flick));
            return r*radius+lean+SZ*(.11f+lift*u*3.27f+flick*.53f);
        }
        Rigging(f,29,.43f,hit+.59f,.64f,iron,copper,(t,u)=>{
            float up=Mathf.SmoothStep(.43f,1.23f,t);
            float snap=Mathf.SmoothStep(hit-.06f,hit+.58f,t);
            return Funnel(t,u*up).Lerp(hand,snap*snap);
        });
        for(int i=0;i<9;i++){
            float start=.52f+.042f*i;
            float stride=i*.129f;
            var wind=f.Hub("Shear",Vector3.Zero);
            wind.Animate=(p,t)=>{
                float u=Mathf.PosMod(t*.96f+stride,1f);
                var dir=Funnel(t,u);dir.Z=0;
                float size=Math.Max(.001f,Mathf.SmoothStep(start,start+.27f,t)*(1-Mathf.SmoothStep(hit+.04f,hit+.39f,t))*MathF.Sin(u*MathF.PI));
                p.Node.Position=Funnel(t,u);
                p.Node.Basis=new Basis(SZ,MathF.Atan2(dir.Y,dir.X)).Scaled(Vector3.One*size);
            };
            var blade=Forged(f,wind,"Pressure ribbon",[-SX*1.27f-SY*1.31f-SZ*.31f,-SX*.41f-SY,Vector3.Zero,
                -SX*.21f+SY*.87f+SZ*.29f,-SX*1.3f+SY*1.22f+SZ*.73f],SX,'W',.179f,i%2==0?gust:jade,Surface.Mint);
            blade.Natural=true;
            var flake=On(f.Ovoid("Leaf",Vector3.Zero,SY,.24f,.63f,gust,Surface.Leaf),wind);
            flake.Sparks=(gust,12,1.27f,.79f);
            var streamer=On(f.Streak("Gale crest",-SX*.71f-SY*1.59f-SZ*.45f,SY*.57f,.73f,gust,.91f),wind);
            streamer.Natural=true;
        }
        for(int j=0;j<25;j++){
            var grit=f.Ovoid("Uprooted grit",Vector3.Zero,SZ,.16f,.23f,j%4==0?gust:iron,Surface.Masonry);
            float born=.62f+.031f*j;
            for(int i=0;i<=13;i++)grit.Path.Add(Funnel(born+i*.05f,i/13f));
            Brief(grit,born,.65f);
        }
        var snapLine=HcBend(SZ*1.22f,hand,SZ*1.89f-left*1.32f);
        HcWake(f,"Stolen stride",snapLine,hit,.48f,26,.76f,gust,jade);
        var parcel=HcRide(f,"Wind knot",snapLine,hit,hit,.48f);
        HcLamp(parcel,c,gust,4.22f,2.92f,0,.67f);
        Brief(On(f.Ovoid("Bar spark",snapLine(0),d,.47f,.89f,gust,Surface.Plain,.93f),parcel),hit,.62f);
        HcBurst(c,c.Centre+Vector3.Up*.71f,hit,1.01f,12);
        return .46f;
    }
}
