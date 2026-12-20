using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Grove Dryad (30), the Timbermaw (31) and the Lost
// Banshee (32). The dryad works in leaf, dew, bark and seed, the furbolg in
// carved wood, paint and feathers, the banshee in tarnished silver, harp
// strings and beads. Each cast is written in the colours of its subject and
// regraded for the caster's element, except the three drawn for Light alone.
public partial class Valley
{
    static Sculptor[] Moves10Table()=>[
        new("shelf:kind:30:0","firefly",(v,c)=>v.F30Firefly(c),.04f),
        new("kind:30:1:Purify","dew leaf",(v,c)=>v.F30DewDrop(c),0),
        new("kind:30:2:Haven","bark husks",(v,c)=>v.F30Barkskin(c),0),
        new("kind:30:2:Revive","winged seed",(v,c)=>v.F30Rebirth(c),0),
        new("kind:31:0","knotwood club",(v,c)=>v.F31ClubSwing(c),.07f,CastMode.Close),
        new("kind:31:1:Guard","round paw shield",(v,c)=>v.F31PawShield(c),0),
        new("kind:31:1:Bash","deadfall log",(v,c)=>v.F31LogSlam(c),.13f,CastMode.Close),
        new("kind:31:1:Mark","clan signpost",(v,c)=>v.F31ClanSign(c),.06f),
        new("kind:31:2:Bastion","lodge-pole frame",(v,c)=>v.F31BearLodge(c),.2f),
        new("shelf:kind:32:0","silver locket",(v,c)=>v.F32Keepsake(c),.04f),
        new("shelf:kind:32:1:Nova","weeping harp",(v,c)=>v.F32WeepingHarp(c),.1f),
        new("shelf:kind:32:1:Drain","ear trumpet",(v,c)=>v.F32EchoTheft(c),.08f),
        new("kind:32:2:Prison","pale clasping hands",(v,c)=>v.F32ColdEmbrace(c),.2f),
        new("kind:32:2:DrainLife","beaded veil",(v,c)=>v.F32GrievingVeil(c),.16f)];

    // A world point in the frame of an unscaled stage that stands at origin and looks along a flat unit vector.
    static Vector3 F30Local(Vector3 world,Vector3 origin,Vector3 forward)
    {
        var offset=world-origin;
        return new(offset.Dot(forward),offset.Dot(Vector3.Up.Cross(forward)),offset.Y);
    }
    // Two leaf-shaped wings that beat about the long axis of the body that carries them.
    static void F30Wings(Sculpt s,string id,Piece body,Vector3 at,float span,float chord,Color tint,float rate)
    {
        for(int side=-1;side<=1;side+=2){
            var wing=On(K9Card(s,$"{id} wing {side}",at,chord,span,tint,Surface.Leaf,new(-side*55,0,0)),body);
            int way=side;
            wing.Animate=(p,t)=>p.Node.Basis=p.Node.Basis*new Basis(Vector3.Right,way*.6f*MathF.Sin(t*rate));
        }
    }

    // ── Grove Dryad · Firefly · firefly ──────────────────────────────────────
    // A fat firefly on leaf wings leaves the wand, flies one loop and bumps the
    // target. Its lit abdomen bursts into pollen.
    float F30Firefly(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leaf=Rgb(.3f,.62f,.2f),amber=Rgb(1,.68f,.16f),violet=Rgb(.36f,.22f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.55f),flight=hit-born;
        c.Beats(formed:born+.12f,act:born+.16f,settle:hit+.08f,end:hit+.7f);
        var dir=K9Dir(c);
        float reach=Math.Max(1.5f,new Vector3(c.Line.X,0,c.Line.Z).Length());
        var s=c.Stage(born,c.Source,Heading(dir));
        Vector3 from=new(.5f,0,1.35f),to=new(reach-.2f,0,1.1f);
        var fly=s.Hub("Fly",from);
        for(int k=0;k<=16;k++){
            float u=k/16f;
            fly.Path.Add(from+(to-from)*(u-.15f*MathF.Sin(MathF.Tau*u))+SZ*(.45f*(1-MathF.Cos(MathF.Tau*u))));
        }
        fly.Duration=flight;fly.EndAtDuration=true;
        fly.Sizes.AddRange([(0,.3f),(.1f,1)]);
        Piece B(Piece p)=>On(p,fly);
        B(s.Ovoid("Abdomen",from-SX*.2f,SX,.3f,.46f,amber,Surface.Plasma));
        B(s.Ovoid("Thorax",from+SX*.08f,SX,.25f,.27f,violet,Surface.Runestone));
        B(s.Ovoid("Head",from+SX*.27f,SX,.18f,.18f,violet*.7f,Surface.Runestone));
        for(int side=-1;side<=1;side+=2)
            B(s.Limb($"Feeler {side}",from+SX*.33f,from+new Vector3(.52f,side*.12f,.14f),.03f,leaf,Surface.Runestone)).Lavish=true;
        B(s.Ovoid("Lantern",from-SX*.22f,SX,.4f,.56f,amber,Surface.Plasma,.6f)).UvScroll=new(.3f,.1f);
        B(s.Light("Glow",from-SX*.22f,1.4f,amber,Surface.Corona,.8f));
        B(s.Streak("Trail",from-SX*1.2f,from-SX*.3f,.3f,light,.6f));
        F30Wings(s,"Firefly",fly,from+new Vector3(.08f,0,.08f),.56f,.3f,leaf,70);
        s.Lasts(flight+.05f);

        foreach(int m in c.Marks){
            var pop=c.Stage(hit,Places[m],Heading(dir));
            Brief(pop.Light("Bump",new(0,0,1.1f),1.9f,amber,Surface.Starburst,.95f),-.02f,.24f,.3f);
            Brief(pop.Floor("Pollen ring",new(0,0,.08f),2.2f,main,Surface.Wave,.8f),0,.4f,.2f);
            for(int i=0;i<8;i++){
                float a=i*2.399963f;
                var grain=pop.Light($"Pollen {i}",new(0,0,1.1f),.34f,i%3==0?light:amber,Surface.Spark,.95f);
                Brief(grain,.01f*i,.45f+.04f*(i%3));
                grain.Travel=new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.5f+.2f*(i%3));grain.Lavish=i>4;
            }
            for(int side=-1;side<=1;side+=2){
                var shed=K9Card(pop,$"Shed wing {side}",new(0,side*.2f,1.2f),.26f,.5f,leaf,Surface.Leaf,new(-side*70,0,30*side));
                Brief(shed,.02f,.55f);shed.Travel=new Vector3(.2f,side*.5f,-.8f);shed.SwingDegrees=160*side;
            }
            var husk=pop.Ovoid("Husk",new(0,0,1.1f),SX,.2f,.24f,violet,Surface.Runestone);
            Brief(husk,0,.4f);husk.Travel=new Vector3(-.3f,0,-.9f);husk.SwingDegrees=300;
            pop.Lasts(.65f);
        }
        return born+.04f;
    }

    // ── Grove Dryad · Dew Drop · dew leaf ────────────────────────────────────
    // A giant curled leaf arches over the party on its stalk and a great dewdrop
    // gathers at its tip. The leaf dips, the drop falls and splits into a bead
    // for each ally that washes down them and lifts the grime off.
    float F30DewDrop(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leaf=Rgb(.24f,.56f,.2f),pale=Rgb(.5f,.72f,.3f),stem=Rgb(.42f,.26f,.6f),aqua=Rgb(.5f,.92f,.95f),grime=Rgb(.3f,.16f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1f),dip=hit-.45f-born,land=hit-born;
        c.Beats(formed:born+.5f,act:hit-.45f,settle:hit+.1f,end:hit+1f);
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.4f),1.1f,new Vector3(0,0,-1));
        var over=c.Centre-seat;over.Y=0;
        float span=Math.Clamp(over.Length(),1.8f,3.4f);
        var dir=over.Length()>.2f?over.Normalized():new Vector3(0,0,1);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,2.2f,main,light,true,land+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.6f,.04f,.3f,land+.5f,.35f);
        Piece R(Piece p)=>On(p,rise);
        Vector3[] stalk=[new(0,0,-.3f),new(-.18f,0,1.1f),new(.05f,0,2.2f),new(.6f,0,3)];
        for(int j=1;j<stalk.Length;j++){
            R(s.Limb($"Stalk {j}",stalk[j-1],stalk[j],.3f-.05f*j,stem,Surface.Bark));
            R(s.Ovoid($"Joint {j}",stalk[j],SZ,.3f-.05f*j,.3f-.05f*j,stem,Surface.Bark));
        }
        var root=stalk[^1];
        float length=span-root.X+.25f;
        // The blade hangs on a joint at the top of the stalk and dips to let the drop go.
        var bow=R(s.Hub("Bow",root));
        bow.Hinge=SY;bow.Turn.AddRange([(0,-8),(dip,-8),(dip+.12f,10),(dip+.3f,2),(land+.4f,0)]);
        Piece L(Piece p)=>On(p,bow);
        for(int i=0;i<3;i++){
            float along=length*(.26f+.27f*i),wide=1.7f-.38f*i;
            L(s.Ovoid($"Blade {i}",root+new Vector3(along,0,-.04f*i*i),SZ,wide,.2f,i==1?pale:leaf,Surface.Plasma)).StartAt=.22f+.05f*i;
        }
        var tip=root+new Vector3(length,0,-.3f);
        L(s.Limb("Midrib",root,tip,.12f,stem,Surface.Bark)).StartAt=.22f;
        L(s.Limb("Curl",root+new Vector3(length*.86f,0,-.16f),tip+new Vector3(.12f,0,-.3f),.36f,leaf,Surface.Plasma,kind:Shape.Cone)).StartAt=.36f;
        var veins=L(s.Add("Veins",Shape.Rect,root+new Vector3(length*.5f,0,.13f),1.9f,length*1.08f,pale,Surface.Leaf,new(90,0,90)));
        veins.StartAt=.3f;veins.FadeIn=.15f;
        var bead=tip+new Vector3(.05f,0,-.42f);
        var dew=L(s.Ovoid("Dewdrop",bead,SZ,.5f,.62f,aqua,Surface.Plasma));
        dew.StartAt=.34f;dew.Sizes.AddRange([(0,.15f),(Math.Max(.05f,dip-.39f),1),(Math.Max(.1f,dip-.32f),1.08f)]);
        dew.EndAtDuration=true;dew.Duration=dip+.1f-.34f;dew.FadeOut=0;
        var sheen=L(s.Light("Dew light",bead,1.2f,light,Surface.Corona,.7f));
        sheen.StartAt=.4f;sheen.EndAtDuration=true;sheen.Duration=dip+.1f-.4f;
        s.Lasts(land+.95f);

        // The drop lets go at the bottom of the dip, splits and sends one bead to each ally.
        var fall=c.Stage(born+dip+.1f,Vector3.Zero);
        var top=W(seat+dir*(span+.2f))+SZ*1.85f;
        var mid=top-SZ*.5f;
        var drop=fall.Ovoid("Drop",top,SZ,.5f,.66f,aqua,Surface.Plasma);
        drop.Path.AddRange([top,mid]);Brief(drop,0,.1f);drop.FadeOut=0;
        Brief(fall.Light("Split",mid,1.8f,light,Surface.Starburst,.9f),.08f,.2f,.3f);
        float fly=Math.Max(.12f,land-dip-.23f);
        int n=0;
        foreach(int m in c.Marks){
            float tall=bodies.GetValueOrDefault(m,1.7f);
            var foot=W(Places[m]);
            var head=foot+SZ*(tall+.25f);
            float leave=.08f+.015f*n,wash=leave+fly;
            var pearl=fall.Ovoid($"Bead {m}",mid,SZ,.26f,.32f,aqua,Surface.Plasma);
            Arc(pearl,mid,head,.5f,8);
            for(int k=0;k<=8;k++)pearl.PathAt.Add(fly*k/8f);
            pearl.Path.Add(foot+SZ*.15f);pearl.PathAt.Add(fly+.3f);
            Brief(pearl,leave,fly+.32f);pearl.FadeOut=.08f;
            Brief(fall.Streak($"Wash {m}",head,foot+SZ*.2f,.7f,aqua,.7f),wash,.36f,.6f);
            Brief(fall.Light($"Clean {m}",foot+SZ*(tall*.6f),2,light,Surface.Starburst,.8f),wash+.05f,.3f,.4f);
            Brief(fall.Floor($"Puddle {m}",foot+SZ*.08f,2.4f,main,Surface.Wave,.8f),wash+.2f,.5f,.25f);
            for(int i=0;i<3;i++){
                var speck=fall.Light($"Grime {m}/{i}",foot+new Vector3(.3f*(i-1),.2f*(1-i),tall*.5f),.4f,grime,Surface.Smoke,.7f);
                speck.Blend=Blend.Alpha;Brief(speck,wash+.08f+.04f*i,.5f,.6f);speck.Travel=SZ*1.1f;speck.Lavish=i>0;
            }
            n++;
        }
        fall.Lasts(fly+.9f);
        return born+dip;
    }

    // ── Grove Dryad · Barkskin · bark husks ──────────────────────────────────
    // Two curved husks of bark rise from moss either side of each ally and clasp
    // shut around them. They open again, a butterfly lifts from each and a ring
    // of moss is left at every ally's feet.
    float F30Barkskin(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.4f,.26f,.14f),deep=Rgb(.25f,.17f,.1f),moss=Rgb(.26f,.52f,.18f),flame=Rgb(.98f,.52f,.1f),inner=Rgb(.5f,.68f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),shut=hit-born;
        c.Beats(formed:born+.5f,act:hit-.14f,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        int n=0;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)+.6f,2,2.9f),lag=.03f*n,close=shut-lag;
            const float wide=.8f;
            var s=c.Stage(born+lag,Places[m],Heading(dir));
            // The moss is the ground the husks come from and go back into.
            s.Floor("Moss shade",new(0,0,.04f),2.6f,Rgb(.03f,.06f,.03f),Surface.Veil,.7f).Blend=Blend.Alpha;
            var bed=s.Floor("Moss",new(0,0,.06f),2.3f,moss,Surface.Stud,.8f);
            bed.Blend=Blend.Alpha;bed.FadeIn=.15f;bed.GrowFrom=.3f;bed.Duration=.25f;
            Brief(s.Floor("Moss ring",new(0,0,.09f),2.8f,main,Surface.Wave,.7f),0,.5f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.4f;
                var tuft=s.Ovoid($"Tuft {i}",new(.95f*MathF.Cos(a),.95f*MathF.Sin(a),.07f),SZ,.5f,.2f,i%2==0?moss:inner,Surface.Plasma);
                Sprout(tuft,.03f*i,.2f);tuft.Lavish=i%2==1;
            }
            var rise=K9Rise(s,"Rise",Vector3.Zero,tall+.4f,.1f,.3f,close+.72f,.3f);
            for(int side=-1;side<=1;side+=2){
                var husk=On(s.Hub($"Husk {side}",new(0,side*wide,0)),rise);
                husk.Hinge=SX;
                float open=-side*34;
                husk.Turn.AddRange([(0,open),(close-.14f,open),(close,0),(close+.05f,-side*4),(close+.1f,0),(close+.42f,0),(close+.56f,open)]);
                for(int i=0;i<5;i++){
                    float a=Mathf.DegToRad(-64+32*i),sn=MathF.Sin(a),cs=MathF.Cos(a);
                    Vector3 low=new(wide*sn,side*wide*cs,0),belly=new(1.14f*wide*sn,side*1.14f*wide*cs,tall*.52f),peak=new(.3f*wide*sn,side*.06f,tall);
                    var tint=i%2==0?bark:deep;
                    var lower=On(s.Limb($"Stave {side}/{i}",low,belly,.52f,tint,Surface.Bark),husk);
                    var upper=On(s.Limb($"Crown {side}/{i}",belly,peak,.5f,tint,Surface.Bark,kind:Shape.Cone),husk);
                    lower.StartAt=upper.StartAt=.1f+.03f*i;
                    lower.Segments=upper.Segments=8;
                    if(i%2==1)On(s.Ovoid($"Knot {side}/{i}",belly,SZ,.5f,.4f,deep,Surface.Bark),husk).Lavish=i==3;
                }
                On(s.Ovoid($"Lining {side}",new(0,side*wide*.8f,tall*.5f),SY,1.25f,.24f,inner,Surface.Plasma),husk).StartAt=.2f;
            }
            Brief(s.Light("Sap light",new(0,0,tall*.55f),2.6f,light,Surface.Corona,.8f),close-.02f,.5f,.4f);
            Brief(s.Light("Clasp",new(0,0,tall*.7f),2.4f,light,Surface.Starburst,.85f),close-.02f,.26f,.3f);
            Brief(s.Floor("Ward",new(0,0,.1f),3,main,Surface.Wave,.85f),close,.5f,.2f);
            for(int i=0;i<4;i++){
                var mote=s.Light($"Sap {i}",new(.3f*MathF.Cos(i*1.7f),.3f*MathF.Sin(i*1.7f),.4f),.36f,light,Surface.Spark,.9f);
                Brief(mote,close+.42f+.05f*i,.5f);mote.Travel=SZ*(1.3f+.2f*i);mote.Lavish=i>1;
            }
            // The butterfly leaves through the gap as the husks part.
            var perch=new Vector3(0,0,tall*.6f);
            var flutter=s.Hub("Butterfly",perch);
            for(int k=0;k<=10;k++){
                float u=k/10f,a=u*5+n;
                flutter.Path.Add(perch+new Vector3(.5f*u*MathF.Cos(a),.5f*u*MathF.Sin(a),1.5f*u+.12f*MathF.Sin(u*20)));
            }
            flutter.StartAt=close+.5f;flutter.Duration=.7f;flutter.EndAtDuration=true;
            On(s.Limb("Butterfly body",perch-SX*.12f,perch+SX*.12f,.07f,deep,Surface.Runestone),flutter);
            F30Wings(s,"Butterfly",flutter,perch,.42f,.34f,flame,34);
            On(s.Light("Butterfly glint",perch,.7f,flame,Surface.Spark,.6f),flutter);
            s.Lasts(close+1.2f);
            n++;
        }
        return hit-.2f;
    }

    // ── Grove Dryad · Rebirth · winged seed ──────────────────────────────────
    // Drawn for Light. A great gold winged seed spins down on its single wing and
    // lands point-first in marble-white soil at the centre of the party. It
    // splits and a shoot of pale light rises through each ally.
    float F30Rebirth(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.92f,.68f,.2f),deep=Rgb(.62f,.42f,.1f),marble=Rgb(.6f,.59f,.56f),sky=Rgb(.62f,.82f,.98f),vane=Rgb(.95f,.82f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),split=hit-born;
        const float lift=.12f,drift=.6f;
        c.Beats(formed:born+lift+drift+.1f,act:hit-.12f,settle:hit+.12f,end:hit+1.2f);
        var seat=K9Open(c.Centre,1.6f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(K9Dir(c)),1.15f);
        s.Floor("Soil shade",new(0,0,.04f),3.4f,Rgb(.1f,.09f,.07f),Surface.Veil,.6f).Blend=Blend.Alpha;
        Sprout(s.Ovoid("Soil",new(0,0,.02f),SZ,2.2f,.5f,marble,Surface.Masonry),0,.22f,.2f);
        var halo=s.Floor("Soil ring",new(0,0,.07f),3.2f,gold,Surface.Corona,.7f);
        halo.FadeIn=.2f;halo.SpinDegreesPerSecond=30;
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.3f;
            Sprout(s.Ovoid($"Clod {i}",new(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),.08f),SZ,.42f,.24f,marble*.85f,Surface.Masonry),.04f*i,.2f).Lavish=i%2==1;
        }
        // The seed turns about its own upright axis all the way down and stops as it plants.
        Vector3 rest=new(0,0,.62f),high=new(.9f,.3f,7.2f),point=rest-SZ*.5f;
        var seed=s.Hub("Seed",rest);
        seed.Path.AddRange([high,rest+SZ*.12f,rest]);seed.PathAt.AddRange([0,drift-.06f,drift]);
        seed.StartAt=lift;
        float turns=MathF.Tau*2.5f;
        seed.Animate=(p,t)=>{
            float u=Math.Clamp(t/drift,0,1);
            p.Node.Basis=new Basis(SZ,turns*(1-(1-u)*(1-u)))*p.Node.Basis;
        };
        float crack=split-lift;
        var halves=new Piece[2];
        for(int side=-1;side<=1;side+=2){
            var half=On(s.Hub($"Half {side}",point),seed);
            half.Hinge=SX;half.Turn.AddRange([(0,0),(crack-.04f,0),(crack+.08f,-side*34),(crack+.16f,-side*28)]);
            halves[(side+1)/2]=half;
            On(s.Ovoid($"Nut {side}",rest+SY*(side*.13f),SZ,.5f,1,side<0?gold:deep,Surface.Bronze),half);
            On(s.Limb($"Point {side}",rest+new Vector3(0,side*.08f,-.2f),point+new Vector3(0,side*.04f,-.25f),.34f,deep,Surface.Bronze,kind:Shape.Cone),half);
            On(s.Ovoid($"Ridge {side}",rest+new Vector3(0,side*.3f,.1f),SZ,.14f,.8f,gold,Surface.Bronze),half).Lavish=true;
        }
        var blade=new Vector3(-.3f,.35f,1).Normalized();
        On(s.Limb("Wing rib",rest+SZ*.35f,rest+SZ*.35f+blade*2.7f,.12f,gold,Surface.Bronze),halves[1]);
        On(K9Card(s,"Wing",rest+SZ*.35f,1,2.8f,vane,Surface.Feather,Aim(blade)),halves[1]);
        On(s.Light("Seed glow",rest,2.2f,gold,Surface.Corona,.7f),seed);
        Brief(s.Floor("Planted",new(0,0,.09f),3.6f,light,Surface.Wave,.8f),lift+drift,.45f,.2f);
        for(int i=0;i<3;i++){
            var dust=s.Light($"Soil dust {i}",new(.7f*MathF.Cos(i*2.1f),.7f*MathF.Sin(i*2.1f),.3f),1.3f,marble,Surface.Smoke,.45f);
            dust.Blend=Blend.Alpha;Brief(dust,lift+drift+.02f*i,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i>0;
        }
        Brief(s.Light("Split",rest,4.2f,light,Surface.Starburst,.95f),split-.03f,.36f,.3f);
        Brief(s.Streak("First shoot",point,new(0,0,4.4f),1.1f,sky,.85f),split,.7f,.3f);
        var sprout=s.Limb("Sprout",rest-SZ*.3f,rest+SZ*1.5f,.12f,sky,Surface.Plasma);
        Sprout(sprout,split,.3f);
        for(int side=-1;side<=1;side+=2)
            Sprout(s.Ovoid($"Seed leaf {side}",rest+new Vector3(0,side*.3f,1.35f),new(0,side*.5f,1),.5f,.14f,gold,Surface.Bronze),split+.12f,.25f);
        s.Lasts(split+1.15f);

        int n=0;
        foreach(int m in c.Marks){
            float tall=bodies.GetValueOrDefault(m,1.7f);
            var up=c.Stage(hit+.04f*n,Places[m]);
            Brief(up.Floor("Root ring",new(0,0,.08f),2.6f,gold,Surface.Corona,.8f),0,.8f,.3f);
            Brief(up.Streak("Shoot",new(0,0,.1f),new(0,0,tall+1.6f),.9f,sky,.85f),.02f,.7f,.3f);
            Brief(up.Streak("Shoot core",new(0,0,.1f),new(0,0,tall+1.2f),.35f,Colors.White.Lerp(sky,.3f),.9f),.04f,.5f,.3f);
            for(int i=0;i<2;i++){
                var frond=K9Card(up,$"Light leaf {i}",new(0,(i*2-1)*.1f,tall*.55f),.5f,.8f,gold,Surface.Leaf,new(-(i*2-1)*60,0,40*i),.8f);
                Brief(frond,.1f+.06f*i,.6f,.2f);frond.Travel=SZ*.6f;
            }
            Brief(up.Light("Reborn",new(0,0,tall*.6f),2.6f,light,Surface.Starburst,.85f),.05f,.4f,.4f);
            for(int i=0;i<4;i++){
                var mote=up.Light($"Mote {i}",new(.4f*MathF.Cos(i*1.6f+n),.4f*MathF.Sin(i*1.6f+n),.3f),.36f,i%2==0?gold:sky,Surface.Spark,.95f);
                Brief(mote,.06f*i,.6f);mote.Travel=SZ*(1.6f+.2f*i);mote.Lavish=i>1;
            }
            up.Lasts(.95f);
            n++;
        }
        return hit-.2f;
    }

    // ── Timbermaw · Club Swing · knotwood club ───────────────────────────────
    // The head of the club swells into a feathered burl knot for the swing. It
    // lands once and sheds splinters and a feather.
    float F31ClubSwing(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color walnut=Rgb(.36f,.22f,.12f),burl=Rgb(.5f,.32f,.16f),teal=Rgb(.12f,.6f,.58f),plume=Rgb(.85f,.14f,.12f);
        float hit=c.Contact;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.62f,.8f,1.5f);
            var s=c.Stage(hit-.22f,Places[m],Heading(dir));
            s.Floor("Scuff",new(0,0,.05f),2.2f,Rgb(.04f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var strike=new Vector3(-.3f,0,chest);
            // The head comes over the top and down on a turning haft.
            var club=s.Hub("Club",strike);
            club.Path.AddRange([strike+new Vector3(-1.1f,0,1.25f),strike+new Vector3(-.8f,0,1.15f),strike,strike+new Vector3(-.25f,0,.2f)]);
            club.PathAt.AddRange([0,.08f,.22f,.34f]);
            club.Hinge=SY;club.Turn.AddRange([(0,-55),(.08f,-45),(.22f,28),(.34f,14)]);
            club.Sizes.AddRange([(0,.35f),(.12f,1),(.22f,1.12f),(.3f,1)]);
            Piece K(Piece p){On(p,club);p.EndAtDuration=true;p.Duration=.5f;p.FadeOut=.12f;return p;}
            K(s.Limb("Haft",strike-SX*.2f,strike-SX*1.35f,.16f,walnut,Surface.Bark));
            K(s.Ovoid("Burl",strike,SX,.62f,.72f,burl,Surface.Bark));
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                K(s.Ovoid($"Knot {i}",strike+new Vector3(.1f-.07f*i,.24f*MathF.Cos(a),.24f*MathF.Sin(a)),SX,.3f,.3f,i%2==0?walnut:burl,Surface.Bark)).Lavish=i>1;
            }
            var band=K(s.Add("Paint band",Shape.Torus,strike-SX*.36f,.36f,.36f,teal,Surface.Runestone,Aim(SX)));
            band.Thickness=.3f;band.Segments=12;
            K(s.Ovoid("Paw daub",strike+new Vector3(.02f,0,.33f),SZ,.26f,.08f,teal,Surface.Runestone));
            for(int side=-1;side<=1;side+=2)
                K(K9Card(s,$"Feather {side}",strike-SX*.4f,.22f,.62f,plume,Surface.Feather,new(side*25,-115,0)));
            Brief(s.Light("Thwack",strike+SX*.2f,2.2f,light,Surface.Starburst,.95f),.2f,.22f,.3f);
            Brief(s.Floor("Thump",new(0,0,.08f),2.4f,main,Surface.Wave,.8f),.22f,.4f,.2f);
            for(int i=0;i<5;i++){
                float a=i*1.3f+.4f;
                var chip=s.Limb($"Splinter {i}",strike,strike+new Vector3(.2f,0,.12f),.07f,i%2==0?burl:walnut,Surface.Bark,kind:Shape.Cone);
                Arc(chip,strike,new Vector3(.2f+.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.7f+.2f*(i%3),8);
                Brief(chip,.22f+.01f*i,.42f);chip.SwingDegrees=320;chip.Lavish=i>2;
            }
            var shed=K9Card(s,"Shed feather",strike+SZ*.3f,.24f,.6f,plume,Surface.Feather,new(70,0,20));
            shed.Path.AddRange([strike+SZ*.3f,strike+new Vector3(.3f,.35f,.5f),strike+new Vector3(.15f,.6f,-.2f),new Vector3(.1f,.8f,.15f)]);
            Brief(shed,.24f,.5f);shed.SwingDegrees=140;
            s.Lasts(.78f);
        }
        return hit;
    }

    // ── Timbermaw · Paw Shield · round paw shield ────────────────────────────
    // A great round plank shield painted with a teal paw rolls on its rim across
    // the front of the party and settles upright. The paw glows and a small copy
    // of it hangs before each ally.
    float F31PawShield(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color plank=Rgb(.46f,.3f,.16f),dark=Rgb(.28f,.18f,.1f),teal=Rgb(.1f,.62f,.6f),plume=Rgb(.85f,.14f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1f),shine=hit-.25f-born,land=hit-born;
        c.Beats(formed:born+.62f,act:hit-.25f,settle:hit+.1f,end:hit+.95f);
        var front=c.Facing.Normalized();
        var seat=K9Open(c.Centre+front*2.1f,.9f,front);
        var s=c.Stage(born,seat,Heading(front));
        const float r=1.2f,travel=3.4f;
        Vector3 rest=new(0,0,r),start=new(0,travel,r);
        s.Floor("Shield shade",new(0,0,.05f),2.8f,Rgb(.04f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        // It rolls in from the side at the rate the ground passes under its rim, rocks once and stands.
        var roll=s.Hub("Roll",rest);
        roll.Path.AddRange([start,rest,rest,start]);
        roll.PathAt.AddRange([0,.5f,land+.45f,land+.9f]);
        roll.Animate=(p,t)=>{
            float gone=travel-p.Node.Position.Y;
            float rock=t>.5f&&t<.75f?.12f*MathF.Sin((t-.5f)*40)*(1-(t-.5f)*4):0;
            p.Node.Basis=new Basis(SX,(gone-travel)/r+rock)*p.Node.Basis;
        };
        Piece D(Piece p)=>On(p,roll);
        var disc=D(s.Add("Planks",Shape.Cylinder,rest,2*r,.18f,plank,Surface.Bark,new(0,90,0)));
        disc.Segments=28;
        var rim=D(s.Add("Rim",Shape.Torus,rest,2*r,2*r,dark,Surface.Runestone,new(0,90,0)));
        rim.Thickness=.07f;rim.Segments=28;
        for(int face=-1;face<=1;face+=2){
            for(int k=0;k<4;k++){
                float y=-.6f+.4f*k,half=MathF.Sqrt(r*r-y*y)*.94f;
                D(s.Limb($"Seam {face}/{k}",new(face*.1f,y,r-half),new(face*.1f,y,r+half),.05f,dark,Surface.Runestone)).Lavish=face<0||k%2==1;
            }
            D(s.Ovoid($"Pad {face}",new(face*.11f,0,r-.2f),SX,.85f,.1f,teal,Surface.Runestone));
            for(int k=0;k<4;k++){
                float a=Mathf.DegToRad(-60+40*k);
                D(s.Ovoid($"Toe {face}/{k}",new(face*.11f,.52f*MathF.Sin(a),r-.15f+.6f*MathF.Cos(a)),SX,.32f,.1f,teal,Surface.Runestone)).Lavish=face<0;
            }
        }
        for(int side=-1;side<=1;side+=2)
            D(K9Card(s,$"Feather {side}",new(0,side*1.05f,r+.55f),.26f,.8f,plume,Surface.Feather,new(180+side*17,0,90)));
        Brief(D(s.Light("Paw glow",rest+SX*.3f,2.3f,teal,Surface.Pawprint,.9f)),shine,land-shine+.35f,.6f);
        Brief(D(s.Light("Paw shine",rest,3.2f,light,Surface.Corona,.6f)),shine,land-shine+.2f,.5f);
        Brief(s.Floor("Settle",new(0,0,.08f),3,main,Surface.Wave,.8f),.5f,.45f,.3f);
        for(int i=0;i<2;i++){
            var dust=s.Light($"Rim dust {i}",new(0,.5f-i,.3f),1.5f,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
            dust.Blend=Blend.Alpha;Brief(dust,.48f+.04f*i,.5f,.5f);dust.Travel=SZ*.5f;dust.Lavish=i==1;
        }
        s.Lasts(land+.95f);

        int n=0;
        foreach(int m in c.Marks){
            var ward=c.Stage(hit+.03f*n,Places[m],Heading(front));
            float high=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.65f,.9f,1.6f);
            var at=new Vector3(.8f,0,high);
            var small=ward.Add("Small shield",Shape.Cylinder,at,.8f,.08f,plank,Surface.Bark,new(0,90,0));
            small.Segments=18;Brief(small,0,.75f,.3f);small.FadeOut=.1f;
            var edge=ward.Add("Small rim",Shape.Torus,at,.8f,.8f,dark,Surface.Runestone,new(0,90,0));
            edge.Thickness=.1f;Brief(edge,0,.75f,.3f);edge.FadeOut=.1f;
            Brief(ward.Light("Small paw",at+SX*.1f,.95f,teal,Surface.Pawprint,.95f),.03f,.72f,.4f);
            Brief(ward.Light("Granted",at,1.8f,light,Surface.Starburst,.7f),0,.3f,.4f);
            Brief(ward.Floor("Guard ring",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),.02f,.5f,.25f);
            ward.Lasts(.8f);
            n++;
        }
        return hit-.25f;
    }

    // ── Timbermaw · Log Slam · deadfall log ──────────────────────────────────
    // A peeled log is heaved up onto a forked stick so that it leans over the
    // target. The blow knocks the prop away and the log drops flat across the
    // target and rolls off.
    float F31LogSlam(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.58f,.44f,.26f),bark=Rgb(.33f,.21f,.12f),moss=Rgb(.24f,.5f,.18f),lash=Rgb(.8f,.14f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.75f),drop=hit-born,kick=drop-.13f;
        const float length=3.3f,lean=62;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(dir));
            var foot=new Vector3(0,-1.55f,.32f);
            s.Floor("Shade",new(0,-.4f,.05f),3.6f,Rgb(.04f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The log pivots on its grounded end. After the fall it slides off toward the far side.
            var slide=s.Hub("Slide",foot);
            slide.Path.AddRange([foot,foot,foot+SX*1.8f]);slide.PathAt.AddRange([0,drop+.22f,drop+.6f]);
            var tilt=On(s.Hub("Tilt",foot),slide);
            tilt.Hinge=SX;tilt.Turn.AddRange([(0,3),(.22f,lean+4),(.3f,lean),(kick,lean),(drop,4),(drop+.07f,11),(drop+.16f,3)]);
            Piece T(Piece p)=>On(p,tilt);
            var tip=foot+SY*length;
            var log=T(s.Limb("Log",foot,tip,.66f,wood,Surface.Bark));
            log.Segments=14;log.FadeIn=.12f;
            T(s.Ovoid("Butt",foot,SY,.52f,.1f,bark,Surface.Bark));
            T(s.Ovoid("Crown end",tip,SY,.52f,.1f,bark,Surface.Bark));
            Vector3[] around=[SX,new(-.7f,0,.7f),new(.7f,0,.7f),-SZ];
            for(int i=0;i<4;i++){
                T(s.Ovoid($"Bark patch {i}",foot+SY*(.55f+.75f*i)+around[i]*.3f,around[i],.6f,.12f,bark,Surface.Bark)).Lavish=i>1;
                if(i%2==0)T(s.Ovoid($"Moss {i}",foot+SY*(.95f+.75f*i)+around[i+1]*.31f,around[i+1],.5f,.1f,moss,Surface.Plasma));
            }
            for(int i=0;i<2;i++){
                var cord=T(s.Add($"Lashing {i}",Shape.Torus,foot+SY*(.45f+2.4f*i),.72f,.72f,lash,Surface.Runestone,new(90,0,0)));
                cord.Thickness=.16f;cord.Segments=14;
            }
            // The forked stick stands under the log until the blow sends it spinning.
            Vector3 heel=new(-.5f,.75f,0),fork=new(-.12f,-.5f,1.95f);
            var prop=s.Hub("Prop",heel);
            Arc(prop,heel,heel+new Vector3(1.7f,.9f,0),1.1f,8);
            for(int k=0;k<=8;k++)prop.PathAt.Add(kick+.42f*k/8f);
            prop.Hinge=SY;prop.Turn.AddRange([(0,0),(kick,0),(kick+.42f,320)]);
            Piece Stick(Piece p){On(p,prop);p.StartAt=.16f;p.FadeIn=.1f;p.EndAtDuration=true;p.Duration=kick+.29f;p.FadeOut=.12f;return p;}
            Stick(s.Limb("Prop stick",heel,fork,.14f,bark,Surface.Bark));
            Stick(s.Limb("Tine near",fork,fork+new Vector3(.12f,-.25f,.35f),.1f,bark,Surface.Bark,kind:Shape.Cone));
            Stick(s.Limb("Tine far",fork,fork+new Vector3(.1f,.22f,.3f),.1f,bark,Surface.Bark,kind:Shape.Cone));
            Brief(s.Light("Crash",new(0,0,1),2.8f,light,Surface.Starburst,.95f),drop-.02f,.26f,.3f);
            Brief(s.Floor("Thud",new(0,0,.08f),3.6f,main,Surface.Wave,.9f),drop,.45f,.2f);
            Brief(s.Floor("Second thud",new(0,0,.1f),2.8f,light,Surface.Wave,.7f),drop+.16f,.4f,.2f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var chip=s.Add($"Bark chip {i}",Shape.BevelBlock,default,.24f,.12f,i%2==0?bark:wood,Surface.Bark,new(i*50,20,i*80));
                Arc(chip,new(0,.4f*(i-1.5f),.5f),new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.1f),.9f,8);
                Brief(chip,drop+.01f*i,.45f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            for(int i=0;i<3;i++){
                var dust=s.Light($"Dust {i}",new(0,-1+i,.35f),1.9f,Rgb(.5f,.45f,.4f),Surface.Smoke,.5f);
                dust.Blend=Blend.Alpha;Brief(dust,drop+.03f*i,.6f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i==1;
            }
            s.Lasts(drop+.65f);
        }
        return hit;
    }

    // ── Timbermaw · Clan Sign · clan signpost ────────────────────────────────
    // Drawn for Light. A white birch pole is planted before the furbolg and a
    // carved plank with a gold claw glyph swings round on it to face the enemy.
    // The glyph flashes and a pale claw mark is stamped under each foe.
    float F31ClanSign(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color birch=Rgb(.6f,.6f,.57f),knot=Rgb(.2f,.18f,.17f),gold=Rgb(.92f,.68f,.2f),sky=Rgb(.62f,.82f,.98f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1f),swing=hit-.32f-born,land=hit-born;
        c.Beats(formed:born+.5f,act:hit-.32f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.9f+new Vector3(0,0,-.5f),.9f,dir);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,1.7f,main,light,false,land+.9f);
        var plant=s.Hub("Plant",Vector3.Zero);
        plant.Path.AddRange([SZ*4.5f,Vector3.Zero,Vector3.Zero,-SZ*3.6f]);
        plant.PathAt.AddRange([0,.16f,land+.5f,land+.85f]);
        Piece P(Piece p)=>On(p,plant);
        P(s.Limb("Pole",new(0,0,-.5f),new(0,0,3),.26f,birch,Surface.Ivory)).Segments=10;
        for(int i=0;i<4;i++){
            var ring=P(s.Add($"Birch band {i}",Shape.Torus,new(0,0,.45f+.62f*i),.27f,.27f,knot,Surface.Runestone));
            ring.Thickness=.22f;ring.Segments=10;ring.Lavish=i%2==1;
        }
        P(s.Ovoid("Cap",new(0,0,3.05f),SZ,.34f,.24f,gold,Surface.Bronze));
        Brief(s.Floor("Planted",new(0,0,.09f),2.4f,light,Surface.Wave,.8f),.16f,.4f,.2f);
        // The board hangs on the pole and swings round to show its glyph to the enemy.
        var board=P(s.Hub("Board",new(0,0,2.1f)));
        board.Hinge=SZ;board.Turn.AddRange([(0,165),(swing,165),(swing+.16f,-10),(swing+.24f,0)]);
        Piece B(Piece p)=>On(p,board);
        for(int i=0;i<3;i++){
            var slat=B(s.Limb($"Slat {i}",new(0,.16f,1.75f+.34f*i),new(0,1.75f,1.75f+.34f*i),.34f,i==1?birch*.88f:birch,Surface.Carving));
            slat.Segments=8;slat.StartAt=.2f+.05f*i;slat.FadeIn=.1f;
        }
        for(int face=-1;face<=1;face+=2)
            for(int i=0;i<3;i++){
                var claw=B(s.Limb($"Claw {face}/{i}",new(face*.19f,.5f+.36f*i,2.52f),new(face*.19f,.68f+.36f*i,1.7f),.12f,gold,Surface.Bronze,kind:Shape.Cone));
                claw.StartAt=.36f+.03f*i;claw.Lavish=face<0&&i!=1;
            }
        B(s.Limb("Bracket",new(0,.1f,2.62f),new(0,1.2f,2.74f),.07f,knot,Surface.Runestone)).StartAt=.25f;
        for(int i=0;i<2;i++)
            B(s.Ovoid($"Sky bead {i}",new(0,1.82f,1.72f+.5f*i),SZ,.16f,.2f,sky,Surface.Plasma)).StartAt=.4f;
        B(s.Light("Glyph glow",new(.25f,.95f,2.1f),1.6f,gold,Surface.Corona,.6f)).StartAt=swing+.2f;
        Brief(B(s.Light("Glyph flash",new(.3f,.95f,2.1f),2.8f,gold,Surface.Starburst,1)),swing+.2f,.34f,.3f);
        s.Lasts(land+.9f);

        int n=0;
        foreach(int m in c.Marks){
            var mark=c.Stage(hit+.02f*n,Places[m],Heading(dir));
            mark.Floor("Stamp shade",new(0,0,.05f),2.6f,Rgb(.06f,.05f,.03f),Surface.Veil,.5f).Blend=Blend.Alpha;
            Brief(mark.Streak("Stamp",new(0,0,3.4f),new(0,0,.2f),1.1f,sky,.8f),-.04f,.28f,.6f);
            Brief(mark.Floor("Claw mark",new(0,0,.09f),2.3f,sky,Surface.Pawprint,.95f),0,.8f,.5f);
            for(int i=-1;i<=1;i++)
                Brief(mark.Streak($"Gash {i}",new(-.7f,.3f*i,.12f),new(.7f,.3f*i+.12f,.12f),.34f,i==0?gold:sky,.9f),.03f*(i+1),.6f,.5f);
            Brief(mark.Floor("Stamp ring",new(0,0,.1f),3,gold,Surface.Wave,.8f),0,.45f,.2f);
            Brief(mark.Light("Marked",new(0,0,1.1f),2,light,Surface.Starburst,.8f),0,.26f,.3f);
            mark.Lasts(.85f);
            n++;
        }
        return born+swing;
    }

    // ── Timbermaw · Bear Lodge · lodge-pole frame ────────────────────────────
    // Lodge poles rise in a cone over the enemy line and the heavy smoke ring at
    // their top drops down through them onto the foes. Bark slabs peel off the
    // frame, fly back and stand before each ally.
    float F31BearLodge(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.4f,.26f,.14f),dark=Rgb(.26f,.17f,.1f),slab=Rgb(.36f,.42f,.3f),ochre=Rgb(.85f,.58f,.16f),soot=Rgb(.2f,.2f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),fall=hit-.22f-born,land=hit-born;
        c.Beats(formed:born+.62f,act:hit-.22f,settle:hit+.12f,end:hit+1.15f);
        var dir=K9Dir(c);
        float r=Math.Clamp(c.Spread*.8f,1.9f,3.1f);
        const float tall=3.7f;
        var s=c.Stage(born,c.Centre);
        Ground(s,Vector3.Zero,2*r+.4f,main,light,false,land+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,tall+.8f,.05f,.4f,land+.6f,.35f);
        Piece R(Piece p)=>On(p,rise);
        var apex=new Vector3(0,0,tall-.5f);
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9+.2f;
            var foot=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),-.2f);
            var through=apex+new Vector3(-.16f*MathF.Sin(a),.16f*MathF.Cos(a),0);
            var limb=R(s.Limb($"Pole {i}",foot,foot+(through-foot)*1.22f,.2f,i%3==0?dark:timber,Surface.Bark));
            limb.Segments=8;limb.StartAt=.03f*i;
            var paint=R(s.Add($"Paint {i}",Shape.Torus,foot+(through-foot)*.42f,.24f,.24f,ochre,Surface.Runestone,Aim(through-foot)));
            paint.Thickness=.3f;paint.Segments=10;paint.StartAt=.03f*i+.1f;paint.Lavish=i%2==1;
        }
        var lashing=R(s.Add("Lashing",Shape.Torus,apex,.7f,.7f,ochre,Surface.Runestone));
        lashing.Thickness=.22f;lashing.StartAt=.3f;

        // Bark sheets hang on the frame. One for each ally peels off after the blow and stands guard.
        var allies=Places.Keys.Where(id=>(id<0)==c.Who.Enemy).Take(5).ToArray();
        int count=Math.Max(3,allies.Length);
        float peel=land+.04f;
        const float flight=.4f;
        for(int j=0;j<count;j++){
            float a=(j+.5f)*MathF.Tau/count+.2f;
            var at=new Vector3(.6f*r*MathF.Cos(a),.6f*r*MathF.Sin(a),.4f*(tall-.5f));
            var sheet=R(s.Ovoid($"Bark slab {j}",at,new(MathF.Cos(a),MathF.Sin(a),.6f),1.35f,.2f,slab,Surface.Bark));
            sheet.StartAt=.3f+.05f*j;sheet.FadeIn=.1f;
            if(j>=allies.Length)continue;
            float leave=peel+.03f*j;
            sheet.EndAtDuration=true;sheet.Duration=leave-sheet.StartAt;sheet.FadeOut=0;
            var stand=W(Places[allies[j]]+dir*.85f-c.Centre)+SZ*.8f;
            var flown=s.Ovoid($"Ward slab {j}",at,W(dir),1.35f,.2f,slab,Surface.Bark);
            Arc(flown,at,stand,1.6f,10);
            for(int k=0;k<=10;k++)flown.PathAt.Add(flight*k/10f);
            flown.Hinge=SY;flown.Turn.AddRange([(0,0),(flight,360)]);
            Brief(flown,leave,flight+.6f);flown.FadeOut=.12f;
            Brief(s.Light($"Ward paw {j}",stand+W(dir)*.15f,1.1f,ochre,Surface.Pawprint,.9f),leave+flight,.6f,.4f);
            Brief(s.Floor($"Ward ring {j}",(stand with{Z=.08f})-W(dir)*.85f,2.6f,main,Surface.Wave,.8f),leave+flight,.5f,.25f);
        }

        // The smoke ring sits in the crown, then drops and widens over the whole line.
        var hoop=s.Add("Smoke ring",Shape.Torus,apex+SZ*.3f,1.1f,1.1f,soot,Surface.Plasma);
        hoop.Thickness=.3f;hoop.Segments=24;
        hoop.Path.AddRange([apex+SZ*.3f,apex+SZ*.3f,new Vector3(0,0,.5f)]);hoop.PathAt.AddRange([0,fall-.35f,land-.35f]);
        hoop.Sizes.AddRange([(0,.5f),(.15f,1),(fall-.35f,1),(land-.35f,2*r/1.1f*.92f)]);
        Brief(hoop,.35f,land+.1f);hoop.FadeOut=.2f;
        for(int i=0;i<3;i++){
            var wisp=s.Light($"Wisp {i}",apex+SZ*.6f,1.6f+.3f*i,soot,Surface.Smoke,.6f);
            wisp.Blend=Blend.Alpha;Brief(wisp,.4f+.16f*i,.7f,.5f);wisp.Travel=new Vector3(.3f,0,1.6f);wisp.Lavish=i==1;
        }
        Brief(s.Floor("Smother",new(0,0,.12f),2*r+2.4f,main,Surface.Wave,.9f),land,.6f,.15f);
        Brief(s.Floor("Ash",new(0,0,.1f),2*r+.8f,light,Surface.Fracture,.7f),land,.9f);
        s.Lasts(land+1.1f);
        foreach(int m in c.Marks){
            var blow=c.Stage(hit,Places[m]);
            Brief(blow.Light("Smothered",new(0,0,1),2.4f,light,Surface.Starburst,.9f),0,.28f,.3f);
            var cloud=blow.Light("Smoke",new(0,0,.7f),2.4f,soot,Surface.Smoke,.6f);
            cloud.Blend=Blend.Alpha;Brief(cloud,.03f,.8f,.6f);cloud.Travel=SZ*1.1f;cloud.Lavish=true;
            blow.Lasts(.85f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,30);
        Quake(c,born+.05f,.06f,.35f);
        return hit-.3f;
    }

    // ── Lost Banshee · Keepsake · silver locket ──────────────────────────────
    // A silver locket swings out on its chain from the banshee's hand and springs
    // open. A teal flame darts from it to the target and the locket snaps shut.
    float F32Keepsake(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silver=Rgb(.52f,.6f,.74f),shade=Rgb(.3f,.36f,.5f),teal=Rgb(.1f,.85f,.75f),rose=Rgb(.9f,.42f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.6f),land=hit-born;
        const float open=.3f;
        c.Beats(formed:born+.28f,act:born+open,settle:hit+.08f,end:hit+.7f);
        var dir=K9Dir(c);
        float reach=Math.Max(1.6f,new Vector3(c.Line.X,0,c.Line.Z).Length());
        var s=c.Stage(born,c.Source,Heading(dir));
        Vector3 hand=new(.55f,0,1.95f),hang=hand-SZ*.8f;
        var swing=s.Hub("Swing",hand);
        swing.Hinge=SY;swing.Turn.AddRange([(0,40),(.18f,-30),(.27f,-14),(land+.1f,-14),(land+.25f,20)]);
        swing.Sizes.AddRange([(0,.4f),(.12f,1)]);
        Piece S(Piece p)=>On(p,swing);
        for(int i=0;i<5;i++){
            var link=S(s.Add($"Link {i}",Shape.Torus,hand-SZ*(.08f+.12f*i),.12f,.12f,i%2==0?silver:shade,Surface.Bronze,i%2==0?new(90,0,0):new(90,0,90)));
            link.Thickness=.3f;link.Segments=8;link.Lavish=i%2==1;
        }
        S(s.Ovoid("Back",hang-SX*.04f,SX,.52f,.12f,silver,Surface.Bronze));
        S(s.Ovoid("Enamel",hang+SX*.02f,SX,.4f,.06f,rose,Surface.Plasma));
        var bail=S(s.Add("Bail",Shape.Torus,hang+SZ*.3f,.14f,.14f,shade,Surface.Bronze,new(90,0,0)));
        bail.Thickness=.3f;bail.Segments=8;
        // The lid is hinged at the top and flies up and forward.
        var lid=S(s.Hub("Lid",hang+new Vector3(.06f,0,.26f)));
        lid.Hinge=SY;lid.Turn.AddRange([(0,0),(open-.06f,0),(open+.03f,-118),(land+.02f,-118),(land+.08f,0)]);
        On(s.Ovoid("Lid shell",hang+SX*.07f,SX,.52f,.12f,silver,Surface.Bronze),lid);
        On(s.Ovoid("Lid gem",hang+SX*.14f,SX,.16f,.06f,rose,Surface.Plasma),lid);
        Brief(S(s.Light("Kept flame",hang+SX*.1f,.7f,teal,Surface.Flame,.9f)),open,land-open+.04f,.3f);
        Brief(S(s.Light("Snap",hang,1.1f,light,Surface.Starburst,.8f)),land+.08f,.18f,.4f);
        Vector3 from=new(.82f,0,1.2f),to=new(reach,0,1.1f),bend=from.Lerp(to,.5f)+SZ*.25f;
        float dart=Math.Max(.1f,land-open-.02f);
        var tongue=s.Light("Flame dart",from,.9f,teal,Surface.Flame,1);
        tongue.Path.AddRange([from,bend,to]);Brief(tongue,open+.02f,dart);tongue.FadeOut=.04f;
        var core=s.Light("Dart core",from,.4f,Colors.White.Lerp(teal,.4f),Surface.Spark,1);
        core.Path.AddRange([from,bend,to]);Brief(core,open+.02f,dart);core.FadeOut=.04f;
        var tail=s.Streak("Dart tail",from-SX*.9f,from,.34f,teal,.7f);
        tail.Path.AddRange([from-SX*.45f,bend-SX*.45f,to-SX*.45f]);Brief(tail,open+.04f,dart);tail.Lavish=true;
        s.Lasts(land+.3f);

        foreach(int m in c.Marks){
            var sting=c.Stage(hit,Places[m],Heading(dir));
            Brief(sting.Light("Sting",new(0,0,1.1f),1.9f,teal,Surface.Starburst,.95f),-.02f,.24f,.3f);
            Brief(sting.Floor("Hex ring",new(0,0,.08f),2.2f,main,Surface.Wave,.8f),0,.4f,.2f);
            for(int i=0;i<3;i++){
                var lick=sting.Light($"Cold flame {i}",new(.25f*(i-1),.2f*(1-i),.7f+.2f*i),.8f,i==1?rose:teal,Surface.Flame,.85f);
                Brief(lick,.03f*i,.5f,.5f);lick.Travel=SZ*.5f;lick.Lavish=i==2;
            }
            var grief=sting.Light("Grief",new(0,0,1.3f),1.5f,shade,Surface.Smoke,.5f);
            grief.Blend=Blend.Alpha;Brief(grief,.05f,.55f,.6f);grief.Travel=SZ*.7f;
            sting.Lasts(.65f);
        }
        return born+.14f;
    }

    // ── Lost Banshee · Weeping Harp · weeping harp ───────────────────────────
    // A tall harp rises among the enemy and its strings are swept once by no
    // hand. A ring of sound rolls out through every foe and the strings ice over
    // and snap.
    float F32WeepingHarp(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gilt=Rgb(.78f,.66f,.36f),violet=Rgb(.42f,.26f,.62f),ice=Rgb(.6f,.82f,1),frost=Rgb(.8f,.92f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1f),sweep=hit-.3f-born,land=hit-born;
        c.Beats(formed:born+.46f,act:hit-.3f,settle:hit+.1f,end:hit+.95f);
        var seat=K9Open(c.Centre,1.4f,-K9Dir(c));
        float far=c.Marks.Max(m=>Places[m].DistanceTo(seat))+.5f;
        // Unturned, so the frame stands flat to the camera.
        var s=c.Stage(born,seat);
        Ground(s,Vector3.Zero,2.4f,main,light,false,land+.9f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.6f,.05f,.3f,land+.5f,.33f);
        Piece R(Piece p)=>On(p,rise);
        Vector3 foot=new(.85f,0,.2f),crown=new(.85f,0,3.1f),shoulder=new(-.8f,0,2.55f),heel=new(.5f,0,.28f);
        R(s.Add("Base",Shape.BevelBlock,new(.55f,0,.14f),1.1f,.34f,violet,Surface.Carving));
        R(s.Limb("Pillar",foot,crown,.2f,gilt,Surface.Bronze)).Segments=10;
        R(s.Ovoid("Crown",crown+SZ*.12f,SZ,.36f,.4f,gilt,Surface.Bronze));
        R(s.Ovoid("Pillar foot",foot+SZ*.1f,SZ,.34f,.3f,gilt,Surface.Bronze));
        R(s.Limb("Soundbox",heel,shoulder,.4f,violet,Surface.Carving)).Segments=8;
        Vector3[] neck=[shoulder,new(-.45f,0,2.98f),new(.25f,0,2.78f),crown];
        for(int j=1;j<neck.Length;j++)R(s.Limb($"Neck {j}",neck[j-1],neck[j],.2f,gilt,Surface.Bronze)).StartAt=.04f*j;
        R(s.Ovoid("Scroll",shoulder+new Vector3(-.08f,0,.1f),SY,.4f,.22f,gilt,Surface.Bronze));
        // Seven strings run from the neck down to the soundbox, shortest at the shoulder.
        float Upper(float across)=>across<.25f?2.98f-(across+.45f)*.2857f:2.78f+(across-.25f)*.533f;
        float Lower(float across)=>across<.5f?.28f+(.5f-across)*1.746f:.3f;
        for(int i=0;i<7;i++){
            float x=-.5f+.19f*i;
            Vector3 top=new(x,0,Upper(x)),bottom=new(x,0,Lower(x)),mid=(top+bottom)*.5f;
            bool spare=i%2==1;
            var cord=R(s.Limb($"String {i}",bottom,top,.045f,ice,Surface.Ivory));
            cord.Segments=6;cord.StartAt=.3f+.02f*i;cord.EndAtDuration=true;cord.Duration=land-cord.StartAt;cord.FadeOut=0;
            Brief(R(s.Light($"Pluck {i}",mid,.7f,light,Surface.Spark,.9f)),sweep+.02f*i,.22f,.4f).Lavish=spare;
            var rime=R(s.Limb($"Rime {i}",bottom,top,.1f,frost,Surface.Plasma,.5f));
            Brief(rime,land-.12f,.14f);rime.FadeOut=.02f;rime.Lavish=spare;
            for(int half=0;half<2;half++){
                var snapped=R(s.Limb($"Snapped {i}/{half}",half==0?top:bottom,mid,.045f,frost,Surface.Ivory));
                snapped.Segments=6;snapped.Hinge=SY;snapped.Turn.AddRange([(0,0),(.26f,(half==0?70:-60)*(spare?-1:1))]);
                Brief(snapped,land,.34f);snapped.FadeOut=.12f;snapped.Lavish=spare;
            }
        }
        var stroke=R(s.Light("Unseen hand",new(-.6f,0,1.9f),1.3f,light,Surface.Corona,.7f));
        stroke.Path.AddRange([new Vector3(-.6f,0,2.3f),new Vector3(.75f,0,1.6f)]);Brief(stroke,sweep,.16f);
        for(int i=0;i<2;i++){
            var weep=s.Light($"Tear {i}",crown+new Vector3(-.5f*i,0,-.2f),.4f,ice,Surface.Spark,.9f);
            Brief(weep,sweep+.1f+.12f*i,.4f);weep.Travel=-SZ*2.2f;weep.Lavish=true;
        }
        // The note leaves as a widening ring at chest height and reaches the furthest foe on the hit.
        var note=s.Add("Sound ring",Shape.Torus,new(.1f,0,1.2f),1,1,ice,Surface.Plain,default,.6f);
        note.Thickness=.06f;note.Segments=32;
        Brief(note,sweep+.14f,land-sweep-.02f,.4f);note.GrowTo=2*far;note.FadeOut=.15f;
        Brief(s.Floor("Sound floor",new(0,0,.1f),2*far+1,main,Surface.Wave,.85f),sweep+.14f,land-sweep-.02f,.15f);
        Brief(s.Light("Chord",new(0,0,1.9f),3.4f,light,Surface.Starburst,.8f),sweep+.1f,.3f,.3f);
        Brief(s.Light("Snap",new(.1f,0,1.7f),2.6f,frost,Surface.Starburst,.9f),land-.02f,.24f,.3f);
        s.Lasts(land+.9f);

        int n=0;
        foreach(int m in c.Marks){
            var chill=c.Stage(hit,Places[m]);
            Brief(chill.Light("Note",new(0,0,1.1f),2,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(chill.Floor("Rime ring",new(0,0,.08f),2.6f,ice,Surface.Fracture,.8f),0,.7f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+n;
                var spot=new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),0);
                var shard=chill.Limb($"Icicle {i}",spot,spot+new Vector3(.15f*MathF.Cos(a),.15f*MathF.Sin(a),.7f+.15f*i),.24f,frost*.7f,Surface.Plasma,.7f,Shape.Cone);
                shard.Segments=6;Brief(shard,.02f*i,.6f,.2f);shard.Lavish=i==2;
            }
            chill.Lasts(.75f);
            n++;
        }
        return hit-.3f;
    }

    // ── Lost Banshee · Echo Theft · ear trumpet ──────────────────────────────
    // A brass ear trumpet stands up beside the target with its bell turned to it.
    // Round notes are pulled out of the target into the bell and puff from the
    // narrow end toward the banshee.
    float F32EchoTheft(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.32f,.58f,.5f),dark=Rgb(.18f,.34f,.3f),coral=Rgb(.92f,.46f,.38f),violet=Rgb(.5f,.3f,.78f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1f),pull=hit-.42f-born,land=hit-born;
        c.Beats(formed:born+.42f,act:hit-.42f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        int first=c.Marks[0];
        var seat=K9Open(Places[first]-dir*1.7f,.7f,-dir);
        var toward=Places[first]-seat;toward.Y=0;
        var fwd=toward.Length()>.3f?toward.Normalized():dir;
        var s=c.Stage(born,seat,Heading(fwd));
        Ground(s,Vector3.Zero,1.5f,main,light,false,land+.9f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.4f,.05f,.26f,land+.5f,.3f);
        Piece R(Piece p)=>On(p,rise);
        const float high=1.3f;
        R(s.Ovoid("Stand foot",new(0,0,.06f),SZ,.7f,.2f,dark,Surface.Bronze));
        R(s.Limb("Stand",Vector3.Zero,new(0,0,high-.1f),.1f,dark,Surface.Bronze));
        var cradle=new Vector3(0,0,high);
        // The horn rocks on its stand: tipped up while it waits, then down at the target to listen.
        var tilt=R(s.Hub("Tilt",cradle));
        tilt.Hinge=SY;tilt.Turn.AddRange([(0,-14),(pull-.1f,-14),(pull,8),(land+.1f,8),(land+.3f,-6)]);
        Piece T(Piece p)=>On(p,tilt);
        var mouth=cradle+SX*.9f;
        T(s.Limb("Tube",cradle-SX*.95f,cradle-SX*.2f,.14f,brass,Surface.Bronze));
        T(s.Limb("Throat",cradle-SX*.25f,cradle+SX*.25f,.28f,brass,Surface.Bronze));
        var bell=T(s.Limb("Bell",mouth-SX*.05f,cradle-SX*.05f,1.05f,brass,Surface.Bronze,kind:Shape.Cone));
        bell.Segments=20;
        T(s.Ovoid("Hollow",mouth-SX*.03f,SX,.9f,.06f,violet*.45f,Surface.Runestone));
        var lip=T(s.Add("Bell rim",Shape.Torus,mouth-SX*.05f,1.05f,1.05f,coral,Surface.Bronze,Aim(SX)));
        lip.Thickness=.08f;lip.Segments=24;
        T(s.Ovoid("Ear piece",cradle-SX*1.02f,SX,.24f,.2f,coral,Surface.Plasma));
        for(int i=0;i<2;i++){
            var ferrule=T(s.Add($"Ferrule {i}",Shape.Torus,cradle-SX*(.25f+.5f*i),.2f+.12f*(1-i),.2f+.12f*(1-i),dark,Surface.Bronze,Aim(SX)));
            ferrule.Thickness=.3f;ferrule.Segments=10;ferrule.Lavish=i==1;
        }
        // Four notes leave the target for the bell. The last one goes in on the hit.
        var floor=F30Local(Places[first],seat,fwd);
        var chest=floor+SZ*1.1f;
        const float glide=.2f;
        for(int i=0;i<4;i++){
            float leave=pull+(land-glide-pull)*i/3f;
            var note=s.Ovoid($"Note {i}",chest,SX,.26f,.26f,violet,Surface.Plasma);
            note.Path.AddRange([chest,chest.Lerp(mouth,.5f)+SZ*(.3f+.1f*(i%2)),mouth]);
            Brief(note,leave,glide);note.FadeOut=.03f;note.GrowTo=.6f;
            var ringing=s.Light($"Note light {i}",chest,.8f,i%2==0?violet:coral,Surface.Spark,.9f);
            ringing.Path.AddRange([chest,chest.Lerp(mouth,.5f)+SZ*(.3f+.1f*(i%2)),mouth]);Brief(ringing,leave,glide);ringing.Lavish=i%2==1;
            Brief(s.Light($"Taken {i}",chest,1.3f,light,Surface.Starburst,.7f),leave,.16f,.4f).Lavish=i%2==1;
        }
        Brief(s.Light("Hushed",chest,2.2f,light,Surface.Starburst,.9f),land-.02f,.26f,.3f);
        Brief(s.Floor("Hush ring",floor+SZ*.08f,2.4f,main,Surface.Wave,.8f),land,.45f,.2f);
        // What went in comes out of the narrow end as rings that run home to the caster.
        var ear=cradle-SX*1.08f;
        var home=F30Local(c.Source,seat,fwd)+SZ*1.25f;
        for(int i=0;i<3;i++){
            var puff=s.Add($"Echo {i}",Shape.Torus,ear,.4f,.4f,i==1?light:coral,Surface.Plain,Aim(home-ear),.6f);
            puff.Thickness=.1f;puff.Segments=16;
            puff.Path.AddRange([ear,home]);
            Brief(puff,land-.16f+.09f*i,.3f,.5f);puff.GrowTo=1.6f;
        }
        Brief(s.Light("Heard",home,2,light,Surface.Starburst,.8f),land+.3f,.3f,.4f);
        Brief(s.Floor("Quickened",home with{Z=.08f},2.4f,main,Surface.Wave,.8f),land+.32f,.45f,.25f);
        s.Lasts(land+.9f);
        return born+pull;
    }

    // ── Lost Banshee · Cold Embrace · pale clasping hands ────────────────────
    // A giant pale hand rises from floor mist on either side of the enemy line.
    // They close over the whole line, the fingers lock, and frost breath leaks
    // between them before they let go.
    float F32ColdEmbrace(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color skin=Rgb(.6f,.58f,.57f),knuckle=Rgb(.5f,.49f,.52f),mist=Rgb(.42f,.6f,.85f),nail=Rgb(.46f,.28f,.68f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),clasp=hit-born;
        c.Beats(formed:born+.55f,act:hit-.16f,settle:hit+.12f,end:hit+1.15f);
        // The hands stand either side of the widest spread of the line.
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f)along=K9Dir(c).Cross(Vector3.Up);
        along=along.Normalized();
        float size=Math.Clamp(c.Spread/3,1,1.35f);
        var s=c.Stage(born,c.Centre,Heading(along),size);
        float depth=c.Marks.Max(m=>MathF.Abs(F30Local(Places[m],c.Centre,along).Y))/size;
        float gap=Math.Max(1.75f,depth+1.15f),fold=Mathf.RadToDeg(MathF.Atan2(gap-.5f,3.6f));
        for(int side=-1;side<=1;side+=2){
            var wrist=new Vector3(0,side*gap,0);
            Ground(s,wrist,2.4f,main,light,true,clasp+1.1f);
            var rise=K9Rise(s,$"Rise {side}",wrist,4.4f,.05f,.38f,clasp+.72f,.33f);
            var hand=On(s.Hub($"Hand {side}",wrist),rise);
            hand.Hinge=SX;
            float open=-side*16,shut=side*fold;
            hand.Turn.AddRange([(0,open),(clasp-.16f,open),(clasp,shut),(clasp+.05f,shut-side*3),(clasp+.1f,shut),(clasp+.5f,shut),(clasp+.64f,open)]);
            Piece H(Piece p)=>On(p,hand);
            H(s.Limb($"Wrist {side}",wrist-SZ*.5f,wrist+SZ,.85f,skin,Surface.Ivory)).Segments=12;
            var cuff=H(s.Add($"Cuff {side}",Shape.Torus,wrist+SZ*.35f,1.05f,1.05f,mist,Surface.Plasma));
            cuff.Thickness=.2f;cuff.Segments=18;
            H(s.Ovoid($"Palm {side}",wrist+SZ*1.6f,SY,1.75f,.55f,skin,Surface.Ivory));
            H(s.Limb($"Thumb {side}",wrist+new Vector3(.8f,0,1.25f),wrist+new Vector3(1.25f,-side*.35f,2.15f),.34f,skin,Surface.Ivory));
            H(s.Ovoid($"Thumb nail {side}",wrist+new Vector3(1.28f,-side*.4f,2.2f),SZ,.26f,.3f,nail,Surface.Runestone));
            for(int i=0;i<4;i++){
                // The two hands' fingers are offset so that they mesh.
                float x=-.62f+.41f*i+side*.1f,len=i==1||i==2?1:.86f;
                var root=wrist+new Vector3(x,0,2.15f);
                var joint=root+new Vector3(0,-side*.16f,.95f*len);
                var tip=joint+new Vector3(0,-side*.42f,.75f*len);
                H(s.Limb($"Finger {side}/{i}",root,joint,.34f,skin,Surface.Ivory)).StartAt=.1f+.03f*i;
                var curl=H(s.Hub($"Curl {side}/{i}",joint));
                curl.Hinge=SX;curl.Turn.AddRange([(0,0),(clasp-.1f,0),(clasp+.02f,side*42),(clasp+.5f,side*42),(clasp+.62f,0)]);
                On(s.Ovoid($"Knuckle {side}/{i}",joint,SZ,.36f,.36f,knuckle,Surface.Ivory),curl).Lavish=i%2==1;
                On(s.Limb($"Fingertip {side}/{i}",joint,tip,.28f,skin,Surface.Ivory),curl);
                On(s.Ovoid($"Nail {side}/{i}",tip+new Vector3(0,-side*.05f,.02f),SZ,.24f,.3f,nail,Surface.Runestone),curl);
            }
            for(int i=0;i<3;i++){
                var fog=s.Light($"Mist {side}/{i}",new(-1+i,side*gap,.4f),2.4f,mist,Surface.Smoke,.4f);
                Brief(fog,.03f*i,.9f,.5f);fog.Travel=SZ*.5f;fog.Lavish=i==1;
            }
        }
        Brief(s.Light("Clasp",new(0,0,2.6f),5,light,Surface.Starburst,.9f),clasp-.02f,.34f,.3f);
        Brief(s.Floor("Chill",new(0,0,.12f),2*gap+3.2f,main,Surface.Wave,.9f),clasp,.6f,.15f);
        Brief(s.Floor("Hoar",new(0,0,.1f),2*gap+1.6f,light,Surface.Fracture,.7f),clasp,.9f);
        for(int i=0;i<6;i++){
            var breath=s.Light($"Breath {i}",new(-1.5f+.6f*i,.15f*(i%2*2-1),2.4f+.2f*(i%3)),1.9f,mist.Lerp(Colors.White,.4f),Surface.Smoke,.5f);
            Brief(breath,clasp+.06f+.05f*i,.7f,.5f);breath.Travel=SZ*1.1f;breath.Lavish=i%2==1;
        }
        s.Lasts(clasp+1.1f);
        foreach(int m in c.Marks){
            var held=c.Stage(hit,Places[m]);
            Brief(held.Light("Held",new(0,0,1.1f),2.2f,light,Surface.Starburst,.85f),0,.28f,.3f);
            Brief(held.Floor("Frost",new(0,0,.08f),2.6f,mist,Surface.Wave,.8f),.02f,.5f,.2f).Lavish=true;
            held.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.4f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.8f,30);
        Quake(c,born+.06f,.06f,.35f);
        return hit-.2f;
    }

    // ── Lost Banshee · Grieving Veil · beaded veil ───────────────────────────
    // Drawn for Light. A gold hoop hung with strings of marble beads sweeps
    // through the enemy line like a curtain and each string catches a bright
    // tear. The hoop returns to hang over the banshee and the beads rain their
    // light down on her.
    float F32GrievingVeil(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.59f,.56f),gold=Rgb(.92f,.68f,.2f),sky=Rgb(.62f,.82f,.98f),thread=Rgb(.7f,.52f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),pass=hit-born,go=pass-.35f,back=pass+.6f;
        c.Beats(formed:born+.5f,act:hit-.35f,settle:hit+.12f,end:hit+1.3f);
        var dir=K9Dir(c);
        float reach=Math.Max(2.5f,new Vector3(c.Line.X,0,c.Line.Z).Length());
        float wide=Math.Clamp(c.Spread*1.05f,2.3f,3.4f);
        var s=c.Stage(born,c.Source,Heading(dir));
        Vector3 home=new(.1f,0,3.3f),through=new(reach,0,3.2f),far=new(reach+1.1f,0,3.2f);
        // The hoop forms over the caster, sweeps out through the line and comes back. It tips with its travel.
        var hoop=s.Hub("Hoop",home);
        hoop.Path.AddRange([home+SZ*.6f,home,home,through,far,home,home]);
        hoop.PathAt.AddRange([0,.3f,go,pass,pass+.12f,back,back+.6f]);
        hoop.Hinge=SY;hoop.Turn.AddRange([(0,0),(go,0),(go+.12f,-12),(pass+.1f,-10),(pass+.28f,12),(back,8),(back+.12f,0)]);
        hoop.Sizes.AddRange([(0,.3f),(.3f,1)]);
        Piece V(Piece p)=>On(p,hoop);
        var band=V(s.Add("Gold hoop",Shape.Torus,home,wide,wide,gold,Surface.Bronze));
        band.Thickness=.05f;band.Segments=32;
        V(s.Ovoid("Hanger",home+SZ*.75f,SZ,.24f,.3f,gold,Surface.Bronze));
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            V(s.Limb($"Chain {i}",home+new Vector3(wide*.5f*MathF.Cos(a),wide*.5f*MathF.Sin(a),0),home+SZ*.75f,.04f,thread,Surface.Bronze)).Lavish=i>0;
        }
        const int strings=10;
        for(int i=0;i<strings;i++){
            float a=i*MathF.Tau/strings+.2f,hung=1.9f+.25f*(i%3);
            var top=home+new Vector3(wide*.5f*MathF.Cos(a),wide*.5f*MathF.Sin(a),0);
            bool spare=i%2==1;
            var cord=V(s.Limb($"Thread {i}",top,top-SZ*hung,.035f,thread,Surface.Bronze));
            cord.Segments=6;cord.StartAt=.1f+.03f*i;cord.Lavish=spare;
            for(int k=0;k<3;k++){
                var bead=V(s.Ovoid($"Bead {i}/{k}",top-SZ*(hung*(.3f+.3f*k)),SZ,.2f,.24f,k==2?sky:marble,k==2?Surface.Plasma:Surface.Ivory));
                bead.StartAt=.14f+.03f*i+.04f*k;bead.Lavish=spare;
            }
            // Each string carries a caught tear home.
            var tear=V(s.Light($"Tear {i}",top-SZ*(hung*.9f),.6f,sky,Surface.Spark,.95f));
            tear.StartAt=pass+.02f*i;tear.EndAtDuration=true;tear.Duration=back+.25f-tear.StartAt;tear.Lavish=spare;
        }
        foreach(int m in c.Marks){
            var at=F30Local(Places[m],c.Source,dir);
            Brief(s.Light($"Grief {m}",at+SZ*1.2f,2.2f,light,Surface.Starburst,.9f),pass,.28f,.3f);
            Brief(s.Floor($"Hush {m}",at+SZ*.08f,2.6f,gold,Surface.Wave,.8f),pass,.5f,.2f);
            var caught=s.Light($"Caught tear {m}",at+SZ*1.3f,.8f,sky,Surface.Spark,1);
            caught.Path.AddRange([at+SZ*1.3f,at+SZ*2.2f]);Brief(caught,pass,.22f);
            Brief(s.Streak($"Veil wake {m}",at+new Vector3(-1.1f,0,1.6f),at+new Vector3(.6f,0,1.6f),1.6f,sky,.5f),pass-.05f,.3f,.6f).Lavish=true;
        }
        // Over the caster again, the beads let their light fall on her.
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var from=home+new Vector3(wide*.42f*MathF.Cos(a),wide*.42f*MathF.Sin(a),-1.9f);
            var rain=s.Streak($"Light rain {i}",from+SZ*.5f,from,.22f,i%2==0?sky:Colors.White.Lerp(gold,.4f),.9f);
            rain.Path.AddRange([from,new Vector3(.25f*MathF.Cos(a),.25f*MathF.Sin(a),.9f)]);
            Brief(rain,back+.06f+.04f*i,.3f);rain.Lavish=i%2==1;
        }
        Brief(s.Light("Consoled",new(0,0,1.2f),2.8f,light,Surface.Corona,.8f),back+.15f,.6f,.4f);
        Brief(s.Floor("Solace",new(0,0,.08f),2.8f,gold,Surface.Wave,.8f),back+.2f,.5f,.25f);
        s.Lasts(back+.7f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        return hit-.35f;
    }
}
