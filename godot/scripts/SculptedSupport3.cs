using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The support package's debuffing second skills: eight Dazzle, eight Brand and seven Hush casts. Sixteen are spells
// thrown from the caster's hands, with nothing rising from the floor, and seven are objects where the move is one.
public partial class Valley
{
    static Sculptor[] Support3Table()=>[
        new("kind:8:1:Dazzle","silk shot",(v,c)=>v.F8BlindingSilk(c),.08f),
        new("kind:26:1:Dazzle","gaze beams",(v,c)=>v.F26StoneGaze(c),.08f),
        new("kind:45:1:Dazzle","thrown glitter",(v,c)=>v.F45MischiefDust(c),.07f),
        new("kind:82:1:Dazzle","pollen bud",(v,c)=>v.F82PollenBurst(c),.08f),
        new("kind:10:1:Dazzle","screech rings",(v,c)=>v.F10BlindingScreech(c),.08f),
        new("kind:43:1:Dazzle","mist coil",(v,c)=>v.F43MistVeil(c),.07f),
        new("kind:74:1:Dazzle","soot ball",(v,c)=>v.F74SmokePuff(c),.08f),
        new("kind:89:1:Dazzle","brine fan",(v,c)=>v.F89BrineSpray(c),.08f),
        new("kind:2:1:Brand","voodoo doll",(v,c)=>v.F2VoodooBrand(c),.1f),
        new("kind:23:1:Brand","branding iron",(v,c)=>v.F23HereticsBrand(c),.11f),
        new("kind:54:1:Brand","stinger tail",(v,c)=>v.F54MarkingSting(c),.11f),
        new("kind:16:1:Brand","claw crescents",(v,c)=>v.F16DragonsMark(c),.1f),
        new("kind:34:1:Brand","acid glob",(v,c)=>v.F34CorrodingSpit(c),.1f),
        new("kind:56:1:Brand","static bolt",(v,c)=>v.F56StaticCharge(c),.1f),
        new("kind:64:1:Brand","fire handprint",(v,c)=>v.F64ScorchMark(c),.09f),
        new("kind:77:1:Brand","fire trail",(v,c)=>v.F77EmberTouch(c),.1f),
        new("kind:20:1:Hush","pan pipes",(v,c)=>v.F20MockingPipes(c),.08f),
        new("kind:66:1:Hush","silk veil",(v,c)=>v.F66VeilOfSilence(c),.07f),
        new("kind:72:1:Hush","rot wave",(v,c)=>v.F72FesteringTouch(c),.08f),
        new("kind:1:1:Hush","counter bolts",(v,c)=>v.F1Counterspell(c),.08f),
        new("kind:75:1:Hush","downdraft",(v,c)=>v.F75BreathlessHeight(c),.08f),
        new("kind:78:1:Hush","storm eye",(v,c)=>v.F78EyeOfCalm(c),.08f),
        new("kind:98:1:Hush","padlocks",(v,c)=>v.F98SpellLock(c),.08f)];

    /// <summary>Gathers a spell at the caster's hand on an unturned stage. Hit is the stage second it lands.</summary>
    delegate void SpSpell(Sculpt f,Vector3 hand,float hit);

    // A spell cast from the hands: the charge gathers in front of the caster and is thrown at each target. Nothing
    // rises from the floor and nothing stands on it afterwards.
    float SpCast(Casting c,float lead,SpSpell charge,SpEach each)
    {
        float hit=c.Contact,born=Math.Max(.05f,hit-lead),last=hit-born;
        c.Beats(formed:born+.25f,act:hit-.2f,settle:hit+.12f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var hand=W(c.Source+K9Dir(c)*.7f-c.Centre)+SZ*Math.Clamp(HeadHeight.GetValueOrDefault(c.Who.Id,1.9f)*.72f,.9f,1.5f);
        charge(f,hand,last);
        foreach(int m in c.Marks)each(f,m,W(Places[m]-c.Centre),last,hand);
        // Review frames showed thrown spells as specks at this camera's distance. Everything but the floor marks is
        // drawn larger where it stands: a streak wider, a limb thicker, a light or a globe bigger.
        foreach(var p in f.Pieces){
            if(p.Unseen||p.Facing==Facing.Flat)continue;
            if(p.Kind==Shape.Beam)p.Height*=SpLoud;
            else if(p.Offset!=default)p.Width*=SpLoud;
            else{p.Width*=SpLoud;p.Height*=SpLoud;}
        }
        f.Lasts(last+.95f);
        return born+.2f;
    }
    const float SpLoud=1.7f;
    // A stage of its own at one unit's feet, enlarged, for a small object that has to read beside it. Its axes are
    // the world's and its origin is the unit's feet.
    Sculpt SpLocal(Casting c,int m,float scale,float hit)
    {
        var g=c.Stage(c.Contact-hit,Places[m],0,scale);
        g.Lasts(hit+.95f);
        return g;
    }
    // How high a unit's eyes are.
    float SpEyes(int m)=>HeadHeight.GetValueOrDefault(m,1.9f)-.28f;
    // A missile: a glowing head that flies from a to b, straight or lobbed, with a tail behind it.
    static Piece SpMissile(Sculpt f,string name,Vector3 a,Vector3 b,float depart,float flight,Color tint,float size,float arc=0)
    {
        var head=f.Ovoid(name,a,b-a,size,size*1.7f,tint,Surface.Plasma,.9f);
        if(arc>0)Arc(head,a,b,arc,8);else head.Path.AddRange([a,b]);
        Brief(head,depart,flight);head.FadeOut=.04f;
        Brief(f.Streak(name+" tail",a,b,size*1.3f,tint,.55f),depart+flight*.3f,flight,.6f).Lavish=true;
        return head;
    }
    // A jagged bolt between two points: three legs that flash together.
    static void SpBolt(Sculpt f,string name,Vector3 a,Vector3 b,float at,Color tint,float width=.4f)
    {
        var d=b-a;
        var side=new Vector3(-d.Y,d.X,0);side=side.LengthSquared()<1e-4f?SX:side.Normalized();
        Vector3[] p=[a,a+d*.33f+side*.45f+SZ*.2f,a+d*.66f-side*.4f-SZ*.1f,b];
        for(int i=0;i<3;i++)Brief(f.Streak($"{name} {i}",p[i],p[i+1],width,tint,.95f,Surface.Edge),at,.22f,.8f);
    }
    // Blind: a band across the eyes and a darkness round the head, for the rest of the cast.
    void SpBlinded(Sculpt f,int m,Vector3 foot,float at,Color band)
    {
        var eyes=foot+SZ*SpEyes(m);
        var fold=f.Add($"Blindfold {m}",Shape.Torus,eyes,.34f,.34f,band,Surface.Runestone);
        fold.Thickness=.4f;fold.Segments=16;Brief(Sprout(fold,at,.12f),at,.8f,.2f);
        Brief(f.Light($"Dark {m}",eyes,1.6f,Rgb(.02f,.02f,.03f),Surface.Veil,.75f),at,.8f,.5f).Blend=Blend.Alpha;
    }
    // Brand: a sigil that burns on the chest and a ring under the feet, for the rest of the cast.
    void SpBranded(Sculpt f,int m,Vector3 foot,float at,Color tint)
    {
        var chest=foot+SZ*(SpEyes(m)*.62f);
        var sigil=f.Light($"Brand {m}",chest,1.15f,tint,Surface.ThunderSigil,.95f);
        Brief(sigil,at,.85f,1.8f);sigil.FlashEvery=.22f;sigil.FlashOn=.16f;
        Brief(f.Floor($"Brand ring {m}",foot+SZ*.11f,2,tint,Surface.Sundial,.7f),at+.03f,.8f,.5f);
        Brief(f.Light($"Brand flare {m}",chest,2.4f,Colors.White.Lerp(tint,.5f),Surface.Starburst,.85f),at-.02f,.28f,.3f);
    }
    // No blessing takes: a grey pall is drawn in from all round, sinks into the chest and lies there.
    void SpHushed(Sculpt f,int m,Vector3 foot,float at,Color tint)
    {
        var chest=foot+SZ*(SpEyes(m)*.62f);
        for(int i=0;i<6;i++){
            var o=SX.Rotated(SZ,i*1.047f+.4f);var from=chest+o*.95f+SZ*(.35f-.13f*(i%4));
            var pall=f.Light($"Pall {m}/{i}",from,.72f,tint,Surface.Smoke,.8f);
            Brief(pall,at+.03f*i,.34f,.2f);pall.Travel=(chest-from)*.86f;pall.Lavish=i%2==1;
        }
        Brief(f.Light($"Dulled {m}",chest,1.5f,tint*.6f,Surface.Veil,.7f),at+.18f,.62f,.45f).Blend=Blend.Alpha;
        Brief(f.Floor($"Pall ground {m}",foot+SZ*.08f,1.9f,tint,Surface.Smoke,.6f),at,.8f,.4f);
    }

    // ── Mine Spider · Blinding Silk · silk shot ──────────────────────────────
    // A wad of silk is spun between the forelegs and shot in three strands at
    // the target's face, where it sets as a web over its eyes.
    float F8BlindingSilk(Casting c)
    {
        Color silk=Rgb(.6f,.6f,.62f),gland=Rgb(.5f,.75f,.35f),dark=Rgb(.2f,.18f,.24f);
        return SpCast(c,.95f,(f,hand,hit)=>{
            var wad=f.Ovoid("Wad",hand,SZ,.5f,.5f,silk,Surface.Ivory);
            wad.Sizes.AddRange([(0,.2f),(hit-.22f,1),(hit-.16f,.3f)]);SpUntil(wad,hit-.14f,.05f);
            for(int i=0;i<3;i++){
                var loop=f.Add($"Spin {i}",Shape.Torus,hand,.32f,.32f,silk,Surface.Plain,new(60*i,40*i,0),.7f);
                loop.Thickness=.06f;loop.Segments=16;loop.SpinDegreesPerSecond=420;SpUntil(loop,hit-.14f,.05f).Lavish=i==1;
            }
            Brief(f.Light("Gland",hand,1.2f,gland,Surface.Corona,.6f),0,hit-.1f,.4f);
        },(f,m,foot,hit,hand)=>{
            var face=foot+SZ*SpEyes(m);
            for(int i=-1;i<=1;i++){
                var strand=f.Streak($"Strand {m}/{i}",hand,face+new Vector3(0,i*.25f,.1f*i),.22f,silk,.9f,Surface.Silk);
                Brief(strand,hit-.16f+.03f*(i+1),.5f,.9f);
                SpMissile(f,$"Gob {m}/{i}",hand,face+new Vector3(0,i*.25f,0),hit-.17f+.03f*(i+1),.14f,silk,.2f).Lavish=i!=0;
            }
            var web=f.Light($"Web {m}",face,1.9f,silk,Surface.Web,.95f);
            Brief(Sprout(web,hit-.02f,.12f,.3f),hit-.02f,.85f,.3f);web.Blend=Blend.Alpha;
            SpBlinded(f,m,foot,hit,silk*.8f);
            for(int i=0;i<4;i++)Brief(f.Limb($"Guy {m}/{i}",face,foot+new Vector3(.9f*MathF.Cos(i*1.6f),.9f*MathF.Sin(i*1.6f),.05f),.03f,silk,Surface.Ivory),hit+.03f,.75f,.5f).Lavish=i%2==0;
        });
    }

    // ── Stone Basilisk · Stone Gaze · gaze beams ─────────────────────────────
    // The basilisk's eyes light and two green beams hold on the target's
    // face. Grey stone creeps over its eyes where they touch.
    float F26StoneGaze(Casting c)
    {
        Color gaze=Rgb(.5f,.9f,.3f),stone=Rgb(.45f,.45f,.47f),pupil=Rgb(.95f,.8f,.2f);
        return SpCast(c,.95f,(f,hand,hit)=>{
            for(int k=-1;k<=1;k+=2){
                var eye=f.Light($"Eye {k}",hand+new Vector3(0,k*.22f,.25f),.5f,pupil,Surface.Iris,.95f);
                eye.Sizes.AddRange([(0,.2f),(hit-.3f,1),(hit,1.6f),(hit+.3f,1)]);SpUntil(eye,hit+.45f,.2f);
            }
            Brief(f.Light("Stare",hand+SZ*.25f,2,gaze,Surface.Corona,.5f),.1f,hit+.3f,.5f);
        },(f,m,foot,hit,hand)=>{
            var face=foot+SZ*SpEyes(m);
            for(int k=-1;k<=1;k+=2){
                var beam=f.Streak($"Gaze {m}/{k}",hand+new Vector3(0,k*.22f,.25f),face+new Vector3(0,k*.12f,0),.3f,gaze,.85f,Surface.Edge);
                Brief(beam,hit-.3f,.65f,.4f);beam.FlashEvery=.09f;beam.FlashOn=.07f;
            }
            // Flakes of stone gather on the face before the band closes.
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var flake=f.Ovoid($"Flake {m}/{i}",face+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.4f*MathF.Sin(a*2)),SZ,.2f,.14f,stone,Surface.Masonry);
                flake.Path.AddRange([flake.Origin,face+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),0)]);Brief(flake,hit-.25f+.02f*i,.26f);flake.Lavish=i%2==1;
            }
            SpBlinded(f,m,foot,hit,stone);
            Brief(f.Light($"Dust {m}",face,1.6f,stone,Surface.Smoke,.6f),hit,.6f,.5f);
            Brief(f.Floor($"Stone ring {m}",foot+SZ*.1f,2,stone,Surface.Fracture,.8f),hit,.7f,.5f).Lavish=true;
        });
    }

    // ── Forest Grell · Mischief Dust · thrown glitter ────────────────────────
    // A fistful of sparkling dust is tossed in a high arc and bursts in a
    // glittering cloud round the target's head.
    float F45MischiefDust(Casting c)
    {
        Color gold=Rgb(1,.82f,.3f),pink=Rgb(.95f,.45f,.7f),teal=Rgb(.3f,.85f,.8f);
        Color[] tints=[gold,pink,teal];
        return SpCast(c,.95f,(f,hand,hit)=>{
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var mote=f.Light($"Pinch {i}",hand+new Vector3(.25f*MathF.Cos(a),.25f*MathF.Sin(a),.1f*MathF.Sin(a*2)),.3f,tints[i%3],Surface.Spark,.9f);
                mote.SpinDegreesPerSecond=300;SpUntil(mote,hit-.3f,.05f).Lavish=i%2==1;
            }
        },(f,m,foot,hit,hand)=>{
            var face=foot+SZ*SpEyes(m);
            for(int i=0;i<9;i++){
                var mote=f.Light($"Mote {m}/{i}",hand,.34f,tints[i%3],Surface.Spark,.95f);
                Arc(mote,hand,face+new Vector3(.3f*MathF.Cos(i*1.9f),.3f*MathF.Sin(i*1.9f),.2f*MathF.Sin(i*2.7f)),1.5f+.1f*(i%3),8);
                Brief(mote,hit-.3f+.012f*i,.3f);mote.Lavish=i%3==2;
            }
            for(int i=0;i<3;i++){
                var cloud=f.Light($"Glitter {m}/{i}",face+new Vector3(.2f*(i-1),0,.1f*i),1.3f,tints[i],Surface.Smoke,.55f);
                Brief(cloud,hit-.01f+.03f*i,.75f,.4f);cloud.Sparks=(tints[i],26,.9f,.07f);
            }
            SpBlinded(f,m,foot,hit+.02f,gold*.7f);
            Brief(f.Light($"Twinkle {m}",face,2.2f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.8f),hit-.02f,.25f,.3f);
        });
    }

    // ── Thorn Lasher · Pollen Burst · pollen bud ─────────────────────────────
    // A fat bud on a thorned stalk pushes up in front of the target, swells
    // and bursts, and a cloud of yellow pollen breaks over its face.
    float F82PollenBurst(Casting c)
    {
        Color stalk=Rgb(.24f,.46f,.2f),petal=Rgb(.8f,.3f,.45f),pollen=Rgb(.98f,.82f,.2f),thorn=Rgb(.6f,.2f,.2f);
        return SpFoes(c,.95f,1,1.8f,false,(s,R,hit)=>{
            R(s.Limb("Stalk",default,new(.15f,0,1.25f),.2f,stalk,Surface.Carving));
            for(int i=0;i<4;i++)R(s.Limb($"Thorn {i}",new(.04f*i,0,.3f+.25f*i),new(.04f*i+.22f*MathF.Cos(i*2.2f),.22f*MathF.Sin(i*2.2f),.42f+.25f*i),.1f,thorn,Surface.Ivory,kind:Shape.Cone)).Lavish=i%2==1;
            R(s.Ovoid("Calyx",new(.15f,0,1.3f),SZ,.5f,.4f,stalk,Surface.Carving));
            var heart=R(s.Ovoid("Bud",new(.15f,0,1.75f),SZ,.75f,.95f,pollen,Surface.Ivory));
            heart.Sizes.AddRange([(0,.7f),(hit-.3f,.8f),(hit-.04f,1.25f),(hit,.5f),(hit+.3f,.45f)]);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                var open=R(s.Hub($"Petal hinge {i}",new(.15f+.2f*MathF.Cos(a),.2f*MathF.Sin(a),1.35f)));
                open.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);open.Turn.AddRange([(0,0),(hit-.05f,4),(hit,-72),(hit+.3f,-62)]);
                On(s.Ovoid($"Petal {i}",new(.15f+.3f*MathF.Cos(a),.3f*MathF.Sin(a),1.85f),SZ,.5f,1.1f,i%2==0?petal:petal*.85f,Surface.Mint),open).StartAt=.03f*i;
            }
            Brief(s.Light("Pop",new(.15f,0,1.8f),2.6f,Colors.White.Lerp(pollen,.5f),Surface.Starburst,.85f),hit-.02f,.25f,.3f);
        },(f,m,foot,hit,from)=>{
            var face=foot+SZ*SpEyes(m);
            for(int i=0;i<5;i++){
                var puff=f.Light($"Pollen {m}/{i}",from,.9f,pollen,Surface.Smoke,.6f);
                puff.Path.AddRange([from,face+new Vector3(.25f*MathF.Cos(i*1.4f),.25f*MathF.Sin(i*1.4f),.15f*(i-2))]);
                Brief(puff,hit-.02f+.02f*i,.8f,.6f);puff.Sparks=(pollen,18,.6f,.06f);puff.Lavish=i%2==1;
            }
            SpBlinded(f,m,foot,hit+.1f,pollen*.75f);
        },crown:1.8f,near:1.25f);
    }

    // ── Storm Harpy · Blinding Screech · screech rings ───────────────────────
    // The harpy screams. Four jagged rings of sound widen on their way to the
    // target and the last one bursts white against its eyes.
    float F10BlindingScreech(Casting c)
    {
        Color sound=Rgb(.95f,.75f,.3f),echo=Rgb(.3f,.85f,.6f),throat=Rgb(.9f,.3f,.35f),white=Rgb(.95f,.95f,1);
        return SpCast(c,.95f,(f,hand,hit)=>{
            var maw=f.Light("Throat",hand+SZ*.2f,1,throat,Surface.Corona,.7f);
            maw.Sizes.AddRange([(0,.3f),(hit-.35f,1),(hit-.2f,1.8f),(hit+.2f,.6f)]);SpUntil(maw,hit+.3f,.2f);
        },(f,m,foot,hit,hand)=>{
            var face=foot+SZ*SpEyes(m);var mouth=hand+SZ*.2f;
            for(int i=0;i<4;i++){
                var ring=f.Light($"Screech {m}/{i}",mouth,.6f,i==3?white:sound,Surface.Fracture,.9f);
                ring.Path.AddRange([mouth,face]);Brief(ring,hit-.34f+.08f*i,.26f,.3f);ring.GrowTo=2.6f;ring.SpinDegreesPerSecond=200;ring.Lavish=i==1;
                var edge=f.Light($"Wave {m}/{i}",mouth,.7f,echo,Surface.Wave,.8f);
                edge.Path.AddRange([mouth,face]);Brief(edge,hit-.34f+.08f*i,.26f,.3f);edge.GrowTo=2.8f;edge.Lavish=i%2==0;
            }
            Brief(f.Light($"Whiteout {m}",face,3,white,Surface.Starburst,.95f),hit-.03f,.3f,.3f);
            SpBlinded(f,m,foot,hit+.04f,white*.6f);
            for(int i=0;i<3;i++){
                var shake=f.Light($"Ringing {m}/{i}",face,.8f,echo,Surface.Wave,.7f);
                Brief(shake,hit+.1f+.14f*i,.4f,.6f);shake.GrowTo=2.2f;shake.Lavish=i>0;
            }
        });
    }

    // ── Cloud Serpent · Mist Veil · mist coil ────────────────────────────────
    // A rope of mist winds out from the serpent in slow curves, reaches the
    // target and coils three times round its head.
    float F43MistVeil(Casting c)
    {
        Color mist=Rgb(.7f,.74f,.8f),deep=Rgb(.4f,.45f,.6f),glint=Rgb(.7f,.55f,.9f);
        return SpCast(c,1,(f,hand,hit)=>{
            Brief(f.Light("Breath",hand,1.4f,mist,Surface.Smoke,.6f),0,hit-.1f,.4f).SpinDegreesPerSecond=60;
        },(f,m,foot,hit,hand)=>{
            var face=foot+SZ*SpEyes(m);var d=face-hand;
            var side=new Vector3(-d.Y,d.X,0);side=side.LengthSquared()<1e-4f?SX:side.Normalized();
            // Ten puffs leave in file along a snaking line.
            for(int i=0;i<10;i++){
                var puff=f.Light($"Coil {m}/{i}",hand,.9f-.03f*i,i%3==0?deep:mist,Surface.Smoke,.6f);
                for(int k=0;k<=6;k++){float u=k/6f;puff.Path.Add(hand+d*u+side*(.55f*MathF.Sin(u*MathF.Tau*1.5f))+SZ*(.25f*MathF.Sin(u*MathF.PI)));}
                Brief(puff,hit-.42f+.035f*i,.4f);puff.Lavish=i%3==1;
            }
            var wind=f.Hub($"Wind {m}",face);
            wind.StartAt=hit-.05f;wind.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,t*5.5f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var wreath=On(f.Light($"Wreath {m}/{i}",face+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.12f*MathF.Sin(a*3)),.85f,i%2==0?mist:deep,Surface.Smoke,.65f),wind);
                Brief(wreath,hit-.05f,.9f,.4f);wreath.Lavish=i%2==1;
            }
            Brief(f.Light($"Eye {m}",face,.8f,glint,Surface.Iris,.6f),hit+.05f,.7f,.6f);
            SpBlinded(f,m,foot,hit+.02f,mist*.7f);
        });
    }

    // ── Hatchling · Smoke Puff · soot ball ───────────────────────────────────
    // The hatchling coughs up one fat ball of smoke. It lobs over, bursts on
    // the target's face and leaves it black with soot.
    float F74SmokePuff(Casting c)
    {
        Color soot=Rgb(.14f,.13f,.15f),smoke=Rgb(.42f,.42f,.46f),ember=Rgb(1,.55f,.15f);
        return SpCast(c,.95f,(f,hand,hit)=>{
            var ball=f.Ovoid("Ball",hand,SZ,.7f,.7f,soot,Surface.Runestone);
            ball.Sizes.AddRange([(0,.15f),(hit-.36f,1),(hit-.3f,1.15f)]);SpUntil(ball,hit-.3f,.03f);
            Brief(f.Light("Cough",hand,1.6f,ember,Surface.Corona,.6f),hit-.5f,.3f,.4f);
            for(int i=0;i<3;i++){var wisp=f.Light($"Wisp {i}",hand+SZ*.3f,.6f,smoke,Surface.Smoke,.5f);Brief(wisp,.1f+.1f*i,.5f,.5f);wisp.Travel=SZ*.8f;wisp.Lavish=i==1;}
        },(f,m,foot,hit,hand)=>{
            var face=foot+SZ*SpEyes(m);
            var shot=f.Ovoid($"Soot ball {m}",hand,SZ,.7f,.7f,soot,Surface.Runestone);
            Arc(shot,hand,face,1.4f,8);Brief(shot,hit-.3f,.3f);shot.SwingDegrees=200;
            for(int i=0;i<4;i++){
                var trail=f.Light($"Trail {m}/{i}",hand,.7f,smoke,Surface.Smoke,.5f);
                Arc(trail,hand,face,1.4f,8);Brief(trail,hit-.3f+.04f*(i+1),.3f);trail.Lavish=i%2==0;
            }
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var burst=f.Light($"Soot {m}/{i}",face,1.1f,i%2==0?soot:smoke,Surface.Smoke,.8f);
                Brief(burst,hit-.01f,.8f,.4f);burst.Travel=new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.4f);burst.Blend=Blend.Alpha;burst.Lavish=i%2==1;
            }
            Brief(f.Light($"Spark {m}",face,1.8f,ember,Surface.Starburst,.8f),hit-.02f,.22f,.3f);
            SpBlinded(f,m,foot,hit,soot);
        });
    }

    // ── Sea Serpent · Brine Spray · brine fan ────────────────────────────────
    // The serpent's tail slaps the water and a flat fan of spray is thrown
    // across at the target. Salt dries white over its eyes.
    float F89BrineSpray(Casting c)
    {
        Color brine=Rgb(.2f,.65f,.75f),foam=Rgb(.6f,.62f,.62f),salt=Rgb(.6f,.6f,.58f);
        return SpCast(c,.95f,(f,hand,hit)=>{
            var low=hand with{Z=.12f};
            Brief(f.Floor("Slap",low,2.4f,brine,Surface.Accretion,.8f),hit-.4f,.6f,.3f);
            Brief(f.Floor("Slap ring",low,1.2f,foam,Surface.Wave,.85f),hit-.34f,.45f,.3f).GrowTo=2.6f;
            for(int i=0;i<4;i++){
                var jet=f.Streak($"Splash {i}",low,low+new Vector3(.5f*MathF.Cos(i*1.6f),.5f*MathF.Sin(i*1.6f),1.2f),.4f,foam,.8f,Surface.Slipstream);
                Brief(jet,hit-.34f,.3f,.5f);jet.Lavish=i%2==1;
            }
        },(f,m,foot,hit,hand)=>{
            var face=foot+SZ*SpEyes(m);var low=hand with{Z=.3f};var d=face-low;
            var side=new Vector3(-d.Y,d.X,0);side=side.LengthSquared()<1e-4f?SX:side.Normalized();
            for(int i=-3;i<=3;i++){
                var sheet=f.Streak($"Spray {m}/{i}",low,face+side*(i*.3f)+SZ*(.08f*Math.Abs(i)),.5f,i%2==0?brine:foam,.75f,Surface.Slipstream);
                Brief(sheet,hit-.26f+.012f*Math.Abs(i),.34f,.4f);sheet.Lavish=Math.Abs(i)==2;
                var drop=f.Ovoid($"Drop {m}/{i}",low,SZ,.16f,.22f,brine,Surface.Mint);
                Arc(drop,low,face+side*(i*.3f),.7f+.1f*Math.Abs(i),6);Brief(drop,hit-.26f,.26f);drop.Lavish=i%2!=0;
            }
            Brief(f.Light($"Drench {m}",face,2.4f,Colors.White.Lerp(brine,.5f),Surface.Starburst,.85f),hit-.02f,.25f,.3f);
            for(int i=0;i<3;i++){var run=f.Ovoid($"Run {m}/{i}",face+new Vector3(.2f*(i-1),.1f,0),SZ,.12f,.3f,brine,Surface.Mint);Brief(run,hit+.03f*i,.6f);run.Travel=-SZ*(SpEyes(m)-.2f);run.Lavish=i!=1;}
            SpBlinded(f,m,foot,hit+.05f,salt);
        });
    }

    // ── Troll Magi · Voodoo Brand · voodoo doll ──────────────────────────────
    // A burlap doll on a stake rises facing the target. Three pins are pushed
    // into it, a sigil burns on its chest, and the same sigil burns on the foe.
    float F2VoodooBrand(Casting c)
    {
        Color burlap=Rgb(.62f,.5f,.3f),stitch=Rgb(.2f,.14f,.1f),sigil=Rgb(.95f,.2f,.15f),pin=Rgb(.6f,.62f,.66f),bead=Rgb(.75f,.1f,.3f);
        return SpFoes(c,1,1.05f,1.9f,false,(s,R,hit)=>{
            R(s.Limb("Stake",default,new(0,0,1),.12f,stitch,Surface.Plank));
            var doll=R(s.Hub("Doll",new(0,0,1.5f)));
            doll.Hinge=SY;doll.Turn.AddRange([(0,0),(hit-.3f,0),(hit-.26f,-8),(hit-.16f,4),(hit-.12f,-8),(hit-.02f,3),(hit,-12),(hit+.3f,0)]);
            Piece D(Piece p)=>On(p,doll);
            D(s.Ovoid("Body",new(0,0,1.5f),SZ,.8f,1.05f,burlap,Surface.Folio));
            D(s.Ovoid("Head",new(0,0,2.35f),SZ,.75f,.75f,burlap,Surface.Folio));
            for(int k=-1;k<=1;k+=2){
                D(s.Limb($"Arm {k}",new(0,k*.35f,1.8f),new(0,k*.9f,1.55f),.26f,burlap*.9f,Surface.Folio));
                D(s.Limb($"Leg {k}",new(0,k*.2f,1.1f),new(0,k*.4f,.55f),.28f,burlap*.9f,Surface.Folio));
                D(s.Ovoid($"Eye {k}",new(.34f,k*.16f,2.42f),SX,.14f,.08f,stitch,Surface.Runestone));
            }
            for(int i=0;i<3;i++)D(s.Limb($"Stitch {i}",new(.38f,-.14f,1.25f+.2f*i),new(.38f,.14f,1.3f+.2f*i),.04f,stitch,Surface.Runestone)).Lavish=i==1;
            float[] stabs=[hit-.28f,hit-.14f,hit-.02f];
            for(int i=0;i<3;i++){
                Vector3 tip=new(.3f,.3f*(i-1),1.35f+.3f*i),far=tip+new Vector3(.9f,.5f*(i-1),.8f);
                var needle=D(s.Limb($"Pin {i}",far,tip,.05f,pin,Surface.Ivory));
                needle.Path.AddRange([far+(far-tip)*.9f,far]);needle.StartAt=stabs[i]-.1f;needle.Duration=.1f;
                D(s.Ovoid($"Bead {i}",far,SZ,.16f,.16f,bead,Surface.Bronze)).StartAt=stabs[i];
            }
            var mark=D(s.Light("Sigil",new(.42f,0,1.55f),.9f,sigil,Surface.ThunderSigil,.95f));
            mark.StartAt=hit-.02f;mark.FlashEvery=.2f;mark.FlashOn=.15f;
            Brief(s.Light("Hex",new(.4f,0,1.6f),2.6f,Colors.White.Lerp(sigil,.5f),Surface.Starburst,.85f),hit-.03f,.28f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Tie {m}",from-SZ*.4f,foot+SZ*(SpEyes(m)*.62f),.3f,sigil,.75f),hit-.04f,.35f,.5f);
            SpBranded(f,m,foot,hit,sigil);
        },crown:1.9f);
    }

    // ── Scarlet Inquisitor · Heretic's Brand · branding iron ─────────────────
    // An iron stands heating in a brazier before the target. It is lifted out
    // red hot, swung over and pressed home.
    float F23HereticsBrand(Casting c)
    {
        Color iron=Rgb(.22f,.22f,.25f),coal=Rgb(.95f,.35f,.1f),hot=Rgb(1,.6f,.2f),grip=Rgb(.5f,.12f,.12f),ash=Rgb(.4f,.38f,.38f);
        return SpFoes(c,1,1.05f,1.9f,false,(s,R,hit)=>{
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3;
                R(s.Limb($"Leg {i}",new(-.5f+.45f*MathF.Cos(a),.45f*MathF.Sin(a),0),new(-.5f+.15f*MathF.Cos(a),.15f*MathF.Sin(a),.7f),.1f,iron,Surface.Runestone)).StartAt=.04f*i;
            }
            R(s.Ovoid("Bowl",new(-.5f,0,.8f),SZ,1,.5f,iron,Surface.Runestone));
            R(s.Ovoid("Coals",new(-.5f,0,.95f),SZ,.8f,.26f,coal,Surface.Plasma));
            R(s.Light("Coal glow",new(-.5f,0,1.1f),1.6f,coal,Surface.Flame,.7f)).SpinDegreesPerSecond=40;
            // The iron pivots on the bowl's rim: head in the coals, then over to the target at +x.
            var swing=R(s.Hub("Iron",new(-.2f,0,.95f)));
            swing.Hinge=SY;swing.Turn.AddRange([(0,-150),(hit-.4f,-150),(hit-.3f,-95),(hit-.14f,-60),(hit,8),(hit+.3f,2)]);
            Piece I(Piece p)=>On(p,swing);
            I(s.Limb("Rod",new(-.2f,0,.95f),new(1.9f,0,.95f),.09f,iron,Surface.Runestone));
            I(s.Limb("Grip",new(-.2f,0,.95f),new(.5f,0,.95f),.16f,grip,Surface.Folio));
            I(s.Add("Seal",Shape.Torus,new(2,0,.95f),.3f,.3f,hot,Surface.Plasma,new(0,90,0))).Thickness=.3f;
            I(s.Ovoid("Seal bar",new(2,0,.95f),SY,.14f,.56f,hot,Surface.Plasma));
            var heat=I(s.Light("Heat",new(2,0,.95f),1.2f,hot,Surface.Corona,.75f));
            heat.Sizes.AddRange([(0,.6f),(hit-.3f,1),(hit,1.8f),(hit+.3f,.8f)]);
            for(int i=0;i<4;i++){var fume=s.Light($"Fume {i}",new(2.1f,0,1.1f),.8f,ash,Surface.Smoke,.6f);Brief(fume,hit+.03f*i,.6f,.5f);fume.Travel=new(.2f,.2f*(i-1.5f),1.1f);fume.Lavish=i%2==1;}
        },(f,m,foot,hit,from)=>SpBranded(f,m,foot,hit,hot),crown:1.2f,near:2.15f);
    }

    // ── Dune Scorpid · Marking Sting · stinger tail ──────────────────────────
    // A scorpion's tail bursts out of the sand in front of the target, arches
    // over its own root and drives the sting in. The wound glows.
    float F54MarkingSting(Casting c)
    {
        Color shell=Rgb(.55f,.26f,.16f),joint=Rgb(.3f,.14f,.1f),venom=Rgb(.95f,.7f,.15f),sting=Rgb(.16f,.1f,.1f);
        return SpFoes(c,1,1.05f,2,false,(s,R,hit)=>{
            var whip=R(s.Hub("Tail",new(-.2f,0,0)));
            whip.Hinge=SY;whip.Turn.AddRange([(0,-30),(.3f,-30),(hit-.25f,-42),(hit,26),(hit+.1f,18),(hit+.3f,22)]);
            Piece T(Piece p)=>On(p,whip);
            // Six segments up and forward, each smaller, with the bulb and sting at the tip.
            Vector3 P(float u)=>new(-.2f+1.5f*u*u,0,2.7f*MathF.Sin(u*MathF.PI*.6f));
            for(int i=0;i<6;i++){
                float u=i/6f,v=(i+1)/6f;
                T(s.Ovoid($"Segment {i}",P(u).Lerp(P(v),.5f),P(v)-P(u),.62f-.05f*i,.75f,i%2==0?shell:shell*.84f,Surface.Mint)).StartAt=.03f*i;
                T(s.Ovoid($"Joint {i}",P(v),SY,.3f,.5f-.04f*i,joint,Surface.Runestone)).Lavish=i%2==1;
            }
            T(s.Ovoid("Bulb",P(1)+new Vector3(.15f,0,-.1f),SZ,.6f,.66f,shell,Surface.Mint));
            T(s.Limb("Sting",P(1)+new Vector3(.3f,0,-.25f),P(1)+new Vector3(.85f,0,-.9f),.26f,sting,Surface.Runestone,kind:Shape.Cone));
            var bead=T(s.Light("Venom",P(1)+new Vector3(.85f,0,-.9f),.5f,venom,Surface.Corona,.9f));
            bead.Sizes.AddRange([(0,.3f),(hit-.2f,1),(hit,2.2f),(hit+.3f,1)]);
            for(int i=0;i<5;i++){var grit=s.Light($"Sand {i}",new(-.2f,0,.3f),.8f,Rgb(.6f,.5f,.34f),Surface.Smoke,.5f);Brief(grit,.02f*i,.6f,.5f);grit.Travel=new(.6f*MathF.Cos(i*1.3f),.6f*MathF.Sin(i*1.3f),.7f);grit.Lavish=i%2==1;}
        },(f,m,foot,hit,from)=>{
            SpBranded(f,m,foot,hit,venom);
            var wound=f.Light($"Wound {m}",foot+SZ*(SpEyes(m)*.62f),.5f,venom,Surface.Corona,.95f);
            Brief(wound,hit,.85f,.4f);wound.Sizes.AddRange([(0,1),(.2f,1.6f),(.4f,1),(.6f,1.6f),(.8f,1)]);
        },crown:2.2f,near:1.6f);
    }

    // ── Dragon Guardian · Dragon's Mark · claw crescents ─────────────────────
    // Three crescents of fire are raked out of the air and fly at the target
    // one after another. Where they land three burning strokes stay.
    float F16DragonsMark(Casting c)
    {
        Color flame=Rgb(1,.5f,.12f),core=Rgb(1,.85f,.4f),char_=Rgb(.5f,.1f,.08f);
        return SpCast(c,1,(f,hand,hit)=>{
            for(int i=0;i<3;i++){
                var claw=f.Limb($"Rake {i}",hand+new Vector3(0,.22f*(i-1),.5f),hand+new Vector3(.1f,.22f*(i-1),-.3f),.26f,flame,Surface.Plasma,.85f,Shape.Cone);
                Sprout(claw,.1f+.06f*i,.15f);SpUntil(claw,hit-.3f+.06f*i,.05f);
            }
            Brief(f.Light("Kindle",hand,1.6f,flame,Surface.Corona,.6f),.05f,hit-.2f,.4f);
        },(f,m,foot,hit,hand)=>{
            var chest=foot+SZ*(SpEyes(m)*.62f);
            for(int i=0;i<3;i++){
                float at=hit-.3f+.06f*i;
                var shot=SpMissile(f,$"Crescent {m}/{i}",hand+new Vector3(0,.22f*(i-1),.1f),chest+new Vector3(0,.2f*(i-1),.1f),at,.24f,i==1?core:flame,.34f);
                shot.SwingDegrees=180;
                // The stroke each one leaves, slanted across the chest.
                var stroke=f.Streak($"Stroke {m}/{i}",chest+new Vector3(-.3f+.24f*(i-1),0,.55f),chest+new Vector3(.2f+.24f*(i-1),0,-.5f),.3f,flame,.9f,Surface.Flame);
                Brief(stroke,at+.24f,.75f,.5f);stroke.FlashEvery=.16f;stroke.FlashOn=.12f;stroke.Lavish=i==1;
            }
            SpBranded(f,m,foot,hit,flame);
            for(int i=0;i<3;i++){var cinder=f.Light($"Cinder {m}/{i}",chest,.4f,char_,Surface.Spark,.9f);Brief(cinder,hit+.05f*i,.6f);cinder.Travel=new(.5f*(i-1),.2f,1);cinder.Lavish=i!=1;}
        });
    }

    // ── Brine Hydra · Corroding Spit · acid glob ─────────────────────────────
    // A head rears and lobs a fat glob of green acid. It bursts on the target
    // and runs down it, hissing.
    float F34CorrodingSpit(Casting c)
    {
        Color acid=Rgb(.5f,.9f,.2f),dark=Rgb(.2f,.45f,.1f),fume=Rgb(.6f,.7f,.4f);
        return SpCast(c,1,(f,hand,hit)=>{
            var glob=f.Ovoid("Gather",hand+SZ*.2f,SZ,.6f,.6f,acid,Surface.Plasma,.9f);
            glob.Sizes.AddRange([(0,.15f),(hit-.4f,1),(hit-.34f,1.2f)]);SpUntil(glob,hit-.34f,.03f);
            for(int i=0;i<3;i++){var drip=f.Ovoid($"Drool {i}",hand+new Vector3(.1f*(i-1),.1f*(i-1),.1f),SZ,.12f,.26f,acid,Surface.Mint);Brief(drip,.1f+.12f*i,.4f);drip.Travel=-SZ*1.1f;drip.Lavish=i==1;}
        },(f,m,foot,hit,hand)=>{
            var chest=foot+SZ*(SpEyes(m)*.62f);
            SpMissile(f,$"Glob {m}",hand+SZ*.2f,chest,hit-.34f,.34f,acid,.5f,1.3f);
            Brief(f.Light($"Splat {m}",chest,2.4f,Colors.White.Lerp(acid,.6f),Surface.Starburst,.85f),hit-.02f,.25f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var fleck=f.Ovoid($"Fleck {m}/{i}",chest,SZ,.16f,.24f,i%2==0?acid:dark,Surface.Mint);
                Arc(fleck,chest,foot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.5f,6);Brief(fleck,hit,.35f);fleck.Lavish=i%2==1;
            }
            for(int i=0;i<4;i++){
                var run=f.Ovoid($"Run {m}/{i}",chest+new Vector3(.18f*(i-1.5f),.08f,.1f),SZ,.14f,.4f,acid,Surface.Mint);
                Brief(run,hit+.04f*i,.75f);run.Travel=-SZ*(SpEyes(m)*.55f);run.Lavish=i%2==0;
            }
            Brief(f.Floor($"Pool {m}",foot+SZ*.1f,1.9f,acid,Surface.Accretion,.75f),hit+.15f,.7f,.4f);
            for(int i=0;i<3;i++){var hiss=f.Light($"Hiss {m}/{i}",chest+SZ*.2f,.9f,fume,Surface.Smoke,.55f);Brief(hiss,hit+.08f*i,.7f,.5f);hiss.Travel=SZ*1.1f;hiss.Lavish=i==1;}
            SpBranded(f,m,foot,hit,acid);
        });
    }

    // ── Thunder Lizard · Static Charge · static bolt ─────────────────────────
    // Sparks crawl between the lizard's horns, then a bolt jumps to the target
    // twice. The charge stays on it, snapping.
    float F56StaticCharge(Casting c)
    {
        Color bolt=Rgb(.6f,.8f,1),white=Rgb(.95f,.97f,1),violet=Rgb(.55f,.4f,.95f);
        return SpCast(c,1,(f,hand,hit)=>{
            for(int i=0;i<4;i++){
                var crackle=f.Streak($"Crackle {i}",hand+new Vector3(0,-.3f,.3f*(i%2)),hand+new Vector3(.1f,.3f,.2f+.2f*(i%2)),.3f,i%2==0?bolt:violet,.9f,Surface.Edge);
                Brief(crackle,.1f+.08f*i,hit-.3f,.8f);crackle.FlashEvery=.11f+.02f*i;crackle.FlashOn=.05f;crackle.Lavish=i%2==1;
            }
            var ball=f.Light("Charge",hand+SZ*.2f,.9f,bolt,Surface.Corona,.8f);
            ball.Sizes.AddRange([(0,.3f),(hit-.1f,1.8f),(hit,.4f)]);SpUntil(ball,hit+.1f,.1f);
        },(f,m,foot,hit,hand)=>{
            var chest=foot+SZ*(SpEyes(m)*.62f);
            SpBolt(f,$"Bolt {m}a",hand+SZ*.2f,chest,hit-.03f,white);
            SpBolt(f,$"Bolt {m}b",hand+SZ*.2f,chest+SZ*.2f,hit+.1f,bolt,.3f);
            Brief(f.Light($"Arc flash {m}",chest,2.8f,white,Surface.Starburst,.95f),hit-.03f,.25f,.3f);
            // Three small arcs keep jumping across the body.
            for(int i=0;i<3;i++){
                float a=i*2.1f;
                var snap=f.Streak($"Snap {m}/{i}",chest+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.4f),chest+new Vector3(-.4f*MathF.Cos(a),-.4f*MathF.Sin(a),-.4f),.26f,i==1?violet:bolt,.9f,Surface.Edge);
                Brief(snap,hit+.12f,.72f,.8f);snap.FlashEvery=.13f+.03f*i;snap.FlashOn=.05f;snap.Lavish=i==1;
            }
            SpBranded(f,m,foot,hit,bolt);
        });
    }

    // ── Cinder Imp · Scorch Mark · fire handprint ────────────────────────────
    // The imp flings a small fireball. Where it strikes, a burning handprint
    // is left on the target and keeps burning.
    float F64ScorchMark(Casting c)
    {
        Color fire=Rgb(1,.5f,.12f),hot=Rgb(1,.85f,.4f),char_=Rgb(.3f,.08f,.05f);
        return SpCast(c,.95f,(f,hand,hit)=>{
            var ball=f.Ovoid("Fireball",hand,SZ,.5f,.5f,fire,Surface.Plasma,.9f);
            ball.Sizes.AddRange([(0,.15f),(hit-.26f,1)]);SpUntil(ball,hit-.22f,.03f);ball.SpinDegreesPerSecond=300;
            Brief(f.Light("Lick",hand,1.3f,fire,Surface.Flame,.75f),.05f,hit-.25f,.4f);
        },(f,m,foot,hit,hand)=>{
            var chest=foot+SZ*(SpEyes(m)*.62f);
            SpMissile(f,$"Flung {m}",hand,chest,hit-.22f,.22f,fire,.4f);
            Brief(f.Light($"Slap {m}",chest,2.4f,Colors.White.Lerp(fire,.5f),Surface.Starburst,.9f),hit-.02f,.25f,.3f);
            // A palm and five fingers of flame.
            var palm=f.Light($"Palm {m}",chest,.7f,hot,Surface.Flame,.95f);Brief(palm,hit,.85f,.5f);
            for(int i=0;i<5;i++){
                float a=MathF.PI*(.15f+.175f*i);
                var finger=f.Streak($"Finger {m}/{i}",chest+new Vector3(.2f*MathF.Cos(a),0,.2f*MathF.Sin(a)),chest+new Vector3(.62f*MathF.Cos(a),0,.62f*MathF.Sin(a)),.2f,i%2==0?fire:hot,.9f,Surface.Flame);
                Brief(finger,hit+.02f*i,.82f,.5f);finger.FlashEvery=.15f+.02f*i;finger.FlashOn=.12f;finger.Lavish=i%2==1;
            }
            Brief(f.Light($"Char {m}",chest,1.2f,char_,Surface.Veil,.7f),hit,.85f,.6f).Blend=Blend.Alpha;
            SpBranded(f,m,foot,hit,fire);
        });
    }

    // ── Flame Channeler · Ember Touch · fire trail ───────────────────────────
    // One ember falls from a fingertip to the ground. A line of fire runs from
    // it across the floor to the target and lights a rune under its feet.
    float F77EmberTouch(Casting c)
    {
        Color fire=Rgb(1,.5f,.12f),hot=Rgb(1,.85f,.4f),ash=Rgb(.3f,.26f,.26f);
        return SpCast(c,1.05f,(f,hand,hit)=>{
            var ember=f.Light("Ember",hand,.5f,hot,Surface.Corona,.95f);
            ember.Path.AddRange([hand,hand,hand with{Z=.15f}]);ember.PathAt.AddRange([0,hit-.6f,hit-.48f]);SpUntil(ember,hit-.44f,.05f);
            Brief(f.Floor("Catch",hand with{Z=.1f},1.2f,fire,Surface.Starburst,.8f),hit-.48f,.3f,.3f);
        },(f,m,foot,hit,hand)=>{
            var start=hand with{Z=.12f};var end=foot+SZ*.12f;
            // Nine flames light in order along the line, each a little after the last.
            for(int i=0;i<9;i++){
                float u=(i+1)/10f,at=hit-.46f+.045f*i;
                var tongue=f.Light($"Flame {m}/{i}",start.Lerp(end,u)+SZ*.3f,.7f+.05f*i,i%2==0?fire:hot,Surface.Flame,.9f);
                Brief(tongue,at,hit+.55f-at,.3f);tongue.Lavish=i%3==1;
                Brief(f.Floor($"Scorch {m}/{i}",start.Lerp(end,u),.7f,ash,Surface.Veil,.7f),at,hit+.6f-at,.5f).Blend=Blend.Alpha;
            }
            Brief(f.Streak($"Fuse {m}",start,end,.3f,hot,.8f),hit-.46f,.5f,.3f);
            var rune=f.Floor($"Rune {m}",end,2.2f,fire,Surface.Sundial,.9f);Brief(Sprout(rune,hit-.04f,.15f,.3f),hit-.04f,.85f,.3f);rune.SpinDegreesPerSecond=50;
            Brief(f.Streak($"Pillar {m}",end,end+SZ*2.6f,1.1f,fire,.7f,Surface.Flame),hit-.02f,.5f,.5f);
            SpBranded(f,m,foot,hit,fire);
        });
    }

    // ── Thorn Satyr · Mocking Pipes · pan pipes ──────────────────────────────
    // A set of reed pipes on a forked stick rises between the lines and plays
    // three sour notes at the enemy. Each note strikes a foe dumb.
    float F20MockingPipes(Casting c)
    {
        Color reed=Rgb(.72f,.6f,.3f),band=Rgb(.5f,.2f,.14f),sour=Rgb(.5f,.85f,.25f),stick=Rgb(.36f,.24f,.14f);
        return SpFoes(c,1,1.1f,2,false,(s,R,hit)=>{
            R(s.Limb("Stick",default,new(0,0,1.2f),.14f,stick,Surface.Bark));
            for(int k=-1;k<=1;k+=2)R(s.Limb($"Fork {k}",new(0,0,1.1f),new(0,k*.5f,1.6f),.1f,stick,Surface.Bark));
            var play=R(s.Hub("Pipes",new(0,0,1.8f)));
            play.Hinge=SX;play.Turn.AddRange([(0,-8),(hit-.42f,-8),(hit-.36f,8),(hit-.22f,-8),(hit-.16f,8),(hit-.04f,-8),(hit,10),(hit+.3f,0)]);
            Piece P(Piece p)=>On(p,play);
            for(int i=0;i<7;i++){
                float y=(i-3)*.22f,len=1.5f-.15f*i;
                P(s.Limb($"Reed {i}",new(0,y,1.6f),new(0,y,1.6f+len),.2f,i%2==0?reed:reed*.86f,Surface.Carving)).StartAt=.03f*i;
                P(s.Ovoid($"Mouth {i}",new(0,y,1.6f+len),SZ,.16f,.06f,band*.5f,Surface.Runestone)).Lavish=i%2==1;
            }
            for(int j=0;j<2;j++)P(s.Limb($"Binding {j}",new(.05f,-.8f,1.85f+.5f*j),new(.05f,.8f,1.85f+.5f*j),.26f,band,Surface.Folio));
            for(int n=0;n<3;n++){
                var note=s.Limb($"Sour note {n}",new(.2f,.4f*(n-1),2.9f),new(.2f,.4f*(n-1),3.3f),.26f,sour,Surface.Plasma,.85f,Shape.Cone);
                Brief(note,hit-.4f+.18f*n,.4f);note.Travel=new(1.2f,.3f*(n-1),.4f);note.SwingDegrees=140;note.Lavish=n==1;
            }
        },(f,m,foot,hit,from)=>{
            SpMissile(f,$"Jeer {m}",from+SZ*.6f,foot+SZ*SpEyes(m),hit-.2f,.2f,sour,.26f,.6f);
            SpHushed(f,m,foot,hit,sour);
        },crown:2.4f);
    }

    // ── Veil Dancer · Veil of Silence · silk veil ────────────────────────────
    // A long silk veil is unwound from the dancer's hand and drawn across the
    // whole enemy line, and a strip of it stays over every mouth.
    float F66VeilOfSilence(Casting c)
    {
        Color silk=Rgb(.8f,.5f,.85f),hem=Rgb(.95f,.8f,.4f),shade=Rgb(.45f,.25f,.55f);
        return SpCast(c,1,(f,hand,hit)=>{
            for(int i=0;i<3;i++){
                var turn=f.Add($"Unwind {i}",Shape.Torus,hand+SZ*(.2f*i-.2f),.4f+.12f*i,.4f+.12f*i,i==1?hem:silk,Surface.Plain,default,.7f);
                turn.Thickness=.12f;turn.Segments=20;turn.SpinDegreesPerSecond=260;SpUntil(turn,hit-.2f+.05f*i,.1f).Lavish=i==2;
            }
        },(f,m,foot,hit,hand)=>{
            var mouth=foot+SZ*(SpEyes(m)-.15f);
            int n=Array.IndexOf(c.Marks,m);float at=hit-.3f+.06f*n;
            var sweep=f.Streak($"Veil {m}",hand,mouth,.9f,silk,.75f,Surface.Silk);Brief(sweep,at,.4f,.3f);
            Brief(f.Streak($"Hem {m}",hand+SZ*.3f,mouth+SZ*.3f,.12f,hem,.85f),at+.02f,.36f,.3f).Lavish=true;
            var wrap=f.Add($"Wrap {m}",Shape.Torus,mouth,.36f,.36f,silk,Surface.Folio);
            wrap.Thickness=.5f;wrap.Segments=16;Brief(Sprout(wrap,at+.28f,.12f),at+.28f,.85f,.2f);
            for(int k=-1;k<=1;k+=2){
                var tail=f.Limb($"Tail {m}/{k}",mouth+new Vector3(0,k*.3f,0),mouth+new Vector3(-.1f,k*.7f,-.7f),.26f,k>0?silk:shade,Surface.Folio,kind:Shape.Cone);
                Brief(Sprout(tail,at+.3f,.12f),at+.3f,.8f,.2f);tail.SwingDegrees=20;tail.Lavish=k>0;
            }
            SpHushed(f,m,foot,hit+.02f,silk);
        });
    }

    // ── Plague Walker · Festering Touch · rot wave ───────────────────────────
    // A low tide of rot rolls from the walker's hand across the floor. Each
    // foe's ward shows as a bright ring, is smeared out and goes dark.
    float F72FesteringTouch(Casting c)
    {
        Color rot=Rgb(.5f,.6f,.2f),bile=Rgb(.3f,.36f,.12f),ward=Rgb(1,.85f,.4f),fly=Rgb(.12f,.12f,.1f);
        return SpCast(c,1,(f,hand,hit)=>{
            var low=hand with{Z=.1f};
            for(int i=0;i<3;i++){
                var tide=f.Floor($"Tide {i}",low,2+.6f*i,i%2==0?rot:bile,Surface.Accretion,.75f);
                tide.Path.AddRange([low,new(0,0,.1f)]);Brief(tide,hit-.42f+.1f*i,.5f,.5f);tide.GrowTo=2.6f;tide.SpinDegreesPerSecond=-70;tide.Lavish=i==1;
            }
            for(int i=0;i<5;i++){
                var reek=f.Light($"Reek {i}",low+SZ*.4f,1.1f,rot,Surface.Smoke,.55f);
                reek.Path.AddRange([low+SZ*.4f,new(.8f*MathF.Cos(i*1.3f),.8f*MathF.Sin(i*1.3f),.6f)]);Brief(reek,hit-.4f+.05f*i,.55f,.5f);reek.Lavish=i%2==1;
            }
            Brief(f.Light("Touch",hand,1.4f,bile,Surface.Corona,.6f),.05f,hit-.3f,.4f);
        },(f,m,foot,hit,hand)=>{
            var head=foot+SZ*(SpEyes(m)+.1f);
            var ring=f.Add($"Ward {m}",Shape.Torus,foot+SZ*1,.75f,.75f,ward,Surface.Plain,default,.85f);
            ring.Thickness=.07f;ring.Segments=24;Brief(ring,hit-.35f,.4f,.5f);ring.Sizes.AddRange([(0,.6f),(.12f,1),(.33f,1),(.4f,.3f)]);
            Brief(f.Streak($"Smear {m}",foot+new Vector3(-.8f,0,1.2f),foot+new Vector3(.8f,0,.8f),.7f,bile,.85f,Surface.Smoke),hit-.05f,.5f,.4f);
            Brief(f.Floor($"Mire {m}",foot+SZ*.1f,2.2f,rot,Surface.Accretion,.75f),hit-.02f,.85f,.4f);
            for(int i=0;i<3;i++){
                var pest=f.Ovoid($"Fly {m}/{i}",head+new Vector3(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),.2f),SX,.1f,.14f,fly,Surface.Runestone);
                Brief(pest,hit+.04f*i,.8f);pest.Travel=new(.4f*MathF.Sin(i*2f),.4f*MathF.Cos(i*2f),.3f);pest.Lavish=i>0;
            }
            SpHushed(f,m,foot,hit,rot);
        });
    }

    // ── Human Wizard · Counterspell · counter bolts ──────────────────────────
    // A spell circle begins to form over each foe. The wizard snaps a violet
    // bolt at every one and the circles are snuffed before they finish.
    float F1Counterspell(Casting c)
    {
        Color arcane=Rgb(.62f,.35f,.95f),pale=Rgb(.85f,.8f,1),theirs=Rgb(.95f,.6f,.25f);
        return SpCast(c,1,(f,hand,hit)=>{
            var seal=f.Light("Seal",hand,1.3f,arcane,Surface.Sundial,.9f);
            seal.SpinDegreesPerSecond=220;seal.Sizes.AddRange([(0,.2f),(hit-.3f,1),(hit-.16f,1.3f),(hit-.1f,.2f)]);SpUntil(seal,hit-.08f,.05f);
            for(int k=-1;k<=1;k+=2){
                var orbit=f.Light($"Orbit {k}",hand+new Vector3(0,k*.5f,0),.4f,pale,Surface.Spark,.95f);
                orbit.SpinDegreesPerSecond=400;SpUntil(orbit,hit-.16f,.05f);
            }
        },(f,m,foot,hit,hand)=>{
            var over=foot+SZ*(SpEyes(m)+.75f);
            // The foe's own spell: a circle that grows until the bolt arrives, then collapses.
            var circle=f.Light($"Their spell {m}",over,1.5f,theirs,Surface.Sundial,.9f);
            circle.SpinDegreesPerSecond=-160;circle.Sizes.AddRange([(0,.2f),(hit-.05f,1),(hit+.04f,.05f)]);Brief(circle,hit-.45f,.52f,.3f);
            SpMissile(f,$"Counter {m}",hand,over,hit-.16f,.16f,arcane,.3f);
            Brief(f.Light($"Snuff {m}",over,2.6f,Colors.White.Lerp(arcane,.4f),Surface.Starburst,.9f),hit-.02f,.25f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                var shard=f.Light($"Shard {m}/{i}",over,.4f,i%2==0?theirs:pale,Surface.Spark,.9f);
                Brief(shard,hit,.5f);shard.Travel=new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),-.5f);shard.Lavish=i%2==1;
            }
            SpHushed(f,m,foot,hit+.02f,arcane);
        });
    }

    // ── Peak Drake · Breathless Height · downdraft ───────────────────────────
    // Thin mountain air drops on the enemy in pale rings. Over each foe a
    // small flame gutters and goes out.
    float F75BreathlessHeight(Casting c)
    {
        Color thin=Rgb(.75f,.88f,1),frost=Rgb(.55f,.7f,.95f),candle=Rgb(1,.75f,.3f),smoke=Rgb(.5f,.5f,.55f);
        return SpCast(c,1,(f,hand,hit)=>{
            Brief(f.Streak("Exhale",hand,hand+new Vector3(0,0,2.6f),.9f,thin,.6f,Surface.Slipstream),.1f,hit-.3f,.5f);
            Brief(f.Light("Cold",hand,1.5f,frost,Surface.Corona,.55f),.05f,hit-.2f,.4f);
        },(f,m,foot,hit,hand)=>{
            var over=foot+SZ*(SpEyes(m)+.7f);
            var flame=f.Light($"Candle {m}",over,.7f,candle,Surface.Flame,.95f);
            flame.Sizes.AddRange([(0,1),(hit-.3f,1),(hit-.18f,.6f),(hit-.1f,.9f),(hit,.05f)]);Brief(flame,0,hit+.02f,.2f);
            for(int i=0;i<3;i++){
                var ring=f.Add($"Fall {m}/{i}",Shape.Torus,foot+SZ*4,1.1f,1.1f,i==2?frost:thin,Surface.Plain,default,.7f);
                ring.Thickness=.05f;ring.Segments=24;ring.Path.AddRange([foot+SZ*4,foot+SZ*.3f]);Brief(ring,hit-.36f+.12f*i,.34f,1);ring.GrowTo=.5f;ring.Lavish=i==1;
            }
            Brief(f.Streak($"Draft {m}",foot+SZ*4.2f,foot+SZ*.2f,.9f,thin,.5f,Surface.Slipstream),hit-.3f,.5f,.5f);
            for(int i=0;i<2;i++){var wisp=f.Light($"Out {m}/{i}",over,.6f,smoke,Surface.Smoke,.6f);Brief(wisp,hit+.02f+.1f*i,.6f,.5f);wisp.Travel=SZ*.9f;wisp.Lavish=i==1;}
            Brief(f.Floor($"Rime {m}",foot+SZ*.1f,2,frost,Surface.Fracture,.7f),hit,.8f,.5f);
            SpHushed(f,m,foot,hit+.02f,thin);
        });
    }

    // ── Tempest · Eye of Calm · storm eye ────────────────────────────────────
    // A spiral storm spins up over the middle of the enemy line. At the call
    // it stops dead, and a ring of still air spreads out over every foe.
    float F78EyeOfCalm(Casting c)
    {
        Color storm=Rgb(.4f,.5f,.7f),cloud=Rgb(.6f,.64f,.72f),calm=Rgb(.85f,.95f,1),flash=Rgb(.95f,.9f,.6f);
        return SpCast(c,1.05f,(f,hand,hit)=>{
            var eye=new Vector3(0,0,1.9f);
            var spin=f.Hub("Storm",eye);
            // It turns fast and stops at the hit.
            spin.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,MathF.Min(t,hit)*9-MathF.Max(0,MathF.Min(t,hit)-hit+.25f)*4);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                for(int j=0;j<3;j++){
                    float r=.7f+.6f*j,b=a+.45f*j;
                    var band=On(f.Light($"Arm {i}/{j}",eye+new Vector3(r*MathF.Cos(b),r*MathF.Sin(b),.1f*j),1.2f-.15f*j,j==0?storm:cloud,Surface.Smoke,.6f),spin);
                    SpUntil(band,hit+.25f,.25f).Lavish=(i+j)%2==1;
                }
            }
            var whirl=f.Floor("Whirl",new(0,0,.1f),2*c.Spread,storm,Surface.Accretion,.7f);
            whirl.SpinDegreesPerSecond=-300;SpUntil(whirl,hit,.1f);
            Brief(f.Streak("Reach",hand,eye,.4f,cloud,.6f,Surface.Slipstream),.05f,.5f,.5f);
            for(int i=0;i<2;i++)SpBolt(f,$"Storm flash {i}",eye+SZ*.6f,new(.6f*(i*2-1),.4f,.2f),hit-.4f+.16f*i,flash,.3f);
            var still=f.Add("Still",Shape.Torus,new(0,0,.3f),.5f,.5f,calm,Surface.Plain,default,.85f);
            still.Thickness=.04f;still.Segments=40;Brief(still,hit,.6f,1);still.GrowTo=c.Spread*2.4f;
            Brief(f.Floor("Calm",new(0,0,.1f),2*c.Spread,calm,Surface.Corona,.5f),hit,.85f,.3f);
            Brief(f.Light("Eye",eye,1.4f,calm,Surface.Iris,.8f),hit-.05f,.8f,.4f);
        },(f,m,foot,hit,hand)=>SpHushed(f,m,foot,hit+.05f,calm));
    }

    // ── Spellbinder · Spell Lock · padlocks ──────────────────────────────────
    // A ring of runes turns over each foe. A brass padlock drops through it,
    // its shackle swings shut and the runes stop.
    float F98SpellLock(Casting c)
    {
        Color brass=Rgb(.86f,.66f,.25f),steel=Rgb(.6f,.62f,.68f),rune=Rgb(.4f,.6f,1),dark=Rgb(.1f,.08f,.08f);
        return SpCast(c,1,(f,hand,hit)=>{
            var key=f.Limb("Key",hand+new Vector3(-.3f,0,0),hand+new Vector3(.3f,0,0),.08f,brass,Surface.Bronze);
            key.SwingDegrees=0;SpUntil(key,hit+.1f,.1f);
            var bow=f.Add("Key bow",Shape.Torus,hand+new Vector3(-.4f,0,0),.16f,.16f,brass,Surface.Bronze,new(90,0,0));bow.Thickness=.3f;SpUntil(bow,hit+.1f,.1f);
            Brief(f.Light("Turn",hand,1.4f,rune,Surface.Sundial,.8f),.05f,hit+.05f,.4f).SpinDegreesPerSecond=180;
        },(f,m,foot,hit,hand)=>{
            // Each lock is built on a stage of its own at the foe, half as large again.
            var g=SpLocal(c,m,1.5f,hit);hand=(hand-foot)/1.5f;foot=default;f=g;
            var over=SZ*((SpEyes(m)+.95f)/1.5f);
            var ring=f.Light($"Runes {m}",over,1.7f,rune,Surface.Sundial,.9f);
            ring.SpinDegreesPerSecond=140;
            ring.StartAt=.15f;SpUntil(ring,hit+.85f,.2f);
            var drop=f.Hub($"Lock {m}",over);
            drop.Path.AddRange([over+SZ*2.6f,over+SZ*2.6f,over]);drop.PathAt.AddRange([0,hit-.26f,hit-.1f]);drop.StartAt=0;
            Piece L(Piece p)=>SpUntil(On(p,drop),hit+.85f,.15f);
            L(s_(f,$"Body {m}",over-SZ*.1f,brass));
            L(f.Ovoid($"Plate {m}",over+new Vector3(-.05f,0,-.1f),SX,.5f,.2f,brass*.85f,Surface.Bronze));
            L(f.Ovoid($"Keyhole {m}",over+new Vector3(-.16f,0,-.1f),SX,.14f,.08f,dark,Surface.Runestone));
            var shackle=L(f.Hub($"Shackle {m}",over+new Vector3(0,.2f,.15f)));
            shackle.Hinge=SX;shackle.Turn.AddRange([(0,-70),(hit-.08f,-70),(hit,0),(hit+.3f,0)]);
            On(SpUntil(f.Add($"Bow {m}",Shape.Torus,over+SZ*.2f,.2f,.2f,steel,Surface.Bronze,new(0,90,0)),hit+.85f,.15f),shackle).Thickness=.26f;
            Brief(f.Streak($"Bind {m}",hand,over,.25f,rune,.7f),hit-.2f,.3f,.5f).Lavish=true;
            Brief(f.Light($"Click {m}",over,2.2f,Colors.White.Lerp(rune,.4f),Surface.Starburst,.9f),hit-.02f,.25f,.3f);
            Brief(f.Floor($"Locked {m}",foot+SZ*.1f,2,rune,Surface.Stud,.6f),hit,.85f,.5f);
        });
        // The lock's case: a squat barrel of brass.
        static Piece s_(Sculpt f,string name,Vector3 at,Color brass)=>f.Ovoid(name,at,SZ,.56f,.5f,brass,Surface.Bronze);
    }
}
