namespace ScrollsAndSlots;

// Quality rule 59, films 1221 to 1228. A small light among made things. Brass, paper and glass hold its shape for it.
public partial class Valley
{
    static void ThreeEdgesOfWisp()
    {
        ThreeEdge("catalog:Wisp:1:Mote","The wire and its loop",ThreeMelt("Crooked spark|White point",.6f,.03f,7,17));
        ThreeEdge("catalog:Wisp:2:Spark Trail","The drum and its staves",ThreeWisp("Runner$",ThreeHem.Bloom,"40ffe8","f8ffff",.14f,.5f,.9f,6,3));
        ThreeEdge("catalog:Wisp:2:Glow","The lamp post and its arms",ThreeFlame("Lamp flame",.04f,6),ThreeMelt("Spilled glow",.6f,.04f,6),ThreeFlame("Gas flame",.03f,6,54));
        ThreeEdge("book:Flit","The cages, chain and loop",ThreeFlame("Poi flame",.06f,5,17),ThreeMelt("Fire scatter",.65f,.06f,5,17));
        ThreeEdge("book:Dew","The worm's feet, eyes and horns",ThreeMelt("Loose silk|Woven silk",.4f,.015f,8,13));
        ThreeEdge("book:Twirl","The two cheeks and the string",ThreeMelt("Turning air|Wind coil",.65f,.04f,5));
        ThreeEdge("book:Gleam","The planets, arms and gears. A model must be exact",ThreeWisp("Sun$|Sun point",ThreeHem.Flame,"ff9a20","fff0a0",.22f,.45f,.9f,5,11));
        ThreeEdge("book:Wick","The folds. It is paper and folds once more",ThreeWisp("Wing point",ThreeHem.Motes,"d080ff","fff0ff",.2f,.4f,.8f,6,2));
    }
}
