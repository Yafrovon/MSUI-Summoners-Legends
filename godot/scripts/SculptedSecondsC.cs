using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Second skills shared by rule across families and elements: bell, beacon,
// bramble, hourglass, catapult and cauldron. Each object keeps its own colours.
// Only its light takes the caster's palette. Times are 1x turn seconds and are
// derived from the hit, so a different beat still lands every piece on contact.
public partial class Valley
{
    static Sculptor[] SecondsCTable()=>[
        new("rule:Bash","bell",(v,c)=>v.SculptBash(c),.18f,CastMode.Close),
        new("rule:Mark","beacon",(v,c)=>v.SculptMark(c),.05f),
        new("rule:Rip","bramble",(v,c)=>v.SculptRip(c),.12f,CastMode.Close),
        new("rule:Drain","hourglass",(v,c)=>v.SculptDrain(c),.05f),
        new("rule:Volley","catapult",(v,c)=>v.SculptVolley(c),.16f),
        new("rule:Plague","cauldron",(v,c)=>v.SculptPlague(c),.05f)];

    // A clear place to stand a prop. Tries each offset ahead of and across from an
    // anchor and takes the first that keeps its distance from every unit, or the
    // roomiest when none does.
    Vector3 SecondsCSpot(Casting c,Vector3 anchor,Vector3 forward,float clearance,params (float Ahead,float Across)[] tries)
    {
        forward.Y=0;
        forward=forward.LengthSquared()<.01f?c.Facing:forward.Normalized();
        var side=Vector3.Up.Cross(forward);
        var best=anchor+forward*tries[0].Ahead+side*tries[0].Across;
        float room=-1;
        foreach(var (ahead,across) in tries){
            var at=anchor+forward*ahead+side*across;
            float nearest=Places.Values.Min(p=>p.DistanceTo(at));
            if(nearest>=clearance)return at;
            if(nearest>room){room=nearest;best=at;}
        }
        return best;
    }

    // ── Bash · bell ──────────────────────────────────────────────────────────
    // As the blow lands a bronze bell drops over the victim, rocks on its lip
    // while it tolls, lifts away and leaves stars turning over a dazed head.
    float SculptBash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.78f,.54f,.24f),worn=Rgb(.4f,.27f,.13f),iron=Rgb(.16f,.15f,.17f);
        float hit=c.Contact;
        // Seconds after the stage starts. The bell lands on the hit.
        const float hang=.25f,drop=.34f,rung=.5f,lift=.26f,gone=drop+rung+lift;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/1.9f,1f,1.6f);
            var s=c.Stage(hit-drop,Places[m],Heading(c.Line),girth);
            var shade=s.Floor("Bell shadow",new(0,0,.05f),3.4f,Rgb(.02f,.02f,.02f),Surface.Veil,.7f);
            shade.Blend=Blend.Alpha;shade.FadeIn=.2f;
            var bell=s.Hub("Bell",Vector3.Zero);
            var above=SZ*3.3f;
            bell.Path.AddRange([above,above,Vector3.Zero,Vector3.Zero,SZ*2.9f]);
            bell.PathAt.AddRange([0,hang,drop,drop+rung,gone]);
            bell.GrowFrom=.3f;bell.Duration=.16f;
            // It rocks on its lip as it rings, a little less each swing.
            bell.Hinge=SX;
            bell.Turn.AddRange([(0,0),(drop,0),(drop+.05f,8),(drop+.14f,-6),(drop+.23f,4.5f),(drop+.32f,-3),(drop+.41f,1.5f),(drop+.5f,0)]);
            Piece B(Piece p){On(p,bell);p.EndAtDuration=true;p.Duration=gone-p.StartAt;p.FadeOut=p.Blend==Blend.Solid?.08f:.14f;return p;}
            // A flared skirt, a straight waist and a domed shoulder make the profile.
            B(s.Add("Flare",Shape.Cone,new(0,0,1.69f),2.5f,2.78f,bronze,Surface.Bronze)).Segments=28;
            B(s.Add("Waist",Shape.Cylinder,new(0,0,1.58f),1.62f,1.35f,bronze,Surface.Bronze)).Segments=24;
            B(s.Ovoid("Shoulder",new(0,0,2.25f),SZ,1.62f,1.1f,bronze,Surface.Bronze));
            var lip=B(s.Add("Lip",Shape.Torus,new(0,0,.32f),2.5f,2.5f,worn,Surface.Bronze));
            lip.Thickness=.12f;lip.Segments=28;
            var low=B(s.Add("Low band",Shape.Torus,new(0,0,.8f),2.12f,2.12f,worn,Surface.Bronze));
            low.Thickness=.05f;low.Segments=28;
            var high=B(s.Add("High band",Shape.Torus,new(0,0,1.95f),1.66f,1.66f,worn,Surface.Bronze));
            high.Thickness=.06f;high.Segments=24;
            B(s.Add("Crown",Shape.Cylinder,new(0,0,2.92f),.52f,.34f,worn,Surface.Bronze));
            var loop=B(s.Add("Crown loop",Shape.Torus,new(0,0,3.3f),.5f,.5f,iron,Surface.Runestone,new(90,0,0)));
            loop.Thickness=.28f;loop.Segments=14;
            var script=B(s.Add("Inscription",Shape.Torus,new(0,0,1.4f),1.68f,1.68f,main,Surface.Plain,default,.7f));
            script.Thickness=.04f;script.Segments=24;
            // The clapper swings against the rocking of the bell.
            var clapper=B(s.Hub("Clapper",new(0,0,2.1f)));
            clapper.Hinge=SX;
            clapper.Turn.AddRange([(0,0),(drop,0),(drop+.05f,-22),(drop+.14f,18),(drop+.23f,-13),(drop+.32f,8),(drop+.41f,-4),(drop+.5f,0)]);
            On(B(s.Limb("Clapper rod",new(0,0,2.1f),new(0,0,.34f),.09f,iron,Surface.Runestone)),clapper);
            On(B(s.Ovoid("Clapper ball",new(0,0,.2f),SZ,.42f,.42f,iron,Surface.Runestone)),clapper);
            // The landing and three tolls.
            Brief(s.Light("Clang",new(0,0,1.6f),4,light,Surface.Starburst,.95f),drop-.01f,.28f,.3f);
            Brief(s.Floor("Clang ring",new(0,0,.12f),4.2f,main,Surface.Wave,.9f),drop,.5f,.2f);
            Brief(s.Floor("Dent",new(0,0,.09f),3.2f,light,Surface.Fracture,.8f),drop,.8f);
            for(int i=0;i<3;i++){
                var toll=s.Add($"Toll {i}",Shape.Torus,new(0,0,.5f+.75f*i),2.6f,2.6f,i==1?light:main,Surface.Plain,default,.7f);
                toll.Thickness=.035f;toll.Segments=32;
                Brief(toll,drop+.02f+.09f*i,.5f,.6f);toll.GrowTo=2.1f;toll.Lavish=i==2;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var dust=s.Light($"Dust {i}",new(1.4f*MathF.Cos(a),1.4f*MathF.Sin(a),.35f),1.7f,Rgb(.55f,.5f,.45f),Surface.Smoke,.5f);
                Brief(dust,drop+.02f*i,.7f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i%2==1;
            }
            s.Lasts(drop+rung+lift+.1f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*1.3f,0,.35f,4);
            Scatter(fx,c.Pal,Up*.2f,0,.6f,18,true);
        }
        return hit;
    }

    // ── Mark · beacon ────────────────────────────────────────────────────────
    // An iron brazier rises on its tripod beside the caster and catches. Its
    // fire flares, and a toothed target burns in under every foe, each with a
    // pointer of light back toward the flame it must answer.
    float SculptMark(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.15f,.14f,.16f),rust=Rgb(.3f,.2f,.16f),coal=Rgb(.5f,.12f,.05f),fire=Rgb(1,.58f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),flare=hit-.12f-born,lit=hit-born;
        c.Beats(born+.34f,hit-.12f,hit+.1f,hit+1.15f);
        var spot=SecondsCSpot(c,c.Source,c.Facing,1.5f,(2.3f,0),(2.3f,1.3f),(2.3f,-1.3f),(3.2f,0),(3.2f,1.4f),(3.2f,-1.4f),(1.8f,2),(1.8f,-2),(4,0));
        const float size=1.25f;
        var s=c.Stage(born,spot,Heading(c.Facing),size);
        float gone=lit+.82f;
        Ground(s,Vector3.Zero,2.1f,main,light,false,gone+.3f);
        var rise=s.Hub("Rise",Vector3.Zero);
        rise.Path.AddRange([-SZ*2.4f,Vector3.Zero,Vector3.Zero,-SZ*2.6f]);
        rise.PathAt.AddRange([.02f,.24f,lit+.5f,gone]);
        Piece R(Piece p)=>On(p,rise);
        var collar=new Vector3(0,0,1.3f);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            var out3=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            R(s.Limb($"Leg {i}",out3*.72f,collar+out3*.12f,.11f,iron,Surface.Runestone)).StartAt=.02f+.03f*i;
            R(s.Ovoid($"Foot {i}",out3*.74f+SZ*.06f,SZ,.24f,.14f,rust,Surface.Runestone)).StartAt=.02f+.03f*i;
        }
        var brace=R(s.Add("Brace",Shape.Torus,new(0,0,.62f),.8f,.8f,rust,Surface.Runestone));
        brace.Thickness=.08f;brace.Segments=18;
        var neck=R(s.Add("Collar",Shape.Torus,collar,.34f,.34f,iron,Surface.Runestone));
        neck.Thickness=.32f;neck.Segments=12;
        // An upturned cone makes the fire bowl. Straps, a rim and two ring handles dress it.
        var bowl=R(s.Add("Bowl",Shape.Cone,new(0,0,1.62f),1.5f,.72f,iron,Surface.Runestone,new(180,0,0)));
        bowl.Segments=24;bowl.StartAt=.08f;
        var rim=R(s.Add("Rim",Shape.Torus,new(0,0,1.98f),1.5f,1.5f,rust,Surface.Runestone));
        rim.Thickness=.07f;rim.Segments=28;rim.StartAt=.1f;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var out6=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            R(s.Limb($"Strap {i}",out6*.1f+SZ*1.3f,out6*.76f+SZ*1.98f,.05f,rust,Surface.Runestone)).StartAt=.1f+.02f*i;
            var ember=R(s.Ovoid($"Coal {i}",out6*.38f+SZ*2.0f,SZ,.34f,.26f,coal,Surface.Plasma));
            ember.StartAt=.14f+.02f*i;ember.UvScroll=new(.05f,.1f);
        }
        R(s.Ovoid("Coal heap",new(0,0,2.06f),SZ,.42f,.3f,coal,Surface.Plasma)).StartAt=.2f;
        for(int side=-1;side<=1;side+=2){
            var ring=R(s.Add($"Handle {side}",Shape.Torus,new(0,side*.82f,1.88f),.28f,.28f,iron,Surface.Runestone,new(90,0,0)));
            ring.Thickness=.2f;ring.Segments=12;ring.StartAt=.12f;
        }
        // The fire: an ember bed, two tongues that leap at the flare and flickering licks.
        var bed=R(s.Light("Ember bed",new(0,0,2.06f),1.5f,fire,Surface.Spark,.8f));
        bed.StartAt=.26f;bed.FadeIn=.15f;
        var flame=R(s.Light("Flame",new(0,0,2.78f),1.7f,fire,Surface.Flame,.95f));
        flame.StartAt=.3f;flame.FadeIn=.15f;flame.Sparks=(fire,30,2.2f,1.5f);
        var heart=R(s.Light("Flame heart",new(0,0,2.56f),1.1f,light,Surface.Flame,.9f));
        heart.StartAt=.32f;heart.FadeIn=.15f;
        foreach(var tongue in new[]{flame,heart})
            tongue.Sizes.AddRange([(0,.55f),(.2f,1),(flare-.32f,1.05f),(flare-.3f+.38f,2.1f),(flare-.3f+.75f,1.25f)]);
        for(int i=0;i<2;i++){
            var lick=R(s.Light($"Lick {i}",new(.28f*(i*2-1),.1f,2.5f),.9f,i==0?fire:Colors.White.Lerp(fire,.5f),Surface.Flame,.85f));
            lick.StartAt=.34f;lick.FlashEvery=.19f+.05f*i;lick.FlashOn=.13f;lick.Lavish=i==1;
        }
        Brief(s.Light("Flare",new(0,0,2.7f),5,light,Surface.Starburst,1),flare,.4f,.3f);
        Brief(s.Floor("Call",new(0,0,.12f),6,main,Surface.Wave,.8f),flare,.55f,.15f);
        for(int i=0;i<2;i++){
            var smoke=s.Light($"Smoke {i}",new(.1f*i,0,3.2f),1.6f+.4f*i,Rgb(.1f,.09f,.09f),Surface.Smoke,.6f);
            smoke.Blend=Blend.Alpha;Brief(smoke,flare+.1f+.2f*i,.8f,.5f);smoke.Travel=new Vector3(.3f,0,1.5f);smoke.Lavish=i==1;
        }
        s.Lasts(gone+.3f);

        // The mark on each foe, in world axes so its pointer can find the beacon.
        var marks=c.Stage(born,Vector3.Zero);
        var lamp=W(spot)+SZ*(2.7f*size);
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var stain=marks.Floor($"Brand stain {m}",foot+SZ*.06f,3,Rgb(.05f,.02f,.01f),Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=lit-.05f;stain.FadeIn=.1f;
            var target=marks.Floor($"Target {m}",foot+SZ*.1f,3.3f,main,Surface.Sundial,.95f);
            target.StartAt=lit-.05f;target.FadeIn=.08f;target.SpinDegreesPerSecond=45;target.GrowFrom=1.5f;target.Duration=.14f;
            Brief(marks.Floor($"Brand {m}",foot+SZ*.12f,3.3f,light,Surface.Sundial,1),lit-.05f,.4f,1.5f);
            Brief(marks.Light($"Taunt {m}",foot+SZ*1.1f,2.4f,light,Surface.Starburst,.9f),lit,.28f,.3f);
            var back=(lamp-foot) with{Z=0};
            if(back.LengthSquared()>.01f){
                back=back.Normalized();
                Brief(marks.Streak($"Pointer {m}",foot+back*.6f+SZ*.2f,foot+back*2.3f+SZ*.2f,.5f,main,.9f),lit,.75f,.4f);
            }
            Brief(marks.Streak($"Glare {m}",lamp,foot+SZ*1.1f,.3f,light,.7f),flare,.3f,.6f).Lavish=true;
            Brief(marks.Streak($"Sap {m}",foot+SZ*2.2f,foot+SZ*.5f,.4f,main*.6f,.6f),lit+.08f,.4f,.6f).Lavish=true;
        }
        marks.Lasts(lit+1.05f);
        var fx=Sparks(c,spot,born+flare);
        Flash(fx,c.Pal,Up*(2.7f*size),0,.4f,4);
        return hit-.1f;
    }

    // ── Rip · bramble ────────────────────────────────────────────────────────
    // Thorned canes whip up out of the floor around the victim at the blow,
    // close on it, close again for the second strike and wither back down.
    float SculptRip(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cane=Rgb(.17f,.3f,.13f),old=Rgb(.33f,.24f,.13f),thorn=Rgb(.78f,.68f,.48f),leaf=Rgb(.3f,.55f,.18f);
        float hit=c.Contact;
        // Seconds after the stage starts. The canes close on the hit.
        const float burst=.16f,again=.2f,wither=.62f,gone=.95f;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/1.9f,1f,1.5f);
            var s=c.Stage(hit-burst,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,2.3f,main,light,false,burst+gone+.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f,tall=i%2==0?1:.84f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var root=radial*.98f;
                // Each cane leans out as it rises, then hinges in at the root. Positive turns lean away from the victim.
                var hub=s.Hub($"Cane {i}",root);
                hub.StartAt=.015f*i;
                hub.Hinge=tangent;
                hub.Turn.AddRange([(0,20),(burst-.05f,12),(burst,-24),(burst+.1f,-12),(burst+again,-30),(burst+wither,-22),(burst+gone,8)]);
                hub.Path.AddRange([root-SZ*1.6f,root,root,root-SZ*1.2f]);
                hub.PathAt.AddRange([0,burst-.04f,burst+wither,burst+gone]);
                hub.Sizes.AddRange([(0,.4f),(burst-.04f,1),(burst+wither,1),(burst+gone,.45f)]);
                var p1=root+radial*.16f+SZ*(.7f*tall);
                var p2=root+radial*.1f+SZ*(1.4f*tall);
                var p3=root-radial*.3f+SZ*(2*tall);
                var p4=root-radial*.74f+SZ*(2.3f*tall);
                On(s.Limb($"Stem {i}/0",root-SZ*.3f,p1,.22f,old,Surface.Bark),hub);
                On(s.Limb($"Stem {i}/1",p1,p2,.18f,cane,Surface.Bark),hub);
                On(s.Ovoid($"Node {i}/1",p1,SZ,.24f,.24f,cane,Surface.Bark),hub);
                // The top half curls further on a joint of its own.
                var curl=On(s.Hub($"Curl {i}",p2),hub);
                curl.Hinge=tangent;
                curl.Turn.AddRange([(0,0),(burst-.05f,0),(burst,-34),(burst+.1f,-18),(burst+again,-42),(burst+wither,-30),(burst+gone,0)]);
                On(s.Ovoid($"Node {i}/2",p2,SZ,.2f,.2f,cane,Surface.Bark),curl);
                On(s.Limb($"Stem {i}/2",p2,p3,.14f,cane,Surface.Bark),curl);
                On(s.Limb($"Stem {i}/3",p3,p4,.1f,cane,Surface.Bark,kind:Shape.Cone),curl);
                (Vector3 At,Piece Rider)[] barbs=[(p1,hub),(p2,hub),(p2.Lerp(p3,.5f),curl),(p3,curl)];
                for(int j=0;j<barbs.Length;j++){
                    var (at,rider)=barbs[j];
                    var reach=radial*.3f+tangent*(.16f*(j%2==0?1:-1))-SZ*.1f;
                    On(s.Limb($"Thorn {i}/{j}",at,at+reach,.12f,thorn,Surface.Ivory,kind:Shape.Cone),rider).Segments=6;
                }
                On(s.Add($"Leaf {i}",Shape.Rect,p2+radial*.22f+tangent*.1f,.36f,.56f,leaf,Surface.Leaf,new(i*37,35,Mathf.RadToDeg(a))),hub);
                On(s.Add($"Young leaf {i}",Shape.Rect,p3-tangent*.2f,.3f,.46f,leaf*.85f,Surface.Leaf,new(-i*29,-30,Mathf.RadToDeg(a)+70)),curl).Lavish=true;
                // Venom is the only light: it runs in the tip and drips.
                On(s.Limb($"Sap {i}",p3,p4,.17f,main,Surface.Plasma,.45f,Shape.Cone),curl);
                On(s.Light($"Venom {i}",p4,.5f,main,Surface.Spark,.9f),curl);
                var drip=s.Light($"Drip {i}",new Vector3(root.X*.3f,root.Y*.3f,1.9f),.3f,main,Surface.Spark,.9f);
                Brief(drip,burst+.06f+.05f*i,.4f);drip.Travel=-SZ*1.4f;drip.Lavish=i%2==1;
            }
            for(int n=0;n<2;n++){
                float at=burst+again*n;
                Brief(s.Light($"Rake {n}",new(0,0,1.2f),2.8f-.4f*n,light,Surface.Starburst,.95f),at-.01f,.26f,.3f);
                Brief(s.Streak($"Tear {n}",new(-.9f,n==0?.5f:-.5f,2),new(.9f,n==0?-.4f:.4f,.5f),.6f,n==0?light:main,.95f),at,.3f,.5f);
                Brief(s.Floor($"Snag {n}",new(0,0,.13f),3.4f,main,Surface.Wave,.8f),at,.42f,.2f).Lavish=n==1;
            }
            for(int i=0;i<3;i++){
                var fume=s.Light($"Venom fume {i}",new(.5f*MathF.Cos(i*2.1f),.5f*MathF.Sin(i*2.1f),.7f+.3f*i),1.8f,main.Lerp(Rgb(.4f,.6f,.2f),.5f),Surface.Smoke,.45f);
                Brief(fume,burst+.08f*i,.8f,.6f);fume.Travel=SZ*.8f;fume.Lavish=i==2;
            }
            s.Lasts(burst+gone+.3f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*1.2f,0,.35f,3);
            Scatter(fx,c.Pal,Up*.3f,0,.6f,16,true);
        }
        // The second strike gets a small jolt of its own.
        Quake(c,hit+again,.07f,.18f);
        return hit;
    }

    // ── Drain · hourglass ────────────────────────────────────────────────────
    // An hourglass in a turned wooden frame rises beside the victim and draws
    // its time in. At the hit it flips end over end and the stolen sand runs
    // in an arc to the caster.
    float SculptDrain(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.5f,.33f,.18f),turned=Rgb(.36f,.23f,.12f),glass=Rgb(.72f,.88f,1),sand=Rgb(.96f,.78f,.38f),brass=Rgb(.8f,.62f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),turn=hit-.14f-born,flipped=hit-born;
        c.Beats(born+.3f,hit-.14f,hit+.1f,hit+1.2f);
        const float size=1.2f;
        foreach(int m in c.Marks){
            var toward=c.Source-Places[m];
            var spot=SecondsCSpot(c,Places[m],toward,1.25f,(1.7f,.7f),(1.7f,-.7f),(2.2f,0),(1.5f,1.5f),(1.5f,-1.5f),(2.8f,.6f));
            var s=c.Stage(born,spot,Heading(toward),size);
            float gone=flipped+.9f;
            Ground(s,Vector3.Zero,1.8f,main,light,false,gone+.3f);
            var rise=s.Hub("Rise",Vector3.Zero);
            rise.Path.AddRange([-SZ*2.6f,Vector3.Zero,Vector3.Zero,-SZ*2.8f]);
            rise.PathAt.AddRange([.02f,.24f,flipped+.58f,gone]);
            // Everything turns about the waist of the glass.
            var mid=new Vector3(0,0,1.2f);
            var flip=On(s.Hub("Flip",mid),rise);
            flip.Hinge=SY;
            flip.Turn.AddRange([(0,0),(turn,0),(turn+.14f,180),(turn+.2f,172),(turn+.27f,180)]);
            Piece F(Piece p)=>On(p,flip);
            for(int end=-1;end<=1;end+=2){
                F(s.Add($"Cap {end}",Shape.Cylinder,mid+SZ*(end*1.02f),1.25f,.14f,wood,Surface.Bark)).Segments=24;
                var bead=F(s.Add($"Cap bead {end}",Shape.Torus,mid+SZ*(end*.93f),1.1f,1.1f,brass,Surface.Runestone));
                bead.Thickness=.06f;bead.Segments=24;
                var bulb=F(s.Ovoid($"Bulb {end}",mid+SZ*(end*.46f),SZ,.84f,.9f,glass,Surface.Plain));
                bulb.Blend=Blend.Alpha;bulb.Alpha=.3f;bulb.FadeOut=.15f;
                F(s.Light($"Glint {end}",mid+new Vector3(.25f,-.2f,end*.55f),.4f,Colors.White,Surface.Spark,.7f));
            }
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                var post=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),0);
                F(s.Limb($"Post {i}",mid+post-SZ*.96f,mid+post+SZ*.96f,.09f,turned,Surface.Bark)).StartAt=.03f*i;
                for(int k=-1;k<=1;k++)
                    F(s.Ovoid($"Turning {i}/{k}",mid+post+SZ*(k*.5f),SZ,.17f,.2f,turned,Surface.Bark)).StartAt=.03f*i;
            }
            var waist=F(s.Add("Neck",Shape.Torus,mid,.2f,.2f,brass,Surface.Runestone));
            waist.Thickness=.5f;waist.Segments=12;
            // Before the turn the sand lies below with a last thread falling. Turned over, the full bulb is on top.
            F(s.Add("Sand heap",Shape.Cone,new(0,0,.6f),.5f,.4f,sand,Surface.Ivory)).Segments=16;
            F(s.Add("Sand left",Shape.Cone,new(0,0,1.72f),.34f,.26f,sand,Surface.Ivory,new(180,0,0))).Segments=16;
            Brief(F(s.Limb("Falling sand",new(0,0,1.5f),new(0,0,.8f),.035f,sand,Surface.Plain,.9f)),.26f,Math.Max(.05f,turn-.26f));
            var lit=F(s.Light("Sand glow",mid+SZ*.46f,1.2f,sand,Surface.Spark,.6f));
            lit.StartAt=turn+.14f;lit.FadeIn=.1f;
            Brief(s.Light("Turn",mid,3,light,Surface.Starburst,.9f),turn+.1f,.3f,.3f);
            Brief(s.Floor("Turn ring",new(0,0,.12f),3,main,Surface.Wave,.8f),turn+.12f,.45f,.2f);
            s.Lasts(gone+.3f);

            // Time leaves the victim, and after the turn the sand runs to the caster.
            var draw=c.Stage(born,Vector3.Zero);
            var top=W(spot)+SZ*(1.75f*size);
            var chest=W(c.Source)+SZ*1.15f;
            var foot=W(Places[m]);
            var dial=draw.Floor($"Lost time {m}",foot+SZ*.1f,3,main,Surface.Sundial,.9f);
            Brief(dial,Math.Max(0,turn-.3f),flipped-Math.Max(0,turn-.3f)+.6f,1.2f);dial.SpinDegreesPerSecond=-160;
            for(int i=0;i<4;i++){
                var taken=draw.Light($"Taken {m}/{i}",foot+SZ*1.1f,.42f,i%2==0?light:sand,Surface.Spark,.9f);
                Arc(taken,foot+SZ*1.1f,top,.8f+.2f*i,8);
                Brief(taken,Math.Max(0,turn-.32f)+.05f*i,.3f,.7f);taken.Lavish=i>1;
            }
            Brief(draw.Light($"Drained {m}",foot+SZ*1.1f,2.4f,light,Surface.Starburst,.9f),flipped,.28f,.3f);
            for(int i=0;i<9;i++){
                var grain=draw.Light($"Sand {m}/{i}",top,.5f-.02f*(i%3),i%3==0?light:sand,Surface.Spark,.95f);
                Arc(grain,top,chest,1.9f+.2f*(i%3),10);
                Brief(grain,flipped+.04f+.045f*i,.42f,.7f);grain.Lavish=i>5;
            }
            Brief(draw.Light($"Stolen {m}",chest,2.4f,light,Surface.Starburst,.85f),flipped+.44f,.34f,.3f);
            Brief(draw.Floor($"Quicken {m}",W(c.Source)+SZ*.1f,3,main,Surface.Wave,.85f),flipped+.44f,.5f,.2f);
            draw.Lasts(flipped+1.05f);
            var fx=Sparks(c,spot,hit);
            Flash(fx,c.Pal,Up*(1.2f*size),0,.35f,3);
        }
        return hit-.1f;
    }

    // ── Volley · catapult ────────────────────────────────────────────────────
    // A timber catapult rises beside the caster with its arm wound back. The
    // arm slams forward against the stop and a stone for every foe arcs onto
    // the line, with a smaller one behind each for the second hit.
    float SculptVolley(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.5f,.34f,.19f),joist=Rgb(.38f,.25f,.14f),iron=Rgb(.17f,.16f,.18f),hemp=Rgb(.74f,.64f,.42f),leather=Rgb(.3f,.2f,.14f),rock=Rgb(.42f,.4f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),fire=hit-.42f-born,loose=fire+.06f,land=hit-born;
        c.Beats(born+.32f,hit-.42f,hit+.1f,hit+1.2f);
        var spot=SecondsCSpot(c,c.Source,c.Facing,2,(2.6f,0),(2.6f,1.6f),(2.6f,-1.6f),(3.6f,0),(3.6f,1.6f),(3.6f,-1.6f),(2,2.4f),(2,-2.4f),(4.4f,0));
        var aim=c.Centre-spot;
        aim.Y=0;
        aim=aim.LengthSquared()<.5f?c.Facing:aim.Normalized();
        const float size=1.15f;
        var s=c.Stage(born,spot,Heading(aim),size);
        float gone=land+.85f;
        Ground(s,Vector3.Zero,3.2f,main,light,false,gone+.3f);
        var rise=s.Hub("Rise",Vector3.Zero);
        rise.Path.AddRange([-SZ*2.3f,Vector3.Zero,Vector3.Zero,-SZ*2.5f]);
        rise.PathAt.AddRange([.02f,.26f,land+.5f,gone]);
        // The whole frame jumps as the arm slams the stop.
        float slam=fire+.07f;
        rise.Animate=(p,t)=>{if(t>slam&&t<slam+.24f)p.Node.Position+=SZ*(.08f*MathF.Abs(MathF.Sin((t-slam)*26))*(1-(t-slam)/.24f));};
        Piece R(Piece p)=>On(p,rise);
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Sill {side}",new(-1.3f,side*.6f,.45f),new(1.3f,side*.6f,.45f),.2f,timber,Surface.Bark));
            R(s.Limb($"Post {side}",new(.25f,side*.6f,.45f),new(.25f,side*.6f,1.6f),.2f,timber,Surface.Bark)).StartAt=.06f;
            R(s.Limb($"Brace {side}",new(-.7f,side*.6f,.5f),new(.25f,side*.6f,1.35f),.12f,joist,Surface.Bark)).StartAt=.09f;
            R(s.Limb($"Stay {side}",new(1.15f,side*.6f,.5f),new(.3f,side*.6f,1.2f),.11f,joist,Surface.Bark)).StartAt=.11f;
            R(s.Limb($"Windlass post {side}",new(-1.12f,side*.6f,.45f),new(-1.12f,side*.6f,.9f),.14f,timber,Surface.Bark)).StartAt=.08f;
            R(s.Limb($"Handspike {side}",new(-1.12f,side*.72f,.55f),new(-1.12f,side*.72f,1.15f),.06f,iron,Surface.Runestone)).StartAt=.12f;
            for(int end=-1;end<=1;end+=2){
                var axle=new Vector3(end*.95f,side*.78f,.36f);
                R(s.Add($"Wheel {side}/{end}",Shape.Cylinder,axle,.72f,.13f,joist,Surface.Bark,new(90,0,0))).Segments=18;
                var tyre=R(s.Add($"Tyre {side}/{end}",Shape.Torus,axle,.72f,.72f,iron,Surface.Runestone,new(90,0,0)));
                tyre.Thickness=.1f;tyre.Segments=18;
                R(s.Ovoid($"Nave {side}/{end}",axle+SY*(side*.08f),SY,.2f,.16f,iron,Surface.Runestone));
            }
        }
        foreach(float x in new[]{-1.2f,1.2f})
            R(s.Limb($"Tie {x}",new(x,-.6f,.45f),new(x,.6f,.45f),.18f,joist,Surface.Bark));
        R(s.Limb("Stop",new(.25f,-.68f,1.55f),new(.25f,.68f,1.55f),.24f,timber,Surface.Bark)).StartAt=.1f;
        R(s.Ovoid("Pad",new(.12f,0,1.55f),SY,.3f,.7f,leather,Surface.Runestone)).StartAt=.12f;
        // The twisted skein the arm turns in, and the windlass that drew it back.
        R(s.Limb("Skein",new(-.35f,-.72f,.62f),new(-.35f,.72f,.62f),.3f,hemp,Surface.Bark)).StartAt=.05f;
        for(int i=0;i<5;i++){
            var wind=R(s.Add($"Winding {i}",Shape.Torus,new(-.35f,-.5f+.25f*i,.62f),.36f,.36f,i%2==0?hemp:hemp*.8f,Surface.Bark,new(90,0,0)));
            wind.Thickness=.3f;wind.Segments=12;wind.StartAt=.07f+.02f*i;
        }
        R(s.Limb("Windlass",new(-1.12f,-.66f,.82f),new(-1.12f,.66f,.82f),.15f,joist,Surface.Bark)).StartAt=.1f;
        var cord=R(s.Limb("Cord",new(-1.12f,0,.86f),new(-1.72f,0,.8f),.04f,hemp,Surface.Bark));
        cord.EndAtDuration=true;cord.Duration=fire;cord.FadeOut=0;
        // The arm is authored wound back and turns forward about the skein.
        var pivot=new Vector3(-.35f,0,.62f);
        var tip=new Vector3(-1.7f,0,.78f);
        var cup=new Vector3(-1.85f,0,.82f);
        var arm=R(s.Hub("Arm",pivot));
        arm.Hinge=SY;
        arm.Turn.AddRange([(0,0),(fire,0),(slam,115),(fire+.13f,103),(fire+.2f,112),(fire+.3f,109)]);
        Piece A(Piece p)=>On(p,arm);
        A(s.Limb("Throwing arm",pivot,tip,.17f,timber,Surface.Bark));
        A(s.Limb("Arm butt",pivot,pivot+new Vector3(.24f,0,-.03f),.2f,timber,Surface.Bark));
        for(int i=0;i<3;i++){
            var band=A(s.Add($"Arm band {i}",Shape.Torus,pivot.Lerp(tip,.25f+.3f*i),.24f,.24f,iron,Surface.Runestone,new(0,90,0)));
            band.Thickness=.25f;band.Segments=10;
        }
        A(s.Ovoid("Cup",cup,SZ,.56f,.24f,leather,Surface.Runestone));
        var brim=A(s.Add("Cup rim",Shape.Torus,cup+SZ*.06f,.56f,.56f,iron,Surface.Runestone));
        brim.Thickness=.1f;brim.Segments=16;
        var shot=A(s.Ovoid("Loaded stone",cup+SZ*.2f,new(1,.2f,.3f),.4f,.36f,rock,Surface.Runestone));
        shot.EndAtDuration=true;shot.Duration=loose;shot.FadeOut=0;
        A(s.Limb("Arm glow",pivot,tip,.23f,main,Surface.Plasma,.3f)).UvScroll=new(0,.5f);
        Brief(s.Light("Slam",new(.25f,0,1.6f),2.8f,light,Surface.Starburst,.9f),slam,.24f,.3f);
        Brief(s.Floor("Kick",new(0,0,.12f),4.6f,main,Surface.Wave,.8f),slam,.45f,.2f);
        for(int i=0;i<3;i++){
            var dust=s.Light($"Frame dust {i}",new(-1+i,i==1?.7f:-.7f,.35f),1.7f,Rgb(.55f,.5f,.45f),Surface.Smoke,.45f);
            Brief(dust,slam+.02f*i,.7f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i==1;
        }
        s.Lasts(gone+.3f);

        // The stones fly in world axes from the cup at the top of the throw.
        var volley=c.Stage(born,Vector3.Zero);
        var mouth=W(spot+aim*(.5f*size))+SZ*(1.9f*size);
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var end=foot+SZ*.7f;
            for(int round=0;round<2;round++){
                float leave=loose+.2f*round+.02f*(n%3),at=land+.2f*round,flight=at-leave,girth=round==0?.5f:.34f;
                var hub=volley.Hub($"Stone {m}/{round}",mouth);
                Arc(hub,mouth,end,3+.5f*(n%3)-.6f*round,12);
                for(int k=0;k<=12;k++)hub.PathAt.Add(flight*k/12f);
                hub.StartAt=leave;hub.Duration=flight;hub.EndAtDuration=true;hub.SwingDegrees=420;
                Piece Thrown(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=flight;p.FadeOut=0;return p;}
                Thrown(volley.Ovoid($"Rock {m}/{round}",mouth,new(1,.3f,.2f),girth,girth*.86f,rock,Surface.Runestone));
                Thrown(volley.Add($"Rock face {m}/{round}",Shape.BevelBlock,mouth,girth*.9f,girth*.7f,rock*.8f,Surface.Runestone,new(30,20,50)));
                var trail=volley.Light($"Stone dust {m}/{round}",mouth,girth*2.2f,Rgb(.55f,.5f,.46f),Surface.Smoke,.4f);
                trail.Path.AddRange(hub.Path);trail.PathAt.AddRange(hub.PathAt);
                trail.StartAt=leave;trail.Duration=flight;trail.EndAtDuration=true;trail.FadeOut=0;trail.Lavish=true;
                Brief(volley.Light($"Strike {m}/{round}",end,round==0?3:2.2f,light,Surface.Starburst,.95f),at-.01f,.26f,.3f);
                Brief(volley.Floor($"Thud {m}/{round}",foot+SZ*.13f,round==0?3.6f:2.8f,main,Surface.Wave,.85f),at,.45f,.15f).Lavish=round==1;
                if(round==0)Brief(volley.Floor($"Dent {m}",foot+SZ*.1f,3,light,Surface.Fracture,.9f),at,.9f);
                for(int i=0;i<3;i++){
                    float a=i*2.1f+n+round;
                    var chip=volley.Add($"Chip {m}/{round}/{i}",Shape.BevelBlock,end,.2f,.16f,rock,Surface.Runestone,new(i*50,25,i*70));
                    Arc(chip,end,end+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),-.5f),.9f,6);
                    Brief(chip,at+.01f*i,.42f);chip.SwingDegrees=300;chip.Lavish=i>0||round==1;
                }
            }
            // The slow: grit settles and drags at the feet.
            var grit=volley.Floor($"Grit {m}",foot+SZ*.07f,3.2f,Rgb(.2f,.17f,.14f),Surface.Veil,.7f);
            grit.Blend=Blend.Alpha;Brief(grit,land,1);grit.FadeIn=.1f;
            var drag=volley.Floor($"Drag {m}",foot+SZ*.11f,3,main,Surface.Sundial,.7f);
            Brief(drag,land+.2f,.75f,1.3f);drag.SpinDegreesPerSecond=-30;drag.Lavish=true;
            n++;
        }
        volley.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Scatter(fx,c.Pal,Up*.2f,0,.7f,30,true);
        // The arm's slam rumbles before the hit. The second stones get a small jolt of their own.
        Quake(c,born+slam,.05f,.15f);
        Quake(c,hit+.2f,.07f,.2f);
        return born+fire;
    }

    // ── Plague · cauldron ────────────────────────────────────────────────────
    // A black iron cauldron rises on its fire before the caster and simmers.
    // It boils over, and a low cloud rolls across to the line and settles on
    // every foe in a fall of droplets.
    float SculptPlague(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.11f,.11f,.13f),band=Rgb(.2f,.19f,.2f),timber=Rgb(.3f,.2f,.12f),ember=Rgb(1,.55f,.15f),
            brew=Rgb(.3f,.56f,.16f),froth=Rgb(.62f,.85f,.3f),wood=Rgb(.48f,.33f,.19f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),boil=hit-.3f-born,land=hit-born;
        c.Beats(born+.32f,hit-.3f,hit+.1f,hit+1.2f);
        var spot=SecondsCSpot(c,c.Source,c.Facing,1.7f,(2.4f,0),(2.4f,1.4f),(2.4f,-1.4f),(3.3f,0),(3.3f,1.5f),(3.3f,-1.5f),(1.9f,2.1f),(1.9f,-2.1f),(4.2f,0));
        const float size=1.3f;
        var s=c.Stage(born,spot,Heading(c.Facing),size);
        float gone=land+.85f;
        Ground(s,Vector3.Zero,2.6f,main,light,false,gone+.3f);
        var rise=s.Hub("Rise",Vector3.Zero);
        rise.Path.AddRange([-SZ*2.3f,Vector3.Zero,Vector3.Zero,-SZ*2.5f]);
        rise.PathAt.AddRange([.02f,.26f,land+.5f,gone]);
        // It rocks on its legs as the brew comes to the boil.
        rise.Animate=(p,t)=>{if(t>boil-.25f&&t<boil+.35f)p.Node.Position+=SX*(.035f*MathF.Sin(t*60));};
        Piece R(Piece p)=>On(p,rise);
        // A small fire of crossed logs underneath. Its colour is its own.
        for(int i=0;i<3;i++){
            float a=i*MathF.PI/3+.3f;
            var along=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            R(s.Limb($"Log {i}",-along*.55f+SZ*.1f,along*.55f+SZ*(.12f+.03f*i),.15f,timber,Surface.Bark));
        }
        R(s.Light("Embers",new(0,0,.22f),1.3f,ember,Surface.Spark,.8f)).StartAt=.15f;
        for(int i=0;i<3;i++){
            var lick=R(s.Light($"Lick {i}",new(.3f*MathF.Cos(i*2.1f),.3f*MathF.Sin(i*2.1f),.44f),.7f,i==1?Colors.White.Lerp(ember,.5f):ember,Surface.Flame,.9f));
            lick.StartAt=.2f;lick.FlashEvery=.21f+.04f*i;lick.FlashOn=.16f;lick.Lavish=i==2;
        }
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.9f;
            var splay=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            R(s.Limb($"Leg {i}",splay*.5f+SZ*.6f,splay*.82f+SZ*.02f,.13f,iron,Surface.Runestone)).StartAt=.03f*i;
            R(s.Ovoid($"Claw {i}",splay*.84f+SZ*.06f,SZ,.22f,.14f,band,Surface.Runestone)).StartAt=.03f*i;
        }
        var belly=R(s.Ovoid("Belly",new(0,0,1.05f),SZ,1.84f,1.36f,iron,Surface.Runestone));
        belly.Segments=28;
        var girdle=R(s.Add("Girdle",Shape.Torus,new(0,0,1.05f),1.86f,1.86f,band,Surface.Runestone));
        girdle.Thickness=.035f;girdle.Segments=28;
        var mouth=R(s.Add("Rim",Shape.Torus,new(0,0,1.52f),1.5f,1.5f,band,Surface.Runestone));
        mouth.Thickness=.1f;mouth.Segments=28;
        for(int side=-1;side<=1;side+=2){
            R(s.Ovoid($"Lug {side}",new(0,side*.9f,1.36f),SZ,.2f,.2f,band,Surface.Runestone));
            var handle=R(s.Add($"Handle {side}",Shape.Torus,new(0,side*.98f,1.22f),.36f,.36f,band,Surface.Runestone,new(90,0,0)));
            handle.Thickness=.2f;handle.Segments=12;
        }
        // The brew is a low dome of liquid that fills the mouth and swells when it boils.
        var liquor=R(s.Ovoid("Brew",new(0,0,1.6f),SZ,1.34f,.5f,brew,Surface.Plasma));
        liquor.UvScroll=new(.15f,.05f);liquor.StartAt=.1f;
        liquor.Sizes.AddRange([(0,1),(boil-.2f,1),(boil-.02f,1.45f),(boil+.3f,1.1f)]);
        var skin=R(s.Add("Brew skin",Shape.Disc,new(0,0,1.87f),1.5f,1.5f,froth,Surface.Stud,new(90,0,0),.5f));
        skin.StartAt=.14f;skin.FadeIn=.15f;
        var shine=R(s.Light("Brew glow",new(0,0,1.95f),1.8f,main,Surface.Corona,.6f));
        shine.StartAt=.2f;shine.FadeIn=.2f;
        shine.Sizes.AddRange([(0,1),(boil-.2f,1.1f),(boil-.02f,1.9f),(boil+.4f,1.2f)]);
        // A ladle stirs faster as the pot heats.
        var stir=R(s.Hub("Stir",new(0,0,1.7f)));
        stir.Hinge=SZ;stir.Turn.AddRange([(0,0),(.3f,0),(boil,330),(boil+.3f,420)]);
        On(s.Limb("Ladle",new(.32f,0,1.75f),new(.62f,0,2.75f),.07f,wood,Surface.Bark),stir);
        On(s.Ovoid("Ladle bowl",new(.3f,0,1.72f),SZ,.26f,.2f,wood,Surface.Bark),stir);
        for(int i=0;i<9;i++){
            float a=i*2.399963f,r=.12f+.1f*(i%4),wide=.16f+.05f*(i%3);
            var bubble=R(s.Add($"Bubble {i}",Shape.Sphere,new(r*MathF.Cos(a),r*MathF.Sin(a),1.84f),wide,wide,froth,Surface.Plasma,default,.6f));
            Brief(bubble,.3f+(boil-.3f)*(i/9f)*.9f+.03f*(i%2),.34f,.4f);bubble.Travel=SZ*(.35f+.12f*(i%3));bubble.Lavish=i%3==2;
        }
        for(int i=0;i<3;i++){
            var steam=s.Light($"Steam {i}",new(.15f*(i-1),0,2.1f),1.3f+.3f*i,brew.Lerp(Rgb(.7f,.8f,.6f),.5f),Surface.Smoke,.4f);
            Brief(steam,.35f+.14f*i,.8f,.5f);steam.Travel=new Vector3(.2f,0,1.2f);steam.Lavish=i==1;
        }
        // The boil: froth surges over the rim and runs down the belly.
        Brief(s.Light("Boil",new(0,0,1.95f),3.4f,light,Surface.Starburst,.9f),boil-.02f,.3f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.2f;
            var over=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var spill=R(s.Streak($"Spill {i}",over*.92f+SZ*.25f,over*.72f+SZ*1.55f,.5f,froth,.85f));
            Brief(spill,boil+.02f*i,land-boil+.5f);spill.FadeIn=.12f;spill.Lavish=i%2==1;
        }
        Brief(s.Floor("Slop",new(0,0,.12f),3.6f,froth,Surface.Wave,.7f),boil+.08f,.6f,.2f);
        Brief(s.Floor("Puddle",new(0,0,.09f),3,brew*.7f,Surface.Stud,.5f),boil+.1f,land-boil+.6f,.3f);
        s.Lasts(gone+.3f);

        // The cloud crosses in world axes, low to the floor, and settles on each foe.
        var fog=c.Stage(born,Vector3.Zero);
        var pot=W(spot)+SZ*(1.9f*size);
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var over=foot+SZ*.8f;
            var low=pot.Lerp(over,.45f) with{Z=.8f};
            for(int i=0;i<3;i++){
                float start=boil+.04f*i,cross=Math.Max(.08f,land-start);
                var lobe=fog.Light($"Miasma {m}/{i}",pot,2.2f+.5f*i,i==1?main.Lerp(brew,.4f):brew.Lerp(Rgb(.2f,.3f,.1f),.3f),Surface.Smoke,i==1?.5f:.6f);
                if(i!=1)lobe.Blend=Blend.Alpha;
                lobe.Path.AddRange([pot,low,over]);lobe.PathAt.AddRange([0,cross*.45f,cross]);
                lobe.StartAt=start;lobe.Duration=cross+.5f;lobe.EndAtDuration=true;
                lobe.FadeIn=.1f;lobe.FadeOut=.4f;lobe.GrowFrom=.5f;lobe.Lavish=i==2;
            }
            var settled=fog.Light($"Pall {m}",over,3.2f,brew.Lerp(Rgb(.2f,.3f,.1f),.4f),Surface.Smoke,.6f);
            settled.Blend=Blend.Alpha;Brief(settled,land,.95f,.6f);settled.Travel=SZ*.3f;
            var stain=fog.Floor($"Blight stain {m}",foot+SZ*.06f,3.2f,Rgb(.05f,.08f,.02f),Surface.Veil,.75f);
            stain.Blend=Blend.Alpha;Brief(stain,land,1);stain.FadeIn=.1f;
            Brief(fog.Floor($"Blight ring {m}",foot+SZ*.12f,3.4f,main,Surface.Wave,.85f),land,.5f,.2f);
            // A net over the ground marks the healing it blocks.
            var net=fog.Floor($"No mending {m}",foot+SZ*.1f,3,main,Surface.Web,.7f);
            Brief(net,land+.05f,.85f,1.2f);net.SpinDegreesPerSecond=20;
            Brief(fog.Light($"Sicken {m}",foot+SZ*1.1f,2.2f,light,Surface.Starburst,.8f),land,.26f,.3f);
            for(int i=0;i<6;i++){
                float a=i*2.399963f,r=.3f+.12f*(i%3);
                var top=foot+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),2.3f+.2f*(i%2));
                var drop=fog.Streak($"Droplet {m}/{i}",top+SZ*.5f,top,.16f,froth,.9f);
                drop.Path.AddRange([top,top with{Z=.3f}]);
                Brief(drop,land+.04f*i,.26f);drop.Lavish=i>3;
            }
        }
        fog.Lasts(land+1.1f);
        var fx=Sparks(c,spot,born+boil);
        Flash(fx,c.Pal,Up*(1.9f*size),0,.35f,3);
        // The pot rumbles as it comes to the boil.
        Quake(c,born+Math.Max(0,boil-.2f),.04f,.3f);
        return born+boil;
    }
}
