namespace ScrollsAndSlots;

// Quality rule 59, films 1237 to 1244. Bone and brick are hard. The grave's breath leaks from every joint.
public partial class Valley
{
    static void ThreeEdgesOfBoneGolem()
    {
        ThreeEdge("catalog:Bone Golem:1:Rib Club","The shafts, links and runes",ThreeMelt("Whirled fan",.7f,.03f,6),ThreeMelt("Grave breath",.75f,.05f,4));
        ThreeEdge("catalog:Bone Golem:2:Rib Cage","The spine and its thorns",ThreeMelt("Grave breath",.75f,.05f,4,16),ThreeMelt("Rib$",.2f,.02f,9,14));
        ThreeEdge("catalog:Bone Golem:2:Bone Wall","Every brick. The wall is laid one by one",ThreeMelt("Grave breath",.75f,.05f,4,24),ThreeMelt("Marrow mortar",.4f,.03f,7));
        ThreeEdge("book:Knell","The machine, its skull and ratchet",ThreeMelt("Rib fire",.85f,.06f,6,14),ThreeMelt("Grave breath",.65f,.05f,5,14));
        ThreeEdge("book:Rook","The rails, moons and painted waves",ThreeMelt("Grave breath",.75f,.05f,4,40));
        ThreeEdge("book:Grist","The cube. It has to be put in order");
        ThreeEdge("book:Cair","The jug, its handle and lip",ThreeMelt("Marrow pool|Poured marrow",.4f,.03f,7),ThreeMelt("Grave breath",.75f,.05f,4));
        ThreeEdge("book:Varn","The jaws, teeth and springs",ThreeMelt("Grave breath",.75f,.05f,4,20));
    }
}
