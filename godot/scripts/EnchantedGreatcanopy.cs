using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Jungle Silverback. Things the jungle grew round and never let go of.
public partial class Valley
{
    static void WorkGreatcanopy()
    {
        // Idol frogs. The markings are the song and the throat is the lamp it is sung by.
        Work("kind:33:1:Roar",
            new Matter("Tree frog",Craft.Stars,"2878ff","d8f0ff"){Cells=5,Width=.12f,Way=SZ,Base="101444"},
            new Matter("Frog's throat",Craft.Stream,"d050ff","ffe8ff"){Cells=3,Width=.09f,Inner=.6f,Base="402458",Beat=8},
            new Matter("Temple step",Craft.Runes,"2878ff","d8f0ff"){Cells=7,Width=.07f,Gap=.025f,Base="2c2a26"});
        // The log is hollow and the jungle's voice lives in it. Red goes down the grain at each blow of the beater.
        Work("book:Uba",
            new Matter("Hollow log",Craft.Grain,"ff4a10","ffd870"){Cells=8,Width=.055f,Gap=.045f,Way=SX,Base="28190f"},
            new Matter("Log beater",Craft.Runes,"ff4a10","ffd870"){Cells=8,Width=.08f,Way=SX,Base="40301c"},
            new Matter("Leaf wreath",Craft.Vines,"ff4a10","ffd870"){Cells=8,Width=.07f,Base="3c1408",Keeps=true},
            new Matter("Loose leaf",Craft.Char,"ff4a10","ffd870"){Cells=4,Gap=.07f,Base="3c1408"});
        // A bridge that was sworn to. The oath runs along the boards in jade and breaks where the block comes down.
        Work("book:Nuru",
            new Matter("Bridge post",Craft.Vines,"20f0a0","e8fff0"){Cells=11,Width=.075f,Way=SZ,Base="28190f"},
            new Matter("Bridge bay",Craft.Grain,"20f0a0","e8fff0"){Cells=6,Width=.06f,Gap=.03f,Way=SY,Base="2c2014"},
            new Matter("Temple block",Craft.Runes,"20f0a0","e8fff0"){Cells=5,Width=.065f,Gap=.03f,Inner=.2f,Way=-SZ,Base="2c2a26",Keeps=true});
    }
}
