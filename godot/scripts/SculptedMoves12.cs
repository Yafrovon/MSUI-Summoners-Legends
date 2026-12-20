using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family's own moves for the Grave Ghoul (36), the Quillboar Scout (37) and
// the Highland Wyvern (38): a churchyard of iron, spades and slabs, a briar camp
// of quill, thorn and hide, and a wyvern's own membrane, fang and venom. Each is
// written in its subject's colours and regraded by the caster's element, except
// the moves one element owns, which are drawn for that element outright.
public partial class Valley
{
    static Sculptor[] Moves12Table()=>[
        new("shelf:kind:36:1:Howl","iron grave railings",(v,c)=>v.F36RailingShriek(c),0),
        new("kind:36:1:Rip","gravedigger's spade",(v,c)=>v.F36ClawFlay(c),.1f,CastMode.Close),
        new("kind:36:2:Ambush","grave slab",(v,c)=>v.F36GraveCrawl(c),.2f,CastMode.Close),
        new("kind:36:2:Execute","great coffin nail",(v,c)=>v.F36CoffinNail(c),.24f,CastMode.Close),
        new("kind:37:0","long back quill",(v,c)=>v.F37QuillJab(c),.05f,CastMode.Close),
        new("kind:37:1:Pounce","thorn hoop",(v,c)=>v.F37HoopLeap(c),.12f,CastMode.Close),
        new("kind:37:1:Volley","quill crest rack",(v,c)=>v.F37SpineFan(c),.09f),
        new("kind:37:1:Strip","bone snout plate",(v,c)=>v.F37SnoutRush(c),.1f,CastMode.Close),
        new("kind:37:2:Ambush","hide hunting blind",(v,c)=>v.F37DustCover(c),.16f,CastMode.Close),
        new("kind:38:0","sabre fangs",(v,c)=>v.F38SabreBite(c),.06f,CastMode.Close),
        new("shelf:kind:38:1:Gust","membrane wing",(v,c)=>v.F38WingBuffet(c),.08f),
        new("kind:38:1:Plague","venom caltrops",(v,c)=>v.F38VenomTail(c),.07f),
        new("kind:38:2:Execute","diving shock cone",(v,c)=>v.F38Skybreaker(c),.26f,CastMode.Close),
        new("kind:38:2:DrainLife","obsidian heart",(v,c)=>v.F38BloodSting(c),.16f)];

    // A point in a stage's own axes as a world point, given the stage's place, heading and scale.
    static Vector3 F36World(Vector3 origin,float yaw,float scale,Vector3 local)=>
        origin+(new Vector3(local.X,local.Z,-local.Y)*scale).Rotated(Vector3.Up,yaw);
    // A unit's height, kept inside what a prop built around it can cover.
    float F36Body(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f),1.2f,2.6f);

    // ── Grave Ghoul · Railing Shriek · iron grave railings ───────────────────
    // A row of spear-tipped railings rises before the party. Claws rake along
    // it, each railing rings in turn and the glint on its tip flies to an ally.
    float F36RailingShriek(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.22f,.28f,.42f),rust=Rgb(.62f,.3f,.12f),mould=Rgb(.3f,.46f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),rake=hit-born-.3f,done=hit-born;
        c.Beats(formed:born+.4f,act:hit-.3f,settle:hit+.1f,end:hit+.9f);
        var face=c.Facing.Normalized();
        var spot=K9Open(c.Source+face*2.3f,1.3f,face);
        float yaw=Heading(face);
        var s=c.Stage(born,spot,yaw);
        Ground(s,Vector3.Zero,3.4f,main,light,false,done+.9f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.4f,.04f,.3f,done+.45f,.3f);
        const int bars=7;
        var tips=new Vector3[bars];
        for(int rail=0;rail<2;rail++)
            On(s.Limb($"Rail {rail}",new(0,-1.5f,.45f+.95f*rail),new(0,1.5f,.45f+.95f*rail),.09f,rail==0?rust:iron,Surface.Bronze),rise);
        for(int i=0;i<bars;i++){
            float y=1.26f-.42f*i,tall=i%2==0?1.75f:1.55f,wait=.03f*i,chime=rake+.2f*i/(bars-1);
            var foot=new Vector3(0,y,0);
            var bar=On(s.Hub($"Bar {i}",foot),rise);
            bar.StartAt=wait;
            // Each railing shivers as the claws reach it.
            bar.Hinge=SY;bar.Turn.AddRange([(0,0),(chime-wait,0),(chime-wait+.04f,7),(chime-wait+.1f,-5),(chime-wait+.16f,3),(chime-wait+.22f,0)]);
            On(s.Limb($"Upright {i}",foot,foot+SZ*tall,.1f,iron,Surface.Bronze),bar);
            On(s.Limb($"Spear {i}",foot+SZ*(tall-.02f),foot+SZ*(tall+.36f),.2f,i%3==1?rust:iron,Surface.Bronze,kind:Shape.Cone),bar);
            var patch=On(s.Ovoid($"Mould {i}",foot+new Vector3(.04f,0,.25f+.3f*(i%3)),SZ,.18f,.3f,mould,Surface.Plasma),bar);
            patch.Lavish=i%2==1;
            tips[i]=foot+SZ*(tall+.36f);
            Brief(On(s.Light($"Chime {i}",tips[i],.9f,light,Surface.Starburst,.9f),bar),chime,.3f,.4f);
        }
        // Three claws drawn along the rails from one end to the other.
        for(int k=0;k<3;k++){
            float z=.75f+.28f*k;
            var claw=s.Streak($"Claw {k}",new(.16f,1.9f,z),new(.16f,1.3f,z),.3f,k==1?light:main,.9f);
            claw.Path.AddRange([new(.16f,1.6f,z),new(.16f,-1.6f,z)]);
            Brief(claw,rake-.03f,.26f);
        }
        s.Lasts(done+.9f);

        // The glints leave the spear tips and land on the allies' weapons at the hit.
        var air=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            int pick=c.Marks.Length<2?bars/2:n*(bars-1)/(c.Marks.Length-1);
            float leave=rake+.2f*pick/(bars-1)+.04f,grip=Math.Min(1.5f,F36Body(m)*.7f);
            var tip=W(F36World(spot,yaw,1,tips[pick]));
            var arm=W(Places[m])+SZ*grip;
            var mote=air.Light($"Glint {m}",tip,.75f,light,Surface.Spark,1);
            Arc(mote,tip,arm,1.1f,10);
            Brief(mote,leave,Math.Max(.08f,done-leave),.6f);mote.FadeOut=.05f;
            var tail=air.Light($"Glint tail {m}",tip,.5f,main,Surface.Starburst,.7f);
            Arc(tail,tip,arm,1.1f,10);
            Brief(tail,leave+.03f,Math.Max(.08f,done-leave),.6f);tail.FadeOut=.05f;tail.Lavish=true;
            var keen=c.Stage(hit,Places[m]);
            Brief(keen.Light("Keen",new(0,0,grip),1.9f,light,Surface.Starburst,.9f),0,.35f,.3f);
            Brief(keen.Floor("Edge ring",new(0,0,.08f),2.4f,main,Surface.Wave,.8f),0,.5f,.2f);
            for(int k=0;k<2;k++)
                Brief(keen.Streak($"Edge {k}",new(.1f*k-.05f,.2f-.4f*k,grip-.5f),new(.1f*k-.05f,.2f-.4f*k,grip+.7f),.22f,k==0?light:main,.9f),.04f*k,.4f,.5f).Lavish=k==1;
            keen.Lasts(.6f);
            n++;
        }
        air.Lasts(done+.1f);
        return hit-.3f;
    }

    // ── Grave Ghoul · Claw Flay · gravedigger's spade ────────────────────────
    // A rusted spade swells and chops edge-on with the blow. A second bursts up
    // out of the ground for the next strike, and both are left caked in mould.
    float F36ClawFlay(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.62f,.3f,.12f),mould=Rgb(.3f,.5f,.2f),ash=Rgb(.42f,.4f,.38f),earth=Rgb(.04f,.03f,.02f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),chop=hit-born,second=chop+.24f;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Grave stain",new(.3f,0,.05f),3,earth,Surface.Veil,.7f).Blend=Blend.Alpha;
            // One spade standing blade-up on a pivot near the end of its shaft.
            Piece Spade(string id,Vector3 pivot){
                var hub=s.Hub($"Spade {id}",pivot);
                On(s.Limb($"Shaft {id}",pivot-SZ*.25f,pivot+SZ*1.25f,.11f,ash,Surface.Bark),hub);
                On(s.Limb($"Grip {id}",pivot+new Vector3(0,-.2f,-.25f),pivot+new Vector3(0,.2f,-.25f),.1f,ash,Surface.Bark),hub);
                On(s.Add($"Collar {id}",Shape.Cylinder,pivot+SZ*1.25f,.2f,.2f,rust,Surface.Bronze),hub);
                On(s.Add($"Blade {id}",Shape.FacetedBlade,pivot+SZ*1.75f,.74f,1.05f,rust,Surface.Bronze),hub);
                On(s.Add($"Edge {id}",Shape.FacetedBlade,pivot+SZ*1.77f,.8f,1.1f,light,Surface.Plasma,default,.3f),hub);
                for(int k=0;k<3;k++){
                    var cake=On(s.Ovoid($"Mould {id}/{k}",pivot+new Vector3(.06f*(k-1),.05f,1.45f+.28f*k),SZ,.3f,.36f,mould,Surface.Plasma),hub);
                    cake.StartAt=second+.06f+.04f*k;cake.GrowFrom=.2f;cake.Duration=.2f;cake.Lavish=k==2;
                }
                return hub;
            }
            // The first comes over from the attacker's side.
            var near=Spade("A",new(-1.45f,.3f,.6f));
            near.GrowFrom=.35f;near.Duration=.16f;
            near.Hinge=SY;near.Turn.AddRange([(0,-40),(chop-.14f,-44),(chop,62),(chop+.06f,56)]);
            // The second breaks out of the floor beyond the target and chops back.
            var beyond=new Vector3(1.2f,-.4f,.15f);
            var other=Spade("B",beyond);
            other.Path.AddRange([beyond-SZ*2.7f,beyond-SZ*2.7f,beyond]);other.PathAt.AddRange([0,chop+.04f,chop+.16f]);
            other.Hinge=SY;other.Turn.AddRange([(0,0),(chop+.16f,0),(second,-48),(second+.06f,-42)]);
            Brief(s.Floor("Burst earth",new(1.2f,-.4f,.09f),2.2f,main,Surface.Fracture,.9f),chop+.04f,.8f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var clod=s.Add($"Clod {i}",Shape.Cone,default,.18f,.3f,Rgb(.3f,.2f,.12f),Surface.Runestone,new(i*40,30,i*90));
                clod.Segments=6;clod.Lavish=i>1;
                Arc(clod,new(1.2f,-.4f,.1f),new(1.2f+.9f*MathF.Cos(a),-.4f+.9f*MathF.Sin(a),.08f),.8f,8);
                Brief(clod,chop+.06f+.02f*i,.45f);clod.SwingDegrees=260;
            }
            Brief(s.Light("Chop",new(0,0,1.3f),2.4f,light,Surface.Starburst,.95f),chop-.02f,.24f,.3f);
            Brief(s.Streak("Gash",new(-.6f,.25f,2),new(.3f,-.1f,.6f),.5f,light,.9f),chop-.01f,.3f,.5f);
            Brief(s.Light("Second chop",new(0,0,1.2f),2.1f,main,Surface.Starburst,.95f),second-.02f,.24f,.3f);
            Brief(s.Streak("Second gash",new(.6f,-.3f,1.9f),new(-.3f,.1f,.6f),.5f,main,.9f),second-.01f,.3f,.5f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.8f,main,Surface.Wave,.8f),chop,.42f,.2f);
            var spore=s.Light("Mould puff",new(0,0,1.2f),2,mould,Surface.Smoke,.45f);
            Brief(spore,second+.08f,.6f,.5f);spore.Travel=SZ*.6f;spore.Lavish=true;
            s.Lasts(second+.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Quake(c,hit+.24f,.06f,.18f);
        return hit;
    }

    // ── Grave Ghoul · Grave Crawl · grave slab ───────────────────────────────
    // The slab under the target flips up on its far edge and throws the guard
    // off. It slams flat, lifts and slams again, and lies cracked.
    float F36GraveCrawl(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.36f,.4f,.5f),moss=Rgb(.28f,.46f,.2f),earth=Rgb(.32f,.21f,.12f),dark=Rgb(.035f,.03f,.03f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),slam=hit-born,again=slam+.3f;
        foreach(int m in c.Marks){
            float size=Math.Clamp(F36Body(m)/1.8f,.9f,1.25f);
            var s=c.Stage(born,Places[m],Heading(c.Line),size);
            s.Floor("Grave earth",new(0,0,.04f),4.2f,dark,Surface.Veil,.75f).Blend=Blend.Alpha;
            Brief(s.Floor("Opened earth",new(0,0,.07f),3.6f,main,Surface.Fracture,.85f),.02f,slam+.9f);
            var hinge=s.Hub("Slab",new(1.15f,0,.16f));
            hinge.Hinge=SY;
            hinge.Turn.AddRange([(0,0),(.1f,0),(.26f,86),(slam-.12f,88),(slam,0),(slam+.07f,7),(again-.13f,44),(again,0),(again+.05f,3),(again+.12f,0)]);
            // Five courses side by side make the slab, with a rounded head at the near end.
            for(int j=0;j<5;j++){
                var course=On(s.Add($"Stone {j}",Shape.BevelBlock,new(.05f,(j-2)*.29f,.16f),2.2f,.3f,j%2==0?stone:stone*.86f,Surface.Masonry),hinge);
                course.FadeIn=.1f;course.StartAt=.015f*j;
            }
            On(s.Ovoid("Headstone",new(-1.05f,0,.16f),SY,.52f,1.45f,stone,Surface.Masonry),hinge).FadeIn=.1f;
            On(s.Limb("Carved line",new(-.7f,0,.33f),new(.8f,0,.33f),.07f,stone*.45f,Surface.Runestone),hinge);
            On(s.Limb("Carved bar",new(-.35f,-.4f,.33f),new(-.35f,.4f,.33f),.07f,stone*.45f,Surface.Runestone),hinge);
            for(int i=0;i<4;i++){
                var tuft=On(s.Ovoid($"Moss {i}",new(-.7f+.5f*i,.42f*(i%2*2-1),.32f),SZ,.5f-.06f*i,.14f,moss,Surface.Plasma),hinge);
                tuft.Lavish=i>1;
            }
            // The guard is thrown clear as the slab tips up.
            var guard=s.Ovoid("Guard",new(-.2f,0,1.1f),SX,.95f,.14f,light,Surface.Plasma,.55f);
            Arc(guard,new(-.2f,0,1.1f),new(2.5f,.9f,.2f),1.7f,10);
            Brief(guard,.14f,.5f);guard.SwingDegrees=420;
            Brief(s.Light("Thrown",new(-.2f,0,1.1f),2,light,Surface.Starburst,.8f),.14f,.24f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var clod=s.Add($"Clod {i}",Shape.Cone,default,.2f,.32f,earth,Surface.Runestone,new(i*50,25,i*70));
                clod.Segments=6;clod.Lavish=i>2;
                Arc(clod,new(-.6f,0,.2f),new(-.6f+1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.08f),1+.2f*(i%3),8);
                Brief(clod,.12f+.02f*i,.5f);clod.SwingDegrees=280;
            }
            Brief(s.Light("Slam",new(0,0,.6f),3.2f,light,Surface.Starburst,.95f),slam-.02f,.26f,.3f);
            Brief(s.Floor("Slam ring",new(0,0,.12f),4.6f,main,Surface.Wave,.9f),slam,.5f,.15f);
            Brief(s.Light("Second slam",new(0,0,.6f),2.6f,main,Surface.Starburst,.95f),again-.02f,.26f,.3f);
            Brief(s.Floor("Second ring",new(0,0,.14f),4,light,Surface.Wave,.8f),again,.5f,.15f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var dust=s.Light($"Dust {i}",new(1.3f*MathF.Cos(a),1.1f*MathF.Sin(a),.4f),2,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
                Brief(dust,(i%2==0?slam:again)+.02f*i,.8f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i>1;
            }
            // It lies cracked.
            var crack=s.Floor("Crack",new(.05f,0,.36f),2.4f,Rgb(.04f,.04f,.05f),Surface.Fracture,.95f);
            crack.Blend=Blend.Alpha;crack.StartAt=again;
            Brief(s.Floor("Crack light",new(.05f,0,.37f),2.4f,light,Surface.Fracture,.9f),again,.5f);
            s.Lasts(again+.7f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.2f,0,.8f,30,true);
        Quake(c,hit+.3f,.08f,.2f);
        return hit;
    }

    // ── Grave Ghoul · Coffin Nail · great coffin nail (Light) ────────────────
    // A gold nail hangs point-down over the target and a marble sexton's mallet
    // swings up behind it. One blow drives it through the floor and pale light
    // bursts from the crack.
    float F36CoffinNail(Casting c)
    {
        c.Tone=null;
        Color gold=Rgb(.95f,.72f,.22f),deep=Rgb(.62f,.42f,.1f),marble=Rgb(.6f,.58f,.55f),vein=Rgb(.44f,.45f,.5f),sky=Rgb(.7f,.88f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),blow=hit-born;
        foreach(int m in c.Marks){
            // An enemy has about three units of headroom and its name plate covers the space over its head, so the
            // nail leans in from the clearer side, aimed at the floor under the target, with the mallet behind its
            // head. The stage's forward axis is the way the nail leans.
            var feet=Places[m];
            float away=c.Line.X>=0?1:-1,drift=c.Who.Enemy?-.3f:.35f;
            var stand=feet-K9Dir(c)*1.4f;
            Vector3 near=feet+new Vector3(away*2.3f,0,drift*2.3f),far=feet+new Vector3(-away*2.3f,0,drift*2.3f);
            float nearRoom=Places.Values.Min(unit=>new Vector2(unit.X-near.X,unit.Z-near.Z).Length());
            float farRoom=Math.Min(new Vector2(stand.X-far.X,stand.Z-far.Z).Length(),Places.Values.Min(unit=>new Vector2(unit.X-far.X,unit.Z-far.Z).Length()));
            var lean=new Vector3(nearRoom+.5f>=farRoom?away:-away,0,drift).Normalized();
            var s=c.Stage(born,feet,Heading(lean),c.Who.Enemy?.88f:1);
            s.Floor("Shadow",new(0,0,.04f),3.4f,Rgb(.05f,.05f,.06f),Surface.Veil,.6f).Blend=Blend.Alpha;
            const float tilt=48;
            float slope=Mathf.DegToRad(tilt);
            // Up the nail from its point, and square to it, outward and down.
            var axis=new Vector3(MathF.Sin(slope),0,MathF.Cos(slope));
            var square=new Vector3(MathF.Cos(slope),0,-MathF.Sin(slope));
            // The nail, authored with its point at the hub, poised at the target's side.
            var point=new Vector3(-.2f,0,0)+axis*.9f;
            var nail=s.Hub("Nail",point);
            nail.Path.AddRange([point,point,point-axis*1.5f]);nail.PathAt.AddRange([0,blow,blow+.06f]);
            nail.GrowFrom=.2f;nail.Duration=.25f;
            var spike=On(s.Limb("Nail point",point+axis*.66f,point,.34f,gold,Surface.Bronze,kind:Shape.Cone),nail);
            spike.Segments=8;
            On(s.Limb("Nail shaft",point+axis*.62f,point+axis*1.9f,.34f,gold,Surface.Bronze),nail).Segments=8;
            On(s.Limb("Nail head",point+axis*1.9f,point+axis*2.1f,.95f,gold,Surface.Bronze),nail);
            var collar=On(s.Add("Nail collar",Shape.Torus,point+axis*1.74f,.56f,.56f,deep,Surface.Bronze,new(0,tilt,0)),nail);
            collar.Thickness=.25f;
            On(s.Light("Nail glint",point+axis*2.2f,1.1f,sky,Surface.Spark,.8f),nail);
            // The mallet, authored resting on the nail head, turns about its pommel.
            var face=point+axis*2.48f;
            var pommel=face+square*1.15f;
            var mallet=s.Hub("Mallet",pommel);
            mallet.StartAt=.12f;mallet.GrowFrom=.2f;mallet.Duration=.22f;
            mallet.Hinge=SY;mallet.Turn.AddRange([(0,62),(blow-.28f,70),(blow-.12f,0),(blow-.07f,7),(blow+.3f,7)]);
            On(s.Limb("Haft",pommel,face,.16f,vein,Surface.Ivory),mallet);
            On(s.Ovoid("Pommel",pommel,SZ,.3f,.3f,gold,Surface.Bronze),mallet);
            On(s.Limb("Mallet head",face-axis*.37f,face+axis*.37f,.8f,marble,Surface.Masonry),mallet);
            for(int k=-1;k<=1;k+=2){
                var band=On(s.Add($"Mallet band {k}",Shape.Torus,face+axis*(.28f*k),.84f,.84f,gold,Surface.Bronze,new(0,tilt,0)),mallet);
                band.Thickness=.1f;band.Segments=20;
            }
            // The floor gives way and light comes up through it.
            Brief(s.Light("Blow",point+axis*2.2f,3,Colors.White.Lerp(gold,.3f),Surface.Starburst,1),blow-.03f,.26f,.3f);
            var gilt=s.Floor("Gilt crack",new(0,0,.08f),3.8f,gold,Surface.Fracture,.9f);
            gilt.StartAt=blow;gilt.FadeIn=.05f;gilt.GrowFrom=.4f;gilt.Duration=.2f;
            Brief(s.Floor("Pale crack",new(0,0,.09f),4.4f,sky,Surface.Fracture,1),blow,1,.4f);
            Brief(s.Streak("Light shaft",new(0,0,.1f),new(0,0,3.6f),1.5f,sky,.85f),blow,.6f,.4f);
            Brief(s.Light("Burst",new(0,0,.7f),5,sky,Surface.Starburst,1),blow-.01f,.4f,.3f);
            Brief(s.Floor("Ring",new(0,0,.12f),5.4f,gold,Surface.Wave,.9f),blow,.55f,.12f);
            Brief(s.Floor("Pale ring",new(0,0,.14f),4.4f,sky,Surface.Wave,.8f),blow+.12f,.55f,.12f).Lavish=true;
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f;
                Brief(s.Streak($"Ray {i}",new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.1f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),2.3f+.3f*(i%2)),.4f,i%2==0?sky:gold,.85f),blow+.02f*i,.45f,.5f).Lavish=i>2;
            }
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.24f,.18f,marble,Surface.Masonry,new(i*45,20,i*80));
                Arc(chip,new(0,0,.2f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.1f),.9f+.2f*(i%3),8);
                Brief(chip,blow+.015f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i%2==1;
            }
            s.Lasts(blow+1.05f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*.6f,0,.5f,6);
            Scatter(fx,c.Pal,Up*.2f,0,.9f,40,true);
        }
        return hit;
    }

    // ── Quillboar Scout · Quill Jab · long back quill ────────────────────────
    // One long quill drives in with the jab, stands in the target for a moment
    // and drops.
    float F37QuillJab(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.57f,.48f),brown=Rgb(.32f,.2f,.12f),paint=Rgb(.16f,.36f,.75f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.09f),stab=hit-born;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.3f,F36Body(m)*.6f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2,Rgb(.03f,.025f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var point=new Vector3(.12f,.05f,chest);
            var quill=s.Hub("Quill",point);
            quill.Path.AddRange([point-SX*1.1f+SZ*.1f,point,point,point-SZ*(chest-.12f)]);
            quill.PathAt.AddRange([0,stab,stab+.4f,stab+.58f]);
            quill.GrowFrom=.35f;quill.Duration=stab+.02f;
            // Its butt droops as it lets go.
            quill.Hinge=SY;quill.Turn.AddRange([(0,-6),(stab,0),(stab+.38f,0),(stab+.58f,-24)]);
            var butt=point-SX*1.75f;
            On(s.Limb("Shaft",butt,point,.17f,ivory,Surface.Ivory,kind:Shape.Cone),quill);
            On(s.Limb("Tip",point-SX*.42f,point+SX*.03f,.11f,brown,Surface.Runestone,kind:Shape.Cone),quill);
            On(s.Ovoid("Butt",butt,SX,.2f,.24f,brown,Surface.Runestone),quill);
            for(int k=0;k<3;k++){
                float back=.75f+.3f*k;
                var band=On(s.Add($"Paint {k}",Shape.Torus,point-SX*back,.17f*back/1.75f+.07f,.17f*back/1.75f+.07f,paint,Surface.Plain,Aim(SX)),quill);
                band.Thickness=.35f;band.Segments=10;
            }
            Brief(s.Streak("Thrust",point-SX*2.2f,point,.4f,light,.8f),stab-.07f,.2f,.5f);
            Brief(s.Light("Jab",point,1.8f,light,Surface.Starburst,.95f),stab-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.3f,main,Surface.Wave,.8f),stab,.4f,.25f);
            s.Lasts(stab+.72f);
        }
        return hit;
    }

    // ── Quillboar Scout · Hoop Leap · thorn hoop ─────────────────────────────
    // A hoop of thorn vine stands up in the lane for the leap. On the blow it
    // drops over the target, cinches tight and springs apart.
    float F37HoopLeap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color vine=Rgb(.24f,.42f,.17f),dry=Rgb(.6f,.5f,.3f),berry=Rgb(.78f,.1f,.16f);
        float hit=c.Contact,born=.05f,drop=hit-born,leap=drop-.24f,spring=drop+.34f;
        foreach(int m in c.Marks){
            float reach=Math.Max(2.4f,(Places[m]-c.Source).Length());
            float waist=Math.Min(1.15f,F36Body(m)*.55f),r=Math.Clamp(F36Body(m)*.62f,1,1.35f);
            var s=c.Stage(born,Places[m],Heading(Places[m]-c.Source));
            var over=new Vector3(0,0,waist);
            var lane=new Vector3(-reach*.48f,0,r+.1f);
            s.Floor("Lane stain",lane with{Z=.05f},2.4f,Rgb(.03f,.04f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Brief(s.Floor("Sprout ring",lane with{Z=.08f},2.6f,main,Surface.Wave,.8f),0,.45f,.25f);
            // Authored lying round the target. It stands on edge in the lane until the leap.
            var hoop=s.Hub("Hoop",over);
            hoop.Hinge=SY;hoop.Turn.AddRange([(0,90),(leap,90),(drop-.04f,6),(drop,0)]);
            hoop.Path.AddRange([lane,lane,new(-.3f,0,waist+1.5f),over]);
            hoop.PathAt.AddRange([0,leap,drop-.07f,drop]);
            hoop.GrowFrom=.15f;hoop.Duration=.28f;
            hoop.Sizes.AddRange([(0,1),(drop,1),(drop+.09f,.6f),(drop+.3f,.56f),(drop+.36f,1.25f)]);
            const int links=10;
            for(int i=0;i<links;i++){
                float a=i*MathF.Tau/links,b=(i+1)*MathF.Tau/links,wait=.02f*i;
                Vector3 p=over+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),0),q=over+new Vector3(r*MathF.Cos(b),r*MathF.Sin(b),.06f*(i%2==0?1:-1));
                var away=new Vector3(MathF.Cos(a+.3f),MathF.Sin(a+.3f),.25f)*1.7f;
                // Every part of a link flies off together when the hoop springs.
                void Fly(Piece part,Vector3 rest){
                    On(part,hoop);part.StartAt=wait;
                    part.Path.AddRange([rest,rest,rest+away]);part.PathAt.AddRange([0,spring-wait,spring-wait+.26f]);
                }
                Fly(s.Limb($"Vine {i}",p,q,.17f,i%2==0?vine:dry,Surface.Bark),p);
                var thorn=s.Limb($"Thorn {i}",p,p+new Vector3(.34f*MathF.Cos(a),.34f*MathF.Sin(a),.1f),.12f,dry,Surface.Bark,kind:Shape.Cone);
                thorn.Lavish=i%2==1;
                Fly(thorn,p);
                if(i%2==0)Fly(s.Ovoid($"Berry {i}",p+SZ*.13f,SZ,.18f,.18f,berry,Surface.Plasma),p+SZ*.13f);
            }
            Brief(s.Light("Snare",over,2.6f,light,Surface.Starburst,.95f),drop-.02f,.26f,.3f);
            Brief(s.Floor("Cinch ring",new(0,0,.1f),3.2f,main,Surface.Wave,.85f),drop+.06f,.45f,.2f);
            Brief(s.Light("Sprung",over,2,main,Surface.Starburst,.8f),spring-.02f,.24f,.3f).Lavish=true;
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.2f;
                var leaf=s.Light($"Leaf {i}",over+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.2f),.45f,vine,Surface.Leaf,.9f);
                Brief(leaf,spring+.02f*i,.5f);leaf.Travel=new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.7f);leaf.Lavish=i>1;
            }
            s.Lasts(spring+.45f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        return hit;
    }

    // ── Quillboar Scout · Spine Fan · quill crest rack ───────────────────────
    // A crest of ivory quills on a hide-strap frame stands up beside the scout
    // and snaps forward. Half the quills fly, it snaps again and the rest follow.
    float F37SpineFan(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.57f,.48f),hide=Rgb(.56f,.42f,.26f),paint=Rgb(.16f,.36f,.75f),stake=Rgb(.3f,.22f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),first=hit-born-.2f,next=first+.22f,land=hit-born;
        c.Beats(formed:born+.42f,act:hit-.22f,settle:hit+.28f,end:hit+1);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+new Vector3(0,0,-2.3f)+dir*.4f,1.2f,new Vector3(0,0,-1));
        var aim=c.Centre-spot;aim.Y=0;
        aim=aim.Length()>.3f?aim.Normalized():dir;
        float yaw=Heading(aim);
        var s=c.Stage(born,spot,yaw);
        Ground(s,Vector3.Zero,2.6f,main,light,false,next+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.04f,.3f,next+.6f,.3f);
        var frame=On(s.Hub("Frame",new(0,0,.1f)),rise);
        frame.Hinge=SY;
        frame.Turn.AddRange([(0,-14),(first-.12f,-24),(first,34),(first+.1f,-8),(next-.1f,-24),(next,34),(next+.14f,0)]);
        for(int side=-1;side<=1;side+=2){
            On(s.Limb($"Stake {side}",new(0,.95f*side,0),new(0,.95f*side,1.6f),.14f,stake,Surface.Bark),frame);
            On(s.Limb($"Strap {side}",new(.03f,-.95f*side,.5f),new(.03f,.95f*side,1.45f),.07f,hide,Surface.Bark),frame);
            On(s.Ovoid($"Lashing {side}",new(0,.95f*side,1.45f),SZ,.26f,.3f,hide,Surface.Plasma),frame);
            On(s.Ovoid($"Low lashing {side}",new(0,.95f*side,.5f),SZ,.24f,.28f,hide,Surface.Plasma),frame).Lavish=true;
        }
        On(s.Limb("Crossbar",new(0,-1.05f,1.45f),new(0,1.05f,1.45f),.13f,stake,Surface.Bark),frame);
        On(s.Limb("Low bar",new(0,-1.05f,.5f),new(0,1.05f,.5f),.1f,stake,Surface.Bark),frame);
        const int quills=10;
        for(int i=0;i<quills;i++){
            float y=-.9f+.2f*i,launch=i%2==0?first:next,wait=.03f*i;
            var seat=new Vector3(0,y,1.5f);
            var lean=new Vector3(-.1f,y*.35f,1).Normalized();
            float tall=1.25f+.2f*(1-Math.Abs(y));
            var quill=On(s.Limb($"Quill {i}",seat,seat+lean*tall,.15f,ivory,Surface.Ivory,kind:Shape.Cone),frame);
            quill.StartAt=wait;quill.EndAtDuration=true;quill.Duration=launch-wait;quill.FadeOut=0;
            var band=On(s.Add($"Paint {i}",Shape.Torus,seat+lean*.3f,.2f,.2f,paint,Surface.Plain,Aim(lean)),frame);
            band.Thickness=.3f;band.Segments=10;
            band.StartAt=wait;band.EndAtDuration=true;band.Duration=launch-wait;band.FadeOut=0;band.Lavish=i%3==2;
        }
        Brief(s.Light("Snap",new(.6f,0,2.2f),2.6f,light,Surface.Starburst,.9f),first-.02f,.22f,.3f);
        Brief(s.Light("Second snap",new(.6f,0,2.2f),2.4f,main,Surface.Starburst,.9f),next-.02f,.22f,.3f);
        s.Lasts(next+1.1f);

        // The quills in flight, one or two to a foe in each volley.
        var air=c.Stage(born,Vector3.Zero);
        var crest=W(F36World(spot,yaw,1,new(.9f,0,2.3f)));
        int per=c.Marks.Length<=2?2:1;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.2f,F36Body(m)*.6f);
            for(int v=0;v<2;v++)
            for(int k=0;k<per;k++){
                float leave=(v==0?first:next)+.02f*k;
                var tip=W(Places[m])+new Vector3(0,.18f*(k*2-1)*(per-1),chest+.12f*v);
                var way=(tip-crest).Normalized();
                var rest=tip-way*1.3f;
                var dart=air.Limb($"Flight {m}/{v}/{k}",rest,tip,.15f,ivory,Surface.Ivory,kind:Shape.Cone);
                dart.Path.AddRange([crest,rest,rest]);dart.PathAt.AddRange([0,.2f,.5f]);
                dart.StartAt=leave;dart.Duration=.52f;dart.EndAtDuration=true;dart.FadeOut=.1f;
                var trail=air.Streak($"Trail {m}/{v}/{k}",crest,crest+way*1.2f,.3f,v==0?light:main,.8f);
                trail.Path.AddRange([crest+way*.6f,rest+way*.2f]);
                Brief(trail,leave,.2f);trail.Lavish=k==1;
            }
            var st=c.Stage(hit,Places[m]);
            for(int v=0;v<2;v++){
                Brief(st.Light($"Stick {v}",new(0,0,chest+.12f*v),1.9f,v==0?light:main,Surface.Starburst,.9f),.22f*v,.24f,.3f);
                Brief(st.Floor($"Ring {v}",new(0,0,.08f),2.4f+.4f*v,main,Surface.Wave,.75f),.22f*v,.4f,.2f).Lavish=v==1;
            }
            st.Lasts(.75f);
        }
        air.Lasts(land+.85f);
        Quake(c,hit+.22f,.04f,.15f);
        return hit-.3f;
    }

    // ── Quillboar Scout · Snout Rush · bone snout plate (Light) ──────────────
    // A marble-white snout plate with a gold ring rams a pale shield disc that
    // forms on the target. The disc splits and its halves fly apart.
    float F37SnoutRush(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.58f,.54f),shade=Rgb(.44f,.43f,.42f),gold=Rgb(.95f,.72f,.22f),sky=Rgb(.7f,.88f,1),pane=Rgb(.42f,.56f,.7f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.4f),ram=hit-born;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.2f,F36Body(m)*.58f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(-.3f,0,.05f),2.6f,Rgb(.05f,.05f,.06f),Surface.Veil,.5f).Blend=Blend.Alpha;
            // The ward: two pale lenses side by side inside one rim.
            var ward=new Vector3(-.5f,0,chest);
            for(int side=-1;side<=1;side+=2){
                var seat=ward+SY*(.3f*side);
                var half=s.Ovoid($"Ward {side}",seat,SX,.95f,.12f,pane,Surface.Plasma);
                half.FadeIn=.12f;half.GrowFrom=.3f;half.Duration=.18f;
                half.Path.AddRange([seat,seat,seat+new Vector3(.5f,1.5f*side,.5f),seat+new Vector3(.9f,2.3f*side,.15f-chest)]);
                half.PathAt.AddRange([0,ram,ram+.16f,ram+.36f]);
                half.Hinge=SZ;half.Turn.AddRange([(0,0),(ram,0),(ram+.36f,140*side)]);
            }
            var rim=s.Add("Ward rim",Shape.Torus,ward,1.6f,1.6f,sky,Surface.Plain,Aim(SX),.7f);
            rim.Thickness=.07f;rim.Segments=24;
            Brief(rim,.02f,ram,.3f);rim.FadeOut=.05f;
            var shine=s.Light("Ward light",ward,2.2f,sky,Surface.Corona,.6f);
            Brief(shine,.02f,ram+.05f,.4f);shine.FadeOut=.08f;
            // The plate, authored with its tip against the ward.
            var tip=new Vector3(-.62f,0,chest);
            var plate=s.Hub("Snout plate",tip);
            plate.Path.AddRange([tip-SX*1.5f,tip-SX*1.5f,tip,tip-SX*.25f]);plate.PathAt.AddRange([0,ram-.1f,ram,ram+.12f]);
            plate.GrowFrom=.4f;plate.Duration=.2f;
            On(s.Limb("Snout",tip-SX*1.25f,tip,.78f,marble,Surface.Ivory,kind:Shape.Cone),plate).Segments=10;
            On(s.Ovoid("Brow plate",tip-SX*.85f+SZ*.3f,new(.3f,0,1),.8f,.18f,shade,Surface.Ivory),plate);
            On(s.Limb("Ridge",tip-SX*1.2f+SZ*.36f,tip-SX*.3f+SZ*.12f,.14f,shade,Surface.Ivory),plate);
            var nose=On(s.Add("Gold ring",Shape.Torus,tip-SX*.34f,.36f,.36f,gold,Surface.Bronze,Aim(SX)),plate);
            nose.Thickness=.3f;nose.Segments=16;
            for(int side=-1;side<=1;side+=2)
                On(s.Limb($"Tusk {side}",tip+new Vector3(-.95f,.3f*side,-.08f),tip+new Vector3(-.35f,.44f*side,.26f),.15f,gold,Surface.Bronze,kind:Shape.Cone),plate);
            Brief(s.Light("Ram",ward,2.8f,Colors.White.Lerp(sky,.4f),Surface.Starburst,1),ram-.02f,.26f,.3f);
            Brief(s.Streak("Split",ward-SZ*.9f,ward+SZ*.9f,.5f,gold,.95f),ram-.01f,.22f,.5f);
            Brief(s.Floor("Ring",new(-.3f,0,.1f),3.2f,gold,Surface.Wave,.85f),ram,.45f,.2f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.7f;
                var shard=s.Add($"Shard {i}",Shape.FacetedBlade,default,.16f,.42f,sky,Surface.Plasma,new(i*40,30,i*70),.8f);
                Arc(shard,ward,ward+new Vector3(.4f,1.2f*MathF.Cos(a),1.1f*MathF.Sin(a)+.3f),.4f,6);
                Brief(shard,ram+.01f*i,.36f);shard.Lavish=i>1;
            }
            s.Lasts(ram+.62f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        return hit;
    }

    // ── Quillboar Scout · Dust Cover · hide hunting blind ────────────────────
    // A blind of three hide panels unfolds before the target. A hooked quill
    // comes through its slit and drags the guard away, two more thrust in turn
    // and the blind folds flat.
    float F37DustCover(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.6f,.46f,.28f),patch=Rgb(.45f,.33f,.2f),stake=Rgb(.32f,.4f,.3f),paint=Rgb(.75f,.14f,.1f),ivory=Rgb(.6f,.57f,.48f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.86f),strike=hit-born,strip=strike-.32f,again=strike+.22f,fold=again+.3f;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.25f,F36Body(m)*.6f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Camp dust",new(-1,0,.04f),4,Rgb(.05f,.04f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Brief(s.Floor("Scuff",new(-1,0,.08f),3.4f,main,Surface.Wave,.7f),0,.5f,.3f);
            // Three panels, each hinged along its foot, lying toward the attacker until they stand.
            for(int p=-1;p<=1;p++){
                float turn=p*32,rad=Mathf.DegToRad(turn),wait=.05f*Math.Abs(p);
                var foot=new Vector3(-1-.36f*Math.Abs(p),1.3f*p,.04f);
                var across=new Vector3(MathF.Sin(rad),-MathF.Cos(rad),0);
                var facing=new Vector3(-MathF.Cos(rad),-MathF.Sin(rad),0);
                var panel=s.Hub($"Panel {p}",foot);
                panel.Hinge=across;
                panel.Turn.AddRange([(0,88),(.06f+wait,88),(.3f+wait,0),(fold,0),(fold+.22f,88)]);
                On(K9Card(s,$"Hide {p}",foot,1.5f,1.9f,hide,Surface.Plain,new(0,0,turn-90)),panel);
                On(K9Card(s,$"Stitched patch {p}",foot+facing*.03f+SZ*.5f,.7f,.8f,patch,Surface.Plain,new(0,0,turn-90)),panel).Lavish=p!=0;
                for(int e=-1;e<=1;e+=2)
                    On(s.Limb($"Stake {p}/{e}",foot+across*(.75f*e),foot+across*(.75f*e)+SZ*2.05f,.09f,stake,Surface.Bark),panel);
                On(s.Limb($"Top rail {p}",foot+across*-.78f+SZ*1.9f,foot+across*.78f+SZ*1.9f,.07f,stake,Surface.Bark),panel);
                if(p==0){
                    var eye=On(s.Add("War paint",Shape.Torus,foot+facing*.05f+SZ*1.5f,.56f,.56f,paint,Surface.Plain,Aim(facing)),panel);
                    eye.Thickness=.16f;eye.Segments=18;
                    On(s.Limb("Slit",foot+facing*.04f+across*-.5f+SZ*chest,foot+facing*.04f+across*.5f+SZ*chest,.08f,Rgb(.05f,.04f,.03f),Surface.Runestone),panel);
                }else
                    On(s.Limb($"Paint slash {p}",foot+facing*.05f+across*-.4f+SZ*.7f,foot+facing*.05f+across*.4f+SZ*1.5f,.08f,paint,Surface.Plain),panel);
            }
            // Three hooked quills, authored thrust through. Each waits behind the blind, stabs and draws back.
            for(int k=0;k<3;k++){
                float at=k==0?strip:k==1?strike:again;
                var tip=new Vector3(-.1f,k==0?0:.28f*(k*2-3),chest+(k==0?0:.2f*(3-k*2)));
                var back=tip-SX*1.35f;
                var quill=s.Hub($"Quill {k}",tip);
                quill.StartAt=at-.1f;quill.Duration=.34f;quill.EndAtDuration=true;
                quill.Path.AddRange([back,back,tip,tip,back]);quill.PathAt.AddRange([0,.03f,.1f,.18f,.3f]);
                On(s.Limb($"Quill shaft {k}",tip-SX*1.9f,tip,.15f,ivory,Surface.Ivory,kind:Shape.Cone),quill);
                On(s.Limb($"Hook {k}",tip-SX*.05f,tip+new Vector3(-.4f,0,.22f),.1f,ivory*.8f,Surface.Ivory,kind:Shape.Cone),quill);
                if(k==0)continue;
                Brief(s.Light($"Stab {k}",tip,2.3f,k==1?light:main,Surface.Starburst,.95f),at-.02f,.24f,.3f);
                Brief(s.Streak($"Rip {k}",tip+new Vector3(-.3f,0,.5f),tip+new Vector3(.6f,0,-.4f),.45f,light,.9f),at,.28f,.5f);
            }
            // The guard is hooked off the target and flung over the blind.
            var guardAt=new Vector3(-.35f,0,chest);
            var guard=s.Ovoid("Guard",guardAt,SX,.9f,.12f,light,Surface.Plasma,.5f);
            guard.StartAt=strip-.16f;guard.FadeIn=.1f;guard.Duration=.62f;guard.EndAtDuration=true;guard.FadeOut=.15f;
            guard.Path.AddRange([guardAt,guardAt,new(-1.2f,0,chest),new(-2.4f,.5f,2.3f)]);guard.PathAt.AddRange([0,.18f,.36f,.6f]);
            Brief(s.Light("Hooked",guardAt,1.9f,light,Surface.Starburst,.8f),strip,.24f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),3,main,Surface.Wave,.85f),strike,.45f,.2f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f;
                var dust=s.Light($"Dust {i}",new(-1+1.4f*MathF.Cos(a),1.5f*MathF.Sin(a),.4f),1.9f,Rgb(.55f,.47f,.36f),Surface.Smoke,.5f);
                Brief(dust,i<3?.05f*i:fold+.04f*i,.8f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i%2==1;
            }
            s.Lasts(fold+.4f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.4f,0,.7f,24);
        Quake(c,hit+.22f,.06f,.15f);
        return hit;
    }

    // ── Highland Wyvern · Sabre Bite · sabre fangs ───────────────────────────
    // Two long curved gold fangs swing down beside the bite, puncture once and
    // fold back.
    float F38SabreBite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color fang=Rgb(.9f,.68f,.2f),gum=Rgb(.62f,.1f,.14f),teal=Rgb(.14f,.45f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.13f),bite=hit-born;
        foreach(int m in c.Marks){
            float root=Math.Clamp(F36Body(m)*1.02f,1.5f,2.25f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2,Rgb(.03f,.02f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
            for(int side=-1;side<=1;side+=2){
                var socket=new Vector3(-.3f,.2f*side,root);
                var hub=s.Hub($"Fang {side}",socket);
                // Folded back along the bite, then down through the target and back again.
                hub.Hinge=SY;hub.Turn.AddRange([(0,96),(.03f,96),(bite,-8),(bite+.06f,0),(bite+.24f,0),(bite+.4f,96)]);
                var bend=socket+new Vector3(.12f,0,-.5f);
                var end=socket+new Vector3(.02f,0,-.98f);
                On(s.Limb($"Root {side}",socket,bend,.2f,fang,Surface.Bronze),hub);
                On(s.Limb($"Point {side}",bend,end,.19f,fang,Surface.Bronze,kind:Shape.Cone),hub);
                On(s.Ovoid($"Gum {side}",socket+SZ*.04f,SZ,.36f,.3f,gum,Surface.Plasma),hub);
                On(s.Ovoid($"Sheath {side}",socket+new Vector3(-.1f,0,.14f),SX,.34f,.5f,teal,Surface.Runestone),hub);
                Brief(s.Light($"Hole {side}",new(-.1f,.2f*side,root-.95f),.42f,gum,Surface.Spark,.95f),bite,.5f);
                Brief(s.Streak($"Stab {side}",socket+SZ*.3f,socket-SZ*1.1f,.3f,light,.85f),bite-.06f,.2f,.5f).Lavish=true;
            }
            Brief(s.Light("Bite",new(-.1f,0,root-.9f),2,light,Surface.Starburst,.95f),bite-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.3f,main,Surface.Wave,.8f),bite,.4f,.25f);
            s.Lasts(bite+.6f);
        }
        return hit;
    }

    // ── Highland Wyvern · Wing Buffet · membrane wing ────────────────────────
    // One great wing unfolds upstage of the wyvern, spar by spar. It sweeps
    // once and a wall of grit crosses the enemy.
    float F38WingBuffet(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color skin=Rgb(.7f,.5f,.2f),spar=Rgb(.3f,.2f,.14f),violet=Rgb(.46f,.25f,.62f),grit=Rgb(.55f,.47f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),sweep=hit-born-.3f,land=hit-born;
        c.Beats(formed:born+.56f,act:hit-.3f,settle:hit+.1f,end:hit+.9f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+new Vector3(0,0,-2.4f)+dir*.2f,1.2f,new Vector3(0,0,-1));
        var aim=c.Centre-spot;aim.Y=0;
        float size=c.Who.Enemy?.9f:1,far=Math.Max(2.5f,aim.Length())/size;
        aim=aim.Length()>.3f?aim.Normalized():dir;
        var s=c.Stage(born,spot,Heading(aim),size);
        s.Floor("Wing shadow",new(0,0,.04f),3.6f,Rgb(.03f,.03f,.04f),Surface.Veil,.6f).Blend=Blend.Alpha;
        Brief(s.Floor("Updraft",new(0,0,.08f),4,main,Surface.Wave,.7f),0,.5f,.3f);
        // The whole wing turns about its shoulder for the sweep.
        var root=new Vector3(0,-.5f,.15f);
        var wing=s.Hub("Wing",root);
        wing.GrowFrom=.2f;wing.Duration=.24f;
        wing.Hinge=SY;wing.Turn.AddRange([(0,-10),(sweep-.14f,-28),(sweep+.06f,58),(sweep+.22f,40),(land+.3f,20)]);
        var wrist=root+new Vector3(0,.25f,1.15f);
        On(s.Limb("Arm",root,wrist,.3f,spar,Surface.Bark),wing);
        On(s.Ovoid("Shoulder",root,SZ,.5f,.5f,spar,Surface.Bark),wing);
        On(s.Ovoid("Wrist",wrist,SZ,.34f,.34f,spar,Surface.Bark),wing);
        float[] angle=[-52,-20,12,44],length=[2,2.45f,2.4f,1.9f];
        const float bundle=70;
        for(int i=0;i<4;i++){
            float a=Mathf.DegToRad(angle[i]),open=.3f+.09f*i;
            var along=new Vector3(0,MathF.Sin(a),MathF.Cos(a));
            // Each finger starts folded against the last and swings out to its own place.
            var finger=On(s.Hub($"Finger {i}",wrist),wing);
            finger.Hinge=SX;finger.Turn.AddRange([(0,angle[i]-bundle),(open,angle[i]-bundle),(open+.13f,6),(open+.2f,0)]);
            var tip=wrist+along*length[i];
            On(s.Limb($"Spar {i}",wrist,tip,.16f,spar,Surface.Bark,kind:Shape.Cone),finger);
            On(s.Limb($"Claw {i}",tip-along*.1f,tip+along*.1f+SX*.22f,.1f,Bone*.6f,Surface.Ivory,kind:Shape.Cone),finger).Lavish=i%2==1;
            if(i==0)continue;
            float middle=(angle[i-1]+angle[i])*.5f,span=Math.Min(length[i-1],length[i]);
            float wide=2*span*MathF.Sin(Mathf.DegToRad(angle[i]-angle[i-1])*.5f)*1.5f;
            var between=new Vector3(0,MathF.Sin(Mathf.DegToRad(middle)),MathF.Cos(Mathf.DegToRad(middle)));
            On(K9Card(s,$"Membrane {i}",wrist,wide,span*1.02f,skin,Surface.Leaf,new(0,middle,90)),finger);
            On(K9Card(s,$"Veins {i}",wrist+SX*.03f,wide*.9f,span*.95f,violet,Surface.Leaf,new(0,middle,90),.3f),finger).Lavish=true;
            On(s.Limb($"Vein {i}",wrist+SX*.04f,wrist+SX*.04f+between*span*.8f,.05f,violet,Surface.Plasma),finger);
        }
        // The grit it throws: clouds, streaks of wind and a few stones.
        float wideLine=Math.Max(1,c.Spread/3);
        for(int i=0;i<7;i++){
            float y=(i-3)*.55f*wideLine,z=.5f+.45f*(i%3);
            var cloud=s.Light($"Grit {i}",new(1.2f,y*.4f,z),1.8f+.3f*(i%2),grit,Surface.Smoke,.6f);
            cloud.Path.AddRange([new(1.2f,y*.4f,z),new(far+1.6f,y,z+.3f)]);
            Brief(cloud,sweep+.02f*i,.42f,.5f);cloud.Lavish=i%3==2;
        }
        for(int i=0;i<5;i++){
            float y=(i-2)*.6f*wideLine,z=.4f+.35f*i;
            var gust=s.Streak($"Gust {i}",new(.6f,y*.4f,z),new(2.6f,y*.5f,z),.5f,i%2==0?light:main,.8f);
            gust.Path.AddRange([new(1.6f,y*.4f,z),new(far+1,y,z)]);
            Brief(gust,sweep+.03f*i,.34f,.6f);gust.Lavish=i==4;
        }
        for(int i=0;i<6;i++){
            float y=(i-2.5f)*.5f*wideLine;
            var stone=s.Add($"Stone {i}",Shape.BevelBlock,default,.16f+.03f*(i%3),.14f,grit*.7f,Surface.Runestone,new(i*40,25,i*70));
            Arc(stone,new(1.4f,y*.4f,.3f),new(far+.6f,y,.15f),.7f+.2f*(i%3),8);
            Brief(stone,sweep+.03f+.02f*i,.36f);stone.SwingDegrees=360;stone.Lavish=i%2==1;
        }
        Brief(s.Light("Sweep",new(.8f,0,1.8f),3.4f,light,Surface.Starburst,.8f),sweep,.26f,.3f);
        s.Lasts(land+.9f);
        foreach(int m in c.Marks){
            var blown=c.Stage(hit,Places[m],Heading(aim));
            Brief(blown.Light("Buffet",new(0,0,1),2.1f,light,Surface.Starburst,.85f),-.02f,.24f,.3f);
            Brief(blown.Streak("Drag",new(-.5f,0,1),new(1.3f,0,1.1f),.5f,main,.8f),0,.36f,.5f);
            var dust=blown.Light("Dust",new(.3f,0,.5f),2.2f,grit,Surface.Smoke,.5f);
            Brief(dust,.02f,.7f,.5f);dust.Travel=new Vector3(.9f,0,.5f);dust.Lavish=true;
            Brief(blown.Floor("Ring",new(0,0,.08f),2.6f,main,Surface.Wave,.75f),0,.42f,.2f);
            blown.Lasts(.75f);
        }
        return hit-.32f;
    }

    // ── Highland Wyvern · Venom Tail · venom caltrops ────────────────────────
    // A flick of the tail scatters hooked purple spurs under the enemy as
    // caltrops, and a green pool spreads beneath each foe.
    float F38VenomTail(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color purple=Rgb(.6f,.24f,.74f),venom=Rgb(.36f,.8f,.2f),ochre=Rgb(.7f,.5f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),flick=.06f,land=hit-born-.1f,ooze=hit-born;
        c.Beats(formed:hit-.12f,act:hit-.1f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var whip=W(c.Source-dir*.6f)+SZ*1.1f;
        Brief(s.Streak("Flick",whip-W(dir)*.6f-SZ*.4f,whip+W(dir)*1.5f+SZ*.5f,.6f,ochre,.85f),flick-.04f,.24f,.5f);
        Brief(s.Streak("Flick edge",whip-W(dir)*.3f,whip+W(dir)*1.9f+SZ*.2f,.3f,light,.8f),flick-.02f,.2f,.5f).Lavish=true;
        Brief(s.Light("Tail tip",whip,1.4f,light,Surface.Spark,.8f),flick-.03f,.2f,.4f);
        Vector3[] legs=[SZ,new Vector3(1,0,-.45f).Normalized(),new Vector3(-.5f,.87f,-.45f).Normalized(),new Vector3(-.5f,-.87f,-.45f).Normalized()];
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            for(int k=0;k<2;k++){
                // Each foe gets a spur as wide as itself at either side of its feet, on the camera's side of it
                // (stage y runs upstage), standing on three prongs with the fourth up.
                float a=-(.6f+1.9f*k)+.15f*(n%3-1),leave=flick+.03f*n+.04f*k,flight=Math.Max(.12f,land-leave+.03f*k);
                var rest=feet+new Vector3(MathF.Cos(a),MathF.Sin(a),.38f);
                bool spare=k==1;
                var hub=s.Hub($"Caltrop {m}/{k}",whip);
                Arc(hub,whip,rest,1.5f+.3f*k,10);
                for(int j=0;j<=10;j++)hub.PathAt.Add(flight*j/10f);
                hub.StartAt=leave;hub.Duration=flight;hub.SwingDegrees=720;hub.Lavish=spare;
                for(int j=0;j<legs.Length;j++){
                    var prong=On(s.Limb($"Spur {m}/{k}/{j}",whip,whip+legs[j]*.85f,.3f,purple,Surface.Runestone,kind:Shape.Cone),hub);
                    prong.Segments=6;prong.Lavish=spare;
                }
                On(s.Ovoid($"Core {m}/{k}",whip,SZ,.44f,.44f,ochre,Surface.Plasma),hub).Lavish=spare;
            }
            var stain=s.Floor($"Pool shadow {m}",feet+SZ*.05f,2.6f,Rgb(.03f,.07f,.02f),Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=ooze-.05f;stain.FadeIn=.15f;
            var puddle=s.Floor($"Venom {m}",feet+SZ*.07f,2.3f,venom*.7f,Surface.Stud,.6f);
            puddle.StartAt=ooze-.02f;puddle.FadeIn=.15f;puddle.GrowFrom=.25f;puddle.Duration=.4f;
            var swirl=s.Floor($"Ooze {m}",feet+SZ*.08f,2.6f,venom,Surface.Accretion,.7f);
            swirl.StartAt=ooze;swirl.FadeIn=.2f;swirl.SpinDegreesPerSecond=-50;swirl.GrowFrom=.3f;swirl.Duration=.4f;swirl.Lavish=true;
            Brief(s.Floor($"Splash {m}",feet+SZ*.1f,3,light,Surface.Wave,.8f),ooze,.45f,.2f);
            Brief(s.Light($"Sting {m}",feet+SZ,2,venom,Surface.Starburst,.8f),ooze-.02f,.26f,.3f);
            for(int j=0;j<3;j++){
                var bubble=s.Light($"Bubble {m}/{j}",feet+new Vector3(.5f*MathF.Cos(j*2.1f+n),.5f*MathF.Sin(j*2.1f+n),.2f),.34f,venom,Surface.Spark,.9f);
                Brief(bubble,ooze+.1f+.14f*j,.5f);bubble.Travel=SZ*(.9f+.2f*j);bubble.Lavish=j>0;
            }
            n++;
        }
        s.Lasts(ooze+.95f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.5f,0,.4f,4);
        return born+flick;
    }

    // ── Highland Wyvern · Skybreaker · diving shock cone ─────────────────────
    // A ring of cloud forms high over the target and a hard-edged cone of
    // pressed air dives through it. Its point punches a crater and rings ride
    // outward across the floor.
    float F38Skybreaker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sky=Rgb(.56f,.74f,.92f),ochre=Rgb(.72f,.52f,.2f),crimson=Rgb(.72f,.12f,.14f),mist=Rgb(.5f,.55f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),strike=hit-born,dive=strike-.2f;
        foreach(int m in c.Marks){
            float high=c.Who.Enemy?3.7f:4.2f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var ringAt=new Vector3(-.9f,0,high);
            var floor=new Vector3(0,0,.15f);
            var d=(floor-ringAt).Normalized();
            var u=SY;
            var w=d.Cross(u).Normalized();
            s.Floor("Shadow",new(0,0,.04f),3,Rgb(.03f,.03f,.05f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The cloud ring: eight puffs on a pale hoop, blown outward as the cone goes through.
            var halo=s.Add("Cloud hoop",Shape.Torus,ringAt,2.5f,2.5f,sky,Surface.Plain,Aim(d),.4f);
            halo.Thickness=.12f;halo.Segments=28;halo.FadeIn=.2f;
            halo.EndAtDuration=true;halo.Duration=dive+.4f;halo.FadeOut=.2f;
            halo.Sizes.AddRange([(0,1),(dive+.05f,1),(dive+.35f,1.5f)]);
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8,wait=.03f*i;
                var outward=u*MathF.Cos(a)+w*MathF.Sin(a);
                var seat=ringAt+outward*1.25f;
                var puff=s.Light($"Cloud {i}",seat,1.5f+.2f*(i%3),mist,Surface.Smoke,.6f);
                puff.StartAt=wait;puff.FadeIn=.15f;puff.EndAtDuration=true;puff.Duration=dive+.42f-wait;puff.FadeOut=.2f;
                puff.Path.AddRange([seat,seat,seat+outward*.9f]);puff.PathAt.AddRange([0,dive+.05f-wait,dive+.32f-wait]);
                puff.Lavish=i%3==2;
            }
            // The cone, authored with its point in the floor.
            const float tall=1.9f;
            var cone=s.Hub("Shock cone",floor);
            cone.StartAt=dive-.12f;cone.Duration=.46f;cone.EndAtDuration=true;
            cone.Path.AddRange([ringAt-d*.4f,ringAt-d*.4f,floor]);cone.PathAt.AddRange([0,.12f,.32f]);
            cone.Sizes.AddRange([(0,.25f),(.14f,1)]);
            var shell=On(s.Add("Pressed air",Shape.Cone,floor-d*(tall*.5f),1.5f,tall,sky,Surface.Plasma,Aim(d),.32f),cone);
            shell.Segments=20;
            for(int k=0;k<3;k++){
                float f=.35f+.3f*k;
                var edge=On(s.Add($"Cone edge {k}",Shape.Torus,floor-d*(tall*f),1.5f*f,1.5f*f,k==1?light:sky,Surface.Plain,Aim(d),.7f),cone);
                edge.Thickness=.08f;edge.Segments=20;edge.Lavish=k==1;
            }
            On(s.Add("Diver",Shape.FacetedBlade,floor-d*.9f,.5f,1.3f,ochre,Surface.Runestone,Aim(d)),cone);
            for(int side=-1;side<=1;side+=2){
                var swept=(u*(.8f*side)-d*.5f).Normalized();
                On(s.Add($"Swept wing {side}",Shape.FacetedBlade,floor-d*1.05f+swept*.42f,.34f,.9f,crimson,Surface.Runestone,Aim(swept)),cone);
            }
            On(s.Light("Cone point",floor,1.4f,light,Surface.Spark,.9f),cone);
            Brief(s.Streak("Dive wake",ringAt-d*1.5f,floor,1.1f,sky,.8f),dive+.05f,.3f,.5f);
            // The crater and the rings that ride out from it.
            Color[] rings=[sky,ochre,crimson];
            for(int k=0;k<3;k++)
                Brief(s.Floor($"Pressure ring {k}",new(0,0,.12f+.02f*k),5+1.5f*k,rings[k],Surface.Wave,.9f),strike+.1f*k,.6f,.12f).Lavish=k==2;
            Brief(s.Light("Impact",new(0,0,.8f),5.5f,Colors.White.Lerp(sky,.3f),Surface.Starburst,1),strike-.02f,.34f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var dust=s.Light($"Dust {i}",new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.5f),2.3f,ochre.Lerp(mist,.6f),Surface.Smoke,.5f);
                Brief(dust,strike+.03f*i,1,.5f);dust.Travel=SZ*1.1f;dust.Lavish=i%2==1;
            }
            s.Lasts(strike+1.05f);
            var crater=c.Stage(hit,Places[m],Heading(c.Line),.62f);
            Fissures(crater,main,light);
            crater.Lasts(1.2f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*.8f,0,.5f,6);
            Scatter(fx,c.Pal,Up*.2f,0,.9f,44,true);
        }
        return hit;
    }

    // ── Highland Wyvern · Blood Sting · obsidian heart (Dark) ────────────────
    // A faceted obsidian heart rises upstage of the wyvern and beats. On each
    // beat a fel-green barb on a cord strikes a foe, wine light runs back along
    // the cords, and the full heart bursts over the wyvern.
    float F38BloodSting(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.1f,.08f,.15f),facet=Rgb(.2f,.15f,.28f),wine=Rgb(.6f,.08f,.2f),fel=Rgb(.45f,1,.25f);
        int count=c.Marks.Length;
        const float gap=.09f,size=1.15f;
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),last=hit-born,opening=last-gap*(count-1),burst=last+.5f;
        c.Beats(formed:born+.46f,act:hit-gap*(count-1)-.06f,settle:hit+.1f,end:hit+1.1f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+new Vector3(0,0,-2.5f)+dir*.5f,1.3f,new Vector3(0,0,-1));
        var s=c.Stage(born,spot,Heading(dir),size);
        Ground(s,Vector3.Zero,3,wine,fel,false,burst+.6f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.2f,.04f,.36f,burst+.2f,.3f);
        var middle=new Vector3(0,0,1.7f);
        var heart=On(s.Hub("Heart",middle),rise);
        heart.Sizes.Add((0,1));
        if(opening>.8f)heart.Sizes.AddRange([(.56f,1),(.62f,1.12f),(.72f,1)]);
        for(int k=0;k<count;k++){
            float t=opening+gap*k;
            heart.Sizes.AddRange([(t-.035f,1),(t,1.18f),(t+.045f,1)]);
        }
        heart.Sizes.AddRange([(burst-.16f,1),(burst,1.55f)]);
        // Every part of the heart goes at the burst.
        Piece H(Piece part,float start=0){
            On(part,heart);part.StartAt=start;part.EndAtDuration=true;part.Duration=burst-start;part.FadeOut=0;
            return part;
        }
        H(s.Add("Heart point",Shape.Cone,new(0,0,1.45f),1.5f,1.5f,obsidian,Surface.Runestone,new(180,0,0))).Segments=6;
        for(int side=-1;side<=1;side+=2)
            H(s.Ovoid($"Lobe {side}",new(0,.4f*side,2.25f),SZ,.95f,.8f,side<0?obsidian:facet,Surface.Runestone),.03f).Segments=6;
        for(int k=0;k<2;k++)
            H(s.Add($"Facet {k}",Shape.BevelBlock,new(.06f*(k*2-1),0,1.78f),1.05f,.66f,facet,Surface.Runestone,new(0,45,90*k)),.06f);
        H(s.Ovoid("Blood",middle+SZ*.1f,SZ,1.8f,2.1f,wine,Surface.Plasma,.4f),.1f).UvScroll=new(.1f,.24f);
        H(s.Limb("Cleft",new(.42f,0,2.3f),new(.42f,0,.82f),.06f,fel,Surface.Plain,.9f),.12f);
        for(int side=-1;side<=1;side+=2)
            H(s.Limb($"Seam {side}",new(.4f,.62f*side,2.1f),new(.3f,.05f*side,.8f),.05f,fel,Surface.Plain,.85f),.14f).Lavish=side>0;
        H(s.Light("Heart light",middle,3.2f,wine,Surface.Corona,.6f),.1f);
        // The burst: shards outward and a flare.
        Brief(s.Light("Burst",middle,6,wine,Surface.Starburst,1),burst-.03f,.4f,.3f);
        Brief(s.Light("Fel flash",middle,3.4f,fel,Surface.Starburst,.8f),burst,.3f,.3f).Lavish=true;
        for(int i=0;i<7;i++){
            float a=i*2.399963f,reach=1.3f+.3f*(i%3);
            var shard=s.Add($"Shard {i}",Shape.FacetedBlade,default,.24f,.6f+.12f*(i%3),i%2==0?obsidian:facet,Surface.Runestone,new(i*37,40,i*71));
            Arc(shard,middle,new(reach*MathF.Cos(a),reach*MathF.Sin(a),.2f),.9f+.2f*(i%3),8);
            Brief(shard,burst+.01f*i,.5f);shard.SwingDegrees=380;shard.Lavish=i>3;
        }
        s.Lasts(burst+.6f);

        // Cords, barbs and the light that runs home, in world axes.
        var air=c.Stage(born,Vector3.Zero);
        var core=W(spot)+SZ*(1.75f*size);
        var breast=W(c.Source)+SZ*Math.Min(1.3f,F36Body(c.Who.Id)*.6f);
        int n=0;
        foreach(int m in c.Marks){
            float t=opening+gap*n;
            var chest=W(Places[m])+SZ*Math.Min(1.2f,F36Body(m)*.6f);
            var way=(chest-core).Normalized();
            var hold=chest-way*.55f;
            var cord=air.Streak($"Cord {m}",core,chest,.14f,wine,.85f,Surface.Silk);
            cord.StartAt=t-.02f;cord.FadeIn=.04f;cord.EndAtDuration=true;cord.Duration=burst-t+.02f;cord.FadeOut=.1f;
            var barb=air.Limb($"Barb {m}",hold,chest,.2f,fel,Surface.Plasma,.9f,Shape.Cone);
            barb.Path.AddRange([core,hold,hold]);barb.PathAt.AddRange([0,.08f,.1f]);
            barb.StartAt=t-.08f;barb.EndAtDuration=true;barb.Duration=burst-t+.08f;barb.FadeOut=.1f;
            Brief(air.Light($"Sting {m}",chest,2.2f,fel,Surface.Starburst,.95f),t-.01f,.26f,.3f);
            Brief(air.Floor($"Pallor {m}",W(Places[m])+SZ*.1f,2.8f,wine,Surface.Wave,.8f),t,.45f,.2f);
            for(int j=0;j<2;j++){
                var mote=air.Light($"Blood {m}/{j}",chest,.8f-.2f*j,j==0?wine:wine.Lerp(Colors.White,.3f),Surface.Spark,1);
                mote.Path.AddRange([chest,core]);
                Brief(mote,last+.06f+.12f*j+.02f*n,.28f);mote.FadeOut=.05f;mote.Lavish=j==1;
            }
            n++;
        }
        // The burst rains onto the wyvern.
        for(int i=0;i<6;i++){
            var drop=air.Light($"Rain {i}",core,.7f,i%2==0?wine:fel,Surface.Spark,1);
            Arc(drop,core,breast+new Vector3(.3f*MathF.Cos(i*1.1f),.3f*MathF.Sin(i*1.1f),0),.7f+.2f*(i%3),10);
            Brief(drop,burst+.03f*i,.3f);drop.FadeOut=.05f;drop.Lavish=i>3;
        }
        Brief(air.Light("Fed",breast,3,wine,Surface.Starburst,.9f),burst+.3f,.4f,.4f);
        Brief(air.Floor("Fed ring",W(c.Source)+SZ*.1f,3.2f,fel,Surface.Wave,.8f),burst+.3f,.5f,.2f);
        air.Lasts(burst+.8f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.1f,0,.45f,5);
        Quake(c,born+.05f,.05f,.25f);
        return hit-gap*(count-1)-.1f;
    }
}
