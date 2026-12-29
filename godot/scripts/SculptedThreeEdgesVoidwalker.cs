namespace ScrollsAndSlots;

// Quality rule 59, films 1141 to 1148. Nothing has an edge in the void except what was brought there: gold, wax, glass and stars.
public partial class Valley
{
    static void ThreeEdgesOfVoidwalker()
    {
        ThreeEdge("catalog:Voidwalker:1:Hollow Fist","The cutting edges of the shutter",ThreeShade("Shutter blade","6a30e0",.2f,.9f,5,7));
        ThreeEdge("catalog:Voidwalker:2:Draw Fire","The teeth, eye and lure",ThreeShade("Fish body|Tail fin|Side fin","5a3cff",.26f,.9f,4,3),ThreeMelt("Night pool",.5f,.03f,5));
        ThreeEdge("catalog:Voidwalker:2:Void Veil","The gold cradle and its stones",ThreeMelt("Night lens",.3f,.02f,6),ThreeMelt("Bent ray",.6f,.02f,7));
        ThreeEdge("book:Vhul","The seal and the folds. The seal is the answer",ThreeShade("Paper flap","7a40ff",.4f,1,4,4));
        ThreeEdge("book:Naruk","The tip and roots",ThreeMelt("Onion skin",.38f,.03f,6,18));
        ThreeEdge("book:Thol","The prism and its caps. It is under pressure",ThreeMelt("Squeezed light",.8f,.03f,7));
        ThreeEdge("book:Kesh","The cut edges and stars. Two pieces must be seen to fit",ThreeShade("Night piece","4a50ff",.36f,1,4,2));
        ThreeEdge("book:Zamun","The stars and the bolt it catches",ThreeMelt("Pulled toffee|Star foil",.3f,.02f,8),ThreeWisp("Toffee heart",ThreeHem.Bloom,"ffb030","fff0c0",.12f,.4f,.6f,5,1));
    }
}
