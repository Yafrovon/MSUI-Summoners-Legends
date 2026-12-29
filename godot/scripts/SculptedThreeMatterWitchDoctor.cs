using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Troll Witch Doctor's things. Every mask is somebody. The light comes from behind the carving.
public partial class Valley
{
    static void ThreeMatterOfWitchDoctor()
    {
        ThreePower hex=new("d050ff","fbe0ff"),loa=new("30ffc0","f0fffa"),fire=new("ff7018","fff0a0"),gold=new("ffc030","fffacc"),grief=new("7060ff","ecE8ff"),leaf=new("80ff40","f8ffe0");
        // It is only a cushion. It is also the foe.
        Work("catalog:Troll Witch Doctor:1:Fetish Pin",hex.In("Cushion lobe",Craft.Vines,"2c0c34",3,SZ,.03f,.1f),hex.In("Bone needle",Craft.Runes,"5c5038",6,SZ,.03f,.12f),hex.In("Venom bulb",Craft.Storm,null,3,keeps:true),gold.In("Cushion cord",Craft.Stream,"4a3008",7),loa.In("Felt leaf",Craft.Vines,"4c4a34",2));
        // The spirits come up through the cane and the bowl spells them out.
        Work("catalog:Troll Witch Doctor:2:Spirit Water",loa.In("Stone bowl",Craft.Runes,"343a4c",7,gap:.05f,width:.09f,keeps:true),loa.In("Bamboo barrel",Craft.Stream,"2c4a14",6,SX,.02f,.09f),loa.In("Barrel ring",Craft.Char,"44541c",3),loa.In("Bamboo post",Craft.Grain,"1c3c14",5,SZ));
        // A brew that is in a hurry to be drunk.
        Work("catalog:Troll Witch Doctor:2:Quick Brew",loa.In("Pot belly",Craft.Fissure,"481a0c",5,SZ,.06f,.08f),loa.In("Lid dome",Craft.Vines,"0c3c38",4,keeps:true),loa.In("Pot band",Craft.Runes,"0c3c38",9,gap:.04f,width:.1f),loa.In("Cup shell",Craft.Stream,"1c3c14",2,keeps:true),gold.In("Cup rim",Craft.Stream,"4a3008",4));
        // The dead one behind this face is not at rest.
        Work("book:Senji",fire.In("Red wood face",Craft.Fissure,"38100c",7,SZ,.06f,.075f),fire.In("Flame crest",Craft.Stream,"6a2408",2,SZ,width:.13f,keeps:true),fire.In("Eye ring",Craft.Storm,"6a5030",2,keeps:true),fire.In("Jaw block",Craft.Runes,"38100c",3,gap:.05f),fire.In("Brow",Craft.Fissure,"14101c",3,gap:.06f));
        // The river looks out of the frog.
        Work("book:Talu",loa.In("Frog face",Craft.Scales,"0c3a34",6,SZ,width:.07f),gold.In("Frog lip",Craft.Stream,"0c2a2c",4),gold.In("Eye mound",Craft.Stars,"0c3a34",2,inner:.8f,keeps:true),loa.In("Frog tongue",Craft.Stream,null,5,SZ,keeps:true),gold.In("Frog eye",Craft.Storm,null,2,keeps:true),loa.In("Frog back",Craft.Scales,"0c3a34",2));
        // One leaf that has breathed for a whole forest.
        Work("book:Omai",leaf.In("Leaf face",Craft.Vines,"1c4418",7,SZ,.02f,.08f),leaf.In("Leaf brow",Craft.Vines,"1c4418",2),leaf.In("Cheek",Craft.Stars,"6a3020",2,inner:.8f),leaf.In("Blowing mouth",Craft.Stream,"5a1810",2,keeps:true));
        // The gilt was beaten so thin that the sun behind it comes through.
        Work("book:Zali",gold.In("Gilt face",Craft.Fissure,"6a4408",6,SZ,.03f,.07f,inner:.8f),gold.In("Ray blade",Craft.Stream,"6a4408",2,SX,width:.13f,keeps:true),fire.In("Gilt rim",Craft.Runes,"481a0c",8,width:.1f,keeps:true));
        // It has been crying since before the wood was cut.
        Work("book:Zulra",grief.In("Pale face",Craft.Fissure,"4c4a5c",6,-SZ,.05f,.075f),grief.In("Painted tear",Craft.Stream,null,2,-SZ,keeps:true),grief.In("Hollow eye",Craft.Stars,"0c0818",2,inner:.9f,keeps:true),grief.In("Black plume",Craft.Vines,"1c0c30",3,SZ),grief.In("Hair plait",Craft.Weave,"0c0814",4,-SZ),grief.In("Drawn thread",Craft.Stream,null,8,SZ,width:.14f));
    }
}
