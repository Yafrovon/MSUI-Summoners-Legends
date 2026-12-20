using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The fourth slot of the families that have one: two skills a unit chooses and two passives that fire on an
// event and then rest. A passive's cast plays at its owner through Proc, outside any turn, so it is short and
// nobody swings. The passives that are always on have no cast: they change what another move does.
public partial class Valley
{
    static Sculptor[] FourthsTable()=>[
        new("kind:16:3","gold hoard",(v,c)=>v.F16HoardsWrath(c),.22f),
        new("kind:81:3","root ring",(v,c)=>v.F81DeepRoots(c),.08f),
        new("kind:0:3","tower shield",(v,c)=>v.F0LastBastion(c),0),
        new("kind:86:3","blood trail",(v,c)=>v.F86BloodScent(c),0)];
    // Feet of every unit on the caster's side. Enemy ids are negative.
    IEnumerable<int> FourthSide(Casting c)=>Places.Keys.Where(id=>id<0==c.Who.Enemy);

    // Hoard's Wrath · gold hoard. A heap of the dragon's gold heaves up between the lines with a chest half
    // buried in it. The lid is thrown open, a fountain of coins goes up and an ingot comes down on every foe.
    // A gold wind then runs back over the party and quickens it.
    float F16HoardsWrath(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.95f,.72f,.2f),dull=Rgb(.62f,.42f,.12f),ruby=Rgb(.78f,.1f,.18f),oak=Rgb(.36f,.21f,.1f),iron=Rgb(.3f,.36f,.48f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),open=hit-.5f-born,land=hit-born;
        c.Beats(formed:born+.5f,act:born+open,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source.Lerp(c.Centre,.45f),1.6f,new Vector3(0,0,-1));
        const float size=1.2f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,3.8f,main,light,false,land+1.15f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2,.05f,.42f,land+.55f,.4f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Heap",new(0,0,.3f),SZ,3.2f,1.3f,dull,Surface.Mint));
        R(s.Ovoid("Crest",new(.15f,0,.7f),SZ,2,1.1f,gold,Surface.Mint));
        for(int i=0;i<12;i++){
            float a=i*2.399963f,r=.5f+.085f*i,z=.95f-.055f*i;
            var coin=R(s.Add($"Coin {i}",Shape.Cylinder,new(r*MathF.Cos(a),r*MathF.Sin(a),z),.42f,.07f,gold,Surface.Mint,new(20+i*9,i*31,0)));
            coin.Segments=12;coin.StartAt=.1f+.02f*i;coin.Lavish=i%3==2;
        }
        for(int i=0;i<3;i++){
            float a=i*2.1f+.8f;
            R(s.Ovoid($"Ruby {i}",new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.72f),SZ,.3f,.34f,ruby,Surface.Plasma)).StartAt=.2f+.04f*i;
        }
        // The chest sits in the gold. Its lid is hinged at the back and is thrown open by what is inside.
        var box=new Vector3(-.35f,.25f,1.15f);
        R(s.Add("Chest",Shape.BevelBlock,box,1.1f,.6f,oak,Surface.Runestone)).StartAt=.16f;
        for(int side=-1;side<=1;side+=2)
            R(s.Add($"Strap {side}",Shape.BevelBlock,box+SX*(.32f*side),.16f,.64f,iron,Surface.Runestone)).StartAt=.2f;
        var lid=R(s.Hub("Lid",box+new Vector3(0,.3f,.3f)));
        lid.Hinge=SX;lid.Turn.AddRange([(0,0),(open-.06f,0),(open+.08f,-115),(land+.3f,-115)]);
        On(s.Add("Lid plank",Shape.BevelBlock,box+SZ*.36f,1.1f,.28f,oak,Surface.Runestone),lid).StartAt=.18f;
        On(s.Ovoid("Lock",box+new Vector3(0,-.32f,.3f),SZ,.2f,.24f,gold,Surface.Bronze),lid).StartAt=.22f;
        var glow=R(s.Light("Hoard light",box+SZ*.5f,2.6f,gold,Surface.Corona,.6f));
        glow.StartAt=.35f;glow.FadeIn=.3f;glow.Sizes.AddRange([(0,1),(open-.1f,1.2f),(open+.05f,2.2f),(open+.5f,1.2f)]);
        Brief(s.Streak("Fountain",box+SZ*.3f,box+SZ*3.4f,1.5f,gold,.9f),open,.5f,.3f);
        Brief(s.Light("Thrown open",box+SZ*.5f,5,light,Surface.Starburst,1),open-.02f,.34f,.3f);
        for(int i=0;i<14;i++){
            float a=i*2.399963f,far=1.4f+.4f*(i%4);
            var flung=s.Add($"Flung coin {i}",Shape.Cylinder,default,.36f,.06f,gold,Surface.Mint,new(0,0,i*47));
            flung.Segments=12;
            Arc(flung,box+SZ*.4f,new(far*MathF.Cos(a),far*MathF.Sin(a),.08f),2.2f+.4f*(i%3),8);
            Brief(flung,open+.015f*i,.6f+.05f*(i%3));flung.SwingDegrees=(i%2*2-1)*700;flung.Lavish=i%2==1;
        }
        s.Lasts(land+1.1f);
        // One ingot for each foe, thrown from the chest to land on the hit.
        var air=c.Stage(born,Vector3.Zero);
        var top=W(seat)+SZ*(1.6f*size);
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            float leave=open+.04f*(n%3);
            var bar=air.Add($"Ingot {m}",Shape.BevelBlock,top,.7f,.34f,gold,Surface.Mint,new(0,20,n*40));
            Arc(bar,top,foot+SZ*.7f,3.2f+.3f*(n%3),10);
            Brief(bar,leave,land-leave+.02f);bar.FadeOut=0;bar.SwingDegrees=420;
            var shine=air.Light($"Ingot light {m}",top,1.4f,gold,Surface.Spark,.85f);
            shine.Path.AddRange(bar.Path);Brief(shine,leave,land-leave+.02f);shine.Lavish=true;
            Brief(air.Light($"Struck {m}",foot+SZ*.8f,3,light,Surface.Starburst,.95f),land-.02f,.3f,.3f);
            Brief(air.Floor($"Dent {m}",foot+SZ*.09f,2.8f,gold,Surface.Fracture,.9f),land,.9f);
            Brief(air.Floor($"Ring {m}",foot+SZ*.12f,3.4f,main,Surface.Wave,.85f),land,.45f,.2f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;
                var chip=air.Add($"Spill {m}/{i}",Shape.Cylinder,default,.3f,.05f,gold,Surface.Mint,new(0,0,i*60));
                chip.Segments=10;
                Arc(chip,foot+SZ*.7f,foot+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.06f),.9f,6);
                Brief(chip,land+.01f*i,.5f);chip.SwingDegrees=500;chip.Lavish=i>1;
            }
            n++;
        }
        // The gold wind: a ring under each ally and a streak up through it.
        foreach(int id in FourthSide(c)){
            var foot=W(Places[id]);
            Brief(air.Floor($"Quick ring {id}",foot+SZ*.08f,2.6f,gold,Surface.Wave,.8f),land+.22f,.5f,.3f);
            Brief(air.Streak($"Quickened {id}",foot+SZ*.2f,foot+SZ*2.2f,.7f,light,.7f),land+.26f,.4f,.5f).Lavish=true;
        }
        air.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+.06f,.06f,.35f);
        return born+open-.1f;
    }

    // Deep Roots · root ring. Eight roots break ground in a ring round the ancient and arch in over it, and
    // two of them hold a slab of bark before it: the shield. A root fist punches up before each foe and
    // beckons it: the taunt. On the hit the ring clenches.
    float F81DeepRoots(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.42f,.28f,.15f),dark=Rgb(.25f,.17f,.1f),moss=Rgb(.3f,.52f,.2f),sap=Rgb(.95f,.7f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),close=hit-born;
        c.Beats(formed:born+.5f,act:hit-.16f,settle:hit+.1f,end:hit+1.2f);
        float girth=Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,2)*.55f,1.3f,2.2f);
        var dir=K9Dir(c);
        var s=c.Stage(born,c.Source,Heading(dir));
        Ground(s,Vector3.Zero,2*girth+1.6f,main,light,false,close+1.15f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*girth;
            var root=s.Hub($"Root {i}",foot);
            root.Path.AddRange([foot-SZ*2.2f,foot,foot,foot-SZ*2.4f]);
            root.PathAt.AddRange([.03f*i,.3f+.03f*i,close+.6f,close+.95f]);
            root.Hinge=tangent;
            root.Turn.AddRange([(0,0),(close-.16f,0),(close,-24),(close+.12f,-16),(close+.6f,-16)]);
            Vector3 knee=foot+radial*.2f+SZ*.85f,elbow=foot-radial*.15f+SZ*1.6f,tip=foot-radial*.6f+SZ*2.1f;
            On(s.Limb($"Trunk {i}",foot-SZ*.2f,knee,.5f,i%2==0?bark:dark,Surface.Bark),root).Segments=8;
            On(s.Ovoid($"Knot {i}",knee,SZ,.5f,.5f,dark,Surface.Bark),root);
            On(s.Limb($"Arm {i}",knee,elbow,.38f,bark,Surface.Bark),root).Segments=8;
            On(s.Limb($"Tip {i}",elbow,tip,.26f,i%2==0?dark:bark,Surface.Bark,kind:Shape.Cone),root).Segments=6;
            if(i%2==0)On(s.Ovoid($"Moss {i}",knee+radial*.2f,SZ,.42f,.3f,moss,Surface.Plasma),root).Lavish=i%4==2;
        }
        // The shield: three slabs of bark side by side, with a heart of sap.
        var front=new Vector3(girth+.2f,0,0);
        var plate=s.Hub("Bark shield",front);
        plate.Path.AddRange([front-SZ*2,front,front,front-SZ*2.2f]);
        plate.PathAt.AddRange([.2f,.48f,close+.6f,close+.95f]);
        for(int j=-1;j<=1;j++)
            On(s.Add($"Slab {j}",Shape.BevelBlock,front+new Vector3(0,j*.56f,.95f-.1f*Math.Abs(j)),1.8f-.3f*Math.Abs(j),.56f,j==0?bark:dark,Surface.Bark,new(0,-90,0)),plate);
        On(s.Ovoid("Sap heart",front+new Vector3(.3f,0,1.05f),SX,.4f,.5f,sap,Surface.Plasma),plate);
        On(s.Light("Sap light",front+new Vector3(.35f,0,1.05f),1.6f,sap,Surface.Corona,.7f),plate).FadeIn=.3f;
        Brief(s.Floor("Rooted ring",new(0,0,.1f),2*girth+3,light,Surface.Wave,.85f),close,.5f,.2f);
        Brief(s.Light("Rooted",new(0,0,1.2f),3.4f,light,Surface.Starburst,.8f),close-.02f,.3f,.3f);
        s.Lasts(close+1.1f);
        foreach(int m in c.Marks){
            var back=c.Source-Places[m];back.Y=0;
            var toward=back.LengthSquared()>.01f?back.Normalized():-dir;
            var t=c.Stage(born+.3f,Places[m]+toward*.9f,Heading(toward));
            float at=close-.3f;
            t.Floor("Torn turf",new(0,0,.05f),1.8f,Rgb(.04f,.03f,.02f),Surface.Veil,.65f).Blend=Blend.Alpha;
            var fist=t.Hub("Fist",default);
            fist.Path.AddRange([-SZ*1.4f,Vector3.Zero,Vector3.Zero,-SZ*1.5f]);
            fist.PathAt.AddRange([at-.22f,at-.04f,at+.7f,at+.95f]);
            fist.Hinge=SY;fist.Turn.AddRange([(0,0),(at,0),(at+.12f,-30),(at+.24f,0),(at+.36f,-30),(at+.5f,0)]);
            On(t.Limb("Wrist",new(0,0,-.2f),new(0,0,.7f),.42f,bark,Surface.Bark),fist).Segments=8;
            On(t.Ovoid("Knuckle",new(0,0,.85f),SZ,.6f,.5f,dark,Surface.Bark),fist);
            for(int i=-1;i<=1;i++)
                On(t.Limb($"Finger {i}",new(0,i*.2f,.95f),new(.3f,i*.24f,1.35f),.18f,bark,Surface.Bark,kind:Shape.Cone),fist).Segments=6;
            Brief(t.Floor("Goad",new(-.9f,0,.09f),2.6f,main,Surface.Wave,.85f),at,.5f,.2f);
            Brief(t.Light("Goaded",new(-.9f,0,1.1f),2,light,Surface.Starburst,.8f),at-.02f,.26f,.3f).Lavish=true;
            t.Lasts(at+1);
        }
        Quake(c,born+.06f,.06f,.35f);
        return hit-.2f;
    }

    // Last Bastion · tower shield. When the warrior is struck below half health a steel tower shield drops in
    // front of him and plants, with a ward on the floor behind it. It stands a moment and sinks.
    float F0LastBastion(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.56f,.63f,.76f),rim=Rgb(.9f,.7f,.24f),lion=Rgb(.8f,.16f,.16f);
        float hit=c.Contact;
        c.Beats(formed:hit,act:hit,settle:hit+.1f,end:hit+1.1f);
        float tall=Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,1.8f),1.5f,2.4f);
        var face=c.Facing.Normalized();
        var s=c.Stage(0,c.Source+face*.9f,Heading(face));
        s.Floor("Planted shade",new(0,0,.05f),2.4f,Rgb(.02f,.03f,.05f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var shield=s.Hub("Tower shield",default);
        shield.Path.AddRange([SZ*2.6f,Vector3.Zero,Vector3.Zero,-SZ*(tall+.4f)]);
        shield.PathAt.AddRange([0,hit,hit+.75f,hit+1.05f]);
        Piece P(Piece p)=>On(p,shield);
        // Three steel planks side by side stand for the plate: the kit has no thin slab.
        for(int j=-1;j<=1;j++)
            P(s.Add($"Plank {j}",Shape.BevelBlock,new(0,j*.36f,tall*.5f-.06f*Math.Abs(j)),tall-.12f*Math.Abs(j),.36f,j==0?steel:steel*.85f,Surface.Runestone,new(0,-90,0)));
        P(s.Ovoid("Boss",new(.2f,0,tall*.55f),SX,.5f,.3f,rim,Surface.Bronze));
        for(int k=0;k<2;k++)
            P(s.Limb($"Band {k}",new(.19f,-.56f,tall*(.25f+.5f*k)),new(.19f,.56f,tall*(.25f+.5f*k)),.1f,rim,Surface.Bronze));
        P(s.Ovoid("Crest",new(.2f,0,tall*.82f),SX,.3f,.2f,lion,Surface.Plasma));
        Brief(s.Floor("Ward",new(-.9f,0,.09f),3,main,Surface.Corona,.85f),hit,.9f,.4f);
        Brief(s.Floor("Planted ring",new(0,0,.12f),3.2f,light,Surface.Wave,.85f),hit,.45f,.2f);
        Brief(s.Light("Planted",new(.2f,0,tall*.5f),3,light,Surface.Starburst,.9f),hit-.02f,.3f,.3f);
        for(int i=0;i<3;i++){
            var dust=s.Light($"Dust {i}",new(0,(i-1)*.6f,.3f),1.4f,Rgb(.5f,.46f,.42f),Surface.Smoke,.45f);
            Brief(dust,hit+.02f*i,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i==1;
        }
        s.Lasts(hit+1.1f);
        return hit;
    }

    // Blood Scent · blood trail. When the saber's side fells a foe three red wisps run in along the floor to
    // its muzzle, its eyes flare and a paw mark burns under it as it gathers to spring.
    float F86BloodScent(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color blood=Rgb(.8f,.08f,.1f),dusk=Rgb(.45f,.06f,.12f);
        float hit=c.Contact;
        c.Beats(formed:hit,act:hit,settle:hit+.1f,end:hit+1);
        var face=c.Facing.Normalized();
        float head=Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,1.2f)*.8f,.7f,1.6f);
        var s=c.Stage(0,c.Source,Heading(face));
        Brief(s.Floor("Paw mark",new(0,0,.08f),2.6f,blood,Surface.Pawprint,.9f),0,hit+.9f,.5f);
        var nose=new Vector3(.8f,0,head);
        for(int i=0;i<3;i++){
            var far=new Vector3(4.2f+.5f*i,(i-1)*1.3f,.4f+.3f*i);
            var wisp=s.Light($"Scent {i}",far,1.1f,i==1?blood:dusk,Surface.Smoke,.8f);
            Arc(wisp,far,nose,.7f,10);Brief(wisp,.04f*i,hit+.05f,.9f);
            var thread=s.Streak($"Trail {i}",far,nose,.35f,blood,.6f);
            Brief(thread,.04f*i,hit+.12f);thread.Lavish=i==2;
        }
        Brief(s.Light("Caught",nose,2.2f,blood,Surface.Starburst,.9f),hit-.02f,.3f,.3f);
        for(int side=-1;side<=1;side+=2){
            Brief(s.Light($"Eye {side}",nose+new Vector3(-.15f,side*.16f,.18f),.5f,light,Surface.Spark,1),hit,.7f);
            Brief(s.Streak($"Surge {side}",new(-1.6f,side*.45f,head*.7f),new(.2f,side*.3f,head*.7f),.5f,main,.7f),hit+.02f,.4f,.5f);
        }
        Brief(s.Floor("Quick ring",new(0,0,.1f),3,main,Surface.Wave,.85f),hit,.45f,.2f);
        s.Lasts(hit+.95f);
        return hit;
    }
}
