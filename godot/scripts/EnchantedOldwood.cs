using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Treant. Very old wood. Whatever a tree keeps, it keeps lit.
public partial class Valley
{
    static void WorkOldwood()
    {
        // The root grew round a stone star long ago. The stone is the bright part and the root only carries it.
        Work("kind:35:0",
            new Matter("Root maul",Craft.Grain,"5ae020","e8ff80"){Cells=7,Way=SZ,Base="35251a"},
            new Matter("Kept stone",Craft.Crystal,"5ae020","e8ff80"){Cells=4,Gap=.05f,Way=SZ,Base="3c4038"},
            new Matter("Stone's root",Craft.Stream,"5ae020","e8ff80"){Cells=5,Width=.12f,Way=SZ});
        // Three hundred rings, and the reel plays them. Light goes round the years and out down the roots.
        Work("kind:35:1:Mark",
            new Matter("Old stump",Craft.Grain,"ff9420","ffe890"){Cells=9,Gap=.035f,Base="33271e",Second="5c4a34"},
            new Matter("Stump's root",Craft.Stream,"ff9420","ffe890"){Cells=6,Width=.13f,Way=SZ},
            new Matter("Root round",Craft.Stream,"ff9420","ffe890"){Cells=7,Width=.11f,Way=SZ,Keeps=true});
        // A cone keeps next year's forest. The heart glows and each scale is lit from behind until it is given away.
        Work("kind:35:1:Guard",
            new Matter("Cone's heart",Craft.Char,"30e860","e0ffa0"){Cells=6,Gap=.09f,Way=SZ,Base="4a2c1a"},
            new Matter("Cone scale",Craft.Vines,"30e860","e0ffa0"){Cells=3,Width=.06f,Way=-SX,Base="2c1c14"},
            new Matter("Shield scale",Craft.Vines,"30e860","e0ffa0"){Cells=4,Width=.07f,Gap=.03f,Keeps=true,Base="2c1c14"});
        // The bridge is grown while it is crossed: every span arrives out of green light, and amber sap runs over it.
        Work("book:Oakley",
            new Matter("Living bridge",Craft.Grain,"38e048","f0ffa0"){Cells=5,Way=SX,Base="3a2a1c",Gap=.04f},
            new Matter("Bridge leaf",Craft.Vines,"ffb020","fff0a0"){Cells=4,Width=.05f,Way=SX,Base="6a3a10",Keeps=true},
            new Matter("Sap bead",Craft.Stars,"ff8a10","fff0a0"){Cells=4,Base="a04a08",Keeps=true});
        // The mat is a woven thing. Pull the root and the whole weave lights strand by strand toward the feet.
        Work("book:Wendel",
            new Matter("Old taproot",Craft.Grain,"ff7020","ffe070"){Cells=7,Gap=.05f,Way=-SZ,Base="4a2e1c"},
            new Matter("Root mat",Craft.Weave,"ff7020","ffe070"){Cells=7,Width=.07f,Way=SY,Base="2e2018"},
            new Matter("Knot at",Craft.Stream,"ff7020","ffe070"){Cells=7,Width=.11f,Keeps=true});
        // Nobody inside, only the hedge and what holds it up. Green fire shows between the leaves and along the thorns.
        Work("book:Hawthorn",
            new Matter("Hedge knight",Craft.Vines,"50f030","f0ffb0"){Cells=9,Gap=.05f,Way=SZ,Base="183016",Second="2c5020"},
            new Matter("Thorn shield",Craft.Fissure,"50f030","f0ffb0"){Cells=5,Gap=.05f,Base="2c1e14"},
            new Matter("Thorn blade",Craft.Grain,"f04080","ffd0d8"){Cells=5,Width=.08f,Way=SZ,Base="3a2820"});
        // The wood of the tap is dead and the life going through it is not. It is seen passing, hoop by hoop.
        Work("book:Grumble",
            new Matter("Sap tap",Craft.Stream,"ff1840","ffb080"){Cells=6,Width=.06f,Inner=.2f,Way=SX,Base="2c1a12"},
            new Matter("Root mallet",Craft.Grain,"b050ff","f0c8ff"){Cells=6,Way=SZ,Base="33251c"},
            new Matter("Sap pail",Craft.Fissure,"ff1840","ffb080"){Cells=5,Gap=.05f,Way=SZ,Base="3a271a",Keeps=true},
            new Matter("Life in the pail",Craft.Stream,"ff1840","ffb080"){Cells=4,Width=.14f,Inner=.9f,Keeps=true},
            new Matter("Running life",Craft.Stream,"ff1840","ffb080"){Cells=4,Width=.14f,Inner=.9f,Way=-SZ,Keeps=true});
    }
}
