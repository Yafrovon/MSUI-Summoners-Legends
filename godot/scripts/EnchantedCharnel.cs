using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Grave Ghoul. Hungry things.
public partial class Valley
{
    static void WorkCharnel()
    {
        // Someone else's teeth, wound up. Red hunger stands in the roots and the key feeds it.
        Work("book:Giblet",
            new Matter("Upper teeth",Craft.Fissure,"ff1828","ffa070"){Cells=6,Width=.045f,Gap=.025f,Inner=.12f,Way=SZ,Base="8a7c5c"},
            new Matter("Lower teeth",Craft.Fissure,"ff1828","ffa070"){Cells=6,Width=.045f,Gap=.025f,Inner=.12f,Way=-SZ,Base="8a7c5c"},
            new Matter("Winding key",Craft.Runes,"ff1828","ffa070"){Cells=5,Width=.08f,Base="3c2a10"},
            new Matter("Torn life",Craft.Stream,"ff1828","ffb0a0"){Cells=4,Width=.12f,Inner=.6f,Keeps=true});
        // The table was laid for the dead and the dead ate. Corpse light is in the cloth, the feet and every covered dish.
        Work("book:Grin",
            new Matter("Laid table",Craft.Vines,"90f020","f8ffa0"){Cells=9,Width=.06f,Gap=.025f,Way=SX,Base="3c3a2c"},
            new Matter("Lion's leg",Craft.Grain,"90f020","f8ffa0"){Cells=5,Width=.07f,Way=-SZ,Base="24160e"},
            new Matter("Dish",Craft.Frost,"90f020","f8ffa0"){Cells=5,Width=.06f,Gap=.03f,Base="2c2c28"});
    }
}
