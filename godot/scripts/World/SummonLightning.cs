using Godot;

namespace ScrollsAndSlots.M0.World;

/// <summary>Short, layered lightning strikes around the reveal; independent of summon RNG.</summary>
public partial class SummonLightning : Node3D
{
    private double _time;
    private int _step=-1;
    private readonly ImmediateMesh _mesh=new();
    private readonly StandardMaterial3D _material=new() { ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
        Transparency=BaseMaterial3D.TransparencyEnum.Alpha, BlendMode=BaseMaterial3D.BlendModeEnum.Add,
        CullMode=BaseMaterial3D.CullModeEnum.Disabled, VertexColorUseAsAlbedo=true, AlbedoColor=Colors.White, EmissionEnabled=true,
        Emission=new Color("#93caff"), EmissionEnergyMultiplier=3 };
    private OmniLight3D _light=null!;
    public override void _Ready()
    {
        AddChild(new MeshInstance3D { Mesh=_mesh, MaterialOverride=_material });
        _light=new OmniLight3D { Position=Vector3.Up*2,OmniRange=11,LightColor=new Color("#c1dcff"),LightEnergy=3 };AddChild(_light);
    }
    public override void _Process(double delta)
    {
        _time+=delta;if(_time>1.15){QueueFree();return;}
        int step=(int)(_time*18);if(step==_step)return;_step=step;
        float energy=(1-(float)_time/1.15f)*(step%3==0?1:.55f);
        _light.LightEnergy=energy*4;_material.AlbedoColor=new Color(1,1,1,energy);
        _mesh.ClearSurfaces();_mesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);
        var camera=GetViewport().GetCamera3D(); Vector3 right=camera?.GlobalBasis.X??Vector3.Right;
        for(int bolt=0;bolt<5;bolt++)
        {
            float a=bolt*Mathf.Tau/5+.25f;Vector3 end=new(Mathf.Cos(a)*2.1f,.2f,Mathf.Sin(a)*2.1f);
            Vector3 previous=end+Vector3.Up*6;
            for(int segment=1;segment<=9;segment++)
            {
                float t=segment/9f;
                float noise = Mathf.PosMod(Mathf.Sin(segment * 12.9898f + bolt * 78.233f + step * 37.719f) * 43758.5453f, 1) * 2 - 1;
                Vector3 next=end+Vector3.Up*(6*(1-t))+right*(noise*.55f*(1-t));
                Bolt(previous,next,right);
                if (segment is 3 or 6)
                {
                    Vector3 fork = next + right * (noise >= 0 ? .7f : -.7f) + Vector3.Down * .65f;
                    Bolt(next, fork, right * .55f);
                    Bolt(fork, fork + Vector3.Down * .55f + right * noise * .35f, right * .3f);
                }
                previous=next;
            }
        }
        _mesh.SurfaceEnd();
    }
    private void Bolt(Vector3 a, Vector3 b, Vector3 right)
    {
        Strip(a, b, right * .13f, new Color(.18f,.5f,1,.18f));
        Strip(a, b, right * .038f, new Color(.8f,.94f,1,1));
    }
    private void Strip(Vector3 a,Vector3 b,Vector3 width, Color color)
    {
        _mesh.SurfaceSetColor(color);
        foreach(Vector3 p in new[]{a-width,a+width,b+width,a-width,b+width,b-width})_mesh.SurfaceAddVertex(p);
    }
}
