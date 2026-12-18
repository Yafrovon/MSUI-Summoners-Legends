using Godot;
using Arpg.Client.Vfx;
using War;
using static Arpg.Client.Vfx.VfxBuild;
namespace ScrollsAndSlots;

public sealed partial class Media
{
    public readonly string Root;
    readonly Dictionary<string,Node3D> models=[];
    readonly Queue<(string,long)> order=[];
    long bytes;
    const int TextureLimit=48;
    readonly Dictionary<string,(Texture2D Texture,LinkedListNode<string> Entry)> textures=[];
    readonly LinkedList<string> recent=new();
    public int TextureLoads {get;private set;}
    public Media()
    {
        if(OS.HasFeature("android")){
            Root=ProjectSettings.GlobalizePath("user://war-media");
            return;
        }
        var mediaOverride=System.Environment.GetEnvironmentVariable("WAR_MEDIA");
        Root=!string.IsNullOrWhiteSpace(mediaOverride)?mediaOverride:(OS.HasFeature("editor")?ProjectSettings.GlobalizePath("res://../_work/war-media"):
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!,"../../_work/war-media")));
    }
    public string FileName(string name)=>Path.Combine(Root,name);
    public Texture2D? Texture(string name)
    {
        if(name.StartsWith("skill-",StringComparison.Ordinal)&&AbilityArt(name) is {} icon)return icon;
        if(textures.TryGetValue(name,out var cached)){
            recent.Remove(cached.Entry);
            recent.AddLast(cached.Entry);
            return cached.Texture;
        }
        var path=FileName(name+".png");
        if(!File.Exists(path))return null;
        using var image=Image.LoadFromFile(path);
        image.GenerateMipmaps();
        // Native controls and materials retain their own references. Release
        // the cache's wrapper now instead of waiting for a managed GC cycle.
        // Dictionary enumeration can reuse the same vacated slot indefinitely,
        // evicting the terrain we just loaded while old camp tiles stay pinned.
        if(textures.Count>=TextureLimit){
            string oldest=recent.First!.Value;
            recent.RemoveFirst();
            textures.Remove(oldest,out var old);
            old.Texture.Dispose();
        }
        var texture=ImageTexture.CreateFromImage(image);
        textures.Add(name,(texture,recent.AddLast(name)));
        TextureLoads++;
        return texture;
    }
    // Adapted from Azeroth Quest PackGltfCache. One unparented prototype per
    // prepared rig, with FIFO eviction independent of living scene copies.
    public Node3D Model(string key)=>(Node3D)Prototype(key).Duplicate();
    public void Warm(IEnumerable<int> models)
    {
        foreach(int model in models)Prototype(model.ToString());
    }
    Node3D Prototype(string key)
    {
        if(models.TryGetValue(key,out var model))return model;
        var path=FileName(key+".glb");
        if(!File.Exists(path))throw new FileNotFoundException("Missing prepared model",path);
        using var doc=new GltfDocument();
        using var state=new GltfState();
        if(doc.AppendFromFile(path,state)!=Error.Ok)throw new InvalidDataException(key);
        model=(Node3D)doc.GenerateScene(state);
        foreach(var mesh in model.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
            for(int i=0;i<mesh.Mesh.GetSurfaceCount();i++)
                if(mesh.GetActiveMaterial(i) is StandardMaterial3D mat){
                    mat.Metallic=0;mat.Roughness=.88f;
                    if(mat.ResourceName.Contains("_b6_")||mat.ResourceName.Contains("_blend6_")){
                        mat.BlendMode=BaseMaterial3D.BlendModeEnum.Mul;
                        mat.AlbedoColor=new Color(1,1,1,.22f);
                    }
                    // M2 additive environment passes use black as zero, unlike glTF BLEND.
                    if(mat.ResourceName.Contains("_blend4_")||mat.ResourceName.Contains("_blend3_")){
                        mat.BlendMode=BaseMaterial3D.BlendModeEnum.Add;
                        mat.ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded;
                        mat.AlbedoColor=new Color(1,1,1,.36f);
                    }
                    if(mat.Transparency==BaseMaterial3D.TransparencyEnum.AlphaScissor)mat.CullMode=BaseMaterial3D.CullModeEnum.Disabled;
                }
        }
        long size=new FileInfo(path).Length;
        models[key]=model;order.Enqueue((key,size));bytes+=size;
        while(order.Count>1 && (order.Count>52||bytes>90_000_000)){
            var (old,length)=order.Dequeue();models[old].Free();models.Remove(old);bytes-=length;
        }
        return model;
    }
    public void Clear(){
        ReleaseArtwork();
        foreach(var model in models.Values)model.Free();
        foreach(var cached in textures.Values)cached.Texture.Dispose();
        models.Clear();textures.Clear();recent.Clear();order.Clear();bytes=0;
    }
}

public partial class Valley:Node3D
{
    // The material keeps its own native reference. Release the marshalled
    // Variant immediately, including repeated bindings of the same terrain tile.
    readonly List<(ShaderMaterial material,string key)> terrainTextures=[];
    public override void _ExitTree(){
        foreach(var (material,key) in terrainTextures){
            using var name=new StringName(key);
            material.SetShaderParameter(name,default);
        }
        terrainTextures.Clear();
    }
    void BindTexture(ShaderMaterial material,string parameter,Texture2D texture){
        terrainTextures.Add((material,parameter));
        using var key=new StringName(parameter);
        using Variant value=texture;
        material.SetShaderParameter(key,value);
    }
    public Camera3D Camera=new();
    public readonly Dictionary<int,float> HeadHeight=[];
    readonly Dictionary<int,float> bodies=[];
    public Dictionary<int,Node3D> Figures=[];
    public Dictionary<int,Vector3> Places=[];
    readonly Dictionary<int,AnimationPlayer> players=[];
    Media media=null!;
    Vector3 eye,look;
    float focus,focusLength,age;
    Vector3 impact;
    bool camp;
    readonly List<(string Name,Aabb Bounds)> scenery=[];
    static readonly string[] Trees=["elwynntreemid01","durotarcliffrock01","kalidartree01","silverpinetree01","ironforgesnowtree01","barrenstree01","feralastree01","felwoodtree02"];
    static readonly string[] Grass=["ElwynnGrassBase","DurotarDirt","KalidarFerns","SilverPineBlight","IronForgeSnow01solid","BarrensBaseGrass","FeralasBrush","FelwoodDirt"];
    static readonly string[] Trails=["ElwynnDirtBase2","DurotarRoad","KalidarRoad","SilverPineDirt","IronForgePineNeedles","BarrensRoad01","FeralasDirt","FelwoodRoad"];
    static readonly string[] Bushes=["elwynnbush09","durotarbush01","kalidarbush02","silverpinebush01","ironforgebush01","barrensbush03","kalidarbush02","silverpinebush01"];
    public static int Biome(int area)=>area switch {
        1 or 12 or 23 or 26 or 28 or 30 or 33 or 38=>1,
        3 or 7 or 14 or 36=>2,5 or 9 or 13 or 34 or 35 or 39=>3,
        2 or 18 or 37=>4,4 or 10 or 17 or 20 or 6=>5,
        21 or 22 or 25 or 27 or 29 or 31=>6,24 or 32=>7,_=>0};
    static readonly string[] palette=["Fire","Frost","Nature","Holy","Arcane"];
    public void Setup(Media resources,int theme=0,bool home=false,bool portrait=false,bool cave=false,Battle? battle=null,bool workshop=false)
    {
        int stage=battle?.Trip.Stage??0;
        media=resources;camp=home;
        if(battle!=null)ClearStage=new(new(-8.25f,-4,-5.25f-StageExtension),new(16.5f,40,24+StageExtension));
        AddChild(Camera);
        var env=new Godot.Environment{
            BackgroundMode=Godot.Environment.BGMode.Sky,
            Sky=new Sky{SkyMaterial=new ProceduralSkyMaterial{SkyTopColor=new("3e78bc"),SkyHorizonColor=new("ffe4bb")}},
            AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=new("d5e5ff"),AmbientLightEnergy=.53f,
            FogEnabled=true,FogLightColor=new(cave?"665078":theme%4==1?"f6c389":theme%4==3?"8391af":"b4d5d0"),
            FogDensity=.0045f,FogSkyAffect=.4f};
        AddChild(new WorldEnvironment{Environment=VfxEnvironment.Apply(env)});
        AddChild(new DirectionalLight3D{RotationDegrees=new(-48,-38,0),LightColor=new("ffe7c8"),LightEnergy=1.04f,
            ShadowEnabled=true,DirectionalShadowMaxDistance=35,ShadowBias=.04f});
        if(home){
            var dust=new CpuParticles3D{
                Amount=47,Lifetime=7,EmissionShape=CpuParticles3D.EmissionShapeEnum.Box,EmissionBoxExtents=new(8,1.6f,5),
                Position=new(0,1.7f,0),Direction=Vector3.Up,Gravity=Vector3.Zero,InitialVelocityMin=.13f,InitialVelocityMax=.38f,
                ScaleAmountMin=.014f,ScaleAmountMax=.035f,Mesh=VfxBuild.Ball,
                MaterialOverride=new StandardMaterial3D{AlbedoColor=new("fff9b3"),EmissionEnabled=true,Emission=new("ffd762"),EmissionEnergyMultiplier=2.4f}};
            AddChild(dust);
        }
        Camera.Fov=home?39:portrait?33:38;
        eye=portrait?new(0,2.4f,6.6f):home?new(0,9.2f,14):new(0,9.3f,14.7f);
        look=portrait?new(-.85f,1.25f,0):home?new(0,1.2f,-1):new(-.2f,.57f,0);
        Camera.Position=eye;Camera.LookAt(look);
        int biome=home||portrait?CampBiome[theme]:Biome(theme);
        if(home){Settlement(theme,env);return;}
        var floor=new MeshInstance3D{Mesh=new PlaneMesh{Size=new(80,80)}};
        if(media.Texture(Grass[biome]) is {} grass){
            var material=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/valley.gdshader")};
            BindTexture(material,"grass",grass);
            BindTexture(material,"road",media.Texture(cave?"ElwynnRockBaseTest2":Trails[biome])??grass);
            BindTexture(material,"stone",media.Texture("ElwynnCobbleStoneBase")??grass);
            material.SetShaderParameter("courtyard",home||portrait?1f:0f);
            material.SetShaderParameter("tint",new Color(cave?"a2a2be":biome switch{1=>"ffbc82",2=>"d5f3ff",3=>"adb6dc",_=>"fffef2"}));
            floor.MaterialOverride=material;
        }else floor.MaterialOverride=new StandardMaterial3D{AlbedoColor=new("588461")};
        AddChild(floor);
        if(workshop){
            env.FogLightColor=new("0f1834");env.FogDensity=.031f;
            env.BackgroundMode=Godot.Environment.BGMode.Color;env.BackgroundColor=new("121932");
            var light=GetChildren().OfType<DirectionalLight3D>().Single();
            light.LightColor=new("bfd5ff");light.LightEnergy=.57f;
            env.AmbientLightColor=new("8cabe3");env.AmbientLightEnergy=.29f;
            if(floor.MaterialOverride is ShaderMaterial stone)stone.SetShaderParameter("studio",true);
            for(int i=-5;i<=5;i++){
                Prop("elwynnpine01",new(i*2.6f,-2,-14+Mathf.Sin(i)*2),1,i,14+i%3);
                Prop(Bushes[3],new(i*2.1f,-.24f,-8+Mathf.Cos(i)),.8f,i,2.1f);
            }
            foreach(int i in new[]{-6,-3,3,6}){
                var edge=new Vector3(i,0,-7.44f+Math.Abs(i)*.27f);
                Prop("tirisfallstreetlamp01",edge,.86f,0,3.7f);
                AddChild(new OmniLight3D{Position=edge+Up*2.65f,LightColor=new("b1ed71"),LightEnergy=1.35f,OmniRange=3.5f});
            }
            foreach(int sign in new[]{1,-1})
                AddChild(new OmniLight3D{Position=new(sign*2.52f,2.9f,1.27f),LightColor=new("fff2da"),LightEnergy=1.31f,OmniRange=4.37f});
            return;
        }
        if(battle!=null&&HasRoute(battle.Trip)){
            Backdrop(battle.Trip,battle.Wave,env,floor);
            return;
        }
        var rng=new Random(700+theme*11+stage);
        for(int i=0;i<23;i++){
            float x=(i%12-5.5f)*2.8f,z=-10-i/12*6+rng.NextSingle()*3;
            string tree=cave?"elwynncliffrock01":biome==0&&i%2==0?"elwynnpine01":Trees[biome];
            Prop(tree,new(x,0,z),.7f+rng.NextSingle()*.5f,i,biome==1?5:13);
        }
        if(!cave && theme==0 && stage<=1)Prop("nsabbey",new(3,-.15f,-19),.26f,1.3f);
        if(stage==1&&theme==0){
            foreach(int side in new[]{-1,1})
                Prop("elwynnvineyard01",new(side*4.2f,0,-6.4f),.78f,side*.52f,2);
        }else if(cave){
            Prop("generalweaponrack01",new(4.2f,0,-6.8f),1,.34f,2.5f);
            Prop("westfallcrate",new(3.1f,0,-6.3f),.98f,.76f);
        }else if(stage>0){
            string marker=stage switch{3=>"westfallwagon01",5=>"well",6=>"gnolltent03",_=>biome==1?"hordebanner02":"stormwindlionbanner"};
            Prop(marker,new(3.4f,0,-7),.97f,1.3f,stage==7?5:3);
        }
        foreach(int side in new[]{-1,1}){
            Prop(cave?"elwynncliffrock01":Trees[biome],new(side*12,0,-7),.9f,0,11);
            Prop("elwynncliffrock01",new(side*11,0,-6),.42f);
            for(int j=0;j<10;j++)Prop(cave?"elwynncliffrock01":Bushes[biome],new(side*(8+rng.NextSingle()*3),0,-6+j*1.3f),.75f+j%3*.2f,j,1.7f);
            Prop(biome==1?"hordebanner02":biome==2?"kalidarstreetlamp01":biome==3?"tirisfallstreetlamp01":"lamppost",new(side*6,0,-5),.95f,side*1.6f,4);
            AddChild(new OmniLight3D{Position=new(side*5.55f,2.7f,-4.45f),LightColor=new("ffa924"),LightEnergy=3,OmniRange=4});
            Prop("elwynnwoodfence01",new(side*4.5f,0,-7),.8f,side*.23f);
        }
        if(!home)Prop(cave?"westfallcrate":biome==1?"orctent02":biome==2?"furbolgtent":"humantentlarge",new(-3.5f,0,-8),.58f,1.2f);
    }
    static Aabb Bounds(Node3D n)
    {
        var meshes=n.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>();
        if(n is MeshInstance3D single)meshes=meshes.Prepend(single);
        return meshes.Select(m=>m.GlobalTransform*m.GetAabb()).DefaultIfEmpty(new Aabb(n.GlobalPosition,Vector3.Zero)).Aggregate((a,b)=>a.Merge(b));
    }
    // All battle formations, melee travel and the entire swept camera frustum
    // between the lens and the party stay inside this convex clearance volume.
    // Use transformed mesh bounds including crowns and branches, never pivots.
    const float StageExtension=5.7f;
    Aabb ClearStage=new(new(-8.25f,-4,-5.25f),new(16.5f,40,24));
    public Node3D Prop(string name,Vector3 at,float scale=1,float yaw=0,float height=0,bool landmark=false)
    {
        var n=media.Model(name);AddChild(n);n.Position=at;n.Rotation=new(0,yaw,0);
        if(height>0)scale*=height/Math.Max(.5f,Bounds(n).Size.Y);
        n.Scale=Vector3.One*scale;
        var bounds=Bounds(n);
        if(landmark && camp){
            float diameter=Math.Max(bounds.Size.X,bounds.Size.Z);
            if(diameter>3.1f)n.Scale*=3.1f/diameter;
            bounds=Bounds(n);
            n.Position+=new Vector3(at.X-bounds.GetCenter().X,0,at.Z-bounds.GetCenter().Z);
            scenery.Add((name,Bounds(n).Grow(.25f)));
            return n;
        }
        if(bounds.Grow(.4f).Intersects(ClearStage)){
            if(at.Z<=-4 || Math.Abs(at.X)<8)
                n.Position+=Vector3.Forward*(bounds.End.Z-ClearStage.Position.Z+.55f);
            else if(at.X<0)n.Position+=Vector3.Left*(bounds.End.X-ClearStage.Position.X+.55f);
            else n.Position+=Vector3.Right*(ClearStage.End.X-bounds.Position.X+.55f);
        }
        bounds=Bounds(n).Grow(.25f);
        if(bounds.Intersects(ClearStage))throw new InvalidDataException($"Obstructed arena: {name}");
        scenery.Add((name,bounds));
        return n;
    }
    public int CheckSightLines()
    {
        if(camp)return CheckVillage();
        int checks=0;
        foreach(var (_,pos) in Places)
        foreach(var view in Places.Values.Append(look)){
            for(int sample=0;sample<=8;sample++){
                var camera=CameraPosition(view,sample/8f);
                foreach(var (name,box) in scenery){
                    if(box.HasPoint(camera)||box.IntersectsSegment(camera,pos+Vector3.Up*3)||box.IntersectsSegment(camera,pos+Vector3.Up)||box.IntersectsSegment(camera,pos))
                        throw new InvalidDataException($"Camera blocked by {name} at {pos}");
                    checks++;
                }
            }
        }
        return checks;
    }
    public void ClearActors(bool keepParty)
    {
        Discharge();
        foreach(int id in Figures.Keys.Where(id=>!keepParty||id<0).ToArray()){
            Figures[id].QueueFree();
            Figures.Remove(id);Places.Remove(id);players.Remove(id);weapons.Remove(id);bodies.Remove(id);HeadHeight.Remove(id);
        }
        foreach(var effect in GetChildren().OfType<VfxNode>())effect.QueueFree();
        focus=0;Camera.Position=eye;Camera.LookAt(look);
    }
    public void AddUnit(int id,int model,School element,Vector3 pos,float face,float height)
    {
        var actor=new Node3D{Position=pos};AddChild(actor);
        var body=media.Model(model.ToString());
        actor.AddChild(body);
        var bounds=Bounds(body);
        float width=Math.Max(bounds.Size.X,bounds.Size.Z);
        float size=Math.Min(height/Math.Max(.3f,bounds.End.Y-pos.Y),(camp?1.53f:height>=5?8.2f:height>3?4.55f:height>2.3f?3.5f:2.32f)/Math.Max(.1f,width));
        body.Scale=Vector3.One*size;
        bodies[id]=(bounds.End.Y-pos.Y)*size;
        HeadHeight[id]=Math.Clamp(bodies[id]+.13f,.85f,2.12f);
        body.Rotation=new(0,face+Mathf.Pi,0);
        int kind=Array.FindIndex(Book.Families,f=>f.Models.Contains(model));
        HashSet<int> equipped=[];
        void Equip(string name,int socket){
            if(equipped.Contains(socket)||!File.Exists(media.FileName(name+"-"+socket+".glb")))return;
            if(body.FindChild("Attachment_"+socket,true,false) is not Node3D anchor)return;
            var piece=media.Model(name+"-"+socket);
            anchor.AddChild(piece);equipped.Add(socket);
            if(socket==1)weapons[id]=piece;
        }
        foreach(int socket in new[]{11,5,6,1,0,2})Equip("npc-"+model,socket);
        if(kind is 0 or 1 or 2 or 9 or 22 or 23){
            bool caster=kind is 1 or 2;
            bool veteran=Book.Families[kind].Models[0]!=model;
            bool unarmed=!equipped.Contains(1);
            Equip(caster?"db-19356-0":veteran?"db-19364-0":kind==9?"db-18832-0":"elwynn-main-hand-01",1);
            if(unarmed&&!caster&&!veteran&&kind!=22)Equip("elwynn-off-hand-01",0);
            if(veteran)foreach(int socket in new[]{5,6})Equip(caster?"cloth-shoulder-01":"plate-shoulder-01",socket);
        }
        Figures[id]=actor;Places[id]=pos;
        if(body.FindChildren("*","AnimationPlayer",true,false).OfType<AnimationPlayer>().FirstOrDefault() is {} anim){
            players[id]=anim;Play(id,"Stand");
        }
        var pal=VfxPalette.For(palette[(int)element]);
        var circle=new MeshInstance3D{Mesh=new TorusMesh{InnerRadius=.65f,OuterRadius=.705f,Rings=48,RingSegments=8},
            Position=new(0,.035f,0),MaterialOverride=new StandardMaterial3D{AlbedoColor=pal.Light,EmissionEnabled=true,Emission=pal.Mid}};
        actor.AddChild(circle);
        if(camp)circle.Visible=false;
    }
    public void Play(int id,string clip,float speed=1)
    {
        if(!players.TryGetValue(id,out var player))return;
        var key=player.GetAnimationList().FirstOrDefault(x=>x.EndsWith(clip,StringComparison.OrdinalIgnoreCase));
        if(key==null)return;
        if(clip is "Stand" or "Walk")player.GetAnimation(key).LoopMode=Animation.LoopModeEnum.Linear;
        player.Play(key,.08,speed);
    }
    public static float Contact(int slot)=>slot==2?.56f:slot==1?.49f:.43f;
    public static bool Support(Fighter f,int slot)=>f.Helps(slot);
    static bool NativeBoss(Fighter f)=>(f.Boss||f.MidBoss)&&f.Model is 3222 or 2353 or 12110 or 11121;
    public void Strike(Fighter who,ActionLog action,float duration,bool cinematic)
    {
        if(action.Name is "Poison" or "Controlled")return;
        int slot=action.Skill;
        bool support=Support(who,slot);
        // Passive procs, thorns and regeneration can also be in the combat log.
        var marks=action.Hits.Where(h=>(h.Target<0)==(support?who.Enemy:!who.Enemy)
            &&(support?h.Message==action.Name||h.Message is "Cleanse" or "Immunity" or "Power" or "Guard" or "Focus"||h.Amount<0:h.Amount>=0))
            .Select(h=>h.Target).Distinct().Where(Places.ContainsKey).ToArray();
        if(marks.Length==0)return;
        var source=Places[who.Id];
        var target=Places[marks[0]];
        var pal=VfxPalette.For(palette[(int)who.School]);
        var origin=Figures[who.Id];
        float contact=duration*Contact(slot);
        if(!support)Infuse(who,contact);
        Play(who.Id,weapons.ContainsKey(who.Id)?"Attack1H":"AttackUnarmed",.95f/duration);
        var tween=CreateTween();
        bool melee=who.Family.Role is "Guard" or "Hunter" && !support&&!NativeBoss(who)
            &&(slot==0||slot==1&&who.Second is Technique.Pounce or Technique.Bash or Technique.Rip||
                slot==2&&(who.Signature.Single()||who.Kind is 3 or 4 or 9 or 12 or 22));
        if(melee&&!who.Boss&&!who.MidBoss){
            float gap=marks[0]==-1&&largeBoss?2.3f:1.45f;
            var destination=target+(source-target).Normalized()*gap;
            tween.TweenProperty(origin,"position",destination,contact*.82f).SetTrans(Tween.TransitionType.Sine);
            tween.TweenInterval(contact*.18f+duration*.09f);
            tween.TweenProperty(origin,"position",source,duration*.33f).SetTrans(Tween.TransitionType.Sine);
        }else tween.TweenInterval(duration*.88f);
        tween.TweenCallback(Callable.From(()=>{if(who.Alive)Play(who.Id,"Stand");}));
        if(cinematic){focus=focusLength=duration;impact=marks.Aggregate(Vector3.Zero,(v,id)=>v+Places[id])/marks.Length;}
        if(!melee){
            var charge=new VfxNode{Position=source};AddChild(charge);
            var high=Up*LaunchHeight(who);
            Gather(charge,pal,high,0,contact*.76f,slot==2?6:3,slot==2?1.57f:.85f,-.84f);
            Flash(charge,pal,high,0,contact,3);
        }
        for(int i=0;i<marks.Length;i++){
            var end=Places[marks[i]];
            // Scale the destination space for giant opponents. Transform the
            // muzzle back into that space so the bolt still starts at the hand.
            float scale=Math.Clamp(bodies[marks[i]]/2.15f,1f,1.85f);
            var effect=new VfxNode{Position=end,Scale=Vector3.One*scale};AddChild(effect);
            Cast(who,slot,effect,pal,(source-end)/scale,contact,duration,i,scale);
        }
    }
    static float LaunchHeight(Fighter f)=>NativeBoss(f)?f.MidBoss?2.1f:2.95f:1.12f;
    Vector3 CameraPosition(Vector3 target,float t)=>
        eye.Lerp(target+new Vector3(-Mathf.Sign(target.X)*1.5f,5,7),t*.62f);
    public override void _Process(double delta)
    {
        age+=(float)delta;
        UpdateSweep((float)delta);
        if(camp)Roam((float)delta);
        if(focus>0){
            focus=Math.Max(0,focus-(float)delta);
            float k=Mathf.Pow(Mathf.Sin(focus/focusLength*Mathf.Pi),2);
            Camera.Position=CameraPosition(impact,k);
            Camera.LookAt(look.Lerp(impact+Vector3.Up,k*.62f));
        }
    }
}
