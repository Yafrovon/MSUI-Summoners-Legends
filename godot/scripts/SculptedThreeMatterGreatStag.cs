using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Great Stag's things. The wood is awake: sap that glows, dew that keeps the moon, leaves that remember the sun.
public partial class Valley
{
    static void ThreeMatterOfGreatStag()
    {
        ThreePower sap=new("a0ff30","fbffd8"),amber=new("ffa018","fff6c0"),dew=new("60e0ff","f8ffff"),rose=new("ff50a8","ffe8f4"),moss=new("40ffa0","f0fff6");
        // Amber between the scales. It was a tree's whole summer.
        Work("catalog:Great Stag:1:Antler Tap",amber.In("Cone heart",Craft.Char,"3c1c0c",3,SZ,.09f,.1f),amber.In("Scale",Craft.Vines,"5a340c",2,SX,.03f,.1f),amber.In("Seed wing",Craft.Vines,"6a5838",2,keeps:true));
        // The house was carved from a tree that is still growing.
        Work("catalog:Great Stag:2:Forest Call",sap.In("Roof board",Craft.Vines,"1c4418",4,SZ,.02f,.09f,keeps:true),sap.In("House front",Craft.Grain,"5a2810",4,SZ,.03f,keeps:true),amber.In("Door ring",Craft.Stream,"5a3c0c",3,keeps:true),amber.In("Red breast",Craft.Stars,"6a2408",2,inner:.8f,keeps:true),amber.In("Robin body",Craft.Scales,"3c2418",3,keeps:true),sap.In("Birch pole",Craft.Runes,"4c4840",5,SZ,width:.1f));
        // Moonlight comes up the stem and the flower lets it fall.
        Work("catalog:Great Stag:2:Dewfall",rose.In("Pink sepal",Craft.Vines,"5a0c34",3,SZ,width:.1f),new ThreePower("a060ff","f4e4ff").In("Violet skirt",Craft.Vines,"2c1458",3,-SZ,width:.09f),dew.In("Dew drop",Craft.Stars,null,2,inner:.9f,keeps:true),rose.In("Bloom tube",Craft.Stream,"5a0c34",3,SZ),moss.In("Leaf",Craft.Vines,"1c4420",2,SX),dew.In("Stamen",Craft.Stream,null,2,SZ,keeps:true),dew.In("Trellis post",Craft.Vines,"7a86b4",3,SZ,width:.08f),dew.In("Lath",Craft.Grain,"7a86b4",2,SX,width:.08f),dew.In("Top rail",Craft.Runes,"7a86b4",5,SX,width:.09f));
        // Every patch is a season. The stitches are the light between them.
        Work("book:Russet",amber.In("Quilt patch",Craft.Vines,null,4,SZ,width:.08f,keeps:true),amber.In("Quilt hem",Craft.Stream,null,14,SZ,width:.12f,keeps:true),amber.In("Oak leaf patch",Craft.Vines,"6a4408",2,SZ,.03f,.11f,keeps:true),amber.In("Padded wrap",Craft.Weave,null,5,keeps:true));
        // The river's own line. The posts drink from below and light to the fork.
        Work("book:Brook",moss.In("Forked post",Craft.Grain,"3c2414",5,SZ,.05f,.1f),moss.In("Post moss",Craft.Stars,"1c4418",3,keeps:true),moss.In("Post fork",Craft.Grain,"3c2414",3,SZ,.05f),amber.In("Peg half",Craft.Runes,"5a3c0c",2,keeps:true),dew.In("Washing line",Craft.Stream,null,16,SZ,width:.14f));
        // Each stone rings, and the ring is a rune.
        Work("book:Hart",moss.In("Stone",Craft.Runes,"1c3c34",3,SZ,.05f,.09f,keeps:true),amber.In("Hoof half",Craft.Grain,"3c2010",3,SZ,.03f),amber.In("Hoof tuft",Craft.Stars,"6a5c40",2,keeps:true));
        // Seven grapes, seven small suns seen through skin.
        Work("book:Halo",sap.In("Grape",Craft.Storm,"2c5a0c",2,inner:.9f,keeps:true),sap.In("Five point leaf",Craft.Vines,"1c4418",3,width:.08f,keeps:true),amber.In("Main stalk",Craft.Grain,"3c2010",4,-SZ),sap.In("Grape vine",Craft.Stream,null,8,SZ,width:.12f));
        // A tree a thousand years old and one night tall.
        Work("book:Fen",rose.In("Petal",Craft.Vines,"6a2448",2,keeps:true),rose.In("Leaning trunk",Craft.Fissure,"2c1a14",6,SZ,.05f,.08f,keeps:true),rose.In("Bonsai arm",Craft.Grain,"2c1a14",5,SZ,keeps:true),moss.In("Leaf pad",Craft.Vines,"14381c",3,keeps:true),new ThreePower("6060ff","e8ecff").In("Glazed tray",Craft.Runes,"18103c",8,gap:.03f,width:.09f,keeps:true));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfGreatStag()
    {
        Go("catalog:Great Stag:1:Antler Tap",Backs(Rush(1,1.8f,.03f,-.7f,.24f)));
    }
}
