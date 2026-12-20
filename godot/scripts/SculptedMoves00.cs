using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Human Warrior (steel, heraldry and castle stone), the
// Human Wizard (the study: books, brass, crystal and clockwork) and the Troll
// Magi (teak, tusk, gourds and cord). Each is written in its subject's own
// colours and regraded by the caster's element. A move that one element owns
// is drawn in that element's colours and switches the regrade off.
public partial class Valley
{
    static Sculptor[] Moves00Table()=>[
        new("kind:0:0","sundered pauldron",(v,c)=>v.F0Shieldbreaker(c),.06f,CastMode.Close),
        new("kind:0:1:Bash","spiked kite shield",(v,c)=>v.F0ShieldBash(c),.12f,CastMode.Close),
        new("kind:0:1:Mark","black gauntlet",(v,c)=>v.F0Challenge(c),.08f),
        new("kind:0:2:Execute","king's sword",(v,c)=>v.F0Kingslayer(c),.24f,CastMode.Close),
        new("kind:0:2:Bastion","crenellated rampart",(v,c)=>v.F0LastRampart(c),.22f),
        new("shelf:kind:1:1:Nova","crystal snowflake",(v,c)=>v.F1SnowflakeSeal(c),.1f),
        new("shelf:kind:1:1:Drain","open tome",(v,c)=>v.F1Spellsteal(c),.07f),
        new("shelf:kind:1:1:Volley","crystal missiles",(v,c)=>v.F1ArcaneMissiles(c),.1f),
        new("kind:1:2:Prison","astronomical clock",(v,c)=>v.F1TimeStop(c),.18f),
        new("shelf:kind:2:1:Blight","tooth rattle",(v,c)=>v.F2SkullSmoke(c),.08f),
        new("kind:2:1:Strip","tusk hatchet",(v,c)=>v.F2MaskSplitter(c),.1f),
        new("kind:2:2:DrainLife","offering bowl",(v,c)=>v.F2BloodRite(c),.16f),
        new("kind:2:2:Snare","stake ring",(v,c)=>v.F2SpiritCage(c),.16f)];

    // A unit's height, kept inside the range a subject can be sized to.
    float F0Body(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f),1.1f,3f);

    // ── Human Warrior · Shieldbreaker · sundered pauldron ────────────────────
    // A riveted shoulder plate flashes up over the target as the sword lands. A
    // bright seam cuts it corner to corner and the two halves slide apart and drop.
    float F0Shieldbreaker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.4f,.48f,.66f),brass=Rgb(.78f,.6f,.24f),oxblood=Rgb(.46f,.08f,.1f);
        float hit=c.Contact;
        const float lead=.14f;
        foreach(int m in c.Marks){
            float high=F0Body(m)*.72f;
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            var centre=new Vector3(-.5f,0,high);
            // The seam runs from low on one side to high on the other.
            Vector3 seam=new(0,.71f,.71f),across=new(0,-.71f,.71f);
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.03f,.03f,.05f),Surface.Veil,.6f).Blend=Blend.Alpha;
            for(int side=-1;side<=1;side+=2){
                var at=centre+across*(.17f*side);
                var half=s.Hub($"Half {side}",at);
                var slid=at+seam*(.42f*side)+across*(.2f*side);
                half.Path.AddRange([at,at,slid,new Vector3(slid.X-.15f,slid.Y*1.5f,.14f)]);
                half.PathAt.AddRange([0,lead,lead+.16f,lead+.5f]);
                half.Hinge=SX;half.Turn.AddRange([(0,0),(lead+.1f,0),(lead+.5f,side*95)]);
                half.GrowFrom=.5f;half.Duration=.1f;
                Piece H(Piece p){On(p,half);p.FadeIn=.06f;return p;}
                H(s.Ovoid($"Lame {side}",at,seam,.36f,1.05f,steel,Surface.Runestone));
                H(s.Ovoid($"Outer lame {side}",at+across*(.27f*side)-SX*.05f,seam,.3f,.8f,steel*.8f,Surface.Runestone));
                H(s.Ovoid($"Lining {side}",at+across*(.12f*side)+SX*.12f,seam,.26f,.9f,oxblood,Surface.Plasma));
                H(s.Limb($"Trim {side}",at+across*(.44f*side)-seam*.4f,at+across*(.44f*side)+seam*.4f,.08f,brass,Surface.Bronze));
                H(s.Ovoid($"Rivet {side}",at-SX*.19f+seam*(.25f*side),SX,.11f,.11f,brass,Surface.Bronze));
            }
            Brief(s.Streak("Seam",centre-seam*1.1f-SX*.25f,centre+seam*1.1f-SX*.25f,.55f,light,.95f),lead-.03f,.3f,.3f);
            Brief(s.Light("Cut",centre-SX*.2f,2.2f,Colors.White.Lerp(light,.5f),Surface.Starburst,.95f),lead-.02f,.2f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.4f,main,Surface.Wave,.8f),lead,.4f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var chip=s.Add($"Rivet chip {i}",Shape.Sphere,default,.09f,.09f,brass,Surface.Bronze);
                Arc(chip,centre,centre+new Vector3(-.3f+.5f*MathF.Cos(a),.9f*MathF.Sin(a),-high+.08f),.5f,8);
                Brief(chip,lead+.01f*i,.4f);chip.Lavish=i>0;
            }
            s.Lasts(lead+.6f);
        }
        return hit;
    }

    // ── Human Warrior · Shield Bash · spiked kite shield ─────────────────────
    // A kite shield as tall as the warrior swings in from the side on its arm
    // strap, slams the target flat-on and rebounds. Its boss stays printed on the floor.
    float F0ShieldBash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.5f,.52f,.57f),cobalt=Rgb(.1f,.26f,.74f),brass=Rgb(.8f,.62f,.24f),leather=Rgb(.3f,.2f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),slam=hit-born;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(F0Body(m)*1.1f,1.7f,2.4f),mid=tall*.56f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            const float x=-.62f,arm=1.5f;
            s.Floor("Stain",new(0,0,.05f),2.8f,Rgb(.03f,.03f,.05f),Surface.Veil,.65f).Blend=Blend.Alpha;
            // The strap's hinge stands to the side. The shield rides it round to the target's front.
            var swing=s.Hub("Swing",new(x,arm,mid));
            swing.Hinge=SZ;
            swing.Turn.AddRange([(0,-86),(slam-.2f,-86),(slam,0),(slam+.14f,-30),(slam+.5f,-24)]);
            swing.GrowFrom=.3f;swing.Duration=.16f;
            Piece S(Piece p){On(p,swing);p.FadeIn=.08f;return p;}
            // A faceted blade turned point down is a kite: broad at the top, ridged down the middle.
            S(s.Add("Board",Shape.FacetedBlade,new(x,0,mid),1.3f,tall,steel,Surface.Runestone,new(0,180,90)));
            S(s.Limb("Pale",new(x,0,mid-.36f*tall),new(x,0,mid+.47f*tall),.5f,cobalt,Surface.Plasma));
            S(s.Limb("Chief",new(x,-.6f,mid+.36f*tall),new(x,.6f,mid+.36f*tall),.32f,cobalt,Surface.Plasma));
            Vector3 top=new(x,0,mid+.5f*tall),shoulder=new(x,0,mid-.31f*tall),point=new(x,0,mid-.5f*tall);
            S(s.Limb("Rim top",top-SY*.66f,top+SY*.66f,.1f,brass,Surface.Bronze));
            for(int side=-1;side<=1;side+=2){
                S(s.Limb($"Rim side {side}",top+SY*(.66f*side),shoulder+SY*(.52f*side),.1f,brass,Surface.Bronze));
                S(s.Limb($"Rim foot {side}",shoulder+SY*(.52f*side),point,.1f,brass,Surface.Bronze));
                var stud=new Vector3(x+.14f,.42f*side,mid+.3f*tall);
                S(s.Limb($"Spike {side}",stud,stud+SX*.42f,.16f,steel,Surface.Runestone,kind:Shape.Cone));
            }
            S(s.Ovoid("Boss",new(x+.2f,0,mid+.08f*tall),SX,.56f,.34f,brass,Surface.Bronze));
            S(s.Limb("Boss spike",new(x+.3f,0,mid+.08f*tall),new(x+.85f,0,mid+.08f*tall),.22f,steel,Surface.Runestone,kind:Shape.Cone));
            S(s.Limb("Strap",new(x-.1f,arm,mid),new(x-.1f,.5f,mid),.12f,leather,Surface.Bark));
            S(s.Ovoid("Hinge pin",new(x-.1f,arm,mid),SZ,.2f,.3f,brass,Surface.Bronze));
            Brief(s.Light("Slam",new(x+.5f,0,mid),3,Colors.White.Lerp(light,.4f),Surface.Starburst,1),slam-.02f,.26f,.3f);
            var dent=s.Floor("Boss print",new(.1f,0,.07f),1.5f,Rgb(.04f,.04f,.06f),Surface.Corona,.85f);
            dent.Blend=Blend.Alpha;dent.StartAt=slam;dent.FadeIn=.05f;
            Brief(s.Floor("Print glint",new(.1f,0,.09f),1.6f,brass,Surface.Corona,.7f),slam,.5f,.6f);
            Brief(s.Floor("Shock",new(0,0,.11f),3.4f,main,Surface.Wave,.9f),slam,.45f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.6f;
                var dust=s.Light($"Dust {i}",new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.4f),1.6f,Rgb(.5f,.47f,.44f),Surface.Smoke,.45f);
                Brief(dust,slam+.03f*i,.6f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i>0;
            }
            s.Lasts(slam+.6f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*1.1f,0,.35f,4);
            Scatter(fx,c.Pal,Up*1.1f,0,.6f,20);
        }
        return hit;
    }

    // ── Human Warrior · Challenge · black gauntlet (Dark) ────────────────────
    // A giant gauntlet of black iron drops knuckle-first between the lines. Its
    // index finger uncurls joint by joint to point at the enemy and a toothed
    // target ring burns in under each of them.
    float F0Challenge(Casting c)
    {
        c.Tone=null;
        Color iron=Rgb(.1f,.09f,.13f),edge=Rgb(.22f,.2f,.3f),wine=Rgb(.62f,.07f,.18f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.97f),point=hit-born;
        c.Beats(formed:born+.4f,act:hit-.42f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+(c.Centre-c.Source)*.5f,1.4f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(dir),c.Who.Enemy?1.1f:1.3f);
        const float land=.24f;
        var stain=s.Floor("Stain",new(0,0,.05f),3.4f,Rgb(.02f,.01f,.03f),Surface.Veil,.8f);
        stain.Blend=Blend.Alpha;stain.StartAt=land-.04f;
        Brief(s.Floor("Cracks",new(.2f,0,.08f),3.2f,wine,Surface.Fracture,.9f),land,point+.6f-land);
        Brief(s.Floor("Thud",new(.2f,0,.1f),4,wine,Surface.Wave,.9f),land,.5f,.2f);
        var drop=s.Hub("Drop",default);
        drop.Path.AddRange([SZ*7,Vector3.Zero,-SZ*.12f,Vector3.Zero]);
        drop.PathAt.AddRange([0,land,land+.05f,land+.14f]);
        Piece D(Piece p)=>On(p,drop);
        D(s.Ovoid("Palm",new(-.05f,0,.62f),new(.9f,0,-.75f),.9f,1.3f,iron,Surface.Runestone));
        D(s.Limb("Vambrace",new(-.5f,0,1),new(-1.15f,0,1.95f),.62f,iron,Surface.Runestone));
        D(s.Limb("Cuff",new(-1.45f,0,2.4f),new(-.8f,0,1.4f),1,edge,Surface.Runestone,kind:Shape.Cone));
        var band=D(s.Add("Cuff band",Shape.Torus,new(-1.4f,0,2.32f),1.02f,1.02f,wine,Surface.Plasma,Aim(new Vector3(-.55f,0,.83f))));
        band.Thickness=.08f;band.Segments=20;
        for(int j=0;j<2;j++)
            D(s.Ovoid($"Lame {j}",new(-.18f-.3f*j,0,.94f+.27f*j),SY,.34f,.92f,edge,Surface.Runestone));
        D(s.Limb("Thumb",new(.02f,-.5f,.55f),new(.4f,-.56f,.24f),.24f,iron,Surface.Runestone));
        for(int k=0;k<4;k++){
            float y=-.33f+.22f*k;
            D(s.Ovoid($"Knuckle {k}",new(.42f,y,.34f),SY,.3f,.24f,edge,Surface.Runestone));
            if(k==3)continue;
            // Three fingers stay curled under the hand. Fel fire shows in the seams between the knuckles.
            D(s.Limb($"Curled {k}",new(.42f,y,.3f),new(.2f,y,.08f),.22f,iron,Surface.Runestone));
            var ember=D(s.Light($"Seam ember {k}",new(.5f,y+.11f,.4f),.42f,fel,Surface.Spark,.9f));
            ember.StartAt=land;ember.FlashEvery=.31f+.05f*k;ember.FlashOn=.22f;
        }
        // The index finger: three joints that open in turn, knuckle first.
        float[] curl=[104,96,74],reach=[.44f,.36f,.3f];
        var knuckle=new Vector3(.42f,.33f,.36f);
        Piece joint=drop;
        float along=0;
        for(int j=0;j<3;j++){
            var at=knuckle+SX*along;
            var hub=On(s.Hub($"Index {j}",at),joint);
            hub.Hinge=SY;
            float open=point-.42f+.1f*j;
            hub.Turn.AddRange([(0,curl[j]),(open,curl[j]),(open+.13f,j==0?-12:0)]);
            On(s.Limb($"Phalanx {j}",at,at+SX*reach[j],.22f-.02f*j,iron,Surface.Runestone),hub);
            On(s.Ovoid($"Joint {j}",at,SY,.26f-.02f*j,.24f,edge,Surface.Runestone),hub);
            along+=reach[j];joint=hub;
        }
        On(s.Limb("Fingertip",knuckle+SX*along,knuckle+SX*(along+.26f),.16f,edge,Surface.Runestone,kind:Shape.Cone),joint);
        var spark=On(s.Light("Dare spark",knuckle+SX*(along+.3f),.7f,fel,Surface.Spark,1),joint);
        spark.StartAt=point-.05f;
        Brief(s.Streak("Dare",knuckle+SX*(along+.3f)+SZ*.08f,knuckle+SX*(along+3.4f)+SZ*.2f,.5f,wine,.85f),point-.06f,.45f,.4f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.5f;
            var dust=s.Light($"Dust {i}",new(.2f+1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.4f),2,Rgb(.2f,.16f,.22f),Surface.Smoke,.5f);
            dust.Blend=Blend.Alpha;Brief(dust,land+.03f*i,.8f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i%2==1;
        }
        s.Lasts(point+.75f);
        Quake(c,born+land,.08f,.25f);
        foreach(int m in c.Marks){
            var t=c.Stage(hit-.08f,Places[m]);
            var mark=t.Floor("Target",new(0,0,.08f),3,wine,Surface.Sundial,.95f);
            mark.FadeIn=.1f;mark.SpinDegreesPerSecond=50;mark.GrowFrom=1.5f;mark.Duration=.2f;
            t.Floor("Scorch",new(0,0,.05f),2.8f,Rgb(.03f,.01f,.03f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(t.Floor("Burn",new(0,0,.1f),3.4f,fel,Surface.Corona,.8f),.06f,.5f,.4f);
            Brief(t.Light("Flare",new(0,0,1),2.2f,wine.Lerp(Colors.White,.3f),Surface.Starburst,.9f),.06f,.28f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+m;
                var ember=t.Light($"Ember {i}",new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.2f),.4f,fel,Surface.Spark,.95f);
                Brief(ember,.1f+.08f*i,.7f);ember.Travel=SZ*(1+.2f*i);ember.Lavish=i>0;
            }
            t.Lasts(.95f);
        }
        var fx=Sparks(c,seat,born+land);
        Scatter(fx,c.Pal,Up*.2f,0,.7f,24,true);
        return hit-.35f;
    }

    // ── Human Warrior · Kingslayer · king's sword (Wind) ─────────────────────
    // A crown hangs over the target. A long royal sword drops point-first through
    // it, drives the crown down onto the target and stands quivering in the turf
    // while the crown falls away in two halves.
    float F0Kingslayer(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.5f,.6f,.76f),jade=Rgb(.18f,.7f,.46f),gold=Rgb(.86f,.74f,.32f),leaf=Rgb(.36f,.72f,.2f),turf=Rgb(.3f,.22f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),fall=hit-born;
        foreach(int m in c.Marks){
            // The crown is as wide as the target and the sword is taller than a unit.
            float body=F0Body(m),ring=Math.Clamp(body*.42f,.72f,.95f);
            // An enemy has about three units of sky over its feet, so its crown hangs just over its plate and the
            // sword waits with its point at the crown. The party has room for both to hang higher.
            // Over an enemy a crown above the head is behind the name plate, where it could not be seen. It hangs at
            // head height and a step toward the camera instead, which puts it in front of the unit and under the plate.
            float hang=c.Who.Enemy?body+.7f:Math.Min(body+.05f,1.9f),gap=c.Who.Enemy?.3f:.05f,front=c.Who.Enemy?0:.75f;
            float length=2.9f,blade=length*.74f;
            float yaw=Heading(c.Line),ahead=MathF.Cos(yaw),across=-MathF.Sin(yaw);
            var s=c.Stage(born,Places[m],yaw);
            // Half a unit to screen right and a little downstage, in stage axes. The sword lands there, clear of
            // the target's body and of the caster, and the crown hangs partway toward it so the point passes inside.
            var beside=new Vector3(.5f*ahead+.3f*across,.5f*across-.3f*ahead,0);
            s.Floor("Shadow",new(0,0,.05f),2.8f,Rgb(.02f,.04f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var omen=s.Floor("Omen",new(0,0,.08f),2.6f,leaf,Surface.Corona,.7f);
            omen.FadeIn=.2f;omen.SpinDegreesPerSecond=30;
            Vector3 up=beside*.4f+new Vector3(across,-ahead,0)*front+SZ*hang,worn=new(0,0,body*.8f);
            for(int side=-1;side<=1;side+=2){
                var half=s.Hub($"Crown half {side}",up);
                half.Path.AddRange([up,up,worn,worn+new Vector3(0,side*.6f,-.25f),new Vector3(.2f*side,side*1.45f,.2f)]);
                half.PathAt.AddRange([0,fall-.07f,fall,fall+.16f,fall+.42f]);
                half.Hinge=SX;half.Turn.AddRange([(0,0),(fall+.02f,0),(fall+.42f,-side*78)]);
                half.GrowFrom=.2f;half.Duration=.22f;
                Piece H(Piece p)=>On(p,half);
                Vector3 P(float phi,float z,float r=1)=>up+new Vector3(r*ring*MathF.Cos(phi),side*r*ring*MathF.Sin(phi),z);
                for(int j=0;j<4;j++){
                    float a=MathF.PI*j/4,b=MathF.PI*(j+1)/4;
                    H(s.Limb($"Band {side}/{j}",P(a,0),P(b,0),.26f,gold,Surface.Bronze)).StartAt=.03f*j;
                    if(j==0)continue;
                    var foot=P(a,.08f);
                    H(s.Limb($"Fleuron {side}/{j}",foot,foot+SZ*.44f,.26f,gold,Surface.Bronze,kind:Shape.Cone)).StartAt=.03f*j+.06f;
                    H(s.Ovoid($"Jade {side}/{j}",P(a,0,1.16f),SZ,.26f,.26f,jade,Surface.Plasma)).Lavish=j==2;
                }
            }
            Brief(s.Light("Crown light",up+SZ*.2f,2.4f,gold,Surface.Corona,.6f),.05f,fall-.05f,.5f);
            // The sword is built standing in the turf on a carrier at its point, so it can quiver there and the
            // frame fit measures it where it stands. The carrier is lifted from that place for the wait and the drop.
            const float drawn=.2f;
            var stuck=beside-SZ*.35f;
            float stand=fall-drawn,plunge=Math.Max(stand-.22f,stand*.4f),arrive=Math.Min(.2f,plunge*.8f),lift=hang+gap+.35f;
            // It leans a little toward screen right, so its hilt clears the target's name plate, and its flat faces the view.
            const float lean=-14;
            float flat=MathF.Atan2(across,ahead);
            var sword=s.Hub("Sword",stuck);
            sword.StartAt=drawn;
            sword.Hinge=new Vector3(across,-ahead,0);
            sword.Turn.AddRange([(0,lean),(stand,lean),(stand+.05f,lean+7),(stand+.11f,lean-5),(stand+.17f,lean+3),(stand+.24f,lean)]);
            sword.Animate=(p,t)=>{
                float raised=t<arrive?lift+2.5f*(1-t/Math.Max(.01f,arrive)):t<plunge?lift:t<stand?lift*(stand-t)/Math.Max(.01f,stand-plunge):0;
                p.Node.Position+=SZ*raised;
                p.Node.Basis=p.Node.Basis*new Basis(SZ,flat);
            };
            Piece K(Piece p){On(p,sword);p.FadeIn=.1f;return p;}
            K(s.Add("Blade",Shape.FacetedBlade,stuck+SZ*(blade*.5f),.62f,blade,steel,Surface.Runestone,new(180,0,0)));
            K(s.Limb("Jade inlay",stuck+SZ*(blade*.3f),stuck+SZ*(blade*.96f),.22f,jade,Surface.Plasma));
            K(s.Add("Guard",Shape.BevelBlock,stuck+SZ*(blade+.06f),1.35f,.24f,gold,Surface.Bronze));
            for(int side=-1;side<=1;side+=2){
                K(s.Ovoid($"Quillon {side}",stuck+new Vector3(.7f*side,0,blade+.06f),SZ,.28f,.34f,jade,Surface.Plasma));
                var tie=stuck+SZ*(length-.1f);
                K(s.Limb($"Tassel {side}",tie,tie+new Vector3(.22f*side,.1f,-.5f),.12f,leaf,Surface.Bark));
                K(s.Ovoid($"Tuft {side}",tie+new Vector3(.24f*side,.1f,-.56f),SZ,.2f,.32f,leaf,Surface.Plasma));
            }
            K(s.Limb("Grip",stuck+SZ*(blade+.12f),stuck+SZ*(length-.14f),.18f,leaf*.6f,Surface.Bark));
            K(s.Ovoid("Pommel",stuck+SZ*(length-.05f),SZ,.36f,.36f,gold,Surface.Bronze));
            var trail=K(s.Streak("Plunge",stuck+SZ*(length+2.6f),stuck+SZ*(length*.6f),1.3f,gold,.6f));
            trail.StartAt=fall-.24f;trail.EndAtDuration=true;trail.Duration=.4f;trail.FadeOut=.15f;
            Brief(s.Light("Deathblow",worn,3.6f,Colors.White.Lerp(light,.5f),Surface.Starburst,1),fall-.02f,.3f,.3f);
            Brief(s.Floor("Split turf",new(0,0,.09f),3.4f,main,Surface.Fracture,.95f),fall,.9f);
            Brief(s.Floor("Ring",new(0,0,.12f),4.4f,light,Surface.Wave,.9f),fall,.5f,.15f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f;
                var clod=s.Add($"Clod {i}",Shape.Cone,default,.2f,.34f,i%2==0?turf:leaf*.7f,Surface.Bark,new(i*40,30,i*70));
                clod.Segments=6;
                Arc(clod,new(.1f,0,.1f),new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.08f),.9f+.2f*(i%3),8);
                Brief(clod,fall+.01f*i,.5f);clod.SwingDegrees=280;clod.Lavish=i>2;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.9f;
                var frond=s.Add($"Leaf {i}",Shape.Rect,default,.3f,.5f,leaf,Surface.Leaf,new(20,0,i*80));
                Arc(frond,new(0,0,.6f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.3f),1.3f,8);
                Brief(frond,fall+.03f*i,.7f);frond.SwingDegrees=200;frond.Lavish=i%2==1;
            }
            s.Lasts(fall+.85f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*1.2f,0,.45f,5);
            Scatter(fx,c.Pal,Up*.4f,0,.8f,30,true);
        }
        return hit;
    }

    // ── Human Warrior · Last Rampart · crenellated rampart (Light) ───────────
    // A low course of white battlement shows along the enemy line, then the whole
    // wall heaves up and throws the line back. Three tower shields leave its face,
    // turn in the air and plant in front of the party.
    float F0LastRampart(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.58f,.57f,.54f),shade=Rgb(.45f,.47f,.52f),gold=Rgb(.95f,.76f,.28f),sky=Rgb(.56f,.78f,.98f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),heave=hit-born;
        c.Beats(formed:born+.5f,act:hit-.14f,settle:hit+.1f,end:hit+1.25f);
        var dir=K9Dir(c);
        // The wall follows the widest spread of the line, a step toward the party, and faces the party.
        var along=c.Marks.SelectMany(p=>c.Marks.Select(q=>Places[q]-Places[p])).MaxBy(v=>v.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f)along=dir.Cross(Vector3.Up);
        along=along.Normalized();
        if(Vector3.Up.Cross(along).Dot(dir)>0)along=-along;
        var left=Vector3.Up.Cross(along);
        float size=Math.Clamp(c.Spread/3.1f,1,1.4f);
        var centre=c.Centre+left*.95f;
        var s=c.Stage(born,centre,Heading(along),size);
        Ground(s,Vector3.Zero,6.8f,main,light,false,heave+1.2f);
        const float low=1.45f,tall=2.1f;
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3,-SZ*low,-SZ*low,Vector3.Zero,Vector3.Zero,-SZ*3.1f]);
        rise.PathAt.AddRange([.05f,.4f,heave-.14f,heave,heave+.72f,heave+1.08f]);
        Piece R(Piece p)=>On(p,rise);
        for(int row=0;row<3;row++)
            for(int i=0;i<5;i++){
                float x=(i-2)*1.28f+(row%2==0?0:.32f);
                R(s.Add($"Ashlar {row}/{i}",Shape.BevelBlock,new(x,0,.35f+.7f*row),1.24f,.68f,(i+row)%2==0?marble:shade,Surface.Masonry));
            }
        for(int i=0;i<5;i++){
            float x=(i-2)*1.28f;
            R(s.Add($"Merlon {i}",Shape.BevelBlock,new(x,0,tall+.3f),.7f,.6f,marble,Surface.Masonry));
            R(s.Limb($"Coping {i}",new(x-.36f,0,tall+.62f),new(x+.36f,0,tall+.62f),.12f,gold,Surface.Bronze)).Lavish=i%2==1;
        }
        R(s.Limb("String course",new(-3.2f,.36f,tall),new(3.2f,.36f,tall),.1f,gold,Surface.Bronze));
        for(int side=-1;side<=1;side+=2){
            var foot=new Vector3(3.05f*side,0,tall+.6f);
            R(s.Limb($"Staff {side}",foot,foot+SZ*1.1f,.07f,gold,Surface.Bronze));
            R(s.Add($"Pennant {side}",Shape.Rect,foot+new Vector3(.42f,0,.9f),.8f,.34f,sky,Surface.Plain));
        }
        // The heave: the enemy stands on the far side, at -Y.
        for(int i=-1;i<=1;i++)
            Brief(s.Light($"Heave {i}",new(i*2.1f,-.5f,1.2f),4.2f,Colors.White.Lerp(light,.5f),Surface.Starburst,1),heave-.03f+.02f*(i+1),.32f,.3f);
        Brief(s.Floor("Shock",new(0,-.6f,.14f),9,light,Surface.Wave,.9f),heave,.6f,.12f);
        for(int i=0;i<4;i++){
            var dust=s.Light($"Dust {i}",new(-2.4f+1.6f*i,-.7f,.5f),2.4f,Rgb(.56f,.54f,.5f),Surface.Smoke,.45f);
            Brief(dust,heave+.03f*i,.8f,.5f);dust.Travel=SZ*.9f;dust.Lavish=i%2==1;
        }
        s.Lasts(heave+1.2f);
        foreach(int m in c.Marks){
            var blow=c.Stage(hit,Places[m],Heading(dir));
            Brief(blow.Light("Thrown",new(0,0,1),2.6f,light,Surface.Starburst,.95f),0,.28f,.3f);
            Brief(blow.Floor("Ring",new(0,0,.12f),3.2f,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+m;
                var chip=blow.Add($"Chip {i}",Shape.BevelBlock,default,.24f,.2f,marble,Surface.Masonry,new(i*50,20,i*80));
                Arc(chip,new(-.4f,0,.5f),new(.6f+.7f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),1,8);
                Brief(chip,.02f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>0;
            }
            blow.Lasts(.6f);
        }
        // The shields cross the field, so they ride a stage of their own in world axes.
        var flight=c.Stage(born,Vector3.Zero);
        var wl=W(left);
        float face=Mathf.RadToDeg(MathF.Atan2(wl.Y,wl.X)),k=size*.9f;
        var cross=dir.Cross(Vector3.Up);
        for(int i=-1;i<=1;i++){
            var hung=centre+(along*(i*1.92f)+left*.42f)*size;
            var a=W(hung+Vector3.Up*((tall-.75f-low)*size));
            var b=W(hung+Vector3.Up*((tall-.75f)*size));
            var post=K9Open(c.Source+dir*1.7f+cross*(i*1.5f),.8f,dir);
            Vector3 ground=W(post),d=ground+SZ*(.88f*k);
            var hub=flight.Hub($"Tower shield {i}",a);
            hub.Facing=Facing.Custom;hub.Euler=new(0,0,face);hub.Scale=k;
            hub.Path.AddRange([a-SZ*(1.55f*size),a,a,b,b,b.Lerp(d,.5f)+SZ*2.2f,d]);
            hub.PathAt.AddRange([.05f,.4f,heave-.14f,heave,heave+.2f,heave+.42f,heave+.62f]);
            hub.Hinge=SZ;hub.Turn.AddRange([(0,0),(heave+.2f,0),(heave+.6f,180)]);
            Piece T(Piece p)=>On(p,hub);
            for(int half=-1;half<=1;half+=2){
                T(flight.Add($"Slab {i}/{half}",Shape.BevelBlock,a+SZ*(.43f*half),.16f,.86f,marble,Surface.Masonry));
                T(flight.Limb($"Rim {i}/{half}",a+new Vector3(.02f,.45f*half,-.86f),a+new Vector3(.02f,.45f*half,.86f),.1f,gold,Surface.Bronze));
                T(flight.Limb($"Rim end {i}/{half}",a+new Vector3(.02f,-.45f,.86f*half),a+new Vector3(.02f,.45f,.86f*half),.1f,gold,Surface.Bronze));
            }
            T(flight.Limb($"Stripe {i}",a+new Vector3(.1f,0,-.7f),a+new Vector3(.1f,0,.7f),.14f,sky,Surface.Plasma));
            T(flight.Ovoid($"Boss {i}",a+SX*.12f,SX,.36f,.22f,gold,Surface.Bronze));
            Brief(flight.Floor($"Planted {i}",ground+SZ*.09f,2.6f,gold,Surface.Corona,.8f),heave+.62f,.55f,.4f);
            Brief(flight.Light($"Ward {i}",d,2.4f,sky.Lerp(Colors.White,.4f),Surface.Starburst,.8f),heave+.6f,.3f,.3f);
        }
        flight.Lasts(heave+1.2f);
        Quake(c,born+.06f,.06f,.3f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        return hit-.3f;
    }

    // ── Human Wizard · Snowflake Seal · crystal snowflake ────────────────────
    // A six-armed crystal snowflake assembles arm by arm flat above the enemy,
    // turns and drops. Its arm tips pin the floor among them.
    float F1SnowflakeSeal(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ice=Rgb(.56f,.5f,.92f),silver=Rgb(.56f,.6f,.68f),gold=Rgb(.9f,.78f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),drop=hit-born;
        c.Beats(formed:born+.5f,act:hit-.16f,settle:hit+.1f,end:hit+1);
        float size=Math.Clamp(c.Spread/2.6f,1,1.45f),high=(c.Who.Enemy?2.5f:3.1f)/size;
        var s=c.Stage(born,c.Centre,Heading(K9Dir(c)),size);
        var up=new Vector3(0,0,high);
        var shadow=s.Floor("Shadow",new(0,0,.05f),5.4f,Rgb(.02f,.02f,.06f),Surface.Veil,.55f);
        shadow.Blend=Blend.Alpha;shadow.FadeIn=.3f;
        // The flake is built in its carrier's upright plane and the carrier lies it flat.
        var flake=s.Hub("Snowflake",up);
        flake.Facing=Facing.Custom;flake.Euler=new(90,0,0);
        flake.Path.AddRange([up,up,new Vector3(0,0,.22f)]);
        flake.PathAt.AddRange([0,drop-.13f,drop]);
        flake.Hinge=SZ;flake.Turn.AddRange([(0,0),(.42f,0),(drop-.13f,120)]);
        Piece F(Piece p)=>On(p,flake);
        var core=F(s.Add("Hub",Shape.Cylinder,up,.7f,.16f,gold,Surface.Bronze,new(90,0,0)));
        core.Segments=6;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6,start=.05f+.06f*i;
            var d=new Vector3(MathF.Cos(a),0,MathF.Sin(a));
            Sprout(F(s.Add($"Arm {i}",Shape.FacetedBlade,up+d*1.45f,.4f,2.5f,ice,Surface.Runestone,Aim(d))),start,.2f,.2f);
            for(int side=-1;side<=1;side+=2){
                var root=up+d*1.5f;
                var branch=new Vector3(MathF.Cos(a+side*1.05f),0,MathF.Sin(a+side*1.05f));
                Sprout(F(s.Limb($"Barb {i}/{side}",root,root+branch*.8f,.18f,silver,Surface.Runestone,kind:Shape.Cone)),start+.08f,.16f,.2f);
            }
            var tip=F(s.Light($"Tip {i}",up+d*2.75f,.7f,gold,Surface.Spark,.95f));
            tip.StartAt=start+.14f;
        }
        var glow=F(s.Light("Frostlight",up,3.4f,light,Surface.Corona,.6f));
        glow.FadeIn=.3f;
        Brief(s.Streak("Fall",new(0,0,high+1.5f),new(0,0,.6f),2.2f,main,.7f),drop-.12f,.3f,.5f);
        Brief(s.Light("Seal",new(0,0,.6f),6,Colors.White.Lerp(light,.4f),Surface.Starburst,1),drop-.02f,.32f,.3f);
        Brief(s.Floor("Rime",new(0,0,.08f),6.2f,light,Surface.Fracture,.9f),drop,.85f);
        Brief(s.Floor("Frost ring",new(0,0,.11f),7.4f,main,Surface.Wave,.9f),drop,.5f,.15f);
        s.Lasts(drop+.85f);
        foreach(int m in c.Marks){
            var pin=c.Stage(hit,Places[m]);
            Brief(pin.Light("Bite",new(0,0,1),2.2f,light,Surface.Starburst,.9f),0,.28f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+m;
                var foot=new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),0);
                var shard=pin.Limb($"Pin {i}",foot,foot+new Vector3(.15f*MathF.Cos(a),.15f*MathF.Sin(a),.8f+.15f*i),.26f,i==1?silver:ice,Surface.Runestone,kind:Shape.Cone);
                shard.Segments=6;shard.Path.AddRange([foot-SZ*1.1f,foot]);shard.PathAt.AddRange([.01f*i,.09f+.01f*i]);
                shard.Duration=.7f;shard.EndAtDuration=true;shard.FadeOut=.2f;shard.Lavish=i==2;
            }
            pin.Lasts(.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Scatter(fx,c.Pal,Up*.4f,0,.7f,26);
        return hit-.22f;
    }

    // ── Human Wizard · Spellsteal · open tome ────────────────────────────────
    // A great spellbook opens on its spine beside the target. A hand of light
    // reaches out of the pages and plucks a glowing spiral off the target. The
    // book claps shut and flies back to the wizard with it.
    float F1Spellsteal(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color indigo=Rgb(.2f,.15f,.52f),cream=Rgb(.6f,.56f,.44f),brass=Rgb(.8f,.62f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),pluck=hit-born;
        c.Beats(formed:born+.4f,act:hit-.22f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var wd=W(dir);
        float yaw=Mathf.RadToDeg(MathF.Atan2(wd.Y,wd.X));
        var s=c.Stage(born,Vector3.Zero);
        var home=W(c.Source)+SZ*1.3f;
        float shut=pluck+.2f,leave=pluck+.3f,gone=pluck+.62f;
        foreach(int m in c.Marks){
            var floor=W(K9Open(Places[m]-dir*1.3f,.8f,-dir));
            var at=floor+SZ*.95f;
            var chest=W(Places[m])+SZ*(F0Body(m)*.6f);
            var circle=s.Floor($"Chalk circle {m}",floor+SZ*.07f,2.4f,cream,Surface.Sundial,.8f);
            Brief(circle,0,leave+.1f,.4f);circle.FadeIn=.15f;circle.SpinDegreesPerSecond=-40;
            var book=s.Hub($"Tome {m}",at);
            book.Facing=Facing.Custom;book.Euler=new(0,0,yaw);
            book.Path.AddRange([at-SZ*.5f,at,at,home]);
            book.PathAt.AddRange([0,.2f,leave,gone]);
            book.Sizes.AddRange([(0,.3f),(.2f,1),(leave,1),(gone,.3f)]);
            Piece B(Piece p)=>On(p,book);
            B(s.Limb($"Spine {m}",at-SY*.6f,at+SY*.6f,.18f,indigo,Surface.Plasma));
            for(int end=-1;end<=1;end+=2)
                B(s.Ovoid($"Spine cap {m}/{end}",at+SY*(.62f*end),SY,.24f,.14f,brass,Surface.Bronze));
            for(int side=-1;side<=1;side+=2)
                for(int leaf=0;leaf<4;leaf++){
                    // The outer card is the cover. The pages inside open less far.
                    float w=leaf==0?1.24f:1.1f-.03f*leaf,h=leaf==0?.9f:.8f,open=side*(60-12*leaf);
                    var card=B(s.Add($"Leaf {m}/{side}/{leaf}",Shape.Rect,at+SX*(.02f*side*(4-leaf)),w,h,leaf==0?indigo:cream,Surface.Folio,new(0,0,90)));
                    card.Offset=new(0,0,h*.5f);
                    card.Hinge=SY;
                    card.Turn.AddRange([(0,0),(.2f,0),(.38f,open),(shut-.02f,open),(shut+.06f,0)]);
                    card.Lavish=leaf==3;
                }
            var clasp=B(s.Ovoid($"Clasp {m}",at+SZ*.86f,SY,.16f,.3f,brass,Surface.Bronze));
            clasp.StartAt=shut+.04f;
            // The hand rises from the pages, reaches the target and comes back closed on the spiral.
            const float woken=.36f;
            var mouth=at+SZ*.7f;
            var reach=chest-mouth;
            var grasp=chest-reach.Normalized()*.35f;
            var hand=s.Hub($"Hand {m}",mouth);
            hand.Facing=Facing.Custom;
            hand.Euler=new(0,-Mathf.RadToDeg(MathF.Asin(reach.Z/reach.Length())),Mathf.RadToDeg(MathF.Atan2(reach.Y,reach.X)));
            hand.StartAt=woken;
            hand.Path.AddRange([mouth-SZ*.5f,mouth+SZ*.3f,grasp,grasp,mouth]);
            hand.PathAt.AddRange([0,.14f,pluck-woken-.08f,pluck-woken,shut-woken]);
            Piece G(Piece p){On(p,hand);p.EndAtDuration=true;p.Duration=shut-woken;p.FadeOut=.08f;p.FadeIn=.1f;return p;}
            G(s.Ovoid($"Palm {m}",mouth,SX,.46f,.5f,light,Surface.Plasma,.7f));
            for(int f=0;f<4;f++){
                var root=mouth+new Vector3(.18f,.16f-.11f*f,.04f);
                G(s.Limb($"Finger {m}/{f}",root,root+new Vector3(.44f,.1f-.07f*f,-.05f),.12f,light,Surface.Plasma,.75f));
            }
            G(s.Limb($"Thumb {m}",mouth+new Vector3(.05f,.2f,-.06f),mouth+new Vector3(.36f,.3f,-.2f),.13f,light,Surface.Plasma,.75f));
            G(s.Streak($"Sleeve {m}",mouth-SX*1.3f,mouth-SX*.1f,.5f,main,.7f));
            const float seen=.2f;
            var spiral=s.Light($"Spiral {m}",chest,1.3f,light,Surface.Accretion,.95f);
            spiral.Path.AddRange([chest,chest,mouth,mouth,home]);
            spiral.PathAt.AddRange([0,pluck-seen,shut-seen,leave-seen,gone-seen]);
            spiral.StartAt=seen;spiral.FadeIn=.25f;spiral.SpinDegreesPerSecond=320;
            spiral.EndAtDuration=true;spiral.Duration=gone-seen;spiral.FadeOut=.1f;
            Brief(s.Light($"Plucked {m}",chest,2.4f,light,Surface.Starburst,.95f),pluck-.02f,.28f,.3f);
            Brief(s.Floor($"Ring {m}",W(Places[m])+SZ*.1f,3,main,Surface.Wave,.85f),pluck,.45f,.15f);
            Brief(s.Light($"Clap {m}",at+SZ*.4f,1.8f,Colors.White.Lerp(light,.5f),Surface.Starburst,.9f),shut+.02f,.2f,.3f);
            Brief(s.Light($"Taken {m}",home,2.2f,light,Surface.Corona,.9f),gone-.06f,.4f,.4f);
        }
        s.Lasts(pluck+1);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,3);
        return hit-.25f;
    }

    // ── Human Wizard · Arcane Missiles · crystal missiles (Wind) ─────────────
    // Long faceted crystals form over the staff, cock back and fire in a fan, one
    // into each foe. A second set forms and fires for the second hit.
    float F1ArcaneMissiles(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color jade=Rgb(.18f,.7f,.48f),straw=Rgb(.88f,.76f,.34f),leaf=Rgb(.4f,.82f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.75f),first=hit-born;
        c.Beats(formed:born+.3f,act:hit-.2f,settle:hit+.1f,end:hit+1.05f);
        var s=c.Stage(born,Vector3.Zero);
        var wd=W(K9Dir(c));
        var across=new Vector3(-wd.Y,wd.X,0);
        var staff=W(c.Source)+SZ*(F0Body(c.Who.Id)+.8f)+wd*.3f;
        var charge=s.Light("Charge",staff,2.6f,leaf,Surface.Corona,.6f);
        Brief(charge,0,first+.2f,.4f);charge.FadeIn=.2f;
        int n=c.Marks.Length;
        const float flight=.16f;
        for(int volley=0;volley<2;volley++){
            float land=first+.24f*volley;
            for(int k=0;k<n;k++){
                int m=c.Marks[k];
                float start=volley==0?.04f*k:first-.14f+.02f*k,fire=land-flight-start,rank=k-(n-1)*.5f;
                var form=staff+across*(rank*.6f)+SZ*(.25f-.12f*Math.Abs(rank));
                var foot=W(Places[m]);
                var chest=foot+SZ*(F0Body(m)*.55f);
                var d=chest-form;
                var hub=s.Hub($"Missile {volley}/{k}",form);
                hub.Facing=Facing.Custom;
                hub.Euler=new(0,-Mathf.RadToDeg(MathF.Asin(d.Z/d.Length())),Mathf.RadToDeg(MathF.Atan2(d.Y,d.X)));
                hub.StartAt=start;hub.GrowFrom=.15f;hub.Duration=.16f;
                hub.Path.AddRange([form,form,form-d.Normalized()*.45f,chest]);
                hub.PathAt.AddRange([0,Math.Max(.01f,fire-.1f),fire,fire+flight]);
                Piece M(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=fire+flight+.01f;p.FadeOut=0;return p;}
                M(s.Add($"Crystal {volley}/{k}",Shape.FacetedBlade,form,.32f,1.3f,jade,Surface.Runestone,Aim(SX)));
                M(s.Limb($"Tip {volley}/{k}",form+SX*.5f,form+SX*.95f,.18f,straw,Surface.Bronze,kind:Shape.Cone));
                var trail=M(s.Streak($"Trail {volley}/{k}",form-SX*2,form-SX*.4f,.42f,leaf,.85f));
                trail.StartAt=start+fire;trail.Duration=flight+.01f;
                Brief(s.Light($"Burst {volley}/{k}",chest,2.2f-.3f*volley,volley==0?light:Colors.White.Lerp(leaf,.5f),Surface.Starburst,.95f),land-.02f,.24f,.3f);
                if(volley==0)Brief(s.Floor($"Ring {k}",foot+SZ*.1f,2.8f,main,Surface.Wave,.8f),land,.4f,.2f);
                float a=k*2.4f+volley*1.6f;
                var shard=s.Add($"Shard {volley}/{k}",Shape.FacetedBlade,default,.14f,.4f,jade,Surface.Runestone,new(40,60*volley,k*50));
                Arc(shard,chest,foot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.7f,8);
                Brief(shard,land+.01f,.42f);shard.SwingDegrees=300;shard.Lavish=volley==1;
            }
        }
        s.Lasts(first+.8f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Scatter(fx,c.Pal,Up*.6f,0,.7f,24);
        Quake(c,hit+.24f,.04f,.15f);
        return hit-.18f;
    }

    // ── Human Wizard · Time Stop · astronomical clock ────────────────────────
    // A great brass clock dial rises on edge behind the enemy with two hands
    // sweeping. The hands slam together at twelve, a hoop of numerals drops over
    // each foe and the dial stops dead.
    float F1TimeStop(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.8f,.6f,.22f),enamel=Rgb(.08f,.1f,.38f),ivory=Rgb(.6f,.58f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),noon=hit-born;
        c.Beats(formed:born+.55f,act:hit-.2f,settle:hit+.1f,end:hit+1.2f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre+dir*2.4f,1.2f,dir);
        float size=c.Who.Enemy?1:1.25f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,4.2f,main,light,false,noon+1.15f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.3f,Vector3.Zero,Vector3.Zero,-SZ*4.5f]);
        rise.PathAt.AddRange([.05f,.5f,noon+.62f,noon+.98f]);
        Piece R(Piece p)=>On(p,rise);
        var axis=new Vector3(0,0,2.05f);
        var dial=R(s.Add("Dial",Shape.Cylinder,axis,3.6f,.24f,enamel,Surface.Plasma,Aim(SX)));
        dial.Segments=32;
        foreach(var (width,x) in new[]{(3.72f,-.06f),(2.5f,-.14f)}){
            var bezel=R(s.Add($"Bezel {width}",Shape.Torus,axis+SX*x,width,width,brass,Surface.Bronze,Aim(SX)));
            bezel.Thickness=.05f;bezel.Segments=32;
        }
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12;
            var numeral=R(s.Add($"Numeral {i}",Shape.BevelBlock,axis+new Vector3(-.15f,1.52f*MathF.Sin(a),1.52f*MathF.Cos(a)),.1f,i%3==0?.3f:.18f,i==0?brass:ivory,Surface.Ivory,new(-Mathf.RadToDeg(a),0,0)));
            numeral.StartAt=.3f+.02f*i;numeral.Lavish=i%3!=0&&i%2==1;
        }
        // Two hands sweep from opposite sides and meet at twelve on the hit.
        var arbor=axis-SX*.24f;
        foreach(var (name,reach,width,sweep) in new[]{("Minute",1.5f,.12f,-330f),("Hour",1.05f,.17f,300f)}){
            var hand=R(s.Hub(name,arbor));
            hand.Hinge=SX;hand.Turn.AddRange([(0,sweep),(noon-.2f,sweep*.36f),(noon,0)]);
            On(s.Limb($"{name} hand",arbor-SZ*.2f,arbor+SZ*reach,width,brass,Surface.Bronze),hand);
            On(s.Limb($"{name} point",arbor+SZ*reach,arbor+SZ*(reach+.3f),width*1.9f,ivory,Surface.Ivory,kind:Shape.Cone),hand);
        }
        R(s.Ovoid("Arbor",arbor-SX*.05f,SX,.34f,.24f,brass,Surface.Bronze));
        for(int side=-1;side<=1;side+=2){
            R(s.Add($"Foot {side}",Shape.BevelBlock,new(0,.95f*side,.14f),.7f,.28f,brass,Surface.Bronze));
            var gear=R(s.Add($"Gear {side}",Shape.Torus,new(.22f,1.25f*side,3.3f),.9f,.9f,ivory,Surface.Ivory,Aim(SX)));
            gear.Thickness=.3f;gear.Segments=10;gear.Lavish=true;
        }
        Brief(s.Light("Noon",arbor+SZ*1.5f,5,Colors.White.Lerp(light,.4f),Surface.Starburst,1),noon-.02f,.34f,.3f);
        Brief(s.Floor("Tick",new(-.6f,0,.12f),8,light,Surface.Wave,.9f),noon,.55f,.12f);
        var still=s.Floor("Stopped hour",new(-2.4f/size,0,.09f),6.4f,main,Surface.Sundial,.6f);
        still.StartAt=noon;still.FadeIn=.1f;
        s.Lasts(noon+1.15f);
        foreach(int m in c.Marks){
            float waist=F0Body(m)*.5f;
            var t=c.Stage(hit-.3f,Places[m]);
            var top=new Vector3(0,0,waist*2+1.5f);
            var hoop=t.Hub("Hoop",top);
            hoop.Path.AddRange([top,new Vector3(0,0,waist),new Vector3(0,0,waist+.08f),new Vector3(0,0,waist)]);
            hoop.PathAt.AddRange([.06f,.3f,.36f,.44f]);
            hoop.Hinge=SZ;hoop.Turn.AddRange([(0,0),(.3f,150),(.44f,150)]);
            hoop.GrowFrom=.4f;hoop.Duration=.12f;
            var band=On(t.Add("Hour ring",Shape.Torus,top,1.9f,1.9f,brass,Surface.Bronze),hoop);
            band.Thickness=.05f;band.Segments=24;
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var numeral=On(t.Add($"Hour {i}",Shape.BevelBlock,top+new Vector3(.95f*MathF.Cos(a),.95f*MathF.Sin(a),0),.14f,.24f,i==0?enamel:ivory,Surface.Ivory,new(0,0,Mathf.RadToDeg(a))),hoop);
                numeral.Lavish=i%2==1;
            }
            Brief(t.Light("Held",new(0,0,waist),2.4f,light,Surface.Starburst,.9f),.28f,.28f,.3f);
            Brief(t.Floor("Ring",new(0,0,.1f),3,main,Surface.Wave,.85f),.3f,.45f,.15f).Lavish=true;
            t.Lasts(1.2f);
        }
        Quake(c,born+.08f,.06f,.35f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.5f,0,.8f,30);
        return hit-.3f;
    }

    // ── Troll Magi · Skull Smoke · tooth rattle ──────────────────────────────
    // A giant gourd rattle strung with teeth rises over the enemy on its stick
    // and shakes three times. Each shake drops a purple pall that settles on the
    // foes and stays.
    float F2SkullSmoke(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gourd=Rgb(.78f,.55f,.2f),bone=Rgb(.6f,.58f,.5f),purple=Rgb(.56f,.2f,.78f),teak=Rgb(.3f,.18f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),last=hit-born;
        c.Beats(formed:born+.36f,act:hit-.36f,settle:hit+.1f,end:hit+1);
        var seat=K9Open(c.Centre+new Vector3(0,0,-1.5f),1.1f,new Vector3(0,0,-1));
        var lean=c.Centre-seat;lean.Y=0;
        if(lean.Length()<.4f)lean=K9Dir(c);
        float size=c.Who.Enemy?1:1.2f,far=lean.Length()/size;
        var s=c.Stage(born,seat,Heading(lean),size);
        Ground(s,Vector3.Zero,2.4f,main,light,false,last+.95f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.2f,Vector3.Zero,Vector3.Zero,-SZ*4.4f]);
        rise.PathAt.AddRange([.04f,.32f,last+.5f,last+.82f]);
        // The stick leans over the enemy and rocks from its foot for each shake.
        var shake=On(s.Hub("Shake",default),rise);
        shake.Hinge=SY;
        shake.Turn.AddRange([(0,14),(last-.36f,14),(last-.3f,40),(last-.23f,12),(last-.15f,40),(last-.08f,12),(last,42),(last+.1f,14)]);
        Piece K(Piece p)=>On(p,shake);
        K(s.Limb("Stick",new(0,0,-.4f),new(0,0,2.3f),.17f,teak,Surface.Bark));
        for(int i=0;i<3;i++){
            var wrap=K(s.Add($"Binding {i}",Shape.Torus,new(0,0,1.3f+.3f*i),.26f,.26f,bone,Surface.Ivory));
            wrap.Thickness=.3f;wrap.Segments=10;wrap.Lavish=i==1;
        }
        K(s.Limb("Neck",new(0,0,2.95f),new(0,0,2.15f),.6f,gourd,Surface.Ivory,kind:Shape.Cone));
        K(s.Ovoid("Gourd",new(0,0,3.05f),SZ,1.35f,1.5f,gourd,Surface.Ivory));
        var paint=K(s.Add("Painted band",Shape.Torus,new(0,0,3.3f),1.22f,1.22f,purple,Surface.Plasma));
        paint.Thickness=.09f;paint.Segments=20;
        var cord=K(s.Add("Tooth cord",Shape.Torus,new(0,0,3),1.42f,1.42f,teak,Surface.Bark));
        cord.Thickness=.05f;cord.Segments=20;
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9;
            var root=new Vector3(.71f*MathF.Cos(a),.71f*MathF.Sin(a),2.98f);
            var tooth=K(s.Limb($"Tooth {i}",root,root+new Vector3(.12f*MathF.Cos(a),.12f*MathF.Sin(a),-.42f),.15f,bone,Surface.Ivory,kind:Shape.Cone));
            tooth.StartAt=.02f*i;tooth.Lavish=i%3==2;
        }
        for(int i=0;i<3;i++){
            var plume=K(s.Add($"Plume {i}",Shape.Rect,new(0,0,3.75f),.34f,.9f,i==1?purple:gourd,Surface.Feather,new((i-1)*24,0,i*60)));
            plume.Offset=new(0,0,.4f);
        }
        var head=new Vector3(1.7f,0,2.5f);
        for(int k=0;k<3;k++){
            float at=last-.3f+.15f*k;
            Brief(s.Light($"Rattle {k}",head,2.2f,light,Surface.Corona,.7f),at-.02f,.2f,.5f);
            var pall=s.Light($"Pall {k}",head,2.6f,purple,Surface.Smoke,.6f);
            pall.Path.AddRange([head,new Vector3(far,0,1.2f)]);
            Brief(pall,at,.34f,.5f);pall.GrowTo=1.8f;
        }
        s.Lasts(last+.95f);
        foreach(int m in c.Marks){
            var t=c.Stage(hit-.3f,Places[m]);
            var gloom=t.Floor("Gloom",new(0,0,.06f),2.8f,Rgb(.07f,.02f,.1f),Surface.Veil,.7f);
            gloom.Blend=Blend.Alpha;gloom.FadeIn=.3f;
            for(int k=0;k<3;k++){
                var layer=t.Light($"Pall {k}",new(.15f*(k-1),.1f*(1-k),.5f+.45f*k),2.2f-.2f*k,k==1?purple:purple*.6f,Surface.Smoke,.5f);
                layer.Blend=Blend.Alpha;layer.StartAt=.05f+.15f*k;layer.FadeIn=.18f;layer.Travel=SZ*.25f;layer.Duration=1;
                layer.Lavish=k==2;
            }
            Brief(t.Light("Choke",new(0,0,1),2.2f,light,Surface.Starburst,.85f),.28f,.28f,.3f);
            Brief(t.Floor("Ring",new(0,0,.1f),3,main,Surface.Wave,.8f),.3f,.45f,.15f).Lavish=true;
            t.Lasts(1.25f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,3);
        return hit-.32f;
    }

    // ── Troll Magi · Mask Splitter · tusk hatchet (Wind) ─────────────────────
    // A bamboo-hafted hatchet with a tusk blade spins end over end from the
    // caster and splits the ward plate off the target's front. The halves fall
    // away and the hatchet sticks in the ground behind.
    float F2MaskSplitter(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color tusk=Rgb(.3f,.72f,.5f),straw=Rgb(.74f,.62f,.3f),leaf=Rgb(.4f,.78f,.2f),node=Rgb(.5f,.42f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.6f),split=hit-born;
        c.Beats(formed:born+.1f,act:born+.14f,settle:hit+.1f,end:hit+.95f);
        foreach(int m in c.Marks){
            float mid=F0Body(m)*.6f,far=Math.Max(2,(Places[m]-c.Source).Length());
            var s=c.Stage(born,Places[m],Heading(Places[m]-c.Source));
            s.Floor("Stain",new(0,0,.05f),2.6f,Rgb(.02f,.04f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var front=new Vector3(-.62f,0,mid);
            for(int side=-1;side<=1;side+=2){
                var at=front+SY*(.3f*side);
                var half=s.Hub($"Ward half {side}",at);
                half.Path.AddRange([at,at,at+new Vector3(-.15f,.7f*side,-.1f),new Vector3(-.5f,1.25f*side,.18f)]);
                half.PathAt.AddRange([0,split,split+.16f,split+.42f]);
                half.Hinge=SX;half.Turn.AddRange([(0,0),(split,0),(split+.42f,-84*side)]);
                half.GrowFrom=.5f;half.Duration=.12f;
                Piece H(Piece p)=>On(p,half);
                H(s.Ovoid($"Plank {side}",at,SZ,.62f,1.5f,straw,Surface.Carving));
                H(s.Limb($"Brow {side}",at+new Vector3(-.26f,-.2f*side,.38f),at+new Vector3(-.26f,.24f*side,.5f),.14f,tusk,Surface.Plasma));
                H(s.Light($"Eye {side}",at+new Vector3(-.34f,0,.2f),.5f,leaf,Surface.Spark,.95f));
                H(s.Limb($"Fang {side}",at+new Vector3(-.24f,.05f*side,-.5f),at+new Vector3(-.4f,.1f*side,-.82f),.16f,tusk,Surface.Plasma,kind:Shape.Cone));
            }
            // The hatchet tumbles forward on its way in and ends head down in the turf behind the target.
            Vector3 hand=new(-far+.7f,0,1.4f),stuck=new(1.25f,.1f,.4f);
            var axe=s.Hub("Hatchet",hand);
            Arc(axe,hand,front-SX*.2f,1.1f,8);
            for(int k=0;k<=8;k++)axe.PathAt.Add(.08f+(split-.08f)*k/8f);
            axe.Path.Add(stuck);axe.PathAt.Add(split+.14f);
            axe.Hinge=SY;axe.Turn.AddRange([(0,0),(.08f,0),(split,750),(split+.14f,870)]);
            axe.GrowFrom=.3f;axe.Duration=.08f;
            Piece A(Piece p)=>On(p,axe);
            A(s.Limb("Haft",hand-SZ*.6f,hand+SZ*.6f,.11f,straw,Surface.Bark));
            for(int i=0;i<3;i++){
                var ring=A(s.Add($"Node {i}",Shape.Torus,hand+SZ*(-.35f+.3f*i),.15f,.15f,node,Surface.Bark));
                ring.Thickness=.3f;ring.Segments=8;ring.Lavish=i==1;
            }
            A(s.Limb("Tusk blade",hand+new Vector3(-.14f,0,.42f),hand+new Vector3(.42f,0,.56f),.4f,tusk,Surface.Ivory,kind:Shape.Cone));
            A(s.Limb("Tusk hook",hand+new Vector3(.3f,0,.54f),hand+new Vector3(.62f,0,.3f),.2f,tusk,Surface.Ivory,kind:Shape.Cone));
            for(int i=0;i<2;i++){
                var lash=A(s.Add($"Lashing {i}",Shape.Torus,hand+SZ*(.36f+.12f*i),.2f,.2f,straw*.8f,Surface.Bark));
                lash.Thickness=.35f;lash.Segments=8;
                var feather=A(s.Add($"Feather {i}",Shape.Rect,hand+new Vector3(-.12f,.06f*(i*2-1),.2f),.2f,.5f,leaf,Surface.Feather,new(150+20*i,0,30*i)));
                feather.Lavish=i==1;
            }
            A(s.Light("Glint",hand+SZ*.5f,.7f,light,Surface.Spark,.8f));
            Brief(s.Light("Split",front,2.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),split-.02f,.26f,.3f);
            Brief(s.Streak("Cleave",front+SZ*1.1f-SX*.1f,front-SZ*1.1f-SX*.1f,.5f,light,.9f),split-.02f,.22f,.4f);
            Brief(s.Floor("Ring",new(0,0,.1f),3.2f,main,Surface.Wave,.85f),split,.45f,.15f);
            Brief(s.Floor("Bite",stuck with{Z=.08f},1.6f,main,Surface.Fracture,.9f),split+.14f,.6f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var chip=s.Add($"Splinter {i}",Shape.BevelBlock,default,.22f,.1f,straw,Surface.Carving,new(i*50,20,i*80));
                Arc(chip,front,front+new Vector3(-.4f+.3f*MathF.Cos(a),1.1f*MathF.Sin(a),-mid+.1f),.6f,8);
                Brief(chip,split+.01f*i,.45f);chip.SwingDegrees=320;chip.Lavish=i>1;
            }
            s.Lasts(split+.7f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*1.1f,0,.35f,4);
            Scatter(fx,c.Pal,Up,0,.6f,18);
        }
        return born+.1f;
    }

    // ── Troll Magi · Blood Rite · offering bowl ──────────────────────────────
    // A wide carved bowl on a tripod stands by the caster with a cord run out to
    // each foe. A red bead lifts from every foe and slides down its cord into the
    // bowl, which tips on its pivot and empties over the caster.
    float F2BloodRite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color teak=Rgb(.27f,.15f,.09f),crimson=Rgb(.86f,.08f,.1f),ivory=Rgb(.6f,.57f,.47f),cordage=Rgb(.5f,.4f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),rip=hit-born;
        c.Beats(formed:born+.55f,act:hit-.14f,settle:hit+.12f,end:hit+1.2f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.6f+new Vector3(0,0,-.7f),1,new Vector3(0,0,-1));
        var s=c.Stage(born,Vector3.Zero);
        var foot=W(seat);
        var toCaster=W(c.Source-seat);toCaster.Z=0;
        toCaster=toCaster.Length()>.2f?toCaster.Normalized():-W(dir);
        float full=rip+.26f,tipped=rip+.42f;
        Ground(s,foot,2.8f,main,light,false,rip+1.15f);
        var rise=s.Hub("Rise",foot);
        rise.Path.AddRange([foot-SZ*3.3f,foot,foot,foot-SZ*3.5f]);
        rise.PathAt.AddRange([.05f,.4f,rip+.8f,rip+1.12f]);
        Piece R(Piece p)=>On(p,rise);
        const float apex=1.95f;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            var toe=foot+new Vector3(.85f*MathF.Cos(a),.85f*MathF.Sin(a),0);
            R(s.Limb($"Leg {i}",toe,foot+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),apex),.16f,teak,Surface.Bark)).StartAt=.03f*i;
            R(s.Ovoid($"Toe {i}",toe,SZ,.26f,.16f,ivory,Surface.Ivory)).Lavish=true;
        }
        var lash=R(s.Add("Lashing",Shape.Torus,foot+SZ*(apex-.1f),.52f,.52f,cordage,Surface.Bark));
        lash.Thickness=.2f;lash.Segments=12;
        // The bowl rides a pivot at the apex and tips toward the caster once it is full.
        var pivot=foot+SZ*(apex+.05f);
        var tip=R(s.Hub("Tip",pivot));
        tip.Hinge=SZ.Cross(toCaster);
        tip.Turn.AddRange([(0,0),(full,0),(tipped,72),(rip+.75f,72),(rip+.9f,0)]);
        Piece T(Piece p)=>On(p,tip);
        var bowl=T(s.Add("Bowl",Shape.Cone,pivot+SZ*.42f,2,.85f,teak,Surface.Carving,new(180,0,0)));
        bowl.Segments=24;
        var rim=T(s.Add("Rim",Shape.Torus,pivot+SZ*.85f,2,2,ivory,Surface.Ivory));
        rim.Thickness=.06f;rim.Segments=28;
        var carve=T(s.Add("Carved band",Shape.Torus,pivot+SZ*.55f,1.36f,1.36f,cordage,Surface.Bark));
        carve.Thickness=.08f;carve.Segments=20;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            T(s.Ovoid($"Bead {i}",pivot+new Vector3(1.02f*MathF.Cos(a),1.02f*MathF.Sin(a),.8f),SZ,.17f,.17f,ivory,Surface.Ivory)).Lavish=i%2==1;
        }
        var pool=T(s.Add("Offering",Shape.Disc,pivot+SZ*.8f,1.8f,1.8f,crimson,Surface.Stud,new(90,0,0),.95f));
        pool.StartAt=rip+.06f;pool.Sizes.AddRange([(0,.15f),(full-rip-.06f,1)]);
        pool.EndAtDuration=true;pool.Duration=tipped-rip;pool.FadeOut=.12f;
        var glow=T(s.Light("Rite light",pivot+SZ,2.4f,crimson,Surface.Corona,.7f));
        glow.StartAt=rip+.06f;glow.FadeIn=.2f;
        var lip=pivot+SZ*.85f;
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*(F0Body(m)*.6f);
            var flat=chest-lip;flat.Z=0;
            var hook=lip+flat.Normalized()*.98f;
            // The cord runs out from the rim to the foe and drops when the bowl tips.
            var cord=s.Limb($"Cord {m}",hook,chest,.05f,cordage,Surface.Bark);
            cord.StartAt=.42f+.05f*n;cord.Sizes.AddRange([(0,.05f),(.22f,1)]);
            cord.EndAtDuration=true;cord.Duration=full+.04f-cord.StartAt;cord.FadeOut=.1f;
            var bead=s.Ovoid($"Blood bead {m}",chest,SZ,.3f,.3f,crimson,Surface.Plasma);
            var shine=s.Light($"Bead light {m}",chest,1.1f,crimson.Lerp(Colors.White,.3f),Surface.Spark,.9f);
            foreach(var piece in new[]{bead,shine}){
                piece.Path.AddRange([chest,chest+SZ*.5f,hook,lip]);
                piece.PathAt.AddRange([0,.12f,.32f+.02f*n,.36f+.02f*n]);
                piece.StartAt=rip-.1f;piece.EndAtDuration=true;piece.Duration=.4f+.02f*n;piece.FadeOut=.05f;
            }
            Brief(s.Light($"Rip {m}",chest,2.4f,crimson.Lerp(Colors.White,.2f),Surface.Starburst,.95f),rip-.02f,.28f,.3f);
            Brief(s.Floor($"Ring {m}",W(Places[m])+SZ*.1f,3,main,Surface.Wave,.85f),rip,.45f,.15f).Lavish=true;
            n++;
        }
        // The draught: beads thrown from the lip onto the caster, who lights up fed.
        var feet=W(c.Source);
        var crown=feet+SZ*(F0Body(c.Who.Id)+.1f);
        var spout=lip+toCaster*.9f-SZ*.3f;
        for(int i=0;i<6;i++){
            var gout=s.Ovoid($"Draught {i}",spout,SZ,.22f,.28f,crimson,Surface.Plasma);
            Arc(gout,spout,crown+new Vector3(.1f*(i%3-1),.1f*(i%2),0),.35f,8);
            Brief(gout,tipped-.06f+.05f*i,.26f);gout.Lavish=i%2==1;
        }
        Brief(s.Streak("Pour",spout,crown,.5f,crimson,.7f),tipped-.04f,.42f,.6f);
        Brief(s.Light("Fed",crown-SZ*.5f,3,light,Surface.Starburst,.9f),tipped+.16f,.4f,.4f);
        Brief(s.Floor("Renewed",feet+SZ*.1f,3.2f,main,Surface.Wave,.85f),tipped+.16f,.55f,.2f);
        for(int i=0;i<3;i++){
            var mote=s.Light($"Mote {i}",feet+new Vector3(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),.4f),.5f,crimson.Lerp(Colors.White,.4f),Surface.Spark,.95f);
            Brief(mote,tipped+.18f+.07f*i,.6f);mote.Travel=SZ*1.5f;mote.Lavish=i>0;
        }
        s.Lasts(rip+1.15f);
        Quake(c,born+.08f,.05f,.3f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.7f,26);
        return hit-.25f;
    }

    // ── Troll Magi · Spirit Cage · stake ring (Light) ────────────────────────
    // Sharpened pale stakes thrust up in a ring round the enemy line, leaning
    // inward. Gold cords lash tip to tip and run up to a knot that pulls tight,
    // and a wisp is drawn off each foe to the knot.
    float F2SpiritCage(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.6f,.58f,.5f),grain=Rgb(.47f,.45f,.4f),gold=Rgb(.92f,.74f,.3f),sky=Rgb(.58f,.8f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),tight=hit-born;
        c.Beats(formed:born+.5f,act:hit-.22f,settle:hit+.12f,end:hit+1.15f);
        var dir=K9Dir(c);
        var left=Vector3.Up.Cross(dir);
        float size=Math.Clamp(c.Spread/2.7f,1,1.45f),tall=c.Who.Enemy?2.3f:2.7f;
        var s=c.Stage(born,c.Centre,Heading(dir),size);
        // World points in this stage's own axes.
        Vector3 Local(Vector3 world){var d=world-c.Centre;return new Vector3(d.Dot(dir),d.Dot(left),d.Y)/size;}
        const float round=2.75f;
        const int stakes=10;
        Ground(s,Vector3.Zero,2*round+.8f,main,light,false,tight+1.1f);
        var knot=new Vector3(0,0,tall+.55f);
        var tips=new Vector3[stakes];
        for(int i=0;i<stakes;i++){
            float a=i*MathF.Tau/stakes+.16f,start=.05f+.035f*i;
            var foot=new Vector3(round*MathF.Cos(a),round*MathF.Sin(a),-.2f);
            tips[i]=new Vector3(.58f*round*MathF.Cos(a),.58f*round*MathF.Sin(a),tall);
            var stake=s.Limb($"Stake {i}",foot,tips[i],.3f,i%2==0?wood:grain,Surface.Bark,kind:Shape.Cone);
            stake.Segments=7;
            stake.Path.AddRange([foot-SZ*3.4f,foot,foot,foot-SZ*3.6f]);
            stake.PathAt.AddRange([start,start+.14f,tight+.72f,tight+1.02f]);
        }
        for(int i=0;i<stakes;i++){
            var cord=s.Limb($"Lashing {i}",tips[i],tips[(i+1)%stakes],.06f,gold,Surface.Bronze);
            cord.StartAt=.42f+.03f*i;cord.Sizes.AddRange([(0,.05f),(.14f,1)]);
            cord.EndAtDuration=true;cord.Duration=tight+.7f-cord.StartAt;cord.FadeOut=.1f;
            var stay=s.Limb($"Stay {i}",tips[i],knot,.05f,gold,Surface.Bronze);
            stay.StartAt=tight-.3f+.01f*i;stay.Sizes.AddRange([(0,.05f),(.2f,1)]);
            stay.EndAtDuration=true;stay.Duration=tight+.7f-stay.StartAt;stay.FadeOut=.1f;stay.Lavish=i%2==1;
        }
        var bind=s.Ovoid("Knot",knot,SZ,.4f,.4f,gold,Surface.Bronze);
        bind.StartAt=tight-.12f;bind.Sizes.AddRange([(0,.3f),(.1f,1.25f),(.2f,1)]);
        bind.EndAtDuration=true;bind.Duration=.82f;bind.FadeOut=.1f;
        var halo=s.Light("Knot light",knot,2,gold,Surface.Corona,.7f);
        halo.StartAt=tight-.1f;halo.EndAtDuration=true;halo.Duration=.8f;halo.FadeOut=.2f;
        Brief(s.Light("Pulled tight",knot,4.2f,Colors.White.Lerp(light,.5f),Surface.Starburst,1),tight-.03f,.34f,.3f);
        Brief(s.Floor("Snare ring",new(0,0,.13f),2*round+2,light,Surface.Wave,.9f),tight,.55f,.12f);
        foreach(int m in c.Marks){
            var feet=Local(Places[m]);
            var chest=feet+SZ*(F0Body(m)*.6f/size);
            foreach(var (name,width,surface,lag) in new[]{("Wisp",1.1f,Surface.Spark,0f),("Wisp tail",.8f,Surface.Smoke,.05f)}){
                var wisp=s.Light($"{name} {m}",chest,width,sky,surface,.9f);
                Arc(wisp,chest,knot,.9f,10);
                Brief(wisp,tight-.04f+lag,.42f,.6f);wisp.Lavish=lag>0;
            }
            Brief(s.Light($"Drawn {m}",chest,2.2f,sky.Lerp(Colors.White,.4f),Surface.Starburst,.9f),tight-.02f,.28f,.3f);
            Brief(s.Floor($"Slowed {m}",feet+SZ*.1f,3/size,main,Surface.Wave,.8f),tight,.5f,.15f).Lavish=true;
        }
        s.Lasts(tight+1.1f);
        Quake(c,born+.06f,.07f,.35f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.5f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.8f,30);
        return hit-.3f;
    }
}
