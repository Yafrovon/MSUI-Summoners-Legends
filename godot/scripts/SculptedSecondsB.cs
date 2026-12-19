using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Second skills shared by rule across families and elements: lotus, geode,
// flagstones, banner and web. Each object keeps its own colours. Only its light
// takes the caster's palette. Times are 1x turn seconds measured from the hit.
public partial class Valley
{
    static Sculptor[] SecondsBTable()=>[
        new("rule:Mend","lotus",(v,c)=>v.SculptMend(c),0),
        new("rule:Nova","geode",(v,c)=>v.SculptNova(c),.12f),
        new("rule:Pounce","flagstones",(v,c)=>v.SculptPounce(c),.16f,CastMode.Close),
        new("rule:Rally","banner",(v,c)=>v.SculptRally(c),0),
        new("rule:Web","web",(v,c)=>v.SculptWeb(c),.04f)];

    // ── Mend · lotus ─────────────────────────────────────────────────────────
    // A lotus rises from a small pool at each ally's feet and opens. Its seed pod
    // lifts, bursts at the hit and showers the ally, then the flower folds and sinks.
    float SculptMend(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leaf=Rgb(.2f,.44f,.24f),stalk=Rgb(.26f,.5f,.28f),outer=Rgb(1,.66f,.8f),inner=Rgb(1,.86f,.92f),seed=Rgb(.86f,.8f,.36f),pale=Rgb(1,.9f,.95f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),act=hit-.2f;
        const float bloom=.26f;
        float lift=Math.Max(bloom+.3f,act-born),burst=hit-born,close=burst+.32f,sink=burst+.54f;
        c.Beats(Math.Min(born+.5f,act-.05f),act,hit+.1f,born+sink+.6f);
        int n=0;
        foreach(int m in c.Marks){
            // The ally stands at the stage origin. The flower opens just in front of it, toward the camera.
            var s=c.Stage(born,Places[m]);
            float d=.03f*Math.Min(n++,4);
            var foot=new Vector3(-.3f,-1.05f,0);
            Ground(s,foot,1.4f,main,light,true,sink+.55f);
            var rise=s.Hub("Rise",foot);
            rise.StartAt=d;
            rise.Path.AddRange([foot-SZ*1.45f,foot,foot,foot-SZ*1.55f]);
            rise.PathAt.AddRange([.06f,.24f,sink,sink+.24f]);
            Piece R(Piece p)=>On(p,rise);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f+m;
                var lily=s.Add($"Pad {i}",Shape.Cylinder,foot+new Vector3(.62f*MathF.Cos(a),.62f*MathF.Sin(a),.09f),.5f+.08f*i,.035f,leaf,Surface.Ivory);
                lily.Segments=14;lily.StartAt=d+.05f+.04f*i;lily.GrowFrom=.2f;lily.Duration=.2f;
            }
            R(s.Limb("Stem",foot-SZ*.2f,foot+SZ*.5f,.1f,stalk,Surface.Ivory));
            R(s.Ovoid("Cup",foot+SZ*.56f,SZ,.4f,.26f,stalk,Surface.Ivory));
            // The closed bud shows a solid heart. It draws in as the petals part.
            var heart=R(s.Ovoid("Bud heart",foot+SZ*.86f,SZ,.36f,.62f,outer*.9f,Surface.Ivory));
            heart.Sizes.AddRange([(0,1),(bloom,1),(bloom+.16f,.4f),(close,.4f),(close+.2f,1)]);
            var cup=foot+SZ*.6f;
            for(int ring=0;ring<2;ring++){
                int count=ring==0?6:5;
                float reach=ring==0?.2f:.11f,length=ring==0?.78f:.62f,width=ring==0?.5f:.4f,open=ring==0?72:40;
                for(int i=0;i<count;i++){
                    float a=i*MathF.Tau/count+ring*.55f;
                    var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                    var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                    // Each petal is a painted card that stands on its base and hinges outward.
                    void Hang(Piece petal){
                        R(petal);
                        petal.Offset=new(0,0,length*.5f);
                        petal.Hinge=tangent;
                        petal.Turn.AddRange([(0,-10),(bloom+.015f*i,-10),(bloom+.16f+.015f*i,open),(close,open),(close+.2f,-10)]);
                    }
                    Hang(s.Add($"Petal {ring}/{i}",Shape.Rect,cup+radial*reach,width,length,ring==0?outer:inner,Surface.Leaf,new(0,0,Mathf.RadToDeg(a)-90)));
                    if(ring==0)continue;
                    var sheen=s.Add($"Petal light {i}",Shape.Rect,cup+radial*reach,width*1.1f,length*1.05f,light,Surface.Leaf,new(0,0,Mathf.RadToDeg(a)-90),.3f);
                    Hang(sheen);sheen.Lavish=true;
                }
            }
            // The pod sits in the open flower, then lifts and is gone at the burst.
            var seat=cup+SZ*.14f;
            var apex=foot+SZ*1.85f;
            var pod=R(s.Hub("Pod",seat));
            pod.Path.AddRange([seat,seat,apex]);pod.PathAt.AddRange([0,lift,burst-.02f]);
            pod.Duration=burst;pod.EndAtDuration=true;
            var husk=On(s.Ovoid("Seed pod",seat,SZ,.3f,.26f,seed,Surface.Ivory),pod);
            husk.StartAt=d+bloom+.1f;husk.GrowFrom=.3f;husk.Duration=.14f;
            On(s.Light("Pod glow",seat,.9f,light,Surface.Corona,.8f),pod).StartAt=d+bloom+.14f;
            On(s.Light("Pod spark",seat,.5f,Colors.White,Surface.Spark,.9f),pod).StartAt=d+lift;
            Brief(s.Light("Bloom burst",apex,2.4f,light,Surface.Starburst,.9f),d+burst-.02f,.32f,.3f);
            for(int i=0;i<8;i++){
                float a=i*2.399963f;
                var mote=s.Light($"Seed {i}",apex,.42f,i%2==0?light:pale,Surface.Spark,.95f);
                Arc(mote,apex,new(.45f*MathF.Cos(a),.45f*MathF.Sin(a),.35f+.2f*(i%3)),.7f+.15f*(i%3),8);
                Brief(mote,d+burst+.015f*i,.5f+.04f*(i%3));mote.Lavish=i>4;
            }
            // The ally: a soft ring, a thin ward for the immunity and a few rising motes.
            Brief(s.Floor("Mend ring",new(0,0,.08f),2.4f,main,Surface.Wave,.8f),d+burst+.05f,.6f,.2f);
            var ward=s.Add("Ward",Shape.Sphere,new(0,0,1.05f),2.2f,2.5f,light,Surface.Plasma,default,.18f);
            ward.Segments=20;Brief(ward,d+burst+.08f,.7f,.6f);ward.UvScroll=new(.08f,.16f);
            Brief(s.Light("Mended",new(0,0,1.2f),2,pale,Surface.Starburst,.6f),d+burst+.06f,.36f,.4f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var up=s.Light($"Mend mote {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.36f,i%2==0?pale:light,Surface.Spark,.9f);
                Brief(up,d+burst+.1f+.05f*i,.6f);up.Travel=SZ*(1.5f+.2f*(i%2));up.Lavish=i>1;
            }
            s.Lasts(d+sink+.56f);
        }
        return act;
    }

    // ── Nova · geode ─────────────────────────────────────────────────────────
    // A rough stone egg thrusts up before the enemy line. Its halves hinge apart on
    // a hollow lined with crystal, which flashes at the hit and frosts every foe.
    float SculptNova(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.36f,.33f,.32f),rind=Rgb(.24f,.22f,.23f),quartz=Rgb(.74f,.78f,.92f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),act=hit-.16f;
        float split=Math.Max(.2f,act-born),flash=hit-born,sink=flash+.5f;
        c.Beats(Math.Min(born+.24f,act-.05f),act,hit+.1f,born+sink+.6f);
        var dir=c.Line.LengthSquared()>.25f?c.Line.Normalized():c.Facing;
        float size=Math.Clamp(c.Spread/3,.9f,1.3f);
        // It stands in front of the line, never on a foe.
        var spot=c.Centre-dir*(1.5f+.4f*size);
        for(int k=0;k<4&&c.Marks.Any(m=>Places[m].DistanceTo(spot)<1.25f*size);k++)spot-=dir*.5f;
        var s=c.Stage(born,spot,Heading(dir),size);
        Ground(s,Vector3.Zero,2.3f,main,light,false,sink+.55f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*2.1f,Vector3.Zero,Vector3.Zero,-SZ*2.2f]);
        rise.PathAt.AddRange([.03f,.17f,sink,sink+.24f]);
        Piece R(Piece p)=>On(p,rise);
        // Two overlapping stones read as one egg while shut. Everything inside is hidden by them until they part.
        for(int side=-1;side<=1;side+=2){
            var half=R(s.Hub($"Half {side}",new(0,side*.08f,.06f)));
            half.Hinge=SX;
            float open=-side*50;
            half.Turn.AddRange([(0,0),(split,0),(split+.14f,open),(split+.2f,open*.9f),(split+.3f,open)]);
            var centre=new Vector3(0,side*.3f,.9f);
            On(s.Ovoid($"Shell {side}",centre,SZ,1.3f,1.75f,rock,Surface.Runestone),half);
            for(int k=0;k<3;k++)
                On(s.Add($"Crag {side}/{k}",Shape.BevelBlock,centre+new Vector3(.34f*(k-1),side*(.42f-.06f*k),.42f*(k-1)-.05f),
                    .62f-.06f*k,.5f,k==1?rind:rock*.85f,Surface.Runestone,new(k*40+10,side*25,k*65)),half);
            On(s.Ovoid($"Lining {side}",centre-new Vector3(0,side*.14f,0),SZ,1.08f,1.5f,main,Surface.Plasma,.55f),half).UvScroll=new(.1f,.05f);
            for(int k=0;k<5;k++){
                float h=.5f+.14f*(k%3);
                var root=centre+new Vector3((k-2)*.24f,-side*.42f,-.35f+.3f*(k%3));
                var aim=new Vector3((k-2)*.14f,-side*.75f,.55f+.1f*k).Normalized();
                On(s.Add($"Gem {side}/{k}",Shape.FacetedBlade,root+aim*(h*.5f),.2f+.03f*(k%2),h,quartz,Surface.Runestone,Aim(aim)),half);
                On(s.Add($"Gem light {side}/{k}",Shape.FacetedBlade,root+aim*(h*.5f),.27f+.03f*(k%2),h+.06f,light,Surface.Plasma,Aim(aim),.5f),half).Lavish=k%2==1;
            }
        }
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7,spread=i==0?0:1,h=i==0?1.25f:.7f+.12f*(i%3);
            var aim=new Vector3(.34f*spread*MathF.Cos(a),.17f*spread*MathF.Sin(a),1).Normalized();
            var root=new Vector3(.22f*spread*MathF.Cos(a),.1f*spread*MathF.Sin(a),.1f);
            R(s.Add($"Crystal {i}",Shape.FacetedBlade,root+aim*(h*.5f),.24f+.04f*(i%2),h,quartz,Surface.Runestone,Aim(aim)));
            R(s.Add($"Crystal light {i}",Shape.FacetedBlade,root+aim*(h*.5f),.31f+.04f*(i%2),h+.07f,light,Surface.Plasma,Aim(aim),.5f)).Lavish=i%2==1;
        }
        // Light leaks from the crown while it stands shut.
        Brief(s.Light("Seam light",new(0,0,1.86f),1.5f,light,Surface.Spark,.8f),.2f,Math.Max(.1f,split-.14f),.3f);
        Brief(s.Light("Nova",new(0,0,1.1f),7,light,Surface.Starburst,1),flash-.03f,.4f,.3f);
        Brief(s.Light("Core",new(0,0,1),3,Colors.White.Lerp(light,.4f),Surface.Spark,.9f),flash-.03f,.5f,.4f);
        // The cold runs out across the enemy line. Stage sizes are divided by the stage scale.
        var mid=new Vector3((c.Centre-spot).Length()/size,0,0);
        Brief(s.Floor("Frost ring",mid+SZ*.14f,c.Spread*2.6f/size,light,Surface.Wave,.9f),flash,.6f,.12f);
        Brief(s.Floor("Rime",mid+SZ*.1f,c.Spread*2.2f/size,main,Surface.Fracture,.7f),flash,.95f);
        Brief(s.Floor("Cold ring",new(0,0,.16f),5,main,Surface.Wave,.8f),flash,.5f,.15f).Lavish=true;
        for(int i=0;i<4;i++){
            var mist=s.Light($"Mist {i}",mid*(.25f+.25f*i)+SZ*.6f,2.4f,main.Lerp(Colors.White,.5f),Surface.Smoke,.4f);
            Brief(mist,flash+.04f*i,.8f,.6f);mist.Travel=SZ*.7f;mist.Lavish=i%2==1;
        }
        s.Lasts(sink+.56f);
        foreach(int m in c.Marks){
            var ice=c.Stage(hit,Places[m],Heading(dir));
            Brief(ice.Floor("Frost",new(0,0,.1f),2.6f,light,Surface.Fracture,.9f),0,.9f);
            Brief(ice.Floor("Chill",new(0,0,.14f),3,main,Surface.Wave,.8f),0,.45f,.15f).Lavish=true;
            Brief(ice.Light("Freeze",new(0,0,1.1f),2.4f,light,Surface.Starburst,.9f),0,.3f,.3f);
            // Spikes ring the feet and never cover the foe.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f,h=.75f+.2f*(i%2);
                var lean=new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),1).Normalized();
                var at=new Vector3(.62f*MathF.Cos(a),.62f*MathF.Sin(a),0)+lean*(h*.5f);
                foreach(bool lit in new[]{false,true}){
                    var spike=lit?ice.Add($"Spike light {i}",Shape.FacetedBlade,at,.33f,h+.06f,light,Surface.Plasma,Aim(lean),.45f)
                        :ice.Add($"Spike {i}",Shape.FacetedBlade,at,.26f,h,quartz,Surface.Runestone,Aim(lean));
                    spike.Path.AddRange([at-SZ*(h+.2f),at]);spike.PathAt.AddRange([.015f*i,.09f+.015f*i]);
                    spike.Duration=.8f;spike.EndAtDuration=true;spike.FadeOut=lit?.25f:.1f;spike.Lavish=i==3||lit&&i>0;
                }
            }
            ice.Lasts(.9f);
        }
        var fx=Sparks(c,spot,hit);
        Flash(fx,c.Pal,Up*1.1f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.8f,0,.7f,24);
        Quake(c,born+.05f,.05f,.2f);
        return act;
    }

    // ── Pounce · flagstones ──────────────────────────────────────────────────
    // The caster runs in and lands the blow itself. The floor answers: paving
    // heaves up in a ring around the victim, chips fly, the cracks stay and three
    // small stars circle its head for the stun. The caller has already set the beats.
    float SculptPounce(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.5f,.48f,.45f),dark=Rgb(.3f,.29f,.28f),dusty=Rgb(.58f,.53f,.48f);
        float hit=c.Contact;
        foreach(int m in c.Marks){
            float head=Math.Clamp(bodies.GetValueOrDefault(m,1.9f)+.3f,1.3f,3.4f);
            // No turn on the stage: the stars are built to face the camera.
            var s=c.Stage(hit,Places[m]);
            var stain=s.Floor("Cracked stain",new(0,0,.05f),4,Rgb(.03f,.02f,.02f),Surface.Veil,.8f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.04f;
            Late(s.Floor("Cracks",new(0,0,.08f),3.8f,main,Surface.Fracture,.9f),0).FadeIn=.04f;
            Brief(s.Floor("Fresh cracks",new(0,0,.09f),3.8f,light,Surface.Fracture,1),0,.5f);
            Brief(s.Floor("Dust ring",new(0,0,.14f),4.6f,dusty,Surface.Wave,.8f),0,.5f,.15f);
            Brief(s.Floor("Shock",new(0,0,.16f),3.6f,main,Surface.Wave,.8f),.03f,.4f,.15f).Lavish=true;
            Brief(s.Light("Impact",new(0,0,.8f),3.2f,light,Surface.Starburst,1),-.02f,.3f,.3f);
            // Six-sided pavers jump, tip away from the blow and settle askew.
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+.3f,tilt=30+6*(i%3);
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var seat=radial*(1.02f+.08f*(i%2))+SZ*.06f;
                var slab=s.Add($"Flagstone {i}",Shape.Cylinder,seat,.82f+.08f*(i%3),.15f,i%3==0?dark:stone,Surface.Runestone,new(0,0,i*23));
                slab.Segments=6;slab.FadeIn=.03f;
                slab.Hinge=new(-MathF.Sin(a),MathF.Cos(a),0);
                slab.Turn.AddRange([(0,0),(.09f+.01f*i,tilt+14),(.3f,tilt-4),(.42f,tilt)]);
                var rest=seat+SZ*.2f+radial*.16f;
                slab.Path.AddRange([seat,seat+SZ*(.5f+.08f*(i%3))+radial*.12f,rest,rest]);
                slab.PathAt.AddRange([0,.1f+.01f*i,.34f,.42f]);
                slab.Duration=1.05f;slab.EndAtDuration=true;slab.FadeOut=.12f;
            }
            for(int i=0;i<8;i++){
                float a=i*2.399963f,far=1.7f+.4f*(i%3);
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.24f+.05f*(i%3),.16f,i%2==0?stone:dark,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.25f),new(far*MathF.Cos(a),far*MathF.Sin(a),.1f),.9f+.25f*(i%3),8);
                Brief(chip,.01f*i,.5f+.05f*(i%3));chip.SwingDegrees=320;chip.Lavish=i>4;
            }
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                var puff=s.Light($"Dust {i}",new(1.4f*MathF.Cos(a),1.4f*MathF.Sin(a),.4f),1.9f,dusty,Surface.Smoke,.5f);
                Brief(puff,.03f*i,.85f,.5f);puff.Travel=SZ*.9f;puff.Lavish=i%2==1;
            }
            s.Lasts(1.15f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.35f,4);
        Scatter(fx,c.Pal,Up*.2f,0,.7f,26,true);
        return hit;
    }

    // ── Rally · banner ───────────────────────────────────────────────────────
    // A war standard drops and drives into the floor on the party's enemy-facing
    // flank. Its pennant unfurls and sways, light fans from the finial at the hit
    // and a pair of chevrons lands over every ally.
    float SculptRally(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.42f,.3f,.2f),iron=Rgb(.2f,.2f,.23f),cloth=Rgb(.72f,.13f,.11f),trim=Rgb(.95f,.8f,.42f),brass=Rgb(.9f,.7f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.82f),act=hit-.12f;
        const float plant=.16f,unfurl=.2f;
        float rays=Math.Max(plant+unfurl+.1f,act-born),cheer=hit-born,sink=cheer+.55f;
        c.Beats(Math.Min(born+.45f,act-.05f),act,hit+.1f,born+sink+.62f);
        // Beside the party toward the enemy, clear of every ally.
        var spot=c.Centre+c.Facing*(c.Spread-.1f);
        for(int k=0;k<4&&(c.Marks.Any(m=>Places[m].DistanceTo(spot)<1.3f)||c.Source.DistanceTo(spot)<1.3f);k++)spot+=c.Facing*.6f;
        // No turn on the stage, so the cloth hangs square to the camera.
        var s=c.Stage(born,spot,0,1.15f);
        // The floor breaks when the shoe strikes, not before.
        int before=s.Pieces.Count;
        Ground(s,Vector3.Zero,1.3f,main,light,false,sink+.55f-plant);
        foreach(var piece in s.Pieces.Skip(before))piece.StartAt+=plant;
        var staff=s.Hub("Planted",default);
        staff.Path.AddRange([SZ*2.6f,Vector3.Zero,-SZ*.14f,Vector3.Zero,Vector3.Zero,-SZ*4.3f]);
        staff.PathAt.AddRange([0,plant,plant+.05f,plant+.14f,sink,sink+.26f]);
        staff.GrowFrom=.5f;staff.Duration=plant;
        Piece R(Piece p){On(p,staff);p.FadeIn=.06f;return p;}
        R(s.Limb("Pole",new(0,0,-.2f),new(0,0,3.1f),.12f,wood,Surface.Bark));
        R(s.Limb("Shoe",new(0,0,.3f),new(0,0,-.5f),.24f,iron,Surface.Runestone,kind:Shape.Cone));
        for(int i=0;i<3;i++){
            var band=R(s.Add($"Band {i}",Shape.Torus,new(0,0,.45f+.95f*i),.2f,.2f,iron,Surface.Runestone));
            band.Thickness=.32f;band.Segments=12;
        }
        R(s.Limb("Crossbar",new(-.85f,0,2.75f),new(.85f,0,2.75f),.09f,wood,Surface.Bark));
        for(int side=-1;side<=1;side+=2)R(s.Ovoid($"Knob {side}",new(side*.88f,0,2.75f),SX,.17f,.2f,brass,Surface.Runestone));
        R(s.Ovoid("Orb",new(0,0,3.18f),SZ,.26f,.26f,brass,Surface.Runestone));
        R(s.Add("Finial",Shape.FacetedBlade,new(0,0,3.55f),.3f,.62f,brass,Surface.Runestone));
        // Cloth cards hang from just above the bar. Turned half round, the silk is wide at
        // the bar and narrows to its tail. Each sways about the axis that faces the camera.
        Piece Cloth(string name,Vector3 bar,float width,float drop,Color tint,float lag){
            var card=R(s.Add(name,Shape.Rect,bar,width,drop,tint,Surface.Silk,new(0,180,0)));
            card.Offset=new(0,0,drop*.5f);
            card.StartAt=plant+.02f+lag;card.GrowFrom=.12f;card.Duration=unfurl;
            card.Hinge=SY;
            card.Turn.AddRange([(0,0),(.22f,9),(.5f,-6),(.8f,7),(1.1f,-4),(1.45f,3),(1.8f,0)]);
            return card;
        }
        Cloth("Trim",new(0,.02f,2.92f),1.68f,2.02f,trim,0);
        var pennant=Cloth("Pennant",new(0,-.02f,2.9f),1.5f,1.9f,cloth,0);
        Cloth("Streamer left",new(-.66f,-.04f,2.9f),.44f,2.3f,trim,.04f);
        Cloth("Streamer right",new(.66f,-.04f,2.9f),.44f,1.6f,trim,.07f);
        // The device rides the pennant. The pennant's frame is turned, so down the cloth is +Z here.
        On(s.Add("Device",Shape.Disc,new(0,-.05f,2.9f+.78f),.95f,.95f,trim,Surface.Sundial,default,.85f),pennant);
        Brief(s.Light("Rally light",new(0,0,3.55f),4.2f,light,Surface.Starburst,1),rays-.02f,.45f,.3f);
        for(int i=0;i<7;i++){
            // A fan across the upper half, in the plane that faces the camera.
            float a=MathF.PI*(.1f+.8f*i/6f);
            var away=new Vector3(MathF.Cos(a),0,MathF.Sin(a));
            var top=new Vector3(0,0,3.45f);
            var ray=s.Streak($"Ray {i}",top+away*.3f,top+away*(1.8f+.4f*(i%2)),.42f,i%2==0?light:main,.85f);
            Brief(ray,rays+.015f*i,.5f,.3f);ray.Lavish=i%2==1;
        }
        Brief(s.Floor("Call",new(0,0,.12f),4.4f,main,Surface.Wave,.85f),rays,.55f,.15f);
        s.Lasts(sink+.58f);
        int n=0;
        foreach(int m in c.Marks){
            float head=Math.Clamp(bodies.GetValueOrDefault(m,1.9f)+.55f,1.6f,3.6f),d=.03f*Math.Min(n++,4);
            var over=c.Stage(hit-.1f,Places[m]);
            var drop=over.Hub("Chevrons",new(0,0,head));
            drop.StartAt=d;
            drop.Path.AddRange([new(0,0,head+1.1f),new(0,0,head),new(0,0,head+.06f),new(0,0,head)]);
            drop.PathAt.AddRange([0,.1f,.16f,.22f]);
            for(int row=0;row<2;row++)
            for(int side=-1;side<=1;side+=2){
                var arm=On(over.Streak($"Chevron {row}/{side}",new(side*.42f,0,head+.3f*row),new(0,0,head+.34f+.3f*row),.13f,
                    row==0?light:Colors.White.Lerp(light,.5f),.95f,Surface.Plain),drop);
                arm.FadeIn=.05f;arm.Duration=.75f;arm.EndAtDuration=true;arm.FadeOut=.25f;
            }
            Brief(over.Light("Rallied",new(0,0,head+.2f),1.8f,light,Surface.Starburst,.8f),d+.08f,.3f,.3f);
            Brief(over.Floor("Rally ring",new(0,0,.1f),2.4f,main,Surface.Wave,.8f),d+.1f,.5f,.2f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.3f;
                var mote=over.Light($"Heart {i}",new(.45f*MathF.Cos(a),.45f*MathF.Sin(a),.4f),.34f,light,Surface.Spark,.9f);
                Brief(mote,d+.12f+.05f*i,.55f);mote.Travel=SZ*1.4f;mote.Lavish=i>0;
            }
            over.Lasts(d+.95f);
        }
        Quake(c,born+plant,.04f,.2f);
        return born+plant;
    }

    // ── Web · web ────────────────────────────────────────────────────────────
    // Four thorn posts spring up around the enemy line and an orb web is spun
    // between their tips. It settles over the line at the hit and each foe drowses.
    float SculptWeb(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color thorn=Rgb(.2f,.16f,.14f),barb=Rgb(.34f,.27f,.2f),silk=Rgb(.9f,.92f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),act=hit-.25f;
        const float woven=.22f,spun=.42f,height=3.3f,chest=1.25f;
        float fall=Math.Max(spun+.06f,act-born),land=Math.Max(fall+.2f,hit-born),sink=land+.55f;
        c.Beats(Math.Min(born+.48f,act-.05f),act,hit+.1f,born+sink+.6f);
        var dir=c.Line.LengthSquared()>.25f?c.Line.Normalized():c.Facing;
        // The posts stand at the corners of a square that clears every foe.
        float half=c.Spread*.74f,span=half*2.56f;
        var s=c.Stage(born,c.Centre,Heading(dir));
        Ground(s,Vector3.Zero,half*1.9f,main,light,false,sink+.55f);
        var tops=new Vector3[4];
        for(int i=0;i<4;i++){
            float sx=i<2?1:-1,sy=i%2==0?1:-1;
            var foot=new Vector3(sx*half,sy*half,0);
            var top=tops[i]=new Vector3(sx*half*.9f,sy*half*.9f,height);
            var post=s.Hub($"Post {i}",foot);
            post.StartAt=.04f*i;
            post.Path.AddRange([foot-SZ*(height+1),foot,foot,foot-SZ*(height+1.1f)]);
            post.PathAt.AddRange([.02f,.18f,sink-.04f*i,sink+.24f-.04f*i]);
            On(s.Limb($"Trunk {i}",foot-SZ*.3f,top,.24f,thorn,Surface.Bark),post);
            On(s.Limb($"Tip {i}",top,top+new Vector3(-sx*.1f,-sy*.1f,.55f),.22f,thorn,Surface.Bark,kind:Shape.Cone),post);
            for(int k=0;k<5;k++){
                float a=k*2.4f+i;
                var at=foot.Lerp(top,.18f+.16f*k);
                On(s.Limb($"Thorn {i}/{k}",at,at+new Vector3(MathF.Cos(a),MathF.Sin(a),.5f).Normalized()*.42f,.13f,barb,Surface.Bark,kind:Shape.Cone),post).Lavish=k>2;
            }
        }
        // The web grows out from its hub, hangs between the tips, then drops to chest height.
        var high=new Vector3(0,0,height-.1f);
        var low=new Vector3(0,0,chest);
        var web=s.Hub("Web",high);
        web.StartAt=woven;
        web.Path.AddRange([high,high,low,low-SZ*.08f,low]);
        web.PathAt.AddRange([0,fall-woven,land-woven,land-woven+.08f,land-woven+.18f]);
        web.GrowFrom=.12f;web.Duration=spun-woven;
        float until=land+.5f;
        var sheet=On(s.Floor("Orb web",high,span,silk,Surface.Web,.95f),web);
        sheet.Blend=Blend.Alpha;
        var sheen=On(s.Floor("Web light",high+SZ*.02f,span*1.04f,main,Surface.Web,.4f),web);
        foreach(var layer in new[]{sheet,sheen}){
            // Turned so that spokes run to the four posts.
            layer.Facing=Facing.Custom;layer.Euler=new(90,0,15);
            layer.Duration=until-woven;layer.EndAtDuration=true;layer.FadeOut=.25f;layer.FadeIn=.08f;
        }
        for(int i=0;i<12;i++){
            float a=i*2.399963f,r=span*.5f*(.28f+.22f*(i%3));
            var dew=On(s.Light($"Dew {i}",high+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),-.04f),.34f,i%3==0?light:Colors.White,Surface.Spark,.9f),web);
            dew.StartAt=spun+.02f*i;dew.Duration=until-dew.StartAt;dew.EndAtDuration=true;dew.FadeOut=.2f;
            dew.FlashEvery=.5f+.07f*(i%4);dew.FlashOn=.4f;dew.Lavish=i>6;
            if(i%3!=1)continue;
            var thread=On(s.Limb($"Thread {i}",dew.Origin,dew.Origin-SZ*(.4f+.1f*(i%4)),.03f,silk,Surface.Plain,.8f),web);
            thread.StartAt=dew.StartAt;thread.Duration=dew.Duration;thread.EndAtDuration=true;thread.FadeOut=.2f;thread.Lavish=true;
        }
        // An anchor line runs from each post tip to the web's rim and stretches as the web drops.
        for(int i=0;i<4;i++){
            var from=tops[i];
            var rim=new Vector3(MathF.Sign(from.X),MathF.Sign(from.Y),0).Normalized()*(span*.47f);
            float made=Math.Max(.05f,(high+rim-from).Length());
            var line=s.Limb($"Anchor {i}",from,high+rim,.05f,silk,Surface.Plain,.9f);
            line.StartAt=spun;line.Duration=until-spun;line.EndAtDuration=true;line.FadeOut=.2f;line.FadeIn=.06f;
            line.Animate=(p,t)=>{
                var d=web.Node.Position+rim*web.Node.Scale.X-from;
                var e=Aim(d);
                var turn=new Basis(SZ,Mathf.DegToRad(e.Z))*new Basis(SY,Mathf.DegToRad(e.Y))*new Basis(SX,Mathf.DegToRad(e.X));
                p.Node.Basis=turn*Basis.FromScale(new Vector3(1,1,Math.Max(.05f,d.Length())/made));
            };
        }
        Brief(s.Floor("Settle",new(0,0,.14f),span*1.1f,main,Surface.Wave,.7f),land,.6f,.2f);
        Brief(s.Light("Hush",new(0,0,chest+.3f),span*.9f,light,Surface.Smoke,.35f),land,.8f,.6f).Lavish=true;
        s.Lasts(sink+.56f);
        foreach(int m in c.Marks){
            float head=Math.Clamp(bodies.GetValueOrDefault(m,1.9f)+.35f,1.4f,3.4f);
            var doze=c.Stage(hit,Places[m]);
            for(int i=0;i<3;i++){
                var start=new Vector3(.25f*(i-1),0,head+.1f*i);
                float sway=i*2.1f;
                var mote=doze.Light($"Drowse {i}",start,.5f+.14f*i,i==1?light:main,Surface.Corona,.8f);
                mote.StartAt=.08f+.16f*i;mote.Duration=.85f;mote.EndAtDuration=true;mote.FadeIn=.1f;mote.FadeOut=.35f;
                mote.Animate=(p,t)=>p.Node.Position=start+new Vector3(.16f*MathF.Sin(t*4+sway),0,.75f*t);
                mote.Lavish=i==2;
            }
            Brief(doze.Light("Lull",new(0,0,head-.3f),2,main,Surface.Smoke,.4f),.05f,.8f,.6f).Lavish=true;
            Brief(doze.Floor("Sleep ring",new(0,0,.1f),2.4f,main,Surface.Wave,.7f),.02f,.5f,.2f);
            doze.Lasts(1.2f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,2.5f);
        Quake(c,born+.06f,.04f,.2f);
        return born+.08f;
    }
}
