using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Frost Wyrm's ice. Old ice, with weather shut up in it.
public partial class Valley
{
    static void ThreeMatterOfFrostWyrm()
    {
        ThreePower rime=new("50c8ff","ffffff"),aurora=new("40ffc8","f0fff8"),storm=new("6088ff","f0f4ff"),coal=new("ff6a18","ffe8a0");
        // Cold runs up the spine and stands white in the point.
        Work("catalog:Frost Wyrm:1:Frost Needle",rime.In("Hollow spine",Craft.Frost,"0c3a5c",7,SZ,width:.08f),rime.In("Frost petal",Craft.Frost,"14486c",2,SZ,keeps:true));
        // Pond ice, with the storm that froze it still going on underneath.
        Work("catalog:Frost Wyrm:2:Sleet",storm.In("Pond ice",Craft.Fissure,"123e68",4,gap:.03f,width:.08f,keeps:true));
        // Hoar grown on nothing. The rime climbs from the stem out along each pinna.
        Work("book:Skeld",aurora.In("Hoar pinna",Craft.Frost,"144a66",3,SZ,width:.09f),aurora.In("Frond stem",Craft.Stream,"103850",8,SZ,width:.12f),rime.In("Rime coat",Craft.Frost,null,5,SZ,keeps:true));
        // The barrel is a throat of old ice and the shot is the breath itself.
        Work("book:Lysra",rime.In("Shot body",Craft.Crystal,"1c5c80",3,SX,.05f),rime.In("Shot fin",Craft.Frost,"145070",2),storm.In("Breath barrel",Craft.Fissure,"0e3658",5,SZ,.03f,.07f),rime.In("Ice collar",Craft.Runes,"144a70",7,SX,width:.08f));
        // Stolen warmth. Two coals beat inside a crust that is trying to put them out.
        Work("book:Vorga",coal.In("Coal",Craft.Char,"280c08",3,gap:.1f,width:.1f,keeps:true),rime.In("Frost crust",Craft.Frost,"145070",2,keeps:true),rime.In("Cold stair",Craft.Stream,"0c3450",7,SZ,width:.08f),rime.In("Stair rail",Craft.Frost,null,8,SZ));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfFrostWyrm()
    {
        Go("catalog:Frost Wyrm:1:Frost Needle",Hover(1,.2f,1.2f,.44f,.2f,0,-16,1,.2f)with{High=1.1f});
        Go("catalog:Frost Wyrm:2:Sleet",Hover(2,.42f,1.7f,.62f,.25f,.5f,-12,stay:.42f));
        Go("book:Skeld",Swoop(3,1.6f,2.1f,2.2f,.7f,Goal.Row,.34f));
        Go("book:Lysra",Hover(3,.36f,1.5f,.72f,.25f,-.6f,-14,1,.5f)with{High=1.3f});
        Go("book:Vorga",Hover(3,.4f,1.0f,.66f,.7f,.4f,-8,1,.42f));
    }
}
