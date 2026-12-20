using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Tempest (78), the Earth Warden (79) and the Sapling (80).
// Weather made into rigging, bedrock worked by hand, and a potting shed in spring.
// Each is written in its subject's own colours. The caster's element regrades them,
// except the three moves that one element owns, which are drawn for it outright.
public partial class Valley
{
    static Sculptor[] Moves26Table()=>[
        new("shelf:kind:78:0","ball lightning",(v,c)=>v.F78Static(c),.05f),
        new("shelf:kind:78:1:Gust","storm sail",(v,c)=>v.F78Squall(c),.09f),
        new("shelf:kind:78:1:Drain","twister funnel",(v,c)=>v.F78EyeOfWind(c),.07f),
        new("kind:78:2:Prison","squall ring",(v,c)=>v.F78SkyCage(c),.17f),
        new("kind:78:2:Meteor","great raindrop",(v,c)=>v.F78StormDrop(c),.25f),
        new("kind:79:1:Dig","stone ploughshare",(v,c)=>v.F79Furrow(c),.1f),
        new("kind:79:1:Mark","rune chisel",(v,c)=>v.F79FaultSign(c),.1f),
        new("kind:79:1:Bash","obsidian maul",(v,c)=>v.F79StoneHammer(c),.13f,CastMode.Close),
        new("kind:79:2:Bastion","granite gatehouse",(v,c)=>v.F79GraniteKeep(c),.2f),
        new("shelf:kind:80:0","samara seed",(v,c)=>v.F80SeedShot(c),.04f),
        new("shelf:kind:80:1:Mend","garden cloche",(v,c)=>v.F80BellGlass(c),0),
        new("shelf:kind:80:1:Purify","watering can",(v,c)=>v.F80FreshRain(c),0),
        new("kind:80:2:Haven","leaf bower",(v,c)=>v.F80LeafTent(c),0),
        new("kind:80:2:Revive","seed-split rock",(v,c)=>v.F80SecondSpring(c),0)];

    // A world point in the axes of a stage that stands at origin and looks along dir.
    static Vector3 F78Local(Vector3 origin,Vector3 dir,Vector3 world,float scale=1)
    {
        var d=world-origin;
        return new Vector3(d.Dot(dir),d.Dot(new Vector3(dir.Z,0,-dir.X)),d.Y)/scale;
    }
    // Feet of the caster's own side, at most five. Enemy units have negative ids.
    Vector3[] F78Side(Casting c)=>Places.Where(p=>(p.Key<0)==c.Who.Enemy).Select(p=>p.Value).Take(5).ToArray();
    // Turns a piece about the stage's up axis, on top of its own pose.
    static void F78Spin(Piece p,float radians)=>p.Node.Basis=new Basis(SZ,radians)*p.Node.Basis;

    // ── Static · ball lightning ──────────────────────────────────────────────
    // A crackling ball with one bright ring leaves the caster, skips twice along
    // the floor and bursts on the target.
    float F78Static(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color blue=Rgb(.25f,.55f,1),violet=Rgb(.4f,.24f,.68f),straw=Rgb(.95f,.84f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.55f),fly=hit-born;
        c.Beats(formed:born+.1f,act:born+.14f,settle:hit+.08f,end:hit+.7f);
        float[] bounce=[.38f,.7f];
        foreach(int m in c.Marks){
            var to=Places[m]-c.Source;to.Y=0;
            float reach=Math.Max(1.5f,to.Length());
            var dir=to.Length()>.1f?to.Normalized():K9Dir(c);
            var s=c.Stage(born,c.Source,Heading(dir));
            var start=new Vector3(.6f,0,1.25f);
            var end=new Vector3(reach,0,1);
            var ball=s.Hub("Ball",start);
            for(int k=0;k<=20;k++){
                float t=k/20f,z;
                if(t<.38f){float u=t/.38f;z=1.25f-.95f*u*u;}
                else if(t<.7f){float u=(t-.38f)/.32f;z=.3f+3.1f*u*(1-u);}
                else{float u=(t-.7f)/.3f;z=.3f+.7f*u+.3f*MathF.Sin(MathF.PI*u);}
                ball.Path.Add(new(Mathf.Lerp(start.X,reach,t),0,z));ball.PathAt.Add(fly*t);
            }
            Piece B(Piece p){On(p,ball);p.EndAtDuration=true;p.Duration=fly;p.FadeOut=0;return p;}
            B(s.Ovoid("Core",start,SZ,.48f,.48f,blue,Surface.Plasma)).UvScroll=new(.6f,.3f);
            var band=B(s.Add("Band",Shape.Torus,start,.52f,.52f,violet,Surface.Runestone,new(0,90,0)));
            band.Thickness=.3f;
            B(s.Ovoid("Charge",start,SZ,.66f,.66f,main,Surface.Plasma,.45f)).UvScroll=new(.9f,.5f);
            var ring=B(s.Add("Ring",Shape.Torus,start,1,1,straw,Surface.Plain,new(70,0,20),.9f));
            ring.Thickness=.07f;ring.Segments=24;ring.SpinDegreesPerSecond=520;
            B(s.Light("Glow",start,1.7f,main,Surface.Corona,.55f));
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var tip=start+new Vector3(.2f*MathF.Cos(a),.55f*MathF.Cos(a*1.7f),.55f*MathF.Sin(a));
                var fork=B(s.Streak($"Fork {i}",start,tip,.3f,i==0?straw:light,.9f));
                fork.FlashEvery=.09f;fork.FlashOn=.05f;fork.JitterDegrees=50;fork.Lavish=i==2;
            }
            // Each skip leaves a scorch and a ring.
            for(int j=0;j<2;j++){
                float x=Mathf.Lerp(start.X,reach,bounce[j]),when=fly*bounce[j];
                var scorch=s.Floor($"Scorch {j}",new(x,0,.05f),1.1f,Rgb(.04f,.03f,.07f),Surface.Veil,.6f);
                scorch.Blend=Blend.Alpha;scorch.StartAt=when;scorch.FadeIn=.05f;
                Brief(s.Floor($"Skip ring {j}",new(x,0,.08f),1.6f,straw,Surface.Wave,.8f),when,.34f,.3f);
                Brief(s.Light($"Snap {j}",new(x,0,.35f),1.2f,light,Surface.Starburst,.9f),when-.01f,.16f,.4f).Lavish=j==0;
            }
            Brief(s.Light("Burst",end,2.7f,light,Surface.Starburst,1),fly-.02f,.24f,.3f);
            var pop=s.Add("Pop",Shape.Torus,end,.9f,.9f,straw,Surface.Plain,new(0,90,0),.85f);
            pop.Thickness=.08f;pop.Segments=24;Brief(pop,fly,.3f);pop.GrowTo=2.6f;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var d=new Vector3(.15f,MathF.Cos(a),MathF.Sin(a));
                Brief(s.Streak($"Arc {i}",end,end+d*1.2f,.34f,i%2==0?straw:blue,.9f),fly,.2f,.4f).Lavish=i>1;
            }
            var stain=s.Floor("Stain",new(reach,0,.05f),2,Rgb(.03f,.03f,.06f),Surface.Veil,.6f);
            stain.Blend=Blend.Alpha;stain.StartAt=fly;stain.FadeIn=.05f;
            Brief(s.Floor("Ground ring",new(reach,0,.08f),2.3f,main,Surface.Wave,.85f),fly,.4f,.25f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.9f;
                var bead=s.Ovoid($"Bead {i}",end,SZ,.14f,.14f,i==1?violet:blue,Surface.Plasma);
                Arc(bead,end,new Vector3(reach+.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.7f,6);
                Brief(bead,fly+.01f*i,.36f);bead.Lavish=i==2;
            }
            s.Lasts(fly+.55f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        }
        return born+.03f;
    }

    // ── Squall · storm sail ──────────────────────────────────────────────────
    // A square sail on a yard and a stump of mast rises upstage of the caster,
    // bellies full with a crack and throws its wind across the enemy.
    float F78Squall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cream=Rgb(.6f,.55f,.42f),rope=Rgb(.36f,.24f,.14f),squall=Rgb(.22f,.42f,.78f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),T=hit-born,crack=T-.22f;
        c.Beats(formed:born+.44f,act:hit-.24f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+new Vector3(0,0,-2.3f)+dir*.5f,1.2f,new Vector3(0,0,-1));
        const float size=1.1f;
        var s=c.Stage(born,seat,Heading(dir),size);
        float reach=Math.Max(2.5f,F78Local(seat,dir,c.Centre,size).X);
        Ground(s,Vector3.Zero,2.4f,main,light,false,T+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.6f,.04f,.34f,T+.5f,.38f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Step",Shape.BevelBlock,new(0,0,.14f),.8f,.3f,rope,Surface.Plank));
        R(s.Limb("Mast",new(0,0,-.2f),new(0,0,3.05f),.24f,rope,Surface.Bark));
        R(s.Ovoid("Truck",new(0,0,3.1f),SZ,.3f,.22f,rope*.8f,Surface.Bark));
        R(s.Limb("Yard",new(0,-1.55f,2.85f),new(0,1.55f,2.85f),.15f,rope,Surface.Bark));
        // The sail hangs from the yard on one hinge: slack, then thrown forward by the crack.
        var hang=R(s.Hub("Hang",new(.1f,0,2.82f)));
        hang.Hinge=SY;hang.Turn.AddRange([(0,7),(crack-.06f,9),(crack,-28),(crack+.18f,-17),(T+.4f,-12),(T+.5f,4)]);
        var sail=On(s.Add("Sail",Shape.Rect,new(.1f,0,2.82f),2.8f,2.2f,cream,Surface.Plank,new(0,0,90)),hang);
        sail.Offset=new(0,0,-1.12f);
        for(int face=-1;face<=1;face+=2){
            var stripe=On(s.Add($"Stripe {face}",Shape.Rect,new(.1f+.03f*face,0,2.82f),2.8f,.5f,squall,Surface.Plain,new(0,0,90)),hang);
            stripe.Offset=new(0,0,-1.05f);
        }
        On(s.Limb("Foot rope",new(.1f,-1.4f,.66f),new(.1f,1.4f,.66f),.07f,rope,Surface.Bark),hang);
        var belly=R(s.Ovoid("Belly",new(.42f,0,1.72f),SX,2.1f,.7f,cream,Surface.Ivory));
        belly.StartAt=crack-.02f;belly.Sizes.AddRange([(0,.35f),(.1f,1),(T+.4f-crack,1),(T+.52f-crack,.3f)]);
        R(K9Card(s,"Pennant",new(0,0,3.2f),.5f,1,squall,Surface.Feather,new(90,0,90)));
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Stay {side}",new(0,side*1.5f,2.85f),new(-.9f,side*1.75f,.05f),.05f,rope*1.3f,Surface.Bark)).Lavish=true;
            var peg=R(s.Limb($"Peg {side}",new(-.9f,side*1.75f,.3f),new(-.95f,side*1.8f,-.1f),.14f,rope,Surface.Bark,kind:Shape.Cone));
            peg.Segments=6;
        }
        Brief(s.Light("Crack",new(.5f,0,1.8f),3.4f,light,Surface.Starburst,.95f),crack-.02f,.22f,.3f);
        for(int j=0;j<5;j++){
            float y=(j-2)*.55f,z=.9f+.42f*((j*2)%5);
            var gust=s.Streak($"Gust {j}",new(.5f,y,z),new(2.7f,y,z),.5f,j%2==0?squall:light,.8f);
            Brief(gust,crack+.015f*j,.3f);gust.Travel=SX*(reach-1.6f);gust.Lavish=j%2==1;
        }
        for(int j=0;j<2;j++){
            var puff=s.Add($"Wind ring {j}",Shape.Torus,new(.8f,0,1.7f),1.5f,1.5f,j==0?squall:main,Surface.Plain,Aim(SX),.5f);
            puff.Thickness=.06f;puff.Segments=28;
            Brief(puff,crack+.06f*j,.4f,.5f);puff.GrowTo=2.2f;puff.Travel=SX*(reach*.8f);
        }
        foreach(int m in c.Marks){
            var at=F78Local(seat,dir,Places[m],size);
            Brief(s.Floor($"Flattened {m}",at+SZ*.08f,2.6f,main,Surface.Wave,.8f),T,.45f,.3f);
            for(int i=0;i<3;i++)
                Brief(s.Streak($"Buffet {m}/{i}",at+new Vector3(-1.3f,.25f*(i-1),.5f+.5f*i),at+new Vector3(1.2f,.25f*(i-1),.6f+.5f*i),.36f,i==1?light:squall,.85f),T-.03f+.02f*i,.26f,.5f).Lavish=i==2;
            Brief(s.Light($"Gale {m}",at+SZ*1.1f,2,light,Surface.Starburst,.8f),T-.01f,.22f,.3f);
            var dust=s.Light($"Dust {m}",at+SZ*.4f,1.9f,Rgb(.55f,.5f,.42f),Surface.Smoke,.45f);
            Brief(dust,T,.6f,.5f);dust.Travel=new Vector3(1.4f,0,.5f);dust.Lavish=true;
        }
        s.Lasts(T+.95f);
        Quake(c,born+crack,.04f,.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,3);
        return born+crack;
    }

    // ── Eye of Wind · twister funnel ─────────────────────────────────────────
    // A narrow twister of stacked turning rings stands up on the target. It bends
    // over at the waist toward the caster and pours out what it has drawn.
    float F78EyeOfWind(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color storm=Rgb(.36f,.44f,.56f),ochre=Rgb(.72f,.55f,.26f),violet=Rgb(.5f,.3f,.75f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),T=hit-born,bend=T-.2f;
        c.Beats(formed:born+.42f,act:hit-.2f,settle:hit+.1f,end:hit+.95f);
        foreach(int m in c.Marks){
            var back=c.Source-Places[m];back.Y=0;
            float dist=Math.Max(2,back.Length());
            var home=back.Length()>.1f?back.Normalized():-K9Dir(c);
            var s=c.Stage(born,Places[m],Heading(home));
            var stain=s.Floor("Stain",new(0,0,.05f),2.6f,Rgb(.04f,.04f,.06f),Surface.Veil,.6f);stain.Blend=Blend.Alpha;
            var whirl=s.Floor("Whirl",new(0,0,.08f),2.8f,ochre,Surface.Accretion,.7f);
            whirl.FadeIn=.2f;whirl.SpinDegreesPerSecond=-260;whirl.GrowFrom=.3f;whirl.Duration=.3f;
            Brief(s.Floor("Touch ring",new(0,0,.1f),3,main,Surface.Wave,.8f),.02f,.45f,.2f);
            const int count=9;
            const float waistAt=1.45f;
            // Everything above the waist rides one joint, which tips the mouth to the caster.
            var waist=s.Hub("Waist",new(0,0,waistAt));
            waist.Hinge=SY;waist.Turn.AddRange([(0,0),(bend,0),(T,82),(T+.34f,82),(T+.52f,0)]);
            for(int i=0;i<count;i++){
                float z=.18f+.36f*i,wide=.5f+.15f*i,phase=i*1.3f,radius=wide*.5f,speed=10+2*(i%3);
                float leave=T+.55f-.04f*i;
                var tint=i==count-1?violet:i%2==0?storm:ochre;
                var ringAt=new Vector3(0,0,z);
                // The rings are see-through light, so the unit the twister stands on shows inside it.
                // Nine of them overlap from the camera, so each is faint, or the stack burns to white.
                var ring=s.Add($"Ring {i}",Shape.Torus,ringAt,wide,wide,tint*.85f,Surface.Plain,default,.15f);
                ring.Thickness=.22f;ring.Segments=18;
                if(z>waistAt)On(ring,waist);
                Sprout(ring,.04f*i,.2f,.2f);
                ring.Sizes.AddRange([(0,1),(leave,1),(leave+.2f,.05f)]);
                ring.Animate=(p,t)=>p.Node.Position+=new Vector3(.06f*MathF.Sin(t*9+phase),.06f*MathF.Cos(t*9+phase),0);
                // A bead of grit runs round each ring and shows it turning.
                var bead=s.Ovoid($"Grit {i}",ringAt+SX*radius,SZ,.26f,.26f,i%2==0?ochre:storm,Surface.Runestone);
                if(z>waistAt)On(bead,waist);
                Sprout(bead,.04f*i+.05f,.15f,.2f);
                bead.Sizes.AddRange([(0,1),(leave-.05f,1),(leave+.15f,.05f)]);
                var rest=ringAt-(z>waistAt?new Vector3(0,0,waistAt):Vector3.Zero);
                bead.Animate=(p,t)=>{
                    float a=phase+t*speed;
                    p.Node.Position=rest+new Vector3(radius*MathF.Cos(a),radius*MathF.Sin(a),0);
                };
                bead.Lavish=i%3==1;
            }
            for(int i=0;i<3;i++){
                var mote=s.Light($"Drawn {i}",new(0,0,.9f),.7f,i==1?violet:light,Surface.Spark,.95f);
                Brief(mote,.42f+.06f*i,.28f);mote.Travel=SZ*2.2f;mote.Lavish=i==2;
            }
            var mouth=new Vector3(1.65f,0,1.7f);
            var chest=new Vector3(dist,0,1.1f);
            for(int i=0;i<5;i++){
                var spill=s.Light($"Pour {i}",mouth,.8f,i%2==0?light:violet,Surface.Spark,.95f);
                Arc(spill,mouth,chest,.5f+.15f*(i%3),8);
                Brief(spill,T+.02f+.045f*i,.26f,.7f);spill.Lavish=i>2;
            }
            Brief(s.Streak("Spill",mouth,mouth.Lerp(chest,.6f),.6f,main,.8f),T,.36f,.5f);
            Brief(s.Light("Taken",new(0,0,1.2f),1.8f,light,Surface.Starburst,.6f),T-.02f,.2f,.3f);
            Brief(s.Light("Gain",chest,2.2f,light,Surface.Starburst,.85f),T+.26f,.3f,.3f);
            Brief(s.Floor("Gain ring",new(dist,0,.08f),2.4f,main,Surface.Wave,.8f),T+.28f,.4f,.3f);
            var dust=s.Light("Dust",new(0,0,.5f),2.2f,ochre,Surface.Smoke,.2f);
            dust.FadeIn=.2f;dust.Lavish=true;
            s.Lasts(T+.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        return born+.15f;
    }

    // ── Sky Cage · squall ring ───────────────────────────────────────────────
    // A ring of dark cloud forms over the enemy and drops forked bolts all round
    // them as bars. The ring comes down, the bars shorten into the floor and it
    // squeezes shut at their shoulders.
    float F78SkyCage(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cloud=Rgb(.3f,.22f,.46f),dark=Rgb(.17f,.13f,.28f),gold=Rgb(1,.8f,.25f),rain=Rgb(.2f,.7f,.68f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),T=hit-born,strike=.42f,squeeze=T-.38f;
        c.Beats(formed:born+.8f,act:hit-.38f,settle:hit+.1f,end:hit+.9f);
        float high=c.Who.Enemy?3.4f:4.1f,shoulder=1.5f;
        float R=Math.Clamp(c.Spread*.85f,2,3.3f);
        var s=c.Stage(born,c.Centre);
        var shade=s.Floor("Shade",new(0,0,.05f),2.6f*R,Rgb(.03f,.02f,.06f),Surface.Veil,.65f);shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        // The whole cage rides the ring: as it sinks the bars go into the floor, and its shrink draws them in.
        var ring=s.Hub("Squall",new(0,0,high));
        ring.Path.AddRange([new(0,0,high+1),new(0,0,high),new(0,0,high),new(0,0,shoulder),new(0,0,shoulder),new(0,0,shoulder+.5f)]);
        ring.PathAt.AddRange([0,.3f,squeeze,T,T+.42f,T+.8f]);
        ring.Sizes.AddRange([(0,1),(squeeze,1),(T,.62f),(T+.42f,.62f),(T+.8f,.9f)]);
        Piece C(Piece p)=>On(p,ring);
        var core=C(s.Add("Cloud ring",Shape.Torus,new(0,0,high),2*R,2*R,dark,Surface.Plasma));
        core.Thickness=.2f;core.Segments=32;core.FadeIn=.25f;
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10,wide=.95f+.3f*(i%3);
            var puff=C(s.Ovoid($"Puff {i}",new(R*MathF.Cos(a),R*MathF.Sin(a),high+.1f*(i%2)),new(-MathF.Sin(a),MathF.Cos(a),.15f),wide,wide*1.6f,i%2==0?cloud:dark,Surface.Plasma));
            Sprout(puff,.03f*i,.3f,.3f);puff.Lavish=i%5==4;
            if(i%2==0){
                var bead=C(s.Ovoid($"Rain bead {i}",new(R*MathF.Cos(a),R*MathF.Sin(a),high-.55f),SZ,.16f,.3f,rain,Surface.Plasma));
                bead.StartAt=.3f+.03f*i;bead.Lavish=i%4==2;
            }
        }
        var gloom=C(s.Light("Gloom",new(0,0,high),2.4f*R,cloud,Surface.Smoke,.5f));
        gloom.Blend=Blend.Alpha;gloom.FadeIn=.3f;
        const int bars=8;
        for(int i=0;i<bars;i++){
            float a=(i+.5f)*MathF.Tau/bars,when=strike+.04f*i;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var top=radial*R+SZ*(high-.15f);
            var elbow=radial*R+tangent*.22f+SZ*(high*.62f);
            var knee=radial*R-tangent*.18f+SZ*(high*.3f);
            var foot=radial*R+SZ*.05f;
            Vector3[] run=[top,elbow,knee,foot];
            for(int j=1;j<run.Length;j++){
                var bar=C(s.Limb($"Bar {i}/{j}",run[j-1],run[j],.1f,gold,Surface.Plain));
                bar.Segments=6;Sprout(bar,when+.03f*(j-1),.08f,.05f);
            }
            var bolt=C(s.Streak($"Bolt light {i}",top,foot,.5f,i%2==0?gold:light,.75f));
            bolt.StartAt=when;bolt.FadeIn=.05f;bolt.FlashEvery=.21f;bolt.FlashOn=.17f;bolt.JitterDegrees=3;
            var fork=C(s.Streak($"Fork {i}",elbow,elbow+tangent*.7f+radial*.3f-SZ*.5f,.3f,gold,.8f));
            fork.StartAt=when+.03f;fork.FlashEvery=.13f;fork.FlashOn=.06f;fork.JitterDegrees=30;fork.Lavish=true;
            Brief(s.Light($"Strike {i}",foot+SZ*.3f,1.5f,light,Surface.Starburst,.95f),when+.07f,.2f,.3f).Lavish=i%2==1;
            var burn=s.Floor($"Burn {i}",foot+SZ*.03f,1.1f,gold,Surface.Fracture,.9f);
            burn.StartAt=when+.08f;burn.FadeIn=.04f;burn.Lavish=i%2==0;
        }
        for(int i=0;i<10;i++){
            float a=i*2.4f,r=R*.6f*((i%3+1)/3f),when=.5f+.075f*i;
            var low=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.5f);
            var fall=s.Streak($"Rain {i}",low+SZ*.9f,low,.16f,i%3==0?light:rain,.9f);
            fall.Path.AddRange([low+SZ*(high-1.2f),low]);
            Brief(fall,when,.26f);fall.Lavish=i%2==1;
            if(i%3==0)Brief(s.Floor($"Splash {i}",low with{Z=.07f},1,rain,Surface.Wave,.7f),when+.24f,.3f,.3f).Lavish=true;
        }
        Brief(s.Light("Clamp",new(0,0,shoulder),2.6f*R,light,Surface.Starburst,1),T-.03f,.3f,.3f);
        Brief(s.Floor("Shut ring",new(0,0,.1f),2.2f*R,gold,Surface.Wave,.9f),T,.5f,1.3f);
        Brief(s.Floor("Charge",new(0,0,.08f),2*R,main,Surface.Web,.8f),T,.7f,.8f);
        foreach(int m in c.Marks){
            var at=W(Places[m]-c.Centre);
            Brief(s.Light($"Held {m}",at+SZ*1.2f,2.2f,light,Surface.Starburst,.9f),T-.01f,.26f,.3f);
            Brief(s.Floor($"Pinned {m}",at+SZ*.09f,2.4f,gold,Surface.Corona,.85f),T,.6f,.5f).Lavish=true;
            for(int side=-1;side<=1;side+=2)
                Brief(s.Streak($"Bite {m}/{side}",at+new Vector3(0,side*.9f,1.4f),at+new Vector3(0,side*.25f,1.3f),.3f,gold,.9f),T-.02f,.22f,.5f).Lavish=side>0;
        }
        s.Lasts(T+.85f);
        Quake(c,born+strike,.05f,.35f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.4f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.8f,30);
        return born+strike;
    }

    // ── Storm Drop · great raindrop ──────────────────────────────────────────
    // Light only. A raindrop the size of a boulder, banded with gold wire, gathers
    // under a white cloud over a warning ring and falls. It bursts into a crown of
    // marble-white shards that stand in the floor.
    float F78StormDrop(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.6f,.57f),gold=Rgb(1,.78f,.25f),sky=Rgb(.5f,.74f,.95f),pale=Rgb(.8f,.92f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),T=hit-born,fall=T-.3f;
        c.Beats(formed:born+.8f,act:hit-.3f,settle:hit+.1f,end:hit+1.1f);
        float high=c.Who.Enemy?2.6f:3.1f,size=Math.Clamp(c.Spread/2.8f,1,1.35f);
        var s=c.Stage(born,c.Centre,0,size);
        var warn=s.Floor("Warning",new(0,0,.08f),5.2f,gold,Surface.Sundial,.85f);
        Brief(warn,0,T);warn.FadeIn=.2f;warn.FadeOut=.1f;warn.SpinDegreesPerSecond=50;
        var shade=s.Floor("Shade",new(0,0,.05f),4.6f,Rgb(.05f,.07f,.1f),Surface.Veil,.55f);shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        // The white cloud drifts in upstage of the drop it feeds.
        var top=new Vector3(0,.4f,high+1.05f);
        var drift=s.Hub("Cloud",top);
        drift.Path.AddRange([top-SX*.5f,top,top+SX*.25f]);drift.PathAt.AddRange([0,.4f,T+.5f]);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var puff=On(s.Ovoid($"Cloud {i}",top+new Vector3(.75f*MathF.Cos(a),.4f*MathF.Sin(a),.12f*(i%2)),SX,.8f+.14f*(i%3),1.25f,i%2==0?marble:marble*.86f,Surface.Plasma),drift);
            Sprout(puff,.04f*i,.3f,.25f);
            puff.Sizes.AddRange([(0,1),(T+.25f,1),(T+.6f,.1f)]);puff.Lavish=i==5;
        }
        On(s.Ovoid("Cloud heart",top,SX,1.2f,1.7f,marble,Surface.Plasma),drift).Sizes.AddRange([(0,.2f),(.3f,1),(T+.25f,1),(T+.6f,.1f)]);
        var lining=On(s.Light("Lining",top,3.6f,pale,Surface.Corona,.5f),drift);
        Brief(lining,.1f,T+.4f);lining.FadeIn=.3f;lining.FadeOut=.3f;
        for(int i=0;i<4;i++){
            var bead=s.Light($"Gather {i}",top,.5f,pale,Surface.Spark,.9f);
            bead.Path.AddRange([top+new Vector3(.5f*(i-1.5f),0,-.2f),new Vector3(0,.4f,high+.5f)]);
            Brief(bead,.25f+.1f*i,.2f);bead.Lavish=i%2==1;
        }
        // The drop swells where it hangs, then falls on the hit.
        const float begun=.22f;
        var hang=new Vector3(0,.4f,high);
        var land=new Vector3(0,0,.85f);
        var drop=s.Hub("Drop",hang);
        drop.StartAt=begun;
        drop.Path.AddRange([hang,hang,land]);drop.PathAt.AddRange([0,fall-begun,T-begun]);
        drop.Sizes.AddRange([(0,.12f),(.5f,1)]);
        Piece D(Piece p){On(p,drop);p.EndAtDuration=true;p.Duration=T+.04f-p.StartAt;p.FadeOut=0;return p;}
        D(s.Ovoid("Bead",hang,SZ,1.5f,1.5f,sky,Surface.Plasma)).UvScroll=new(.05f,.12f);
        D(s.Limb("Neck",hang+SZ*.42f,hang+SZ*1.5f,1.12f,sky,Surface.Plasma,kind:Shape.Cone)).Segments=20;
        for(int i=0;i<2;i++){
            var band=D(s.Add($"Band {i}",Shape.Torus,hang+SZ*(.1f-.35f*i),1.56f-.2f*i,1.56f-.2f*i,gold,Surface.Plain,new(14-30*i,10,0)));
            band.Thickness=.045f;band.Segments=24;
        }
        for(int i=0;i<3;i++){
            float a=i*2.1f;
            var wire=D(s.Streak($"Wire {i}",hang+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.4f),hang+new Vector3(.75f*MathF.Cos(a+1),.75f*MathF.Sin(a+1),-.45f),.26f,gold,.9f));
            wire.FlashEvery=.16f;wire.FlashOn=.1f;wire.JitterDegrees=25;wire.Lavish=i==2;
        }
        D(s.Light("Glint",hang+new Vector3(-.3f,-.5f,.35f),.6f,Colors.White,Surface.Spark,.9f));
        D(s.Light("Halo",hang,3,pale,Surface.Corona,.5f));
        var tail=D(s.Streak("Tail",hang+SZ*3.2f,hang+SZ*.6f,1.1f,pale,.8f));
        tail.StartAt=fall+.03f;tail.Duration=T+.04f-tail.StartAt;tail.FadeIn=.08f;
        // The burst: a wet floor, gold cracks and a crown of shards thrust up round the landing.
        Brief(s.Light("Burst",land,7,Colors.White.Lerp(pale,.5f),Surface.Starburst,1),T-.02f,.36f,.3f);
        Brief(s.Floor("Splash ring",new(0,0,.12f),7.5f,pale,Surface.Wave,.95f),T,.55f,.12f);
        Brief(s.Floor("Second ring",new(0,0,.14f),6,gold,Surface.Wave,.8f),T+.12f,.55f,.12f).Lavish=true;
        var pool=s.Floor("Pool",new(0,0,.07f),5,sky*.6f,Surface.Stud,.45f);
        Brief(pool,T,1.05f,.3f);pool.FadeOut=.4f;
        Brief(s.Floor("Gold cracks",new(0,0,.09f),5.4f,gold,Surface.Fracture,.95f),T,.9f,.5f);
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10+.2f,far=1.5f+.25f*(i%2),tall=1.5f+.4f*(i%3);
            var lean=new Vector3(.34f*MathF.Cos(a),.34f*MathF.Sin(a),1).Normalized();
            var stand=new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),0)+lean*(tall*.45f);
            var shard=s.Add($"Shard {i}",Shape.FacetedBlade,stand,.5f,tall,marble,Surface.Runestone,Aim(lean));
            shard.Path.AddRange([stand-SZ*(tall+.3f),stand,stand,stand-SZ*(tall+.4f)]);
            shard.PathAt.AddRange([0,.09f,.78f,1]);
            shard.StartAt=T+.012f*i;shard.Duration=1;shard.EndAtDuration=true;shard.FadeOut=.08f;shard.Lavish=i%3==2;
            var edge=s.Add($"Shard light {i}",Shape.FacetedBlade,stand,.58f,tall+.08f,i%2==0?gold:pale,Surface.Plasma,Aim(lean),.35f);
            edge.Path.AddRange(shard.Path);edge.PathAt.AddRange(shard.PathAt);
            edge.StartAt=shard.StartAt;edge.Duration=1;edge.EndAtDuration=true;edge.FadeOut=.2f;edge.Lavish=true;
        }
        for(int i=0;i<8;i++){
            float a=i*2.399963f,far=2+.5f*(i%3);
            var bit=s.Ovoid($"Droplet {i}",land,SZ,.22f,.3f,sky,Surface.Plasma);
            Arc(bit,land,new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.1f),1.4f+.4f*(i%3),8);
            Brief(bit,T+.01f*i,.5f+.05f*(i%3));bit.Lavish=i>4;
        }
        foreach(int m in c.Marks){
            var at=W(Places[m]-c.Centre)/size;
            Brief(s.Light($"Drenched {m}",at+SZ*1.1f,2.3f,pale,Surface.Starburst,.9f),T+.02f,.26f,.3f);
            Brief(s.Floor($"Ripple {m}",at+SZ*.1f,2.8f,gold,Surface.Wave,.8f),T+.05f,.45f,.2f).Lavish=true;
        }
        s.Lasts(T+1.15f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        return born+fall;
    }

    // ── Furrow · stone ploughshare ───────────────────────────────────────────
    // A stone ploughshare breaks surface before the caster and cuts a furrow
    // toward the enemy. It heaves at the end and its clods pelt every foe.
    float F79Furrow(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color clay=Rgb(.56f,.26f,.18f),slate=Rgb(.3f,.36f,.48f),straw=Rgb(.82f,.7f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),T=hit-born,cut=.4f,heave=T-.23f;
        c.Beats(formed:born+.3f,act:born+cut,settle:hit+.1f,end:hit+.9f);
        var dir=K9Dir(c);
        var s=c.Stage(born,c.Source,Heading(dir));
        float gap=Math.Max(4,F78Local(c.Source,dir,c.Centre).X),near=1.4f,far=Math.Max(near+1.2f,gap-1.7f);
        var home=new Vector3(near,0,0);
        Ground(s,home,2.2f,main,light,false,T+.85f);
        var share=s.Hub("Share",home);
        share.Path.AddRange([home-SZ*1.4f,home,home,new(far,0,0),new(far,0,0),new(far,0,-1.6f)]);
        share.PathAt.AddRange([.03f,.2f,cut,heave,T+.25f,T+.6f]);
        // The nose kicks up as it throws.
        share.Hinge=SY;share.Turn.AddRange([(0,0),(heave-.02f,0),(heave+.07f,-24),(heave+.2f,-8),(T+.25f,0)]);
        share.Animate=(p,t)=>{if(t>cut&&t<heave)p.Node.Position+=SZ*(.03f*MathF.Sin(t*60));};
        Piece P(Piece p)=>On(p,share);
        P(s.Limb("Point",home+new Vector3(-.1f,0,.3f),home+new Vector3(1.05f,0,.08f),.7f,slate,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        P(s.Add("Mouldboard",Shape.BevelBlock,home+new Vector3(-.25f,.12f,.5f),1.2f,.56f,slate*.85f,Surface.Runestone,new(0,-22,18)));
        P(s.Ovoid("Wing",home+new Vector3(-.5f,.42f,.62f),new(1,-.5f,.5f),.5f,1.2f,slate,Surface.Runestone));
        P(s.Limb("Beam",home+new Vector3(-.2f,0,.72f),home+new Vector3(-1.7f,0,1.3f),.22f,slate*.7f,Surface.Runestone)).Segments=6;
        for(int j=0;j<3;j++){
            var band=P(s.Add($"Binding {j}",Shape.Torus,home+new Vector3(-.5f-.45f*j,0,.84f+.17f*j),.34f,.34f,straw,Surface.Plain,Aim(new Vector3(-1.5f,0,.58f))));
            band.Thickness=.3f;band.Segments=12;band.StartAt=.2f+.03f*j;
        }
        for(int side=-1;side<=1;side+=2)
            P(s.Limb($"Stilt {side}",home+new Vector3(-1.6f,0,1.26f),home+new Vector3(-2.15f,side*.34f,1.95f),.12f,straw,Surface.Bark));
        // The furrow opens behind the share, a length at a time, with a ridge of clay thrown up each side.
        const int cuts=8;
        for(int k=0;k<cuts;k++){
            float x0=near+(far-near)*k/cuts,x1=near+(far-near)*(k+1)/cuts,mid=(x0+x1)*.5f,len=x1-x0;
            float when=cut+(heave-cut)*(k+.6f)/cuts;
            var trench=s.Add($"Trench {k}",Shape.Rect,new(mid,0,.06f),len*1.25f,.8f,Rgb(.06f,.03f,.02f),Surface.Veil,new(90,0,0));
            trench.Blend=Blend.Alpha;trench.StartAt=when;trench.FadeIn=.06f;
            for(int side=-1;side<=1;side+=2){
                var ridge=s.Ovoid($"Ridge {k}/{side}",new(mid,side*.46f,.08f),SX,.36f,len*1.15f,side<0?clay:clay*.82f,Surface.Runestone);
                Sprout(ridge,when,.12f,.2f);ridge.Lavish=k%2==1&&side>0;
            }
            if(k%2==0)Brief(s.Floor($"Fresh {k}",new(mid,0,.09f),1.5f,main,Surface.Fracture,.85f),when,.5f,.5f).Lavish=k%4==2;
        }
        var mouth=new Vector3(far+.5f,0,.5f);
        Brief(s.Light("Heave",mouth,3,light,Surface.Starburst,.9f),heave,.24f,.3f);
        Brief(s.Floor("Heave ring",new(far,0,.1f),3.6f,main,Surface.Wave,.85f),heave,.45f,.2f);
        int n=0;
        foreach(int m in c.Marks){
            var at=F78Local(c.Source,dir,Places[m]);
            for(int i=0;i<3;i++){
                var clod=s.Add($"Clod {m}/{i}",Shape.BevelBlock,mouth,.3f+.08f*i,.26f+.05f*i,i==1?slate:clay,Surface.Runestone,new(i*40,25,n*60));
                Arc(clod,mouth+new Vector3(0,.3f*(i-1),0),at+new Vector3(-.15f,.2f*(i-1),.5f+.4f*i),1.5f+.3f*i,10);
                Brief(clod,heave+.015f*i,T-heave);clod.FadeOut=.05f;clod.SwingDegrees=320;clod.Lavish=i==2;
            }
            Brief(s.Light($"Pelt {m}",at+SZ,2.2f,light,Surface.Starburst,.9f),T-.01f,.24f,.3f);
            Brief(s.Floor($"Scatter {m}",at+SZ*.09f,2.4f,main,Surface.Wave,.8f),T,.4f,.25f).Lavish=true;
            var dust=s.Light($"Dust {m}",at+SZ*.5f,1.9f,clay.Lerp(Rgb(.6f,.5f,.42f),.6f),Surface.Smoke,.5f);
            Brief(dust,T,.7f,.5f);dust.Travel=SZ*.8f;
            for(int i=0;i<2;i++){
                float a=n+i*2.6f;
                var crumb=s.Add($"Crumb {m}/{i}",Shape.BevelBlock,at,.18f,.14f,clay*.8f,Surface.Runestone,new(i*70,30,0));
                Arc(crumb,at+SZ*.8f,at+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.08f),.6f,6);
                Brief(crumb,T,.4f);crumb.SwingDegrees=260;crumb.Lavish=true;
            }
            n++;
        }
        s.Lasts(T+.85f);
        Quake(c,born+.05f,.05f,.2f);Quake(c,born+cut,.035f,heave-cut);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.35f,3);
        return born+cut;
    }

    // ── Fault Sign · rune chisel ─────────────────────────────────────────────
    // A giant chisel stands on the floor before the enemy and a mallet drives it
    // once. A cracked rune opens under the line and brands a mark under each foe.
    float F79FaultSign(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.58f,.5f,.4f),amber=Rgb(1,.66f,.16f),moss=Rgb(.26f,.48f,.2f),wood=Rgb(.5f,.33f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),T=hit-born,strike=T-.05f;
        c.Beats(formed:born+.46f,act:hit-.18f,settle:hit+.1f,end:hit+.85f);
        var dir=K9Dir(c);
        // It stands between the lines, where there is headroom for a stout chisel and the mallet over it.
        float back=Math.Clamp(new Vector2(c.Line.X,c.Line.Z).Length()*.5f,2.4f,3.2f);
        var seat=K9Open(c.Centre-dir*back,1.1f,-dir);
        // Open floor is not enough: the chisel and its mallet stand over three units tall, so from the camera
        // they cover any unit straight upstage of them. Each spot is scored by its floor room and by how far its
        // tall parts pass to the side of every unit they would stand in front of, and the clearest one near wins.
        float Clear(Vector3 at)
        {
            float room=3;
            foreach(var unit in Places.Values){
                room=Math.Min(room,new Vector2(unit.X-at.X,unit.Z-at.Z).Length());
                float span=unit.Z-eye.Z;
                if(Math.Abs(span)<.01f)continue;
                // Where the sight line to the unit's feet crosses the chisel's depth.
                float t=(at.Z-eye.Z)/span;
                if(t<=0||t>=1||eye.Y*(1-t)>3.4f)continue;
                room=Math.Min(room,Math.Abs(eye.X+t*(unit.X-eye.X)-at.X));
            }
            return room;
        }
        var first=seat;
        float clearest=Math.Min(Clear(first),1.9f);
        for(int ring=1;ring<=4;ring++)
            for(int i=0;i<12;i++){
                float a=i*MathF.Tau/12+ring*.26f,r=.8f*ring;
                var at=first+new Vector3(MathF.Cos(a),0,MathF.Sin(a))*r;
                float value=Math.Min(Clear(at),1.9f)-.12f*r+.05f*(-dir).Dot(at-first);
                if(value>clearest){clearest=value;seat=at;}
            }
        var s=c.Stage(born,seat,Heading(dir));
        var heart=F78Local(seat,dir,c.Centre);
        var stain=s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.04f,.03f,.03f),Surface.Veil,.65f);stain.Blend=Blend.Alpha;
        // The chisel drops in point first, stands, and is driven half a unit into the floor. It is as tall as
        // a unit and stout. Its drop starts low and it grows as it falls, so the frame fit does not shrink it.
        var drive=s.Hub("Chisel",default);
        drive.Path.AddRange([SZ*1.3f,Vector3.Zero,Vector3.Zero,-SZ*.5f,-SZ*.5f,-SZ*3.2f]);
        drive.PathAt.AddRange([0,.22f,strike,strike+.05f,T+.4f,T+.72f]);
        drive.Sizes.AddRange([(0,.35f),(.2f,1)]);
        Piece H(Piece p)=>On(p,drive);
        H(s.Limb("Edge",new(0,0,.9f),new(0,0,.04f),1.1f,granite*.85f,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        H(s.Limb("Shank",new(0,0,.8f),new(0,0,1.75f),.72f,granite,Surface.Masonry)).Segments=6;
        H(s.Ovoid("Struck head",new(0,0,1.8f),SZ,1.05f,.4f,granite*.9f,Surface.Runestone));
        for(int j=0;j<2;j++){
            var inlay=H(s.Add($"Inlay {j}",Shape.Torus,new(0,0,1+.56f*j),.86f,.86f,amber,Surface.Plain));
            inlay.Thickness=.3f;inlay.Segments=12;
        }
        var cord=H(s.Add("Moss cord",Shape.Torus,new(0,0,1.28f),.9f,.9f,moss,Surface.Plain));
        cord.Thickness=.34f;cord.Segments=12;
        for(int j=0;j<3;j++)
            H(s.Ovoid($"Moss {j}",new(.38f*MathF.Cos(j*2.2f),.38f*MathF.Sin(j*2.2f),1.36f+.12f*j),SZ,.34f,.26f,moss*.85f,Surface.Plasma)).Lavish=j==2;
        var glow=H(s.Light("Rune glow",new(0,0,1.2f),2,amber,Surface.ThunderSigil,.7f));
        glow.StartAt=.3f;glow.FadeIn=.2f;
        // The mallet swings on its grip: wound back, down once, a short rebound, then gone.
        const float begun=.26f;
        float blow=strike-begun;
        var grip=new Vector3(-1.35f,0,2.4f);
        var swing=s.Hub("Mallet",grip);
        swing.StartAt=begun;swing.GrowFrom=.2f;swing.Duration=.16f;
        swing.Hinge=SY;swing.Turn.AddRange([(0,-36),(blow-.16f,-50),(blow,0),(blow+.05f,-10),(blow+.2f,-6)]);
        swing.Sizes.AddRange([(0,1),(blow+.3f,1),(blow+.5f,.05f)]);
        Piece M(Piece p)=>On(p,swing);
        M(s.Add("Mallet head",Shape.BevelBlock,new(0,0,2.4f),1.5f,.8f,granite*.8f,Surface.Masonry,new(0,0,90)));
        M(s.Limb("Haft",grip,new(-.1f,0,2.4f),.3f,wood,Surface.Bark));
        for(int side=-1;side<=1;side+=2){
            var cap=M(s.Add($"Cap {side}",Shape.Torus,new(0,side*.55f,2.4f),.95f,.95f,amber,Surface.Plain,new(90,0,0)));
            cap.Thickness=.2f;cap.Segments=14;
        }
        Brief(s.Light("Ring out",new(0,0,2.1f),3,Colors.White.Lerp(light,.5f),Surface.Starburst,1),strike-.02f,.22f,.3f);
        Brief(s.Floor("Driven",new(0,0,.1f),3,main,Surface.Wave,.9f),strike,.4f,.2f);
        Brief(s.Floor("Split",new(0,0,.08f),2.6f,amber,Surface.Fracture,.95f),strike,.8f,.4f);
        Brief(s.Streak("Crack run",new(.2f,0,.12f),new(heart.X,heart.Y,.12f),.7f,amber,.9f),strike,.5f,.3f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.4f;
            var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.2f+.04f*(i%3),.15f,granite,Surface.Runestone,new(i*50,20,i*80));
            Arc(chip,new(0,0,.3f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.08f),.8f,8);
            Brief(chip,strike+.01f*i,.42f);chip.SwingDegrees=280;chip.Lavish=i>2;
        }
        // The rune under the line, and a branch of it to each foe.
        float wide=Math.Clamp(c.Spread*1.7f,3.6f,6.4f);
        var under=s.Floor("Rune shade",new(heart.X,heart.Y,.05f),wide,Rgb(.05f,.03f,.02f),Surface.Veil,.6f);
        under.Blend=Blend.Alpha;under.StartAt=strike;
        var sign=s.Floor("Rune",new(heart.X,heart.Y,.09f),wide,amber,Surface.ThunderSigil,.9f);
        sign.StartAt=strike+.03f;sign.FadeIn=.06f;
        Brief(s.Floor("Rune cracks",new(heart.X,heart.Y,.08f),wide*1.05f,main,Surface.Fracture,.8f),strike+.03f,.9f,.6f);
        foreach(int m in c.Marks){
            var at=F78Local(seat,dir,Places[m]);
            Brief(s.Streak($"Branch {m}",new(heart.X,heart.Y,.12f),at with{Z=.12f},.5f,amber,.9f),strike+.03f,.4f,.3f);
            var brand=s.Floor($"Brand {m}",at with{Z=.1f},2.2f,amber,Surface.Sundial,.9f);
            brand.StartAt=T;brand.FadeIn=.06f;brand.SpinDegreesPerSecond=30;
            Brief(s.Floor($"Brand ring {m}",at with{Z=.11f},2.8f,main,Surface.Wave,.8f),T,.4f,.3f).Lavish=true;
            Brief(s.Light($"Marked {m}",at+SZ*1.1f,2,light,Surface.Starburst,.85f),T-.01f,.24f,.3f);
        }
        s.Lasts(T+.8f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,3);
        return born+strike;
    }

    // ── Stone Hammer · obsidian maul ─────────────────────────────────────────
    // Dark only. The warden runs in as a maul of black volcanic glass on a wine-red
    // haft comes down on the target. The head shatters and its green-edged shards
    // stab into the floor in a ring round the target's feet.
    float F79StoneHammer(Casting c)
    {
        c.Tone=null;
        Color glass=Rgb(.07f,.06f,.1f),sheen=Rgb(.2f,.17f,.28f),wine=Rgb(.46f,.07f,.15f),fel=Rgb(.4f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),blow=hit-born;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float crown=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.95f,1.2f,2.3f);
            var s=c.Stage(born,Places[m],Heading(dir));
            var stain=s.Floor("Stain",new(0,0,.05f),2.8f,Rgb(.03f,.01f,.04f),Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=blow;
            // The maul turns about its grip on the caster's side and ends with its head on the target.
            var grip=new Vector3(-1.75f,0,1.05f);
            var head=new Vector3(0,0,crown);
            var along=(head-grip).Normalized();
            var perp=new Vector3(along.Z,0,-along.X);
            float cant=Mathf.RadToDeg(MathF.Atan2(along.X,along.Z));
            var swing=s.Hub("Maul",grip);
            swing.GrowFrom=.15f;swing.Duration=.14f;
            swing.Hinge=SY;swing.Turn.AddRange([(0,-96),(blow-.2f,-104),(blow,0),(blow+.05f,-7),(blow+.3f,-4)]);
            Piece M(Piece p)=>On(p,swing);
            Piece Hd(Piece p){M(p);p.EndAtDuration=true;p.Duration=blow+.03f;p.FadeOut=0;return p;}
            var haft=M(s.Limb("Haft",grip-along*.5f,head+along*.1f,.17f,wine,Surface.Plank));
            Brief(haft,0,blow+.34f);haft.FadeOut=.1f;
            var butt=M(s.Ovoid("Butt",grip-along*.55f,along,.26f,.3f,glass,Surface.Runestone));
            Brief(butt,0,blow+.34f);butt.FadeOut=.1f;
            Hd(s.Add("Head",Shape.BevelBlock,head,1.15f,.64f,glass,Surface.Runestone,new(0,cant,0)));
            for(int side=-1;side<=1;side+=2){
                Hd(s.Limb($"Facet {side}",head+perp*(side*.5f),head+perp*(side*.92f),.6f,sheen,Surface.Runestone,kind:Shape.Cone)).Segments=6;
                Hd(s.Streak($"Seam {side}",head+perp*(side*.1f)+SY*.34f,head+perp*(side*.85f)+SY*.34f,.16f,fel,.85f));
            }
            for(int j=0;j<2;j++){
                var collar=Hd(s.Add($"Collar {j}",Shape.Torus,head-along*(.42f+.2f*j),.3f,.3f,wine*1.2f,Surface.Plain,Aim(along)));
                collar.Thickness=.32f;collar.Segments=12;
            }
            Hd(s.Light("Edge light",head,1.4f,fel,Surface.Corona,.5f));
            Brief(s.Light("Shatter",head,3.4f,Colors.White.Lerp(fel,.6f),Surface.Starburst,1),blow-.02f,.26f,.3f);
            Brief(s.Floor("Crack",new(0,0,.09f),3,fel,Surface.Fracture,.95f),blow,.75f,.4f);
            Brief(s.Floor("Shock",new(0,0,.12f),3.6f,wine*1.6f,Surface.Wave,.9f),blow,.45f,.2f);
            // Seven shards of the head stab down and stand in a ring.
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+.3f,tall=.8f+.22f*(i%3);
                var lean=new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),1).Normalized();
                var stand=new Vector3(.98f*MathF.Cos(a),.98f*MathF.Sin(a),0)+lean*(tall*.4f);
                var shard=s.Add($"Shard {i}",Shape.FacetedBlade,stand,.36f,tall,i%2==0?glass:sheen,Surface.Runestone,Aim(lean));
                shard.Path.AddRange([head,stand+SZ*.5f,stand,stand,stand-SZ*(tall+.2f)]);
                shard.PathAt.AddRange([0,.07f,.11f,.7f,.9f]);
                shard.StartAt=blow+.008f*i;shard.Duration=.9f;shard.EndAtDuration=true;shard.FadeOut=.06f;shard.Lavish=i%3==2;
                var edge=s.Add($"Shard edge {i}",Shape.FacetedBlade,stand,.42f,tall+.06f,fel,Surface.Plasma,Aim(lean),.38f);
                edge.Path.AddRange(shard.Path);edge.PathAt.AddRange(shard.PathAt);
                edge.StartAt=shard.StartAt;edge.Duration=.9f;edge.EndAtDuration=true;edge.FadeOut=.15f;edge.Lavish=i%2==1;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.8f;
                var bit=s.Add($"Splinter {i}",Shape.FacetedBlade,head,.16f,.4f,sheen,Surface.Runestone,new(i*60,40,i*30));
                Arc(bit,head,new Vector3(1.7f*MathF.Cos(a),1.7f*MathF.Sin(a),.1f),.9f,8);
                Brief(bit,blow,.45f);bit.SwingDegrees=420;bit.Lavish=i>1;
            }
            var smoke=s.Light("Glass dust",new(0,0,.9f),2.2f,Rgb(.14f,.1f,.2f),Surface.Smoke,.5f);
            smoke.Blend=Blend.Alpha;Brief(smoke,blow+.03f,.7f,.6f);smoke.Travel=SZ*.8f;smoke.Lavish=true;
            s.Lasts(blow+.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,24,true);
        return hit;
    }

    // ── Granite Keep · granite gatehouse ─────────────────────────────────────
    // A gate arch between two squat towers breaks up through the floor in front
    // of the party. Its stone doors slam outward and throw a shock into the enemy
    // line, swing back and are barred, and the crest over the arch lights over
    // each ally. The gatehouse sinks course by course.
    float F79GraniteKeep(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.44f,.44f,.46f),shade=Rgb(.3f,.3f,.33f),moss=Rgb(.25f,.46f,.2f),banner=Rgb(.72f,.12f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),T=hit-born,slam=T-.2f,sink=T+.7f;
        c.Beats(formed:born+.6f,act:hit-.22f,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        var party=F78Side(c);
        var middle=party.Length>0?party.Aggregate(Vector3.Zero,(sum,spot)=>sum+spot)/party.Length:c.Source;
        var seat=K9Open(middle+dir*2.7f,1.2f,dir);
        var s=c.Stage(born,seat,Heading(dir));
        float gap=Math.Max(3,F78Local(seat,dir,c.Centre).X);
        Ground(s,Vector3.Zero,5,main,light,false,T+1.22f);
        // It heaves up shuddering, and goes back down in three drops.
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3.6f,Vector3.Zero,Vector3.Zero,-SZ*1.1f,-SZ*1.1f,-SZ*2.2f,-SZ*2.2f,-SZ*3.7f]);
        rise.PathAt.AddRange([.05f,.5f,sink,sink+.1f,sink+.17f,sink+.27f,sink+.34f,sink+.46f]);
        rise.Animate=(p,t)=>{if(t<.5f)p.Node.Position+=SX*(.03f*MathF.Sin(t*70));};
        Piece R(Piece p)=>On(p,rise);
        for(int side=-1;side<=1;side+=2){
            float y=side*1.8f;
            for(int k=0;k<3;k++){
                var course=R(s.Add($"Course {side}/{k}",Shape.Cylinder,new(0,y,.44f+.88f*k),1.36f-.06f*k,.9f,k%2==0?granite:shade,Surface.Masonry));
                course.Segments=8;
            }
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+.4f;
                R(s.Add($"Merlon {side}/{k}",Shape.BevelBlock,new(.5f*MathF.Cos(a),y+.5f*MathF.Sin(a),2.82f),.34f,.34f,granite,Surface.Masonry)).Lavish=k%2==1;
            }
            R(s.Ovoid($"Moss cap {side}",new(-.1f,y+side*.1f,2.68f),SZ,.9f,.26f,moss,Surface.Plasma));
            R(s.Ovoid($"Moss foot {side}",new(.45f,y+side*.5f,.2f),SZ,.7f,.3f,moss*.85f,Surface.Plasma)).Lavish=true;
            for(int face=-1;face<=1;face+=2){
                var cloth=R(s.Add($"Banner {side}/{face}",Shape.Rect,new(face*.74f,y,2.35f),.62f,1.3f,banner,Surface.Plain,new(0,0,90)));
                cloth.Offset=new(0,0,-.65f);cloth.StartAt=.3f;cloth.Lavish=face>0;
            }
            R(s.Add($"Corbel {side}",Shape.BevelBlock,new(0,side*.95f,2.12f),.45f,.38f,granite,Surface.Masonry,new(0,0,90)));
        }
        R(s.Add("Lintel",Shape.BevelBlock,new(0,0,2.5f),2.5f,.52f,shade,Surface.Masonry,new(0,0,90)));
        R(s.Ovoid("Crest",new(0,0,3.02f),SX,.86f,.4f,banner,Surface.Carving));
        var emblem=R(s.Light("Crest light",new(0,0,3.02f),1.3f,light,Surface.ThunderSigil,.8f));
        emblem.StartAt=T+.05f;emblem.FadeIn=.1f;emblem.Sizes.AddRange([(0,.6f),(.12f,1.5f),(.4f,1)]);
        // Two leaves of three stone planks each, hung on the towers.
        for(int side=-1;side<=1;side+=2){
            var hingeAt=new Vector3(.3f,side*1.04f,0);
            var leaf=R(s.Hub($"Door {side}",hingeAt));
            leaf.Hinge=SZ;
            leaf.Turn.AddRange([(0,0),(slam-.02f,0),(slam+.08f,side*112),(T+.25f,side*112),(T+.42f,0),(T+.46f,side*5),(T+.5f,0)]);
            for(int k=0;k<3;k++)
                On(s.Add($"Plank {side}/{k}",Shape.BevelBlock,hingeAt+new Vector3(0,-side*(.18f+.33f*k),1.1f),2.2f,.32f,k==1?shade:granite,Surface.Masonry,new(0,-90,0)),leaf);
            for(int k=0;k<2;k++)
                On(s.Add($"Strap {side}/{k}",Shape.BevelBlock,hingeAt+new Vector3(.17f,-side*.5f,.6f+k),1,.1f,moss*.6f,Surface.Runestone,new(0,0,90)),leaf).Lavish=k==1;
        }
        var bar=R(s.Add("Bar",Shape.BevelBlock,new(.56f,0,1.25f),2.1f,.2f,shade*.8f,Surface.Runestone,new(0,0,90)));
        bar.Path.AddRange([new(.56f,0,3),new(.56f,0,1.25f)]);bar.PathAt.AddRange([0,.08f]);
        bar.StartAt=T+.45f;
        // The slam and what it throws at the enemy.
        Brief(s.Light("Slam",new(1.1f,0,1.3f),4.2f,light,Surface.Starburst,.95f),slam+.05f,.26f,.3f);
        var front=s.Floor("Shock",new(1,0,.12f),3,main,Surface.Wave,.9f);
        Brief(front,slam+.06f,.5f,.5f);front.GrowTo=3.2f;
        for(int j=0;j<4;j++){
            float y=(j-1.5f)*.7f,z=.5f+.4f*(j%2);
            var gust=s.Streak($"Slam wind {j}",new(1,y,z),new(3,y,z),.5f,j%2==0?light:main,.8f);
            Brief(gust,slam+.06f+.01f*j,.24f);gust.Travel=SX*(gap-2.2f);gust.Lavish=j>1;
        }
        foreach(int m in c.Marks){
            var at=F78Local(seat,dir,Places[m]);
            Brief(s.Light($"Struck {m}",at+SZ*1.1f,2.4f,light,Surface.Starburst,.9f),T-.01f,.26f,.3f);
            Brief(s.Floor($"Thrown {m}",at+SZ*.1f,2.8f,main,Surface.Wave,.85f),T,.45f,.25f).Lavish=true;
            for(int i=0;i<2;i++){
                float a=i*2.6f+m;
                var chip=s.Add($"Grit {m}/{i}",Shape.BevelBlock,at,.2f,.16f,i==0?granite:shade,Surface.Runestone,new(i*60,25,0));
                Arc(chip,at+new Vector3(-.3f,0,.9f),at+new Vector3(.9f+.3f*MathF.Cos(a),.7f*MathF.Sin(a),.08f),.6f,6);
                Brief(chip,T,.4f);chip.SwingDegrees=280;chip.Lavish=i==1;
            }
            var dust=s.Light($"Dust {m}",at+SZ*.5f,2,Rgb(.52f,.5f,.48f),Surface.Smoke,.45f);
            Brief(dust,T,.7f,.5f);dust.Travel=new Vector3(.9f,0,.6f);dust.Lavish=true;
        }
        // The crest over each of the caster's side.
        for(int k=0;k<party.Length;k++){
            var at=F78Local(seat,dir,party[k]);
            var ward=s.Light($"Crest {k}",at+SZ*2.4f,1.1f,light,Surface.ThunderSigil,.9f);
            Brief(ward,T+.1f,.7f,.4f);ward.Travel=-SZ*.5f;
            Brief(s.Floor($"Ward {k}",at with{Z=.09f},2.2f,main,Surface.Corona,.8f),T+.12f,.7f,.5f);
            Brief(s.Streak($"Ward beam {k}",at+SZ*2.6f,at+SZ*.3f,.5f,light,.6f),T+.1f,.4f,.5f).Lavish=true;
        }
        s.Lasts(T+1.22f);
        Quake(c,born+.05f,.07f,.4f);Quake(c,born+slam+.05f,.08f,.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        return born+slam;
    }

    // ── Seed Shot · samara seed ──────────────────────────────────────────────
    // A one-winged maple seed spins off the sapling's crown, whirls across on its
    // wing and cracks open on the target. The husk halves flutter down.
    float F80SeedShot(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color chestnut=Rgb(.42f,.24f,.12f),leaf=Rgb(.3f,.56f,.2f),gold=Rgb(.9f,.78f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),fly=hit-born;
        c.Beats(formed:born+.1f,act:born+.14f,settle:hit+.08f,end:hit+.75f);
        float crown=Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,1.6f),1,2.6f)+.25f;
        foreach(int m in c.Marks){
            var to=Places[m]-c.Source;to.Y=0;
            float reach=Math.Max(1.5f,to.Length());
            var dir=to.Length()>.1f?to.Normalized():K9Dir(c);
            var s=c.Stage(born,c.Source,Heading(dir));
            var start=new Vector3(.2f,0,crown);
            var end=new Vector3(reach,0,1.05f);
            // The seed turns about its nut like a rotor as it crosses.
            var seed=s.Hub("Seed",start);
            Arc(seed,start,end,.9f,12);
            seed.Duration=fly;
            seed.Animate=(p,t)=>F78Spin(p,t*24);
            Piece S(Piece p){On(p,seed);p.EndAtDuration=true;p.Duration=fly;p.FadeOut=0;return p;}
            S(s.Ovoid("Nut",start,SX,.26f,.38f,chestnut,Surface.Bark));
            S(K9Card(s,"Wing",start+SX*.1f,.44f,1.05f,leaf,Surface.Leaf,new(84,0,90)));
            S(s.Limb("Rib",start+new Vector3(.1f,.16f,.02f),start+new Vector3(1.1f,.12f,.04f),.05f,gold,Surface.Plain));
            S(s.Light("Glint",start,.9f,light,Surface.Spark,.7f));
            Brief(s.Light("Flick",start,1.3f,light,Surface.Starburst,.8f),0,.18f,.4f);
            for(int j=1;j<=3;j++){
                float f=j/4f;
                var at=start.Lerp(end,f)+SZ*(4*f*(1-f)*.9f);
                var eddy=s.Add($"Eddy {j}",Shape.Torus,at,.5f,.5f,j==2?gold:leaf,Surface.Plain,default,.6f);
                eddy.Thickness=.07f;eddy.Segments=18;Brief(eddy,fly*f,.24f,.6f);eddy.GrowTo=1.6f;eddy.Lavish=j==2;
            }
            Brief(s.Light("Crack",end,2.2f,light,Surface.Starburst,.95f),fly-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(reach,0,.08f),2.2f,main,Surface.Wave,.8f),fly,.4f,.25f);
            var mark=s.Floor("Mark",new(reach,0,.05f),1.8f,Rgb(.04f,.05f,.03f),Surface.Veil,.5f);
            mark.Blend=Blend.Alpha;mark.StartAt=fly;mark.FadeIn=.05f;
            for(int side=-1;side<=1;side+=2){
                var husk=s.Ovoid($"Husk {side}",end,SX,.24f,.3f,side<0?chestnut:chestnut*1.25f,Surface.Bark);
                var rest=new Vector3(reach+.25f,side*.7f,.1f);
                for(int k=0;k<=8;k++){
                    float u=k/8f;
                    husk.Path.Add(end.Lerp(rest,u)+new Vector3(0,side*.25f*MathF.Sin(u*MathF.Tau*1.5f),.35f*MathF.Sin(u*MathF.PI)));
                }
                husk.Origin=husk.Path[0];
                Brief(husk,fly,.55f);husk.SwingDegrees=side*300;husk.FadeOut=.1f;
            }
            var loose=K9Card(s,"Loose wing",end,.4f,.95f,leaf,Surface.Leaf,new(80,0,60));
            loose.Path.AddRange([end,end+new Vector3(.5f,.5f,.4f),end+new Vector3(.9f,-.2f,-.3f),new(reach+1.2f,.3f,.1f)]);
            Brief(loose,fly,.6f);loose.SwingDegrees=400;loose.Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                var kernel=s.Ovoid($"Kernel {i}",end,SZ,.1f,.12f,gold,Surface.Plasma);
                Arc(kernel,end,new Vector3(reach+.8f*MathF.Cos(a),.8f*MathF.Sin(a),.08f),.5f,6);
                Brief(kernel,fly,.36f);kernel.Lavish=i==2;
            }
            s.Lasts(fly+.62f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        }
        return born+.03f;
    }

    // ── Bell Glass · garden cloche ───────────────────────────────────────────
    // A glass bell with a brass knob lowers over each ally onto a terracotta
    // saucer, mists green inside as the ally mends, and lifts off on its knob.
    // A ring of damp soil stays a moment.
    float F80BellGlass(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.45f,.85f,.82f),brass=Rgb(.85f,.68f,.25f),terracotta=Rgb(.66f,.3f,.2f),mist=Rgb(.4f,.85f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),T=hit-born,lift=T+.32f;
        c.Beats(formed:born+.42f,act:hit-.12f,settle:hit+.1f,end:hit+.95f);
        int n=0;
        foreach(int m in c.Marks){
            float body=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            float wide=Math.Clamp(body*1.05f,1.7f,2.6f),wall=body*.62f,tall=wall+wide*.5f,lag=.03f*n;
            var s=c.Stage(born,Places[m]);
            var soil=s.Floor("Damp soil",new(0,0,.05f),wide*1.5f,Rgb(.07f,.05f,.03f),Surface.Veil,.7f);
            soil.Blend=Blend.Alpha;soil.FadeIn=.2f;
            var saucer=s.Add("Saucer",Shape.Torus,new(0,0,.08f),wide*1.12f,wide*1.12f,terracotta,Surface.Plain);
            saucer.Thickness=.07f;saucer.Segments=28;Sprout(saucer,lag,.2f,.3f);
            saucer.Sizes.AddRange([(0,1),(lift+.35f-lag,1),(lift+.55f-lag,.6f)]);
            // The bell comes down from above, stands, and is lifted away.
            var bell=s.Hub("Bell",default);
            bell.Path.AddRange([SZ*3,Vector3.Zero,Vector3.Zero,SZ*3.2f]);
            bell.PathAt.AddRange([lag,lag+.3f,lift,lift+.3f]);
            Piece B(Piece p){On(p,bell);p.EndAtDuration=true;p.Duration=lift+.32f;p.FadeIn=.15f;p.FadeOut=.15f;return p;}
            var dome=B(s.Add("Dome",Shape.Sphere,new(0,0,wall),wide,wide,glass,Surface.Plasma,default,.2f));
            dome.Segments=24;dome.UvScroll=new(.03f,.05f);
            B(s.Add("Wall",Shape.Cylinder,new(0,0,wall*.5f),wide,wall,glass,Surface.Plasma,default,.16f)).Segments=24;
            var rim=B(s.Add("Rim",Shape.Torus,new(0,0,.1f),wide,wide,glass*.8f,Surface.Plain));
            rim.Thickness=.05f;rim.Segments=28;
            var collar=B(s.Add("Collar",Shape.Torus,new(0,0,tall-.02f),.3f,.3f,brass,Surface.Plain));
            collar.Thickness=.4f;collar.Segments=12;
            B(s.Limb("Stem",new(0,0,tall-.06f),new(0,0,tall+.1f),.1f,brass*.8f,Surface.Bronze));
            B(s.Ovoid("Knob",new(0,0,tall+.16f),SZ,.3f,.3f,brass,Surface.Bronze));
            B(s.Light("Sheen",new(-wide*.25f,-wide*.3f,wall+wide*.2f),.5f,Colors.White,Surface.Spark,.7f));
            for(int i=0;i<2;i++){
                float a=i*2.4f+n;
                var drip=B(s.Light($"Drip {i}",new(wide*.5f*MathF.Cos(a),wide*.5f*MathF.Sin(a),wall),.3f,glass,Surface.Spark,.9f));
                drip.StartAt=T-.1f+.1f*i;drip.Duration=.35f;drip.Travel=-SZ*(wall-.2f);drip.Lavish=true;
            }
            // Green mist fills the glass while the ally mends.
            for(int i=0;i<3;i++){
                float when=lag+.34f+.07f*i;
                var fog=s.Light($"Mist {i}",new(.25f*(i-1),.1f*(i%2),.5f+.4f*i),wide*.8f,mist,Surface.Smoke,.4f);
                Brief(fog,when,lift+.05f-when,.5f);fog.FadeOut=.25f;fog.Travel=SZ*.4f;fog.Lavish=i==2;
            }
            Brief(s.Light("Mend",new(0,0,body*.6f),wide*1.2f,Colors.White.Lerp(mist,.5f),Surface.Starburst,.85f),T-.02f,.36f,.4f);
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var bud=s.Light($"Bud {i}",new(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.3f),.4f,i%2==0?light:mist,Surface.Spark,.95f);
                Brief(bud,T+.04f*i,.5f);bud.Travel=SZ*(body*.8f);bud.Lavish=i>2;
            }
            Brief(s.Floor("Ring",new(0,0,.09f),wide*1.4f,main,Surface.Corona,.8f),T,.6f,.5f);
            s.Lasts(lift+.6f);
            n++;
        }
        return born+.1f;
    }

    // ── Fresh Rain · watering can ────────────────────────────────────────────
    // A dented tin watering can swings up upstage of the party on its hoop handle,
    // tips over, and its rose showers every ally. Grime runs off them into a dark
    // ring on the soil.
    float F80FreshRain(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color tin=Rgb(.42f,.5f,.58f),copper=Rgb(.85f,.45f,.2f),leaf=Rgb(.3f,.6f,.22f),bright=Rgb(.8f,.95f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),T=hit-born,tip=T-.3f;
        c.Beats(formed:born+.45f,act:hit-.32f,settle:hit+.1f,end:hit+.95f);
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.7f),1.2f,new Vector3(0,0,-1));
        var aim=c.Centre-seat;aim.Y=0;
        aim=aim.Length()>.2f?aim.Normalized():new Vector3(0,0,1);
        var s=c.Stage(born,seat,Heading(aim));
        var shade=s.Floor("Shade",new(0,0,.05f),2.2f,Rgb(.03f,.04f,.05f),Surface.Veil,.5f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.2f;
        // The can hangs from the top of its hoop. Tipping the hoop swings the tank back and the rose down.
        const float lean=48;
        var top=new Vector3(0,0,3.1f);
        var hoop=s.Hub("Hoop",top);
        for(int k=0;k<=8;k++){
            float u=k/8f;
            hoop.Path.Add(new Vector3(-1.6f,0,.4f).Lerp(top,u)+SZ*(.5f*MathF.Sin(u*MathF.PI)));hoop.PathAt.Add(.36f*u);
        }
        hoop.GrowFrom=.3f;hoop.Duration=.3f;
        hoop.Hinge=SY;hoop.Turn.AddRange([(0,-30),(.3f,10),(.42f,0),(tip-.14f,-4),(tip,lean),(T+.36f,lean),(T+.56f,0)]);
        hoop.Sizes.AddRange([(0,1),(T+.58f,1),(T+.78f,.05f)]);
        Piece K(Piece p)=>On(p,hoop);
        var centre=top-SZ*1.25f;
        K(s.Add("Tank",Shape.Cylinder,centre,1.1f,1.25f,tin,Surface.Bronze)).Segments=16;
        for(int j=0;j<3;j++){
            var band=K(s.Add($"Band {j}",Shape.Torus,centre+SZ*(.52f-.52f*j),1.14f,1.14f,j==1?leaf:copper,Surface.Plain));
            band.Thickness=.06f;band.Segments=24;
        }
        K(s.Ovoid("Dent",centre+new Vector3(-.2f,-.5f,.25f),SY,.4f,.12f,tin*.6f,Surface.Bronze));
        var bail=K(s.Add("Hoop handle",Shape.Torus,top-SZ*.55f,1.1f,1.1f,tin*.8f,Surface.Plain,new(90,0,0)));
        bail.Thickness=.06f;bail.Segments=24;
        var ear=K(s.Add("Back handle",Shape.Torus,centre+new Vector3(-.62f,0,.05f),.7f,.7f,tin*.8f,Surface.Plain,new(90,0,0)));
        ear.Thickness=.1f;ear.Segments=16;
        var spout=centre+new Vector3(1.55f,0,.55f);
        K(s.Limb("Spout",centre+new Vector3(.45f,0,-.35f),spout,.2f,tin,Surface.Bronze));
        K(s.Limb("Rose",spout+new Vector3(.28f,0,.17f),spout-new Vector3(.1f,0,.06f),.5f,copper,Surface.Bronze,kind:Shape.Cone));
        K(K9Card(s,"Sprig",centre+SZ*.6f,.4f,.8f,leaf,Surface.Leaf,new(-20,0,30)));
        K(K9Card(s,"Second sprig",centre+SZ*.6f,.36f,.7f,leaf*.85f,Surface.Leaf,new(-25,0,170))).Lavish=true;
        // Where the rose ends up once the hoop has tipped.
        float turn=Mathf.DegToRad(lean);
        var lip=spout+new Vector3(.28f,0,.17f)-top;
        var pour=top+new Vector3(lip.X*MathF.Cos(turn)+lip.Z*MathF.Sin(turn),0,-lip.X*MathF.Sin(turn)+lip.Z*MathF.Cos(turn));
        Brief(s.Light("Sprinkle",pour,1.6f,light,Surface.Starburst,.8f),tip,.3f,.4f);
        int n=0;
        foreach(int m in c.Marks){
            var at=F78Local(seat,aim,Places[m]);
            float body=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            for(int i=0;i<4;i++){
                var bead=s.Light($"Shower {m}/{i}",pour,.5f,i%2==0?bright:light,Surface.Spark,.95f);
                Arc(bead,pour,at+new Vector3(.2f*MathF.Cos(i*1.7f),.2f*MathF.Sin(i*1.7f),body*.9f),1.1f+.25f*i,10);
                Brief(bead,tip+.03f+.035f*i+.01f*n,T-tip-.06f);bead.Lavish=i>1;
            }
            for(int i=0;i<5;i++){
                float a=i*2.399963f,r=.2f+.12f*(i%3);
                var low=at+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.3f);
                var rain=s.Streak($"Drop {m}/{i}",low+SZ*.8f,low,.18f,bright,.9f);
                rain.Path.AddRange([low+SZ*(body+1.2f),low]);
                Brief(rain,T-.08f+.04f*i,.24f);rain.Lavish=i>2;
            }
            Brief(s.Light($"Fresh {m}",at+SZ*(body*.6f),2.2f,light,Surface.Starburst,.8f),T,.36f,.4f);
            for(int i=0;i<2;i++){
                var grime=s.Light($"Grime {m}/{i}",at+new Vector3(.2f*(i*2-1),0,body*.7f),.9f,Rgb(.12f,.14f,.08f),Surface.Smoke,.6f);
                grime.Blend=Blend.Alpha;Brief(grime,T+.03f+.08f*i,.42f,.8f);grime.Travel=-SZ*(body*.65f);grime.Lavish=i==1;
            }
            var ring=s.Floor($"Grime ring {m}",at with{Z=.06f},2,Rgb(.06f,.07f,.04f),Surface.Corona,.75f);
            ring.Blend=Blend.Alpha;ring.StartAt=T+.25f;ring.FadeIn=.2f;
            Brief(s.Floor($"Clean ring {m}",at with{Z=.09f},2.4f,main,Surface.Wave,.8f),T+.02f,.5f,.3f);
            n++;
        }
        s.Lasts(T+.9f);
        return born+tip;
    }

    // ── Leaf Tent · leaf bower ───────────────────────────────────────────────
    // Four great leaves on red stalks rise from the soil upstage of and beside the
    // party, bend at the stalk joint and overlap into a tent. Dew runs down the
    // inside onto each ally and the leaves stand as a ward.
    float F80LeafTent(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color green=Rgb(.14f,.4f,.16f),dark=Rgb(.09f,.28f,.12f),crimson=Rgb(.62f,.1f,.18f),dew=Rgb(.7f,.82f,.98f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),T=hit-born,fold=T-.5f,leave=T+.66f;
        c.Beats(formed:born+.62f,act:hit-.5f,settle:hit+.1f,end:hit+1.15f);
        float R=Math.Clamp(c.Spread*.8f,2.2f,3.1f);
        var s=c.Stage(born,c.Centre);
        var soil=s.Floor("Soil",new(0,0,.04f),2.5f*R,Rgb(.06f,.04f,.03f),Surface.Veil,.5f);
        soil.Blend=Blend.Alpha;soil.FadeIn=.3f;
        // The four stand on the upstage half of a ring, so nothing comes between the camera and the party.
        float[] angles=[28,72,108,152];
        for(int i=0;i<4;i++){
            // Each blade is turned part of the way toward the camera and folds in only 28 degrees. Folded
            // further, or facing the ring's centre, it lies edge-on to the view and vanishes.
            float a=Mathf.DegToRad(angles[i]),lag=.07f*i,turn=(angles[i]-90)*.4f,face=Mathf.DegToRad(90+turn);
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var flat=new Vector3(-MathF.Sin(face),MathF.Cos(face),0);
            var inner=new Vector3(-MathF.Cos(face),-MathF.Sin(face),0);
            var root=radial*R;
            var joint=root+radial*.25f+SZ*1.5f;
            var patch=s.Floor($"Turned soil {i}",root+SZ*.05f,1.5f,Rgb(.07f,.04f,.03f),Surface.Veil,.75f);
            patch.Blend=Blend.Alpha;patch.StartAt=lag;patch.FadeIn=.1f;
            Brief(s.Floor($"Break {i}",root+SZ*.08f,1.7f,main,Surface.Fracture,.85f),lag,.7f,.4f);
            Brief(s.Floor($"Heave {i}",root+SZ*.1f,2,main,Surface.Wave,.7f),lag+.02f,.4f,.2f).Lavish=true;
            var stalk=s.Hub($"Stalk {i}",root);
            stalk.StartAt=lag;
            stalk.Path.AddRange([root-SZ*4.6f,root,root,root-SZ*4.8f]);
            stalk.PathAt.AddRange([.05f,.42f,leave+.2f-lag,leave+.48f-lag]);
            Piece St(Piece p)=>On(p,stalk);
            St(s.Limb($"Stem {i}",root-SZ*.3f,joint,.24f,crimson,Surface.Bark));
            St(s.Ovoid($"Knuckle {i}",joint,SZ,.34f,.34f,crimson*.85f,Surface.Bark));
            // The blade leans out, then folds in over the party about the joint.
            var bend=St(s.Hub($"Bend {i}",joint));
            bend.Hinge=tangent;
            bend.Turn.AddRange([(0,10),(fold-lag,10),(fold-lag+.3f,-28),(leave-lag,-28),(leave-lag+.22f,8)]);
            Piece Bl(Piece p)=>On(p,bend);
            var blade=Bl(K9Card(s,$"Leaf {i}",joint,2.3f,3.1f,i%2==0?green:dark,Surface.Leaf,new(0,0,turn)));
            blade.Sizes.AddRange([(0,.2f),(.3f,.2f),(.55f,1)]);
            Bl(s.Limb($"Midrib {i}",joint,joint+SZ*2.9f,.1f,crimson,Surface.Bark)).Sizes.AddRange([(0,.2f),(.3f,.2f),(.55f,1)]);
            for(int v=0;v<3;v++){
                int side=v%2==0?1:-1;
                var vein=Bl(s.Limb($"Vein {i}/{v}",joint+SZ*(.7f+.6f*v),joint+SZ*(1.2f+.6f*v)+flat*(side*.6f),.05f,crimson*.9f,Surface.Bark));
                vein.StartAt=lag+.5f;vein.Lavish=true;
            }
            for(int k=0;k<3;k++){
                var bead=Bl(s.Light($"Dew {i}/{k}",joint+SZ*2.8f,.34f,dew,Surface.Spark,.95f));
                bead.Path.AddRange([joint+SZ*2.8f+inner*.08f,joint+SZ*.5f+inner*.08f]);
                Brief(bead,T-.24f+.06f*k,.26f);bead.Lavish=k==2;
            }
        }
        foreach(int m in c.Marks){
            var at=W(Places[m]-c.Centre);
            float body=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            for(int k=0;k<3;k++){
                float x=.15f*(k-1);
                var tear=s.Streak($"Dewfall {m}/{k}",at+new Vector3(x,0,body+1.3f),at+new Vector3(x,0,body+.7f),.16f,dew,.9f);
                tear.Path.AddRange([at+new Vector3(x,0,2.9f),at+new Vector3(x,0,body*.7f)]);
                Brief(tear,T-.14f+.04f*k,.2f);tear.Lavish=k==2;
            }
            Brief(s.Light($"Sheltered {m}",at+SZ*(body*.6f),2.2f,light,Surface.Starburst,.8f),T,.36f,.4f);
            Brief(s.Floor($"Ward {m}",at with{Z=.09f},2.2f,main,Surface.Corona,.8f),T,.7f,.5f);
            var gloss=s.Add($"Dew shell {m}",Shape.Sphere,at+SZ*(body*.55f),body*1.1f,body*1.25f,dew,Surface.Plasma,default,.16f);
            gloss.Segments=20;Brief(gloss,T+.02f,.6f,.6f);gloss.Lavish=true;
        }
        Brief(s.Floor("Bower ring",new(0,.3f,.08f),2.3f*R,light,Surface.Corona,.75f),T,.8f,.6f);
        Brief(s.Light("Canopy light",new(0,.6f,3),3.4f,dew,Surface.Corona,.5f),T-.2f,.9f,.6f);
        s.Lasts(leave+.5f);
        return born+fold;
    }

    // ── Second Spring · seed-split rock ──────────────────────────────────────
    // Light only. A bare marble-white rock heaves up from cracked ground before
    // the party. A gold seam runs across it, it splits in two on a hinge of root,
    // and a gold shoot stands up and opens one white blossom that sheds light on
    // every ally.
    float F80SecondSpring(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.6f,.57f),vein=Rgb(.48f,.5f,.52f),gold=Rgb(1,.8f,.28f),sky=Rgb(.62f,.82f,1),petal=Rgb(.92f,.93f,.9f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),T=hit-born,split=T-.55f,bloom=T-.2f,sink=T+.68f;
        c.Beats(formed:born+.55f,act:hit-.55f,settle:hit+.1f,end:hit+1.12f);
        var face=c.Facing.Normalized();
        var seat=K9Open(c.Centre+face*2.8f,1.2f,face);
        const float size=1.15f;
        var s=c.Stage(born,seat,0,size);
        Ground(s,Vector3.Zero,3.2f,main,light,false,T+1.1f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*2.6f,Vector3.Zero,Vector3.Zero,-SZ*3.4f]);
        rise.PathAt.AddRange([.08f,.5f,sink,sink+.4f]);
        rise.Animate=(p,t)=>{if(t>.1f&&t<.5f)p.Node.Position+=SX*(.03f*MathF.Sin(t*64));};
        Piece R(Piece p)=>On(p,rise);
        // Two halves, each on its own hinge at the root, which fall apart to left and right.
        var pivot=new Vector3(0,0,.12f);
        for(int side=-1;side<=1;side+=2){
            var half=R(s.Hub($"Half {side}",pivot));
            half.Hinge=SY;
            half.Turn.AddRange([(0,0),(split,0),(split+.16f,side*40),(split+.22f,side*36),(sink-.08f,side*36),(sink+.1f,side*8)]);
            Piece Hf(Piece p)=>On(p,half);
            Hf(s.Ovoid($"Boulder {side}",new(side*.46f,0,1),SZ,1.25f,2,marble,Surface.Runestone));
            Hf(s.Add($"Facet {side}/a",Shape.BevelBlock,new(side*.62f,-.3f,.6f),.8f,.7f,vein,Surface.Runestone,new(side*20,15,30)));
            Hf(s.Add($"Facet {side}/b",Shape.BevelBlock,new(side*.5f,.3f,1.35f),.7f,.6f,marble*.9f,Surface.Runestone,new(-15,side*25,60))).Lavish=true;
            Hf(s.Ovoid($"Shoulder {side}",new(side*.7f,.1f,1.5f),new(side*.3f,0,1),.7f,.9f,marble,Surface.Runestone));
            var inner=Hf(s.Add($"Heart face {side}",Shape.Disc,new(side*.04f,0,1),1.5f,1.5f,gold,Surface.Stud,new(0,0,90),.5f));
            inner.StartAt=split;inner.FadeIn=.1f;
        }
        R(s.Ovoid("Root knot",new(0,0,.14f),SY,.5f,1.1f,gold*.6f,Surface.Bark));
        for(int side=-1;side<=1;side+=2)
            R(s.Limb($"Root {side}",new(0,side*.3f,.14f),new(side*.5f,side*.9f,-.1f),.14f,gold*.6f,Surface.Bark)).Lavish=true;
        // The seam climbs the near face and crosses the top before the split.
        float run=Math.Max(.12f,split-.56f);
        var seam=R(s.Streak("Seam",new(0,-.64f,.15f),new(0,-.4f,2.05f),.3f,gold,.95f));
        Brief(seam,.56f,run+.06f);seam.FadeIn=.22f;seam.FadeOut=.05f;
        var over=R(s.Streak("Seam top",new(0,-.4f,2.05f),new(0,.6f,1.7f),.3f,gold,.95f));
        Brief(over,.64f,Math.Max(.1f,run-.02f));over.FadeIn=.2f;over.FadeOut=.05f;
        var runner=R(s.Light("Seam spark",new(0,-.64f,.2f),.8f,Colors.White.Lerp(gold,.4f),Surface.Spark,1));
        runner.Path.AddRange([new(0,-.66f,.2f),new(0,-.42f,2.1f),new(0,.6f,1.72f)]);
        Brief(runner,.56f,.26f);
        Brief(s.Light("Split",new(0,0,1.2f),4,Colors.White.Lerp(gold,.5f),Surface.Starburst,1),split-.02f,.3f,.3f);
        Brief(s.Floor("Split ring",new(0,0,.1f),4.4f,gold,Surface.Wave,.85f),split,.5f,.2f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.3f;
            var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.2f,.16f,i%2==0?marble:vein,Surface.Runestone,new(i*50,20,i*70));
            Arc(chip,new(0,0,1.6f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.08f),.9f,8);
            Brief(chip,split+.01f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>2;
        }
        // The shoot grows a length at a time out of the open rock.
        float grow=split+.14f;
        Vector3[] stem=[new(0,0,.2f),new(.06f,0,1),new(-.04f,0,1.8f),new(0,0,2.55f)];
        for(int j=1;j<stem.Length;j++){
            var length=R(s.Limb($"Shoot {j}",stem[j-1],stem[j],.13f-.02f*j,gold,Surface.Plain));
            Sprout(length,grow+.06f*(j-1),.08f,.05f);
        }
        for(int side=-1;side<=1;side+=2){
            var leaflet=R(K9Card(s,$"Leaflet {side}",stem[1+(side+1)/2],.36f,.7f,gold*.85f,Surface.Leaf,new(0,side*50,0)));
            Sprout(leaflet,grow+.1f,.12f,.1f);leaflet.Lavish=side>0;
        }
        // Six petals on hinges round the tip open on the bloom.
        var crown=stem[3]+SZ*.08f;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var open=R(s.Hub($"Petal hinge {i}",crown+radial*.08f));
            open.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            open.Turn.AddRange([(0,-6),(bloom,-6),(bloom+.16f,66),(bloom+.24f,58)]);
            var blade=On(K9Card(s,$"Petal {i}",crown+radial*.08f,.42f,.8f,petal,Surface.Feather,new(0,0,Mathf.RadToDeg(a)-90)),open);
            blade.StartAt=bloom-.14f;blade.Sizes.AddRange([(0,.15f),(.12f,1)]);blade.Lavish=i%3==2;
        }
        var heart=R(s.Light("Blossom heart",crown+SZ*.15f,1.8f,sky,Surface.Corona,.85f));
        heart.StartAt=bloom;heart.FadeIn=.12f;heart.Sizes.AddRange([(0,.5f),(T-bloom,1),(T-bloom+.08f,2.2f),(T-bloom+.4f,1.2f)]);
        R(s.Light("Pistil",crown+SZ*.15f,.6f,gold,Surface.Spark,1)).StartAt=bloom;
        Brief(s.Light("Bloom",crown,5,Colors.White.Lerp(sky,.4f),Surface.Starburst,1),T-.03f,.4f,.3f);
        Brief(s.Floor("Spring ring",new(0,0,.12f),8,gold,Surface.Wave,.8f),T,.7f,.15f);
        // A light leaves the blossom for each ally in turn and a shaft comes down on them at the hit.
        int n=0;
        foreach(int m in c.Marks){
            var at=W(Places[m]-seat)/size;
            float body=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f)/size;
            float when=bloom+.05f+.02f*n,flight=Math.Max(.08f,T-when);
            var gift=s.Light($"Gift {m}",crown,.9f,Colors.White.Lerp(gold,.3f),Surface.Spark,1);
            Arc(gift,crown,at+SZ*(body*.7f),1.2f,10);
            Brief(gift,when,flight);
            var thread=s.Light($"Gift trail {m}",crown,.6f,sky,Surface.Starburst,.8f);
            Arc(thread,crown,at+SZ*(body*.7f),1.2f,10);
            Brief(thread,when+.03f,flight);thread.Lavish=true;
            Brief(s.Streak($"Shaft {m}",at+SZ*4f,at+SZ*.3f,.9f,sky,.7f),T-.02f,.5f,.6f);
            Brief(s.Light($"Raised {m}",at+SZ*(body*.6f),2.6f,Colors.White.Lerp(gold,.3f),Surface.Starburst,.9f),T,.4f,.4f);
            Brief(s.Floor($"Halo {m}",at with{Z=.09f},2.4f,gold,Surface.Corona,.85f),T,.8f,.5f);
            var halo=s.Add($"Rising ring {m}",Shape.Torus,at+SZ*.3f,1.5f,1.5f,gold,Surface.Plain,default,.6f);
            halo.Thickness=.05f;halo.Segments=24;Brief(halo,T+.03f,.6f,.8f);halo.Travel=SZ*(body*.9f);halo.Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+n;
                var fleck=s.Light($"Petal fall {m}/{i}",at+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),body+.6f),.36f,petal,Surface.Spark,.9f);
                Brief(fleck,T+.05f*i,.6f);fleck.Travel=-SZ*(body*.8f);fleck.Lavish=i>0;
            }
            n++;
        }
        s.Lasts(T+1.1f);
        return born+split;
    }
}
