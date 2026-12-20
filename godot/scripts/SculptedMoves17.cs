using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Swarm Gladiator (51), the Hive Oracle (52) and the
// Winged Battleguard (53): basics, second skills and alternate signatures.
// Each is written in the colours of its subject and regraded for the caster's
// element. A move owned by one element is written in that element outright.
public partial class Valley
{
    static Sculptor[] Moves17Table()=>[
        new("kind:51:0","clasp blade",(v,c)=>v.F51ClaspBlade(c),.06f,CastMode.Close),
        new("shelf:kind:51:1:Rally","arena trophy",(v,c)=>v.F51ArenaTrophy(c),0),
        new("kind:51:1:Rip","glass sickles",(v,c)=>v.F51SplitEdge(c),.1f,CastMode.Close),
        new("kind:51:2:Execute","glass saber",(v,c)=>v.F51FinalCut(c),.2f,CastMode.Close),
        new("kind:51:2:Ambush","mirage cut-outs",(v,c)=>v.F51MirageRaid(c),.16f,CastMode.Close),
        new("shelf:kind:52:0","faceted lens",(v,c)=>v.F52LensCurse(c),.04f),
        new("shelf:kind:52:1:Blight","pollen sacs",(v,c)=>v.F52PollenPall(c),.07f),
        new("shelf:kind:52:1:Drain","antenna pair",(v,c)=>v.F52MindTap(c),.06f),
        new("kind:52:1:Strip","gold glass pane",(v,c)=>v.F52FalseVision(c),.1f),
        new("kind:52:2:Prison","trance wheel",(v,c)=>v.F52DeepTrance(c),.16f),
        new("kind:53:0","segmented lance",(v,c)=>v.F53LanceBreak(c),.06f,CastMode.Close),
        new("kind:53:1:Rally","herald trumpets",(v,c)=>v.F53HeraldCall(c),0),
        new("kind:53:1:Bash","forewing paddle",(v,c)=>v.F53WingSlam(c),.13f,CastMode.Close),
        new("kind:53:2:Bastion","lamellar curtain",(v,c)=>v.F53HiveShield(c),.22f),
        new("kind:53:2:Execute","jeweled estoc",(v,c)=>v.F53QueenBlade(c),.24f,CastMode.Close)];

    // A chevron of two bars that drops onto one ally, shared by the two Rally casts of this file.
    void F51Chevron(Casting c,int m,float at,Color bar,Color glow)
    {
        float top=bodies.GetValueOrDefault(m,1.8f)+.45f;
        var s=c.Stage(at,Places[m],Heading(c.Facing));
        var drop=s.Hub("Drop",new(0,0,top));
        drop.Path.AddRange([new(0,0,top+1.3f),new(0,0,top)]);drop.PathAt.AddRange([0,.22f]);
        for(int side=-1;side<=1;side+=2){
            On(s.Limb($"Bar {side}",new(0,0,top),new(0,side*.5f,top+.36f),.16f,bar,Surface.Bronze),drop);
            On(s.Limb($"Bar light {side}",new(0,0,top),new(0,side*.5f,top+.36f),.26f,glow,Surface.Plasma,.4f),drop);
        }
        Brief(s.Floor("Ring",new(0,0,.08f),2.6f,glow,Surface.Wave,.8f),.2f,.5f,.3f);
        Brief(s.Light("Lift",new(0,0,top),1.8f,glow,Surface.Starburst,.8f),.2f,.3f,.3f);
        s.Lasts(.85f);
    }

    // ── Swarm Gladiator · Clasp Blade · clasp blade ──────────────────────────
    // A curved chitin blade flips out on a hinge beside the blow, like a clasp
    // knife, cuts once and folds back.
    float F51ClaspBlade(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color chitin=Rgb(.55f,.38f,.16f),edge=Rgb(.1f,.6f,.58f),red=Rgb(.66f,.12f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),snap=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var wrist=new Vector3(-.95f,.3f,1.05f);
            s.Floor("Sand stain",new(0,0,.05f),2.2f,Rgb(.05f,.03f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
            var clasp=s.Hub("Clasp",wrist);
            clasp.Hinge=SY;clasp.Turn.AddRange([(0,-168),(snap-.14f,-168),(snap,4),(snap+.1f,0),(snap+.34f,-168)]);
            clasp.GrowFrom=.3f;clasp.Duration=.1f;
            On(s.Limb("Grip",wrist-SX*.34f,wrist,.17f,chitin*.8f,Surface.Bronze),clasp);
            On(s.Ovoid("Rivet",wrist,SY,.24f,.3f,red,Surface.Plasma),clasp);
            On(s.Limb("Blade",wrist,wrist+SX*1.15f,.36f,chitin,Surface.Bronze,kind:Shape.FacetedBlade),clasp);
            On(s.Limb("Edge",wrist+new Vector3(.12f,0,-.06f),wrist+new Vector3(1.24f,0,-.03f),.2f,edge,Surface.Ivory,kind:Shape.FacetedBlade),clasp);
            On(s.Limb("Edge light",wrist,wrist+SX*1.2f,.46f,edge,Surface.Plasma,.4f,Shape.FacetedBlade),clasp);
            On(s.Limb("Tassel",wrist-SX*.3f,wrist+new Vector3(-.42f,0,-.4f),.12f,red,Surface.Plasma,kind:Shape.Cone),clasp);
            Brief(s.Streak("Cut",new(-.7f,.34f,1.7f),new(.5f,-.2f,.6f),.5f,light,.9f),snap-.03f,.24f,.5f);
            Brief(s.Light("Bite",new(0,0,1.05f),2,light,Surface.Starburst,.9f),snap-.02f,.2f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.4f,main,Surface.Wave,.8f),snap,.36f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var grit=s.Add($"Grit {i}",Shape.BevelBlock,default,.14f,.12f,chitin*.6f,Surface.Runestone,new(i*50,20,i*70));
                Arc(grit,new(0,0,.3f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.6f,6);
                Brief(grit,snap+.01f*i,.36f);grit.SwingDegrees=240;grit.Lavish=i>0;
            }
            s.Lasts(snap+.42f);
        }
        return hit;
    }

    // ── Swarm Gladiator · Arena Trophy · arena trophy ────────────────────────
    // A bronze post hung with a round shield and crossed spears is driven into
    // the sand beside the party. A mallet strikes the shield, it rings, and a
    // red chevron lands on each ally.
    float F51ArenaTrophy(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.6f,.4f,.18f),crest=Rgb(.72f,.12f,.1f),patina=Rgb(.2f,.5f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),ring=hit-born-.1f;
        c.Beats(born+.42f,hit-.16f,hit+.1f,hit+1.05f);
        var seat=K9Open(c.Source+new Vector3(.4f,0,-2.5f),1.3f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(c.Facing),1.15f);
        Ground(s,Vector3.Zero,2.2f,main,light,false,ring+1.1f);
        var post=s.Hub("Post",default);
        post.Path.AddRange([SZ*5.5f,SZ*.25f,Vector3.Zero,Vector3.Zero,-SZ*3.6f]);
        post.PathAt.AddRange([0,.22f,.28f,ring+.6f,ring+.95f]);
        Piece P(Piece p)=>On(p,post);
        P(s.Limb("Shaft",new(0,0,-.5f),new(0,0,2.7f),.2f,bronze,Surface.Bronze));
        P(s.Ovoid("Finial",new(0,0,2.82f),SZ,.34f,.44f,patina,Surface.Bronze));
        P(s.Limb("Yard",new(0,-.8f,2.25f),new(0,.8f,2.25f),.12f,patina,Surface.Bronze));
        var shield=P(s.Add("Shield",Shape.Cylinder,new(.17f,0,1.5f),1.35f,.12f,crest,Surface.Bronze,Aim(SX)));
        shield.Segments=20;
        P(s.Ovoid("Boss",new(.27f,0,1.5f),SX,.44f,.22f,bronze,Surface.Bronze));
        var rim=P(s.Add("Rim",Shape.Torus,new(.2f,0,1.5f),1.32f,1.32f,bronze,Surface.Bronze,Aim(SX)));
        rim.Thickness=.08f;rim.Segments=24;
        for(int side=-1;side<=1;side+=2){
            var butt=new Vector3(-.06f,-side*.85f,.6f);var point=new Vector3(-.06f,side*.85f,2.55f);
            P(s.Limb($"Spear {side}",butt,point,.09f,bronze*.8f,Surface.Bronze)).StartAt=.03f;
            P(s.Limb($"Spearhead {side}",point,point+(point-butt).Normalized()*.42f,.2f,patina,Surface.Bronze,kind:Shape.Cone)).StartAt=.05f;
        }
        // The mallet hangs from the yard arm and swings in to strike the rim.
        var pin=new Vector3(.32f,.76f,2.25f);
        var mallet=P(s.Hub("Mallet",pin));
        mallet.Hinge=SX;mallet.Turn.AddRange([(0,62),(ring-.2f,72),(ring,-4),(ring+.1f,22),(ring+.3f,8)]);
        On(s.Limb("Haft",pin,pin-SZ*.7f,.08f,patina,Surface.Bronze),mallet);
        On(s.Ovoid("Head",pin-SZ*.76f,SY,.24f,.36f,bronze,Surface.Bronze),mallet);
        for(int i=0;i<3;i++){
            var note=s.Add($"Note {i}",Shape.Torus,new(.34f,0,1.5f),1.4f,1.4f,i==1?light:crest,Surface.Plain,Aim(SX),.55f);
            note.Thickness=.05f;note.Segments=28;
            Brief(note,ring+.08f*i,.5f,.5f);note.GrowTo=2.5f+.4f*i;note.Travel=SX*(.5f+.2f*i);note.Lavish=i==2;
        }
        Brief(s.Light("Clang",new(.34f,.6f,1.5f),2.6f,light,Surface.Starburst,.95f),ring-.02f,.26f,.3f);
        s.Lasts(ring+1.1f);
        foreach(int m in c.Marks)F51Chevron(c,m,hit-.22f,crest,light);
        return born+ring-.1f;
    }

    // ── Swarm Gladiator · Split Edge · glass sickles ─────────────────────────
    // Two jagged glass sickles spin in from either side. The first bites on the
    // blow, the second crosses it on the second, and both stick in the sand
    // behind the target and quiver.
    float F51SplitEdge(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.14f,.56f,.56f),grip=Rgb(.58f,.4f,.18f),ribbon=Rgb(.7f,.08f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.42f),first=hit-born,second=first+.22f;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.3f,bodies.GetValueOrDefault(m,1.8f)*.6f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Sand stain",new(0,0,.05f),2.8f,Rgb(.05f,.03f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
            for(int i=0;i<2;i++){
                int side=i*2-1;
                float land=i==0?first:second;
                var start=new Vector3(-.3f,side*3.1f,1.6f);
                var cut=new Vector3(0,side*.1f,chest);
                var stuck=new Vector3(1.25f+.25f*i,-side*.6f,.3f);
                var hub=s.Hub($"Sickle {i}",stuck);
                hub.StartAt=Math.Max(0,land-.3f);
                hub.Path.AddRange([start,cut,stuck]);hub.PathAt.AddRange([0,land-hub.StartAt,land-hub.StartAt+.14f]);
                float flight=land-hub.StartAt+.14f;
                hub.Duration=flight;hub.SwingDegrees=side*720;hub.SpinAboutForward=true;
                hub.Animate=(p,t)=>{
                    if(t<=flight)return;
                    float after=t-flight;
                    p.Node.Basis*=new Basis(SX,.16f*MathF.Sin(after*58)*MathF.Exp(-after*7));
                };
                Vector3 O(float x,float z)=>stuck+new Vector3(x,0,z);
                Vector3[] arc=[O(0,.6f),O(.35f,.88f),O(.72f,.72f),O(.88f,.3f),O(.8f,-.16f)];
                On(s.Limb($"Grip {i}",O(-.38f,1.02f),arc[0],.13f,grip,Surface.Bronze),hub);
                On(s.Ovoid($"Ferrule {i}",arc[0],SZ,.2f,.2f,grip,Surface.Bronze),hub);
                for(int j=1;j<arc.Length;j++){
                    On(s.Limb($"Glass {i}/{j}",arc[j-1],arc[j],.34f-.04f*j,glass,Surface.Ivory,kind:Shape.FacetedBlade),hub);
                    var sheen=On(s.Limb($"Sheen {i}/{j}",arc[j-1],arc[j],.44f-.04f*j,glass,Surface.Plasma,.35f,Shape.FacetedBlade),hub);
                    sheen.Lavish=j%2==0;
                }
                for(int k=-1;k<=1;k+=2)
                    On(s.Limb($"Ribbon {i}/{k}",O(-.38f,1.02f),O(-.5f,.56f)+SY*(.1f*k),.1f,ribbon,Surface.Plasma,kind:Shape.Cone),hub);
                Brief(s.Streak($"Bite {i}",new(-.2f,side*1.1f,chest+.3f),new(.2f,-side*.9f,chest-.3f),.5f,i==0?light:main,.9f),land-.03f,.24f,.5f);
                Brief(s.Light($"Flash {i}",new(0,0,chest),2.1f,light,Surface.Starburst,.9f),land-.02f,.2f,.3f);
                var puff=s.Light($"Sand {i}",stuck+SZ*.1f,1.3f,Rgb(.6f,.52f,.4f),Surface.Smoke,.45f);
                Brief(puff,land+.12f,.5f,.4f);puff.Travel=SZ*.5f;puff.Lavish=i==1;
            }
            Brief(s.Floor("Ring",new(0,0,.08f),2.8f,main,Surface.Wave,.8f),first,.4f,.2f);
            Brief(s.Floor("Second ring",new(0,0,.1f),3.1f,light,Surface.Wave,.7f),second,.4f,.2f).Lavish=true;
            s.Lasts(second+.75f);
        }
        Quake(c,hit+.22f,.05f,.15f);
        return hit;
    }

    // ── Swarm Gladiator · Final Cut · glass saber ────────────────────────────
    // A saber of clear glass three times the gladiator's height stands raised
    // beside the leap, comes down in one cut and shatters on the floor into
    // shards that stand upright in the sand.
    float F51FinalCut(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.16f,.58f,.58f),hilt=Rgb(.6f,.4f,.17f),red=Rgb(.68f,.1f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),cut=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line),c.Who.Enemy?.85f:1);
            var hand=new Vector3(-2.1f,.36f,1);
            const float reach=3.9f;
            s.Floor("Sand stain",new(0,0,.05f),4.4f,Rgb(.05f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var swing=s.Hub("Swing",hand);
            swing.Hinge=SY;swing.Turn.AddRange([(0,-106),(cut-.2f,-116),(cut,-3)]);
            On(s.Limb("Grip",hand-SX*.5f,hand,.16f,red,Surface.Plasma),swing).FadeIn=.1f;
            On(s.Ovoid("Pommel",hand-SX*.56f,SX,.28f,.28f,hilt,Surface.Bronze),swing);
            On(s.Limb("Guard",hand-SY*.42f,hand+SY*.42f,.17f,hilt,Surface.Bronze),swing);
            foreach(var (name,width,tint,surface,glow) in new (string,float,Color,Surface,float?)[]{
                ("Blade",.62f,glass,Surface.Ivory,null),("Blade light",.78f,glass,Surface.Plasma,.3f)}){
                var blade=On(s.Limb(name,hand,hand+SX*reach,width,tint,surface,glow,Shape.FacetedBlade),swing);
                blade.Sizes.AddRange([(0,.08f),(.36f,1)]);
                blade.EndAtDuration=true;blade.Duration=cut+.05f;blade.FadeOut=0;
            }
            var glint=On(s.Streak("Edge",hand,hand+SX*reach,.3f,light,.8f),swing);
            glint.StartAt=.3f;glint.EndAtDuration=true;glint.Duration=cut-.25f;glint.FadeOut=.05f;
            foreach(var part in s.Pieces.Where(x=>x.Parent==swing&&!x.EndAtDuration)){part.EndAtDuration=true;part.Duration=cut+.32f;}
            Brief(s.Streak("Cut",new(-1.4f,.36f,3.4f),new(1.2f,.3f,.3f),1.3f,light,.9f),cut-.08f,.26f,.4f);
            Brief(s.Floor("Split",new(0,0,.09f),4.2f,main,Surface.Fracture,.95f),cut,.95f);
            Brief(s.Floor("Ring",new(0,0,.12f),5,light,Surface.Wave,.85f),cut,.5f,.15f);
            Brief(s.Light("Shatter",new(0,0,.9f),4,light,Surface.Starburst,1),cut-.02f,.3f,.3f);
            for(int i=0;i<10;i++){
                float a=i*2.399963f,far=.5f+.24f*(i%4),tall=.7f+.16f*(i%4);
                var lift=new Vector3(-1.5f+.36f*i,.36f,1);
                var rest=new Vector3(-1.2f+.3f*i+far*MathF.Cos(a),far*MathF.Sin(a),tall*.5f-.12f);
                var shard=s.Add($"Shard {i}",Shape.FacetedBlade,default,.26f+.03f*(i%3),tall,glass,Surface.Ivory,new(0,0,i*37));
                Arc(shard,lift,rest,.8f+.2f*(i%3),8);
                shard.StartAt=cut+.01f*i;shard.Duration=.36f+.03f*(i%3);shard.SwingDegrees=360;shard.Lavish=i%3==2;
                var spark=s.Light($"Shard light {i}",rest+SZ*tall*.5f,.6f,light,Surface.Spark,.9f);
                Brief(spark,shard.StartAt+shard.Duration,.5f);spark.Lavish=true;
            }
            for(int i=0;i<3;i++){
                var dust=s.Light($"Sand {i}",new(-1+i,.2f*(i-1),.4f),2,Rgb(.6f,.52f,.4f),Surface.Smoke,.45f);
                Brief(dust,cut+.04f*i,.8f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i==1;
            }
            s.Lasts(cut+1);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,36,true);
        Quake(c,hit,.14f,.3f);
        return hit;
    }

    // ── Swarm Gladiator · Mirage Raid · mirage cut-outs (Light) ──────────────
    // Three flat gold silhouettes stand up out of the sand around the target on
    // hinges. The first tears its wards off, the other two swing their blades
    // in turn, and all three fold flat.
    float F51MirageRaid(Casting c)
    {
        c.Tone=null;
        Color gold=Rgb(1,.78f,.3f),deep=Rgb(.78f,.52f,.14f),marble=Rgb(.6f,.58f,.52f),sky=Rgb(.72f,.88f,1),ward=Rgb(.42f,.55f,.68f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),strike=hit-born;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.3f,bodies.GetValueOrDefault(m,1.8f)*.6f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            Ground(s,Vector3.Zero,3.4f,deep,gold,false,strike+1.15f);
            for(int i=0;i<3;i++){
                float a=i==0?0:i==1?2:-2,turn=Mathf.RadToDeg(a)-90,rise=.06f*i;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var foot=radial*1.75f;
                float act=i==0?strike-.16f:i==1?strike:strike+.2f;
                var hinge=s.Hub($"Mirage {i}",foot);
                hinge.Hinge=tangent;
                hinge.Turn.AddRange([(0,88),(rise,88),(rise+.26f,-5),(rise+.33f,0),(strike+.55f,0),(strike+.8f,88)]);
                Piece H(Piece p)=>On(p,hinge);
                H(s.Limb($"Hinge bar {i}",foot-tangent*.55f,foot+tangent*.55f,.2f,marble,Surface.Masonry));
                for(int k=-1;k<=1;k+=2)H(s.Ovoid($"Hinge pin {i}/{k}",foot+tangent*(.58f*k),tangent,.26f,.2f,deep,Surface.Bronze));
                H(K9Card(s,$"Body {i}",foot+SZ*.1f,.9f,1.45f,gold,Surface.Plain,new(0,0,turn)));
                H(s.Add($"Head {i}",Shape.Disc,foot+SZ*1.82f,.56f,.56f,gold,Surface.Stud,new(0,0,turn)));
                var shoulder=foot+SZ*1.3f+tangent*.4f;
                var arm=H(s.Hub($"Arm {i}",shoulder));
                arm.Hinge=radial;arm.Turn.AddRange([(0,-30),(act-.14f,-48),(act,96),(act+.22f,72)]);
                On(K9Card(s,$"Blade {i}",shoulder,.2f,1.5f,Rgb(1,.93f,.62f),Surface.Plain,new(0,0,turn)),arm);
                On(K9Card(s,$"Blade light {i}",shoulder,.5f,1.6f,gold,Surface.Edge,new(0,0,turn),.5f),arm).Lavish=true;
                var dust=s.Light($"Marble dust {i}",foot+SZ*.3f,1.6f,marble,Surface.Smoke,.45f);
                Brief(dust,rise+.05f,.6f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i==2;
                if(i>0){
                    Brief(s.Streak($"Slash {i}",radial*1.3f+tangent*.9f+SZ*(chest+.5f),-radial*.5f-tangent*.6f+SZ*(chest-.4f),.6f,i==1?gold:sky,.9f),act-.03f,.24f,.5f);
                    Brief(s.Light($"Strike {i}",new(0,0,chest),2.4f,Rgb(1,.93f,.62f),Surface.Starburst,.95f),act-.02f,.22f,.3f);
                    Brief(s.Floor($"Strike ring {i}",new(0,0,.1f),3,sky,Surface.Wave,.8f),act,.4f,.2f).Lavish=i==2;
                }
            }
            // The first silhouette pulls the wards away.
            for(int i=0;i<3;i++){
                float a=.5f+i*.5f;
                var plate=s.Add($"Ward {i}",Shape.BevelBlock,default,.36f,.3f,ward,Surface.Runestone,new(i*40,25,i*60));
                Arc(plate,new(0,.2f*(i-1),chest),new(1.9f*MathF.Cos(a),1.9f*MathF.Sin(a),.2f),1.1f,8);
                Brief(plate,strike-.16f+.02f*i,.5f);plate.SwingDegrees=320;plate.Lavish=i==2;
            }
            Brief(s.Light("Wards torn",new(.3f,0,chest),2.2f,sky,Surface.Starburst,.85f),strike-.17f,.22f,.3f);
            for(int i=0;i<4;i++){
                var haze=s.Light($"Heat haze {i}",new(1.1f*MathF.Cos(i*1.6f),1.1f*MathF.Sin(i*1.6f),.5f),2.2f,sky,Surface.Smoke,.3f);
                Brief(haze,.1f+.12f*i,.9f,.6f);haze.Travel=SZ*1.5f;haze.Lavish=i%2==1;
            }
            s.Lasts(strike+1.15f);
        }
        Quake(c,hit+.2f,.08f,.2f);
        return hit;
    }

    // ── Hive Oracle · Lens Curse · faceted lens ──────────────────────────────
    // A violet lens cut in hexagonal facets swings out on a stalk before the
    // oracle, gathers a point of light and flashes it onto the target.
    float F52LensCurse(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color violet=Rgb(.42f,.2f,.62f),gold=Rgb(.92f,.72f,.25f),stalk=Rgb(.24f,.5f,.2f);
        float hit=c.Contact,born=.05f,flash=hit-born-.05f;
        c.Beats(born+.3f,hit-.1f,hit+.08f,hit+.6f);
        float reach=Math.Max(1.5f,c.Line.Length());
        var s=c.Stage(born,c.Source,Heading(K9Dir(c)));
        Vector3 root=new(.55f,.8f,.05f),knee=new(.7f,.68f,.85f),eye=new(1.05f,.3f,1.55f);
        s.Floor("Lens shadow",new(.9f,.4f,.05f),1.6f,Rgb(.03f,.02f,.05f),Surface.Veil,.5f).Blend=Blend.Alpha;
        var arm=s.Hub("Stalk",root);
        arm.Hinge=SZ;arm.Turn.AddRange([(0,75),(.22f,-7),(.28f,0),(flash+.28f,0),(flash+.46f,75)]);
        arm.GrowFrom=.2f;arm.Duration=.18f;
        Piece A(Piece p)=>On(p,arm);
        A(s.Limb("Stalk low",root,knee,.15f,stalk,Surface.Bark));
        A(s.Ovoid("Knee",knee,SZ,.22f,.22f,stalk,Surface.Bark));
        A(s.Limb("Stalk high",knee,eye-SZ*.45f,.11f,stalk,Surface.Bark));
        var lens=A(s.Add("Lens",Shape.Cylinder,eye,.96f,.1f,violet,Surface.Plasma,Aim(SX)));
        lens.Segments=6;
        var rim=A(s.Add("Rim",Shape.Torus,eye,.98f,.98f,gold,Surface.Bronze,Aim(SX)));
        rim.Thickness=.1f;rim.Segments=6;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var facet=A(s.Limb($"Facet {i}",eye+SX*.06f,eye+new Vector3(.06f,.44f*MathF.Cos(a),.44f*MathF.Sin(a)),.05f,gold,Surface.Bronze));
            facet.StartAt=.02f*i;facet.Lavish=i%2==1;
        }
        var point=A(s.Light("Gathered",eye+SX*.12f,.5f,gold,Surface.Spark,1));
        point.StartAt=.3f;point.FadeIn=.1f;point.Sizes.AddRange([(0,.4f),(flash-.36f,2.4f),(flash-.3f,3.4f),(flash-.22f,1)]);
        Brief(s.Streak("Curse",eye,new(reach,0,1.1f),.5f,light,.95f),flash,.22f,.5f);
        Brief(s.Streak("Curse core",eye,new(reach,0,1.1f),.18f,gold,1),flash,.16f,.5f);
        Brief(s.Light("Lens flare",eye,2.2f,light,Surface.Starburst,.9f),flash-.02f,.2f,.3f);
        s.Lasts(flash+.5f);
        foreach(int m in c.Marks){
            var mark=c.Stage(hit,Places[m]);
            Brief(mark.Light("Burn",new(0,0,1.1f),2,light,Surface.Starburst,.9f),-.02f,.24f,.3f);
            var hex=mark.Add("Hex",Shape.Torus,new(0,0,1.1f),1.5f,1.5f,violet,Surface.Plain,Aim(c.Line.Length()>.3f?W(c.Line.Normalized()):SX),.6f);
            hex.Thickness=.06f;hex.Segments=6;Brief(hex,0,.4f,.3f);
            Brief(mark.Floor("Ring",new(0,0,.08f),2.2f,main,Surface.Wave,.75f),0,.36f,.2f);
            mark.Lasts(.5f);
        }
        return hit-.2f;
    }

    // ── Hive Oracle · Pollen Pall · pollen sacs ──────────────────────────────
    // Three wax pollen sacs swing in on silk threads above the enemy. Each
    // splits along its seam and dusts pollen over the foes, where it crusts.
    float F52PollenPall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pollen=Rgb(.78f,.6f,.1f),wax=Rgb(.62f,.44f,.24f),thread=Rgb(.5f,.3f,.7f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),split=hit-born-.2f;
        c.Beats(born+.45f,hit-.22f,hit+.1f,hit+1);
        // The stage lies square to the view: x runs across the screen and y upstage. Hung 5.5 up, the sacs were
        // shrunk to specks by the frame fit. They are now as wide as a unit, hang just over the heads and swing in
        // across the screen. Their threads are light, which the frame fit does not count, and fade upward.
        var s=c.Stage(born,c.Centre);
        float span=Math.Clamp(c.Spread*.55f,1.4f,2.2f);
        float high=Math.Max(2.7f,c.Marks.Max(foe=>bodies.GetValueOrDefault(foe,1.8f))+.85f);
        for(int i=0;i<3;i++){
            float wait=.06f*i,open=split+.03f*i,across=(i-1)*span;
            // Each sac hangs at the depth of the foe nearest under it, so it sits over that foe's head in the view.
            int under=c.Marks.OrderBy(foe=>Math.Abs(Places[foe].X-c.Centre.X-across)).First();
            var sac=new Vector3(across,c.Centre.Z-Places[under].Z,high);
            var neck=sac+SZ*.75f;
            var anchor=neck+SZ*1.9f;
            var swing=s.Hub($"Swing {i}",anchor);
            swing.Hinge=SY;
            swing.Turn.AddRange([(0,70),(wait,70),(wait+.34f,-10),(wait+.5f,4),(wait+.62f,0),(split+.6f,0),(split+.9f,-70)]);
            Piece S(Piece p)=>On(p,swing);
            S(s.Streak($"Thread {i}",anchor,neck,.22f,thread,.9f));
            S(s.Ovoid($"Knot {i}",neck,SZ,.3f,.3f,thread,Surface.Plasma));
            for(int side=-1;side<=1;side+=2){
                var half=S(s.Hub($"Half {i}/{side}",neck));
                half.Hinge=SY;half.Turn.AddRange([(0,0),(open,0),(open+.1f,-side*36)]);
                On(s.Ovoid($"Shell {i}/{side}",sac+SX*(.18f*side),SZ,.95f,1.4f,wax,Surface.Ivory),half);
                On(s.Ovoid($"Wax drip {i}/{side}",sac+new Vector3(.28f*side,0,-.72f),SZ,.3f,.44f,wax*.85f,Surface.Ivory),half).Lavish=true;
            }
            var seam=S(s.Add($"Seam {i}",Shape.Torus,sac,1.02f,1.02f,pollen,Surface.Plasma,Aim(SX)));
            seam.Thickness=.16f;seam.Segments=16;seam.EndAtDuration=true;seam.Duration=open;seam.FadeOut=0;
            Brief(s.Light($"Burst {i}",sac,2.2f,light,Surface.Starburst,.8f),open,.22f,.3f);
            for(int k=0;k<4;k++){
                var cloud=s.Light($"Pollen {i}/{k}",sac+new Vector3(.3f*(k%2)-.15f,.3f*(k/2)-.15f,-.2f),1.5f+.2f*k,pollen,Surface.Smoke,.6f);
                Brief(cloud,open+.04f*k,.62f,.5f);cloud.Travel=-SZ*(high-.9f+.2f*k);cloud.Lavish=k>1;
            }
            for(int k=0;k<6;k++){
                float a=k*MathF.Tau/6+i;
                var grain=s.Ovoid($"Grain {i}/{k}",sac,SZ,.2f,.2f,pollen,Surface.Plasma);
                grain.Path.AddRange([sac,sac+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),-.4f*high),sac+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),-high)]);
                Brief(grain,open+.02f*k,.5f);grain.Lavish=k%2==1;
            }
        }
        s.Lasts(split+.95f);
        foreach(int m in c.Marks){
            var crust=c.Stage(hit,Places[m]);
            Brief(crust.Floor("Dusting",new(0,0,.07f),2.8f,pollen,Surface.Fracture,.85f),0,.85f,.5f);
            Brief(crust.Floor("Ring",new(0,0,.1f),3,main,Surface.Wave,.75f),0,.4f,.2f).Lavish=true;
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+.4f;
                var lump=crust.Ovoid($"Crust {k}",new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.08f),SZ,.42f,.2f,pollen*.85f,Surface.Plasma);
                lump.StartAt=.03f*k;lump.Sizes.AddRange([(0,.1f),(.14f,1)]);lump.Lavish=k>2;
            }
            var settle=crust.Light("Settling",new(0,0,.9f),2.2f,pollen,Surface.Smoke,.5f);
            Brief(settle,-.05f,.7f,.6f);settle.Travel=-SZ*.5f;
            crust.Lasts(.9f);
        }
        return born+split-.1f;
    }

    // ── Hive Oracle · Mind Tap · antenna pair ────────────────────────────────
    // Two long jointed antennae unfold from beside the oracle and arch over to
    // touch the target's head. A spiral of light runs back along them to the
    // oracle and they fold away from the tips.
    float F52MindTap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color chitin=Rgb(.4f,.2f,.58f),gold=Rgb(.95f,.75f,.25f),cyan=Rgb(.2f,.8f,.85f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),touch=hit-born;
        c.Beats(born+.5f,hit-.14f,hit+.12f,hit+1);
        int victim=c.Marks[0];
        var flat=Places[victim]-c.Source;flat.Y=0;
        float reach=Math.Max(2,flat.Length());
        var s=c.Stage(born,c.Source,Heading(flat.Length()>.3f?flat:K9Dir(c)));
        float head=bodies.GetValueOrDefault(victim,1.8f)+.15f,high=Math.Min(2.1f,1.1f+.09f*reach);
        const int joints=10;
        for(int side=-1;side<=1;side+=2){
            Vector3 At(float u)=>new(.35f+(reach-.35f)*u,side*(.6f*(1-u)+.08f),.4f+(head-.4f)*u+4*u*(1-u)*high);
            var socket=s.Ovoid($"Socket {side}",At(0),SZ,.34f,.3f,chitin*.8f,Surface.Plasma);
            socket.FadeIn=.1f;socket.EndAtDuration=true;socket.Duration=touch+.7f;
            var collar=s.Add($"Collar {side}",Shape.Torus,At(0)+SZ*.1f,.32f,.32f,gold,Surface.Bronze);
            collar.Thickness=.2f;collar.EndAtDuration=true;collar.Duration=touch+.7f;
            for(int j=0;j<joints;j++){
                Vector3 a=At(j/(float)joints),b=At((j+1)/(float)joints);
                float begin=.035f*j,finish=touch+.32f+.03f*(joints-j);
                var seg=s.Limb($"Antenna {side}/{j}",a,b,.17f-.009f*j,chitin,Surface.Plasma);
                seg.StartAt=begin;seg.Duration=finish-begin;seg.EndAtDuration=true;seg.FadeOut=.06f;seg.Sizes.AddRange([(0,.1f),(.07f,1)]);
                var node=s.Ovoid($"Joint {side}/{j}",b,SZ,.2f-.008f*j,.2f-.008f*j,chitin*.75f,Surface.Plasma);
                node.StartAt=begin+.03f;node.Duration=finish-begin-.03f;node.EndAtDuration=true;node.FadeOut=.06f;node.Lavish=j%2==0;
                var pulse=s.Limb($"Spiral {side}/{j}",a,b,.3f,gold,Surface.Plasma,.7f);
                Brief(pulse,touch+.03f*(joints-1-j),.13f);
            }
            var club=s.Ovoid($"Tip {side}",At(1),SZ,.24f,.24f,cyan,Surface.Plasma);
            club.StartAt=.36f;club.Duration=touch-.04f;club.EndAtDuration=true;club.FadeOut=.06f;
            var glow=s.Light($"Tip light {side}",At(1),.9f,cyan,Surface.Spark,.9f);
            Brief(glow,.36f,touch-.04f);glow.FadeOut=.1f;
            var mote=s.Light($"Mote {side}",At(1),.8f,gold,Surface.Starburst,.95f);
            for(int k=joints;k>=0;k--)mote.Path.Add(At(k/(float)joints));
            mote.StartAt=touch;mote.Duration=.33f;mote.EndAtDuration=true;mote.FadeOut=.05f;
            var helix=s.Light($"Helix {side}",At(1),.5f,light,Surface.Spark,.9f);
            for(int k=joints;k>=0;k--)helix.Path.Add(At(k/(float)joints)+SZ*(.16f*MathF.Sin(k*1.9f+side)));
            helix.StartAt=touch+.05f;helix.Duration=.33f;helix.EndAtDuration=true;helix.FadeOut=.05f;helix.Lavish=true;
        }
        Brief(s.Light("Touch",new(reach,0,head),2.2f,light,Surface.Starburst,.9f),touch-.02f,.28f,.3f);
        Brief(s.Floor("Tap ring",new(reach,0,.1f),2.8f,main,Surface.Wave,.8f),touch,.45f,.2f);
        Brief(s.Light("Taken",new(.35f,0,1.2f),2,gold,Surface.Starburst,.8f),touch+.33f,.3f,.3f);
        Brief(s.Floor("Gain ring",new(0,0,.1f),2.4f,gold,Surface.Wave,.7f),touch+.33f,.4f,.2f).Lavish=true;
        s.Lasts(touch+.75f);
        return born+touch-.25f;
    }

    // ── Hive Oracle · False Vision · gold glass pane (Light) ─────────────────
    // A tall hexagonal pane of gold glass in a marble frame rises before the
    // target and shows a pale copy of it. The pane shatters and the target's
    // wards break off with the shards.
    float F52FalseVision(Casting c)
    {
        c.Tone=null;
        Color glassGold=Rgb(.95f,.72f,.22f),marble=Rgb(.6f,.58f,.54f),sky=Rgb(.7f,.88f,1),ward=Rgb(.42f,.55f,.68f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),smash=hit-born;
        c.Beats(born+.42f,hit-.12f,hit+.1f,hit+1);
        // The pane stood on the line to the target and covered it. It now rises beside the target, level with it
        // in the view, on open floor, and its picture is on the face the camera sees.
        var dir=K9Dir(c);
        var left=new Vector3(dir.Z,0,-dir.X);
        float face=dir.Z>0?1:-1;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.8f),1.5f,2.6f),wide=tall+.5f;
            var s=c.Stage(born,Places[m],Heading(dir));
            var beside=K9Open(Places[m]-dir*1.6f+left*1.5f,.9f,left)-Places[m];
            var foot=new Vector3(beside.Dot(dir),beside.Dot(left),0);
            var centre=foot+SZ*(wide*.5f+.35f);
            Ground(s,foot,2.4f,glassGold*.8f,Rgb(1,.93f,.7f),false,smash+1.05f);
            var rise=K9Rise(s,"Rise",foot,wide+1.2f,.04f,.32f,smash+.5f,.35f);
            Piece R(Piece p)=>On(p,rise);
            var plinth=R(s.Limb("Plinth",foot,foot+SZ*.4f,1,marble,Surface.Masonry));
            plinth.Segments=6;
            var frame=R(s.Add("Frame",Shape.Torus,centre,wide,wide,marble,Surface.Masonry,Aim(SX)));
            frame.Thickness=.17f;frame.Segments=6;
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                R(s.Ovoid($"Boss {i}",centre+new Vector3(0,wide*.5f*MathF.Cos(a),wide*.5f*MathF.Sin(a)),SX,.4f,.32f,glassGold*.8f,Surface.Bronze)).Lavish=i%2==1;
            }
            var pane=R(s.Add("Pane",Shape.Cylinder,centre,wide*.93f,.05f,glassGold,Surface.Plasma,Aim(SX)));
            pane.Segments=6;pane.EndAtDuration=true;pane.Duration=smash;pane.FadeOut=0;
            foreach(var (name,at,width,length) in new[]{("Copy body",centre-SZ*.22f,.7f,tall*.62f),("Copy head",centre+SZ*(tall*.28f),.44f,.46f)}){
                var copy=R(s.Ovoid(name,at+SX*(.1f*face),SZ,width,length,sky,Surface.Plasma,.5f));
                Brief(copy,.42f,smash-.42f);copy.FadeIn=.15f;copy.FadeOut=.04f;
            }
            Brief(s.Light("Reflection",centre+SX*(.12f*face),wide*.6f,sky,Surface.Corona,.3f),.42f,smash-.42f).FadeOut=.05f;
            Brief(s.Light("Shatter",centre,wide*1.5f,Rgb(1,.93f,.7f),Surface.Starburst,1),smash-.02f,.28f,.3f);
            for(int i=0;i<10;i++){
                float a=i*2.399963f,r=.2f+.1f*(i%4);
                var start=centre+new Vector3(0,wide*.4f*r*2*MathF.Cos(a),wide*.4f*r*2*MathF.Sin(a));
                var end=new Vector3(.5f+.4f*(i%4),1.3f*MathF.Cos(a),.12f);
                var shard=s.Add($"Shard {i}",Shape.FacetedBlade,default,.22f,.5f+.1f*(i%3),glassGold,Surface.Plasma,new(i*33,40,i*71));
                Arc(shard,start,end,.5f+.15f*(i%3),8);
                Brief(shard,smash+.008f*i,.46f+.04f*(i%3));shard.SwingDegrees=420;shard.Lavish=i%3==2;
            }
            float chest=Math.Min(1.3f,tall*.6f);
            for(int i=0;i<3;i++){
                var plate=s.Add($"Ward {i}",Shape.BevelBlock,default,.36f,.3f,ward,Surface.Runestone,new(i*40,25,i*60));
                Arc(plate,new(0,.25f*(i-1),chest),new(1.5f+.3f*i,1.1f*(i-1),.18f),1,8);
                Brief(plate,smash+.03f+.02f*i,.52f);plate.SwingDegrees=300;plate.Lavish=i==2;
                var spark=s.Light($"Ward light {i}",default,.7f,sky,Surface.Spark,.9f);
                spark.Path.AddRange(plate.Path);Brief(spark,plate.StartAt,plate.Duration);spark.Lavish=true;
            }
            Brief(s.Light("Stripped",new(0,0,chest),2.4f,sky,Surface.Starburst,.9f),smash,.26f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),3.2f,glassGold,Surface.Wave,.8f),smash,.45f,.2f);
            s.Lasts(smash+1.05f);
        }
        Quake(c,hit,.07f,.2f);
        return born+smash-.3f;
    }

    // ── Hive Oracle · Deep Trance · trance wheel ─────────────────────────────
    // A tall wheel painted with a spiral rises on a chitin stand before the
    // enemy and begins to turn. As it speeds up a ring draws in around each
    // foe and locks, and the wheel slows and sinks.
    float F52DeepTrance(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color violet=Rgb(.4f,.2f,.6f),cream=Rgb(.6f,.56f,.44f),amber=Rgb(.78f,.5f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),shut=hit-born;
        c.Beats(born+.5f,hit-.5f,hit+.12f,hit+1.15f);
        var dir=K9Dir(c);
        // The tall wheel hides whoever stands upstage of it. It takes the nearest place beside the lane, level
        // with its old seat, that has nobody behind it.
        var mid=c.Centre-dir*Math.Min(3.2f,c.Line.Length()*.42f);
        var seat=mid;
        float least=float.MaxValue;
        foreach(float shift in new[]{-3.4f,3.4f,-5f,5f}){
            var at=mid+new Vector3(shift,0,0);
            float hidden=Places.Values.Count(unit=>unit.Z<at.Z+.6f&&Math.Abs(unit.X-at.X)<2.4f)+.1f*Math.Abs(shift)+(shift>0?.2f:0);
            if(hidden<least){least=hidden;seat=at;}
        }
        seat=K9Open(seat,.9f,(seat-mid).Normalized());
        var s=c.Stage(born,seat,Heading(dir),1.25f);
        Ground(s,Vector3.Zero,3.2f,main,light,false,shut+1.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,4.3f,.05f,.4f,shut+.65f,.4f);
        Piece R(Piece p)=>On(p,rise);
        var axle=new Vector3(0,0,2.1f);
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Leg {side}",new(.4f,side*.95f,-.2f),axle+new Vector3(.34f,side*.12f,0),.22f,amber,Surface.Bark));
            R(s.Ovoid($"Foot {side}",new(.4f,side*.95f,.08f),SZ,.5f,.26f,amber,Surface.Bark));
        }
        R(s.Limb("Axle",axle-SX*.3f,axle+SX*.44f,.26f,amber,Surface.Bronze));
        var wheel=R(s.Hub("Wheel",axle));
        const float spin=.45f,top=15,ease=.6f;
        float gather=Math.Max(.1f,shut-spin);
        wheel.Animate=(p,t)=>{
            float a=t<spin?0:t<shut?.5f*top/gather*(t-spin)*(t-spin):
                .5f*top*gather+top*Math.Min(t-shut,ease)-.5f*top/ease*Math.Min(t-shut,ease)*Math.Min(t-shut,ease);
            p.Node.Basis=new Basis(SX,a);
        };
        Piece Wh(Piece p)=>On(p,wheel);
        var disc=Wh(s.Add("Disc",Shape.Cylinder,axle,3.1f,.14f,violet,Surface.Plasma,Aim(SX)));
        disc.Segments=28;
        var tyre=Wh(s.Add("Tyre",Shape.Torus,axle,3.1f,3.1f,amber,Surface.Bronze,Aim(SX)));
        tyre.Thickness=.06f;tyre.Segments=28;
        Wh(s.Add("Spiral front",Shape.Disc,axle-SX*.09f,2.9f,2.9f,cream,Surface.Accretion,new(0,0,90)));
        Wh(s.Add("Spiral back",Shape.Disc,axle+SX*.09f,2.9f,2.9f,cream,Surface.Accretion,new(0,0,-90)));
        Wh(s.Ovoid("Hub cap",axle-SX*.14f,SX,.4f,.24f,amber,Surface.Bronze));
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            Wh(s.Ovoid($"Stud {i}",axle+new Vector3(-.08f,1.42f*MathF.Cos(a),1.42f*MathF.Sin(a)),SX,.22f,.16f,cream,Surface.Ivory)).Lavish=i%2==1;
        }
        var lure=R(s.Light("Lure",axle-SX*.2f,3.6f,light,Surface.Corona,.5f));
        lure.StartAt=spin;lure.FadeIn=.4f;
        Brief(s.Light("Trance",axle-SX*.2f,6,light,Surface.Starburst,.9f),shut-.03f,.34f,.3f);
        Brief(s.Floor("Pull",new(0,0,.12f),7,main,Surface.Wave,.8f),shut-.5f,.5f,2.2f).GrowTo=.6f;
        s.Lasts(shut+1.2f);
        foreach(int m in c.Marks){
            float waist=Math.Min(1.2f,bodies.GetValueOrDefault(m,1.8f)*.5f);
            var r=c.Stage(born+shut-.55f,Places[m]);
            foreach(var (name,tint,surface,glow) in new (string,Color,Surface,float?)[]{("Band",violet,Surface.Bronze,null),("Band light",cream,Surface.Plasma,.4f)}){
                var band=r.Add(name,Shape.Torus,new(0,0,waist),1.5f,1.5f,tint,surface,default,glow);
                band.Thickness=.09f;band.Segments=24;band.GrowFrom=2.5f;band.Duration=.55f;band.FadeIn=.15f;
            }
            var mark=r.Floor("Spiral",new(0,0,.08f),3,cream,Surface.Accretion,.7f);
            mark.SpinDegreesPerSecond=-220;mark.GrowFrom=1.6f;mark.Duration=.55f;mark.FadeIn=.15f;
            Late(r.Add("Lock",Shape.BevelBlock,new(-.75f,0,waist),.3f,.36f,amber,Surface.Bronze),.53f);
            Brief(r.Light("Locked",new(-.75f,0,waist),2,light,Surface.Starburst,.95f),.53f,.26f,.3f);
            Brief(r.Floor("Ring",new(0,0,.1f),3.2f,main,Surface.Wave,.8f),.55f,.42f,.2f).Lavish=true;
            r.Lasts(1.4f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Quake(c,hit,.1f,.25f);
        return born+shut-.5f;
    }

    // ── Winged Battleguard · Lance Break · segmented lance ───────────────────
    // A lance of gold chitin segments locks out straight beside the thrust,
    // cracks the target's guard at its tip and collapses back into its segments.
    float F53LanceBreak(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.74f,.56f,.16f),amber=Rgb(.85f,.45f,.1f),blue=Rgb(.14f,.24f,.7f),plate=Rgb(.4f,.42f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),thrust=hit-born;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.25f,bodies.GetValueOrDefault(m,1.8f)*.6f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.04f,.03f,.02f),Surface.Veil,.5f).Blend=Blend.Alpha;
            var butt=new Vector3(-2.7f,.36f,chest);
            const int count=6;
            for(int i=0;i<count;i++){
                float width=.3f-.035f*i;
                Vector3 packed=butt+SX*(.07f*i),locked=butt+SX*(.42f*i);
                float[] beat=[0,thrust-.16f+.012f*i,thrust-.03f,thrust+.1f,thrust+.3f];
                var seg=s.Limb($"Segment {i}",locked,locked+SX*.46f,width,gold,Surface.Bronze,kind:i==count-1?Shape.Cone:Shape.Cylinder);
                seg.Path.AddRange([packed,packed,locked,locked,packed]);seg.PathAt.AddRange(beat);seg.FadeIn=.05f;
                var collar=s.Add($"Collar {i}",Shape.Torus,locked,width+.1f,width+.1f,amber,Surface.Bronze,Aim(SX));
                collar.Thickness=.22f;collar.Segments=12;collar.FadeIn=.05f;collar.Lavish=i%2==1;
                collar.Path.AddRange([packed,packed,locked,locked,packed]);collar.PathAt.AddRange(beat);
            }
            s.Ovoid("Butt cap",butt-SX*.06f,SX,.36f,.3f,amber,Surface.Bronze).FadeIn=.05f;
            var pennon=s.Add("Pennon",Shape.Rect,butt+new Vector3(.34f,0,.34f),.8f,.4f,blue,Surface.Feather);
            pennon.FadeIn=.05f;
            pennon.Animate=(p,t)=>p.Node.Rotation+=new Vector3(0,0,.12f*MathF.Sin(t*30));
            Brief(s.Light("Crack",new(-.1f,.2f,chest),2.2f,light,Surface.Starburst,.95f),thrust-.03f,.22f,.3f);
            for(int i=0;i<3;i++){
                float a=(i-1)*.9f;
                Brief(s.Streak($"Fracture {i}",new(-.1f,.2f,chest),new(.5f,.2f+.8f*MathF.Sin(a),chest+.8f*MathF.Cos(a)-.3f),.3f,i==1?light:main,.9f),thrust-.02f,.2f,.5f);
                var chip=s.Add($"Guard chip {i}",Shape.BevelBlock,default,.22f,.2f,plate,Surface.Runestone,new(i*50,20,i*70));
                Arc(chip,new(0,0,chest),new(.9f+.2f*i,.8f*(i-1),.1f),.7f,6);
                Brief(chip,thrust+.01f*i,.4f);chip.SwingDegrees=280;chip.Lavish=i>0;
            }
            Brief(s.Floor("Ring",new(0,0,.08f),2.4f,main,Surface.Wave,.8f),thrust,.36f,.2f);
            s.Lasts(thrust+.44f);
        }
        return hit;
    }

    // ── Winged Battleguard · Herald Call · herald trumpets ───────────────────
    // Two long gold trumpets hung with wing-membrane pennons rise crossed on a
    // post upstage of the party. They swing apart, sound together and a chevron
    // lands on each ally.
    float F53HeraldCall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.78f,.6f,.18f),blue=Rgb(.14f,.22f,.68f),rose=Rgb(.8f,.42f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),sound=hit-born-.12f;
        c.Beats(born+.45f,hit-.18f,hit+.1f,hit+1.05f);
        var seat=K9Open(c.Centre+new Vector3(.3f,0,-2.4f),1.3f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(c.Facing),1.1f);
        Ground(s,Vector3.Zero,2.4f,main,light,false,sound+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,4.6f,.05f,.36f,sound+.6f,.38f);
        Piece R(Piece p)=>On(p,rise);
        var pivot=new Vector3(0,0,1.35f);
        R(s.Limb("Post",new(0,0,-.3f),pivot,.26f,blue,Surface.Bronze));
        R(s.Ovoid("Knuckle",pivot,SZ,.44f,.44f,gold,Surface.Bronze));
        for(int side=-1;side<=1;side+=2){
            var foot=pivot+SX*(.1f*side);
            float apart=-side*48;
            var horn=R(s.Hub($"Trumpet {side}",foot));
            horn.Hinge=SX;
            horn.Turn.AddRange([(0,side*20),(sound-.24f,side*20),(sound-.05f,apart),(sound+.36f,apart+side*4),(sound+.6f,side*10)]);
            Piece T(Piece p)=>On(p,horn);
            T(s.Limb($"Tube {side}",foot,foot+SZ*2.3f,.1f,gold,Surface.Bronze));
            T(s.Limb($"Bell {side}",foot+SZ*3,foot+SZ*2.2f,.74f,gold,Surface.Bronze,kind:Shape.Cone));
            T(s.Ovoid($"Mouthpiece {side}",foot+SZ*.1f,SZ,.2f,.26f,gold*.8f,Surface.Bronze));
            var band=T(s.Add($"Band {side}",Shape.Torus,foot+SZ*1.9f,.2f,.2f,blue,Surface.Bronze));
            band.Thickness=.3f;band.Segments=12;
            var pennon=T(s.Add($"Pennon {side}",Shape.Rect,foot+new Vector3(0,side*.36f,1.45f),.64f,.84f,rose,Surface.Feather,new(180,0,90)));
            pennon.StartAt=.12f;pennon.FadeIn=.15f;
            T(s.Limb($"Pennon rod {side}",foot+SZ*1.86f,foot+new Vector3(0,side*.66f,1.86f),.05f,blue,Surface.Bronze));
            // Where the mouth of the bell is once the trumpets have swung apart.
            float lean=Mathf.DegToRad(apart);
            var aim=new Vector3(0,-MathF.Sin(lean),MathF.Cos(lean));
            var mouth=foot+aim*3;
            for(int i=0;i<3;i++){
                var note=s.Add($"Note {side}/{i}",Shape.Torus,mouth,.8f,.8f,i==1?light:gold,Surface.Plain,Aim(aim),.55f);
                note.Thickness=.06f;note.Segments=24;
                Brief(note,sound+.08f*i,.5f,.5f);note.GrowTo=2.4f+.4f*i;note.Travel=aim*(1.2f+.3f*i);note.Lavish=i==2;
            }
            Brief(s.Light($"Fanfare {side}",mouth,2.6f,light,Surface.Starburst,.9f),sound-.02f,.3f,.3f);
        }
        s.Lasts(sound+1.1f);
        foreach(int m in c.Marks)F51Chevron(c,m,hit-.22f,gold,light);
        return born+sound-.1f;
    }

    // ── Winged Battleguard · Wing Slam · forewing paddle ─────────────────────
    // As the blow lands a great hard forewing sweeps over flat like a paddle
    // and slaps the target into the floor. The flagstone under it shatters into
    // a rosette and the wing lifts away.
    float F53WingSlam(Casting c)
    {
        Color main=c.Main,light=c.Light;
        // The camera sees the wing's underside for most of the swing. Dark blue there made it a dark slab, so the
        // underside is a duller gold, and the wing swings at chest height, under the target's name plate.
        Color gold=Rgb(.74f,.56f,.16f),vein=Rgb(.9f,.42f,.08f),shadow=Rgb(.56f,.4f,.14f),stone=Rgb(.36f,.34f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),slap=hit-born;
        foreach(int m in c.Marks){
            float head=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.8f,1,1.7f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),3.2f,Rgb(.04f,.03f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var root=new Vector3(.2f,2.1f,Math.Min(head,1.25f));
            var wing=s.Hub("Wing",root);
            // Swung over the top the wing stood as a column out of the frame. On this leaning axis it waits low
            // beside the attacker, sweeps round nearly flat and dips onto the target.
            wing.Hinge=new Vector3(.34f,0,.94f);wing.Turn.AddRange([(0,-104),(slap-.17f,-110),(slap,7),(slap+.07f,2),(slap+.2f,2),(slap+.5f,-104)]);
            wing.GrowFrom=.2f;wing.Duration=.16f;
            Piece G(Piece p)=>On(p,wing);
            G(s.Ovoid("Shoulder",root,SX,.5f,.6f,gold,Surface.Bronze));
            for(int k=0;k<4;k++){
                var centre=root+new Vector3(.05f*k,-(.55f+.85f*k),0);
                float across=1.75f-.24f*k;
                var top=G(s.Add($"Plate {k}",Shape.Cylinder,centre,across,.18f,gold,Surface.Bronze));
                top.Segments=18;top.StartAt=.02f*k;
                var under=G(s.Add($"Under {k}",Shape.Cylinder,centre-SZ*.09f,across*.9f,.06f,shadow,Surface.Plasma));
                under.Segments=18;under.StartAt=.02f*k;
                if(k==0)continue;
                for(int side=-1;side<=1;side+=2){
                    var branch=G(s.Limb($"Vein {k}/{side}",centre+SZ*.08f,centre+new Vector3(side*across*.42f,-.3f,.08f),.07f,vein,Surface.Bronze));
                    branch.StartAt=.02f*k;branch.Lavish=k%2==0;
                }
            }
            G(s.Limb("Rib",root+SZ*.09f,root+new Vector3(.15f,-3.5f,.09f),.14f,vein,Surface.Bronze));
            var wind=G(s.Streak("Sweep",root+new Vector3(0,-.4f,.5f),root+new Vector3(0,-3.4f,.5f),1.6f,light,.6f));
            wind.StartAt=slap-.17f;wind.EndAtDuration=true;wind.Duration=.2f;wind.FadeOut=.08f;
            // The flagstone breaks into a rosette of tilted wedges.
            Brief(s.Floor("Rosette",new(0,0,.09f),3.4f,light,Surface.Fracture,1),slap,.8f);
            Brief(s.Floor("Ring",new(0,0,.12f),4,main,Surface.Wave,.85f),slap,.45f,.15f);
            Brief(s.Light("Slap",new(0,0,.8f),3,light,Surface.Starburst,.95f),slap-.02f,.26f,.3f);
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.2f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var flag=s.Limb($"Flag {i}",radial*.5f-SZ*.05f,radial*1.25f+SZ*(.34f+.08f*(i%2)),.5f,i%2==0?stone:stone*.8f,Surface.Masonry);
                flag.Segments=6;flag.StartAt=slap+.01f*i;flag.Sizes.AddRange([(0,.2f),(.08f,1)]);flag.Lavish=i%2==1;
            }
            for(int i=0;i<3;i++){
                var dust=s.Light($"Dust {i}",new(1.1f*MathF.Cos(i*2.1f),1.1f*MathF.Sin(i*2.1f),.35f),1.8f,Rgb(.5f,.46f,.44f),Surface.Smoke,.45f);
                Brief(dust,slap+.03f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i==1;
            }
            s.Lasts(slap+.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.2f,0,.7f,24,true);
        Quake(c,hit,.1f,.25f);
        return hit;
    }

    // ── Winged Battleguard · Hive Shield · lamellar curtain ──────────────────
    // A curtain of overlapping gold slats, each tipped with a small wing, drops
    // from above onto the enemy line. It rolls itself up, crosses to the party
    // and unrolls in front of them as a guard.
    float F53HiveShield(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slat=Rgb(.78f,.6f,.18f),lacing=Rgb(.7f,.1f,.14f),tip=Rgb(.16f,.3f,.8f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.05f),land=hit-born;
        c.Beats(born+.45f,hit-.24f,hit+.12f,hit+1.9f);
        var dir=K9Dir(c);
        float half=Math.Clamp(c.Spread*.8f,1.6f,3.4f),gap=Math.Max(2.5f,new Vector2(c.Line.X,c.Line.Z).Length()-1.8f);
        int count=Math.Clamp((int)(half*4),6,13);
        const float tall=2.6f,hang=5.4f;
        float rollAt=land+.18f,arrive=rollAt+.67f;
        var s=c.Stage(born,c.Centre,Heading(dir));
        var warn=s.Floor("Shadow",new(0,0,.05f),half*2.3f,Rgb(.03f,.03f,.05f),Surface.Veil,.6f);
        warn.Blend=Blend.Alpha;warn.FadeIn=.3f;
        var drop=s.Hub("Curtain",default);
        drop.Path.AddRange([SZ*(hang+2),SZ*hang,SZ*hang,Vector3.Zero]);drop.PathAt.AddRange([0,.3f,land-.2f,land]);
        Piece D(Piece p)=>On(p,drop);
        var rail=D(s.Limb("Rail",new(0,-half-.2f,tall),new(0,half+.2f,tall),.16f,slat,Surface.Bronze));
        rail.EndAtDuration=true;rail.Duration=rollAt+.22f;
        for(int side=-1;side<=1;side+=2){
            var knob=D(s.Ovoid($"Finial {side}",new(0,side*(half+.3f),tall),SY,.3f,.34f,tip,Surface.Plasma));
            knob.EndAtDuration=true;knob.Duration=rollAt+.22f;
        }
        for(int i=0;i<count;i++){
            float y=-half+(i+.5f)*(2*half/count),wait=.03f*i;
            var card=D(K9Card(s,$"Slat {i}",new(0,y,tall),.58f,tall,slat,Surface.Plank,new(180,0,90)));
            card.StartAt=wait;card.Sizes.AddRange([(0,.1f),(.2f,1),(rollAt-wait,1),(rollAt+.2f-wait,.06f)]);
            card.EndAtDuration=true;card.Duration=rollAt+.22f-wait;card.FadeOut=.05f;
            var wingTip=D(K9Card(s,$"Wing tip {i}",new(-.03f,y,.5f),.5f,.62f,tip,Surface.Feather,new(180,0,90)));
            wingTip.StartAt=wait+.15f;wingTip.EndAtDuration=true;wingTip.Duration=rollAt-wait-.15f;wingTip.FadeOut=.05f;wingTip.Lavish=i%2==1;
        }
        for(int k=1;k<=2;k++){
            var cord=D(s.Limb($"Lacing {k}",new(-.04f,-half,tall*k/3f),new(-.04f,half,tall*k/3f),.07f,lacing,Surface.Plasma));
            cord.StartAt=.2f;cord.EndAtDuration=true;cord.Duration=rollAt-.2f+.06f*k;
        }
        Brief(s.Floor("Slam ring",new(0,0,.12f),half*3,main,Surface.Wave,.9f),land,.5f,.2f);
        Brief(s.Light("Slam",new(0,0,1),half*2.2f,light,Surface.Starburst,.95f),land-.02f,.3f,.3f);
        for(int i=0;i<4;i++){
            var dust=s.Light($"Dust {i}",new(.3f,-half+i*half*.66f,.4f),2.2f,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
            Brief(dust,land+.03f*i,.8f,.5f);dust.Travel=SZ*.9f;dust.Lavish=i%2==1;
        }
        // The roll climbs the curtain as it winds, then crosses to the party.
        var low=new Vector3(0,0,.3f);
        var roll=s.Hub("Roll",low);
        roll.StartAt=rollAt;
        roll.Path.AddRange([low,new(0,0,tall),new(-gap*.5f,0,1.7f),new(-gap,0,tall*.62f+.2f)]);roll.PathAt.AddRange([0,.2f,.45f,.67f]);
        roll.Sizes.AddRange([(0,.3f),(.2f,1),(.67f,1),(.92f,.25f)]);
        roll.EndAtDuration=true;roll.Duration=.95f;
        Piece Ro(Piece p){On(p,roll);p.EndAtDuration=true;p.Duration=.95f;return p;}
        Ro(s.Limb("Bolt",low-SY*half,low+SY*half,.52f,slat,Surface.Bronze));
        for(int k=-1;k<=1;k++){
            var wrap=Ro(s.Add($"Wrap {k}",Shape.Torus,low+SY*(half*.6f*k),.56f,.56f,lacing,Surface.Plasma,Aim(SY)));
            wrap.Thickness=.16f;wrap.Segments=14;
        }
        for(int side=-1;side<=1;side+=2)Ro(s.Ovoid($"Roll end {side}",low+SY*(side*(half+.08f)),SY,.4f,.3f,tip,Surface.Plasma));
        var trail=Ro(s.Streak("Roll wake",low+SX*1.6f,low,.9f,light,.5f));
        trail.StartAt=rollAt+.2f;trail.Duration=.47f;trail.FadeOut=.1f;
        s.Lasts(land+1.15f);

        // It unrolls before the party and stands as their guard.
        float lower=tall*.62f,width=Math.Min(half,2.4f);
        int fewer=Math.Clamp((int)(width*4),6,10);
        var guard=c.Stage(born+arrive,c.Centre-dir*gap,Heading(dir));
        guard.Limb("Guard rail",new(0,-width-.2f,lower+.2f),new(0,width+.2f,lower+.2f),.16f,slat,Surface.Bronze).FadeIn=.08f;
        for(int side=-1;side<=1;side+=2)guard.Ovoid($"Guard finial {side}",new(0,side*(width+.3f),lower+.2f),SY,.3f,.34f,tip,Surface.Plasma).FadeIn=.08f;
        for(int i=0;i<fewer;i++){
            float y=-width+(i+.5f)*(2*width/fewer);
            var card=K9Card(guard,$"Guard slat {i}",new(0,y,lower+.2f),.58f,lower,slat,Surface.Plank,new(180,0,90));
            card.StartAt=.02f*i;card.Sizes.AddRange([(0,.06f),(.22f,1)]);card.FadeOut=.2f;
            var wingTip=K9Card(guard,$"Guard wing {i}",new(-.03f,y,.5f),.5f,.62f,tip,Surface.Feather,new(180,0,90));
            wingTip.StartAt=.22f+.02f*i;wingTip.FadeIn=.1f;wingTip.FadeOut=.2f;wingTip.Lavish=i%2==1;
        }
        guard.Limb("Guard lacing",new(-.04f,-width,lower*.6f),new(-.04f,width,lower*.6f),.07f,lacing,Surface.Plasma).StartAt=.2f;
        Brief(guard.Floor("Ward",new(-.6f,0,.08f),width*2.6f,light,Surface.Wave,.8f),.24f,.6f,.4f);
        Brief(guard.Light("Guarded",new(0,0,lower*.6f),width*1.6f,light,Surface.Corona,.5f),.2f,.6f,.5f);
        guard.Lasts(1.05f);

        var ground=c.Stage(hit,c.Centre,Heading(dir),c.Spread/3.2f);
        Fissures(ground,main,light);
        ground.Lasts(1.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,hit,.16f,.35f);
        return born+land-.3f;
    }

    // ── Winged Battleguard · Queen Blade · jeweled estoc (Dark) ──────────────
    // A black ceremonial blade hangs point-down above the target inside a ring
    // of wine-red jewels. Fel green lightning jumps from jewel to jewel round
    // the ring, and the blade drops straight through like a plumb line and
    // stands in the floor.
    float F53QueenBlade(Casting c)
    {
        c.Tone=null;
        // Pure black lost its shape on the grass: the blade is a dark violet with a fel green light along its edges.
        Color obsidian=Rgb(.36f,.24f,.58f),sheen=Rgb(.6f,.5f,.8f),wine=Rgb(.7f,.1f,.24f),fel=Rgb(.45f,1,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),fall=hit-born;
        foreach(int m in c.Marks){
            float size=c.Who.Enemy?.82f:1,body=bodies.GetValueOrDefault(m,1.8f)/size,over=body+.35f;
            // Over an enemy there is no headroom, so the estoc hangs beside the target, a step to screen right and
            // toward the camera, with its pommel under three units, and its ring of jewels circles the blade there.
            // It plunges into the floor at the target's feet. Over a party target it hangs overhead as designed.
            bool low=!c.Who.Enemy;
            var s=c.Stage(born,Places[m],0,size);
            const float length=1.85f;
            float around=low?1:1.3f;
            s.Floor("Obsidian stain",new(0,0,.05f),3.6f,Rgb(.02f,.01f,.03f),Surface.Veil,.75f).Blend=Blend.Alpha;
            var court=s.Floor("Court ring",new(0,0,.08f),3.4f,wine,Surface.Sundial,.8f);
            court.FadeIn=.2f;court.SpinDegreesPerSecond=30;
            var hung=low?new Vector3(.95f,-.55f,2.38f):new Vector3(0,0,over+length);
            var planted=low?new Vector3(.55f,-.3f,length-.35f):new Vector3(0,0,length-.35f);
            var hoop=low?new Vector3(hung.X,hung.Y,1.45f):new Vector3(0,0,over+.9f);
            // It grows into place where it hangs. Coming down from higher counted against the frame fit.
            var blade=s.Hub("Estoc",hung);
            blade.Path.AddRange([hung,hung,planted,planted,planted-SZ*(length+1)]);
            blade.PathAt.AddRange([0,fall-.1f,fall,fall+.6f,fall+.9f]);
            blade.Sizes.AddRange([(0,.15f),(.28f,1)]);
            Piece B(Piece p)=>On(p,blade);
            B(s.Streak("Edge light",hung+SZ*.05f,hung-SZ*(length+.1f),.9f,fel,.55f));
            B(s.Limb("Blade",hung,hung-SZ*length,.5f,obsidian,Surface.Plasma,kind:Shape.FacetedBlade));
            B(s.Limb("Fuller",hung-SZ*.1f,hung-SZ*(length-.3f),.22f,sheen,Surface.Plasma,.6f));
            B(s.Limb("Quillon",hung-SX*.7f,hung+SX*.7f,.18f,sheen,Surface.Bronze));
            for(int side=-1;side<=1;side+=2)B(s.Ovoid($"Quillon jewel {side}",hung+SX*(.78f*side),SX,.3f,.34f,wine,Surface.Plasma));
            B(s.Limb("Grip",hung,hung+SZ*.4f,.16f,obsidian,Surface.Plasma));
            B(s.Ovoid("Pommel",hung+SZ*.48f,SZ,.32f,.32f,wine,Surface.Plasma));
            B(s.Light("Pommel light",hung+SZ*.48f,.9f,fel,Surface.Spark,.8f));
            const int jewels=7;
            var ring=new Vector3[jewels];
            for(int i=0;i<jewels;i++){
                float a=i*MathF.Tau/jewels;
                ring[i]=hoop+new Vector3(around*MathF.Cos(a),around*MathF.Sin(a),0);
            }
            for(int i=0;i<jewels;i++){
                var gem=s.Ovoid($"Jewel {i}",ring[i],SZ,.5f,.6f,wine,Surface.Plasma);
                gem.StartAt=.04f*i;gem.Sizes.AddRange([(0,.1f),(.1f,1),(fall-.04f*i,1),(fall+.06f-.04f*i,1.5f),(fall+.2f-.04f*i,1)]);
                gem.EndAtDuration=true;gem.Duration=fall+.5f-.04f*i;gem.FadeOut=.1f;
                var mount=s.Add($"Setting {i}",Shape.Torus,ring[i],.62f,.62f,sheen,Surface.Bronze);
                mount.Thickness=.24f;mount.Segments=10;mount.StartAt=.04f*i;mount.EndAtDuration=true;mount.Duration=fall+.5f-.04f*i;mount.Lavish=i%2==1;
                var next=ring[(i+1)%jewels];
                foreach(var (lap,start,lasts) in new[]{(0,.32f+.05f*i,.16f),(1,fall-.22f+.025f*i,.12f)}){
                    var bolt=s.Streak($"Lightning {lap}/{i}",ring[i],next,.5f,fel,.95f);
                    Brief(bolt,start,lasts);bolt.FlashEvery=.05f;bolt.FlashOn=.032f;bolt.JitterDegrees=18;bolt.Lavish=lap==0&&i%2==1;
                }
                Brief(s.Light($"Jewel flare {i}",ring[i],1.5f,fel,Surface.Starburst,.9f),fall-.03f,.24f,.3f).Lavish=i%2==1;
            }
            Brief(s.Streak("Plumb line",hung+SZ*.6f,planted with{Z=.2f},.7f,fel,.9f),fall-.07f,.26f,.5f);
            Brief(s.Floor("Fel crack",new(0,0,.1f),3.6f,fel,Surface.Fracture,1),fall,.95f);
            Brief(s.Floor("Wine ring",new(0,0,.13f),4.4f,wine,Surface.Wave,.9f),fall,.5f,.15f);
            Brief(s.Light("Pierced",new(0,0,1),3.4f,fel,Surface.Starburst,1),fall-.02f,.3f,.3f);
            for(int i=0;i<3;i++){
                var wisp=s.Light($"Fel wisp {i}",new(.7f*MathF.Cos(i*2.1f),.7f*MathF.Sin(i*2.1f),.5f),1.2f,fel,Surface.Flame,.8f);
                Brief(wisp,fall+.05f*i,.7f,.5f);wisp.Travel=SZ*.8f;wisp.Lavish=i>0;
            }
            s.Lasts(fall+.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        Quake(c,hit,.15f,.3f);
        return hit;
    }
}
