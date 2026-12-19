using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The five basics every family draws from. They stay short: one small object,
// one clear action, a quick mark on the ground. Melee basics keep the run and
// the swing and build around the blow. Ranged basics throw their object.
public partial class Valley
{
    static Sculptor[] BasicsTable()=>[
        new("basic:Sunder","cleft",(v,c)=>v.BasicSunder(c),.07f,CastMode.Close),
        new("basic:Rend","talons",(v,c)=>v.BasicRend(c),.06f,CastMode.Close),
        new("basic:Fang","jaws",(v,c)=>v.BasicFang(c),.06f,CastMode.Close),
        new("basic:Hex","fetish",(v,c)=>v.BasicHex(c),.04f),
        new("basic:Spark","dart",(v,c)=>v.BasicSpark(c),.05f)];

    // Sunder · cleft. The blow splits the floor: two slabs of rock jut up in a V
    // under the victim with a hot seam between them.
    float BasicSunder(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.36f,.33f,.32f),dark=Rgb(.22f,.2f,.2f);
        float hit=c.Contact;
        foreach(int m in c.Marks){
            var s=c.Stage(hit,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.6f,Rgb(.03f,.02f,.02f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(s.Floor("Split",new(0,0,.08f),2.8f,main,Surface.Fracture,.95f),0,.7f);
            Brief(s.Streak("Seam",new(-1.2f,0,.16f),new(1.3f,0,.16f),.7f,light,.95f),0,.32f,.3f);
            for(int side=-1;side<=1;side+=2){
                var foot=new Vector3(.1f*side,side*.34f,0);
                var top=foot+new Vector3(.12f,side*.5f,.95f);
                var slab=s.Limb($"Slab {side}",foot,top,.62f,side<0?rock:dark,Surface.Runestone);
                slab.Segments=6;
                slab.Path.AddRange([foot-SZ*1.1f,foot,foot,foot-SZ*1.2f]);slab.PathAt.AddRange([0,.07f,.42f,.62f]);
                slab.Duration=.62f;slab.EndAtDuration=true;slab.FadeOut=.08f;
                var tip=s.Limb($"Tip {side}",top-SZ*.1f,top+new Vector3(.05f,side*.12f,.34f),.4f,rock,Surface.Runestone,kind:Shape.Cone);
                tip.Segments=6;
                tip.Path.AddRange([top-SZ*1.2f,top-SZ*.1f,top-SZ*.1f,top-SZ*1.3f]);tip.PathAt.AddRange([0,.07f,.42f,.62f]);
                tip.Duration=.62f;tip.EndAtDuration=true;tip.FadeOut=.08f;
            }
            Brief(s.Light("Blow",new(0,0,.9f),2.4f,light,Surface.Starburst,.95f),-.02f,.22f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.2f+.04f*(i%3),.16f,dark,Surface.Runestone,new(i*40,25,i*70));
                Arc(chip,new(0,0,.3f),new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.1f),.8f+.2f*(i%3),8);
                Brief(chip,.01f*i,.42f);chip.SwingDegrees=260;chip.Lavish=i>2;
            }
            var dust=s.Light("Dust",new(0,0,.4f),1.9f,Rgb(.5f,.45f,.42f),Surface.Smoke,.45f);
            Brief(dust,.02f,.6f,.5f);dust.Travel=SZ*.6f;
            s.Lasts(.75f);
        }
        return hit;
    }

    // Rend · talons. Three bone talons sweep once through the victim and leave
    // three furrows in the floor.
    float BasicRend(Casting c)
    {
        Color main=c.Main,light=c.Light;
        float hit=c.Contact;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-.1f,Places[m],Heading(c.Line));
            var sweep=s.Hub("Sweep",new(0,0,.2f));
            sweep.Hinge=SZ;sweep.Turn.AddRange([(0,-62),(.06f,-62),(.16f,58),(.4f,64)]);
            for(int i=0;i<3;i++){
                float height=.75f+.42f*i,lean=.1f*i;
                var root=new Vector3(-.35f,-1.2f,height);
                var knuckle=new Vector3(.05f-lean,-.72f,height+.18f);
                var point=new Vector3(.2f-lean,-.12f,height-.06f);
                var bone=On(s.Limb($"Talon {i}",root,knuckle,.2f,Bone,Surface.Ivory),sweep);
                bone.StartAt=.015f*i;bone.FadeIn=.05f;
                On(s.Ovoid($"Knuckle {i}",knuckle,SZ,.2f,.2f,Bone,Surface.Ivory),sweep).StartAt=.015f*i;
                On(s.Limb($"Hook {i}",knuckle,point,.17f,Bone,Surface.Ivory,kind:Shape.Cone),sweep).StartAt=.015f*i;
                On(s.Limb($"Hook light {i}",knuckle,point,.24f,main,Surface.Plasma,.5f,Shape.Cone),sweep).StartAt=.015f*i;
                Brief(s.Streak($"Rake {i}",new(-.2f,-1,height),new(.15f,1.05f,height+.08f),.42f,i==1?light:main,.95f),.1f+.012f*i,.26f,.5f);
                var furrow=s.Add($"Furrow {i}",Shape.Rect,new(.05f+.3f*(i-1),0,.07f),.5f,2.3f,main,Surface.Edge,new(90,0,0),.8f);
                Brief(furrow,.12f,.6f);furrow.Lavish=i!=1;
            }
            // The talons are gone as soon as the sweep is over. The furrows stay a moment.
            foreach(var part in s.Pieces.Where(x=>x.Parent==sweep)){part.EndAtDuration=true;part.Duration=.36f-part.StartAt;part.FadeOut=.06f;}
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Brief(s.Light("Tear",new(0,0,1.1f),2.2f,light,Surface.Starburst,.9f),.09f,.2f,.3f);
            s.Lasts(.8f);
        }
        return hit;
    }

    // Fang · jaws. A pair of toothed jaws opens beside the victim and snaps shut on the blow.
    float BasicFang(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gum=Rgb(.34f,.12f,.14f);
        float hit=c.Contact;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-.16f,Places[m],Heading(c.Line));
            var hingeAt=new Vector3(-.75f,0,1.05f);
            for(int jaw=-1;jaw<=1;jaw+=2){
                var hub=s.Hub($"Jaw {jaw}",hingeAt);
                hub.Hinge=SY;
                float open=-jaw*34;
                hub.Turn.AddRange([(0,open),(.1f,open),(.16f,-jaw*2),(.2f,-jaw*7),(.26f,-jaw*2)]);
                hub.GrowFrom=.4f;hub.Duration=.1f;
                // A curved gum line from the hinge to the front, with five teeth pointing at the other jaw.
                Vector3 G(float t)=>hingeAt+new Vector3(1.55f*t,0,jaw*(.16f+.3f*MathF.Sin(t*MathF.PI)));
                for(int j=0;j<4;j++)
                    On(s.Limb($"Gum {jaw}/{j}",G(j/4f)+SY*-.0f,G((j+1)/4f),.26f,gum,Surface.Plasma),hub);
                for(int side=-1;side<=1;side+=2)
                    for(int k=0;k<4;k++){
                        var root=G(.3f+.2f*k)+SY*(side*.2f);
                        float len=k==3?.5f:.34f;
                        On(s.Limb($"Tooth {jaw}/{side}/{k}",root,root+new Vector3(.03f,0,-jaw*len),.15f,Bone,Surface.Ivory,kind:Shape.Cone),hub);
                    }
                On(s.Light($"Fang light {jaw}",G(.9f)+SZ*(-jaw*.4f),.8f,light,Surface.Spark,.9f),hub);
                foreach(var part in s.Pieces.Where(x=>x.Parent==hub)){part.EndAtDuration=true;part.Duration=.44f;part.FadeOut=.06f;}
            }
            Brief(s.Light("Bite",new(.4f,0,1.05f),2.4f,light,Surface.Starburst,.95f),.14f,.22f,.3f);
            for(int i=-1;i<=1;i+=2)
                Brief(s.Streak($"Snap {i}",new(-.5f,0,1.05f+.75f*i),new(.9f,0,1.05f+.12f*i),.5f,main,.9f),.12f,.2f,.5f);
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
            Brief(s.Floor("Ring",new(0,0,.1f),2.6f,main,Surface.Wave,.8f),.16f,.4f,.2f);
            s.Lasts(.75f);
        }
        return hit;
    }

    // Hex · fetish. A shrunken head on a cord is thrown end over end and bursts
    // into a cloud of ill luck on the victim.
    float BasicHex(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.5f,.36f,.26f),cord=Rgb(.2f,.14f,.1f);
        float hit=c.Contact,thrown=Math.Max(.05f,hit-.4f),flight=hit-thrown;
        c.Beats(formed:thrown,act:thrown+.02f,settle:hit+.08f,end:hit+.7f);
        var target=c.Marks[0];
        var s=c.Stage(thrown,c.Source,Heading(c.Line));
        float reach=Math.Max(1,c.Line.Length());
        var hand=new Vector3(.5f,0,1.25f);
        var end=new Vector3(reach,0,1.05f);
        var hub=s.Hub("Fetish",hand);
        Arc(hub,hand,end,1.3f,10);
        for(int k=0;k<=10;k++)hub.PathAt.Add(flight*k/10f);
        hub.Duration=flight;hub.EndAtDuration=true;hub.SwingDegrees=540;hub.GrowFrom=.5f;hub.Scale=1.9f;
        Piece R(Piece p){On(p,hub);p.Duration=flight;p.EndAtDuration=true;p.FadeOut=0;return p;}
        R(s.Ovoid("Head",hand,SZ,.5f,.6f,hide,Surface.Plasma));
        R(s.Add("Jaw",Shape.BevelBlock,hand+new Vector3(.08f,0,-.26f),.3f,.2f,hide,Surface.Runestone));
        R(s.Limb("Topknot",hand+SZ*.28f,hand+SZ*.62f,.12f,cord,Surface.Bark));
        for(int side=-1;side<=1;side+=2){
            R(s.Ovoid($"Eye {side}",hand+new Vector3(.2f,side*.11f,.04f),SX,.12f,.08f,Rgb(.05f,.03f,.03f),Surface.Runestone));
            R(s.Light($"Eye glow {side}",hand+new Vector3(.24f,side*.11f,.04f),.3f,light,Surface.Spark,.95f));
            var feather=R(s.Add($"Feather {side}",Shape.Rect,hand+new Vector3(-.1f,side*.2f,.5f),.26f,.7f,main.Lerp(Colors.White,.3f),Surface.Feather,new(0,side*24,0)));
            feather.Blend=Blend.Alpha;
        }
        for(int i=0;i<3;i++)R(s.Ovoid($"Bead {i}",hand+new Vector3(0,0,-.42f-.14f*i),SZ,.12f,.12f,i==1?Bone:cord,Surface.Ivory));
        var wake=s.Light("Curse wake",hand,1.1f,main,Surface.Smoke,.5f);
        wake.Path.AddRange(hub.Path);wake.PathAt.AddRange(hub.PathAt);wake.Duration=flight;wake.EndAtDuration=true;wake.FadeOut=.05f;
        s.Lasts(flight+.05f);

        var pop=c.Stage(hit,Places[target]);
        pop.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.02f,.03f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
        Brief(pop.Light("Pop",new(0,0,1.05f),3,light,Surface.Starburst,.9f),-.02f,.24f,.3f);
        Brief(pop.Floor("Hex ring",new(0,0,.09f),2.4f,main,Surface.Web,.8f),0,.6f,.3f).SpinDegreesPerSecond=90;
        for(int i=0;i<3;i++){
            var cloud=pop.Light($"Ill luck {i}",new(.3f*MathF.Cos(i*2.1f),.3f*MathF.Sin(i*2.1f),1+.2f*i),1.6f,main,Surface.Smoke,.6f);
            Brief(cloud,.03f*i,.6f,.5f);cloud.Travel=SZ*.5f;cloud.Lavish=i==2;
        }
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            var drip=pop.Add($"Drip {i}",Shape.Sphere,default,.13f,.18f,main,Surface.Plasma,default,.9f);
            Arc(drip,new(0,0,1.1f),new(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.1f),.5f,6);
            Brief(drip,.02f*i,.4f);drip.Lavish=i>2;
        }
        pop.Lasts(.7f);
        return thrown+.02f;
    }

    // Spark · dart. A small thing of the caster's own element is thrown straight
    // at the victim: a coal, an icicle, a leaf dart, a sunstone or a shard of night.
    float BasicSpark(Casting c)
    {
        Color main=c.Main,light=c.Light;
        float hit=c.Contact,thrown=Math.Max(.05f,hit-.34f),flight=hit-thrown;
        c.Beats(formed:thrown,act:thrown+.02f,settle:hit+.08f,end:hit+.65f);
        var target=c.Marks[0];
        var s=c.Stage(thrown,c.Source,Heading(c.Line));
        float reach=Math.Max(1,c.Line.Length());
        var hand=new Vector3(.55f,0,1.25f);
        var end=new Vector3(reach,0,1.05f);
        var hub=s.Hub("Dart",hand);
        Arc(hub,hand,end,.35f,8);
        for(int k=0;k<=8;k++)hub.PathAt.Add(flight*k/8f);
        hub.Duration=flight;hub.EndAtDuration=true;hub.GrowFrom=.4f;hub.Scale=1.8f;
        // Point the dart down the lane and roll it about its flight.
        hub.SpinAboutForward=true;hub.SpinDegreesPerSecond=c.Who.School==School.Wind?520:240;
        Piece R(Piece p){On(p,hub);p.Duration=flight;p.EndAtDuration=true;p.FadeOut=0;return p;}
        switch(c.Who.School){
            case School.Fire:
                R(s.Add("Coal",Shape.BevelBlock,hand,.42f,.34f,Rgb(.16f,.1f,.08f),Surface.Runestone,new(20,30,15)));
                R(s.Add("Coal heart",Shape.BevelBlock,hand,.46f,.38f,main,Surface.Plasma,new(20,30,15),.7f));
                R(s.Light("Ember",hand,1.1f,light,Surface.Spark,.9f)).Sparks=(light,30,1.5f,1.2f);
                break;
            case School.Water:
                R(s.Add("Icicle",Shape.FacetedBlade,hand,.3f,1.1f,Rgb(.72f,.86f,.95f),Surface.Runestone,new(0,90,0)));
                R(s.Add("Chill",Shape.FacetedBlade,hand,.36f,1.16f,main,Surface.Plasma,new(0,90,0),.45f));
                R(s.Light("Frost glint",hand+SX*.5f,.7f,light,Surface.Starburst,.9f));
                break;
            case School.Wind:
                R(s.Limb("Stem",hand-SX*.5f,hand+SX*.45f,.07f,Rgb(.3f,.24f,.12f),Surface.Bark));
                R(s.Limb("Point",hand+SX*.4f,hand+SX*.75f,.14f,Bone,Surface.Ivory,kind:Shape.Cone));
                for(int i=0;i<3;i++){
                    var vane=R(s.Add($"Vane {i}",Shape.Rect,hand-SX*.3f,.3f,.6f,Rgb(.4f,.75f,.3f),Surface.Leaf,new(i*60,90,0)));
                    vane.Blend=Blend.Alpha;
                }
                R(s.Light("Breeze",hand,.9f,light,Surface.Spark,.6f));
                break;
            case School.Light:
                R(s.Limb("Sunstone front",hand,hand+SX*.45f,.42f,Rgb(.95f,.8f,.4f),Surface.Runestone,kind:Shape.Cone)).Segments=6;
                R(s.Limb("Sunstone back",hand,hand-SX*.45f,.42f,Rgb(.85f,.66f,.3f),Surface.Runestone,kind:Shape.Cone)).Segments=6;
                R(s.Light("Sun",hand,1.5f,light,Surface.Corona,.8f));
                R(s.Light("Ray",hand,1.1f,Colors.White,Surface.Starburst,.8f));
                break;
            default:
                R(s.Add("Night shard",Shape.FacetedBlade,hand,.34f,1,Rgb(.1f,.06f,.16f),Surface.Runestone,new(0,90,0)));
                R(s.Add("Violet edge",Shape.FacetedBlade,hand,.42f,1.08f,main,Surface.Plasma,new(0,90,0),.55f));
                R(s.Light("Void",hand,1.3f,Rgb(.05f,.02f,.08f),Surface.Veil,.7f)).Blend=Blend.Alpha;
                R(s.Light("Dark star",hand+SX*.4f,.6f,light,Surface.Spark,.9f));
                break;
        }
        var wake=R(s.Streak("Wake",hand-SX*1.5f,hand+SX*.1f,.4f,main,.8f));
        wake.StartAt=.03f;
        s.Lasts(flight+.05f);

        var pop=c.Stage(hit,Places[target],Heading(c.Line));
        Brief(pop.Light("Strike",new(0,0,1.05f),3,light,Surface.Starburst,.95f),-.02f,.24f,.3f);
        Brief(pop.Floor("Ring",new(0,0,.09f),3,main,Surface.Wave,.85f),0,.4f,.2f);
        pop.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.5f).Blend=Blend.Alpha;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.4f;
            var away=new Vector3(.2f+.7f*MathF.Abs(MathF.Cos(a)),.8f*MathF.Sin(a),.35f*MathF.Cos(a*2));
            var bit=c.Who.School switch{
                School.Water=>pop.Add($"Ice chip {i}",Shape.FacetedBlade,default,.12f,.34f,Rgb(.75f,.88f,.96f),Surface.Runestone,new(i*50,40,0)),
                School.Wind=>pop.Add($"Leaf {i}",Shape.Rect,default,.22f,.34f,Rgb(.4f,.75f,.3f),Surface.Leaf,new(i*50,40,0)),
                School.Fire=>pop.Add($"Cinder {i}",Shape.BevelBlock,default,.13f,.11f,main,Surface.Plasma,new(i*50,40,0),.9f),
                _=>pop.Add($"Mote {i}",Shape.Sphere,default,.13f,.13f,light,Surface.Plasma,default,.9f)};
            Arc(bit,new(0,0,1.05f),new Vector3(0,0,1.05f)+away,.3f,6);
            Brief(bit,.01f*i,.34f);bit.SwingDegrees=300;bit.Lavish=i>2;
        }
        pop.Lasts(.5f);
        return thrown+.02f;
    }
}
