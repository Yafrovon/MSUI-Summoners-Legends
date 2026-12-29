using Godot;
namespace ScrollsAndSlots;

public partial class Valley
{
    // How the held weapon sits in the fighter's own frame: forward, up, right.
    public Transform3D? WeaponSeat(int id)
    {
        if(!weapons.TryGetValue(id,out var steel))return null;
        var body=Figures[id].GetChild<Node3D>(0);
        return new Transform3D(new Basis(Vector3.Up,body.GlobalRotation.Y),body.GlobalPosition).AffineInverse()*steel.GlobalTransform;
    }
    public void ArmCrusader(int id,string family,string arm="")
    {
        if(family=="Scarlet Champion")HeftGreatArm(id,arm==""?"source-arm-15576":arm,"15562","15575");
        else HeftGreatArm(id,arm==""?"source-arm-2466":arm,"8068","15754");
    }
    // A two-handed weapon held in the client's own great-weapon stance. The
    // casts decide which swing plays and when, so the plain idle and one-handed
    // clips are ignored for these bodies.
    public void HeftGreatArm(int id,string arm,string helm="",string shoulder="")
    {
        var body=Figures[id].GetChild<Node3D>(0);
        var grip=body.FindChild("Attachment_1",true,false) as Node3D
            ??throw new InvalidDataException("Great-weapon fighter missing main hand");
        if(weapons.TryGetValue(id,out var existing))existing.Visible=false;
        var steel=media.Model("../packs/book-fauna/"+arm);
        steel.Name="GreatArm";
        grip.AddChild(steel);
        weapons[id]=steel;
        // Helms and shoulders are separate models in the client. The body alone is bare.
        void Wear(string name,int socket){
            if(!File.Exists(media.FileName("../packs/book-fauna/"+name+".glb")))return;
            var part=media.Model("../packs/book-fauna/"+name);part.Name="Worn "+socket;
            (body.FindChild("Attachment_"+socket,true,false) as Node3D
                ??throw new InvalidDataException("Missing attachment "+socket)).AddChild(part);
        }
        if(helm!="")Wear("source-helm-"+helm,11);
        if(shoulder!=""){Wear("source-shoulder-"+shoulder+"-right",6);Wear("source-shoulder-"+shoulder+"-left",5);}
        Figures[id].SetMeta("rifle",true);
        Play(id,"Ready2H",1,0);
    }
}
