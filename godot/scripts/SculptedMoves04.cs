using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Feral Worgen (12), the Wind Spirit (13) and the
// Felhound Keeper (14): each basic, second skill and alternate signature has a
// subject of its own. Moves owned by one element are drawn in that element's
// colours and switch the regrade off. The rest are written in natural colours.
public partial class Valley
{
    static Sculptor[] Moves04Table()=>[
        new("kind:12:0","broken manacle",(v,c)=>v.F12RippingClaw(c),.06f,CastMode.Close),
        new("shelf:kind:12:1:Howl","clawed waystone",(v,c)=>v.F12BloodHowl(c),0),
        new("kind:12:1:Rip","shark-tooth rake",(v,c)=>v.F12Ravage(c),.11f,CastMode.Close),
        new("shelf:kind:12:1:Drain","game bag",(v,c)=>v.F12Manhunter(c),.07f),
        new("kind:12:2:Ambush","burning barn doors",(v,c)=>v.F12FangRush(c),.2f,CastMode.Close),
        new("kind:12:2:DrainLife","marble wellhead",(v,c)=>v.F12FullMoon(c),.14f),
        new("shelf:kind:13:0","dandelion clock",(v,c)=>v.F13SeedPuff(c),.04f),
        new("shelf:kind:13:1:Mend","glass wind chime",(v,c)=>v.F13HealingBreeze(c),0),
        new("shelf:kind:13:1:Purify","cloud gate",(v,c)=>v.F13ClearSkies(c),0),
        new("shelf:kind:13:1:Pulse","leaf kite",(v,c)=>v.F13FairWind(c),0),
        new("kind:13:2:Renew","aeolian harp",(v,c)=>v.F13ZephyrHymn(c),0),
        new("kind:13:2:Haven","storm ring",(v,c)=>v.F13QuietEye(c),0),
        new("shelf:kind:14:0","chain leash",(v,c)=>v.F14LeashCrack(c),.05f),
        new("shelf:kind:14:1:Blight","fel trough",(v,c)=>v.F14FelSmoke(c),.08f),
        new("kind:14:1:Strip","spiked muzzle",(v,c)=>v.F14SpellEater(c),.1f),
        new("kind:14:1:Mark","hitching post",(v,c)=>v.F14HuntOrder(c),.07f),
        new("shelf:kind:14:2:DrainLife","hound feelers",(v,c)=>v.F14SoulLeech(c),.14f),
        new("kind:14:2:Prison","obsidian kennel",(v,c)=>v.F14KennelLock(c),.2f)];

    // ── Feral Worgen · Ripping Claw · broken manacle ─────────────────────────
    // The cuff on the worgen's wrist swings its length of chain round after the
    // claws and lashes the target a beat behind them.
    float F12RippingClaw(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.13f,.13f,.17f),blood=Rgb(.62f,.08f,.1f),bone=Rgb(.6f,.56f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.26f),lash=hit-born+.09f;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The chain turns about the wrist, which is a short reach behind the target.
            var wrist=new Vector3(-.95f,0,1.2f);
            var swing=s.Hub("Swing",wrist);
            swing.Hinge=SZ;swing.Turn.AddRange([(0,155),(lash-.17f,125),(lash,0),(lash+.12f,-28),(lash+.3f,-34)]);
            var cuff=On(s.Add("Cuff",Shape.Torus,wrist,.46f,.46f,iron,Surface.Runestone,new Vector3(90,0,90)),swing);
            cuff.Thickness=.3f;cuff.FadeIn=.06f;
            On(s.Limb("Pin",wrist+new Vector3(0,-.26f,.2f),wrist+new Vector3(0,.26f,.2f),.09f,bone,Surface.Ivory),swing).FadeIn=.06f;
            for(int k=0;k<6;k++){
                var link=On(s.Add($"Link {k}",Shape.Torus,wrist+SX*(.3f+.17f*k),.27f,.27f,k%2==0?iron:blood,Surface.Runestone,
                    k%2==0?new Vector3(90,0,0):new Vector3(0,0,0)),swing);
                link.Thickness=.3f;link.Segments=10;link.StartAt=.012f*k;link.FadeIn=.05f;
            }
            var end=wrist+SX*1.36f;
            var shackle=On(s.Add("Broken shackle",Shape.Torus,end,.4f,.4f,iron,Surface.Runestone,new Vector3(90,0,0)),swing);
            shackle.Thickness=.3f;shackle.StartAt=.07f;shackle.FadeIn=.05f;
            On(s.Limb("Burr",end,end+new Vector3(.3f,0,.1f),.14f,bone,Surface.Ivory,kind:Shape.Cone),swing).StartAt=.07f;
            // The claws land on the hit and the chain a beat later.
            float claws=hit-born;
            for(int i=-1;i<=1;i++)
                Brief(s.Streak($"Claw {i}",new(-.7f,.25f*i,1.95f),new(.5f,.25f*i+.1f,.6f),.4f,i==0?light:main,.95f),claws-.02f+.015f*(i+1),.26f,.5f);
            Brief(s.Light("Rake",new(0,0,1.2f),1.8f,light,Surface.Starburst,.85f),claws-.02f,.2f,.3f);
            Brief(s.Streak("Lash",new(-.6f,.95f,1.3f),new(.45f,-.5f,1.05f),.5f,light,.9f),lash-.04f,.22f,.4f);
            Brief(s.Light("Crack",new(.1f,0,1.1f),2f,light,Surface.Starburst,.95f),lash-.02f,.2f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.6f,main,Surface.Wave,.8f),lash,.4f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var bit=s.Add($"Chain bit {i}",Shape.Torus,default,.2f,.2f,i==1?blood:iron,Surface.Runestone,new Vector3(i*50,30,i*70));
                bit.Thickness=.3f;bit.Segments=8;
                Arc(bit,new(.1f,0,1.1f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.7f,8);
                Brief(bit,lash+.01f*i,.4f);bit.SwingDegrees=300;bit.Lavish=i>0;
            }
            s.Lasts(lash+.45f);
        }
        return hit;
    }

    // ── Feral Worgen · Blood Howl · clawed waystone ──────────────────────────
    // A waystone rises beside the worgen, which rakes it from top to bottom and
    // leaves five glowing gouges. A gouge mark flies off the stone to each ally.
    float F12BloodHowl(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.43f,.44f,.47f),shade=Rgb(.3f,.31f,.35f),blood=Rgb(.72f,.07f,.09f),moss=Rgb(.24f,.44f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),t0=hit-born,rake=t0-.45f;
        c.Beats(formed:born+.36f,act:hit-.45f,settle:hit+.1f,end:hit+.95f);
        var dir=c.Facing.Normalized();
        var seat=K9Open(c.Source+dir*1.5f,1.1f,dir);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,2.4f,main,light,false,t0+.9f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.9f,.04f,.3f,t0+.5f,.32f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Plinth",Shape.Cylinder,new(0,0,.15f),1.25f,.3f,shade,Surface.Masonry)).Segments=8;
        R(s.Add("Stone",Shape.BevelBlock,new(0,0,1.3f),2.1f,.78f,stone,Surface.Masonry,new Vector3(0,-90,0)));
        R(s.Limb("Crown",new(0,0,2.25f),new(0,0,2.8f),.82f,stone,Surface.Masonry,kind:Shape.Cone)).Segments=6;
        R(s.Ovoid("Moss foot",new(.12f,.3f,.42f),SZ,.75f,.3f,moss,Surface.Plasma));
        R(s.Ovoid("Moss shoulder",new(.05f,-.3f,2.2f),SZ,.5f,.22f,moss,Surface.Plasma));
        R(s.Ovoid("Moss cap",new(.1f,.1f,2.5f),SZ,.4f,.2f,moss,Surface.Plasma));
        var cord=R(s.Add("Cord",Shape.Torus,new(0,0,1.9f),1.16f,1.16f,blood*.8f,Surface.Plasma));
        cord.Thickness=.07f;cord.Segments=20;
        // The face toward the worgen takes the gouges.
        for(int i=0;i<5;i++){
            float y=.26f-.13f*i;
            var gouge=R(s.Streak($"Gouge {i}",new(-.44f,y+.05f,2.05f),new(-.44f,y-.05f,.55f),.17f,blood.Lerp(light,.25f),.95f));
            gouge.StartAt=rake+.02f*i;gouge.FadeIn=.1f;
        }
        Brief(s.Streak("Rake",new(-.62f,0,2.35f),new(-.62f,0,.4f),.9f,light,.9f),rake-.03f,.22f,.4f);
        Brief(s.Light("Scrape",new(-.5f,0,1.3f),2.2f,light,Surface.Starburst,.9f),rake,.24f,.3f);
        for(int i=0;i<4;i++){
            var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.2f,.14f,shade,Surface.Masonry,new Vector3(i*40,25,i*70));
            Arc(chip,new(-.45f,.1f*(i-1.5f),1.6f-.3f*i),new(-1.3f-.2f*(i%2),.5f*(i-1.5f),.1f),.5f,8);
            Brief(chip,rake+.02f*i,.42f);chip.SwingDegrees=280;chip.Lavish=i>1;
        }
        s.Lasts(t0+.88f);

        var air=c.Stage(born,Vector3.Zero);
        var face=W(seat)+SZ*1.3f;
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.2f;
            float leave=rake+.1f+.03f*n,flight=Math.Max(.12f,t0-leave);
            for(int k=0;k<2;k++){
                var mote=air.Light($"Mark {m}/{k}",face,k==0?1.1f:.7f,k==0?blood:light,k==0?Surface.Spark:Surface.Starburst,.95f);
                Arc(mote,face,chest,1.3f,10);
                Brief(mote,leave+.03f*k,flight,.6f);mote.Lavish=k==1;
            }
            n++;
        }
        air.Lasts(t0+.1f);
        foreach(int m in c.Marks){
            var keen=c.Stage(hit,Places[m],Heading(dir));
            Brief(keen.Floor("Print",new(0,0,.08f),2.2f,blood,Surface.Pawprint,.9f),0,.8f,1.5f);
            Brief(keen.Floor("Ring",new(0,0,.1f),2.8f,main,Surface.Wave,.8f),0,.45f,.2f).Lavish=true;
            Brief(keen.Light("Roused",new(0,0,1.2f),2.2f,light,Surface.Starburst,.8f),0,.3f,.3f);
            for(int i=0;i<3;i++)
                Brief(keen.Streak($"Gouge {i}",new(-.3f,.22f*(i-1),.5f),new(.25f,.22f*(i-1),2.1f),.3f,i==1?light:blood,.9f),.03f*i,.36f,.5f);
            keen.Lasts(.85f);
        }
        return hit-.45f;
    }

    // ── Feral Worgen · Ravage · shark-tooth rake (Water) ─────────────────────
    // A rake of shark teeth set in a kelp-wrapped driftwood bar drags down the
    // target, then a second drags across it. Kelp stays clinging to the target.
    float F12Ravage(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color pearl=Rgb(.6f,.62f,.62f),wood=Rgb(.2f,.36f,.64f),grain=Rgb(.3f,.48f,.72f),kelp=Rgb(.1f,.5f,.4f);
        float hit=c.Contact;
        // The stages face the view: x runs screen right, y upstage and z up. Each rake works on the camera side
        // of the target and comes in from the side away from the worgen, so neither unit hides it.
        float far=c.Line.X>=0?1:-1;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.3f,2.6f);
            // One rake: a stout bar along its axis with its teeth along the bite, dragged teeth-first from one
            // point to another. The teeth lie across the view so they show at full length.
            void Rake(string id,float at,Vector3 axis,Vector3 bite,Vector3 from,Vector3 to){
                float start=Math.Max(.05f,at-.36f),blow=at-start;
                var s=c.Stage(start,Places[m]);
                var hub=s.Hub($"Rake {id}",from);
                hub.Path.AddRange([from,from.Lerp(to,.2f),to,to]);hub.PathAt.AddRange([0,blow-.1f,blow+.08f,blow+.4f]);
                Piece H(Piece p){On(p,hub);p.FadeIn=.08f;return p;}
                H(s.Limb("Bar",from-axis*.95f,from+axis*.95f,.3f,wood,Surface.Bark));
                for(int e=-1;e<=1;e+=2)H(s.Ovoid($"Knot {e}",from+axis*(.95f*e),axis,.46f,.46f,grain,Surface.Bark));
                for(int k=0;k<3;k++){
                    var wrap=H(s.Add($"Kelp {k}",Shape.Torus,from+axis*(.54f*(k-1)),.48f,.48f,kelp,Surface.Plasma,Aim(axis)));
                    wrap.Thickness=.3f;wrap.Segments=10;
                }
                for(int k=0;k<5;k++){
                    var root=from+axis*(-.72f+.36f*k);
                    H(s.Limb($"Tooth {k}",root,root+bite*.75f,.34f,pearl,Surface.Ivory,kind:Shape.Cone)).Segments=6;
                }
                for(int k=0;k<5;k++){
                    var off=axis*(-.72f+.36f*k)+bite*.75f;
                    Brief(s.Streak($"Track {k}",from+off,to+off,.3f,k%2==0?light:pearl,.85f),blow-.09f+.01f*k,.34f,.5f).Lavish=k%2==1;
                }
                Brief(s.Light("Bite",(from+to)*.5f+bite*.75f,2.2f,light,Surface.Starburst,.9f),blow-.02f,.22f,.3f);
                Brief(s.Floor("Splash",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),blow,.42f,.2f);
                s.Lasts(blow+.44f);
            }
            // The bar stays under the name plate: its teeth start at the shoulder and end at the hip.
            // The upright bar of the second rake stands clear of the floor whatever the target's height.
            float shoulder=Math.Min(tall*.7f+.75f,2.1f),hip=Math.Min(tall*.28f+.75f,shoulder-.5f),waist=1.2f;
            Rake("down",hit,SX,-SZ,new(far*.4f,-.4f,shoulder),new(-far*.2f,-.4f,hip));
            Rake("across",hit+.22f,SZ,-SX*far,new(far*1.8f,-.45f,waist),new(far*.25f,-.45f,waist));

            var cling=c.Stage(hit,Places[m]);
            cling.Floor("Wet",new(0,0,.05f),2.6f,Rgb(.01f,.04f,.08f),Surface.Veil,.6f).Blend=Blend.Alpha;
            for(int i=0;i<4;i++){
                var strand=K9Card(cling,$"Strand {i}",new(.32f*(i-1.5f),-.3f,tall*(.9f-.08f*(i%2))),.5f,1.05f,kelp,Surface.Leaf,new Vector3(180,14*(i-1.5f),0));
                strand.StartAt=i<2?.02f:.24f;strand.FadeIn=.1f;strand.Duration=.9f;strand.EndAtDuration=true;strand.FadeOut=.3f;
                strand.Lavish=i==3;
            }
            for(int i=0;i<5;i++){
                var drop=cling.Light($"Drop {i}",new(.3f*(i-2),-.3f,tall*.7f),.45f,pearl,Surface.Spark,.9f);
                Brief(drop,.05f*i,.5f);drop.Travel=-SZ*(tall*.6f);drop.Lavish=i%2==1;
            }
            cling.Lasts(1.15f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,4);
        Quake(c,hit+.22f,.06f,.18f);
        return hit;
    }

    // ── Feral Worgen · Manhunter · game bag (Wind) ───────────────────────────
    // A hunter's game bag drops open beside the target, gulps a swirl of leaves
    // out of it, cinches its drawstring shut and hops back to the worgen.
    float F12Manhunter(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color sack=Rgb(.64f,.42f,.18f),seam=Rgb(.44f,.26f,.1f),jade=Rgb(.14f,.62f,.48f),leaf=Rgb(.72f,.78f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),t0=hit-born;
        c.Beats(formed:born+.28f,act:hit-.22f,settle:hit+.12f,end:hit+1f);
        var dir=K9Dir(c);
        // The bag stands as tall as a unit, so it takes open floor a little further from the target.
        const float big=1.8f;
        var beside=K9Open(Places[c.Marks[0]]-dir*1.7f,1f,-dir);
        var s=c.Stage(born,Vector3.Zero);
        Vector3 rest=W(beside),home=W(c.Source);
        var bag=s.Hub("Bag",rest);
        // It drops in beside the target, gulps, then goes home in three bounds and ends at the worgen's chest.
        // The drop and the bounds stay low so the tall bag keeps under the top edge.
        var path=new List<Vector3>{rest+SZ*.7f,rest,rest};
        var when=new List<float>{0,.22f,t0+.16f};
        for(int hop=0;hop<3;hop++)
            for(int k=1;k<=4;k++){
                float f=k/4f;
                path.Add(rest.Lerp(home,(hop+f)/3f)+SZ*(4*f*(1-f)*.6f+(hop==2?f*.5f:0)));
                when.Add(t0+.16f+.6f*(hop+f)/3f);
            }
        bag.Path.AddRange(path);bag.PathAt.AddRange(when);
        // It shrinks on the way home so it does not cover the worgen when it lands.
        bag.Sizes.AddRange([(0,1),(t0+.16f,1),(t0+.76f,.6f)]);
        Piece B(Piece p){On(p,bag);p.FadeIn=.1f;return p;}
        B(s.Ovoid("Sack",rest+SZ*(.45f*big),SZ,.9f*big,.9f*big,sack,Surface.Plasma));
        B(s.Ovoid("Belly",rest+new Vector3(.05f,0,.3f)*big,SZ,1f*big,.6f*big,seam,Surface.Plasma));
        B(s.Limb("Neck",rest+SZ*(.8f*big),rest+SZ*(1.05f*big),.5f*big,sack,Surface.Plasma));
        B(s.Ovoid("Patch",rest+new Vector3(.3f,.25f,.5f)*big,new(1,.8f,0),.36f*big,.12f*big,leaf,Surface.Plasma));
        var mouth=B(s.Add("Drawstring",Shape.Torus,rest+SZ*(1.05f*big),.5f*big,.5f*big,jade,Surface.Plasma));
        mouth.Thickness=.2f;mouth.Sizes.AddRange([(0,.6f),(.24f,.6f),(.4f,1.7f),(t0-.02f,1.7f),(t0+.08f,.45f)]);
        var gape=B(s.Add("Gape",Shape.Disc,rest+SZ*(1.06f*big),.5f*big,.5f*big,Rgb(.05f,.04f,.03f),Surface.Stud,new Vector3(90,0,0)));
        gape.Sizes.AddRange([(0,.6f),(.24f,.6f),(.4f,1.7f),(t0-.02f,1.7f),(t0+.08f,.3f)]);
        for(int e=-1;e<=1;e+=2){
            B(s.Limb($"Cord {e}",rest+new Vector3(0,.26f*e,1.05f)*big,rest+new Vector3(.12f,.5f*e,.7f)*big,.14f,jade,Surface.Plasma));
            B(s.Ovoid($"Toggle {e}",rest+new Vector3(.12f,.5f*e,.68f)*big,SZ,.3f,.3f,leaf,Surface.Plasma));
        }
        int n=0;
        foreach(int v in c.Marks){
            var from=W(Places[v])+SZ*1.1f;
            var gulp=rest+SZ*(1.1f*big);
            // Big pale leaves that stand out from the grass, in the air from well before the gulp.
            for(int i=0;i<6;i++){
                var lf=s.Add($"Leaf {v}/{i}",Shape.Rect,from,.6f,.85f,i%2==0?leaf:jade,Surface.Leaf,new Vector3(i*40,20,i*70));
                var mid=(from+gulp)*.5f+new Vector3(.7f*MathF.Cos(i*1.1f),.7f*MathF.Sin(i*1.1f),.6f+.2f*(i%3));
                for(int k=0;k<=8;k++){float f=k/8f;lf.Path.Add(from.Lerp(mid,f).Lerp(mid.Lerp(gulp,f),f));}
                lf.Origin=lf.Path[0];
                Brief(lf,t0-.5f+.04f*i+.02f*n,.46f,.6f);lf.GrowTo=.75f;lf.SwingDegrees=500;lf.Lavish=i>3;
            }
            Brief(s.Streak($"Swirl {v}",from,gulp,1.3f,light,.7f,Surface.Helix),t0-.45f,.5f,.5f);
            Brief(s.Light($"Taken {v}",from,2.2f,light,Surface.Starburst,.9f),t0-.02f,.26f,.3f);
            Brief(s.Floor($"Ring {v}",W(Places[v])+SZ*.1f,2.8f,main,Surface.Wave,.8f),t0,.42f,.2f);
            n++;
        }
        Brief(s.Light("Cinch",rest+SZ*(1.05f*big),1.8f,light,Surface.Starburst,.8f),t0+.04f,.2f,.3f);
        Brief(s.Light("Fed",home+SZ*1.2f,2.4f,light,Surface.Starburst,.9f),t0+.74f,.3f,.3f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.5f;
            var lf=s.Add($"Spill {i}",Shape.Rect,home+SZ*1.2f,.5f,.7f,i%2==0?leaf:jade,Surface.Leaf,new Vector3(i*60,30,i*80));
            Brief(lf,t0+.76f+.02f*i,.4f);lf.Travel=new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.5f);lf.SwingDegrees=360;lf.Lavish=true;
        }
        s.Lasts(t0+.98f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,4);
        return hit-.3f;
    }

    // ── Feral Worgen · Fang Rush · burning barn doors (Fire) ─────────────────
    // Two charred barn doors stand shut before the target. The worgen bursts
    // through, one door swings on its hinges and knocks the target's guard away,
    // two blows land in the embers and the doors go down as slag.
    float F12FangRush(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.5f,.13f,.06f),charred=Rgb(.2f,.07f,.05f),slag=Rgb(.08f,.07f,.08f),white=Rgb(1,.92f,.72f),ember=Rgb(1,.45f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),t0=hit-born,burst=t0-.14f;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var sill=new Vector3(-1.15f,0,0);
            Ground(s,sill,2.6f,main,light,false,t0+.85f);
            var rise=K9Rise(s,"Rise",sill,2.9f,.03f,.24f,t0+.48f,.3f);
            for(int side=-1;side<=1;side+=2){
                var post=sill+new Vector3(0,side*1.2f,0);
                var hinge=On(s.Hub($"Hinge {side}",post),rise);
                hinge.Hinge=SZ;
                // The left door swings all the way round into the target. The right one is thrown open.
                float wide=side>0?108:78;
                hinge.Turn.AddRange([(0,0),(burst,0),(burst+.12f,side*wide),(burst+.2f,side*(wide-14)),(burst+.3f,side*wide)]);
                Piece D(Piece p)=>On(p,hinge);
                for(int k=0;k<4;k++){
                    var plank=D(s.Add($"Plank {side}/{k}",Shape.BevelBlock,post+new Vector3(0,-side*(.16f+.29f*k),1.2f),2.3f-.1f*(k%2),.29f,
                        k%2==0?timber:charred,Surface.Plank,new Vector3(0,-90,0)));
                    plank.StartAt=.02f*k;
                }
                for(int k=0;k<2;k++){
                    D(s.Add($"Batten {side}/{k}",Shape.BevelBlock,post+new Vector3(-.17f,-side*.6f,.6f+1.2f*k),1.14f,.16f,slag,Surface.Runestone,new Vector3(0,0,90)));
                    D(s.Limb($"Pin {side}/{k}",post+new Vector3(0,0,.45f+1.2f*k),post+new Vector3(0,0,.85f+1.2f*k),.16f,slag,Surface.Runestone));
                    D(s.Add($"Strap {side}/{k}",Shape.BevelBlock,post+new Vector3(.17f,-side*.3f,.65f+1.2f*k),.6f,.1f,slag,Surface.Runestone,new Vector3(0,0,90)));
                }
                for(int k=0;k<3;k++){
                    var crack=D(s.Streak($"Crack {side}/{k}",post+new Vector3(-.2f,-side*(.2f+.3f*k),.3f+.5f*k),post+new Vector3(-.2f,-side*(.5f+.25f*k),1.3f+.4f*k),.2f,white,.9f));
                    crack.StartAt=.2f+.05f*k;crack.FadeIn=.2f;crack.Lavish=k==2;
                }
                var fire=D(s.Light($"Door fire {side}",post+new Vector3(0,-side*.6f,2.5f),1.5f,ember,Surface.Flame,.9f));
                fire.StartAt=.2f;fire.FlashEvery=.3f;fire.FlashOn=.22f;
            }
            // The guard the swinging door knocks away.
            Brief(s.Add("Guard up",Shape.Disc,new(-.5f,0,1.2f),1.1f,1.1f,light,Surface.Stud,new Vector3(0,0,90),.4f),.2f,Math.Max(.1f,burst-.1f));
            var ward=s.Add("Guard",Shape.Disc,new(-.5f,0,1.2f),1.1f,1.1f,light,Surface.Stud,new Vector3(0,0,90),.6f);
            Arc(ward,new(-.5f,0,1.2f),new(.6f,-2.2f,.3f),1.4f,8);
            Brief(ward,burst+.1f,.4f);ward.SwingDegrees=420;
            Brief(s.Light("Burst",sill+SZ*1.2f,3.4f,white,Surface.Starburst,.95f),burst-.02f,.26f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f;
                var chip=s.Add($"Splinter {i}",Shape.BevelBlock,default,.5f,.1f,i%2==0?timber:charred,Surface.Plank,new Vector3(i*40,30,i*65));
                Arc(chip,sill+SZ*1.2f,new(-.4f+.9f*MathF.Abs(MathF.Cos(a)),1.6f*MathF.Sin(a),.1f),1.2f,8);
                Brief(chip,burst+.01f*i,.5f);chip.SwingDegrees=380;chip.Lavish=i>2;
            }
            for(int b=0;b<2;b++){
                float at=t0+.2f*b;
                Brief(s.Light($"Blow {b}",new(0,0,1.1f),2.8f-.3f*b,white,Surface.Starburst,1),at-.02f,.24f,.3f);
                Brief(s.Floor($"Ember ring {b}",new(0,0,.12f),3.2f,main,Surface.Wave,.85f),at,.42f,.2f).Lavish=b==1;
                for(int i=-1;i<=1;i++)
                    Brief(s.Streak($"Fang {b}/{i}",new(-.8f,.3f*i,b==0?2f:.6f),new(.7f,.3f*i+.1f,b==0?.6f:1.9f),.42f,i==0?white:ember,.95f),at-.02f+.015f*(i+1),.28f,.5f);
            }
            var embers=s.Light("Embers",new(-.4f,0,.5f),2.4f,ember,Surface.Smoke,.4f);
            Brief(embers,burst,.9f);embers.Sparks=(ember,40,2.4f,1.5f);
            Brief(s.Floor("Slag",sill+SZ*.09f,3f,ember,Surface.Fracture,.95f),t0+.4f,.45f,.6f);
            s.Lasts(t0+.85f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*.9f,0,.45f,5);
            Scatter(fx,c.Pal,Up*.3f,0,.8f,34,true);
        }
        Quake(c,hit-.14f,.08f,.2f);Quake(c,hit+.2f,.1f,.2f);
        return hit;
    }

    // ── Feral Worgen · Full Moon · marble wellhead (Light) ───────────────────
    // A round wellhead with a windlass rises before the worgen. A rope of light
    // runs from every foe to the windlass, which turns and winds them in, and a
    // brimming bucket comes up and tips over the worgen.
    float F12FullMoon(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.6f,.57f),vein=Rgb(.5f,.52f,.56f),gold=Rgb(.86f,.64f,.18f),sky=Rgb(.62f,.82f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),t0=hit-born,wind=t0-.5f;
        c.Beats(formed:born+.46f,act:hit-.5f,settle:hit+.15f,end:hit+1.2f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.8f,1.2f,dir);
        const float size=1.2f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,3.2f,main,light,true,t0+1.15f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.9f,.05f,.36f,t0+.74f,.36f);
        Piece R(Piece p)=>On(p,rise);
        for(int course=0;course<2;course++)
            for(int i=0;i<8;i++){
                float a=(i+.5f*course)*MathF.Tau/8;
                var block=R(s.Add($"Stone {course}/{i}",Shape.BevelBlock,new(.82f*MathF.Cos(a),.82f*MathF.Sin(a),.2f+.36f*course),.64f,.36f,
                    (i+course)%2==0?marble:vein,Surface.Masonry,new Vector3(0,0,Mathf.RadToDeg(a)+90)));
                block.StartAt=.02f*i+.06f*course;
            }
        var rim=R(s.Add("Rim",Shape.Torus,new(0,0,.78f),1.75f,1.75f,marble,Surface.Masonry));
        rim.Thickness=.1f;rim.Segments=24;
        R(s.Add("Water",Shape.Disc,new(0,0,.7f),1.5f,1.5f,sky,Surface.Stud,new Vector3(90,0,0),.8f)).StartAt=.3f;
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Post {side}",new(0,side*.9f,.3f),new(0,side*.9f,2.15f),.2f,marble,Surface.Masonry));
            R(s.Ovoid($"Finial {side}",new(0,side*.9f,2.25f),SZ,.3f,.34f,gold,Surface.Bronze));
        }
        // The windlass turns about the line between the posts.
        var axle=R(s.Hub("Windlass",new(0,0,1.85f)));
        axle.Hinge=SY;axle.Turn.AddRange([(0,0),(wind,0),(wind+.2f,220),(t0,1000),(t0+.14f,1080)]);
        On(s.Limb("Drum",new(0,-.78f,1.85f),new(0,.78f,1.85f),.34f,gold,Surface.Bronze),axle);
        for(int k=0;k<3;k++){
            var coil=On(s.Add($"Coil {k}",Shape.Torus,new(0,.2f*(k-1),1.85f),.44f,.44f,sky,Surface.Plasma,new Vector3(90,0,0)),axle);
            coil.Thickness=.25f;coil.Segments=12;
        }
        On(s.Limb("Crank",new(0,1f,1.85f),new(.4f,1f,1.85f),.1f,gold,Surface.Bronze),axle);
        On(s.Limb("Grip",new(.4f,1f,1.85f),new(.4f,1.32f,1.85f),.12f,gold,Surface.Bronze),axle);
        for(int q=0;q<4;q++){
            float a=q*MathF.Tau/4;
            On(s.Limb($"Spoke {q}",new(0,-.98f,1.85f),new(.36f*MathF.Cos(a),-.98f,1.85f+.36f*MathF.Sin(a)),.07f,gold,Surface.Bronze),axle).Lavish=q%2==1;
        }
        // The bucket comes up the well as the ropes wind in, swings out toward the worgen and tips.
        var hang=new Vector3(0,0,.9f);
        var pail=R(s.Hub("Bucket",hang));
        pail.Path.AddRange([new(0,0,.2f),new(0,0,.2f),new(0,0,1.45f),new(-1.1f,0,2f),new(-1.1f,0,2f)]);
        pail.PathAt.AddRange([0,wind,t0,t0+.3f,t0+.8f]);
        pail.Hinge=SY;pail.Turn.AddRange([(0,0),(t0+.22f,0),(t0+.42f,-115),(t0+.7f,-115)]);
        On(s.Add("Pail",Shape.Cylinder,hang,.62f,.56f,marble,Surface.Masonry),pail);
        for(int k=-1;k<=1;k+=2){
            var hoop=On(s.Add($"Hoop {k}",Shape.Torus,hang+SZ*(.18f*k),.66f,.66f,gold,Surface.Bronze),pail);
            hoop.Thickness=.08f;hoop.Segments=16;
        }
        var bail=On(s.Add("Bail",Shape.Torus,hang+SZ*.36f,.56f,.56f,gold,Surface.Bronze,new Vector3(90,0,0)),pail);
        bail.Thickness=.07f;
        On(s.Add("Brim",Shape.Disc,hang+SZ*.29f,.56f,.56f,sky,Surface.Stud,new Vector3(90,0,0),.9f),pail);
        On(s.Light("Brim light",hang+SZ*.35f,1.3f,sky,Surface.Corona,.7f),pail).StartAt=wind;
        Brief(s.Light("Moon glint",new(0,0,.9f),3f,sky,Surface.Corona,.7f),wind,.7f,.4f);
        Brief(s.Streak("Pour",new(-1.25f,0,2.05f),new(-1.5f,0,.7f),.7f,sky,.9f),t0+.4f,.5f,.5f);
        Brief(s.Light("Moonwater",new(-1.5f,0,1f),2.6f,sky.Lerp(Colors.White,.3f),Surface.Starburst,.85f),t0+.5f,.4f,.4f);
        Brief(s.Floor("Blessing",new(-1.5f,0,.1f),2.6f,gold,Surface.Wave,.8f),t0+.5f,.5f,.2f);
        s.Lasts(t0+1.12f);

        var ropes=c.Stage(born,Vector3.Zero);
        var drum=W(seat)+SZ*(1.85f*size);
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.1f;
            var rope=ropes.Streak($"Rope {m}",chest,drum,.3f,sky,.85f,Surface.Helix);
            Brief(rope,wind+.04f*n,t0-wind+.1f);rope.FadeIn=.15f;
            for(int k=0;k<3;k++){
                var mote=ropes.Light($"Light {m}/{k}",chest,.8f,k==1?gold:sky,Surface.Spark,.95f);
                mote.Path.AddRange([chest,drum]);
                Brief(mote,wind+.1f+.12f*k+.03f*n,.3f,.7f);mote.Lavish=k==2;
            }
            Brief(ropes.Light($"Drawn {m}",chest,2.4f,light,Surface.Starburst,.95f),t0-.02f,.3f,.3f);
            Brief(ropes.Floor($"Pale ring {m}",W(Places[m])+SZ*.1f,3f,main,Surface.Wave,.8f),t0,.45f,.15f).Lavish=true;
            n++;
        }
        ropes.Lasts(t0+.5f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,5);
        return hit-.55f;
    }

    // ── Wind Spirit · Seed Puff · dandelion clock ────────────────────────────
    // A seed head forms in the spirit's hand. One puff blows a single barbed
    // seed spinning into the target and the bare stalk fades.
    float F13SeedPuff(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color fluff=Rgb(.6f,.6f,.55f),gold=Rgb(.85f,.68f,.2f),green=Rgb(.3f,.56f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),t0=hit-born,puff=t0-.3f;
        c.Beats(formed:born+.2f,act:hit-.3f,settle:hit+.06f,end:hit+.6f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var head=W(c.Source+dir*.6f)+SZ*1.45f;
        var blow=W(dir);
        var stalk=s.Limb("Stalk",head-SZ*.55f,head,.06f,green,Surface.Bark);
        Brief(stalk,0,puff+.4f);stalk.FadeIn=.1f;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;
            var bract=s.Limb($"Bract {i}",head-SZ*.04f,head+new Vector3(.1f*MathF.Cos(a),.1f*MathF.Sin(a),-.16f),.07f,green,Surface.Bark,kind:Shape.Cone);
            Brief(bract,.02f,puff+.38f);bract.FadeIn=.1f;
        }
        Brief(s.Ovoid("Seed head",head,SZ,.17f,.17f,gold,Surface.Plasma),.04f,puff+.36f).FadeIn=.08f;
        for(int i=0;i<12;i++){
            float a=i*2.399963f,lift=-.6f+1.2f*((i*7)%12)/11f,flat=MathF.Sqrt(1-lift*lift),start=.05f+.012f*i;
            var spoke=new Vector3(MathF.Cos(a)*flat,MathF.Sin(a)*flat,lift);
            var tip=head+spoke*.3f;
            var stem=s.Limb($"Filament {i}",head,tip,.025f,fluff,Surface.Ivory);
            Brief(stem,start,Math.Max(.05f,puff+.02f-start));stem.FadeOut=.05f;stem.Lavish=i%3==2;
            var tuft=s.Light($"Tuft {i}",tip,.26f,fluff,Surface.Starburst,.9f);
            tuft.Path.AddRange([tip,tip,tip+blow*(.9f+.1f*(i%4))+spoke*.5f+SZ*.3f]);
            tuft.PathAt.AddRange([0,Math.Max(.02f,puff-.04f-start),puff+.5f-start]);
            tuft.StartAt=start;tuft.Duration=puff+.5f-start;tuft.EndAtDuration=true;tuft.FadeOut=.25f;tuft.Lavish=i%3==2;
        }
        Brief(s.Streak("Breath",head-blow*.5f,head+blow*.9f,.6f,light,.5f),puff-.03f,.26f,.5f).Lavish=true;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.1f;
            float flight=Math.Max(.1f,t0-puff);
            var seed=s.Limb($"Seed {m}",head,head+(chest-head).Normalized()*.3f,.1f,gold,Surface.Plasma,kind:Shape.Cone);
            seed.Path.AddRange([head,chest]);seed.StartAt=puff;seed.Duration=flight;seed.EndAtDuration=true;seed.FadeOut=0;
            var pappus=s.Light($"Pappus {m}",head,.6f,fluff,Surface.Starburst,.95f);
            pappus.Path.AddRange([head,chest]);pappus.StartAt=puff;pappus.Duration=flight;pappus.EndAtDuration=true;pappus.FadeOut=0;
            pappus.SpinDegreesPerSecond=700;
            Brief(s.Light($"Prick {m}",chest,1.8f,light,Surface.Starburst,.95f),t0-.02f,.2f,.3f);
            Brief(s.Floor($"Ring {m}",W(Places[m])+SZ*.1f,2.2f,main,Surface.Wave,.8f),t0,.36f,.2f);
            for(int i=0;i<4;i++){
                var mote=s.Light($"Fluff {m}/{i}",chest+new Vector3(.2f*(i-1.5f),.15f*(i%2),0),.24f,fluff,Surface.Starburst,.85f);
                Brief(mote,t0+.03f*i,.42f);mote.Travel=new Vector3(.2f*(i-1.5f),0,.7f);mote.Lavish=i>0;
            }
        }
        s.Lasts(t0+.5f);
        return hit-.34f;
    }

    // ── Wind Spirit · Healing Breeze · glass wind chime ──────────────────────
    // A chime of glass tubes hangs over the party. A breeze rings it tube by
    // tube and each note drops a soft ring down over every ally.
    float F13HealingBreeze(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.34f,.7f,.56f),silver=Rgb(.6f,.62f,.67f),rose=Rgb(.82f,.4f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),t0=hit-born,ring=t0-.45f;
        c.Beats(formed:born+.3f,act:hit-.45f,settle:hit+.1f,end:hit+1f);
        var dir=c.Facing.Normalized();
        var over=K9Open(c.Centre+new Vector3(0,0,-.9f),.8f,new Vector3(0,0,-1));
        var s=c.Stage(born,over,Heading(dir));
        var glow=s.Floor("Breeze ring",new(0,0,.07f),3f,main*.6f,Surface.Corona,.6f);
        glow.FadeIn=.2f;glow.SpinDegreesPerSecond=30;
        var hang=s.Hub("Hang",new(0,0,3.3f));
        hang.Path.AddRange([new(0,0,4.6f),new(0,0,3.3f)]);hang.PathAt.AddRange([0,.26f]);
        Piece H(Piece p){On(p,hang);p.FadeIn=.12f;return p;}
        var top=H(s.Add("Crown",Shape.Torus,new(0,0,3.3f),1f,1f,silver,Surface.Bronze));
        top.Thickness=.07f;top.Segments=20;
        H(s.Limb("Cord",new(0,0,3.3f),new(0,0,3.9f),.03f,silver,Surface.Ivory));
        H(s.Add("Loop",Shape.Torus,new(0,0,3.95f),.2f,.2f,silver,Surface.Bronze,new Vector3(90,0,0))).Thickness=.2f;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f,len=.7f+.1f*i,note=ring+.07f*i;
            var topAt=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),3.25f);
            // Each tube hangs from the crown and swings outward when it is rung.
            var tube=H(s.Hub($"Tube {i}",topAt));
            tube.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            tube.Turn.AddRange([(0,0),(note,0),(note+.07f,20),(note+.18f,-12),(note+.3f,6),(note+.42f,0)]);
            var pipe=On(s.Limb($"Glass {i}",topAt-SZ*.12f,topAt-SZ*(.12f+len),.11f,glass,Surface.Plasma),tube);
            pipe.FadeIn=.12f;pipe.StartAt=.03f*i;
            On(s.Limb($"Thread {i}",topAt,topAt-SZ*.12f,.02f,silver,Surface.Ivory),tube).FadeIn=.12f;
            var gleam=On(s.Streak($"Gleam {i}",topAt-SZ*(.12f+len),topAt-SZ*.12f,.2f,light,.5f),tube);
            gleam.StartAt=note;gleam.Duration=.4f;gleam.EndAtDuration=true;gleam.FadeOut=.25f;gleam.Lavish=i%2==1;
            Brief(s.Light($"Note {i}",topAt-SZ*(.2f+len),.9f,light,Surface.Starburst,.9f),note,.24f,.4f);
        }
        H(s.Limb("Clapper cord",new(0,0,3.3f),new(0,0,2.75f),.02f,silver,Surface.Ivory));
        H(s.Ovoid("Clapper",new(0,0,2.7f),SZ,.22f,.1f,silver,Surface.Bronze));
        var sway=H(s.Hub("Sway",new(0,0,2.65f)));
        sway.Hinge=SY;sway.Turn.AddRange([(0,-8),(.35f,16),(.7f,-12),(1.05f,14),(1.4f,-8),(1.8f,6)]);
        On(K9Card(s,"Ribbon",new(0,0,2.65f),.2f,.8f,rose,Surface.Silk,new Vector3(180,0,0)),sway).FadeIn=.12f;
        On(s.Ovoid("Bead",new(0,0,2.62f),SZ,.11f,.11f,rose,Surface.Plasma),sway).FadeIn=.12f;
        s.Lasts(t0+.9f);
        foreach(int m in c.Marks){
            var mend=c.Stage(hit-.3f,Places[m]);
            for(int i=0;i<3;i++){
                var fall=mend.Add($"Note ring {i}",Shape.Torus,new(0,0,2.9f),1f,1f,i==1?light:glass,Surface.Plain,default,.5f);
                fall.Thickness=.06f;fall.Segments=24;
                fall.Path.AddRange([new(0,0,2.9f),new(0,0,.3f)]);
                Brief(fall,.09f*i,.4f,.5f);fall.GrowTo=1.7f;fall.Lavish=i==2;
            }
            Brief(mend.Floor("Pool",new(0,0,.08f),2.6f,main,Surface.Wave,.85f),.3f,.6f,.2f);
            Brief(mend.Light("Mended",new(0,0,1.2f),2.3f,light,Surface.Starburst,.8f),.28f,.4f,.4f);
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var mote=mend.Light($"Chime mote {i}",new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.3f),.36f,i%2==0?glass:rose,Surface.Spark,.9f);
                Brief(mote,.3f+.05f*i,.6f);mote.Travel=SZ*(1.6f+.2f*(i%3));mote.Lavish=i>2;
            }
            mend.Lasts(1.2f);
        }
        return hit-.5f;
    }

    // ── Wind Spirit · Clear Skies · cloud gate ───────────────────────────────
    // A lid of grey cloud hangs low over the party, splits down the middle and
    // rolls apart. A sun disc behind it sheds a beam on each ally and flecks of
    // murk rise off them into the gap.
    float F13ClearSkies(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cloud=Rgb(.56f,.57f,.6f),under=Rgb(.36f,.38f,.44f),gold=Rgb(.95f,.72f,.2f),blue=Rgb(.35f,.62f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),t0=hit-born,split=t0-.45f;
        c.Beats(formed:born+.32f,act:hit-.45f,settle:hit+.1f,end:hit+1f);
        var dir=c.Facing.Normalized();
        float reach=Math.Clamp(c.Spread,2.2f,3.4f);
        const float high=3.1f;
        var s=c.Stage(born,c.Centre,Heading(dir));
        var gap=s.Add("Sky",Shape.Disc,new(0,0,high+.05f),reach*1.5f,2.4f,blue,Surface.Stud,new Vector3(90,0,0),.55f);
        gap.StartAt=split;gap.FadeIn=.3f;
        var sun=s.Ovoid("Sun",new(0,0,high+.55f),SZ,1.2f,.22f,gold,Surface.Mint);
        sun.StartAt=split+.05f;sun.FadeIn=.2f;
        var halo=s.Light("Halo",new(0,0,high+.55f),3f,gold,Surface.Corona,.75f);
        halo.StartAt=split+.05f;halo.FadeIn=.25f;
        var rays=s.Light("Rays",new(0,0,high+.55f),4.2f,gold,Surface.Sundial,.5f);
        rays.StartAt=split+.1f;rays.FadeIn=.3f;rays.SpinDegreesPerSecond=40;rays.Lavish=true;
        for(int side=-1;side<=1;side+=2){
            var seatAt=new Vector3(0,side*.6f,high);
            var half=s.Hub($"Half {side}",seatAt);
            half.Path.AddRange([seatAt+SZ*1.4f,seatAt,seatAt,new(0,side*2.5f,high+.2f),new(0,side*2.9f,high+.3f)]);
            half.PathAt.AddRange([0,.28f,split,split+.38f,t0+.7f]);
            half.Hinge=SX;half.Turn.AddRange([(0,0),(split,0),(split+.4f,-side*70)]);
            // Soft see-through puffs that face the view, so the party shows through the lid.
            for(int i=0;i<5;i++){
                float x=(i-2)*reach*.36f;
                // Big overlapping puffs: at half this size the lid filmed as two small lumps.
                var puff=On(s.Add($"Cloud {side}/{i}",Shape.Disc,new(x,side*(.6f+.1f*(i%2)),high+.1f+.12f*(i%3)),Math.Max(1.7f,reach*.8f),1.7f-.15f*(i%2),
                    i%2==0?cloud:under,Surface.Smoke,default,.6f),half);
                puff.Facing=Facing.FaceCamera;puff.Blend=Blend.Alpha;
                puff.StartAt=.03f*i;puff.FadeIn=.15f;
                var soft=On(s.Light($"Mist {side}/{i}",new(x,side*.9f,high),1.5f,under,Surface.Smoke,.3f),half);
                soft.Blend=Blend.Alpha;soft.FadeIn=.15f;soft.Lavish=i%2==1;
            }
        }
        Brief(s.Light("Break",new(0,0,high),3.4f,light,Surface.Starburst,.8f),split,.3f,.3f);
        s.Lasts(t0+.85f);

        var air=c.Stage(born,Vector3.Zero);
        var sunAt=W(c.Centre)+SZ*(high+.55f);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var beam=air.Streak($"Beam {m}",sunAt,feet+SZ*.3f,1.1f,gold,.6f);
            Brief(beam,split+.2f+.03f*n,t0-split+.45f);beam.FadeIn=.15f;
            for(int i=0;i<4;i++){
                var murk=air.Light($"Murk {m}/{i}",feet+SZ*1f,.5f,Rgb(.12f,.1f,.15f),Surface.Smoke,.7f);
                murk.Blend=Blend.Alpha;
                murk.Path.AddRange([feet+new Vector3(.3f*MathF.Cos(i*1.7f),.3f*MathF.Sin(i*1.7f),.9f+.2f*i),sunAt-SZ*.6f]);
                murk.Origin=murk.Path[0];
                Brief(murk,t0-.05f+.06f*i,.5f);murk.GrowTo=.4f;murk.Lavish=i>1;
            }
            var clean=c.Stage(hit,Places[m]);
            Brief(clean.Floor("Sunlit",new(0,0,.08f),2.6f,gold,Surface.Corona,.7f),0,.7f,.4f);
            Brief(clean.Floor("Ring",new(0,0,.1f),3f,main,Surface.Wave,.8f),0,.45f,.2f).Lavish=true;
            Brief(clean.Light("Cleansed",new(0,0,1.2f),2.3f,light,Surface.Starburst,.8f),0,.36f,.4f);
            clean.Lasts(.8f);
            n++;
        }
        air.Lasts(t0+.75f);
        return hit-.5f;
    }

    // ── Wind Spirit · Fair Wind · leaf kite (Wind) ───────────────────────────
    // A great box kite climbs upstage of the party, swoops low over the allies
    // and drags its long tail across each of them in turn.
    float F13FairWind(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color sail=Rgb(.3f,.62f,.22f),rib=Rgb(.6f,.52f,.3f),jade=Rgb(.1f,.58f,.44f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),t0=hit-born;
        c.Beats(formed:born+.35f,act:hit-.4f,settle:hit+.12f,end:hit+.95f);
        var dir=c.Facing.Normalized();
        var s=c.Stage(born,Vector3.Zero);
        var order=c.Marks.OrderBy(unit=>Places[unit].Dot(dir)).ToArray();
        // The flight: up from upstage of the party, a hold, low over every ally, then away over the enemy side.
        var up=W(c.Centre+new Vector3(-.8f,0,-2.4f));
        var path=new List<Vector3>{up+SZ*.4f,up+SZ*3.5f,up+SZ*3.5f};
        var when=new List<float>{0,.34f,t0-.42f};
        var pass=new float[order.Length];
        for(int i=0;i<order.Length;i++){
            pass[i]=t0-.3f+.34f*(i+.5f)/order.Length;
            path.Add(W(Places[order[i]])+SZ*2.15f);when.Add(pass[i]);
        }
        path.Add(W(c.Centre+dir*3f)+SZ*3.9f);when.Add(t0+.45f);
        var o=path[0];
        var kite=s.Hub("Kite",o);
        kite.Facing=Facing.Custom;kite.Euler=new Vector3(0,0,Mathf.RadToDeg(Heading(dir)));
        kite.Path.AddRange(path);kite.PathAt.AddRange(when);
        Piece K(Piece p){On(p,kite);p.FadeIn=.12f;return p;}
        for(int e=-1;e<=1;e+=2){
            K(s.Add($"Cell {e}",Shape.BevelBlock,o+SX*(.55f*e),.5f,.8f,sail,Surface.Plasma));
            K(s.Add($"Trim {e}",Shape.BevelBlock,o+SX*(.86f*e),.08f,.86f,jade,Surface.Plasma));
        }
        for(int q=0;q<4;q++){
            var corner=new Vector3(0,q%2==0?.42f:-.42f,q<2?.42f:-.42f);
            K(s.Limb($"Rib {q}",o+corner-SX*.95f,o+corner+SX*.95f,.06f,rib,Surface.Bark));
        }
        K(s.Limb("Spar",o-SX*1f,o+SX*1.1f,.05f,rib,Surface.Bark));
        K(s.Limb("Line",o-SZ*.4f,o+new Vector3(-.9f,0,-1.9f),.025f,rib,Surface.Ivory));
        // The tail follows the same flight a little later and lower, so it drags over the allies.
        var along=W(dir);
        for(int k=0;k<8;k++){
            var bow=s.Ovoid($"Tail {k}",o,along,.16f,.42f-.02f*k,k%2==0?jade:sail,Surface.Plasma);
            float lag=.05f*(k+1);
            foreach(var point in path)bow.Path.Add(point-SZ*(.3f+.13f*k));
            foreach(float moment in when)bow.PathAt.Add(moment+lag);
            bow.Origin=bow.Path[0];bow.FadeIn=.12f;bow.Lavish=k%2==1;
        }
        s.Lasts(t0+.5f);
        for(int i=0;i<order.Length;i++){
            var lift=c.Stage(born+pass[i],Places[order[i]],Heading(dir));
            Brief(lift.Streak("Gust",new(-1.4f,0,1.5f),new(1.4f,0,1.7f),1f,light,.7f,Surface.Slipstream),0,.34f,.5f);
            Brief(lift.Floor("Lift ring",new(0,0,.09f),2.8f,main,Surface.Wave,.85f),.04f,.5f,.2f);
            Brief(lift.Light("Fair wind",new(0,0,1.2f),2.2f,light,Surface.Starburst,.75f),.04f,.34f,.4f);
            for(int k=0;k<5;k++){
                float a=k*2.399963f;
                var lf=lift.Add($"Leaf {k}",Shape.Rect,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.3f,.44f,k%2==0?sail:jade,Surface.Leaf,new Vector3(k*50,20,k*70));
                Brief(lf,.03f*k,.6f);lf.Travel=new Vector3(.8f,0,1.7f+.2f*(k%3));lf.SwingDegrees=400;lf.Lavish=k>2;
            }
            lift.Lasts(.75f);
        }
        return hit-.45f;
    }

    // ── Wind Spirit · Zephyr Hymn · aeolian harp ─────────────────────────────
    // A tall harp with no player rises upstage of the party. A breeze strums its
    // strings from low to high. Each string sends a note to one ally and leaves
    // dew on them.
    float F13ZephyrHymn(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.44f,.6f,.42f),deep=Rgb(.3f,.44f,.32f),silver=Rgb(.62f,.64f,.69f),rose=Rgb(.84f,.5f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),t0=hit-born,strum=t0-.75f;
        c.Beats(formed:born+.46f,act:hit-.75f,settle:hit+.15f,end:hit+1.2f);
        var dir=c.Facing.Normalized();
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.6f),1.2f,new Vector3(0,0,-1));
        const float size=1.12f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,3.2f,main,light,true,t0+1.15f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.7f,.05f,.38f,t0+.7f,.36f);
        Piece R(Piece p)=>On(p,rise);
        // The pillar stands at the front, the sound box slants from its foot up to the back and the neck closes the top.
        Vector3 foot=new(.85f,0,.25f),crown=new(.85f,0,3.3f),heel=new(-.95f,0,2.45f);
        var arch=(crown+heel)*.5f+SZ*.3f;
        R(s.Add("Base",Shape.Cylinder,new(.2f,0,.14f),1.5f,.28f,deep,Surface.Bark)).Segments=10;
        R(s.Limb("Pillar",foot,crown,.2f,wood,Surface.Bark));
        R(s.Limb("Sound box",foot-SX*.15f,heel,.4f,wood,Surface.Bark));
        R(s.Limb("Neck front",crown,arch,.2f,deep,Surface.Bark));
        R(s.Limb("Neck back",arch,heel,.2f,deep,Surface.Bark));
        R(s.Ovoid("Knuckle",arch,SY,.26f,.26f,deep,Surface.Bark));
        R(s.Ovoid("Finial",crown+SZ*.2f,SZ,.32f,.4f,rose,Surface.Bronze));
        var scroll=R(s.Add("Scroll",Shape.Torus,heel+new Vector3(-.1f,0,.1f),.5f,.5f,rose,Surface.Bronze,new Vector3(90,0,0)));
        scroll.Thickness=.3f;
        R(s.Ovoid("Shoe",foot-SZ*.05f,SZ,.4f,.2f,rose,Surface.Bronze));
        var air=c.Stage(born,Vector3.Zero);
        int count=9,allies=c.Marks.Length;
        for(int i=0;i<count;i++){
            float x=.7f-1.4f*(i+.5f)/count,u=(.85f-x)/1.8f,note=strum+.068f*i;
            float topZ=Mathf.Lerp(3.3f,2.45f,u)+.3f*(1-MathF.Abs(2*u-1))-.08f,lowZ=Mathf.Lerp(.25f,2.45f,(.7f-x)/1.65f)+.15f;
            Vector3 low=new(x,0,lowZ),high=new(x,0,topZ);
            var wire=R(s.Limb($"String {i}",low,high,.035f,silver,Surface.Ivory));
            wire.StartAt=.3f+.02f*i;
            // A plucked string shivers for half a second.
            wire.Animate=(p,t)=>{
                float since=t+p.StartAt-note;
                if(since>0&&since<.5f)p.Node.Position+=SY*(.05f*MathF.Sin(since*70)*(1-since*2));
            };
            Brief(R(s.Streak($"Pluck {i}",low,high,.22f,light,.85f)),note,.3f,.6f).Lavish=i%2==1;
            var ripple=s.Add($"Ripple {i}",Shape.Torus,(low+high)*.5f,.5f,.5f,i%2==0?light:main,Surface.Plain,new Vector3(90,0,0),.45f);
            ripple.Thickness=.05f;ripple.Segments=24;Brief(ripple,note,.5f,.4f);ripple.GrowTo=3.2f;ripple.Lavish=i%3!=0;
            var from=W(seat+dir*(x*size)+Vector3.Up*((lowZ+topZ)*.5f*size));
            var to=W(Places[c.Marks[i%allies]])+SZ*1.2f;
            var mote=air.Light($"Air {i}",from,.7f,i%2==0?light:rose,Surface.Spark,.95f);
            Arc(mote,from,to,1f,10);Brief(mote,note+.04f,.32f,.6f);mote.Lavish=i>=allies&&i%2==1;
        }
        air.Lasts(t0+.4f);
        s.Lasts(t0+1.12f);
        foreach(int m in c.Marks){
            var dew=c.Stage(hit-.1f,Places[m]);
            Brief(dew.Floor("Pool",new(0,0,.08f),2.8f,main,Surface.Wave,.85f),.1f,.7f,.2f);
            Brief(dew.Floor("Second ripple",new(0,0,.1f),3.4f,light,Surface.Wave,.6f),.3f,.6f,.2f).Lavish=true;
            Brief(dew.Light("Renewed",new(0,0,1.2f),2.4f,light,Surface.Starburst,.8f),.1f,.4f,.4f);
            for(int i=0;i<7;i++){
                float a=i*2.399963f,r=.3f+.08f*(i%4);
                var top=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),2.3f+.1f*(i%3));
                var drop=dew.Ovoid($"Dew {i}",top,SZ,.1f,.14f,silver,Surface.Plasma);
                drop.Path.AddRange([top,top with{Z=.9f+.12f*(i%4)}]);drop.PathAt.AddRange([0,.3f]);
                drop.StartAt=.03f*i;drop.Duration=.9f;drop.EndAtDuration=true;drop.FadeIn=.06f;drop.FadeOut=.25f;drop.Lavish=i>3;
            }
            dew.Lasts(1.15f);
        }
        return hit-.8f;
    }

    // ── Wind Spirit · Quiet Eye · storm ring (Dark) ──────────────────────────
    // A wall of dark spinning cloud bands rises ring upon ring around the party
    // and leans over it. Inside the air is still, a calm disc glows on the floor
    // and sparks glance off the outside of the wall.
    float F13QuietEye(Casting c,float opacity=1)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color storm=Rgb(.10f,.11f,.38f),pitch=Rgb(.06f,.05f,.09f),wine=Rgb(.68f,.16f,.66f),calm=Rgb(.42f,.95f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),t0=hit-born;
        c.Beats(formed:born+.72f,act:hit-.2f,settle:hit+.15f,end:hit+1.15f);
        // The ring is only as wide as the party needs and stands upstage of it, so its near side passes just
        // below the nearest ally's feet and stays on screen.
        float size=Math.Clamp((c.Spread-1.1f)/2.65f,.7f,1);
        float nearest=c.Marks.Max(ally=>Places[ally].Z);
        var seat=c.Centre+new Vector3(0,0,c.Who.Enemy?0:-Math.Max(0,c.Centre.Z+2.65f*size-nearest-.45f));
        var s=c.Stage(born,seat,0,size);
        if(opacity<1){
            // Align the long axis to the front rank, so even the low wall
            // passes beyond the outside allies instead of through them.
            var span=Places[c.Marks[^1]]-Places[c.Marks[0]];
            var line=span.LengthSquared()>.01f?span.Normalized():Vector3.Right;
            s.Position=c.Centre;
            s.Basis=new Basis(line,Vector3.Up,line.Cross(Vector3.Up))
                *Basis.FromScale(new(Math.Max(1,(span.Length()*.5f+1.571f)/2.37f),1,.876f));
        }
        s.Floor("Hush",new(0,0,.04f),6f,Rgb(.02f,.01f,.04f),Surface.Veil,.65f).Blend=Blend.Alpha;
        var eye=s.Floor("Calm",new(0,0,.07f),4.4f,calm*.55f,Surface.Stud,.45f);
        eye.FadeIn=.3f;eye.Sizes.AddRange([(0,.4f),(.5f,1),(t0-.1f,1),(t0,1.18f),(t0+.3f,1)]);
        var iris=s.Floor("Calm ring",new(0,0,.09f),4.8f,calm,Surface.Corona,.7f);
        iris.FadeIn=.3f;iris.SpinDegreesPerSecond=-20;
        Brief(s.Floor("First gust",new(0,0,.1f),6.2f,main,Surface.Wave,.8f),0,.5f,.3f);
        float[] heights=[.45f,1.1f,1.75f,2.4f],radii=[2.65f,2.55f,2.3f,1.9f];
        for(int k=0;k<4;k++){
            float z=heights[k],r=radii[k],start=.13f*k,rate=(k%2==0?1:-1)*(1.6f+.3f*k),clench=t0-start;
            var band=s.Hub($"Band {k}",new(0,0,z));
            band.StartAt=start;
            band.Path.AddRange([new(0,0,z-1.1f),new(0,0,z),new(0,0,z),new(0,0,z-1.3f)]);
            band.PathAt.AddRange([0,.3f,t0+.62f-start,t0+.98f-start]);
            // Each band turns about the party and the whole wall clenches inward on the hit.
            band.Animate=(p,t)=>{
                float squeeze=1-.1f*Mathf.SmoothStep(clench-.2f,clench,t)*(1-Mathf.SmoothStep(clench+.1f,clench+.45f,t));
                p.Node.Basis=new Basis(SZ,rate*t).Scaled(Vector3.One*squeeze);
            };
            Piece B(Piece p){On(p,band);p.FadeIn=.16f;return p;}
            // The bands blend see-through so the party shows inside the wall.
            Piece Sheer(Piece p,float alpha){p.Blend=Blend.Alpha;p.Alpha=alpha*opacity;p.FadeOut=.3f;return p;}
            var hoop=Sheer(B(s.Add($"Hoop {k}",Shape.Torus,new(0,0,z),2*r,2*r,storm,Surface.Plasma)),.3f);
            hoop.Thickness=.06f;hoop.Segments=32;
            var seam=Sheer(B(s.Add($"Seam {k}",Shape.Torus,new(0,0,z+.22f),2*r-.1f,2*r-.1f,wine,Surface.Plasma)),.4f);
            seam.Thickness=.05f;seam.Segments=32;seam.Lavish=k%2==1;
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+k*.7f;
                var at=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z+.05f*(i%2));
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var puff=Sheer(B(s.Ovoid($"Cloud {k}/{i}",at,tangent,.5f,1.25f,i%2==0?storm:pitch,Surface.Plasma)),.36f);
                puff.Lavish=i%2==1&&k%2==1;
                if(i%2!=0)continue;
                var streak=B(s.Streak($"Wine {k}/{i}",at-tangent*.8f+SZ*.2f,at+tangent*.8f+SZ*.2f,.3f,wine,.6f*opacity));
                streak.Lavish=k%2==0;
            }
        }
        for(int i=0;i<7;i++){
            float a=i*2.399963f;
            var at=new Vector3(2.95f*MathF.Cos(a),2.95f*MathF.Sin(a),.7f+.45f*(i%4));
            Brief(s.Light($"Glance {i}",at,1f,i%2==0?wine.Lerp(Colors.White,.5f):calm,Surface.Starburst,.95f),t0-.1f+.07f*i,.16f,.4f).Lavish=i>3;
            Brief(s.Streak($"Glance streak {i}",at*1.35f,at,.24f,light,.8f),t0-.14f+.07f*i,.14f,.5f).Lavish=i>3;
        }
        s.Lasts(t0+1.05f);
        foreach(int m in c.Marks){
            var still=c.Stage(hit,Places[m]);
            Brief(still.Floor("Still disc",new(0,0,.1f),2.2f,calm,Surface.Stud,.4f),0,.8f,.5f);
            Brief(still.Light("Sheltered",new(0,0,1.2f),2.2f,calm.Lerp(Colors.White,.3f),Surface.Starburst,.7f),0,.36f,.4f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var mote=still.Light($"Calm mote {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.36f,calm,Surface.Spark,.9f);
                Brief(mote,.05f*i,.6f);mote.Travel=SZ*1.6f;mote.Lavish=i>1;
            }
            still.Lasts(.9f);
        }
        return hit-.5f;
    }

    // ── Felhound Keeper · Leash Crack · chain leash ──────────────────────────
    // A chain leash with a hooked clasp lashes out from the keeper's hand,
    // cracks on the target and leaves a brand where it struck.
    float F14LeashCrack(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.12f,.12f,.16f),fel=Rgb(.45f,.95f,.3f),hide=Rgb(.42f,.1f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),t0=hit-born;
        c.Beats(formed:born+.1f,act:born+.12f,settle:hit+.06f,end:hit+.6f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(c.Source+dir*.5f)+SZ*1.3f;
        var aim=W(dir);
        Brief(s.Limb("Strap",hand-aim*.32f,hand,.1f,hide,Surface.Plasma),0,t0+.32f);
        var loop=s.Add("Loop",Shape.Torus,hand-aim*.4f,.26f,.26f,hide,Surface.Plasma,new Vector3(90,0,0));
        loop.Thickness=.25f;Brief(loop,0,t0+.32f);
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.1f;
            var line=(chest-hand).Normalized();
            const int links=9;
            // Each link runs out to its place along the lash, pulls straight on the crack and is drawn back in.
            for(int k=0;k<links;k++){
                float f=(k+1f)/(links+1);
                var slack=hand.Lerp(chest,f)+SZ*(.35f*MathF.Sin(f*MathF.PI));
                var link=s.Add($"Link {m}/{k}",Shape.Torus,hand,.2f,.2f,iron,Surface.Runestone,k%2==0?new Vector3(90,0,0):new Vector3(0,90,0));
                link.Thickness=.3f;link.Segments=8;
                link.Path.AddRange([hand,slack,hand.Lerp(chest,f),hand]);link.PathAt.AddRange([0,f*t0,t0+.04f,t0+.3f]);
                link.Duration=t0+.32f;link.EndAtDuration=true;link.FadeOut=.06f;link.Lavish=k%3==1;
            }
            Piece Tip(Piece p){
                p.Path.AddRange([hand,chest,chest,hand]);p.PathAt.AddRange([0,t0,t0+.04f,t0+.3f]);
                p.Duration=t0+.32f;p.EndAtDuration=true;p.FadeOut=.06f;
                return p;
            }
            Tip(s.Limb($"Hook {m}",hand,hand+line*.34f,.16f,iron,Surface.Runestone,kind:Shape.Cone));
            Tip(s.Ovoid($"Gem {m}",hand,SZ,.17f,.17f,fel,Surface.Plasma));
            Tip(s.Light($"Clasp glow {m}",hand,.7f,fel,Surface.Spark,.9f));
            Brief(s.Light($"Crack {m}",chest,2f,light,Surface.Starburst,.95f),t0-.02f,.2f,.3f);
            Brief(s.Streak($"Snap {m}",chest-line*1.2f+SZ*.3f,chest,.4f,fel,.9f),t0-.05f,.18f,.5f);
            Brief(s.Light($"Brand {m}",chest,1.1f,fel,Surface.ThunderSigil,.9f),t0,.55f,1.4f);
            Brief(s.Floor($"Ring {m}",W(Places[m])+SZ*.1f,2.2f,main,Surface.Wave,.8f),t0,.36f,.2f);
            for(int i=0;i<3;i++){
                var drip=s.Light($"Drip {m}/{i}",chest+new Vector3(.15f*(i-1),.1f*(i-1),-.1f),.3f,fel,Surface.Spark,.9f);
                Brief(drip,t0+.06f*i,.4f);drip.Travel=-SZ*.8f;drip.Lavish=i>0;
            }
        }
        s.Lasts(t0+.58f);
        return born+.04f;
    }

    // ── Felhound Keeper · Fel Smoke · fel trough ─────────────────────────────
    // An iron feeding trough of smouldering slop slides out along the ground
    // under the enemy line. Fumes rise through every foe and hang there.
    float F14FelSmoke(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.1f,.1f,.13f),toxic=Rgb(.5f,.95f,.25f),rust=Rgb(.5f,.24f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),t0=hit-born;
        c.Beats(formed:born+.4f,act:hit-.3f,settle:hit+.1f,end:hit+.95f);
        var toFoe=K9Dir(c);
        // The trough lies along the widest spread of the line.
        var along=c.Marks.SelectMany(one=>c.Marks.Select(other=>Places[other]-Places[one])).MaxBy(gap=>gap.LengthSquared());
        if(along.LengthSquared()<.5f)along=toFoe.Cross(Vector3.Up);
        along=new Vector3(along.X,0,along.Z).Normalized();
        var left=new Vector3(along.Z,0,-along.X);
        Vector3 Local(Vector3 v)=>new(v.Dot(along),v.Dot(left),v.Y);
        float length=Math.Clamp(c.Spread*1.5f,3f,6.4f);
        var s=c.Stage(born,c.Centre,Heading(along));
        var from=Local(-toFoe*3.2f);
        s.Floor("Scorch",new(0,0,.05f),length*1.15f,Rgb(.02f,.03f,.01f),Surface.Veil,.7f).Blend=Blend.Alpha;
        var slide=s.Hub("Slide",Vector3.Zero);
        slide.Path.AddRange([from,Vector3.Zero,Vector3.Zero,new(0,0,-.9f)]);slide.PathAt.AddRange([0,.34f,t0+.6f,t0+.9f]);
        Piece T(Piece p){On(p,slide);p.FadeIn=.1f;return p;}
        T(s.Add("Trough",Shape.BevelBlock,new(0,0,.34f),length,.56f,iron,Surface.Runestone));
        var slop=T(s.Add("Slop",Shape.Rect,new(0,0,.63f),length*.92f,.4f,toxic,Surface.Plasma,new Vector3(90,0,0),.85f));
        slop.UvScroll=new(.25f,0);
        for(int k=0;k<4;k++){
            float x=(k-1.5f)*length*.27f;
            T(s.Add($"Strap {k}",Shape.BevelBlock,new(x,0,.36f),.66f,.12f,rust,Surface.Runestone,new Vector3(0,0,90)));
            for(int side=-1;side<=1;side+=2)
                T(s.Add($"Foot {k}/{side}",Shape.BevelBlock,new(x,side*.24f,.08f),.2f,.16f,rust,Surface.Runestone)).Lavish=side>0&&k%2==1;
        }
        for(int e=-1;e<=1;e+=2){
            var handle=T(s.Add($"Ring {e}",Shape.Torus,new(e*(length*.5f+.12f),0,.4f),.4f,.4f,rust,Surface.Runestone,new Vector3(90,0,0)));
            handle.Thickness=.2f;
        }
        Brief(s.Streak("Scrape",from+SZ*.1f,new(0,0,.1f),.8f,light,.6f),.02f,.36f,.5f);
        var dust=s.Light("Scrape dust",new(0,0,.3f),2.2f,Rgb(.4f,.38f,.3f),Surface.Smoke,.4f);
        Brief(dust,.3f,.5f,.5f);dust.Travel=SZ*.6f;
        for(int k=0;k<5;k++){
            var simmer=T(s.Light($"Simmer {k}",new((k-2)*length*.2f,0,.75f),.6f,toxic,Surface.Flame,.9f));
            simmer.StartAt=.36f+.05f*k;simmer.FlashEvery=.26f+.03f*k;simmer.FlashOn=.16f;simmer.Lavish=k%2==1;
        }
        foreach(int m in c.Marks){
            var foot=Local(Places[m]-c.Centre) with{Z=0};
            for(int i=0;i<3;i++){
                var fume=s.Light($"Fume {m}/{i}",foot,1.5f+.3f*i,toxic,Surface.Smoke,.5f);
                var hung=foot+new Vector3(.2f*(i-1),.15f*(i-1),.7f+.55f*i);
                fume.Path.AddRange([foot+SZ*.5f,hung,hung+SZ*.15f]);fume.PathAt.AddRange([0,.42f,1.1f]);
                fume.StartAt=t0-.34f+.07f*i;fume.FadeIn=.2f;fume.Duration=t0+.85f-fume.StartAt;fume.EndAtDuration=true;fume.FadeOut=.3f;
                fume.Lavish=i==2;
            }
            Brief(s.Light($"Choke {m}",foot+SZ*1.1f,2.2f,light,Surface.Starburst,.9f),t0-.02f,.26f,.3f);
            Brief(s.Floor($"Reek {m}",foot+SZ*.1f,2.8f,main,Surface.Wave,.8f),t0,.42f,.2f).Lavish=true;
        }
        s.Lasts(t0+.92f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.7f,0,.35f,4);
        return born+.12f;
    }

    // ── Felhound Keeper · Spell Eater · spiked muzzle ────────────────────────
    // A spiked iron muzzle of hinged straps flies at the target, clamps shut on
    // the crystal ward before it, wrenches the ward off and crushes it.
    float F14SpellEater(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.36f,.37f,.42f),dark=Rgb(.2f,.2f,.25f),crystal=Rgb(.3f,.85f,.92f),hide=Rgb(.44f,.1f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.82f),t0=hit-born,clamp=t0-.1f,crush=t0+.28f;
        c.Beats(formed:born+.3f,act:hit-.14f,settle:hit+.3f,end:hit+.95f);
        float reach=Math.Max(2,c.Line.Length());
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            Vector3 wardAt=new(-.8f,0,1.15f),torn=new(-1.9f,0,1.6f),launch=new(-reach+.7f,0,1.4f);
            // The ward: a crystal pane that hangs before the target until it is torn off and crushed.
            Piece Ward(Piece p){
                p.Path.AddRange([wardAt,wardAt,torn,torn]);p.PathAt.AddRange([0,t0,t0+.16f,crush]);
                p.Duration=crush;p.EndAtDuration=true;p.FadeOut=0;p.FadeIn=.15f;
                return p;
            }
            Ward(s.Add("Ward",Shape.FacetedBlade,wardAt,.9f,1.5f,crystal,Surface.Plasma,new Vector3(0,0,90)));
            Ward(s.Light("Ward glow",wardAt,1.8f,crystal,Surface.Corona,.6f));
            var muzzle=s.Hub("Muzzle",wardAt);
            muzzle.Path.AddRange([launch,wardAt,wardAt,torn,torn]);muzzle.PathAt.AddRange([0,clamp-.03f,t0,t0+.16f,crush+.4f]);
            muzzle.Hinge=SX;muzzle.Turn.AddRange([(0,0),(t0,0),(t0+.16f,50)]);
            Piece M(Piece p){On(p,muzzle);p.FadeIn=.1f;return p;}
            var collar=M(s.Add("Collar",Shape.Torus,wardAt-SX*.62f,.9f,.9f,hide,Surface.Plasma,new Vector3(90,0,90)));
            collar.Thickness=.14f;
            M(s.Add("Buckle",Shape.BevelBlock,wardAt+new Vector3(-.62f,0,.48f),.2f,.16f,iron,Surface.Bronze));
            for(int jawSide=-1;jawSide<=1;jawSide+=2){
                // The upper and lower jaws open about the collar and bite on the pane.
                var pivot=wardAt+new Vector3(-.62f,0,.3f*jawSide);
                var jaw=M(s.Hub($"Jaw {jawSide}",pivot));
                jaw.Hinge=SY;
                float open=-jawSide*34;
                jaw.Turn.AddRange([(0,open),(clamp-.05f,open),(clamp,jawSide*6),(crush-.06f,jawSide*6),(crush,jawSide*16),(crush+.12f,jawSide*8)]);
                for(int k=-1;k<=1;k++){
                    var root=pivot+new Vector3(0,.3f*k,0);
                    var bend=root+new Vector3(.4f,.1f*k,.2f*jawSide);
                    var tip=wardAt+new Vector3(.12f,.12f*k,.1f*jawSide);
                    On(s.Limb($"Strap {jawSide}/{k}",root,bend,.1f,k==0?iron:dark,Surface.Bronze),jaw).FadeIn=.1f;
                    On(s.Limb($"Bar {jawSide}/{k}",bend,tip,.09f,k==0?iron:dark,Surface.Bronze),jaw).FadeIn=.1f;
                    On(s.Limb($"Spike {jawSide}/{k}",bend,bend+new Vector3(.08f,.1f*k,.34f*jawSide),.12f,iron,Surface.Bronze,kind:Shape.Cone),jaw).Lavish=k!=0;
                }
                On(s.Limb($"Cross {jawSide}",pivot+new Vector3(.4f,-.36f,.2f*jawSide),pivot+new Vector3(.4f,.36f,.2f*jawSide),.08f,hide,Surface.Plasma),jaw).FadeIn=.1f;
            }
            Brief(s.Streak("Flight",launch,wardAt,.6f,light,.6f),.02f,Math.Max(.1f,clamp-.05f),.6f).Lavish=true;
            Brief(s.Light("Clamp",wardAt,1.8f,light,Surface.Starburst,.9f),clamp-.01f,.2f,.3f);
            Brief(s.Light("Torn",new(-.3f,0,1.15f),2.4f,light,Surface.Starburst,.95f),t0-.02f,.26f,.3f);
            Brief(s.Floor("Bare ring",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),t0,.42f,.2f);
            Brief(s.Streak("Wrench",wardAt,torn,.7f,crystal,.8f),t0,.22f,.5f);
            Brief(s.Light("Crush",torn,2.2f,crystal.Lerp(Colors.White,.4f),Surface.Starburst,1),crush-.02f,.26f,.3f);
            for(int i=0;i<8;i++){
                float a=i*2.399963f;
                var shard=s.Add($"Splinter {i}",Shape.FacetedBlade,default,.14f,.42f+.08f*(i%3),crystal,Surface.Plasma,new Vector3(i*40,30,i*70));
                Arc(shard,torn,torn+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),-1.4f),.7f+.2f*(i%3),8);
                Brief(shard,crush+.01f*i,.45f);shard.SwingDegrees=420;shard.Lavish=i>3;
            }
            s.Lasts(crush+.45f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        }
        return born+.05f;
    }

    // ── Felhound Keeper · Hunt Order · hitching post (Water) ─────────────────
    // A hitching post with a heavy ring rises before the keeper. Chains unspool
    // from the ring toward every foe and a paw brand of pale light stamps under each.
    float F14HuntOrder(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.1f,.18f,.42f),deep=Rgb(.06f,.1f,.28f),pearl=Rgb(.6f,.61f,.63f),kelp=Rgb(.17f,.5f,.27f),pale=Rgb(.85f,.95f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),t0=hit-born,cast=t0-.4f;
        c.Beats(formed:born+.36f,act:hit-.4f,settle:hit+.1f,end:hit+1f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.6f,1.1f,dir);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,2.4f,main,light,true,t0+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.04f,.3f,t0+.55f,.32f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Post",new(0,0,-.2f),new(0,0,2f),.42f,iron,Surface.Runestone)).Segments=8;
        R(s.Ovoid("Cap",new(0,0,2.05f),SZ,.56f,.4f,deep,Surface.Runestone));
        for(int k=0;k<3;k++){
            var band=R(s.Add($"Band {k}",Shape.Torus,new(0,0,.3f+.7f*k),.5f,.5f,deep,Surface.Runestone));
            band.Thickness=.14f;
        }
        var staple=R(s.Add("Staple",Shape.Torus,new(.24f,0,1.62f),.3f,.3f,deep,Surface.Runestone,new Vector3(90,0,0)));
        staple.Thickness=.25f;
        // The ring hangs from the staple and is hauled toward the enemy as the chains run out.
        var swing=R(s.Hub("Swing",new(.3f,0,1.6f)));
        swing.Hinge=SY;swing.Turn.AddRange([(0,0),(cast,0),(cast+.12f,-60),(t0,-75),(t0+.2f,-40),(t0+.45f,0)]);
        var ring=On(s.Add("Ring",Shape.Torus,new(.34f,0,1.2f),.9f,.9f,pearl,Surface.Ivory,new Vector3(90,0,90)),swing);
        ring.Thickness=.13f;ring.Segments=24;
        Brief(s.Light("Order",new(.3f,0,1.5f),2.4f,light,Surface.Starburst,.85f),cast-.02f,.26f,.3f);
        s.Lasts(t0+.9f);

        var run=c.Stage(born,Vector3.Zero);
        var eye=W(seat+dir*.7f)+SZ*1.35f;
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            const int links=9;
            for(int k=0;k<links;k++){
                float f=(k+1f)/(links+1);
                var at=eye.Lerp(feet+SZ*.15f,f)-SZ*(.45f*MathF.Sin(f*MathF.PI)*(1-f*.5f));
                var link=run.Add($"Link {m}/{k}",Shape.Torus,at,.27f,.27f,k%2==0?kelp:kelp*.7f,Surface.Plasma,k%2==0?new Vector3(90,0,0):new Vector3(0,90,0));
                link.Thickness=.28f;link.Segments=8;
                link.Path.AddRange([eye,at]);link.PathAt.AddRange([0,.05f+.3f*f]);
                link.StartAt=cast+.02f*n;link.FadeIn=.06f;link.Duration=t0+.6f-link.StartAt;link.EndAtDuration=true;link.FadeOut=.12f;
                link.Lavish=k%2==1&&c.Marks.Length>2;
            }
            var brand=run.Floor($"Paw brand {m}",feet+SZ*.09f,2.3f,pale,Surface.Pawprint,.95f);
            Brief(brand,t0-.02f,.8f,1.6f);brand.FadeOut=.35f;
            Brief(run.Floor($"Stamp ring {m}",feet+SZ*.12f,3f,main,Surface.Wave,.85f),t0,.42f,.2f).Lavish=true;
            Brief(run.Light($"Marked {m}",feet+SZ*1.1f,2.2f,light,Surface.Starburst,.9f),t0-.02f,.26f,.3f);
            n++;
        }
        run.Lasts(t0+.82f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        return hit-.45f;
    }

    // ── Felhound Keeper · Soul Leech · hound feelers ─────────────────────────
    // Two long segmented feelers rise out of the ground beside the keeper, arc
    // across the field and touch each foe in turn, drawing out a wisp. They curl
    // back and drop the wisps on the keeper.
    float F14SoulLeech(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color skin=Rgb(.17f,.1f,.24f),ridge=Rgb(.28f,.14f,.36f),bone=Rgb(.6f,.58f,.5f),spirit=Rgb(.4f,.92f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),t0=hit-born,drop=t0+.66f;
        c.Beats(formed:born+.42f,act:hit-.55f,settle:hit+.15f,end:hit+1.2f);
        var dir=K9Dir(c);
        var side=dir.Cross(Vector3.Up).Normalized();
        var s=c.Stage(born,Vector3.Zero);
        var keeper=W(c.Source)+SZ*1.2f;
        int count=c.Marks.Length;
        for(int f=0;f<2;f++){
            float lean=f==0?1:-1;
            var rootWorld=K9Open(c.Source+dir*1.1f+side*lean,.7f,dir);
            var ground=c.Stage(born,rootWorld);
            Ground(ground,Vector3.Zero,1.7f,main,light,false,t0+1.1f);
            ground.Lasts(t0+1.1f);
            var root=W(rootWorld);
            // Where the tip is through the cast: up, out to each of its foes in turn, back over the keeper and down.
            var keys=new List<(float At,Vector3 P)>{(0,root-SZ*.6f),(.36f,root+W(dir)*1.2f+SZ*2.6f)};
            var mine=Enumerable.Range(0,count).Where(index=>count==1||index%2==f).ToArray();
            foreach(int i in mine)keys.Add((t0-.5f+.5f*(i+1f)/count,W(Places[c.Marks[i]])+SZ*1.15f));
            keys.Add((t0+.34f,root+W(dir)*.8f+SZ*2.7f));
            keys.Add((drop,keeper+SZ*.5f));
            keys.Add((t0+1f,root-SZ*.8f));
            Vector3 Tip(float moment){
                if(moment<=keys[0].At)return keys[0].P;
                for(int k=1;k<keys.Count;k++)
                    if(moment<keys[k].At){
                        float ease=(moment-keys[k-1].At)/Math.Max(.0001f,keys[k].At-keys[k-1].At);
                        return keys[k-1].P.Lerp(keys[k].P,ease*ease*(3-2*ease));
                    }
                return keys[^1].P;
            }
            const int beads=11;
            for(int k=0;k<beads;k++){
                float along=k/(beads-1f);
                bool last=k==beads-1;
                var bead=s.Ovoid($"Feeler {f}/{k}",root,SZ,last?.36f:.3f-.012f*k,last?.52f:.34f,last?bone:k%3==2?ridge:skin,last?Surface.Ivory:Surface.Plasma);
                bead.FadeIn=.1f;bead.Duration=t0+1.05f;bead.EndAtDuration=true;bead.FadeOut=.08f;
                // Every bead sits on an arch from the root to wherever the tip is now.
                bead.Animate=(p,t)=>{
                    var tip=Tip(t);
                    float lift=(1.1f+.25f*(tip-root).Length())*Mathf.SmoothStep(0,.3f,t)*(1-Mathf.SmoothStep(t0+.7f,t0+1f,t));
                    var apex=(root+tip)*.5f+SZ*lift+W(side)*(.35f*lean);
                    p.Node.Position=root.Lerp(apex,along).Lerp(apex.Lerp(tip,along),along);
                };
            }
            foreach(int i in mine){
                int m=c.Marks[i];
                float touch=t0-.5f+.5f*(i+1f)/count;
                var chest=W(Places[m])+SZ*1.15f;
                Brief(s.Light($"Touch {m}/{f}",chest,2f,light,Surface.Starburst,.9f),touch-.02f,.24f,.3f);
                Brief(s.Floor($"Chill ring {m}/{f}",W(Places[m])+SZ*.1f,2.6f,main,Surface.Wave,.8f),touch,.4f,.2f).Lavish=true;
                for(int k=0;k<2;k++){
                    var wisp=s.Light($"Wisp {m}/{f}/{k}",chest,k==0?.8f:1.3f,k==0?spirit:spirit*.7f,k==0?Surface.Spark:Surface.Smoke,.9f);
                    wisp.StartAt=touch;wisp.Duration=drop+.22f-touch;wisp.EndAtDuration=true;wisp.FadeOut=.12f;wisp.Lavish=k==1;
                    float begin=touch-.04f*k;
                    // The wisp rides the tip that took it, then falls onto the keeper.
                    wisp.Animate=(p,t)=>{
                        float now=t+begin;
                        p.Node.Position=now<drop?Tip(now)+SZ*.2f:(Tip(drop)+SZ*.2f).Lerp(keeper,Math.Clamp((now-drop)/.2f,0,1));
                    };
                }
            }
        }
        Brief(s.Light("Fed",keeper,2.6f,spirit,Surface.Starburst,.9f),drop+.18f,.32f,.3f);
        Brief(s.Floor("Fed ring",W(c.Source)+SZ*.1f,2.8f,spirit,Surface.Wave,.8f),drop+.2f,.45f,.2f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var mote=s.Light($"Leech mote {i}",W(c.Source)+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.4f),.36f,spirit,Surface.Spark,.9f);
            Brief(mote,drop+.2f+.04f*i,.5f);mote.Travel=SZ*1.5f;mote.Lavish=i>1;
        }
        s.Lasts(t0+1.12f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,5);
        Quake(c,born+.05f,.05f,.25f);
        return hit-.6f;
    }

    // ── Felhound Keeper · Kennel Lock · obsidian kennel (Dark) ───────────────
    // One long low kennel of black bars rises over the whole enemy line. Its
    // barred door drops, chains wrap it end to end and a padlock snaps shut.
    float F14KennelLock(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color bar=Rgb(.09f,.08f,.12f),rail=Rgb(.14f,.12f,.18f),wine=Rgb(.52f,.08f,.18f),fel=Rgb(.42f,.95f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),t0=hit-born,drop=t0-.42f;
        c.Beats(formed:born+.46f,act:hit-.42f,settle:hit+.12f,end:hit+1.15f);
        var along=c.Marks.SelectMany(one=>c.Marks.Select(other=>Places[other]-Places[one])).MaxBy(gap=>gap.LengthSquared());
        if(along.LengthSquared()<.5f)along=K9Dir(c).Cross(Vector3.Up);
        float size=Math.Clamp(c.Spread/3.1f,1,1.4f);
        var s=c.Stage(born,c.Centre,Heading(along),size);
        Ground(s,Vector3.Zero,7f,main,light,false,t0+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.9f,.05f,.36f,t0+.66f,.36f);
        Piece R(Piece p)=>On(p,rise);
        const float half=3.1f,deep=1.15f,tall=2.35f;
        for(int k=0;k<9;k++){
            float x=-half+k*(2*half/8);
            for(int side=-1;side<=1;side+=2){
                var upright=R(s.Limb($"Bar {k}/{side}",new(x,side*deep,0),new(x,side*deep,tall),.12f,bar,Surface.Runestone));
                upright.Segments=6;upright.StartAt=.02f*k;
            }
        }
        for(int k=-1;k<=1;k++)
            R(s.Limb($"End bar {k}",new(-half,k*deep*.55f,0),new(-half,k*deep*.55f,tall),.12f,bar,Surface.Runestone)).Segments=6;
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Rail {side}",new(-half,side*deep,tall),new(half,side*deep,tall),.16f,rail,Surface.Runestone));
            R(s.Limb($"Mid rail {side}",new(-half,side*deep,1.15f),new(half,side*deep,1.15f),.1f,rail,Surface.Runestone)).Lavish=true;
        }
        R(s.Limb("Back rail",new(-half,-deep,tall),new(-half,deep,tall),.16f,rail,Surface.Runestone));
        R(s.Limb("Lintel",new(half,-deep,tall),new(half,deep,tall),.2f,rail,Surface.Runestone));
        // The door hangs raised at the open end and drops on the act.
        var door=R(s.Hub("Door",new(half,0,0)));
        door.Path.AddRange([new(half,0,tall+.4f),new(half,0,tall+.4f),new(half,0,0),new(half,0,.12f),new(half,0,0)]);
        door.PathAt.AddRange([0,drop,drop+.13f,drop+.19f,drop+.26f]);
        for(int k=-2;k<=2;k++)
            On(s.Limb($"Door bar {k}",new(half,k*deep*.42f,.05f),new(half,k*deep*.42f,tall-.1f),.13f,bar,Surface.Runestone),door).Segments=6;
        for(int k=0;k<2;k++)
            On(s.Limb($"Door rail {k}",new(half,-deep,.5f+1.3f*k),new(half,deep,.5f+1.3f*k),.15f,rail,Surface.Runestone),door);
        On(s.Add("Hasp",Shape.BevelBlock,new(half+.1f,0,1.15f),.2f,.34f,rail,Surface.Runestone),door);
        Brief(s.Light("Clang",new(half,0,.4f),3f,light,Surface.Starburst,.95f),drop+.12f,.24f,.3f);
        Brief(s.Floor("Door shock",new(half,0,.12f),4f,main,Surface.Wave,.85f),drop+.13f,.4f,.2f);
        // Two chains run the length of the roof and down the door to the hasp.
        for(int line=-1;line<=1;line+=2)
            for(int k=0;k<11;k++){
                float f=k/10f,over=f/.82f,down=(f-.82f)/.18f;
                var at=f<.82f?new Vector3(Mathf.Lerp(-half,half,over),line*.5f,tall+.16f)
                    :new Vector3(half+.16f,line*.5f*(1-down),Mathf.Lerp(tall+.1f,1.3f,down));
                var link=R(s.Add($"Chain {line}/{k}",Shape.Torus,at,.62f,.62f,k%2==0?wine:wine*.72f,Surface.Plasma,k%2==0?new Vector3(90,0,0):new Vector3(0,90,0)));
                link.Thickness=.2f;link.Segments=10;link.StartAt=drop+.16f+.02f*k;link.FadeIn=.05f;link.Lavish=k%2==1;
            }
        var lockAt=new Vector3(half+.34f,0,1.1f);
        var body=R(s.Add("Padlock",Shape.BevelBlock,lockAt,.5f,.56f,fel*.8f,Surface.Plasma));
        body.StartAt=t0-.3f;body.FadeIn=.1f;
        var shackle=R(s.Add("Shackle",Shape.Torus,lockAt+SZ*.62f,.44f,.44f,rail,Surface.Runestone,new Vector3(90,0,90)));
        shackle.Thickness=.2f;shackle.StartAt=t0-.3f;shackle.FadeIn=.1f;
        shackle.Path.AddRange([lockAt+SZ*.62f,lockAt+SZ*.62f,lockAt+SZ*.34f]);shackle.PathAt.AddRange([0,.27f,.31f]);
        var glow=R(s.Light("Lock glow",lockAt,1.6f,fel,Surface.Corona,.8f));
        glow.StartAt=t0-.02f;glow.FadeIn=.06f;
        Brief(s.Light("Snap",lockAt,4f,fel.Lerp(Colors.White,.4f),Surface.Starburst,1),t0-.02f,.3f,.3f);
        Brief(s.Floor("Lock shock",new(0,0,.14f),8.4f,main,Surface.Wave,.9f),t0,.55f,.12f);
        s.Lasts(t0+1.05f);
        foreach(int m in c.Marks){
            var held=c.Stage(hit,Places[m]);
            Brief(held.Light("Held",new(0,0,1.1f),2.2f,light,Surface.Starburst,.85f),0,.28f,.3f);
            Brief(held.Floor("Held ring",new(0,0,.1f),2.6f,wine,Surface.Wave,.8f),0,.4f,.2f).Lavish=true;
            held.Lasts(.5f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        Quake(c,born+.05f,.07f,.3f);Quake(c,born+drop+.13f,.09f,.2f);
        return hit-.45f;
    }
}
