namespace ScrollsAndSlots;

// Quality rule 59, films 1205 to 1212. Masks have hard teeth and painted lines. The spirits behind them have none.
public partial class Valley
{
    static void ThreeEdgesOfWitchDoctor()
    {
        ThreeEdge("catalog:Troll Witch Doctor:1:Fetish Pin","The pins and the needle",ThreeMelt("Venom bulb|Venom vein",.4f,.02f,8,40),ThreeShade("Cushion lobe","9a40ff",.12f,.6f,6,10));
        ThreeEdge("catalog:Troll Witch Doctor:2:Spirit Water","The bamboo and the bowl",ThreeMelt("Poured water|Runnel|Healing pool|Leaping drop",.5f,.03f,6,28));
        ThreeEdge("catalog:Troll Witch Doctor:2:Quick Brew","The pot, its teeth and the cups",ThreeMelt("Tea steam|Warm breath",.75f,.05f,4,21),ThreeMelt("Poured brew",.4f,.02f,8));
        ThreeEdge("book:Senji","The teeth, bone and brow",ThreeWisp("Flame crest",ThreeHem.Flame,"ff5a10","ffe070",.26f,.45f,1,5,7),ThreeMelt("Grave breath",.75f,.05f,4));
        ThreeEdge("book:Talu","The eyes and throat beads",ThreeMelt("Clean pool",.6f,.03f,6),ThreeMelt("Frog tongue",.22f,.01f,9));
        ThreeEdge("book:Omai","The brows, cheeks and lips",ThreeMelt("Cloud lock",.6f,.06f,4),ThreeMelt("Kind breath|Answering wind|Wind coil|Pace brought back",.65f,.04f,5,16));
        ThreeEdge("book:Zali","The rim, beads and face. The rays are counted as they leave",ThreeWisp("Ray blade",ThreeHem.Flame,"ffb020","fff4b0",.18f,.35f,.8f,6,12));
        ThreeEdge("book:Zulra","Every stitch. They are what is lent",ThreeShade("Black plume|Hair plait","4a3cc0",.18f,.9f,5,7),ThreeMelt("Grave breath",.75f,.05f,4));
    }
}
