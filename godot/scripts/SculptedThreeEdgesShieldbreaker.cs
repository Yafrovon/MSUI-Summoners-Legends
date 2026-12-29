namespace ScrollsAndSlots;

// Quality rule 59, films 1245 to 1252. A dwarf's workshop. Nothing here is allowed to be vague except heat and wet.
public partial class Valley
{
    static void ThreeEdgesOfShieldbreaker()
    {
        ThreeEdge("catalog:Dwarf Shieldbreaker:1:Hammer Tap","The tack, the hammer and the plate");
        ThreeEdge("catalog:Dwarf Shieldbreaker:2:Iron Hook","The opener, the tin and each drop of pace let out of it. The drops are counted");
        ThreeEdge("catalog:Dwarf Shieldbreaker:2:Unbolt","The driver, the screw and its turns");
        ThreeEdge("book:Bronn","The machine and the guard it strikes",ThreeMelt("Billet fire|Struck fire",.65f,.05f,6,13),ThreeWisp("Billet$",ThreeHem.Flame,"ff6a10","ffe890",.18f,.45f,1,6,1));
        ThreeEdge("book:Marda","The rollers, press and frame",ThreeMelt("Wet sheet|Wrung drop",.35f,.02f,8,9));
        ThreeEdge("book:Orik","The stone and its wedges",ThreeMelt("Ground-off pace",.6f,.03f,6),ThreeWisp("Spark",ThreeHem.Flame,"ffb030","fff4c0",.1f,.4f,.8f,8,12));
        ThreeEdge("book:Hadrik","The pan and its pierced lid",ThreeMelt("Hearth spark",.6f,.03f,6,16),ThreeWisp("Pan ember",ThreeHem.Flame,"ff5a10","ffe080",.16f,.4f,.9f,6,11));
        ThreeEdge("book:Doran","The punch and the slug");
    }
}
