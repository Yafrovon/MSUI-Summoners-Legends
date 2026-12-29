namespace ScrollsAndSlots;

// Quality rule 59, films 1165 to 1172. Goblin work is bolted together and stays hard until it goes off. Then nothing about it does.
public partial class Valley
{
    static void ThreeEdgesOfSapper()
    {
        ThreeEdge("catalog:Goblin Sapper:1:Fuse Tap","The pump",ThreeMelt("Poison puff",.7f,.04f,5,13));
        ThreeEdge("catalog:Goblin Sapper:2:Fuse Cutter","The cutter. It is a blade");
        ThreeEdge("catalog:Goblin Sapper:2:Black Powder","The mill and its crank",ThreeMelt("Powder fire|Sour smoke|Drift puff|Drift heap",.8f,.04f,5,190));
        ThreeEdge("book:Fuze","The box, plunger and sticks",ThreeMelt("Blast fire|Blast smoke",.85f,.05f,5,22));
        ThreeEdge("book:Blix","The mine and its horns",ThreeMelt("Pool|Mine plume|Thrown water",.55f,.05f,6,17));
        ThreeEdge("book:Snip","The cherries and their cups",ThreeMelt("Cherry fire|Cherry juice",.8f,.03f,6,40));
        ThreeEdge("book:Glint","The brass cap and shards",ThreeMelt("Flash ray",.7f,.03f,6),ThreeMelt("Bulb glass",.3f,.02f,7));
        ThreeEdge("book:Charr","The box, the grin and its teeth",ThreeMelt("Dark puff",.7f,.05f,5));
    }
}
