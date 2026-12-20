using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells, the 10 mists and 12 rays: each is one of the builders in SculptedCasts.cs with the move's own look, read from
// what its icon shows. The object cast each replaced is on the shelf under the same key with "shelf:" before it.
public partial class Valley
{
    static Sculptor[] CastsDTable()=>[
        new("shelf:flat:kind:2:1:Blight","purple skull",(v,c)=>v.F2CBlight(c),0.08f),
        new("shelf:flat:kind:6:1:Mend","green droplet",(v,c)=>v.F6CMend(c),0),
        new("shelf:flat:kind:6:1:Purify","pearl",(v,c)=>v.F6CSaltWash(c),0),
        new("shelf:flat:kind:13:1:Purify","parting clouds",(v,c)=>v.F13CClearSkies(c),0),
        new("shelf:flat:kind:13:1:Mend","green wind",(v,c)=>v.F13CMend(c),0),
        new("shelf:flat:kind:14:1:Blight","green smoke",(v,c)=>v.F14CBlight(c),0.08f),
        new("shelf:flat:kind:15:1:Plague","black carrion breath",(v,c)=>v.F15CCarrionBreath(c),0.08f),
        new("shelf:flat:kind:17:1:Purify","pearl light",(v,c)=>v.F17CPearlSong(c),0),
        new("shelf:flat:kind:45:1:Plague","spores",(v,c)=>v.F45CSporePouch(c),0.08f),
        new("shelf:flat:kind:47:1:Mend","golden light",(v,c)=>v.F47CMend(c),0),
        new("shelf:flat:kind:52:1:Blight","green cloud",(v,c)=>v.F52CBlight(c),0.08f),
        new("shelf:flat:kind:54:1:Blight","black cloud",(v,c)=>v.F54CBlight(c),0.08f),
        new("shelf:flat:kind:67:1:Plague","green mist",(v,c)=>v.F67CRotBreath(c),0.08f),
        new("shelf:flat:kind:69:1:Mend","green wisps",(v,c)=>v.F69CMend(c),0),
        new("shelf:flat:kind:72:1:Blight","walker green cloud",(v,c)=>v.F72CBlight(c),0.08f),
        new("shelf:flat:kind:80:1:Mend","green sparkles",(v,c)=>v.F80CMend(c),0),
        new("shelf:flat:kind:80:1:Purify","green rain",(v,c)=>v.F80CFreshRain(c),0),
        new("shelf:flat:kind:83:1:Plague","green spores",(v,c)=>v.F83CRotSpores(c),0.08f),
        new("shelf:flat:kind:85:1:Purify","moonbeam",(v,c)=>v.F85CMoonBath(c),0),
        new("shelf:flat:kind:91:1:Plague","green sulfur cloud",(v,c)=>v.F91CSulfurCloud(c),0.08f),
        new("shelf:flat:kind:96:1:Mend","healing hands",(v,c)=>v.F96CMend(c),0),
        new("shelf:flat:kind:96:1:Purify","golden sunlight",(v,c)=>v.F96CSunBath(c),0)];

    // Troll Magi · Blight · purple skull. The icon: Purple poison bubbling skull cloud.
    float F2CBlight(Casting c)=>SpMistCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(0.5f,0.85f,0.2f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Skull|SpFx.Smoke),.9f);
    // Murloc Tidecaller · Mend · green droplet. The icon: Cupped fins around glowing green water droplet.
    float F6CMend(Casting c)=>SpRayCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.15f,0.65f,0.75f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0.9f,SpFx.Drips),SpHeal.Beam,.9f);
    // Murloc Tidecaller · Salt Wash · pearl. The icon: Sea spray washing a pearl.
    float F6CSaltWash(Casting c)=>SpRayCast(c,new(Rgb(0.15f,0.65f,0.75f),Rgb(0.62f,0.84f,0.89f),Rgb(1,0.95f,0.6f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0f,SpFx.Bubbles|SpFx.Drips),SpHeal.Rain,.9f);
    // Wind Spirit · Clear Skies · parting clouds. The icon: Sun on white parted clouds.
    float F13CClearSkies(Casting c)=>SpRayCast(c,new(Rgb(0.9f,0.92f,0.96f),Rgb(0.96f,0.96f,0.98f),Rgb(1,0.85f,0.4f),Surface.Sundial,Surface.Wake,Surface.Sundial,0.5f,0f,SpFx.Light|SpFx.Smoke),SpHeal.Beam,.9f);
    // Wind Spirit · Mend · green wind. The icon: Green healing wind spiral.
    float F13CMend(Casting c)=>SpRayCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.7f,0.9f,0.95f),Surface.Corona,Surface.Slipstream,Surface.Accretion,0.5f,0f,SpFx.Leaves),SpHeal.Spiral,.9f);
    // Felhound Keeper · Blight · green smoke. The icon: Toxic green smoke claw.
    float F14CBlight(Casting c)=>SpMistCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.5f,0.85f,0.2f),Surface.Corona,Surface.Smoke,Surface.Starburst,0.5f,0f,SpFx.Smoke),.9f);
    // Dreadlord · Carrion Breath · black carrion breath. The icon: Horned mouth spewing black bats.
    float F15CCarrionBreath(Casting c)=>SpMistCast(c,new(Rgb(0.14f,0.12f,0.18f),Rgb(0.61f,0.6f,0.63f),Rgb(0.25f,0.2f,0.3f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Bats),.9f);
    // Naga Siren · Pearl Song · pearl light. The icon: Open shell radiating light beams.
    float F17CPearlSong(Casting c)=>SpRayCast(c,new(Rgb(1,0.85f,0.4f),Rgb(1,0.93f,0.73f),Rgb(1,0.95f,0.6f),Surface.Sundial,Surface.Wake,Surface.Sundial,0.5f,0f,SpFx.Light),SpHeal.Beam,.9f);
    // Forest Grell · Spore Pouch · spores. The icon: Puffball mushroom releasing spores.
    float F45CSporePouch(Casting c)=>SpMistCast(c,new(Rgb(0.5f,0.85f,0.2f),Rgb(0.78f,0.93f,0.64f),Rgb(0.25f,0.2f,0.3f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Smoke),.9f);
    // Glade Keeper · Mend · golden light. The icon: Two golden leaves around healing light.
    float F47CMend(Casting c)=>SpRayCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(1,0.85f,0.4f),Surface.Sundial,Surface.Wake,Surface.Sundial,0.5f,0f,SpFx.Leaves|SpFx.Light),SpHeal.Beam,.9f);
    // Hive Oracle · Blight · green cloud. The icon: Green pollen cloud from hive.
    float F52CBlight(Casting c)=>SpMistCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.25f,0.2f,0.3f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Smoke),.9f);
    // Dune Scorpid · Blight · black cloud. The icon: Black scorpion in toxic dark cloud.
    float F54CBlight(Casting c)=>SpMistCast(c,new(Rgb(0.14f,0.12f,0.18f),Rgb(0.61f,0.6f,0.63f),Rgb(0.5f,0.85f,0.2f),Surface.Corona,Surface.Smoke,Surface.Starburst,0.5f,0f,SpFx.Smoke),.9f);
    // Plague Hound · Rot Breath · green mist. The icon: Dog head breathing green mist.
    float F67CRotBreath(Casting c)=>SpMistCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.25f,0.2f,0.3f),Surface.Corona,Surface.Smoke,Surface.Starburst,0.5f,0f,SpFx.Smoke),.9f);
    // Restless Spirit · Mend · green wisps. The icon: Healing green wisps circling.
    float F69CMend(Casting c)=>SpRayCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.5f,0.9f,0.85f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sparks),SpHeal.Spiral,.9f);
    // Plague Walker · Blight · walker green cloud. The icon: Green zombie head in plague cloud.
    float F72CBlight(Casting c)=>SpMistCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.5f,0.85f,0.2f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Skull|SpFx.Smoke),.9f);
    // Sapling · Mend · green sparkles. The icon: Smiling sapling surrounded by green sparkles.
    float F80CMend(Casting c)=>SpRayCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.35f,0.75f,0.3f),Surface.Leaf,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Leaves|SpFx.Sparks),SpHeal.Spiral,.9f);
    // Sapling · Fresh Rain · green rain. The icon: Rain washing a small green sprout.
    float F80CFreshRain(Casting c)=>SpRayCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.15f,0.65f,0.75f),Surface.Leaf,Surface.Wake,Surface.Starburst,0.4f,0f,SpFx.Drips|SpFx.Leaves),SpHeal.Rain,.9f);
    // Bog Giant · Rot Spores · green spores. The icon: Green cloud of flying spores.
    float F83CRotSpores(Casting c)=>SpMistCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.5f,0.85f,0.2f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Smoke),.9f);
    // Moon Owl · Moon Bath · moonbeam. The icon: Moon beam on white feather.
    float F85CMoonBath(Casting c)=>SpRayCast(c,new(Rgb(0.9f,0.92f,0.96f),Rgb(0.96f,0.96f,0.98f),Rgb(0.8f,0.82f,0.95f),Surface.Sundial,Surface.Wake,Surface.Sundial,0.5f,0f,SpFx.Moon|SpFx.Feathers|SpFx.Light),SpHeal.Beam,.9f);
    // Flamewalker · Sulfur Cloud · green sulfur cloud. The icon: Green eruption from lava vent.
    float F91CSulfurCloud(Casting c)=>SpMistCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(1,0.5f,0.12f),Surface.Flame,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames),.9f);
    // Sun Priest · Mend · healing hands. The icon: Glowing hands healing small sun.
    float F96CMend(Casting c)=>SpRayCast(c,new(Rgb(1,0.85f,0.4f),Rgb(1,0.93f,0.73f),Rgb(1,0.95f,0.6f),Surface.Sundial,Surface.Wake,Surface.Sundial,0.4f,0f,SpFx.Light),SpHeal.Beam,.9f);
    // Sun Priest · Sun Bath · golden sunlight. The icon: Golden sunlight purifying a chalice.
    float F96CSunBath(Casting c)=>SpRayCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(1,0.85f,0.4f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Light),SpHeal.Beam,.9f);
}
