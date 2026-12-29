using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The observatory, the ogrehold, the deep sea, the charnel yard, the hedge folk and the haunted house.
public partial class Valley
{
    static void KindleHalls()
    {
        // The seed freezes the water in the soil first. Violet cracks run out and the spikes follow them.
        Ground("kind:1:1:Nova",new Turf("Ice spike|Ice round the foe",Mouth.Frost,"8078ff","f4f0ff","1c1840",Kerb.Crystal,9,Poise.Lift,Order.Scatter){Stuff="5a50b0",Craft=Craft.Crystal,Sides=9,Most=6,Join=.9f,Share=1.3f});
        // Weather with a mind. The charge walks about inside it and looks for somebody.
        Work("kind:1",
            new Matter("Thunderhead",Craft.Storm,"ffa838","fffbe0"){Cells=8,Width=.075f,Inner=.75f,Power=1.35f,Base="14162a",Second="3a2a4c"});
        // The tide has a door here. It is open before the wave stands up and it takes the last of the foam.
        Ground("book:Maud",new Turf("Great wave",Mouth.Pool,"30a8ff","f0ffff","0c2844",Kerb.Shell,12,Poise.Lift,Order.Unzip){Stuff="a8c8d8",Craft=Craft.Stream,Sides=12,Depth=1.4f,Reach=.92f});
        // Each cell is blown onto a mould ring. The hot glass runs round it and the seal cools with him inside.
        Ground("book:Elowen",new Turf("Glass cell|Cell ribs",Mouth.Ring,"ff9a30","fff8d0","2c2420",Kerb.Drop,8,Poise.Bow,Order.Spiral){Stuff="d88838",Craft=Craft.Stream,Sides=8,Join=.4f});
        // A star that lands goes on falling. Its crater has no floor, only more of the night.
        Ground("book:Sabine",new Turf("Star crater",Mouth.Iris,"ffd060","ffffff","10142c",Kerb.Crystal,7,Poise.Float,Order.Burst){Stuff="8088b0",Craft=Craft.Stars,Sides=10,Most=5,Join=.3f,Least=.7f});
        // The word that ends the sentence. It is written on the turf first and stands up out of its own ink.
        Ground("book:Heloise",new Turf("Closing bracket",Mouth.Ink,"9050ff","f8f0ff","180c34",Kerb.Needle,7,Poise.Bow,Order.Spiral){Stuff="402880",Craft=Craft.Runes,Sides=6,Over=.7f,Least=.8f});
        Work("book:Heloise",
            new Matter("Closing bracket",Craft.Runes,"a058ff","fff8ff"){Cells=9,Width=.09f,Gap=.03f,Inner=.5f,Way=SZ,Base="221048",Second="44208a"},
            new Matter("Foe's writing",Craft.Stream,"38ff98","f4fff0"){Cells=4,Width=.18f,Inner=.6f,Way=SZ,Base="0c4028"},
            new Matter("Answered writing",Craft.Stream,"b060ff","fff8ff"){Cells=4,Width=.18f,Inner=.6f,Way=SZ,Base="2a1258",Keeps=true});

        // The mill ground more than corn. What went between the stones is still trying to get out.
        Ground("kind:19:0",new Turf("Millstone$|Rolling rut",Mouth.Rend,"ffa030","fff4c0","2a1e14",Kerb.Cobble,9,Poise.Lift,Order.Unzip){Stuff="6a5c48",Craft=Craft.Fissure,Most=3,Share=1.2f});
        Work("kind:19:0",
            new Matter("Millstone knot",Craft.Weave,"ff9a20","fff4c0"){Cells=5,Width=.08f},
            new Matter("Millstone$",Craft.Runes,"ff9a20","fff4c0"){Cells=8,Width=.075f,Gap=.055f,Inner=.45f,Base="3e362a",Second="5a4c38"},
            new Matter("Swinging rope",Craft.Weave,"ff9a20","fff4c0"){Cells=7,Width=.1f,Way=SZ});
        // It was on the fire this morning and it has kept the fire. The bell in it is angry.
        Work("kind:19:1:Bash",
            new Matter("Brow griddle",Craft.Char,"ff5a18","ffe890"){Cells=8,Width=.06f,Gap=.06f,Inner=.4f,Base="1c1a1c",Second="3a1c14"},
            new Matter("Griddle strap",Craft.Runes,"ff5a18","ffe890"){Cells=8,Width=.09f},
            new Matter("Bell note",Craft.Stream,"ffa028","fff8d0"){Cells=5,Width=.14f,Keeps=true});
        // The field makes fists back. Slabs stand up in the places where his came down.
        Ground("book:Grok",new Turf("Stone fist|Standing earth",Mouth.Rend,"ff7a28","fff0a8","342414",Kerb.Slab,11,Poise.Lift,Order.Burst){Stuff="5a4630",Craft=Craft.Fissure,Sides=8,Most=6,Join=.8f,Share=1f});
        // He throws it out of a soup of tide water that was only ever as wide as he is.
        Ground("book:Umbo",new Turf("Great belly",Mouth.Pool,"30d0ff","f8ffff","20303c",Kerb.Coin,10,Poise.Bow,Order.Spiral){Stuff="6a4030",Craft=Craft.Runes,Sides=10,Most=1,Out=false});
        // Painted with every feast it ever held. The spirals are swallowing, and the tide goes in at the middle.
        Work("book:Umbo",
            new Matter("Great belly",Craft.Runes,"30d0ff","f8ffff"){Cells=9,Width=.085f,Gap=.03f,Inner=.45f,Way=SZ,Base="2c4458",Second="6a3420"},
            new Matter("Hide plate",Craft.Scales,"30d0ff","f8ffff"){Cells=5,Width=.08f,Keeps=true,Base="2c4458"});
        // The hillside goes missing from below. Shale stands in the wound with the green deep behind it.
        Ground("book:Kragg",new Turf("Ledge|Loose slab|Last plate",Mouth.Geode,"40ffb0","f0fff0","1c2826",Kerb.Slab,12,Poise.Lift,Order.Scatter){Stuff="38484a",Craft=Craft.Fissure,Sides=7,Most=4,Join=.8f,Share=1.2f,Depth=1.4f});
        // Two giants are buried here with their hands up. The palms have the sun in them.
        Ground("book:Lug",new Turf("Great hand",Mouth.Rend,"ffb828","fffbd0","301e12",Kerb.Clod,13,Poise.Lift,Order.Spiral){Stuff="5a3a20",Craft=Craft.Fissure,Sides=9,Join=.45f,Depth=1.4f});
        Work("book:Lug",
            new Matter("Great hand",Craft.Fissure,"ffb020","fffbd0"){Cells=9,Width=.065f,Gap=.055f,Inner=.4f,Way=SZ,Base="3a2212",Second="5c3a1c"},
            new Matter("Clap ring",Craft.Stream,"ffb020","fffbd0"){Cells=8,Width=.12f,Keeps=true});

        // It is one animal, pool and head and spit. The hunger in it is a brighter green than the rest.
        Work("kind:34:1:Brand",
            new Matter("Acid head",Craft.Stream,"d8ff20","ffffc0"){Cells=9,Width=.1f,Gap=.035f,Inner=.7f,Way=SZ,Base="1c2c06",Second="4a5c08"},
            new Matter("Acid glob",Craft.Fissure,"e8ff28","ffffd0"){Cells=5,Gap=.07f,Inner=.8f,Way=SX,Base="263806"},
            new Matter("Acid crown",Craft.Stream,"e8ff28","ffffd0"){Cells=6,Width=.13f,Way=SZ,Keeps=true,Base="263806"},
            new Matter("Acid coat",Craft.Stream,"e8ff28","ffffd0"){Cells=6,Width=.12f,Way=-SZ,Keeps=true,Base="263806"});
        // The globe breaks and the sea under it answers. Every spout has a throat of its own.
        Ground("kind:34:1:Nova",new Turf("Spout|Salt on the foe",Mouth.Pool,"30d0ff","f4ffff","102c40",Kerb.Icicle,9,Poise.Bow,Order.Burst){Stuff="88b8cc",Craft=Craft.Frost,Sides=9,Most=3,Join=.9f,Share=1.4f});
        // Six drops of a sea with a storm on it. You can see the lightning through the water.
        Work("kind:34:1:Volley",
            new Matter("Great drop",Craft.Storm,"40d8ff","ffffff"){Cells=6,Width=.08f,Inner=.8f,Power=1.25f,Way=SX,Base="08305a",Second="1878a8"},
            new Matter("Circling bead",Craft.Stars,"a0f0ff","ffffff"){Cells=2,Width=.14f},
            new Matter("Salt splash",Craft.Stream,"40d8ff","ffffff"){Cells=7,Width=.12f,Way=SZ,Keeps=true,Base="0c3c68"},
            new Matter("Salt left behind",Craft.Crystal,"a0f0ff","ffffff"){Cells=4,Gap=.05f,Keeps=true});
        Ground("kind:34:1:Volley",new Turf("Salt splash|Salt left behind",Mouth.Geode,"50d0ff","f8ffff","2a3440",Kerb.Crystal,7,Poise.Lift,Order.Scatter){Stuff="b0b4b8",Craft=Craft.Crystal,Most=6,Join=.5f});
        // The ward was anchored in the turf. Its foundation shows for as long as the acid needs to find it.
        Ground("kind:34:1:Strip",new Turf("Ward plate|What is left of it",Mouth.Ring,"b8f020","fdffc0","1c2030",Kerb.Scale,12,Poise.Bow,Order.Spiral){Stuff="5a6698",Craft=Craft.Runes,Sides=12});
        // The sea comes to him, boils away and leaves its bed. The salt is lit from under the pan.
        Ground("book:Krathos",new Turf("Sea round the feet|Salt pan|Salt boot",Mouth.Pool,"58d8ff","ffffff","20343c",Kerb.Crystal,11,Poise.Lift,Order.Scatter){Stuff="c8c0b0",Craft=Craft.Crystal,Sides=9,Join=.4f});

        // Feathers of stone go on into the ground. The turf closes over each with the light still in it.
        Ground("basic:Rend",new Turf("Stone feather",Mouth.Seam,"ffb850","fffbe8","2c2820",Kerb.Splinter,4,Poise.Bow,Order.Burst){Stuff="6a6252",Craft=Craft.Fissure,In=false,Join=.5f,Share=.5f});
        // The angel came down off the vault. Mourners' light is in the stone and leaves by every feather.
        Work("basic:Rend",
            new Matter("Angel's wing",Craft.Grain,"ffb850","fffbe8"){Cells=11,Width=.06f,Gap=.05f,Inner=.4f,Way=SZ,Base="48443a",Second="6a6252"},
            new Matter("Stone feather",Craft.Fissure,"ffb850","fffbe8"){Cells=4,Gap=.07f,Keeps=true,Base="48443a"});
        // Five fingers on one shin. The itch runs out along them and it is green by the time it gets to the claws.
        Work("kind:36:1:Rip",
            new Matter("Shin bone haft",Craft.Runes,"60ffa0","f4fff0"){Cells=6,Width=.09f,Gap=.04f,Way=SZ,Base="544a34"},
            new Matter("Finger bone",Craft.Stream,"60ffa0","f4fff0"){Cells=4,Width=.15f,Way=SZ,Base="544a34"},
            new Matter("Finger claw",Craft.Fissure,"a0ff40","ffffd0"){Cells=4,Gap=.09f,Way=SZ,Keeps=true,Base="544a34"});
        // The gas found the vault. It burns behind the lettering and the turf round it is already yellow.
        Ground("book:Gnaw",new Turf("Grave kerb|Ledger stone",Mouth.Grave,"b8ff28","ffffc0","22241a",Kerb.Stele,10,Poise.Bow,Order.Unzip){Stuff="6c6a58",Craft=Craft.Runes,Sides=4},
            new Turf("Gas under the turf",Mouth.Cloud,"b8ff28","ffffc0","22301a",Kerb.Puff,5,Poise.Float,Order.Scatter){Stuff="60803a",Craft=Craft.Stream,Most=5,Least=.5f});
        Work("book:Gnaw",
            new Matter("Ledger stone",Craft.Runes,"b0ff20","ffffd0"){Cells=9,Width=.08f,Gap=.05f,Inner=.35f,Way=SX,Base="3e3c32"},
            new Matter("Grave kerb",Craft.Fissure,"b0ff20","ffffd0"){Cells=8,Gap=.05f,Base="3e3c32"});
        // A house for one. It was built from the roof down, and the stair goes on under the door.
        Ground("book:Fletcher",new Turf("Tomb house",Mouth.Grave,"60ffc0","f4fff4","1a201e",Kerb.Candle,12,Poise.Lift,Order.Spiral){Stuff="8c9080",Craft=Craft.Runes,Sides=4,Depth=1.6f});
        // He keeps it where it will ripen. The hole breathes, and the meat has started to think.
        Ground("book:Morsel",new Turf("Cut of meat|Healing",Mouth.Pool,"a0e830","ffffb8","2a1c14",Kerb.Mushroom,9,Poise.Bow,Order.Scatter){Stuff="6a5030",Craft=Craft.Stream,Sides=9,Join=.9f,Share=1});
        Work("book:Morsel",
            new Matter("Cut of meat",Craft.Vines,"b0ff28","ffffc0"){Cells=7,Width=.075f,Gap=.06f,Inner=.55f,Base="54121a",Second="2c3410"},
            new Matter("Grub",Craft.Stream,"b0ff28","ffffc0"){Cells=4,Width=.16f,Inner=.7f,Way=SZ,Keeps=true});

        // Lantern moth. The lamp is lit all the way out to the hem and the eyes on the wings look back.
        Work("kind:30:0",
            new Matter("Wing hem",Craft.Vines,"b0ff30","ffffd0"){Cells=5,Width=.08f},
            new Matter("Wing eye",Craft.Stars,"ff6a18","fff8c0"){Cells=2,Width=.2f},
            new Matter("Wing",Craft.Grain,"ff9a10","fffbc0"){Cells=7,Width=.07f,Inner=.75f,Power=1.3f,Way=SZ,Base="8a4408",Second="c07818"},
            new Matter("Fallen wing",Craft.Grain,"ff9a10","fffbc0"){Cells=7,Width=.07f,Inner=.75f,Way=SZ,Keeps=true,Base="8a4408"},
            new Matter("Thorax",Craft.Fissure,"ffa020","fffbc0"){Cells=4,Gap=.09f},
            new Matter("Lamp",Craft.Storm,"ffc030","ffffff"){Cells=3,Width=.12f,Power=1.4f});
        // Each of them stands by a pond nobody else can see. The rose is only the part above the water.
        Ground("rule:Mend",new Turf("Pad|Stem",Mouth.Pool,"ff70c0","fff4e8","143a34",Kerb.Petal,9,Poise.Bow,Order.Spiral){Stuff="d86898",Craft=Craft.Vines,Sides=10,Join=1.1f,Share=1.15f});
        Work("rule:Mend",
            new Matter("Petal",Craft.Vines,"ff58b0","fff8e8"){Cells=5,Width=.08f,Inner=.65f,Way=SZ,Base="a02868",Second="e87898"},
            new Matter("Pad",Craft.Vines,"40ff90","f4ffd8"){Cells=7,Width=.07f,Base="0e4a34"},
            new Matter("Stem",Craft.Stream,"40ff90","f4ffd8"){Cells=4,Width=.18f,Way=SZ},
            new Matter("Thorn",Craft.Fissure,"ff3040","ffd8b0"){Cells=4,Gap=.09f,Way=SZ,Base="4a0c1c"});
        // Resin wells up where it stands and the old wood under the lawn closes over it again.
        Ground("book:Calanthe",new Turf("Resin$|Slow run",Mouth.Pool,"ffae28","fffbc8","3a2410",Kerb.Root,9,Poise.Bow,Order.Spiral){Stuff="6a3c18",Craft=Craft.Grain,Sides=9,Over=.6f,Least=.8f});

        // The cold came down the chain. It has been in the hall longer than the light has.
        Ground("kind:32:1:Nova",new Turf("Chandelier|Ice grip",Mouth.Frost,"40c8ff","f4ffff","142630",Kerb.Icicle,11,Poise.Lift,Order.Burst){Stuff="8ab4c0",Craft=Craft.Frost,Sides=9,Join=.6f,Most=3});
        // There is a crypt under the chapel under the lawn. The bellows are down there and so is the player.
        Ground("book:Odette",new Turf("Organ",Mouth.Grave,"40ffd8","f0ffff","16201f",Kerb.Candle,14,Poise.Lift,Order.Unzip){Stuff="a0a890",Craft=Craft.Runes,Sides=4,Depth=1.5f});
    }
}
