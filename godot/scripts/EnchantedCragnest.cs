using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Highland Wyvern. High places, and the weather in them.
public partial class Valley
{
    static void WorkCragnest()
    {
        // The bob points at what is due. Gold letters go round the brass and gather to the point that will fall.
        Work("kind:38:2:Execute",
            new Matter("Plumb bob",Craft.Runes,"ff9010","fff0a0"){Cells=6,Width=.07f,Gap=.03f,Inner=.2f,Way=-SZ,Base="3c2a0c"},
            new Matter("Cord",Craft.Stream,"ff9010","fff0a0"){Cells=4,Width=.13f,Way=-SZ,Base="4c4028"},
            new Matter("Fallen cord",Craft.Char,"ff9010","fff0a0"){Cells=5,Gap=.06f,Base="4c4028"});
        // Bottle glass with a live sting inside. Green lightning turns in the bellies and the wings are frost.
        Work("book:Toruk",
            new Matter("Glass hornet",Craft.Comb,"18e050","e0ffa0"){Cells=9,Width=.05f,Inner=.2f,Way=SX,Base="0c3020",Gloss=.08f},
            new Matter("Glass wing",Craft.Frost,"10b0e0","d0f8ff"){Cells=4,Width=.04f,Inner=.12f,Power=.8f,Way=SY,Base="1c4048"});
        // A sock that eats the sky. The wind it swallowed goes round inside and shines through the cloth.
        Work("book:Keela",
            new Matter("Sock's mouth",Craft.Runes,"20a0ff","e8f8ff"){Cells=7,Width=.08f,Gap=.025f,Base="2c2018"},
            new Matter("Sock band",Craft.Stream,"20a0ff","e8f8ff"){Cells=5,Width=.06f,Inner=.3f,Way=-SZ,Base="14284c"},
            new Matter("Sock's tail",Craft.Stream,"20a0ff","e8f8ff"){Cells=5,Width=.06f,Inner=.3f,Way=-SZ,Base="14284c"});
        // The hills remember every shout. It lies in the strata, and each peak lights from the foot as the call reaches it.
        Work("book:Azra",
            new Matter("Peak",Craft.Fissure,"3890ff","e8f6ff"){Cells=6,Width=.05f,Gap=.03f,Inner=.2f,Way=SZ,Base="242c38"},
            new Matter("Snow cap",Craft.Frost,"58c0ff","f8ffff"){Cells=5,Width=.05f,Inner=.2f,Base="506880"},
            new Matter("Snow",Craft.Frost,"58c0ff","f8ffff"){Cells=4,Width=.06f,Base="506880",Keeps=true});
    }
}
