using System.Linq;
using System.Reflection;
namespace ScrollsAndSlots;

// The way each of Agent Three's casters takes. CasterRoads.cs walks it. The paths are written cast by cast beside the materials,
// in the SculptedThreeMatter files. Casts that stay where they are, and why, are listed in docs/SPELLCRAFT-THREE.md.
public partial class Valley
{
    static void ThreeRoads()
    {
        foreach(var part in typeof(Valley).GetMethods(BindingFlags.Static|BindingFlags.NonPublic).Where(m=>m.Name.StartsWith("ThreeRoadsOf")&&m.GetParameters().Length==0))part.Invoke(null,null);
    }
}
