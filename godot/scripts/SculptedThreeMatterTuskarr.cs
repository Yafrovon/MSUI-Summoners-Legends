using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Tuskarr's things. Warm lamps on cold water: sea light in ivory, brass that glows like a cabin window.
public partial class Valley
{
    static void ThreeMatterOfTuskarr()
    {
        ThreePower sea=new("30c8ff","f2ffff"),lamp=new("ffb02c","fff8cc"),aurora=new("48ffb8","f2fff8"),kelp=new("c060ff","f8e4ff"),toast=new("ff6a18","ffeca0");
        // Ivory from something the ice kept. Its song runs down the line to the hook.
        Work("catalog:Tuskarr:1:Bone Hook",sea.In("Hook",Craft.Runes,"5c5444",2,-SZ,.05f,.12f,keeps:true),sea.In("Split cane rod",Craft.Stream,"3c2410",12,SZ,width:.12f),lamp.In("Reel drum",Craft.Stream,"4a300c",4,width:.1f),sea.In("Scale plate",Craft.Scales,"242e5c",3,gap:.03f,keeps:true),sea.In("Fishing line",Craft.Stream,null,16,SZ,width:.16f));
        // Oilskin with a harbour lamp behind it. The storm runs off in lit drops.
        Work("catalog:Tuskarr:2:Seal Hide",sea.In("Oilskin",Craft.Stream,"6a4c08",6,-SZ,width:.07f,keeps:true),lamp.In("Hat crown",Craft.Vines,"6a4c08",4,SZ,width:.08f,keeps:true),sea.In("Hat band",Craft.Runes,"101a34",6,width:.11f,keeps:true),lamp.In("Hat brim",Craft.Stream,"6a4c08",2,width:.09f,keeps:true),sea.In("Toggle",Craft.Stars,"3c2010",2,keeps:true));
        // Old decoys. They were carved so well that they were given voices.
        Work("catalog:Tuskarr:2:Net Cast",aurora.In("Duck back",Craft.Vines,"34241a",4,SX,.02f,.09f),aurora.In("Duck breast",Craft.Scales,"44180c",3,gap:.02f),aurora.In("Drake skull",Craft.Scales,"0c3c24",3,keeps:true),lamp.In("Quack ring",Craft.Runes,null,6,width:.12f,keeps:true),aurora.In("Painted wing",Craft.Stream,"28304c",3,SX),aurora.In("Duck hull",Craft.Grain,"4a4030",5,SX));
        // The hearth is a ring of small moons. The bread takes the light and passes it on.
        Work("book:Otok",toast.In("Hearth stone",Craft.Fissure,"242c4c",2,gap:.08f,width:.1f,keeps:true),toast.In("Driftwood",Craft.Char,"24140c",3,SZ,.08f,keeps:true),lamp.In("Slice crumb",Craft.Stars,"8a7848",3,inner:.8f,keeps:true),toast.In("Slice crust",Craft.Char,"5a3010",2),lamp.In("Fork",Craft.Stream,"4a300c",4,width:.13f));
        // A lamp from the bottom of the sea. Air is worth more than gold down there, so it glows brighter.
        Work("book:Nuli",aurora.In("Copper bowl",Craft.Vines,"44200c",5,SZ,.02f,.08f,keeps:true),aurora.In("Window ring",Craft.Stream,"4a300c",4,width:.12f,keeps:true),lamp.In("Breast collar",Craft.Runes,"4a300c",9,gap:.03f,width:.1f,keeps:true),aurora.In("Air hose",Craft.Stream,null,14,SZ,width:.13f));
        // The puck carries the cold of the lake in it, and the lane lights where it went.
        Work("book:Paku",sea.In("Rubber puck",Craft.Frost,"0e1028",3,gap:.03f,width:.1f,keeps:true),sea.In("Stick shaft",Craft.Grain,"4a3418",7,-SZ,width:.12f),sea.In("Stick blade",Craft.Runes,"0c1838",3,SY,.05f,.12f),sea.In("Stick heel",Craft.Fissure,"4a3010",2,gap:.07f),sea.In("Ice lane",Craft.Frost,null,10,SZ,width:.05f,keeps:true,power:.8f));
        // The plumes are off a bird that flew through the northern lights.
        Work("book:Anuk",aurora.In("Ostrich plume",Craft.Stream,null,4,SZ,width:.1f,keeps:true),aurora.In("Duster handle",Craft.Runes,"3c2010",5,SZ,.04f,.11f),lamp.In("Duster ferrule",Craft.Char,"5a3c08",2,gap:.06f),lamp.In("Handle ring",Craft.Stream,"5a3c08",3));
        // Everything that ever hit it is still in there, and now it hits back.
        Work("book:Torvik",kelp.In("Leather bag",Craft.Fissure,"260c38",4,SZ,.07f,.09f,keeps:true),kelp.In("Bag strap",Craft.Runes,"0c1430",5,gap:.04f,width:.11f,keeps:true),kelp.In("Bag patch",Craft.Storm,"34144c",2,keeps:true),lamp.In("Stand",Craft.Stream,"101a34",7,SZ,width:.09f),lamp.In("Bag neck",Craft.Stream,"4a300c",4));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfTuskarr()
    {
        Go("catalog:Tuskarr:2:Net Cast",Out(2,.34f,.03f,.56f,.42f,.6f,Gait.Walk));
    }
}
