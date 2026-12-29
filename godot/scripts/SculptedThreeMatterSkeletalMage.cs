using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Skeletal Mage's bones. It has forgotten its spells, but its bones have not.
public partial class Valley
{
    static void ThreeMatterOfSkeletalMage()
    {
        ThreePower wit=new("a060ff","f6e8ff"),ice=new("48c8ff","f8ffff"),rose=new("ff3868","ffd8dc"),teal=new("30ffd0","f2fffb"),gold=new("ffb030","fff8c8");
        // The fish has a spell where its flesh was.
        Work("catalog:Skeletal Mage:1:Marrow Dart",wit.In("Rib bone",Craft.Stream,"5c5444",2,SZ,width:.14f),wit.In("Fish skull",Craft.Fissure,"5c5444",3,SX,.08f,.1f,keeps:true),wit.In("Tail bone",Craft.Vines,"5c5444",2),wit.In("Gill bone",Craft.Stream,"44381c",2));
        // Bones on strings. Each is lit from the marrow and they do not agree on the time.
        Work("catalog:Skeletal Mage:2:Rattle",teal.In("Long bone rail",Craft.Runes,"544a38",11,SZ,.05f,.13f,keeps:true),teal.In("Rail skull",Craft.Fissure,"544a38",3,gap:.09f,keeps:true),teal.In("Curtain cord",Craft.Stream,null,8,SZ,width:.14f),teal.In("Rail knuckle",Craft.Char,"544a38",2,gap:.07f));
        // The mirror was the last thing that saw her face, and keeps it.
        Work("catalog:Skeletal Mage:2:Bone Dust",rose.In("Lid mirror",Craft.Stars,"24384c",4,inner:.8f),wit.In("Compact case",Craft.Vines,"220c44",5,gap:.02f,width:.09f),gold.In("Case trim",Craft.Runes,"4a300c",7,gap:.03f,width:.1f),wit.In("Lid shell",Craft.Vines,"220c44",5,width:.09f),rose.In("Pressed dust",Craft.Storm,"5c5444",3),rose.In("Puff back",Craft.Weave,"5a2438",4,keeps:true));
        // The gears are toothed with a joke. The handle was a thigh and still wants to run.
        Work("book:Venn",rose.In("Gear teeth",Craft.Runes,"4a0c1c",4,gap:.05f,width:.11f),rose.In("Thigh handle",Craft.Fissure,"5c5444",4,SZ,.07f,.1f),gold.In("Beater yoke",Craft.Stream,"4a300c",4,SX),rose.In("Beater spine",Craft.Stream,"4a300c",4,-SZ,width:.14f),gold.In("Gear boss",Craft.Crystal,"4a300c",2),rose.In("Whisk axle",Craft.Stream,"4a300c",4,-SZ,width:.14f));
        // The cold in the tray is older than the bones that hold it.
        Work("book:Hesh",ice.In("Frost needle",Craft.Frost,null,5,SZ,width:.08f,keeps:true),ice.In("Tray wall",Craft.Fissure,"3c0c1c",4,gap:.07f,width:.1f),ice.In("Tray rib",Craft.Frost,"4c5464",3,SY,width:.11f),ice.In("Tray rail",Craft.Runes,"4c5464",5,SX,.04f,.12f),gold.In("Tray grip",Craft.Stream,"4a300c",2));
        // The bowls are knee caps. The rhythm is what holds her together.
        Work("book:Nox",teal.In("Castanet lip",Craft.Stream,"0c4438",6,width:.12f,keeps:true),teal.In("Castanet bowl",Craft.Fissure,"544a38",4,gap:.07f,width:.1f),rose.In("Cord knot",Craft.Weave,"4a0c1c",2),ice.In("Flake bone",Craft.Frost,null,2,keeps:true),ice.In("Beat wedge",Craft.Storm,null,2,keeps:true));
        // Every plate was somebody's shield finger.
        Work("book:Arel",gold.In("Ivory plate",Craft.Fissure,"4c4230",2,SZ,.07f,.11f,keeps:true),gold.In("Keystone bone",Craft.Runes,"5a380c",3,gap:.07f,width:.12f,keeps:true),gold.In("Mortar line",Craft.Stream,null,7,SZ,width:.14f,keeps:true));
        // The teeth hum. That is the spell coming out of the hair it was combed from.
        Work("book:Rasp",wit.In("Comb tooth",Craft.Stream,"220c44",3,-SY,.03f,.13f),wit.In("Comb spine",Craft.Runes,"181428",13,SX,.04f,.1f),wit.In("Spine inlay",Craft.Stream,null,10,SX,width:.14f),wit.In("Stuck tooth",Craft.Crystal,"3c3054",2,gap:.06f,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfSkeletalMage()
    {
        Go("catalog:Skeletal Mage:2:Rattle",Out(2,.4f,.04f,.7f,.48f,0,Gait.Walk,0)with{Last=1.5f});
        Go("catalog:Skeletal Mage:2:Bone Dust",Rush(2,1.3f,.26f,-.7f,.46f));
        Go("book:Venn",Out(3,.52f,.08f,.8f,.5f,-.4f,Gait.Run,0));
        Go("book:Nox",Out(3,.46f,.1f,.94f,.44f,0,Gait.Walk,0));
        Go("book:Rasp",Out(3,.38f,.06f,.74f,.46f,.7f,Gait.Walk,0));
    }
}
