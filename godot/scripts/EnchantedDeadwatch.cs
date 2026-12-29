using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Risen Watchman. Watch gear that never got the word to stand down.
public partial class Valley
{
    static void WorkDeadwatch()
    {
        // The watchword is cut down every pole. It is passed from hand to hand until the lamp has it.
        Work("kind:73:1:Guard",
            new Matter("Halberd",Craft.Runes,"20c8e0","e0ffff"){Cells=17,Width=.085f,Way=SZ,Base="2a1c18"},
            new Matter("Watch lamp",Craft.Fissure,"40e0ff","f0ffff"){Cells=4,Width=.06f,Gap=.07f,Way=SZ,Base="1c2830",Keeps=true});
        // The names on the lids are read and the dead get up behind them. Cold light in the letters, then in the cracks.
        Work("kind:73:1:Shield",
            new Matter("Tomb lid",Craft.Runes,"58a0ff","e8f4ff"){Cells=8,Width=.075f,Gap=.03f,Inner=.2f,Way=SY,Base="2c323c"});
        // A backbone with the marrow still lit. It jumps from joint to joint down the lash.
        Work("book:Wulfric",
            new Matter("Ward plate",Craft.Crystal,"2090ff","d0ecff"){Cells=3,Gap=.06f,Base="102848"},
            new Matter("Backbone",Craft.Storm,"ff7a18","fff0b0"){Cells=4,Width=.06f,Inner=.2f,Base="4c4030",Keeps=true});
    }
}
