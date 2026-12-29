using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Gnome Tinker's machines. One power to a machine: a current, wound time, or a light with a purpose.
public partial class Valley
{
    static void ThreeMatterOfTinker()
    {
        ThreePower arc=new("18b8ff","d8fbff"),hot=new("ff9018","fff0b0"),pink=new("ff50c0","ffe0f8"),mint=new("30ffb0","ecfff4");
        // The jaw is a letter of force. Runes run up the handle and the jaw is white by the time it shuts.
        Work("catalog:Gnome Tinker:1:Spanner",arc.In("Spanner body",Craft.Runes,"1c2440",7,SX,.02f,.085f),hot.In("Grip ring",Craft.Stream,"4a3010",3),hot.In("Hanging eye",Craft.Char,"4a3010",3,gap:.07f),hot.In("Nut",Craft.Crystal,"6a3c08",3,gap:.08f,keeps:true),arc.In("Lit inlay",Craft.Storm,"0c3050",3,power:1.3f));
        // Light is what it mends with. It turns down the thread, through the plate and into the four pins.
        Work("catalog:Gnome Tinker:2:Field Repair",arc.In("Clamp frame",Craft.Traces,"1a2444",6,-SZ,.02f),hot.In("Patch plate",Craft.Traces,"4a2210",5,width:.08f,keeps:true),hot.In("Screw",Craft.Stream,"5a3c10",4,-SZ,width:.12f),hot.In("Tommy bar",Craft.Runes,"5a3c10",4,SX),arc.In("Frame inlay",Craft.Storm,"0c3050",4,SZ),arc.In("Pin",Craft.Crystal,"103c58",3,-SZ,.06f,keeps:true));
        // Wound time. Every turn puts another band of light on the shaft.
        Work("catalog:Gnome Tinker:2:Wind Up",hot.In("Mainspring",Craft.Stream,"3a2408",9,SZ,width:.1f),hot.In("Key wing",Craft.Vines,"4c3410",4,SX,.02f),hot.In("Key shaft",Craft.Stream,"4c3410",5,-SZ,width:.12f),arc.In("Wing stone",Craft.Stars,"0c2c50",3,keeps:true));
        // Ground glass with the aim already drawn in it. Only the rims and the red line speak.
        Work("book:Fizz",hot.In("Lens rim",Craft.Stream,"3a2408",6,SX,width:.1f),arc.In("Lens",Craft.Crystal,null,4,width:.05f,keeps:true),arc.In("Rail",Craft.Traces,"181e34",6,SX),hot.In("Shoulder clip",Craft.Char,"4c3010",3,gap:.06f));
        // A storm in the breech. Each dart takes some with it.
        Work("book:Brix",arc.In("Breech",Craft.Storm,"101830",3,gap:.03f),hot.In("Barrel",Craft.Stream,"3c260c",5,SX,width:.09f),hot.In("Brass leaf",Craft.Traces,"4a3010",3,keeps:true),arc.In("Turret floor",Craft.Traces,"141a30",4),arc.In("Dart head",Craft.Crystal,"0c4060",3,SX,.07f,keeps:true),arc.In("Dart shank",Craft.Stream,"141c34",4,SX));
        // The bob is a small sun on a wire and the plate counts it.
        Work("book:Wizzle",hot.In("Bob",Craft.Char,"3a1408",3,gap:.08f,keeps:true),hot.In("Wheel plate",Craft.Runes,"3c280c",5,gap:.02f,width:.09f),arc.In("Anchor arms",Craft.Stream,"161e38",4,SX,width:.1f),hot.In("Loose tooth",Craft.Char,"5a3c10",3,gap:.08f,keeps:true),hot.In("Pendulum rod",Craft.Stream,"3c280c",5,-SZ,width:.12f),pink.In("Ruby pallet",Craft.Crystal,"50081c",3,gap:.07f,keeps:true));
        // Five plates, one circuit. It closes when they nest.
        Work("book:Pip",arc.In("Nested plate",Craft.Traces,"16203c",6,SZ,width:.08f,keeps:true),hot.In("Plate rivet",Craft.Crystal,"5a3408",2,keeps:true));
        // A live coil that has been told to calm down.
        Work("book:Hexley",mint.In("Live coil",Craft.Stream,"0c3434",10,SZ,width:.12f),mint.In("Corkscrew",Craft.Stream,"0c3434",7,SZ,width:.12f),hot.In("Copper cap",Craft.Traces,"4a2010",5,gap:.03f),pink.In("Spring clip",Craft.Storm,"181e34",4,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfTinker()
    {
        Go("catalog:Gnome Tinker:1:Spanner",Rush(1,1.4f,.02f,-.6f,.3f));
    }
}
