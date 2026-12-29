using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Carrion Kite, Cave Bat, Cave Trogg, Centaur Skirmisher, Chimaera, Cinder Imp, Core Hound, Crypt Weaver and Deep Snapper.
public partial class Valley
{
    static void HallowTwo()
    {
        // The basket is ribs. What it carries off burns red between them, and the bird goes in after it.
        Work("book:Ragwing",W("Reed",Craft.Grain,"ffa038","fff4d0",2,.35f,skin:"6c3c20"),W("Stake",Craft.Fissure,"ff6040","ffe0c8",2,.4f,skin:"c8ac78"));
        Edge("book:Ragwing",G("Spoil",Hem.Flame,"ff3828","ffd8b0",.26f,.6f),G("Reed",Hem.Motes,"ffb050","fff4d0",.22f,.3f));
        Go("book:Ragwing",Swoop(3,1.2f,2.1f,1.5f,.4f));
        Work("book:Rufus",W("Film",Craft.Weave,"ff5038","ffe8d0",3,.4f,skin:"d8b080"));
        Edge("book:Rufus",G("Film",Hem.Flame,"ff4020","ffd8a0",.24f,.6f),G("Down",Hem.Motes,"ff4838","ffd8b8",.14f));

        // Cave Bat. Teeth first, then the sound of them.
        Work("kind:63:0",W("Gum",Craft.Stream,"ff40a0","ffe0f4",2,.6f,skin:"401438"));
        Edge("kind:63:0",G("Fang",Hem.Smoke,"c860ff","fff0ff",.18f));
        // A tuning fork as old as the cave. It hums, and the air round the prongs will not hold still.
        Work("kind:63:1:Drain",W("Prong|Yoke",Craft.Runes,"ff70b8","fff0fa",3,.6f,way:SZ,skin:"34405c"),W("Plinth",Craft.Fissure,"ff60a8","ffe8f4",2,.4f,skin:"2c3448"));
        Edge("kind:63:1:Drain",G("Prong|Yoke",Hem.Tide,"ff78c0","fff0fa",.24f,.4f));
        // Wings of blue dusk, thin enough to see the grass through. It climbs before it claps them.
        Edge("kind:63:1:Gust",G("Skin",Hem.Smoke,"70a0ff","f0f8ff",.22f,grain:4,soft:"4a50b8",thick:.72f),G("Spar",Hem.Bloom,"80a8ff","ffffff",.1f,.6f));
        Go("kind:63:1:Gust",Hover(2,.3f,1.1f,.32f,.25f,-.3f,-10,1)with{High=.9f});
        // The candle sweats. Its flame has a fever and passes it on.
        Work("kind:63:1:Plague",W("Candle",Craft.Stream,"ffc850","fffbe0",2.4f,.6f,way:SZ,skin:"9c9478",second:"6c6048"));
        Edge("kind:63:1:Plague",G("Candle",Hem.Flame,"ffb838","fffbe0",.22f,.4f),G("Run",Hem.Bloom,"ffe080","ffffff",.12f));
        Go("kind:63:1:Plague",Hover(2,.24f,1f,.5f,.2f,.8f,-8,0));
        // A drop hung open in the air. The bat goes through it to fetch the answer.
        Edge("book:Echo",G("Artery",Hem.Tide,"ff3848","ffe0d8",.24f,.5f),G("Bead",Hem.Bloom,"ff4050","ffe0d8",.2f));
        Go("book:Echo",Swoop(3,1f,1.8f,-1.4f,.5f));
        Edge("book:Murk",G("Wall",Hem.Static,"a058ff","f4e8ff",.18f,.5f,most:40));
        // Rings of sound made visible. Gold where they have found something.
        Edge("book:Pipistrel",G("Level",Hem.Bloom,"ffc040","fffbe0",.22f,.6f),G("Dash",Hem.Motes,"ffe8a0","ffffff",.12f,.4f,most:48));
        Go("book:Pipistrel",Hover(3,.3f,1.5f,.4f,.3f,.4f,-10,1)with{High=1.1f});
        Work("book:Squeak",W("Blade",Craft.Stream,"ff3868","ffd8e4",2,.45f,way:SZ,skin:"281c30"),W("V$",Craft.Stream,"ff3050","ffd8d8",2.4f,.6f,skin:"680c1c"));
        Edge("book:Squeak",G("Blade",Hem.Smoke,"b83060","ffd0e0",.24f,.5f),G("Sip",Hem.Bloom,"ff3050","ffd8d0",.2f));
        // Splinters of green light, sharp down one side and gone on the other.
        Edge("book:Ziggy",G("Splinter",Hem.Flame,"40f0d0","f4fffc",.24f,.7f));
        Go("book:Ziggy",Hover(3,.36f,1.4f,.42f,.3f,-.5f,-12,1)with{High=1f});

        // Cave Trogg. A stone fist with a seam of ore, and the ore is hot.
        Work("kind:93:0",W("Basalt|Half",Craft.Fissure,"ffb030","fff4c8",2,.6f,gap:.03f,skin:"2c3444"));
        Edge("kind:93:0",G("Seam",Hem.Flame,"ffb030","fff4c8",.2f));
        Work("kind:93:1:Bash",W("Hickory|Knot",Craft.Grain,"b060ff","f8ecff",2,.5f,way:SZ,skin:"3c2418"),W("Flint",Craft.Crystal,"b868ff","fcf0ff",2,.5f,skin:"343c4c"));
        Edge("kind:93:1:Bash",G("Knot|Flint",Hem.Smoke,"8848e0","f0e0ff",.24f,.4f));
        // The fork goes in here and the slab comes up there. Salt water runs in the crack between.
        Ground("kind:93:1:Dig",Hole("Plate|Salt",Mouth.Seam,"48d8ff","f4ffff","1c1a20",Kerb.Slab,8,Poise.Lift,Order.Unzip,"6c5444",Craft.Fissure,6,1,3));
        Work("kind:93:1:Dig",W("Plate",Craft.Fissure,"50d8ff","f4ffff",2,.5f,gap:.03f,skin:"4a2c24"),W("Tine",Craft.Runes,"60e0ff","ffffff",3,.5f,way:SZ,skin:"4c5464"));
        Edge("kind:93:1:Dig",G("Salt",Hem.Frost,"70e4ff","ffffff",.2f));
        Go("kind:93:1:Dig",Out(2,.28f,.08f,.42f,.3f,.3f,forms:1));
        // The wall is stone and stays stone. The drawings on it are what is alive.
        Work("kind:93:1:Mark",W("Limestone",Craft.Fissure,"ffc850","fffbe0",2,.25f,.035f,skin:"5c6470",second:"484e5c"),W("Pigment",Craft.Stream,"ffb838","fffbe0",2.4f,.5f,skin:"303848"));
        Edge("kind:93:1:Mark",G("Chalk seam",Hem.Motes,"ffc848","fffbe0",.24f,.4f));
        Go("kind:93:1:Mark",Out(2,.4f,.02f,.4f,.4f,.8f,Gait.Run,0));
        Work("book:Bork",W("Iron",Craft.Runes,"50ffb0","f4fff8",2.4f,.5f,way:SZ,skin:"3c4c48"));
        Edge("book:Bork",G("Rivet",Hem.Static,"60ffc0","ffffff",.2f));
        Work("book:Grubnak",W("Flint",Craft.Char,"ff7020","ffe8a0",1.8f,.4f,skin:"2c2028"));
        Edge("book:Grubnak",G("Flint",Hem.Flame,"ff6818","ffe8a0",.3f,.6f));
        Go("book:Grubnak",Stalk(3,1.4f,.4f,-.5f,.04f,.4f,1.24f)with{Forms=.4f});
        // The rock was asleep up there. Dusk pours off it all the way down.
        Work("book:Murg",W("Crag",Craft.Fissure,"b060ff","f8ecff",1.5f,.35f,.035f,way:-SY,skin:"3a2a38",second:"241a30"));
        Edge("book:Murg",G("Crag",Hem.Smoke,"8040d8","ecd8ff",.44f,.5f,grain:3));
        Work("book:Tugg",W("Gravel",Craft.Fissure,"ffd060","ffffe8",2,.45f,skin:"94703c"));
        Edge("book:Tugg",G("Gravel",Hem.Motes,"ffd050","ffffe8",.26f,.5f));
        Go("book:Tugg",Out(3,.36f,.04f,.4f,.3f,.7f,forms:1));

        // Centaur Skirmisher. Steel and ash wood. Only the light on the lance has no edge.
        Edge("kind:28:0",G("Chips",Hem.Bloom,"ffc850","fffbe0",.1f));
        // A wheel of running legs. Dust and sunlight come off the hooves.
        Work("kind:28:1:Quicken",W("Thigh",Craft.Stream,"ffc850","fffbe0",2,.45f,way:SZ,skin:"6c4028"));
        Edge("kind:28:1:Quicken",G("Thigh|Shin|Boss",Hem.Motes,"ffd050","fffbe0",.28f,.5f));
        Edge("kind:28:1:Rally",G("Tail",Hem.Flame,"ff5020","ffe0a0",.26f,.6f),G("Ring",Hem.Flame,"ffa030","fff4c8",.18f,.4f));
        // Six long shafts of cold night. The feathers have not finished arriving.
        Work("kind:28:1:Volley",W("Shaft",Craft.Stream,"58a8ff","f4faff",2,.5f,way:SZ,skin:"2c3c64"));
        Edge("kind:28:1:Volley",G("Fletching",Hem.Smoke,"4890ff","ecf4ff",.2f,.7f,most:36));
        Go("kind:28:1:Volley",Out(2,.36f,.06f,.5f,.3f,-.9f,forms:0));
        // He shoots at the gallop and the grass bends after him.
        Edge("book:Altai",G("Dart",Hem.Flame,"60ffa0","f8fff4",.26f,.7f),G("Grass|Bent cane",Hem.Motes,"70ffa8","f8fff4",.16f,.4f));
        Go("book:Altai",Stalk(3,2.6f,.42f,1.5f,.04f,.4f,1.2f)with{Forms=.42f});
        Edge("book:Borchu",G("Shoe",Hem.Flame,"ffc040","fffbe0",.14f,.6f,most:40));
        Edge("book:Khasar",G("Shoe",Hem.Smoke,"b060ff","f8ecff",.18f,.6f,most:40));
        Edge("book:Yesun",G("Shoe",Hem.Bloom,"f0f080","ffffff",.14f,.6f,most:40));
        // The horn is carved from something that sang. The song is still warm in the grooves.
        Work("kind:28:2:WarSong",W("Curl",Craft.Runes,"ff9038","fff0c8",2,.5f,skin:"5a3424",second:"7c4c30"),W("Post|Fork",Craft.Grain,"ff8830","fff0c8",2,.4f,skin:"3c2818"));
        Edge("kind:28:2:WarSong",G("Ribbon",Hem.Flame,"ff4820","ffe0a8",.24f,.6f),G("Curl",Hem.Motes,"ffa040","fff0c8",.22f,.35f));

        // Chimaera. One throat of ice, one of coals.
        Edge("book:Rivra",G("Twisting jet",Hem.Frost,"58d0ff","ffffff",.18f,.6f,most:48),G("Glacial edge",Hem.Frost,"68d8ff","ffffff",.24f,.5f));
        Work("book:Syrak",W("Mandible",Craft.Char,"ff5820","ffe890",2.4f,.7f,skin:"5a1c14",second:"8c2c18"),W("Nape|Vertebra",Craft.Fissure,"ff6020","ffe890",2,.5f,skin:"2c1420"));
        Edge("book:Syrak",G("Crest",Hem.Flame,"ff6820","ffe890",.3f,.6f),G("Vertebra",Hem.Flame,"ff4818","ffd878",.24f,.5f,most:28));

        // Cinder Imp. Lumps of live coal. They are mostly flame with something dark to hold on to.
        Work("kind:64:0",W("Lump|Second lump|Third lump|Cinder",Craft.Char,"ff8020","fff0a0",2.4f,.9f,skin:"1c1210"));
        Edge("kind:64:0",G("Lump|Second lump|Third lump",Hem.Flame,"ff7818","fff0a0",.34f,.6f));
        Go("kind:64:0",Out(1,.42f,.02f,.3f,.24f,.4f,forms:1));
        Edge("kind:64:1:Brand",G("Print|Finger",Hem.Flame,"ff8018","fff4b0",.24f,grain:7,soft:"ff9020",thick:.95f));
        Go("kind:64:1:Brand",Stalk(2,1.3f,.42f,-.5f,.02f,.34f,.66f)with{Forms=.42f});
        Work("kind:64:1:Nova",W("Shell|Half shell",Craft.Fissure,"ff7818","fff0a0",2.4f,.9f,gap:.05f,inner:.4f,skin:"4a2010"));
        Edge("kind:64:1:Nova",G("Shell|Half shell",Hem.Flame,"ff6810","ffe890",.2f));
        Go("kind:64:1:Nova",Out(2,.4f,.02f,.32f,.28f,-.5f,forms:1));
        // Paper stays paper. Each fuse is a small bad temper.
        Edge("kind:64:1:Volley",G("Fuse",Hem.Static,"ffc040","ffffe8",.24f,.9f),G("Rim",Hem.Flame,"ff9820","fff4b0",.12f));
        Go("kind:64:1:Volley",Out(2,.36f,.02f,.3f,.3f,.8f,forms:1));
        Work("book:Fizzle",W("Chunk",Craft.Char,"ff7820","fff0a0",1.8f,.4f,.035f,skin:"1c1418"));
        Edge("book:Fizzle",G("Chunk",Hem.Flame,"ff7018","fff0a0",.26f,.5f),G("Heat",Hem.Bloom,"ff9828","fff4c0",.16f));
        Go("book:Fizzle",Out(3,.5f,.1f,.6f,.34f,1f,forms:0));
        Work("book:Greeble",W("Paper",Craft.Runes,"ffc038","ffffe0",2.4f,.4f,skin:"b82818"));
        Edge("book:Greeble",G("Rim",Hem.Flame,"ffa820","fffbd0",.24f,.6f),G("Torn|Seam",Hem.Flame,"ff8818","fff0a8",.28f,.7f),G("Fuse",Hem.Static,"ffe060","ffffff",.26f,.9f));
        Go("book:Greeble",Stalk(3,2.2f,.4f,.8f,.24f,.9f,1.3f,.2f));
        // The writing burns before the paper does.
        Work("book:Nix",W("Vellum",Craft.Runes,"60ffc0","f8fffc",3,.35f,skin:"d0bc88"),W("Rune",Craft.Stream,"40ffb0","f8fffc",2,.9f,skin:"14302c"));
        Edge("book:Nix",G("Vellum",Hem.Flame,"60ffb8","f8fffc",.2f,.35f),G("Roll",Hem.Flame,"ffa040","fff4c8",.18f,.4f));
        Go("book:Nix",Out(3,.32f,.04f,.4f,.3f,-.7f,forms:1));
        Go("book:Zippik",Out(3,.34f,.04f,.4f,.34f,.6f,forms:1));
        Edge("book:Zob",G("Film",Hem.Flame,"ff9020","fff0a8",.3f,.7f),G("Char",Hem.Smoke,"6040a0","e8d8ff",.2f,.3f));

        // Core Hound. Jaws of cooling rock, melt between the teeth.
        Work("catalog:Core Hound:1:Twin Maw",W("Lava jaw",Craft.Char,"ff5818","ffe890",2.4f,.9f,skin:"301820"));
        Edge("catalog:Core Hound:1:Twin Maw",G("Melt",Hem.Flame,"ff6018","ffe890",.24f,.7f),G("Incisor",Hem.Bloom,"ffb040","fff4c8",.1f,.4f));
        Edge("catalog:Core Hound:2:Cinder Collar",G("Rim",Hem.Flame,"ff7820","fff0a8",.2f,.5f));
        Edge("catalog:Core Hound:2:Twin Howl",G("Pressure",Hem.Bloom,"ffc850","fffbe0",.07f,.4f,.6f,most:34));
        // The den is a door in the earth. Gold in the lintel, fire under the sill.
        Ground("book:Aurex",Hole("Block|Capital",Mouth.Burn,"ffb030","fffbd0","24141c",Kerb.Slab,7,Poise.Lift,Order.Burst,"6c4a58",Craft.Runes,4,.8f,4));
        Work("book:Aurex",W("Block|Lintel",Craft.Fissure,"ffa830","fff8c8",2,.45f,gap:.025f,skin:"3a2030",second:"541f28"));
        Edge("book:Aurex",G("Keystone|Gold|Inlay",Hem.Flame,"ffb838","fffbe0",.16f,.5f));
        // Cold fire has no business being solid.
        Ground("book:Cobalt",Hole("Rim|Slat",Mouth.Frost,"4090ff","f0f8ff","141c34",Kerb.Icicle,8,stuff:"7890c0",craft:Craft.Frost,join:1,most:2,least:.7f));
        Edge("book:Cobalt",G("Cold fire",Hem.Flame,"4090ff","f0fbff",.36f,power:1.1f,grain:4,soft:"2868d8",thick:.9f),G("Rim",Hem.Frost,"60a8ff","f4fbff",.2f,.4f));
        // Two kiln-dogs. The clay has cracked and you can see how hot they are.
        Ground("book:Furnace",Hole("Cheek|Jaw|Snout",Mouth.Burn,"ff6018","ffe890","24120c",Kerb.Cobble,9,stuff:"7a4430",craft:Craft.Char,join:1.1f,most:2,least:.8f));
        Work("book:Furnace",W("Cheek|Snout|Jaw",Craft.Char,"ff5818","ffe078",2.6f,.9f,inner:.2f,skin:"6a2818",second:"3c1814"),W("Ear",Craft.Char,"ff5010","ffe078",2,.7f,skin:"241418"));
        Edge("book:Furnace",G("Cheek|Ear|Snout",Hem.Flame,"ff5818","ffe078",.34f,.45f));
        Work("book:Sinter",W("Fault|Clinker",Craft.Char,"ff5818","ffe078",2.4f,.8f,skin:"2c161c"));
        Edge("book:Sinter",G("Lava",Hem.Flame,"ff5810","ffe880",.24f,.7f,most:32));
        Edge("book:Slag",G("Aegis",Hem.Static,"58c8ff","f8ffff",.24f,.6f),G("Fang",Hem.Smoke,"b050ff","f8e8ff",.2f,.5f,most:32));

        // Crypt Weaver. Silk with a pulse in it. She crosses the floor before anyone has seen her move.
        Work("kind:71:0",W("Grey silk",Craft.Weave,"c090ff","fff8ff",4,.5f,skin:"948a9c"));
        Edge("kind:71:0",G("Twist",Hem.Smoke,"b888ff","ffffff",.14f,.5f,most:38));
        Go("kind:71:0",Out(1,.4f,.02f,.34f,.24f,-.5f));
        // The urns are eggs. Something in them has a lamp.
        Ground("kind:71:1:Plague",Hole("Belly|Neck|Rim",Mouth.Comb,"a0f030","fbffd0","1c1428",Kerb.Claw,9,stuff:"5a3c74",join:1.1f,most:2,least:.7f));
        Work("kind:71:1:Plague",W("Belly|Neck",Craft.Fissure,"b0ff30","fbffd0",2.4f,.7f,gap:.035f,inner:.3f,skin:"8c3a1c",second:"4a2030"),W("Abdomen",Craft.Stars,"b0ff30","fbffd0",2,.8f,skin:"241638"));
        Edge("kind:71:1:Plague",G("Belly",Hem.Smoke,"90e028","f4ffc8",.34f,.45f,grain:3.4f));
        Go("kind:71:1:Plague",Out(2,.3f,.02f,.3f,.32f,.5f));
        Work("kind:71:1:Strip",W("Core|Back",Craft.Runes,"b8ff40","fbffd8",3,.5f,skin:"281838"));
        Edge("kind:71:1:Strip",G("Rim",Hem.Flame,"a8f030","fbffd0",.24f,.6f),G("Twist",Hem.Bloom,"ff5080","ffe8f0",.12f,.5f,most:48));
        Go("kind:71:1:Strip",Out(2,.34f,.02f,.4f,.4f,-.9f,Gait.Walk,1));
        // Web posts come up out of the old crypt under the grass.
        Ground("kind:71:1:Web",Hole("Pier|Urn",Mouth.Grave,"9080ff","f8f4ff","18122a",Kerb.Claw,7,Poise.Lift,stuff:"5a4a80",craft:Craft.Weave,join:.5f,most:4));
        Work("kind:71:1:Web",W("Pier|Urn",Craft.Runes,"a090ff","faf8ff",2.4f,.6f,way:SZ,skin:"2c1c48"));
        Edge("kind:71:1:Web",G("Twist",Hem.Bloom,"b0c8ff","ffffff",.12f,.5f,most:48),G("Urn",Hem.Smoke,"8070f0","f4f0ff",.24f));
        Go("kind:71:1:Web",Out(2,.34f,.02f,.3f,.3f,-.6f));
        Work("book:Akhen",W("Twist",Craft.Weave,"ffe8a0","ffffff",3,.4f,skin:"c8bc98"));
        Edge("book:Akhen",G("Twist",Hem.Motes,"ffe090","ffffff",.2f,.5f,most:48));
        Go("book:Akhen",Out(3,.5f,.02f,.4f,.34f,.7f));
        Work("book:Nerubi",W("Egg",Craft.Stars,"60c8ff","ffffff",2.4f,.9f,inner:.5f,skin:"5c8cb8",second:"a0c8e8"));
        Edge("book:Nerubi",G("Egg",Hem.Frost,"70d0ff","ffffff",.24f,.6f),G("Abdomen",Hem.Bloom,"58b8ff","f4faff",.12f));
        Go("book:Nerubi",Out(3,.32f,.02f,.36f,.32f,-.7f));
        Work("book:Thrix",W("Grub",Craft.Stream,"c8ff40","ffffe0",1.8f,.4f,way:SX,skin:"4c7018",second:"2c3c1c"));
        Edge("book:Thrix",G("Grub",Hem.Smoke,"a8f030","fbffd0",.26f,.5f),G("Charge|Fuse",Hem.Flame,"ff8030","fff0c0",.18f));
        Go("book:Thrix",Stalk(3,1.7f,.38f,.8f,.04f,.4f,1.26f)with{Forms=.38f});
        Work("book:Zol'tek",W("Charge",Craft.Fissure,"ff8038","fff0c8",2.4f,.8f,gap:.03f,skin:"281838"));
        Edge("book:Zol'tek",G("Twist",Hem.Bloom,"e8e0ff","ffffff",.12f),G("Drop",Hem.Tide,"b0f030","fbffd0",.26f,.6f));
        Work("kind:71:2:TimeBomb",W("Pod|Charge",Craft.Fissure,"ff7828","fff0b0",2.4f,.9f,gap:.04f,inner:.35f,skin:"5a2820"));
        Edge("kind:71:2:TimeBomb",G("Pod|Charge",Hem.Flame,"ff7020","ffe8a0",.28f,.5f));
        Go("kind:71:2:TimeBomb",Out(3,.3f,.02f,.36f,.4f,.5f));

        // Deep Snapper. Spiked basalt from a trench, still under pressure.
        Work("kind:61:0",W("Basalt",Craft.Fissure,"40c8ff","f4ffff",2.4f,.8f,gap:.04f,skin:"14203c"));
        Edge("kind:61:0",G("Basalt",Hem.Tide,"40b8ff","f0fbff",.26f,.45f));
        // They come up out of the tide and go back to it.
        Ground("kind:61:1:Guard",Hole("Carapace|Side plate|Claw|Rack",Mouth.Pool,"40a8ff","f0fbff","101c34",Kerb.Shell,9,Poise.Float,stuff:"7090c0",craft:Craft.Stream,sides:9,join:1,most:3,least:.8f));
        Work("kind:61:1:Guard",W("Carapace|Side plate",Craft.Scales,"48c0ff","f4ffff",1.8f,.3f,.035f,skin:"1c3c80",second:"142858"),W("Rack",Craft.Stream,"ffb048","fff4d8",2,.4f,skin:"8c5a20"));
        Edge("kind:61:1:Guard",G("Carapace|Side plate",Hem.Tide,"48b8ff","f4ffff",.24f,.5f));
        Work("kind:61:1:Rip",W("Shell",Craft.Scales,"e060ff","fff0ff",2,.35f,.035f,skin:"5a1868",second:"380f48"));
        Edge("kind:61:1:Rip",G("Shell",Hem.Tide,"d058ff","fff0ff",.26f,.5f),G("Drip",Hem.Bloom,"d860ff","fff0ff",.16f));
    }
}
