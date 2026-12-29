namespace ScrollsAndSlots;

// Quality rule 59, films 1053 to 1060. The troll's spears are made to be counted, so most of this family stays crisp.
public partial class Valley
{
    static void ThreeEdgesOfHeadhunter()
    {
        ThreeEdge("catalog:Troll Headhunter:1:Barbed Spear","The shaft. The barb burns off at its edge because it is what stays behind",ThreeWisp("Barb point",ThreeHem.Flame,"ff5a14","ffe090",.3f,.4f,1.1f,5,2,1,3));
        ThreeEdge("catalog:Troll Headhunter:2:Cross Throw","Both darts. The eye has to follow two thin things that cross");
        ThreeEdge("catalog:Troll Headhunter:2:Skewer","The spear point. The venom on it is wet and has no skin",ThreeCloud("Poison",ThreeHem.Smoke,"3c6a10","a8ff28","f4ffc0",.05f,.8f,.7f,10,6));
        ThreeEdge("book:Zek","The spears, which are links of one rope");
        ThreeEdge("book:Kejin","The footprints and the javelin's shaft. Only the flying head sheds static",ThreeWisp("Javelin head",ThreeHem.Static,"30c8ff","e8fbff",.28f,.35f,1.1f,6,3));
        ThreeEdge("book:Joro","Planks, pole and halves. They are timber that breaks");
        ThreeEdge("book:Maza","The whole basket. Its weave is counted");
        ThreeEdge("book:Ruljin","The blade. Its dusk trails into shade",ThreeShade("Dusk fin","b050ff",.36f,1.1f,4,4));
    }
}
