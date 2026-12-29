using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Jungle Stalker. Jungle making, alive in the hand.
public partial class Valley
{
    static void WorkCanopy()
    {
        // A fang that has not stopped hunting. The poison is lit in the tooth and the beads pass it along the thong.
        Work("kind:18:0",
            new Matter("Fang charm",Craft.Fissure,"40ff50","f0ffa0"){Cells=5,Gap=.055f,Way=SX,Base="544a34"},
            new Matter("Thong bead",Craft.Runes,"40ff50","f0ffa0"){Cells=2,Width=.12f,Base="2c1e14"});
        // Tiger, burning. The stripes are the fire and they run from the wrist into the claws.
        Work("kind:18:1:Rip",
            new Matter("Tiger hand",Craft.Grain,"ff6a08","ffe060"){Cells=8,Width=.07f,Gap=.055f,Way=SY,Base="5a3a10",Second="1c1008"});
        // The cane was cut green and is still growing. Sap light climbs it joint by joint as it bends.
        Work("book:Kadjo",
            new Matter("Cane joint",Craft.Stream,"60f020","f0ff90"){Cells=4,Width=.1f,Way=SZ,Base="3c4418"},
            new Matter("Plucked ward",Craft.Crystal,"2098ff","d0f4ff"){Cells=4,Gap=.05f,Base="1c3450"},
            new Matter("Cane hook",Craft.Fissure,"ff5a10","ffd860"){Cells=3,Gap=.06f,Base="3c2c14"},
            new Matter("Cane spray",Craft.Vines,"60f020","f0ff90"){Cells=4,Width=.06f,Base="1e3a14"});
        // The log was a god's drum. Every ring of the grain holds one stroke and the swing lets them all go.
        Work("book:Ruma",
            new Matter("Swinging log",Craft.Grain,"ffa010","fff080"){Cells=8,Width=.05f,Gap=.045f,Way=SX,Base="2e2014"},
            new Matter("Hanging vine",Craft.Stream,"50e030","f0ffa0"){Cells=5,Width=.12f,Way=-SZ,Base="12301a"});
        // Two throats with a light at the bottom. The veins swallow it down in pulses and send it on by the root.
        Work("book:Baku",
            new Matter("Pitcher stem",Craft.Stream,"ff2a90","ffd0e8"){Cells=5,Width=.11f,Way=-SZ,Base="1c3018"},
            new Matter("Pitcher lid",Craft.Grain,"ff2a90","ffd0e8"){Cells=4,Width=.05f,Way=SX,Base="3a0e24"},
            new Matter("Pitcher",Craft.Grain,"ff2a90","ffd0e8"){Cells=7,Width=.05f,Gap=.025f,Inner=.3f,Way=-SZ,Base="3a0e24",Second="244018"});
    }
}
