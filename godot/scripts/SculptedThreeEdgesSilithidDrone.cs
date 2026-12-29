namespace ScrollsAndSlots;

// Quality rule 59, films 1269 to 1276. Chitin and wax are hard and exact. What drips from them is acid.
public partial class Valley
{
    static void ThreeEdgesOfSilithidDrone()
    {
        ThreeEdge("catalog:Silithid Drone:1:Mandible","The blades and their teeth",ThreeWisp("Seed body",ThreeHem.Bloom,"ffd040","fffbe0",.16f,.5f,.9f,6,1));
        ThreeEdge("catalog:Silithid Drone:2:Double Cut","The zigzag blade. Its cut is seen on the ground",ThreeMelt("First cut|Second cut",.65f,.01f,8));
        ThreeEdge("catalog:Silithid Drone:2:Acid Trail","The shell and its stars",ThreeMelt("Bright spoor|Acid fume|Acid splash",.55f,.04f,6,19));
        ThreeEdge("book:Tik","Every wax cell",ThreeMelt("Cell fire",.9f,.03f,6,27));
        ThreeEdge("book:Ziri","The body, jaws and the wedges it steals",ThreeWisp("Tail fork|Dragonfly eye",ThreeHem.Static,"40d8ff","f0fdff",.16f,.4f,.9f,7,3));
        ThreeEdge("book:Rix","The brush and its beads",ThreeMelt("Brand paint|Break paint",.42f,.02f,8,18));
        ThreeEdge("book:Luma","The dipper. Its grooves hold the jelly",ThreeMelt("Jelly splash|Jelly string|Falling jelly",.4f,.03f,7,16));
        ThreeEdge("book:Skit","Every ring and leg",ThreeWisp("Charge pearl",ThreeHem.Static,"c060ff","fff0ff",.16f,.4f,1,7,3),ThreeShade("Tail spur","7a30ff",.18f,.8f,5,2));
    }
}
