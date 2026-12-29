using System;
using System.Linq;
using Godot;
namespace ScrollsAndSlots;

// A sheet of light that faces the camera is cut in a straight line where it goes into the turf. On a bright flame
// or a thick cloud that line shows. The sheets named here thin out over the last hand's breadth instead.
public partial class Valley
{
    static readonly bool PlainFeather=OS.GetCmdlineUserArgs().Contains("--plain-feather");
    static void Feather(string key,string parts,float rise=.6f)
    {
        string name=BookEffects.ContainsKey(key)?key:"retained:"+key;var plain=BookEffects[name];
        BookEffects[name]=plain with{Build=(v,c)=>{
            float release=plain.Build(v,c);int found=0;
            foreach(var stage in c.Stages)foreach(var p in stage.Pieces)if((p.Facing==Facing.FaceCamera||p.Kind==Shape.Beam)&&p.Blend!=Blend.Solid&&Names(parts,p.Name)){found++;Feathered(p,stage,rise);}
            if(found==0)GD.Print($"FEATHER MISSING {key} {parts}");
            return release;
        }};
    }
    static void Feathered(Piece piece,Sculpt stage,float rise)
    {
        if(PlainFeather)return;
        // Streaks laid end to end are drawn longer, so that they overlap where they fade.
        bool beam=piece.Kind==Shape.Beam;if(beam)piece.Width*=1.9f;
        var before=piece.Animate;bool done=false;
        piece.Animate=(q,l)=>{
            before?.Invoke(q,l);if(done||Sculpt.Asking||q.Material==null)return;done=true;
            q.Material.Shader=GD.Load<Shader>(q.Blend==Blend.Additive?"res://shaders/feather_glow.gdshader":"res://shaders/feather_mask.gdshader");
            q.Material.SetShaderParameter("turf",stage.GlobalPosition.Y);q.Material.SetShaderParameter("rise",rise);if(beam)q.Material.SetShaderParameter("ends",.48f);
        };
    }
    static void FeatherAll()
    {
        // The hatching fire and its warmth sit low over the friend.
        Feather("book:Skarven","Smelt|Hatch|Warmth",.8f);
        // The river's burning front runs half in the ground.
        Feather("book:Kharzul","Head|Lava|Crest|Breach",.5f);
        Feather("book:Zarek","Rolling flame|Soot|Sear",.8f);
        Feather("book:Dawnrock","Gold dust|Lock|Shed",.7f);
        Feather("kind:4:2:DrainLife","Return|Seal",.7f);
        Feather("kind:60","Steam|Sulfur",.5f);
        Feather("book:Ulf","Churn|Lock",.6f);
        Feather("kind:4:1:Rip","Temper|Forge|Iron smoke",.6f);
        Feather("kind:75:0","Grounding",.4f);
        // The rising sun keeps its horizon. Only the warm air round it thins out.
        Feather("catalog:Phoenix:2:New Dawn","Warm sky",.8f);
        Feather("book:Blossom","Withdraw|Sip",.6f);
        Feather("book:Rourke","Tatter|Soot|Coal|Sear",.5f);
        Feather("book:Khasar","Dust",.5f);
        // Frostsaber's drift. The slab that lands on the foe was the last plain white block in it.
        Work("kind:86:1:Pounce",W("Slab|Block",Craft.Frost,"70ccff","f4feff",2.4f,.45f,skin:"6c98bc",second:"345f88"));
    }
}
