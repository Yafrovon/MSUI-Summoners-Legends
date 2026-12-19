using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures, families 91 to 99. Each keeps its own colours and
// only its light takes the caster's palette. Times are 1x turn seconds.
//   Flamewalker    three stone vents rise in a row and spout lava onto the line, twice
//   Alpine Wendigo snow blocks stack into an igloo around the line and a key block seals it
//   Cave Trogg     two standing stones rise and a capstone drops across them, then cracks
//   Berserker      an anvil stands up behind the victim and rings under three blows
//   Corsair        a ship's side rises, its ports open and three guns fire in turn
//   Sun Priest     a sun temple rises around the party and its disc sends down light
//   Farstrider     a falcon climbs from its perch, folds and stoops along the line
//   Spellbinder    a ring of mirrors passes a light faster and faster, then flashes
//   Spellbreaker   a prism on a gold stand drinks a beam and splits it into two fans
public partial class Valley
{
    static Sculptor[] Kinds10Table()=>[
        new("kind:91","vents",(v,c)=>v.SculptFlamewalker(c),.22f),
        new("kind:92","igloo",(v,c)=>v.SculptAlpineWendigo(c),.18f),
        new("kind:93","dolmen",(v,c)=>v.SculptCaveTrogg(c),.24f,CastMode.Close),
        new("kind:94","anvil",(v,c)=>v.SculptBerserker(c),.2f,CastMode.Close),
        new("kind:95","ship",(v,c)=>v.SculptCorsair(c),.2f),
        new("kind:96","temple",(v,c)=>v.SculptSunPriest(c),0),
        new("kind:97","falcon",(v,c)=>v.SculptFarstrider(c),.16f),
        new("kind:98","mirrors",(v,c)=>v.SculptSpellbinder(c),.14f),
        new("kind:99","prism",(v,c)=>v.SculptSpellbreaker(c),.2f)];

    // Euler for a part whose own X runs along one direction and whose own Z runs along another.
    static Vector3 K10Pose(Vector3 along,Vector3 up)
    {
        var x=along.Normalized();
        var z=up-up.Dot(x)*x;
        if(z.LengthSquared()<.0001f){z=MathF.Abs(x.Z)>.9f?SX:SZ;z-=z.Dot(x)*x;}
        z=z.Normalized();
        var y=z.Cross(x);
        return new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    }
    // A square-hewn block between two points.
    static Piece K10Beam(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Surface surface=Surface.Runestone)
    {
        var d=b-a;
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,d.Length(),section,tint,surface,K10Pose(d,MathF.Abs(d.Normalized().Z)>.9f?SX:SZ));
    }
    // A flat card. Its width runs across and the top of its artwork points up.
    static Piece K10Card(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null)
        =>s.Add(name,Shape.Rect,centre,w,h,tint,surface,K10Pose(across,up),glow);
    // The flat direction from the caster to its targets, or the way it faces when they stand on it.
    static Vector3 K10Lane(Casting c)
    {
        var d=c.Line with{Y=0};
        return d.LengthSquared()>.04f?d.Normalized():c.Facing.Normalized();
    }
    // A world point from a place in a stage that looks down a lane: x ahead, y to the left, z up.
    static Vector3 K10World(Vector3 origin,Vector3 lane,Vector3 local)=>origin+lane*local.X+Vector3.Up.Cross(lane)*local.Y+Vector3.Up*local.Z;
    // The direction in which the targets are spread widest.
    Vector3 K10Across(Casting c)
    {
        var wide=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        wide.Y=0;
        if(wide.LengthSquared()<.5f)wide=Vector3.Up.Cross(K10Lane(c));
        return wide.Normalized();
    }
    // Ice spikes thrust up at a victim's feet with a cold flash. The game marks the frozen unit itself.
    static void K10Frost(Sculpt f,Color ice,Color main,Color light,int count)
    {
        Brief(f.Light("Cold snap",new(0,0,1.1f),2.4f,light,Surface.Starburst,.9f),0,.28f,.3f);
        Brief(f.Floor("Rime ring",new(0,0,.1f),3,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
        for(int i=0;i<count;i++){
            float a=i*MathF.Tau/count+.4f;
            var foot=new Vector3(.62f*MathF.Cos(a),.62f*MathF.Sin(a),0);
            var tip=foot+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.8f+.2f*(i%2));
            var spike=f.Limb($"Icicle {i}",foot,tip,.3f,ice,Surface.Ivory,kind:Shape.Cone);
            spike.Segments=6;
            spike.Path.AddRange([foot-SZ*1.2f,foot,foot]);spike.PathAt.AddRange([.01f*i,.1f+.01f*i,.7f]);
            spike.Duration=.72f;spike.EndAtDuration=true;spike.FadeOut=.12f;spike.Lavish=i>=3;
            var gleam=f.Limb($"Icicle light {i}",foot,tip,.36f,light,Surface.Plasma,.4f,Shape.Cone);
            gleam.Segments=6;
            gleam.Path.AddRange(spike.Path);gleam.PathAt.AddRange(spike.PathAt);
            gleam.Duration=.72f;gleam.EndAtDuration=true;gleam.FadeOut=.2f;gleam.Lavish=true;
        }
        var mist=f.Light("Cold mist",new(0,0,.6f),2.2f,Rgb(.8f,.9f,1),Surface.Smoke,.4f);
        Brief(mist,.05f,.8f,.6f);mist.Travel=SZ*.7f;
        f.Lasts(.9f);
    }

    // ── Flamewalker · Lava spouts · vents ────────────────────────────────────
    // Three squat chimneys of stacked stone push up in a row before the enemy
    // line and smoke. Each throws a spout that arcs onto the line, then a second.
    float SculptFlamewalker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color basalt=Rgb(.22f,.19f,.19f),ash=Rgb(.14f,.12f,.12f),rust=Rgb(.32f,.21f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,erupt=land-.4f;
        float act=born+erupt;
        c.Beats(Math.Min(born+.5f,act-.05f),act,hit+.26f,hit+1.2f);
        var lane=K10Lane(c);
        float reach=(c.Line with{Y=0}).Length();
        var seat=c.Centre-lane*Math.Clamp(reach*.4f,2.4f,3.6f);
        float gap=Math.Clamp(c.Spread*.62f,1.5f,2.4f);
        var s=c.Stage(born,seat,Heading(lane));
        Ground(s,Vector3.Zero,2*gap+1.6f,main,light,false,land+1.2f);
        var mouths=new Vector3[3];
        float[] widths=[1.5f,1.28f,1.08f,.94f];
        for(int i=0;i<3;i++){
            float late=.07f*i,tall=i==1?1.5f:1.24f;
            var foot=new Vector3(i==1?.3f:0,(i-1)*gap,0);
            var rise=s.Hub($"Vent {i}",foot);
            rise.Path.AddRange([foot-SZ*2.1f,foot,foot,foot-SZ*2.3f]);
            rise.PathAt.AddRange([late,.3f+late,land+.62f,land+.95f]);
            Piece R(Piece p,float wait=0){On(p,rise);p.StartAt=Math.Max(p.StartAt,wait);return p;}
            for(int k=0;k<4;k++){
                var course=R(s.Add($"Course {i}/{k}",Shape.Cylinder,foot+SZ*(tall*(k+.5f)/4),widths[k],tall/4+.05f,k%2==0?basalt:ash,Surface.Runestone,new(0,0,k*23+i*40)),late+.02f*k);
                course.Segments=9;
            }
            var lip=R(s.Add($"Lip {i}",Shape.Torus,foot+SZ*tall,1,1,rust,Surface.Runestone),late+.08f);
            lip.Thickness=.27f;lip.Segments=14;
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+i;
                var root=foot+new Vector3(.46f*MathF.Cos(a),.46f*MathF.Sin(a),tall-.05f);
                var crag=R(s.Limb($"Crag {i}/{k}",root,root+new Vector3(.14f*MathF.Cos(a),.14f*MathF.Sin(a),.3f+.08f*(k%2)),.26f,k%2==0?ash:basalt,Surface.Runestone,kind:Shape.Cone),late+.1f);
                crag.Segments=6;
            }
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3+.7f*i;
                var boulder=R(s.Ovoid($"Rubble {i}/{k}",foot+new Vector3(.85f*MathF.Cos(a),.85f*MathF.Sin(a),.14f),SZ,.5f,.34f,k==0?rust:ash,Surface.Runestone),late+.04f);
                boulder.Lavish=k==2;
            }
            // The glowing throat and the seams that brighten while it smokes.
            var throat=R(s.Add($"Throat {i}",Shape.Disc,foot+SZ*(tall+.04f),1.25f,1.25f,light,Surface.Stud,new(90,0,0),.95f),.3f+late);
            throat.FadeIn=.2f;
            var crown=R(s.Light($"Throat glow {i}",foot+SZ*(tall+.25f),1.9f,main,Surface.Corona,.8f),.3f+late);
            crown.FadeIn=.2f;crown.Sizes.AddRange([(0,1),(erupt-.36f-late,1.2f),(erupt-.3f-late,2),(erupt+.2f-late,1.2f)]);
            crown.Sparks=(light,26,2.4f,1.4f);
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3+.5f+i;
                var seam=R(s.Streak($"Seam {i}/{k}",foot+new Vector3(.78f*MathF.Cos(a),.78f*MathF.Sin(a),.12f),foot+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),tall),.4f,main,.85f),.42f+late+.05f*k);
                seam.FadeIn=.3f;seam.Lavish=k==2;
            }
            for(int k=0;k<2;k++){
                var puff=s.Light($"Smoke {i}/{k}",foot+SZ*(tall+.4f),1.4f+.3f*k,Rgb(.1f,.08f,.08f),Surface.Smoke,.6f);
                puff.Blend=Blend.Alpha;Brief(puff,.42f+late+.22f*k,.8f,.5f);puff.Travel=new Vector3(.25f,0,1.7f);puff.Lavish=k==1;
            }
            // The eruption: a short column, then a smaller one for the second hit.
            for(int wave=0;wave<2;wave++){
                float at=erupt+.2f*wave+.02f*i,size=wave==0?1:.7f;
                Brief(s.Streak($"Spout {i}/{wave}",foot+SZ*tall,foot+SZ*(tall+2.5f*size),1.3f*size,main,1),at,.45f,.3f);
                Brief(s.Streak($"White heat {i}/{wave}",foot+SZ*tall,foot+SZ*(tall+1.9f*size),.5f*size,Colors.White.Lerp(light,.35f),.95f),at,.3f,.3f).Lavish=wave==1;
                Brief(s.Light($"Burst {i}/{wave}",foot+SZ*(tall+.5f),3.6f*size,light,Surface.Starburst,1),at-.02f,.28f,.3f);
                Brief(s.Light($"Tongue {i}/{wave}",foot+SZ*(tall+1.1f),2.2f*size,main,Surface.Flame,.95f),at,.5f,.4f).Lavish=wave==1;
            }
            mouths[i]=K10World(seat,lane,foot+SZ*(tall+.15f));
        }
        s.Lasts(land+1.25f);

        // One gob for each foe from a vent in turn, landing on the hit, and a second 0.2 s later.
        var air=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            for(int wave=0;wave<2;wave++){
                var from=W(mouths[(n+wave)%3]);
                var end=floor+SZ*(wave==0?.7f:.5f);
                float lands=land+.2f*wave,flight=wave==0?.4f:.38f,start=lands-flight,size=wave==0?1:.72f;
                var hub=air.Hub($"Gob {m}/{wave}",from);
                Arc(hub,from,end,Math.Max(1.2f,2.7f+.4f*(n%3)-.7f*wave),12);
                for(int k=0;k<=12;k++)hub.PathAt.Add(flight*k/12f);
                hub.StartAt=start;hub.Duration=flight;hub.EndAtDuration=true;hub.SwingDegrees=420;
                Piece B(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=flight;p.FadeOut=0;return p;}
                B(air.Ovoid($"Clinker {m}/{wave}",from,new(1,.4f,.2f),.6f*size,.8f*size,ash,Surface.Plasma));
                B(air.Ovoid($"Molten {m}/{wave}",from,new(1,.4f,.2f),.72f*size,.92f*size,main,Surface.Plasma,.75f));
                foreach(var (name,width,surface,tint) in new[]{("Gob light",2.2f,Surface.Spark,light),("Gob fire",1.5f,Surface.Flame,main)}){
                    var trail=air.Light($"{name} {m}/{wave}",from,width*size,tint,surface,.95f);
                    trail.Path.AddRange(hub.Path);trail.PathAt.AddRange(hub.PathAt);
                    trail.StartAt=start;trail.Duration=flight;trail.EndAtDuration=true;trail.FadeOut=0;
                    trail.Lavish=wave==1&&surface==Surface.Flame;
                }
                Brief(air.Light($"Splash {m}/{wave}",end,3.4f*size,Colors.White.Lerp(light,.4f),Surface.Starburst,1),lands-.02f,.3f,.3f);
                Brief(air.Floor($"Burn {m}/{wave}",floor+SZ*(.1f+.01f*wave),3.3f*size,wave==0?main:light,Surface.Fracture,1),lands,.9f);
                Brief(air.Floor($"Splash ring {m}/{wave}",floor+SZ*.14f,3.9f*size,main,Surface.Wave,.9f),lands,.45f,.15f).Lavish=wave==1;
                Brief(air.Light($"Fire {m}/{wave}",floor+SZ*.9f,1.8f*size,main,Surface.Flame,.9f),lands+.02f,.7f,.5f).Lavish=wave==1;
                for(int i=0;i<4;i++){
                    float a=i*MathF.Tau/4+n+wave;
                    var drop=air.Add($"Drop {m}/{wave}/{i}",Shape.Sphere,default,.26f*size,.26f*size,i%2==0?main:light,Surface.Plasma,default,.9f);
                    Arc(drop,end,end+new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),-.4f),.9f,6);
                    Brief(drop,lands+.01f*i,.45f);drop.Lavish=i>1||wave==1;
                }
            }
            n++;
        }
        air.Lasts(land+1.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+.05f,.05f,.35f);Quake(c,act,.1f,.35f);
        return act;
    }

    // ── Alpine Wendigo · Snow squall · igloo ─────────────────────────────────
    // Blocks of packed snow slide in from all sides and stack in four courses
    // around the enemy line, with gaps to see through. A key block drops into
    // the crown on the hit, the dome holds frosted, then bursts apart.
    float SculptAlpineWendigo(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color snow=Rgb(.72f,.77f,.85f),shade=Rgb(.56f,.64f,.78f),ice=Rgb(.62f,.76f,.86f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,burst=land+.42f;
        c.Beats(Math.Min(born+1,hit-.18f),hit-.13f,hit+.08f,hit+1.2f);
        float size=Math.Max(1,c.Spread/2.7f);
        var s=c.Stage(born,c.Centre,Heading(K10Lane(c)),size);
        const float dome=2.55f,squash=.86f;
        var field=s.Floor("Snowfield",new(0,0,.05f),2*dome*1.35f,Rgb(.86f,.9f,1),Surface.Veil,.6f);
        field.Blend=Blend.Alpha;field.FadeIn=.2f;
        var cold=s.Floor("Cold light",new(0,0,.06f),2*dome*1.25f,main*.5f,Surface.Stud,.4f);
        cold.FadeIn=.25f;
        Brief(s.Floor("Drift",new(0,0,.08f),2*dome*1.5f,light,Surface.Wave,.7f),0,.6f,.2f);
        int[] counts=[7,6,5,4];
        for(int k=0;k<4;k++){
            float e=Mathf.DegToRad(13+k*19),ring=dome*MathF.Cos(e),z=dome*squash*MathF.Sin(e)+.3f;
            float span=MathF.Tau*ring/counts[k];
            for(int i=0;i<counts[k];i++){
                float a=(i+.5f*(k%2))*MathF.Tau/counts[k]+.2f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var rest=radial*ring+SZ*z;
                var meridian=-radial*MathF.Sin(e)+SZ*MathF.Cos(e);
                float start=.17f*k+.022f*i,free=burst-start,spin=i%2==0?7:-6;
                var block=s.Add($"Block {k}/{i}",Shape.BevelBlock,rest,span*.64f,.56f,(i+k)%2==0?snow:shade,Surface.Ivory,K10Pose(tangent,meridian));
                // Slide in along the ground, lift into the wall, hold, then fly out when the dome bursts.
                var away=rest+radial*(1.5f+.3f*(i%3))+SZ*(.2f-z*.6f);
                block.Path.AddRange([radial*(ring+2.5f)+SZ*.3f,rest+radial*.25f+SZ*.12f,rest,rest]);
                block.PathAt.AddRange([0,.17f,.23f,free]);
                for(int q=1;q<=4;q++){
                    float t=q/4f;
                    block.Path.Add(rest.Lerp(away,t)+SZ*(4*t*(1-t)*.7f));block.PathAt.Add(free+.38f*t);
                }
                block.StartAt=start;block.Duration=free+.42f;block.EndAtDuration=true;block.FadeIn=.06f;block.FadeOut=.14f;
                block.Animate=(p,t)=>{if(t>free)p.Node.Basis=p.Node.Basis*new Basis(SX,(t-free)*spin);};
                if((i+k)%3==0){
                    var glint=s.Light($"Glint {k}/{i}",rest+radial*.3f,.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,.9f);
                    Brief(glint,land+.04f*i,.3f,.4f);glint.Lavish=i%2==1;
                }
            }
        }
        // The key block hangs over the crown, then drops in to close the dome.
        var top=new Vector3(0,0,dome*squash+.42f);
        float hang=Math.Clamp(5.6f/size-top.Z,.8f,2.2f),shown=Math.Max(.1f,land-.55f);
        var key=s.Add("Key block",Shape.Cylinder,top,1.5f,.5f,snow,Surface.Ivory);
        key.Segments=8;
        key.Path.AddRange([top+SZ*hang,top+SZ*hang,top,top+SZ*.05f,top,top,top+SZ*1.5f]);
        key.PathAt.AddRange([0,land-.13f-shown,land-shown,land-shown+.04f,land-shown+.09f,burst-shown,burst-shown+.4f]);
        key.StartAt=shown;key.Duration=burst-shown+.42f;key.EndAtDuration=true;key.FadeIn=.12f;key.FadeOut=.14f;
        var keyLight=s.Light("Key light",top+SZ*hang,1.6f,light,Surface.Spark,.8f);
        keyLight.Path.AddRange(key.Path);keyLight.PathAt.AddRange(key.PathAt);
        keyLight.StartAt=shown;keyLight.Duration=land-shown+.1f;keyLight.EndAtDuration=true;keyLight.FadeIn=.12f;
        Brief(s.Streak("Seal line",top+SZ*hang,top,.7f,light,.8f),land-.13f,.2f,.5f);
        // Sealed: a flash at the crown, frost across the floor and a cold shell that holds.
        Brief(s.Light("Seal",top,5,Colors.White.Lerp(light,.4f),Surface.Starburst,1),land-.02f,.34f,.3f);
        var shell=s.Add("Frost shell",Shape.Sphere,new(0,0,.3f),2*dome+.5f,2*dome*squash+.5f,main,Surface.Plasma,default,.2f);
        shell.Segments=28;shell.UvScroll=new(.08f,.15f);Brief(shell,land,.5f,.9f);
        Brief(s.Floor("Frost",new(0,0,.13f),2*dome*1.7f,light,Surface.Wave,.9f),land,.6f,.12f);
        Brief(s.Floor("Rime",new(0,0,.11f),2*dome*1.3f,main,Surface.Fracture,.75f),land,.95f);
        // The burst: a second flash, a ring and snow thrown outward.
        Brief(s.Light("Burst",new(0,0,1.4f),5.5f,light,Surface.Starburst,.95f),burst-.02f,.3f,.3f);
        Brief(s.Floor("Burst ring",new(0,0,.14f),2*dome*1.9f,main,Surface.Wave,.8f),burst,.5f,.2f).Lavish=true;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f;
            var puff=s.Light($"Snow puff {i}",new(dome*.8f*MathF.Cos(a),dome*.8f*MathF.Sin(a),1),2.6f,Rgb(.86f,.92f,1),Surface.Smoke,.45f);
            Brief(puff,burst+.02f*i,.8f,.5f);puff.Travel=new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.6f);puff.Lavish=i%2==1;
        }
        s.Lasts(burst+.8f);
        foreach(int m in c.Marks)K10Frost(c.Stage(hit,Places[m]),ice,main,light,4);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.5f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.8f,34);
        return hit-.13f;
    }

    // ── Cave Trogg · Cavern roar · dolmen ────────────────────────────────────
    // As the trogg closes, a rough standing stone rises at each end of the
    // enemy line and a capstone hangs over them. It drops across both on the
    // blow, then cracks in the middle and its halves fall in for the second hit.
    float SculptCaveTrogg(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.42f,.4f,.38f),dark=Rgb(.28f,.27f,.27f),lichen=Rgb(.36f,.42f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,drop=land-.13f,crack=land+.2f;
        c.Beats(Math.Min(born+.45f,hit-.18f),hit-.13f,hit+.26f,hit+1.25f);
        var across=K10Across(c);
        float half=Math.Max(1.9f,c.Spread*.88f);
        const float top=2.95f,thick=.66f,shown=.3f;
        float ride=top+thick*.5f,hang=ride+1.5f;
        var s=c.Stage(born,c.Centre,Heading(across));
        for(int side=-1;side<=1;side+=2){
            var foot=new Vector3(side*half,0,0);
            Ground(s,foot,2,main,light,false,land+1.2f);
            float late=side<0?0:.09f;
            var rise=s.Hub($"Upright {side}",foot);
            rise.Path.AddRange([foot-SZ*3.4f,foot,foot,foot-SZ*3.6f]);
            rise.PathAt.AddRange([late,.3f+late,land+.75f,land+1.08f]);
            Piece R(Piece p){On(p,rise);return p;}
            R(K10Beam(s,$"Stone {side}",foot+new Vector3(side*.12f,0,-.2f),foot+new Vector3(-side*.05f,0,top-.2f),1.05f,granite));
            R(K10Beam(s,$"Shoulder {side}",foot+new Vector3(side*.34f,.16f,-.1f),foot+new Vector3(side*.24f,.1f,1.6f),.8f,dark));
            R(K10Beam(s,$"Cap seat {side}",foot+new Vector3(-.5f,0,top-.14f),foot+new Vector3(.5f,0,top-.14f),.34f,dark));
            R(s.Ovoid($"Boulder {side}",foot+new Vector3(side*.55f,-.42f,.25f),SX,.9f,1.1f,dark,Surface.Runestone));
            R(s.Ovoid($"Pebble {side}",foot+new Vector3(-side*.5f,.5f,.16f),SX,.5f,.6f,granite,Surface.Runestone)).Lavish=true;
            R(s.Ovoid($"Lichen {side}",foot+new Vector3(-side*.5f,-.2f,1.6f),SX,.55f,.12f,lichen,Surface.Runestone));
            R(s.Ovoid($"Moss {side}",foot+new Vector3(side*.1f,-.54f,2.2f),SY,.6f,.12f,lichen,Surface.Runestone));
            for(int i=0;i<2;i++){
                var dust=s.Light($"Landing dust {side}/{i}",foot+new Vector3(0,(i*2-1)*.5f,top+.2f),1.9f,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
                Brief(dust,land+.03f*i,.7f,.5f);dust.Travel=new Vector3(side*.6f,0,.5f);dust.Lavish=i==1;
            }
        }
        // The capstone: two halves of two blocks each, on one carrier until they crack apart.
        var cap=s.Hub("Capstone",new(0,0,ride));
        cap.StartAt=shown;cap.GrowFrom=.6f;cap.Duration=.2f;
        cap.Path.AddRange([new(0,0,hang),new(0,0,hang),new(0,0,hang-.2f),new(0,0,ride),new(0,0,ride+.07f),new(0,0,ride)]);
        cap.PathAt.AddRange([0,drop-shown,drop-shown+.05f,land-shown,land-shown+.05f,land-shown+.1f]);
        float gone=land+.82f-shown;
        for(int side=-1;side<=1;side+=2){
            var pivot=new Vector3(side*half,0,ride);
            var slab=On(s.Hub($"Half {side}",pivot),cap);
            // The inner end of each half drops when the stone cracks.
            slab.Hinge=SY;slab.Turn.AddRange([(0,0),(crack-shown,0),(crack-shown+.1f,-side*46),(crack-shown+.16f,-side*42)]);
            for(int row=-1;row<=1;row+=2){
                var block=On(K10Beam(s,$"Slab {side}/{row}",new(side*(half+.6f),row*.33f,ride),new(side*.03f,row*.33f,ride),thick,row<0?granite:dark),slab);
                block.EndAtDuration=true;block.Duration=gone;block.FadeIn=.1f;block.FadeOut=.12f;
            }
            var patch=On(s.Ovoid($"Cap lichen {side}",new(side*half*.5f,-.2f,ride+thick*.5f),SZ,.9f,.1f,lichen,Surface.Runestone),slab);
            patch.EndAtDuration=true;patch.Duration=gone;patch.FadeIn=.1f;patch.FadeOut=.12f;
        }
        var shadow=s.Floor("Shadow",new(0,0,.07f),2*half+1.6f,Rgb(.02f,.02f,.03f),Surface.Veil,.65f);
        shadow.Blend=Blend.Alpha;Brief(shadow,shown,land-shown+.4f);shadow.FadeIn=.3f;
        Brief(s.Streak("Fall line",new(0,0,hang-.4f),new(0,0,ride),1.6f,light,.7f),drop,.2f,.6f);
        Brief(s.Light("Slam",new(0,0,ride-.4f),6.5f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),land-.02f,.32f,.3f);
        Brief(s.Streak("Fault",new(0,0,ride+.6f),new(0,0,ride-1.3f),.9f,light,.95f),crack-.02f,.32f,.5f);
        Brief(s.Light("Crack",new(0,0,ride-.3f),4.6f,light,Surface.Starburst,.95f),crack-.02f,.28f,.3f);
        for(int i=0;i<8;i++){
            float a=i*2.399963f,far=1.3f+.4f*(i%3);
            var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.34f,.26f,i%2==0?granite:dark,Surface.Runestone,new(i*40,25,i*70));
            Arc(chip,new(0,0,ride-.3f),new(far*MathF.Cos(a),far*MathF.Sin(a),.15f),.8f+.2f*(i%3),8);
            Brief(chip,crack+.01f*i,.55f+.05f*(i%3));chip.SwingDegrees=300;chip.Lavish=i>3;
        }
        s.Lasts(land+1.25f);
        var ground=c.Stage(hit,c.Centre,Heading(across),c.Spread/3.2f);
        Fissures(ground,main,light);
        ground.Lasts(1.2f);
        foreach(int m in c.Marks){
            var blow=c.Stage(hit+.2f,Places[m]);
            Brief(blow.Light("Second blow",new(0,0,1.2f),2.6f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(blow.Floor("Second ring",new(0,0,.15f),3.2f,main,Surface.Wave,.85f),0,.42f,.15f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                var grit=blow.Add($"Grit {i}",Shape.BevelBlock,default,.24f,.2f,dark,Surface.Runestone,new(i*50,20,i*80));
                Arc(grit,new(0,0,1.3f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.12f),.5f,6);
                Brief(grit,.02f*i,.45f);grit.SwingDegrees=280;grit.Lavish=i>0;
            }
            blow.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,born+.03f,.06f,.3f);Quake(c,hit+.2f,.14f,.3f);
        return hit;
    }

    // ── Berserker · Berserk · anvil ──────────────────────────────────────────
    // As the berserker closes, a black anvil on a stump stands up behind the
    // victim. Each of the three blows rings it in a burst of sparks, and it
    // splits down the middle on the third.
    float SculptBerserker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.13f,.13f,.16f),face=Rgb(.46f,.48f,.54f),wood=Rgb(.4f,.28f,.17f),band=Rgb(.22f,.2f,.2f);
        var hot=Colors.White.Lerp(light,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),land=hit-born,third=land+.4f;
        c.Beats(Math.Min(born+.36f,hit-.15f),hit-.1f,hit+.5f,hit+1.35f);
        var lane=K10Lane(c);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(lane),Math.Clamp(bodies[m]/2.1f,1,1.5f));
            var seat=new Vector3(1.3f,0,0);
            Ground(s,seat,2.2f,main,light,false,land+1.3f);
            var rise=s.Hub("Rise",seat);
            rise.Path.AddRange([seat-SZ*2.5f,seat,seat,seat-SZ*2.7f]);
            rise.PathAt.AddRange([.02f,.26f,land+.95f,land+1.25f]);
            // Each blow knocks it back a little further.
            rise.Hinge=SY;
            rise.Turn.AddRange([(0,0),(land,0),(land+.04f,5),(land+.12f,0),(land+.2f,0),(land+.24f,6),(land+.32f,0),(third,0),(third+.04f,8),(third+.16f,2)]);
            Piece R(Piece p){On(p,rise);return p;}
            var stump=R(s.Add("Stump",Shape.Cylinder,seat+SZ*.4f,1.25f,.8f,wood,Surface.Bark));
            stump.Segments=12;
            for(int k=0;k<2;k++){
                var hoop=R(s.Add($"Hoop {k}",Shape.Torus,seat+SZ*(.2f+.42f*k),1.28f,1.28f,band,Surface.Runestone));
                hoop.Thickness=.07f;hoop.Segments=20;
            }
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3+.6f;
                R(s.Limb($"Root {k}",seat+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.2f),seat+new Vector3(.95f*MathF.Cos(a),.95f*MathF.Sin(a),0),.3f,wood,Surface.Bark,kind:Shape.Cone)).Lavish=k==2;
            }
            // The anvil lies across the lane: horn to the left, heel to the right.
            for(int row=-1;row<=1;row+=2)
                R(K10Beam(s,$"Foot {row}",seat+new Vector3(row*.2f,-.58f,.97f),seat+new Vector3(row*.2f,.58f,.97f),.36f,iron));
            R(K10Beam(s,"Waist",seat+new Vector3(0,-.31f,1.36f),seat+new Vector3(0,.31f,1.36f),.5f,iron));
            for(int side=-1;side<=1;side+=2){
                int sd=side;
                var pivot=seat+SZ*1.55f;
                var part=R(s.Hub($"Half {side}",pivot));
                // On the third blow the halves part and sag away from each other.
                part.Path.AddRange([pivot,pivot,pivot+SY*(sd*.1f)]);part.PathAt.AddRange([0,third,third+.06f]);
                part.Hinge=SX;part.Turn.AddRange([(0,0),(third,0),(third+.06f,-sd*8)]);
                Piece H(Piece p){On(p,part);return p;}
                H(K10Beam(s,$"Body {side}",seat+new Vector3(0,side*.02f,1.84f),seat+new Vector3(0,side*.76f,1.84f),.56f,iron));
                H(K10Card(s,$"Face {side}",seat+new Vector3(0,side*.39f,2.125f),SY,SX,.72f,.52f,face,Surface.Plain));
                if(side>0){
                    var horn=H(s.Limb("Horn",seat+new Vector3(0,.74f,1.86f),seat+new Vector3(0,1.62f,1.98f),.5f,iron,Surface.Runestone,kind:Shape.Cone));
                    horn.Segments=10;
                    H(K10Beam(s,"Table",seat+new Vector3(0,.76f,1.74f),seat+new Vector3(0,.98f,1.74f),.4f,iron));
                }else{
                    H(K10Beam(s,"Heel",seat+new Vector3(0,-.76f,1.92f),seat+new Vector3(0,-1.04f,1.92f),.4f,iron));
                    H(s.Add("Hardy hole",Shape.Disc,seat+new Vector3(0,-.62f,2.13f),.3f,.3f,Rgb(.03f,.03f,.04f),Surface.Stud,new(90,0,0)));
                }
            }
            var fault=R(s.Streak("Split",seat+new Vector3(0,0,1.2f),seat+new Vector3(0,0,2.25f),.5f,light,.95f));
            fault.StartAt=third;fault.FadeIn=.03f;
            var ember=R(s.Light("Split glow",seat+SZ*1.8f,1.5f,main,Surface.Corona,.8f));
            ember.StartAt=third;ember.FadeIn=.05f;
            // Three blows: a flash between victim and anvil, a ringing hoop and a fan of sparks.
            var strike=new Vector3(.55f,0,1.2f);
            for(int b=0;b<3;b++){
                float at=land+.2f*b,force=1+.25f*b;
                var flash=s.Light($"Blow {b}",strike,2.6f*force,hot,Surface.Starburst,1);
                Brief(flash,at-.02f,.24f,.3f);flash.Sparks=(light,40,3,1.4f);
                Brief(s.Light($"Face heat {b}",seat+SZ*2.15f,1.5f*force,main,Surface.Spark,.9f),at,.3f,.5f);
                var ring=s.Add($"Ring {b}",Shape.Torus,seat+SZ*2,1.2f,1.2f,light,Surface.Plain,default,.6f);
                ring.Thickness=.05f;ring.Segments=28;Brief(ring,at,.42f,.4f);ring.GrowTo=2.6f*force;
                Brief(s.Floor($"Shock {b}",new(.4f,0,.14f),3.6f*force,main,Surface.Wave,.85f),at,.42f,.15f).Lavish=b==1;
                for(int i=0;i<7;i++){
                    float a=i*MathF.Tau/7+b,up=.5f+.35f*(i%3);
                    var spark=s.Light($"Spark {b}/{i}",strike,.34f,i%2==0?hot:light,Surface.Spark,.95f);
                    Arc(spark,strike,strike+new Vector3(-.2f+.5f*MathF.Cos(a),1.5f*MathF.Sin(a),up*MathF.Abs(MathF.Cos(a))+.1f),.7f,6);
                    Brief(spark,at+.005f*i,.34f+.03f*(i%3));spark.Lavish=i>3;
                }
                Brief(s.Streak($"Blow line {b}",new(-.8f,0,1.25f),strike,.6f,light,.85f),at-.04f,.18f,.5f).Lavish=b==1;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4;
                var shard=s.Add($"Scale {i}",Shape.BevelBlock,default,.2f,.1f,iron,Surface.Runestone,new(i*50,20,i*80));
                Arc(shard,seat+SZ*1.9f,seat+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.12f),.7f,6);
                Brief(shard,third+.01f*i,.5f);shard.SwingDegrees=320;shard.Lavish=i>1;
            }
            s.Lasts(land+1.3f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,5);
        Scatter(fx,c.Pal,Up*1.1f,0,.7f,30);
        Quake(c,hit+.2f,.1f,.2f);Quake(c,hit+.4f,.13f,.25f);
        return hit;
    }

    // ── Corsair · Broadside · ship ───────────────────────────────────────────
    // The side of a ship rises out of dark water beside the caster. Three port
    // lids swing up, the guns run out and fire one after another at the victim.
    float SculptCorsair(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color oak=Rgb(.33f,.24f,.16f),tar=Rgb(.21f,.16f,.12f),wale=Rgb(.13f,.1f,.09f),red=Rgb(.55f,.12f,.09f);
        Color gun=Rgb(.16f,.16f,.19f),hemp=Rgb(.62f,.54f,.36f),brass=Rgb(.8f,.62f,.25f);
        var hot=Colors.White.Lerp(light,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,fire=land-.22f;
        c.Beats(Math.Min(born+.55f,hit-.3f),hit-.24f,hit+.5f,hit+1.3f);
        var lane=K10Lane(c);
        var s=c.Stage(born,c.Source,Heading(lane));
        const float wall=1.15f,mid=2.45f,port=1.3f,pitch=1.05f,reachY=1.85f;
        float Bulge(int k)=>wall+.12f-.03f*(k-2)*(k-2);
        var keel=new Vector3(wall,mid,0);
        Ground(s,keel,4.2f,main,light,true,land+1.3f);
        var hull=s.Hub("Hull",keel);
        hull.Path.AddRange([keel-SZ*3.3f,keel,keel,keel-SZ*3.5f]);
        hull.PathAt.AddRange([.03f,.38f,land+.95f,land+1.27f]);
        // She rolls a little on the swell.
        hull.Animate=(p,t)=>p.Node.Basis=new Basis(SY,.03f*MathF.Sin(t*5.5f))*p.Node.Basis;
        Piece R(Piece p,float wait=0){On(p,hull);p.StartAt=Math.Max(p.StartAt,wait);return p;}
        for(int k=0;k<7;k++){
            float z=.25f+.33f*k,x=Bulge(k);
            var tint=k%2==0?oak:tar;
            if(k!=3){R(K10Beam(s,$"Strake {k}",new(x,mid-reachY,z),new(x,mid+reachY,z),.35f,tint,Surface.Bark),.03f*k);continue;}
            // The gun deck strake is cut by the three ports.
            float[] cuts=[-reachY,-pitch-.27f,-pitch+.27f,-.27f,.27f,pitch-.27f,pitch+.27f,reachY];
            for(int j=0;j<4;j++)
                R(K10Beam(s,$"Strake {k}/{j}",new(x,mid+cuts[2*j],z),new(x,mid+cuts[2*j+1],z),.35f,tint,Surface.Bark),.03f*k);
        }
        foreach(float z in new[]{.8f,1.9f})
            R(K10Beam(s,$"Wale {z}",new(wall+.2f,mid-reachY-.05f,z),new(wall+.2f,mid+reachY+.05f,z),.2f,wale,Surface.Bark),.1f);
        R(K10Beam(s,"Rail",new(wall+.02f,mid-reachY,2.56f),new(wall+.02f,mid+reachY,2.56f),.17f,oak,Surface.Bark),.2f);
        for(int j=0;j<6;j++)
            R(s.Limb($"Stanchion {j}",new(wall+.02f,mid-reachY+.2f+.66f*j,2.34f),new(wall+.02f,mid-reachY+.2f+.66f*j,2.5f),.11f,tar,Surface.Bark),.2f);
        for(int end=-1;end<=1;end+=2)
            R(K10Beam(s,$"Post {end}",new(wall-.02f,mid+end*(reachY+.1f),.05f),new(wall-.02f,mid+end*(reachY+.1f),2.66f),.3f,wale,Surface.Bark),.05f);
        // A mast stub, three shrouds with ratlines and a pennant.
        var head=new Vector3(wall-.55f,mid,4.5f);
        R(s.Limb("Mast",new(wall-.55f,mid,2.1f),head+SZ*.1f,.2f,oak,Surface.Bark),.22f);
        for(int j=-1;j<=1;j++)
            R(s.Limb($"Shroud {j}",new(wall+.02f,mid+j*.9f,2.6f),head,.05f,hemp,Surface.Bark),.26f);
        for(int j=1;j<=4;j++){
            float t=j/5.5f;
            var a=new Vector3(wall+.02f,mid-.9f,2.6f).Lerp(head,t);var b=new Vector3(wall+.02f,mid+.9f,2.6f).Lerp(head,t);
            R(s.Limb($"Ratline {j}",a,b,.035f,hemp,Surface.Bark),.3f).Lavish=j%2==0;
        }
        var pennant=R(K10Card(s,"Pennant",head+new Vector3(0,.42f,-.12f),SY,SZ,.8f,.36f,red,Surface.Silk),.3f);
        pennant.Blend=Blend.Alpha;
        var muzzles=new Vector3[3];
        for(int i=0;i<3;i++){
            float y=mid+(i-1)*pitch,x=Bulge(3),open=.55f+.05f*i,run=.72f+.04f*i,shot=fire+.2f*i;
            R(K10Card(s,$"Port {i}",new(x-.12f,y,port),SY,SZ,.56f,.44f,Rgb(.03f,.02f,.02f),Surface.Plain),.1f);
            // The lid hangs from its top edge and swings out and up.
            var hinge=new Vector3(x+.2f,y,port+.27f);
            var lid=R(s.Hub($"Lid {i}",hinge));
            lid.Hinge=SY;lid.Turn.AddRange([(0,0),(open,0),(open+.12f,-105)]);
            On(K10Card(s,$"Lid board {i}",hinge-SZ*.26f,SY,SZ,.54f,.5f,red,Surface.Plain),lid);
            var pull=On(s.Add($"Ring bolt {i}",Shape.Torus,hinge+new Vector3(.03f,0,-.4f),.14f,.14f,brass,Surface.Runestone,new(0,90,0)),lid);
            pull.Thickness=.25f;pull.Segments=10;
            // The gun runs out through the port, fires and jumps back.
            var bed=new Vector3(x-.35f,y,port);
            var piece=R(s.Hub($"Gun {i}",bed));
            piece.Path.AddRange([bed-SX*.5f,bed-SX*.5f,bed,bed,bed-SX*.32f,bed-SX*.14f]);
            piece.PathAt.AddRange([0,run,run+.12f,shot,shot+.05f,shot+.3f]);
            var barrel=On(s.Limb($"Barrel {i}",bed-SX*.25f,bed+SX*.8f,.3f,gun,Surface.Runestone),piece);
            barrel.Segments=12;
            foreach(float along in new[]{.76f,.3f}){
                var hoop=On(s.Add($"Gun ring {i}/{along}",Shape.Torus,bed+SX*along,.34f,.34f,along>.5f?brass:gun,Surface.Runestone,new(0,90,0)),piece);
                hoop.Thickness=.24f;hoop.Segments=12;
            }
            muzzles[i]=K10World(c.Source,lane,new(x+.5f,y,port));
        }
        s.Lasts(land+1.3f);

        // The shots fly in world space: a ball with a streak, a muzzle flash and smoke, and the blow.
        var air=c.Stage(born,Vector3.Zero);
        for(int i=0;i<3;i++){
            int m=c.Marks[i%c.Marks.Length];
            var from=W(muzzles[i]);
            var to=W(Places[m])+SZ*1.1f;
            var way=(to-from).Normalized();
            float shot=fire+.2f*i,force=1+.2f*i;
            var ball=air.Hub($"Ball {i}",from);
            ball.Path.AddRange([from,to]);ball.PathAt.AddRange([0,.22f]);
            ball.StartAt=shot;ball.Duration=.22f;ball.EndAtDuration=true;
            Piece B(Piece p){On(p,ball);p.EndAtDuration=true;p.Duration=.22f;p.FadeOut=0;return p;}
            B(air.Ovoid($"Shot {i}",from,SZ,.36f,.36f,gun,Surface.Runestone));
            B(air.Light($"Shot glow {i}",from,1.1f,light,Surface.Spark,.9f));
            B(air.Streak($"Shot streak {i}",from-way*1.8f,from,.42f,main,.85f));
            Brief(air.Light($"Muzzle flash {i}",from,2.8f,hot,Surface.Starburst,1),shot-.01f,.16f,.3f);
            Brief(air.Light($"Muzzle fire {i}",from+way*.5f,1.7f,main,Surface.Flame,.95f),shot,.2f,.4f);
            for(int k=0;k<2;k++){
                var smoke=air.Light($"Gun smoke {i}/{k}",from+way*(.3f+.5f*k),1.6f+.5f*k,Rgb(.55f,.55f,.56f),Surface.Smoke,.5f);
                smoke.Blend=Blend.Alpha;Brief(smoke,shot+.03f*k,.9f,.5f);smoke.Travel=way*1.1f+SZ*.6f;smoke.Lavish=k==1;
            }
            float lands=shot+.22f;
            Brief(air.Light($"Hit {i}",to,2.8f*force,hot,Surface.Starburst,1),lands-.02f,.26f,.3f);
            Brief(air.Floor($"Hit ring {i}",W(Places[m])+SZ*.14f,3.4f*force,main,Surface.Wave,.85f),lands,.42f,.15f).Lavish=i==1;
            if(i==2)Brief(air.Floor("Shot scar",W(Places[m])+SZ*.1f,3.4f,light,Surface.Fracture,.95f),lands,.9f);
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+i;
                var bit=air.Add($"Fragment {i}/{k}",Shape.BevelBlock,default,.16f,.14f,gun,Surface.Runestone,new(k*50,20,k*80));
                Arc(bit,to,to+way*.6f+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),-.7f),.6f,6);
                Brief(bit,lands+.01f*k,.42f);bit.SwingDegrees=300;bit.Lavish=k>1;
            }
        }
        air.Lasts(land+1.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.1f,0,.4f,5);
        Scatter(fx,c.Pal,Up*1.1f,0,.7f,28,true);
        Quake(c,born+fire,.07f,.2f);Quake(c,born+fire+.2f,.06f,.2f);Quake(c,born+fire+.4f,.06f,.2f);
        return born+fire;
    }

    // ── Sun Priest · Sanctuary · temple ──────────────────────────────────────
    // A ring of six slender columns rises around the party under an open ring
    // of stone and gold ribs that carry a sun disc. The disc flares on the hit
    // and a shaft of light comes down on every ally.
    float SculptSunPriest(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.7f,.63f,.5f),pale=Rgb(.8f,.75f,.62f),gold=Rgb(.85f,.66f,.22f);
        var white=Colors.White.Lerp(light,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born;
        c.Beats(Math.Min(born+.85f,hit-.17f),hit-.12f,hit+.1f,hit+1.25f);
        // A small rotunda on clear floor behind the party: around the party it filled the near half of the frame.
        const float around=1.15f;
        var facing=c.Facing.Normalized();
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.9f),1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(facing));
        // The court opens first and outlasts the temple.
        var warm=s.Floor("Warm floor",new(0,0,.05f),2*around+2,main*.5f,Surface.Stud,.35f);
        warm.FadeIn=.2f;
        var court=s.Floor("Sun court",new(0,0,.07f),2*around+1.6f,gold.Lerp(light,.5f),Surface.Sundial,.6f);
        court.FadeIn=.25f;court.SpinDegreesPerSecond=14;court.GrowFrom=.4f;court.Duration=.35f;
        Brief(s.Floor("First light",new(0,0,.09f),2*around+2.6f,light,Surface.Wave,.7f),0,.6f,.2f);
        const float eaves=2.85f,sun=3.6f,roofAt=.5f;
        float leave=land+.6f;
        foreach(var (name,width,z,tube,tint,surface,late) in new[]{("Step",2*around+.5f,.1f,.2f,stone,Surface.Masonry,0f),("Stylobate",2*around+.06f,.27f,.16f,pale,Surface.Ivory,.05f)}){
            var course=s.Add(name,Shape.Torus,new(0,0,z),width,width,tint,surface);
            course.Thickness=tube/(width*.5f);course.Segments=44;
            course.Path.AddRange([new(0,0,z-.6f),new(0,0,z),new(0,0,z),new(0,0,z-.7f)]);
            course.PathAt.AddRange([late,.22f+late,leave+.1f,leave+.4f]);
        }
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+MathF.PI/6,late=.06f+.045f*i;
            var foot=new Vector3(around*MathF.Cos(a),around*MathF.Sin(a),0);
            var rise=s.Hub($"Column {i}",foot);
            rise.Path.AddRange([foot-SZ*3.2f,foot,foot,foot-SZ*3.4f]);
            rise.PathAt.AddRange([late,.34f+late,leave,leave+.36f]);
            Piece R(Piece p){On(p,rise);return p;}
            R(s.Add($"Base {i}",Shape.BevelBlock,foot+SZ*.4f,.54f,.24f,stone,Surface.Masonry,new(0,0,Mathf.RadToDeg(a))));
            var shaft=R(s.Limb($"Shaft {i}",foot+SZ*.5f,foot+SZ*(eaves-.24f),.26f,pale,Surface.Ivory));
            shaft.Segments=12;
            foreach(float z in new[]{.58f,eaves-.32f}){
                var necking=R(s.Add($"Necking {i}/{z}",Shape.Torus,foot+SZ*z,.32f,.32f,gold,Surface.Ivory));
                necking.Thickness=.24f;necking.Segments=12;
            }
            R(s.Add($"Capital {i}",Shape.BevelBlock,foot+SZ*(eaves-.16f),.58f,.2f,stone,Surface.Masonry,new(0,0,Mathf.RadToDeg(a))));
        }
        // The roof comes down onto the columns: a stone ring, gold ribs and the sun they carry.
        var crown=new Vector3(0,0,eaves);
        var roof=s.Hub("Roof",crown);
        roof.StartAt=roofAt;
        roof.Path.AddRange([crown+SZ*1.4f,crown,crown,crown+SZ*1.1f]);
        roof.PathAt.AddRange([0,.2f,leave-roofAt,leave-roofAt+.3f]);
        float roofLife=leave-roofAt+.3f;
        Piece T(Piece p){On(p,roof);p.EndAtDuration=true;p.Duration=roofLife-(p.StartAt-roofAt);p.FadeIn=.12f;p.FadeOut=.14f;return p;}
        var lintel=T(s.Add("Entablature",Shape.Torus,crown,2*around,2*around,stone,Surface.Masonry));
        lintel.Thickness=.15f/around;lintel.Segments=44;
        var frieze=T(s.Add("Gilt band",Shape.Torus,crown+SZ*.14f,2*around,2*around,gold,Surface.Ivory));
        frieze.Thickness=.06f/around;frieze.Segments=44;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+MathF.PI/6;
            var eave=new Vector3(around*MathF.Cos(a),around*MathF.Sin(a),eaves+.12f);
            var acroterion=T(s.Limb($"Acroterion {i}",eave,eave+SZ*.4f,.2f,gold,Surface.Ivory,kind:Shape.Cone));
            acroterion.Segments=6;
            T(s.Limb($"Rib {i}",eave,new(.32f*MathF.Cos(a),.32f*MathF.Sin(a),sun-.12f),.07f,gold,Surface.Ivory));
        }
        var orb=On(s.Hub("Sun",new(0,0,sun)),roof);
        orb.StartAt=roofAt+.1f;
        float flare=land-orb.StartAt;
        orb.Sizes.AddRange([(0,.15f),(.25f,1),(flare-.12f,1),(flare,1.32f),(flare+.3f,1)]);
        Piece S(Piece p){On(p,orb);p.EndAtDuration=true;p.Duration=roofLife-.1f;p.FadeIn=.12f;p.FadeOut=.14f;return p;}
        var disc=S(s.Add("Sun disc",Shape.Cylinder,new(0,0,sun),1.3f,.1f,gold,Surface.Ivory,new(0,90,0)));
        disc.Segments=24;
        S(s.Ovoid("Sun boss",new(0,0,sun),SX,.5f,.24f,pale,Surface.Ivory));
        for(int j=0;j<12;j++){
            float a=j*MathF.Tau/12;
            var dir=new Vector3(0,MathF.Cos(a),MathF.Sin(a));
            var ray=S(s.Limb($"Ray {j}",new Vector3(0,0,sun)+dir*.68f,new Vector3(0,0,sun)+dir*(j%2==0?1.05f:.9f),.2f,gold,Surface.Ivory,kind:Shape.Cone));
            ray.Segments=6;
        }
        var corona=S(s.Light("Corona",new(0,0,sun),2.8f,light,Surface.Corona,.7f));
        corona.FadeIn=.3f;
        S(s.Light("Daylight",new(0,0,sun),1.6f,white,Surface.Spark,.8f));
        Brief(s.Light("Flare",new(0,0,sun),4.6f,white,Surface.Starburst,.55f),land-.03f,.4f,.3f);
        Brief(s.Floor("Blessing",new(0,0,.12f),2*around+3,light,Surface.Wave,.8f),land,.6f,.15f);
        s.Lasts(land+1.25f);

        // A shaft from the disc to every ally, a column of light where it lands and rising motes.
        var sky=c.Stage(born,Vector3.Zero);
        var source=W(K10World(seat,facing,new(0,0,sun)));
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            Brief(sky.Streak($"Shaft {m}",source,foot+SZ*1.2f,1.1f,light,.8f),land-.04f,.55f,.5f);
            Brief(sky.Streak($"Shaft core {m}",source,foot+SZ*1.2f,.4f,white,.9f),land-.03f,.34f,.5f).Lavish=true;
            Brief(sky.Streak($"Pillar {m}",foot+SZ*4.2f,foot+SZ*.2f,1.5f,light,.7f),land,.6f,.6f);
            Brief(sky.Light($"Grace {m}",foot+SZ*1.2f,2.6f,white,Surface.Starburst,.8f),land-.02f,.4f,.4f);
            Brief(sky.Floor($"Halo {m}",foot+SZ*.1f,2.8f,light,Surface.Wave,.85f),land,.6f,.2f);
            var seal=sky.Floor($"Sun seal {m}",foot+SZ*.09f,2.4f,gold.Lerp(light,.5f),Surface.Sundial,.8f);
            Brief(seal,land,.85f,.5f);seal.SpinDegreesPerSecond=60;seal.Lavish=true;
            for(int i=0;i<6;i++){
                float a=i*2.399963f;
                var mote=sky.Light($"Mote {m}/{i}",foot+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.3f),.4f,i%2==0?white:light,Surface.Spark,.95f);
                Brief(mote,land+.05f*i,.7f);mote.Travel=SZ*(1.8f+.2f*(i%3));mote.Lavish=i>2;
            }
        }
        sky.Lasts(land+1.1f);
        return hit-.1f;
    }

    // ── Farstrider · Star volley · falcon ────────────────────────────────────
    // A hunting falcon is cast off its perch beside the caster, climbs, hangs
    // with its wings folding, then stoops along the enemy line and rakes every
    // foe as it passes before it wheels away.
    float SculptFarstrider(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.3f,.32f,.38f),dusk=Rgb(.18f,.19f,.24f),cream=Rgb(.88f,.84f,.72f),cere=Rgb(.95f,.75f,.2f),wood=Rgb(.4f,.28f,.17f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born;
        float appear=.2f,launch=.4f,stoopT=Math.Max(launch+.3f,land-.3f),apexT=Math.Min(.8f,stoopT-.1f),tS=land-.12f,tE=land+.12f,tF=land+.55f;
        c.Beats(Math.Min(born+apexT,hit-.35f),hit-.3f,hit+.14f,hit+1.05f);
        var lane=K10Lane(c);
        var facing=c.Facing.Normalized();
        float reach=(c.Line with{Y=0}).Length();
        // The perch: a T of wood driven into the ground beside the caster.
        var post=c.Stage(born,c.Source,Heading(facing));
        var foot=new Vector3(-.3f,1.5f,0);
        Ground(post,foot,1.6f,main,light,false,land+.8f);
        var stand=post.Hub("Perch",foot);
        stand.Path.AddRange([foot-SZ*2,foot,foot,foot-SZ*2.2f]);
        stand.PathAt.AddRange([.02f,.2f,land+.3f,land+.6f]);
        On(post.Limb("Post",foot,foot+SZ*1.6f,.12f,wood,Surface.Bark),stand);
        On(K10Beam(post,"Bar",foot+new Vector3(0,-.32f,1.6f),foot+new Vector3(0,.32f,1.6f),.11f,wood,Surface.Bark),stand);
        foreach(float y in new[]{-.3f,.3f})On(post.Ovoid($"Bar end {y}",foot+new Vector3(0,y,1.6f),SY,.16f,.14f,cere*.7f,Surface.Runestone),stand);
        var leash=On(post.Add("Leash ring",Shape.Torus,foot+new Vector3(.08f,0,1.2f),.2f,.2f,cere*.7f,Surface.Runestone,new(90,0,0)),stand);
        leash.Thickness=.2f;leash.Segments=10;
        post.Lasts(land+.85f);

        // The flight, in world axes.
        var across=K10Across(c);
        var sky=c.Stage(born,Vector3.Zero);
        var o=W(K10World(c.Source,facing,new(-.3f,1.5f,1.86f)));
        var apexWorld=c.Source+lane*(reach*.38f)+Vector3.Up*4.2f;
        if((apexWorld-c.Centre).Dot(across)>0)across=-across;
        float ext=c.Spread+.6f;
        Vector3 apex=W(apexWorld),entry=W(c.Centre-across*ext+Vector3.Up*1.3f),exit=W(c.Centre+across*ext+Vector3.Up*1.3f);
        var away=W(c.Centre+across*(ext+2.8f)-lane*1.2f+Vector3.Up*3.6f);
        Vector3 Fly(float t)
        {
            if(t<=launch)return o;
            if(t<apexT){float u=Mathf.SmoothStep(0,1,(t-launch)/(apexT-launch));return o.Lerp(apex,u)+SZ*(.5f*MathF.Sin(u*MathF.PI));}
            if(t<stoopT)return apex+SZ*(.08f*MathF.Sin((t-apexT)*9));
            if(t<tS){float u=(t-stoopT)/(tS-stoopT);return apex.Lerp(entry,u*u);}
            if(t<tE)return entry.Lerp(exit,(t-tS)/(tE-tS));
            float w=Math.Min(1,(t-tE)/(tF-tE));
            return exit.Lerp(away,1-(1-w)*(1-w))+SZ*(.4f*MathF.Sin(w*MathF.PI));
        }
        float life=tF-appear;
        var bird=sky.Hub("Falcon",o);
        for(float t=0;t<=life+.001f;t+=1/30f){bird.Path.Add(Fly(appear+t));bird.PathAt.Add(t);}
        bird.StartAt=appear;bird.Duration=life;bird.EndAtDuration=true;bird.Scale=1.25f;
        bird.Sizes.AddRange([(0,.3f),(.16f,1),(tE-appear,1),(life,.5f)]);
        // It looks where it flies: down the lane on the perch, at its prey while it hangs.
        var heading=W(lane);
        var prey=(entry-apex).Normalized();
        bird.Animate=(p,t)=>{
            float clock=appear+t;
            var v=Fly(clock+.03f)-Fly(clock);
            if(clock>=apexT&&clock<stoopT)heading=heading.Lerp(prey,.2f).Normalized();
            else if(v.LengthSquared()>.0004f)heading=v.Normalized();
            var x=heading;
            var left=SZ.Cross(x);
            left=left.LengthSquared()<.01f?SY:left.Normalized();
            var up=x.Cross(left);
            float size=p.Node.Basis.Scale.X;
            p.Node.Basis=new Basis(x,left,up).Scaled(Vector3.One*size);
        };
        Vector3 P(float x,float y,float z)=>o+new Vector3(x,y,z);
        Piece R(Piece p){On(p,bird);p.EndAtDuration=true;p.Duration=life-(p.StartAt-appear);p.FadeIn=.08f;p.FadeOut=.12f;return p;}
        R(sky.Ovoid("Back",P(0,0,.04f),SX,.5f,1.25f,slate,Surface.Plasma));
        R(sky.Ovoid("Breast",P(.14f,0,-.1f),new(1,0,-.15f),.44f,.8f,cream,Surface.Plasma));
        R(sky.Ovoid("Rump",P(-.42f,0,.02f),SX,.34f,.6f,dusk,Surface.Plasma));
        R(sky.Ovoid("Head",P(.62f,0,.12f),SX,.36f,.42f,dusk,Surface.Plasma));
        R(sky.Ovoid("Throat",P(.6f,0,.02f),SX,.26f,.3f,cream,Surface.Plasma));
        R(sky.Limb("Cere",P(.78f,0,.1f),P(.98f,0,.03f),.15f,cere,Surface.Ivory,kind:Shape.Cone));
        R(sky.Limb("Hook",P(.93f,0,.06f),P(.99f,0,-.09f),.08f,dusk,Surface.Runestone,kind:Shape.Cone));
        for(int j=-1;j<=1;j++){
            var root=P(-.6f,j*.07f,.02f);
            var dir=new Vector3(-1,j*.26f,0).Normalized();
            var plume=R(K10Card(sky,$"Tail {j}",root+dir*.4f,SZ.Cross(dir),dir,.27f,.84f,j==0?slate:dusk,Surface.Feather));
            plume.Blend=Blend.Alpha;
        }
        for(int side=-1;side<=1;side+=2){
            int sd=side;
            R(sky.Light($"Eye {side}",P(.72f,side*.14f,.17f),.2f,light,Surface.Spark,1));
            R(sky.Limb($"Leg {side}",P(.02f,side*.12f,-.2f),P(.14f,side*.14f,-.48f),.09f,cere,Surface.Ivory));
            for(int k=-1;k<=1;k++)
                R(sky.Limb($"Talon {side}/{k}",P(.14f,side*.14f,-.48f),P(.3f,side*.14f+k*.07f,-.62f),.06f,dusk,Surface.Runestone,kind:Shape.Cone)).Lavish=k!=0;
            // The wing: folded on the perch, beating on the climb, tucked for the stoop.
            var shoulder=P(.15f,side*.22f,.12f);
            var wing=R(sky.Hub($"Wing {side}",shoulder));
            wing.Animate=(p,t)=>{
                float clock=appear+t,flap,sweep;
                if(clock<launch){flap=-1;sweep=1.15f;}
                else if(clock<apexT){flap=.75f*MathF.Sin((clock-launch)*24);sweep=0;}
                else if(clock<stoopT){float u=(clock-apexT)/Math.Max(.01f,stoopT-apexT);flap=.3f*MathF.Sin((clock-apexT)*20)*(1-u)-.2f*u;sweep=.9f*u;}
                else if(clock<tE){flap=-.25f;sweep=1;}
                else{flap=.7f*MathF.Sin((clock-tE)*22);sweep=0;}
                p.Node.Basis=new Basis(SZ,sd*sweep)*new Basis(SX,sd*flap);
            };
            Piece F(Piece p){On(p,wing);p.EndAtDuration=true;p.Duration=life;p.FadeIn=.08f;p.FadeOut=.12f;p.Blend=p.Kind==Shape.Rect?Blend.Alpha:p.Blend;return p;}
            var wrist=P(.08f,side*1.02f,.12f);
            F(sky.Limb($"Arm {side}",shoulder,wrist,.15f,slate,Surface.Plasma));
            F(K10Card(sky,$"Coverts {side}",P(-.06f,side*.6f,.13f),SX,SY*side,.72f,1,slate,Surface.Feather));
            for(int j=0;j<3;j++)
                F(K10Card(sky,$"Secondary {side}/{j}",P(-.38f,side*(.34f+.26f*j),.11f),SY,-SX,.3f,.72f,j%2==0?dusk:slate,Surface.Feather));
            for(int j=0;j<5;j++){
                var dir=new Vector3(-.1f-.2f*j,side,0).Normalized();
                float len=1-.08f*j;
                F(K10Card(sky,$"Primary {side}/{j}",wrist+dir*(len*.45f)-SZ*(.01f*j),SZ.Cross(dir),dir,.32f,len,j%2==0?slate:dusk,Surface.Feather));
            }
        }
        var wake=R(sky.Streak("Stoop wake",P(-2.4f,0,0),P(-.3f,0,0),.55f,main,.75f));
        wake.StartAt=stoopT;wake.Duration=tF-stoopT;wake.FadeIn=.06f;
        var gleam=R(sky.Light("Talon gleam",P(.3f,0,-.6f),.9f,light,Surface.Starburst,.9f));
        gleam.StartAt=stoopT;gleam.Duration=tF-stoopT;
        Brief(sky.Light("Cast off",o,2.2f,light,Surface.Spark,.6f),launch-.02f,.3f,.3f);
        Brief(sky.Streak("Stoop line",entry,exit,.9f,light,.6f),tS,.3f,.5f);
        sky.Lasts(tF+.1f);

        // Each foe is raked as the bird passes over it.
        foreach(int m in c.Marks){
            float pass=Math.Clamp((Places[m]-c.Centre).Dot(across)/ext,-1,1);
            var rake=c.Stage(born+land+.12f*pass,Places[m],Heading(across));
            Brief(rake.Light("Rake",new(0,0,1.2f),2.3f,light,Surface.Starburst,.95f),0,.24f,.3f);
            for(int i=-1;i<=1;i++)
                Brief(rake.Streak($"Talon mark {i}",new(-.9f,.25f*i,1.9f),new(.8f,.25f*i,.8f),.45f,i==0?light:main,.95f),.015f*(i+1),.26f,.5f);
            Brief(rake.Floor("Gust",new(0,0,.12f),2.9f,main,Surface.Wave,.8f),0,.4f,.2f).Lavish=true;
            for(int i=0;i<2;i++){
                var feather=K10Card(rake,$"Lost feather {i}",new(.2f*i,.3f-.6f*i,1.5f),SX,SZ,.2f,.5f,i==0?slate:cream,Surface.Feather);
                feather.Blend=Blend.Alpha;Brief(feather,.04f,.7f);feather.Travel=new Vector3(.5f,.3f-.6f*i,-.9f);feather.SwingDegrees=200;feather.Lavish=i==1;
            }
            rake.Lasts(.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.35f,4);
        Scatter(fx,c.Pal,Up*1.1f,0,.6f,24);
        return born+launch;
    }

    // ── Spellbinder · Mirror cage · mirrors ──────────────────────────────────
    // Tall gilt mirrors rise in a ring around the enemy line, open toward the
    // camera. A light is passed from glass to glass faster and faster, and on
    // the hit every mirror flashes white and frost takes the line.
    float SculptSpellbinder(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gilt=Rgb(.8f,.62f,.24f),dark=Rgb(.2f,.16f,.22f),glass=Rgb(.66f,.76f,.86f),ice=Rgb(.62f,.76f,.86f);
        var white=Colors.White.Lerp(light,.35f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born;
        c.Beats(Math.Min(born+.52f,hit-.15f),hit-.1f,hit+.1f,hit+1.2f);
        float around=c.Spread*.92f+.35f;
        // No turn on this stage: +Y runs upstage, so the ring is left open on the camera side.
        var s=c.Stage(born,c.Centre);
        Ground(s,Vector3.Zero,1.7f*around,main,light,false,land+1.2f);
        float[] angles=[-32,14,62,118,166,212];
        var faces=new Vector3[6];
        const float w=1.05f,h=2.5f,sill=.35f;
        for(int i=0;i<6;i++){
            float a=Mathf.DegToRad(angles[i]),late=.05f*i;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*around;
            var rise=s.Hub($"Mirror {i}",foot);
            rise.Path.AddRange([foot-SZ*3.5f,foot,foot,foot-SZ*3.7f]);
            rise.PathAt.AddRange([late,.34f+late,land+.62f,land+.96f]);
            Piece M(Piece p){On(p,rise);return p;}
            var centre=foot+SZ*(sill+h*.5f);
            M(K10Card(s,$"Glass {i}",centre,tangent,SZ,w-.08f,h-.06f,glass,Surface.Plain));
            var sheen=M(K10Card(s,$"Sheen {i}",centre-radial*.03f,tangent,SZ,w-.2f,h-.3f,Colors.White,Surface.Edge,.3f));
            sheen.FlashEvery=.5f;sheen.FlashOn=.34f;sheen.StartAt=.3f+late;
            for(int side=-1;side<=1;side+=2){
                var edge=foot+tangent*(side*w*.5f);
                M(K10Beam(s,$"Stile {i}/{side}",edge+SZ*.1f,edge+SZ*(sill+h),.13f,gilt));
                M(K10Beam(s,$"Foot {i}/{side}",edge-radial*.34f+SZ*.08f,edge+radial*.34f+SZ*.08f,.16f,dark));
                M(s.Ovoid($"Knob {i}/{side}",edge+SZ*(sill+h+.1f),SZ,.2f,.24f,gilt,Surface.Ivory));
            }
            M(K10Beam(s,$"Rail {i}",foot+tangent*(-w*.5f)+SZ*sill,foot+tangent*(w*.5f)+SZ*sill,.12f,gilt));
            M(K10Beam(s,$"Head {i}",foot+tangent*(-w*.5f)+SZ*(sill+h),foot+tangent*(w*.5f)+SZ*(sill+h),.14f,gilt));
            var crest=M(s.Add($"Crest {i}",Shape.Torus,foot+SZ*(sill+h+.1f),.56f,.56f,gilt,Surface.Ivory,K10Pose(tangent,radial)));
            crest.Thickness=.2f;crest.Segments=14;
            M(s.Ovoid($"Jewel {i}",foot+SZ*(sill+h+.12f),radial,.2f,.12f,dark,Surface.Runestone));
            faces[i]=centre-radial*.06f+SZ*.15f;
            // On the hit the glass goes white and throws a line of light to the middle.
            Brief(K10Card(s,$"White glass {i}",centre-radial*.04f,tangent,SZ,w-.08f,h-.06f,white,Surface.Plain,1),land-.02f,.36f);
            Brief(s.Light($"Glare {i}",faces[i],2.4f,white,Surface.Starburst,1),land-.02f,.3f,.3f);
            Brief(s.Streak($"Cold ray {i}",faces[i],new(0,0,1.5f),.6f,light,.85f),land-.02f,.3f,.5f).Lavish=i%2==1;
        }
        // The passed light: seven hops, each quicker than the last, then into the middle on the hit.
        int[] order=[0,3,1,4,2,5,0,3];
        float[] hops=[.14f,.12f,.1f,.09f,.08f,.07f,.05f];
        float first=land-.1f-hops.Sum();
        var orb=s.Hub("Passed light",faces[order[0]]);
        orb.StartAt=first;
        orb.Path.Add(faces[order[0]]);orb.PathAt.Add(0);
        float told=0;
        for(int k=0;k<hops.Length;k++){
            var from=faces[order[k]];var to=faces[order[k+1]];
            Brief(s.Streak($"Beam {k}",from,to,.34f,light,.75f),first+told,hops[k]+.1f,.6f).Lavish=k%2==1;
            told+=hops[k];
            orb.Path.Add(to);orb.PathAt.Add(told);
            Brief(s.Light($"Ping {k}",to,1.6f,white,Surface.Starburst,.9f),first+told-.02f,.16f,.4f);
        }
        orb.Path.Add(new(0,0,1.6f));orb.PathAt.Add(told+.1f);
        orb.Duration=told+.14f;orb.EndAtDuration=true;
        foreach(var (name,width,surface,tint) in new[]{("Light",1.1f,Surface.Spark,light),("Light star",.9f,Surface.Starburst,white)}){
            var part=On(s.Light(name,faces[order[0]],width,tint,surface,.95f),orb);
            part.EndAtDuration=true;part.Duration=told+.14f;part.FadeIn=.06f;part.FadeOut=0;
        }
        Brief(s.Light("Whiteout",new(0,0,1.6f),7.5f,white,Surface.Starburst,1),land-.02f,.4f,.3f);
        Brief(s.Floor("Frost",new(0,0,.14f),3.2f*around,light,Surface.Wave,.9f),land,.6f,.12f);
        Brief(s.Floor("Rime",new(0,0,.12f),2.6f*around,main,Surface.Fracture,.75f),land,.95f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            var mist=s.Light($"Mist {i}",new(.6f*around*MathF.Cos(a),.6f*around*MathF.Sin(a),.8f),2.6f,main.Lerp(Colors.White,.5f),Surface.Smoke,.45f);
            Brief(mist,land+.03f*i,.9f,.6f);mist.Travel=SZ*.8f;mist.Lavish=i%2==1;
        }
        s.Lasts(land+1.25f);
        foreach(int m in c.Marks)K10Frost(c.Stage(hit,Places[m]),ice,main,light,4);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.5f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.8f,30);
        Quake(c,born+.04f,.04f,.3f);
        return hit-.1f;
    }

    // ── Spellbreaker · Spell reflection · prism ──────────────────────────────
    // A great crystal on a gold tripod rises before the caster and turns
    // slowly. A beam comes down into its tip, and on the hit it throws that
    // light out as a fan of coloured rays, one to each foe, then a second fan.
    float SculptSpellbreaker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.9f,.7f,.25f),deep=Rgb(.5f,.36f,.12f),crystal=Rgb(.78f,.86f,.94f);
        var white=Colors.White.Lerp(light,.4f);
        Color[] spectrum=[Rgb(1,.25f,.2f),Rgb(1,.6f,.15f),Rgb(1,.92f,.3f),Rgb(.35f,.95f,.4f),Rgb(.3f,.85f,1),Rgb(.4f,.5f,1),Rgb(.75f,.4f,1)];
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born;
        c.Beats(Math.Min(born+.55f,hit-.15f),hit-.1f,hit+.26f,hit+1.2f);
        var lane=K10Lane(c);
        float reach=(c.Line with{Y=0}).Length();
        var seat=K9Open(c.Source+lane*Math.Min(2.4f,Math.Max(1.2f,reach*.3f)),1.8f,lane);
        var s=c.Stage(born,seat,Heading(lane));
        Ground(s,Vector3.Zero,2.3f,main,light,false,land+1.2f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.2f,Vector3.Zero,Vector3.Zero,-SZ*4.4f]);
        rise.PathAt.AddRange([.03f,.36f,land+.62f,land+.98f]);
        Piece R(Piece p){On(p,rise);return p;}
        const float cup=1.25f,heart=2.3f;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            R(s.Limb($"Leg {i}",radial*.8f+SZ*.06f,radial*.12f+SZ*cup,.13f,gold,Surface.Ivory));
            R(s.Ovoid($"Pad {i}",radial*.8f+SZ*.06f,SZ,.3f,.14f,deep,Surface.Runestone));
            var claw=R(s.Limb($"Claw {i}",radial*.3f+SZ*(cup+.05f),radial*.52f+SZ*(cup+.55f),.11f,gold,Surface.Ivory,kind:Shape.Cone));
            claw.Segments=6;
        }
        var brace=R(s.Add("Brace",Shape.Torus,new(0,0,.6f),.96f,.96f,deep,Surface.Runestone));
        brace.Thickness=.09f;brace.Segments=20;
        var collar=R(s.Add("Collar",Shape.Torus,new(0,0,cup),.5f,.5f,gold,Surface.Ivory));
        collar.Thickness=.32f;collar.Segments=16;
        R(s.Add("Cup",Shape.Cone,new(0,0,cup+.14f),.72f,.36f,deep,Surface.Runestone,new(180,0,0))).Segments=12;
        // The crystal: a six-sided column with a point at each end, turning on its seat.
        var gem=R(s.Hub("Prism",new(0,0,heart)));
        gem.Sizes.AddRange([(0,1),(land-.14f,1),(land,1.18f),(land+.16f,1),(land+.2f,1.12f),(land+.4f,1)]);
        gem.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,t*1.3f)*p.Node.Basis;
        Piece G(Piece p){On(p,gem);return p;}
        G(s.Add("Column",Shape.Cylinder,new(0,0,heart),1.05f,1.5f,crystal,Surface.Runestone)).Segments=6;
        G(s.Add("Upper point",Shape.Cone,new(0,0,heart+1.125f),1.05f,.75f,crystal,Surface.Runestone)).Segments=6;
        G(s.Add("Lower point",Shape.Cone,new(0,0,heart-1),1.05f,.5f,crystal,Surface.Runestone,new(180,0,0))).Segments=6;
        var shine=G(s.Add("Inner light",Shape.Cylinder,new(0,0,heart),1.14f,1.55f,light,Surface.Plasma,default,.28f));
        shine.Segments=6;shine.UvScroll=new(.1f,.3f);shine.FadeIn=.3f;
        var tipShine=G(s.Add("Point light",Shape.Cone,new(0,0,heart+1.14f),1.14f,.8f,light,Surface.Plasma,default,.28f));
        tipShine.Segments=6;tipShine.FadeIn=.3f;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;
            var glint=G(s.Light($"Facet glint {i}",new(.56f*MathF.Cos(a),.56f*MathF.Sin(a),heart+.3f*(i-1)),.7f,white,Surface.Starburst,.9f));
            glint.FlashEvery=.42f;glint.FlashOn=.16f;glint.StartAt=.4f+.1f*i;glint.Lavish=i==2;
        }
        var core=R(s.Light("Heart light",new(0,0,heart),2.4f,light,Surface.Corona,.6f));
        core.StartAt=.5f;core.FadeIn=.4f;
        // The beam it drinks, with motes running down it.
        float drunk=land+.45f-.5f;
        var beam=s.Streak("Sunbeam",new(0,0,5),new(0,0,heart+1.4f),1,white,.8f);
        beam.StartAt=.5f;beam.FadeIn=.2f;beam.EndAtDuration=true;beam.Duration=drunk;beam.FadeOut=.2f;
        var thread=s.Streak("Sunbeam core",new(0,0,5),new(0,0,heart+1.4f),.34f,Colors.White,.9f);
        thread.StartAt=.55f;thread.FadeIn=.2f;thread.EndAtDuration=true;thread.Duration=drunk-.05f;thread.FadeOut=.2f;
        for(int i=0;i<5;i++){
            var mote=s.Light($"Falling mote {i}",new(.12f*MathF.Cos(i*2.4f),.12f*MathF.Sin(i*2.4f),4.8f),.4f,white,Surface.Spark,.9f);
            Brief(mote,.55f+.1f*i,.3f);mote.Travel=-SZ*1.4f;mote.Lavish=i>2;
        }
        Brief(s.Light("Refraction",new(0,0,heart),6.5f,white,Surface.Starburst,1),land-.03f,.34f,.3f);
        Brief(s.Light("Second refraction",new(0,0,heart),4.6f,white,Surface.Starburst,.95f),land+.17f,.28f,.3f);
        s.Lasts(land+1.25f);

        // The fans, in world axes: a ray to each foe in a hue of its own, twice, and loose rays between.
        var air=c.Stage(born,Vector3.Zero);
        var origin=W(K10World(seat,lane,new(0,0,heart)));
        var across=K10Across(c);
        int n=0;
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var end=floor+SZ*1.1f;
            for(int wave=0;wave<2;wave++){
                float at=land+.2f*wave,size=wave==0?1:.75f;
                var hue=spectrum[(n*2+wave*3)%spectrum.Length].Lerp(light,.35f);
                Brief(air.Streak($"Ray {m}/{wave}",origin,end,.8f*size,hue,.95f),at-.03f,.3f,.5f);
                Brief(air.Streak($"Ray core {m}/{wave}",origin,end,.26f*size,Colors.White,.9f),at-.03f,.2f,.5f).Lavish=wave==1;
                Brief(air.Light($"Struck {m}/{wave}",end,2.8f*size,hue.Lerp(Colors.White,.4f),Surface.Starburst,1),at-.02f,.28f,.3f);
                Brief(air.Floor($"Colour ring {m}/{wave}",floor+SZ*(.13f+.01f*wave),3.4f*size,hue,Surface.Wave,.85f),at,.45f,.15f).Lavish=wave==1;
                if(wave==1)Brief(air.Floor($"Scorch {m}",floor+SZ*.1f,3,hue,Surface.Fracture,.9f),at,.85f);
                for(int i=0;i<3;i++){
                    float a=i*MathF.Tau/3+n+wave;
                    var chip=air.Add($"Shard {m}/{wave}/{i}",Shape.FacetedBlade,default,.14f,.4f,crystal,Surface.Runestone,new(i*50,40,i*70));
                    Arc(chip,end,end+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),-.9f),.6f,6);
                    Brief(chip,at+.01f*i,.42f);chip.SwingDegrees=320;chip.Lavish=i>0||wave==1;
                }
            }
            n++;
        }
        for(int j=0;j<6;j++){
            var point=c.Centre+across*((j-2.5f)*c.Spread*.45f)+lane*.8f;
            Brief(air.Streak($"Loose ray {j}",origin,W(point)+SZ*.2f,.4f,spectrum[j].Lerp(light,.3f),.6f),land-.03f+.2f*(j%2),.28f,.5f).Lavish=true;
        }
        air.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.45f,6);
        Scatter(fx,c.Pal,Up*1.1f,0,.7f,34);
        return hit-.1f;
    }
}
