using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Scarlet Commander. Orders of the Crusade, enforced by the things themselves.
public partial class Valley
{
    static void WorkHighcommand()
    {
        // White steel that was quenched in the font. Cold light keeps to the rivets, then the whole collar takes it.
        Work("catalog:Scarlet Commander:2:Brace",
            new Matter("Lame light",Craft.Stream,"18b8ff","e8fcff"){Cells=4,Width=.13f,Base="1c4058",Keeps=true},
            new Matter("Lame edge",Craft.Stream,"18b8ff","e8fcff"){Cells=4,Width=.1f,Base="5a4420"},
            new Matter("Gorget lame",Craft.Frost,"18b8ff","e8fcff"){Cells=2.4f,Width=.055f,Inner=.2f,Way=SZ,Base="4c586c",Keeps=true},
            new Matter("Clasp stone",Craft.Crystal,"2070ff","d0e4ff"){Cells=3,Gap=.07f,Base="0c2450",Keeps=true},
            new Matter("Clasp",Craft.Runes,"18b8ff","e8fcff"){Cells=3,Width=.09f,Base="5a4420"},
            new Matter("Bib point",Craft.Frost,"18b8ff","e8fcff"){Cells=4,Width=.06f,Way=-SZ,Base="4c586c"});
        // Blood wax that never set. It is hot to the heart and what is pressed in it is law.
        Work("book:Roderic",
            new Matter("Wax body",Craft.Fissure,"ff2410","ffc050"){Cells=6,Width=.05f,Gap=.035f,Inner=.14f,Way=SZ,Base="5a0614",Keeps=true},
            new Matter("Baton band",Craft.Runes,"ffa010","fff0a0"){Cells=4,Width=.08f,Base="5a3a10"},
            new Matter("Baton",Craft.Fissure,"ff2410","ffc050"){Cells=3,Width=.06f,Gap=.04f,Way=-SZ,Base="4a0610"},
            new Matter("Melting end",Craft.Stream,"ff5a10","ffe880"){Cells=3,Width=.12f,Inner=.5f,Way=-SZ,Base="6a1408",Keeps=true},
            new Matter("Ribbon",Craft.Vines,"ff2838","ffb0a0"){Cells=3,Width=.07f,Way=-SZ,Base="4a0814"},
            new Matter("Signet handle",Craft.Runes,"ffa010","fff0a0"){Cells=5,Width=.075f,Gap=.025f,Way=-SZ,Base="2c1c1a"},
            new Matter("Signet",Craft.Runes,"ffa010","fff0a0"){Cells=6,Width=.07f,Gap=.025f,Base="5a3a10"},
            new Matter("Crest ring",Craft.Runes,"ffa010","fff0a0"){Cells=11,Width=.09f,Base="6a4410",Keeps=true},
            new Matter("Crest",Craft.Stream,"ffa010","fff0a0"){Cells=4,Width=.1f,Way=SZ,Base="6a4410",Keeps=true});
        // The lances carry the order and the road is in the shaft. White runs up to the head and out at the point.
        Work("book:Edmund",
            new Matter("Shaft band",Craft.Runes,"ffa818","fff4b0"){Cells=3,Width=.1f,Base="5a3c14"},
            new Matter("Shaft",Craft.Stream,"50a0ff","f0f8ff"){Cells=4,Width=.12f,Way=SZ,Base="38485c"},
            new Matter("Lance head",Craft.Crystal,"50a0ff","f0f8ff"){Cells=4,Gap=.05f,Way=SZ,Base="2c4468"},
            new Matter("Lance boss",Craft.Runes,"ffa818","fff4b0"){Cells=3,Width=.09f,Gap=.04f,Base="5a3c14"},
            new Matter("Hoist star",Craft.Stream,"ffa818","fff4b0"){Cells=2,Width=.14f,Base="6a4a14",Keeps=true},
            new Matter("Penalty heart",Craft.Fissure,"a030ff","f0b0ff"){Cells=3,Gap=.08f,Base="2a1038"},
            new Matter("Penalty hook",Craft.Fissure,"a030ff","f0b0ff"){Cells=3,Width=.08f,Base="2a1038"});
        // A horse of blown weather. The wind goes through its flesh from the breast to the tail and it wears its gold over that.
        Work("book:Baldwin",
            new Matter("Barrel",Craft.Stream,"10e898","e8fff0"){Cells=5,Width=.06f,Inner=.3f,Way=-SX,Base="0c3c2c"},
            new Matter("Quarters",Craft.Stream,"10e898","e8fff0"){Cells=3,Width=.06f,Inner=.3f,Base="0c3c2c"},
            new Matter("Breast",Craft.Stream,"10e898","e8fff0"){Cells=3,Width=.06f,Inner=.3f,Base="0c3c2c"},
            new Matter("Neck thread",Craft.Stream,"60ffc0","f8fff8"){Cells=3,Width=.12f,Base="2c7a58",Keeps=true},
            new Matter("Neck",Craft.Stream,"10e898","e8fff0"){Cells=4,Width=.06f,Inner=.3f,Way=SZ,Base="0c3c2c"},
            new Matter("Head edge",Craft.Stream,"10e898","e8fff0"){Cells=3,Width=.12f,Keeps=true},
            new Matter("Head sigil",Craft.Stream,"10e898","e8fff0"){Cells=2,Width=.12f,Keeps=true},
            new Matter("Head",Craft.Stream,"10e898","e8fff0"){Cells=3,Width=.06f,Inner=.3f,Base="104838"},
            new Matter("Jaw",Craft.Stream,"10e898","e8fff0"){Cells=2,Width=.08f,Base="0c3c2c"},
            new Matter("Thigh",Craft.Stream,"10e898","e8fff0"){Cells=3,Width=.08f,Way=-SZ,Base="0c3c2c"},
            new Matter("Forearm",Craft.Stream,"10e898","e8fff0"){Cells=2,Width=.1f,Way=-SZ,Base="0c3c2c"},
            new Matter("Cannon",Craft.Stream,"10e898","e8fff0"){Cells=2,Width=.1f,Way=-SZ,Base="0c3c2c"},
            new Matter("Mane lock",Craft.Stream,"60ffc0","f8fff8"){Cells=4,Width=.1f,Inner=.4f,Base="1c5c44",Keeps=true},
            new Matter("Tail lock",Craft.Stream,"60ffc0","f8fff8"){Cells=5,Width=.1f,Inner=.4f,Base="1c5c44",Keeps=true},
            new Matter("Chanfron",Craft.Runes,"ffa818","fff4b0"){Cells=4,Width=.07f,Gap=.025f,Base="5a3c10"},
            new Matter("Crinet plate",Craft.Runes,"ffa818","fff4b0"){Cells=3,Width=.08f,Base="5a3c10"},
            new Matter("Peytral",Craft.Runes,"ffa818","fff4b0"){Cells=5,Width=.07f,Gap=.025f,Base="5a3c10"},
            new Matter("Saddle cloth",Craft.Weave,"60ffc0","f8fff8"){Cells=4,Width=.07f,Base="2c5c4c"},
            new Matter("Hoof",Craft.Char,"ffa818","fff4b0"){Cells=2,Gap=.08f,Base="5a3c10",Keeps=true});
        // A gauntlet with someone's oath in it. Gold fills the seams from the cuff to the fingertips and the hand closes on it.
        Work("book:Leofric",
            new Matter("Cuff plate",Craft.Vines,"ffa010","fff4b8"){Cells=3,Width=.06f,Inner=.2f,Way=SZ,Base="5a5448"},
            new Matter("Cuff hem",Craft.Runes,"ffa010","fff4b8"){Cells=3,Width=.1f,Base="5a3c10"},
            new Matter("Wrist lame",Craft.Runes,"ffa010","fff4b8"){Cells=7,Width=.075f,Gap=.025f,Base="4c4840"},
            new Matter("Back plate",Craft.Vines,"ffa010","fff4b8"){Cells=3,Width=.06f,Inner=.2f,Way=SZ,Base="5a5448"},
            new Matter("Boss ray",Craft.Stream,"ffa010","fff4b8"){Cells=2,Width=.13f,Base="6a4810",Keeps=true},
            new Matter("Boss",Craft.Crystal,"ffa010","fff4b8"){Cells=3,Gap=.07f,Base="5a3008",Keeps=true},
            new Matter("Knuckle",Craft.Char,"ffa010","fff4b8"){Cells=2.5f,Gap=.08f,Base="5a3c10"},
            new Matter("Finger plate",Craft.Vines,"ffa010","fff4b8"){Cells=2.5f,Width=.07f,Way=SZ,Base="5a5448"},
            new Matter("Finger joint",Craft.Char,"ffa010","fff4b8"){Cells=2.5f,Gap=.08f,Base="5a3c10"},
            new Matter("Fingertip",Craft.Stream,"ffa010","fff4b8"){Cells=2.5f,Width=.1f,Way=SZ,Base="5a5448"},
            new Matter("Thumb joint",Craft.Char,"ffa010","fff4b8"){Cells=2.5f,Gap=.08f,Base="5a3c10"},
            new Matter("Thumb",Craft.Vines,"ffa010","fff4b8"){Cells=2.5f,Width=.07f,Way=SZ,Base="5a5448"},
            new Matter("Last life",Craft.Stream,"ffa010","fff4b8"){Cells=4,Width=.1f,Inner=.5f,Keeps=true});
        // Iron that keeps accounts. What is owed runs down the post in red and what is due burns violet along the beam.
        Work("book:Mortimer",
            new Matter("Foot step",Craft.Fissure,"ff1848","ffa0a8"){Cells=5,Width=.055f,Gap=.03f,Base="1c1822"},
            new Matter("Post brace",Craft.Fissure,"ff1848","ffa0a8"){Cells=5,Width=.06f,Way=SZ,Base="221e2c"},
            new Matter("Post ring",Craft.Runes,"ff1848","ffa0a8"){Cells=5,Width=.1f,Base="3a0c1c"},
            new Matter("Post",Craft.Runes,"ff1848","ffa0a8"){Cells=13,Width=.085f,Way=-SZ,Base="221e2c"},
            new Matter("Fulcrum eye",Craft.Crystal,"a040ff","f0d0ff"){Cells=3,Gap=.08f,Base="28104c",Keeps=true},
            new Matter("Fulcrum",Craft.Runes,"ff1848","ffa0a8"){Cells=4,Width=.08f,Gap=.03f,Base="3a0c1c"},
            new Matter("Beam arm",Craft.Runes,"a040ff","f0d0ff"){Cells=9,Width=.075f,Gap=.02f,Base="28242e"},
            new Matter("Beam inlay",Craft.Stream,"a040ff","f0d0ff"){Cells=6,Width=.1f,Base="4a2c70",Keeps=true},
            new Matter("Needle",Craft.Crystal,"a040ff","f0d0ff"){Cells=4,Gap=.05f,Way=SZ,Base="3a1c5c",Keeps=true},
            new Matter("Pan bowl",Craft.Fissure,"a040ff","f0d0ff"){Cells=5,Width=.055f,Gap=.035f,Base="221e2c"},
            new Matter("Pan rim",Craft.Runes,"ff1848","ffa0a8"){Cells=9,Width=.09f,Base="3a0c1c"},
            new Matter("Weight body",Craft.Char,"ff1848","ffa0a8"){Cells=3,Gap=.07f,Base="1c1822"},
            new Matter("Debt hook",Craft.Fissure,"ff1848","ffa0a8"){Cells=3,Width=.08f,Base="3a0c1c",Keeps=true});
    }
}
