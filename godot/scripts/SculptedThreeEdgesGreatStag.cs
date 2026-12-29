namespace ScrollsAndSlots;

// Quality rule 59, films 1173 to 1180. Things that grew. Wood and fruit keep their skins, and pollen, warm air and dew drift off them.
public partial class Valley
{
    static void ThreeEdgesOfGreatStag()
    {
        ThreeEdge("catalog:Great Stag:1:Antler Tap","The scales of the cone. They open one after another",ThreeMelt("Resin pool|Resin string",.4f,.02f,7),ThreeWisp("Seed wing",ThreeHem.Motes,"ffc040","fff4c0",.18f,.3f,.8f,5,9));
        ThreeEdge("catalog:Great Stag:2:Forest Call","The house and the three robins");
        ThreeEdge("catalog:Great Stag:2:Dewfall","The posts and laths",ThreeWisp("Violet skirt",ThreeHem.Motes,"c868ff","f8e4ff",.2f,.35f,.8f,5,3),ThreeMelt("Running dew",.4f,.01f,8,30));
        ThreeEdge("book:Russet","The patches. Each one is remembered",ThreeMelt("Warm air",.5f,.04f,4,30));
        ThreeEdge("book:Brook","The posts, pegs and hanging signs",ThreeMelt("Fresh gust",.7f,.05f,5));
        ThreeEdge("book:Hart","Every domino. They fall one by one");
        ThreeEdge("book:Halo","Every grape. They are picked one at a time",ThreeWisp("Main stalk",ThreeHem.Motes,"c8ff50","f8ffd8",.36f,.35f,1.1f,4,1));
        ThreeEdge("book:Fen","The tray, trunk and buds",ThreeWisp("Flower heart",ThreeHem.Motes,"ff70b0","ffe8f4",.24f,.3f,.8f,5,3));
    }
}
