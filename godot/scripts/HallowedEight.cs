using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The last Scale Wardens, Scarlet Inquisitor, Sea Giant, Spineback, Stitched Horror, Stone Basilisk, Storm Harpy, Sun Priest and the first Sunscale Raptors.
public partial class Valley
{
    static void HallowEight()
    {
        Edge("book:Dorvian",G("Sun ray|Rim",Hem.Flame,"ffb038","fffbd0",.22f,.45f));
        Work("book:Dorvian",W("Face",Craft.Scales,"ffc048","fffbe0",1.8f,.3f,.03f,skin:"182438"));
        Edge("book:Kalthos",G("Rime|Chisel",Hem.Frost,"80dcff","ffffff",.22f,.55f));
        Work("book:Oranth",W("Lamella",Craft.Scales,"58e8c0","f8fffa",1.8f,.22f,.03f,skin:"1c5c54"));
        Edge("book:Oranth",G("Lamella",Hem.Smoke,"48d8b0","f0fffa",.16f,.35f,most:28));
        Work("book:Skarven",W("Scute",Craft.Char,"ff7820","ffe8a0",1.8f,.35f,.035f,way:SZ,skin:"3c1418"));
        Edge("book:Skarven",G("Lava core",Hem.Flame,"ff7020","fff0b0",.34f,.7f),G("Scute|Crown",Hem.Flame,"ff5818","ffd888",.2f,.4f));

        // Scarlet Inquisitor. The church is wherever she has decided to stand.
        Work("book:Agatha",W("Voussoir|Buttress",Craft.Runes,"60e8d8","f4ffff",2,.24f,.03f,skin:"241c2c"));
        Edge("book:Agatha",G("Blown glass",Hem.Bloom,"50e0e0","ffffff",.22f,.5f));
        Go("book:Agatha",Out(3,.28f,.04f,.54f,.36f,-1f,Gait.Walk,0));
        // She carries the sentence out herself.
        Edge("book:Isolde",G("Incandescent spine|Ember",Hem.Flame,"ff7018","fff0b0",.28f,.6f));
        Go("book:Isolde",Stalk(3,2.2f,.42f,-.6f,.04f,.6f,1.12f,.36f,Gait.Walk)with{Forms=.42f});
        Edge("book:Severine",G("Whisper edge",Hem.Smoke,"8058f0","f0e4ff",.16f,.5f,most:38),G("Sealed syllable",Hem.Bloom,"a068ff","ffffff",.2f));
        Go("book:Severine",Stalk(3,1.1f,.4f,.7f,.04f,.8f,1f,.42f,Gait.Walk)with{Forms=.4f});

        // Sea Giant. He does not need the sea to be here. It comes when he leans on something.
        Work("catalog:Sea Giant:1:Anchor Blow",W("Stock band|Bent iron|Barb$|Cross stock",Craft.Fissure,"ffd070","fffbe8",1.6f,.4f,skin:"141c2c"));
        Edge("catalog:Sea Giant:1:Anchor Blow",G("Bent iron|Barb$|Chisel",Hem.Tide,"70e0f8","ffffff",.24f,.45f));
        Work("catalog:Sea Giant:2:Deep Guard",W("Strake|Curved knee",Craft.Grain,"58e0e8","f8ffff",1.4f,.26f,.035f,skin:"4c2420"));
        Edge("catalog:Sea Giant:2:Deep Guard",G("Boss|Wave shield",Hem.Tide,"60e8f8","ffffff",.2f,.4f));
        Edge("catalog:Sea Giant:2:Keelhaul",G("Strand",Hem.Tide,"60e0f8","ffffff",.24f,.4f));
        Go("catalog:Sea Giant:2:Keelhaul",Out(2,.26f,.04f,.44f,.44f,-.7f,Gait.Walk,1));
        Edge("book:Balmar",G("Mantle|Curl",Hem.Tide,"40d0e8","f4ffff",.26f,.35f));
        Work("book:Balmar",W("Mantle",Craft.Scales,"48d8f0","f4ffff",1.4f,.24f,.03f,skin:"181c40"));
        Work("book:Drel",W("Broad board|Lid plank|End board",Craft.Grain,"c070ff","fcf0ff",1.4f,.28f,.035f,skin:"2c1828",second:"1c1420"));
        Edge("book:Drel",G("Lid plank",Hem.Smoke,"9850e8","f4e4ff",.26f,.4f));
        Go("book:Drel",Out(3,.32f,.04f,.62f,.4f,-1f,Gait.Walk,0));
        Edge("book:Montero",G("Pressure ribbon",Hem.Smoke,"b8f088","fbffe8",.26f,.5f));
        Go("book:Montero",Out(3,.36f,.04f,.62f,.4f,-1.1f,Gait.Walk,0));
        // Stone that has been under the water long enough to answer to it.
        Work("book:Oros",W("Hewn granite eye|Stone foot",Craft.Stream,"58d0ff","f8ffff",1.4f,.3f,.035f,skin:"3c5058"));
        Edge("book:Oros",G("Hewn granite eye|Stone foot",Hem.Tide,"50c8f8","f8ffff",.28f,.4f));
        Go("book:Oros",Out(3,.3f,.04f,.62f,.4f,-1f,Gait.Walk,0));
        Go("book:Vidar",Out(3,.24f,.04f,.5f,.4f,-.8f,Gait.Walk,1));

        // Spineback. It carries its fence with it.
        Edge("kind:57:0",G("Barbed tip|Tail scale",Hem.Flame,"ffc868","fffbe0",.16f,.45f));
        Work("kind:57:1:Dig",W("Bank",Craft.Fissure,"ffa040","ffe8b0",1.6f,.3f,.04f,skin:"5c3420",second:"341c2c"));
        Edge("kind:57:1:Dig",G("Share",Hem.Flame,"ffb848","fffbd8",.16f,.4f));
        Go("kind:57:1:Dig",Backs(Out(2,.24f,.02f,.4f,.36f,-.8f,Gait.Run,1)));
        Edge("kind:57:1:Volley",G("Barbed tip|Collar",Hem.Smoke,"9860d8","f8e8ff",.18f,.45f));
        Go("kind:57:1:Volley",Backs(Out(2,.32f,.02f,.4f,.34f,.7f,Gait.Run,1)));
        Edge("book:Chako",G("Prong",Hem.Flame,"ffd058","fffff0",.22f,.45f));
        Edge("book:Kraal",G("Barbed tip|Flute",Hem.Smoke,"9058e0","f4e4ff",.18f,.4f,most:30));
        Work("book:Ozu",W("Armor",Craft.Scales,"60c8ff","f8ffff",1.6f,.28f,.035f,skin:"743818",second:"341c30"));
        Edge("book:Ozu",G("Armor",Hem.Tide,"58c0ff","ffffff",.24f,.4f));
        Edge("book:Rekk",G("Barbed tip",Hem.Smoke,"88e068","f4ffe8",.18f,.5f));
        Edge("kind:57",G("Barbed tip",Hem.Flame,"ff8840","fff0c8",.16f,.45f,most:30));

        // Stitched Horror. Several people disagree about what it should do next.
        Work("kind:70:0",W("Steel",Craft.Fissure,"ff5038","ffd8b8",2,.4f,skin:"30242c"));
        Edge("kind:70:0",G("Steel",Hem.Smoke,"b83048","ffd0c8",.18f,.4f));
        Work("kind:70:1:Dig",W("Bucket|Cover",Craft.Fissure,"c0f040","fbffd0",1.8f,.45f,skin:"241c2c"));
        Edge("kind:70:1:Dig",G("Bucket|Cover",Hem.Smoke,"a8e038","f8ffd0",.28f,.45f));
        Go("kind:70:1:Dig",Out(2,.24f,.04f,.46f,.36f,-.9f,Gait.Walk,1));
        Work("kind:70:1:Mark",W("Haunch",Craft.Vines,"ff6050","ffe0d0",1.8f,.35f,.035f,skin:"741420"),W("Timber",Craft.Grain,"d068ff","fbecff",1.8f,.24f,.03f,way:SZ,skin:"4c2c24"));
        Edge("kind:70:1:Mark",G("Haunch",Hem.Smoke,"d04048","ffd8d0",.28f,.5f));
        Go("kind:70:1:Mark",Out(2,.26f,.04f,.46f,.36f,-1f,Gait.Walk,0));
        Work("book:Buttons",W("Gum",Craft.Vines,"ff6850","ffe4d0",1.8f,.24f,.03f,skin:"7c1420"));
        Edge("book:Buttons",G("Gum|Horn",Hem.Smoke,"d83840","ffd8c8",.24f,.4f,most:30));
        Go("book:Buttons",Out(3,.26f,.04f,.56f,.4f,-.7f,Gait.Walk,1));
        Work("book:Hitches",W("Stretched hide|Tanned strip",Craft.Weave,"70f0a8","f8fff8",1.6f,.26f,.03f,skin:"74401c"));
        Edge("book:Hitches",G("Stretched hide",Hem.Smoke,"58d890","f0fff4",.24f,.4f));
        Edge("book:Tallow",G("Wax knot",Hem.Flame,"ff7038","ffe8b8",.22f,.6f),G("Twist",Hem.Smoke,"e07848","fff0dc",.12f,.35f,most:28));
        Go("book:Tallow",Stalk(3,1.6f,.36f,-.6f,.06f,.7f,1.02f,.4f,Gait.Walk)with{Forms=.36f});
        Edge("book:Thread",G("Bodkin",Hem.Flame,"ff5060","ffe8e0",.22f,.5f));
        Edge("kind:70",G("Barb|Iron",Hem.Smoke,"d83838","ffd8c8",.2f,.4f,most:28));

        // Stone Basilisk. Look away. It has to be you that looks away.
        var burrow=new Turf("",Mouth.Rend,"c0e048","fbffd8","24201c",Kerb.Splinter,9,Poise.Lift,Order.Scatter){Stuff="6c6458",Craft=Craft.Char};
        Work("kind:26:0",W("Ball",Craft.Scales,"b8f048","fbffd8",1.8f,.35f,.035f,skin:"143c30"),W("Lid plate|Brow scale",Craft.Scales,"88d040","f4ffd8",2,.3f,.03f,skin:"1c3414"));
        Edge("kind:26:0",G("Ball",Hem.Smoke,"98e038","f8ffd0",.3f,.5f,grain:3.4f));
        Go("kind:26:0",Out(1,.3f,.02f,.32f,.26f,-.5f,Gait.Run,1));
        Edge("kind:26:1:Dazzle",G("Beam",Hem.Tide,"c0f838","fbffd8",.14f,.5f,most:30));
        Go("kind:26:1:Dazzle",Out(2,.36f,.02f,.42f,.34f,.6f,Gait.Run,1));
        Work("kind:26:1:Plague",W("Scale",Craft.Fissure,"ffc838","fffbd0",2,.4f,skin:"5c5c60",second:"484c58"));
        Edge("kind:26:1:Plague",G("Scale|Flesh",Hem.Smoke,"d8b030","fff8c8",.24f,.45f));
        Go("kind:26:1:Plague",Burrow(2,2f,.08f,.68f,1.4f,burrow,1.1f)with{Goal=Goal.Row});
        Work("kind:26:1:Strip",W("Stone",Craft.Fissure,"b0e860","fbffe0",2,.45f,skin:"5c5444"));
        Edge("kind:26:1:Strip",G("Stone",Hem.Smoke,"a0d048","f8ffd8",.18f,.4f));
        Go("kind:26:1:Strip",Rush(2,2.2f,.34f,-.6f,.3f)with{Forms=.4f});
        Work("kind:26:1:Web",W("Stalagmite|Spur",Craft.Fissure,"b060ff","f4e0ff",1.8f,.4f,way:SZ,skin:"2c3040"));
        Edge("kind:26:1:Web",G("Stalagmite",Hem.Smoke,"8850d8","f0dcff",.24f,.4f));
        Go("kind:26:1:Web",Out(2,.42f,.02f,.44f,.34f,.8f,Gait.Run,0));
        Work("book:Drazzi",W("Scute|Heel",Craft.Crystal,"70e0ff","ffffff",1.8f,.24f,.03f,skin:"344058"));
        Edge("book:Drazzi",G("Mirror",Hem.Frost,"80e8ff","ffffff",.24f,.4f));
        Edge("book:Ithis",G("Core",Hem.Flame,"ffb038","fffbd0",.14f,.5f,most:32));
        Go("book:Ithis",Stalk(3,1.6f,.4f,.7f,.04f,.66f,1.2f,.36f)with{Forms=.4f});
        Ground("book:Nesh",Hole("Tooth|Strata",Mouth.Rend,"ffc040","fffbd0","24181c",Kerb.Splinter,6,Poise.Lift,Order.Unzip,"4c3c40",Craft.Fissure,8,1.3f,6,.9f));
        Work("book:Nesh",W("Tooth",Craft.Fissure,"b068ff","f4e4ff",2,.4f,skin:"382c3c"));
        Edge("book:Nesh",G("Tooth",Hem.Smoke,"9050d0","f4e0ff",.18f,.4f));
        Go("book:Nesh",Out(3,.3f,.04f,.6f,.36f,-.8f,Gait.Run,0));
        // Selkir comes close enough to be the last thing they see awake.
        Edge("book:Selkir",G("Vein",Hem.Smoke,"70a8f0","f0f8ff",.24f,.45f));
        Go("book:Selkir",Burrow(3,2.2f,.12f,1.1f,1.4f,burrow,1.1f,.4f)with{Goal=Goal.Row});
        Work("kind:26",W("Slab|Shoulders",Craft.Fissure,"b0f050","fbffd8",1.6f,.5f,skin:"5c5044"));
        Edge("kind:26",G("Slab",Hem.Smoke,"a0d848","f8ffd8",.2f,.4f,most:28));
        Go("kind:26",Out(3,.42f,.02f,.6f,.4f,-.5f,Gait.Run,1));

        // Storm Harpy. The sky was a cage until somebody taught it to bite.
        Edge("kind:10:0",G("Tine|Stem",Hem.Static,"ffd048","fffff0",.2f,.6f));
        Go("kind:10:0",Hover(1,.38f,1.1f,.32f,.2f,.5f,-12,1)with{High=.8f});
        Go("kind:10:1:Dazzle",Hover(2,.5f,1.3f,.42f,.3f,-.7f,-16,1)with{High=.9f});
        Work("kind:10:1:Drain",W("Shank|Toe bone",Craft.Scales,"ffc850","fffbe0",2,.3f,.03f,skin:"8c5c18"));
        Edge("kind:10:1:Drain",G("Shank|Talon",Hem.Smoke,"78f0e0","f8ffff",.26f,.45f));
        Go("kind:10:1:Drain",Swoop(2,1f,1.9f,1.3f,.1f));
        Edge("kind:10:1:Gust",G("Ice",Hem.Frost,"b0a0ff","ffffff",.2f,.45f));
        Go("kind:10:1:Gust",Hover(2,.32f,1.5f,.4f,.2f,.8f,-14,1)with{High=1f});
        Edge("kind:10:1:Volley",G("Shaft|Nib|Flight barb",Hem.Static,"fff0a0","ffffff",.16f,.45f,most:32));
        Go("kind:10:1:Volley",Hover(2,.62f,2.1f,.5f,.9f,-.3f,-26,0)with{High=.7f});
        Go("book:Aella",Hover(3,.44f,2.2f,.62f,.3f,0,-14,0)with{High=.9f});
        Edge("book:Ivara",G("Flute",Hem.Smoke,"70f0e8","ffffff",.14f,.45f,most:36));
        Go("book:Ivara",Hover(3,.3f,1.4f,.46f,.2f,-1f,-12,1)with{High=.9f});
        Edge("book:Kestia",G("Curl",Hem.Smoke,"ffb878","fffbf0",.16f,.45f,most:34));
        Go("book:Kestia",Swoop(3,1.5f,2.3f,-1.7f,.5f,Goal.Row));
        Work("book:Shrike",W("Quill",Craft.Vines,"ffd060","fffff0",2,.24f,.03f,way:SZ,skin:"94702c"));
        Edge("book:Shrike",G("Quill",Hem.Static,"60d0ff","ffffff",.2f,.4f));
        Go("book:Shrike",Hover(3,.26f,1.7f,.5f,.3f,.7f,-14,1)with{High=1.1f});
        Edge("book:Veskra",G("Tongue|Hook",Hem.Static,"ff9040","fff4d8",.2f,.45f));
        Work("book:Veskra",W("Tongue",Craft.Char,"ff8030","ffe8b8",1.6f,.3f,.035f,way:SZ,skin:"481c24"));
        Go("book:Veskra",Swoop(3,1.7f,2.2f,1.4f,.74f));

        // Sunscale Raptor. It hunts with the light behind it, and it has never once been wrong about where that is.
        Edge("kind:21:0",G("Sun stripe|Ridge",Hem.Flame,"ffb040","fffbd8",.2f,.55f));
        Edge("kind:21:1:Gust",G("Quill",Hem.Flame,"ffb030","fffbd0",.22f,.45f));
        Go("kind:21:1:Gust",Out(2,.34f,.02f,.36f,.3f,-.7f,forms:1));
        Work("kind:21:1:Rip",W("Toe|Phalanx",Craft.Scales,"60c8ff","f8ffff",1.8f,.35f,.035f,way:SZ,skin:"243850"));
        Edge("kind:21:1:Rip",G("Claw point|Toe",Hem.Tide,"50d0ff","f8ffff",.2f,.45f));
        Edge("kind:21:1:Volley",G("Spike",Hem.Flame,"ffd840","ffffe0",.18f,.6f));
        Go("kind:21:1:Volley",Out(2,.3f,.02f,.34f,.36f,.8f,forms:1));
        Edge("book:Iksu",G("Spine",Hem.Smoke,"ff4840","ffe0d0",.18f,.5f));
        Edge("book:Kiri",G("Edge|Gold spur",Hem.Flame,"ffb840","fffbd8",.16f,.45f));
    }
}
