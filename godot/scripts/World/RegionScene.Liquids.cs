using Godot;
using System.Text.Json.Nodes;
namespace ScrollsAndSlots.M0.World;
public partial class RegionScene
{
    public Node3D Liquids { get; private set; } = null!;
    public int LiquidCells { get; private set; }
    private void LoadLiquids(JsonArray layers, JsonObject textures)
    {
        Liquids = new Node3D { Name = "Liquids" }; AddChild(Liquids);
        var shader=GD.Load<Shader>("res://shaders/world_liquid.gdshader");
        var materials=new Dictionary<int,ShaderMaterial>();
        foreach(JsonObject layer in layers.OfType<JsonObject>())
        foreach(var group in layer["cells"]!.AsArray().OfType<JsonArray>().GroupBy(c=>c[0]!.GetValue<int>()))
        {
            var vertices=new List<Vector3>();var depths=new List<Vector2>();var indices=new List<int>();
            foreach(JsonArray cell in group)
            {
                int start=vertices.Count;
                for(int i=0;i<4;i++) {int k=1+i*4;vertices.Add(new Vector3(ReadFloat(cell[k]),ReadFloat(cell[k+1]),ReadFloat(cell[k+2])));depths.Add(new Vector2(ReadFloat(cell[k+3]),0));}
                // Godot front faces are clockwise when viewed from above.
                indices.AddRange(new[]{start,start+1,start+2,start,start+2,start+3}); LiquidCells++;
            }
            var arrays=new Godot.Collections.Array();arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex]=vertices.ToArray(); arrays[(int)Mesh.ArrayType.TexUV]=depths.ToArray();arrays[(int)Mesh.ArrayType.Index]=indices.ToArray();
            var mesh=new ArrayMesh();mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
            if(!materials.TryGetValue(group.Key,out var material))
            {
                material=new ShaderMaterial{Shader=shader};material.SetShaderParameter("liquid_type",group.Key);
                if(textures[group.Key.ToString()] is JsonObject texture)
                {
                    material.SetShaderParameter("liquid_atlas",Pack!.LoadTexture(texture["assetId"]!.GetValue<string>(),false));
                    material.SetShaderParameter("frame_count",texture["frames"]!.GetValue<int>());
                    material.SetShaderParameter("atlas_grid",new Vector2(ReadFloat(texture["columns"]),ReadFloat(texture["rows"])));
                }
                material.SetShaderParameter("region_origin",new Vector2(Origin.X,Origin.Z));materials[group.Key]=material;
            }
            Liquids.AddChild(new MeshInstance3D{Name=layer["source"]!.GetValue<string>()+"_"+Liquids.GetChildCount(),Mesh=mesh,MaterialOverride=material,ExtraCullMargin=.5f,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        }
    }
}
