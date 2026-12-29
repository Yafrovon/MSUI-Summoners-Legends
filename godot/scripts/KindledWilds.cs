using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The crypt, the cats of the canopy, the raid camp, Razorfen, the night court and the felpack.
public partial class Valley
{
    static void KindleWilds()
    {
        // Three slabs of a giant. They are planted in his own grave, black to the bottom with gold threads in the dark.
        Ground("kind:11:1:Guard",new Turf("Shoulder blade",Mouth.Ink,"e8a828","fff0b8","201a12",Kerb.Rib,9,Poise.Bow,Order.Burst){Stuff="8c7c58",Craft=Craft.Runes,Sides=8,Most=8,Join=.9f,Least=.7f,Share=1.05f,Depth=1.5f});
        Work("kind:11:1:Guard",
            new Matter("Shoulder blade",Craft.Runes,"ffc848","fffbe0"){Cells=9,Width=.075f,Gap=.03f,Inner=.35f,Way=SZ,Base="4a3e28",Second="6a5c40"});
        // The cold comes up the shaft before the coffin does. Icicles hang inward over the edge.
        Ground("book:Osric",new Turf("Open grave|Ice coffin",Mouth.Frost,"3cb0ff","f0fcff","101c2c",Kerb.Icicle,11,Poise.Lift,Order.Spiral){Stuff="90bcd8",Craft=Craft.Frost,Sides=4,Depth=1.5f,Join=.4f,Tall=.4f});
        // A trap laid for grave robbers. The pit under it is older than the board and still has its teeth.
        Ground("book:Halvard",new Turf("Trap board",Mouth.Grave,"90ff60","f8ffd8","1c1a14",Kerb.Fang,10,Poise.Bow,Order.Unzip){Stuff="a09878",Craft=Craft.Fissure,Sides=4});
        Work("book:Halvard",
            new Matter("Trap board",Craft.Grain,"70f048","f8ffd8"){Cells=11,Width=.05f,Gap=.05f,Way=SX,Base="2e2010",Second="4a3820"},
            new Matter("Trap bar",Craft.Stream,"70f048","f8ffd8"){Cells=5,Width=.13f,Gap=.04f,Way=SX,Base="4e4430"},
            new Matter("Bait coin",Craft.Runes,"ffc020","fffbd0"){Cells=4,Width=.1f});
        // Every elbow comes down in a grave of its own. Violet marrow is handed on from joint to joint.
        Ground("book:Morcant",new Turf("Next forearm|Dead hand",Mouth.Grave,"a050ff","f4e8ff","1a1420",Kerb.Rib,6,Poise.Lift,Order.Spiral){Stuff="7a6a70",Craft=Craft.Fissure,Sides=5,Most=8,Join=.34f,Share=.6f,Least=.5f});
        Work("book:Morcant",
            new Matter("Next forearm",Craft.Stream,"a850ff","f8e8ff"){Cells=6,Width=.13f,Gap=.05f,Way=SX,Base="4c4038"},
            new Matter("Dead hand",Craft.Fissure,"c870ff","ffffff"){Cells=6,Gap=.055f,Inner=.5f,Way=SX,Base="4c4038"});

        // It never was a statue. The jungle keeps it asleep under the plinth, and jade light gets out as it wakes.
        Ground("rule:Pounce",new Turf("Guardian plinth",Mouth.Ring,"50ff90","f4ffd8","20281c",Kerb.Stele,8,Poise.Bow,Order.Spiral){Stuff="7c866a",Craft=Craft.Runes,Sides=4});
        Work("rule:Pounce",
            new Matter("Guardian plinth",Craft.Runes,"40ff80","f4ffd8"){Cells=8,Width=.075f,Gap=.03f,Base="3c4430"},
            new Matter("Temple guardian",Craft.Fissure,"40ff80","f4ffd8"){Cells=8,Gap=.06f,Inner=.35f,Way=-SX,Base="4a523c",Second="2c4424"},
            new Matter("Guardian forelegs",Craft.Fissure,"40ff80","f4ffd8"){Cells=4,Gap=.06f,Base="4a523c"},
            new Matter("Guardian hind legs",Craft.Fissure,"40ff80","f4ffd8"){Cells=4,Gap=.06f,Base="4a523c"},
            new Matter("Guardian rubble",Craft.Fissure,"40ff80","f4ffd8"){Cells=3,Gap=.08f,Keeps=true});
        // Midnight grows under these leaves. The hollow is full of it and something looks out before it jumps.
        Ground("kind:18:1:Mark",new Turf("Ear leaf",Mouth.Bloom,"20d0a0","e0fff0","10201c",Kerb.Leaf,11,Poise.Bow,Order.Spiral){Stuff="1f5a48",Craft=Craft.Vines,Sides=9,Join=.8f,Share=1.1f,Most=3});
        // The lawn is only the surface. Fins cut it, and the red one comes up from a long way down.
        Ground("book:Mosi",new Turf("Fin|Red belly",Mouth.Pool,"28b8ff","f0ffff","12283c",Kerb.Drop,9,Poise.Float,Order.Scatter){Stuff="6ac8f0",Craft=Craft.Stream,Sides=10,Depth=1.6f,Join=1,Share=1.6f});
        Work("book:Mosi",
            new Matter("Red belly",Craft.Scales,"ff4a38","ffe0a8"){Cells=10,Width=.065f,Gap=.03f,Inner=.4f,Way=SX,Base="24465a",Second="8a2418"},
            new Matter("Fin",Craft.Stream,"30d0ff","f0ffff"){Cells=4,Width=.14f,Base="204860"});
        // Grass that has stood still too long. It parts from the roots up and the hunter was always there.
        Ground("book:Taji",new Turf("Still grass|Grass mantis",Mouth.Bloom,"ffb030","fff8c8","2a2410",Kerb.Reed,14,Poise.Bow,Order.Scatter){Stuff="9a8a30",Craft=Craft.Grain,Sides=12,Join=1});
        Work("book:Taji",
            new Matter("Grass mantis",Craft.Vines,"ff70b0","fff0d8"){Cells=8,Width=.06f,Gap=.04f,Inner=.45f,Way=SZ,Base="6a3a50",Second="8a6a28"},
            new Matter("Mantis arm",Craft.Stream,"ff70b0","fff0d8"){Cells=5,Width=.12f,Way=SX,Base="6a3a50"},
            new Matter("Mantis hook",Craft.Fissure,"ffc030","fffbd8"){Cells=6,Gap=.06f,Way=SX,Keeps=true,Base="6a3a50"},
            new Matter("Mantis wing",Craft.Grain,"ffb040","fffbd8"){Cells=9,Width=.05f,Inner=.6f,Way=SZ,Base="8a4a68",Second="a08040"},
            new Matter("Still grass",Craft.Stream,"ffb030","fff8c8"){Cells=4,Width=.16f,Way=SZ,Base="4c4814"});

        // Four boars gave their tusks for it. The war cry carved in them is red hot by the second turn.
        Work("kind:9:0",
            new Matter("Tusk wheel",Craft.Runes,"ff7018","fff0a0"){Cells=9,Width=.08f,Gap=.045f,Inner=.45f,Base="5a4020",Second="8a6a38"});
        // The three faces are lit from the war fire below the camp. It opens for them and burns while they shout.
        Ground("kind:9:1:Rally",new Turf("Totem head|Totem stone",Mouth.Burn,"ff5018","ffe080","2c1a12",Kerb.Flame,13,Poise.Bow,Order.Spiral){Stuff="7a2c18",Craft=Craft.Char,Sides=9,Join=.9f});
        // The wheels stand in two ruts that were cut in another war, and the light in them has not gone out.
        Ground("kind:9:1:Roar",new Turf("Horn cart|Horn wheel",Mouth.Rend,"50f090","f4ffe0","2a2416",Kerb.Splinter,12,Poise.Lift,Order.Burst){Stuff="5a4a28",Craft=Craft.Stream,Sides=8,Join=.8f});
        Work("kind:9:1:Roar",
            new Matter("Siege horn",Craft.Stream,"40f088","f8ffe8"){Cells=9,Width=.1f,Gap=.03f,Inner=.5f,Way=SX,Base="5a4c2c",Second="7a6a40"},
            new Matter("Horn cart",Craft.Runes,"40f088","f8ffe8"){Cells=10,Width=.07f,Gap=.03f,Base="3a2814"},
            new Matter("Horn wheel",Craft.Runes,"40f088","f8ffe8"){Cells=6,Width=.09f,Base="3a2814"});
        // The drum sits over a pit so the ground is its other skin. Fire jumps in it at every stroke.
        Ground("kind:9:2:WarSong",new Turf("War drum|Drum tusks",Mouth.Burn,"ff4818","ffd868","2a1812",Kerb.Fang,12,Poise.Bow,Order.Burst){Stuff="a08450",Craft=Craft.Runes,Sides=10},
            new Turf("Song mast",Mouth.Ring,"ff4818","ffd868","2a1812",Kerb.Splinter,5,Poise.Lift,Order.Spiral){Stuff="5a3a20",Craft=Craft.Runes,Least=.5f});
        Work("kind:9:2:WarSong",
            new Matter("Drum tusks",Craft.Runes,"ff5a18","ffe890"){Cells=9,Width=.075f,Gap=.035f,Way=SZ,Base="6a5630"},
            new Matter("Drum mallet",Craft.Char,"ff5a18","ffe890"){Cells=5,Gap=.06f,Base="5a4424"},
            new Matter("Song mast",Craft.Runes,"ff5a18","ffe890"){Cells=14,Width=.1f,Way=SZ});
        // Gold runs in the wheel ruts. The wolf in front was carved to be ridden into the sun.
        Ground("book:Moktar",new Turf("Chariot wheel",Mouth.Burn,"ffb020","fff8c0","3a2810",Kerb.Flame,8,Poise.March,Order.Burst){Stuff="7a5418",Craft=Craft.Char,Sides=9,Most=4,Join=1,Share=1.3f});
        Work("book:Moktar",
            new Matter("Wolf chariot",Craft.Grain,"ffb018","fffbd0"){Cells=11,Width=.06f,Gap=.05f,Inner=.4f,Way=SX,Base="4a2c0c",Second="6a4414"},
            new Matter("Chariot wheel",Craft.Runes,"ffb018","fffbd0"){Cells=6,Width=.1f,Gap=.03f,Base="4a2c0c"});
        // The pillory has a place under every camp. It rises on violet light with the names of the last to wear it.
        Ground("book:Zurgash",new Turf("Pillory posts",Mouth.Grave,"c050ff","fce8ff","201620",Kerb.Splinter,11,Poise.Bow,Order.Unzip){Stuff="5a4040",Craft=Craft.Runes,Sides=4});
        Work("book:Zurgash",
            new Matter("Pillory posts",Craft.Runes,"b848ff","fce8ff"){Cells=11,Width=.07f,Gap=.03f,Way=SZ,Base="2e2024"},
            new Matter("Pillory board",Craft.Runes,"b848ff","fce8ff"){Cells=9,Width=.09f,Way=SY,Base="3a2830"},
            new Matter("Headsman axe",Craft.Fissure,"ff3050","ffd8e0"){Cells=8,Gap=.06f,Inner=.4f,Way=-SZ,Base="2c2834",Metal=.6f});
        // Quills that were planted grew. The one that drills has a fire winding down its bands.
        Ground("kind:37:0",new Turf("Turf quill",Mouth.Roots,"ff8a28","fff0b0","2e1e12",Kerb.Thorn,6,Poise.Bow,Order.Spiral){Stuff="a07038",Craft=Craft.Grain,Most=3,Least=.5f});
        Work("kind:37:0",
            new Matter("Banded quill",Craft.Stream,"ff6a10","fff0a0"){Cells=11,Width=.12f,Gap=.05f,Inner=.6f,Way=SX,Base="7a4a24",Second="3a1c10"},
            new Matter("Turf quill",Craft.Stream,"ff6a10","fff0a0"){Cells=8,Width=.12f,Way=SX,Base="7a4a24"});
        // Snout and all, the old boar comes up through the roots. There is a forge behind its ring.
        Ground("kind:37:1:Strip",new Turf("Snout plate|Nose ring",Mouth.Rend,"ffc028","fffbd0","3a2616",Kerb.Clod,11,Poise.Lift,Order.Burst){Stuff="5a3c20",Craft=Craft.Fissure,Most=3,Share=1.2f});
        Work("kind:37:1:Strip",
            new Matter("Snout plate",Craft.Fissure,"ffb018","fffbd0"){Cells=7,Gap=.06f,Inner=.4f,Way=SX,Base="8a6048",Second="5a3830"},
            new Matter("Nose ring",Craft.Runes,"ffc828","fffbe0"){Cells=5,Width=.14f,Metal=.7f});
        // A pair of burrows, and blue starlight at the bottom of each where the prickles are sharpened.
        Ground("book:Tukka",new Turf("Hedgehog$|Curled hedgehog",Mouth.Roots,"38a8ff","e8faff","24201a",Kerb.Needle,10,Poise.Bow,Order.Scatter){Stuff="7898b0",Craft=Craft.Frost,Most=4,Join=.5f});
        // The bow is a briar that was asked to bend. It is still rooted, and so is whatever it pins.
        Ground("book:Krik",new Turf("Briar bow|Pinning needle",Mouth.Roots,"50ff80","f4ffd8","1e2814",Kerb.Thorn,9,Poise.Bow,Order.Spiral){Stuff="50401c",Craft=Craft.Vines,Most=4,Over=.4f});

        // Black glass poured flat. The mirror stands up out of it and the light stays inside both.
        Ground("book:Malveth",new Turf("Standing glass",Mouth.Iris,"58c8ff","f4ffff","141c30",Kerb.Crystal,10,Poise.Float,Order.Spiral){Stuff="6c84b0",Craft=Craft.Crystal,Sides=12});
        // The dream leaks out under their hooves, ink with green stars in it.
        Ground("book:Orbazul",new Turf("Night mare",Mouth.Ink,"50ff98","f0ffe8","12141e",Kerb.Puff,9,Poise.Float,Order.Spiral){Stuff="3a4060",Craft=Craft.Stars,Sides=9,Join=.5f});
        Work("book:Orbazul",
            new Matter("Night mare",Craft.Storm,"40ff90","f4ffe8"){Cells=9,Width=.055f,Inner=.35f,Way=SZ,Base="161a30",Second="2c2050"},
            new Matter("Mare's foreleg",Craft.Stream,"40ff90","f4ffe8"){Cells=5,Width=.12f,Way=-SZ,Base="161a30"});
        // Claws do not mark this turf, they open it. What is under the smoke shows green in the furrows.
        Ground("kind:14:1:Blight",new Turf("Gouged turf|Hound's paw",Mouth.Rend,"a0f028","f4ffb0","1e2414",Kerb.Claw,7,Poise.Bow,Order.Unzip){Stuff="4a4844",Craft=Craft.Fissure,Join=.8f,Share=.9f,Most=4});
        // The post was cut from a hanging tree and it has kept its ring. The howl comes up out of the hole.
        Ground("kind:14:1:Mark",new Turf("Hunt post",Mouth.Burn,"90ff30","f8ffb8","20240f",Kerb.Claw,8,Poise.Bow,Order.Burst){Stuff="4c4a48",Craft=Craft.Runes,Sides=8});
        // The bowl is set on a well that goes down past the dead. Its rim is claws and every one of them is lit.
        Ground("book:Agreth",new Turf("Feeding bowl",Mouth.Well,"80d8ff","ffffff","1c2430",Kerb.Claw,11,Poise.Bow,Order.Spiral){Stuff="4a4050",Craft=Craft.Runes,Sides=11,Depth=1.6f});
        Work("book:Agreth",
            new Matter("Feeding bowl",Craft.Runes,"70d0ff","ffffff"){Cells=11,Width=.07f,Gap=.035f,Inner=.35f,Way=SZ,Base="241e24",Second="3e3040"});
    }
}
