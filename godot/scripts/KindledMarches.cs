using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Riflemen, the Scarlet companies, plague walkers, tallstriders, the Deadwatch and the pack of Riverpaw.
public partial class Valley
{
    static void KindleMarches()
    {
        // A cartridge made of one long burning sentence. The words in the paper are the powder.
        Work("catalog:Dwarf Rifleman:2:Powder Shot",
            new Matter("Paper band",Craft.Runes,"ff3a18","ffe070"){Cells=3,Width=.1f},
            new Matter("Paper",Craft.Runes,"ff6a18","fff0a0"){Cells=5,Width=.08f,Gap=.03f,Way=SZ,Base="8a6a40"},
            new Matter("Wadding",Craft.Char,"ff5a10","ffe080"){Cells=4,Gap=.08f,Base="3a2a1c"},
            new Matter("Petal",Craft.Runes,"ff6a18","fff0a0"){Cells=4,Width=.09f,Keeps=true,Base="7a5a34"},
            new Matter("Rod",Craft.Stream,"ff8a20","fff0a0"){Cells=6,Width=.12f,Way=SZ});
        // The paper opens on the turf as a flower of fire, so the grass under it chars into one first.
        Ground("catalog:Dwarf Rifleman:2:Powder Shot",new Turf("Petal",Mouth.Burn,"ff6418","fff0a0","2a1a12",Kerb.Flame,7,Poise.Fold,Order.Spiral){Stuff="4a2410",Craft=Craft.Char,Sides=8});
        // The slug is a coal in an iron coat. The rest is a rowan staff that has sworn to hold still.
        Work("book:Bram",
            new Matter("Rest pole",Craft.Runes,"ff7a18","ffe890"){Cells=12,Width=.09f,Way=SZ,Base="38200f"},
            new Matter("Rest fork",Craft.Fissure,"ff7a18","ffe890"){Cells=4,Gap=.06f},
            new Matter("Rest horn",Craft.Stream,"ff7a18","ffe890"){Cells=3,Width=.13f},
            new Matter("Slug body",Craft.Char,"ff4a08","ffe070"){Cells=5,Gap=.08f,Inner=.6f,Way=SZ,Base="2c2a30"},
            new Matter("Slug nose",Craft.Fissure,"ff4a08","ffe070"){Cells=4,Gap=.07f,Base="2c2a30"},
            new Matter("Held nose",Craft.Char,"ff4a08","ffe070"){Cells=4,Gap=.08f,Keeps=true},
            new Matter("Case",Craft.Runes,"ffa820","fff0a0"){Cells=5,Way=SZ,Metal=.7f});
        Ground("book:Bram",new Turf("Rest pole",Mouth.Ring,"ff7a18","ffe890","2c1e14",Kerb.Coin,6,Poise.Lift,Order.Spiral){Stuff="5a3a1c",Craft=Craft.Runes,Sides=6,Least=.55f});
        // The tracer pulls the wind after it through the ground. A green seam runs ahead of the flying sods.
        Ground("book:Flint",new Turf("Sod",Mouth.Seam,"50ff90","f0fff0","24301a",Kerb.Reed,8,Poise.Bow,Order.Unzip){Stuff="4a7a2a",Craft=Craft.Stream,Most=4,Share=1.1f,Out=false});
        // The fetters were forged under the field. It gives up the iron glowing and takes back whatever is still held.
        Ground("catalog:Scarlet Champion:1:Axe Hook",new Turf("Fetter$|Fetter link|Drag weight",Mouth.Ring,"ff5a1f","ffe080","2a1a18",Kerb.Link,8,Poise.Lift,Order.Burst){Stuff="584850",Craft=Craft.Runes,Sides=8,Metal=.7f});
        Work("catalog:Scarlet Champion:1:Axe Hook",
            new Matter("Crook",Craft.Fissure,"ff5010","ffe080"){Cells=4,Gap=.07f,Base="2a1c1c"},
            new Matter("Barb",Craft.Stream,"ff5010","ffe080"){Cells=3,Width=.14f},
            new Matter("Fetter",Craft.Runes,"ff5a1f","ffe080"){Cells=7,Metal=.6f,Keeps=true},
            new Matter("Drag weight",Craft.Char,"ff5a1f","ffe080"){Cells=5,Gap=.07f,Inner=.5f,Keeps=true,Base="30242a"});
        // His coals lie in a bed of ash and the trench is cut through a field already on fire below.
        Ground("book:Halden",new Turf("Coal",Mouth.Burn,"ff5a1f","ffe890","2a1612",Kerb.Flame,5,Poise.Bow,Order.Spiral){Stuff="6a2414",Craft=Craft.Char,Sides=7,Most=14,Share=.2f,Join=.2f,Least=.3f},
            new Turf("Trench$",Mouth.Seam,"ff4010","ffd860","2c1812",Kerb.Blade,12,Poise.Lift,Order.Unzip){Stuff="481c14",Craft=Craft.Fissure,Depth=1.4f,Most=4,Share=1.4f});
        // The mill race runs under the lawn. A round of keystones opens over it and the wheel sits down in the water.
        Ground("book:Ulric",new Turf("Voussoir|Iron tyre",Mouth.Well,"2f9cff","e0f8ff","1c2838",Kerb.Slab,12,Poise.Bow,Order.Spiral){Stuff="44566e",Craft=Craft.Runes,Sides=12,Depth=1.4f,Most=2,Share=1.6f});
        // Moat water kept too long. It turns slowly, it is lit from under the weed, and the pike is still down there.
        Ground("book:Bertram",new Turf("Black pool",Mouth.Pool,"2fb4ff","e8fff4","10283a",Kerb.Reed,11,Poise.Bow,Order.Spiral){Stuff="2c5a48",Craft=Craft.Stream,Sides=11,Depth=1.5f,Most=1});
        Work("book:Bertram",new Matter("Black pool",Craft.Stream,"2fb4ff","d8fff0"){Cells=3,Base="0c2230",Power=1.3f});
        // Harness that knows the drill. Orders run round the leather and the buckle is hot with being obeyed.
        Work("catalog:Scarlet Commander:1:Mace Drill",
            new Matter("Strap$",Craft.Weave,"ff6a18","ffe890"){Cells=7,Width=.07f,Gap=.03f,Base="3a1812"},
            new Matter("Buckle plate",Craft.Runes,"ff3a20","ffd870"){Cells=5,Width=.08f,Base="6a1018"},
            new Matter("Buckle rim",Craft.Stream,"ffb020","fff4b0"){Cells=4,Width=.11f,Metal=.7f},
            new Matter("Drill collar",Craft.Runes,"ff6a18","ffe890"){Cells=6,Metal=.6f},
            new Matter("Drill flute",Craft.Stream,"ff5a10","ffe890"){Cells=4,Width=.14f,Inner=.6f});
        // Empty boots, and the drill square they remember. It is laid under each of them as they come down in step.
        Ground("catalog:Scarlet Commander:2:March",new Turf("Sole",Mouth.Burn,"ff4a1f","ffe080","2e1814",Kerb.Blade,8,Poise.March,Order.Burst){Stuff="8a2028",Craft=Craft.Runes,Sides=4,Most=5,Least=.6f});
        // Mercy has a basin of its own. Silver leaves stand round the water until the curse is washed off.
        Ground("catalog:Scarlet Inquisitor:2:Absolution",new Turf("Water bell",Mouth.Pool,"4aa8ff","f0ffff","24384e",Kerb.Leaf,10,Poise.Bow,Order.Spiral){Stuff="90a4c0",Craft=Craft.Stream,Sides=10,Metal=.6f});
        // Boards from a plague cart. Every name chalked on them is still ill, and they light as the boards meet.
        Work("kind:72:0",
            new Matter("Carved board",Craft.Runes,"a0f020","f4ffa0"){Cells=9,Width=.08f,Gap=.035f,Way=SZ,Base="2e2414",Second="4a3a18"},
            new Matter("Handle board",Craft.Grain,"a0f020","f4ffa0"){Cells=6,Width=.06f,Gap=.04f,Way=SZ,Base="2e2414"});
        // It has been taking what it wants for years. What it took is still going up the marrow.
        Work("kind:72:1:Drain",
            new Matter("Upper bone",Craft.Stream,"70f038","f0ffb0"){Cells=6,Width=.12f,Gap=.04f,Way=-SX,Base="5a5238"},
            new Matter("Forearm",Craft.Stream,"70f038","f0ffb0"){Cells=6,Width=.12f,Gap=.04f,Way=-SX,Base="5a5238"},
            new Matter("Palm bones",Craft.Fissure,"38d8ff","e0ffff"){Cells=5,Gap=.05f,Way=-SX,Base="5a5238"},
            new Matter("Finger bones",Craft.Fissure,"38d8ff","e0ffff"){Cells=5,Gap=.05f,Way=-SX,Base="5a5238"});
        // A head that still has the fever. It is lit from the inside and shows at every place the skin has gone.
        Work("kind:72:1:Blight",
            new Matter("Dead head",Craft.Fissure,"80ff28","f4ffa0"){Cells=6,Gap=.055f,Inner=.45f,Base="44502c",Second="5a3a4a"},
            new Matter("Dead jaw",Craft.Fissure,"80ff28","f4ffa0"){Cells=5,Gap=.055f,Base="44502c"});
        // It was put in shallow. The hole it rolls out of and the one it sinks into are the same illness.
        Ground("kind:72:1:Blight",new Turf("Dead head|Dead jaw",Mouth.Ink,"80ff28","f4ffa0","1c2212",Kerb.Mushroom,8,Poise.Bow,Order.Scatter){Stuff="54603a",Craft=Craft.Stream,Sides=8,Most=2,Least=.7f});
        // The doctor's mask, and what it was built to keep out. It got in, and it looks through the glass.
        Work("book:Clive",
            new Matter("Fever mask",Craft.Fissure,"ff6a10","ffe070"){Cells=7,Width=.065f,Gap=.05f,Inner=.5f,Way=SX,Base="3a2014",Second="5a2a14"},
            new Matter("Fever hat",Craft.Stars,"ffa020","fff0a0"){Cells=9,Base="201a18"},
            new Matter("Lens glass",Craft.Storm,"ff8a10","fff4b0"){Cells=3,Width=.12f,Keeps=true});
        // Lead that keeps its melt. The moulds open on a pot that has been hot since the first one was poured.
        Ground("book:Otis",new Turf("Boot mould|Lead boots",Mouth.Geode,"58d8ff","f0ffff","22242c",Kerb.Slab,9,Poise.Lift,Order.Burst){Stuff="4a4c60",Craft=Craft.Traces,Sides=8,Metal=.7f});
        Work("book:Otis",
            new Matter("Boot mould",Craft.Traces,"50d0ff","f0ffff"){Cells=6,Width=.07f,Gap=.04f,Way=SZ,Base="2c2c38"},
            new Matter("Lead pig",Craft.Runes,"70e0ff","ffffff"){Cells=6,Gap=.03f,Way=SX,Metal=.8f},
            new Matter("Lead boots",Craft.Frost,"70e0ff","ffffff"){Cells=6,Width=.06f,Keeps=true,Metal=.8f});

        // A fan of eyes. Each one opens as the wheel comes round, and all of them are watching the clock.
        Work("kind:84:1:Gust",
            new Matter("Wheel boss",Craft.Runes,"30ffb0","f0ffe0"){Cells=6,Width=.09f,Base="5a4418",Metal=.6f},
            new Matter("Wheel plume",Craft.Stream,"60a8ff","f0f8ff"){Cells=7,Width=.1f,Inner=.5f,Way=SX,Base="3c2c5c",Second="1c5a5a"},
            new Matter("Shed plume",Craft.Stream,"60a8ff","f0f8ff"){Cells=6,Width=.1f,Way=SX,Keeps=true,Base="3c2c5c"});
        // A spring goes with the sod it lifts. The roots drink light and drip it.
        Ground("book:Wally",new Turf("Turned earth|Thrown sod",Mouth.Pool,"30c0ff","e8ffff","2e2014",Kerb.Clod,11,Poise.Lift,Order.Burst){Stuff="4a3420",Craft=Craft.Stream,Sides=8,Join=.9f});
        Work("book:Wally",
            new Matter("Turned earth",Craft.Fissure,"30c0ff","e8ffff"){Cells=4,Gap=.08f,Keeps=true,Base="382416"},
            new Matter("Thrown sod",Craft.Vines,"40d8ff","f0fff0"){Cells=7,Width=.07f,Gap=.05f,Inner=.5f,Base="382416",Second="2c4a1c"},
            new Matter("Sod piece",Craft.Fissure,"30c0ff","e8ffff"){Cells=3,Gap=.08f,Keeps=true,Base="382416"},
            new Matter("Worn sod",Craft.Vines,"40d8ff","f0fff0"){Cells=6,Width=.07f,Gap=.05f,Keeps=true,Base="382416"});
        // The dust gets up and runs with it. It is drawn out of one hollow and falls back into another.
        Ground("book:Dash",new Turf("Dust leg",Mouth.Sand,"ffd880","fffff0","5a4a30",Kerb.Feather,9,Poise.Bow,Order.Spiral){Stuff="a89868",Craft=Craft.Stream,Sides=11,Most=3,Least=.8f,Share=1.2f});
        Work("book:Dash",
            new Matter("Dust bird",Craft.Storm,"ffc850","fffbe0"){Cells=8,Width=.06f,Inner=.6f,Way=SX,Base="5a5430"},
            new Matter("Dust leg",Craft.Stream,"ffc850","fffbe0"){Cells=5,Width=.12f,Way=-SZ,Base="5a5430"});
        // Night has quills. There are stars all the way down them and none left in what falls.
        Work("book:Scruff",
            new Matter("Tail quill",Craft.Stars,"b060ff","ffffff"){Cells=9,Width=.08f,Inner=.6f,Way=SX,Base="201038",Second="4a1c70"},
            new Matter("First quill",Craft.Stars,"b060ff","ffffff"){Cells=9,Width=.08f,Inner=.6f,Way=SX,Base="201038",Second="4a1c70"},
            new Matter("Second quill",Craft.Stars,"b060ff","ffffff"){Cells=9,Width=.08f,Inner=.6f,Way=SX,Base="201038",Second="4a1c70"},
            new Matter("Night down",Craft.Stars,"b060ff","ffffff"){Cells=5,Keeps=true,Base="201038"});

        // The rust is the edge. It burns through the blade from the tip and lets go in embers.
        Work("kind:73:0",
            new Matter("Falchion",Craft.Char,"ff6a18","ffe890"){Cells=9,Width=.06f,Gap=.06f,Inner=.35f,Way=SX,Base="42200f",Second="6a2c10"},
            new Matter("Bone fist",Craft.Fissure,"ff6a18","ffe890"){Cells=4,Gap=.05f,Base="6a5a3c"},
            new Matter("Rust scale",Craft.Char,"ff6a18","ffe890"){Cells=3,Gap=.08f,Keeps=true});
        // An empty helm rings on with everyone it was ever struck for. The strokes stand in the steel.
        Work("kind:73:1:Bash",
            new Matter("Helm half",Craft.Runes,"40b8ff","e8ffff"){Cells=9,Width=.075f,Gap=.03f,Inner=.35f,Way=SZ,Base="26303c",Metal=.6f},
            new Matter("Pommel",Craft.Storm,"40b8ff","e8ffff"){Cells=6,Width=.07f,Way=-SZ,Base="26303c",Metal=.6f});
        // Three old graves know whose turn it is. Cold gold comes up before the bones do.
        Ground("book:Vance",new Turf("Rib cage|Arm$|Skull$",Mouth.Grave,"ffc850","fff8d0","241c14",Kerb.Stele,7,Poise.Lift,Order.Scatter){Stuff="6a6250",Craft=Craft.Runes,Sides=4,Most=6,Join=.9f,Share=.8f});
        // The post was never taken out of the road, only covered. A toll of green light is due on both sides.
        Ground("book:Emmett",new Turf("Turnpike post",Mouth.Ring,"70f050","f4ffd0","2a2016",Kerb.Splinter,9,Poise.Lift,Order.Spiral){Stuff="5a4024",Craft=Craft.Runes,Sides=6});
        Work("book:Emmett",
            new Matter("Turnpike post",Craft.Grain,"70f050","f4ffd0"){Cells=6,Width=.06f,Gap=.05f,Way=SZ,Base="3a2814"},
            new Matter("Turnpike arm",Craft.Runes,"70f050","f4ffd0"){Cells=12,Width=.08f,Gap=.03f,Way=SX,Base="4a3a20",Second="6a2418"});
        // The gate was here before the road. Its sill is let up out of the grass one lit stone at a time.
        Ground("book:Aldric",new Turf("Kerb stone",Mouth.Ring,"ffc030","fff8d8","30281c",Kerb.Cobble,12,Poise.Lift,Order.Unzip){Stuff="6e6248",Craft=Craft.Runes,Sides=8,Join=1,Share=.9f,Most=3});
        // The anvil lands in its own forge. White iron stands round the hole until it is hauled up again.
        Ground("kind:3:1:Pounce",new Turf("Anvil$",Mouth.Burn,"ff7a20","fff0a0","2a1a14",Kerb.Claw,9,Poise.Bow,Order.Burst){Stuff="463c3a",Craft=Craft.Fissure,Sides=8});
        Work("kind:3:1:Pounce",
            new Matter("Anvil$",Craft.Char,"ff6010","ffe880"){Cells=7,Gap=.06f,Inner=.45f,Way=-SZ,Base="26262c"},
            new Matter("Haul chain",Craft.Runes,"ff7a20","fff0a0"){Cells=3,Width=.12f,Metal=.6f});
        // The wheel has been through the poison marsh and it leaves a road of it. Venom runs out along the spokes.
        Ground("kind:3:1:Rip",new Turf("Cart wheel",Mouth.Rend,"a0ff20","f8ffa0","2a2012",Kerb.Fang,8,Poise.Bow,Order.Unzip){Stuff="6a5a30",Craft=Craft.Stream,Most=4});
        Work("kind:3:1:Rip",
            new Matter("Cart wheel",Craft.Stream,"a0ff20","f8ffa0"){Cells=8,Width=.09f,Gap=.04f,Inner=.5f,Base="38260f",Second="2c3a10"});
        // Lost iron comes when it is whistled for. It pushes up through the lawn red and closes round the heart.
        Ground("book:Gnasher",new Turf("Flying scrap",Mouth.Geode,"ff5a28","ffe0a0","2a201c",Kerb.Blade,6,Poise.Lift,Order.Scatter){Stuff="4a4650",Craft=Craft.Fissure,Most=6,Share=.7f,Metal=.6f,Least=.5f});
        Work("book:Gnasher",
            new Matter("Flail heart",Craft.Char,"ff4a18","ffe890"){Cells=6,Gap=.08f,Inner=.7f,Base="2a2628"},
            new Matter("Flail link",Craft.Runes,"ff5a28","ffe890"){Cells=3,Width=.12f,Metal=.6f},
            new Matter("Flail grip",Craft.Runes,"ff5a28","ffe890"){Cells=9,Way=SX,Base="2c2224"},
            new Matter("Flying scrap",Craft.Fissure,"ff5a28","ffe890"){Cells=3,Gap=.07f,Keeps=true,Metal=.5f});
        // The river lent him the hook. It runs down the shaft to the point and comes back red.
        Work("book:Brugg",
            new Matter("River gaff",Craft.Stream,"28c8ff","f0ffff"){Cells=11,Width=.11f,Inner=.5f,Way=SX,Base="1c323c",Metal=.4f},
            new Matter("Pack charm",Craft.Runes,"28c8ff","f0ffff"){Cells=3,Width=.1f},
            new Matter("Throat seam",Craft.Fissure,"ff2820","ffd0a0"){Cells=5,Gap=.09f,Way=SX,Keeps=true});
        // Something under the lawn is holding the rake down and waiting for a foot. It has gold teeth.
        Ground("book:Lops",new Turf("Garden rake|Treading paw",Mouth.Roots,"ffc020","fff8c0","2c2010",Kerb.Fang,9,Poise.Bow,Order.Scatter){Stuff="b09850",Craft=Craft.Grain,Sides=9});
        Work("book:Lops",
            new Matter("Garden rake",Craft.Grain,"ffb818","fffbc8"){Cells=11,Width=.05f,Gap=.05f,Way=SX,Base="4a2e10",Second="6a4a18"},
            new Matter("Treading paw",Craft.Stream,"ffb818","fffbc8"){Cells=5,Width=.12f,Way=-SZ,Base="5a3414"},
            new Matter("Pack charm",Craft.Runes,"ffb818","fffbc8"){Cells=3,Width=.1f});
    }
}
