using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Felhound Keeper. Kennel iron and hide with fel burning in it.
public partial class Valley
{
    static void WorkFelpack()
    {
        // Horn splits when fel is kept in it too long. This one has been kept very long.
        Work("kind:14:0",
            new Matter("Horn yoke",Craft.Fissure,"58ff10","f0ff80"){Cells=6,Width=.045f,Gap=.03f,Inner=.12f,Way=SZ,Base="4c3c30"});
        // Feelers that taste spells. What they eat goes back down them ring by ring, and it is still glowing.
        Work("kind:14:1:Strip",
            new Matter("Feeler",Craft.Stream,"e030ff","ffd0ff"){Cells=4,Width=.055f,Inner=.15f,Way=-SZ,Base="3a1430"});
        // The kennel mouth is a furnace door. The pack that comes out of it is ember under a burnt hide.
        Work("book:Korgul",
            new Matter("Kennel arch",Craft.Runes,"ff5010","ffd060"){Cells=10,Width=.07f,Gap=.02f,Way=SZ,Base="2c2624"},
            new Matter("Kennel door",Craft.Fissure,"ff5010","ffd060"){Cells=6,Gap=.05f,Way=SZ,Base="2c2624"},
            new Matter("Raiding hound",Craft.Char,"ff5010","ffd060"){Cells=6,Gap=.06f,Way=SX,Base="2a100c",Keeps=true},
            new Matter("Hound's",Craft.Char,"ff5010","ffd060"){Cells=5,Gap=.06f,Base="2a100c",Keeps=true});
        // Straps with a gag spell sewn in. The stitching lights shut, eyelet by eyelet.
        Work("book:Vezran",
            new Matter("Great muzzle",Craft.Weave,"40ffb0","e0fff0"){Cells=6,Width=.06f,Gap=.02f,Way=SX,Base="241410",Second="4a2a1c"});
        // An immunity on a chain. The spikes hold the storm that will be let off when it goes.
        Work("book:Durmak",
            new Matter("Spiked collar",Craft.Storm,"20ffc8","e8fff8"){Cells=6,Width=.06f,Inner=.2f,Base="182420"},
            new Matter("Stake",Craft.Runes,"20ffc8","e8fff8"){Cells=5,Width=.08f,Way=SZ,Base="182420"},
            new Matter("Leash",Craft.Stream,"20ffc8","e8fff8"){Cells=2,Width=.15f,Way=SX,Base="2c3834"});
        // It winds in time as well as rope. Violet runs from the drum down the plait and tightens on the necks.
        Work("book:Xorath",
            new Matter("Windlass",Craft.Grain,"8a30ff","e8c0ff"){Cells=7,Width=.06f,Way=SZ,Base="20161a"},
            new Matter("Drum",Craft.Runes,"8a30ff","e8c0ff"){Cells=6,Width=.07f,Gap=.025f,Base="2c1a18"},
            new Matter("Plaited leash",Craft.Weave,"8a30ff","e8c0ff"){Cells=4,Width=.1f,Way=SX,Base="2c1a18"},
            new Matter("Leash collar",Craft.Runes,"8a30ff","e8c0ff"){Cells=6,Width=.08f,Base="1c2030"});
    }
}
