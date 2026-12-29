using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Wisp's toys. The Wisp is light itself, so its things are light that has been asked to hold a shape.
public partial class Valley
{
    static void ThreeMatterOfWisp()
    {
        ThreePower fay=new("60ffc8","f6fffb"),lamp=new("ffc030","fffbd8"),pink=new("ff70b8","ffecf6"),blue=new("4098ff","f0f8ff"),dusk=new("a070ff","f4eaff");
        // The wire is a line that light wrote once and can write again.
        Work("catalog:Wisp:1:Mote",fay.In("Bare wire",Craft.Stream,"2c3450",6,-SZ,width:.16f),fay.In("Wire loop",Craft.Stream,"2c3450",6,SZ,width:.16f),lamp.In("White point",Craft.Storm,null,2,keeps:true),lamp.In("Written ring",Craft.Runes,null,12,SZ,width:.12f,keeps:true));
        // The pictures on the drum run by themselves. The lamp only follows.
        Work("catalog:Wisp:2:Spark Trail",lamp.In("Picture strip",Craft.Runes,"6a5c34",9,gap:.02f,width:.1f,keeps:true),dusk.In("Drum stave",Craft.Stream,"241448",3,SZ,width:.1f,keeps:true),fay.In("Runner",Craft.Storm,null,3,SX,keeps:true),lamp.In("Lamp inside",Craft.Stars,null,2,inner:.9f,keeps:true),lamp.In("Drum",Craft.Stream,"4a300c",7),dusk.In("Turned foot",Craft.Vines,"140e2c",4,SZ));
        // The iron has stood beside a flame for so long that it burns green by itself.
        Work("catalog:Wisp:2:Glow",fay.In("Lamp post",Craft.Vines,"10282c",7,SZ,.03f,.09f,keeps:true),lamp.In("Lamp cup",Craft.Char,"4a300c",2,keeps:true),lamp.In("Lamp collar",Craft.Runes,"4a300c",5,width:.12f,keeps:true),fay.In("Curled arm",Craft.Stream,"10282c",7,SZ,width:.13f,keeps:true));
        // A cage of iron round a coal that likes being swung.
        Work("book:Flit",new ThreePower("ff6a18","fff0a0").In("Coal",Craft.Char,"280c0c",2,gap:.1f,width:.11f,keeps:true),lamp.In("Fire cage",Craft.Stream,"140e2c",4,width:.13f,keeps:true),pink.In("Loop ring",Craft.Runes,"4c1430",3,width:.12f),lamp.In("Poi chain",Craft.Stream,null,10,SZ,width:.15f));
        // Each joint of the worm is a drop with a moon in it. The silk keeps the moon.
        Work("book:Dew",blue.In("Worm joint",Craft.Stars,"0c2c5c",2,inner:.9f,keeps:true),blue.In("Woven silk",Craft.Weave,null,6,SZ,width:.08f,keeps:true),blue.In("Loose silk",Craft.Stream,null,12,SZ,width:.14f));
        // Two sweets with the sky's own spin between them.
        Work("book:Twirl",pink.In("Yo-yo cheek",Craft.Stream,"5a1438",4,width:.1f,inner:.6f,keeps:true),lamp.In("Yo-yo ring",Craft.Runes,"5a3c0c",6,width:.12f,keeps:true),lamp.In("Yo-yo string",Craft.Stream,null,10,SZ,width:.16f),lamp.In("Finger loop",Craft.Stream,"5a3c0c",3));
        // A sky small enough to wind. The sun in it is a real one.
        Work("book:Gleam",new ThreePower("ff9018","fff6b0").In("Sun",Craft.Char,"6a2c04",3,gap:.09f,width:.1f,keeps:true),lamp.In("World ring",Craft.Runes,"5a3c0c",7,width:.12f,keeps:true),blue.In("World",Craft.Vines,null,3,inner:.6f,keeps:true),lamp.In("Gear plate",Craft.Traces,"4a300c",5,gap:.03f),lamp.In("Brass spindle",Craft.Stream,"4a300c",5,SZ,width:.12f));
        // Paper that was folded from a page of moonlight. The creases are where it shows.
        Work("book:Wick",lamp.In("Wing sheet",Craft.Vines,"8a8468",4,SX,.02f,.07f,keeps:true),pink.In("Wing pattern",Craft.Runes,null,3,keeps:true),lamp.In("Keel fold",Craft.Vines,"8a8468",4,SX),lamp.In("Neck fold",Craft.Stream,"8a8468",4,SX),lamp.In("Back crease",Craft.Stream,null,4,width:.15f,keeps:true),lamp.In("Tail fold",Craft.Vines,"6a4c24",3),blue.In("Point pattern",Craft.Storm,null,2,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfWisp()
    {
        Go("catalog:Wisp:1:Mote",new(Goal.Foe,.9f,new(.04f,0),new(.4f,.5f,-1.0f,.9f,Gait:Gait.Run),new(.72f,1,-.2f,.5f,Gait:Gait.Run),new(.94f,1.1f,.9f,1.0f,Gait:Gait.Run),new(1.34f,0,Gait:Gait.Run)){Last=.94f});
    }
}
