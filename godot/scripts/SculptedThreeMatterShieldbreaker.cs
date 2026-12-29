using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Dwarf Shieldbreaker's tools. Dwarf runes: cut deep, filled with heat, and read out by the blow.
public partial class Valley
{
    static void ThreeMatterOfShieldbreaker()
    {
        ThreePower forge=new("ff7418","fff0a8"),rune=new("40b8ff","f2fdff"),gold=new("ffb428","fff8cc"),jade=new("48ffa8","f2fff8"),dusk=new("a058ff","f4e4ff");
        // The hammer says one word, and the tack is where it is written down.
        Work("catalog:Dwarf Shieldbreaker:1:Hammer Tap",rune.In("Hammer face",Craft.Runes,"24283c",3,SX,.07f,.11f),rune.In("Tack point",Craft.Storm,"2c4058",3,SX,keeps:true),gold.In("Tack head",Craft.Vines,"5a3c0c",3,gap:.03f),gold.In("Oak haft",Craft.Grain,"34200f",5,SX,.03f,.09f),rune.In("Plate piece",Craft.Fissure,"3c4a60",2,gap:.07f,keeps:true));
        // Wards come up like a lid if you know which rune to put the hook under.
        Work("catalog:Dwarf Shieldbreaker:2:Iron Hook",rune.In("Hook blade",Craft.Storm,"2c4058",3,SZ,keeps:true),rune.In("Opener shank",Craft.Runes,"20263a",3,SX,.06f,.11f),forge.In("Red grip",Craft.Char,"44100c",3,gap:.06f),rune.In("Steel tin",Craft.Runes,null,12,SX,width:.09f,keeps:true),gold.In("Rim bead",Craft.Stream,"5a3c0c",7),rune.In("Rolled strip",Craft.Stream,null,8,SZ,width:.12f,keeps:true));
        // The thread is a spell read in circles. Turned the other way it is unsaid.
        Work("catalog:Dwarf Shieldbreaker:2:Unbolt",rune.In("Badge field",Craft.Vines,"0c2850",4,SZ,.02f,.09f),gold.In("Badge plate",Craft.Runes,"5a3c0c",5,gap:.04f,width:.1f),rune.In("Driver shaft",Craft.Stream,"344458",4,SX,width:.12f),forge.In("Driver handle",Craft.Grain,"44100c",4,SX,.05f,.1f),rune.In("Screw thread",Craft.Storm,null,2,keeps:true),rune.In("Screw head",Craft.Crystal,"2c4058",2,gap:.06f));
        // The billet has not cooled since the first forge was lit.
        Work("book:Bronn",forge.In("Billet",Craft.Char,"3c1008",3,gap:.1f,width:.1f,keeps:true),forge.In("Hammer iron",Craft.Runes,"1e2236",3,-SZ,.08f,.12f),forge.In("Oak beam",Craft.Grain,"301c0e",7,SX,.04f,.09f),forge.In("Wheel iron",Craft.Stream,"1e2236",4,width:.1f),rune.In("Guard steel",Craft.Fissure,"24385c",3,gap:.05f,keeps:true),forge.In("Hot face",Craft.Char,null,3,gap:.08f,keeps:true),forge.In("Sole plate",Craft.Fissure,"1c2032",7,gap:.03f),forge.In("Oak post",Craft.Grain,"301c0e",4,SZ));
        // The rollers take the fight out of cloth and out of people.
        Work("book:Marda",rune.In("Iron cheek",Craft.Runes,"0e1e3c",6,SZ,.04f,.1f),gold.In("Pale roller",Craft.Stream,"6a5c3c",5,SX,width:.1f,keeps:true),forge.In("Wheel ring",Craft.Stream,"44100c",7,width:.11f),rune.In("Guard steel",Craft.Fissure,"24385c",3,gap:.05f,keeps:true),rune.In("Wet sheet",Craft.Runes,null,10,SZ,width:.09f),gold.In("Press screw",Craft.Stream,"5a3c0c",3,SZ));
        // Green stone from under the mountain. It sharpens whatever is brought to it, and that wears the thing away.
        Work("book:Orik",jade.In("Green stone",Craft.Fissure,"143a30",4,gap:.07f,width:.09f),jade.In("Stone face",Craft.Crystal,null,3,gap:.04f,keeps:true),jade.In("Iron axle",Craft.Stream,"1c2032",4,SX),jade.In("Spark",Craft.Storm,null,2,keeps:true),rune.In("Guard steel",Craft.Fissure,"24385c",3,gap:.05f,keeps:true));
        // A sun was pierced into the lid. The coals only remind it.
        Work("book:Hadrik",forge.In("Pan bowl",Craft.Char,"4a2408",4,gap:.06f,width:.08f,keeps:true),gold.In("Lid",Craft.Vines,"6a4410",5,gap:.03f,width:.1f,keeps:true),forge.In("Turned handle",Craft.Grain,"301c0e",6,-SX,.04f,.1f),forge.In("Pierced sun",Craft.Storm,null,2,keeps:true),rune.In("Guard steel",Craft.Fissure,"24385c",3,gap:.05f,keeps:true));
        // The die leaves a rune-shaped hole, and nothing can be put back in it.
        Work("book:Doran",dusk.In("Punch jaw",Craft.Runes,"24263a",4,SX,.06f,.1f),dusk.In("Punch die",Craft.Storm,"5a3c0c",2,keeps:true),dusk.In("Slug",Craft.Crystal,"4a300c",2,gap:.08f,keeps:true),dusk.In("Punch handle",Craft.Stream,"24263a",8,SZ,width:.12f),gold.In("Pivot bolt",Craft.Stream,"5a3c0c",3),rune.In("Guard steel",Craft.Fissure,"24385c",3,gap:.05f,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfShieldbreaker()
    {
        Go("catalog:Dwarf Shieldbreaker:1:Hammer Tap",Rush(1,1.3f,.08f,-.8f,.28f));
        Go("catalog:Dwarf Shieldbreaker:2:Iron Hook",Rush(2,1.6f,.2f,.8f,.44f));
        Go("catalog:Dwarf Shieldbreaker:2:Unbolt",Stalk(2,1.3f,.86f,-.9f,.03f,.5f,.9f,.36f));
        Go("book:Bronn",Rush(3,1.5f,.86f,-1.0f,.52f)with{Last=2.12f,Land=1.6f,Thud=.12f});
        Go("book:Marda",Out(3,.4f,.05f,.6f,.5f,.8f,Gait.Walk,0));
        Go("book:Orik",Stalk(3,1.4f,.72f,-1.1f,.08f,.7f,1.34f,.4f));
        Go("book:Hadrik",Rush(3,1.2f,.94f,.9f,.56f)with{Last=2.16f,Acts=[new(1.8f,"Attack1H",1.5f,.06f)]});
        Go("book:Doran",Stalk(3,1.5f,.8f,.9f,.12f,.84f,1.2f,.5f,Gait.Walk));
    }
}
