using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Feral Worgen, Flame Channeler, Flamewalker, Forest Bear, Frost Wyrm, Frostsaber, Goblin Shredder, Grove Hippogryph and the first Hatchling.
public partial class Valley
{
    static void HallowFour()
    {
        // A wolf's head with nothing behind it. It is made of the dark it hunts in.
        Work("kind:12:1:Drain",W("Skull|Snout|Chin",Craft.Stream,"80ff70","f8fff0",1.8f,.25f,.035f,skin:"141c1c",second:"0c1218"));
        Edge("kind:12:1:Drain",G("Skull|Snout|Chin|Ear",Hem.Smoke,"58c860","e8ffe0",.36f,.55f,grain:3.2f),G("Slit",Hem.Flame,"f0ff60","ffffff",.12f));
        Go("kind:12:1:Drain",Stalk(2,1.5f,.3f,.7f,.04f,.4f,.66f,.36f)with{Forms=.3f});
        Work("kind:12:1:Howl",W("Front|Tail",Craft.Weave,"ff7040","ffe8c8",2.4f,.25f,.03f,skin:"341422"));
        Edge("kind:12:1:Howl",G("Front|Tail|Back",Hem.Smoke,"c83c30","ffd0b8",.3f,.45f,grain:3.4f));
        Edge("kind:12:1:Rip",G("Tooth",Hem.Tide,"60c8ff","f8ffff",.18f,.45f),G("Kelp",Hem.Tide,"80f0a0","f4fff4",.14f));
        Work("book:Merrick",W("Trench",Craft.Stream,"70ff80","f8fff0",2,.35f,skin:"181828"));
        Edge("book:Merrick",G("Fang|Hook",Hem.Smoke,"80e070","f4ffe8",.18f,.5f));
        Edge("book:Silas",G("Tendon",Hem.Static,"c060ff","fbf0ff",.2f,.7f),G("Bone",Hem.Smoke,"9858e0","f0e0ff",.18f,.4f));
        // One paw, as big as the memory of it. Moonlight where the flesh should be.
        Work("kind:12",W("Pad|Digit",Craft.Stars,"70c8ff","ffffff",2,.35f,skin:"1c2038",second:"2c3454"));
        Edge("kind:12",G("Pad|Digit",Hem.Smoke,"4890e0","e8f4ff",.34f,.5f,grain:3.4f),G("Flesh",Hem.Bloom,"70d0ff","ffffff",.26f,.6f),G("Talon",Hem.Bloom,"c8ecff","ffffff",.1f));
        Edge("kind:12:2:Ambush",G("Timber",Hem.Flame,"ff6820","ffe0a0",.2f,.35f),G("Nail",Hem.Bloom,"ffb050","fff4d0",.08f));
        Work("kind:12:2:Ambush",W("Timber|Brace",Craft.Char,"ff6820","ffe0a0",1.8f,.3f,.035f,way:SZ,skin:"4c2418"));
        // The well is where the moon goes. It keeps the light and gives back a little.
        Ground("kind:12:2:DrainLife",Hole("Marble",Mouth.Well,"90d8ff","ffffff","182440",Kerb.Cobble,12,stuff:"7888a8",craft:Craft.Runes,join:1.2f,most:1,least:1.2f));
        Work("kind:12:2:DrainLife",W("Marble",Craft.Runes,"90d8ff","ffffff",2,.3f,.03f,skin:"506084"));
        Edge("kind:12:2:DrainLife",G("Seal",Hem.Bloom,"c8ecff","ffffff",.44f,.7f),G("Rim",Hem.Flame,"ffd060","ffffe0",.16f,.4f));
        Go("kind:12:2:DrainLife",Leap(3,1.6f,.9f,1.2f,.1f,14,Goal.Row,.34f));

        // Flame Channeler. Bronze instruments, kept white hot by the same hands for a thousand years.
        Work("kind:77:0",W("Bronze",Craft.Runes,"ffa838","fff8d8",2.4f,.5f,skin:"8c4818"));
        Edge("kind:77:0",G("Bronze",Hem.Flame,"ff8828","fff0b8",.2f,.5f),G("Spring half",Hem.Static,"ffd060","ffffff",.16f));
        Go("kind:77:0",Out(1,.36f,.02f,.32f,.26f,-.4f,forms:1));
        Edge("kind:77:1:Brand",G("Circle",Hem.Flame,"ff5010","ffe090",.24f,.7f),G("Pitch",Hem.Flame,"ffb030","fffbd0",.24f,.7f));
        Go("kind:77:1:Brand",Stalk(2,1.5f,.34f,.5f,.04f,.36f,.7f)with{Forms=.34f});
        Edge("kind:77:1:Nova",G("Head",Hem.Flame,"ff5818","ffe8a0",.3f,.8f),G("Splint",Hem.Bloom,"ffc850","fffbe0",.12f));
        Go("kind:77:1:Nova",Out(2,.4f,.02f,.32f,.32f,.6f,forms:1));
        Edge("kind:77:1:Strip",G("Paper",Hem.Flame,"ff8828","fff0b8",.2f,.6f),G("Script",Hem.Flame,"ffb030","fffbd0",.14f));
        Go("kind:77:1:Strip",Out(2,.44f,.02f,.4f,.34f,-.6f,forms:0));
        Work("kind:77:1:Volley",W("Leaf",Craft.Char,"ff7020","ffe8a0",2.2f,.6f,way:SZ,skin:"2c1c2c"));
        Edge("kind:77:1:Volley",G("Leaf",Hem.Flame,"ff6818","ffe8a0",.24f,.5f));
        Go("kind:77:1:Volley",Out(2,.36f,.02f,.3f,.34f,.8f,forms:1));
        Edge("book:Auron",G("Needle",Hem.Flame,"fff0b0","ffffff",.3f,.8f),G("Faceted ward",Hem.Frost,"70d8ff","ffffff",.18f,.4f));
        Go("book:Auron",Out(3,.4f,.02f,.42f,.34f,.7f,forms:1));
        Edge("book:Ithrys",G("Floss",Hem.Flame,"70e0ff","ffffff",.12f,.5f),G("Bead",Hem.Flame,"50c8ff","f8ffff",.3f,.6f));
        Go("book:Ithrys",Out(3,.4f,.04f,.7f,.34f,0,forms:0));
        Edge("book:Razhel",G("Ray",Hem.Flame,"ff9838","fff4c8",.26f,.8f,most:32));
        Go("book:Razhel",Out(3,.42f,.04f,.62f,.4f,-.5f,forms:1));
        Go("book:Syrion",Out(3,.34f,.02f,.4f,.4f,0,forms:1));
        Edge("book:Vezara",G("Quicksilver",Hem.Smoke,"c058ff","fbf0ff",.22f,.6f,most:30));

        // Flamewalker. Black glass over something that never set.
        Work("kind:91:0",W("Obsidian lid",Craft.Char,"ff5818","ffe078",2,.5f,skin:"20141c"),W("Iris",Craft.Stream,"ffb030","fffbd0",3,.6f,skin:"c87820"));
        Edge("kind:91:0",G("Obsidian lid",Hem.Flame,"ff5010","ffd870",.24f,.4f),G("Glare",Hem.Flame,"ffd060","ffffe8",.2f,.8f));
        Go("kind:91:0",Out(1,.38f,.02f,.32f,.26f,.4f,forms:1));
        Ground("kind:91:1:Nova",Hole("Crust|Ice",Mouth.Burn,"ff5010","ffe078","1c1018",Kerb.Slab,11,Poise.Lift,Order.Burst,"30202a",Craft.Char,10,.95f,1,1.2f));
        Work("kind:91:1:Nova",W("Crust",Craft.Char,"ff5010","ffe078",1.8f,.5f,.04f,skin:"24161e",second:"361e20"),W("Ice",Craft.Crystal,"80dcff","ffffff",1.8f,.35f,.035f,skin:"386890"));
        Edge("kind:91:1:Nova",G("Crust",Hem.Flame,"ff5818","ffd878",.28f,.4f),G("Ice",Hem.Frost,"90e4ff","ffffff",.28f,.5f));
        Go("kind:91:1:Nova",Out(2,.3f,.02f,.32f,.36f,-1.2f,forms:1));
        Work("kind:91:1:Plague",W("Crag",Craft.Fissure,"e8f040","ffffd8",2,.5f,gap:.03f,skin:"2a2020",second:"403424"),W("Deposit",Craft.Comb,"f8ff60","ffffe8",2.4f,.4f,skin:"b0a428"));
        Edge("kind:91:1:Plague",G("Deposit|Sulfur",Hem.Smoke,"e0f038","ffffd0",.34f,.6f,grain:3.4f));
        Go("kind:91:1:Plague",Out(2,.3f,.02f,.4f,.36f,1f,forms:0));
        Work("kind:91:1:Strip",W("Kiln clay|Tongs",Craft.Char,"ff7828","ffe8a0",1.8f,.35f,.035f,skin:"6a3020"));
        Edge("kind:91:1:Strip",G("Melt|Trickle|Molten iron",Hem.Flame,"ff9828","fff4b8",.24f,.7f));
        Go("kind:91:1:Strip",Out(2,.44f,.02f,.32f,.36f,.6f,forms:1));
        // He rides the lava he lays.
        Edge("book:Kharzul",G("Lava",Hem.Flame,"ff5010","ffd860",.32f,.6f));
        Work("book:Kharzul",W("Uplift",Craft.Char,"ff5818","ffe078",1.8f,.4f,.035f,skin:"24181c"));
        Go("book:Kharzul",Rush(3,1.9f,.5f,1.6f,.3f)with{Goal=Goal.Foe});
        Edge("book:Morvax",G("Tank",Hem.Tide,"58d8f0","f8ffff",.24f,.4f),G("Coal",Hem.Flame,"ff6020","ffe8a0",.3f,.6f));
        Go("book:Morvax",Out(3,.36f,.02f,.4f,.36f,0,forms:1));
        Edge("book:Ormaz",G("Braided wick",Hem.Flame,"ffb838","fffbd0",.16f,.5f,most:40),G("Primed",Hem.Smoke,"c84068","ffd8e0",.3f,.6f));
        Go("book:Ormaz",Stalk(3,1.7f,.12f,.2f,.5f,.8f,1.22f,.4f));
        Edge("book:Valthok",G("Inverted flame",Hem.Flame,"e050c0","ffe8fc",.36f,.6f,grain:4,soft:"70286c",thick:.85f));
        Edge("book:Zarek",G("Char",Hem.Flame,"ff7828","fff0b8",.12f,.6f,most:30));
        Go("book:Zarek",Out(3,.4f,.1f,.6f,.4f,0,forms:0));

        // Forest Bear. Timber, river stone and honey. The magic comes up through it like sap.
        Work("kind:7:0",W("Bark",Craft.Grain,"ffb038","fff4c8",2,.4f,way:SZ,skin:"5c3420"));
        Edge("kind:7:0",G("Sap line",Hem.Flame,"ffb028","fff8c8",.18f,.6f));
        Work("kind:7:1:Bash",W("Slate",Craft.Runes,"c0ff50","fbffe0",1.8f,.4f,.035f,skin:"20242c"));
        Edge("kind:7:1:Bash",G("Bright lip|Vein",Hem.Smoke,"b0f048","f8ffd8",.18f,.4f));
        Work("kind:7:1:Guard",W("Hoop|Bough",Craft.Vines,"80ff70","f8fff0",2,.3f,.03f,skin:"4c2c1c"));
        Edge("kind:7:1:Guard",G("Hoop",Hem.Motes,"ff5030","fffbe0",.24f,.4f));
        Edge("kind:7:1:Roar",G("Pad",Hem.Flame,"ffc038","fffbd0",.2f,.5f),G("Tuft",Hem.Motes,"ffb038","fff4d0",.14f));
        // The river, in the shape of the paw it has known longest.
        Work("book:Barley",W("Water worn",Craft.Stream,"60d8ff","ffffff",1.8f,.4f,.035f,skin:"30506c",second:"1c3450"));
        Edge("book:Barley",G("Water worn",Hem.Tide,"50c8ff","f8ffff",.28f,.5f),G("Claw",Hem.Bloom,"c0f0ff","ffffff",.12f));
        // She is mostly warmth. You could put a hand into the fur and not find the end of it.
        Edge("book:Mellor",G("Pelt",Hem.Smoke,"ffa850","fff0d0",.3f,.5f,grain:3.4f,soft:"8c4c28",thick:.9f),G("Head|Paw",Hem.Smoke,"ffa850","fff0d0",.26f,.4f,grain:3.4f),G("Fringe",Hem.Motes,"ffd880","fffbe8",.18f),G("Braid",Hem.Bloom,"ffc850","fffbe0",.1f));
        Work("book:Mellor",W("Paw",Craft.Weave,"ffc060","fff4d8",2.4f,.25f,.03f,way:SZ,skin:"6c3820"));
        Edge("book:Orso",G("Blood",Hem.Smoke,"e02838","ffc0b0",.16f,.5f,most:30),G("Wake",Hem.Smoke,"b01830","ffa8a0",.18f,.5f,most:26));
        // Snow has no skin. The den is a drift that decided to stand.
        Ground("book:Ursa",Hole("Blue snow|Powder",Mouth.Frost,"90d8ff","ffffff","283c5c",Kerb.Puff,14,Poise.Float,Order.Spiral,"c8dcf0",Craft.Frost,12,1.4f,2,1f));
        Edge("book:Ursa",G("Blue snow|Powder",Hem.Frost,"c0e8ff","ffffff",.34f,.6f,grain:4,most:60,soft:"a0bcdc",thick:.85f),G("Crescent",Hem.Bloom,"fff0c0","ffffff",.24f));
        Work("book:Ursa",W("Icicle",Craft.Crystal,"90e0ff","ffffff",2,.4f,skin:"8cc0e0"));
        Work("kind:7",W("Trunk",Craft.Grain,"ffa030","fff0c0",2,.4f,way:SZ,skin:"5c3018"));
        Edge("kind:7",G("Heart split",Hem.Flame,"ffa828","fff8c8",.26f,.6f),G("Boughs",Hem.Motes,"70e868","f4ffe8",.24f,.35f));

        // Frost Wyrm. It goes up, and winter comes down.
        Edge("catalog:Frost Wyrm:2:Pale Breath",G("Broken frost",Hem.Frost,"90e4ff","ffffff",.24f,.6f),G("Sleet",Hem.Frost,"a0e8ff","ffffff",.14f,.6f,most:30));
        Go("catalog:Frost Wyrm:2:Pale Breath",Hover(2,.24f,1.7f,.4f,.3f,-.3f,-14,1)with{High=1.5f});
        Go("book:Rime",Hover(3,.28f,1.9f,.5f,.4f,.3f,-14,1)with{High=1.2f});
        Edge("book:Rime",G("Blue shelf|Snow cap",Hem.Frost,"90e4ff","ffffff",.24f,.5f));
        Go("book:Tharn",Hover(3,.28f,1.8f,.5f,.3f,-.5f,-14,1)with{High=1.4f});
        Edge("book:Tharn",G("Ice|Bolt|Icicle|Spoke",Hem.Frost,"70c8ff","ffffff",.24f,.5f));

        // Frostsaber. She leaves the cold standing where she was.
        Edge("kind:86:0",G("Fang|Tooth",Hem.Frost,"80d0ff","ffffff",.18f,.5f));
        Edge("kind:86:1:Pounce",G("Mound|Bank",Hem.Frost,"c0e8ff","ffffff",.28f,.6f,grain:4,soft:"b8d4ec",thick:.86f));
        Ground("kind:86:1:Pounce",Hole("Mound",Mouth.Frost,"90d8ff","ffffff","283c5c",Kerb.Puff,8,Poise.Float,Order.Burst,"d0e4f4",Craft.Frost,10,1.4f,1,.7f));
        Work("kind:86:1:Rip",W("Sabre",Craft.Crystal,"80f0ff","ffffff",2,.4f,skin:"58a8c0"));
        Edge("kind:86:1:Rip",G("Sabre",Hem.Frost,"80ecff","ffffff",.22f,.55f),G("Snow heap",Hem.Frost,"a0b8e0","ffffff",.24f,.6f,soft:"8094b2",thick:.8f));
        Work("book:Aluna",W("Ivory",Craft.Frost,"c8f0ff","ffffff",2.4f,.4f,skin:"88a4bc"));
        Edge("book:Aluna",G("Ivory",Hem.Frost,"b0e8ff","ffffff",.28f,.5f));
        Go("book:Aluna",Leap(3,1.4f,.9f,1.1f,.12f));
        Edge("book:Kaori",G("Pick",Hem.Flame,"ff4830","ffd8a8",.22f,.5f),G("Cut",Hem.Flame,"ff3828","ffd0a0",.12f,.6f,most:36));
        Ground("book:Vasha",Hole("Ice rib|Knife|Fractured spur",Mouth.Frost,"a878ff","faf4ff","18102c",Kerb.Icicle,12,Poise.Lift,Order.Burst,"6858a0",Craft.Crystal,9,1.2f,2,.9f));
        Work("book:Vasha",W("Ice rib|Knife",Craft.Crystal,"b088ff","ffffff",1.8f,.35f,.035f,way:SZ,skin:"483470",second:"6c58a0"));
        Edge("book:Vasha",G("Ice rib|Fractured spur",Hem.Smoke,"8858e0","f0e4ff",.28f,.45f),G("Night",Hem.Smoke,"6838c8","dcc8ff",.2f,.5f,most:36));
        Go("book:Vasha",Rush(3,1.6f,.85f,-1.2f,.36f));
        Work("kind:86",W("Floe|Ice|Raft",Craft.Crystal,"80dcff","ffffff",1.8f,.35f,.035f,skin:"5088b0"));
        Edge("kind:86",G("Floe|Ice",Hem.Frost,"98e4ff","ffffff",.26f,.5f,most:30));

        // Goblin Shredder. A machine that somebody has very definitely cursed.
        Work("catalog:Goblin Shredder:2:Rotor Rush",W("Swept blade",Craft.Traces,"ffa030","fff4c8",2,.5f,skin:"904c18"));
        Edge("catalog:Goblin Shredder:2:Rotor Rush",G("Bevel",Hem.Flame,"ff9828","fff4c0",.22f,.6f),G("Drive socket",Hem.Static,"ffc050","ffffff",.2f,.8f));
        Go("catalog:Goblin Shredder:2:Rotor Rush",Stalk(2,2f,.24f,-.2f,.02f,.34f,.6f,.34f)with{Forms=.24f});
        Work("catalog:Goblin Shredder:2:Strip Rivets",W("Piston sleeve",Craft.Traces,"60d0ff","ffffff",2,.45f,way:SZ,skin:"242030"));
        Edge("catalog:Goblin Shredder:2:Strip Rivets",G("Talon",Hem.Static,"70d8ff","ffffff",.24f,.6f),G("Ward shard",Hem.Static,"80f8ff","ffffff",.16f,.8f));
        Go("catalog:Goblin Shredder:2:Strip Rivets",Out(2,.34f,.02f,.32f,.34f,0,forms:1));

        // Grove Hippogryph. Feathers that are half light, and wood that is still growing.
        Edge("kind:62:0",G("Vane|Loose barb",Hem.Flame,"60f0a8","f8fff8",.22f,.6f));
        Go("kind:62:0",Hover(1,.34f,1.2f,.34f,.2f,-.4f,-10,1)with{High=1f});
        Ground("kind:62:1:Embolden",Hole("Neck|Skull",Mouth.Roots,"ffc848","fffbe0","2c1c14",Kerb.Root,10,Poise.Lift,Order.Burst,"8c5434",Craft.Grain,8,1.2f,1,1.2f));
        Work("kind:62:1:Embolden",W("Neck|Skull",Craft.Grain,"ffb840","fff8d8",1.8f,.35f,.035f,way:SZ,skin:"743824",second:"542818"));
        Edge("kind:62:1:Embolden",G("Crest",Hem.Flame,"b070ff","fbf4ff",.28f,.6f),G("Skull",Hem.Motes,"ffc850","fffbe0",.22f,.3f));
        Work("kind:62:1:Mend",W("Coil",Craft.Vines,"b0ff80","fbfff0",2,.3f,.03f,skin:"5c4424"));
        Edge("kind:62:1:Mend",G("Coil",Hem.Motes,"c8ff80","fbfff0",.24f,.4f));
        Edge("kind:62:1:Pulse",G("Feather",Hem.Flame,"60ffb0","fafff8",.24f,.6f));
        Edge("book:Aster",G("Braid",Hem.Motes,"80f8a0","f8fff4",.16f,.35f,most:40));
        Edge("book:Isarn",G("Wind rib",Hem.Tide,"50e0e0","f8ffff",.2f,.5f,most:30));
        Edge("kind:62",G("Hoop|Cord",Hem.Motes,"ffc868","fffbe8",.22f,.45f),G("Quill",Hem.Flame,"ffb850","fff8d8",.2f));
        Edge("kind:62:2:Haven",G("Spine",Hem.Bloom,"fff0a0","ffffff",.12f,.5f),G("Pin",Hem.Flame,"58f0a8","f8fff8",.16f,.5f,most:36));
        Work("kind:62:2:Revive",W("Post|Plinth|Capital",Craft.Runes,"d088ff","fff8ff",2,.35f,.035f,way:SZ,skin:"645e58"));
        Edge("kind:62:2:Revive",G("Quill|Gilt barb",Hem.Flame,"ffc040","fffbd8",.26f,.6f));

        Edge("kind:74:0",G("Wing spar|Horn",Hem.Flame,"ff8030","fff0b8",.16f));
    }
}
