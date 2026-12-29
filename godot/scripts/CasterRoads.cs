using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using War;
namespace ScrollsAndSlots;

// The way a caster takes during its cast: up to the foe and back, out to the middle, through the row, up into the air.
// It is laid over a finished cast. The cast's own code, its contact and its length stay as they are.
public partial class Valley
{
    enum Gait{Free,Run,Walk,Stand}
    enum Pace{Smooth,Gather,Settle,Even,Jump}
    enum Look{Foe,Way,Home}
    /// <summary>What the stop point is measured from: the first foe, the middle of the row, or a share of the way there.</summary>
    enum Goal{Foe,Row,Middle}
    /// <summary>One moment on the way. Along is 0 at home and 1 at the stop point. Side and Up are metres.</summary>
    readonly record struct Way(float T,float Along,float Side=0,float Up=0,float Pitch=0,float Turn=0,Gait Gait=Gait.Free,Pace Pace=Pace.Smooth,Look Look=Look.Foe);
    readonly record struct Act(float T,string Clip,float Rate=1.1f,float Blend=.1f);
    /// <summary>A mouth the caster goes down or comes up through.</summary>
    readonly record struct Door(float Along,float Side,float Opens,float Shuts,float Size,Turf Look);
    sealed record Road(Goal Goal,float Gap,params Way[] Ways)
    {
        /// <summary>The share of the way at which the spell forms. Null leaves it where it was built.</summary>
        public float? Forms;
        /// <summary>How high the caster is when the spell forms, for a breath that has to leave a mouth in the air.</summary>
        public float High;
        /// <summary>The body's own blow lands with the hit, rather than when the subject is let go.</summary>
        public bool Blow=true;
        /// <summary>The last moment that belongs to the hit. Only what follows is hurried at high battle speed.</summary>
        public float Last;
        public float Land=-1,Thud=.12f;
        public Act[] Acts=[];
        public Door[] Doors=[];
        /// <summary>Hides the body between two moments, for a caster that is between two places.</summary>
        public (float From,float To)[] Gone=[];
    }
    static readonly Dictionary<string,Road> Roads=[];
    static readonly bool StandStill=OS.GetCmdlineUserArgs().Contains("--stand-still");
    static string Bare(string key)=>key.StartsWith("retained:",StringComparison.Ordinal)?key[9..]:key;
    /// <summary>True when the caster leaves its place during a cast that was built to be thrown from it.</summary>
    public static bool Travels(string key)=>!StandStill&&Roads.ContainsKey(Bare(key));
    /// <summary>How the caster moves, for the timing line of a review film.</summary>
    public static string Moves(string key,bool runs)=>runs?"Close":!Travels(key)?"Stand":Roads[Bare(key)].Goal==Goal.Middle?"Middle":"Close";

    static void InstallRoads()
    {
        PlanRoads();
        foreach(var key in BookEffects.Keys.ToArray()){
            if(key.StartsWith("kind:")||key.StartsWith("rule:")||!Roads.TryGetValue(Bare(key),out var road))continue;
            var still=BookEffects[key];if(still.Mode==CastMode.Close)throw new InvalidOperationException(key+" already runs in");
            BookEffects[key]=still with{Build=(v,c)=>StandStill?still.Build(v,c):v.Travel(c,road,still.Build)};
        }
    }
    static partial void PlanRoads();
    /// <summary>A few studies choose their own builder when they are played, which leaves the wrapped one out. Their caster is moved here instead.</summary>
    public void TravelBeside(string key,Fighter who,int[] marks,Beat timing,float rate)
    {
        if(StandStill||key!="book:Vaeros"||marks.Length==0||!Places.ContainsKey(who.Id))return;
        Travel(NewCasting(who,marks,timing,rate,key),Roads[key],(_,c)=>{c.Beats(.64f,1.1f,1.96f,2.57f);return c.Contact;});
    }

    float Travel(Casting c,Road road,Func<Valley,Casting,float> build)
    {
        int id=c.Who.Id;var home=Places[id];var aim=road.Goal==Goal.Foe?Places[c.Marks[0]]:c.Centre;
        var way=(aim-home) with{Y=0};var ahead=way.Normalized();float gap=road.Gap+(c.Marks[0]==-1&&largeBoss?.85f:0);
        var stop=road.Goal==Goal.Middle?home+way*road.Gap:home+ahead*Math.Max(.4f,way.Length()-gap);var side=new Vector3(-ahead.Z,0,ahead.X);
        float release;
        if(road.Forms is {} share){
            var there=home.Lerp(stop,share)+Up*road.High+side*share*road.Ways.Last(w=>w.T<=c.Contact+.001f).Side;var self=Figures[id];c.Source=there;c.Line=(c.Centre-there) with{Y=c.Centre.Y-home.Y};
            // Some casts read the stored place and some read the body, so both stand there while it is built.
            Places[id]=there;self.Position=there;
            try{release=build(this,c);}finally{Places[id]=home;self.Position=home;}
        }else release=build(this,c);
        // Every moment goes through the cast's own clock, so body and subject stay together at any battle speed.
        float hit=c.Clock.Real(c.Contact),last=Math.Max(hit,c.Clock.Real(road.Last>0?road.Last:c.Contact+.1f));
        var times=road.Ways.Select(w=>c.Clock.Real(w.T)).ToArray();
        float room=Math.Max(last+.24f,c.Length*c.K+.1f);
        if(times[^1]>room){float all=times[^1];for(int i=0;i<times.Length;i++)if(times[i]>last)times[i]=last+(times[i]-last)*(room-last)/(all-last);}
        float Soon(float t){float at=c.Clock.Real(t);if(at<=last)return at;int i=Array.FindIndex(road.Ways,w=>w.T>=t);if(i<=0)return at;
            float a=road.Ways[i-1].T,b=road.Ways[i].T;return b-a<.001f?times[i]:Mathf.Lerp(times[i-1],times[i],Math.Clamp((t-a)/(b-a),0,1));}
        var figure=Figures[id];var body=figure.GetChild<Node3D>(0);float rest=body.Rotation.Y,stand=body.Position.Y,yaw=rest,before=0;
        string swing=weapons.ContainsKey(id)?"Attack1H":"AttackUnarmed";float rate=1.1f/Math.Max(c.K,.55f),clip=ClipLength(id,swing)/rate;
        float strikes=road.Blow?hit:c.Clock.Real(release),swingAt=Math.Max(0,strikes-.45f*clip);
        float leaves=times[Math.Max(0,Array.FindLastIndex(road.Ways,w=>w.T<=road.Last+.001f||w.T<=c.Contact+.001f))];
        var acts=new Queue<Act>(road.Acts.OrderBy(a=>a.T));
        var doors=road.Doors.Select((d,i)=>{
            var gap2=new Gap{Look=d.Look,At=home.Lerp(stop,d.Along)+side*d.Side+Vector3.Up*.07f,Yaw=0,A=d.Size,B=d.Size*.92f,Opens=Soon(d.Opens),Shuts=Soon(d.Shuts),Seed=11+i*7};
            var hold=new Node3D{Name="Caster's door",TopLevel=true};AddChild(hold);DressGap(hold,gap2);return (Gap:gap2,Hold:hold);}).ToArray();
        (Vector3 At,float Up,float Pitch,float Turn,int Leg) Pose(float now)
        {
            int i=Array.FindIndex(times,t=>t>=now);if(i<0)i=times.Length-1;if(i==0)i=Math.Min(1,times.Length-1);
            var a=road.Ways[Math.Max(0,i-1)];var b=road.Ways[i];float t0=times[Math.Max(0,i-1)],u=times[i]-t0<.0001f?1:Math.Clamp((now-t0)/(times[i]-t0),0,1);
            float s=b.Pace switch{Pace.Gather=>u*u,Pace.Settle=>1-(1-u)*(1-u),Pace.Even=>u,Pace.Jump=>u<1?0:1,_=>u*u*(3-2*u)};
            float along=Mathf.Lerp(a.Along,b.Along,s);var at=home.Lerp(stop,along);if(along>1)at=stop+(stop-home).Normalized()*((along-1)*way.Length());
            return (at+side*Mathf.Lerp(a.Side,b.Side,s),Mathf.Lerp(a.Up,b.Up,s),Mathf.Lerp(a.Pitch,b.Pitch,s),Mathf.Lerp(a.Turn,b.Turn,s),i);
        }
        void Step(float now)
        {
            if(!IsInstanceValid(figure)||!IsInstanceValid(body))return;
            float dt=Math.Max(0,now-before);before=now;var p=Pose(now);var leg=road.Ways[p.Leg];
            figure.Position=p.At;body.Position=body.Position with{Y=stand+p.Up};
            var next=Pose(now+.03f).At-p.At;next.Y=0;
            float want=leg.Look switch{Look.Way when next.Length()>.004f=>Heading(next),Look.Home when next.Length()>.004f=>Heading(home-p.At),Look.Way or Look.Home=>yaw,_=>Heading(((leg.Along>1.001f?ahead:aim-p.At)) with{Y=0})};
            if(now<times[0]+.001f&&p.At.DistanceTo(home)<.02f&&leg.Look==Look.Foe)want=rest;
            if(now>times[^1]-.16f*Math.Max(c.K,.4f))want=rest;
            yaw+=Mathf.Wrap(want-yaw,-Mathf.Pi,Mathf.Pi)*(1-MathF.Exp(-dt*15/Math.Max(c.K,.4f)));
            body.Rotation=new(0,yaw+Mathf.DegToRad(p.Turn),Mathf.DegToRad(p.Pitch));
            if(road.Gone.Length>0)figure.Visible=!road.Gone.Any(g=>now>=Soon(g.From)&&now<Soon(g.To));
            foreach(var d in doors)if(IsInstanceValid(d.Hold))MoveGap(d.Gap,now);
            if(!c.Who.Alive)return;
            while(acts.TryPeek(out var act)&&now>=Soon(act.T)){acts.Dequeue();Play(id,act.Clip,act.Rate/Math.Max(c.K,.55f),act.Blend);}
            // The strike has the body to itself from the wind-up until it leaves.
            if((now<swingAt||now>leaves)&&leg.Gait!=Gait.Free&&players.TryGetValue(id,out var player)){
                string name=leg.Gait switch{Gait.Run=>"Run",Gait.Walk=>"Walk",_=>"Stand"};
                if(!player.CurrentAnimation.ToString().EndsWith(name,StringComparison.OrdinalIgnoreCase))Play(id,name,leg.Gait==Gait.Stand?1:1.5f/Math.Max(c.K,.5f),.1f);
            }
        }
        float end=Math.Max(times[^1],doors.Select(d=>d.Gap.Shuts+.36f).Append(0).Max());
        var tween=figure.CreateTween();tween.TweenMethod(Callable.From<float>(Step),0f,end,end);
        tween.TweenCallback(Callable.From(()=>{
            foreach(var d in doors)if(IsInstanceValid(d.Hold))d.Hold.QueueFree();
            if(!IsInstanceValid(figure))return;figure.Position=home;body.Position=body.Position with{Y=stand};body.Rotation=new(0,rest,0);if(road.Gone.Length>0)figure.Visible=true;if(c.Who.Alive)Play(id,"Stand",1,.15f);
        }));
        if(road.Land>=0)Quake(c,road.Land,road.Thud,.3f);
        return road.Blow?c.Contact:release;
    }

    // Ways that several bodies can take. Every cast still says when, how far, how high and from which side.
    static void Go(string key,Road road)=>Roads.Add(key,road);
    static readonly Dictionary<int,float> HitAt=new(){[1]=.72f,[2]=1.05f,[3]=1.6f},EndAt=new(){[1]=1.3f,[2]=1.9f,[3]=2.7f};

    /// <summary>Backs away home with its face to the foe, for a long body that cannot turn on the spot.</summary>
    static Road Backs(Road road)=>road with{Ways=road.Ways.Select(w=>w.Look==Look.Home?w with{Look=Look.Foe}:w).ToArray()};
    /// <summary>Runs in and strikes. A side makes it come in on a curve.</summary>
    static Road Rush(int slot,float gap,float go=-1,float side=0,float stay=.3f,float turn=0){
        float hit=HitAt[slot],from=go<0?Math.Max(.02f,hit-.62f):go,near=hit-.1f,leave=hit+stay,back=Math.Min(EndAt[slot]+.05f,leave+.46f);
        return new(Goal.Foe,gap,new(from,0),new(Mathf.Lerp(from,near,.5f),.46f,side,Gait:Gait.Run,Pace:Pace.Gather,Look:Look.Way),new(near,1,Gait:Gait.Run,Pace:Pace.Settle),
            new(hit,1,Turn:turn),new(leave,1,Turn:turn),new(back,0,Turn:turn,Gait:Gait.Run,Look:Look.Home)){Last=leave};
    }
    /// <summary>Goes part of the way, waits there for its moment, then closes the rest.</summary>
    static Road Stalk(int slot,float gap,float share,float side,float go,float there,float dash,float stay=.32f,Gait gait=Gait.Run){
        float hit=HitAt[slot],leave=hit+stay,back=Math.Min(EndAt[slot]+.05f,leave+.52f);
        return new(Goal.Foe,gap,new(go,0),new(there,share,side,Gait:gait,Look:Look.Way),new(dash,share,side,Gait:Gait.Stand),new(hit-.08f,1,Gait:Gait.Run,Pace:Pace.Gather),
            new(hit,1),new(leave,1),new(back,0,Gait:Gait.Run,Look:Look.Home)){Last=leave};
    }
    /// <summary>Crouches, goes up and comes down on the hit.</summary>
    static Road Leap(int slot,float gap,float go,float lift,float run=0,float pitch=16,Goal goal=Goal.Foe,float stay=.34f){
        float hit=HitAt[slot],leave=hit+stay,back=Math.Min(EndAt[slot]+.05f,leave+.5f),off=go+(hit-go)*.34f,top=Mathf.Lerp(off,hit,.52f);
        return new(goal,gap,new(go,0),new(off,run,0,run>0?0:-.06f,Gait:run>0?Gait.Run:Gait.Free,Pace:Pace.Gather),new(top,Mathf.Lerp(run,1,.55f),0,lift,pitch,Pace:Pace.Settle),
            new(hit,1,0,0,-pitch*.7f,Pace:Pace.Gather),new(hit+.12f,1),new(leave,1),new(back,0,Gait:Gait.Run,Look:Look.Home)){Last=leave,Land=hit};
    }
    /// <summary>Runs straight through the foes, turns behind them and comes back round the side.</summary>
    static Road Charge(int slot,float go,float beyond,float side,Goal goal=Goal.Row,float back=0){
        float hit=HitAt[slot],past=hit+.26f,end=back>0?back:EndAt[slot]+.05f;
        return new(goal,.35f,new(go,0),new(hit,1,Gait:Gait.Run,Pace:Pace.Gather,Look:Look.Way),new(past,1+beyond,side*.35f,Gait:Gait.Run,Pace:Pace.Settle,Look:Look.Way),
            new(Mathf.Lerp(past,end,.5f),.55f,side,Gait:Gait.Run,Look:Look.Way),new(end,0,Gait:Gait.Run,Look:Look.Way)){Last=past};
    }
    /// <summary>Goes out to the middle, casts from there and goes home.</summary>
    static Road Out(int slot,float share,float go,float there,float stay=.3f,float side=0,Gait gait=Gait.Run,float forms=1){
        float leave=HitAt[slot]+stay;
        return new(Goal.Middle,share,new(go,0),new(there,1,side,Gait:gait,Look:Look.Way),new(leave,1,side),new(Math.Min(EndAt[slot]+.05f,leave+.5f),0,Gait:gait,Look:Look.Home)){Blow=false,Last=leave,Forms=forms};
    }
    /// <summary>Lifts off, hangs over the field while it breathes or strikes downward, and glides home facing the foe.</summary>
    static Road Hover(int slot,float share,float lift,float there,float dip=0,float side=0,float pitch=-14,float? forms=null,float stay=.3f,bool blow=false){
        float hit=HitAt[slot],leave=hit+stay;
        return new(Goal.Middle,share,new(.02f,0),new(there*.45f,.16f,side*.5f,lift*.72f,12,Gait:Gait.Run,Pace:Pace.Settle),new(there,1,side,lift,pitch,Gait:Gait.Run),
            new(hit,1.0f,side,lift-dip,pitch*1.5f),new(leave,1,side,lift-dip*.5f,pitch,Gait:Gait.Run),new(Math.Min(EndAt[slot]+.08f,leave+.6f),0,0,0,5,Gait:Gait.Run)){Blow=blow,Last=leave,Forms=forms};
    }
    /// <summary>Climbs, folds and comes down through the foe, then pulls out behind it and wheels home.</summary>
    static Road Swoop(int slot,float gap,float lift,float side,float go=.04f,Goal goal=Goal.Foe,float over=.3f){
        float hit=HitAt[slot],top=go+(hit-go)*.52f,end=EndAt[slot]+.08f;
        return new(goal,gap,new(go,0),new(top,.3f,side*.5f,lift,20,Gait:Gait.Run,Pace:Pace.Settle),new(hit,1,0,.12f,-30,Gait:Gait.Run,Pace:Pace.Gather),
            new(hit+.3f,1+over,side*.4f,lift*.7f,24,Gait:Gait.Run,Pace:Pace.Settle,Look:Look.Way),new(Mathf.Lerp(hit+.3f,end,.55f),.5f,side,lift*.55f,0,Gait:Gait.Run,Look:Look.Way),new(end,0,0,0,0,Gait:Gait.Run,Look:Look.Way)){Last=hit+.2f};
    }
    /// <summary>Goes down through one mouth and comes up through another beside the foe.</summary>
    static Road Burrow(int slot,float gap,float go,float up,float depth,Turf door,float size=1.05f,float stay=.34f,float side=0){
        float hit=HitAt[slot],leave=hit+stay,end=EndAt[slot]+.06f,mid=Mathf.Lerp(leave,end,.42f);
        return new(Goal.Foe,gap,new(go,0),new(go+.26f,0,0,-depth,-24,Pace:Pace.Gather),new(up,1,side,-depth,30,Pace:Pace.Even),new(up+.2f,1,side,.35f,18,Pace:Pace.Settle),new(hit,1,side,0),new(leave,1,side),
            new(mid,1,side,-depth,-20,Pace:Pace.Gather),new(mid+.03f,0,0,-depth,0,Pace:Pace.Jump),new(end,0,Pace:Pace.Settle)){Last=leave,
            Doors=[new(0,0,Math.Max(0,go-.1f),go+.34f,size,door),new(1,side,up-.12f,mid+.04f,size,door),new(0,0,mid-.12f,end-.02f,size,door)],Gone=[(go+.27f,up),(mid,mid+.03f)]};
    }
    /// <summary>Goes out in one ring of light and comes in through another.</summary>
    static Road Blink(int slot,float gap,float go,Turf door,Goal goal=Goal.Foe,float side=0,float size=.8f,float? forms=null,bool blow=true,float stay=.3f){
        float hit=HitAt[slot],leave=hit+stay,end=Math.Min(EndAt[slot]+.05f,leave+.34f);
        return new(goal,gap,new(go,0),new(go+.13f,0,0,.25f,Pace:Pace.Gather),new(go+.16f,1,side,.3f,Pace:Pace.Jump),new(go+.32f,1,side,Pace:Pace.Settle),new(leave,1,side),new(leave+.12f,1,side,.25f,Pace:Pace.Gather),
            new(leave+.15f,0,0,.3f,Pace:Pace.Jump),new(end,0,Pace:Pace.Settle)){Last=leave,Blow=blow,Forms=forms,Gone=[(go+.13f,go+.18f),(leave+.12f,leave+.17f)],
            Doors=[new(0,0,Math.Max(0,go-.1f),go+.2f,size,door),new(1,side,go,go+.44f,size,door),new(1,side,leave-.08f,leave+.2f,size,door),new(0,0,leave+.04f,end,size,door)]};
    }
}
