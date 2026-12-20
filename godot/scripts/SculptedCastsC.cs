using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells, the 18 voices and 18 drains: each is one of the builders in SculptedCasts.cs with the move's own look, read from
// what its icon shows. The object cast each replaced is on the shelf under the same key with "shelf:" before it.
public partial class Valley
{
    static Sculptor[] CastsCTable()=>[
        new("shelf:flat:kind:1:1:Drain","stolen spell",(v,c)=>v.F1CSpellsteal(c),0.08f),
        new("shelf:flat:kind:3:1:Roar","bark",(v,c)=>v.F3CWarYip(c),0),
        new("shelf:flat:kind:4:1:Howl","howl",(v,c)=>v.F4CHowl(c),0),
        new("shelf:flat:kind:7:1:Roar","call",(v,c)=>v.F7CDeepGrowl(c),0),
        new("shelf:flat:kind:10:1:Drain","stolen whirlwind",(v,c)=>v.F10CWindTheft(c),0.08f),
        new("shelf:flat:kind:10:2:Prison","scream",(v,c)=>v.F10CSirenShriek(c),0.1f),
        new("shelf:flat:kind:12:1:Howl","worgen howl",(v,c)=>v.F12CHowl(c),0),
        new("shelf:flat:kind:12:1:Drain","ghost-fire gaze",(v,c)=>v.F12CManhunter(c),0.08f),
        new("shelf:flat:kind:14:2:DrainLife","green spirit draw",(v,c)=>v.F14CSoulLeech(c),0.12f),
        new("shelf:flat:kind:15:1:Drain","purple grasp",(v,c)=>v.F15CMindThief(c),0.08f),
        new("shelf:flat:kind:18:2:DrainLife","purple light",(v,c)=>v.F18CNightProwl(c),0.12f),
        new("shelf:flat:kind:19:1:Roar","laugh",(v,c)=>v.F19CBellyLaugh(c),0),
        new("shelf:flat:kind:20:1:Drain","red wisps",(v,c)=>v.F20CSpiritTap(c),0.08f),
        new("shelf:flat:kind:32:1:Drain","stolen echo",(v,c)=>v.F32CEchoTheft(c),0.08f),
        new("shelf:flat:kind:33:1:Roar","silverback call",(v,c)=>v.F33CChestBeat(c),0),
        new("shelf:flat:kind:36:1:Howl","ghoul call",(v,c)=>v.F36CHowl(c),0),
        new("shelf:flat:kind:42:1:Roar","roar",(v,c)=>v.F42CMountainCall(c),0),
        new("shelf:flat:kind:45:2:DrainLife","sap draw",(v,c)=>v.F45CSapFeast(c),0.12f),
        new("shelf:flat:kind:46:1:Howl","gargoyle scream",(v,c)=>v.F46CHowl(c),0),
        new("shelf:flat:kind:51:1:Rally","shout",(v,c)=>v.F51CRally(c),0),
        new("shelf:flat:kind:52:1:Drain","purple gaze draw",(v,c)=>v.F52CMindTap(c),0.08f),
        new("shelf:flat:kind:55:1:Roar","kodo roar",(v,c)=>v.F55CHerdCall(c),0),
        new("shelf:flat:kind:58:1:Drain","slime blue orb",(v,c)=>v.F58COozeTap(c),0.08f),
        new("shelf:flat:kind:64:2:DrainLife","fiery soul draw",(v,c)=>v.F64CFlameFeed(c),0.12f),
        new("shelf:flat:kind:67:1:Howl","hound call",(v,c)=>v.F67CHowl(c),0),
        new("shelf:flat:kind:68:2:DrainLife","black grasp",(v,c)=>v.F68CEssenceTheft(c),0.12f),
        new("shelf:flat:kind:72:1:Drain","green grasp",(v,c)=>v.F72CSepticTouch(c),0.08f),
        new("shelf:flat:kind:75:1:Drain","thin air",(v,c)=>v.F75CThinAir(c),0.08f),
        new("shelf:flat:kind:78:1:Drain","gaze draw",(v,c)=>v.F78CEyeOfWind(c),0.08f),
        new("shelf:flat:kind:81:1:Roar","protector roar",(v,c)=>v.F81CForestCry(c),0),
        new("shelf:flat:kind:87:1:Drain","mocking gaze",(v,c)=>v.F87CMockery(c),0.08f),
        new("shelf:flat:kind:87:1:Howl","hyena laugh",(v,c)=>v.F87CHowl(c),0),
        new("shelf:flat:kind:88:1:Howl","tiger howl",(v,c)=>v.F88CHowl(c),0),
        new("shelf:flat:kind:92:1:Roar","wendigo roar",(v,c)=>v.F92CSnowRoar(c),0),
        new("shelf:flat:kind:94:1:Rally","berserker shout",(v,c)=>v.F94CRally(c),0),
        new("shelf:flat:kind:99:1:Drain","siphon",(v,c)=>v.F99CManaBurn(c),0.08f)];

    // Human Wizard · Spellsteal · stolen spell. The icon: Blue hand stealing a spiral from a tome.
    float F1CSpellsteal(Casting c)=>SpDrainCast(c,new(Rgb(0.2f,0.45f,0.95f),Rgb(0.64f,0.75f,0.98f),Rgb(0.9f,0.3f,0.8f),Surface.Corona,Surface.Wake,Surface.Accretion,0.5f,0f,SpFx.Runes),.9f);
    // Riverpaw Gnoll · War Yip · bark. The icon: Snarling spotted hyena barking to sky.
    float F3CWarYip(Casting c)=>SpVoiceCast(c,new(Rgb(0.7f,0.55f,0.3f),Rgb(0.86f,0.8f,0.69f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sand),false,.9f);
    // Dire Wolf · Howl · howl. The icon: Blue wolf howling under moon.
    float F4CHowl(Casting c)=>SpVoiceCast(c,new(Rgb(0.2f,0.45f,0.95f),Rgb(0.64f,0.75f,0.98f),Rgb(0.8f,0.82f,0.95f),Surface.Wave,Surface.Wake,Surface.Sundial,0.5f,0f,SpFx.Moon),false,.9f);
    // Forest Bear · Deep Growl · call. The icon: Roaring grizzly with gold breath.
    float F7CDeepGrowl(Casting c)=>SpVoiceCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Smoke,Surface.Starburst,0.5f,0f,SpFx.Smoke),false,.9f);
    // Storm Harpy · Wind Theft · stolen whirlwind. The icon: Hooked bird claw stealing a whirlpool.
    float F10CWindTheft(Casting c)=>SpDrainCast(c,new(Rgb(0.5f,0.45f,0.95f),Rgb(0.78f,0.75f,0.98f),Rgb(0.9f,0.3f,0.8f),Surface.Corona,Surface.Wake,Surface.Accretion,0.5f,0f,SpFx.Feathers),.9f);
    // Storm Harpy · Siren Shriek · scream. The icon: Screaming bird radiating circles.
    float F10CSirenShriek(Casting c)=>SpVoiceCast(c,new(Rgb(1,0.85f,0.4f),Rgb(1,0.93f,0.73f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Runes|SpFx.Light),true,1.2f);
    // Feral Worgen · Howl · worgen howl. The icon: Black werewolf howling into eclipse.
    float F12CHowl(Casting c)=>SpVoiceCast(c,new(Rgb(0.14f,0.12f,0.18f),Rgb(0.61f,0.6f,0.63f),Rgb(0.55f,0.3f,0.85f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Moon),false,.9f);
    // Feral Worgen · Manhunter · ghost-fire gaze. The icon: Glowing wolf eyes trailing ghost fire.
    float F12CManhunter(Casting c)=>SpDrainCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(0.5f,0.9f,0.85f),Surface.Iris,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames|SpFx.Eye|SpFx.Smoke),.9f);
    // Felhound Keeper · Soul Leech · green spirit draw. The icon: Green tongues pulling out a spirit.
    float F14CSoulLeech(Casting c)=>SpDrainCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.5f,0.9f,0.85f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Smoke),1.2f);
    // Dreadlord · Mind Thief · purple grasp. The icon: Demonic purple hand gripping a glowing brain.
    float F15CMindThief(Casting c)=>SpDrainCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(1,0.85f,0.4f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sparks),.9f);
    // Jungle Stalker · Night Prowl · purple light. The icon: Purple stalking panther trailing red light.
    float F18CNightProwl(Casting c)=>SpDrainCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(0.9f,0.18f,0.14f),Surface.Corona,Surface.Wake,Surface.Sundial,0.5f,0f,SpFx.Light),1.2f);
    // Ogre Brute · Belly Laugh · laugh. The icon: Laughing tusked ogre with sonic rings.
    float F19CBellyLaugh(Casting c)=>SpVoiceCast(c,new(Rgb(0.5f,0.65f,0.85f),Rgb(0.78f,0.84f,0.93f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Notes),false,.9f);
    // Thorn Satyr · Spirit Tap · red wisps. The icon: Red horn drinking glowing spirit wisps.
    float F20CSpiritTap(Casting c)=>SpDrainCast(c,new(Rgb(0.9f,0.18f,0.14f),Rgb(0.96f,0.63f,0.61f),Rgb(0.5f,0.9f,0.85f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sparks),.9f);
    // Lost Banshee · Echo Theft · stolen echo. The icon: Pale ghost sucking in music notes.
    float F32CEchoTheft(Casting c)=>SpDrainCast(c,new(Rgb(0.8f,0.9f,0.9f),Rgb(0.91f,0.96f,0.96f),Rgb(0.5f,0.9f,0.85f),Surface.Corona,Surface.Smoke,Surface.Starburst,0.5f,0f,SpFx.Notes|SpFx.Smoke),.9f);
    // Jungle Silverback · Chest Beat · silverback call. The icon: Silver gorilla pounding chest.
    float F33CChestBeat(Casting c)=>SpVoiceCast(c,new(Rgb(0.75f,0.78f,0.85f),Rgb(0.89f,0.9f,0.93f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Leaves),false,.9f);
    // Grave Ghoul · Howl · ghoul call. The icon: Ghoul shrieking with toxic breath.
    float F36CHowl(Casting c)=>SpVoiceCast(c,new(Rgb(0.5f,0.85f,0.2f),Rgb(0.78f,0.93f,0.64f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Smoke,Surface.Starburst,0.5f,0f,SpFx.Smoke),false,.9f);
    // Cliff Giant · Mountain Call · roar. The icon: Roaring living mountain.
    float F42CMountainCall(Casting c)=>SpVoiceCast(c,new(Rgb(0.75f,0.62f,0.4f),Rgb(0.89f,0.83f,0.73f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Rocks),false,.9f);
    // Forest Grell · Sap Feast · sap draw. The icon: Fanged leaf drinking a red drop.
    float F45CSapFeast(Casting c)=>SpDrainCast(c,new(Rgb(0.9f,0.18f,0.14f),Rgb(0.96f,0.63f,0.61f),Rgb(0.35f,0.75f,0.3f),Surface.Leaf,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Leaves),1.2f);
    // Stone Gargoyle · Howl · gargoyle scream. The icon: Screaming gargoyle head with purple moonlight.
    float F46CHowl(Casting c)=>SpVoiceCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Moon|SpFx.Rocks),false,.9f);
    // Swarm Gladiator · Rally · shout. The icon: Bronze insect gladiator shouting in red.
    float F51CRally(Casting c)=>SpVoiceCast(c,new(Rgb(0.75f,0.5f,0.25f),Rgb(0.89f,0.78f,0.66f),Rgb(0.9f,0.18f,0.14f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sparks),false,.9f);
    // Hive Oracle · Mind Tap · purple gaze draw. The icon: Glowing purple eye with swirling energy.
    float F52CMindTap(Casting c)=>SpDrainCast(c,new(Rgb(0.6f,0.3f,0.85f),Rgb(0.82f,0.69f,0.93f),Rgb(1,0.85f,0.4f),Surface.Iris,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Eye),.9f);
    // Plains Kodo · Herd Call · kodo roar. The icon: Roaring armored rhino.
    float F55CHerdCall(Casting c)=>SpVoiceCast(c,new(Rgb(0.5f,0.65f,0.85f),Rgb(0.78f,0.84f,0.93f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Sand),false,.9f);
    // Alchemist Slime · Ooze Tap · slime blue orb. The icon: Slime tentacle absorbing a blue orb.
    float F58COozeTap(Casting c)=>SpDrainCast(c,new(Rgb(0.2f,0.45f,0.95f),Rgb(0.64f,0.75f,0.98f),Rgb(0.9f,0.3f,0.8f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Drips),.9f);
    // Cinder Imp · Flame Feed · fiery soul draw. The icon: Imp drinking fiery soul.
    float F64CFlameFeed(Casting c)=>SpDrainCast(c,new(Rgb(1,0.5f,0.12f),Rgb(1,0.78f,0.6f),Rgb(0.5f,0.9f,0.85f),Surface.Flame,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Flames),1.2f);
    // Plague Hound · Howl · hound call. The icon: Green hound howling fumes.
    float F67CHowl(Casting c)=>SpVoiceCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.5f,0.85f,0.2f),Surface.Wave,Surface.Smoke,Surface.Starburst,0.5f,0f,SpFx.Smoke),false,.9f);
    // Wandering Shade · Essence Theft · black grasp. The icon: Black hands catching white spirit.
    float F68CEssenceTheft(Casting c)=>SpDrainCast(c,new(Rgb(0.14f,0.12f,0.18f),Rgb(0.61f,0.6f,0.63f),Rgb(0.9f,0.92f,0.96f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Smoke),1.2f);
    // Plague Walker · Septic Touch · green grasp. The icon: Green skeletal hand reaching.
    float F72CSepticTouch(Casting c)=>SpDrainCast(c,new(Rgb(0.3f,0.8f,0.25f),Rgb(0.69f,0.91f,0.66f),Rgb(0.9f,0.3f,0.8f),Surface.Corona,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Skull),.9f);
    // Peak Drake · Thin Air · thin air. The icon: Mountain air spiraling inward.
    float F75CThinAir(Casting c)=>SpDrainCast(c,new(Rgb(0.7f,0.9f,0.95f),Rgb(0.86f,0.96f,0.98f),Rgb(0.75f,0.62f,0.4f),Surface.Corona,Surface.Slipstream,Surface.Starburst,0.5f,0f,SpFx.Rocks),.9f);
    // Tempest · Eye of Wind · gaze draw. The icon: Spiral eye of a hurricane.
    float F78CEyeOfWind(Casting c)=>SpDrainCast(c,new(Rgb(0.7f,0.9f,0.95f),Rgb(0.86f,0.96f,0.98f),Rgb(0.9f,0.3f,0.8f),Surface.Iris,Surface.Slipstream,Surface.Accretion,0.5f,0f,SpFx.Eye),.9f);
    // Ancient Protector · Forest Cry · protector roar. The icon: Ancient tree with roaring face.
    float F81CForestCry(Casting c)=>SpVoiceCast(c,new(Rgb(0.5f,0.65f,0.85f),Rgb(0.78f,0.84f,0.93f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Leaves),false,.9f);
    // Laughing Hyena · Mockery · mocking gaze. The icon: Laughing hyena with spiral eyes.
    float F87CMockery(Casting c)=>SpDrainCast(c,new(Rgb(0.95f,0.65f,0.2f),Rgb(0.98f,0.84f,0.64f),Rgb(0.9f,0.3f,0.8f),Surface.Iris,Surface.Wake,Surface.Accretion,0.5f,0f,SpFx.Eye),.9f);
    // Laughing Hyena · Howl · hyena laugh. The icon: Spotted hyena laughing.
    float F87CHowl(Casting c)=>SpVoiceCast(c,new(Rgb(0.7f,0.55f,0.3f),Rgb(0.86f,0.8f,0.69f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Notes),false,.9f);
    // Jungle Tiger · Howl · tiger howl. The icon: Gold black stripe tiger head howling.
    float F88CHowl(Casting c)=>SpVoiceCast(c,new(Rgb(1,0.8f,0.25f),Rgb(1,0.91f,0.66f),Rgb(0.14f,0.12f,0.18f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Leaves),false,.9f);
    // Alpine Wendigo · Snow Roar · wendigo roar. The icon: Roaring white horned beast.
    float F92CSnowRoar(Casting c)=>SpVoiceCast(c,new(Rgb(0.9f,0.92f,0.96f),Rgb(0.96f,0.96f,0.98f),Rgb(1,0.85f,0.45f),Surface.Wave,Surface.Wake,Surface.Starburst,0.5f,0f,SpFx.Snow),false,.9f);
    // Berserker · Rally · berserker shout. The icon: Red berserker shouting with fire aura.
    float F94CRally(Casting c)=>SpVoiceCast(c,new(Rgb(0.9f,0.18f,0.14f),Rgb(0.96f,0.63f,0.61f),Rgb(1,0.5f,0.12f),Surface.Wave,Surface.Flame,Surface.Starburst,0.5f,0f,SpFx.Flames),false,.9f);
    // Spellbreaker · Mana Burn · siphon. The icon: Arcane energy draining into a gauntlet.
    float F99CManaBurn(Casting c)=>SpDrainCast(c,new(Rgb(0.5f,0.65f,0.85f),Rgb(0.78f,0.84f,0.93f),Rgb(0.9f,0.3f,0.8f),Surface.ThunderSigil,Surface.Wake,Surface.ThunderSigil,0.5f,0f,SpFx.Runes),.9f);
}
