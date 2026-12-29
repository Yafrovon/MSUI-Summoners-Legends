using System.Text.Json;
using Godot;
namespace ScrollsAndSlots;

public partial class Valley
{
    sealed record Tile(string key,float x,float z,string alpha,Dictionary<string,string[]> layers);
    sealed record PlacementData(string key,string name,float[] pos,float[] rot,float[] scale,bool building);
    sealed record District(Tile[] land,PlacementData[] props,float? water,float[][] sites);
    // Assign the saved service slots to local clearings. These are indices into
    // the district's walkable sites, never transforms for the native buildings.
    static readonly int[][] SiteOrder=[
        [0,1,2,3,4],[2,3,0,4,1],[1,2,3,0,4],[1,4,0,2,3],
        [2,0,4,3,1],[0,3,1,4,2],[1,2,4,3,0],[0,4,2,1,3],
        [2,1,4,0,3],[1,3,2,4,0],[0,2,3,1,4],[2,4,1,3,0]
    ];
    const int Samples=193,Middle=96;
    readonly float[] height=new float[Samples*Samples];
    readonly float[] skyline=new float[Samples*Samples];
    readonly byte[] obstacles=new byte[Samples*Samples];
    Vector3[] accents=[];
    Node3D? districtRoot;
    // Editing a service only rebuilds the interactive layer. The original town
    // has hundreds of static objects, all still valid for the next layout.
    public void TransferDistrict(Valley next,int home){
        if(districtRoot==null||home!=village)return;
        districtRoot.Reparent(next,false);
        next.districtRoot=districtRoot;
        next.Lots=Lots;next.accents=accents;
        height.CopyTo(next.height,0);obstacles.CopyTo(next.obstacles,0);
        skyline.CopyTo(next.skyline,0);
        next.borders.AddRange(borders);
        districtRoot=null;
    }
    static int Index(float x,float z)=>Math.Clamp(Mathf.RoundToInt(z*2)+Middle,0,Samples-1)*Samples+Math.Clamp(Mathf.RoundToInt(x*2)+Middle,0,Samples-1);
    float Ground(float x,float z){
        float u=Math.Clamp(x*2+Middle,0,Samples-1.001f),v=Math.Clamp(z*2+Middle,0,Samples-1.001f);
        int i=(int)v*Samples+(int)u;
        return Mathf.Lerp(Mathf.Lerp(height[i],height[i+1],u%1),Mathf.Lerp(height[i+Samples],height[i+Samples+1],u%1),v%1);
    }
    Vector3 OnMap(float x,float z)=>new(x,Ground(x,z),z);
    float LensFloor(Vector3 position){
        float limit=Ground(position.X,position.Z);
        for(int i=-8;i<=8;i++)for(int j=-8;j<=8;j++){
            float top=skyline[Index(position.X+i*.5f,position.Z+j*.5f)];
            limit=Math.Max(limit,top-.4f*(i*i+j*j));
        }
        return limit+2;
    }
    public void CheckPan(){
        var saved=CurrentView;
        foreach(float distance in new[]{.54f,1f,1.8f})
        foreach(float turn in new[]{-.64f,0,.64f})
        for(int x=-2;x<=2;x++)for(int z=-2;z<=2;z++){
            RestoreView(new(x*17,z*13.5f,distance,turn));
            if(!eye.IsFinite()||!look.IsFinite()||look.Y< -100||eye.Y<skyline[Index(eye.X,eye.Z)]+1)
                throw new InvalidDataException($"Camera intersects map {village} {CurrentView}");
        }
        RestoreView(saved);
    }
    bool Passable(Vector3 p){
        int i=Index(p.X,p.Z);
        for(int z=-2;z<=2;z++)for(int x=-2;x<=2;x++){
            int j=i+x+Samples*z;
            if(obstacles[j]!=0||Mathf.Abs(height[j]-p.Y)>.82f)return false;
        }
        return true;
    }
    void LoadDistrict(int home){
        if(districtRoot!=null)return;
        var district=ReadPlace("home-"+home,home==9);
        var sites=district.sites.Select(s=>OnMap(s[0],s[1])).ToArray();
        Lots=[..SiteOrder[home].Select(i=>sites[i]),..sites[5..War.Profile.SiteCount]];
        accents=sites[War.Profile.SiteCount..];
    }
    District ReadPlace(string keyName,bool blue){
        districtRoot=new Node3D();AddChild(districtRoot);
        string file=media.FileName(keyName);
        var district=JsonSerializer.Deserialize<District>(File.ReadAllBytes(file+".json"))!;
        using(var input=File.OpenRead(file+".grid")){
            input.ReadExactly(System.Runtime.InteropServices.MemoryMarshal.AsBytes(height.AsSpan()));
            input.ReadExactly(obstacles);
            input.ReadExactly(System.Runtime.InteropServices.MemoryMarshal.AsBytes(skyline.AsSpan()));
        }
        float origin=height[Index(0,0)];
        for(int i=0;i<height.Length;i++){height[i]-=origin;skyline[i]-=origin;}
        var shader=GD.Load<Shader>("res://shaders/camp_terrain.gdshader");
        foreach(var tile in district.land){
            var baseMap=media.Model(tile.key);
            districtRoot.AddChild(baseMap);
            baseMap.Position=new(tile.x,-origin,tile.z);
            var surfaces=new Dictionary<string,ShaderMaterial>();
            foreach(var (key,names) in tile.layers){
                var mat=new ShaderMaterial{Shader=shader};
                BindTexture(mat,"alpha_atlas",media.Texture(tile.alpha)!);
                mat.SetShaderParameter("layer_count",names.Length);
                for(int k=0;k<names.Length;k++)BindTexture(mat,"layer"+k,media.Texture(names[k])!);
                surfaces[key]=mat;
            }
            foreach(var part in baseMap.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
                part.MaterialOverride=surfaces[part.GetActiveMaterial(0).ResourceName];
                part.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
            }
        }
        if(district.water is float sea){
            var water=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/shore.gdshader")};
            BindTexture(water,"noise_map",media.Texture("ElwynnCobbleStoneBase")!);
            water.SetShaderParameter("deep",new Color(blue?"193658":"18517a"));
            water.SetShaderParameter("shallow",new Color(blue?"427490":"4698b5"));
            districtRoot.AddChild(new MeshInstance3D{Mesh=new PlaneMesh{Size=new(250,250)},Position=Up*(sea-origin),
                MaterialOverride=water,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        }
        foreach(var item in district.props.OrderBy(p=>p.key,StringComparer.Ordinal)){
            if(!item.building&&OffStage(item.pos))continue;
            var obj=media.Model(item.key);
            var r=item.rot;var s=item.scale;var p=item.pos;
            obj.Transform=new(new Basis(new Quaternion(r[0],r[1],r[2],r[3]).Normalized()).Scaled(new(s[0],s[1],s[2])),new(p[0],p[1]-origin,p[2]));
            districtRoot.AddChild(obj);
            if(storyAngle.HasValue)continue;
            var box=Bounds(obj);
            // WMOs cover holes in the terrain, including the tunnel at Booty Bay.
            // A single bounds test on the root would remove the entire town.
            if(!item.building&&box.End.Y>2.5f&&box.Size.Y>3&&box.Grow(36).HasPoint(Vector3.Zero))
                borders.Add((obj,box));
        }
        return district;
    }
}
