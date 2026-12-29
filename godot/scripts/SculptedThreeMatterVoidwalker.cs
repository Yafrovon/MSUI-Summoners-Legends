using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Voidwalker's things. Holes in the shape of objects: dark bodies with a far sky in them and light only at the cut.
public partial class Valley
{
    static void ThreeMatterOfVoidwalker()
    {
        ThreePower voids=new("8040ff","f0dcff"),lure=new("ffb840","fff8d8"),wound=new("ff50b8","ffe4f4"),deep=new("4060ff","e4ecff"),soul=new("40d8ff","f0fcff");
        // Between the blades there is no hand, only the place it closes on.
        Work("catalog:Voidwalker:1:Hollow Fist",voids.In("Shutter blade",Craft.Stars,"0e0828",3,inner:.8f),voids.In("Cutting edge",Craft.Storm,null,3,SX),voids.In("Iris rim",Craft.Runes,"120c30",7,gap:.03f,width:.09f),voids.In("Lit rim",Craft.Stream,null,6,keeps:true),lure.In("Crumple facet",Craft.Fissure,"5a380c",2,gap:.05f,keeps:true));
        // A fish made of the deep. The stars in it are other fishes' lures.
        Work("catalog:Voidwalker:2:Draw Fire",deep.In("Fish body",Craft.Stars,"0a0a2c",5,SX,inner:.8f),voids.In("Fish cheek",Craft.Scales,"0e0c34",4,gap:.02f),wound.In("Lit gum",Craft.Storm,null,3,keeps:true),lure.In("Lure light",Craft.Stars,null,2,inner:.9f,keeps:true),voids.In("Tail fin",Craft.Vines,"1c1458",3,SX),voids.In("Side fin",Craft.Vines,"1c1458",3,SX),voids.In("Back spine",Craft.Stream,"1c1458",2,SZ),voids.In("Jaw bone",Craft.Fissure,"0e0c34",3,gap:.04f));
        // A piece of night to look through. Blows bend in it.
        Work("catalog:Voidwalker:2:Void Veil",voids.In("Night lens",Craft.Stars,null,7,inner:.8f,keeps:true),lure.In("Gold cradle",Craft.Runes,"4a300c",11,SZ,width:.1f,keeps:true),wound.In("Claw stone",Craft.Crystal,"4c0c38",2,gap:.05f,keeps:true));
        // Somebody else's night is folded in here.
        Work("book:Vhul",voids.In("Envelope back",Craft.Stars,"0c0828",6,inner:.8f),voids.In("Paper flap",Craft.Vines,"1a1450",4,width:.07f),wound.In("Wax",Craft.Runes,"4c0414",2,gap:.07f,width:.1f),lure.In("Seal eye",Craft.Storm,null,2,keeps:true),voids.In("Lit fold",Craft.Stream,null,4,SZ,keeps:true),voids.In("Paper scrap",Craft.Stars,"100a34",2,keeps:true));
        // Each skin has less dark in it than the last.
        Work("book:Naruk",voids.In("Onion skin",Craft.Vines,"221058",5,SZ,width:.08f,keeps:true),soul.In("Petal",Craft.Stream,"0c4058",2,SZ,keeps:true),voids.In("Onion tip",Craft.Stream,null,3,SZ,keeps:true));
        // A clear bar with all the colours caught in it, trying the ends.
        Work("book:Thol",voids.In("Prism glass",Craft.Crystal,null,7,SZ,width:.05f,keeps:true,power:.8f),lure.In("Gold cap",Craft.Runes,"4a300c",4,gap:.05f),wound.In("Colour shard",Craft.Storm,null,2,SZ,keeps:true),voids.In("Glass break",Craft.Crystal,null,2,keeps:true),voids.In("Glass edge",Craft.Stream,null,6,SZ,width:.12f));
        // The map of a sky that was broken, and goes back together star by star.
        Work("book:Kesh",deep.In("Night piece",Craft.Stars,"08081f",6,inner:.8f,keeps:true),deep.In("Small piece",Craft.Stars,"121038",3,inner:.8f,keeps:true),lure.In("Cut edge",Craft.Stream,null,3,SZ,width:.13f),lure.In("Sky star",Craft.Crystal,null,2,keeps:true));
        // A sweet with a sweet dream in it, and it is still warm.
        Work("book:Zamun",voids.In("Star foil",Craft.Stars,"1a1050",6,SZ,inner:.7f),lure.In("Toffee heart",Craft.Stream,"5a2c08",4,SZ,width:.09f,inner:.6f,keeps:true),lure.In("Pulled toffee",Craft.Stream,"5a2c08",7,SZ,width:.1f,keeps:true),voids.In("Foil stripe",Craft.Stream,null,5,SZ));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfVoidwalker()
    {
        Go("catalog:Voidwalker:1:Hollow Fist",Rush(1,1.6f,.06f,-.4f,.28f));
        Go("catalog:Voidwalker:2:Draw Fire",Out(2,.5f,.03f,.62f,.4f,.3f,Gait.Walk));
    }
}
