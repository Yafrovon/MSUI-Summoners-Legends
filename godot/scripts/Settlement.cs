using Godot;
using War;
namespace ScrollsAndSlots;

public partial class Valley
{
    public static bool Airborne(Ally a)=>a.Kind is 10 or 16||Book.Variants[a.Kind]?.Rig is "Hippogryph" or "CarrionBird" or "Owl" or "SilithidWasp" or "Drake" or "DragonWhelp" or "FelBat" or "Gargoyle" or "WindSerpent" or "Wyvern";

    static readonly int[] CampBiome=[0,1,2,3,4,5,0,1,6,2,5,4];
    public Vector3[] Lots {get;private set;}=[];
    public Vector3[] BuildingsAt {get;}=new Vector3[5];
    public float[] Roof {get;}=new float[5];
    readonly List<(Node3D building,Aabb box)> structures=[];
    readonly List<(Node3D model,Aabb box)> borders=[];
    readonly List<(Vector3 center,float radius)> blocked=[];
    public readonly record struct HomeView(float X,float Z,float Zoom,float Angle);
    public HomeView CurrentView=>new(panX,panZ,zoom,yaw);
    float yaw,panX,panZ,zoom=1;
    int village;

    Random walkers=null!;
    static Vector2 XZ(Vector3 point)=>new(point.X,point.Z);
    Node3D ObjectAt(string name,Vector3 point,float height,float diameter,float angle,float sink=0){
        var obj=media.Model(name);
        AddChild(obj);
        obj.Rotation=new(0,angle,0);
        var b=Bounds(obj);
        obj.Scale=Vector3.One*Mathf.Min(height/Mathf.Max(.1f,b.Size.Y),diameter/Mathf.Max(.1f,Math.Max(b.Size.X,b.Size.Z)));
        b=Bounds(obj);
        obj.Position=point-new Vector3(b.GetCenter().X,b.Position.Y+sink,b.GetCenter().Z);
        return obj;
    }
    void Settlement(int home,Godot.Environment env){
        village=home;walkers=new(412+home*171);
        LoadDistrict(home);
        var light=GetChildren().OfType<DirectionalLight3D>().Single();
        light.DirectionalShadowMaxDistance=100;
        light.LightEnergy=.6f;
        light.RotationDegrees=new(-49,home*31+38,0);
        bool night=home is 2 or 3 or 9;
        bool snow=home is 4 or 11;
        bool desert=home is 1 or 7 or 10;
        env.FogLightColor=new Color(night?"485488":"aecfe7");
        env.FogDensity=night?.0023f:.00085f;
        env.AmbientLightEnergy=night?.83f:.65f;
        light.LightColor=new Color(night?"b2c8ff":desert?"ffce98":"ffebcb");
        ViewHome(0,0,reset:true);
    }
    public void LandmarkAt(int id,int lot,int rank,int home){
        bool elves=home is 2 or 9;
        bool horde=home is 1 or 5 or 7;
        string[] names=[elves?"land-nightelfmoonwellornate":"stormwindfountain01",
            "shadowfangtable02",horde?"orctent02":"stormwindvendorawning01",
            "generalweaponrack01","stormwindwoodendummy01"];
        var pos=Lots[lot];BuildingsAt[id]=pos;
        float angle=Mathf.Atan2(-pos.X,-pos.Z)+.1f;
        // Each site has a foundation and its own dressing. Face the square.
        var group=new Node3D();AddChild(group);
        void Add(string name,float x,float z,float size,float width,float turn=0){
            var point=pos+new Vector3(x,0,z).Rotated(Up,angle);
            var part=ObjectAt(name,OnMap(point.X,point.Z),size,width,angle+turn,.07f);
            part.Reparent(group);
        }
        float h=2.65f+rank*.2f;
        Add(names[id],0,0,id==1?1.4f:h,2.65f);
        string banner=horde?"hordebanner02":home==3?"shadowfangbanner01":"stormwindlionbanner";
        switch(id){
            case 0:Add("humanbraziermagic",-1.24f,.96f,1.65f,.65f);Add("humanbraziermagic",1.24f,.96f,1.65f,.65f);break;
            case 1:Add(elves?"kalidarstreetlamp01":"lamppost",-1.38f,.54f,3.25f,.88f);Add("shadowfangbench01",1.29f,0,.9f,1.45f,1.55f);break;
            case 2:Add("generalbookstacktall01",1,1.05f,.96f,.74f);Add("westfallcrate",-1,1.04f,.93f,.9f);break;
            case 3:Add(banner,-1.32f,.81f,3.1f,.91f);break;
            case 4:Add(banner,1.25f,.97f,3.06f,.95f);break;
        }
        if(rank>0)Add("westfallbarrel01",-1.31f,-.96f,.89f,.7f);
        if(rank>1)Add("generalcandelabra01",1.25f,-.92f,1.87f,.84f);
        if(rank>2)Add(banner,0,-1.36f,3.5f,.95f);
        var box=Bounds(group);
        Roof[id]=Mathf.Clamp(box.End.Y-pos.Y,2.3f,5.6f);
        structures.Add((group,box));
        blocked.Add((pos,2.84f));
        if(id is 0 or 1){
            AddChild(new OmniLight3D{Position=pos+new Vector3(0,2.5f,2.25f).Rotated(Up,angle),LightColor=new(id==0?"81dbff":"ffba60"),LightEnergy=1.2f,OmniRange=6});
        }
    }
    public void CampDecor(string name,int side){
        var point=accents[side<0?0:1];
        var obj=ObjectAt(name,point,2.6f,1.68f,-side*.74f);
        structures.Add((obj,Bounds(obj)));blocked.Add((point,2.14f));
    }
    public Vector3 GroundAt(Vector2 screen){
        var ray=Camera.ProjectRayNormal(screen);
        var point=eye-ray*((eye.Y-Ground(panX,panZ))/Mathf.Min(-.01f,ray.Y));
        for(int k=0;k<3;k++)point=eye-ray*((eye.Y-Ground(point.X,point.Z))/Mathf.Min(-.01f,ray.Y));
        return point;
    }
    public void Pan(Vector2 before,Vector2 after){
        var delta=GroundAt(before)-GroundAt(after);
        ViewHome(0,0,delta.X,delta.Z);
    }
    public void ZoomAt(Vector2 screen,float ratio){
        var point=GroundAt(screen);
        ViewHome(0,zoom*(ratio-1));
        var delta=point-GroundAt(screen);
        ViewHome(0,0,delta.X,delta.Z);
    }
    public void RestoreView(HomeView state){
        yaw=state.Angle;zoom=state.Zoom;panX=state.X;panZ=state.Z;ViewHome(0,0);
    }
    public static HomeView Overview=>new(0,0,3.55f,0);
    public void ViewHome(float angle,float distance,float dx=0,float dz=0,bool reset=false){
        yaw=Math.Clamp(yaw+angle,-.64f,.64f);
        zoom=Math.Clamp(zoom+distance,.54f,Overview.Zoom);
        panX+=dx;panZ+=dz;
        // Bloodhoof's longhouse roof rises immediately south of the square.
        // Approach from the southeast to leave the residents in view.
        if(reset){yaw=village==5?.47f:0;panX=panZ=0;zoom=1;}
        float limit=1-Mathf.SmoothStep(1.4f,Overview.Zoom,zoom);
        panX=Math.Clamp(panX,-34*limit,34*limit);
        panZ=Math.Clamp(panZ,-27*limit,27*limit);
        float wide=Mathf.SmoothStep(1,Overview.Zoom,zoom);
        look=new(panX,Ground(panX,panZ)+.73f,panZ-3.3f+11.55f*wide);
        eye=look+new Vector3(0,15.3f+12.9f*wide,25.3f-10.5f*wide).Rotated(Up,yaw)*zoom;
        eye.Y=Mathf.Max(eye.Y,LensFloor(eye));
        Camera.Position=eye;Camera.LookAt(look);
        foreach(var (obj,box) in borders){
            // Keep the actual building geometry. Only foreground props such
            // as a tree crown can clear the sightline to the ground or lots.
            bool foreground=XZ(box.GetCenter()-look).Dot(XZ(eye-look))>0;
            bool occludes=box.Grow(.2f).IntersectsSegment(eye,look+Up*1.7f);
            if(zoom>1.8f&&box.Size.Y>7)
                occludes|=Lots.Any(point=>box.IntersectsSegment(eye,point+Up*2));
            obj.Visible=!(box.End.Y>look.Y+3&&occludes&&(foreground||box.Size.Y>7));
        }
    }
    const int Columns=33,Cells=Columns*25;
    readonly Vector3[] cells=new Vector3[Cells];
    readonly int[] occupied=new int[Cells];
    readonly List<int>[] edges=new List<int>[Cells];
    readonly List<int> free=[];
    readonly int[] queue=new int[Cells],parents=new int[Cells];
    sealed class Resident {
        public int Id,From,To,Goal=-1,Visit=-1;
        public float Wait,Step,Speed;
        public bool Flying;
    }
    readonly List<Resident> crowd=[];
    public int Walks {get;private set;}
    public int OpenCells=>free.Count;
    void MapWalks(){

        for(int n=0;n<Cells;n++){
            edges[n]=[];
            float x=(n%Columns-16)*2+.35f*(walkers.NextSingle()-.5f);
            float z=(n/Columns-12)*2+.35f*(walkers.NextSingle()-.5f);
            var point=cells[n]=OnMap(x,z);
            if(!Passable(point))continue;
            if(blocked.Any(b=>point.DistanceTo(b.center)<b.radius))continue;
            if(structures.Any(s=>s.box.Grow(1.01f).HasPoint(point)))continue;
            free.Add(n);
        }
        foreach(int n in free){
            foreach(int m in new[]{n-1,n-Columns}){
                if(!free.Contains(m)||Math.Abs(n%Columns-m%Columns)>1)continue;
                if(structures.Any(s=>s.box.Grow(.92f).IntersectsSegment(cells[n],cells[m])))continue;
                if(Math.Abs(cells[n].Y-cells[m].Y)>1.1f||!Passable(cells[n].Lerp(cells[m],.5f)))continue;
                edges[n].Add(m);edges[m].Add(n);
            }
        }
        // The town center can be a fenced yard or cut off by a moved service.
        // Populate the largest connected neighborhood, independent of the camera.
        Array.Fill(parents,-1);
        int best=-1,size=0;
        foreach(int start in free){
            if(parents[start]>=0)continue;
            parents[start]=start;queue[0]=start;
            int tail=1;
            for(int head=0;head<tail;head++)foreach(int next in edges[queue[head]])
                if(parents[next]<0){parents[next]=start;queue[tail++]=next;}
            if(tail>size){size=tail;best=start;}
        }
        free.RemoveAll(i=>parents[i]!=best);
        if(free.Count<80)throw new InvalidDataException($"Camp {village} has only {free.Count} connected spaces");
    }
    public void Populate(Ally[] list){
        MapWalks();
        var spread=Enumerable.Repeat(360f,Cells).ToArray();
        for(int i=0;i<list.Length;i++){
            // Pinned allies start near the square. Spread the rest into
            // clearings and along the road network, without a visible grid.
            int cell=free.Where(j=>occupied[j]==0).MaxBy(j=>i<4
                ?-Mathf.Abs(cells[j].Length()-3.45f)+Math.Min(spread[j],18)*.29f+walkers.NextSingle()
                :Math.Min(52,spread[j])*(.65f+walkers.NextSingle()*.55f));
            foreach(int other in free)spread[other]=Math.Min(spread[other],cells[other].DistanceSquaredTo(cells[cell]));
            var a=list[i];
            occupied[cell]=a.Id;
            var r=new Resident{Id=a.Id,From=cell,To=cell,Wait=walkers.NextSingle()*3,
                Flying=Airborne(a),Speed=.49f+walkers.NextSingle()*.39f};
            crowd.Add(r);
            AddUnit(a.Id,a.Model,a.School,cells[cell],walkers.NextSingle()*Mathf.Tau,1.85f);
            var actor=Figures[a.Id];
            actor.Rotation=actor.GetChild<Node3D>(0).Rotation;
            actor.GetChild<Node3D>(0).Rotation=Vector3.Zero;
            if(players.TryGetValue(a.Id,out var player)&&player.CurrentAnimation!="")
                player.Seek(walkers.NextDouble()*player.CurrentAnimationLength,true);
        }
    }
    public int SelectResident(Vector2 mouse){
        float best=Mathf.Clamp(38/zoom,17,48);int selected=0;
        foreach(var r in crowd){
            var point=Figures[r.Id].Position+Up*(HeadHeight[r.Id]*.49f);
            if(Camera.IsPositionBehind(point))continue;
            float d=Camera.UnprojectPosition(point).DistanceTo(mouse);
            if(d<best&&!structures.Any(s=>s.box.IntersectsSegment(eye,point))){selected=r.Id;best=d;}
        }
        return selected;
    }
    public int CheckVillage(){
        int tests=0;
        foreach(var point in Places.Values){
            if(obstacles[Index(point.X,point.Z)]!=0)throw new InvalidDataException($"Map obstruction {point}");
            foreach(var (_,box) in structures){
                if(box.Grow(.85f).HasPoint(point))throw new InvalidDataException($"Blocked resident {point}");
                tests++;
            }
        }
        for(int i=0;i<5;i++)for(int j=0;j<i;j++){
            if(structures[i].box.Intersects(structures[j].box))throw new InvalidDataException($"Overlapping landmarks {i} and {j}");
        }
        return tests;
    }
    int StepToward(Resident r){
        if(r.Goal<0){
            r.Visit=walkers.Next(10);
            var point=r.Visit<5?BuildingsAt[r.Visit]:cells[free[walkers.Next(free.Count)]];
            r.Goal=free.Where(i=>occupied[i]==0).MinBy(i=>cells[i].DistanceSquaredTo(point)+walkers.NextSingle()*12);
        }
        Array.Fill(parents,-1);parents[r.From]=r.From;queue[0]=r.From;
        int tail=1;
        int closest=r.From;
        for(int head=0;head<tail&&closest!=r.Goal;head++){
            var source=queue[head];
            foreach(int next in edges[source]){
                if(parents[next]>=0||occupied[next]!=0)continue;
                parents[next]=source;queue[tail++]=next;
                if(cells[next].DistanceSquaredTo(cells[r.Goal])<cells[closest].DistanceSquaredTo(cells[r.Goal]))closest=next;
            }
        }
        if(closest==r.From)return closest;
        while(parents[closest]!=r.From)closest=parents[closest];
        return closest;
    }
    void Roam(float dt){
        foreach(var r in crowd){
            var actor=Figures[r.Id];
            bool moving=r.From!=r.To;
            if(moving){
                r.Step=Mathf.Min(1,r.Step+dt*r.Speed);
                var a=cells[r.From];var b=cells[r.To];
                var v=b-a;
                actor.Rotation=new(0,Mathf.LerpAngle(actor.Rotation.Y,Mathf.Atan2(-v.Z,v.X),Math.Min(1,dt*10)),0);
                var nextPoint=a.Lerp(b,r.Step);
                Places[r.Id]=OnMap(nextPoint.X,nextPoint.Z);
                if(r.Step>=1){
                    occupied[r.From]=0;r.From=r.To;Walks++;
                    var arrived=r.From==r.Goal;
                    if(arrived||walkers.Next(8)==0){
                        if(arrived&&r.Visit is 3 or 4){
                            var toward=BuildingsAt[r.Visit]-b;
                            actor.Rotation=new(0,Mathf.Atan2(-toward.Z,toward.X),0);
                            Play(r.Id,"AttackUnarmed");
                        }else Play(r.Id,"Stand");
                        if(arrived)r.Goal=-1;
                        r.Wait=.8f+walkers.NextSingle()*2.8f;
                    }
                }
            }
            if(r.From==r.To&&(r.Wait-=dt)<=0){
                int next=StepToward(r);
                if(next==r.From){r.Goal=-1;r.Wait=.4f+walkers.NextSingle();Play(r.Id,"Stand");}
                else{
                    occupied[next]=r.Id;r.To=next;r.Step=0;
                    if(!moving)Play(r.Id,"Walk",r.Speed*1.85f);
                }
            }
            actor.Position=Places[r.Id]+(r.Flying?Up*(.46f+.14f*Mathf.Sin(age*2.8f+r.Id)):Vector3.Zero);
            if(players.TryGetValue(r.Id,out var player)){
                bool seen=Camera.IsPositionInFrustum(actor.Position+Up);
                if(player.Active!=seen)player.Active=seen;
            }
        }
    }
}
