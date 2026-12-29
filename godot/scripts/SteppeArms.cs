using Godot;
namespace ScrollsAndSlots;

public partial class Valley
{
    // The three skirmisher bodies have a main-hand socket but only one
    // has a packaged weapon. Give the preview party a consistent polearm.
    public void SteppeSpear(int id)
    {
        var body=Figures[id].GetChild<Node3D>(0);
        if(weapons.TryGetValue(id,out var dagger))dagger.Visible=false;
        if(body.FindChild("Attachment_1",true,false) is not Node3D anchor)
            throw new InvalidDataException("Skirmisher lacks a hand socket");
        var weapon=new Node3D{Name="Reed lance"};
        anchor.AddChild(weapon);
        weapons[id]=weapon;
        var wood=new StandardMaterial3D{AlbedoColor=new Color("794624"),Roughness=.9f};
        var bronze=new StandardMaterial3D{AlbedoColor=new Color("efb64e"),Metallic=.32f,Roughness=.47f};
        var steel=new StandardMaterial3D{AlbedoColor=new Color("b1d9ee"),Metallic=.27f,Roughness=.31f};
        var cord=new StandardMaterial3D{AlbedoColor=new Color("c72f23"),Roughness=.87f};
        void Lathe(string name,float from,float to,float bottom,float top,Material finish,bool edge=false)
        {
            var mesh=new CylinderMesh{Height=to-from,TopRadius=top,BottomRadius=bottom,RadialSegments=edge?4:9,Rings=0};
            var piece=new MeshInstance3D{Name=name,Mesh=mesh,MaterialOverride=finish,
                Position=Vector3.Right*((from+to)*.5f),RotationDegrees=new(0,0,-90)};
            if(edge)piece.Scale=new(1,1,.367f);
            weapon.AddChild(piece);
        }
        Lathe("Ash",-1.172f,1.681f,.069f,.061f,wood);
        Lathe("Heel",-1.303f,-1.127f,.046f,.099f,bronze);
        Lathe("Binding",1.253f,1.537f,.113f,.103f,cord);
        Lathe("Collar",1.521f,1.719f,.136f,.084f,bronze);
        Lathe("Shoulder",1.688f,1.902f,.075f,.235f,steel,true);
        Lathe("Point",1.902f,2.549f,.235f,.001f,steel,true);
        Lathe("Spine",1.656f,2.485f,.061f,.006f,bronze);
    }
}
