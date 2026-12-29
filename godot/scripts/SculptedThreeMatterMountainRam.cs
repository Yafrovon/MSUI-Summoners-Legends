using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Mountain Ram's things. High places: blue cold, struck iron, alpenglow.
public partial class Valley
{
    static void ThreeMatterOfMountainRam()
    {
        ThreePower ice=new("40c0ff","f4ffff"),peak=new("ff8a28","fff0b8"),pine=new("40ff98","f0fff4"),gold=new("ffb828","fff8c8"),echo=new("9060ff","f0e4ff");
        // The pick is a piece of the mountain that came off whole.
        Work("catalog:Mountain Ram:1:Horn Hook",ice.In("Toothed pick",Craft.Frost,"14486c",4,SX,.02f,.09f),ice.In("Adze",Craft.Runes,"20284c",3,gap:.04f),ice.In("Ash shaft",Craft.Grain,"3a2010",6,SZ,.03f,.1f),ice.In("Shoulder plate",Craft.Fissure,"343e5c",3,gap:.05f,keeps:true),gold.In("Plate crest",Craft.Stream,"5a3c0c",2));
        // Hammered until the rock answered. The runes are its answer.
        Work("catalog:Mountain Ram:2:Brace",peak.In("Piton blade",Craft.Runes,"20283c",3,-SZ,.05f,.1f),gold.In("Piton eye",Craft.Stream,"5a3c0c",3,keeps:true),peak.In("Piton cap",Craft.Char,"20283c",2,gap:.08f),gold.In("Climbing rope",Craft.Stream,null,18,SZ,width:.13f,keeps:true));
        // The slats sing red with speed.
        Work("catalog:Mountain Ram:2:Cliff Rush",peak.In("Sled slat",Craft.Stream,"4c0c10",5,SX,.02f,.09f),ice.In("Sled rock",Craft.Fissure,"242c48",3,gap:.07f,width:.09f),pine.In("Fir tier",Craft.Vines,"10342c",3,SZ,width:.08f),gold.In("Sled runner",Craft.Stream,"5a3c0c",3,SX,width:.14f),gold.In("Load strap",Craft.Weave,"4c0c10",4),ice.In("Snow slope",Craft.Frost,"3a6cb0",7,SZ,width:.07f,keeps:true,power:1.3f));
        // The coals are the coats of everyone who sat here.
        Work("book:Bryn",peak.In("Coal",Craft.Char,"280e08",2,gap:.1f,width:.11f,keeps:true),peak.In("Fire bowl",Craft.Runes,"20243c",6,SZ,.05f,.1f,keeps:true),peak.In("Brazier leg",Craft.Stream,"20243c",3,-SZ,width:.12f,keeps:true),peak.In("Iron bolt",Craft.Char,"3c1820",3,gap:.07f));
        // Packed out of the first snow. It has kept one warm thing.
        Work("book:Rusk",ice.In("Snow belly",Craft.Frost,"5c7c98",5,SZ,width:.06f),echo.In("Fallen hat",Craft.Stars,"1c1434",3,inner:.8f,keeps:true),echo.In("Hat brim",Craft.Runes,"1c1434",5),peak.In("Carrot",Craft.Char,"6a2c08",2,gap:.07f,keeps:true),peak.In("Scarf",Craft.Weave,"4c0c10",5,width:.08f),pine.In("Drop leaf",Craft.Vines,"144420",2,SZ,keeps:true));
        // Five balls of standing stone that hand one blow along between them.
        Work("book:Cairn",pine.In("Stone ball",Craft.Fissure,"14403c",3,gap:.08f,width:.1f,keeps:true),pine.In("Frame leg",Craft.Grain,"3a2010",6,SZ,.03f,.09f),pine.In("Top beam",Craft.Runes,"3a2010",9,SZ,.03f,.1f),gold.In("Frame knob",Craft.Crystal,"5a3c0c",2,keeps:true),pine.In("Ball cord",Craft.Stream,null,4,SZ,width:.14f));
        // Wool from a cloud that grazed too high.
        Work("book:Orin",gold.In("Wool heart",Craft.Storm,"6a4410",5,inner:.8f,keeps:true),gold.In("Wound yarn",Craft.Stream,"7a5820",7,SX,width:.12f,keeps:true),gold.In("Running yarn",Craft.Stream,null,10,SZ,width:.13f),gold.In("Knitted coat",Craft.Weave,null,14,SZ,width:.08f,keeps:true));
        // Every echo it ever started is still going round inside.
        Work("book:Slate",echo.In("Alphorn",Craft.Runes,"2c1c30",12,SZ,.03f,.09f,keeps:true),gold.In("Bell rim",Craft.Stream,"5a3c0c",6),echo.In("Horn throat",Craft.Stars,null,3,inner:.9f,keeps:true),echo.In("Horn binding",Craft.Weave,"1c1434",2),gold.In("Mouthpiece",Craft.Char,"5a3c0c",2));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfMountainRam()
    {
        Go("catalog:Mountain Ram:1:Horn Hook",Leap(1,1.5f,.12f,.7f,.4f,-14,stay:.22f)with{Thud=.08f});
        Go("catalog:Mountain Ram:2:Cliff Rush",new(Goal.Foe,1.7f,new(.26f,0),new(.44f,-.1f,Pace:Pace.Settle),new(1.05f,1,0,0,-10,Gait:Gait.Run,Pace:Pace.Gather),new(1.2f,.82f,0,.25f,12,Pace:Pace.Settle),new(1.38f,.78f),new(1.96f,0,.0f,Gait:Gait.Run,Look:Look.Home)){Last=1.38f,Land=1.05f,Thud=.18f});
    }
}
