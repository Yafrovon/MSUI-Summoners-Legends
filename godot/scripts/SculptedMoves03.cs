using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The families' own moves for the Orc Raider (9), the Storm Harpy (10) and the
// Bone Guard (11). The raider's war camp is iron-bound timber, hide, chain and
// red paint. The harpy's roost is feathers, hollow bone, thorn twigs and eggs.
// The guard's graveyard is old bone, tomb stone, grave iron and funeral gilt.
public partial class Valley
{
    static Sculptor[] Moves03Table()=>[
        new("kind:9:0","fang daggers",(v,c)=>v.F9RaidersChop(c),.06f,CastMode.Close),
        new("kind:9:1:Rally","war-paint pot",(v,c)=>v.F9WarPaint(c),0),
        new("kind:9:1:Rip","hooked cleaver",(v,c)=>v.F9HookedAxe(c),.1f,CastMode.Close),
        new("kind:9:1:Roar","siege horn",(v,c)=>v.F9SiegeHorn(c),0),
        new("kind:9:2:Ambush","wolf-head ram",(v,c)=>v.F9WolfRush(c),.2f,CastMode.Close),
        new("kind:10:0","forked thorn twig",(v,c)=>v.F10ShockTalon(c),.05f),
        new("shelf:kind:10:1:Gust","feather twister",(v,c)=>v.F10FeatherGale(c),.08f),
        new("kind:10:1:Volley","quill harrow",(v,c)=>v.F10QuillStorm(c),.1f),
        new("shelf:kind:10:1:Drain","slag talon",(v,c)=>v.F10WindTheft(c),.08f),
        new("kind:10:2:Snare","thorn nest",(v,c)=>v.F10ThunderNest(c),.18f),
        new("shelf:kind:10:2:Prison","wing-bone flute",(v,c)=>v.F10SirenShriek(c),.16f),
        new("kind:11:0","spine flail",(v,c)=>v.F11Bonebreaker(c),.06f,CastMode.Close),
        new("kind:11:1:Guard","shoulder-blade plates",(v,c)=>v.F11BoneWard(c),0),
        new("kind:11:1:Mark","grave marker",(v,c)=>v.F11GraveThreat(c),.07f),
        new("kind:11:1:Bash","funerary urn",(v,c)=>v.F11SkullBash(c),.12f,CastMode.Close),
        new("kind:11:2:Execute","grave spade",(v,c)=>v.F11MarrowSplit(c),.22f,CastMode.Close),
        new("kind:11:2:Bastion","mausoleum",(v,c)=>v.F11BoneCitadel(c),.2f)];

    // The widest spread of the targets, flat and normalised. One target falls back to the cross of the cast line.
    Vector3 F10Along(Casting c)
    {
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f){along=c.Line.Cross(Vector3.Up);along.Y=0;}
        return along.LengthSquared()>.01f?along.Normalized():Vector3.Right;
    }

    // The feet of every unit on the caster's side.
    List<Vector3> F9Side(Casting c)=>Places.Where(unit=>(unit.Key<0)==c.Who.Enemy).Select(unit=>unit.Value).ToList();
    // A world point in the axes of a stage that stands at origin and heads along dir.
    static Vector3 F9Local(Vector3 world,Vector3 origin,Vector3 dir,float scale=1)
    {
        var rel=world-origin;
        return new Vector3(rel.Dot(dir),rel.X*dir.Z-rel.Z*dir.X,rel.Y)/scale;
    }
    // The ground for one of several small risers: a stain, cracks that stay and a break ring.
    static void F9Break(Sculpt s,Vector3 at,float diameter,Color main,Color light)
    {
        s.Floor("Stain",at+SZ*.04f,diameter*1.2f,Rgb(.03f,.02f,.03f),Surface.Veil,.75f).Blend=Blend.Alpha;
        var cracks=s.Floor("Cracks",at+SZ*.07f,diameter*1.4f,main,Surface.Fracture,.9f);
        cracks.FadeIn=.1f;cracks.GrowFrom=.4f;cracks.Duration=.25f;
        Brief(s.Floor("Break ring",at+SZ*.1f,diameter*1.5f,light,Surface.Wave,.8f),0,.5f,.2f);
    }

    // ── Orc Raider · Raider's Chop · fang daggers ────────────────────────────
    // Two curved iron daggers cross through the target in an X on the blow and
    // stick in the ground behind it.
    float F9RaidersChop(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.42f,.44f,.5f),paint=Rgb(.75f,.12f,.1f),bone=Rgb(.6f,.56f,.46f);
        float hit=c.Contact;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-.14f,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            for(int side=-1;side<=1;side+=2){
                var tip=new Vector3(.95f,side*.4f,.02f);
                // Up the blade from the point, leaning back toward the orc.
                var lean=new Vector3(-.5f,side*.22f,.84f);
                var hub=s.Hub($"Dagger {side}",tip);
                hub.Path.AddRange([new(-1.1f,-side*.85f,2),new(-.05f,-side*.05f,1.05f),tip,tip]);
                hub.PathAt.AddRange([0,.12f,.2f,.6f]);
                Piece D(Piece part)=>On(part,hub);
                var mid=tip+lean*.5f;
                D(s.Limb($"Fang {side}",mid,tip,.2f,iron,Surface.Bronze,kind:Shape.Cone)).Segments=6;
                D(s.Limb($"Belly {side}",tip+lean*.98f+new Vector3(.1f,0,0),mid,.22f,iron,Surface.Bronze)).Segments=6;
                D(s.Ovoid($"Guard {side}",tip+lean,lean,.36f,.14f,bone,Surface.Ivory));
                D(s.Limb($"Grip {side}",tip+lean,tip+lean*1.38f,.13f,paint,Surface.Plasma));
                D(s.Ovoid($"Pommel {side}",tip+lean*1.42f,SZ,.2f,.2f,bone,Surface.Ivory));
                D(s.Light($"Edge {side}",mid,.6f,light,Surface.Spark,.8f));
                Brief(s.Streak($"Slash {side}",new(-1.1f,-side*.85f,2),new(.6f,side*.3f,.4f),.7f,side<0?light:main,.95f),.08f,.26f,.4f);
                var dust=s.Light($"Dust {side}",tip+SZ*.2f,1.2f,Rgb(.5f,.45f,.42f),Surface.Smoke,.45f);
                Brief(dust,.2f,.45f,.5f);dust.Travel=SZ*.5f;dust.Lavish=side>0;
            }
            Brief(s.Floor("Cross",new(0,0,.09f),2.6f,main,Surface.Wave,.85f),.12f,.4f,.3f);
            Brief(s.Light("Bite",new(0,0,1.05f),2.2f,light,Surface.Starburst,.95f),.1f,.22f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var fleck=s.Add($"Fleck {i}",Shape.Sphere,default,.12f,.12f,paint,Surface.Plasma);
                Arc(fleck,new(0,0,1),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.5f,6);
                Brief(fleck,.12f+.01f*i,.34f);fleck.FadeOut=.06f;fleck.Lavish=i>0;
            }
            s.Lasts(.75f);
        }
        return hit;
    }

    // ── Orc Raider · War Paint · war-paint pot ───────────────────────────────
    // An iron pot of red paint thumps down on a hide mat. A carved wooden hand on
    // a lever dips in and flicks, and a red handprint lands on each ally.
    float F9WarPaint(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color paint=Rgb(.8f,.1f,.08f),iron=Rgb(.13f,.13f,.15f),hide=Rgb(.58f,.44f,.28f),wood=Rgb(.4f,.27f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),flick=hit-born-.12f,dip=flick-.3f;
        c.Beats(formed:born+.4f,act:hit-.2f,settle:hit+.1f,end:hit+1);
        var dir=c.Facing.Normalized();
        var seat=K9Open(c.Source+new Vector3(0,0,-2.2f)+dir*.6f,1.2f,new Vector3(0,0,-1));
        const float size=1.1f;
        var s=c.Stage(born,seat,Heading(dir),size);
        s.Floor("Shadow",new(0,0,.04f),3,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        s.Ovoid("Mat",new(0,0,.06f),SZ,2.4f,.12f,hide,Surface.Bark).FadeIn=.12f;
        var drop=s.Hub("Drop",default);
        drop.Path.AddRange([SZ*3.2f,Vector3.Zero,SZ*.12f,Vector3.Zero]);drop.PathAt.AddRange([0,.16f,.22f,.28f]);
        Piece P(Piece part)=>On(part,drop);
        P(s.Ovoid("Pot",new(0,0,.62f),SZ,1.3f,1,iron,Surface.Bronze));
        var rim=P(s.Add("Rim",Shape.Torus,new(0,0,1.02f),1.02f,1.02f,iron,Surface.Bronze));
        rim.Thickness=.14f;rim.Segments=20;
        var strap=P(s.Add("Strap",Shape.Torus,new(0,0,.62f),1.32f,1.32f,hide,Surface.Bark));
        strap.Thickness=.06f;strap.Segments=20;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            var out1=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            P(s.Limb($"Leg {i}",out1*.4f+SZ*.34f,out1*.56f,.2f,iron,Surface.Bronze,kind:Shape.Cone)).Segments=6;
            var run=P(s.Limb($"Drip {i}",out1*.6f+SZ*.98f,out1*.66f+SZ*(.5f+.1f*i),.07f,paint,Surface.Plasma));
            run.Lavish=i==2;
        }
        P(s.Add("Paint",Shape.Disc,new(0,0,1.04f),.86f,.86f,paint,Surface.Stud,new(90,0,0)));
        Brief(s.Light("Thump",new(0,0,.3f),2.2f,light,Surface.Starburst,.6f),.15f,.22f,.3f);
        Brief(s.Floor("Thump ring",new(0,0,.08f),3,hide,Surface.Wave,.7f),.16f,.4f,.3f);
        // The lever: a post, an arm that tips on it and a carved hand that hangs from the arm.
        Sprout(s.Limb("Post",new(-1,0,0),new(-1,0,1.7f),.2f,wood,Surface.Bark),.1f,.22f);
        Late(s.Ovoid("Fork",new(-1,0,1.7f),SY,.3f,.34f,iron,Surface.Bronze),.26f);
        var lever=s.Hub("Lever",new(-1,0,1.7f));
        lever.Hinge=SY;lever.Turn.AddRange([(0,-12),(dip-.14f,-12),(dip,30),(flick-.1f,30),(flick,-48),(flick+.25f,-12)]);
        Piece L(Piece part){On(part,lever);part.StartAt=.28f;part.FadeIn=.1f;return part;}
        L(s.Limb("Arm",new(-1.5f,0,1.55f),new(.2f,0,2.05f),.16f,wood,Surface.Bark));
        L(s.Ovoid("Counterweight",new(-1.55f,0,1.5f),SZ,.4f,.44f,iron,Surface.Bronze));
        L(s.Ovoid("Palm",new(.2f,0,1.86f),SZ,.36f,.3f,wood,Surface.Bark));
        for(int i=0;i<4;i++){
            float y=.1f*(i-1.5f);
            var end=new Vector3(.24f,y*1.4f,1.42f);
            L(s.Limb($"Finger {i}",new(.2f,y,1.76f),end,.09f,wood,Surface.Bark));
            L(s.Ovoid($"Wet tip {i}",end,SZ,.12f,.14f,paint,Surface.Plasma)).StartAt=dip;
        }
        Brief(s.Light("Flick",new(.1f,0,2.4f),1.8f,paint,Surface.Starburst,.8f),flick-.03f,.22f,.4f);
        s.Lasts(hit-born+.9f);

        // One gob of paint to each ally, thrown from the hand.
        var fly=c.Stage(born,Vector3.Zero);
        var from=W(seat+dir*(.1f*size)+Vector3.Up*(2.4f*size));
        int n=0;
        foreach(int m in c.Marks){
            float tall=Math.Min(1.3f,bodies.GetValueOrDefault(m,1.7f)*.7f);
            var chest=W(Places[m])+SZ*tall;
            float wait=flick+.01f*n,flight=hit-born-wait;
            var gob=fly.Add($"Paint {m}",Shape.Sphere,from,.3f,.3f,paint,Surface.Plasma);
            Arc(gob,from,chest,1.1f,8);Brief(gob,wait,flight);gob.FadeOut=0;
            var tail=fly.Light($"Paint light {m}",from,.8f,paint,Surface.Spark,.8f);
            tail.Path.AddRange(gob.Path);Brief(tail,wait,flight);tail.FadeOut=0;tail.Lavish=n%2==1;
            var mark=c.Stage(hit,Places[m]);
            var print=mark.Light("Handprint",new(0,0,tall),1.5f,paint,Surface.Pawprint,.95f);
            Brief(print,0,.8f,1.7f);print.FadeOut=.3f;
            Brief(mark.Floor("War ring",new(0,0,.08f),2.8f,main,Surface.Wave,.85f),0,.55f,.3f);
            Brief(mark.Light("Fury",new(0,0,tall),2.2f,light,Surface.Starburst,.7f),0,.3f,.4f);
            for(int i=0;i<2;i++){
                var rush=mark.Streak($"Rush {i}",new(.3f*(i*2-1),0,.2f),new(.3f*(i*2-1),0,2.2f),.4f,i==0?paint:light,.7f);
                Brief(rush,.05f+.05f*i,.4f,.5f);rush.Lavish=i==1;
            }
            mark.Lasts(.9f);
            n++;
        }
        fly.Lasts(hit-born+.1f);
        return born+dip;
    }

    // ── Orc Raider · Hooked Axe · hooked cleaver ─────────────────────────────
    // A hooked cleaver on a chain bites on the first blow, is yanked back out for
    // the second and leaves its hook snagged and dragging at the target's leg.
    float F9HookedAxe(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.42f,.44f,.5f),blood=Rgb(.7f,.08f,.08f),links=Rgb(.3f,.6f,.5f),wood=Rgb(.36f,.24f,.14f);
        float hit=c.Contact;
        const float bite=.28f,yank=.5f;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-bite,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.8f,Rgb(.04f,.01f,.01f),Surface.Veil,.65f).Blend=Blend.Alpha;
            var hub=s.Hub("Cleaver",new(0,0,1.1f));
            hub.Path.AddRange([new(-1.7f,0,2.5f),new(0,0,1.1f),new(0,0,1.1f),new(-1.5f,0,1)]);
            hub.PathAt.AddRange([0,bite,yank-.06f,yank+.08f]);
            hub.Hinge=SY;hub.Turn.AddRange([(0,-75),(bite,18),(yank-.06f,18),(yank+.08f,-25)]);
            Piece C(Piece part)=>On(part,hub);
            C(s.Limb("Haft",new(-1,0,1.25f),new(-.05f,0,1.12f),.13f,wood,Surface.Bark));
            var blade=C(s.Add("Blade",Shape.Rect,new(.22f,0,1),1,1.1f,iron,Surface.Cleaver));
            blade.MirrorX=true;
            var edge=C(s.Add("Wet edge",Shape.Rect,new(.3f,0,1),1.05f,1.2f,blood,Surface.Edge,default,.5f));
            edge.MirrorX=true;
            C(s.Limb("Hook",new(.5f,0,.72f),new(.16f,0,.48f),.16f,iron,Surface.Bronze,kind:Shape.Cone)).Segments=6;
            C(s.Ovoid("Collar",new(-.05f,0,1.12f),SX,.26f,.2f,iron,Surface.Bronze));
            for(int k=0;k<6;k++){
                var link=C(s.Add($"Link {k}",Shape.Torus,new(-1.12f-.24f*k,0,1.26f),.26f,.26f,links,Surface.Bronze,k%2==0?new(90,0,0):new(0,0,0)));
                link.Thickness=.3f;link.Segments=10;link.Lavish=k%2==1;
            }
            // The hook stays in the leg and the chain drags at it.
            var snag=s.Add("Snag",Shape.Torus,new(.05f,0,.42f),.5f,.5f,iron,Surface.Bronze,new(90,0,0));
            snag.Thickness=.2f;snag.Segments=12;Brief(snag,yank,.5f);snag.FadeOut=.1f;
            snag.Animate=(piece,time)=>piece.Node.Position+=SX*(-.12f*MathF.Abs(MathF.Sin(time*26)));
            for(int k=0;k<5;k++){
                float u=(k+.5f)/5;
                var drag=s.Add($"Drag link {k}",Shape.Torus,new Vector3(-.2f,0,.44f).Lerp(new(-1.5f,0,.95f),u),.24f,.24f,links,Surface.Bronze,k%2==0?new(90,0,0):new(0,0,0));
                drag.Thickness=.3f;drag.Segments=10;Brief(drag,yank+.02f,.48f);drag.FadeOut=.1f;drag.Lavish=k%2==1;
            }
            Brief(s.Streak("Chop",new(-.9f,.1f,2.1f),new(.5f,-.05f,.5f),.7f,light,.95f),bite-.07f,.26f,.4f);
            Brief(s.Streak("Rip",new(.5f,0,.9f),new(-1.3f,0,.9f),.6f,main,.9f),yank-.03f,.26f,.4f);
            Brief(s.Floor("Gouge",new(0,0,.09f),2.6f,main,Surface.Fracture,.9f),bite,.85f);
            Brief(s.Floor("Drag ring",new(0,0,.12f),3,light,Surface.Wave,.8f),yank,.4f,.3f).Lavish=true;
            Brief(s.Light("Bite",new(0,0,1.1f),2.4f,light,Surface.Starburst,.95f),bite-.02f,.22f,.3f);
            Brief(s.Light("Tear",new(-.2f,0,1),2.2f,light,Surface.Starburst,.9f),yank-.02f,.22f,.3f);
            for(int i=0;i<4;i++){
                float a=i*1.7f+.3f;
                var fleck=s.Add($"Fleck {i}",Shape.Sphere,default,.12f,.12f,blood,Surface.Plasma);
                Arc(fleck,new(0,0,1),new(-.4f+.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.6f,6);
                Brief(fleck,(i<2?bite:yank)+.01f*i,.36f);fleck.FadeOut=.06f;fleck.Lavish=i%2==1;
            }
            s.Lasts(1.05f);
        }
        Quake(c,hit+yank-bite,.05f,.15f);
        return hit;
    }

    // ── Orc Raider · Siege Horn · siege horn ─────────────────────────────────
    // Wind only. A curled horn of jade-green brass on a straw-lashed carriage rolls
    // up beside the party, tips its mouth up and sounds three rings of wind.
    float F9SiegeHorn(Casting c)
    {
        c.Tone=null;
        Color brass=Rgb(.36f,.62f,.5f),deep=Rgb(.2f,.42f,.36f),timber=Rgb(.56f,.46f,.25f),straw=Rgb(.8f,.7f,.35f),leaf=Rgb(.3f,.7f,.25f),wind=Rgb(.8f,1,.75f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1);
        const float tip=.36f;
        float third=hit-born,first=third-.36f,second=third-.18f;
        c.Beats(formed:born+.55f,act:born+first,settle:hit+.1f,end:hit+1);
        var toward=c.Facing.Normalized();
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.8f)-toward*.6f,1.2f,new Vector3(0,0,-1));
        var face=c.Centre-seat;face.Y=0;
        face=face.LengthSquared()>.1f?face.Normalized():toward;
        var s=c.Stage(born,seat,Heading(face),1.05f);
        s.Floor("Ruts",new(-.8f,0,.04f),4.2f,Rgb(.04f,.04f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
        var roll=s.Hub("Roll",default);
        roll.Path.AddRange([new(-3.2f,0,0),Vector3.Zero]);roll.PathAt.AddRange([0,.34f]);
        Piece R(Piece part)=>On(part,roll);
        R(s.Limb("Axle",new(0,-.95f,.6f),new(0,.95f,.6f),.16f,timber,Surface.Bark));
        R(s.Limb("Tow bar",new(-1,0,.66f),new(-1.9f,0,.2f),.14f,timber,Surface.Bark));
        R(s.Limb("Pin",new(.3f,-.62f,1.5f),new(.3f,.62f,1.5f),.12f,deep,Surface.Bronze));
        for(int side=-1;side<=1;side+=2){
            var wheel=R(s.Add($"Wheel {side}",Shape.Torus,new(0,side*.95f,.6f),1.2f,1.2f,timber,Surface.Bark,new(90,0,0)));
            wheel.Thickness=.14f;wheel.Segments=20;
            R(s.Limb($"Spoke a {side}",new(-.52f,side*.95f,.6f),new(.52f,side*.95f,.6f),.08f,straw,Surface.Bark));
            R(s.Limb($"Spoke b {side}",new(0,side*.95f,.08f),new(0,side*.95f,1.12f),.08f,straw,Surface.Bark)).Lavish=true;
            R(s.Limb($"Beam {side}",new(-1,side*.55f,.66f),new(.9f,side*.55f,.8f),.2f,timber,Surface.Bark));
            R(s.Limb($"Upright {side}",new(.3f,side*.55f,.7f),new(.3f,side*.55f,1.58f),.2f,timber,Surface.Bark));
            var lash=R(s.Add($"Lashing {side}",Shape.Torus,new(.3f,side*.55f,1.2f),.3f,.3f,straw,Surface.Bark));
            lash.Thickness=.32f;lash.Segments=10;
            var dust=s.Light($"Wheel dust {side}",new(-1.6f,side*.95f,.3f),1.5f,Rgb(.55f,.52f,.4f),Surface.Smoke,.4f);
            Brief(dust,.08f,.5f,.5f);dust.Travel=SZ*.5f;dust.Lavish=side>0;
        }
        // The horn rides a pivot and tips its mouth to the sky. It kicks on every blast.
        var pivot=new Vector3(.3f,0,1.5f);
        var tilt=R(s.Hub("Tilt",pivot));
        tilt.Hinge=SY;
        tilt.Turn.AddRange([(0,0),(tip,0),(tip+.16f,-28),(first,-28),(first+.05f,-34),(first+.14f,-28),
            (second,-28),(second+.05f,-34),(second+.14f,-28),(third,-28),(third+.05f,-34),(third+.14f,-28)]);
        Piece T(Piece part)=>On(part,tilt);
        Vector3[] bend=[new(1.9f,0,1.75f),new(1.1f,0,1.55f),new(.3f,0,1.5f),new(-.45f,0,1.75f),new(-.8f,0,2.3f),new(-.5f,0,2.8f),new(-.05f,0,2.7f)];
        float[] wide=[1.3f,.95f,.76f,.6f,.46f,.34f,.24f];
        for(int j=1;j<bend.Length;j++){
            T(s.Limb($"Horn {j}",bend[j],bend[j-1],(wide[j-1]+wide[j])*.45f,brass,Surface.Bronze));
            T(s.Ovoid($"Curl {j}",bend[j],SY,wide[j],wide[j],brass,Surface.Bronze));
            var ringed=T(s.Add($"Band {j}",Shape.Torus,bend[j],wide[j]*1.08f,wide[j]*1.08f,deep,Surface.Bronze,Aim(bend[j-1]-bend[j])));
            ringed.Thickness=.12f;ringed.Segments=16;ringed.Lavish=j%2==0;
        }
        var throat=(bend[0]-bend[1]).Normalized();
        T(s.Limb("Bell",bend[0]+throat*.25f,bend[1],1.7f,brass,Surface.Bronze,kind:Shape.Cone)).Segments=20;
        var lip=T(s.Add("Lip",Shape.Torus,bend[0]+throat*.25f,1.7f,1.7f,deep,Surface.Bronze,Aim(throat)));
        lip.Thickness=.07f;lip.Segments=24;
        T(s.Limb("Mouthpiece",bend[6],bend[6]+new Vector3(.3f,0,-.08f),.2f,straw,Surface.Bronze,kind:Shape.Cone));
        for(int i=0;i<2;i++){
            var pennant=T(K9Card(s,$"Pennant {i}",bend[1+i]+new Vector3(0,(i*2-1)*.44f,-.1f),.36f,.9f,leaf,Surface.Feather,new(180,0,20*(i*2-1))));
            pennant.Lavish=i==1;
        }
        var mouth=pivot+(bend[0]+throat*.3f-pivot).Rotated(SY,Mathf.DegToRad(-28));
        var travel=new Vector3(1,0,.1f);
        float[] blasts=[first,second,third];
        for(int i=0;i<3;i++){
            var ring=s.Add($"Blast {i}",Shape.Torus,mouth,1.5f,1.5f,i==1?leaf:wind,Surface.Plain,Aim(travel),.55f);
            ring.Thickness=.06f;ring.Segments=28;
            Brief(ring,blasts[i],.6f,.5f);ring.GrowTo=3.2f;ring.Travel=travel*(4.4f+.5f*i);
            Brief(s.Light($"Note {i}",mouth,2.6f,wind,Surface.Starburst,.8f),blasts[i],.25f,.4f);
        }
        s.Lasts(third+.9f);
        foreach(int m in c.Marks){
            var gust=c.Stage(hit-.05f,Places[m],Heading(face));
            Brief(gust.Floor("Wind ring",new(0,0,.08f),2.8f,leaf,Surface.Wave,.8f),0,.6f,.3f);
            Brief(gust.Light("Haste",new(0,0,1.1f),2.2f,wind,Surface.Starburst,.6f),.02f,.3f,.4f);
            for(int i=0;i<3;i++){
                var draught=gust.Streak($"Draught {i}",new(-1.1f,(i-1)*.4f,.5f+.4f*i),new(.9f,(i-1)*.4f,.6f+.4f*i),.3f,i==1?leaf:wind,.8f);
                Brief(draught,.04f*i,.4f,.5f);draught.Lavish=i==2;
            }
            gust.Lasts(.8f);
        }
        return born+first;
    }

    // ── Orc Raider · Wolf Rush · wolf-head ram ───────────────────────────────
    // A timber frame rises behind the target with a ram slung on chains. Its first
    // swing knocks the guard plate off, the orc's blow lands and the ram swings
    // back through for the second.
    float F9WolfRush(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.4f,.42f,.48f),dark=Rgb(.2f,.2f,.24f),timber=Rgb(.4f,.26f,.14f),paint=Rgb(.78f,.12f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),blow=hit-born;
        float first=blow-.12f,second=blow+.24f;
        const float shown=.3f;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var seat=new Vector3(1.4f,0,0);
            Ground(s,seat,3.2f,main,light,false,second+.9f);
            var rise=K9Rise(s,"Rise",seat,3.6f,.02f,.3f,second+.45f,.35f);
            Piece R(Piece part)=>On(part,rise);
            for(int side=-1;side<=1;side+=2){
                var apex=new Vector3(1.4f,side*1.35f,3.3f);
                R(s.Limb($"Leg a {side}",new(.35f,side*1.5f,0),apex,.26f,timber,Surface.Bark));
                R(s.Limb($"Leg b {side}",new(2.45f,side*1.5f,0),apex,.26f,timber,Surface.Bark));
                R(s.Ovoid($"Lashing {side}",apex,SZ,.42f,.42f,paint,Surface.Plasma));
                R(s.Limb($"Brace {side}",new(.8f,side*1.44f,1.4f),new(2,side*1.44f,1.4f),.14f,timber,Surface.Bark)).Lavish=true;
            }
            R(s.Limb("Ridge",new(1.4f,-1.5f,3.3f),new(1.4f,1.5f,3.3f),.24f,timber,Surface.Bark));
            // The ram hangs under the ridge. A positive turn carries it at the target.
            var swing=R(s.Hub("Swing",new(1.4f,0,3.3f)));
            swing.Hinge=SY;
            swing.Turn.AddRange([(0,-52),(first-.14f,-52),(first,26),(first+.16f,-30),(second,26),(second+.18f,-18),(second+.36f,8),(second+.5f,0)]);
            Piece S(Piece part){On(part,swing);part.StartAt=.3f;part.FadeIn=.1f;return part;}
            S(s.Limb("Log",new(2.4f,0,1.2f),new(.7f,0,1.2f),.56f,timber,Surface.Bark));
            for(int i=0;i<3;i++){
                var hoop=S(s.Add($"Hoop {i}",Shape.Torus,new(1+.6f*i,0,1.2f),.62f,.62f,i==1?paint:dark,Surface.Bronze,Aim(SX)));
                hoop.Thickness=.14f;hoop.Segments=14;
            }
            S(s.Ovoid("Skull",new(.5f,0,1.24f),SX,.74f,.8f,iron,Surface.Bronze));
            S(s.Limb("Snout",new(.3f,0,1.2f),new(-.3f,0,1.08f),.46f,iron,Surface.Bronze,kind:Shape.Cone)).Segments=8;
            for(int side=-1;side<=1;side+=2){
                S(s.Limb($"Ear {side}",new(.62f,side*.2f,1.5f),new(.8f,side*.3f,1.9f),.2f,dark,Surface.Bronze,kind:Shape.Cone)).Segments=6;
                S(s.Light($"Eye {side}",new(.3f,side*.24f,1.42f),.4f,paint,Surface.Spark,1));
                S(s.Limb($"Fang {side}",new(.02f,side*.12f,1.02f),new(-.02f,side*.12f,.78f),.1f,Bone,Surface.Ivory,kind:Shape.Cone)).Segments=6;
                S(s.Limb($"Chain {side}",new(1.4f,0,3.3f),new(1.48f+side*.52f,0,1.48f),.08f,dark,Surface.Bronze));
            }
            // The guard plate stands behind the target until the first swing sends it spinning.
            var from=new Vector3(.42f,0,1.15f);
            var away=new Vector3(-.7f,1.9f,.1f);
            var plate=s.Ovoid("Guard plate",from,SX,.95f,.14f,iron,Surface.Bronze);
            plate.StartAt=shown;plate.FadeIn=.12f;
            plate.Path.Add(from);plate.PathAt.Add(0);
            for(int k=0;k<=8;k++){
                float u=k/8f;
                plate.Path.Add(from.Lerp(away,u)+SZ*(4*u*(1-u)*1.1f));plate.PathAt.Add(first-shown+.45f*u);
            }
            plate.Duration=first-shown+.5f;plate.EndAtDuration=true;plate.FadeOut=.1f;
            plate.Animate=(piece,time)=>{if(time>first-shown)piece.Node.Basis=piece.Node.Basis*new Basis(SY,(time-(first-shown))*14);};
            Brief(s.Light("Knock",new(.3f,0,1.2f),2.6f,light,Surface.Starburst,.9f),first-.02f,.24f,.3f);
            Brief(s.Light("Blow",new(-.2f,0,1.1f),2.4f,light,Surface.Starburst,.95f),blow-.02f,.24f,.3f);
            Brief(s.Light("Ram",new(.3f,0,1.2f),3.2f,light,Surface.Starburst,1),second-.02f,.28f,.3f);
            Brief(s.Floor("Gouge",new(0,0,.09f),3,light,Surface.Fracture,.9f),blow,.9f);
            Brief(s.Floor("Shock",new(0,0,.12f),4.4f,main,Surface.Wave,.9f),second,.5f,.15f);
            Brief(s.Streak("Charge",new(1.9f,0,1.2f),new(-.9f,0,1.1f),.9f,main,.8f),second-.08f,.3f,.4f);
            for(int i=0;i<4;i++){
                float a=i*1.6f+.5f;
                var chip=s.Limb($"Splinter {i}",default,new(.3f,0,.1f),.08f,timber,Surface.Bark);
                Arc(chip,new(.2f,0,1.1f),new(.2f+1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.1f),.8f,6);
                Brief(chip,second+.01f*i,.4f);chip.FadeOut=.06f;chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            s.Lasts(second+.85f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        Quake(c,born+.03f,.06f,.3f);Quake(c,hit+.24f,.1f,.25f);
        return hit;
    }

    // ── Storm Harpy · Shock Talon · forked thorn twig ────────────────────────
    // A forked twig crackling between its tines is thrown like a dart, sticks in
    // the target and discharges.
    float F10ShockTalon(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color thorn=Rgb(.36f,.24f,.14f),spark=Rgb(1,.82f,.3f),storm=Rgb(.3f,.45f,.85f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),land=hit-born,fly=land-.1f;
        c.Beats(formed:born+.08f,act:born+.1f,settle:hit+.06f,end:hit+.5f);
        var s=c.Stage(born,Vector3.Zero);
        var from=W(c.Source+K9Dir(c)*.5f+Vector3.Up*1.35f);
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var to=floor+SZ*Math.Min(1.2f,bodies.GetValueOrDefault(m,1.7f)*.6f);
            // The carrier points along the throw, so its riders are built along its own Z.
            var hub=s.Hub($"Twig {m}",from);
            hub.Facing=Facing.Custom;hub.Euler=Aim(to-from);
            Arc(hub,from,to,.35f,8);
            for(int k=0;k<=8;k++)hub.PathAt.Add(.1f+fly*k/8f);
            hub.GrowFrom=.2f;hub.Duration=.1f;
            Piece T(Piece part)=>On(part,hub);
            T(s.Limb("Stem",from-SZ*.45f,from+SZ*.1f,.1f,thorn,Surface.Bark)).Segments=6;
            for(int side=-1;side<=1;side+=2){
                T(s.Limb($"Tine {side}",from+SZ*.05f,from+SZ*.58f+SX*(side*.2f),.09f,thorn,Surface.Bark,kind:Shape.Cone)).Segments=6;
                T(s.Limb($"Thorn {side}",from-SZ*.2f,from-SZ*.12f+SX*(side*.16f),.06f,thorn,Surface.Bark,kind:Shape.Cone)).Lavish=side>0;
            }
            var crackle=T(s.Light("Crackle",from+SZ*.42f,.6f,spark,Surface.Spark,.95f));
            crackle.FlashEvery=.07f;crackle.FlashOn=.045f;
            var gap=T(s.Streak("Gap",from+SZ*.5f-SX*.2f,from+SZ*.5f+SX*.2f,.2f,storm,.9f));
            gap.FlashEvery=.09f;gap.FlashOn=.05f;gap.JitterDegrees=20;
            T(s.Light("Wake",from-SZ*.5f,.7f,storm,Surface.Spark,.6f));
            Brief(s.Light("Discharge",to,2.4f,spark,Surface.Starburst,1),land-.02f,.26f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var bolt=s.Streak($"Bolt {i}",to,to+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.4f*(i%2)-.2f),.3f,i%2==0?storm:spark,.95f);
                Brief(bolt,land+.02f*i,.2f,.5f);bolt.FlashEvery=.06f;bolt.FlashOn=.04f;bolt.JitterDegrees=18;bolt.Lavish=i>1;
            }
            Brief(s.Floor("Static ring",floor+SZ*.08f,2.4f,main,Surface.Wave,.8f),land,.4f,.3f);
        }
        s.Lasts(land+.3f);
        var fx=Sparks(c,c.Centre+Up,hit);
        Flash(fx,c.Pal,Vector3.Zero,0,.3f,3);
        return born+.1f;
    }

    // ── Storm Harpy · Feather Gale · feather twister ─────────────────────────
    // A leaning funnel of rings studded with feathers and twigs touches down at one
    // end of the enemy line, walks along it tugging a wisp from each foe and unravels.
    float F10FeatherGale(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color teal=Rgb(.2f,.75f,.72f),tawny=Rgb(.62f,.44f,.22f),shade=Rgb(.3f,.2f,.5f),brown=Rgb(.34f,.23f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),mid=hit-born;
        const float walk=.7f,lean=.22f;
        float begin=mid-walk*.5f,done=begin+walk;
        c.Beats(formed:born+.32f,act:born+begin,settle:hit+walk*.5f,end:hit+.95f);
        var along=F10Along(c);
        float half=c.Marks.Max(x=>MathF.Abs((Places[x]-c.Centre).Dot(along)))+1.3f;
        var s=c.Stage(born,c.Centre,Heading(along));
        var funnel=s.Hub("Funnel",new(-half,0,0));
        funnel.Path.AddRange([new(-half,0,3.2f),new(-half,0,0),new(-half,0,0),new(half,0,0),new(half,0,.6f)]);
        funnel.PathAt.AddRange([0,.28f,begin,done,done+.3f]);
        Piece F(Piece part)=>On(part,funnel);
        F(s.Floor("Shadow",new(-half,0,.05f),2.6f,Rgb(.05f,.03f,.09f),Surface.Veil,.6f)).Blend=Blend.Alpha;
        F(s.Floor("Scour",new(-half,0,.07f),2.8f,teal,Surface.Accretion,.7f)).SpinDegreesPerSecond=-320;
        for(int i=0;i<7;i++){
            float z=.25f+.5f*i,wide=.7f+.36f*i,phase=i*.9f,sway=.1f+.03f*i,start=.04f*i;
            var ring=F(s.Add($"Ring {i}",Shape.Torus,new(-half+lean*z,0,z),wide,wide,i%2==0?teal:shade,Surface.Plain,default,i%2==0?.6f:.45f));
            ring.Thickness=.08f;ring.Segments=24;ring.StartAt=start;ring.FadeIn=.15f;
            ring.Animate=(piece,time)=>piece.Node.Position+=new Vector3(sway*MathF.Cos(time*9+phase),sway*MathF.Sin(time*9+phase),0);
            // It unravels: every ring widens as it fades.
            ring.Sizes.AddRange([(0,1),(done-start,1),(done-start+.3f,1.7f)]);
            ring.Duration=done+.32f-start;ring.EndAtDuration=true;ring.FadeOut=.25f;
        }
        for(int i=0;i<3;i++){
            float z=.6f+i;
            var murk=F(s.Light($"Murk {i}",new(-half+lean*z,0,z),1.3f+.5f*i,shade,Surface.Smoke,.35f));
            murk.Duration=done+.3f;murk.EndAtDuration=true;murk.FadeOut=.25f;murk.Lavish=i==1;
        }
        for(int i=0;i<10;i++){
            float z=.4f+.3f*i,r=.42f+.17f*i,a0=i*2.4f,rate=11-.5f*i,start=.1f+.03f*i;
            var feather=F(K9Card(s,$"Feather {i}",new(-half,0,z),.3f,.75f,tawny,Surface.Feather,new(60,i*37,i*70)));
            feather.StartAt=start;feather.Lavish=i%3==2;
            feather.Animate=(piece,time)=>piece.Node.Position=new Vector3(lean*z+r*MathF.Cos(a0+rate*time),r*MathF.Sin(a0+rate*time),z);
            feather.Duration=done+.3f-start;feather.EndAtDuration=true;feather.FadeOut=.2f;
        }
        for(int i=0;i<4;i++){
            float z=.7f+.6f*i,r=.5f+.3f*i,a0=i*1.9f+1,rate=9-.6f*i,start=.14f+.04f*i;
            var stick=F(s.Limb($"Stick {i}",new(-half,0,z),new(-half+.34f,.2f,z+.1f),.07f,brown,Surface.Bark));
            stick.Segments=6;stick.StartAt=start;stick.Lavish=i%2==1;
            stick.Animate=(piece,time)=>piece.Node.Position=new Vector3(lean*z+r*MathF.Cos(a0+rate*time),r*MathF.Sin(a0+rate*time),z);
            stick.Duration=done+.3f-start;stick.EndAtDuration=true;stick.FadeOut=.1f;
        }
        Brief(s.Floor("Touchdown",new(-half,0,.08f),3,light,Surface.Wave,.8f),.26f,.45f,.3f);
        s.Lasts(done+.35f);
        foreach(int m in c.Marks){
            float pass=begin+walk*((Places[m]-c.Centre).Dot(along)+half)/(2*half);
            float tall=Math.Min(1.2f,bodies.GetValueOrDefault(m,1.7f)*.6f);
            var tug=c.Stage(born+pass,Places[m],Heading(along));
            var wisp=tug.Light("Wisp",new(0,0,tall),1.1f,light,Surface.Spark,.95f);
            Brief(wisp,0,.42f,.8f);wisp.Travel=new Vector3(.5f,0,2.2f);
            Brief(tug.Streak("Tug",new(0,0,tall),new(.4f,0,tall+1.8f),.5f,teal,.85f),.02f,.32f,.5f);
            Brief(tug.Floor("Lift",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),0,.45f,.3f);
            for(int i=0;i<2;i++){
                var loose=K9Card(tug,$"Loose feather {i}",new(.3f*(i*2-1),.2f,.6f+.5f*i),.26f,.6f,tawny,Surface.Feather,new(50,30+i*80,i*120));
                Brief(loose,.03f*i,.5f);loose.Travel=new Vector3(.6f,.3f*(i*2-1),1.4f);loose.SwingDegrees=240;loose.Lavish=true;
            }
            tug.Lasts(.6f);
        }
        return born+begin-.1f;
    }

    // ── Storm Harpy · Quill Storm · quill harrow ─────────────────────────────
    // A row of giant quills hangs point-down from a twig bar, one over each foe.
    // It drops, lifts clear and drops again.
    float F10QuillStorm(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.34f,.42f,.6f),cream=Rgb(.6f,.56f,.44f),gold=Rgb(1,.78f,.25f),brown=Rgb(.34f,.23f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),d1=hit-born,d2=d1+.3f;
        c.Beats(formed:born+.36f,act:hit-.1f,settle:hit+.32f,end:hit+.95f);
        var s=c.Stage(born,Vector3.Zero);
        // The quills are short and stout so the bar they hang from stays under the top edge: it rides one quill
        // length above the points, about 2.8 over an enemy's feet.
        const float quill=1.2f;
        float high=c.Who.Enemy?2f:1.25f;
        // Height of the quill points above the floor at each beat of the two drops.
        float[] lift=[high,high,.2f,1.15f,1.15f,.2f,.2f,high+.2f];
        float[] beat=[0,d1-.1f,d1,d1+.12f,d2-.08f,d2,d2+.25f,d2+.5f];
        var ends=c.Marks.SelectMany(a=>c.Marks.Select(b=>(A:W(Places[a]),B:W(Places[b])))).MaxBy(pair=>(pair.B-pair.A).LengthSquared());
        // Straight over a foe the quills hung behind its name plate and could not be seen. The whole rig stands a
        // step toward the camera, in front of the line, where it shows against the grass under the plates.
        var front=c.Who.Enemy?Vector3.Zero:new Vector3(0,-.8f,0);
        Vector3 a0=ends.A+front,b0=ends.B+front;
        if((b0-a0).LengthSquared()<.5f){
            var across=W(c.Line.Cross(Vector3.Up).Normalized());
            a0-=across*.9f;b0+=across*.9f;
        }
        var reach=(b0-a0).Normalized()*.5f;
        var centre=(a0+b0)*.5f;
        var bar=s.Hub("Bar",centre);
        for(int k=0;k<lift.Length;k++){bar.Path.Add(centre+SZ*lift[k]);bar.PathAt.Add(beat[k]);}
        var beam=On(s.Limb("Twig bar",a0-reach+SZ*quill,b0+reach+SZ*quill,.28f,brown,Surface.Bark),bar);
        beam.FadeIn=.15f;beam.Segments=8;
        for(int i=0;i<2;i++){
            // Short stubs of cord: long ones read as hairlines running off the top edge.
            var cord=On(s.Streak($"Cord {i}",(i==0?a0:b0)+SZ*(quill+.05f),(i==0?a0:b0)+SZ*(quill+.45f),.16f,cream,.5f),bar);
            cord.Lavish=i==1;
        }
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m])+front;
            var hub=s.Hub($"Quill {m}",foot);
            for(int k=0;k<lift.Length;k++){hub.Path.Add(foot+SZ*lift[k]);hub.PathAt.Add(beat[k]);}
            float start=.04f*n;
            Piece Q(Piece part){On(part,hub);part.StartAt=start;part.FadeIn=.12f;return part;}
            Q(s.Limb($"Nib {m}",foot+SZ*.55f,foot,.42f,gold,Surface.Bronze,kind:Shape.Cone)).Segments=8;
            Q(s.Limb($"Shaft {m}",foot+SZ*.5f,foot+SZ*quill,.24f,cream,Surface.Ivory)).Segments=8;
            Q(K9Card(s,$"Vane {m}",foot+SZ*.3f,.8f,1f,slate,Surface.Feather,default));
            Q(K9Card(s,$"Cross vane {m}",foot+SZ*.3f,.8f,1f,slate,Surface.Feather,new(0,0,90))).Lavish=true;
            Q(s.Ovoid($"Binding {m}",foot+SZ*quill,SZ,.42f,.36f,brown,Surface.Bark));
            Q(s.Light($"Glint {m}",foot+SZ*.05f,.5f,gold,Surface.Spark,.8f));
            Brief(s.Light($"Stab {m}",foot+SZ*.6f,2.2f,light,Surface.Starburst,.9f),d1-.02f,.22f,.3f);
            Brief(s.Light($"Stab again {m}",foot+SZ*.6f,2.4f,light,Surface.Starburst,.95f),d2-.02f,.22f,.3f);
            Brief(s.Floor($"Hole {m}",foot+SZ*.08f,2,main,Surface.Fracture,.9f),d1,.9f);
            Brief(s.Floor($"Ring {m}",foot+SZ*.1f,2.8f,light,Surface.Wave,.8f),d2,.4f,.3f).Lavish=true;
            for(int i=0;i<2;i++){
                var down=K9Card(s,$"Down {m}/{i}",foot+new Vector3(.3f*(i*2-1),.2f,.9f),.22f,.5f,cream,Surface.Feather,new(40,i*90,60));
                Brief(down,(i==0?d1:d2)+.02f,.6f);down.Travel=new Vector3(.4f*(i*2-1),.3f,-.6f);down.SwingDegrees=200;down.Lavish=true;
            }
            n++;
        }
        s.Lasts(d2+.55f);
        Quake(c,hit+.3f,.05f,.15f);
        return born+d1-.2f;
    }

    // ── Storm Harpy · Wind Theft · slag talon ────────────────────────────────
    // Fire only. A great hooked bird's foot of black slag reaches down over the
    // target, closes white-hot claws on a spinning ring of embers, tears it free
    // and carries it back to the harpy.
    float F10WindTheft(Casting c)
    {
        c.Tone=null;
        Color slag=Rgb(.1f,.08f,.08f),crust=Rgb(.22f,.12f,.1f),ember=Rgb(1,.25f,.08f),hot=Rgb(1,.92f,.7f),glow=Rgb(1,.5f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),grab=hit-born;
        const float lit=.12f;
        c.Beats(formed:born+.42f,act:hit-.1f,settle:hit+.2f,end:hit+.95f);
        float reach=Math.Max(1.5f,c.Line.Length())-.4f;
        foreach(int m in c.Marks){
            float top=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)+.55f,2.1f,3.1f),waist=top-.95f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Soot",new(0,0,.05f),2.8f,Rgb(.05f,.02f,.01f),Surface.Veil,.7f).Blend=Blend.Alpha;
            var foot=s.Hub("Reach",new(0,0,top));
            foot.Path.AddRange([new(0,0,top+3.4f),new(0,0,top),new(0,0,top),new(0,0,top+.8f),new(-reach,0,2.3f),new(-reach,0,5.6f)]);
            foot.PathAt.AddRange([0,.32f,grab+.04f,grab+.2f,grab+.6f,grab+.88f]);
            Piece F(Piece part)=>On(part,foot);
            F(s.Limb("Shank",new(0,0,top+.15f),new(0,0,top+2.6f),.5f,slag,Surface.Runestone));
            F(s.Ovoid("Ankle",new(0,0,top),SZ,.72f,.6f,crust,Surface.Runestone));
            for(int i=0;i<3;i++){
                var scale=F(s.Add($"Scale {i}",Shape.Torus,new(0,0,top+.6f+.6f*i),.56f,.56f,crust,Surface.Runestone));
                scale.Thickness=.16f;scale.Segments=12;scale.Lavish=i==1;
            }
            var smoke=F(s.Light("Slag smoke",new(0,0,top+1.4f),2.2f,Rgb(.12f,.1f,.1f),Surface.Smoke,.5f));
            smoke.Blend=Blend.Alpha;smoke.Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var root=new Vector3(0,0,top)+radial*.22f;
                // A positive turn about the tangent curls a hanging toe inward.
                var knuckle=F(s.Hub($"Knuckle {i}",root));
                knuckle.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                knuckle.Turn.AddRange([(0,-18),(grab-.1f,-18),(grab,26),(grab+.9f,26)]);
                var joint=root+radial*.62f-SZ*.38f;
                var point=joint+radial*.12f-SZ*.62f;
                On(s.Limb($"Toe {i}",root,joint,.3f,slag,Surface.Runestone),knuckle);
                On(s.Ovoid($"Knob {i}",joint,SZ,.32f,.32f,crust,Surface.Runestone),knuckle);
                On(s.Limb($"Claw {i}",joint,point,.24f,hot,Surface.Plasma,kind:Shape.Cone),knuckle).Segments=8;
                On(s.Light($"Claw heat {i}",point,.5f,hot,Surface.Spark,.9f),knuckle).Lavish=i%2==1;
            }
            // The ring turns round the target, is torn upward and rides under the foot to the caster.
            Vector3[] course=[new(0,0,waist),new(0,0,waist),new(0,0,waist+.8f),new(-reach,0,1.35f)];
            float[] times=[0,grab+.04f-lit,grab+.2f-lit,grab+.6f-lit];
            var ring=s.Add("Ember ring",Shape.Torus,course[0],1.5f,1.5f,ember,Surface.Plain,default,.85f);
            ring.Thickness=.1f;ring.Segments=28;ring.StartAt=lit;ring.FadeIn=.25f;
            ring.Sparks=(glow,30,1.4f,1.3f);
            ring.Path.AddRange(course);ring.PathAt.AddRange(times);
            ring.Sizes.AddRange([(0,1),(grab-lit,1),(grab+.1f-lit,.7f),(grab+.6f-lit,.6f),(grab+.8f-lit,.1f)]);
            ring.Duration=grab+.82f-lit;ring.EndAtDuration=true;ring.FadeOut=.12f;
            var heart=s.Light("Ember heart",course[0],1.6f,glow,Surface.Corona,.6f);
            heart.StartAt=lit;heart.FadeIn=.25f;heart.Path.AddRange(course);heart.PathAt.AddRange(times);
            heart.Duration=grab+.8f-lit;heart.EndAtDuration=true;heart.FadeOut=.12f;heart.Lavish=true;
            Brief(s.Light("Tear",new(0,0,waist),2.6f,hot,Surface.Starburst,.95f),grab-.02f,.26f,.3f);
            Brief(s.Floor("Scorch ring",new(0,0,.08f),2.8f,ember,Surface.Wave,.85f),grab,.5f,.3f);
            Brief(s.Light("Fed",new(-reach,0,1.35f),2.2f,glow,Surface.Starburst,.85f),grab+.6f,.3f,.4f);
            s.Lasts(grab+.9f);
        }
        var fx=Sparks(c,c.Centre+Up,hit);
        Flash(fx,c.Pal,Vector3.Zero,0,.4f,4);
        return born+.3f;
    }

    // ── Storm Harpy · Thunder Nest · thorn nest ──────────────────────────────
    // A great nest of thorn twigs weaves itself round the feet of the enemy line
    // with three eggs glowing in it. The eggs crack, arcs leap between them
    // through every foe and the twigs draw tight.
    float F10ThunderNest(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color thorn=Rgb(.36f,.24f,.14f),bark=Rgb(.24f,.16f,.1f),egg=Rgb(.2f,.72f,.7f),speck=Rgb(.12f,.4f,.45f),spark=Rgb(1,.82f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),snap=hit-born,crack=snap-.15f;
        c.Beats(formed:born+.65f,act:hit-.15f,settle:hit+.15f,end:hit+1);
        var dir=K9Dir(c);
        float size=Math.Clamp(c.Spread/3,1,1.5f);
        const float round=2.9f,draw=.74f;
        var s=c.Stage(born,c.Centre,Heading(dir),size);
        s.Floor("Shade",new(0,0,.04f),round*2.5f,Rgb(.03f,.02f,.02f),Surface.Veil,.7f).Blend=Blend.Alpha;
        s.Floor("Static",new(0,0,.06f),round*2.3f,main*.6f,Surface.Stud,.4f).FadeIn=.3f;
        for(int i=0;i<27;i++){
            float a=i*MathF.Tau/27,r=round+.22f*(i*7%3-1),z=.14f+.17f*(i%3),start=.016f*i,flip=i%2==0?1:-1;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var from=radial*r-tangent*.75f+SZ*z;
            var to=radial*(r+.12f*flip)+tangent*.75f+SZ*(z+.15f+.2f*flip);
            var twig=s.Limb($"Twig {i}",from,to,.13f+.03f*(i%3),i%2==0?thorn:bark,Surface.Bark);
            twig.Segments=6;twig.StartAt=start;twig.GrowFrom=.1f;twig.Duration=.22f;twig.Lavish=i%3==1;
            twig.Path.AddRange([from,from,new(from.X*draw,from.Y*draw,from.Z)]);
            twig.PathAt.AddRange([0,snap-start,snap-start+.14f]);
            if(i%3!=0)continue;
            var root=(from+to)*.5f;
            var barb=s.Limb($"Barb {i}",root,root+radial*.2f+SZ*.3f,.09f,bark,Surface.Bark,kind:Shape.Cone);
            barb.Segments=6;barb.StartAt=start+.1f;
            barb.Path.AddRange([root,root,new(root.X*draw,root.Y*draw,root.Z)]);
            barb.PathAt.AddRange([0,snap-start-.1f,snap-start+.04f]);
        }
        var seats=new Vector3[3];
        for(int k=0;k<3;k++){
            float a=k*MathF.Tau/3+.5f,start=.3f+.06f*k;
            var at=new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(round-.15f)+SZ*.75f;
            seats[k]=new(at.X*(draw+.02f),at.Y*(draw+.02f),at.Z);
            var shell=s.Ovoid($"Egg {k}",at,SZ,.72f,.98f,egg,Surface.Ivory);
            Sprout(shell,start,.25f,.1f);
            shell.Path.AddRange([at,at,seats[k]]);shell.PathAt.AddRange([0,snap-start,snap-start+.14f]);
            for(int j=0;j<3;j++){
                float b=j*2.1f+k;
                On(s.Ovoid($"Speckle {k}/{j}",at+new Vector3(.3f*MathF.Cos(b),.3f*MathF.Sin(b),.2f-.25f*j),SZ,.16f,.14f,speck,Surface.Ivory),shell).Lavish=j>0;
            }
            var warm=On(s.Light($"Egg glow {k}",at,1.7f,egg,Surface.Corona,.7f),shell);
            warm.Sizes.AddRange([(0,1),(crack-start-.2f,1.2f),(crack-start,1.7f),(snap-start+.3f,1)]);
            // The cap lifts on a hinge when the egg cracks.
            var lid=On(s.Hub($"Lid {k}",at+new Vector3(.3f,0,.3f)),shell);
            lid.StartAt=0;lid.Hinge=SY;lid.Turn.AddRange([(0,0),(crack,0),(crack+.12f,-65)]);
            On(s.Ovoid($"Cap {k}",at+SZ*.34f,SZ,.56f,.42f,egg,Surface.Ivory),lid).StartAt=start;
            var yolk=On(s.Light($"Yolk {k}",at+SZ*.42f,1.3f,spark,Surface.Starburst,.9f),shell);
            yolk.StartAt=crack;yolk.FadeIn=.06f;
            var split=On(s.Streak($"Crack {k}",at+new Vector3(.2f,0,-.4f),at+new Vector3(-.15f,0,.5f),.28f,spark,.95f),shell);
            Brief(split,crack+.03f*k,snap-crack+.2f);split.FlashEvery=.07f;split.FlashOn=.045f;split.JitterDegrees=30;
        }
        for(int k=0;k<3;k++){
            var web=s.Streak($"Web {k}",seats[k]+SZ*.2f,seats[(k+1)%3]+SZ*.2f,.5f,spark,.9f);
            Brief(web,snap-.02f,.34f,.5f);web.FlashEvery=.08f;web.FlashOn=.05f;web.JitterDegrees=14;
            foreach(int m in c.Marks){
                var chest=F9Local(Places[m],c.Centre,dir,size)+SZ*(1/size);
                var leap=s.Streak($"Arc {k}/{m}",seats[k]+SZ*.25f,chest,.42f,k==1?light:spark,.95f);
                Brief(leap,snap+.02f*k,.3f,.5f);leap.FlashEvery=.07f;leap.FlashOn=.045f;leap.Lavish=k==2;
            }
        }
        Brief(s.Light("Thunder",new(0,0,1.2f),round*2.2f,light,Surface.Starburst,.9f),snap-.02f,.32f,.3f);
        Brief(s.Floor("Clap",new(0,0,.1f),round*2.8f,main,Surface.Wave,.9f),snap,.55f,.15f);
        Brief(s.Floor("Cinch",new(0,0,.09f),round*2.4f,light,Surface.Wave,.8f),snap+.02f,.3f,1.25f);
        s.Lasts(snap+.9f);
        foreach(int m in c.Marks){
            var cuff=c.Stage(hit,Places[m]);
            var loop=cuff.Add("Cuff",Shape.Torus,new(0,0,.35f),1.3f,1.3f,thorn,Surface.Bark);
            loop.Thickness=.12f;loop.Segments=14;loop.Sizes.AddRange([(0,1.5f),(.12f,.8f)]);Brief(loop,0,.75f);loop.FadeOut=.1f;
            Brief(cuff.Light("Jolt",new(0,0,1),2.4f,light,Surface.Starburst,.95f),0,.26f,.3f);
            Brief(cuff.Floor("Earth",new(0,0,.08f),2.6f,spark,Surface.Fracture,.9f),0,.7f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.3f;
                var fork=cuff.Streak($"Fork {i}",new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.3f),new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),2),.3f,i==0?light:spark,.9f);
                Brief(fork,.02f*i,.26f,.5f);fork.FlashEvery=.06f;fork.FlashOn=.04f;fork.Lavish=i>0;
            }
            cuff.Lasts(.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,36,true);
        Quake(c,hit,.08f,.3f);
        return born+crack-.1f;
    }

    // ── Storm Harpy · Siren Shriek · wing-bone flute ─────────────────────────
    // Dark only. A giant flute of obsidian wing bone hangs over the enemy. Its
    // finger holes light fel green one after another, and on the last a wine-red
    // ring drops from its mouth over each foe and clamps shut.
    float F10SirenShriek(Casting c)
    {
        c.Tone=null;
        Color bone=Rgb(.11f,.1f,.14f),knob=Rgb(.2f,.17f,.25f),wine=Rgb(.6f,.08f,.18f),fel=Rgb(.45f,1,.3f),deep=Rgb(.25f,.03f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),clamp=hit-born,leave=clamp-.34f;
        const float first=.52f,step=.085f;
        c.Beats(formed:born+.45f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var along=F10Along(c);
        float size=Math.Clamp(c.Spread/3,1,1.3f),high=(c.Who.Enemy?3.2f:3.6f)/size;
        var s=c.Stage(born,c.Centre,Heading(along),size);
        var hang=s.Hub("Hang",new(0,0,high));
        hang.Path.AddRange([new(0,0,high+2.4f),new(0,0,high)]);hang.PathAt.AddRange([0,.36f]);
        hang.Animate=(piece,time)=>piece.Node.Position+=SZ*(.06f*MathF.Sin(time*3.2f));
        Piece H(Piece part)=>On(part,hang);
        H(s.Limb("Tube",new(-2.5f,0,high),new(2.5f,0,high),.5f,bone,Surface.Ivory));
        for(int side=-1;side<=1;side+=2){
            H(s.Ovoid($"Condyle a {side}",new(side*2.6f,.15f,high+.06f),SX,.5f,.46f,knob,Surface.Ivory));
            H(s.Ovoid($"Condyle b {side}",new(side*2.6f,-.15f,high-.04f),SX,.46f,.42f,knob,Surface.Ivory));
            H(s.Streak($"Cord {side}",new(side*1.9f,0,high+.2f),new(side*1.2f,0,high+2.6f),.1f,wine,.5f));
            var plume=H(K9Card(s,$"Plume {side}",new(side*1.3f,0,high-.2f),.34f,.9f,wine,Surface.Feather,new(180,0,side*25)));
            plume.Lavish=side>0;
        }
        var bell=H(s.Add("Mouth",Shape.Torus,new(2.8f,0,high),.5f,.5f,wine,Surface.Bronze,Aim(SX)));
        bell.Thickness=.22f;bell.Segments=16;
        for(int i=0;i<6;i++){
            float x=-1.8f+.62f*i,sounded=first+step*i;
            var hole=H(s.Add($"Hole {i}",Shape.Torus,new(x,0,high+.24f),.3f,.3f,knob,Surface.Ivory));
            hole.Thickness=.3f;hole.Segments=10;
            var tone=H(s.Light($"Tone {i}",new(x,0,high+.28f),.75f,fel,Surface.Corona,.95f));
            tone.StartAt=sounded;tone.FadeIn=.06f;
            var note=s.Add($"Note {i}",Shape.Torus,new(x,0,high+.3f),.3f,.3f,fel,Surface.Plain,default,.6f);
            note.Thickness=.08f;Brief(note,sounded,.4f,.5f);note.GrowTo=2.2f;note.Travel=SZ*.9f;note.Lavish=i%2==1;
        }
        var mouth=new Vector3(2.8f,0,high);
        Brief(s.Light("Shriek",mouth,3.2f,fel,Surface.Starburst,.9f),leave-.02f,.3f,.3f);
        for(int i=0;i<2;i++){
            var cry=s.Add($"Cry {i}",Shape.Torus,mouth,.6f,.6f,wine,Surface.Plain,Aim(SX),.6f);
            cry.Thickness=.06f;cry.Segments=24;Brief(cry,leave+.06f*i,.4f,.5f);cry.GrowTo=2.6f;cry.Travel=SX*1.5f;cry.Lavish=i==1;
        }
        int n=0;
        foreach(int m in c.Marks){
            var foot=F9Local(Places[m],c.Centre,along,size);
            float waist=Math.Min(1.1f,bodies.GetValueOrDefault(m,1.7f)*.55f)/size,fall=.34f-.02f*n;
            var band=s.Add($"Shackle {m}",Shape.Torus,mouth,1.5f,1.5f,deep,Surface.Bronze);
            band.Thickness=.14f;
            var halo=s.Add($"Shackle light {m}",Shape.Torus,mouth,1.56f,1.56f,wine,Surface.Plain,default,.8f);
            halo.Thickness=.2f;
            foreach(var ring in new[]{band,halo}){
                ring.Segments=20;ring.StartAt=leave+.02f*n;
                ring.Path.AddRange([mouth,foot+SZ*(high-.7f),foot+SZ*waist,foot+SZ*waist]);
                ring.PathAt.AddRange([0,.16f,fall,1.2f]);
                ring.Sizes.AddRange([(0,.3f),(.16f,1.2f),(fall,1.2f),(fall+.08f,.6f)]);
                ring.Duration=fall+.75f;ring.EndAtDuration=true;ring.FadeOut=.15f;
            }
            Brief(s.Light($"Clamp {m}",foot+SZ*waist,2.4f,fel,Surface.Starburst,.9f),clamp-.02f,.26f,.3f);
            var cell=s.Floor($"Cell {m}",foot+SZ*.08f,2.8f,wine,Surface.Web,.9f);
            cell.StartAt=clamp;cell.FadeIn=.08f;cell.SpinDegreesPerSecond=-30;
            var dark=s.Floor($"Pall {m}",foot+SZ*.05f,2.8f,Rgb(.04f,.01f,.05f),Surface.Veil,.7f);
            dark.Blend=Blend.Alpha;dark.StartAt=clamp-.1f;dark.FadeIn=.1f;
            n++;
        }
        s.Lasts(clamp+.9f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,5);
        Quake(c,hit,.07f,.25f);
        return born+leave;
    }

    // ── Bone Guard · Bonebreaker · spine flail ───────────────────────────────
    // The mace head flies off its haft on a chain of five vertebrae, whips once
    // round the target and snaps back.
    float F11Bonebreaker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.57f,.45f),ghost=Rgb(.55f,.4f,.9f),rust=Rgb(.5f,.25f,.12f);
        float hit=c.Contact;
        const float whip=.2f,round=.36f;
        foreach(int m in c.Marks){
            float tall=Math.Min(1.25f,bodies.GetValueOrDefault(m,1.7f)*.65f);
            var s=c.Stage(hit-whip,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.05f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // Out from the guard's side, once round the target and home again.
            var orbit=new List<Vector3>();
            var times=new List<float>();
            for(int k=0;k<=12;k++){
                float u=k/12f,a=MathF.PI+u*MathF.Tau,r=.85f+.2f*MathF.Sin(u*MathF.PI);
                orbit.Add(new(r*MathF.Cos(a)-.25f*(1-MathF.Sin(u*MathF.PI)),r*MathF.Sin(a),tall+.2f*MathF.Sin(a)));
                times.Add(round*u);
            }
            var head=s.Hub("Mace head",orbit[0]);
            head.Path.AddRange(orbit);head.PathAt.AddRange(times);
            head.Sizes.AddRange([(0,.5f),(.06f,1),(round,1),(round+.08f,.3f)]);
            Piece E(Piece part){On(part,head);part.Duration=round+.1f;part.EndAtDuration=true;part.FadeOut=.05f;return part;}
            E(s.Ovoid("Skull",orbit[0],SZ,.42f,.46f,ivory,Surface.Ivory));
            Vector3[] spikes=[SX,-SX,SY,-SY,SZ];
            for(int j=0;j<spikes.Length;j++)
                E(s.Limb($"Spike {j}",orbit[0]+spikes[j]*.16f,orbit[0]+spikes[j]*.44f,.14f,rust,Surface.Bronze,kind:Shape.Cone)).Segments=6;
            E(s.Light("Ghost light",orbit[0],1,ghost,Surface.Spark,.9f));
            for(int k=1;k<=5;k++){
                var link=s.Add($"Vertebra {k}",Shape.BevelBlock,orbit[0],.2f,.16f,ivory,Surface.Ivory,new(k*30,20,k*50));
                link.Path.AddRange(orbit);
                foreach(float moment in times)link.PathAt.Add(moment+.022f*k);
                Brief(link,0,round+.022f*k+.06f);link.FadeOut=.05f;
            }
            var trace=s.Add("Trace",Shape.Torus,new(0,0,tall),1.9f,1.9f,ghost,Surface.Plain,default,.6f);
            trace.Thickness=.05f;trace.Segments=28;Brief(trace,.08f,.34f,.7f);
            Brief(s.Light("Crack",new(.5f,0,tall),2.2f,light,Surface.Starburst,.95f),whip-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.6f,main,Surface.Wave,.85f),whip,.4f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.6f;
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.14f,.1f,ivory,Surface.Ivory,new(i*50,20,i*80));
                Arc(chip,new(.4f,0,tall),new(.4f+.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.5f,6);
                Brief(chip,whip+.01f*i,.36f);chip.FadeOut=.06f;chip.SwingDegrees=260;chip.Lavish=i>0;
            }
            s.Lasts(.72f);
        }
        return hit;
    }

    // ── Bone Guard · Bone Ward · shoulder-blade plates ───────────────────────
    // A great shoulder blade rises out of the ground before each ally. The plates
    // tilt on their rivets to overlap and a line of light runs along the joined edge.
    float F11BoneWard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.57f,.46f),shadow=Rgb(.42f,.4f,.34f),ghost=Rgb(.5f,.7f,1),rust=Rgb(.5f,.26f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),lit=hit-born,tilt=lit-.25f;
        c.Beats(formed:born+.4f,act:hit-.25f,settle:hit+.1f,end:hit+.95f);
        var face=c.Facing.Normalized();
        int count=0;
        foreach(int m in c.Marks){
            float start=.05f*count,lean=count%2==0?13:-13;
            var s=c.Stage(born,Places[m]+face*1.05f,Heading(face));
            F9Break(s,Vector3.Zero,1.7f,main,light);
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,start,.28f,lit+.5f,.3f);
            var plate=On(s.Hub("Tilt",new(0,0,.28f)),rise);
            plate.Hinge=SX;plate.Turn.AddRange([(0,0),(tilt,0),(tilt+.16f,lean)]);
            Piece B(Piece part)=>On(part,plate);
            B(s.Ovoid("Blade",new(0,0,1.25f),SX,1.5f,.16f,ivory,Surface.Ivory));
            B(s.Ovoid("Neck",new(0,0,.55f),SX,.8f,.18f,ivory,Surface.Ivory));
            B(s.Limb("Spine",new(.1f,-.62f,1.75f),new(.1f,.5f,.75f),.16f,shadow,Surface.Ivory));
            B(s.Ovoid("Socket",new(0,.6f,1.85f),SX,.42f,.3f,shadow,Surface.Ivory));
            B(s.Ovoid("Rivet",new(.14f,0,.3f),SX,.26f,.14f,rust,Surface.Bronze));
            var strap=B(s.Add("Strap",Shape.Torus,new(0,0,.3f),.5f,.5f,rust,Surface.Bronze,Aim(SX)));
            strap.Thickness=.2f;strap.Segments=12;
            var edge=B(s.Streak("Edge",new(0,-.8f,1.95f),new(0,.8f,1.95f),.4f,ghost,.9f));
            edge.StartAt=lit;edge.FadeIn=.1f;
            var glow=B(s.Light("Ward",new(.15f,0,1.2f),2.2f,ghost,Surface.Corona,.5f));
            glow.StartAt=lit;glow.FadeIn=.1f;
            Brief(s.Floor("Guard ring",new(-1.05f,0,.08f),2.6f,main,Surface.Wave,.8f),lit,.55f,.3f);
            Brief(s.Light("Braced",new(-1.05f,0,1.1f),2,light,Surface.Starburst,.6f),lit,.3f,.4f);
            s.Lasts(lit+.85f);
            count++;
        }
        // The joined edge: light runs from plate to plate across the party.
        if(c.Marks.Length>1){
            var line=c.Stage(born,Vector3.Zero);
            var tops=c.Marks.Select(x=>W(Places[x]+face*1.05f)+SZ*1.9f).OrderBy(top=>top.X*face.Z+top.Y*face.X).ToList();
            for(int i=0;i+1<tops.Count;i++)
                Brief(line.Streak($"Seam {i}",tops[i],tops[i+1],.3f,ghost,.9f),lit+.05f*i,.6f,.5f);
            line.Lasts(lit+.8f);
        }
        return born+tilt;
    }

    // ── Bone Guard · Grave Threat · grave marker ─────────────────────────────
    // A leaning iron-bound grave marker heaves up before the guard and a sigil
    // lights on its faces. The same sigil brands the floor under each foe.
    float F11GraveThreat(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.38f,.4f,.44f),ember=Rgb(1,.5f,.12f),moss=Rgb(.25f,.42f,.15f),iron=Rgb(.16f,.15f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),brand=hit-born,kindle=brand-.32f;
        c.Beats(formed:born+.42f,act:hit-.32f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2.1f,1,dir);
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,2.6f,main,light,false,brand+.9f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3,.04f,.3f,brand+.5f,.32f);
        var tip=On(s.Hub("Lean",default),rise);
        tip.Hinge=SY;tip.Turn.AddRange([(0,3),(.2f,3),(.38f,-13),(.46f,-10)]);
        Piece M(Piece part)=>On(part,tip);
        M(s.Add("Marker",Shape.BevelBlock,new(0,0,1.05f),2.3f,.84f,slate,Surface.Masonry,new(0,-90,0)));
        M(s.Ovoid("Crown",new(0,0,2.2f),SZ,.86f,.5f,slate,Surface.Masonry));
        for(int i=0;i<2;i++){
            var hoop=M(s.Add($"Iron band {i}",Shape.Torus,new(0,0,.55f+1.05f*i),1.3f,1.3f,iron,Surface.Bronze));
            hoop.Thickness=.08f;hoop.Segments=8;
        }
        M(s.Ovoid("Moss a",new(.3f,.3f,.3f),SZ,.6f,.3f,moss,Surface.Plasma));
        M(s.Ovoid("Moss b",new(-.3f,-.25f,.2f),SZ,.5f,.26f,moss,Surface.Plasma));
        M(s.Ovoid("Moss c",new(.1f,-.2f,2.38f),SZ,.4f,.16f,moss,Surface.Plasma)).Lavish=true;
        for(int f=0;f<4;f++){
            float a=f*90,turn=Mathf.DegToRad(a);
            var outward=new Vector3(MathF.Cos(turn),MathF.Sin(turn),0);
            // A card on each face, so the sigil reads from every side.
            var card=M(s.Add($"Sigil {f}",Shape.Rect,outward*.44f+SZ*1.3f,.74f,1,ember,Surface.ThunderSigil,new(0,0,a+90),.95f));
            card.StartAt=kindle;card.FadeIn=.12f;
            M(s.Ovoid($"Stud {f}",outward*.6f+SZ*.55f,outward,.14f,.1f,iron,Surface.Bronze)).Lavish=true;
        }
        Brief(s.Light("Kindle",new(0,0,1.3f),3,ember,Surface.Starburst,.8f),kindle-.02f,.3f,.3f);
        var heat=M(s.Light("Embers",new(0,0,1.4f),2.2f,ember,Surface.Smoke,.3f));
        heat.StartAt=kindle;heat.FadeIn=.15f;
        s.Lasts(brand+.9f);

        var cast=c.Stage(born,Vector3.Zero);
        var face=W(seat)+SZ*(1.3f*size);
        int count=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            float wait=kindle+.06f+.02f*count;
            var mote=cast.Light($"Brand mote {m}",face,.9f,ember,Surface.Spark,.95f);
            Arc(mote,face,foot+SZ*.3f,1.4f,8);Brief(mote,wait,brand-wait);mote.FadeOut=0;mote.Lavish=count%2==1;
            var mark=cast.Floor($"Sigil brand {m}",foot+SZ*.09f,2.9f,ember,Surface.ThunderSigil,.95f);
            mark.StartAt=brand;mark.FadeIn=.08f;mark.SpinDegreesPerSecond=25;
            var soot=cast.Floor($"Soot {m}",foot+SZ*.06f,2.8f,Rgb(.04f,.02f,.01f),Surface.Veil,.7f);
            soot.Blend=Blend.Alpha;soot.StartAt=brand;
            Brief(cast.Light($"Sear {m}",foot+SZ,2.4f,light,Surface.Starburst,.9f),brand-.02f,.26f,.3f);
            Brief(cast.Streak($"Pillar {m}",foot+SZ*.1f,foot+SZ*2.6f,.7f,ember,.7f),brand,.4f,.5f).Lavish=true;
            count++;
        }
        cast.Lasts(brand+.9f);
        Quake(c,born+.05f,.05f,.25f);
        return born+kindle;
    }

    // ── Bone Guard · Skull Bash · funerary urn ───────────────────────────────
    // Light only. A tall marble urn banded in gold drops onto the target as the
    // mace lands, rocks on its foot and bursts into shards and pale ash.
    float F11SkullBash(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.59f,.56f),vein=Rgb(.46f,.48f,.52f),gold=Rgb(.95f,.72f,.25f),ash=Rgb(.7f,.88f,1),glare=Rgb(1,.95f,.8f);
        float hit=c.Contact;
        const float land=.3f,burst=.58f;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-land,Places[m],Heading(c.Line));
            s.Floor("Shade",new(0,0,.04f),2.8f,Rgb(.04f,.04f,.06f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var drop=s.Hub("Drop",default);
            drop.Path.AddRange([SZ*4.4f,Vector3.Zero]);drop.PathAt.AddRange([0,land]);
            drop.Hinge=SY;drop.Turn.AddRange([(0,0),(land,0),(land+.07f,9),(land+.14f,-7),(land+.21f,4),(land+.27f,0)]);
            // Every part of the urn is gone at the burst.
            Piece U(Piece part){On(part,drop);part.Duration=burst;part.EndAtDuration=true;part.FadeOut=0;return part;}
            U(s.Add("Foot",Shape.Cylinder,new(0,0,.1f),.8f,.2f,marble,Surface.Masonry));
            U(s.Ovoid("Stem",new(0,0,.36f),SZ,.42f,.4f,vein,Surface.Masonry));
            U(s.Ovoid("Body",new(0,0,1.4f),SZ,1.5f,1.9f,marble,Surface.Masonry));
            U(s.Add("Neck",Shape.Cylinder,new(0,0,2.4f),.62f,.4f,marble,Surface.Masonry));
            U(s.Ovoid("Lid",new(0,0,2.7f),SZ,.7f,.3f,vein,Surface.Masonry));
            U(s.Ovoid("Knob",new(0,0,2.92f),SZ,.2f,.24f,gold,Surface.Bronze));
            float[] rows=[1,1.8f,2.6f];
            float[] spans=[1.4f,1.36f,.8f];
            for(int i=0;i<3;i++){
                var hoop=U(s.Add($"Gold band {i}",Shape.Torus,new(0,0,rows[i]),spans[i],spans[i],gold,Surface.Bronze));
                hoop.Thickness=i==2?.14f:.05f;hoop.Segments=24;
            }
            for(int side=-1;side<=1;side+=2){
                var handle=U(s.Add($"Handle {side}",Shape.Torus,new(0,side*.82f,1.9f),.5f,.5f,gold,Surface.Bronze,new(90,0,0)));
                handle.Thickness=.16f;handle.Segments=14;
            }
            Brief(s.Light("Toll",new(0,0,1.2f),3,glare,Surface.Starburst,.9f),land-.02f,.24f,.3f);
            Brief(s.Floor("Thud",new(0,0,.09f),3.4f,gold,Surface.Wave,.85f),land,.45f,.3f);
            Brief(s.Light("Burst",new(0,0,1.4f),3.6f,glare,Surface.Starburst,1),burst-.02f,.28f,.3f);
            for(int i=0;i<10;i++){
                float a=i*2.399963f,far=1.3f+.4f*(i%3);
                var shard=s.Add($"Shard {i}",Shape.FacetedBlade,default,.32f,.6f+.15f*(i%3),i%3==0?vein:marble,Surface.Masonry,new(i*33,40,i*71));
                Arc(shard,new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),1.2f+.2f*(i%4)),new(far*MathF.Cos(a),far*MathF.Sin(a),.12f),.9f+.3f*(i%3),8);
                Brief(shard,burst+.008f*i,.5f+.05f*(i%3));shard.FadeOut=.08f;shard.SwingDegrees=320;shard.Lavish=i>5;
            }
            for(int i=0;i<3;i++){
                float a=i*2.1f+1;
                var scrap=s.Add($"Gold scrap {i}",Shape.Torus,default,.3f,.3f,gold,Surface.Bronze,new(i*60,30,0));
                scrap.Thickness=.2f;scrap.Segments=10;
                Arc(scrap,new(0,0,1.6f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.1f),1.3f,8);
                Brief(scrap,burst+.02f*i,.55f);scrap.FadeOut=.08f;scrap.SwingDegrees=400;scrap.Lavish=i==2;
            }
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                var puff=s.Light($"Ash {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.8f+.25f*i),1.9f,ash,Surface.Smoke,.5f);
                Brief(puff,burst+.03f*i,.7f,.5f);puff.Travel=SZ*1.1f;puff.Lavish=i%2==1;
            }
            Brief(s.Floor("Ash ring",new(0,0,.1f),3.6f,ash,Surface.Wave,.8f),burst,.5f,.3f);
            s.Lasts(burst+.72f);
        }
        Quake(c,hit+burst-land,.05f,.15f);
        return hit;
    }

    // ── Bone Guard · Marrow Split · grave spade ──────────────────────────────
    // A rusted long-handled grave spade rises behind the target, tilts back on its
    // heel and is stamped down blade-first through it. A seam splits the earth
    // and the handle quivers.
    float F11MarrowSplit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.45f,.24f,.12f),flake=Rgb(.3f,.16f,.1f),pale=Rgb(.6f,.57f,.47f),moss=Rgb(.3f,.46f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),stamp=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var back=new Vector3(1.25f,0,0);
            Ground(s,back,2.4f,main,light,false,stamp+.9f);
            // The carrier is the point of the blade. It comes up behind the target, hops over it and drives in.
            var spade=s.Hub("Spade",back);
            spade.Path.AddRange([back-SZ*4.2f,back,back,new(.6f,0,1.6f),new(0,0,1.6f),new(0,0,-.7f),new(0,0,-.7f)]);
            spade.PathAt.AddRange([.03f,.36f,stamp-.33f,stamp-.16f,stamp-.09f,stamp,stamp+2]);
            spade.Hinge=SY;spade.Turn.AddRange([(0,0),(.4f,0),(stamp-.36f,15),(stamp-.12f,-8),(stamp,0)]);
            spade.Animate=(piece,time)=>{
                if(time>stamp)piece.Node.Basis=piece.Node.Basis*new Basis(SY,.07f*MathF.Sin((time-stamp)*55)*MathF.Exp(-(time-stamp)*5));
            };
            Piece P(Piece part)=>On(part,spade);
            P(s.Add("Blade",Shape.FacetedBlade,back+SZ*.85f,1.3f,1.7f,rust,Surface.Bronze,new(180,0,0)));
            P(s.Add("Tread",Shape.BevelBlock,back+SZ*1.72f,1.34f,.2f,flake,Surface.Bronze));
            P(s.Limb("Socket",back+SZ*1.7f,back+SZ*2.4f,.36f,flake,Surface.Bronze,kind:Shape.Cone)).Segments=10;
            P(s.Limb("Handle",back+SZ*2.1f,back+SZ*3.6f,.17f,pale,Surface.Ivory)).Segments=10;
            P(s.Limb("Grip",back+new Vector3(-.45f,0,3.6f),back+new Vector3(.45f,0,3.6f),.2f,pale,Surface.Ivory)).Segments=10;
            P(s.Ovoid("Moss a",back+new Vector3(.3f,.07f,1.1f),SY,.5f,.16f,moss,Surface.Plasma));
            P(s.Ovoid("Moss b",back+new Vector3(-.25f,-.07f,.7f),SY,.4f,.16f,moss,Surface.Plasma)).Lavish=true;
            P(s.Light("Edge",back+SZ*.1f,.7f,light,Surface.Spark,.8f));
            var scar=s.Floor("Scar",new(0,0,.05f),4.6f,Rgb(.03f,.02f,.02f),Surface.Veil,.8f);
            scar.Blend=Blend.Alpha;scar.StartAt=stamp;
            Late(s.Floor("Split",new(0,0,.09f),4.8f,main,Surface.Fracture,.95f),stamp).FadeIn=.05f;
            Brief(s.Floor("Fresh split",new(0,0,.1f),4.8f,light,Surface.Fracture,1),stamp,.6f,.5f);
            Brief(s.Streak("Seam",new(-2.6f,0,.2f),new(2.8f,0,.2f),1.2f,light,.9f),stamp,.45f,.3f);
            Brief(s.Floor("Shock",new(0,0,.14f),6,main,Surface.Wave,.9f),stamp,.55f,.15f);
            Brief(s.Light("Stamp",new(0,0,.8f),4.6f,light,Surface.Starburst,1),stamp-.02f,.3f,.3f);
            for(int i=0;i<8;i++){
                float a=i*2.4f,reach=1.4f+.4f*(i%3);
                var clod=s.Add($"Clod {i}",Shape.Cone,default,.22f+.06f*(i%3),.46f+.15f*(i%3),i%3==0?moss:flake,Surface.Plasma,new(i*15,30,i*137));
                clod.Segments=6;clod.Lavish=i>3;
                var start=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.1f);
                Arc(clod,start,start+reach*new Vector3(MathF.Cos(a),MathF.Sin(a),0),.7f+.3f*(i%4),8);
                Brief(clod,stamp+.02f*(i%4),.5f+.07f*(i%4));clod.FadeOut=.08f;clod.SwingDegrees=230;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var dust=s.Light($"Dust {i}",new(1.6f*MathF.Cos(a),1.6f*MathF.Sin(a),.5f),2.3f,Rgb(.5f,.46f,.4f),Surface.Smoke,.5f);
                Brief(dust,stamp+.04f*i,1,.5f);dust.Travel=SZ*1.2f;dust.Lavish=i%2==1;
            }
            var wisp=s.Light("Last breath",new(0,0,1.2f),1.6f,moss.Lerp(Colors.White,.3f),Surface.Smoke,.5f);
            Brief(wisp,stamp+.1f,.7f,.6f);wisp.Travel=SZ*1.6f;wisp.Lavish=true;
            s.Lasts(stamp+.85f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,44,true);
        Quake(c,born+.04f,.05f,.3f);
        return hit;
    }

    // ── Bone Guard · Bone Citadel · mausoleum ────────────────────────────────
    // Light only. A marble mausoleum front rises beside the party and its gold
    // doors swing open. A wave of light rolls out through the enemy line, the
    // doors close and a door-shaped ward stands before each ally.
    float F11BoneCitadel(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.59f,.55f),shade=Rgb(.46f,.47f,.5f),gold=Rgb(.92f,.7f,.24f),sky=Rgb(.72f,.88f,1),glare=Rgb(1,.96f,.82f),dark=Rgb(.08f,.1f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),wave=hit-born,open=wave-.3f,shut=wave+.25f,ward=wave+.38f;
        c.Beats(formed:born+.6f,act:hit-.3f,settle:hit+.15f,end:hit+1.1f);
        var toward=c.Facing.Normalized();
        var party=F9Side(c);
        var home=party.Count>0?party.Aggregate(Vector3.Zero,(sum,unit)=>sum+unit)/party.Count:c.Source;
        var seat=K9Open(home+new Vector3(0,0,-2.9f)-toward*.5f,1.2f,new Vector3(0,0,-1));
        var face=c.Centre-seat;face.Y=0;
        float far=face.Length()+c.Spread;
        face=face.LengthSquared()>.1f?face.Normalized():toward;
        var s=c.Stage(born,seat,Heading(face));
        Ground(s,Vector3.Zero,4.4f,c.Main,c.Light,false,ward+.8f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,4.2f,.04f,.42f,ward+.34f,.35f);
        Piece R(Piece part)=>On(part,rise);
        R(s.Add("Step a",Shape.BevelBlock,new(.25f,0,.14f),3.9f,.28f,shade,Surface.Masonry,new(0,0,90)));
        R(s.Add("Step b",Shape.BevelBlock,new(.05f,0,.4f),3.5f,.3f,marble,Surface.Masonry,new(0,0,90)));
        float[] rows=[-1.55f,-1,1,1.55f];
        for(int i=0;i<rows.Length;i++){
            var column=R(s.Add($"Column {i}",Shape.Cylinder,new(0,rows[i],1.7f),.36f,2.3f,marble,Surface.Masonry));
            column.Segments=12;
            R(s.Add($"Capital {i}",Shape.BevelBlock,new(0,rows[i],2.92f),.5f,.2f,shade,Surface.Masonry)).Lavish=i%2==1;
        }
        R(s.Add("Lintel",Shape.BevelBlock,new(0,0,3.16f),3.9f,.36f,marble,Surface.Masonry,new(0,0,90)));
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Rake {side}",new(0,side*1.95f,3.34f),new(0,0,3.95f),.3f,marble,Surface.Masonry));
            R(s.Add($"Pier {side}",Shape.BevelBlock,new(-.12f,side*1.28f,1.7f),2.3f,.46f,shade,Surface.Masonry,new(0,-90,0)));
            // A positive turn about the upright swings the left leaf out toward the enemy, a negative one the right.
            var hinge=R(s.Hub($"Hinge {side}",new(.08f,side*.72f,1.5f)));
            hinge.Hinge=SZ;hinge.Turn.AddRange([(0,0),(open,0),(open+.24f,side*105),(shut,side*105),(shut+.22f,0)]);
            On(s.Add($"Door {side}",Shape.FacetedBlade,new(.08f,side*.36f,1.5f),.72f,2.4f,gold,Surface.Bronze,new(0,0,90)),hinge);
            On(s.Ovoid($"Pull {side}",new(.2f,side*.14f,1.4f),SX,.2f,.08f,shade,Surface.Bronze),hinge).Lavish=true;
        }
        R(s.Ovoid("Rosette",new(.06f,0,3.52f),SX,.5f,.14f,gold,Surface.Bronze));
        R(s.Add("Doorway",Shape.Rect,new(-.12f,0,1.5f),1.5f,2.4f,dark,Surface.Plain,new(0,0,90)));
        var inner=R(s.Light("Inner light",new(-.05f,0,1.5f),2.6f,sky,Surface.Corona,.85f));
        Brief(inner,open,shut-open+.2f);inner.FadeIn=.2f;inner.FadeOut=.2f;
        // The wave: a broad wash and a ring that run from the doors out through the enemy.
        Brief(s.Light("Dawn",new(.3f,0,1.5f),5,glare,Surface.Starburst,.9f),open+.18f,.4f,.3f);
        Brief(s.Streak("Wave",new(.3f,0,1.3f),new(far,0,1.1f),2.8f,sky,.8f),open+.2f,.5f,.4f);
        var front=s.Add("Wave front",Shape.Torus,new(.4f,0,1.3f),2.2f,2.2f,glare,Surface.Plain,Aim(SX),.7f);
        front.Thickness=.05f;front.Segments=28;Brief(front,open+.2f,wave-open,.6f);front.GrowTo=1.8f;front.Travel=SX*far;
        for(int i=0;i<3;i++)
            Brief(s.Floor($"Wash {i}",new(far*(.3f+.3f*i),0,.09f),4.2f,sky,Surface.Wave,.7f),open+.22f+.07f*i,.5f,.3f).Lavish=i==1;
        s.Lasts(ward+.72f);
        foreach(int m in c.Marks){
            var struck=c.Stage(hit,Places[m]);
            Brief(struck.Light("Judged",new(0,0,1.1f),2.8f,glare,Surface.Starburst,.95f),-.02f,.28f,.3f);
            Brief(struck.Floor("Wash",new(0,0,.09f),3.2f,sky,Surface.Wave,.85f),0,.5f,.3f);
            Brief(struck.Streak("Shaft",new(0,0,.1f),new(0,0,3),.8f,gold,.7f),0,.4f,.5f).Lavish=true;
            struck.Lasts(.7f);
        }
        // The ward: a lancet of light the shape of a door leaf, with gold jambs.
        foreach(var ally in party){
            var guard=c.Stage(born+ward,ally+toward*.95f,Heading(toward));
            Brief(guard.Add("Ward",Shape.FacetedBlade,new(0,0,1.15f),.95f,2.1f,sky,Surface.Plain,new(0,0,90),.3f),0,.7f,.6f);
            for(int side=-1;side<=1;side+=2){
                Brief(guard.Streak($"Jamb {side}",new(0,side*.48f,.1f),new(0,side*.48f,1.6f),.25f,gold,.8f),.03f,.6f,.5f);
                Brief(guard.Streak($"Arch {side}",new(0,side*.48f,1.6f),new(0,0,2.25f),.25f,gold,.8f),.08f,.55f,.5f).Lavish=side>0;
            }
            Brief(guard.Floor("Sill",new(0,0,.08f),2.2f,gold,Surface.Wave,.7f),0,.5f,.3f).Lavish=true;
            guard.Lasts(.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.5f,6);
        Quake(c,born+.05f,.07f,.4f);
        return born+open;
    }
}
