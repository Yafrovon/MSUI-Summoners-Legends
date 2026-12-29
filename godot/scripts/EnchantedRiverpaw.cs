using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Riverpaw Gnoll. Camp junk that pack magic has got into.
public partial class Valley
{
    static void WorkRiverpaw()
    {
        // Three charms, three hexes. They light in the tines and run down each to its point.
        Work("kind:3:0",
            new Matter("Hay fork",Craft.Runes,"b030ff","f0b0ff"){Cells=13,Width=.07f,Way=SX,Base="26242c",Metal=.4f},
            new Matter("Pack charm",Craft.Char,"b030ff","f0b0ff"){Cells=3,Gap=.07f,Base="5a4c3a"});
        // Supper is the pack's own courage. It glows through the crust and each of them pulls a piece out.
        Work("kind:3:1:Roar",
            new Matter("Roasting spit",Craft.Stream,"ff5a10","ffd860"){Cells=9,Width=.08f,Way=SX,Base="3c2618"},
            new Matter("Haunch",Craft.Char,"ff5a10","ffd860"){Cells=4,Gap=.065f,Way=SX,Base="4a1a10"});
        // Straw and a coat, and a crow's soul between them. The violet is what is standing up.
        Work("book:Riff",
            new Matter("Crow coat",Craft.Weave,"8a38ff","e8c0ff"){Cells=11,Width=.05f,Gap=.03f,Way=-SZ,Base="20281c",Fray=-SZ,Whole=.88f},
            new Matter("Crow head",Craft.Fissure,"8a38ff","e8c0ff"){Cells=4,Gap=.06f,Base="4a3c28"},
            new Matter("Crow hat",Craft.Weave,"8a38ff","e8c0ff"){Cells=6,Width=.05f,Base="2c2018"},
            new Matter("Crow straw",Craft.Stream,"ffa020","fff090"){Cells=4,Width=.1f,Base="6a4a14"});
    }
}
