using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Human Wizard. Working magic, so the work shows.
public partial class Valley
{
    static void WorkObservatory()
    {
        // The circle is written, not cast in metal. The letters go round it and the stroke through them puts them out.
        Work("kind:1:1:Hush",
            new Matter("Spell circle",Craft.Runes,"ff7010","ffe890"){Cells=5,Width=.08f,Base="3a1a0c",Keeps=true},
            new Matter("Refusing stroke",Craft.Storm,"7030ff","e8d0ff"){Cells=7,Width=.07f,Inner=.3f,Way=SX,Base="1a0c40",Keeps=true});
        // Cut arcane crystal. The charge is a star caught in the middle of each one.
        Work("kind:1:1:Volley",
            new Matter("Finned missile",Craft.Crystal,"a030ff","f8d8ff"){Cells=4,Gap=.045f,Inner=.6f,Way=SX,Base="341060",Keeps=true},
            new Matter("Missile rack",Craft.Runes,"a030ff","f8d8ff"){Cells=8,Width=.07f,Way=SY,Base="241830"});
        // A hand of copper is only wire. The lightning in it is what closes the fingers.
        Work("catalog:Human Wizard:4:Static Lock",
            new Matter("Copper finger",Craft.Storm,"2898ff","f0faff"){Cells=6,Width=.07f,Inner=.25f,Way=SZ,Base="4a2010",Metal=.4f});
    }
}
