using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Orc Raider. Camp gear with blood oaths in it.
public partial class Valley
{
    static void WorkRaidcamp()
    {
        // The wolf is in the steel. Its hackles are lit edges and the red runs down into the jaw before it bites.
        Work("kind:9:1:Rip",
            new Matter("Wolf axe",Craft.Fissure,"ff1c10","ffa040"){Cells=7,Width=.045f,Gap=.025f,Inner=.12f,Way=SZ,Base="4a525c",Metal=.4f},
            new Matter("Axe jaw",Craft.Fissure,"ff1c10","ffa040"){Cells=4,Width=.05f,Gap=.035f,Inner=.12f,Way=SX,Base="4a525c"});
        // The stone is angry before the axe touches it. Grinding opens it to the fire in the middle.
        Work("kind:9:1:Embolden",
            new Matter("Stone wheel",Craft.Char,"ff6a10","ffe070"){Cells=5,Gap=.065f,Base="34322e"},
            new Matter("Stone frame",Craft.Runes,"ff6a10","ffe070"){Cells=7,Way=SZ,Base="3c2818"},
            new Matter("Whetted axe",Craft.Stream,"ff6a10","fff0a0"){Cells=6,Width=.08f,Way=SZ,Base="34383e"});
        // What the raid carries off is still warm with its owners' luck. It shows between the boards and stolen wards burn blue.
        Work("book:Hargan",
            new Matter("Plunder wagon",Craft.Grain,"ff8a18","ffe880"){Cells=8,Width=.05f,Gap=.03f,Way=SX,Base="4a2c18"},
            new Matter("Wagon wheel",Craft.Runes,"ff8a18","ffe880"){Cells=5,Base="4a2c18"},
            new Matter("Wagon gate",Craft.Grain,"ff8a18","ffe880"){Cells=5,Way=SZ,Base="4a2c18"},
            new Matter("Stolen ward",Craft.Crystal,"2098ff","d0f4ff"){Cells=4,Gap=.05f,Base="1c3450",Keeps=true},
            new Matter("Store cask",Craft.Fissure,"ff8a18","ffe880"){Cells=4,Gap=.05f,Base="5a3418"},
            new Matter("Snatch line",Craft.Stream,"ff8a18","ffe880"){Cells=3,Width=.15f,Way=SX});
    }
}
