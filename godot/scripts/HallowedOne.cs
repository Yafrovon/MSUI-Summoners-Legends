using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Wendigo, Protector, Berserker, Bog Giant and Briar Champion.
public partial class Valley
{
    static void HallowOne()
    {
        // Alpine Wendigo. Granite piled by nobody. The amber binding is a promise and it is still warm.
        Work("kind:92:1:Guard",W("Granite",Craft.Runes,"ff9c30","fff0c0",2.4f,.4f,way:SY,skin:"343844",second:"565c6c"),W("Binding",Craft.Grain,"ffb040","fff4c8",3,.5f,skin:"6a3c14"));
        Edge("kind:92:1:Guard",G("Ram|Rib",Hem.Flame,"ff8a20","fff0b0",.16f));
        // The summit is torn off with its weather still on it.
        Work("book:Hrundi",W("Base|Peak",Craft.Fissure,"ffc850","fffbe0",2.4f,.6f,gap:.025f,way:-SZ,skin:"4a3c58",second:"2c2436"),W("Crown",Craft.Crystal,"ffe890","ffffff",3,.6f));
        Edge("book:Hrundi",G("Peak|Crown",Hem.Bloom,"ffb840","fff6d0",.24f,.6f),G("Spur",Hem.Flame,"ffb030","fff6d0",.14f));
        // Snow that was never soft. Old blue ice is packed inside each block, and the cold smokes off the top row.
        Work("book:Knut",W("Snow brick",Craft.Frost,"58c8ff","f4feff",2.6f,.5f,.07f,inner:.35f,way:SY,skin:"7aa8cc",second:"3a6a98"),W("Snowcap",Craft.Frost,"88dcff","ffffff",3,.35f,inner:.3f,skin:"c4dcee",second:"8ab8dc"),W("Buttress",Craft.Crystal,"50c0ff","f4feff",4,.8f,gap:.03f,way:SY,skin:"2c5c88"));
        Edge("book:Knut",G("Snowcap",Hem.Frost,"70c8ff","f4feff",.3f,.5f,.7f,3.4f),G("Buttress",Hem.Frost,"50b8ff","f0fcff"));
        // The storm has no edge at all. Whatever is inside it is only ever half seen.
        Work("book:Ygvar",W("Core",Craft.Storm,"40b0ff","f0feff",3,.8f,.07f,inner:.5f,skin:"10304c",second:"1c4a70"));
        Edge("book:Ygvar",G("Snow",Hem.Frost,"88d4ff","ffffff",.34f,grain:2.2f,power:.8f,most:39,soft:"c4e0f4",thick:.62f),G("Core",Hem.Static,"50b8ff","ffffff",.3f,.7f));
        Go("book:Ygvar",Out(3,.36f,.04f,.56f,.4f,-.8f,Gait.Walk,0));
        // Ancient Protector. The grain of the oak is a year for a year. The last ring is still being written.
        Work("kind:81:1:Guard",W("Cut face",Craft.Grain,"ffb040","fff4c0",3,.45f,skin:"8a5424",second:"6a3c18"),W("Rough bark",Craft.Fissure,"ff7818","ffe890",2,.7f,gap:.04f,skin:"3a2012"));
        Edge("kind:81:1:Guard",G("Rough bark",Hem.Motes,"ff9020","fff0b0",.3f,.35f));
        // The root tide runs on sap. It is light first and wood after.
        Work("book:Melandor",W("Braid",Craft.Grain,"80ff50","f8ffd0",1.6f,.22f,.035f,way:SZ,skin:"5a3a20",second:"3a2414"),W("Moss",Craft.Stream,"60e838","f4ffc8",2,.4f,skin:"3c6a24",second:"24441a"),W("Raised soil",Craft.Fissure,"70f040","f8ffd0",2,.25f,.035f,.02f,skin:"3a2414",second:"22160c"),W("Barb",Craft.Stream,"a0ff50","fffff0",3,.8f,.08f,way:SZ,skin:"3a2414"));
        Edge("book:Melandor",G("Barb",Hem.Flame,"60ff40","f4ffc8",.26f),G("Moss",Hem.Motes,"70f040","f8ffd0",.26f,.6f,.8f,most:30));
        // The last acorn holds a night of its own.
        Work("book:Tharnok",W("Kernel",Craft.Grain,"c070ff","fff0ff",3.4f,.4f,.035f,way:SZ,skin:"9a5a28",second:"6a3a30"),W("Cup wall",Craft.Fissure,"a858ff","fae8ff",1.4f,.3f,gap:.02f,skin:"2c1c24"),W("Edge",Craft.Stars,"b870ff","ffffff",5,.35f,skin:"3a2458"));
        Edge("book:Tharnok",G("Kernel|Cup$",Hem.Smoke,"8040d8","f0e0ff",.4f,.55f,grain:3),G("Edge",Hem.Flame,"9048ff","f8e8ff"));
        // Living bark closes round them with the ember still in it.
        Work("book:Granthir",W("Cork",Craft.Fissure,"ff8420","fff0a0",2,.6f,gap:.035f,way:SZ,skin:"3a1a10",second:"5a2c16"));
        Edge("book:Granthir",G("Ember edge",Hem.Flame,"ff7a18","fff0a0",.18f,.4f,most:45));
        // Four nails of winter, blue to the root. The cold trails off them as they come down.
        Work("kind:92:0",W("Ice nail",Craft.Frost,"60d0ff","ffffff",2.4f,.6f,way:-SX,skin:"3c84ac",second:"9cdcf0"));
        Edge("kind:92:0",G("Ice nail",Hem.Frost,"70d8ff","ffffff",.2f));
        // Every crystal is still growing at its tips.
        Work("kind:92:1:Roar",W("Arm",Craft.Crystal,"60f0ff","ffffff",3,.6f,skin:"3c9cbc"),W("Seed",Craft.Stars,"80f8ff","ffffff",3,.8f,skin:"1c4c64"));
        Edge("kind:92:1:Roar",G("Branch",Hem.Frost,"90fff0","ffffff",.16f,.7f,most:36),G("Seed",Hem.Bloom,"70f0ff","ffffff",.24f));
        // A line nobody is meant to cross. The glass is black and the dark leaks off the points.
        Work("book:Grendel",W("Shard",Craft.Crystal,"a050ff","f4e0ff",3,.55f,gap:.02f,way:SY,skin:"1a1024",second:"341c50"));
        Edge("book:Grendel",G("Shard",Hem.Smoke,"7030d0","e8d0ff",.34f,.45f,grain:3));
        // Shackles cut from one lake. The chain is old iron and stays iron.
        Work("book:Ulf",W("Cuff",Craft.Frost,"50c0ff","f4feff",3,.55f,inner:.3f,skin:"24608c",second:"5898c0"),W("Ice",Craft.Crystal,"58ccff","ffffff",4,.6f,way:SY,skin:"2c6890"));
        Edge("book:Ulf",G("Cuff|Clasp",Hem.Frost,"60c8ff","ffffff",.24f),G("Ice",Hem.Bloom,"50b8ff","f0fcff",.2f));
        Go("book:Ulf",Out(3,.3f,.72f,1.2f,.3f,-.6f,Gait.Walk,0));

        // Three crooks of living bough. Amber runs out to the hooks as they close.
        Work("kind:81:0",W("Crook",Craft.Grain,"ffa830","fff4c0",2,.5f,way:SZ,skin:"4a2a18",second:"6a3c20"));
        Edge("kind:81:0",G("Horn|Peel",Hem.Motes,"ffa030","fff4c0",.2f));
        // The bough grows out of violet roots and shelters somebody. Dusk gathers under its leaves.
        Ground("kind:81:1:Aegis",Hole("Fork|Branch|Sap line",Mouth.Roots,"a860ff","f8ecff","241628",Kerb.Root,9,stuff:"5a3a34",craft:Craft.Grain,join:.9f,most:1,least:.8f));
        Work("kind:81:1:Aegis",W("Branch",Craft.Stream,"b070ff","fff0ff",1.6f,.45f,way:SX,skin:"4a2c28"));
        Edge("kind:81:1:Aegis",G("Blossom",Hem.Bloom,"ffb040","fff8d0",.22f),G("Leaf",Hem.Motes,"b080ff","f8ecff",.3f,.4f,.8f));
        // The swinging arm is a log with the sun caught in its rings.
        Ground("kind:81:1:Bash",Hole("Root",Mouth.Roots,"a8e040","fbffd0","2c2010",Kerb.Root,8,stuff:"5a4024",craft:Craft.Grain,join:1,most:2));
        Work("kind:81:1:Bash",W("Wood|Burl",Craft.Grain,"ffb030","fff8c8",2,.5f,way:SZ,skin:"4a2c18",second:"6a4020"));
        Edge("kind:81:1:Bash",G("End grain|Sap",Hem.Flame,"ffa820","fff8c8",.22f));
        Ground("kind:81:1:Guard",Hole("Bark$|Summer",Mouth.Roots,"ff9820","fff4c0","2a1a0c",Kerb.Root,9,Poise.Lift,stuff:"5a3818",craft:Craft.Grain,join:1,most:2,least:1.05f));
        // Fifteen squirrels, and none of them quite solid.
        Edge("kind:81:1:Roar",G("Body",Hem.Motes,"80ff70","f8ffe0",.18f,.6f));
        // The canopy is the sun. Its leaves go to light at the tips.
        Work("book:Aurelon",W("Leaf",Craft.Vines,"ffe060","fffff0",2.4f,.5f,way:SZ,skin:"3c7030",second:"6a8c2c"));
        Edge("book:Aurelon",G("Leaf",Hem.Flame,"ffd040","fffbe0",.26f,.6f),G("Solstice",Hem.Bloom,"ffd050","ffffe8",.4f));
        Go("book:Aurelon",Out(3,.24f,.1f,.62f,.3f,-.5f,Gait.Walk,0));
        Go("book:Melandor",Out(3,.2f,.05f,.5f,.35f,0,Gait.Walk,0));
        // Water that happens to be a tree. Light runs down every rib and drips off the ends.
        Edge("book:Orroth",G("Blade",Hem.Tide,"40d8ff","f0ffff",.24f,.55f),G("Heart",Hem.Bloom,"60e8ff","ffffff",.34f));
        // The knees of the oldest tree. It takes the weight and the sap lights.
        Work("kind:81:3",W("Buttress",Craft.Fissure,"ffb838","fff8c8",2,.5f,gap:.03f,way:SZ,skin:"3c2214",second:"5a341c"),W("Joint",Craft.Grain,"ffb838","fff8c8",2,.4f,skin:"4a2e1c"));
        Edge("kind:81:3",G("Sap",Hem.Flame,"ffb030","fff8c8",.22f));

        // Berserker. One curved fang of steel, crisp, and the blood heat that comes off the teeth.
        Work("kind:94:0",W("Curved steel",Craft.Fissure,"ff5020","ffe0a0",2.4f,.6f,gap:.02f,way:SZ,skin:"2a1a24"));
        Edge("kind:94:0",G("Fang",Hem.Flame,"ff6018","ffe8a0",.18f));
        // Pitch burns where it wants to.
        Work("kind:94:1:Rally",W("Pitch",Craft.Char,"ff6820","fff0a0",2.4f,.7f,way:SZ,skin:"2a120e"));
        Edge("kind:94:1:Rally",G("Wrap",Hem.Flame,"ff7018","fff4b0",.36f,.8f));
        // The axe is cold iron. Only the edge that has drunk is alight.
        Work("kind:94:1:Rip",W("Axe head",Craft.Runes,"60d8ff","f4ffff",2,.6f,way:-SZ,skin:"242a40"));
        Edge("kind:94:1:Rip",G("Biting edge",Hem.Frost,"60e0ff","ffffff",.26f,.8f));
        Work("book:Akil",W("Serration",Craft.Fissure,"ffc030","fffbd0",2,.7f,skin:"34101c"));
        Edge("book:Akil",G("Hot edge",Hem.Flame,"ffb020","fffbd0",.26f,.7f),G("Droplet",Hem.Bloom,"ffc040","fffbd0",.16f));
        Go("book:Akil",Out(3,.42f,.72f,1.16f,.32f,.3f,forms:0));
        // Slate does not glow. The veins in it do.
        Work("book:Jamba",W("Slate",Craft.Fissure,"ffd060","fffbe0",1.5f,.4f,gap:.02f,way:SY,skin:"303c48",second:"4c5868"));
        Edge("book:Jamba",G("Vein",Hem.Flame,"ffc840","fffbe0",.2f));
        // The weight comes down in the dark and brings some with it.
        Work("book:Jinzak",W("Iron",Craft.Runes,"a060ff","f8e8ff",2,.5f,way:-SX,skin:"161020",second:"2c1c40"));
        Edge("book:Jinzak",G("Iron",Hem.Smoke,"6a30c0","e0c8ff",.36f,.4f,grain:3),G("Bevel",Hem.Bloom,"ff9850","fff0d8",.14f));
        Go("book:Jinzak",Out(3,.55f,.1f,.9f,.4f,.7f,forms:1));
        // Debts of blood. The drops are heavy and the cords are wet light.
        Work("book:Tazjin",W("Drop",Craft.Stream,"ff3040","ffd8c8",2.4f,.8f,way:SZ,skin:"6c0418",second:"a01030"));
        Edge("book:Tazjin",G("Sinew",Hem.Tide,"ff2840","ffc8b8",.18f,.3f,.7f,most:28),G("Drop",Hem.Bloom,"ff3040","ffd0c0",.26f));
        // Three fists of red temper. Gold studs are the only cool thing on them.
        Work("book:Zul'rok",W("Clenched",Craft.Char,"ff4818","ffe890",2.4f,.8f,skin:"5a0a10",second:"8c1418"));
        Edge("book:Zul'rok",G("Clenched",Hem.Flame,"ff3010","ffd070",.34f,.3f),G("Spike",Hem.Flame,"ff9020","fff4b0",.16f));

        // Bog Giant. Wet black wood with marsh fire in the splits.
        Work("kind:83:0",W("Bogwood",Craft.Grain,"b0ff40","fbffd0",2,.5f,way:SZ,skin:"1c1424",second:"34243c"));
        Edge("kind:83:0",G("Hook|Shard tip",Hem.Flame,"a0ff30","f8ffc8",.2f));
        // The bog keeps an arm for this. It comes up through its own pool and the water hangs off it.
        Ground("kind:83:1:Bash",Hole("Forearm|Palm|Clod",Mouth.Pool,"a8d838","fbffd0","1e180c",Kerb.Reed,11,stuff:"60702c",craft:Craft.Stream,sides:9,join:1,most:2,least:.8f,depth:1.5f));
        Work("kind:83:1:Bash",W("Forearm|Palm",Craft.Fissure,"b8ff40","fbffd0",2,.5f,gap:.03f,way:SZ,skin:"5a3c24",second:"34281a"),W("Finger|Thumb",Craft.Fissure,"b8ff40","fbffd0",1.6f,.45f,skin:"5a3c24"));
        Edge("kind:83:1:Bash",G("Clod|Fold|Knuckle",Hem.Motes,"a0e838","f8ffc8",.26f,.4f));
        Ground("kind:83:1:Guard",Hole("Peat",Mouth.Pool,"50d8b0","f0fff4","16201a",Kerb.Reed,9,Poise.Float,stuff:"5a7034",craft:Craft.Vines,sides:9,join:.8f,most:4));
        Work("kind:83:1:Guard",W("Peat",Craft.Vines,"80ff60","fbffe0",2,.45f,way:SZ,skin:"342018",second:"2c4420"));
        Edge("kind:83:1:Guard",G("Peat",Hem.Frost,"60d880","e8ffe8",.24f,.35f,.8f),G("Cattail",Hem.Motes,"ffe060","fffff0",.2f));
        // Spores have no skin. They are a green lamp with threads.
        Edge("kind:83:1:Plague",G("Spore core",Hem.Smoke,"b0ff40","fbffd0",.34f,power:1.1f,grain:4,soft:"5aa020",thick:.85f),G("Thread",Hem.Motes,"b8ff50","fbffd0",.12f,.4f,most:48));
        Go("kind:83:1:Plague",Out(2,.34f,.08f,.52f,.3f,.4f,Gait.Walk,0));
        // The pitch takes the light out of the grass and the cold cracks it open again.
        Ground("book:Boggart",Hole("Tar|Edge",Mouth.Ink,"58d8ff","f4ffff","0c0a14",Kerb.Drop,10,Poise.Float,stuff:"241c34",craft:Craft.Stream,sides:9,join:1,most:1,least:1,depth:1.5f));
        Work("book:Boggart",W("Tar",Craft.Stream,"6040c0","d8f4ff",2.4f,.4f,skin:"100a18",second:"241c34"));
        Edge("book:Boggart",G("Tar",Hem.Smoke,"4830a0","b0e8ff",.4f,.35f,grain:3,dark:true),G("Edge",Hem.Frost,"60d8ff","ffffff",.24f),G("Ice seal",Hem.Frost,"70e0ff","ffffff",.18f));
        Go("book:Boggart",Out(3,.38f,.1f,.66f,.3f,-.5f,Gait.Walk,0));
        Ground("book:Burr",Hole("Wattle|Seed head",Mouth.Pool,"e0c040","fffbd8","241a0c",Kerb.Reed,11,stuff:"8c7034",craft:Craft.Grain,sides:9,join:1,most:3));
        Work("book:Burr",W("Wattle",Craft.Grain,"ffd040","fffbd8",2,.4f,skin:"6a4828",second:"4a5c20"));
        Edge("book:Burr",G("Seed head",Hem.Flame,"ffc838","fffbd8",.24f));
        // The wave is ink with a violet skin. It never settles on where it ends.
        Edge("book:Peat",G("Sludge",Hem.Tide,"8038e0","f0d8ff",.3f,.5f,soft:"1c1028",thick:.95f),G("Glint",Hem.Tide,"b060ff","f8e8ff",.2f,.8f),G("Palm|Finger",Hem.Smoke,"8840e0","ecd8ff",.24f,.6f));
        Work("book:Sedge",W("Scum",Craft.Vines,"50ffa0","f4fff0",2.4f,.4f,skin:"286034",second:"4c8c2c"));
        Edge("book:Sedge",G("Scum",Hem.Tide,"40f0a0","f0fff4",.26f,.6f));
        Go("book:Sedge",Out(3,.26f,.06f,.56f,.36f,.4f,Gait.Walk,0));
        Edge("book:Wicker",G("Moss",Hem.Motes,"b0ff50","fbffd8",.22f,.5f,most:40));
        Go("book:Wicker",Out(3,.32f,.08f,.62f,.32f,-.6f,Gait.Walk,0));

        // Briar Champion. A saw that remembers being a hedge.
        Work("kind:65:0",W("Root|Knot",Craft.Grain,"c8ff50","fffff0",2,.5f,way:SZ,skin:"4a2818",second:"6a3c20"));
        Edge("kind:65:0",G("Hone|Bite|Snapped tooth",Hem.Flame,"c0ff40","fbffd8",.16f));
        Work("kind:65:1:Bash",W("Rim|Knuckle",Craft.Vines,"40ffb0","f0fff8",3,.5f,skin:"285c2c",second:"1c4c50"));
        Edge("kind:65:1:Bash",G("Knuckle|Twist",Hem.Tide,"40e8c0","f0fffc",.2f,.5f));
        // Mail that was grown. The return shot leaves it hot.
        Work("kind:65:1:Mirror",W("Yoke|Stake",Craft.Grain,"c8ff50","fffff0",2,.4f,skin:"5a3a24"));
        Edge("kind:65:1:Mirror",G("Rib",Hem.Motes,"a0ff50","fbffe0",.24f,.5f),G("Clasp",Hem.Bloom,"ff4060","ffe0e0",.14f));
        Ground("kind:65:1:Rally",Hole("Stake",Mouth.Bloom,"ff9040","fff0d0","241808",Kerb.Thorn,9,stuff:"5a6024",craft:Craft.Vines,join:1,most:1,least:.6f));
        Work("kind:65:1:Rally",W("Stake",Craft.Grain,"ffb040","fff4d0",2,.5f,way:SZ,skin:"4a3020"));
        Edge("kind:65:1:Rally",G("Leaf$",Hem.Motes,"ffb050","fff8d8",.28f,.6f),G("Fruit",Hem.Bloom,"ff3858","ffe0d8",.18f));
        Work("kind:65:1:Rip",W("Wood|Stem",Craft.Grain,"ffe860","ffffff",2,.35f,skin:"c8bc90",second:"8c7c50"),W("Bill",Craft.Fissure,"ffc050","fffbe0",2,.5f,skin:"7a4420"));
        Edge("kind:65:1:Rip",G("Spike|Sap",Hem.Flame,"ffe050","ffffff",.2f));
        // A cage of thorns is a kindness, seen from inside. The points smoulder.
        Ground("book:Burga",Hole("Cane",Mouth.Bloom,"40e0b0","f0fff8","14241c",Kerb.Thorn,11,Poise.Lift,stuff:"34702c",craft:Craft.Vines,join:1.2f,most:1,least:.9f));
        Edge("book:Burga",G("Barb",Hem.Flame,"70ff90","f8fff0",.2f),G("Cane",Hem.Motes,"50e8a0","f0fff4",.18f,.5f,most:30),G("Burr",Hem.Bloom,"70ff90","f8fff0",.2f));
        Work("book:Kazrun",W("Thorn|Dew",Craft.Stream,"ff4060","ffe0dc",2,.7f,way:SZ,skin:"7a0c28",second:"340a1c"));
        Edge("book:Kazrun",G("Thorn|Dew|Drop",Hem.Tide,"ff2848","ffd0c8",.26f,.6f));
        Work("book:Oggra",W("Twist",Craft.Stream,"ffc850","fffbe0",1.8f,.6f,skin:"5a3420"));
        Edge("book:Oggra",G("Twist",Hem.Flame,"ffb838","fffbe0",.22f,.5f,most:32));
        // The rose is on fire and so is the pole under it.
        Edge("book:Rhokkar",G("Silk",Hem.Flame,"ff4828","ffd8a0",.24f,.6f),G("Rose",Hem.Flame,"ff2850","ffd0c0",.3f,.7f));
        Go("book:Rhokkar",Stalk(3,1.5f,.34f,.7f,.3f,.8f,1.3f));
        Ground("book:Tazok",Hole("Spine",Mouth.Bloom,"90ff40","fbffd8","1a240e",Kerb.Thorn,11,stuff:"4c7c24",craft:Craft.Vines,join:1.1f,most:2,least:.9f));
        Work("book:Tazok",W("Spine",Craft.Stream,"a0ff40","ffffe8",2.4f,.6f,way:SZ,skin:"6c8c3c",second:"c8cc9c"));
        Edge("book:Tazok",G("Spine",Hem.Flame,"90ff38","fbffd8",.22f,.5f,most:36));
        Go("book:Tazok",Out(3,.46f,.06f,.54f,.3f,-.8f,forms:0));

        // Bristleback. The hide is painted and the paint is awake.
        Work("kind:24:0",W("Hide",Craft.Fissure,"ff4828","ffe0b0",2,.5f,skin:"4a2c20"));
        Edge("kind:24:0",G("War paint",Hem.Flame,"ff3820","ffd0a0",.2f,.7f));
        Work("kind:24:1:Pounce",W("Log",Craft.Runes,"ffc040","fffbe0",3,.55f,way:SZ,skin:"4a3018"));
        Edge("kind:24:1:Pounce",G("Log",Hem.Motes,"ffb838","fffbe0",.26f,.4f),G("Link core",Hem.Bloom,"ffd060","fffff0",.12f));
        Work("kind:24:1:Rip",W("Leather",Craft.Runes,"60d0ff","f8ffff",3.4f,.6f,skin:"7a2820",second:"4a181c"));
        Edge("kind:24:1:Rip",G("Leather",Hem.Smoke,"4cb8ff","ecfaff",.3f,.5f,grain:3.4f),G("Split seam",Hem.Flame,"60d0ff","ffffff",.2f));
        // The furrow is wet under the grass and it shines where he has just been.
        Work("book:Bolo",W("Turf",Craft.Fissure,"50c8ff","f4ffff",2,.6f,gap:.04f,skin:"4c3c24",second:"3c5828"));
        Edge("book:Bolo",G("Turf",Hem.Motes,"58d0ff","f4ffff",.24f,.4f,most:28));
        Work("book:Grunter",W("Enamel",Craft.Fissure,"ff9838","fff8d8",2,.4f,skin:"e0d0a4"));
        Edge("book:Grunter",G("Enamel",Hem.Flame,"ff7820","fff0b8",.26f,.6f));
        // He goes and digs it up himself.
        Edge("book:Nutter",G("Fork",Hem.Flame,"b8ff40","fbffd8",.2f),G("Fiber",Hem.Motes,"a0f050","fbffe0",.16f,.4f,most:36));
        Go("book:Nutter",Rush(3,1.5f,.5f,-.8f));
        // A herd that ran past here once. You can see the grass through them.
        Edge("book:Oats",G("Flank|Head",Hem.Smoke,"48d0e8","f0ffff",.24f,.6f,grain:3.4f,soft:"3490a0",thick:.85f),G("Bristle",Hem.Flame,"60e0ff","ffffff",.26f,.8f));
        Go("book:Oats",Out(3,.5f,.34f,1.2f,.34f,.9f,forms:0));
        Work("book:Tusk",W("Spine",Craft.Fissure,"c058ff","fff0ff",2,.55f,way:SZ,skin:"d8c8b0"));
        Edge("book:Tusk",G("Spine|Barb",Hem.Flame,"b048ff","f8e8ff",.24f));

        // Carrion Kite. Bone beak, dry as a bell. It leaves a thread of the thing it ate.
        Work("kind:27:0",W("Upper|Lower|Shell",Craft.Fissure,"ffa040","fff4d0",2,.5f,skin:"8a6c30",second:"3c3c50"));
        Edge("kind:27:0",G("Upper|Shell",Hem.Flame,"ff8830","fff0c0",.2f));
        Edge("kind:27:1:Drain",G("Arm|Lost arm|Stem|Knob|Fork|Knuckle",Hem.Smoke,"50f0c0","f0fff8",.24f,.7f));
        // It gets up over them before it beats down.
        Work("kind:27:1:Gust",W("Flight feather",Craft.Stream,"ffb060","fff8e8",2,.35f,way:SZ,skin:"4a4650",second:"7a7478"));
        Edge("kind:27:1:Gust",G("Flight feather",Hem.Smoke,"c0b8a8","fffff4",.3f,.4f,.8f,3));
        Go("kind:27:1:Gust",Hover(2,.3f,1.3f,.3f,.3f,.3f,-12,1));
        Work("book:Croak",W("Bone|Hook",Craft.Fissure,"50c0ff","f8ffff",2,.6f,skin:"cbb078"));
        Edge("book:Croak",G("Hook|Bone",Hem.Frost,"58c8ff","ffffff",.24f));
        Go("book:Croak",Swoop(3,1f,2.2f,-1.6f,.5f));
        // The shadow goes and eats without the bird.
        Edge("book:Lark",G("Shadow|Primary",Hem.Smoke,"ffb040","fff4d0",.3f,.6f,grain:3.4f,soft:"1a1428",thick:.95f));
        Edge("book:Quaver",G("Vane",Hem.Smoke,"a0e8a0","ffffff",.24f,.5f,grain:3.6f,most:28));
        Go("book:Quaver",Hover(3,.4f,1.7f,.7f,.4f,-.5f,-14,0));
    }
}
