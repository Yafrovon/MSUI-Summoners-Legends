using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Ogre Magus's things. Two powers that do not agree: one cold and blue, one hot and orange.
public partial class Valley
{
    static void ThreeMatterOfOgreMagus()
    {
        ThreePower cold=new("3a88ff","ecf6ff"),hot=new("ff7a18","fff0a8"),gold=new("ffb828","fff8cc"),green=new("90ff50","f8ffe0"),plum=new("c050ff","f8dcff");
        // The word is the light. The stone is only what it was shouted into.
        Work("catalog:Ogre Magus:1:Two Words",cold.In("Rune stone",Craft.Fissure,"141a38",4,SZ,.06f,.08f),hot.In("Rune light",Craft.Storm,null,4,keeps:true));
        // Too much lightning in one barrel. The hoops are all that hold it.
        Work("catalog:Ogre Magus:2:Stagger",cold.In("Barrel",Craft.Fissure,"3a2010",4,SX,.07f,.08f),cold.In("Iron hoop",Craft.Runes,"181e40",8,width:.1f),gold.In("Face plate",Craft.Storm,"5a3c0c",3,gap:.03f),cold.In("Handle",Craft.Stream,"3a2010",5,SZ,width:.1f),hot.In("Brass nose",Craft.Crystal,"5a3808",2,keeps:true));
        // It is not soot. It is what the ogre thinks of him.
        Work("catalog:Ogre Magus:2:Bad Temper",hot.In("Stave",Craft.Fissure,"341a0c",3,SZ,.06f,.09f),cold.In("Bright hoop",Craft.Stream,"1c3468",6,SX,keeps:true),hot.In("Soot lump",Craft.Char,"100c18",2,gap:.1f,keeps:true),hot.In("Cross brow",Craft.Storm,null,2,keeps:true));
        // Red wood whose grain is a fire that comes round again.
        Work("book:Groll",hot.In("Boomerang wood",Craft.Grain,"34102c",5,SX,.03f,.09f),hot.In("Painted flame",Craft.Storm,"6a2408",4,keeps:true),gold.In("Gold tip",Craft.Crystal,"6a4408",2,gap:.06f),cold.In("Guard half",Craft.Fissure,"2c3854",3,gap:.05f,keeps:true));
        // One head is cross and one is worse. The carving knows which.
        Work("book:Moggu",cold.In("Carved skull",Craft.Fissure,"1c2c5c",6,SZ,.05f,.08f),hot.In("Crest blade",Craft.Stream,"6a2408",2,SZ,width:.13f,keeps:true),hot.In("Angry brow",Craft.Char,"1c2c5c",2,gap:.08f),hot.In("Grim mouth",Craft.Storm,"14162c",2,keeps:true),gold.In("Forehead horn",Craft.Runes,"5a3c0c",2,SZ),cold.In("Ear",Craft.Vines,"1c2c5c",2));
        // The good part of the nut was always the light.
        Work("book:Ulga",green.In("Lit kernel",Craft.Vines,"2c5a10",3,inner:.7f,keeps:true),green.In("Kernel fold",Craft.Stream,null,2,keeps:true),green.In("Shell half",Craft.Fissure,"3c2010",4,SZ,.06f,.08f),green.In("Seam lip",Craft.Stream,"2c180c",5,width:.09f),hot.In("Wrinkle",Craft.Grain,"4a2c18",2));
        // Yarn spun out of cold lightning. It carries its own needle.
        Work("book:Thrum",cold.In("Wound yarn",Craft.Weave,"103c6c",5,width:.09f),cold.In("Weft",Craft.Stream,null,9,SZ,width:.12f,keeps:true),hot.In("Brass point",Craft.Runes,"5a3808",3,SX,.03f),gold.In("Bowed rail",Craft.Grain,"3c2210",6,SX,.02f),hot.In("Point ring",Craft.Char,"5a1c08",2));
        // The verdict is burned into the head before the blow.
        Work("book:Vuld",plum.In("Gavel head",Craft.Runes,"221644",4,gap:.06f,width:.1f),gold.In("Gavel handle",Craft.Grain,"3c2210",6,SX,.02f),gold.In("Gold band",Craft.Stream,"4a3008",5,SX),hot.In("Burnt tally",Craft.Char,null,2,SZ,keeps:true),plum.In("Tally stroke",Craft.Stream,null,2,SZ,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfOgreMagus()
    {
        Go("catalog:Ogre Magus:1:Two Words",Rush(1,1.9f,.03f,.5f,.26f));
        Go("catalog:Ogre Magus:2:Stagger",new(Goal.Foe,1.9f,new(.1f,0),new(.4f,.3f,.7f,Turn:16,Gait:Gait.Walk),new(.68f,.62f,-.7f,Turn:-18,Gait:Gait.Walk),new(.95f,1,0,Turn:10,Gait:Gait.Run),new(1.05f,1,Turn:-12),new(1.34f,1,.1f,Turn:-26),new(1.62f,.5f,.7f,Turn:20,Gait:Gait.Walk),new(1.95f,0,Gait:Gait.Walk)){Last=1.34f});
        Go("catalog:Ogre Magus:2:Bad Temper",Leap(2,1.6f,.38f,1.2f,.34f,12)with{Thud=.16f});
        Go("book:Groll",Stalk(3,1.8f,.46f,.9f,.3f,.86f,1.2f,.44f));
        Go("book:Moggu",new(Goal.Foe,1.6f,new(.8f,0),new(1.5f,1,-.4f,Gait:Gait.Run,Pace:Pace.Gather,Look:Look.Way),new(1.6f,1.04f),new(1.76f,.9f,.2f),new(1.96f,.96f,1.3f,Gait:Gait.Run),new(2.12f,.92f,1.3f),new(2.74f,0,Gait:Gait.Run,Look:Look.Home)){Last=2.12f,Land=1.6f});
        Go("book:Ulga",Stalk(3,1.9f,.55f,-.5f,.1f,.9f,1.14f,.5f,Gait.Walk));
        Go("book:Thrum",Out(3,.4f,.05f,.54f,.62f,-.6f,Gait.Run,0));
    }
}
