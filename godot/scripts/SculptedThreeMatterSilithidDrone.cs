using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Silithid Drone's things. The hive makes its tools out of itself: chitin with acid in the seams, wax with heat in the cells.
public partial class Valley
{
    static void ThreeMatterOfSilithidDrone()
    {
        ThreePower acid=new("a8ff20","fdffd8"),honey=new("ffa818","fff6c0"),wing=new("40d8ff","f2ffff"),hive=new("b858ff","f8e4ff"),ember=new("ff5c18","ffe8a0");
        // The blades are still growing. The acid is in the seams.
        Work("catalog:Silithid Drone:1:Mandible",acid.In("Mandible blade",Craft.Vines,"34200c",5,SX,.05f,.09f),honey.In("Blade ridge",Craft.Stream,"5a3808",5,SX,width:.14f),acid.In("Seed body",Craft.Storm,"4a3008",2,keeps:true),acid.In("Heel band",Craft.Runes,"4a3008",3,gap:.05f));
        // The wheel was bitten into shape and it is still wet.
        Work("catalog:Silithid Drone:2:Double Cut",acid.In("Zigzag blade",Craft.Storm,"2c4408",4,width:.09f),honey.In("Disc face",Craft.Comb,"34200c",5,gap:.05f,width:.1f,keeps:true),acid.In("Turned handle",Craft.Vines,"201624",5,SX,.03f,.1f),honey.In("Fork",Craft.Stream,"5a3808",3,width:.13f));
        // The shell is a honey lamp and the snail carries it slowly on purpose.
        Work("catalog:Silithid Drone:2:Acid Trail",honey.In("Shell coil",Craft.Scales,"5a3808",2,SX,.03f,.11f),acid.In("Snail foot",Craft.Stream,"2c5408",5,SX,width:.09f,inner:.7f),acid.In("Snail neck",Craft.Stream,"2c5408",3,inner:.7f),acid.In("Eye stalk",Craft.Stream,"2c5408",3,SZ,width:.13f));
        // Nineteen cells and a small fire in each one.
        Work("book:Tik",ember.In("Wax cell",Craft.Char,"44280c",2,gap:.08f,width:.12f),ember.In("Swatter handle",Craft.Grain,"34200c",7,SY,.05f,.1f),honey.In("Handle ferrule",Craft.Runes,"5a3808",3,gap:.05f),ember.In("Grip wrap",Craft.Weave,"4a1408",2));
        // Quick because the wings are only light and the veins hold them.
        Work("book:Ziri",wing.In("Wing vein",Craft.Stream,null,6,SX,width:.16f,keeps:true),wing.In("Thorax plate",Craft.Scales,"0c4434",3,gap:.04f,keeps:true),wing.In("Thorax",Craft.Scales,"0c2c4c",3,gap:.04f,keeps:true),wing.In("Dragonfly head",Craft.Comb,"0c2c4c",4,width:.1f,keeps:true),wing.In("Time wedge",Craft.Storm,null,2,keeps:true),wing.In("Tail bead",Craft.Runes,"0c2c4c",3,SX,width:.12f,keeps:true),honey.In("Tail fork",Craft.Stream,"4a2c08",3,SX,keeps:true),wing.In("Glass wing",Craft.Traces,null,5,SX,width:.08f,keeps:true));
        // The paint is alive in the bristles before it touches anything.
        Work("book:Rix",ember.In("Bristle lock",Craft.Stream,"5c5030",3,-SZ,width:.12f),honey.In("Brass ferrule",Craft.Comb,"5a3808",5,gap:.04f,width:.1f),honey.In("Brush handle",Craft.Grain,"34200c",5,-SZ,.04f,.1f),ember.In("Brand paint",Craft.Char,null,5,SZ,width:.12f,keeps:true),ember.In("Break paint",Craft.Char,null,5,SZ,width:.12f,keeps:true),honey.In("Ferrule bead",Craft.Stream,"5a3808",4));
        // Royal jelly glows. It is how the young find it in the dark.
        Work("book:Luma",honey.In("Dipper plate",Craft.Comb,"4a2c08",4,default,.05f,.1f,keeps:true),honey.In("Jelly string",Craft.Stream,null,5,SZ,width:.12f,keeps:true),honey.In("Falling jelly",Craft.Stars,null,3,inner:.8f,keeps:true),honey.In("Dipper handle",Craft.Runes,"34200c",6,-SZ,.04f,.11f),honey.In("Handle",Craft.Stream,"5a3808",3));
        // Each ring of it bit something once. The light runs down the rings as it goes.
        Work("book:Skit",hive.In("Ring plate",Craft.Scales,"240c3c",3,SX,.05f,.11f,keeps:true),hive.In("Back scale",Craft.Runes,"2c1048",2,gap:.06f,width:.12f,keeps:true),ember.In("Head shell",Craft.Fissure,"481808",3,gap:.07f,keeps:true),hive.In("Charge pearl",Craft.Storm,null,2,inner:.9f,keeps:true),ember.In("Claw",Craft.Stream,"481408",2,width:.13f),honey.In("Shed claw",Craft.Fissure,"5a3808",2,gap:.06f,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfSilithidDrone()
    {
        var burrow=new Turf("",Mouth.Comb,"b8f040","fbffd8","1c1424",Kerb.Claw,6,Poise.Fold,Order.Spiral){Stuff="5b3a78",Craft=Craft.Scales};
        Go("catalog:Silithid Drone:1:Mandible",Burrow(1,1.5f,.04f,.4f,1.5f,burrow,.8f,.22f,.5f));
        Go("catalog:Silithid Drone:2:Double Cut",Charge(2,.44f,.2f,1.3f,Goal.Foe));
        Go("catalog:Silithid Drone:2:Acid Trail",Burrow(2,1.4f,.14f,.68f,1.6f,burrow,.85f,.3f,-.7f));
        Go("book:Tik",Swoop(3,1.3f,1.2f,.9f,.86f,over:.08f));
        Go("book:Ziri",new(Goal.Foe,1.1f,new(.5f,0),new(.72f,.4f,-1.1f,.8f,Gait:Gait.Run,Pace:Pace.Settle),new(.98f,.44f,-1.0f,.9f),new(1.2f,.8f,1.0f,.7f,Gait:Gait.Run,Pace:Pace.Settle),new(1.42f,.82f,.9f,.8f),new(1.6f,1,0,.4f,-14,Pace:Pace.Gather),new(1.92f,1,0,.5f),new(2.7f,0,Gait:Gait.Run)){Last=1.92f});
        Go("book:Rix",Out(3,.48f,.06f,.66f,.5f,-.9f)with{Last=2.1f});
        Go("book:Skit",Burrow(3,.7f,.3f,1.06f,1.7f,burrow,.9f,.4f)with{Goal=Goal.Middle,Blow=false});
    }
}
