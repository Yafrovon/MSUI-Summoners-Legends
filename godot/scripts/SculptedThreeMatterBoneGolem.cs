using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Bone Golem's bones. Marrow is the power: it shows as a slow gold light, or violet where a grudge has got in.
public partial class Valley
{
    static void ThreeMatterOfBoneGolem()
    {
        ThreePower marrow=new("ffa820","fff6c4"),grudge=new("9850ff","f4e0ff"),blood=new("ff4020","ffdca0"),tide=new("30b8ff","f0fdff");
        // The marrow is awake. It goes to the end that hits.
        Work("catalog:Bone Golem:1:Rib Club",marrow.In("Bone shaft",Craft.Fissure,"5a4a34",5,SX,.07f,.09f),marrow.In("Bone knuckle",Craft.Char,"6a583c",2,gap:.08f),blood.In("Bound cord",Craft.Stream,"4a0c08",2,width:.13f));
        // Every rib was a name. They light in turn down the spine.
        Work("catalog:Bone Golem:2:Rib Cage",grudge.In("Rib",Craft.Stream,"5a5040",5,SZ,width:.11f,keeps:true),grudge.In("Vertebra",Craft.Runes,"54482e",2,gap:.07f,width:.12f,keeps:true),grudge.In("Half breastbone",Craft.Fissure,"5a5444",7,gap:.03f,width:.09f));
        // Bricks of fired bone with an old oath in each. The mortar is what binds them to it.
        Work("catalog:Bone Golem:2:Bone Wall",marrow.In("Brick",Craft.Runes,"5c543c",2,SX,.06f,.11f,keeps:true),grudge.In("Trowel blade",Craft.Storm,"4a4660",4,keeps:true),marrow.In("Marrow mortar",Craft.Char,null,8,SZ,width:.12f,keeps:true),blood.In("Trowel grip",Craft.Grain,"4a0c08",3));
        // The skull counts for the whole arm. It has seen where the stone will land.
        Work("book:Knell",blood.In("Skull weight",Craft.Fissure,"5a4e38",4,-SZ,.08f,.1f,keeps:true),blood.In("Skull jaw",Craft.Fissure,"4a3e2c",3,gap:.07f),marrow.In("Bone shaft",Craft.Stream,"4a3e2c",6,SX,.02f,.1f),blood.In("Shield disc",Craft.Runes,"4a100c",4,gap:.05f,width:.11f),marrow.In("Bone knuckle",Craft.Char,"5a4c34",2,gap:.06f));
        // Skins painted with a sea that still has its tides.
        Work("book:Rook",tide.In("Screen skin",Craft.Stream,"0c2444",4,SX,width:.08f,keeps:true),tide.In("Painted wave",Craft.Scales,null,4,SX,width:.09f,keeps:true),tide.In("Painted moon",Craft.Stars,null,2,inner:.8f,keeps:true),marrow.In("Bone shaft",Craft.Fissure,"54482e",5,SZ,.05f,.1f,keeps:true),tide.In("Screen rail",Craft.Runes,"4a3e2c",5,SZ,width:.13f));
        // It only looks like a toy. Solve it wrong and it closes for good.
        Work("book:Grist",marrow.In("Cube heart",Craft.Char,"5a2c08",3,gap:.1f,keeps:true),tide.In("Carved tile",Craft.Runes,"0c3450",1.7f,default,.05f,.13f,keeps:true),marrow.In("Cube bone",Craft.Fissure,"4a3e2c",2,gap:.06f),marrow.In("Turn cube",Craft.Fissure,"54482e",2,gap:.06f));
        // The jug was thrown from ash. The marrow in it comes out through the cracks as light.
        Work("book:Cair",marrow.In("Jug wall",Craft.Fissure,"5c5644",5,-SZ,.05f,.07f,inner:.7f,keeps:true),marrow.In("Marrow seam",Craft.Char,null,4,SZ,keeps:true),marrow.In("Shoulder band",Craft.Runes,"4a300c",9,gap:.03f,width:.11f,keeps:true),marrow.In("Jug handle",Craft.Stream,"4c4634",6,SZ,width:.12f),marrow.In("Foot ring",Craft.Stream,"4a300c",6));
        // The bone it was made from was once caught in a trap.
        Work("book:Varn",grudge.In("Collar bone",Craft.Fissure,"4a3e2c",9,SZ,.07f,.1f),grudge.In("Trap tooth",Craft.Stream,"5c5644",2,SY,width:.14f),grudge.In("Trap pan",Craft.Runes,"1c1038",4,gap:.05f,width:.11f,keeps:true),grudge.In("Trap bar",Craft.Fissure,"4a3e2c",7,SZ,.05f),grudge.In("Chain link",Craft.Stream,"1c1434",2,width:.14f,keeps:true),marrow.In("Trap spring",Craft.Char,"5a2c08",2,gap:.06f));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfBoneGolem()
    {
        Go("catalog:Bone Golem:1:Rib Club",Rush(1,2.0f,.02f,-.5f,.3f)with{Land=.72f,Thud=.1f});
        Go("catalog:Bone Golem:2:Rib Cage",Out(2,.44f,.03f,.78f,.36f,0,Gait.Walk,0)with{Land=1.05f,Thud=.14f});
    }
}
