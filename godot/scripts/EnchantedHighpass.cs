using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cliff Giant. Mountain matter, and the heat, frost and voices a mountain has in it.
public partial class Valley
{
    static void WorkHighpass()
    {
        // Flint that was struck by lightning once and has held it since. The edge is glass and the bolt is in it.
        Work("kind:42:0",
            new Matter("Flint axe",Craft.Crystal,"ff6a18","ffe080"){Cells=6,Gap=.045f,Way=SZ,Base="2c2624",Second="4a3a30"},
            new Matter("Struck flake",Craft.Crystal,"ff6a18","ffe080"){Cells=3,Gap=.06f,Keeps=true,Base="2c2624"});
        // Columns still cooling. Fire stands in the joints and climbs each one to its head as the wall locks.
        Work("kind:42:1:Guard",
            new Matter("Basalt column",Craft.Traces,"ff4a10","ffc040"){Cells=6,Width=.07f,Gap=.045f,Way=SZ,Base="1c2026",Second="343a44"});
        // The ram is ore. Veins of silver light fill from the hooves and all of it goes into the horns.
        Work("kind:42:1:Bash",
            new Matter("Bighorn head",Craft.Fissure,"3a9cff","d8f4ff"){Cells=6,Gap=.05f,Way=SX,Base="332824"},
            new Matter("Bighorn",Craft.Fissure,"3a9cff","d8f4ff"){Cells=7,Gap=.04f,Way=SX,Base="3c2a24"});
        // The whistle is older than the animal. Rings of sound pass through the fur as bands of light.
        Work("kind:42:1:Roar",
            new Matter("Lookout rock",Craft.Runes,"ffa818","fff0a0"){Cells=6,Way=SZ,Base="3e2a22",Gap=.02f},
            new Matter("Old marmot",Craft.Grain,"ff9410","ffe890"){Cells=7,Width=.05f,Inner=.12f,Way=SZ,Base="2e241c",Beat=9},
            new Matter("Young marmot",Craft.Grain,"ff9410","ffe890"){Cells=6,Width=.05f,Inner=.12f,Way=SZ,Base="2e241c",Beat=9,Keeps=true});
        // Glacier light. The cornice is lit blue from within, and the crack that frees it is the brightest thing on it.
        Work("book:Rorik",
            new Matter("Rock wall",Craft.Fissure,"ff5a1c","ffc860"){Cells=7,Gap=.03f,Way=SZ,Base="38241c"},
            new Matter("Cornice",Craft.Crystal,"2090ff","d8f8ff"){Cells=6,Gap=.045f,Inner=.6f,Way=-SY,Base="5a7ea8",Second="88a8c8"},
            new Matter("Blue ice",Craft.Crystal,"2090ff","d8f8ff"){Cells=4,Gap=.05f,Inner=.8f,Keeps=true,Base="1c4a80"},
            new Matter("Snow block",Craft.Frost,"2090ff","d8f8ff"){Cells=4,Width=.07f,Inner=.5f,Keeps=true,Base="6888a8"},
            new Matter("Drift",Craft.Frost,"2090ff","d8f8ff"){Cells=5,Width=.05f,Keeps=true,Base="7898b8"});
        // The hill is held on by roots of light. They let go from the top down, and the slice comes away.
        Work("book:Sten",
            new Matter("Bare scarp",Craft.Fissure,"48e830","f0ff90"){Cells=7,Gap=.05f,Way=-SZ,Base="342418",Gather=(.9f,1.6f),Keeps=true},
            new Matter("Slice of hill",Craft.Vines,"48e830","f0ff90"){Cells=8,Width=.06f,Gap=.03f,Way=-SZ,Base="2c3a1a",Second="4a3420",Gather=(.1f,1f)},
            new Matter("Pine still",Craft.Frost,"48e830","f0ff90"){Cells=5,Width=.045f,Way=SZ,Base="1c3020"});
        // Loose stones that agreed to be a bird. The agreement is the violet fire in the joints.
        Work("book:Vigdar",
            new Matter("Slate wing",Craft.Crystal,"9a40ff","f0c8ff"){Cells=8,Gap=.06f,Way=SY,Base="2a2830",Fray=SY,Whole=.92f},
            new Matter("Scree vulture",Craft.Crystal,"9a40ff","f0c8ff"){Cells=8,Gap=.06f,Way=SX,Base="2a2830"},
            new Matter("Loose stone",Craft.Crystal,"9a40ff","f0c8ff"){Cells=2.5f,Gap=.06f,Base="2a2830"},
            new Matter("Stolen haste",Craft.Stream,"20c0ff","d8fcff"){Cells=4,Width=.14f,Inner=.8f,Keeps=true});
    }
}
