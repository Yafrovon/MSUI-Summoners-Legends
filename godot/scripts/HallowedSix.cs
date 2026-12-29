using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The last Laughing Hyenas, Marsh Crocolisk, Mine Spider, Murloc Tidecaller, Naga Siren, Night Elf Druid, Peak Drake and Phoenix.
public partial class Valley
{
    static void HallowSix()
    {
        Edge("book:Jinx",G("Lip|Light",Hem.Flame,"ffd850","ffffe0",.16f,.5f,most:30));
        Go("book:Jinx",Leap(3,1.5f,.8f,.9f,.1f,12,Goal.Foe,.34f));
        Go("book:Snicker",Out(3,.4f,.02f,.4f,.4f,.8f,forms:1));

        // Marsh Crocolisk. The water comes with it. It lies in the turf the way it lay in the river.
        var marsh=new Turf("",Mouth.Pool,"50e0e0","f0ffff","0c2428",Kerb.Reed,9,Poise.Bow,Order.Spiral){Stuff="6c7c3c",Craft=Craft.Vines};
        Edge("kind:29:0",G("Tongue|Crest",Hem.Tide,"50e0f0","f8ffff",.2f,.5f));
        Edge("kind:29:1:Drain",G("Band",Hem.Bloom,"f0e0a0","fffff0",.18f),G("Reed",Hem.Motes,"90e8a0","f8fff4",.14f));
        Go("kind:29:1:Drain",Burrow(2,2.1f,.08f,.66f,1.5f,marsh,1.2f));
        Edge("kind:29:1:Pounce",G("Lotus",Hem.Bloom,"ff90d0","fff4fc",.2f,.5f),G("Leaf",Hem.Tide,"70e880","f8fff4",.18f,.35f));
        Work("kind:29:1:Rip",W("Tooth",Craft.Vines,"60ffb0","f8fffa",2.2f,.4f,.03f,skin:"1c5c40"));
        Edge("kind:29:1:Rip",G("Tooth",Hem.Tide,"50f0b0","f8fffa",.2f,.45f));
        Edge("book:Gorger",G("Belly|Scute",Hem.Tide,"58d8e8","f8ffff",.18f,.4f,most:36));
        Go("book:Gorger",Burrow(3,2f,.14f,1.1f,1.6f,marsh,1.25f,.44f));
        Ground("book:Gulch",Hole("Wet peat",Mouth.Pool,"c0a848","fffbd8","1c1408",Kerb.Clod,11,Poise.Fold,Order.Scatter,"5c3c1c",Craft.Grain,10,1.15f,1,1.2f));
        Work("book:Gulch",W("Wet peat",Craft.Stream,"d8b050","fff8d0",1.6f,.3f,.03f,way:SY,skin:"4c2c10",second:"341c0c"));
        Edge("book:Gulch",G("Wet peat",Hem.Tide,"b08838","fff0c0",.24f,.4f));
        Go("book:Gulch",Stalk(3,2.1f,.4f,.5f,.04f,.6f,.94f,.4f));
        // A heart, and the winter that has it.
        Work("book:Latch",W("Valve|Artery",Craft.Fissure,"ff6860","ffe8e0",2,.4f,skin:"8c1c24"));
        Edge("book:Latch",G("Valve|Artery",Hem.Smoke,"ff5048","ffe0d8",.24f,.5f),G("Hoarfrost",Hem.Frost,"50f0d8","ffffff",.24f,.55f));
        Go("book:Latch",Rush(3,2f,.84f,.7f,.38f));
        Edge("book:Mako",G("Heel|Toe|Print",Hem.Tide,"50e0c8","f4fffc",.2f,.45f));
        Go("book:Mako",Burrow(3,2.3f,.12f,1.1f,1.6f,marsh,1.25f,.4f)with{Goal=Goal.Row});
        Work("book:Oldsnap",W("Muzzle",Craft.Scales,"80f0a0","f8fff8",2,.3f,.03f,skin:"285834"));
        Edge("book:Oldsnap",G("Muzzle|Scale",Hem.Tide,"58e0b0","f4fffa",.24f,.45f),G("Eye",Hem.Flame,"ffd848","ffffe0",.16f));

        // Mine Spider. Silk is only a promise that has been pulled tight.
        Edge("kind:8:0",G("Gob|Shot|Bead",Hem.Tide,"b8f030","fbffd8",.28f,.6f));
        Go("kind:8:0",Out(1,.4f,.02f,.32f,.26f,.5f,forms:1));
        Edge("kind:8:1:Dazzle",G("Silk|Guy",Hem.Motes,"e8e4ff","ffffff",.12f,.5f,most:30));
        Go("kind:8:1:Dazzle",Leap(2,1.6f,.6f,1.3f,.1f,14,Goal.Foe,.34f));
        Work("kind:8:1:Drain",W("Bobbin",Craft.Weave,"ffd868","fffff0",2.4f,.4f,skin:"8c8c84"));
        Edge("kind:8:1:Drain",G("Tension|Bobbin",Hem.Static,"fff0b0","ffffff",.14f,.6f),G("Flange",Hem.Bloom,"ffd048","fffff0",.18f));
        Go("kind:8:1:Drain",Out(2,.4f,.02f,.32f,.4f,-.6f,forms:1));
        // What is in the sac is not all of one mind about staying there.
        Work("kind:8:1:Plague",W("Sac",Craft.Weave,"c0f048","fbffd8",2.2f,.4f,.03f,skin:"4c3c3c"));
        Edge("kind:8:1:Plague",G("Sac",Hem.Smoke,"b0e838","f8ffd0",.32f,.55f,grain:3.4f),G("Yolk",Hem.Tide,"c8ff48","ffffe0",.24f,.6f));
        Go("kind:8:1:Plague",Out(2,.42f,.02f,.42f,.34f,.7f,forms:0));
        Work("rule:Web",W("Trunk",Craft.Char,"ff8838","ffe8b0",2,.4f,.035f,way:SZ,skin:"2c1c18"));
        Edge("rule:Web",G("Trunk",Hem.Flame,"ff7830","fff0b8",.2f,.4f));
        Go("rule:Web",Leap(2,1.7f,.5f,1.5f,.06f,16,Goal.Row,.36f));
        Edge("book:Bobbin",G("Harness|Lift",Hem.Bloom,"fff4c0","ffffff",.18f,.45f));
        Edge("book:Crimp",G("Hobble|Slip loop",Hem.Flame,"ffc070","fffbe8",.2f,.5f));
        Go("book:Crimp",Stalk(3,1.8f,.36f,-.6f,.04f,.5f,.8f,.44f));
        Work("book:Purl",W("Serrated jaw|Carapace",Craft.Scales,"b8f040","fbffd8",2,.35f,.03f,skin:"241828"));
        Edge("book:Purl",G("Heart|Jets",Hem.Tide,"c0ff40","fbffd8",.26f,.6f),G("Carapace",Hem.Smoke,"88b828","f0ffc8",.24f,.4f));
        Go("book:Purl",Out(3,.4f,.02f,.4f,.36f,.6f,forms:1));
        Edge("book:Skein",G("Trip|Lead",Hem.Static,"90f0c0","ffffff",.14f,.6f));
        Work("book:Spindle",W("Rib|Counterweight",Craft.Stars,"d080ff","fbf4ff",2.4f,.4f,skin:"28183c"));
        Edge("book:Spindle",G("Rib|Cross stitch",Hem.Smoke,"b060f0","f8e8ff",.22f,.5f),G("Counterweight",Hem.Flame,"d880ff","ffffff",.22f));
        Go("book:Spindle",Stalk(3,1.7f,.4f,.8f,.04f,.5f,.82f,.42f));

        // Murloc Tidecaller. The sea keeps them for company.
        Edge("kind:6:0",G("Hoop|Crown",Hem.Tide,"58e0f0","ffffff",.2f,.5f));
        Go("kind:6:0",Out(1,.38f,.02f,.32f,.26f,.4f,forms:1));
        Work("kind:6:1:Mend",W("Web",Craft.Stream,"60f0ff","ffffff",2.2f,.35f,.03f,skin:"187898"));
        Edge("kind:6:1:Mend",G("Web|Ray",Hem.Tide,"58e8f8","ffffff",.24f,.5f));
        Edge("kind:6:1:Purify",G("Body",Hem.Tide,"ffd868","fffff0",.24f,.5f));
        Work("kind:6:1:Purify",W("Body",Craft.Comb,"ffe890","ffffff",2.6f,.3f,.03f,skin:"b0842c"));
        Edge("kind:6:1:Quicken",G("Silver",Hem.Tide,"70e8ff","ffffff",.2f,.45f),G("Tail|Fin",Hem.Flame,"ffa040","fff4d0",.18f));
        Edge("book:Brrgl",G("Silver",Hem.Tide,"ffe080","fffff0",.12f,.45f));
        Work("book:Glippa",W("Suit",Craft.Weave,"60c8e8","f8ffff",2,.3f,.03f,skin:"182c44"),W("Helmet|Collar",Craft.Runes,"ffc868","fffbe8",2,.4f,.035f,skin:"945818"));
        Edge("book:Glippa",G("Suit|Helmet",Hem.Tide,"58d8e8","f8ffff",.3f,.45f,grain:3.4f));
        Edge("book:Murlo",G("Fin web|Leading edge",Hem.Tide,"58c8ff","ffffff",.22f,.5f));
        Edge("book:Oggle",G("Blister|Plug",Hem.Tide,"c89850","fff0d0",.24f,.45f));
        Work("book:Oggle",W("Blister",Craft.Stream,"e0b060","fff8d8",1.8f,.3f,.03f,skin:"4c2c1c",second:"5c3824"));
        // The shell remembers rain, and hums it.
        Work("kind:6",W("Whorl",Craft.Stream,"ffa070","fff4e8",2,.35f,.03f,way:SY,skin:"b88468"));
        Edge("kind:6",G("Whorl",Hem.Tide,"ff9870","fff4ec",.24f,.45f),G("Throat",Hem.Bloom,"ffb088","fffbf4",.24f,.6f));

        // Naga Siren. Everything she sings stays in the air a while after she stops.
        Edge("kind:17:0",G("Pearl",Hem.Tide,"ffd0e8","ffffff",.26f,.55f),G("Prong",Hem.Bloom,"ff9880","fff4ec",.14f));
        Go("kind:17:0",Out(1,.36f,.02f,.32f,.26f,-.4f,forms:1));
        Work("kind:17:1:Embolden",W("Whorl",Craft.Stream,"ffb068","fffbe8",2,.35f,.03f,way:SY,skin:"a8684c"));
        Edge("kind:17:1:Embolden",G("Whorl",Hem.Tide,"ffb870","fffbec",.26f,.45f),G("Coral",Hem.Motes,"60e8d8","f8ffff",.16f));
        Edge("kind:17:1:Mend",G("Frond",Hem.Tide,"60f0a0","f8fff8",.16f,.45f));
        Edge("kind:17:1:Pulse",G("Crest|Face",Hem.Tide,"60e0ff","ffffff",.24f,.55f));
        Work("kind:17:1:Purify",W("Driftwood",Craft.Runes,"ffe8a0","ffffff",2.4f,.4f,.035f,way:SZ,skin:"6c5840"));
        Edge("kind:17:1:Purify",G("Driftwood",Hem.Motes,"ffe8a8","ffffff",.2f,.35f));
        Edge("book:Lyriss",G("Salt",Hem.Smoke,"8860b0","f0e8ff",.26f,.55f));
        Work("book:Sarissa",W("Fluted column",Craft.Vines,"ffb070","fff8e8",2,.35f,.035f,way:SZ,skin:"a83c28"));
        Edge("book:Sarissa",G("Fluted column|Lip",Hem.Tide,"ff8868","fff0e4",.2f,.28f),G("Polyp",Hem.Motes,"ffc880","fffbe8",.16f));
        Edge("book:Sythren",G("Harmonic",Hem.Static,"d080ff","ffffff",.12f,.5f,most:36));
        Work("book:Vashira",W("Column|Finger",Craft.Vines,"ffa090","fff8f4",2.4f,.35f,.03f,way:SZ,skin:"b04048"));
        Edge("book:Vashira",G("Column|Finger",Hem.Tide,"ff8878","fff4f0",.2f,.4f),G("Bladder",Hem.Tide,"70f0f0","ffffff",.26f,.6f));
        Edge("book:Ilyen",G("Crescent|Moon|Petal|Lotus|Bud",Hem.Bloom,"b0a0ff","ffffff",.28f,.5f));

        // Peak Drake. Weather with a spine.
        Edge("kind:75:0",G("Bar|Fore barb|Hind barb|Broken fork",Hem.Static,"ffd050","ffffff",.2f,.7f));
        Edge("kind:75:1:Drain",G("Rib|Glass rim",Hem.Smoke,"80f0e0","ffffff",.24f,.5f));
        Edge("kind:75:1:Hush",G("Gale|Air pocket",Hem.Smoke,"b8e8ff","ffffff",.26f,.6f));
        Work("kind:75:1:Nova",W("Rime|Crust",Craft.Frost,"a0e4ff","ffffff",2,.3f,.03f,skin:"5c9cc8"));
        Edge("kind:75:1:Nova",G("Rime|Packed clump|Ice core",Hem.Frost,"a0e4ff","ffffff",.28f,.55f));
        Edge("kind:75:1:Strip",G("Pinion",Hem.Smoke,"a8d8ff","ffffff",.24f,.5f),G("Ward",Hem.Static,"80b8ff","ffffff",.16f));
        Work("book:Drazel",W("Talon",Craft.Crystal,"c078ff","fbf4ff",1.6f,.24f,.03f,skin:"281c38"));
        Edge("book:Drazel",G("Talon",Hem.Smoke,"9048e0","f0dcff",.34f,.5f,grain:3.4f),G("Amethyst",Hem.Bloom,"c070ff","ffffff",.2f));
        Go("book:Drazel",Backs(Swoop(3,1.7f,2f,1.3f,.5f)));
        Ground("book:Kyranna",Hole("Slate",Mouth.Rend,"b0f078","f8ffe8","20201c",Kerb.Slab,9,Poise.Lift,Order.Unzip,"4c4a48",Craft.Runes,9,1.1f,2,.9f));
        Work("book:Kyranna",W("Slate",Craft.Runes,"a8ff80","fbfff4",1.6f,.35f,.035f,skin:"383438",second:"484448"));
        Edge("book:Kyranna",G("Slate",Hem.Smoke,"88d868","f0ffe8",.26f,.4f));
        Work("book:Solonar",W("Hammered plate",Craft.Scales,"ffb838","fffbd8",1.8f,.35f,.035f,way:SZ,skin:"5c2418"));
        Edge("book:Solonar",G("Hammered plate",Hem.Flame,"ff9828","fff4c0",.28f,.4f),G("Edge",Hem.Flame,"ffe080","fffff0",.22f));
        Edge("book:Tharax",G("Split stone",Hem.Flame,"ff6830","ffe0a8",.2f,.5f));
        Edge("book:Vaeros",G("Tooth|Ice|Fang|Spike|Glac",Hem.Frost,"60f0ff","ffffff",.24f,.5f));

        // Phoenix. She has died of this before, and thought it was worth it.
        Edge("catalog:Phoenix:1:Sun Spark",G("Heart|Lens edge",Hem.Flame,"ffc040","ffffe0",.26f,.7f));
        Go("catalog:Phoenix:1:Sun Spark",Hover(1,.36f,1.3f,.34f,.1f,.4f,-12,1)with{High=1.1f});
        Edge("catalog:Phoenix:2:Ash Rain",G("Ash|Crack",Hem.Flame,"ff7830","ffe8b0",.12f,.5f,most:36));
        Edge("catalog:Phoenix:2:New Dawn",G("Disc|Photosphere",Hem.Flame,"ffa030","fffbd0",.36f,.6f),G("Ray",Hem.Flame,"ffd050","ffffe0",.2f,.5f));
        Work("book:Astra",W("Carbon husk",Craft.Char,"ff8020","fff0a8",2.2f,.55f,way:SZ,skin:"180c0a"));
        Edge("book:Astra",G("Carbon husk",Hem.Smoke,"c05020","ffd8a8",.2f,.4f),G("Banked ember",Hem.Flame,"ffa028","fffbc8",.26f,.7f));
        Edge("book:Calida",G("Liquid pearl|Yolk",Hem.Flame,"ffd058","ffffe8",.26f,.6f),G("Sun rib",Hem.Bloom,"ffc040","fffff0",.12f,.5f,most:30));
    }
}
