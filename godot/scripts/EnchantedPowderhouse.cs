using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Dwarf Rifleman. Dwarf ironwork with forge fire and runes in it.
public partial class Valley
{
    static void WorkPowderhouse()
    {
        // Every plate of the great lock was struck with a word. They light from the breech forward and the ball takes the lot.
        Work("catalog:Dwarf Rifleman:1:Flintlock",
            new Matter("Lame edge",Craft.Stream,"ff7a10","ffe890"){Cells=5,Width=.12f,Way=SZ,Base="5a3014"},
            new Matter("Lame",Craft.Runes,"ff7a10","ffe890"){Cells=2.4f,Width=.07f,Gap=.03f,Inner=.2f,Base="2a3038"},
            new Matter("Collar",Craft.Runes,"ff7a10","ffe890"){Cells=3,Width=.09f,Base="5a3014"},
            new Matter("Lead",Craft.Char,"ff7a10","ffe890"){Cells=3,Gap=.08f,Base="1c2026",Keeps=true});
        // An eye of brass. Blue sight gathers round the ring and down each leaf until the eye is open.
        Work("catalog:Dwarf Rifleman:2:Sight In",
            new Matter("Rim",Craft.Runes,"20b8ff","d8f8ff"){Cells=11,Width=.075f,Gap=.02f,Inner=.2f,Base="4a3412"},
            new Matter("Iris leaf",Craft.Frost,"20b8ff","d8f8ff"){Cells=4,Width=.06f,Way=-SZ,Inner=.2f,Base="4a3412"},
            new Matter("Thrown leaf",Craft.Frost,"20b8ff","d8f8ff"){Cells=4,Width=.06f,Inner=.2f,Base="4a3412",Keeps=true},
            new Matter("Lever arm",Craft.Stream,"20b8ff","d8f8ff"){Cells=3,Width=.12f,Way=SZ,Base="4a2c12"});
        // The ward is held water and the auger is a spring in flood. It turns by the light that runs in its thread.
        Work("book:Keldan",
            new Matter("Auger shaft",Craft.Stream,"10c8ff","e0fcff"){Cells=5,Width=.1f,Way=SZ,Base="142c40"},
            new Matter("Auger point",Craft.Crystal,"10c8ff","e0fcff"){Cells=3,Gap=.06f,Base="123a50"},
            new Matter("Auger thread",Craft.Stream,"10c8ff","e0fcff"){Cells=2,Width=.14f,Way=SZ,Base="1c3c54"},
            new Matter("Ward pane",Craft.Frost,"2060ff","c8dcff"){Cells=3,Width=.06f,Inner=.45f,Base="0c1c44"},
            new Matter("Ward stile",Craft.Runes,"2060ff","c8dcff"){Cells=4,Width=.08f,Way=SZ,Base="101c3c"},
            new Matter("Strap",Craft.Weave,"ff8a20","ffe8a0"){Cells=5,Width=.08f,Way=SX,Base="3a2010"},
            new Matter("Ball",Craft.Crystal,"10c8ff","e0fcff"){Cells=3,Gap=.08f,Base="123a50",Keeps=true});
        // The blind was built from a lookout oak and the oak still looks. Gold runs in every plank toward the opening.
        Work("book:Torvald",
            new Matter("Plank",Craft.Grain,"ffa818","fff0a0"){Cells=3,Width=.06f,Way=SZ,Inner=.2f,Base="38220f"},
            new Matter("Point",Craft.Fissure,"ffa818","fff0a0"){Cells=2,Width=.09f,Base="2c1a0c"},
            new Matter("Shingle",Craft.Grain,"ffa818","fff0a0"){Cells=2.5f,Width=.07f,Base="38220f"},
            new Matter("Post",Craft.Runes,"ffa818","fff0a0"){Cells=12,Width=.09f,Way=SZ,Base="2c1a0c"},
            new Matter("Ridge",Craft.Runes,"ffa818","fff0a0"){Cells=7,Width=.09f,Way=SX,Base="2c1a0c"},
            new Matter("Tie beam",Craft.Runes,"ffa818","fff0a0"){Cells=9,Width=.09f,Way=SX,Base="2c1a0c"},
            new Matter("Answer lead",Craft.Char,"ffa818","fff0a0"){Cells=3,Gap=.08f,Base="2c2010",Keeps=true});
        // Violet powder is not still. It shows between the staves long before the fuse reaches it.
        Work("book:Dolm",
            new Matter("Stave",Craft.Fissure,"a030ff","f0c0ff"){Cells=1.8f,Width=.06f,Gap=.045f,Way=SZ,Base="301a10"},
            new Matter("Keg head",Craft.Runes,"a030ff","f0c0ff"){Cells=4,Width=.07f,Gap=.03f,Base="2c180e"},
            new Matter("Hoop",Craft.Runes,"a030ff","f0c0ff"){Cells=9,Width=.09f,Base="1e1c24"},
            new Matter("Broken stave",Craft.Char,"a030ff","f0c0ff"){Cells=3,Gap=.07f,Base="301a10",Keeps=true},
            new Matter("Thrown hoop",Craft.Runes,"a030ff","f0c0ff"){Cells=9,Width=.09f,Base="1e1c24",Keeps=true},
            new Matter("Horn",Craft.Stream,"a030ff","f0c0ff"){Cells=2,Width=.12f,Base="2a2430"},
            new Matter("Violet spike",Craft.Crystal,"a030ff","f0c0ff"){Cells=4,Gap=.05f,Way=SZ,Base="280c48",Keeps=true});
    }
}
