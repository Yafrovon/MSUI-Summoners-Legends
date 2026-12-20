using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The support package: one cast for each of its 72 placements, in four files. This file holds the skeletons they
// share and the six Embolden casts. A skeleton places the subject, gives it its ground, raises and sinks it and
// marks each unit the move touches. The subject, its joint and its colours are the cast's own.
public partial class Valley
{
    static Sculptor[] Support0Table()=>[
        new("kind:31:1:Embolden","spirit paw",(v,c)=>v.F31SpiritClaw(c),0),
        new("kind:33:1:Embolden","pounding forearms",(v,c)=>v.F33PoundingFists(c),0),
        new("kind:97:1:Embolden","perched eye",(v,c)=>v.F97EagleEye(c),0),
        new("kind:9:1:Embolden","tusked fist",(v,c)=>v.F9BloodFury(c),0),
        new("kind:17:1:Embolden","singing whelk",(v,c)=>v.F17SirenSong(c),0),
        new("kind:62:1:Embolden","hippogryph head",(v,c)=>v.F62SkywardCry(c),0)];

    // Review frames showed the first six a fifth too small beside the units.
    const float SpScale=1.22f;
    /// <summary>Builds a subject on its stage. R mounts a part on the carrier that rises and sinks. Hit is the stage
    /// second at which the move lands.</summary>
    delegate void SpBuild(Sculpt s,Func<Piece,Piece> R,float hit);
    /// <summary>Draws what one unit shows, on an unturned stage whose axes are the world's. From is the subject's
    /// crown in that stage.</summary>
    delegate void SpEach(Sculpt field,int mark,Vector3 foot,float hit,Vector3 from);

    // A subject on the party's side: it rises on open floor upstage of the party and faces it, acts at the hit
    // and blesses each ally. Centred puts it in the middle of the party, for a dome or a ring around them.
    float SpParty(Casting c,float lead,float size,float ground,bool water,SpBuild build,SpEach? each=null,bool centred=false,float crown=1.6f,bool sky=false)
    {
        float hit=c.Contact,born=Math.Max(.05f,hit-lead),last=hit-born;
        size*=SpScale;
        c.Beats(formed:born+.32f,act:hit-.12f,settle:hit+.12f,end:hit+1);
        var spot=centred?c.Centre:SecondsDSpot(c.Centre,c.Spread+.35f,c.Facing);
        var s=c.Stage(born,spot,centred?Heading(c.Facing):Heading(c.Centre-spot),size);
        SpCarry(c,s,build,last,ground,water,sky,centred);
        SpField(c,spot,crown*size,last,each,true);
        return born+.3f;
    }
    // A subject aimed at the enemy: it rises between the lines, faces the foes and acts on each at the hit.
    float SpFoes(Casting c,float lead,float size,float ground,bool water,SpBuild build,SpEach each,float crown=1.6f,float near=0)
    {
        float hit=c.Contact,born=Math.Max(.05f,hit-lead),last=hit-born;
        size*=SpScale;
        c.Beats(formed:born+.32f,act:hit-.14f,settle:hit+.12f,end:hit+1);
        var dir=K9Dir(c);
        // Near stands the subject that far in front of the first foe, for something that must reach it.
        var spot=near>0?Places[c.Marks[0]]-dir*near:K9Open(c.Centre-dir*(c.Spread*.78f),1.1f,-dir);
        var s=c.Stage(born,spot,Heading((near>0?Places[c.Marks[0]]:c.Centre)-spot),size);
        SpCarry(c,s,build,last,ground,water);
        SpField(c,spot,crown*size,last,each,false);
        return born+.3f;
    }
    // A subject that stands with one ally: in front of it, facing the enemy, with a line back to the caster.
    float SpWard(Casting c,float lead,float size,float ground,bool water,SpBuild build,SpEach? each=null,float ahead=.95f)
    {
        float hit=c.Contact,born=Math.Max(.05f,hit-lead),last=hit-born;
        size*=SpScale;
        c.Beats(formed:born+.32f,act:hit-.12f,settle:hit+.12f,end:hit+1);
        var spot=Places[c.Marks[0]]+c.Facing.Normalized()*ahead;
        var s=c.Stage(born,spot,Heading(c.Facing),size);
        SpCarry(c,s,build,last,ground,water);
        SpField(c,spot,1.2f*size,last,(f,m,foot,at,from)=>{
            // The caster's bond to what it has raised.
            var hand=W(c.Source-c.Centre)+SZ*1.2f;
            if((c.Source-spot).Length()>1.2f)Brief(f.Streak("Bond",hand,from,.3f,c.Light,.7f),at-.25f,.9f,.6f);
            each?.Invoke(f,m,foot,at,from);
        },true);
        return born+.3f;
    }
    void SpCarry(Casting c,Sculpt s,SpBuild build,float last,float ground,bool water,bool sky=false,bool calm=false)
    {
        var rise=s.Hub("Rise",default);
        if(sky||calm){
            // A subject of the sky, or a ring raised around the party itself, stands over a pool of light. The floor
            // under the party's own feet is not broken open.
            var pool=s.Floor("Calm pool",SZ*.08f,ground,c.Main,Surface.Corona,.5f);pool.FadeIn=.25f;
            Brief(s.Floor("Calm ring",SZ*.1f,ground*1.15f,c.Light,Surface.Wave,.7f),0,.6f,.3f);
            if(sky)rise.Path.AddRange([SZ*4.2f,Vector3.Zero,Vector3.Zero,SZ*4.6f]);
            else rise.Path.AddRange([-SZ*3.4f,Vector3.Zero,Vector3.Zero,-SZ*3.6f]);
        }else{
            Ground(s,Vector3.Zero,ground,c.Main,c.Light,water,last+1.05f);
            rise.Path.AddRange([-SZ*3.4f,Vector3.Zero,Vector3.Zero,-SZ*3.6f]);
        }
        rise.PathAt.AddRange([0,.25f,last+.45f,last+.75f]);
        build(s,p=>On(p,rise),last);
        s.Lasts(last+1.05f);
    }
    void SpField(Casting c,Vector3 spot,float crown,float last,SpEach? each,bool blessing)
    {
        var f=c.Stage(c.Contact-last,c.Centre);
        var from=W(spot-c.Centre)+SZ*crown;
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre);
            if(blessing){
                // What every buff shares: a thread from the subject, a ring underfoot and a star at the chest.
                Brief(f.Streak($"Thread {m}",from,foot+SZ*1.1f,.28f,c.Light,.55f),last-.05f,.3f,.5f).Lavish=true;
                Brief(f.Floor($"Ring {m}",foot+SZ*.1f,2.3f,c.Main,Surface.Wave,.8f),last,.5f,.4f);
                Brief(f.Light($"Star {m}",foot+SZ*1.2f,1.8f,c.Light,Surface.Starburst,.65f),last+.02f,.4f,.4f);
            }
            each?.Invoke(f,m,foot,last,from);
        }
        f.Lasts(last+1.05f);
    }
    // The mark of Threat under the singer of a war song: every single attack must now come to it.
    static void SpThreat(Sculpt f,Casting c,int m,Vector3 foot,float hit)
    {
        if(m!=c.Who.Id)return;
        var red=Rgb(.9f,.2f,.15f);
        for(int i=0;i<2;i++){
            var ring=f.Add($"Threat {i}",Shape.Torus,foot+SZ*.12f,1.1f,1.1f,red,Surface.Plain,default,.8f);
            ring.Thickness=.07f;ring.Segments=24;Brief(ring,hit+.08f+.18f*i,.6f,1.8f);ring.GrowTo=.9f;
        }
        Brief(f.Limb("Threat mark",foot+SZ*3,foot+SZ*2.35f,.5f,red,Surface.Plasma,.85f,Shape.Cone),hit+.1f,.75f,.4f);
    }
    // Ends a part at a stage second of its own.
    static Piece SpUntil(Piece p,float end,float fade=.12f){p.EndAtDuration=true;p.Duration=Math.Max(.05f,end-p.StartAt);p.FadeOut=fade;return p;}

    // ── Timbermaw · Spirit of the Claw · spirit paw ──────────────────────────
    // A carved bear stump rises with a ghostly paw held over it. The paw rakes
    // down toward the party and leaves three claw strokes of light on each ally.
    float F31SpiritClaw(Casting c)
    {
        Color bark=Rgb(.42f,.27f,.15f),paint=Rgb(.82f,.6f,.2f),spirit=Rgb(.3f,.85f,.8f),nail=Rgb(.55f,.58f,.5f);
        return SpParty(c,.95f,1.1f,2.2f,false,(s,R,hit)=>{
            R(s.Limb("Stump",default,new(0,0,1.1f),.9f,bark,Surface.Bark));
            R(s.Add("Brow",Shape.Torus,new(0,0,.95f),.5f,.5f,paint,Surface.Carving)).Thickness=.2f;
            for(int k=-1;k<=1;k+=2)R(s.Ovoid($"Eye {k}",new(.42f,k*.2f,.7f),SX,.16f,.1f,paint,Surface.Ivory));
            R(s.Ovoid("Snout",new(.45f,0,.42f),SX,.3f,.34f,bark*.8f,Surface.Bark));
            var paw=R(s.Hub("Paw",new(-.1f,0,2)));
            paw.Hinge=SY;paw.Turn.AddRange([(0,0),(.3f,-35),(hit-.16f,-40),(hit,55),(hit+.25f,40)]);
            Piece P(Piece p)=>On(p,paw);
            P(s.Ovoid("Pad",new(.05f,0,2.35f),SZ,.8f,.9f,spirit,Surface.Plasma,.7f));
            for(int i=0;i<4;i++){
                float y=(i-1.5f)*.24f;
                P(s.Ovoid($"Toe {i}",new(.25f,y,2.8f),SZ,.24f,.3f,spirit,Surface.Plasma,.75f));
                P(s.Limb($"Claw {i}",new(.32f,y,2.9f),new(.8f,y,3.3f),.14f,nail,Surface.Ivory,kind:Shape.Cone)).StartAt=.04f*i;
            }
            P(s.Light("Ghost",new(.1f,0,2.5f),2.2f,spirit,Surface.Corona,.5f));
            Brief(s.Light("Rake flash",new(1,0,1.6f),2.6f,c.Light,Surface.Starburst,.8f),hit-.02f,.3f,.3f);
        },(f,m,foot,hit,from)=>{
            for(int i=-1;i<=1;i++)
                Brief(f.Streak($"Stroke {m}/{i}",foot+new Vector3(-.3f+i*.22f,0,1.7f),foot+new Vector3(.25f+i*.22f,0,.8f),.22f,spirit,.8f),hit+.03f*i+.03f,.4f,.5f).Lavish=i!=0;
        },crown:2.4f);
    }

    // ── Jungle Silverback · Pounding Fists · pounding forearms ───────────────
    // Two great furred forearms come up out of the floor and beat their fists
    // together twice. Each blow throws a ring across the party.
    float F33PoundingFists(Casting c)
    {
        Color fur=Rgb(.3f,.26f,.34f),skin=Rgb(.62f,.36f,.3f),cuff=Rgb(.85f,.65f,.2f);
        return SpParty(c,1,1.15f,2.6f,false,(s,R,hit)=>{
            float first=hit-.32f;
            for(int k=-1;k<=1;k+=2){
                var elbow=R(s.Hub($"Elbow {k}",new(0,k*.95f,.15f)));
                elbow.Hinge=SX;elbow.Turn.AddRange([(0,0),(.3f,-k*14),(first-.1f,-k*18),(first,k*31),(first+.12f,-k*16),(hit-.08f,-k*20),(hit,k*33),(hit+.3f,k*12)]);
                Piece A(Piece p)=>On(p,elbow);
                A(s.Limb($"Forearm {k}",new(0,k*.95f,.1f),new(0,k*.95f,1.35f),.78f,fur,Surface.Carving));
                A(s.Add($"Cuff {k}",Shape.Torus,new(0,k*.95f,1.15f),.4f,.4f,cuff,Surface.Bronze)).Thickness=.24f;
                A(s.Ovoid($"Fist {k}",new(0,k*.95f,1.75f),SX,.82f,.9f,skin,Surface.Ivory));
                for(int i=0;i<4;i++)A(s.Ovoid($"Knuckle {k}/{i}",new((i-1.5f)*.2f,k*.72f,1.85f),SY,.2f,.2f,skin*.8f,Surface.Ivory)).Lavish=i%2==1;
                A(s.Ovoid($"Thumb {k}",new(.42f,k*.9f,1.6f),SZ,.24f,.36f,skin,Surface.Ivory));
            }
            for(int n=0;n<2;n++){
                float at=n==0?first:hit;
                Brief(s.Light($"Clap {n}",new(0,0,1.7f),2.4f+n,c.Light,Surface.Starburst,.85f),at-.01f,.28f,.3f);
                var ring=s.Add($"Clap ring {n}",Shape.Torus,new(0,0,1.7f),.6f,.6f,n==0?c.Main:c.Light,Surface.Plain,new(0,90,0),.6f);
                ring.Thickness=.06f;ring.Segments=28;Brief(ring,at,.45f,.5f);ring.GrowTo=4+n;
            }
        });
    }

    // ── Farstrider · Eagle Eye · perched eye ─────────────────────────────────
    // A falconer's perch rises carrying one great eagle eye under a feathered
    // brow. The lid narrows, the eye glints and a sight line runs to each ally.
    float F97EagleEye(Casting c)
    {
        Color wood=Rgb(.4f,.27f,.17f),feather=Rgb(.5f,.33f,.2f),white=Rgb(.6f,.6f,.56f),iris=Rgb(.92f,.66f,.1f),pennant=Rgb(.2f,.52f,.27f);
        return SpParty(c,.95f,1.1f,2,false,(s,R,hit)=>{
            R(s.Limb("Post",default,new(0,0,1.25f),.2f,wood,Surface.Plank));
            R(s.Limb("Bar",new(0,-.7f,1.25f),new(0,.7f,1.25f),.16f,wood,Surface.Plank));
            R(s.Limb("Pennant",new(0,.62f,1.2f),new(0,.66f,.55f),.34f,pennant,Surface.Folio,kind:Shape.Cone));
            R(s.Ovoid("Ball",new(0,0,1.95f),SX,1.25f,1.2f,white,Surface.Ivory));
            R(s.Light("Iris",new(.62f,0,1.95f),.95f,iris,Surface.Iris,.95f));
            var pupil=R(s.Ovoid("Pupil",new(.6f,0,1.95f),SZ,.3f,.34f,Rgb(.05f,.04f,.03f),Surface.Runestone));
            pupil.Sizes.AddRange([(0,1),(hit-.3f,1),(hit-.05f,.55f),(hit+.3f,.8f)]);
            var lid=R(s.Hub("Lid",new(0,0,1.95f)));
            lid.Hinge=SY;lid.Turn.AddRange([(0,62),(.3f,62),(.45f,0),(hit-.28f,0),(hit-.06f,30),(hit+.35f,8)]);
            for(int i=-2;i<=2;i++){
                var plume=On(s.Limb($"Brow {i}",new(.1f,i*.26f,2.5f),new(.75f,i*.3f,2.62f-.05f*Math.Abs(i)),.3f,feather,Surface.Carving,kind:Shape.Cone),lid);
                plume.StartAt=.03f*(i+2);plume.Lavish=i%2!=0;
            }
            On(s.Ovoid("Lid shell",new(.1f,0,2.35f),SX,1.3f,.5f,feather,Surface.Carving),lid);
            Brief(s.Light("Glint",new(.7f,.18f,2.1f),2.2f,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.95f),hit-.03f,.35f,.3f);
        },(f,m,foot,hit,from)=>{
            var ring=f.Add($"Sight {m}",Shape.Torus,foot+SZ*1.25f,.5f,.5f,iris,Surface.Plain,new(90,0,0),.7f);
            ring.Thickness=.07f;ring.Segments=20;Brief(ring,hit+.02f,.5f,1.8f);ring.Facing=Facing.FaceCamera;
        },crown:2);
    }

    // ── Orc Raider · Blood Fury · tusked fist ────────────────────────────────
    // A green fist on a bound forearm punches up out of the floor between two
    // tusks, tightens, and bursts into a red haze that rolls over the party.
    float F9BloodFury(Casting c)
    {
        Color skin=Rgb(.36f,.5f,.25f),tusk=Rgb(.6f,.56f,.44f),red=Rgb(.78f,.12f,.1f),iron=Rgb(.2f,.2f,.23f);
        return SpParty(c,.95f,1.1f,2.3f,false,(s,R,hit)=>{
            R(s.Limb("Forearm",default,new(0,0,1.3f),.6f,skin,Surface.Ivory));
            for(int i=0;i<3;i++)R(s.Add($"Wrap {i}",Shape.Torus,new(0,0,.35f+.3f*i),.36f,.36f,i==1?red:iron,Surface.Bronze)).Thickness=.22f;
            var fist=R(s.Hub("Fist",new(0,0,1.7f)));
            fist.Sizes.AddRange([(0,1),(hit-.3f,1),(hit-.1f,.84f),(hit,1.28f),(hit+.3f,1.05f)]);
            Piece F(Piece p)=>On(p,fist);
            F(s.Ovoid("Knuckles",new(0,0,1.75f),SY,.95f,1,skin,Surface.Ivory));
            for(int i=0;i<4;i++)F(s.Ovoid($"Finger {i}",new(.36f,(i-1.5f)*.24f,1.72f),SZ,.24f,.5f,skin*.85f,Surface.Ivory)).Lavish=i%2==0;
            F(s.Ovoid("Thumb",new(.3f,0,1.42f),SY,.26f,.8f,skin,Surface.Ivory));
            for(int k=-1;k<=1;k+=2){
                R(s.Limb($"Tusk root {k}",new(-.1f,k*.85f,0),new(0,k*1.05f,.95f),.34f,tusk,Surface.Ivory)).StartAt=.06f;
                R(s.Limb($"Tusk {k}",new(0,k*1.05f,.9f),new(.1f,k*.8f,1.95f),.3f,tusk,Surface.Ivory,kind:Shape.Cone)).StartAt=.1f;
            }
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var haze=s.Light($"Haze {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.6f),1.5f,red,Surface.Smoke,.6f);
                Brief(haze,hit-.02f+.02f*i,.7f,.4f);haze.Travel=new(1.6f*MathF.Cos(a),1.6f*MathF.Sin(a),.5f);haze.Lavish=i%2==1;
            }
            Brief(s.Light("Burst",new(0,0,1.75f),3,red.Lerp(c.Light,.4f),Surface.Starburst,.85f),hit-.02f,.3f,.3f);
        },(f,m,foot,hit,from)=>{
            var mist=f.Light($"Fury {m}",foot+SZ*.9f,1.9f,red,Surface.Smoke,.55f);
            Brief(mist,hit+.06f,.6f,.5f);mist.Travel=SZ*.9f;mist.Lavish=true;
        });
    }

    // ── Naga Siren · Siren Song · singing whelk ──────────────────────────────
    // A spiral whelk on a coral stand lifts out of a pool, tips its mouth to
    // the party and sings three rings of sound that widen as they cross them.
    float F17SirenSong(Casting c)
    {
        Color shell=Rgb(.85f,.6f,.48f),lip=Rgb(.9f,.36f,.5f),coral=Rgb(.2f,.62f,.6f),note=Rgb(.95f,.8f,.3f);
        return SpParty(c,1,1.1f,2.4f,true,(s,R,hit)=>{
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                R(s.Limb($"Coral {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),0),new(.12f*MathF.Cos(a),.12f*MathF.Sin(a),.85f),.2f,coral,Surface.Ivory)).StartAt=.04f*i;
                R(s.Ovoid($"Coral knob {i}",new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.5f),SZ,.22f,.3f,coral,Surface.Ivory)).Lavish=true;
            }
            var tip=R(s.Hub("Tip",new(0,0,1)));
            tip.Hinge=SY;tip.Turn.AddRange([(0,0),(.3f,0),(.5f,-18),(hit-.4f,-18),(hit,-30),(hit+.3f,-18)]);
            Piece T(Piece p)=>On(p,tip);
            // The whorls shrink toward the spire behind the mouth.
            for(int i=0;i<5;i++){
                float u=i/4f;
                T(s.Ovoid($"Whorl {i}",new(.35f-.95f*u,0,1.45f+.35f*u),SX,1.25f-.9f*u,.7f-.32f*u,i%2==0?shell:shell*.82f,Surface.Ivory)).StartAt=.03f*i;
            }
            T(s.Add("Lip",Shape.Torus,new(.75f,0,1.42f),.5f,.5f,lip,Surface.Ivory,new(0,90,0))).Thickness=.3f;
            T(s.Light("Throat",new(.8f,0,1.42f),.9f,lip,Surface.Corona,.6f));
            for(int i=0;i<3;i++){
                float at=hit-.44f+.22f*i;
                var ring=s.Add($"Song {i}",Shape.Torus,new(.9f,0,1.6f),.5f,.5f,i==2?c.Light:lip,Surface.Plain,new(0,90,0),.65f);
                ring.Thickness=.05f;ring.Segments=28;Brief(ring,at,.5f,.5f);ring.GrowTo=4.5f;ring.Travel=SX*2.6f;ring.Lavish=i==1;
                var mote=s.Add($"Note {i}",Shape.Cone,new(1,.3f*(i-1),1.7f+.2f*i),.2f,.3f,note,Surface.Ivory,new(180,0,0));
                Brief(mote,at+.05f,.5f,.6f);mote.Travel=new(1.8f,.4f*(i-1),.5f);
            }
        },crown:1.5f);
    }

    // ── Grove Hippogryph · Skyward Cry · hippogryph head ─────────────────────
    // A feathered head on a long neck rises, throws itself back and screams
    // at the sky with its beak wide. Rays of light fall from above on each ally.
    float F62SkywardCry(Casting c)
    {
        Color plume=Rgb(.6f,.3f,.2f),crest=Rgb(.5f,.36f,.72f),beak=Rgb(.88f,.66f,.2f),down=Rgb(.58f,.56f,.5f);
        return SpParty(c,1,1.1f,2.2f,false,(s,R,hit)=>{
            R(s.Limb("Neck",default,new(.1f,0,1.3f),.7f,plume,Surface.Carving));
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                R(s.Limb($"Ruff {i}",new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.9f),new(.62f*MathF.Cos(a),.62f*MathF.Sin(a),.45f),.3f,down,Surface.Carving,kind:Shape.Cone)).StartAt=.03f*i;
            }
            var head=R(s.Hub("Head",new(.1f,0,1.3f)));
            head.Hinge=SY;head.Turn.AddRange([(0,0),(.3f,10),(hit-.3f,14),(hit-.04f,-62),(hit+.3f,-50)]);
            Piece H(Piece p)=>On(p,head);
            H(s.Ovoid("Skull",new(.25f,0,1.7f),SX,.95f,1.1f,plume,Surface.Carving));
            H(s.Limb("Upper beak",new(.7f,0,1.75f),new(1.5f,0,1.55f),.42f,beak,Surface.Ivory,kind:Shape.Cone));
            var jaw=H(s.Hub("Jaw",new(.7f,0,1.6f)));
            jaw.Hinge=SY;jaw.Turn.AddRange([(0,0),(hit-.2f,0),(hit-.04f,34),(hit+.3f,26)]);
            On(s.Limb("Lower beak",new(.7f,0,1.58f),new(1.35f,0,1.45f),.3f,beak*.85f,Surface.Ivory,kind:Shape.Cone),jaw);
            for(int k=-1;k<=1;k+=2)H(s.Ovoid($"Eye {k}",new(.55f,k*.36f,1.85f),SX,.18f,.18f,beak,Surface.Bronze));
            for(int i=0;i<4;i++)
                H(s.Limb($"Crest {i}",new(-.1f-.1f*i,0,2.05f),new(-.5f-.22f*i,0,2.6f-.12f*i),.26f,crest,Surface.Carving,kind:Shape.Cone)).StartAt=.04f*i;
            Brief(s.Streak("Cry",new(.2f,0,2),new(-.8f,0,4.4f),.9f,c.Light,.7f),hit-.05f,.45f,.5f);
            Brief(s.Light("Cry flash",new(-.2f,0,3),2.6f,c.Light,Surface.Starburst,.7f),hit-.03f,.3f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Ray {m}",foot+new Vector3(-.5f,0,4.2f),foot+SZ*.3f,.6f,c.Light,.7f),hit+.02f,.45f,.5f);
            var quill=f.Limb($"Quill {m}",foot+new Vector3(-.2f,.2f,2.6f),foot+new Vector3(-.05f,.2f,2.1f),.2f,crest,Surface.Carving,kind:Shape.Cone);
            Brief(quill,hit+.04f,.6f);quill.Travel=-SZ*1.5f;quill.SwingDegrees=120;quill.Lavish=true;
        },crown:2);
    }
}
