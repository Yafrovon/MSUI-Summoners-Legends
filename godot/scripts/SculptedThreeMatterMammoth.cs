using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Mammoth's things. Heavy comforts: warmth kept in brass and straw, cold kept in stone.
public partial class Valley
{
    static void ThreeMatterOfMammoth()
    {
        ThreePower warm=new("ff8c20","fff2b4"),gold=new("ffb428","fff8cc"),ice=new("48c0ff","f6ffff"),ember=new("ff3418","ffc070"),mint=new("40ffb0","f2fffa"),plum=new("c058ff","f8e2ff");
        // Granite with a frozen river in it. It wakes as it slides.
        Work("catalog:Mammoth:1:Tusk Sweep",ice.In("Granite body",Craft.Fissure,"26304c",5,gap:.07f,width:.09f),ice.In("Striking band",Craft.Stream,"4c5c78",7,width:.1f),gold.In("Handle plate",Craft.Runes,"5a3c0c",3,gap:.05f),gold.In("Handle bar",Craft.Stream,"5a3c0c",2),ice.In("House ring",Craft.Frost,null,9,width:.06f,keeps:true));
        // The call is already in the horn. The bulb only lets it out.
        Work("catalog:Mammoth:2:Bellow",ember.In("Rubber bulb",Craft.Fissure,"3a0a10",4,SZ,.05f),gold.In("Horn bell",Craft.Stream,"4a3008",4,SX,width:.1f),gold.In("Bell lip",Craft.Runes,"5a3c10",8,width:.1f),gold.In("Bell pipe",Craft.Stream,"4a3008",4,SX),gold.In("Horn pipe",Craft.Stream,"4a3008",4,SX),ice.In("Pipe collar",Craft.Crystal,"1c2444",2));
        // Straw from the last warm day. The summer is baled in with it.
        Work("catalog:Mammoth:2:Snowbank",warm.In("Bale body",Craft.Grain,"5a3c10",4,SX,.05f,.1f,keeps:true),ember.In("Bale twine",Craft.Stream,"4c0c08",2,width:.16f,keeps:true),ice.In("Snow drift",Craft.Frost,null,6,SZ,width:.05f,keeps:true,power:.8f));
        // Warmth rises through one column after another, and the dial believes it.
        Work("book:Karok",warm.In("Column",Craft.Stream,"1e2848",3,SZ,.02f,.1f,keeps:true),warm.In("Pressure dial",Craft.Runes,"6a5c40",4,keeps:true),gold.In("Dial ring",Craft.Stream,"4a300c",5),gold.In("Grille plate",Craft.Vines,"4a300c",4,gap:.04f),warm.In("Copper pipe",Craft.Stream,"4a1c0c",6,SZ,width:.12f,keeps:true),warm.In("Riser",Craft.Char,"4a1c0c",2));
        // It is filled from a hot spring under the ice. You can see the spring move.
        Work("book:Tunda",mint.In("Bottle rubber",Craft.Stream,"0c3c4c",6,SZ,width:.08f,inner:.6f,keeps:true),warm.In("Knitted belt",Craft.Weave,null,12,SZ,width:.08f,keeps:true),mint.In("Rubber neck",Craft.Stream,"0c3c4c",3,keeps:true),gold.In("Brass stopper",Craft.Runes,"4a300c",3,gap:.05f,keeps:true));
        // The notes are asleep in the keys. A blow wakes the one it lands on.
        Work("book:Boro",mint.In("Ivory",Craft.Stream,"6c6858",3,SY,width:.09f),mint.In("Ebony",Craft.Stars,"0c0c1c",3,SY,inner:.8f),mint.In("Fall board",Craft.Runes,"0c2c26",10,SX,.04f,.1f,keeps:true),mint.In("Key block",Craft.Vines,"0c2c26",4,SY),mint.In("Bed board",Craft.Grain,"0c2620",7,SX),mint.In("Note flag",Craft.Storm,null,2,keeps:true),gold.In("Gilt leaf",Craft.Vines,"5a3c0c",3,keeps:true));
        // The blade has been polished by a thousand winters and has some of each in it.
        Work("book:Elga",ice.In("Mouldboard",Craft.Frost,null,7,SX,width:.07f,keeps:true),ember.In("Engine box",Craft.Fissure,"44100c",3,gap:.06f,keeps:true),gold.In("Hazard stripe",Craft.Char,null,4,keeps:true),gold.In("Lamp",Craft.Stars,"6a4808",2,inner:.9f,keeps:true),ember.In("Chimney",Craft.Runes,"1c2444",2,SZ,.06f),ember.In("Push arm",Craft.Stream,"44100c",3,SZ),ice.In("Plough wheel",Craft.Frost,"14142c",3));
        // The springs hold the last thing that ran into them.
        Work("book:Morru",plum.In("Buffer face",Craft.Runes,"3c4468",3,gap:.06f,width:.11f,keeps:true),plum.In("Spring coil",Craft.Stream,"4a300c",3,width:.13f,keeps:true),plum.In("Cross timber",Craft.Vines,"340c44",4,SY,.03f,.1f,keeps:true),plum.In("Buffer barrel",Craft.Fissure,"14142c",3,gap:.05f),gold.In("Stop",Craft.Stream,"1c2444",4,SZ,width:.1f),ember.In("Lamp case",Craft.Stars,"14142c",2,inner:.9f,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfMammoth()
    {
        Go("catalog:Mammoth:1:Tusk Sweep",new(Goal.Middle,.42f,new(.03f,0),new(.5f,.8f,0,Gait:Gait.Run,Pace:Pace.Gather),new(.72f,1,0,0,-5,Pace:Pace.Settle),new(.98f,1.04f),new(1.4f,0,Gait:Gait.Walk)){Blow=false,Last=.98f});
    }
}
