using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Quillboar Scout. Thorn and hide, with the thornmother in the sap.
public partial class Valley
{
    static void WorkRazorfen()
    {
        // The hoop wants to be a hedge again. Green fire goes round it once and it closes.
        Work("kind:37:1:Pounce",
            new Matter("Thorn hoop",Craft.Grain,"a0f010","fbff90"){Cells=7,Width=.06f,Gap=.04f,Base="33241a"});
        // Quills with a spark in each. They charge from the root of the rack to the points, then leave.
        Work("kind:37:1:Volley",
            new Matter("Crest rack",Craft.Runes,"ff7818","ffe880"){Cells=7,Way=SZ,Base="38261a"},
            new Matter("Crest quill",Craft.Stream,"ff7818","ffe880"){Cells=5,Width=.11f,Way=SX,Base="5a4a30",Keeps=true});
        // A burr the size of a cart, and awake. Red light in the seams of the shell runs out along the three barbs.
        Work("book:Ruzka",
            new Matter("Goat's head seed",Craft.Fissure,"ff2c10","ffb848"){Cells=7,Gap=.06f,Base="3c2616",Way=SZ});
        // Desert flesh keeps the sun it stood in. It shows through the pad round each spine and the flower lets it go.
        Work("book:Pokka",
            new Matter("Pear pad",Craft.Comb,"58f060","f0ffb0"){Cells=6,Width=.05f,Gap=.025f,Inner=.4f,Way=SZ,Base="143820"},
            new Matter("Flung pad",Craft.Comb,"58f060","f0ffb0"){Cells=6,Width=.05f,Gap=.025f,Inner=.4f,Way=SZ,Base="143820",Keeps=true},
            new Matter("Pear flower",Craft.Stream,"ff9a10","fff0a0"){Cells=5,Width=.08f,Inner=.5f,Base="8a4a08",Keeps=true});
    }
}
