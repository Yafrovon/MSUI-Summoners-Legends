using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record RibbonCase(bool Success,bool Present,bool Awake);
    public RibbonCase? RibbonStudy;
    static readonly Color SilkPlum=new("922b8c"),ThreadGold=new("ffd881"),InkRose=new("bf1d44"),
        SilkBlue=new("46ddd8"),SilkShade=new("36163a"),InkPearl=new("fff4cc"),SourGreen=new("b4fe48");

    // Sample adjoining sections along one continuous moving curve. The hem
    // follows the cloth normal even on the reverse side of a tight turn.
    static void Weft(Sculpt f,Func<float,float,Vector3> pose,int sections,float w,float at,float end,Color baseTone,Color thread,float opacity=1)
    {
        for(int j=0;j<sections;j++){
            float u=(float)j/sections,v=(j+1f)/sections;
            for(int k=0;k<2;k++){
                bool rim=k==1;
                var section=f.Add(rim?"Embroidery":"Pleat",Shape.Cylinder,default,1,1,
                    rim?thread:baseTone, rim?Surface.Mint:Surface.Folio);
                section.Segments=8;
                if(!rim&&opacity<1){section.Blend=Blend.Alpha;section.Alpha=opacity;}
                HcSpan(section,at,end,.034f);
                section.Animate=(p,s)=>{
                    float time=at+s;
                    var a=pose(u,time);var b=pose(v,time);
                    Vector3 d=b-a;
                    float h=d.Length();
                    if(h<.005f){p.Node.Visible=false;return;}
                    var z=d/h;
                    var x=z.Cross(Math.Abs(z.Z)>.958f?SY:SZ).Normalized();
                    var y=z.Cross(x);
                    float wave=.362f*MathF.Sin(11*u-9*time);
                    var edge=y.Rotated(z,wave);
                    p.Node.Position=(a+b)*.5f+(rim?edge*w*.461f:Vector3.Zero);
                    p.Node.Basis=new Basis(x.Rotated(z,wave)*(rim?.074f:.091f),edge*(rim?.072f:w),z*(h+.041f));
                };
            }
        }
    }

    Vector3 DancePalm(Casting c)
    {
        var model=Figures[c.Who.Id].GetChild<Node3D>(0);
        var palm=model.FindChild("Attachment_21",true,false) as Node3D
            ??throw new InvalidDataException("Dancer needs a hand attachment");
        return W(palm.GlobalPosition-c.Centre);
    }


    float EyeWeave(Casting c)
    {
        c.Beats(.213f,.358f,.829f,1.538f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(1.538f);
        var m=c.Marks[0];var face=HcCam(c);var x=HcAcross(face);
        var start=HcFrame(c).Hand;
        var head=HcCrown(c,m)-SZ*.39f;
        HcCharge(f,c,start,SilkPlum,ThreadGold,.363f);
        var glint=Brief(f.Light("Spool",start,1.963f,ThreadGold,Surface.Accretion,.94f),.018f,.438f,.149f);
        glint.SpinDegreesPerSecond=379;
        var arc=HcBend(start,head+face*.636f-SZ*.264f,face*2.594f+SZ*.412f);
        Vector3 Winding(float u,float t){
            float tip=Ease(t,.097f,.62f);
            float tail=Ease(t,.341f,.755f)*.531f+.469f*Ease(t,.892f,1.212f);
            float z=tail+u*(tip-tail);
            if(z<.531f)return arc(z/.531f);
            float k=(z-.531f)/.469f;float r=.636f-.156f*Ease(t,.614f,.72f);
            return head+face.Rotated(SZ,k*Mathf.Tau*2)*r+SZ*(k-.5f)*.528f;
        }
        Weft(f,Winding,46,.36f,.091f,1.251f,SilkPlum,ThreadGold);
        HcWake(f,"Trail",arc,.138f,.218f,12,.927f,ThreadGold,SilkPlum);
        HcBurst(c,HcWorld(m,.899f),.72f,3.928f,7);
        for(int s=-1;s<=1;s+=2){
            var eye=head+face*.753f+x*s*.409f;
            var ring=Brief(f.Light("Spiral",eye,1.178f,ThreadGold,Surface.Accretion,.99f),.699f,.644f,.123f);
            ring.SpinDegreesPerSecond=s*394;
            HcGrow(f.Ovoid("Lens",eye,face,.791f,.137f,SilkShade,Surface.Runestone),.712f,.081f,1.311f);
            var wheel=f.Hub("Glance",eye);wheel.Hinge=face;
            wheel.Turn.AddRange([(0,0),(.701f,0),(1.381f,366*s)]);
            Vector3 Spiral(int i)=>eye+face*.114f+SZ.Rotated(face,.581f*i)*(.057f+i*.019f);
            for(int i=0;i<15;i++)
                HcGrow(On(f.Limb("Inlay",Spiral(i),Spiral(i+1),.083f,ThreadGold,Surface.Mint),wheel),.741f+i*.006f,.037f,1.334f);
        }
        var powder=Brief(f.Light("Powder",head,2.327f,SilkPlum,Surface.Smoke,.842f),.997f,.502f,.192f);
        powder.Sparks=(ThreadGold,41,1.714f,.41f);
        return .358f;
    }

    float PorcelainPull(Casting c)
    {
        c.Beats(.446f,.68f,1.186f,2.093f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Lasts(2.093f);f.Tone=null;
        var test=RibbonStudy!;bool strip=test.Success&&test.Present;
        var face=HcCam(c);var x=HcAcross(face);var head=HcCrown(c,m)-SZ*.483f+face*.458f;
        var yank=head+face*1.887f+x*1.421f+SZ*.599f;
        var floor=(yank+face*.83f+x*.662f) with{Z=.167f};
        StrataShot(c,c.Centre.Lerp(c.Source,.307f),15.699f);
        Vector3 hand=DancePalm(c);f.Rig=(_,_)=>hand=DancePalm(c);
        Vector3 Tip(float t){
            var axis=SZ.Rotated(face,Mathf.Lerp(-.643f,1.154f,Ease(t,.341f,.633f))-1.976f*Ease(t,.763f,1.021f));
            return hand+axis*(1.789f*Ease(t,.041f,.311f)*(1-Ease(t,1.403f,1.741f)));
        }
        var baton=f.Add("Rod",Shape.Cylinder,default,.161f,1,InkPearl,Surface.Ivory);
        HcSpan(baton,.058f,1.759f,.039f);
        baton.Animate=(p,time)=>{
            var tip=Tip(time+p.StartAt);var delta=tip-hand;
            p.Node.Position=(tip+hand)*.5f;
            p.Node.Basis=HcTurnTo(SZ,delta)*Basis.FromScale(new(1,1,Math.Max(.01f,delta.Length())));
        };
        var finial=HcGrow(f.Ovoid("Pearl",default,SZ,.352f,.367f,ThreadGold,Surface.Mint),.052f,.126f,1.769f);
        finial.Animate=(p,s)=>p.Node.Position=Tip(s+p.StartAt);
        var pearl=Brief(f.Light("Recall",default,2.243f,ThreadGold,Surface.Spark,.964f),1.383f,.538f);
        pearl.Animate=(p,_)=>p.Node.Position=hand;
        var well=Brief(f.Light("Grip",default,1.734f,InkRose,Surface.Accretion,.919f),.013f,.413f);
        well.Animate=(p,_)=>p.Node.Position=hand;
        Vector3 Snatch(float t)=>head.Lerp(yank,Ease(t,.781f,.992f));
        Vector3 Flick(float u,float t){
            float amount=Ease(t,.264f,.763f)*(1-Ease(t,1.071f,1.514f));
            var start=Tip(t);var catchAt=strip?Snatch(t):head;
            float v=amount*u;
            return start.Lerp(catchAt,v)+MathF.Sin(v*Mathf.Pi)*(face*2.451f+SZ*(.458f+.492f*MathF.Sin(9*v-16*t)));
        }
        Weft(f,Flick,28,.236f,.257f,1.555f,InkRose,ThreadGold);
        if(test.Present){
            for(int s=-1;s<=1;s+=2){
                var mask=f.Hub("Porcelain",head);
                if(strip){
                    mask.Path.AddRange([head,head,yank,floor,floor+x*.489f*s+SZ*.317f,floor+x*.887f*s-SZ*.88f]);
                    mask.PathAt.AddRange([0,.781f,.992f,1.354f,1.439f,1.683f]);
                    mask.Hinge=face;mask.Turn.AddRange([(0,0),(1.354f,0),(1.614f,s*123)]);
                }
                var p=head+x*s*.286f;
                float until=strip?1.671f:1.956f;
                HcGrow(On(f.Ovoid("Cheek",p,SZ,.792f,1.368f,InkPearl,Surface.Ivory),mask),0,.041f,until,.077f);
                HcGrow(On(f.Ovoid("Eye",p+SZ*.121f+face*.374f,x,.235f,.423f,SilkShade,Surface.Runestone),mask),0,.034f,until);
                HcGrow(On(f.Limb("Tear",p+face*.384f,p-SZ*.271f+face*.365f,.09f,InkRose,Surface.Mint),mask),0,.042f,until);
                HcGrow(On(f.Limb("Brow",p+SZ*.287f+face*.319f,p+SZ*.633f+x*s*.461f,.138f,ThreadGold,Surface.Bronze),mask),0,.085f,until);
            }
            if(strip){
                Rift(f,floor-SZ*.167f,2.97f,1.243f,2.051f,ThreadGold);
                var impact=Brief(f.Light("Chips",floor,2.541f,InkPearl,Surface.Starburst,.891f),1.337f,.566f);
                impact.Sparks=(InkPearl,48,2.581f,.426f);
            }
        }
        HcBurst(c,HcWorld(m),1.05f,4.83f,12);
        if(test.Success)PlateLoss(f,c,m,1.175f,InkRose);
        return .68f;
    }

    float PleatedSky(Casting c)
    {
        c.Beats(.491f,.788f,1.171f,2.153f);
        var f=c.Stage(0,c.Centre);f.Lasts(2.153f);f.Tone=null;
        var face=HcCam(c);var x=HcAcross(face);var hand=HcFrame(c).Hand;
        StrataShot(c,c.Centre,14.041f);
        var peak=SZ*4.931f-face*2.061f;
        HcCharge(f,c,hand,SilkBlue,ThreadGold,.401f);
        var arc=HcLob(hand,peak,.785f);
        HcWake(f,"Folded fan",arc,.049f,.428f,15,1.355f,SilkBlue,SilkShade);
        var hub=HcRide(f,"Slide",arc,.093f,.097f,.38f);
        hub.Sizes.AddRange([(0,.028f),(.322f,1),(1.684f,1),(1.913f,.017f)]);
        hub.Path.AddRange([peak,peak-SZ*.48f,peak-SZ*.48f,peak,peak+SZ*.617f]);
        hub.PathAt.AddRange([.693f,.957f,1.187f,1.516f,1.917f]);
        hub.Hinge=SZ;hub.Turn.AddRange([(0,-61),(.498f,29),(.973f,148),(1.467f,189),(1.941f,349)]);
        var tip=hand+SZ*.055f;
        On(f.Limb("Shaft",tip-SZ*2.352f,tip,.123f,ThreadGold,Surface.Bark),hub);
        On(f.Ovoid("Cap",tip,SZ,.374f,.461f,ThreadGold,Surface.Bronze),hub);
        var sleeve=On(f.Ovoid("Runner",tip-SZ*1.923f,SZ,.371f,.479f,SilkBlue,Surface.Mint),hub);
        sleeve.Path.AddRange([sleeve.Origin,sleeve.Origin,tip-SZ*.51f,tip-SZ*.51f,sleeve.Origin]);
        sleeve.PathAt.AddRange([0,.274f,.573f,1.257f,1.588f]);
        float radius=Math.Clamp(c.Spread*.717f,2.13f,2.692f);
        for(int j=0;j<12;j++){
            var ray=SX.Rotated(SZ,j*Mathf.Tau/12);var side=SZ.Cross(ray);
            var spoke=On(f.Hub("Hinge",tip),hub);
            spoke.Hinge=side;
            spoke.Turn.AddRange([(0,0),(.289f,0),(.597f,-79),(.956f,-76),(1.319f,-77),(1.628f,0)]);
            var edge=tip-SZ*radius;
            var sail=On(f.Limb("Pleat",edge,tip,radius*.607f,j%2==0?new Color("282050"):new Color("483378"),Surface.Folio,kind:Shape.Cone),spoke);
            // Inlaid points spiral outward across the twelve folding ribs.
            for(int row=0;row<2;row++){
                float reach=.146f+.417f*row+j*.033f;
                var place=tip.Lerp(edge,reach)+ray*.117f;
                var bead=On(f.Ovoid("Constellation",place,side,.154f,.123f+reach*.517f,SilkBlue,Surface.Mint),spoke);
                HcGrow(bead,.517f+j*.014f,.092f,1.637f,.149f);
            }
            sail.Animate=(p,t)=>{
                float open=Ease(t,.287f,.611f)*(1-Ease(t,1.298f,1.628f));
                p.Node.Basis=new Basis(side*(.072f+.928f*open),-ray*.097f,SZ);
            };
            On(f.Limb("Splint",tip-ray*.061f,edge-ray*.081f,.095f,ThreadGold,Surface.Bronze),spoke);
            On(f.Ovoid("Gold tip",edge,SZ,.203f,.262f,ThreadGold,Surface.Mint),spoke);
            var cord=On(f.Hub("Tassel",edge),spoke);
            cord.Hinge=side;
            cord.Turn.AddRange([(0,0),(.284f,0),(.617f,49),(.827f,99),(1.087f,56),(1.334f,70),(1.661f,0)]);
            On(f.Limb("Thread",edge,edge-SZ*.672f,.064f,InkRose,Surface.Mint),cord);
            On(f.Limb("Fringe",edge-SZ*.799f,edge-SZ*.567f,.237f,ThreadGold,Surface.Folio,kind:Shape.Cone),cord);
        }
        foreach(int m in c.Marks){
            var head=HcCrown(c,m);
            var anchor=head*.726f+SZ*(3.976f-head.Z*.726f)-face*1.911f;
            Vector3 Drop(float u,float t){
                float k=Ease(t,.765f,1.05f)*(1-Ease(t,1.174f,1.485f));
                return anchor.Lerp(head,u*k)+x*(MathF.Sin(8*t)*u*k*(1-k));
            }
            Weft(f,Drop,6,.128f,.763f,1.494f,SilkBlue,ThreadGold);
            var bob=HcGrow(f.Ovoid("Pendulum",anchor,SZ,.334f,.465f,ThreadGold,Surface.Mint),.764f,.073f,1.478f);
            bob.Animate=(p,t)=>p.Node.Position=Drop(1,t+p.StartAt);
            HcBurst(c,HcWorld(m,.83f),1.05f,3.54f,7);
        }
        var wrap=Brief(f.Light("Return",peak-SZ*.447f,4.185f,SilkBlue,Surface.Accretion,.902f),1.592f,.552f,.17f);
        wrap.SpinDegreesPerSecond=-323;wrap.Travel=SZ*.598f;
        wrap.Sparks=(ThreadGold,39,1.66f,.347f);
        return .788f;
    }

    float GauzeTide(Casting c)
    {
        c.Beats(.492f,.758f,1.198f,2.143f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.143f);
        var face=HcCam(c);var x=HcAcross(face);var hand=HcFrame(c).Hand;
        StrataShot(c,c.Centre,14.353f);
        HcCharge(f,c,hand,InkPearl,SilkPlum,.556f);
        int first=c.Marks[0];
        var a=HcCrown(c,first)-SZ*.597f+face*.36f;
        var b=HcCrown(c,c.Marks[^1])-SZ*.597f+face*.36f;
        var across=(b-a).Normalized();
        for(int j=0;j<3;j++){
            float bias=j-1;
            Vector3 Wave(float u,float t){
                float load=Ease(t,.102f+.223f*u,.756f+.231f*u);
                float pull=Ease(t,1.021f,1.323f);
                float retract=Ease(t,1.283f,1.682f);
                float k=u<.5f?u*(1-retract):1-(1-u)*(1-retract);
                float spread=(1-retract)*(1.313f-.817f*pull);
                var destination=a.Lerp(b,k)+across*((2*k-1)*spread)+SZ*bias*(.496f-.328f*pull);
                var billow=SZ*(1.437f+.465f*MathF.Sin(u*17-t*9))+face*(2.118f+u);
                return hand.Lerp(destination,load)+billow*MathF.Sin(load*Mathf.Pi)
                    +face*.316f*MathF.Sin(19*k-11*t)*(1-pull);
            }
            for(int h=0;h<2;h++){
                int half=h;
                Weft(f,(u,t)=>Wave((u+half)*.5f,t),12,.462f,.102f,1.688f,j==1?InkRose:SilkPlum,ThreadGold,j==1?.57f:.204f);
            }
        }
        foreach(int m in c.Marks){
            var mouth=HcCrown(c,m)-SZ*.597f+face*.437f;

            HcBurst(c,HcWorld(m,.8f),1.05f,3.616f,9);
            var wrap=HcGrow(f.Add("Band",Shape.Torus,mouth-face*.341f,.871f,.871f,SilkPlum,Surface.Folio),1.013f,.098f,1.779f,.143f);
            wrap.Thickness=.538f;
            for(int i=-3;i<=3;i++){
                var q=mouth+x*i*.113f;
                var thread=Brief(f.Streak("Fray",q,q+SZ*.492f+x*i*.154f,.102f,ThreadGold,.884f),1.507f+.021f*i,.416f,.117f);
                thread.Travel=SZ*.918f+x*i*.337f;
            }
        }
        return .758f;
    }
}
