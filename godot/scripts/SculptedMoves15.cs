using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Forest Grell (45), the Stone Gargoyle (46) and the Glade
// Keeper (47): each basic, second skill and alternate signature of these three
// families has a subject of its own, written in the family's materials.
public partial class Valley
{
    // Chest height of a unit, for things that stick to it or leave it.
    float F45Chest(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f)*.6f,.8f,1.5f);
    // Forest floor for things that grow out of it: a dark stain of leaf litter, a
    // soft glow, roots of light and one ring. Lighter than Ground, for per-target use.
    static void F45Litter(Sculpt s,Vector3 at,float d,Color main,Color light)
    {
        var dark=s.Floor("Leaf litter",at+SZ*.04f,d*1.15f,Rgb(.03f,.035f,.015f),Surface.Veil,.8f);
        dark.Blend=Blend.Alpha;dark.FadeIn=.15f;
        var glow=s.Floor("Litter glow",at+SZ*.055f,d*1.2f,main*.5f,Surface.Stud,.4f);
        glow.FadeIn=.2f;glow.GrowFrom=.3f;glow.Duration=.3f;
        var roots=s.Floor("Roots",at+SZ*.07f,d*1.3f,main,Surface.Fracture,.7f);
        roots.FadeIn=.1f;roots.GrowFrom=.4f;roots.Duration=.25f;
        Brief(s.Floor("Heave ring",at+SZ*.09f,d*1.45f,light,Surface.Wave,.75f),0,.5f,.2f).Lavish=true;
    }

    // ── Burr Curse · sticky burr ─────────────────────────────────────────────
    // A spiked burr swells in the grell's hand, is flicked at the target, sticks,
    // twitches its hooks once and pops into green dust.
    float F45BurrCurse(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leaf=Rgb(.3f,.55f,.18f),ochre=Rgb(.62f,.45f,.16f),thistle=Rgb(.75f,.2f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),land=hit-born,toss=Math.Min(.16f,land*.3f),pop=land+.24f;
        c.Beats(formed:born+toss,act:born+toss,settle:hit+.05f,end:hit+.9f);
        int m=c.Marks[0];
        var dir=W(K9Dir(c));
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(c.Source)+SZ*1.25f+dir*.45f;
        var chest=W(Places[m])+SZ*F45Chest(m)-dir*.2f;
        var burr=s.Hub("Burr",hand);
        burr.Path.Add(hand);burr.PathAt.Add(0);
        for(int k=0;k<=8;k++){
            float u=k/8f;
            burr.Path.Add(hand.Lerp(chest,u)+SZ*(4*u*(1-u)*.8f));burr.PathAt.Add(toss+(land-toss)*u);
        }
        burr.GrowFrom=.2f;burr.Duration=toss;
        // It tumbles in the air, sticks fast, twitches once and bursts.
        burr.Hinge=dir.Cross(SZ);burr.Turn.AddRange([(0,0),(toss,0),(land,-540),(land+.1f,-540)]);
        burr.Sizes.AddRange([(0,1),(land,1),(land+.07f,1.3f),(land+.14f,1),(pop-.03f,1.15f),(pop,1.5f)]);
        Piece B(Piece p){On(p,burr);p.EndAtDuration=true;p.Duration=pop-p.StartAt;p.FadeOut=.04f;return p;}
        B(s.Ovoid("Seed head",hand,SZ,.36f,.36f,ochre,Surface.Bark));
        for(int i=0;i<12;i++){
            float z=1-2*(i+.5f)/12,r=MathF.Sqrt(1-z*z),a=i*2.399963f;
            var d=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);
            var hook=B(s.Limb($"Hook {i}",hand+d*.13f,hand+d*.36f,.1f,i%3==0?thistle:leaf,Surface.Ivory,kind:Shape.Cone));
            hook.Segments=6;hook.Lavish=i>7;
        }
        B(s.Light("Sap shine",hand,.8f,light,Surface.Spark,.6f));
        var feet=W(Places[m]);
        Brief(s.Floor("Curse ring",feet+SZ*.08f,2.3f,main,Surface.Wave,.8f),land,.45f,.3f);
        Brief(s.Light("Stick",chest,1.2f,light,Surface.Starburst,.8f),land-.02f,.18f,.4f);
        Brief(s.Light("Pop",chest,2,leaf,Surface.Starburst,.95f),pop-.02f,.22f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.4f;
            var away=new Vector3(MathF.Cos(a),MathF.Sin(a),.5f);
            var puff=s.Light($"Burr dust {i}",chest+away*.2f,.9f,i%2==0?leaf:thistle,Surface.Smoke,.6f);
            Brief(puff,pop+.015f*i,.5f,.5f);puff.Travel=away*.8f;puff.Lavish=i>3;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+1;
            var spine=s.Add($"Loose hook {i}",Shape.Cone,chest,.09f,.26f,leaf,Surface.Ivory,new(i*70,40,i*95));
            spine.Segments=6;
            Arc(spine,chest,chest+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),-.7f),.5f,6);
            Brief(spine,pop,.4f);spine.SwingDegrees=300;spine.Lavish=i>1;
        }
        s.Lasts(pop+.6f);
        return born+toss-.05f;
    }

    // ── Leaf Hammock · leaf hammock ──────────────────────────────────────────
    // Two saplings spring up either side of each foe with a sling of woven leaves
    // on thorn cord between them. The sling scoops forward, swings once and hangs.
    float F45LeafHammock(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leaf=Rgb(.28f,.55f,.2f),young=Rgb(.5f,.68f,.22f),bark=Rgb(.36f,.24f,.14f),bloom=Rgb(.6f,.3f,.85f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.82f),grab=hit-born;
        c.Beats(formed:born+.45f,act:hit-.16f,settle:hit+.14f,end:hit+1.05f);
        int n=0;
        foreach(int m in c.Marks){
            float wait=.04f*n++;
            var s=c.Stage(born,Places[m],Heading(K9Dir(c)));
            F45Litter(s,Vector3.Zero,2.6f,main,light);
            const float post=1.15f,top=1.6f;
            for(int side=-1;side<=1;side+=2){
                var foot=new Vector3(0,side*post,0);
                var crown=foot+new Vector3(0,side*.08f,top);
                var rise=K9Rise(s,$"Sapling {side}",foot,1.9f,wait,.24f,grab+.66f,.3f);
                On(s.Limb($"Trunk {side}",foot-SZ*.2f,crown,.16f,bark,Surface.Bark),rise);
                On(s.Ovoid($"Knot {side}",crown,SZ,.22f,.22f,bark,Surface.Bark),rise);
                for(int k=0;k<2;k++){
                    var spray=On(K9Card(s,$"Spray {side}/{k}",crown-SZ*.15f,.5f,.8f,k==0?leaf:young,Surface.Leaf,new(-40,0,side*90+k*120-60)),rise);
                    spray.Lavish=k==1;
                }
                var bud=On(s.Ovoid($"Bloom {side}",crown+new Vector3(0,side*.02f,.22f),SZ,.26f,.3f,bloom,Surface.Plasma),rise);
                bud.Sizes.AddRange([(0,.6f),(grab-.1f,.6f),(grab+.05f,1.5f),(grab+.5f,1)]);
            }
            // The sling hangs from the two knots and swings about the line between them.
            var hang=s.Hub("Sling",new(0,0,top));
            hang.StartAt=wait+.2f;
            hang.Hinge=SY;
            float g=grab-hang.StartAt;
            hang.Turn.AddRange([(0,0),(g-.16f,0),(g,-34),(g+.22f,26),(g+.42f,-12),(g+.58f,0)]);
            Piece H(Piece p){On(p,hang);p.EndAtDuration=true;p.Duration=g+.6f;p.FadeIn=.12f;p.FadeOut=.15f;return p;}
            for(int j=-2;j<=2;j++){
                float y=j*.4f,sag=.32f+.42f*(j*j/4f);
                H(s.Add($"Woven leaf {j}",Shape.Rect,new(0,y,sag),1.25f,.56f,j%2==0?leaf:young,Surface.Leaf,
                    new(90+Mathf.RadToDeg(MathF.Atan(.525f*j)),0,0)));
            }
            for(int side=-1;side<=1;side+=2){
                H(s.Limb($"Thorn cord {side}",new(0,side*(post-.07f),top),new(0,side*.82f,.76f),.07f,bark,Surface.Bark));
                H(s.Limb($"Thorn {side}",new(0,side*.98f,1.18f),new(.16f,side*.98f,1.3f),.07f,bloom,Surface.Ivory,kind:Shape.Cone)).Lavish=true;
            }
            Brief(s.Light("Pollen",new(0,0,1.1f),2.2f,bloom,Surface.Starburst,.8f),grab-.02f,.3f,.3f);
            Brief(s.Floor("Lull ring",new(0,0,.1f),3,main,Surface.Wave,.8f),grab,.5f,.2f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var petal=s.Light($"Petal {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.5f),.5f,bloom,Surface.Spark,.8f);
                Brief(petal,grab+.05f*i,.7f);petal.Travel=new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),-1.1f);petal.Lavish=i>1;
            }
            s.Lasts(grab+1f);
        }
        return hit-.2f;
    }

    // ── Spore Pouch · giant puffball ─────────────────────────────────────────
    // A puffball swells out of the leaf litter among the enemy and wrinkles. Its
    // crown splits, it coughs spores onto every foe, and the empty skin sags flat.
    float F45SporePouch(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color skin=Rgb(.6f,.56f,.44f),shade=Rgb(.45f,.4f,.3f),spore=Rgb(.45f,.5f,.16f),gill=Rgb(.62f,.2f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,cough=land-.3f,sag=land+.2f;
        c.Beats(formed:born+.42f,act:born+cough,settle:hit+.1f,end:hit+1.05f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.8f,-dir);
        const float size=1.25f;
        var s=c.Stage(born,seat,Heading(dir),size);
        F45Litter(s,Vector3.Zero,3,main,light);
        var ball=K9Rise(s,"Swell",Vector3.Zero,1.9f,.04f,.34f,land+.75f,.25f);
        ball.Sizes.AddRange([(0,.35f),(.36f,1),(.46f,.94f),(.54f,1),(Math.Max(.56f,cough-.06f),1.08f),(Math.Max(.6f,cough+.04f),.94f)]);
        // After the cough the empty skin sags flat.
        ball.Animate=(p,t)=>{
            float flat=Mathf.SmoothStep(sag,sag+.3f,t);
            if(flat>0)p.Node.Basis=p.Node.Basis.Scaled(new Vector3(1+.2f*flat,1+.2f*flat,1-.7f*flat));
        };
        Piece R(Piece p)=>On(p,ball);
        R(s.Ovoid("Skin",new(0,0,.85f),SZ,1.9f,1.7f,skin,Surface.Ivory));
        R(s.Ovoid("Foot",new(0,0,.12f),SZ,1.2f,.4f,shade,Surface.Bark));
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var rad=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            // Rust gills under the skirt and a wrinkle up every other flank.
            var g=R(s.Limb($"Gill {i}",rad*.5f+SZ*.2f,rad*.92f+SZ*.42f,.16f,gill,Surface.Ivory,kind:Shape.Cone));
            g.Segments=6;g.Lavish=i%2==1;
            if(i%2==0){
                var fold=R(s.Limb($"Wrinkle {i}",rad*.93f+SZ*.6f,rad*.6f+SZ*1.55f,.12f,shade,Surface.Bark));
                fold.StartAt=.3f+.03f*i;
            }
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var rad=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var hingeAt=rad*.32f+SZ*1.6f;
            var flap=R(s.Hub($"Flap {i}",hingeAt));
            flap.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            flap.Turn.AddRange([(0,0),(cough-.05f,0),(cough+.06f,70),(sag,55)]);
            On(s.Limb($"Crown {i}",hingeAt,SZ*1.78f-rad*.02f,.4f,skin,Surface.Ivory,kind:Shape.Cone),flap).Segments=6;
        }
        var crown=new Vector3(0,0,1.8f);
        Brief(s.Light("Cough",crown,3.2f,light,Surface.Starburst,.8f),cough-.02f,.3f,.3f);
        for(int i=0;i<5;i++){
            var puff=s.Light($"Spore cloud {i}",crown+new Vector3(.3f*(i-2),.2f*(i%2*2-1),.2f),2.2f+.3f*i,spore,Surface.Smoke,.6f);
            puff.Blend=Blend.Alpha;
            Brief(puff,cough+.04f*i,.9f,.4f);puff.Travel=new Vector3(.5f*(i-2),0,1.1f);puff.Lavish=i%2==1;
        }
        s.Lasts(land+1.05f);

        // Spores arc from the crown to every foe and settle as a haze.
        var fall=c.Stage(born,Vector3.Zero);
        var mouth=W(seat)+SZ*(1.8f*size);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*F45Chest(m);
            for(int i=0;i<3;i++){
                var mote=fall.Light($"Spore {m}/{i}",mouth,.7f,i==1?light:spore,Surface.Spark,.9f);
                Arc(mote,mouth,chest+new Vector3(.2f*(i-1),.15f*(i-1),.1f*i),1.6f+.4f*i,8);
                Brief(mote,cough+.03f*i+.02f*n,land-cough-.03f*i,.6f);mote.Lavish=i==2;
            }
            var haze=fall.Light($"Haze {m}",chest,2,spore,Surface.Smoke,.55f);
            haze.Blend=Blend.Alpha;Brief(haze,land,.8f,.5f);haze.Travel=-SZ*.4f;
            Brief(fall.Floor($"Settle {m}",feet+SZ*.09f,2.8f,main,Surface.Wave,.8f),land,.5f,.2f).Lavish=n%2==1;
            Brief(fall.Light($"Sting {m}",chest,1.6f,light,Surface.Starburst,.8f),land-.02f,.22f,.3f);
            n++;
        }
        fall.Lasts(land+.9f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,4);
        return born+cough;
    }

    // ── Vine Trap · thorn spring ─────────────────────────────────────────────
    // A thorned vine uncoils out of the ground in a flat spiral under the whole
    // enemy line, then winds itself inward like a watch spring and drags at every
    // foe's feet. A spiral scar stays in the floor.
    float F45VineTrap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color vine=Rgb(.24f,.5f,.16f),thorn=Rgb(.72f,.1f,.16f),umber=Rgb(.36f,.24f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,wind=land-.3f;
        c.Beats(formed:born+.6f,act:born+wind,settle:hit+.25f,end:hit+1.3f);
        float reach=Math.Clamp(c.Spread*1.05f,2.4f,4.2f);
        var s=c.Stage(born,c.Centre,Heading(K9Dir(c)));
        Ground(s,Vector3.Zero,reach*1.7f,main,light,false,land+1.25f);
        var spring=s.Hub("Spring",Vector3.Zero);
        spring.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*.8f]);spring.PathAt.AddRange([0,land+.7f,land+1f]);
        spring.Hinge=SZ;
        spring.Turn.AddRange([(0,0),(wind,0),(land,-200),(land+.25f,-330),(land+.4f,-310)]);
        spring.Sizes.AddRange([(0,1),(wind,1),(land,.62f),(land+.25f,.4f),(land+.4f,.44f)]);
        const int count=40;
        Vector3 At(int i){
            float u=i/(count-1f),a=u*2.75f*MathF.Tau;
            return new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(.3f+(reach-.3f)*u)+SZ*.16f;
        }
        for(int i=0;i<count-1;i++){
            Vector3 a=At(i),b=At(i+1);
            var seg=On(s.Limb($"Vine {i}",a,b+(b-a)*.12f,.2f-.05f*i/count,vine,Surface.Bark),spring);
            seg.Segments=8;seg.StartAt=.05f+.011f*i;seg.Path.AddRange([a-SZ*.5f,a]);seg.Duration=.16f;seg.FadeIn=.06f;
            if(i%2==1){
                var outward=new Vector3(a.X,a.Y,0).Normalized();
                var barb=On(s.Limb($"Thorn {i}",a+SZ*.05f,a+outward*.3f+SZ*.34f,.14f,thorn,Surface.Ivory,kind:Shape.Cone),spring);
                barb.Segments=6;barb.StartAt=.1f+.011f*i;barb.Lavish=i%4==3;
            }
            if(i%5==0){
                var knot=On(s.Ovoid($"Knot {i}",a,SZ,.3f,.26f,umber,Surface.Bark),spring);
                knot.StartAt=.05f+.011f*i;
            }
        }
        On(s.Ovoid("Root boss",new(0,0,.2f),SZ,.8f,.5f,umber,Surface.Bark),spring);
        On(s.Limb("Tip",At(count-1),At(count-1)+SZ*.7f,.16f,thorn,Surface.Ivory,kind:Shape.Cone),spring).StartAt=.5f;
        var scar=s.Floor("Spiral scar",new(0,0,.07f),reach*2.1f,Rgb(.03f,.02f,.01f),Surface.Accretion,.85f);
        scar.Blend=Blend.Alpha;scar.StartAt=wind;scar.FadeIn=.3f;
        var ember=s.Floor("Scar glow",new(0,0,.09f),reach*2.1f,main,Surface.Accretion,.6f);
        Brief(ember,wind+.1f,land-wind+1,1);ember.FadeIn=.3f;ember.SpinDegreesPerSecond=-60;
        Brief(s.Floor("Cinch ring",new(0,0,.12f),reach*2.6f,light,Surface.Wave,.85f),land,.55f,.15f);
        Brief(s.Light("Snap",new(0,0,.8f),reach*1.6f,light,Surface.Starburst,.85f),land-.02f,.32f,.3f);
        s.Lasts(land+1.25f);

        // Every foe is dragged toward the middle and lashed at the feet.
        var drag=c.Stage(born,Vector3.Zero);
        var middle=W(c.Centre);
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var pull=middle-feet;pull.Z=0;
            pull=pull.Length()>.2f?pull.Normalized():W(-K9Dir(c));
            Brief(drag.Streak($"Drag {m}",feet-pull*.5f+SZ*.14f,feet+pull*1.1f+SZ*.14f,.6f,light,.85f),land-.04f,.4f,.5f);
            Brief(drag.Floor($"Tug {m}",feet+SZ*.1f,2.6f,main,Surface.Wave,.8f),land,.45f,.2f).Lavish=true;
            for(int i=0;i<2;i++){
                var beside=new Vector3(-pull.Y,pull.X,0)*((i*2-1)*.35f);
                var lash=drag.Limb($"Lash {m}/{i}",feet+beside,feet+beside*.4f+SZ*.9f,.12f,i==0?vine:thorn,Surface.Bark,kind:Shape.Cone);
                lash.Segments=6;
                lash.Path.AddRange([feet+beside-SZ*.9f,feet+beside,feet+beside]);lash.PathAt.AddRange([0,.08f,.5f]);
                Brief(lash,land-.1f,.5f);lash.Lavish=i==1;
            }
        }
        drag.Lasts(land+.6f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.2f,0,.8f,34,true);
        Quake(c,born+.05f,.05f,.35f);Quake(c,born+wind,.06f,.3f);
        return born+wind;
    }

    // ── Sap Feast · golden sundew ────────────────────────────────────────────
    // Light only. A tall golden sundew unfurls beside the caster with a dewdrop on
    // every tendril. Each tendril straightens to touch a foe and a red drop runs up
    // the stem into a marble-white bud, which opens and showers light on the caster.
    float F45SapFeast(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.85f,.62f,.18f),deep=Rgb(.58f,.4f,.1f),marble=Rgb(.6f,.59f,.56f),dew=Rgb(.55f,.78f,.98f),blood=Rgb(1,.2f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),land=hit-born,reachAt=land-.34f,bloom=land+.5f,gone=bloom+.75f;
        c.Beats(formed:born+.62f,act:born+reachAt,settle:hit+.12f,end:hit+1.45f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.7f+new Vector3(0,0,-1.3f),1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,Vector3.Zero);
        var foot=W(seat);
        var lean=W(dir);
        var across=new Vector3(-lean.Y,lean.X,0);
        float tall=c.Who.Enemy?.8f:1;
        F45Litter(s,foot,2.6f,main,light);
        // The stem leans a little toward the enemy as it climbs.
        Vector3[] spine=[foot-SZ*.3f,foot+lean*.1f+SZ*(.9f*tall),foot+lean*.28f+SZ*(1.8f*tall),foot+lean*.36f+SZ*(2.6f*tall),foot+lean*.3f+SZ*(3.2f*tall)];
        for(int j=1;j<spine.Length;j++){
            var stalk=s.Limb($"Stem {j}",spine[j-1],spine[j],.3f-.045f*j,j%2==0?deep:gold,Surface.Bark);
            stalk.StartAt=.05f+.07f*(j-1);stalk.Sizes.AddRange([(0,.08f),(.2f,1)]);
            var node=s.Ovoid($"Node {j}",spine[j],SZ,.3f-.04f*j,.24f,deep,Surface.Bark);
            node.StartAt=.12f+.07f*(j-1);node.Lavish=j==2;
        }
        for(int i=0;i<3;i++){
            var blade=K9Card(s,$"Basal leaf {i}",foot+SZ*.1f,.55f,1.2f,i==1?deep:gold,Surface.Leaf,new(-58,0,i*120+30));
            blade.StartAt=.1f+.05f*i;blade.Sizes.AddRange([(0,.15f),(.25f,1)]);blade.Lavish=i==2;
            var bead=s.Ovoid($"Stem dew {i}",spine[i+1]+across*(.2f*(i%2*2-1))+SZ*.1f,SZ,.16f,.16f,dew,Surface.Plasma);
            bead.StartAt=.3f+.06f*i;bead.Lavish=i>0;
        }
        // The bud: six marble petals closed to a point, opened when the drops arrive.
        var crown=spine[^1];
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var rad=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var petal=s.Hub($"Petal {i}",crown+rad*.1f);
            petal.StartAt=.4f;
            petal.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            float open=bloom-.4f;
            petal.Turn.AddRange([(0,0),(open,0),(open+.2f,68),(open+.6f,60)]);
            var blade=On(s.Limb($"Bud petal {i}",crown+rad*.1f,crown+rad*.16f+SZ*.75f,.34f,marble,Surface.Ivory,kind:Shape.Cone),petal);
            blade.Segments=6;blade.Sizes.AddRange([(0,.2f),(.2f,1)]);
        }
        var heart=s.Light("Bud heart",crown+SZ*.45f,1.6f,light,Surface.Corona,.85f);
        heart.StartAt=bloom;heart.FadeIn=.15f;heart.Sizes.AddRange([(0,.5f),(.2f,1.5f),(.6f,1)]);
        Brief(s.Light("Bloom",crown+SZ*.45f,4,light,Surface.Starburst,.9f),bloom,.35f,.3f);
        int n=0;
        foreach(int m in c.Marks){
            int rank=n++;
            var root=spine[1].Lerp(spine[3],Math.Min(1,.15f+.22f*rank))+lean*.1f;
            var chest=W(Places[m])+SZ*F45Chest(m);
            float length=Math.Max(.5f,root.DistanceTo(chest));
            var aim=(chest-root)/length;
            var curl=(SZ+lean*.5f+across*(.5f*(rank%2*2-1))).Normalized();
            float touch=land+.02f*rank,start=reachAt+.02f*rank;
            // Curled short and upright at rest. It straightens down its whole length to touch, then curls home.
            (Vector3 Way,float Reach) Bend(float t){
                float f=t<touch?Mathf.SmoothStep(start,touch,t):1-Mathf.SmoothStep(touch+.12f,touch+.42f,t);
                return (curl.Lerp(aim,f).Normalized(),Mathf.Lerp(Math.Min(.3f,1.6f/length),1,f));
            }
            var tendril=s.Limb($"Tendril {m}",root,chest,.09f,gold,Surface.Bark);
            tendril.StartAt=.35f+.04f*rank;tendril.FadeIn=.12f;
            tendril.Animate=(p,t)=>{
                var (way,reach)=Bend(t+p.StartAt);
                var x=(Math.Abs(way.Z)<.95f?SZ:SX).Cross(way).Normalized();
                p.Node.Basis=new Basis(x,way.Cross(x),way*reach);
            };
            var drip=s.Ovoid($"Dew {m}",root,SZ,.26f,.26f,dew,Surface.Plasma);
            drip.StartAt=tendril.StartAt+.1f;
            drip.Animate=(p,t)=>{var (way,reach)=Bend(t+p.StartAt);p.Node.Position=root+way*(length*reach);};
            // The red drop runs back along the tendril and up the stem into the bud.
            var drop=s.Light($"Drop {m}",chest,.9f,blood,Surface.Spark,1);
            drop.Path.AddRange([chest,root,spine[3],crown+SZ*.4f]);
            drop.PathAt.AddRange([0,.26f,.36f,Math.Max(.4f,bloom-touch)]);
            drop.StartAt=touch;drop.Duration=Math.Max(.4f,bloom-touch);drop.EndAtDuration=true;drop.FadeOut=.08f;
            Brief(s.Light($"Sip {m}",chest,1.8f,blood,Surface.Starburst,.9f),touch-.02f,.26f,.3f);
            Brief(s.Floor($"Pallor {m}",W(Places[m])+SZ*.09f,2.6f,main,Surface.Wave,.8f),touch,.45f,.2f).Lavish=rank%2==1;
        }
        var self=W(c.Source);
        for(int i=0;i<8;i++){
            float a=i*2.399963f;
            var end=self+new Vector3(.45f*MathF.Cos(a),.45f*MathF.Sin(a),.5f+.15f*(i%3));
            var mote=s.Light($"Shower {i}",crown,.6f,i%3==0?dew:light,Surface.Spark,.95f);
            Arc(mote,crown+SZ*.4f,end,.8f+.2f*(i%3),8);
            Brief(mote,bloom+.04f*i,.42f,.6f);mote.Lavish=i>4;
        }
        Brief(s.Light("Fed",self+SZ*1.2f,2.6f,light,Surface.Starburst,.8f),bloom+.4f,.4f,.4f);
        Brief(s.Floor("Fed ring",self+SZ*.09f,3,light,Surface.Wave,.8f),bloom+.42f,.5f,.2f);
        // The plant withers a little before its ground closes.
        foreach(var p in s.Pieces){
            if(p.EndAtDuration||p.Unseen||p.Facing is Facing.Flat or Facing.FaceCamera)continue;
            p.EndAtDuration=true;p.Duration=gone-p.StartAt;p.FadeOut=.12f;
        }
        s.Lasts(bloom+1.05f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,4);
        return hit-.3f;
    }

    // ── Stone Bite · spout head ──────────────────────────────────────────────
    // A carved waterspout lunges out beside the gargoyle on a short stone neck and
    // its hinged lower jaw bites the target. Grit falls as it draws back.
    float F46StoneBite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color lichen=Rgb(.42f,.47f,.38f),slate=Rgb(.34f,.3f,.44f),rust=Rgb(.8f,.42f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.36f),grab=hit-born;
        int m=c.Marks[0];
        float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.55f,.8f,1.3f);
        var s=c.Stage(born,Places[m],Heading(K9Dir(c)));
        // It comes in on the caster's side of the target and a step to the left of the lane.
        var bite=new Vector3(-.5f,.5f,tall);
        var back=bite+new Vector3(-1.3f,.25f,-.15f);
        s.Floor("Grit stain",new(-.3f,.2f,.05f),2,Rgb(.03f,.03f,.035f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var neck=s.Hub("Lunge",bite);
        neck.Path.AddRange([back,back,bite,bite,back]);
        neck.PathAt.AddRange([0,Math.Max(.02f,grab-.16f),Math.Max(.04f,grab-.02f),grab+.12f,grab+.36f]);
        neck.GrowFrom=.4f;neck.Duration=.1f;
        Piece N(Piece p){On(p,neck);p.FadeIn=.06f;return p;}
        N(s.Limb("Neck",bite+new Vector3(-1.5f,.1f,-.25f),bite+new Vector3(-.3f,0,0),.4f,lichen,Surface.Masonry)).Segments=8;
        N(s.Add("Skull",Shape.BevelBlock,bite+new Vector3(-.12f,0,.06f),.62f,.5f,slate,Surface.Masonry));
        N(s.Ovoid("Snout",bite+new Vector3(.22f,0,.1f),new(1,0,-.12f),.4f,.62f,lichen,Surface.Masonry));
        N(s.Ovoid("Rust stain",bite+new Vector3(.3f,0,-.08f),SX,.2f,.4f,rust,Surface.Masonry));
        for(int side=-1;side<=1;side+=2){
            N(s.Limb($"Horn {side}",bite+new Vector3(-.25f,side*.2f,.26f),bite+new Vector3(-.6f,side*.34f,.56f),.16f,slate,Surface.Masonry,kind:Shape.Cone)).Segments=6;
            N(s.Light($"Eye {side}",bite+new Vector3(.12f,side*.19f,.24f),.3f,rust,Surface.Spark,.95f)).Lavish=side>0;
        }
        var jaw=On(s.Hub("Jaw",bite+new Vector3(-.1f,0,-.12f)),neck);
        jaw.Hinge=SY;jaw.Turn.AddRange([(0,34),(Math.Max(.02f,grab-.1f),34),(grab,0),(grab+.1f,10),(grab+.3f,4)]);
        On(s.Limb("Jawbone",bite+new Vector3(-.1f,0,-.14f),bite+new Vector3(.5f,0,-.16f),.3f,slate,Surface.Masonry),jaw).Segments=8;
        for(int side=-1;side<=1;side+=2)
            On(s.Limb($"Fang {side}",bite+new Vector3(.4f,side*.1f,-.12f),bite+new Vector3(.42f,side*.1f,.08f),.09f,lichen,Surface.Ivory,kind:Shape.Cone),jaw).Segments=6;
        Brief(s.Light("Bite",new(-.1f,.15f,tall),2,light,Surface.Starburst,.95f),grab-.02f,.22f,.3f);
        Brief(s.Floor("Bite ring",new(0,0,.08f),2.4f,main,Surface.Wave,.8f),grab,.4f,.3f);
        for(int i=0;i<5;i++){
            float a=i*1.3f;
            var grit=s.Add($"Grit {i}",Shape.BevelBlock,default,.12f+.03f*(i%3),.1f,i%2==0?lichen:slate,Surface.Masonry,new(i*50,20,i*80));
            Arc(grit,bite+new Vector3(.2f,0,-.1f),new Vector3(-.2f+.5f*MathF.Cos(a),.3f+.5f*MathF.Sin(a),.06f),.25f,6);
            Brief(grit,grab+.05f+.03f*i,.36f);grit.SwingDegrees=220;grit.Lavish=i>2;
        }
        var dust=s.Light("Stone dust",bite+new Vector3(.1f,0,-.3f),1.3f,Rgb(.5f,.5f,.48f),Surface.Smoke,.45f);
        Brief(dust,grab+.04f,.5f,.5f);dust.Travel=-SZ*.4f;
        s.Lasts(grab+.45f);
        return hit;
    }

    // ── Organ Shriek · stone pipe organ ──────────────────────────────────────
    // A rank of seven stone organ pipes rises upstage of the party. The shutters at
    // their mouths flap open one after another and each note throws a glint to an ally.
    float F46OrganShriek(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.45f,.45f,.43f),dark=Rgb(.28f,.28f,.3f),verdigris=Rgb(.25f,.55f,.45f),moon=Rgb(.55f,.4f,.85f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),land=hit-born,note=land-.46f;
        c.Beats(formed:born+.4f,act:born+note,settle:hit+.14f,end:hit+1.05f);
        var upstage=new Vector3(0,0,-1);
        var seat=K9Open(c.Centre+upstage*2.5f,1.2f,upstage);
        // The rank stands square to the view: it runs along the world's X and its mouths face downstage.
        var s=c.Stage(born,seat);
        Ground(s,Vector3.Zero,4.4f,main,light,false,land+1.05f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.8f,.05f,.3f,land+.55f,.35f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Plinth",Shape.BevelBlock,new(0,0,.2f),3.5f,.5f,dark,Surface.Masonry));
        var notes=c.Stage(born,Vector3.Zero);
        const float mouth=.95f;
        for(int i=0;i<7;i++){
            float x=(i-3)*.48f,tall=3.3f-.45f*Math.Abs(i-3)+(i%2==0?0:.12f),at=note+.06f*i;
            var foot=new Vector3(x,0,.3f);
            var pipe=R(s.Limb($"Pipe {i}",foot,foot+SZ*tall,.38f,i%2==0?stone:dark,Surface.Masonry));
            pipe.Segments=10;pipe.StartAt=.05f+.03f*i;
            var lip=R(s.Add($"Collar {i}",Shape.Torus,foot+SZ*(tall-.08f),.42f,.42f,verdigris,Surface.Bronze));
            lip.Thickness=.2f;lip.Segments=12;lip.Lavish=i%2==1;
            // A shutter hangs over each mouth on the downstage side and flaps up on its note.
            var hinge=foot+new Vector3(0,-.21f,mouth+.3f);
            var flap=R(s.Hub($"Shutter hinge {i}",hinge));
            flap.Hinge=SX;flap.Turn.AddRange([(0,0),(at-.02f,0),(at+.05f,-80),(at+.16f,-25),(at+.24f,-70),(land+.3f,0)]);
            On(s.Add($"Shutter {i}",Shape.Rect,hinge+new Vector3(0,-.02f,-.17f),.34f,.34f,verdigris,Surface.Bronze),flap);
            var glow=R(s.Light($"Mouth {i}",foot+new Vector3(0,-.2f,mouth+.12f),.5f,moon,Surface.Spark,.9f));
            glow.StartAt=at;glow.Lavish=i%2==0;
            // Each note leaves its mouth as a glint and lands on an ally.
            int ally=c.Marks[i%c.Marks.Length];
            var start=W(seat+new Vector3(x,.3f+mouth+.12f,.25f));
            var head=W(Places[ally])+SZ*(F45Chest(ally)+.5f);
            var glint=notes.Light($"Glint {i}",start,.8f,i%2==0?light:moon,Surface.Starburst,.95f);
            Arc(glint,start,head,1.2f+.2f*(i%3),8);
            Brief(glint,at+.03f,land-note-.03f+.02f*(i%3),.6f);glint.Lavish=i>=c.Marks.Length&&i%2==1;
            Brief(notes.Light($"Note {i}",start,1.5f,moon,Surface.Starburst,.8f),at,.2f,.4f).Lavish=true;
        }
        int k=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            Brief(notes.Light($"Keen {m}",feet+SZ*(F45Chest(m)+.5f),1.8f,light,Surface.Starburst,.9f),land+.06f*k,.3f,.3f);
            Brief(notes.Floor($"Keen ring {m}",feet+SZ*.09f,2.6f,main,Surface.Wave,.8f),land+.06f*k,.5f,.2f);
            k++;
        }
        notes.Lasts(land+.9f);
        s.Lasts(land+1.05f);
        return born+note;
    }

    // ── Stone Talon · drowned claws ──────────────────────────────────────────
    // Water only. Two barnacled stone claws break out of a rain pool under the
    // target. One rakes up its left side, then the other up its right, and the
    // grooves weep kelp green.
    float F46StoneTalon(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color pearl=Rgb(.56f,.58f,.6f),shade=Rgb(.36f,.4f,.46f),kelp=Rgb(.18f,.5f,.24f),deep=Rgb(.06f,.18f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),grab=hit-born;
        int m=c.Marks[0];
        float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.75f,1.1f,1.7f);
        var s=c.Stage(born,Places[m],Heading(K9Dir(c)));
        Ground(s,Vector3.Zero,2.6f,main,light,true,grab+1.05f);
        s.Floor("Deep",new(0,0,.06f),2.4f,deep,Surface.Stud,.5f).FadeIn=.15f;
        for(int side=-1;side<=1;side+=2){
            float rake=grab+(side>0?0:.22f);
            var foot=new Vector3(0,side*.78f,0);
            var arm=s.Hub($"Claw {side}",foot);
            arm.Path.AddRange([foot-SZ*1.9f,foot-SZ*1.9f,foot-SZ*.7f,foot+SZ*.35f,foot+SZ*.35f,foot-SZ*2]);
            arm.PathAt.AddRange([0,Math.Max(.01f,rake-.3f),Math.Max(.02f,rake-.12f),rake+.03f,rake+.3f,rake+.55f]);
            // The wrist tips the talons in across the target as the claw comes up.
            var wrist=On(s.Hub($"Wrist {side}",foot+SZ*.75f),arm);
            wrist.Hinge=SX;wrist.Turn.AddRange([(0,-side*16),(Math.Max(.01f,rake-.12f),-side*16),(rake+.03f,side*24),(rake+.3f,side*14)]);
            On(s.Limb($"Forearm {side}",foot-SZ*.4f,foot+SZ*.8f,.42f,shade,Surface.Masonry),arm).Segments=8;
            On(s.Ovoid($"Palm {side}",foot+SZ*.95f,SZ,.56f,.5f,pearl,Surface.Masonry),wrist);
            for(int i=-1;i<=1;i++){
                var root=foot+new Vector3(i*.2f,0,1.1f);
                On(s.Limb($"Talon {side}/{i}",root,root+new Vector3(i*.05f,-side*.26f,.55f),.17f,pearl,Surface.Ivory,kind:Shape.Cone),wrist).Segments=6;
            }
            for(int i=0;i<2;i++){
                var barnacle=On(s.Ovoid($"Barnacle {side}/{i}",foot+new Vector3(.18f*(i*2-1),side*.14f,.3f+.4f*i),new(0,side,.3f),.16f,.14f,Rgb(.5f,.5f,.44f),Surface.Ivory),arm);
                barnacle.Lavish=i==1;
            }
            On(s.Limb($"Kelp {side}",foot+new Vector3(-.15f,side*.12f,.85f),foot+new Vector3(-.3f,side*.2f,.2f),.1f,kelp,Surface.Bark),arm).Lavish=side<0;
            // Three grooves up that side of the target, weeping green.
            for(int i=-1;i<=1;i++){
                var groove=s.Streak($"Groove {side}/{i}",new(i*.2f,side*.34f,.3f),new(i*.2f+.04f,side*.3f,tall),.26f,i==0?light:kelp,.9f);
                Brief(groove,rake-.02f+.01f*(i+1),.55f,.6f);groove.Lavish=i==1;
                var weep=s.Light($"Weep {side}/{i}",new(i*.2f,side*.34f,tall*.6f),.3f,kelp,Surface.Spark,.9f);
                Brief(weep,rake+.1f,.5f);weep.Travel=-SZ*(tall*.5f);weep.Lavish=i!=0;
            }
            Brief(s.Light($"Rake {side}",new(0,side*.3f,tall*.7f),2,light,Surface.Starburst,.9f),rake-.02f,.22f,.3f);
            Brief(s.Floor($"Splash {side}",new(0,side*.5f,.1f),2.4f,light,Surface.Wave,.8f),Math.Max(0,rake-.14f),.45f,.2f).Lavish=side<0;
        }
        Quake(c,hit+.22f,.05f,.2f);
        s.Lasts(grab+1.05f);
        return hit;
    }

    // ── Night Toll · bell clapper ────────────────────────────────────────────
    // A great iron clapper swings down on its chain like a pendulum, strikes the
    // target and swings back to the gargoyle with the target's light trailing
    // behind it. One dull ring spreads where it struck.
    float F46NightToll(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.14f,.16f,.26f),rust=Rgb(.72f,.36f,.12f),wisp=Rgb(.6f,.42f,.95f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.86f),grab=hit-born,drop=Math.Max(.2f,grab-.42f);
        c.Beats(formed:born+.3f,act:born+drop,settle:hit+.1f,end:hit+1.05f);
        int m=c.Marks[0];
        var s=c.Stage(born,Vector3.Zero);
        var near=W(c.Source)+SZ*1.2f;
        var far=W(Places[m])+SZ*F45Chest(m);
        var flat=far-near;flat.Z=0;
        float half=Math.Max(.8f,flat.Length()*.5f);
        var along=flat.Length()>.2f?flat.Normalized():W(K9Dir(c));
        // The chain hangs from a point over the middle of the lane, so the clapper is level with the target's chest at each end of its swing.
        float rise=Math.Clamp(half*1.15f,2.6f,4.3f);
        var pivot=(near+far)*.5f;pivot.Z=far.Z+rise;
        float length=MathF.Sqrt(half*half+rise*rise),swing=Mathf.RadToDeg(MathF.Atan2(half,rise));
        var arm=s.Hub("Swing",pivot);
        arm.Hinge=along.Cross(SZ);
        arm.Turn.AddRange([(0,-swing-10),(drop,-swing-10),(grab,swing),(grab+.06f,swing),(grab+.5f,-swing),(grab+.62f,-swing+6)]);
        Piece A(Piece p){On(p,arm);p.EndAtDuration=true;p.Duration=grab+.72f-p.StartAt;p.FadeIn=.1f;p.FadeOut=.12f;return p;}
        int links=Math.Max(5,(int)((length-1.1f)/.42f));
        for(int i=0;i<links;i++){
            var link=s.Add($"Link {i}",Shape.Torus,pivot-SZ*(.2f+.42f*i),.3f,.3f,i%2==0?iron:rust,Surface.Bronze,i%2==0?new(90,0,0):new(90,0,90));
            link.Thickness=.28f;link.Segments=10;link.StartAt=.03f*i;link.Lavish=i%3==2;
            A(link);
        }
        var bob=pivot-SZ*length;
        A(s.Limb("Stem",bob+SZ*1.05f,bob+SZ*.25f,.2f,iron,Surface.Bronze)).Segments=8;
        A(s.Ovoid("Clapper",bob,SZ,.72f,.8f,iron,Surface.Bronze));
        var band=A(s.Add("Rust band",Shape.Torus,bob+SZ*.12f,.7f,.7f,rust,Surface.Bronze));
        band.Thickness=.14f;band.Segments=16;
        A(s.Ovoid("Knob",bob-SZ*.42f,SZ,.3f,.3f,rust,Surface.Bronze));
        // What it tore loose rides home behind the clapper.
        var stolen=On(s.Light("Stolen light",bob+along*.35f,1.5f,wisp,Surface.Corona,.9f),arm);
        Brief(stolen,grab,.62f);stolen.FadeIn=.06f;
        var tail=On(s.Streak("Light trail",bob+along*2.2f,bob+along*.3f,.8f,wisp,.8f),arm);
        Brief(tail,grab+.04f,.5f);tail.FadeIn=.08f;
        var feet=W(Places[m]);
        Brief(s.Floor("Toll",feet+SZ*.09f,3.4f,main,Surface.Wave,.85f),grab,.7f,.12f);
        Brief(s.Floor("Second toll",feet+SZ*.11f,2.6f,wisp,Surface.Wave,.6f),grab+.14f,.7f,.12f).Lavish=true;
        Brief(s.Light("Struck",far,2.2f,light,Surface.Starburst,.95f),grab-.02f,.24f,.3f);
        for(int i=0;i<3;i++){
            var mote=s.Light($"Torn light {i}",far,.6f,wisp,Surface.Spark,.9f);
            Brief(mote,grab+.03f*i,.4f);mote.Travel=-along*(.8f+.3f*i)+SZ*.3f;mote.Lavish=i>0;
        }
        Brief(s.Light("Taken",near,2,wisp,Surface.Starburst,.8f),grab+.5f,.3f,.4f);
        Brief(s.Floor("Taken ring",W(c.Source)+SZ*.09f,2.4f,wisp,Surface.Wave,.7f),grab+.5f,.45f,.2f);
        s.Lasts(grab+.95f);
        return born+drop;
    }

    // ── Rooftop Dive · slate gable ───────────────────────────────────────────
    // A steep slate roof with a chimney rises upstage of the target. Its slates
    // slide off in a sheet and shear the target's wards away, the dive lands twice
    // and the chimney pot topples onto the target last.
    float F46RooftopDive(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.3f,.38f,.56f),brick=Rgb(.62f,.24f,.16f),moss=Rgb(.3f,.5f,.2f),timber=Rgb(.2f,.16f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.05f),grab=hit-born,slide=Math.Max(.4f,grab-.32f);
        int m=c.Marks[0];
        var upstage=new Vector3(0,0,-1);
        var seat=K9Open(Places[m]+upstage*1.9f+K9Dir(c)*.4f,.9f,upstage);
        var toward=Places[m]-seat;toward.Y=0;
        float gap=Math.Max(1.2f,toward.Length());
        // The stage looks from the roof to the target, which stands at (gap,0,0).
        var s=c.Stage(born,seat,Heading(toward));
        var target=new Vector3(gap,0,0);
        float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.8f,1.4f);
        Ground(s,new(-.4f,0,0),3.6f,main,light,false,grab+1.15f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.05f,.34f,grab+.78f,.3f);
        Piece R(Piece p)=>On(p,rise);
        const float wide=2.5f;
        R(s.Add("Wall",Shape.BevelBlock,new(-.35f,0,.55f),wide,1.1f,brick,Surface.Masonry,new(0,0,90)));
        R(s.Add("Loft",Shape.BevelBlock,new(-.9f,0,1.6f),wide,1,brick*.85f,Surface.Masonry,new(0,0,90)));
        // The roof plane runs from the ridge down to the eave on the target's side.
        Vector3 ridge=new(-1.05f,0,2.7f),eave=new(.5f,0,1.12f);
        var down=(eave-ridge).Normalized();
        var normal=new Vector3(-down.Z,0,down.X);
        float tilt=Mathf.RadToDeg(MathF.Atan2(down.X,down.Z)),run=(eave-ridge).Length();
        R(s.Add("Roof deck",Shape.Rect,(ridge+eave)*.5f-normal*.05f,wide,run,timber,Surface.Masonry,new(tilt,0,90)));
        const int rows=5;
        var lip=eave+down*.5f+normal*.05f;
        for(int i=0;i<rows;i++){
            var rest=ridge+down*(run*(i+.5f)/rows)+normal*(.02f+.012f*i);
            var row=R(s.Add($"Slates {i}",Shape.Rect,rest,wide+.1f,run/rows+.14f,i%2==0?slate:slate*.8f,Surface.Masonry,new(tilt,0,90)));
            // The sheet lets go from the eave upward, runs off the roof and lands on the target.
            float go=slide+.035f*(rows-1-i);
            row.Path.AddRange([rest,rest,lip,new Vector3(gap-.1f,.3f*(i-2),.9f)]);
            row.PathAt.AddRange([0,go,go+.12f,go+.24f]);
            row.EndAtDuration=true;row.Duration=go+.27f;row.FadeOut=.05f;
        }
        R(s.Limb("Ridge",ridge+new Vector3(0,-wide*.5f,.04f),ridge+new Vector3(0,wide*.5f,.04f),.2f,slate*.7f,Surface.Masonry)).Segments=6;
        var stack=ridge+new Vector3(-.1f,.75f,-.2f);
        R(s.Limb("Chimney",stack,stack+SZ,.5f,brick,Surface.Masonry)).Segments=6;
        for(int i=0;i<3;i++){
            var tuft=R(s.Ovoid($"Moss {i}",i==0?eave+new Vector3(.02f,-.8f,.02f):i==1?ridge+new Vector3(.1f,-.5f,.08f):new Vector3(.22f,.9f,.75f),SZ,.5f,.2f,moss,Surface.Bark));
            tuft.StartAt=.3f;tuft.Lavish=i==2;
        }
        // The pot sits on the stack until the blows are done, then tumbles onto the target.
        var potAt=stack+SZ*1.2f;
        float topple=grab+.24f,crash=grab+.5f;
        var pot=R(s.Hub("Pot",potAt));
        pot.Path.Add(potAt);pot.PathAt.Add(0);
        for(int k=0;k<=8;k++){
            float u=k/8f;
            pot.Path.Add(potAt.Lerp(target+SZ*1.1f,u)+SZ*(4*u*(1-u)*.7f));pot.PathAt.Add(topple+(crash-topple)*u);
        }
        pot.Hinge=SY;pot.Turn.AddRange([(0,0),(topple-.08f,0),(topple,25),(crash,300)]);
        Piece P(Piece p){On(p,pot);p.EndAtDuration=true;p.Duration=crash+.03f;p.FadeOut=.04f;return p;}
        P(s.Limb("Chimney pot",potAt-SZ*.2f,potAt+SZ*.32f,.4f,brick*1.1f,Surface.Masonry)).Segments=10;
        var rim=P(s.Add("Pot rim",Shape.Torus,potAt+SZ*.32f,.44f,.44f,timber,Surface.Bronze));
        rim.Thickness=.2f;rim.Segments=12;
        var smoke=s.Light("Chimney smoke",potAt+SZ*.6f,1.1f,Rgb(.2f,.2f,.22f),Surface.Smoke,.55f);
        smoke.Blend=Blend.Alpha;Brief(smoke,.42f,Math.Max(.15f,topple-.5f),.6f);smoke.Travel=SZ*.8f;smoke.Lavish=true;
        // The wards shear away under the slates.
        var ward=s.Light("Torn ward",target+SZ*tall,1.7f,light,Surface.Corona,.85f);
        Arc(ward,target+SZ*tall,target+new Vector3(1.2f,-1.4f,.3f),1,8);
        Brief(ward,grab-.08f,.45f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.3f;
            var shard=s.Add($"Slate shard {i}",Shape.BevelBlock,default,.3f,.12f,slate,Surface.Masonry,new(i*40,30,i*75));
            Arc(shard,target+SZ*.8f,target+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.08f),.6f,6);
            Brief(shard,grab-.05f+.02f*i,.42f);shard.SwingDegrees=280;shard.Lavish=i>2;
        }
        // The dive off the ridge and the two blows.
        Brief(s.Streak("Dive",ridge+new Vector3(0,-.3f,.6f),target+SZ*tall,.9f,main,.8f),grab-.14f,.3f,.5f);
        for(int n=0;n<2;n++){
            float at=grab+.2f*n;
            Brief(s.Light($"Blow {n}",target+SZ*tall,2.6f-.4f*n,light,Surface.Starburst,.95f),at-.02f,.24f,.3f);
            for(int i=-1;i<=1;i+=2)
                Brief(s.Streak($"Talon {n}/{i}",target+new Vector3(-.7f,.3f*i,tall+.7f),target+new Vector3(.6f,.3f*i+.1f*(n*2-1),tall-.5f),.45f,i<0?light:main,.95f),at,.26f,.5f).Lavish=n==1&&i>0;
            Brief(s.Floor($"Blow ring {n}",target+SZ*(.1f+.02f*n),3.2f,main,Surface.Wave,.85f),at,.45f,.15f).Lavish=n==1;
        }
        Brief(s.Light("Pot crash",target+SZ*1.1f,2.6f,light,Surface.Starburst,.95f),crash-.02f,.26f,.3f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.8f;
            var sherd=s.Add($"Pot sherd {i}",Shape.BevelBlock,default,.24f,.16f,brick,Surface.Masonry,new(i*60,20,i*95));
            Arc(sherd,target+SZ*1.1f,target+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.5f,6);
            Brief(sherd,crash+.01f*i,.4f);sherd.SwingDegrees=300;sherd.Lavish=i>1;
        }
        var soot=s.Light("Soot",target+SZ*1.2f,2,Rgb(.2f,.2f,.22f),Surface.Smoke,.55f);
        soot.Blend=Blend.Alpha;Brief(soot,crash,.7f,.5f);soot.Travel=SZ*.8f;
        Quake(c,born+.06f,.07f,.3f);Quake(c,hit+.2f,.07f,.2f);Quake(c,hit+.5f,.08f,.2f);
        s.Lasts(grab+1.15f);
        var fx=Sparks(c,Places[m],hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,28,true);
        return hit;
    }

    // ── Antler Flick · antler sprig ──────────────────────────────────────────
    // A small branch of antler grows forward from the keeper's staff, buds at its
    // tip and flicks a firefly-green seed spark to the target.
    float F47AntlerFlick(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color antler=Rgb(.6f,.54f,.4f),moss=Rgb(.3f,.52f,.2f),berry=Rgb(.78f,.12f,.16f),firefly=Rgb(.6f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),land=hit-born,flick=Math.Max(.3f,land-.2f);
        c.Beats(formed:born+.28f,act:born+flick,settle:hit+.05f,end:hit+.75f);
        int m=c.Marks[0];
        var along=W(K9Dir(c));
        var across=new Vector3(-along.Y,along.X,0);
        var s=c.Stage(born,Vector3.Zero);
        weapons.TryGetValue(c.Who.Id,out var grip);
        var hand=grip!=null&&IsInstanceValid(grip)&&grip.IsInsideTree()?W(grip.GlobalPosition)+along*.2f:W(c.Source)+SZ*1.35f+along*.45f;
        // The whole sprig cocks back and snaps forward on the flick.
        var sprig=s.Hub("Sprig",hand);
        sprig.Hinge=along.Cross(SZ);
        sprig.Turn.AddRange([(0,0),(flick-.1f,24),(flick,-16),(flick+.16f,0)]);
        Piece G(Piece p,float start){
            On(p,sprig);p.StartAt=start;p.Sizes.AddRange([(0,.1f),(.16f,1)]);
            p.EndAtDuration=true;p.Duration=land+.3f-start;p.FadeOut=.1f;
            return p;
        }
        var beam=hand+along*.7f+SZ*.45f;
        var tip=beam+along*.3f+SZ*.22f;
        G(s.Limb("Beam",hand,beam,.12f,antler,Surface.Ivory),0);
        G(s.Limb("Brow tine",hand+(beam-hand)*.4f,hand+along*.5f+SZ*.6f+across*.22f,.09f,antler,Surface.Ivory,kind:Shape.Cone),.07f);
        G(s.Limb("Bez tine",hand+(beam-hand)*.7f,hand+along*.8f+SZ*.75f-across*.2f,.08f,antler,Surface.Ivory,kind:Shape.Cone),.12f);
        G(s.Limb("Crown tine",beam,tip,.08f,antler,Surface.Ivory,kind:Shape.Cone),.16f);
        G(s.Ovoid("Moss",hand+along*.08f,along,.26f,.3f,moss,Surface.Bark),.03f);
        // The bud swells at the tip and is spent on the flick.
        var bud=G(s.Ovoid("Bud",tip,SZ,.2f,.24f,berry,Surface.Plasma),.18f);
        bud.Sizes.Add((Math.Max(.18f,flick-.2f),1.7f));
        bud.Duration=Math.Max(.2f,flick-.16f);bud.FadeOut=.04f;
        var chest=W(Places[m])+SZ*F45Chest(m);
        var seed=s.Light("Seed spark",tip,.8f,firefly,Surface.Spark,1);
        Arc(seed,tip,chest,.5f,8);Brief(seed,flick,Math.Max(.1f,land-flick));seed.FadeOut=.05f;
        var wake=s.Light("Seed wake",tip,.5f,light,Surface.Starburst,.8f);
        wake.Path.AddRange(seed.Path);Brief(wake,flick+.03f,Math.Max(.1f,land-flick));wake.FadeOut=.05f;wake.Lavish=true;
        Brief(s.Light("Bud pop",tip,1.2f,berry,Surface.Starburst,.8f),flick-.02f,.18f,.4f);
        Brief(s.Light("Sting",chest,1.9f,light,Surface.Starburst,.95f),land-.02f,.22f,.3f);
        Brief(s.Floor("Seed ring",W(Places[m])+SZ*.08f,2.3f,main,Surface.Wave,.8f),land,.45f,.3f);
        for(int i=0;i<3;i++){
            float a=i*2.1f;
            var mote=s.Light($"Firefly {i}",chest,.4f,firefly,Surface.Spark,.9f);
            Brief(mote,land+.03f*i,.5f);mote.Travel=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.5f);mote.Lavish=i>0;
        }
        s.Lasts(land+.6f);
        return born+flick-.05f;
    }

    // ── Leaf Clasp · cupped leaves ───────────────────────────────────────────
    // Two broad golden leaves sprout from the moss before and behind each ally and
    // fold together around it like cupped hands. They open again, leave a bead of
    // light on the ally and wither.
    float F47LeafClasp(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.85f,.64f,.18f),amber=Rgb(.66f,.45f,.12f),moss=Rgb(.28f,.5f,.2f),dew=Rgb(.45f,.7f,.98f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.82f),grab=hit-born;
        c.Beats(formed:born+.36f,act:hit-.26f,settle:hit+.25f,end:hit+1.05f);
        int n=0;
        foreach(int m in c.Marks){
            float wait=.04f*n++,g=grab-wait;
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*1.05f,1.6f,2.4f);
            // Unturned, so one leaf stands upstage of the ally and a lower one downstage, and both show their faces to the view.
            var s=c.Stage(born,Places[m]);
            var bed=s.Floor("Moss bed",new(0,0,.05f),2.6f,moss*.7f,Surface.Stud,.55f);
            bed.FadeIn=.2f;bed.GrowFrom=.3f;bed.Duration=.3f;
            s.Floor("Moss shade",new(0,0,.04f),2.8f,Rgb(.02f,.04f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            for(int side=-1;side<=1;side+=2){
                var foot=new Vector3(0,side*.9f,.05f);
                float high=side>0?tall:tall*.62f;
                var fold=s.Hub($"Leaf {side}",foot);
                fold.StartAt=wait;fold.Hinge=SX;
                fold.Turn.AddRange([(0,-side*38),(g-.26f,-side*38),(g,side*36),(g+.26f,side*36),(g+.5f,-side*24)]);
                fold.Sizes.AddRange([(0,.08f),(.26f,1),(g+.5f,1),(g+.85f,.25f)]);
                Piece L(Piece p){On(p,fold);p.EndAtDuration=true;p.Duration=g+.9f;p.FadeOut=.15f;return p;}
                var blade=L(K9Card(s,$"Blade {side}",foot,1.5f,high,gold,Surface.Leaf,default));
                if(side<0)blade.Alpha=.8f;
                L(K9Card(s,$"Heart {side}",foot-SY*(side*.02f),.9f,high*.8f,amber,Surface.Leaf,default)).Lavish=true;
                L(s.Limb($"Midrib {side}",foot,foot+SZ*(high*.86f),.07f,moss,Surface.Bark));
                L(s.Ovoid($"Tuft {side}",foot,SZ,.5f,.24f,moss,Surface.Bark));
                L(s.Ovoid($"Dew {side}",foot+new Vector3(.2f,-side*.04f,high*.8f),SZ,.17f,.17f,dew,Surface.Plasma)).Lavish=side<0;
            }
            var bead=s.Light("Bead",new(0,0,tall*.55f),.9f,light,Surface.Corona,.9f);
            Brief(bead,grab+.04f,.85f);bead.FadeIn=.12f;
            Brief(s.Light("Clasp",new(0,0,tall*.5f),2.4f,light,Surface.Starburst,.7f),grab-.02f,.3f,.4f);
            Brief(s.Floor("Mend ring",new(0,0,.09f),2.8f,main,Surface.Wave,.8f),grab,.55f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+n;
                var drop=s.Light($"Dew mote {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.36f,dew,Surface.Spark,.95f);
                Brief(drop,grab+.08f+.06f*i,.6f);drop.Travel=SZ*1.5f;drop.Lavish=i>0;
            }
            s.Lasts(grab+1.05f);
        }
        return hit-.26f;
    }

    // ── Forest Wind · maple keys ─────────────────────────────────────────────
    // A cluster of giant winged seeds hangs over the party. Each one lets go, spins
    // down on its single wing to an ally and bursts into dew, and a breeze runs out.
    float F47ForestWind(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color tan=Rgb(.6f,.47f,.28f),wing=Rgb(.38f,.62f,.24f),dew=Rgb(.45f,.72f,.98f),twig=Rgb(.34f,.24f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.86f),land=hit-born,loose=Math.Max(.3f,land-.44f);
        c.Beats(formed:born+.3f,act:born+loose,settle:hit+.2f,end:hit+1.05f);
        var s=c.Stage(born,Vector3.Zero);
        // The cluster hangs a little upstage of the party's middle so it does not cover them.
        var crown=W(c.Centre)+new Vector3(0,.9f,3.7f);
        Piece T(Piece p){p.EndAtDuration=true;p.Duration=loose+.35f-p.StartAt;p.FadeIn=.1f;p.FadeOut=.15f;return p;}
        T(s.Limb("Twig",crown+new Vector3(.3f,.2f,1.6f),crown+SZ*.15f,.12f,twig,Surface.Bark));
        T(s.Ovoid("Twig knot",crown+SZ*.12f,SZ,.24f,.24f,twig,Surface.Bark));
        for(int i=0;i<2;i++)
            T(K9Card(s,$"Twig leaf {i}",crown+SZ*.3f,.5f,.9f,wing,Surface.Leaf,new(-70,0,i*150+40))).Lavish=i==1;
        int count=c.Marks.Length,k=0;
        foreach(int m in c.Marks){
            int rank=k++;
            float a=rank*MathF.Tau/Math.Max(count,3)+.5f;
            var hang=crown+new Vector3(.34f*MathF.Cos(a),.34f*MathF.Sin(a),-.2f);
            var head=W(Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.9f,1.2f,2.1f);
            float begin=.08f+.04f*rank,down=land+.04f*rank,goL=loose+.03f*rank-begin,downL=down-begin;
            var key=s.Hub($"Key {m}",hang);
            key.StartAt=begin;
            key.Path.Add(hang);key.PathAt.Add(0);
            var sway=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            for(int j=0;j<=10;j++){
                float u=j/10f;
                key.Path.Add(hang.Lerp(head,u)+sway*(.5f*MathF.Sin(u*MathF.Tau*1.5f)*(1-u)));key.PathAt.Add(goL+(downL-goL)*u);
            }
            // It spins about the upright as it falls.
            key.Hinge=SZ;key.Turn.AddRange([(0,rank*70),(goL,rank*70),(downL,rank*70+1260)]);
            Piece K(Piece p){On(p,key);p.EndAtDuration=true;p.Duration=downL+.02f;p.FadeIn=.1f;p.FadeOut=.03f;return p;}
            // The nut hangs lowest and the single wing stands off to one side, tilted like a blade.
            K(s.Ovoid($"Nut {m}",hang,new(1,0,-.3f),.26f,.4f,tan,Surface.Bark));
            K(s.Add($"Wing {m}",Shape.Rect,hang+new Vector3(.62f,0,.16f),.44f,1.15f,wing,Surface.Feather,new(72,0,90)));
            K(s.Limb($"Vein {m}",hang+new Vector3(.1f,.18f,.06f),hang+new Vector3(1.12f,.2f,.34f),.05f,tan,Surface.Bark)).Lavish=true;
            K(s.Ovoid($"Dewdrop {m}",hang-SZ*.2f,SZ,.14f,.14f,dew,Surface.Plasma)).Lavish=rank%2==1;
            Brief(s.Light($"Burst {m}",head,2,light,Surface.Starburst,.85f),down-.02f,.26f,.3f);
            Brief(s.Floor($"Dew ring {m}",W(Places[m])+SZ*.09f,2.6f,main,Surface.Wave,.8f),down,.5f,.2f);
            for(int i=0;i<4;i++){
                float b=i*MathF.Tau/4+rank;
                var drop=s.Light($"Dew {m}/{i}",head,.36f,dew,Surface.Spark,.95f);
                Arc(drop,head,head+new Vector3(.6f*MathF.Cos(b),.6f*MathF.Sin(b),-.9f),.35f,6);
                Brief(drop,down+.01f*i,.45f);drop.Lavish=i>1;
            }
        }
        // The breeze runs out through the grass from the middle of the party.
        var middle=W(c.Centre)+SZ*.08f;
        var breeze=Brief(s.Floor("Breeze",middle,3,light,Surface.Wave,.7f),land,.7f,.3f);
        breeze.GrowTo=2.4f;
        var second=Brief(s.Floor("Second breeze",middle+SZ*.02f,2.4f,main,Surface.Wave,.5f),land+.14f,.7f,.3f);
        second.GrowTo=2.2f;second.Lavish=true;
        s.Lasts(land+.95f);
        return born+loose;
    }

    // ── Dream Ward · night moth ──────────────────────────────────────────────
    // Dark only. A giant moth of dark glass, veined fel green, settles out of the
    // air over the party. It folds its four wings down around them as a shield,
    // holds, opens them again and lifts away, and the dust it sheds mends each ally.
    float F47DreamWard(Casting c)
    {
        c.Tone=null;
        Color light=c.Light;
        Color glass=Rgb(.1f,.09f,.16f),pane=Rgb(.2f,.15f,.3f),wine=Rgb(.55f,.08f,.2f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),grab=hit-born;
        // Folding starts early so that the wings open again, and the dust falls, on the hit.
        float fold=Math.Max(.5f,grab-.85f),folded=fold+.25f,open=Math.Max(folded+.2f,grab-.22f),lift=grab+.35f;
        c.Beats(formed:born+fold*.85f,act:born+fold,settle:hit+.3f,end:hit+1.05f);
        float size=Math.Clamp(c.Spread/2.6f,1,1.35f);
        // The body points upstage, so the wings span the view from left to right over the party.
        var s=c.Stage(born,c.Centre,MathF.PI*.5f,size);
        const float high=2.9f;
        var shade=s.Floor("Moth shadow",new(0,0,.05f),5.2f,Rgb(.02f,.01f,.04f),Surface.Veil,.6f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.4f;
        var rest=new Vector3(0,0,high);
        var body=s.Hub("Moth",rest);
        body.Path.AddRange([rest+new Vector3(-1.5f,0,4),rest,rest,rest+new Vector3(1.2f,0,4.5f)]);
        body.PathAt.AddRange([0,fold*.85f,lift,lift+.42f]);
        // It bobs on the air while it hovers.
        body.Animate=(p,t)=>p.Node.Position+=SZ*(.07f*MathF.Sin(t*9));
        Piece M(Piece p)=>On(p,body);
        M(s.Ovoid("Thorax",rest,SX,.6f,.9f,glass,Surface.Plasma));
        M(s.Ovoid("Abdomen",rest+new Vector3(-.85f,0,-.05f),SX,.44f,1.2f,pane,Surface.Plasma));
        M(s.Ovoid("Head",rest+new Vector3(.52f,0,.04f),SX,.4f,.36f,glass,Surface.Plasma));
        M(s.Light("Fel glow",rest,2.4f,fel,Surface.Smoke,.3f));
        for(int i=0;i<3;i++){
            var band=M(s.Add($"Band {i}",Shape.Torus,rest+new Vector3(-.55f-.3f*i,0,-.05f),.42f-.07f*i,.42f-.07f*i,fel,Surface.Plain,new(0,90,0),.7f));
            band.Thickness=.14f;band.Segments=14;band.Lavish=i==1;
        }
        for(int side=-1;side<=1;side+=2){
            M(s.Limb($"Antenna {side}",rest+new Vector3(.62f,side*.1f,.14f),rest+new Vector3(1.25f,side*.5f,.5f),.06f,fel,Surface.Plain,.8f));
            M(s.Light($"Eye {side}",rest+new Vector3(.62f,side*.16f,.1f),.34f,wine,Surface.Spark,1));
            for(int pair=0;pair<2;pair++){
                float span=pair==0?2.7f:2,chord=pair==0?1.6f:1.35f,sweep=pair==0?12:-32;
                var root=rest+new Vector3(pair==0?.22f:-.3f,side*.26f,pair==0?.06f:0);
                // Each wing beats as the moth settles, folds down past the party, opens and beats away.
                var wing=M(s.Hub($"Wing {side}/{pair}",root));
                wing.Hinge=SX;
                wing.Turn.AddRange([(0,side*32),(fold*.22f,-side*12),(fold*.44f,side*30),(fold*.66f,-side*10),(fold*.9f,side*10),(fold,side*8),
                    (folded,-side*66),(open,-side*66),(grab,side*18),(lift,-side*10),(lift+.14f,side*30),(lift+.28f,-side*10)]);
                var turn=new Vector3(90,0,side<0?sweep:180-sweep);
                var membrane=On(K9Card(s,$"Glass {side}/{pair}",root,chord,span,pair==0?pane:glass,Surface.Leaf,turn),wing);
                membrane.Alpha=.82f;
                var veins=On(K9Card(s,$"Veins {side}/{pair}",root+SZ*.02f,chord*.96f,span*.98f,fel,Surface.Web,turn,.55f),wing);
                veins.Lavish=pair==1;
                float lean=Mathf.DegToRad(sweep);
                var way=new Vector3(MathF.Sin(lean),side*MathF.Cos(lean),0);
                var spot=On(s.Add($"Eyespot {side}/{pair}",Shape.Disc,root+way*(span*.62f)+SZ*.03f,chord*.5f,chord*.5f,wine,Surface.Iris,new(90,0,0)),wing);
                spot.Alpha=.95f;
            }
        }
        Brief(s.Floor("Ward",new(0,0,.08f),5.6f,fel,Surface.Corona,.7f),folded-.05f,.6f,.5f);
        Brief(s.Light("Hush",new(0,0,1.4f),5,light,Surface.Starburst,.5f),folded-.02f,.35f,.4f);
        s.Lasts(lift+.55f);

        // The dust falls from the opening wings onto every ally.
        var dust=c.Stage(born,Vector3.Zero);
        var over=W(c.Centre)+SZ*(high*size*.8f);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*F45Chest(m);
            for(int i=0;i<5;i++){
                float a=i*2.399963f+n;
                var start=over+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.2f*(i%3));
                var mote=dust.Light($"Moth dust {m}/{i}",start,.42f,i%3==0?wine:fel,Surface.Spark,.95f);
                mote.Path.AddRange([start,chest+new Vector3(.25f*MathF.Cos(a),.25f*MathF.Sin(a),.3f)]);
                Brief(mote,grab-.1f+.05f*i,.45f,.7f);mote.Lavish=i>2;
            }
            Brief(dust.Light($"Mended {m}",chest,2,fel,Surface.Starburst,.6f),grab+.28f,.4f,.4f);
            var ring=dust.Floor($"Ward ring {m}",feet+SZ*.09f,2.6f,fel,Surface.Corona,.7f);
            Brief(ring,folded,grab-folded+.9f,.4f);ring.SpinDegreesPerSecond=40;ring.Lavish=n%2==1;
            n++;
        }
        dust.Lasts(grab+1f);
        return born+fold;
    }

    static Sculptor[] Moves15Table()=>[
        new("shelf:kind:47:0","antler sprig",(v,c)=>v.F47AntlerFlick(c),.04f),
        new("shelf:kind:47:1:Mend","cupped leaves",(v,c)=>v.F47LeafClasp(c),0),
        new("shelf:kind:47:1:Pulse","maple keys",(v,c)=>v.F47ForestWind(c),0),
        new("kind:47:2:Haven","night moth",(v,c)=>v.F47DreamWard(c),0),
        new("kind:46:0","spout head",(v,c)=>v.F46StoneBite(c),.06f,CastMode.Close),
        new("shelf:kind:46:1:Howl","stone pipe organ",(v,c)=>v.F46OrganShriek(c),0),
        new("kind:46:1:Rip","drowned claws",(v,c)=>v.F46StoneTalon(c),.12f,CastMode.Close),
        new("kind:46:1:Drain","bell clapper",(v,c)=>v.F46NightToll(c),.1f),
        new("kind:46:2:Ambush","slate gable",(v,c)=>v.F46RooftopDive(c),.2f,CastMode.Close),
        new("shelf:kind:45:0","sticky burr",(v,c)=>v.F45BurrCurse(c),.04f),
        new("kind:45:1:Web","leaf hammock",(v,c)=>v.F45LeafHammock(c),.06f),
        new("shelf:kind:45:1:Plague","giant puffball",(v,c)=>v.F45SporePouch(c),.08f),
        new("kind:45:2:Snare","thorn spring",(v,c)=>v.F45VineTrap(c),.16f),
        new("shelf:kind:45:2:DrainLife","golden sundew",(v,c)=>v.F45SapFeast(c),.12f)];
}
