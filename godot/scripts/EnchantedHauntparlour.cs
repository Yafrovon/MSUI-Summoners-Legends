using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Lost Banshee. A lady's things, and she has not left them.
public partial class Valley
{
    static void WorkHauntparlour()
    {
        // Scent of regret in black glass. What is in the bottle turns over like a night with a few stars.
        Work("kind:32:0",
            new Matter("Scent bottle",Craft.Stars,"c038ff","ffe0ff"){Cells=4.5f,Width=.12f,Way=SZ,Base="1c0c2c",Gloss=.08f},
            new Matter("Spout",Craft.Vines,"ff50c0","ffe0f4"){Cells=6,Width=.07f,Way=SX,Base="4a3010"},
            new Matter("Silk bulb",Craft.Weave,"ff50c0","ffe0f4"){Cells=6,Width=.055f,Inner=.3f,Base="380c20"});
        // The clock runs on other people's hours. They go up the case as blue light, the wrong way, into the dial.
        Work("kind:32:1:Drain",
            new Matter("Long case",Craft.Grain,"18d0e8","e8ffff"){Cells=12,Width=.055f,Gap=.03f,Way=SZ,Base="241614"},
            new Matter("Dial",Craft.Runes,"18d0e8","e8ffff"){Cells=6,Width=.07f,Gap=.03f,Base="4c4838"},
            new Matter("Clock hand",Craft.Stream,"18d0e8","e8ffff"){Cells=4,Width=.12f,Way=SZ,Base="0c2c34",Keeps=true},
            new Matter("Pendulum",Craft.Runes,"18d0e8","e8ffff"){Cells=9,Width=.075f,Way=-SZ,Base="4a3414"},
            new Matter("Stolen hour",Craft.Stream,"18d0e8","e8ffff"){Cells=4,Width=.11f,Inner=.5f,Base="0c2c34",Keeps=true});
        // The harp has a voice shut in the frame. Gold goes up the pillar with the chord, and white where the wood broke.
        Work("book:Leonora",
            new Matter("Harp",Craft.Vines,"ffa818","fff8c8"){Cells=13,Width=.065f,Gap=.025f,Inner=.2f,Way=SZ,Base="443010"},
            new Matter("String",Craft.Stream,"60d0ff","f8ffff"){Cells=9,Width=.16f,Way=SZ});
        // The tune in the box is somebody's memory. It shines out through the lacquer and the swan is made of it.
        Work("book:Edith",
            new Matter("Music box",Craft.Vines,"ff48a8","ffe4f4"){Cells=9,Width=.055f,Gap=.03f,Inner=.2f,Way=SZ,Base="20101a"},
            new Matter("Lid",Craft.Stars,"ff48a8","ffe4f4"){Cells=6,Width=.12f,Base="20101a"},
            new Matter("Winding key",Craft.Runes,"ffb020","fff4b0"){Cells=5,Width=.085f,Base="4a3410"},
            new Matter("Pinned barrel",Craft.Runes,"ffb020","fff4b0"){Cells=7,Width=.085f,Way=SY,Base="4a3410"},
            new Matter("Swan",Craft.Frost,"ff70c0","fff0fa"){Cells=5,Width=.05f,Inner=.3f,Base="5c4854",Keeps=true},
            new Matter("Blessing",Craft.Crystal,"ffb020","fff4b0"){Cells=3,Gap=.07f,Base="5a3808",Keeps=true});
        // White roses that drink. The red goes up the thorned stem and into the petals until none of the white is left.
        Work("book:Rosamund",
            new Matter("Rose stem",Craft.Stream,"ff1838","ffb0b0"){Cells=7,Width=.075f,Inner=.2f,Way=SZ,Base="142c18"},
            new Matter("White rose",Craft.Grain,"ff1838","ffb0b0"){Cells=6,Width=.05f,Gap=.02f,Inner=.3f,Way=SZ,Base="6c5c54",Keeps=true},
            new Matter("Petal",Craft.Grain,"ff1838","ffb0b0"){Cells=3,Width=.09f,Inner=.4f,Base="4c0818",Keeps=true});
        // Silver that only cuts what is not there. The moon runs down the beak to the points and the ward has no answer.
        Work("book:Sybil",
            new Matter("Stork scissors",Craft.Frost,"2068ff","c8e0ff"){Cells=11,Width=.055f,Inner=.12f,Way=SX,Base="30383e",Metal=.5f},
            new Matter("Ward half",Craft.Crystal,"1890ff","d8f0ff"){Cells=5,Gap=.045f,Base="0c2c48"});
    }
}
