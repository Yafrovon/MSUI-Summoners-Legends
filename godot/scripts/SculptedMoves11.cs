using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Jungle Silverback (33), the Brine Hydra (34) and the
// Treant (35): their own basics, second skills and alternate signatures. Each is
// written in the natural colours of its subject and regraded for the caster's
// element, except the three one-element pieces, which are drawn for it outright.
public partial class Valley
{
    static Sculptor[] Moves11Table()=>[
        new("kind:33:0","stone knuckles",(v,c)=>v.F33KnuckleSmash(c),.07f,CastMode.Close),
        new("kind:33:1:Dig","termite mound",(v,c)=>v.F33MoundBreaker(c),.09f),
        new("shelf:kind:33:1:Roar","slit log drum",(v,c)=>v.F33ChestBeat(c),0),
        new("kind:33:2:Meteor","vine-bound temple block",(v,c)=>v.F33TreeHurler(c),.25f),
        new("kind:33:2:Bastion","obsidian guardian ape",(v,c)=>v.F33TroopGuard(c),.26f),
        new("shelf:kind:34:0","salt cube",(v,c)=>v.F34SaltSpit(c),.05f),
        new("shelf:kind:34:1:Nova","halite pillar",(v,c)=>v.F34HaliteBurst(c),.1f),
        new("shelf:kind:34:1:Strip","caustic anemone",(v,c)=>v.F34CausticSpray(c),.08f),
        new("shelf:kind:34:1:Volley","sunlit brine globes",(v,c)=>v.F34BrineSpit(c),.1f),
        new("kind:34:2:Snare","coil-wrapped mast",(v,c)=>v.F34CoilCrush(c),.18f),
        new("kind:35:0","burl-knuckled bough",(v,c)=>v.F35BoughSmash(c),.07f,CastMode.Close),
        new("kind:35:1:Guard","knothole shield",(v,c)=>v.F35BarkWard(c),0),
        new("kind:35:1:Mark","ivy runners",(v,c)=>v.F35IvySnare(c),.07f),
        new("kind:35:2:Bastion","ironbound bole",(v,c)=>v.F35Ironbark(c),.22f),
        new("kind:35:2:DrainLife","sap-tapping stump",(v,c)=>v.F35Taproot(c),.16f)];

    // The caster's own side, for a move that strikes the enemy and then wards the party.
    List<int> F33Allies(Casting c)=>Places.Keys.Where(id=>(id<0)==c.Who.Enemy).ToList();
    // Chest height of a unit, for parts that meet it there.
    float F33Chest(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.7f)*.6f,.8f,1.5f);

    // ── Jungle Silverback · Knuckle Smash · stone knuckles ───────────────────
    // Blocks of stone close over both fists for a double overhand. A bronze disc
    // on the target cracks in two and the stone falls off in chunks.
    float F33KnuckleSmash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.36f,.42f,.52f),shade=Rgb(.22f,.27f,.36f),bronze=Rgb(.74f,.5f,.2f),earth=Rgb(.56f,.23f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.32f),blow=hit-born;
        foreach(int m in c.Marks){
            float chest=F33Chest(m);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.04f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The bronze disc faces the blow. It is whole until the fists land.
            var plate=new Vector3(-.4f,0,chest);
            var disc=s.Add("Disc",Shape.Cylinder,plate,1.05f,.09f,bronze,Surface.Bronze,new(0,90,0));
            disc.Segments=20;Brief(disc,.03f,blow-.03f,.4f);disc.FadeIn=.06f;disc.FadeOut=0;
            for(int side=-1;side<=1;side+=2){
                var home=plate+new Vector3(.02f,side*.25f,0);
                var half=s.Ovoid($"Half {side}",home,SX,.62f,.1f,bronze,Surface.Bronze);
                half.Path.AddRange([home,home+new Vector3(.3f,side*.7f,.5f),home+new Vector3(.5f,side*1.25f,-chest+.12f)]);
                half.PathAt.AddRange([0,.14f,.36f]);
                Brief(half,blow,.5f);half.FadeOut=.1f;half.SwingDegrees=side*300;
                // One fist a side: a stone block over the knuckles, bound at the wrist.
                var strike=plate+new Vector3(-.42f,side*.3f,.08f);
                var raised=strike+new Vector3(-.75f,side*.1f,1.2f);
                var fist=s.Hub($"Fist {side}",strike);
                fist.Path.AddRange([raised,raised,strike,strike+new Vector3(-.14f,0,.1f)]);
                fist.PathAt.AddRange([0,blow-.13f,blow,blow+.1f]);
                fist.GrowFrom=.3f;fist.Duration=.14f;
                Piece F(Piece p){On(p,fist);p.FadeIn=.07f;p.EndAtDuration=true;p.Duration=blow+.1f-p.StartAt;p.FadeOut=.04f;return p;}
                F(s.Add($"Block {side}",Shape.BevelBlock,strike,.66f,.52f,stone,Surface.Runestone,new(0,18,0)));
                F(s.Add($"Cap {side}",Shape.BevelBlock,strike+new Vector3(-.06f,0,.26f),.5f,.3f,shade,Surface.Runestone,new(0,18,0))).StartAt=.03f;
                for(int j=-1;j<=1;j++)
                    F(s.Ovoid($"Knuckle {side}/{j}",strike+new Vector3(.3f,j*.16f,-.06f),SX,.2f,.26f,shade,Surface.Runestone)).StartAt=.02f*(j+2);
                var band=F(s.Add($"Wrist {side}",Shape.Torus,strike+new Vector3(-.42f,0,.05f),.44f,.44f,earth,Surface.Masonry,new(0,90,0)));
                band.Thickness=.3f;band.Segments=14;
                // The stone lets go once the blow has landed.
                for(int i=0;i<3;i++){
                    float a=side*(.5f+.7f*i);
                    var chunk=s.Add($"Chunk {side}/{i}",Shape.BevelBlock,default,.24f+.05f*i,.2f,i==1?earth:stone,i==1?Surface.Masonry:Surface.Runestone,new(i*50,20,i*75));
                    Arc(chunk,strike,new Vector3(-.5f+.8f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.5f+.15f*i,8);
                    Brief(chunk,blow+.06f+.02f*i,.4f);chunk.SwingDegrees=280;chunk.Lavish=i==2;
                }
            }
            Brief(s.Streak("Crack",plate+new Vector3(0,-.6f,-.5f),plate+new Vector3(0,.6f,.5f),.5f,light,.95f),blow-.01f,.22f,.4f);
            Brief(s.Light("Blow",plate,2.3f,light,Surface.Starburst,.95f),blow-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.8f,main,Surface.Wave,.8f),blow,.4f,.25f);
            var dust=s.Light("Dust",new(-.2f,0,.4f),1.7f,earth.Lerp(Rgb(.6f,.5f,.45f),.5f),Surface.Smoke,.45f);
            Brief(dust,blow+.03f,.55f,.5f);dust.Travel=SZ*.6f;
            s.Lasts(blow+.56f);
        }
        return hit;
    }

    // ── Jungle Silverback · Mound Breaker · termite mound ────────────────────
    // The ape pounds the ground and a spired red mound erupts before it. One
    // fist beats the top flat and a ring of red dust rolls out to the enemy.
    float F33MoundBreaker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color earth=Rgb(.58f,.24f,.14f),dark=Rgb(.36f,.14f,.1f),leaf=Rgb(.24f,.5f,.2f),cream=Rgb(.6f,.55f,.42f),fur=Rgb(.13f,.13f,.17f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),L=hit-born,smash=L-.22f;
        c.Beats(formed:born+.42f,act:born+smash-.12f,settle:hit+.1f,end:hit+1f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2f,1.1f,dir);
        const float size=1.1f;
        var s=c.Stage(born,seat,Heading(dir),size);
        float back=new Vector2(seat.X-c.Source.X,seat.Z-c.Source.Z).Length()/size;
        float reach=(c.Marks.Max(m=>new Vector2(Places[m].X-seat.X,Places[m].Z-seat.Z).Length())+1.3f)/size;
        Ground(s,Vector3.Zero,3.1f,main,light,false,L+.95f);
        Brief(s.Floor("Pound",new(-back,0,.08f),2.6f,light,Surface.Wave,.8f),0,.36f,.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.8f,.05f,.28f,L+.5f,.35f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Skirt",new(0,0,.12f),SZ,2.3f,.8f,dark,Surface.Masonry));
        R(s.Ovoid("Body",new(0,0,.75f),SZ,1.5f,2.1f,earth,Surface.Masonry));
        // The tall middle spire stands until the fist comes down on it.
        var spire=R(s.Limb("Spire",new(0,0,1.35f),new(.05f,0,2.6f),.72f,earth,Surface.Masonry,kind:Shape.Cone));
        spire.EndAtDuration=true;spire.Duration=smash;spire.FadeOut=0;
        var tip=R(s.Limb("Spire tip",new(.03f,0,2.2f),new(.06f,0,2.72f),.26f,cream,Surface.Masonry,kind:Shape.Cone));
        tip.EndAtDuration=true;tip.Duration=smash;tip.FadeOut=0;
        var crown=R(s.Add("Flat top",Shape.Cylinder,new(0,0,1.62f),1.05f,.16f,cream,Surface.Masonry));
        crown.Segments=10;crown.StartAt=smash;
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.4f,tall=.95f+.22f*(i%3);
            var foot=new Vector3(.62f*MathF.Cos(a),.62f*MathF.Sin(a),.1f);
            var top=foot+new Vector3(.12f*MathF.Cos(a),.12f*MathF.Sin(a),tall);
            var side=R(s.Limb($"Side spire {i}",foot,top,.56f,i%2==0?earth:dark,Surface.Masonry,kind:Shape.Cone));
            side.Segments=8;side.StartAt=.05f+.03f*i;
            R(s.Limb($"Pale tip {i}",top-SZ*.24f,top+SZ*.04f,.16f,cream,Surface.Masonry,kind:Shape.Cone)).StartAt=.08f+.03f*i;
            // Termite doors and a tuft of grass at the foot.
            var door=R(s.Ovoid($"Door {i}",foot*1.12f+SZ*(.4f+.1f*(i%2)),new Vector3(MathF.Cos(a),MathF.Sin(a),.2f),.18f,.06f,cream,Surface.Masonry));
            door.StartAt=.2f+.03f*i;door.Lavish=i>2;
            var tuft=R(K9Card(s,$"Tuft {i}",foot*1.75f,.42f,.62f,leaf,Surface.Leaf,new(-24,0,Mathf.RadToDeg(a)+90)));
            tuft.StartAt=.14f+.04f*i;tuft.GrowFrom=.2f;tuft.Duration=.2f;
        }
        R(K9Card(s,"Sprig",new(.3f,-.5f,1.2f),.36f,.5f,leaf,Surface.Leaf,new(-40,0,-30))).StartAt=.3f;
        // The fist: one dark knuckled block out of the air above the spire.
        var fist=s.Hub("Fist",new(0,0,1.95f));
        fist.Path.AddRange([new(-.5f,0,3.7f),new(-.5f,0,3.7f),new(0,0,1.95f),new(-.2f,0,2.5f)]);
        fist.PathAt.AddRange([0,smash-.14f,smash,smash+.2f]);
        Piece F(Piece p){On(p,fist);p.StartAt=smash-.32f;p.FadeIn=.1f;p.EndAtDuration=true;p.Duration=.56f;p.FadeOut=.12f;return p;}
        F(s.Add("Fist block",Shape.BevelBlock,new(0,0,2.25f),.86f,.62f,fur,Surface.Plasma));
        for(int j=-1;j<=1;j++)F(s.Ovoid($"Fist knuckle {j}",new(.12f,j*.24f,1.98f),SZ,.26f,.3f,fur,Surface.Plasma));
        F(s.Ovoid("Fist light",new(0,0,2.2f),SZ,1.2f,1,main,Surface.Plasma,.3f));
        Brief(s.Light("Smash",new(0,0,1.7f),3.4f,light,Surface.Starburst,.95f),smash-.02f,.26f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var crumb=s.Add($"Crumb {i}",Shape.BevelBlock,default,.2f,.16f,i%2==0?earth:cream,Surface.Masonry,new(i*40,20,i*65));
            Arc(crumb,new(0,0,1.7f),new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.1f),.7f,8);
            Brief(crumb,smash+.01f*i,.45f);crumb.SwingDegrees=260;crumb.Lavish=i%2==1;
        }
        // The dust ring reaches the enemy on the hit.
        Brief(s.Floor("Red dust",new(0,0,.1f),2*reach,earth*1.25f,Surface.Wave,.9f),smash,L-smash+.1f,.12f);
        Brief(s.Floor("Dust edge",new(0,0,.12f),2*reach+.8f,main,Surface.Wave,.6f),smash+.03f,L-smash+.12f,.12f).Lavish=true;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var puff=s.Light($"Dust {i}",new(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.4f),1.8f,earth.Lerp(cream,.4f),Surface.Smoke,.5f);
            Brief(puff,smash+.02f,L-smash+.3f,.5f);puff.Travel=new Vector3(MathF.Cos(a),MathF.Sin(a),.12f)*(reach*.7f);puff.Lavish=i%2==1;
        }
        s.Lasts(L+.9f);
        foreach(int m in c.Marks){
            var taunt=c.Stage(hit,Places[m]);
            Brief(taunt.Floor("Goad",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),0,.45f,.3f);
            Brief(taunt.Light("Grit",new(0,0,.9f),2.1f,earth*1.3f,Surface.Starburst,.8f),0,.26f,.3f);
            var cloud=taunt.Light("Red cloud",new(0,0,.5f),2,earth.Lerp(cream,.3f),Surface.Smoke,.5f);
            Brief(cloud,.02f,.6f,.5f);cloud.Travel=SZ*.7f;cloud.Lavish=true;
            taunt.Lasts(.65f);
        }
        Quake(c,born+smash,.07f,.25f);
        return born+smash;
    }

    // ── Jungle Silverback · Chest Beat · slit log drum ───────────────────────
    // A hollow slit log on two crossed stakes stands before the ape. Both fists
    // beat it three times, the log jumps at each beat and a ring crosses the party.
    float F33ChestBeat(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color log=Rgb(.42f,.27f,.15f),heart=Rgb(.16f,.1f,.06f),vine=Rgb(.24f,.5f,.2f),paint=Rgb(.92f,.46f,.12f),fur=Rgb(.13f,.13f,.17f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),L=hit-born;
        float[] beats=[L-.5f,L-.25f,L];
        c.Beats(formed:born+.36f,act:born+beats[0]-.08f,settle:hit+.1f,end:hit+.95f);
        var face=c.Facing.Normalized();
        var seat=K9Open(c.Source+face*1.7f,1,face);
        var s=c.Stage(born,seat,Heading(face));
        float wide=c.Marks.Max(m=>new Vector2(Places[m].X-seat.X,Places[m].Z-seat.Z).Length())+1.4f;
        s.Floor("Trodden earth",new(0,0,.05f),3,Rgb(.04f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        // Two crossed pairs of stakes are driven in and lashed with vine.
        int n=0;
        for(int side=-1;side<=1;side+=2){
            for(int k=-1;k<=1;k+=2){
                var foot=new Vector3(k*.44f,side*.8f,0);
                var stake=s.Limb($"Stake {side}/{k}",foot,new Vector3(-k*.44f,side*.8f,1.08f),.14f,log,Surface.Bark);
                stake.Path.AddRange([foot+SZ*1.5f,foot]);stake.PathAt.AddRange([0,.12f]);
                stake.StartAt=.02f+.03f*n++;stake.FadeIn=.06f;
            }
            var lash=s.Add($"Lashing {side}",Shape.Torus,new(0,side*.8f,.54f),.3f,.3f,vine,Surface.Bark,new(90,0,0));
            lash.Thickness=.32f;lash.Segments=12;lash.StartAt=.16f;
            var sprig=K9Card(s,$"Sprig {side}",new(0,side*.86f,.56f),.34f,.5f,vine,Surface.Leaf,new(-50,0,side*70));
            sprig.StartAt=.2f;sprig.GrowFrom=.2f;sprig.Duration=.2f;
        }
        // The log rides one carrier, which lowers it onto the stakes and jumps on each beat.
        var rest=new Vector3(0,0,.9f);
        var drum=s.Hub("Drum",rest);
        drum.Path.AddRange([rest+SZ*2,rest]);drum.PathAt.AddRange([.12f,.3f]);
        foreach(float b in beats){
            drum.Path.AddRange([rest,rest+SZ*.2f,rest]);drum.PathAt.AddRange([b,b+.07f,b+.16f]);
        }
        Piece D(Piece p){On(p,drum);p.StartAt=Math.Max(p.StartAt,.12f);p.FadeIn=.08f;return p;}
        D(s.Limb("Log",new(0,-1.15f,.9f),new(0,1.15f,.9f),.68f,log,Surface.Bark)).Segments=14;
        var slit=D(s.Add("Slit",Shape.BevelBlock,new(0,0,1.23f),1.5f,.07f,heart,Surface.Runestone,new(0,0,90)));
        for(int side=-1;side<=1;side+=2){
            D(s.Ovoid($"Hollow {side}",new(0,side*1.15f,.9f),SY,.5f,.06f,heart,Surface.Runestone));
            var band=D(s.Add($"Painted band {side}",Shape.Torus,new(0,side*.78f,.9f),.7f,.7f,paint,Surface.Masonry,new(90,0,0)));
            band.Thickness=.1f;band.Segments=18;
            var thong=D(s.Add($"Vine band {side}",Shape.Torus,new(0,side*.3f,.9f),.7f,.7f,vine,Surface.Bark,new(90,0,0)));
            thong.Thickness=.06f;thong.Segments=18;thong.Lavish=side>0;
            for(int j=0;j<2;j++)
                D(s.Ovoid($"Painted dot {side}/{j}",new(.3f,side*(.48f+.14f*j),1.02f),new(1,0,.5f),.12f,.05f,paint,Surface.Masonry)).Lavish=j==1;
        }
        // Both fists come down together.
        var up=new Vector3(-.1f,0,2.25f);
        var down=new Vector3(0,0,1.42f);
        var fists=s.Hub("Fists",down);
        fists.Path.Add(up);fists.PathAt.Add(0);
        foreach(float b in beats){
            fists.Path.AddRange([up,down,up]);fists.PathAt.AddRange([b-.1f,b,b+.12f]);
        }
        for(int side=-1;side<=1;side+=2){
            var knuckles=On(s.Add($"Fist {side}",Shape.BevelBlock,down+new Vector3(0,side*.45f,.12f),.5f,.4f,fur,Surface.Plasma),fists);
            Brief(knuckles,beats[0]-.3f,L-beats[0]+.5f);knuckles.FadeIn=.1f;knuckles.FadeOut=.12f;
            var shine=On(s.Ovoid($"Fist light {side}",down+new Vector3(0,side*.45f,.12f),SZ,.8f,.7f,main,Surface.Plasma,.3f),fists);
            Brief(shine,beats[0]-.3f,L-beats[0]+.5f);shine.FadeIn=.1f;
        }
        for(int i=0;i<3;i++){
            float b=beats[i];
            Brief(s.Light($"Boom {i}",new(0,0,1.3f),2.2f+.5f*i,i==2?light:paint,Surface.Starburst,.9f),b-.01f,.22f,.3f);
            Brief(s.Floor($"Beat ring {i}",new(0,0,.09f),2*wide,i==2?light:main,Surface.Wave,.8f),b,.42f,.1f);
            for(int side=-1;side<=1;side+=2){
                var note=s.Add($"Note {i}/{side}",Shape.Torus,new(0,side*1.2f,.9f),.5f,.5f,paint,Surface.Plain,new(90,0,0),.55f);
                note.Thickness=.07f;note.Segments=18;
                Brief(note,b,.36f,.5f);note.GrowTo=1.9f;note.Travel=SY*(side*.9f);note.Lavish=i<2;
            }
        }
        s.Lasts(L+.7f);
        foreach(int m in c.Marks){
            var ally=c.Stage(born,Places[m]);
            for(int i=0;i<3;i++)
                Brief(ally.Floor($"Pulse {i}",new(0,0,.08f),2.3f+.3f*i,i==2?light:main,Surface.Wave,.75f),beats[i]+.08f,.36f,.3f).Lavish=i==1;
            Brief(ally.Light("Roused",new(0,0,1.1f),2.2f,light,Surface.Starburst,.75f),L+.06f,.36f,.4f);
            for(int side=-1;side<=1;side+=2)
                Brief(ally.Streak($"Quickened {side}",new(0,side*.4f,.2f),new(0,side*.3f,2.2f),.5f,side<0?paint:light,.8f),L+.08f,.4f,.5f).Lavish=side>0;
            ally.Lasts(L+.6f);
        }
        return born+beats[0];
    }

    // ── Jungle Silverback · Tree Hurler · vine-bound temple block ────────────
    // A carved temple block wrapped in vines is heaved out of the ground and
    // thrown in a high arc. It lands among the enemy and stays half buried with
    // its orchids shaken loose.
    float F33TreeHurler(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color moss=Rgb(.34f,.45f,.33f),shade=Rgb(.2f,.29f,.23f),carve=Rgb(.88f,.46f,.14f),orchid=Rgb(.62f,.3f,.82f),vine=Rgb(.2f,.42f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),L=hit-born,heave=L-.62f;
        c.Beats(formed:born+.5f,act:born+heave,settle:hit+.12f,end:hit+1.2f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.8f,1.1f,dir);
        var flat=c.Centre-seat;flat.Y=0;
        float far=Math.Max(2,flat.Length());
        var s=c.Stage(born,seat,Heading(flat));
        Ground(s,Vector3.Zero,3,main,light,false,heave+.6f);
        Brief(s.Floor("Heave ring",new(0,0,.1f),4.2f,light,Surface.Wave,.8f),.04f,.4f,.2f);
        // One carrier lifts the block out, holds it, and carries it over the arc.
        var rest=new Vector3(0,0,.85f);
        var land=new Vector3(far,0,.4f);
        var lift=new Vector3(-.25f,0,1.95f);
        var block=s.Hub("Block",rest);
        block.Path.AddRange([rest-SZ*2.3f,rest,rest,lift]);
        block.PathAt.AddRange([.05f,.4f,heave-.2f,heave]);
        for(int k=1;k<=8;k++){
            float t=k/8f;
            block.Path.Add(lift.Lerp(land,t)+SZ*(4*t*(1-t)*2.3f));block.PathAt.Add(heave+(L-heave)*t);
        }
        // It turns over once in the air and comes to rest tilted in its crater.
        block.Hinge=SY;block.Turn.AddRange([(0,0),(heave,-10),(L,384),(L+.08f,378),(L+.2f,384)]);
        Piece B(Piece p)=>On(p,block);
        B(s.Add("Stone",Shape.BevelBlock,rest,1.5f,1.3f,moss,Surface.Masonry));
        for(int level=-1;level<=1;level+=2){
            var step=B(s.Add($"Step {level}",Shape.Cylinder,rest+SZ*(level*.7f),1.75f,.2f,shade,Surface.Masonry,new(0,0,30)));
            step.Segments=6;step.StartAt=.04f;
        }
        // Carved panels on the four faces.
        for(int i=0;i<4;i++){
            float a=i*MathF.PI/2;
            var panel=B(s.Add($"Carving {i}",Shape.Rect,rest+new Vector3(.77f*MathF.Cos(a),.67f*MathF.Sin(a),0),i%2==0?1:1.15f,.95f,carve,Surface.Carving,new(0,0,Mathf.RadToDeg(a)+90)));
            panel.StartAt=.1f+.03f*i;
        }
        for(int i=0;i<3;i++){
            var loop=B(s.Add($"Vine {i}",Shape.Torus,rest+SZ*(-.3f+.3f*i),2.1f,2.1f,vine,Surface.Bark,new(12-12*i,8*i-6,i*40)));
            loop.Thickness=.06f;loop.Segments=20;loop.StartAt=.12f+.05f*i;loop.Lavish=i==1;
            B(K9Card(s,$"Vine leaf {i}",rest+new Vector3(.8f-.7f*i,.7f,-.3f+.3f*i),.34f,.46f,vine,Surface.Leaf,new(-60,0,10+50*i))).StartAt=.2f+.05f*i;
        }
        for(int i=0;i<5;i++){
            float a=i*2.4f;
            var at=rest+new Vector3(.6f*MathF.Cos(a),.58f*MathF.Sin(a),.72f+.05f*(i%2));
            var bloom=B(s.Ovoid($"Orchid {i}",at,SZ,.26f,.16f,orchid,Surface.Plasma));
            Brief(bloom,.3f+.04f*i,L-.3f-.04f*i,.2f);bloom.FadeOut=0;
            var heart=B(s.Light($"Orchid light {i}",at+SZ*.06f,.4f,orchid.Lerp(Colors.White,.4f),Surface.Spark,.8f));
            Brief(heart,.34f+.04f*i,L-.34f-.04f*i);heart.Lavish=i%2==1;
        }
        // A warning ring where it will come down.
        var warn=s.Floor("Warning",new(far,0,.08f),3.6f,light,Surface.Sundial,.8f);
        Brief(warn,heave-.1f,L-heave+.12f,.5f);warn.SpinDegreesPerSecond=90;
        // The orchids and a few leaves are shaken off by the landing.
        for(int i=0;i<7;i++){
            float a=i*2.399963f,reach=1.3f+.4f*(i%3);
            var loose=s.Ovoid($"Loose orchid {i}",land,SZ,.26f,.16f,i%3==2?vine:orchid,Surface.Plasma);
            Arc(loose,land+SZ*.6f,land+new Vector3(reach*MathF.Cos(a),reach*MathF.Sin(a),-.3f),1.4f+.3f*(i%3),10);
            Brief(loose,L+.01f*i,.7f+.06f*(i%3));loose.SwingDegrees=200;loose.Lavish=i>3;
        }
        s.Lasts(L+1.1f);
        var ground=c.Stage(hit,c.Centre,Heading(flat),c.Spread/3.2f);
        Fissures(ground,main,light);
        ground.Lasts(1.2f);
        foreach(int m in c.Marks){
            var rubble=c.Stage(hit+.04f,Places[m]);
            Brief(rubble.Light("Shock",new(0,0,.9f),2.2f,light,Surface.Starburst,.85f),0,.26f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+m;
                var chip=rubble.Add($"Chip {i}",Shape.BevelBlock,default,.3f,.24f,i==1?carve:moss,Surface.Masonry,new(i*50,20,i*80));
                Arc(chip,new(0,0,.3f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.12f),.9f,8);
                Brief(chip,.02f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>0;
            }
            rubble.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,5);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,40,true);
        Quake(c,born+.05f,.06f,.3f);
        return born+heave;
    }

    // ── Jungle Silverback · Troop Guard · obsidian guardian ape ──────────────
    // Dark only. The hunched back and shoulders of a colossal ape, obsidian slabs
    // with wine light in the seams, rise between the lines. Its two fists come
    // down on the enemy line and the slabs then lean back over the party.
    float F33TroopGuard(Casting c)
    {
        c.Tone=null;
        // The slabs are lifted off black so the figure keeps its shape against the grass.
        Color obsidian=Rgb(.11f,.095f,.15f),slate=Rgb(.2f,.17f,.27f),wine=Rgb(.56f,.07f,.18f),fel=Rgb(.42f,.95f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.45f),L=hit-born,wind=L-.34f;
        c.Beats(formed:born+.6f,act:born+wind,settle:hit+.12f,end:hit+1.5f);
        var dir=K9Dir(c);
        // It stands near enough to the enemy line for arms in proportion to its body to reach it.
        var gap=c.Centre-c.Source;gap.Y=0;
        float away=gap.Length();
        // From the camera a figure this tall covers whatever stands straight upstage of it, and on film it stood
        // over the left enemy. For a party caster it is seated up and to the left of the lane, on the open floor
        // beside the enemy line, and turns to face the line from there.
        var between=c.Source.Lerp(c.Centre,away>4?Math.Clamp(1-4/away,.4f,.65f):.4f);
        var seat=c.Who.Enemy?K9Open(between,1.3f,-dir):K9Open(between+new Vector3(-.9f,0,-.9f),1,new Vector3(-.7f,0,-.7f));
        var flat=c.Centre-seat;flat.Y=0;
        // The whole ape, raised fists and crest included, fits in about 3.2 units of height: a hunched back
        // of slabs, a chest under it, a crested head over the shoulders and one arm a side.
        const float size=1f;
        float reach=Math.Clamp(flat.Length()/size,2.2f,3f);
        var s=c.Stage(born,seat,Heading(flat),size);
        Ground(s,Vector3.Zero,4,wine,fel,false,L+1.4f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.05f,.45f,L+1.02f,.36f);
        // The whole body rocks back about its base once the fists have landed.
        var body=On(s.Hub("Body",new(0,0,.2f)),rise);
        body.Hinge=SY;body.Turn.AddRange([(0,0),(L+.25f,0),(L+.6f,-24),(L+1.1f,-24)]);
        Piece B(Piece p)=>On(p,body);
        float[] xs=[-.95f,-.75f,-.35f,.1f,.5f],zs=[.5f,1.1f,1.6f,1.95f,1.9f],pitch=[-70,-48,-24,4,30];
        for(int j=0;j<5;j++){
            var slab=B(s.Add($"Slab {j}",Shape.BevelBlock,new(xs[j],0,zs[j]),1.8f+.15f*Math.Min(j,3),.65f,j%2==0?obsidian:slate,Surface.Runestone,new(pitch[j],0,90)));
            slab.StartAt=.03f*j;slab.FadeIn=.08f;
            if(j==0)continue;
            var from=new Vector3((xs[j]+xs[j-1])*.5f,0,(zs[j]+zs[j-1])*.5f+.08f);
            var seam=B(s.Limb($"Seam {j}",from-SY*.9f,from+SY*.9f,.2f,wine,Surface.Plasma,.8f));
            seam.StartAt=.1f+.04f*j;seam.FadeIn=.25f;seam.UvScroll=new(0,.5f);
            // Wine crystal studs stand along the spine and stop short of the head.
            if(j==4)continue;
            B(s.Limb($"Stud {j}",new(xs[j]-.08f,0,zs[j]+.28f),new(xs[j]-.2f,0,zs[j]+.6f),.24f,wine,Surface.Plasma,kind:Shape.Cone)).StartAt=.12f+.04f*j;
        }
        B(s.Light("Heart light",new(-.1f,0,1.4f),3,wine,Surface.Corona,.4f)).StartAt=.3f;
        B(s.Ovoid("Chest",new(.7f,0,1.3f),SZ,1.5f,1.5f,slate,Surface.Runestone)).StartAt=.12f;
        // The head sits forward of the shoulders and stands clear above them, with an ape's crest, brow and muzzle.
        B(s.Ovoid("Head",new(1,0,2.4f),SZ,.9f,1,slate,Surface.Runestone)).StartAt=.16f;
        B(s.Limb("Crest",new(.9f,0,2.55f),new(.72f,0,2.95f),.55f,obsidian,Surface.Runestone,kind:Shape.Cone)).StartAt=.18f;
        B(s.Add("Brow",Shape.BevelBlock,new(1.36f,0,2.6f),.85f,.3f,obsidian,Surface.Runestone,new(0,0,90))).StartAt=.2f;
        B(s.Ovoid("Muzzle",new(1.42f,0,2.22f),SX,.55f,.6f,obsidian,Surface.Runestone)).StartAt=.2f;
        for(int side=-1;side<=1;side+=2){
            B(s.Light($"Eye {side}",new(1.46f,side*.2f,2.45f),.4f,fel,Surface.Spark,1)).StartAt=.4f;
            B(s.Ovoid($"Shoulder {side}",new(.55f,side*1.2f,2),SX,1,1.15f,obsidian,Surface.Runestone)).StartAt=.1f;
            B(s.Add($"Shoulder plate {side}",Shape.BevelBlock,new(.5f,side*1.2f,2.42f),.8f,.35f,slate,Surface.Runestone,new(0,0,90))).StartAt=.14f;
            // One arm a side, hinged at the shoulder. It is written down on the floor and lifted by its keys.
            // The lift stops with the fists at head height, so neither leaves the frame.
            var joint=new Vector3(.65f,side*1.25f,2);
            var knuckle=new Vector3(reach,side,.45f);
            var elbow=joint.Lerp(knuckle,.5f)+new Vector3(.15f,side*.15f,.35f);
            var arm=B(s.Hub($"Arm {side}",joint));
            arm.Hinge=SY;
            arm.Turn.AddRange([(0,-38),(wind,-46),(L,0),(L+.07f,-6),(L+.16f,0),(L+.25f,0),(L+.6f,-20)]);
            Piece A(Piece p){On(p,arm);p.StartAt=Math.Max(p.StartAt,.18f);p.FadeIn=.1f;return p;}
            A(s.Limb($"Upper arm {side}",joint,elbow,.7f,obsidian,Surface.Runestone)).Segments=8;
            A(s.Ovoid($"Elbow {side}",elbow,SZ,.8f,.8f,slate,Surface.Runestone));
            A(s.Limb($"Forearm {side}",elbow,knuckle,.8f,slate,Surface.Runestone)).Segments=8;
            A(s.Add($"Fist {side}",Shape.BevelBlock,knuckle,.95f,.8f,obsidian,Surface.Runestone,new(0,20,0)));
            A(s.Light($"Elbow glow {side}",elbow,1.2f,wine,Surface.Corona,.7f));
            for(int j=-1;j<=1;j++)
                A(s.Limb($"Fist stud {side}/{j}",knuckle+new Vector3(.3f,j*.22f,.3f),knuckle+new Vector3(.42f,j*.25f,.56f),.2f,wine,Surface.Plasma,kind:Shape.Cone)).Lavish=j==0;
            var burst=A(s.Light($"Fist fire {side}",knuckle-SZ*.25f,2.4f,fel,Surface.Starburst,.95f));
            Brief(burst,L-.02f,.3f,.3f);burst.Sparks=(fel,30,2.4f,1.5f);
        }
        Brief(s.Floor("Slam ring",new(reach,0,.14f),6,fel,Surface.Wave,.85f),L,.5f,.15f);
        s.Lasts(L+1.42f);
        var ground=c.Stage(hit,c.Centre,Heading(flat),c.Spread/3.2f);
        Fissures(ground,wine,fel);
        ground.Lasts(1.2f);
        foreach(int m in c.Marks){
            var blow=c.Stage(hit,Places[m]);
            Brief(blow.Light("Crush",new(0,0,1),2.4f,fel,Surface.Starburst,.9f),0,.28f,.3f);
            Brief(blow.Floor("Shock",new(0,0,.14f),3,wine,Surface.Wave,.85f),0,.42f,.2f).Lavish=true;
            blow.Lasts(.5f);
        }
        // The party stands under the leaning slabs, each on a ward.
        foreach(int a in F33Allies(c)){
            var ward=c.Stage(hit+.3f,Places[a]);
            var ring=ward.Floor("Ward",new(0,0,.08f),2.5f,wine,Surface.Corona,.8f);
            Brief(ring,0,.9f,.4f);ring.SpinDegreesPerSecond=-50;
            Brief(ward.Light("Warded",new(0,0,1.1f),2,fel,Surface.Starburst,.6f),.1f,.4f,.4f).Lavish=true;
            ward.Lasts(1);
        }
        Quake(c,born+.06f,.08f,.4f);
        return born+wind;
    }

    // ── Brine Hydra · Salt Spit · salt cube ──────────────────────────────────
    // One cubic salt crystal is spat in a flat arc. It bursts on the target into
    // smaller cubes that skitter away.
    float F34SaltSpit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color halite=Rgb(.86f,.52f,.58f),teal=Rgb(.16f,.62f,.62f),deep=Rgb(.1f,.2f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),fly=hit-born;
        c.Beats(formed:born+.04f,act:born+.06f,settle:hit+.08f,end:hit+.75f);
        var s=c.Stage(born,Vector3.Zero);
        var mouth=W(c.Source+K9Dir(c)*.6f)+SZ*Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,2)*.75f,1,2.4f);
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var end=floor+SZ*F33Chest(m);
            var cube=s.Hub($"Cube {m}",mouth);
            Arc(cube,mouth,end,.45f,8);
            cube.Duration=fly;cube.SwingDegrees=420;
            Piece B(Piece p){On(p,cube);p.EndAtDuration=true;p.Duration=fly;p.FadeOut=0;p.FadeIn=.04f;return p;}
            B(s.Add($"Crystal {m}",Shape.BevelBlock,mouth,.42f,.42f,halite,Surface.Ivory));
            B(s.Add($"Inclusion {m}",Shape.BevelBlock,mouth,.37f,.37f,deep,Surface.Runestone,new(45,0,45)));
            B(s.Ovoid($"Brine {m}",mouth,SZ,.66f,.66f,teal,Surface.Plasma,.35f));
            var wake=s.Light($"Spray {m}",mouth,.9f,teal,Surface.Spark,.8f);
            wake.Path.AddRange(cube.Path);wake.Duration=fly;wake.EndAtDuration=true;wake.FadeOut=0;
            Brief(s.Light($"Spit {m}",mouth,1.4f,light,Surface.Starburst,.8f),0,.16f,.4f);
            // The burst: small cubes hop off the target and skitter along the floor.
            Brief(s.Light($"Burst {m}",end,2.2f,light,Surface.Starburst,.95f),fly-.02f,.22f,.3f);
            Brief(s.Floor($"Brine ring {m}",floor+SZ*.08f,2.4f,teal,Surface.Wave,.8f),fly,.42f,.2f);
            var wet=s.Floor($"Wet {m}",floor+SZ*.05f,1.8f,Rgb(.02f,.05f,.08f),Surface.Veil,.55f);
            wet.Blend=Blend.Alpha;Brief(wet,fly,.6f);
            for(int i=0;i<7;i++){
                float a=i*2.399963f+m,far=.9f+.25f*(i%3);
                var out1=floor+new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.1f);
                var bit=s.Add($"Bit {m}/{i}",Shape.BevelBlock,end,.16f+.03f*(i%3),.16f+.03f*(i%3),i%3==0?deep:i%3==1?halite:teal,i%3==1?Surface.Ivory:Surface.Runestone,new(i*40,25,i*70));
                Arc(bit,end,out1,.4f,6);
                bit.Path.Add(floor+new Vector3(1.5f*far*MathF.Cos(a),1.5f*far*MathF.Sin(a),.1f));
                bit.Path.Add(floor+new Vector3(1.75f*far*MathF.Cos(a),1.75f*far*MathF.Sin(a),.1f));
                Brief(bit,fly+.01f*i,.5f);bit.FadeOut=.12f;bit.SwingDegrees=400;bit.Lavish=i>3;
            }
        }
        s.Lasts(fly+.62f);
        return born+.03f;
    }

    // ── Brine Hydra · Halite Burst · halite pillar ───────────────────────────
    // A pillar of stacked salt crystals grows fast out of a brine puddle in the
    // middle of the enemy. It shatters outward and a crust of cubes rimes each foe.
    float F34HaliteBurst(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color halite=Rgb(.86f,.52f,.58f),teal=Rgb(.16f,.62f,.62f),white=Rgb(.6f,.6f,.57f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),L=hit-born,burst=L-.1f;
        c.Beats(formed:born+.5f,act:born+burst-.08f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var spot=K9Open(c.Centre,1.5f,-dir);
        const float size=1.15f;
        var s=c.Stage(born,spot,Heading(dir),size);
        Ground(s,Vector3.Zero,2.6f,main,light,true,burst+.9f);
        float z=0;
        for(int i=0;i<6;i++){
            float w=.85f-.09f*i;
            var at=new Vector3(.05f*(i%2*2-1),.04f*(i%3-1),z+w*.5f);
            var crystal=s.Add($"Crystal {i}",Shape.BevelBlock,at,w,w,i%3==2?white:halite,Surface.Ivory,new(0,0,28*i));
            crystal.Path.AddRange([at-SZ*(z+w+.4f),at]);crystal.PathAt.AddRange([0,.16f]);
            crystal.StartAt=.06f+.06f*i;crystal.EndAtDuration=true;crystal.Duration=burst-crystal.StartAt;crystal.FadeOut=0;
            var brine=s.Ovoid($"Brine {i}",at,SZ,w*1.25f,w*.6f,teal,Surface.Plasma,.4f);
            brine.StartAt=crystal.StartAt+.14f;brine.EndAtDuration=true;brine.Duration=burst-brine.StartAt;brine.FadeIn=.1f;brine.FadeOut=0;
            brine.UvScroll=new(.1f,.3f);brine.Lavish=i%2==1;
            // Every block breaks into two cubes that fly out.
            for(int k=0;k<2;k++){
                float a=(i*2+k)*2.399963f,far=1.5f+.4f*((i+k)%3);
                var shard=s.Add($"Shard {i}/{k}",Shape.BevelBlock,at,.3f+.03f*(5-i),.3f+.03f*(5-i),k==0?halite:white,Surface.Ivory,new(i*33,40*k,i*71));
                Arc(shard,at,new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.12f),.5f+.25f*((i+k)%3),8);
                Brief(shard,burst+.01f*i,.5f+.05f*((i+k)%3));shard.SwingDegrees=380;shard.Lavish=k==1;
            }
            z+=w*.86f;
        }
        var point=s.Add("Point",Shape.FacetedBlade,new(0,0,z+.3f),.34f,.8f,halite,Surface.Ivory);
        point.Path.AddRange([new(0,0,-.6f),new(0,0,z+.3f)]);point.PathAt.AddRange([0,.16f]);
        point.StartAt=.42f;point.EndAtDuration=true;point.Duration=burst-.42f;point.FadeOut=0;
        var glow=s.Streak("Pillar light",new(0,0,.1f),new(0,0,z+.6f),1.5f,teal,.6f);
        Brief(glow,.4f,burst-.4f);glow.FadeIn=.12f;
        Brief(s.Light("Shatter",new(0,0,z*.5f),5.4f,light,Surface.Starburst,1),burst-.02f,.32f,.3f);
        Brief(s.Floor("Salt ring",new(0,0,.12f),2*(c.Spread+.6f)/size,light,Surface.Wave,.85f),burst,.5f,.12f);
        Brief(s.Floor("Brine ring",new(0,0,.1f),2*c.Spread/size,teal,Surface.Wave,.7f),burst+.06f,.5f,.12f).Lavish=true;
        s.Lasts(burst+.95f);
        foreach(int m in c.Marks){
            var rime=c.Stage(hit,Places[m]);
            Brief(rime.Light("Rime",new(0,0,.9f),2.3f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(rime.Floor("Salt",new(0,0,.09f),2.6f,teal,Surface.Wave,.8f),0,.45f,.3f);
            // A crust of cubes grows round the feet and crumbles.
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+m,w=.24f+.05f*(i%3);
                var at=new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),w*.5f+.12f*(i%2));
                var crust=rime.Add($"Crust {i}",Shape.BevelBlock,at,w,w,i%3==0?white:halite,Surface.Ivory,new(0,0,i*37));
                crust.Path.AddRange([at-SZ*.5f,at]);crust.PathAt.AddRange([0,.08f]);
                Brief(crust,.015f*i,.72f);crust.FadeOut=.12f;crust.Lavish=i%2==1;
            }
            Brief(rime.Ovoid("Cold brine",new(0,0,.4f),SZ,1.5f,.8f,teal,Surface.Plasma,.3f),.02f,.6f,.5f);
            rime.Lasts(.8f);
        }
        Quake(c,born+burst,.05f,.2f);
        return born+burst;
    }

    // ── Brine Hydra · Caustic Spray · caustic anemone ────────────────────────
    // A large anemone rises from a puddle beside the target and its ring of
    // tentacles folds over the target's guard plate. The plate pits and shrinks
    // to nothing and the anemone draws back down.
    float F34CausticSpray(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color magenta=Rgb(.8f,.2f,.55f),flesh=Rgb(.55f,.12f,.4f),acid=Rgb(.75f,.92f,.2f),teal=Rgb(.2f,.6f,.62f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),L=hit-born,fold=L-.3f;
        c.Beats(formed:born+.45f,act:born+fold,settle:hit+.3f,end:hit+1);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var spot=K9Open(Places[m]-dir*1.05f,.5f,-dir);
            var to=Places[m]-spot;to.Y=0;
            float gap=Math.Max(.75f,to.Length()),chest=F33Chest(m);
            var s=c.Stage(born,spot,Heading(to));
            Ground(s,Vector3.Zero,2.2f,main,light,true,L+.9f);
            var guard=new Vector3(gap-.4f,0,chest);
            // The stalk leans and stretches so the crown comes down over the plate.
            float lean=Math.Clamp(Mathf.RadToDeg(MathF.Atan2(guard.X,guard.Z-.1f)),20,62);
            float stretch=Math.Clamp(new Vector2(guard.X,guard.Z-.1f).Length()/1.55f,.8f,1.3f);
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.3f,.05f,.3f,L+.55f,.3f);
            var stalk=On(s.Hub("Stalk",new(0,0,.1f)),rise);
            stalk.Hinge=SY;
            stalk.Turn.AddRange([(0,0),(fold,0),(L-.06f,lean),(L+.32f,lean),(L+.5f,0)]);
            stalk.Sizes.AddRange([(0,1),(fold,1),(L-.06f,stretch),(L+.32f,stretch),(L+.5f,1)]);
            Piece A(Piece p)=>On(p,stalk);
            A(s.Limb("Column",new(0,0,-.3f),new(0,0,1.35f),.52f,magenta,Surface.Plasma)).Segments=12;
            for(int i=0;i<3;i++){
                var fold1=A(s.Add($"Fold {i}",Shape.Torus,new(0,0,.3f+.35f*i),.56f,.56f,flesh,Surface.Plasma));
                fold1.Thickness=.16f;fold1.Segments=14;fold1.Lavish=i==1;
            }
            A(s.Ovoid("Oral disc",new(0,0,1.42f),SZ,.92f,.3f,teal,Surface.Plasma));
            A(s.Ovoid("Mouth",new(0,0,1.52f),SZ,.3f,.14f,flesh,Surface.Runestone));
            for(int i=0;i<10;i++){
                float a=i*MathF.Tau/10;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var root=radial*.38f+SZ*1.45f;
                var arm=A(s.Hub($"Tentacle {i}",root));
                arm.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                // Splayed while it stands, curled in over the plate for the fold.
                arm.Turn.AddRange([(0,34),(fold,34),(L-.04f,-66),(L+.32f,-66),(L+.5f,20)]);
                // The carrier keeps the stage clock so its keys stay on the beat. Its parts arrive in turn.
                float bud=.2f+.015f*i;
                var limb=On(s.Limb($"Arm {i}",root,root+SZ*.5f,.14f,magenta,Surface.Plasma),arm);
                limb.Segments=8;limb.StartAt=bud;limb.FadeIn=.08f;
                var tip=On(s.Limb($"Tip {i}",root+SZ*.46f,root+SZ*.9f,.12f,acid,Surface.Plasma,kind:Shape.Cone),arm);
                tip.Segments=8;tip.StartAt=bud+.04f;tip.FadeIn=.08f;
                var sting=On(s.Light($"Sting {i}",root+SZ*.9f,.34f,acid,Surface.Spark,.8f),arm);
                sting.StartAt=bud+.08f;sting.Lavish=i%2==1;
            }
            // The guard plate hangs before the target until it is eaten away.
            var plate=s.Add("Guard plate",Shape.Cylinder,guard,.95f,.08f,teal,Surface.Bronze,new(0,90,0));
            plate.Segments=18;plate.StartAt=.22f;plate.FadeIn=.15f;plate.EndAtDuration=true;plate.Duration=L+.14f-.22f;plate.FadeOut=.06f;
            plate.Sizes.AddRange([(0,1),(L-.22f,1),(L+.1f-.22f,.08f)]);
            var rim=s.Add("Plate rim",Shape.Torus,guard,.95f,.95f,flesh,Surface.Bronze,new(0,90,0));
            rim.Thickness=.09f;rim.Segments=18;rim.StartAt=.22f;rim.FadeIn=.15f;rim.EndAtDuration=true;rim.Duration=L+.14f-.22f;rim.FadeOut=.06f;
            rim.Sizes.AddRange([(0,1),(L-.22f,1),(L+.1f-.22f,.08f)]);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.6f;
                var pit=s.Light($"Pit {i}",guard+new Vector3(-.08f,.26f*MathF.Cos(a),.26f*MathF.Sin(a)),.3f,acid,Surface.Spark,.95f);
                Brief(pit,L-.12f+.03f*i,.24f,.3f);pit.Lavish=i>2;
            }
            Brief(s.Light("Sizzle",guard,2.2f,acid,Surface.Starburst,.9f),L-.02f,.28f,.3f);
            for(int i=0;i<2;i++){
                var fume=s.Light($"Fume {i}",guard+SZ*(.2f+.2f*i),1.3f,acid.Lerp(Colors.White,.3f),Surface.Smoke,.45f);
                Brief(fume,L+.04f+.08f*i,.5f,.5f);fume.Travel=SZ*.8f;fume.Lavish=i==1;
            }
            Brief(s.Floor("Bared",new(gap,0,.09f),2.4f,main,Surface.Wave,.8f),L,.42f,.3f);
            s.Lasts(L+.92f);
        }
        return born+fold;
    }

    // ── Brine Hydra · Brine Spit · sunlit brine globes ───────────────────────
    // Light only. Three globes of pale water with gold light inside rise from the
    // hydra and circle once. Each bounces down the enemy line and strikes twice
    // before it breaks into marble-white foam.
    float F34BrineSpit(Casting c)
    {
        c.Tone=null;
        Color sky=Rgb(.7f,.88f,1),gold=Rgb(1,.8f,.3f),marble=Rgb(.6f,.59f,.56f),foam=Rgb(.93f,.92f,.88f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),L=hit-born,loose=L-.4f;
        c.Beats(formed:born+.3f,act:born+loose,settle:hit+.3f,end:hit+1.05f);
        var s=c.Stage(born,Vector3.Zero);
        float tall=Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,2)*.8f,1.2f,2.6f);
        var centre=W(c.Source+K9Dir(c)*.5f)+SZ*(tall+.5f);
        int count=c.Marks.Length;
        Brief(s.Light("Daybreak",centre-SZ*.6f,3,gold,Surface.Corona,.6f),.02f,.5f,.4f);
        for(int g=0;g<3;g++){
            var globe=s.Hub($"Globe {g}",centre);
            float phase=g*MathF.Tau/3,start=.04f+.03f*g;
            globe.Path.Add(centre-SZ*.9f);globe.PathAt.Add(start);
            for(int k=0;k<=8;k++){
                float a=phase+k*MathF.Tau/8;
                globe.Path.Add(centre+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),.15f*MathF.Sin(a*2)));
                globe.PathAt.Add(.2f+(loose-.2f)*k/8f);
            }
            // Two passes down the line: every foe is struck once on each.
            for(int pass=0;pass<2;pass++)
                for(int k=0;k<count;k++){
                    var at=W(Places[c.Marks[(k+g)%count]])+new Vector3(0,(g-1)*.22f,.55f);
                    float when=L+.24f*pass+.2f*k/count,last=globe.PathAt[^1];
                    var before=globe.Path[^1];
                    globe.Path.Add(before.Lerp(at,.5f)+SZ*(pass==0&&k==0?1:.75f));globe.PathAt.Add((last+when)*.5f);
                    globe.Path.Add(at);globe.PathAt.Add(when);
                }
            float end=globe.PathAt[^1];
            var final=globe.Path[^1];
            Piece G(Piece p){On(p,globe);p.StartAt=start;p.FadeIn=.1f;p.EndAtDuration=true;p.Duration=end+.03f-start;p.FadeOut=0;return p;}
            var water=G(s.Add($"Water {g}",Shape.Sphere,centre,.64f,.64f,sky,Surface.Plasma,default,.5f));
            water.Segments=20;water.UvScroll=new(.2f,.1f);
            G(s.Ovoid($"Sun {g}",centre,SZ,.26f,.26f,gold,Surface.Ivory));
            G(s.Light($"Sunlight {g}",centre,1.1f,gold,Surface.Corona,.8f));
            G(s.Light($"Glint {g}",centre+new Vector3(-.12f,0,.16f),.3f,foam,Surface.Spark,.9f)).Lavish=true;
            // The globe breaks into white foam where its second pass ends.
            Brief(s.Light($"Break {g}",final,2,foam,Surface.Starburst,.85f),end,.26f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+g;
                var blob=s.Ovoid($"Foam {g}/{i}",final,SZ,.2f+.04f*(i%2),.16f,marble,Surface.Ivory);
                Arc(blob,final,final+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),-.45f),.5f,6);
                Brief(blob,end+.01f*i,.42f);blob.Lavish=i>2;
            }
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            for(int pass=0;pass<2;pass++){
                float when=L+.24f*pass;
                Brief(s.Light($"Strike {m}/{pass}",foot+SZ*.9f,2.2f-.3f*pass,gold,Surface.Starburst,.9f),when-.01f,.24f,.3f);
                Brief(s.Floor($"Splash {m}/{pass}",foot+SZ*.09f,2.6f+.4f*pass,sky,Surface.Wave,.85f),when,.42f,.2f);
                Brief(s.Streak($"Spout {m}/{pass}",foot+SZ*.2f,foot+SZ*(1.9f-.3f*pass),.6f,pass==0?sky:foam,.8f),when,.3f,.5f).Lavish=pass==1;
            }
            var froth=s.Floor($"Froth {m}",foot+SZ*.07f,2.2f,foam,Surface.Stud,.4f);
            Brief(froth,L+.24f,.6f,.5f);froth.Lavish=true;
        }
        s.Lasts(L+.98f);
        Quake(c,hit+.24f,.05f,.15f);
        return born+loose;
    }

    // ── Brine Hydra · Coil Crush · coil-wrapped mast ─────────────────────────
    // A broken mast stands up among the enemy and a scaled coil winds up around
    // it and around the foes. The coil tightens, the mast cracks and a glint
    // runs from each foe back to the hydra.
    float F34CoilCrush(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color scale=Rgb(.12f,.36f,.22f),belly=Rgb(.3f,.5f,.2f),mast=Rgb(.6f,.47f,.29f),rope=Rgb(.72f,.15f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),L=hit-born,grip=L-.14f;
        c.Beats(formed:born+1.1f,act:born+grip,settle:hit+.12f,end:hit+1.2f);
        var dir=K9Dir(c);
        float size=Math.Clamp(c.Spread/3,1,1.3f);
        var s=c.Stage(born,c.Centre,Heading(dir),size);
        Ground(s,Vector3.Zero,3,main,light,true,L+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.05f,.35f,L+.72f,.36f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Mast foot",new(0,0,-.3f),new(0,0,1.95f),.46f,mast,Surface.Bark)).Segments=10;
        // The top of the mast hangs on its break and tips when the coil closes.
        var top=R(s.Hub("Mast top",new(0,0,1.95f)));
        top.Hinge=SX;top.Turn.AddRange([(0,0),(L,0),(L+.12f,17),(L+.2f,14)]);
        Piece T(Piece p)=>On(p,top);
        T(s.Limb("Mast head",new(0,0,1.95f),new(0,0,3),.4f,mast,Surface.Bark)).Segments=10;
        for(int i=0;i<3;i++){
            float a=i*2.1f;
            T(s.Limb($"Splinter {i}",new(.1f*MathF.Cos(a),.1f*MathF.Sin(a),2.95f),new(.16f*MathF.Cos(a),.16f*MathF.Sin(a),3.3f+.1f*i),.16f,mast,Surface.Bark,kind:Shape.Cone)).Segments=6;
        }
        T(s.Limb("Yard",new(0,-1,2.55f),new(0,.65f,2.62f),.2f,mast,Surface.Bark)).Segments=8;
        T(s.Limb("Hanging rope",new(0,-.95f,2.55f),new(0,-1.02f,1.75f),.07f,rope,Surface.Masonry)).Segments=6;
        float[] lashings=[.8f,1.5f,2.55f];
        for(int i=0;i<3;i++){
            var lash=s.Add($"Lashing {i}",Shape.Torus,new(0,0,lashings[i]),.5f,.5f,rope,Surface.Masonry);
            lash.Thickness=.2f;lash.Segments=14;lash.StartAt=.3f;
            if(i==2)T(lash);else R(lash);
        }
        // The coil climbs the mast one ring of scales after another.
        var wrap=R(s.Hub("Wrap",Vector3.Zero));
        wrap.Sizes.AddRange([(0,1),(grip,1),(L,.86f),(L+.6f,.86f)]);
        for(int i=0;i<15;i++){
            float a=i*.9f,z=.32f+.165f*i;
            var at=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),z);
            var ring=On(s.Ovoid($"Coil {i}",at,new Vector3(-MathF.Sin(a),MathF.Cos(a),.18f),.34f-.006f*i,.66f,i%3==2?belly:scale,Surface.Plasma),wrap);
            ring.StartAt=.36f+.036f*i;ring.FadeIn=.06f;
        }
        var head=On(s.Ovoid("Coil end",new(.5f*MathF.Cos(13.5f),.5f*MathF.Sin(13.5f),2.85f),new Vector3(-MathF.Sin(13.5f),MathF.Cos(13.5f),.5f),.4f,.8f,scale,Surface.Plasma),wrap);
        head.StartAt=.92f;head.FadeIn=.08f;
        // A second loop lies on the floor round the foes and draws in.
        float round=Math.Max(1.5f,(c.Spread-.75f)/size);
        int links=Math.Clamp((int)(MathF.Tau*round/.6f),12,26);
        var loop=s.Hub("Loop",Vector3.Zero);
        loop.Sizes.AddRange([(0,1),(grip,1),(L,.8f),(L+.5f,.8f),(L+.9f,.9f)]);
        for(int i=0;i<links;i++){
            float a=i*MathF.Tau/links;
            var at=new Vector3(round*MathF.Cos(a),round*MathF.Sin(a),.3f);
            var link=On(s.Ovoid($"Loop {i}",at,new Vector3(-MathF.Sin(a),MathF.Cos(a),0),.36f,MathF.Tau*round/links*1.3f,i%3==2?belly:scale,Surface.Plasma),loop);
            link.StartAt=.45f+.6f*i/links;link.FadeIn=.06f;link.EndAtDuration=true;link.Duration=L+.95f-link.StartAt;link.FadeOut=.1f;
        }
        Brief(s.Floor("Squeeze",new(0,0,.12f),2*round+1,main,Surface.Wave,.85f),grip,.45f,1.2f).GrowTo=.7f;
        Brief(s.Streak("Crack",new(0,-.5f,1.9f),new(0,.5f,2),.6f,light,.95f),L-.01f,.26f,.4f);
        Brief(s.Light("Snap",new(0,0,1.95f),3.4f,light,Surface.Starburst,.95f),L-.02f,.28f,.3f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.3f;
            var chip=s.Limb($"Chip {i}",new(0,0,1.95f),new(.1f,0,2.3f),.1f,mast,Surface.Bark,kind:Shape.Cone);
            chip.Path.Clear();
            Arc(chip,new(0,0,1.95f),new(1.4f*MathF.Cos(a),1.4f*MathF.Sin(a),.15f),.9f,8);
            Brief(chip,L+.01f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i%2==1;
        }
        s.Lasts(L+1.12f);
        // What each foe loses runs back to the hydra as a glint.
        var draw=c.Stage(born,Vector3.Zero);
        var home=W(c.Source)+SZ*1.2f;
        int n=0;
        foreach(int m in c.Marks){
            var body=W(Places[m])+SZ*1;
            Brief(draw.Light($"Crushed {m}",body,2.4f,light,Surface.Starburst,.9f),L-.02f,.28f,.3f);
            Brief(draw.Floor($"Slowed {m}",W(Places[m])+SZ*.1f,2.8f,main,Surface.Wave,.8f),L,.45f,.2f).Lavish=true;
            var glint=draw.Light($"Glint {m}",body,.9f,light,Surface.Spark,1);
            Arc(glint,body,home,1.5f,10);
            Brief(glint,L+.06f+.04f*n,.42f,.6f);
            var tail=draw.Light($"Glint tail {m}",body,.7f,main,Surface.Starburst,.7f);
            Arc(tail,body,home,1.5f,10);
            Brief(tail,L+.09f+.04f*n,.42f,.6f);tail.Lavish=true;
            n++;
        }
        Brief(draw.Light("Taken",home,2.4f,light,Surface.Corona,.8f),L+.45f,.4f,.4f);
        draw.Lasts(L+.95f);
        Quake(c,born+.06f,.06f,.3f);
        return born+grip;
    }

    // ── Treant · Bough Smash · burl-knuckled bough ───────────────────────────
    // The treant's arm lengthens into a leafy bough with a burl for a fist. It
    // comes down once, and bark chips and the halves of a plate scatter.
    float F35BoughSmash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.24f,.14f),burl=Rgb(.48f,.31f,.16f),leaf=Rgb(.24f,.52f,.2f),sap=Rgb(.92f,.6f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),blow=hit-born;
        foreach(int m in c.Marks){
            float chest=F33Chest(m);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.03f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The bough swings on one joint behind the blow. It is written lying on the target.
            var root=new Vector3(-2,.15f,chest+.8f);
            var knot=new Vector3(-.36f,0,chest+.12f);
            var swing=s.Hub("Swing",root);
            swing.Hinge=SY;swing.Turn.AddRange([(0,-56),(blow-.13f,-64),(blow,5),(blow+.08f,0),(blow+.3f,-10)]);
            swing.GrowFrom=.25f;swing.Duration=.16f;
            Piece B(Piece p){On(p,swing);p.FadeIn=.07f;p.EndAtDuration=true;p.Duration=blow+.4f-p.StartAt;p.FadeOut=.1f;return p;}
            B(s.Limb("Bough",root,knot,.3f,bark,Surface.Bark)).Segments=10;
            B(s.Limb("Twig",root.Lerp(knot,.45f),root.Lerp(knot,.62f)+new Vector3(.1f,.45f,.4f),.12f,bark,Surface.Bark)).Segments=6;
            B(s.Ovoid("Burl",knot,SZ,.66f,.6f,burl,Surface.Bark));
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                B(s.Ovoid($"Knot {i}",knot+new Vector3(.24f*MathF.Cos(a),.24f*MathF.Sin(a),-.12f+.14f*i),SZ,.3f,.28f,bark,Surface.Bark)).StartAt=.02f*i;
                B(s.Ovoid($"Sap {i}",knot+new Vector3(.3f*MathF.Cos(a+1),.3f*MathF.Sin(a+1),.1f-.12f*i),SZ,.14f,.2f,sap,Surface.Plasma)).StartAt=.04f+.02f*i;
            }
            for(int i=0;i<5;i++){
                var at=root.Lerp(knot,.2f+.16f*i)+SZ*.1f;
                var frond=B(K9Card(s,$"Leaf {i}",at,.34f,.5f,leaf,Surface.Leaf,new(-35+20*(i%2),0,40+70*i)));
                frond.StartAt=.03f+.02f*i;frond.Lavish=i%2==1;
            }
            B(s.Light("Sap light",knot,1.3f,sap,Surface.Corona,.5f)).StartAt=.08f;
            // The target's plate shows whole for a moment, then splits under the burl.
            for(int side=-1;side<=1;side+=2){
                var home=new Vector3(-.05f,side*.24f,chest);
                var half=s.Ovoid($"Plate {side}",home,SX,.56f,.09f,sap,Surface.Bronze);
                half.Path.AddRange([home,home,home+new Vector3(.3f,side*.75f,.45f),new Vector3(.4f,side*1.3f,.1f)]);
                half.PathAt.AddRange([0,blow-.06f,blow+.12f,blow+.36f]);
                half.StartAt=.06f;half.FadeIn=.08f;half.EndAtDuration=true;half.Duration=blow+.42f;half.FadeOut=.1f;
            }
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.5f;
                var chip=s.Add($"Bark chip {i}",Shape.BevelBlock,default,.2f+.04f*(i%3),.1f,i%3==0?burl:bark,Surface.Bark,new(i*45,20,i*70));
                Arc(chip,knot,new Vector3(-.3f+1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.1f),.6f+.2f*(i%3),8);
                Brief(chip,blow+.01f*i,.42f);chip.SwingDegrees=300;chip.Lavish=i>3;
            }
            for(int i=0;i<3;i++){
                var fall=K9Card(s,$"Shed leaf {i}",default,.3f,.42f,leaf,Surface.Leaf,new(-70,0,i*100));
                Arc(fall,knot+SZ*.3f,new Vector3(-.4f+.9f*MathF.Cos(i*2.2f),.9f*MathF.Sin(i*2.2f),.08f),.5f,8);
                Brief(fall,blow+.03f*i,.55f);fall.SwingDegrees=160;fall.Lavish=i>0;
            }
            Brief(s.Light("Blow",new(-.2f,0,chest),2.3f,light,Surface.Starburst,.95f),blow-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.8f,main,Surface.Wave,.8f),blow,.4f,.25f);
            var dust=s.Light("Dust",new(-.2f,0,.4f),1.7f,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
            Brief(dust,blow+.03f,.55f,.5f);dust.Travel=SZ*.6f;
            s.Lasts(blow+.62f);
        }
        return hit;
    }

    // ── Treant · Bark Ward · knothole shield ─────────────────────────────────
    // One great oval of bark with two knotholes and a split rises before the
    // party and moss creeps over it. A leaf-green glow passes from it to each
    // ally and it sinks back.
    float F35BarkWard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.24f,.14f),ridge=Rgb(.23f,.15f,.09f),moss=Rgb(.3f,.5f,.18f),lichen=Rgb(.86f,.5f,.14f),hollow=Rgb(.06f,.04f,.03f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),L=hit-born,give=L-.25f;
        c.Beats(formed:born+.55f,act:born+give,settle:hit+.1f,end:hit+1);
        var face=c.Facing.Normalized();
        var seat=K9Open(c.Centre+face*2,1.2f,face);
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(face),size);
        Ground(s,Vector3.Zero,3.2f,main,light,false,L+.9f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.3f,.05f,.35f,L+.5f,.36f);
        Piece R(Piece p)=>On(p,rise);
        // Three overlapping rounds make one tall oval, thin from front to back.
        float[] heights=[.75f,1.4f,2.15f],widths=[1.7f,2.3f,1.9f];
        for(int i=0;i<3;i++)
            R(s.Ovoid($"Bark {i}",new(0,0,heights[i]),SX,widths[i],.5f,bark,Surface.Bark)).StartAt=.03f*i;
        for(int i=-2;i<=2;i++){
            float y=i*.34f;
            var rib=R(s.Limb($"Ridge {i}",new(.24f,y,.35f),new(.24f,y*.8f,2.85f-.3f*Math.Abs(i)),.13f,ridge,Surface.Bark));
            rib.Segments=6;rib.StartAt=.06f+.02f*Math.Abs(i);rib.Lavish=i%2!=0;
        }
        for(int side=-1;side<=1;side+=2){
            var eye=new Vector3(.27f,side*.42f,2.05f);
            R(s.Ovoid($"Knothole {side}",eye,SX,.34f,.1f,hollow,Surface.Runestone)).StartAt=.1f;
            var lid=R(s.Add($"Knot ring {side}",Shape.Torus,eye,.44f,.44f,ridge,Surface.Bark,new(0,90,0)));
            lid.Thickness=.24f;lid.Segments=14;lid.StartAt=.1f;
        }
        R(s.Limb("Split",new(.28f,-.03f,.85f),new(.28f,.05f,1.6f),.11f,hollow,Surface.Runestone)).StartAt=.12f;
        // Moss creeps up the face once the shield stands.
        for(int i=0;i<6;i++){
            var at=new Vector3(.27f,.62f*MathF.Sin(i*2.3f),.45f+.4f*i);
            var patch=R(s.Ovoid($"Moss {i}",at,SX,.52f-.03f*i,.1f,moss,Surface.Plasma));
            patch.StartAt=.36f+.05f*i;patch.FadeIn=.1f;patch.Sizes.AddRange([(0,.15f),(.22f,1)]);
            var spot=R(s.Ovoid($"Lichen {i}",at+new Vector3(.04f,.3f*MathF.Cos(i*1.7f),.2f),SX,.16f,.06f,lichen,Surface.Plasma));
            spot.StartAt=.42f+.05f*i;spot.Lavish=i%2==1;
        }
        var glow=R(s.Light("Heartwood",new(.4f,0,1.5f),3.2f,light,Surface.Corona,.7f));
        Brief(glow,give-.08f,.5f,.4f);
        Brief(s.Floor("Ward ring",new(0,0,.1f),5,main,Surface.Wave,.75f),give,.5f,.2f);
        s.Lasts(L+.9f);
        // The glow leaves the bark and lands on each ally.
        var gift=c.Stage(born,Vector3.Zero);
        var from=W(seat)+SZ*(1.6f*size);
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var mote=gift.Light($"Green glow {m}",from,1.3f,light,Surface.Spark,1);
            Arc(mote,from,foot+SZ*1.1f,1.2f,10);
            Brief(mote,give,L-give,.6f);mote.FadeOut=.05f;
            var tail=gift.Light($"Glow tail {m}",from,.9f,main,Surface.Starburst,.7f);
            Arc(tail,from,foot+SZ*1.1f,1.2f,10);
            Brief(tail,give+.03f,L-give,.6f);tail.Lavish=true;
            Brief(gift.Light($"Barked {m}",foot+SZ*1.1f,2.3f,light,Surface.Starburst,.75f),L,.4f,.4f);
            Brief(gift.Floor($"Rooted {m}",foot+SZ*.08f,2.6f,main,Surface.Wave,.8f),L,.5f,.3f);
            // A hoop of bark settles round the feet for a moment.
            var hoop=gift.Add($"Bark hoop {m}",Shape.Torus,foot+SZ*.14f,1.5f,1.5f,bark,Surface.Bark);
            hoop.Thickness=.08f;hoop.Segments=18;
            hoop.Path.AddRange([foot-SZ*.3f,foot+SZ*.14f]);hoop.PathAt.AddRange([0,.12f]);
            Brief(hoop,L,.75f);hoop.FadeOut=.12f;
            var tuft=gift.Ovoid($"Moss hoop {m}",foot+new Vector3(.7f,.2f,.2f),SZ,.3f,.14f,moss,Surface.Plasma);
            Brief(tuft,L+.08f,.65f,.3f);tuft.Lavish=true;
        }
        gift.Lasts(L+.85f);
        return born+give;
    }

    // ── Treant · Ivy Snare · ivy runners ─────────────────────────────────────
    // Ivy runners race along the ground from the treant and climb each foe's
    // weapon arm. They tug toward the treant, their leaves open, and they dry
    // and drop.
    float F35IvySnare(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivy=Rgb(.2f,.5f,.2f),stem=Rgb(.46f,.12f,.2f),berry=Rgb(.25f,.34f,.82f),dry=Rgb(.45f,.36f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),L=hit-born,tug=L-.2f,gone=L+.5f;
        c.Beats(formed:born+.55f,act:born+tug,settle:hit+.15f,end:hit+1);
        var s=c.Stage(born,Vector3.Zero);
        var from=W(c.Source+K9Dir(c)*.6f);
        Brief(s.Floor("Rooted",from+SZ*.08f,2.6f,main,Surface.Wave,.8f),0,.4f,.2f);
        // A part that sprouts fast and then stays until the vine dries.
        Piece Grown(Piece p,float start){p.StartAt=start;p.Sizes.AddRange([(0,.06f),(.09f,1)]);p.EndAtDuration=true;p.Duration=gone-start;p.FadeOut=.14f;return p;}
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var run=foot-from;
            float far=Math.Max(.5f,run.Length()),arm=F33Chest(m)+.15f;
            var along=run/far;
            var across=new Vector3(-along.Y,along.X,0);
            // The runner crosses the floor in five lengths, each a little off the line.
            var last=from+SZ*.1f;
            for(int i=1;i<=5;i++){
                float t=i/5f,start=.05f+.085f*(i-1)+.02f*n;
                var next=from+along*((far-.4f)*t)+across*(.26f*MathF.Sin(t*MathF.Tau+n))+SZ*.1f;
                Grown(s.Limb($"Runner {m}/{i}",last,next,.1f,stem,Surface.Bark),start).Segments=6;
                var blade=Grown(K9Card(s,$"Runner leaf {m}/{i}",next,.3f,.4f,ivy,Surface.Leaf,new(-58,0,i*130+n*40)),start+.06f);
                blade.Lavish=i%2==0;
                last=next;
            }
            // At the foe it climbs the weapon arm on a carrier that gives the tug.
            var rest=foot+SZ*.1f;
            var pull=s.Hub($"Pull {m}",rest);
            pull.Path.AddRange([rest,rest,rest-along*.26f,rest]);pull.PathAt.AddRange([0,tug,L,L+.16f]);
            float reached=.05f+.085f*5+.02f*n;
            for(int k=1;k<=3;k++){
                float a=n+k*1.7f,start=reached+.05f*(k-1);
                var next=foot+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.1f+arm*k/3);
                On(Grown(s.Limb($"Climb {m}/{k}",last,next,.09f,stem,Surface.Bark),start),pull).Segments=6;
                var open=On(K9Card(s,$"Climb leaf {m}/{k}",next,.32f,.44f,ivy,Surface.Leaf,new(-40,0,Mathf.RadToDeg(a)+90)),pull);
                open.StartAt=start+.05f;open.EndAtDuration=true;open.Duration=gone-open.StartAt;open.FadeOut=.14f;
                // The leaves stay half shut until the tug.
                open.Sizes.AddRange([(0,.1f),(.08f,.45f),(L-.05f-open.StartAt,.45f),(L+.07f-open.StartAt,1.2f),(L+.22f-open.StartAt,1)]);
                if(n<3&&k>1){
                    var fruit=On(s.Ovoid($"Berry {m}/{k}",next+new Vector3(.06f,.06f,-.08f),SZ,.13f,.13f,berry,Surface.Plasma),pull);
                    fruit.StartAt=start+.1f;fruit.EndAtDuration=true;fruit.Duration=gone-fruit.StartAt;fruit.Lavish=k==3;
                }
                last=next;
            }
            Brief(s.Light($"Tugged {m}",foot+SZ*arm,2,light,Surface.Starburst,.85f),L-.02f,.26f,.3f);
            Brief(s.Floor($"Held {m}",foot+SZ*.09f,2.8f,main,Surface.Wave,.85f),L,.45f,.25f);
            // Dried leaves fall where the vine lets go.
            for(int i=0;i<3;i++){
                var husk=K9Card(s,$"Dry leaf {m}/{i}",default,.28f,.38f,dry,Surface.Leaf,new(-70,0,i*110));
                Arc(husk,foot+SZ*(arm-.2f*i),foot+new Vector3(.6f*MathF.Cos(i*2.1f+n),.6f*MathF.Sin(i*2.1f+n),.08f),.2f,6);
                Brief(husk,gone-.12f+.04f*i,.45f);husk.SwingDegrees=140;husk.Lavish=i>0;
            }
            n++;
        }
        s.Lasts(gone+.4f);
        return born+tug;
    }

    // ── Treant · Ironbark · ironbound bole ───────────────────────────────────
    // A great oak bole rises among the enemy and iron hoops drop round it one by
    // one. Each hoop bursts bark plates outward into the foes, and the plates
    // fly on to stand before each ally.
    float F35Ironbark(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color oak=Rgb(.4f,.27f,.15f),deep=Rgb(.26f,.17f,.1f),iron=Rgb(.3f,.38f,.56f),moss=Rgb(.28f,.48f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),L=hit-born;
        float[] drops=[L-.5f,L-.25f,L],bands=[2.05f,1.4f,.75f];
        c.Beats(formed:born+.55f,act:born+drops[0]-.1f,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Centre,1.3f,-dir);
        const float size=1.25f;
        var s=c.Stage(born,spot,Heading(dir),size);
        Ground(s,Vector3.Zero,3.6f,main,light,false,L+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.05f,.4f,L+.72f,.38f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Bole",new(0,0,-.3f),new(0,0,2.6f),1.45f,oak,Surface.Bark)).Segments=14;
        R(s.Ovoid("Moss cap",new(0,0,2.6f),SZ,1.4f,.3f,moss,Surface.Plasma)).StartAt=.1f;
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.3f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var flare=R(s.Limb($"Root {i}",radial*.45f+SZ*.6f,radial*1.3f-SZ*.1f,.56f,deep,Surface.Bark,kind:Shape.Cone));
            flare.Segments=8;flare.StartAt=.04f*i;
            if(i>2)continue;
            // Three broken limbs make the crown.
            var stub=R(s.Limb($"Limb {i}",radial*.35f+SZ*2.4f,radial*.8f+SZ*(2.85f+.1f*i),.42f,oak,Surface.Bark));
            stub.Segments=8;stub.StartAt=.1f+.04f*i;
            R(s.Ovoid($"Limb moss {i}",radial*.8f+SZ*(2.9f+.1f*i),SZ,.5f,.24f,moss,Surface.Plasma)).StartAt=.16f+.04f*i;
            var leafy=R(K9Card(s,$"Leaf {i}",radial*.75f+SZ*(2.85f+.1f*i),.5f,.62f,moss,Surface.Leaf,new(-30,0,Mathf.RadToDeg(a)+90)));
            leafy.StartAt=.2f+.04f*i;leafy.Lavish=i==1;
        }
        float fling=Math.Max(2,c.Spread/size);
        for(int i=0;i<3;i++){
            float when=drops[i],height=bands[i];
            // Each hoop falls from above and clamps where it lands.
            var hoop=R(s.Add($"Hoop {i}",Shape.Torus,new(0,0,height),1.62f,1.62f,iron,Surface.Bronze));
            hoop.Thickness=.1f;hoop.Segments=24;hoop.StartAt=when-.22f;hoop.FadeIn=.06f;
            hoop.Path.AddRange([new(0,0,4.6f),new(0,0,height)]);hoop.PathAt.AddRange([0,.22f]);
            Brief(s.Light($"Clang {i}",new(0,0,height),3+1.2f*i,i==2?light:iron*1.6f,Surface.Starburst,.9f),when-.02f,.26f,.3f);
            Brief(s.Floor($"Hoop ring {i}",new(0,0,.1f+.02f*i),i==2?2*fling+1:4+i,i==2?light:main,Surface.Wave,.8f),when,.45f,.15f);
            // The squeeze throws bark plates outward. The last volley reaches the enemy.
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+i*.7f,far=i==2?fling:1.7f+.3f*i;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var plate=s.Ovoid($"Bark plate {i}/{k}",radial*.75f+SZ*height,radial,.5f,.1f,k%2==0?oak:deep,Surface.Bark);
                Arc(plate,radial*.75f+SZ*height,radial*far+SZ*.5f,.5f,8);
                Brief(plate,when+.01f*k,i==2?.3f:.36f);plate.SwingDegrees=200;plate.Lavish=k%2==1;
            }
        }
        s.Lasts(L+1.12f);
        foreach(int m in c.Marks){
            var struck=c.Stage(hit,Places[m]);
            Brief(struck.Light("Struck",new(0,0,1),2.4f,light,Surface.Starburst,.9f),0,.28f,.3f);
            Brief(struck.Floor("Shock",new(0,0,.12f),3,main,Surface.Wave,.85f),0,.42f,.2f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+m;
                var chip=struck.Add($"Splinter {i}",Shape.BevelBlock,default,.3f,.1f,i==1?iron:oak,i==1?Surface.Bronze:Surface.Bark,new(i*50,20,i*80));
                Arc(chip,new(0,0,.9f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.6f,8);
                Brief(chip,.02f*i,.45f);chip.SwingDegrees=300;chip.Lavish=i>0;
            }
            struck.Lasts(.6f);
        }
        // The plates fly on and stand, hooped in iron, before each ally.
        var ward=c.Stage(born,Vector3.Zero);
        var source=W(spot)+SZ*(1.4f*size);
        var toward=W(c.Facing.Normalized());
        foreach(int a in F33Allies(c)){
            var post=W(Places[a])+toward*.8f+SZ*.72f;
            var carry=ward.Hub($"Plate {a}",post);
            Arc(carry,source,post,1.5f,10);
            carry.Origin=post;carry.StartAt=L+.06f;carry.Duration=.4f;
            Piece P(Piece p){On(p,carry);p.FadeIn=.06f;return p;}
            P(ward.Ovoid($"Bark shield {a}",post,toward,1.05f,.16f,oak,Surface.Bark));
            var rim=P(ward.Add($"Iron rim {a}",Shape.Torus,post,1.05f,1.05f,iron,Surface.Bronze,Aim(toward)));
            rim.Thickness=.09f;rim.Segments=18;
            P(ward.Ovoid($"Shield moss {a}",post+toward*.1f+new Vector3(0,0,.2f),toward,.36f,.08f,moss,Surface.Plasma)).Lavish=true;
            Brief(ward.Floor($"Warded {a}",W(Places[a])+SZ*.08f,2.5f,main,Surface.Wave,.8f),L+.46f,.5f,.3f);
            Brief(ward.Light($"Set {a}",post,1.8f,light,Surface.Starburst,.7f),L+.44f,.3f,.4f).Lavish=true;
        }
        ward.Lasts(L+1.15f);
        Quake(c,born+.06f,.06f,.3f);Quake(c,born+drops[0],.04f,.15f);Quake(c,born+drops[1],.04f,.15f);
        return born+drops[0];
    }

    // ── Treant · Taproot · sap-tapping stump ─────────────────────────────────
    // Dark only. A black stump breaks up among the enemy and hollow thorn spouts
    // extend from it to each foe. Wine-red sap runs back in beads and drips into
    // the stump's hollow, then one pulse runs under the ground to the treant.
    float F35Taproot(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.07f,.06f,.09f),charred=Rgb(.14f,.11f,.15f),wine=Rgb(.56f,.07f,.17f),fel=Rgb(.42f,.95f,.3f),fungus=Rgb(.2f,.5f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),L=hit-born,tap=L-.42f;
        c.Beats(formed:born+.5f,act:born+tap,settle:hit+.5f,end:hit+1.35f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Centre,1.3f,-dir);
        var s=c.Stage(born,Vector3.Zero);
        var seat=W(spot);
        var home=W(c.Source);
        Ground(s,seat,3.2f,wine,fel,false,L+1.2f);
        var rise=K9Rise(s,"Rise",seat,2.2f,.05f,.35f,L+.88f,.34f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Stump",seat-SZ*.3f,seat+SZ*1.15f,1.5f,obsidian,Surface.Bark)).Segments=12;
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var jag=R(s.Limb($"Jag {i}",seat+radial*.58f+SZ*1.05f,seat+radial*.66f+SZ*(1.42f+.14f*(i%3)),.4f,charred,Surface.Bark,kind:Shape.Cone));
            jag.Segments=6;jag.StartAt=.03f*i;
            if(i>4)continue;
            var claw=R(s.Limb($"Root {i}",seat+radial*.5f+SZ*.5f,seat+radial*1.5f-SZ*.1f,.5f,obsidian,Surface.Bark,kind:Shape.Cone));
            claw.Segments=8;claw.StartAt=.04f*i;
            // Shelf fungus and a wine seam between the roots.
            var shelf=R(s.Ovoid($"Fungus {i}",seat+radial.Rotated(SZ,.6f)*.8f+SZ*(.5f+.14f*i),SZ,.44f,.12f,fungus,Surface.Plasma));
            shelf.StartAt=.3f+.04f*i;shelf.Lavish=i%2==1;
            var seam=R(s.Limb($"Seam {i}",seat+radial.Rotated(SZ,-.5f)*.77f+SZ*.2f,seat+radial.Rotated(SZ,-.5f)*.77f+SZ*1,.1f,wine,Surface.Plasma,.8f));
            seam.StartAt=.34f+.04f*i;seam.FadeIn=.2f;seam.Lavish=i>2;
        }
        // The hollow holds a little sap and fills as the beads arrive.
        var pool=R(s.Add("Sap pool",Shape.Disc,seat+SZ*1.12f,1.15f,1.15f,wine,Surface.Stud,new(90,0,0),.9f));
        pool.StartAt=.3f;pool.FadeIn=.2f;pool.Sizes.AddRange([(0,.45f),(L-.3f,.45f),(L+.25f,1.05f)]);
        R(s.Light("Hollow light",seat+SZ*1.3f,1.8f,fel,Surface.Corona,.55f)).StartAt=.36f;
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var chest=foot+SZ*F33Chest(m);
            var flat=foot-seat;flat.Z=0;
            var lip=seat+flat.Normalized()*.62f+SZ;
            // A hollow thorn grows from the rim to the foe, and draws back when it has drunk.
            var spout=s.Limb($"Spout {m}",lip,chest,.2f,obsidian,Surface.Runestone,kind:Shape.Cone);
            spout.Segments=8;spout.StartAt=tap;spout.EndAtDuration=true;spout.Duration=L+.8f-tap;spout.FadeOut=.06f;
            spout.Sizes.AddRange([(0,.04f),(.36f,1),(L+.56f-tap,1),(L+.78f-tap,.04f)]);
            Brief(s.Streak($"Sap line {m}",lip,chest,.3f,wine,.75f),L,.56f).FadeIn=.08f;
            Brief(s.Light($"Tapped {m}",chest,2.3f,wine*1.5f,Surface.Starburst,.9f),L-.02f,.28f,.3f);
            Brief(s.Floor($"Withered {m}",foot+SZ*.1f,2.8f,fel,Surface.Wave,.7f),L,.45f,.2f).Lavish=true;
            for(int j=0;j<3;j++){
                float start=L+.02f+.12f*j+.03f*n;
                var bead=s.Ovoid($"Bead {m}/{j}",chest,SZ,.22f,.22f,wine,Surface.Plasma);
                bead.Path.AddRange([chest,lip,seat+SZ*1.65f,seat+SZ*1.15f]);bead.PathAt.AddRange([0,.3f,.38f,.46f]);
                Brief(bead,start,.48f);bead.FadeOut=.04f;bead.Lavish=j==1;
                var shine=s.Light($"Bead light {m}/{j}",chest,.6f,wine*1.6f,Surface.Spark,.9f);
                shine.Path.AddRange(bead.Path);shine.PathAt.AddRange(bead.PathAt);
                Brief(shine,start,.48f);shine.Lavish=j>0;
            }
            n++;
        }
        Brief(s.Light("Gulp",seat+SZ*1.3f,3,wine*1.5f,Surface.Corona,.8f),L+.45f,.4f,.4f);
        // One pulse runs under the floor from the stump to the treant.
        var sent=L+.56f;
        var pulse=s.Floor("Root pulse",seat+SZ*.09f,1.7f,fel,Surface.Stud,.8f);
        pulse.Path.AddRange([seat+SZ*.09f,home+SZ*.09f]);
        Brief(pulse,sent,.34f);pulse.FadeOut=.06f;
        Brief(s.Streak("Root line",seat+SZ*.1f,home+SZ*.1f,.5f,wine,.7f),sent,.45f).FadeIn=.1f;
        Brief(s.Light("Fed",home+SZ*1.1f,2.6f,fel,Surface.Starburst,.8f),sent+.32f,.4f,.4f);
        Brief(s.Floor("Fed ring",home+SZ*.08f,2.8f,wine*1.4f,Surface.Wave,.8f),sent+.32f,.5f,.3f);
        for(int i=0;i<4;i++){
            var mote=s.Light($"Mote {i}",home+new Vector3(.4f*MathF.Cos(i*1.6f),.4f*MathF.Sin(i*1.6f),.3f),.4f,fel,Surface.Spark,.9f);
            Brief(mote,sent+.34f+.04f*i,.5f);mote.Travel=SZ*1.6f;mote.Lavish=i>1;
        }
        s.Lasts(L+1.26f);
        Quake(c,born+.06f,.06f,.3f);
        return born+tap;
    }
}
