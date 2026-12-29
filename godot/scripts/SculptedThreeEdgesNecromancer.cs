namespace ScrollsAndSlots;

// Quality rule 59, films 1261 to 1268. Instruments with bone in them. What they draw out is smoke and shade.
public partial class Valley
{
    static void ThreeEdgesOfNecromancer()
    {
        ThreeEdge("catalog:Necromancer:1:Grave Pin","The pin and its skull clasp",ThreeMelt("Grave breath|Ash line",.7f,.04f,5,24));
        ThreeEdge("catalog:Necromancer:2:Mourning Bell","The case, crank and record",ThreeMelt("Grave breath|Lifted shadow",.7f,.05f,4,19),ThreeMelt("Petal fold",.28f,.02f,7));
        ThreeEdge("catalog:Necromancer:2:Cold Hand","The scale marks. A measure is read",ThreeMelt("Stolen warmth|Red column",.5f,.03f,6),ThreeWisp("Finger tip",ThreeHem.Frost,"60f0c0","f0fffa",.12f,.4f,.8f,7,5));
        ThreeEdge("book:Morten","The control bar and cuffs",ThreeMelt("Ember thread",.5f,.02f,8),ThreeWisp("Boss coal",ThreeHem.Flame,"ff4010","ffd070",.18f,.45f,.9f,6,1));
        ThreeEdge("book:Velis","The board and its letters. A message is spelled",ThreeMelt("Lens beam",.6f,.02f,6),ThreeWisp("Pointer heart",ThreeHem.Smoke,"50c8ff","f0fcff",.16f,.4f,.8f,6,1));
        ThreeEdge("book:Arvik","The disc and the skull knot",ThreeMelt("Living hose|Dead hose",.35f,.01f,9),ThreeWisp("Disc heart",ThreeHem.Bloom,"60ffb0","f0fff8",.12f,.4f,.8f,6,1));
        ThreeEdge("book:Ossa","The wrap, the tokens and the roll's caps",ThreeMelt("Whipped linen|Leading strip",.3f,.02f,9));
        ThreeEdge("book:Nyrell","The syringe and its marks",ThreeMelt("Drawn life|Violet burst|Life brought back",.55f,.04f,6));
    }
}
