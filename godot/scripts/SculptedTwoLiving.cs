using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Rule 58: the object itself is magical. A cast writes its own shader for its own material. This only hands that
// shader the clock and the place of the part it is painted on.
public partial class Valley
{
    // Review aid. TWO_BARE=1 hides every loose light so that the solid subject is judged alone.
    static readonly bool TwoBare=System.Environment.GetEnvironmentVariable("TWO_BARE")=="1";
    static void TwoStrip(Sculpt f)
    {
        if(TwoBare)foreach(var p in f.Pieces)if(p.Blend!=Blend.Solid){p.Unseen=true;p.Sparks=null;}
    }
    // The frame is the joint whose own space the pattern is drawn in, so that the pattern rides the part.
    static void TwoLiving(Piece p,string shader,Piece frame,Action<ShaderMaterial,float> drive)
    {
        var before=p.Animate;Shader? own=null;
        p.Animate=(q,t)=>{
            before?.Invoke(q,t);
            if(q.Material is not {} m)return;
            own??=GD.Load<Shader>($"res://shaders/{shader}.gdshader");
            if(m.Shader!=own){m.Shader=own;m.Worn();}
            m.SetShaderParameter("joint",frame.Node.GlobalTransform.AffineInverse());
            m.SetShaderParameter("clock",t+q.StartAt);
            drive(m,t+q.StartAt);
        };
    }
}
