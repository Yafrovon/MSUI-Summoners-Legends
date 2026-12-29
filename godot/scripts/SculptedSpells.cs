using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Signatures built from modelled, painted parts in the manner of the Spell
// Workshop. Each has one subject that can be named in a word. It arrives,
// stands formed for a beat, acts once and leaves an aftermath. Visuals only:
// the combat log decides the hits. Times are 1x turn seconds.
public partial class Valley
{
    static readonly Vector3 SX=new(1,0,0),SY=new(0,1,0),SZ=new(0,0,1);
    static Color Rgb(float r,float g,float b)=>new(r,g,b);

    // How a rebuilt cast is staged. Stand: the caster stays put and the cast runs on
    // its own clock. Close: the caster runs in as before and the stage rides the hit.
    public enum CastMode{Stand,Close}
    // One rebuilt cast. Weight is how hard its hit shakes the view, from 0 for a
    // gentle heal to about 0.3 for the heaviest landing.
    sealed record Sculptor(string Key,string Subject,Func<Valley,Casting,float> Build,float Weight,CastMode Mode=CastMode.Stand);

    // Keys: "kind:N" is family N's original signature. "kind:N:0" is its own basic, "kind:N:1:Rule" one of its
    // second skills and "kind:N:2:Rule" one of its alternate signatures. "rule:T" and "basic:Name" are the older
    // casts shared by rule, which a family uses until its own is built or when it has taken one over. "boss:M"
    // or "boss:M:slot" is a named boss's move.
    static readonly Dictionary<string,Sculptor> Sculptors=
        new[]{SliceTable(),BasicsTable(),FourthsTable(),Support0Table(),Support1Table(),Support2Table(),Support3Table(),Support4Table(),CastsATable(),CastsBTable(),CastsCTable(),CastsDTable(),HandCasts00Table(),HandCasts01Table(),HandCasts02Table(),HandCasts03Table(),HandCasts04Table(),HandCasts05Table(),HandCasts06Table(),HandCasts07Table(),HandCasts08Table(),HandCasts09Table(),HandCasts10Table(),HandCasts11Table(),HandCasts12Table(),HandCasts13Table(),HandCasts14Table(),HandCasts15Table(),HandCasts16Table(),HandCasts17Table(),HandCasts18Table(),HandCasts19Table(),HandCasts20Table(),HandCasts21Table(),HandCasts22Table(),HandCasts23Table(),Kinds10Table(),Kinds1Table(),Kinds2Table(),Kinds3Table(),Kinds4Table(),Kinds5Table(),Kinds6Table(),Kinds7Table(),Kinds8Table(),Kinds9Table(),Moves00Table(),Moves01Table(),Moves02Table(),Moves03Table(),Moves04Table(),Moves05Table(),Moves06Table(),Moves07Table(),Moves08Table(),Moves09Table(),Moves10Table(),Moves11Table(),Moves12Table(),Moves13Table(),Moves14Table(),Moves15Table(),Moves16Table(),Moves17Table(),Moves18Table(),Moves19Table(),Moves20Table(),Moves21Table(),Moves22Table(),Moves23Table(),Moves24Table(),Moves25Table(),Moves26Table(),Moves27Table(),Moves28Table(),Moves29Table(),Moves30Table(),Moves31Table(),Moves32Table(),RulesATable(),RulesBTable(),SecondsATable(),SecondsBTable(),SecondsCTable(),SecondsDTable()}.SelectMany(t=>t).ToDictionary(x=>x.Key);
    public static IEnumerable<string> SculptedKeys=>Sculptors.Keys;
    public static School? ToneAs;
    public static string CastKey(Fighter f,int slot)
    {
        if(NativeBoss(f))return slot==2?$"boss:{f.Model}":$"boss:{f.Model}:{slot}";
        string own=slot is 0 or 3?$"kind:{f.Kind}:{slot}":$"kind:{f.Kind}:{slot}:{(slot==1?f.Second:f.Signature)}";
        if(Sculptors.ContainsKey(own))return own;
        // A fourth skill without a cast of its own would play the signature's.
        if(slot==3)slot=2;
        // A support-package move without a cast of its own borrows the nearest older shared cast for now.
        if(slot>0&&StandIns.TryGetValue(slot==1?f.Second:f.Signature,out var borrowed))return "rule:"+borrowed;
        return slot==0?"basic:"+f.Skill(0):slot==1||f.Alternate(2)?"rule:"+(slot==1?f.Second:f.Signature):"kind:"+f.Kind;
    }
    /// <summary>Stand-ins, not designs: each of these sixteen moves is owed a cast of its own in every family that has it.</summary>
    static readonly Dictionary<Technique,Technique> StandIns=new(){
        [Technique.Embolden]=Technique.Howl,[Technique.Aegis]=Technique.Guard,[Technique.Riposte]=Technique.Rally,
        [Technique.Mirror]=Technique.Shield,[Technique.Quicken]=Technique.Roar,[Technique.Prolong]=Technique.Mend,
        [Technique.Dazzle]=Technique.Bash,[Technique.Brand]=Technique.Strip,[Technique.Hush]=Technique.Plague,
        [Technique.StandFast]=Technique.Haven,[Technique.SoulWard]=Technique.Revive,[Technique.WarSong]=Technique.Renew,
        [Technique.Sanctum]=Technique.Haven,[Technique.TimeBomb]=Technique.Meteor,[Technique.Forget]=Technique.Execute,
        [Technique.Thieve]=Technique.DrainLife};
    /// <summary>Whether a move still plays a borrowed cast.</summary>
    public static bool Borrowed(Fighter f,int slot)=>slot is 1 or 2&&!NativeBoss(f)&&StandIns.ContainsKey(slot==1?f.Second:f.Signature)&&
        !Sculptors.ContainsKey($"kind:{f.Kind}:{slot}:{(slot==1?f.Second:f.Signature)}");
    static Sculptor? Sculpted(Fighter f,int slot)=>Sculptors.GetValueOrDefault(CastKey(f,slot));
    /// <summary>The subject of a rebuilt cast, or null while it still uses the older light-only kind.</summary>
    public static string? Subject(Fighter f,int slot)=>Sculpted(f,slot)?.Subject;
    /// <summary>The declared shake of a rebuilt cast's hit, or null for an older cast.</summary>
    public static float? Weight(Fighter f,int slot)=>Sculpted(f,slot)?.Weight;

    static Sculptor[] SliceTable()=>[
        new("kind:0","axe",(v,c)=>v.Worldsplitter(c),.26f),
        new("kind:22","dice",(v,c)=>v.SnakeEyes(c),.09f),
        new("kind:4","wolf",(v,c)=>v.MoonRush(c),.16f),
        new("kind:6","conch",(v,c)=>v.RainSong(c),0),
        new("kind:12","paw",(v,c)=>v.WildHunt(c),.17f,CastMode.Close),
        new("kind:11","ribcage",(v,c)=>v.LastStand(c),.2f),
        new("boss:3222","chalice",(v,c)=>v.HauntedFeast(c),.1f),
        new("boss:2353","moon",(v,c)=>v.ArugalsCurse(c),.22f),
        new("kind:17","clam",(v,c)=>v.TideOfLife(c),0),
        new("kind:19","boulders",(v,c)=>v.Avalanche(c),.28f),
        new("kind:16","star",(v,c)=>v.Starfall(c),.27f),
        new("boss:12110","shackles",(v,c)=>v.MagmaShackles(c),.15f),
        new("boss:11121","volcano",(v,c)=>v.Sulfuras(c),.2f)];

    // Everything a builder needs to place and time one cast.
    sealed class Casting
    {
        public required Fighter Who;
        public required VfxPalette Pal;
        public required int[] Marks;
        public required Vector3 Source,Centre,Line;
        public required float Contact,Length,K,Spread;
        /// <summary>Unit vector toward the opposing side, for pieces that stand beside the caster.</summary>
        public Vector3 Facing=>Who.Enemy?new Vector3(-.52f,0,.86f):new Vector3(.75f,0,-.67f);
        public Color Main=>Pal.Mid;
        public Color Light=>Pal.Light;
        public SculptClock Clock=null!;
        /// <summary>The element palette every stage of this cast is coloured through. Null for a named boss.</summary>
        public Func<Color,bool,Color>? Tone;
        public ElementWear.Look? Element;
        public readonly List<Sculpt> Stages=[];
        /// <summary>Declares the beats: formed, start of the decisive action, its end and the last fade.</summary>
        public void Beats(float formed,float act,float settle,float end)=>Clock=new(K,Contact,Length,formed,act,settle,end);
        public Sculpt Stage(float offset,Vector3 at,float yaw=0,float scale=1)
        {
            var s=new Sculpt{Clock=Clock,Tone=Tone,Element=Element,Offset=offset,Position=at,Rotation=new(0,yaw,0),Scale=Vector3.One*scale};
            Stages.Add(s);
            return s;
        }
    }

    Casting NewCasting(Fighter who,int[] marks,Beat beat,float k,string key="")
    {
        var source=Places[who.Id];
        var centre=marks.Aggregate(Vector3.Zero,(sum,m)=>sum+Places[m])/marks.Length;
        // A review film can ask for another element's colours without changing which cast the member knows.
        var school=ToneAs??who.School;
        ElementWear.Look? worn=NativeBoss(who)?null:ElementWear.For(school,key);ElementWear.Caster=worn;
        return new Casting{Who=who,Element=worn,Pal=VfxPalette.For(palette[(int)school]),Tone=NativeBoss(who)?null:(c,solid)=>ElementTones.Apply(school,c,solid),Marks=marks,Source=source,Centre=centre,
            Line=centre-source,Contact=beat.Contact,Length=beat.Length,K=k,
            Spread=Math.Max(2.2f,marks.Max(m=>Places[m].DistanceTo(centre))+1.6f)};
    }
    // QUALITY RULE: a subject stays inside the frame. The enemy stands near the top of the view, so anything
    // built over it has little headroom. A stage whose solid parts would pass the top edge is shrunk about the
    // floor under it, to no less than six tenths, before it is shown. A stage that follows a hand is left alone.
    void FitToFrame(Sculpt stage)
    {
        if(stage.Rig!=null||!Camera.IsInsideTree())return;
        var reach=stage.SolidReach().ToArray();
        if(reach.Length==0)return;
        Vector3 World(Vector3 point)=>stage.Transform*(stage.Frame.Basis*point);
        var middle=reach.Aggregate(Vector3.Zero,(sum,point)=>sum+point)/reach.Length;
        var floor=World(middle with{Z=0});
        float margin=GetViewport().GetVisibleRect().Size.Y*.012f,foot=Camera.UnprojectPosition(floor).Y;
        float top=reach.Select(World).Where(point=>!Camera.IsPositionBehind(point)).Select(point=>Camera.UnprojectPosition(point).Y).DefaultIfEmpty(foot).Min();
        if(top>=margin||foot<=margin)return;
        float fit=Math.Clamp((foot-margin)/(foot-top),.6f,1);
        stage.Position=floor+(stage.Position-floor)*fit;
        stage.Scale*=fit;
    }
    // QUALITY RULE: a basic is the move a player sees most, so its one prop has to read at a glance. Review
    // frames showed the family basics as specks beside the target. Each is enlarged about its own place on the
    // floor before the frame fit is applied.
    const float BasicScale=1.45f;
    // Only a basic built around the blow at the target. A thrown basic is staged at the caster, and growing that
    // stage would carry its shot past the target.
    static bool FamilyBasic(Sculptor sculptor)=>sculptor.Mode==CastMode.Close&&sculptor.Key.StartsWith("kind:")&&sculptor.Key.EndsWith(":0")&&sculptor.Key.Count(c=>c==':')==2;
    void Stage(Sculptor sculptor,Casting cast)
    {
        bool basic=FamilyBasic(sculptor);
        foreach(var stage in cast.Stages){
            if(basic&&stage.Rig==null){
                // A stage at the world origin holds world points, so it grows about the floor under its parts.
                var pivot=stage.Position;
                if(pivot.LengthSquared()<.01f&&stage.SolidReach().ToArray() is {Length:>0} reach)
                    pivot=stage.Transform*(stage.Frame.Basis*((reach.Aggregate(Vector3.Zero,(sum,point)=>sum+point)/reach.Length) with{Z=0}));
                stage.Position=pivot+(stage.Position-pivot)*BasicScale;
                stage.Scale*=BasicScale;
            }
            FitToFrame(stage);(stage.Socket??this).AddChild(stage);
        }
    }
    void SculptedStrike(Sculptor sculptor,Fighter who,int[] marks,Beat beat,float k,bool cinematic,bool support)
    {
        int id=who.Id;
        var cast=NewCasting(who,marks,beat,k,sculptor.Key);
        if(!support)Infuse(who,beat.Contact*k);
        float release=sculptor.Build(this,cast);
        Stage(sculptor,cast);
        // The caster holds a ready stance and swings so the blow lands on the release.
        string swing=weapons.ContainsKey(id)?"Attack1H":"AttackUnarmed";
        float rate=1.1f/Math.Max(k,.55f),clip=ClipLength(id,swing)/rate;
        float swingAt=Math.Max(0,cast.Clock.Real(release)-.45f*clip);
        var cues=Figures[id].CreateTween();
        if(swingAt>.05f)Play(id,weapons.ContainsKey(id)?"Ready1H":"ReadyUnarmed",1/k,.15f*k);
        if(swingAt>.001f)cues.TweenInterval(swingAt);
        cues.TweenCallback(Callable.From(()=>Play(id,swing,rate,.1f)));
        cues.TweenInterval(clip);
        cues.TweenCallback(Callable.From(()=>{if(who.Alive)Play(id,"Stand",1,.15f);}));
        if(cinematic){focus=focusLength=beat.Length*k;impact=cast.Centre;}
    }
    /// <summary>Plays the cast of a passive that has just fired, at its owner. It is not an action: nobody swings
    /// and the turn's clock is not used.</summary>
    public void Proc(Fighter who,float k)
    {
        if(NativeBoss(who)||!Places.ContainsKey(who.Id)||!Sculptors.TryGetValue($"kind:{who.Kind}:3",out var sculptor))return;
        var cast=NewCasting(who,[who.Id],new Beat(1.2f,.25f,false),k,sculptor.Key);
        sculptor.Build(this,cast);
        Stage(sculptor,cast);
    }
    // A cast whose caster closes in: the usual run and swing, with the stage built around the hit.
    void SculptedImpact(Sculptor sculptor,Fighter who,int[] marks,Beat beat,float k)
    {
        var cast=NewCasting(who,marks,beat,k,sculptor.Key);
        cast.Beats(beat.Contact*.5f,beat.Contact-.12f,beat.Contact+.1f,beat.Length+.5f);
        sculptor.Build(this,cast);
        Stage(sculptor,cast);
    }

    // Real light and loose debris ride the older effect clock, started at an authored moment.
    VfxNode Sparks(Casting c,Vector3 at,float moment)
    {
        var fx=new VfxNode{Position=at};AddChild(fx);fx.Hold(c.Clock.Real(moment));
        return fx;
    }

    // A conjured part that fades in with the cast and leaves with the stage.
    static Piece Part(Sculpt s,string name,Shape kind,Vector3 at,float w,float h,Color tint,Surface surface=Surface.Runestone,float? glow=null,float pitch=0)
    {
        var p=s.Add(name,kind,at,w,h,tint,surface,new(0,pitch,0),glow);
        // Solid parts leave at once, under the impact flash. Their light lingers a little.
        p.FadeIn=.12f;p.FadeOut=p.Blend==Blend.Solid?0:.14f;
        return p;
    }

    // QUALITY RULE: anything that rises from the ground or sinks back into it gets
    // a ground of its own. It opens before the subject arrives, reaches past its
    // footprint and outlasts it, so the subject has somewhere to come from and go to.
    // Earth breaks into glowing cracks over a hot stain. Water is a dark pool with
    // a slow whirl and ripples. Give the stage about 0.3 s after the subject is gone.
    static void Ground(Sculpt s,Vector3 at,float diameter,Color main,Color light,bool water,float lasts)
    {
        var dark=s.Floor("Ground shadow",at+SZ*.04f,diameter*1.2f,water?Rgb(.01f,.04f,.08f):Rgb(.035f,.015f,.01f),Surface.Veil,.85f);
        dark.Blend=Blend.Alpha;dark.FadeIn=.15f;
        var glow=s.Floor("Ground glow",at+SZ*.055f,diameter*1.25f,main*(water?.5f:.6f),Surface.Stud,water?.55f:.4f);
        glow.FadeIn=.2f;glow.GrowFrom=.3f;glow.Duration=.3f;
        if(water){
            var whirl=s.Floor("Whirl",at+SZ*.07f,diameter*1.35f,light,Surface.Accretion,.75f);
            whirl.FadeIn=.25f;whirl.SpinDegreesPerSecond=-80;whirl.GrowFrom=.3f;whirl.Duration=.35f;
            var shore=s.Floor("Shore",at+SZ*.08f,diameter*1.12f,main,Surface.Wave,.6f);
            shore.FadeIn=.2f;shore.SpinDegreesPerSecond=25;
            for(float t=.05f;t<lasts-.5f;t+=.42f)
                Brief(s.Floor($"Ripple {t:0.00}",at+SZ*.09f,diameter*1.5f,light,Surface.Wave,.7f),t,.75f,.25f).Lavish=t>.1f&&t<lasts-1;
        }else{
            var cracks=s.Floor("Cracks",at+SZ*.07f,diameter*1.4f,main,Surface.Fracture,.95f);
            cracks.FadeIn=.1f;cracks.GrowFrom=.4f;cracks.Duration=.25f;
            Brief(s.Floor("Fresh cracks",at+SZ*.08f,diameter*1.4f,light,Surface.Fracture,1),0,.7f,.4f);
            Brief(s.Floor("Break ring",at+SZ*.1f,diameter*1.5f,main,Surface.Wave,.85f),0,.55f,.2f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.6f;
                var dust=s.Light($"Ground dust {i}",at+new Vector3(.42f*diameter*MathF.Cos(a),.42f*diameter*MathF.Sin(a),.35f),diameter*.42f,Rgb(.5f,.45f,.42f),Surface.Smoke,.45f);
                Brief(dust,.03f*i,.9f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i%2==1;
            }
        }
    }
    // A rumble through the camera at an authored moment.
    void Quake(Casting c,float moment,float strength,float seconds)
    {
        var timer=CreateTween();
        float wait=c.Clock.Real(moment);
        if(wait>.001f)timer.TweenInterval(wait);
        timer.TweenCallback(Callable.From(()=>Shake(strength,seconds)));
    }

    // The broken floor shared by heavy landings: scorch, fissures that glow and
    // cool, two shock rings, thrown clods and dust. Workshop +X follows the blow.
    static void Fissures(Sculpt ground,Color main,Color light)
    {
        ground.Floor("Scorch",new(0,0,.06f),6.4f,Rgb(.035f,.012f,.03f),Surface.Veil,.9f).Blend=Blend.Alpha;
        Late(ground.Floor("Broken ground",new(0,0,.1f),6.3f,main,Surface.Fracture,.95f),0).FadeIn=.06f;
        Brief(ground.Floor("Magma",new(0,0,.11f),6.3f,light,Surface.Fracture,1),0,.6f);
        Brief(ground.Floor("Shock",new(0,0,.16f),8.2f,main,Surface.Wave,.95f),0,.62f,.1f);
        Brief(ground.Floor("Aftershock",new(0,0,.2f),6.6f,light,Surface.Wave,.8f),.12f,.6f,.1f).Lavish=true;
        Brief(ground.Light("Impact",new(0,0,.7f),5.2f,light,Surface.Starburst,1),0,.34f,.3f);
        for(int i=0;i<10;i++){
            float a=i*2.4f,reach=1.5f+.5f*(i%3);
            var rock=ground.Add($"Clod {i}",Shape.Cone,default,.22f+.07f*(i%4),.5f+.2f*(i%3),main*.55f,Surface.Plasma,new(i*15,30,i*137));
            rock.Segments=6;rock.Lavish=i>4;
            var start=new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.1f);
            Arc(rock,start,start+reach*new Vector3(MathF.Cos(a),MathF.Sin(a),0),.7f+.3f*(i%4),8);
            Brief(rock,.03f*(i%4),.52f+.08f*(i%4));
            rock.SwingDegrees=230;
        }
        for(int i=0;i<6;i++){
            float a=MathF.Tau*i/6+.4f;
            var dust=ground.Light($"Dust {i}",new(1.9f*MathF.Cos(a),1.9f*MathF.Sin(a),.5f),2.5f,main.Lerp(Rgb(.62f,.52f,.45f),.72f),Surface.Smoke,.55f);
            Brief(dust,.04f*i,1.1f,.5f);
            dust.Travel=SZ*1.3f;dust.Lavish=i%2==1;
        }
    }

    // ── Worldsplitter · axe ──────────────────────────────────────────────────
    // The Workshop's two-point swing: contact at the head, grip in the live hand.
    const float SwingGrip=3.25f;
    static Transform3D SwingFrame(Vector3 hand,Vector3 target,float lift,float strike,float size)
    {
        var forward=target-hand;
        float range=forward.Length();
        forward=range>.001f?forward/range:Vector3.Right;
        var side=(Math.Abs(forward.Y)<.99f?Vector3.Up:Vector3.Back).Cross(forward).Normalized();
        var vertical=forward.Cross(side);
        float turn=(.38f-.50f*lift)*(1-strike)+MathF.PI*.5f*strike*strike;
        var up=vertical*MathF.Cos(turn)+forward*MathF.Sin(turn);
        var front=forward*MathF.Cos(turn)-vertical*MathF.Sin(turn);
        float seed=Math.Min(.68f,.24f*range);
        // It stands formed at under half its reach, which keeps the head in frame, and
        // runs out to the enemy line during the blow.
        float reach=seed+(range-seed)*(.34f*lift+.66f*MathF.Pow(strike,1.8f));
        float grow=reach/SwingGrip;
        return new Transform3D(new Basis(front*grow*size,up.Cross(front)*grow*size,up*grow),hand+up*reach);
    }

    // A rune-bound double axe grows out of the warrior's grip, stands overhead,
    // comes down across the enemy line and breaks the ground under it. A second
    // rupture under each enemy marks the second hit.
    float Worldsplitter(Casting c)
    {
        Color main=c.Main,light=c.Light;
        var iron=Rgb(.35f,.38f,.48f);
        float hit=c.Contact;
        const float begin=.3f,lifted=.55f,blow=.42f;
        c.Beats(formed:begin+lifted,act:hit-blow,settle:hit+.06f,end:hit+1.3f);
        var aim=c.Centre+Vector3.Up*.2f;
        var source=c.Source;
        weapons.TryGetValue(c.Who.Id,out var grip);

        var axe=c.Stage(begin,Vector3.Zero);
        Part(axe,"Ironwood",Shape.Cylinder,new(0,0,-SwingGrip*.5f),.17f,SwingGrip+.31f,iron);
        Part(axe,"Heartfire",Shape.Cylinder,new(0,0,-SwingGrip*.5f),.19f,SwingGrip,main,Surface.Plasma,.91f).UvScroll=new(0,.7f);
        for(int j=0;j<6;j++)
            Late(Part(axe,$"Binding {j}",Shape.Cylinder,new(0,0,-.43f-.49f*j),.26f,.14f,light),.03f*j);
        Part(axe,"Keystone",Shape.BevelBlock,Vector3.Zero,.6f,.71f,iron);
        Part(axe,"Rune",Shape.BevelBlock,Vector3.Zero,.62f,.73f,light,Surface.ThunderSigil,.85f);
        Part(axe,"Spike",Shape.Cone,new(0,0,.67f),.42f,.83f,light,Surface.Runestone,.91f);
        for(int s=-1;s<=1;s+=2){
            var head=new Vector3(s*.77f,0,0);
            Part(axe,$"Socket {s}",Shape.BevelBlock,head*.64f,1,.38f,iron);
            for(int layer=-1;layer<=1;layer++){
                var bit=Part(axe,$"Crescent {s}/{layer}",Shape.Rect,head+new Vector3(0,.087f*layer,0),1.13f,1.34f,
                    layer==0?iron:main,Surface.Cleaver,layer==0?null:.42f);
                bit.MirrorX=s>0;
            }
            var rim=Part(axe,$"Flame {s}",Shape.Rect,new(s*1.06f,0,0),1.16f,1.63f,light,Surface.Edge,.66f);
            rim.MirrorX=s>0;
            var wake=Part(axe,$"Wake {s}",Shape.Rect,new(s*1.5f,0,-.2f),1.5f,2.3f,main,Surface.Edge,.34f);
            wake.MirrorX=s>0;wake.StartAt=hit-blow-begin;wake.FadeIn=.2f;
            var fork=axe.Streak($"Fork {s}",head*.4f,head*2.2f,.44f,light,.9f);
            fork.FlashEvery=.12f;fork.FlashOn=.061f;fork.JitterDegrees=24;fork.StartAt=lifted*.7f;
        }
        var fury=axe.Light("Fury",Vector3.Zero,3.7f,main,Surface.Smoke,.5f);
        fury.Sparks=(light,36,2,1.6f);
        axe.Lasts(hit-begin+.14f);
        axe.Rig=(stage,t)=>{
            var hand=grip!=null&&IsInstanceValid(grip)&&grip.IsInsideTree()?grip.GlobalPosition:source+Vector3.Up*1.25f;
            float lift=Mathf.SmoothStep(0,1,t/lifted),strike=Math.Clamp((t-(hit-blow-begin))/blow,0,1);
            stage.Frame.GlobalTransform=SwingFrame(hand,aim,lift,strike,.62f);
        };

        var ground=c.Stage(hit,c.Centre,Heading(c.Line),c.Spread/3.2f);
        Fissures(ground,main,light);
        Brief(ground.Streak("Cleft",new(-3.3f,0,.22f),new(3.5f,0,.22f),1.5f,light,.9f),0,.42f,.3f);
        ground.Lasts(1.3f);

        // The second hit: the break runs on and erupts under each enemy.
        foreach(int m in c.Marks){
            var burst=c.Stage(hit+.2f,Places[m],Heading(c.Line));
            Brief(burst.Floor("Rupture",new(0,0,.12f),2.9f,light,Surface.Fracture,1),0,.55f);
            Brief(burst.Floor("Ring",new(0,0,.18f),3.5f,main,Surface.Wave,.9f),0,.45f,.15f).Lavish=true;
            Brief(burst.Light("Flash",new(0,0,.9f),2.4f,light,Surface.Starburst,.95f),0,.26f,.3f);
            for(int side=-1;side<=1;side+=2)
                Brief(burst.Streak($"Rip {side}",new(.1f,side*.34f,.1f),new(.45f,side*.16f,2.7f),.85f,side<0?main:light,.9f),.02f,.36f,.5f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.5f;
                var foot=new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),0);
                var shard=burst.Limb($"Shard {i}",foot,foot+new Vector3(.25f*MathF.Cos(a),.25f*MathF.Sin(a),.75f+.2f*i),.42f,main*.5f,Surface.Plasma,kind:Shape.Cone);
                shard.Segments=6;
                // Thrust up fast, then stand.
                shard.Path.AddRange([foot-SZ*1.1f,foot]);shard.PathAt.AddRange([.01f*i,.1f+.01f*i]);
                shard.Duration=.62f;shard.EndAtDuration=true;shard.FadeOut=.2f;
            }
            burst.Lasts(.7f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.15f,0,.9f,48,true);
        Quake(c,hit+.2f,.13f,.3f);
        return hit;
    }

    // ── Crosscut · dice ──────────────────────────────────────────────────────
    static readonly Color Bone=Rgb(.97f,.91f,.77f),Ace=Rgb(1,.12f,.07f),Gold=Rgb(1,.8f,.27f);

    // A cube and its 21 pips on one carrier. Opposite faces add to seven and the
    // single red pip is on top at rest.
    static Piece Die(Sculpt s,string id,Vector3 at,float size,float yaw)
    {
        var hub=s.Hub($"Die {id}",at);
        hub.Facing=Facing.Custom;hub.Euler=new(0,0,yaw);
        On(s.Add($"Bone {id}",Shape.BevelBlock,at,size,size,Bone,Surface.Ivory),hub);
        float half=size*.5f,step=size*.24f;
        void Face(int value,Vector3 normal,Vector3 u,Vector3 v,Vector3 euler){
            (int U,int V)[] spots=value switch{
                1=>[(0,0)],2=>[(-1,-1),(1,1)],3=>[(-1,-1),(0,0),(1,1)],
                4=>[(-1,-1),(1,-1),(-1,1),(1,1)],5=>[(-1,-1),(1,-1),(0,0),(-1,1),(1,1)],
                _=>[(-1,-1),(-1,0),(-1,1),(1,-1),(1,0),(1,1)]};
            for(int i=0;i<spots.Length;i++){
                var pos=at+normal*(half+.02f)+u*(spots[i].U*step)+v*(spots[i].V*step);
                float d=size*(value==1?.3f:.15f)*1.67f;
                On(s.Add($"Pip {id}/{value}/{i}",Shape.Disc,pos,d,d,value==1?Ace:Rgb(.09f,.05f,.06f),Surface.Stud,euler),hub);
            }
        }
        Face(1,SZ,SX,SY,new(90,0,0));
        Face(6,-SZ,SX,SY,new(-90,0,0));
        Face(2,SX,SY,SZ,new(0,0,-90));
        Face(5,-SX,SY,SZ,new(0,0,90));
        Face(3,SY,SX,SZ,default);
        Face(4,-SY,SX,SZ,new(0,0,180));
        return hub;
    }

    // The bandit's signature follows the Workshop's Snake eyes. Two bone dice are
    // thrown across the lane, skip once, settle on ones and pay out in coins.
    float SnakeEyes(Casting c)
    {
        Color main=c.Main,light=c.Light;
        const float size=.92f,rest=size*.5f+.03f,toss=.42f,roll=.5f,pay=.74f;
        float land=c.Contact-pay,thrown=land-toss;
        c.Beats(formed:land+roll,act:c.Contact-.06f,settle:c.Contact+.08f,end:land+2.05f);
        float reach=c.Line.Length();
        var table=c.Stage(thrown,c.Centre,Heading(c.Line));
        table.Floor("Felt",new(0,0,.06f),5.2f,Rgb(.03f,.02f,.05f),Surface.Veil,.62f).Blend=Blend.Alpha;
        for(int i=0;i<2;i++){
            int side=i*2-1;
            var end=new Vector3(.14f*side,.86f*side,rest);
            var hub=Die(table,i==0?"A":"B",end,size,24+104*i);
            // Out of the hand in a high arc, down over the target, one skip, then rest on the one.
            var hand=new Vector3(-reach+.5f,.2f*side,1.3f);
            var start=new Vector3(0,.12f*side,1.7f);
            var skip=start.Lerp(end,.58f) with{Z=rest};
            for(int k=0;k<=8;k++){
                float t=k/8f;
                hub.Path.Add(hand.Lerp(start,t)+SZ*(4*t*(1-t)*1.6f));hub.PathAt.Add(toss*t);
            }
            for(int k=1;k<=8;k++){
                float t=k/8f;
                hub.Path.Add(start.Lerp(skip,t) with{Z=rest+(start.Z-rest)*(1-t*t)});hub.PathAt.Add(toss+roll*.5f*t);
            }
            for(int k=1;k<=8;k++){
                float t=k/8f;
                hub.Path.Add(skip.Lerp(end,t)+SZ*(4*t*(1-t)*.4f));hub.PathAt.Add(toss+roll*(.5f+.5f*t));
            }
            hub.Origin=end;
            hub.StartAt=.03f*i;hub.Duration=toss+roll;hub.SwingDegrees=side*1440;
            foreach(var pip in table.Pieces.Where(x=>x.Parent==hub))pip.StartAt=hub.StartAt;
            var top=end+SZ*(size*.5f+.14f);
            Brief(table.Light($"Ace flare {i}",top,2.3f,Ace,Surface.Starburst,1),toss+.52f+.05f*i,.5f,.3f);
            Late(table.Light($"Ace {i}",top,.9f,Ace,Surface.Spark,.9f),toss+.52f+.05f*i);
            var dust=table.Light($"Skip dust {i}",skip with{Z=.3f},1.5f,Rgb(.6f,.52f,.42f),Surface.Smoke,.5f);
            Brief(dust,toss+roll*.5f,.5f,.4f);dust.Travel=SZ*.5f;
        }
        float payout=toss+pay;
        Brief(table.Floor("Table ring",new(0,0,.1f),6.2f,main,Surface.Wave,.9f),payout,.62f,.12f);
        var burst=Brief(table.Light("Payout",new(0,0,.5f),4.6f,light,Surface.Starburst,1),payout-.03f,.42f,.25f);
        burst.Sparks=(Gold,46,2.6f,1.6f);
        Brief(table.Streak("Windfall",new(0,0,.1f),new(0,0,4.6f),1.5f,Gold,.8f),payout-.02f,.5f,.4f);
        for(int i=0;i<26;i++){
            float a=2.399963f*i,far=1.3f+.5f*(i%4),height=1.7f+.5f*(i%5);
            var coin=table.Add($"Coin {i}",Shape.Cylinder,default,.5f,.07f,Gold,Surface.Mint,new(0,0,i*47));
            coin.Segments=14;coin.Lavish=i%2==1;
            Arc(coin,new(0,0,.35f),new(far*MathF.Cos(a),far*MathF.Sin(a),.07f),height);
            Brief(coin,payout+.017f*(i%9),.62f+.06f*(i%4));
            coin.FadeOut=.07f;
            coin.SwingDegrees=(i%2==0?1:-1)*(760+90*(i%3));
            if(i%3!=0)continue;
            var glint=table.Light($"Glint {i}",coin.Origin,.75f,light,Surface.Starburst,.95f);
            glint.Path.AddRange(coin.Path);
            glint.StartAt=coin.StartAt;glint.Duration=coin.Duration;glint.EndAtDuration=true;glint.FadeOut=.07f;
            glint.FlashEvery=.11f;glint.FlashOn=.05f;glint.Lavish=true;
        }
        table.Lasts(toss+2.05f);
        var fx=Sparks(c,c.Centre,c.Contact);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Quake(c,land+roll*.5f,.05f,.2f);
        return thrown+.03f;
    }

    // ── Moon rush · wolf ─────────────────────────────────────────────────────
    // A great pale wolf forms beside the caster, crouches, then runs the ground
    // through the enemy line and snaps its jaws as it passes. Each enemy is raked.
    float MoonRush(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.5f,.56f,.7f),shade=Rgb(.26f,.31f,.45f),pad=Rgb(.12f,.13f,.2f);
        float hit=c.Contact;
        const float born=.35f,size=1.3f;
        float run=hit-.4f-born,pass=hit-born;
        c.Beats(formed:born+.32f,act:born+run,settle:hit+.14f,end:hit+1.05f);
        float far=c.Line.Length()/size;
        var s=c.Stage(born,c.Source,Heading(c.Line),size);
        var home=new Vector3(1.3f,1.1f,0);
        Vector3 P(float x,float y,float z)=>home+new Vector3(x,y,z);
        var stride=s.Hub("Stride",home);
        stride.Path.AddRange([home,home,new(far,0,0),new(far+4.4f,0,0)]);
        stride.PathAt.AddRange([0,run,pass,pass+.3f]);
        stride.GrowFrom=.25f;stride.Duration=.26f;
        // The body dips into a crouch, then rocks with the gallop.
        stride.Animate=(p,t)=>p.Node.Position+=SZ*(t<run?-.16f*Mathf.SmoothStep(.1f,.3f,t):.09f*MathF.Sin((t-run)*MathF.Tau*2.6f));
        Piece R(Piece p)=>On(p,stride);
        // The head rides the neck root, carried low and forward as a wolf runs.
        var head=R(s.Hub("Head",P(.95f,0,1.3f)));
        head.Facing=Facing.Custom;head.Euler=new(0,17,0);
        Piece H(Piece p)=>On(p,head);
        R(s.Ovoid("Chest",P(.5f,0,1.05f),SX,1,1.55f,hide,Surface.Ivory));
        R(s.Ovoid("Loin",P(-.45f,0,1),SX,.74f,1.5f,hide,Surface.Ivory));
        R(s.Ovoid("Haunch",P(-1,0,1.02f),new(.4f,0,1),.86f,1,hide,Surface.Ivory));
        R(s.Ovoid("Ruff",P(.86f,0,1.32f),new(.6f,0,1),.98f,1.12f,shade,Surface.Plasma));
        H(s.Limb("Neck",P(.95f,0,1.3f),P(1.55f,0,1.62f),.62f,hide,Surface.Ivory));
        H(s.Ovoid("Skull",P(1.72f,0,1.66f),new(1,0,-.2f),.6f,.86f,hide,Surface.Ivory));
        H(s.Limb("Muzzle",P(1.9f,0,1.67f),P(2.5f,0,1.52f),.32f,hide,Surface.Ivory));
        H(s.Ovoid("Nose",P(2.53f,0,1.52f),SZ,.2f,.2f,pad,Surface.Runestone));
        var jaw=H(s.Hub("Jaw",P(1.9f,0,1.5f)));
        jaw.Hinge=SY;jaw.Turn.AddRange([(0,4),(run,4),(run+.12f,26),(pass-.05f,26),(pass+.02f,0)]);
        On(s.Limb("Jawbone",P(1.92f,0,1.5f),P(2.42f,0,1.36f),.2f,shade,Surface.Plasma),jaw);
        for(int side=-1;side<=1;side+=2){
            H(s.Limb($"Ear {side}",P(1.6f,side*.22f,1.88f),P(1.4f,side*.34f,2.42f),.32f,shade,Surface.Plasma,kind:Shape.Cone));
            H(s.Limb($"Fang {side}",P(2.36f,side*.1f,1.5f),P(2.4f,side*.1f,1.28f),.09f,Bone,Surface.Ivory,kind:Shape.Cone));
            On(s.Limb($"Tooth {side}",P(2.3f,side*.09f,1.42f),P(2.32f,side*.09f,1.58f),.07f,Bone,Surface.Ivory,kind:Shape.Cone),jaw);
            var eye=P(1.93f,side*.21f,1.78f);
            H(s.Light($"Eye {side}",eye,.46f,light,Surface.Spark,1));
            H(s.Streak($"Eye fire {side}",eye-new Vector3(.9f,0,-.12f),eye,.22f,light,.8f));
            for(int pair=0;pair<2;pair++){
                var hip=P(pair==0?.62f:-1,side*.3f,1);
                var leg=R(s.Hub($"Gait {side}/{pair}",hip));
                float phase=pair*MathF.PI+(side>0?.7f:0);
                var rest=hip-home;
                leg.Animate=(p,t)=>{
                    if(t<run)return;
                    float beat=phase+(t-run)*MathF.Tau*2.6f;
                    p.Node.Position=rest+new Vector3(.46f*MathF.Cos(beat),0,.26f*Math.Max(0,-MathF.Sin(beat)));
                };
                var knee=hip+new Vector3(.12f,0,-.5f);
                On(s.Limb($"Thigh {side}/{pair}",hip,knee,.36f,hide,Surface.Ivory),leg);
                On(s.Limb($"Shank {side}/{pair}",knee,hip+new Vector3(0,0,-.92f),.18f,hide,Surface.Ivory),leg);
                On(s.Ovoid($"Paw {side}/{pair}",hip+new Vector3(.1f,0,-.94f),SX,.26f,.38f,pad,Surface.Runestone),leg);
            }
        }
        R(s.Limb("Tail",P(-1.4f,0,1.2f),P(-2,0,1.5f),.3f,hide,Surface.Ivory));
        R(s.Ovoid("Brush",P(-2.4f,0,1.47f),new(-1,0,-.1f),.46f,1,shade,Surface.Plasma));
        R(s.Ovoid("Moonfire",P(.5f,0,1.05f),SX,1.07f,1.62f,main,Surface.Plasma,.4f)).UvScroll=new(.34f,.12f);
        R(s.Streak("Mane",P(-2.3f,0,1.74f),P(1.25f,0,2),.72f,main,.8f));
        R(s.Streak("Tail wake",P(-3.9f,0,1.4f),P(-2.6f,0,1.5f),.5f,light,.75f));
        var shadow=R(s.Floor("Shadow",P(-.2f,0,.04f),3.8f,Rgb(.02f,.03f,.06f),Surface.Veil,.55f));
        shadow.Blend=Blend.Alpha;
        var dust=R(s.Light("Paw dust",P(-1.6f,0,.35f),1.8f,Rgb(.6f,.6f,.62f),Surface.Smoke,.5f));
        dust.StartAt=run;dust.FlashEvery=.19f;dust.FlashOn=.12f;
        Brief(s.Light("Moonrise",P(.4f,0,1.2f),4.2f,light,Surface.Spark,.6f),0,.5f,.3f);
        // Moonlight pools on the ground where it forms and fades once it has run.
        var pool=s.Floor("Moon pool",P(-.2f,0,.05f),5,main*.6f,Surface.Stud,.45f);
        pool.FadeIn=.15f;pool.GrowFrom=.3f;pool.Duration=.3f;Brief(pool,0,run+.45f);pool.GrowFrom=.3f;
        var halo=s.Floor("Moon ring",P(-.2f,0,.07f),5.6f,light,Surface.Corona,.8f);
        Brief(halo,0,run+.45f);halo.FadeIn=.15f;halo.SpinDegreesPerSecond=40;
        Brief(s.Floor("Leap ring",P(.4f,0,.09f),6,light,Surface.Wave,.8f),run,.5f,.2f);
        Quake(c,born+run,.06f,.4f);
        s.Lasts(pass+.42f);

        foreach(int m in c.Marks){
            var rake=c.Stage(hit,Places[m],Heading(c.Line));
            Brief(rake.Floor("Gouge",new(0,0,.1f),2.6f,light,Surface.Fracture,.9f),0,.6f);
            Brief(rake.Floor("Ring",new(0,0,.16f),3.2f,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
            Brief(rake.Light("Bite",new(0,0,1.1f),2.6f,light,Surface.Starburst,.95f),0,.26f,.3f);
            for(int i=-1;i<=1;i++)
                Brief(rake.Streak($"Claw {i}",new(-.9f,.32f*i,2),new(.9f,.32f*i+.1f,.5f),.5f,i==0?light:main,.95f),.02f*(i+1),.3f,.5f);
            rake.Lasts(.7f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.6f,0,.7f,26);
        return born+run+.1f;
    }

    // ── Rain song · conch ────────────────────────────────────────────────────
    // A spired conch rises on coral from a tide pool beside the caster, tips back
    // and sounds. Silver rain answers over every ally.
    float RainSong(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.84f,.68f,.55f),lip=Rgb(.9f,.46f,.52f),coral=Rgb(.85f,.36f,.3f),wet=Rgb(.03f,.07f,.1f);
        float hit=c.Contact;
        const float born=.2f;
        float blow=hit-.3f-born;
        c.Beats(formed:born+.62f,act:born+blow,settle:hit+.1f,end:hit+1.1f);
        var s=c.Stage(born,c.Source,Heading(c.Facing));
        var foot=new Vector3(-.5f,1.6f,0);
        Ground(s,foot,3.4f,main,light,true,hit-born+1.3f);
        var rise=s.Hub("Rise",foot);
        rise.Path.AddRange([foot-SZ*2.4f,foot,foot,foot-SZ*2.6f]);
        rise.PathAt.AddRange([.05f,.5f,hit-born+.55f,hit-born+.95f]);
        Piece R(Piece p)=>On(p,rise);
        // Coral: a forked stand that cradles the shell.
        Vector3 F(float x,float y,float z)=>foot+new Vector3(x,y,z);
        R(s.Limb("Trunk",F(0,0,-.2f),F(.05f,0,.75f),.34f,coral,Surface.Bark));
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.5f;
            var tip=F(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.15f+.12f*(i%2));
            R(s.Limb($"Branch {i}",F(.05f,0,.6f),tip,.2f,coral,Surface.Bark));
            R(s.Ovoid($"Polyp {i}",tip,SZ,.24f,.24f,lip,Surface.Plasma));
        }
        // The shell rides a joint at its cradle and tips its mouth to the sky to sound.
        var cradle=F(.05f,0,1.25f);
        var tilt=R(s.Hub("Tilt",cradle));
        tilt.Hinge=SY;tilt.Turn.AddRange([(0,0),(blow-.22f,0),(blow,-38),(hit-born+.4f,-38),(hit-born+.6f,0)]);
        Piece T(Piece p)=>On(p,tilt);
        // Whorls shrink along the spire, which points back and up. The mouth opens forward.
        var axis=new Vector3(-.82f,0,.57f);
        var centre=cradle+new Vector3(.1f,0,.55f);
        float along=0,width=1.25f;
        for(int i=0;i<6;i++){
            var at=centre+axis*along;
            T(s.Ovoid($"Whorl {i}",at,axis,width,width*.74f,shell,Surface.Ivory));
            var band=T(s.Add($"Suture {i}",Shape.Torus,at+axis*(width*.3f),width*.86f,width*.86f,lip,Surface.Ivory,Aim(axis)));
            band.Thickness=.1f;band.Segments=20;
            if(i<4)for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+i*.6f;
                var outward=(SY*MathF.Cos(a)+new Vector3(.57f,0,.82f)*MathF.Sin(a));
                T(s.Limb($"Spine {i}/{k}",at+outward*(width*.42f),at+outward*(width*.42f+.26f)+axis*.08f,.14f,shell,Surface.Ivory,kind:Shape.Cone));
            }
            along+=width*.4f;width*=.72f;
        }
        T(s.Limb("Spire",centre+axis*along,centre+axis*(along+.42f),.22f,shell,Surface.Ivory,kind:Shape.Cone));
        var mouth=centre-axis*.5f+new Vector3(0,.12f,-.08f);
        var flare=T(s.Add("Lip",Shape.Torus,mouth,1.2f,1.2f,lip,Surface.Ivory,Aim(-axis)));
        flare.Thickness=.2f;flare.Segments=24;
        T(s.Limb("Throat",mouth,mouth+axis*.7f,1.02f,lip,Surface.Plasma,kind:Shape.Cone));
        T(s.Light("Pearl light",mouth,1.5f,light,Surface.Corona,.7f)).StartAt=blow-.2f;
        // The call: three widening rings leave the mouth.
        var call=(-axis).Rotated(SY,Mathf.DegToRad(-38));
        var from=cradle+(mouth-cradle).Rotated(SY,Mathf.DegToRad(-38));
        for(int i=0;i<3;i++){
            var ring=s.Add($"Call {i}",Shape.Torus,from,1.3f,1.3f,i==1?light:main,Surface.Plain,Aim(call),.5f);
            ring.Thickness=.05f;ring.Segments=28;
            Brief(ring,blow+.09f*i,.55f,.5f);ring.GrowTo=2.6f+.5f*i;ring.Travel=call*(2.6f+.4f*i);
        }
        Brief(s.Light("Note",from,3,light,Surface.Starburst,.9f),blow,.3f,.3f);
        s.Lasts(hit-born+1.3f);

        // Rain and a spreading pool for each ally.
        foreach(int m in c.Marks){
            var rain=c.Stage(hit-.12f,Places[m]);
            Brief(rain.Floor("Pool",new(0,0,.08f),2.6f,main,Surface.Wave,.85f),.1f,.7f,.2f);
            Brief(rain.Floor("Ripple",new(0,0,.1f),3.3f,light,Surface.Wave,.6f),.34f,.6f,.2f).Lavish=true;
            for(int i=0;i<16;i++){
                float a=i*2.399963f,r=.2f+.14f*(i%5);
                var top=new Vector3(r*MathF.Cos(a)+.5f,r*MathF.Sin(a),3.4f+.3f*(i%3));
                var drop=rain.Streak($"Rain {i}",top+SZ*.95f+SX*.15f,top,.2f,i%3==0?light:Rgb(.86f,.93f,1),.95f);
                drop.Path.AddRange([top,new Vector3(top.X-.5f,top.Y,.3f)]);
                Brief(drop,.03f*i,.28f);drop.Lavish=i>7;
            }
            Brief(rain.Light("Blessing",new(0,0,1.1f),2.4f,light,Surface.Starburst,.7f),.12f,.4f,.4f);
            var mist=rain.Light("Mist",new(0,0,.5f),2.2f,Rgb(.8f,.9f,1),Surface.Smoke,.4f);
            Brief(mist,.2f,.8f,.6f);mist.Travel=SZ*.9f;
            rain.Lasts(1.05f);
        }
        return born+blow;
    }

    // A stage at the world origin takes world points in Workshop axes.
    static Vector3 W(Vector3 world)=>new(world.X,-world.Z,world.Y);

    // ── Wild hunt · paw ──────────────────────────────────────────────────────
    // A clawed paw bursts from the ground around the target with its digits
    // spread, clenches on it and squeezes twice more for the three hits.
    float WildHunt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color fur=Rgb(.26f,.23f,.29f),pad=Rgb(.1f,.09f,.11f);
        float hit=c.Contact,born=hit-.85f,grab=hit-born;
        c.Beats(formed:born+.22f,act:hit-.1f,settle:hit+.1f,end:hit+1);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line),1.2f);
            s.Floor("Stain",new(0,0,.05f),3.8f,Rgb(.02f,.02f,.03f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(s.Floor("Burst ground",new(0,0,.1f),3.6f,main,Surface.Fracture,.9f),.02f,.9f);
            var rise=s.Hub("Rise",default);
            rise.Path.AddRange([-SZ*2.5f,Vector3.Zero,Vector3.Zero,-SZ*2.7f]);
            rise.PathAt.AddRange([0,.16f,grab+.55f,grab+.85f]);
            On(s.Ovoid("Heel",new(0,0,.1f),SZ,2,.7f,fur,Surface.Plasma),rise);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f,len=i==0?.72f:1;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var k=radial*.88f+SZ*.25f;
                var knuckle=On(s.Hub($"Knuckle {i}",k),rise);
                knuckle.Hinge=tangent;
                knuckle.Turn.AddRange([(0,24),(grab-.1f,24),(grab,-34),(grab+.14f,-24),(grab+.2f,-36),(grab+.34f,-24),(grab+.4f,-36)]);
                knuckle.StartAt=.02f*i;
                var joint=k+SZ*.95f*len;
                On(s.Limb($"Digit {i}",k,joint,.44f,fur,Surface.Plasma),knuckle);
                On(s.Ovoid($"Pad {i}",k+SZ*.55f*len-radial*.2f,SZ,.26f,.44f,pad,Surface.Runestone),knuckle);
                var curl=On(s.Hub($"Curl {i}",joint),knuckle);
                curl.Hinge=tangent;
                curl.Turn.AddRange([(0,-8),(grab-.1f,-8),(grab,-56),(grab+.14f,-44),(grab+.2f,-58),(grab+.34f,-44),(grab+.4f,-58)]);
                var tip=joint+SZ*.72f*len;
                On(s.Ovoid($"Joint {i}",joint,SZ,.44f,.44f,fur,Surface.Plasma),curl);
                On(s.Limb($"Tip {i}",joint,tip,.34f,fur,Surface.Plasma),curl);
                var point=tip+SZ*.55f-radial*.3f;
                On(s.Limb($"Claw {i}",tip,point,.24f,Bone,Surface.Ivory,kind:Shape.Cone),curl);
                On(s.Limb($"Claw fire {i}",tip,point,.3f,main,Surface.Plasma,.45f,Shape.Cone),curl);
                On(s.Light($"Glint {i}",point,.6f,light,Surface.Spark,.9f),curl);
            }
            for(int n=0;n<3;n++){
                float at=grab-.02f+.2f*n;
                Brief(s.Light($"Crush {n}",new(0,0,1.2f),3.2f-.4f*n,light,Surface.Starburst,.95f),at,.24f,.3f);
                if(n>0)Brief(s.Floor($"Squeeze {n}",new(0,0,.14f),3.8f,main,Surface.Wave,.8f),at,.4f,.2f).Lavish=true;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4;
                var dust=s.Light($"Dust {i}",new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.4f),2,Rgb(.5f,.46f,.44f),Surface.Smoke,.5f);
                Brief(dust,.03f*i,.9f,.5f);dust.Travel=SZ*.9f;dust.Lavish=i%2==1;
            }
            s.Lasts(grab+.9f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        Quake(c,born+.02f,.1f,.25f);Quake(c,hit+.2f,.1f,.2f);Quake(c,hit+.4f,.1f,.2f);
        return hit;
    }

    // ── Last stand · ribcage ─────────────────────────────────────────────────
    // A spine surfaces under the enemy line and great ribs rise splayed on both
    // sides. They snap shut over the line and ghost frost floods the cage.
    float LastStand(Casting c)
    {
        Color main=c.Main,light=c.Light;
        var bone=Rgb(.7f,.68f,.58f);
        float hit=c.Contact,born=hit-.95f,shut=hit-born;
        c.Beats(formed:born+.5f,act:hit-.1f,settle:hit+.1f,end:hit+1.05f);
        // The spine follows the widest spread of the line.
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        if(along.LengthSquared()<.5f)along=c.Line.Cross(Vector3.Up);
        var s=c.Stage(born,c.Centre,Heading(along),Math.Max(1,c.Spread/3.1f));
        s.Floor("Grave earth",new(0,0,.05f),7.4f,Rgb(.02f,.03f,.04f),Surface.Veil,.7f).Blend=Blend.Alpha;
        Brief(s.Floor("Split",new(0,0,.09f),6.6f,main,Surface.Fracture,.8f),.02f,1.1f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*.9f,Vector3.Zero,Vector3.Zero,-SZ*4.4f]);
        rise.PathAt.AddRange([0,.14f,shut+.55f,shut+.92f]);
        for(int i=-3;i<=3;i++){
            var block=On(s.Add($"Vertebra {i}",Shape.BevelBlock,new(i*.82f,0,.16f),.66f,.4f,bone,Surface.Ivory),rise);
            On(s.Limb($"Process {i}",new(i*.82f,0,.3f),new(i*.82f-.1f,0,.72f),.2f,bone,Surface.Ivory,kind:Shape.Cone),rise);
            block.StartAt=.02f*Math.Abs(i);
        }
        for(int i=-2;i<=2;i++)
        for(int side=-1;side<=1;side+=2){
            float x=i*1.1f,reach=1-.1f*Math.Abs(i);
            var root=new Vector3(x,side*.3f,.2f);
            var hub=On(s.Hub($"Rib {i}/{side}",root),rise);
            hub.Hinge=SX;
            float open=-side*52;
            hub.Turn.AddRange([(0,open),(shut-.1f,open),(shut,0),(shut+.05f,-side*5),(shut+.12f,0)]);
            hub.StartAt=.12f+.05f*Math.Abs(i);hub.GrowFrom=.12f;hub.Duration=.26f;
            Vector3[] arc=[root,new(x,side*1.6f*reach,.95f),new(x,side*2.3f*reach,2*reach),new(x,side*2.15f*reach,3*reach),
                new(x,side*1.35f*reach,3.72f*reach),new(x,side*.3f*reach,3.98f*reach)];
            for(int j=1;j<arc.Length;j++){
                On(s.Limb($"Rib {i}/{side}/{j}",arc[j-1],arc[j],.34f-.04f*j,bone,Surface.Ivory,kind:j==arc.Length-1?Shape.Cone:Shape.Cylinder),hub);
                if(j<arc.Length-1)On(s.Ovoid($"Knot {i}/{side}/{j}",arc[j],SZ,.33f-.04f*j,.33f-.04f*j,bone,Surface.Ivory),hub);
            }
            var fire=On(s.Light($"Ghost fire {i}/{side}",arc[^1],.9f,main,Surface.Flame,.8f),hub);
            fire.StartAt=hub.StartAt+.2f;
        }
        Brief(s.Light("Seal",new(0,0,3.6f),5.4f,light,Surface.Starburst,1),shut-.02f,.36f,.3f);
        Brief(s.Floor("Frost",new(0,0,.14f),8.4f,light,Surface.Wave,.9f),shut,.6f,.12f);
        Brief(s.Floor("Rime",new(0,0,.12f),7,main,Surface.Fracture,.7f),shut,.9f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var chill=s.Light($"Chill {i}",new(2.1f*MathF.Cos(a),1.2f*MathF.Sin(a),1+.3f*(i%3)),2.6f,main.Lerp(Colors.White,.5f),Surface.Smoke,.45f);
            Brief(chill,shut+.03f*i,.9f,.6f);chill.Travel=SZ*.8f;chill.Lavish=i%2==1;
        }
        s.Lasts(shut+.95f);
        foreach(int m in c.Marks){
            var ice=c.Stage(hit,Places[m]);
            Brief(ice.Light("Bite",new(0,0,1.1f),2.2f,light,Surface.Starburst,.9f),0,.3f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f;
                var foot=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),0);
                var shard=ice.Limb($"Icicle {i}",foot,foot+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.9f+.2f*i),.3f,light.Lerp(Colors.White,.4f),Surface.Plasma,.7f,Shape.Cone);
                shard.Segments=6;Brief(shard,.02f*i,.7f,.2f);
            }
            ice.Lasts(.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.5f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.8f,34);
        Quake(c,born+.03f,.08f,.4f);
        return hit;
    }

    // ── Haunted Feast · chalice ──────────────────────────────────────────────
    // A spectral goblet rises before the Baron. Red light is drawn out of every
    // foe into the bowl, and at the hit the cup tips to him and drains.
    float HauntedFeast(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silver=Rgb(.56f,.64f,.82f),dark=Rgb(.2f,.24f,.36f),blood=Rgb(1,.1f,.12f);
        float hit=c.Contact,born=hit-1.15f,drink=hit-born;
        c.Beats(formed:born+.3f,act:hit-.14f,settle:hit+.12f,end:hit+1);
        var stand=c.Source+c.Facing*3.3f+c.Facing.Cross(Vector3.Up)*1.5f;
        var s=c.Stage(born,stand,Heading(c.Facing),1.7f);
        Ground(s,Vector3.Zero,2.6f,main,light,true,drink+1.15f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3,Vector3.Zero,Vector3.Zero,-SZ*3.2f]);
        rise.PathAt.AddRange([0,.26f,drink+.5f,drink+.85f]);
        // The whole cup tips toward the drinker, back along -X.
        var tip=On(s.Hub("Tip",new(0,0,.1f)),rise);
        tip.Hinge=SY;tip.Turn.AddRange([(0,0),(drink-.14f,0),(drink,-46),(drink+.3f,-46),(drink+.5f,0)]);
        Piece T(Piece p)=>On(p,tip);
        T(s.Add("Foot",Shape.Cylinder,new(0,0,.1f),1.2f,.14f,silver,Surface.Ivory)).Segments=24;
        T(s.Add("Foot ring",Shape.Torus,new(0,0,.18f),1,1,dark,Surface.Runestone)).Thickness=.14f;
        T(s.Limb("Stem",new(0,0,.15f),new(0,0,1.15f),.2f,silver,Surface.Ivory));
        T(s.Ovoid("Knop",new(0,0,.66f),SZ,.5f,.4f,dark,Surface.Runestone));
        for(int i=0;i<2;i++)T(s.Add($"Collar {i}",Shape.Torus,new(0,0,.42f+.5f*i),.3f,.3f,silver,Surface.Ivory)).Thickness=.3f;
        // An upturned cone makes the bowl. The rim, gems and the surface of the drink dress it.
        var bowl=T(s.Add("Bowl",Shape.Cone,new(0,0,1.75f),1.6f,1.3f,silver,Surface.Ivory,new(180,0,0)));
        bowl.Segments=24;
        var rim=T(s.Add("Rim",Shape.Torus,new(0,0,2.4f),1.6f,1.6f,silver,Surface.Ivory));
        rim.Thickness=.07f;rim.Segments=28;
        var band=T(s.Add("Band",Shape.Torus,new(0,0,2.05f),1.22f,1.22f,dark,Surface.Runestone));
        band.Thickness=.08f;band.Segments=24;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            T(s.Ovoid($"Gem {i}",new(.63f*MathF.Cos(a),.63f*MathF.Sin(a),2.05f),SZ,.2f,.2f,blood,Surface.Plasma));
            T(s.Light($"Gem light {i}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),2.05f),.5f,blood,Surface.Spark,.8f));
        }
        var wine=T(s.Add("Draught",Shape.Disc,new(0,0,2.36f),2.3f,2.3f,blood,Surface.Stud,new(90,0,0),.95f));
        wine.StartAt=.45f;wine.GrowFrom=.2f;wine.Duration=drink-.6f;
        var glow=T(s.Light("Bloodlight",new(0,0,2.5f),2.6f,blood,Surface.Corona,.8f));
        glow.StartAt=.45f;glow.FadeIn=.4f;
        T(s.Light("Ghost sheen",new(0,0,1.6f),3.4f,main,Surface.Smoke,.35f));
        Brief(s.Light("Drained",new(-.8f,0,2.3f),4,blood,Surface.Starburst,1),drink-.03f,.36f,.3f);
        Brief(s.Streak("Pour",new(-.7f,0,2.2f),new(-2.6f,0,1.5f),.8f,blood,.9f),drink-.02f,.4f,.4f);
        s.Lasts(drink+1.15f);

        // The siphon: lights leave each foe in turn and arc into the bowl.
        var draw=c.Stage(born,Vector3.Zero);
        var cup=W(stand)+SZ*(2.4f*1.7f);
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.1f;
            for(int i=0;i<3;i++){
                var mote=draw.Light($"Mote {m}/{i}",chest,1.5f,blood,Surface.Spark,1);
                Arc(mote,chest,cup,1.6f+.5f*i,10);
                Brief(mote,.36f+.1f*i+.04f*n,.42f,.6f);mote.Lavish=i==2;
                var tail=draw.Light($"Thread {m}/{i}",chest,1.1f,blood.Lerp(Colors.White,.4f),Surface.Starburst,.8f);
                Arc(tail,chest,cup,1.6f+.5f*i,10);
                Brief(tail,.39f+.1f*i+.04f*n,.42f,.6f);tail.Lavish=true;
            }
            Brief(draw.Light($"Bite {m}",chest,2.4f,blood,Surface.Starburst,.95f),drink-.02f,.3f,.3f);
            Brief(draw.Floor($"Pallor {m}",W(Places[m])+SZ*.1f,3,main,Surface.Wave,.8f),drink,.45f,.15f);
            for(int side=-1;side<=1;side+=2)
                Brief(draw.Limb($"Fang {m}/{side}",chest+new Vector3(0,side*.16f,.75f),chest+new Vector3(0,side*.12f,.2f),.16f,Bone,Surface.Ivory,kind:Shape.Cone),drink-.1f,.5f,.4f);
            n++;
        }
        draw.Lasts(drink+.6f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        return hit;
    }

    // ── Arugal's Curse · moon ────────────────────────────────────────────────
    // A crimson moon climbs over the party and hangs. At the hit it flares and
    // a shaft of red moonlight pins each of them to a curse mark.
    float ArugalsCurse(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color crimson=Rgb(.78f,.1f,.12f),mare=Rgb(.3f,.02f,.06f),glow=Rgb(1,.2f,.16f);
        float hit=c.Contact,born=hit-1.25f,flare=hit-born;
        c.Beats(formed:born+.6f,act:hit-.12f,settle:hit+.12f,end:hit+1.05f);
        var s=c.Stage(born,Vector3.Zero);
        var high=W(c.Centre+new Vector3(-.6f,5.1f,-2.2f));
        var low=W(c.Centre+new Vector3(-.6f,.4f,-2.2f));
        var orbit=s.Hub("Moonrise",high);
        orbit.Path.AddRange([low,high,high,high+SZ*1.5f]);
        orbit.PathAt.AddRange([0,.55f,flare+.45f,flare+.85f]);
        orbit.GrowFrom=.55f;orbit.Duration=.55f;
        orbit.Sizes.AddRange([(0,1),(flare-.1f,1),(flare,1.14f),(flare+.2f,1)]);
        Piece M(Piece p)=>On(p,orbit);
        var disc=M(s.Add("Moon",Shape.Sphere,high,3.3f,3.3f,crimson,Surface.Plasma));
        disc.Segments=32;disc.UvScroll=new(.012f,0);
        // Dark seas sit just proud of the surface.
        (float Lon,float Lat,float Size)[] seas=[(.3f,.4f,1.1f),(1.2f,-.2f,.8f),(-.6f,.1f,1.3f),(.1f,-.6f,.7f),(-1.3f,.5f,.6f),(2.2f,.3f,.9f),(.8f,.7f,.5f)];
        foreach(var (lon,lat,size) in seas){
            var n=new Vector3(MathF.Cos(lat)*MathF.Sin(lon),-MathF.Cos(lat)*MathF.Cos(lon),MathF.Sin(lat));
            M(s.Ovoid($"Sea {lon}",high+n*1.5f,n,size,.34f,mare,Surface.Runestone));
        }
        M(s.Light("Halo",high,6.2f,glow,Surface.Corona,.75f));
        M(s.Light("Blood haze",high,7.4f,crimson,Surface.Smoke,.4f));
        for(int i=0;i<3;i++){
            var cloud=M(s.Light($"Cloud {i}",high+new Vector3(-2.4f+1.2f*i,0,-.6f+.5f*i),3.4f,Rgb(.12f,.05f,.1f),Surface.Smoke,.6f));
            cloud.Blend=Blend.Alpha;cloud.Travel=SX*2.2f;cloud.Duration=flare+.6f;cloud.Lavish=i==1;
        }
        Brief(s.Light("Flare",high,9,glow,Surface.Starburst,1),flare-.03f,.4f,.4f);
        s.Lasts(flare+.9f);
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            Brief(s.Streak($"Moonbeam {m}",high,foot+SZ*.4f,1.5f,glow,.85f,Surface.Helix),flare-.04f,.5f,.6f);
            Brief(s.Streak($"Shaft {m}",high,foot+SZ*.4f,.5f,Colors.White.Lerp(glow,.3f),.9f),flare-.02f,.3f,.6f);
            var mark=s.Floor($"Curse mark {m}",foot+SZ*.09f,3.2f,glow,Surface.Web,.9f);
            mark.StartAt=flare-.05f;mark.FadeIn=.08f;mark.SpinDegreesPerSecond=40;
            var stain=s.Floor($"Stain {m}",foot+SZ*.06f,3,Rgb(.05f,0,.02f),Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=flare-.05f;
            Brief(s.Light($"Howl {m}",foot+SZ*1.1f,2.6f,glow,Surface.Starburst,.9f),flare,.3f,.3f);
            var fog=s.Light($"Dread {m}",foot+SZ*.6f,2.4f,crimson,Surface.Smoke,.5f);
            Brief(fog,flare+.05f,.8f,.6f);fog.Travel=SZ*.9f;fog.Lavish=true;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.5f,0,.5f,5);
        return hit;
    }

    // ── Tide of life · clam ──────────────────────────────────────────────────
    // A great clam rises from a pool before the caster and opens on a glowing
    // pearl. The pearl pulses once and the tide it sends mends every ally.
    float TideOfLife(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.4f,.5f,.66f),ridge=Rgb(.28f,.36f,.52f),flesh=Rgb(.95f,.55f,.68f),nacre=Rgb(.8f,.72f,.78f);
        float hit=c.Contact,born=hit-1.2f,pulse=hit-born;
        c.Beats(formed:born+.76f,act:hit-.12f,settle:hit+.12f,end:hit+1.05f);
        var s=c.Stage(born,c.Source+c.Facing*2.6f,Heading(c.Facing),1.45f);
        Ground(s,Vector3.Zero,4,main,light,true,pulse+1.25f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*1.9f,Vector3.Zero,Vector3.Zero,-SZ*2.1f]);
        rise.PathAt.AddRange([0,.3f,pulse+.6f,pulse+.92f]);
        var back=new Vector3(-1.05f,0,.46f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Lower valve",new(0,0,.36f),SZ,2.3f,.72f,shell,Surface.Ivory));
        R(s.Ovoid("Umbo",back+new Vector3(-.05f,0,-.05f),SY,.5f,1.3f,ridge,Surface.Ivory));
        var lid=R(s.Hub("Lid",back));
        lid.Hinge=SY;lid.Turn.AddRange([(0,0),(.46f,0),(.72f,-60),(pulse+.42f,-60),(pulse+.62f,0)]);
        On(s.Ovoid("Upper valve",new(0,0,.6f),SZ,2.3f,.68f,shell,Surface.Ivory),lid);
        for(int i=-3;i<=3;i++){
            float a=i*.36f;
            var rimPoint=new Vector3(-1.05f+2.2f*MathF.Cos(a),2.2f*MathF.Sin(a)*.52f,0);
            // Raised ribs fan from the hinge on both valves, with a scallop where each meets the lip.
            On(s.Limb($"Rib {i}",back+SZ*.34f,rimPoint with{Z=.74f},.2f,ridge,Surface.Ivory),lid);
            R(s.Limb($"Keel {i}",back-SZ*.22f,rimPoint with{Z=.2f},.2f,ridge,Surface.Ivory));
            On(s.Ovoid($"Scallop {i}",rimPoint with{Z=.62f},SZ,.34f,.2f,shell,Surface.Ivory),lid);
        }
        R(s.Add("Mantle",Shape.Disc,new(.05f,0,.56f),2.5f,2.5f,flesh,Surface.Stud,new(90,0,0))).StartAt=.4f;
        var pearl=R(s.Ovoid("Pearl",new(.2f,0,.86f),SZ,.62f,.62f,nacre,Surface.Ivory));
        pearl.Sizes.AddRange([(0,1),(pulse-.12f,1),(pulse,1.5f),(pulse+.25f,1)]);
        var heart=R(s.Light("Pearl heart",new(.2f,0,.9f),2,flesh.Lerp(Colors.White,.4f),Surface.Corona,.85f));
        heart.StartAt=.55f;heart.FadeIn=.3f;
        heart.Sizes.AddRange([(0,1),(pulse-.12f,1),(pulse,2.4f),(pulse+.4f,1)]);
        R(s.Light("Sheen",new(.2f,0,.9f),.9f,Colors.White,Surface.Spark,.8f)).StartAt=.6f;
        Brief(s.Light("Pulse",new(.2f,0,.9f),5.5f,light,Surface.Starburst,1),pulse-.03f,.36f,.3f);
        Brief(s.Floor("Tide",new(0,0,.12f),9,main,Surface.Wave,.9f),pulse,.7f,.12f);
        Brief(s.Floor("Second tide",new(0,0,.14f),7,light,Surface.Wave,.7f),pulse+.14f,.7f,.12f).Lavish=true;
        s.Lasts(pulse+1.25f);
        Quake(c,hit,.05f,.3f);
        foreach(int m in c.Marks){
            var mend=c.Stage(hit,Places[m]);
            Brief(mend.Floor("Pool",new(0,0,.08f),2.8f,main,Surface.Wave,.85f),.04f,.7f,.2f);
            var bubble=mend.Add("Bubble",Shape.Sphere,new(0,0,1.1f),2.5f,2.7f,light,Surface.Plasma,default,.22f);
            bubble.Segments=24;Brief(bubble,.04f,.75f,.5f);bubble.UvScroll=new(.1f,.2f);
            Brief(mend.Light("Mended",new(0,0,1.2f),2.4f,flesh.Lerp(Colors.White,.5f),Surface.Starburst,.8f),.04f,.4f,.4f);
            for(int i=0;i<7;i++){
                float a=i*2.399963f;
                var drop=mend.Light($"Pearl drop {i}",new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.3f),.42f,nacre,Surface.Spark,.95f);
                Brief(drop,.05f*i,.7f);drop.Travel=SZ*(1.8f+.2f*(i%3));drop.Lavish=i>3;
            }
            mend.Lasts(1);
        }
        return hit;
    }

    // ── Avalanche · boulders ─────────────────────────────────────────────────
    // Boulders are heaved out of the ground before the caster, stand as a heap,
    // then roll and bound through the enemy line. The floor breaks under them.
    float Avalanche(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.4f,.36f,.34f),dark=Rgb(.24f,.22f,.22f);
        float hit=c.Contact,born=hit-1.15f,run=hit-.42f-born,pass=hit-born;
        c.Beats(formed:born+.42f,act:born+run,settle:hit+.14f,end:hit+1.1f);
        var s=c.Stage(born,c.Source,Heading(c.Line));
        float far=c.Line.Length();
        s.Floor("Torn earth",new(2,0,.05f),5,Rgb(.03f,.02f,.02f),Surface.Veil,.7f).Blend=Blend.Alpha;
        Brief(s.Floor("Heave",new(2,0,.1f),4.6f,main,Surface.Fracture,.9f),.02f,1.2f);
        for(int i=0;i<5;i++){
            float r=.66f+.16f*(i%3),lane=(i-2)*c.Spread*.36f;
            var heap=new Vector3(1.7f+.7f*(i%2),lane*.3f,r);
            var hub=s.Hub($"Boulder {i}",heap);
            hub.Path.AddRange([heap-SZ*(2*r+.6f),heap,heap,new(far,lane,r),new(far+3.6f,lane*1.3f,r)]);
            hub.PathAt.AddRange([.03f*i,.24f+.03f*i,run+.04f*i,pass+.03f*i,pass+.36f]);
            float start=run+.04f*i,radius=r,phase=i*1.3f;
            var from=heap;
            // Roll at the rate the ground passes underneath, and bound a little.
            hub.Animate=(p,t)=>{
                if(t<start)return;
                float travelled=(p.Node.Position-from).Length();
                p.Node.Basis=new Basis(SY,travelled/radius);
                p.Node.Position+=SZ*(.42f*MathF.Abs(MathF.Sin(travelled*.55f+phase)));
            };
            On(s.Ovoid($"Core {i}",heap,new(1,.3f,.2f),1.7f*r,1.5f*r,dark,Surface.Runestone),hub);
            for(int k=0;k<3;k++){
                var facet=On(s.Add($"Facet {i}/{k}",Shape.BevelBlock,heap+new Vector3(.24f*r*(k-1),.2f*r*(1-k),.14f*r*(k-1)),1.62f*r,1.22f*r,k==1?rock:rock*.8f,Surface.Runestone,new(i*40+k*55,25+k*40,70*k)),hub);
            }
            On(s.Ovoid($"Seam {i}",heap,new(1,.3f,.2f),1.9f*r,1.7f*r,main,Surface.Plasma,.3f),hub).UvScroll=new(.2f,.1f);
            var dust=s.Light($"Dust {i}",heap with{Z=.4f},2.4f,Rgb(.5f,.45f,.42f),Surface.Smoke,.5f);
            dust.Path.AddRange([heap with{Z=.4f},new(far,lane,.5f)]);dust.PathAt.AddRange([start,pass+.03f*i]);
            dust.StartAt=0;Brief(dust,start,pass-start+.3f,.6f);
            dust.PathAt[0]=0;dust.PathAt[1]=pass-start;
        }
        s.Lasts(pass+.45f);
        var ground=c.Stage(hit,c.Centre,Heading(c.Line),c.Spread/3.2f);
        Fissures(ground,main,light);
        ground.Lasts(1.2f);
        foreach(int m in c.Marks){
            var rubble=c.Stage(hit+.2f,Places[m]);
            Brief(rubble.Light("Second blow",new(0,0,.9f),2.4f,light,Surface.Starburst,.9f),0,.26f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var chip=rubble.Add($"Chip {i}",Shape.BevelBlock,default,.36f,.3f,dark,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(0,0,.3f),new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.15f),1.1f,8);
                Brief(chip,.02f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            rubble.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,5);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,44,true);
        Quake(c,born+.03f,.07f,.3f);Quake(c,born+run,.09f,.45f);Quake(c,hit+.2f,.12f,.3f);
        return born+run;
    }

    // ── Starfall · star ──────────────────────────────────────────────────────
    // A spiked star crystal forms high over the enemy, hangs turning, then
    // plunges into the middle of them and shatters.
    float Starfall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color crystal=Rgb(.78f,.74f,.58f),core=Rgb(.95f,.9f,.7f);
        float hit=c.Contact,born=hit-1.25f,fall=hit-.3f-born,land=hit-born;
        c.Beats(formed:born+.5f,act:born+fall,settle:hit+.1f,end:hit+1.15f);
        var s=c.Stage(born,Vector3.Zero);
        var high=W(c.Centre+new Vector3(-1.2f,6,-2.4f));
        var ground=W(c.Centre)+SZ*.9f;
        var hub=s.Hub("Star",high);
        hub.Path.AddRange([high,high,ground,ground]);
        hub.PathAt.AddRange([0,fall,land,land+.2f]);
        hub.GrowFrom=.06f;hub.Duration=.46f;hub.SpinDegreesPerSecond=70;
        hub.EndAtDuration=false;
        Piece R(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=land+.12f-p.StartAt;p.FadeOut=0;return p;}
        R(s.Ovoid("Heart",high,SZ,1.15f,1.15f,core,Surface.Plasma));
        Vector3[] arms=[SZ,-SZ,SX,-SX,SY,-SY];
        for(int i=0;i<arms.Length;i++){
            float len=i<2?2.5f:1.6f;
            var spike=R(s.Add($"Ray {i}",Shape.FacetedBlade,high+arms[i]*(len*.5f+.25f),.56f,len,crystal,Surface.Runestone,Aim(arms[i])));
            spike.StartAt=.04f*i;
            var fire=R(s.Add($"Ray light {i}",Shape.FacetedBlade,high+arms[i]*(len*.5f+.25f),.66f,len+.1f,main,Surface.Plasma,Aim(arms[i]),.4f));
            fire.StartAt=.04f*i;
            R(s.Light($"Point {i}",high+arms[i]*(len+.25f),.9f,light,Surface.Starburst,.9f)).StartAt=.04f*i+.1f;
        }
        for(int i=0;i<8;i++){
            var d=new Vector3(i%2==0?1:-1,i/2%2==0?1:-1,i/4==0?1:-1).Normalized();
            R(s.Limb($"Facet {i}",high+d*.3f,high+d*1.05f,.5f,crystal,Surface.Runestone,kind:Shape.Cone)).StartAt=.2f+.02f*i;
        }
        R(s.Light("Starlight",high,5.2f,light,Surface.Corona,.7f));
        R(s.Light("Glare",high,3,Colors.White,Surface.Starburst,.8f));
        var tail=R(s.Streak("Tail",high+new Vector3(.9f,-1.8f,5.4f),high+SZ*.6f,1.9f,main,.85f));
        tail.StartAt=fall+.04f;tail.FadeIn=.08f;
        s.Lasts(land+.2f);
        var crater=c.Stage(hit,c.Centre,Heading(c.Line),c.Spread/3.2f);
        Fissures(crater,main,light);
        Brief(crater.Light("Nova",new(0,0,1),8,light,Surface.Starburst,1),-.02f,.4f,.35f);
        for(int i=0;i<10;i++){
            float a=i*2.399963f,far=1.6f+.5f*(i%3);
            var shard=crater.Add($"Shard {i}",Shape.FacetedBlade,default,.3f,.9f+.2f*(i%3),crystal,Surface.Runestone,new(i*33,40,i*71));
            Arc(shard,new(0,0,.8f),new(far*MathF.Cos(a),far*MathF.Sin(a),.2f),1.5f+.4f*(i%4),8);
            Brief(shard,.1f+.01f*i,.6f+.05f*(i%4));shard.SwingDegrees=400;shard.Lavish=i>5;
            var spark=crater.Light($"Shard light {i}",default,.7f,light,Surface.Spark,.9f);
            spark.Path.AddRange(shard.Path);Brief(spark,shard.StartAt,shard.Duration);spark.Lavish=true;
        }
        crater.Lasts(1.2f);
        foreach(int m in c.Marks){
            var echo=c.Stage(hit+.2f,Places[m]);
            var spike=echo.Add("Splinter",Shape.FacetedBlade,new(0,0,.7f),.5f,1.8f,crystal,Surface.Runestone);
            Sculpt.Arrive(spike,-SZ*1.6f,0,.1f);spike.EndAtDuration=true;spike.Duration=.55f;spike.FadeOut=.1f;
            spike.PathAt.AddRange([0,.1f]);
            Brief(echo.Light("Splinter light",new(0,0,1),2.4f,light,Surface.Starburst,.9f),0,.28f,.3f);
            Brief(echo.Floor("Ring",new(0,0,.15f),3,main,Surface.Wave,.8f),0,.4f,.15f).Lavish=true;
            echo.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,hit+.2f,.11f,.3f);
        return born+fall;
    }

    // ── Magma Shackles · shackles ────────────────────────────────────────────
    // Two iron jaws and their chains rise open around each foe, glowing from the
    // forge. They snap shut at the hit and the chains haul tight.
    float MagmaShackles(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.12f,.11f,.13f),hot=main;
        float hit=c.Contact,born=hit-.95f,snap=hit-born;
        c.Beats(formed:born+.3f,act:hit-.09f,settle:hit+.12f,end:hit+1);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/1.7f,1.15f,1.7f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            s.Floor("Scorch",new(0,0,.05f),3.6f,Rgb(.04f,.01f,.01f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(s.Floor("Forge crack",new(0,0,.1f),3.4f,hot,Surface.Fracture,.9f),.02f,1.4f);
            var rise=s.Hub("Rise",default);
            rise.Path.AddRange([-SZ*1.7f,Vector3.Zero,Vector3.Zero,-SZ*.14f,-SZ*.14f,-SZ*1.9f]);
            rise.PathAt.AddRange([0,.18f,snap,snap+.1f,snap+.5f,snap+.85f]);
            const float ring=.66f,waist=1;
            var hinge=new Vector3(-ring,0,waist);
            for(int side=-1;side<=1;side+=2){
                var jaw=On(s.Hub($"Jaw {side}",hinge),rise);
                jaw.Hinge=SZ;jaw.Turn.AddRange([(0,side*64),(snap-.09f,side*64),(snap,0),(snap+.04f,side*4),(snap+.1f,0)]);
                Vector3 On2(float phi)=>new(ring*MathF.Cos(phi),side*ring*MathF.Sin(phi),waist);
                for(int j=0;j<5;j++){
                    float a=MathF.PI-j*MathF.PI/5,b=MathF.PI-(j+1)*MathF.PI/5;
                    On(s.Limb($"Band {side}/{j}",On2(a),On2(b),.34f,iron,Surface.Runestone),jaw);
                    On(s.Limb($"Heat {side}/{j}",On2(a),On2(b),.4f,hot,Surface.Plasma,.4f),jaw);
                    On(s.Ovoid($"Rivet {side}/{j}",On2(b),SZ,.42f,.42f,iron,Surface.Runestone),jaw);
                }
                // A staple in the floor and seven links up to the band.
                var post=new Vector3(0,side*1.45f,.12f);
                var staple=On(s.Add($"Staple {side}",Shape.Torus,post,.62f,.62f,iron,Surface.Runestone,new(90,0,90)),rise);
                staple.Thickness=.24f;
                var grip=new Vector3(0,side*(ring+.1f),waist);
                for(int k=0;k<7;k++){
                    float t=(k+.5f)/7;
                    var at=post.Lerp(grip,t)-SZ*(.3f*MathF.Sin(t*MathF.PI));
                    var link=On(s.Add($"Link {side}/{k}",Shape.Torus,at,.44f,.44f,k%2==0?iron:Rgb(.3f,.27f,.28f),Surface.Runestone,k%2==0?new(90,0,90):new(0,35*side,0)),rise);
                    link.Thickness=.28f;link.Segments=12;link.StartAt=.02f*k;
                    // The slack comes out when the jaws close.
                    var taut=post.Lerp(grip,t);
                    link.Path.AddRange([at,at,taut]);link.PathAt.AddRange([0,snap,snap+.08f]);
                    if(k%2==0){
                        var ember=On(s.Light($"Link glow {side}/{k}",at,1,hot,Surface.Spark,.9f),rise);
                        ember.Path.AddRange([at,at,taut]);ember.PathAt.AddRange([0,snap,snap+.08f]);ember.Lavish=true;
                    }
                }
            }
            On(s.Add("Lock",Shape.BevelBlock,new(ring+.05f,0,waist),.34f,.44f,iron,Surface.Runestone),rise).StartAt=snap-.02f;
            Brief(s.Light("Clang",new(ring,0,waist),4.2f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),snap-.02f,.32f,.3f);
            Brief(s.Floor("Shock",new(0,0,.14f),3.8f,hot,Surface.Wave,.9f),snap,.5f,.15f);
            var smoke=s.Light("Smoke",new(0,0,1.2f),2.6f,Rgb(.2f,.12f,.1f),Surface.Smoke,.5f);
            smoke.Blend=Blend.Alpha;Brief(smoke,snap+.05f,.8f,.6f);smoke.Travel=SZ*1.1f;smoke.Lavish=true;
            s.Lasts(snap+.9f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,5);
        Scatter(fx,c.Pal,Up,0,.7f,36);
        Quake(c,born+.03f,.06f,.3f);
        return hit;
    }

    // ── Sulfuras · volcano ───────────────────────────────────────────────────
    // The hammer's brand burns into the floor before the Firelord and the ground
    // breaks open. A cinder cone climbs out of it, smoulders and swells, then
    // erupts: a column of fire, a flood of molten cracks under the whole party
    // and a burning bomb for each of them. It sinks back into its own crater.
    float Sulfuras(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color basalt=Rgb(.2f,.17f,.17f),ash=Rgb(.13f,.11f,.11f),lava=Rgb(1,.5f,.12f),white=Colors.White.Lerp(lava,.25f);
        float hit=c.Contact,born=hit-1.8f,erupt=hit-.55f-born,land=hit-born;
        c.Beats(formed:born+.55f,act:born+erupt,settle:hit+.14f,end:hit+1.3f);
        var seat=c.Centre-c.Line.Normalized()*Math.Min(4.6f,c.Line.Length()*.45f);
        const float size=1.6f;
        var s=c.Stage(born,seat,Heading(c.Line),size);
        Ground(s,Vector3.Zero,6.4f,main,light,false,land+1.25f);
        // Sulfuras leaves its mark first: a toothed ring that turns as the floor gives way.
        var brand=s.Floor("Brand",new(0,0,.11f),7.6f,white,Surface.Sundial,.95f);
        Brief(brand,0,.9f,.5f);brand.SpinDegreesPerSecond=70;
        Brief(s.Light("Hammer fall",new(0,0,.8f),7,white,Surface.Starburst,1),0,.3f,.3f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3.2f,Vector3.Zero,Vector3.Zero,-SZ*3.4f]);
        rise.PathAt.AddRange([.12f,.55f,land+.6f,land+.98f]);
        // It shudders harder as the pressure builds.
        rise.Animate=(p,t)=>{if(t>.2f&&t<erupt+.35f)p.Node.Position+=SX*((.02f+.05f*Math.Clamp(t/erupt,0,1))*MathF.Sin(t*74));};
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Skirt",new(0,0,.1f),SZ,5.6f,1.2f,ash,Surface.Plasma));
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12,lean=i%2==0?1:.88f;
            var foot=new Vector3(2.2f*MathF.Cos(a),2.2f*MathF.Sin(a),.1f);
            var lip=new Vector3(.9f*MathF.Cos(a+.2f),.9f*MathF.Sin(a+.2f),2.3f*lean);
            var flank=R(s.Limb($"Flank {i}",foot,lip,1.5f,i%2==0?basalt:ash,Surface.Plasma));
            flank.Segments=7;flank.StartAt=.12f+.02f*i;
            var crag=R(s.Limb($"Crag {i}",lip-SZ*.2f,lip+new Vector3(.14f*MathF.Cos(a),.14f*MathF.Sin(a),.5f*lean),.52f,basalt,Surface.Runestone,kind:Shape.Cone));
            crag.Segments=6;crag.StartAt=.12f+.02f*i;
            // Lava finds every other gully and brightens until the eruption.
            if(i%2==0){
                var run=R(s.Streak($"Lava run {i}",foot*1.2f+SZ*.2f,lip*1.3f+SZ*.1f,.95f,lava,1));
                run.StartAt=.5f+.06f*i;run.FadeIn=.35f;
                var core=R(s.Streak($"Lava core {i}",foot*1.2f+SZ*.22f,lip*1.3f+SZ*.12f,.4f,white,.9f));
                core.StartAt=.7f+.06f*i;core.FadeIn=.3f;
            }
            if(i%3==0){
                var vent=R(s.Light($"Vent {i}",foot*.75f+SZ*1.1f,1.1f,lava,Surface.Flame,.9f));
                vent.StartAt=.6f+.07f*i;vent.FlashEvery=.34f;vent.FlashOn=.22f;vent.Lavish=i==6;
            }
        }
        var throat=R(s.Add("Throat",Shape.Disc,new(0,0,2.1f),3.4f,3.4f,lava,Surface.Stud,new(90,0,0),1));
        throat.StartAt=.45f;throat.FadeIn=.2f;
        var crown=R(s.Light("Crater glow",new(0,0,2.4f),3.6f,lava,Surface.Corona,.85f));
        crown.StartAt=.45f;crown.Sizes.AddRange([(0,1),(erupt-.5f,1.3f),(erupt-.08f,1.9f),(erupt,3),(erupt+.5f,1.4f)]);
        crown.Sparks=(lava,40,3,1.8f);
        for(int i=0;i<4;i++){
            var puff=s.Light($"Smoke {i}",new(0,0,2.6f),2+.3f*i,Rgb(.1f,.08f,.08f),Surface.Smoke,.7f);
            puff.Blend=Blend.Alpha;Brief(puff,.55f+.17f*i,.9f,.5f);puff.Travel=new Vector3(.4f,0,2.6f);puff.Lavish=i%2==1;
        }
        // The eruption: a wide column with a white core, tongues of flame up its
        // height, two quakes across the floor and a flood of molten cracks.
        Brief(s.Streak("Column",new(0,0,2),new(0,0,11),4.6f,lava,1),erupt,.85f,.3f);
        Brief(s.Streak("White heat",new(0,0,2),new(0,0,9),1.7f,white,1),erupt,.6f,.3f);
        for(int i=0;i<3;i++)
            Brief(s.Light($"Fountain {i}",new(0,0,3.4f+1.9f*i),5.6f-.7f*i,i==0?white:lava,Surface.Flame,1),erupt+.05f*i,.75f,.4f);
        Brief(s.Light("Eruption",new(0,0,2.8f),11,white,Surface.Starburst,1),erupt-.02f,.45f,.3f);
        Brief(s.Floor("Quake",new(0,0,.14f),11,main,Surface.Wave,.95f),erupt,.6f,.1f);
        Brief(s.Floor("Second quake",new(0,0,.16f),13,light,Surface.Wave,.8f),erupt+.16f,.7f,.1f).Lavish=true;
        var flood=s.Floor("Molten flood",new(0,0,.12f),13,light,Surface.Fracture,1);
        Brief(flood,erupt+.05f,land-erupt+1,.3f);flood.FadeOut=.5f;
        var sheet=s.Floor("Heat sheet",new(0,0,.1f),12,lava*.6f,Surface.Stud,.4f);
        Brief(sheet,erupt+.05f,land-erupt+.9f,.25f);sheet.FadeOut=.5f;
        for(int i=0;i<12;i++){
            float a=i*2.399963f,far=2.6f+.7f*(i%4);
            var gob=s.Add($"Spatter {i}",Shape.Sphere,default,.34f+.1f*(i%3),.34f+.1f*(i%3),i%2==0?lava:white,Surface.Plasma,default,.95f);
            Arc(gob,new(0,0,2.3f),new(far*MathF.Cos(a),far*MathF.Sin(a),.15f),3+.6f*(i%4),10);
            Brief(gob,erupt+.02f*i,.7f+.06f*(i%4));gob.Lavish=i>6;
        }
        var cloud=s.Light("Ash cloud",new(0,0,5.4f),7.5f,Rgb(.12f,.09f,.08f),Surface.Smoke,.75f);
        cloud.Blend=Blend.Alpha;Brief(cloud,erupt+.12f,1.4f,.6f);cloud.Travel=SZ*1.8f;
        s.Lasts(land+1.28f);

        // One bomb for each foe, thrown from the crater to land on the hit. Each
        // drags fire behind it and leaves its target standing in flame.
        var bombs=c.Stage(born,Vector3.Zero);
        var mouth=W(seat)+SZ*(2.3f*size);
        int n=0;
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var end=floor+SZ*.6f;
            var hub=bombs.Hub($"Bomb {m}",mouth);
            Arc(hub,mouth,end,4.2f+.6f*(n%3),12);
            float flight=land-erupt-.03f*(n%3);
            for(int k=0;k<=12;k++)hub.PathAt.Add(flight*k/12f);
            hub.StartAt=erupt+.03f*(n%3);hub.Duration=flight;hub.EndAtDuration=true;hub.SwingDegrees=500;
            Piece B(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=flight;p.FadeOut=0;return p;}
            B(bombs.Ovoid($"Clinker {m}",mouth,new(1,.4f,.2f),1.3f,1.6f,ash,Surface.Plasma));
            B(bombs.Ovoid($"Molten {m}",mouth,new(1,.4f,.2f),1.42f,1.72f,lava,Surface.Plasma,.75f));
            // The light and the fire it drags do not tumble with the rock.
            foreach(var (name,width,surface,tint) in new[]{("Bomb light",3.4f,Surface.Spark,lava),("Bomb fire",2.4f,Surface.Flame,white)}){
                var trail=bombs.Light($"{name} {m}",mouth,width,tint,surface,.95f);
                trail.Path.AddRange(hub.Path);trail.PathAt.AddRange(hub.PathAt);
                trail.StartAt=hub.StartAt;trail.Duration=flight;trail.EndAtDuration=true;trail.FadeOut=0;
            }
            Brief(bombs.Light($"Blast {m}",end,4.6f,white,Surface.Starburst,1),land-.02f,.34f,.3f);
            Brief(bombs.Floor($"Burn {m}",floor+SZ*.1f,3.8f,lava,Surface.Fracture,1),land,1.2f);
            Brief(bombs.Floor($"Blast ring {m}",floor+SZ*.14f,4.4f,main,Surface.Wave,.9f),land,.5f,.15f).Lavish=true;
            for(int i=0;i<2;i++){
                var fire=bombs.Light($"Fire {m}/{i}",floor+new Vector3(.3f*(i*2-1),.2f*(1-i*2),.9f),1.9f,i==0?lava:white,Surface.Flame,.95f);
                Brief(fire,land+.04f*i,.9f,.5f);fire.Lavish=i==1;
            }
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+n;
                var gob=bombs.Add($"Gob {m}/{i}",Shape.Sphere,default,.32f,.32f,lava,Surface.Plasma,default,.9f);
                Arc(gob,end,end+new Vector3(1.4f*MathF.Cos(a),1.4f*MathF.Sin(a),-.4f),1.2f,6);
                Brief(gob,land+.01f*i,.5f);gob.Lavish=i>2;
            }
            n++;
        }
        bombs.Lasts(land+1.28f);
        var fx=Sparks(c,seat,born+erupt);
        Flash(fx,c.Pal,Up*2.5f,0,.8f,8);
        Scatter(fx,c.Pal,Up*3,0,1,60,true);
        var fall=Sparks(c,c.Centre,hit);
        Flash(fall,c.Pal,Up,0,.5f,6);
        Scatter(fall,c.Pal,Up*.3f,0,.9f,48,true);
        Quake(c,born,.12f,.3f);Quake(c,born+.2f,.07f,erupt-.25f);Quake(c,born+erupt,.3f,.8f);
        return born+.05f;
    }
}
