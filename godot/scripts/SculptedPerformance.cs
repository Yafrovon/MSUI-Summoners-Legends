using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    // A performance controls the preview root, never the formation slot.
    // The clip player on the child still handles the skeleton and the release.
    void Perform(Casting c,float until,Func<float,Vector3> travel,Func<float,Basis> pose,Func<float,bool>? visible=null)
    {
        var actor=Figures[c.Who.Id];
        var initial=actor.Transform;
        var mark=actor.GetChild<Node3D>(1);
        bool circle=mark.Visible;
        var track=actor.CreateTween();
        track.TweenMethod(Callable.From<float>(seconds=>{
            float t=c.Clock.Map(seconds);
            actor.Position=travel(t);
            actor.Basis=pose(t)*initial.Basis;
            mark.Visible=circle&&(actor.Position-c.Source).LengthSquared()<.035f;
            if(visible!=null)actor.Visible=visible(t);
        }),0f,c.Clock.Real(until),c.Clock.Real(until));
        track.TweenCallback(Callable.From(()=>{actor.Transform=initial;mark.Visible=circle;actor.Visible=true;}));
    }
    static float Ease(float t,float a,float b)=>Mathf.SmoothStep(a,b,t);
    static float Crest(float u)=>MathF.Sin(MathF.PI*Math.Clamp(u,0,1));
    static void Seat(Piece hub,float t,float start,float held,float drop,float end,Basis basis)
    {
        float k=Ease(t,start,held)*(1-Ease(t,drop,end));
        hub.Node.Basis=basis.Scaled(Vector3.One*Math.Max(.0001f,k));
    }
    static void Slivers(Sculpt f,Vector3 from,Vector3 dir,float radius,int n,Color tone,float at,float size=.17f)
    {
        for(int j=0;j<n;j++){
            var r=dir.Rotated(SZ,2.4f*j);
            var to=from+r*radius*(.54f+.46f*(j%4)/3)+dir*.36f;
            var chip=Brief(f.Add("Chips",Shape.BevelBlock,from,size*(.56f+j%3*.32f),size*(1.21f+j%2*.75f),
                tone,Surface.Masonry),at+.007f*j,.56f+.026f*(j%4),.12f);
            Arc(chip,from,to with {Z=.09f},.48f+.21f*(j%5),9);
            chip.Natural=true;chip.SpinDegreesPerSecond=275+j*24;
        }
    }
    static void Scored(Sculpt f,string name,Vector3[] path,float width,Color color,float at,float span,float life,Surface surface=Surface.Mint)
    {
        for(int j=1;j<path.Length;j++){
            float when=at+span*(j-1)/(path.Length-1);
            var section=f.Limb(name,path[j-1],path[j],width,color,surface);
            section.Natural=true;
            HcGrow(section,when,.044f,when+life,.11f);
        }
    }
    static void Vane(Sculpt f,Piece hub,string name,Vector3[] path,Vector3 normal,float width,Color tint,Surface surface=Surface.Carving)
        =>Forged(f,hub,name,path,normal,'K',width,tint,surface);
    static Piece Rim(Sculpt f,Piece hub,Vector3 delta,Vector3 axis,float diameter,float thickness,Color tint,int n=24)
    {
        var p=On(f.Add("Rim",Shape.Torus,hub.Origin+delta,diameter,diameter,tint,Surface.Bronze,Aim(axis)),hub);
        p.Thickness=thickness;p.Segments=n;p.Natural=true;return p;
    }
    static Piece ShotLight(Sculpt f,Casting c,Piece parent,Vector3 offset,Color light,float at,float end,float scale=1)
    {
        var core=On(f.Light("Heart",parent.Origin+offset,scale,light,Surface.Plasma,.8f),parent);
        HcSpan(core,at,end);
        core.Sparks=(light,17,1.17f,.69f);
        HcLamp(parent,c,light,3.35f*scale,1.98f,at,end);
        return core;
    }
}
