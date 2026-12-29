using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in each of the Troll Headhunter's weapons. Troll work: bone that remembers, cane with fire in the grain.
public partial class Valley
{
    static void ThreeMatterOfHeadhunter()
    {
        ThreePower ember=new("ff5a14","ffe6a0"),venom=new("a8ff28","f8ffd0"),wave=new("30c8ff","e8fbff"),dusk=new("b050ff","f6dcff"),sun=new("ffb020","fff4c0");
        // The point is a coal with a bone skin. The fire is walked down the cane into it.
        Work("catalog:Troll Headhunter:1:Barbed Spear",ember.In("Barb point",Craft.Fissure,"6a4830",3,SZ,.05f),ember.In("Barb tooth",Craft.Char,"5a3a28",2,gap:.05f),ember.In("Foreshaft",Craft.Grain,"2a1510",5,SZ,width:.1f));
        // Two darts to a hand, a rune burned in each leaf that finds its partner in the air.
        Work("catalog:Troll Headhunter:2:Cross Throw",sun.In("Dart leaf",Craft.Runes,"5a2c14",2,SZ,width:.12f,keeps:true),ember.In("Dart cane",Craft.Stream,"2a1510",4,SZ,width:.12f));
        // The poison is already inside the bone and is looking for a way out.
        Work("catalog:Troll Headhunter:2:Skewer",venom.In("Barb point",Craft.Vines,"4a4a28",3,SZ,.03f,.09f),venom.In("Barb tooth",Craft.Vines,"4a4a28",2),venom.In("Poison",Craft.Stars,"1c4a08",2,keeps:true,inner:.7f),venom.In("Hide curl",Craft.Grain,"5c4a30",2),venom.In("Foreshaft",Craft.Stream,"24200c",5,SZ,width:.12f));
        // Both strands pull on the same storm.
        Work("book:Zek",wave.In("Barb point",Craft.Storm,"20485c",3,width:.09f),wave.In("Barb tooth",Craft.Crystal,"2c586a",2),wave.In("Foreshaft",Craft.Stream,"101c2c",5,-SZ,width:.12f));
        // The quarry is inside the javelin. Its scales run up the ash as the prints come closer.
        Work("book:Kejin",wave.In("Javelin head",Craft.Scales,"124058",4,SZ,.03f),wave.In("Javelin ash",Craft.Stream,"1c2030",6,SZ,width:.11f),wave.In("Quarry toe",Craft.Crystal,"0c4466",2,keeps:true),wave.In("Barb point",Craft.Runes,"2c5464",2));
        // Bark that was struck once and never went out.
        Work("book:Joro",sun.In("Slat",Craft.Grain,"2c3020",4,SX,.03f,.08f),sun.In("Pole",Craft.Fissure,"3a2010",5,SZ,.05f),sun.In("Half haft",Craft.Fissure,"3a2010",3,SZ,.05f,keeps:true),ember.In("Haft barb",Craft.Char,"5a3a20",2));
        // A warding weave. The stakes hold the names and the hoops carry them round.
        Work("book:Maza",sun.In("Hoop",Craft.Stream,"4a3008",2,SX,width:.14f),venom.In("Stake",Craft.Runes,"2c1c10",2,SZ,keeps:true),sun.In("Weaver",Craft.Weave,"5a3c0c",2,keeps:true),venom.In("Barb point",Craft.Vines,"4a4a28",3,SZ),sun.In("Foreshaft",Craft.Grain,"2a1510",4,SZ));
        // Shadow bone. The dusk is under the skin and comes out along the spines.
        Work("book:Ruljin",dusk.In("Barb point",Craft.Fissure,"2c1a40",3,SZ,.06f),dusk.In("Exit spike",Craft.Stream,"2a183c",4,SZ,width:.12f,keeps:true),dusk.In("Dusk fin",Craft.Vines,"24143a",3,SZ),dusk.In("Ready leaf",Craft.Runes,"3a2450",2,keeps:true),dusk.In("Barb tooth",Craft.Crystal,"3a2450",2),dusk.In("Foreshaft",Craft.Grain,"140c1c",5,SZ));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfHeadhunter()
    {
        Go("catalog:Troll Headhunter:2:Cross Throw",Out(2,.42f,.02f,.5f,.5f,.8f)with{Last=1.5f});
        Go("book:Zek",Out(3,.46f,.04f,.62f,.44f,-.5f,Gait.Walk));
        Go("book:Kejin",Leap(3,1.7f,.7f,1.3f,.42f,10));
        Go("book:Joro",Charge(3,1.0f,.22f,2.0f));
    }
}
