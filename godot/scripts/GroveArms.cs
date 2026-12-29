using Godot;
namespace ScrollsAndSlots;
public partial class Valley
{
    // The same fork stays in hand from idle through the last motes.
    public void GroveWand(int id)
    {
        var body=Figures[id].GetChild<Node3D>(0);
        var grip=body.FindChild("Attachment_1",true,false) as Node3D
            ??throw new InvalidDataException("Dryad missing main hand");
        if(weapons.TryGetValue(id,out var existing))existing.Visible=false;
        var branch=new Node3D{Name="Grove wand",Scale=new(.79f,.64f,.64f)};
        grip.AddChild(branch);
        weapons[id]=branch;
        var bark=new StandardMaterial3D{AlbedoColor=new Color("965131"),Roughness=.72f};
        var wrapping=new StandardMaterial3D{AlbedoColor=new Color("f8b755"),Metallic=.29f};
        var leaf=new StandardMaterial3D{AlbedoColor=new Color("427f39"),Roughness=.57f};
        var honey=new StandardMaterial3D{AlbedoColor=new Color("ffb033"),EmissionEnabled=true,Emission=new Color("8a5114")};
        void Limb(Vector3 a,Vector3 b,float wide,float tip,Material mat)
        {
            branch.AddChild(new MeshInstance3D{
                Mesh=new CylinderMesh{Height=(b-a).Length(),BottomRadius=wide,TopRadius=tip,RadialSegments=7,Rings=0},
                MaterialOverride=mat,Position=(a+b)*.5f,Basis=new Basis(new Quaternion(Vector3.Up,(b-a).Normalized()))});
        }
        var x=Vector3.Right;var y=Vector3.Up;
        Limb(-x*.364f,x*.857f,.046f,.038f,bark);
        Limb(-x*.42f,-x*.296f,.062f,.091f,wrapping);
        Limb(x*.218f,x*.356f,.061f,.058f,wrapping);
        var fork=x*1.126f+y*.14f;
        Limb(x*.807f,fork,.043f,.087f,bark);
        Limb(fork-x*.044f,fork+x*.114f,.098f,.073f,wrapping);
        foreach(int sign in new[]{1,-1}){
            var mid=fork+x*.219f+y*sign*.329f;
            var spine=mid+x*.191f+y*sign*.064f;
            Limb(fork,mid,.024f,.086f,leaf);
            Limb(mid,spine,.086f,.098f,leaf);
            Limb(spine,spine+x*.261f-y*sign*.137f,.098f,.004f,leaf);
            Limb(fork+x*.054f,mid,.037f,.019f,bark);
            Limb(fork,mid+x*.335f-y*sign*.027f,.033f,.006f,wrapping);
        }
        Limb(fork,fork+x*.206f,.044f,.086f,wrapping);
        branch.AddChild(new MeshInstance3D{Name="Amber",RotationDegrees=new(0,0,90),Mesh=new SphereMesh{Radius=.119f,Height=.355f,RadialSegments=12,Rings=6},
            MaterialOverride=honey,Position=fork+x*.293f});
    }
}
