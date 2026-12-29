namespace ScrollsAndSlots;

// Quality rule 59, films 1229 to 1236. Toys and clockwork that magic feeds on. The toy is hard and the meal is not.
public partial class Valley
{
    static void ThreeEdgesOfDevourer()
    {
        ThreeEdge("catalog:Arcane Devourer:1:Arc Bite","The teeth, key and boots",ThreeMelt("Sheared arc",.6f,.02f,7),ThreeWisp("Gum",ThreeHem.Static,"ff60d8","fff0ff",.1f,.25f,.8f,8,12));
        ThreeEdge("catalog:Arcane Devourer:2:Siphon","The straw and each gulp. The gulps are what is stolen, so they only shine past their outline",ThreeWisp("Gulp of light",ThreeHem.Bloom,"40d8ff","f4ffff",.2f,0,.9f,5));
        ThreeEdge("catalog:Arcane Devourer:2:Fray","The tool and every stitch",ThreeMelt("Pulled thread",.4f,.01f,9));
        ThreeEdge("book:Luxis","The box, drum pins and tines",ThreeMelt("Fire dancer",.85f,.05f,6));
        ThreeEdge("book:Rune","The tongs and pins",ThreeMelt("Knuckle splash",.65f,.04f,6),ThreeMelt("Padded mitt",.22f,.02f,8));
        ThreeEdge("book:Vint","The machine and its prizes. They are counted",ThreeMelt("Loosed breeze",.65f,.04f,5));
        ThreeEdge("book:Lazuli","The dolls. Each has to be told from the next");
        ThreeEdge("book:Noct","The case, scale and rod",ThreeWisp("Heart weight",ThreeHem.Smoke,"ff50a8","ffe0f0",.22f,.4f,.9f,5,1));
    }
}
