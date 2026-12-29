namespace ScrollsAndSlots;

// Quality rule 59, films 1213 to 1220. Things a fisher owns. They are made to last, so cold and water do the blurring.
public partial class Valley
{
    static void ThreeEdgesOfTuskarr()
    {
        ThreeEdge("catalog:Tuskarr:1:Bone Hook","The rod, the reel and the hook");
        ThreeEdge("catalog:Tuskarr:2:Seal Hide","The coats, hats and toggles. They keep the wet out");
        ThreeEdge("catalog:Tuskarr:2:Net Cast","The ducks. They are painted wood",ThreeMelt("Duck pond",.5f,.03f,6));
        ThreeEdge("book:Otok","The fork and the slices",ThreeFlame("Driftwood flame|Toast fire",.06f,5,13));
        ThreeEdge("book:Nuli","The helmets, bolts and chain",ThreeMelt("Purge skin",.6f,.03f,6),ThreeWisp("Air bubble",ThreeHem.Tide,"60ffe0","f4ffff",.05f,.5f,.7f,9,18));
        ThreeEdge("book:Paku","The stick and both pucks. The shots are counted",ThreeMelt("Ice lane",.5f,.01f,9));
        ThreeEdge("book:Anuk","The handle and its rings",ThreeMelt("Ostrich plume",.45f,.03f,7,22),ThreeMelt("Dust$|Dust cloud",.75f,.05f,4,40));
        ThreeEdge("book:Torvik","The post, chain and barbs",ThreeWisp("Bag patch",ThreeHem.Static,"c060ff","fff0ff",.32f,.4f,1.1f,5,1),ThreeShade("Leather bag","7a30c0",.38f,1,4,1));
    }
}
