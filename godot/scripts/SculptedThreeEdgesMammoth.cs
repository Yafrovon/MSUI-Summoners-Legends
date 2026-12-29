namespace ScrollsAndSlots;

// Quality rule 59, films 1253 to 1260. Heavy, ordinary, solid things. Only snow, steam and warm water may blur.
public partial class Valley
{
    static void ThreeEdgesOfMammoth()
    {
        ThreeEdge("catalog:Mammoth:1:Tusk Sweep","Both stones. One has to knock the other out",ThreeMelt("Curling sheet",.45f,.02f,7),ThreeMelt("Swept frost",.65f,.03f,5,14));
        ThreeEdge("catalog:Mammoth:2:Bellow","The horn, its coils and collars",ThreeMelt("Call ring",.7f,.03f,5));
        ThreeEdge("catalog:Mammoth:2:Snowbank","The bales. They are stacked and counted",ThreeMelt("Snow drift|Snow cap",.3f,.04f,5));
        ThreeEdge("book:Karok","The radiator and its wheel. It takes a blow",ThreeMelt("Warmth|Steam jet|Steam burst",.75f,.05f,4,18));
        ThreeEdge("book:Tunda","The stopper and the knitted belt",ThreeMelt("Warm water|Warm mantle",.5f,.04f,6),ThreeMelt("Bottle rubber",.22f,.02f,7));
        ThreeEdge("book:Boro","Every key. They are struck one by one");
        ThreeEdge("book:Elga","The plough, its edge and stripes",ThreeMelt("Snow roll|Thrown snow|Split snow",.55f,.04f,5,27));
        ThreeEdge("book:Morru","The buffers. They stop a train",ThreeMelt("Shunt",.6f,.03f,6));
    }
}
