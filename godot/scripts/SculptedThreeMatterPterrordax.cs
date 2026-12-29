using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Pterrordax's things. Old and cruel workmanship: blood-orange heat, teal poison, white air.
public partial class Valley
{
    static void ThreeMatterOfPterrordax()
    {
        ThreePower heat=new("ff6418","fff0a8"),teal=new("30ffd0","f0fffa"),air=new("68d0ff","faffff"),gold=new("ffb020","fff6c0"),shade=new("9050ff","f0dcff");
        // The fly was tied out of something that is still alive, so it lights as it is looked at.
        Work("catalog:Pterrordax:1:Hooked Beak",teal.In("Fly body",Craft.Scales,"0c3c40",3,SX,.03f,.1f),teal.In("Pace scale",Craft.Crystal,null,2,keeps:true),gold.In("Hackle",Craft.Stream,"6a5c40",2,keeps:true),gold.In("Gilt hook",Craft.Runes,"5a3808",7,SZ,.02f,.1f));
        // Felt that has beaten the dust out of a thousand skies.
        Work("catalog:Pterrordax:2:Wingbeat",teal.In("Felt back",Craft.Weave,"0c3438",6,SZ,width:.09f),air.In("Felt strip",Craft.Stream,"6a6450",3,SY,width:.1f),gold.In("Felt handle",Craft.Runes,"5a3808",4,SZ,width:.12f));
        // The teeth were set with venom and it runs from one end to the other as they cut.
        Work("catalog:Pterrordax:2:Crosscut",teal.In("Saw blade",Craft.Runes,"283850",9,SX,.03f,.085f),teal.In("Saw spine",Craft.Stream,"14102c",7,SX,width:.12f),heat.In("Saw handle",Craft.Grain,"4a1808",4,SZ,.04f,.1f));
        // The fire is older than the iron.
        Work("book:Krax",heat.In("Iron body",Craft.Fissure,"341010",4,SX,.07f,.09f),heat.In("Iron sole",Craft.Runes,"3c4458",6,gap:.05f,width:.09f),heat.In("Coal",Craft.Char,"2c1008",2,gap:.09f,keeps:true),heat.In("Iron waist",Craft.Stream,"4a300c",7),gold.In("Lid plate",Craft.Vines,"14102c",4),gold.In("Iron grip",Craft.Grain,"5c5038",4,SX));
        // It draws from under the field. You can see how far down.
        Work("book:Sira",air.In("Pump barrel",Craft.Stream,"0c3c44",5,SZ,.02f,.09f),gold.In("Pump band",Craft.Runes,"5a3808",6,width:.1f),air.In("Pump foot",Craft.Stars,"14102c",4,inner:.8f),heat.In("Lever arm",Craft.Grain,"4a1808",4,SZ,.03f),air.In("Spout",Craft.Storm,"0c3c44",3,keeps:true));
        // The shell is sealed with light, and it knows about the hinge.
        Work("book:Talon",gold.In("Nut shell",Craft.Fissure,"3c2010",3,SZ,.08f,.1f),teal.In("Cracker lever",Craft.Runes,"4a320c",8,SZ,.02f,.09f),teal.In("Hinge",Craft.Crystal,"5a3808",2,gap:.06f),gold.In("Shell ridge",Craft.Grain,"3c2010",2));
        // The canvas is only there so the wind has something to hold.
        Work("book:Arin",air.In("Canvas gore",Craft.Stream,null,7,SZ,width:.08f,power:.9f),gold.In("Glider beak",Craft.Runes,"5a3808",3,SX,.04f,.1f),heat.In("Glider spar",Craft.Grain,"4a1808",7,SZ,width:.12f),heat.In("Glider keel",Craft.Grain,"4a1808",7,SZ,width:.12f));
        // The head was forged in a room with no light, and kept it.
        Work("book:Yarro",shade.In("Pick head",Craft.Runes,"1c1434",8,SZ,.05f,.1f),shade.In("Pick handle",Craft.Grain,"2c1810",6,SX,.03f,.09f),shade.In("Guard face",Craft.Fissure,"283454",4,gap:.05f),shade.In("Pick chisel",Craft.Storm,"2c1458",2,keeps:true),gold.In("Guard boss plate",Craft.Vines,"5a3808",3));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfPterrordax()
    {
        Go("catalog:Pterrordax:1:Hooked Beak",new(Goal.Middle,.16f,new(.02f,0),new(.4f,1,.2f,1.0f,14,Gait:Gait.Run),new(.72f,.2f,.1f,1.6f,20,Gait:Gait.Run,Pace:Pace.Gather),new(.96f,-.3f,0,1.3f,12,Gait:Gait.Run),new(1.36f,0,Gait:Gait.Run)){Blow=false,Last=.96f});
        Go("catalog:Pterrordax:2:Wingbeat",Hover(2,.68f,2.4f,.74f,.7f,0,-8,stay:.26f,blow:true));
        Go("catalog:Pterrordax:2:Crosscut",new(Goal.Foe,1.2f,new(.16f,0),new(.6f,.4f,-1.3f,1.3f,14,Gait:Gait.Run,Pace:Pace.Settle),new(1.05f,1,-.6f,.5f,-20,Gait:Gait.Run,Pace:Pace.Gather),new(1.24f,1.14f,.9f,1.2f,16,Gait:Gait.Run),new(1.44f,.94f,.2f,.6f,-14,Gait:Gait.Run),new(1.98f,0,Gait:Gait.Run,Look:Look.Way)){Last=1.44f});
        Go("book:Krax",new(Goal.Foe,1.2f,new(.1f,0),new(.7f,.62f,-.6f,2.8f,14,Gait:Gait.Run,Pace:Pace.Settle),new(1.34f,.86f,-.3f,3.0f,4,Gait:Gait.Run),new(1.6f,1,0,.3f,-38,Pace:Pace.Gather),new(1.86f,1,0,.1f),new(2.76f,0,Gait:Gait.Run,Look:Look.Home)){Last=1.86f,Land=1.6f,Thud=.16f});
        Go("book:Sira",Hover(3,.5f,1.9f,.92f,.15f,-1.1f,16,stay:.42f));
        Go("book:Talon",new(Goal.Foe,1.2f,new(.1f,0),new(.6f,.7f,1.5f,2.0f,10,Gait:Gait.Run,Look:Look.Way),new(1.0f,1.3f,.4f,2.2f,Gait:Gait.Run,Look:Look.Way),new(1.3f,.9f,-1.3f,2.0f,8,Gait:Gait.Run,Look:Look.Way),new(1.6f,1,-.3f,.4f,-28,Gait:Gait.Run,Pace:Pace.Gather),new(1.9f,1,-.3f,.6f),new(2.76f,0,Gait:Gait.Run,Look:Look.Home)){Last=1.9f});
        Go("book:Arin",new(Goal.Foe,1.0f,new(.74f,0,0,.0f),new(1.1f,.12f,0,1.0f,12,Gait:Gait.Run,Pace:Pace.Settle),new(1.6f,1,0,.9f,-6,Gait:Gait.Run,Pace:Pace.Gather),new(1.92f,1.34f,.6f,1.7f,18,Gait:Gait.Run,Pace:Pace.Settle,Look:Look.Way),new(2.34f,.6f,2.0f,1.4f,Gait:Gait.Run,Look:Look.Way),new(2.76f,0,Gait:Gait.Run,Look:Look.Way)){Last=1.8f});
        Go("book:Yarro",new(Goal.Foe,-1.3f,new(.12f,0),new(.7f,.6f,-2.2f,1.2f,6,Gait:Gait.Run,Look:Look.Way),new(1.2f,1.0f,-.8f,1.3f,8,Gait:Gait.Run),new(1.6f,1,0,.2f,-24,Pace:Pace.Gather),new(1.9f,1,0,.1f),new(2.32f,.6f,1.9f,1.3f,Gait:Gait.Run,Look:Look.Way),new(2.76f,0,Gait:Gait.Run,Look:Look.Way)){Last=1.9f});
    }
}
