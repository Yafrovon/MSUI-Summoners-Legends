using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Timbermaw. Clan things: carved, drummed on and handed down until the bear spirit moved in.
public partial class Valley
{
    static void WorkTimberden()
    {
        // The hive is still lived in. Every cell is lit from inside and the light drains out through the bees.
        Work("kind:31:0",
            new Matter("Hive club",Craft.Comb,"ff9010","ffe070"){Cells=11,Width=.06f,Gap=.03f,Inner=.6f,Way=SZ,Base="4c3416"},
            new Matter("Honey on him",Craft.Stream,"ff9010","ffe070"){Cells=4,Way=-SZ,Keeps=true,Base="6a3206"},
            new Matter("Bee",Craft.Storm,"ffb020","fff0a0"){Cells=2,Width=.1f,Keeps=true,Base="3a2408"});
        // The bear sleeps in the log and wakes on the swing: fire opens along the grain toward the head.
        Work("kind:31:1:Bash",
            new Matter("Bear ram",Craft.Fissure,"ff4a18","ffc048"){Cells=6,Gap=.07f,Way=SX,Base="3c2214"},
            new Matter("Ram frame",Craft.Runes,"ff4a18","ffc048"){Cells=11,Width=.06f,Way=SZ,Base="44301f"},
            new Matter("Ram rope",Craft.Stream,"ff4a18","ffc048"){Cells=7,Width=.12f,Way=SZ});
        // Bears within bears. The shells are lacquer cut from the northern sky, and the ward shows through as it opens.
        Work("kind:31:1:Guard",
            new Matter("Great bear",Craft.Stars,"10d8b0","d8fff4"){Cells=4,Width=.12f,Way=SZ,Base="0c2c34",Second="164a50"},
            new Matter("Small bear",Craft.Stars,"10d8b0","d8fff4"){Cells=4,Width=.12f,Way=SZ,Base="0c2c34",Second="164a50",Keeps=true});
        // An old boundary tree. Each rake of the paw opens the bark and lets the sap light out.
        Work("kind:31:1:Embolden",
            new Matter("Rubbing tree",Craft.Grain,"ff7a18","ffd860"){Cells=7,Gap=.05f,Way=-SZ,Base="281a12",Gather=(.4f,1.15f),Spend=(1.4f,2f)},
            new Matter("Old bear's paw",Craft.Fissure,"3a90ff","c0e8ff"){Cells=6,Gap=.045f,Way=SX,Base="18263c"},
            new Matter("Bark claw",Craft.Fissure,"ff7a18","ffd860"){Cells=4,Gap=.06f,Way=SX,Base="4a2c14",Keeps=true});
        // Ochre that remembers whose land it is. It burns in the tray, climbs the stamp and stays lit in the print.
        Work("kind:31:1:Mark",
            new Matter("Ochre tray",Craft.Runes,"ff3a10","ff9a40"){Cells=7,Base="6a5a44"},
            new Matter("Ochre",Craft.Stream,"ff3a10","ffb050"){Cells=6,Width=.12f,Inner=.7f,Base="5a1206"},
            new Matter("Clan stamp",Craft.Char,"ff3a10","ffb050"){Cells=5,Gap=.06f,Way=SZ,Base="382214"},
            new Matter("Clan's paw",Craft.Char,"ff3a10","ffb050"){Cells=5,Gap=.07f,Keeps=true,Base="42140a"});
        // The river runs inside the drum. Scales of light travel from tail to head with every beat.
        Work("book:Orok",
            new Matter("Fish drum",Craft.Scales,"18b8ff","b8f4ff"){Cells=11,Width=.06f,Inner=.45f,Way=SX,Base="143448",Second="2a5a68",Beat=8},
            new Matter("Drum cradle",Craft.Grain,"18b8ff","b8f4ff"){Cells=5,Width=.05f,Way=SZ,Base="38281c"},
            new Matter("Drum stick",Craft.Runes,"18b8ff","b8f4ff"){Cells=6,Way=SZ,Base="6a5c44"},
            new Matter("Turf roll",Craft.Fissure,"18b8ff","b8f4ff"){Cells=3,Width=.05f});
        // It breathes for all three. Air is a visible current under the hide and the birch cups hold what it gives.
        Work("book:Nenuk",
            new Matter("Breathing bear",Craft.Stream,"28d890","d0ffd8"){Cells=6,Width=.07f,Inner=.25f,Base="2c2620",Beat=3},
            new Matter("Bear's belly",Craft.Stream,"28d890","d0ffd8"){Cells=4,Width=.09f,Inner=.4f,Base="3c3c2c",Beat=3},
            new Matter("Birch cup",Craft.Vines,"28d890","d0ffd8"){Cells=4,Width=.045f,Way=SZ,Base="6c6654"},
            new Matter("Life in the cup",Craft.Stream,"20c8ff","d0fcff"){Cells=4,Width=.14f,Inner=.8f,Keeps=true});
        // Beasts painted on a wall, half out of it. The paint is awake first and the edges have not finished arriving.
        Work("book:Hamu",
            new Matter("Beast of the wall",Craft.Grain,"ff5a20","ffd070"){Cells=6,Width=.04f,Inner=.12f,Way=SZ,Base="4a2e1c",Second="7a4a28",Fray=SZ,Whole=.55f,Mend=(.3f,1.4f,1.05f)});
        // Red lacquer over trapped thunder. Lightning walks round the shell and jumps when a knob lands.
        Work("book:Pala",
            new Matter("Twist drum",Craft.Storm,"ff1a38","ffb890"){Cells=5,Width=.06f,Way=SZ,Base="1e0608",Second="4a1410",Inner=.15f},
            new Matter("Drum knob",Craft.Char,"ff7a20","ffe080"){Cells=3,Gap=.06f,Base="2a1a12"},
            new Matter("Knob cord",Craft.Stream,"ff2a50","ffc0b0"){Cells=6,Width=.14f,Way=SZ});
    }
}
