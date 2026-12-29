using Godot;
namespace ScrollsAndSlots;

public sealed partial class Media
{
    // In these three rigs batch 25 is an opaque black ball animated separately
    // from the spirit. Leave the other 23 smaller passes on their own tracks.
    static void DressRestlessSpirit(string key,Node3D root)
    {
        if(key is not ("146" or "10701" or "10771"))return;
        foreach(var part in root.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
            using var mesh=part.Mesh;
            if(mesh is not ArrayMesh shape||shape.GetSurfaceCount()!=1)continue;
            using var original=shape.SurfaceGetMaterial(0);
            if(original==null)continue;
            if(original.ResourceName.Contains("_b025_")&&shape.SurfaceGetArrayLen(0)==142){
                part.Layers=0;
                part.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
            }
            if(!original.ResourceName.Contains("_b001_")||shape.SurfaceGetArrayLen(0)!=646)continue;
            var active=part.GetActiveMaterial(0);
            if(active is not BaseMaterial3D skin||skin.AlbedoTexture is not {} dye)continue;
            using var shader=GD.Load<Shader>("res://shaders/spirit_body.gdshader");
            using var robe=new ShaderMaterial{Shader=shader};
            using var name=new StringName("silk");
            using Variant image=dye;
            robe.SetShaderParameter(name,image);
            part.SetSurfaceOverrideMaterial(0,robe);
        }
    }
}
