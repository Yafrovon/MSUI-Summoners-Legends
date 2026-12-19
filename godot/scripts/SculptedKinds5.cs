using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures, kinds 45 to 53. Each family's own subject, in its
// own colours, with only its light taking the caster's palette. Times are 1x
// turn seconds.
//   Forest Grell       Tangle trap     a vine-wrapped jaw trap lies open under each foe and snaps shut
//   Stone Gargoyle     Midnight swoop  three stone pinnacles drop point-first around the victim
//   Glade Keeper       Emerald dream   a spirit stag rises from mist and lowers its antlers to the party
//   Hive Wasp          Hive frenzy     a paper nest hangs over the line, splits and pours out its swarm
//   Hive Sentinel      Chitin vault    a horned scarab rams the line and hooks its horn up
//   Sand Scarab        Burrow          a pit of sliding sand opens and mandibles snap up from it
//   Swarm Gladiator    Glass crescent  two raptorial forelegs rear over the victim and scissor shut three times
//   Hive Oracle        Hundred eyes    eyes on stalks sprout round the line, stare and snap wide
//   Winged Battleguard Amber blades    a great drop of amber falls, sets into spikes and shatters
public partial class Valley
{
    static Sculptor[] Kinds5Table()=>[
        new("kind:45","trap",(v,c)=>v.SculptForestGrell(c),.12f),
        new("kind:46","pinnacles",(v,c)=>v.SculptStoneGargoyle(c),.18f,CastMode.Close),
        new("kind:47","stag",(v,c)=>v.SculptGladeKeeper(c),0),
        new("kind:48","hive",(v,c)=>v.SculptHiveWasp(c),.14f),
        new("kind:49","beetle",(v,c)=>v.SculptHiveSentinel(c),.24f,CastMode.Close),
        new("kind:50","sand pit",(v,c)=>v.SculptSandScarab(c),.16f),
        new("kind:51","mantis arms",(v,c)=>v.SculptSwarmGladiator(c),.18f,CastMode.Close),
        new("kind:52","eyes",(v,c)=>v.SculptHiveOracle(c),.08f),
        new("kind:53","amber drop",(v,c)=>v.SculptWingedBattleguard(c),.24f,CastMode.Close)];

    // Euler for a part whose own X runs along one direction and whose own Z runs along another.
    static Vector3 K5Pose(Vector3 along,Vector3 up)
    {
        var x=along.Normalized();
        var z=up-up.Dot(x)*x;
        if(z.LengthSquared()<.0001f){z=MathF.Abs(x.Z)>.9f?SX:SZ;z-=z.Dot(x)*x;}
        z=z.Normalized();
        var y=z.Cross(x);
        return new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    }
    // A square-hewn bar between two points.
    static Piece K5Beam(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Surface surface)
    {
        var d=b-a;
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,d.Length(),section,tint,surface,K5Pose(d,MathF.Abs(d.Normalized().Z)>.9f?SX:SZ));
    }
    // A flat card. Its width runs across and the top of its artwork points up.
    static Piece K5Card(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null)
        =>s.Add(name,Shape.Rect,centre,w,h,tint,surface,K5Pose(across,up),glow);
    // Visible until a stage time, then gone.
    static Piece K5Until(Piece piece,float end)
    {
        piece.EndAtDuration=true;piece.Duration=Math.Max(.02f,end-piece.StartAt);
        return piece;
    }

    // ── Forest Grell · Tangle trap · trap ────────────────────────────────────
    // An iron jaw trap wound with creeper comes up through the floor under each
    // foe and lies open, chained to a stake. Every trap snaps shut on the hit and
    // its vines whip up the victim to gag it.
    float SculptForestGrell(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.22f,.2f,.2f),rust=Rgb(.42f,.25f,.14f),steel=Rgb(.56f,.57f,.62f),vine=Rgb(.2f,.46f,.18f),leafy=Rgb(.38f,.72f,.3f),wood=Rgb(.4f,.3f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.1f),snap=hit-born;
        c.Beats(formed:born+.42f,act:hit-.09f,settle:hit+.1f,end:hit+1.15f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2.1f,.9f,1.4f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,2.7f,main,light,false,snap+1.1f);
            var rise=s.Hub("Rise",default);
            rise.Path.AddRange([-SZ*.95f,Vector3.Zero,Vector3.Zero,-SZ*1.7f]);
            rise.PathAt.AddRange([.04f,.3f,snap+.55f,snap+.86f]);
            Piece R(Piece piece){On(piece,rise);return piece;}
            const float ring=.92f,lie=.14f;
            // The spine both jaws turn on, the pan and a spring at each end.
            R(K5Beam(s,"Spine",new(0,-ring-.1f,lie),new(0,ring+.1f,lie),.14f,iron,Surface.Runestone));
            R(s.Add("Pan",Shape.Cylinder,new(0,0,lie+.03f),.56f,.06f,rust,Surface.Runestone)).Segments=14;
            R(s.Ovoid("Trigger",new(0,0,lie+.09f),SZ,.2f,.1f,steel,Surface.Runestone));
            for(int end=-1;end<=1;end+=2){
                R(K5Beam(s,$"Spring {end}",new(0,end*(ring+.06f),lie),new(0,end*(ring+.52f),lie+.12f),.12f,rust,Surface.Runestone));
                R(s.Ovoid($"Pivot {end}",new(0,end*ring,lie),SY,.26f,.3f,iron,Surface.Runestone));
                var eye=R(s.Add($"Spring eye {end}",Shape.Torus,new(0,end*(ring+.52f),lie+.12f),.26f,.26f,iron,Surface.Runestone,new(90,0,0)));
                eye.Thickness=.3f;eye.Segments=10;
            }
            // Two toothed half hoops. Lying open they point their teeth at the sky.
            for(int side=-1;side<=1;side+=2){
                var jaw=R(s.Hub($"Jaw {side}",new(0,0,lie)));
                jaw.Hinge=SY;
                float shut=-side*86;
                jaw.Turn.AddRange([(0,0),(snap-.09f,0),(snap,shut*1.04f),(snap+.06f,shut*.96f),(snap+.12f,shut)]);
                Vector3 J(float phi)=>new(side*ring*MathF.Cos(phi),ring*MathF.Sin(phi),lie);
                for(int j=0;j<6;j++){
                    float a=-MathF.PI/2+j*MathF.PI/6,b=a+MathF.PI/6,mid=(a+b)/2;
                    On(s.Limb($"Hoop {side}/{j}",J(a),J(b),.17f,iron,Surface.Runestone),jaw);
                    On(s.Ovoid($"Rivet {side}/{j}",J(b),SZ,.2f,.2f,rust,Surface.Runestone),jaw).Lavish=j%2==1;
                    var tooth=On(s.Limb($"Tooth {side}/{j}",J(mid),J(mid)+SZ*.36f,.15f,steel,Surface.Runestone,kind:Shape.Cone),jaw);
                    tooth.Segments=6;
                    if(j%2!=0)continue;
                    // Creeper wound along the hoop, with a leaf.
                    On(s.Limb($"Creeper {side}/{j}",J(a+.08f)+SZ*.09f,J(b+.2f)+SZ*.05f,.08f,vine,Surface.Bark),jaw);
                    var frond=On(K5Card(s,$"Frond {side}/{j}",J(mid)*1.12f+SZ*.12f,new(side*MathF.Cos(mid),MathF.Sin(mid),0),SZ,.3f,.44f,leafy,Surface.Leaf),jaw);
                    frond.Lavish=j==2;
                }
                On(s.Light($"Tooth gleam {side}",J(0)+SZ*.38f,.5f,light,Surface.Spark,.7f),jaw).StartAt=.34f;
            }
            // A chain runs from one spring to a stake driven in beside the trap.
            var anchor=new Vector3(-.55f,-(ring+1.3f),0);
            R(s.Limb("Stake",anchor+SZ*.46f,anchor-SZ*.25f,.15f,wood,Surface.Bark));
            var staple=R(s.Add("Staple",Shape.Torus,anchor+SZ*.36f,.3f,.3f,iron,Surface.Runestone,new(90,0,40)));
            staple.Thickness=.26f;staple.Segments=10;
            var hitch=new Vector3(0,-(ring+.52f),lie+.12f);
            for(int k=0;k<6;k++){
                float f=(k+.5f)/6;
                var link=R(s.Add($"Link {k}",Shape.Torus,hitch.Lerp(anchor+SZ*.34f,f)-SZ*(.1f*MathF.Sin(f*MathF.PI)),.2f,.2f,k%2==0?iron:rust,Surface.Runestone,new Vector3(k%2==0?90:0,0,25)));
                link.Thickness=.3f;link.Segments=8;link.StartAt=.03f*k;link.Lavish=k%2==1;
            }
            // The vines leave the floor with the snap, wind up the victim and close over its mouth.
            for(int k=0;k<4;k++){
                float turn=k*MathF.Tau/4+.5f;
                Vector3 V(int step)=>new((.82f-.11f*step)*MathF.Cos(turn+.85f*step),(.82f-.11f*step)*MathF.Sin(turn+.85f*step),.08f+.46f*step);
                for(int step=0;step<4;step++){
                    var whip=s.Limb($"Whip {k}/{step}",V(step),V(step+1),.12f-.015f*step,vine,Surface.Bark);
                    Sprout(whip,snap-.04f+.03f*step+.012f*k,.09f,.1f);
                    whip.Lavish=k==3;
                }
                var leaf=K5Card(s,$"Whip leaf {k}",V(3)+SZ*.1f,new(-MathF.Sin(turn),MathF.Cos(turn),0),SZ,.34f,.5f,leafy,Surface.Leaf);
                Sprout(leaf,snap+.08f,.1f,.2f);leaf.Lavish=k%2==1;
            }
            var gag=s.Add("Gag",Shape.Torus,new(0,0,1.9f),.74f,.74f,vine,Surface.Bark);
            gag.Thickness=.18f;gag.Segments=16;
            Sprout(gag,snap+.06f,.1f,1.7f);
            for(int k=0;k<2;k++)
                Sprout(K5Card(s,$"Gag leaf {k}",new(.36f*(k*2-1),0,1.96f),SY,SZ,.3f,.42f,leafy,Surface.Leaf),snap+.1f,.1f,.2f);
            var hush=Brief(s.Floor("Hush",new(0,0,.12f),3.2f,main,Surface.Web,.85f),snap,.95f,.3f);
            hush.SpinDegreesPerSecond=-50;
            Brief(s.Light("Snap",new(0,0,1),3.2f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),snap-.02f,.26f,.3f);
            Brief(s.Floor("Clang",new(0,0,.15f),3.6f,light,Surface.Wave,.9f),snap,.45f,.15f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.3f;
                var spark=s.Light($"Spark {i}",new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),1.02f),.5f,light,Surface.Spark,.95f);
                Brief(spark,snap,.3f);spark.Travel=new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.5f);spark.Lavish=i%2==1;
            }
            s.Lasts(snap+1.12f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,4);
        Scatter(fx,c.Pal,Up*.6f,0,.6f,22);
        Quake(c,born+.03f,.04f,.25f);
        return hit-.12f;
    }

    // ── Stone Gargoyle · Midnight swoop · pinnacles ──────────────────────────
    // As the gargoyle swoops in, three crocketed stone spires hang point-down
    // over the victim and drop one after another, each burying its point in the
    // floor beside it and bursting apart.
    float SculptStoneGargoyle(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.42f,.42f,.47f),dark=Rgb(.25f,.25f,.3f),pale=Rgb(.58f,.58f,.63f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),first=hit-born;
        c.Beats(formed:hit-.2f,act:hit-.09f,settle:hit+.5f,end:hit+1.3f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2.1f,1,1.3f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var shadow=s.Floor("Shadow",new(0,0,.05f),3.8f*girth,Rgb(.02f,.02f,.04f),Surface.Veil,.7f);
            shadow.Blend=Blend.Alpha;shadow.FadeIn=.2f;
            for(int j=0;j<3;j++){
                float a=j*MathF.Tau/3+2.3f,when=first+.2f*j,far=1.02f*girth;
                var foot=new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),-.28f);
                var high=foot+SZ*2.45f;
                // Authored with its point at the carrier, so the carrier's path is the point's path.
                var spire=s.Hub($"Pinnacle {j}",foot);
                spire.Facing=Facing.Custom;spire.Euler=new(6*MathF.Sin(a),-6*MathF.Cos(a),j*40);
                spire.StartAt=Math.Max(0,when-.36f);
                float wait=when-spire.StartAt;
                spire.Path.AddRange([high,high,foot]);spire.PathAt.AddRange([0,wait-.09f,wait]);
                spire.EndAtDuration=true;spire.Duration=wait+.26f;spire.Scale=.86f;
                Piece P(Piece piece){On(piece,spire);piece.FadeIn=.1f;return piece;}
                P(s.Limb($"Point {j}",foot+SZ*1.05f,foot,.56f,stone,Surface.Runestone,kind:Shape.Cone)).Segments=6;
                P(s.Limb($"Shaft {j}",foot+SZ*1.05f,foot+SZ*2.05f,.56f,pale,Surface.Runestone)).Segments=6;
                var collar=P(s.Add($"Collar {j}",Shape.Torus,foot+SZ*2.05f,.74f,.74f,dark,Surface.Runestone));
                collar.Thickness=.22f;collar.Segments=12;
                P(s.Add($"Plinth {j}",Shape.BevelBlock,foot+SZ*2.36f,.62f,.56f,stone,Surface.Runestone,new(0,90,0)));
                var cap=P(s.Add($"Weathering {j}",Shape.BevelBlock,foot+SZ*2.72f,.14f,.7f,dark,Surface.Runestone,new(0,90,0)));
                cap.Lavish=j==2;
                for(int q=0;q<4;q++){
                    float turn=q*MathF.PI/2+MathF.PI/4;
                    var corner=foot+new Vector3(.27f*MathF.Cos(turn),.27f*MathF.Sin(turn),2.78f);
                    P(s.Limb($"Finial {j}/{q}",corner,corner+SZ*.36f,.16f,pale,Surface.Runestone,kind:Shape.Cone)).Segments=6;
                    // Crockets climb the point and the shaft in three rows.
                    for(int row=0;row<3;row++){
                        float z=.4f+.55f*row,r=z<1.05f?.27f*z/1.05f:.27f;
                        float lean=turn+row*.5f;
                        var at=foot+new Vector3(r*MathF.Cos(lean),r*MathF.Sin(lean),z);
                        var crocket=P(s.Limb($"Crocket {j}/{q}/{row}",at,at+new Vector3(.2f*MathF.Cos(lean),.2f*MathF.Sin(lean),.17f),.12f,dark,Surface.Runestone,kind:Shape.Cone));
                        crocket.Segments=5;crocket.Lavish=(q+row)%2==1;
                    }
                }
                P(s.Limb($"Edge light {j}",foot+SZ*1.05f,foot,.64f,main,Surface.Plasma,.35f,Shape.Cone)).Segments=6;
                P(s.Light($"Point light {j}",foot,.8f,light,Surface.Spark,.9f));
                // The drop, the strike and the floor it breaks.
                Brief(s.Streak($"Fall {j}",high+SZ*1.4f,foot+SZ*.3f,.9f,light,.8f),when-.09f,.16f,.6f);
                Brief(s.Light($"Strike {j}",foot+SZ*.45f,2.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),when-.02f,.24f,.3f);
                Brief(s.Floor($"Crack {j}",foot with{Z=.1f},2.5f,light,Surface.Fracture,1),when,.85f);
                Brief(s.Floor($"Shock {j}",foot with{Z=.14f},3.1f,main,Surface.Wave,.85f),when,.4f,.15f).Lavish=j>0;
                var grit=s.Light($"Grit {j}",foot with{Z=.4f},1.7f,Rgb(.5f,.5f,.54f),Surface.Smoke,.5f);
                grit.Blend=Blend.Alpha;Brief(grit,when,.7f,.5f);grit.Travel=SZ*.7f;
                // It stands a moment, then comes apart.
                float burst=when+.26f;
                for(int i=0;i<6;i++){
                    float fling=a+i*MathF.Tau/6,reach=.9f+.3f*(i%3);
                    var chunk=i%2==0
                        ?s.Add($"Chunk {j}/{i}",Shape.BevelBlock,default,.34f,.26f,i%3==0?stone:pale,Surface.Runestone,new(i*40,20,i*70))
                        :s.Add($"Chunk {j}/{i}",Shape.Cone,default,.26f,.44f,dark,Surface.Runestone,new(i*40,60,i*70));
                    chunk.Segments=6;
                    var start=foot+SZ*(.6f+.4f*(i%3));
                    Arc(chunk,start,foot+new Vector3(reach*MathF.Cos(fling),reach*MathF.Sin(fling),.4f),.6f+.25f*(i%3),8);
                    Brief(chunk,burst+.01f*i,.5f+.05f*(i%3));chunk.SwingDegrees=300;chunk.Lavish=i>2;
                }
                var puff=s.Light($"Dust {j}",foot+SZ*1.2f,2.2f,Rgb(.52f,.52f,.56f),Surface.Smoke,.5f);
                puff.Blend=Blend.Alpha;Brief(puff,burst,.6f,.5f);puff.Travel=SZ*.5f;puff.Lavish=j==1;
            }
            s.Lasts(first+.4f+.26f+.7f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,26,true);
        // The second and third spires land after the hit and carry their own jolt.
        Quake(c,hit+.2f,.09f,.2f);Quake(c,hit+.4f,.09f,.2f);
        return hit;
    }

    // ── Glade Keeper · Emerald dream · stag ──────────────────────────────────
    // A great pale stag rises out of a pool of mist in front of the party, lifts
    // its head, then lowers its antlers. The lights hung in its tines drift
    // down onto every ally.
    float SculptGladeKeeper(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color coat=Rgb(.6f,.8f,.66f),pale=Rgb(.8f,.92f,.82f),dusk=Rgb(.3f,.46f,.38f),horn=Rgb(.78f,.74f,.6f),hoof=Rgb(.16f,.2f,.18f),leaf=Rgb(.5f,.9f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),bow=hit-born;
        c.Beats(formed:born+.62f,act:hit-.3f,settle:hit+.1f,end:hit+1.2f);
        const float size=1.05f;
        // It stands in front of the party, side on and turned a little toward them.
        var beside=new Vector3(-c.Facing.Z,0,c.Facing.X);
        var toward=(beside-c.Facing*.6f).Normalized();
        var spot=c.Centre+c.Facing*3.2f-beside*.6f;
        var s=c.Stage(born,spot,Heading(toward),size);
        Ground(s,Vector3.Zero,3.6f,main,light,true,bow+1.2f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var mist=s.Light($"Mist {i}",new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.5f),2.6f,pale,Surface.Smoke,.4f);
            Brief(mist,.03f*i,1.1f,.5f);mist.Travel=SZ*.9f;mist.Lavish=i%2==1;
        }
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.8f,Vector3.Zero,Vector3.Zero,-SZ*4.9f]);
        rise.PathAt.AddRange([.05f,.52f,bow+.62f,bow+1]);
        Piece R(Piece piece){On(piece,rise);return piece;}
        R(s.Ovoid("Barrel",new(0,0,1.5f),SX,.82f,1.7f,coat,Surface.Ivory));
        R(s.Ovoid("Chest",new(.6f,0,1.58f),new(1,0,.3f),.86f,1,coat,Surface.Ivory));
        R(s.Ovoid("Haunch",new(-.7f,0,1.52f),new(.3f,0,1),.8f,.95f,coat,Surface.Ivory));
        R(s.Ovoid("Ruff",new(.82f,0,1.72f),new(.6f,0,1),.62f,.78f,pale,Surface.Ivory));
        R(s.Ovoid("Scut",new(-1.14f,0,1.76f),new(-1,0,.5f),.2f,.34f,pale,Surface.Ivory));
        R(s.Ovoid("Spirit",new(0,0,1.5f),SX,.92f,1.82f,main,Surface.Plasma,.3f)).UvScroll=new(.2f,.08f);
        R(s.Streak("Dorsal light",new(-1.3f,0,1.98f),new(.9f,0,2.08f),.5f,light,.6f));
        for(int i=0;i<5;i++)
            R(s.Ovoid($"Dapple {i}",new(-.6f+.3f*i,(i%2==0?1:-1)*.36f,1.72f-.08f*(i%3)),SY,.16f,.1f,pale,Surface.Ivory)).Lavish=i%2==1;
        for(int side=-1;side<=1;side+=2)
            for(int pair=0;pair<2;pair++){
                var hip=new Vector3(pair==0?.55f:-.75f,side*.24f,1.3f);
                var knee=hip+new Vector3(pair==0?.06f:-.1f,0,-.6f);
                var fetlock=hip+new Vector3(pair==0?.02f:.04f,0,-1.18f);
                R(s.Limb($"Thigh {side}/{pair}",hip,knee,.27f,coat,Surface.Ivory));
                R(s.Limb($"Cannon {side}/{pair}",knee,fetlock,.13f,dusk,Surface.Ivory));
                R(s.Ovoid($"Hoof {side}/{pair}",fetlock-SZ*.06f,SZ,.17f,.16f,hoof,Surface.Runestone));
            }
        // The head and its antlers ride one joint at the root of the neck.
        var head=R(s.Hub("Head",new(.95f,0,1.85f)));
        head.Hinge=SY;
        head.Turn.AddRange([(0,14),(.5f,14),(.75f,-14),(bow-.3f,-14),(bow,40),(bow+.42f,40),(bow+.62f,6)]);
        Piece H(Piece piece){On(piece,head);return piece;}
        H(s.Limb("Neck",new(.95f,0,1.85f),new(1.45f,0,2.55f),.42f,coat,Surface.Ivory));
        H(s.Ovoid("Skull",new(1.6f,0,2.68f),new(1,0,-.25f),.4f,.66f,coat,Surface.Ivory));
        H(s.Limb("Muzzle",new(1.75f,0,2.66f),new(2.12f,0,2.52f),.22f,pale,Surface.Ivory));
        H(s.Ovoid("Nose",new(2.14f,0,2.52f),SX,.13f,.12f,hoof,Surface.Runestone));
        for(int side=-1;side<=1;side+=2){
            H(s.Limb($"Ear {side}",new(1.5f,side*.16f,2.82f),new(1.36f,side*.44f,3),.16f,coat,Surface.Ivory,kind:Shape.Cone));
            H(s.Light($"Eye {side}",new(1.76f,side*.19f,2.76f),.34f,light,Surface.Spark,.95f));
            Vector3[] beam=[new(1.5f,side*.12f,2.9f),new(1.42f,side*.42f,3.3f),new(1.5f,side*.78f,3.7f),new(1.72f,side*.98f,4.05f)];
            (int From,Vector3 Reach)[] tines=[(1,new Vector3(.32f,side*.05f,.4f)),(2,new Vector3(.34f,-side*.08f,.38f)),(2,new Vector3(-.2f,side*.2f,.4f)),(3,new Vector3(.14f,side*.1f,.32f))];
            for(int j=1;j<beam.Length;j++){
                H(s.Limb($"Antler {side}/{j}",beam[j-1],beam[j],.15f-.025f*j,horn,Surface.Ivory));
            }
            for(int j=0;j<tines.Length;j++){
                var root=beam[tines[j].From];
                var tip=root+tines[j].Reach;
                H(s.Limb($"Tine {side}/{j}",root,tip,.09f,horn,Surface.Ivory,kind:Shape.Cone));
                // A lit leaf hangs from every tine.
                var hung=H(s.Light($"Hung leaf {side}/{j}",tip-SZ*.2f,.5f,leaf,Surface.Leaf,.85f));
                hung.StartAt=.3f+.05f*j;hung.FadeIn=.2f;
                var bud=H(s.Light($"Tine light {side}/{j}",tip,.44f,light,Surface.Starburst,.9f));
                bud.StartAt=.34f+.05f*j;bud.FadeIn=.2f;bud.Lavish=j%2==1;
            }
        }
        Brief(s.Light("Dreaming",new(1.6f,0,2.2f),5,light,Surface.Corona,.6f),bow-.3f,.6f,.4f);
        s.Lasts(bow+1.2f);

        // The lights leave the lowered antlers and settle on each ally at the hit.
        var drift=c.Stage(born,Vector3.Zero);
        var crown=W(spot+toward*(2.5f*size)+Vector3.Up*(2.6f*size));
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.15f;
            for(int i=0;i<4;i++){
                var tineAt=crown+new Vector3(0,0,.3f*(i%2))+SX*(.2f*(i-1.5f));
                var mote=drift.Light($"Dream {m}/{i}",tineAt,.6f,light,Surface.Spark,.95f);
                Arc(mote,tineAt,chest,.9f+.3f*(i%2),10);
                Brief(mote,bow-.36f+.05f*i+.02f*(n%3),.36f,.6f);mote.Lavish=i>1;
                if(i>1)continue;
                var falling=drift.Light($"Dream leaf {m}/{i}",tineAt,.5f,leaf,Surface.Leaf,.85f);
                Arc(falling,tineAt,chest,1.1f+.3f*i,10);
                Brief(falling,bow-.33f+.05f*i+.02f*(n%3),.36f,.6f);falling.Lavish=i==1;
            }
            var bless=c.Stage(hit,Places[m]);
            Brief(bless.Floor("Glade",new(0,0,.08f),2.8f,main,Surface.Wave,.85f),0,.7f,.2f);
            var moss=bless.Floor("Moss",new(0,0,.06f),2.4f,leaf*.5f,Surface.Stud,.4f);
            Brief(moss,0,.9f,.3f);
            Brief(bless.Light("Waking",new(0,0,1.2f),2.6f,pale.Lerp(light,.5f),Surface.Starburst,.8f),0,.4f,.4f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;
                var up=bless.Light($"Rising leaf {i}",new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.3f),.44f,leaf,Surface.Leaf,.9f);
                Brief(up,.06f*i,.75f);up.Travel=SZ*(1.6f+.2f*(i%2));up.Lavish=i>1;
            }
            bless.Lasts(1);
            n++;
        }
        drift.Lasts(bow+.4f);
        return hit-.3f;
    }

    // ── Hive Wasp · Hive frenzy · hive ───────────────────────────────────────
    // A bough grows in over the enemy line from a trunk at its flank and a paper
    // nest swells from its tip, humming. It splits just before the hit and the
    // swarm boils down onto every foe.
    float SculptHiveWasp(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.27f,.17f),twig=Rgb(.3f,.24f,.14f),leafy=Rgb(.36f,.62f,.26f),paper=Rgb(.62f,.57f,.48f),seam=Rgb(.4f,.36f,.3f),stripe=Rgb(.96f,.74f,.1f),black=Rgb(.08f,.07f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),split=hit-.24f-born,land=hit-born;
        c.Beats(formed:born+.84f,act:born+split,settle:hit+.1f,end:hit+1.15f);
        float reach=c.Spread+.9f;
        var s=c.Stage(born,c.Centre,Heading(c.Line));
        var trunkFoot=new Vector3(0,-reach,0);
        Ground(s,trunkFoot,2.4f,main,light,false,land+1.15f);
        var root=s.Hub("Root",default);
        root.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*4.9f]);
        root.PathAt.AddRange([0,land+.62f,land+1]);
        Piece R(Piece piece){On(piece,root);return piece;}
        Vector3[] bough=[new(0,-reach,-.25f),new(0,-reach+.15f,1.5f),new(0,-reach+.5f,2.9f),new(0,-reach*.62f,3.75f),new(0,-reach*.3f,4.05f),new(0,.1f,4)];
        for(int i=1;i<bough.Length;i++){
            // Each length sprouts from the end of the last.
            var limb=R(s.Limb($"Bough {i}",bough[i-1],bough[i],.52f-.08f*i,bark,Surface.Bark));
            Sprout(limb,.04f+.09f*(i-1),.12f,.08f);
            if(i==bough.Length-1)continue;
            var knot=R(s.Ovoid($"Knot {i}",bough[i],SZ,.5f-.08f*i,.5f-.08f*i,bark,Surface.Bark));
            Sprout(knot,.1f+.09f*(i-1),.1f,.2f);
            if(i<2)continue;
            var away=new Vector3(i%2==0?.7f:-.7f,.2f,.5f);
            var spray=R(s.Limb($"Twig {i}",bough[i],bough[i]+away,.1f,twig,Surface.Bark,kind:Shape.Cone));
            Sprout(spray,.16f+.09f*(i-1),.12f,.1f);
            for(int k=0;k<3;k++){
                var leafCard=R(K5Card(s,$"Leaf {i}/{k}",bough[i]+away*(.45f+.28f*k)+SZ*.08f,new(away.Z,0,-away.X),new(k%2==0?.5f:-.5f,1,.6f),.36f,.54f,leafy,Surface.Leaf));
                Sprout(leafCard,.24f+.09f*(i-1)+.03f*k,.12f,.2f);leafCard.Lavish=k==1;
            }
        }
        // The nest hangs by a stem from the tip and grows once the bough has reached.
        var hang=new Vector3(0,.1f,3.74f);
        var stem=R(s.Limb("Stem",bough[^1],hang,.09f,twig,Surface.Bark));
        Sprout(stem,.52f,.1f,.1f);
        var nest=R(s.Hub("Nest",hang));
        nest.Sizes.AddRange([(0,.001f),(.58f,.001f),(.84f,1)]);
        // It shivers harder as the swarm wakes.
        nest.Animate=(node,tick)=>{
            if(tick>split+.1f)return;
            float hum=.012f+.03f*Math.Clamp(tick/Math.Max(.1f,split),0,1);
            node.Node.Position+=new Vector3(hum*MathF.Sin(tick*61),hum*MathF.Cos(tick*47),0);
        };
        float[] wide=[.6f,.9f,1.08f,1.1f,.92f,.62f];
        for(int side=-1;side<=1;side+=2){
            // Each half hangs from the stem and swings clear when it splits.
            var half=On(s.Hub($"Half {side}",hang),nest);
            half.Hinge=SX;
            half.Turn.AddRange([(0,0),(split-.02f,0),(split+.08f,side*40),(split+.2f,side*34),(land+.5f,side*36)]);
            for(int k=0;k<wide.Length;k++){
                float z=3.52f-.22f*k;
                On(s.Ovoid($"Tier {side}/{k}",new(0,.1f+side*wide[k]*.2f,z),SZ,wide[k]*.72f,.36f,k%2==0?paper:paper*.9f,Surface.Ivory),half);
                var band=On(s.Ovoid($"Seam {side}/{k}",new(0,.1f+side*wide[k]*.2f,z-.12f),SZ,wide[k]*.66f,.06f,seam,Surface.Runestone),half);
                band.Lavish=k%2==1;
            }
            On(s.Ovoid($"Crawler {side}",new(.34f,.1f+side*.3f,3.1f),SZ,.11f,.26f,side<0?stripe:black,Surface.Plasma),half).Lavish=side>0;
            On(s.Ovoid($"Sentry {side}",new(-.2f,.1f+side*.46f,2.8f),new(0,.3f,1),.11f,.26f,stripe,Surface.Plasma),half).Lavish=true;
        }
        On(s.Ovoid("Door",new(0,.1f,2.36f),SZ,.3f,.2f,black,Surface.Runestone),nest);
        var comb=On(s.Light("Comb glow",new(0,.1f,2.95f),1.5f,main,Surface.Corona,.8f),nest);
        Brief(comb,split-.04f,.6f,.4f);
        Brief(s.Light("Burst",new(0,.1f,2.9f),3.2f,light,Surface.Starburst,.95f),split-.02f,.3f,.3f);
        // Three scouts circle the nest while it hums.
        for(int i=0;i<3;i++){
            float phase=i*MathF.Tau/3,high=3+.25f*i;
            var scout=s.Ovoid($"Scout {i}",hang,SX,.11f,.26f,i==1?black:stripe,Surface.Plasma);
            scout.Segments=8;scout.StartAt=.86f+.04f*i;K5Until(scout,split+.05f);scout.Lavish=i==2;
            scout.Animate=(node,tick)=>node.Node.Position=new Vector3(.95f*MathF.Cos(phase+tick*9),.1f+.95f*MathF.Sin(phase+tick*9),high+.12f*MathF.Sin(tick*13+phase));
        }
        for(int i=0;i<4;i++){
            var shed=K5Card(s,$"Shed leaf {i}",default,SX,SZ,.3f,.44f,leafy,Surface.Leaf);
            var top=new Vector3(.4f*(i-1.5f),-reach*.3f*(i%2)+.1f,3.9f);
            Arc(shed,top,top+new Vector3(.5f*(i%2*2-1),.4f,-3.7f),.3f,8);
            Brief(shed,split+.03f*i,.9f);shed.SwingDegrees=200;shed.Lavish=true;
        }
        s.Lasts(land+1.15f);

        // The swarm: each wasp spirals out of the split and settles into a ring round its foe.
        var air=c.Stage(born,Vector3.Zero);
        var mouth=W(c.Centre)+new Vector3(0,0,2.7f);
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.1f;
            for(int i=0;i<10;i++){
                float leave=split+.016f*i,arrive=land-.02f+.012f*i;
                float phase=i*2.399963f+n,wideness=.55f+.12f*(i%4),spin=7+i%3;
                var wasp=air.Ovoid($"Wasp {m}/{i}",mouth,SX,.13f,.3f,i%3==1?black:stripe,Surface.Plasma);
                wasp.Segments=8;wasp.StartAt=leave;K5Until(wasp,land+.62f);wasp.FadeOut=.12f;wasp.Lavish=i>5;
                wasp.Animate=(node,tick)=>{
                    float now=tick+leave,near=Math.Clamp((now-leave)/Math.Max(.05f,arrive-leave),0,1);
                    var ring=chest+new Vector3(wideness*MathF.Cos(phase+now*spin),wideness*MathF.Sin(phase+now*spin),.35f*MathF.Sin(phase*3+now*9));
                    var swirl=mouth+new Vector3(.5f*MathF.Cos(phase+now*14),.5f*MathF.Sin(phase+now*14),-.3f);
                    node.Node.Position=near<1?swirl.Lerp(ring,near*near):ring;
                };
                if(i>3)continue;
                var wing=air.Light($"Wing {m}/{i}",mouth,.42f,Colors.White.Lerp(light,.4f),Surface.Spark,.6f);
                wing.StartAt=leave;K5Until(wing,land+.6f);wing.Lavish=true;
                wing.Animate=(node,tick)=>{
                    float now=tick+leave,near=Math.Clamp((now-leave)/Math.Max(.05f,arrive-leave),0,1);
                    var ring=chest+new Vector3(wideness*MathF.Cos(phase+now*spin),wideness*MathF.Sin(phase+now*spin),.35f*MathF.Sin(phase*3+now*9)+.1f);
                    var swirl=mouth+new Vector3(.5f*MathF.Cos(phase+now*14),.5f*MathF.Sin(phase+now*14),-.2f);
                    node.Node.Position=near<1?swirl.Lerp(ring,near*near):ring;
                };
            }
            var sting=c.Stage(hit,Places[m]);
            var pall=sting.Floor("Swarm shadow",new(0,0,.05f),2.6f,Rgb(.03f,.03f,.02f),Surface.Veil,.6f);
            pall.Blend=Blend.Alpha;Brief(pall,0,.8f,.3f);
            Brief(sting.Floor("Buzz",new(0,0,.1f),3,main,Surface.Wave,.85f),0,.45f,.15f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+n;
                var prick=sting.Light($"Sting {i}",new(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.9f+.3f*i),1.5f-.2f*i,i==0?Colors.White.Lerp(light,.4f):light,Surface.Starburst,.95f);
                Brief(prick,.12f*i,.2f,.3f);prick.Lavish=i==2;
            }
            sting.Lasts(.8f);
            n++;
        }
        air.Lasts(land+.65f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,4);
        Scatter(fx,c.Pal,Up*1.2f,0,.6f,30);
        Quake(c,born+split,.04f,.2f);
        return born+split;
    }

    // ── Hive Sentinel · Chitin vault · beetle ────────────────────────────────
    // A horned scarab the size of a cart heaves out of the floor at one flank
    // of the enemy line as the sentinel closes, flicks its wing cases, and rams
    // down the whole line on the hit. It hooks its horn up for the second blow
    // and digs back in at the far flank.
    float SculptHiveSentinel(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.08f,.08f,.13f),plate=Rgb(.15f,.14f,.21f),limbs=Rgb(.11f,.1f,.13f),hornTint=Rgb(.24f,.2f,.16f),gilt=Rgb(.85f,.62f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),run=Math.Max(.32f,hit-.34f-born),land=hit-born;
        c.Beats(formed:born+.36f,act:hit-.34f,settle:hit+.28f,end:hit+1.35f);
        float size=Math.Clamp(c.Spread/2.9f,1,1.35f),far=(c.Spread+1.3f)/size;
        // It crosses from one flank to the other, so Workshop +X runs along the enemy line.
        var across=new Vector3(-c.Line.Z,0,c.Line.X).Normalized();
        var s=c.Stage(born,c.Centre,Heading(across),size);
        var den=new Vector3(-far,0,0);
        var stop=new Vector3(far,0,0);
        Ground(s,den,3.4f,main,light,false,land+1.2f);
        var charge=s.Hub("Charge",den);
        // Mid-line on the hit, hooking in the far half on the second, then on to the far flank.
        charge.Path.AddRange([den-SZ*2.2f,den,den,new(-.4f,0,0),new(far*.55f,0,0),stop,stop,stop-SZ*2.4f]);
        charge.PathAt.AddRange([0,.3f,run,land,land+.2f,land+.4f,land+.62f,land+.96f]);
        charge.Animate=(node,tick)=>{
            if(tick>run&&tick<land+.4f)node.Node.Position+=SZ*(.06f*MathF.Abs(MathF.Sin(tick*40)));
        };
        Vector3 P(float x,float y,float z)=>den+new Vector3(x,y,z);
        Piece B(Piece piece){On(piece,charge);return piece;}
        B(s.Ovoid("Abdomen",P(-.5f,0,.86f),SX,1.86f,2.3f,shell,Surface.Ivory));
        B(s.Ovoid("Belly",P(-.3f,0,.6f),SX,1.5f,2.1f,limbs,Surface.Runestone));
        B(s.Ovoid("Thorax",P(.75f,0,.92f),SX,1.5f,1.1f,plate,Surface.Ivory));
        B(s.Limb("Thorax horn",P(.9f,0,1.5f),P(1.34f,0,1.96f),.26f,hornTint,Surface.Ivory,kind:Shape.Cone));
        B(s.Streak("Seam light",P(-1.6f,0,1.82f),P(.3f,0,1.84f),.36f,main,.7f));
        for(int side=-1;side<=1;side+=2){
            // The wing cases hinge at the shoulder and flick open and shut.
            var wingCase=B(s.Hub($"Wing case {side}",P(.3f,side*.06f,1.3f)));
            wingCase.Hinge=SZ;
            wingCase.Turn.AddRange([(0,0),(.36f,0),(.46f,-side*30),(.56f,0),(land+.14f,0),(land+.22f,-side*34),(land+.5f,-side*34),(land+.6f,0)]);
            On(s.Ovoid($"Elytron {side}",P(-.56f,side*.5f,1.04f),SX,1.06f,2.24f,shell,Surface.Ivory),wingCase);
            for(int k=0;k<3;k++){
                var ridge=On(s.Limb($"Ridge {side}/{k}",P(.2f,side*(.22f+.22f*k),1.5f-.1f*k),P(-1.5f,side*(.2f+.2f*k),1.18f-.14f*k),.06f,plate,Surface.Runestone),wingCase);
                ridge.Lavish=k==1;
            }
            On(s.Light($"Sheen {side}",P(-.3f,side*.5f,1.56f),.9f,light,Surface.Spark,.5f),wingCase);
            var veil=On(K5Card(s,$"Hind wing {side}",P(-.9f,side*1.05f,1.18f),new(-1,side*.45f,0),new(0,side,.25f),2,1,gilt,Surface.Feather,.5f),wingCase);
            Brief(veil,land+.18f,.4f);veil.Lavish=true;
            // Six legs in two tripods that scurry whenever it moves.
            for(int k=0;k<3;k++){
                var hip=P(k==0?.75f:k==1?0:-.85f,side*.72f,.62f);
                var rest=hip-den;
                float phase=((k+(side>0?0:1))%2)*MathF.PI;
                var walk=B(s.Hub($"Leg {side}/{k}",hip));
                walk.Animate=(node,tick)=>{
                    if(!(tick<.3f||tick>run&&tick<land+.4f||tick>land+.62f))return;
                    float beat=phase+tick*46;
                    node.Node.Position=rest+new Vector3(.2f*MathF.Cos(beat),0,.1f*Math.Max(0,MathF.Sin(beat)));
                };
                var elbow=hip+new Vector3(.1f,side*.62f,.3f);
                var claw=hip+new Vector3(.26f,side*1.05f,-.5f);
                On(s.Limb($"Femur {side}/{k}",hip,elbow,.17f,limbs,Surface.Runestone),walk);
                On(s.Limb($"Tibia {side}/{k}",elbow,claw,.11f,limbs,Surface.Runestone),walk);
                On(s.Ovoid($"Tarsus {side}/{k}",claw,SX,.12f,.2f,hornTint,Surface.Runestone),walk).Lavish=k==1;
            }
        }
        // The head, its forked horn and its jaws ride one joint: low for the ram, up for the hook.
        var head=B(s.Hub("Head",P(1.2f,0,.82f)));
        head.Hinge=SY;
        head.Turn.AddRange([(0,10),(run,10),(run+.06f,16),(land+.14f,16),(land+.2f,-44),(land+.5f,-44),(land+.62f,0)]);
        Piece H(Piece piece){On(piece,head);return piece;}
        H(s.Ovoid("Skull",P(1.5f,0,.76f),SX,.8f,.72f,plate,Surface.Ivory));
        H(s.Limb("Horn",P(1.68f,0,.86f),P(2.36f,0,1.3f),.3f,hornTint,Surface.Ivory));
        H(s.Ovoid("Horn knuckle",P(2.36f,0,1.3f),SZ,.28f,.28f,hornTint,Surface.Ivory));
        for(int side=-1;side<=1;side+=2){
            H(s.Limb($"Fork {side}",P(2.36f,0,1.3f),P(2.78f,side*.32f,1.76f),.2f,hornTint,Surface.Ivory,kind:Shape.Cone));
            H(s.Limb($"Fork light {side}",P(2.36f,0,1.3f),P(2.78f,side*.32f,1.76f),.26f,main,Surface.Plasma,.4f,Shape.Cone));
            H(s.Light($"Fork tip {side}",P(2.78f,side*.32f,1.76f),.6f,light,Surface.Spark,.9f));
            H(s.Limb($"Mandible {side}",P(1.8f,side*.22f,.6f),P(2.16f,side*.1f,.5f),.14f,hornTint,Surface.Ivory,kind:Shape.Cone));
            H(s.Ovoid($"Eye {side}",P(1.72f,side*.36f,.92f),SX,.16f,.16f,gilt,Surface.Plasma));
            H(s.Light($"Eye light {side}",P(1.76f,side*.38f,.92f),.34f,light,Surface.Spark,.9f));
            H(s.Limb($"Antenna {side}",P(1.6f,side*.3f,.98f),P(2,side*.7f,1.22f),.05f,limbs,Surface.Runestone)).Lavish=true;
            H(s.Ovoid($"Club {side}",P(2.02f,side*.72f,1.24f),SX,.12f,.2f,hornTint,Surface.Runestone)).Lavish=true;
        }
        var shadow=B(s.Floor("Shadow",P(0,0,.04f),4.4f,Rgb(.02f,.02f,.04f),Surface.Veil,.6f));
        shadow.Blend=Blend.Alpha;
        for(int i=0;i<3;i++){
            var dust=s.Light($"Run dust {i}",new(far*(-.75f+.5f*i),i==1?.4f:-.3f,.4f),2.2f,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
            dust.Blend=Blend.Alpha;Brief(dust,run+.12f*i,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i==1;
        }
        Brief(s.Streak("Ram",new(-far,0,.9f),new(far*.5f,0,.9f),1.6f,light,.8f),land-.2f,.28f,.5f);
        s.Lasts(land+1.22f);
        // The ground it digs back into opens ahead of it and outlasts it.
        var burrow=c.Stage(hit+.36f,c.Centre+across*(c.Spread+1.3f),Heading(across),size);
        Ground(burrow,Vector3.Zero,3.4f,main,light,false,1);
        burrow.Lasts(1);

        var ground=c.Stage(hit,c.Centre,Heading(across),c.Spread/3.2f);
        Fissures(ground,main,light);
        ground.Lasts(1.2f);
        foreach(int m in c.Marks){
            var blow=c.Stage(hit,Places[m],Heading(across));
            Brief(blow.Light("Ram hit",new(0,0,1),2.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),-.02f,.24f,.3f);
            Brief(blow.Streak("Shove",new(-1,0,.9f),new(1.2f,0,1),.9f,light,.85f),0,.22f,.5f);
            // The hook: the horn rips upward under each foe.
            Brief(blow.Streak("Hook",new(-.2f,0,.3f),new(.3f,0,2.8f),1,main,.9f),.2f,.26f,.5f);
            Brief(blow.Light("Hook hit",new(0,0,1.4f),2.4f,light,Surface.Starburst,.9f),.19f,.24f,.3f);
            Brief(blow.Floor("Jolt",new(0,0,.14f),3,main,Surface.Wave,.85f),.2f,.4f,.15f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var chip=blow.Add($"Chip {i}",Shape.BevelBlock,default,.24f,.18f,plate,Surface.Runestone,new(i*50,25,i*80));
                Arc(chip,new(0,0,.4f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.12f),1.2f,8);
                Brief(chip,.2f+.02f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            blow.Lasts(.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,40,true);
        Quake(c,born+.02f,.07f,.3f);Quake(c,born+run,.06f,.2f);Quake(c,hit+.2f,.12f,.25f);
        return hit;
    }

    // ── Sand Scarab · Burrow · sand pit ──────────────────────────────────────
    // The floor under the enemy line turns to a funnel of sliding sand, rimmed
    // with spoil, its grains streaming to a dark throat. On the hit a pair of
    // curved mandibles snaps up out of the throat and sand spouts under every foe.
    float SculptSandScarab(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sand=Rgb(.8f,.66f,.42f),dune=Rgb(.62f,.5f,.3f),deep=Rgb(.34f,.26f,.15f),chitin=Rgb(.36f,.21f,.09f),tooth=Rgb(.72f,.6f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),land=hit-born;
        c.Beats(formed:born+.5f,act:hit-.1f,settle:hit+.1f,end:hit+1.2f);
        float wide=c.Spread*.95f;
        var s=c.Stage(born,c.Centre,Heading(c.Line));
        // Painted floor: sand, a shaded slope, the whirl of sliding grains and the throat.
        var bed=s.Floor("Sand",new(0,0,.045f),wide*2.5f,sand,Surface.Stud,.85f);
        bed.Blend=Blend.Alpha;bed.FadeIn=.25f;bed.GrowFrom=.2f;bed.Duration=.4f;
        var slope=s.Floor("Slope",new(0,0,.055f),wide*1.7f,deep,Surface.Veil,.7f);
        slope.Blend=Blend.Alpha;slope.FadeIn=.3f;slope.GrowFrom=.2f;slope.Duration=.45f;
        var slide=s.Floor("Slide",new(0,0,.065f),wide*2.3f,Colors.White.Lerp(sand,.5f),Surface.Accretion,.55f);
        slide.FadeIn=.3f;slide.SpinDegreesPerSecond=-110;slide.GrowFrom=.2f;slide.Duration=.45f;
        var inner=s.Floor("Inner slide",new(0,0,.07f),wide*1.3f,sand,Surface.Accretion,.5f);
        inner.FadeIn=.35f;inner.SpinDegreesPerSecond=-190;inner.Lavish=true;
        var throat=s.Floor("Throat",new(0,0,.075f),wide*.75f,Rgb(.03f,.02f,.01f),Surface.Veil,.95f);
        throat.Blend=Blend.Alpha;throat.FadeIn=.4f;
        Brief(s.Floor("Give way",new(0,0,.1f),wide*2.6f,main,Surface.Wave,.85f),0,.6f,.15f);
        var heat=s.Floor("Pit light",new(0,0,.08f),wide*.9f,main*.6f,Surface.Stud,.4f);
        heat.FadeIn=.5f;
        // The rim: spoil heaped up round the lip, sinking back at the end.
        var lip=s.Hub("Lip",default);
        lip.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*.8f]);
        lip.PathAt.AddRange([0,land+.7f,land+1]);
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12+.13f*(i%3),far=wide*(1.04f+.05f*(i%2));
            var heap=On(s.Ovoid($"Spoil {i}",new(far*MathF.Cos(a),far*MathF.Sin(a),.06f),SZ,.9f+.2f*(i%3),.42f+.08f*(i%2),i%2==0?sand:dune,Surface.Runestone),lip);
            Sprout(heap,.03f*i,.22f,.1f);
            heap.Lavish=i%4==3;
        }
        for(int k=0;k<2;k++){
            // Terraces where the slope has slumped.
            var step=On(s.Add($"Terrace {k}",Shape.Torus,new(0,0,.05f-.01f*k),wide*(1.4f-.5f*k),wide*(1.4f-.5f*k),dune,Surface.Runestone),lip);
            step.Thickness=.06f;step.Segments=28;Sprout(step,.12f+.1f*k,.3f,.2f);
        }
        // Grains run down the slope in a spiral, over and over.
        for(int i=0;i<14;i++){
            float phase=i/14f,start=i*2.399963f,speed=.85f+.1f*(i%3);
            var grain=s.Ovoid($"Grain {i}",default,SZ,.16f+.04f*(i%3),.1f,i%2==0?sand:tooth,Surface.Runestone);
            grain.Segments=8;grain.StartAt=.3f+.02f*i;grain.FadeIn=.1f;grain.Lavish=i%2==1;
            grain.Animate=(node,tick)=>{
                float fall=(phase+tick*speed)%1;
                float r=wide*(1-.86f*fall),a=start+fall*4.4f;
                node.Node.Position=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.1f);
            };
        }
        // The mandibles wait under the throat and come up shut on the hit.
        for(int side=-1;side<=1;side+=2){
            var root=new Vector3(0,side*.5f,0);
            var jaw=s.Hub($"Mandible {side}",root);
            jaw.Path.AddRange([root-SZ*4.4f,root-SZ*4.4f,root,root,root-SZ*4.6f]);
            jaw.PathAt.AddRange([0,land-.1f,land-.01f,land+.5f,land+.86f]);
            jaw.Hinge=SX;
            float open=-side*34;
            jaw.Turn.AddRange([(0,open),(land-.03f,open),(land+.02f,side*5),(land+.09f,0),(land+.45f,0),(land+.6f,open)]);
            jaw.Scale=Math.Clamp(wide/2.6f,.9f,1.35f);
            Vector3[] curve=[new(0,side*.5f,-.2f),new(0,side*1.25f,.7f),new(0,side*1.45f,1.6f),new(0,side*1.02f,2.4f),new(0,side*.3f,2.9f)];
            for(int j=1;j<curve.Length;j++){
                On(s.Limb($"Mandible {side}/{j}",curve[j-1],curve[j],.52f-.09f*j,chitin,Surface.Ivory,kind:j==curve.Length-1?Shape.Cone:Shape.Cylinder),jaw);
                if(j==curve.Length-1)continue;
                On(s.Ovoid($"Joint {side}/{j}",curve[j],SZ,.5f-.09f*j,.5f-.09f*j,chitin,Surface.Ivory),jaw);
                // Teeth along the inner curve.
                var bite=curve[j].Lerp(curve[j+1],.4f);
                On(s.Limb($"Tooth {side}/{j}",bite,bite+new Vector3(0,-side*.42f,-.06f),.17f,tooth,Surface.Ivory,kind:Shape.Cone),jaw).Segments=6;
            }
            On(s.Limb($"Edge {side}",curve[3],curve[4],.24f,main,Surface.Plasma,.5f,Shape.Cone),jaw);
            On(s.Light($"Tip {side}",curve[4],.8f,light,Surface.Spark,.9f),jaw);
            var spray=s.Light($"Throat spray {side}",new(0,side*.5f,.6f),2.6f,sand,Surface.Smoke,.6f);
            spray.Blend=Blend.Alpha;Brief(spray,land-.08f,.7f,.4f);spray.Travel=SZ*1.5f;
        }
        Brief(s.Light("Bite",new(0,0,2.4f),4,Colors.White.Lerp(light,.4f),Surface.Starburst,1),land-.01f,.26f,.3f);
        Brief(s.Floor("Lurch",new(0,0,.12f),wide*2.8f,light,Surface.Wave,.9f),land,.5f,.12f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var clod=s.Ovoid($"Thrown sand {i}",default,SZ,.26f,.2f,i%2==0?sand:dune,Surface.Runestone);
            clod.Segments=8;
            Arc(clod,new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.3f),new(wide*.8f*MathF.Cos(a),wide*.8f*MathF.Sin(a),.1f),1.6f+.3f*(i%3),8);
            Brief(clod,land-.04f+.01f*i,.6f);clod.Lavish=i%2==1;
        }
        s.Lasts(land+1.15f);

        // Sand spouts under each foe.
        foreach(int m in c.Marks){
            var spout=c.Stage(hit,Places[m]);
            Brief(spout.Floor("Sink",new(0,0,.09f),2.6f,light,Surface.Wave,.85f),0,.45f,.15f);
            Brief(spout.Light("Spout light",new(0,0,.9f),2.4f,light,Surface.Starburst,.9f),-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                var plume=spout.Light($"Plume {i}",new(0,0,.4f+.5f*i),1.6f+.3f*i,i==1?dune:sand,Surface.Smoke,.65f);
                plume.Blend=Blend.Alpha;Brief(plume,.03f*i,.6f,.4f);plume.Travel=SZ*(1.3f+.3f*i);plume.Lavish=i==2;
            }
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.4f;
                var grit=spout.Ovoid($"Grit {i}",default,SZ,.15f,.12f,i%2==0?sand:tooth,Surface.Runestone);
                grit.Segments=8;
                Arc(grit,new(0,0,.2f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),1.5f+.25f*(i%3),8);
                Brief(grit,.01f*i,.55f);grit.Lavish=i>2;
            }
            spout.Lasts(.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.5f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.7f,34,true);
        Quake(c,born+.05f,.05f,.5f);
        return hit-.1f;
    }

    // ── Swarm Gladiator · Glass crescent · mantis arms ───────────────────────
    // Two raptorial forelegs push up through the floor behind the victim as the
    // gladiator closes, unfold high over it from either side and come down
    // together on the hit. They rear and scissor shut twice more.
    float SculptSwarmGladiator(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color chitin=Rgb(.24f,.66f,.4f),deep=Rgb(.12f,.4f,.26f),joint=Rgb(.5f,.82f,.5f),spine=Rgb(.86f,.92f,.7f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),land=hit-born;
        c.Beats(formed:hit-.2f,act:hit-.07f,settle:hit+.48f,end:hit+1.3f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2.1f,1,1.1f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            // Both arms root in one patch of broken ground behind the victim and reach over it.
            Ground(s,new(1.5f,0,0),3,main,light,false,land+1.25f);
            for(int side=-1;side<=1;side+=2){
                var foot=new Vector3(1.5f,side*.95f,0);
                var arm=s.Hub($"Arm {side}",foot);
                arm.Path.AddRange([foot-SZ*3.7f,foot,foot,foot-SZ*3.9f]);
                arm.PathAt.AddRange([0,.2f,land+.78f,land+1.1f]);
                Piece A(Piece piece){On(piece,arm);return piece;}
                var elbowAt=new Vector3(.3f,side*1.7f,2.3f);
                A(s.Ovoid($"Coxa {side}",foot+SZ*.15f,SZ,.7f,.6f,deep,Surface.Ivory));
                A(s.Limb($"Femur {side}",foot+SZ*.1f,elbowAt,.46f,chitin,Surface.Ivory));
                A(s.Limb($"Femur sheen {side}",foot+SZ*.1f,elbowAt,.52f,light,Surface.Plasma,.22f)).UvScroll=new(0,.3f);
                for(int k=0;k<3;k++){
                    var at=(foot+SZ*.1f).Lerp(elbowAt,.3f+.22f*k);
                    var band=A(s.Add($"Band {side}/{k}",Shape.Torus,at,.5f,.5f,deep,Surface.Runestone,Aim(elbowAt-foot)));
                    band.Thickness=.14f;band.Segments=12;band.Lavish=k==1;
                    A(s.Limb($"Femur spine {side}/{k}",at,at+new Vector3(-.26f,-side*.2f,.06f),.11f,spine,Surface.Ivory,kind:Shape.Cone)).Segments=5;
                }
                // The tibia is authored shut on the victim and turns about the elbow.
                var elbow=A(s.Hub($"Elbow {side}",elbowAt));
                elbow.Hinge=SX;
                float fold=side*41,cock=side*236,shut=side*360,rear=side*286;
                elbow.Turn.AddRange([(0,fold),(.2f,fold),(.42f,cock),(land-.07f,cock),(land,shut+side*2),(land+.05f,shut),
                    (land+.13f,rear),(land+.2f,shut+side*2),(land+.25f,shut),(land+.33f,rear),(land+.4f,shut+side*2),(land+.45f,shut)]);
                Piece E(Piece piece){On(piece,elbow);return piece;}
                var tipAt=new Vector3(.3f,side*.5f,1.15f);
                var along=(tipAt-elbowAt).Normalized();
                // The toothed face leads the stroke.
                var face=new Vector3(0,-along.Z,along.Y)*side;
                E(s.Ovoid($"Knee {side}",elbowAt,SX,.5f,.5f,joint,Surface.Ivory));
                E(s.Limb($"Tibia {side}",elbowAt,tipAt,.32f,chitin,Surface.Ivory));
                E(s.Limb($"Tibia sheen {side}",elbowAt,tipAt,.38f,light,Surface.Plasma,.22f));
                E(s.Streak($"Keen {side}",elbowAt+face*.2f,tipAt+face*.2f,.5f,light,.55f));
                for(int k=0;k<6;k++){
                    var at=elbowAt.Lerp(tipAt,.16f+.14f*k)+face*.12f;
                    var saw=E(s.Limb($"Serration {side}/{k}",at,at+face*(.3f-.02f*k)+along*.08f,.13f,spine,Surface.Ivory,kind:Shape.Cone));
                    saw.Segments=5;saw.Lavish=k%2==1;
                }
                var hook=tipAt+along*.34f+face*.3f;
                E(s.Limb($"Claw {side}",tipAt,hook,.22f,spine,Surface.Ivory,kind:Shape.Cone)).Segments=6;
                E(s.Limb($"Claw light {side}",tipAt,hook,.28f,main,Surface.Plasma,.45f,Shape.Cone)).Segments=6;
                E(s.Light($"Claw tip {side}",hook,.6f,light,Surface.Spark,.9f));
            }
            var shadow=s.Floor("Shadow",new(0,0,.05f),3,Rgb(.02f,.03f,.03f),Surface.Veil,.6f);
            shadow.Blend=Blend.Alpha;shadow.FadeIn=.3f;
            // Three strokes: the hit, then two more as the arms rear and close again.
            for(int beat=0;beat<3;beat++){
                float when=land+.2f*beat;
                for(int side=-1;side<=1;side+=2)
                    Brief(s.Streak($"Scissor {beat}/{side}",new(.3f,side*1.5f,3),new(.3f,-side*.5f,1),.7f,side<0?main:light,.9f),when-.06f,.16f,.5f);
                Brief(s.Light($"Shear {beat}",new(0,0,1.2f),3-.3f*beat,Colors.White.Lerp(light,.4f),Surface.Starburst,1),when-.02f,.22f,.3f);
                Brief(s.Floor($"Ring {beat}",new(0,0,.12f),3.2f,main,Surface.Wave,.85f),when,.4f,.15f).Lavish=beat>0;
                for(int i=0;i<4;i++){
                    float a=i*MathF.Tau/4+beat;
                    var shard=s.Add($"Glass {beat}/{i}",Shape.FacetedBlade,default,.16f,.44f,joint,Surface.Runestone,new(i*50,40,i*70));
                    Arc(shard,new(0,0,1.2f),new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.15f),.7f,8);
                    Brief(shard,when+.01f*i,.42f);shard.SwingDegrees=320;shard.Lavish=beat>0||i>1;
                }
            }
            s.Lasts(land+1.28f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,4);
        Scatter(fx,c.Pal,Up*.8f,0,.6f,24);
        Quake(c,born+.02f,.06f,.2f);
        // The second and third strokes land after the hit and carry their own jolt.
        Quake(c,hit+.2f,.08f,.18f);Quake(c,hit+.4f,.08f,.18f);
        return hit;
    }

    // ── Hive Oracle · Hundred eyes · eyes ────────────────────────────────────
    // Eyes on stalks push up in a ring round the enemy line, drowsing and
    // blinking, looking anywhere. One by one they turn inward. On the hit every
    // lid snaps wide and a band closes over each foe's voice.
    float SculptHiveOracle(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stalk=Rgb(.42f,.26f,.4f),knot=Rgb(.3f,.18f,.3f),white=Rgb(.9f,.88f,.8f),lidTint=Rgb(.5f,.3f,.44f),iris=Rgb(.95f,.68f,.12f),pupil=Rgb(.04f,.02f,.05f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),land=hit-born;
        c.Beats(formed:born+.84f,act:hit-.1f,settle:hit+.1f,end:hit+1.15f);
        float wide=c.Spread;
        var s=c.Stage(born,c.Centre,Heading(c.Line));
        Ground(s,Vector3.Zero,wide*1.5f,main,light,false,land+1.15f);
        const int count=9;
        for(int i=0;i<count;i++){
            float a=i*MathF.Tau/count+.2f,far=wide*(.98f+.07f*(i%3)),tall=1.6f+.45f*(i%3),late=.035f*i;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*far;
            var stem=s.Hub($"Stalk {i}",foot);
            stem.Path.AddRange([foot-SZ*(tall+1),foot-SZ*(tall+1),foot,foot,foot-SZ*(tall+1.2f)]);
            stem.PathAt.AddRange([0,.02f+late,.3f+late,land+.6f,land+.92f]);
            // The stalk sways as it stands.
            float sway=i*1.7f;
            stem.Hinge=tangent;
            stem.Turn.AddRange([(0,0),(.4f+late,5),(.65f+late,-4),(.9f+late,3),(land+.3f,-2)]);
            stem.Animate=(node,tick)=>node.Node.Position+=tangent*(.04f*MathF.Sin(tick*3.1f+sway));
            Vector3 K(float f)=>foot+SZ*(tall*f)+radial*(.16f*MathF.Sin(f*MathF.PI))+tangent*(.1f*MathF.Sin(f*6+i));
            for(int j=0;j<3;j++){
                On(s.Limb($"Stem {i}/{j}",K(j/3f),K((j+1)/3f),.2f-.035f*j,stalk,Surface.Plasma),stem);
                if(j>0)On(s.Ovoid($"Node {i}/{j}",K(j/3f),SZ,.22f-.03f*j,.2f,knot,Surface.Runestone),stem).Lavish=j==2;
            }
            // The eye turns on its stalk: away at first, then in to stare.
            var orb=K(1)+SZ*.26f;
            var gaze=On(s.Hub($"Gaze {i}",orb),stem);
            gaze.Hinge=SZ;
            float astray=(i%2==0?1:-1)*(80+20*(i%3)),turn=.6f+.03f*i;
            gaze.Turn.AddRange([(0,astray),(turn,astray),(turn+.16f,0)]);
            Piece G(Piece piece){On(piece,gaze);return piece;}
            G(s.Ovoid($"Eye {i}",orb,SZ,.62f,.62f,white,Surface.Ivory));
            G(s.Ovoid($"Socket {i}",orb+radial*.12f,radial,.6f,.5f,knot,Surface.Runestone));
            var seeing=orb-radial*.315f;
            var dark=G(K5Card(s,$"Pupil {i}",orb-radial*.3f,tangent,SZ,.34f,.34f,pupil,Surface.Stud));
            dark.Kind=Shape.Disc;
            var ring=G(K5Card(s,$"Iris {i}",seeing,tangent,SZ,.56f,.56f,iris,Surface.Iris));
            ring.Kind=Shape.Disc;
            var lit=G(K5Card(s,$"Iris light {i}",orb-radial*.325f,tangent,SZ,.6f,.6f,main,Surface.Iris,.6f));
            lit.Kind=Shape.Disc;lit.StartAt=turn+.16f;lit.FadeIn=.2f;
            // Two lids, authored shut. Barely open while it drowses, a blink, a stare, then wide on the hit.
            for(int lid=-1;lid<=1;lid+=2){
                var cover=On(s.Hub($"Lid {i}/{lid}",orb),gaze);
                cover.Hinge=tangent;
                float blink=.48f+.05f*(i%4);
                cover.Turn.AddRange([(0,lid*30),(blink,lid*30),(blink+.05f,lid*4),(blink+.1f,lid*30),(turn+.16f,lid*46),(land-.04f,lid*46),(land,lid*80),(land+.5f,lid*76)]);
                var lean=(-radial+SZ*(.8f*lid)).Normalized();
                On(s.Ovoid($"Lid {i}/{lid}",orb-radial*.15f+SZ*(.14f*lid),lean,.68f,.34f,lidTint,Surface.Ivory),cover);
                if(lid<0)continue;
                for(int k=-1;k<=1;k++){
                    var lash=orb-radial*.3f+SZ*.2f+tangent*(.16f*k);
                    On(s.Limb($"Lash {i}/{k}",lash,lash+new Vector3(-radial.X*.14f,-radial.Y*.14f,.16f)+tangent*(.05f*k),.05f,knot,Surface.Runestone,kind:Shape.Cone),cover).Lavish=true;
                }
            }
            // The stare itself: a line of light to the middle of the line on the hit.
            Brief(s.Streak($"Stare {i}",K(1)+SZ*.26f-radial*.3f,new Vector3(0,0,1.1f)+radial*.4f,.34f,i%2==0?light:main,.8f),land-.04f,.26f,.5f).Lavish=i%3==2;
            Brief(s.Light($"Glint {i}",K(1)+SZ*.26f-radial*.34f,1.1f,light,Surface.Starburst,.95f),land-.03f,.24f,.3f).Lavish=i%2==1;
        }
        Brief(s.Floor("Hundred eyes",new(0,0,.1f),wide*2.2f,main,Surface.Iris,.8f),land-.02f,.8f,.4f).SpinDegreesPerSecond=30;
        Brief(s.Light("Stare meet",new(0,0,1.1f),3.4f,light,Surface.Starburst,.95f),land-.02f,.3f,.3f);
        s.Lasts(land+1.15f);

        // The silence: a band draws shut at each foe's head and a mark settles under it.
        foreach(int m in c.Marks){
            float crown=Math.Max(1.2f,bodies[m]*.86f);
            var hush=c.Stage(hit-.14f,Places[m],Heading(c.Line));
            var band=hush.Add("Band",Shape.Torus,new(0,0,crown),1.1f,1.1f,main,Surface.Plain,default,.85f);
            band.Thickness=.07f;band.Segments=24;
            band.Sizes.AddRange([(0,2.4f),(.14f,1),(.6f,1)]);
            Brief(band,0,.75f);band.FadeIn=.06f;
            var inner=hush.Add("Inner band",Shape.Torus,new(0,0,crown),.9f,.9f,light,Surface.Plain,default,.7f);
            inner.Thickness=.05f;inner.Segments=24;
            inner.Sizes.AddRange([(0,2.6f),(.14f,1),(.6f,1)]);
            Brief(inner,.02f,.7f);inner.Lavish=true;
            Brief(hush.Streak("Bar",new(0,-.6f,crown),new(0,.6f,crown),.3f,light,.9f),.13f,.5f,.6f);
            Brief(hush.Light("Hushed",new(0,0,crown),2.2f,light,Surface.Starburst,.9f),.12f,.24f,.3f);
            var seal=Brief(hush.Floor("Seal",new(0,0,.1f),3,main,Surface.Web,.85f),.14f,.85f,.3f);
            seal.SpinDegreesPerSecond=-40;
            Brief(hush.Floor("Seal ring",new(0,0,.13f),3.4f,light,Surface.Wave,.8f),.14f,.45f,.15f).Lavish=true;
            hush.Lasts(1);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.35f,4);
        Quake(c,born+.03f,.04f,.3f);
        return hit-.15f;
    }

    // ── Winged Battleguard · Amber blades · amber drop ───────────────────────
    // A huge drop of amber gathers over the enemy line as the battleguard
    // closes, a dark fleck caught inside it. It falls on the hit, splashes, and
    // sets into spikes round every foe, which shatter for the second blow.
    float SculptWingedBattleguard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(.95f,.6f,.1f),honey=Rgb(1,.78f,.3f),resin=Rgb(.66f,.36f,.06f),fleck=Rgb(.08f,.05f,.03f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.7f),fall=hit-.1f-born,land=hit-born;
        c.Beats(formed:hit-.3f,act:hit-.1f,settle:hit+.28f,end:hit+1.25f);
        float size=Math.Clamp(c.Spread/2.8f,1,1.35f);
        const float crack=.2f;
        var s=c.Stage(born,c.Centre,Heading(c.Line));
        // The floor darkens and warms where it will land.
        var shadow=s.Floor("Shadow",new(0,0,.05f),3.4f*size,Rgb(.04f,.02f,0),Surface.Veil,.75f);
        shadow.Blend=Blend.Alpha;shadow.FadeIn=.2f;shadow.GrowFrom=.3f;shadow.Duration=fall;
        var warm=s.Floor("Warm floor",new(0,0,.06f),3*size,amber*.5f,Surface.Stud,.4f);
        warm.FadeIn=.25f;warm.GrowFrom=.3f;warm.Duration=fall;
        var high=new Vector3(0,0,3.1f);
        var rest=new Vector3(0,0,.9f);
        var drop=s.Hub("Drop",high);
        drop.Path.AddRange([high,high-SZ*.2f,rest]);drop.PathAt.AddRange([0,fall,land]);
        drop.Sizes.AddRange([(0,.08f),(.3f,1),(fall,1.04f)]);
        // It trembles on its thread before it lets go.
        drop.Animate=(node,tick)=>{if(tick<fall)node.Node.Position+=SZ*(.04f*MathF.Sin(tick*9));};
        Piece D(Piece piece){On(piece,drop);K5Until(piece,land+.03f);piece.FadeOut=0;return piece;}
        var body=D(s.Ovoid("Amber",high,SZ,1.7f,2,amber,Surface.Plasma));
        body.Blend=Blend.Alpha;body.Alpha=.55f;body.UvScroll=new(.03f,.05f);
        var core=D(s.Ovoid("Heart of amber",high-SZ*.15f,SZ,1.25f,1.4f,resin,Surface.Plasma));
        core.Blend=Blend.Alpha;core.Alpha=.5f;
        var neck=D(s.Limb("Taper",high+SZ*.55f,high+SZ*1.6f,1.05f,amber,Surface.Plasma,kind:Shape.Cone));
        neck.Blend=Blend.Alpha;neck.Alpha=.55f;
        var thread=s.Limb("Thread",high+SZ*1.5f,high+SZ*2.1f,.1f,honey,Surface.Plasma);
        thread.Blend=Blend.Alpha;thread.Alpha=.6f;thread.StartAt=.05f;K5Until(thread,fall);thread.FadeOut=.05f;
        D(s.Ovoid("Glow",high,SZ,1.8f,2.1f,main,Surface.Plasma,.22f)).UvScroll=new(.1f,.06f);
        D(s.Light("Highlight",high+new Vector3(-.3f,-.35f,.5f),.9f,Colors.White,Surface.Spark,.8f));
        D(s.Light("Low light",high-SZ*.6f,1.6f,honey,Surface.Corona,.5f));
        // The fleck: something small that was caught long ago.
        D(s.Ovoid("Fleck body",high+new Vector3(0,.05f,-.1f),new(1,.2f,.3f),.2f,.5f,fleck,Surface.Runestone));
        D(s.Ovoid("Fleck head",high+new Vector3(.26f,.1f,0),SX,.14f,.16f,fleck,Surface.Runestone));
        for(int side=-1;side<=1;side+=2){
            var veil=D(K5Card(s,$"Fleck wing {side}",high+new Vector3(-.1f,.05f+side*.2f,.06f),new(-1,side*.8f,.2f),SZ,.5f,.24f,honey,Surface.Feather));
            veil.Lavish=side>0;
            for(int k=0;k<2;k++)
                D(s.Limb($"Fleck leg {side}/{k}",high+new Vector3(.1f-.2f*k,.05f,-.16f),high+new Vector3(.16f-.24f*k,.05f+side*.2f,-.36f),.03f,fleck,Surface.Runestone)).Lavish=true;
        }
        Brief(s.Streak("Fall",high+SZ*1.2f,rest,1.4f,honey,.8f),fall,.14f,.6f);
        // The splash: a crown of tongues, a spreading pool and thrown beads.
        Brief(s.Light("Splash",new(0,0,.7f),5*size,Colors.White.Lerp(honey,.5f),Surface.Starburst,1),land-.02f,.3f,.3f);
        var pool=s.Floor("Pool",new(0,0,.07f),4.6f*size,amber,Surface.Stud,.7f);
        pool.Blend=Blend.Alpha;Brief(pool,land,1.1f,.2f);pool.FadeOut=.4f;
        Brief(s.Floor("Pool light",new(0,0,.09f),4.8f*size,honey,Surface.Fracture,.9f),land,.9f,.3f);
        Brief(s.Floor("Ripple",new(0,0,.12f),5.6f*size,main,Surface.Wave,.9f),land,.5f,.12f);
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10,far=1.1f*size;
            var foot=new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),0);
            var tongue=s.Limb($"Tongue {i}",foot,foot+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.9f+.25f*(i%3)),.34f,i%2==0?amber:honey,Surface.Plasma,kind:Shape.Cone);
            tongue.Blend=Blend.Alpha;tongue.Alpha=.7f;tongue.Segments=7;
            // Each tongue stands for the first blow and is gone with the second.
            tongue.StartAt=land;tongue.Sizes.AddRange([(0,.1f),(.08f,1)]);K5Until(tongue,land+crack);tongue.FadeOut=.05f;
            tongue.Lavish=i%2==1;
        }
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.3f,far=(1.9f+.4f*(i%3))*size;
            var bead=s.Ovoid($"Bead {i}",default,SZ,.24f,.3f,honey,Surface.Plasma);
            bead.Blend=Blend.Alpha;bead.Alpha=.75f;bead.Segments=8;
            Arc(bead,new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.5f),new(far*MathF.Cos(a),far*MathF.Sin(a),.1f),1.3f+.3f*(i%3),8);
            Brief(bead,land+.01f*i,.5f);bead.Lavish=i%2==1;
        }
        s.Lasts(land+1.2f);

        // Round every foe the amber sets into spikes, then shatters.
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2.1f,.9f,1.3f);
            var set=c.Stage(hit,Places[m],Heading(c.Line),girth);
            var puddle=set.Floor("Puddle",new(0,0,.06f),3,amber,Surface.Stud,.65f);
            puddle.Blend=Blend.Alpha;Brief(puddle,0,1.1f,.3f);puddle.FadeOut=.4f;
            Brief(set.Light("Set",new(0,0,.9f),2.6f,Colors.White.Lerp(honey,.5f),Surface.Starburst,.95f),-.02f,.24f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.4f,far=.82f;
                var foot=new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),-.1f);
                var tip=foot+new Vector3(.34f*MathF.Cos(a),.34f*MathF.Sin(a),1.25f+.3f*(i%3));
                var spike=set.Limb($"Spike {i}",foot,tip,.42f,i%2==0?amber:resin,Surface.Plasma,kind:Shape.Cone);
                spike.Segments=6;spike.StartAt=.01f*i;
                var shell=set.Limb($"Spike glass {i}",foot,tip,.52f,honey,Surface.Plasma,kind:Shape.Cone);
                shell.Blend=Blend.Alpha;shell.Alpha=.5f;shell.Segments=6;shell.StartAt=.01f*i;
                shell.Lavish=i%2==1;
                var glint=set.Light($"Spike light {i}",tip,.5f,light,Surface.Spark,.9f);
                glint.StartAt=.06f;glint.Lavish=i%2==1;
                // Each spike shoots up on the first blow and is gone at the crack.
                foreach(var part in new[]{spike,shell,glint}){
                    part.Sizes.AddRange([(0,.1f),(.07f,1)]);
                    K5Until(part,crack);part.FadeOut=0;
                }
            }
            Brief(set.Light("Shatter",new(0,0,1),3,Colors.White.Lerp(light,.4f),Surface.Starburst,1),crack-.02f,.26f,.3f);
            Brief(set.Floor("Shatter ring",new(0,0,.13f),3.6f,main,Surface.Wave,.9f),crack,.45f,.15f);
            Brief(set.Floor("Crazing",new(0,0,.1f),3,honey,Surface.Fracture,1),crack,.7f);
            for(int i=0;i<10;i++){
                float a=i*2.399963f,far=1.2f+.4f*(i%3);
                var shard=set.Add($"Shard {i}",Shape.FacetedBlade,default,.18f,.5f+.1f*(i%3),i%2==0?amber:honey,Surface.Plasma,new(i*40,35,i*70));
                shard.Blend=Blend.Alpha;shard.Alpha=.8f;
                Arc(shard,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.7f+.2f*(i%3)),new(far*MathF.Cos(a),far*MathF.Sin(a),.12f),.8f+.3f*(i%3),8);
                Brief(shard,crack+.008f*i,.5f+.05f*(i%3));shard.SwingDegrees=340;shard.Lavish=i>4;
            }
            set.Lasts(1.15f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,40,true);
        // The shatter is the second blow, after the hit.
        Quake(c,hit+crack,.12f,.25f);
        return hit;
    }
}
