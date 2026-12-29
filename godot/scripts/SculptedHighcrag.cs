using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Highland Wyvern's casts. It lives where the weather is made: wind gauges, plumb lines, a windsock, hill echoes and its own sting.
public partial class Valley
{
    public MarshalCase? WyvernStudy;
    static readonly Color CragSlate=new("4c5866"),CragMoss=new("66704a"),CragBrass=new("8f6a2a"),CragIron=new("343a44"),CragWind=new("a8dcff"),CragPale=new("f4fbff"),CragDeep=new("214a6c"),CragSnow=new("dfeaf4"),CragCloud=new("6f86a4"),CragGold=new("ffc65a"),CragHorn=new("5a4632"),CragCream=new("cdbb92"),CragHide=new("3f3a5c");
    static readonly (Color,Color,Color) CragInk=(CragPale,CragWind,CragDeep);
    static RotSkin Craggy(Color body,Color second,Color glow,float ember=.35f,float grain=1.4f,float gloss=.1f,float metal=0)=>new(body,second,glow,glow.Darkened(.3f),ember,grain,gloss,metal,.2f,.008f);

    // ── Fang · the wind cups ─────────────────────────────────────────────────
    static Vector3 QuarterTurn(Vector3 p){float a=MathF.Round(MathF.Atan2(p.Y,p.X)/(MathF.PI/2))*(MathF.PI/2);return p.Rotated(SZ,-a);}
    static float WindGauge(Vector3 p)
    {
        // Four hollow cups on a cross. They turn about Z and every cup's mouth looks back along the turn.
        var q=QuarterTurn(p);float d=Rod(q,new(0,0,0),new(.78f,0,0),.055f,.04f);d=Join(d,Hoop(q,new(.3f,0,0),SX,.05f,.03f),.015f);d=Join(d,Hoop(q,new(.62f,0,0),SX,.05f,.03f),.015f);
        var at=new Vector3(1.0f,.02f,0);var r=q-at;float cup=MathF.Max(MathF.Abs(r.Length()-.27f)-.032f,-r.Y-.02f);d=Join(d,cup,.02f);d=Join(d,Hoop(q,at-SY*.02f,SY,.275f,.04f),.015f);d=Join(d,Chain(q,.02f,(at+SY*.27f,.06f),(at+SY*.4f,.045f),(at+SY*.52f,.005f)),.03f);
        foreach(float z in new[]{-.14f,0f,.14f})d=Join(d,Hoop(q,at+new Vector3(0,.12f,0),(SY+SZ*z).Normalized(),.25f,.018f),.01f);
        d=Join(d,Chain(p,.03f,(new(0,0,-.2f),.12f),(new(0,0,.06f),.15f),(new(0,0,.24f),.07f),(new(0,0,.36f),.1f),(new(0,0,.6f),.008f)),.03f);return Join(d,Hoop(p,new(0,0,0),SZ,.17f,.045f),.02f);
    }
    static float GaugeStaff(Vector3 p)
    {
        // The wooden post it was torn off with, still with two bolts and a splintered foot.
        float d=Chain(p,.03f,(new(0,0,.1f),.09f),(new(.02f,0,-.5f),.075f),(new(-.01f,0,-1.05f),.09f));foreach(float z in new[]{.02f,-.3f,-.62f})d=Join(d,Hoop(p,new(.01f,0,z),SZ,.085f,.034f),.015f);d=Join(d,Rod(p,new(-.17f,0,-.3f),new(.19f,0,-.3f),.032f,.032f),.015f);for(int j=0;j<4;j++){float a=j*1.7f;d=Join(d,Chain(p,.01f,(new(.05f*MathF.Cos(a),.05f*MathF.Sin(a),-1.0f),.045f),(new(.07f*MathF.Cos(a),.07f*MathF.Sin(a),-1.18f-.07f*(j%3)),.004f)),.02f);}return d;
    }
    float WindCups(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};AfterBodies(f);int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();var up=(SZ-face*face.Z).Normalized();float tall=HcCrown(c,self).Z-HcFoot(c,self).Z;
        var brass=Craggy(CragBrass,new("5f8f7c"),CragWind,.4f,1.6f,.25f,.45f);var wood=Craggy(CragHorn,CragBrass,CragWind,.15f,2.4f,.08f);
        // The wind has them before the wyvern does. They turn faster all the way in and mill on after the blow.
        float Turn(float t){float a=3*t;a+=20*Math.Max(0,Math.Min(t,.62f)-.12f)*Ease(t,.1f,.6f);a+=t>.62f?26*(Math.Min(t,1.05f)-.62f):0;return a+(t>1.05f?18*(1-MathF.Exp(-2.2f*(t-1.05f)))/2.2f:0);}
        float Lean(float t)=>.1f-.45f*Ease(t,.34f,.6f)+1.35f*Ease(t,.6f,.77f)-.5f*Ease(t,1.06f,1.4f);
        Basis Set(float t){float a=Lean(t);var z=(up*MathF.Cos(a)+far*MathF.Sin(a)+face*.42f).Normalized();return Stand(far*MathF.Cos(a)-up*MathF.Sin(a),z);}
        const float size=1.02f;var bite=chest+face*.62f+SZ*.2f-far*.1f;Vector3 Hub(float t){var over=Runner(c)+SZ*(MathF.Max(tall,1.6f)+1.55f+.25f*Ease(t,.3f,.58f))+fh*.3f+far*.2f;return over.Lerp(bite,Ease(t,.6f,hit))+SZ*(.9f*Ease(t,1.1f,1.5f)*Ease(t,1.1f,1.5f));}
        Flesh(f,null,"Gauge post",()=>Of("wyvern post",GaugeStaff,new(-.24f,-.16f,-1.4f),new(.26f,.16f,.26f),.0195f,p=>new(MathF.Abs(MathF.Sin(p.Z*9))<.05f?.4f:0,MathF.Abs(p.Z+.3f)<.05f||MathF.Abs(p.Z-.02f)<.05f||MathF.Abs(p.Z+.62f)<.05f?1:0,p.Z<-1.02f?.6f:0)),wood,.05f,1.5f,t=>Put(Hub(t)-Set(t).Z*.08f,Set(t),size*(.4f+.6f*Ease(t,.05f,.24f))),.1f,.14f);
        Flesh(f,null,"Wind cups",()=>Of("wyvern cups",WindGauge,new(-1.36f,-1.36f,-.38f),new(1.36f,1.36f,.7f),.0295f,p=>{var q=QuarterTurn(p);var r=q-new Vector3(1.0f,.02f,0);return new(r.Length()<.262f?.45f:0,MathF.Sin(q.X*13)*MathF.Sin(p.Z*11+q.X*4)>.55f?.8f:0,MathF.Abs(p.Z)<.03f&&q.X<.2f?.5f:0);}),brass,.05f,1.5f,t=>Put(Hub(t),Set(t)*new Basis(SZ,-Turn(t)),size*(.4f+.6f*Ease(t,.05f,.24f))),.1f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.7f*Ease(t,.3f,hit)));
        for(int k=0;k<4;k++){int kk=k;foreach(var (a,b) in new[]{(.3f,.78f),(.8f,1.3f)})if(k%2==0||a>.5f)InkStroke(f,"Wind in the cups",t=>{var s=Set(t);float o=-Turn(t)+kk*MathF.PI/2+.25f;return Hub(t)+(s.X*MathF.Cos(o)+s.Y*MathF.Sin(o))*1.05f*size;},t=>(Math.Clamp(t-.05f,a,b-.004f),Math.Clamp(t,a+.004f,b)),face,SZ,.09f,.12f,a,b+.14f,CragInk);}
        var blow=chest+face*.45f;HcBurst(c,HcWorld(m),hit,4.4f,9);Pop(f.Light("Cups land",blow+face*.3f,3.2f,CragPale,Surface.Starburst,1),hit-.01f,.17f);Stagger(c,m,hit,far,.22f,.3f,.3f);Stagger(c,m,hit+.32f,far,.05f,.24f,.3f);Slivers(f,blow,far,1.2f,7,CragBrass.Lightened(.4f),hit,.1f);HcLamp(f.Hub("Cup lamp",chest+fh*1.1f),c,CragWind,4,.6f,hit-.02f,1.2f);
        for(int j=0;j<4;j++){float z=(j-1.5f)*.26f;Scored(f,"Cup dent",[blow+up*z-far*.42f,blow+up*(z+.05f)+face*.08f,blow+up*z+far*.42f],.06f,j%2==0?CragWind:CragPale,hit+.02f*j,.05f,.2f);}
        // What they caught goes round the wyvern and into its turn.
        for(int j=0;j<3;j++){int jj=j;float at=1.12f+.04f*j;InkStroke(f,"Caught wind",t=>{float u=Math.Clamp((t-at)/.34f,0,1);float a=jj*2.1f+u*6;return HcFoot(c,self)+(x*MathF.Cos(a)+fh*MathF.Sin(a))*(1.25f*(1-.35f*u))+SZ*(.3f+(tall+.3f)*u);},t=>(Math.Clamp(t-.13f,at,at+.336f),Math.Clamp(t,at+.004f,at+.34f)),face,SZ,.09f,.16f,at,at+.48f,CragInk);}
        return 0;
    }

    // ── Gust · the face in the cloud ─────────────────────────────────────────
    static float StormFace(Vector3 p)
    {
        // The wind from the corner of an old map: shut eyes, full cheeks, a small round mouth and hair that is all curls. It looks along +X.
        var q=p with{Y=MathF.Abs(p.Y)};float d=Join(Egg(p,new(0,0,.08f),new(.7f,.64f,.74f)),Egg(q,new(.36f,.3f,-.24f),new(.36f,.34f,.32f)),.14f);
        d=Join(d,Chain(p,.05f,(new(.58f,0,.3f),.09f),(new(.8f,0,.06f),.11f),(new(.84f,0,-.03f),.13f)),.06f);d=Join(d,Egg(q,new(.8f,.1f,-.04f),new(.09f,.07f,.07f)),.04f);d=Join(d,Chain(q,.04f,(new(.62f,.08f,.38f),.07f),(new(.6f,.32f,.42f),.085f),(new(.42f,.54f,.26f),.04f)),.05f);
        d=Join(d,Egg(q,new(.55f,.27f,.2f),new(.13f,.15f,.1f)),.03f);d=Bite(d,Chain(q,.01f,(new(.68f,.14f,.17f),.018f),(new(.7f,.27f,.12f),.02f),(new(.58f,.41f,.16f),.016f)),.015f);
        d=Join(d,Chain(p,.06f,(new(.6f,0,-.36f),.2f),(new(.88f,0,-.36f),.15f)),.07f);d=Join(d,Hoop(p,new(.97f,0,-.36f),SX,.12f,.065f),.03f);d=Bite(d,Rod(p,new(.7f,0,-.36f),new(1.2f,0,-.36f),.07f,.1f),.02f);d=Join(d,Egg(p,new(.42f,0,-.68f),new(.24f,.2f,.17f)),.08f);
        for(int j=0;j<11;j++){float b=-.95f+j*(MathF.PI+1.9f)/10;var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));float l=1+.22f*(j%2);var a=o*.6f+new Vector3(.12f,0,.06f);var e=o*(.98f*l)+new Vector3(-.42f*l,0,.02f);var t=o*(.86f*l)+new Vector3(-1.0f*l,0,.1f);d=Join(d,Chain(p,.05f,(a,.2f),(o*.86f+SX*-.12f,.23f),(e,.16f),(t,.09f)),.07f);var w=o*(1.05f*l)+new Vector3(-.92f*l,0,.12f);d=Join(d,Hoop(p,w,SX.Cross(o),.17f,.065f),.05f);}
        return d;
    }
    float CloudFace(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var up=(SZ-face*face.Z).Normalized();var feet=c.Marks.Select(m=>HcFoot(c,m)with{Z=0}).ToArray();
        var row=((feet.OrderBy(p=>p.Dot(x)).Last()-feet.OrderBy(p=>p.Dot(x)).First())with{Z=0});var blow=(row.Length()>.1f?row.Normalized():x);if(blow.Dot(x)<0)blow=-blow;var first=feet.OrderBy(p=>p.Dot(x)).First();
        var seat=first-blow*2.75f+SZ*1.75f+fh*.1f;var look=(blow+fh*.42f-SZ*.06f).Normalized();var skin=Craggy(new("4d6382"),new("b4c6da"),CragPale,.3f,1.0f,.04f);
        float Full(float t)=>Ease(t,.42f,.84f)*(1-Ease(t,.92f,1.3f));Vector3 At(float t)=>seat-look*(.3f*Full(t))+look*(.22f*Tug(t,.94f,.4f))+SZ*(.05f*MathF.Sin(t*5)-1.6f*(1-Ease(t,.05f,.36f)));
        Flesh(f,null,"Face in the cloud",()=>Of("wyvern cloud face",StormFace,new(-1.6f,-1.56f,-1.3f),new(1.18f,1.56f,1.62f),.0415f,p=>{var q=p with{Y=MathF.Abs(p.Y)};bool mouth=p.X>.72f&&new Vector2(p.Y,p.Z+.36f).Length()<.1f;float lid=MathF.Abs(q.Z-.15f);bool eye=p.X>.5f&&q.Y is >.13f and <.42f&&lid<.04f;float back=Ease(-p.X,-.2f,.9f);return new(mouth?1:0,eye||mouth?0:.25f+.75f*back*(.6f+.4f*MathF.Sin(p.Length()*16)),eye?1:mouth?0:.25f*(1-back));}),skin,.05f,1.86f,t=>{float g=Full(t);float size=.94f*(.3f+.7f*Ease(t,.05f,.36f));return new(Stand(look,SZ)*new Basis(SY,-.16f*g+.1f*Tug(t,.94f,.4f))*Basis.FromScale(new Vector3(size*(1-.06f*g),size*(1+.15f*g),size*(1+.1f*g))),At(t));},.12f,.2f,(q,t)=>q.SetShaderParameter("ember",.15f+.7f*Ease(t,.6f,.95f)*(1-Ease(t,1.2f,1.5f))));
        for(int j=0;j<7;j++){float a=j*.9f;Fume(f,null,"Cloud",LowBank,(CragCloud,CragSnow,CragPale),.7f,.05f+.02f*j,1.8f-.02f*j,t=>Put(At(t)-look*(.7f+.25f*(j%3))+(up*MathF.Cos(a)+blow.Cross(up)*MathF.Sin(a))*.6f-SZ*.35f,new Basis(SZ,a+t*(j%2==0?1.3f:-1.1f)),.85f+.3f*(j%2)));}
        Vector3 Lips(float t)=>At(t)+Stand(look,SZ)*new Vector3(1.0f,0,-.36f)*.94f;
        // First it breathes in: grass and air run to its mouth. Then it blows along the row.
        for(int j=0;j<6;j++){int jj=j;float at=.4f+.05f*j;var from=first+blow*(.4f+.7f*(j%3))+fh*(1.2f-.5f*j)+SZ*(.2f+.35f*(j%4));InkStroke(f,"Breath in",t=>{float u=Math.Clamp((t-at)/.26f,0,1);return from.Lerp(Lips(t),u*u)+SZ*(.3f*Crest(u))+fh*(.16f*MathF.Sin(u*8+jj));},t=>(Math.Clamp(t-.1f,at,at+.256f),Math.Clamp(t,at+.004f,at+.26f)),face,SZ,.06f,.14f,at,at+.38f,CragInk);}
        float reach=(row.Length()+6.2f);
        for(int j=0;j<9;j++){int jj=j;float at=.93f+.022f*j;float lane=(j%3-1)*.55f,h=.35f+.42f*(j/3);InkStroke(f,"Gust",t=>{float u=Math.Clamp((t-at)/.34f,0,1);var p=Lips(.95f);float o=Ease(u,0,.4f);return p+blow*(reach*u)+fh*(lane*o)+SZ*((h+.12f*MathF.Sin(u*15+jj*2)-p.Z)*o);},t=>(Math.Clamp(t-.13f,at,at+.336f),Math.Clamp(t,at+.004f,at+.34f)),face,SZ,.13f,.22f,at,at+.6f,CragInk);}
        for(int j=0;j<10;j++){float at=.93f+.02f*j;float lane=(j%4-1.5f)*.5f;Fume(f,null,"Blown dust",LowBank,(CragDeep.Lightened(.25f),CragSnow,CragPale),.55f,at,at+.62f,t=>{float u=(t-at)/.62f;var p=Lips(.95f);float go=1-MathF.Pow(1-u,2.2f);return Put((p+blow*(reach*go)+fh*(lane*go))with{Z=Mathf.Lerp(p.Z,.35f+.25f*(j%3),Ease(go,0,.4f))},new Basis(SZ,j+t*5),.4f+1.0f*go);});}
        for(int j=0;j<12;j++){float at=.98f+.02f*(j%6);var from=first+blow*(-.8f+.35f*j)+fh*(1.1f-.42f*(j%6));Pop(f.Limb("Torn grass",from+SZ*.1f,from+SZ*.32f+blow*.2f,.05f,j%2==0?SodGreen:CragMoss.Lightened(.3f),Surface.Plain),at,.4f);Scored(f,"Flying grass",[from+SZ*.15f,from+blow*1.2f+SZ*(.7f+.1f*(j%4)),from+blow*2.6f+SZ*(.5f+.3f*(j%3))],.045f,j%2==0?new("a7c25a"):new("6f8a3a"),at,.16f,.12f);}
        for(int k=0;k<c.Marks.Length;k++){
            int m=c.Marks[k];var chest=HcChest(c,m);HcBurst(c,HcWorld(m),hit,3.6f,7);Pop(f.Light("Gust lands",chest-blow*.3f+face*.6f,2.9f,CragPale,Surface.Starburst,.95f),hit-.01f,.17f);Stagger(c,m,hit,blow,.5f,.42f,.75f);
        }
        HcLamp(f.Hub("Cloud lamp",seat+fh*1.2f),c,CragWind,5,.6f,.4f,1.5f);
        return 0;
    }

    // ── Venom Tail · it comes up between them ────────────────────────────────
    static float TailPlate(Vector3 p)
    {
        // One joint, a unit long up Z: a flared scale collar, a waist and a pair of back spines on -X.
        float d=Chain(p,.05f,(new(0,0,-.08f),.2f),(new(0,0,.25f),.27f),(new(0,0,.62f),.2f),(new(0,0,1.05f),.2f));for(int j=0;j<7;j++){float a=j*MathF.Tau/7;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);d=Join(d,Chain(p,.02f,(o*.16f+SZ*.02f,.09f),(o*.27f+SZ*.3f,.1f),(o*.3f+SZ*.56f,.012f)),.03f);}
        foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(-.18f,.08f*k,.3f),.09f),(new(-.42f,.15f*k,.5f),.055f),(new(-.6f,.19f*k,.86f),.005f)),.04f);foreach(float z in new[]{.1f,.3f,.5f,.7f})d=Bite(d,Rod(p,new(.3f,-.13f,z),new(.3f,.13f,z),.035f,.035f),.02f);return d;
    }
    static float TailSting(Vector3 p)
    {
        // A swollen gland with a hooked needle. It points along Z and hooks towards +X.
        float d=Chain(p,.06f,(new(0,0,-.1f),.18f),(new(0,0,.2f),.3f),(new(.02f,0,.5f),.24f));d=Join(d,Chain(p,.03f,(new(.02f,0,.5f),.19f),(new(-.05f,0,.86f),.12f),(new(.04f,0,1.2f),.07f),(new(.26f,0,1.52f),.006f)),.05f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.02f,(new(0,.12f*k,.62f),.08f),(new(-.02f,.3f*k,.8f),.05f),(new(.02f,.34f*k,1.06f),.005f)),.03f);d=Bite(d,Egg(p,new(.16f,.17f*k,.24f),new(.1f,.09f,.17f)),.03f);}return Join(d,Hoop(p,new(0,0,.0f),SZ,.19f,.05f),.02f);
    }
    float ForkedTail(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=WyvernStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var feet=c.Marks.Select(m=>HcFoot(c,m)with{Z=0}).ToArray();var self=HcFoot(c,c.Who.Id)with{Z=0};
        var mid=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;if(feet.Length==1)mid-=x*1.5f;var hole=mid-fh*.35f;
        var hide=Craggy(CragHide,new("8a7aa8"),MoonRot,.35f,2.0f,.14f);var gland=Craggy(new("4b5a2a"),CragCream,MoonRot,.75f,1.2f,.2f);
        // It goes down by its own feet, a ripple crosses, and it comes up between them already split in two.
        TurfKick(f,self+(mid-self).Normalized()*.9f,.1f,7,.7f);InkStroke(f,"Under the turf",t=>{float u=Math.Clamp((t-.12f)/.26f,0,1);return self.Lerp(hole,u)+SZ*.09f+SZ.Cross((hole-self).Normalized())*(.35f*MathF.Sin(u*11)*(1-u));},t=>(Math.Clamp(t-.12f,.12f,.376f),Math.Clamp(t,.124f,.38f)),SZ,face,.2f,.24f,.12f,.62f,(new("eaff9a"),MoonRot,new("2c4418")));
        TurfKick(f,hole,.38f,12,1.2f);HcGrow(f.Floor("Hole",hole+SZ*.07f,1.5f,new("0e0c12"),Surface.Smoke,1),.36f,.1f,1.9f,.12f);for(int j=0;j<9;j++){float a=j*.7f;var o=SX.Rotated(SZ,a);Flesh(f,null,"Clod",()=>Of("wyvern clod",q=>Egg(q,default,new(.24f,.19f,.15f))+.03f*MathF.Sin(q.X*21)*MathF.Sin(q.Y*17+q.Z*9),new(-.32f,-.28f,-.24f),new(.32f,.28f,.24f),.026f,q=>new(0,q.Z>.05f?.8f:0,0)),Craggy(SodEarth,SodGreen,MoonRot,.05f,2.6f,.03f),.38f,1.95f,t=>Put(hole+o*(.72f+.1f*(j%3))+SZ*(.04f+.5f*Crest((t-.38f)/.24f)),new Basis(SZ,a)*new Basis(SY,2.6f*Ease(t,.38f,.62f)),1+.3f*(j%2)),.02f,.12f);}
        const int joints=7;
        for(int k=0;k<c.Marks.Length;k++){
            int m=c.Marks[k],kk=k;var chest=HcChest(c,m);var side=((feet[k]-mid)with{Z=0}).Normalized();var goal=chest+SZ*.12f-side*.12f+face*.2f;
            Vector3 Tip(float t){var rear=hole+side*(.75f+.1f*MathF.Sin(t*9+kk*2))+SZ*(3.05f+.1f*MathF.Sin(t*7+kk))+fh*.1f;return Track(t,(.36f,hole-SZ*1.4f,default,1),(.74f,rear,hole+SZ*2.3f,1),(.92f,rear-side*.3f+SZ*.22f,rear,1),(hit,goal,rear+side*.9f+SZ*.2f,2.2f),(1.24f,goal-SZ*.05f,goal,1),(1.5f,rear-SZ*.3f,goal-side*.5f+SZ*1.2f,1),(1.86f,hole-SZ*1.4f,hole+SZ*2.0f,1.4f),(2.1f,hole-SZ*1.5f,hole-SZ,1));}
            Vector3 Along(float t,float u){var a=hole-SZ*.5f;var e=Tip(t);float rise=Ease(t,.36f,.72f)*(1-Ease(t,1.52f,1.86f));var b=hole+SZ*(1.7f*rise-.6f)-side*(.35f*rise);var g=Ease(t,.92f,hit)*(1-Ease(t,1.26f,1.5f));var cc=e.Lerp(hole+side*.2f+SZ*2.0f,.55f)+SZ*(.25f+1.15f*g)*rise-side*(.35f*(1-g)*rise);return a.Lerp(b,u).Lerp(b.Lerp(cc,u),u).Lerp(b.Lerp(cc,u).Lerp(cc.Lerp(e,u),u),u);}
            Vector3 Node(float t,int j)=>Along(t,j/(joints+1.35f));
            for(int j=0;j<joints;j++){int jj=j;float fat=1.02f-.075f*j;Flesh(f,null,"Tail joint",()=>Of("wyvern joint",TailPlate,new(-.68f,-.42f,-.36f),new(.42f,.42f,1.32f),.0305f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(p.X>.16f&&MathF.Abs(MathF.Sin((p.Z-.2f)*MathF.PI/.2f))>.9f?.7f:0,p.X<-.34f||r>.28f?.9f:0,p.Z>.7f?.6f:0);}),hide,.36f,1.9f,t=>{var a=Node(t,jj);var b=Node(t,jj+1);var z=(b-a);float l=Math.Max(.05f,z.Length());z/=l;var bend=(Node(t,jj+2)-b).Normalized()-z;var xx=bend.Length()>.02f?bend:side;var y=z.Cross(xx);if(y.Length()<.01f)y=face;var set=Stand(y.Normalized().Cross(z),z);return new(set*Basis.FromScale(new Vector3(fat,fat,l)),a);},.05f,.1f,(q,t)=>q.SetShaderParameter("ember",.2f+.8f*Near(MathF.Abs(t-(hit-.02f*(joints-jj))),.12f)));}
            Flesh(f,null,"Sting",()=>Of("wyvern sting",TailSting,new(-.4f,-.48f,-.36f),new(.46f,.48f,1.64f),.0275f,p=>{bool window=new Vector3((p.X-.16f)/.12f,(MathF.Abs(p.Y)-.17f)/.11f,(p.Z-.24f)/.19f).Length()<1.05f;return new(window||p.Z>1.36f?1:0,p.Z>.62f?.9f:0,p.Z is >.5f and <.6f?.6f:0);}),gland,.36f,1.9f,t=>{var a=Node(t,joints);var z=(Along(t,1)-a).Normalized();var y=z.Cross(side);if(y.Length()<.05f)y=face;return Put(a,Stand(y.Normalized().Cross(z),z),.66f);},.05f,.1f,(q,t)=>q.SetShaderParameter("ember",.5f+.6f*Ease(t,.6f,hit)-.9f*Ease(t,hit,1.3f)));
            foreach(int w in new[]{-1,1})InkStroke(f,"Sting's path",t=>Along(t,1)+ScreenUp(face)*(.12f*w),t=>(Math.Clamp(t-.07f,.92f,hit-.004f),Math.Clamp(t,.924f,hit)),face,SZ,.08f,.16f,.92f,hit+.18f,(new("f4ffc4"),MoonRot,new("2c4418")));
            HcBurst(c,HcWorld(m),hit,4.2f,8);Pop(f.Light("Sting lands",goal+face*.5f,3.0f,new("f2ffc0"),Surface.Starburst,1),hit-.01f,.17f);Spatter(f,goal,side*.7f+fh*.3f,9,hit,1.0f,MoonRot,new("35501a"));Stagger(c,m,hit,side,.24f,.32f,.45f);Stagger(c,m,hit+.46f,side,.03f,.2f,.3f);
            // It pumps twice and the poison shows in the veins.
            for(int j=0;j<5;j++){float a=-1.2f+j*.6f;var o=(ScreenUp(face)*MathF.Cos(a*1.6f+3.1f)+x*MathF.Sin(a*1.6f+3.1f));var p=OnBody(c,m,goal+face*.12f)();Scored(f,"Vein",[p,p+o*.3f+x*.07f,p+o*.52f-x*.05f,p+o*.8f],.055f,j%2==0?MoonRot:new("8fc03a"),hit+.04f+.02f*j,.12f,.3f);}
            HcLamp(f.Hub("Venom lamp",chest+fh*1.1f),c,MoonRot,4,.6f,hit-.05f,1.6f);
        }
        return 0;
    }
    static Vector3 ScreenUp(Vector3 face)=>(SZ-face*face.Z).Normalized();

    // ── Killing Dive · the plumb line ────────────────────────────────────────
    static float PlumbBob(Vector3 p)
    {
        // Tip at the origin, body up Z: a steel point, a turned brass belly with engraving, a knurled cap and an eye for the cord.
        float r=new Vector2(p.X,p.Y).Length();float d=Chain(p,.03f,(new(0,0,.0f),.004f),(new(0,0,.34f),.15f),(new(0,0,.62f),.3f),(new(0,0,.92f),.33f),(new(0,0,1.12f),.22f),(new(0,0,1.26f),.12f));
        foreach(var (z,w,g) in new[]{(.4f,.2f,.035f),(.8f,.335f,.04f),(1.02f,.31f,.035f),(1.2f,.18f,.035f)})d=Join(d,Hoop(p,new(0,0,z),SZ,w,g),.02f);d=Join(d,Rod(p,new(0,0,1.24f),new(0,0,1.46f),.16f,.14f)+.012f*MathF.Sin(MathF.Atan2(p.Y,p.X)*14),.02f);d=Join(d,Hoop(p,new(0,0,1.6f),SY,.09f,.035f),.02f);
        float a=MathF.Atan2(p.Y,p.X);float cut=MathF.Abs(MathF.Sin(a*4))*r;return p.Z is >.5f and <.78f?Bite(d,MathF.Max(cut-.05f,.29f-r+.02f*0-(r-.2f)*.4f),.02f):d;
    }
    float PlumbLine(Casting c)
    {
        c.Beats(.54f,.98f,1.46f,2.3f);
        const float still=1.0f,hit=1.2f;
        var f=WakeRoom(c,2.46f);var s=WyvernStudy!;bool dying=!s.Clean,quick=dying&&s.Improved;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        float size=dying?1.12f:.92f;var glow=dying?CragGold:CragWind;var brass=Craggy(CragBrass,CragSlate,glow,dying?.6f:.35f,1.4f,.3f,.5f);var cord=Craggy(CragCream,CragHorn,glow,.2f,2f,.06f);
        // It hangs from nothing anyone can see. The swing gets smaller until the point is over the crown and the cord is still.
        float Wide(float t)=>1.35f*(1-Ease(t,.22f,still));float Ang(float t)=>t*8.5f+3*t*t;Vector3 Sway(float t)=>x*(Wide(t)*MathF.Cos(Ang(t)))+fh*(Wide(t)*MathF.Sin(Ang(t)));
        var eye=crown+SZ*8;var rest=dying?(foot+fh*.2f+far*.1f):(foot-far*.75f+fh*.7f);
        Vector3 Tip(float t){var hang=crown+SZ*(.5f+4*(1-Ease(t,.05f,.36f))+.16f*Ease(t,still+.02f,1.1f))+Sway(t);if(t<1.1f)return hang;if(t<hit)return hang.Lerp(chest+SZ*.2f+face*.12f,MathF.Pow((t-1.1f)/(hit-1.1f),2));return dying?Track(t,(hit,chest+SZ*.2f+face*.12f,default,1),(1.27f,rest-SZ*.34f,foot+SZ*.6f,1),(2.5f,rest-SZ*.34f,rest,1)):Track(t,(hit,chest+SZ*.2f+face*.12f,default,1),(1.44f,crown-far*.9f+SZ*.8f+fh*.4f,chest-far*.7f+SZ*1.3f,.7f),(1.9f,crown-far*.5f+SZ*1.7f,crown-far*1.0f+SZ*1.2f,1),(2.4f,crown+SZ*5,crown+SZ*3,1.4f));}
        Basis Set(float t){var z=(eye-Tip(t)).Normalized();if(t>hit&&dying)z=(SZ-far*.13f+fh*.06f).Normalized();return Stand(x,z)*new Basis(SZ,t*(t<still?3.2f:0)+(t>1.1f?26*(Math.Min(t,hit)-1.1f):0));}
        Flesh(f,null,"Plumb bob",()=>Of("wyvern bob",PlumbBob,new(-.46f,-.46f,-.08f),new(.46f,.46f,1.8f),.0225f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(p.Z is >.5f and <.78f&&r<.262f||p.Z<.12f?1:0,p.Z<.38f?1:0,p.Z is >1.26f and <1.46f?.5f:0);}),brass,.05f,2.4f,t=>Put(Tip(t),Set(t),size),.06f,.2f,(q,t)=>q.SetShaderParameter("ember",(dying?.5f:.3f)+.9f*Ease(t,still-.1f,hit)*(1-Ease(t,1.5f,2.0f))));
        for(int j=0;j<5;j++){int jj=j;Flesh(f,null,"Cord",()=>Of("wyvern cord",p=>{float d0=1e9f;foreach(int k in new[]{0,1,2}){float a=p.Z*15+k*MathF.Tau/3;var o=new Vector2(p.X-.028f*MathF.Cos(a),p.Y-.028f*MathF.Sin(a)).Length()-.036f;d0=MathF.Min(d0,o);}return MathF.Max(d0*.8f,MathF.Abs(p.Z-.5f)-.5f);},new(-.1f,-.1f,-.06f),new(.1f,.1f,1.06f),.0145f,p=>new(0,MathF.Sin(p.Z*15+MathF.Atan2(p.Y,p.X))>.3f?.8f:0,0)),cord,.05f,dying?1.3f+.02f*j:2.36f,t=>{var a=Tip(t)+Set(t).Z*(1.66f*size);var z=(eye-a).Normalized();return new(Stand(x,z)*Basis.FromScale(new Vector3(1.1f,1.1f,1.2f)),a+z*(1.2f*jj));},.06f,.1f);}
        if(dying)for(int j=0;j<3;j++){int jj=j;float at=1.3f+.05f*j;Flesh(f,null,"Fallen cord",()=>Of("wyvern coil",p=>Hoop(p,default,SZ,.42f,.05f)+.012f*MathF.Sin(MathF.Atan2(p.Y,p.X)*18+p.Z*30),new(-.56f,-.56f,-.1f),new(.56f,.56f,.1f),.0195f),cord,at,2.4f,t=>{float u=Ease(t,at,at+.16f);return Put(rest+fh*(.35f+.12f*jj)-far*(.5f-.2f*jj)+SZ*(.07f+.05f*jj+1.6f*(1-u)*(1-u)),new Basis(x,(1-u)*1.1f+.1f*jj)*Basis.FromScale(new Vector3(1-.12f*jj,.8f+.1f*jj,1)),1);},.03f,.14f);}
        // Its point draws the swing on the grass.
        for(int k=0;k<2;k++){int kk=k;InkStroke(f,"Chalked swing",t=>(foot+Sway(t))with{Z=.09f},t=>(Math.Clamp(t-(.34f-.1f*kk),.24f,still-.004f),Math.Clamp(t,.244f,still)),SZ,face,.13f-.05f*kk,.4f,.24f,1.2f,(CragPale,glow,dying?new("6a3c0c"):CragDeep));}
        Pop(f.Floor("True",foot+SZ*.08f,1.1f,glow,Surface.Sundial,.9f),still-.02f,.2f);foreach(int k in new[]{-1,1})HcSpan(Lit(f.Limb("Cross hair",foot+(k<0?x:fh)*-.7f+SZ*.1f,foot+(k<0?x:fh)*.7f+SZ*.1f,.05f,CragPale,Surface.Plain),.8f),still-.02f,hit,.06f);
        var blow=chest+SZ*.2f+face*.5f;
        for(int k=-1;k<2;k++){float o=k*.2f;InkStroke(f,"Drop",t=>Tip(t)+x*o+SZ*(.5f+.2f*MathF.Abs(o)),t=>(1.1f,Math.Clamp(t,1.104f,hit)),face,x,.09f,.2f,1.1f,hit+.16f,(CragPale,glow,dying?new("6a3c0c"):CragDeep));}
        HcBurst(c,HcWorld(m),hit,dying?6.4f:4.4f,dying?13:8);Pop(f.Light("Point lands",blow,dying?4.6f:3.2f,dying?new("fff0c8"):CragPale,Surface.Starburst,1),hit-.01f,.19f);HcLamp(f.Hub("Bob lamp",chest+fh*1.1f),c,glow,5,.8f,.9f,1.8f);
        if(dying){
            TurfKick(f,rest,1.26f,13,1.5f);GraveDust(f,rest,1.26f,.8f,CragGold);foreach(float w in new[]{2.4f,3.6f})Brief(f.Floor("Weight",rest+SZ*.07f,w,glow,Surface.Wave,.9f),1.25f+.05f*(w-2.4f),.34f,.1f);for(int j=0;j<8;j++){float a=j*.785f+.2f;var o=SX.Rotated(SZ,a);Scored(f,"Split turf",[rest+o*.3f+SZ*.08f,rest+o*.8f+SZ.Cross(o)*.12f+SZ*.08f,rest+o*(1.3f+.2f*(j%3))+SZ*.08f],.08f,j%2==0?CragGold:new("3a2a12"),1.26f+.01f*j,.08f,.7f);}
            Fell(c,m,hit,far,2.5f);
            if(quick){for(int j=0;j<3;j++){int jj=j;float at=1.62f+.04f*j;InkStroke(f,"Second wind",t=>{float u=Math.Clamp((t-at)/.3f,0,1);float a=jj*2.1f+u*6;return HcFoot(c,self)+(x*MathF.Cos(a)+fh*MathF.Sin(a))*1.1f+SZ*(.3f+2.0f*u);},t=>(Math.Clamp(t-.12f,at,at+.296f),Math.Clamp(t,at+.004f,at+.3f)),face,SZ,.09f,.16f,at,at+.42f,CragInk);}}
        }else{Stagger(c,m,hit,far,.34f,.36f,.8f);}
        return 0;
    }

    // ── Twin Stings · two hornets blown in glass ─────────────────────────────
    static float GlassHornet(Vector3 p)
    {
        // It flies along +X. The tail bends down and under so the sting points forward.
        var q=p with{Y=MathF.Abs(p.Y)};float d=Join(Egg(p,new(.5f,0,.05f),new(.19f,.23f,.21f)),Egg(p,new(.12f,0,.1f),new(.3f,.23f,.25f)),.05f);d=Join(d,Egg(q,new(.57f,.15f,.1f),new(.11f,.1f,.15f)),.02f);
        d=Join(d,Chain(p,.03f,(new(-.12f,0,.08f),.09f),(new(-.26f,0,.05f),.075f),(new(-.45f,0,0),.24f),(new(-.72f,0,-.16f),.27f),(new(-.88f,0,-.46f),.2f),(new(-.84f,0,-.74f),.09f),(new(-.66f,0,-1.02f),.004f)),.05f);
        foreach(var at in new[]{new Vector3(-.38f,0,.02f),new(-.58f,0,-.07f),new(-.77f,0,-.24f)})d=Join(d,Hoop(p,at,new Vector3(.8f,0,.5f).Normalized(),.255f,.028f),.02f);
        foreach(var (a,b,e) in new[]{(new Vector3(.3f,.12f,-.08f),new Vector3(.42f,.42f,-.12f),new Vector3(.5f,.46f,-.5f)),(new(.1f,.14f,-.1f),new(.06f,.5f,-.12f),new(.0f,.56f,-.55f)),(new(-.06f,.12f,-.06f),new(-.26f,.46f,-.08f),new(-.42f,.52f,-.5f))})d=Join(d,Chain(q,.02f,(a,.05f),(b,.038f),(e,.018f)),.03f);
        d=Join(d,Chain(q,.02f,(new(.62f,.07f,.2f),.035f),(new(.8f,.16f,.34f),.022f),(new(.98f,.26f,.24f),.014f)),.03f);return Join(d,Chain(q,.02f,(new(.66f,.06f,-.06f),.045f),(new(.78f,.08f,-.16f),.03f),(new(.76f,.0f,-.24f),.008f)),.02f);
    }
    static float GlassWing(Vector3 p)
    {
        // One wing, out along +Y from its root, thin with raised veins.
        float w=.24f*MathF.Pow(Math.Clamp(p.Y/1.1f,0,1),.45f)*(1-.55f*MathF.Pow(Math.Clamp((p.Y-.75f)/.45f,0,1),2));float d=MathF.Max(MathF.Max(MathF.Abs(p.X+.12f*p.Y)-w,MathF.Abs(p.Z)-.02f),MathF.Max(-p.Y,p.Y-1.16f));d=Join(d,Chain(p,.01f,(new(.02f,0,0),.045f),(new(.12f,.5f,0),.034f),(new(.02f,1.05f,0),.02f)),.02f);foreach(int k in new[]{-1,0,1})d=Join(d,Chain(p,.01f,(new(0,.05f,0),.028f),(new(-.1f+.1f*k,.55f,0),.026f),(new(-.18f+.14f*k,1.0f,0),.018f)),.015f);return d;
    }
    float GlassHornets(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        float[] hits=[1.6f,1.92f];
        var f=WakeRoom(c,2.8f);var s=WyvernStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var up=ScreenUp(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var home=HcChest(c,self);var way=((foot-HcFoot(c,self))with{Z=0}).Normalized();var far=x*(way.Dot(x)<0?-1:1);
        for(int n=0;n<2;n++){
            int nn=n;float hit=hits[n],born=.12f+.12f*n;int side=n==0?-1:1;var seat=home+way*.9f+x*(.75f*side)+SZ*(1.2f+.35f*n);var glass=Craggy(n==0?new Color("1c4a34"):new("5c3a12"),n==0?new("5fae8c"):new("c8963c"),n==0?MoonRot:new("ffb84a"),.5f,.9f,.55f);
            var stung=chest+SZ*.1f+face*.3f-far*(.25f*(n==0?1:-1));
            // A drop swells into a hornet. It hangs, circles the foe with the other one, and goes in with its tail first.
            Vector3 Path(float t){if(t<.7f)return seat+SZ*(.07f*MathF.Sin(t*13+nn));float ring=1.02f;var hub=crown+SZ*.55f;Vector3 Round(float q){float a=side*(q-ring)*7.4f+(nn==0?2.6f:.5f);return hub+x*(1.5f*MathF.Cos(a))+fh*(1.05f*MathF.Sin(a))+SZ*(.18f*MathF.Sin(q*9+nn));}if(t<ring)return seat.Lerp(Round(ring),Ease(t,.7f,ring))+SZ*(1.0f*Crest((t-.7f)/(ring-.7f)));if(t<hit-.2f)return Round(t);var a0=Round(hit-.2f);if(t<hit){float u=(t-hit+.2f)/.2f;return a0.Lerp(stung,u*u)+SZ*(.55f*Crest(u));}return stung+(SZ*.7f-far*(.5f*(nn==0?1:-1)))*Ease(t,hit+.1f,hit+.3f);}
            Basis Set(float t){var v=Path(t+.02f)-Path(t-.02f);v=v.Length()<.004f?way:v.Normalized();var look=(v with{Z=v.Z*.3f}+face*.25f).Normalized();if(t>hit-.1f)look=((stung-crown)with{Z=0}).Length()>.05f?(-face*.1f+far*(nn==0?1:-1)).Normalized():look;float tuck=1.0f*Ease(t,hit-.14f,hit)*(1-Ease(t,hit+.1f,hit+.24f));return Stand(look,(SZ-look*look.Z).Normalized())*new Basis(SY,-tuck);}
            float Size(float t)=>.95f*(.12f+.88f*Ease(t,born,born+.38f));
            var spent=hit+.42f;
            Flesh(f,null,"Glass hornet",()=>Of("wyvern hornet",GlassHornet,new(-1.06f,-.66f,-1.1f),new(1.08f,.66f,.46f),.0255f,p=>{bool eye=p.X>.48f&&MathF.Abs(p.Y)>.11f&&p.Z>.0f&&p.X<.7f;bool sac=p.X<-.36f&&p.Z>-.72f;return new(eye?1:sac?.75f:p.Z<-.72f?1:.1f,sac&&MathF.Sin((p.X*.8f+p.Z*.5f)*24)>.2f?0:.6f,sac&&MathF.Sin((p.X*.8f+p.Z*.5f)*24)>.2f?.8f:0);}),glass,born,spent,t=>Put(Path(t),Set(t),Size(t)),.04f,.05f,(q,t)=>q.SetShaderParameter("ember",.4f+.4f*Ease(t,1.1f,hit)-.75f*Ease(t,hit,hit+.2f)));
            foreach(int k in new[]{-1,1})foreach(int pair in new[]{0,1})Flesh(f,null,"Glass wing",()=>Of("wyvern hornet wing",GlassWing,new(-.46f,-.1f,-.09f),new(.3f,1.28f,.09f),.0205f,p=>new(MathF.Abs(p.Z)>.021f?.8f:.15f,.9f,0)),Craggy(new("5f8a90"),new("a8c8d0"),CragPale,.4f,.4f,.5f),born+.1f,spent,t=>{float beat=.55f*MathF.Sin(t*88+pair*1.4f)+.35f;var b=Set(t)*new Basis(SX,k*beat);if(k<0)b*=new Basis(SX,MathF.PI)*new Basis(SY,0);b*=new Basis(SZ,(pair==0?-.1f:.6f)*1.0f);return Put(Path(t)+Set(t)*new Vector3(.16f-.16f*pair,.1f*k,.28f)*Size(t),b,Size(t)*(pair==0?1.0f:.72f)*Ease(t,born+.1f,born+.4f));},.04f,.05f);
            foreach(int w in new[]{-1,1})InkStroke(f,"Hornet's road",t=>Path(t)-Set(t).X*(.8f*Size(t))+up*(.09f*w),t=>(Math.Clamp(t-.16f,.7f,hit-.004f),Math.Clamp(t-.02f,.704f,hit)),face,SZ,.075f,.16f,.7f,hit+.16f,(new("f4ffc4"),n==0?MoonRot:CragGold,new("2c4418")));
            Pop(f.Light("Drop",seat+face*.2f,1.3f,MoonRot,Surface.Starburst,.8f),born,.16f);
            var wound=stung+far*(.1f*(n==0?1:-1));HcBurst(c,HcWorld(m),hit,n==0?3.8f:4.8f,8);Pop(f.Light("Sting lands",wound+face*.4f,2.6f+.7f*n,new("f2ffc0"),Surface.Starburst,1),hit-.01f,.16f);Spatter(f,wound,far*(n==0?-1:1),6,hit+.02f,.8f,MoonRot,new("35501a"));Stagger(c,m,hit,far*(n==0?1:-1),.12f+.05f*n,.24f+.06f*n,.28f+.2f*n);
            // Empty, it is only glass. It cracks and falls.
            Slivers(f,Path(spent),SZ*.3f+fh*.5f,1.0f,10,n==0?new("bfe8c4"):new("f0dca0"),spent-.01f,.13f);Pop(f.Light("Glass breaks",Path(spent)+face*.3f,1.7f,CragPale,Surface.Starburst,.9f),spent-.01f,.14f);
        }
        HcLamp(f.Hub("Hornet lamp",chest+fh*1.1f),c,MoonRot,4,.6f,1.1f,2.2f);
        return 0;
    }

    // ── Downdraft · the windsock ─────────────────────────────────────────────
    static float SockRing(Vector3 p)
    {
        // One sewn band of cloth, a unit long up Z. It is wider at the bottom, puffed between its seams, and open.
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float wide=.5f-.035f*p.Z+.035f*MathF.Sin(MathF.PI*Math.Clamp(p.Z,0,1))+.016f*MathF.Cos(a*8);float d=MathF.Max(MathF.Abs(r-wide)-.032f,MathF.Max(-p.Z,p.Z-1.02f));d=Join(d,Hoop(p,new(0,0,.02f),SZ,.51f,.034f),.02f);
        for(int j=0;j<4;j++){float b=j*MathF.PI/2+.4f;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);d=Join(d,Rod(p,o*.535f+SZ*.04f,o*.5f+SZ*1.0f,.022f,.022f),.02f);}return d;
    }
    static float SockMouth(Vector3 p)
    {
        // A cane hoop bound with cord and a bridle of three ropes to one iron eye below it.
        float d=Hoop(p,default,SZ,.6f,.065f)+.01f*MathF.Sin(MathF.Atan2(p.Y,p.X)*30);for(int j=0;j<6;j++){float a=j*MathF.Tau/6;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);d=Join(d,Hoop(p,o*.6f,SZ.Cross(o),.085f,.026f),.012f);}return d;
    }
    static float SockTail(Vector3 p)
    {
        // Torn streamers.
        float d=1e9f;for(int j=0;j<5;j++){float a=j*MathF.Tau/5;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var q=p-o*(.3f+.1f*MathF.Sin(p.Z*6+j));float w=.15f*(1-.5f*Math.Clamp(p.Z/(1+.2f*(j%2)),0,1));var t=SZ.Cross(o);d=MathF.Min(d,MathF.Max(MathF.Max(MathF.Abs(q.Dot(t))-w,MathF.Abs(q.Dot(o))-.03f),MathF.Max(-p.Z,p.Z-.8f-.25f*(j%2)-.1f*MathF.Sin(q.Dot(t)*40))));}return Join(d,Hoop(p,new(0,0,.02f),SZ,.32f,.04f),.02f);
    }
    float SwallowingSock(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,lift=1.8f,home=2.16f;
        var f=WakeRoom(c,2.8f);int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var from=HcCrown(c,self)+SZ*.6f;var way=((foot-HcFoot(c,self))with{Z=0}).Normalized();var far=x*(way.Dot(x)<0?-1:1);
        // It flies in mouth first on its own wind, turns its mouth down over the foe and drops.
        var hover=crown+SZ*.75f;Vector3 Mouth(float t)=>Track(t,(.1f,from,default,1),(.42f,from+way*.5f+SZ*.7f,from+SZ*.5f,1),(1.16f,hover+SZ*.25f,from.Lerp(hover,.55f)+SZ*1.5f,1),(1.42f,hover+SZ*(.35f),hover+SZ*.3f,1),(hit,foot+SZ*.42f,hover,2),(lift,foot+SZ*.42f,foot+SZ*.42f,1),(2.1f,hover+SZ*.1f-far*.35f,crown,1),(2.62f,hover+SZ*2.6f-far*1.6f,hover+SZ*1.0f-far*.6f,1.3f));
        // The mouth's way out. The rest of the sock lags behind it.
        Vector3 Out(float t){var fly=(way*.9f+SZ*.12f).Normalized();var v=fly.Lerp(-SZ,Ease(t,.98f,1.3f));if(t>lift)v=(-SZ).Lerp((far*.55f-SZ).Normalized(),Ease(t,lift,2.1f));return v.Normalized();}
        const int bands=4;const float part=.5f;
        float Gulp(float t,int j){float at=1.74f+.075f*j;return Near(MathF.Abs(t-at),.11f);}
        (Vector3 At,Vector3 Way) Bone(float t,int j){var p=Mouth(t);var z=-Out(t);for(int k=0;k<j;k++){z=-Out(t-.05f*(k+1));z=(z+(x*MathF.Sin(t*9-k*1.1f)+fh*MathF.Cos(t*7-k))*(.15f+.075f*k)*(1-.8f*Ease(t,1.5f,1.6f)*(1-Ease(t,lift,2.0f)))).Normalized();p+=z*part*(t>hit&&t<lift?.92f:1);}var last=-Out(t-.05f*(j+1));last=(last+(x*MathF.Sin(t*9-j*1.1f)+fh*MathF.Cos(t*7-j))*(.15f+.075f*j)*(1-.8f*Ease(t,1.5f,1.6f)*(1-Ease(t,lift,2.0f)))).Normalized();return(p,last);}
        RotSkin[] cloth=[Craggy(new("2f4a72"),new("b98a3a"),CragWind,.25f,1.8f,.05f),Craggy(new("a8893c"),new("5a3450"),CragWind,.25f,1.8f,.05f),Craggy(new("6a2f42"),new("7f9c8c"),CragWind,.25f,1.8f,.05f),Craggy(new("46684a"),new("c9b384"),CragWind,.25f,1.8f,.05f),Craggy(new("2f4a72"),new("a8893c"),CragWind,.25f,1.8f,.05f)];var cane=Craggy(CragHorn,CragBrass,CragWind,.3f,2f,.12f);
        float Grow(float t)=>.3f+.7f*Ease(t,.1f,.4f);
        Transform3D Hang(float t,int j,float z,float swell){var (p,w)=Bone(t,j);float g=Grow(t);float wide=(1.16f-.085f*j)*g*(1+swell);return new(Stand(x.Cross(w).Length()<.1f?fh:w.Cross(x).Cross(w),w)*Basis.FromScale(new Vector3(wide,wide,z*g)),p);}
        Flesh(f,null,"Sock's mouth",()=>Of("wyvern sock mouth",SockMouth,new(-.78f,-.78f,-.18f),new(.78f,.78f,.18f),.0265f,p=>new(MathF.Sin(MathF.Atan2(p.Y,p.X)*30)>.7f?.4f:0,new Vector2(p.X,p.Y).Length()>.68f?1:0,0)),cane,.1f,2.58f,t=>Hang(t,0,1.3f,0),.08f,.2f);
        for(int j=0;j<bands;j++){int jj=j;Flesh(f,null,"Sock band",()=>Of("wyvern sock band",SockRing,new(-.64f,-.64f,-.1f),new(.64f,.64f,1.12f),.0285f,p=>{float a=MathF.Atan2(p.Y,p.X);bool seam=MathF.Abs(MathF.Sin(2*(a-.4f)))<.09f;bool patch=a is >1.1f and <1.9f&&p.Z is >.3f and <.75f;float r=new Vector2(p.X,p.Y).Length();return new(seam?.7f:0,patch?1:.15f,r<.46f?.7f:.18f*(1+MathF.Sin(a*8)));}),cloth[j],.1f,2.58f,t=>Hang(t,jj,part*1.06f,.32f*Gulp(t,jj)+.1f*Ease(t,.9f,1.3f)*(1-Ease(t,1.6f,1.7f))),.08f,.2f,(q,t)=>q.SetShaderParameter("ember",.2f+1.0f*Gulp(t,jj)));}
        Flesh(f,null,"Sock's tail",()=>Of("wyvern sock tail",SockTail,new(-.62f,-.62f,-.1f),new(.62f,.62f,1.24f),.0285f,p=>new(0,MathF.Atan2(p.Y,p.X)>.4f?1:.1f,p.Z<.1f?.5f:0)),cloth[4],.1f,2.58f,t=>Hang(t,bands,part*1.9f,.2f*Gulp(t,bands)),.08f,.2f);
        // The air it brings down.
        for(int j=0;j<8;j++){int jj=j;float at=1.12f+.05f*j;InkStroke(f,"Falling air",t=>{float u=Math.Clamp((t-at)/.3f,0,1);float a=jj*.8f+u*4;return foot+(x*MathF.Cos(a)+fh*MathF.Sin(a))*(1.25f-.25f*u)+SZ*(crown.Z+1.6f)*(1-u*.95f);},t=>(Math.Clamp(t-.12f,at,at+.296f),Math.Clamp(t,at+.004f,at+.3f)),face,SZ,.08f,.16f,at,at+.42f,CragInk);}
        for(int j=0;j<10;j++){float a=j*.63f;var o=SX.Rotated(SZ,a);Fume(f,null,"Pressed air",LowBank,(CragDeep.Lightened(.25f),CragSnow,CragPale),.6f,hit,hit+.5f,t=>Put(foot+o*(.7f+1.5f*Ease(t,hit,hit+.4f))+SZ*.14f,new Basis(SZ,a+t*2),.5f+.5f*Ease(t,hit,hit+.3f)));}
        foreach(float w in new[]{2.6f,4.0f})Brief(f.Floor("Pressed grass",foot+SZ*.07f,w,CragWind,Surface.Wave,.85f),hit+.04f*(w-2.6f),.36f,.1f);TurfKick(f,foot,hit,9,1.3f);
        HcBurst(c,HcWorld(m),hit,4.8f,9);Pop(f.Light("Draft lands",chest+face*1.1f,3.8f,CragPale,Surface.Starburst,1),hit-.01f,.18f);Heave(c,m,hit,-.02f,far,.05f,.42f,.6f);Stagger(c,m,2.02f,far,.1f,.24f,.4f);HcLamp(f.Hub("Sock lamp",chest+fh*1.4f),c,CragWind,5,.7f,1.3f,2.3f);
        // It swallows part of his turn and blows it out of the other end to the wyvern.
        var nose=HcChest(c,self);for(int j=0;j<5;j++){int jj=j;float at=1.98f+.03f*j;var shot=f.Hub("Stolen turn",default);HcSpan(shot,at,home+.03f*j,.02f);Vector3 Go(float t){float u=Math.Clamp((t-at)/(home-1.98f),0,1);var a=Bone(at,bands).At;return a.Lerp(nose,u)+SZ*(1.2f*Crest(u))+x*(.2f*MathF.Sin(u*9+jj*2)*(1-u));}shot.Animate=(q,l)=>q.Node.Position=Go(at+l);HcSpan(Lit(On(f.Ovoid("Stolen drop",default,SZ,.24f,.4f,AquaEdge,Surface.Mint),shot),.8f),at,home+.03f*j,.02f);if(j%2==0)InkStroke(f,"Stolen road",Go,t=>(Math.Clamp(t-.09f,at,home+.03f*jj-.004f),Math.Clamp(t,at+.004f,home+.03f*jj)),face,SZ,.08f,.16f,at,home+.2f,(CragPale,AquaEdge,CragDeep));}
        Pop(f.Light("Turn taken",nose+face*.5f,2.6f,CragPale,Surface.Starburst,.9f),home,.18f);
        return 0;
    }

    // ── Hunting Cry · three peaks that answer ────────────────────────────────
    static float PeakRock(Vector3 p,float k)
    {
        // A sharp hill: three leaning ridges and cut faces. Height 2.4.
        float a=MathF.Atan2(p.Y,p.X)+k,r=new Vector2(p.X+.08f*p.Z*MathF.Sin(k),p.Y).Length();float h=p.Z/2.4f;float rib=1+.2f*MathF.Abs(MathF.Sin(a*1.5f))+.09f*MathF.Sin(a*5+p.Z*2.6f+k);float wide=1.12f*MathF.Pow(Math.Clamp(1-h,0,1),.92f)*rib+.02f;float d=(r-wide)*.62f;d+=.045f*MathF.Sin(p.Z*8+3*MathF.Sin(a*2+k))+.02f*MathF.Sin(p.X*17+k)*MathF.Sin(p.Y*15);return MathF.Max(d,MathF.Max(-p.Z-.15f,p.Z-2.42f));
    }
    static float SnowCap(Vector3 p,float k)=>MathF.Max(PeakRock(p,k)*.95f-.075f+.02f*MathF.Sin(p.X*7)*MathF.Sin(p.Y*8+p.Z*5),1.42f+.22f*MathF.Sin(MathF.Atan2(p.Y,p.X)*4+k*3)+.08f*MathF.Sin(MathF.Atan2(p.Y,p.X)*9)-p.Z)*.9f;
    static float SnowLump(Vector3 p)=>Join(Egg(p,default,new(.4f,.34f,.3f)),Join(Egg(p,new(.24f,.14f,.1f),new(.24f,.22f,.2f)),Egg(p,new(-.2f,-.16f,.08f),new(.26f,.22f,.22f)),.05f),.05f)+.03f*MathF.Sin(p.X*15+p.Z*4)*MathF.Sin(p.Y*13);
    float EchoPeaks(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float slip=1.2f,hit=1.6f;float[] ring=[.72f,.9f,1.08f];
        var f=WakeRoom(c,2.8f);int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var feet=c.Marks.Select(m=>HcFoot(c,m)with{Z=0}).ToArray();var mid=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;var mouth=HcChest(c,self)+SZ*.7f+(mid-HcFoot(c,self)).Normalized()*.7f;
        var stone=Craggy(CragSlate,CragMoss,CragWind,.3f,2.2f,.06f);var snow=Craggy(new("7f97ae"),new("bccddd"),CragPale,.2f,1.2f,.1f);
        Vector3[] seat=[mid-x*2.35f-fh*1.35f,mid-fh*2.3f+x*.1f,mid+x*2.1f-fh*1.5f];float[] size=[.86f,1.12f,.8f];
        for(int j=0;j<3;j++){int jj=j;float at=.14f+.09f*j;float k=j*2.3f+.4f;var lo=new Vector3(-1.66f,-1.66f,-.24f);var hi=new Vector3(1.66f,1.66f,2.62f);
            float Rise(float t)=>-2.7f*(1-Ease(t,at,at+.36f))-2.7f*Ease(t,2.34f,2.62f);float Shake(float t)=>.06f*MathF.Sin(t*70)*Near(MathF.Abs(t-ring[jj]-.06f),.12f)+.05f*MathF.Sin(t*60)*Near(MathF.Abs(t-slip),.14f);
            Flesh(f,null,"Peak",()=>Of("wyvern peak "+jj,p=>PeakRock(p,k),lo,hi,.0465f,p=>new(MathF.Abs(MathF.Sin(p.Z*8+3*MathF.Sin(MathF.Atan2(p.Y,p.X)*2+k)))<.07f?.5f:0,p.Z<.55f+.2f*MathF.Sin(p.X*6)?.8f:0,.3f*(1+MathF.Sin(p.Z*8)))),stone,at,2.64f,t=>Put(seat[jj]+SZ*Rise(t)*size[jj]+x*Shake(t),new Basis(SZ,jj),size[jj]),.02f,.12f);
            // The snow lets go of the top and comes down the near side.
            Flesh(f,null,"Snow cap",()=>Of("wyvern cap "+jj,p=>SnowCap(p,k),lo with{Z=.7f},hi with{Z=2.7f},.0415f,p=>new(p.Z<1.5f?.35f:0,.55f+.45f*MathF.Sin(p.X*5+1)*MathF.Sin(p.Y*6+p.Z*3),p.Z<1.44f?.5f:0)),snow,at,slip+.34f,t=>{float go=Ease(t,slip,slip+.36f);return new(new Basis(x,.55f*go)*new Basis(SZ,jj)*Basis.FromScale(new Vector3(1+.25f*go,1+.25f*go,1-.6f*go)*size[jj]),seat[jj]+SZ*(Rise(t)*size[jj]-.95f*go*size[jj])+fh*(1.15f*go)+x*Shake(t));},.02f,.12f,(q,t)=>q.SetShaderParameter("ember",.2f+.8f*Near(MathF.Abs(t-ring[jj]),.14f)));
            TurfKick(f,seat[j]+fh*.9f,at+.02f,6,1.2f);
        }
        // One cry. It goes from hill to hill and comes back bigger each time.
        Vector3 Face(int j)=>seat[j]+SZ*(1.75f*size[j])+fh*(.55f*size[j]);Vector3[] stop=[mouth,Face(0),Face(1),Face(2)];float[] when=[.5f,ring[0],ring[1],ring[2]];
        for(int j=0;j<3;j++){int jj=j;for(int w=-2;w<3;w++){int ww=w;InkStroke(f,"Echo",t=>{float u=Math.Clamp((t-when[jj])/(when[jj+1]-when[jj]),0,1);var a=stop[jj];var b=stop[jj+1];var side=(b-a).Cross(face).Normalized();return a.Lerp(b,u)+SZ*(.5f*Crest(u))+side*(ww*.13f*(1+.5f*jj)*(.4f+Crest(u)));},t=>(Math.Clamp(t-.09f,when[jj],when[jj+1]-.004f),Math.Clamp(t,when[jj]+.004f,when[jj+1])),face,SZ,.05f+.014f*jj,.14f,when[jj],when[jj+1]+.14f,CragInk);}
            Pop(f.Light("Hill answers",Face(j)+face*.5f,2.0f+.7f*j,CragPale,Surface.Starburst,.95f),ring[j]-.01f,.17f);Slivers(f,Face(j),fh+SZ*.3f,.9f,4+2*j,CragSnow,ring[j],.1f);}
        Pop(f.Light("Cry",mouth+face*.3f,1.9f,CragPale,Surface.Starburst,.9f),.48f,.17f);
        for(int k=0;k<c.Marks.Length;k++){
            int m=c.Marks[k],kk=k;var foot=feet[k];var chest=HcChest(c,m);int a0=k%3;
            for(int j=0;j<12;j++){int jj=j;var top=seat[(kk+jj)%3]+SZ*1.5f+fh*.6f;float at=slip+.04f+.012f*j;float land=hit+.012f*(j%7)-.03f;float o=(j%5-2)*.36f;var to=foot-fh*(.55f-.36f*(j%4))+x*o+SZ*(.18f+.12f*(j%3));
                Flesh(f,null,"Snow",()=>Of("wyvern snow",SnowLump,new(-.54f,-.46f,-.38f),new(.56f,.46f,.44f),.0325f,p=>new(p.Z<-.12f?.35f:0,1,p.Z<-.1f?.4f:0)),snow,at,2.62f-.02f*(j%4),t=>{float u=Math.Clamp((t-at)/(land-at),0,1);var p=top.Lerp(to,u*(.6f+.4f*u));p.Z=Mathf.Lerp(top.Z,to.Z,MathF.Pow(u,1.4f))+.28f*MathF.Abs(MathF.Sin(u*8+jj))*(1-u);float melt=Ease(t,2.2f,2.6f);return new(new Basis(x,-9*(u-1)+jj)*Basis.FromScale(Vector3.One*((.5f+.55f*u+.14f*(jj%3))*(1-.5f*melt))),p-SZ*(.3f*melt));},.03f,.14f);}
            for(int j=0;j<7;j++){int jj=j;var top=seat[(kk+jj)%3]+SZ*1.1f+fh*.8f;float at=slip+.06f+.02f*j;Fume(f,null,"Snow smoke",LowBank,(CragDeep.Lightened(.35f),CragSnow,CragPale),.75f,at,2.1f,t=>{float u=Ease(t,at,hit+.04f);return Put(top.Lerp(foot+x*((jj%3-1)*.6f)+fh*(.3f*(jj%2)),u)with{Z=Mathf.Lerp(top.Z,.35f,u)+.5f*Ease(t,hit,2.0f)*(jj%2)},new Basis(SZ,jj+t*3),.6f+.6f*u);});}
            HcBurst(c,HcWorld(m),hit,4.2f,8);Pop(f.Light("Snow lands",chest+face*.7f,3.1f,CragPale,Surface.Starburst,1),hit-.01f,.18f);Stagger(c,m,hit,fh,.26f,.34f,.6f);
        }
        HcLamp(f.Hub("Hill lamp",mid+SZ*1.4f+fh*.8f),c,CragWind,6,.6f,.6f,2.0f);
        return 0;
    }

    // ── Second Pass · the horn that comes back ───────────────────────────────
    static float ReturnHorn(Vector3 p)
    {
        // Two flat blades of horn from one elbow. The turn is about Z. The elbow is bound in hide.
        float Blade(Vector3 way,float bend){var w=way.Normalized();var side=SZ.Cross(w);float u=p.Dot(w),v=p.Dot(side)-bend*u*u*.16f;float wide=.2f-.06f*u+.05f*MathF.Sin(Math.Clamp(u,0,1.3f)*2.4f);float edge=MathF.Max(MathF.Abs(v)-wide,MathF.Abs(p.Z)-(.075f*(1-MathF.Pow(Math.Clamp(MathF.Abs(v)/.22f,0,1),2)*.8f)));return MathF.Max(MathF.Max(edge,u-1.3f+.5f*MathF.Abs(v-.04f*bend)),-u-.1f);}
        float d=Join(Blade(new(.86f,.5f,0),1),Blade(new(-.86f,.5f,0),-1),.05f);d=Join(d,Slab(p,new(0,.02f,0),new(.2f,.17f,.085f),.07f),.05f);for(int j=-2;j<3;j++)d=Join(d,Hoop(p*new Vector3(1,.55f,1.35f),new(j*.09f,.02f,0),SX,.115f,.026f),.012f);
        foreach(int k in new[]{-1,1})for(int j=0;j<4;j++){var at=new Vector3(.86f*k,.5f,0).Normalized()*(.42f+.2f*j);foreach(int z in new[]{-1,1})d=Bite(d,Rod(p,at+new Vector3(-.05f*k,-.08f,.07f*z),at+new Vector3(.05f*k,.09f,.07f*z),.026f,.012f),.01f);}return d;
    }
    float ComingBack(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float struck=.7f,hit=1.6f,caught=2.2f;
        var f=WakeRoom(c,2.8f);var s=WyvernStudy!;bool marked=!s.Clean;int m=s.Foe,self=c.Who.Id,pal=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var up=ScreenUp(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var home=HcFoot(c,self)with{Z=0};var way=((foot-home)with{Z=0}).Normalized();var far=x*(way.Dot(x)<0?-1:1);
        var horn=Craggy(CragHorn,CragCream,new("d6a8ff"),.4f,2f,.22f);(Color,Color,Color) ink=(new("dcbcff"),new("a86cf0"),new("3a1f5c"));
        // It stands in the turf beside the wyvern, waiting for someone else to begin.
        var stuck=home-x*1.85f+fh*.55f+SZ*.62f;var plant=new Basis(face,.35f)*Stand(x,-fh.Lerp(SZ,.3f).Normalized())*new Basis(SZ,MathF.PI*.75f);
        Vector3 Path(float t){if(t<.86f)return stuck+SZ*(.25f*Ease(t,struck+.02f,.86f));var a=stuck+SZ*.25f;var out0=foot+far*2.0f-fh*1.9f+SZ*2.1f;var turn=foot+far*2.3f+fh*.1f+SZ*1.7f;
            return Track(t,(.86f,a,default,1),(1.22f,out0,home.Lerp(foot,.35f)-fh*3.4f-far*1.2f+SZ*2.8f,.9f),(1.4f,turn,out0+far*.9f+fh*.9f+SZ*.2f,1),(hit,chest+SZ*.1f+face*.25f,turn+fh*.9f,1.6f),(caught,stuck+SZ*.3f,(chest+stuck)*.5f+fh*1.6f+SZ*1.6f,.9f),(2.34f,stuck,stuck+SZ*.25f,1),(2.8f,stuck,stuck,1));}
        float Spin(float t)=>t<.8f?0:31*(Math.Min(t,caught)-.8f);
        Basis Set(float t){float fly=Ease(t,.78f,.9f)*(1-Ease(t,caught-.02f,2.34f));var air=Stand(x,(face*.75f+SZ*.55f).Normalized())*new Basis(SZ,Spin(t));var q0=plant.Orthonormalized().GetRotationQuaternion().Normalized();var q1=air.Orthonormalized().GetRotationQuaternion().Normalized();return new Basis(q0.Slerp(q1,fly));}
        const float size=.86f;
        Flesh(f,null,"Returning horn",()=>Of("wyvern horn",ReturnHorn,new(-1.3f,-.34f,-.2f),new(1.3f,1.02f,.2f),.0225f,p=>{bool bound=MathF.Abs(p.X)<.27f&&p.Y<.24f;bool cut=false;foreach(int k in new[]{-1,1})for(int j=0;j<4;j++){var at=new Vector3(.86f*k,.5f,0).Normalized()*(.42f+.2f*j);cut|=new Vector2(p.X-at.X,p.Y-at.Y).Length()<.075f&&MathF.Abs(p.Z)<.066f;}return new(cut?1:0,bound?0:Ease(new Vector2(p.X,p.Y).Length(),.7f,1.2f),bound?.5f:0);}),horn,.04f,2.72f,t=>Put(Path(t),Set(t),size*(marked?1:.94f)),.06f,.18f,(q,t)=>q.SetShaderParameter("ember",marked?.3f+1.0f*Ease(t,struck,struck+.12f)*(1-Ease(t,2.0f,2.3f)):.2f));
        if(!marked)return 0;
        // A friend's blow lands on the brand.
        var from=HcChest(c,pal)+SZ*.3f;for(int k=-1;k<2;k++){int kk=k;InkStroke(f,"Friend's blow",t=>{float u=Math.Clamp((t-.44f)/(struck-.44f),0,1);return from.Lerp(chest+face*.3f,u)+SZ*(.7f*Crest(u))+up*(.12f*kk);},t=>(Math.Clamp(t-.09f,.44f,struck-.004f),Math.Clamp(t,.444f,struck)),face,SZ,.08f,.16f,.44f,struck+.14f,(CragPale,CragGold,new("5a3c10")));}
        Pop(f.Light("Friend's blow lands",chest+face*.5f,2.0f,new("fff0c8"),Surface.Starburst,.95f),struck-.01f,.16f);Stagger(c,m,struck,far,.1f,.18f,.3f);InkStroke(f,"The horn hears it",t=>{float u=Math.Clamp((t-struck)/.12f,0,1);return chest.Lerp(stuck,u)+SZ*(.5f*Crest(u));},t=>(Math.Clamp(t-.07f,struck,struck+.116f),Math.Clamp(t,struck+.004f,struck+.12f)),face,SZ,.07f,.14f,struck,struck+.26f,ink);Pop(f.Light("Horn wakes",stuck+face*.5f,1.9f,new("e8ccff"),Surface.Starburst,.9f),struck+.1f,.17f);TurfKick(f,stuck with{Z=.05f},.82f,5,.5f);
        foreach(int k in new[]{0,1}){foreach(var (a,b) in new[]{(.86f,hit),(hit+.004f,caught)}){int kk=k;InkStroke(f,"Horn's road",t=>Path(t)+(x*MathF.Cos(Spin(t)+kk*MathF.PI)+up*MathF.Sin(Spin(t)+kk*MathF.PI))*.16f,t=>(Math.Clamp(t-.13f,a,b-.004f),Math.Clamp(t-.015f,a+.002f,b)),face,SZ,.11f,.22f,a,b+.2f,ink);}}
        var blow=chest+face*.4f;HcBurst(c,HcWorld(m),hit,5.0f,10);Pop(f.Light("Second pass lands",blow+face*.3f,3.7f,new("f6e8ff"),Surface.Starburst,1),hit-.01f,.18f);Stagger(c,m,hit,-far,.26f,.36f,.7f);Slivers(f,blow,-far,1.4f,8,new("d6a8ff"),hit,.12f);for(int j=-1;j<2;j++)Scored(f,"Horn's cut",[blow+far*.62f+up*(.24f+.2f*j),blow+up*(.2f*j)+face*.1f,blow-far*.62f+up*(-.24f+.2f*j)],.07f,j==0?new("f6e8ff"):new("c79aff"),hit+.01f*(j+1),.05f,.24f);HcLamp(f.Hub("Horn lamp",chest+fh*1.1f),c,new("c79aff"),4,.7f,hit-.03f,2.0f);
        // It carries a little of him home.
        for(int j=0;j<4;j++){int jj=j;float lag=.03f*j;var drop=f.Hub("Carried life",default);HcSpan(drop,hit+.02f,caught+lag,.02f);drop.Animate=(q,l)=>{float t=hit+.02f+l-lag;q.Node.Position=Path(Math.Max(hit,t))+up*(.22f*MathF.Sin(t*20+jj*1.6f))+x*(.22f*MathF.Cos(t*20+jj*1.6f));};HcSpan(Lit(On(f.Ovoid("Carried drop",default,SZ,.17f,.28f,new("ff5a5a"),Surface.Mint),drop),.8f),hit+.02f,caught+lag,.02f);}
        TurfKick(f,stuck with{Z=.05f},2.32f,6,.6f);Pop(f.Light("Life comes home",HcChest(c,self)+face*.5f,2.4f,new("ffe0dc"),Surface.Starburst,.9f),caught+.03f,.18f);GreenRise(f,c,self,2.24f);
        return 0;
    }
}
