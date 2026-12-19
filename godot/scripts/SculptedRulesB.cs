using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Alternate signatures shared by rule: every family and element that has the
// rule casts the same piece. The object keeps its own colours and only its
// light takes the element. Bastion, Haven and Renew follow the Workshop's
// Rampart, Wellspring and Heartwood. Times are 1x turn seconds.
public partial class Valley
{
    static Sculptor[] RulesBTable()=>[
        new("rule:Meteor","meteor",(v,c)=>v.SculptMeteor(c),.3f),
        new("rule:Bastion","keep",(v,c)=>v.SculptBastion(c),.2f),
        new("rule:Haven","totem",(v,c)=>v.SculptHaven(c),0),
        new("rule:Revive","phoenix",(v,c)=>v.SculptRevive(c),0),
        new("rule:Renew","tree",(v,c)=>v.SculptRenew(c),0)];

    // A masked card in the Workshop draws this much larger than its nominal size.
    const float RulesBCard=1.67f;

    // ── Meteor · meteor ──────────────────────────────────────────────────────
    // A craggy burning rock forms high on the caster's side and hangs while a
    // warning ring tightens under the enemy line. It falls at an angle, breaks
    // the floor and stays half buried and smoking before it crumbles.
    float SculptMeteor(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.2f,.17f,.16f),crust=Rgb(.33f,.28f,.25f),soot=Rgb(.11f,.09f,.09f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,fall=Math.Max(.3f,land-.34f);
        c.Beats(formed:born+Math.Min(.45f,fall*.6f),act:born+fall,settle:hit+.12f,end:hit+1.35f);
        var dir=c.Line.LengthSquared()>.01f?c.Line.Normalized():c.Facing;
        const float size=1.2f;
        float crumble=land+.5f;

        var sky=c.Stage(born,Vector3.Zero);
        var high=W(c.Centre-dir*4.6f+Vector3.Up*6.3f);
        var rest=W(c.Centre)+SZ*(.45f*size);
        var back=(high-rest).Normalized();
        // The carrier holds the fall line. The rock tumbles inside it until it lands.
        var carrier=sky.Hub("Meteor fall",high);
        carrier.Path.AddRange([high,high,rest,rest]);
        carrier.PathAt.AddRange([0,fall,land,land+.1f]);
        carrier.GrowFrom=.12f;carrier.Duration=.42f;
        carrier.Animate=(p,t)=>{if(t<fall)p.Node.Position+=SZ*(.12f*MathF.Sin(t*5.5f));};
        var tumble=On(sky.Hub("Meteor tumble",high),carrier);
        var spin=new Vector3(.3f,1,.2f).Normalized();
        tumble.Animate=(p,t)=>p.Node.Basis=new Basis(spin,Mathf.DegToRad(120*Math.Min(t,land)));
        Piece Rock(Piece p){On(p,tumble);p.EndAtDuration=true;p.Duration=crumble-p.StartAt;p.FadeOut=0;return p;}
        Rock(sky.Ovoid("Meteor core",high,new(1,.3f,.2f),1.7f*size,1.5f*size,soot,Surface.Runestone));
        for(int k=0;k<5;k++){
            var offset=new Vector3(.26f*MathF.Cos(k*1.9f),.24f*MathF.Sin(k*2.3f),.2f*MathF.Cos(k*1.3f+1))*size;
            var facet=sky.Add($"Meteor facet {k}",Shape.BevelBlock,high+offset,1.36f*size,1.02f*size,k%2==0?rock:crust,Surface.Runestone,
                new(k*47,20+k*31,k*73));
            facet.StartAt=.03f*k;Rock(facet);
            var crag=new Vector3(MathF.Cos(k*2.4f)*MathF.Cos(k*.9f),MathF.Sin(k*2.4f)*MathF.Cos(k*.9f),MathF.Sin(k*.9f));
            var horn=sky.Limb($"Meteor crag {k}",high+crag*(.45f*size),high+crag*(1.22f*size),.6f*size,crust,Surface.Runestone,kind:Shape.Cone);
            horn.Segments=6;horn.StartAt=.04f*k+.05f;Rock(horn);
        }
        Rock(sky.Ovoid("Meteor seams",high,new(1,.3f,.2f),1.86f*size,1.66f*size,main,Surface.Plasma,.36f)).UvScroll=new(.3f,.14f);
        var heat=Rock(sky.Light("Meteor heat",high,3.6f*size,main,Surface.Corona,.7f));
        heat.Sparks=(light,40,2,1.7f);
        Rock(sky.Light("Meteor glare",high,2*size,light,Surface.Spark,.5f));
        // Fire licks upward while it hangs, then streams out behind the fall.
        for(int i=0;i<3;i++){
            var lick=On(sky.Light($"Meteor lick {i}",high+SZ*((.9f+.5f*i)*size),(1.9f-.3f*i)*size,i==0?light:main,Surface.Flame,.9f),carrier);
            lick.StartAt=.15f+.06f*i;lick.EndAtDuration=true;lick.Duration=Math.Max(.05f,fall-lick.StartAt);lick.FadeOut=.08f;
            lick.FlashEvery=.3f;lick.FlashOn=.21f;
            var side=back.Cross(SZ).Normalized()*(.3f*(i-1));
            var tail=On(sky.Streak($"Meteor tail {i}",high+back*((5.8f-i)*size)+side,high+back*(.3f*size),(2.3f-.55f*i)*size,
                i==0?main:i==1?light:Colors.White.Lerp(light,.4f),.88f),carrier);
            tail.StartAt=fall+.02f;tail.FadeIn=.08f;tail.EndAtDuration=true;tail.Duration=land+.14f-tail.StartAt;tail.FadeOut=.1f;
        }
        for(int i=0;i<3;i++){
            var smoke=sky.Light($"Meteor smoke {i}",rest+SZ*.6f,(2.2f+.4f*i)*size,Rgb(.1f,.08f,.08f),Surface.Smoke,.7f);
            smoke.Blend=Blend.Alpha;Brief(smoke,land+.05f+.14f*i,.95f,.5f);smoke.Travel=new Vector3(0,0,2.4f)+back*.5f;smoke.Lavish=i==1;
        }
        // It crumbles where it lies.
        Brief(sky.Light("Meteor break",rest,3.2f*size,light,Surface.Starburst,.9f),crumble-.02f,.26f,.4f);
        for(int i=0;i<8;i++){
            float a=i*2.399963f,far=(.9f+.3f*(i%3))*size;
            var chunk=sky.Add($"Meteor chunk {i}",Shape.BevelBlock,default,(.5f+.1f*(i%3))*size,(.42f+.08f*(i%2))*size,i%2==0?rock:crust,
                Surface.Runestone,new(i*40,25,i*77));
            Arc(chunk,rest,rest+new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),-.3f*size),.5f+.15f*(i%3),8);
            Brief(chunk,crumble+.01f*i,.5f+.04f*(i%3));chunk.FadeOut=.12f;chunk.SwingDegrees=200;chunk.Lavish=i>4;
        }
        sky.Lasts(crumble+.6f);

        // The warning: its shadow and a toothed ring close in under the line.
        float reach=c.Spread/3.2f;
        var mark=c.Stage(born,c.Centre,Heading(dir),reach);
        var shadow=mark.Floor("Meteor shadow",new(0,0,.05f),5.4f,Rgb(.02f,.015f,.015f),Surface.Veil,.75f);
        shadow.Blend=Blend.Alpha;Brief(shadow,0,land,.2f);shadow.FadeOut=.06f;
        var warn=mark.Floor("Meteor warning",new(0,0,.09f),7.2f,main,Surface.Sundial,.85f);
        Brief(warn,0,land,1.5f);warn.FadeIn=.15f;warn.FadeOut=.08f;warn.SpinDegreesPerSecond=70;
        var dread=mark.Floor("Meteor dread",new(0,0,.07f),5.6f,main*.6f,Surface.Stud,.4f);
        Brief(dread,0,land,.3f);dread.FadeIn=.2f;dread.FadeOut=.08f;
        for(int i=0;i<3&&.12f+.3f*i<land-.3f;i++)
            Brief(mark.Floor($"Meteor pulse {i}",new(0,0,.1f),6,light,Surface.Wave,.7f),.12f+.3f*i,.36f,1.45f).Lavish=i==1;
        mark.Lasts(land+.05f);

        // The landing: broken floor, a thrown-up crater rim that settles, fire around it.
        var ground=c.Stage(hit,c.Centre,Heading(dir),reach);
        Fissures(ground,main,light);
        Brief(ground.Light("Meteor nova",new(0,0,1),9,light,Surface.Starburst,1),0,.42f,.35f);
        for(int i=0;i<10;i++){
            float a=MathF.Tau*i/10+.2f,tall=.55f+.16f*(i%3);
            var foot=new Vector3(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),-.1f);
            var rim=ground.Limb($"Meteor rim {i}",foot,foot+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),tall),.74f,i%2==0?rock:soot*1.5f,Surface.Runestone,kind:Shape.Cone);
            rim.Segments=6;rim.Lavish=i%3==2;
            rim.Path.AddRange([foot-SZ*.95f,foot,foot,foot-SZ*1.05f]);
            rim.PathAt.AddRange([.01f*i,.1f+.01f*i,.95f,1.22f]);
        }
        for(int i=0;i<5;i++){
            float a=MathF.Tau*i/5+.5f;
            var fire=ground.Light($"Meteor fire {i}",new(1.9f*MathF.Cos(a),1.9f*MathF.Sin(a),.85f),1.9f,i%2==0?main:light,Surface.Flame,.9f);
            Brief(fire,.02f*i,.85f,.4f);fire.Lavish=i%2==1;
        }
        ground.Lasts(1.3f);
        foreach(int m in c.Marks){
            var burn=c.Stage(hit,Places[m]);
            Brief(burn.Light("Meteor blast",new(0,0,1),3,light,Surface.Starburst,.95f),.03f,.3f,.3f);
            Brief(burn.Floor("Meteor burn",new(0,0,.11f),3.2f,main,Surface.Fracture,.95f),.03f,1);
            Brief(burn.Light("Meteor flame",new(0,0,.9f),1.7f,light,Surface.Flame,.9f),.05f,.7f,.5f).Lavish=true;
            var ash=burn.Light("Meteor ash",new(0,0,.5f),2.4f,Rgb(.4f,.34f,.32f),Surface.Smoke,.5f);
            Brief(ash,.05f,.85f,.5f);ash.Travel=SZ*1.1f;ash.Lavish=true;
            burn.Lasts(1.05f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.55f,7);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,60,true);
        Quake(c,born+fall,.06f,.3f);
        return born+fall;
    }

    // ── Bastion · keep ───────────────────────────────────────────────────────
    // After the Workshop's Rampart. A ring wall and four towers rise around the
    // enemy line, stand lit, and a portcullis drops inside and bites the ground.
    // The whole keep sinks back into its footing.
    float SculptBastion(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.66f,.64f,.6f).Lerp(main,.1f),slate=main.Lerp(Rgb(.1f,.12f,.2f),.5f),iron=Rgb(.24f,.26f,.32f);
        var dustTint=main.Lerp(Rgb(.62f,.58f,.52f),.8f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),clang=hit-born,drop=Math.Max(.2f,clang-.19f);
        // The Workshop raises the walls in about 0.85 s. Keep that unless the turn is shorter.
        float pace=Math.Min(1,drop/.95f);
        float stand=clang+.6f,sunk=stand+.4f;
        c.Beats(formed:born+.85f*pace,act:born+drop,settle:hit+.1f,end:hit+1.35f);
        const float ring=2.4f;
        var s=c.Stage(born,c.Centre,Heading(c.Line),Math.Max(1,c.Spread/2.5f));
        Ground(s,Vector3.Zero,5.4f,main,light,false,sunk+.3f);
        var seal=s.Floor("Ward seal",new(0,0,.1f),9.4f,main,Surface.Sundial,.8f);
        seal.FadeIn=.15f;seal.SpinDegreesPerSecond=16;
        var keep=s.Hub("Keep",default);
        keep.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*5.4f]);
        keep.PathAt.AddRange([0,stand,sunk]);
        for(int i=0;i<8;i++){
            float a=MathF.Tau*i/8,b=a+MathF.Tau/16;
            var low=s.Add($"Footing stone {i}",Shape.BevelBlock,new(ring*MathF.Cos(a),ring*MathF.Sin(a),.43f),1.9f,.86f,stone,Surface.Runestone,
                new(0,0,Mathf.RadToDeg(a)+90));
            Sculpt.Arrive(low,-SZ*1.5f,.02f*i*pace,.2f);On(low,keep);
            var wall=s.Add($"Wall stone {i}",Shape.BevelBlock,new(ring*MathF.Cos(b),ring*MathF.Sin(b),1.26f),1.9f,.82f,stone*.93f,Surface.Runestone,
                new(0,0,Mathf.RadToDeg(b)+90));
            Sculpt.Arrive(wall,-SZ*2.3f,(.1f+.02f*i)*pace,.2f);On(wall,keep);
            var dust=s.Light($"Keep dust {i}",new((ring+.4f)*MathF.Cos(a),(ring+.4f)*MathF.Sin(a),.4f),2,dustTint,Surface.Smoke,.5f);
            Brief(dust,.02f*i*pace,.9f,.5f);dust.Travel=SZ*.9f;dust.Lavish=i%2==1;
        }
        for(int i=0;i<16;i++){
            float a=MathF.Tau*(i+.5f)/16;
            var merlon=s.Add($"Merlon {i}",Shape.BevelBlock,new(ring*MathF.Cos(a),ring*MathF.Sin(a),1.9f),.5f,.5f,stone,Surface.Runestone,
                new(0,0,Mathf.RadToDeg(a)+90));
            Sculpt.Arrive(merlon,-SZ*2.9f,(.2f+.012f*i)*pace,.19f);On(merlon,keep);
        }
        for(int k=0;k<4;k++){
            float a=MathF.Tau*(k+.5f)/4,start=(.3f+.05f*k)*pace,deg=Mathf.RadToDeg(a);
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var foot=radial*(ring+.18f);
            var tower=s.Hub($"Tower {k}",foot);
            Sculpt.Arrive(tower,-SZ*3.6f,start,.26f);On(tower,keep);
            var shaft=On(s.Add($"Tower shaft {k}",Shape.Cylinder,foot+SZ*1.6f,1.3f,3.2f,stone*1.04f,Surface.Masonry,new(0,0,deg)),tower);
            shaft.Segments=18;
            var parapet=On(s.Add($"Parapet {k}",Shape.Torus,foot+SZ*3.2f,1.48f,1.48f,stone,Surface.Runestone),tower);
            parapet.Thickness=.13f;parapet.Segments=18;
            On(s.Add($"Roof {k}",Shape.Cone,foot+SZ*3.84f,1.66f,1.28f,slate,Surface.Runestone),tower).Segments=8;
            On(s.Ovoid($"Finial {k}",foot+SZ*4.52f,SZ,.22f,.3f,light,Surface.Runestone),tower);
            var pole=foot+SZ*4.5f;
            On(s.Limb($"Staff {k}",pole,pole+SZ*.95f,.045f,iron,Surface.Runestone),tower);
            var pennant=On(s.Add($"Pennant {k}",Shape.Rect,pole+SZ*.68f,.78f*RulesBCard,.46f*RulesBCard,main,Surface.Silk,new(0,0,deg+90)),tower);
            pennant.Offset=new(.4f*RulesBCard,0,0);pennant.Alpha=.95f;
            float phase=k;
            pennant.Animate=(p,t)=>p.Node.Basis=p.Node.Basis*new Basis(SZ,.16f*MathF.Sin(t*9+phase));
            // Lit once the tower stands: one window out, one in, and a beacon.
            On(Late(s.Light($"Window {k}",foot+radial*.68f+SZ*2.25f,.62f,light,Surface.Spark,1),start+.34f),tower);
            On(Late(s.Light($"Loophole {k}",foot-radial*.68f+SZ*1.5f,.52f,light,Surface.Spark,.95f),start+.4f),tower);
            On(Sprout(s.Light($"Beacon {k}",foot+SZ*4.56f,1.7f,light,Surface.Starburst,.9f),Math.Min(drop-.05f,start+.5f+.05f*k),.2f,.2f),tower);
        }
        // The portcullis falls as one piece and bites the ground.
        var gate=s.Hub("Portcullis",default);
        gate.Path.AddRange([SZ*5.6f,Vector3.Zero]);
        gate.StartAt=drop;gate.Duration=.19f;
        On(gate,keep);
        for(int j=0;j<12;j++){
            float a=MathF.Tau*j/12;
            On(s.Add($"Bar {j}",Shape.Cylinder,new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),1.55f),.11f,3.1f,iron,Surface.Runestone),gate).Segments=8;
            On(s.Add($"Spike {j}",Shape.Cone,new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),3.24f),.2f,.34f,light,Surface.Runestone),gate).Segments=6;
        }
        for(int j=0;j<3;j++){
            var band=On(s.Add($"Band {j}",Shape.Torus,new(0,0,.75f+j*.95f),2.6f,2.6f,j==1?light:iron,Surface.Runestone,default,j==1?.9f:null),gate);
            band.Thickness=j==1?.05f:.06f;band.Segments=36;
        }
        Brief(s.Floor("Clang",new(0,0,.14f),7.4f,light,Surface.Wave,.95f),clang,.55f,.15f);
        var strike=Brief(s.Light("Gate strike",new(0,0,.3f),3.8f,light,Surface.Starburst,1),clang,.3f,.4f);
        strike.Sparks=(light,40,2.4f,1.6f);
        s.Lasts(sunk+.3f);

        foreach(int m in c.Marks){
            var jolt=c.Stage(hit,Places[m]);
            Brief(jolt.Light("Gate jolt",new(0,0,1),2.4f,light,Surface.Starburst,.9f),0,.28f,.3f);
            Brief(jolt.Floor("Gate ring",new(0,0,.16f),3.2f,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var chip=jolt.Add($"Stone chip {i}",Shape.BevelBlock,default,.3f,.26f,stone,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(0,0,.3f),new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.12f),1,8);
                Brief(chip,.02f*i,.5f);chip.SwingDegrees=280;chip.Lavish=i>0;
            }
            jolt.Lasts(.6f);
        }
        // The team's defence: a low ring of merlons and a ward stand up around the caster.
        var ward=c.Stage(hit+.12f,c.Source);
        var sigil=ward.Floor("Bulwark seal",new(0,0,.09f),3.6f,main,Surface.Sundial,.85f);
        Brief(sigil,0,1,.4f);sigil.SpinDegreesPerSecond=-50;
        for(int i=0;i<6;i++){
            float a=MathF.Tau*i/6;
            var block=ward.Add($"Bulwark {i}",Shape.BevelBlock,new(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),.26f),.56f,.5f,stone,Surface.Runestone,
                new(0,0,Mathf.RadToDeg(a)+90));
            block.Path.AddRange([block.Origin-SZ*.8f,block.Origin,block.Origin,block.Origin-SZ*.8f]);
            block.PathAt.AddRange([.02f*i,.14f+.02f*i,.7f,.92f]);
            block.Lavish=i%2==1;
        }
        Brief(ward.Light("Bulwark light",new(0,0,1.1f),2.6f,light,Surface.Starburst,.7f),.1f,.4f,.4f);
        ward.Lasts(1.05f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,36,true);
        Quake(c,born+.02f,.07f,.45f*pace);
        return born+drop;
    }

    // ── Haven · totem ────────────────────────────────────────────────────────
    // After the Workshop's Wellspring. Three carved logs on a stump, bound with
    // rope, under a thunderbird's beak and crest, with wings of carved boards on
    // their own joints. All of it is timber: the element only lights the eyes.
    (Piece Pole,Piece[] Wings) TotemPoleParts(Sculpt s,Vector3 foot,Color light,float litAt)
    {
        Color pine=Rgb(1,.76f,.46f),cedar=Rgb(.86f,.44f,.24f),walnut=Rgb(.52f,.33f,.2f),hemp=Rgb(.86f,.74f,.5f),ochre=Rgb(1,.7f,.24f);
        var pole=s.Hub("Pole",foot);
        Piece Ride(Piece p)=>On(p,pole);
        Ride(s.Add("Stump",Shape.Cylinder,foot+SZ*.17f,1.5f,.34f,walnut,Surface.Bark)).Segments=16;
        for(int i=0;i<5;i++){
            float a=MathF.Tau*i/5+.3f;
            Ride(s.Limb($"Totem root {i}",foot+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.22f),
                foot+new Vector3(1.15f*MathF.Cos(a),1.15f*MathF.Sin(a),.02f),.34f,walnut,Surface.Bark,kind:Shape.Cone)).Segments=7;
        }
        (float Diameter,float Height,float Base,Color Tint)[] logs=[(1.14f,1.16f,.32f,cedar),(1.02f,1.06f,1.54f,pine),(.92f,1.02f,2.66f,cedar)];
        for(int i=0;i<logs.Length;i++){
            var (diameter,height,bottom,tint)=logs[i];
            var centre=foot+SZ*(bottom+height*.5f);
            Ride(s.Add($"Carved log {i}",Shape.Cylinder,centre,diameter,height,tint,Surface.Carving)).Segments=24;
            // Two turns of rope where one log sits on the next.
            for(int k=0;k<2;k++){
                var rope=Ride(s.Add($"Binding {i}/{k}",Shape.Torus,foot+SZ*(bottom+height-.03f+.09f*k),diameter+.04f,diameter+.04f,hemp,Surface.Bark));
                rope.Thickness=.075f;rope.Segments=20;
            }
            // The carving puts its eyes 39 degrees either side of both faces.
            for(int face=-1;face<=1;face+=2)
            for(int side=-1;side<=1;side+=2){
                float a=side*.68f;
                var at=centre+new Vector3(face*MathF.Cos(a),MathF.Sin(a),0)*(diameter*.5f+.09f)+SZ*(height*.13f);
                Ride(s.Light($"Totem eye {i}/{face}/{side}",at,.3f,light,Surface.Spark,1)).StartAt=litAt+.08f*i;
            }
            for(int face=-1;face<=1;face+=2){
                // A bear's muzzle, a wolf's snout and the thunderbird's hooked beak.
                var from=centre+new Vector3(face*diameter*.4f,0,-.04f);
                if(i==0){
                    Ride(s.Ovoid($"Muzzle {face}",from+new Vector3(face*.1f,0,-.08f),SX,.46f,.5f,walnut,Surface.Bark));
                    continue;
                }
                var tip=centre+new Vector3(face*(diameter*.5f+(i==2?.66f:.42f)),0,i==2?-.26f:-.08f);
                Ride(s.Limb(i==2?$"Beak {face}":$"Snout {face}",from,tip,i==2?.38f:.44f,i==2?ochre:walnut,Surface.Bark,kind:Shape.Cone)).Segments=8;
            }
        }
        var top=foot+SZ*3.72f;
        for(int i=-1;i<=1;i++)
            Ride(s.Limb($"Crest {i}",top+new Vector3(0,i*.2f,0),top+new Vector3(0,i*.5f,.78f-.14f*Math.Abs(i)),.26f,i==0?ochre:cedar,Surface.Bark,
                kind:Shape.Cone)).Segments=6;
        var wings=new Piece[2];
        for(int w=0;w<2;w++){
            int side=w*2-1;
            var shoulder=foot+new Vector3(0,side*.4f,3.34f);
            // One joint about the pole's forward axis folds the wing down or spreads it.
            var wing=wings[w]=Ride(s.Hub($"Totem wing {side}",shoulder));
            wing.Hinge=SX;
            var tip=shoulder+new Vector3(-.06f,side*1.8f,.46f);
            On(s.Limb($"Wing spar {side}",shoulder,tip,.26f,walnut,Surface.Bark,kind:Shape.Cone),wing).Segments=8;
            // Carved boards hang from the spar by their upper ends, shorter toward the tip.
            for(int j=0;j<5;j++){
                float t=(j+.55f)/5.2f,length=.98f-.1f*j;
                var board=On(s.Add($"Wing board {side}/{j}",Shape.Rect,shoulder.Lerp(tip,t)-SZ*.04f,.36f*RulesBCard,length*RulesBCard,
                    j%2==0?pine:cedar,Surface.Plank,new(0,0,90)),wing);
                board.Offset=new(0,0,-length*.78f);
            }
        }
        return (pole,wings);
    }

    // A geyser climbs past one ally and falls back as spray, with rising rings and a ward for the shield.
    void TotemGeyserAt(Casting c,Vector3 at,float moment)
    {
        Color main=c.Main,light=c.Light;
        var s=c.Stage(moment,at);
        var pool=Sprout(s.Floor("Geyser pool",new(0,0,.07f),4.8f,main,Surface.Wave,.7f),0,.4f,.25f);
        pool.SwingDegrees=130;
        Brief(s.Floor("Geyser ripple",new(0,0,.1f),6.6f,light,Surface.Wave,.85f),.05f,.6f,.15f);
        Brief(s.Floor("Second ripple",new(0,0,.12f),7.6f,main,Surface.Wave,.7f),.3f,.7f,.2f).Lavish=true;
        // The carrier grows from the base, so the column climbs past the ally.
        var fountain=Sprout(s.Hub("Fountain",new(0,0,.1f)),0,.3f,.12f);
        for(int i=0;i<2;i++){
            var column=s.Add($"Column {i}",Shape.Cylinder,new(0,0,.1f),1.9f-.6f*i,3.7f+.6f*i,i==0?main:light,i==0?Surface.Slipstream:Surface.Helix,default,i==0?1:.85f);
            column.Segments=48;column.Offset=new(0,0,column.Height*.5f);
            column.UvScroll=new(i==0?-1.3f:1.1f,0);
            On(Brief(column,0,1.05f+.1f*i),fountain);column.FadeOut=.4f;
        }
        // Jets inside the column give it a bright body from any side.
        for(int i=0;i<6;i++){
            float a=MathF.Tau*i/6;
            var foot=new Vector3(.42f*MathF.Cos(a),.42f*MathF.Sin(a),.1f);
            var jet=s.Streak($"Jet {i}",foot,foot*.6f+SZ*(3.6f+.4f*(i%3)),1.3f,i%2==0?main:light,.8f);
            On(Brief(jet,.02f*i,.92f),fountain);jet.FadeOut=.4f;jet.Lavish=i%2==1;
        }
        On(Brief(s.Streak("White water",new(0,0,.1f),new(0,0,4.4f),.9f,Colors.White,.5f),0,.8f),fountain);
        for(int i=0;i<9;i++){
            float a=MathF.Tau*i/9;
            var tongue=s.Add($"Splash {i}",Shape.Rect,new(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),.05f),1.1f*RulesBCard,2*RulesBCard,
                i%2==0?main:light,Surface.Flame,new(-24,0,Mathf.RadToDeg(a)+90),.8f);
            tongue.Offset=new(0,0,.92f);
            Brief(tongue,.02f*(i%3),.58f,.2f);tongue.Lavish=i%3==1;
        }
        for(int i=0;i<14;i++){
            float a=2.399963f*i,reach=1.7f+.3f*(i%4);
            var drop=s.Ovoid($"Spray {i}",default,SZ,.26f,.5f,i%3==0?light:main,Surface.Plasma,1);
            Arc(drop,new(.2f*MathF.Cos(a),.2f*MathF.Sin(a),3.3f),new(reach*MathF.Cos(a),reach*MathF.Sin(a),.08f),.8f+.2f*(i%3));
            Brief(drop,.3f+.022f*i,.72f+.05f*(i%4));drop.FadeOut=.08f;drop.Lavish=i%2==1;
            if(i%4!=0)continue;
            Brief(s.Floor($"Landing {i}",drop.Path[^1],1.5f,light,Surface.Wave,.8f),drop.StartAt+drop.Duration-.05f,.4f,.2f).Lavish=true;
        }
        for(int i=0;i<3;i++){
            var halo=s.Add($"Rising ring {i}",Shape.Torus,new(0,0,.4f+.9f*i),2.3f-.3f*i,2.3f-.3f*i,light,Surface.Runestone,default,.9f);
            halo.Thickness=.05f;halo.Segments=40;
            Brief(halo,.12f*i,.85f,.5f);halo.Travel=SZ*.6f;
        }
        for(int i=0;i<4;i++){
            float a=MathF.Tau*i/4+.3f;
            var mist=s.Light($"Geyser mist {i}",new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.6f),2.6f,main*.7f,Surface.Smoke,.5f);
            Brief(mist,.1f+.05f*i,1.2f,.5f);mist.Travel=SZ*.7f;mist.Lavish=i%2==1;
        }
        // The shield and the protection: a ward underfoot and a shell of water that holds a moment.
        var ward=s.Floor("Haven ward",new(0,0,.13f),4.2f,light,Surface.Sundial,.8f);
        Brief(ward,.35f,1,.5f);ward.SpinDegreesPerSecond=45;
        var shell=s.Add("Haven shell",Shape.Sphere,new(0,0,1.15f),2.6f,2.8f,light,Surface.Plasma,default,.2f);
        shell.Segments=24;shell.UvScroll=new(.12f,.2f);Brief(shell,.4f,.9f,.6f);
        var mend=Brief(s.Light("Haven mend",new(0,0,1.2f),3,light,Surface.Starburst,.9f),.5f,.55f,.3f);
        mend.Sparks=(light,24,1.6f,1.4f);
        s.Lasts(1.45f);
    }

    float SculptHaven(Casting c)
    {
        Color main=c.Main,light=c.Light;
        float hit=c.Contact,born=Math.Max(.05f,hit-1.45f),span=hit-born,f=Math.Min(1,span/1.45f);
        float beat=span-.14f,sink=span+.62f,gone=sink+.44f;
        c.Beats(formed:born+1.02f*f,act:born+beat,settle:hit+.12f,end:hit+1.4f);
        float yaw=Heading(c.Facing);
        var s=c.Stage(born,c.Source,yaw);
        // Behind and to the left of the caster: clear of the party's line and of the caster's own body.
        var foot=new Vector3(-.4f,1.8f,0);
        const float depth=4.7f,fold=78;
        Ground(s,foot,3,main,light,true,gone+.3f);
        Brief(s.Floor("Broken earth",foot+SZ*.1f,3.9f,main.Lerp(Rgb(.5f,.4f,.3f),.6f),Surface.Fracture,.9f),0,.9f*f,.5f);
        for(int i=0;i<4;i++){
            float a=MathF.Tau*i/4+.5f;
            var dust=s.Light($"Totem dust {i}",foot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.4f),1.9f,Rgb(.6f,.54f,.46f),Surface.Smoke,.5f);
            Brief(dust,(.04f+.05f*i)*f,.7f,.5f);dust.Travel=SZ;dust.Lavish=i%2==1;
        }
        var (pole,wings)=TotemPoleParts(s,foot,light,.9f*f);
        // The whole pole climbs out of the ground with its wings folded, opens them, answers and sinks.
        pole.Path.AddRange([foot-SZ*depth,foot,foot,foot-SZ*depth]);
        pole.PathAt.AddRange([.05f*f,.66f*f,sink,gone]);
        for(int w=0;w<2;w++){
            int side=w*2-1;
            wings[w].Turn.AddRange([(0,-side*fold),(.76f*f,-side*fold),(1*f,0),(beat,0),(beat+.07f,-side*22),(beat+.2f,side*13),(beat+.4f,0),
                (sink-.1f,0),(sink+.1f,-side*fold)]);
        }
        // A low swirl around the stump. A coil up the whole pole read as machinery.
        for(int i=0;i<2;i++){
            var water=s.Add($"Rising water {i}",Shape.Cylinder,foot+SZ*.08f,2.3f-.5f*i,1.25f-.3f*i,i==0?main:light,i==0?Surface.Helix:Surface.Slipstream,
                default,i==0?.6f:.45f);
            water.Segments=48;water.Offset=new(0,0,water.Height*.5f);
            water.UvScroll=new(i==0?-1.15f:.8f,0);
            water.StartAt=(.7f+.06f*i)*f;water.Duration=sink+.15f-water.StartAt;water.EndAtDuration=true;water.FadeOut=.3f;
            water.Sizes.AddRange([(0,.3f),(.25f,1)]);
        }
        // The answer: the carved eyes flare down the pole and the tide leaves the beak.
        for(int i=0;i<3;i++)
            Brief(s.Light($"Gaze {i}",foot+new Vector3(.72f,0,.95f+1.13f*i),1.9f,light,Surface.Starburst,1),beat+.04f*i,.42f,.3f);
        Brief(s.Floor("Tide ring",foot+SZ*.11f,7,light,Surface.Wave,.9f),beat,.6f,.2f);
        s.Lasts(gone+.3f);

        Vector3 Out(Vector3 sketch)=>c.Source+new Vector3(sketch.X,sketch.Z,-sketch.Y).Rotated(Vector3.Up,yaw);
        var flow=c.Stage(born,Vector3.Zero);
        var beak=W(Out(foot+new Vector3(1.1f,0,2.95f)));
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.2f;
            if(chest.DistanceTo(beak)>.5f){
                Brief(flow.Streak($"Tide {m}",beak,chest,1.3f,main,.9f),beat+.03f+.02f*n,.4f,.3f);
                Brief(flow.Streak($"Tide light {m}",beak,chest,.6f,light,.9f),beat+.07f+.02f*n,.36f,.3f).Lavish=true;
            }
            TotemGeyserAt(c,Places[m],hit-.05f+.03f*n);
            n++;
        }
        flow.Lasts(span+.5f);
        Quake(c,born+.05f*f,.05f,.5f*f);
        return born+beat;
    }

    // ── Revive · phoenix ─────────────────────────────────────────────────────
    // A nest of ash and twigs rises from scorched ground with a great egg. The
    // egg cracks, a phoenix unfolds and spreads its wings, beats them once and
    // bursts upward into feathers of light that fall on every ally.
    void PhoenixFeathersAt(Casting c,Vector3 at,float moment,int seed)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(1,.74f,.24f);
        var s=c.Stage(moment,at);
        // A column of light stands where the ally is, or where a fallen one would rise.
        Brief(s.Floor("Rekindle ring",new(0,0,.1f),3.4f,light,Surface.Sundial,.85f),0,1.05f,.3f).SpinDegreesPerSecond=60;
        Brief(s.Floor("Rekindle glow",new(0,0,.08f),3,main*.6f,Surface.Stud,.45f),0,1,.3f);
        Brief(s.Streak("Rekindle",new(0,0,.1f),new(0,0,4.2f),1.5f,main,.85f),.04f,.7f,.3f);
        Brief(s.Streak("Rekindle core",new(0,0,.1f),new(0,0,3.4f),.6f,Colors.White.Lerp(light,.4f),.8f),.06f,.5f,.3f).Lavish=true;
        var rise=s.Light("Risen",new(0,0,.5f),2.4f,light,Surface.Corona,.8f);
        Brief(rise,.05f,.8f,.4f);rise.Travel=SZ*1.6f;
        var flare=Brief(s.Light("Rekindled",new(0,0,1.2f),3,light,Surface.Starburst,.9f),.3f,.5f,.3f);
        flare.Sparks=(gold,26,1.8f,1.5f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+seed,fall=.75f+.06f*(i%3);
            var feather=s.Add($"Falling feather {i}",Shape.Rect,default,.42f,.95f,i%2==0?gold:light,Surface.Feather,new(35,i*40,i*61),.85f);
            for(int k=0;k<=12;k++){
                float t=k/12f,r=1.1f-.6f*t+.16f*MathF.Sin(5*t+i);
                feather.Path.Add(new(r*MathF.Cos(a+1.6f*t),r*MathF.Sin(a+1.6f*t),4.2f-3.3f*t));
            }
            feather.Origin=feather.Path[0];
            Brief(feather,.03f*i,fall);feather.FadeOut=.18f;feather.SwingDegrees=(i%2==0?1:-1)*300;feather.Lavish=i>3;
        }
        s.Lasts(1.15f);
    }

    float SculptRevive(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color scarlet=Rgb(.84f,.18f,.1f),gold=Rgb(1,.72f,.22f),ember=Rgb(1,.44f,.12f),twig=Rgb(.42f,.3f,.2f),ashes=Rgb(.36f,.34f,.34f),shellTint=Rgb(.86f,.74f,.56f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),span=hit-born,f=Math.Min(1,span/1.4f);
        float crack=.55f*f,hatch=.8f*f,spread=1.15f*f,beat=span-.14f,burst=span-.02f,sink=span+.55f,gone=sink+.4f;
        c.Beats(formed:born+spread,act:born+beat,settle:hit+.15f,end:hit+1.35f);
        // At the party's centre when that ground is free, otherwise behind and to the left of the caster.
        bool free=c.Marks.All(m=>Places[m].DistanceTo(c.Centre)>1.8f)&&c.Source.DistanceTo(c.Centre)>1.8f;
        float yaw=Heading(c.Facing);
        var left=new Vector3(0,0,-1).Rotated(Vector3.Up,yaw);
        var seat=free?c.Centre:c.Source-c.Facing*.5f+left*1.9f;
        const float size=1.25f;
        var s=c.Stage(born,seat,yaw,size);
        Ground(s,Vector3.Zero,3.2f,main,light,false,gone+.3f);
        var nest=s.Hub("Nest",default);
        nest.Path.AddRange([-SZ*1.5f,Vector3.Zero,Vector3.Zero,-SZ*1.7f]);
        nest.PathAt.AddRange([.03f,.3f*f,sink,gone]);
        Piece N(Piece p)=>On(p,nest);
        N(s.Ovoid("Ash bed",new(0,0,.14f),SZ,2.3f,.5f,ashes,Surface.Plasma));
        var weave=N(s.Add("Nest rim",Shape.Torus,new(0,0,.3f),2.1f,2.1f,twig,Surface.Bark));
        weave.Thickness=.2f;weave.Segments=20;
        for(int i=0;i<12;i++){
            float a=MathF.Tau*i/12,b=a+1.1f+.2f*(i%3);
            var stick=N(s.Limb($"Twig {i}",new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.16f+.1f*(i%2)),new(1.15f*MathF.Cos(b),1.15f*MathF.Sin(b),.46f+.12f*(i%3)),
                .13f,i%2==0?twig:twig*1.3f,Surface.Bark,kind:Shape.Cone));
            stick.Segments=6;stick.StartAt=.02f*i;
        }
        for(int i=0;i<4;i++){
            float a=MathF.Tau*i/4+.4f;
            var coal=N(s.Light($"Nest ember {i}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.35f),.7f,ember,Surface.Spark,.8f));
            coal.FlashEvery=.5f+.07f*i;coal.FlashOn=.36f;coal.Lavish=i%2==1;
        }
        // The egg sits warm, pulses, cracks and breaks. Its lower half stays in the nest.
        var egg=N(s.Ovoid("Egg",new(0,0,1.05f),SZ,1.05f,1.42f,shellTint,Surface.Ivory));
        egg.EndAtDuration=true;egg.Duration=hatch;egg.FadeOut=0;
        egg.Sizes.AddRange([(0,1),(crack*.5f,1.03f),(crack,1),(crack+.08f,1.06f),(hatch,1.02f)]);
        var warmth=N(s.Ovoid("Egg warmth",new(0,0,1.05f),SZ,1.14f,1.52f,main,Surface.Plasma,.34f));
        warmth.EndAtDuration=true;warmth.Duration=hatch;warmth.FadeOut=.05f;warmth.UvScroll=new(.1f,.16f);
        for(int i=0;i<3;i++){
            float a=i*2.2f+.4f;
            var from=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.62f+.1f*i);
            var split=N(s.Streak($"Egg crack {i}",from,from+new Vector3(-.2f*MathF.Cos(a),-.2f*MathF.Sin(a),.85f),.3f,Colors.White.Lerp(light,.3f),.95f,Surface.Helix));
            split.StartAt=crack+.07f*i;split.EndAtDuration=true;split.Duration=Math.Max(.05f,hatch-split.StartAt);split.FadeOut=0;
            split.FlashEvery=.11f;split.FlashOn=.08f;
        }
        var cup=N(s.Add("Shell cup",Shape.Cone,new(0,0,.62f),1.02f,.7f,shellTint,Surface.Ivory,new(180,0,0)));
        cup.Segments=14;cup.StartAt=hatch;
        Brief(s.Light("Hatching",new(0,0,1.2f),4,light,Surface.Starburst,1),hatch-.02f,.32f,.3f);
        for(int i=0;i<8;i++){
            float a=i*2.399963f,far=1.1f+.3f*(i%3);
            var shard=s.Add($"Shell shard {i}",Shape.BevelBlock,default,.34f,.2f,shellTint,Surface.Ivory,new(i*45,30,i*70));
            Arc(shard,new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),1.3f),new(far*MathF.Cos(a),far*MathF.Sin(a),.1f),.9f+.2f*(i%3),8);
            Brief(shard,hatch+.01f*i,.5f+.05f*(i%3));shard.FadeOut=.1f;shard.SwingDegrees=320;shard.Lavish=i>4;
        }
        // The bird unfolds out of the shell, stands spread, then leaves upward at the hit.
        var perch=new Vector3(0,0,1);
        var bird=s.Hub("Phoenix",perch);
        bird.Path.AddRange([perch-SZ*.5f,perch+SZ*.35f,perch+SZ*.35f,perch+SZ*6.5f]);
        bird.PathAt.AddRange([0,spread-hatch,burst-hatch,burst-hatch+.34f]);
        bird.StartAt=hatch;bird.GrowFrom=.2f;bird.Duration=spread-hatch;
        float life=burst-hatch+.34f;
        // Every part of the bird ends with it, whichever joint it rides. Set a later start before calling.
        Piece Live(Piece p){p.StartAt=Math.Max(p.StartAt,hatch);p.EndAtDuration=true;p.Duration=hatch+life-p.StartAt;p.FadeOut=p.Blend==Blend.Solid?0:.12f;return p;}
        Piece B(Piece p)=>Live(On(p,bird));
        Vector3 P(float x,float y,float z)=>perch+new Vector3(x,y,z);
        B(s.Ovoid("Phoenix body",P(0,0,.75f),new(.25f,0,1),.82f,1.32f,scarlet,Surface.Plasma));
        B(s.Ovoid("Phoenix breast",P(.2f,0,.62f),new(.1f,0,1),.7f,.92f,gold,Surface.Plasma));
        B(s.Limb("Phoenix neck",P(.15f,0,1.25f),P(.45f,0,1.92f),.32f,scarlet,Surface.Plasma));
        B(s.Ovoid("Phoenix head",P(.56f,0,2.06f),new(1,0,.2f),.42f,.58f,scarlet,Surface.Plasma));
        B(s.Limb("Phoenix beak",P(.76f,0,2.08f),P(1.18f,0,1.94f),.19f,gold,Surface.Ivory,kind:Shape.Cone)).Segments=8;
        for(int i=-1;i<=1;i++)
            B(s.Limb($"Phoenix crest {i}",P(.4f,i*.1f,2.24f),P(-.08f,i*.26f,2.82f-.14f*Math.Abs(i)),.16f,i==0?gold:ember,Surface.Plasma,kind:Shape.Cone)).Segments=6;
        for(int side=-1;side<=1;side+=2){
            B(s.Light($"Phoenix eye {side}",P(.66f,side*.2f,2.14f),.4f,light,Surface.Spark,1));
            B(s.Limb($"Phoenix leg {side}",P(.05f,side*.18f,.25f),P(.12f,side*.22f,-.3f),.1f,gold,Surface.Ivory));
        }
        // Long tail plumes hang behind, each ending in a lit eye.
        for(int i=-2;i<=2;i++){
            float lean=i*.24f,length=2.3f-.2f*Math.Abs(i);
            var root=P(-.3f,i*.08f,.5f);
            var end=root+new Vector3(-.75f-.1f*Math.Abs(i),MathF.Sin(lean)*length*.6f,-.2f)+new Vector3(-1,0,0)*(length*.55f)+SZ*(.5f-.25f*Math.Abs(i));
            var quill=s.Limb($"Tail quill {i}",root,end,.09f,gold,Surface.Ivory,kind:Shape.Cone);
            quill.Segments=6;quill.StartAt=hatch+.04f*Math.Abs(i);B(quill);
            var plume=s.Streak($"Tail plume {i}",end+(end-root).Normalized()*.5f,root,.7f,i%2==0?scarlet:ember,.85f,Surface.Feather);
            plume.StartAt=hatch+.04f*Math.Abs(i)+.05f;B(plume);
            var tip=s.Light($"Tail eye {i}",end,.8f,i%2==0?light:gold,Surface.Starburst,.9f);
            tip.StartAt=hatch+.2f;tip.Lavish=Math.Abs(i)==1;B(tip);
        }
        // Wings: a spar and seven feathers a side on one joint. Folded at the flanks, spread, one beat.
        for(int side=-1;side<=1;side+=2){
            var shoulder=P(.05f,side*.34f,1.1f);
            var wing=On(s.Hub($"Phoenix wing {side}",shoulder),bird);
            wing.Hinge=SX;
            float t0=hatch,open=spread-hatch-.04f,stroke=beat-hatch;
            wing.Turn.AddRange([(0,-side*74),(open*.45f,-side*74),(open,side*8),(stroke,side*8),(stroke+.06f,-side*34),(stroke+.15f,side*30)]);
            var tip=shoulder+new Vector3(-.15f,side*2.3f,.55f);
            Live(On(s.Limb($"Phoenix spar {side}",shoulder,tip,.2f,scarlet,Surface.Plasma,kind:Shape.Cone),wing)).Segments=8;
            for(int j=0;j<7;j++){
                float t=(j+.6f)/7.2f,length=1.25f+.55f*t,angle=12+50*t;
                var at=shoulder.Lerp(tip,t);
                // The card faces forward and its length swings from straight down out toward the tip.
                var feather=s.Add($"Phoenix feather {side}/{j}",Shape.Rect,at,.6f,length,j%2==0?scarlet:ember,Surface.Feather,new(0,180-side*angle,90));
                feather.Offset=new(0,0,length*.44f);feather.StartAt=t0+.03f*j;
                Live(On(feather,wing));
                var flame=s.Add($"Phoenix flame {side}/{j}",Shape.Rect,at+SX*.03f,.5f,length*.85f,j%2==0?gold:light,Surface.Feather,new(0,180-side*angle,90),.7f);
                flame.Offset=new(0,0,length*.4f);flame.StartAt=t0+.03f*j+.04f;flame.Lavish=j%2==1;
                Live(On(flame,wing));
            }
            var glint=s.Light($"Phoenix wingtip {side}",tip,1.2f,light,Surface.Starburst,.85f);
            glint.StartAt=hatch+.25f;Live(On(glint,wing));
        }
        var aura=B(s.Light("Phoenix aura",P(.1f,0,1),4.6f,main,Surface.Corona,.6f));
        aura.Sparks=(gold,34,2,1.6f);
        B(s.Light("Phoenix fire",P(0,0,.6f),2.6f,ember,Surface.Flame,.7f)).Lavish=true;
        // The leaving: a column of fire where it stood and a flare overhead.
        Brief(s.Streak("Ascension",new(0,0,1),new(0,0,8.5f),2.2f,main,.9f),burst,.55f,.3f);
        Brief(s.Streak("Ascension core",new(0,0,1),new(0,0,7),.9f,Colors.White.Lerp(light,.3f),.9f),burst,.4f,.3f);
        Brief(s.Light("Rebirth",new(0,0,2.2f),7,light,Surface.Starburst,1),burst,.4f,.3f);
        Brief(s.Floor("Rebirth ring",new(0,0,.14f),7.5f,light,Surface.Wave,.9f),burst+.02f,.6f,.15f);
        for(int i=0;i<10;i++){
            float a=i*2.399963f,far=1.6f+.5f*(i%3);
            var loose=s.Add($"Loose feather {i}",Shape.Rect,default,.4f,.9f,i%2==0?scarlet:gold,Surface.Feather,new(30,i*36,i*59),i%2==0?null:.8f);
            Arc(loose,new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),2),new(far*MathF.Cos(a),far*MathF.Sin(a),.3f),1.6f+.3f*(i%3),10);
            Brief(loose,burst+.03f*i,.95f+.05f*(i%3));loose.FadeOut=.2f;loose.SwingDegrees=(i%2==0?1:-1)*260;loose.Lavish=i>5;
        }
        s.Lasts(gone+.3f);
        int n=0;
        foreach(int m in c.Marks)PhoenixFeathersAt(c,Places[m],hit+.03f*n,n++);
        Quake(c,born+hatch,.04f,.2f);
        return born+beat;
    }

    // ── Renew · tree ─────────────────────────────────────────────────────────
    // After the Workshop's Heartwood. Three saplings twine around one ally into
    // a canopy that blossoms and sheds petals and dew. Every other ally stands
    // under the same fall of petals and dew.
    void TreeBlessingAt(Casting c,Vector3 at,float moment,int seed)
    {
        Color main=c.Main,light=c.Light;
        Color petal=Rgb(1,.7f,.84f),leafA=main.Lerp(Rgb(.1f,.5f,.14f),.45f),leafB=light.Lerp(Rgb(.45f,.8f,.2f),.4f);
        var s=c.Stage(moment,at);
        Brief(s.Floor("Moss ring",new(0,0,.07f),3.6f,main,Surface.Wave,.6f),0,1.2f,.25f);
        for(int i=0;i<5;i++){
            float a=MathF.Tau*(i+.5f)/5+seed;
            var fern=s.Add($"Fern {i}",Shape.Rect,new(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),.02f),.5f*RulesBCard,.9f*RulesBCard,i%2==0?leafA:leafB,Surface.Leaf,
                new(24,0,Mathf.RadToDeg(a)+90));
            fern.Offset=new(0,0,.42f);
            fern.StartAt=.03f*i;fern.Sizes.AddRange([(0,.1f),(.3f,1)]);
            fern.EndAtDuration=true;fern.Duration=1.15f-fern.StartAt;fern.FadeOut=.25f;fern.Lavish=i>2;
        }
        for(int i=0;i<6;i++){
            float a=i*2.4f+seed,fall=.85f+.06f*(i%3);
            var flake=s.Add($"Petal {i}",Shape.Rect,default,.3f*RulesBCard,.44f*RulesBCard,petal,Surface.Leaf,new(40,i*31,i*47));
            for(int k=0;k<=12;k++){
                float t=k/12f,r=1.2f-.5f*t+.2f*MathF.Sin(6*t+i);
                flake.Path.Add(new(r*MathF.Cos(a+1.3f*t),r*MathF.Sin(a+1.3f*t),3.5f-3.4f*t));
            }
            flake.Origin=flake.Path[0];
            Brief(flake,.04f*i,fall);flake.FadeOut=.2f;flake.SwingDegrees=(i%2==0?1:-1)*480;flake.Lavish=i>3;
        }
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+seed;
            var drop=s.Ovoid($"Dew {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),3.1f),SZ,.17f,.32f,light,Surface.Plasma,1);
            drop.Path.AddRange([drop.Origin,new(.12f*MathF.Cos(a),.12f*MathF.Sin(a),1.15f)]);
            Brief(drop,.02f+.1f*i,.36f);drop.FadeOut=.08f;
        }
        var mend=Brief(s.Light("Dew mend",new(0,0,1.15f),2.7f,light,Surface.Starburst,.9f),.36f,.6f,.3f);
        mend.Sparks=(light,22,.9f,1.4f);
        s.Lasts(1.25f);
    }

    float SculptRenew(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(1,.82f,.56f),leafA=main.Lerp(Rgb(.1f,.5f,.14f),.45f),leafB=light.Lerp(Rgb(.45f,.8f,.2f),.4f),petal=Rgb(1,.7f,.84f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.5f),span=hit-born,f=span/1.5f;
        float T(float workshop)=>workshop*f;
        float sink=span+.75f,gone=sink+.42f;
        c.Beats(formed:born+T(1.08f),act:hit-.12f,settle:hit+.15f,end:hit+1.45f);
        // The bower grows around the ally nearest the middle of the party.
        int host=c.Marks.MinBy(m=>Places[m].DistanceSquaredTo(c.Centre));
        var s=c.Stage(born,Places[host]);
        var crown=new Vector3(0,0,3.5f);
        Ground(s,Vector3.Zero,3.4f,main,light,false,gone+.3f);
        Sprout(s.Floor("Moss",new(0,0,.09f),5,main,Surface.Wave,.55f),0,.5f,.2f);
        var bole=s.Hub("Bole",default);
        bole.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*4.8f]);
        bole.PathAt.AddRange([0,sink,gone]);
        static Vector3 Trunk(int k,float t)
        {
            float theta=k*MathF.Tau/3+1.7f*t;
            float r=1.32f*MathF.Pow(Math.Max(0,MathF.Cos(t*MathF.PI/2)),.6f);
            return new(r*MathF.Cos(theta),r*MathF.Sin(theta),3.5f*MathF.Sin(t*MathF.PI/2));
        }
        // Each sapling grows a joint at a time from its own base. A lit vine winds
        // up it a beat behind, so the trunks read against any ground.
        for(int k=0;k<3;k++){
            for(int j=0;j<8;j++){
                float t=j/8f,start=T(.06f*j+.03f*k);
                var a=Trunk(k,t)-SZ*(j==0?.2f:0);
                var limb=s.Limb($"Sapling {k}/{j}",a,Trunk(k,t+.125f),.64f-.4f*t,bark,Surface.Bark);
                limb.Segments=10;
                On(Sprout(limb,start,.17f),bole);
                if(j%2!=0)continue;
                var vine=s.Limb($"Vine {k}/{j}",a,Trunk(k,t+.25f),.78f-.42f*t,light,Surface.Helix,.85f);
                vine.Segments=12;vine.UvScroll=new(.5f,0);
                On(Sprout(vine,start+.1f,.26f),bole);
            }
            var foot=Trunk(k,0);
            var radial=foot.Normalized();
            for(int side=-1;side<=1;side+=2){
                var toe=foot+(radial+side*.7f*new Vector3(-radial.Y,radial.X,0))*.85f;
                On(Sprout(s.Limb($"Root {k}/{side}",foot+SZ*.12f,toe with{Z=-.04f},.26f,bark,Surface.Bark,kind:Shape.Cone),T(.02f*k),.2f),bole);
            }
        }
        var heart=Sprout(s.Light("Canopy light",crown,3.4f,main,Surface.Smoke,.34f),T(.62f),.4f,.2f);
        heart.Sparks=(light,26,.9f,1.4f);
        On(heart,bole);
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7+.2f,grow=T(.56f+.025f*i);
            var end=new Vector3(1.8f*MathF.Cos(a),1.8f*MathF.Sin(a),3.55f+.5f*MathF.Sin(i*2.1f));
            On(Sprout(s.Limb($"Bough {i}",crown,end,.17f,bark,Surface.Bark,kind:Shape.Cone),grow,.2f),bole);
            // Four leaves a bough, the last one lit, in two greens.
            for(int j=0;j<4;j++){
                var at=crown.Lerp(end,.4f+.2f*j)+SZ*(.08f*j);
                var leaf=s.Add($"Leaf {i}/{j}",Shape.Rect,at,.5f*RulesBCard,.82f*RulesBCard,(i+j)%2==0?leafA:leafB,Surface.Leaf,
                    new(30+24*j,i*37+j*80,Mathf.RadToDeg(a)+70*j-90),j==3?.85f:null);
                leaf.Offset=new(0,0,.36f);
                Sprout(leaf,grow+T(.14f+.045f*j),.28f,.12f);
                leaf.SwingDegrees=(j%2==0?1:-1)*38;leaf.Lavish=j==1;
                On(leaf,bole);
            }
            On(Sprout(s.Light($"Blossom {i}",end+SZ*.16f,1.05f,petal,Surface.Starburst,.95f),T(1.02f+.045f*i),.2f,.15f),bole);
        }
        // A tuft over the meeting point closes the dome.
        for(int i=0;i<8;i++){
            float a=i*2.4f;
            var at=crown+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.22f+.08f*(i%3));
            var leaf=s.Add($"Crown leaf {i}",Shape.Rect,at,.46f*RulesBCard,.76f*RulesBCard,i%2==0?leafB:leafA,Surface.Leaf,new(52-9*(i%3),i*51,Mathf.RadToDeg(a)));
            leaf.Offset=new(0,0,.3f);
            On(Sprout(leaf,T(.7f+.03f*i),.26f,.12f),bole);
        }
        for(int i=0;i<10;i++){
            float a=i*2.4f,fall=1.1f+.07f*(i%5);
            var flake=s.Add($"Petal {i}",Shape.Rect,default,.3f*RulesBCard,.44f*RulesBCard,petal,Surface.Leaf,new(40,i*31,i*47));
            for(int k=0;k<=14;k++){
                float t=k/14f,r=1.5f+.5f*t+.25f*MathF.Sin(6*t+i);
                flake.Path.Add(new(r*MathF.Cos(a+1.3f*t),r*MathF.Sin(a+1.3f*t),3.6f-3.5f*t));
            }
            flake.Origin=flake.Path[0];
            Brief(flake,T(1.2f+.055f*i),fall);flake.FadeOut=.2f;flake.SwingDegrees=(i%2==0?1:-1)*520;flake.Lavish=i>5;
        }
        // Dew falls from the canopy onto the ally. One soft flash where it lands.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            var drop=s.Ovoid($"Dew {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),3.2f),SZ,.17f,.32f,light,Surface.Plasma,1);
            drop.Path.AddRange([drop.Origin,new(.12f*MathF.Cos(a),.12f*MathF.Sin(a),1.15f)]);
            Brief(drop,T(1.12f)+.09f*i,.38f);drop.FadeOut=.08f;
        }
        Brief(s.Light("Mend",new(0,0,1.15f),2.9f,light,Surface.Starburst,.9f),span,.7f,.3f);
        for(int i=0;i<8;i++){
            float a=MathF.Tau*(i+.5f)/8;
            var fern=s.Add($"Fern {i}",Shape.Rect,new(1.9f*MathF.Cos(a),1.9f*MathF.Sin(a),.02f),.5f*RulesBCard,.9f*RulesBCard,i%2==0?leafA:leafB,Surface.Leaf,
                new(24,0,Mathf.RadToDeg(a)+90));
            fern.Offset=new(0,0,.42f);
            On(Sprout(fern,T(.1f+.03f*i),.3f,.1f),bole);fern.Lavish=i%2==1;
        }
        s.Lasts(gone+.3f);
        int n=0;
        foreach(int m in c.Marks){
            if(m!=host)TreeBlessingAt(c,Places[m],hit-.36f+.04f*n,n);
            n++;
        }
        Quake(c,born+.03f,.03f,.3f);
        return hit-.2f;
    }
}
