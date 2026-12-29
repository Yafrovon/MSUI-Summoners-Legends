using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The last Troll Magi, Tunnel Worm, Veil Dancer, Wandering Shade, Wind Spirit and Winged Battleguard.
public partial class Valley
{
    static void HallowTen()
    {
        Work("kind:2:1:Strip",W("Plank",Craft.Grain,"78f0b0","f8fff8",2,.35f,.035f,way:SZ,skin:"7c6030"));
        Edge("kind:2:1:Strip",G("Tusk blade|Tusk hook",Hem.Flame,"ffb848","fffbd8",.2f,.5f));
        Go("kind:2:1:Strip",Stalk(2,2.2f,.42f,.7f,.04f,.42f,.66f,.34f)with{Forms=.4f});
        Work("rule:Plague",W("Belly|Girdle",Craft.Runes,"a8f040","fbffd0",1.8f,.35f,.035f,skin:"16161c"));
        Edge("rule:Plague",G("Brew",Hem.Smoke,"90e838","f8ffc8",.3f,.6f));
        Go("rule:Plague",Out(2,.56f,.02f,.42f,.38f,-.5f,forms:0));
        Edge("book:Volani",G("Tusk|Eye|Paint",Hem.Smoke,"58f0c8","ffffff",.24f,.5f));
        Go("book:Volani",Stalk(3,1.6f,.38f,-.7f,.04f,.6f,1.04f,.44f)with{Forms=.38f});
        Edge("book:Zanjal",G("Chant",Hem.Smoke,"ffe8b8","ffffff",.16f,.45f,most:36));
        Go("book:Zanjal",Out(3,.32f,.04f,.5f,.4f,-.6f,forms:1));
        // The sun goes behind the mask. The mask has been waiting for that.
        Work("kind:2",W("Plank|Brow",Craft.Runes,"ff7030","ffe8b0",1.8f,.3f,.035f,skin:"38201a"));
        Edge("kind:2",G("Black sun",Hem.Flame,"ff8828","fff0b8",.42f,.6f));
        Go("kind:2",Out(3,.26f,.04f,.6f,.4f,-1.6f,Gait.Walk,0));
        Work("kind:2:2:DrainLife",W("Leg|Bowl",Craft.Vines,"ff5860","ffe4e0",1.8f,.35f,.035f,way:SZ,skin:"2c1814"));
        Edge("kind:2:2:DrainLife",G("Cord",Hem.Smoke,"e03848","ffd8d8",.2f,.5f));
        Go("kind:2:2:DrainLife",Out(3,.3f,.04f,.6f,.44f,-1f,Gait.Walk,0));
        Work("kind:2:2:Snare",W("Stake",Craft.Runes,"d078ff","fcf0ff",2,.3f,.03f,way:SZ,skin:"481c30"));
        Edge("kind:2:2:Snare",G("Stake",Hem.Smoke,"a858f0","f8e8ff",.18f,.4f,most:24));
        Go("kind:2:2:Snare",Stalk(3,2f,.4f,-1f,.04f,.6f,1.08f,.4f)with{Goal=Goal.Row});

        // Tunnel Worm. The road it takes is the one nobody else can use.
        var bore=new Turf("",Mouth.Sand,"ffb050","fff4d0","301c14",Kerb.Cobble,12,Poise.Lift,Order.Burst){Stuff="6c4834",Craft=Craft.Scales};
        Edge("kind:60:0",G("Gum",Hem.Smoke,"c84848","ffe0d0",.24f,.4f));
        Ground("kind:60:1:Bash",Hole("Bronze dome",Mouth.Sand,"58d8f0","f4ffff","2c1c14",Kerb.Cobble,11,Poise.Lift,Order.Burst,"5c4030",Craft.Scales,10,1.15f,1,1.4f));
        Work("kind:60:1:Bash",W("Bronze dome",Craft.Scales,"60e0f8","ffffff",1.8f,.35f,.035f,skin:"1c3c54"));
        Edge("kind:60:1:Bash",G("Tusk|Brow",Hem.Smoke,"58d0f0","f4ffff",.2f,.4f));
        Edge("kind:60:1:Mark",G("Spine|Glint",Hem.Flame,"ffd050","fffbe0",.22f,.45f));
        Go("kind:60:1:Mark",Burrow(2,2.5f,.06f,.68f,1.5f,bore,1f)with{Goal=Goal.Row});
        Work("rule:Dig",W("Ridge",Craft.Fissure,"c068ff","f8e4ff",2,.45f,skin:"4c3028"));
        Edge("rule:Dig",G("Ridge",Hem.Smoke,"a050e0","f4dcff",.18f,.4f));
        Go("rule:Dig",Burrow(2,1.7f,.04f,.7f,1.6f,bore,1.1f)with{Goal=Goal.Row});
        Ground("book:Corkscrew",Hole("Scale",Mouth.Sand,"ffe070","fffbe8","301c14",Kerb.Fang,13,Poise.Lift,Order.Unzip,"d8c8a0",Craft.Grain,14,2.1f,1,1.3f));
        Work("book:Corkscrew",W("Scale",Craft.Scales,"ffc850","fffbe0",2,.3f,.03f,skin:"4c2c24"));
        Edge("book:Corkscrew",G("Fang",Hem.Flame,"ffe068","fffff0",.12f,.35f,most:28));
        Go("book:Gullet",Out(3,.24f,.04f,.52f,.4f,-1.1f,forms:0));
        Ground("book:Jib",Hole("Beam",Mouth.Roots,"90e860","f8ffe8","24180f",Kerb.Splinter,11,Poise.Bow,Order.Burst,"5c3820",Craft.Grain,8,1.4f,2,1.1f));
        Work("book:Jib",W("Beam",Craft.Vines,"98f068","fbffe8",1.8f,.4f,.035f,way:SZ,skin:"3c2014"));
        Edge("book:Jib",G("Fray|Splinter",Hem.Motes,"a8f070","fbffe8",.16f,.4f));
        Go("book:Jib",Burrow(3,2.6f,.1f,1.02f,1.6f,bore,1.05f,.4f)with{Goal=Goal.Row});
        Work("book:Molar",W("Shale",Craft.Fissure,"a058ff","f4e0ff",2,.4f,skin:"24202c"));
        Edge("book:Molar",G("Shale",Hem.Smoke,"8040d8","ecd8ff",.18f,.4f,most:32));
        // It is the same worm. It was only ever as small as the part you could see.
        Ground("kind:60",Hole("Mound|Segment",Mouth.Rend,"ff6030","ffe0a0","24140f",Kerb.Slab,12,Poise.Lift,Order.Burst,"4c2c24",Craft.Fissure,11,1.2f,1,1.5f));
        Work("kind:60",W("Carapace|Head|Segment",Craft.Scales,"ff7038","ffe8b8",1.8f,.35f,.035f,skin:"4c1418",second:"1c161c"));
        Edge("kind:60",G("Segment|Head|Mandible",Hem.Smoke,"e05838","ffe0c8",.28f,.4f));
        Go("kind:60",Burrow(3,2.8f,.04f,1.2f,1.8f,bore,1.15f,.4f,-1f));

        // Veil Dancer. Nobody has ever seen her cross the room. They remember the cloth.
        Edge("kind:66:0",G("Pleat",Hem.Smoke,"e050d0","ffe8fc",.18f,.4f,most:36));
        Go("kind:66:0",Out(1,.38f,.02f,.32f,.26f,.6f,forms:1));
        Edge("kind:66:1:Hush",G("Band",Hem.Smoke,"d058c8","ffe8fc",.24f,.45f));
        Go("kind:66:1:Hush",Leap(2,1.7f,.5f,1.4f,.2f,12,Goal.Row,.36f));
        Edge("kind:66:1:Strip",G("Cheek|Brow",Hem.Smoke,"ff8898","fff4f0",.24f,.45f));
        Work("kind:66:1:Strip",W("Cheek",Craft.Vines,"ff6880","fff0f0",1.8f,.24f,.03f,skin:"b8a890"));
        Go("kind:66:1:Strip",Stalk(2,2f,.38f,-.8f,.04f,.44f,.62f,.42f)with{Forms=.38f});
        Work("kind:66:1:Web",W("Pleat",Craft.Stars,"78e0ff","ffffff",2,.35f,.035f,skin:"181848"));
        Edge("kind:66:1:Web",G("Pleat",Hem.Smoke,"6070e0","e8f0ff",.24f,.4f,most:28));
        Go("kind:66:1:Web",Out(2,.46f,.02f,.44f,.36f,1f,forms:0));
        Edge("book:Estelle",G("Sun|Ray",Hem.Flame,"ffd050","fffff0",.26f,.6f),G("Velvet",Hem.Smoke,"d02848","ffd8e0",.2f,.35f,most:30));
        Go("book:Estelle",Stalk(3,2f,.4f,.9f,.04f,.62f,1.1f,.4f));
        Edge("book:Lilika",G("Pleat",Hem.Smoke,"60e0a0","f4fff8",.14f,.4f,most:36));
        Go("book:Lilika",Out(3,.36f,.04f,.5f,.4f,-.8f,forms:1));
        Edge("book:Merise",G("Toe|Heel",Hem.Frost,"80e8ff","ffffff",.16f,.45f,most:36));
        Go("book:Merise",Stalk(3,1.7f,.34f,1.2f,.3f,.86f,1.12f,.42f)with{Goal=Goal.Row});
        Edge("book:Sathia",G("Pearl|Seal",Hem.Flame,"ffd068","fffff0",.26f,.6f));
        Go("book:Sathia",Stalk(3,1.5f,.32f,-.7f,.04f,.5f,1.04f,.42f)with{Forms=.32f});
        Edge("book:Vesper",G("Print",Hem.Smoke,"b070f0","f8e8ff",.22f,.5f));

        // Wandering Shade. Most of a door is the dark on the other side of it.
        var shade=new Turf("",Mouth.Ink,"a868f0","f4e4ff","08060f",Kerb.Claw,9,Poise.Bow,Order.Spiral){Stuff="2c2040",Craft=Craft.Fissure};
        Edge("kind:68:0",G("Bone|Palm|Joint|Torn wrist",Hem.Smoke,"8848d8","f0dcff",.28f,.55f));
        Go("kind:68:0",Out(1,.36f,.02f,.32f,.26f,-.5f,Gait.Run,1));
        Work("kind:68:1:Drain",W("Door|Back|Cornice",Craft.Runes,"d088ff","fcf0ff",1.8f,.28f,.035f,skin:"4c2824"));
        Edge("kind:68:1:Drain",G("Door|Post",Hem.Smoke,"8850d8","f0e0ff",.26f,.4f,most:20));
        Go("kind:68:1:Drain",Blink(2,1.8f,.1f,shade,Goal.Foe,-.6f,.9f));
        Edge("kind:68:1:Web",G("Lining|Throat",Hem.Smoke,"a060f0","f8e8ff",.24f,.5f,most:26));
        Go("kind:68:1:Web",Blink(2,2f,.14f,shade,Goal.Row,.4f,.9f));
        Work("book:Ellis",W("Anchor link",Craft.Fissure,"ff6040","ffd8b8",2,.4f,skin:"3c4058"));
        Edge("book:Ellis",G("Lining|Throat",Hem.Smoke,"e84838","ffd8c8",.3f,.5f));
        Go("book:Ellis",Out(3,.32f,.04f,.52f,.44f,.7f,Gait.Run,1));
        Edge("book:Hush",G("Sheet",Hem.Smoke,"90f0f0","ffffff",.22f,.45f,most:26));
        Go("book:Hush",Blink(3,1.9f,.16f,shade,Goal.Row,-.3f,.9f));
        Edge("book:Lorne",G("Robe|Cowl|Sleeve",Hem.Smoke,"7040c0","e8dcff",.28f,.55f,dark:true,most:36));
        Go("book:Lorne",Blink(3,2.4f,.5f,shade,Goal.Row,.2f,1f));
        Edge("book:Perrin",G("Palm|Tip|Joint",Hem.Smoke,"80f0e8","ffffff",.24f,.5f),G("Core|Seed",Hem.Bloom,"c090ff","ffffff",.28f));
        Go("book:Perrin",Stalk(3,1.8f,.36f,.8f,.04f,.5f,1.04f,.44f)with{Forms=.36f});
        Edge("book:Veil",G("Robe|Chest|Sleeve|Thigh",Hem.Smoke,"7848c8","ecdcff",.26f,.55f,dark:true),G("Lining",Hem.Smoke,"b080f0","f8ecff",.4f,.45f));

        // Wind Spirit. It holds a shape only as long as the shape is useful.
        Edge("kind:13:0",G("Cork|Feather|Bounced cork|Loose feather",Hem.Smoke,"ffd088","fffbf0",.2f,.45f,most:32));
        Go("kind:13:0",Out(1,.36f,.02f,.32f,.28f,-.5f,forms:1));
        Edge("kind:13:1:Mend",G("Coil",Hem.Smoke,"90f0b8","ffffff",.2f,.45f));
        Edge("kind:13:1:Pulse",G("Blade",Hem.Smoke,"c0fff0","ffffff",.22f,.4f));
        // A cloud that ends in a line is only a stone that floats.
        Edge("kind:13:1:Purify",G("Heap|Base",Hem.Smoke,"f0e0d0","ffffff",.45f,.6f,grain:2.8f,soft:"e8e4e8",thick:1f),G("Sun globe",Hem.Flame,"ffb838","fffbd0",.34f,.65f));
        Edge("kind:13:1:Quicken",G("Barb|Spine",Hem.Smoke,"70d8ff","ffffff",.2f,.45f,most:32));
        Edge("book:Scirocco",G("Rib|Breath",Hem.Smoke,"70e0f8","ffffff",.12f,.4f,most:30));

        // Winged Battleguard. Every one of them was raised to stand in front of something.
        Work("kind:53:0",W("Shell",Craft.Scales,"ffc040","fffbd8",2,.35f,.035f,skin:"6c3414"));
        Edge("kind:53:0",G("Shell|Ridge",Hem.Flame,"ffa830","fff8d0",.2f,.4f));
        Edge("kind:53:1:Aegis",G("Web|Tip",Hem.Bloom,"ffd060","fffff0",.18f,.4f,most:30));
        Work("kind:53:1:Bash",W("Spar",Craft.Vines,"98e860","fbffe8",2,.3f,.03f,way:SZ,skin:"5c1c30"));
        Edge("kind:53:1:Bash",G("Cell",Hem.Smoke,"ffc850","fffbe0",.18f,.4f));
        Edge("kind:53:1:Rally",G("Silk|Chevron",Hem.Flame,"ff8838","fff4d0",.18f,.4f));
        Work("book:Nekara",W("Prism",Craft.Runes,"ffe080","fffff0",1.8f,.26f,.03f,way:SZ,skin:"9c5418"));
        Edge("book:Nekara",G("Prism",Hem.Bloom,"ffd070","fffff0",.2f,.35f,most:20));
        Edge("book:Qirasha",G("Bolt|Head",Hem.Flame,"ff6060","ffe8e0",.2f,.5f));
        Ground("book:Razix",Hole("Scale",Mouth.Comb,"6090ff","f0f8ff","141828",Kerb.Scale,9,Poise.Lift,Order.Unzip,"28388c",Craft.Scales,9,1.5f,3,1.1f));
        Work("book:Razix",W("Scale",Craft.Scales,"78a0ff","f8fbff",1.6f,.24f,.03f,way:SZ,skin:"1c2870"));
        Edge("book:Razix",G("Serration",Hem.Flame,"ffa040","fff4d0",.18f,.4f));
        // Above them, with the sun behind, the way every one of her sisters was taught it.
        Edge("book:Tishet",G("Point",Hem.Flame,"ffd050","fffff0",.18f,.5f,most:28));
        Go("book:Tishet",Hover(3,.52f,2.3f,.62f,.4f,-.4f,-20,0)with{High=.7f});
        Work("book:Vel'keth",W("Graven",Craft.Runes,"ff5870","ffe4e0",1.8f,.24f,.03f,skin:"1c2434"));
        Edge("book:Vel'keth",G("Seal|Rim",Hem.Flame,"ff4060","ffe0e0",.26f,.5f),G("Fallen sword",Hem.Smoke,"c0a0f0","ffffff",.2f));
        Go("book:Vel'keth",Swoop(3,1.8f,1.8f,1.2f,.86f));
    }
}
