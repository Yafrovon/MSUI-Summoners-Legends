using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Arcane Devourer's things. Everything here is food: sugar, thread, tin and paper with mana gone all through it.
public partial class Valley
{
    static void ThreeMatterOfDevourer()
    {
        ThreePower mana=new("a050ff","f8e4ff"),sweet=new("ff48b0","ffe8f6"),blue=new("4098ff","f0f8ff"),gold=new("ffb428","fff8c8"),mint=new("40ffa8","f2fff8"),toy=new("ff5a30","ffe8b0");
        // The teeth are wound up. The spell turns with the key.
        Work("catalog:Arcane Devourer:1:Arc Bite",mana.In("Tooth",Craft.Storm,"5c5470",2,SZ,keeps:true),sweet.In("Gum",Craft.Vines,"5a0c40",2,width:.1f),mana.In("Jaw plate",Craft.Traces,"1c0c44",5,width:.1f),gold.In("Key",Craft.Runes,"5a3c0c",2),mana.In("Boot",Craft.Stars,"140c30",2,inner:.8f));
        // The stripes are the flavour and the flavour is somebody's magic.
        Work("catalog:Arcane Devourer:2:Siphon",mana.In("Straw stripe",Craft.Stream,"3a1868",7,SZ,width:.12f),sweet.In("Straw",Craft.Stars,"2a1c50",9,SZ,inner:.7f),gold.In("Gulp of light",Craft.Storm,null,2,keeps:true));
        // The patch was a guard once. The thread still holds a ward in every stitch.
        Work("catalog:Arcane Devourer:2:Fray",blue.In("Patch field",Craft.Weave,"0c1c4c",5,SZ,width:.1f),gold.In("Patch cloth",Craft.Weave,"5a3c0c",6,width:.08f),gold.In("Patch star",Craft.Crystal,"6a6048",3,gap:.05f),mana.In("Handle",Craft.Runes,"1c0c44",4,SX,.03f,.1f),mana.In("Long prong",Craft.Storm,"344058",2,-SZ,keeps:true),gold.In("Pulled thread",Craft.Stream,null,10,SZ,width:.16f,keeps:true));
        // The dancer never stopped. The tune is cut into the drum as light.
        Work("book:Luxis",gold.In("Drum",Craft.Runes,"4a300c",8,SX,.04f,.1f,keeps:true),toy.In("Box side",Craft.Vines,"480c10",5,SZ,.02f,.09f,keeps:true),toy.In("Inlaid flame",Craft.Stream,null,2,SZ,keeps:true),toy.In("Lid glass",Craft.Storm,null,4,keeps:true),toy.In("Lid",Craft.Vines,"480c10",6),blue.In("Tine",Craft.Stream,"344458",3,SY,width:.13f,keeps:true),gold.In("Gold band",Craft.Stream,"4a300c",9));
        // Everything it ever caught has made the mitt a little heavier.
        Work("book:Rune",mana.In("Padded mitt",Craft.Fissure,"0c2458",5,SZ,.05f,.08f,inner:.7f),mana.In("Thumb",Craft.Fissure,"0c2458",3,gap:.05f),gold.In("Mitt star",Craft.Crystal,"5a3c0c",2,keeps:true),mana.In("Spring box",Craft.Stars,"140c30",4,inner:.8f),gold.In("Fed ring",Craft.Runes,"4a300c",6,width:.12f),mana.In("Tong bar",Craft.Stream,"28344c",2,SX,width:.13f));
        // Every ball in the globe is a different small spell.
        Work("book:Vint",mint.In("Given ball",Craft.Storm,null,2,inner:.8f,keeps:true),mint.In("Machine body",Craft.Vines,"0c3c28",5,SZ,.02f,.09f,keeps:true),gold.In("Slot plate",Craft.Runes,"4a300c",4,gap:.04f,keeps:true),gold.In("Neck band",Craft.Stream,"4a300c",7,keeps:true),toy.In("Handle bar",Craft.Char,"480c10",2,gap:.06f),mint.In("Iron foot",Craft.Fissure,"140e2c",4,gap:.04f),gold.In("Globe cap",Craft.Runes,"4a300c",5));
        // Night kept inside night. The smaller the doll, the brighter the sky in it.
        Work("book:Lazuli",blue.In("Doll skirt",Craft.Stars,"10143c",4,inner:.7f,keeps:true),blue.In("Doll bodice",Craft.Stars,"10143c",4,inner:.7f,keeps:true),gold.In("Seam ring",Craft.Stream,"4a3410",8,gap:.02f),gold.In("Skirt band",Craft.Runes,"4a3410",9,width:.11f),sweet.In("Apron petal",Craft.Crystal,"4c1038",2,keeps:true),gold.In("Flower heart",Craft.Stars,"5a3808",2,keeps:true),gold.In("Hair",Craft.Grain,"2c160c",3,SX),sweet.In("Scarf knot",Craft.Weave,"4a3410",2));
        // A clock of hearts. The case has kept the time of everyone it healed.
        Work("book:Noct",sweet.In("Heart weight",Craft.Fissure,"5a0c38",3,SZ,.08f,.1f,keeps:true),sweet.In("Given heart",Craft.Storm,null,3,inner:.8f,keeps:true),mana.In("Case back",Craft.Stars,"100828",5,inner:.8f,keeps:true),mana.In("Case edge",Craft.Runes,"1c0c44",8,SZ,.03f,.11f,keeps:true),gold.In("Heart rim",Craft.Stream,"4a300c",5),mana.In("Little door",Craft.Vines,"1c0c44",3),mana.In("Case foot",Craft.Traces,"1c1048",7,SX));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfDevourer()
    {
        Go("catalog:Arcane Devourer:1:Arc Bite",Rush(1,1.6f,.08f,.8f,.26f));
        Go("catalog:Arcane Devourer:2:Siphon",Out(2,.34f,.02f,.4f,.5f,0,Gait.Run)with{Last=1.55f});
        Go("catalog:Arcane Devourer:2:Fray",Stalk(2,1.6f,.5f,.8f,.08f,.54f,.76f,.42f,Gait.Walk));
    }
}
