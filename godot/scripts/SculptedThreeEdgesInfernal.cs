namespace ScrollsAndSlots;

// Quality rule 59, films 1109 to 1116. Iron and carved stone stay hard. What is still molten does not know where it ends.
public partial class Valley
{
    static void ThreeEdgesOfInfernal()
    {
        ThreeEdge("catalog:Infernal:1:Falling Stone","The carved brow and breastplate",ThreeWisp("Wedge stone",ThreeHem.Flame,"ff4808","ffe060",.42f,.4f,1,3,1,1,3),ThreeFlame("Falling fire",.05f,6,40));
        ThreeEdge("catalog:Infernal:2:Ruin","The column, base and capital, which are worked stone. Its broken heart burns away",ThreeWisp("Hot core|Drum core",ThreeHem.Flame,"ff4808","ffe060",.24f,.5f,1,5,8));
        ThreeEdge("catalog:Infernal:2:Cinder Armor","Every brick and tile",ThreeFlame("Kiln fire",.05f,6),ThreeCloud("Hot mouth",ThreeHem.Flame,"c84408","ff9a30","fff4c8",.1f,.95f,1,6,1));
        ThreeEdge("book:Pyre","The anvil. It is iron, and its long horn has to read at once",ThreeMelt("Heat trail",.85f,.06f,6));
        ThreeEdge("book:Brakk","The ribs and pole",ThreeMelt("Iron skin",.22f,0,14));
        ThreeEdge("book:Cindor","The bars and moulds, which are counted",ThreeMelt("Running slag",.4f,.02f,8));
        ThreeEdge("book:Velta","The pole and basket",ThreeFlame("Challenge flame|Fire tongue",.05f,5,40));
        ThreeEdge("book:Mord","The mould halves and flanges",ThreeWisp("Head core",ThreeHem.Flame,"ff4808","ffe060",.2f,.5f,1,6,2));
    }
}
