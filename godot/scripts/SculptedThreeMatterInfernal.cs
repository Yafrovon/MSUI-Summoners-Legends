using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Infernal's stone and iron. The fire is the prisoner; the seams are where it looks out.
public partial class Valley
{
    static void ThreeMatterOfInfernal()
    {
        ThreePower fire=new("ff4808","ffe060"),fel=new("70ff20","f4ffd0"),slag=new("ff7a10","fff0a8"),kiln=new("ff9a30","fff4c8");
        // The rock is only a crust. It has almost opened by the time it lands.
        Work("catalog:Infernal:1:Falling Stone",fire.In("Wedge stone",Craft.Char,"221c28",4,-SZ,.09f,.08f),fire.In("Hot",Craft.Storm,null,2,keeps:true),fire.In("Carved brow",Craft.Fissure,"221c28",3,gap:.05f),fire.In("Breastplate",Craft.Fissure,"2c3454",3,gap:.05f,keeps:true));
        // A temple column that was burned once from the inside and is burning again.
        Work("catalog:Infernal:2:Ruin",fire.In("Capital",Craft.Runes,"3c3648",5,gap:.04f),fire.In("Flute",Craft.Stream,"3c3648",4,SZ,width:.1f),fire.In("Fallen end",Craft.Fissure,"342e40",3,gap:.08f,keeps:true),fire.In("Hot core",Craft.Char,null,3,gap:.06f,keeps:true),fire.In("Drum core",Craft.Char,null,3,keeps:true),fire.In("Scroll",Craft.Vines,"6a3408",2),fire.In("Column base",Craft.Fissure,"342e40",4,gap:.05f));
        // Bricks that have been fired so often they stay lit.
        Work("catalog:Infernal:2:Cinder Armor",kiln.In("Brick ring",Craft.Char,"4a2414",6,SZ,.05f,.07f,keeps:true),kiln.In("Tile",Craft.Runes,"48180e",2,width:.1f,keeps:true),fire.In("Chimney",Craft.Fissure,"221c28",3,SZ,.07f,keeps:true),kiln.In("Arch brick",Craft.Char,"4c4654",2,keeps:true),fire.In("Hot mouth",Craft.Storm,null,3,keeps:true));
        // Fel runes hold a forge shut inside the iron. Heat opens the seams from the heel to the horn.
        Work("book:Pyre",fire.In("Anvil body",Craft.Char,"17121a",5,SX,.07f),fire.In("Bright face",Craft.Fissure,"2c2630",5,SX,.03f),fire.In("Plate iron",Craft.Fissure,"17121a",4,gap:.04f,keeps:true),fel.In("Fel rune",Craft.Crystal,"0c3a14",3,keeps:true),fire.In("Hot rune",Craft.Storm,"5a1804",3,keeps:true));
        // Iron cloth. The heat runs down the ribs to the rim and holds there.
        Work("book:Brakk",fire.In("Iron skin",Craft.Fissure,"1e1a24",8,SZ,.04f,.06f,keeps:true),fire.In("Iron rib",Craft.Stream,"2c1a18",5,SZ,width:.12f,keeps:true),fire.In("Umbrella pole",Craft.Grain,"1c161e",7,SZ,.03f,keeps:true),fire.In("Plate iron",Craft.Fissure,"17121a",4,gap:.04f,keeps:true));
        // The bars set with a rune still molten at the heart.
        Work("book:Cindor",slag.In("Ingot bar",Craft.Char,"5a2404",3,SX,.06f,.1f,keeps:true),slag.In("Mould side",Craft.Runes,"1a141c",4,gap:.04f),slag.In("Running slag",Craft.Char,null,7,SZ,width:.08f),slag.In("Ingot stamp",Craft.Storm,null,2,keeps:true),fire.In("Plate iron",Craft.Fissure,"17121a",4,gap:.04f,keeps:true));
        // A dare set alight. The coals are its mouth.
        Work("book:Velta",fire.In("Coal",Craft.Char,"200c0a",2,gap:.1f,width:.11f,keeps:true),fire.In("Cresset pole",Craft.Runes,"1c161e",5,SZ,.03f,.09f),fire.In("Basket",Craft.Stream,"3c1c08",4,SX,width:.12f),fire.In("Plate iron",Craft.Fissure,"17121a",4,gap:.04f,keeps:true));
        // What was thrown is melted for something worse. Fel light shows where the halves meet.
        Work("book:Mord",fel.In("Mould block",Craft.Fissure,"16141e",4,SZ,.06f,.08f),fire.In("Head core",Craft.Char,"4a1404",3,gap:.08f,keeps:true),fel.In("Flange",Craft.Runes,"1a2014",3,SZ,.05f,.1f,keeps:true),slag.In("Clamp pin",Craft.Stream,"4a2c08",2,SZ),fire.In("Foe's bolt",Craft.Char,null,3));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfInfernal()
    {
        Go("catalog:Infernal:1:Falling Stone",Leap(1,1.8f,.08f,1.7f,0,8)with{Thud=.16f});
        Go("catalog:Infernal:2:Ruin",Stalk(2,1.9f,.4f,-.8f,.04f,.5f,.72f,.34f,Gait.Walk)with{Goal=Goal.Row,Land=1.05f,Thud=.18f});
        Go("book:Pyre",Charge(3,1.06f,.1f,-1.7f,Goal.Foe)with{Land=1.6f,Thud=.16f});
        Go("book:Velta",Out(3,.44f,.06f,.86f,.46f,.7f,Gait.Walk)with{Land=.86f,Thud=.08f});
    }
}
