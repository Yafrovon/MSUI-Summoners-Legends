using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The last Sunscale Raptors, Swarm Gladiator, Tauren Shaman, Tempest, Thorn Lasher, Thorn Satyr, Thunder Lizard and the first Troll Magi.
public partial class Valley
{
    static void HallowNine()
    {
        Work("book:Szik",W("Darkening",Craft.Crystal,"d070ff","fcf0ff",1.8f,.26f,.03f,skin:"3c1c50"));
        Edge("book:Szik",G("Gold|Darkening",Hem.Flame,"c060ff","ffe8ff",.24f,.5f));
        Go("book:Szik",Stalk(3,2f,.36f,-.7f,.04f,.5f,1.02f,.38f)with{Forms=.4f});
        Edge("book:Tavo",G("Icy shank|Tarsus|Gold spur|Edge",Hem.Frost,"70dcff","ffffff",.2f,.5f));
        Edge("book:Zeka",G("Lateral talon",Hem.Smoke,"ff6048","ffe8d8",.24f,.5f));

        // Swarm Gladiator. The crowd is long dead. It still will not lose in front of them.
        Edge("kind:51:0",G("Hone|Knuckle",Hem.Flame,"ff6848","ffe8c8",.16f,.45f));
        Edge("kind:51:1:Rally",G("Laurel|Ribbon",Hem.Flame,"ff7038","fff0c0",.16f,.45f,most:36));
        Edge("kind:51:1:Rip",G("Edge|Tooth",Hem.Tide,"70e8f8","ffffff",.16f,.45f,most:36));
        Edge("book:Krixan",G("Lash",Hem.Smoke,"f04048","ffe0d8",.18f,.55f,most:36));
        Go("book:Krixan",Rush(3,1.4f,.7f,-.8f,.5f));
        Work("book:Qar'zul",W("Knuckle|Bracer",Craft.Fissure,"ffb040","fff0b8",2,.45f,skin:"7c1c20"));
        Edge("book:Qar'zul",G("Knuckle|Spur",Hem.Flame,"ff6028","ffe8b0",.24f,.5f));
        Edge("book:Tal'qir",G("Hook",Hem.Flame,"ffd060","fffff0",.22f,.5f));
        Edge("book:Vekris",G("Barb|Ivory",Hem.Tide,"70e8ff","ffffff",.16f,.45f));
        Edge("book:Xoth",G("Palm|Claw",Hem.Flame,"ffc848","fffbd8",.16f,.45f,most:30));

        // Tauren Shaman. The totems are not planted. They are asked, and they stand up.
        Work("catalog:Tauren Shaman:1:Stone Tip",W("Knap|Plate",Craft.Runes,"ffd058","fffbe0",2,.35f,.035f,skin:"443830"));
        Edge("catalog:Tauren Shaman:1:Stone Tip",G("Knap",Hem.Smoke,"ffd060","fffbe0",.24f,.5f));
        Go("catalog:Tauren Shaman:1:Stone Tip",Out(1,.34f,.02f,.34f,.28f,-.4f,Gait.Walk,1));
        Edge("catalog:Tauren Shaman:2:Bison Call",G("Muzzle|Horn",Hem.Smoke,"ff7838","ffecc8",.26f,.5f));
        Ground("book:Hokan",Hole("Foot|Shell",Mouth.Rend,"ff6040","ffe8c8","2c1418",Kerb.Stele,8,Poise.March,Order.Burst,"6c3024",Craft.Runes,9,1.6f,1,1.1f));
        Work("book:Hokan",W("Shell",Craft.Runes,"ff8840","fff0c0",1.6f,.3f,.035f,skin:"4c1c1c"),W("Membrane",Craft.Vines,"ff6848","ffe4d0",1.4f,.26f,.035f,skin:"9c5038"));
        Edge("book:Hokan",G("Rim$",Hem.Flame,"ff6030","ffe8b0",.24f,.4f));
        Work("book:Naya",W("Slab",Craft.Stream,"60e0f8","ffffff",1.5f,.28f,.035f,skin:"243c50"));
        Edge("book:Naya",G("Slab|Join",Hem.Tide,"58d8f8","ffffff",.24f,.4f));
        Ground("book:Oru",Hole("Collar|Fork|Hollow reed",Mouth.Cloud,"ffe078","ffffff","5c5040",Kerb.Feather,10,Poise.Float,Order.Spiral,"d8b868",Craft.Grain,9,1.7f,1,1f));
        Work("book:Oru",W("Hollow reed|Collar",Craft.Stream,"ffe080","ffffff",1.8f,.3f,.035f,way:SY,skin:"7c4420"));
        Edge("book:Oru",G("Teardrop|Tassel",Hem.Tide,"70c0e8","ffffff",.24f,.45f));
        Ground("book:Sela",Hole("Root",Mouth.Roots,"b080f0","f8f0ff","1c1420",Kerb.Mushroom,10,Poise.Lift,Order.Scatter,"6c4c84",Craft.Vines,10,1.2f,1,1.1f));
        Work("book:Sela",W("Root|Bough|Branch",Craft.Vines,"a878ff","f8f0ff",1.8f,.3f,.035f,way:SZ,skin:"38241c"),W("Bud",Craft.Vines,"98f078","fbfff0",2,.28f,.03f,skin:"2c6c28"));
        Edge("book:Sela",G("Nut",Hem.Flame,"c090ff","ffffff",.34f,.7f),G("Bud",Hem.Motes,"90e070","f8fff0",.2f,.4f));
        Ground("book:Tahu",Hole("Upright",Mouth.Rend,"90f0a8","f8fff8","20201c",Kerb.Stele,7,Poise.Bow,Order.Spiral,"4c5c44",Craft.Runes,8,1.8f,2,1f));
        Work("book:Tahu",W("Upright",Craft.Runes,"90f0a0","f8fff8",2,.35f,.035f,way:SZ,skin:"3c201c"));
        Edge("book:Tahu",G("Rim$",Hem.Smoke,"98f0b0","f8fff8",.24f,.4f),G("Quill|Feather",Hem.Motes,"a8f0b8","ffffff",.16f));

        // Tempest. It has no edges to begin with, so whatever it throws forgets its own.
        Edge("kind:78:0",G("Funnel|Belt|Cap",Hem.Smoke,"48acff","d2ecff",.26f,.55f));
        Go("kind:78:0",Out(1,.4f,.02f,.32f,.26f,.7f,forms:1));
        Edge("kind:78:1:Drain",G("Arm|Eye wall|Eye$",Hem.Smoke,"90c0f0","ffffff",.24f,.55f,most:36));
        Go("kind:78:1:Drain",Stalk(2,.9f,.4f,-1.1f,.04f,.44f,.6f,.42f));
        Edge("kind:78:1:Gust",G("Seed stem|Tuft|Puff",Hem.Motes,"d8f0d0","ffffff",.16f,.45f));
        Go("kind:78:1:Gust",Charge(2,.4f,.25f,-1.2f));
        Edge("kind:78:1:Hush",G("Wind blade",Hem.Smoke,"ffe8a0","ffffff",.2f,.5f,most:36));
        Go("kind:78:1:Hush",Out(2,.42f,.02f,.42f,.34f,.9f,forms:0));
        // Cinderwake is behind its own wave the whole way down.
        Go("book:Cinderwake",Out(3,.5f,.9f,1.6f,.34f,0,Gait.Run,0));
        Edge("book:Cloudburst",G("Charge",Hem.Static,"80e0ff","ffffff",.22f,.6f));
        Go("book:Cloudburst",Out(3,.46f,.02f,.6f,.36f,-1.1f,Gait.Run,0));
        Edge("book:Duskfall",G("Shadow|Rim",Hem.Smoke,"8850e0","f0dcff",.5f,.5f,grain:3f,thick:1f));
        Go("book:Duskfall",Hover(3,.4f,1f,.6f,.3f,1.1f,0,0)with{High=.5f});
        Work("book:Sunshower",W("Photosphere",Craft.Char,"ffc040","fffbd0",1.8f,.35f,.035f,skin:"c05c14"));
        Edge("book:Sunshower",G("Photosphere|Ray",Hem.Flame,"ff9828","fff4c0",.34f,.6f));
        Go("book:Sunshower",Hover(3,.42f,.9f,.6f,.3f,-1.1f,0,0)with{High=.5f});

        // Thorn Lasher. It goes back into the ground whenever it likes, because the ground is only more of it.
        var thicket=new Turf("",Mouth.Roots,"b0e048","fbffd8","24180f",Kerb.Thorn,11,Poise.Lift,Order.Scatter){Stuff="4c5c24",Craft=Craft.Vines};
        Edge("kind:82:0",G("Core|Drupe|Berry",Hem.Smoke,"a050e0","f4dcff",.22f,.5f));
        Go("kind:82:0",Out(1,.36f,.02f,.32f,.26f,.5f,forms:1));
        Work("kind:82:1:Blight",W("Rotten core|Bruise",Craft.Vines,"d0e848","ffffd8",1.8f,.35f,.035f,skin:"482040"));
        Edge("kind:82:1:Blight",G("Rotten core|Bruise|Wilted leaf",Hem.Smoke,"a8b838","f8ffc8",.28f,.5f));
        Go("kind:82:1:Blight",Burrow(2,1.7f,.08f,.68f,1.3f,thicket)with{Goal=Goal.Row});
        Edge("kind:82:1:Dazzle",G("Pollen|Petal",Hem.Motes,"ffe060","ffffe8",.24f,.5f));
        Go("kind:82:1:Dazzle",Out(2,.4f,.02f,.38f,.34f,.7f,forms:1));
        Work("kind:82:1:Strip",W("Cane",Craft.Vines,"80e8c0","f8fffa",2,.3f,.03f,way:SZ,skin:"203424"));
        Edge("kind:82:1:Strip",G("Hook",Hem.Tide,"70e8d0","ffffff",.14f,.4f));
        Go("kind:82:1:Strip",Stalk(2,2.2f,.36f,-.6f,.04f,.42f,.6f,.36f)with{Forms=.36f});
        Edge("book:Blossom",G("Petal blade|Cup",Hem.Bloom,"ffd858","fffff0",.24f,.5f),G("Drop",Hem.Tide,"ffb838","fffbd8",.24f));
        Go("book:Blossom",Out(3,.34f,.04f,.5f,.4f,-.8f,forms:1));
        Work("book:Briar",W("Heart|Point",Craft.Vines,"ff7848","ffe8c8",1.8f,.3f,.03f,skin:"5c1c18"));
        Edge("book:Briar",G("Heart|Tip",Hem.Flame,"ff6838","ffe8b8",.2f,.5f,most:30));
        Go("book:Briar",Leap(3,1.6f,.5f,1.9f,.12f,10,Goal.Row,.36f));
        Work("book:Hemlock",W("Pouch",Craft.Vines,"b0f048","fbffd8",1.8f,.35f,.035f,skin:"401838"));
        Edge("book:Hemlock",G("Pouch|Lip",Hem.Smoke,"a0d838","f4ffd0",.24f,.4f));
        Edge("book:Nettles",G("Hemp|Lashing",Hem.Tide,"60e8d0","f8ffff",.18f,.45f,most:36));
        Go("book:Nettles",Burrow(3,1.9f,.62f,1.18f,1.3f,thicket,1f,.4f,.5f));
        Work("book:Thistle",W("Leaf",Craft.Vines,"e8ff70","ffffe8",2,.24f,.03f,skin:"6c8428"));
        Edge("book:Thistle",G("Bud",Hem.Motes,"ff6080","ffe8f0",.16f,.5f),G("Bind",Hem.Smoke,"88b038","f0ffd0",.14f,.4f,most:30));
        Go("book:Thistle",Burrow(3,1.7f,.12f,.86f,1.3f,thicket,1.05f,.4f)with{Goal=Goal.Row});

        // Thorn Satyr. He dances over to do it. He would not miss the look on your face.
        Work("kind:20:0",W("Ram curl",Craft.Stream,"d078ff","fff4ff",2,.3f,.03f,skin:"c0b098"));
        Edge("kind:20:0",G("Ram curl",Hem.Smoke,"c060ff","fcecff",.24f,.5f));
        Go("kind:20:0",Out(1,.38f,.02f,.32f,.26f,-.6f,forms:1));
        Work("kind:20:1:Blight",W("Cane|Arch",Craft.Char,"ff5038","ffd8b0",2,.35f,.035f,way:SZ,skin:"1c100c"));
        Edge("kind:20:1:Blight",G("Hip|Husk",Hem.Smoke,"e04060","ffe0e8",.26f,.55f));
        Go("kind:20:1:Blight",Stalk(2,1.8f,.42f,1f,.04f,.44f,.62f,.36f)with{Goal=Goal.Row});
        Work("kind:20:1:Drain",W("Belly|Shoulder",Craft.Runes,"80f0a0","f8fff8",2,.35f,.035f,skin:"945c24"));
        Edge("kind:20:1:Drain",G("Belly|Shoulder",Hem.Smoke,"70e098","f4fff8",.26f,.45f));
        Go("kind:20:1:Drain",Rush(2,1.4f,.4f,.6f,.44f)with{Forms=.3f});
        Work("kind:20:1:Hush",W("Reed",Craft.Stream,"ffe068","ffffe8",2,.3f,.03f,way:SY,skin:"a87420"));
        Edge("kind:20:1:Hush",G("Reed",Hem.Smoke,"c8e058","ffffe0",.2f,.45f));
        Go("kind:20:1:Hush",Out(2,.44f,.02f,.44f,.36f,-1.1f,forms:0));
        Edge("kind:20:1:Strip",G("Spur",Hem.Tide,"60c8ff","ffffff",.12f,.4f));
        Edge("book:Ilthar",G("Petal|Core",Hem.Bloom,"ff90a8","fffaf0",.2f,.5f,most:36));
        Go("book:Ilthar",Leap(3,1.5f,.5f,1.4f,.24f,14,Goal.Row,.4f));
        Work("book:Nyras",W("Vine",Craft.Vines,"60c8f8","f8ffff",2,.28f,.03f,way:SZ,skin:"541c28"));
        Edge("book:Nyras",G("Spur|Hook",Hem.Tide,"60d0ff","ffffff",.14f,.4f,most:30));
        Go("book:Nyras",Stalk(3,1.3f,.44f,.9f,.04f,.6f,1.1f,.4f));
        Edge("book:Pheron",G("Seed|Filament",Hem.Motes,"d8f060","ffffe0",.14f,.5f,most:36));
        Go("book:Pheron",Out(3,.4f,.04f,.56f,.36f,.8f,forms:1));
        Work("book:Zathris",W("Flesh",Craft.Vines,"ff80c0","fff0f8",1.8f,.3f,.03f,skin:"7d1c72"));
        Edge("book:Zathris",G("Flesh",Hem.Smoke,"e04890","ffe4f0",.28f,.5f));
        Go("book:Zathris",Stalk(3,2f,.38f,-.7f,.04f,.5f,1.06f,.4f)with{Forms=.38f});
        Work("kind:20:2:Snare",W("Cane",Craft.Vines,"ff7850","ffe8d0",1.8f,.24f,.03f,way:SY,skin:"1c3820"));
        Edge("kind:20:2:Snare",G("Rose petal",Hem.Flame,"ff5058","ffe0d8",.14f,.45f,most:36));
        Go("kind:20:2:Snare",Leap(3,1.8f,.7f,1.6f,.1f,16,Goal.Row,.38f));

        // Thunder Lizard. The air around it is already most of the way to being lightning.
        Edge("kind:56:0",G("Leader|Bridge",Hem.Static,"80e8ff","ffffff",.2f,.6f));
        Go("kind:56:0",Backs(Out(1,.22f,.02f,.34f,.28f,.4f,Gait.Walk,1)));
        Work("kind:56:1:Bash",W("Thunderhead",Craft.Storm,"70d8ff","ffffff",2,.45f,.035f,skin:"3c3858"));
        Edge("kind:56:1:Bash",G("Thunderhead|Rim",Hem.Static,"80e0ff","ffffff",.24f,.6f));
        Edge("kind:56:1:Brand",G("Leader|Charge",Hem.Static,"80e8ff","ffffff",.2f,.6f,most:36));
        Go("kind:56:1:Brand",Backs(Out(2,.26f,.04f,.42f,.36f,-.6f,Gait.Walk,1)));
        Edge("kind:56:1:Gust",G("Rim",Hem.Static,"ffe880","ffffff",.2f,.5f));
        Go("kind:56:1:Gust",Backs(Out(2,.24f,.04f,.4f,.36f,.6f,Gait.Walk,1)));
        Edge("kind:56:1:Volley",G("Conductor|Needle",Hem.Static,"b888ff","ffffff",.18f,.5f,most:36));
        Go("kind:56:1:Volley",Backs(Out(2,.28f,.02f,.38f,.36f,-.7f,Gait.Walk,1)));
        Go("book:Banto",Backs(Out(3,.3f,.04f,.6f,.36f,.7f,Gait.Walk,1)));
        Edge("book:Drumm",G("Current",Hem.Static,"ffd850","ffffff",.18f,.5f));
        // Gorum strikes the first of them with its own horns, and lets the bolt find the rest.
        Go("book:Gorum",Backs(Out(3,.32f,.04f,.62f,.36f,-.5f,Gait.Run,1)));
        Edge("book:Kovu",G("Bead",Hem.Static,"80e8ff","ffffff",.16f,.55f,most:36));
        Work("book:Unka",W("Graphite",Craft.Traces,"80e8ff","ffffff",2.4f,.4f,.035f,way:SZ,skin:"14181f"));
        Edge("book:Unka",G("Ball",Hem.Static,"90ecff","ffffff",.3f,.7f));
        Go("book:Unka",Backs(Out(3,.34f,.04f,.7f,.36f,-.7f,Gait.Walk,0)));

        // Troll Magi. The spirits come cheap. It is getting them to leave that costs.
        Work("basic:Hex",W("Head",Craft.Runes,"c8ff48","fbffd8",2.2f,.4f,.035f,skin:"5c1820"));
        Edge("basic:Hex",G("Head|Topknot",Hem.Smoke,"a0e038","f8ffc8",.26f,.55f));
        Go("basic:Hex",Out(1,.36f,.02f,.32f,.26f,.5f,forms:1));
        Work("kind:2:1:Blight",W("Ball|Belly",Craft.Scales,"70ffb8","f8fffa",2,.35f,.035f,skin:"2c6c38"));
        Edge("kind:2:1:Blight",G("Ball",Hem.Smoke,"60f090","f0fff4",.3f,.5f));
        Go("kind:2:1:Blight",Out(2,.36f,.02f,.38f,.36f,-.7f,forms:1));
        Work("kind:2:1:Brand",W("Body|Head|Arm",Craft.Weave,"ffb848","fffbd8",2.2f,.26f,.03f,skin:"6c5030"));
        Edge("kind:2:1:Brand",G("Body|Head|Pin",Hem.Smoke,"ffb040","fff4d0",.24f,.45f));
        Go("kind:2:1:Brand",Out(2,.3f,.02f,.4f,.4f,-1.1f,forms:0));
    }
}
