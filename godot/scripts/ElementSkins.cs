using System.Text.Json;
using Godot;
using War;
namespace ScrollsAndSlots;

// Shifts a unit's model toward its element. Each prepared texture is recoloured once on the CPU
// for each element that asks for it and shared by every unit of that model and element.
// A unit gets surface override materials, so the shared prototype materials are never changed.
//
// The recolour, tuned on contact sheets in _work/review/disposable/routine-skins-*.jpg:
// - Every hue is pulled to the element's hue. Colours a quarter turn away keep a small offset,
//   so a many-coloured creature stays many-coloured inside the element's family of hues.
// - Greys take a part tint. Near-white and near-black pixels hold.
// - Player-style rigs keep the face rectangle of the body atlas, their hair, and any colour
//   the face shares with the rest of the body, which is their skin.
public static class ElementSkins
{
    public static bool Enabled=true;
    // Models that keep their prepared colours for every element.
    public static readonly HashSet<string> Exempt=[];
    // Player-style rigs whose clothes are too close to their skin colour to tell apart.
    // Only the face is held on these, so bare hands take the element like gloves.
    static readonly HashSet<string> FaceOnly=["10232"];
    // Turn off if recoloured units look softer at a distance than the prepared textures did.
    public static bool Mipmaps=true;
    public static int Bakes {get;private set;}

    // Hue: target in degrees. Spread: degrees of offset kept by a colour a quarter turn away.
    // Scale and Gain: saturation multiplier, and extra for dull colours. Lift: lightness added to mid tones.
    // Dim: lightness multiplier below the highlights. Tint: saturation given to greys.
    // Far: saturation kept by browns and oranges sent far round the wheel.
    readonly record struct Tone(float Hue,float Spread,float Scale,float Gain,float Lift,float Dim,float Tint,float Far);
    static readonly Tone[] Tones=[
        new(8,24,1,.6f,0,1,.55f,1),          // Fire: red, dull browns pushed to ember
        new(212,22,.92f,.45f,0,1,.5f,.72f),  // Water: blue
        new(112,24,.8f,.4f,0,1,.42f,.62f),   // Wind: green, held back so fur does not turn neon
        new(40,16,.9f,.1f,.17f,1,.5f,1),     // Light: gold, mid tones lifted toward ivory
        new(272,22,.84f,.35f,0,.78f,.42f,.7f)// Dark: violet, darkened below the highlights
    ];

    readonly record struct Skin(float Hue,float Chroma,float Light);
    sealed class Source
    {
        public int W,H;
        public byte[] Rgba=[];
        public bool Opaque;
    }
    sealed class Plan
    {
        public string Path="";
        public Dictionary<string,int> Lookup=[];
        public bool Rig;
        public int Body=-1;
        public Skin? Skin;
        public float Chromatic;
    }
    static readonly Dictionary<string,Plan?> plans=[];
    static readonly Dictionary<(string Key,int Image,int Element),ImageTexture?> textures=[];
    static readonly Dictionary<(string Key,string Name,int Element),Material?> materials=[];
    // The decoded textures of the model read last. A unit asks for all of its textures in a row.
    static readonly List<Resource> retired=[];
    static string? heldKey;
    static Source?[]? held;

    // path is the prepared GLB the unit was copied from. modelKey is its name without the extension.
    public static void Apply(Node3D? unit,string path,string modelKey,School? element,bool boss=false)
    {
        if(!Enabled||unit==null||boss||element is not {} school)return;
        int e=(int)school;
        if(e<0||e>=Tones.Length||Exempt.Contains(modelKey))return;
        if(Planned(path,modelKey) is not {} plan)return;
        foreach(var mesh in Meshes(unit)){
            // Each read below makes a managed handle on the shared model's mesh, material or texture. Let go of
            // each at once: a handle still waiting for the collector at shutdown is reported as a leaked texture.
            using var shape=mesh.Mesh;
            if(shape==null)continue;
            for(int i=0;i<shape.GetSurfaceCount();i++){
                // Always start from the prototype's material, never from an earlier override.
                using var material=shape.SurfaceGetMaterial(i);
                if(material is not BaseMaterial3D source)continue;
                if(Dressed(plan,modelKey,source,e) is {} dressed)mesh.SetSurfaceOverrideMaterial(i,dressed);
            }
        }
    }
    // Call when the prepared model is evicted, so its variants go with it. Living units keep theirs.
    public static void Evict(string modelKey)
    {
        plans.Remove(modelKey);
        // Living units may still wear these, so they are only retired here and freed with the rest at Release.
        foreach(var id in textures.Keys.Where(id=>id.Key==modelKey).ToArray()){if(textures[id] is {} t)retired.Add(t);textures.Remove(id);}
        foreach(var id in materials.Keys.Where(id=>id.Key==modelKey).ToArray()){if(materials[id] is {} m)retired.Add(m);materials.Remove(id);}
        if(heldKey==modelKey){heldKey=null;held=null;}
    }
    public static void Release()
    {
        // Called once the scene is gone: free the baked copies while the renderer is alive, or it reports them leaked at exit.
        foreach(var made in materials.Values)made?.Dispose();
        foreach(var made in textures.Values)made?.Dispose();
        foreach(var old in retired)if(GodotObject.IsInstanceValid(old))old.Dispose();
        retired.Clear();
        plans.Clear();textures.Clear();materials.Clear();heldKey=null;held=null;
    }

    static IEnumerable<MeshInstance3D> Meshes(Node3D unit)
    {
        if(unit is MeshInstance3D self)yield return self;
        foreach(var node in unit.FindChildren("*","MeshInstance3D",true,false))
            if(node is MeshInstance3D mesh)yield return mesh;
    }
    static Material? Dressed(Plan plan,string key,BaseMaterial3D source,int e)
    {
        string name=source.ResourceName;
        if(string.IsNullOrEmpty(name)||name.StartsWith("unbound_",StringComparison.Ordinal))return null;
        var id=(key,name,e);
        if(materials.TryGetValue(id,out var done))return done;
        Material? made=null;
        // Multiply passes are left alone: white means no change there. Hair on a rig is not the body atlas.
        using var albedo=source.AlbedoTexture;
        if(albedo!=null&&source.BlendMode!=BaseMaterial3D.BlendModeEnum.Mul&&
            plan.Lookup.TryGetValue(name,out int image)&&(!plan.Rig||image==plan.Body)&&Baked(plan,key,image,e) is {} texture){
            var copy=(BaseMaterial3D)source.Duplicate();
            copy.AlbedoTexture=texture;
            made=copy;
        }
        materials[id]=made;
        return made;
    }
    static ImageTexture? Baked(Plan plan,string key,int image,int e)
    {
        var id=(key,image,e);
        if(textures.TryGetValue(id,out var done))return done;
        ImageTexture? made=null;
        if(Pixels(plan,key) is {} sources&&image>=0&&image<sources.Length&&sources[image] is {} src){
            var data=Recolour(plan,src,plan.Rig&&image==plan.Body,Tones[e]);
            using var picture=Image.CreateFromData(src.W,src.H,false,Image.Format.Rgba8,data);
            if(Mipmaps)picture.GenerateMipmaps();
            made=ImageTexture.CreateFromImage(picture);
            Bakes++;
        }
        textures[id]=made;
        return made;
    }
    static Source?[]? Pixels(Plan plan,string key)
    {
        if(heldKey==key&&held!=null)return held;
        var sources=Read(plan.Path,out _,out _);
        if(sources==null)return null;
        heldKey=key;held=sources;
        return sources;
    }
    static Plan? Planned(string path,string key)
    {
        if(plans.TryGetValue(key,out var known))return known;
        Plan? plan=null;
        try{
            if(Read(path,out var material,out bool rig) is {} sources&&material.Count>0){
                plan=new Plan{Path=path,Lookup=material,Rig=rig};
                heldKey=key;held=sources;
                Study(plan,sources,key);
            }
        }catch(Exception error){
            GD.PushWarning($"Element skin skipped for {key}: {error.Message}");
            plan=null;
        }
        plans[key]=plan;
        return plan;
    }
    static void Study(Plan plan,Source?[] sources,string key)
    {
        if(plan.Rig){
            long best=-1;
            for(int i=0;i<sources.Length;i++){
                if(sources[i] is not {} src)continue;
                long rank=(long)src.W*src.H*2+(src.Opaque?1:0);
                if(rank>best){best=rank;plan.Body=i;}
            }
            if(plan.Body<0)plan.Rig=false;
        }
        float chroma=0,count=0;
        for(int i=0;i<sources.Length;i++){
            if(sources[i] is not {} src||plan.Rig&&i!=plan.Body)continue;
            Hsl(src,out var h,out var s,out var l);
            float[]? guard=null;
            if(plan.Rig){
                if(!FaceOnly.Contains(key))plan.Skin=FindSkin(src,h,s,l);
                guard=Protect(src,h,s,l,plan.Skin);
                if(plan.Skin is {} skin){
                    // A rig painted one colour all over, with no human skin, is treated as a creature.
                    int top=(int)(src.H*.625f),half=src.W/2;
                    float total=0,open=0;
                    for(int y=0;y<src.H;y++)for(int x=0;x<src.W;x++){
                        if(y>=top&&x<half)continue;
                        int n=y*src.W+x;
                        float c=s[n]*(1-MathF.Abs(2*l[n]-1))*Step(.10f,.24f,s[n]);
                        total+=c;open+=c*(1-guard[n]);
                    }
                    bool human=MathF.Abs(Wrap(skin.Hue-25))<18;
                    if(open/MathF.Max(1e-6f,total)<.2f&&!human){
                        plan.Rig=false;plan.Skin=null;plan.Body=-1;
                        // Start again as a creature, over every texture.
                        Study(plan,sources,key);
                        return;
                    }
                }
            }
            for(int n=0;n<h.Length;n++){
                if(src.Rgba[n*4+3]<=76)continue;
                float open=(guard==null?1:1-guard[n])*Step(.06f,.2f,l[n]);
                chroma+=Step(.04f,.12f,s[n]*(1-MathF.Abs(2*l[n]-1)))*open;
                count+=open;
            }
        }
        plan.Chromatic=chroma/MathF.Max(1,count);
    }
    // Skin is the colour the face shares with the rest of the body. Hair is painted only on the face.
    static Skin? FindSkin(Source src,float[] h,float[] s,float[] l)
    {
        int w=src.W,top=(int)(src.H*.625f),half=w/2,faceArea=(src.H-top)*half;
        var face=new float[72];var rest=new float[72];
        int inFace=0,inRest=0;
        for(int y=0;y<src.H;y++)for(int x=0;x<w;x++){
            int n=y*w+x;
            if(s[n]<.12f||l[n]<.25f||l[n]>.92f||src.Rgba[n*4+3]<=76)continue;
            int bin=(int)(h[n]/5)%72;
            if(y>=top&&x<half){face[bin]++;inFace++;}else{rest[bin]++;inRest++;}
        }
        if(inFace<.15f*faceArea||inRest==0)return null;
        int peak=0;float most=0;
        for(int b=0;b<72;b++){
            float common=MathF.Min(Smooth(face,b)/inFace,Smooth(rest,b)/inRest);
            if(common>most){most=common;peak=b;}
        }
        if(most<.012f)return null;
        float hue=peak*5+2.5f;
        List<float> chroma=[],light=[];
        for(int y=top;y<src.H;y++)for(int x=0;x<half;x++){
            int n=y*w+x;
            if(s[n]<.12f||l[n]<.25f||l[n]>.92f||src.Rgba[n*4+3]<=76||MathF.Abs(Wrap(h[n]-hue))>=12)continue;
            chroma.Add(s[n]*(1-MathF.Abs(2*l[n]-1)));light.Add(l[n]);
        }
        if(chroma.Count<50)return null;
        chroma.Sort();light.Sort();
        return new Skin(hue,chroma[chroma.Count/2],light[light.Count/2]);
    }
    static float Smooth(float[] bins,int b)=>
        (bins[(b+70)%72]+2*bins[(b+71)%72]+3*bins[b]+2*bins[(b+1)%72]+bins[(b+2)%72])/9;
    // 1 holds a pixel as prepared. Only the body atlas of a player-style rig is guarded.
    static float[] Protect(Source src,float[] h,float[] s,float[] l,Skin? found)
    {
        int w=src.W,hgt=src.H,count=w*hgt;
        var guard=new float[count];
        if(found is {} skin){
            var like=new float[count];
            for(int n=0;n<count;n++){
                float d=MathF.Abs(Wrap(h[n]-skin.Hue)),chroma=s[n]*(1-MathF.Abs(2*l[n]-1));
                // Pale highlights drift in hue, so they get a wider tolerance.
                float pale=1-Step(.16f,.26f,chroma);
                like[n]=(1-Step(12+18*pale,22+23*pale,d))*(1-Step(skin.Chroma+.10f,skin.Chroma+.2f,chroma))*
                    Step(skin.Light-.26f,skin.Light-.12f,l[n]);
            }
            // Skin lies in patches. A lone skin-coloured pixel in cloth is not held; a hole inside skin is.
            var around=(float[])like.Clone();
            Box(around,new float[count],w,hgt,Math.Max(2,w/32));
            for(int n=0;n<count;n++)guard[n]=MathF.Max(like[n]*Step(.25f,.5f,around[n]),Step(.5f,.75f,around[n]));
        }
        int top=(int)(hgt*.625f),half=w/2;
        for(int y=top;y<hgt;y++)for(int x=0;x<half;x++)guard[y*w+x]=1;
        return guard;
    }
    static void Box(float[] a,float[] t,int w,int hgt,int r)
    {
        float k=1f/(2*r+1);
        for(int y=0;y<hgt;y++){
            int row=y*w;float sum=0;
            for(int i=-r;i<=r;i++)sum+=a[row+Math.Clamp(i,0,w-1)];
            for(int x=0;x<w;x++){
                t[row+x]=sum*k;
                sum+=a[row+Math.Min(w-1,x+r+1)]-a[row+Math.Max(0,x-r)];
            }
        }
        for(int x=0;x<w;x++){
            float sum=0;
            for(int i=-r;i<=r;i++)sum+=t[Math.Clamp(i,0,hgt-1)*w+x];
            for(int y=0;y<hgt;y++){
                a[y*w+x]=sum*k;
                sum+=t[Math.Min(hgt-1,y+r+1)*w+x]-t[Math.Max(0,y-r)*w+x];
            }
        }
    }
    static byte[] Recolour(Plan plan,Source src,bool body,Tone tone)
    {
        int count=src.W*src.H;
        var data=new byte[count*4];
        Hsl(src,out var h,out var s,out var l);
        float[]? guard=body?Protect(src,h,s,l,plan.Skin):null;
        // Greys take more of the element on a model that has little colour of its own.
        float low=plan.Rig?.2f:.22f,high=plan.Rig?.34f:.6f;
        float amount=low+(high-low)*(1-Step(.15f,.5f,plan.Chromatic));
        for(int n=0;n<count;n++){
            int at=n*4;
            data[at+3]=src.Rgba[at+3];
            float keep=guard==null?0:guard[n];
            if(keep>=.999f){
                data[at]=src.Rgba[at];data[at+1]=src.Rgba[at+1];data[at+2]=src.Rgba[at+2];
                continue;
            }
            float hue=h[n],sat=s[n],light=l[n];
            float coloured=Step(.04f,.12f,sat*(1-MathF.Abs(2*light-1)));
            float off=Wrap(hue-tone.Hue);
            float shaped=Math.Clamp((light+tone.Lift*Step(0,.5f,light)*(1-light)*1.6f)*(tone.Dim+(1-tone.Dim)*Step(.6f,.95f,light)),0f,1f);
            float warm=1-Step(22,40,MathF.Abs(Wrap(hue-32))),far=Step(40,100,MathF.Abs(off));
            float sat2=Math.Clamp(sat*(tone.Scale+tone.Gain*(1-sat))*(1-warm*far*(1-tone.Far)),0f,1f);
            Rgb(tone.Hue+tone.Spread*MathF.Sin(off*MathF.PI/180),sat2,shaped,out float nr,out float ng,out float nb);
            float window=Step(.05f,.2f,light)*(1-Step(.72f,.9f,light));
            float tintSat=tone.Tint*(1-.5f*Step(.5f,.85f,light));
            Rgb(tone.Hue,MathF.Max(sat,tintSat),shaped,out float tr,out float tg,out float tb);
            float asColour=(1-keep)*coloured,asGrey=(1-keep)*(1-coloured)*amount*window,asIs=1-asColour-asGrey;
            data[at]=Pack(src.Rgba[at]/255f*asIs+nr*asColour+tr*asGrey);
            data[at+1]=Pack(src.Rgba[at+1]/255f*asIs+ng*asColour+tg*asGrey);
            data[at+2]=Pack(src.Rgba[at+2]/255f*asIs+nb*asColour+tb*asGrey);
        }
        return data;
    }
    static byte Pack(float value)=>(byte)Math.Clamp((int)MathF.Round(value*255),0,255);
    static float Step(float a,float b,float x)
    {
        float t=Math.Clamp((x-a)/(b-a),0f,1f);
        return t*t*(3-2*t);
    }
    static float Wrap(float degrees)=>((degrees+180)%360+360)%360-180;
    static void Hsl(Source src,out float[] h,out float[] s,out float[] l)
    {
        int count=src.W*src.H;
        h=new float[count];s=new float[count];l=new float[count];
        for(int n=0;n<count;n++){
            float r=src.Rgba[n*4]/255f,g=src.Rgba[n*4+1]/255f,b=src.Rgba[n*4+2]/255f;
            float max=MathF.Max(r,MathF.Max(g,b)),min=MathF.Min(r,MathF.Min(g,b)),d=max-min;
            float light=(max+min)/2;
            l[n]=light;
            if(d<1e-6f)continue;
            s[n]=Math.Clamp(d/MathF.Max(1e-6f,1-MathF.Abs(2*light-1)),0f,1f);
            float hue=max==r?(g-b)/d:max==g?(b-r)/d+2:(r-g)/d+4;
            hue*=60;
            h[n]=(hue%360+360)%360;
        }
    }
    static void Rgb(float h,float s,float l,out float r,out float g,out float b)
    {
        float c=(1-MathF.Abs(2*l-1))*s,hp=((h%360+360)%360)/60,x=c*(1-MathF.Abs(hp%2-1)),m=l-c/2;
        switch((int)hp%6){
            case 0:r=c;g=x;b=0;break;
            case 1:r=x;g=c;b=0;break;
            case 2:r=0;g=c;b=x;break;
            case 3:r=0;g=x;b=c;break;
            case 4:r=x;g=0;b=c;break;
            default:r=c;g=0;b=x;break;
        }
        r=Math.Clamp(r+m,0f,1f);g=Math.Clamp(g+m,0f,1f);b=Math.Clamp(b+m,0f,1f);
    }
    // Reads the textures straight from the prepared GLB, so nothing is read back from the GPU.
    static Source?[]? Read(string path,out Dictionary<string,int> material,out bool rig)
    {
        material=[];rig=false;
        if(!File.Exists(path))return null;
        var bytes=File.ReadAllBytes(path);
        if(bytes.Length<28||BitConverter.ToUInt32(bytes,0)!=0x46546C67)return null;
        int jsonLength=BitConverter.ToInt32(bytes,12);
        int bin=20+jsonLength+8;
        if(jsonLength<=0||bin>bytes.Length)return null;
        using var doc=JsonDocument.Parse(new ReadOnlyMemory<byte>(bytes,20,jsonLength));
        var root=doc.RootElement;
        if(!root.TryGetProperty("images",out var images)||!root.TryGetProperty("textures",out var maps)||
            !root.TryGetProperty("materials",out var mats)||!root.TryGetProperty("bufferViews",out var views))return null;
        var sources=new Source?[images.GetArrayLength()];
        var opaque=new bool[sources.Length];
        foreach(var mat in mats.EnumerateArray()){
            string name=mat.TryGetProperty("name",out var named)?named.GetString()??"":"";
            if(name.StartsWith("unbound_transparent",StringComparison.Ordinal))rig=true;
            if(!mat.TryGetProperty("pbrMetallicRoughness",out var pbr)||!pbr.TryGetProperty("baseColorTexture",out var colour)||
                !colour.TryGetProperty("index",out var mapIndex))continue;
            int map=mapIndex.GetInt32();
            if(map<0||map>=maps.GetArrayLength()||!maps[map].TryGetProperty("source",out var origin))continue;
            int image=origin.GetInt32();
            if(image<0||image>=sources.Length)continue;
            material.TryAdd(name,image);
            if(!mat.TryGetProperty("alphaMode",out var mode)||mode.GetString()=="OPAQUE")opaque[image]=true;
        }
        if(root.TryGetProperty("meshes",out var meshes))
            foreach(var mesh in meshes.EnumerateArray()){
                // Player-style rigs carry numbered geosets for gloves, boots, robes and capes.
                string name=mesh.TryGetProperty("name",out var named)?named.GetString()??"":"";
                if(!name.StartsWith("Geoset_",StringComparison.Ordinal))continue;
                var parts=name.Split('_');
                if(parts.Length>1&&int.TryParse(parts[1],out int geoset)&&geoset>=100)rig=true;
            }
        var used=material.Values.ToHashSet();
        for(int i=0;i<sources.Length;i++){
            if(!used.Contains(i)||!images[i].TryGetProperty("bufferView",out var viewIndex))continue;
            var view=views[viewIndex.GetInt32()];
            int offset=bin+(view.TryGetProperty("byteOffset",out var start)?start.GetInt32():0);
            int length=view.GetProperty("byteLength").GetInt32();
            if(offset<0||length<=0||offset+length>bytes.Length)continue;
            var buffer=new byte[length];
            Array.Copy(bytes,offset,buffer,0,length);
            string kind=images[i].TryGetProperty("mimeType",out var mime)?mime.GetString()??"":"";
            var picture=new Image();
            var loaded=kind=="image/jpeg"?picture.LoadJpgFromBuffer(buffer):picture.LoadPngFromBuffer(buffer);
            if(loaded!=Error.Ok||picture.GetWidth()<=0||picture.GetHeight()<=0){picture.Dispose();continue;}
            if(picture.IsCompressed())picture.Decompress();
            picture.ClearMipmaps();
            if(picture.GetFormat()!=Image.Format.Rgba8)picture.Convert(Image.Format.Rgba8);
            sources[i]=new Source{W=picture.GetWidth(),H=picture.GetHeight(),Rgba=picture.GetData(),Opaque=opaque[i]};
            picture.Dispose();
        }
        return sources;
    }
}
