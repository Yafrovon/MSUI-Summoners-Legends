namespace ScrollsAndSlots;

// Quality rule 59, films 1157 to 1164. Paper, brass and timber carry the fire. The fire itself never has a skin.
public partial class Valley
{
    static void ThreeEdgesOfDragonhawk()
    {
        ThreeEdge("catalog:Dragonhawk:1:Featherbolt","The wheel and its cases",ThreeFlame("Rocket fire",.04f,6));
        ThreeEdge("catalog:Dragonhawk:2:Thermal","The carousel, its hawks and candles",ThreeMelt("Rising heat",.75f,.05f,4));
        ThreeEdge("catalog:Dragonhawk:2:Burning Wake","The two handles",ThreeFlame("Rope tongue",.05f,6,15),ThreeMelt("Rope fire|Rope core",.55f,.05f,6,15),ThreeMelt("Scorched line",.6f,.01f,7));
        ThreeEdge("book:Ember","The trough and its posts",ThreeFlame("Flare",.05f,5),ThreeMelt("Running flame",.65f,.05f,5));
        ThreeEdge("book:Vaela","The turnstile and its lamps. It counts",ThreeMelt("Thrown bow",.5f,.02f,7));
        ThreeEdge("book:Windsong","The zip's teeth and slide",ThreeFlame("Seam flame",.05f,5,19),ThreeMelt("Seam bursts",.65f,.05f,5,19),ThreeMelt("Wind coil",.65f,.04f,5));
        ThreeEdge("book:Lyren","Posts, planks and ropes. Someone has to stand on it",ThreeMelt("Crack of light",.75f,.02f,8));
        ThreeEdge("book:Sable","The boom, its thorns and the bowl",ThreeMelt("Boom's sweep",.7f,.03f,5),ThreeWisp("Toll lamp",ThreeHem.Smoke,"b050ff","f0d8ff",.2f,.35f,.8f,5,1));
    }
}
