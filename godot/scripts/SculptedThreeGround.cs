using System.Runtime.CompilerServices;
using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Rule 1: whatever comes up out of the turf or goes back into it has a ground of its own, which opens first, reaches
// past it and closes last. The place, the size and the times are read from the object's own scripted path. What the
// ground is made of is chosen cast by cast in SculptedThreeGrounds.cs.
public enum ThreeBed{Fissure,Pool,Frost,Runes,Rift,Ember,Gale,Hatch,Drift,Fairy,Hive,Ossuary,Chalk}

public partial class Valley
{
    // What a scripted part was told to do: a carrier's place, turn and size, or every point of a moving skin.
    sealed record ThreePath(Func<float,Vector3>? At,Func<float,Basis>? Turn,Func<float,float>? Size,Func<float,float,float,Vector3>? Skin,float Start,float End);
    static readonly ConditionalWeakTable<Piece,ThreePath> ThreePaths=[];
    static void ThreeNote(Piece p,ThreePath path)=>ThreePaths.AddOrUpdate(p,path);
    static readonly bool ThreeBedLog=System.Environment.GetEnvironmentVariable("THREE_BEDS")=="1";
    // Ruljin's parts ride on the weapon and nothing comes out of the turf. Soro's river is the ground its stones roll up in.
    static readonly HashSet<string> ThreeHeldOnly=["book:Ruljin","book:Soro"];
    // Skins that are ground themselves: a furrow of snow, a pond that has just been spilt.
    // One object that opens out over the turf keeps to one ground.
    static readonly HashSet<string> ThreeOneGround=["book:Naruk","catalog:Sporeling:2:Spore Mist"];
    // Only the widest openings of these: their other parts dip near the turf without going through it.
    static readonly Dictionary<string,int> ThreeWidest=new(){["catalog:Void Terror:1:Gaze"]=2,["catalog:Mammoth:2:Bellow"]=1};
    static readonly HashSet<string> ThreeGroundSelf=["Snow roll","Duck pond"];
    readonly record struct ThreeSite(Vector2 At,float Reach,float From,float Till);

    // The box a carrier's solid parts fill, in the carrier's own frame.
    static Aabb? ThreeBulk(Sculpt f,Piece hub,ILookup<Piece?,Piece> riders)
    {
        Aabb? all=null;
        void Take(Piece p,Vector3 root)
        {
            if(!p.Unseen&&p.Blend==Blend.Solid){
                var e=p.Facing switch{Facing.VerticalSide=>new Vector3(0,0,-90),Facing.Flat=>new Vector3(90,0,0),Facing.Custom=>p.Euler,_=>Vector3.Zero};
                var rest=new Basis(SZ,Mathf.DegToRad(e.Z))*new Basis(SY,Mathf.DegToRad(e.Y))*new Basis(SX,Mathf.DegToRad(e.X));
                var box=p.Loft!=null?p.Loft.GetAabb():new Aabb(new(-p.Width*.5f,-p.Width*.5f,-p.Height*.5f),new(p.Width,p.Width,p.Height));
                for(int i=0;i<8;i++){var q=p.Origin-root+rest*(box.GetEndpoint(i)+p.Offset);all=all is {} a?a.Expand(q):new Aabb(q,Vector3.Zero);}
            }
            foreach(var r in riders[p])if(!ThreePaths.TryGetValue(r,out _))Take(r,root);
        }
        Take(hub,hub.Unseen?hub.Origin:hub.Origin);return all;
    }
    // Where and when the parts of a stage come out of the turf and go back into it. A part arrives when it first shows
    // above the floor with its foot on or under it, whether it is pushed up, grows there or is opened out there, and leaves
    // the same way. What only skims past, falls from the sky or hangs in the air has no ground here.
    // The parts that are out of the turf in the first tenth of a second, with how far out they are by then.
    readonly List<(Piece Part,Vector2 At,float High)> threeEarly=[];
    List<ThreeSite> ThreeCrossings(Sculpt f,float floor,float end)
    {
        threeEarly.Clear();const float step=.05f;var found=new List<ThreeSite>();var riders=f.Pieces.ToLookup(p=>p.Parent);int n=(int)(end/step)+1;
        foreach(var p in f.Pieces){
            if(ThreeGroundSelf.Contains(p.Name))continue;bool told=ThreePaths.TryGetValue(p,out var path);
            // A part with no script of its own stands where it was put, for as long as it was given.
            if(!told){if(p.Parent!=null||p.Unseen||p.Blend!=Blend.Solid||p.Kind==Shape.Beam||p.Animate!=null)continue;float until=p.EndAtDuration?p.StartAt+p.Duration:end;if(until-p.StartAt<.55f)continue;var spot=p;path=new(t=>spot.Path.Count>1&&spot.PathAt.Count==spot.Path.Count?ThreeOnPath(spot,t-spot.StartAt):spot.Origin,null,null,null,p.StartAt,until);}
            Aabb? bulk=path!.Skin==null?ThreeBulk(f,p,riders):null;if(path.Skin==null&&bulk==null)continue;
            var lo=new float[n];var hi=new float[n];var mid=new Vector2[n];var wide=new float[n];var longer=new Vector2[n];var up=new bool[n];float tallest=0,widest=0;
            for(int i=0;i<n;i++){
                float t=i*step;if(t<path.Start||t>path.End+.001f)continue;
                float x0=1e6f,x1=-1e6f,y0=1e6f,y1=-1e6f;lo[i]=1e6f;hi[i]=-1e6f;var seen=new List<Vector2>();var all=new List<Vector2>();void See(Vector3 q){all.Add(new(q.X,q.Y));if(MathF.Abs(q.Z-floor)<.8f)seen.Add(new(q.X,q.Y));lo[i]=MathF.Min(lo[i],q.Z);hi[i]=MathF.Max(hi[i],q.Z);}
                if(path.Skin is {} skin){
                    // A strip with no width yet has not appeared, however long its path is.
                    var net=new Vector3[7,9];float along=0,round=0;for(int a=0;a<=6;a++)for(int b=0;b<=8;b++){net[a,b]=skin(a/6f,b/8f,t);round=MathF.Max(round,net[a,b].DistanceTo(net[a,0]));along=MathF.Max(along,net[a,b].DistanceTo(net[0,b]));}
                    if(MathF.Min(along,round)<.02f)continue;foreach(var q in net)See(q);}
                else{float size=path.Size?.Invoke(t)??1;if(size<.06f)continue;var at=path.At!(t);var turn=(path.Turn?.Invoke(t)??Basis.Identity).Scaled(Vector3.One*size);var box=bulk!.Value;for(int k=0;k<45;k++)See(at+turn*(box.Position+box.Size*new Vector3(k%3*.5f,k/3%3*.5f,k/9*.25f)));}
                // Only the part that is at the turf needs a ground, so a tall thing that leans is judged by its foot.
                if(seen.Count<3)seen=all;foreach(var q in seen){x0=MathF.Min(x0,q.X);x1=MathF.Max(x1,q.X);y0=MathF.Min(y0,q.Y);y1=MathF.Max(y1,q.Y);}
                if(!float.IsFinite(lo[i]+hi[i]+x0+x1+y0+y1))continue;
                mid[i]=new((x0+x1)*.5f,(y0+y1)*.5f);wide[i]=(x1-x0+y1-y0)*.25f;
                // The way the footprint runs, for something much longer than it is deep.
                float xx=0,xy=0,yy=0;foreach(var q in seen){var d=q-mid[i];xx+=d.X*d.X;xy+=d.X*d.Y;yy+=d.Y*d.Y;}float ang=.5f*MathF.Atan2(2*xy,xx-yy);var way=new Vector2(MathF.Cos(ang),MathF.Sin(ang));var off=new Vector2(-way.Y,way.X);float L=seen.Max(q=>MathF.Abs((q-mid[i]).Dot(way))),W=seen.Max(q=>MathF.Abs((q-mid[i]).Dot(off)));longer[i]=L>1.45f&&L>1.7f*W?way*L:Vector2.Zero;if(longer[i]!=Vector2.Zero)wide[i]=MathF.Max(W,.45f);up[i]=hi[i]>floor+.12f&&hi[i]-lo[i]>.04f;tallest=MathF.Max(tallest,hi[i]-lo[i]);widest=MathF.Max(widest,wide[i]);
            }
            // Chips, drops and flat sheets of water or ice are not things that need somewhere to come from.
            if(tallest<.45f||widest<.24f&&tallest<1.1f)continue;
            for(int i=0;i<n;i++){
                if(!up[i])continue;int a=i,b=i;while(b+1<n&&up[b+1])b++;i=b;if(b-a<10)continue;
                float Wide(int from,int to){float w=0;for(int k=Math.Max(a,from);k<=Math.Min(b,to);k++)w=MathF.Max(w,wide[k]);return w;}
                bool born=lo.Skip(a).Take(4).Min()<floor+.3f,gone=lo.Skip(b-3).Take(4).Min()<floor+.3f;int settled=a;while(settled<Math.Min(b,a+8)&&lo[settled]<floor-.08f)settled++;int sinks=b;while(sinks>Math.Max(a,b-8)&&lo[sinks]<floor-.08f)sinks--;
                float first=Wide(a,a+5),last=Wide(b-5,b);
                if(born&&a<2)threeEarly.Add((p,mid[Math.Min(b,a+3)],MathF.Max(hi[a],MathF.Max(hi[a+1],hi[Math.Min(b,2)]))-floor));
                void Lay(int at,float reach,float from,float till)
                {
                    var run=longer[at];float L=run.Length();if(L<.1f){found.Add(new(mid[at],reach,from,till));return;}
                    int m=L>2.6f?3:2;for(int k=0;k<m;k++)found.Add(new(mid[at]+run*((k-(m-1)*.5f)*2f/m),MathF.Max(reach,L/m*.8f),from,till));
                }
                if(born&&gone&&mid[Math.Min(b,a+3)].DistanceTo(mid[Math.Max(a,b-3)])<MathF.Max(.7f,first*.7f)){Lay(Math.Min(b,a+3),MathF.Max(first,last),a*step,b*step);continue;}
                if(born)Lay(Math.Min(b,a+2),first,a*step,MathF.Max(a+3,settled)*step);
                if(gone)Lay(Math.Max(a,b-2),last,MathF.Min(b-3,sinks)*step,b*step);
            }
        }
        // Parts of one object share one ground.
        var sites=new List<ThreeSite>();
        foreach(var q in found.OrderByDescending(q=>q.Reach)){
            var s=new ThreeSite(q.At,Math.Clamp(q.Reach*1.12f+.3f,.75f,2.5f),q.From,q.Till);int k=sites.FindIndex(o=>o.At.DistanceTo(s.At)<MathF.Max(o.Reach,.9f)*.95f&&s.From<o.Till+.45f&&s.Till>o.From-.45f);
            if(k<0){sites.Add(s);continue;}
            var big=sites[k];sites[k]=new(big.At,MathF.Min(2.7f,MathF.Max(big.Reach,MathF.Min(big.At.DistanceTo(s.At)+s.Reach*.8f,big.Reach*1.25f))),MathF.Min(big.From,s.From),MathF.Max(big.Till,s.Till));
        }
        for(bool again=true;again;){again=false;for(int i=0;i<sites.Count&&!again;i++)for(int j=i+1;j<sites.Count&&!again;j++){var o=sites[i];var s=sites[j];if(o.At.DistanceTo(s.At)<.6f&&s.From<o.Till+.45f&&s.Till>o.From-.45f){sites[i]=new(o.At,MathF.Max(o.Reach,s.Reach),MathF.Min(o.From,s.From),MathF.Max(o.Till,s.Till));sites.RemoveAt(j);again=true;}}}
        // A splash or a chip that lands beside an opening which is already there, and stays, uses that one.
        sites.RemoveAll(q=>sites.Any(o=>o!=q&&o.Reach>=q.Reach*1.25f&&o.From<q.From-.1f&&o.Till>q.Till+.1f&&o.At.DistanceTo(q.At)<o.Reach+q.Reach*.6f));
        // Neighbouring grounds stay apart unless their own objects need the room.
        for(int i=0;i<sites.Count;i++){
            var s=sites[i];float near=99;foreach(var o in sites)if(o!=s&&o.At.DistanceTo(s.At)>.5f&&s.From<o.Till&&s.Till>o.From)near=MathF.Min(near,o.At.DistanceTo(s.At));
            float bare=(s.Reach-.3f)/1.12f;sites[i]=s with{Reach=Math.Clamp(MathF.Min(s.Reach,near*.62f),MathF.Min(1.6f,bare*1.02f+.1f),2.3f)};
        }
        return sites.OrderByDescending(s=>s.Reach).Take(10).ToList();
    }
    static Vector3 ThreeOnPath(Piece p,float local){for(int i=1;i<p.Path.Count;i++)if(local<p.PathAt[i])return p.Path[i-1].Lerp(p.Path[i],Math.Clamp((local-p.PathAt[i-1])/MathF.Max(.0001f,p.PathAt[i]-p.PathAt[i-1]),0,1));return p.Path[^1];}

    // Called once for each of my casts, straight after it is built.
    void ThreeGrounds(Casting c,string key)
    {
        if(ThreeHeldOnly.Contains(key))return;
        var f=c.Stages.FirstOrDefault(s=>s.Pieces.Any(p=>ThreePaths.TryGetValue(p,out _)))??c.Stages.FirstOrDefault();if(f==null)return;
        float floor=HcFoot(c,c.Who.Id).Z,end=MathF.Max(.5f,f.Length);var sites=ThreeCrossings(f,floor,end);
        if(ThreeOneGround.Contains(key)&&sites.Count>1){var main=sites.OrderBy(s=>s.From).ThenByDescending(s=>s.Reach).First();sites=[main with{Till=sites.Max(s=>s.Till)}];}
        if(ThreeWidest.TryGetValue(key,out int most)&&sites.Count>most)sites=sites.Take(most).ToList();
        // Something that was already coming up as the cast began waits under the turf until its ground is open.
        var held=new HashSet<Piece>();
        for(int i=0;i<sites.Count;i++){
            var s=sites[i];if(s.From>=.1f)continue;var own=threeEarly.Where(e=>e.At.DistanceTo(s.At)<s.Reach+.9f).ToList();if(own.Count==0)continue;
            float deep=own.Max(e=>e.High)+.15f;foreach(var e in own){if(!held.Add(e.Part))continue;var part=e.Part;var move=part.Animate;part.Animate=(q,local)=>{move?.Invoke(q,local);q.Node.Position-=SZ*(deep*(1-Ease(local+q.StartAt,.1f,.32f)));};}
            sites[i]=s with{From=.12f,Till=MathF.Max(s.Till,.38f)};
        }
        if(sites.Count==0){if(ThreeBedLog)GD.Print($"THREE BED {key} none");return;}
        if(!ThreeBedOf.TryGetValue(key,out var bed)){GD.Print($"THREE BED {key} MISSING");return;}
        var g=DrillFloor(c,sites.Max(s=>MathF.Max(s.Till+.12f,MathF.Min(s.Till+.3f,3.17f))));int n=0;
        foreach(var s in sites){float open=MathF.Max(0,s.From-.16f),shut=MathF.Max(s.Till+.1f,MathF.Min(s.Till+.28f,3.15f));if(ThreeBedLog)GD.Print($"THREE BED {key} {bed.Kind} at {s.At.X:0.0},{s.At.Y:0.0} reach {s.Reach:0.00} open {open:0.00} rise {s.From:0.00} sink {s.Till:0.00} end {end:0.00}");
            ThreeBedAt(c,g,bed.Kind,new Color(bed.Main),new Color(bed.Light),new Vector3(s.At.X,s.At.Y,floor),s.Reach,open,s.From,s.Till,shut,n++);}
    }

    void ThreeBedAt(Casting c,Sculpt g,ThreeBed kind,Color main,Color light,Vector3 at,float R,float open,float rise,float sink,float shut,int seed)
    {
        float life=shut-open,close=MathF.Min(.24f,(shut-sink)*.85f);var cam=HcCam(c);var x=SZ.Cross(cam);float G(float t)=>Ease(t,open,open+.16f)*(1-Ease(t,shut-close,shut));float Stir(float t)=>Crest(Math.Clamp((t-rise+.05f)/.4f,0,1))+Crest(Math.Clamp((t-sink+.3f)/.4f,0,1));
        Vector3 Out(float a)=>new(MathF.Cos(a),MathF.Sin(a),0);float Turn(int i)=>i*2.399f+seed;
        // A painted layer that opens from the middle and closes to it.
        Piece Sheet(string name,float span,Color tint,Surface surface,float alpha,float spin,float lift)
        {
            var p=g.Floor(name,at+SZ*lift,R*2*span,tint,surface,alpha);p.StartAt=open;p.Duration=life;p.EndAtDuration=true;p.FadeIn=.06f;p.FadeOut=MathF.Min(.12f,close);p.SpinDegreesPerSecond=spin;p.Sizes.AddRange([(0,.2f),(.15f,1.08f),(.24f,1),(MathF.Max(.25f,life-close),1),(MathF.Max(.3f,life),.12f)]);
            // Bright while something passes through, and low while it stands, so the object and the bodies stay the brightest things there.
            p.Animate=(q,local)=>{if(q.Blend==Blend.Additive)q.Material?.SetShaderParameter("alpha",alpha*(.3f+.42f*Math.Clamp(Stir(open+local),0,1)));};return p;
        }
        void Mouth(Color dark,float alpha=.92f){var p=Sheet("Ground mouth",1.12f,dark,Surface.Veil,alpha,0,.045f);p.Blend=Blend.Alpha;var q=Sheet("Ground heart",.78f,dark.Darkened(.35f),Surface.Veil,alpha,0,.05f);q.Blend=Blend.Alpha;}
        Piece Carry(string name,Func<float,Vector3> where,Func<float,Basis> pose,Func<float,float>? size=null){var h=g.Hub(name,Vector3.Zero);h.Animate=(p,t)=>{p.Node.Position=where(t);p.Node.Basis=pose(t).Scaled(Vector3.One*MathF.Max(.0001f,(t<open||t>shut?0:1)*(size?.Invoke(t)??G(t))));};return h;}
        Piece Put(Piece h,Piece p){On(p,h).Natural=true;return p;}
        // Passing through is an event: a ring and a breath of light as it comes and again as it goes.
        // Nothing of the ground is left on the last frame.
        float Left(float when,float full)=>MathF.Min(full,MathF.Max(.1f,3.06f-when));
        void Passing(Color ring,Surface wave){foreach(float when in new[]{rise,MathF.Max(rise+.3f,sink-.12f)}){Brief(g.Floor("Ground ring",at+SZ*.1f,R*2.7f,ring,wave,.95f),when,Left(when,.42f),.3f);Brief(g.Light("Ground breath",at+SZ*.35f+cam*(R*.6f),R*1.5f,ring,Surface.Starburst,.55f),when,.24f,.5f);}}
        void Motes(Color tone,int n,float tall,Shape shape=Shape.Sphere){foreach(float when in new[]{rise,MathF.Max(rise+.3f,sink-.1f)})for(int i=0;i<n;i++){int k=i;float a=Turn(i),born=when+.02f*(i%4);var bit=g.Add("Ground mote",shape,Vector3.Zero,.13f+.04f*(i%3),.13f+.05f*(i%3),i%2==0?tone:tone.Lightened(.35f),Surface.Mint);bit.Natural=true;bit.Animate=(p,t)=>{float q=(t-born)/Left(born,.42f);bool on=q>0&&q<1;p.Node.Position=at+Out(a)*(R*(.8f+.4f*q))+SZ*(tall*4*q*(1-q)*(.7f+.15f*(k%3))+.02f);p.Node.Basis=new Basis(Out(a),t*9+k).Scaled(Vector3.One*(on?1-.4f*q:.0001f));};}}
        switch(kind){
            case ThreeBed.Fissure:
                Mouth(new("1c0f0c"));Sheet("Hot stain",1.05f,main*.7f,Surface.Stud,.55f,0,.055f);Sheet("Cracks",1.42f,main,Surface.Fracture,1,0,.07f);Sheet("Bright cracks",1.12f,light,Surface.Fracture,.95f,0,.08f).Euler=default;
                for(int i=0;i<11;i++){int k=i;float a=i*MathF.Tau/11+.13f*(i%3)+seed,size=.34f+.1f*(i%3);var o=Out(a);var side=SZ.Cross(o);var h=Carry("Lifted clod",t=>at+o*(R*(1.0f+.07f*(k%2))+.1f*G(t))+SZ*(-.2f+.26f*G(t)+.06f*MathF.Sin(t*21+k)*Stir(t)),t=>new Basis(side,.75f*G(t)+.12f*(k%3))*new Basis(SZ,a+k*.4f));Put(h,g.Add("Clod earth",Shape.BevelBlock,Vector3.Zero,size*1.3f,size,new Color(i%2==0?"6b4630":"7d5438"),Surface.Mint));Put(h,g.Add("Clod turf",Shape.BevelBlock,SZ*(size*.48f),size*1.34f,size*.34f,new Color(i%2==0?"6f9a3e":"5c8a38"),Surface.Mint));}
                Passing(light,Surface.Wave);Motes(new("8a5e3e"),7,.8f,Shape.BevelBlock);break;
            case ThreeBed.Pool:
                Mouth(new("04101f"),.95f);Sheet("Deep glow",1.12f,main*.6f,Surface.Stud,.6f,0,.055f);Sheet("Whirl",1.3f,light,Surface.Accretion,.85f,-85,.07f);Sheet("Shore",1.12f,main,Surface.Wave,.75f,26,.08f);
                for(float t=open+.1f;t<shut-.45f;t+=.36f)Brief(g.Floor("Ripple",at+SZ*.09f,R*2.9f,light,Surface.Wave,.75f),t,.62f,.25f);
                ThreeLoft(g,"Water lip",44,5,(u,v,t)=>{float a=u*MathF.Tau,q=G(t);float w=.1f+.05f*MathF.Sin(a*5-t*9)+.16f*Stir(t);return at+Out(a)*(R*q*(.84f+.3f*v)+.01f)+SZ*(.03f+(w+.1f)*q*MathF.Sin(v*MathF.PI));},ThreeMatter(main.Darkened(.35f),main,Colors.White,.94f,.35f,new(16,3),new(2,1),.68f),open,shut,0,0);
                Passing(light,Surface.Wave);Motes(light,9,1.15f);break;
            case ThreeBed.Frost:
                Mouth(new("0b2440"),.85f);Sheet("Cold glow",1.15f,main*.6f,Surface.Stud,.6f,0,.055f);Sheet("Ice cracks",1.45f,light,Surface.Fracture,1,0,.07f);Sheet("Rime",1.18f,main,Surface.Wave,.7f,9,.08f);
                for(int i=0;i<13;i++){int k=i;float a=i*MathF.Tau/13+.1f*(i%2)+seed,tall=.42f+.24f*(i%3);var o=Out(a);var lean=(SZ+o*(.45f+.2f*(i%2))).Normalized();float late=.012f*i;var h=Carry("Rime crystal",t=>at+o*(R*(.98f+.08f*(k%2)))-SZ*.06f,t=>HcTurnTo(SZ,lean),t=>Ease(t,open+late,open+late+.16f)*(1-Ease(t,shut-.26f+late*.5f,shut-.04f))*(1+.12f*Stir(t)));Put(h,ThreeSpun(g,"Crystal",Vector3.Zero,SZ,[(.13f,-.05f),(.17f,tall*.45f),(.07f,tall*.82f),(0,tall)],6,i%2==0?main.Lightened(.25f):light,Surface.Mint));}
                Passing(light,Surface.Wave);Motes(light,8,.9f,Shape.BevelBlock);break;
            case ThreeBed.Runes:
                Mouth(new("120f2c"),.88f);Sheet("Seal glow",1.1f,main*.7f,Surface.Stud,.65f,0,.055f);Sheet("Seal",.98f,light,Surface.ThunderSigil,.8f,38,.07f);
                foreach(var (r,s,w) in new[]{(1.1f,.7f,.085f),(.8f,-1.1f,.06f)}){var h=Carry("Seal ring",t=>at+SZ*(.09f+.12f*Stir(t)*(s>0?1:.6f)),t=>new Basis(SZ,t*s));float q=R*r;Put(h,ThreeSpun(g,"Ring band",Vector3.Zero,SZ,[(q-w,-.03f),(q+w,-.03f),(q+w,.05f),(q-w,.05f),(q-w,-.03f)],40,main,Surface.Mint));for(int i=0;i<(s>0?8:5);i++){float a=i*MathF.Tau/(s>0?8:5);var o=Out(a);Put(h,ThreeSlab(g,"Seal mark",o*q+SZ*.06f,SZ.Cross(o),o,i%2==0?[new(-.13f,-.16f),new(.13f,-.16f),new(0,.2f)]:[new(0,-.2f),new(.14f,0),new(0,.2f),new(-.14f,0)],.08f,light,Surface.Mint,.02f));}}
                ThreeLoft(g,"Seal light",36,6,(u,v,t)=>{float a=u*MathF.Tau,q=G(t);return at+Out(a)*(R*.98f*q*(1+.05f*v)+.01f)+SZ*(.05f+v*(.22f+.5f*Stir(t))*q*(1+.05f*MathF.Sin(a*8+t*8)));},ThreeMatter(main,light,Colors.White,.3f,.8f,new(18,1),new(1,-1),.7f,0,.75f,0,.6f,0),open,shut,0,0);
                Passing(light,Surface.Wave);Motes(light,7,1.2f);break;
            case ThreeBed.Rift:
                Mouth(new("05020c"),.98f);Sheet("Rift glow",1.22f,main*.7f,Surface.Stud,.6f,0,.055f);Sheet("Rift whirl",1.12f,light,Surface.Accretion,.8f,120,.07f);Sheet("Rift edge",1.35f,main,Surface.Corona,.55f,-30,.075f);
                for(int i=0;i<10;i++){int k=i;float a=i*MathF.Tau/10+seed*.7f,tall=.45f+.22f*(i%3);var o=Out(a);var side=SZ.Cross(o);ThreeTube(g,"Rift tongue",9,6,(u,t)=>at+o*(R*G(t)*(1.12f-.42f*u*u))+side*((.18f*MathF.Sin(t*5+k)+.3f)*u*u)+SZ*(-.04f+tall*MathF.Sin(u*2.2f)*G(t)*(1+.5f*Stir(t))),(u,t)=>.13f*(1-u*.93f)*G(t)+.0005f,ThreeMatter(new("0a0416"),main.Darkened(.25f),light,1,.3f,new(2,5),new(0,-2),.72f),open,shut,0,0);}
                Passing(light,Surface.Corona);Motes(main,8,1.0f);break;
            case ThreeBed.Ember:
                Mouth(new("1a0805"));Sheet("Coal bed",1.02f,main,Surface.Stud,.8f,0,.055f);Sheet("Burning cracks",1.36f,main,Surface.Fracture,1,0,.07f);Sheet("White cracks",.95f,light,Surface.Fracture,.9f,0,.08f);
                for(int i=0;i<11;i++){int k=i;float a=i*MathF.Tau/11+seed;var o=Out(a);ThreeTube(g,"Ground flame",10,7,(u,t)=>at+o*(R*G(t)*(1.04f-.12f*u))+SZ*(u*(.28f+.14f*(k%3)+.6f*Stir(t))*G(t))+SZ.Cross(o)*(.12f*MathF.Sin(u*5-t*15+k)*u),(u,t)=>(.035f+.17f*MathF.Sin(MathF.PI*Math.Clamp(.16f+.8f*u,0,1))*(1-.45f*u))*G(t)+.0005f,ThreeMatter(main.Darkened(.35f),k%2==0?main:main.Lerp(light,.45f),light,.96f,1,new(2,4),new(0,-4),.64f,0,0,0,0,0),open,shut,0,0);if(i%2==0){var h=Carry("Ring coal",_=>at+o*(R*1.0f)+SZ*.02f,_=>new Basis(o,k));Put(h,g.Add("Coal",Shape.BevelBlock,Vector3.Zero,.3f,.26f,new Color(i%4==0?"3a1a1c":"5a2a22"),Surface.Mint));}}
                Passing(light,Surface.Wave);Motes(light,9,1.3f);break;
            case ThreeBed.Gale:
                Mouth(new("0c2418"),.72f);Sheet("Draught glow",1.15f,main*.55f,Surface.Stud,.5f,0,.055f);Sheet("Pressed grass",1.42f,main,Surface.Slipstream,.7f,-150,.07f);Sheet("Whirl",1.2f,light,Surface.Accretion,.8f,-210,.08f);
                for(int i=0;i<3;i++){int k=i;ThreeLoft(g,"Wind coil",30,4,(u,v,t)=>{float q=G(t),a=k*MathF.Tau/3-t*7+u*2.6f;float w=.13f*MathF.Sin(MathF.PI*u)*q;return at+Out(a)*(R*q*(1.18f-.5f*u)+w*(v-.5f)*.6f+.01f)+SZ*(.08f+(.12f+.75f*u*(.35f+Stir(t)))*q+(v-.5f)*w*2);},ThreeMatter(main,light,Colors.White,.88f,.5f,new(9,2),new(4,0),.66f),open,shut,0,0);}
                for(int i=0;i<12;i++){int k=i;float a=Turn(i),h0=.1f+.12f*(i%4);var blade=Carry("Blown grass",t=>at+Out(a-t*(5.5f+.4f*(k%3)))*(R*(1.05f+.1f*(k%3))*G(t)+.01f)+SZ*((h0+.35f*Stir(t))*G(t)),t=>new Basis(SZ,a-t*5.5f)*new Basis(SX,t*8+k));Put(blade,ThreeSlab(g,"Grass blade",Vector3.Zero,SY,SX,[new(-.2f,-.02f),new(0,-.05f),new(.24f,0),new(0,.05f),new(-.2f,.02f)],.03f,new Color(i%2==0?"8fcf5a":"5fa544"),Surface.Mint,.01f));}
                Passing(light,Surface.Slipstream);break;
            case ThreeBed.Hatch:
                Mouth(new("0c0b18"),.97f);Sheet("Lamp below",.9f,main*.8f,Surface.Stud,.85f,0,.055f);Sheet("Gear light",1.3f,light,Surface.Sundial,.55f,40,.07f);
                var cog=Carry("Hatch cog",_=>at+SZ*.07f,t=>new Basis(SZ,.9f*Ease(t,open,open+.24f)-.9f*Ease(t,shut-.26f,shut)+.1f*seed),t=>Ease(t,open,open+.1f)*(1-Ease(t,shut-.08f,shut)));float cr=R*1.04f;Put(cog,ThreeSpun(g,"Hatch rim",Vector3.Zero,SZ,[(cr-.13f,-.05f),(cr+.13f,-.05f),(cr+.13f,.07f),(cr-.05f,.12f),(cr-.13f,.06f),(cr-.13f,-.05f)],40,main,Surface.Mint));for(int i=0;i<16;i++){var o=Out(i*MathF.Tau/16);Put(cog,ThreeSlab(g,"Hatch tooth",o*(cr+.2f),SZ.Cross(o),o,[new(-.12f,-.1f),new(.12f,-.1f),new(.07f,.12f),new(-.07f,.12f)],.13f,main,Surface.Mint,.02f));if(i%2==0)Put(cog,g.Ovoid("Hatch rivet",o*cr+SZ*.1f,SZ,.13f,.1f,light,Surface.Mint));}
                // Eight steel leaves swing back under the rim and swing shut again when it is over.
                for(int i=0;i<8;i++){int k=i;float a=i*MathF.Tau/8;var o=Out(a);var leaf=Carry("Hatch leaf",t=>at+o*(R*.96f)+SZ*(.035f+.004f*(k%2)),t=>new Basis(SZ,a+1.18f*Ease(t,open+.03f,open+.16f)*(1-Ease(t,shut-.25f,shut-.09f))),t=>t>open&&t<shut-.02f?Ease(t,open,open+.05f):0);float q=R*.98f;Put(leaf,ThreeSlab(g,"Iris leaf",Vector3.Zero,SX,SY,[new(0,-.08f),new(-q*.55f,-q*.2f),new(-q,0),new(-q*.62f,q*.4f),new(0,q*.34f)],.035f,new Color(i%2==0?"8e9bc4":"a9b5da"),Surface.Mint,.01f));}
                Passing(light,Surface.Wave);Motes(light,6,.9f);break;
            case ThreeBed.Drift:
                Mouth(main.Darkened(.72f),.85f);Sheet("Drift glow",1.12f,light*.5f,Surface.Stud,.5f,0,.055f);Sheet("Drift swirl",1.4f,light,Surface.Slipstream,.65f,-70,.07f);
                for(int i=0;i<17;i++){int k=i;float a=i*MathF.Tau/17+.11f*MathF.Sin(i*2.3f)+seed,fat=.24f+.11f*(.5f+.5f*MathF.Sin(i*3.7f+seed))+.05f*R;ThreePuff(g,"Drift heap",t=>at+Out(a)*(R*(.94f+.13f*MathF.Sin(k*4.1f))*(.35f+.65f*G(t)))+SZ*(-.12f+.12f*G(t)+.1f*Stir(t)),t=>fat*G(t)*(1+.18f*Stir(t))+.001f,k*1.9f+seed,ThreeReek(main.Darkened(.38f),main.Darkened(.06f),light.Lerp(Colors.White,.5f)),open,shut);}
                for(int i=0;i<10;i++){int k=i;float a=Turn(i),born=(i%2==0?rise:MathF.Max(rise+.3f,sink-.15f))+.02f*i*.5f;ThreePuff(g,"Drift puff",t=>at+Out(a)*(R*(1+.7f*MathF.Max(0,t-born)))+SZ*(.1f+1.0f*MathF.Max(0,t-born)-1.6f*MathF.Pow(MathF.Max(0,t-born),2)),t=>(.2f+.06f*(k%3))*Ease(t,born,born+.06f)*(1-Ease(t,born+.2f,born+.42f))+.001f,k*1.9f,ThreeReek(main.Darkened(.15f),main,light),born,MathF.Min(shut+.02f,born+.43f));}
                Passing(light,Surface.Wave);break;
            case ThreeBed.Fairy:
                Mouth(new("120c18"),.82f);Sheet("Soil glow",1.12f,main*.6f,Surface.Stud,.55f,0,.055f);Sheet("Root web",1.36f,light,Surface.Web,.75f,0,.07f);Sheet("Fairy round",1.2f,main,Surface.Wave,.7f,18,.08f);
                for(int i=0;i<11;i++){int k=i;float a=i*MathF.Tau/11+.12f*(i%3)+seed,tall=.34f+.16f*(i%3),late=.015f*i;var o=Out(a);var lean=(SZ+o*.28f).Normalized();var h=Carry("Ring mushroom",_=>at+o*(R*(1+.09f*(k%2)))-SZ*.03f,t=>HcTurnTo(SZ,lean)*new Basis(SX,.13f*MathF.Sin(t*9+k)),t=>Ease(t,open+late,open+late+.17f)*(1+.18f*Crest(Math.Clamp((t-open-late-.1f)/.2f,0,1)))*(1-Ease(t,shut-.26f,shut-.05f+late*.3f)));Put(h,ThreeSpun(g,"Mushroom foot",Vector3.Zero,SZ,[(.09f,0),(.06f,tall*.5f),(.08f,tall)],9,new Color("fff0d2"),Surface.Mint));Put(h,ThreeSpun(g,"Mushroom cap",SZ*(tall*.88f),SZ,[(.05f,0),(.22f,-.02f),(.25f,.05f),(.17f,.17f),(0,.23f)],14,i%3==0?light:main,Surface.Mint));for(int j=0;j<3;j++){float b=j*2.1f+k;Put(h,g.Ovoid("Cap spot",Out(b)*.14f+SZ*(tall*.88f+.15f),SZ,.085f,.06f,Colors.White,Surface.Mint));}}
                Passing(light,Surface.Wave);Motes(light,8,1.2f);break;
            case ThreeBed.Hive:
                Mouth(new("150a08"),.95f);Sheet("Royal glow",1.05f,main*.75f,Surface.Stud,.7f,0,.055f);Sheet("Resin",1.05f,light,Surface.Accretion,.8f,60,.07f);Sheet("Comb",1.3f,main,Surface.Web,.65f,0,.075f);
                for(int i=0;i<9;i++){int k=i;float a=i*MathF.Tau/9+seed;var o=Out(a);var side=SZ.Cross(o);var h=Carry("Hive lip",t=>at+o*(R*.98f)-SZ*.05f,t=>new Basis(side,-1.0f+1.55f*G(t)+.12f*MathF.Sin(t*13+k)*Stir(t)),t=>MathF.Min(1,G(t)*2));float w=R*.36f;Put(h,ThreeSlab(g,"Chitin plate",SZ*.24f,side,SZ,[new(-w,-.26f),new(w,-.26f),new(w*.7f,.16f),new(0,.46f),new(-w*.7f,.16f)],.12f,new Color(i%2==0?"5b3a78":"6f4a8e"),Surface.Mint,.04f));Put(h,ThreeSpun(g,"Lip spike",SZ*.6f,(SZ+o*.35f).Normalized(),[(.09f,-.08f),(.07f,.08f),(0,.34f)],7,light,Surface.Mint));}
                Passing(light,Surface.Web);Motes(light,8,1.0f);break;
            case ThreeBed.Ossuary:
                Mouth(new("07100c"),.95f);Sheet("Soul glow",1.12f,main*.65f,Surface.Stud,.6f,0,.055f);Sheet("Soul whirl",1.2f,light,Surface.Accretion,.8f,-60,.07f);Sheet("Grave cracks",1.36f,main,Surface.Fracture,.85f,0,.075f);
                for(int i=0;i<10;i++){int k=i;float a=i*MathF.Tau/10+seed,tall=.62f+.2f*(i%3);var o=Out(a);var side=SZ.Cross(o);var h=Carry("Grave rib",_=>at+o*(R*1.02f)-SZ*.08f,t=>new Basis(side,-.9f+1.15f*G(t)+.09f*MathF.Sin(t*11+k)*(.4f+Stir(t))),t=>MathF.Min(1,G(t)*1.6f));Vector3 Rib(float u)=>SZ*(tall*u)-o*(.38f*u*u);for(int j=0;j<4;j++)Put(h,g.Limb("Rib bone",Rib(j/4f),Rib((j+1.12f)/4),.16f*(1-.2f*j),new Color(j%2==0?"efe2c4":"dccaa4"),Surface.Mint));Put(h,g.Ovoid("Rib knuckle",Vector3.Zero,SZ,.24f,.2f,new Color("fff3da"),Surface.Mint));}
                for(int i=0;i<4;i++){int k=i;ThreeTube(g,"Grave breath",14,6,(u,t)=>at+Out(k*MathF.PI*.5f-t*2.4f+u*1.8f)*(R*G(t)*(.9f-.45f*u)+.01f)+SZ*(.1f+(.3f+.7f*Stir(t))*u),(u,t)=>.12f*MathF.Sin(MathF.PI*u)*G(t)+.0005f,ThreeMatter(main.Darkened(.3f),main,light,.7f,.7f,new(2,4),new(0,-2),.66f,0,0,0,.5f,0),open,shut,0,0);}
                Passing(light,Surface.Wave);break;
            default:
                Mouth(new("170b1a"),.85f);Sheet("Chalk glow",1.1f,main*.6f,Surface.Stud,.55f,0,.055f);Sheet("Chalk sigil",1.12f,light,Surface.ThunderSigil,.95f,0,.07f);Sheet("Chalk round",1.3f,Colors.White,Surface.Wave,.8f,0,.08f);
                for(int i=0;i<8;i++){int k=i;float a=i*MathF.PI/4+seed*.4f;var o=Out(a);var h=Carry("Chalk stroke",_=>at+SZ*.075f,_=>Basis.Identity);Put(h,g.Limb("Chalk line",o*(R*.62f),o*(R*1.12f),.075f,Colors.White,Surface.Mint));foreach(float e in new[]{-1f,1f})Put(h,g.Limb("Chalk hook",o*(R*1.12f),Out(a+.2f*e)*(R*.95f),.065f,light.Lightened(.4f),Surface.Mint));
                    if(i%2!=0)continue;var candle=Carry("Ring candle",_=>at+Out(a+.39f)*(R*1.08f),_=>Basis.Identity);Put(candle,ThreeSpun(g,"Candle wax",Vector3.Zero,SZ,[(.17f,0),(.14f,.06f),(.12f,.42f),(.09f,.48f),(0,.46f)],10,i%4==0?main:new Color("fff0cf"),Surface.Mint));ThreeTube(g,"Candle flame",8,6,(u,t)=>at+Out(a+.39f)*(R*1.08f*G(t))+SZ*((.46f+.34f*u*(1+.6f*Stir(t)))*G(t))+x*(.05f*MathF.Sin(t*17+k)*u),(u,t)=>.085f*MathF.Sin(MathF.PI*Math.Clamp(.16f+.8f*u,0,1))*G(t)+.0005f,ThreeMatter(new("d8501a"),new("ffa02a"),new("fff3c4"),.96f,1,new(1,3),new(0,-3),.6f,0,0,0,0,0),open,shut,0,0);}
                Passing(light,Surface.Wave);Motes(light,7,1.1f);break;
        }
    }
}
