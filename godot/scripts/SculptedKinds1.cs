using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures, first group. Each belongs to one family and is
// its identifying cast. The subject keeps its own colours and only its light
// takes the caster's palette. Times are 1x turn seconds.
//   Human Wizard    a thundercloud gathers, drifts over the enemy and strikes each foe
//   Troll Magi      a carved mask rises behind the enemy and its jaw drops open on the hit
//   Riverpaw Gnoll  a bolas whirls in, wraps the victim's legs and tightens twice more
//   Kobold Miner    a timber mineshaft frame rises over the line, snaps and caves in
//   Forest Bear     a tall pine cracks at its base and falls across the whole line
//   Mine Spider     a great spider comes down on a thread and sprays venom on every foe
//   Orc Raider      three spiked log barricades slam in around the victim, one per hit
//   Storm Harpy     a fan of black quill feathers opens, sweeps and darts a feather at each foe
//   Wind Spirit     the Workshop's wings unfold behind the party and beat once
public partial class Valley
{
    static Sculptor[] Kinds1Table()=>[
        new("kind:1","thundercloud",(v,c)=>v.SculptHumanWizard(c),.18f),
        new("kind:2","mask",(v,c)=>v.SculptTrollMagi(c),.08f),
        new("kind:3","bolas",(v,c)=>v.SculptRiverpawGnoll(c),.14f,CastMode.Close),
        new("kind:5","mineshaft",(v,c)=>v.SculptKoboldMiner(c),.24f),
        new("kind:7","felled pine",(v,c)=>v.SculptForestBear(c),.26f,CastMode.Close),
        new("kind:8","spider",(v,c)=>v.SculptMineSpider(c),.08f),
        new("kind:9","barricade",(v,c)=>v.SculptOrcRaider(c),.18f,CastMode.Close),
        new("kind:10","feather fan",(v,c)=>v.SculptStormHarpy(c),.16f),
        new("kind:13","wings",(v,c)=>v.SculptWindSpirit(c),0)];

    // Euler for a part whose own X runs along one direction and whose own Z runs along another.
    static Vector3 K1Pose(Vector3 along,Vector3 up)
    {
        var x=along.Normalized();
        var z=up-up.Dot(x)*x;
        if(z.LengthSquared()<.0001f){z=MathF.Abs(x.Z)>.9f?SX:SZ;z-=z.Dot(x)*x;}
        z=z.Normalized();
        var y=z.Cross(x);
        return new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    }
    // A square-hewn beam between two points.
    static Piece K1Beam(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Surface surface=Surface.Bark)
    {
        var d=b-a;
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,d.Length(),section,tint,surface,K1Pose(d,MathF.Abs(d.Normalized().Z)>.9f?SX:SZ));
    }
    // A flat card. Its width runs across and the top of its artwork points up.
    static Piece K1Card(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null)
        =>s.Add(name,Shape.Rect,centre,w,h,tint,surface,K1Pose(across,up),glow);
    // A jagged bolt with a white core and one short fork, shown for a moment.
    static void K1Bolt(Sculpt s,string name,Vector3 from,Vector3 to,float width,Color tint,float start,float life,int seed,bool lavish=false)
    {
        var d=to-from;
        var side=d.Cross(SX);
        side=side.LengthSquared()>.01f?side.Normalized():SY;
        var other=d.Cross(side).Normalized();
        const int steps=6;
        var last=from;
        for(int i=1;i<=steps;i++){
            float t=i/(float)steps;
            float sway=i==steps?0:d.Length()*.09f;
            var next=from+d*t+side*(sway*MathF.Sin(seed*1.7f+i*2.4f))+other*(sway*MathF.Cos(seed*2.3f+i*1.9f));
            var arm=s.Limb($"{name}/{i}",last,next,width,tint,Surface.Plain,.9f);
            Brief(arm,start,life);arm.Lavish=lavish;
            var core=s.Limb($"{name} core/{i}",last,next,width*.4f,Colors.White,Surface.Plain,1);
            Brief(core,start,life);core.Lavish=lavish;
            if(i==3){
                var fork=s.Limb($"{name} fork",next,next+d*.16f+side*(d.Length()*.16f),width*.6f,tint,Surface.Plain,.8f);
                Brief(fork,start,life*.8f);fork.Lavish=true;
            }
            last=next;
        }
    }
    // The widest direction across the marked line, or across the lane when there is one mark.
    Vector3 K1Across(Casting c)
    {
        var wide=Vector3.Zero;
        foreach(int a in c.Marks)
            foreach(int b in c.Marks){
                var d=Places[b]-Places[a];
                d.Y=0;
                if(d.LengthSquared()>wide.LengthSquared())wide=d;
            }
        if(wide.LengthSquared()<.5f){
            var lane=c.Line.LengthSquared()>.01f?c.Line:c.Facing;
            wide=lane.Cross(Vector3.Up);
        }
        return wide.Normalized();
    }

    // ── Human Wizard · Stormfront · thundercloud ─────────────────────────────
    // A dark anvil-topped cloud gathers over the caster, drifts over the enemy
    // line and swells. On the hit a forked bolt drops from its belly onto each
    // foe, with rain and a scorched ring under every one.
    float SculptHumanWizard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color grey=Rgb(.44f,.47f,.55f),slate=Rgb(.2f,.22f,.3f),pale=Rgb(.62f,.65f,.72f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),strike=hit-born;
        float gathered=.34f,over=Math.Min(.95f,strike-.4f);
        c.Beats(formed:born+over,act:hit-.1f,settle:hit+.12f,end:hit+1.05f);
        var s=c.Stage(born,Vector3.Zero);
        // The party's side of the field has less headroom than the enemy's.
        var start=W(c.Source)+SZ*(c.Who.Enemy?4.3f:3.7f);
        var above=W(c.Centre)+SZ*(c.Who.Enemy?3.5f:4.3f);
        var along=W(c.Line);
        along=along.LengthSquared()>.01f?along.Normalized():SX;
        var across=W(c.Line.Cross(Vector3.Up));
        across=across.LengthSquared()>.01f?across.Normalized():SY;
        float wide=Math.Clamp(c.Spread/2.6f,1,1.45f),bulk=c.Who.Enemy?.8f:1;
        var hub=s.Hub("Cloud",start);
        hub.Path.AddRange([start,start,above,above]);
        hub.PathAt.AddRange([0,gathered,over,strike+2]);
        hub.Sizes.AddRange([(0,.35f*bulk),(gathered,.82f*bulk),(over,bulk),(strike-.14f,1.12f*bulk),(strike,1.26f*bulk),(strike+.3f,1.05f*bulk)]);
        hub.Animate=(p,t)=>p.Node.Position+=SZ*(.07f*MathF.Sin(t*3.1f));
        Vector3 C(float a,float b,float z)=>start+along*a+across*(b*wide)+SZ*z;
        Piece R(Piece p,float late=0){On(p,hub);p.StartAt=late;p.FadeIn=.18f;return p;}
        // The body, a darker belly underneath, puffs on top and the flat anvil over them.
        R(s.Ovoid("Body",C(0,0,0),across,1.9f,3.4f*wide,grey,Surface.Ivory));
        R(s.Ovoid("Belly",C(-.1f,0,-.5f),across,1.45f,2.2f*wide,slate,Surface.Ivory),.02f);
        R(s.Ovoid("Belly left",C(.1f,.75f,-.42f),across,1.5f,1.7f*wide,slate,Surface.Ivory),.04f);
        R(s.Ovoid("Belly right",C(0,-.75f,-.4f),across,1.5f,1.6f*wide,slate,Surface.Ivory),.06f);
        (float A,float B,float Z,float W)[] puffs=[(.45f,-.95f,.4f,1.35f),(-.4f,-.45f,.5f,1.5f),(.35f,.1f,.6f,1.6f),(-.35f,.6f,.48f,1.45f),
            (.4f,1.05f,.36f,1.3f),(-.55f,-1.2f,.15f,1.2f),(-.5f,1.25f,.12f,1.2f),(.75f,-.3f,.1f,1.25f),(.7f,.55f,.08f,1.2f)];
        for(int i=0;i<puffs.Length;i++){
            var (a,b,z,w)=puffs[i];
            R(s.Ovoid($"Puff {i}",C(a,b,z),SZ,w,w*.82f,i%3==0?pale:grey,Surface.Ivory),.03f*i).Lavish=i>6;
        }
        R(s.Ovoid("Anvil",C(.1f,0,.98f),SZ,2.9f,.6f,pale,Surface.Ivory),.2f);
        R(s.Ovoid("Anvil left",C(0,.9f,.94f),SZ,2.2f,.5f,pale,Surface.Ivory),.23f);
        R(s.Ovoid("Anvil right",C(.15f,-.9f,.92f),SZ,2.2f,.5f,grey,Surface.Ivory),.26f);
        // Light moves inside it before it breaks.
        for(int i=0;i<2;i++){
            var flicker=R(s.Light($"Flicker {i}",C(.2f*(i*2-1),.6f*(i*2-1),-.2f),2.6f,light,Surface.Spark,.9f),gathered+.1f*i);
            flicker.FlashEvery=.21f+.08f*i;flicker.FlashOn=.06f;flicker.FadeIn=0;
        }
        var charge=s.Light("Charge",C(0,0,-.5f),4.4f,Colors.White.Lerp(light,.5f),Surface.Starburst,1);
        On(Brief(charge,strike-.04f,.3f,.4f),hub);
        var shade=s.Floor("Cloud shadow",W(c.Source)+SZ*.05f,4.6f*wide,Rgb(.02f,.03f,.05f),Surface.Veil,.55f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        shade.Path.AddRange([W(c.Source)+SZ*.05f,W(c.Source)+SZ*.05f,W(c.Centre)+SZ*.05f,W(c.Centre)+SZ*.05f]);
        shade.PathAt.AddRange([0,gathered,over,strike+2]);

        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var chest=foot+SZ*(Math.Max(1.2f,bodies[m])*.8f);
            var lean=foot-W(c.Centre);
            var from=above+new Vector3(lean.X*.45f,lean.Y*.45f,-.75f);
            K1Bolt(s,$"Bolt {m}",from,chest,.2f,light,strike-.02f,.2f,m);
            K1Bolt(s,$"Second bolt {m}",from+along*.3f,chest,.13f,main,strike+.12f,.1f,m+5,true);
            Brief(s.Light($"Thunder {m}",chest,3,Colors.White.Lerp(light,.4f),Surface.Starburst,1),strike-.02f,.26f,.3f);
            var scorch=s.Floor($"Scorch {m}",foot+SZ*.06f,2.4f,Rgb(.03f,.02f,.03f),Surface.Veil,.75f);
            scorch.Blend=Blend.Alpha;scorch.StartAt=strike;scorch.FadeIn=.06f;
            Brief(s.Floor($"Scorch ring {m}",foot+SZ*.1f,3.2f,main,Surface.Wave,.9f),strike,.5f,.15f);
            Brief(s.Floor($"Burn {m}",foot+SZ*.08f,2.6f,light,Surface.Fracture,.9f),strike,.8f);
            for(int i=0;i<6;i++){
                var top=from+new Vector3(.5f*MathF.Cos(i*2.4f),.5f*MathF.Sin(i*2.4f),-.3f);
                var drop=s.Streak($"Rain {m}/{i}",top+SZ*.7f,top,.1f,pale,.7f);
                drop.Path.AddRange([drop.Origin,new Vector3(foot.X+.7f*MathF.Cos(i*2.4f),foot.Y+.7f*MathF.Sin(i*2.4f),foot.Z+.5f)]);
                Brief(drop,strike-.34f+.07f*i,.3f);drop.Lavish=i>2;
            }
        }
        s.Lasts(strike+1);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,6);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,26);
        Quake(c,hit-.32f,.04f,.3f);
        return born+gathered;
    }

    // ── Troll Magi · Eclipse · mask ──────────────────────────────────────────
    // A tall carved mask climbs out of the ground behind the enemy line, facing
    // the caster's side. Its eyes light, and on the hit its jaw drops open and
    // draws the voice out of every foe, leaving a stitched seam over each.
    float SculptTrollMagi(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.4f,.26f,.15f),dark=Rgb(.2f,.12f,.08f),ochre=Rgb(.85f,.6f,.2f),chalk=Rgb(.7f,.66f,.58f),red=Rgb(.75f,.16f,.12f),teal=Rgb(.15f,.6f,.58f),ivory=Rgb(.66f,.6f,.48f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),gape=hit-born;
        c.Beats(formed:born+.55f,act:hit-.14f,settle:hit+.12f,end:hit+1.15f);
        var dir=c.Line.LengthSquared()>.01f?c.Line.Normalized():c.Facing;
        float size=c.Who.Enemy?.88f:1.02f;
        var seat=c.Centre+dir*(c.Spread-.5f);
        // Stage +X looks back at the caster, so the face is built toward +X.
        var s=c.Stage(born,seat,Heading(-dir),size);
        Ground(s,Vector3.Zero,3.2f,main,light,false,gape+1.2f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*5.9f,Vector3.Zero,Vector3.Zero,-SZ*6.1f]);
        rise.PathAt.AddRange([.04f,.46f,gape+.55f,gape+.98f]);
        Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
        // The face board: four planks, the outer pair shorter.
        for(int i=0;i<4;i++){
            float y=(i-1.5f)*.44f;
            bool outer=i is 0 or 3;
            R(K1Beam(s,$"Plank {i}",new(0,y,outer?.95f:.35f),new(0,y,outer?3.7f:4.15f),.42f,i%2==0?wood:wood*.88f),.02f*i);
        }
        for(int side=-1;side<=1;side+=2){
            R(K1Beam(s,$"Ear board {side}",new(-.05f,side*.95f,2.35f),new(-.05f,side*1.38f,3.2f),.3f,dark),.08f);
            R(K1Beam(s,$"Cheek mark {side}",new(.24f,side*.66f,2.25f),new(.24f,side*.3f,1.9f),.1f,chalk,Surface.Runestone),.16f);
            R(K1Beam(s,$"Cheek stripe {side}",new(.24f,side*.7f,2.02f),new(.24f,side*.38f,1.72f),.08f,red,Surface.Runestone),.18f);
            // Slit eyes, dark until the mask wakes.
            R(K1Beam(s,$"Eye slit {side}",new(.25f,side*.22f,2.72f),new(.25f,side*.74f,2.8f),.2f,Rgb(.04f,.02f,.03f),Surface.Runestone),.14f);
            var fire=R(s.Streak($"Eye fire {side}",new(.36f,side*.2f,2.72f),new(.36f,side*.76f,2.8f),.3f,light,.95f),.5f);
            fire.FadeIn=.25f;
            R(s.Light($"Eye glow {side}",new(.42f,side*.48f,2.76f),.95f,light,Surface.Spark,.9f),.52f).FadeIn=.25f;
            // Tusks curl out of the corners of the mouth.
            Vector3[] tusk=[new(.3f,side*.6f,1.42f),new(.5f,side*.95f,1.2f),new(.62f,side*1.15f,1.75f),new(.6f,side*1.1f,2.4f)];
            for(int j=1;j<tusk.Length;j++)
                R(s.Limb($"Tusk {side}/{j}",tusk[j-1],tusk[j],.26f-.04f*j,ivory,Surface.Ivory,kind:j==3?Shape.Cone:Shape.Cylinder),.2f+.03f*j);
            R(s.Ovoid($"Tusk root {side}",tusk[1],SZ,.26f,.26f,ivory,Surface.Ivory),.22f);
            // A string of beads hangs from each ear board.
            R(s.Limb($"Bead string {side}",new(.02f,side*1.05f,3.3f),new(.02f,side*1.05f,2.1f),.04f,dark,Surface.Bark),.24f);
            for(int k=0;k<4;k++)
                R(s.Ovoid($"Bead {side}/{k}",new(.05f,side*1.05f,3.15f-.3f*k),SZ,.2f,.2f,k%3==0?chalk:k%3==1?red:ochre,Surface.Runestone),.25f+.02f*k).Lavish=k==3;
        }
        R(K1Beam(s,"Brow",new(.26f,-.95f,3.05f),new(.26f,.95f,3.05f),.36f,dark),.1f);
        R(K1Beam(s,"Band",new(.24f,-.8f,3.55f),new(.24f,.8f,3.55f),.14f,ochre,Surface.Runestone),.12f);
        R(s.Limb("Nose",new(.26f,0,3),new(.6f,0,2.05f),.34f,wood,Surface.Bark),.12f);
        R(s.Ovoid("Nostrils",new(.6f,0,1.95f),SY,.34f,.62f,dark,Surface.Bark),.13f);
        R(K1Beam(s,"Lip",new(.22f,-.62f,1.5f),new(.22f,.62f,1.5f),.2f,dark),.15f);
        for(int k=-2;k<=2;k++)
            R(s.Limb($"Upper tooth {k}",new(.3f,k*.2f,1.42f),new(.3f,k*.2f,1.14f),.16f,ivory,Surface.Ivory,kind:Shape.Cone),.18f);
        // The jaw hangs from a hinge under the lip and drops forward on the hit.
        var jaw=R(s.Hub("Jaw",new(.1f,0,1.45f)));
        jaw.Hinge=SY;
        jaw.Turn.AddRange([(0,0),(gape-.14f,0),(gape,-34),(gape+.06f,-29),(gape+.5f,-31),(gape+.7f,0)]);
        for(int i=0;i<3;i++)
            On(K1Beam(s,$"Jaw plank {i}",new(.1f,(i-1)*.42f,1.38f),new(.1f,(i-1)*.42f,i==1?.42f:.62f),.4f,i==1?wood:wood*.88f),jaw);
        for(int k=-1;k<=2;k++)
            On(s.Limb($"Lower tooth {k}",new(.3f,k*.2f-.1f,1.26f),new(.3f,k*.2f-.1f,1.52f),.15f,ivory,Surface.Ivory,kind:Shape.Cone),jaw);
        On(s.Ovoid("Chin stud",new(.3f,0,.6f),SX,.3f,.2f,ochre,Surface.Runestone),jaw);
        var maw=s.Light("Maw",new(.3f,0,1.15f),1.9f,main,Surface.Corona,.9f);
        On(Brief(maw,gape-.06f,.75f,.4f),rise);
        // A crown of plumes fans from the top of the board.
        for(int i=-2;i<=2;i++){
            float a=i*.34f;
            var up=new Vector3(-.12f,MathF.Sin(a),MathF.Cos(a));
            var plume=R(K1Card(s,$"Plume {i}",new Vector3(-.05f,i*.36f,4.05f)+up*.75f,up.Cross(SX),up,.6f,1.7f,i%2==0?red:teal,Surface.Feather),.2f+.03f*Math.Abs(i));
            plume.GrowFrom=.3f;plume.Duration=.3f;
        }
        Brief(s.Light("Wake",new(.5f,0,2.76f),4,light,Surface.Starburst,.8f),.5f,.3f,.3f);
        Brief(s.Light("Devour",new(.5f,0,1.2f),4.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,.9f),gape-.03f,.32f,.3f);
        s.Lasts(gape+1.25f);

        // The voices, in world axes: a wisp leaves each foe for the open mouth.
        var w=c.Stage(born,Vector3.Zero);
        var mouth=W(seat+Vector3.Up*(1.25f*size)-dir*(.35f*size));
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            float body=Math.Max(1.2f,bodies[m]);
            var chest=foot+SZ*(body*.6f);
            var wisp=w.Light($"Voice {m}",chest,.9f,light,Surface.Spark,.95f);
            Arc(wisp,chest,mouth,.8f,10);
            Brief(wisp,gape-.02f,.42f,.6f);
            var tail=w.Light($"Voice trail {m}",chest,.7f,main,Surface.Smoke,.6f);
            Arc(tail,chest,mouth,.8f,10);
            Brief(tail,gape+.04f,.42f,.6f);tail.Lavish=true;
            // A seam stitched shut hangs over the head for a moment.
            var head=foot+SZ*(body+.35f);
            Brief(w.Limb($"Seam {m}",head-SX*.34f,head+SX*.34f,.06f,main,Surface.Plain,.9f),gape+.05f,.85f);
            for(int k=-1;k<=1;k++)
                Brief(w.Limb($"Stitch {m}/{k}",head+new Vector3(k*.2f-.05f,0,-.13f),head+new Vector3(k*.2f+.05f,0,.13f),.05f,light,Surface.Plain,.95f),gape+.08f+.03f*(k+1),.8f);
            Brief(w.Floor($"Hush {m}",foot+SZ*.1f,2.8f,main,Surface.Wave,.8f),gape,.5f,.2f);
        }
        w.Lasts(gape+1);
        Quake(c,born+.04f,.06f,.35f);
        return hit-.14f;
    }

    // ── Riverpaw Gnoll · Pack hunt · bolas ───────────────────────────────────
    // As the gnoll closes, three stones on cords whirl in from its side, wrap
    // the victim's legs on the blow and are cinched tighter twice more.
    float SculptRiverpawGnoll(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.5f,.47f,.42f),hemp=Rgb(.62f,.5f,.3f),hide=Rgb(.36f,.22f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),wrap=hit-born;
        c.Beats(formed:born+.14f,act:hit-.1f,settle:hit+.46f,end:hit+1.1f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2,.9f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            s.Floor("Scuffed ground",new(0,0,.05f),2.6f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // In flight: a knot, three cords and their stones turning flat.
            var from=new Vector3(-3.4f,.5f,1.7f);
            var knees=new Vector3(0,0,.62f);
            var whirl=s.Hub("Whirl",from);
            Arc(whirl,from,knees,.5f,8);
            for(int k=0;k<=8;k++)whirl.PathAt.Add(wrap*k/8f);
            whirl.Hinge=SZ;whirl.Turn.AddRange([(0,0),(wrap,820)]);
            whirl.Duration=wrap;whirl.EndAtDuration=true;whirl.GrowFrom=.5f;
            Piece F(Piece p){On(p,whirl);p.EndAtDuration=true;p.Duration=wrap;p.FadeOut=0;return p;}
            F(s.Ovoid("Knot",from,SZ,.2f,.2f,hide,Surface.Bark));
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3;
                var end=from+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.05f;
                F(s.Limb($"Cord {i}",from,end,.05f,hemp,Surface.Bark));
                F(s.Ovoid($"Stone {i}",end,SZ,.36f,.4f,stone,Surface.Runestone));
                var band=F(s.Add($"Thong {i}",Shape.Torus,end,.36f,.36f,hide,Surface.Bark));
                band.Thickness=.2f;band.Segments=12;
                F(s.Light($"Whirr {i}",end,.6f,light,Surface.Spark,.6f)).Lavish=true;
            }
            var blur=F(s.Add("Blur",Shape.Torus,from,2.1f,2.1f,main,Surface.Plain,default,.35f));
            blur.Thickness=.04f;blur.Segments=24;
            // Wrapped: three coils round the legs, the stones swinging in against them.
            var bind=s.Hub("Bind",knees);
            bind.StartAt=wrap;
            bind.Hinge=SZ;bind.Turn.AddRange([(0,0),(.1f,300),(.16f,330)]);
            bind.Sizes.AddRange([(0,1.3f),(.08f,1),(.2f,1),(.26f,.84f),(.4f,.84f),(.46f,.72f)]);
            Piece B(Piece p){On(p,bind);return p;}
            for(int i=0;i<3;i++){
                var coil=B(s.Add($"Coil {i}",Shape.Torus,knees+SZ*(.16f*(i-1)),1.05f-.06f*i,1.05f-.06f*i,hemp,Surface.Bark,new(6*(i-1),5*i,0)));
                coil.Thickness=.07f;coil.Segments=20;
                float a=i*MathF.Tau/3+.5f;
                var hang=knees+new Vector3(.56f*MathF.Cos(a),.56f*MathF.Sin(a),-.12f-.1f*i);
                B(s.Ovoid($"Weight {i}",hang,SZ,.36f,.4f,stone,Surface.Runestone));
                B(s.Limb($"Tail {i}",knees+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.16f*(i-1)),hang,.05f,hemp,Surface.Bark));
            }
            // The catch and the two cinches after it.
            for(int n=0;n<3;n++){
                float at=wrap+.2f*n;
                Brief(s.Light($"Snag {n}",knees+SZ*.2f,2.6f-.3f*n,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),at-.02f,.22f,.3f);
                Brief(s.Floor($"Jerk {n}",new(0,0,.1f),3-.3f*n,main,Surface.Wave,.85f),at,.4f,.2f).Lavish=n==1;
                Brief(s.Streak($"Cinch {n}",knees+new Vector3(-.9f,0,.5f),knees+new Vector3(.9f,0,-.1f),.5f,n%2==0?main:light,.9f),at,.2f,.5f);
                var puff=s.Light($"Dust {n}",new(.6f*MathF.Cos(n*2.1f),.6f*MathF.Sin(n*2.1f),.35f),1.6f,Rgb(.5f,.46f,.42f),Surface.Smoke,.45f);
                Brief(puff,at,.6f,.5f);puff.Travel=SZ*.5f;puff.Lavish=n==2;
            }
            s.Lasts(wrap+1.05f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,4);
        Scatter(fx,c.Pal,Up*.4f,0,.6f,18);
        return hit;
    }

    // ── Kobold Miner · Cave in · mineshaft ───────────────────────────────────
    // Pit props and lintels with a load of rock on top rise as a square frame
    // over the enemy line. It creaks, the lintels snap and the rock comes down on
    // the hit. The second blow is the props folding and the whole frame caving in.
    float SculptKoboldMiner(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.45f,.32f,.19f),old=Rgb(.3f,.21f,.13f),iron=Rgb(.2f,.2f,.23f),rock=Rgb(.4f,.36f,.33f),dark=Rgb(.24f,.22f,.21f),flame=Rgb(1,.72f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),snap=hit-.16f-born,land=hit-born,fold=land+.2f;
        c.Beats(formed:born+.55f,act:hit-.16f,settle:hit+.3f,end:hit+1.3f);
        float size=Math.Clamp(c.Spread/2.6f,1,c.Who.Enemy?1.05f:1.3f);
        var s=c.Stage(born,c.Centre,Heading(c.Line),size);
        const float half=2.3f,top=3.5f;
        Ground(s,Vector3.Zero,5.4f,main,light,false,land+1.25f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*5,Vector3.Zero,Vector3.Zero,-SZ*1.4f]);
        rise.PathAt.AddRange([.04f,.44f,fold+.3f,fold+.8f]);
        // It shudders harder the nearer it is to giving way.
        rise.Animate=(p,t)=>{if(t>.5f&&t<snap)p.Node.Position+=SX*(.03f*MathF.Sin(t*38)*Mathf.SmoothStep(.5f,snap,t));};
        // Four props, each on a hinge at its foot so it can fold outward.
        int count=0;
        for(int ix=-1;ix<=1;ix+=2)
        for(int iy=-1;iy<=1;iy+=2){
            var foot=new Vector3(ix*half,iy*half,0);
            var radial=new Vector3(ix,iy,0).Normalized();
            var post=On(s.Hub($"Post {ix}/{iy}",foot),rise);
            post.StartAt=.03f*count++;
            post.Hinge=SZ.Cross(radial);
            post.Turn.AddRange([(0,0),(fold,0),(fold+.28f,62+5*ix)]);
            On(K1Beam(s,$"Prop {ix}/{iy}",foot,foot+SZ*top,.34f,timber),post);
            On(K1Beam(s,$"Head tree {ix}/{iy}",foot+SZ*(top-.2f),foot+SZ*(top+.12f),.48f,old),post);
            On(K1Beam(s,$"Sill {ix}/{iy}",foot+SZ*.02f,foot+SZ*.3f,.5f,old),post);
            On(K1Beam(s,$"Prop band {ix}/{iy}",foot+SZ*1.2f,foot+SZ*1.42f,.4f,iron,Surface.Runestone),post);
            On(s.Limb($"Brace X {ix}/{iy}",foot+SZ*(top-.95f),foot+new Vector3(-ix*.95f,0,top-.05f),.14f,old,Surface.Bark),post);
            On(s.Limb($"Brace Y {ix}/{iy}",foot+SZ*(top-.95f),foot+new Vector3(0,-iy*.95f,top-.05f),.14f,old,Surface.Bark),post);
        }
        // Lintels are built as halves hinged at their props, so they can snap in the middle.
        Piece? ridge=null;
        for(int iy=-1;iy<=1;iy+=2)
        for(int sx=-1;sx<=1;sx+=2){
            var end=new Vector3(sx*half,iy*half,top);
            var arm=On(s.Hub($"Lintel X {iy}/{sx}",end),rise);
            arm.Hinge=SY;
            arm.Turn.AddRange([(0,0),(snap,0),(snap+.12f,-sx*38),(snap+.2f,-sx*31),(fold,-sx*34),(fold+.2f,-sx*80)]);
            On(K1Beam(s,$"Lintel beam X {iy}/{sx}",end,new(0,iy*half,top),.3f,old),arm).StartAt=.1f;
        }
        for(int ix=-1;ix<=1;ix++)
        for(int sy=-1;sy<=1;sy+=2){
            var end=new Vector3(ix*half,sy*half,top+.3f);
            var arm=On(s.Hub($"Lintel Y {ix}/{sy}",end),rise);
            arm.Hinge=SX;
            arm.Turn.AddRange([(0,0),(snap,0),(snap+.12f,sy*38),(snap+.2f,sy*31),(fold,sy*34),(fold+.2f,sy*80)]);
            On(K1Beam(s,$"Lintel beam Y {ix}/{sy}",end,new(ix*half,0,top+.3f),.3f,ix==0?timber:old),arm).StartAt=.12f;
            if(ix==0&&sy==-1)ridge=arm;
        }
        // Lagging boards carry the rock until the lintels go.
        for(int i=-2;i<=2;i++){
            var board=On(K1Beam(s,$"Lagging {i}",new(-half,i*.85f,top+.5f),new(half,i*.85f,top+.5f),.12f,i%2==0?timber:old),rise);
            board.StartAt=.16f;board.EndAtDuration=true;board.Duration=snap-.14f;board.FadeOut=0;
        }
        // A lantern swings from the ridge beam.
        var hook=new Vector3(0,-.3f,top+.14f);
        var lamp=On(s.Hub("Lantern",hook),ridge!);
        lamp.Hinge=SX;
        lamp.Turn.AddRange([(0,0),(.5f,9),(.62f,-8),(.74f,7),(.86f,-6),(snap,5),(snap+.1f,40)]);
        On(s.Limb("Lantern chain",hook,hook-SZ*.5f,.04f,iron,Surface.Runestone),lamp).StartAt=.2f;
        On(K1Beam(s,"Lantern cage",hook-SZ*.5f,hook-SZ*.95f,.32f,iron,Surface.Runestone),lamp).StartAt=.2f;
        On(s.Limb("Lantern cap",hook-SZ*.52f,hook-SZ*.3f,.36f,iron,Surface.Runestone,kind:Shape.Cone),lamp).StartAt=.2f;
        On(s.Ovoid("Lantern glass",hook-SZ*.74f,SZ,.3f,.34f,flame,Surface.Plasma,.9f),lamp).StartAt=.24f;
        On(s.Light("Lantern light",hook-SZ*.74f,1.5f,flame,Surface.Spark,.8f),lamp).StartAt=.24f;
        // The load: eight rocks that lie on the lagging and fall through on the snap.
        (float X,float Y)[] beds=[(-1.3f,-.9f),(-.4f,.5f),(.6f,-.6f),(1.3f,.8f),(0,1.35f),(-1.05f,1.25f),(1.05f,-1.4f),(.2f,-.1f)];
        for(int i=0;i<beds.Length;i++){
            float r=.42f+.09f*(i%3),drop=snap+.015f*i,lands=land+.02f*(i%3);
            var rest=new Vector3(beds[i].X,beds[i].Y,top+.56f+r);
            var bed=new Vector3(beds[i].X*1.08f,beds[i].Y*1.08f,r*.8f);
            var roll=bed+new Vector3(.5f*MathF.Cos(i*2.4f),.5f*MathF.Sin(i*2.4f),0);
            var stone=On(s.Hub($"Rock {i}",rest),rise);
            stone.StartAt=.18f+.02f*i;
            stone.Path.AddRange([rest,rest,bed,bed.Lerp(roll,.5f)+SZ*.3f,roll]);
            stone.PathAt.AddRange([0,drop-stone.StartAt,lands-stone.StartAt,lands-stone.StartAt+.09f,lands-stone.StartAt+.2f]);
            float falls=drop-stone.StartAt;
            stone.Animate=(p,t)=>{if(t>falls)p.Node.Basis=new Basis(SY,(t-falls)*6);};
            On(s.Ovoid($"Rock core {i}",rest,new(1,.3f,.2f),1.7f*r,1.5f*r,dark,Surface.Runestone),stone);
            On(s.Add($"Rock face {i}",Shape.BevelBlock,rest+new Vector3(.1f*r,-.1f*r,.05f),1.6f*r,1.2f*r,rock,Surface.Runestone,new(i*40,25,70)),stone);
            On(s.Add($"Rock side {i}",Shape.BevelBlock,rest-new Vector3(.12f*r,-.14f*r,.06f),1.5f*r,1.15f*r,rock*.82f,Surface.Runestone,new(i*40+55,65,140)),stone).Lavish=i>4;
        }
        // The snap.
        foreach(var (name,at) in new[]{("Snap A",new Vector3(0,-half,top)),("Snap B",new Vector3(0,half,top)),("Snap C",new Vector3(-half,0,top+.3f)),("Snap D",new Vector3(half,0,top+.3f))})
            Brief(s.Light(name,at,1.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),snap-.02f,.2f,.3f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var chip=s.Add($"Splinter {i}",Shape.BevelBlock,default,.55f,.09f,i%2==0?timber:old,Surface.Bark,new(i*40,20,i*70));
            Arc(chip,new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),top+.2f),new(2.9f*MathF.Cos(a),2.9f*MathF.Sin(a),.15f),.6f,8);
            Brief(chip,snap+.01f*i,.55f+.05f*(i%3));chip.SwingDegrees=320;chip.Lavish=i>3;
        }
        // The rock lands, then the frame folds.
        Brief(s.Light("Cave in",new(0,0,.9f),5.6f,Colors.White.Lerp(light,.35f),Surface.Starburst,1),land-.02f,.3f,.3f);
        Brief(s.Floor("Crushed floor",new(0,0,.11f),5.6f,light,Surface.Fracture,1),land,.9f);
        Brief(s.Floor("Rock shock",new(0,0,.15f),6.8f,main,Surface.Wave,.95f),land,.55f,.12f);
        Brief(s.Floor("Fold shock",new(0,0,.17f),7.4f,light,Surface.Wave,.8f),fold,.55f,.12f).Lavish=true;
        Brief(s.Light("Collapse",new(0,0,1.4f),4.4f,light,Surface.Starburst,.85f),fold-.02f,.28f,.3f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.3f,far=i%2==0?1.4f:half*1.2f;
            var dust=s.Light($"Dust {i}",new(far*MathF.Cos(a),far*MathF.Sin(a),.5f),2.8f,Rgb(.5f,.46f,.42f),Surface.Smoke,.55f);
            Brief(dust,(i%2==0?land:fold)+.03f*i,1,.5f);dust.Travel=SZ*1.1f;dust.Lavish=i%4==3;
        }
        s.Lasts(fold+1.05f);
        foreach(int m in c.Marks){
            var t=c.Stage(hit,Places[m]);
            Brief(t.Light("Struck",new(0,0,1),2.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),0,.26f,.3f);
            Brief(t.Floor("Dent",new(0,0,.12f),2.8f,main,Surface.Wave,.85f),0,.42f,.2f).Lavish=true;
            Brief(t.Light("Buried",new(0,0,.8f),2.2f,light,Surface.Starburst,.85f),.2f,.24f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var chip=t.Add($"Rubble {i}",Shape.BevelBlock,default,.34f,.28f,i%2==0?dark:rock,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(0,0,.4f),new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.14f),1,8);
                Brief(chip,.2f+.02f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            t.Lasts(.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,born+.04f,.06f,.35f);Quake(c,hit-.4f,.05f,.2f);
        return hit-.16f;
    }

    // ── Forest Bear · Earthquake · felled pine ───────────────────────────────
    // As the bear closes and slams, a tall pine standing off one end of the
    // enemy line cracks at its base and comes down along the whole line. It
    // lands on the blow and bounces once for the second.
    float SculptForestBear(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.24f,.15f),heart=Rgb(.7f,.55f,.34f),needle=Rgb(.12f,.3f,.16f),deep=Rgb(.08f,.22f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),crack=hit-.42f-born,land=hit-born;
        c.Beats(formed:born+.34f,act:hit-.42f,settle:hit+.3f,end:hit+1.25f);
        var axis=K1Across(c);
        // Tall enough to cover the line, short enough to stand inside the frame.
        float tall=Math.Min(2*c.Spread+.6f,c.Who.Enemy?5:6.1f);
        var foot=c.Centre-axis*(tall*.5f+.3f);
        // Stage +X is the way it falls.
        var s=c.Stage(born,foot,Heading(axis));
        Ground(s,Vector3.Zero,2.6f,main,light,false,land+1.2f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*(tall+.6f),Vector3.Zero,Vector3.Zero,-SZ*1.3f]);
        rise.PathAt.AddRange([.03f,.3f,land+.78f,land+1.12f]);
        On(s.Limb("Stump",new(0,0,-.3f),new(0,0,.5f),.78f,bark,Surface.Bark),rise);
        On(s.Ovoid("Heartwood",new(0,0,.5f),SZ,.66f,.14f,heart,Surface.Ivory),rise);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.5f;
            On(s.Limb($"Root {i}",new(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.32f),new(.95f*MathF.Cos(a),.95f*MathF.Sin(a),-.08f),.28f,bark,Surface.Bark),rise);
        }
        // Everything above the stump turns about the break.
        var fall=On(s.Hub("Fall",new(0,0,.5f)),rise);
        // It goes over slowly and gathers speed all the way down, then bounces once.
        fall.Animate=(p,t)=>{
            float lean=t<crack?0:t<land?90*MathF.Pow((t-crack)/Math.Max(.05f,land-crack),2.4f):t<land+.2f?90-8*MathF.Sin(MathF.PI*(t-land)/.2f):90;
            p.Node.Basis=new Basis(SY,Mathf.DegToRad(lean));
        };
        Piece T(Piece p,float late=0){On(p,fall);p.StartAt=late;return p;}
        for(int k=0;k<4;k++){
            float a=.5f+(tall-.5f)*k/4,b=.5f+(tall-.5f)*(k+1)/4;
            T(s.Limb($"Trunk {k}",new(0,0,a),new(0,0,b+.05f),.66f-.14f*k,bark,Surface.Bark));
        }
        T(s.Limb("Leader",new(0,0,tall-.4f),new(0,0,tall+.35f),.3f,needle,Surface.Bark,kind:Shape.Cone),.2f);
        const int tiers=6;
        for(int j=0;j<tiers;j++){
            float z=1.4f+(tall-1.7f)*j/tiers,wide=2.7f-.33f*j;
            var skirt=T(s.Add($"Boughs {j}",Shape.Cone,new(0,0,z+.62f),wide,1.25f,j%2==0?needle:deep,Surface.Bark),.03f*j);
            skirt.Segments=9;
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+j*.7f;
                var tipOut=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                T(s.Limb($"Bough tip {j}/{k}",tipOut*(wide*.4f)+SZ*(z+.12f),tipOut*(wide*.6f)+SZ*(z-.26f),.24f,deep,Surface.Bark,kind:Shape.Cone),.05f+.03f*j).Lavish=k%2==1;
            }
        }
        // The break.
        Brief(s.Light("Crack",new(0,0,.6f),2.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),crack-.02f,.22f,.3f);
        Brief(s.Streak("Split",new(0,0,.2f),new(.3f,0,1.6f),.7f,light,.9f),crack,.25f,.5f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var chip=s.Add($"Splinter {i}",Shape.BevelBlock,default,.5f,.09f,i%2==0?heart:bark,Surface.Bark,new(i*40,20,i*70));
            Arc(chip,new(0,0,.6f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.12f),.8f,8);
            Brief(chip,crack+.01f*i,.5f);chip.SwingDegrees=320;chip.Lavish=i>3;
        }
        // The landing, all along the trunk.
        float mid=tall*.55f;
        Brief(s.Light("Crash",new(mid,0,.8f),Math.Min(5.6f,tall),Colors.White.Lerp(light,.35f),Surface.Starburst,1),land-.02f,.3f,.3f);
        Brief(s.Streak("Furrow",new(.4f,0,.16f),new(tall,0,.16f),1.3f,light,.9f),land,.45f,.3f);
        Brief(s.Floor("Crush",new(mid,0,.1f),tall*.95f,main,Surface.Fracture,.9f),land,.95f);
        Brief(s.Floor("Thud",new(mid,0,.14f),tall*1.15f,main,Surface.Wave,.9f),land,.55f,.12f);
        Brief(s.Floor("Second thud",new(mid,0,.16f),tall,light,Surface.Wave,.75f),land+.2f,.45f,.15f).Lavish=true;
        for(int i=0;i<6;i++){
            var dust=s.Light($"Dust {i}",new(tall*(.15f+.16f*i),i%2==0?.6f:-.6f,.45f),2.4f,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
            Brief(dust,land+.02f*i+(i%3==2?.2f:0),.95f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i%2==1;
        }
        for(int i=0;i<10;i++){
            float x=tall*(.2f+.075f*i);
            var spray=s.Add($"Needles {i}",Shape.Rect,default,.34f,.6f,i%2==0?needle:deep,Surface.Leaf,new(i*40,30,i*70));
            Arc(spray,new(x,0,.9f),new(x+.6f*MathF.Cos(i*2.4f),1.5f*MathF.Sin(i*2.4f),.1f),1.2f,8);
            Brief(spray,land+.012f*i,.65f);spray.SwingDegrees=300;spray.Lavish=i>5;
        }
        for(int i=0;i<5;i++){
            float x=tall*(.25f+.14f*i);
            var chip=s.Add($"Bark {i}",Shape.BevelBlock,default,.4f,.1f,bark,Surface.Bark,new(i*50,20,i*80));
            Arc(chip,new(x,0,.7f),new(x+.3f,i%2==0?1.2f:-1.2f,.1f),.9f,8);
            Brief(chip,land+.2f+.02f*i,.5f);chip.SwingDegrees=280;chip.Lavish=i>2;
        }
        s.Lasts(land+1.2f);
        foreach(int m in c.Marks){
            var t=c.Stage(hit,Places[m]);
            Brief(t.Light("Felled",new(0,0,1),2.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),0,.26f,.3f);
            Brief(t.Floor("Pinned",new(0,0,.13f),3,main,Surface.Wave,.85f),0,.42f,.2f).Lavish=true;
            Brief(t.Light("Bounce",new(0,0,.8f),2.2f,light,Surface.Starburst,.85f),.2f,.24f,.3f);
            t.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,born+crack,.06f,.3f);
        return hit;
    }

    // ── Mine Spider · Venom rain · spider ────────────────────────────────────
    // A great spider comes down on a thread over the middle of the enemy line
    // with its legs drawn up, spreads them, and on the hit presses down and
    // sprays venom onto every foe. Then it climbs away.
    float SculptMineSpider(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.2f,.14f,.24f),dusk=Rgb(.32f,.22f,.36f),warn=Rgb(.8f,.2f,.14f),silk=Rgb(.7f,.7f,.66f),ivory=Rgb(.62f,.56f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),spray=hit-.26f-born,land=hit-born;
        c.Beats(formed:born+.68f,act:hit-.26f,settle:hit+.12f,end:hit+1.1f);
        float size=c.Who.Enemy?1:1.15f;
        // It hangs just clear of the tallest head under it and inside the frame.
        float hang=Math.Min(c.Who.Enemy?3.7f:4.1f,Math.Max(2.9f,c.Marks.Max(m=>bodies[m])+1))/size;
        var lane=c.Line.LengthSquared()>.01f?c.Line.Normalized():c.Facing;
        var s=c.Stage(born,c.Centre,Heading(lane),size);
        var seat=new Vector3(0,0,hang);
        var drop=s.Hub("Drop",seat);
        drop.Path.AddRange([seat+SZ*5.5f,seat,seat,seat+SZ*6]);
        drop.PathAt.AddRange([0,.55f,land+.42f,land+.95f]);
        drop.Animate=(p,t)=>p.Node.Position+=SZ*(.06f*MathF.Sin(t*5));
        Piece R(Piece p){On(p,drop);return p;}
        R(s.Limb("Thread",seat+SZ*.4f,seat+SZ*7,.04f,silk,Surface.Ivory));
        R(s.Ovoid("Abdomen",seat+new Vector3(-.75f,0,.2f),new(-1,0,.35f),1.25f,1.7f,shell,Surface.Plasma));
        R(s.Ovoid("Sheen",seat+new Vector3(-.75f,0,.2f),new(-1,0,.35f),1.32f,1.78f,main,Surface.Plasma,.22f)).UvScroll=new(.1f,.15f);
        R(s.Ovoid("Waist",seat+new Vector3(-.12f,0,.05f),SX,.42f,.5f,shell,Surface.Plasma));
        R(s.Ovoid("Thorax",seat+new Vector3(.3f,0,0),SX,.85f,1,dusk,Surface.Plasma));
        R(s.Ovoid("Head",seat+new Vector3(.85f,0,-.05f),SX,.5f,.5f,shell,Surface.Plasma));
        R(s.Ovoid("Hourglass",seat+new Vector3(-.8f,0,-.42f),SX,.3f,.62f,warn,Surface.Runestone));
        R(s.Ovoid("Back mark",seat+new Vector3(-.6f,0,.78f),SX,.26f,.5f,warn,Surface.Runestone));
        R(s.Ovoid("Rear mark",seat+new Vector3(-1.1f,0,.72f),SX,.2f,.34f,warn,Surface.Runestone)).Lavish=true;
        R(s.Limb("Spinneret",seat+new Vector3(-1.5f,0,.4f),seat+new Vector3(-1.78f,0,.56f),.22f,shell,Surface.Plasma,kind:Shape.Cone));
        for(int side=-1;side<=1;side+=2){
            for(int k=0;k<3;k++)
                R(s.Light($"Eye {side}/{k}",seat+new Vector3(1.06f-.08f*k,side*(.1f+.09f*k),.08f+.06f*k),.28f-.04f*k,light,Surface.Spark,1));
            // The fangs swing forward as it sprays.
            var root=seat+new Vector3(.98f,side*.14f,-.14f);
            var fang=R(s.Hub($"Fang {side}",root));
            fang.Hinge=SY;
            fang.Turn.AddRange([(0,0),(spray-.1f,0),(spray,-28),(spray+.3f,-28),(spray+.45f,0)]);
            On(s.Limb($"Chelicera {side}",root,root+new Vector3(.1f,0,-.3f),.16f,dusk,Surface.Plasma),fang);
            On(s.Limb($"Fang tip {side}",root+new Vector3(.1f,0,-.3f),root+new Vector3(.06f,0,-.62f),.12f,ivory,Surface.Ivory,kind:Shape.Cone),fang);
            var bead=On(s.Light($"Venom bead {side}",root+new Vector3(.06f,0,-.64f),.34f,main,Surface.Spark,.95f),fang);
            bead.StartAt=spray-.25f;bead.FadeIn=.2f;
            On(s.Limb($"Palp {side}",seat+new Vector3(.9f,side*.24f,-.1f),seat+new Vector3(1.22f,side*.3f,-.3f),.1f,dusk,Surface.Plasma),drop);
            // Four legs a side, each on a hinge at the body: tucked, spread, pressed.
            for(int k=0;k<4;k++){
                var coxa=seat+new Vector3(.55f-.27f*k,side*.3f,-.05f);
                float reach=.75f-.5f*k;
                var knee=coxa+new Vector3(reach*.5f,side*.85f,.7f);
                var toe=coxa+new Vector3(reach*1.25f,side*1.85f,-.75f);
                var hip=R(s.Hub($"Hip {side}/{k}",coxa));
                hip.Hinge=SX;
                float tuck=side*30;
                hip.Turn.AddRange([(0,tuck),(.5f,tuck),(.66f+.02f*k,0),(spray-.08f,side*6),(spray,-side*12),(spray+.3f,0),(land+.42f,0),(land+.6f,tuck)]);
                On(s.Limb($"Femur {side}/{k}",coxa,knee,.17f,dusk,Surface.Plasma),hip);
                On(s.Ovoid($"Knee {side}/{k}",knee,SZ,.2f,.2f,shell,Surface.Plasma),hip);
                On(s.Limb($"Tibia {side}/{k}",knee,toe,.12f,shell,Surface.Plasma),hip);
                On(s.Limb($"Claw {side}/{k}",toe,toe+new Vector3(.05f,side*.1f,-.3f),.1f,shell,Surface.Runestone,kind:Shape.Cone),hip);
            }
        }
        var shade=s.Floor("Shadow",new(0,0,.05f),4.4f,Rgb(.02f,.02f,.03f),Surface.Veil,.6f);
        shade.Blend=Blend.Alpha;shade.StartAt=.15f;shade.FadeIn=.35f;shade.GrowFrom=.4f;shade.Duration=.4f;
        Brief(s.Light("Hiss",seat+new Vector3(1,0,-.4f),2.6f,light,Surface.Starburst,.9f),spray-.02f,.26f,.3f);
        s.Lasts(land+1);

        // The venom, in world axes: drops arc from the fangs to each foe and land on the hit.
        var w=c.Stage(born,Vector3.Zero);
        var mouth=W(c.Centre+Vector3.Up*((hang-.5f)*size)+lane*size);
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var pate=foot+SZ*Math.Max(1,bodies[m]*.85f);
            for(int i=0;i<5;i++){
                var drip=w.Add($"Venom {m}/{i}",Shape.Sphere,default,.2f,.26f,main,Surface.Plasma,default,.95f);
                Arc(drip,mouth,pate+new Vector3(.3f*MathF.Cos(i*2.4f),.3f*MathF.Sin(i*2.4f),-.1f*i),.5f+.12f*i,8);
                Brief(drip,spray+.02f*i,land-spray-.02f*i);drip.Lavish=i>2;
            }
            Brief(w.Streak($"Jet {m}",mouth,pate,.5f,light,.7f),spray,.28f,.5f).Lavish=true;
            var pool=w.Floor($"Puddle {m}",foot+SZ*.06f,2.4f,Rgb(.02f,.06f,.02f),Surface.Veil,.7f);
            pool.Blend=Blend.Alpha;pool.StartAt=land;pool.FadeIn=.1f;
            Brief(w.Floor($"Sizzle {m}",foot+SZ*.1f,2.8f,main,Surface.Wave,.85f),land,.5f,.2f);
            Brief(w.Light($"Splash {m}",pate,2.2f,light,Surface.Starburst,.85f),land-.02f,.24f,.3f);
            var fume=w.Light($"Fume {m}",pate,1.9f,main,Surface.Smoke,.55f);
            Brief(fume,land+.05f,.8f,.5f);fume.Travel=SZ*.6f;
            for(int i=0;i<3;i++){
                var pop=w.Add($"Bubble {m}/{i}",Shape.Sphere,foot+new Vector3(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),.2f),.16f,.16f,main,Surface.Plasma,default,.8f);
                Brief(pop,land+.1f+.12f*i,.4f,.4f);pop.Travel=SZ*.5f;pop.Lavish=true;
            }
        }
        w.Lasts(land+1);
        return hit-.26f;
    }

    // ── Orc Raider · Blade storm · barricade ─────────────────────────────────
    // As the orc closes, three spiked log barricades come down around the
    // victim, one for each of the three blows and each from a different side,
    // their stakes leaning in at it.
    float SculptOrcRaider(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.42f,.3f,.18f),stake=Rgb(.56f,.42f,.26f),point=Rgb(.66f,.56f,.4f),lash=Rgb(.64f,.54f,.34f),iron=Rgb(.2f,.2f,.23f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.4f),first=hit-born;
        c.Beats(formed:hit-.2f,act:hit-.1f,settle:hit+.46f,end:hit+1.25f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2,.95f,1.45f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            s.Floor("Trampled ground",new(0,0,.05f),3.6f,Rgb(.03f,.02f,.02f),Surface.Veil,.65f).Blend=Blend.Alpha;
            // The far side first, then the two flanks. The orc itself stands at -X.
            float[] sides=[0,1.75f,-1.75f];
            for(int n=0;n<3;n++){
                float a=sides[n],at=first+.2f*n;
                // In each barricade's own frame +X points away from the victim and Y runs along the log.
                Vector3 Turned(Vector3 v)=>new(v.X*MathF.Cos(a)-v.Y*MathF.Sin(a),v.X*MathF.Sin(a)+v.Y*MathF.Cos(a),v.Z);
                var seat=Turned(new(1.55f,0,0));
                var hub=s.Hub($"Barricade {n}",seat);
                hub.StartAt=at-.12f;
                hub.Path.AddRange([seat+Turned(new(1.7f,0,3.4f)),seat,seat]);
                hub.PathAt.AddRange([0,.12f,3]);
                // It lands leaning in and rocks on its stakes.
                hub.Hinge=Turned(SY);
                hub.Turn.AddRange([(0,-24),(.12f,6),(.2f,-4),(.3f,0)]);
                Piece B(Piece p){On(p,hub);return p;}
                B(s.Limb($"Log {n}",seat+Turned(new(0,-.9f,.72f)),seat+Turned(new(0,.9f,.72f)),.34f,timber,Surface.Bark));
                for(int e=-1;e<=1;e+=2){
                    var hoop=B(s.Add($"Hoop {n}/{e}",Shape.Torus,seat+Turned(new(0,e*.82f,.72f)),.42f,.42f,iron,Surface.Runestone,Aim(Turned(SY))));
                    hoop.Thickness=.2f;hoop.Segments=12;
                }
                for(int k=0;k<4;k++){
                    float y=-.66f+.44f*k;
                    // One stake leans in at the victim, its partner crosses it leaning out.
                    var low=seat+Turned(new(.55f,y,.05f));
                    var high=seat+Turned(new(-.75f,y,1.55f));
                    B(s.Limb($"Stake in {n}/{k}",low,high,.15f,stake,Surface.Bark));
                    B(s.Limb($"Point in {n}/{k}",high,high+Turned(new(-.24f,0,.28f)),.15f,point,Surface.Ivory,kind:Shape.Cone));
                    var foot=seat+Turned(new(-.5f,y+.12f,.05f));
                    var head=seat+Turned(new(.7f,y+.12f,1.45f));
                    B(s.Limb($"Stake out {n}/{k}",foot,head,.15f,stake*.88f,Surface.Bark));
                    B(s.Limb($"Point out {n}/{k}",head,head+Turned(new(.22f,0,.26f)),.15f,point,Surface.Ivory,kind:Shape.Cone)).Lavish=k%2==1;
                    var knot=B(s.Add($"Lashing {n}/{k}",Shape.Torus,seat+Turned(new(0,y+.06f,.72f)),.5f,.5f,lash,Surface.Bark,Aim(Turned(SY))));
                    knot.Thickness=.16f;knot.Segments=12;knot.Lavish=k%2==0;
                }
                B(s.Light($"Point glint {n}",seat+Turned(new(-.95f,0,1.8f)),.7f,light,Surface.Spark,.8f));
                // The landing.
                var spot=seat with{Z=0};
                Brief(s.Light($"Slam {n}",spot+SZ*.6f,3-.3f*n,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),at-.02f,.24f,.3f);
                Brief(s.Floor($"Gouge {n}",spot+SZ*.09f,2.6f,light,Surface.Fracture,.95f),at,.8f);
                Brief(s.Floor($"Jolt {n}",new(0,0,.12f),3.6f-.3f*n,main,Surface.Wave,.85f),at,.42f,.2f).Lavish=n==1;
                Brief(s.Streak($"Stab {n}",seat+Turned(new(.2f,0,.9f)),Turned(new(.15f,0,1.1f)),.6f,n%2==0?main:light,.9f),at,.2f,.5f);
                for(int i=0;i<4;i++){
                    var chip=s.Add($"Splinter {n}/{i}",Shape.BevelBlock,default,.45f,.08f,i%2==0?stake:timber,Surface.Bark,new(i*40+n*30,20,i*70));
                    Arc(chip,spot+SZ*.8f,spot+Turned(new(.5f+.3f*i,(i-1.5f)*.7f,0))+SZ*.1f,.8f,8);
                    Brief(chip,at+.01f*i,.5f);chip.SwingDegrees=320;chip.Lavish=i>1;
                }
                var dust=s.Light($"Dust {n}",spot+SZ*.4f,2.2f,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
                Brief(dust,at+.02f,.8f,.5f);dust.Travel=SZ*.7f;dust.Lavish=n==2;
            }
            s.Lasts(first+1.2f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,30,true);
        return hit;
    }

    // ── Storm Harpy · Midnight fan · feather fan ─────────────────────────────
    // A folding fan of black and violet quill feathers stands closed behind and
    // above the harpy, opens rib by rib, holds, then sweeps forward on the hit
    // and one razor feather darts into each foe.
    float SculptStormHarpy(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color quill=Rgb(.2f,.1f,.32f),dusk=Rgb(.32f,.18f,.46f),bone=Rgb(.62f,.58f,.5f),cord=Rgb(.7f,.2f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),sweep=hit-.14f-born,land=hit-born;
        c.Beats(formed:born+.68f,act:hit-.14f,settle:hit+.12f,end:hit+1.05f);
        float size=c.Who.Enemy?1.2f:1.05f;
        var dir=c.Line.LengthSquared()>.01f?c.Line.Normalized():c.Facing;
        var s=c.Stage(born,c.Source,Heading(dir),size);
        // High enough that the swept fan passes over the harpy's head.
        var pivot=new Vector3(-1.1f,0,1.7f);
        const int ribs=9;
        const float reach=2.7f;
        // The whole fan tips about the pivot: leaning back, drawn further back, then swept forward.
        var fan=s.Hub("Fan",pivot);
        fan.Hinge=SY;
        fan.Turn.AddRange([(0,-10),(sweep-.16f,-10),(sweep,-22),(land,58),(land+.12f,46),(land+.4f,50)]);
        fan.GrowFrom=.3f;fan.Duration=.22f;
        On(s.Ovoid("Rivet",pivot,SX,.3f,.22f,bone,Surface.Ivory),fan);
        On(s.Limb("Cord",pivot,pivot-SZ*.6f,.05f,cord,Surface.Bark),fan);
        On(s.Ovoid("Tassel",pivot-SZ*.78f,SZ,.2f,.38f,cord,Surface.Bark),fan);
        for(int i=0;i<ribs;i++){
            float spread=(i-(ribs-1)/2f)*18.5f,opens=.1f+.04f*i;
            bool guard=i==0||i==ribs-1;
            // Every rib is built upright and turns out to its own place in the spread.
            var rib=On(s.Hub($"Rib {i}",pivot),fan);
            rib.Hinge=SX;
            rib.Turn.AddRange([(0,0),(opens,0),(opens+.2f,-spread),(land+.42f,-spread),(land+.62f,0)]);
            Piece F(Piece p){On(p,rib);return p;}
            F(s.Limb($"Spine {i}",pivot,pivot+SZ*reach,guard?.13f:.07f,guard?dusk:bone,Surface.Ivory));
            var vane=F(K1Card(s,$"Vane {i}",pivot+SZ*(reach*.56f),SY,SZ,.82f,reach*.98f,i%2==0?quill:dusk,Surface.Feather));
            vane.FadeIn=.1f;
            var sheen=F(K1Card(s,$"Sheen {i}",pivot+new Vector3(.03f,0,reach*.56f),SY,SZ,.7f,reach*.9f,main,Surface.Feather,.3f));
            sheen.Lavish=i%2==1;
            F(s.Light($"Barb {i}",pivot+SZ*(reach+.05f),.5f,light,Surface.Spark,.8f)).StartAt=opens+.2f;
        }
        Brief(s.Floor("Updraft",new(-.3f,0,.08f),3.4f,main,Surface.Wave,.7f),.1f,.6f,.2f);
        float far=Math.Min(7,Math.Max(2,c.Line.Length()/size));
        for(int g=-1;g<=1;g++)
            Brief(s.Streak($"Gust {g}",new(.2f,g*.9f,1.5f+.3f*g),new(far,g*1.2f,1.1f),.9f,g==0?light:main,.7f),sweep+.04f*(g+1),.34f,.4f).Lavish=g!=0;
        Brief(s.Light("Snap",pivot+new Vector3(1.6f,0,1.5f),3.6f,light,Surface.Starburst,.8f),land-.06f,.24f,.3f).Lavish=true;
        s.Lasts(land+.95f);

        // The darts, in world axes: one feather leaves the crown of the fan for each foe.
        var w=c.Stage(born,Vector3.Zero);
        var crown=W(c.Source+Vector3.Up*((pivot.Z+reach*.8f)*size)+dir*(.6f*size));
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var chest=foot+SZ*(Math.Max(1.2f,bodies[m])*.6f);
            var flight=chest-crown;
            var dart=w.Add($"Razor {m}",Shape.FacetedBlade,crown,.2f,1.2f,quill,Surface.Runestone,Aim(flight));
            dart.Path.AddRange([crown,chest]);
            Brief(dart,land-.13f,.13f);dart.FadeOut=0;
            var edge=w.Add($"Razor light {m}",Shape.FacetedBlade,crown,.28f,1.3f,light,Surface.Plasma,Aim(flight),.6f);
            edge.Path.AddRange([crown,chest]);
            Brief(edge,land-.13f,.13f);
            Brief(w.Streak($"Slip {m}",crown,chest,.4f,main,.8f),land-.1f,.22f,.5f);
            Brief(w.Light($"Cut {m}",chest,2.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),land-.02f,.24f,.3f);
            Brief(w.Streak($"Slash {m}",chest+new Vector3(-.7f,0,.6f),chest+new Vector3(.7f,0,-.5f),.5f,light,.9f),land,.2f,.5f);
            Brief(w.Streak($"Cross slash {m}",chest+new Vector3(.7f,0,.6f),chest+new Vector3(-.7f,0,-.5f),.5f,main,.9f),land+.03f,.2f,.5f).Lavish=true;
            Brief(w.Floor($"Gale {m}",foot+SZ*.1f,3,main,Surface.Wave,.85f),land,.45f,.2f);
            for(int i=0;i<3;i++){
                var loose=w.Add($"Loose feather {m}/{i}",Shape.Rect,default,.3f,.8f,i==1?dusk:quill,Surface.Feather,new(20+40*i,30,70*i));
                Arc(loose,chest,chest+new Vector3(.8f*MathF.Cos(i*2.1f),.8f*MathF.Sin(i*2.1f),-.5f),.6f,8);
                Brief(loose,land+.03f*i,.7f);loose.SwingDegrees=200;loose.Lavish=i>0;
            }
        }
        w.Lasts(land+.9f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.7f,26);
        return hit-.14f;
    }

    // ── Wind Spirit · Vesper choir · wings ───────────────────────────────────
    // The Workshop's wings crown, carried over piece for piece: two halo rings,
    // an arch and eleven flight feathers with their down on each side. They
    // unfold in the air behind the party, lift, beat once on the hit and shed
    // light and feathers onto every ally.
    float SculptWindSpirit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),lift=hit-.14f-born,land=hit-born;
        c.Beats(formed:born+.75f,act:hit-.14f,settle:hit+.12f,end:hit+1.1f);
        var face=c.Facing;
        // The party's side of the field has less headroom.
        float size=c.Who.Enemy?.85f:.68f;
        // The Workshop draws a masked card at 1.67 times its nominal size. Pivots keep the nominal length.
        const float card=1.67f;
        // Crown pieces sit in the plane across the shoulders (stage YZ). Layers offset along X keep their depth.
        // Upstage of the party: on top of it the feathers hid every ally.
        var s=c.Stage(born,c.Centre+new Vector3(0,0,-2.3f)-face*.4f+Vector3.Up*2,Heading(face),size);
        var centre=Vector3.Zero;
        Piece RingOf(string name,float diameter,float thickness,Color tint,float glow){
            var ring=s.Add(name,Shape.Torus,centre,diameter,diameter,tint,Surface.Runestone,new(0,90,0),glow);
            ring.Segments=36;ring.Thickness=thickness;ring.FadeIn=.12f;
            return ring;
        }
        s.Light("Radiance",centre,3.08f,main,Surface.Corona,.38f).FadeIn=.2f;
        RingOf("Halo",1.41f,.065f,light,.6f);
        RingOf("Outer halo",1.68f,.032f,Gold,.6f).StartAt=.08f;
        s.Light("Blessing",centre,2.28f,light,Surface.Starburst,.5f).FadeIn=.2f;
        for(int side=-1;side<=1;side+=2){
            var shoulder=new Vector3(-.17f,side*.71f,-.35f);
            var elbow=new Vector3(0,side*1.84f,.94f);
            // Each wing turns about its shoulder: folded low, level, lifted, then the downbeat.
            var wing=s.Hub($"Wing {side}",shoulder);
            wing.Hinge=SX;
            wing.Turn.AddRange([(0,-side*26),(.5f,0),(lift,side*16),(land,-side*24),(land+.3f,0)]);
            On(s.Limb($"Arch {side}",shoulder,elbow,.19f,light,Surface.Runestone,.6f),wing).FadeIn=.12f;
            for(int j=0;j<11;j++){
                float t=j/10f;
                var root=shoulder.Lerp(elbow,t);
                float length=1.12f+t*1.47f,angle=136-88*t;
                var feather=On(s.Add($"Flight feather {side}/{j}",Shape.Rect,root,.67f*card,length*card,main.Lerp(Colors.White,.64f*t),Surface.Feather,new(0,side*angle,90),.34f),wing);
                feather.Offset=new(0,0,length*.46f);
                feather.SwingDegrees=-side*24;feather.Duration=.7f;feather.GrowFrom=.25f;
                feather.StartAt=.021f*j;feather.FadeIn=.12f;
                var down=On(s.Add($"Down {side}/{j}",Shape.Rect,root-new Vector3(.07f,0,0),.53f*card,length*.61f*card,light,Surface.Feather,new(0,side*(angle-23),90),.2f),wing);
                down.Offset=new(0,0,length*.22f);
                down.SwingDegrees=-side*15;down.Duration=.7f;down.GrowFrom=.25f;
                down.StartAt=.035f+.017f*j;down.FadeIn=.12f;down.Lavish=j%2==1;
            }
            var gleam=On(s.Light($"Gleam {side}",elbow,1.22f,light,Surface.Starburst,.55f),wing);
            gleam.StartAt=.3f;gleam.FadeIn=.2f;
        }
        Brief(s.Light("Wingbeat",centre,4.4f,Colors.White.Lerp(light,.6f),Surface.Starburst,.42f),land-.03f,.34f,.3f);
        for(int i=0;i<2;i++){
            var choir=s.Add($"Choir ring {i}",Shape.Torus,centre,1.7f,1.7f,i==0?light:Gold,Surface.Plain,new(0,90,0),.6f);
            choir.Thickness=.03f;choir.Segments=36;
            Brief(choir,land+.1f*i,.5f,.6f);choir.GrowTo=3.2f+.5f*i;choir.Lavish=i==1;
        }
        s.Lasts(land+.95f);
        // Light settles on the ground under the party while the wings are open.
        var g=c.Stage(born,c.Centre,0,Math.Clamp(c.Spread/2.6f,1,1.5f));
        var grace=g.Floor("Grace",new(0,0,.07f),5.4f,light,Surface.Corona,.3f);
        grace.FadeIn=.4f;grace.SpinDegreesPerSecond=20;
        Brief(g.Floor("Hymn",new(0,0,.1f),6.4f,main,Surface.Wave,.8f),land,.6f,.15f);
        g.Lasts(land+.95f);
        foreach(int m in c.Marks){
            var a=c.Stage(hit,Places[m]);
            Brief(a.Streak("Ray",new(-.4f,0,4.6f),new(0,0,.4f),1.3f,light,.8f),0,.5f,.6f);
            Brief(a.Light("Lifted",new(0,0,1.1f),2.2f,Colors.White.Lerp(light,.5f),Surface.Starburst,.48f),0,.4f,.4f);
            Brief(a.Floor("Halo ring",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),.02f,.6f,.2f);
            var column=a.Light("Rising light",new(0,0,.5f),2.2f,light,Surface.Corona,.38f);
            Brief(column,.05f,.9f,.6f);column.Travel=SZ*1.4f;
            for(int i=0;i<4;i++){
                float turn=i*MathF.Tau/4+.4f;
                var plume=a.Add($"Plume {i}",Shape.Rect,default,.34f,.9f,i%2==0?light:Colors.White,Surface.Feather,new(30*i,20,80*i),.8f);
                Arc(plume,new(.5f*MathF.Cos(turn),.5f*MathF.Sin(turn),3.2f),new(.9f*MathF.Cos(turn),.9f*MathF.Sin(turn),.3f),.2f,8);
                Brief(plume,.02f+.07f*i,.85f);plume.SwingDegrees=160;plume.Lavish=i>1;
            }
            for(int i=0;i<3;i++){
                var mote=a.Light($"Mote {i}",new(.5f*MathF.Cos(i*2.1f),.5f*MathF.Sin(i*2.1f),.4f),.4f,light,Surface.Spark,.9f);
                Brief(mote,.1f+.1f*i,.7f);mote.Travel=SZ*1.6f;mote.Lavish=i>0;
            }
            a.Lasts(1.05f);
        }
        return hit-.14f;
    }
}
