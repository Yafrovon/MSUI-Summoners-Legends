using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Magnataur's things. Ice magic beaten into ivory, ash and gilt.
public partial class Valley
{
    static void ThreeMatterOfMagnataur()
    {
        ThreePower ice=new("48c0ff","f4ffff"),gold=new("ffb020","fff6c4"),red=new("ff3a20","ffd0a0"),sea=new("30ffd0","f0fffa"),violet=new("b050ff","f6d8ff");
        // The nail is lightning that was cold enough to hold still.
        Work("catalog:Magnataur:1:Tusk Drive",ice.In("Hammer head",Craft.Runes,"222a50",4,SZ,.05f,.09f),gold.In("Long nail",Craft.Storm,"5a3c0c",3,SX,width:.1f,keeps:true),ice.In("Hickory handle",Craft.Grain,"3a2010",6,SY,.02f),gold.In("Face ring",Craft.Stream,"4a3008",4),ice.In("Guard plank",Craft.Frost,"2c3860",3,keeps:true));
        // Suns are sewn into the cape and rise along it when it is shaken.
        Work("catalog:Magnataur:2:Lance Draw",red.In("Scarlet cape",Craft.Stream,"4a0c0c",7,SZ,width:.06f,power:.8f),gold.In("Stitched sun",Craft.Stream,null,4,keeps:true),ice.In("Lance point",Craft.Frost,"1c4c6c",2,SX,.04f,keeps:true),gold.In("Ash stick",Craft.Runes,"3a2010",8,SZ,width:.1f));
        // Frost grows on every plate where it touched the ground.
        Work("catalog:Magnataur:2:Iron March",ice.In("Toe plate",Craft.Frost,"20284c",3,width:.09f,keeps:true),ice.In("Heel plate",Craft.Frost,"20284c",3,width:.09f,keeps:true),ice.In("Ice point",Craft.Crystal,"186088",2,SZ,.04f,keeps:true),gold.In("Link bar",Craft.Runes,"4a3008",2));
        // Every rung is a name. The light climbs through them to the bell.
        Work("book:Hroth",gold.In("Striker board",Craft.Runes,"4a100c",9,SZ,.02f,.09f),gold.In("Bell bronze",Craft.Stream,"5a3808",4,width:.09f,keeps:true),red.In("Mallet head",Craft.Grain,"3c2010",4,SX,.03f),gold.In("Mallet band",Craft.Char,"4a3008",3),violet.In("Striker base",Craft.Fissure,"1c163c",4,gap:.04f));
        // Glass with winter behind it. The blades leave aurora where they pass.
        Work("book:Ulfra",sea.In("Screen glass",Craft.Frost,null,7,SX,width:.05f,keeps:true,power:.8f),gold.In("Wiper motor",Craft.Stars,"4a3008",2,keeps:true),sea.In("Frame side",Craft.Stream,"222a50",4,SZ,width:.12f,keeps:true),sea.In("Wiper blade",Craft.Stream,"14122c",3,SZ,width:.14f,keeps:true));
        // The rubber is a caged gale. It winds up round the foot, and the cap's star is what lets it go.
        Work("book:Branok",red.In("Bumper cap",Craft.Storm,"3c0a0e",4,gap:.02f,width:.09f),gold.In("Cap rim",Craft.Stream,"4a3008",7,width:.09f),sea.In("Rubber band",Craft.Storm,"123a34",5,width:.09f),sea.In("Bumper foot",Craft.Stream,"0c2e34",4,SZ,width:.1f,inner:.6f),gold.In("Cap star",Craft.Crystal,"6a4410",3,gap:.06f),sea.In("Kicker",Craft.Traces,"1c2238",6),sea.In("Skirt flash",Craft.Stream,"2c5c54",2,SZ,keeps:true));
        // A small winter that belongs to whoever is inside.
        Work("book:Aldis",ice.In("Ivory plinth",Craft.Runes,"4c4a58",6,gap:.04f,keeps:true),ice.In("Globe glass",Craft.Frost,null,8,SZ,width:.045f,keeps:true,power:.7f),gold.In("Gilt band",Craft.Stream,"4a3008",6,SX,keeps:true));
        // Doors with a threshold rune in every slat. The lock is the light meeting in the middle.
        Work("book:Rogn",violet.In("Batwing leaf",Craft.Vines,"22103a",4,SZ,.02f),violet.In("Louvre",Craft.Stream,"2c1448",3,SY,width:.12f),violet.In("Door post",Craft.Grain,"1c0e30",5,SZ,.02f),gold.In("Post finial",Craft.Crystal,"4a3008",3,gap:.07f),violet.In("Post foot",Craft.Fissure,"18102c",3));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfMagnataur()
    {
        Go("catalog:Magnataur:1:Tusk Drive",Backs(Rush(1,2.2f,.04f,.5f,.26f)));
        Go("catalog:Magnataur:2:Lance Draw",Charge(2,.5f,.16f,2.4f));
    }
}
