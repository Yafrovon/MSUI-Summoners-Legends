namespace ScrollsAndSlots;

// Quality rule 59, films 1085 to 1092. Ice is hard and its cold is not. Crystals stay cut, and breath sinks off them.
public partial class Valley
{
    static void ThreeEdgesOfFrostWyrm()
    {
        ThreeEdge("catalog:Frost Wyrm:1:Frost Needle","The stops of the whistle",ThreeMelt("Hollow spine",.3f,.02f,8),ThreeWisp("Crystal",ThreeHem.Frost,"58c8ff","f0fcff",.2f,.3f,.7f,4,8));
        ThreeEdge("catalog:Frost Wyrm:2:Sleet","The broken plates and the pellets",ThreeMelt("Cold breath",.8f,.08f,4));
        ThreeEdge("book:Skeld","The crystals along the frond",ThreeMelt("Frond stem|Rime coat",.4f,.02f,8),ThreeMelt("Hoar pinna",.5f,.02f,6,40));
        ThreeEdge("book:Lysra","The shot and its fins",ThreeMelt("Breath barrel",.5f,.04f,6),ThreeMelt("First breath out",.75f,.06f,4));
        ThreeEdge("book:Vorga","The turns of the spiral. Their gaps let the warmth out",ThreeWisp("Coal",ThreeHem.Flame,"ff6a20","ffd890",.34f,.45f,1.1f,4,2));
    }
}
