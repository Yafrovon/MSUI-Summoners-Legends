using Godot;
namespace ScrollsAndSlots;

public partial class Valley
{
    // A marksman's own long gun, shouldered with the client's rifle clips. The
    // muzzle and lock are named so a cast can fire from the metal itself.
    public void ShoulderRifle(int id,string gun="source-rifle-8095")
    {
        var body=Figures[id].GetChild<Node3D>(0);
        var grip=body.FindChild("Attachment_1",true,false) as Node3D
            ??throw new InvalidDataException("Rifleman missing main hand");
        if(weapons.TryGetValue(id,out var existing))existing.Visible=false;
        var rifle=media.Model("../packs/book-fauna/"+gun);
        rifle.Name="Rifle";
        grip.AddChild(rifle);
        weapons[id]=rifle;
        Figures[id].SetMeta("rifle",true);
        Play(id,"ReadyRifle",1,0);
    }
}
