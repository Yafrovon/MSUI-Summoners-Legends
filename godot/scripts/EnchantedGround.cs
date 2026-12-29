using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Arpg.Client.Vfx;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Quality rule 1: whatever comes out of the turf or goes back into it has ground of its own. A design names the bodies.
// The place, the size and the shape of each mouth are read from where those bodies will really stand, and its times from
// when they arrive and leave. It opens before the first of them and closes after the last.
public partial class Valley
{
    public enum Mouth{Rend,Pool,Roots,Frost,Ring,Well,Sand,Ink,Iris,Bloom,Grave,Burn,Cloud,Seam,Comb,Geode}
    public enum Order{Burst,Spiral,Unzip,Scatter}
    public enum Poise{Lift,Fold,March,Float,Bow}

    /// <param name="Parts">The bodies this ground is for: names, or the starts of them, with a bar between. A name that ends in $ is meant whole.</param>
    /// <param name="Soil">What the walls are made of.</param>
    public sealed record Turf(string Parts,Mouth Mouth,string Glow,string Core,string Soil,Kerb Kerb,int Count,Poise Poise,Order Order)
    {
        public float Sides{get;init;}=7;
        public float Turn{get;init;}=1;
        public float Depth{get;init;}=1.1f;
        /// <summary>How far past the footprint the mouth reaches.</summary>
        public float Reach{get;init;}=1.22f;
        public float Tall{get;init;}=.5f;
        public string? Stuff{get;init;}
        public Craft Craft{get;init;}=Craft.Fissure;
        public float Cells{get;init;}=3;
        public float Metal{get;init;}
        public float Shaft{get;init;}=1;
        public float Least{get;init;}=.42f;
        public int Most{get;init;}=8;
        /// <summary>Bodies nearer than this share one mouth.</summary>
        public float Share{get;init;}=.35f;
        /// <summary>How readily wide bodies are given one mouth between them, as a share of their two reaches.</summary>
        public float Join{get;init;}=.62f;
        /// <summary>How far off the turf a body may be and still be on this ground. More only for one that starts by hovering.</summary>
        public float Over{get;init;}=.24f;
        public bool In{get;init;}=true;
        public bool Out{get;init;}=true;
        public float Stays{get;init;}=.8f;
    }
    static readonly Dictionary<string,Turf[]> Turfs=[];
    static void Ground(string key,params Turf[] turfs)=>Turfs.Add(key,turfs);

    sealed class Gap
    {
        public required Turf Look;public Vector3 At;public float Yaw,A,B,Opens,Shuts,Deep;public int Seed;
        public ShaderMaterial? Bed,Ray,Skin;public MultiMesh? Ring;public Node3D? Holder;public CpuParticles3D? Motes;public MeshInstance3D? Light;
    }
    // One spell of a body on the turf: from when to when, where, and how far it reaches along each of its own axes.
    readonly record struct Foot(float From,float To,Vector3 At,Vector3[] Arms);

    void OpenGround(string key,Casting c,Turf[] turfs)
    {
        var bodies=c.Stages.ToArray();var stage=c.Stage(0,Vector3.Zero);stage.Name="Opened ground";stage.ProcessPriority=bodies.Select(b=>b.ProcessPriority).Append(0).Max()+1;var hub=stage.Hub("Opened ground",default);hub.FadeOut=0;List<Gap>? gaps=null;
        var met=new Dictionary<Piece,Aabb>();var held=new Dictionary<Piece,Gap>();
        // A stage that aims with the hero's hand is posed again once the bones have settled, so its bodies carry the lowering themselves.
        foreach(var from in bodies.Where(b=>b.AimAfterMotion))foreach(var p in from.Pieces.Where(p=>p.Parent==null&&p.StartAt+from.Offset<Sudden)){
            var before=p.Animate;var home=from;
            p.Animate=(q,l)=>{before?.Invoke(q,l);if(!Sculpt.Asking&&held.TryGetValue(q,out var gap))Sink(q,gap,l+q.StartAt+home.Offset);};
        }
        hub.Animate=(p,now)=>{
            if(gaps==null){
                gaps=[];int seed=key.Aggregate(7,(h,ch)=>(h*31+ch)%997);
                foreach(var look in turfs)foreach(var gap in Mouths(key,bodies,look)){gap.Seed=++seed;gaps.Add(gap);}
                if(ShowTurf)foreach(var g in gaps)GD.Print(FormattableString.Invariant($"GAP {key}|{g.At.X:0.000}|{g.At.Z:0.000}|{g.Yaw:0.0000}|{g.A:0.00}|{g.B:0.00}|{g.Opens:0.00}|{g.Shuts:0.00}|{g.Look.Parts.Replace('|',',')}"));
                foreach(var gap in gaps){DressGap(p.Node,gap);stage.Lasts(gap.Shuts+.36f);}
                if(gaps.Count==0)stage.Lasts(.1f);
                foreach(var from in bodies)if(IsInstanceValid(from))from.PoseNow();
            }
            foreach(var gap in gaps)MoveGap(gap,now);
            if(now<Risen){var had=held.Keys.ToHashSet();Lift(key,bodies,gaps,met,held,now);foreach(var from in bodies)foreach(var q in from.Pieces)if(held.TryGetValue(q,out var gap)&&!(from.AimAfterMotion&&had.Contains(q)))Sink(q,gap,now);}
        };
    }
    const float Sudden=.12f,Risen=.42f;
    static void Sink(Piece p,Gap gap,float now){if(gap.Deep>0&&now<Risen&&IsInstanceValid(p.Pivot))p.Pivot!.GlobalPosition+=Vector3.Down*(gap.Deep*(1-Ease(now,.1f,Risen)));}
    static bool Names(string parts,string name)=>parts.Split('|').Any(n=>n[^1]=='$'?name==n[..^1]:name.StartsWith(n,StringComparison.Ordinal));
    // A body drawn standing on the grass in the first moments, before any ground could open, comes up through the mouth
    // while the mouth opens. This stage is posed after every other, so it reads where the bodies are and lowers them there.
    static void Lift(string key,Sculpt[] stages,List<Gap> gaps,Dictionary<Piece,Aabb> met,Dictionary<Piece,Gap> held,float now)
    {
        var all=stages.Where(s=>IsInstanceValid(s)&&s.IsInsideTree()&&s.Visible).SelectMany(s=>s.Pieces.Select(p=>(P:p,Born:p.StartAt+s.Offset))).Where(x=>x.Born<Sudden&&x.P.Pivot is {Visible:true}).ToArray();
        static Piece Root(Piece p){while(p.Parent!=null)p=p.Parent;return p;}
        foreach(var group in all.GroupBy(x=>Root(x.P))){
            if(met.ContainsKey(group.Key))continue;Vector3 lo=new(1e6f,1e6f,1e6f),hi=-lo;
            foreach(var (p,_) in group)foreach(var body in p.Pivot.GetChildren().OfType<MeshInstance3D>().Where(m=>m.Mesh!=null)){
                var box=body.Mesh.GetAabb();for(int k=0;k<8;k++){var at=body.GlobalTransform*box.GetEndpoint(k);if(!at.IsFinite())continue;lo=lo.Min(at);hi=hi.Max(at);}
            }
            if(lo.X>1e5f||(hi-lo).Length()<.02f)continue;met[group.Key]=new Aabb(lo,hi-lo).Grow(.08f);if(lo.Y>.6f)continue;
            foreach(var gap in gaps.Where(g=>g.Opens<Sudden)){
                var d=(lo+hi)*.5f-gap.At;float u=(d.X*MathF.Cos(gap.Yaw)+d.Z*MathF.Sin(gap.Yaw))/gap.A,v=(d.Z*MathF.Cos(gap.Yaw)-d.X*MathF.Sin(gap.Yaw))/gap.B;if(u*u+v*v>1.35f)continue;
                held[group.Key]=gap;if(lo.Y<gap.Look.Over&&hi.Y>.2f&&group.Any(x=>Names(gap.Look.Parts,x.P.Name))){gap.Deep=Math.Max(gap.Deep,hi.Y+.15f);if(ShowTurf)GD.Print(FormattableString.Invariant($"TURF LIFTED {key} {group.Key.Name} {now:0.00} {gap.Deep:0.00}"));}
                break;
            }
        }
        // Whatever touches a lowered body is part of it and goes down with it.
        for(bool more=true;more;){more=false;foreach(var (p,box) in met)if(!held.ContainsKey(p)&&held.FirstOrDefault(h=>h.Value.Deep>0&&met[h.Key].Intersects(box)) is {Key:not null} by){held[p]=by.Value;by.Value.Deep=Math.Max(by.Value.Deep,box.End.Y+.1f);foreach(var h in held)if(h.Value!=by.Value&&met[h.Key].Intersects(box))h.Value.Deep=by.Value.Deep=Math.Max(h.Value.Deep,by.Value.Deep);more=true;if(ShowTurf)GD.Print(FormattableString.Invariant($"TURF WITH {key} {p.Name} {now:0.00} {by.Value.Deep:0.00}"));}}
    }
    static readonly bool ShowTurf=OS.GetCmdlineUserArgs().Contains("--show-turf");
    // Tells the review sheet where a mouth is on the screen and when it is open.
    static void TellTurf(Gap gap,Node3D at)
    {
        if(at.GetViewport()?.GetCamera3D() is not {} camera)return;Vector2 lo=new(1e6f,1e6f),hi=-lo;
        foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})foreach(float y in new[]{0,1.4f}){var s=camera.UnprojectPosition(at.GlobalTransform*new Vector3(x*gap.A*1.4f,y,z*gap.B*1.4f));lo=lo.Min(s);hi=hi.Max(s);}
        GD.Print(FormattableString.Invariant($"TURF {Engine.GetProcessFrames()} {gap.Seed} {lo.X:0} {lo.Y:0} {hi.X:0} {hi.Y:0} {gap.Opens:0.00} {gap.Shuts:0.00} {gap.A:0.00} {gap.B:0.00}"));
    }
    static List<Gap> Mouths(string key,Sculpt[] stages,Turf look)
    {
        var feet=new List<Foot>();bool met=false;
        foreach(var stage in stages){
            if(!stage.IsInsideTree())continue;
            foreach(var p in stage.Pieces){
                if(p.Pivot==null||!Names(look.Parts,p.Name))continue;met=true;
                float born=p.StartAt,dies=stage.Leaves(p);
                // Null is a body too small to see yet; one with its arms at zero is up in the air.
                Foot? Try(float t){
                    stage.Stand(p,t);var body=p.Pivot.GetChildren().OfType<MeshInstance3D>().FirstOrDefault(m=>m.Mesh!=null);if(body==null)return null;
                    var box=body.Mesh.GetAabb();var at=body.GlobalTransform*box.GetCenter();var b=body.GlobalTransform.Basis;var half=box.Size*.5f;
                    Vector3[] arms=[b.X*half.X,b.Y*half.Y,b.Z*half.Z];float round=MathF.Sqrt(arms.Sum(a=>a.Y*a.Y)),square=arms.Sum(a=>MathF.Abs(a.Y));
                    if(!at.IsFinite()||arms.Sum(a=>a.Length())<.02f)return null;
                    float low=at.Y-(round+square)*.5f;return low<look.Over?new Foot(t+stage.Offset,t+stage.Offset,at,arms):new Foot(t,t,at,[]);
                }
                static bool Near(Foot a,Foot b)=>new Vector2(a.At.X-b.At.X,a.At.Z-b.At.Z).Length()<Math.Max(.4f,(Size(a)+Size(b))*.5f);
                static Foot Wider(Foot a,Foot b)=>Size(a)>=Size(b)?a:b;
                // Its whole life is asked for, closest at the two ends.
                float life=dies-born;float[] ends=[.04f,.14f,.26f,.38f];var times=ends.Select(t=>born+t).Concat(ends.Select(t=>dies-t)).Append(dies-.005f).Concat(Enumerable.Range(1,8).Select(k=>born+life*k/9)).Where(t=>t>born&&t<dies).Distinct().OrderBy(t=>t).ToArray();
                var seen=times.Select(t=>(T:t,Foot:Try(t))).Where(s=>s.Foot!=null).ToArray();int n=seen.Length;if(n==0)continue;float zero=stage.Offset;
                times=seen.Select(s=>s.T).ToArray();var steps=seen.Select(s=>s.Foot!.Value.Arms.Length>0?s.Foot:null).ToArray();if(times[0]-born>.3f)born=times[0]-.1f;
                int first=Array.FindIndex(steps,f=>f!=null),last=Array.FindLastIndex(steps,f=>f!=null);if(first<0)continue;
                int hold=first;while(hold+1<n&&steps[hold+1]!=null)hold++;int land=last;while(land>0&&steps[land-1]!=null)land--;
                bool comes=times[first]-born<.42f,goes=dies-times[last]<.16f,rests=first==land;
                if(look.In&&comes){
                    var a=steps[first]!.Value;int stay=first;while(stay<hold&&Near(a,steps[stay+1]!.Value))stay++;
                    a=Wider(a,steps[Math.Min(stay,first+2)]!.Value);
                    feet.Add(a with{From=born+zero,To=stay==n-1?dies+zero:Math.Max(times[stay]+zero+.1f,born+zero+look.Stays)});
                    if(rests&&stay==n-1)continue;
                }
                if(look.Out&&goes){
                    var z=steps[last]!.Value;int came=last;while(came>land&&Near(z,steps[came-1]!.Value))came--;
                    if(look.In==false&&rests&&came==first)came=last;
                    z=Wider(z,steps[Math.Max(came,last-3)]!.Value);
                    feet.Add(z with{From=Math.Min(times[came]+zero,dies+zero-.46f),To=dies+zero});
                }
            }
        }
        if(!met)GD.Print($"TURF MISSING {key} {look.Parts}");
        static float Size(Foot f)=>MathF.Sqrt(f.Arms.Sum(a=>a.X*a.X+a.Z*a.Z));
        var groups=new List<List<Foot>>();
        foreach(var f in feet.OrderByDescending(Size)){
            var home=groups.FirstOrDefault(g=>g.Any(o=>new Vector2(o.At.X-f.At.X,o.At.Z-f.At.Z).Length()<Math.Max(look.Share,(Size(o)+Size(f))*look.Join)));
            if(home!=null)home.Add(f);else groups.Add([f]);
        }
        // A body past the limit has no ground, and that is always reported.
        if(ShowTurf)foreach(var g in groups.Skip(look.Most))GD.Print(FormattableString.Invariant($"TURF DROPPED {key} {look.Parts} bodies {g.Count} size {g.Max(Size):0.00} from {g.Min(f=>f.From):0.00} to {g.Max(f=>f.To):0.00}"));
        var gaps=new List<Gap>();var waiting=new Queue<List<Foot>>(groups.Take(look.Most));
        while(waiting.TryDequeue(out var g)){
            // The shape on the turf: the long way first, then how far the bodies reach along each way.
            float xx=0,zz=0,xz=0;var mid=g.Aggregate(Vector3.Zero,(s,f)=>s+f.At)/g.Count;
            foreach(var f in g){foreach(var a in f.Arms){xx+=a.X*a.X;zz+=a.Z*a.Z;xz+=a.X*a.Z;}var d=f.At-mid;xx+=d.X*d.X;zz+=d.Z*d.Z;xz+=d.X*d.Z;}
            float yaw=.5f*MathF.Atan2(2*xz,xx-zz);var u=new Vector3(MathF.Cos(yaw),0,MathF.Sin(yaw));var v=new Vector3(-u.Z,0,u.X);
            float ulo=1e6f,uhi=-1e6f,vlo=1e6f,vhi=-1e6f;
            foreach(var f in g){float ru=MathF.Sqrt(f.Arms.Sum(a=>a.Dot(u)*a.Dot(u))),rv=MathF.Sqrt(f.Arms.Sum(a=>a.Dot(v)*a.Dot(v)));float cu=f.At.Dot(u),cv=f.At.Dot(v);ulo=Math.Min(ulo,cu-ru);uhi=Math.Max(uhi,cu+ru);vlo=Math.Min(vlo,cv-rv);vhi=Math.Max(vhi,cv+rv);}
            // A run longer than one mouth can be is given several, end to end.
            float want=(uhi-ulo)*.5f*look.Reach+.12f;
            if(want>3.25f){
                int cuts=(int)MathF.Ceiling(want/2.9f);var runs=g.GroupBy(f=>Math.Clamp((int)((f.At.Dot(u)-ulo)/(uhi-ulo)*cuts),0,cuts-1)).Select(r=>r.ToList()).ToList();
                if(runs.Count>1){if(ShowTurf)GD.Print(FormattableString.Invariant($"TURF SPLIT {key} {look.Parts} {want:0.00} into {runs.Count}"));foreach(var r in runs)waiting.Enqueue(r);continue;}
                if(ShowTurf)GD.Print(FormattableString.Invariant($"TURF SHORT {key} {look.Parts} {want:0.00}"));
            }
            float opens=g.Min(f=>f.From)-.24f,shuts=g.Max(f=>f.To);
            gaps.Add(new(){Look=look,At=u*((ulo+uhi)*.5f)+v*((vlo+vhi)*.5f)+Vector3.Up*.07f,Yaw=yaw,
                A=Math.Clamp((uhi-ulo)*.5f*look.Reach+.12f,look.Least,3.1f),B=Math.Clamp((vhi-vlo)*.5f*look.Reach+.12f,look.Least,2.6f),Opens=Math.Max(0,opens),Shuts=shuts});
        }
        return gaps;
    }
    void DressGap(Node3D root,Gap gap)
    {
        var look=gap.Look;var glow=new Color(look.Glow);var core=new Color(look.Core);bool small=Math.Max(gap.A,gap.B)<.5f;float reach=1.75f;
        var holder=gap.Holder=new Node3D{TopLevel=true};root.AddChild(holder);holder.GlobalTransform=new(new Basis(Vector3.Up,-gap.Yaw),gap.At);
        var bed=gap.Bed=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/enchanted_ground.gdshader")}.Worn();
        foreach(var (name,value) in new (string,Variant)[]{("mouth",(int)look.Mouth),("order",(int)look.Order),("glow",glow),("core",core),("soil",new Color(look.Soil)),("sides",look.Sides),("turn",look.Turn),("depth",look.Depth*Math.Min(1,.45f+.6f*Math.Min(gap.A,gap.B))),("seed",(float)(gap.Seed%61)+.37f),("stretch",new Vector2(gap.A,gap.B)),("reach",reach)})bed.SetShaderParameter(name,value);
        holder.AddChild(new MeshInstance3D{Mesh=new PlaneMesh{Size=Vector2.One*2},MaterialOverride=bed,Scale=new(gap.A*reach,1,gap.B*reach),CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,SortingOffset=-3});
        if(look.Shaft>0&&!small){
            var ray=gap.Ray=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/enchanted_shaft.gdshader")}.Worn();ray.SetShaderParameter("glow",glow);ray.SetShaderParameter("core",core);ray.SetShaderParameter("seed",(float)gap.Seed);ray.SetShaderParameter("strands",Math.Max(5,look.Sides*1.5f));
            holder.AddChild(gap.Light=new MeshInstance3D{Mesh=new CylinderMesh{TopRadius=1.16f,BottomRadius=.94f,Height=1,CapTop=false,CapBottom=false,RadialSegments=28,Rings=1},MaterialOverride=ray,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,SortingOffset=-2});
        }
        if(look.Kerb!=Kerb.None&&look.Count>0){
            var skin=gap.Skin=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/enchanted_flesh.gdshader")}.Worn();var stuff=new Color(look.Stuff??look.Soil);
            foreach(var (name,value) in new (string,Variant)[]{("base",stuff),("second",stuff.Lerp(glow,.22f)),("vein",glow),("heart",core),("grain",3f),("gloss",.45f),("metal",look.Metal),("craft",(int)look.Craft),("glow",glow),("core",core),("scale",look.Cells),("width",.062f),("power",.6f),("deep",.08f),("inner",.16f),("relief",.6f),("dull",.3f),("beat",4f),("seed",(float)gap.Seed),("way",new Vector3(0,0,1)),("source",Vector3.Zero),("span",1f),("charge",1.3f)})skin.SetShaderParameter(name,value);
            int n=small?Math.Min(5,look.Count):look.Count;gap.Ring=new(){TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=RimForm(look.Kerb),InstanceCount=n};
            for(int i=0;i<n;i++)gap.Ring.SetInstanceTransform(i,new(Basis.Identity.Scaled(Vector3.One*.001f),Vector3.Down));
            holder.AddChild(new MultiMeshInstance3D{Multimesh=gap.Ring,MaterialOverride=skin,ExtraCullMargin=3});
        }
        if(!small){
            var spark=new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,BlendMode=BaseMaterial3D.BlendModeEnum.Add,BillboardMode=BaseMaterial3D.BillboardModeEnum.Particles,AlbedoColor=glow.Lerp(core,.4f).Worn(),Transparency=BaseMaterial3D.TransparencyEnum.Alpha,VertexColorUseAsAlbedo=true,AlbedoTexture=Surfaces.Texture(Surface.Spark)};
            var fade=new Gradient{Colors=[new Color(1,1,1,0),Colors.White,new Color(1,1,1,0)],Offsets=[0,.2f,1]};
            holder.AddChild(gap.Motes=new CpuParticles3D{Amount=12,Lifetime=.8f,Mesh=new QuadMesh{Size=Vector2.One*.2f,Material=spark},Emitting=false,EmissionShape=CpuParticles3D.EmissionShapeEnum.Sphere,EmissionSphereRadius=1,Scale=Vector3.One,Direction=Vector3.Up,Spread=16,Gravity=new(0,.8f,0),InitialVelocityMin=.7f,InitialVelocityMax=1.9f,ScaleAmountMin=.4f,ScaleAmountMax=1.1f,ColorRamp=fade});
            gap.Motes.EmissionShape=CpuParticles3D.EmissionShapeEnum.Box;gap.Motes.EmissionBoxExtents=new(gap.A*.75f,.04f,gap.B*.75f);
        }
    }
    static float Settle(float x){x=Math.Clamp(x,0,1);float q=x-1;return 1+2.2f*q*q*q+1.2f*q*q;}
    void MoveGap(Gap gap,float now)
    {
        float t=now-gap.Opens,open=Math.Clamp(t/.3f,0,1),shut=Ease(now,gap.Shuts+.02f,gap.Shuts+.34f);bool alive=t>=0&&now<=gap.Shuts+.35f;gap.Holder!.Visible=alive;if(!alive)return;if(ShowTurf)TellTurf(gap,gap.Holder);
        gap.Bed!.SetShaderParameter("open",Settle(open));gap.Bed.SetShaderParameter("shut",shut);gap.Bed.SetShaderParameter("clock",now);
        // The light in the ground goes into the body that stands on it, and comes back out before the ground takes it again.
        float rest=Ease(now,gap.Opens+.4f,gap.Opens+.95f)*(1-Ease(now,gap.Shuts-.3f,gap.Shuts-.02f));gap.Bed.SetShaderParameter("rest",rest);
        var look=gap.Look;float flash=1+1.2f*MathF.Exp(-MathF.Abs(t-.2f)*7);
        if(gap.Light!=null){float h=(1.1f+.5f*Math.Min(gap.A,gap.B))*Settle(open)*(1-shut);gap.Light.Transform=new(Basis.Identity.Scaled(new(gap.A*.93f,Math.Max(.01f,h),gap.B*.93f)),Vector3.Up*(h*.5f));gap.Ray!.SetShaderParameter("clock",now);gap.Ray.SetShaderParameter("power",.62f*look.Shaft*flash*open*(1-shut)*(1-.55f*rest));}
        if(gap.Motes!=null)gap.Motes.Emitting=t>.05f&&shut<.4f;
        if(gap.Ring==null)return;
        gap.Skin!.SetShaderParameter("clock",now);gap.Skin.SetShaderParameter("power",.6f*(1-.4f*rest));gap.Skin.SetShaderParameter("spend",shut*1.3f);
        int n=gap.Ring.InstanceCount;float tall=look.Tall*Math.Clamp(.55f+.45f*MathF.Sqrt(gap.A*gap.B),.45f,1.35f);
        for(int i=0;i<n;i++){
            float r1=Frac(MathF.Sin(i*12.9898f+gap.Seed)*43758.5f),r2=Frac(r1*917.3f),a=(i+.34f*(r1-.5f))/n*MathF.Tau+gap.Seed;
            if(look.Poise==Poise.March)a+=now*.9f*look.Turn;
            float wait=look.Order switch{Order.Spiral=>.24f*i/n,Order.Unzip=>.24f*(.5f+.5f*MathF.Cos(a)),Order.Scatter=>.24f*r2,_=>.05f*r2};
            float up=Settle((t-.03f-wait)/.24f),down=Ease(now,gap.Shuts-.02f+wait*.5f,gap.Shuts+.2f+wait*.5f);up*=1-down;
            var outward=new Vector3(MathF.Cos(a)*gap.B,0,MathF.Sin(a)*gap.A).Normalized();float ring=look.Poise==Poise.Fold?1.02f:1.07f+.08f*r2;
            var spot=new Vector3(MathF.Cos(a)*gap.A*ring,0,MathF.Sin(a)*gap.B*ring);float size=tall*(.74f+.5f*r1);
            float lean=look.Poise switch{Poise.Fold=>Mathf.Lerp(-1.75f,.62f,up),Poise.Bow=>-.5f+.14f*MathF.Sin(now*4+i),Poise.Float=>.25f*MathF.Sin(now*3+i*2),Poise.March=>.16f,_=>.42f+.2f*r2};
            float lift=look.Poise switch{Poise.Fold=>-.02f-.2f*(1-Math.Min(1,up*3)),Poise.Float=>Mathf.Lerp(-size,.22f+.1f*MathF.Sin(now*4+i*1.7f),up),_=>-size*1.05f*(1-up)};
            var side=outward.Cross(Vector3.Up);var axis=new Basis(side,outward,Vector3.Up);axis=new Basis(side,-lean)*axis;
            if(look.Poise==Poise.Float)axis=new Basis(Vector3.Up,now*1.6f+i)*axis;
            gap.Ring.SetInstanceTransform(i,new(axis.Scaled(Vector3.One*Math.Max(.001f,size*(look.Poise==Poise.Fold?Math.Clamp(up*4,0,1):1))),spot+Vector3.Up*lift));
        }
    }
}
