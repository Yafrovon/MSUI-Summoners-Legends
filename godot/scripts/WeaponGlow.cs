using Godot;
using War;
namespace ScrollsAndSlots;

public partial class Valley
{
    readonly Dictionary<int,Node3D> weapons=[];
    readonly List<MeshInstance3D> sweep=[];
    readonly Queue<(Vector3 basePoint,Vector3 tip)> samples=new();
    MeshInstance3D? ribbon;
    readonly ImmediateMesh strip=new();
    Color edge;
    OmniLight3D? weaponLight;
    Node3D? hand;
    float untilHit;
    public bool Infused=>sweep.Count!=0;
    void Infuse(Fighter caster,float contact)
    {
        Discharge();
        if(!weapons.TryGetValue(caster.Id,out hand))return;
        Color color=new(new[]{"ff491b","54f7ff","49ef65","ffbf38","b445ff"}[(int)caster.School]);
        var shader=GD.Load<Shader>("res://shaders/infuse.gdshader");
        ShaderMaterial Tint(float alpha){
            var mat=new ShaderMaterial{Shader=shader};
            mat.SetShaderParameter("element",color);
            mat.SetShaderParameter("strength",alpha);
            return mat;
        }
        var shell=Tint(1);
        edge=color;
        foreach(var blade in hand.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
            if(!blade.IsVisibleInTree())continue;
            blade.MaterialOverlay=shell;
            sweep.Add(blade);
        }
        ribbon=new MeshInstance3D{Mesh=strip,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            MaterialOverride=new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency=BaseMaterial3D.TransparencyEnum.Alpha,BlendMode=BaseMaterial3D.BlendModeEnum.Add,
            CullMode=BaseMaterial3D.CullModeEnum.Disabled,VertexColorUseAsAlbedo=true}};
        AddChild(ribbon);
        weaponLight=new OmniLight3D{LightColor=color,LightEnergy=2.2f,OmniRange=2.15f};
        hand.AddChild(weaponLight);
        untilHit=contact;
    }
    void UpdateSweep(float delta){
        if(hand==null)return;
        untilHit-=delta;
        if(untilHit<=0){Discharge();return;}
        if(!Infused)return;
        var blade=sweep[0];
        var box=blade.GetAabb();
        var span=box.GetLongestAxis()*box.GetLongestAxisSize()*.5f;
        Vector3 a=blade.GlobalTransform*(box.GetCenter()+span),b=blade.GlobalTransform*(box.GetCenter()-span);
        Vector3 tip=a.DistanceSquaredTo(hand.GlobalPosition)>b.DistanceSquaredTo(hand.GlobalPosition)?a:b;
        samples.Enqueue((hand.GlobalPosition.Lerp(tip,.34f),tip));
        if(samples.Count>Math.Clamp((int)(.105f/delta),3,12))samples.Dequeue();
        strip.ClearSurfaces();
        if(samples.Count<2)return;
        strip.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip);
        int i=0;
        foreach(var (root,end) in samples){
            float k=(float)i++/(samples.Count-1);
            strip.SurfaceSetColor(new(edge,0));strip.SurfaceAddVertex(root);
            strip.SurfaceSetColor(new(edge.Lerp(Colors.White,.3f*k),k*.96f));strip.SurfaceAddVertex(end);
        }
        strip.SurfaceEnd();
    }
    public void Discharge(){
        foreach(var blade in sweep)blade.MaterialOverlay=null;
        strip.ClearSurfaces();ribbon?.QueueFree();ribbon=null;
        sweep.Clear();samples.Clear();
        weaponLight?.QueueFree();weaponLight=null;hand=null;
    }
}
