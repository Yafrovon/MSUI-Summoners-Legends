using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures for families 82 to 90: a flytrap, a ring of drowned
// trees, tumbleweeds, an owl, pack ice, a thigh bone, bamboo, a wreck and coral.
// Each keeps its own colours and takes the element only for its light.
public partial class Valley
{
    static Sculptor[] Kinds9Table()=>[
        new("kind:82","flytrap",(v,c)=>v.SculptThornLasher(c),.1f),
        new("kind:83","dead trees",(v,c)=>v.SculptBogGiant(c),.18f),
        new("kind:84","tumbleweeds",(v,c)=>v.SculptPlainstrider(c),.14f,CastMode.Close),
        new("kind:85","owl",(v,c)=>v.SculptMoonOwl(c),0),
        new("kind:86","pack ice",(v,c)=>v.SculptFrostsaber(c),.2f,CastMode.Close),
        new("kind:87","bone",(v,c)=>v.SculptLaughingHyena(c),.12f,CastMode.Close),
        new("kind:88","bamboo",(v,c)=>v.SculptJungleTiger(c),.18f,CastMode.Close),
        new("kind:89","wreck",(v,c)=>v.SculptSeaSerpent(c),.2f),
        new("kind:90","coral",(v,c)=>v.SculptReefMyrmidon(c),.22f,CastMode.Close)];

    // The flat direction from the caster to its targets. Support casts fall back to the caster's facing.
    static Vector3 K9Dir(Casting c)
    {
        var flat=new Vector3(c.Line.X,0,c.Line.Z);
        return flat.Length()>.3f?flat.Normalized():c.Facing.Normalized();
    }
    // The most open floor near a point, leaning one way, so a subject never stands on a unit.
    Vector3 K9Open(Vector3 near,float reach,Vector3 lean)
    {
        var best=near;
        float score=float.MinValue;
        for(int ring=0;ring<4;ring++)
            for(int i=0;i<(ring==0?1:10);i++){
                float a=i*MathF.Tau/10+ring*.3f,r=reach*ring/3f;
                var at=near+new Vector3(MathF.Cos(a),0,MathF.Sin(a))*r;
                float room=Math.Min(2,Places.Values.Min(unit=>new Vector2(unit.X-at.X,unit.Z-at.Z).Length()));
                float value=room-.3f*r+.25f*lean.Dot(at-near);
                if(value>score){score=value;best=at;}
            }
        return best;
    }
    // A carrier that comes up through the floor, stands and goes back down.
    static Piece K9Rise(Sculpt s,string name,Vector3 at,float depth,float start,float rise,float sinkAt,float sink)
    {
        var hub=s.Hub(name,at);
        hub.Path.AddRange([at-SZ*depth,at,at,at-SZ*(depth+.3f)]);
        hub.PathAt.AddRange([start,start+rise,sinkAt,sinkAt+sink]);
        return hub;
    }
    // A flat card hinged at its foot: width across, height along its own axis, turned by euler.
    static Piece K9Card(Sculpt s,string name,Vector3 root,float w,float h,Color tint,Surface surface,Vector3 euler,float? glow=null)
    {
        var card=s.Add(name,Shape.Rect,root,w,h,tint,surface,euler,glow);
        card.Offset=new(0,0,h*.5f);
        return card;
    }

    // ── Briar bloom · flytrap ────────────────────────────────────────────────
    // A carnivorous flower pushes up among the enemy, unfolds its spotted petals
    // around a toothed maw, and belches pollen as its tendrils sting every foe.
    float SculptThornLasher(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stem=Rgb(.2f,.4f,.16f),dark=Rgb(.12f,.26f,.1f),petal=Rgb(.7f,.1f,.12f),gum=Rgb(.4f,.05f,.1f),speck=Rgb(.95f,.85f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.15f),bloom=hit-born;
        c.Beats(formed:born+.64f,act:hit-.14f,settle:hit+.1f,end:hit+1.2f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,2.4f,-dir);
        const float size=1.3f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,3,main,light,false,bloom+1.15f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.2f,.04f,.36f,bloom+.6f,.35f);
        Piece R(Piece p)=>On(p,rise);
        Vector3[] spine=[new(0,0,-.3f),new(.16f,0,.6f),new(.04f,0,1.3f),new(0,0,1.85f)];
        for(int j=1;j<spine.Length;j++){
            R(s.Limb($"Stalk {j}",spine[j-1],spine[j],.52f-.07f*j,stem,Surface.Bark));
            R(s.Ovoid($"Node {j}",spine[j],SZ,.5f-.06f*j,.4f,dark,Surface.Bark));
        }
        for(int i=0;i<4;i++){
            var leaf=R(K9Card(s,$"Leaf {i}",new(0,0,.1f),.9f,1.5f,stem,Surface.Leaf,new(-62,0,i*90+40)));
            leaf.Sizes.AddRange([(0,.15f),(.2f+.04f*i,.15f),(.45f+.04f*i,1)]);
            leaf.Lavish=i%2==1;
        }
        // The head nods on its neck: back before the belch, forward on it.
        var crown=new Vector3(0,0,1.9f);
        var neck=R(s.Hub("Neck",crown));
        neck.Hinge=SY;neck.Turn.AddRange([(0,0),(.5f,-6),(bloom-.16f,14),(bloom,-16),(bloom+.3f,0)]);
        Piece H(Piece p)=>On(p,neck);
        H(s.Ovoid("Bulb",crown+SZ*.2f,SZ,1.15f,.8f,gum,Surface.Plasma));
        H(s.Ovoid("Calyx",crown-SZ*.05f,SZ,.8f,.5f,stem,Surface.Bark));
        var throat=H(s.Add("Throat",Shape.Disc,crown+SZ*.58f,1.5f,1.5f,light,Surface.Stud,new(90,0,0),.8f));
        throat.StartAt=.5f;throat.FadeIn=.2f;
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10;
            var root=crown+new Vector3(.48f*MathF.Cos(a),.48f*MathF.Sin(a),.5f);
            var tooth=H(s.Limb($"Tooth {i}",root,root+new Vector3(-.1f*MathF.Cos(a),-.1f*MathF.Sin(a),.36f),.14f,Bone,Surface.Ivory,kind:Shape.Cone));
            tooth.StartAt=.45f+.015f*i;
        }
        // Six petals hinge at the rim: a closed bud, then wide open, a snap on the belch, open again.
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.26f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var k=crown+radial*.52f+SZ*.3f;
            var hub=H(s.Hub($"Petal {i}",k));
            hub.Hinge=tangent;
            hub.Turn.AddRange([(0,-24),(.42f+.03f*i,-24),(.62f+.03f*i,62),(bloom-.16f,66),(bloom-.02f,26),(bloom+.14f,70),(bloom+.5f,60)]);
            On(s.Limb($"Rib {i}",k,k+SZ*1.15f,.2f,gum,Surface.Plasma),hub);
            On(K9Card(s,$"Petal card {i}",k,1,1.45f,petal,Surface.Leaf,new(0,0,Mathf.RadToDeg(a)-90)),hub);
            var inner=On(K9Card(s,$"Petal glow {i}",k-radial*.03f,.9f,1.35f,main,Surface.Leaf,new(0,0,Mathf.RadToDeg(a)-90),.3f),hub);
            inner.Lavish=true;
            for(int n=0;n<3;n++){
                var dot=On(s.Ovoid($"Spot {i}/{n}",k-radial*.07f+SZ*(.35f+.3f*n)+tangent*(.14f*(n%2*2-1)),radial,.16f,.07f,speck,Surface.Ivory),hub);
                dot.Lavish=n==1;
            }
            On(s.Limb($"Petal tip {i}",k+SZ*1.15f,k+SZ*1.5f-radial*.08f,.14f,gum,Surface.Plasma,kind:Shape.Cone),hub);
        }
        // Four tendrils coil at the foot and whip out on the hit.
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.8f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*.45f+SZ*.2f;
            var whip=R(s.Hub($"Tendril {i}",foot));
            whip.Hinge=tangent;
            whip.Turn.AddRange([(0,-10),(.4f,-10),(.7f,18),(bloom-.14f,-8),(bloom,58),(bloom+.25f,30)]);
            Vector3[] curl=[foot,foot+radial*.2f+SZ*.7f,foot+radial*.55f+SZ*1.25f,foot+radial*1.05f+SZ*1.5f,foot+radial*1.5f+SZ*1.35f];
            for(int j=1;j<curl.Length;j++)
                On(s.Limb($"Tendril {i}/{j}",curl[j-1],curl[j],.2f-.035f*j,j%2==0?stem:dark,Surface.Bark,kind:j==curl.Length-1?Shape.Cone:Shape.Cylinder),whip);
            var barb=On(s.Light($"Sting {i}",curl[^1],.5f,light,Surface.Spark,.9f),whip);
            barb.StartAt=bloom-.2f;
        }
        var mouth=crown+SZ*.8f;
        Brief(s.Light("Belch",mouth,3.4f,light,Surface.Starburst,.95f),bloom-.03f,.3f,.3f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            var puff=s.Light($"Pollen {i}",mouth+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.1f),1.7f+.2f*i,i%2==0?main:speck,Surface.Smoke,.55f);
            Brief(puff,bloom+.02f*i,.85f,.4f);puff.Travel=new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),1.1f);puff.Lavish=i>2;
        }
        var spores=s.Light("Spores",mouth,1.2f,speck,Surface.Spark,.6f);
        Brief(spores,bloom,.6f);spores.Sparks=(speck,40f,2.4f,1.4f);
        Brief(s.Floor("Pollen ring",new(0,0,.12f),6,main,Surface.Wave,.8f),bloom,.6f,.15f);
        s.Lasts(bloom+1.15f);

        // A lash of light to each foe, thorns left in it and a hanging taint.
        var reach=c.Stage(born,Vector3.Zero);
        var top=W(seat)+SZ*(2.6f*size);
        int order=0;
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var chest=floor+SZ*1.1f;
            Brief(reach.Streak($"Lash {m}",top,chest,.5f,main,.85f),bloom-.03f+.02f*order,.3f,.5f);
            var cloud=reach.Light($"Miasma {m}",chest,2.6f,main,Surface.Smoke,.55f);
            Brief(cloud,bloom+.04f,.95f,.6f);cloud.Travel=SZ*.4f;
            Brief(reach.Light($"Prick {m}",chest,2,light,Surface.Starburst,.9f),bloom-.01f,.24f,.3f);
            var taint=reach.Floor($"Taint {m}",floor+SZ*.09f,2.8f,main,Surface.Web,.8f);
            Brief(taint,bloom,.9f,.3f);taint.SpinDegreesPerSecond=50;
            for(int i=0;i<3;i++){
                float a=i*2.1f+order;
                var tail=chest+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.7f);
                var thorn=reach.Limb($"Thorn {m}/{i}",tail,tail.Lerp(chest,.55f),.12f,dark,Surface.Bark,kind:Shape.Cone);
                Brief(thorn,bloom-.02f+.02f*i,.5f);thorn.FadeOut=.1f;thorn.Lavish=i==2;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+order;
                var drip=reach.Add($"Drip {m}/{i}",Shape.Sphere,default,.14f,.2f,main,Surface.Plasma,default,.9f);
                Arc(drip,chest+SZ*.3f,floor+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.1f),.6f,6);
                Brief(drip,bloom+.1f+.03f*i,.45f);drip.Lavish=i>1;
            }
            order++;
        }
        reach.Lasts(bloom+1.05f);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.14f;
    }

    // ── Quagmire · dead trees ────────────────────────────────────────────────
    // Drowned trees stand up in a ring around the enemy from mud that begins to
    // turn. At the hit they lurch inward and the mire stiffens around every foe.
    float SculptBogGiant(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.4f,.38f,.35f),rot=Rgb(.24f,.22f,.2f),moss=Rgb(.36f,.44f,.26f),mud=Rgb(.2f,.15f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),grip=hit-born;
        c.Beats(formed:born+.72f,act:hit-.16f,settle:hit+.1f,end:hit+1.25f);
        var dir=K9Dir(c);
        float ring=c.Spread*.95f;
        var s=c.Stage(born,c.Centre,Heading(dir));
        Ground(s,Vector3.Zero,ring*1.75f,main,light,true,grip+1.2f);
        var mire=s.Floor("Mire",new(0,0,.05f),ring*2.5f,mud,Surface.Stud,.8f);
        mire.Blend=Blend.Alpha;mire.FadeIn=.25f;
        var churn=s.Floor("Churn",new(0,0,.065f),ring*2.6f,Rgb(.36f,.28f,.2f),Surface.Accretion,.8f);
        churn.Blend=Blend.Alpha;churn.FadeIn=.3f;churn.SpinDegreesPerSecond=-55;
        const int count=6;
        for(int i=0;i<count;i++){
            float a=i*MathF.Tau/count+.35f,tall=1+.14f*(i%3)-.1f*(i%2),late=.05f*i;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*ring;
            var hub=s.Hub($"Tree {i}",foot);
            hub.Path.AddRange([foot-SZ*4.4f,foot,foot,foot-SZ*4.6f]);
            hub.PathAt.AddRange([late,.42f+late,grip+.62f,grip+1]);
            // A positive turn leans the tree outward. It stands a little outward, then lurches in.
            hub.Hinge=tangent;
            hub.Turn.AddRange([(0,14),(.42f+late,14),(.62f+late,9),(grip-.16f,11),(grip-.01f,-30),(grip+.08f,-24),(grip+.6f,-26)]);
            Vector3 T(float x,float y,float z)=>foot+radial*x+tangent*y+SZ*(z*tall);
            Vector3[] bole=[T(0,0,-.3f),T(.04f,.05f,1.3f),T(-.05f,-.04f,2.5f),T(.02f,.06f,3.3f)];
            for(int j=1;j<bole.Length;j++){
                On(s.Limb($"Trunk {i}/{j}",bole[j-1],bole[j],.56f-.11f*j,j%2==1?wood:rot,Surface.Bark),hub);
                var burl=On(s.Ovoid($"Burl {i}/{j}",bole[j],SZ,.5f-.1f*j,.4f,rot,Surface.Bark),hub);
                burl.Lavish=j==2;
            }
            var snag=On(s.Limb($"Snag {i}",bole[3],T(.1f,.12f,3.75f),.22f,wood,Surface.Bark,kind:Shape.Cone),hub);
            snag.Segments=6;
            for(int k=0;k<3;k++){
                int side=k%2*2-1;
                var root=T(0,0,1.5f+.6f*k);
                var tip=T(-.25f,side*(.95f-.2f*k),1.9f+.62f*k);
                On(s.Limb($"Limb {i}/{k}",root,tip,.2f-.03f*k,wood,Surface.Bark),hub);
                var stub=On(s.Limb($"Break {i}/{k}",tip,tip+(tip-root).Normalized()*.3f+SZ*.1f,.14f,rot,Surface.Bark,kind:Shape.Cone),hub);
                stub.Lavish=k==1;
                if(k<2){
                    var drape=On(s.Add($"Moss {i}/{k}",Shape.Rect,tip-SZ*.62f,.7f,1.3f,moss,Surface.Silk,new(0,0,Mathf.RadToDeg(a)+25*side)),hub);
                    drape.SwingDegrees=10*side;drape.Duration=grip;drape.Lavish=k==1;
                }
            }
            for(int k=0;k<3;k++){
                float b=k*2.1f+i;
                var toe=On(s.Limb($"Root {i}/{k}",T(0,0,.25f),foot+new Vector3(.75f*MathF.Cos(b),.75f*MathF.Sin(b),-.1f),.2f,rot,Surface.Bark),hub);
                toe.Lavish=k==2;
            }
            On(s.Ovoid($"Hollow {i}",T(-.2f,0,1.05f),radial,.24f,.1f,Rgb(.05f,.04f,.04f),Surface.Runestone),hub);
            var wisp=On(s.Light($"Marsh light {i}",T(-.3f,0,1.05f),.6f,light,Surface.Spark,.8f),hub);
            wisp.StartAt=.5f+late;wisp.Lavish=i%2==1;
        }
        // The mire draws in and sets hard.
        Brief(s.Floor("Suck",new(0,0,.1f),ring*2.4f,light,Surface.Wave,.85f),grip-.04f,.4f,1.5f);
        var crust=s.Floor("Crust",new(0,0,.08f),ring*2.3f,main.Lerp(Colors.White,.5f),Surface.Fracture,.9f);
        crust.StartAt=grip;crust.FadeIn=.06f;
        Brief(s.Floor("Stiffen",new(0,0,.09f),ring*2.3f,Colors.White,Surface.Fracture,1),grip,.5f);
        Brief(s.Light("Lurch",new(0,0,2.2f),ring*2.2f,light,Surface.Starburst,.8f),grip-.03f,.3f,.4f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.2f;
            var haze=s.Light($"Bog haze {i}",new(ring*.6f*MathF.Cos(a),ring*.6f*MathF.Sin(a),.5f),2.8f,Rgb(.58f,.64f,.56f),Surface.Smoke,.4f);
            Brief(haze,.3f+.1f*i,grip+.3f,.6f);haze.Travel=SZ*.7f;haze.Lavish=i%2==1;
        }
        s.Lasts(grip+1.2f);
        foreach(int m in c.Marks){
            var hold=c.Stage(hit,Places[m],Heading(dir));
            Brief(hold.Floor("Gripped",new(0,0,.11f),2.9f,light,Surface.Wave,.85f),0,.45f,1.5f);
            Brief(hold.Light("Seize",new(0,0,.9f),2.2f,light,Surface.Starburst,.85f),-.01f,.26f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f;
                var foot=new Vector3(.62f*MathF.Cos(a),.62f*MathF.Sin(a),0);
                var clod=hold.Limb($"Mud {i}",foot,foot+new Vector3(-.16f*MathF.Cos(a),-.16f*MathF.Sin(a),.5f+.14f*(i%3)),.4f,mud,Surface.Bark,kind:Shape.Cone);
                clod.Segments=7;
                clod.Path.AddRange([foot-SZ*.8f,foot]);clod.PathAt.AddRange([.01f*i,.09f+.01f*i]);
                clod.Duration=.85f;clod.EndAtDuration=true;clod.Lavish=i>2;
                if(i<3)Brief(hold.Streak($"Drag {i}",new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),1.3f),new(.62f*MathF.Cos(a),.62f*MathF.Sin(a),.1f),.4f,main,.8f),0,.35f,.5f);
            }
            var fog=hold.Light("Bog breath",new(0,0,.5f),2.4f,Rgb(.6f,.66f,.6f),Surface.Smoke,.45f);
            Brief(fog,.05f,.9f,.6f);fog.Travel=SZ*.6f;fog.Lavish=true;
            hold.Lasts(1);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,4);
        Quake(c,born+.06f,.06f,.4f);
        return hit-.12f;
    }

    // ── Fleet kick · tumbleweeds ─────────────────────────────────────────────
    // Tumbleweeds blow in beside the running strider and its kick sends them
    // bounding through the whole enemy line in a cloud of dust.
    float SculptPlainstrider(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color twig=Rgb(.62f,.5f,.3f),dry=Rgb(.45f,.36f,.22f),chaff=Rgb(.7f,.62f,.48f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),kick=hit-born;
        c.Beats(formed:hit-.24f,act:hit-.1f,settle:hit+.14f,end:hit+1);
        var dir=K9Dir(c);
        var side=Vector3.Up.Cross(dir);
        var s=c.Stage(born,Vector3.Zero);
        float back=Math.Clamp(c.Line.Length()*.55f,2.5f,5);
        int weeds=Math.Max(5,c.Marks.Length);
        var axis=W(side);
        for(int i=0;i<weeds;i++){
            int m=c.Marks[i%c.Marks.Length];
            float r=.5f+.1f*(i%3),lane=i-(weeds-1)*.5f;
            float drift=i<c.Marks.Length?0:.7f*(i%2*2-1);
            var mark=Places[m]+side*drift;
            var begin=W(mark-dir*(back+.5f*(i%2))+side*(lane*.45f))+SZ*r;
            var near=W(mark-dir*.4f)+SZ*r;
            var past=W(mark+dir*3.4f+side*(lane*.35f))+SZ*r;
            var gone=W(mark+dir*5.2f+side*(lane*.5f))+SZ*r;
            var hub=s.Hub($"Weed {i}",begin);
            hub.Path.AddRange([begin,near,past,gone]);
            hub.PathAt.AddRange([.04f*(i%3),kick,kick+.32f,kick+.62f]);
            hub.Duration=kick+.62f;hub.EndAtDuration=true;
            hub.Sizes.AddRange([(0,.3f),(.16f,1),(kick+.45f,1),(kick+.62f,.6f)]);
            // Roll at the rate the ground passes underneath. The kick turns small hops into bounds.
            float radius=r,phase=i*1.7f,launch=kick;
            var start=begin;
            hub.Animate=(part,time)=>{
                float travelled=(part.Node.Position-start).Length();
                float hop=time<launch?.2f:.85f;
                part.Node.Position+=SZ*(hop*MathF.Abs(MathF.Sin(travelled*.9f+phase)));
                part.Node.Basis=new Basis(axis,travelled/radius)*part.Node.Basis;
            };
            float life=hub.Duration;
            Piece R(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=life;p.FadeOut=.12f;return p;}
            for(int k=0;k<6;k++){
                var hoop=R(s.Add($"Hoop {i}/{k}",Shape.Torus,begin,2*r,2*r,k%2==0?twig:dry,Surface.Bark,new(k*37+i*20,k*61,k*29)));
                hoop.Thickness=.07f;hoop.Segments=18;hoop.Lavish=k>3;
            }
            R(s.Ovoid($"Tangle {i}",begin,SZ,1.05f*r,1.05f*r,dry*.8f,Surface.Bark));
            for(int k=0;k<6;k++){
                float u=k*2.4f,v=-.6f+.24f*k;
                var spoke=new Vector3(MathF.Cos(u)*MathF.Cos(v),MathF.Sin(u)*MathF.Cos(v),MathF.Sin(v));
                var prong=R(s.Limb($"Twig {i}/{k}",begin+spoke*(r*.6f),begin+spoke*(r*1.3f),.06f,twig,Surface.Bark,kind:Shape.Cone));
                prong.Segments=6;prong.Lavish=k>3;
            }
            var cloud=s.Light($"Dust {i}",begin,2.2f*r+1,chaff,Surface.Smoke,.5f);
            cloud.Path.AddRange(hub.Path);cloud.PathAt.AddRange(hub.PathAt);
            cloud.Duration=life;cloud.EndAtDuration=true;cloud.FadeIn=.15f;cloud.FadeOut=.2f;cloud.Lavish=i%2==1;
        }
        var centre=W(c.Centre);
        var along=W(dir);
        for(int i=-1;i<=1;i++){
            var gust=s.Streak($"Gust {i}",centre-along*(back*.6f)+axis*(i*c.Spread*.5f)+SZ*.5f,centre+along*(c.Spread+2)+axis*(i*c.Spread*.6f)+SZ*.7f,1.2f,chaff,.5f);
            Brief(gust,kick-.06f,.45f,.5f);gust.Lavish=i!=0;
        }
        Brief(s.Floor("Kick ring",W(Places[c.Marks[0]])+SZ*.1f,3.4f,main,Surface.Wave,.85f),kick,.45f,.15f);
        Brief(s.Light("Kick",W(Places[c.Marks[0]])+SZ*.9f,2.8f,light,Surface.Starburst,.9f),kick-.02f,.24f,.3f);
        s.Lasts(kick+.75f);
        foreach(int m in c.Marks){
            var bump=c.Stage(hit,Places[m],Heading(dir));
            var bed=bump.Floor("Dust bed",new(0,0,.05f),2.6f,Rgb(.3f,.26f,.18f),Surface.Veil,.5f);
            bed.Blend=Blend.Alpha;
            Brief(bump.Light("Bump",new(0,0,1),2.3f,light,Surface.Starburst,.9f),-.01f,.24f,.3f);
            Brief(bump.Floor("Scuff",new(0,0,.09f),2.8f,main,Surface.Wave,.8f),0,.4f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var puff=bump.Light($"Puff {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.4f),1.9f,chaff,Surface.Smoke,.5f);
                Brief(puff,.03f*i,.7f,.5f);puff.Travel=new Vector3(.6f,0,.6f);puff.Lavish=i==2;
            }
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var chip=bump.Add($"Snap {i}",Shape.Cylinder,default,.06f,.36f,twig,Surface.Bark,new(i*40,60,i*75));
                chip.Segments=6;
                Arc(chip,new(0,0,.9f),new(1.3f*MathF.Cos(a)+.6f,1.3f*MathF.Sin(a),.1f),.8f+.2f*(i%3),7);
                Brief(chip,.01f*i,.45f);chip.SwingDegrees=320;chip.Lavish=i>2;
            }
            bump.Lasts(.75f);
        }
        return hit;
    }

    // ── Wingbeat · owl ───────────────────────────────────────────────────────
    // A white owl lands on a bare perch at the party's side, spreads its wings
    // and beats them once. White feathers fall on every ally.
    float SculptMoonOwl(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color plume=Rgb(.62f,.63f,.62f),cream=Rgb(.7f,.67f,.6f),fleck=Rgb(.45f,.38f,.3f),bark=Rgb(.34f,.3f,.27f),horn=Rgb(.8f,.62f,.26f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),beat=hit-born;
        c.Beats(formed:born+.84f,act:hit-.2f,settle:hit+.12f,end:hit+1.25f);
        var left=Vector3.Up.Cross(c.Facing);
        var seat=K9Open(c.Source+left*1.9f-c.Facing*.5f,1.6f,left-c.Facing);
        const float size=1.05f;
        var s=c.Stage(born,seat,Heading(c.Facing),size);
        Ground(s,Vector3.Zero,2.2f,main,light,false,beat+1.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.03f,.3f,beat+.78f,.35f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Post",new(0,0,-.3f),new(.04f,0,1.62f),.3f,bark,Surface.Bark));
        R(s.Limb("Bough",new(-.05f,-.75f,1.58f),new(.05f,.8f,1.78f),.2f,bark,Surface.Bark));
        R(s.Limb("Stub",new(.02f,0,1.1f),new(.3f,.25f,1.45f),.12f,bark,Surface.Bark,kind:Shape.Cone));
        R(s.Limb("Broken twig",new(0,.7f,1.76f),new(.1f,1.02f,2.05f),.09f,bark,Surface.Bark,kind:Shape.Cone)).Lavish=true;
        R(s.Ovoid("Knot",new(0,0,1.66f),SZ,.36f,.3f,bark,Surface.Bark));
        // It glides down, settles, and leaves upward after the beat.
        var perch=new Vector3(0,0,1.8f);
        var owl=s.Hub("Owl",perch);
        owl.Path.AddRange([perch+new Vector3(1.1f,0,3),perch+new Vector3(1.1f,0,3),perch+new Vector3(.25f,0,.5f),perch,perch,perch+new Vector3(-.2f,0,.6f),perch+new Vector3(-.9f,0,3.4f)]);
        owl.PathAt.AddRange([0,.22f,.5f,.6f,beat+.3f,beat+.45f,beat+.85f]);
        owl.Sizes.AddRange([(0,.001f),(.2f,.001f),(.26f,1),(beat+.5f,1),(beat+.88f,.001f)]);
        Piece O(Piece p)=>On(p,owl);
        Vector3 P(float x,float y,float z)=>perch+new Vector3(x,y,z);
        O(s.Ovoid("Body",P(0,0,.62f),SZ,.95f,1.2f,plume,Surface.Ivory));
        O(s.Ovoid("Breast",P(.16f,0,.6f),SZ,.78f,.95f,cream,Surface.Ivory));
        O(s.Ovoid("Head",P(.06f,0,1.36f),SZ,.86f,.74f,plume,Surface.Ivory));
        O(s.Limb("Beak",P(.46f,0,1.3f),P(.6f,0,1.12f),.15f,horn,Surface.Ivory,kind:Shape.Cone));
        for(int i=0;i<6;i++){
            var mottle=O(s.Ovoid($"Fleck {i}",P(.5f-.04f*(i/2),(i%2*2-1)*(.12f+.06f*(i/2)),.86f-.2f*(i/2)),SX,.12f,.05f,fleck,Surface.Ivory));
            mottle.Lavish=i>3;
        }
        for(int i=-1;i<=1;i++)
            O(K9Card(s,$"Tail {i}",P(-.3f,i*.12f,.25f),.34f,.9f,i==0?cream:plume,Surface.Feather,new(0,200,i*14)));
        for(int side=-1;side<=1;side+=2){
            O(s.Add($"Face {side}",Shape.Disc,P(.45f,side*.17f,1.38f),.78f,.78f,cream,Surface.Stud,new(0,0,-90)));
            O(s.Ovoid($"Eye {side}",P(.47f,side*.18f,1.42f),SX,.22f,.12f,Rgb(.06f,.05f,.08f),Surface.Runestone));
            O(s.Light($"Eye shine {side}",P(.55f,side*.16f,1.46f),.26f,light,Surface.Spark,.95f));
            O(s.Limb($"Tuft {side}",P(-.02f,side*.26f,1.66f),P(-.1f,side*.4f,2.02f),.16f,fleck,Surface.Ivory,kind:Shape.Cone));
            for(int k=0;k<3;k++){
                var claw=O(s.Limb($"Talon {side}/{k}",P(.12f,side*(.16f+.07f*k),.1f),P(.24f,side*(.14f+.09f*k),-.14f),.07f,horn,Surface.Ivory,kind:Shape.Cone));
                claw.Lavish=k==1;
            }
            // A wing turns about the body's forward axis: up on the glide, folded at
            // rest, spread before the hit, then one hard beat down.
            var shoulder=P(-.04f,side*.4f,1.02f);
            var wing=O(s.Hub($"Wing {side}",shoulder));
            wing.Hinge=SX;
            wing.Turn.AddRange([(0,side*38),(.5f,side*38),(.6f,side*10),(.84f,-side*64),(beat-.2f,-side*64),(beat-.1f,side*46),(beat,-side*30),
                (beat+.16f,side*24),(beat+.3f,-side*20),(beat+.45f,side*40),(beat+.6f,-side*20),(beat+.75f,side*36)]);
            var elbow=shoulder+new Vector3(.05f,side*.8f,.12f);
            var wrist=shoulder+new Vector3(-.02f,side*1.6f,.04f);
            On(s.Limb($"Arm {side}",shoulder,elbow,.24f,plume,Surface.Ivory),wing);
            On(s.Limb($"Hand {side}",elbow,wrist,.18f,plume,Surface.Ivory),wing);
            for(int j=0;j<8;j++){
                float u=j/7f,len=.75f+.6f*u,angle=side*(168-64*u);
                var root=shoulder.Lerp(wrist,.12f+.88f*u);
                var quill=On(K9Card(s,$"Flight {side}/{j}",root,.36f,len,j%2==0?plume:cream,Surface.Feather,new(0,angle,90)),wing);
                quill.Lavish=j%3==1;
                if(j%2==0){
                    var covert=On(K9Card(s,$"Covert {side}/{j}",root+SX*.05f,.3f,len*.5f,fleck,Surface.Feather,new(0,angle,90)),wing);
                    covert.Lavish=j==2||j==6;
                }
            }
        }
        Brief(s.Floor("Wingbeat",new(0,0,.12f),7,light,Surface.Wave,.8f),beat-.02f,.6f,.12f);
        Brief(s.Light("Moonlight",perch+SZ*.9f,4.2f,light,Surface.Corona,.4f),beat-.3f,.9f,.6f);
        Brief(s.Light("Hush",perch+SZ*.9f,2.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,.4f),beat-.03f,.3f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var loose=s.Add($"Loose feather {i}",Shape.Rect,default,.22f,.6f,cream,Surface.Feather,new(i*30,70,i*60));
            Arc(loose,perch+SZ*.9f,perch+new Vector3(1.6f*MathF.Cos(a),1.6f*MathF.Sin(a),-.9f),.5f,8);
            Brief(loose,beat+.02f*i,.9f);loose.SwingDegrees=140;loose.Lavish=i%2==1;
        }
        s.Lasts(beat+1.2f);
        foreach(int m in c.Marks){
            var gift=c.Stage(hit-.05f,Places[m]);
            Brief(gift.Floor("Moon pool",new(0,0,.08f),2.8f,light,Surface.Wave,.75f),.05f,.8f,.25f);
            Brief(gift.Floor("Glade",new(0,0,.06f),2.4f,main*.6f,Surface.Stud,.4f),.05f,1,.3f);
            Brief(gift.Streak("Rising light",new(0,0,.1f),new(0,0,3.2f),1.2f,light,.6f),.08f,.8f,.6f);
            Brief(gift.Light("Stir",new(0,0,1.1f),2.2f,Colors.White.Lerp(light,.5f),Surface.Starburst,.7f),.05f,.4f,.4f);
            for(int i=0;i<7;i++){
                float a=i*2.399963f,r=.3f+.12f*(i%4);
                var top=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),3.1f+.2f*(i%3));
                var fall=gift.Add($"Feather {i}",Shape.Rect,top,.24f,.62f,i%2==0?cream:plume,Surface.Feather,new(20*(i%3),80,i*50));
                fall.Path.AddRange([top,top+new Vector3(.25f,-.2f,-1.3f),new Vector3(top.X*.6f-.1f,top.Y*.6f+.15f,.5f)]);
                Brief(fall,.04f*i,.95f);fall.SwingDegrees=(i%2*2-1)*70;fall.Lavish=i>3;
            }
            gift.Lasts(1.15f);
        }
        return hit-.05f;
    }

    // ── Winter pounce · pack ice ─────────────────────────────────────────────
    // Rime runs out under the enemy as the saber closes. On the hit the floor
    // flashes into a sheet of ice and slabs of pack ice heave up around every foe.
    float SculptFrostsaber(Casting c,bool study=false)
    {
        Color main=c.Main,light=c.Light;
        Color ice=Rgb(.66f,.84f,.95f),deep=Rgb(.36f,.6f,.8f),snow=Rgb(.92f,.96f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.6f),land=hit-born;
        c.Beats(formed:hit-.22f,act:hit-.1f,settle:hit+.12f,end:hit+1.2f);
        if(study){
            var lane=c.Stage(0,c.Centre);
            foreach(int id in c.Marks){
                var foot=W(Places[id]-c.Centre)+SZ*.09f;
                var start=W(c.Source-c.Centre)+SZ*.09f;
                var mid=foot.Lerp(start,.31f);
                Scored(lane,"Run fracture",[start,start.Lerp(foot,.45f),mid+SY*.43f,foot],.17f,ice,.33f,.81f,.63f,Surface.Plasma);
                if(SnowStudy is {Success:true} state&&id==state.Prey)
                    HcWake(lane,"Tailwind",HcLob(foot,start,1.22f),hit+.24f,.6f,14,.77f,snow,deep);
            }
        }
        var dir=K9Dir(c);
        float wide=c.Spread*2.3f,ring=c.Spread*.82f;
        var s=c.Stage(born,c.Centre,Heading(dir));
        var creep=s.Floor("Rime",new(0,0,.05f),wide,snow,Surface.Stud,.3f);
        creep.Blend=Blend.Alpha;creep.GrowFrom=.1f;creep.Duration=land;creep.FadeIn=.1f;
        var hoar=s.Floor("Hoarfrost",new(0,0,.06f),wide*1.05f,main,Surface.Fracture,.5f);
        hoar.GrowFrom=.2f;hoar.Duration=land;hoar.FadeIn=.2f;
        var sheet=s.Floor("Ice sheet",new(0,0,.07f),wide,ice,Surface.Stud,.62f);
        sheet.Blend=Blend.Alpha;sheet.StartAt=land-.02f;sheet.FadeIn=.05f;
        var gleam=s.Floor("Gleam",new(0,0,.08f),wide*.95f,light,Surface.Accretion,.45f);
        gleam.StartAt=land;gleam.FadeIn=.1f;gleam.SpinDegreesPerSecond=8;
        var cracks=s.Floor("Cracks",new(0,0,.09f),wide,snow,Surface.Fracture,.75f);
        cracks.StartAt=land;cracks.FadeIn=.05f;
        Brief(s.Floor("Flash freeze",new(0,0,.1f),wide,Colors.White,Surface.Fracture,1),land-.02f,.55f);
        Brief(s.Floor("Frost ring",new(0,0,.12f),wide*1.2f,light,Surface.Wave,.9f),land,.55f,.12f);
        Brief(s.Light("Snap",new(0,0,.9f),wide*.8f,snow,Surface.Starburst,.85f),land-.02f,.3f,.4f);
        // Seven great slabs break through around the line and tip outward.
        const int slabs=7;
        for(int i=0;i<slabs;i++){
            float a=i*MathF.Tau/slabs+.2f,h=1.5f+.45f*(i%3),w=.9f+.2f*(i%2),up=land+.015f*i;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*ring;
            var hub=s.Hub($"Slab {i}",foot);
            hub.Path.AddRange([foot-SZ*(h+.3f),foot-SZ*(h+.3f),foot,foot,foot-SZ*(h+.5f)]);
            hub.PathAt.AddRange([0,up-.01f,up+.09f,land+.72f,land+1.05f]);
            hub.Hinge=tangent;
            hub.Turn.AddRange([(0,8),(up,8),(up+.1f,34-6*(i%3)),(up+.2f,28-6*(i%3))]);
            var body=foot+SZ*(h*.5f-.15f);
            On(s.Add($"Floe {i}",Shape.FacetedBlade,body,w,h,i%2==0?ice:deep,Surface.Runestone,new(0,0,Mathf.RadToDeg(a)-90)),hub);
            var sheen=On(s.Add($"Floe light {i}",Shape.FacetedBlade,body,w*1.06f,h*1.03f,main,Surface.Plasma,new(0,0,Mathf.RadToDeg(a)-90),.3f),hub);
            sheen.Lavish=i%2==1;
            var glint=On(s.Light($"Glint {i}",foot+SZ*(h-.2f),.7f,snow,Surface.Starburst,.8f),hub);
            glint.Lavish=i%3!=0;
            // A broken floe lies flat beyond each slab.
            float far=ring*1.32f,turn=Mathf.RadToDeg(a)+35*(i%2*2-1);
            var raft=s.Add($"Raft {i}",Shape.BevelBlock,new(far*MathF.Cos(a+.22f),far*MathF.Sin(a+.22f),.14f),1+.25f*(i%3),.26f,i%2==0?deep:ice,Surface.Runestone,new(6,5*(i%3),turn));
            raft.StartAt=land+.02f*i;raft.Sizes.AddRange([(0,.1f),(.1f,1),(.7f,1),(.95f,.05f)]);raft.Lavish=i%2==0;
            if(study){
                raft.Sizes.Clear();raft.StartAt=land;
                raft.Path.AddRange([raft.Origin-SZ*.5f,raft.Origin,raft.Origin,raft.Origin-SZ*.6f]);
                raft.PathAt.AddRange([0,.13f,.68f,.97f]);
                Brief(s.Floor("Rift",raft.Origin with {Z=.057f},2.52f,deep,Surface.Fracture,.91f),land-.19f,1.34f,.3f);
            }
        }
        s.Lasts(land+1.15f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2,.9f,1.6f);
            var pack=c.Stage(hit,Places[m],Heading(dir),girth);
            if(study&&!(SnowStudy is {Success:true} state&&m==state.Prey)){
                Brief(pack.Floor("Slow",SZ*.1f,2.89f,ice,Surface.Fracture,.91f),0,1.06f);
                Brief(pack.Light("Low cloud",SZ*.28f,2.42f,ice,Surface.Smoke,.82f),0,.77f);
                continue;
            }
            if(study)pack.Scale=Vector3.One*1.46f;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f,h=1.1f+.3f*(i%2)+.15f*i;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var foot=radial*.85f;
                var hub=pack.Hub($"Shard {i}",foot);
                hub.Path.AddRange([foot-SZ*(h+.3f),foot,foot,foot-SZ*(h+.5f)]);
                hub.PathAt.AddRange([.012f*i,.09f+.012f*i,.7f,1]);
                hub.Hinge=tangent;hub.Turn.AddRange([(0,6),(.1f,26+5*i),(.2f,20+5*i)]);
                var body=foot+SZ*(h*.5f-.12f);
                On(pack.Add($"Ice {i}",Shape.FacetedBlade,body,.7f,h,i%2==0?ice:snow,Surface.Runestone,new(0,0,Mathf.RadToDeg(a)-90)),hub);
                var lit=On(pack.Add($"Ice light {i}",Shape.FacetedBlade,body,.76f,h*1.03f,main,Surface.Plasma,new(0,0,Mathf.RadToDeg(a)-90),.3f),hub);
                lit.Lavish=i>1;
            }
            Brief(pack.Light("Bite",new(0,0,1),2.4f,snow,Surface.Starburst,.9f),-.01f,.26f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.2f;
                var chip=pack.Add($"Ice chip {i}",Shape.FacetedBlade,default,.14f,.4f,snow,Surface.Runestone,new(i*50,40,i*70));
                Arc(chip,new(0,0,.5f),new(1.4f*MathF.Cos(a),1.4f*MathF.Sin(a),.1f),.9f+.2f*(i%2),7);
                Brief(chip,.01f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            var breath=pack.Light("Cold breath",new(0,0,.6f),2.6f,snow,Surface.Smoke,.45f);
            Brief(breath,.04f,.9f,.6f);breath.Travel=SZ*.7f;breath.Lavish=true;
            pack.Lasts(1.1f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,34,true);
        return hit;
    }

    // ── Pack cackle · bone ───────────────────────────────────────────────────
    // A huge gnawed thigh bone spins in and clubs the victim three times,
    // tumbling end over end between the blows.
    float SculptLaughingHyena(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color marrow=Rgb(.5f,.2f,.18f),gnaw=Rgb(.3f,.24f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.55f),first=hit-born;
        c.Beats(formed:born+.18f,act:hit-.1f,settle:hit+.46f,end:hit+1.05f);
        var dir=K9Dir(c);
        int victim=c.Marks[0];
        float tall=Math.Clamp(bodies[victim],1.2f,2.6f);
        var s=c.Stage(born,Places[victim],Heading(dir));
        s.Floor("Scuffed ground",new(0,0,.05f),3,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var home=new Vector3(-2.8f,1.5f,3.3f);
        Vector3[] blows=[new(-.4f,.1f,tall*.6f),new(-.1f,-.35f,tall*.8f),new(.05f,.1f,tall+.1f)];
        var bone=s.Hub("Bone",home);
        bone.Path.AddRange([home,home.Lerp(blows[0],.5f)+SZ*.5f,blows[0],new(-1,1.3f,tall+1.3f),blows[1],new(-.9f,-1.3f,tall+1.5f),blows[2],new(1.4f,.5f,tall+1.9f),new(3,1,tall+1.2f)]);
        bone.PathAt.AddRange([0,first*.55f,first,first+.1f,first+.2f,first+.3f,first+.4f,first+.56f,first+.8f]);
        bone.Sizes.AddRange([(0,.3f),(.14f,1),(first+.6f,1),(first+.82f,.5f)]);
        bone.Duration=first+.84f;bone.EndAtDuration=true;
        bone.Animate=(part,time)=>part.Node.Basis=new Basis(SY,time*13)*part.Node.Basis;
        float life=bone.Duration;
        Piece B(Piece p){On(p,bone);p.EndAtDuration=true;p.Duration=life;p.FadeOut=.1f;return p;}
        B(s.Limb("Shaft",home-SZ*1.15f,home+SZ*1.15f,.36f,Bone,Surface.Ivory));
        B(s.Limb("Bone light",home-SZ*1.2f,home+SZ*1.2f,.46f,main,Surface.Plasma,.22f));
        for(int tip=-1;tip<=1;tip+=2){
            var cap=home+SZ*(1.2f*tip);
            B(s.Limb($"Flare {tip}",cap,home+SZ*(.6f*tip),.56f,Bone,Surface.Ivory,kind:Shape.Cone));
            for(int k=-1;k<=1;k+=2)
                B(s.Ovoid($"Condyle {tip}/{k}",cap+new Vector3(.2f*k,0,.12f*tip),SZ,.46f,.5f,Bone,Surface.Ivory));
            B(s.Ovoid($"Notch {tip}",cap+SZ*(.3f*tip),SX,.3f,.14f,gnaw,Surface.Runestone));
            var pith=B(s.Ovoid($"Marrow {tip}",cap+new Vector3(0,.2f,.2f*tip),SY,.2f,.1f,marrow,Surface.Plasma));
            pith.Lavish=tip>0;
            var line=B(s.Add($"Growth line {tip}",Shape.Torus,home+SZ*(.78f*tip),.44f,.44f,gnaw,Surface.Runestone));
            line.Thickness=.12f;line.Segments=14;
        }
        for(int i=0;i<3;i++){
            var crack=B(s.Streak($"Crack {i}",home+new Vector3(.19f,0,-.6f+.45f*i),home+new Vector3(.19f,.06f,-.2f+.45f*i),.12f,gnaw,.9f,Surface.Edge));
            crack.Blend=Blend.Alpha;
        }
        for(int i=0;i<6;i++){
            float a=i*1.9f;
            var bite=B(s.Ovoid($"Tooth mark {i}",home+new Vector3(.17f*MathF.Cos(a),.17f*MathF.Sin(a),-.7f+.28f*i),new Vector3(MathF.Cos(a),MathF.Sin(a),0),.1f,.05f,gnaw,Surface.Runestone));
            bite.Lavish=i%2==1;
        }
        for(int i=0;i<2;i++){
            var sinew=B(s.Add($"Sinew {i}",Shape.Rect,home+new Vector3(0,.2f*(i*2-1),1.05f-2.1f*i),.3f,.7f,marrow,Surface.Silk,new(0,180*i,90*i)));
            sinew.Lavish=i==1;
        }
        // After the third blow a split of light runs up the shaft.
        var split=B(s.Streak("Split",home-SZ*1.1f,home+SZ*1.1f,.3f,light,.9f));
        split.StartAt=first+.4f;
        var shade=s.Floor("Bone shadow",new(home.X,home.Y,.06f),1.8f,Rgb(.02f,.02f,.03f),Surface.Veil,.55f);
        shade.Blend=Blend.Alpha;
        foreach(var point in bone.Path)shade.Path.Add(new(point.X,point.Y,.06f));
        shade.PathAt.AddRange(bone.PathAt);shade.Duration=life;shade.EndAtDuration=true;shade.FadeIn=.1f;shade.FadeOut=.15f;
        var whoosh=s.Light("Whoosh",home,1.6f,Rgb(.8f,.78f,.7f),Surface.Smoke,.35f);
        whoosh.Path.AddRange(bone.Path);whoosh.PathAt.AddRange(bone.PathAt);
        whoosh.Duration=life;whoosh.EndAtDuration=true;whoosh.FadeIn=.1f;whoosh.FadeOut=.15f;whoosh.Lavish=true;
        for(int n=0;n<3;n++){
            float moment=first+.2f*n;
            var spot=blows[n];
            Brief(s.Light($"Thwack {n}",spot,2.6f+.3f*n,light,Surface.Starburst,.95f),moment-.02f,.22f,.3f);
            var clout=s.Add($"Clout {n}",Shape.Torus,spot,1,1,main,Surface.Plain,new(0,90,0),.7f);
            clout.Thickness=.06f;clout.Segments=22;Brief(clout,moment,.3f,.4f);clout.GrowTo=2.2f;
            var jolt=s.Floor($"Jolt {n}",new(0,0,.1f),2.6f+.4f*n,main,Surface.Wave,.8f);
            Brief(jolt,moment,.36f,.2f);jolt.Lavish=n==1;
            for(int i=0;i<4;i++){
                float a=i*1.7f+n;
                var chip=s.Add($"Chip {n}/{i}",Shape.Cone,default,.1f,.26f,Bone,Surface.Ivory,new(i*50,40,n*70));
                chip.Segments=6;
                Arc(chip,spot,spot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),-.5f),.5f,6);
                Brief(chip,moment+.01f*i,.4f);chip.SwingDegrees=280;chip.Lavish=i>1;
            }
            var puff=s.Light($"Dust {n}",spot-SZ*.2f,1.7f,Rgb(.7f,.66f,.58f),Surface.Smoke,.45f);
            Brief(puff,moment+.02f,.5f,.5f);puff.Travel=SZ*.4f;puff.Lavish=n==0;
        }
        Brief(s.Floor("Last crack",new(0,0,.08f),3,main,Surface.Fracture,.85f),first+.4f,.6f);
        s.Lasts(first+1.02f);
        // The second and third blows land after the hit, so they carry their own small jolts.
        Quake(c,hit+.2f,.07f,.18f);Quake(c,hit+.4f,.09f,.2f);
        return hit;
    }

    // ── Tiger rush · bamboo ──────────────────────────────────────────────────
    // A stand of bamboo springs up around the victim as the tiger rushes in.
    // Three canes are sheared through in turn, one for each hit, and topple.
    float SculptJungleTiger(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cane=Rgb(.4f,.62f,.24f),young=Rgb(.56f,.72f,.3f),joint=Rgb(.24f,.38f,.16f),blade=Rgb(.3f,.56f,.2f),pith=Rgb(.86f,.84f,.62f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),rush=hit-born;
        c.Beats(formed:born+.36f,act:hit-.1f,settle:hit+.46f,end:hit+1.2f);
        var dir=K9Dir(c);
        int victim=c.Marks[0];
        var s=c.Stage(born,Places[victim],Heading(dir));
        Ground(s,Vector3.Zero,3.4f,main,light,false,rush+1.15f);
        const int canes=8;
        for(int i=0;i<canes;i++){
            float a=i*MathF.Tau/canes+.4f,radius=1.15f+.15f*(i%3),tall=2.7f+.3f*(i%4),thick=.2f+.03f*(i%3),sprout=.04f*i,seg=tall/4;
            var foot=new Vector3(radius*MathF.Cos(a),radius*MathF.Sin(a),0);
            // Canes 1, 4 and 7 are the ones cut, on the first, second and third hit.
            int cut=i%3==1?i/3:-1;
            float moment=rush+.2f*Math.Max(0,cut);
            var root=s.Hub($"Cane {i}",foot);
            root.Path.AddRange([foot-SZ*.4f,foot,foot,foot-SZ*(tall+1)]);
            root.PathAt.AddRange([sprout,sprout+.1f,rush+.78f,rush+1.08f]);
            root.Sizes.AddRange([(0,.05f),(sprout+.01f,.05f),(sprout+.22f,1)]);
            // Every cane shivers on each blow.
            root.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            root.Turn.AddRange([(0,0),(rush-.04f,0),(rush+.03f,5),(rush+.16f,-2),(rush+.23f,5),(rush+.36f,-2),(rush+.43f,6),(rush+.7f,0)]);
            var top=root;
            var cutAt=foot+SZ*(seg*2);
            if(cut>=0){
                top=On(s.Hub($"Top {i}",cutAt),root);
                var fall=new Vector3(MathF.Cos(a+1.1f),MathF.Sin(a+1.1f),0);
                top.Hinge=new Vector3(-fall.Y,fall.X,0);
                top.Turn.AddRange([(0,0),(moment,0),(moment+.12f,14),(moment+.42f,96)]);
                top.Path.AddRange([cutAt,cutAt,cutAt+fall*.18f-SZ*.22f,cutAt+fall*.5f-SZ*(seg*2-.15f)]);
                top.PathAt.AddRange([0,moment,moment+.1f,moment+.44f]);
            }
            for(int j=0;j<4;j++){
                var carrier=j>=2?top:root;
                On(s.Limb($"Culm {i}/{j}",foot+SZ*(seg*j+.02f),foot+SZ*(seg*(j+1)-.02f),thick-.015f*j,(i+j)%2==0?cane:young,Surface.Ivory),carrier);
                if(j>0){
                    var node=On(s.Add($"Node {i}/{j}",Shape.Torus,foot+SZ*(seg*j),thick*1.25f,thick*1.25f,joint,Surface.Runestone),carrier);
                    node.Thickness=.3f;node.Segments=10;node.Lavish=cut<0&&j!=2;
                }
            }
            for(int k=0;k<3;k++){
                float b=a+k*2.1f;
                var spray=On(K9Card(s,$"Leaf {i}/{k}",foot+SZ*(tall-.25f*k),.34f,1.05f,k==1?young:blade,Surface.Leaf,new(-58-8*k,0,Mathf.RadToDeg(b))),top);
                spray.Lavish=k==2||cut<0&&k==1;
            }
            On(s.Limb($"Shoot {i}",foot+SZ*tall,foot+SZ*(tall+.4f),thick*.5f,young,Surface.Ivory,kind:Shape.Cone),top);
            if(cut<0)continue;
            Brief(s.Streak($"Shear {i}",cutAt+new Vector3(-.9f,-.1f,.35f),cutAt+new Vector3(.9f,.1f,-.35f),.6f,light,.95f),moment-.03f,.22f,.5f);
            Brief(s.Light($"Slash light {i}",cutAt,1.8f,light,Surface.Starburst,.9f),moment-.02f,.2f,.3f);
            var face=On(s.Ovoid($"Cut {i}",cutAt+SZ*.02f,new Vector3(.4f,0,1),thick*1.05f,.06f,pith,Surface.Ivory),root);
            face.StartAt=moment;
            for(int k=0;k<3;k++){
                float b=k*2.1f+i;
                var chip=s.Add($"Splinter {i}/{k}",Shape.Cylinder,default,.07f,.3f,k==0?pith:cane,Surface.Ivory,new(k*50,40,i*30));
                chip.Segments=6;
                Arc(chip,cutAt,cutAt+new Vector3(.9f*MathF.Cos(b),.9f*MathF.Sin(b),-seg*1.6f),.6f,7);
                Brief(chip,moment+.01f*k,.45f);chip.SwingDegrees=300;chip.Lavish=k==2;
            }
            for(int k=0;k<2;k++){
                var flutter=s.Add($"Falling leaf {i}/{k}",Shape.Rect,default,.24f,.6f,blade,Surface.Leaf,new(30*k,70,i*40));
                Arc(flutter,foot+SZ*(tall-.3f),foot+new Vector3(.8f*(k*2-1),.6f,.2f),.3f,7);
                Brief(flutter,moment+.1f+.06f*k,.8f);flutter.SwingDegrees=120*(k*2-1);flutter.Lavish=true;
            }
        }
        // Three rakes of the claws across the victim, each a little higher.
        for(int n=0;n<3;n++){
            float at=rush+.2f*n,height=.8f+.35f*n;
            int lead=n%2*2-1;
            for(int i=-1;i<=1;i++){
                var claw=s.Streak($"Claw {n}/{i}",new(-1.1f,.25f*i+.4f*lead,height+.5f),new(1.1f,.25f*i-.4f*lead,height-.3f),.5f,i==0?light:main,.95f);
                Brief(claw,at-.03f+.012f*(i+1),.24f,.5f);claw.Lavish=i!=0&&n==1;
            }
            Brief(s.Light($"Rake {n}",new(0,0,height),2.4f,light,Surface.Starburst,.9f),at-.02f,.22f,.3f);
            var pad=s.Floor($"Pad ring {n}",new(0,0,.11f),3,main,Surface.Wave,.8f);
            Brief(pad,at,.36f,.2f);pad.Lavish=n==1;
        }
        s.Lasts(rush+1.15f);
        // The second and third hits land after the first, so they carry their own small jolts.
        Quake(c,hit+.2f,.09f,.2f);Quake(c,hit+.4f,.1f,.22f);
        return hit;
    }

    // ── Riptide · wreck ──────────────────────────────────────────────────────
    // The barnacled bow and broken mast of a sunken ship heave up out of whirling
    // water before the enemy and roll over at the hit, dragging a freezing surge
    // across every foe.
    float SculptSeaSerpent(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.3f,.22f,.15f),soaked=Rgb(.18f,.14f,.11f),weed=Rgb(.2f,.42f,.3f),barnacle=Rgb(.78f,.76f,.68f),canvas=Rgb(.66f,.64f,.56f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),roll=hit-born;
        c.Beats(formed:born+.62f,act:hit-.24f,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        const float size=1.1f;
        // It stands in the open lane on the caster's side, far enough that the bow falls short of the nearest foe.
        var seat=c.Centre-dir*Math.Min(c.Spread+3,Math.Max(3,c.Line.Length()*.66f));
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,4.4f,main,light,true,roll+1.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.05f,.5f,roll+.55f,.45f);
        // The hull is built lying level with its bow along +X. A negative turn lifts the bow.
        var keel=On(s.Hub("Keel",new(0,0,.2f)),rise);
        keel.Hinge=SY;
        keel.Turn.AddRange([(0,-72),(.5f,-58),(roll*.58f,-52),(roll*.72f,-57),(roll-.24f,-55),(roll-.02f,6),(roll+.08f,0),(roll+.5f,4)]);
        Piece K(Piece p)=>On(p,keel);
        Vector3 H(float x,float y,float z)=>new(x,y,z+.2f);
        float HullBeam(float x)=>.95f*MathF.Sqrt(Math.Max(0,1-x/3.1f));
        K(s.Limb("Keel timber",H(-.2f,0,0),H(2.6f,0,.1f),.3f,soaked,Surface.Bark));
        K(s.Limb("Stem",H(2.6f,0,.1f),H(3.05f,0,.75f),.28f,timber,Surface.Bark));
        K(s.Limb("Stem head",H(3.05f,0,.75f),H(3.2f,0,1.5f),.24f,timber,Surface.Bark));
        K(s.Ovoid("Figurehead",H(3.3f,0,1.62f),new Vector3(1,0,.5f),.3f,.56f,Rgb(.6f,.5f,.3f),Surface.Runestone));
        K(s.Limb("Bowsprit",H(3.15f,0,1.4f),H(3.85f,0,1.7f),.13f,timber,Surface.Bark,kind:Shape.Cone));
        float[] stations=[.15f,.8f,1.45f,2.05f,2.55f];
        for(int i=0;i<stations.Length;i++){
            float x=stations[i],b=HullBeam(x);
            for(int side=-1;side<=1;side+=2){
                var bilge=H(x,side*b*.82f,.42f);
                var rail=H(x,side*b,1.02f);
                K(s.Limb($"Rib {i}/{side}",H(x,0,.02f),bilge,.15f,soaked,Surface.Bark));
                K(s.Limb($"Futtock {i}/{side}",bilge,rail,.13f,timber,Surface.Bark));
                if(i%2==0){
                    var post=K(s.Limb($"Rail post {i}/{side}",rail,rail+SZ*.28f,.1f,timber,Surface.Bark));
                    post.Lavish=i==2;
                }
            }
        }
        for(int side=-1;side<=1;side+=2)
            for(int k=0;k<3;k++){
                // One strake is stove in.
                if(side>0&&k==1)continue;
                float z=.3f+.3f*k,flare=.72f+.14f*k;
                var mid=H(1.5f,side*HullBeam(1.5f)*flare,z+.06f);
                K(s.Limb($"Strake {side}/{k}",H(.05f,side*HullBeam(.05f)*flare,z),mid,.2f,k%2==0?timber:soaked,Surface.Bark));
                K(s.Limb($"Bow strake {side}/{k}",mid,H(2.95f,side*.1f,z+.3f),.18f,k%2==0?timber:soaked,Surface.Bark));
            }
        for(int i=0;i<2;i++)
            K(s.Limb($"Deck beam {i}",H(.5f+i,-HullBeam(.5f+i)*.95f,1),H(.5f+i,HullBeam(.5f+i)*.95f,1),.14f,soaked,Surface.Bark));
        for(int i=0;i<4;i++){
            var shard=K(s.Limb($"Splinter {i}",H(0,(i-1.5f)*.4f,.3f+.15f*(i%2)),H(-.45f-.1f*(i%2),(i-1.5f)*.46f,.4f+.2f*(i%2)),.12f,timber,Surface.Bark,kind:Shape.Cone));
            shard.Lavish=i%2==1;
        }
        K(s.Limb("Mast",H(1.2f,0,.95f),H(1.02f,0,2.75f),.24f,timber,Surface.Bark));
        K(s.Limb("Mast break",H(1.02f,0,2.75f),H(.9f,.1f,3.1f),.2f,timber,Surface.Bark,kind:Shape.Cone)).Segments=6;
        K(s.Limb("Yard",H(1.06f,-1,2.3f),H(1.06f,1,2.38f),.12f,timber,Surface.Bark));
        var sail=K(s.Add("Torn sail",Shape.Rect,H(1.08f,0,1.62f),1.7f,1.35f,canvas,Surface.Silk,new(0,180,90)));
        sail.SwingDegrees=6;sail.Duration=roll;
        for(int i=0;i<2;i++){
            var shroud=K(s.Limb($"Shroud {i}",H(1.05f,0,2.6f),H(.3f+1.6f*i,(i*2-1)*.8f,1.02f),.04f,soaked,Surface.Bark));
            shroud.Segments=6;shroud.Lavish=i==1;
        }
        for(int i=0;i<10;i++){
            float x=.2f+.27f*i;
            int side=i%2*2-1;
            var shell=K(s.Limb($"Barnacle {i}",H(x,side*HullBeam(x)*.86f,.34f+.2f*(i%3)),H(x,side*(HullBeam(x)*.86f+.14f),.36f+.2f*(i%3)),.16f,barnacle,Surface.Ivory,kind:Shape.Cone));
            shell.Segments=7;shell.Lavish=i%3==0;
        }
        for(int i=0;i<4;i++){
            int side=i%2*2-1;
            float x=.5f+.6f*i;
            var frond=K(s.Add($"Weed {i}",Shape.Rect,H(x,side*HullBeam(x)*.9f,.5f),.5f,1,weed,Surface.Silk,new(0,0,90-20*side)));
            frond.SwingDegrees=14*side;frond.Duration=roll;frond.Lavish=i>1;
        }
        K(s.Light("Wreck light",H(3.2f,0,1.3f),1.1f,light,Surface.Spark,.8f));
        for(int i=0;i<3;i++){
            var pour=K(s.Streak($"Runoff {i}",H(.6f+.9f*i,(i-1)*.5f,.9f),H(.4f+.9f*i,(i-1)*.6f,-.6f),.5f,light,.6f));
            pour.StartAt=.3f;pour.FadeIn=.2f;pour.Lavish=i==1;
        }
        // The bow comes down and a cold surge runs out across the enemy.
        float span=(c.Spread*2+3)/size;
        Brief(s.Floor("Slam ring",new(2.4f,0,.12f),6,light,Surface.Wave,.9f),roll-.02f,.5f,.15f);
        Brief(s.Light("Crash",new(2.6f,0,.8f),5,Colors.White.Lerp(light,.4f),Surface.Starburst,.9f),roll-.03f,.32f,.3f);
        var surge=s.Add("Freezing surge",Shape.Rect,new(2.2f+span*.5f,0,.1f),span,c.Spread*1.9f/size,main.Lerp(Colors.White,.45f),Surface.Wake,new(90,0,0),.75f);
        Brief(surge,roll-.02f,.6f,.25f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var drop=s.Add($"Spray {i}",Shape.Sphere,default,.18f,.24f,light,Surface.Plasma,default,.85f);
            Arc(drop,new(2.5f,0,.5f),new(2.5f+1.9f*MathF.Cos(a),1.9f*MathF.Sin(a),.1f),1.3f+.3f*(i%3),8);
            Brief(drop,roll+.01f*i,.55f);drop.Lavish=i%2==1;
        }
        for(int i=-1;i<=1;i++){
            var plume=s.Streak($"Plume {i}",new(2.5f,i*.7f,.2f),new(2.9f,i*1.1f,2.8f),1.1f,light,.75f);
            Brief(plume,roll-.01f,.45f,.4f);plume.Lavish=i!=0;
        }
        var mist=s.Light("Sea mist",new(2.6f,0,1),4,Rgb(.8f,.9f,.95f),Surface.Smoke,.45f);
        Brief(mist,roll+.03f,1,.6f);mist.Travel=SX*1.5f+SZ*.6f;
        s.Lasts(roll+1.2f);
        int order=0;
        foreach(int m in c.Marks){
            var chill=c.Stage(hit+.03f+.03f*order,Places[m],Heading(dir));
            Brief(chill.Floor("Rime",new(0,0,.09f),3,Colors.White,Surface.Fracture,.95f),0,.9f);
            Brief(chill.Floor("Wash",new(0,0,.11f),3.4f,light,Surface.Wave,.85f),0,.45f,.2f);
            Brief(chill.Light("Shock of cold",new(0,0,1),2.4f,Colors.White.Lerp(light,.5f),Surface.Starburst,.9f),-.01f,.26f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.5f;
                var foot=new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0);
                var spike=chill.Limb($"Icicle {i}",foot,foot+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.8f+.2f*i),.32f,Rgb(.75f,.9f,1),Surface.Plasma,.7f,Shape.Cone);
                spike.Segments=6;Brief(spike,.02f*i,.75f,.2f);spike.Lavish=i==2;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+order;
                var bead=chill.Add($"Brine {i}",Shape.Sphere,default,.13f,.18f,light,Surface.Plasma,default,.85f);
                Arc(bead,new(-.4f,0,.8f),new(.9f*MathF.Cos(a)+.4f,.9f*MathF.Sin(a),.1f),.6f,6);
                Brief(bead,.02f*i,.45f);bead.Lavish=i>1;
            }
            chill.Lasts(.95f);
            order++;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,5);
        Quake(c,born+.08f,.07f,.4f);
        return hit-.2f;
    }

    // ── Trident surge · coral ────────────────────────────────────────────────
    // One coral: a trunk that forks, knobbed tips, and a second growth that spikes higher.
    static void K9Coral(Sculpt s,string id,Vector3 foot,float size,int seed,int forks,Color body,Color tips,Color glow,float at,float again,float sink)
    {
        var hub=s.Hub($"Coral {id}",foot);
        hub.Path.AddRange([foot-SZ*(2.2f*size),foot-SZ*(2.2f*size),foot,foot,foot-SZ*(3.4f*size)]);
        hub.PathAt.AddRange([0,at,at+.09f,sink,sink+.3f]);
        float lean=seed*2.4f;
        var fork=foot+new Vector3(MathF.Cos(lean),MathF.Sin(lean),0)*(.12f*size)+SZ*(.75f*size);
        var trunk=On(s.Limb($"Trunk {id}",foot-SZ*.2f,fork,.36f*size,body,Surface.Ivory),hub);
        trunk.Segments=8;
        On(s.Ovoid($"Knuckle {id}",fork,SZ,.34f*size,.34f*size,body,Surface.Ivory),hub);
        for(int k=0;k<forks;k++){
            float b=lean+k*MathF.Tau/forks+.4f;
            var away=new Vector3(MathF.Cos(b),MathF.Sin(b),0);
            var elbow=fork+away*(.5f*size)+SZ*((.55f+.12f*k)*size);
            var twig=elbow+away*(.22f*size)+SZ*(.34f*size);
            On(s.Limb($"Branch {id}/{k}",fork,elbow,.24f*size,body,Surface.Ivory),hub).Segments=8;
            On(s.Limb($"Finger {id}/{k}",elbow,twig,.17f*size,body,Surface.Ivory),hub).Segments=8;
            var knob=On(s.Ovoid($"Polyp {id}/{k}",twig,SZ,.2f*size,.2f*size,tips,Surface.Ivory),hub);
            knob.Lavish=k>0;
            var reach=elbow+away*(.2f*size)+SZ*((.95f+.2f*k)*size);
            var spur=On(s.Limb($"Spur {id}/{k}",elbow,reach,.15f*size,tips,Surface.Ivory,kind:Shape.Cone),hub);
            spur.Segments=8;spur.StartAt=again+.015f*k;spur.GrowFrom=.1f;spur.Duration=.1f;
            if(k>0)continue;
            var lit=On(s.Limb($"Spur light {id}",elbow,reach,.22f*size,glow,Surface.Plasma,.5f,Shape.Cone),hub);
            lit.Segments=8;lit.StartAt=again;lit.GrowFrom=.1f;lit.Duration=.1f;lit.Lavish=true;
        }
    }

    // Water wells up under the enemy as the myrmidon closes. Branching coral
    // bursts through the floor around every foe on the hit, and a second growth
    // spikes higher a moment later.
    float SculptReefMyrmidon(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rose=Rgb(.9f,.42f,.5f),flame=Rgb(.95f,.55f,.24f),pale=Rgb(.98f,.86f,.8f),violet=Rgb(.62f,.4f,.8f),sponge=Rgb(.88f,.76f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),burst=hit-born;
        c.Beats(formed:hit-.22f,act:hit-.1f,settle:hit+.28f,end:hit+1.25f);
        var dir=K9Dir(c);
        var s=c.Stage(born,c.Centre,Heading(dir));
        Ground(s,Vector3.Zero,c.Spread*1.7f,main,light,true,burst+1.2f);
        Brief(s.Floor("First surge",new(0,0,.12f),c.Spread*2.6f,light,Surface.Wave,.9f),burst,.5f,.12f);
        Brief(s.Floor("Second surge",new(0,0,.13f),c.Spread*2.9f,main,Surface.Wave,.85f),burst+.2f,.5f,.12f);
        var bed=s.Floor("Sea bed",new(0,0,.075f),c.Spread*2.2f,main,Surface.Fracture,.7f);
        bed.StartAt=burst;bed.FadeIn=.06f;
        s.Lasts(burst+1.2f);
        // The largest coral takes the most open ground near the middle of the line.
        var heart=c.Stage(born,K9Open(c.Centre,c.Spread*.7f,dir),Heading(dir));
        K9Coral(heart,"heart",Vector3.Zero,1.7f,7,3,flame,pale,main,burst,burst+.2f,burst+.82f);
        Brief(heart.Light("Reef light",new(0,0,1.6f),4,light,Surface.Starburst,.85f),burst-.02f,.3f,.3f);
        Brief(heart.Light("Second light",new(0,0,2.6f),3.4f,Colors.White.Lerp(light,.4f),Surface.Starburst,.9f),burst+.19f,.26f,.3f);
        heart.Lasts(burst+1.15f);
        int order=0;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2,.9f,1.5f);
            var reef=c.Stage(born,Places[m],Heading(dir),girth);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f+order;
                K9Coral(reef,$"{i}",new(.95f*MathF.Cos(a),.95f*MathF.Sin(a),0),.85f+.12f*i,i+order*3,2,i%2==0?rose:flame,pale,main,burst+.012f*i,burst+.2f,burst+.78f);
            }
            // A lace fan and a clutch of tube sponges fill the gaps.
            float f=order*1.3f+2.6f;
            var fan=K9Card(reef,"Sea fan",new(1.15f*MathF.Cos(f),1.15f*MathF.Sin(f),0),1.5f,1.5f,violet,Surface.Web,new(0,0,Mathf.RadToDeg(f)-90));
            fan.StartAt=burst+.03f;fan.Sizes.AddRange([(0,.1f),(.12f,1),(.75f,1),(.98f,.02f)]);fan.Lavish=order%2==1;
            for(int k=0;k<3;k++){
                float g=f+2.2f+.4f*k,h=.5f+.18f*k;
                var at=new Vector3((1.05f+.12f*k)*MathF.Cos(g),(1.05f+.12f*k)*MathF.Sin(g),0);
                var tube=reef.Limb($"Sponge {k}",at-SZ*.1f,at+SZ*h,.26f,sponge,Surface.Ivory);
                tube.StartAt=burst+.02f*k;tube.Sizes.AddRange([(0,.1f),(.1f,1),(.72f,1),(.95f,.05f)]);tube.Lavish=k==2;
                var pore=reef.Add($"Sponge mouth {k}",Shape.Disc,at+SZ*(h+.01f),.36f,.36f,Rgb(.2f,.14f,.05f),Surface.Stud,new(90,0,0));
                Brief(pore,burst+.1f+.02f*k,.6f);pore.Lavish=true;
            }
            Brief(reef.Light("Gore",new(0,0,1),2.4f,light,Surface.Starburst,.9f),burst-.01f,.24f,.3f);
            Brief(reef.Light("Second gore",new(0,0,1.5f),2.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),burst+.19f,.24f,.3f);
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var bubble=reef.Light($"Bubble {i}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.3f),.34f,Colors.White.Lerp(light,.5f),Surface.Spark,.9f);
                Brief(bubble,burst+.05f*i,.7f);bubble.Travel=SZ*(1.6f+.2f*(i%3));bubble.Lavish=i>2;
            }
            for(int i=0;i<2;i++){
                var silt=reef.Light($"Silt {i}",new(.6f*(i*2-1),.3f,.4f),2.2f,Rgb(.7f,.66f,.56f),Surface.Smoke,.4f);
                Brief(silt,burst+.03f+.2f*i,.7f,.5f);silt.Travel=SZ*.6f;silt.Lavish=i==1;
            }
            reef.Lasts(burst+1.15f);
            order++;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,34,true);
        // The second growth is the second hit, after the first, so it carries its own jolt.
        Quake(c,hit+.2f,.11f,.25f);
        return hit;
    }
}
