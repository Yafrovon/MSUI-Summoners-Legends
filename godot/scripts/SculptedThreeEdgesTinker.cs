namespace ScrollsAndSlots;

// Quality rule 59, films 1093 to 1100. Machined steel. A gnome would send back a part with a soft edge. Only the current is allowed one.
public partial class Valley
{
    static void ThreeEdgesOfTinker()
    {
        ThreeEdge("catalog:Gnome Tinker:1:Spanner","The spanner and the nut it takes");
        ThreeEdge("catalog:Gnome Tinker:2:Field Repair","Clamps, plates and pins");
        ThreeEdge("catalog:Gnome Tinker:2:Wind Up","The keys. Their turns are counted");
        ThreeEdge("book:Fizz","The rail, posts and rims",ThreeMelt("Red line",.6f,.01f,9));
        ThreeEdge("book:Brix","The box, the barrel and the dart");
        ThreeEdge("book:Wizzle","The escapement. Every tooth matters");
        ThreeEdge("book:Pip","The nested plates and their rivets");
        ThreeEdge("book:Hexley","Caps, clip and corkscrew",ThreeWisp("Copper cap",ThreeHem.Static,"40ffd0","f0fffa",.16f,.25f,.8f,7,2),ThreeMelt("Live coil",.35f,.03f,9));
    }
}
