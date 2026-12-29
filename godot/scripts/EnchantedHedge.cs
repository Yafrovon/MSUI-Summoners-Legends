using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Forest Grell. Things found in a hedge, each with a different piece of fairy work in it.
public partial class Valley
{
    static void WorkHedge()
    {
        // The brew has eaten letters into the copper. They light from the hand down to the bowl, and go out as it empties.
        Work("kind:45:0",
            new Matter("Brew ladle",Craft.Runes,"a23cff","f0b8ff"){Cells=9,Width=.078f,Way=SX,Inner=.2f,Base="5c2f24",Metal=.5f},
            new Matter("Brew",Craft.Stream,"8cff3c","f4ffb0"){Cells=5,Width=.096f,Inner=.7f,Keeps=true,Base="3b1650",Gloss=.2f},
            new Matter("Pour",Craft.Stream,"8cff3c","f4ffb0"){Cells=5,Width=.096f,Way=-SZ,Keeps=true,Base="3b1650"},
            new Matter("Drip",Craft.Stream,"8cff3c","f4ffb0"){Cells=2,Width=.12f,Way=-SZ,Keeps=true,Base="3b1650"});
        // The peel is fungus outside and a night sky inside. The bulb glows through its comb where the spores press.
        Work("kind:45:1:Plague",
            new Matter("Peel",Craft.Stars,"8a4cff","fff2c8"){Cells=5,Width=.12f,Way=SX,Base="4a3050"},
            new Matter("Spore sac",Craft.Comb,"9cf020","f0ff90"){Cells=6,Width=.06f,Inner=.5f,Way=SZ,Base="5a4a34",Gap=.028f});
        // Its dust is moonlight. Lapped scales light from the shoulders to the hem and the hem is still being woven.
        Work("kind:45:1:Dazzle",
            new Matter("Moth wing",Craft.Scales,"4a90ff","e4f2ff"){Cells=7,Width=.072f,Inner=.3f,Base="3a3560",Second="7a5f9a",Fray=SX,Whole=.92f},
            new Matter("Moth",Craft.Stream,"4a90ff","e4f2ff"){Cells=6,Way=SX,Base="544a70"},
            new Matter("Carried weight",Craft.Storm,"b08cff","f6ecff"){Cells=4,Base="26222e"});
        // Hands of hedge root. Sap light runs down every finger and out along the string they hold.
        Work("kind:45:1:Web",
            new Matter("Hedge hand",Craft.Grain,"58f028","dcff8a"){Cells=6,Width=.078f,Way=SX,Base="33241c"},
            new Matter("Hedge leaf",Craft.Vines,"58f028","dcff8a"){Cells=3,Width=.06f,Base="2c4a22"},
            new Matter("Cradle string",Craft.Stream,"c77bff","ffffff"){Cells=6,Width=.15f,Way=SZ,Keeps=true});
        // Nobody wears it, but somebody is in it: the leather has split and what walks in it shows through the seams.
        Work("book:Fizbit",
            new Matter("Old boot",Craft.Fissure,"ff5a12","ffd060"){Cells=5,Width=.072f,Gap=.055f,Way=-SZ,Base="3a2218"},
            new Matter("Bootlace",Craft.Stream,"ff5a12","ffd060"){Cells=6,Width=.12f,Way=SZ,Keeps=true},
            new Matter("Lace round",Craft.Stream,"ff5a12","ffd060"){Cells=8,Width=.12f,Keeps=true},
            new Matter("Bow",Craft.Stream,"ff5a12","ffd060"){Cells=5,Width=.12f,Keeps=true});
        // Salt-glazed stoneware crazed all over. The stolen ward goes in at the mouth and lights the crazing downward.
        Work("book:Glib",
            new Matter("Greybeard jug",Craft.Crystal,"1ea8ff","c8f4ff"){Cells=6,Width=.054f,Gap=.025f,Way=-SZ,Base="4a3a34",Second="6e5848",Gather=(.6f,1.5f)},
            new Matter("Cork",Craft.Runes,"1ea8ff","c8f4ff"){Cells=3,Width=.084f});
        // A post that knows the wrong way everywhere. The grain is alight and the boards carry letters that burn.
        Work("book:Noggle",
            new Matter("Signpost",Craft.Grain,"18f08a","c8ffd8"){Cells=7,Width=.072f,Way=SZ,Base="3a2c22"},
            new Matter("Finger board",Craft.Runes,"18f08a","c8ffd8"){Cells=5,Width=.055f,Way=SX,Base="33261c",Fray=SX,Whole=.95f},
            new Matter("Bent footprint",Craft.Char,"18f08a","c8ffd8"){Cells=4,Keeps=true});
        // The honey is the living thing. It is a comb of light that empties from the tip as it is sucked back up.
        Work("book:Puck",
            new Matter("Honey stick",Craft.Runes,"ff9a14","ffe88a"){Cells=12,Width=.078f,Way=SX,Base="4c3018"},
            new Matter("Honey on it",Craft.Comb,"ff9a14","ffe88a"){Cells=5,Width=.072f,Gap=.033f,Inner=.8f,Way=-SX,Base="a84a08"},
            new Matter("Honey string",Craft.Stream,"ff9a14","ffe88a"){Cells=4,Width=.15f,Way=SZ,Keeps=true},
            new Matter("Honey drop",Craft.Comb,"ff9a14","ffe88a"){Cells=3,Width=.09f,Inner=.8f,Keeps=true});
        // It was never paper. The box is a piece of night folded square, and the ribbon is the only thing holding it.
        Work("book:Skritch",
            new Matter("Box",Craft.Stars,"9a4cff","fff0ff"){Cells=5,Width=.12f,Base="241038",Gather=(.8f,1.4f),Fray=-SZ,Whole=.9f},
            new Matter("Lid",Craft.Stars,"9a4cff","fff0ff"){Cells=5,Width=.12f,Base="241038",Gather=(.8f,1.4f)},
            new Matter("Spring",Craft.Storm,"ff5ad0","fff0ff"){Cells=5,Width=.096f,Way=SX},
            new Matter("Grinning head",Craft.Fissure,"ff5ad0","fff0ff"){Cells=5,Gap=.05f,Way=SX,Base="2e1a30",Keeps=true});
    }
}
