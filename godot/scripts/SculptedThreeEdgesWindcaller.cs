namespace ScrollsAndSlots;

// Quality rule 59, films 1149 to 1156. Tools of the road stay hard. The wind that uses them has no outline at all.
public partial class Valley
{
    static void ThreeEdgesOfWindcaller()
    {
        ThreeEdge("catalog:Centaur Windcaller:1:Wind Dart","The glass point and ribs",ThreeMelt("Air ring|Leaking air|Wind coil",.65f,.04f,5,12));
        ThreeEdge("catalog:Centaur Windcaller:2:Running Song","Every bell. They are heard one by one",ThreeMelt("Wind coil",.65f,.04f,5));
        ThreeEdge("catalog:Centaur Windcaller:2:Long Step","The dividers. They measure",ThreeMelt("Scribed arc|Wind coil",.55f,.03f,6));
        ThreeEdge("book:Arukh","The poles and rings",ThreeMelt("Windsock",.4f,.04f,6),ThreeMelt("Wind coil",.65f,.04f,5,15));
        ThreeEdge("book:Mereh","The wheel, its spokes and frame",ThreeMelt("Headwater|Bar poured|Small return",.5f,.04f,6),ThreeWisp("Bucket water",ThreeHem.Tide,"40e0ff","f0ffff",.14f,.4f,.8f,6,8));
        ThreeEdge("book:Kharu","Both batons. Their lengths are compared",ThreeMelt("Wind coil",.65f,.04f,5),ThreeWisp("Baton wing",ThreeHem.Motes,"58e0ff","f0ffff",.2f,.35f,.8f,5,4));
        ThreeEdge("book:Asha","The stakes and sun knots",ThreeMelt("Turned wind",.65f,.05f,5),ThreeMelt("Withy",.25f,.015f,9));
        ThreeEdge("book:Dorn","The stick, binding and straw",ThreeMelt("Drift heap|Drift puff",.6f,.03f,5,264));
    }
}
