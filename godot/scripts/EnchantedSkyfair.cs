using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cloud Serpent. Fair-day things with real weather shut in them.
public partial class Valley
{
    static void WorkSkyfair()
    {
        // Bronze tubes with a bolt standing in each. The sound is the bolt getting out.
        Work("kind:43:1:Volley",
            new Matter("Chime tube",Craft.Storm,"30b8ff","f0fcff"){Cells=6,Width=.06f,Inner=.2f,Way=-SZ,Base="26302c"},
            new Matter("Chime roof",Craft.Scales,"30b8ff","f0fcff"){Cells=9,Width=.06f,Way=-SZ,Base="1e2c38"},
            new Matter("Clapper",Craft.Runes,"30b8ff","f0fcff"){Cells=2,Width=.1f},
            new Matter("Prayer slip",Craft.Runes,"30b8ff","f0fcff"){Cells=5,Way=-SZ,Base="6a7480"});
        // The sack is a sky. You can see the weather turning inside it before the rope comes off.
        Work("kind:43:1:Gust",
            new Matter("Wind sack",Craft.Stream,"28d8e8","e0ffff"){Cells=7,Width=.06f,Inner=.4f,Deep=.14f,Way=SX,Base="0e2648",Beat=8},
            new Matter("Neck rope",Craft.Runes,"ff9030","ffe0a0"){Cells=4},
            new Matter("Curled cloud",Craft.Stream,"28d8e8","f0ffff"){Cells=5,Width=.06f,Inner=.3f,Keeps=true,Base="2c5470"});
        // Jade carved thin enough to glow. Incense smoulders under it and the lion's eyes and mane carry the fire.
        Work("kind:43:1:Dazzle",
            new Matter("Incense lion",Craft.Vines,"40f080","f0ffc8"){Cells=7,Width=.07f,Inner=.7f,Gap=.025f,Way=SX,Base="123a2c",Second="1e5a40"},
            new Matter("Incense pot",Craft.Char,"ff7a18","ffe080"){Cells=6,Gap=.05f,Way=SZ,Base="1a3a30"});
        // A cord with no ends, so the charge in it never leaves. It only runs faster until it is let onto him.
        Work("book:Isumi",
            new Matter("Endless knot",Craft.Weave,"ff2848","ffd890"){Cells=12,Width=.09f,Inner=.5f,Base="4a0a14",Beat=9},
            new Matter("Tassel",Craft.Stream,"ffb020","fff0a0"){Cells=5,Width=.12f,Way=-SZ,Base="5a3a10"},
            new Matter("Cord round",Craft.Weave,"ff2848","ffd890"){Cells=9,Width=.1f,Keeps=true,Base="4a0a14",Beat=9},
            new Matter("Cord to",Craft.Weave,"ff2848","ffd890"){Cells=8,Width=.12f,Way=SZ,Keeps=true,Base="4a0a14",Beat=9});
        // The print folds itself. Its lines are lit ink, and the folds stay bright along the wings.
        Work("book:Hayate",
            new Matter("Printed sheet",Craft.Runes,"2070ff","c0f0ff"){Cells=6,Way=SZ,Base="6e7c98"},
            new Matter("Paper crane wing",Craft.Crystal,"2088ff","e8fbff"){Cells=5,Width=.08f,Inner=.5f,Way=SY,Base="5a78a8",Fray=SY,Whole=.95f,Keeps=true},
            new Matter("Paper crane",Craft.Crystal,"2088ff","e8fbff"){Cells=7,Width=.08f,Inner=.5f,Way=SX,Base="5a78a8",Keeps=true},
            new Matter("Little crane wing",Craft.Crystal,"2088ff","e8fbff"){Cells=4,Width=.08f,Inner=.5f,Base="5a78a8",Keeps=true},
            new Matter("Little crane",Craft.Crystal,"2088ff","e8fbff"){Cells=5,Width=.08f,Inner=.5f,Base="5a78a8",Keeps=true});
        // Lacquer sails with a squall wound up in them. It streams from the hub to the tips and off.
        Work("book:Kohaku",
            new Matter("Great pinwheel",Craft.Stream,"ff4018","ffe080"){Cells=6,Width=.1f,Inner=.6f,Base="4c120a",Beat=10},
            new Matter("Great pole",Craft.Runes,"ff4018","ffe080"){Cells=6,Width=.1f,Way=SZ},
            new Matter("Small pinwheel",Craft.Stream,"ff4018","ffe080"){Cells=5,Width=.11f,Inner=.6f,Base="4c120a",Beat=10,Keeps=true},
            new Matter("Small pole",Craft.Runes,"ff4018","ffe080"){Cells=6,Width=.1f,Way=SZ,Keeps=true});
        // A temple from the top of the sky, tiled in it. The underside is where the storm is kept.
        Work("book:Renmei",
            new Matter("Temple roof",Craft.Scales,"6a50ff","e8e0ff"){Cells=14,Width=.06f,Inner=.5f,Deep=.05f,Way=-SZ,Base="141a3c",Second="24306a"},
            new Matter("Eave bell",Craft.Fissure,"ffb020","fff0a0"){Cells=3,Gap=.06f,Way=-SZ,Base="4a3010"});
    }
}
