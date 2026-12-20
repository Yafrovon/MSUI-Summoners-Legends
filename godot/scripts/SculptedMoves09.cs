using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Carrion Kite, the Centaur Skirmisher and the Marsh
// Crocolisk: every basic, second skill and alternate signature that is theirs
// alone. Each is written in the colours of its subject and regraded by the
// caster's element, except the three drawn outright for the one element that
// owns them.
public partial class Valley
{
    static Sculptor[] Moves09Table()=>[
        new("kind:27:0","hook beak",(v,c)=>v.F27BeakTear(c),.06f,CastMode.Close),
        new("shelf:kind:27:1:Gust","dust devil",(v,c)=>v.F27Thermal(c),.07f),
        new("kind:27:1:Drain","wishbone",(v,c)=>v.F27Scavenge(c),.08f,CastMode.Close),
        new("kind:27:2:Ambush","scaled legs",(v,c)=>v.F27TalonDive(c),.2f,CastMode.Close),
        new("kind:27:2:DrainLife","vulture kettle",(v,c)=>v.F27CarrionFeast(c),.14f),
        new("kind:28:0","broad spearhead",(v,c)=>v.F28SpearJab(c),.06f,CastMode.Close),
        new("kind:28:1:Rally","horsetail standard",(v,c)=>v.F28HorsetailStandard(c),0),
        new("shelf:kind:28:1:Volley","fringed quiver",(v,c)=>v.F28BarbedRain(c),.1f),
        new("kind:28:2:Ambush","scythed axle",(v,c)=>v.F28FlankingRun(c),.2f,CastMode.Close),
        new("kind:28:2:Execute","obsidian lance",(v,c)=>v.F28RiderLance(c),.24f,CastMode.Close),
        new("kind:29:0","duckweed wake",(v,c)=>v.F29MarshLunge(c),.06f,CastMode.Close),
        new("kind:29:1:Pounce","giant lily pad",(v,c)=>v.F29LilyLunge(c),.1f,CastMode.Close),
        new("kind:29:1:Rip","jade tooth row",(v,c)=>v.F29Lockjaw(c),.1f,CastMode.Close),
        new("kind:29:1:Drain","whirlpool float",(v,c)=>v.F29Undertow(c),.06f),
        new("kind:29:2:DrainLife","throat sac",(v,c)=>v.F29Swallow(c),.14f)];

    // ── Carrion Kite · Beak Tear · hook beak ─────────────────────────────────
    // A great hooked beak sheath forms over the target on the kite's side, tears
    // once downward, then splits and falls away in two halves.
    float F27BeakTear(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color horn=Rgb(.6f,.5f,.24f),slate=Rgb(.27f,.32f,.42f),blood=Rgb(.78f,.07f,.06f);
        float hit=c.Contact;
        const float lead=.3f;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.3f,Rgb(.06f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var root=new Vector3(-1.05f,0,tall+.5f);
            var beak=s.Hub("Beak",root);
            beak.Hinge=SY;beak.Turn.AddRange([(0,-40),(lead-.1f,-40),(lead,36),(lead+.12f,28)]);
            beak.Sizes.AddRange([(0,.2f),(.14f,1)]);
            beak.Duration=lead+.14f;beak.EndAtDuration=true;
            Piece B(Piece part)=>On(part,beak);
            B(s.Ovoid("Cere",root,SX,.5f,.5f,slate,Surface.Runestone));
            B(s.Limb("Upper",root,root+new Vector3(.8f,0,-.02f),.46f,horn,Surface.Ivory));
            B(s.Limb("Hook",root+new Vector3(.74f,0,0),root+new Vector3(1.12f,0,-.52f),.36f,horn,Surface.Ivory,kind:Shape.Cone));
            B(s.Limb("Lower",root+new Vector3(.05f,0,-.24f),root+new Vector3(.66f,0,-.3f),.26f,slate,Surface.Runestone,kind:Shape.Cone));
            B(s.Limb("Ridge",root+new Vector3(.1f,0,.2f),root+new Vector3(.7f,0,.16f),.14f,slate,Surface.Runestone));
            B(s.Light("Glint",root+new Vector3(1.1f,0,-.5f),.6f,light,Surface.Spark,.9f));
            Brief(s.Streak("Tear",new(-.25f,0,tall+.3f),new(.25f,0,tall*.35f),.7f,blood,.9f),lead-.02f,.3f,.4f);
            Brief(s.Light("Bite",new(0,0,tall*.7f),2.1f,light,Surface.Starburst,.95f),lead-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),lead,.4f,.2f);
            for(int side=-1;side<=1;side+=2){
                var from=new Vector3(.2f,side*.1f,tall*.8f);
                var shell=s.Limb($"Shell {side}",from,from+new Vector3(.6f,0,-.1f),.34f,horn,Surface.Ivory,kind:Shape.Cone);
                Arc(shell,from,new Vector3(.7f,side*1.2f,.1f),.5f,8);
                Brief(shell,lead+.12f,.42f);shell.SwingDegrees=side*240;
            }
            for(int i=0;i<4;i++){
                float a=i*1.7f+.4f;
                var drop=s.Add($"Drop {i}",Shape.Sphere,default,.13f,.13f,blood,Surface.Plasma);
                Arc(drop,new(.1f,0,tall*.6f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.5f+.15f*(i%2),6);
                Brief(drop,lead+.01f*i,.36f);drop.Lavish=i>1;
            }
            s.Lasts(lead+.6f);
        }
        return hit;
    }

    // ── Carrion Kite · Thermal · dust devil ──────────────────────────────────
    // A funnel of ochre rings spins up beside the kite, walks across the enemy
    // line dragging grit and three feathers, then unravels from the top.
    float F27Thermal(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ochre=Rgb(.62f,.44f,.16f),slate=Rgb(.3f,.4f,.58f),rust=Rgb(.6f,.2f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),pass=hit-born;
        c.Beats(formed:born+.32f,act:hit-.3f,settle:hit+.1f,end:hit+.85f);
        var dir=K9Dir(c);
        var start=K9Open(c.Source+dir*1.7f+new Vector3(0,0,-1.1f),1,dir);
        var across=c.Centre-start;across.Y=0;
        if(across.Length()<.5f)across=dir*2;
        float far=across.Length(),gone=pass+.34f;
        var s=c.Stage(born,start,Heading(across));
        var devil=s.Hub("Devil",default);
        devil.Path.AddRange([Vector3.Zero,Vector3.Zero,new(far,0,0),new(far+1.6f,0,0)]);
        devil.PathAt.AddRange([0,Math.Max(.1f,pass-.36f),pass,pass+.3f]);
        Piece D(Piece part)=>On(part,devil);
        var scour=D(s.Floor("Scour",new(0,0,.05f),2.4f,Rgb(.1f,.06f,.03f),Surface.Veil,.55f));
        scour.Blend=Blend.Alpha;scour.FadeIn=.15f;
        var whirl=D(s.Floor("Whirl",new(0,0,.08f),2.8f,main,Surface.Accretion,.6f));
        whirl.SpinDegreesPerSecond=-300;whirl.FadeIn=.2f;
        const int rings=7;
        for(int i=0;i<rings;i++){
            float f=i/(float)(rings-1),z=.3f+3.1f*f,wide=.7f+.5f*f+2*f*f;
            float begin=.04f*i,until=gone+.05f*(rings-1-i),span=until-begin;
            var ring=D(s.Add($"Ring {i}",Shape.Torus,new(0,0,z),wide,wide,i%3==2?rust:ochre,Surface.Runestone));
            ring.Thickness=.14f;ring.Segments=20;
            // The top ring leaves first.
            ring.StartAt=begin;ring.Duration=span;ring.EndAtDuration=true;ring.FadeOut=.12f;
            ring.Sizes.AddRange([(0,.15f),(.2f,1),(span-.14f,1),(span,1.5f)]);
            float phase=i*1.1f,sway=.05f+.1f*f;
            ring.Animate=(piece,time)=>piece.Node.Position+=new Vector3(sway*MathF.Cos(time*11+phase),sway*MathF.Sin(time*11+phase),0);
            if(i%2==0)continue;
            var veil=D(s.Floor($"Dust {i}",new(0,0,z),wide*1.5f,i%4==1?slate:ochre,Surface.Accretion,.5f));
            veil.SpinDegreesPerSecond=-420+40*i;veil.StartAt=begin;veil.Duration=span;veil.EndAtDuration=true;
            veil.FadeIn=.15f;veil.FadeOut=.15f;veil.Lavish=i==3;
        }
        var core=D(s.Streak("Core",new(0,0,.2f),new(0,0,3.4f),1.3f,light,.35f));
        core.FadeIn=.2f;core.Duration=gone;core.EndAtDuration=true;
        var grit=D(s.Light("Grit",new(0,0,1.2f),2.2f,ochre,Surface.Smoke,.4f));
        grit.Sparks=(ochre,30,2.4f,1.3f);grit.Duration=gone;grit.EndAtDuration=true;
        var orbit=D(s.Hub("Orbit",default));
        orbit.Hinge=SZ;orbit.Turn.AddRange([(0,0),(.3f,-200),(gone,-1500)]);
        for(int i=0;i<3;i++){
            float a=i*2.1f,r=.7f+.4f*i,z=1+.85f*i;
            var feather=On(K9Card(s,$"Feather {i}",new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z),.34f,.95f,slate,Surface.Feather,
                new(25,0,Mathf.RadToDeg(a)+90)),orbit);
            feather.StartAt=.1f+.05f*i;feather.Duration=gone-.1f-.05f*i;feather.EndAtDuration=true;feather.FadeOut=.2f;
        }
        s.Lasts(gone+.35f);
        foreach(int m in c.Marks){
            var gust=c.Stage(hit-.05f,Places[m],Heading(across));
            Brief(gust.Floor("Gust ring",new(0,0,.09f),3,main,Surface.Wave,.85f),.05f,.45f,.2f);
            Brief(gust.Floor("Scuff",new(0,0,.07f),2.6f,ochre,Surface.Accretion,.6f),0,.6f,.4f).SpinDegreesPerSecond=-260;
            for(int k=0;k<2;k++){
                int side=k*2-1;
                Brief(gust.Streak($"Drag {k}",new(-1.1f,.4f*side,.5f+.5f*k),new(1.1f,-.3f*side,.8f+.5f*k),.5f,k==0?light:main,.8f),.03f*k,.34f,.5f).Lavish=k==1;
            }
            var puff=gust.Light("Grit",new(0,0,.6f),2,Rgb(.55f,.45f,.3f),Surface.Smoke,.45f);
            Brief(puff,.05f,.7f,.5f);puff.Travel=new Vector3(.6f,0,.7f);
            gust.Lasts(.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Scatter(fx,c.Pal,Up*.4f,0,.7f,20);
        Quake(c,hit,.04f,.3f);
        return born+.1f;
    }

    // ── Carrion Kite · Scavenge · wishbone ───────────────────────────────────
    // A glowing wishbone stands across the target. It snaps on the blow and
    // the larger half is carried back to the kite's place and sinks into it.
    float F27Scavenge(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.57f,.46f),marrow=Rgb(.86f,.42f,.5f),teal=Rgb(.15f,.8f,.75f);
        float hit=c.Contact,lead=Math.Min(.5f,hit-.05f);
        float reach=Math.Max(1.5f,c.Line.Length());
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            s.Floor("Shade",new(0,0,.05f),2.4f,Rgb(.02f,.05f,.06f),Surface.Veil,.55f).Blend=Blend.Alpha;
            var apex=new Vector3(.2f,0,tall+.45f);
            var home=new Vector3(-reach,0,1.2f);
            // The prize: the stem and one arm on a carrier that flies home.
            var prize=s.Hub("Prize",apex);
            prize.Path.AddRange([apex,apex]);prize.PathAt.AddRange([0,lead+.1f]);
            for(int k=1;k<=10;k++){
                float f=k/10f;
                prize.Path.Add(apex.Lerp(home,f)+SZ*(4*f*(1-f)*1.3f));prize.PathAt.Add(lead+.1f+.6f*f);
            }
            prize.Sizes.AddRange([(0,.25f),(.16f,1),(lead+.52f,1),(lead+.72f,.2f)]);
            prize.Duration=lead+.74f;prize.EndAtDuration=true;
            Piece P(Piece part)=>On(part,prize);
            var crown=apex+new Vector3(.12f,0,.5f);
            var kept=apex+new Vector3(-.55f,.72f,-1.1f);
            P(s.Limb("Stem",apex,crown,.22f,ivory,Surface.Ivory));
            P(s.Ovoid("Knob",crown,SZ,.3f,.3f,marrow,Surface.Plasma));
            P(s.Ovoid("Fork",apex,SZ,.3f,.3f,ivory,Surface.Ivory));
            P(s.Limb("Arm",apex,kept,.18f,ivory,Surface.Ivory));
            P(s.Ovoid("Knuckle",kept,SZ,.26f,.26f,marrow,Surface.Plasma));
            P(s.Limb("Arm glow",apex,kept,.32f,teal,Surface.Plasma,.4f));
            P(s.Limb("Stem glow",apex,crown,.36f,teal,Surface.Plasma,.4f));
            P(s.Light("Marrow light",apex,1.6f,teal,Surface.Spark,.7f));
            // The lost arm stays behind and drops.
            var lost=apex+new Vector3(-.55f,-.72f,-1.1f);
            var arm=s.Limb("Lost arm",apex,lost,.18f,ivory,Surface.Ivory);
            arm.Path.AddRange([apex,apex,apex+new Vector3(-.2f,-.5f,-tall*.8f)]);arm.PathAt.AddRange([0,lead+.02f,lead+.4f]);
            arm.Sizes.AddRange([(0,.25f),(.16f,1)]);
            arm.Duration=lead+.42f;arm.EndAtDuration=true;arm.FadeOut=.12f;
            Brief(s.Light("Snap",apex,2.2f,light,Surface.Starburst,.95f),lead-.02f,.24f,.3f);
            Brief(s.Streak("Crack",apex+new Vector3(0,-.5f,.3f),apex+new Vector3(0,.4f,-.3f),.4f,light,.9f),lead-.02f,.2f,.5f);
            for(int i=0;i<4;i++){
                float a=i*1.6f+.3f;
                var chip=s.Add($"Chip {i}",Shape.Sphere,default,.11f,.11f,marrow,Surface.Plasma);
                Arc(chip,apex,apex+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),-tall*.7f),.4f,6);
                Brief(chip,lead+.01f*i,.34f);chip.Lavish=i>1;
            }
            Brief(s.Floor("Sapped",new(0,0,.09f),2.8f,main,Surface.Wave,.8f),lead,.42f,.2f);
            var sink=s.Light("Sink",new(0,0,tall*.7f),1.4f,teal,Surface.Spark,.8f);
            Brief(sink,lead,.36f,.8f);sink.Travel=-SZ*.5f;sink.Lavish=true;
            Brief(s.Light("Fed",home,2.2f,teal,Surface.Starburst,.9f),lead+.66f,.3f,.3f);
            Brief(s.Floor("Fed ring",new(-reach,0,.09f),2.4f,light,Surface.Wave,.7f),lead+.68f,.4f,.2f).Lavish=true;
            s.Lasts(lead+1.1f);
        }
        return hit;
    }

    // ── Carrion Kite · Talon Dive · scaled legs ──────────────────────────────
    // Two huge scaled legs drop out of a cloud puff over the target. One foot
    // tears a plate away, then both stamp down in turn and the toes clench.
    float F27TalonDive(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shin=Rgb(.66f,.52f,.14f),claw=Rgb(.22f,.2f,.3f),storm=Rgb(.26f,.36f,.58f);
        float hit=c.Contact,lead=Math.Min(.75f,hit-.05f),clench=lead+.32f;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.5f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line),girth);
            s.Floor("Shade",new(0,0,.05f),3.6f,Rgb(.03f,.03f,.06f),Surface.Veil,.7f).Blend=Blend.Alpha;
            // The enemy stands under the top edge. The legs come down left and right of the target as the
            // camera sees it, feet on the floor, and lean in under a low cloud, so the pair stays in the frame
            // and clear of the name plate.
            var flank=new Vector3(.68f,-.6f,0);
            for(int i=0;i<4;i++){
                var puff=s.Light($"Cloud {i}",flank*(-.75f+.5f*i)+SZ*(2.55f+.12f*(i%2)),1.4f,storm,Surface.Smoke,.7f);
                puff.Blend=Blend.Alpha;puff.StartAt=.03f*i;puff.Duration=lead+1-.03f*i;puff.EndAtDuration=true;
                puff.FadeIn=.15f;puff.FadeOut=.25f;puff.GrowFrom=.5f;puff.Lavish=i==3;
            }
            for(int leg=0;leg<2;leg++){
                int side=1-leg*2;
                var foot=flank*side;
                var up=(SZ-foot*.2f).Normalized();
                var ankle=foot+SZ*.62f;
                var crown=ankle+up*1.75f;
                // The carrier sits at the crown inside the cloud, so the leg grows down out of the puff and
                // draws back up into it instead of travelling in from above the screen.
                var limb=s.Hub($"Leg {leg}",crown);
                // The first foot swipes the plate away before it stamps. The second stamps a beat later.
                if(leg==0){
                    limb.Path.AddRange([crown+SZ*.45f,crown+SZ*.35f,crown+SZ*.35f,crown+SZ*.6f-foot*.5f,crown+SZ*.55f,crown,crown+SZ*.12f,crown+SZ*.12f,crown+SZ*.45f]);
                    limb.PathAt.AddRange([0,.22f,lead-.36f,lead-.28f,lead-.14f,lead,lead+.1f,lead+.6f,lead+.9f]);
                    limb.Sizes.AddRange([(0,.25f),(.22f,1),(lead+.6f,1),(lead+.9f,.25f)]);
                }else{
                    limb.Path.AddRange([crown+SZ*.45f,crown+SZ*.35f,crown+SZ*.35f,crown,crown+SZ*.12f,crown+SZ*.12f,crown+SZ*.45f]);
                    limb.PathAt.AddRange([.04f,.26f,lead+.08f,lead+.2f,lead+.3f,lead+.6f,lead+.9f]);
                    limb.Sizes.AddRange([(0,.25f),(.04f,.25f),(.26f,1),(lead+.6f,1),(lead+.9f,.25f)]);
                }
                limb.Duration=lead+.92f;limb.EndAtDuration=true;
                On(s.Limb($"Shank {leg}",ankle,ankle+up*1.7f,.4f,shin,Surface.Plasma),limb);
                On(s.Ovoid($"Ankle {leg}",ankle,SZ,.55f,.55f,shin,Surface.Plasma),limb);
                for(int j=0;j<3;j++){
                    var band=On(s.Add($"Scute {leg}/{j}",Shape.Torus,ankle+up*(.3f+.36f*j),.48f,.48f,claw,Surface.Runestone,Aim(up)),limb);
                    band.Thickness=.16f;band.Segments=12;band.Lavish=j==1;
                }
                On(s.Limb($"Feathers {leg}",crown,ankle+up*.95f,.95f,storm,Surface.Runestone,kind:Shape.Cone),limb).Segments=10;
                for(int k=0;k<4;k++){
                    float a=k==3?MathF.PI:(k-1)*.7f;
                    var d=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                    var knuckle=On(s.Hub($"Knuckle {leg}/{k}",ankle+d*.16f),limb);
                    knuckle.Hinge=new Vector3(-d.Y,d.X,0);
                    knuckle.Turn.AddRange([(0,-12),(clench-.08f,-12),(clench,42)]);
                    var tip=ankle+d*(k==3?.65f:1)-SZ*.22f;
                    On(s.Limb($"Toe {leg}/{k}",ankle+d*.1f,tip,.3f,shin,Surface.Plasma),knuckle);
                    On(s.Ovoid($"Pad {leg}/{k}",tip,SZ,.33f,.28f,shin*.8f,Surface.Plasma),knuckle);
                    On(s.Limb($"Hook {leg}/{k}",tip,tip+d*.22f-SZ*.42f,.27f,claw,Surface.Runestone,kind:Shape.Cone),knuckle);
                }
                float stamp=lead+.2f*leg;
                Brief(s.Light($"Stamp {leg}",foot+SZ*.5f,2.6f,light,Surface.Starburst,.95f),stamp-.02f,.24f,.3f);
                Brief(s.Floor($"Crack {leg}",foot*.7f+SZ*.09f,2.6f+.5f*leg,leg==0?main:light,Surface.Fracture,.9f),stamp,.7f,.5f);
                Brief(s.Floor($"Shock {leg}",new(0,0,.13f),3.2f+.6f*leg,main,Surface.Wave,.85f),stamp,.45f,.2f).Lavish=leg==1;
            }
            // The guard comes away in the first foot.
            var plate=s.Add("Plate",Shape.BevelBlock,default,.7f,.5f,storm,Surface.Bronze,new(0,20,30));
            Arc(plate,new(0,.2f,1.2f),new(1.6f,2.3f,.15f),1.6f,10);
            Brief(plate,lead-.28f,.55f);plate.SwingDegrees=420;
            Brief(s.Streak("Rip",new(.5f,-.45f,1.6f),new(0,.1f,1),.6f,light,.9f),lead-.3f,.24f,.5f);
            Brief(s.Light("Thunder",new(0,0,2.7f),2.2f,light,Surface.Starburst,.7f),lead-.3f,.2f,.4f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var dust=s.Light($"Dust {i}",new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.4f),1.9f,Rgb(.5f,.46f,.42f),Surface.Smoke,.45f);
                Brief(dust,lead+.05f*i,.8f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i%2==1;
            }
            for(int i=0;i<3;i++){
                var feather=K9Card(s,$"Loose feather {i}",new Vector3(-.4f+.4f*i,.8f-.7f*i,2.6f),.3f,.8f,storm,Surface.Feather,new(60,0,70*i));
                feather.Path.AddRange([feather.Origin,feather.Origin+new Vector3(.5f-.4f*i,.3f,-2.3f)]);
                Brief(feather,lead+.08f*i,.8f);feather.SwingDegrees=160;feather.Lavish=i>0;
            }
            s.Lasts(lead+1.05f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up,0,.4f,4);
            Scatter(fx,c.Pal,Up*.3f,0,.8f,26,true);
        }
        Quake(c,hit+.2f,.08f,.22f);
        return hit;
    }

    // ── Carrion Kite · Carrion Feast · vulture kettle ────────────────────────
    // Dark only. Three obsidian vultures wheel down out of the dark and land by
    // the enemy line. Each pecks once on its hinged neck and lifts off with a
    // wine-red morsel of light for the caster.
    float F27CarrionFeast(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color obsidian=Rgb(.085f,.075f,.12f),sheen=Rgb(.2f,.16f,.3f),wine=Rgb(.5f,.05f,.14f),morsel=Rgb(.95f,.1f,.24f),
            fel=Rgb(.4f,.95f,.25f),pale=Rgb(.42f,.38f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),peck=hit-born;
        c.Beats(formed:born+.62f,act:hit-.14f,settle:hit+.12f,end:hit+1.15f);
        var dir=K9Dir(c);
        const float size=1.2f;
        int birds=Math.Min(3,c.Marks.Length);
        for(int i=0;i<birds;i++){
            int m=c.Marks[birds==1?0:i*(c.Marks.Length-1)/(birds-1)];
            var spot=K9Open(Places[m]-dir*1.25f,.7f,-dir);
            var toward=Places[m]-spot;toward.Y=0;
            if(toward.Length()<.2f)toward=dir;
            float yaw=Heading(toward),turn=i%2==0?1:-1,landed=.58f+.05f*i;
            var s=c.Stage(born,spot,yaw,size);
            // World points in this stage's own axes.
            Vector3 Local(Vector3 world){
                var d=world-spot;
                return new Vector3(d.X*MathF.Cos(yaw)-d.Z*MathF.Sin(yaw),-d.X*MathF.Sin(yaw)-d.Z*MathF.Cos(yaw),d.Y)/size;
            }
            var prey=Local(Places[m]);
            var nest=Local(c.Source)+SZ*1.3f;
            var pool=s.Floor("Dark pool",new(0,0,.05f),3,Rgb(.03f,.02f,.05f),Surface.Veil,.75f);
            pool.Blend=Blend.Alpha;pool.FadeIn=.4f;
            var halo=s.Floor("Fel ring",new(0,0,.07f),3.3f,fel,Surface.Corona,.5f);
            halo.FadeIn=.4f;halo.SpinDegreesPerSecond=30;halo.Duration=peck+.5f;halo.EndAtDuration=true;halo.FadeOut=.3f;
            for(int k=0;k<2;k++){
                var gloom=s.Light($"Gloom {k}",new(-1.6f-.5f*k,turn*(1-.8f*k),4.4f+.4f*k),3.6f,Rgb(.05f,.04f,.08f),Surface.Smoke,.65f);
                gloom.Blend=Blend.Alpha;Brief(gloom,.05f*k,1,.6f);gloom.Travel=new Vector3(.6f,0,-.5f);gloom.Lavish=k==1;
            }
            var bird=s.Hub("Vulture",default);
            bird.Path.AddRange([new(-3.2f,2.2f*turn,5.6f),new(-1.3f,-1.4f*turn,3.6f),new(-.5f,.5f*turn,1.6f),Vector3.Zero,Vector3.Zero,
                new(-.3f,0,1.6f),nest]);
            bird.PathAt.AddRange([.05f*i,.25f+.05f*i,.42f+.05f*i,landed,peck+.2f,peck+.42f,peck+.9f]);
            bird.Sizes.AddRange([(0,.3f),(.3f,1),(peck+.7f,1),(peck+.9f,.25f)]);
            bird.Duration=peck+.92f;bird.EndAtDuration=true;
            bird.Animate=(piece,time)=>{if(time<landed||time>peck+.22f)piece.Node.Position+=SZ*(.07f*MathF.Sin(time*13));};
            Piece V(Piece part)=>On(part,bird);
            var lean=new Vector3(.35f,0,1);
            V(s.Ovoid("Body",new(-.05f,0,.95f),lean,.72f,1.05f,obsidian,Surface.Plasma));
            V(s.Ovoid("Breast",new(.14f,0,.85f),lean,.5f,.7f,sheen,Surface.Runestone));
            V(s.Ovoid("Hump",new(-.15f,0,1.35f),SX,.6f,.78f,obsidian,Surface.Plasma));
            V(K9Card(s,"Tail",new(-.3f,0,.8f),.5f,.85f,obsidian,Surface.Feather,new(0,-130,0)));
            for(int side=-1;side<=1;side+=2){
                V(s.Limb($"Leg {side}",new(0,side*.14f,.5f),new(.05f,side*.16f,.02f),.1f,pale,Surface.Runestone)).Lavish=true;
                var wing=V(s.Hub($"Wing {side}",new(-.05f,side*.3f,1.3f)));
                wing.Hinge=SX;
                // Beats on the way in, folds while it feeds, beats again on the way out.
                wing.Turn.AddRange([(0,side*30),(.12f,-side*20),(.24f,side*30),(.36f,-side*20),(.48f,side*25),(landed+.08f,-side*68),
                    (peck+.16f,-side*68),(peck+.26f,side*35),(peck+.38f,-side*25),(peck+.5f,side*35),(peck+.62f,-side*25),(peck+.74f,side*30),(peck+.9f,0)]);
                var spread=new Vector3(-side*90,0,0);
                On(K9Card(s,$"Pinion {side}",new(-.05f,side*.3f,1.3f),.85f,1.7f,obsidian,Surface.Feather,spread),wing);
                On(K9Card(s,$"Covert {side}",new(.05f,side*.3f,1.32f),.6f,.85f,wine,Surface.Feather,spread),wing);
                On(K9Card(s,$"Primary {side}",new(-.3f,side*.5f,1.28f),.6f,1.6f,sheen,Surface.Feather,spread),wing).Lavish=true;
            }
            var gullet=new Vector3(.22f,0,1.45f);
            var neck=V(s.Hub("Neck",gullet));
            neck.Hinge=SY;neck.Turn.AddRange([(0,-10),(peck-.14f,-28),(peck,58),(peck+.14f,5)]);
            Piece N(Piece part)=>On(part,neck);
            var crown=new Vector3(.5f,0,1.95f);
            N(s.Limb("Bare neck",gullet,crown,.2f,wine,Surface.Plasma));
            var ruff=N(s.Add("Ruff",Shape.Torus,gullet+new Vector3(.03f,0,.06f),.5f,.5f,pale,Surface.Runestone,Aim(crown-gullet)));
            ruff.Thickness=.36f;ruff.Segments=14;
            N(s.Ovoid("Head",new(.58f,0,2.02f),SX,.34f,.42f,wine,Surface.Plasma));
            N(s.Limb("Bill",new(.72f,0,2),new(1.06f,0,1.82f),.2f,pale,Surface.Runestone,kind:Shape.Cone));
            for(int side=-1;side<=1;side+=2)N(s.Light($"Eye fire {side}",new(.66f,side*.13f,2.08f),.32f,fel,Surface.Spark,1));
            N(s.Light("Morsel",new(1,0,1.85f),1,morsel,Surface.Spark,1)).StartAt=peck;
            var ember=N(s.Light("Morsel glow",new(1,0,1.85f),1.7f,wine,Surface.Corona,.7f));
            ember.StartAt=peck;ember.FadeIn=.1f;
            Brief(s.Light("Peck",prey+SZ*.9f,2.4f,morsel,Surface.Starburst,.95f),peck-.02f,.26f,.3f);
            Brief(s.Light("Fed",nest,2.4f,morsel,Surface.Starburst,.9f),peck+.88f,.3f,.3f);
            s.Lasts(peck+1.2f);
        }
        foreach(int m in c.Marks){
            var bite=c.Stage(hit,Places[m],Heading(dir));
            bite.Floor("Shade",new(0,0,.05f),2.6f,Rgb(.03f,.02f,.05f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(bite.Light("Bite",new(0,0,1),2.2f,morsel,Surface.Starburst,.9f),-.02f,.26f,.3f);
            Brief(bite.Floor("Ring",new(0,0,.1f),3,main,Surface.Wave,.8f),0,.45f,.2f);
            var mote=bite.Light("Mote",new(0,0,1),.8f,morsel,Surface.Spark,1);
            Brief(mote,.05f,.5f);mote.Travel=new Vector3(-.4f,0,1.4f);
            for(int k=0;k<2;k++)
                Brief(bite.Streak($"Wisp {k}",new(.3f*(k*2-1),0,.2f),new(.2f*(k*2-1),.2f,1.9f),.4f,fel,.7f),.04f*k,.4f,.5f).Lavish=k==1;
            bite.Lasts(.7f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Quake(c,hit,.04f,.25f);
        return born+.25f;
    }

    // ── Centaur Skirmisher · Spear Jab · broad spearhead ─────────────────────
    // The spear's head swells to a broad leaf blade for the thrust, nicks the
    // target with a gold flare and shrinks back.
    float F28SpearJab(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.62f,.42f,.16f),hair=Rgb(.62f,.1f,.07f),steel=Rgb(.36f,.46f,.62f),ash=Rgb(.5f,.42f,.3f);
        float hit=c.Contact;
        const float lead=.3f;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            s.Floor("Scuff",new(0,0,.05f),2.2f,Rgb(.05f,.04f,.03f),Surface.Veil,.5f).Blend=Blend.Alpha;
            // The point rests just short of the target at the moment of the thrust.
            var rest=new Vector3(-.5f,.25f,tall*.62f);
            var spear=s.Hub("Spear",rest);
            spear.Path.AddRange([rest-SX*1.5f,rest-SX*1.3f,rest,rest-SX*.5f,rest-SX*1.2f]);
            spear.PathAt.AddRange([0,lead-.12f,lead,lead+.14f,lead+.36f]);
            spear.Sizes.AddRange([(0,.3f),(lead-.08f,1),(lead+.14f,1),(lead+.36f,.3f)]);
            spear.Duration=lead+.38f;spear.EndAtDuration=true;
            Piece S(Piece part)=>On(part,spear);
            S(s.Add("Blade",Shape.FacetedBlade,rest-SX*.75f,.7f,1.5f,steel,Surface.Runestone,Aim(SX)));
            S(s.Add("Edge",Shape.FacetedBlade,rest-SX*.75f,.8f,1.56f,main,Surface.Plasma,Aim(SX),.35f));
            S(s.Limb("Rib",rest-SX*1.45f,rest-SX*.3f,.12f,bronze,Surface.Bronze));
            S(s.Limb("Socket",rest-SX*2,rest-SX*1.4f,.3f,bronze,Surface.Bronze));
            var collar=S(s.Add("Collar",Shape.Torus,rest-SX*1.5f,.44f,.44f,bronze,Surface.Bronze,Aim(SX)));
            collar.Thickness=.3f;collar.Segments=12;
            S(s.Limb("Shaft",rest-SX*3.1f,rest-SX*1.95f,.14f,ash,Surface.Bark));
            for(int k=-1;k<=1;k++)
                S(s.Limb($"Tassel {k}",rest-SX*1.7f+new Vector3(0,k*.1f,-.1f),rest-SX*2.05f+new Vector3(0,k*.24f,-.75f),.17f,hair,Surface.Plasma,kind:Shape.Cone)).Lavish=k==0;
            var tip=rest+SX*.3f;
            Brief(s.Light("Flare",tip,2.2f,Gold,Surface.Starburst,.95f),lead-.02f,.24f,.3f);
            Brief(s.Streak("Nick",rest-SX*.6f,tip+SX*.6f,.4f,light,.9f),lead-.03f,.2f,.5f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.5f,main,Surface.Wave,.8f),lead,.4f,.2f);
            for(int i=0;i<4;i++){
                float a=i*1.6f+.2f;
                var spark=s.Add($"Spark {i}",Shape.Sphere,default,.1f,.1f,Gold,Surface.Mint);
                Arc(spark,tip,tip+new Vector3(.5f+.4f*MathF.Cos(a),.8f*MathF.Sin(a),-tall*.5f),.4f,6);
                Brief(spark,lead+.01f*i,.34f);spark.Lavish=i>1;
            }
            s.Lasts(lead+.55f);
        }
        return hit;
    }

    // ── Centaur Skirmisher · Horsetail Standard ──────────────────────────────
    // A pole is driven into the ground beside the party, a ring hung with
    // horsetails drops onto its top and spins, and a spark lands on each ally.
    float F28HorsetailStandard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ash=Rgb(.52f,.43f,.3f),hair=Rgb(.62f,.1f,.07f),bead=Rgb(.1f,.7f,.68f),bronze=Rgb(.62f,.42f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),shed=hit-born;
        c.Beats(formed:born+.56f,act:hit-.25f,settle:hit+.1f,end:hit+.95f);
        var spot=K9Open(c.Source+new Vector3(0,0,-2.1f)+c.Facing*.9f,1.2f,new Vector3(0,0,-1));
        const float size=1.15f,crown=3.05f;
        var s=c.Stage(born,spot,Heading(c.Facing),size);
        Ground(s,Vector3.Zero,2,main,light,false,shed+.9f);
        // The pole comes down out of the air and is driven in.
        var pole=s.Hub("Pole",default);
        pole.Path.AddRange([SZ*3.4f,SZ*3.4f,Vector3.Zero,Vector3.Zero,-SZ*4.2f]);
        pole.PathAt.AddRange([0,.06f,.2f,shed+.55f,shed+.85f]);
        Piece P(Piece part)=>On(part,pole);
        P(s.Limb("Shaft",new(0,0,-.6f),new(0,0,3.3f),.15f,ash,Surface.Bark));
        P(s.Limb("Spike",new(0,0,3.3f),new(0,0,3.8f),.14f,bronze,Surface.Bronze,kind:Shape.Cone));
        P(s.Ovoid("Collar",new(0,0,2.92f),SZ,.34f,.2f,bronze,Surface.Bronze));
        for(int j=0;j<3;j++){
            var wrap=P(s.Add($"Binding {j}",Shape.Torus,new(0,0,.9f+.8f*j),.26f,.26f,hair,Surface.Plasma));
            wrap.Thickness=.32f;wrap.Segments=12;wrap.Lavish=j==1;
        }
        Brief(s.Floor("Driven",new(0,0,.1f),2.6f,main,Surface.Wave,.85f),.2f,.4f,.2f);
        var thud=s.Light("Thud",new(0,0,.4f),1.8f,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
        Brief(thud,.2f,.6f,.5f);thud.Travel=SZ*.6f;
        // The ring drops over the spike, bounces once and spins up.
        var hang=new Vector3(0,0,crown);
        var wheel=s.Hub("Wheel",hang);
        wheel.StartAt=.26f;
        wheel.Path.AddRange([hang+SZ*3,hang,hang+SZ*.16f,hang,hang,hang-SZ*4.2f]);
        wheel.PathAt.AddRange([0,.22f,.28f,.34f,shed+.29f,shed+.59f]);
        wheel.Hinge=SZ;wheel.Turn.AddRange([(0,0),(.3f,0),(shed-.16f,1080),(shed+.3f,1400)]);
        Piece W8(Piece part)=>On(part,wheel);
        var rim=W8(s.Add("Ring",Shape.Torus,hang,1.9f,1.9f,bronze,Surface.Bronze));
        rim.Thickness=.08f;rim.Segments=24;
        W8(s.Ovoid("Boss",hang,SZ,.36f,.24f,bronze,Surface.Bronze));
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var top=hang+radial*.95f;
            if(i%2==0)W8(s.Limb($"Spoke {i}",hang,top,.07f,ash,Surface.Bark));
            W8(s.Limb($"Tail {i}",top,top+radial*.3f-SZ*1.05f,.27f,hair,Surface.Plasma,kind:Shape.Cone)).Segments=8;
            W8(s.Ovoid($"Bead {i}",top-SZ*.05f,SZ,.2f,.2f,bead,Surface.Plasma));
            W8(s.Ovoid($"Low bead {i}",top+radial*.14f-SZ*.5f,SZ,.14f,.14f,bead,Surface.Plasma)).Lavish=true;
        }
        var shine=W8(s.Light("Shed",hang,2.6f,light,Surface.Corona,.5f));
        shine.StartAt=.56f;shine.FadeIn=.2f;shine.Sparks=(Gold,40,2.2f,1.4f);
        s.Lasts(shed+.92f);
        // One spark leaves the tails for each ally.
        var air=c.Stage(born,Vector3.Zero);
        var from=W(spot)+SZ*(crown*size);
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.1f;
            var mote=air.Light($"Spark {m}",from,.9f,Gold,Surface.Spark,1);
            Arc(mote,from,chest,1.2f,10);Brief(mote,Math.Max(.3f,shed-.4f+.03f*n),.4f,.6f);
            var trail=air.Light($"Trail {m}",from,.6f,light,Surface.Starburst,.8f);
            Arc(trail,from,chest,1.2f,10);Brief(trail,Math.Max(.33f,shed-.37f+.03f*n),.4f,.6f);trail.Lavish=true;
            var bless=c.Stage(hit,Places[m]);
            Brief(bless.Light("Landed",new(0,0,1.1f),2.2f,light,Surface.Starburst,.8f),0,.36f,.4f);
            Brief(bless.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),0,.5f,.2f);
            Brief(bless.Floor("Beads",new(0,0,.1f),2.2f,bead,Surface.Corona,.6f),.04f,.6f,.5f).Lavish=true;
            Brief(bless.Streak("Lift",new(0,0,.2f),new(0,0,2.4f),.8f,main,.7f),.02f,.5f,.5f);
            bless.Lasts(.75f);
            n++;
        }
        air.Lasts(shed+.2f);
        return born+.14f;
    }

    // ── Centaur Skirmisher · Barbed Rain · fringed quiver ────────────────────
    // A giant fringed quiver stands up upstage of the centaur and shrugs
    // forward twice. Each shrug throws a flight of barbed arrows onto the foes.
    float F28BarbedRain(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.56f,.42f,.26f),teal=Rgb(.1f,.62f,.6f),barb=Rgb(.75f,.08f,.12f),ash=Rgb(.5f,.43f,.3f),bronze=Rgb(.6f,.42f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),loose=hit-born-.4f;
        c.Beats(formed:born+.36f,act:hit-.42f,settle:hit+.34f,end:hit+1.05f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+new Vector3(0,0,-2.2f)-dir*.3f,1.2f,new Vector3(0,0,-1));
        const float size=1.2f;
        var s=c.Stage(born,spot,Heading(dir),size);
        Ground(s,Vector3.Zero,2.2f,main,light,false,loose+1.4f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.2f,.03f,.28f,loose+1.05f,.3f);
        var lean=On(s.Hub("Lean",new(0,0,.15f)),rise);
        lean.Hinge=SY;
        lean.Turn.AddRange([(0,-14),(loose-.12f,-18),(loose,26),(loose+.14f,-10),(loose+.2f,-16),(loose+.3f,26),(loose+.46f,-8)]);
        Piece Q(Piece part)=>On(part,lean);
        Q(s.Limb("Case",new(0,0,.15f),new(0,0,2.7f),1,hide,Surface.Plasma)).Segments=14;
        Q(s.Ovoid("Foot",new(0,0,.22f),SZ,1.06f,.5f,hide*.7f,Surface.Plasma));
        for(int j=0;j<3;j++){
            var hoop=Q(s.Add($"Hoop {j}",Shape.Torus,new(0,0,.9f+.9f*j),1.04f,1.04f,j==2?bronze:barb,Surface.Bronze));
            hoop.Thickness=j==2?.13f:.08f;hoop.Segments=20;
        }
        Q(s.Limb("Strap",new(-.53f,.2f,2.6f),new(-.56f,-.2f,.4f),.1f,Rgb(.3f,.2f,.12f),Surface.Bark));
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9;
            var out9=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            Q(s.Limb($"Fringe {i}",out9*.52f+SZ*1.78f,out9*.62f+SZ*1.15f,.14f,hide*.85f,Surface.Plasma,kind:Shape.Cone)).Lavish=i%2==1;
        }
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.4f;
            var lie=new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),0);
            var nock=lie*1.7f+SZ*3.5f;
            Q(s.Limb($"Stored shaft {i}",lie+SZ*2.2f,nock,.06f,ash,Surface.Bark));
            Q(s.Limb($"Stored fletch {i}",nock,nock-(nock-lie-SZ*2.2f).Normalized()*.45f,.22f,teal,Surface.Plasma,kind:Shape.Cone)).Segments=6;
        }
        for(int f=0;f<2;f++)
            Brief(s.Light($"Loose {f}",new(.4f,0,3.2f),2.6f,light,Surface.Starburst,.8f),loose+.3f*f-.02f,.22f,.4f);
        s.Lasts(loose+1.4f);

        // Each flight leaps from the mouth as light, then the arrows fall out of the sky onto their marks and stand.
        var air=c.Stage(born,Vector3.Zero);
        var ahead=W(dir);
        var mouth=W(spot)+SZ*(3.3f*size)+ahead*.6f;
        int n=0;
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            for(int f=0;f<2;f++){
                float launch=loose+.3f*f+.015f*n,fall=launch+.2f;
                var stick=floor+SZ*(tall*.55f+.2f*f)+SY*(.22f*(f*2-1));
                var apex=stick-ahead*1.6f+SZ*4.6f;
                var down=(stick-apex).Normalized();
                // Every part of one arrow follows the same fall and then stands in the target.
                void Fall(Piece part,float back){
                    part.Path.AddRange([apex-down*back,stick-down*back,stick-down*back]);
                    part.PathAt.AddRange([0,.2f,.55f]);
                    part.StartAt=fall;part.Duration=.55f;part.EndAtDuration=true;part.FadeOut=.1f;part.Lavish=f==1&&n%2==1;
                }
                Fall(air.Limb($"Arrow {m}/{f}",apex-down*1.2f,apex-down*.25f,.07f,ash,Surface.Bark),1.2f);
                Fall(air.Limb($"Barb {m}/{f}",apex-down*.3f,apex,.2f,barb,Surface.Plasma,kind:Shape.Cone),.3f);
                Fall(air.Limb($"Fletch {m}/{f}",apex-down*1.25f,apex-down*.82f,.24f,teal,Surface.Plasma,kind:Shape.Cone),1.25f);
                Brief(air.Streak($"Leap {m}/{f}",mouth,mouth+(apex-mouth)*.6f,.5f,f==0?light:main,.8f),launch,.2f,.5f).Lavish=f==1;
                Brief(air.Light($"Struck {m}/{f}",stick,2.1f,light,Surface.Starburst,.9f),fall+.18f,.24f,.3f);
                Brief(air.Floor($"Ring {m}/{f}",floor+SZ*.1f,2.6f+.4f*f,main,Surface.Wave,.8f),fall+.2f,.42f,.2f).Lavish=f==1;
            }
            n++;
        }
        air.Lasts(loose+1.3f);
        var fx=Sparks(c,c.Centre,hit);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,24);
        Quake(c,hit+.3f,.05f,.2f);
        return born+loose-.05f;
    }

    // ── Centaur Skirmisher · Flanking Run · scythed axle ─────────────────────
    // Two spoked wheels on a scythed axle roll round the target's flank and in
    // behind it. Its hook rips the guard away, the inner wheel strikes, the
    // axle swings and the other wheel strikes.
    float F28FlankingRun(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ash=Rgb(.52f,.42f,.28f),bronze=Rgb(.64f,.43f,.15f),hide=Rgb(.62f,.14f,.1f),edge=Rgb(.36f,.44f,.56f);
        float hit=c.Contact,lead=Math.Min(.9f,hit-.05f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.4f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line),girth);
            s.Floor("Shade",new(0,0,.05f),3.4f,Rgb(.05f,.04f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Brief(s.Floor("Rut",new(0,0,.07f),5.2f,main*.7f,Surface.Corona,.5f),.05f,lead+.3f,.6f);
            // Where the axle is: from the caster's side round the left flank, behind, then spiralling in.
            Vector3 Run(float time){
                float f=Math.Clamp(time/lead,0,1.6f);
                float angle=Mathf.DegToRad(165-235*Math.Min(f,1)-60*Math.Max(0,f-1));
                float r=f<.62f?2.3f:f<=1?Mathf.Lerp(2.3f,1.05f,Mathf.SmoothStep(.62f,1,f)):1.05f+2.6f*(f-1);
                return new Vector3(r*MathF.Cos(angle),r*MathF.Sin(angle),0);
            }
            var cart=s.Hub("Axle",default);
            cart.Duration=lead+.62f;cart.EndAtDuration=true;
            cart.Animate=(piece,time)=>{
                float along=Math.Min(time,lead);
                var at=Run(along);
                var heading=Run(along+.02f)-at;
                // After the first wheel lands the axle swings half round so the other comes in.
                float yaw=MathF.Atan2(heading.Y,heading.X)+Mathf.DegToRad(170)*Mathf.SmoothStep(lead,lead+.2f,time);
                if(time>lead+.22f)at+=at.Normalized()*5*(time-lead-.22f);
                float grown=Mathf.SmoothStep(0,.14f,time)*(1-.8f*Mathf.SmoothStep(lead+.34f,lead+.6f,time));
                piece.Node.Position=at;
                piece.Node.Basis=new Basis(SZ,yaw).Scaled(Vector3.One*Math.Max(.01f,grown));
            };
            Piece A(Piece part)=>On(part,cart);
            const float axle=.7f,half=.95f;
            A(s.Limb("Beam",new(0,-half,axle),new(0,half,axle),.14f,ash,Surface.Bark));
            for(int side=-1;side<=1;side+=2){
                var lash=A(s.Add($"Lashing {side}",Shape.Torus,new(0,side*.35f,axle),.22f,.22f,hide,Surface.Plasma,Aim(SY)));
                lash.Thickness=.36f;lash.Segments=10;
            }
            A(s.Limb("Hook",new(0,0,axle),new(.45f,0,1.3f),.1f,bronze,Surface.Bronze));
            A(s.Limb("Hook point",new(.45f,0,1.3f),new(.2f,0,1.62f),.14f,bronze,Surface.Bronze,kind:Shape.Cone));
            A(s.Limb("Pennon",new(0,0,.82f),new(-.95f,0,1),.22f,hide,Surface.Plasma,kind:Shape.Cone));
            var dust=A(s.Light("Dust",new(-.6f,0,.35f),1.7f,Rgb(.55f,.47f,.36f),Surface.Smoke,.5f));
            dust.FlashEvery=.16f;dust.FlashOn=.1f;dust.Sparks=(Rgb(.6f,.5f,.3f),24,1.6f,1.2f);
            for(int side=-1;side<=1;side+=2){
                var centre=new Vector3(0,side*half,axle);
                var wheel=A(s.Hub($"Wheel {side}",centre));
                wheel.Animate=(piece,time)=>piece.Node.Basis=new Basis(SY,15*time);
                Piece R(Piece part)=>On(part,wheel);
                var felloe=R(s.Add($"Rim {side}",Shape.Torus,centre,1.4f,1.4f,ash,Surface.Bark,new(90,0,0)));
                felloe.Thickness=.1f;felloe.Segments=20;
                var tyre=R(s.Add($"Tyre {side}",Shape.Torus,centre,1.47f,1.47f,bronze,Surface.Bronze,new(90,0,0)));
                tyre.Thickness=.05f;tyre.Segments=20;tyre.Lavish=true;
                R(s.Ovoid($"Nave {side}",centre,SY,.3f,.42f,bronze,Surface.Bronze));
                for(int k=0;k<6;k++){
                    float a=k*MathF.Tau/6;
                    R(s.Limb($"Spoke {side}/{k}",centre,centre+new Vector3(.66f*MathF.Cos(a),0,.66f*MathF.Sin(a)),.08f,ash,Surface.Bark)).Lavish=k%2==1;
                }
                R(s.Limb($"Scythe {side}",centre+SY*(side*.2f),centre+SY*(side*1.05f)+SX*.3f,.2f,edge,Surface.Runestone,kind:Shape.Cone));
                R(s.Limb($"Back scythe {side}",centre+SY*(side*.2f),centre+SY*(side*.85f)-SX*.3f,.16f,edge,Surface.Runestone,kind:Shape.Cone)).Lavish=true;
            }
            // The hook passes the flank about a third of the way round and takes the guard with it.
            float strip=lead*.34f;
            var plate=s.Add("Guard",Shape.BevelBlock,default,.75f,.55f,hide,Surface.Bronze,new(0,15,40));
            Arc(plate,new(0,.45f,1.15f),new(1.8f,2.5f,.15f),1.5f,10);
            Brief(plate,strip,.55f);plate.SwingDegrees=400;
            Brief(s.Streak("Rip",new(-.6f,.9f,1.3f),new(.5f,.7f,1.1f),.6f,light,.9f),strip-.02f,.24f,.5f);
            for(int blow=0;blow<2;blow++){
                float when=lead+.2f*blow;
                int side=blow*2-1;
                Brief(s.Light($"Wheel blow {blow}",new(.25f,side*.3f,1),2.6f,light,Surface.Starburst,.95f),when-.02f,.24f,.3f);
                Brief(s.Floor($"Crack {blow}",new(0,0,.09f),2.6f+.5f*blow,blow==0?main:light,Surface.Fracture,.9f),when,.7f,.5f);
                Brief(s.Floor($"Shock {blow}",new(0,0,.13f),3.2f+.6f*blow,main,Surface.Wave,.85f),when,.45f,.2f).Lavish=blow==1;
                for(int i=0;i<3;i++){
                    float a=i*2.1f+blow;
                    var splinter=s.Limb($"Splinter {blow}/{i}",default,new Vector3(.4f,0,0),.07f,ash,Surface.Bark);
                    Arc(splinter,new(.2f,side*.3f,1),new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.1f),.9f,8);
                    Brief(splinter,when+.01f*i,.45f);splinter.SwingDegrees=300;splinter.Lavish=i>0;
                }
            }
            s.Lasts(lead+.75f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up,0,.4f,4);
            Scatter(fx,c.Pal,Up*.3f,0,.8f,26,true);
        }
        Quake(c,hit+.2f,.09f,.25f);
        return hit;
    }

    // ── Centaur Skirmisher · Rider Lance · obsidian lance ────────────────────
    // Dark only. A long obsidian lance grows from the centaur's arm as it
    // charges. Its point punches through a ring of wine-dark mail that forms
    // before the target and carries the ring off the far side.
    float F28RiderLance(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        // Near-black glass lost its shape on the grass: the lance is a dark violet that still reads as obsidian.
        Color obsidian=Rgb(.26f,.2f,.42f),glass=Rgb(.5f,.38f,.78f),wine=Rgb(.5f,.05f,.14f),fel=Rgb(.4f,.95f,.25f);
        float hit=c.Contact,lead=Math.Min(.8f,hit-.05f);
        int id=c.Who.Id;
        weapons.TryGetValue(id,out var grip);
        var dir=K9Dir(c);
        var home=c.Source;
        // The lance rides the weapon hand, pointed down the line of the charge.
        var lance=c.Stage(hit-lead,Vector3.Zero);
        var haft=lance.Hub("Lance",default);
        haft.Sizes.AddRange([(0,.12f),(.34f,1),(lead+.3f,1),(lead+.48f,.2f)]);
        haft.Duration=lead+.5f;haft.EndAtDuration=true;
        Piece L(Piece part)=>On(part,haft);
        // A thick shaft that runs well back past the hand, so most of the lance lies on the near side of the target.
        L(lance.Limb("Shaft",new(-1.9f,0,0),new(2,0,0),.34f,obsidian,Surface.Runestone));
        L(lance.Limb("Point",new(2,0,0),new(3.4f,0,0),.62f,glass,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        L(lance.Limb("Vamplate",new(.25f,0,0),new(1.05f,0,0),1.15f,wine,Surface.Plasma,kind:Shape.Cone));
        L(lance.Ovoid("Butt",new(-1.9f,0,0),SX,.5f,.6f,wine,Surface.Plasma));
        for(int j=0;j<3;j++){
            var ring=L(lance.Add($"Band {j}",Shape.Torus,new(1.2f+.35f*j,0,0),.5f,.5f,wine,Surface.Plasma,Aim(SX)));
            ring.Thickness=.3f;ring.Segments=10;ring.StartAt=.1f+.04f*j;
        }
        // The vein is a thin accent: at full strength it was all that showed of the lance.
        L(lance.Streak("Fel vein",new(-1.5f,0,0),new(3.4f,0,0),.24f,fel,.5f)).StartAt=.2f;
        L(lance.Light("Fel point",new(3.4f,0,0),1,fel,Surface.Spark,.7f)).StartAt=.25f;
        L(lance.Streak("Wake",new(-3.9f,0,0),new(-1.9f,0,0),.8f,wine,.6f)).StartAt=.3f;
        lance.Lasts(lead+.5f);
        lance.Rig=(stage,time)=>{
            Vector3 hand;
            if(grip!=null&&IsInstanceValid(grip)&&grip.IsInsideTree())hand=grip.GlobalPosition;
            else if(Figures.TryGetValue(id,out var body)&&IsInstanceValid(body)&&body.IsInsideTree())hand=body.GlobalPosition+Vector3.Up*1.3f;
            else hand=home+Vector3.Up*1.3f;
            stage.Frame.GlobalTransform=new Transform3D(new Basis(dir,Vector3.Up.Cross(dir),Vector3.Up),hand);
        };
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            s.Floor("Shade",new(0,0,.05f),3,Rgb(.03f,.02f,.05f),Surface.Veil,.7f).Blend=Blend.Alpha;
            var boss=new Vector3(-.7f,0,Math.Min(1.3f,tall*.7f));
            var mail=s.Hub("Mail",boss);
            mail.Path.AddRange([boss,boss,boss+new Vector3(4.2f,0,.3f)]);
            mail.PathAt.AddRange([0,lead,lead+.32f]);
            mail.Hinge=SX;mail.Turn.AddRange([(0,0),(lead,60),(lead+.32f,420)]);
            mail.Duration=lead+.36f;mail.EndAtDuration=true;
            const int links=10;
            for(int i=0;i<links;i++){
                float a=i*MathF.Tau/links;
                var link=On(s.Add($"Link {i}",Shape.Torus,boss+new Vector3(0,.62f*MathF.Cos(a),.62f*MathF.Sin(a)),.42f,.42f,i%2==0?wine:wine*.6f,
                    Surface.Runestone,i%2==0?new Vector3(0,90,0):Aim(new Vector3(0,-MathF.Sin(a),MathF.Cos(a)))),mail);
                link.Thickness=.28f;link.Segments=12;link.StartAt=Math.Max(0,lead-.44f+.025f*i);link.FadeIn=.08f;
            }
            var weave=On(s.Add("Weave",Shape.Disc,boss,1.3f,1.3f,wine,Surface.Web,new(0,0,90)),mail);
            weave.StartAt=Math.Max(0,lead-.3f);weave.FadeIn=.15f;
            var ward=On(s.Light("Ward",boss,2,fel,Surface.Corona,.5f),mail);
            ward.StartAt=Math.Max(0,lead-.3f);ward.FadeIn=.15f;
            Brief(s.Light("Pierced",boss+SX*.5f,3,fel,Surface.Starburst,.95f),lead-.02f,.28f,.3f);
            Brief(s.Streak("Through",new(-2,0,boss.Z),new(3.2f,0,boss.Z+.1f),.8f,fel,.9f),lead-.03f,.3f,.5f);
            Brief(s.Floor("Rent",new(0,0,.09f),3.2f,wine,Surface.Fracture,.95f),lead,.8f,.5f);
            Brief(s.Floor("Shock",new(0,0,.13f),3.8f,main,Surface.Wave,.85f),lead,.45f,.2f);
            for(int i=0;i<5;i++){
                float a=i*1.3f+.4f;
                var loose=s.Add($"Loose link {i}",Shape.Torus,default,.3f,.3f,wine,Surface.Runestone,new(i*40,30,0));
                loose.Thickness=.28f;loose.Segments=10;
                Arc(loose,boss,boss+new Vector3(1+.8f*MathF.Cos(a),1.2f*MathF.Sin(a),-boss.Z+.1f),.9f,8);
                Brief(loose,lead+.01f*i,.5f);loose.SwingDegrees=360;loose.Lavish=i>2;
            }
            var smoke=s.Light("Smoke",new(.4f,0,1),2.4f,Rgb(.06f,.04f,.09f),Surface.Smoke,.6f);
            smoke.Blend=Blend.Alpha;Brief(smoke,lead+.04f,.7f,.6f);smoke.Travel=new Vector3(.8f,0,.8f);smoke.Lavish=true;
            s.Lasts(lead+.8f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up,0,.45f,5);
            Scatter(fx,c.Pal,Up*.6f,0,.8f,30);
        }
        return hit;
    }

    // ── Marsh Crocolisk · Marsh Lunge · duckweed wake ────────────────────────
    // A V-shaped wake of marsh water and duckweed races along the ground beside
    // the lunge and breaks over the target on the bite, flinging two reeds.
    float F29MarshLunge(Casting c)
    {
        Color main=c.Main,light=c.Light;
        // Green tongues and pads vanished into the grass: the water is a marsh teal and the duckweed a yellow green.
        Color weed=Rgb(.52f,.64f,.16f),mud=Rgb(.36f,.24f,.13f),gum=Rgb(.86f,.42f,.5f),stalk=Rgb(.5f,.52f,.24f),water=Rgb(.22f,.5f,.56f);
        float hit=c.Contact;
        const float lead=.32f;
        // The wake runs on the camera's side of the lunging body, which hid it on the far side.
        float near=c.Line.X>=0?-1:1;
        foreach(int m in c.Marks){
            // Every run-in basic is enlarged by 1.45, and on top of the sizes here that made the wake a mound over the
            // target. The stage is scaled down to bring it back to a wave beside the legs.
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line),.7f);
            var wet=s.Floor("Wet",new(0,0,.05f),2.6f,Rgb(.03f,.07f,.05f),Surface.Veil,.65f);
            wet.Blend=Blend.Alpha;wet.StartAt=lead-.06f;wet.FadeIn=.1f;
            var keel=new Vector3(0,near*.5f,0);
            var wake=s.Hub("Wake",keel);
            wake.Path.AddRange([new(-2.7f,near*1.15f,0),new(-.1f,near*.5f,0)]);wake.PathAt.AddRange([0,lead]);
            wake.Duration=lead+.12f;wake.EndAtDuration=true;
            Piece K(Piece part)=>On(part,wake);
            // A standing V: two tall bow waves, a mound of marsh water with a curling crest, and duckweed riding it.
            for(int side=-1;side<=1;side+=2)
                K(s.Streak($"Bow {side}",keel+new Vector3(-2.3f,side*1.05f,.4f),keel+SZ*.4f,.95f,side<0?main:light,.7f));
            K(s.Ovoid("Ridge",keel+new Vector3(-.7f,0,.12f),SX,1.05f,2.3f,mud,Surface.Plasma));
            K(s.Ovoid("Crest",keel+new Vector3(-.15f,0,.5f),new Vector3(1,0,.5f),.7f,1.2f,water,Surface.Plasma));
            for(int i=0;i<4;i++){
                var pad=K(s.Add($"Weed {i}",Shape.Cylinder,keel+new Vector3(-.5f-.4f*i,(i%2*2-1)*(.2f+.07f*i),.62f-.07f*i),.55f-.04f*i,.1f,weed,Surface.Plasma));
                pad.Segments=10;pad.Lavish=i==3;
            }
            // The break: three tongues of water, two flung reeds and the bite.
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                var root=new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),0);
                var tongue=s.Limb($"Tongue {i}",root,root*1.4f+SZ*(1.2f+.2f*i),.6f,water,Surface.Plasma,kind:Shape.Cone);
                tongue.Segments=8;Brief(tongue,lead+.02f*i,.45f,.2f);tongue.FadeOut=.12f;tongue.Lavish=i==2;
            }
            for(int k=0;k<2;k++){
                int side=k*2-1;
                var start=new Vector3(-.1f,side*.2f,.3f);
                var toss=s.Hub($"Reed {k}",start);
                toss.StartAt=lead;
                Arc(toss,start,new Vector3(.6f+.3f*k,side*2,.1f),.9f,8);
                toss.Duration=.55f;toss.EndAtDuration=true;toss.SwingDegrees=side*300;
                On(s.Limb($"Stem {k}",start-SZ*.7f,start+SZ*.8f,.16f,stalk,Surface.Bark),toss);
                On(s.Ovoid($"Head {k}",start+SZ*.75f,SZ,.3f,.7f,mud,Surface.Plasma),toss);
            }
            Brief(s.Streak("Bite",new(-.5f,0,1.2f),new(.4f,0,.7f),.7f,gum,.9f),lead-.02f,.26f,.4f);
            Brief(s.Light("Snap",new(0,0,.9f),2.1f,light,Surface.Starburst,.95f),lead-.02f,.3f,.3f);
            Brief(s.Floor("Splash",new(0,0,.09f),3.2f,main,Surface.Wave,.85f),lead,.5f,.2f);
            s.Lasts(lead+.7f);
        }
        return hit;
    }

    // ── Marsh Crocolisk · Lily Lunge · giant lily pad ────────────────────────
    // A giant lily pad spreads on a marsh pool under the target. Its two halves
    // fold up and slap shut around it, then fall open and sink.
    float F29LilyLunge(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color lily=Rgb(.24f,.56f,.22f),vein=Rgb(.45f,.68f,.3f),bloom=Rgb(.9f,.45f,.6f),peat=Rgb(.3f,.2f,.11f),heart=Rgb(.9f,.75f,.2f);
        float hit=c.Contact,lead=Math.Min(.6f,hit-.05f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.5f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,3.2f,main,light,true,lead+1.1f);
            var pad=s.Hub("Pad",default);
            pad.Path.AddRange([-SZ*.3f,Vector3.Zero,Vector3.Zero,-SZ*.9f]);
            pad.PathAt.AddRange([0,.2f,lead+.5f,lead+.8f]);
            pad.Sizes.AddRange([(0,.25f),(.26f,1)]);
            for(int side=-1;side<=1;side+=2){
                var half=On(s.Hub($"Half {side}",new(0,0,.14f)),pad);
                half.Hinge=SX;
                half.Turn.AddRange([(0,0),(lead-.1f,side*6),(lead,side*82),(lead+.24f,side*82),(lead+.46f,0)]);
                Piece H(Piece part)=>On(part,half);
                for(int k=-1;k<=1;k++){
                    var at=new Vector3(.62f*k,side*(k==0?.82f:.66f),.14f);
                    float wide=k==0?1.65f:1.35f;
                    H(s.Ovoid($"Leaf {side}/{k}",at,SZ,wide,.1f,lily,Surface.Plasma));
                    H(s.Ovoid($"Under {side}/{k}",at-SZ*.07f,SZ,wide-.05f,.08f,peat,Surface.Plasma));
                    H(s.Limb($"Vein {side}/{k}",new(0,side*.1f,.2f),at+new Vector3(.3f*k,side*.6f,.07f),.07f,vein,Surface.Plasma)).Lavish=k!=0;
                }
                // A bloom rides the edge of each half.
                var bud=new Vector3(-.55f*side,side*1.25f,.22f);
                for(int j=0;j<5;j++){
                    float a=j*MathF.Tau/5;
                    var petal=H(s.Limb($"Petal {side}/{j}",bud,bud+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.42f),.24f,bloom,Surface.Plasma,kind:Shape.Cone));
                    petal.Segments=6;petal.StartAt=.2f+.03f*j;petal.Lavish=side<0&&j%2==1;
                }
                H(s.Ovoid($"Heart {side}",bud+SZ*.12f,SZ,.2f,.2f,heart,Surface.Plasma)).StartAt=.25f;
            }
            Brief(s.Light("Slap",new(0,0,1),2.8f,light,Surface.Starburst,.95f),lead-.02f,.24f,.3f);
            Brief(s.Floor("Slap ring",new(0,0,.12f),3.8f,main,Surface.Wave,.9f),lead,.5f,.2f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f;
                var drop=s.Add($"Drop {i}",Shape.Sphere,default,.14f,.14f,Rgb(.5f,.72f,.6f),Surface.Plasma);
                Arc(drop,new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.2f),new(1.7f*MathF.Cos(a),1.7f*MathF.Sin(a),.1f),1.3f+.2f*(i%3),8);
                Brief(drop,lead+.01f*i,.5f);drop.Lavish=i%2==1;
            }
            for(int k=0;k<2;k++)
                Brief(s.Streak($"Spout {k}",new(0,.9f*(k*2-1),.2f),new(0,.7f*(k*2-1),2.4f),.6f,k==0?light:main,.8f),lead,.36f,.5f).Lavish=k==1;
            s.Lasts(lead+1.15f);
        }
        return hit;
    }

    // ── Marsh Crocolisk · Lockjaw · jade tooth row ───────────────────────────
    // Wind only. Two rows of jade teeth bedded in straw-pale reed break up along
    // a seam under the target. They lean together and bite, open, and bite
    // again, leaving a leaf-green froth.
    float F29Lockjaw(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color jade=Rgb(.2f,.62f,.42f),deep=Rgb(.1f,.4f,.3f),straw=Rgb(.6f,.54f,.3f),leaf=Rgb(.42f,.78f,.22f);
        float hit=c.Contact,lead=Math.Min(.55f,hit-.05f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.5f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,3,main,light,false,lead+1.05f);
            Brief(s.Streak("Seam",new(-1.5f,0,.12f),new(1.5f,0,.12f),.5f,light,.8f),0,lead+.5f,.3f);
            var rise=s.Hub("Rise",default);
            rise.Path.AddRange([-SZ*1.5f,Vector3.Zero,Vector3.Zero,-SZ*1.7f]);
            rise.PathAt.AddRange([0,.18f,lead+.6f,lead+.9f]);
            for(int side=-1;side<=1;side+=2){
                var root=new Vector3(0,side*.62f,.1f);
                var row=On(s.Hub($"Row {side}",root),rise);
                row.Hinge=SX;
                // Splayed while it rises, then two bites with a gape between.
                row.Turn.AddRange([(0,-side*10),(lead-.09f,-side*10),(lead,side*46),(lead+.12f,side*8),(lead+.25f,side*46),(lead+.42f,side*4)]);
                Piece R(Piece part)=>On(part,row);
                R(s.Limb($"Bed {side}",root-SX*1.15f,root+SX*1.15f,.46f,straw,Surface.Bark));
                for(int i=0;i<6;i++){
                    float fang=i%2==0?1.15f:.85f;
                    var foot=new Vector3(-1+.4f*i,side*.62f,.22f);
                    var tooth=R(s.Limb($"Tooth {side}/{i}",foot,foot+new Vector3(0,-side*.06f,fang),.3f,i%2==0?jade:deep,Surface.Ivory,kind:Shape.Cone));
                    tooth.Segments=8;tooth.StartAt=.02f*i;
                    if(i%2==0)R(s.Light($"Gleam {side}/{i}",foot+SZ*fang,.4f,leaf,Surface.Spark,.8f)).Lavish=i>0;
                }
                for(int i=0;i<5;i++){
                    float x=-1.1f+.55f*i;
                    R(s.Limb($"Reed {side}/{i}",new(x,side*.75f,.2f),new(x+.1f,side*(1.15f+.1f*(i%2)),.6f+.15f*(i%3)),.08f,straw,Surface.Bark)).Lavish=i%2==1;
                }
            }
            for(int bite=0;bite<2;bite++){
                float when=lead+.25f*bite;
                Brief(s.Light($"Bite {bite}",new(0,0,.9f),2.6f-.3f*bite,light,Surface.Starburst,.95f),when-.02f,.22f,.3f);
                Brief(s.Floor($"Ring {bite}",new(0,0,.13f),3.2f+.5f*bite,main,Surface.Wave,.85f),when,.42f,.2f).Lavish=bite==1;
                for(int i=0;i<3;i++){
                    var froth=s.Light($"Froth {bite}/{i}",new(-.7f+.7f*i,.15f*(i%2*2-1),.45f),1.1f,leaf,Surface.Smoke,.5f);
                    Brief(froth,when+.04f*i,.6f,.5f);froth.Travel=SZ*.5f;froth.Lavish=bite==0&&i!=1;
                }
            }
            Brief(s.Floor("Froth pool",new(0,0,.1f),2.6f,leaf,Surface.Accretion,.6f),lead+.25f,.75f,.5f).SpinDegreesPerSecond=40;
            s.Lasts(lead+1.05f);
        }
        Quake(c,hit+.25f,.05f,.15f);
        return hit;
    }

    // ── Marsh Crocolisk · Undertow · whirlpool float ─────────────────────────
    // A reed-ringed whirlpool opens under the target with a bright cork float
    // bobbing on it. The float is dragged down the funnel and pops up in a
    // second pool at the crocolisk's feet.
    float F29Undertow(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color marsh=Rgb(.56f,.6f,.24f),cork=Rgb(.95f,.42f,.08f),deep=Rgb(.08f,.22f,.6f),band=Rgb(.58f,.56f,.5f),mud=Rgb(.36f,.24f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),pull=hit-born;
        c.Beats(formed:born+.36f,act:hit-.3f,settle:hit+.3f,end:hit+1.05f);
        var dir=K9Dir(c);
        // A cork float on one carrier: body, band, mast, tip and a faint light. It is big enough to read on the pool.
        Piece Cork(Sculpt stage,string id,Vector3 at){
            var hub=stage.Hub($"Float {id}",at);
            On(stage.Ovoid($"Cork {id}",at,SZ,.8f,1,cork,Surface.Plasma),hub);
            var ring=On(stage.Add($"Band {id}",Shape.Torus,at,.84f,.84f,band,Surface.Ivory),hub);
            ring.Thickness=.2f;ring.Segments=14;
            On(stage.Limb($"Mast {id}",at+SZ*.45f,at+SZ*1.25f,.14f,band,Surface.Ivory),hub);
            On(stage.Ovoid($"Tip {id}",at+SZ*1.3f,SZ,.28f,.28f,cork,Surface.Plasma),hub);
            On(stage.Light($"Catch {id}",at,1.3f,light,Surface.Spark,.3f),hub);
            return hub;
        }
        // A pool with a turning funnel and a ring of reeds. The water is a dark bed under a few dim turning
        // layers: the shared water floor plus three bright funnels stacked into a flat white disc.
        void Marsh(Sculpt stage,float wide,int reeds,float lasts){
            var bed=stage.Floor("Pool",new(0,0,.04f),wide*1.25f,Rgb(.02f,.06f,.1f),Surface.Veil,.85f);
            bed.Blend=Blend.Alpha;bed.FadeIn=.15f;
            var shore=stage.Floor("Shore",new(0,0,.08f),wide*1.15f,main*.6f,Surface.Wave,.35f);
            shore.FadeIn=.2f;shore.SpinDegreesPerSecond=25;
            for(float t=.05f;t<lasts-.5f;t+=.6f)
                Brief(stage.Floor($"Ripple {t:0.00}",new(0,0,.09f),wide*1.3f,main*.6f,Surface.Wave,.3f),t,.7f,.25f).Lavish=t>.1f;
            for(int j=0;j<2;j++){
                var turn=stage.Floor($"Funnel {j}",new(0,0,.1f+.01f*j),wide*(1.05f-.45f*j),j==0?main*.6f:deep,Surface.Accretion,.4f);
                turn.SpinDegreesPerSecond=-200-130*j;turn.FadeIn=.2f;
            }
            stage.Floor("Eye",new(0,0,.14f),wide*.3f,Rgb(.01f,.03f,.06f),Surface.Veil,.85f).Blend=Blend.Alpha;
            for(int i=0;i<reeds;i++){
                float a=i*MathF.Tau/reeds+.2f,r=wide*.58f;
                var foot=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),0);
                var top=foot*1.1f+SZ*(1.3f+.3f*(i%3));
                Sprout(stage.Limb($"Reed {i}",foot,top,.16f,marsh,Surface.Bark),.03f*i,.25f).Lavish=i%2==1;
                if(i%2==0)Sprout(stage.Ovoid($"Reed head {i}",top,top-foot,.28f,.62f,mud,Surface.Plasma),.1f+.03f*i,.25f);
            }
        }
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(dir));
            Marsh(s,2.8f,8,pull+.9f);
            var bob=Cork(s,"A",new(1,0,.55f));
            bob.Sizes.AddRange([(0,.2f),(.2f,1)]);
            bob.Duration=pull+.04f;bob.EndAtDuration=true;
            // It circles in on a tightening spiral and is drawn under at the hit.
            bob.Animate=(piece,time)=>{
                float f=Math.Clamp(time/pull,0,1),r=1.15f*(1-f*f),a=1.5f+f*f*14;
                piece.Node.Position=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.55f+.08f*MathF.Sin(time*9)-2.2f*Mathf.SmoothStep(.8f,1,f));
            };
            Brief(s.Streak("Drag",new(0,0,1.3f),new(0,0,.1f),.6f,light,.6f),pull-.12f,.3f,.5f);
            Brief(s.Light("Gulp",new(0,0,.4f),2,light,Surface.Starburst,.6f),pull-.02f,.24f,.3f);
            Brief(s.Floor("Pulled ring",new(0,0,.12f),3.4f,main,Surface.Wave,.5f),pull,.42f,.2f);
            s.Lasts(pull+.95f);
        }
        // The second pool, on open floor right at the caster's feet.
        var near=K9Open(c.Source+dir*1.1f,.5f,dir);
        float back=new Vector2(near.X-c.Source.X,near.Z-c.Source.Z).Length();
        var b=c.Stage(hit-.12f,near,Heading(dir));
        Marsh(b,2.2f,5,1);
        var prize=Cork(b,"B",new(0,0,.55f));
        prize.StartAt=.2f;
        prize.Path.AddRange([new(0,0,-1.4f),new(0,0,1.3f),new(0,0,.45f),new(0,0,.62f),new(0,0,.55f)]);
        prize.PathAt.AddRange([0,.14f,.28f,.38f,.48f]);
        Brief(b.Floor("Pop ring",new(0,0,.12f),2.8f,light,Surface.Wave,.5f),.2f,.4f,.2f);
        Brief(b.Light("Pop",new(0,0,.9f),1.6f,light,Surface.Starburst,.55f),.3f,.24f,.3f);
        Brief(b.Streak("Gain",new(0,0,.6f),new(-back,0,1.2f),.5f,light,.6f),.42f,.34f,.5f);
        Brief(b.Light("Fed",new(-back,0,1.2f),1.6f,light,Surface.Starburst,.55f),.62f,.3f,.3f).Lavish=true;
        b.Lasts(1.05f);
        return born+.15f;
    }

    // ── Marsh Crocolisk · Swallow · throat sac ───────────────────────────────
    // A great pale throat sac rises from marsh water behind the enemy and
    // swells, drawing a red mote out of each foe. It gulps once, and the glow
    // runs under the water to the crocolisk.
    float F29Swallow(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cream=Rgb(.6f,.56f,.42f),rib=Rgb(.86f,.42f,.5f),marsh=Rgb(.24f,.46f,.22f),dark=Rgb(.13f,.26f,.14f),red=Rgb(1,.14f,.12f),
            tooth=Rgb(.58f,.55f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),gulp=hit-born;
        c.Beats(formed:born+.55f,act:hit-.15f,settle:hit+.14f,end:hit+1.25f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Centre+dir*2+new Vector3(0,0,-.7f),1.3f,dir);
        const float size=1.35f;
        var back=c.Source-spot;back.Y=0;
        if(back.Length()<.5f)back=-dir;
        var s=c.Stage(born,spot,Heading(back),size);
        Ground(s,Vector3.Zero,4.4f,main,light,true,gulp+1.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.04f,.4f,gulp+.75f,.4f);
        Piece R(Piece part)=>On(part,rise);
        // The lower jaw lies on the water toward the enemy, with scutes behind.
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Jaw {side}",new(-.3f,side*.95f,.25f),new(2.4f,side*.12f,.2f),.5f,marsh,Surface.Plasma));
            for(int i=0;i<3;i++){
                float f=.25f+.25f*i;
                var gumline=new Vector3(-.3f,side*.95f,.45f).Lerp(new Vector3(2.4f,side*.12f,.4f),f);
                R(s.Limb($"Tooth {side}/{i}",gumline,gumline+SZ*.32f,.16f,tooth,Surface.Ivory,kind:Shape.Cone)).Lavish=i==1;
            }
        }
        R(s.Ovoid("Chin",new(2.3f,0,.22f),SX,.6f,.7f,marsh,Surface.Plasma));
        for(int i=0;i<5;i++){
            var scute=R(s.Limb($"Scute {i}",new(-1.1f-.2f*(i%2),-.9f+.45f*i,.3f),new(-1.3f-.2f*(i%2),-.9f+.45f*i,.85f),.4f,dark,Surface.Runestone,kind:Shape.Cone));
            scute.Segments=6;scute.Lavish=i%2==1;
        }
        var heart=new Vector3(0,0,1.25f);
        var swell=R(s.Hub("Swell",heart));
        swell.Sizes.AddRange([(0,.55f),(.5f,.8f),(Math.Max(.55f,gulp-.5f),.85f),(gulp-.06f,1.3f),(gulp+.06f,.72f),(gulp+.4f,.8f)]);
        swell.Animate=(piece,time)=>piece.Node.Position+=SZ*(.03f*MathF.Sin(time*7));
        Piece T(Piece part)=>On(part,swell);
        T(s.Ovoid("Belly",new(0,0,.75f),SZ,2.3f,1.3f,marsh,Surface.Plasma));
        T(s.Ovoid("Sac",heart,SZ,2.5f,2.1f,cream,Surface.Ivory)).Segments=28;
        for(int j=-2;j<=2;j++){
            float dz=.3f*j,girth=2.5f*MathF.Sqrt(1-dz*dz/1.1f)+.04f;
            var fold=T(s.Add($"Rib {j}",Shape.Torus,heart+SZ*dz,girth,girth,rib,Surface.Plasma));
            fold.Thickness=.06f;fold.Segments=28;fold.Lavish=j%2!=0;
        }
        var glow=T(s.Light("Taken",heart,3,red,Surface.Corona,.7f));
        Brief(glow,Math.Max(.3f,gulp-.5f),.64f,.4f);glow.FadeIn=.3f;
        Brief(s.Light("Gulp",heart,6,light,Surface.Starburst,1),gulp-.03f,.36f,.3f);
        Brief(s.Floor("Swallow ring",new(0,0,.14f),7,main,Surface.Wave,.9f),gulp,.6f,.15f);
        s.Lasts(gulp+1.2f);

        // The motes, the bites and the glow that runs home under the water.
        var draw=c.Stage(born,Vector3.Zero);
        var maw=W(spot)+SZ*(1.3f*size);
        int n=0;
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var chest=floor+SZ*1.1f;
            for(int i=0;i<2;i++){
                var mote=draw.Light($"Mote {m}/{i}",chest,1.3f,red,Surface.Spark,1);
                Arc(mote,chest,maw,1.2f+.4f*i,10);
                Brief(mote,Math.Max(.2f,gulp-.56f+.08f*i+.03f*n),.42f,.6f);mote.Lavish=i==1;
            }
            Brief(draw.Light($"Bite {m}",chest,2.3f,red,Surface.Starburst,.95f),gulp-.02f,.3f,.3f);
            Brief(draw.Floor($"Pallor {m}",floor+SZ*.1f,3,main,Surface.Wave,.8f),gulp,.45f,.15f);
            n++;
        }
        var from=W(spot)+SZ*.09f;
        var home=W(c.Source)+SZ*.09f;
        var run=draw.Floor("Run",from,1.7f,red,Surface.Stud,.8f);
        run.Path.AddRange([from,home]);
        Brief(run,gulp+.1f,.5f,.6f);
        for(int k=1;k<=3;k++)
            Brief(draw.Floor($"Ripple {k}",from.Lerp(home,k/4f),2.2f,light,Surface.Wave,.7f),gulp+.1f+.5f*k/4f,.45f,.25f).Lavish=k==2;
        Brief(draw.Light("Fed",W(c.Source)+SZ*1.2f,2.6f,light,Surface.Starburst,.9f),gulp+.58f,.34f,.3f);
        for(int k=0;k<4;k++){
            float a=k*MathF.Tau/4;
            var gain=draw.Light($"Gain {k}",W(c.Source)+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.5f,red,Surface.Spark,.9f);
            Brief(gain,gulp+.6f+.04f*k,.6f);gain.Travel=SZ*1.6f;gain.Lavish=k%2==1;
        }
        draw.Lasts(gulp+1.25f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Quake(c,born+.05f,.05f,.35f);
        return born+.3f;
    }
}
