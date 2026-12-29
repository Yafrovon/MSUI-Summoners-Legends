using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Void Terror's things. They were ordinary until something looked out of them.
public partial class Valley
{
    static void ThreeMatterOfVoidTerror()
    {
        ThreePower gaze=new("a8ff30","fcffe0"),voids=new("9048ff","f2e0ff"),red=new("ff3050","ffd8c8"),gold=new("ffb030","fff6c8"),sea=new("30ffc8","f2fffb"),blue=new("40b8ff","f2fdff");
        // The far end of it is not in this field.
        Work("catalog:Void Terror:1:Gaze",voids.In("Tube wall",Craft.Vines,"1c0c40",5,SX,.03f,.09f),gold.In("Tube collar",Craft.Runes,"4a300c",5,gap:.04f,width:.11f),gaze.In("Eye iris",Craft.Storm,null,2,keeps:true),gaze.In("Lens hood",Craft.Stream,"4a300c",4,SX),voids.In("Eyepiece",Craft.Stars,"0c0618",3,inner:.9f),gaze.In("Eye white",Craft.Fissure,"6a6050",3,keeps:true),gaze.In("Hide lacing",Craft.Stream,null,3,width:.16f));
        // Forty-two lids and nobody asleep.
        Work("catalog:Void Terror:2:Many Eyes",gaze.In("Die body",Craft.Fissure,"140c24",4,gap:.07f,width:.09f),gaze.In("Eye white",Craft.Fissure,"7a7060",2,width:.09f,keeps:true),voids.In("Lid",Craft.Vines,"2c2040",2,width:.12f));
        // It was knitted in the dark, out of the dark, to measure.
        Work("catalog:Void Terror:2:Night Veil",voids.In("Knitted cap",Craft.Stars,null,8,SZ,inner:.8f,keeps:true),voids.In("Cap cuff",Craft.Runes,null,9,SX,width:.1f,keeps:true),red.In("Bell band",Craft.Stream,"4c0c14",2),gold.In("Bell ball",Craft.Char,"5a380c",2,gap:.08f,keeps:true));
        // The bird says the hour. The house is what makes the hour come.
        Work("book:Vorr",red.In("Box house",Craft.Grain,"2c100c",5,SZ,.05f,.09f),red.In("Roof board",Craft.Runes,"480c14",4,SZ,.05f,.1f),gold.In("Bird body",Craft.Scales,"6a2c08",3,gap:.03f,keeps:true),gold.In("Back door",Craft.Vines,"4a300c",3),red.In("Box post",Craft.Stream,"1c0c14",4,SZ),red.In("Shard iron",Craft.Fissure,"341018",3,gap:.06f),gold.In("Bird wing",Craft.Vines,"5a380c",2,keeps:true),gaze.In("Eye white",Craft.Fissure,"7a7060",2,keeps:true));
        // The lenses drink. What they have drunk is still in the rings.
        Work("book:Azel",blue.In("Pupil ring",Craft.Storm,null,3,width:.11f,keeps:true),blue.In("Nose bridge",Craft.Runes,null,5,SZ,width:.13f),blue.In("Temple arm",Craft.Grain,"2c140c",5,SX,.05f,.13f),blue.In("Temple hook",Craft.Stream,"44200c",2,keeps:true),red.In("Shard iron",Craft.Fissure,"341018",3,gap:.06f),blue.In("Drunk life",Craft.Stream,null,7,SZ,keeps:true));
        // It measures how long you have. The numbers were not printed.
        Work("book:Duskir",sea.In("Leather case",Craft.Fissure,"0c2c24",5,gap:.06f,width:.09f),sea.In("Case band",Craft.Runes,"4a300c",7,gap:.04f,width:.11f),sea.In("Steel tape",Craft.Runes,null,18,SZ,width:.1f),sea.In("Eye iris",Craft.Storm,null,2,keeps:true),sea.In("Eye white",Craft.Fissure,"7a7060",2,keeps:true),sea.In("Hook plate",Craft.Stream,"343c50",2),blue.In("Length of time",Craft.Storm,null,2,keeps:true),red.In("Shard iron",Craft.Fissure,"341018",3,gap:.06f));
        // The slides are of rooms where somebody was being watched.
        Work("book:Yzora",gold.In("Lantern box",Craft.Fissure,"38101c",4,gap:.07f,width:.09f,keeps:true),gold.In("Box window",Craft.Storm,null,3,keeps:true),gold.In("Lens barrel",Craft.Stream,"4a300c",4,SX,.02f,.1f),voids.In("Slide wood",Craft.Grain,"2c180c",5,SX,.04f),gold.In("Chimney",Craft.Runes,"181024",4,SZ,.05f,.11f),gaze.In("Slide glass",Craft.Stars,null,3,inner:.8f,keeps:true),gold.In("Eye frame",Craft.Stream,null,6,keeps:true),red.In("Shard iron",Craft.Fissure,"341018",3,gap:.06f));
        // Behind the slats it is always some other night.
        Work("book:Khar",voids.In("Slat",Craft.Stars,"140830",9,SX,inner:.9f),gold.In("Head rail",Craft.Runes,"4a300c",13,SX,.04f,.1f,keeps:true),red.In("Rail end",Craft.Storm,"4c0c14",2,keeps:true),voids.In("Blind cord",Craft.Stream,null,8,SZ,width:.15f),gaze.In("Eye white",Craft.Fissure,"7a7060",2,keeps:true),red.In("Shard iron",Craft.Fissure,"341018",3,gap:.06f));
    }

    // The way the caster goes with each of these.
    static void ThreeRoadsOfVoidTerror()
    {
        Go("catalog:Void Terror:1:Gaze",Backs(Rush(1,1.9f,.06f,.8f,.26f)));
        Go("catalog:Void Terror:2:Many Eyes",Out(2,.36f,.03f,.5f,.3f,-.6f));
        Go("catalog:Void Terror:2:Night Veil",Leap(2,1.4f,.42f,1.3f,.2f,14));
        Go("book:Azel",Out(3,.44f,.06f,.84f,.5f,.4f,Gait.Walk));
        Go("book:Duskir",new(Goal.Foe,1.9f,new(.56f,0),new(1.2f,.94f,1.1f,Gait:Gait.Run,Look:Look.Way),new(1.6f,1,.9f),new(1.8f,1,.9f),new(2.1f,.92f,-1.4f,Gait:Gait.Run,Look:Look.Way),new(2.76f,0,Gait:Gait.Run,Look:Look.Way)){Last=2.1f});
        Go("book:Khar",Out(3,.4f,.1f,1.1f,.36f,0,Gait.Run,0)with{Land=1.6f,Thud=.12f});
    }
}
