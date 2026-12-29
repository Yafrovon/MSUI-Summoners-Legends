using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record LarvaCase(string Mode,bool Awake,int Blue){
        public bool Resist=>Mode=="resist";
        public bool Off=>Mode=="off";
    }
    public LarvaCase? LarvaStudy;
    static readonly Color Pulp=new("aff640"),SourRind=new("639510"),Pupa=new("ffda9b"),Coir=new("874733");
    float DrillGrind(Casting c){
        var when=F59HcGnaw(c);
        var m=c.Marks[0];var f=DrillFloor(c,1.636f);
        var maw=c.Stages[0].Pieces.Single(p=>p.Name=="Maw");
        maw.Scale*=1.729f;
        var spin=maw.Animate!;var d=W(K9Dir(c));var face=HcCam(c);
        // Let the front lip and both ranks of teeth show before the jaw flips onto the guard.
        maw.Animate=(p,t)=>{
            spin(p,t);
            var open=Ease(t,.042f,.219f)*(1-Ease(t,.372f,.618f));
            p.Node.Basis=Basis.Identity.Slerp(HcTurnTo(d,face),open)*p.Node.Basis;
        };
        var floor=HcFoot(c,m)-W(K9Dir(c))*.619f;
        Brief(f.Floor("Dissolve",floor+SZ*.085f,2.713f,SourRind,Surface.Wave,.839f),.956f,.635f);
        for(int k=0;k<8;k++){
            var q=floor+SX.Rotated(SZ,k*MathF.Tau/8)*.612f;
            var bubble=Brief(f.Ovoid("Acid",q,SZ,.278f,.328f,Pulp,Surface.Plasma),1.043f+k*.018f,.341f);
            bubble.Travel=SZ*(.455f+.231f*(k%3));
        }
        return when;
    }


    float FallenRot(Casting c){
        var when=F59RotFruit(c);
        var tray=c.Stages[0];tray.Tone=null;
        var fruit=tray.Pieces.Single(p=>p.Name=="Fruit");
        var roll=fruit.Animate!;
        foreach(var p in tray.Pieces){
            if(p.Name=="Flesh")p.Colour=new("b84821");
            if(p.Name=="Stalk"){p.Width=.216f;p.Height*=1.436f;}
            if(p.Name.StartsWith("Hole "))p.Scale*=1.357f;
        }
        for(int i=-1;i<=1;i+=2){
            var twig=fruit.Origin+SZ*1.205f;
            On(tray.Ovoid("Leaf",twig+SX*i*.336f,SX*i+SZ*.252f,.539f,1.032f,SourRind,Surface.Bark),fruit);
            On(tray.Limb("Rib",twig,twig+SX*i*.745f+SZ*.236f,.089f,Pulp,Surface.Ivory),fruit);
        }
        fruit.Animate=(p,t)=>{
            roll(p,t);
            p.Node.Position-=SZ*1.681f*Ease(t,1.129f,1.658f);
            p.Node.Scale*=.054f+.946f*Ease(t,0,.114f);
        };
        var f=DrillFloor(c,2.043f);var crown=fruit.Path[0]-W(c.Centre);var rest=fruit.Path[^1]-W(c.Centre);
        var spit=HcChest(c,c.Who.Id);
        DenTrail(f,spit,crown,SZ*.454f,LionGold,.011f,.102f,1.35f);
        Brief(f.Light("Rot cloud",crown,4.226f,Pulp,Surface.Smoke,.861f),.061f,.483f);
        var hole=HcGrow(f.Floor("Burial",rest with{Z=.073f},3.264f,BlackFur,Surface.Veil,.844f),.832f,.159f,1.978f);
        hole.Blend=Blend.Alpha;
        foreach(int m in c.Marks){
            var q=HcChest(c,m);
            DenTrail(f,rest,q,SZ*.271f,Pulp,.884f,.166f,1.317f);
            HcBurst(c,HcWorld(m),1.05f,3.167f,7);
            Slivers(f,q,SX,1.667f,9,SourRind,1.071f);
        }
        return when;
    }

    float StolenLeaf(Casting c){
        var when=F59Feed(c);var s=LarvaStudy!;var m=c.Marks[0];
        var leaf=c.Stages[0];leaf.Tone=null;
        var f=DrillFloor(c,1.957f);
        var q=HcFoot(c,m);var d=W(K9Dir(c));var home=HcChest(c,c.Who.Id);
        float available=s.Off?0:s.Resist?.15f:1,stolen=Math.Min(.45f,available);
        DenTrail(f,home,q-d*2.099f,SZ*.241f,Pulp,.017f,.225f);
        leaf.Pieces.RemoveAll(p=>p.Name.StartsWith("Morsel")||p.Name.StartsWith("Fed "));
        foreach(var piece in leaf.Pieces){
            if(piece.Name.StartsWith("Lobe ")){
                piece.Colour=piece.Name.EndsWith('2')?SourRind:Pulp;piece.Origin+=SZ*.078f;
                piece.Scale=1.183f;
            }else if(piece.Name.StartsWith("Rib ")||piece.Name is "Midrib" or "Stem"){
                piece.Origin+=SZ*.128f;piece.Width*=1.744f;
                piece.Animate=(p,t)=>{
                    float u=Ease(t+p.StartAt,.931f,1.347f);
                    p.Node.Position=p.Origin.Lerp(new Vector3(-2.083f,0,.029f),u);
                    p.Node.Scale*=Math.Max(.0001f,1-u);
                };
            }
        }
        for(int k=0;k<3;k++){
            var spot=leaf.Pieces.Single(p=>p.Name=="Bite "+k).Origin;
            var a=W(F63World(leaf.Position,leaf.Rotation.Y,spot)-c.Centre);
            float at=.75f+.15f*k;
            Slivers(f,a,d,1.086f,5,Pulp,at,.094f);
            if(stolen>0)DenTrail(f,a,home,SZ*(.772f+.327f*k)+HcCam(c)*1.531f,Pulp,at,.414f,s.Resist?.786f:1.334f);
        }
        return when;
    }

    float UnderSkin(Casting c){
        c.Beats(.745f,1.119f,1.773f,2.937f);
        var f=DrillFloor(c,2.937f);var q=HcChest(c,c.Marks[0]);
        var home=HcChest(c,c.Who.Id);var face=HcCam(c);var x=SZ.Cross(face);
        var start=home+W(K9Dir(c))*2.857f+SZ*1.292f;
        var curve=x*2.057f+face*1.326f;
        DenTrail(f,home,start,SZ*.419f,MoonRed,.038f,.314f,1.62f);
        var sac=f.Hub("Blister",default);
        sac.Animate=(p,t)=>{
            float u=Ease(t,1.117f,1.598f);
            p.Node.Position=start.Lerp(q,u)+curve*Crest(u);
            float pulse=.95f+.076f*MathF.Sin(17*t);
            Seat(p,t,.206f,.767f,1.603f,1.681f,Basis.Identity.Scaled(Vector3.One*pulse));
        };
        var shell=On(f.Ovoid("Skin",default,SZ,2.612f,3.011f,MoonRed,Surface.Plasma,.516f),sac);
        shell.Blend=Blend.Alpha;
        var seam=On(f.Add("Pore",Shape.Torus,default,2.692f,2.692f,CanineGum,Surface.Mint,Aim(face)),sac);
        seam.Thickness=.084f;
        for(int i=0;i<9;i++){
            float a=i*2.4f;
            var radial=(x*MathF.Cos(a)+SZ*MathF.Sin(a));
            var bead=On(f.Ovoid("Pus",radial*(i%3==0?.322f:.824f),SZ,.469f,.581f,LionGold,Surface.Mint),sac);
            bead.Animate=(p,t)=>p.Node.Position+=SZ*(.161f*MathF.Sin(a+9*t));
            var strip=Brief(f.Limb("Rind",q+radial*.796f,q+radial*1.481f,.197f,CanineGum,Surface.Plasma),1.582f+.006f*i,.716f);
            strip.SpinDegreesPerSecond=483;
            Arc(strip,strip.Origin,(q+radial*2.382f+face*(1.836f*MathF.Sin(i))) with{Z=.098f},.671f,9);
            DenTrail(f,q,strip.Path[^1],SZ*(1.252f+.231f*(i%3)),Pulp,1.611f,.491f,.684f);
        }
        HcBurst(c,HcWorld(c.Marks[0]),1.6f,4.164f,9);
        Brief(f.Light("Rupture",q,4.192f,LionGold,Surface.Starburst,.976f),1.574f,.242f);
        return 1.119f;
    }

    // The sack opens to plant the bomb. Its detonation belongs to a later turn.
    float ArmedBelly(Casting c){
        c.Beats(.845f,1.227f,1.787f,2.963f);
        var f=DrillFloor(c,2.963f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var home=HcChest(c,c.Who.Id);var vent=HcFoot(c,m)+face*.719f-x*1.617f;
        DenTrail(f,home,vent,SZ*.026f+face*2.415f,MoonIce,.041f,.389f,1.436f);
        var stain=HcGrow(f.Floor("Hole",vent+SZ*.052f,2.872f,Coir,Surface.Fracture,.931f),.342f,.111f,2.721f);
        stain.Blend=Blend.Alpha;
        Slivers(f,vent,x,1.737f,12,Coir,.511f);
        var worm=K9Rise(f,"Larva",vent,3.785f,.422f,.423f,1.782f,.521f);
        for(int j=0;j<8;j++){
            float t=j/7f;
            var a=vent+SZ*(.212f+2.528f*t)+x*(.291f*MathF.Cos(t*5)+.317f*t);
            foreach(int side in new[]{-1,1}){
                var leg=a+x*side*.469f+face*.204f;
                if(j==7){
                    On(f.Ovoid("Eye",leg-x*side*.277f+face*.281f,SZ,.279f,.315f,BlackFur,Surface.Runestone),worm);
                }else if(j%2==1){
                    var toe=leg+x*side*.254f+SZ*.089f;
                    On(f.Limb("Leg",leg,toe,.129f,Coir,Surface.Masonry),worm);
                    On(f.Limb("Knuckle",toe,toe+x*side*.135f-SZ*.311f,.128f,Coir,Surface.Masonry,kind:Shape.Cone),worm);
                }
            }
            var lobe=On(f.Ovoid("Abdomen",a,SZ,.969f+Crest(t)*.346f,.658f,j==7?CanineGum:Pupa.Lerp(new Color("a07857"),j%2==0?.243f:.672f),Surface.Ivory),worm);
            lobe.Animate=(p,u)=>{
                p.Node.Position+=x*(.086f*MathF.Sin(14*u+t*4));
                p.Node.Scale*=1+Crest(t)*.436f*Ease(u,.899f,1.541f)*(1-Ease(u,1.592f,1.772f));
            };
        }
        foreach(int side in new[]{-1,1}){
            var start=vent+SZ*2.837f+x*(side*.349f+.415f);
            On(f.Limb("Pincer",start,start+SZ*.473f-x*side*.198f,.198f,CanineGum,Surface.Runestone,kind:Shape.Cone),worm);
        }
        var belly=vent+SZ*1.375f+face*.624f;
        Brief(f.Light("Load",belly,2.397f,LionGold,Surface.Corona,.917f),.958f,.701f);
        var path=SZ*.422f+face*.646f;
        var charge=Brief(f.Ovoid("Implant",belly,SZ,.405f,.486f,LionGold,Surface.Mint),1.261f,.362f);
        for(int j=0;j<=10;j++)charge.Path.Add(belly.Lerp(HcChest(c,m),j*.1f)+path*Crest(j*.1f));
        DenTrail(f,belly,HcChest(c,m),path,LionGold,1.274f,.326f,1.14f);
        Slivers(f,vent,x,1.262f,8,Coir,1.94f);
        if(!LarvaStudy!.Resist){
            var b=HcChest(c,m)+HcCam(c)*.62f;
            HcGrow(f.Ovoid("Charge",b,SZ,.843f,.857f,BlackFur,Surface.Runestone),1.597f,.103f,2.854f);
            HcGrow(f.Limb("Fuse",b+SZ*.337f,b+SZ*.743f+x*.227f,.149f,Coir,Surface.Bark),1.681f,.118f,2.852f);
            HcGrow(f.Light("Wick",b+SZ*.739f+x*.227f,1.034f,LionGold,Surface.Spark,.946f),1.778f,.081f,2.865f);
        }else Brief(f.Light("Fizzle",HcChest(c,m),1.305f,MoonIce,Surface.Smoke,.735f),1.601f,.362f);
        return 1.227f;
    }

    float AcidPincers(Casting c){
        c.Beats(.751f,1.009f,1.372f,2.548f);
        var m=c.Marks[0];var f=DrillFloor(c,2.548f);var d=W(K9Dir(c));var x=SZ.Cross(d);
        var q=HcChest(c,m);
        Vector3 Anchor()=>W(Figures[c.Who.Id].GlobalPosition-c.Centre)+SZ*.443f;
        Vector3 Mouth()=>Anchor()+d*1.124f+SZ*.241f;
        var head=f.Hub("Jaws",default);
        Vector3 Base(float t)=>Mouth().Lerp(q-d*1.278f,Ease(t,.859f,1.174f)*(1-Ease(t,1.259f,1.439f)))
            .Lerp(Anchor(),Ease(t,1.357f,1.508f));
        for(int j=0;j<8;j++){
            float k=j/7f;
            var link=f.Hub("Throat",default);
            link.Animate=(p,t)=>{
                var body=Anchor();
                p.Node.Position=body.Lerp(Base(t),k);
                Seat(p,t,.14f+k*.19f,.467f+k*.11f,1.361f-k*.056f,1.526f-k*.024f,Basis.Identity);
            };
            On(f.Ovoid("Mouth",default,d,.792f-.271f*k,.487f,j%2==0?SourRind:Pulp,Surface.Ivory),link);
        }
        head.Animate=(p,t)=>{
            p.Node.Position=Base(t);
            Seat(p,t,.132f,.739f,1.316f,1.514f,Basis.Identity);
        };
        SocketLight(f,Mouth,.019f,.632f,Pulp);
        SocketLight(f,Anchor,1.352f,1.596f,Pulp);
        foreach(int side in new[]{1,-1}){
            var hinge=On(f.Hub("Bite",default),head);
            hinge.Hinge=SZ;hinge.Turn.AddRange([(0,0),(.667f,side*23),(1.009f,side*23),(1.2f,-side*12),(1.302f,-side*9),(1.57f,side*11)]);
            Vector3 Tooth(float u)=>d*(1.856f*u)+x*side*(.223f+.512f*Crest(u))+SZ*(.386f*Crest(u));
            for(int k=0;k<7;k++){
                var a=Tooth(k/7f);var b=Tooth((k+1)/7f);
                On(f.Limb("Hook",a,b,.473f-.046f*k,k>4?Pupa:Coir,Surface.Ivory),hinge);
                On(f.Limb("Barb",b,b-x*side*.256f,.183f,Pupa,Surface.Ivory,kind:Shape.Cone),hinge);
            }
        }
        var fruit=On(f.Hub("Pellet",d*1.227f),head);
        fruit.Sizes.AddRange([(0,.001f),(.494f,.126f),(.717f,1),(1.123f,1),(1.203f,.001f)]);
        On(f.Ovoid("Lime",fruit.Origin,SZ,1.424f,1.458f,SourRind,Surface.Plasma),fruit);
        for(int j=0;j<16;j++){
            var v=SX.Rotated(SZ,j*2.48f)+SZ*(j*.139f-1);
            On(f.Ovoid("Seed",fruit.Origin+v.Normalized()*.689f,v,.187f,.216f,Pulp,Surface.Mint),fruit);
        }
        Slivers(f,q,x,2.366f,16,Pulp,1.19f,.199f);
        for(int j=-2;j<=2;j++)DenTrail(f,q,HcFoot(c,m)+x*(.497f*j),x*j*.269f+SZ*.327f,Pulp,1.201f,.35f,.708f);
        HcBurst(c,HcWorld(m),1.2f,3.571f,7);
        return 1.009f;
    }

    float LarvalCast(Casting c){
        c.Beats(.888f,1.213f,1.771f,2.996f);
        int who=c.Who.Id;var f=DrillFloor(c,2.996f);var q=HcChest(c,who);
        var d=c.Facing;d=W(d).Normalized();var x=SZ.Cross(d);
        DenTrail(f,HcChest(c,LarvaStudy!.Blue),q,SZ*.872f,MoonRed,.028f,.361f,1.661f);
        FuryReaction(c,who,.389f,.061f);
        Brief(f.Light("Hit",q,3.691f,MoonRed,Surface.Starburst,.889f),.371f,.275f);
        Brief(f.Light("Dry skin",q,4.752f,Pupa,Surface.Corona,.817f),.434f,.542f);
        for(int j=-3;j<=3;j++){
            float offset=j*.498f,delay=Math.Abs(j)*.076f,radius=1.276f-.133f*Math.Abs(j);
            var pos=q+offset*d;
            foreach(int side in new[]{-1,1}){
                var plate=f.Hub("Shell",default);
                plate.Animate=(p,t)=>{
                    float u=Ease(t,1.053f+delay,1.916f+delay);
                    p.Node.Position=pos+x*side*u*1.713f-SZ*u*u*1.102f;
                    Seat(p,t,.457f+delay,.712f+delay,1.859f+delay,1.987f+delay,new Basis(d,-side*1.679f*u));
                };
                Vector3 Shell(float v)=>radius*(SZ*MathF.Cos(v)+x*side*MathF.Sin(v));
                for(int k=0;k<7;k++){
                    var a=Shell(k*.273f);var b=Shell((k+1)*.273f);
                    On(f.Limb("Ring",a,b,.511f,j%2==0?Pupa:DogBone,Surface.Ivory),plate);
                    On(f.Limb("Ridge",a+d*.249f,b+d*.249f,.093f,Coir,Surface.Bark),plate);
                }
                Slivers(f,HcFoot(c,who)+d*offset+x*side*1.768f,x,1.079f,4,Pupa,1.808f+delay,.156f);
            }
            Brief(f.Light("Seam",pos+SZ*radius,1.426f,MoonIce,Surface.Spark,.961f),.996f+delay,.68f);
        }
        var shield=HcGrow(f.Ovoid("Fresh skin",q,d,2.591f,3.994f,MoonIce,Surface.Plasma,.349f),1.565f,.193f,2.582f,.411f);
        shield.UvScroll=new(.11f,.565f);
        return 1.213f;
    }

    float SpiralEar(Casting c){
        c.Beats(.739f,1.117f,1.779f,2.896f);
        var s=LarvaStudy!;var f=DrillFloor(c,2.896f);var cam=HcCam(c);var x=SZ.Cross(cam);
        int m=c.Marks[0];var ear=HcCrown(c,m)-SZ*.612f+cam*.216f-x*.167f;
        var root=HcChest(c,c.Who.Id);var stem=root+W(K9Dir(c))*2.617f+SZ*1.129f;
        DenTrail(f,root,stem,SZ*.477f,MoonViolet,.019f,.253f);
        Vector3 Segment(float u,float time){
            float turn=u*21.68f+time*7.56f;
            float k=Ease(time,1.117f+.324f*(1-u),1.598f+.363f*(1-u));
            var basePt=stem+x*(3.398f*u)+SZ*(1.327f*u);
            float width=.282f+.617f*Crest(u);
            return basePt.Lerp(ear,k)+(SZ*MathF.Cos(turn)+cam*MathF.Sin(turn))*width*(1-k)
                +(cam*.632f+x*1.157f)*Crest(k);
        }
        for(int j=0;j<=42;j++){
            float u=j/42f;
            var ring=f.Hub("Spiral",default);
            ring.Animate=(p,t)=>{
                p.Node.Position=Segment(u,t);
                Seat(p,t,.214f+u*.441f,.413f+u*.418f,1.589f+.358f*(1-u),1.643f+.367f*(1-u),Basis.Identity);
            };
            On(f.Ovoid("Hook segment",default,SZ,.403f,.436f,j%3==0?MoonViolet:BlackFur,Surface.Plasma),ring);
            if(j<42){
                var thread=On(f.Limb("Spine",default,SZ,.172f,MoonViolet,Surface.Mint),ring);
                thread.Animate=(p,t)=>{
                    var v=Segment(u+1f/42,t)-Segment(u,t);
                    p.Node.Basis=HcTurnTo(SZ,v).ScaledLocal(new(1,1,Math.Max(v.Length(),.001f)));
                };
            }
            if(j%4==0)On(f.Light("Thread",default,.718f,MoonViolet,Surface.Corona,.686f),ring);
            if(j==42){
                On(f.Limb("Hook",default,x*.486f+SZ*.28f,.192f,Pupa,Surface.Ivory),ring);
                On(f.Limb("Point",x*.486f+SZ*.28f,x*.523f-SZ*.206f,.205f,Pupa,Surface.Ivory,kind:Shape.Cone),ring);
            }
        }
        var pulse=Brief(f.Light("Ear",ear,2.986f,MoonViolet,Surface.Wave,.981f),1.553f,.567f);
        pulse.GrowTo=.058f;
        HcBurst(c,HcWorld(m,.9f),1.6f,2.763f,5);
        if(!s.Resist){
            // The last of the call leaks out of the ear and goes to dust.
            Slivers(f,ear,x,1.243f,9,MoonRed,1.958f,.211f);
            Brief(f.Light("Quiet",ear,1.67f,MoonRed,Surface.Corona,.83f),1.941f,.583f,.29f);
        }
        return 1.117f;
    }
}
