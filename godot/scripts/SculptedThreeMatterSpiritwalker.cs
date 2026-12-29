using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Tauren Spiritwalker's things. The grandparents are in the wood, the hide and the beads, and they are pleased to be asked.
public partial class Valley
{
    static void ThreeMatterOfSpiritwalker()
    {
        ThreePower spirit=new("30ffc8","f2fffb"),sun=new("ffb030","fff8cc"),coal=new("ff5c18","ffeaa8"),river=new("38b0ff","f2fdff"),night=new("8860ff","eee6ff");
        // The frame was bent from ash that still has its sap. The palm in the middle is older than the frame.
        Work("catalog:Tauren Spiritwalker:1:Spirit Touch",spirit.In("Knotted palm",Craft.Storm,null,3,keeps:true),spirit.In("Ash",Craft.Grain,"3a2010",3,SX,.04f,.12f),spirit.In("Gut cord",Craft.Stream,"5c5844",3,SX,width:.16f),spirit.In("Cross bar",Craft.Runes,"3a2010",3,SX,.05f,.13f),spirit.In("Print palm",Craft.Runes,null,2,keeps:true),coal.In("Binding",Craft.Weave,"4c140c",3));
        // The painted ones are paddling.
        Work("catalog:Tauren Spiritwalker:2:Ancestral Rain",spirit.In("Bark hull",Craft.Grain,"3c2818",7,SX,width:.08f,keeps:true),spirit.In("Hull inside",Craft.Runes,"30200f",10,SX,width:.08f,keeps:true),spirit.In("Gunwale",Craft.Stream,"3a2010",9,SZ,width:.12f),river.In("Painted ancestor",Craft.Stream,"0c4a68",2,keeps:true),spirit.In("Thwart",Craft.Stream,"3a2010",4,width:.12f),river.In("Drop body",Craft.Storm,null,2,keeps:true));
        // They were walked in by someone who knew the way.
        Work("catalog:Tauren Spiritwalker:2:Echo Step",spirit.In("Echo print",Craft.Runes,"0c4440",3,SY,width:.12f,keeps:true),spirit.In("Toe box",Craft.Vines,"44280f",3,SX,.04f,.1f,keeps:true),spirit.In("Ankle cuff",Craft.Weave,"3c200c",4,width:.1f,keeps:true),spirit.In("Heel cup",Craft.Vines,"44280f",3,gap:.04f,keeps:true),coal.In("Tongue",Craft.Stream,"6a5830",3,SZ),spirit.In("Rawhide sole",Craft.Stream,"3a2010",4,SX,keeps:true));
        // One coal between two hearths, and it was never two.
        Work("book:Ahro",coal.In("Shared coal",Craft.Char,null,3,gap:.08f,keeps:true),coal.In("Can wall",Craft.Runes,"343c50",4,SZ,.05f,.1f,keeps:true),coal.In("Red cord",Craft.Stream,null,12,SZ,width:.15f,keeps:true),sun.In("Can label",Craft.Vines,"4c140c",3,keeps:true));
        // A river lives in the ridged glass and comes when it is rubbed.
        Work("book:Kena",river.In("Glass ridge",Craft.Stream,"0c3858",3,SX,width:.13f,keeps:true),river.In("Backing",Craft.Stream,"0c2440",4,-SZ,width:.08f,inner:.7f,keeps:true),spirit.In("Side post",Craft.Grain,"341c0c",5,SZ,.04f,.1f),spirit.In("Head board",Craft.Runes,"3c2010",4,SX,.05f,.11f,keeps:true),sun.In("Soap bar",Craft.Stars,"6a6030",2,inner:.8f,keeps:true),river.In("River mark",Craft.Storm,null,2,keeps:true));
        // Painted hide, stitched round a buffalo that never stopped running.
        Work("book:Tovan",sun.In("Bison hump",Craft.Fissure,"341a0c",3,SZ,.08f,.1f,keeps:true),sun.In("Bison head",Craft.Fissure,"341a0c",3,gap:.07f,keeps:true),sun.In("Fore body",Craft.Vines,"4c2c10",4,SX,.02f,.09f,keeps:true),sun.In("Hind body",Craft.Vines,"44280f",4,SX,.02f,.09f,keeps:true),coal.In("Saddle blanket",Craft.Weave,"4c140c",5,width:.09f,keeps:true),spirit.In("Feather vane",Craft.Stream,"0c4440",3,SZ,width:.12f,keeps:true));
        // The sun painted on the hide has to come up every morning, so it does.
        Work("book:Eska",sun.In("Lodge hide",Craft.Runes,null,13,SZ,width:.07f,keeps:true),sun.In("Sun face",Craft.Char,null,3,gap:.06f,keeps:true),coal.In("Pole pennant",Craft.Stream,null,2,SX,keeps:true),sun.In("Pole",Craft.Grain,"341c0c",9,SZ,width:.12f));
        // The claws were given, not taken.
        Work("book:Huran",spirit.In("Bear claw",Craft.Fissure,"5c5438",3,SY,.08f,.11f,keeps:true),night.In("Gorget half",Craft.Stars,"100c28",4,SZ,inner:.8f,keeps:true),spirit.In("Turquoise",Craft.Fissure,"0c4c48",2,gap:.08f,width:.11f,keeps:true),spirit.In("Gorget rim",Craft.Stream,null,3,keeps:true),spirit.In("Necklace string",Craft.Stream,null,12,SZ,width:.15f,keeps:true),spirit.In("End plume",Craft.Vines,"5c5844",3,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfSpiritwalker()
    {
        Go("catalog:Tauren Spiritwalker:1:Spirit Touch",Rush(1,1.7f,.05f,-.5f,.28f));
    }
}
