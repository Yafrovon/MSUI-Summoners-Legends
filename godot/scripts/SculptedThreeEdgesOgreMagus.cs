namespace ScrollsAndSlots;

// Quality rule 59, films 1125 to 1132. Two heads, two tempers. One side keeps hard while the other smoulders.
public partial class Valley
{
    static void ThreeEdgesOfOgreMagus()
    {
        ThreeEdge("catalog:Ogre Magus:1:Two Words","The two letters. They have to be read",ThreeWisp("Rune light",ThreeHem.Flame,"ff7a18","ffe8b0",.22f,.4f,.9f,5,2));
        ThreeEdge("catalog:Ogre Magus:2:Stagger","The mallet, its hoops and tusks",ThreeWisp("Face plate",ThreeHem.Flame,"ffb828","fff4c8",.32f,.3f,1,5,2));
        ThreeEdge("catalog:Ogre Magus:2:Bad Temper","The bucket and its hoops",ThreeMelt("Drift heap|Drift puff|Soot run",.65f,.03f,5,60),ThreeShade("Soot lump","4a3428",.2f,.9f,5,5));
        ThreeEdge("book:Groll","The wood and the gold tips",ThreeFlame("Tip fire",.04f,6),ThreeWisp("Painted flame",ThreeHem.Flame,"ff7a18","ffe8b0",.2f,.35f,.9f,5,1));
        ThreeEdge("book:Moggu","The two carved heads. They butt",ThreeWisp("Crest blade",ThreeHem.Flame,"ff7a18","ffe8b0",.24f,.4f,.9f,5,4));
        ThreeEdge("book:Ulga","The shell and its wrinkles",ThreeWisp("Lit kernel|Kernel fold",ThreeHem.Smoke,"90ff50","f4ffd8",.36f,.4f,1,4,8));
        ThreeEdge("book:Thrum","The shuttle and its brass points",ThreeMelt("Weft|Drawn thread",.4f,.01f,9));
        ThreeEdge("book:Vuld","The gavel and every tally stroke. They are counted",ThreeWisp("Burnt tally",ThreeHem.Smoke,"ff7a18","ffd890",.22f,.35f,1,6,10));
    }
}
