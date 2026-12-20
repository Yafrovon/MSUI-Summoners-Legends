using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Bristleback (24), the Reef Crab (25) and the Stone
// Basilisk (26): their own basics, second skills and alternate signatures.
// Each is written in the colours of its subject and regraded for the caster's
// element. A move that one element owns is drawn for that element outright.
public partial class Valley
{
    static Sculptor[] Moves08Table()=>[
        new("kind:24:0","studded pauldron",(v,c)=>v.F24ShoulderRip(c),.06f,CastMode.Close),
        new("kind:24:1:Pounce","boar-head ram",(v,c)=>v.F24RamCharge(c),.12f,CastMode.Close),
        new("kind:24:1:Rip","hide rack",(v,c)=>v.F24Gore(c),.1f,CastMode.Close),
        new("kind:24:2:Execute","lugged boar spear",(v,c)=>v.F24TuskSpear(c),.22f,CastMode.Close),
        new("kind:24:2:Ambush","thorn tunnel",(v,c)=>v.F24BrambleRush(c),.2f,CastMode.Close),
        new("kind:25:0","scallop shears",(v,c)=>v.F25SidleSnip(c),.06f,CastMode.Close),
        new("kind:25:1:Guard","scallop screens",(v,c)=>v.F25ShellScreens(c),0),
        new("kind:25:1:Bash","crusher claw",(v,c)=>v.F25ClawSmash(c),.12f,CastMode.Close),
        new("kind:25:2:Bastion","barnacle ridge",(v,c)=>v.F25CoralArmor(c),.2f),
        new("kind:25:2:Execute","mooring bollards",(v,c)=>v.F25Shear(c),.22f,CastMode.Close),
        new("shelf:kind:26:0","forked stone tongue",(v,c)=>v.F26StoneLick(c),.04f),
        new("kind:26:1:Web","petrified chain canopy",(v,c)=>v.F26StoneLull(c),.06f),
        new("shelf:kind:26:1:Strip","stone mortar",(v,c)=>v.F26StoneSpit(c),.09f),
        new("kind:26:1:Plague","scaled hide dome",(v,c)=>v.F26ToxicHide(c),.06f),
        new("kind:26:2:Snare","travertine terraces",(v,c)=>v.F26Calcify(c),.12f)];

    // ── Bristleback · Shoulder Rip · studded pauldron ────────────────────────
    // A studded hide pauldron swells on the boar's shoulder through the run-in.
    // The studs rake the target and three of them are left rolling on the floor.
    float F24ShoulderRip(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.42f,.27f,.16f),iron=Rgb(.3f,.36f,.52f),paint=Rgb(.78f,.12f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.45f),slam=hit-born;
        int id=c.Who.Id;
        float tall=bodies.GetValueOrDefault(id,1.6f);
        var wear=c.Stage(born,c.Source,Heading(c.Line));
        var seat=new Vector3(.3f,.2f,Math.Clamp(tall*.62f,.6f,1.5f));
        var swell=wear.Hub("Swell",seat);
        swell.Sizes.AddRange([(0,.35f),(slam-.1f,1),(slam,1.3f),(slam+.12f,1),(slam+.3f,.4f)]);
        Piece P(Piece p)=>On(p,swell);
        P(wear.Ovoid("Hide",seat,new(.25f,0,1),.95f,.6f,hide,Surface.Plasma));
        P(wear.Add("Rim",Shape.Torus,seat-SZ*.14f,.94f,.94f,iron,Surface.Runestone)).Thickness=.14f;
        P(wear.Limb("War paint",seat+new Vector3(-.32f,-.22f,.2f),seat+new Vector3(.32f,.22f,.22f),.11f,paint,Surface.Plain));
        P(wear.Limb("War paint 2",seat+new Vector3(-.3f,.1f,.24f),seat+new Vector3(.1f,.34f,.2f),.09f,paint,Surface.Plain)).Lavish=true;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f;
            var foot=seat+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.18f);
            var stud=P(wear.Limb($"Stud {i}",foot,foot+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.28f),.17f,iron,Surface.Runestone,kind:Shape.Cone));
            stud.Segments=6;stud.StartAt=.02f*i;
        }
        Brief(wear.Light("Glint",seat+SZ*.3f,1.5f,light,Surface.Starburst,.85f),slam-.05f,.2f,.3f);
        wear.Lasts(slam+.36f);
        // The pauldron stays on the shoulder while the boar runs.
        wear.Rig=(stage,_)=>{
            if(Figures.TryGetValue(id,out var body)&&IsInstanceValid(body)&&body.IsInsideTree())stage.GlobalPosition=body.GlobalPosition;
        };

        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.55f,.6f,1.2f);
            var s=c.Stage(hit,Places[m],Heading(c.Line));
            s.Floor("Scuff",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Brief(s.Floor("Ring",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),0,.4f,.2f);
            Brief(s.Light("Slam",new(-.1f,0,chest),2.3f,light,Surface.Starburst,.95f),-.02f,.22f,.3f);
            for(int i=-1;i<=1;i++)
                Brief(s.Streak($"Rake {i}",new(-.7f,.28f*i,chest+.45f+.1f*i),new(.75f,.28f*i+.08f,chest-.35f),.4f,i==0?light:paint,.95f),.02f*(i+1),.28f,.5f);
            for(int i=0;i<3;i++){
                float a=.9f+i*1.9f;
                var rest=new Vector3(.9f*MathF.Cos(a)+.3f,.9f*MathF.Sin(a),.09f);
                var stud=s.Limb($"Loose stud {i}",default,new(0,0,.22f),.2f,iron,Surface.Runestone,kind:Shape.Cone);
                stud.Segments=6;
                Arc(stud,new(-.2f,0,chest),rest,.5f+.15f*i,8);
                // It lands and rolls on a little.
                stud.Path.Add(rest+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),0));
                Brief(stud,.02f*i,.64f);stud.FadeOut=.1f;stud.SwingDegrees=620;stud.Lavish=i==2;
            }
            s.Lasts(.72f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.3f,3);
        return hit;
    }

    // ── Bristleback · Ram Charge · boar-head ram ─────────────────────────────
    // A timber frame stands up beside the target with an oak ram slung under it
    // on chains. The iron boar head lands with the charge and swings back empty.
    float F24RamCharge(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color oak=Rgb(.4f,.26f,.13f),dark=Rgb(.25f,.16f,.09f),iron=Rgb(.3f,.36f,.52f),paint=Rgb(.8f,.12f,.1f),tusk=Rgb(.6f,.56f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),land=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            const float side=1.75f,top=3.2f,drop=2.2f;
            var foot=new Vector3(0,side,0);
            Ground(s,foot,3.4f,main,light,false,land+1);
            var rise=K9Rise(s,"Rise",foot,top+.5f,0,.24f,land+.55f,.3f);
            Piece R(Piece p)=>On(p,rise);
            for(int end=-1;end<=1;end+=2){
                float x=end*1.5f;
                for(int leg=-1;leg<=1;leg+=2)
                    R(s.Limb($"Leg {end}/{leg}",new(x,side+leg*1.05f,-.2f),new(x,side,top+.15f),.24f,leg<0?oak:dark,Surface.Bark)).StartAt=.03f*(end+1);
                R(s.Limb($"Lashing {end}",new(x,side,top-.22f),new(x,side,top+.2f),.36f,paint,Surface.Plain));
            }
            R(s.Limb("Ridge",new(-1.75f,side,top),new(1.75f,side,top),.26f,oak,Surface.Bark));
            // The ram is a pendulum under the ridge. It hangs drawn back, falls through the target and swings on.
            var swing=R(s.Hub("Swing",new(0,side,top)));
            swing.Hinge=SX;
            swing.Turn.AddRange([(0,54),(land-.22f,54),(land,0),(land+.07f,-9),(land+.3f,14),(land+.52f,0)]);
            Piece L(Piece p)=>On(p,swing);
            float low=top-drop;
            for(int end=-1;end<=1;end+=2)
                L(s.Limb($"Chain {end}",new(end*.75f,side,top),new(end*.75f,side,low+.28f),.08f,iron,Surface.Runestone));
            L(s.Limb("Log",new(0,side+1.25f,low),new(0,side-1.25f,low),.6f,oak,Surface.Bark));
            for(int band=-1;band<=1;band+=2){
                var hoop=L(s.Add($"Band {band}",Shape.Torus,new(0,side+band*.75f,low),.68f,.68f,iron,Surface.Runestone,new(90,0,0)));
                hoop.Thickness=.13f;
            }
            L(s.Limb("Paint band",new(0,side-.25f,low),new(0,side-.6f,low),.64f,paint,Surface.Plain));
            var head=new Vector3(0,side-1.4f,low);
            L(s.Ovoid("Boar head",head,-SY,.8f,.92f,iron,Surface.Runestone));
            L(s.Limb("Snout",head+new Vector3(0,-.3f,-.06f),head+new Vector3(0,-.72f,-.1f),.42f,iron,Surface.Runestone));
            for(int e=-1;e<=1;e+=2){
                L(s.Limb($"Tusk {e}",head+new Vector3(e*.2f,-.45f,-.16f),head+new Vector3(e*.32f,-.72f,.26f),.15f,tusk,Surface.Ivory,kind:Shape.Cone));
                L(s.Limb($"Ear {e}",head+new Vector3(e*.26f,.02f,.3f),head+new Vector3(e*.4f,.12f,.64f),.22f,iron,Surface.Runestone,kind:Shape.Cone)).Lavish=true;
                L(s.Light($"Eye {e}",head+new Vector3(e*.22f,-.3f,.16f),.34f,paint,Surface.Spark,.95f));
            }
            Brief(s.Light("Ram blow",new(0,.1f,low),3.2f,light,Surface.Starburst,1),land-.02f,.28f,.3f);
            Brief(s.Floor("Shock",new(0,0,.12f),3.8f,main,Surface.Wave,.9f),land,.5f,.15f);
            Brief(s.Streak("Swing wake",new(0,1.9f,low+.5f),new(0,.2f,low),.8f,light,.7f),land-.14f,.26f,.5f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var dust=s.Light($"Dust {i}",new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.4f),1.8f,Rgb(.5f,.45f,.42f),Surface.Smoke,.45f);
                Brief(dust,land+.03f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i>0;
            }
            s.Lasts(land+.9f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.6f,0,.6f,22,true);
        Quake(c,hit,.09f,.25f);
        return hit;
    }

    // ── Bristleback · Gore · hide rack ───────────────────────────────────────
    // A red hide laced to a drying frame stands up behind the target and the
    // rush drives the target into it. Two rips open across it and fester green.
    float F24Gore(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leather=Rgb(.62f,.12f,.1f),belly=Rgb(.74f,.22f,.15f),wood=Rgb(.56f,.5f,.36f),sick=Rgb(.45f,.8f,.2f),gash=Rgb(.06f,.02f,.02f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.75f),rush=hit-born;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.3f,2.4f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            const float back=.95f,half=1.2f;
            float high=tall+.95f,mid=high*.5f+.18f,round=Math.Min(2*half-.5f,high-.8f);
            Ground(s,new(back,0,0),2.6f,main,light,false,rush+1);
            var rise=K9Rise(s,"Rise",new(back,0,0),high+.4f,0,.22f,rush+.6f,.3f);
            Piece R(Piece p)=>On(p,rise);
            for(int side=-1;side<=1;side+=2)
                R(s.Limb($"Post {side}",new(back,side*half,-.2f),new(back,side*(half-.08f),high),.18f,wood,Surface.Bark));
            R(s.Limb("Top bar",new(back,-half-.15f,high-.12f),new(back,half+.15f,high-.12f),.15f,wood,Surface.Bark));
            R(s.Limb("Foot bar",new(back,-half,.3f),new(back,half,.3f),.13f,wood,Surface.Bark));
            // The hide rocks back on its lacing with each blow.
            var hang=R(s.Hub("Hang",new(back,0,mid)));
            hang.Hinge=SY;
            hang.Turn.AddRange([(0,0),(rush-.03f,0),(rush+.03f,9),(rush+.14f,0),(rush+.18f,0),(rush+.24f,11),(rush+.42f,0)]);
            Piece H(Piece p)=>On(p,hang);
            H(s.Ovoid("Leather",new(back,0,mid),SX,round,.1f,leather,Surface.Plasma));
            H(s.Ovoid("Belly",new(back-.05f,0,mid-.1f),SX,round*.5f,.06f,belly,Surface.Plasma));
            for(int k=0;k<8;k++){
                float a=k*MathF.Tau/8+.39f,r=round*.5f;
                var edge=new Vector3(back,r*MathF.Cos(a),mid+r*MathF.Sin(a));
                var peg=new Vector3(back,Math.Clamp(1.4f*r*MathF.Cos(a),-half,half),Math.Clamp(mid+1.35f*r*MathF.Sin(a),.3f,high-.12f));
                var thong=R(s.Limb($"Thong {k}",edge,peg,.05f,wood,Surface.Plain));
                thong.StartAt=.1f+.02f*k;thong.Lavish=k%2==1;
            }
            for(int j=0;j<2;j++){
                float at=rush+.2f*j;
                Vector3 a=new(back,-.42f*round,mid+.26f*round-.3f*round*j),b=new(back,.42f*round,mid+.04f*round-.3f*round*j);
                for(int f=-1;f<=1;f+=2){
                    var rip=H(s.Limb($"Rip {j}/{f}",a+SX*(.075f*f),b+SX*(.075f*f),.13f,gash,Surface.Plain));
                    rip.StartAt=at;rip.Sizes.AddRange([(0,.12f),(.09f,1)]);
                    var edge=H(s.Streak($"Fester {j}/{f}",a+SX*(.13f*f),b+SX*(.13f*f),.36f,sick,.8f));
                    edge.StartAt=at+.05f;edge.FadeIn=.2f;edge.Lavish=f>0;
                }
                Brief(s.Light($"Tear {j}",new(back-.35f,0,mid-.2f*j),2.3f,light,Surface.Starburst,.9f),at-.02f,.22f,.3f);
                Brief(s.Streak($"Gore {j}",new(-.8f,-.5f,mid+.5f-.4f*j),new(.8f,.5f,mid-.1f-.4f*j),.5f,j==0?light:sick,.9f),at,.26f,.5f);
                for(int d=0;d<2;d++){
                    var drip=s.Add($"Drip {j}/{d}",Shape.Sphere,b-SX*.1f+SY*(-.3f*d),.12f,.18f,sick,Surface.Plasma,default,.9f);
                    Brief(drip,at+.14f+.08f*d,.36f);drip.Travel=-SZ*(b.Z-.12f);drip.Lavish=d==1;
                }
            }
            var rot=s.Light("Rot",new(back-.2f,0,mid),2.4f,sick*.6f,Surface.Smoke,.4f);
            Brief(rot,rush+.3f,.6f,.6f);rot.Travel=SZ*.6f;rot.Lavish=true;
            Brief(s.Floor("Shock",new(0,0,.12f),3.2f,main,Surface.Wave,.85f),rush,.45f,.15f);
            s.Lasts(rush+.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,4);
        Quake(c,hit+.2f,.05f,.15f);
        return hit;
    }

    // ── Bristleback · Tusk Spear · lugged boar spear ─────────────────────────
    // A giant boar spear plants its butt behind the boar and tips forward like a
    // falling mast. The head drives into the target and the lugs stop it with a jolt.
    float F24TuskSpear(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.72f,.5f,.2f),tassel=Rgb(.8f,.08f,.14f),binding=Rgb(.12f,.55f,.52f),ash=Rgb(.36f,.27f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),fall=hit-born;
        var dir=K9Dir(c);
        var left=Vector3.Up.Cross(dir);
        foreach(int m in c.Marks){
            var target=Places[m];
            float run=Math.Clamp(c.Line.Length()*.6f,3,4.1f);
            var butt=target-dir*run+left*1.25f;
            var lane=target-butt;lane.Y=0;
            float reach=lane.Length(),strike=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.5f,.6f,1);
            // Long enough that the point meets the target's chest when the mast is down.
            float length=MathF.Sqrt(reach*reach+strike*strike),lean=Mathf.RadToDeg(MathF.Atan2(reach,strike));
            var s=c.Stage(born,butt,Heading(lane));
            Ground(s,Vector3.Zero,2.2f,main,light,false,fall+1);
            var mast=s.Hub("Mast",Vector3.Zero);
            mast.Hinge=SY;
            mast.Turn.AddRange([(0,-4),(fall-.34f,-8),(fall,lean),(fall+.05f,lean-3.5f),(fall+.13f,lean),(fall+.7f,lean)]);
            mast.GrowFrom=.1f;mast.Duration=.3f;
            Piece M(Piece p)=>On(p,mast);
            float lug=length-1.25f;
            M(s.Limb("Shaft",new(0,0,-.3f),new(0,0,lug+.1f),.17f,ash,Surface.Bark));
            M(s.Limb("Butt cap",new(0,0,-.1f),new(0,0,.32f),.25f,bronze,Surface.Bronze));
            for(int i=0;i<4;i++){
                float z=lug*(.22f+.2f*i);
                M(s.Limb($"Binding {i}",new(0,0,z),new(0,0,z+.22f),.23f,binding,Surface.Plain)).StartAt=.05f+.03f*i;
            }
            M(s.Limb("Socket",new(0,0,lug-.25f),new(0,0,lug+.3f),.3f,bronze,Surface.Bronze));
            M(s.Limb("Crossbar",new(0,-.6f,lug),new(0,.6f,lug),.15f,bronze,Surface.Bronze));
            for(int side=-1;side<=1;side+=2){
                M(s.Limb($"Lug {side}",new(0,side*.3f,lug),new(0,side*.8f,lug+.3f),.22f,bronze,Surface.Bronze,kind:Shape.Cone));
                M(s.Limb($"Tassel {side}",new(0,side*.42f,lug-.04f),new(0,side*.5f,lug-.7f),.24f,tassel,Surface.Plain,kind:Shape.Cone));
            }
            M(s.Limb("Tassel knot",new(0,0,lug-.3f),new(0,0,lug-.62f),.34f,tassel,Surface.Plain,kind:Shape.Cone)).Lavish=true;
            M(s.Add("Head",Shape.FacetedBlade,new(0,0,length-.6f),.66f,1.35f,bronze,Surface.Bronze));
            M(s.Streak("Edge",new(0,0,lug+.2f),new(0,0,length+.12f),.5f,light,.6f)).StartAt=.25f;
            M(s.Light("Point",new(0,0,length+.05f),.8f,light,Surface.Spark,.9f)).StartAt=.25f;
            s.Lasts(fall+.82f);

            var ground=c.Stage(hit,target,Heading(lane),.62f);
            Fissures(ground,main,light);
            ground.Lasts(1.2f);
            var blow=c.Stage(hit,target,Heading(lane));
            Brief(blow.Light("Drive",new(0,0,strike),3.6f,light,Surface.Starburst,1),-.02f,.3f,.3f);
            Brief(blow.Streak("Thrust",new(-2.4f,0,strike+.45f),new(.5f,0,strike-.05f),.85f,light,.9f),-.05f,.3f,.5f);
            Brief(blow.Floor("Jolt",new(-1.1f,0,.14f),3.4f,main,Surface.Wave,.9f),.05f,.45f,.2f).Lavish=true;
            blow.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,36,true);
        Quake(c,hit,.14f,.3f);
        return hit;
    }

    // One cane arch across the lane. Its two halves ride their own carriers, so a gate can close like jaws.
    static void F24Arch(Sculpt s,string id,Vector3 foot,float half,float high,float thick,Color cane,Color knot,Color thorn,Piece left,Piece right,float start,bool spare)
    {
        Vector3 At(int k){float a=MathF.PI*k/6;return foot+new Vector3(0,half*MathF.Cos(a),high*MathF.Sin(a));}
        for(int k=0;k<6;k++){
            var seg=On(s.Limb($"Cane {id}/{k}",At(k),At(k+1),thick,cane,Surface.Ivory),k<3?left:right);
            seg.StartAt=start+.015f*k;
            if(k==0)continue;
            var node=On(s.Ovoid($"Knot {id}/{k}",At(k),SZ,thick*1.6f,thick*1.6f,knot,Surface.Ivory),k<=3?left:right);
            node.StartAt=start+.015f*k;node.Lavish=spare;
            if(k%2==0)continue;
            var outward=(At(k)-foot-SZ*(high*.35f)).Normalized();
            var spike=On(s.Limb($"Thorn {id}/{k}",At(k),At(k)+outward*(thick*2.8f),thick*1.4f,thorn,Surface.Bronze,kind:Shape.Cone),k<=3?left:right);
            spike.Segments=6;spike.StartAt=start+.015f*k;
        }
    }

    // ── Bristleback · Bramble Rush · thorn tunnel (Light) ────────────────────
    // Hoops of ivory cane spring up along the lane and the boar charges through
    // them. The last one snaps shut on the target and tears its guard away, and
    // two blows land at the end of the run.
    float F24BrambleRush(Casting c)
    {
        c.Tone=null;
        Color cane=Rgb(.6f,.57f,.5f),knot=Rgb(.5f,.47f,.4f),thorn=Rgb(.95f,.72f,.2f),sky=Rgb(.62f,.82f,1),white=Rgb(1,.96f,.84f);
        float hit=c.Contact;
        const float born=.05f,gateUp=.3f;
        float shut=hit-born-.04f,gone=hit-born+.3f;
        foreach(int m in c.Marks){
            var lane=Places[m]-c.Source;lane.Y=0;
            float reach=Math.Max(3,lane.Length());
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.55f,.6f,1.2f);
            var s=c.Stage(born,c.Source,Heading(lane));
            var path=s.Streak("Lane",new(.9f,0,.08f),new(reach,0,.08f),1.2f,sky,.45f);
            path.FadeIn=.3f;
            int hoops=Math.Clamp((int)((reach-2.4f)/1.1f),2,5);
            for(int i=0;i<hoops;i++){
                float x=Mathf.Lerp(1.5f,reach-1.6f,i/(float)(hoops-1)),start=.03f+.07f*i;
                var hoop=s.Hub($"Hoop {i}",new(x,0,0));
                hoop.StartAt=start;hoop.GrowFrom=.05f;hoop.Duration=.16f;
                // Each wilts once the boar is through.
                hoop.Sizes.AddRange([(0,1),(gone-start,1),(gone-start+.18f,.03f)]);
                F24Arch(s,$"{i}",new(x,0,0),1,1.95f,.13f,cane,knot,thorn,hoop,hoop,start,true);
                var bud=On(s.Light($"Bud {i}",new(x,0,2.05f),.7f,sky,Surface.Spark,.8f),hoop);
                bud.Lavish=i%2==1;
                Brief(s.Floor($"Spring {i}",new(x,0,.07f),2.6f,thorn,Surface.Wave,.7f),start,.35f,.3f).Lavish=true;
            }
            // The gate at the end of the tunnel: two halves that stand open and close over the target.
            var gate=new Vector3(reach,0,0);
            Ground(s,gate,3.2f,c.Main,c.Light,false,shut+1);
            const float wide=1.25f,high=2.3f;
            Piece[] jaws=new Piece[2];
            for(int side=-1;side<=1;side+=2){
                var jaw=s.Hub($"Jaw {side}",gate+new Vector3(0,side*wide,0));
                jaw.StartAt=gateUp;jaw.GrowFrom=.05f;jaw.Duration=.16f;
                jaw.Hinge=SX;
                jaw.Turn.AddRange([(0,-side*50),(shut-.09f-gateUp,-side*50),(shut-gateUp,side*7),(shut+.08f-gateUp,0)]);
                jaw.Sizes.AddRange([(0,1),(gone+.2f-gateUp,1),(gone+.4f-gateUp,.03f)]);
                jaws[(side+1)/2]=jaw;
            }
            F24Arch(s,"gate",gate,wide,high,.17f,cane,knot,thorn,jaws[1],jaws[0],gateUp,false);
            for(int k=1;k<6;k++){
                if(k==3)continue;
                float a=MathF.PI*k/6;
                var at=gate+new Vector3(0,wide*MathF.Cos(a),high*MathF.Sin(a));
                var inward=(gate+SZ*chest-at).Normalized();
                var fang=On(s.Limb($"Gate thorn {k}",at,at+inward*.5f,.2f,thorn,Surface.Bronze,kind:Shape.Cone),k<3?jaws[1]:jaws[0]);
                fang.Segments=6;fang.StartAt=gateUp+.03f*k;
            }
            Brief(s.Light("Snap",gate+SZ*(high*.8f),3,white,Surface.Starburst,.95f),shut-.02f,.24f,.3f);
            // The guard comes off the target in one piece and breaks on the floor.
            var guard=s.Ovoid("Guard",new(reach-.45f,0,chest),SX,1.15f,.1f,sky,Surface.Plasma,.7f);
            Arc(guard,new(reach-.45f,0,chest),new(reach+1.9f,.9f,.12f),1.9f,10);
            Brief(guard,shut,.5f);guard.FadeOut=.05f;guard.SwingDegrees=520;
            for(int i=0;i<3;i++){
                float a=i*2.1f;
                var shard=s.Add($"Guard shard {i}",Shape.FacetedBlade,default,.22f,.5f,sky,Surface.Plasma,new(i*40,30,i*70),.8f);
                Arc(shard,new(reach+1.9f,.9f,.15f),new(reach+1.9f+.8f*MathF.Cos(a),.9f+.8f*MathF.Sin(a),.1f),.5f,6);
                Brief(shard,shut+.5f,.34f);shard.SwingDegrees=300;shard.Lavish=i>0;
            }
            for(int j=0;j<2;j++){
                float at=hit-born+.18f*j;
                Brief(s.Light($"Blow {j}",new(reach-.1f,0,chest),2.8f,white,Surface.Starburst,1),at-.02f,.24f,.3f);
                Brief(s.Streak($"Gore {j}",new(reach-1.1f,.5f-j,chest+.5f),new(reach+.7f,-.4f+.8f*j,chest-.3f),.6f,j==0?thorn:white,.95f),at,.26f,.5f);
                Brief(s.Floor($"Ring {j}",new(reach,0,.12f+.02f*j),3.4f,j==0?thorn:sky,Surface.Wave,.85f),at,.45f,.15f).Lavish=j==1;
            }
            s.Lasts(hit-born+.85f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,30);
        Quake(c,hit+.18f,.08f,.2f);
        return hit;
    }

    // ── Reef Crab · Sidle Snip · scallop shears ──────────────────────────────
    // Two flat scallop-shell blades hinge open on the crab's claw like shears,
    // snip once across the target and fold away.
    float F25SidleSnip(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.74f,.4f,.44f),sea=Rgb(.16f,.42f,.72f),sand=Rgb(.82f,.66f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.32f),snip=hit-born;
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.5f,.6f,1.1f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var pivot=new Vector3(-.95f,0,chest);
            for(int side=-1;side<=1;side+=2){
                var blade=s.Hub($"Blade {side}",pivot);
                blade.Hinge=SZ;
                blade.Turn.AddRange([(0,side*8),(.1f,side*38),(snip-.07f,side*38),(snip,side*2),(snip+.1f,side*16),(snip+.3f,side*4)]);
                // They unfold from the claw and fold back into it.
                blade.Sizes.AddRange([(0,.2f),(.1f,1),(snip+.18f,1),(snip+.36f,.08f)]);
                float lift=side*.06f;
                On(s.Ovoid($"Shell {side}",pivot+new Vector3(.62f,0,lift),SZ,1.24f,.09f,side<0?shell:shell*.85f,Surface.Ivory),blade);
                for(int k=-1;k<=1;k++){
                    float a=k*.5f,far=1.22f*MathF.Cos(a);
                    On(s.Limb($"Rib {side}/{k}",pivot+SZ*(lift*1.9f),pivot+new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),lift*1.9f),.07f,sea,Surface.Plain),blade);
                }
                On(s.Streak($"Edge {side}",pivot+new Vector3(.2f,-side*.5f,lift),pivot+new Vector3(1.2f,-side*.2f,lift),.2f,light,.6f),blade).Lavish=true;
            }
            s.Ovoid("Rivet",pivot,SZ,.28f,.34f,sand,Surface.Bronze);
            Brief(s.Streak("Snip",new(-.5f,.6f,chest+.1f),new(.6f,-.5f,chest-.05f),.45f,light,.95f),snip-.02f,.26f,.4f);
            Brief(s.Streak("Snip back",new(-.5f,-.6f,chest-.1f),new(.6f,.5f,chest+.05f),.4f,sand,.9f),snip-.01f,.26f,.4f);
            Brief(s.Light("Cut",new(0,0,chest),2.1f,light,Surface.Starburst,.95f),snip-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),snip,.4f,.2f);
            s.Lasts(snip+.4f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.3f,3);
        return hit;
    }

    // ── Reef Crab · Shell Screens · scallop screens ──────────────────────────
    // A ribbed scallop shell stands up out of a tide pool in front of each ally,
    // tilts over them on its hinge, sheds a bead of light and settles back.
    float F25ShellScreens(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.74f,.42f,.46f),rib=Rgb(.18f,.42f,.7f),sand=Rgb(.8f,.64f,.3f),pearl=Rgb(.95f,.9f,.82f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),bless=hit-born;
        c.Beats(formed:born+.42f,act:hit-.2f,settle:hit+.1f,end:hit+.95f);
        var face=c.Facing.Normalized();
        int n=0;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.4f),r=.6f*tall+.25f;
            var s=c.Stage(born+.04f*n,Places[m],Heading(face));
            var foot=new Vector3(.95f,0,0);
            Ground(s,foot,1.9f,main,light,true,bless+1.05f);
            var rise=K9Rise(s,"Rise",foot,2*r+.4f,0,.3f,bless+.55f,.3f);
            // The shell stands on its hinge and leans over the ally: its top comes back toward them.
            var tilt=On(s.Hub("Tilt",foot+SZ*.12f),rise);
            tilt.Hinge=SY;
            tilt.Turn.AddRange([(0,6),(bless-.3f,6),(bless-.08f,-40),(bless+.35f,-40),(bless+.55f,0)]);
            Piece T(Piece p)=>On(p,tilt);
            var heart=foot+SZ*(r+.12f);
            T(s.Ovoid("Valve",heart,SX,2*r,.16f,shell,Surface.Ivory));
            for(int k=-3;k<=3;k++){
                float a=k*.36f,far=2*r*MathF.Cos(a);
                var line=T(s.Limb($"Rib {k}",foot+new Vector3(-.1f,0,.14f),foot+new Vector3(-.1f,far*MathF.Sin(a),.12f+far*MathF.Cos(a)),.09f,rib,Surface.Plain));
                line.StartAt=.02f*(k+3);line.Lavish=k%2!=0;
            }
            T(s.Ovoid("Umbo",foot+SZ*.16f,SY,.36f,.62f,sand,Surface.Bronze));
            var sheen=T(s.Light("Sheen",heart-SX*.2f,1.3f*r,light,Surface.Corona,.6f));
            sheen.StartAt=bless-.3f;sheen.FadeIn=.2f;
            // The bead leaves the middle of the leaning shell and lands on the ally's chest.
            var lip=foot+new Vector3(-.64f*r-.14f,0,.12f+.77f*r);
            var bead=s.Light("Bead",lip,.7f,pearl,Surface.Spark,1);
            bead.Path.AddRange([lip,new Vector3(0,0,tall*.55f)]);
            Brief(bead,bless-.13f,.14f);bead.FadeOut=.03f;
            Brief(s.Light("Warded",new(0,0,tall*.55f),2.2f,light,Surface.Starburst,.75f),bless,.4f,.4f);
            Brief(s.Floor("Ward ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),bless,.6f,.3f);
            Brief(s.Floor("Ward",new(0,0,.08f),2,sand,Surface.Stud,.4f),bless,.7f).Lavish=true;
            s.Lasts(bless+.95f);
            n++;
        }
        return hit-.25f;
    }

    // ── Reef Crab · Claw Smash · crusher claw ────────────────────────────────
    // A giant crusher claw on a jointed arm rises out of the sand beside the
    // target and lifts high. It comes down closed like a hammer, bending at the
    // elbow, then opens and sinks.
    float F25ClawSmash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.26f,.36f,.52f),dark=Rgb(.17f,.24f,.38f),joint=Rgb(.9f,.45f,.12f),cream=Rgb(.6f,.55f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),smash=hit-born;
        foreach(int m in c.Marks){
            float top=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.1f,2.2f)*.8f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var root=new Vector3(.15f,1.55f,0);
            Ground(s,root,2.4f,main,light,false,smash+1);
            var rise=K9Rise(s,"Rise",root,2.8f,0,.22f,smash+.5f,.32f);
            Piece R(Piece p)=>On(p,rise);
            var elbow=root+SZ*1.95f;
            R(s.Limb("Upper arm",root-SZ*.3f,elbow,.5f,slate,Surface.Runestone));
            R(s.Ovoid("Shoulder",root+SZ*.1f,SZ,.8f,.5f,joint,Surface.Plasma));
            // The forearm is written pointing up. Turning it about the lane brings the claw down on the target.
            float reach=MathF.Sqrt(root.Y*root.Y+(elbow.Z-top)*(elbow.Z-top));
            float down=Mathf.RadToDeg(MathF.Atan2(root.Y,top-elbow.Z));
            var bend=R(s.Hub("Elbow",elbow));
            bend.Hinge=SX;
            bend.Turn.AddRange([(0,70),(.2f,70),(smash-.22f,-14),(smash-.14f,-18),(smash,down),(smash+.06f,down-9),(smash+.14f,down),(smash+.45f,down-25)]);
            Piece B(Piece p)=>On(p,bend);
            B(s.Ovoid("Elbow joint",elbow,SX,.62f,.62f,joint,Surface.Plasma));
            B(s.Limb("Forearm",elbow,elbow+SZ*(reach-.6f),.42f,slate,Surface.Runestone));
            B(s.Ovoid("Wrist",elbow+SZ*(reach-.62f),SZ,.52f,.4f,joint,Surface.Plasma));
            var palm=elbow+SZ*(reach-.05f);
            B(s.Ovoid("Crusher",palm,SZ,1.15f,1.45f,slate,Surface.Runestone));
            for(int k=0;k<4;k++)
                B(s.Ovoid($"Knob {k}",palm+new Vector3(0,-.5f,-.35f+.25f*k),SY,.26f,.22f,cream,Surface.Ivory)).Lavish=k%2==1;
            B(s.Limb("Finger",palm+new Vector3(0,-.18f,.45f),palm+new Vector3(0,-.3f,1.25f),.5f,dark,Surface.Runestone,kind:Shape.Cone));
            // The thumb stays shut for the blow and opens as the claw lets go.
            var thumb=B(s.Hub("Thumb",palm+new Vector3(0,.3f,.35f)));
            thumb.Hinge=SX;
            thumb.Turn.AddRange([(0,-30),(.3f,-30),(smash-.22f,0),(smash+.2f,0),(smash+.36f,-34)]);
            On(s.Limb("Dactyl",palm+new Vector3(0,.3f,.35f),palm+new Vector3(0,.12f,1.2f),.4f,dark,Surface.Runestone,kind:Shape.Cone),thumb);
            On(s.Ovoid("Thumb joint",palm+new Vector3(0,.3f,.35f),SX,.34f,.34f,joint,Surface.Plasma),thumb).Lavish=true;
            Brief(s.Light("Smash",new(0,0,top),3.2f,light,Surface.Starburst,1),smash-.02f,.28f,.3f);
            Brief(s.Floor("Shock",new(0,0,.12f),3.8f,main,Surface.Wave,.9f),smash,.5f,.15f);
            Brief(s.Floor("Dent",new(0,0,.09f),2.4f,light,Surface.Fracture,.9f),smash,.6f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var puff=s.Light($"Sand {i}",new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.4f),1.9f,Rgb(.6f,.52f,.4f),Surface.Smoke,.45f);
                Brief(puff,smash+.02f*i,.7f,.5f);puff.Travel=SZ*.8f;puff.Lavish=i%2==1;
            }
            s.Lasts(smash+.86f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,24,true);
        Quake(c,hit,.1f,.25f);
        return hit;
    }

    // ── Reef Crab · Coral Armor · barnacle ridge ─────────────────────────────
    // A ridge of giant barnacles erupts under the enemy line. Each opens its
    // plates and fires a jet, then shell plates break off the ridge, fly back
    // and stand before each ally.
    float F25CoralArmor(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color chalk=Rgb(.6f,.58f,.52f),shade=Rgb(.44f,.43f,.4f),anemone=Rgb(.56f,.2f,.7f),rust=Rgb(.78f,.36f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),jet=hit-born;
        c.Beats(formed:born+.55f,act:hit-.16f,settle:hit+.1f,end:hit+1.25f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        Ground(s,W(c.Centre-dir*.95f),Math.Min(7,c.Spread*1.7f),main,light,false,jet+1.2f);
        var seats=new List<Vector3>();
        int n=0;
        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            var seat=W(Places[m]-dir*1.05f);
            seats.Add(seat);
            float size=n%2==0?1:.86f,start=.05f*n;
            var rise=K9Rise(s,$"Rise {m}",seat,2,start,.3f,jet+.7f,.35f);
            Piece R(Piece p)=>On(p,rise);
            R(s.Ovoid($"Mound {m}",seat+SZ*.1f,SZ,2.3f*size,.7f,shade,Surface.Masonry));
            for(int k=0;k<6;k++){
                float a=k*MathF.Tau/6+n;
                var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var plate=R(s.Limb($"Plate {m}/{k}",seat+o*(.68f*size),seat+o*(.3f*size)+SZ*(1.35f*size),.62f*size,k%2==0?chalk:shade,Surface.Masonry,kind:Shape.Cone));
                plate.Segments=6;plate.StartAt=start+.03f*k;
                // The wall plates part a little as it opens.
                float open=jet-.3f-plate.StartAt;
                plate.Hinge=new Vector3(-o.Y,o.X,0);
                plate.Turn.AddRange([(0,0),(open,0),(open+.16f,11),(open+.9f,11),(open+1.05f,0)]);
            }
            R(s.Add($"Collar {m}",Shape.Torus,seat+SZ*.16f,1.5f*size,1.5f*size,rust,Surface.Bronze)).Thickness=.12f;
            var mouth=seat+SZ*(1.2f*size);
            R(s.Ovoid($"Throat {m}",mouth-SZ*.25f,SZ,.62f*size,.5f,anemone,Surface.Plasma));
            for(int side=-1;side<=1;side+=2){
                var lid=R(s.Limb($"Lid {m}/{side}",mouth+new Vector3(side*.26f*size,0,-.05f),mouth+new Vector3(side*.02f,0,.36f*size),.38f*size,rust,Surface.Bronze,kind:Shape.Cone));
                lid.Segments=6;lid.Hinge=SY;
                float lift=jet-.3f-lid.StartAt;
                lid.Turn.AddRange([(0,0),(lift,0),(lift+.18f,side*50),(lift+.7f,side*50),(lift+.85f,0)]);
            }
            var fan=s.Light($"Tentacles {m}",mouth+SZ*.2f,1.5f*size,anemone,Surface.Corona,.75f);
            Brief(fan,jet-.3f,.9f,.4f);
            var aim=foe+SZ;
            Brief(s.Streak($"Jet {m}",mouth,aim,.7f,light,.95f),jet-.06f,.34f,.5f);
            Brief(s.Streak($"Jet core {m}",mouth,aim,.28f,Colors.White.Lerp(light,.4f),.9f),jet-.05f,.24f,.5f).Lavish=true;
            Brief(s.Light($"Spray {m}",aim,2.4f,light,Surface.Starburst,.9f),jet-.02f,.28f,.3f);
            Brief(s.Floor($"Wash {m}",foe+SZ*.1f,3,main,Surface.Wave,.85f),jet,.5f,.15f);
            n++;
        }
        // One plate for each of the caster's side, thrown from the ridge to stand in front of them.
        var toward=c.Facing.Normalized();
        float turn=Mathf.RadToDeg(MathF.Atan2(-toward.Z,toward.X))+90;
        int sent=0;
        foreach(int ally in Places.Keys.Where(id=>(id<0)==c.Who.Enemy).Take(5).ToList()){
            var from=seats[sent%seats.Count]+SZ*1.1f;
            var post=W(Places[ally]+toward*1.05f);
            float leave=jet+.1f+.04f*sent;
            var ward=s.Add($"Ward plate {ally}",Shape.FacetedBlade,from,1,1.5f,chalk,Surface.Masonry,new(0,0,turn));
            Arc(ward,from,post+SZ*.74f,2.2f,10);
            ward.StartAt=leave;ward.Duration=.42f;ward.SwingDegrees=360;
            var edge=s.Add($"Ward rim {ally}",Shape.Torus,post+SZ*.1f,1.1f,1.1f,rust,Surface.Bronze);
            edge.Thickness=.14f;edge.StartAt=leave+.42f;edge.Lavish=true;
            var glow=s.Light($"Ward glow {ally}",post+SZ*.8f,1.9f,anemone,Surface.Corona,.6f);
            glow.StartAt=leave+.42f;glow.FadeIn=.12f;
            Brief(s.Floor($"Guarded {ally}",W(Places[ally])+SZ*.09f,2.6f,main,Surface.Wave,.8f),leave+.42f,.5f,.3f);
            sent++;
        }
        s.Lasts(jet+1.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,32,true);
        Quake(c,born+.06f,.07f,.35f);
        return hit-.25f;
    }

    // ── Reef Crab · Shear · mooring bollards (Dark) ──────────────────────────
    // Two obsidian bollards rise either side of the target with a wine-rusted
    // chain drawn taut across it. The crab snips the chain and both ends whip
    // back through the target.
    float F25Shear(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color obsidian=Rgb(.08f,.07f,.11f),glass=Rgb(.17f,.13f,.23f),wine=Rgb(.44f,.08f,.14f),rust=Rgb(.3f,.05f,.1f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),snip=hit-born;
        foreach(int m in c.Marks){
            float waist=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.5f,.7f,1.15f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            const float wide=1.75f,front=-.38f;
            Ground(s,Vector3.Zero,4.2f,main,light,false,snip+1);
            for(int side=-1;side<=1;side+=2){
                var foot=new Vector3(0,side*wide,0);
                float up=.04f*(side+1);
                var rise=K9Rise(s,$"Rise {side}",foot,2,up,.24f,snip+.6f,.3f);
                Piece R(Piece p)=>On(p,rise);
                R(s.Limb($"Bollard {side}",foot-SZ*.2f,foot+SZ*(waist+.25f),.62f,obsidian,Surface.Runestone)).Segments=10;
                R(s.Ovoid($"Cap {side}",foot+SZ*(waist+.38f),SZ,.86f,.42f,glass,Surface.Runestone));
                R(s.Add($"Collar {side}",Shape.Torus,foot+SZ*(waist-.02f),.72f,.72f,wine,Surface.Bronze)).Thickness=.14f;
                R(s.Add($"Foot ring {side}",Shape.Torus,foot+SZ*.1f,.9f,.9f,glass,Surface.Runestone)).Thickness=.16f;
                R(s.Light($"Fel lamp {side}",foot+SZ*(waist+.66f),.8f,fel,Surface.Spark,.9f));
                // This bollard's half of the chain. When it is cut it whips round the bollard and through the target.
                var post=foot+SZ*waist;
                var whip=R(s.Hub($"Whip {side}",post));
                whip.Hinge=SZ;
                whip.Turn.AddRange([(0,0),(snip,0),(snip+.11f,side*74),(snip+.26f,side*58),(snip+.5f,side*66)]);
                var inner=post-new Vector3(0,side*.34f,0);
                var middle=new Vector3(front,0,waist);
                for(int k=0;k<6;k++){
                    var at=inner.Lerp(middle,(k+.5f)/6);
                    var link=On(s.Add($"Link {side}/{k}",Shape.Torus,at,.36f,.36f,k%2==0?wine:rust,Surface.Bronze,k%2==0?default:new Vector3(0,90,0)),whip);
                    link.Thickness=.28f;link.Segments=12;link.StartAt=.26f+.03f*k;
                }
                var cut=On(s.Light($"Cut end {side}",middle,.7f,fel,Surface.Spark,.9f),whip);
                cut.StartAt=snip;
                Brief(s.Streak($"Lash {side}",new(-.5f,side*.9f,waist+.12f),new(.7f,-side*.5f,waist-.1f),.6f,side<0?Rgb(.85f,.16f,.28f):fel,.9f),snip+.05f+.03f*(side+1),.3f,.5f);
            }
            Brief(s.Light("Taut",new(front,0,waist),1.6f,fel,Surface.Starburst,.8f),snip-.36f,.2f,.3f);
            Brief(s.Light("Snip",new(front,0,waist),2.6f,Colors.White.Lerp(fel,.5f),Surface.Starburst,1),snip-.02f,.24f,.3f);
            Brief(s.Light("Sheared",new(0,0,waist),3.2f,light,Surface.Starburst,.95f),snip+.07f,.28f,.3f);
            Brief(s.Floor("Ring",new(0,0,.14f),4,main,Surface.Wave,.9f),snip+.07f,.5f,.15f);
            s.Lasts(snip+.95f);
            var crack=c.Stage(hit+.07f,Places[m],Heading(c.Line),.55f);
            Fissures(crack,main,light);
            crack.Lasts(1.1f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,34,true);
        Quake(c,hit+.07f,.13f,.3f);
        return hit;
    }

    // ── Stone Basilisk · Stone Lick · forked stone tongue ────────────────────
    // A long forked tongue of jointed stone darts from the basilisk's mouth,
    // taps the target and snaps back. Lichen is left where it touched.
    float F26StoneLick(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.36f,.42f,.52f),dark=Rgb(.24f,.28f,.38f),lichen=Rgb(.66f,.78f,.2f),quartz=Rgb(.86f,.5f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),tap=hit-born;
        c.Beats(formed:hit-.2f,act:hit-.16f,settle:hit+.06f,end:hit+.6f);
        float high=Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,1.4f)*.5f,.45f,1);
        foreach(int m in c.Marks){
            var lane=Places[m]-c.Source;lane.Y=0;
            float reach=Math.Max(1.6f,lane.Length()-.45f);
            var s=c.Stage(born,c.Source,Heading(lane));
            var mouth=new Vector3(.55f,0,high);
            // It telescopes: the whole tongue is squeezed back into the mouth, let out to the target and drawn in again.
            var tongue=s.Hub("Tongue",mouth);
            tongue.Animate=(carrier,seconds)=>{
                float paid=Mathf.SmoothStep(.08f,tap,seconds)*(1-Mathf.SmoothStep(tap+.06f,tap+.28f,seconds));
                carrier.Node.Basis=new Basis(SX*Math.Max(.02f,paid),SY,SZ);
            };
            float span=reach-mouth.X;
            int joints=Math.Clamp((int)(span/.7f),3,10);
            float each=span/joints;
            for(int i=0;i<joints;i++){
                float x=mouth.X+each*i,width=.24f-.1f*i/joints;
                On(s.Limb($"Joint {i}",new(x,0,high),new(x+each*.9f,0,high),width,i%2==0?granite:dark,Surface.Runestone),tongue).StartAt=.08f;
                if(i==0)continue;
                var knuckle=On(s.Ovoid($"Knuckle {i}",new(x-each*.05f,0,high),SX,width+.07f,width+.07f,quartz,Surface.Plasma),tongue);
                knuckle.StartAt=.08f;knuckle.Lavish=i%2==0;
            }
            for(int side=-1;side<=1;side+=2)
                On(s.Limb($"Fork {side}",new(reach-.05f,0,high),new(reach+.4f,side*.2f,high),.14f,granite,Surface.Runestone,kind:Shape.Cone),tongue).StartAt=.08f;
            s.Lasts(tap+.32f);

            var mark=c.Stage(hit,Places[m],Heading(lane));
            Brief(mark.Light("Tap",new(-.3f,0,high),1.5f,light,Surface.Starburst,.9f),-.02f,.2f,.3f);
            Brief(mark.Floor("Ring",new(0,0,.09f),2.2f,main,Surface.Wave,.8f),0,.36f,.2f);
            var bloom=mark.Light("Lichen bloom",new(-.25f,0,high),1.1f,lichen,Surface.Smoke,.7f);
            Brief(bloom,.03f,.55f,.3f);
            for(int i=0;i<4;i++){
                float a=i*1.7f+.4f,far=.35f+.12f*i;
                var rosette=mark.Ovoid($"Lichen {i}",new(-.2f+far*MathF.Cos(a),far*MathF.Sin(a),.06f),SZ,.3f+.05f*(i%2),.08f,lichen,Surface.Plasma);
                Brief(rosette,.05f+.04f*i,.5f,.2f);rosette.FadeOut=.12f;rosette.Lavish=i>1;
            }
            var chip=mark.Add("Quartz chip",Shape.FacetedBlade,default,.14f,.3f,quartz,Surface.Plasma,new(30,20,0));
            Arc(chip,new(-.3f,0,high),new(-.9f,.5f,.1f),.5f,6);
            Brief(chip,0,.4f);chip.SwingDegrees=300;chip.Lavish=true;
            mark.Lasts(.62f);
        }
        return hit-.18f;
    }

    // ── Stone Basilisk · Stone Lull · petrified chain canopy ─────────────────
    // Four stalagmites rise at the corners of the enemy group and stone chains
    // swing up between them and cross. The canopy sags, lowers onto the foes
    // and sifts grey dust over them.
    float F26StoneLull(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.36f,.41f,.52f),dark=Rgb(.24f,.27f,.36f),rust=Rgb(.76f,.36f,.12f),dust=Rgb(.62f,.78f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),lower=hit-born;
        c.Beats(formed:born+.52f,act:hit-.22f,settle:hit+.1f,end:hit+.95f);
        float half=Math.Clamp(c.Spread*.72f,1.7f,3.1f);
        const float top=2.5f,hook=2;
        var s=c.Stage(born,c.Centre);
        Ground(s,Vector3.Zero,2*half+1.4f,main,light,false,lower+1);
        Vector3[] corners=[new(half,half,0),new(-half,half,0),new(-half,-half,0),new(half,-half,0)];
        for(int i=0;i<4;i++){
            var rise=K9Rise(s,$"Rise {i}",corners[i],top+.5f,.04f*i,.26f,lower+.55f,.3f);
            On(s.Limb($"Stalagmite {i}",corners[i]-SZ*.2f,corners[i]+SZ*top,.8f,i%2==0?granite:dark,Surface.Runestone,kind:Shape.Cone),rise).Segments=7;
            var spur=On(s.Limb($"Spur {i}",corners[i]+new Vector3(.25f,-.1f,-.1f),corners[i]+new Vector3(.34f,-.16f,1.1f),.42f,dark,Surface.Runestone,kind:Shape.Cone),rise);
            spur.Segments=6;spur.Lavish=i%2==1;
            On(s.Add($"Staple {i}",Shape.Torus,corners[i]+SZ*hook,.4f,.4f,rust,Surface.Bronze),rise).Thickness=.22f;
        }
        // Two chains on the diagonals. Each link lifts off the floor to hang, then the whole canopy sags onto the foes.
        for(int d=0;d<2;d++){
            Vector3 a=corners[d]+SZ*hook,b=corners[d+2]+SZ*hook;
            for(int k=0;k<9;k++){
                float t=(k+.5f)/9,sag=4*t*(1-t),up=.3f+.03f*Math.Abs(k-4);
                var flat=a.Lerp(b,t);
                Vector3 hung=flat-SZ*(.25f*sag),low=flat-SZ*(1.05f*sag),floor=flat with{Z=.12f};
                var link=s.Add($"Link {d}/{k}",Shape.Torus,hung,.46f,.46f,k%2==0?granite:dark,Surface.Runestone,k%2==0?default:new Vector3(90,0,45+90*d));
                link.Thickness=.3f;link.Segments=10;link.StartAt=up;
                link.Path.AddRange([floor,hung,hung,low,low]);
                link.PathAt.AddRange([0,.22f,lower-.24f-up,lower-.02f-up,lower+.6f-up]);
                if(k%3==1){
                    var pin=s.Add($"Pin {d}/{k}",Shape.Torus,hung,.3f,.3f,rust,Surface.Bronze,new Vector3(90,0,45+90*d));
                    pin.Thickness=.3f;pin.StartAt=up;pin.Lavish=true;
                    pin.Path.AddRange(link.Path);pin.PathAt.AddRange(link.PathAt);
                }
            }
        }
        Brief(s.Light("Settle",new(0,0,1.2f),2*half+1,light,Surface.Starburst,.7f),lower-.03f,.3f,.4f);
        foreach(int m in c.Marks){
            var at=W(Places[m]-c.Centre);
            var fall=s.Light($"Dust {m}",at+SZ*1.9f,2.1f,dust,Surface.Smoke,.5f);
            Brief(fall,lower-.05f,.7f,.6f);fall.Travel=-SZ*1.3f;
            for(int j=0;j<3;j++){
                var sift=s.Streak($"Sift {m}/{j}",at+new Vector3(.3f*(j-1),.25f*(1-j),.5f),at+new Vector3(.3f*(j-1),.25f*(1-j),1.9f),.16f,dust,.6f);
                Brief(sift,lower+.05f*j,.4f);sift.Lavish=j>0;
            }
            Brief(s.Floor($"Hush {m}",at+SZ*.09f,2.6f,main,Surface.Wave,.7f),lower,.6f,.3f);
        }
        s.Lasts(lower+.9f);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.3f;
    }

    // ── Stone Basilisk · Stone Spit · stone mortar ───────────────────────────
    // A squat mortar carved as a lizard's open mouth rises beside the basilisk
    // and tips back. It jerks forward and fires gravel that chips a plate off
    // the target, and the plate shatters on the floor.
    float F26StoneSpit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sandstone=Rgb(.6f,.47f,.3f),shade=Rgb(.44f,.33f,.22f),moss=Rgb(.3f,.55f,.2f),slate=Rgb(.42f,.36f,.62f),tooth=Rgb(.6f,.57f,.48f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),fire=hit-born-.22f;
        c.Beats(formed:born+.36f,act:born+fire-.08f,settle:hit+.1f,end:hit+.9f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.7f,1.3f,dir);
        foreach(int m in c.Marks){
            var lane=Places[m]-seat;lane.Y=0;
            float reach=Math.Max(1.5f,lane.Length());
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.55f,.6f,1.2f);
            var s=c.Stage(born,seat,Heading(lane));
            Ground(s,Vector3.Zero,2.2f,main,light,false,fire+1.1f);
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.2f,0,.24f,fire+.75f,.3f);
            Piece R(Piece p)=>On(p,rise);
            R(s.Limb("Plinth",new(0,0,-.2f),new(0,0,.42f),1.25f,shade,Surface.Masonry)).Segments=8;
            R(s.Ovoid("Moss",new(-.3f,.38f,.42f),SZ,.6f,.16f,moss,Surface.Plasma));
            R(s.Ovoid("Moss 2",new(.25f,-.45f,.38f),SZ,.45f,.14f,moss,Surface.Plasma)).Lavish=true;
            // The barrel is written pointing up and tipped toward the target. It rocks back, then throws forward to fire.
            var hinge=new Vector3(0,0,.6f);
            var barrel=R(s.Hub("Barrel",hinge));
            barrel.Hinge=SY;
            barrel.Turn.AddRange([(0,38),(.36f,38),(fire-.12f,20),(fire,54),(fire+.1f,44),(fire+.4f,40)]);
            Piece B(Piece p)=>On(p,barrel);
            B(s.Ovoid("Belly",hinge+SZ*.35f,SZ,1.05f,1.2f,sandstone,Surface.Masonry));
            B(s.Limb("Gullet",hinge+SZ*.5f,hinge+SZ*1.3f,.86f,sandstone,Surface.Masonry));
            B(s.Add("Lip",Shape.Torus,hinge+SZ*1.3f,.9f,.9f,shade,Surface.Masonry)).Thickness=.2f;
            B(s.Ovoid("Bore",hinge+SZ*1.26f,SZ,.64f,.2f,Rgb(.05f,.04f,.04f),Surface.Plain));
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+.3f;
                var root=hinge+new Vector3(.37f*MathF.Cos(a),.37f*MathF.Sin(a),1.32f);
                var fang=B(s.Limb($"Tooth {k}",root,root+new Vector3(.08f*MathF.Cos(a),.08f*MathF.Sin(a),.3f),.16f,tooth,Surface.Ivory,kind:Shape.Cone));
                fang.Segments=6;fang.StartAt=.1f+.03f*k;fang.Lavish=k%2==1;
            }
            // The back of the barrel is the lizard's brow: two eyes and a crest.
            for(int e=-1;e<=1;e+=2){
                B(s.Ovoid($"Eye {e}",hinge+new Vector3(-.4f,e*.27f,.98f),SX,.28f,.2f,slate,Surface.Plasma));
                B(s.Light($"Eye light {e}",hinge+new Vector3(-.5f,e*.27f,.98f),.4f,light,Surface.Spark,.8f)).Lavish=true;
            }
            for(int j=0;j<3;j++)
                B(s.Limb($"Crest {j}",hinge+new Vector3(-.46f,0,.3f+.26f*j),hinge+new Vector3(-.74f,0,.42f+.26f*j),.22f,moss,Surface.Plasma,kind:Shape.Cone)).Segments=6;
            var muzzle=hinge+new Vector3(MathF.Sin(.94f),0,MathF.Cos(.94f))*1.45f;
            Brief(s.Light("Report",muzzle,2.6f,light,Surface.Starburst,.95f),fire-.02f,.24f,.3f);
            var smoke=s.Light("Dust puff",muzzle,1.8f,Rgb(.5f,.45f,.4f),Surface.Smoke,.5f);
            Brief(smoke,fire,.6f,.5f);smoke.Travel=new Vector3(.5f,0,.6f);
            var aim=new Vector3(reach-.3f,0,chest);
            for(int i=0;i<7;i++){
                var stone=s.Add($"Gravel {i}",Shape.BevelBlock,muzzle,.2f+.05f*(i%3),.16f+.04f*(i%2),i%3==0?shade:sandstone,Surface.Masonry,new(i*47,20,i*83));
                Arc(stone,muzzle,aim+new Vector3(0,.22f*(i%3-1),.2f*(i%2)-.1f),.55f+.12f*(i%3),8);
                Brief(stone,fire+.012f*i,.2f+.004f*i);stone.FadeOut=.03f;stone.SwingDegrees=400;stone.Lavish=i>3;
            }
            s.Lasts(fire+1.1f);

            // At the target: the plate comes off, lands beside it and breaks.
            var chip=c.Stage(hit,Places[m],Heading(lane));
            Brief(chip.Light("Chip",new(-.3f,0,chest),2.2f,light,Surface.Starburst,.95f),-.02f,.24f,.3f);
            Brief(chip.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),0,.4f,.2f);
            var land=new Vector3(-1.2f,.8f,.12f);
            var plate=chip.Add("Plate",Shape.FacetedBlade,default,.7f,.95f,slate,Surface.Bronze,new(0,0,90));
            Arc(plate,new(-.35f,0,chest),land,1.1f,10);
            Brief(plate,0,.4f);plate.FadeOut=.02f;plate.SwingDegrees=420;
            Brief(chip.Light("Shatter",land,1.5f,light,Surface.Starburst,.85f),.38f,.2f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.2f;
                var shard=chip.Add($"Shard {i}",Shape.FacetedBlade,default,.2f,.34f,slate,Surface.Bronze,new(i*50,30,i*70));
                Arc(shard,land,land+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),-.04f),.35f,6);
                Brief(shard,.4f,.36f);shard.SwingDegrees=300;shard.Lavish=i>2;
            }
            chip.Lasts(.85f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,4);
        Scatter(fx,c.Pal,Up*.5f,0,.6f,20,true);
        Quake(c,born+fire,.05f,.15f);
        return born+fire-.1f;
    }

    // ── Stone Basilisk · Toxic Hide · scaled hide dome (Light) ───────────────
    // A dome of overlapping marble scales rises in the middle of the enemy. The
    // scales lift in a wave on their hinges and gold ichor seeps from under
    // them and runs to each foe.
    float F26ToxicHide(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.59f,.56f),veined=Rgb(.48f,.53f,.6f),gold=Rgb(1,.76f,.22f),sky=Rgb(.66f,.84f,1),under=Rgb(.5f,.36f,.12f),bright=Rgb(1,.94f,.7f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),seep=hit-born;
        c.Beats(formed:born+.42f,act:hit-.36f,settle:hit+.1f,end:hit+.95f);
        var seat=K9Open(c.Centre,1.7f,-K9Dir(c));
        var s=c.Stage(born,seat);
        const float round=1.25f,tall=1.05f;
        Ground(s,Vector3.Zero,3.4f,gold,bright,false,seep+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,tall+.5f,0,.3f,seep+.55f,.32f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Flesh",Vector3.Zero,SZ,2*round-.2f,2*tall-.2f,under,Surface.Plasma));
        var ichor=R(s.Ovoid("Ichor",Vector3.Zero,SZ,2*round-.08f,2*tall-.08f,gold,Surface.Plasma,.5f));
        ichor.StartAt=seep-.36f;ichor.FadeIn=.25f;ichor.UvScroll=new(.05f,.2f);
        var glow=R(s.Light("Under glow",SZ*.6f,3.6f,gold,Surface.Corona,.6f));
        glow.StartAt=seep-.36f;glow.FadeIn=.3f;
        (int Count,float Lat)[] rows=[(8,.2f),(6,.62f),(4,1.02f)];
        int index=0;
        foreach(var (count,lat) in rows)
            for(int k=0;k<count;k++){
                float lon=k*MathF.Tau/count+lat*2;
                var n=new Vector3(MathF.Cos(lat)*MathF.Cos(lon),MathF.Cos(lat)*MathF.Sin(lon),MathF.Sin(lat));
                var u=new Vector3(-MathF.Sin(lat)*MathF.Cos(lon),-MathF.Sin(lat)*MathF.Sin(lon),MathF.Cos(lat));
                var at=new Vector3(n.X*round,n.Y*round,n.Z*tall);
                float size=.84f-.12f*lat,wave=seep-.36f+.28f*k/count;
                // Each scale hangs from its upper edge and lifts outward as the wave passes round the dome.
                var flap=R(s.Hub($"Flap {index}",at+u*(size*.42f)));
                flap.Hinge=new Vector3(-MathF.Sin(lon),MathF.Cos(lon),0);
                flap.Turn.AddRange([(0,0),(wave,0),(wave+.1f,-34),(wave+.24f,-12),(seep+.25f,-22),(seep+.5f,0)]);
                var scale=On(s.Ovoid($"Scale {index}",at+n*.04f,n,size,.1f,index%2==0?marble:veined,Surface.Ivory),flap);
                scale.StartAt=.05f+.012f*index;
                index++;
            }
        R(s.Ovoid("Crown",new(0,0,tall),SZ,.7f,.2f,marble,Surface.Ivory));
        foreach(int m in c.Marks){
            var foe=W(Places[m]-seat);
            var flat=new Vector3(foe.X,foe.Y,0);
            float far=flat.Length();
            if(far>round+.4f){
                var from=flat/far*(round+.1f)+SZ*.08f;
                var run=s.Streak($"Ichor run {m}",from,flat+SZ*.08f,.42f,gold,.85f);
                run.StartAt=seep-.3f;run.FadeIn=.28f;
                var bead=s.Light($"Ichor bead {m}",from,.6f,bright,Surface.Spark,1);
                bead.Path.AddRange([from,flat+SZ*.08f]);
                Brief(bead,seep-.3f,.3f);bead.FadeOut=.04f;
            }
            var pool=s.Floor($"Pool {m}",flat+SZ*.08f,2.2f,gold,Surface.Stud,.55f);
            pool.StartAt=seep-.05f;pool.FadeIn=.15f;
            Brief(s.Floor($"Taint ring {m}",flat+SZ*.11f,3,sky,Surface.Wave,.8f),seep,.5f,.2f);
            Brief(s.Light($"Sting {m}",flat+SZ,2,bright,Surface.Starburst,.85f),seep-.02f,.26f,.3f);
            var haze=s.Light($"Haze {m}",flat+SZ*.7f,2.3f,sky,Surface.Smoke,.45f);
            Brief(haze,seep,.8f,.6f);haze.Travel=SZ*.8f;haze.Lavish=true;
        }
        s.Lasts(seep+.92f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,3);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.3f;
    }

    // ── Stone Basilisk · Calcify · travertine terraces ───────────────────────
    // A tide of pale flowstone creeps along the floor from the basilisk and
    // climbs each foe's legs in stepped rims. A yellow light runs back along it
    // to the basilisk and the terraces crack off.
    float F26Calcify(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cream=Rgb(.6f,.56f,.45f),shade=Rgb(.46f,.42f,.34f),teal=Rgb(.16f,.62f,.58f),rust=Rgb(.76f,.36f,.12f),yellow=Rgb(1,.86f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),grip=hit-born,crack=grip+.62f;
        c.Beats(formed:hit-.36f,act:hit-.3f,settle:hit+.1f,end:hit+1.25f);
        var s=c.Stage(born,Vector3.Zero);
        var source=W(c.Source);
        // An apron of flowstone spreads at the basilisk's feet first.
        var apron=s.Ovoid("Apron",source+SZ*.04f,SZ,2.6f,.16f,cream,Surface.Ivory);
        Brief(apron,0,crack+.2f);apron.FadeOut=.12f;apron.Sizes.AddRange([(0,.2f),(.3f,1)]);
        var spring=s.Floor("Spring",source+SZ*.13f,3.2f,teal,Surface.Stud,.4f);
        Brief(spring,.1f,crack);spring.FadeIn=.3f;
        int n=0;
        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            var lane=foe-source;lane.Z=0;
            float far=Math.Max(.5f,lane.Length());
            var o=lane/far;
            var across=new Vector3(-o.Y,o.X,0);
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,.85f,1.5f);
            // The tide: lobes laid one after another from the apron to the foe.
            int lobes=Math.Clamp((int)(far/1.25f),2,6);
            for(int i=0;i<lobes;i++){
                float t=(i+1f)/(lobes+1),start=.12f+(grip-.46f)*t;
                var at=source+o*(far*t)+across*(.22f*MathF.Sin(i*2.1f+n))+SZ*.05f;
                var lobe=s.Ovoid($"Lobe {m}/{i}",at,SZ,1.5f+.25f*MathF.Sin(i*1.7f),.14f,i%2==0?cream:shade,Surface.Ivory);
                Brief(lobe,start,crack+.15f-start);lobe.FadeOut=.12f;lobe.Sizes.AddRange([(0,.15f),(.22f,1)]);
                lobe.Lavish=i%2==1&&lobes>3;
                if(i%2==1)continue;
                var wet=s.Floor($"Wet {m}/{i}",at+SZ*.1f,1.3f,teal,Surface.Stud,.45f);
                Brief(wet,start+.1f,crack-start);wet.FadeIn=.2f;wet.Lavish=true;
            }
            // Three stepped rims climb the legs.
            for(int j=0;j<3;j++){
                float r=(1.15f-.24f*j)*girth,z=.1f+.3f*j,start=grip-.3f+.09f*j;
                var rim=s.Limb($"Terrace {m}/{j}",foe+SZ*(z-.14f),foe+SZ*(z+.14f),2*r,j%2==0?cream:shade,Surface.Ivory);
                rim.Segments=14;
                Brief(rim,start,crack-start);rim.FadeOut=.06f;rim.Sizes.AddRange([(0,.4f),(.12f,1)]);
                var lip=s.Add($"Lip {m}/{j}",Shape.Torus,foe+SZ*(z+.14f),2*r,2*r,rust,Surface.Bronze);
                lip.Thickness=.07f;lip.Segments=20;
                Brief(lip,start+.05f,crack-start-.05f);lip.FadeOut=.06f;lip.Lavish=j==1;
                var basin=s.Floor($"Basin {m}/{j}",foe+SZ*(z+.17f),2*r-.1f,teal,Surface.Stud,.5f);
                Brief(basin,start+.07f,crack-start-.07f);basin.Lavish=j<2;
            }
            Brief(s.Light($"Set {m}",foe+SZ*.9f,2.4f,light,Surface.Starburst,.9f),grip-.02f,.28f,.3f);
            Brief(s.Floor($"Ring {m}",foe+SZ*.1f,3.4f,main,Surface.Wave,.85f),grip,.5f,.2f);
            // What was taken runs home along the stone.
            var mote=s.Light($"Stolen {m}",foe+SZ*.9f,.9f,yellow,Surface.Spark,1);
            mote.Path.AddRange([foe+SZ*.9f,foe+o*-.9f+SZ*.15f,source+SZ*.15f,source+SZ*.8f]);
            mote.PathAt.AddRange([0,.08f,.4f,.46f]);
            Brief(mote,grip+.06f+.03f*n,.48f);mote.FadeOut=.05f;
            Brief(s.Streak($"Trail {m}",foe+SZ*.12f,source+SZ*.12f,.36f,yellow,.6f),grip+.1f+.03f*n,.42f).Lavish=true;
            // The terraces crack off.
            Brief(s.Floor($"Crack {m}",foe+SZ*.11f,3,light,Surface.Fracture,.9f),crack,.45f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+n;
                var shard=s.Add($"Rim shard {m}/{i}",Shape.BevelBlock,default,.4f,.2f,i==1?rust:cream,Surface.Ivory,new(i*50,20,i*80));
                Arc(shard,foe+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.5f),foe+new Vector3(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.1f),.6f,6);
                Brief(shard,crack+.01f*i,.4f);shard.SwingDegrees=300;shard.Lavish=i>0;
            }
            n++;
        }
        Brief(s.Light("Taken",source+SZ*.8f,2.2f,yellow,Surface.Starburst,.8f),grip+.5f,.3f,.3f);
        s.Lasts(grip+1.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Quake(c,hit,.06f,.3f);Quake(c,born+crack,.05f,.2f);
        return born+.12f;
    }
}
