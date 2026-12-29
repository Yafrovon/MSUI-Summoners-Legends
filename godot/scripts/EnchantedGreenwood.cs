using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Grove Dryad. Growing things, and the growing is what shows.
public partial class Valley
{
    static void WorkGreenwood()
    {
        // Amber in a living pine. It climbs the trunk, fills the boughs, and the new tip is lit by next year.
        Work("kind:30:1:Prolong",
            new Matter("Trunk",Craft.Grain,"ffa010","fff0a0"){Cells=11,Width=.07f,Way=SZ,Base="2c1c10",Keeps=true},
            new Matter("Bough",Craft.Vines,"30f060","e8ffb0"){Cells=5,Width=.07f,Way=SZ,Base="0c3018"},
            new Matter("New tip",Craft.Crystal,"a0ff30","fcffc0"){Cells=4,Gap=.05f,Way=SZ,Base="205010",Keeps=true},
            new Matter("Leaf",Craft.Stream,"ffa010","fff0a0"){Cells=2.5f,Width=.1f,Way=SZ,Base="6a3c08"},
            new Matter("Root",Craft.Grain,"ffa010","fff0a0"){Cells=4,Width=.09f,Base="2c1c10"},
            new Matter("Added turn",Craft.Crystal,"a0ff30","fcffc0"){Cells=3,Gap=.06f,Base="205010",Keeps=true});
        // Five leaves hold a piece of moonlit water. The veins drink from it and the cup shines from the inside.
        Work("kind:30:1:Purify",
            new Matter("Leaf half",Craft.Vines,"20e8a0","e8fff0"){Cells=3.5f,Width=.06f,Inner=.3f,Base="104828"},
            new Matter("Rib",Craft.Stream,"20d8ff","f0ffff"){Cells=2,Width=.14f,Way=SZ,Base="1c6048",Keeps=true},
            new Matter("Gathered dew",Craft.Stream,"20c8ff","f0ffff"){Cells=3.5f,Width=.08f,Inner=.5f,Base="0c4058",Gather=(.3f,.5f),Keeps=true},
            new Matter("Third of the dew",Craft.Stream,"20c8ff","f0ffff"){Cells=3,Width=.08f,Inner=.5f,Base="0c4058",Gather=(.55f,.7f),Keeps=true});
        // The rain is caught in glass-green cups and rolls out of them lit, one bright drop to each friend.
        Work("book:Nymira",
            new Matter("Stalk",Craft.Stream,"40f050","f4ffb0"){Cells=3,Width=.12f,Way=SZ,Base="0c3c1c"},
            new Matter("Cupped half",Craft.Frost,"40f050","f4ffb0"){Cells=2.5f,Width=.07f,Inner=.35f,Base="1c5414"},
            new Matter("Midrib",Craft.Stream,"40f050","f4ffb0"){Cells=2,Width=.14f,Base="4c7018",Keeps=true},
            new Matter("Rolling dew",Craft.Crystal,"18b0ff","f0fcff"){Cells=3,Gap=.06f,Base="0c3860",Keeps=true});
        // The acorn has a sunrise shut in it. The shell parts along the light and every step it takes comes up green.
        Work("book:Thessa",
            new Matter("Seed cap",Craft.Scales,"ffb010","fff8b0"){Cells=4,Width=.08f,Base="3c200c"},
            new Matter("Seed",Craft.Fissure,"ffb010","fff8b0"){Cells=3.5f,Width=.06f,Gap=.09f,Way=SZ,Base="2c1a0c"},
            new Matter("First leaf",Craft.Vines,"60f030","f8ffb0"){Cells=2.5f,Width=.08f,Way=SZ,Base="1c4c14"},
            new Matter("Sprout",Craft.Stream,"60f030","f8ffb0"){Cells=3,Width=.12f,Way=SZ,Base="104020",Keeps=true},
            new Matter("Shoot leaf",Craft.Stream,"60f030","f8ffb0"){Cells=2.5f,Width=.11f,Way=SZ,Base="1c4c14",Keeps=true});
        // It dies on one side and lives on the other. The rose light goes up the stem and pushes the brown petals off.
        Work("book:Liora",
            new Matter("Living stem",Craft.Stream,"50f040","f0ffb0"){Cells=3,Width=.1f,Way=SZ,Base="18481c",Keeps=true},
            new Matter("Living petal",Craft.Grain,"ff3088","ffe0f0"){Cells=4,Width=.055f,Inner=.4f,Way=SZ,Base="70203c",Keeps=true},
            new Matter("Dead petal",Craft.Char,"c04810","ffa040"){Cells=4,Gap=.05f,Way=SZ,Base="2c160a"},
            new Matter("Dry petal",Craft.Char,"c04810","ffa040"){Cells=3,Gap=.06f,Base="2c160a"},
            new Matter("Dry stem",Craft.Fissure,"c04810","ffa040"){Cells=3,Width=.05f,Base="24160c"},
            new Matter("Calyx",Craft.Vines,"50f040","f0ffb0"){Cells=3,Width=.07f,Base="0c3818",Keeps=true});
        // A bud plated like a gate. The keel lines seal one after another in cold green and hold.
        Work("book:Bryony",
            new Matter("Sepal plate",Craft.Vines,"20f090","e0fff0"){Cells=4,Width=.055f,Inner=.22f,Way=SZ,Base="0c2c1c",Keeps=true},
            new Matter("Keel",Craft.Stream,"a0ff40","fcffd0"){Cells=2.5f,Width=.14f,Way=SZ,Base="3c6010",Keeps=true});
    }
}
