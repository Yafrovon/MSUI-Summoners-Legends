namespace ScrollsAndSlots;

// Quality rule 59, films 1061 to 1068. Water and cloud have no cut edge. Bowls, stones and the arch give them something hard to stand beside.
public partial class Valley
{
    static void ThreeEdgesOfWater()
    {
        ThreeEdge("catalog:Water Elemental:1:Droplet","The beads of the crown",ThreeMelt("Heavy drop",.45f,.05f,5),ThreeMelt("Crown$",.5f,.03f,6),ThreeMelt("Clinging film",.6f,.03f,6));
        ThreeEdge("catalog:Water Elemental:2:Rainfall","The ringed pools",ThreeCloud("Billow|Seam vapour",ThreeHem.Smoke,"7c9cb4","48c8f0","f4fdff",.3f,.8f,.4f,2f,70));
        ThreeEdge("catalog:Water Elemental:2:Tidal Wash","The burrs it carries off",ThreeMelt("Tide",.4f,.08f,7));
        ThreeEdge("book:Etris","The hot stones round each bath",ThreeMelt("Condensed shell",.45f,.04f,4));
        ThreeEdge("book:Rill","Both carved bowls",ThreeMelt("Pour|Basin water|Overflow",.45f,.03f,6),ThreeMelt("Shoulder splash|Feed",.7f,.04f,6));
        ThreeEdge("book:Soro","The brook stones, which are counted",ThreeMelt("Brook$",.5f,.03f,9));
        ThreeEdge("book:Liria","The keyed blocks of the arch",ThreeMelt("Melt drop",.45f,.05f,5),ThreeMelt("Pane",.5f,.02f,6),ThreeMelt("Heal bell|Runnel",.6f,.03f,6));
        ThreeEdge("book:Neru","The claws at the rim of the pool",ThreeMelt("Held breath",.6f,.05f,4),ThreeMelt("Spring$",.5f,.05f,6));
    }
}
