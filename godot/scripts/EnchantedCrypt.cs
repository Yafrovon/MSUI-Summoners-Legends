using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Bone Guard. The funeral trade, and what still burns in it.
public partial class Valley
{
    static void WorkCrypt()
    {
        // Grave iron. The name of the dead man is on it and cold light goes in at the head and out at the point.
        Work("kind:11:0",
            new Matter("Coffin nail",Craft.Runes,"20e0a0","d8ffe8"){Cells=8,Width=.08f,Way=SX,Base="1c2024",Metal=.5f},
            new Matter("Sexton maul",Craft.Fissure,"20e0a0","d8ffe8"){Cells=5,Gap=.055f,Base="4a4030"},
            new Matter("Breast plate",Craft.Frost,"20e0a0","d8ffe8"){Cells=3,Width=.07f,Base="242c38"});
        // Wreaths that were never let die. Cold fire runs round the leaves and the ribbon cannot put it out.
        Work("kind:11:1:Mark",
            new Matter("Wreath post",Craft.Grain,"40f0a0","e0ffd0"){Cells=7,Way=SZ,Base="2c1e14"},
            new Matter("Funeral wreath",Craft.Vines,"40f0a0","e0ffd0"){Cells=8,Width=.06f,Gap=.03f,Base="0e2c18"});
        // It has opened a thousand graves and a little of each came back on the blade.
        Work("kind:11:1:Bash",
            new Matter("Grave spade",Craft.Frost,"4090ff","d0e8ff"){Cells=9,Width=.06f,Gap=.025f,Way=-SZ,Base="20262e"},
            new Matter("Cut turf",Craft.Fissure,"4090ff","d0e8ff"){Cells=3,Gap=.06f,Base="2c2014"});
        // A gate of ribs with the furnace still lit behind it. The marrow is the fire.
        Work("book:Torren",
            new Matter("Gate spine",Craft.Fissure,"ff4a10","ffd060"){Cells=8,Gap=.055f,Way=SZ,Base="4a4030"},
            new Matter("Gate ribs",Craft.Stream,"ff4a10","ffd060"){Cells=6,Width=.08f,Way=SZ,Base="544834"});
        // A saint's bones behind bone tracery. The light is inside the shrine and has worked its way into every arch.
        Work("book:Edrin",
            new Matter("Reliquary",Craft.Vines,"ffb828","fff8c0"){Cells=11,Width=.055f,Gap=.03f,Way=SZ,Base="54482e",Second="7a6a44"},
            new Matter("Taper",Craft.Stream,"ffb828","fff8c0"){Cells=2,Width=.12f,Way=SZ,Base="6a5a3c",Keeps=true});
    }
}
