namespace ScrollsAndSlots;

// Quality rule 59, films 1181 to 1188. Climbing gear and stone stay hard. Snow, fire and an echo do not.
public partial class Valley
{
    static void ThreeEdgesOfMountainRam()
    {
        ThreeEdge("catalog:Mountain Ram:1:Horn Hook","The axe and the plate it hooks off");
        ThreeEdge("catalog:Mountain Ram:2:Brace","The pitons and the rope. They hold three lives",ThreeMelt("Packed snow",.5f,.03f,6));
        ThreeEdge("catalog:Mountain Ram:2:Cliff Rush","The sled and its load",ThreeMelt("Snow slope",.2f,.05f,5),ThreeMelt("Drift heap|Drift puff",.6f,.03f,5,81));
        ThreeEdge("book:Bryn","The brazier and the returned bolts",ThreeFlame("Brazier flame",.07f,5));
        ThreeEdge("book:Rusk","The hat, scarf and buttons",ThreeWisp("Snow belly",ThreeHem.Frost,"a8dcff","ffffff",.2f,.3f,.6f,4,1),ThreeMelt("Drift heap|Drift puff|Melt water|Melt pool",.6f,.03f,5,110));
        ThreeEdge("book:Cairn","The five balls. The blow passes through them",ThreeWisp("Seed tuft",ThreeHem.Motes,"d8ffe8","ffffff",.2f,.4f,1,6,12));
        ThreeEdge("book:Orin","The needles, the stitches and the bolt",ThreeMelt("Running yarn",.3f,.02f,10));
        ThreeEdge("book:Slate","The horn, its rim and stand",ThreeMelt("Echo ring",.7f,.03f,6));
    }
}
