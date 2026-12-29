using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Ethereal's things. It deals in places, hours and debts, so each object shows a little of somewhere else.
public partial class Valley
{
    static void ThreeMatterOfEthereal()
    {
        ThreePower rift=new("a050ff","f8e8ff"),arc=new("60a8ff","f0f8ff"),gold=new("ffb428","fff6c8"),ink=new("7a30ff","e8c8ff"),blood=new("ff2858","ffd0dc");
        // The blade is cut from the far side. The stars of that side are still in it.
        Work("catalog:Ethereal:1:Phase Edge",rift.In("Razor piece",Craft.Crystal,"1c0c44",4,SZ,.03f),rift.In("Burning edge",Craft.Storm,null,6,SZ),rift.In("Opening",Craft.Stars,null,5,inner:.7f,keeps:true),rift.In("Torn lip",Craft.Fissure,null,7,keeps:true));
        // Hours are woven into the cloth, thread by thread.
        Work("catalog:Ethereal:2:Fold Time",gold.In("Hour cloth",Craft.Weave,"241458",9,SZ,width:.05f,keeps:true),gold.In("Hour mark",Craft.Runes,"5a3c0c",2,keeps:true),gold.In("Rod",Craft.Stream,"4a300c",5,SZ,width:.1f),gold.In("Taken slice",Craft.Stars,null,5));
        // One star goes in, three come out.
        Work("catalog:Ethereal:2:Phase Shift",gold.In("Source star",Craft.Crystal,"6a4818",3,gap:.05f,keeps:true),arc.In("Prism face",Craft.Crystal,null,4,SZ,width:.05f,keeps:true,power:.8f),arc.In("Prism shoulder",Craft.Crystal,null,3,width:.05f,keeps:true,power:.8f));
        // A vault whose steel has been warded from the lock outward. The dark in the back of it is not a wall.
        Work("book:Zahir",rift.In("Door plate",Craft.Runes,"1c1c34",6,gap:.03f,keeps:true),rift.In("Back",Craft.Stars,"0c0424",5,inner:.8f,keeps:true),gold.In("Wheel rim",Craft.Stream,"4a300c",5,SX),rift.In("Bolt shank",Craft.Storm,"3a2060",4,SX,keeps:true),rift.In("Wall",Craft.Traces,"1c1a34",5,SZ),rift.In("Lid",Craft.Traces,"1c1a34",6),rift.In("Base",Craft.Traces,"1c1a34",6),gold.In("Corner",Craft.Char,"4a300c",2));
        // The weight is a night that weighs more than it should. The beam reads it out in gold.
        Work("book:Qamar",gold.In("Beam",Craft.Runes,"3c260a",8,SX,.02f,.08f),gold.In("Post",Craft.Stream,"3c260a",6,SZ,width:.07f),rift.In("Weight iron",Craft.Stars,"100824",3,inner:.8f,keeps:true),gold.In("Pan bowl",Craft.Vines,"4a300c",5),blood.In("Weight seal",Craft.Storm,null,2),rift.In("Eye of the scale",Craft.Crystal,null,2,keeps:true));
        // Gilt leaves with a page of light in each.
        Work("book:Miraj",gold.In("Leaf frame",Craft.Stream,"5a3c0c",2,SZ,width:.14f,keeps:true),rift.In("Donor guard",Craft.Crystal,null,5,SZ,width:.05f,keeps:true),gold.In("Tray",Craft.Runes,"4a300c",7,gap:.02f));
        // The parcel is bigger inside. Space shows through the paper.
        Work("book:Isra",rift.In("Paper wall",Craft.Stars,"160c48",3,inner:.8f,keeps:true),rift.In("Paper point",Craft.Stars,"24146a",3,inner:.7f,keeps:true),rift.In("Paper base",Craft.Stars,"160c48",3,keeps:true),blood.In("Wax seal",Craft.Runes,"3c0814",2,gap:.05f),gold.In("Gold hem",Craft.Stream,"5a3c0c",3,SX,width:.14f));
        // The ink signs for itself.
        Work("book:Rafiq",ink.In("Stylus barrel",Craft.Runes,"140a2c",6,SX,width:.1f),ink.In("Stylus vane",Craft.Vines,"2c1458",4,SX),gold.In("Stylus point",Craft.Fissure,"4a300c",3,gap:.06f),ink.In("Black receipt",Craft.Runes,"0c0620",9,-SZ,width:.07f,keeps:true),ink.In("Ink bead",Craft.Stars,"080414",2,keeps:true),ink.In("Ink pool",Craft.Storm,null,5,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfEthereal()
    {
        var phase=new Turf("",Mouth.Rend,"a86cff","f4e4ff","140c2a",Kerb.Splinter,5,Poise.Float,Order.Unzip){Stuff="4a3a78",Craft=Craft.Crystal};
        Go("catalog:Ethereal:1:Phase Edge",Blink(1,1.7f,.18f,phase,side:.5f,size:.72f));
        Go("book:Qamar",Blink(3,.44f,.2f,phase,Goal.Middle,-.4f,.72f,1,false,.4f));
        Go("book:Rafiq",Blink(3,1.5f,.82f,phase,side:-.9f,size:.72f,stay:.36f));
    }
}
