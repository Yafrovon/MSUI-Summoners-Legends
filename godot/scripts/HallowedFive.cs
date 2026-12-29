using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Hatchling, Hive Grub, Hive Oracle, Hive Sentinel, Human Warrior, Jungle Tiger, Kobold Miner and the first Laughing Hyenas.
public partial class Valley
{
    static void HallowFive()
    {
        // Hatchling. Everything it breathes is still half an accident.
        Edge("kind:74:1:Dazzle",G("Core|Smut",Hem.Smoke,"a878a0","ffe8f0",.36f,.7f,grain:3.2f,soft:"2c2234",thick:.84f));
        Edge("kind:74:1:Nova",G("Shard|Knot",Hem.Static,"80dcff","ffffff",.22f,.7f));
        Edge("kind:74:1:Volley",G("Ember",Hem.Flame,"58d0f0","f4ffff",.3f,.6f));
        Work("book:Lumi",W("Twig",Craft.Grain,"ffc850","fffbe0",2,.3f,.03f,way:SX,skin:"70431f"));
        Edge("book:Lumi",G("Feather",Hem.Flame,"ffd868","ffffec",.2f,.6f));
        Edge("book:Mizu",G("Milk|Lip",Hem.Tide,"90e4ff","ffffff",.24f,.5f),G("Fault",Hem.Smoke,"6090d0","e8f4ff",.12f,.5f));

        var grub=new Turf("",Mouth.Sand,"c8f050","fbffd8","3c3018",Kerb.Clod,8,Poise.Bow,Order.Scatter){Stuff="80684c",Craft=Craft.Grain};
        var mine=new Turf("",Mouth.Rend,"ffb040","fffbd0","241c18",Kerb.Slab,7,Poise.Lift,Order.Burst){Stuff="443428",Craft=Craft.Fissure};
        // Hive Grub. Soft, slow, and full of something that glows when it should not.
        Edge("kind:59:0",G("Lips|Fold|Gums",Hem.Smoke,"c0e840","fbffd8",.24f,.5f),G("Gullet",Hem.Tide,"b8f040","fbffd8",.18f));
        Go("kind:59:0",Out(1,.38f,.02f,.32f,.28f,.3f,forms:1));
        Work("kind:59:1:Blight",W("Flesh",Craft.Fissure,"ff9040","fff0b8",1.8f,.45f,skin:"6c2418",second:"8c3a1c"));
        Edge("kind:59:1:Blight",G("Flesh|Bruise",Hem.Smoke,"b0e038","f8ffd0",.32f,.5f,grain:3.4f));
        Go("kind:59:1:Blight",Out(2,.34f,.02f,.36f,.34f,-.5f,forms:1));
        Edge("kind:59:1:Drain",G("Midrib|Rib",Hem.Motes,"a8f048","fbffe0",.2f,.4f));
        Go("kind:59:1:Drain",Burrow(2,1.5f,.1f,.68f,1.3f,grub));
        // A blister has no edge. It has a place where it gives up.
        Edge("book:Grubbin",G("Pus",Hem.Tide,"ffb038","fff4c0",.24f,.6f),G("Pore|Rind",Hem.Smoke,"e04858","ffd8c8",.3f,.5f));
        Go("book:Grubbin",Out(3,.32f,.02f,.4f,.36f,.6f,forms:1));
        Work("book:Muck",W("Hook segment|Spine",Craft.Scales,"c868ff","faf0ff",2.2f,.35f,.03f,skin:"281a38"));
        Edge("book:Muck",G("Hook segment",Hem.Smoke,"9040d8","f0dcff",.2f,.45f,most:44));
        Go("book:Muck",Out(3,.32f,.02f,.4f,.36f,-.6f,forms:1));
        Work("book:Niblet",W("Mouth|Lime",Craft.Scales,"c0ff48","fbffe0",2,.3f,.03f,skin:"46700c"));
        Edge("book:Niblet",G("Mouth",Hem.Tide,"b0f040","fbffd8",.2f,.45f));
        Edge("book:Pudding",G("Ring",Hem.Bloom,"ffe8a8","ffffff",.16f,.4f,most:50));
        Ground("kind:59:2:TimeBomb",Hole("Abdomen|Knuckle",Mouth.Sand,"ffd868","fffbe0","4c3820",Kerb.Clod,10,Poise.Lift,Order.Burst,"a08058",Craft.Grain,8,1.3f,1,.8f));
        Work("kind:59:2:TimeBomb",W("Abdomen",Craft.Stream,"ffb840","fffbd8",1.8f,.3f,.03f,way:SY,skin:"b88a58"));
        Edge("kind:59:2:TimeBomb",G("Abdomen",Hem.Bloom,"ffc850","fffbe0",.24f,.4f),G("Charge",Hem.Flame,"ff9830","fff4c0",.24f));
        Go("kind:59:2:TimeBomb",Burrow(3,2f,.16f,1.12f,1.3f,grub,side:1.5f));

        // Hive Oracle.
        Edge("book:Khuun",G("Seal|Amber",Hem.Flame,"ffb040","fffbd8",.22f,.45f),G("The writ",Hem.Smoke,"40e0a0","e8fff4",.24f,.45f));
        Go("book:Khuun",Out(3,.32f,.02f,.4f,.38f,.4f,forms:1));
        Edge("book:Zareth",G("Sclera|Solar disc|Sun eye",Hem.Flame,"ff9828","fffbd0",.3f,.5f));
        Go("book:Zareth",Out(3,.3f,.02f,.4f,.36f,-1f,forms:1));

        // Hive Sentinel. Lacquer and gold, and a green light under the plates that is not blood.
        Work("kind:49:0",W("Horn|Knot",Craft.Scales,"ff7848","ffe8c8",2,.35f,.03f,skin:"241828",second:"3c1c2c"));
        Edge("kind:49:0",G("Spur",Hem.Flame,"ffc040","fffbd8",.2f));
        Work("kind:49:1:Aegis",W("Scale",Craft.Scales,"48f0b0","f4fff8",1.6f,.4f,.035f,skin:"1c2434",second:"0c4440"));
        Edge("kind:49:1:Aegis",G("Barb",Hem.Flame,"40e8a8","f4fff8",.24f,.5f),G("Scale",Hem.Motes,"58f0b8","f8fffa",.22f,.3f));
        Ground("kind:49:1:Aegis",Hole("Scale",Mouth.Comb,"40e8a8","f0fff8","101c1c",Kerb.Scale,10,Poise.Lift,Order.Unzip,"1c5048",Craft.Scales,8,1.15f,2,.9f));
        Edge("kind:49:1:Guard",G("Elytron",Hem.Smoke,"30d898","e8fff4",.34f,.35f,grain:3f),G("Rib",Hem.Flame,"60ffb0","ffffff",.12f));
        Work("kind:49:1:Mark",W("Body",Craft.Scales,"ff7048","ffe4c0",1.5f,.35f,.035f,skin:"201828",second:"34182c"));
        Edge("kind:49:1:Mark",G("Rail",Hem.Static,"ffc048","ffffe8",.16f,.6f),G("Body",Hem.Smoke,"a02848","ffc8b8",.28f,.4f));
        Ground("kind:49:1:Mark",Hole("Body",Mouth.Comb,"ffb040","fff4d0","24140c",Kerb.Splinter,11,Poise.Lift,Order.Burst,"5c3020",Craft.Scales,8,1.2f,1,1.05f));
        Go("kind:49:1:Mark",Out(2,.3f,.02f,.42f,.36f,.4f,forms:1));
        Ground("book:Khezz",Hole("Glaze",Mouth.Burn,"ff6828","ffe098","24101a",Kerb.Scale,9,Poise.Lift,Order.Burst,"601c30",Craft.Scales,10,1.1f,2,.8f));
        Work("book:Khezz",W("Glaze",Craft.Fissure,"ffb040","fff4c0",1.6f,.32f,skin:"541828",second:"6c2030"));
        Edge("book:Khezz",G("Glaze|Broken edge",Hem.Flame,"ff6830","ffe0a0",.2f,.4f,most:36));
        Go("book:Khezz",Rush(3,1.9f,.8f,-.8f,.4f)with{Goal=Goal.Row});
        Edge("book:Othik",G("Abdomen|Head",Hem.Smoke,"4878ff","e0ecff",.28f,.45f),G("Foot|Shin",Hem.Bloom,"78e4ff","ffffff",.12f));
        Work("book:Rekkis",W("Plate",Craft.Scales,"50ffb0","f8fffa",1.8f,.16f,.03f,skin:"0c3c38"));
        Edge("book:Rekkis",G("Lip",Hem.Flame,"58ffb0","ffffff",.16f,.5f,most:26));
        Work("book:Vurz",W("Horn",Craft.Scales,"5a50ff","fff4ff",2,.4f,.035f,skin:"28183c"));
        Edge("book:Vurz",G("Horn",Hem.Static,"ff50c8","fff4ff",.16f,.5f));

        // Human Warrior. Plain steel, and the oath somebody hammered into it.
        Work("kind:0:0",W("Edge",Craft.Runes,"70d0ff","ffffff",2.2f,.45f,way:SZ,skin:"506480"));
        Edge("kind:0:0",G("Edge",Hem.Flame,"60c8ff","ffffff",.16f,.4f));
        Work("kind:0:1:Bash",W("Kite",Craft.Runes,"ffd060","fffbe8",2,.35f,.03f,way:SZ,skin:"48587c"));
        Edge("kind:0:1:Bash",G("Edge|Boss",Hem.Bloom,"ffd468","fffff0",.18f));
        // The gauntlet is empty. The cuff smokes where the arm would be.
        Edge("kind:0:1:Mark",G("Cuff|Clasp",Hem.Smoke,"b040c0","ffd8f0",.36f,.7f,grain:3.2f),G("Finger|Digit|Knuckle",Hem.Flame,"ff5038","ffd8a8",.16f,.35f));
        Work("kind:0:1:Mark",W("Fist",Craft.Runes,"ff6848","ffe4c8",1.8f,.4f,.035f,skin:"20242e"));
        Go("kind:0:1:Mark",Out(2,.34f,.02f,.4f,.34f,.6f,forms:1));
        Edge("rule:Rally",G("Weave|Hem",Hem.Flame,"ff8840","fff0b8",.22f,.5f,soft:"a82028",thick:.95f),G("Finial",Hem.Bloom,"ffd060","fffff0",.2f));
        Edge("book:Oswin",G("Boss|Cap",Hem.Bloom,"60d8ff","ffffff",.2f,.4f));
        Work("book:Oswin",W("Boss|Cap",Craft.Runes,"60d8ff","ffffff",2,.35f,.03f,skin:"2c3850"));
        Edge("book:Rourke",G("Weave|Hem",Hem.Smoke,"c03038","ffc0b0",.3f,.6f,grain:3.4f,soft:"20102c",thick:.92f),G("Spear",Hem.Flame,"ff4838","ffd0a8",.2f));
        Go("book:Rourke",Stalk(3,2f,.3f,.5f,.04f,.4f,.7f,.5f)with{Goal=Goal.Row});
        Ground("kind:0",Hole("Basalt",Mouth.Rend,"ffb038","fffbd0","241c1c",Kerb.Slab,16,Poise.Lift,Order.Burst,"282c38",Craft.Char,10,.9f,2,1.1f));
        Work("kind:0",W("Basalt",Craft.Fissure,"ffa038","fff4c0",1.8f,.5f,skin:"20222c"));
        Edge("kind:0",G("Basalt",Hem.Flame,"ff8028","fff0b0",.2f,.4f,most:30),G("Bevel",Hem.Bloom,"ffd460","ffffff",.12f,.4f,most:16));
        Go("kind:0",Out(3,.4f,.02f,.4f,.44f,-.4f,forms:1));
        Work("kind:0:2:Bastion",W("Ashlar",Craft.Runes,"60d0ff","ffffff",1.4f,.24f,.03f,skin:"2c3448",second:"3c4458"));
        Edge("kind:0:2:Bastion",G("Ashlar",Hem.Bloom,"58c8ff","ffffff",.16f,.35f),G("Boss",Hem.Bloom,"60d8ff","ffffff",.26f,.5f));
        Go("kind:0:2:Bastion",Out(3,.1f,.02f,.3f,.44f,0,forms:0));
        Edge("kind:0:2:Execute",G("Edge",Hem.Flame,"ffd050","fffff0",.2f,.5f),G("Band|Point",Hem.Bloom,"ffd860","fffff0",.18f,.4f));
        Work("kind:0:2:Execute",W("Edge",Craft.Runes,"ffd050","fffff0",2.2f,.45f,way:SZ,skin:"485068"));
        Edge("kind:0:3",G("Slat|Trim",Hem.Bloom,"60d8ff","ffffff",.26f,.4f),G("Boss",Hem.Flame,"ffc848","fffff0",.22f));
        Work("kind:0:3",W("Slat",Craft.Runes,"58c8ff","ffffff",1.8f,.3f,.03f,way:SZ,skin:"20263a"));

        // Jungle Tiger. The stripes come off, and go on hunting without the cat.
        Edge("kind:88:0",G("Fang",Hem.Flame,"ffb030","fff8d0",.16f,.5f));
        Edge("kind:88:1:Howl",G("Gold hoop",Hem.Flame,"ffb838","fffbd0",.22f,.5f),G("Stripe bar",Hem.Smoke,"c06818","ffe0a0",.16f,.5f));
        Edge("kind:88:1:Rip",G("Hot lip",Hem.Flame,"ffa030","fff4c0",.2f,.7f,most:28));
        Edge("book:Balin",G("Silver",Hem.Smoke,"a850f0","f8e8ff",.22f,.6f,most:36));
        Work("book:Devi",W("Leaf",Craft.Vines,"60f0e0","f8ffff",2,.35f,.03f,skin:"104c50"));
        Edge("book:Devi",G("Nail",Hem.Tide,"58e8ff","ffffff",.2f,.5f),G("Leaf",Hem.Motes,"60f0d8","f8ffff",.2f,.4f));
        Edge("book:Rajesh",G("Paint",Hem.Flame,"ff5820","ffe0a0",.26f,.6f));
        Edge("book:Ravi",G("Curved nail",Hem.Flame,"ffd050","ffffe8",.16f,.6f,most:36));
        Go("book:Ravi",Leap(3,1.5f,.7f,1.1f,.12f,14,Goal.Foe,.36f));
        Edge("book:Shani",G("Skid",Hem.Smoke,"e0a850","fff4d0",.24f,.6f));

        // Kobold Miner. The mountain likes them. It has never said so.
        Edge("kind:5:0",G("Hot point|Taper",Hem.Flame,"ffb030","fffbd0",.26f,.6f));
        Edge("kind:5:1:Bash",G("Ore|Spill",Hem.Bloom,"60d8ff","ffffff",.22f,.5f));
        Work("kind:5:1:Bash",W("Ore",Craft.Crystal,"70e0ff","ffffff",2.4f,.5f,skin:"2868a0"),W("Tub",Craft.Runes,"60d0ff","ffffff",2,.3f,.03f,skin:"1c4868"));
        Work("kind:5:1:Dig",W("Hill|Spoil",Craft.Fissure,"ffc040","fffbd8",1.8f,.4f,skin:"342824",second:"443428"));
        Edge("kind:5:1:Dig",G("Dark",Hem.Smoke,"ffa838","fff0c0",.34f,.6f,grain:3.2f));
        Go("kind:5:1:Dig",Burrow(2,2.2f,.12f,.7f,1.4f,mine)with{Goal=Goal.Row});
        Edge("kind:5:1:Shield",G("Candle",Hem.Flame,"f0ff70","ffffee",.24f,.45f),G("Hoop|Rib",Hem.Motes,"70f0a8","f8fff8",.18f));
        Work("book:Dipper",W("Shale",Craft.Crystal,"68d8ff","ffffff",1.8f,.45f,.035f,skin:"282430",second:"383440"));
        Edge("book:Dipper",G("Tooth",Hem.Frost,"70d8ff","ffffff",.2f,.5f),G("Shale",Hem.Smoke,"4888c0","e0f4ff",.22f,.3f));
        Ground("book:Dipper",Hole("Shale",Mouth.Rend,"58d0ff","ffffff","1c1c28",Kerb.Splinter,9,Poise.Lift,Order.Burst,"38384c",Craft.Crystal,8,1.15f,2,.9f));
        Go("book:Dipper",Rush(3,1.7f,.86f,.8f,.36f));
        Work("book:Nibs",W("Stone",Craft.Char,"ffb040","fffbd0",1.4f,.3f,.03f,skin:"383c4c"));
        Edge("book:Nibs",G("Ore",Hem.Bloom,"ffc048","fffbe0",.18f));
        Go("book:Nibs",Stalk(3,2f,.3f,-.5f,.1f,.5f,.8f,.36f));
        Edge("book:Pickles",G("Band|Spoke",Hem.Flame,"ffc040","fffbd0",.18f,.4f),G("Rail",Hem.Static,"80ff78","f8fff4",.14f,.5f));
        Ground("book:Pickles",Hole("Brace",Mouth.Seam,"70f068","f4fff0","1c1810",Kerb.Slab,9,Poise.Lift,Order.Unzip,"5c4c3c",Craft.Fissure,7,2.4f,4,.8f));
        Work("book:Pickles",W("Box",Craft.Runes,"ffb848","fff8d8",1.8f,.35f,.035f,skin:"7c1828"));
        Go("book:Pickles",Rush(3,1.9f,.36f,1.2f,.34f));
        // Nobody is wearing it. That has never stopped it kicking.
        Edge("book:Soot",G("Leather|Cuff",Hem.Smoke,"a848f0","f4dcff",.32f,.45f,grain:3.2f));
        Work("book:Soot",W("Leather|Toe",Craft.Runes,"c060ff","faf0ff",2,.3f,.03f,skin:"4a2420"));
        Edge("book:Tupp",G("Tallow|Wax channel",Hem.Flame,"ffd868","ffffec",.2f,.5f));

        // Laughing Hyena. The joke got out and is walking about.
        Edge("kind:87:0",G("Thorn",Hem.Flame,"ff5030","ffffff",.18f,.5f));
        Edge("kind:87:1:Drain",G("Velvet|Fold",Hem.Smoke,"ff6838","ffe0b0",.3f,.5f,grain:3.4f),G("Jingle",Hem.Bloom,"ffd858","fffff0",.2f));
        Work("kind:87:1:Drain",W("Velvet",Craft.Weave,"ffc048","fff8d8",2,.3f,.03f,skin:"9c2c24"));
        Go("kind:87:1:Drain",Out(2,.36f,.02f,.34f,.34f,.8f,forms:1));
        Edge("kind:87:1:Howl",G("Rim|Ink",Hem.Tide,"60d0ff","ffffff",.12f,.3f,.6f,most:16));
        Edge("kind:87:1:Rip",G("Horn",Hem.Smoke,"ffd890","fffbe8",.18f,.5f));
        Edge("kind:87:1:Riposte",G("Muzzle",Hem.Smoke,"a060e0","f0e0ff",.3f,.5f),G("Tooth",Hem.Bloom,"fff0c0","ffffff",.1f,.4f,most:30));
        Edge("book:Cackle",G("Points|Saw|Hook|Chevron|Snarl",Hem.Flame,"ff5028","ffd8a0",.18f));
    }
}
