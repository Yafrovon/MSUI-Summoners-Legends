using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Scarlet Champion. Parade gear that was blessed too often.
public partial class Valley
{
    static void WorkCrusade()
    {
        // The ram is in the shoulder. Fire comes up between the plates and out along the horns before he runs.
        Work("catalog:Scarlet Champion:2:Shoulder Check",
            new Matter("Lame rim",Craft.Stream,"ff5010","ffd860"){Cells=4,Width=.12f,Base="5a3a10"},
            new Matter("Lame",Craft.Fissure,"ff2a10","ffb850"){Cells=2.4f,Width=.055f,Gap=.03f,Inner=.18f,Base="3c0a12"},
            new Matter("Boss spike",Craft.Stream,"ff5010","ffd860"){Cells=3,Width=.1f,Way=SZ,Base="5a4a30"},
            new Matter("Boss",Craft.Runes,"ff5010","ffd860"){Cells=4,Width=.07f,Gap=.03f,Base="5a3a10"},
            new Matter("Ram horn",Craft.Grain,"ff5010","ffd860"){Cells=5,Width=.06f,Gap=.04f,Base="4a3c28"},
            new Matter("Spent plate",Craft.Char,"ff2a10","ffb850"){Cells=3,Gap=.08f,Base="3c0a12",Keeps=true});
        // Each ring was closed with a prayer. The rail hands the light down ring to ring and the blade parts them.
        Work("catalog:Scarlet Champion:2:Split Mail",
            new Matter("Link",Craft.Stream,"1088f0","c8ecff"){Cells=2.5f,Width=.08f,Inner=.12f,Way=-SZ,Base="4a3a1c"},
            new Matter("Rail",Craft.Runes,"28b0ff","e8faff"){Cells=9,Width=.085f,Way=SZ,Base="2c2018"},
            new Matter("Hooked edge",Craft.Crystal,"28b0ff","e8faff"){Cells=4,Gap=.06f,Way=SZ,Base="1c3450"});
        // A carpet that knows a procession is coming. The sun woven in it rises along the pile as it unrolls.
        Work("book:Bastian",
            new Matter("Roll layer",Craft.Weave,"ffb010","fff4a0"){Cells=6,Width=.06f,Gap=.03f,Base="5a0c18"},
            new Matter("Roll hem",Craft.Runes,"ffb010","fff4a0"){Cells=6,Width=.08f,Base="5a3a10"},
            new Matter("Roll pin",Craft.Stream,"ffb010","fff4a0"){Cells=2,Width=.12f,Base="4a2c10"},
            new Matter("Gold hem",Craft.Stream,"ffb010","fff4a0"){Cells=2.5f,Width=.11f,Way=SX,Base="5a3a10"},
            new Matter("Woven sun",Craft.Stream,"ffb010","fff4a0"){Cells=2.5f,Width=.12f,Way=SZ,Base="6a3a08"},
            new Matter("Lozenge",Craft.Vines,"ff2040","ffb0a0"){Cells=2.5f,Width=.08f,Base="3a0612"});
        // Spring steel with a storm wound into it. Every turn holds a little more until the plate lets go.
        Work("book:Conradin",
            new Matter("Spring steel",Craft.Storm,"ff2410","ffb850"){Cells=2,Width=.07f,Inner=.12f,Base="2c2620"},
            new Matter("Footplate",Craft.Runes,"ff3828","ffd8a0"){Cells=6,Width=.07f,Gap=.03f,Inner=.25f,Base="2c282a"},
            new Matter("Strut",Craft.Stream,"ff3828","ffd8a0"){Cells=6,Width=.1f,Way=SZ,Base="2c282a"},
            new Matter("Cuff",Craft.Runes,"ff3828","ffd8a0"){Cells=8,Width=.08f,Base="4a4438"},
            new Matter("Leaf spring",Craft.Fissure,"ff3828","ffd8a0"){Cells=4,Width=.055f,Gap=.05f,Base="4a4438",Keeps=true});
        // Bells cast with a night in them. You can see the stars in the bronze when the clapper wakes it.
        Work("book:Gervais",
            new Matter("Bell band",Craft.Runes,"a040ff","f4d8ff"){Cells=9,Width=.085f,Base="3a2a4c"},
            new Matter("Bell rune",Craft.Stream,"d080ff","fff0ff"){Cells=2,Width=.15f,Base="3a2a4c",Keeps=true},
            new Matter("Bell",Craft.Stars,"8a30ff","f8e0ff"){Cells=4.5f,Width=.11f,Way=SZ,Base="221038"},
            new Matter("Clapper head",Craft.Char,"d080ff","fff0ff"){Cells=3,Gap=.08f,Base="3a2a4c"},
            new Matter("Clapper stem",Craft.Stream,"a040ff","f4d8ff"){Cells=4,Width=.12f,Way=-SZ,Base="2a2430"},
            new Matter("Night ring",Craft.Storm,"8a30ff","f8e0ff"){Cells=5,Width=.08f,Keeps=true,Base="221038"});
    }
}
