using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Veil Dancer (66), the Plague Hound (67) and the Wandering
// Shade (68). The dancer's are props of a court dance that open, turn and
// tighten. The hound's come from a neglected dog yard. The shade's are old
// house things that act on their own. Each is written in its own three colours
// and the caster's element regrades them, except the moves one element owns.
public partial class Valley
{
    static Sculptor[] Moves22Table()=>[
        new("shelf:kind:66:0","lacquer fan",(v,c)=>v.F66PaintedGlance(c),.04f),
        new("kind:66:1:Web","spiral parasol",(v,c)=>v.F66Lullaby(c),.06f),
        new("kind:66:1:Strip","ribbon wand",(v,c)=>v.F66Unmask(c),.08f),
        new("kind:66:2:Snare","silk hoops",(v,c)=>v.F66RibbonTrap(c),.12f),
        new("kind:66:2:Prison","ballroom floor",(v,c)=>v.F66LastWaltz(c),.2f),
        new("kind:67:0","iron muzzle",(v,c)=>v.F67MangeBite(c),.06f,CastMode.Close),
        new("shelf:kind:67:1:Howl","kennel",(v,c)=>v.F67KennelCall(c),0),
        new("shelf:kind:67:1:Plague","slop trough",(v,c)=>v.F67RotBreath(c),.07f),
        new("kind:67:1:Rip","gold-rind fruit",(v,c)=>v.F67FesteringBite(c),.1f,CastMode.Close),
        new("kind:67:2:Ambush","bone hounds",(v,c)=>v.F67BoneHunt(c),.2f,CastMode.Close),
        new("shelf:kind:68:0","shadow hand",(v,c)=>v.F68ShadowSnap(c),.04f),
        new("kind:68:1:Web","chain curtain",(v,c)=>v.F68ChainLull(c),.06f),
        new("kind:68:1:Drain","wardrobe",(v,c)=>v.F68Haunt(c),.08f),
        new("kind:68:2:Prison","longcase clock",(v,c)=>v.F68LostHour(c),.2f),
        new("shelf:kind:68:2:DrainLife","sash window",(v,c)=>v.F68EssenceTheft(c),.14f)];

    // A world point in the axes of a stage placed at an origin with a yaw and a scale.
    static Vector3 F66Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var d=world-origin;
        float cos=MathF.Cos(yaw),sin=MathF.Sin(yaw);
        return new Vector3(d.X*cos-d.Z*sin,-d.X*sin-d.Z*cos,d.Y)/scale;
    }
    // Open floor beside the caster and inside the frame: upstage of a party caster, toward the middle for an enemy.
    Vector3 F66Beside(Casting c,float far,float reach)
    {
        var lean=c.Who.Enemy?c.Facing.Normalized():new Vector3(.25f,0,-1).Normalized();
        return K9Open(c.Source+lean*far,reach,lean);
    }
    float F66Tall(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.7f),1.1f,2.6f);

    // ── Veil Dancer · Painted Glance · lacquer fan ───────────────────────────
    // A lacquered fan snaps open rib by rib before the target and shows one
    // painted eye. It holds, then claps shut on a puff of powder.
    float F66PaintedGlance(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color violet=Rgb(.46f,.24f,.72f),lacquer=Rgb(.74f,.1f,.12f),jade=Rgb(.2f,.7f,.48f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.58f),clap=hit-born;
        c.Beats(formed:born+.26f,act:hit-.07f,settle:hit+.06f,end:hit+.55f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m]-dir*1.15f,Heading(dir));
            var shade=s.Floor("Shade",new(0,0,.05f),1.7f,Rgb(.03f,.02f,.05f),Surface.Veil,.55f);
            shade.Blend=Blend.Alpha;
            Brief(s.Floor("Step",new(0,0,.08f),1.9f,main,Surface.Wave,.7f),0,.4f,.3f);
            var pivot=new Vector3(0,0,.62f);
            var fan=s.Hub("Fan",pivot);
            fan.GrowFrom=.2f;fan.Duration=.1f;
            On(s.Limb("Handle",new(0,0,.14f),pivot,.09f,lacquer,Surface.Plasma),fan);
            On(s.Ovoid("Rivet",pivot,SX,.17f,.22f,jade,Surface.Plasma),fan);
            On(s.Ovoid("Bead",new(0,0,.1f),SZ,.15f,.2f,jade,Surface.Plasma),fan);
            // Five sticks on one rivet. Each swings out a little after the one before and all fold together.
            for(int i=0;i<5;i++){
                float spread=(i-2)*27;
                var rib=On(s.Hub($"Rib {i}",pivot),fan);
                rib.Hinge=SX;
                rib.Turn.AddRange([(0,0),(.04f+.03f*i,0),(.12f+.03f*i,spread),(clap-.06f,spread),(clap,0)]);
                On(s.Limb($"Stick {i}",pivot,pivot+SZ*1.28f,.07f,lacquer,Surface.Plasma),rib);
                var leaf=On(K9Card(s,$"Leaf {i}",pivot+SZ*.34f,.5f,.92f,violet,Surface.Folio,new(0,0,90)),rib);
                leaf.FadeIn=.08f;
            }
            var centre=pivot+SZ*.86f-SX*.07f;
            Brief(s.Light("Eye",centre,1,jade,Surface.Iris,.95f),.27f,clap-.3f);
            Brief(s.Light("Pupil",centre,.34f,light,Surface.Spark,.9f),.3f,clap-.33f).Lavish=true;
            var chest=new Vector3(1.15f,0,F66Tall(m)*.62f);
            Brief(s.Streak("Gaze",centre,chest,.3f,jade,.8f),clap-.13f,.2f,.5f);
            Brief(s.Light("Glance",chest,1.9f,light,Surface.Starburst,.9f),clap-.02f,.26f,.3f);
            Brief(s.Floor("Mark",new(1.15f,0,.09f),2.2f,main,Surface.Wave,.75f),clap,.4f,.2f);
            for(int i=0;i<2;i++){
                var puff=s.Light($"Powder {i}",pivot+new Vector3(0,.2f*(i*2-1),.7f),1.2f,Rgb(.74f,.68f,.8f),Surface.Smoke,.5f);
                Brief(puff,clap,.42f,.5f);puff.Travel=SZ*.5f;puff.Lavish=i==1;
            }
            s.Lasts(clap+.45f);
        }
        return born+.1f;
    }

    // ── Veil Dancer · Lullaby · spiral parasol ───────────────────────────────
    // A silk parasol comes down closed over the enemy, opens on its sliding
    // runner and turns slowly. As it lowers, a tassel settles over each foe.
    float F66Lullaby(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color plum=Rgb(.45f,.16f,.38f),peach=Rgb(.95f,.62f,.45f),sea=Rgb(.16f,.62f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),drop=hit-born;
        c.Beats(formed:born+.44f,act:hit-.26f,settle:hit+.1f,end:hit+.9f);
        float reach=Math.Clamp(c.Spread*.8f,1.7f,2.7f),top=c.Who.Enemy?3.3f:3.7f;
        var s=c.Stage(born,c.Centre);
        var shade=s.Floor("Shade",new(0,0,.05f),reach*2.3f,Rgb(.03f,.02f,.05f),Surface.Veil,.5f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        var whirl=s.Floor("Lull",new(0,0,.08f),reach*2.4f,main,Surface.Accretion,.5f);
        whirl.FadeIn=.4f;whirl.SpinDegreesPerSecond=-50;
        var apex=new Vector3(0,0,top);
        var hub=s.Hub("Parasol",apex);
        hub.Path.AddRange([apex+SZ*2.6f,apex,apex,apex-SZ*.55f,apex-SZ*.55f,apex+SZ*3]);
        hub.PathAt.AddRange([0,.22f,drop-.26f,drop,drop+.5f,drop+.85f]);
        hub.Hinge=SZ;hub.Turn.AddRange([(0,0),(.25f,0),(drop,150),(drop+.6f,190)]);
        On(s.Limb("Shaft",apex-SZ*1.9f,apex,.08f,peach*.7f,Surface.Bark),hub);
        var crook=On(s.Add("Crook",Shape.Torus,apex-SZ*2,.26f,.26f,sea,Surface.Plasma,new(90,0,0)),hub);
        crook.Thickness=.28f;crook.Segments=12;
        // The runner slides up the shaft as the canopy spreads.
        var runner=On(s.Add("Runner",Shape.Torus,apex-SZ*1.5f,.24f,.24f,sea,Surface.Plasma),hub);
        runner.Thickness=.4f;runner.Segments=12;
        runner.Path.AddRange([apex-SZ*1.5f,apex-SZ*1.5f,apex-SZ*.78f]);runner.PathAt.AddRange([0,.22f,.44f]);
        On(s.Limb("Ferrule",apex,apex+SZ*.36f,.12f,peach,Surface.Plasma,kind:Shape.Cone),hub);
        var canopy=On(s.Hub("Canopy",apex),hub);
        canopy.Sizes.AddRange([(0,.14f),(.22f,.14f),(.44f,1)]);
        Piece Spread(Piece p)=>On(p,canopy);
        var silk=Spread(s.Add("Silk",Shape.Cone,apex-SZ*.4f,reach*2,.8f,plum,Surface.Plasma));
        silk.Segments=16;
        Spread(s.Floor("Spiral",apex-SZ*.44f,reach*2.02f,peach,Surface.Accretion,.85f));
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var rim=apex+new Vector3(reach*MathF.Cos(a),reach*MathF.Sin(a),-.78f);
            Spread(s.Limb($"Rib {i}",apex+SZ*.02f,rim+SZ*.03f,.06f,sea,Surface.Plasma));
            Spread(s.Ovoid($"Tip {i}",rim,SZ,.14f,.14f,peach,Surface.Plasma)).Lavish=i%2==1;
            if(i%2==1)continue;
            Spread(s.Limb($"Tassel {i}",rim,rim-SZ*.42f,.05f,sea,Surface.Plasma));
            Spread(s.Ovoid($"Bob {i}",rim-SZ*.48f,SZ,.13f,.2f,peach,Surface.Plasma));
        }
        foreach(int m in c.Marks){
            var at=W(Places[m]-c.Centre);
            var head=at+SZ*(F66Tall(m)+.25f);
            var eave=new Vector3(at.X*.8f,at.Y*.8f,top-1.5f);
            Brief(s.Streak($"Cord {m}",eave,head,.1f,peach,.7f),drop-.2f,.6f);
            var bead=s.Ovoid($"Settled tassel {m}",eave,SZ,.2f,.3f,sea,Surface.Plasma);
            Brief(bead,drop-.26f,.8f);bead.FadeOut=.1f;
            bead.Path.AddRange([eave,head]);bead.PathAt.AddRange([0,.26f]);
            Brief(s.Floor($"Hush {m}",at+SZ*.1f,2.6f,light,Surface.Wave,.7f),drop,.5f,.3f);
            Brief(s.Light($"Drowse {m}",head,1.6f,light,Surface.Corona,.6f),drop-.02f,.5f,.5f);
        }
        s.Lasts(drop+.9f);
        return born+.3f;
    }

    // ── Veil Dancer · Unmask · ribbon wand ───────────────────────────────────
    // A dancer's wand whips its ribbon once around the target and snatches. A
    // porcelain face plate comes away on the ribbon's end and breaks in two.
    float F66Unmask(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color porcelain=Rgb(.6f,.59f,.56f),crimson=Rgb(.8f,.08f,.16f),teal=Rgb(.1f,.55f,.58f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),snatch=hit-born;
        c.Beats(formed:born+.3f,act:hit-.24f,settle:hit+.08f,end:hit+.85f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float brow=F66Tall(m)*.84f;
            var s=c.Stage(born,Places[m],Heading(dir));
            // The wand stands between the lines, as tall as the target, where nothing covers it.
            var grip=new Vector3(-1.7f,.55f,1.05f);
            Brief(s.Floor("Poise",new(-1.7f,.55f,.08f),1.6f,main,Surface.Wave,.7f),0,.4f,.3f);
            // The wand flicks forward to throw the ribbon and yanks back to take the mask.
            var wand=s.Hub("Wand",grip);
            wand.GrowFrom=.2f;wand.Duration=.12f;
            wand.Hinge=SY;
            wand.Turn.AddRange([(0,-25),(snatch-.3f,-25),(snatch-.2f,42),(snatch-.04f,42),(snatch+.04f,-50),(snatch+.4f,-30)]);
            On(s.Limb("Rod",grip-SZ*.5f,grip+SZ*1.3f,.16f,porcelain,Surface.Ivory),wand);
            On(s.Ovoid("Grip",grip-SZ*.25f,SZ,.3f,.62f,teal,Surface.Plasma),wand);
            On(s.Ovoid("Finial",grip+SZ*1.36f,SZ,.34f,.34f,crimson,Surface.Plasma),wand);
            // The ribbon trails from the wand's head until it is thrown, and again once the mask is taken.
            var head=grip+SZ*1.3f;
            Vector3[] trail=[head,head+new Vector3(-.5f,.12f,-.3f),head+new Vector3(-.85f,-.12f,-.8f),head+new Vector3(-1.3f,.1f,-1.05f)];
            for(int k=0;k<3;k++){
                var held=On(s.Limb($"Trailing ribbon {k}",trail[k],trail[k+1],.17f,crimson,Surface.Plasma),wand);
                Brief(held,0,snatch-.2f);held.FadeOut=.04f;
                On(s.Limb($"Slack ribbon {k}",trail[k],trail[k+1],.17f,crimson,Surface.Plasma),wand).StartAt=snatch+.12f;
            }
            var tip=grip+new Vector3(.87f,0,.97f);
            const int loops=12;
            Vector3 Wind(int k){
                float a=MathF.PI+k*MathF.Tau*1.25f/loops;
                return new(.85f*MathF.Cos(a),.85f*MathF.Sin(a),brow+.25f-.8f*k/loops);
            }
            Brief(s.Streak("Lash",tip,Wind(0),.34f,crimson,.9f),snatch-.2f,.24f,.6f);
            for(int k=0;k<loops;k++){
                float start=snatch-.19f+.013f*k;
                var band=s.Limb($"Ribbon {k}",Wind(k),Wind(k+1),.2f,crimson,Surface.Plasma);
                Brief(band,start,snatch+.07f+.006f*k-start);band.FadeOut=.03f;band.Lavish=k%3==2;
            }
            var mask=new Vector3(-.5f,0,brow);
            var landing=new Vector3(-1.4f,-.75f,.14f);
            var carry=s.Hub("Face plate",mask);
            Arc(carry,mask,landing,.9f,8);
            carry.StartAt=snatch;carry.Duration=.3f;carry.SwingDegrees=220;
            Piece Worn(Piece p){On(p,carry);p.EndAtDuration=true;p.Duration=.31f;p.FadeOut=0;return p;}
            Worn(s.Ovoid("Plate",mask,SX,.95f,.2f,porcelain,Surface.Ivory));
            for(int side=-1;side<=1;side+=2)
                Worn(s.Ovoid($"Eye {side}",mask+new Vector3(-.1f,side*.2f,.12f),SX,.22f,.1f,teal,Surface.Plasma));
            Worn(s.Ovoid("Lips",mask+new Vector3(-.1f,0,-.2f),SX,.24f,.1f,crimson,Surface.Plasma));
            var glint=s.Light("Ribbon end",mask,1.1f,crimson,Surface.Spark,.9f);
            glint.Path.AddRange(carry.Path);Brief(glint,snatch,.3f);
            Brief(s.Streak("Recoil",landing+SZ*.3f,tip,.3f,crimson,.7f),snatch+.04f,.3f,.6f);
            Brief(s.Light("Bared",mask,2,light,Surface.Starburst,.9f),snatch-.02f,.26f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),snatch,.4f,.2f);
            var crack=s.Floor("Where it broke",new(landing.X,landing.Y,.05f),1.9f,Rgb(.03f,.03f,.04f),Surface.Veil,.6f);
            crack.Blend=Blend.Alpha;crack.StartAt=snatch+.3f;
            for(int side=-1;side<=1;side+=2){
                var half=s.Ovoid($"Half {side}",landing,SZ,.62f,.16f,porcelain,Surface.Ivory);
                Arc(half,landing+SZ*.05f,landing+new Vector3(.12f*side,.6f*side,-.05f),.3f,6);
                for(int k=0;k<=6;k++)half.PathAt.Add(.2f*k/6);
                Brief(half,snatch+.3f,.52f);half.FadeOut=.1f;half.SwingDegrees=side*140;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.22f,.16f,porcelain,Surface.Ivory,new(i*50,20,i*70));
                Arc(chip,landing+SZ*.1f,landing+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),-.05f),.4f,6);
                Brief(chip,snatch+.3f,.34f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            Brief(s.Light("Break",landing+SZ*.2f,1.6f,light,Surface.Starburst,.8f),snatch+.29f,.2f,.3f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*brow,0,.35f,4);
            s.Lasts(snatch+.85f);
        }
        return hit-.25f;
    }

    // ── Veil Dancer · Ribbon Trap · silk hoops ───────────────────────────────
    // Hoops wound in red silk spin up from the caster's hands and hang turning.
    // They sail over the enemy, drop one over each foe and tighten at the knees,
    // and a streamer from each runs back to the caster.
    float F66RibbonTrap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color scarlet=Rgb(.86f,.1f,.1f),gilt=Rgb(.9f,.68f,.2f),deep=Rgb(.1f,.2f,.72f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),land=hit-born;
        c.Beats(formed:born+.5f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var ahead=W(K9Dir(c));
        var across=new Vector3(-ahead.Y,ahead.X,0);
        var s=c.Stage(born,Vector3.Zero);
        var hands=W(c.Source)+SZ*1.3f;
        Brief(s.Floor("Spin floor",W(c.Source)+SZ*.07f,2.8f,main,Surface.Wave,.6f),0,.5f,.3f);
        Brief(s.Light("Toss",hands,1.8f,light,Surface.Starburst,.7f),0,.3f,.3f);
        int n=c.Marks.Length;
        for(int i=0;i<n;i++){
            int m=c.Marks[i];
            var foot=W(Places[m]);
            // The hoop clears the head by little, so its rim stays under the top of the view.
            // It comes in at chest height, in front of the name plate's shadow on the view, and drops to the knees.
            Vector3 knee=foot+SZ*.55f,over=foot+SZ*Math.Min(F66Tall(m)*.8f,1.45f);
            var hover=hands+SZ*((c.Who.Enemy?.3f:1.1f)+.3f*(i%2))+across*((i-(n-1)/2f)*1.2f)+ahead*.9f;
            float t0=.04f*i;
            // Out of the hands, a held spin above the caster, over the foe and down to its knees.
            var hub=s.Hub($"Hoop {m}",hands);
            hub.Path.AddRange([hands,hover,hover,over,knee,knee]);
            hub.PathAt.AddRange([t0,.3f+t0,land-.4f,land-.1f,land,land+.01f]);
            hub.Hinge=across;
            hub.Turn.AddRange([(0,0),(land-.4f,720),(land-.1f,1080),(land,1080)]);
            hub.Sizes.AddRange([(0,.3f),(.25f+t0,1),(land,1),(land+.08f,.62f),(land+.8f,.62f)]);
            // A thick roll of silk as wide as a unit is tall, so the hoop reads from across the field.
            var ring=On(s.Add($"Silk {m}",Shape.Torus,hands,1.8f,1.8f,scarlet,Surface.Plasma),hub);
            ring.Thickness=.2f;ring.Segments=24;
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+.6f;
                On(s.Ovoid($"Band {m}/{k}",hands+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),0),SZ,.48f,.48f,gilt,Surface.Bronze),hub).Lavish=k%2==1;
            }
            On(s.Ovoid($"Knot {m}",hands+new Vector3(-.9f,0,0),SZ,.52f,.52f,deep,Surface.Plasma),hub);
            On(s.Limb($"Tail {m}",hands+new Vector3(-.9f,0,0),hands+new Vector3(-1.6f,.15f,-.4f),.17f,deep,Surface.Plasma),hub);
            var stain=s.Floor($"Hold {m}",foot+SZ*.05f,2.2f,Rgb(.03f,.02f,.05f),Surface.Veil,.55f);
            stain.Blend=Blend.Alpha;stain.StartAt=land-.1f;
            Brief(s.Floor($"Cinch {m}",foot+SZ*.1f,2.8f,main,Surface.Wave,.8f),land,.45f,.2f);
            Brief(s.Light($"Snag {m}",knee,2,light,Surface.Starburst,.9f),land-.02f,.26f,.3f);
            Brief(s.Streak($"Streamer {m}",knee,hands,.3f,deep,.85f),land+.02f,.7f,.4f);
            Brief(s.Streak($"Gold thread {m}",knee,hands,.12f,gilt,.8f),land+.04f,.6f,.4f).Lavish=true;
            var mote=s.Light($"Stolen step {m}",knee,.8f,gilt,Surface.Spark,1);
            mote.Path.AddRange([knee,hands]);Brief(mote,land+.1f,.4f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.4f,4);
        Quake(c,hit,.05f,.2f);
        s.Lasts(land+.95f);
        return born+.28f;
    }

    // ── Veil Dancer · Last Waltz · ballroom floor ────────────────────────────
    // Light only. A round floor of white marble inlaid with a gold compass
    // spreads under the enemy and a gold anklet rises round each foe's leg. The
    // floor turns a quarter and wrenches them, and the anklets lock.
    float F66LastWaltz(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.58f,.57f,.54f),gold=Rgb(.86f,.64f,.2f),sky=Rgb(.5f,.68f,.88f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),turn=hit-born;
        c.Beats(formed:born+.55f,act:hit-.18f,settle:hit+.12f,end:hit+1);
        float wide=Math.Clamp(2*c.Spread+.8f,4.6f,7.6f);
        var s=c.Stage(born,c.Centre);
        var floor=s.Hub("Floor",default);
        floor.Hinge=SZ;floor.Turn.AddRange([(0,-20),(turn-.16f,-20),(turn+.02f,70),(turn+.95f,70)]);
        floor.Sizes.AddRange([(0,.06f),(.42f,1),(turn+.62f,1),(turn+.95f,.05f)]);
        Piece Laid(Piece p)=>On(p,floor);
        var slab=Laid(s.Add("Marble",Shape.Cylinder,new(0,0,.03f),wide,.07f,marble,Surface.Masonry));
        slab.Segments=40;
        var rim=Laid(s.Add("Gold rim",Shape.Torus,new(0,0,.07f),wide,wide,gold,Surface.Bronze));
        rim.Thickness=.05f;rim.Segments=40;
        var inner=Laid(s.Add("Sky ring",Shape.Torus,new(0,0,.07f),wide*.5f,wide*.5f,sky,Surface.Plasma));
        inner.Thickness=.05f;inner.Segments=32;
        var rose=Laid(s.Floor("Compass",new(0,0,.085f),wide*.9f,gold,Surface.Sundial,.9f));
        rose.Blend=Blend.Alpha;
        // Eight inlaid points lie flat: gold on the cardinals, pale sky between.
        for(int i=0;i<8;i++){
            bool cardinal=i%2==0;
            float deg=i*45,a=Mathf.DegToRad(deg),len=wide*(cardinal?.34f:.2f);
            var point=Laid(s.Add($"Point {i}",Shape.FacetedBlade,new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(len*.5f+.3f)+SZ*.1f,
                cardinal?.36f:.26f,len,cardinal?gold:sky,cardinal?Surface.Bronze:Surface.Plasma,new(-90,0,deg-90)));
            point.StartAt=.2f+.03f*i;point.Lavish=!cardinal&&i%4==3;
        }
        Laid(s.Ovoid("Boss",new(0,0,.1f),SZ,.7f,.14f,gold,Surface.Bronze));
        int n=c.Marks.Length;
        for(int i=0;i<n;i++){
            int m=c.Marks[i];
            var at=W(Places[m]-c.Centre);
            float t0=turn-.52f+.05f*i;
            var ring=s.Add($"Anklet {m}",Shape.Torus,at+SZ*.42f,.8f,.8f,gold,Surface.Bronze);
            ring.Thickness=.16f;ring.Segments=20;ring.StartAt=t0;
            ring.Path.AddRange([at-SZ*.3f,at+SZ*.42f]);ring.PathAt.AddRange([0,.14f]);
            ring.Hinge=SZ;ring.Turn.AddRange([(0,0),(turn-t0-.16f,0),(turn-t0+.02f,90)]);
            ring.Sizes.AddRange([(0,1),(turn-t0,1),(turn-t0+.06f,.72f)]);
            Late(s.Ovoid($"Clasp {m}",at+new Vector3(.3f,0,.42f),SZ,.16f,.2f,sky,Surface.Plasma),turn+.05f);
            Brief(s.Floor($"Set {m}",at+SZ*.12f,2.6f,light,Surface.Wave,.8f),turn,.45f,.2f);
            Brief(s.Light($"Locked {m}",at+SZ*.5f,2,light,Surface.Starburst,.9f),turn+.03f,.26f,.3f);
        }
        Brief(s.Floor("Wrench",new(0,0,.13f),wide*1.25f,light,Surface.Wave,.85f),turn,.5f,.15f);
        Brief(s.Light("Sheen",new(0,0,.7f),wide*.8f,light,Surface.Corona,.35f),turn-.05f,.6f,.6f).Lavish=true;
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.45f,5);
        Quake(c,hit,.12f,.3f);
        s.Lasts(turn+1);
        return born+.3f;
    }

    // ── Plague Hound · Mange Bite · iron muzzle ──────────────────────────────
    // A rusted wire muzzle twice the hound's size springs open on its hinge
    // around the target, bites shut on the blow and falls away in flakes.
    float F67MangeBite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.7f,.34f,.1f),bile=Rgb(.58f,.8f,.16f),bruise=Rgb(.36f,.2f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),bite=hit-born;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float mid=F66Tall(m)*.55f;
            var s=c.Stage(born,Places[m],Heading(dir));
            var stain=s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.03f,.04f,.02f),Surface.Veil,.6f);
            stain.Blend=Blend.Alpha;
            // Two half cages on one upright pin at the target's left. The front half swings out toward the hound.
            var pin=new Vector3(0,.62f,mid);
            for(int half=-1;half<=1;half+=2){
                var jaw=s.Hub($"Jaw {half}",pin);
                float gape=half*62;
                jaw.Hinge=SZ;
                jaw.Turn.AddRange([(0,gape),(bite-.07f,gape),(bite,0),(bite+.03f,half*5),(bite+.08f,0)]);
                jaw.GrowFrom=.25f;jaw.Duration=.1f;
                jaw.Path.AddRange([pin,pin,pin-SZ*(mid+.25f)]);jaw.PathAt.AddRange([0,bite+.14f,bite+.36f]);
                for(int level=0;level<2;level++){
                    float z=mid+(level==0?-.24f:.22f);
                    var arc=new Vector3[4];
                    for(int k=0;k<4;k++){
                        float a=Mathf.DegToRad(90-half*60*k);
                        arc[k]=new(.62f*MathF.Cos(a),.62f*MathF.Sin(a),z);
                    }
                    for(int j=0;j<3;j++)
                        On(s.Limb($"Wire {half}/{level}/{j}",arc[j],arc[j+1],.09f,rust,Surface.Bronze),jaw).Lavish=level==0;
                    if(level==1)On(s.Ovoid($"Rivet {half}",arc[2],SZ,.17f,.17f,bruise,Surface.Plasma),jaw);
                }
                On(s.Limb($"Strap {half}",new(half*.62f,0,mid-.3f),new(half*.62f,0,mid+.3f),.1f,bruise,Surface.Plasma),jaw);
            }
            Brief(s.Light("Bite",new(0,0,mid),2.1f,light,Surface.Starburst,.95f),bite-.02f,.22f,.3f);
            for(int side=-1;side<=1;side+=2)
                Brief(s.Streak($"Fang {side}",new(-.55f,side*.2f,mid+.5f),new(-.1f,side*.12f,mid-.25f),.3f,bile,.9f),bite-.03f,.22f,.5f);
            Brief(s.Floor("Snap",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),bite,.35f,.25f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var flake=s.Add($"Flake {i}",Shape.BevelBlock,default,.1f,.07f,rust,Surface.Bronze,new(i*40,25,i*70));
                Arc(flake,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),mid),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.06f),.3f,6);
                Brief(flake,bite+.1f+.01f*i,.32f);flake.SwingDegrees=300;flake.Lavish=i>1;
            }
            s.Lasts(bite+.42f);
        }
        return hit;
    }

    // ── Plague Hound · Kennel Call · kennel ──────────────────────────────────
    // A leaning timber kennel rises beside the caster and its chain snaps taut.
    // Green eye glints light in the dark door and one jumps to each ally.
    float F67KennelCall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.36f,.31f,.26f),bile=Rgb(.58f,.82f,.16f),rust=Rgb(.72f,.36f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),call=hit-born;
        c.Beats(formed:born+.42f,act:hit-.24f,settle:hit+.1f,end:hit+.9f);
        var seat=F66Beside(c,2.2f,1.3f);
        var toward=c.Centre-seat;toward.Y=0;
        toward=toward.Length()>.4f?toward.Normalized():c.Facing.Normalized();
        float yaw=Heading(toward);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.8f,main,light,false,call+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,1.9f,.04f,.3f,call+.55f,.3f);
        var lean=On(s.Hub("Lean",Vector3.Zero),rise);
        lean.Facing=Facing.Custom;lean.Euler=new(7,0,0);
        Piece R(Piece p)=>On(p,lean);
        R(s.Add("Walls",Shape.BevelBlock,new(0,0,.56f),1.5f,1.05f,timber,Surface.Plank));
        R(K9Card(s,"Roof left",new(0,.62f,1.02f),1.8f,.94f,timber*.8f,Surface.Plank,new(48,0,0)));
        R(K9Card(s,"Roof right",new(0,-.62f,1.02f),1.8f,.94f,timber*.7f,Surface.Plank,new(-48,0,0)));
        R(s.Limb("Ridge",new(-.94f,0,1.66f),new(.94f,0,1.66f),.14f,rust,Surface.Bronze));
        R(s.Add("Door",Shape.Disc,new(.765f,0,.5f),.78f,.86f,Rgb(.02f,.025f,.02f),Surface.Stud,new(0,0,90)));
        R(s.Ovoid("Plate",new(.77f,0,1.04f),SX,.3f,.05f,rust,Surface.Bronze));
        // A stake in the floor and six links to a staple on the wall. The slack comes out on the call.
        var stake=new Vector3(1.35f,.78f,0);
        On(s.Limb("Stake",stake-SZ*.2f,stake+SZ*.45f,.12f,timber*.7f,Surface.Bark),rise);
        Vector3 post=stake+SZ*.4f,staple=new(.5f,.58f,.5f);
        for(int k=0;k<6;k++){
            float t=(k+.5f)/6;
            var taut=post.Lerp(staple,t);
            var slack=taut-SZ*(.26f*MathF.Sin(t*MathF.PI));
            var link=On(s.Add($"Link {k}",Shape.Torus,slack,.2f,.2f,rust,Surface.Bronze,k%2==0?new Vector3(90,0,60):new Vector3(0,35,0)),rise);
            link.Thickness=.3f;link.Segments=10;link.StartAt=.02f*k;
            link.Path.AddRange([slack,slack,taut]);link.PathAt.AddRange([0,call-.26f-.02f*k,call-.2f-.02f*k]);
        }
        Brief(s.Floor("Call",new(.8f,0,.1f),4,light,Surface.Wave,.6f),call-.24f,.5f,.2f);
        Brief(s.Light("Clink",staple,1,light,Surface.Starburst,.8f),call-.22f,.18f,.3f);
        int n=c.Marks.Length;
        for(int i=0;i<n;i++){
            int m=c.Marks[i];
            var feet=F66Local(seat,yaw,Places[m]);
            var ally=feet+SZ*(F66Tall(m)*.6f);
            var eye=new Vector3(.8f,(i-(n-1)/2f)*.13f,.48f+.09f*(i%2));
            float lit=.34f+.04f*i,jump=call-.24f+.03f*i;
            Brief(s.Light($"Eye {m}",eye,.36f,bile,Surface.Spark,1),lit,jump-lit).FadeOut=.03f;
            var glint=s.Light($"Leap {m}",eye,.6f,bile,Surface.Spark,1);
            Arc(glint,eye,ally,.9f,10);Brief(glint,jump,call-jump);glint.FadeOut=.03f;
            Brief(s.Streak($"Trail {m}",eye,ally,.14f,bile,.6f),jump,call-jump+.1f,.6f).Lavish=true;
            Brief(s.Light($"Keen {m}",ally,1.7f,light,Surface.Starburst,.85f),call-.02f,.3f,.3f);
            Brief(s.Floor($"Pack ring {m}",feet+SZ*.09f,2.4f,main,Surface.Wave,.7f),call,.45f,.3f);
            Brief(s.Light($"Glint {m}",ally+SZ*.9f,.55f,bile,Surface.Spark,.9f),call,.6f);
        }
        s.Lasts(call+1.1f);
        return born+.35f;
    }

    // ── Plague Hound · Rot Breath · slop trough ──────────────────────────────
    // A rotten timber trough stands up on its legs before the caster and tips
    // over. A low green fog spills out and rolls under every foe.
    float F67RotBreath(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bile=Rgb(.56f,.8f,.16f),wet=Rgb(.3f,.2f,.12f),bruise=Rgb(.38f,.2f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),spill=hit-born;
        c.Beats(formed:born+.4f,act:hit-.32f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2.1f,1.1f,dir);
        float yaw=Heading(dir);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.6f,main,light,false,spill+1.05f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,1.3f,.04f,.28f,spill+.55f,.3f);
        // The whole trough turns about its front lower edge.
        var tip=On(s.Hub("Tip",new(.32f,0,.46f)),rise);
        tip.Hinge=SY;tip.Turn.AddRange([(0,0),(spill-.32f,0),(spill-.14f,84),(spill+.5f,84)]);
        Piece T(Piece p)=>On(p,tip);
        T(s.Add("Trough",Shape.BevelBlock,new(0,0,.72f),1.9f,.52f,wet,Surface.Plank,new(0,0,90)));
        T(s.Ovoid("Slop",new(0,0,.97f),SY,.42f,1.7f,bile,Surface.Plasma));
        for(int side=-1;side<=1;side+=2){
            var band=T(s.Add($"Band {side}",Shape.Torus,new(0,side*.6f,.72f),.82f,.82f,bruise,Surface.Bronze,Aim(SY)));
            band.Thickness=.1f;band.Segments=12;
            for(int end=-1;end<=1;end+=2)
                T(s.Limb($"Leg {side}/{end}",new(end*.2f,side*.78f,.5f),new(end*.28f,side*.84f,0),.11f,wet*.8f,Surface.Plank)).Lavish=end<0&&side<0;
        }
        var spout=new Vector3(.75f,0,.5f);
        Brief(s.Streak("Pour",spout,new(1.7f,0,.1f),.7f,bile,.85f),spill-.16f,.4f,.4f);
        var middle=F66Local(seat,yaw,c.Centre);
        for(int k=0;k<4;k++){
            float start=spill-.14f+.03f*k;
            var puff=s.Light($"Fume {k}",spout,2+.3f*k,bile*.8f,Surface.Smoke,.5f);
            var goal=middle+new Vector3(-.4f,(k-1.5f)*.9f,.4f);
            puff.Path.AddRange([spout+SZ*.1f,goal]);puff.PathAt.AddRange([0,spill-start]);
            Brief(puff,start,spill-start+.4f,.4f);puff.Lavish=k%2==1;
        }
        var bank=s.Floor("Fog bank",middle+SZ*.07f,2*c.Spread+2,bile*.7f,Surface.Smoke,.5f);
        Brief(bank,spill-.06f,1,.4f);
        foreach(int m in c.Marks){
            var at=F66Local(seat,yaw,Places[m]);
            var stain=s.Floor($"Sick ground {m}",at+SZ*.05f,2.4f,bruise*.35f,Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=spill-.02f;
            Brief(s.Floor($"Rot {m}",at+SZ*.09f,2.8f,bile,Surface.Smoke,.6f),spill,.95f,.5f);
            Brief(s.Light($"Sicken {m}",at+SZ*(F66Tall(m)*.55f),1.9f,light,Surface.Starburst,.8f),spill-.02f,.28f,.3f);
            for(int k=0;k<3;k++){
                float a=k*2.1f+m;
                var bubble=s.Light($"Bubble {m}/{k}",at+new Vector3(.45f*MathF.Cos(a),.45f*MathF.Sin(a),.2f),.3f,bile,Surface.Spark,.9f);
                Brief(bubble,spill+.08f*k,.5f);bubble.Travel=SZ*.9f;bubble.Lavish=k>0;
            }
        }
        var fx=Sparks(c,c.Centre,hit);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,24);
        s.Lasts(spill+1.05f);
        return hit-.34f;
    }

    // ── Plague Hound · Festering Bite · gold-rind fruit ──────────────────────
    // Light only. A white fruit with a gold rind swells on a marble stem over
    // the target. The hound tears the rind open in two bites and pale seeds
    // spill down the target and stick.
    float F67FesteringBite(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.59f,.56f),gold=Rgb(.88f,.66f,.2f),sky=Rgb(.52f,.7f,.9f),flesh=Rgb(.6f,.6f,.58f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),bite=hit-born;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float tall=F66Tall(m),hang=tall+.62f;
            var s=c.Stage(born,Places[m],Heading(dir));
            var root=new Vector3(.85f,.25f,0);
            Ground(s,root,1.3f,main,light,false,bite+.9f);
            var stalk=new Vector3(0,0,hang+.42f);
            Vector3[] vine=[root-SZ*.3f,new(.85f,.25f,hang*.6f),new(.7f,.2f,hang+.25f),new(.3f,.08f,hang+.5f),stalk];
            for(int j=1;j<vine.Length;j++)
                Sculpt.Sprout(s.Limb($"Stem {j}",vine[j-1],vine[j],.18f-.025f*j,marble,Surface.Ivory),.03f*j,.12f);
            // The fruit and its six gores swell from the stalk. Each gore is hinged there and peels outward.
            var heart=stalk-SZ*.5f;
            var swell=s.Hub("Swell",stalk);
            swell.StartAt=.12f;
            swell.Sizes.AddRange([(0,.15f),(.06f,.15f),(.3f,1)]);
            On(s.Ovoid("Fruit",heart,SZ,.8f,.88f,flesh,Surface.Ivory),swell);
            for(int g=0;g<6;g++){
                float a=g*MathF.Tau/6+.52f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var peel=On(s.Hub($"Peel {g}",stalk+radial*.06f-SZ*.05f),swell);
                peel.Hinge=new(-radial.Y,radial.X,0);
                // The side toward the hound opens on the first bite and the far side on the second.
                float torn=(radial.X<0?bite:bite+.2f)-.12f;
                peel.Turn.AddRange([(0,0),(torn-.03f,0),(torn+.06f,-78)]);
                On(s.Ovoid($"Rind {g}",heart+radial*.37f,SZ,.42f,.9f,gold,Surface.Bronze),peel);
            }
            for(int k=0;k<8;k++){
                float b=k*2.4f,when=(k<4?bite:bite+.2f)+.04f+.012f*(k%4);
                var stuck=new Vector3(.3f*MathF.Cos(b),.3f*MathF.Sin(b),tall*(.34f+.09f*(k%4)));
                var seed=s.Ovoid($"Seed {k}",heart,SZ,.13f,.18f,sky,Surface.Plasma);
                Arc(seed,heart+new Vector3(-.15f,0,-.2f),stuck,.2f,6);
                for(int j=0;j<=6;j++)seed.PathAt.Add(.2f*j/6);
                seed.StartAt=when;seed.Lavish=k%4==3;
            }
            for(int n=0;n<2;n++){
                float when=bite+.2f*n;
                Brief(s.Light($"Bite {n}",heart,2.2f-.3f*n,light,Surface.Starburst,.95f),when-.02f,.22f,.3f);
                for(int side=-1;side<=1;side+=2)
                    Brief(s.Streak($"Fang {n}/{side}",new(-.9f,side*.18f,hang+.25f),new(-.12f,side*.1f,hang-.45f),.3f,side<0?gold:light,.9f),when-.03f,.2f,.5f);
                var drip=s.Light($"Juice {n}",heart-SZ*.3f,.4f,gold,Surface.Spark,.9f);
                Brief(drip,when+.03f,.4f);drip.Travel=-SZ*(hang-.6f);drip.Lavish=n==1;
            }
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),bite,.4f,.2f);
            s.Lasts(bite+.9f);
        }
        var fx=Sparks(c,Places[c.Marks[0]],hit);
        Flash(fx,c.Pal,Up*1.5f,0,.35f,4);
        Quake(c,hit+.2f,.05f,.15f);
        return hit;
    }

    // A hound's skeleton facing its own +X, carried on one hub so it can turn, lunge and fall as a whole.
    static (Piece Body,Piece Jaw) F67Hound(Sculpt s,int id,Vector3 at,float yaw,Color bone,Color collar,Color eye)
    {
        var body=s.Hub($"Hound {id}",at);
        body.Facing=Facing.Custom;body.Euler=new(0,0,yaw);
        Vector3 P(float x,float y,float z)=>at+new Vector3(x,y,z);
        Piece R(Piece p)=>On(p,body);
        R(s.Limb($"Spine {id}",P(-.5f,0,.68f),P(.36f,0,.78f),.11f,bone,Surface.Ivory));
        for(int k=0;k<2;k++){
            var rib=R(s.Add($"Rib {id}/{k}",Shape.Torus,P(-.08f+.26f*k,0,.66f),.46f-.05f*k,.46f-.05f*k,bone,Surface.Ivory,new(0,90,0)));
            rib.Thickness=.14f;rib.Segments=12;
        }
        R(s.Ovoid($"Pelvis {id}",P(-.5f,0,.66f),SX,.26f,.3f,bone,Surface.Ivory));
        R(s.Limb($"Neck {id}",P(.36f,0,.78f),P(.62f,0,.96f),.1f,bone,Surface.Ivory));
        var band=R(s.Add($"Collar {id}",Shape.Torus,P(.48f,0,.87f),.26f,.26f,collar,Surface.Plasma,Aim(new Vector3(.8f,0,.6f))));
        band.Thickness=.3f;band.Segments=12;
        R(s.Ovoid($"Skull {id}",P(.72f,0,1),new(1,0,-.15f),.27f,.4f,bone,Surface.Ivory));
        R(s.Limb($"Snout {id}",P(.82f,0,1),P(1.1f,0,.93f),.15f,bone,Surface.Ivory));
        var jaw=R(s.Hub($"Jaw {id}",P(.8f,0,.92f)));
        jaw.Hinge=SY;
        On(s.Limb($"Jawbone {id}",P(.8f,0,.9f),P(1.08f,0,.84f),.1f,bone,Surface.Ivory),jaw);
        for(int side=-1;side<=1;side+=2){
            R(s.Light($"Eye {id}/{side}",P(.8f,side*.11f,1.07f),.3f,eye,Surface.Spark,1));
            R(s.Limb($"Foreleg {id}/{side}",P(.3f,side*.16f,.7f),P(.36f,side*.18f,0),.08f,bone,Surface.Ivory));
            R(s.Limb($"Hind leg {id}/{side}",P(-.5f,side*.16f,.66f),P(-.6f,side*.18f,0),.08f,bone,Surface.Ivory));
        }
        R(s.Limb($"Tail {id}",P(-.56f,0,.7f),P(-.95f,0,.92f),.06f,bone,Surface.Ivory)).Lavish=true;
        return (body,jaw);
    }

    // ── Plague Hound · Bone Hunt · bone hounds ───────────────────────────────
    // Three hound skeletons claw up out of the ground around the target. The
    // first drags its plating away in its teeth and the other two hit from each
    // side, then all three fall apart.
    float F67BoneHunt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bone=Rgb(.6f,.57f,.46f),bile=Rgb(.6f,.84f,.16f),blood=Rgb(.46f,.1f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.75f),g=hit-born;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float chest=F66Tall(m)*.6f;
            var s=c.Stage(born,Places[m],Heading(dir));
            Ground(s,Vector3.Zero,5,main,light,false,g+.95f);
            // Where each stands, which way it faces, where its lunge ends, when it rises and when it strikes.
            (Vector3 At,float Yaw,Vector3 Near,float Rise,float Strike)[] pack=[
                (new Vector3(2.2f,.3f,0),180,new Vector3(1.45f,.12f,0),0,g-.2f),
                (new Vector3(.2f,2.1f,0),-90,new Vector3(.15f,1.5f,0),.07f,g),
                (new Vector3(.2f,-2.1f,0),90,new Vector3(.15f,-1.5f,0),.14f,g+.18f)];
            for(int i=0;i<pack.Length;i++){
                var (at,yaw,near,rise,strike)=pack[i];
                var (body,jaw)=F67Hound(s,i,at,yaw,bone,blood,bile);
                // The first backs away with the plating. The others spring back to where they stood.
                var back=i==0?at+new Vector3(.55f,.1f,0):at;
                body.Path.AddRange([at-SZ*1.2f,at,at,near,back,back,back-SZ*1.1f]);
                body.PathAt.AddRange([rise,rise+.2f,strike-.1f,strike,strike+(i==0?.18f:.14f),g+.55f,g+.85f]);
                body.Hinge=SX;body.Turn.AddRange([(0,0),(g+.55f,0),(g+.82f,80)]);
                jaw.Turn.AddRange([(0,4),(strike-.12f,30),(strike,0)]);
                Brief(s.Floor($"Dig {i}",at+SZ*.09f,1.9f,main,Surface.Fracture,.85f),rise,.6f);
                var dust=s.Light($"Grave dust {i}",at+SZ*.4f,1.5f,Rgb(.5f,.47f,.4f),Surface.Smoke,.45f);
                Brief(dust,rise+.03f,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i==1;
                if(i>0){
                    float side=i==1?1:-1;
                    Brief(s.Light($"Savage {i}",new(0,side*.2f,chest),2.3f,light,Surface.Starburst,.95f),strike-.02f,.24f,.3f);
                    for(int k=-1;k<=1;k+=2)
                        Brief(s.Streak($"Rake {i}/{k}",new(.1f*k,side*.9f,chest+.5f),new(.1f*k,side*.1f,chest-.4f),.34f,k<0?bile:light,.9f),strike-.03f,.24f,.5f);
                    Brief(s.Floor($"Jolt {i}",new(0,0,.1f+.02f*i),3,main,Surface.Wave,.8f),strike,.4f,.2f);
                }
                for(int k=0;k<3;k++){
                    float a=k*2.1f+i;
                    var loose=s.Limb($"Loose bone {i}/{k}",default,new(.3f,0,0),.07f,bone,Surface.Ivory);
                    Arc(loose,back+SZ*.6f,back+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.05f),.5f,6);
                    Brief(loose,g+.58f+.02f*k,.36f);loose.SwingDegrees=280;loose.Lavish=k==2;
                }
            }
            // The plating leaves the target in the first hound's teeth and is dropped where it stops.
            var worn=new Vector3(.34f,0,chest);
            var torn=new Vector3(1.66f,.4f,.86f);
            var plate=s.Ovoid("Plating",worn,SX,.52f,.12f,blood,Surface.Bronze);
            plate.StartAt=g-.24f;
            plate.Path.AddRange([worn,worn,torn,torn,new(1.7f,.42f,.08f)]);plate.PathAt.AddRange([0,.04f,.22f,.52f,.64f]);
            Brief(s.Light("Stripped",worn,1.9f,light,Surface.Starburst,.85f),g-.22f,.22f,.3f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*chest,0,.4f,5);
            Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
            s.Lasts(g+.95f);
        }
        Quake(c,born+.05f,.06f,.3f);Quake(c,hit+.18f,.09f,.2f);
        return hit;
    }

    // ── Wandering Shade · Shadow Snap · shadow hand ──────────────────────────
    // A long-fingered hand of black smoke reaches up out of the target's own
    // shadow. Its fingers snap once and a violet mote bursts on the target.
    float F68ShadowSnap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color soot=Rgb(.07f,.06f,.09f),violet=Rgb(.55f,.3f,.85f),tallow=Rgb(.85f,.72f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.52f),snap=hit-born;
        c.Beats(formed:born+.22f,act:hit-.06f,settle:hit+.06f,end:hit+.55f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(dir));
            var foot=new Vector3(.6f,-.45f,0);
            var shadow=s.Floor("Shadow",new(.3f,-.22f,.05f),2.6f,Rgb(.01f,.01f,.02f),Surface.Veil,.8f);
            shadow.Blend=Blend.Alpha;shadow.FadeIn=.1f;
            var reach=s.Hub("Reach",foot);
            reach.Path.AddRange([foot-SZ*1.6f,foot,foot,foot-SZ*1.7f]);reach.PathAt.AddRange([0,.16f,snap+.22f,snap+.42f]);
            Piece R(Piece p)=>On(p,reach);
            R(s.Limb("Wrist",foot-SZ*.3f,foot+SZ*.8f,.2f,soot,Surface.Plasma));
            R(s.Ovoid("Cuff",foot+SZ*.5f,SZ,.3f,.12f,violet,Surface.Plasma));
            var palm=foot+SZ*.92f;
            R(s.Ovoid("Palm",palm,SZ,.34f,.4f,soot,Surface.Plasma));
            // A thumb and three fingers, each on its knuckle. The thumb and the middle finger do the snapping.
            for(int i=0;i<4;i++){
                bool thumb=i==0;
                var knuckle=palm+new Vector3(thumb?-.16f:0,thumb?0:(i-2)*.13f,thumb?-.02f:.16f);
                float length=thumb?.36f:.58f,rest=thumb?-20:8+4*i,curl=thumb||i==2?-68:-26;
                var digit=R(s.Hub($"Digit {i}",knuckle));
                digit.Hinge=SY;
                digit.Turn.AddRange([(0,rest),(snap-.06f,rest),(snap,curl),(snap+.1f,rest-12)]);
                On(s.Limb($"Finger {i}",knuckle,knuckle+SZ*length,.09f,soot,Surface.Plasma),digit);
                On(s.Limb($"Nail {i}",knuckle+SZ*length,knuckle+SZ*(length+.16f),.08f,tallow,Surface.Plasma,kind:Shape.Cone),digit);
            }
            var pinch=palm+new Vector3(-.4f,0,.36f);
            var chest=new Vector3(0,0,F66Tall(m)*.6f);
            Brief(s.Light("Snap",pinch,.9f,tallow,Surface.Starburst,.95f),snap-.01f,.16f,.3f);
            Brief(s.Streak("Spite",pinch,chest,.3f,violet,.85f),snap-.02f,.18f,.5f);
            Brief(s.Light("Mote",chest,2,violet,Surface.Starburst,.95f),snap,.26f,.3f);
            Brief(s.Light("Sting",chest,1.3f,light,Surface.Spark,.8f),snap,.3f,.5f).Lavish=true;
            Brief(s.Floor("Ring",new(0,0,.09f),2.4f,main,Surface.Wave,.75f),snap,.4f,.25f);
            for(int i=0;i<2;i++){
                var wisp=s.Light($"Wisp {i}",foot+new Vector3(.2f*(i*2-1),0,.5f),1.3f,Rgb(.05f,.04f,.07f),Surface.Smoke,.6f);
                wisp.Blend=Blend.Alpha;Brief(wisp,.06f*i,.6f,.5f);wisp.Travel=SZ*.8f;wisp.Lavish=i==1;
            }
            s.Lasts(snap+.5f);
        }
        return born+.12f;
    }

    // ── Wandering Shade · Chain Lull · chain curtain ─────────────────────────
    // Lengths of dark chain drop from above in a ring around the enemy and sway
    // together like pendulums. They sink, and each foe's head follows them down.
    float F68ChainLull(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.3f,.36f,.48f),violet=Rgb(.5f,.26f,.78f),rust=Rgb(.72f,.36f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),lull=hit-born;
        c.Beats(formed:born+.36f,act:hit-.3f,settle:hit+.1f,end:hit+.9f);
        float round=Math.Clamp(c.Spread*.75f+.3f,1.9f,3),top=c.Who.Enemy?3.1f:3.5f;
        var s=c.Stage(born,c.Centre);
        var shade=s.Floor("Shade",new(0,0,.05f),round*2.4f,Rgb(.02f,.02f,.04f),Surface.Veil,.55f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        var whirl=s.Floor("Sway",new(0,0,.08f),round*2.5f,main,Surface.Accretion,.45f);
        whirl.FadeIn=.4f;whirl.SpinDegreesPerSecond=35;
        var haze=s.Light("Dark above",new(0,0,top+.3f),round*2.6f,violet*.5f,Surface.Smoke,.35f);
        Brief(haze,0,lull+.6f,.6f);
        const int chains=5;
        for(int i=0;i<chains;i++){
            float a=i*MathF.Tau/chains+.5f,t0=.03f*i,still=lull-t0;
            var anchor=new Vector3(round*MathF.Cos(a),round*MathF.Sin(a),top);
            bool extra=i%2==1;
            // Every chain hangs from its own point, swings about the same axis in step and lowers on the hit.
            var hang=s.Hub($"Chain {i}",anchor);
            hang.StartAt=t0;
            hang.Path.AddRange([anchor+SZ*3,anchor,anchor,anchor-SZ*.7f,anchor-SZ*.7f,anchor+SZ*3]);
            hang.PathAt.AddRange([0,.2f,still-.12f,still,still+.45f,still+.8f]);
            hang.Hinge=SX;
            hang.Turn.AddRange([(0,0),(.2f,0),(still*.42f,13),(still*.62f,-13),(still*.82f,9),(still,0)]);
            for(int k=0;k<4;k++){
                var link=On(s.Add($"Link {i}/{k}",Shape.Torus,anchor-SZ*(.16f+.34f*k),.3f,.3f,k%2==0?iron:rust,Surface.Bronze,
                    k%2==0?new Vector3(90,0,0):new Vector3(90,0,90)),hang);
                link.Thickness=.28f;link.Segments=10;link.Lavish=extra;
            }
            On(s.Ovoid($"Bob {i}",anchor-SZ*1.62f,SZ,.3f,.42f,violet,Surface.Plasma),hang).Lavish=extra;
        }
        foreach(int m in c.Marks){
            var at=W(Places[m]-c.Centre);
            var head=at+SZ*(F66Tall(m)+.2f);
            var lid=s.Light($"Heavy lid {m}",head+SZ*.9f,1.5f,violet,Surface.Corona,.6f);
            lid.Path.AddRange([head+SZ*.9f,head]);lid.PathAt.AddRange([0,.34f]);
            Brief(lid,lull-.34f,.6f);
            Brief(s.Streak($"Nod {m}",head+SZ*.5f,head-SZ*.3f,.4f,light,.6f),lull-.05f,.3f,.5f);
            Brief(s.Floor($"Hush {m}",at+SZ*.1f,2.6f,light,Surface.Wave,.7f),lull,.5f,.3f);
        }
        s.Lasts(lull+.85f);
        return born+.3f;
    }

    // ── Wandering Shade · Haunt · wardrobe ───────────────────────────────────
    // A tall wardrobe rises from the floor beside the target and its doors swing
    // open. Two grey hands reach out, pull a light from the target inside and
    // the doors shut. The light arrives at the caster.
    float F68Haunt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color walnut=Rgb(.3f,.18f,.1f),grey=Rgb(.44f,.4f,.56f),candle=Rgb(.96f,.78f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),shut=hit-born;
        c.Beats(formed:born+.46f,act:hit-.42f,settle:hit+.08f,end:hit+.9f);
        foreach(int m in c.Marks){
            var seat=K9Open(Places[m]+new Vector3(.2f,0,-1.25f),.9f,new Vector3(0,0,-1));
            var facing=Places[m]-seat;facing.Y=0;
            float gap=Math.Max(.9f,facing.Length());
            float yaw=Heading(facing.Length()>.2f?facing.Normalized():new Vector3(0,0,1));
            var s=c.Stage(born,seat,yaw);
            Ground(s,Vector3.Zero,2.3f,main,light,false,shut+.9f);
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.9f,.04f,.28f,shut+.5f,.32f);
            Piece R(Piece p)=>On(p,rise);
            R(s.Add("Carcass",Shape.BevelBlock,new(0,0,1.3f),2.3f,1,walnut,Surface.Plank,new(0,-90,0)));
            R(s.Ovoid("Cornice",new(0,0,2.5f),SZ,1.5f,.3f,walnut*.8f,Surface.Plank));
            for(int side=-1;side<=1;side+=2)
                R(s.Ovoid($"Foot {side}",new(.36f,side*.36f,.09f),SZ,.24f,.2f,walnut*.7f,Surface.Plank)).Lavish=true;
            R(s.Add("Dark",Shape.Disc,new(.515f,0,1.3f),.86f,2,Rgb(.01f,.01f,.02f),Surface.Stud,new(0,0,90)));
            var keyhole=R(s.Light("Keyhole",new(.62f,0,1.3f),.5f,candle,Surface.Spark,.8f));
            Brief(keyhole,.12f,.3f);
            // Two pointed leaves on upright hinges. They swing out, wait for the hands and slam.
            for(int side=-1;side<=1;side+=2){
                var door=R(s.Hub($"Door {side}",new(.56f,side*.48f,1.3f)));
                float wide=side*105;
                door.Hinge=SZ;
                door.Turn.AddRange([(0,0),(.3f,0),(.46f,wide),(shut-.07f,wide),(shut,0),(shut+.03f,side*6),(shut+.08f,0)]);
                On(s.Add($"Leaf {side}",Shape.FacetedBlade,new(.56f,side*.24f,1.3f),.48f,2.1f,walnut*1.15f,Surface.Plank,new(0,0,90)),door);
                On(s.Ovoid($"Knob {side}",new(.67f,side*.06f,1.25f),SX,.1f,.1f,candle,Surface.Bronze),door);
            }
            var chest=new Vector3(gap,0,F66Tall(m)*.6f);
            for(int side=-1;side<=1;side+=2){
                var inside=new Vector3(.35f,side*.16f,1.25f);
                var grab=chest+new Vector3(-.22f,side*.14f,0);
                var hand=R(s.Hub($"Hand {side}",inside));
                hand.StartAt=.48f;
                hand.Path.AddRange([inside,inside,grab,inside]);hand.PathAt.AddRange([0,.02f,.2f,.38f]);
                Piece Held(Piece p){On(p,hand);p.EndAtDuration=true;p.Duration=.42f;p.FadeOut=.05f;return p;}
                Held(s.Ovoid($"Palm {side}",inside,SX,.2f,.26f,grey,Surface.Plasma));
                for(int j=-1;j<=1;j++)
                    Held(s.Limb($"Finger {side}/{j}",inside+new Vector3(.1f,j*.07f,0),inside+new Vector3(.36f,j*.1f,-.05f),.06f,grey,Surface.Plasma));
                Brief(s.Streak($"Arm {side}",inside,grab,.22f,grey,.7f),.52f,.34f,.6f);
            }
            // The light leaves the target in the hands, is shut in, and then crosses to the caster.
            var soul=s.Light("Light",chest,1.1f,candle,Surface.Spark,1);
            soul.Path.AddRange([chest,chest,new(.35f,0,1.25f)]);soul.PathAt.AddRange([0,.04f,.22f]);
            Brief(soul,.64f,.3f);
            Brief(s.Light("Taken",chest,1.8f,light,Surface.Starburst,.85f),.66f,.24f,.3f);
            Brief(s.Light("Slam",new(.6f,0,1.3f),2.6f,light,Surface.Starburst,.9f),shut-.02f,.22f,.3f);
            Brief(s.Light("Robbed",chest,1.6f,candle,Surface.Starburst,.8f),shut-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(gap,0,.09f),2.4f,main,Surface.Wave,.75f),shut,.4f,.25f);
            var home=F66Local(seat,yaw,c.Source)+SZ*1.1f;
            var gift=s.Light("Gift",new(0,0,2.6f),1,candle,Surface.Spark,1);
            Arc(gift,new(0,0,2.6f),home,1.2f,10);Brief(gift,shut+.04f,.36f);
            Brief(s.Light("Kept",home,1.8f,candle,Surface.Starburst,.8f),shut+.38f,.26f,.3f);
            s.Lasts(shut+.9f);
        }
        Quake(c,hit,.05f,.15f);
        return hit-.45f;
    }

    // ── Wandering Shade · Lost Hour · longcase clock ─────────────────────────
    // A longcase clock rises upstage of the enemy with its pendulum swinging.
    // Its hands spin to the hour, the door flies open and the falling weights
    // strike the floor, and every foe stops on a still clock face.
    float F68LostHour(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color walnut=Rgb(.3f,.18f,.1f),brass=Rgb(.8f,.6f,.22f),night=Rgb(.08f,.1f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),strike=hit-born;
        c.Beats(formed:born+.52f,act:hit-.5f,settle:hit+.14f,end:hit+1);
        var seat=K9Open(c.Centre+new Vector3(-.4f,0,-2),1.2f,new Vector3(-.3f,0,-1));
        var facing=c.Centre-seat;facing.Y=0;
        float yaw=Heading(facing.Length()>.4f?facing.Normalized():new Vector3(0,0,1)),size=c.Who.Enemy?1.05f:1.15f;
        var s=c.Stage(born,seat,yaw,size);
        Ground(s,Vector3.Zero,2.4f,main,light,false,strike+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.3f,.04f,.38f,strike+.62f,.34f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Plinth",Shape.BevelBlock,new(0,0,.25f),.5f,.82f,walnut*.85f,Surface.Plank,new(0,-90,0)));
        R(s.Add("Trunk",Shape.BevelBlock,new(0,0,1.25f),1.5f,.6f,walnut,Surface.Plank,new(0,-90,0)));
        R(s.Add("Hood",Shape.BevelBlock,new(0,0,2.38f),.78f,.86f,walnut,Surface.Plank,new(0,-90,0)));
        R(s.Limb("Pediment",new(0,0,2.76f),new(0,0,3.05f),.62f,walnut*.85f,Surface.Plank,kind:Shape.Cone)).Segments=6;
        for(int side=-1;side<=1;side+=2)
            R(s.Ovoid($"Finial {side}",new(0,side*.34f,2.86f),SZ,.14f,.2f,brass,Surface.Bronze)).Lavish=true;
        R(s.Add("Dial",Shape.Disc,new(.445f,0,2.38f),.66f,.66f,Rgb(.6f,.56f,.44f),Surface.Stud,new(0,0,90)));
        var bezel=R(s.Add("Bezel",Shape.Torus,new(.44f,0,2.38f),.72f,.72f,brass,Surface.Bronze,new(0,90,0)));
        bezel.Thickness=.1f;bezel.Segments=24;
        // Both hands sweep round to stand straight up on the hour.
        for(int h=0;h<2;h++){
            float begin=h==0?110:235,stop=h==0?720:360;
            var hand=R(s.Hub($"Hand {h}",new(.47f,0,2.38f)));
            hand.Hinge=SX;
            hand.Turn.AddRange([(0,begin),(strike-.5f,begin),(strike,stop)]);
            On(s.Limb($"Pointer {h}",new(.47f,0,2.38f),new(.47f,0,2.38f+(h==0?.3f:.21f)),.045f,night,Surface.Plasma),hand);
        }
        R(s.Add("Recess",Shape.Disc,new(.305f,0,1.3f),.42f,1.25f,Rgb(.02f,.02f,.04f),Surface.Stud,new(0,0,90)));
        var swing=R(s.Hub("Pendulum",new(.34f,0,1.9f)));
        swing.Hinge=SX;
        swing.Turn.Add((0,0));
        int beat=0;
        for(float t=.2f;t<strike-.1f;t+=.25f,beat++)swing.Turn.Add((t,beat%2==0?16:-16));
        swing.Turn.Add((strike,0));
        On(s.Limb("Rod",new(.34f,0,1.9f),new(.34f,0,1.02f),.035f,brass,Surface.Bronze),swing);
        On(s.Ovoid("Bob",new(.34f,0,.98f),SX,.28f,.07f,brass,Surface.Bronze),swing);
        // The trunk door stands ajar and is thrown wide on the hour.
        var door=R(s.Hub("Door",new(.33f,.25f,1.3f)));
        door.Hinge=SZ;
        door.Turn.AddRange([(0,24),(strike-.03f,24),(strike+.05f,128),(strike+.1f,118),(strike+.16f,128)]);
        On(s.Add("Leaf",Shape.FacetedBlade,new(.33f,.03f,1.3f),.44f,1.3f,night,Surface.Plasma,new(0,0,90)),door);
        On(s.Ovoid("Knob",new(.42f,-.14f,1.3f),SX,.07f,.07f,brass,Surface.Bronze),door);
        for(int w=0;w<2;w++){
            float side=w*2-1,fall=strike+.12f*w;
            Vector3 hung=new(.36f,side*.09f,1.72f),down=new(.64f,side*.2f,.19f);
            var weight=R(s.Add($"Weight {w}",Shape.Cylinder,hung,.15f,.36f,brass,Surface.Bronze));
            weight.Path.AddRange([hung,hung,down,down+SZ*.07f,down]);
            weight.PathAt.AddRange([0,fall-.1f,fall,fall+.05f,fall+.1f]);
            Brief(s.Streak($"Line {w}",down+SZ*1.5f,down+SZ*.2f,.08f,brass,.7f),fall-.04f,.3f,.6f);
            Brief(s.Floor($"Thud {w}",new(.64f,side*.2f,.09f),1.6f,light,Surface.Wave,.8f),fall,.35f,.25f);
        }
        Brief(s.Light("Toll",new(.5f,0,2.4f),4,light,Surface.Starburst,.9f),strike-.02f,.3f,.3f);
        var middle=F66Local(seat,yaw,c.Centre,size);
        var hour=s.Floor("Hour ring",middle+SZ*.07f,(2*c.Spread+1.4f)/size,main,Surface.Sundial,.7f);
        hour.FadeIn=.4f;hour.Hinge=SZ;
        hour.Turn.AddRange([(0,0),(strike-.5f,40),(strike,400),(strike+.9f,400)]);
        Brief(s.Floor("Chime",middle+SZ*.1f,(2*c.Spread+3)/size,light,Surface.Wave,.85f),strike,.5f,.15f);
        foreach(int m in c.Marks){
            var at=F66Local(seat,yaw,Places[m],size);
            var stopped=s.Floor($"Stopped {m}",at+SZ*.09f,2.4f,light,Surface.Sundial,.85f);
            stopped.StartAt=strike;stopped.FadeIn=.06f;
            Late(s.Limb($"Still hand {m}",at+SZ*.14f,at+new Vector3(0,.62f,.14f),.07f,night,Surface.Plasma),strike);
            Late(s.Limb($"Short hand {m}",at+SZ*.14f,at+new Vector3(.4f,-.1f,.14f),.07f,night,Surface.Plasma),strike).Lavish=true;
            Brief(s.Light($"Halt {m}",at+SZ*(F66Tall(m)*.55f/size),2,light,Surface.Starburst,.9f),strike-.02f,.28f,.3f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Quake(c,born+.05f,.05f,.3f);Quake(c,hit,.14f,.3f);Quake(c,hit+.12f,.08f,.2f);
        s.Lasts(strike+1);
        return born+.45f;
    }

    // ── Wandering Shade · Essence Theft · sash window ────────────────────────
    // Light only. A tall white sash window rises before the caster and its
    // lower sash slides up to let daylight through. The shadows of its bars
    // stretch along the floor as long black fingers to each foe, close on a mote
    // of pale light and draw back to the window, which brightens.
    float F68EssenceTheft(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.6f,.57f),gold=Rgb(1,.8f,.36f),sky=Rgb(.56f,.76f,.96f),black=Rgb(.01f,.01f,.02f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),grasp=hit-born;
        c.Beats(formed:born+.62f,act:hit-.42f,settle:hit+.1f,end:hit+1.1f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2,1.1f,dir);
        float yaw=Heading(dir);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.6f,main,light,false,grasp+1.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.3f,.04f,.34f,grasp+.82f,.34f);
        Piece R(Piece p)=>On(p,rise);
        Piece Upright(string name,float x,float y,float z,float length,float thick)=>
            s.Add(name,Shape.BevelBlock,new(x,y,z),length,thick,marble,Surface.Masonry,new(0,-90,0));
        Piece Across(string name,float x,float z,float length,float thick)=>
            s.Add(name,Shape.BevelBlock,new(x,0,z),length,thick,marble,Surface.Masonry,new(0,0,90));
        R(Across("Plinth",0,.17f,1.9f,.34f));
        R(Across("Sill",0,.44f,1.86f,.2f));
        R(Upright("Jamb left",0,.76f,1.7f,2.5f,.16f));
        R(Upright("Jamb right",0,-.76f,1.7f,2.5f,.16f));
        R(Across("Head",0,2.98f,1.72f,.2f));
        // The upper sash is fixed. Pale sky glass glows behind its bars.
        R(Across("Top rail",0,1.74f,1.4f,.1f));
        R(Upright("Upper muntin",0,0,2.34f,1.14f,.07f));
        R(Across("Upper bar",0,2.34f,1.4f,.07f)).Lavish=true;
        R(s.Add("Upper glass",Shape.Rect,new(0,0,2.34f),1.4f,1.14f,sky,Surface.Plain,new(0,0,90),.3f));
        // The lower sash rides in front of it and slides up, which opens the window.
        var sash=R(s.Hub("Sash",new(.08f,0,1.1f)));
        sash.Path.AddRange([new(.08f,0,1.1f),new(.08f,0,1.1f),new(.08f,0,1.66f)]);sash.PathAt.AddRange([0,.42f,.6f]);
        Piece S(Piece p)=>On(p,sash);
        S(Across("Lower rail",.08f,.6f,1.4f,.1f));
        S(Across("Meeting rail",.08f,1.66f,1.4f,.1f));
        S(Upright("Lower muntin",.08f,0,1.13f,1.04f,.07f));
        S(Across("Lower bar",.08f,1.13f,1.4f,.07f)).Lavish=true;
        S(s.Add("Lower glass",Shape.Rect,new(.08f,0,1.13f),1.4f,1.06f,sky,Surface.Plain,new(0,0,90),.3f));
        var beam=s.Streak("Daylight",new(-1.4f,0,2.7f),new(1.9f,0,.12f),1.3f,gold,.3f);
        Brief(beam,.56f,grasp+.14f);beam.FadeIn=.25f;
        var patch=s.Floor("Sun patch",new(1.6f,0,.07f),2.4f,gold,Surface.Stud,.35f);
        Brief(patch,.6f,grasp+.1f);patch.FadeIn=.25f;
        int n=c.Marks.Length;
        var opening=new Vector3(.1f,0,.8f);
        for(int i=0;i<n;i++){
            int m=c.Marks[i];
            var at=F66Local(seat,yaw,Places[m]);
            var chest=at+SZ*(F66Tall(m)*.6f);
            // A bar's shadow grows from the foot of the window along the floor to the foe and shrinks back.
            var root=new Vector3(.25f,(i-(n-1)/2f)*.28f,.075f);
            var span=new Vector3(at.X-root.X,at.Y-root.Y,0);
            float len=Math.Max(.5f,span.Length()),turn=Mathf.RadToDeg(MathF.Atan2(span.Y,span.X));
            for(int layer=0;layer<2;layer++){
                var finger=s.Add($"Finger {m}/{layer}",Shape.Rect,root,len,layer==0?.16f:.5f,black,layer==0?Surface.Plain:Surface.Wake,new(90,0,turn));
                finger.Offset=new(len*.5f,0,0);finger.Alpha=layer==0?.8f:.6f;
                finger.StartAt=grasp-.42f;finger.Duration=.86f;finger.EndAtDuration=true;finger.FadeIn=.05f;finger.FadeOut=.06f;
                finger.Sizes.AddRange([(0,.04f),(.4f,1),(.47f,1),(.84f,.04f)]);
                finger.Lavish=layer==1;
            }
            var clutch=s.Floor($"Clutch {m}",at+SZ*.06f,2.2f,black,Surface.Veil,.75f);
            clutch.Blend=Blend.Alpha;Brief(clutch,grasp-.1f,.5f);
            clutch.Sizes.AddRange([(0,1.4f),(.1f,.65f),(.5f,.65f)]);
            var mote=s.Light($"Mote {m}",chest,.9f,Rgb(1,.95f,.8f),Surface.Spark,1);
            mote.Path.AddRange([chest,chest,new(at.X,at.Y,.3f),opening]);mote.PathAt.AddRange([0,.14f,.2f,.5f]);
            Brief(mote,grasp-.1f,.52f);
            Brief(s.Light($"Chill {m}",chest,2,light,Surface.Starburst,.85f),grasp-.02f,.26f,.3f);
            Brief(s.Floor($"Cold {m}",at+SZ*.09f,2.4f,main,Surface.Wave,.7f),grasp,.4f,.25f);
        }
        // The window brightens with what it took and warms the caster.
        Brief(s.Light("Brighten",new(0,0,1.9f),3.6f,gold,Surface.Corona,.8f),grasp+.38f,.5f,.5f);
        var glow=R(s.Add("Bright glass",Shape.Rect,new(-.02f,0,2.34f),1.4f,1.14f,gold,Surface.Plain,new(0,0,90),.35f));
        Brief(glow,grasp+.38f,.44f);
        var home=F66Local(seat,yaw,c.Source)+SZ*1.1f;
        var warm=s.Light("Warmth",new(-.1f,0,1.6f),1.1f,gold,Surface.Spark,1);
        Arc(warm,new(-.1f,0,1.6f),home,.5f,8);Brief(warm,grasp+.46f,.3f);
        Brief(s.Light("Restored",home,2,gold,Surface.Starburst,.8f),grasp+.74f,.28f,.3f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Quake(c,hit,.04f,.2f);
        s.Lasts(grasp+1.2f);
        return born+.5f;
    }
}
