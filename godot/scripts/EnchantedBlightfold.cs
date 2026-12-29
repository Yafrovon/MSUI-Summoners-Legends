using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Plague Walker. Rot that has learned manners.
public partial class Valley
{
    static void WorkBlightfold()
    {
        // Company plate from a cursed house. The pattern on the china is alive and warms when somebody is fed.
        Work("book:Merry",
            new Matter("Old plate",Craft.Vines,"ff9a18","fff0a0"){Cells=6,Width=.05f,Gap=.025f,Inner=.25f,Base="4c4438"},
            new Matter("Fork",Craft.Runes,"ff9a18","fff0a0"){Cells=11,Width=.08f,Way=SZ,Base="4a3010"},
            new Matter("Knife",Craft.Stream,"ff9a18","fff0a0"){Cells=8,Width=.07f,Inner=.2f,Way=SZ,Base="54482e"},
            new Matter("Warm morsel",Craft.Char,"ff9a18","fff0a0"){Cells=3,Gap=.08f,Base="5a2408",Keeps=true});
        // Mushrooms that light the way down. Violet stands in the gills and passes round the ring from cap to cap.
        Work("book:Barnaby",
            new Matter("Wound puffball",Craft.Char,"b040ff","f4c8ff"){Cells=4,Gap=.065f,Base="28143c"},
            new Matter("Fairy ring",Craft.Grain,"b040ff","f4c8ff"){Cells=3,Width=.06f,Gap=.03f,Way=SZ,Base="28143c",Keeps=true},
            new Matter("Bracket",Craft.Frost,"d058ff","ffe0ff"){Cells=5,Width=.06f,Gap=.03f,Base="3c1c50",Keeps=true});
    }
}
