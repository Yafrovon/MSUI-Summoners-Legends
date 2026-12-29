namespace ScrollsAndSlots;

// Quality rule 59, films 1197 to 1204. Hand tools. Their steel is plain so that steam, chalk, venom and shade can drift from it.
public partial class Valley
{
    static void ThreeEdgesOfPterrordax()
    {
        ThreeEdge("catalog:Pterrordax:1:Hooked Beak","The hook and its barb",ThreeWisp("Hackle",ThreeHem.Motes,"ffb830","fff4c8",.14f,.35f,.8f,7,9));
        ThreeEdge("catalog:Pterrordax:2:Wingbeat","The handles and backs",ThreeMelt("Chalk dust",.75f,.05f,4,130));
        ThreeEdge("catalog:Pterrordax:2:Crosscut","The saw and every tooth");
        ThreeEdge("book:Krax","The iron's sole, body and grip",ThreeMelt("Iron steam",.75f,.05f,4),ThreeMelt("Iron fire",.65f,.04f,6));
        ThreeEdge("book:Sira","The pump and its lever",ThreeMelt("Water slug|Water spray|Pump dribble",.5f,.04f,6,20),ThreeMelt("Drawn pace|Poured pace",.55f,.03f,7));
        ThreeEdge("book:Talon","The cracker, its teeth and the shell");
        ThreeEdge("book:Arin","The spars, wires and beak",ThreeMelt("Slipstream|Wind coil",.65f,.04f,5));
        ThreeEdge("book:Yarro","The chisel and the guard it goes round",ThreeMelt("Swing shade|Dark spill",.6f,.04f,5),ThreeShade("Pick handle","6a30d0",.3f,1,5,1));
    }
}
