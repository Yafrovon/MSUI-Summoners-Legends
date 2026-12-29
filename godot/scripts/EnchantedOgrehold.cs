using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Ogre Brute. Big simple things that somebody cleverer enchanted.
public partial class Valley
{
    static void WorkOgrehold()
    {
        // The wrong stump: it was asleep. Its face lights first, then every root that comes out of the ground.
        Work("kind:19:1:Dig",
            new Matter("Great stump",Craft.Grain,"40e020","f0ff80"){Cells=9,Width=.05f,Gap=.05f,Way=SZ,Base="281c14"},
            new Matter("Heaved turf",Craft.Fissure,"40e020","f0ff80"){Cells=3,Gap=.06f,Base="2c2014"});
        // The laugh is written round the hoops and chases itself.
        Work("kind:19:1:Roar",
            new Matter("Laughing hoop",Craft.Runes,"ff7a08","ffe860"){Cells=8,Width=.06f,Gap=.025f,Inner=.08f,Base="2c1008",Beat=9});
        // Scrap that agreed to be armour. The rivet light runs from plate to plate through the lacing.
        Work("book:Ogg",
            new Matter("Patch",Craft.Fissure,"38a0ff","d8f4ff"){Cells=4,Gap=.05f,Base="24242e"},
            new Matter("Lacing",Craft.Stream,"38a0ff","d8f4ff"){Cells=4,Width=.14f,Way=SZ,Base="3c3020"},
            new Matter("Guard rope",Craft.Stream,"38a0ff","d8f4ff"){Cells=7,Width=.12f,Way=SZ,Keeps=true},
            new Matter("Guard plate",Craft.Crystal,"38a0ff","d8f4ff"){Cells=4,Gap=.05f,Base="24242e",Keeps=true});
    }
}
