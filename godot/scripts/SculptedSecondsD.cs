using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Second skills shared by rule, group D: Strip, Shield, Roar, Purify and Pulse.
// Mid-size casts on the short second-skill turn. Each object keeps its own
// colours, and only its light takes the caster's element. Times are 1x turn
// seconds derived from the contact time.
public partial class Valley
{
    static Sculptor[] SecondsDTable()=>[
        new("rule:Strip","magnet",(v,c)=>v.SculptStrip(c),.1f),
        new("rule:Shield","carapace",(v,c)=>v.SculptShield(c),0),
        new("rule:Roar","drum",(v,c)=>v.SculptRoar(c),0),
        new("rule:Purify","fountain",(v,c)=>v.SculptPurify(c),0),
        new("rule:Pulse","lantern",(v,c)=>v.SculptPulse(c),0)];

    // The most open floor at a distance from a point, leaning toward the lane
    // between the two sides, so a subject never stands on a unit.
    Vector3 SecondsDSpot(Vector3 near,float radius,Vector3 lean)
    {
        lean=lean.Normalized();
        var best=near+lean*radius;
        float room=float.MinValue;
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12;
            var dir=new Vector3(MathF.Cos(a),0,MathF.Sin(a));
            var at=near+dir*radius;
            float clear=Math.Min(2.2f,Places.Values.Min(unit=>unit.DistanceTo(at)))+.9f*dir.Dot(lean);
            if(clear>room){room=clear;best=at;}
        }
        return best;
    }

    // ── Strip · magnet ───────────────────────────────────────────────────────
    // A post rises beside the victim with a horseshoe magnet held high on a crane
    // arm. The arm swings it down over the victim, it hums, and at the hit it
    // yanks plates and ward shards up onto its poles and lifts away with them.
    float SculptStrip(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color red=Rgb(.74f,.1f,.08f),steel=Rgb(.7f,.73f,.8f),iron=Rgb(.18f,.18f,.22f),brass=Rgb(.85f,.62f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),yank=hit-born;
        float lower=yank*.5f,over=yank*.72f;
        c.Beats(formed:born+over,act:hit-.1f,settle:hit+.12f,end:hit+1.1f);
        var line=c.Line.LengthSquared()>.25f?c.Line:c.Facing;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2.1f,.9f,1.5f);
            var s=c.Stage(born,Places[m],Heading(line),girth);
            var foot=new Vector3(0,1.5f,0);
            Ground(s,foot,1.5f,main,light,false,yank+1.1f);
            var rise=s.Hub("Rise",foot);
            rise.Path.AddRange([foot-SZ*5.6f,foot,foot,foot-SZ*5.8f]);
            rise.PathAt.AddRange([0,.24f,yank+.5f,yank+.8f]);
            Piece R(Piece p)=>On(p,rise);
            R(s.Add("Plinth",Shape.BevelBlock,foot+SZ*.16f,.7f,.5f,iron,Surface.Runestone));
            R(s.Limb("Post",foot-SZ*.1f,foot+SZ*2.9f,.26f,iron,Surface.Runestone));
            for(int i=0;i<3;i++)
                R(s.Add($"Post band {i}",Shape.Torus,foot+SZ*(.6f+.9f*i),.34f,.34f,brass,Surface.Ivory)).Thickness=.22f;
            var top=foot+SZ*2.9f;
            R(s.Ovoid("Pivot cap",top,SX,.44f,.5f,brass,Surface.Ivory));
            // The crane arm turns about the post top. Raised, it holds the magnet high and tilted.
            var swing=R(s.Hub("Swing",top));
            swing.Hinge=SX;
            swing.Turn.AddRange([(0,-52),(lower,-52),(over-.04f,5),(over+.06f,0),(yank-.03f,0),(yank+.03f,-5),
                (yank+.12f,0),(yank+.3f,0),(yank+.55f,-52)]);
            Piece M(Piece p)=>On(p,swing);
            var eye=new Vector3(0,0,3.75f);
            M(s.Limb("Crane arm",top,eye,.18f,iron,Surface.Runestone));
            M(s.Add("Eye",Shape.Torus,eye,.3f,.3f,brass,Surface.Ivory,new(90,0,0))).Thickness=.3f;
            M(s.Limb("Link",eye,new(0,0,3.56f),.09f,iron,Surface.Runestone));
            // A horseshoe hanging mouth down: a curved red back, two red arms and steel poles.
            var bow=new Vector3(0,0,3);
            const float half=.56f;
            Vector3 P(float t)=>bow+new Vector3(half*MathF.Cos(t),0,half*MathF.Sin(t));
            for(int j=0;j<6;j++){
                float a=MathF.PI*j/6,b=MathF.PI*(j+1)/6;
                M(s.Limb($"Back {j}",P(a),P(b),.34f,red,Surface.Ivory));
                M(s.Ovoid($"Back joint {j}",P(b),SY,.34f,.34f,red,Surface.Ivory));
            }
            for(int side=-1;side<=1;side+=2){
                var shoulder=bow+SX*(side*half);
                var wrist=shoulder-SZ*.55f;
                var tip=wrist-SZ*.32f;
                M(s.Ovoid($"Shoulder {side}",shoulder,SY,.34f,.34f,red,Surface.Ivory));
                M(s.Limb($"Magnet arm {side}",shoulder,wrist,.34f,red,Surface.Ivory));
                M(s.Limb($"Pole {side}",wrist,tip,.37f,steel,Surface.Ivory));
                M(s.Add($"Pole band {side}",Shape.Torus,wrist,.4f,.4f,brass,Surface.Ivory)).Thickness=.16f;
                var spark=M(s.Light($"Pole light {side}",tip,.9f,light,Surface.Spark,.9f));
                spark.StartAt=over-.05f;spark.FlashEvery=.11f;spark.FlashOn=.07f;
            }
            // The hum: field lines loop from pole to pole down around the victim.
            for(int i=0;i<3;i++){
                float wide=1.12f+.5f*i;
                var field=M(s.Add($"Field {i}",Shape.Torus,new(0,0,2.13f-.28f*i),wide,wide,i==1?light:main,Surface.Plain,new(90,0,0),.55f));
                field.Thickness=.05f;field.Segments=24;
                Brief(field,over+.03f*i,yank+.2f-over);
                field.FadeIn=.1f;field.FlashEvery=.16f;field.FlashOn=.1f;field.Lavish=i==2;
            }
            Brief(M(s.Light("Hum",new(0,0,2.2f),2.2f,main,Surface.Corona,.5f)),over,yank+.25f-over).FadeIn=.12f;
            // Plates and ward shards tear loose and fly to the poles. Copies then ride the magnet away.
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8;
                var from=new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.7f+.14f*i);
                int side=i%2*2-1;
                var to=new Vector3(side*half+.08f*MathF.Cos(a*2),.1f*MathF.Sin(a),2.12f-.05f*(i/2));
                bool plate=i%2==0;
                var bit=plate?s.Add($"Plate {i}",Shape.BevelBlock,from,.34f,.24f,brass,Surface.Runestone,new(i*40,20,i*70))
                    :s.Add($"Ward shard {i}",Shape.FacetedBlade,from,.2f,.5f,main,Surface.Plasma,new(i*30,60,i*50),.9f);
                bit.Path.AddRange([from,from+SZ*.25f,to]);bit.PathAt.AddRange([0,.05f,.17f]);
                Brief(bit,yank-.05f+.012f*i,.18f);
                bit.FadeOut=0;bit.SwingDegrees=220;
                var held=M(plate?s.Add($"Held plate {i}",Shape.BevelBlock,to,.34f,.24f,brass,Surface.Runestone,new(i*40+90,35,i*70))
                    :s.Add($"Held shard {i}",Shape.FacetedBlade,to,.2f,.5f,main,Surface.Plasma,new(i*30+90,20,i*50),.9f));
                held.StartAt=yank+.13f+.012f*i;
                bit.Lavish=held.Lavish=i>5;
            }
            Brief(s.Light("Snap",new(0,0,2.1f),3,light,Surface.Starburst,1),yank-.03f,.3f,.3f);
            Brief(s.Floor("Bared",new(0,0,.12f),3.2f,main,Surface.Wave,.9f),yank,.5f,.15f);
            Brief(s.Floor("Cracked guard",new(0,0,.1f),2.6f,light,Surface.Fracture,.95f),yank,.8f);
            for(int i=0;i<3;i++)
                Brief(s.Streak($"Pull {i}",new(.3f*MathF.Cos(i*2.1f),.3f*MathF.Sin(i*2.1f),.8f),new(0,0,2.2f),.5f,i==1?light:main,.85f),
                    yank-.06f+.02f*i,.26f,.5f).Lavish=i==2;
            s.Lasts(yank+1.1f);
        }
        return born+lower;
    }

    // ── Shield · carapace ────────────────────────────────────────────────────
    // Ribbed shell plates rise in a ring around the party and stand open like a
    // flower. At the hit they fold inward under a crown plate into a dome, hold
    // while each ally takes a ward, then open again and sink.
    float SculptShield(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color horn=Rgb(.36f,.26f,.16f),amber=Rgb(.8f,.52f,.18f),seam=Rgb(.2f,.14f,.09f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),shut=hit-born;
        c.Beats(formed:born+.4f,act:hit-.14f,settle:hit+.1f,end:hit+1);
        float around=c.Spread*.9f,high=2.2f+.12f*around;
        var s=c.Stage(born,c.Centre,Heading(c.Facing));
        Ground(s,Vector3.Zero,around*1.5f,main,light,false,shut+.98f);
        const int count=7;
        // A closed plate leans inward from its foot to the crown. Open, it stands a little past upright.
        float span=MathF.Sqrt(.49f*around*around+high*high);
        float open=Mathf.RadToDeg(MathF.Atan2(.7f*around,high))+18;
        for(int i=0;i<count;i++){
            float a=i*MathF.Tau/count+.2f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*around;
            var along=(-radial*(.7f*around)+SZ*high)/span;
            var normal=(radial*high+SZ*(.7f*around))/span;
            var hub=s.Hub($"Plate {i}",foot);
            float late=.03f*i;
            hub.Path.AddRange([foot-SZ*(span+.6f),foot,foot,foot-SZ*(span+.8f)]);
            hub.PathAt.AddRange([late,.26f+late,shut+.42f,shut+.68f]);
            hub.Hinge=tangent;
            hub.Turn.AddRange([(0,open),(shut-.14f,open),(shut-.01f,-3),(shut+.06f,0),(shut+.18f,0),(shut+.34f,open)]);
            for(int j=0;j<3;j++){
                float t=.2f+.3f*j;
                // Narrow scutes leave gaps, so the party stays visible inside the dome.
                float wide=Math.Max(.55f,MathF.Tau*around*(1-.7f*t)/count*.62f);
                var at=foot+along*(span*t);
                On(s.Ovoid($"Scute {i}/{j}",at,normal,wide,.34f,horn,Surface.Ivory),hub);
                if(j<2)On(s.Ovoid($"Boss {i}/{j}",at+normal*.1f,normal,wide*.55f,.3f,amber,Surface.Ivory),hub);
                if(j==0){
                    var growth=On(s.Add($"Growth ring {i}",Shape.Torus,at+normal*.06f,wide*.8f,wide*.8f,seam,Surface.Runestone,Aim(normal)),hub);
                    growth.Thickness=.07f;growth.Segments=20;
                }
            }
            var glint=On(s.Light($"Tip light {i}",foot+along*span,.7f,light,Surface.Spark,.8f),hub);
            glint.StartAt=.3f;glint.Lavish=i%2==1;
        }
        // The crown plate drops into the gap the plates leave at the top.
        var seat=new Vector3(0,0,high+.12f);
        var lid=s.Hub("Crown",seat);
        lid.Path.AddRange([seat+SZ*2.1f,seat,seat,seat+SZ*2.3f]);
        lid.PathAt.AddRange([0,.12f,.4f,.56f]);
        lid.StartAt=shut-.12f;lid.Duration=.58f;lid.EndAtDuration=true;
        On(s.Ovoid("Crown plate",seat,SZ,around*.82f,.36f,horn,Surface.Ivory),lid);
        On(s.Ovoid("Crown boss",seat+SZ*.14f,SZ,around*.42f,.3f,amber,Surface.Ivory),lid);
        Brief(s.Light("Seal",new(0,0,high*.8f),around*2.2f,light,Surface.Starburst,.9f),shut-.02f,.34f,.3f);
        Brief(s.Floor("Ward ring",new(0,0,.14f),around*2.6f,main,Surface.Wave,.9f),shut,.55f,.15f);
        var dome=s.Add("Ward",Shape.Sphere,new(0,0,.2f),around*2.05f,high*2.1f,main,Surface.Plasma,default,.16f);
        dome.Segments=28;dome.UvScroll=new(.08f,.15f);
        Brief(dome,shut,.5f,.9f);dome.Lavish=true;
        s.Lasts(shut+.98f);
        foreach(int m in c.Marks){
            var ward=c.Stage(hit,Places[m]);
            var shell=ward.Add("Shimmer",Shape.Sphere,new(0,0,1.05f),2.2f,2.5f,light,Surface.Plasma,default,.24f);
            shell.Segments=24;shell.UvScroll=new(.12f,.2f);
            Brief(shell,0,.7f,.6f);
            Brief(ward.Floor("Footing",new(0,0,.1f),2.6f,main,Surface.Wave,.85f),0,.5f,.2f);
            Brief(ward.Light("Warded",new(0,0,1.3f),2,light,Surface.Starburst,.7f),0,.3f,.4f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3;
                var scale=ward.Ovoid($"Scale {i}",new(.75f*MathF.Cos(a),.75f*MathF.Sin(a),1.1f),new(MathF.Cos(a),MathF.Sin(a),.2f),.6f,.12f,amber,Surface.Ivory);
                Brief(scale,.03f*i,.5f,.3f);
                scale.FadeOut=.1f;scale.Lavish=i>0;
            }
            ward.Lasts(.75f);
        }
        Quake(c,born+.05f,.03f,.25f);
        return hit-.1f;
    }

    // ── Roar · drum ──────────────────────────────────────────────────────────
    // A war drum on crossed legs rises in the lane beside the party with a mallet
    // on a post at each side. They beat it twice, then together on the hit. Each
    // beat sends a ring across the party and a quick streak up every ally.
    float SculptRoar(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.4f,.25f,.14f),stave=Rgb(.5f,.2f,.12f),hide=Rgb(.8f,.72f,.55f),rope=Rgb(.7f,.6f,.4f);
        Color iron=Rgb(.2f,.19f,.2f),brass=Rgb(.85f,.62f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),last=hit-born;
        float[] beats=[last-.5f,last-.25f,last];
        c.Beats(formed:born+.3f,act:hit-.07f,settle:hit+.14f,end:hit+1.05f);
        var spot=SecondsDSpot(c.Centre,c.Spread-.1f,c.Facing);
        var toParty=c.Centre-spot;
        const float size=1.2f;
        var s=c.Stage(born,spot,Heading(toParty),size);
        Ground(s,Vector3.Zero,2.3f,main,light,false,last+1.05f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3.4f,Vector3.Zero,Vector3.Zero,-SZ*3.6f]);
        rise.PathAt.AddRange([0,.25f,last+.45f,last+.75f]);
        Piece R(Piece p)=>On(p,rise);
        for(int i=0;i<4;i++){
            float a=MathF.PI/4+i*MathF.PI/2;
            R(s.Limb($"Leg {i}",new(.75f*MathF.Cos(a),.75f*MathF.Sin(a),0),new(-.42f*MathF.Cos(a),-.42f*MathF.Sin(a),1.02f),.15f,wood,Surface.Bark));
        }
        R(s.Add("Leg tie",Shape.Torus,new(0,0,.65f),.4f,.4f,rope,Surface.Ivory)).Thickness=.24f;
        // The barrel leans its head toward the party.
        var axis=new Vector3(MathF.Sin(.35f),0,MathF.Cos(.35f));
        var fore=new Vector3(-MathF.Cos(.35f),0,MathF.Sin(.35f));
        var core=new Vector3(0,0,1.42f);
        var tilt=Aim(axis);
        Vector3 Rim(float along,float angle,float radius)=>core+axis*along+(SY*MathF.Cos(angle)+fore*MathF.Sin(angle))*radius;
        var barrel=R(s.Add("Barrel",Shape.Cylinder,core,1.5f,.95f,stave,Surface.Bark,tilt));
        barrel.Segments=24;
        foreach(float beat in beats)barrel.Sizes.AddRange([(beat-.01f,1),(beat+.03f,1.05f),(beat+.12f,1)]);
        for(int side=-1;side<=1;side+=2){
            var hoop=R(s.Add($"Hoop {side}",Shape.Torus,core+axis*(side*.4f),1.56f,1.56f,iron,Surface.Runestone,tilt));
            hoop.Thickness=.07f;hoop.Segments=24;
        }
        R(s.Add("Head",Shape.Cylinder,core+axis*.49f,1.42f,.05f,hide,Surface.Ivory,tilt)).Segments=24;
        var edge=R(s.Add("Head rim",Shape.Torus,core+axis*.5f,1.5f,1.5f,brass,Surface.Ivory,tilt));
        edge.Thickness=.06f;edge.Segments=24;
        for(int k=0;k<8;k++){
            float a=k*MathF.Tau/8;
            var lace=R(s.Limb($"Lace {k}",Rim(.4f,a,.78f),Rim(-.4f,a+MathF.PI/8,.78f),.05f,rope,Surface.Ivory));
            lace.StartAt=.02f*k;
            R(s.Ovoid($"Stud {k}",Rim(.4f,a+MathF.PI/8,.8f),SZ,.11f,.11f,brass,Surface.Ivory));
        }
        // A mallet on a post at each side, hinged to fall on the head.
        var face=core+axis*.54f;
        for(int sgn=-1;sgn<=1;sgn+=2){
            var post=new Vector3(-.1f,sgn*1.15f,0);
            var pivot=post+SZ*1.98f;
            R(s.Limb($"Post {sgn}",post-SZ*.1f,pivot,.14f,wood,Surface.Bark));
            R(s.Ovoid($"Post cap {sgn}",pivot,SY,.22f,.26f,iron,Surface.Runestone));
            var arm=R(s.Hub($"Mallet {sgn}",pivot));
            arm.Hinge=SX;
            float raised=-sgn*58;
            arm.Turn.Add((0,raised));
            foreach(int k in new[]{sgn>0?0:1,2}){
                float beat=beats[k];
                arm.Turn.AddRange([(beat-.08f,raised),(beat,0),(beat+.15f,k==2?raised*.7f:raised)]);
            }
            var strike=face+SY*(sgn*.3f);
            On(s.Limb($"Mallet arm {sgn}",pivot,strike,.09f,wood,Surface.Bark),arm);
            On(s.Ovoid($"Mallet head {sgn}",strike,axis,.34f,.3f,hide,Surface.Ivory),arm);
            On(s.Add($"Mallet wrap {sgn}",Shape.Torus,strike,.3f,.3f,rope,Surface.Ivory,tilt),arm).Thickness=.3f;
        }
        float reach=(toParty.Length()+c.Spread)/size;
        for(int k=0;k<3;k++){
            float beat=beats[k];
            bool big=k==2;
            Brief(s.Light($"Boom {k}",face+axis*.2f,big?3.4f:2.2f,light,Surface.Starburst,big?1:.8f),beat-.01f,.26f,.3f);
            Brief(s.Floor($"Beat ring {k}",new(0,0,.12f),reach*2*(big?1:.8f),big?light:main,Surface.Wave,big?.9f:.7f),beat,.5f,.08f);
            // Sound leaves the head as a ring that widens toward the party.
            var note=s.Add($"Note {k}",Shape.Torus,face+axis*.15f,1.2f,1.2f,big?light:main,Surface.Plain,tilt,.6f);
            note.Thickness=.05f;note.Segments=24;
            Brief(note,beat,.42f,.5f);
            note.GrowTo=big?2.6f:1.9f;note.Travel=axis*(big?2.6f:1.8f);
            var puff=s.Light($"Head dust {k}",face+axis*.2f,1.3f,hide,Surface.Smoke,.4f);
            Brief(puff,beat,.4f,.5f);puff.Travel=axis*.7f;puff.Lavish=!big;
            Quake(c,born+beat,.04f,.15f);
        }
        s.Lasts(last+1.05f);
        foreach(int m in c.Marks){
            var lift=c.Stage(born,Places[m]);
            for(int k=0;k<3;k++){
                bool big=k==2;
                Brief(lift.Streak($"Quicken {k}",new(0,0,.15f),new(0,0,big?2.9f:2.1f),big?.7f:.45f,big?light:main,.85f),beats[k]+.08f,.3f,.5f).Lavish=k==1;
            }
            Brief(lift.Floor("Stir",new(0,0,.1f),2.6f,light,Surface.Wave,.85f),last+.06f,.5f,.2f);
            Brief(lift.Light("Roused",new(0,0,1.3f),2,light,Surface.Starburst,.7f),last+.06f,.3f,.4f);
            for(int i=-1;i<=1;i+=2)
                Brief(lift.Streak($"Haste {i}",new(-.9f,.35f*i,.9f),new(.6f,.35f*i,1),.4f,main,.8f),last+.1f,.3f,.5f).Lavish=i>0;
            lift.Lasts(last+.7f);
        }
        return born+beats[0];
    }

    // ── Purify · fountain ────────────────────────────────────────────────────
    // A tiered stone fountain rises from dark water among the party and fills.
    // At the hit an arc of water leaps from its top to each ally, and the taint
    // on them lifts off in dark flecks and dissolves.
    float SculptPurify(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.6f,.58f,.54f),pale=Rgb(.78f,.76f,.7f),water=Rgb(.75f,.9f,1),taint=Rgb(.14f,.05f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),leap=hit-.28f-born,land=hit-born;
        c.Beats(formed:born+.55f,act:hit-.28f,settle:hit+.1f,end:hit+1.05f);
        // The middle of the party if it is open floor, otherwise the lane beside it.
        bool open=Places.Values.Min(unit=>unit.DistanceTo(c.Centre))>1.7f;
        var spot=open?c.Centre:SecondsDSpot(c.Centre,c.Spread-.1f,c.Facing);
        const float size=1.15f;
        var s=c.Stage(born,spot,Heading(c.Facing),size);
        Ground(s,Vector3.Zero,3,main,light,true,land+1.05f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*2.9f,Vector3.Zero,Vector3.Zero,-SZ*3.1f]);
        rise.PathAt.AddRange([0,.28f,land+.4f,land+.72f]);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Basin",Shape.Cylinder,new(0,0,.27f),2.4f,.54f,stone,Surface.Masonry)).Segments=28;
        var lip=R(s.Add("Basin lip",Shape.Torus,new(0,0,.54f),2.4f,2.4f,pale,Surface.Ivory));
        lip.Thickness=.07f;lip.Segments=28;
        R(s.Add("Plinth",Shape.Cylinder,new(0,0,.62f),.9f,.3f,pale,Surface.Ivory)).Segments=16;
        R(s.Limb("Pedestal",new(0,0,.5f),new(0,0,1.5f),.4f,stone,Surface.Masonry));
        R(s.Ovoid("Collar",new(0,0,1.02f),SZ,.62f,.3f,pale,Surface.Ivory));
        // An upturned cone makes the upper bowl.
        R(s.Add("Bowl",Shape.Cone,new(0,0,1.7f),1.4f,.5f,stone,Surface.Masonry,new(180,0,0))).Segments=24;
        var rim=R(s.Add("Bowl rim",Shape.Torus,new(0,0,1.95f),1.4f,1.4f,pale,Surface.Ivory));
        rim.Thickness=.08f;rim.Segments=24;
        R(s.Limb("Finial",new(0,0,1.75f),new(0,0,2.35f),.16f,pale,Surface.Ivory));
        R(s.Ovoid("Finial bud",new(0,0,2.42f),SZ,.28f,.34f,pale,Surface.Ivory));
        for(int i=0;i<4;i++){
            float a=i*MathF.PI/2+.2f;
            R(s.Ovoid($"Spout {i}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),1.88f),new(MathF.Cos(a),MathF.Sin(a),0),.16f,.3f,pale,Surface.Ivory));
            var spill=R(s.Streak($"Spill {i}",new(.78f*MathF.Cos(a),.78f*MathF.Sin(a),1.88f),new(.92f*MathF.Cos(a),.92f*MathF.Sin(a),.52f),.3f,water,.7f));
            spill.StartAt=.42f+.03f*i;spill.FadeIn=.12f;spill.Lavish=i%2==1;
        }
        // It fills: water spreads in the basin and the bowl, and a jet stands on the finial.
        var pool=R(s.Add("Basin water",Shape.Disc,new(0,0,.5f),2.75f,2.75f,main*.8f,Surface.Stud,new(90,0,0),.7f));
        pool.StartAt=.3f;pool.GrowFrom=.2f;pool.Duration=.25f;pool.FadeIn=.1f;
        var cup=R(s.Add("Bowl water",Shape.Disc,new(0,0,1.93f),1.6f,1.6f,light,Surface.Stud,new(90,0,0),.8f));
        cup.StartAt=.36f;cup.GrowFrom=.2f;cup.Duration=.2f;
        var jet=R(s.Streak("Jet",new(0,0,2.45f),new(0,0,3),.34f,water,.8f));
        jet.StartAt=.44f;jet.FadeIn=.1f;
        var bead=R(s.Light("Jet light",new(0,0,2.6f),.9f,light,Surface.Spark,.8f));
        // Sizes count from the piece's own start. The bead swells as the water gathers to leap.
        const float beadAt=.44f;
        bead.StartAt=beadAt;
        bead.Sizes.AddRange([(0,1),(leap-beadAt-.12f,1),(leap-beadAt-.04f,1.5f),(leap-beadAt,2.4f),(leap-beadAt+.26f,1)]);
        Brief(s.Light("Leap",new(0,0,2.5f),3.6f,light,Surface.Starburst,.9f),leap-.02f,.3f,.3f);
        Brief(s.Floor("Overflow",new(0,0,.12f),5,main,Surface.Wave,.8f),leap,.55f,.2f);
        s.Lasts(land+1.05f);

        // The leap: a string of drops from the finial to each ally, landing on the hit.
        var arcs=c.Stage(born,Vector3.Zero);
        var top=W(spot)+SZ*(2.5f*size);
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.2f;
            float height=1.5f+.2f*(n%3),start=leap+.01f*(n%3);
            for(int i=0;i<5;i++){
                var drop=arcs.Add($"Drop {m}/{i}",Shape.Sphere,top,.3f-.03f*i,.3f-.03f*i,i==0?light:water,Surface.Plasma,default,.9f);
                Arc(drop,top,chest,height,10);
                Brief(drop,start+.025f*i,.27f);
                drop.FadeOut=.05f;drop.Lavish=i>2;
            }
            var lead=arcs.Light($"Arc light {m}",top,1.1f,light,Surface.Spark,.9f);
            Arc(lead,top,chest,height,10);
            Brief(lead,start,.27f);
            n++;
        }
        arcs.Lasts(land+.2f);
        foreach(int m in c.Marks){
            var wash=c.Stage(hit,Places[m]);
            Brief(wash.Floor("Puddle",new(0,0,.08f),2.6f,main,Surface.Wave,.85f),0,.7f,.2f);
            Brief(wash.Light("Splash",new(0,0,1.2f),2.2f,water,Surface.Starburst,.8f),0,.3f,.4f);
            var sheet=wash.Add("Wash",Shape.Sphere,new(0,0,1.05f),2.1f,2.4f,water,Surface.Plasma,default,.2f);
            sheet.Segments=24;sheet.UvScroll=new(0,-.5f);
            Brief(sheet,0,.6f,.7f);sheet.Lavish=true;
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var at=new Vector3(.45f*MathF.Cos(a),.45f*MathF.Sin(a),.7f+.2f*i);
                var fleck=wash.Add($"Taint {i}",Shape.BevelBlock,at,.2f,.16f,taint,Surface.Runestone,new(i*50,30,i*70));
                Brief(fleck,.04f*i,.55f);
                fleck.Travel=new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),1.1f);
                fleck.GrowTo=.15f;fleck.FadeOut=.1f;fleck.SwingDegrees=160;fleck.Lavish=i>2;
                var smoke=wash.Light($"Taint smoke {i}",at,.7f,taint,Surface.Smoke,.7f);
                smoke.Blend=Blend.Alpha;
                Brief(smoke,.04f*i,.6f,.6f);smoke.Travel=SZ*1.3f;smoke.Lavish=true;
            }
            wash.Lasts(.9f);
        }
        return born+leap;
    }

    // ── Pulse · lantern ──────────────────────────────────────────────────────
    // An iron lantern on a crooked post rises in open floor near the caster. Its
    // flame swells twice, then hard on the hit. Each swell sends a ring of light
    // over the party, and the last settles a glow on every ally.
    float SculptPulse(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.15f,.15f,.18f),brass=Rgb(.8f,.6f,.22f),glass=Rgb(1,.86f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),last=hit-born;
        float[] pulses=[last-.5f,last-.25f,last];
        c.Beats(formed:born+.32f,act:hit-.08f,settle:hit+.12f,end:hit+1.05f);
        var spot=SecondsDSpot(c.Source,1.9f,c.Facing);
        const float size=1.25f;
        var s=c.Stage(born,spot,Heading(c.Facing),size);
        Ground(s,Vector3.Zero,1.5f,main,light,false,last+1.05f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3.6f,Vector3.Zero,Vector3.Zero,-SZ*3.8f]);
        rise.PathAt.AddRange([0,.25f,last+.45f,last+.75f]);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Foot",Shape.BevelBlock,new(0,0,.15f),.62f,.5f,iron,Surface.Runestone));
        R(s.Add("Foot ring",Shape.Torus,new(0,0,.36f),.4f,.4f,brass,Surface.Ivory)).Thickness=.2f;
        R(s.Limb("Post",new(0,0,.1f),new(0,0,2.75f),.15f,iron,Surface.Runestone));
        R(s.Ovoid("Post knop",new(0,0,1.4f),SZ,.26f,.22f,brass,Surface.Ivory));
        Vector3[] crook=[new(0,0,2.75f),new(.22f,0,3.08f),new(.56f,0,3.14f),new(.74f,0,2.96f)];
        for(int j=1;j<crook.Length;j++){
            R(s.Limb($"Crook {j}",crook[j-1],crook[j],.11f,iron,Surface.Runestone));
            R(s.Ovoid($"Crook joint {j}",crook[j],SY,.12f,.12f,iron,Surface.Runestone));
        }
        // The lantern hangs from the crook and sways as it settles and when it flares.
        var hook=crook[^1];
        var hang=R(s.Hub("Hang",hook));
        hang.Hinge=SY;
        hang.Turn.AddRange([(0,9),(.3f,-6),(.55f,4),(last-.12f,-2),(last,0),(last+.06f,5),(last+.3f,-3),(last+.5f,0)]);
        Piece L(Piece p)=>On(p,hang);
        var mid=hook-SZ*.72f;
        L(s.Add("Ring",Shape.Torus,hook-SZ*.08f,.16f,.16f,brass,Surface.Ivory,new(90,0,0))).Thickness=.3f;
        L(s.Limb("Stem",hook-SZ*.14f,mid+SZ*.44f,.05f,iron,Surface.Runestone));
        L(s.Add("Roof",Shape.Cone,mid+SZ*.44f,.66f,.26f,iron,Surface.Runestone)).Segments=8;
        L(s.Add("Floor plate",Shape.Cylinder,mid-SZ*.36f,.58f,.07f,iron,Surface.Runestone)).Segments=8;
        L(s.Ovoid("Finial",mid-SZ*.45f,SZ,.14f,.18f,brass,Surface.Ivory));
        for(int i=0;i<4;i++){
            float a=MathF.PI/4+i*MathF.PI/2,b=i*MathF.PI/2;
            var corner=new Vector3(.27f*MathF.Cos(a),.27f*MathF.Sin(a),0);
            L(s.Limb($"Bar {i}",mid+corner-SZ*.33f,mid+corner+SZ*.33f,.045f,iron,Surface.Runestone));
            // Glass: a faint card between each pair of bars, turned to face outward.
            L(s.Add($"Pane {i}",Shape.Rect,mid+new Vector3(.19f*MathF.Cos(b),.19f*MathF.Sin(b),0),.36f,.62f,glass,Surface.Plain,
                new(0,0,Mathf.RadToDeg(b)-90),.16f));
        }
        var flame=L(s.Light("Flame",mid-SZ*.05f,.6f,light,Surface.Flame,1));
        var wick=L(s.Light("Wick",mid-SZ*.12f,.42f,Colors.White.Lerp(light,.3f),Surface.Spark,.9f));
        var halo=L(s.Light("Lantern glow",mid,1.9f,main,Surface.Corona,.55f));
        foreach(var lit in new[]{flame,wick,halo}){
            // Sizes count from the piece's own start.
            lit.StartAt=.2f;lit.FadeIn=.12f;
            for(int k=0;k<3;k++){
                float swell=pulses[k]-.2f;
                bool big=k==2;
                lit.Sizes.AddRange([(swell-.07f,1),(swell,big?2.4f:1.6f),(swell+.16f,big?1.25f:1)]);
            }
        }
        flame.Sparks=(light,14,1,1.2f);
        float reach=(c.Marks.Max(id=>Places[id].DistanceTo(spot))+1.2f)/size;
        for(int k=0;k<3;k++){
            float swell=pulses[k];
            bool big=k==2;
            Brief(s.Light($"Pulse {k}",mid,big?4.6f:2.6f,light,Surface.Starburst,big?1:.75f),swell-.02f,big?.36f:.26f,.3f);
            Brief(s.Floor($"Light ring {k}",new(0,0,.12f),reach*2*(big?1.05f:.7f),big?light:main,Surface.Wave,big?.9f:.65f),swell,big?.6f:.45f,.06f);
            var hoop=s.Add($"Hoop {k}",Shape.Torus,mid,.9f,.9f,big?light:main,Surface.Plain,default,.5f);
            hoop.Thickness=.05f;hoop.Segments=28;
            Brief(hoop,swell,.4f,.6f);
            hoop.GrowTo=big?5:3.2f;hoop.Lavish=!big;
        }
        s.Lasts(last+1.05f);
        foreach(int m in c.Marks){
            var glow=c.Stage(born,Places[m]);
            for(int k=0;k<2;k++)
                Brief(glow.Light($"Flicker {k}",new(0,0,1.2f),1.1f,main,Surface.Spark,.7f),pulses[k]+.08f,.25f,.5f).Lavish=k==0;
            var mote=glow.Light("Settling light",new(0,0,3.1f),1.2f,light,Surface.Spark,.95f);
            mote.Path.AddRange([new(0,0,3.1f),new(0,0,1.25f)]);
            Brief(mote,last+.02f,.3f);
            var warm=glow.Add("Warmth",Shape.Sphere,new(0,0,1.05f),2.1f,2.4f,light,Surface.Plasma,default,.2f);
            warm.Segments=24;warm.UvScroll=new(.1f,.2f);
            Brief(warm,last+.25f,.55f,.7f);warm.Lavish=true;
            Brief(glow.Floor("Lit ground",new(0,0,.1f),2.6f,light,Surface.Wave,.85f),last+.28f,.5f,.2f);
            Brief(glow.Light("Kindled",new(0,0,1.25f),2.1f,light,Surface.Starburst,.75f),last+.3f,.3f,.4f);
            for(int i=0;i<2;i++)
                Brief(glow.Streak($"Quicken {i}",new(.3f*(i*2-1),0,.2f),new(.3f*(i*2-1),0,2.3f),.4f,main,.8f),last+.3f+.05f*i,.3f,.5f).Lavish=i==1;
            glow.Lasts(last+.9f);
        }
        return born+pulses[0];
    }
}
