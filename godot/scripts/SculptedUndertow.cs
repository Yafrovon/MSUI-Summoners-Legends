using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    // Choreography belongs to these two studies. Leave fast turns in the
    // tactical view and always restore the exact starting transform.
    void GiantLens(Casting c,bool undertow)
    {
        if(c.Clock.Fast)return;
        var opening=Camera.Transform;
        var sun=GetChildren().OfType<DirectionalLight3D>().FirstOrDefault();
        float energy=sun?.LightEnergy??1;
        var tint=sun?.LightColor??Colors.White;
        var cold=new Color("a6b6fe").Worn();
        var across=(c.Source-c.Centre).Normalized();
        var line=opening.Basis.Z;
        line.Y=0;line=line.Normalized();
        float hit=c.Contact;
        float finish=hit+(undertow?.99f:.74f);
        var pan=CreateTween();
        pan.TweenMethod(Callable.From<float>(seconds=>{
            float t=c.Clock.Map(seconds);
            float focus=Mathf.SmoothStep(0,hit*(undertow?.41f:.8f),t)*(1-Mathf.SmoothStep(hit+(undertow?.21f:.11f),finish,t));
            float pull=Mathf.SmoothStep(hit-1.31f,hit-.22f,t);
            float throwBack=Mathf.SmoothStep(hit-.036f,hit+.14f,t);
            var centre=c.Centre+across*(undertow?c.Source.DistanceTo(c.Centre)*.81f*(1-pull):1.52f);
            var target=centre+Vector3.Up*(undertow?1.38f+.58f*pull:1.29f);
            float depth=undertow?10.87f-pull*1.56f+throwBack*1.46f:12.04f;
            var position=target+line*depth+Vector3.Up*(undertow?4.1f-.91f*pull:6.44f)
                +line.Cross(Vector3.Up)*(undertow?1.81f-3.11f*pull:.74f);
            var desired=new Transform3D(Basis.Identity,position).LookingAt(target,Vector3.Up);
            Camera.Transform=opening.InterpolateWith(desired,focus);
            if(undertow&&sun!=null){
                sun.LightEnergy=energy*(1-.59f*focus);
                sun.LightColor=tint.Lerp(cold,focus);
            }
        }),0f,c.Clock.Real(finish),c.Clock.Real(finish));
        pan.TweenCallback(Callable.From(()=>{
            Camera.Transform=opening;
            if(sun!=null){sun.LightEnergy=energy;sun.LightColor=tint;}
        }));
    }

    void Abyss(Casting c,Sculpt f,Vector3 near,Vector3 side)
    {
        var material=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/drowned_gate.gdshader")}.Worn();
        var sea=new QuadMesh{Size=new Vector2(10.3f,10.3f)};
        f.Frame.AddChild(new MeshInstance3D{Mesh=sea,Position=SZ*.132f,MaterialOverride=material,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        f.TreeExiting+=()=>{material.Dispose();sea.Dispose();};
        // The rim must touch the actual floor. The tall tips fold inwards,
        // so a static bounding-box fit would lift the feet of the arms.
        f.Rig=(_,t)=>{
            float tide=Mathf.SmoothStep(.35f,.98f,t)*(1-Mathf.SmoothStep(1.8f,2.37f,t));
            material.SetShaderParameter("age",t);
            material.SetShaderParameter("tide",tide);
            material.SetShaderParameter("strike",Mathf.SmoothStep(1.43f,1.89f,t));
        };
        var deep=new Color("202047");var blue=new Color("145575");var edge=new Color("54ffef");
        var gold=new Color("f09c39");
        // The outer arms breach first. The cuffed arm rises behind the
        // prisoner, uncoils above them, then plunges straight down.
        for(int k=0;k<3;k++){
            int sign=k==1?-1:1;
            bool high=k==2;
            var outboard=side*sign;
            var root=high?-near*1.63f:outboard*2.03f+near*.18f;
            var arm=f.Hub("Arm of the deep",root);
            float delay=high?.78f:.55f+.125f*k;
            var curve=high?new Vector3[]{
                -SZ*.58f,-side*.46f+SZ*1.1f,-side*.37f+SZ*2.26f,
                side*.59f+SZ*3.17f,side*.64f+SZ*4.1f,-side*.29f+SZ*4.63f,
                -side*1.26f+SZ*4.21f,-side*1.32f+SZ*3.65f,-side*.94f+SZ*3.46f
            }:new Vector3[]{
                -SZ*.64f,outboard*.31f+SZ*.45f,outboard*.74f+SZ*1.38f,
                outboard*.53f+SZ*2.29f,-outboard*.28f+SZ*2.97f,
                -outboard*1.03f+SZ*2.77f,-outboard*1.41f+SZ*2.07f,
                -outboard*1.03f+SZ*1.72f,-outboard*.76f+SZ*1.95f
            };
            Vector3 At(float u){
                float q=Math.Clamp(u,0,1)*(curve.Length-1);
                int i=Math.Min((int)q,curve.Length-2);
                return curve[i].CubicInterpolate(curve[i+1],curve[Math.Max(i-1,0)],curve[Math.Min(i+2,curve.Length-1)],q-i);
            }
            arm.Animate=(p,t)=>{
                float rise=Mathf.SmoothStep(delay,high?1.26f:1.13f,t);
                float snap=Mathf.SmoothStep(high?1.31f:1.21f,1.475f,t);
                float sink=Mathf.SmoothStep(1.52f,high?1.86f:2.05f,t);
                float fold=high?.21f:sign*(.53f*(1-rise)+.58f*snap-.19f);
                float bend=high?-.66f*snap:.22f*MathF.Sin(7*t+delay*6);
                float breadth=.001f+.999f*rise;
                p.Node.Position=root-SZ*((1-rise)*1.02f+sink*4.77f)-outboard*(snap*(high?.38f:.32f));
                var posture=new Basis(near,fold)*new Basis(side,bend);
                p.Node.Basis=posture.Scaled(new Vector3(breadth,breadth,breadth*(1-.36f*snap)));
            };
            Forged(f,arm,"Mantle",curve,near,'H',.772f,deep,Surface.Mint);
            var band=Enumerable.Range(0,19).Select(i=>At(i/18f)+near*(.49f*(1-i/18f))).ToArray();
            Forged(f,arm,"Ventral ridge",band,near,'H',.45f,blue,Surface.Ivory);
            for(int i=0;i<14;i++){
                float u=.155f+i*.057f;
                float w=MathF.Pow(1-u,.69f);
                var along=(At(u+.02f)-At(u-.02f)).Normalized();
                var offset=along.Cross(near);
                var skin=At(u)+near*(.68f*w);
                foreach(int s in new[]{-1,1}){
                    var spot=root+skin+offset*(s*.21f*w);
                    var cup=On(f.Add("Sucker",Shape.Torus,spot,.387f*w,.387f*w,i%4==1?gold:edge,Surface.Ivory,Aim(near)),arm);
                    cup.Thickness=.37f;cup.Segments=12;
                    On(f.Ovoid("Iridescent cup",spot-near*.03f,near,.234f*w,.116f*w,deep,Surface.Plain),arm);
                }
                if(high&&i is 2 or 4 or 5){
                    var cuff=On(f.Add("Gilt shackle",Shape.Torus,root+At(u),1.8f*w,1.8f*w,gold,Surface.Bronze,Aim(along)),arm);
                    cuff.Thickness=.24f;cuff.Segments=28;
                    On(f.Ovoid("Cuff stud",root+skin+near*.19f,near,.36f,.31f,gold,Surface.Bronze),arm);
                }
            }
            for(int i=0;i<16;i++){
                var r=side.Rotated(SZ,i*2.4f);
                var spray=f.Ovoid("Breach",root+r*.34f+SZ*.21f,SZ+r,.115f,.41f,edge,Surface.Ivory);
                Arc(spray,spray.Origin,root+r*1.36f,.56f+.37f*(i%4));
                Brief(spray,delay+.16f+.02f*(i%4),.54f);
            }
            HcLamp(f.Hub("Sea light",root+SZ*.96f+near*.96f),c,edge,4.9f,3.16f,delay,1.97f);
        }
    }
}
