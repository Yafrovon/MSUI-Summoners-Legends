using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Dragonhawk's things. Sunfire: it is gold where it rests and white where it moves.
public partial class Valley
{
    static void ThreeMatterOfDragonhawk()
    {
        ThreePower sun=new("ffa018","fff8c8"),flame=new("ff4a14","ffe490"),sky=new("30b0ff","f0faff"),dusk=new("a050ff","f4dcff");
        // Six rockets, one spark. It goes round the rim and lights them in turn.
        Work("catalog:Dragonhawk:1:Featherbolt",sun.In("Wheel rim",Craft.Stream,"5a1408",6,width:.1f,keeps:true),flame.In("Rocket case",Craft.Char,"5a3808",2,SZ,.07f),sun.In("Wheel boss",Craft.Stars,"5a3808",2,inner:.8f,keeps:true),flame.In("Wheel spoke",Craft.Stream,"2c1410",4,SZ,width:.14f));
        // The dish is full of noon. It leaks out through the pierced birds.
        Work("catalog:Dragonhawk:2:Thermal",sun.In("Brass dish",Craft.Vines,"4a300c",6,gap:.02f,keeps:true),sun.In("Hawk body",Craft.Scales,"6a4410",3,SX,.02f,keeps:true),flame.In("Hawk wing",Craft.Vines,"6a4a18",3,width:.09f,keeps:true),flame.In("Tail streamer",Craft.Stream,"6a3408",3,-SX,width:.12f,keeps:true),sun.In("Fan vane",Craft.Stream,"5a380c",3,SY,width:.1f));
        // The rope was plaited out of a fire and has been waiting to be asked.
        Work("catalog:Dragonhawk:2:Burning Wake",flame.In("Rope core",Craft.Weave,"2c0c08",16,SZ,width:.12f,keeps:true),sun.In("Handle",Craft.Runes,"5a1408",3,SX,.04f,.1f));
        // Coal that went on burning after the dragon left.
        Work("book:Ember",flame.In("Coal crust",Craft.Char,"241014",2,gap:.1f,width:.1f,keeps:true),flame.In("Trough floor",Craft.Fissure,"1c1014",8,SX,.04f,keeps:true),flame.In("Trough rail",Craft.Runes,"2c1820",9,SX,.03f,.09f),sun.In("Rail post",Craft.Char,"4a300c",2,keeps:true));
        // Sky in the post, sun in the arms.
        Work("book:Vaela",sky.In("Post foot",Craft.Storm,"0c2c5c",4,SZ,inner:.6f),sky.In("Post cap",Craft.Storm,"0c2c5c",3,SZ,inner:.6f),sun.In("Brass arm",Craft.Stream,"5a380c",4,SX,.02f,.1f),sky.In("Fare disc",Craft.Runes,"14446c",3,gap:.05f,keeps:true),sun.In("Arm hub",Craft.Crystal,"5a380c",2,gap:.06f),sun.In("Thrown bow",Craft.Stream,null,5,SZ,keeps:true));
        // The teeth are lit by what they are holding shut.
        Work("book:Windsong",flame.In("Brass tooth",Craft.Char,"5a380c",1.6f,SX,.1f,.11f),sun.In("Slide body",Craft.Runes,"5c5648",3,gap:.05f,keeps:true),sun.In("Pull tab",Craft.Stream,"5a380c",3,keeps:true),flame.In("Zip tape",Craft.Stream,"4a1810",14,SZ,width:.07f));
        // Planks of sunlight. The crack is where they stop being solid.
        Work("book:Lyren",sun.In("Sun plank",Craft.Grain,"6a440c",4,SY,.03f,.09f),sun.In("Post",Craft.Runes,"5a380c",6,SZ,width:.1f),flame.In("Post binding",Craft.Weave,"5a1408",2),sun.In("Hand rope",Craft.Stream,null,12,SZ,width:.13f),sun.In("Deck rope",Craft.Stream,null,12,SZ,width:.13f));
        // Nobody passes until dusk has been paid.
        Work("book:Sable",dusk.In("House post",Craft.Runes,"150c2c",5,SZ,.04f,.1f),dusk.In("Boom band",Craft.Fissure,"241248",2,gap:.06f,width:.1f),dusk.In("Toll lamp",Craft.Stars,null,2,inner:.9f,keeps:true),sun.In("Toll bowl",Craft.Vines,"4a300c",4),dusk.In("Counterweight",Craft.Stars,"0c081c",3,inner:.8f),sun.In("Boom hub",Craft.Stream,"4a300c",3));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfDragonhawk()
    {
        Go("catalog:Dragonhawk:1:Featherbolt",Swoop(1,1.3f,1.0f,1.5f,.05f));
        Go("catalog:Dragonhawk:2:Burning Wake",new(Goal.Row,1.2f,new(.1f,0),new(.6f,.4f,-1.2f,1.5f,16,Gait:Gait.Run,Pace:Pace.Settle),new(1.05f,1,-.9f,.3f,-22,Gait:Gait.Run,Pace:Pace.Gather),new(1.22f,1.1f,0,.9f,18,Gait:Gait.Run,Pace:Pace.Settle),new(1.42f,.98f,1.1f,.3f,-18,Gait:Gait.Run),new(1.7f,.5f,1.5f,1.1f,8,Gait:Gait.Run),new(1.98f,0,Gait:Gait.Run,Look:Look.Way)){Last=1.42f});
        Go("book:Ember",Hover(3,.24f,1.9f,.8f,.3f,-.4f,-16,stay:.5f));
        Go("book:Vaela",Hover(3,.42f,2.2f,.98f,.15f,.3f,-6,stay:.38f));
        Go("book:Windsong",Swoop(3,1.7f,1.1f,-1.9f,.6f));
        Go("book:Lyren",new(Goal.Foe,2.4f,new(.62f,0),new(1.24f,.66f,0,.35f,Gait:Gait.Run,Pace:Pace.Even),new(1.5f,.9f,0,1.9f,18,Pace:Pace.Settle),new(1.6f,.96f,.2f,2.0f,-10),new(2.0f,.8f,1.0f,1.6f,-6,Gait:Gait.Run),new(2.74f,0,Gait:Gait.Run)){Last=1.9f});
        Go("book:Sable",Hover(3,.52f,1.5f,.9f,.95f,.9f,-12,stay:.32f,blow:true));
    }
}
