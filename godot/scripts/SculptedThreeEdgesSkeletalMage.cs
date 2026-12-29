namespace ScrollsAndSlots;

// Quality rule 59, films 1277 to 1284. Bone, ivory and beads rattle because they are hard. The marrow light between them is not.
public partial class Valley
{
    static void ThreeEdgesOfSkeletalMage()
    {
        ThreeEdge("catalog:Skeletal Mage:1:Marrow Dart","The skull, spines and teeth",ThreeMelt("Shed marrow|Grave breath",.7f,.04f,5,20));
        ThreeEdge("catalog:Skeletal Mage:2:Rattle","Every bead. They have to rattle");
        ThreeEdge("catalog:Skeletal Mage:2:Bone Dust","The compact and its trim",ThreeMelt("Bone dust|Drift heap|Drift puff",.65f,.04f,5,80));
        ThreeEdge("book:Venn","The gears and the whisk",ThreeMelt("Marrow froth|Grave breath",.6f,.04f,5,30));
        ThreeEdge("book:Hesh","The tray and splinters. They are ice",ThreeWisp("Frost needle",ThreeHem.Frost,"58c8ff","f4fdff",.3f,.3f,1,4,12));
        ThreeEdge("book:Nox","The four bowls. They clap a count",ThreeMelt("Grave breath",.75f,.05f,4,16));
        ThreeEdge("book:Arel","Every ivory plate",ThreeMelt("Mortar line",.45f,.02f,7));
        ThreeEdge("book:Rasp","Every tooth of the comb",ThreeMelt("Combed ash|Grave breath",.7f,.04f,5,22));
    }
}
