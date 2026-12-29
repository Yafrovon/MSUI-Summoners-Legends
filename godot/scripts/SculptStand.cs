using System.Linq;
using Godot;
namespace ScrollsAndSlots;

// Asks a piece where it will stand at another moment, so ground can be opened under it before it comes.
public partial class Sculpt
{
    /// <summary>True while a piece is being asked where it will stand, rather than shown there.</summary>
    public static bool Asking;
    /// <summary>
    /// Poses one piece, and what it rides on, at a stage second. The next frame poses everything afresh.
    /// The stage's rig is left alone: it moves the hero as well, and can let go of the hero's pose for good.
    /// </summary>
    public void Stand(Piece p,float t)
    {
        if(p.Pivot==null)return;asked.Add(p);
        if(p.Parent!=null)Stand(p.Parent,t);
        float local=Math.Max(0,t-p.StartAt),u=p.Duration>0?Math.Clamp(local/p.Duration,0,1):1;
        var at=p.Path.Count>1?p.PathAt.Count==p.Path.Count?Timed(p.Path,p.PathAt,local):Along(p.Path,u):p.Origin+p.Travel*(1-(1-u)*(1-u));
        p.Pivot.Position=at-(p.Parent?.Origin??Vector3.Zero);
        float degrees=p.SwingDegrees*u+p.SpinDegreesPerSecond*t;
        var basis=degrees==0?p.Rest:p.Rest*new Basis(p.SpinAboutForward||p.Facing==Facing.FaceCamera?X:Y,Mathf.DegToRad(degrees));
        if(p.Turn.Count>0)basis=new Basis(p.Hinge.Normalized(),Mathf.DegToRad(Key(p.Turn,local)))*basis;
        float size=p.Scale*Mathf.Lerp(p.GrowFrom,p.GrowTo,u);if(p.Sizes.Count>0)size*=Key(p.Sizes,local);
        p.Pivot.Basis=basis.Scaled(Vector3.One*Math.Max(.0001f,size));Asking=true;try{p.Animate?.Invoke(p,local);}finally{Asking=false;}
    }
    readonly System.Collections.Generic.HashSet<Piece> asked=[];
    /// <summary>Puts every piece that was asked about back where it belongs now, before the frame is drawn.</summary>
    public void PoseNow(){float now=Now;foreach(var p in asked.ToArray())if(now>=p.StartAt)Stand(p,now);asked.Clear();}
    /// <summary>The stage second at which a piece leaves.</summary>
    public float Leaves(Piece p){float end=p.EndAtDuration?p.StartAt+p.Duration:Length;return p.Parent==null?end:Math.Min(end,Leaves(p.Parent));}
}
