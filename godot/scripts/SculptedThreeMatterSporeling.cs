using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Sporeling's things. It is all growing. The light is damp, green and rose, and moves at the speed of roots.
public partial class Valley
{
    static void ThreeMatterOfSporeling()
    {
        ThreePower spore=new("ff60b8","ffeef8"),leaf=new("70ff48","f8ffe8"),blue=new("4098ff","f0f8ff"),sun=new("ffb428","fff8cc"),glow=new("40ffd8","f2fffc"),plum=new("b060ff","f6e6ff");
        // A party in a paper horn. The pollen inside has started without you.
        Work("catalog:Sporeling:1:Pollen",sun.In("Popper cone",Craft.Stars,"0c1c50",4,-SX,inner:.8f),spore.In("Popper stripe",Craft.Stream,null,5,width:.12f),sun.In("Lid star",Craft.Storm,null,2,keeps:true),sun.In("Lid disc",Craft.Vines,"6a5c38",3,keeps:true));
        // The water goes up through the stem as light and comes out as rain.
        Work("catalog:Sporeling:2:Spore Mist",glow.In("Toadstool nozzle",Craft.Vines,"5a1438",3,SX,.03f,.1f,keeps:true),spore.In("Cap hood",Craft.Stream,"5a1438",2,width:.11f,keeps:true),plum.In("Arm hub",Craft.Storm,"28104c",3,inner:.8f,keeps:true),sun.In("Stand boss",Craft.Runes,"5a3c0c",3,gap:.05f),leaf.In("Root claw",Craft.Vines,"143c1c",2),glow.In("Water bulb",Craft.Stream,null,4,SZ,keeps:true));
        // Hung out where clean light can get at it.
        Work("catalog:Sporeling:2:Fresh Air",leaf.In("Clean cloth",Craft.Vines,null,6,SZ,width:.07f,keeps:true),spore.In("Post cap",Craft.Stars,"5a1438",3,inner:.8f,keeps:true),leaf.In("Post stem",Craft.Grain,"5c5438",6,SZ,.03f,.1f),plum.In("Stained cloth",Craft.Vines,null,5,SZ),sun.In("Peg wood",Craft.Runes,"5a3c0c",2,keeps:true),leaf.In("Washing line",Craft.Stream,null,14,SZ,width:.15f));
        // A kernel with a small sun's appetite.
        Work("book:Puff",sun.In("Kernel body",Craft.Fissure,"5a3808",4,SZ,.07f,.09f,keeps:true),sun.In("Kernel germ",Craft.Storm,null,2,keeps:true),sun.In("Corn lobe",Craft.Stars,"8a7844",2,inner:.8f,keeps:true),sun.In("Kernel cheek",Craft.Char,"5a3808",2));
        // The fringe shivers with what is inside.
        Work("book:Cap",glow.In("Fringe core",Craft.Stream,"0c4844",5,width:.09f),leaf.In("Healing drop",Craft.Storm,null,2,inner:.9f,keeps:true),spore.In("Pinata rope",Craft.Stream,null,9,SZ,width:.14f),spore.In("Pinata foot",Craft.Weave,"6a5c38",2));
        // It wants to be a tree and remembers the way down.
        Work("book:Pipkin",leaf.In("Key wing",Craft.Vines,"244c14",5,SX,.02f,.09f,keeps:true),leaf.In("Key nut",Craft.Storm,"1c4414",2,inner:.8f,keeps:true),leaf.In("Leaf blade",Craft.Vines,"1c4414",2,SZ,keeps:true),leaf.In("Wing rib",Craft.Stream,"143c1c",5,SX,width:.15f,keeps:true));
        // Each segment is a lantern of juice.
        Work("book:Sprig",sun.In("Segment",Craft.Storm,"6a3808",3,SZ,width:.09f,inner:.8f,keeps:true),sun.In("Orange peel",Craft.Comb,null,9,SZ,width:.08f,keeps:true),leaf.In("Orange leaf",Craft.Vines,"1c4414",2,keeps:true),leaf.In("Orange star",Craft.Stream,null,2,keeps:true));
        // The clay is from where the first mushroom stood.
        Work("book:Loam",leaf.In("Clay pot",Craft.Fissure,"48200f",4,SZ,.07f,.09f,keeps:true),plum.In("Pot band",Craft.Runes,"28104c",7,gap:.04f,width:.12f,keeps:true),leaf.In("Pot soil",Craft.Stars,"24140f",4,inner:.8f,keeps:true),leaf.In("First sprout",Craft.Stream,null,5,SZ,width:.12f,keeps:true),leaf.In("Shoot leaf",Craft.Vines,"1c4414",2,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfSporeling()
    {
        Go("catalog:Sporeling:1:Pollen",new(Goal.Foe,1.3f,new(.02f,0),new(.13f,.16f,0,.5f,Pace:Pace.Settle),new(.24f,.34f,0,0,Pace:Pace.Gather),new(.34f,.52f,.2f,.55f,Pace:Pace.Settle),new(.45f,.72f,0,0,Pace:Pace.Gather),new(.56f,.88f,-.1f,.5f,Pace:Pace.Settle),new(.68f,1,Pace:Pace.Gather),new(.72f,1),new(.96f,1),new(1.36f,0,Gait:Gait.Run,Look:Look.Home)){Last=.96f});
    }
}
