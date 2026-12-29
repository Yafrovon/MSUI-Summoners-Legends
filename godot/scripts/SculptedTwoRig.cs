using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Joints for bodies that walk. A rig says where a limb is and what it hangs from. What the limb looks like is written in the cast.
public partial class Valley
{
    sealed record TwoLimb(Piece Hub,Func<float,Transform3D> Pose);
    sealed class TwoRig(Sculpt f,float from,float until,Func<float,Transform3D> root)
    {
        public Func<float,Transform3D> Root=>root;
        public TwoLimb Add(string name,TwoLimb? on=null,Vector3 spot=default,Func<float,Basis>? turn=null,Func<float,float>? size=null,Func<float,Vector3>? move=null)
        {
            var parent=on?.Pose??root;
            Transform3D Pose(float t){var b=turn?.Invoke(t)??Basis.Identity;if(size!=null)b=b.Scaled(Vector3.One*Math.Max(.03f,size(t)));return parent(t)*new Transform3D(b,move==null?spot:spot+move(t));}
            var h=f.Hub(name,default);h.StartAt=from;SpUntil(h,until,0);h.Animate=(p,t)=>p.Node.Transform=Pose(t+from);
            return new(h,Pose);
        }
    }
    static Transform3D TwoPose(Vector3 at,Basis lie,float size)=>new(lie.Orthonormalized().Scaled(Vector3.One*Math.Max(.03f,size)),at);
    // Nothing is ever scaled to nothing: its coat is worked out from its own space, and that has to be a space.
    static Vector3 TwoKeep(Vector3 v)=>new(Math.Max(.03f,v.X),Math.Max(.03f,v.Y),Math.Max(.03f,v.Z));
    // The way a path is heading, held within a slope a body can stand on.
    static Vector3 TwoHeading(Func<float,Vector3> at,float t,Vector3 rest,float slope=.6f)
    {
        var d=at(t+.013f)-at(t-.013f);if(d.LengthSquared()<1e-5f)return rest;d=d.Normalized();d.Z=Math.Clamp(d.Z,-slope,slope);return d.Normalized();
    }
    // A length of cord between two moving points. Its thickness and stuff are the cast's own.
    static Piece TwoCord(Sculpt f,string name,float from,float until,Func<float,Vector3> a,Func<float,Vector3> b)
    {
        var h=f.Hub(name,default);h.StartAt=from;SpUntil(h,until,0);
        h.Animate=(p,t)=>{var p0=a(t+from);var p1=b(t+from);var d=p1-p0;if(d.LengthSquared()<1e-6f)d=SX*.001f;p.Node.Position=(p0+p1)*.5f;p.Node.Basis=TwoAlong(d.Normalized(),MathF.Abs(d.Normalized().Z)>.95f?SX:SZ);p.Node.Scale=new Vector3(d.Length(),1,1);};
        return h;
    }
}
