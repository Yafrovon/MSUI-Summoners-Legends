using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells, the 34 bolts: each is one of the builders in SculptedCasts.cs with the move's own look, read from
// what its icon shows. The object cast each replaced is on the shelf under the same key with "shelf:" before it.
public partial class Valley
{
    static Sculptor[] CastsATable()=>[
        new("shelf:flat:kind:1:0","blue comet",(v,c)=>v.F1CSpark(c),0.05f),
        new("shelf:flat:kind:6:0","teal bubble",(v,c)=>v.F6CSpark(c),0.05f),
        new("shelf:flat:kind:13:0","gold star",(v,c)=>v.F13CSpark(c),0.05f),
        new("shelf:flat:kind:14:0","green curse",(v,c)=>v.F14CHex(c),0.05f),
        new("shelf:flat:kind:16:0","blue orb",(v,c)=>v.F16CSpark(c),0.05f),
        new("shelf:flat:kind:17:0","violet pearl",(v,c)=>v.F17CSpark(c),0.05f),
        new("shelf:flat:kind:20:0","violet curse",(v,c)=>v.F20CHex(c),0.05f),
        new("shelf:flat:kind:23:0","red hex",(v,c)=>v.F23CHex(c),0.05f),
        new("shelf:flat:kind:26:0","basilisk green curse",(v,c)=>v.F26CHex(c),0.05f),
        new("shelf:flat:kind:30:0","yellow firefly",(v,c)=>v.F30CSpark(c),0.05f),
        new("shelf:flat:kind:32:0","white curse",(v,c)=>v.F32CHex(c),0.05f),
        new("shelf:flat:kind:34:0","teal bolt",(v,c)=>v.F34CSpark(c),0.05f),
        new("shelf:flat:kind:43:0","white lightning",(v,c)=>v.F43CSpark(c),0.05f),
        new("shelf:flat:kind:45:0","grell green curse",(v,c)=>v.F45CHex(c),0.05f),
        new("shelf:flat:kind:47:0","green spark",(v,c)=>v.F47CSpark(c),0.05f),
        new("shelf:flat:kind:52:0","oracle violet curse",(v,c)=>v.F52CHex(c),0.05f),
        new("shelf:flat:kind:54:0","scorpid green curse",(v,c)=>v.F54CHex(c),0.05f),
        new("shelf:flat:kind:59:0","white hex",(v,c)=>v.F59CHex(c),0.05f),
        new("shelf:flat:kind:62:0","jade feather",(v,c)=>v.F62CSpark(c),0.05f),
        new("shelf:flat:kind:64:0","red spark",(v,c)=>v.F64CSpark(c),0.05f),
        new("shelf:flat:kind:66:0","violet hex",(v,c)=>v.F66CHex(c),0.05f),
        new("shelf:flat:kind:68:0","black curse",(v,c)=>v.F68CHex(c),0.05f),
        new("shelf:flat:kind:69:0","pale comet",(v,c)=>v.F69CSpark(c),0.05f),
        new("shelf:flat:kind:74:0","hatchling red spark",(v,c)=>v.F74CSpark(c),0.05f),
        new("shelf:flat:kind:75:0","gold lightning",(v,c)=>v.F75CSpark(c),0.05f),
        new("shelf:flat:kind:77:0","flame",(v,c)=>v.F77CSpark(c),0.05f),
        new("shelf:flat:kind:78:0","blue spark",(v,c)=>v.F78CSpark(c),0.05f),
        new("shelf:flat:kind:80:0","seed",(v,c)=>v.F80CSpark(c),0.05f),
        new("shelf:flat:kind:82:0","purple curse",(v,c)=>v.F82CHex(c),0.05f),
        new("shelf:flat:kind:85:0","spark",(v,c)=>v.F85CSpark(c),0.05f),
        new("shelf:flat:kind:89:0","turquoise water",(v,c)=>v.F89CSpark(c),0.05f),
        new("shelf:flat:kind:91:0","evil eye",(v,c)=>v.F91CHex(c),0.05f),
        new("shelf:flat:kind:96:0","golden bolt",(v,c)=>v.F96CSpark(c),0.05f),
        new("shelf:flat:kind:98:0","violet missile",(v,c)=>v.F98CSpark(c),0.05f)];

    // Human Wizard · Spark · blue comet. The icon: Blue comet from wizard fingers.
    float F1CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.2f,0.45f,0.95f),Rgb(0.64f,0.75f,0.98f),Rgb(1,0.85f,0.4f),Surface.Starburst,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Stars),.62f);
    // Murloc Tidecaller · Spark · teal bubble. The icon: Teal webbed fingers firing bubble bolt.
    float F6CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.1f,0.65f,0.65f),Rgb(0.6f,0.84f,0.84f),Rgb(0.15f,0.65f,0.75f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0.9f,SpFx.Bubbles),.62f);
    // Wind Spirit · Spark · gold star. The icon: Wispy hand launching gold star.
    float F13CSpark(Casting c)=>SpBoltCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(1,0.85f,0.4f),Surface.Starburst,Surface.Wake,Surface.Starburst,0.5f,0.9f,SpFx.Stars),.62f);
    // Felhound Keeper · Hex · green curse. The icon: Horned demon dog green curse.
    float F14CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.55f,0.3f,0.85f),Surface.ThunderSigil,Surface.Smoke,Surface.ThunderSigil,0.5f,0f,SpFx.Smoke),.62f);
    // Dragon Guardian · Spark · blue orb. The icon: Blue dragon claw casting pale orb.
    float F16CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.2f,0.45f,0.95f),Rgb(0.64f,0.75f,0.98f),Rgb(0.8f,0.9f,0.9f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Stars),.62f);
    // Naga Siren · Spark · violet pearl. The icon: Siren's violet lightning pearl.
    float F17CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.6f,0.35f,0.95f),Rgb(0.82f,0.71f,0.98f),Rgb(0.6f,0.8f,1),Surface.ThunderSigil,Surface.Edge,Surface.Starburst,0.5f,0f,SpFx.Lightning|SpFx.Bubbles),.62f);
    // Thorn Satyr · Hex · violet curse. The icon: Ram horn curse smoking violet.
    float F20CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.6f,0.35f,0.95f),Rgb(0.82f,0.71f,0.98f),Rgb(0.55f,0.3f,0.85f),Surface.ThunderSigil,Surface.Smoke,Surface.ThunderSigil,0.5f,0f,SpFx.Smoke),.62f);
    // Scarlet Inquisitor · Hex · red hex. The icon: Red hood stern inquisitor glowing eyes.
    float F23CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.9f,0.18f,0.14f),Rgb(0.96f,0.63f,0.61f),Rgb(1,0.85f,0.4f),Surface.Iris,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Eye),.62f);
    // Stone Basilisk · Hex · basilisk green curse. The icon: Green reptile eye firing gold curse.
    float F26CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(1,0.8f,0.25f),Surface.Iris,Surface.Smoke,Surface.ThunderSigil,0.5f,0f,SpFx.Eye|SpFx.Smoke),.62f);
    // Grove Dryad · Spark · yellow firefly. The icon: Leaf wand casting yellow firefly.
    float F30CSpark(Casting c)=>SpBoltCast(c,new(Rgb(1,0.9f,0.3f),Rgb(1,0.96f,0.69f),Rgb(0.35f,0.75f,0.3f),Surface.Spark,Surface.Wake,Surface.Starburst,0.4f,0.9f,SpFx.Leaves|SpFx.Sparks),.62f);
    // Lost Banshee · Hex · white curse. The icon: White ghost curse in teal fire.
    float F32CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.9f,0.92f,0.96f),Rgb(0.96f,0.96f,0.98f),Rgb(0.1f,0.65f,0.65f),Surface.ThunderSigil,Surface.Flame,Surface.ThunderSigil,0.5f,0f,SpFx.Flames|SpFx.Smoke),.62f);
    // Brine Hydra · Spark · teal bolt. The icon: Teal lizard mouth firing water bolt.
    float F34CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.1f,0.65f,0.65f),Rgb(0.6f,0.84f,0.84f),Rgb(0.15f,0.65f,0.75f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0.9f,SpFx.Drips),.62f);
    // Cloud Serpent · Spark · white lightning. The icon: White whiskered serpent launching lightning.
    float F43CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.9f,0.92f,0.96f),Rgb(0.96f,0.96f,0.98f),Rgb(0.6f,0.8f,1),Surface.ThunderSigil,Surface.Edge,Surface.Starburst,0.5f,0.9f,SpFx.Lightning),.62f);
    // Forest Grell · Hex · grell green curse. The icon: Green goblin imp curse eyes.
    float F45CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.55f,0.3f,0.85f),Surface.Iris,Surface.Smoke,Surface.ThunderSigil,0.5f,0f,SpFx.Eye|SpFx.Smoke),.62f);
    // Glade Keeper · Spark · green spark. The icon: Antler staff casting green spark.
    float F47CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(1,0.85f,0.4f),Surface.Spark,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sparks),.62f);
    // Hive Oracle · Hex · oracle violet curse. The icon: Violet compound eye casting a curse.
    float F52CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.6f,0.35f,0.95f),Rgb(0.82f,0.71f,0.98f),Rgb(0.55f,0.3f,0.85f),Surface.Iris,Surface.Smoke,Surface.ThunderSigil,0.5f,0f,SpFx.Eye|SpFx.Smoke),.62f);
    // Dune Scorpid · Hex · scorpid green curse. The icon: Scorpion tail dripping green curse.
    float F54CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.55f,0.3f,0.85f),Surface.ThunderSigil,Surface.Smoke,Surface.ThunderSigil,0.5f,0f,SpFx.Drips|SpFx.Smoke),.62f);
    // Hive Grub · Hex · white hex. The icon: White grub mouth cursing.
    float F59CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.9f,0.92f,0.96f),Rgb(0.96f,0.96f,0.98f),Rgb(1,0.85f,0.4f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Smoke|SpFx.Drips),.62f);
    // Grove Hippogryph · Spark · jade feather. The icon: Jade feather firing gold bolt.
    float F62CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.25f,0.7f,0.5f),Rgb(0.66f,0.86f,0.78f),Rgb(1,0.8f,0.25f),Surface.Feather,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Feathers),.62f);
    // Cinder Imp · Spark · red spark. The icon: Red claw shooting orange spark.
    float F64CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.9f,0.18f,0.14f),Rgb(0.96f,0.63f,0.61f),Rgb(1,0.55f,0.12f),Surface.Spark,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sparks),.62f);
    // Veil Dancer · Hex · violet hex. The icon: Violet veil and hypnotic eyes.
    float F66CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.6f,0.35f,0.95f),Rgb(0.82f,0.71f,0.98f),Rgb(1,0.85f,0.4f),Surface.Iris,Surface.Silk,Surface.Starburst,0.5f,0f,SpFx.Eye),.62f);
    // Wandering Shade · Hex · black curse. The icon: Black ghost hand casting purple eye curse.
    float F68CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.14f,0.12f,0.18f),Rgb(0.61f,0.6f,0.63f),Rgb(0.6f,0.3f,0.85f),Surface.Iris,Surface.Smoke,Surface.ThunderSigil,0.5f,0f,SpFx.Eye|SpFx.Smoke),.62f);
    // Restless Spirit · Spark · pale comet. The icon: Pale spirit ball with comet tail.
    float F69CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.8f,0.9f,0.9f),Rgb(0.91f,0.96f,0.96f),Rgb(0.5f,0.9f,0.85f),Surface.Starburst,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Stars),.62f);
    // Hatchling · Spark · hatchling red spark. The icon: Tiny red dragon spark.
    float F74CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.9f,0.18f,0.14f),Rgb(0.96f,0.63f,0.61f),Rgb(1,0.85f,0.4f),Surface.Spark,Surface.Wake,Surface.Starburst,0.4f,0f,SpFx.Sparks),.62f);
    // Peak Drake · Spark · gold lightning. The icon: Gold drake lightning mouth.
    float F75CSpark(Casting c)=>SpBoltCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(0.6f,0.8f,1),Surface.ThunderSigil,Surface.Edge,Surface.Starburst,0.5f,0f,SpFx.Lightning),.62f);
    // Flame Channeler · Spark · flame. The icon: Flame from robed hand.
    float F77CSpark(Casting c)=>SpBoltCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(1,0.85f,0.4f),Surface.Flame,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames),.62f);
    // Tempest · Spark · blue spark. The icon: Electric blue tornado spark.
    float F78CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.2f,0.45f,0.95f),Rgb(0.64f,0.75f,0.98f),Rgb(0.6f,0.8f,1),Surface.ThunderSigil,Surface.Edge,Surface.Starburst,0.5f,0f,SpFx.Lightning|SpFx.Sparks),.62f);
    // Sapling · Spark · seed. The icon: Glowing seed with light trail.
    float F80CSpark(Casting c)=>SpBoltCast(c,new(Rgb(1,0.85f,0.4f),Rgb(1,0.93f,0.73f),Rgb(0.35f,0.75f,0.3f),Surface.Leaf,Surface.Wake,Surface.Sundial,0.5f,0.9f,SpFx.Leaves|SpFx.Light),.62f);
    // Thorn Lasher · Hex · purple curse. The icon: Purple thorn whip casting curse.
    float F82CHex(Casting c)=>SpBoltCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(0.55f,0.3f,0.85f),Surface.ThunderSigil,Surface.Smoke,Surface.ThunderSigil,0.5f,0f,SpFx.Leaves|SpFx.Smoke),.62f);
    // Moon Owl · Spark · spark. The icon: Crescent shaped magic spark.
    float F85CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.45f,0.85f,0.5f),Rgb(0.75f,0.93f,0.78f),Rgb(1,0.85f,0.4f),Surface.ThunderSigil,Surface.Wake,Surface.ThunderSigil,0.5f,0f,SpFx.Runes|SpFx.Sparks),.62f);
    // Sea Serpent · Spark · turquoise water. The icon: Turquoise dragon spitting water.
    float F89CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.15f,0.75f,0.75f),Rgb(0.62f,0.89f,0.89f),Rgb(0.15f,0.65f,0.75f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0.9f,SpFx.Drips),.62f);
    // Flamewalker · Hex · evil eye. The icon: Lava serpent evil eye.
    float F91CHex(Casting c)=>SpBoltCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(1,0.85f,0.4f),Surface.Iris,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames|SpFx.Eye),.62f);
    // Sun Priest · Spark · golden bolt. The icon: Sun staff shooting a golden bolt.
    float F96CSpark(Casting c)=>SpBoltCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(1,0.85f,0.4f),Surface.Corona,Surface.Wake,Surface.Sundial,0.5f,0f,SpFx.Light),.62f);
    // Spellbinder · Spark · violet missile. The icon: Arcane violet missile.
    float F98CSpark(Casting c)=>SpBoltCast(c,new(Rgb(0.6f,0.35f,0.95f),Rgb(0.82f,0.71f,0.98f),Rgb(1,0.85f,0.4f),Surface.ThunderSigil,Surface.Wake,Surface.ThunderSigil,0.5f,0f,SpFx.Shafts|SpFx.Runes),.62f);
}
