using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The crag nest, the great canopy, the timber den, the old wood, the high pass, the clockyard and the sky fair.
public partial class Valley
{
    static void KindleHeights()
    {
        // It measures the storm by drinking it. Lightning goes round in the cups and down the post into the hand.
        Work("kind:38:0",
            new Matter("Wind cups",Craft.Storm,"38c0ff","ffffff"){Cells=9,Width=.07f,Inner=.5f,Base="4a3010",Second="6a4c18",Metal=.5f},
            new Matter("Gauge post",Craft.Runes,"38c0ff","ffffff"){Cells=8,Width=.09f,Gap=.03f,Way=-SZ,Base="2e2214"});
        // An old face in the weather. The breath gathers behind the eyes before it is let out.
        Work("kind:38:1:Gust",
            new Matter("Face in the cloud",Craft.Storm,"70c8ff","ffffff"){Cells=9,Width=.06f,Inner=.6f,Way=SX,Base="28385c",Second="5a78a0"});
        // The burrow was dug from below. It is lit by the same poison that is in the tail.
        Ground("kind:38:1:Plague",new Turf("Clod|Tail joint",Mouth.Roots,"a8ff28","fbffc0","241a1c",Kerb.Fang,11,Poise.Bow,Order.Burst){Stuff="3f3a5c",Craft=Craft.Scales,Sides=9,Join=.9f});
        // The horn knows its own way back. It was blown once in a dream and the dream is still inside.
        Ground("book:Drask",new Turf("Returning horn",Mouth.Grave,"b060ff","fff0ff","1c1424",Kerb.Feather,8,Poise.Bow,Order.Spiral){Stuff="4a3860",Craft=Craft.Stars,Sides=6,Share=1.2f,Most=2,Over=.5f});
        Work("book:Drask",
            new Matter("Returning horn",Craft.Runes,"b858ff","fff4ff"){Cells=9,Width=.09f,Gap=.045f,Inner=.6f,Way=SX,Base="2a1a30",Second="4a2c18"},
            new Matter("Horn's cut",Craft.Stream,"c878ff","ffffff"){Cells=4,Width=.18f,Keeps=true});

        // The nut has been waiting for the right stone since the tree was young. There is daylight in it.
        Ground("kind:33:0",new Turf("Nut half",Mouth.Roots,"ffa828","fffbd0","2c1e10",Kerb.Root,11,Poise.Bow,Order.Spiral){Stuff="5a3c1c",Craft=Craft.Grain,Sides=9});
        Work("kind:33:0",
            new Matter("Nut half",Craft.Grain,"ffa018","fffbd0"){Cells=11,Width=.06f,Gap=.06f,Inner=.4f,Way=SZ,Base="38200c",Second="5a3a18"},
            new Matter("Hammerstone",Craft.Runes,"ffa018","fffbd0"){Cells=6,Width=.09f,Gap=.05f,Inner=.4f,Way=-SZ,Base="3e3a30"});
        // Something runs under the grass and lights it as it passes. The idol comes up laughing.
        Ground("kind:33:1:Dig",new Turf("Turf swells|Stone idol",Mouth.Rend,"70ff40","fbffc8","2e2012",Kerb.Clod,12,Poise.Lift,Order.Burst){Stuff="5a4028",Craft=Craft.Fissure,Sides=8},
            new Turf("Ground runs",Mouth.Seam,"70ff40","fbffc8","2e2012",Kerb.Clod,5,Poise.Lift,Order.Unzip){Stuff="5a4028",Craft=Craft.Fissure,Most=7,Join=.3f,Least=.5f});
        Work("kind:33:1:Dig",
            new Matter("Stone idol",Craft.Runes,"60ff38","fbffd0"){Cells=10,Width=.08f,Gap=.05f,Inner=.4f,Way=SZ,Base="38382c",Second="2c4420"},
            new Matter("Idol's tongue",Craft.Stream,"ff4060","ffe0c0"){Cells=5,Width=.13f,Inner=.5f,Way=SX,Base="5a1420"},
            new Matter("Turf swells",Craft.Fissure,"70ff40","fbffc8"){Cells=7,Gap=.07f,Base="3a2814"},
            new Matter("Ground runs",Craft.Fissure,"70ff40","fbffc8"){Cells=5,Gap=.08f,Base="3a2814"},
            new Matter("Clod",Craft.Fissure,"70ff40","fbffc8"){Cells=4,Gap=.08f,Keeps=true,Base="3a2814"});
        // Red earth is dug here and always has been. The pit glows with the paint that is still in it.
        Ground("kind:33:1:Embolden",new Turf("Paint mortar",Mouth.Pool,"ff5a20","ffe890","3a1a10",Kerb.Cobble,12,Poise.Bow,Order.Spiral){Stuff="7a4a34",Craft=Craft.Runes,Sides=10});
        Work("kind:33:1:Embolden",
            new Matter("Paint mortar",Craft.Runes,"ff5018","ffe890"){Cells=9,Width=.08f,Gap=.04f,Inner=.35f,Way=-SZ,Base="3a342c"},
            new Matter("Pestle",Craft.Runes,"ff5018","ffe890"){Cells=8,Width=.09f,Gap=.035f,Way=-SZ,Base="3a382e"});
        // The ball court was under the lawn all along. Its stones come up in the order they were laid.
        Ground("book:Bondo",new Turf("Temple ramp|Temple ball",Mouth.Ring,"ffb028","fffbd0","2c2a20",Kerb.Stele,12,Poise.Lift,Order.Unzip){Stuff="70705c",Craft=Craft.Runes,Sides=4,In=true,Most=2,Join=.9f},
            new Turf("Stop stone",Mouth.Ring,"ffb028","fffbd0","2c2a20",Kerb.Stele,6,Poise.Bow,Order.Spiral){Stuff="70705c",Craft=Craft.Runes,Sides=4});
        Work("book:Bondo",
            new Matter("Temple ball",Craft.Runes,"ffa818","fffbd8"){Cells=8,Width=.085f,Gap=.055f,Inner=.45f,Base="38362c",Second="5a4a2c"},
            new Matter("Temple ramp",Craft.Runes,"ffa818","fffbd8"){Cells=10,Width=.07f,Gap=.04f,Way=SX,Base="38362c"},
            new Matter("Stop stone",Craft.Runes,"ffa818","fffbd8"){Cells=6,Width=.08f,Gap=.04f,Way=SZ,Base="38362c"});
        // A nest is a promise. The boughs still have their roots and the sap comes up to keep it.
        Ground("book:Kemba",new Turf("Nest ring",Mouth.Roots,"60ff48","fbffc8","1e2412",Kerb.Root,13,Poise.Bow,Order.Spiral){Stuff="4a3a20",Craft=Craft.Vines,Sides=11,Join=.9f});
        Work("book:Kemba",
            new Matter("Nest ring",Craft.Vines,"58ff40","fbffd0"){Cells=12,Width=.06f,Gap=.045f,Inner=.4f,Base="32220f",Second="2c4418"},
            new Matter("Nest leaf",Craft.Vines,"70ff48","fbffd0"){Cells=6,Width=.08f,Inner=.6f,Way=SZ,Base="1c4814"});
        // Three jade apes on a green stair. What they are carved from grows in the ground here.
        Ground("book:Goro",new Turf("Jade ape sits",Mouth.Geode,"40ffa8","f4fff0","142a24",Kerb.Crystal,9,Poise.Lift,Order.Spiral){Stuff="2a8068",Craft=Craft.Crystal,Sides=8,Join=.6f,Share=.7f,Most=5});
        Work("book:Goro",
            new Matter("Jade ape",Craft.Crystal,"30ffa0","f8fff4"){Cells=6,Width=.07f,Gap=.05f,Inner=.65f,Base="0c4838",Second="1c7a60"},
            new Matter("Mossy bough",Craft.Vines,"60ff70","fbffd8"){Cells=11,Width=.06f,Gap=.04f,Way=SX,Base="2c2010",Second="24441c"});

        // She sleeps under the hill in winter. The cave is still warm and the blue in it is her dream.
        Ground("book:Grumm",new Turf("Mother bear",Mouth.Roots,"48a0ff","f0faff","1a1c28",Kerb.Claw,12,Poise.Bow,Order.Burst){Stuff="3a4660",Craft=Craft.Stars,Sides=9,Depth=1.5f});
        // The first tree is not dead, it is below. When its heart is asked for it stands up with the ground still on it.
        Ground("book:Osier",new Turf("Heartwood trunk|Heart's root",Mouth.Roots,"60ff30","fbffc0","2a1c10",Kerb.Root,16,Poise.Bow,Order.Spiral){Stuff="4a3420",Craft=Craft.Grain,Sides=13,Depth=1.6f,Join=1},
            new Turf("New shoot",Mouth.Bloom,"60ff30","fbffc0","1e2810",Kerb.Leaf,6,Poise.Bow,Order.Spiral){Stuff="3c7020",Craft=Craft.Vines,Most=3,Least=.5f});
        Work("book:Osier",
            new Matter("Heartwood trunk",Craft.Grain,"58ff28","fbffd0"){Cells=13,Width=.05f,Gap=.055f,Inner=.35f,Way=-SZ,Base="2a1c10",Second="4a3218"},
            new Matter("Bark ribs",Craft.Grain,"58ff28","fbffd0"){Cells=7,Width=.06f,Gap=.06f,Way=SZ,Base="4a2814"},
            new Matter("Green heart",Craft.Scales,"80ff30","ffffe0"){Cells=7,Width=.09f,Gap=.05f,Inner=.8f,Power=1.35f,Base="164008"},
            new Matter("Heart's root",Craft.Stream,"58ff28","fbffd0"){Cells=6,Width=.13f,Base="2a1c10"},
            new Matter("New shoot",Craft.Vines,"80ff30","ffffe0"){Cells=5,Width=.09f,Keeps=true});
        // The mountain sheds its leaves and they are written on. Blue light is let out along each break.
        Ground("book:Haldur",new Turf("Shale leaf",Mouth.Geode,"40b8ff","f4ffff","1c242e",Kerb.Slab,8,Poise.Lift,Order.Scatter){Stuff="444c58",Craft=Craft.Fissure,Sides=7,Most=6,Join=.55f,Share=.7f});
        Work("book:Haldur",
            new Matter("Shale leaf",Craft.Fissure,"30b0ff","f4ffff"){Cells=8,Width=.07f,Gap=.07f,Inner=.45f,Way=-SZ,Base="22283a",Second="34486a"});
        // A peak has roots as deep as it is high. Dawn is down there first and it comes up through the rock.
        Ground("book:Einar",new Turf("Summit",Mouth.Frost,"ffa850","fffbe8","2e2628",Kerb.Icicle,17,Poise.Lift,Order.Unzip){Stuff="a89ca8",Craft=Craft.Frost,Sides=10,Depth=1.5f,Tall=.65f});
        // It bores because the deep calls. The gallery behind it is lit with ore and the cutters are drinking that.
        Ground("book:Bilge",new Turf("Boring head|Boring machine",Mouth.Rend,"ffa020","fff8c0","2e2218",Kerb.Cog,14,Poise.March,Order.Burst){Stuff="5a5040",Craft=Craft.Traces,Sides=10,Depth=1.6f,Metal=.6f});
        Work("book:Bilge",
            new Matter("Boring head",Craft.Traces,"ff8a10","fffbd0"){Cells=11,Width=.07f,Gap=.055f,Inner=.5f,Base="24242c",Second="4a2c14",Metal=.6f},
            new Matter("Boring machine",Craft.Runes,"20f0c0","f0fff8"){Cells=10,Width=.08f,Gap=.03f,Way=SX,Base="10302e"});
        // The kite is a written charm for lightning, and it is answered. It comes down the characters and out by the key.
        Work("kind:43:0",
            new Matter("Storm kite",Craft.Storm,"38b0ff","ffffff"){Cells=8,Width=.075f,Inner=.6f,Way=-SZ,Base="3c4468",Second="8a8490"},
            new Matter("Brass key",Craft.Runes,"60d0ff","ffffff"){Cells=6,Width=.12f,Way=-SZ,Metal=.7f},
            new Matter("Kite tail",Craft.Stream,"ff5a30","fff0c0"){Cells=6,Width=.13f},
            new Matter("Paper bow",Craft.Runes,"ff5a30","fff0c0"){Cells=3,Width=.12f});
        // The junk sails on a piece of sky. The cloud opens in the grass for her and closes behind the rudder.
        Ground("book:Arashi",new Turf("Curled cloud",Mouth.Cloud,"70d0ff","ffffff","5a7ca0",Kerb.Puff,14,Poise.Float,Order.Spiral){Stuff="d0dce8",Craft=Craft.Storm,Sides=12,Join=1,Share=1.6f,Most=1});
        Work("book:Arashi",
            new Matter("Storm junk",Craft.Grain,"ff9a28","fffbd8"){Cells=11,Width=.055f,Gap=.045f,Inner=.35f,Way=SX,Base="24120e",Second="5a2414"},
            new Matter("Ribbed sail",Craft.Runes,"ffb030","fffbe0"){Cells=7,Width=.09f,Inner=.6f,Way=SZ,Base="5c1210",Second="a03018"},
            new Matter("Curled cloud",Craft.Storm,"58c0ff","ffffff"){Cells=8,Width=.07f,Inner=.6f,Base="8aa4c8"});
    }
}
