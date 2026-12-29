using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Necromancer's things. Household goods of the dead: grave green, candle gold and a violet that is grief.
public partial class Valley
{
    static void ThreeMatterOfNecromancer()
    {
        ThreePower grave=new("50ff90","f0fff4"),grief=new("9860ff","f2e6ff"),gold=new("ffb030","fff6c8"),blood=new("ff2848","ffc8c0"),sea=new("38b8ff","f2fdff");
        // The needle has been through one shroud already and brought some of it along.
        Work("catalog:Necromancer:1:Grave Pin",grave.In("Needle",Craft.Runes,"2c2444",7,SX,.03f,.13f),grave.In("Clasp skull",Craft.Fissure,"5c5444",2,gap:.09f,keeps:true),grave.In("Pin coil",Craft.Stream,"1e183c",4,width:.13f),grief.In("Pin back",Craft.Stream,"1e183c",6,SX,width:.12f),grave.In("Clasp jaw",Craft.Fissure,"4c4434",2,gap:.06f));
        // The groove is a road and somebody is walking on it.
        Work("catalog:Necromancer:2:Mourning Bell",grief.In("Record face",Craft.Stream,"0c0818",6,width:.07f),grief.In("Horn shell",Craft.Vines,"3c2860",7,SZ,width:.07f,keeps:true),grief.In("Horn throat",Craft.Stars,null,4,SZ,inner:.9f,keeps:true),gold.In("Petal rib",Craft.Stream,null,5,SZ,width:.13f,keeps:true),grief.In("Case",Craft.Fissure,"181224",5,gap:.04f),blood.In("Record label",Craft.Runes,"4a0c20",2),gold.In("Tone arm",Craft.Stream,"4a300c",4,width:.13f));
        // The red in the glass is not a dye. It climbs because it is being called.
        Work("catalog:Necromancer:2:Cold Hand",blood.In("Red bulb",Craft.Fissure,"38040c",3,SZ,.06f,.1f),blood.In("Red column",Craft.Stream,"38040c",8,-SZ,width:.14f),sea.In("Frost blade",Craft.Frost,null,2,SZ,width:.1f,keeps:true),grave.In("Bone board",Craft.Fissure,"54482e",6,SZ,.05f,.08f),gold.In("Bulb ring",Craft.Stream,"4a300c",3));
        // The bars are coffin wood. The threads are what the ember says to them.
        Work("book:Morten",blood.In("Cross bar",Craft.Grain,"2c140c",7,SX,.05f,.11f),blood.In("Long bar",Craft.Grain,"24100c",7,SY,.05f,.11f),blood.In("Tail bar",Craft.Grain,"2c140c",5,SX,.05f),blood.In("Ember thread",Craft.Char,null,12,SZ,width:.14f),gold.In("Bar boss",Craft.Crystal,"4a300c",2,gap:.07f));
        // The board is a dark sea with letters moving on it.
        Work("book:Velis",sea.In("Board inlay",Craft.Runes,"0a1c38",9,default,.03f,.09f,keeps:true),sea.In("Sea lens",Craft.Storm,null,3,inner:.8f,keeps:true),sea.In("Pointer heart",Craft.Fissure,"341c10",4,gap:.06f),gold.In("Lens rim",Craft.Stream,"4a300c",4),grief.In("Board",Craft.Grain,"14101c",9,SX),gold.In("Moon",Craft.Stars,"5c5444",2,keeps:true),gold.In("Sun",Craft.Char,"5a380c",2,keeps:true));
        // The disc is cold silver. What it hears is green.
        Work("book:Arvik",grave.In("Disc heart",Craft.Storm,null,2,keeps:true),grave.In("Disc body",Craft.Runes,"343c50",4,gap:.05f,width:.11f),gold.In("Disc gold rim",Craft.Stream,"4a300c",5),grave.In("Living hose",Craft.Stream,null,12,-SZ,width:.14f),grave.In("Disc hose",Craft.Stream,null,9,-SZ,width:.14f),grief.In("Dead hose",Craft.Stars,null,9,SZ),gold.In("Knot ball",Craft.Crystal,"4a300c",2));
        // The prayers were written on the inside, and show through.
        Work("book:Ossa",gold.In("Whipped linen",Craft.Runes,null,14,SZ,width:.09f),gold.In("Wound linen",Craft.Runes,"7a6c4c",5,SX,.02f,.09f,keeps:true),gold.In("Winding edge",Craft.Stream,"6a5830",3,width:.12f),gold.In("Body wrap",Craft.Weave,null,9,SZ,width:.09f,keeps:true),gold.In("Roll cap",Craft.Stars,"5a380c",2,inner:.8f,keeps:true));
        // Violet, and not from any living flower.
        Work("book:Nyrell",blood.In("Drawn life",Craft.Storm,null,5,SZ),gold.In("Barrel band",Craft.Runes,"4a300c",5,width:.13f),grief.In("Plunger seal",Craft.Stars,"100820",3,inner:.8f),grief.In("Plunger rod",Craft.Stream,"1e183c",6,SX,width:.14f),grief.In("Needle",Craft.Stream,"3c4458",3,SX,width:.14f),gold.In("Thumb ring",Craft.Stream,"4a300c",3));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfNecromancer()
    {
        Go("catalog:Necromancer:2:Cold Hand",Out(2,.46f,.03f,.6f,.44f,-.5f,Gait.Walk));
        Go("book:Arvik",Rush(3,1.4f,.3f,.7f,.6f)with{Last=2.2f});
        Go("book:Ossa",Out(3,.42f,.06f,1.0f,.46f,0,Gait.Walk,0));
    }
}
