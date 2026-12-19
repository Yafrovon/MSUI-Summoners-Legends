using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Second skills shared by rule, first group: Blight, Dig, Guard, Gust and Howl.
// Every family and element with the rule plays the same subject. Each object
// keeps its own colours and only its light takes the element. They are mid-size
// casts on the short second-skill turn, so every time derives from the hit.
public partial class Valley
{
    static Sculptor[] SecondsATable()=>[
        new("rule:Blight","toadstools",(v,c)=>v.SculptBlight(c),.06f),
        new("rule:Dig","burrow",(v,c)=>v.SculptDig(c),.14f),
        new("rule:Guard","shield wall",(v,c)=>v.SculptGuard(c),0),
        new("rule:Gust","bellows",(v,c)=>v.SculptGust(c),.08f),
        new("rule:Howl","grindstone",(v,c)=>v.SculptHowl(c),0)];

    static readonly Color SecAWood=Rgb(.42f,.3f,.2f),SecAIron=Rgb(.3f,.32f,.38f),SecASoil=Rgb(.36f,.27f,.2f),SecAStone=Rgb(.46f,.43f,.4f);
    // Open ground ahead of the caster and to its left, clear of the rest of its side.
    static Vector3 SecABeside(Casting c,float ahead,float left)=>c.Source+c.Facing*ahead+Vector3.Up.Cross(c.Facing)*left;
    // The line to the targets, or the way the caster faces when the targets stand around it.
    static Vector3 SecAToward(Casting c)
    {
        var line=new Vector3(c.Line.X,0,c.Line.Z);
        return line.LengthSquared()>.5f?line.Normalized():c.Facing;
    }

    // ── Blight · toadstools ──────────────────────────────────────────────────
    // A fairy ring of spotted toadstools pushes up through the loam around each
    // foe, swells, and at the hit every cap puffs its spores over the victim.
    float SculptBlight(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stalk=Rgb(.78f,.74f,.62f),gill=Rgb(.42f,.33f,.28f),cap=Rgb(.6f,.14f,.13f),spot=Rgb(.9f,.87f,.78f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),puff=hit-born;
        c.Beats(formed:Math.Min(born+.42f,hit-.2f),act:hit-.12f,settle:hit+.1f,end:hit+.95f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2.1f,.9f,1.5f);
            var s=c.Stage(born,Places[m],0,girth);
            Ground(s,Vector3.Zero,2.3f,main,light,false,puff+.95f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f,reach=1+.12f*(i%2),tall=.55f+.16f*(i%3),wide=.52f+.14f*((i+1)%2);
                bool extra=i>=3;
                float start=.04f*i;
                var foot=new Vector3(reach*MathF.Cos(a),reach*MathF.Sin(a),0);
                var lean=new Vector3(.07f*MathF.Cos(a),.07f*MathF.Sin(a),0);
                var top=foot+lean+SZ*tall;
                var crown=top+SZ*(wide*.1f);
                // Each one rides its own carrier: up through the soil, a swell before the puff, back down.
                var hub=s.Hub($"Toadstool {i}",foot);
                hub.StartAt=start;hub.Lavish=extra;
                hub.Path.AddRange([foot-SZ*(tall+.6f),foot,foot,foot-SZ*(tall+.7f)]);
                hub.PathAt.AddRange([0,.22f,puff+.42f-start,puff+.66f-start]);
                hub.Sizes.AddRange([(0,1),(puff-.16f-start,1),(puff-.02f-start,1.28f),(puff+.1f-start,.92f),(puff+.26f-start,1)]);
                Piece R(Piece p){On(p,hub);p.Lavish=extra;return p;}
                R(s.Limb($"Stalk {i}",foot-SZ*.1f,top,.17f,stalk,Surface.Ivory));
                var skirt=R(s.Add($"Skirt {i}",Shape.Torus,foot+lean*.6f+SZ*(tall*.62f),.26f,.26f,stalk*.85f,Surface.Ivory));
                skirt.Thickness=.32f;skirt.Segments=12;
                R(s.Add($"Gills {i}",Shape.Cylinder,top-SZ*.04f,wide*.72f,.1f,gill,Surface.Runestone)).Segments=14;
                R(s.Ovoid($"Cap {i}",crown,SZ,wide,wide*.6f,cap,Surface.Ivory));
                for(int k=0;k<2;k++){
                    float b=a+1.3f+k*2.6f;
                    var d=new Vector3(.62f*MathF.Cos(b),.62f*MathF.Sin(b),.78f);
                    R(s.Ovoid($"Spot {i}/{k}",crown+new Vector3(d.X*wide*.48f,d.Y*wide*.48f,d.Z*wide*.29f),d,.13f+.03f*k,.06f,spot,Surface.Ivory));
                }
                var glow=R(s.Ovoid($"Ripe {i}",crown,SZ,wide*1.12f,wide*.7f,main,Surface.Plasma,.32f));
                glow.StartAt=puff-.2f;glow.FadeIn=.12f;glow.UvScroll=new(.2f,.1f);
                // The spores leave the cap and drift in over the victim.
                var spore=s.Light($"Spores {i}",crown+SZ*.25f,1.1f,main,Surface.Smoke,.55f);
                Brief(spore,puff+.012f*i,.75f,.4f);
                spore.Travel=SZ*.85f-new Vector3(foot.X,foot.Y,0)*.5f;spore.Lavish=extra;
            }
            var murk=s.Light("Murk",new(0,0,1.3f),2.6f,Rgb(.2f,.24f,.1f),Surface.Smoke,.5f);
            murk.Blend=Blend.Alpha;Brief(murk,puff+.06f,.8f,.5f);murk.Travel=SZ*.35f;
            var haze=s.Light("Blight",new(0,0,1.25f),2.5f,main,Surface.Smoke,.5f);
            Brief(haze,puff+.03f,.85f,.5f);haze.Travel=SZ*.3f;
            Brief(s.Light("Burst",new(0,0,1),2.2f,light,Surface.Starburst,.8f),puff-.02f,.26f,.3f);
            Brief(s.Floor("Spore ring",new(0,0,.12f),3.3f,main,Surface.Wave,.8f),puff,.5f,.15f).Lavish=true;
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var mote=s.Light($"Mote {i}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.8f+.2f*(i%3)),.3f,light,Surface.Spark,.9f);
                Brief(mote,puff+.05f*i,.7f);mote.Travel=new Vector3(-.4f*MathF.Cos(a),-.4f*MathF.Sin(a),.9f);mote.Lavish=i>1;
            }
            s.Lasts(puff+.96f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.35f,3);
        return hit-.1f;
    }

    // ── Dig · burrow ─────────────────────────────────────────────────────────
    // A heap of turned earth that heaves up through its own broken ground, with
    // clods on its flanks. It settles back into the hole when its time is up.
    static Piece SecAMound(Sculpt s,float size,Color main,Color light,float sinkAt,float lasts)
    {
        Ground(s,Vector3.Zero,1.5f*size,main,light,false,lasts);
        var rise=s.Hub("Heave",Vector3.Zero);
        rise.Path.AddRange([-SZ*(.85f*size),Vector3.Zero,Vector3.Zero,-SZ*(.95f*size)]);
        rise.PathAt.AddRange([0,.16f,sinkAt,sinkAt+.22f]);
        On(s.Ovoid("Mound",new(0,0,.1f*size),SZ,1.35f*size,.8f*size,SecASoil,Surface.Bark),rise);
        On(s.Ovoid("Crown",new(.08f*size,.05f*size,.34f*size),SZ,.8f*size,.5f*size,SecASoil*1.15f,Surface.Bark),rise);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.8f;
            var at=new Vector3(.5f*size*MathF.Cos(a),.5f*size*MathF.Sin(a),.2f*size);
            var clod=On(s.Add($"Clod {i}",Shape.BevelBlock,at,.3f*size,.24f*size,i%2==0?SecAStone:SecASoil*.8f,Surface.Runestone,new(i*40,25,i*70)),rise);
            clod.StartAt=.04f+.02f*i;clod.GrowFrom=.2f;clod.Duration=.12f;clod.Lavish=i>2;
        }
        return rise;
    }

    // A run of molehills heaves up from the caster toward the enemy line, each
    // joined to the last by a raised furrow. The largest comes up under the
    // middle of the line, swells and bursts, and the rocks it throws provoke them.
    float SculptDig(Casting c)
    {
        Color main=c.Main,light=c.Light;
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f);
        c.Beats(formed:hit-.22f,act:hit-.1f,settle:hit+.1f,end:hit+.95f);
        var dir=SecAToward(c);
        float yaw=Heading(dir),far=Math.Max(3.4f,new Vector3(c.Line.X,0,c.Line.Z).Length());
        float step=(far-3)*.5f,last=1.4f;
        for(int i=0;i<3;i++){
            float at=1.4f+step*i,start=born+.14f*i,sinkAt=hit+.4f-start;
            var s=c.Stage(start,c.Source+dir*at,yaw);
            SecAMound(s,1,main,light,sinkAt,sinkAt+.55f);
            // The furrow grows from the last heap to this one.
            float gap=i==0?1.1f:step;
            var furrow=s.Limb("Furrow",new(-gap,0,-.06f),new(-.4f,0,.02f),.55f,SecASoil,Surface.Bark);
            furrow.GrowFrom=.1f;furrow.Duration=.14f;
            for(int k=0;k<2;k++){
                var pebble=s.Add($"Pebble {k}",Shape.BevelBlock,default,.16f,.14f,SecAStone,Surface.Runestone,new(k*70,30,k*110));
                Arc(pebble,new(0,0,.5f),new(.5f,(k*2-1)*.9f,.08f),.6f,6);
                Brief(pebble,.1f+.03f*k,.4f);pebble.SwingDegrees=260;pebble.Lavish=true;
            }
            s.Lasts(sinkAt+.55f);
            last=at;
        }

        // The big one: up in a sixth of a second, a held swell, then it blows apart.
        const float pop=.4f;
        float size=Math.Clamp(c.Spread/3,1,1.5f);
        var big=c.Stage(hit-pop,c.Centre,yaw,size);
        Ground(big,Vector3.Zero,3.2f,main,light,false,pop+.95f);
        var heave=big.Hub("Heave",Vector3.Zero);
        heave.Path.AddRange([-SZ*1.7f,Vector3.Zero]);heave.PathAt.AddRange([0,.16f]);
        heave.Sizes.AddRange([(0,1),(.2f,1),(pop-.02f,1.2f)]);
        Piece B(Piece p){On(p,heave);p.EndAtDuration=true;p.Duration=pop-p.StartAt;p.FadeOut=0;return p;}
        B(big.Ovoid("Mound",new(0,0,.2f),SZ,2.7f,1.5f,SecASoil,Surface.Bark));
        B(big.Ovoid("Crown",new(.15f,.1f,.7f),SZ,1.6f,1,SecASoil*1.15f,Surface.Bark));
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7+.4f;
            var clod=big.Add($"Clod {i}",Shape.BevelBlock,new(1.02f*MathF.Cos(a),1.02f*MathF.Sin(a),.36f+.1f*(i%3)),.5f,.4f,i%2==0?SecAStone:SecASoil*.8f,Surface.Runestone,new(i*40,25,i*70));
            clod.StartAt=.05f+.015f*i;B(clod);
        }
        var seam=big.Ovoid("Seams",new(0,0,.2f),SZ,2.8f,1.6f,main,Surface.Plasma,.34f);
        seam.StartAt=.18f;seam.FadeIn=.14f;seam.UvScroll=new(.15f,.2f);B(seam);
        var furrowIn=big.Limb("Furrow",new(-(far-last)/size,0,-.06f),new(-.8f,0,.02f),.6f,SecASoil,Surface.Bark);
        furrowIn.GrowFrom=.1f;furrowIn.Duration=.14f;
        // What is left: a ring of spoil round a dark hole, rocks in the air and a pall of dust.
        var hole=big.Floor("Hole",new(0,0,.1f),2.3f,Rgb(.02f,.015f,.01f),Surface.Veil,.9f);
        hole.Blend=Blend.Alpha;hole.StartAt=pop;
        var spoil=big.Add("Spoil",Shape.Torus,new(0,0,.06f),2.1f,2.1f,SecASoil,Surface.Bark);
        spoil.Thickness=.2f;spoil.Segments=20;spoil.StartAt=pop;spoil.GrowFrom=.6f;spoil.Duration=.12f;
        Brief(big.Light("Burst",new(0,0,.9f),5,light,Surface.Starburst,.95f),pop-.02f,.3f,.3f);
        Brief(big.Floor("Shock",new(0,0,.14f),6.4f,main,Surface.Wave,.9f),pop,.55f,.12f);
        for(int i=0;i<9;i++){
            float a=i*2.399963f,reach=1.7f+.5f*(i%3);
            var rock=big.Add($"Rock {i}",Shape.BevelBlock,default,.3f+.08f*(i%3),.26f+.06f*(i%2),i%3==0?SecASoil*.8f:SecAStone,Surface.Runestone,new(i*33,30,i*71));
            Arc(rock,new(0,0,.6f),new(reach*MathF.Cos(a),reach*MathF.Sin(a),.12f),1.4f+.4f*(i%3),8);
            Brief(rock,pop+.012f*i,.6f+.06f*(i%3));rock.SwingDegrees=300;rock.Lavish=i>5;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.3f;
            var dust=big.Light($"Dust {i}",new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.6f),2.8f,Rgb(.5f,.45f,.4f),Surface.Smoke,.55f);
            Brief(dust,pop+.03f*i,.95f,.5f);dust.Travel=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.1f);dust.Lavish=i%2==1;
        }
        big.Lasts(pop+.96f);

        // Each foe is pelted and marked.
        foreach(int m in c.Marks){
            var jab=c.Stage(hit+.04f,Places[m],yaw);
            Brief(jab.Light("Pelt",new(0,0,.9f),2,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(jab.Floor("Ring",new(0,0,.12f),2.8f,main,Surface.Wave,.8f),0,.45f,.15f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+.5f;
                var chip=jab.Add($"Chip {i}",Shape.BevelBlock,default,.17f,.15f,SecAStone,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(-.3f,0,.9f),new(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.1f),.5f,6);
                Brief(chip,.02f*i,.42f);chip.SwingDegrees=280;chip.Lavish=i>0;
            }
            var goad=jab.Light("Goad",new(0,0,2.3f),.9f,main,Surface.Starburst,.95f);
            Brief(goad,.06f,.6f,.4f);goad.FlashEvery=.16f;goad.FlashOn=.1f;
            jab.Lasts(.72f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.2f,0,.8f,30,true);
        Quake(c,born+.02f,.04f,.4f);
        return born+.06f;
    }

    // ── Guard · shield wall ──────────────────────────────────────────────────
    // Three tall kite shields drop in before the party, one after another, and
    // bite into the floor. At the hit the wall flares and a ward ring rises over
    // each ally. Then the shields sink where they stand.
    float SculptGuard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.5f,.52f,.58f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),ward=hit-born;
        const float first=.3f,gap=.12f,tall=2.5f,wide=1.5f;
        c.Beats(formed:Math.Min(born+first+2*gap+.04f,hit-.2f),act:hit-.12f,settle:hit+.1f,end:hit+.98f);
        float size=Math.Clamp(c.Spread/2.8f,1,1.4f),sinkAt=ward+.42f;
        var s=c.Stage(born,c.Centre+c.Facing*(c.Spread-.1f),Heading(c.Facing),size);
        Ground(s,Vector3.Zero,3.5f,main,light,false,sinkAt+.55f);
        float mid=tall/2-.15f,top=mid+tall/2,shoulder=mid-.31f*tall,point=mid-.5f*tall;
        for(int i=0;i<3;i++){
            float slam=first+gap*i,start=slam-.16f;
            var rest=new Vector3(i==1?.22f:0,(1-i)*1.2f,0);
            Vector3 P(float x,float y,float z)=>rest+new Vector3(x,y,z);
            // The outer pair turn a little outward. Each rocks once as its point goes in.
            var hub=s.Hub($"Shield {i}",rest);
            hub.Facing=Facing.Custom;hub.Euler=new(0,0,(1-i)*10);
            hub.StartAt=start;
            hub.Path.AddRange([rest+SZ*5.6f,rest,rest,rest-SZ*(tall+.6f)]);
            hub.PathAt.AddRange([0,.16f,sinkAt-start,sinkAt+.25f-start]);
            hub.Hinge=SY;hub.Turn.AddRange([(0,0),(.16f,0),(.21f,-6),(.3f,3),(.38f,0)]);
            Piece R(Piece p)=>On(p,hub);
            // A keeled board with its flat end up and its point in the ground, face to the enemy.
            R(s.Add($"Board {i}",Shape.FacetedBlade,P(0,0,mid),wide,tall,SecAWood,Surface.Bark,new(180,0,90)));
            Vector3[] outline=[P(0,wide/2,top),P(0,-wide/2,top),P(0,-.39f*wide,shoulder),P(0,0,point),P(0,.39f*wide,shoulder)];
            for(int j=0;j<outline.Length;j++)
                R(s.Limb($"Rim {i}/{j}",outline[j],outline[(j+1)%outline.Length],.13f,SecAIron,Surface.Runestone));
            for(int side=-1;side<=1;side+=2){
                R(s.Limb($"Strap {i}/{side}",P(.02f,side*.68f,mid+.3f),P(.25f,0,mid+.3f),.1f,SecAIron,Surface.Runestone));
                R(s.Ovoid($"Rivet {i}/{side}",P(.05f,side*.56f,top-.16f),SX,.13f,.1f,steel,Surface.Runestone));
                R(s.Ovoid($"Stud {i}/{side}",P(.06f,side*.4f,shoulder+.12f),SX,.13f,.1f,steel,Surface.Runestone));
            }
            R(s.Ovoid($"Boss {i}",P(.27f,0,mid+.3f),SX,.52f,.3f,steel,Surface.Runestone));
            R(s.Limb($"Spike {i}",P(.34f,0,mid+.3f),P(.66f,0,mid+.3f),.16f,steel,Surface.Runestone,kind:Shape.Cone));
            var sheen=R(s.Add($"Ward {i}",Shape.FacetedBlade,P(.03f,0,mid),wide+.12f,tall+.12f,main,Surface.Plasma,new(180,0,90),.3f));
            sheen.StartAt=ward-.14f;sheen.FadeIn=.12f;sheen.UvScroll=new(0,.5f);
            R(s.Light($"Boss light {i}",P(.5f,0,mid+.3f),1.4f,light,Surface.Starburst,.9f)).StartAt=ward-.06f;
            // Where it lands: a ring, a puff and a few chips.
            Brief(s.Floor($"Slam ring {i}",rest+SZ*.12f,3,main,Surface.Wave,.8f),slam,.45f,.15f).Lavish=i!=1;
            Brief(s.Light($"Slam {i}",rest+SZ*.3f,1.5f,light,Surface.Starburst,.8f),slam-.01f,.2f,.3f);
            var dust=s.Light($"Dust {i}",rest+new Vector3(.3f,0,.3f),1.7f,Rgb(.5f,.45f,.42f),Surface.Smoke,.5f);
            Brief(dust,slam,.6f,.4f);dust.Travel=SZ*.6f;
            for(int k=0;k<2;k++){
                var chip=s.Add($"Chip {i}/{k}",Shape.BevelBlock,default,.15f,.13f,SecAStone,Surface.Runestone,new(k*60,25,i*70));
                Arc(chip,rest+SZ*.15f,rest+new Vector3(.7f,(k*2-1)*.6f,.08f),.5f,6);
                Brief(chip,slam,.4f);chip.SwingDegrees=260;chip.Lavish=true;
            }
        }
        Brief(s.Light("Ward flash",new(.3f,0,1.5f),5.2f,light,Surface.Starburst,.9f),ward-.02f,.34f,.3f);
        Brief(s.Floor("Ward line",new(0,0,.13f),6,light,Surface.Wave,.8f),ward,.6f,.15f);
        s.Lasts(sinkAt+.56f);

        foreach(int m in c.Marks){
            var bless=c.Stage(hit,Places[m]);
            var seal=bless.Floor("Seal",new(0,0,.1f),2.6f,light,Surface.Sundial,.85f);
            Brief(seal,0,.75f,.4f);seal.SpinDegreesPerSecond=90;
            var band=bless.Add("Ward ring",Shape.Torus,new(0,0,.3f),1.5f,1.5f,main,Surface.Plain,default,.6f);
            band.Thickness=.06f;band.Segments=24;Brief(band,.02f,.6f);band.Travel=SZ*1.7f;
            var echo=bless.Add("Second ring",Shape.Torus,new(0,0,.3f),1.3f,1.3f,light,Surface.Plain,default,.5f);
            echo.Thickness=.05f;echo.Segments=24;Brief(echo,.12f,.6f);echo.Travel=SZ*1.5f;echo.Lavish=true;
            Brief(bless.Light("Warded",new(0,0,1.2f),1.8f,light,Surface.Starburst,.8f),0,.34f,.4f);
            bless.Lasts(.8f);
        }
        Quake(c,born+first,.05f,.2f);
        Quake(c,born+first+2*gap,.05f,.2f);
        return born+first;
    }

    // ── Gust · bellows ───────────────────────────────────────────────────────
    // A smith's bellows on a timber stand comes up ahead of the caster with its
    // nozzle on the enemy. It draws open, then slams shut at the hit and throws
    // a cone of wind, leaves and dust across their line.
    float SculptGust(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leather=Rgb(.5f,.3f,.2f),brass=Rgb(.85f,.65f,.3f),leaf=Rgb(.42f,.58f,.24f),air=light.Lerp(Colors.White,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),blow=hit-born;
        c.Beats(formed:Math.Min(born+.58f,hit-.2f),act:hit-.1f,settle:hit+.12f,end:hit+.98f);
        const float size=1.2f;
        var seat=SecABeside(c,1.7f,1.2f);
        var toward=c.Centre-seat;toward.Y=0;
        if(toward.LengthSquared()<1)toward=c.Facing;
        float range=toward.Length()/size,fan=c.Spread/size*.5f,yaw=Heading(toward);
        var s=c.Stage(born,seat,yaw,size);
        Ground(s,Vector3.Zero,2.7f,main,light,false,blow+.96f);
        var rise=s.Hub("Rise",Vector3.Zero);
        rise.Path.AddRange([-SZ*2.3f,Vector3.Zero,Vector3.Zero,-SZ*2.5f]);
        rise.PathAt.AddRange([0,.2f,blow+.42f,blow+.66f]);
        Piece R(Piece p)=>On(p,rise);
        // The stand: four splayed legs, two rails and two stretchers.
        for(int x=-1;x<=1;x+=2){
            for(int y=-1;y<=1;y+=2)
                R(s.Limb($"Leg {x}/{y}",new(x*.55f,y*.5f,0),new(x*.3f,y*.22f,1.02f),.14f,SecAWood,Surface.Bark)).StartAt=.02f*(x+1);
            R(s.Limb($"Rail {x}",new(-.42f,x*.22f,1.02f),new(.5f,x*.22f,1.02f),.13f,SecAWood,Surface.Bark));
            R(s.Limb($"Stretcher {x}",new(x*.45f,-.4f,.42f),new(x*.45f,.4f,.42f),.1f,SecAWood,Surface.Bark));
        }
        // The lower board is fixed. The upper one and the leather between them open on a hinge at the nozzle.
        var hinge=new Vector3(.8f,0,1.2f);
        void Breathe(Piece p,float share)
        {
            p.Hinge=SY;
            p.Turn.AddRange([(0,3*share),(.24f,3*share),(.56f,34*share),(blow-.1f,34*share),(blow,3*share),(blow+.2f,3*share),(blow+.4f,14*share)]);
        }
        R(s.Ovoid("Lower board",new(-.1f,0,1.14f),SZ,1.3f,.12f,SecAWood,Surface.Bark));
        R(s.Ovoid("Lower neck",new(.58f,0,1.14f),SZ,.62f,.12f,SecAWood,Surface.Bark));
        R(s.Limb("Grip",new(-.7f,0,1.14f),new(-1.25f,0,1.14f),.11f,SecAWood,Surface.Bark));
        R(s.Limb("Nozzle",new(.78f,0,1.2f),new(1.5f,0,1.2f),.26f,SecAIron,Surface.Runestone,kind:Shape.Cone));
        var collar=R(s.Add("Collar",Shape.Torus,new(.84f,0,1.2f),.3f,.3f,brass,Surface.Runestone,Aim(SX)));
        collar.Thickness=.3f;collar.Segments=14;
        for(int j=1;j<=3;j++){
            var fold=R(s.Hub($"Fold {j}",hinge));
            Breathe(fold,j/4f);
            var pleat=On(s.Add($"Pleat {j}",Shape.Torus,new(-.1f,0,1.2f),1.2f,1.2f,j%2==0?leather:leather*.8f,Surface.Runestone),fold);
            pleat.Thickness=.1f;pleat.Segments=20;
        }
        var lid=R(s.Hub("Lid",hinge));
        Breathe(lid,1);
        On(s.Ovoid("Upper board",new(-.1f,0,1.26f),SZ,1.3f,.12f,SecAWood,Surface.Bark),lid);
        On(s.Ovoid("Upper neck",new(.58f,0,1.26f),SZ,.62f,.12f,SecAWood,Surface.Bark),lid);
        On(s.Limb("Handle",new(-.7f,0,1.27f),new(-1.3f,0,1.27f),.11f,SecAWood,Surface.Bark),lid);
        for(int k=0;k<5;k++){
            float a=MathF.PI*.5f+k*MathF.PI/4;
            On(s.Ovoid($"Tack {k}",new(-.1f+.56f*MathF.Cos(a),.56f*MathF.Sin(a),1.33f),SZ,.1f,.07f,brass,Surface.Runestone),lid);
        }
        // The blast leaves the nozzle: streaks of wind in a fan, widening rings, leaves and dust.
        var mouth=new Vector3(1.5f,0,1.2f);
        Brief(s.Light("Blast",mouth+SX*.2f,2.4f,light,Surface.Starburst,.9f),blow-.02f,.26f,.3f);
        for(int i=-2;i<=2;i++){
            var end=new Vector3(1.5f+range+1.2f,i*.55f*fan,.9f+.25f*Math.Abs(i));
            Brief(s.Streak($"Wind {i}",mouth,end,1.1f,i==0?light:air,.8f),blow+.015f*(i+2),.42f,.5f).Lavish=Math.Abs(i)==1;
        }
        for(int i=0;i<3;i++){
            var ring=s.Add($"Gust ring {i}",Shape.Torus,mouth,1,1,air,Surface.Plain,Aim(SX),.5f);
            ring.Thickness=.06f;ring.Segments=24;
            Brief(ring,blow+.06f*i,.5f,.4f);ring.GrowTo=2.2f+.6f*i;ring.Travel=SX*(range*.6f+.8f*i);ring.Lavish=i==1;
        }
        for(int i=0;i<8;i++){
            var card=s.Add($"Leaf {i}",Shape.Rect,default,.32f,.5f,i%3==0?leaf*.75f:leaf,Surface.Leaf,new(i*40,20,i*60));
            Arc(card,mouth,new(1.5f+range*(.7f+.06f*(i%4)),(i-3.5f)*.3f*fan,.5f+.3f*(i%3)),.5f+.2f*(i%3),6);
            Brief(card,blow+.02f*i,.5f+.04f*(i%3));card.SwingDegrees=(i%2==0?1:-1)*420;card.Lavish=i>4;
        }
        for(int i=0;i<3;i++){
            var dust=s.Light($"Dust {i}",mouth+new Vector3(.8f,(i-1)*.4f,-.5f),2.2f+.4f*i,Rgb(.6f,.56f,.5f),Surface.Smoke,.45f);
            Brief(dust,blow+.04f*i,.75f,.5f);dust.Travel=new Vector3(range*.85f,(i-1)*.5f*fan,.3f);dust.Lavish=i==1;
        }
        s.Lasts(blow+.97f);

        // Each foe is buffeted and its pace blown out of it.
        foreach(int m in c.Marks){
            var buffet=c.Stage(hit+.05f,Places[m],yaw);
            Brief(buffet.Streak("Buffet",new(-1.5f,0,1.05f),new(1.4f,0,1.3f),1,air,.8f),0,.35f,.5f);
            var eddy=buffet.Floor("Eddy",new(0,0,.1f),3.1f,air,Surface.Accretion,.6f);
            Brief(eddy,0,.75f,.4f);eddy.SpinDegreesPerSecond=220;
            var puff=buffet.Light("Dust",new(0,0,.5f),2.2f,Rgb(.6f,.56f,.5f),Surface.Smoke,.45f);
            Brief(puff,.02f,.7f,.5f);puff.Travel=new Vector3(.9f,0,.5f);
            for(int i=0;i<3;i++){
                var pace=buffet.Light($"Pace {i}",new(0,(i-1)*.3f,1.1f+.2f*i),.5f,main,Surface.Spark,.95f);
                Brief(pace,.03f*i,.5f);pace.Travel=new Vector3(1.5f,(i-1)*.3f,.8f);pace.Lavish=i==2;
            }
            for(int i=0;i<2;i++){
                var card=buffet.Add($"Leaf {i}",Shape.Rect,default,.3f,.46f,leaf,Surface.Leaf,new(i*70,30,i*90));
                Arc(card,new(-.9f,(i*2-1)*.5f,1.2f),new(1.2f,(1-i*2)*.5f,.4f),.5f,6);
                Brief(card,.04f*i,.5f);card.SwingDegrees=380;card.Lavish=true;
            }
            buffet.Lasts(.76f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,3);
        return hit;
    }

    // ── Howl · grindstone ────────────────────────────────────────────────────
    // A grindstone on a trestle comes up ahead of the caster and spins up against
    // its rest, throwing a growing fan of sparks. At the hit a spark leaps to
    // each ally and leaves a keen glint at weapon height.
    float SculptHowl(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.56f,.54f,.5f),keen=Colors.White.Lerp(light,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),ring=hit-born;
        c.Beats(formed:Math.Min(born+.34f,hit-.2f),act:hit-.12f,settle:hit+.1f,end:hit+.98f);
        const float size=1.15f,axle=1.02f;
        var seat=SecABeside(c,1.7f,1.2f);
        var s=c.Stage(born,seat,Heading(c.Facing),size);
        Ground(s,Vector3.Zero,2.4f,main,light,false,ring+.96f);
        var rise=s.Hub("Rise",Vector3.Zero);
        rise.Path.AddRange([-SZ*2.1f,Vector3.Zero,Vector3.Zero,-SZ*2.3f]);
        rise.PathAt.AddRange([0,.2f,ring+.42f,ring+.66f]);
        Piece R(Piece p)=>On(p,rise);
        // The trestle: an A-frame each side, stretchers at the feet, a trough under the wheel and a rest in front.
        for(int y=-1;y<=1;y+=2){
            for(int x=-1;x<=1;x+=2)
                R(s.Limb($"Leg {x}/{y}",new(x*.6f,y*.36f,0),new(0,y*.36f,axle+.04f),.14f,SecAWood,Surface.Bark));
            R(s.Limb($"Post {y}",new(.45f,y*.3f,.72f),new(.72f,y*.3f,1.3f),.08f,SecAIron,Surface.Runestone));
            R(s.Ovoid($"Bearing {y}",new(0,y*.4f,axle),SY,.24f,.12f,SecAIron,Surface.Runestone));
        }
        for(int x=-1;x<=1;x+=2)
            R(s.Limb($"Stretcher {x}",new(x*.52f,-.36f,.16f),new(x*.52f,.36f,.16f),.1f,SecAWood,Surface.Bark));
        R(s.Add("Trough",Shape.BevelBlock,new(0,0,.3f),1.1f,.34f,SecAWood*.8f,Surface.Bark));
        R(s.Limb("Axle",new(0,-.5f,axle),new(0,.5f,axle),.1f,SecAIron,Surface.Runestone));
        R(s.Limb("Rest",new(.72f,-.34f,1.3f),new(.72f,.34f,1.3f),.09f,SecAIron,Surface.Runestone));
        // The wheel turns top-forward, slowly at first, and holds its speed after half a second.
        var wheel=R(s.Hub("Wheel",new(0,0,axle)));
        const float spinFrom=.2f,ramp=.5f,speed=22;
        wheel.Animate=(p,t)=>{
            float run=t-spinFrom;
            float angle=run<=0?0:run<ramp?.5f*speed/ramp*run*run:speed*(run-ramp*.5f);
            p.Node.Basis=new Basis(SY,angle);
        };
        Piece T(Piece p)=>On(p,wheel);
        T(s.Add("Stone",Shape.Cylinder,new(0,0,axle),1.5f,.26f,stone,Surface.Runestone,new(90,0,0))).Segments=24;
        for(int y=-1;y<=1;y+=2){
            T(s.Add($"Collar {y}",Shape.Cylinder,new(0,y*.16f,axle),.34f,.08f,SecAIron,Surface.Runestone,new(90,0,0))).Segments=12;
            var wear=T(s.Add($"Wear {y}",Shape.Torus,new(0,y*.135f,axle),1.04f,1.04f,stone*.7f,Surface.Runestone,new(90,0,0)));
            wear.Thickness=.06f;wear.Segments=24;
        }
        // Three nicks in the rim and a crank make the turning readable.
        for(int k=0;k<3;k++){
            float a=k*MathF.Tau/3+.4f;
            T(s.Add($"Nick {k}",Shape.BevelBlock,new(.7f*MathF.Cos(a),0,axle+.7f*MathF.Sin(a)),.16f,.3f,stone*.6f,Surface.Runestone,new(0,-Mathf.RadToDeg(a),0)));
        }
        T(s.Limb("Crank",new(0,.52f,axle),new(.32f,.52f,axle),.08f,SecAIron,Surface.Runestone));
        T(s.Limb("Crank grip",new(.32f,.5f,axle),new(.32f,.76f,axle),.1f,SecAWood,Surface.Bark));
        var wet=R(s.Add("Water",Shape.Disc,new(0,0,.49f),.9f,.9f,main,Surface.Stud,new(90,0,0),.4f));
        wet.StartAt=.1f;
        // Sparks leave the rest: a flickering fan that grows with the speed of the wheel.
        var touch=new Vector3(.7f,0,1.38f);
        var spray=R(s.Light("Spray",touch,1.2f,keen,Surface.Starburst,.85f));
        spray.StartAt=.34f;spray.FlashEvery=.07f;spray.FlashOn=.045f;spray.Sparks=(keen,40,3,1.4f);
        spray.Sizes.AddRange([(0,.5f),(ring-.44f,1),(ring-.34f,1.9f),(ring-.14f,1)]);
        for(int i=0;i<6;i++){
            var streak=R(s.Streak($"Spark {i}",touch,touch+new Vector3(1.2f+.25f*(i%3),(i-2.5f)*.22f,.35f+.22f*(i%4)),.2f,i%2==0?keen:light,.9f));
            streak.StartAt=.36f+.04f*i;streak.FlashEvery=.1f+.013f*i;streak.FlashOn=.05f;streak.JitterDegrees=14;streak.Lavish=i>3;
        }
        Brief(s.Light("Keen",touch,4.2f,keen,Surface.Starburst,1),ring-.03f,.32f,.3f);
        Brief(s.Floor("Ring",new(0,0,.13f),4,light,Surface.Wave,.7f),ring,.5f,.15f);
        s.Lasts(ring+.97f);

        // One spark leaps to each ally and lands on the hit.
        var flight=c.Stage(born,Vector3.Zero);
        var source=W(seat+c.Facing*(touch.X*size))+SZ*(touch.Z*size);
        foreach(int m in c.Marks){
            var to=W(Places[m])+SZ*1.3f;
            var spark=flight.Light($"Leap {m}",source,.8f,keen,Surface.Starburst,.95f);
            Arc(spark,source,to,1.3f,10);Brief(spark,ring-.3f,.3f,.6f);
            var tail=flight.Light($"Leap tail {m}",source,.5f,light,Surface.Spark,.8f);
            Arc(tail,source,to,1.3f,10);Brief(tail,ring-.27f,.3f,.6f);tail.Lavish=true;
        }
        flight.Lasts(ring+.1f);
        foreach(int m in c.Marks){
            var edge=c.Stage(hit,Places[m],Heading(c.Facing));
            Brief(edge.Streak("Edge",new(-.5f,-.15f,.85f),new(.55f,.15f,1.75f),.34f,keen,.95f),0,.3f,.4f);
            Brief(edge.Light("Glint",new(.3f,0,1.5f),1.6f,keen,Surface.Starburst,1),.02f,.34f,.3f);
            var wink=edge.Light("Wink",new(.3f,0,1.5f),.8f,light,Surface.Spark,.9f);
            Brief(wink,.2f,.5f);wink.FlashEvery=.16f;wink.FlashOn=.08f;wink.Lavish=true;
            Brief(edge.Floor("Honed",new(0,0,.1f),2.6f,light,Surface.Wave,.7f),0,.5f,.2f);
            edge.Lasts(.76f);
        }
        return born+.22f;
    }
}
