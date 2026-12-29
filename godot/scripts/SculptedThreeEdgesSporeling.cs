namespace ScrollsAndSlots;

// Quality rule 59, films 1285 to 1292. Paper, clay and seeds from a garden party. Pollen and spores are only air with a colour.
public partial class Valley
{
    static void ThreeEdgesOfSporeling()
    {
        ThreeEdge("catalog:Sporeling:1:Pollen","The popper, its stripes and string",ThreeMelt("Pollen ball",.6f,.05f,5,16));
        ThreeEdge("catalog:Sporeling:2:Spore Mist","The turning arms and nozzles",ThreeMelt("Spore mist",.75f,.05f,4,36),ThreeMelt("Thrown water",.5f,.03f,6),ThreeMelt("Water bulb",.25f,.02f,7));
        ThreeEdge("catalog:Sporeling:2:Fresh Air","The posts, pegs and signs",ThreeMelt("Clean air",.75f,.05f,4,21));
        ThreeEdge("book:Puff","The kernel and its hull",ThreeWisp("Corn lobe",ThreeHem.Motes,"ffd060","fffbe0",.12f,.35f,.7f,6,16));
        ThreeEdge("book:Cap","The gift and its sweets. They are counted",ThreeWisp("Healing drop",ThreeHem.Bloom,"60ffc0","f0fffa",.1f,.4f,.8f,7,5));
        ThreeEdge("book:Pipkin","The key and its nuts",ThreeMelt("Turned air",.8f,.04f,5));
        ThreeEdge("book:Sprig","Every segment. They are handed out",ThreeMelt("Orange peel",.2f,.01f,9));
        ThreeEdge("book:Loam","The pot and its figures",ThreeMelt("Fertile glow|First ring",.65f,.03f,6),ThreeWisp("Bloom heart",ThreeHem.Motes,"ffc040","fffbe0",.2f,.4f,.8f,6,3));
    }
}
