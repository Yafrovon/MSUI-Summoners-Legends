using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Deep Snapper, Defias Bandit, Devilsaur, Dire Wolf, Doomguard, Dragon Guardian, Earth Warden and the first of the Feral Worgen.
public partial class Valley
{
    static void HallowThree()
    {
        // The shell gives nothing away until it opens, and then the whole inside of it is moonlight.
        Work("book:Basha",W("Nacre",Craft.Stream,"f0f8ff","ffffff",2,.5f,skin:"cfd8e8",second:"e8d0e0"),W("Lip",Craft.Scales,"40e8c0","f4ffff",1.8f,.3f,.035f,skin:"1c3870"));
        Edge("book:Basha",G("Nacre",Hem.Bloom,"c8f0ff","ffffff",.3f),G("Flute",Hem.Tide,"40e0c0","f4ffff",.2f,.4f),G("Filament",Hem.Tide,"40e0b8","f4ffff",.1f,.4f));
        // A wall of shells that walks up out of the tide and stands shoulder to shoulder.
        Ground("book:Drozz",Hole("Plate",Mouth.Pool,"38e0b8","f0fffb","0c2030",Kerb.Shell,16,Poise.March,Order.Unzip,"5c90a8",Craft.Stream,9,1.1f,3,.8f));
        Work("book:Drozz",W("Plate",Craft.Scales,"38d8b8","f0fffb",1.6f,.13f,.026f,way:SZ,skin:"1c3468",second:"142448"));
        Edge("book:Drozz",G("Rim",Hem.Tide,"40e0b8","f0fffb",.18f,.35f,most:24),G("Spray",Hem.Tide,"90f0f0","ffffff",.1f,most:24));
        // He throws the hook, and when it holds he comes down the chain after it.
        Work("book:Krazik",W("Upper",Craft.Fissure,"ff6030","ffe8b0",2,.5f,gap:.03f,skin:"8c2c20"),W("Link",Craft.Char,"ff6020","ffe0a0",1.6f,.35f,skin:"2c2c38"));
        Edge("book:Krazik",G("Upper",Hem.Flame,"ff5828","ffe0a0",.24f,.45f));
        Go("book:Krazik",Stalk(3,1.9f,.12f,0,.7f,1f,1.3f,.5f));
        Work("book:Orlok",W("Layer",Craft.Scales,"9060ff","f4ecff",1.8f,.35f,.04f,skin:"1c3468"),W("Red shell",Craft.Fissure,"e060ff","fff0ff",2,.45f,gap:.03f,skin:"5c1868"));
        Edge("book:Orlok",G("Blade",Hem.Bloom,"e0b0ff","ffffff",.16f),G("Red shell",Hem.Smoke,"b050f0","f8e8ff",.24f,.45f));
        // The tongs are cold enough that the air around them is what bites.
        Work("book:Ullo",W("Arm",Craft.Frost,"70d8ff","ffffff",2,.5f,skin:"1c2c50"));
        Edge("book:Ullo",G("Arm|Joint",Hem.Frost,"70d8ff","ffffff",.28f,.5f));
        Go("book:Ullo",Out(3,.42f,.1f,.7f,.34f,.8f,forms:0));

        // Defias Bandit. Knives, leather and somebody else's money. The steel stays hard and only the trick glows.
        Edge("kind:22:0",G("Edge",Hem.Smoke,"ff4850","ffe0d8",.14f,.3f,.8f));
        Work("kind:22:1:Pounce",W("Leather",Craft.Weave,"ffc040","fffbe0",2,.35f,skin:"7c4420"));
        Edge("kind:22:1:Rip",G("Glass",Hem.Static,"50ffb0","f4fff8",.18f,.4f),G("Glint",Hem.Smoke,"58ffb0","f4fff8",.16f,.6f));
        // The purse remembers its owner. It sulks violet all the way across.
        Work("kind:22:1:Strip",W("Purse",Craft.Weave,"d868ff","fff0ff",2.4f,.4f,skin:"5c1850",second:"7c2070"));
        Edge("kind:22:1:Strip",G("Purse",Hem.Smoke,"b048f0","f8e8ff",.24f,.45f),G("Spill",Hem.Motes,"ffc840","fffbe0",.16f,.5f));
        Go("kind:22:1:Strip",Out(2,.5f,.04f,.4f,.34f,.7f));
        Work("book:Hobbes",W("Leather",Craft.Grain,"ffc040","fffbe0",2,.18f,skin:"8c4c20",second:"6c3818"));
        Edge("book:Hobbes",G("Coin",Hem.Bloom,"ffc840","fffbe0",.18f,.6f),G("Cutter",Hem.Bloom,"c0f0ff","ffffff",.12f));
        Go("book:Hobbes",Rush(3,1.5f,.5f,.8f,.34f,150));
        Work("book:Kit",W("Rail",Craft.Runes,"60ff90","f8fff4",2,.35f,way:SX,skin:"7c3018"));
        Edge("book:Kit",G("Pin|Bearing",Hem.Flame,"ffc040","fffbe0",.18f,.5f));
        Go("book:Kit",Rush(3,1.3f,.6f,-.7f));
        // Chalk that will not wash off, because it was never chalk.
        Edge("book:Larkin",G("Line",Hem.Motes,"ffe8a8","ffffff",.2f,.5f,most:28),G("Stick",Hem.Bloom,"ffe8b0","ffffff",.2f));
        Go("book:Larkin",Rush(3,1.35f,.45f,.6f,.36f));
        // She winds herself in along her own sash.
        Edge("book:Redmond",G("Hem",Hem.Flame,"ff4828","ffd890",.18f,.6f,most:32));
        Go("book:Redmond",Stalk(3,1.7f,.1f,0,.6f,.9f,1.24f,.44f));
        Work("book:Sly",W("Stiletto",Craft.Stream,"ff3040","ffd8d0",3,.6f,way:SZ,skin:"1c1c30"));
        Edge("book:Sly",G("Blood",Hem.Tide,"e02038","ffb8b0",.14f,.4f),G("Stiletto",Hem.Smoke,"b02840","ffc8c8",.16f,.5f));

        // Devilsaur. The weight is real. What it leaves in the ground is older than the weight.
        Edge("catalog:Devilsaur:1:Rake",G("Furrow",Hem.Smoke,"ff7030","ffe0b0",.2f,.5f,most:28));
        Edge("catalog:Devilsaur:2:Quarry Cry",G("Scent",Hem.Smoke,"ff8838","fff0d0",.26f,.7f));
        Go("catalog:Devilsaur:2:Quarry Cry",Backs(Out(2,.26f,.04f,.42f,.34f,.3f,Gait.Walk)));
        Edge("catalog:Devilsaur:2:Slam",G("Chips",Hem.Motes,"b0e860","fbffe0",.1f));
        // Ribs of something it already ate. The marrow has not gone out.
        Ground("book:Skarr",Hole("Rib|Rim",Mouth.Rend,"b060f0","f4e4ff","181020",Kerb.Claw,11,Poise.Bow,Order.Spiral,"9c8068",Craft.Grain,9,1,2,.9f));
        Work("book:Skarr",W("Rib",Craft.Fissure,"c878ff","fbf0ff",1.6f,.35f,.04f,way:SZ,skin:"a08458",second:"6c5040"));
        Edge("book:Skarr",G("Rib",Hem.Smoke,"a050e8","f4e4ff",.28f,.4f,grain:3.4f));
        Go("book:Skarr",Backs(Stalk(3,2.5f,.3f,-.6f,.1f,.7f,1.2f,.36f,Gait.Walk)));
        // The jaw is older than bone. What holds it together now is the river it was found in.
        Work("book:Noxis",W("Jawbone",Craft.Fissure,"50b8ff","f0fbff",1.6f,.34f,.035f,skin:"3c4c60",second:"1c2838"),W("Serration",Craft.Frost,"90e0ff","ffffff",2,.3f,.03f,skin:"c8d8e0"));
        Edge("book:Noxis",G("Jawbone",Hem.Tide,"50b8ff","f0fbff",.24f,.35f));
        // A territory has an edge, and he walks out to it before he says so.
        Go("book:Grond",Backs(Out(3,.27f,.04f,.62f,.36f,-.6f,Gait.Walk,1)));

        // Dire Wolf. Teeth are teeth. The moon is another matter.
        Edge("basic:Fang",G("Gum",Hem.Smoke,"c02848","ffc8c8",.12f,.5f));
        // The moon hangs lower than it should and it is made of its own light.
        Work("kind:4:1:Howl",W("Globe",Craft.Stream,"a8d8ff","ffffff",1.5f,.35f,.035f,skin:"8c9cb4",second:"b4c0d0"));
        Edge("kind:4:1:Howl",G("Globe",Hem.Bloom,"a0d8ff","ffffff",.4f,.7f));
        Work("kind:4:1:Mark",W("Flint",Craft.Fissure,"ffc848","fffbe0",1.8f,.35f,.035f,way:SZ,skin:"485878"));
        Edge("kind:4:1:Mark",G("Dawn",Hem.Flame,"ffc030","fffbd0",.3f,.7f),G("Lichen",Hem.Motes,"ffc840","fffbe0",.16f));
        Go("kind:4:1:Mark",Out(2,.3f,.62f,.94f,.36f,1.1f,forms:0));
        Edge("kind:4:1:Rip",G("Spike",Hem.Bloom,"ffb0a0","ffffff",.1f),G("Band",Hem.Smoke,"e05040","ffd8c8",.18f,.5f));
        // Hackles of frost standing up along a spine that is mostly breath.
        Work("book:Bracken",W("Spine",Craft.Frost,"70d8ff","ffffff",2,.4f,skin:"3c4c70"));
        Edge("book:Bracken",G("Hackle",Hem.Frost,"80dcff","ffffff",.22f,.55f,most:36));
        Work("book:Fenric",W("Hook",Craft.Stream,"ff5030","ffe0b0",2,.45f,skin:"701420"));
        Edge("book:Fenric",G("Hook",Hem.Flame,"ff3820","ffc898",.2f,.45f),G("Poison cord",Hem.Smoke,"a8f030","f8ffd8",.22f,.6f));
        // The wolf runs inside the bigger wolf.
        Go("kind:4",Charge(3,1f,.35f,-1.5f));
        // Snow with something in it. The banks have no edges because they are still falling.
        Ground("kind:4:2:Ambush",Hole("Bank|Powder",Mouth.Frost,"80d8ff","ffffff","202c44",Kerb.Puff,10,Poise.Float,Order.Scatter,"c8dcf0",Craft.Frost,11,1.5f,2,.9f));
        Edge("kind:4:2:Ambush",G("Bank|Powder",Hem.Frost,"b8e4ff","ffffff",.36f,.6f,grain:4,soft:"b4c8e0",thick:.86f),G("Canine",Hem.Bloom,"c0ecff","ffffff",.14f));
        // Night with a wolf's jaw. Smoke at the edges, obsidian in the bite.
        Work("kind:4:2:DrainLife",W("Jaw|Slate|Obsidian",Craft.Stars,"c070ff","fbf0ff",1.8f,.22f,.03f,inner:.04f,skin:"140e24",second:"1c1430"));
        Edge("kind:4:2:DrainLife",G("Jaw|Slate|Ear",Hem.Smoke,"7838d0","e8d0ff",.4f,.5f,grain:3),G("Fang",Hem.Bloom,"e0c0ff","ffffff",.14f));
        Go("kind:4:2:DrainLife",Rush(3,1.4f,.75f,1.4f,.4f));

        // Doomguard. The law, set in iron and still hot from the forge that wrote it.
        Edge("catalog:Doomguard:1:Glaive Rend",G("Hooked cut",Hem.Flame,"ff5828","ffe0a8",.18f,.6f));
        Edge("catalog:Doomguard:2:Execution Mark",G("Incision",Hem.Flame,"ff5020","ffe0a0",.2f,.6f),G("Needle",Hem.Smoke,"e02038","ffc0b0",.2f));
        Go("catalog:Doomguard:2:Execution Mark",Hover(2,.36f,1.2f,.46f,.2f,.6f,-10,1));
        Work("catalog:Doomguard:2:Judgment",W("Gauntlet",Craft.Runes,"80c8ff","f8fdff",2,.4f,skin:"2c4c78"));
        Edge("catalog:Doomguard:2:Judgment",G("Gauntlet",Hem.Flame,"70c0ff","f8fdff",.26f,.45f));
        Work("book:Dravok",W("Serif",Craft.Char,"ff5018","ffe090",2,.5f,skin:"3c1018"));
        Edge("book:Dravok",G("Serif|Script",Hem.Flame,"ff5018","ffe090",.24f,.6f,most:28));
        Go("book:Dravok",Hover(3,.38f,1.4f,.5f,.2f,-.7f,-10,1)with{High=.4f});
        // What it takes is not a thing. It is pulled out as breath and it comes out unwilling.
        Edge("book:Kraz",G("Uncollected tithe",Hem.Smoke,"88f060","f8ffe8",.32f,.7f,grain:3.4f,soft:"58a838",thick:.8f),G("Breath",Hem.Smoke,"80f058","f4ffe0",.16f,.6f,most:36));
        Go("book:Kraz",Stalk(3,1.7f,.4f,.7f,.06f,.5f,1.22f,.44f));
        Work("book:Neth",W("Metacarpal|Iron finger",Craft.Runes,"60c8ff","f8ffff",2,.4f,skin:"204868"),W("Cuff",Craft.Stream,"50c0ff","f4ffff",2,.35f,skin:"101c40"));
        Edge("book:Neth",G("Metacarpal|Iron finger|Thumb",Hem.Tide,"50c0ff","f4ffff",.28f,.5f));
        Go("book:Neth",Hover(3,.36f,1.3f,.5f,.2f,.7f,-10,1)with{High=.4f});
        Work("book:Urel",W("Gallows frame|Plank",Craft.Grain,"ffc850","fffbe0",1.8f,.35f,.035f,way:SZ,skin:"281c30"));
        Edge("book:Urel",G("Joint",Hem.Flame,"ffb838","fffbe0",.24f),G("Gallows frame",Hem.Smoke,"70589c","ece0ff",.24f,.3f));
        Work("book:Vorash",W("Rough plank|Upright|Brace",Craft.Grain,"b070ff","f8f0ff",1.8f,.4f,.035f,way:SZ,skin:"38241c",second:"241828"));
        Edge("book:Vorash",G("Upright|Brace",Hem.Smoke,"7848c8","e8d8ff",.28f,.4f),G("Wire",Hem.Bloom,"a868f0","f4e8ff",.12f));
        Go("book:Vorash",Hover(3,.5f,1.5f,.6f,.5f,-1f,-12)with{Blow=true});

        // Dragon Guardian. Nobody's treasure is only metal.
        Work("kind:16:0",W("Forearm",Craft.Scales,"60b0ff","f4faff",2,.4f,skin:"2458a0"));
        Edge("kind:16:0",G("Talon hook|Talon bone",Hem.Static,"70c0ff","ffffff",.18f,.5f),G("Needle",Hem.Static,"90d8ff","ffffff",.16f,.8f));
        Work("kind:16:1:Mark",W("Pillar|Yoke",Craft.Runes,"ffc848","fffbe0",2,.35f,.035f,way:SZ,skin:"7c786c"),W("Gong plate",Craft.Stream,"ffd868","ffffe8",2,.4f,skin:"b88828"));
        Edge("kind:16:1:Mark",G("Gong rim",Hem.Flame,"ffb830","fffbd0",.22f,.5f));
        Work("kind:16:1:Nova",W("Great crystal|Lesser crystal|Ice",Craft.Crystal,"ff8850","fff4e0",2,.45f,skin:"a8b8c8"));
        Edge("kind:16:1:Nova",G("Great crystal",Hem.Flame,"ff7040","ffe8c0",.3f,.5f),G("Ice",Hem.Frost,"a0e0ff","ffffff",.2f,.4f));
        Edge("kind:16:1:Volley",G("Scale|Flier",Hem.Flame,"40f0a0","f0fff8",.18f,.5f));
        Edge("book:Caladormu",G("Liquid gold",Hem.Flame,"ffb020","fffbd0",.26f,.8f),G("Interlocked gold",Hem.Motes,"ffc030","fffbe0",.14f,.4f,most:28),G("Deadlock",Hem.Flame,"ffa828","fff4c0",.22f,.4f));
        Work("book:Orygos",W("Basalt",Craft.Crystal,"48b8ff","f8ffff",1.8f,.4f,.04f,way:SZ,skin:"142440",second:"1c3860"));
        Edge("book:Orygos",G("Lode",Hem.Frost,"50b8ff","f4ffff",.2f,.4f,most:32),G("Gold cap",Hem.Flame,"ffb030","fffbd0",.16f));
        Work("book:Theralis",W("Column",Craft.Vines,"60ffa0","f8fff4",2,.4f,way:SZ,skin:"2c2038"));
        Edge("book:Theralis",G("Bullion|Stolen blessing",Hem.Flame,"ffb030","fffbd0",.26f,.6f),G("Payment",Hem.Smoke,"60ffa0","f4fff8",.24f,.7f));
        Work("book:Velastrasz",W("Black iron|Cast bezel",Craft.Char,"ff5818","ffe090",1.8f,.4f,.04f,skin:"482018",second:"2c1818"));
        Edge("book:Velastrasz",G("Pressure core|Pressure ring",Hem.Flame,"ff5818","ffe890",.32f,.6f),G("Gilded tooth",Hem.Bloom,"ffc858","fffbe0",.12f));
        Edge("book:Zerythia",G("Devouring seam",Hem.Smoke,"8840e0","f0d8ff",.2f,.5f,most:25),G("Obol|Loaded coin",Hem.Smoke,"a860ff","f8ecff",.18f,.5f,most:30));
        // The heap glows from underneath, the way coals do.
        Work("kind:16:3",W("Heap|Crest",Craft.Scales,"ffc038","fffbd0",2.4f,.5f,.04f,skin:"9c6418",second:"d09828"),W("Chest|Lid plank",Craft.Grain,"ff9830","fff0c0",2,.3f,skin:"4c2814"));
        Edge("kind:16:3",G("Heap",Hem.Flame,"ff9820","fff0a8",.34f,.4f,grain:3.4f),G("Ingot|Coin",Hem.Flame,"ffb828","fffbd0",.16f,.5f));
        Go("kind:16:3",Hover(3,.3f,1.6f,.5f,.2f,1.1f,-12,0));

        // Earth Warden. It is the ground, standing up.
        Work("basic:Sunder",W("Jointed stone|Lip",Craft.Fissure,"ff7828","ffe8b0",2,.4f,gap:.025f,skin:"543830"));
        Work("kind:79:1:Bash",W("Glass|Splinter",Craft.Crystal,"70ff80","f8fff0",1.8f,.25f,.03f,skin:"14202c"),W("Ash core",Craft.Runes,"b878ff","fbf4ff",2,.4f,way:SZ,skin:"202c3c"));
        Edge("kind:79:1:Bash",G("Glass",Hem.Smoke,"60f078","f4ffe8",.22f,.4f));
        // Each furrow opens before the blade that turns it.
        Work("kind:79:1:Dig",W("Mound",Craft.Fissure,"5ee6d2","fff4c8",1.8f,.35f,gap:.03f,skin:"4c342c"),W("Blade",Craft.Runes,"ffc048","fffbe0",2,.35f,way:SZ,skin:"543c34"));
        Edge("kind:79:1:Dig",G("Melt",Hem.Flame,"ffa828","fff4b8",.2f,.6f));
        Go("kind:79:1:Dig",Stalk(2,2f,.14f,-.3f,.5f,.74f,.8f,.4f,Gait.Walk));
        Work("kind:79:1:Mark",W("Maul|Shaft",Craft.Runes,"60d0ff","f8ffff",2,.35f,way:SZ,skin:"4c3828"));
        Edge("kind:79:1:Mark",G("Branch",Hem.Static,"60d0ff","ffffff",.22f,.7f),G("Cold steel",Hem.Frost,"70d8ff","ffffff",.2f,.35f));
        Go("kind:79:1:Mark",Out(2,.3f,.04f,.5f,.36f,-.4f,Gait.Walk,0));
        Work("book:Dawnrock",W("Ashlar|Vault|Joint",Craft.Fissure,"ffc048","fffbe0",1.7f,.3f,.035f,skin:"6c4c34",second:"3c2c28"),W("Keystone",Craft.Runes,"ffc848","fffbe0",2,.5f,skin:"4c3428"));
        Edge("book:Dawnrock",G("Keystone",Hem.Flame,"ffb838","fffbd0",.26f,.45f));
        Work("book:Duskrock",W("Granite",Craft.Crystal,"a058f0","e8d0ff",1.6f,.16f,.026f,way:SZ,skin:"1c1830",second:"2c2040"));
        Edge("book:Duskrock",G("Craze",Hem.Static,"b060ff","fbf0ff",.18f,.6f),G("Granite",Hem.Smoke,"6830b8","c8a0f0",.22f,.2f,dark:true));
        Go("book:Duskrock",Out(3,.34f,.04f,.62f,.34f,-.4f,Gait.Walk,1));
        Work("book:Galerock",W("Core|Tread|Rolling shale",Craft.Fissure,"90ff50","fbffe0",1.8f,.4f,gap:.025f,skin:"2c3430",second:"44382c"));
        Edge("book:Galerock",G("Tread",Hem.Motes,"90f058","f8ffe0",.26f,.4f));
        Work("book:Tiderock",W("Slate",Craft.Fissure,"48c8ff","f4ffff",1.7f,.35f,.035f,way:SZ,skin:"24303c",second:"1c3c50"));
        Edge("book:Tiderock",G("Course",Hem.Tide,"48c8ff","f4ffff",.22f,.4f,most:28));
        Work("kind:79",W("Column|Oblique|Cloven peak",Craft.Char,"ff5818","ffe078",1.8f,.5f,.04f,way:SZ,skin:"2c2020",second:"402824"));
        Edge("kind:79",G("Cap",Hem.Flame,"ff5818","ffe078",.24f,.3f,most:24));

        // Feral Worgen begins. A trap, and what set it off.
        Edge("kind:12:0",G("Rim",Hem.Flame,"ffa830","fff4c0",.14f,.4f),G("Broken tooth",Hem.Smoke,"e8d8b0","ffffff",.12f));
    }
}
