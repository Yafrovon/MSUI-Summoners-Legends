using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Clockwork Walker. Brass with arcane current in it. What turns the wheels is never steam alone.
public partial class Valley
{
    static void WorkClockyard()
    {
        // The hour is a charge. It climbs the case letter by letter and leaves by the bird.
        Work("kind:40:0",
            new Matter("Cuckoo clock",Craft.Runes,"10d8ff","d0ffff"){Cells=7,Width=.065f,Gap=.02f,Inner=.2f,Way=SZ,Base="2c1c14",Second="4a3020"},
            new Matter("Iron cuckoo",Craft.Storm,"10d8ff","d0ffff"){Cells=5,Width=.05f,Inner=.15f,Way=SX,Base="12243a"},
            new Matter("Lazy tongs",Craft.Stream,"10d8ff","d0ffff"){Cells=5,Width=.1f,Way=SX},
            new Matter("Clock hand",Craft.Stream,"10d8ff","d0ffff"){Cells=2,Width=.2f},
            new Matter("Clock door",Craft.Runes,"10d8ff","d0ffff"){Cells=2},
            new Matter("Pine cone weight",Craft.Scales,"10d8ff","d0ffff"){Cells=5,Way=SZ});
        // It digs with heat. The drill is white hot at the point and the run it leaves behind smoulders.
        Work("kind:40:1:Dig",
            new Matter("Clockwork mole",Craft.Traces,"ff7a10","ffe080"){Cells=8,Way=SX,Base="4a3016",Metal=.5f},
            new Matter("Mole's drill",Craft.Stream,"ff4a08","ffe080"){Cells=5,Width=.13f,Inner=.6f,Way=SX,Base="38302e"},
            new Matter("Winding key",Craft.Runes,"ff7a10","ffe080"){Cells=3},
            new Matter("Mole run",Craft.Fissure,"ff5a10","ffc850"){Cells=4,Gap=.06f,Way=SX,Base="2e1c10",Keeps=true});
        // Every mark on the handle is a torque rune and they light one by one as it tightens on him.
        Work("kind:40:1:Bash",
            new Matter("Monkey wrench",Craft.Runes,"30ff90","e0ffd0"){Cells=11,Width=.07f,Way=SZ,Base="22282e",Metal=.5f},
            new Matter("Moving jaw",Craft.Fissure,"30ff90","e0ffd0"){Cells=4,Gap=.05f,Base="22282e"},
            new Matter("Knurled screw",Craft.Weave,"30ff90","e0ffd0"){Cells=4},
            new Matter("Shed cog",Craft.Runes,"30ff90","e0ffd0"){Cells=4,Keeps=true,Base="4a3416"});
        // Fish because they swim: light runs down the scales to the tail and pushes.
        Work("kind:40:1:Volley",
            new Matter("Tin fish",Craft.Scales,"20f0b0","f0ffc0"){Cells=8,Width=.07f,Inner=.5f,Way=-SX,Base="10302c",Keeps=true},
            new Matter("Tool chest",Craft.Grain,"ff5a28","ffd080"){Cells=8,Way=SX,Base="42140e"},
            new Matter("Chest tray",Craft.Runes,"ff5a28","ffd080"){Cells=7,Way=SX,Base="42140e"},
            new Matter("Tray arm",Craft.Stream,"ff5a28","ffd080"){Cells=5,Width=.12f,Way=SZ});
        // The gauge is the only thing holding it. Pressure shows as red light behind every seam until the pipe goes.
        Work("book:Hotshot",
            new Matter("Pressure gauge",Craft.Fissure,"ff2808","ffb030"){Cells=8,Gap=.05f,Way=SZ,Base="44301a"},
            new Matter("Needle",Craft.Stream,"ff2808","ffe060"){Cells=2,Width=.25f,Keeps=true},
            new Matter("Loose pipe",Craft.Stream,"ff3a08","ffc040"){Cells=3,Width=.12f,Inner=.6f,Way=SX,Base="3c1a10"},
            new Matter("Torn end",Craft.Char,"ff2808","ffb030"){Cells=4,Gap=.09f,Keeps=true});
        // The rails are laid by the light that runs ahead. The engine is a furnace with a boiler round it.
        Work("book:Cogsworth",
            new Matter("Rail",Craft.Runes,"28b0ff","d8f6ff"){Cells=5,Width=.06f,Base="2a2220"},
            new Matter("Coal engine",Craft.Char,"ff6a10","ffe080"){Cells=9,Width=.055f,Gap=.045f,Inner=.2f,Way=SX,Base="12302a",Second="1c4a3c"},
            new Matter("Engine wheel",Craft.Stream,"ff6a10","ffe080"){Cells=3,Width=.12f},
            new Matter("Crank rod",Craft.Stream,"ff6a10","ffe080"){Cells=5,Width=.14f,Way=SX},
            new Matter("Load of time",Craft.Stars,"28b0ff","e8fbff"){Cells=5,Base="0c2c50",Keeps=true});
        // The blow goes into the pot and comes out as shelter. Gold lattice opens rib by rib.
        Work("book:Sparky",
            new Matter("Pressure pot",Craft.Fissure,"ff8a10","fff080"){Cells=6,Gap=.055f,Way=SZ,Base="3a1e12"},
            new Matter("Safety valve",Craft.Stream,"ff8a10","fff080"){Cells=4,Width=.12f,Way=SZ},
            new Matter("Brass parasol",Craft.Weave,"ffb818","fff4a0"){Cells=9,Width=.07f,Inner=.45f,Base="5a3c14",Keeps=true},
            new Matter("Parasol stick",Craft.Stream,"ffb818","fff4a0"){Cells=4,Width=.14f,Way=SZ,Keeps=true});
        // Rust that eats time. It is violet where it is feeding, and it feeds along the teeth.
        Work("book:Rivnut",
            new Matter("Works frame",Craft.Runes,"a040ff","f0c0ff"){Cells=8,Way=SZ,Base="1e1a24"},
            new Matter("Train wheel",Craft.Char,"a040ff","f0c0ff"){Cells=6,Gap=.05f,Base="4a3018",Beat=7},
            new Matter("Mainspring",Craft.Storm,"a040ff","f0c0ff"){Cells=6,Width=.1f,Base="181c30"},
            new Matter("Walker's own gear",Craft.Traces,"28c8ff","d8f8ff"){Cells=4,Width=.08f,Base="122a48"},
            new Matter("Rust",Craft.Char,"a040ff","f0c0ff"){Cells=3,Gap=.06f,Keeps=true});
    }
}
