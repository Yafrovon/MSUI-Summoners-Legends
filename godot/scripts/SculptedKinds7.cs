using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures, kinds 63 to 71. Each family's subject keeps its
// own colours and only its light takes the caster's palette. Times are 1x turn
// seconds.
//   Cave Bat         stalactites shaken loose from a slab over the enemy line
//   Cinder Imp       a bonfire that catches, roars up and collapses
//   Briar Champion   a briar hedge that rips up along the line and lashes again
//   Veil Dancer      a jewelled music box whose ribbons tie a bow on every foe
//   Plague Hound     rats that pour from a sewer grate and swarm every foe
//   Wandering Shade  an iron birdcage that drops over the line and locks
//   Restless Spirit  a spirit ferry whose lights step ashore to each ally
//   Stitched Horror  a butcher's hook on a chain, flung out and hauled back
//   Crypt Weaver     a silk cocoon wound up around each foe
public partial class Valley
{
    static Sculptor[] Kinds7Table()=>[
        new("kind:63","stalactites",(v,c)=>v.SculptCaveBat(c),.2f),
        new("kind:64","bonfire",(v,c)=>v.SculptCinderImp(c),.22f),
        new("kind:65","hedge",(v,c)=>v.SculptBriarChampion(c),.22f,CastMode.Close),
        new("kind:66","music box",(v,c)=>v.SculptVeilDancer(c),.05f),
        new("kind:67","rats",(v,c)=>v.SculptPlagueHound(c),.12f,CastMode.Close),
        new("kind:68","cage",(v,c)=>v.SculptWanderingShade(c),.12f),
        new("kind:69","ferry",(v,c)=>v.SculptRestlessSpirit(c),0),
        new("kind:70","hook and chain",(v,c)=>v.SculptStitchedHorror(c),.22f,CastMode.Close),
        new("kind:71","cocoon",(v,c)=>v.SculptCryptWeaver(c),.08f)];

    // Euler for a part whose own X runs along one direction and whose own Z runs along another.
    static Vector3 K7Pose(Vector3 along,Vector3 up)
    {
        var x=along.Normalized();
        var z=up-up.Dot(x)*x;
        if(z.LengthSquared()<.0001f){z=MathF.Abs(x.Z)>.9f?SX:SZ;z-=z.Dot(x)*x;}
        z=z.Normalized();
        var y=z.Cross(x);
        return new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    }
    // A square-hewn bar between two points.
    static Piece K7Beam(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Surface surface=Surface.Bark)
    {
        var d=b-a;
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,d.Length(),section,tint,surface,K7Pose(d,MathF.Abs(d.Normalized().Z)>.9f?SX:SZ));
    }
    // A flat card. Its width runs across and the top of its artwork points up.
    static Piece K7Card(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null)
        =>s.Add(name,Shape.Rect,centre,w,h,tint,surface,K7Pose(across,up),glow);
    // Level unit vector from the caster to its targets, or the caster's facing when they share a spot.
    static Vector3 K7Dir(Casting c)
    {
        var d=c.Line with{Y=0};
        return d.LengthSquared()>.04f?d.Normalized():c.Facing;
    }
    // Level unit vector along the widest spread of the targets.
    Vector3 K7Axis(Casting c)
    {
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f)along=Vector3.Up.Cross(K7Dir(c));
        return along.Normalized();
    }
    // Radius of a cocoon at a height: narrow at the feet, widest at the waist, drawn in at the crown.
    static float K7Egg(float z)=>.86f*MathF.Sqrt(Math.Max(.04f,1-MathF.Pow((z-1.05f)/1.42f,2)));

    // ── Cave Bat · Sonar · stalactites ───────────────────────────────────────
    // Rings of sound leave the bat. A dark slab hung with stone teeth lowers
    // over the enemy line and shivers. On the hit one long stalactite breaks
    // off above each foe and drives into the floor where it stands, then crumbles.
    float SculptCaveBat(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.25f,.23f,.27f),pale=Rgb(.44f,.42f,.46f),wet=Rgb(.16f,.15f,.2f),grit=Rgb(.46f,.44f,.47f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),fall=hit-.22f-born,land=hit-born;
        c.Beats(formed:born+.55f,act:hit-.22f,settle:hit+.1f,end:hit+1.15f);
        var dir=K7Dir(c);
        float reach=Math.Max(2,c.Line.Length()),roof=c.Who.Enemy?3.9f:4.4f;

        var call=c.Stage(born,c.Source,Heading(dir));
        for(int i=0;i<4;i++){
            var ring=call.Add($"Sonar {i}",Shape.Torus,new(.6f,0,1.25f),1,1,i%2==0?light:main,Surface.Plain,new(0,90,0),.7f);
            ring.Thickness=.06f;ring.Segments=28;
            Brief(ring,.09f*i,.55f,.3f);
            ring.GrowTo=2.4f+.4f*i;ring.Travel=new Vector3(reach*.7f,0,roof*.45f);ring.Lavish=i==3;
        }
        Brief(call.Light("Screech",new(.6f,0,1.25f),1.8f,light,Surface.Starburst,.85f),0,.26f,.4f);
        call.Lasts(.95f);

        // World axes from here: the slab hangs over the whole line.
        var s=c.Stage(born,Vector3.Zero);
        var mid=W(c.Centre);
        var ax=W(K7Axis(c));
        var ay=new Vector3(-ax.Y,ax.X,0);
        float half=c.Spread*.95f;
        var top=mid+SZ*roof;
        var shade=s.Floor("Roof shadow",mid+SZ*.05f,half*2.7f,Rgb(.02f,.02f,.04f),Surface.Veil,.75f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        var hang=s.Hub("Roof",top);
        hang.Path.AddRange([top+SZ*2.6f,top,top,top+SZ*3]);
        hang.PathAt.AddRange([0,.38f,land+.55f,land+.95f]);
        // It trembles under the call and harder just before the teeth let go.
        hang.Animate=(p,t)=>{if(t>.4f&&t<land)p.Node.Position+=ax*((t>fall-.25f?.07f:.025f)*MathF.Sin(t*62));};
        Piece R(Piece p,float late=0){On(p,hang);p.StartAt=late;p.FadeIn=.15f;return p;}
        for(int i=-1;i<=1;i++)
            R(s.Ovoid($"Slab {i}",top+ax*(i*half*.5f)+SZ*.5f,SZ,half*(i==0?1.5f:1.15f),.9f,i==0?rock:wet,Surface.Runestone),.03f*(i+1)).Segments=14;
        for(int i=0;i<5;i++){
            float a=i*1.9f;
            R(s.Add($"Crag {i}",Shape.BevelBlock,top+ax*(half*.7f*MathF.Cos(a))+ay*(.5f*MathF.Sin(a))+SZ*.22f,.9f+.2f*(i%3),.55f,i%2==0?wet:rock,
                Surface.Runestone,new(i*35,20+i*9,i*50)),.05f+.02f*i);
        }
        for(int i=0;i<10;i++){
            float u=(i+.5f)/10*2-1,len=.55f+.35f*(i*7%3),w=.3f+.07f*(i%3);
            var root=top+ax*(half*.92f*u)+ay*(.42f*MathF.Sin(i*2.3f))+SZ*.15f;
            var fang=R(s.Limb($"Tooth {i}",root,root-SZ*len,w,i%3==0?pale:rock,Surface.Runestone,kind:Shape.Cone),.08f+.025f*i);
            fang.Segments=7;fang.Lavish=i%2==1;
        }
        Brief(R(s.Streak("Fracture line",top-ax*half+SZ*.1f,top+ax*half+SZ*.1f,.6f,light,.85f)),fall-.03f,.24f,.4f);

        int n=0;
        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            float len=1.9f+.25f*(n%3),w=.62f+.06f*(n%2),start=fall+.03f*(n%4),wobble=n*1.7f;
            var root=new Vector3(foe.X,foe.Y,top.Z+.1f);
            var rest=foe+SZ*(len*.82f);
            var drop=s.Hub($"Stalactite {m}",root);
            drop.Path.AddRange([root+SZ*2.6f,root,root,root.Lerp(rest,.16f),rest,rest]);
            drop.PathAt.AddRange([0,.38f,start,start+(land-start)*.5f,land,land+.3f]);
            drop.Animate=(p,t)=>{if(t>.4f&&t<start)p.Node.Position+=ax*(.035f*MathF.Sin(t*64+wobble));};
            // It stays driven into the floor for a moment, then goes to pieces.
            Piece D(Piece p){On(p,drop);p.EndAtDuration=true;p.Duration=land+.32f;p.FadeIn=.15f;p.FadeOut=.06f;return p;}
            D(s.Limb($"Spike {m}",root,root-SZ*len,w,rock,Surface.Runestone,kind:Shape.Cone)).Segments=8;
            D(s.Limb($"Collar {m}",root+SZ*.05f,root-SZ*(len*.3f),w*1.25f,wet,Surface.Runestone,kind:Shape.Cone)).Segments=7;
            var band=D(s.Add($"Drip ring {m}",Shape.Torus,root-SZ*(len*.45f),w*.62f,w*.62f,pale,Surface.Runestone));
            band.Thickness=.2f;band.Segments=12;
            D(s.Light($"Drip {m}",root-SZ*len,.5f,light,Surface.Spark,.9f));
            var streak=On(s.Streak($"Fall {m}",root+SZ*1.6f,root-SZ*(len*.5f),.9f,light,.8f),drop);
            Brief(streak,start,land-start+.05f);
            Brief(s.Light($"Crack {m}",root,1.3f,light,Surface.Starburst,.9f),start-.02f,.18f,.4f);
            var silt=s.Light($"Silt {m}",root-SZ*.2f,1.2f,grit,Surface.Smoke,.5f);
            silt.Blend=Blend.Alpha;Brief(silt,start,.6f,.5f);silt.Travel=-SZ*1.2f;silt.Lavish=true;

            Brief(s.Light($"Strike {m}",foe+SZ*1,2.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),land-.02f,.28f,.3f);
            Brief(s.Floor($"Shatter {m}",foe+SZ*.09f,3,light,Surface.Fracture,1),land,.8f);
            Brief(s.Floor($"Ring {m}",foe+SZ*.13f,3.6f,main,Surface.Wave,.9f),land,.45f,.15f).Lavish=n>0;
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+n;
                var chip=s.Add($"Chip {m}/{i}",Shape.Cone,default,.22f+.05f*(i%3),.42f,i%2==0?rock:pale,Surface.Runestone,new(i*40,30,i*70));
                chip.Segments=6;
                Arc(chip,foe+SZ*.7f,foe+new Vector3(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.1f),.9f+.2f*(i%3),8);
                Brief(chip,land+.3f+.01f*i,.5f);chip.SwingDegrees=280;chip.Lavish=i>2;
            }
            var dust=s.Light($"Dust {m}",foe+SZ*.4f,2.2f,grit,Surface.Smoke,.5f);
            dust.Blend=Blend.Alpha;Brief(dust,land,.85f,.5f);dust.Travel=SZ*.8f;dust.Lavish=n%2==1;
            n++;
        }
        s.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,36,true);
        Quake(c,born+fall-.05f,.05f,.2f);
        return born+.08f;
    }

    // ── Cinder Imp · Kindling · bonfire ──────────────────────────────────────
    // A cone of leaning logs inside a ring of stones rises under the middle of
    // the enemy line. One thrown spark catches the tinder, the fire roars up
    // through the line on the hit, and the stack falls outward for the second.
    float SculptCinderImp(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.24f,.14f),stone=Rgb(.4f,.39f,.38f),straw=Rgb(.7f,.58f,.3f),soot=Rgb(.12f,.1f,.1f),white=Colors.White.Lerp(light,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),lit=.55f,roar=hit-.12f-born,land=hit-born,fell=land+.2f;
        c.Beats(formed:born+.5f,act:hit-.12f,settle:hit+.3f,end:hit+1.35f);
        var dir=K7Dir(c);
        float size=Math.Clamp(c.Spread/3,1,1.45f),ceiling=(c.Who.Enemy?4.4f:5.4f)/size;
        var s=c.Stage(born,c.Centre,Heading(dir),size);
        Ground(s,Vector3.Zero,3.2f,main,light,false,land+1.3f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*2.4f,Vector3.Zero,Vector3.Zero,-SZ*2.6f]);
        rise.PathAt.AddRange([.03f,.34f,land+.75f,land+1.05f]);
        Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9;
            R(s.Ovoid($"Hearthstone {i}",new(1.32f*MathF.Cos(a),1.32f*MathF.Sin(a),.14f),new Vector3(-MathF.Sin(a),MathF.Cos(a),.1f),.36f+.06f*(i%3),.56f,
                i%2==0?stone:stone*.8f,Surface.Runestone),.02f*i).Segments=10;
        }
        // Seven logs lean together. Each hinges at its foot so the stack can fall outward.
        var apex=new Vector3(0,0,2.1f);
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7+.2f,late=.06f+.03f*i,flat=102+5*(i%3);
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*.98f+SZ*.05f;
            var tip=apex-radial*.12f+tangent*.14f+SZ*(.12f*(i%3));
            var log=R(s.Limb($"Log {i}",foot,tip,.3f,i%2==0?bark:bark*.82f,Surface.Bark),late);
            log.Segments=9;log.Hinge=tangent;
            log.Turn.AddRange([(0,0),(fell-late-.02f,0),(fell-late+.2f,flat),(fell-late+.27f,flat-5)]);
            float kindled=roar-.06f;
            var scorch=R(s.Limb($"Burning {i}",foot,tip,.35f,main,Surface.Plasma,.55f),kindled);
            scorch.FadeIn=.2f;scorch.UvScroll=new(.1f,.5f);scorch.Hinge=tangent;
            scorch.Turn.AddRange([(0,0),(fell-kindled-.02f,0),(fell-kindled+.2f,flat),(fell-kindled+.27f,flat-5)]);
        }
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.5f,b=a+2.5f;
            var twig=R(s.Limb($"Kindling {i}",new(.75f*MathF.Cos(a),.75f*MathF.Sin(a),.12f),new(.4f*MathF.Cos(b),.4f*MathF.Sin(b),.55f+.12f*(i%3)),.08f,
                i%2==0?straw:bark,Surface.Bark),.1f+.02f*i);
            twig.Segments=6;twig.Lavish=i%2==1;
        }
        R(s.Ovoid("Tinder",new(0,0,.3f),SZ,.6f,.36f,straw,Surface.Bark),.1f);

        // One spark from the imp's hand to the tinder.
        float back=Math.Max(2,c.Line.Length())/size;
        var hand=new Vector3(-back+.5f,0,1.2f/size);
        var nest=new Vector3(0,0,.42f);
        var spark=s.Light("Spark",hand,.7f,white,Surface.Starburst,1);
        Arc(spark,hand,nest,1.4f,10);
        Brief(spark,lit-.3f,.3f);
        var tail=s.Light("Spark trail",hand,.9f,light,Surface.Spark,.7f);
        Arc(tail,hand,nest,1.4f,10);
        Brief(tail,lit-.27f,.3f);tail.Lavish=true;
        var kindle=R(s.Light("First flame",new(0,0,.8f),1.3f,light,Surface.Flame,.95f),lit);
        kindle.Sizes.AddRange([(0,.2f),(.12f,.8f),(roar-lit,1.3f),(roar-lit+.1f,2.4f)]);
        kindle.EndAtDuration=true;kindle.Duration=fell-lit+.1f;kindle.FadeOut=.15f;
        var heart=R(s.Light("Heart",new(0,0,.5f),1.7f,main,Surface.Corona,.7f),lit);
        heart.FadeIn=.2f;heart.Sparks=(light,36,2.2f,1.5f);
        heart.EndAtDuration=true;heart.Duration=land+.7f-lit;
        for(int i=0;i<2;i++){
            var wisp=s.Light($"First smoke {i}",new(0,0,1.6f),1.2f+.3f*i,soot,Surface.Smoke,.5f);
            wisp.Blend=Blend.Alpha;Brief(wisp,lit+.1f+.18f*i,.7f,.5f);wisp.Travel=new Vector3(.3f,0,1.6f);wisp.Lavish=i==1;
        }

        // The roar: three tongues one above the other, a rush of heat and a ring across the floor.
        for(int i=0;i<3;i++){
            var blaze=R(s.Light($"Blaze {i}",new(0,0,ceiling*(.26f+.25f*i)),3.4f-.6f*i,i==0?white:i==1?light:main,Surface.Flame,1));
            Brief(blaze,roar+.04f*i,fell-roar+.18f,.25f);
        }
        Brief(R(s.Streak("Updraft",new(0,0,.6f),new(0,0,ceiling),2.4f,light,.9f)),roar,.5f,.3f);
        Brief(s.Light("Whoosh",new(0,0,1.4f),6,white,Surface.Starburst,1),land-.02f,.32f,.3f);
        Brief(s.Floor("Heat ring",new(0,0,.14f),7,main,Surface.Wave,.9f),land,.55f,.12f);

        // The second hit: the stack goes over and throws its embers.
        Brief(s.Light("Collapse",new(0,0,.9f),5,light,Surface.Starburst,1),fell-.02f,.3f,.3f);
        Brief(s.Floor("Ember ring",new(0,0,.16f),6.4f,light,Surface.Wave,.85f),fell,.5f,.12f).Lavish=true;
        for(int i=0;i<12;i++){
            float a=i*2.399963f,far=1.6f+.5f*(i%4),girth=.16f+.05f*(i%3);
            var ember=s.Add($"Ember {i}",Shape.Sphere,default,girth,girth,i%3==0?white:light,Surface.Plasma,default,.95f);
            ember.Segments=8;
            Arc(ember,new(0,0,.8f),new(far*MathF.Cos(a),far*MathF.Sin(a),.12f),1.6f+.4f*(i%3),8);
            Brief(ember,fell+.012f*i,.6f+.05f*(i%4));ember.Lavish=i>6;
        }
        var coals=s.Floor("Coals",new(0,0,.1f),2.8f,main*.8f,Surface.Stud,.5f);
        coals.StartAt=fell;coals.FadeIn=.15f;
        for(int i=0;i<3;i++){
            var plume=s.Light($"Smoke {i}",new(.3f*(i-1),0,1.2f),2+.4f*i,soot,Surface.Smoke,.6f);
            plume.Blend=Blend.Alpha;Brief(plume,fell+.08f*i,.95f,.5f);plume.Travel=new Vector3(.3f,0,1.8f);plume.Lavish=i==1;
        }
        s.Lasts(land+1.33f);

        var each=c.Stage(hit,Vector3.Zero);
        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            Brief(each.Light($"Lick {m}",foe+SZ*1.1f,2.6f,light,Surface.Flame,1),0,.4f,.4f);
            Brief(each.Light($"Sear {m}",foe+SZ*1,2.4f,white,Surface.Starburst,.95f),-.02f,.24f,.3f);
            Brief(each.Floor($"Burn {m}",foe+SZ*.09f,2.8f,main,Surface.Fracture,.95f),0,.9f);
            Brief(each.Light($"Cinders {m}",foe+SZ*1,2.2f,light,Surface.Starburst,.9f),.2f,.24f,.3f);
            var reek=each.Light($"Reek {m}",foe+SZ*1.2f,2,soot,Surface.Smoke,.5f);
            reek.Blend=Blend.Alpha;Brief(reek,.25f,.8f,.6f);reek.Travel=SZ;reek.Lavish=true;
        }
        each.Lasts(1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.4f,0,.55f,6);
        Scatter(fx,c.Pal,Up*.5f,0,.9f,44);
        Quake(c,born+.03f,.05f,.3f);
        return born+lit-.3f;
    }

    // ── Briar Champion · Razor axe · hedge ───────────────────────────────────
    // The champion runs in. On the blow a briar hedge of crossing canes tears
    // up out of the floor along the whole enemy line, and a fifth of a second
    // later every cane whips across the line again before the hedge withers.
    float SculptBriarChampion(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cane=Rgb(.2f,.26f,.13f),old=Rgb(.3f,.22f,.14f),leaf=Rgb(.2f,.42f,.14f),thorn=Rgb(.8f,.74f,.56f),rose=Rgb(.78f,.08f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),rip=hit-born,lash=rip+.2f;
        c.Beats(formed:hit-.2f,act:hit-.12f,settle:hit+.3f,end:hit+1.3f);
        var axis=K7Axis(c);
        float span=c.Spread*1.8f;
        var s=c.Stage(born,c.Centre,Heading(axis));
        Ground(s,Vector3.Zero,span*.62f,main,light,false,rip+1.25f);
        int count=Math.Clamp((int)MathF.Round(span/.8f),6,10);
        for(int i=0;i<count;i++){
            float x=(i+.5f)/count*span-span*.5f;
            // The tear starts where the blow lands and runs out to both ends.
            float late=.016f*MathF.Abs(i-(count-1)*.5f);
            for(int side=-1;side<=1;side+=2){
                var foot=new Vector3(x-.3f*side,side*.42f,0);
                var hub=s.Hub($"Cane {i}/{side}",foot);
                hub.Path.AddRange([foot-SZ*2.2f,foot,foot,foot-SZ*2.4f]);
                hub.PathAt.AddRange([rip-.16f+late,rip+late*.4f,rip+.75f+late,rip+1.02f+late]);
                // It rocks back, then whips across the line for the second hit.
                hub.Hinge=SX;
                hub.Turn.AddRange([(0,0),(lash-.1f,0),(lash-.03f,-side*14),(lash+.05f,side*36),(lash+.24f,0)]);
                Vector3[] run=[foot,new(x-.18f*side,side*.3f,.72f),new(x+.05f*side,side*.04f,1.36f),new(x+.3f*side,-side*.32f,1.78f)];
                for(int j=1;j<run.Length;j++)
                    On(s.Limb($"Stem {i}/{side}/{j}",run[j-1],run[j],.19f-.035f*j,(i+j)%2==0?cane:old,Surface.Bark,kind:j==3?Shape.Cone:Shape.Cylinder),hub).Segments=8;
                for(int k=0;k<2;k++){
                    var at=run[k+1].Lerp(run[k],.25f);
                    var outward=new Vector3(.3f*(k*2-1),side*(k==1?-.5f:.6f),.5f).Normalized();
                    On(s.Limb($"Thorn {i}/{side}/{k}",at,at+outward*.4f,.1f,thorn,Surface.Ivory,kind:Shape.Cone),hub).Segments=6;
                }
                if(side>0){
                    var blade=On(K7Card(s,$"Leaf {i}",run[2]+new Vector3(0,.24f,.1f),SX,new Vector3(0,.5f,1),.4f,.66f,leaf,Surface.Leaf),hub);
                    blade.Lavish=i%2==1;
                }
                if(i%3==1&&side>0){
                    var bloom=run[3]+SZ*.05f;
                    On(s.Ovoid($"Rose {i}",bloom,SZ,.34f,.28f,rose,Surface.Plasma),hub).Segments=10;
                    for(int k=0;k<3;k++){
                        float a=k*MathF.Tau/3;
                        var petal=On(s.Ovoid($"Petal {i}/{k}",bloom+new Vector3(.14f*MathF.Cos(a),.14f*MathF.Sin(a),-.04f),new Vector3(MathF.Cos(a),MathF.Sin(a),.6f),.22f,.3f,
                            rose*.85f,Surface.Plasma),hub);
                        petal.Segments=8;petal.Lavish=k>0;
                    }
                }
            }
        }
        Brief(s.Streak("Rip line",new(-span*.5f,0,.2f),new(span*.5f,0,.2f),1.4f,light,.9f),rip-.03f,.36f,.3f);
        Brief(s.Floor("Torn ring",new(0,0,.14f),span*1.3f,main,Surface.Wave,.85f),rip,.5f,.15f);
        for(int i=0;i<8;i++){
            float x=((i+.5f)/8-.5f)*span,toss=i%2==0?1:-1;
            var clod=s.Add($"Clod {i}",Shape.Cone,default,.22f+.06f*(i%3),.4f,old*.8f,Surface.Runestone,new(i*40,30,i*70));
            clod.Segments=6;
            Arc(clod,new(x,0,.2f),new(x+.2f,toss*(1.1f+.2f*(i%3)),.1f),.9f+.2f*(i%3),8);
            Brief(clod,rip+.01f*i,.5f);clod.SwingDegrees=260;clod.Lavish=i>3;
        }
        s.Lasts(rip+1.3f);

        var acrossW=W(Vector3.Up.Cross(axis));
        var each=c.Stage(hit,Vector3.Zero);
        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            Brief(each.Light($"Gash {m}",foe+SZ*1,2.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),-.02f,.24f,.3f);
            for(int k=-1;k<=1;k+=2)
                Brief(each.Streak($"Rake {m}/{k}",foe-acrossW*(.8f*k)+SZ*1.7f,foe+acrossW*(.6f*k)+SZ*.4f,.6f,k<0?main:light,.9f),.01f,.26f,.5f);
            Brief(each.Light($"Whip {m}",foe+SZ*1.1f,2.4f,light,Surface.Starburst,.95f),.19f,.24f,.3f);
            Brief(each.Streak($"Lash {m}",foe+acrossW*.9f+SZ*1.5f,foe-acrossW*.9f+SZ*.7f,.7f,main,.9f),.19f,.24f,.5f);
            for(int k=0;k<2;k++){
                var fall=K7Card(each,$"Petal fall {m}/{k}",foe+new Vector3(.3f*(k*2-1),0,1.5f),SX,SZ,.2f,.26f,rose,Surface.Leaf);
                Brief(fall,.2f+.05f*k,.7f);fall.Travel=new Vector3(.3f*(k*2-1),.2f,-1.2f);fall.SwingDegrees=200;fall.Lavish=true;
            }
        }
        each.Lasts(.95f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,36,true);
        Quake(c,born+.02f,.06f,.3f);
        return hit;
    }

    // ── Veil Dancer · Enthrall · music box ───────────────────────────────────
    // A round jewelled music box rises in the lane before the enemy. Its lid
    // lifts, a little veiled dancer turns on her spindle while the crank winds,
    // and ribbons of light run out to every foe and tie into a bow on the hit.
    float SculptVeilDancer(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rosewood=Rgb(.42f,.12f,.16f),gilt=Rgb(.92f,.72f,.3f),velvet=Rgb(.5f,.06f,.14f),china=Rgb(.94f,.9f,.88f),blush=Rgb(.98f,.62f,.74f),
            silver=Rgb(.74f,.78f,.86f),satin=Rgb(.94f,.5f,.66f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),open=.42f,spool=hit-.32f-born,land=hit-born;
        c.Beats(formed:born+.78f,act:hit-.32f,settle:hit+.1f,end:hit+1.2f);
        var dir=K7Dir(c);
        const float size=1.45f,wide=1.5f,tall=.62f,foot=.14f,rimZ=foot+tall;
        var seat=c.Centre-dir*Math.Min(c.Spread+1.1f,Math.Max(1.6f,c.Line.Length()*.5f));
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,2.3f,main,light,true,land+1.15f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*1.7f,Vector3.Zero,Vector3.Zero,-SZ*1.9f]);
        rise.PathAt.AddRange([.04f,.34f,land+.62f,land+.92f]);
        Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
        R(s.Add("Box",Shape.Cylinder,new(0,0,foot+tall*.5f),wide,tall,rosewood,Surface.Runestone)).Segments=24;
        for(int i=0;i<3;i++){
            var band=R(s.Add($"Gilt band {i}",Shape.Torus,new(0,0,foot+tall*(i*.5f)),wide+.02f,wide+.02f,gilt,Surface.Mint),.02f*i);
            band.Thickness=i==1?.05f:.08f;band.Segments=28;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.785f;
            R(s.Ovoid($"Foot {i}",new(.56f*MathF.Cos(a),.56f*MathF.Sin(a),.08f),SZ,.2f,.18f,gilt,Surface.Mint),.02f*i).Segments=10;
        }
        Color[] jewels=[Rgb(.85f,.1f,.2f),Rgb(.1f,.7f,.66f),Rgb(.95f,.66f,.12f)];
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            R(s.Ovoid($"Jewel {i}",radial*(wide*.5f)+SZ*(foot+tall*.5f),radial,.2f,.12f,jewels[i%3],Surface.Plasma),.05f+.02f*i).Segments=10;
            var wink=R(s.Light($"Jewel light {i}",radial*(wide*.5f+.06f)+SZ*(foot+tall*.5f),.36f,jewels[i%3].Lerp(Colors.White,.4f),Surface.Spark,.8f),.1f+.02f*i);
            wink.FlashEvery=.5f;wink.FlashOn=.3f;wink.Lavish=i%2==1;
        }
        // The lid hinges on the far side, so it opens away from the caster and shows the dancer.
        var hingeAt=new Vector3(wide*.5f,0,rimZ);
        var lid=R(s.Hub("Lid",hingeAt));
        lid.Hinge=SY;
        lid.Turn.AddRange([(0,0),(open,0),(open+.3f,104),(land+.42f,104),(land+.6f,0)]);
        Piece L(Piece p){On(p,lid);return p;}
        L(s.Add("Lid plate",Shape.Cylinder,new(0,0,rimZ+.06f),wide+.06f,.12f,rosewood,Surface.Runestone)).Segments=24;
        L(s.Ovoid("Lid dome",new(0,0,rimZ+.12f),SZ,wide*.8f,.36f,rosewood*.9f,Surface.Runestone)).Segments=16;
        var trim=L(s.Add("Lid trim",Shape.Torus,new(0,0,rimZ+.12f),wide+.06f,wide+.06f,gilt,Surface.Mint));
        trim.Thickness=.06f;trim.Segments=28;
        L(s.Ovoid("Finial",new(0,0,rimZ+.36f),SZ,.2f,.26f,gilt,Surface.Mint)).Segments=10;
        L(s.Add("Mirror",Shape.Disc,new(0,0,rimZ-.01f),wide*1.07f,wide*1.07f,silver,Surface.Stud,new(90,0,0),.5f));
        R(s.Add("Velvet",Shape.Cylinder,new(0,0,rimZ-.06f),wide*.86f,.06f,velvet,Surface.Plain)).Segments=20;

        // The dancer comes up as the lid lifts and turns until it shuts.
        var stand=new Vector3(0,0,rimZ+.02f);
        var down=stand-SZ*.98f;
        var twirl=R(s.Hub("Dancer",stand));
        twirl.Path.AddRange([down,down,stand,stand,down]);
        twirl.PathAt.AddRange([0,open+.1f,open+.38f,land+.3f,land+.46f]);
        twirl.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,Math.Max(0,t-open)*5.4f);
        Piece T(Piece p){On(p,twirl);return p;}
        T(s.Limb("Spindle",stand,stand+SZ*.16f,.05f,gilt,Surface.Mint)).Segments=6;
        T(s.Limb("Skirt",stand+SZ*.12f,stand+SZ*.6f,.5f,china,Surface.Ivory,kind:Shape.Cone)).Segments=12;
        T(s.Ovoid("Bodice",stand+SZ*.64f,SZ,.16f,.28f,blush,Surface.Ivory)).Segments=8;
        T(s.Ovoid("Head",stand+SZ*.86f,SZ,.15f,.17f,china,Surface.Ivory)).Segments=8;
        T(s.Ovoid("Hair",stand+new Vector3(-.03f,0,.93f),SZ,.13f,.11f,Rgb(.2f,.12f,.1f),Surface.Runestone)).Segments=8;
        for(int side=-1;side<=1;side+=2){
            T(s.Limb($"Arm {side}",stand+new Vector3(0,side*.07f,.72f),stand+new Vector3(.05f,side*.3f,1),.04f,china,Surface.Ivory)).Segments=6;
            T(K7Card(s,$"Veil {side}",stand+new Vector3(-.22f,side*.18f,.74f),new Vector3(-1,side*.3f,0),SZ,.5f,.5f,blush.Lerp(Colors.White,.3f),Surface.Silk));
        }
        // The crank on the flank winds the whole time the lid is up.
        var crankAt=new Vector3(0,-wide*.5f-.22f,foot+tall*.55f);
        R(s.Limb("Axle",new(0,-wide*.5f+.02f,foot+tall*.55f),crankAt,.07f,gilt,Surface.Mint)).Segments=6;
        var crank=R(s.Hub("Crank",crankAt));
        crank.Hinge=SY;
        crank.Turn.AddRange([(0,0),(open,0),(open+.35f,620),(land,1500),(land+.4f,1800)]);
        On(s.Limb("Crank arm",crankAt,crankAt+SX*.24f,.06f,gilt,Surface.Mint),crank).Segments=6;
        On(s.Ovoid("Crank knob",crankAt+new Vector3(.24f,-.08f,0),SY,.12f,.16f,china,Surface.Ivory),crank).Segments=8;
        for(int i=0;i<5;i++){
            var note=s.Light($"Note {i}",new(.2f*MathF.Cos(i*2.1f),.2f*MathF.Sin(i*2.1f),rimZ+.6f),.42f,light,Surface.Spark,.9f);
            Brief(note,open+.3f+.14f*i,.7f,.6f);
            note.Travel=new Vector3(.3f*MathF.Cos(i*1.7f),.3f*MathF.Sin(i*1.7f),1.5f);note.FlashEvery=.16f;note.FlashOn=.11f;note.Lavish=i>1;
        }
        s.Lasts(land+1.15f);

        // The ribbons run out in world axes and the bows stay tied until the stage ends.
        var loom=c.Stage(born,Vector3.Zero);
        var spoolAt=W(seat)+SZ*((rimZ+.75f)*size);
        var faceW=W(-dir);
        var sideW=new Vector3(-faceW.Y,faceW.X,0);
        var ribbon=light.Lerp(blush,.55f);
        int n=0;
        foreach(int m in c.Marks){
            // The knot sits at the throat, in front of the unit and below its name plate.
            var knot=W(Places[m]-dir*.4f)+SZ*(Math.Max(bodies[m],1)*.8f);
            const int pieces=7;
            for(int j=0;j<pieces;j++){
                float t0=j/(float)pieces,t1=(j+1)/(float)pieces;
                var a=spoolAt.Lerp(knot,t0)+SZ*(4*t0*(1-t0)*1.2f);
                var b=spoolAt.Lerp(knot,t1)+SZ*(4*t1*(1-t1)*1.2f);
                float at=spool+.3f*t0+.02f*n;
                var length=loom.Streak($"Ribbon {m}/{j}",a,b,.34f,ribbon,.85f);
                Brief(length,at,land-at+.3f);length.Lavish=j%2==1;
            }
            for(int side=-1;side<=1;side+=2){
                var loop=loom.Add($"Bow loop {m}/{side}",Shape.Torus,knot+sideW*(side*.26f)+SZ*.04f,.46f,.46f,satin,Surface.Plasma,K7Pose(sideW*side+SZ*.25f,faceW));
                loop.Thickness=.24f;loop.Segments=14;
                Sprout(loop,land-.02f,.12f,.15f);
                var end=loom.Limb($"Bow tail {m}/{side}",knot,knot+sideW*(side*.22f)-SZ*.42f,.1f,satin*.9f,Surface.Plasma,kind:Shape.Cone);
                end.Segments=6;Sprout(end,land,.12f,.15f);
            }
            var tie=loom.Ovoid($"Bow knot {m}",knot,faceW,.2f,.18f,satin,Surface.Plasma);
            tie.Segments=8;Sprout(tie,land-.02f,.1f,.15f);
            Brief(loom.Light($"Tied {m}",knot,1.8f,light,Surface.Starburst,.9f),land-.02f,.26f,.3f);
            Brief(loom.Floor($"Spell ring {m}",W(Places[m])+SZ*.1f,2.6f,main,Surface.Wave,.8f),land,.5f,.2f).Lavish=n>0;
            n++;
        }
        loom.Lasts(land+1.1f);
        return born+spool;
    }

    // ── Plague Hound · Rabid bite · rats ─────────────────────────────────────
    // The hound runs in. A sewer grate in the cracked floor beside it is thrown
    // open and a dozen rats pour out, cross the floor and swarm up every foe as
    // the bite lands, then drop away.
    float SculptPlagueHound(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.17f,.17f,.19f),rust=Rgb(.36f,.2f,.12f),stone=Rgb(.36f,.36f,.34f),fur=Rgb(.3f,.26f,.22f),dun=Rgb(.4f,.33f,.25f),skin=Rgb(.8f,.56f,.56f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.75f),burst=.1f,land=hit-born;
        c.Beats(formed:born+.25f,act:hit-.32f,settle:hit+.1f,end:hit+1.15f);
        var dir=K7Dir(c);
        // The grate opens before the line, to the side the hound does not run through.
        var flank=Vector3.Up.Cross(dir);
        float lean=(Places[c.Marks[0]]-c.Centre).Dot(flank);
        var pit=W(c.Centre-dir*1.6f+flank*((lean>=0?-1:1)*1.25f));
        var s=c.Stage(born,Vector3.Zero);
        Ground(s,pit,2.2f,main,light,false,land+1.1f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var block=s.Add($"Collar {i}",Shape.BevelBlock,pit+new Vector3(1.08f*MathF.Cos(a),1.08f*MathF.Sin(a),.1f),.74f,.3f,i%2==0?stone:stone*.82f,
                Surface.Masonry,new(0,0,Mathf.RadToDeg(a)+90));
            block.StartAt=.012f*i;block.FadeIn=.12f;
        }
        var hole=s.Floor("Sewer",pit+SZ*.07f,2,Rgb(.01f,.02f,.01f),Surface.Veil,.95f);
        hole.Blend=Blend.Alpha;hole.StartAt=burst;hole.FadeIn=.08f;
        var reek=s.Floor("Sewer glow",pit+SZ*.08f,1.9f,main*.7f,Surface.Stud,.5f);
        reek.StartAt=burst;reek.FadeIn=.2f;
        var hingeAt=pit+new Vector3(-.84f,0,.13f);
        var lid=s.Hub("Grate",hingeAt);
        lid.Hinge=SY;
        lid.Turn.AddRange([(0,0),(burst,0),(burst+.11f,-120),(burst+.2f,-106),(land+.5f,-106),(land+.66f,0)]);
        Piece G(Piece p){On(p,lid);p.FadeIn=.12f;return p;}
        var rim=G(s.Add("Grate rim",Shape.Torus,pit+SZ*.13f,1.7f,1.7f,iron,Surface.Runestone));
        rim.Thickness=.1f;rim.Segments=28;
        for(int k=-2;k<=2;k++){
            float x=k*.3f,r=MathF.Sqrt(.72f-x*x)*.98f;
            G(K7Beam(s,$"Grate bar {k}",pit+new Vector3(x,-r,.13f),pit+new Vector3(x,r,.13f),.09f,k%2==0?iron:rust,Surface.Runestone));
        }
        for(int side=-1;side<=1;side+=2)
            G(s.Limb($"Hinge pin {side}",hingeAt+new Vector3(0,side*.12f,0),hingeAt+new Vector3(0,side*.34f,0),.12f,rust,Surface.Runestone)).Segments=8;
        Brief(s.Light("Clang",hingeAt+SZ*.5f,2.2f,Colors.White.Lerp(light,.4f),Surface.Starburst,.9f),burst+.09f,.2f,.4f);
        for(int i=0;i<3;i++){
            var fume=s.Light($"Miasma {i}",pit+SZ*.4f,1.6f+.4f*i,main,Surface.Smoke,.5f);
            Brief(fume,burst+.1f+.16f*i,.9f,.5f);fume.Travel=new Vector3(.2f,0,1.5f);fume.Lavish=i==1;
        }

        const int pack=12;
        for(int i=0;i<pack;i++){
            int m=c.Marks[i%c.Marks.Length];
            var foe=W(Places[m]);
            float girth=Math.Clamp(bodies[m]/2.1f,.8f,1.5f),start=burst+.05f+.022f*i,a=i*2.399963f,skitter=i;
            var toward=(foe-pit) with{Z=0};
            float far=Math.Max(.6f,toward.Length());
            toward/=far;
            var sideways=new Vector3(-toward.Y,toward.X,0);
            float weave=(i%2==0?1:-1)*(.25f+.1f*(i%3)),reach=land-.06f+.012f*(i%4)-start;
            // Out of the sewer, across the floor on a weaving line, up the victim in a spiral, then off and into the ground.
            Vector3 Climb(float turn,float height)=>foe+new Vector3(MathF.Cos(a+turn),MathF.Sin(a+turn),0)*(.42f*girth)+SZ*height;
            var rat=s.Hub($"Rat {i}",pit);
            rat.Path.AddRange([pit-SZ*.5f,pit+toward*.7f+SZ*.16f,pit+toward*(far*.5f)+sideways*weave+SZ*.12f,foe-toward*(.55f*girth)+SZ*.12f,
                Climb(.6f,.5f*girth),Climb(1.8f,.95f*girth),Climb(3.1f,1.25f*girth),Climb(4.3f,.7f*girth),
                foe+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.5f-SZ*.4f]);
            rat.PathAt.AddRange([0,.09f,reach*.5f,reach-.07f,reach,reach+.14f,reach+.3f,reach+.44f,reach+.62f]);
            rat.StartAt=start;rat.EndAtDuration=true;rat.Duration=reach+.7f;
            var last=pit;
            float yaw=MathF.Atan2(toward.Y,toward.X);
            // It faces the way it runs and bounces as it goes.
            rat.Animate=(p,t)=>{
                var now=p.Node.Position;
                var stride=now-last;
                if(stride.LengthSquared()>.00002f)yaw=MathF.Atan2(stride.Y,stride.X);
                last=now;
                p.Node.Basis=new Basis(SZ,yaw).Scaled(Vector3.One*1.15f);
                p.Node.Position=now+SZ*(.04f*MathF.Abs(MathF.Sin(t*38+skitter)));
            };
            var coat=i%3==0?dun:fur;
            Piece P(Piece p){On(p,rat);return p;}
            P(s.Ovoid($"Rat body {i}",pit+new Vector3(-.04f,0,.12f),SX,.2f,.42f,coat,Surface.Plasma)).Segments=10;
            P(s.Ovoid($"Rat head {i}",pit+new Vector3(.22f,0,.13f),SX,.13f,.2f,coat,Surface.Plasma)).Segments=8;
            P(s.Limb($"Rat tail {i}",pit+new Vector3(-.22f,0,.1f),pit+new Vector3(-.58f,.05f,.14f),.035f,skin,Surface.Ivory)).Segments=6;
            var ears=P(s.Ovoid($"Rat ears {i}",pit+new Vector3(.17f,0,.21f),SY,.07f,.2f,skin,Surface.Ivory));
            ears.Segments=8;ears.Lavish=i%2==1;
            P(s.Light($"Rat eyes {i}",pit+new Vector3(.27f,0,.17f),.22f,light,Surface.Spark,.95f)).Lavish=i%2==1;
        }

        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            Brief(s.Light($"Bites {m}",foe+SZ*1,2.4f,light,Surface.Starburst,.95f),land-.02f,.26f,.3f);
            var taint=s.Floor($"Taint {m}",foe+SZ*.07f,2.6f,main*.5f,Surface.Veil,.7f);
            taint.StartAt=land;taint.FadeIn=.15f;
            Brief(s.Floor($"Plague ring {m}",foe+SZ*.11f,3,main,Surface.Wave,.85f),land,.5f,.15f);
            for(int i=0;i<3;i++){
                var sick=s.Light($"Sickness {m}/{i}",foe+new Vector3(.3f*(i-1),0,.6f+.3f*i),1.6f,main,Surface.Smoke,.45f);
                Brief(sick,land+.06f*i,.8f,.6f);sick.Travel=SZ*.9f;sick.Lavish=i>0;
            }
        }
        s.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,4);
        Quake(c,born+burst,.05f,.2f);
        return hit;
    }

    // ── Wandering Shade · Shadow prison · cage ───────────────────────────────
    // A tall iron birdcage comes down on its chain and hangs over the enemy
    // line with its door open. On the hit it drops the last of the way, the
    // door slams, the lock turns and shadow pools inside.
    float SculptWanderingShade(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.15f,.15f,.19f),worn=Rgb(.24f,.24f,.3f),brass=Rgb(.82f,.62f,.24f),dusk=Rgb(.03f,.02f,.06f),pallid=Rgb(.45f,.43f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),drop=hit-.09f-born,land=hit-born;
        c.Beats(formed:born+.42f,act:hit-.09f,settle:hit+.28f,end:hit+1.3f);
        var dir=K7Dir(c);
        float round=c.Spread*.92f,tall=c.Who.Enemy?2.8f:3.2f,dome=c.Who.Enemy?.95f:1.15f;
        const float hover=1.25f,gap=.4f;
        var s=c.Stage(born,c.Centre,Heading(dir));
        var shade=s.Floor("Cage shadow",new(0,0,.05f),round*2.5f,dusk,Surface.Veil,.8f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        var hang=s.Hub("Hang",default);
        hang.Path.AddRange([SZ*4.4f,SZ*hover,SZ*hover,SZ*(hover*.7f),Vector3.Zero,SZ*.07f,Vector3.Zero,Vector3.Zero,SZ*4.6f]);
        hang.PathAt.AddRange([0,.36f,drop,drop+.045f,land,land+.05f,land+.1f,land+.85f,land+1.2f]);
        // It sways on the chain while it hangs.
        hang.Animate=(p,t)=>{if(t>.36f&&t<drop)p.Node.Basis=new Basis(SX,.035f*MathF.Sin(t*5.5f))*new Basis(SY,.025f*MathF.Sin(t*4.1f+1));};
        Piece R(Piece p,float late=0){On(p,hang);p.StartAt=late;p.FadeIn=.18f;return p;}
        float[] levels=[.06f,tall*.5f,tall];
        for(int i=0;i<3;i++){
            var hoop=R(s.Add($"Hoop {i}",Shape.Torus,new(0,0,levels[i]),round*2,round*2,i==1?worn:iron,Surface.Runestone),.03f*i);
            hoop.Thickness=.05f;hoop.Segments=40;
        }
        // Thin bars all the way round, with a gap on the caster's side for the door.
        int bars=Math.Clamp((int)MathF.Round(MathF.Tau*round/.85f),14,26);
        for(int i=0;i<bars;i++){
            float a=i*MathF.Tau/bars;
            if(MathF.Abs(Mathf.Wrap(a-MathF.PI,-MathF.PI,MathF.PI))<gap+.05f)continue;
            var foot=new Vector3(round*MathF.Cos(a),round*MathF.Sin(a),0);
            R(s.Limb($"Bar {i}",foot+SZ*.06f,foot+SZ*tall,.075f,i%2==0?iron:worn,Surface.Runestone),.04f+.012f*i).Segments=6;
        }
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            Vector3 Curve(float f)=>new(round*MathF.Cos(a)*MathF.Cos(f),round*MathF.Sin(a)*MathF.Cos(f),tall+dome*MathF.Sin(f));
            for(int j=0;j<3;j++){
                var rib=R(s.Limb($"Dome rib {i}/{j}",Curve(j/3f*MathF.PI*.5f),Curve((j+1)/3f*MathF.PI*.5f),.07f,iron,Surface.Runestone),.1f+.02f*i);
                rib.Segments=6;rib.Lavish=i%2==1;
            }
        }
        var crown=new Vector3(0,0,tall+dome);
        R(s.Ovoid("Crown knob",crown,SZ,.34f,.3f,worn,Surface.Runestone),.14f).Segments=10;
        for(int k=0;k<6;k++){
            var link=R(s.Add($"Chain {k}",Shape.Torus,crown+SZ*(.28f+.27f*k),.3f,.3f,k%2==0?iron:worn,Surface.Runestone,new Vector3(90,0,k%2==0?0:90)),.14f+.01f*k);
            link.Thickness=.26f;link.Segments=12;
        }
        // The door stands open until the cage is down, then slams and locks.
        float hingeAngle=MathF.PI-gap,latchAngle=MathF.PI+gap;
        var hingeFoot=new Vector3(round*MathF.Cos(hingeAngle),round*MathF.Sin(hingeAngle),0);
        var latch=new Vector3(round*MathF.Cos(latchAngle),round*MathF.Sin(latchAngle),0);
        var door=R(s.Hub("Door",hingeFoot));
        door.Hinge=SZ;
        door.Turn.AddRange([(0,-78),(land+.08f,-78),(land+.17f,4),(land+.23f,0)]);
        Piece D(Piece p){On(p,door);p.FadeIn=.18f;return p;}
        for(int k=0;k<=4;k++){
            float a=hingeAngle+2*gap*k/4;
            var foot=new Vector3(round*MathF.Cos(a),round*MathF.Sin(a),0);
            bool post=k==0||k==4;
            D(s.Limb($"Door bar {k}",foot+SZ*.1f,foot+SZ*(tall-.1f),post?.11f:.07f,post?worn:iron,Surface.Runestone)).Segments=6;
        }
        for(int k=0;k<3;k++){
            float z=k==0?.5f:k==1?tall*.5f:tall-.5f;
            D(s.Limb($"Door band {k}",hingeFoot+SZ*z,latch+SZ*z,.08f,worn,Surface.Runestone)).Segments=6;
        }
        var outward=new Vector3(MathF.Cos(latchAngle),MathF.Sin(latchAngle),0);
        var lockAt=latch+outward*.14f+SZ*(tall*.5f-.22f);
        var bolt=D(s.Hub("Lock",lockAt));
        bolt.Hinge=outward;
        bolt.Turn.AddRange([(0,0),(land+.24f,0),(land+.36f,90)]);
        On(s.Add("Padlock",Shape.BevelBlock,lockAt,.34f,.3f,brass,Surface.Mint,K7Pose(new Vector3(-outward.Y,outward.X,0),SZ)),bolt);
        var shackle=On(s.Add("Shackle",Shape.Torus,lockAt+SZ*.2f,.26f,.26f,pallid,Surface.Runestone,K7Pose(new Vector3(-outward.Y,outward.X,0),outward)),bolt);
        shackle.Thickness=.24f;shackle.Segments=12;
        Brief(s.Light("Latch glint",latch+outward*.2f+SZ*(tall*.5f),1.4f,light,Surface.Starburst,.95f),land+.22f,.22f,.3f);

        // The landing and the dark that gathers inside.
        Brief(s.Floor("Clang ring",new(0,0,.12f),round*2.8f,main,Surface.Wave,.9f),land,.55f,.12f);
        Brief(s.Light("Clang",new(-round,0,.5f),3.2f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),land-.02f,.28f,.3f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var puff=s.Light($"Landing dust {i}",new(round*MathF.Cos(a),round*MathF.Sin(a),.3f),1.5f,pallid,Surface.Smoke,.45f);
            puff.Blend=Blend.Alpha;Brief(puff,land+.01f*i,.7f,.5f);puff.Travel=new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.5f);puff.Lavish=i%2==1;
        }
        var pool=s.Floor("Shadow pool",new(0,0,.06f),round*2.1f,dusk,Surface.Veil,.9f);
        pool.Blend=Blend.Alpha;pool.StartAt=land;pool.FadeIn=.25f;pool.GrowFrom=.3f;pool.Duration=.4f;
        var gloom=s.Floor("Gloom",new(0,0,.08f),round*1.9f,main*.45f,Surface.Accretion,.6f);
        gloom.StartAt=land;gloom.FadeIn=.3f;gloom.SpinDegreesPerSecond=-50;
        var flank=Vector3.Up.Cross(dir);
        foreach(int m in c.Marks){
            var off=Places[m]-c.Centre;
            var foe=new Vector3(off.Dot(dir),off.Dot(flank),0);
            Brief(s.Light($"Hush {m}",foe+SZ*1.1f,2,light,Surface.Starburst,.85f),land,.26f,.3f);
            var seal=s.Floor($"Seal {m}",foe+SZ*.1f,2.4f,main,Surface.Sundial,.85f);
            Brief(seal,land,.9f,.4f);seal.SpinDegreesPerSecond=60;
            var wisp=s.Light($"Wisp {m}",foe+SZ*.5f,1.8f,dusk,Surface.Smoke,.6f);
            wisp.Blend=Blend.Alpha;Brief(wisp,land+.1f,.9f,.6f);wisp.Travel=SZ;wisp.Lavish=true;
        }
        s.Lasts(land+1.25f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,4);
        Scatter(fx,c.Pal,Up*.2f,0,.6f,20);
        return hit-.1f;
    }

    // ── Restless Spirit · Homeward lights · ferry ────────────────────────────
    // A pale punt with a curled prow glides out of the mist along the party's
    // front, a lantern on a post at its bow and a pole working at its stern.
    // As it passes, one small light for each ally steps ashore and goes home.
    float SculptRestlessSpirit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color plank=Rgb(.74f,.78f,.76f),grey=Rgb(.52f,.57f,.58f),dark=Rgb(.3f,.33f,.36f),brass=Rgb(.7f,.6f,.36f),mist=Rgb(.7f,.78f,.84f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),ashore=hit-.45f-born,land=hit-born;
        c.Beats(formed:born+.6f,act:hit-.45f,settle:hit+.1f,end:hit+1.35f);
        var face=c.Facing;
        var across=Vector3.Up.Cross(face);
        float lane=c.Spread+.6f,sweep=c.Spread+2.6f;
        var berth=c.Centre+face*lane;
        var s=c.Stage(born,berth,Heading(across));
        Ground(s,Vector3.Zero,c.Spread*.85f+1.2f,main,light,true,land+1.3f);
        var hull=s.Hub("Ferry",default);
        hull.Path.AddRange([new(-sweep,0,0),new(-.35f,0,0),new(.25f,0,0),new(sweep,0,0)]);
        hull.PathAt.AddRange([.05f,ashore,land+.3f,land+1.2f]);
        // It rides the water with a slow roll.
        hull.Animate=(p,t)=>{p.Node.Position+=SZ*(.04f*MathF.Sin(t*3.1f));p.Node.Basis=new Basis(SX,.03f*MathF.Sin(t*2.4f));};
        Piece R(Piece p,float late=0){On(p,hull);p.StartAt=late;p.FadeIn=.3f;p.FadeOut=.3f;return p;}
        for(int i=-1;i<=1;i++)
            R(K7Beam(s,$"Bottom {i}",new(-1.45f,.19f*i,.14f),new(1.3f-.15f*MathF.Abs(i),.19f*i,.14f),.17f,i==0?plank:grey,Surface.Plank));
        for(int side=-1;side<=1;side+=2)
        for(int row=0;row<2;row++){
            float z=.27f+.17f*row,flare=1+.1f*row;
            Vector3[] line=[new(-1.6f,side*.34f*flare,z+.04f),new(-.2f,side*.46f*flare,z),new(1,side*.31f*flare,z+.03f),new(1.62f,side*.05f,z+.2f+.1f*row)];
            for(int j=1;j<line.Length;j++)
                R(K7Beam(s,$"Strake {side}/{row}/{j}",line[j-1],line[j],.16f,(row+j)%2==0?plank:grey,Surface.Plank),.02f*j);
        }
        float[] thwartX=[-1.1f,-.35f,.4f,1],thwartW=[.36f,.44f,.42f,.3f];
        for(int i=0;i<4;i++)
            R(K7Beam(s,$"Thwart {i}",new(thwartX[i],-thwartW[i],.22f),new(thwartX[i],thwartW[i],.22f),.1f,dark),.03f*i);
        R(K7Beam(s,"Transom",new(-1.62f,-.36f,.34f),new(-1.62f,.36f,.34f),.3f,grey));
        // The prow curls up and back on itself.
        Vector3[] curl=[new(1.62f,0,.5f),new(1.86f,0,.95f),new(1.86f,0,1.4f),new(1.62f,0,1.68f),new(1.36f,0,1.56f),new(1.36f,0,1.32f)];
        for(int j=1;j<curl.Length;j++)
            R(s.Limb($"Prow {j}",curl[j-1],curl[j],.17f-.018f*j,j%2==0?grey:plank,Surface.Bark),.03f*j).Segments=8;
        R(s.Ovoid("Prow bead",curl[^1],SZ,.16f,.16f,plank,Surface.Ivory),.2f).Segments=8;
        // The pole works at the stern with no one holding it.
        var gripAt=new Vector3(-1.15f,.3f,1.2f);
        var punt=R(s.Hub("Pole",gripAt));
        punt.Hinge=SY;
        punt.Turn.AddRange([(0,-8),(.5f,10),(1,-8),(1.5f,10),(2,-8),(2.6f,8)]);
        var shaft=On(s.Limb("Pole shaft",new(-1.5f,.42f,-.35f),new(-.85f,.2f,2.75f),.06f,dark,Surface.Bark),punt);
        shaft.Segments=6;shaft.FadeIn=.3f;shaft.FadeOut=.3f;
        // The lantern hangs from a bracket on a post at the bow and swings a little.
        R(s.Limb("Lantern post",new(1.12f,0,.3f),new(1.12f,0,1.75f),.08f,dark,Surface.Bark),.1f).Segments=6;
        R(K7Beam(s,"Bracket",new(1.12f,0,1.72f),new(1.52f,0,1.72f),.07f,dark),.12f);
        var lampAt=new Vector3(1.5f,0,1.7f);
        var lamp=R(s.Hub("Lantern",lampAt));
        lamp.Hinge=SY;
        lamp.Turn.AddRange([(0,10),(.6f,-9),(1.2f,8),(1.8f,-7),(2.4f,6)]);
        Piece N(Piece p){On(p,lamp);p.FadeIn=.3f;p.FadeOut=.3f;return p;}
        var hanger=N(s.Add("Hanger",Shape.Torus,lampAt-SZ*.07f,.12f,.12f,brass,Surface.Mint,new(90,0,0)));
        hanger.Thickness=.3f;hanger.Segments=10;
        N(s.Limb("Lantern cap",lampAt-SZ*.2f,lampAt-SZ*.08f,.3f,brass,Surface.Mint,kind:Shape.Cone)).Segments=8;
        N(s.Add("Lantern base",Shape.Cylinder,lampAt-SZ*.52f,.26f,.05f,brass,Surface.Mint)).Segments=10;
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.785f;
            var corner=new Vector3(.11f*MathF.Cos(a),.11f*MathF.Sin(a),0);
            N(s.Limb($"Lantern bar {i}",lampAt+corner-SZ*.5f,lampAt+corner-SZ*.2f,.025f,brass,Surface.Mint)).Segments=6;
        }
        N(s.Light("Lantern flame",lampAt-SZ*.36f,.5f,light,Surface.Flame,1));
        N(s.Light("Lantern glow",lampAt-SZ*.36f,1.8f,light,Surface.Corona,.7f));
        N(s.Light("Lantern star",lampAt-SZ*.36f,.9f,Colors.White.Lerp(light,.4f),Surface.Starburst,.7f)).Lavish=true;
        for(int side=-1;side<=1;side+=2)
            R(s.Streak($"Wake {side}",new(-3.3f,side*.55f,.1f),new(-1.6f,side*.22f,.1f),.5f,main,.5f),.15f);
        var bow=R(s.Floor("Bow wave",new(1.3f,0,.09f),2.4f,main,Surface.Wave,.4f),.15f);
        bow.SpinDegreesPerSecond=30;
        for(int i=0;i<5;i++){
            var haze=s.Light($"Mist {i}",new(sweep*(-.8f+.4f*i),.3f*(i%2*2-1),.4f),2.8f,mist,Surface.Smoke,.3f);
            Brief(haze,.1f*i,1.7f,.7f);haze.Travel=SX*.7f;haze.Lavish=i%2==1;
        }
        s.Lasts(land+1.3f);

        // The lights sit along the thwarts, then take three steps to shore.
        var shore=c.Stage(born,Vector3.Zero);
        int count=c.Marks.Length,k=0;
        foreach(int m in c.Marks){
            float seatX=count==1?0:-.8f+1.5f*k/(count-1),leave=ashore+.03f*k;
            var aboard=On(s.Light($"Passenger {m}",new(seatX,0,.62f),.55f,Colors.White.Lerp(light,.5f),Surface.Spark,1),hull);
            aboard.StartAt=.2f;aboard.FadeIn=.3f;aboard.EndAtDuration=true;aboard.Duration=leave-.2f+.03f;aboard.FadeOut=.04f;
            var deck=W(berth+across*(seatX-.33f))+SZ*.62f;
            var home=W(Places[m]);
            var feet=home+SZ*.3f;
            var soul=shore.Light($"Homeward light {m}",deck,.6f,Colors.White.Lerp(light,.5f),Surface.Spark,1);
            for(int hop=0;hop<3;hop++)
                Arc(soul,deck.Lerp(feet,hop/3f),deck.Lerp(feet,(hop+1)/3f),.55f-.1f*hop,5);
            Brief(soul,leave,land-leave+.02f);soul.FadeOut=.06f;
            var halo=shore.Light($"Homeward glow {m}",deck,1.4f,light,Surface.Corona,.6f);
            halo.Path.AddRange(soul.Path);
            Brief(halo,leave,land-leave+.02f);halo.Lavish=true;

            Brief(shore.Light($"Welcome {m}",home+SZ*1,2.6f,light,Surface.Starburst,.8f),land-.02f,.36f,.3f);
            var hearth=shore.Floor($"Hearth {m}",home+SZ*.08f,2.6f,main*.7f,Surface.Stud,.5f);
            hearth.StartAt=land;hearth.FadeIn=.2f;
            var ring=shore.Floor($"Home ring {m}",home+SZ*.1f,3,light,Surface.Corona,.8f);
            Brief(ring,land,.9f,.3f);ring.SpinDegreesPerSecond=40;
            Brief(shore.Streak($"Rising {m}",home+SZ*.2f,home+SZ*3.2f,1,light,.7f),land,.6f,.4f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+k;
                var mote=shore.Light($"Ember of home {m}/{i}",home+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.36f,light,Surface.Spark,.9f);
                Brief(mote,land+.06f*i,.75f);mote.Travel=SZ*(1.6f+.2f*(i%2));mote.Lavish=i>1;
            }
            k++;
        }
        shore.Lasts(land+1.25f);
        return born+ashore;
    }

    // ── Stitched Horror · Meat hook · hook and chain ─────────────────────────
    // The horror runs in whirling a great butcher's hook on its chain, flings
    // it out past the farthest foe so that it bites the floor on the blow, and
    // hauls it back through every foe on the way to its hand.
    float SculptStitchedHorror(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.2f,.2f,.23f),rust=Rgb(.4f,.22f,.13f),steel=Rgb(.62f,.64f,.68f),dirt=Rgb(.45f,.4f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),fling=hit-.28f-born,land=hit-born,haul=land+.08f,back=land+.3f;
        c.Beats(formed:hit-.36f,act:hit-.28f,settle:hit+.32f,end:hit+1.15f);
        var dir=K7Dir(c);
        int id=c.Who.Id,first=c.Marks[0];
        var toward=(Places[first]-c.Source) with{Y=0};
        toward=toward.LengthSquared()>.01f?toward.Normalized():dir;
        // Where the horror stands for the blow, and its hand while it gets there.
        var grip=Places[first]-toward*1.45f;
        var hand=W(grip)+SZ*1.35f;
        Vector3 Hand()=>W(Figures.TryGetValue(id,out var body)&&IsInstanceValid(body)?body.Position:grip)+SZ*1.35f;
        var order=c.Marks.OrderByDescending(m=>Places[m].DistanceSquaredTo(grip)).ToArray();
        var beyond=(Places[order[0]]-grip) with{Y=0};
        beyond=beyond.LengthSquared()>.01f?beyond.Normalized():dir;
        var floor=W(Places[order[0]]+beyond*1.5f);
        var bite=floor+SZ*.25f;
        var s=c.Stage(born,Vector3.Zero);
        var stain=s.Floor("Drag stain",W(c.Centre)+SZ*.05f,c.Spread*2.4f,Rgb(.03f,.02f,.02f),Surface.Veil,.7f);
        stain.Blend=Blend.Alpha;stain.FadeIn=.2f;

        // One and a quarter turns overhead, the throw, the bite, then back through each foe.
        var hook=s.Hub("Hook",hand+SZ);
        for(int k=0;k<=10;k++){
            float a=k/10f*MathF.Tau*1.25f;
            hook.Path.Add(hand+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.05f+SZ);
            hook.PathAt.Add(fling*k/10f);
        }
        var loose=hook.Path[^1];
        for(int k=1;k<=9;k++){
            float t=k/9f;
            hook.Path.Add(loose.Lerp(bite,t)+SZ*(4*t*(1-t)*1.3f));
            hook.PathAt.Add(fling+(land-fling)*t);
        }
        hook.Path.Add(bite);hook.PathAt.Add(haul);
        var chest=order.Select(m=>W(Places[m])+SZ*(Math.Max(bodies[m],1)*.5f)).ToArray();
        var pass=new float[order.Length];
        float whole=0,gone=0;
        var prev=bite;
        for(int k=0;k<=order.Length;k++){var stop=k<order.Length?chest[k]:hand;whole+=prev.DistanceTo(stop);prev=stop;}
        prev=bite;
        for(int k=0;k<=order.Length;k++){
            var stop=k<order.Length?chest[k]:hand;
            gone+=prev.DistanceTo(stop);
            float moment=haul+(back-haul)*gone/Math.Max(.01f,whole);
            hook.Path.Add(stop);hook.PathAt.Add(moment);
            if(k<order.Length)pass[k]=moment;
            prev=stop;
        }
        hook.EndAtDuration=true;hook.Duration=back+.06f;
        // The shank always points away from the hand along the chain. The nose dips as it bites.
        hook.Animate=(p,t)=>{
            if(t<fling){
                float a=t/Math.Max(.01f,fling)*MathF.Tau*1.25f;
                p.Node.Position=Hand()+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.05f+SZ;
            }
            var pull=p.Node.Position-Hand();
            var x=pull.LengthSquared()>.01f?pull.Normalized():SX;
            var y=SZ.Cross(x);
            y=y.LengthSquared()>.01f?y.Normalized():SY;
            var z=x.Cross(y);
            float dip=t<land?0:t<haul?.6f*(t-land)/(haul-land):.6f;
            float size=1.45f*Math.Clamp(t/.12f,.3f,1);
            p.Node.Basis=(new Basis(x,y,z)*new Basis(SY,dip)).Scaled(Vector3.One*size);
        };
        var o=hook.Origin;
        Piece H(Piece p){On(p,hook);return p;}
        var swivel=H(s.Add("Swivel",Shape.Torus,o,.36f,.36f,iron,Surface.Runestone,new(90,0,0)));
        swivel.Thickness=.3f;swivel.Segments=12;
        H(s.Limb("Shank",o+SX*.12f,o+SX*.95f,.15f,iron,Surface.Runestone)).Segments=8;
        Vector3[] bend=[new(.95f,0,0),new(1.3f,0,-.14f),new(1.5f,0,-.46f),new(1.44f,0,-.82f),new(1.16f,0,-1.02f),new(.86f,0,-.94f)];
        for(int j=1;j<bend.Length;j++){
            float girth=.17f-.02f*j;
            H(s.Limb($"Hook {j}",o+bend[j-1],o+bend[j],girth,j%2==0?iron:rust,Surface.Runestone,kind:j==bend.Length-1?Shape.Cone:Shape.Cylinder)).Segments=8;
            if(j<bend.Length-1)H(s.Ovoid($"Hook joint {j}",o+bend[j],SZ,girth,girth,iron,Surface.Runestone)).Segments=8;
        }
        H(s.Limb("Barb",o+bend[4],o+bend[4]+new Vector3(.2f,0,.22f),.1f,steel,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        H(s.Limb("Keen point",o+bend[4],o+bend[5]+new Vector3(-.06f,0,.02f),.14f,main,Surface.Plasma,.5f,Shape.Cone)).Segments=6;
        H(s.Light("Hook glint",o+bend[5],.7f,Colors.White.Lerp(light,.4f),Surface.Starburst,.9f));

        // Eighteen links follow the line from the live hand to the swivel, sagging while it is
        // slack and drawn out long when it is taut.
        const int links=18;
        for(int k=0;k<links;k++){
            float f=(k+.5f)/links;
            bool flat=k%2==0;
            var link=s.Add($"Link {k}",Shape.Torus,hand,.3f,.3f,k%3==0?rust:iron,Surface.Runestone);
            link.Thickness=.28f;link.Segments=10;link.EndAtDuration=true;link.Duration=back+.06f;link.FadeOut=.04f;
            link.Animate=(p,t)=>{
                var start=Hand();
                var pull=hook.Node.Position-start;
                float len=pull.Length();
                var x=len>.01f?pull/len:SX;
                var side=SZ.Cross(x);
                side=side.LengthSquared()>.01f?side.Normalized():SY;
                var up=x.Cross(side);
                float sag=.5f*MathF.Sin(f*MathF.PI)*Math.Clamp(1.4f-len*.12f,0,1)*(t>land?.2f:1);
                float stretch=Math.Clamp(len/links/.3f*1.2f,1.1f,2.2f);
                p.Node.Position=start+pull*f-SZ*sag;
                p.Node.Basis=flat?new Basis(x*stretch,side,up):new Basis(x*stretch,up,-side);
            };
        }

        // The bite in the floor, the taut chain, and the furrow the haul leaves.
        Brief(s.Light("Bite",bite+SZ*.3f,3,Colors.White.Lerp(light,.4f),Surface.Starburst,1),land-.02f,.28f,.3f);
        Brief(s.Floor("Bitten floor",floor+SZ*.09f,3,light,Surface.Fracture,1),land,.9f);
        Brief(s.Floor("Bite ring",floor+SZ*.13f,3.4f,main,Surface.Wave,.9f),land,.45f,.15f);
        Brief(s.Streak("Taut chain",hand,bite,.5f,main,.7f),land-.02f,.2f,.5f);
        Brief(s.Streak("Furrow",floor+SZ*.12f,W(grip)+SZ*.12f,.9f,light,.8f),haul,.5f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f;
            var clod=s.Add($"Clod {i}",Shape.Cone,default,.22f+.06f*(i%3),.42f,dirt*.7f,Surface.Runestone,new(i*40,30,i*70));
            clod.Segments=6;
            Arc(clod,floor+SZ*.2f,floor+new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.1f),.9f+.2f*(i%3),8);
            Brief(clod,land+.01f*i,.5f);clod.SwingDegrees=260;clod.Lavish=i>2;
        }
        var beyondW=W(beyond);
        for(int k=0;k<order.Length;k++){
            int m=order[k];
            var foe=W(Places[m]);
            // The chain whips over them on the throw, then the hook comes back through.
            Brief(s.Light($"Whipped {m}",foe+SZ*1.2f,2.4f,light,Surface.Starburst,.95f),land-.02f,.24f,.3f);
            Brief(s.Streak($"Chain lash {m}",foe-beyondW*.9f+SZ*1.6f,foe+beyondW*.9f+SZ*.9f,.6f,main,.9f),land-.02f,.24f,.5f);
            Brief(s.Light($"Hooked {m}",chest[k],2.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),pass[k]-.02f,.26f,.3f);
            Brief(s.Streak($"Torn {m}",chest[k]+beyondW*1.1f,chest[k]-beyondW*1.1f,.8f,light,.95f),pass[k]-.02f,.26f,.5f);
            Brief(s.Floor($"Dragged {m}",foe+SZ*.1f,2.6f,main,Surface.Fracture,.9f),pass[k],.7f);
            var puff=s.Light($"Drag dust {m}",foe+SZ*.4f,2,dirt,Surface.Smoke,.5f);
            puff.Blend=Blend.Alpha;Brief(puff,pass[k],.8f,.5f);puff.Travel=SZ*.7f;puff.Lavish=k>0;
        }
        s.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,40,true);
        return hit;
    }

    // ── Crypt Weaver · Cocoon · cocoon ───────────────────────────────────────
    // Threads fly from the weaver to every foe. Around each one a cocoon winds
    // up from the feet in pale rings and crossing strands and closes over the
    // crown on the hit. Green soaks through it, then it splits and sloughs off.
    float SculptCryptWeaver(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silk=Rgb(.86f,.84f,.76f),old=Rgb(.66f,.64f,.56f),shadow=Rgb(.03f,.04f,.03f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),wind=.2f,land=hit-born,split=land+.55f;
        c.Beats(formed:hit-.3f,act:hit-.08f,settle:hit+.12f,end:hit+1.3f);
        var dir=K7Dir(c);
        var web=c.Stage(born,Vector3.Zero);
        var spinner=W(c.Source)+SZ*1.1f;
        Brief(web.Light("Spinneret",spinner,1.6f,light,Surface.Starburst,.8f),0,.3f,.4f);
        int n=0;
        foreach(int m in c.Marks){
            var mark=W(Places[m]);
            for(int k=0;k<3;k++){
                var to=mark+SZ*(.3f+.6f*k);
                float cast=.04f*k+.03f*n;
                var thread=web.Limb($"Thread {m}/{k}",spinner,to,.035f,silk,Surface.Ivory);
                thread.Segments=6;thread.StartAt=cast;thread.Sizes.AddRange([(0,.05f),(.22f,1)]);
                thread.EndAtDuration=true;thread.Duration=land-cast+.05f;thread.FadeOut=.05f;thread.Lavish=k==1;
                var gleam=web.Streak($"Silk light {m}/{k}",spinner,to,.3f,light,.6f);
                Brief(gleam,cast+.05f,.3f);gleam.Lavish=k>0;
            }

            float girth=Math.Clamp(bodies[m]/2.1f,.9f,1.5f);
            var s=c.Stage(born,Places[m],Heading(dir),girth);
            var stain=s.Floor("Web shadow",new(0,0,.05f),2.6f,shadow,Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=wind;stain.FadeIn=.2f;
            Brief(s.Floor("First turn",new(0,0,.1f),2.4f,light,Surface.Wave,.7f),wind,.5f,.3f).Lavish=n>0;
            // Nine wraps go on from the feet up. Each drops and is gone when the cocoon sloughs.
            for(int i=0;i<9;i++){
                float z=.14f+.27f*i,r=K7Egg(z),wound=wind+(land-.1f-wind)*i/9f,shed=split+.03f*(8-i)-wound;
                var wrap=s.Add($"Wrap {i}",Shape.Torus,new(0,0,z),r*2,r*2,i%2==0?silk:old,Surface.Ivory,new(i%2==0?9:-9,(i%3-1)*6,i*40));
                // Thin bands with gaps between them, so the unit shows through.
                wrap.Thickness=.065f/r;wrap.Segments=22;
                wrap.StartAt=wound;wrap.Sizes.AddRange([(0,.25f),(.1f,1.04f),(.16f,1)]);
                wrap.Path.AddRange([new(0,0,z),new(0,0,z),new(0,0,.14f+.03f*i)]);
                wrap.PathAt.AddRange([0,shed,shed+.24f]);
                wrap.EndAtDuration=true;wrap.Duration=shed+.3f;wrap.FadeOut=.1f;
            }
            // Four strands cross over the wraps in opposite spirals.
            for(int h=0;h<4;h++){
                float lead=h*MathF.Tau/4,twist=h%2==0?1.7f:-1.7f;
                Vector3 Spiral(float z)=>new(K7Egg(z)*1.04f*MathF.Cos(lead+z*twist),K7Egg(z)*1.04f*MathF.Sin(lead+z*twist),z);
                for(int j=0;j<3;j++){
                    float z0=.2f+.67f*j,spun=wind+(land-.14f-wind)*(z0-.2f)/2f+.02f*h;
                    var strand=s.Limb($"Strand {h}/{j}",Spiral(z0),Spiral(z0+.67f),.06f,silk,Surface.Ivory);
                    strand.Segments=6;strand.StartAt=spun;strand.Sizes.AddRange([(0,.1f),(.12f,1)]);
                    strand.EndAtDuration=true;strand.Duration=split+.05f*j-spun;strand.FadeOut=.08f;strand.Lavish=h%2==1;
                }
            }
            // It closes over the crown on the hit.
            var cap=s.Limb("Crown knot",new(0,0,2.22f),new(0,0,2.62f),.5f,silk,Surface.Ivory,kind:Shape.Cone);
            cap.Segments=10;cap.StartAt=land-.08f;cap.Sizes.AddRange([(0,.1f),(.09f,1)]);
            cap.EndAtDuration=true;cap.Duration=split-land+.1f;cap.FadeOut=.08f;
            var veil=s.Ovoid("Silk veil",new(0,0,1.2f),SZ,1.76f,2.5f,silk,Surface.Plain,.22f);
            veil.StartAt=land-.08f;veil.FadeIn=.1f;veil.EndAtDuration=true;veil.Duration=split-land+.2f;veil.FadeOut=.15f;
            Brief(s.Light("Sealed",new(0,0,1.2f),2.8f,light,Surface.Starburst,.9f),land-.02f,.26f,.3f);
            Brief(s.Floor("Sealed ring",new(0,0,.12f),3,main,Surface.Wave,.85f),land,.5f,.15f).Lavish=n>0;
            // The venom soaks through from inside.
            var soak=s.Ovoid("Soaking venom",new(0,0,1.15f),SZ,1.84f,2.56f,main,Surface.Plasma,.34f);
            soak.StartAt=land;soak.FadeIn=.25f;soak.UvScroll=new(.05f,-.25f);
            soak.EndAtDuration=true;soak.Duration=split-land+.2f;soak.FadeOut=.2f;
            var seep=s.Floor("Seep",new(0,0,.08f),2.4f,main*.6f,Surface.Stud,.5f);
            seep.StartAt=land+.1f;seep.FadeIn=.3f;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var drip=s.Add($"Drip {i}",Shape.Sphere,new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.9f+.2f*(i%2)),.12f,.2f,main,Surface.Plasma,default,.9f);
                drip.Segments=8;Brief(drip,land+.12f+.08f*i,.4f);drip.Travel=-SZ*(.8f+.2f*(i%2));drip.Lavish=i>1;
            }
            // It splits down the front and the husk peels away in four leaves.
            Brief(s.Streak("Split",new(-.88f,0,.2f),new(-.8f,0,2.3f),.5f,light,.9f),split-.03f,.22f,.5f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.785f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var hem=radial*.8f+SZ*.1f;
                var peel=s.Hub($"Peel {i}",hem);
                peel.StartAt=split;peel.Hinge=tangent;peel.Turn.AddRange([(0,0),(.32f,80)]);
                peel.EndAtDuration=true;peel.Duration=.42f;
                var husk=On(K7Card(s,$"Husk {i}",hem+SZ*1.1f,tangent,SZ,1.2f,2.2f,i%2==0?silk:old,Surface.Silk),peel);
                husk.EndAtDuration=true;husk.Duration=.42f;husk.FadeOut=.2f;husk.Lavish=i%2==1;
            }
            s.Lasts(split+.6f);
            n++;
        }
        web.Lasts(land+.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,3);
        return born+.08f;
    }
}
