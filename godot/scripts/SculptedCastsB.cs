using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells, the 11 volleys, 11 novas and 22 blasts: each is one of the builders in SculptedCasts.cs with the move's own look, read from
// what its icon shows. The object cast each replaced is on the shelf under the same key with "shelf:" before it.
public partial class Valley
{
    static Sculptor[] CastsBTable()=>[
        new("shelf:flat:kind:1:1:Nova","violet nova",(v,c)=>v.F1CNova(c),0.12f),
        new("shelf:flat:kind:1:1:Volley","purple missiles",(v,c)=>v.F1CArcaneMissiles(c),0.1f),
        new("shelf:flat:kind:6:1:Pulse","turquoise wave",(v,c)=>v.F6CTideRush(c),0),
        new("shelf:flat:kind:10:1:Gust","turquoise feather",(v,c)=>v.F10CGust(c),0.08f),
        new("shelf:flat:kind:13:1:Pulse","wind",(v,c)=>v.F13CFairWind(c),0),
        new("shelf:flat:kind:16:1:Nova","nova",(v,c)=>v.F16CNova(c),0.12f),
        new("shelf:flat:kind:17:1:Pulse","golden waves",(v,c)=>v.F17CSurfDance(c),0),
        new("shelf:flat:kind:21:1:Gust","yellow feather",(v,c)=>v.F21CGust(c),0.08f),
        new("shelf:flat:kind:21:1:Volley","gold spikes",(v,c)=>v.F21CSunSpikes(c),0.1f),
        new("shelf:flat:kind:23:1:Nova","red nova",(v,c)=>v.F23CNova(c),0.12f),
        new("shelf:flat:kind:26:1:Strip","gravel",(v,c)=>v.F26CStoneSpit(c),0.1f),
        new("shelf:flat:kind:27:1:Gust","gray wind",(v,c)=>v.F27CGust(c),0.08f),
        new("shelf:flat:kind:28:1:Volley","arrows",(v,c)=>v.F28CBarbedRain(c),0.1f),
        new("shelf:flat:kind:32:1:Nova","purple shockwave",(v,c)=>v.F32CNova(c),0.12f),
        new("shelf:flat:kind:34:1:Nova","blue explosion",(v,c)=>v.F34CNova(c),0.12f),
        new("shelf:flat:kind:34:1:Volley","globes",(v,c)=>v.F34CBrineSpit(c),0.1f),
        new("shelf:flat:kind:34:1:Strip","acid",(v,c)=>v.F34CCausticSpray(c),0.1f),
        new("shelf:flat:kind:38:1:Gust","ochre gust",(v,c)=>v.F38CGust(c),0.08f),
        new("shelf:flat:kind:43:1:Volley","lightning",(v,c)=>v.F43CArcSpines(c),0.1f),
        new("shelf:flat:kind:43:1:Gust","cyan gust",(v,c)=>v.F43CGust(c),0.08f),
        new("shelf:flat:kind:47:1:Pulse","breeze",(v,c)=>v.F47CForestWind(c),0),
        new("shelf:flat:kind:50:1:Strip","golden sand",(v,c)=>v.F50CSandBlast(c),0.1f),
        new("shelf:flat:kind:56:1:Gust","orange wind",(v,c)=>v.F56CGust(c),0.08f),
        new("shelf:flat:kind:56:1:Volley","sparks",(v,c)=>v.F56CVoltSpines(c),0.1f),
        new("shelf:flat:kind:58:1:Strip","slime acid",(v,c)=>v.F58CDissolve(c),0.1f),
        new("shelf:flat:kind:62:1:Pulse","tailwind",(v,c)=>v.F62CSwiftFlight(c),0),
        new("shelf:flat:kind:63:1:Gust","purple gust",(v,c)=>v.F63CGust(c),0.08f),
        new("shelf:flat:kind:64:1:Nova","burst",(v,c)=>v.F64CNova(c),0.12f),
        new("shelf:flat:kind:64:1:Volley","imp sparks",(v,c)=>v.F64CFirecrackers(c),0.1f),
        new("shelf:flat:kind:69:1:Pulse","blue footprints",(v,c)=>v.F69CSpiritWalk(c),0),
        new("shelf:flat:kind:74:1:Volley","flames",(v,c)=>v.F74CSparkSpit(c),0.1f),
        new("shelf:flat:kind:74:1:Nova","hatchling nova",(v,c)=>v.F74CNova(c),0.12f),
        new("shelf:flat:kind:75:1:Nova","shockwave",(v,c)=>v.F75CNova(c),0.12f),
        new("shelf:flat:kind:75:1:Strip","wing gust",(v,c)=>v.F75CWingBuffet(c),0.1f),
        new("shelf:flat:kind:77:1:Nova","orange starburst",(v,c)=>v.F77CNova(c),0.12f),
        new("shelf:flat:kind:77:1:Volley","darts",(v,c)=>v.F77CCinderBolts(c),0.1f),
        new("shelf:flat:kind:78:1:Gust","white wind",(v,c)=>v.F78CGust(c),0.08f),
        new("shelf:flat:kind:84:1:Gust","pink wind",(v,c)=>v.F84CGust(c),0.08f),
        new("shelf:flat:kind:89:1:Gust","serpent wave",(v,c)=>v.F89CGust(c),0.08f),
        new("shelf:flat:kind:89:1:Volley","serpent arrows",(v,c)=>v.F89CSeaSpears(c),0.1f),
        new("shelf:flat:kind:91:1:Nova","flamewalker nova",(v,c)=>v.F91CNova(c),0.12f),
        new("shelf:flat:kind:91:1:Strip","molten touch",(v,c)=>v.F91CMoltenTouch(c),0.1f),
        new("shelf:flat:kind:97:1:Volley","farstrider arrows",(v,c)=>v.F97CSplitShot(c),0.1f),
        new("shelf:flat:kind:98:1:Nova","cyan explosion",(v,c)=>v.F98CNova(c),0.12f)];

    // Human Wizard · Nova · violet nova. The icon: Icy violet snowflake nova.
    float F1CNova(Casting c)=>SpNovaCast(c,new(Rgb(0.6f,0.35f,0.95f),Rgb(0.82f,0.71f,0.98f),Rgb(0.6f,0.85f,1),Surface.Corona,Surface.Wake,Surface.Fracture,0.5f,0f,SpFx.Snow),.9f);
    // Human Wizard · Arcane Missiles · purple missiles. The icon: Three purple crystal missiles shooting right.
    float F1CArcaneMissiles(Casting c)=>SpVolleyCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(1,0.8f,0.35f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Shafts),false,.9f);
    // Murloc Tidecaller · Tide Rush · turquoise wave. The icon: Turquoise wave curling into an arrow.
    float F6CTideRush(Casting c)=>SpBlastCast(c,new(Rgb(0.15f,0.75f,0.75f),Rgb(0.62f,0.89f,0.89f),Rgb(0.15f,0.65f,0.75f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0f,SpFx.Shafts|SpFx.Bubbles),SpAim.Party,.9f);
    // Storm Harpy · Gust · turquoise feather. The icon: Turquoise gust curved feather.
    float F10CGust(Casting c)=>SpBlastCast(c,new(Rgb(0.15f,0.75f,0.75f),Rgb(0.62f,0.89f,0.89f),Rgb(0.7f,0.9f,0.95f),Surface.Feather,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Feathers),SpAim.Foes,.9f);
    // Wind Spirit · Fair Wind · wind. The icon: Two wind spirals lifting leaves.
    float F13CFairWind(Casting c)=>SpBlastCast(c,new(Rgb(0.7f,0.9f,0.95f),Rgb(0.86f,0.96f,0.98f),Rgb(0.35f,0.75f,0.3f),Surface.Leaf,Surface.Slipstream,Surface.Accretion,0.5f,0f,SpFx.Leaves),SpAim.Party,.9f);
    // Dragon Guardian · Nova · nova. The icon: Dragon ice crystal nova.
    float F16CNova(Casting c)=>SpNovaCast(c,new(Rgb(0.6f,0.85f,1),Rgb(0.82f,0.93f,1),Rgb(0.9f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Fracture,0.5f,0f,SpFx.Snow),.9f);
    // Naga Siren · Surf Dance · golden waves. The icon: Cresting waves with golden music notes.
    float F17CSurfDance(Casting c)=>SpBlastCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(0.15f,0.65f,0.75f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0f,SpFx.Notes|SpFx.Light),SpAim.Party,.9f);
    // Sunscale Raptor · Gust · yellow feather. The icon: Yellow feather cutting wind.
    float F21CGust(Casting c)=>SpBlastCast(c,new(Rgb(1,0.9f,0.3f),Rgb(1,0.96f,0.69f),Rgb(0.7f,0.9f,0.95f),Surface.Feather,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Feathers),SpAim.Foes,.9f);
    // Sunscale Raptor · Sun Spikes · gold spikes. The icon: Gold spikes of light shooting forward.
    float F21CSunSpikes(Casting c)=>SpVolleyCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(1,0.85f,0.4f),Surface.Corona,Surface.Wake,Surface.Sundial,0.5f,0f,SpFx.Shafts|SpFx.Light),false,.9f);
    // Scarlet Inquisitor · Nova · red nova. The icon: Red spiked energy nova.
    float F23CNova(Casting c)=>SpNovaCast(c,new(Rgb(0.9f,0.18f,0.14f),Rgb(0.96f,0.63f,0.61f),Rgb(0.9f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Flames),.9f);
    // Stone Basilisk · Stone Spit · gravel. The icon: Lizard head spitting gravel.
    float F26CStoneSpit(Casting c)=>SpBlastCast(c,new(Rgb(0.75f,0.62f,0.4f),Rgb(0.89f,0.83f,0.73f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Fracture,0.5f,0.9f,SpFx.Drips|SpFx.Sand|SpFx.Rocks),SpAim.One,.9f);
    // Carrion Kite · Gust · gray wind. The icon: Gray vulture wing spinning wind.
    float F27CGust(Casting c)=>SpBlastCast(c,new(Rgb(0.55f,0.56f,0.6f),Rgb(0.8f,0.8f,0.82f),Rgb(0.7f,0.9f,0.95f),Surface.Corona,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Feathers),SpAim.Foes,.9f);
    // Centaur Skirmisher · Barbed Rain · arrows. The icon: Cluster of barbed arrows raining down.
    float F28CBarbedRain(Casting c)=>SpVolleyCast(c,new(Rgb(0.95f,0.65f,0.2f),Rgb(0.98f,0.84f,0.64f),Rgb(1,0.8f,0.35f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Shafts),true,.9f);
    // Lost Banshee · Nova · purple shockwave. The icon: Expanding purple ghostly shockwave.
    float F32CNova(Casting c)=>SpNovaCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(0.9f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Smoke),.9f);
    // Brine Hydra · Nova · blue explosion. The icon: Salty blue water explosion.
    float F34CNova(Casting c)=>SpNovaCast(c,new(Rgb(0.2f,0.45f,0.95f),Rgb(0.64f,0.75f,0.98f),Rgb(0.15f,0.65f,0.75f),Surface.Corona,Surface.Slipstream,Surface.Wave,0.5f,0.9f,SpFx.Drips),.9f);
    // Brine Hydra · Brine Spit · globes. The icon: Three flying water globes.
    float F34CBrineSpit(Casting c)=>SpVolleyCast(c,new(Rgb(0.15f,0.65f,0.75f),Rgb(0.62f,0.84f,0.89f),Rgb(1,0.8f,0.35f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0.9f,SpFx.Bubbles|SpFx.Drips),false,.9f);
    // Brine Hydra · Caustic Spray · acid. The icon: Three heads spitting acid.
    float F34CCausticSpray(Casting c)=>SpBlastCast(c,new(Rgb(0.5f,0.85f,0.2f),Rgb(0.78f,0.93f,0.64f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0.9f,SpFx.Drips),SpAim.One,.9f);
    // Highland Wyvern · Gust · ochre gust. The icon: Ochre windswept dragon wing.
    float F38CGust(Casting c)=>SpBlastCast(c,new(Rgb(0.8f,0.6f,0.25f),Rgb(0.91f,0.82f,0.66f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Feathers),SpAim.Foes,.9f);
    // Cloud Serpent · Arc Spines · lightning. The icon: Lightning arrows from forked cloud.
    float F43CArcSpines(Casting c)=>SpVolleyCast(c,new(Rgb(0.6f,0.8f,1),Rgb(0.82f,0.91f,1),Rgb(1,0.8f,0.35f),Surface.ThunderSigil,Surface.Edge,Surface.Starburst,0.5f,0f,SpFx.Shafts|SpFx.Lightning|SpFx.Smoke),false,.9f);
    // Cloud Serpent · Gust · cyan gust. The icon: Cyan swirling clouds.
    float F43CGust(Casting c)=>SpBlastCast(c,new(Rgb(0.3f,0.85f,0.95f),Rgb(0.69f,0.93f,0.98f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Smoke),SpAim.Foes,.9f);
    // Glade Keeper · Forest Wind · breeze. The icon: Leaves spiraling on a breeze.
    float F47CForestWind(Casting c)=>SpBlastCast(c,new(Rgb(0.7f,0.9f,0.95f),Rgb(0.86f,0.96f,0.98f),Rgb(0.35f,0.75f,0.3f),Surface.Leaf,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Leaves),SpAim.Party,.9f);
    // Sand Scarab · Sand Blast · golden sand. The icon: Golden sand blasting away shield.
    float F50CSandBlast(Casting c)=>SpBlastCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(0.75f,0.62f,0.4f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sand|SpFx.Light),SpAim.One,.9f);
    // Thunder Lizard · Gust · orange wind. The icon: Orange frill lizard spitting wind.
    float F56CGust(Casting c)=>SpBlastCast(c,new(Rgb(1,0.55f,0.12f),Rgb(1,0.8f,0.6f),Rgb(0.7f,0.9f,0.95f),Surface.Corona,Surface.Slipstream,Surface.Starburst,0.5f,0.9f,SpFx.Drips),SpAim.Foes,.9f);
    // Thunder Lizard · Volt Spines · sparks. The icon: Spiny back shooting sparks.
    float F56CVoltSpines(Casting c)=>SpVolleyCast(c,new(Rgb(0.5f,0.45f,0.95f),Rgb(0.78f,0.75f,0.98f),Rgb(1,0.8f,0.35f),Surface.Spark,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sparks),false,.9f);
    // Alchemist Slime · Dissolve · slime acid. The icon: Metal helmet melting in acid.
    float F58CDissolve(Casting c)=>SpBlastCast(c,new(Rgb(0.5f,0.85f,0.2f),Rgb(0.78f,0.93f,0.64f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Drips),SpAim.One,.9f);
    // Grove Hippogryph · Swift Flight · tailwind. The icon: Spread eagle wings soaring.
    float F62CSwiftFlight(Casting c)=>SpBlastCast(c,new(Rgb(0.45f,0.85f,0.5f),Rgb(0.75f,0.93f,0.78f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Feathers),SpAim.Party,.9f);
    // Cave Bat · Gust · purple gust. The icon: Flapping purple bat wings.
    float F63CGust(Casting c)=>SpBlastCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Feathers|SpFx.Bats),SpAim.Foes,.9f);
    // Cinder Imp · Nova · burst. The icon: Burst of fire shards.
    float F64CNova(Casting c)=>SpNovaCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(0.9f,0.95f,1),Surface.Flame,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames),.9f);
    // Cinder Imp · Firecrackers · imp sparks. The icon: Cluster of bursting fire sparks.
    float F64CFirecrackers(Casting c)=>SpVolleyCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(1,0.8f,0.35f),Surface.Flame,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames|SpFx.Sparks),false,.9f);
    // Restless Spirit · Spirit Walk · blue footprints. The icon: Glowing blue ghost footprints.
    float F69CSpiritWalk(Casting c)=>SpBlastCast(c,new(Rgb(0.2f,0.45f,0.95f),Rgb(0.64f,0.75f,0.98f),Rgb(0.5f,0.9f,0.85f),Surface.Corona,Surface.Smoke,Surface.Starburst,0.5f,0f,SpFx.Smoke|SpFx.Sparks),SpAim.Party,.9f);
    // Hatchling · Spark Spit · flames. The icon: Three flames from baby dragon.
    float F74CSparkSpit(Casting c)=>SpVolleyCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(1,0.8f,0.35f),Surface.Flame,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames),false,.9f);
    // Hatchling · Nova · hatchling nova. The icon: Fireburst hatching eggshell.
    float F74CNova(Casting c)=>SpNovaCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(0.9f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Flames),.9f);
    // Peak Drake · Nova · shockwave. The icon: Ice shockwave on mountain.
    float F75CNova(Casting c)=>SpNovaCast(c,new(Rgb(0.6f,0.85f,1),Rgb(0.82f,0.93f,1),Rgb(0.75f,0.62f,0.4f),Surface.Corona,Surface.Wake,Surface.Fracture,0.5f,0f,SpFx.Snow|SpFx.Rocks),.9f);
    // Peak Drake · Wing Buffet · wing gust. The icon: Dragon wing gust shatters shield.
    float F75CWingBuffet(Casting c)=>SpBlastCast(c,new(Rgb(0.7f,0.9f,0.95f),Rgb(0.86f,0.96f,0.98f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Slipstream,Surface.Fracture,0.5f,0f,SpFx.Feathers),SpAim.One,.9f);
    // Flame Channeler · Nova · orange starburst. The icon: Glowing orange starburst.
    float F77CNova(Casting c)=>SpNovaCast(c,new(Rgb(1,0.55f,0.12f),Rgb(1,0.8f,0.6f),Rgb(1,0.85f,0.4f),Surface.Starburst,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Stars),.9f);
    // Flame Channeler · Cinder Bolts · darts. The icon: Triple blazing darts.
    float F77CCinderBolts(Casting c)=>SpVolleyCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(1,0.8f,0.35f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Shafts|SpFx.Flames),false,.9f);
    // Tempest · Gust · white wind. The icon: White wind blast.
    float F78CGust(Casting c)=>SpBlastCast(c,new(Rgb(0.9f,0.92f,0.96f),Rgb(0.96f,0.96f,0.98f),Rgb(0.7f,0.9f,0.95f),Surface.Corona,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Sparks),SpAim.Foes,.9f);
    // Plainstrider · Gust · pink wind. The icon: Pink feathered wind.
    float F84CGust(Casting c)=>SpBlastCast(c,new(Rgb(0.95f,0.5f,0.7f),Rgb(0.98f,0.78f,0.86f),Rgb(0.7f,0.9f,0.95f),Surface.Corona,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Feathers),SpAim.Foes,.9f);
    // Sea Serpent · Gust · serpent wave. The icon: Cresting wave with fin.
    float F89CGust(Casting c)=>SpBlastCast(c,new(Rgb(0.15f,0.65f,0.75f),Rgb(0.62f,0.84f,0.89f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0f,SpFx.None),SpAim.Foes,.9f);
    // Sea Serpent · Sea Spears · serpent arrows. The icon: Water arrows in formation.
    float F89CSeaSpears(Casting c)=>SpVolleyCast(c,new(Rgb(0.15f,0.65f,0.75f),Rgb(0.62f,0.84f,0.89f),Rgb(1,0.8f,0.35f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0.9f,SpFx.Shafts|SpFx.Drips),false,.9f);
    // Flamewalker · Nova · flamewalker nova. The icon: Magma nova.
    float F91CNova(Casting c)=>SpNovaCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(0.9f,0.95f,1),Surface.Flame,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames),.9f);
    // Flamewalker · Molten Touch · molten touch. The icon: Glowing hand melting plate armor.
    float F91CMoltenTouch(Casting c)=>SpBlastCast(c,new(Rgb(1,0.85f,0.4f),Rgb(1,0.93f,0.73f),Rgb(0.85f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Flames),SpAim.One,.9f);
    // Farstrider · Split Shot · farstrider arrows. The icon: Three arrows diverging from a bow.
    float F97CSplitShot(Casting c)=>SpVolleyCast(c,new(Rgb(0.95f,0.65f,0.2f),Rgb(0.98f,0.84f,0.64f),Rgb(1,0.8f,0.35f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Shafts),false,.9f);
    // Spellbinder · Nova · cyan explosion. The icon: Cyan crystal explosion.
    float F98CNova(Casting c)=>SpNovaCast(c,new(Rgb(0.3f,0.85f,0.95f),Rgb(0.69f,0.93f,0.98f),Rgb(0.9f,0.95f,1),Surface.Corona,Surface.Wake,Surface.Fracture,0.5f,0f,SpFx.Runes),.9f);
}
