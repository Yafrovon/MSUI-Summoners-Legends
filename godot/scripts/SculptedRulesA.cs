using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Alternate signatures shared by rule: every family and element that has the
// rule casts the same piece. The subject keeps its own colours and only its
// light takes the caster's palette. Times are 1x turn seconds.
//   Execute    a guillotine rises around the victim and its blade falls on the hit
//   Ambush     a thicket springs up, eyes open in it and two thorned boughs lash out
//   DrainLife  a great bat swoops the enemy line and carries their life back
//   Snare      a weighted net is thrown, opens over the line and drops on it
//   Prison     stocks rise around each foe and the upper board slams shut
public partial class Valley
{
    static Sculptor[] RulesATable()=>[
        new("rule:Execute","guillotine",(v,c)=>v.SculptExecute(c),.24f,CastMode.Close),
        new("rule:Ambush","thicket",(v,c)=>v.SculptAmbush(c),.16f,CastMode.Close),
        new("rule:DrainLife","bat",(v,c)=>v.SculptDrainLife(c),.14f),
        new("rule:Snare","net",(v,c)=>v.SculptSnare(c),.08f),
        new("rule:Prison","stocks",(v,c)=>v.SculptPrison(c),.16f)];

    // Euler for a part whose own X runs along one direction and whose own Z runs along another.
    static Vector3 RulesAPose(Vector3 along,Vector3 up)
    {
        var x=along.Normalized();
        var z=up-up.Dot(x)*x;
        if(z.LengthSquared()<.0001f){z=(MathF.Abs(x.Z)>.9f?SX:SZ);z-=z.Dot(x)*x;}
        z=z.Normalized();
        var y=z.Cross(x);
        return new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    }
    // A square-hewn beam between two points.
    static Piece RulesABeam(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Surface surface=Surface.Bark)
    {
        var d=b-a;
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,d.Length(),section,tint,surface,RulesAPose(d,MathF.Abs(d.Normalized().Z)>.9f?SX:SZ));
    }
    // A flat card. Its width runs across and the top of its artwork points up.
    static Piece RulesACard(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null)
        =>s.Add(name,Shape.Rect,centre,w,h,tint,surface,RulesAPose(across,up),glow);

    // ── Execute · guillotine ─────────────────────────────────────────────────
    // A timber frame climbs out of cracked ground around the victim. The
    // weighted blade hangs at the top for a beat, the rope goes and it falls on
    // the hit. Stark, not gory: a hard flash, a cleft in the floor and splinters.
    float SculptExecute(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.46f,.33f,.2f),old=Rgb(.3f,.21f,.13f),iron=Rgb(.2f,.2f,.24f),steel=Rgb(.6f,.64f,.7f),hemp=Rgb(.68f,.58f,.38f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),drop=hit-.11f-born,land=hit-born;
        c.Beats(formed:born+.5f,act:hit-.11f,settle:hit+.1f,end:hit+1.3f);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line),Math.Clamp(bodies[m]/2.1f,1,1.5f));
            Ground(s,Vector3.Zero,3.2f,main,light,false,land+1.25f);
            var rise=s.Hub("Rise",default);
            rise.Path.AddRange([-SZ*4.9f,Vector3.Zero,Vector3.Zero,-SZ*5.1f]);
            rise.PathAt.AddRange([.04f,.42f,land+.6f,land+.96f]);
            Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
            const float half=1.08f,top=4.3f;
            for(int side=-1;side<=1;side+=2){
                float y=side*half;
                R(RulesABeam(s,$"Upright {side}",new(0,y,0),new(0,y,top),.32f,timber));
                // The iron runner the blade rides in.
                R(RulesABeam(s,$"Runner {side}",new(0,y-side*.18f,.6f),new(0,y-side*.18f,top-.3f),.07f,iron,Surface.Runestone),.03f);
                R(RulesABeam(s,$"Sill {side}",new(-.95f,y,.16f),new(.95f,y,.16f),.3f,old));
                for(int brace=-1;brace<=1;brace+=2)
                    R(s.Limb($"Brace {side}/{brace}",new(brace*.85f,y,.3f),new(brace*.08f,y,1.45f),.15f,old,Surface.Bark),.05f);
                R(RulesABeam(s,$"Bracket {side}",new(0,y,top-.56f),new(0,y,top-.2f),.4f,iron,Surface.Runestone),.06f);
                R(RulesABeam(s,$"Shoe {side}",new(0,y,.3f),new(0,y,.62f),.4f,iron,Surface.Runestone),.06f);
                for(int k=0;k<3;k++)
                    R(s.Ovoid($"Bolt {side}/{k}",new(.21f,y,k==0?.46f:top-.48f+.2f*(k-1)),SX,.1f,.1f,steel,Surface.Runestone),.08f);
                // The lunette: two half boards on each side that close on the victim.
                for(int row=0;row<2;row++)
                    R(RulesABeam(s,$"Lunette {side}/{row}",new(0,side*.36f,.98f+.27f*row),new(0,side*(half-.12f),.98f+.27f*row),.25f,row==0?old:timber),.1f+.03f*row);
                R(RulesABeam(s,$"Strap {side}",new(.14f,side*.62f,.84f),new(.14f,side*.62f,1.4f),.07f,iron,Surface.Runestone),.14f);
            }
            R(RulesABeam(s,"Crossbeam",new(0,-half-.3f,top+.05f),new(0,half+.3f,top+.05f),.38f,timber),.04f);
            R(RulesABeam(s,"Cap",new(0,-.5f,top+.34f),new(0,.5f,top+.34f),.22f,old),.07f);
            var pulley=R(s.Add("Pulley",Shape.Torus,new(0,0,top-.28f),.36f,.36f,iron,Surface.Runestone,new(0,90,0)),.1f);
            pulley.Thickness=.35f;
            // The release rope runs over to a cleat and is gone the moment the blade falls.
            foreach(var (name,start,finish) in new[]{("Halyard",new Vector3(0,.05f,top-.2f),new Vector3(.2f,half,top-.5f)),("Fall rope",new Vector3(.2f,half,top-.5f),new Vector3(.2f,half,1.45f))}){
                var rope=R(s.Limb(name,start,finish,.06f,hemp,Surface.Bark),.14f);
                rope.EndAtDuration=true;rope.Duration=Math.Max(.05f,drop-.14f);rope.FadeOut=0;
            }
            R(RulesABeam(s,"Cleat",new(.2f,half-.14f,1.4f),new(.2f,half+.14f,1.4f),.12f,iron,Surface.Runestone),.14f);

            // The blade and its weight ride one carrier: hang, then fall faster and faster.
            var hang=new Vector3(0,0,top-.75f);
            const float bottom=1.62f,armed=.12f;
            var block=R(s.Hub("Blade",hang),armed);
            block.Path.AddRange([hang,hang,hang with{Z=hang.Z-(hang.Z-bottom)*.3f},new(0,0,bottom),new(0,0,bottom+.07f),new(0,0,bottom)]);
            block.PathAt.AddRange([0,drop-armed,drop-armed+.065f,land-armed,land-armed+.05f,land-armed+.1f]);
            Piece B(Piece p){On(p,block);return p;}
            B(RulesABeam(s,"Mouton",hang+new Vector3(0,-half+.2f,0),hang+new Vector3(0,half-.2f,0),.42f,old));
            for(int side=-1;side<=1;side+=2){
                B(RulesABeam(s,$"Weight {side}",hang+new Vector3(0,side*.5f,.2f),hang+new Vector3(0,side*.5f,.56f),.44f,iron,Surface.Runestone));
                B(s.Ovoid($"Rivet {side}",hang+new Vector3(.23f,side*.5f,0),SX,.12f,.12f,steel,Surface.Runestone));
            }
            B(RulesACard(s,"Steel",hang+new Vector3(.02f,0,-.56f),SY,SZ,1.72f,.76f,steel,Surface.Runestone));
            B(RulesACard(s,"Steel back",hang+new Vector3(-.04f,0,-.56f),SY,SZ,1.72f,.76f,steel*.8f,Surface.Runestone));
            // The bright lip of the Edge artwork is turned down to make the cutting edge.
            B(RulesACard(s,"Keen edge",hang+new Vector3(.05f,0,-.86f),new Vector3(0,.14f,1),SY,.5f,1.9f,light,Surface.Edge,.8f));
            B(s.Limb("Rope",hang+SZ*.2f,hang+SZ*.47f,.07f,hemp,Surface.Bark));
            var glint=B(s.Light("Glint",hang+new Vector3(.08f,-.8f,-.92f),.9f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f));
            glint.Path.AddRange([hang+new Vector3(.08f,-.8f,-.92f),hang+new Vector3(.08f,.8f,-.92f)]);
            Brief(glint,Math.Min(.62f,drop-.3f),.3f);

            Brief(s.Streak("Fall line",new(0,0,top-.9f),new(0,0,1.2f),1.1f,light,.9f),drop,.2f,.6f);
            Brief(s.Light("Stroke",new(0,0,1.5f),5.4f,Colors.White.Lerp(light,.35f),Surface.Starburst,1),land-.02f,.3f,.3f);
            Brief(s.Streak("Cleft",new(-2.5f,0,.14f),new(2.7f,0,.14f),1.2f,light,.95f),land,.45f,.3f);
            Brief(s.Floor("Split",new(0,0,.12f),4.6f,light,Surface.Fracture,1),land,.7f);
            Brief(s.Floor("Verdict",new(0,0,.16f),5.2f,main,Surface.Wave,.9f),land,.5f,.15f);
            for(int i=0;i<8;i++){
                float a=i*2.399963f,far=1.2f+.4f*(i%3);
                var chip=s.Add($"Splinter {i}",Shape.BevelBlock,default,.5f,.09f,i%2==0?timber:old,Surface.Bark,new(i*40,20,i*70));
                Arc(chip,new(0,0,1.3f),new(far*MathF.Cos(a),far*MathF.Sin(a),.12f),1+.3f*(i%3),8);
                Brief(chip,land+.01f*i,.55f+.05f*(i%3));chip.SwingDegrees=320;chip.Lavish=i>3;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var dust=s.Light($"Dust {i}",new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.4f),2,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
                Brief(dust,land+.03f*i,.9f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i%2==1;
            }
            s.Lasts(land+1.25f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.3f,0,.4f,6);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,30,true);
        Quake(c,born+.04f,.07f,.35f);
        return hit-.11f;
    }

    // ── Ambush · thicket ─────────────────────────────────────────────────────
    // A ring of bushes springs up around the victim and slitted eyes open in
    // the leaves. Two thorned boughs lash across it from opposite sides, the
    // second a fifth of a second after the first, and leaves fly.
    float SculptAmbush(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.33f,.24f,.15f),deep=Rgb(.13f,.3f,.12f),leaf=Rgb(.24f,.46f,.16f),fresh=Rgb(.42f,.62f,.2f),thorn=Rgb(.78f,.72f,.56f),amber=Rgb(1,.86f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.15f),lash=hit-born,second=lash+.2f;
        c.Beats(formed:born+.5f,act:hit-.1f,settle:hit+.3f,end:hit+1.3f);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line),Math.Clamp(bodies[m]/2.1f,1,1.4f));
            Ground(s,Vector3.Zero,3.6f,main,light,false,lash+1.25f);
            var roots=s.Hub("Roots",default);
            roots.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*2.4f]);
            roots.PathAt.AddRange([0,lash+.62f,lash+.95f]);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.52f,r=1.55f+.12f*(i%2);
                var foot=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),0);
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var bush=On(s.Hub($"Bush {i}",foot),roots);
                bush.StartAt=.04f*i;bush.GrowFrom=.04f;bush.Duration=.24f;
                // Each bush shivers as the boughs tear past.
                float first=lash-bush.StartAt,later=second-bush.StartAt;
                bush.Hinge=tangent;
                bush.Turn.AddRange([(0,0),(first-.05f,0),(first+.03f,i%2==0?9:-9),(first+.16f,-4),(later+.03f,i%2==0?-9:9),(later+.25f,0)]);
                Piece L(Piece p){On(p,bush);return p;}
                for(int k=0;k<3;k++)
                    L(s.Limb($"Twig {i}/{k}",foot+SZ*.05f,foot+radial*(.25f*(k-1))+tangent*(.3f*(k-1))+SZ*(.75f+.15f*k),.1f,bark,Surface.Bark));
                (Vector3 At,float W,float H,Color Tint)[] clumps=[(foot+SZ*.55f,1,.85f,deep),(foot+tangent*.38f+SZ*.72f,.74f,.7f,leaf),
                    (foot-tangent*.36f+SZ*.66f,.78f,.68f,leaf),(foot+radial*.1f+SZ*1.02f,.7f,.62f,fresh)];
                for(int k=0;k<clumps.Length;k++)
                    L(s.Ovoid($"Clump {i}/{k}",clumps[k].At,SZ,clumps[k].W,clumps[k].H,clumps[k].Tint,Surface.Plasma));
                for(int k=0;k<6;k++){
                    float b=k*MathF.Tau/6+i;
                    var dir=(radial*(MathF.Cos(b)*.6f)+tangent*MathF.Sin(b)+SZ*(.55f+.25f*(k%3))).Normalized();
                    var across=dir.Cross(SZ);
                    var card=L(RulesACard(s,$"Leaf {i}/{k}",foot+SZ*.7f+dir*.52f,across.LengthSquared()>.01f?across:SX,dir,.42f,.74f,k%2==0?fresh:leaf,Surface.Leaf));
                    card.Lavish=k>3;
                }
                // Eyes on the inner face. The far bushes show theirs to the camera.
                var face=foot-radial*.44f+SZ*.8f;
                for(int side=-1;side<=1;side+=2){
                    var glare=L(s.Light($"Eye {i}/{side}",face+tangent*(side*.13f),.3f,amber,Surface.Iris,1));
                    glare.StartAt=.5f+.05f*(i%3);glare.FlashEvery=.62f+.07f*(i%3);glare.FlashOn=.5f;
                    glare.EndAtDuration=true;glare.Duration=Math.Max(.2f,second-glare.StartAt+.3f);
                }
            }
            // The boughs stand raised inside the ring through the hold, then whip down across the victim.
            for(int side=-1;side<=1;side+=2){
                float when=side>0?lash:second,x=side*.26f;
                var foot=new Vector3(x,side*1.78f,.95f);
                var whip=On(s.Hub($"Bough {side}",foot),roots);
                whip.StartAt=.3f;whip.GrowFrom=.05f;whip.Duration=.24f;
                whip.Hinge=SX;
                float raised=-side*82,struck=side*7,at=when-.3f;
                whip.Turn.AddRange([(0,raised),(at-.2f,raised),(at-.09f,raised-side*12),(at,struck),(at+.07f,struck-side*8),(at+.3f,raised*.6f),(at+.55f,raised)]);
                Vector3 Reach(float f)=>foot+new Vector3(0,-side*3.3f*f,.5f*f*(1-f));
                float[] cuts=[0,.34f,.68f,1];
                for(int j=1;j<cuts.Length;j++)
                    On(s.Limb($"Bough {side}/{j}",Reach(cuts[j-1]),Reach(cuts[j]),.26f-.06f*j,bark,Surface.Bark,kind:j==3?Shape.Cone:Shape.Cylinder),whip);
                for(int j=0;j<7;j++){
                    var at0=Reach(.12f+.12f*j);
                    On(s.Limb($"Thorn {side}/{j}",at0,at0+(j%2==0?SX:-SX)*.3f+SZ*.12f,.1f,thorn,Surface.Ivory,kind:Shape.Cone),whip);
                }
                On(s.Ovoid($"Tuft {side}",Reach(.8f)+SZ*.12f,SY,.4f,.6f,leaf,Surface.Plasma),whip);
                for(int j=0;j<3;j++){
                    var dir=new Vector3(.5f*(j-1),-side*.6f,.7f).Normalized();
                    On(RulesACard(s,$"Bough leaf {side}/{j}",Reach(.72f+.1f*j)+dir*.3f,dir.Cross(SZ),dir,.34f,.6f,fresh,Surface.Leaf),whip);
                }
                Brief(s.Streak($"Lash {side}",new(x,side*1.5f,2.3f),new(x,-side*1.5f,.9f),1,side>0?light:main,.95f),when-.03f,.24f,.5f);
                Brief(s.Light($"Sting {side}",new(0,0,1.2f),2.6f,light,Surface.Starburst,.95f),when-.02f,.24f,.3f);
                Brief(s.Floor($"Rustle {side}",new(0,0,.15f),4.2f,main,Surface.Wave,.8f),when,.45f,.2f).Lavish=side<0;
                for(int i=0;i<6;i++){
                    float a=i*1.05f+side,far=1.4f+.4f*(i%3);
                    var torn=RulesACard(s,$"Torn leaf {side}/{i}",default,SX,SZ,.3f,.5f,i%2==0?fresh:leaf,Surface.Leaf);
                    Arc(torn,new(0,0,1.2f),new(far*MathF.Cos(a),far*MathF.Sin(a)-side*.6f,.15f),1.1f+.3f*(i%3),8);
                    Brief(torn,when+.01f*i,.7f+.06f*(i%3));torn.SwingDegrees=260;torn.Lavish=i>2;
                }
            }
            s.Lasts(lash+1.25f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.1f,0,.35f,4);
        Scatter(fx,c.Pal,Up*.6f,0,.8f,26);
        Quake(c,born+.03f,.05f,.3f);Quake(c,hit+.2f,.1f,.2f);
        return hit-.08f;
    }

    // ── DrainLife · bat ──────────────────────────────────────────────────────
    // A great bat gathers out of dusk above the caster and hangs on beating
    // wings. It swoops the enemy line on the hit, draws a red light out of each
    // foe, wheels and carries them back into the caster.
    float SculptDrainLife(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color fur=Rgb(.2f,.15f,.19f),ruff=Rgb(.36f,.27f,.3f),skin=Rgb(.32f,.12f,.17f),blood=Rgb(1,.12f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),swoop=hit-.38f-born,pass=hit-born;
        c.Beats(formed:born+.45f,act:hit-.38f,settle:hit+.14f,end:hit+1.45f);
        const float size=1.2f;
        float far=Math.Max(2,c.Line.Length()/size);
        var s=c.Stage(born,c.Source,Heading(c.Line),size);
        var home=new Vector3(.4f,1,2.7f);
        var flight=s.Hub("Flight",home);
        flight.Path.AddRange([home,home,new(far*.55f,.5f,1.9f),new(far,0,1.45f),new(far+2.3f,-.9f,2.5f),new(far*.6f,-1.6f,3),new(1.7f,-.5f,2.3f),new(.9f,0,1.7f)]);
        flight.PathAt.AddRange([0,swoop,swoop+.2f,pass,pass+.2f,pass+.45f,pass+.72f,pass+.85f]);
        flight.GrowFrom=.15f;flight.Duration=.3f;
        // It turns about in the wheel so it flies home head first, and pours itself into the caster.
        flight.Hinge=SZ;flight.Turn.AddRange([(0,0),(pass+.08f,0),(pass+.4f,180),(pass+.6f,200)]);
        flight.Sizes.AddRange([(0,1),(pass+.7f,1),(pass+.88f,.2f)]);
        flight.Animate=(p,now)=>{if(now<swoop)p.Node.Position+=SZ*(.12f*MathF.Sin(now*9));};
        Vector3 H(float x,float y,float z)=>home+new Vector3(x,y,z);
        Piece R(Piece p)=>On(p,flight);
        R(s.Ovoid("Body",H(0,0,0),new(1,0,.25f),.72f,1.3f,fur,Surface.Plasma));
        R(s.Ovoid("Ruff",H(.35f,0,.1f),new(1,0,.5f),.8f,.7f,ruff,Surface.Plasma));
        R(s.Ovoid("Head",H(.82f,0,.24f),SX,.52f,.58f,fur,Surface.Plasma));
        R(s.Ovoid("Snout",H(1.1f,0,.16f),SX,.26f,.3f,ruff,Surface.Plasma));
        R(s.Ovoid("Nose",H(1.25f,0,.2f),SZ,.14f,.12f,skin,Surface.Runestone));
        R(s.Light("Hunger",H(0,0,0),3.2f,main,Surface.Smoke,.35f));
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Ear {side}",H(.74f,side*.17f,.42f),H(.62f,side*.36f,1.02f),.3f,fur,Surface.Plasma,kind:Shape.Cone));
            R(s.Limb($"Ear pink {side}",H(.78f,side*.17f,.45f),H(.68f,side*.33f,.92f),.18f,skin,Surface.Plasma,kind:Shape.Cone));
            R(s.Limb($"Fang {side}",H(1.14f,side*.07f,.07f),H(1.16f,side*.07f,-.16f),.07f,Bone,Surface.Ivory,kind:Shape.Cone));
            R(s.Light($"Eye {side}",H(1.02f,side*.15f,.34f),.24f,blood,Surface.Spark,1));
            R(s.Limb($"Foot {side}",H(-.55f,side*.14f,-.1f),H(-.9f,side*.18f,-.3f),.08f,skin,Surface.Plasma));
            // The wing is a shoulder joint that beats: slow while it hangs, swept high in the swoop.
            var shoulder=H(.22f,side*.3f,.16f);
            var wing=R(s.Hub($"Wing {side}",shoulder));
            wing.Hinge=SX;
            for(int beat=0;beat*.1f<pass+1;beat++){
                float when=beat*.1f;
                float lift=when<swoop?(beat%2==0?26:-18):when<pass+.15f?(beat%2==0?34:8):(beat%2==0?28:-20);
                wing.Turn.Add((when,side*lift));
            }
            Piece Wg(Piece p)=>On(p,wing);
            var elbow=shoulder+new Vector3(.12f,side*.8f,.2f);
            var wrist=elbow+new Vector3(.3f,side*.8f,-.06f);
            Wg(s.Limb($"Arm {side}",shoulder,elbow,.15f,fur,Surface.Plasma));
            Wg(s.Limb($"Forearm {side}",elbow,wrist,.11f,fur,Surface.Plasma));
            Wg(s.Ovoid($"Wrist {side}",wrist,SZ,.16f,.16f,fur,Surface.Plasma));
            Wg(s.Limb($"Thumb {side}",wrist,wrist+new Vector3(.22f,0,.2f),.08f,Bone,Surface.Ivory,kind:Shape.Cone));
            Vector3[] tips=[wrist+new Vector3(.15f,side*.95f,-.2f),wrist+new Vector3(-.5f,side*.8f,-.3f),wrist+new Vector3(-1,side*.35f,-.28f)];
            for(int k=0;k<tips.Length;k++)
                Wg(s.Limb($"Finger {side}/{k}",wrist,tips[k],.06f,skin,Surface.Plasma,kind:Shape.Cone));
            // Membranes: the Silk artwork is narrow at its top and wide at its foot, so the top goes to the wing tip.
            var hip=H(-.4f,side*.22f,.02f);
            var span=tips[0]-hip;
            Wg(RulesACard(s,$"Membrane {side}",hip+span*.5f+new Vector3(-.2f,0,-.03f),SX,span,2.1f,span.Length(),skin,Surface.Silk));
            var inner=tips[2]-hip;
            Wg(RulesACard(s,$"Trailing {side}",hip+inner*.5f+new Vector3(-.25f,0,-.05f),SX,inner,1.5f,inner.Length(),skin*.85f,Surface.Silk));
            var sheen=Wg(RulesACard(s,$"Wing light {side}",hip+span*.5f+new Vector3(-.2f,0,-.08f),SX,span,2.2f,span.Length()*1.03f,main,Surface.Silk,.3f));
            sheen.Lavish=true;
        }
        var wake=R(s.Streak("Swoop wake",H(-3,0,.3f),H(-.5f,0,.05f),1.1f,main,.8f));
        wake.StartAt=swoop;wake.FadeIn=.1f;wake.EndAtDuration=true;wake.Duration=pass-swoop+.5f;
        // It gathers out of scraps of dusk, then cries.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            var scrap=home+new Vector3(1.6f*MathF.Cos(a),1.6f*MathF.Sin(a),.6f*MathF.Sin(a*2));
            var wisp=s.Light($"Dusk {i}",scrap,1.4f,Rgb(.1f,.06f,.1f),Surface.Smoke,.7f);
            wisp.Blend=Blend.Alpha;wisp.Path.AddRange([scrap,home]);
            Brief(wisp,.02f*i,.34f);wisp.Lavish=i>2;
        }
        Brief(s.Light("Screech",home,3.4f,light,Surface.Starburst,.8f),.28f,.3f,.3f);
        s.Lasts(pass+1);

        // The bite on each foe and the life that follows the bat home.
        var draw=c.Stage(born,Vector3.Zero);
        var heart=W(c.Source)+SZ*1.2f;
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var chest=floor+SZ*1.1f;
            Brief(draw.Light($"Bite {m}",chest,2.4f,blood,Surface.Starburst,.95f),pass-.02f,.3f,.3f);
            for(int side=-1;side<=1;side+=2)
                Brief(draw.Limb($"Fang mark {m}/{side}",chest+new Vector3(0,side*.14f,.7f),chest+new Vector3(0,side*.1f,.15f),.14f,Bone,Surface.Ivory,kind:Shape.Cone),pass-.08f,.4f,.4f);
            for(int i=0;i<3;i++){
                var mote=draw.Light($"Life {m}/{i}",chest,1.3f-.2f*i,blood,Surface.Spark,1);
                Arc(mote,chest,heart,2.4f+.5f*i,10);
                Brief(mote,pass+.06f+.07f*i,.72f,.7f);mote.Lavish=i==2;
            }
            Brief(draw.Floor($"Pallor {m}",floor+SZ*.1f,3,main,Surface.Wave,.8f),pass,.45f,.15f);
            var faint=draw.Light($"Faint {m}",chest,2,Rgb(.4f,.1f,.14f),Surface.Smoke,.45f);
            Brief(faint,pass+.05f,.7f,.6f);faint.Travel=SZ*.8f;faint.Lavish=true;
        }
        // The caster is fed as the bat arrives.
        float fed=pass+.84f;
        Brief(draw.Light("Fed",heart,3.4f,blood.Lerp(Colors.White,.3f),Surface.Starburst,.95f),fed,.36f,.3f);
        Brief(draw.Floor("Vigour",W(c.Source)+SZ*.1f,3.6f,blood,Surface.Wave,.85f),fed,.5f,.2f);
        for(int i=0;i<5;i++){
            float a=i*2.399963f;
            var ember=draw.Light($"Vigour mote {i}",W(c.Source)+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.4f),.5f,blood.Lerp(Colors.White,.4f),Surface.Spark,.95f);
            Brief(ember,fed+.04f*i,.55f);ember.Travel=SZ*1.7f;ember.Lavish=i>2;
        }
        draw.Lasts(pass+1.42f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.35f,4);
        Scatter(fx,c.Pal,Up*.8f,0,.7f,24);
        return born+swoop;
    }

    // ── Snare · net ──────────────────────────────────────────────────────────
    // A weighted net leaves the caster's side as a bundle, opens in the air
    // over the enemy line and hangs turning. It drops on the hit and pegs
    // drive in around its rim.
    float SculptSnare(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hemp=Rgb(.62f,.52f,.34f),tar=Rgb(.38f,.3f,.2f),lead=Rgb(.26f,.27f,.3f),stakeWood=Rgb(.5f,.36f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),fall=hit-.22f-born,land=hit-born;
        c.Beats(formed:born+.55f,act:hit-.22f,settle:hit+.1f,end:hit+1.25f);
        float size=Math.Max(1,c.Spread/2.7f);
        var s=c.Stage(born,c.Centre,Heading(c.Line),size);
        float back=Math.Max(2.5f,c.Line.Length()/size);
        var rest=new Vector3(0,0,.14f);
        Vector3 thrown=new(-back+.7f,.8f,1.1f),apex=new(0,0,4.3f);
        var net=s.Hub("Net",rest);
        for(int k=0;k<=6;k++){
            float f=k/6f;
            net.Path.Add(thrown.Lerp(apex,f)+SZ*(4*f*(1-f)*1.2f));net.PathAt.Add(.45f*f);
        }
        net.Path.AddRange([apex,apex-SZ*((apex.Z-rest.Z)*.3f),rest,rest]);
        net.PathAt.AddRange([fall,fall+.13f,land,land+.1f]);
        // A tight bundle in the hand, open by the top of the throw, and a turn that carries through the drop.
        net.Sizes.AddRange([(0,.1f),(.25f,.2f),(.5f,1),(land,1),(land+.06f,1.05f),(land+.14f,1)]);
        net.Hinge=SZ;net.Turn.AddRange([(0,0),(.5f,150),(fall,235),(land,265)]);
        net.Animate=(p,now)=>{if(now>.45f&&now<fall)p.Node.Position+=SZ*(.1f*MathF.Sin(now*8));};
        // A shallow dome: twelve spokes from the crown to the rim and three rings of cord between them.
        const float R=2.7f,crown=1.95f;
        const int spokes=12;
        Vector3 Dome(float angle,float out_)=>rest+new Vector3(R*out_*MathF.Cos(angle),R*out_*MathF.Sin(angle),crown*(1-out_*out_));
        float[] rings=[0,.34f,.68f,1];
        for(int i=0;i<spokes;i++){
            float a=i*MathF.Tau/spokes,next=(i+1)*MathF.Tau/spokes;
            for(int j=1;j<rings.Length;j++){
                On(s.Limb($"Spoke {i}/{j}",Dome(a,rings[j-1]),Dome(a,rings[j]),.07f,hemp,Surface.Bark),net).Segments=6;
                // The cords sag a little between the spokes.
                var mid=(Dome(a,rings[j])+Dome(next,rings[j]))*.5f-SZ*.05f;
                On(s.Limb($"Cord {i}/{j}a",Dome(a,rings[j]),mid,.055f,j==3?tar:hemp,Surface.Bark),net).Segments=6;
                On(s.Limb($"Cord {i}/{j}b",mid,Dome(next,rings[j]),.055f,j==3?tar:hemp,Surface.Bark),net).Segments=6;
            }
            On(s.Ovoid($"Weight {i}",Dome(a,1)-SZ*.03f,SZ,.3f,.34f,lead,Surface.Runestone),net);
        }
        var boss=On(s.Add("Crown ring",Shape.Torus,rest+SZ*crown,.34f,.34f,tar,Surface.Bark),net);
        boss.Thickness=.3f;
        var mesh=On(s.Add("Fine mesh",Shape.Disc,rest+SZ*(crown*.62f),R*1.5f,R*1.5f,hemp,Surface.Web,new(90,0,0),.5f),net);
        mesh.Lavish=true;
        // A light rides the bundle up, and the air rings while the net hangs.
        var toss=s.Light("Throw",thrown,1.3f,light,Surface.Spark,.8f);
        for(int k=0;k<=6;k++){float f=k/6f;toss.Path.Add(thrown.Lerp(apex,f)+SZ*(4*f*(1-f)*1.2f));}
        Brief(toss,0,.45f);
        for(int i=0;i<2;i++){
            var hum=s.Add($"Whirr {i}",Shape.Torus,apex+SZ*.9f,R*1.2f,R*1.2f,i==0?main:light,Surface.Plain,default,.4f);
            hum.Thickness=.05f;hum.Segments=28;
            Brief(hum,.5f+.22f*i,.5f,.4f);hum.GrowTo=1.5f;hum.Lavish=i==1;
        }
        Brief(s.Streak("Drop line",apex,new(0,0,1),R*.9f,main,.6f),fall,.24f,.6f).Lavish=true;
        // The landing: a shadow under the net, a ring, and six pegs hammered in with their lines.
        var shade=s.Floor("Net shadow",new(0,0,.05f),R*2.3f,Rgb(.03f,.03f,.02f),Surface.Veil,.6f);
        shade.Blend=Blend.Alpha;shade.StartAt=Math.Max(0,land-.05f);shade.FadeIn=.1f;
        Brief(s.Floor("Cast ring",new(0,0,.12f),R*2.6f,main,Surface.Wave,.85f),land,.55f,.2f);
        Brief(s.Light("Thud",new(0,0,.8f),4,light,Surface.Starburst,.7f),land-.02f,.26f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.26f;
            var outward=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var point=outward*(R+.25f)-SZ*.12f;
            var head=point+SZ*.85f+outward*.3f;
            var stake=s.Limb($"Peg {i}",head,point,.2f,stakeWood,Surface.Bark,kind:Shape.Cone);
            stake.Segments=7;
            stake.Path.AddRange([head+SZ*1.7f,head]);stake.PathAt.AddRange([0,.07f]);
            stake.StartAt=land+.03f*i;
            Late(s.Limb($"Guy line {i}",outward*R+SZ*.12f,head-SZ*.15f,.045f,hemp,Surface.Bark),land+.03f*i+.07f);
            var puff=s.Light($"Peg dust {i}",point+SZ*.35f,1.3f,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
            Brief(puff,land+.03f*i+.06f,.6f,.5f);puff.Travel=SZ*.5f;puff.Lavish=i%2==1;
            Brief(s.Light($"Peg strike {i}",head,.9f,light,Surface.Starburst,.8f),land+.03f*i+.05f,.16f,.4f).Lavish=i%2==1;
        }
        s.Lasts(land+.95f);

        // Each foe is caught: a tangle turns at its feet and its readiness drains away.
        foreach(int m in c.Marks){
            var held=c.Stage(hit,Places[m]);
            Brief(held.Floor("Tangle",new(0,0,.1f),2.8f,main,Surface.Web,.85f),0,.9f,.4f).SpinDegreesPerSecond=-50;
            Brief(held.Light("Caught",new(0,0,1.1f),2,light,Surface.Starburst,.7f),0,.26f,.3f);
            for(int i=0;i<3;i++){
                var mote=held.Light($"Drawn {i}",new(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),1.7f),.5f,light,Surface.Spark,.9f);
                Brief(mote,.08f*i,.6f);mote.Travel=-SZ*1.3f;mote.Lavish=i>0;
            }
            var heavy=held.Light("Heaviness",new(0,0,.6f),2.2f,main,Surface.Smoke,.4f);
            Brief(heavy,.05f,.8f,.6f);heavy.Lavish=true;
            held.Lasts(1);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.3f,3);
        Scatter(fx,c.Pal,Up*.3f,0,.6f,16);
        return born+.04f;
    }

    // ── Prison · stocks ──────────────────────────────────────────────────────
    // Two posts and a pillory rise from broken ground around each foe with the
    // upper board swung open. It slams shut on the hit, a padlock drops onto the
    // hasp and the victim reels.
    float SculptPrison(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.48f,.35f,.21f),old=Rgb(.33f,.23f,.14f),iron=Rgb(.19f,.19f,.23f),brass=Rgb(.78f,.6f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.05f),shut=hit-born;
        c.Beats(formed:born+.42f,act:hit-.09f,settle:hit+.12f,end:hit+1.3f);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line),Math.Clamp(bodies[m]/2.1f,1,1.5f));
            Ground(s,Vector3.Zero,3,main,light,false,shut+1.25f);
            // Up, a jolt as the board lands, a hold, and back into the ground.
            var rise=s.Hub("Rise",default);
            rise.Path.AddRange([-SZ*2.8f,Vector3.Zero,Vector3.Zero,-SZ*.08f,Vector3.Zero,Vector3.Zero,-SZ*3]);
            rise.PathAt.AddRange([.03f,.3f,shut,shut+.05f,shut+.12f,shut+.62f,shut+.95f]);
            Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
            const float half=1.2f,split=1.38f,inset=half-.17f;
            for(int side=-1;side<=1;side+=2){
                float y=side*half;
                R(RulesABeam(s,$"Post {side}",new(0,y,0),new(0,y,2.35f),.34f,timber));
                R(RulesABeam(s,$"Post cap {side}",new(0,y,2.35f),new(0,y,2.5f),.44f,old),.04f);
                R(RulesABeam(s,$"Foot {side}",new(-.8f,y,.15f),new(.8f,y,.15f),.28f,old));
                for(int brace=-1;brace<=1;brace+=2)
                    R(s.Limb($"Brace {side}/{brace}",new(brace*.7f,y,.28f),new(brace*.06f,y,1),.13f,old,Surface.Bark),.05f);
                // The lower board: two planks on each side of the gap the victim stands in.
                for(int row=0;row<2;row++)
                    R(RulesABeam(s,$"Lower {side}/{row}",new(0,side*.34f,split-.13f-.26f*row),new(0,side*inset,split-.13f-.26f*row),.26f,row==0?timber:old),.08f+.03f*row);
                R(RulesABeam(s,$"Lower strap {side}",new(.15f,side*.7f,split-.52f),new(.15f,side*.7f,split),.07f,iron,Surface.Runestone),.12f);
            }
            R(RulesABeam(s,"Lower rail",new(0,-inset,split-.6f),new(0,inset,split-.6f),.16f,old),.1f);
            R(s.Limb("Hinge barrel",new(-.2f,inset,split),new(.2f,inset,split),.13f,iron,Surface.Runestone),.12f);
            var staple=R(s.Add("Staple",Shape.Torus,new(.18f,-inset+.1f,split-.1f),.2f,.2f,iron,Surface.Runestone,new(0,90,0)),.12f);
            staple.Thickness=.3f;

            // The upper board turns on the far post. It stands open through the hold and slams on the hit.
            const float open=.1f;
            var lid=R(s.Hub("Upper board",new(0,inset,split)),open);
            lid.Hinge=SX;
            float slam=shut-open;
            lid.Turn.AddRange([(0,-66),(slam-.09f,-70),(slam,0),(slam+.04f,-4),(slam+.1f,0)]);
            Piece U(Piece p){On(p,lid);return p;}
            for(int row=0;row<2;row++){
                float z=split+.13f+.26f*row;
                U(RulesABeam(s,$"Upper near {row}",new(0,inset,z),new(0,.34f,z),.26f,row==0?timber:old));
                U(RulesABeam(s,$"Upper far {row}",new(0,-.34f,z),new(0,-inset,z),.26f,row==0?timber:old));
            }
            U(RulesABeam(s,"Upper rail",new(0,-inset,split+.6f),new(0,inset,split+.6f),.16f,old));
            // An iron yoke bridges the gap over the victim.
            Vector3[] yoke=[new(.02f,.36f,split+.3f),new(.02f,.22f,split+.68f),new(.02f,-.22f,split+.68f),new(.02f,-.36f,split+.3f)];
            for(int j=1;j<yoke.Length;j++)U(s.Limb($"Yoke {j}",yoke[j-1],yoke[j],.11f,iron,Surface.Runestone));
            for(int side=-1;side<=1;side+=2)
                U(RulesABeam(s,$"Upper strap {side}",new(.15f,side*.7f,split+.02f),new(.15f,side*.7f,split+.52f),.07f,iron,Surface.Runestone));
            U(RulesABeam(s,"Hasp",new(.16f,-inset+.1f,split+.04f),new(.16f,-inset+.1f,split+.32f),.1f,iron,Surface.Runestone));

            // The padlock drops onto the hasp as the board lands.
            var lockAt=new Vector3(.28f,-inset+.1f,split-.24f);
            var body=R(s.Add("Padlock",Shape.BevelBlock,lockAt,.3f,.28f,brass,Surface.Runestone),shut-.02f);
            Sculpt.Arrive(body,SZ*.5f,shut-.02f,.08f);
            var bow=R(s.Add("Padlock bow",Shape.Torus,lockAt+SZ*.17f,.24f,.24f,iron,Surface.Runestone,new(0,90,0)),shut-.02f);
            bow.Thickness=.28f;
            Sculpt.Arrive(bow,SZ*.5f,shut-.02f,.08f);
            Brief(s.Light("Click",lockAt+SX*.2f,1.4f,Colors.White.Lerp(light,.3f),Surface.Starburst,1),shut+.05f,.22f,.3f);

            Brief(s.Light("Slam",new(0,0,split),4.2f,light,Surface.Starburst,1),shut-.02f,.3f,.3f);
            Brief(s.Streak("Jar",new(0,half,split),new(0,-half,split),.9f,light,.85f),shut-.01f,.22f,.5f);
            Brief(s.Floor("Sentence",new(0,0,.14f),4.4f,main,Surface.Wave,.9f),shut,.5f,.15f);
            for(int i=0;i<5;i++){
                float a=i*2.399963f,far=1.1f+.35f*(i%3);
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.4f,.08f,i%2==0?timber:old,Surface.Bark,new(i*50,25,i*80));
                Arc(chip,new(0,(i-2)*.4f,split),new(far*MathF.Cos(a),far*MathF.Sin(a),.12f),.8f+.25f*(i%3),8);
                Brief(chip,shut+.01f*i,.5f+.05f*(i%3));chip.SwingDegrees=300;chip.Lavish=i>2;
            }
            for(int i=0;i<3;i++){
                var dust=s.Light($"Seam dust {i}",new(.2f,(i-1)*.8f,split),1.5f,Rgb(.52f,.47f,.42f),Surface.Smoke,.5f);
                Brief(dust,shut+.02f*i,.7f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i==1;
            }
            s.Lasts(shut+1.25f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.3f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.8f,0,.7f,28,true);
        Quake(c,born+.03f,.06f,.3f);
        return hit-.09f;
    }
}
