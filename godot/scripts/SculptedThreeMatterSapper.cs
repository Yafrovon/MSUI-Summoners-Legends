using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Goblin Sapper's things. Everything is about to go off, and you can see it thinking about it.
public partial class Valley
{
    static void ThreeMatterOfSapper()
    {
        ThreePower spark=new("ff8a18","fff2a8"),ember=new("ff2c14","ffb050"),venom=new("80ff28","f8ffd8"),sea=new("28d0ff","f0feff"),gilt=new("ffb830","fff8c8"),ghost=new("b070ff","f6e4ff");
        // The tank is awake. It climbs the glass towards the hose.
        Work("catalog:Goblin Sapper:1:Fuse Tap",venom.In("Poison tank",Craft.Storm,"1c4410",3,SZ,inner:.7f),ember.In("Pump barrel",Craft.Fissure,"44100c",4,SX,.04f),gilt.In("Tank band",Craft.Runes,"4a3008",5),venom.In("Pump grip",Craft.Grain,"3c1c0c",3),venom.In("Rod",Craft.Stream,"4c5044",3,SX,width:.14f));
        // Steel that was sharpened on a fuse and still smokes.
        Work("catalog:Goblin Sapper:2:Fuse Cutter",spark.In("Steel blade",Craft.Storm,"3c4c64",3,SX,.02f,.09f),spark.In("Brass cheek",Craft.Traces,"4a3008",5,gap:.02f,width:.09f),ember.In("Finger ring",Craft.Stream,"44100c",3),spark.In("Armour slice",Craft.Fissure,"2c3850",3,gap:.07f,keeps:true));
        // It grinds sparks small enough to pour.
        Work("catalog:Goblin Sapper:2:Black Powder",spark.In("Mill body",Craft.Grain,"341a0c",4,-SZ,.05f,.09f),ember.In("Turning head",Craft.Char,"44100c",3,gap:.05f),gilt.In("Mill foot",Craft.Runes,"4a3008",5),gilt.In("Mill collar",Craft.Stream,"4a3008",5),spark.In("Crank",Craft.Stream,"4c4438",3,width:.14f));
        // The red plate counts down in runes nobody taught it.
        Work("book:Fuze",ember.In("Box shell",Craft.Runes,"3c0c0c",5,SZ,.05f,.1f),ember.In("Red stick",Craft.Char,"44100c",2,SZ,.08f,keeps:true),gilt.In("Warning plate",Craft.Storm,"5a3c08",3,keeps:true),spark.In("Plunger",Craft.Stream,"4a3008",3,-SZ,width:.12f),spark.In("Cable",Craft.Stream,null,16,SZ,width:.14f));
        // The bad dreams of a harbour, under pressure.
        Work("book:Blix",sea.In("Mine shell",Craft.Fissure,"082c40",5,gap:.06f,width:.08f),sea.In("Horn",Craft.Crystal,"5a3c08",2,SZ,.05f),sea.In("Mine girdle",Craft.Runes,"4a3008",10,gap:.03f,width:.1f),sea.In("Mooring chain",Craft.Stream,"3c4048",3,keeps:true));
        // Two coals under a skin that cannot hold them.
        Work("book:Snip",ember.In("Cherry flesh",Craft.Char,"300608",4,gap:.07f),gilt.In("Cherry cup",Craft.Runes,"4a3008",3),venom.In("Leaf",Craft.Vines,"143c10",4,SX),spark.In("Cherry stalk",Craft.Stream,null,6,SZ,width:.13f));
        // The wool is a morning that somebody wound up small.
        Work("book:Glint",gilt.In("Bulb glass",Craft.Storm,null,6,SZ,width:.06f,power:.8f),gilt.In("Bright wool",Craft.Stream,null,3,SZ,width:.15f,keeps:true),sea.In("Pearl collar",Craft.Runes,"0c3c40",4,gap:.04f),gilt.In("Brass cap",Craft.Traces,"4a3008",4,gap:.03f),gilt.In("Glass shard",Craft.Crystal,null,2,keeps:true));
        // The joke is in the box. It has been laughing for years.
        Work("book:Charr",ghost.In("Jack face",Craft.Fissure,"44307a",4,gap:.06f,width:.08f,keeps:true),ghost.In("Jack grin",Craft.Storm,null,2,keeps:true),ghost.In("Box",Craft.Stars,"150c24",4,inner:.7f),ember.In("Diamond",Craft.Runes,"4a0c14",2,gap:.06f),ghost.In("Lid",Craft.Vines,"44100c",5),sea.In("Jester horn",Craft.Stream,"0c4440",3,width:.1f));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfSapper()
    {
        Go("catalog:Goblin Sapper:1:Fuse Tap",Rush(1,1.35f,.02f,.6f,.24f));
        Go("catalog:Goblin Sapper:2:Fuse Cutter",Stalk(2,1.3f,.5f,-1.0f,.04f,.46f,.74f,.3f));
        Go("catalog:Goblin Sapper:2:Black Powder",Out(2,.5f,.02f,.62f,.02f,-.7f,Gait.Run,0)with{Last=1.08f});
        Go("book:Fuze",Out(3,.42f,.08f,.62f,.03f,.8f,Gait.Run,0)with{Last=1.62f});
        Go("book:Blix",Leap(3,1.5f,.72f,2.0f,.3f,24,stay:.24f)with{Thud=.2f});
        Go("book:Snip",Out(3,.38f,.1f,.7f,.1f,-.8f));
        Go("book:Glint",Leap(3,1.0f,.74f,1.3f,.5f,8,stay:.3f)with{Thud=.05f});
    }
}
