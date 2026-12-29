using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Centaur Windcaller's things. The plain's own wind: it runs along wood, brass and hide and is never inside one place for long.
public partial class Valley
{
    static void ThreeMatterOfWindcaller()
    {
        ThreePower wind=new("50e0ff","f4ffff"),grass=new("50ffa0","f0fff6"),sun=new("ffb430","fff8cc"),clay=new("ff6a30","ffe4b8");
        // The glass holds one gust. The fins are already moving in it.
        Work("catalog:Centaur Windcaller:1:Wind Dart",wind.In("Glass point",Craft.Storm,"14506c",3,SX,inner:.6f),wind.In("Sail fin",Craft.Stream,"5a1c10",3,-SX,width:.09f),wind.In("Dart shaft",Craft.Grain,"3c2010",5,SX,.02f,.09f),sun.In("Gold collar",Craft.Runes,"4a3008",3));
        // The bells are old breath cast in brass. Each one lights with its own note.
        Work("catalog:Centaur Windcaller:2:Running Song",sun.In("Bell shell",Craft.Vines,"5a380c",3,SZ,.02f,.09f,keeps:true),wind.In("Bell mouth",Craft.Stream,"2a1810",2,keeps:true),grass.In("Hide strap",Craft.Runes,"3a2010",12,SZ,width:.09f));
        // A measure of a country, in gold. Each stride writes itself on the legs.
        Work("catalog:Centaur Windcaller:2:Long Step",grass.In("Leg",Craft.Runes,"4a320c",7,-SZ,.03f,.1f),grass.In("Hinge disc",Craft.Stream,"4a320c",3,keeps:true),clay.In("Hinge stone",Craft.Crystal,"5a1408",2,gap:.06f,keeps:true),wind.In("Steel point",Craft.Storm,"184c68",2,SZ,keeps:true),grass.In("Scribed arc",Craft.Stream,null,6,SZ,keeps:true));
        // The wind is kept in the cloth. That is why it stands out straight.
        Work("book:Arukh",wind.In("Windsock",Craft.Stream,"6a2c18",9,SZ,width:.08f,keeps:true),wind.In("Pole",Craft.Vines,"3c2410",7,SZ,.02f,.09f),sun.In("Mouth ring",Craft.Runes,"4a3008",6),sun.In("Pole ball",Craft.Crystal,"5a3808",2,keeps:true));
        // A wheel that lifts time out of a river. The buckets are lit by what they carry.
        Work("book:Mereh",wind.In("Wheel rim",Craft.Runes,"3c2410",10,gap:.03f,width:.09f),wind.In("Bucket water",Craft.Storm,null,2,keeps:true),wind.In("Bucket",Craft.Stream,"4a320c",3,width:.1f),grass.In("Axle boss",Craft.Crystal,"0c4438",3,gap:.05f,keeps:true),wind.In("Spoke",Craft.Stream,"341c10",3,SZ,width:.14f),wind.In("Headwater",Craft.Stream,null,5,SZ,keeps:true));
        // Batons that hand on the run itself.
        Work("book:Kharu",sun.In("Baton body",Craft.Stream,"5a1810",5,SX,.02f,.1f),wind.In("End stone",Craft.Stars,"14506c",2,inner:.8f,keeps:true),sun.In("Gold band",Craft.Runes,"4a3008",3),wind.In("Baton wing",Craft.Vines,"4c5a64",3,SX,keeps:true));
        // A sledge of living withies. Green runs in them again.
        Work("book:Asha",grass.In("Withy",Craft.Grain,"1c3420",6,SZ,width:.12f,keeps:true),grass.In("Runner",Craft.Vines,"0c4034",5,SY,.02f,.1f,keeps:true),grass.In("Stake",Craft.Stream,"3a2010",5,SZ,width:.13f),sun.In("Sun knot",Craft.Weave,"5a4418",2,keeps:true));
        // The straw remembers the field, and the field was full of wind.
        Work("book:Dorn",sun.In("Straw",Craft.Stream,"5a380c",2,-SZ,width:.13f),wind.In("Broomstick",Craft.Runes,"3c2410",8,-SZ,.03f,.1f),clay.In("Red binding",Craft.Weave,"5a1408",3),grass.In("Stick stone",Craft.Crystal,"0c4438",2,gap:.06f,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfWindcaller()
    {
        Go("catalog:Centaur Windcaller:1:Wind Dart",Out(1,.46f,.02f,.4f,.18f,1.1f));
    }
}
