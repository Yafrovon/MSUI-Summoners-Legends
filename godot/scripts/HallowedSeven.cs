using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The last Phoenixes, Plague Hound, Plains Kodo, Reef Crab, Restless Spirit, Sand Scarab, Sapling and the first Scale Wardens.
public partial class Valley
{
    static void HallowSeven()
    {
        Edge("book:Oriol",G("Hollow quill",Hem.Flame,"c8f070","fffff0",.2f,.5f));
        Work("book:Veyra",W("Charred timber",Craft.Char,"d060ff","ffd8ff",1.8f,.3f,.035f,way:SZ,skin:"1c1018"));
        Edge("book:Veyra",G("Charred timber",Hem.Flame,"b048f0","ffd0ff",.24f,.4f));
        Go("book:Veyra",Hover(3,.4f,1.6f,.56f,.4f,-.6f,-14,0));

        // Plague Hound. Nothing it touches is ever quite finished with it.
        Work("kind:67:0",W("Rim",Craft.Fissure,"ff8840","ffe8b0",2,.35f,skin:"241c2c"));
        Edge("kind:67:0",G("Rim|Brace",Hem.Smoke,"a0c838","f4ffc8",.2f,.4f));
        Edge("kind:67:1:Howl",G("Fang|Focus",Hem.Smoke,"b0e048","fbffd8",.18f,.4f));
        Edge("kind:67:1:Plague",G("Bone shaft|Knuckle",Hem.Smoke,"98d838","f4ffc8",.22f,.55f));
        Go("kind:67:1:Plague",Out(2,.4f,.02f,.4f,.36f,-.8f,forms:1));
        Work("kind:67:1:Rip",W("Trunk|Bough",Craft.Grain,"ffc850","fffbe0",1.8f,.3f,way:SZ,skin:"a89878"),W("Peel",Craft.Vines,"b8f048","fbffd8",2,.35f,.03f,skin:"8c4418"));
        Edge("kind:67:1:Rip",G("Peel",Hem.Smoke,"a8d838","f8ffd0",.2f,.5f));
        Edge("book:Bones",G("Straw|Chaff",Hem.Motes,"ffe088","fffff0",.12f,.45f,most:28));
        Edge("book:Mottle",G("Spatter",Hem.Tide,"c0ff40","fbffd8",.16f,.5f));
        // Ripper takes hold of the cage itself.
        Work("book:Ripper",W("Ivory",Craft.Vines,"60f8d8","f8ffff",1.8f,.3f,.03f,way:SZ,skin:"5c8c90"));
        Edge("book:Ripper",G("Rim|Ivory",Hem.Tide,"50e0d8","f8ffff",.2f,.45f));
        Go("book:Ripper",Rush(3,1.4f,.8f,-.7f,.4f));
        Work("book:Scab",W("Ribcage|Skull",Craft.Fissure,"c8ff48","fbffd8",2,.4f,skin:"282434"));
        Edge("book:Scab",G("Ribcage|Skull|Pad",Hem.Smoke,"a8e838","f8ffd0",.24f,.5f));
        Go("book:Scab",Charge(3,.62f,.3f,.9f));

        // Plains Kodo. The plains get up and walk with it.
        Work("kind:55:0",W("Timber",Craft.Grain,"ffb048","fffbd8",1.6f,.35f,.035f,way:SZ,skin:"5c3820"));
        Edge("kind:55:0",G("Hide",Hem.Smoke,"e0a058","fff4d8",.18f,.4f));
        Work("kind:55:1:Dig",W("Heel|Shank|Toe|Scute",Craft.Fissure,"ffb040","fff4c8",1.5f,.4f,.05f,skin:"4c4448",second:"5c5050"));
        Edge("kind:55:1:Dig",G("Heel|Shank|Toe",Hem.Smoke,"d8a058","fff0d0",.34f,.4f,grain:3.2f));
        Go("kind:55:1:Dig",Backs(Out(2,.24f,.04f,.42f,.4f,.7f,Gait.Walk,1)));
        Ground("kind:55:1:Quicken",Hole("Trestle",Mouth.Roots,"ffd070","fffbe0","2c1c14",Kerb.Reed,10,Poise.Bow,Order.Spiral,"8c6434",Craft.Grain,8,2f,1,1.1f));
        Work("kind:55:1:Quicken",W("Horn|Bell",Craft.Runes,"ffc850","fffbe0",1.6f,.24f,.03f,way:SZ,skin:"a08c6c",second:"5c3428"));
        Edge("kind:55:1:Quicken",G("Bell",Hem.Bloom,"ffd070","fffff0",.2f,.4f));
        // The horn tip and the hoof go through the same ground.
        Edge("book:Noma",G("Nail mark",Hem.Smoke,"c08048","fff0d0",.16f,.4f));
        Go("book:Noma",Backs(Out(3,.34f,.62f,1.34f,.34f,.9f,Gait.Run,0)));
        Work("book:Rumble",W("Barding",Craft.Scales,"ff9848","fff4d0",1.6f,.2f,.03f,way:SZ,skin:"3c2024"));
        Edge("book:Rumble",G("Trim",Hem.Flame,"ffb048","fffbd8",.14f,.4f,most:30));
        Edge("book:Tamka",G("Torn grass",Hem.Motes,"a0d858","f8ffe0",.14f,.35f));
        Work("book:Torob",W("Hide",Craft.Runes,"ffd068","fffff0",1.4f,.2f,.03f,skin:"6c4428"));
        Edge("book:Torob",G("Pole",Hem.Bloom,"ffd880","fffff0",.2f,.35f));

        // Reef Crab. A low tide's worth of doors, and all of them shut.
        Work("kind:25:0",W("Shell",Craft.Scales,"ff9090","fff4f0",1.8f,.3f,.03f,skin:"7c3440"));
        Edge("kind:25:0",G("Shell",Hem.Tide,"58c0ff","ffffff",.2f,.45f));
        Ground("kind:25:1:Bash",Hole("Shoulder|Upper arm",Mouth.Pool,"58b8ff","ffffff","101c30",Kerb.Shell,9,Poise.Bow,Order.Burst,"486090",Craft.Scales,8,1.4f,1,1f));
        Work("kind:25:1:Bash",W("Crusher|Upper arm|Forearm",Craft.Scales,"68c0ff","ffffff",1.6f,.3f,.035f,skin:"243c60"));
        Edge("kind:25:1:Bash",G("Crusher|Finger|Dactyl",Hem.Tide,"58c8ff","ffffff",.22f,.45f));
        Work("kind:25:1:Guard",W("Valve",Craft.Stream,"ff98a0","fff8f4",1.5f,.24f,.03f,way:SY,skin:"7c3440"));
        Edge("kind:25:1:Guard",G("Valve",Hem.Tide,"58c8ff","ffffff",.24f,.4f));
        Ground("book:Clack",Hole("Base",Mouth.Pool,"50d8d0","f4ffff","101c28",Kerb.Shell,9,Poise.Bow,Order.Scatter,"3c5868",Craft.Stream,8,1.5f,3,1.1f));
        Work("book:Clack",W("Flute",Craft.Vines,"58e8d8","f8ffff",1.6f,.2f,.03f,way:SZ,skin:"243848"));
        Edge("book:Clack",G("Sea glass",Hem.Tide,"60f0e0","ffffff",.24f,.4f));
        Work("book:Midge",W("Palm",Craft.Crystal,"d060ff","ffe8ff",1.6f,.24f,.03f,skin:"241830"),W("Plate",Craft.Scales,"ff7858","ffe8d8",1.8f,.28f,.03f,skin:"8c2820"));
        Edge("book:Midge",G("Palm",Hem.Smoke,"9040d0","f4d8ff",.26f,.5f));
        // It walks over to shut it by hand.
        Ground("book:Otto",Hole("Iron|Ankle",Mouth.Frost,"80d8ff","ffffff","182438",Kerb.Icicle,9,Poise.Lift,Order.Unzip,"4c5c78",Craft.Frost,8,1.4f,1,1f));
        Work("book:Otto",W("Iron",Craft.Frost,"90dcff","ffffff",1.8f,.35f,.035f,way:SZ,skin:"1c2434"));
        Edge("book:Otto",G("Salt|Ice|Facet",Hem.Frost,"98e0ff","ffffff",.22f,.55f));
        Go("book:Otto",Stalk(3,1.8f,.44f,.7f,.04f,.7f,1f,.4f,Gait.Walk));
        Edge("book:Pearl",G("Pearl pin",Hem.Bloom,"fff0d0","ffffff",.18f,.5f));
        Edge("book:Skipper",G("Hook",Hem.Tide,"ff7050","ffe8d8",.18f,.45f));

        // Restless Spirit. The parts of it that are here are the parts it could not put down.
        Edge("kind:69:0",G("Orb body",Hem.Smoke,"ffc23c","ffe48a",.3f,.6f),G("Weight",Hem.Smoke,"6858a0","e8e0ff",.16f));
        Go("kind:69:0",Out(1,.38f,.02f,.32f,.26f,.5f,forms:1));
        Work("kind:69:1:Purify",W("Shaft|Tooth",Craft.Runes,"ffc060","fffbe0",2,.35f,.035f,way:SZ,skin:"3c2824"));
        Edge("kind:69:1:Purify",G("Shaft|Bead|Tooth",Hem.Smoke,"ffa058","fff4d8",.24f,.5f));
        Edge("book:Ansel",G("Rim",Hem.Smoke,"70f0b0","f8fff8",.26f,.4f));
        Work("book:Blythe",W("Ruby",Craft.Crystal,"ff6888","fff0f4",2,.24f,.03f,skin:"98142c"));
        Edge("book:Blythe",G("Ruby",Hem.Bloom,"ff5070","ffe8f0",.24f,.5f,most:36));
        Edge("book:Edwyn",G("Face",Hem.Smoke,"80f0ff","ffffff",.3f,.6f),G("Wick",Hem.Flame,"ffc858","fffff0",.24f,.7f));
        Edge("book:Marion",G("Bolt",Hem.Flame,"ff4060","ffe0e8",.18f));

        // Sand Scarab. Every pharaoh is still down there, and it knows the way.
        var dune=new Turf("",Mouth.Sand,"ffd050","fffbe0","4c3014",Kerb.Coin,11,Poise.Float,Order.Spiral){Stuff="b88840",Craft=Craft.Grain};
        Work("kind:50:0",W("Gold scoop",Craft.Runes,"60e0ff","f8ffff",2,.3f,.03f,skin:"a87c28"));
        Edge("kind:50:0",G("Gold scoop",Hem.Motes,"ffd058","fffff0",.16f,.35f));
        Ground("kind:50:1:Bash",Hole("Block",Mouth.Sand,"ffc850","fffbe0","4c3014",Kerb.Coin,9,Poise.Float,Order.Burst,"a87c44",Craft.Runes,8,1.6f,1,1.2f));
        Work("kind:50:1:Bash",W("Block",Craft.Runes,"60d8ff","f8ffff",1.4f,.24f,.035f,skin:"442830"));
        Edge("kind:50:1:Bash",G("Horn|Lapis",Hem.Flame,"60e0ff","ffffff",.18f,.4f));
        Work("kind:50:1:Dig",W("Packed sand",Craft.Weave,"ffd060","fffbe0",1.6f,.3f,.035f,skin:"8c5828"));
        Edge("kind:50:1:Dig",G("Packed sand|Rim",Hem.Motes,"ffd070","fffff0",.26f,.4f));
        Go("kind:50:1:Dig",Out(2,.3f,.02f,.4f,.36f,-.7f,Gait.Run,1));
        Work("kind:50:1:Strip",W("Gusset|Board",Craft.Scales,"ffc850","fffbe0",1.6f,.22f,.03f,skin:"6c3c1c",second:"3c2428"));
        Edge("kind:50:1:Strip",G("Nozzle",Hem.Motes,"ffd868","fffff0",.24f,.5f));
        Go("kind:50:1:Strip",Out(2,.3f,.02f,.4f,.36f,-.6f,forms:1));
        Work("book:Aton",W("Leaf",Craft.Runes,"ffd860","fffff0",1.8f,.24f,.03f,skin:"183478"));
        Edge("book:Aton",G("Gold thread|Seam",Hem.Bloom,"ffd050","fffff0",.14f,.4f,most:30));
        // Djet goes under and comes up as the dune.
        Work("book:Djet",W("Dune",Craft.Grain,"ffc060","fffbe0",1.4f,.24f,.035f,skin:"b07838",second:"9c6830"));
        Edge("book:Djet",G("Dune",Hem.Motes,"ffc870","fff8e0",.26f,.3f,most:20));
        Go("book:Djet",Burrow(3,1.7f,.12f,1.1f,1.4f,dune,1.1f,.42f));
        Ground("book:Kheti",Hole("Cap",Mouth.Sand,"58c8f0","f4ffff","3c2818",Kerb.Coin,12,Poise.Float,Order.Unzip,"8c6438",Craft.Runes,11,1.2f,1,1.2f));
        Work("book:Kheti",W("Wet brick",Craft.Runes,"60d8ff","f8ffff",1.4f,.18f,.03f,skin:"4c3024",second:"5c3c28"));
        Edge("book:Kheti",G("Moon|Rim",Hem.Bloom,"70e0ff","ffffff",.26f,.45f));
        Go("book:Kheti",Burrow(3,2.6f,.1f,1.1f,1.4f,dune,1.1f,.4f,.6f));
        Edge("book:Nebet",G("Bead",Hem.Smoke,"8060d0","f0e4ff",.2f,.5f));
        Work("book:Sefu",W("Lid",Craft.Crystal,"ffd060","fffbe0",1.6f,.2f,.03f,skin:"3c2434"));
        Edge("book:Sefu",G("Rib",Hem.Motes,"ffe080","fffff0",.14f,.45f));
        Go("book:Sefu",Hover(3,.32f,.9f,.56f,.2f,.7f,-10,1));

        // Sapling. It is all still going to happen.
        Edge("kind:80:0",G("Pea skin|Cotyledon",Hem.Bloom,"b0f050","fbffe0",.24f,.6f));
        Go("kind:80:0",Out(1,.36f,.02f,.32f,.26f,-.4f,forms:1));
        Edge("kind:80:1:Mend",G("Ear|Bud",Hem.Bloom,"b8f058","fbffe8",.2f,.45f));
        Work("kind:80:1:Prolong",W("Heartwood|Root",Craft.Grain,"ffc060","fffbe0",1.6f,.3f,.035f,way:SZ,skin:"4c2c1c"));
        Edge("kind:80:1:Prolong",G("Moss",Hem.Motes,"90e868","f8ffe8",.2f,.4f));
        Work("kind:80:1:Purify",W("Tin",Craft.Stream,"80e0ff","ffffff",1.8f,.3f,.03f,skin:"586c78"));
        Edge("kind:80:1:Purify",G("Tin|Rose",Hem.Tide,"70d8ff","ffffff",.24f,.4f));
        Edge("book:Birch",G("Blade",Hem.Bloom,"e8c878","fff8e0",.16f,.2f));
        Edge("book:Hazel",G("Pinna",Hem.Motes,"88f068","f8fff0",.18f,.4f));
        Work("book:Piproot",W("Shell",Craft.Grain,"ffb050","fffbe0",1.8f,.35f,.035f,skin:"6c3018"));
        Edge("book:Piproot",G("Shell",Hem.Bloom,"ffa850","fff8e0",.2f,.4f));
        Edge("book:Yew",G("Blade",Hem.Smoke,"6848b0","b8a0e8",.22f,.2f,dark:true));

        // Scale Warden. The brood is older than the wall it guards.
        Edge("kind:76:0",G("Tooth|Spur",Hem.Flame,"ff9848","fff4d8",.2f,.5f));
        Work("kind:76:1:Mark",W("Horn|Fang",Craft.Scales,"d070ff","fff0ff",1.8f,.3f,.03f,skin:"584864"));
        Edge("kind:76:1:Mark",G("Bell|Horn",Hem.Smoke,"b050f0","f8e4ff",.24f,.5f));
        Go("kind:76:1:Mark",Out(2,.26f,.02f,.4f,.36f,-.9f,forms:0));
        Edge("kind:76:1:Mirror",G("Plate|Reflected sky",Hem.Tide,"b0e4ff","ffffff",.22f,.4f));
        Work("kind:76:1:Rally",W("Scale$|Scale point|Keel",Craft.Scales,"ffb048","fffbd8",1.8f,.35f,.035f,skin:"183430"));
        Edge("kind:76:1:Rally",G("Scale$",Hem.Flame,"ff9838","fff4c8",.26f,.5f));
        Edge("book:Belrak",G("Back tooth|Pike point|Bevel",Hem.Smoke,"b858f8","fce8ff",.22f,.55f));
    }
}
