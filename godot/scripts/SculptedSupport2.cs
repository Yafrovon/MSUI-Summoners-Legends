using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The support package's party signatures: four Stand Fast, four Soul Ward, eight War Song and two Sanctum casts.
// Each stands on a skeleton from SculptedSupport0.cs.
public partial class Valley
{
    static Sculptor[] Support2Table()=>[
        new("kind:53:2:StandFast","amber spear ring",(v,c)=>v.F53AmberPhalanx(c),0),
        new("kind:90:2:StandFast","scallop shield wall",(v,c)=>v.F90TidalPhalanx(c),0),
        new("kind:99:2:StandFast","planted glaive",(v,c)=>v.F99NullField(c),0),
        new("kind:49:2:StandFast","skep with an eye",(v,c)=>v.F49HiveMind(c),0),
        new("kind:76:2:SoulWard","cradled egg",(v,c)=>v.F76BroodOath(c),0),
        new("kind:31:2:SoulWard","bear totem",(v,c)=>v.F31AncestorTotem(c),0),
        new("kind:81:2:SoulWard","split trunk",(v,c)=>v.F81HeartwoodSeed(c),0),
        new("kind:69:2:SoulWard","grave lantern",(v,c)=>v.F69UnfinishedBusiness(c),0),
        new("kind:55:2:WarSong","twin hide drums",(v,c)=>v.F55ThunderDrums(c),0),
        new("kind:33:2:WarSong","ape on a bough",(v,c)=>v.F33KingOfTheCanopy(c),0),
        new("kind:65:2:WarSong","rose standard",(v,c)=>v.F65RoseBanner(c),0),
        new("kind:28:2:WarSong","spiral war horn",(v,c)=>v.F28WarHorn(c),0),
        new("kind:97:2:WarSong","horn on crossed arrows",(v,c)=>v.F97RangersCall(c),0),
        new("kind:87:2:WarSong","three howling heads",(v,c)=>v.F87MadChorus(c),0),
        new("kind:95:2:WarSong","squeezebox",(v,c)=>v.F95SeaShanty(c),0),
        new("kind:9:2:WarSong","warlord's standard",(v,c)=>v.F9WarlordsBanner(c),0),
        new("kind:47:2:Sanctum","stone circle",(v,c)=>v.F47SacredGrove(c),0),
        new("kind:96:2:Sanctum","sun disc",(v,c)=>v.F96HallowedGround(c),0)];

    // What a war song leaves on each ally: a chevron of the song's colour climbing its chest, and Threat on the singer.
    void SpRouse(Sculpt f,Casting c,int m,Vector3 foot,float hit,Color tint)
    {
        for(int i=0;i<2;i++){
            var chevron=f.Limb($"Rouse {m}/{i}",foot+SZ*(.9f+.5f*i),foot+SZ*(1.3f+.5f*i),.6f-.15f*i,tint,Surface.Plasma,.8f,Shape.Cone);
            Brief(chevron,hit+.05f+.08f*i,.55f,.5f);chevron.Travel=SZ*.7f;chevron.Lavish=i==1;
        }
        SpThreat(f,c,m,foot,hit);
    }
    // Rings of sound thrown from a point of a subject toward the party, one for each beat.
    static void SpPeals(Sculpt s,Casting c,Vector3 at,float[] beats,float grow=4.5f)
    {
        for(int i=0;i<beats.Length;i++){
            var peal=s.Add($"Peal {i}",Shape.Torus,at,.6f,.6f,i==beats.Length-1?c.Light:c.Main,Surface.Plain,new(0,90,0),.6f);
            peal.Thickness=.05f;peal.Segments=28;Brief(peal,beats[i],.5f,.5f);peal.GrowTo=grow;peal.Travel=SX*2.4f;peal.Lavish=i%2==1;
        }
    }

    // ── Winged Battleguard · Amber Phalanx · amber spear ring ────────────────
    // Eight amber spears rise in a ring around the whole party and lean in
    // until their heads lock over a burning core.
    float F53AmberPhalanx(Casting c)
    {
        Color amber=Rgb(.92f,.58f,.14f),shaft=Rgb(.36f,.22f,.3f),core=Rgb(1,.8f,.35f),band=Rgb(.2f,.5f,.55f);
        float r=c.Spread+.35f;
        return SpParty(c,1.3f,1,2*r+.6f,false,(s,R,hit)=>{
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.2f;
                Vector3 foot=new(r*MathF.Cos(a),r*MathF.Sin(a),0),inward=new(-MathF.Cos(a),-MathF.Sin(a),0),across=new(-MathF.Sin(a),MathF.Cos(a),0);
                var lean=R(s.Hub($"Lean {i}",foot));
                lean.StartAt=.05f*i;lean.Hinge=across;lean.Turn.AddRange([(0,-4),(.3f,-4),(hit-.25f-.05f*i,-8),(hit-.05f*i,-30),(hit+.35f,-27)]);
                Piece L(Piece p)=>On(p,lean);
                L(s.Limb($"Shaft {i}",foot,foot+SZ*2.7f,.14f,shaft,Surface.Plank));
                L(s.Limb($"Head {i}",foot+SZ*2.65f,foot+SZ*3.5f,.34f,i%2==0?amber:amber*.85f,Surface.Mint,kind:Shape.Cone));
                L(s.Add($"Collar {i}",Shape.Torus,foot+SZ*2.6f,.14f,.14f,band,Surface.Bronze)).Thickness=.4f;
                L(s.Ovoid($"Butt {i}",foot+SZ*.1f,SZ,.24f,.3f,band,Surface.Bronze)).Lavish=i%2==1;
            }
            var heart=s.Ovoid("Core",new(0,0,3),SZ,.9f,.9f,core,Surface.Plasma,.85f);
            Sprout(heart,hit-.3f,.3f);
            heart.Sizes.AddRange([(0,1),(.3f,1),(.36f,1.5f),(.6f,1.1f)]);
            Brief(s.Light("Lock",new(0,0,3),5,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.9f),hit-.02f,.35f,.3f);
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.2f;
                Brief(s.Streak($"Bar {i}",new(0,0,3),new(r*.72f*MathF.Cos(a),r*.72f*MathF.Sin(a),2.75f),.3f,core,.7f),hit,.6f,.5f).Lavish=i%2==0;
            }
        },(f,m,foot,hit,from)=>{
            var guard=f.Limb($"Spearhead {m}",foot+SpAhead(c)*.6f+SZ*.2f,foot+SpAhead(c)*.6f+SZ*1.5f,.4f,amber,Surface.Mint,kind:Shape.Cone);
            Brief(Sprout(guard,hit+.03f,.2f),hit+.03f,.75f,.2f).Lavish=true;
        },centred:true,crown:3);
    }

    // ── Reef Myrmidon · Tidal Phalanx · scallop shield wall ──────────────────
    // Five ribbed scallop shields rise in a row before the party and a wall
    // of water climbs up behind them and stands.
    float F90TidalPhalanx(Casting c)
    {
        Color shell=Rgb(.85f,.4f,.38f),rib=Rgb(.6f,.56f,.48f),sea=Rgb(.12f,.55f,.62f),foam=Rgb(.6f,.62f,.62f);
        return SpParty(c,1.3f,1.1f,3.2f,true,(s,R,hit)=>{
            // The subject faces the party: the shields look at the enemy behind it and the wave stands on the party's side.
            for(int i=0;i<5;i++){
                float y=(i-2)*.8f;
                var plate=R(s.Hub($"Shield {i}",new(-.4f,y,0)));
                plate.StartAt=.05f*Math.Abs(i-2);
                plate.Sizes.AddRange([(0,1),(hit-.03f,1),(hit+.04f,1.12f),(hit+.3f,1)]);
                Piece P(Piece p)=>On(p,plate);
                P(s.Ovoid($"Scallop {i}",new(-.4f,y,1),SX,1.25f,.3f,i%2==0?shell:shell*.84f,Surface.Mint));
                for(int k=-2;k<=2;k++)P(s.Limb($"Rib {i}/{k}",new(-.56f,y,.35f),new(-.56f,y+k*.24f,1.55f-.07f*k*k),.07f,rib,Surface.Ivory)).Lavish=k%2!=0;
                P(s.Ovoid($"Hinge {i}",new(-.45f,y,.32f),SY,.3f,.5f,rib,Surface.Ivory));
            }
            // The wave is a sheet of water behind the shields, on the enemy's side, that climbs and curls at the hit.
            var curl=R(s.Hub("Wave",new(-1.1f,0,0)));
            curl.Hinge=SY;curl.Turn.AddRange([(0,0),(.5f,0),(hit-.2f,4),(hit,16),(hit+.4f,10)]);
            for(int j=0;j<5;j++){
                float z=.4f+.6f*j;
                On(Sprout(s.Ovoid($"Swell {j}",new(-1.1f,0,z),SY,.5f,4.6f-.35f*j,j%2==0?sea:sea*.82f,Surface.Plasma,.55f),.3f+.07f*j,.25f),curl);
            }
            for(int k=-3;k<=3;k++)On(Sprout(s.Ovoid($"Foam {k}",new(-1.2f,k*.6f,3.2f),SY,.4f,.7f,foam,Surface.Ivory),.62f,.2f),curl).Lavish=k%2==0;
            Brief(s.Light("Stand",new(-.2f,0,1.6f),5,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.8f),hit-.02f,.35f,.3f);
            Brief(s.Floor("Surge",new(0,0,.12f),5.5f,c.Light,Surface.Accretion,.7f),hit,.6f,.4f);
        },(f,m,foot,hit,from)=>{
            var pane=f.Ovoid($"Shell {m}",foot+SpAhead(c)*.65f+SZ*1.05f,SpAhead(c),.8f,.22f,shell,Surface.Mint);
            Brief(Sprout(pane,hit+.03f,.2f),hit+.03f,.8f,.2f).Lavish=true;
        },crown:2.2f);
    }

    // ── Spellbreaker · Null Field · planted glaive ───────────────────────────
    // A glaive drops point first into the floor before the party. A dome of
    // pale light spreads from it over all of them and holds.
    float F99NullField(Casting c)
    {
        Color steel=Rgb(.58f,.6f,.66f),gold=Rgb(.86f,.66f,.25f),haft=Rgb(.3f,.2f,.34f),ribbon=Rgb(.8f,.2f,.25f),field=Rgb(.75f,.8f,1);
        float r=c.Spread+.6f;
        return SpParty(c,1.3f,1.1f,2.4f,false,(s,R,hit)=>{
            var drop=s.Hub("Glaive",default);
            drop.Path.AddRange([new(0,0,5.5f),new(0,0,5.5f),default]);drop.PathAt.AddRange([0,hit-.42f,hit-.3f]);
            Piece G(Piece p)=>SpUntil(On(p,drop),hit+.8f,.15f);
            G(s.Limb("Haft",new(0,0,.2f),new(0,0,2.6f),.14f,haft,Surface.Plank));
            G(s.Limb("Point",new(0,0,.35f),new(0,0,-.5f),.3f,steel,Surface.Ivory,kind:Shape.Cone));
            G(s.Limb("Blade",new(0,0,2.5f),new(.2f,0,3.9f),.5f,steel,Surface.Ivory,kind:Shape.FacetedBlade));
            G(s.Ovoid("Guard",new(0,0,2.5f),SY,.3f,.8f,gold,Surface.Bronze));
            for(int i=0;i<3;i++)G(s.Add($"Binding {i}",Shape.Torus,new(0,0,1+.4f*i),.1f,.1f,gold,Surface.Bronze)).Thickness=.3f;
            var tail=G(s.Limb("Ribbon",new(0,0,2.4f),new(-.9f,.2f,2),.3f,ribbon,Surface.Folio,kind:Shape.Cone));
            tail.SwingDegrees=30;
            Brief(s.Light("Strike",new(0,0,.3f),3.4f,Colors.White.Lerp(c.Light,.3f),Surface.Starburst,.9f),hit-.31f,.3f,.3f);
            Brief(s.Floor("Planted",new(0,0,.1f),3,c.Light,Surface.Wave,.85f),hit-.3f,.5f,.3f);
        },(f,m,foot,hit,from)=>{
            if(m==c.Marks[0]){
                // One dome for the whole party, about its centre.
                var dome=f.Ovoid("Dome",SZ*.2f,SZ,2*r,1.5f*r,field,Surface.Plain,.2f);
                dome.Segments=28;Brief(Sprout(dome,hit-.25f,.3f,.1f),hit-.25f,1.15f,.1f);
                for(int i=0;i<3;i++){
                    var hoop=f.Add($"Hoop {i}",Shape.Torus,SZ*(.15f+.75f*r*MathF.Sin(i*.5f)),r*MathF.Cos(i*.5f),r*MathF.Cos(i*.5f),i==0?c.Light:field,Surface.Plain,default,.6f);
                    hoop.Thickness=.03f;hoop.Segments=36;Brief(Sprout(hoop,hit-.2f+.06f*i,.3f,.1f),hit-.2f+.06f*i,1.05f,.1f).Lavish=i==1;
                }
                Brief(f.Floor("Field floor",SZ*.1f,2*r,field,Surface.Sundial,.5f),hit-.1f,1,.4f);
            }
            Brief(f.Light($"Held {m}",foot+SZ*1.2f,1.4f,field,Surface.Corona,.6f),hit+.03f,.7f,.5f).Lavish=true;
        },crown:2.4f);
    }

    // ── Hive Sentinel · Hive Mind · skep with an eye ─────────────────────────
    // A straw-gold hive of stacked rings rises and one great eye opens in its
    // side. Where it looks, a six-sided cell closes round each ally.
    float F49HiveMind(Casting c)
    {
        Color straw=Rgb(.86f,.6f,.2f),comb=Rgb(.6f,.36f,.12f),iris=Rgb(.95f,.3f,.1f),lid=Rgb(.42f,.2f,.18f);
        return SpParty(c,1.3f,1.15f,2.6f,false,(s,R,hit)=>{
            for(int i=0;i<6;i++){
                float rad=1.05f-.02f*i-.03f*i*i;
                var coil=R(s.Add($"Coil {i}",Shape.Torus,new(0,0,.3f+.42f*i),rad,rad,i%2==0?straw:straw*.85f,Surface.Carving));
                coil.Thickness=.36f;coil.Segments=20;coil.StartAt=.04f*i;
            }
            R(s.Ovoid("Cap",new(0,0,2.75f),SZ,.5f,.5f,comb,Surface.Carving));
            R(s.Ovoid("Door",new(.9f,0,.4f),SX,.5f,.3f,lid*.6f,Surface.Runestone));
            R(s.Ovoid("Socket",new(.82f,0,1.55f),SX,1.05f,.4f,lid,Surface.Runestone));
            var eye=R(s.Light("Eye",new(1.05f,0,1.55f),.95f,iris,Surface.Iris,.95f));
            eye.Sizes.AddRange([(0,.1f),(hit-.35f,.1f),(hit-.15f,1),(hit,1.35f),(hit+.4f,1.1f)]);
            for(int k=-1;k<=1;k+=2){
                var blink=R(s.Hub($"Lid {k}",new(.8f,0,1.55f)));
                blink.Hinge=SY;blink.Turn.AddRange([(0,0),(hit-.35f,0),(hit-.15f,-k*50),(hit+.4f,-k*46)]);
                On(s.Ovoid($"Lid shell {k}",new(1,0,1.55f+k*.12f),SX,1,.34f,lid,Surface.Runestone),blink);
            }
            for(int i=0;i<4;i++){
                var bee=s.Ovoid($"Bee {i}",new(.9f,0,.45f),SX,.14f,.26f,straw,Surface.Bronze);
                Arc(bee,new(.9f,0,.45f),new(2.4f,1.3f*(i-1.5f),1.6f),.9f,6);Brief(bee,hit-.2f+.05f*i,.5f);bee.Lavish=i%2==0;
            }
            Brief(s.Light("Gaze",new(1.1f,0,1.55f),3.4f,iris.Lerp(c.Light,.5f),Surface.Starburst,.85f),hit-.02f,.35f,.3f);
        },(f,m,foot,hit,from)=>{
            // Six short bars around the ally, as one cell of comb.
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6,b=(i+1)*MathF.Tau/6;
                Brief(f.Limb($"Cell {m}/{i}",foot+new Vector3(.85f*MathF.Cos(a),.85f*MathF.Sin(a),.2f),foot+new Vector3(.85f*MathF.Cos(b),.85f*MathF.Sin(b),.2f),.12f,straw,Surface.Bronze),hit+.03f+.02f*i,.8f,.3f).Lavish=i%2==1;
            }
            Brief(f.Floor($"Comb {m}",foot+SZ*.1f,1.7f,straw,Surface.Stud,.6f),hit+.05f,.8f,.5f);
        },crown:1.6f);
    }

    // ── Scale Warden · Brood Oath · cradled egg ──────────────────────────────
    // Two clawed hands rise beside the ally cradling a dragon egg. They lift
    // it, the fire inside flares and its light settles on the ally.
    float F76BroodOath(Casting c)
    {
        Color hide=Rgb(.36f,.3f,.46f),claw=Rgb(.6f,.56f,.44f),egg=Rgb(.72f,.22f,.12f),fleck=Rgb(.95f,.7f,.2f),fire=Rgb(1,.6f,.15f);
        return SpWard(c,1.3f,1.1f,2.2f,false,(s,R,hit)=>{
            var lift=R(s.Hub("Lift",default));
            lift.Path.AddRange([default,default,new(0,0,.9f),new(0,0,.7f)]);lift.PathAt.AddRange([0,hit-.35f,hit,hit+.4f]);
            Piece L(Piece p)=>On(p,lift);
            for(int k=-1;k<=1;k+=2){
                L(s.Limb($"Wrist {k}",new(0,k*1.1f,0),new(0,k*.75f,.9f),.42f,hide,Surface.Runestone));
                L(s.Ovoid($"Palm {k}",new(0,k*.6f,1.1f),SX,.9f,.4f,hide,Surface.Runestone));
                for(int i=-1;i<=1;i++){
                    L(s.Limb($"Finger {k}/{i}",new(i*.3f,k*.55f,1.2f),new(i*.34f,k*.3f,1.95f),.2f,hide,Surface.Runestone)).StartAt=.04f*(i+1);
                    L(s.Limb($"Talon {k}/{i}",new(i*.34f,k*.3f,1.9f),new(i*.3f,k*.1f,2.3f),.18f,claw,Surface.Ivory,kind:Shape.Cone)).Lavish=i==0;
                }
            }
            var shell=L(s.Ovoid("Egg",new(0,0,1.65f),SZ,.95f,1.35f,egg,Surface.Mint));
            shell.Sizes.AddRange([(0,1),(hit-.1f,1),(hit,1.12f),(hit+.3f,1)]);
            for(int i=0;i<5;i++)L(s.Ovoid($"Fleck {i}",new(.44f*MathF.Cos(i*1.3f),.44f*MathF.Sin(i*1.3f),1.4f+.14f*i),SZ,.16f,.2f,fleck,Surface.Bronze)).Lavish=i%2==1;
            var ember=L(s.Light("Ember",new(0,0,1.65f),1.4f,fire,Surface.Flame,.85f));
            ember.Sizes.AddRange([(0,.6f),(hit-.3f,.7f),(hit,2),(hit+.4f,1.3f)]);
            Brief(s.Light("Oath",new(0,0,2.5f),3.6f,fire.Lerp(c.Light,.4f),Surface.Starburst,.85f),hit-.02f,.35f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Passed {m}",from+SZ*1.2f,foot+SZ*1.2f,.5f,fire,.75f),hit,.35f,.5f);
            var kept=f.Light($"Kept flame {m}",foot+SZ*2.5f,.9f,fire,Surface.Flame,.9f);
            Brief(kept,hit+.15f,.8f,.3f);
        },ahead:1.2f);
    }

    // ── Timbermaw · Ancestor Totem · bear totem ──────────────────────────────
    // A carved bear pole rises beside the ally with its paws round a hollow.
    // A spirit flame lights in the hollow and a small one stays over the ally.
    float F31AncestorTotem(Casting c)
    {
        Color bark=Rgb(.44f,.28f,.16f),paint=Rgb(.82f,.6f,.2f),teal=Rgb(.2f,.6f,.62f),flame=Rgb(.35f,.85f,.95f);
        return SpWard(c,1.3f,1.1f,2,false,(s,R,hit)=>{
            R(s.Limb("Pole",default,new(0,0,2.5f),.95f,bark,Surface.Bark));
            for(int i=0;i<3;i++)R(s.Add($"Band {i}",Shape.Torus,new(0,0,.3f+.95f*i),.5f,.5f,i==1?teal:paint,Surface.Carving)).Thickness=.16f;
            R(s.Ovoid("Head",new(0,0,2.85f),SX,1.15f,1.05f,bark,Surface.Bark));
            R(s.Ovoid("Muzzle",new(-.52f,0,2.7f),SX,.5f,.5f,paint,Surface.Carving));
            R(s.Ovoid("Nose",new(-.78f,0,2.78f),SX,.2f,.16f,Rgb(.1f,.08f,.08f),Surface.Runestone));
            for(int k=-1;k<=1;k+=2){
                R(s.Ovoid($"Ear {k}",new(0,k*.45f,3.35f),SX,.36f,.2f,bark,Surface.Bark));
                R(s.Ovoid($"Eye {k}",new(-.5f,k*.28f,3),SX,.14f,.1f,teal,Surface.Bronze));
                // The paws meet under the hollow, which looks back toward the ally at -x.
                R(s.Limb($"Arm {k}",new(-.2f,k*.5f,1.9f),new(-.55f,k*.3f,1.25f),.3f,bark*.85f,Surface.Bark));
                R(s.Ovoid($"Paw {k}",new(-.6f,k*.26f,1.15f),SX,.4f,.3f,paint,Surface.Carving));
            }
            R(s.Ovoid("Hollow",new(-.42f,0,1.55f),SX,.62f,.2f,Rgb(.06f,.05f,.05f),Surface.Runestone));
            var spirit=R(s.Light("Spirit",new(-.6f,0,1.6f),1.1f,flame,Surface.Flame,.9f));
            spirit.Sizes.AddRange([(0,.05f),(hit-.4f,.05f),(hit-.15f,1),(hit,1.9f),(hit+.4f,1.3f)]);
            Brief(s.Light("Wake",new(-.6f,0,1.6f),3.4f,flame.Lerp(c.Light,.4f),Surface.Starburst,.85f),hit-.02f,.35f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Sent {m}",from,foot+SZ*1.4f,.5f,flame,.75f),hit,.35f,.5f);
            Brief(f.Light($"Watcher {m}",foot+SZ*2.5f,.9f,flame,Surface.Flame,.9f),hit+.15f,.8f,.3f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3;
                Brief(f.Light($"Print {m}/{i}",foot+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.12f),.6f,teal,Surface.Pawprint,.8f),hit+.1f+.06f*i,.7f,.5f).Lavish=i>0;
            }
        },ahead:1.3f);
    }

    // ── Ancient Protector · Heartwood Seed · split trunk ─────────────────────
    // A rooted trunk rises beside the ally and splits down its middle. In the
    // cleft hangs a golden seed, whose light crosses to the ally and stays.
    float F81HeartwoodSeed(Casting c)
    {
        Color bark=Rgb(.4f,.27f,.16f),heart=Rgb(.74f,.5f,.25f),seed=Rgb(1,.8f,.3f),leaf=Rgb(.3f,.62f,.26f);
        return SpWard(c,1.3f,1.1f,2.4f,false,(s,R,hit)=>{
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f;
                R(s.Limb($"Root {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.5f),new(1.4f*MathF.Cos(a),1.4f*MathF.Sin(a),0),.34f,bark,Surface.Bark,kind:Shape.Cone)).StartAt=.03f*i;
            }
            for(int k=-1;k<=1;k+=2){
                var half=R(s.Hub($"Half {k}",new(0,0,.3f)));
                half.Hinge=SX;half.Turn.AddRange([(0,0),(hit-.45f,0),(hit-.2f,-k*20),(hit,-k*26),(hit+.4f,-k*23)]);
                Piece H(Piece p)=>On(p,half);
                H(s.Limb($"Trunk {k}",new(0,k*.3f,0),new(0,k*.3f,2.6f),.7f,bark,Surface.Bark));
                H(s.Limb($"Heartwood {k}",new(0,k*.06f,.3f),new(0,k*.06f,2.5f),.34f,heart,Surface.Plank));
                H(s.Limb($"Snag {k}",new(0,k*.3f,2.5f),new(0,k*.55f,3.3f),.5f,bark*.85f,Surface.Bark,kind:Shape.Cone));
                for(int i=0;i<2;i++)H(s.Ovoid($"Leaves {k}/{i}",new(.2f*i,k*(.75f+.2f*i),2.4f+.4f*i),SZ,.6f,.4f,leaf,Surface.Carving)).Lavish=i==1;
            }
            var kernel=R(s.Ovoid("Seed",new(0,0,1.6f),SZ,.5f,.7f,seed,Surface.Plasma,.9f));
            kernel.Sizes.AddRange([(0,.05f),(hit-.4f,.05f),(hit-.2f,1),(hit,1.5f),(hit+.4f,1.15f)]);
            var halo=R(s.Light("Seed glow",new(0,0,1.6f),2.4f,seed,Surface.Corona,.55f));
            halo.Sizes.AddRange([(0,.05f),(hit-.4f,.05f),(hit,1.4f)]);
            Brief(s.Light("Cleft",new(0,0,1.6f),3.6f,seed.Lerp(c.Light,.4f),Surface.Starburst,.85f),hit-.02f,.35f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Gift {m}",from+SZ*.4f,foot+SZ*1.3f,.5f,seed,.75f),hit,.35f,.5f);
            Brief(f.Ovoid($"Kept seed {m}",foot+SZ*2.5f,SZ,.3f,.42f,seed,Surface.Plasma,.9f),hit+.15f,.8f,.3f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                var shoot=f.Limb($"Rootlet {m}/{i}",foot+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.05f),foot+new Vector3(.95f*MathF.Cos(a),.95f*MathF.Sin(a),.1f),.16f,bark,Surface.Bark,kind:Shape.Cone);
                Brief(Sprout(shoot,hit+.1f,.2f),hit+.1f,.75f,.2f).Lavish=i>0;
            }
        },ahead:1.3f);
    }

    // ── Restless Spirit · Unfinished Business · grave lantern ────────────────
    // A headstone rises beside the ally. A ghostly hand reaches down out of
    // the air and hangs a lit lantern over it, and the flame brightens.
    float F69UnfinishedBusiness(Casting c)
    {
        Color stone=Rgb(.42f,.44f,.48f),moss=Rgb(.3f,.42f,.22f),ghost=Rgb(.4f,.85f,.8f),iron=Rgb(.2f,.2f,.23f),flame=Rgb(1,.72f,.25f);
        return SpWard(c,1.3f,1.1f,2,false,(s,R,hit)=>{
            R(s.Limb("Plinth",new(0,-.6f,.15f),new(0,.6f,.15f),.5f,stone*.85f,Surface.Masonry));
            R(s.Ovoid("Headstone",new(0,0,1),SX,1.25f,.3f,stone,Surface.Masonry));
            R(s.Limb("Slab",new(0,0,.3f),new(0,0,1),.45f,stone,Surface.Masonry,kind:Shape.BevelBlock));
            for(int i=0;i<3;i++)R(s.Ovoid($"Moss {i}",new(.1f,-.4f+.4f*i,.35f),SZ,.36f,.2f,moss,Surface.Carving)).Lavish=i==1;
            var reach=s.Hub("Reach",new(0,0,5));
            reach.Path.AddRange([new(0,0,5),new(0,0,5),new(0,0,2.9f),new(0,0,3.1f),new(0,0,5.5f)]);
            reach.PathAt.AddRange([0,.3f,hit-.3f,hit+.5f,hit+.9f]);
            Piece Rh(Piece p)=>On(p,reach);
            Rh(s.Limb("Forearm",new(0,0,6.3f),new(0,0,5.3f),.3f,ghost,Surface.Plasma,.6f));
            Rh(s.Ovoid("Hand",new(0,0,5.15f),SZ,.5f,.5f,ghost,Surface.Plasma,.7f));
            for(int i=-1;i<=1;i++)Rh(s.Limb($"Finger {i}",new(.12f,i*.14f,5.05f),new(.2f,i*.16f,4.7f),.12f,ghost,Surface.Plasma,.7f,Shape.Cone)).Lavish=i!=0;
            Rh(s.Add("Bail",Shape.Torus,new(0,0,4.8f),.2f,.2f,iron,Surface.Bronze,new(0,90,0))).Thickness=.16f;
            Rh(s.Limb("Hood",new(0,0,4.35f),new(0,0,4.65f),.6f,iron,Surface.Bronze,kind:Shape.Cone));
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.78f;
                Rh(s.Limb($"Bar {i}",new(.24f*MathF.Cos(a),.24f*MathF.Sin(a),3.75f),new(.24f*MathF.Cos(a),.24f*MathF.Sin(a),4.35f),.05f,iron,Surface.Bronze)).Lavish=i%2==1;
            }
            Rh(s.Ovoid("Base",new(0,0,3.72f),SZ,.6f,.14f,iron,Surface.Bronze));
            var wick=Rh(s.Light("Wick",new(0,0,4.05f),.8f,flame,Surface.Flame,.95f));
            wick.Sizes.AddRange([(0,.7f),(hit-.15f,.8f),(hit,2.2f),(hit+.4f,1.4f)]);
            Brief(s.Light("Lit",new(0,0,2),3.6f,flame.Lerp(c.Light,.4f),Surface.Starburst,.85f),hit-.02f,.35f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Lantern light {m}",from+SZ*.8f,foot+SZ*1.3f,.5f,flame,.75f),hit,.35f,.5f);
            Brief(f.Light($"Kept light {m}",foot+SZ*2.5f,.9f,flame,Surface.Flame,.9f),hit+.15f,.8f,.3f);
            Brief(f.Floor($"Grave mist {m}",foot+SZ*.1f,2.2f,ghost,Surface.Smoke,.5f),hit+.05f,.8f,.5f).Lavish=true;
        },ahead:1.3f);
    }

    // ── Plains Kodo · Thunder Drums · twin hide drums ────────────────────────
    // Two great hide drums rise side by side with a bone mallet over each.
    // The mallets fall in turn, four beats, and every beat rolls over the party.
    float F55ThunderDrums(Casting c)
    {
        Color wood=Rgb(.46f,.28f,.16f),hide=Rgb(.62f,.55f,.4f),lace=Rgb(.72f,.16f,.12f),bone=Rgb(.6f,.57f,.48f);
        return SpParty(c,1.3f,1.15f,3,false,(s,R,hit)=>{
            float[] beats=[hit-.48f,hit-.32f,hit-.16f,hit];
            for(int k=-1;k<=1;k+=2){
                float y=k*.85f;
                R(s.Limb($"Shell {k}",new(0,y,0),new(0,y,1.25f),1.5f,wood,Surface.Plank));
                var skin=R(s.Ovoid($"Head {k}",new(0,y,1.27f),SZ,1.5f,.16f,hide,Surface.Ivory));
                for(int n=0;n<4;n++)if((n%2==0)==(k<0))skin.Sizes.AddRange([(beats[n]-.01f,1),(beats[n]+.03f,1.1f),(beats[n]+.12f,1)]);
                for(int i=0;i<2;i++)R(s.Add($"Hoop {k}/{i}",Shape.Torus,new(0,y,.15f+1.05f*i),.78f,.78f,lace,Surface.Folio)).Thickness=.1f;
                for(int i=0;i<6;i++){
                    float a=i*MathF.Tau/6;
                    R(s.Limb($"Lacing {k}/{i}",new(.76f*MathF.Cos(a),y+.76f*MathF.Sin(a),.2f),new(.76f*MathF.Cos(a+.5f),y+.76f*MathF.Sin(a+.5f),1.2f),.05f,lace,Surface.Folio)).Lavish=i%2==1;
                }
                var swing=R(s.Hub($"Mallet {k}",new(-1.1f,y,2.2f)));
                swing.Hinge=SY;
                swing.Turn.Add((0,-30));
                for(int n=0;n<4;n++)if((n%2==0)==(k<0)){swing.Turn.Add((beats[n]-.1f,-38));swing.Turn.Add((beats[n],22));swing.Turn.Add((beats[n]+.07f,-10));}
                On(s.Limb($"Thigh bone {k}",new(-1.1f,y,2.2f),new(.1f,y,2),.14f,bone,Surface.Ivory),swing);
                On(s.Ovoid($"Knuckle {k}",new(.2f,y,1.98f),SY,.36f,.44f,bone,Surface.Ivory),swing);
                On(s.Ovoid($"Butt {k}",new(-1.15f,y,2.2f),SY,.22f,.3f,bone,Surface.Ivory),swing);
            }
            SpPeals(s,c,new(.4f,0,1.6f),beats);
            for(int n=0;n<4;n++)Brief(s.Floor($"Thunder {n}",new(0,0,.1f),4+n,n==3?c.Light:c.Main,Surface.Wave,.75f),beats[n],.4f,.4f).Lavish=n%2==0;
        },(f,m,foot,hit,from)=>SpRouse(f,c,m,foot,hit,lace),crown:1.6f);
    }

    // ── Jungle Silverback · King of the Canopy · ape on a bough ──────────────
    // A thick bough rises on two trunks with a silver-backed ape sat on it.
    // The ape rears, throws one fist at the sky and the troop answers.
    float F33KingOfTheCanopy(Casting c)
    {
        Color bark=Rgb(.4f,.28f,.16f),fur=Rgb(.2f,.2f,.25f),silver=Rgb(.56f,.58f,.6f),skin=Rgb(.36f,.26f,.26f),leaf=Rgb(.26f,.6f,.25f);
        return SpParty(c,1.3f,1.15f,3,false,(s,R,hit)=>{
            for(int k=-1;k<=1;k+=2){
                R(s.Limb($"Trunk {k}",new(0,k*1.3f,0),new(0,k*1.2f,1.3f),.5f,bark,Surface.Bark));
                R(s.Ovoid($"Fronds {k}",new(0,k*1.6f,1.5f),SZ,.9f,.5f,leaf,Surface.Carving)).Lavish=k==1;
            }
            R(s.Limb("Bough",new(0,-1.6f,1.3f),new(0,1.6f,1.3f),.46f,bark,Surface.Bark));
            var rear=R(s.Hub("Rear",new(-.1f,0,1.5f)));
            rear.Hinge=SY;rear.Turn.AddRange([(0,24),(.4f,24),(hit-.35f,18),(hit-.05f,-14),(hit+.4f,-8)]);
            Piece A(Piece p)=>On(p,rear);
            A(s.Ovoid("Haunch",new(-.1f,0,1.85f),SZ,1.5f,1.1f,fur,Surface.Runestone));
            A(s.Ovoid("Chest",new(.1f,0,2.6f),SZ,1.6f,1.3f,fur,Surface.Runestone));
            A(s.Ovoid("Saddle",new(-.45f,0,2.5f),SZ,1.3f,1,silver,Surface.Ivory));
            A(s.Ovoid("Head",new(.3f,0,3.45f),SZ,.85f,.9f,fur,Surface.Runestone));
            A(s.Ovoid("Crest",new(.2f,0,3.85f),SZ,.5f,.5f,fur,Surface.Runestone));
            A(s.Ovoid("Face",new(.62f,0,3.35f),SX,.6f,.3f,skin,Surface.Ivory));
            A(s.Ovoid("Brow",new(.62f,0,3.58f),SY,.2f,.7f,fur,Surface.Runestone));
            A(s.Limb("Prop arm",new(.3f,-.75f,2.8f),new(.5f,-.9f,1.5f),.42f,fur,Surface.Runestone));
            A(s.Ovoid("Prop fist",new(.5f,-.9f,1.45f),SZ,.5f,.4f,skin,Surface.Ivory));
            var arm=A(s.Hub("Arm",new(.2f,.75f,2.9f)));
            arm.Hinge=SY;arm.Turn.AddRange([(0,100),(hit-.4f,100),(hit-.08f,-10),(hit+.1f,6),(hit+.4f,0)]);
            On(s.Limb("Raised arm",new(.2f,.75f,2.9f),new(.3f,.85f,4.3f),.44f,fur,Surface.Runestone),arm);
            On(s.Ovoid("Raised fist",new(.3f,.85f,4.5f),SZ,.6f,.56f,skin,Surface.Ivory),arm);
            SpPeals(s,c,new(.7f,0,3.3f),[hit-.2f,hit],5);
            Brief(s.Light("Roar",new(.6f,.4f,4),4,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.8f),hit-.02f,.35f,.3f);
        },(f,m,foot,hit,from)=>SpRouse(f,c,m,foot,hit,leaf),crown:3);
    }

    // ── Briar Champion · Rose Banner · rose standard ─────────────────────────
    // A pale banner with a red rose on it is run up a thorned pole inside a
    // ring of briar. It snaps out full and the ring of thorns flares.
    float F65RoseBanner(Casting c)
    {
        Color cloth=Rgb(.6f,.57f,.48f),rose=Rgb(.82f,.14f,.2f),cane=Rgb(.26f,.46f,.2f),gilt=Rgb(.86f,.66f,.25f);
        return SpParty(c,1.3f,1.15f,3,false,(s,R,hit)=>{
            R(s.Limb("Pole",default,new(0,0,3.6f),.14f,cane*.7f,Surface.Bark));
            R(s.Limb("Finial",new(0,0,3.55f),new(0,0,4.1f),.26f,gilt,Surface.Bronze,kind:Shape.Cone));
            for(int i=0;i<6;i++)R(s.Limb($"Pole thorn {i}",new(0,0,.5f+.45f*i),new(.22f*MathF.Cos(i*2.2f),.22f*MathF.Sin(i*2.2f),.62f+.45f*i),.1f,rose,Surface.Ivory,kind:Shape.Cone)).Lavish=i%2==1;
            // The cloth hangs from a yard and is hauled up the pole.
            var hoist=R(s.Hub("Hoist",new(0,0,1.2f)));
            hoist.Path.AddRange([new(0,0,-1.3f),new(0,0,-1.3f),new(0,0,1.2f),new(0,0,1.2f)]);hoist.PathAt.AddRange([0,.3f,hit-.25f,hit+.5f]);
            var fly=On(s.Hub("Fly",new(0,0,3.4f)),hoist);
            fly.Hinge=SZ;fly.Turn.AddRange([(0,25),(hit-.25f,25),(hit,-6),(hit+.2f,8),(hit+.45f,0)]);
            Piece Fl(Piece p)=>On(p,fly);
            Fl(s.Limb("Yard",new(0,0,3.4f),new(0,1.5f,3.4f),.1f,gilt,Surface.Bronze));
            Fl(K9Card(s,"Field",new(0,.75f,1.6f),1.45f,1.8f,cloth,Surface.Folio,new(0,0,90)));
            for(int i=0;i<3;i++)Fl(s.Limb($"Tail {i}",new(0,.3f+.45f*i,1.65f),new(0,.3f+.45f*i,1.1f),.34f,cloth*.9f,Surface.Folio,kind:Shape.Cone)).Euler+=new Vector3(180,0,0);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                Fl(s.Ovoid($"Petal {i}",new(.06f,.75f+.26f*MathF.Cos(a),2.55f+.26f*MathF.Sin(a)),SX,.4f,.14f,rose,Surface.Ivory)).Lavish=i%2==1;
            }
            Fl(s.Ovoid("Heart",new(.1f,.75f,2.55f),SX,.26f,.16f,rose*.7f,Surface.Ivory));
            Fl(s.Limb("Stem",new(.05f,.75f,2.3f),new(.05f,.75f,1.75f),.06f,cane,Surface.Bark));
            var briar=R(s.Add("Briar ring",Shape.Torus,new(0,0,.25f),1.5f,1.5f,cane,Surface.Bark));briar.Thickness=.1f;briar.Segments=24;
            for(int i=0;i<10;i++){
                float a=i*MathF.Tau/10;
                var spur=R(s.Limb($"Spur {i}",new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.25f),new(1.75f*MathF.Cos(a),1.75f*MathF.Sin(a),.6f),.14f,rose,Surface.Ivory,kind:Shape.Cone));
                spur.Sizes.AddRange([(0,1),(hit-.02f,1),(hit+.05f,1.8f),(hit+.3f,1.2f)]);spur.Lavish=i%2==0;
            }
            SpPeals(s,c,new(.3f,.75f,2.5f),[hit-.12f,hit+.04f]);
        },(f,m,foot,hit,from)=>SpRouse(f,c,m,foot,hit,rose),crown:2.6f);
    }

    // ── Centaur Skirmisher · War Horn · spiral war horn ──────────────────────
    // A horn wound in one full curl sits in a forked post with two streamers.
    // It is winded three times and the streamers stand straight out.
    float F28WarHorn(Casting c)
    {
        Color horn=Rgb(.5f,.36f,.22f),tip=Rgb(.6f,.56f,.44f),red=Rgb(.78f,.15f,.12f),post=Rgb(.34f,.22f,.14f),gilt=Rgb(.86f,.64f,.22f);
        return SpParty(c,1.3f,1.15f,2.6f,false,(s,R,hit)=>{
            R(s.Limb("Post",default,new(0,0,1.2f),.24f,post,Surface.Plank));
            for(int k=-1;k<=1;k+=2)R(s.Limb($"Fork {k}",new(0,0,1.1f),new(0,k*.5f,1.8f),.16f,post,Surface.Plank));
            var blow=R(s.Hub("Blow",new(0,0,1.9f)));
            blow.Hinge=SY;
            blow.Turn.Add((0,0));
            float[] beats=[hit-.4f,hit-.2f,hit];
            foreach(float b in beats){blow.Turn.Add((b-.08f,4));blow.Turn.Add((b,-9));blow.Turn.Add((b+.1f,0));}
            Piece B(Piece p)=>On(p,blow);
            // One turn of a spiral in the x-z plane, thin at the mouthpiece and wide at the bell.
            for(int i=0;i<12;i++){
                float u=i/11f,a=-2.2f+u*5.6f,rad=.32f+.62f*u;
                B(s.Ovoid($"Curl {i}",new(rad*MathF.Cos(a)-.1f,0,2.45f+rad*MathF.Sin(a)),new(-MathF.Sin(a),0,MathF.Cos(a)),.2f+.5f*u,.5f+.3f*u,i%2==0?horn:horn*.85f,Surface.Ivory)).StartAt=.02f*i;
            }
            B(s.Add("Bell",Shape.Torus,new(.82f,0,2.0f),.42f,.42f,gilt,Surface.Bronze,new(0,60,0))).Thickness=.2f;
            B(s.Limb("Mouthpiece",new(-.4f,0,2.2f),new(-.75f,0,2.05f),.14f,tip,Surface.Ivory,kind:Shape.Cone));
            for(int k=-1;k<=1;k+=2){
                var streamer=B(s.Hub($"Streamer {k}",new(-.1f,k*.4f,2.9f)));
                streamer.Hinge=SY;streamer.Turn.AddRange([(0,-70),(hit-.4f,-70),(hit-.2f,-30),(hit,5),(hit+.4f,-20)]);
                On(s.Limb($"Ribbon {k}",new(-.1f,k*.4f,2.9f),new(-1.6f,k*.5f,2.9f),.34f,red,Surface.Folio,kind:Shape.Cone),streamer);
            }
            SpPeals(s,c,new(1,0,2.1f),beats);
        },(f,m,foot,hit,from)=>SpRouse(f,c,m,foot,hit,red),crown:2);
    }

    // ── Farstrider · Ranger's Call · horn on crossed arrows ──────────────────
    // Two long arrows stand crossed in the ground with a brass hunting horn
    // slung where they meet and a green pennant. The horn swings up and calls.
    float F97RangersCall(Casting c)
    {
        Color brass=Rgb(.86f,.66f,.25f),shaft=Rgb(.45f,.3f,.18f),green=Rgb(.2f,.52f,.27f),steel=Rgb(.6f,.62f,.66f),fletch=Rgb(.6f,.57f,.5f);
        return SpParty(c,1.3f,1.15f,2.6f,false,(s,R,hit)=>{
            for(int k=-1;k<=1;k+=2){
                Vector3 foot=new(0,k*1.1f,0),head=new(0,-k*1.1f,3.3f);
                R(s.Limb($"Arrow {k}",foot,head,.1f,shaft,Surface.Plank));
                R(s.Limb($"Arrowhead {k}",head,head+(head-foot).Normalized()*.5f,.26f,steel,Surface.Ivory,kind:Shape.Cone));
                for(int i=0;i<3;i++)R(s.Limb($"Fletching {k}/{i}",foot.Lerp(head,.08f+.05f*i),foot.Lerp(head,.08f+.05f*i)+new Vector3(.2f*(i-1),k*.16f,.1f),.2f,fletch,Surface.Ivory,kind:Shape.Cone)).Lavish=i!=1;
            }
            var sling=R(s.Hub("Sling",new(0,0,1.65f)));
            sling.Hinge=SY;sling.Turn.AddRange([(0,40),(.4f,40),(hit-.4f,36),(hit-.15f,-28),(hit+.1f,-34),(hit+.45f,-10)]);
            Piece H(Piece p)=>On(p,sling);
            // A half circle of tube from the mouthpiece round to a flared bell.
            for(int i=0;i<8;i++){
                float u=i/7f,a=MathF.PI*(1.1f-1.2f*u);
                H(s.Ovoid($"Tube {i}",new(.7f*MathF.Cos(a)+.3f,0,1.65f+.7f*MathF.Sin(a)-.7f),new(MathF.Sin(a),0,-MathF.Cos(a)),.14f+.3f*u*u,.5f,brass,Surface.Bronze)).StartAt=.03f*i;
            }
            H(s.Add("Flare",Shape.Torus,new(1.02f,0,1.15f),.36f,.36f,brass,Surface.Bronze,new(0,80,0))).Thickness=.24f;
            H(s.Limb("Cord",new(-.35f,0,1.5f),new(0,0,1.65f),.05f,green,Surface.Folio));
            var flag=R(s.Hub("Pennant",new(0,1.1f,3.2f)));
            flag.Hinge=SZ;flag.Turn.AddRange([(0,0),(hit-.2f,0),(hit,30),(hit+.2f,10),(hit+.45f,20)]);
            On(s.Limb("Pennant cloth",new(0,-1.05f,3.1f),new(-1.3f,-1.05f,2.9f),.6f,green,Surface.Folio,kind:Shape.Cone),flag).Euler+=new Vector3(0,0,0);
            SpPeals(s,c,new(1.1f,0,1.5f),[hit-.3f,hit-.15f,hit]);
        },(f,m,foot,hit,from)=>SpRouse(f,c,m,foot,hit,green),crown:1.7f);
    }

    // ── Laughing Hyena · Mad Chorus · three howling heads ────────────────────
    // Three spotted heads rise back to back on thick necks. One after another
    // they throw back and howl, and the third howl goes over the party.
    float F87MadChorus(Casting c)
    {
        Color fur=Rgb(.62f,.46f,.25f),spot=Rgb(.22f,.16f,.12f),gum=Rgb(.52f,.15f,.2f),tooth=Rgb(.6f,.56f,.44f),mane=Rgb(.36f,.26f,.2f);
        return SpParty(c,1.3f,1.15f,2.8f,false,(s,R,hit)=>{
            float[] beats=[hit-.4f,hit-.2f,hit];
            for(int n=0;n<3;n++){
                float a=n*MathF.Tau/3;
                Vector3 dir=new(MathF.Cos(a),MathF.Sin(a),0),across=new(-MathF.Sin(a),MathF.Cos(a),0),root=dir*.45f;
                R(s.Limb($"Neck {n}",root,root+dir*.25f+SZ*1.5f,.6f,fur,Surface.Carving)).StartAt=.06f*n;
                for(int i=0;i<3;i++)R(s.Limb($"Mane {n}/{i}",root-dir*.2f+SZ*(.5f+.4f*i),root-dir*.55f+SZ*(.8f+.4f*i),.24f,mane,Surface.Runestone,kind:Shape.Cone)).Lavish=i==1;
                var head=R(s.Hub($"Head {n}",root+dir*.25f+SZ*1.5f));
                head.Hinge=across;head.Turn.AddRange([(0,10),(beats[n]-.14f,14),(beats[n],-48),(beats[n]+.3f,-30)]);
                Piece H(Piece p)=>On(p,head);
                var skull=root+dir*.4f+SZ*1.85f;
                H(s.Ovoid($"Skull {n}",skull,dir,.8f,.95f,fur,Surface.Carving));
                H(s.Ovoid($"Snout {n}",skull+dir*.6f+SZ*.02f,dir,.46f,.8f,fur*.9f,Surface.Carving));
                H(s.Ovoid($"Nose {n}",skull+dir*1.02f+SZ*.06f,dir,.2f,.18f,spot,Surface.Runestone));
                for(int k=-1;k<=1;k+=2){
                    H(s.Limb($"Ear {n}/{k}",skull+across*(k*.3f)+SZ*.3f,skull+across*(k*.42f)+SZ*.75f-dir*.1f,.3f,spot,Surface.Runestone,kind:Shape.Cone));
                    H(s.Ovoid($"Spot {n}/{k}",skull+across*(k*.36f)+SZ*.1f-dir*.1f,across,.2f,.08f,spot,Surface.Runestone)).Lavish=true;
                }
                var jaw=H(s.Hub($"Jaw {n}",skull+dir*.25f-SZ*.16f));
                jaw.Hinge=across;jaw.Turn.AddRange([(0,0),(beats[n]-.1f,0),(beats[n],32),(beats[n]+.3f,24)]);
                On(s.Ovoid($"Lower jaw {n}",skull+dir*.6f-SZ*.26f,dir,.36f,.7f,gum,Surface.Ivory),jaw);
                for(int k=-1;k<=1;k+=2)On(s.Limb($"Fang {n}/{k}",skull+dir*.85f+across*(k*.12f)-SZ*.22f,skull+dir*.85f+across*(k*.12f)+SZ*.02f,.1f,tooth,Surface.Ivory,kind:Shape.Cone),jaw).Lavish=k==1;
                var howl=s.Add($"Howl {n}",Shape.Torus,skull+dir*.9f+SZ*.6f,.4f,.4f,n==2?c.Light:c.Main,Surface.Plain,default,.6f);
                howl.Thickness=.05f;howl.Segments=24;Brief(howl,beats[n],.5f,.5f);howl.GrowTo=4.5f+n;howl.Travel=SZ*.8f;
            }
            Brief(s.Light("Chorus",new(0,0,2.6f),4,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.8f),hit-.02f,.35f,.3f);
        },(f,m,foot,hit,from)=>SpRouse(f,c,m,foot,hit,gum),crown:2.4f);
    }

    // ── Corsair · Sea Shanty · squeezebox ────────────────────────────────────
    // A squeezebox stands on a barrel beside a foaming tankard, under a black
    // pennant. Its bellows pump in and out three times and the pennant cracks.
    float F95SeaShanty(Casting c)
    {
        Color box=Rgb(.5f,.2f,.14f),brass=Rgb(.86f,.65f,.25f),bellows=Rgb(.75f,.2f,.16f),oak=Rgb(.42f,.28f,.16f),black=Rgb(.1f,.1f,.13f),bone=Rgb(.6f,.58f,.52f);
        return SpParty(c,1.3f,1.15f,2.8f,true,(s,R,hit)=>{
            float[] beats=[hit-.4f,hit-.2f,hit];
            R(s.Limb("Barrel",default,new(0,0,1),1.2f,oak,Surface.Plank));
            for(int i=0;i<2;i++)R(s.Add($"Barrel hoop {i}",Shape.Torus,new(0,0,.25f+.5f*i),.63f,.63f,black,Surface.Bronze)).Thickness=.08f;
            // The two ends slide apart and together along y. Five pleats ride between them.
            float Reach(float t){
                float open=.35f;
                foreach(float b in beats)open+=.3f*MathF.Exp(-MathF.Pow((t-b+.09f)/.07f,2))-.2f*MathF.Exp(-MathF.Pow((t-b)/.05f,2));
                return open;
            }
            for(int k=-1;k<=1;k+=2){
                var end=R(s.Hub($"End {k}",new(0,0,1.5f)));
                end.Animate=(p,t)=>p.Node.Position+=p.Node.Basis*new Vector3(0,k*(Reach(t)-.35f),0);
                On(s.Ovoid($"End block {k}",new(0,k*.55f,1.5f),SY,.95f,.3f,box,Surface.Plank),end);
                for(int i=0;i<5;i++){
                    float a=i*MathF.Tau/5;
                    On(s.Ovoid($"Button {k}/{i}",new(.26f*MathF.Cos(a),k*.72f,1.5f+.26f*MathF.Sin(a)),SY,.12f,.1f,brass,Surface.Bronze),end).Lavish=i%2==1;
                }
                On(s.Add($"Strap {k}",Shape.Torus,new(0,k*.74f,1.5f),.3f,.3f,black,Surface.Bronze,new(90,0,0)),end).Thickness=.1f;
            }
            for(int i=0;i<5;i++){
                float u=(i-2)/2f;
                var pleat=R(s.Add($"Pleat {i}",Shape.Torus,new(0,u*.35f,1.5f),.4f,.4f,i%2==0?bellows:bellows*.8f,Surface.Folio,new(90,0,0)));
                pleat.Thickness=.2f;pleat.Segments=12;
            }
            R(s.Limb("Tankard",new(.75f,-.6f,1),new(.75f,-.6f,1.55f),.42f,oak,Surface.Plank));
            R(s.Ovoid("Foam",new(.75f,-.6f,1.62f),SZ,.5f,.22f,bone,Surface.Ivory));
            R(s.Add("Handle",Shape.Torus,new(.75f,-.86f,1.3f),.16f,.16f,brass,Surface.Bronze,new(0,90,0))).Thickness=.2f;
            R(s.Limb("Staff",new(-.75f,.5f,0),new(-.75f,.5f,3.6f),.1f,oak,Surface.Plank));
            var crack=R(s.Hub("Pennant",new(-.75f,.5f,3.4f)));
            crack.Hinge=SZ;crack.Turn.AddRange([(0,0),(hit-.1f,0),(hit,26),(hit+.15f,-8),(hit+.4f,10)]);
            On(s.Limb("Black flag",new(-.75f,.5f,3.3f),new(-.75f,-1.1f,3.1f),.7f,black,Surface.Folio,kind:Shape.Cone),crack);
            On(s.Ovoid("Skull",new(-.7f,.05f,3.25f),SX,.34f,.14f,bone,Surface.Ivory),crack);
            SpPeals(s,c,new(.5f,0,1.6f),beats);
            for(int n=0;n<3;n++){
                var note=s.Limb($"Note {n}",new(.3f,.3f*(n-1),2),new(.3f,.3f*(n-1),2.3f),.2f,brass,Surface.Bronze,kind:Shape.Cone);
                Brief(note,beats[n],.5f);note.Travel=new(1.6f,.4f*(n-1),.8f);note.SwingDegrees=90;note.Lavish=n==1;
            }
        },(f,m,foot,hit,from)=>SpRouse(f,c,m,foot,hit,bellows),crown:1.6f);
    }

    // ── Orc Raider · Warlord's Banner · warlord's standard ───────────────────
    // A spiked pole with a torn red banner slams down out of the air between
    // two crossed axes. The banner snaps out and the axes ring.
    float F9WarlordsBanner(Casting c)
    {
        Color red=Rgb(.75f,.12f,.1f),iron=Rgb(.24f,.24f,.27f),haft=Rgb(.4f,.26f,.16f),edge=Rgb(.6f,.62f,.66f),tusk=Rgb(.6f,.56f,.44f);
        return SpParty(c,1.3f,1.15f,2.8f,false,(s,R,hit)=>{
            for(int k=-1;k<=1;k+=2){
                Vector3 foot=new(.1f,k*1.2f,0),top=new(.1f,-k*.5f,2.3f);
                R(s.Limb($"Haft {k}",foot,top,.14f,haft,Surface.Plank));
                var blade=R(s.Ovoid($"Axe {k}",top+new Vector3(0,-k*.3f,.05f),SX,1.1f,.2f,edge,Surface.Ivory));
                blade.Sizes.AddRange([(0,1),(hit-.3f,1),(hit-.26f,1.2f),(hit-.1f,1)]);
                R(s.Ovoid($"Poll {k}",top,SX,.34f,.34f,iron,Surface.Runestone));
            }
            var slam=s.Hub("Slam",default);
            slam.Path.AddRange([new(0,0,6),new(0,0,6),default]);slam.PathAt.AddRange([0,hit-.42f,hit-.3f]);
            Piece Sl(Piece p)=>SpUntil(On(p,slam),hit+.85f,.15f);
            Sl(s.Limb("Pole",new(0,0,-.3f),new(0,0,3.7f),.16f,iron,Surface.Runestone));
            Sl(s.Limb("Spike",new(0,0,3.65f),new(0,0,4.4f),.3f,iron,Surface.Runestone,kind:Shape.Cone));
            for(int k=-1;k<=1;k+=2)Sl(s.Limb($"Tusk {k}",new(0,k*.1f,3.5f),new(0,k*.6f,3.9f),.2f,tusk,Surface.Ivory,kind:Shape.Cone));
            var fly=Sl(s.Hub("Fly",new(0,0,3.4f)));
            fly.Hinge=SZ;fly.Turn.AddRange([(0,40),(hit-.3f,40),(hit-.05f,-10),(hit+.15f,10),(hit+.45f,0)]);
            On(SpUntil(K9Card(s,"Cloth",new(0,.8f,1.7f),1.5f,1.7f,red,Surface.Folio,new(0,0,90)),hit+.85f),fly);
            for(int i=0;i<4;i++)On(SpUntil(s.Limb($"Tatter {i}",new(0,.2f+.4f*i,1.75f),new(0,.2f+.4f*i,1.1f+.15f*(i%2)),.3f,red*.85f,Surface.Folio,kind:Shape.Cone),hit+.85f),fly).Euler+=new Vector3(180,0,0);
            On(SpUntil(s.Ovoid("Sigil",new(.06f,.8f,2.6f),SX,.6f,.12f,Rgb(.1f,.08f,.08f),Surface.Runestone),hit+.85f),fly);
            Brief(s.Light("Planted",new(0,0,.3f),3.6f,Colors.White.Lerp(c.Light,.3f),Surface.Starburst,.9f),hit-.31f,.3f,.3f);
            Brief(s.Floor("Shock",new(0,0,.1f),3.6f,c.Light,Surface.Wave,.85f),hit-.3f,.5f,.3f);
            SpPeals(s,c,new(.4f,0,2.4f),[hit-.12f,hit+.02f]);
        },(f,m,foot,hit,from)=>SpRouse(f,c,m,foot,hit,red),crown:2.6f);
    }

    // ── Glade Keeper · Sacred Grove · stone circle ───────────────────────────
    // Six mossy standing stones rise in a ring around the whole party. A
    // green dome of leaves and light closes over them and nothing gets in.
    float F47SacredGrove(Casting c)
    {
        Color stone=Rgb(.45f,.47f,.45f),moss=Rgb(.3f,.5f,.22f),leaf=Rgb(.35f,.75f,.3f),sun=Rgb(1,.9f,.5f);
        float r=c.Spread+.5f;
        return SpParty(c,1.3f,1,2*r+.8f,false,(s,R,hit)=>{
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f,tall=2.4f+.4f*(i%2);
                Vector3 foot=new(r*MathF.Cos(a),r*MathF.Sin(a),0);
                var stand=R(s.Hub($"Stone {i}",foot));
                stand.Path.AddRange([foot-SZ*3,foot]);stand.PathAt.AddRange([.06f*i,.3f+.06f*i]);
                On(s.Limb($"Menhir {i}",foot,foot+SZ*(tall-.3f),.24f,i%2==0?stone:stone*.86f,Surface.Runestone,kind:Shape.BevelBlock),stand);
                On(s.Ovoid($"Moss cap {i}",foot+SZ*(tall-.3f),SZ,.6f,.3f,moss,Surface.Carving),stand);
                On(s.Ovoid($"Moss foot {i}",foot+new Vector3(.2f,0,.3f),SZ,.6f,.36f,moss,Surface.Carving),stand).Lavish=i%2==1;
                var rune=On(s.Light($"Rune {i}",foot+SZ*1.4f,.8f,leaf,Surface.ThunderSigil,.9f),stand);
                rune.Sizes.AddRange([(0,.1f),(hit-.3f,.1f),(hit-.1f,1.2f),(hit+.4f,1)]);
            }
            var dome=s.Ovoid("Canopy",new(0,0,.2f),SZ,2*r+.4f,1.55f*r,leaf,Surface.Plain,.22f);
            dome.Segments=28;Brief(Sprout(dome,hit-.25f,.3f,.1f),hit-.25f,1.2f,.1f);
            for(int i=0;i<12;i++){
                float a=i*MathF.Tau/12,up=.5f+.35f*(i%3);
                var frond=s.Light($"Frond {i}",new(r*.85f*MathF.Cos(a)*MathF.Cos(up),r*.85f*MathF.Sin(a)*MathF.Cos(up),.3f+r*1.3f*MathF.Sin(up)),.8f,leaf,Surface.Leaf,.9f);
                Brief(Sprout(frond,hit-.2f+.02f*i,.25f),hit-.2f+.02f*i,1.1f,.1f).Lavish=i%3==0;
            }
            Brief(s.Streak("Shaft",new(0,0,5.5f),new(0,0,.2f),2.2f,sun,.55f),hit-.05f,.8f,.6f);
            Brief(s.Light("Hallow",new(0,0,2),6,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.8f),hit-.02f,.4f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Dapple {m}",foot+SZ*3.4f,foot+SZ*.2f,.8f,sun,.6f),hit+.04f,.6f,.6f);
            Brief(f.Floor($"Clover {m}",foot+SZ*.11f,1.8f,leaf,Surface.Leaf,.7f),hit+.06f,.8f,.5f).Lavish=true;
        },centred:true,crown:3);
    }

    // ── Sun Priest · Hallowed Ground · sun disc ──────────────────────────────
    // A golden sun disc comes down out of the sky over the party, its rays
    // turning. A circle of light opens on the floor under them and holds.
    float F96HallowedGround(Casting c)
    {
        Color gold=Rgb(.95f,.72f,.2f),ray=Rgb(1,.85f,.4f),white=Rgb(.6f,.58f,.5f),rose=Rgb(.9f,.45f,.3f);
        float r=c.Spread+.5f;
        return SpParty(c,1.3f,1,2*r+.6f,false,(s,R,hit)=>{
            var sun=R(s.Hub("Sun",new(0,0,3.6f)));
            sun.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,t*.9f);
            Piece Su(Piece p)=>On(p,sun);
            Su(s.Ovoid("Disc",new(0,0,3.6f),SZ,1.7f,.4f,gold,Surface.Bronze));
            Su(s.Ovoid("Face",new(0,0,3.42f),SZ,1.1f,.2f,white,Surface.Ivory));
            Su(s.Add("Limb",Shape.Torus,new(0,0,3.6f),.9f,.9f,rose,Surface.Bronze)).Thickness=.1f;
            for(int i=0;i<12;i++){
                float a=i*MathF.Tau/12,len=i%2==0?.9f:.55f;
                Su(s.Limb($"Ray {i}",new(.85f*MathF.Cos(a),.85f*MathF.Sin(a),3.6f),new((.85f+len)*MathF.Cos(a),(.85f+len)*MathF.Sin(a),3.6f),.3f,i%2==0?gold:ray,Surface.Bronze,kind:Shape.Cone)).Lavish=i%2==1;
            }
            Su(s.Light("Corona",new(0,0,3.5f),4.5f,ray,Surface.Corona,.5f));
            var floor=s.Floor("Hallowed circle",new(0,0,.1f),2*r,ray,Surface.Sundial,.7f);
            Brief(Sprout(floor,hit-.3f,.3f,.1f),hit-.3f,1.25f,.1f);floor.SpinDegreesPerSecond=20;
            var rim=s.Add("Circle rim",Shape.Torus,new(0,0,.14f),r,r,gold,Surface.Plain,default,.8f);
            rim.Thickness=.03f;rim.Segments=40;Brief(Sprout(rim,hit-.3f,.3f,.1f),hit-.3f,1.25f,.1f);
            Brief(s.Streak("Column",new(0,0,3.4f),new(0,0,.2f),2*r*.8f,ray,.4f),hit-.05f,.9f,.6f);
            Brief(s.Light("Noon",new(0,0,3.4f),6,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.85f),hit-.02f,.4f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Sunbeam {m}",foot+SZ*3.3f,foot+SZ*.2f,.8f,ray,.65f),hit+.04f,.6f,.6f);
            var halo=f.Add($"Halo {m}",Shape.Torus,foot+SZ*2.4f,.34f,.34f,gold,Surface.Plain,default,.85f);
            halo.Thickness=.1f;halo.Segments=20;Brief(halo,hit+.08f,.8f,.4f);halo.Lavish=true;
        },centred:true,crown:3.4f,sky:true);
    }
}
