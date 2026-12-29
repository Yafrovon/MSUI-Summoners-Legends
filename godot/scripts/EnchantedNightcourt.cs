using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Dreadlord. Court furniture and court papers, all of them binding.
public partial class Valley
{
    static void WorkNightcourt()
    {
        // The ring has a will. Fel letters turn round the band and pour into the seal.
        Work("kind:15:0",
            new Matter("Horned signet",Craft.Runes,"60ff20","e8ffa0"){Cells=7,Width=.07f,Gap=.02f,Base="2a2038",Metal=.4f},
            new Matter("Wax blot",Craft.Fissure,"ff1838","ff9a80"){Cells=3,Gap=.08f,Keeps=true,Base="3a0610"},
            new Matter("Wax seal",Craft.Runes,"ff1838","ffa888"){Cells=5,Width=.07f,Gap=.03f,Keeps=true,Base="44060f"});
        // The bed is a trap with a canopy. Dream light creeps up the posts and hangs in the curtains like stars.
        Work("kind:15:1:Web",
            new Matter("Bed post",Craft.Vines,"a040ff","f0c8ff"){Cells=9,Width=.07f,Way=SZ,Base="2a1430"},
            new Matter("Headboard",Craft.Vines,"a040ff","f0c8ff"){Cells=9,Width=.06f,Base="2a1430"},
            new Matter("Bed roof",Craft.Stars,"8a30ff","ffe0ff"){Cells=8,Width=.12f,Base="200a34"},
            new Matter("Bed curtain",Craft.Stars,"8a30ff","ffe0ff"){Cells=6,Width=.12f,Way=-SZ,Base="200a34",Fray=-SZ,Whole=.94f},
            new Matter("Heavy pillow",Craft.Stream,"a040ff","f0c8ff"){Cells=6,Width=.05f,Inner=.3f,Base="4a3858",Keeps=true});
        // The words are alive on the skin. They light line by line as they are read, and the clause struck out goes dark.
        Work("book:Valtheris",
            new Matter("Contract",Craft.Runes,"ff2010","ffb060"){Cells=11,Width=.075f,Way=-SZ,Base="6a5236",Fray=-SZ,Whole=.93f,Gather=(.3f,1.5f)},
            new Matter("Upper rod",Craft.Vines,"ff2010","ffb060"){Cells=13,Width=.07f,Way=SY,Base="4a3a28"},
            new Matter("Lower rod",Craft.Vines,"ff2010","ffb060"){Cells=13,Width=.07f,Way=SY,Base="4a3a28"},
            new Matter("Court pen",Craft.Stream,"ff2010","ffb060"){Cells=5,Width=.1f,Way=-SZ,Base="3a0c14"},
            new Matter("Great seal",Craft.Char,"ffa010","fff090"){Cells=4,Gap=.07f,Base="6a3a0a",Keeps=true});
        // Nobody sits in them and nobody is who gives the orders. The cracks in the thrones fill from the seat upward.
        Work("book:Nerazoth",
            new Matter("Empty throne",Craft.Fissure,"9a30ff","f0b8ff"){Cells=8,Gap=.045f,Way=SZ,Base="1e1630"},
            new Matter("Crown of nobody",Craft.Runes,"ffb020","fff0a0"){Cells=6,Width=.07f,Gap=.03f,Base="4a3410"});
    }
}
