using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Nether Ray's machines. Pace is a substance here: violet when it is held, white when it runs.
public partial class Valley
{
    static void ThreeMatterOfNetherRay()
    {
        ThreePower stat=new("a050ff","f8e8ff"),pace=new("30e8ff","f0ffff"),gold=new("ffb030","fff6c8"),pink=new("ff58d0","ffe6f8");
        // Each weight is a ball of lightning that has been made to hold on.
        Work("catalog:Nether Ray:1:Ray Lash",stat.In("Static weight",Craft.Storm,"1c0c44",3,inner:.8f,keeps:true),gold.In("Weight band",Craft.Runes,"4a300c",4),stat.In("Bolas cord",Craft.Stream,"241448",8,SZ,width:.14f),stat.In("Cord lap",Craft.Stream,"241448",7,SZ,width:.14f,keeps:true));
        // The wheel is glass with the charge sorted into sectors. The pillars drink from it.
        Work("catalog:Nether Ray:2:Static Field",stat.In("Wheel glass",Craft.Storm,null,6,width:.06f,power:.8f),stat.In("Wheel rim",Craft.Traces,"4a4460",9,gap:.02f),pace.In("Glass pillar",Craft.Stream,"0c3058",4,-SZ,width:.09f,inner:.7f),pink.In("Foil leaf",Craft.Crystal,null,2,keeps:true),stat.In("Machine bed",Craft.Runes,"14102c",9,SX,.03f,.09f),pace.In("Brass ball",Craft.Storm,"4a300c",2));
        // The horn is a way down. What it takes goes round the inside until it is gone.
        Work("catalog:Nether Ray:2:Void Draw",stat.In("Funnel horn",Craft.Stream,"3c240c",7,-SZ,.02f,.08f),stat.In("Dark throat",Craft.Stars,"0a0418",4,inner:.9f,keeps:true),stat.In("Funnel collar",Craft.Runes,"241044",7,gap:.03f,width:.1f));
        // The flame has read the runes on its own pipe.
        Work("book:Ixi",pink.In("Burner barrel",Craft.Runes,"4a300c",5,SZ,.04f,.1f),stat.In("Air collar",Craft.Storm,"241044",3,keeps:true),stat.In("Iron foot",Craft.Fissure,"14102c",4,gap:.05f),gold.In("Foot ring",Craft.Stream,"4a300c",7),pink.In("Tap key",Craft.Crystal,"4c0c38",2,keeps:true));
        // Haste, bottled before it could spoil.
        Work("book:Nelra",pace.In("Bottle glass",Craft.Stream,null,6,SZ,width:.06f,power:.8f),pace.In("Bottled haste",Craft.Storm,null,4,SZ,keeps:true),stat.In("Bottle label",Craft.Runes,"3c3458",3,gap:.04f),stat.In("Gag body",Craft.Grain,"3c2410",4,SZ,.03f),pace.In("Cork plug",Craft.Fissure,"3c2410",3,gap:.06f,keeps:true),gold.In("Neck ring",Craft.Stream,"4a300c",4));
        // Three rings that were never told to stop.
        Work("book:Zephi",pace.In("Rotor band",Craft.Stream,"1c0c44",5,width:.12f,keeps:true),pink.In("Rotor hub",Craft.Stars,"4c0c38",2,inner:.9f,keeps:true),pace.In("Middle ring band",Craft.Runes,"0c4038",10,width:.1f),gold.In("Outer ring band",Craft.Runes,"4a300c",11,width:.1f),stat.In("Stand",Craft.Vines,"14102c",4,SZ),pace.In("Rotor spoke",Craft.Stream,null,3,SZ,width:.14f));
        // The stone is a day that was folded flat. The shadow goes where it is told.
        Work("book:Aven",gold.In("Dial stone",Craft.Runes,"4c4468",6,gap:.03f,width:.08f),gold.In("Gnomon",Craft.Stream,"5a3c0c",4,SZ,.03f,.11f),gold.In("Hour pane",Craft.Storm,null,3,SY,keeps:true),stat.In("Shadow",Craft.Stars,"0c0424",3,inner:.8f,keeps:true),stat.In("Dial post",Craft.Fissure,"38304c",4,SZ,.04f),gold.In("Dial band",Craft.Stream,"4a300c",9));
        // The hours in this one have been awake all night.
        Work("book:Vusk",stat.In("Watch dial",Craft.Runes,"241848",6,gap:.03f,width:.09f,keeps:true),stat.In("Lid",Craft.Stars,"1c0c44",4,inner:.8f),stat.In("Watch case",Craft.Vines,"100c24",5,width:.07f),gold.In("Watch rim",Craft.Stream,"4a300c",7),pace.In("Hand",Craft.Storm,"0c3850",2,SZ,keeps:true),gold.In("Lid crest",Craft.Crystal,"5a3c0c",2));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfNetherRay()
    {
        Go("catalog:Nether Ray:1:Ray Lash",new(Goal.Foe,1.0f,new(.02f,0),new(.4f,.5f,1.0f,.7f,10,Gait:Gait.Run),new(.72f,1,.9f,.1f,-10,Gait:Gait.Run),new(.94f,1.18f,.2f,.4f,8,Gait:Gait.Run,Look:Look.Way),new(1.14f,.7f,-1.1f,.8f,Gait:Gait.Run,Look:Look.Way),new(1.38f,0,Gait:Gait.Run,Look:Look.Way)){Last=.94f});
        Go("catalog:Nether Ray:2:Static Field",Out(2,.36f,.04f,.8f,.34f,-1.0f,Gait.Run,0));
        Go("catalog:Nether Ray:2:Void Draw",Hover(2,.5f,1.4f,.66f,.2f,-.4f,-20,stay:.4f));
    }
}
