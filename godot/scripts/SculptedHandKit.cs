using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Placing and timing for hand-built cast spells. Nothing here decides what a spell looks like (quality rule 17):
// these say where a thing is and when, and every part is written in the cast itself.
public partial class Valley
{
    // A lobbed course between two points.
    static Func<float,Vector3> HcLob(Vector3 a,Vector3 b,float height)=>u=>a.Lerp(b,u)+SZ*(4*u*(1-u)*height);
    // A course that bends to one side and rises.
    static Func<float,Vector3> HcBend(Vector3 a,Vector3 b,Vector3 bend)=>u=>a.Lerp(b,u)+bend*MathF.Sin(u*MathF.PI);

    // A carrier that appears at the start of a course, waits there, then runs it. Given the way its parts were
    // built to point, it turns to follow the course nose first, rolling if asked. Times are the stage's.
    static Piece HcRide(Sculpt f,string name,Func<float,Vector3> course,float appear,float go,float fly,Vector3? nose=null,float roll=0)
    {
        var at=course(0);var hub=f.Hub(name,at);hub.StartAt=appear;
        hub.Path.Add(at);hub.PathAt.Add(0);hub.Path.Add(at);hub.PathAt.Add(Math.Max(.001f,go-appear));
        for(int j=1;j<=10;j++){hub.Path.Add(course(j/10f));hub.PathAt.Add(go-appear+fly*j/10f);}
        if(nose is Vector3 way){
            way=way.Normalized();
            hub.Animate=(p,t)=>{
                float u=Math.Clamp((t-(go-appear))/fly,0,1);
                var tangent=course(Math.Min(1,u+.04f))-course(Math.Max(0,u-.04f));
                var size=p.Node.Scale;p.Node.Basis=HcTurnTo(way,tangent)*(roll==0?Basis.Identity:new Basis(way,u*roll));p.Node.Scale=size;
            };
        }
        return hub;
    }
    // A carrier that follows any route, given as a place for each second since it appeared, and faces the way it
    // is moving if told which way its parts were built to point.
    static Piece HcTour(Sculpt f,string name,Func<float,Vector3> where,float appear,float until,Vector3? nose=null)
    {
        var hub=f.Hub(name,where(0));hub.StartAt=appear;float span=until-appear;
        int n=Math.Max(2,(int)MathF.Ceiling(span/.03f));
        for(int j=0;j<=n;j++){float t=span*j/n;hub.Path.Add(where(t));hub.PathAt.Add(t);}
        if(nose is Vector3 way){
            way=way.Normalized();var facing=Basis.Identity;
            hub.Animate=(p,t)=>{
                var step=where(Math.Min(span,t+.03f))-where(Math.Max(0,t-.03f));
                if(step.LengthSquared()>1e-5f)facing=HcTurnTo(way,step);
                var size=p.Node.Scale;p.Node.Basis=facing;p.Node.Scale=size;
            };
        }
        return hub;
    }
    // Turns a carrier steadily about an axis, on top of whatever else moves it.
    static void HcSpin(Piece hub,Vector3 axis,float radiansPerSecond)
    {
        var before=hub.Animate;axis=axis.Normalized();
        hub.Animate=(p,t)=>{before?.Invoke(p,t);var size=p.Node.Scale;p.Node.Basis=new Basis(axis,t*radiansPerSecond);p.Node.Scale=size;};
    }
    // GROWTH. A part's Duration drives its growth, its untimed path, its travel and its swing together, so Sprout
    // followed by SpUntil stretches the growing over the part's whole life, and Sprout after SpUntil ends the part
    // when the growing ends. These two grow a part in over a moment and leave its end alone.
    static Piece HcGrow(Piece p,float start,float grow,float end,float fade=.12f,float from=.08f)
    {
        p.StartAt=start;SpUntil(p,end,fade);p.Sizes.Add((0,from));p.Sizes.Add((grow,1));return p;
    }
    static Piece HcSprout(Piece p,float start,float grow,float from=.08f)
    {
        float end=p.StartAt+p.Duration;
        p.StartAt=Math.Max(p.StartAt,start);
        if(p.EndAtDuration)p.Duration=Math.Max(.05f,end-p.StartAt);
        p.Sizes.Add((0,from));p.Sizes.Add((grow,1));return p;
    }
    // A part that is there from one moment to another.
    static Piece HcSpan(Piece p,float from,float to,float fade=.1f){p.StartAt=Math.Max(p.StartAt,from);return SpUntil(p,to,fade);}
    // The flat way from a stage to the camera. The camera stands to one side of the line between the two parties,
    // so a face meant to be seen is built toward this and not toward the enemy (quality rule 19).
    Vector3 HcCam(Casting c){var d=W(Camera.Position-c.Centre);d.Z=0;return d.LengthSquared()>.01f?d.Normalized():SX;}
    // Any flat direction at right angles to another, for rings and fans that should face the camera.
    static Vector3 HcAcross(Vector3 facing)=>facing.Cross(SZ).Normalized();

    // The turn that carries one direction onto another. Finite for every pair (quality rule 16).
    static Basis HcTurnTo(Vector3 from,Vector3 to)
    {
        if(to.LengthSquared()<1e-8f)return Basis.Identity;
        to=to.Normalized();float d=from.Dot(to);
        if(d>.9999f)return Basis.Identity;
        if(d<-.9999f){var side=MathF.Abs(from.Z)<.9f?SZ:SX;return new Basis(from.Cross(side).Normalized(),MathF.PI);}
        return new Basis(from.Cross(to).Normalized(),MathF.Acos(Math.Clamp(d,-1,1)));
    }
    // Where a unit stands on a stage, and the top of its head.
    Vector3 HcFoot(Casting c,int m)=>W(Places[m]-c.Centre);
    Vector3 HcCrown(Casting c,int m)=>W(Places[m]-c.Centre)+SZ*(SpEyes(m)+.3f);
    // The world place of a unit's chest, for HcBurst.
    Vector3 HcWorld(int m,float up=.62f)=>Places[m]+Vector3.Up*(SpEyes(m)*up);
}
