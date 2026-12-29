using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Plainstrider. Feathers that hold a dawn.
public partial class Valley
{
    static void WorkFarstride()
    {
        // The ruff stands up like a sunrise. Fire goes from the quill to the barb and the loose ones burn as they fall.
        Work("kind:84:0",
            new Matter("Ruff quill",Craft.Grain,"ff4a20","ffd070"){Cells=6,Width=.06f,Gap=.03f,Way=SX,Base="4a1410"},
            new Matter("Loose down",Craft.Char,"ff4a20","ffd070"){Cells=5,Gap=.06f,Base="4a1410"});
        // A spur that was fed on asps. Green comes down the shank under the scales and beads at the hook.
        Work("kind:84:1:Rip",
            new Matter("Strider foot",Craft.Scales,"70f010","f4ff90"){Cells=9,Width=.07f,Gap=.025f,Inner=.2f,Way=-SZ,Base="38240f"},
            new Matter("Leg plume",Craft.Grain,"70f010","f4ff90"){Cells=5,Width=.06f,Way=SX,Base="4a2010"});
        // The neck is as long as the morning. The light travels up it one feather at a time and leaves by the beak.
        Work("book:Peep",
            new Matter("Neck down",Craft.Grain,"ffb818","fffad0"){Cells=4,Width=.06f,Gap=.03f,Way=SZ,Base="5c4a28"},
            new Matter("Reaching head",Craft.Grain,"ffb818","fffad0"){Cells=7,Width=.05f,Gap=.025f,Way=SX,Base="54401c"},
            new Matter("Crest",Craft.Stream,"ffd040","fffce0"){Cells=5,Width=.08f,Way=SX,Base="6a5a30"},
            new Matter("Lost down",Craft.Stream,"ffb818","fffad0"){Cells=5,Width=.08f,Base="5c4a28",Keeps=true});
    }
}
