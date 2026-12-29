namespace ScrollsAndSlots;

// Quality rule 59, films 1101 to 1108. Carved stone and gold beside moving air. The air has no outline.
public partial class Valley
{
    static void ThreeEdgesOfGryphon()
    {
        ThreeEdge("catalog:Gryphon:1:Beak Strike","The hooked face and beak that land the blow",ThreeWisp("Flight blade|Tail tuft",ThreeHem.Motes,"ffb020","fff0b0",.24f,.35f,.8f,4,13),ThreeMelt("Wind coil",.6f,.04f,5));
        ThreeEdge("catalog:Gryphon:2:Watchful Wing","The two stone watchers",ThreeWisp("Plume",ThreeHem.Motes,"38a8ff","e8f6ff",.18f,.3f,.7f,5,18));
        ThreeEdge("catalog:Gryphon:2:Updraft","The weathervane",ThreeMelt("Rising gust|Wind coil",.65f,.05f,5,16));
        ThreeEdge("book:Crest","The buckles, ring and belt. They carry a weight",ThreeMelt("Fire line|Riser",.4f,.02f,8));
        ThreeEdge("book:Breaker","The stack's stones",ThreeMelt("Running brine|Spray crown",.5f,.05f,6));
        ThreeEdge("book:Taran","The jade blades and cup",ThreeMelt("Wind coil|Down draught",.65f,.05f,5));
        ThreeEdge("book:Glintwing","The woven basket, whose weave opens into three",ThreeWisp("Bead$",ThreeHem.Bloom,"ffc030","fff8d0",.22f,.4f,.8f,4,1));
        ThreeEdge("book:Cowl","The gold bosses, seams and hem",ThreeMelt("Falcon hood",.28f,.03f,9),ThreeShade("Plume","9a4cff",.16f,.8f,5,5));
    }
}
