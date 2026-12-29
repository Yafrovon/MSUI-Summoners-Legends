using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What lives in the Water Elemental's water. The skins keep their own water; the power is a current drawn along them.
public partial class Valley
{
    static void ThreeMatterOfWater()
    {
        ThreePower tide=new("28d0ff","f0ffff"),spring=new("40ffd8","f4fff8"),frost=new("70d8ff","ffffff"),gold=new("ffc030","fff8d0"),moon=new("7090ff","f0f4ff");
        // One heavy drop with a whole tide folded up in it.
        Work("catalog:Water Elemental:1:Droplet",tide.In("Heavy drop",Craft.Storm,null,5,SZ,width:.08f),tide.In("Crown",Craft.Stream,null,5,SZ,keeps:true),tide.In("Rising string",Craft.Stream,null,4,SZ,width:.12f),tide.In("Crown bead",Craft.Stars,null,2,keeps:true));
        // Every thread of the rain is lit from the cloud down.
        Work("catalog:Water Elemental:2:Rainfall",tide.In("Rain",Craft.Stream,null,2,-SZ,width:.16f,keeps:true,power:.8f),tide.In("Billow",Craft.Storm,null,4,width:.05f,keeps:true,power:.7f),tide.In("Drunk pool",Craft.Runes,null,6,keeps:true));
        // Scales run up the wave's back, and it breaks when they reach the lip.
        Work("catalog:Water Elemental:2:Tidal Wash",tide.In("Tide",Craft.Scales,null,9,SZ,width:.05f,power:.8f));
        // The stones are the kettle. Their cracks go white before the water boils.
        Work("book:Etris",new ThreePower("ff6a20","ffe8a8").In("Pan stone",Craft.Fissure,"3a2018",3,SZ,.07f,.08f,keeps:true),tide.In("Bead",Craft.Stars,null,2),spring.In("Condensed shell",Craft.Crystal,null,5,SZ,keeps:true,power:.7f));
        // Gold runes at the brim say how much each side is owed.
        Work("book:Rill",gold.In("Basin",Craft.Runes,null,12,SX,width:.07f,keeps:true),tide.In("Basin water",Craft.Stream,null,5,keeps:true,power:.7f),tide.In("Pour",Craft.Stream,null,5,SZ,width:.1f),gold.In("Gold lip",Craft.Char,"5a3c08",2,keeps:true));
        // The stones know the way. Each one shows its rune as the brook turns it over.
        Work("book:Soro",spring.In("Brook stone",Craft.Runes,"28343a",3,gap:.03f,width:.09f,keeps:true),spring.In("Brook",Craft.Stream,null,10,SZ,power:.7f),spring.In("Heel wing",Craft.Vines,null,3,SZ,keeps:true));
        // Ice that is keeping the thaw in. It lights from the springers to the keystone and lets go.
        Work("book:Liria",frost.In("Voussoir",Craft.Frost,"145070",3,SZ,width:.08f),frost.In("Pane",Craft.Frost,null,6,SZ,width:.05f,power:.8f),spring.In("Heal bell",Craft.Stream,null,5,SZ,keeps:true),spring.In("Melt drop",Craft.Stream,"0c4a52",4,SZ,width:.12f,inner:.6f,keeps:true,power:1.5f));
        // The deep holds its breath. Stars settle in the dark water and rise when the mouth opens.
        Work("book:Neru",moon.In("Held breath",Craft.Stars,null,6,SZ,inner:.6f),moon.In("Mouth",Craft.Storm,null,6,SX,width:.05f,power:.8f),spring.In("Spring",Craft.Stream,null,6,SZ,keeps:true));
    }
}
