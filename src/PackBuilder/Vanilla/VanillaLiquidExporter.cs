using System.Numerics;
using System.Text.Json.Nodes;
using ScrollsAndSlots.WowFormats;
namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>Export authored MCLQ/MLIQ cells, retaining masks, heights and substance. No synthetic sea plane.</summary>
public static class VanillaLiquidExporter
{
    private static float F(JsonNode? n) => n is null ? 0 : n is JsonValue value && value.TryGetValue<float>(out float number) ? number : float.Parse(n.ToJsonString(), System.Globalization.CultureInfo.InvariantCulture);
    private static Vector3 V(JsonNode? n) => new(F(n?[0]), F(n?[1]), F(n?[2]));
    public static JsonArray Build(MpqMount mount, JsonObject region, Func<string,string?> modelPath)
    {
        Vector3 origin = V(region["origin"]); var bounds = region["bounds"]!;
        float minX=F(bounds["minX"]), maxX=F(bounds["maxX"]), minZ=F(bounds["minZ"]), maxZ=F(bounds["maxZ"]);
        var result = new JsonArray();
        void Quad(JsonArray cells, int type, Vector3[] points, float[] depths)
        {
            if (points.Any(p=>!float.IsFinite(p.X)||!float.IsFinite(p.Y)||!float.IsFinite(p.Z))) return;
            if (points.Max(p=>p.X)<minX || points.Min(p=>p.X)>maxX || points.Max(p=>p.Z)<minZ || points.Min(p=>p.Z)>maxZ) return;
            var cell=new JsonArray(type);
            for(int k=0;k<4;k++) foreach(float f in new[]{points[k].X,points[k].Y,points[k].Z,Math.Clamp(depths[k],0,200)}) cell.Add(Math.Round(f,4));
            cells.Add(cell);
        }
        string map=region["map"]!.GetValue<string>();
        if (region["interior"]?.GetValue<bool>() != true)
        for(int row=Math.Clamp((int)((minZ+origin.Z)/WorldPlacement.TileSize),0,63);row<=Math.Clamp((int)((maxZ+origin.Z)/WorldPlacement.TileSize),0,63);row++)
        for(int col=Math.Clamp((int)((minX+origin.X)/WorldPlacement.TileSize),0,63);col<=Math.Clamp((int)((maxX+origin.X)/WorldPlacement.TileSize),0,63);col++)
        {
            AdtTile? tile=AdtReader.Read(mount,map,col,row); if(tile is null) continue;
            foreach(var chunk in tile.Chunks)
            foreach(var layer in chunk.Liquid ?? [])
            {
                if(layer.VertexHeights.Length<81 || layer.TileRender.Length<64) continue;
                var cells=new JsonArray();
                for(int r=0;r<8;r++) for(int c=0;c<8;c++)
                {
                    if(!layer.TileRender[r*8+c]) continue;
                    int[] xs=[c,c+1,c+1,c], zs=[r,r,r+1,r+1]; var points=new Vector3[4];var depths=new float[4];
                    for(int k=0;k<4;k++)
                    {
                        float h=layer.VertexHeights[zs[k]*9+xs[k]];
                        points[k]=new Vector3(col*WorldPlacement.TileSize+(chunk.IndexX*8+xs[k])*WorldPlacement.CellSize,h,row*WorldPlacement.TileSize+(chunk.IndexY*8+zs[k])*WorldPlacement.CellSize)-origin;
                        depths[k]=h-chunk.WorldHeightAt(xs[k],zs[k]);
                    }
                    Quad(cells,layer.LiquidType,points,depths);
                }
                if(cells.Count>0) result.Add(new JsonObject{["source"]="MCLQ",["cells"]=cells});
            }
        }
        var models=new Dictionary<string,WmoModel?>();
        foreach(JsonObject placement in (region["placements"] as JsonArray ?? []).OfType<JsonObject>().Where(p=>p["kind"]?.GetValue<string>()=="wmo"))
        {
            string? path=modelPath(placement["assetId"]!.GetValue<string>()); if(path is null) continue;
            if(!models.TryGetValue(path,out var model)) models[path]=model=WmoModel.Read(mount,path);
            if(model is null) continue;
            var q=placement["rotation"]!; var rotation=new Quaternion(F(q[0]),F(q[1]),F(q[2]),F(q[3]));
            Matrix4x4 transform=WorldPlacement.WmoBasis*Matrix4x4.CreateScale(V(placement["scale"]))*Matrix4x4.CreateFromQuaternion(Quaternion.Normalize(rotation))*Matrix4x4.CreateTranslation(V(placement["position"]));
            foreach(var group in model.Groups)
            {
                if(group?.Liquid is not {} liquid) continue; var cells=new JsonArray();
                for(int r=0;r<liquid.YTiles;r++) for(int c=0;c<liquid.XTiles;c++)
                {
                    if(liquid.IsHidden(c,r)) continue;
                    int type=liquid.BasicType(c,r) switch {1=>1,2=>6,3=>3,_=>4};
                    int[] xs=[c,c+1,c+1,c],zs=[r,r,r+1,r+1]; var points=new Vector3[4];
                    for(int k=0;k<4;k++) points[k]=Vector3.Transform(new Vector3(liquid.CornerX+xs[k]*WmoLiquid.TileUnit,liquid.CornerY+zs[k]*WmoLiquid.TileUnit,liquid.HeightAt(xs[k],zs[k])),transform);
                    Quad(cells,type,points,[3,3,3,3]);
                }
                if(cells.Count>0) result.Add(new JsonObject{["source"]="MLIQ",["cells"]=cells});
            }
        }
        return result;
    }
}
