using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Gryphon's things. Storm gold: quills that carry current and stone that has not finished waking.
public partial class Valley
{
    static void ThreeMatterOfGryphon()
    {
        ThreePower gold=new("ffb020","fff8d0"),sky=new("48b8ff","f0fbff"),tide=new("30e8d0","f0fffc"),jade=new("40ff98","f0fff4"),violet=new("b060ff","f8e4ff");
        // Lightning lies along every quill and leaves by the beak.
        Work("catalog:Gryphon:1:Beak Strike",gold.In("Flight blade",Craft.Vines,"5a4420",4,SZ,width:.09f),gold.In("Hooked face",Craft.Fissure,"5a2c10",2,SX,.06f),gold.In("Body",Craft.Scales,"4a300c",5,SX,.02f),gold.In("Head",Craft.Scales,"6a5030",3),gold.In("Tail tuft",Craft.Vines,"5a4420",2));
        // The stone is asleep. Its plumes are awake.
        Work("catalog:Gryphon:2:Watchful Wing",gold.In("Lit quill",Craft.Stream,"5a3c08",4,SZ,width:.12f,keeps:true),sky.In("Plume",Craft.Vines,"2c3a5c",4,SZ,.03f,.08f,keeps:true),gold.In("Seated body",Craft.Fissure,"343c54",4,SZ,.06f,keeps:true),gold.In("Plinth",Craft.Runes,"2c3448",5,gap:.03f,keeps:true),gold.In("Stone head",Craft.Fissure,"343c54",3,gap:.05f,keeps:true),gold.In("Gold rune",Craft.Crystal,null,2,keeps:true));
        // Wind written into brass. It points where the runes tell it.
        Work("catalog:Gryphon:2:Updraft",sky.In("Striding gryphon",Craft.Stream,"4a3410",5,SX,.02f,.08f,keeps:true),sky.In("Post iron",Craft.Vines,"18264c",6,SZ,width:.08f),sky.In("Arrow",Craft.Stream,"1c4c6c",3,SX,width:.12f,keeps:true),sky.In("Vane shaft",Craft.Stream,"3a2a0c",6,SZ,width:.14f));
        // A great belt, with the oath stamped into the hide.
        Work("book:Crest",gold.In("Hide belt",Craft.Runes,"341a10",11,SZ,width:.08f,keeps:true),gold.In("Ring gold",Craft.Stream,"4a3008",5,SX),gold.In("Buckle",Craft.Char,"5a3c0c",2,keeps:true));
        // Sea caves in the rock, with the tide still going in and out of them.
        Work("book:Breaker",tide.In("Pillar stone",Craft.Fissure,"16283c",5,SZ,.07f,.08f,keeps:true),tide.In("Tide line",Craft.Stream,null,3,SX,keeps:true),tide.In("Running brine",Craft.Stream,null,6,SZ,power:.7f));
        // Jade leaves that grow while they are looked at.
        Work("book:Taran",jade.In("Jade blade",Craft.Vines,"0c4430",3,SX,.02f,.08f,keeps:true),gold.In("Gold cup",Craft.Runes,"4a3008",5,keeps:true),gold.In("Gold tip",Craft.Crystal,"5a3c0c",2,keeps:true));
        // Sunlight, plaited. It goes round until it closes.
        Work("book:Glintwing",gold.In("Golden withy",Craft.Stream,"5a3c0c",4,SZ,width:.12f,keeps:true),gold.In("Handle",Craft.Runes,"4a3008",8,SZ,width:.1f,keeps:true),gold.In("Bead",Craft.Stars,"6a4808",2,inner:.8f,keeps:true));
        // Dreams kept under leather.
        Work("book:Cowl",violet.In("Falcon hood",Craft.Vines,"2a1444",6,SZ,width:.07f,keeps:true),violet.In("Plume",Craft.Stream,"3a1c68",3,SZ,width:.12f,keeps:true),gold.In("Boss gold",Craft.Runes,"4a3008",3,gap:.05f,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfGryphon()
    {
        Go("catalog:Gryphon:1:Beak Strike",Swoop(1,1.4f,1.5f,-1.2f,.03f));
    }
}
