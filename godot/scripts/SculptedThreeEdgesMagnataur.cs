namespace ScrollsAndSlots;

// Quality rule 59, films 1117 to 1124. Forged and turned things from a fairground. Snow, sparks and the cape's heat are what may lose their edge.
public partial class Valley
{
    static void ThreeEdgesOfMagnataur()
    {
        ThreeEdge("catalog:Magnataur:1:Tusk Drive","The hammer and the planks it unpicks",ThreeWisp("Long nail",ThreeHem.Flame,"ffb020","fff4c0",.32f,.3f,1.1f,5,1,1,3));
        ThreeEdge("catalog:Magnataur:2:Lance Draw","The cape and its hem. A taunt needs a clear flag",ThreeWisp("Lance point",ThreeHem.Frost,"48c0ff","f0fcff",.16f,.3f,.8f,6,2));
        ThreeEdge("catalog:Magnataur:2:Iron March","The points and buckles. They are counted by step",ThreeWisp("Toe plate",ThreeHem.Frost,"48c0ff","f0fcff",.2f,.25f,.6f,4,6));
        ThreeEdge("book:Hroth","The striker, its scale and the mallet",ThreeWisp("Bell bronze",ThreeHem.Bloom,"ffb020","fff4c0",.14f,.35f,.8f,4,1));
        ThreeEdge("book:Ulfra","The frame and the wiper",ThreeMelt("Drift heap|Drift puff|Grime",.6f,.03f,5,110));
        ThreeEdge("book:Branok","The bumpers. A blow has to bounce off something",ThreeWisp("Rubber band",ThreeHem.Static,"30ffd0","f0fffa",.16f,.3f,.9f,6,3),ThreeMelt("Wind hoop",.6f,.03f,6));
        ThreeEdge("book:Aldis","The plinths and the little figure",ThreeMelt("Globe glass",.25f,.01f,7));
        ThreeEdge("book:Rogn","The doors. The first foe is let through them",ThreeShade("Batwing leaf","8a3cff",.38f,1,4,6));
    }
}
