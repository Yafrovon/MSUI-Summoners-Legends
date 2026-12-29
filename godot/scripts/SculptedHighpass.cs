using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Cliff Giant's casts. A giant does not throw spells, it asks the mountain: flint, basalt, a ram, a whistle, snow, shale, a hillside, a summit, a bird of loose stones.
// Every rock is laid in beds, red sand and pale sand with dark seams, and dawn is the light inside it.
public partial class Valley
{
    public MarshalCase? HighpassStudy;
    static readonly Color PasRed=new("7a4632"),PasPale=new("b89a78"),PasSlate=new("454c56"),PasDawn=new("ffb27a"),PasSky=new("cfe8ff"),PasSnow=new("c4d2e2"),PasIce=new("6f9cc8"),PasTurf=new("4c6024"),PasEarth=new("5a4028"),PasWhite=new("fff4e4"),PasDark=new("241a18");
    static readonly (Color,Color,Color) PasInk=(PasWhite,PasDawn,PasDark);
    static RotSkin Rocky(Color body,Color second,Color glow,float ember=.3f,float grain=2.4f,float gloss=.04f)=>new(body,second,glow,glow.Darkened(.35f),ember,grain,gloss,0,.2f,.006f);
    static float PasCrag(Vector3 p)=>.05f*MathF.Abs(MathF.Sin(p.X*4.3f+1.7f*MathF.Sin(p.Z*3.1f)))+.04f*MathF.Abs(MathF.Sin(p.Y*5.1f+1.3f*MathF.Sin(p.Z*4+p.X*2)))+.02f*MathF.Sin(p.Z*17+2*MathF.Sin(p.X*5+p.Y*4));
    static float PasBed(Vector3 p,float k)=>Frac(p.Z*k+.08f*MathF.Sin(p.X*2.7f+1)+.07f*MathF.Sin(p.Y*3.3f+p.X)+20);
    static Color PasBeds(Vector3 p,float k=1.9f){float v=PasBed(p,k);return new(0,v>.62f&&v<.92f?.55f:0,v<.09f?.95f:v>.33f&&v<.4f?.5f:0);}

    // ── Sunder · the flint hand axe ──────────────────────────────────────────
    static readonly (float Y,float Z,float B,float H)[] PasScarsA=[(-.6f,.5f,.42f,.25f),(.52f,.3f,.48f,.3f),(-.62f,.04f,.36f,.2f),(.6f,-.24f,.3f,.21f),(-.45f,-.36f,.4f,.2f),(.3f,-.62f,.4f,.16f)],PasScarsB=[(.6f,.52f,.4f,.2f),(-.48f,.34f,.5f,.29f),(.62f,.02f,.34f,.27f),(-.6f,-.14f,.32f,.17f),(.35f,-.42f,.4f,.2f),(-.3f,-.62f,.4f,.17f)];
    static float PasFlintWide(float z){float u=Math.Clamp((z+1)/2,0,1);return .02f+.84f*MathF.Pow(u,.72f)*MathF.Sqrt(MathF.Max(0,1-MathF.Pow(u,3.4f)));}
    static float PasFlint(Vector3 p)
    {
        // A hand axe as long as a man, point down at Z = -1. Flakes are struck off it in scoops from both edges.
        float u=Math.Clamp((p.Z+1)/2,0,1);float w=PasFlintWide(p.Z);float thick=.05f+.3f*(.35f+.65f*u)*(1-MathF.Pow(MathF.Min(1,MathF.Abs(p.Y)/MathF.Max(.05f,w)),2));float d=MathF.Max(MathF.Max(MathF.Abs(p.X)-thick,MathF.Abs(p.Y)-w),MathF.Abs(p.Z)-1.0f)*.55f;
        foreach(var(y,z,b,h)in p.X>0?PasScarsA:PasScarsB){float ww=PasFlintWide(z);d=Bite(d,Egg(p,new(MathF.Sign(p.X+1e-4f)*(.33f+.1f*u),y*ww,z),new(.2f,b*ww+.05f,h)),.012f);}
        return d;
    }
    static float PasFlake(Vector3 p){float d=MathF.Max(Egg(p,new(0,0,.12f),new(.3f,.26f,.3f)),Egg(p,new(0,0,-.14f),new(.34f,.3f,.24f)));return d+.02f*MathF.Sin(p.X*16)*MathF.Sin(p.Y*13);}
    float FlintAxe(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};AfterBodies(f);var s=HighpassStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var flint=Rocky(new("5a3c2a"),new("86705a"),new("ffa050"),.3f,1.2f,.22f);float tall=MathF.Max(HcCrown(c,self).Z,1.8f);const float size=1.12f;
        // It is pulled out of the ground beside the giant, goes over once in the air and comes down on its point.
        var goal=chest+SZ*.25f+fh*.75f+far*.1f;var stab=(-far*.42f-SZ*.9f).Normalized();var over0=foot+far*.75f+fh*.9f;
        Vector3 Ready(float t)=>over0+SZ*(MathF.Max(tall*.72f,2.5f)+.95f);Vector3 Home(float t)=>Runner(c)+SZ*(tall+1.0f)+fh*.5f;
        Vector3 At(float t){if(t<.54f){float u=Ease(t,.05f,.5f);return (over0-far*.3f*(1-u))with{Z=Mathf.Lerp(-.9f,Ready(t).Z,u)};}if(t<hit){float u=MathF.Pow(Math.Clamp((t-.6f)/(hit-.6f),0,1),1.8f);return Ready(t).Lerp(goal-stab*(.72f*size),u);}if(t<.98f)return goal-stab*((.72f-.12f*Ease(t,hit,.86f))*size);return (goal-stab*(.6f*size)).Lerp(Home(t),Ease(t,.98f,1.3f))+SZ*(.5f*Crest((t-.98f)/.32f));}
        Basis Set(float t){float over=MathF.Tau*Ease(t,.12f,.52f);var down=(-SZ).Lerp(stab,Ease(t,.56f,.7f)*(1-Ease(t,.98f,1.2f))).Normalized();var up=-down;var b=Stand((face-up*face.Dot(up)).Normalized(),up);return new Basis(face,-(far.Dot(x)>0?1:-1)*over)*b*new Basis(SZ,.45f);}
        Flesh(f,null,"Flint axe",()=>Of("highpass flint",PasFlint,new(-.42f,-.96f,-1.08f),new(.42f,.96f,1.08f),.0305f,p=>{float w=PasFlintWide(p.Z);float near=9,lee=0;foreach(var(y,z,b,h)in p.X>0?PasScarsA:PasScarsB){float ww=PasFlintWide(z);var o=new Vector2((p.Y-y*ww)/(b*ww+.05f),(p.Z-z)/h);if(o.Length()<near){near=o.Length();lee=o.Y;}}return new(MathF.Abs(p.Y)>w*.92f&&p.Z<.7f||p.Z<-.9f?.95f:0,near<.95f?Math.Clamp(.45f-lee*.6f,0,.9f):.1f,near<.95f?Math.Clamp(lee*.8f,0,.75f):.2f);}),flint,.05f,1.62f,t=>Put(At(t),Set(t),size*(.55f+.45f*Ease(t,.05f,.3f))),.05f,.16f,(q,t)=>q.SetShaderParameter("ember",.18f+1.0f*Ease(t,.56f,hit)*(1-Ease(t,1.0f,1.4f))));
        TurfKick(f,over0 with{Z=0},.1f,9,.9f);
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Point comes down",t=>At(t)-stab*.5f+x*(.24f*k),t=>(Math.Clamp(t-.09f,.62f,hit-.004f),Math.Clamp(t-.01f,.624f,hit)),face,x,.1f,.2f,.62f,hit+.18f,PasInk);
        for(int j=0;j<5;j++){int jj=j;float a=.5f+j*1.27f;var out0=(x*MathF.Cos(a)*(j%2==0?1:.8f)+SZ*(.75f+.3f*MathF.Sin(a))+fh*(.35f*MathF.Sin(a*2))).Normalized();Flesh(f,null,"Struck flake",()=>Of("highpass flake",PasFlake,new(-.4f,-.36f,-.3f),new(.4f,.36f,.34f),.0225f,p=>new(p.Z>.06f&&new Vector2(p.X,p.Y).Length()>.17f?.8f:0,p.Z<-.02f?.6f:0,0)),flint,hit,1.4f,t=>{float u=t-hit;var p=goal+out0*(2.5f*u)-SZ*(3.6f*u*u);p.Z=MathF.Max(p.Z,.07f);return Put(p,new Basis((out0+face*.5f).Normalized(),(p.Z<.08f?3.4f:u*13)+jj),1.35f);},.01f,.18f,(q,t)=>q.SetShaderParameter("ember",1.0f-1.0f*Ease(t,hit,1.2f)));}
        HcBurst(c,HcWorld(m),hit,5f,11);Pop(f.Light("Flint lands",goal+face*.6f,3.8f,PasWhite,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,goal,far+SZ*.3f,1.6f,11,PasDawn,hit,.13f);Stagger(c,m,hit,far,.4f,.4f,.6f);TurfKick(f,foot+fh*.3f,hit+.02f,6,.8f);HcLamp(f.Hub("Flint lamp",chest+fh*1.1f),c,PasDawn,4,.7f,hit-.02f,1.4f);
        if(s.Improved){
            // Awake, the mountain pays the giant back: green light runs from the wound into its chest, wherever it has walked to.
            Vector3 Over(float t)=>Runner(c)+SZ*(tall*.58f)+fh*.5f;GreenRise(f,c,self,1.04f);
            for(int j=0;j<3;j++){int jj=j;float go=hit+.04f*j;InkStroke(f,"Life runs back",t=>{float u=Math.Clamp((t-go)/.2f,0,1);return goal.Lerp(Over(t),u)+SZ*(.8f*Crest(u))+x*((jj-1)*.35f*Crest(u));},t=>(Math.Clamp(t-.12f,go,go+.196f),Math.Clamp(t,go+.004f,go+.2f)),face,SZ,.09f,.2f,go,go+.36f,(new("e8fff4"),new("6ae0a0"),new("10402c")));}
        }
        return 0;
    }

    // ── Guard · the basalt steps ─────────────────────────────────────────────
    static float PasHex(Vector3 p){float ax=MathF.Abs(p.X),ay=MathF.Abs(p.Y);return MathF.Max(ax*.8660f+ay*.5f,ay)-.35f;}
    static float PasColumn(Vector3 p)
    {
        // One six sided column, its top at Z = 0, broken across into drums that sit a little askew.
        float n=MathF.Floor((p.Z+.02f)/.62f);var q=p-new Vector3(.025f*MathF.Sin(n*2.7f),.025f*MathF.Cos(n*4.1f),0);float gap=MathF.Abs(Frac((p.Z+.02f)/.62f+20)-.0f);gap=MathF.Min(gap,1-gap)*.62f;float d=MathF.Max(PasHex(q)+.012f*MathF.Sin(p.Z*9+n)+(p.Z>-.3f?0:.05f*MathF.Exp(-gap*22)),MathF.Max(p.Z+.05f*p.X-.02f,-p.Z-2.7f));return d*.8f;
    }
    float BasaltSteps(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=HighpassStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var across=SZ.Cross(foes).Normalized();if(across.Dot(x)<0)across=-across;
        var rock=Rocky(new("3c4048"),new("70767a"),PasDawn,.3f,2.4f,.05f);var line=c.Marks.Select(m=>HcFoot(c,m)with{Z=0}).OrderBy(q=>q.Dot(x)).ToArray();var row=(line[^1]-line[0]).Normalized();var clear=row.Cross(SZ).Normalized();if(clear.Dot(foes)<0)clear=-clear;across=row;foes=clear;var seat=mid+foes*2.75f+row*.25f;
        // Eleven columns come up one after another like a scale played on an organ, and lock on the blow.
        for(int j=-5;j<6;j++){int jj=j;float born=.08f+.062f*(j+5);float tall=.85f+1.15f*MathF.Exp(-j*j/9f)+.16f*(((j+5)*7)%3);var spot=seat+across*(.63f*j)+foes*((j&1)==0?0:.36f)-foes*(.012f*j*j);float Up(float t)=>tall*(Ease(t,born,born+.2f)+.14f*MathF.Sin((t-born-.16f)*17)*MathF.Exp(-7*MathF.Max(0,t-born-.16f))*(t>born+.16f?1:0))-.12f*Near(MathF.Abs(t-hit+.06f),.06f)+.1f*Ease(t,hit-.02f,hit+.05f)-3.0f*Ease(t,1.72f+.012f*(j+5),1.94f);
            Flesh(f,null,"Basalt column",()=>Of("highpass column",PasColumn,new(-.5f,-.5f,-2.8f),new(.5f,.5f,.14f),.0385f,p=>{float g=Frac((p.Z+.02f)/.62f+20);g=MathF.Min(g,1-g);float side=MathF.Atan2(p.Y,p.X)/MathF.Tau*6;return new(g<.045f&&p.Z<-.2f?1:0,p.Z>-.05f?.75f:MathF.Sin(p.Z*5+j*2)>.86f?.4f:0,MathF.Abs(Frac(side+.5f+12)-.5f)>.42f?.8f:((int)MathF.Floor(side+12)&1)==0?.3f:0);}),rock,born,2.0f,t=>Put(spot+SZ*(Up(t)-.02f),new Basis(SZ,.12f*MathF.Sin(jj*2.3f))*Stand(foes,SZ),1),.02f,.12f,(q,t)=>q.SetShaderParameter("ember",.1f+.8f*Near(MathF.Abs(t-born-.18f),.14f)+1.2f*Ease(t,hit-.03f,hit+.03f)*(1-Ease(t,1.3f,1.7f))));
            TurfKick(f,spot,born+.03f,3,.35f);
        }
        Pop(f.Light("Columns lock",seat+SZ*1.5f+face*.8f,4.6f,PasWhite,Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Lock ring",mid+SZ*.06f,8.5f,PasDawn,Surface.Wave,.95f),hit,.5f,.14f);GraveDust(f,seat,hit,1.6f,PasDawn);HcLamp(f.Hub("Basalt lamp",seat-foes*.9f+SZ*1.2f),c,PasDawn,6,.8f,.9f,1.7f);
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};Brief(f.Floor("Guard ring",foot+SZ*.06f,3f,LionGold,Surface.Wave,.9f),hit+.06f+.03f*j,.42f,.12f);}
        return 0;
    }

    // ── Boulder Fist · the bighorn ───────────────────────────────────────────
    static float PasRamBody(Vector3 p)
    {
        // A bighorn cut out of bedded sandstone, facing +X, hooves at Z = 0.
        float d=Join(Egg(p,new(-.05f,0,1.02f),new(.82f,.4f,.42f)),Egg(p,new(.5f,0,1.12f),new(.42f,.41f,.5f)),.12f);d=Join(d,Egg(p,new(-.56f,0,1.06f),new(.4f,.38f,.42f)),.1f);d=Join(d,Chain(p,.06f,(new(.62f,0,1.22f),.33f),(new(1.02f,0,1.46f),.22f)),.12f);d+=PasCrag(p)*.8f;
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.04f,(new(.55f,.2f*k,.85f),.17f),(new(.78f,.22f*k,.48f),.1f),(new(.64f,.22f*k,.12f),.075f),(new(.72f,.22f*k,.05f),.09f)),.06f);d=Join(d,Chain(p,.04f,(new(-.6f,.22f*k,.9f),.2f),(new(-.9f,.24f*k,.5f),.1f),(new(-.78f,.24f*k,.12f),.075f),(new(-.7f,.24f*k,.05f),.09f)),.06f);}
        return Join(d,Rod(p,new(-.92f,0,1.2f),new(-1.08f,0,1.08f),.09f,.05f),.05f);
    }
    static Vector3 PasHornAt(float a,int k)=>new(-.1f-(.36f-.018f*a)*MathF.Sin(a),k*(.16f+.075f*a),-.06f+(.38f-.018f*a)*MathF.Cos(a));
    static float PasRamHead(Vector3 p)
    {
        // The skull at the origin, nose towards +X, and two horns that go back, down and round again.
        float d=Chain(p,.06f,(new(-.05f,0,0),.22f),(new(.3f,0,-.12f),.17f),(new(.56f,0,-.24f),.11f));d=Join(d,Egg(p,new(.14f,0,.12f),new(.2f,.17f,.1f)),.05f);
        foreach(int k in new[]{-1,1}){for(int j=0;j<9;j++){float a=-.25f+j*.55f,b=a+.55f;d=Join(d,Rod(p,PasHornAt(a,k),PasHornAt(b,k),.165f-.0145f*j+.012f*(j&1),.165f-.0145f*(j+1)),.012f);}d=Join(d,Chain(p,.02f,(new(-.02f,.2f*k,-.02f),.06f),(new(-.12f,.42f*k,-.1f),.03f)),.03f);d=Bite(d,Egg(p,new(.2f,.17f*k,.0f),new(.06f,.05f,.045f)),.01f);}
        return d+PasCrag(p*1.4f)*.25f;
    }
    float Bighorn(Casting c)
    {
        c.Beats(.5f,.78f,1.38f,1.92f);
        const float hit=.98f;
        var f=WakeRoom(c,2.08f);AfterBodies(f);var s=HighpassStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var rock=Rocky(PasRed,PasPale,PasDawn,.3f);var horn=Rocky(new("74442f"),new("a8895c"),PasDawn,.3f,2.8f,.06f);const float size=1.12f;
        // The mountain's own ram stands up out of the turf on the open side, goes up on its hind legs and drops on him, horns first.
        var from=foot+far*2.05f-fh*1.15f;var run=((foot-from)with{Z=0}).Normalized();var land=foot-run*(1.32f*size);
        Vector3 Hooves(float t){float rise=-1.9f*(1-Ease(t,.06f,.32f))-2.6f*Ease(t,1.66f,1.94f);float u=t<.62f?0:MathF.Pow(Math.Clamp((t-.62f)/(hit-.62f),0,1),1.5f);return from.Lerp(land,u)-run*(.34f*Ease(t,hit+.06f,1.34f))+SZ*rise;}
        float Pitch(float t)=>-1.02f*Ease(t,.42f,.7f)*(1-MathF.Pow(Math.Clamp((t-.8f)/(hit-.8f),0,1),2))+.12f*Crest((t-hit)/.2f)-.16f*Crest((t-1.2f)/.24f);
        Transform3D Body(float t){var b=Stand(run,SZ)*new Basis(SY,Pitch(t));return Put(Hooves(t)-run*(.72f*size)+b*new Vector3(.72f*size,0,0),b,size);}
        float Nod(float t)=>.05f+.55f*Ease(t,.44f,.7f)+.35f*Near(MathF.Abs(t-hit),.12f)-.55f*Ease(t,hit+.06f,1.3f)+.3f*MathF.Sin(t*16)*Near(MathF.Abs(t-1.45f),.14f);
        Flesh(f,null,"Bighorn",()=>Of("highpass ram body",PasRamBody,new(-1.3f,-.6f,-.14f),new(1.26f,.6f,1.96f),.0395f,p=>PasBeds(p,2.6f)),rock,.06f,1.96f,Body,.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.15f));
        Flesh(f,null,"Bighorn head",()=>Of("highpass ram head",PasRamHead,new(-.62f,-.84f,-.6f),new(.76f,.84f,.62f),.0325f,p=>{bool hornSide=p.X<.12f&&(MathF.Abs(p.Y)>.16f||p.Z>.24f);float ring=MathF.Sin(MathF.Atan2(p.Z+.02f,-p.X-.1f)*13);bool eye=MathF.Abs(MathF.Abs(p.Y)-.17f)<.07f&&MathF.Abs(p.X-.2f)<.07f&&MathF.Abs(p.Z)<.055f;return new(eye?1:hornSide&&ring>.86f?.8f:0,hornSide?.95f:p.X>.42f?.8f:0,hornSide?(ring>.35f&&ring<.9f?.85f:ring<-.4f?.25f:0):0);}),horn,.06f,1.96f,t=>{var b=Body(t);return Put(b*new Vector3(1.12f,0,1.6f),Stand(run,SZ)*new Basis(SY,Pitch(t)+Nod(t)),size*1.08f);},.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.2f+1.2f*Ease(t,.6f,hit)*(1-Ease(t,1.1f,1.5f))));
        TurfKick(f,from,.1f,10,1.0f);TurfKick(f,from-run*.6f,.56f,5,.6f);TurfKick(f,land+run*.4f,hit,8,.8f);
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Ram runs in",t=>Body(t)*new Vector3(1.0f,.42f*k,1.9f),t=>(Math.Clamp(t-.12f,.78f,hit-.004f),Math.Clamp(t,.784f,hit)),face,x,.1f,.22f,.78f,hit+.2f,PasInk);
        var knock=chest-run*.35f+SZ*.05f;HcBurst(c,HcWorld(m),hit,5.4f,12);Pop(f.Light("Horns land",knock+face*.6f,4.2f,PasWhite,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,knock,run+SZ*.4f,1.7f,12,PasPale,hit,.15f);Stagger(c,m,hit,(run*.6f-far*.3f+fh*.5f).Normalized(),.45f,.55f,.95f);GraveDust(f,foot,hit,1.0f,PasDawn);HcLamp(f.Hub("Ram lamp",chest+fh*1.2f),c,PasDawn,4,.7f,hit-.02f,1.7f);
        return 0;
    }

    // ── Mountain Call · the marmot's whistle ─────────────────────────────────
    static float PasFur(Vector3 p)=>.022f*MathF.Sin(p.Z*26+3*MathF.Sin(MathF.Atan2(p.Y,p.X)*6))*MathF.Sin(MathF.Atan2(p.Y,p.X)*15)+.014f*MathF.Sin(p.X*21+p.Z*13);
    static float PasMarmot(Vector3 p)
    {
        // A marmot on its haunches, facing +X, paws held on its chest. Its head is another piece.
        float d=Join(Egg(p,new(-.04f,0,.62f),new(.5f,.54f,.6f)),Egg(p,new(.02f,0,1.1f),new(.36f,.4f,.44f)),.14f);foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.14f,.4f*k,.36f),new(.34f,.22f,.32f)),.05f);d=Join(d,Chain(p,.03f,(new(.3f,.32f*k,.1f),.12f),(new(.62f,.36f*k,.07f),.08f)),.04f);}
        d+=PasFur(p);d=Join(d,Chain(p,.06f,(new(-.42f,0,.24f),.17f),(new(-.86f,.12f,.16f),.17f),(new(-1.16f,.34f,.24f),.1f))+PasFur(p),.06f);
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.04f,(new(.1f,.38f*k,1.16f),.13f),(new(.36f,.4f*k,.92f),.1f),(new(.5f,.16f*k,.98f),.085f)),.04f);for(int j=0;j<3;j++)d=Join(d,Rod(p,new(.52f,(.1f+.06f*j)*k,1.0f),new(.6f,(.08f+.05f*j)*k,.9f),.03f,.012f),.015f);}return d;
    }
    static float PasMarmotHead(Vector3 p)
    {
        float d=Join(Egg(p,new(0,0,.1f),new(.34f,.33f,.29f))+PasFur(p)*.6f,Egg(p,new(.3f,0,.0f),new(.2f,.19f,.15f)),.08f);foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.18f,.19f*k,-.03f),new(.18f,.15f,.15f)),.05f);d=Join(d,Egg(p,new(-.1f,.27f*k,.32f),new(.06f,.09f,.1f)),.03f);d=Bite(d,Egg(p,new(.25f,.23f*k,.16f),new(.07f,.05f,.06f)),.01f);d=Join(d,Egg(p,new(.225f,.2f*k,.16f),new(.055f,.045f,.05f)),.008f);}
        d=Bite(d,Egg(p,new(.44f,0,-.13f),new(.13f,.09f,.1f)),.02f);return Join(d,Slab(p,new(.43f,0,-.07f),new(.025f,.05f,.06f),.01f),.008f);
    }
    float MarmotCall(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=HighpassStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*2.9f;var look=(fh*.9f-foes*.25f).Normalized();
        var fur=Rocky(new("5e4a38"),new("a88a64"),PasDawn,.3f,3.0f,.02f);var stone=Rocky(PasRed,PasPale,PasDawn,.25f);
        // An old marmot comes up on a rock, looks both ways and whistles. Three young ones hear it and pass it on.
        void Sentry(Vector3 at,Vector3 way,float size,float born,float call,float leave,string name){
            float Up(float t)=>-2.5f*size*(1-Ease(t,born,born+.18f))+.24f*size*Crest((t-born-.12f)/.2f)-2.6f*size*Ease(t,leave,leave+.16f);float Fill(float t)=>Ease(t,call-.24f,call-.05f)*(1-Ease(t,call,call+.22f));float Yaw(float t)=>size>1?.75f*Ease(t,.36f,.46f)-1.5f*Ease(t,.58f,.7f)+.75f*Ease(t,.8f,.9f):0;float Back(float t)=>-.55f*Ease(t,call-.14f,call+.02f)*(1-Ease(t,call+.34f,call+.5f))+.18f*Fill(t);
            var set=Stand(way,SZ);Transform3D Body(float t)=>new(set*Basis.FromScale(new Vector3(1+.1f*Fill(t),1+.12f*Fill(t),1-.07f*Fill(t)+.08f*Ease(t,call,call+.08f)*(1-Ease(t,call+.3f,call+.5f)))*size),at+SZ*Up(t));
            Flesh(f,null,name,()=>Of("highpass marmot",PasMarmot,new(-1.38f,-.76f,-.14f),new(.82f,.76f,1.66f),.0385f,p=>{bool belly=p.X>.16f&&MathF.Abs(p.Y)<.32f&&p.Z<1.2f;return new(0,belly?.9f:MathF.Sin(p.Z*26+p.Y*9)>.8f?.4f:0,p.X<-.7f||p.X>.45f&&p.Z<.2f?.85f:!belly&&MathF.Sin(p.Z*11+3*MathF.Sin(p.Y*5))>.5f?.25f:0);}),fur,born,leave+.18f,Body,.03f,.1f);
            Flesh(f,null,name+" head",()=>Of("highpass marmot head",PasMarmotHead,new(-.42f,-.46f,-.3f),new(.6f,.46f,.5f),.0245f,p=>{bool eye=MathF.Abs(p.X-.25f)<.07f&&MathF.Abs(MathF.Abs(p.Y)-.21f)<.06f&&MathF.Abs(p.Z-.16f)<.06f;bool tooth=p.X>.4f&&MathF.Abs(p.Y)<.055f&&p.Z<-.02f&&p.Z>-.14f;bool glint=eye&&p.Z>.175f&&p.X>.25f;return new(glint?1:0,tooth||p.X>.26f&&p.Z<.06f&&!eye?.9f:0,tooth||glint?0:eye?1:p.X>.42f&&p.Z>.0f?.9f:p.Z>.2f?.55f:0);}),fur,born,leave+.18f,t=>Put(Body(t)*new Vector3(.06f,0,1.52f),new Basis(SZ,Yaw(t))*set*new Basis(SY,Back(t)),size*1.12f),.03f,.1f,(q,t)=>q.SetShaderParameter("ember",.35f+.8f*Near(MathF.Abs(t-call),.2f)));
        }
        Flesh(f,null,"Lookout rock",()=>Of("highpass lookout",p=>MathF.Max(MathF.Max(Egg(p,new(0,0,.05f),new(1.04f,.96f,.72f)),MathF.Max(p.Dot(new Vector3(.8f,.5f,.2f).Normalized())-.8f,p.Dot(new Vector3(.4f,-.85f,.25f).Normalized())-.72f))+PasCrag(p)*2.2f,p.Z-.55f+.08f*p.X),new(-1.2f,-1.1f,-.6f),new(1.2f,1.1f,.72f),.0425f,p=>p.Z>.4f?new(0,0,.2f):PasBeds(p,2.8f)),stone,.03f,1.98f,t=>Put(seat+SZ*(-1.1f*(1-Ease(t,.03f,.2f))-1.3f*Ease(t,1.8f,1.96f)),Stand(look,SZ),1.05f),.03f,.1f);
        Sentry(seat+SZ*.46f,look,1.2f,.1f,hit,1.72f,"Old marmot");TurfKick(f,seat,.08f,9,1.0f);
        var mouth=seat+SZ*(.46f+1.2f*1.62f)+look*.62f;Pop(f.Light("Whistle",mouth+face*.4f,4f,PasWhite,Surface.Starburst,1),hit-.01f,.2f);HcLamp(f.Hub("Whistle lamp",mouth+fh*.7f),c,PasSky,5,.7f,hit-.05f,1.7f);Brief(f.Floor("Whistle ring",seat+SZ*.06f,8.5f,PasSky,Surface.Wave,.95f),hit,.5f,.12f);
        for(int j=0;j<c.Marks.Length;j++){
            int jj=j,m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};float land=hit+.14f+.025f*j;var pup=foot+foes*.35f+fh*.95f-x*.55f;
            InkStroke(f,"Whistle goes over",t=>{float u=Math.Clamp((t-hit)/(land-hit),0,1);return mouth.Lerp(pup+SZ*.8f,u)+SZ*(1.2f*Crest(u)+.09f*MathF.Sin(u*26));},t=>(Math.Clamp(t-.12f,hit,land-.004f),Math.Clamp(t,hit+.004f,land)),face,SZ,.055f,.24f,hit,land+.22f,(PasWhite,PasSky,new("26405c")));
            Sentry(pup,(fh*.85f+x*(.4f*(jj-1))).Normalized(),.52f,land-.02f,land+.2f,1.8f,"Young marmot");TurfKick(f,pup,land,4,.35f);Pop(f.Light("Pup answers",pup+SZ*.95f+face*.4f,1.9f,PasWhite,Surface.Starburst,.95f),land+.19f,.17f);Brief(f.Floor("Answer ring",foot+SZ*.06f,3.2f,PasSky,Surface.Wave,.9f),land+.2f,.4f,.12f);
        }
        return 0;
    }

    // ── Avalanche · the cornice ──────────────────────────────────────────────
    static float PasWall(Vector3 p){float d=Slab(p,new(-.35f,0,.55f),new(.62f+.14f*MathF.Sin(p.Y*2.1f),2.15f,1.35f+.16f*MathF.Sin(p.Y*1.7f+1)),.18f)+.16f*MathF.Abs(MathF.Sin(MathF.Floor(p.Z*3)*2.1f))*Math.Clamp((MathF.Abs(p.Y)-1.4f)/.6f,0,1)+PasCrag(p)*1.5f+.09f*MathF.Abs(MathF.Sin(p.Y*2.6f+.5f*MathF.Sin(p.Z*3)));return Join(d,Egg(p,new(-.5f,.2f,1.9f),new(.5f,2.0f,.22f)),.1f)*.9f;}
    static float PasCornice(Vector3 p)
    {
        // Snow the wind has curled over an edge. It runs along Y and its lip hangs over at +X.
        var q=new Vector3(p.X+.08f*MathF.Sin(p.Y*2.3f)+.05f*MathF.Sin(p.Y*5+1),0,p.Z+.06f*MathF.Sin(p.Y*1.9f+2));float d=Chain(q,.1f,(new(-.75f,0,-.02f),.34f),(new(-.1f,0,.2f),.4f),(new(.55f,0,.22f),.3f),(new(.92f,0,-.02f),.19f),(new(.96f,0,-.34f),.09f),(new(.8f,0,-.5f),.03f));return MathF.Max(d+.018f*MathF.Sin(p.X*13+2*MathF.Sin(p.Y*4)),MathF.Abs(p.Y)-2.05f-.1f*MathF.Sin(p.X*5))*.85f;
    }
    static float PasBlock(Vector3 p){float d=Slab(p,default,new(.44f,.36f,.32f),.06f);d=MathF.Max(d,p.Dot(new Vector3(.7f,.5f,.5f).Normalized())-.42f);d=MathF.Max(d,p.Dot(new Vector3(-.6f,.4f,.7f).Normalized())-.4f);return d+.03f*MathF.Sin(p.X*9+p.Z*4)*MathF.Sin(p.Y*8);}
    float CorniceFall(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,late=2.02f;
        var f=WakeRoom(c,2.8f);int self=c.Who.Id,main=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,self)with{Z=0};var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var down=((home-mid).Normalized()*.35f+fh*.8f).Normalized();var along=SZ.Cross(down).Normalized();
        var rock=Rocky(PasRed,PasPale,PasDawn,.15f);var snow=Rocky(PasSnow,PasIce,PasSky,.25f,2.0f,.03f);var set=Stand(down,SZ);var seat=mid-down*2.7f;
        float Up(float t)=>-3.6f*(1-Ease(t,.05f,.42f))-3.4f*Ease(t,2.3f,2.6f);const float edge=2.0f;
        Flesh(f,null,"Rock wall",()=>Of("highpass wall",PasWall,new(-1.3f,-2.5f,-1.0f),new(.66f,2.5f,2.34f),.0565f,p=>p.Z>1.86f?new(0,0,.1f):PasBeds(p,1.5f)),rock,.05f,2.64f,t=>Put(seat+SZ*Up(t),set,1),.05f,.14f);TurfKick(f,seat+down*.5f,.14f,12,1.8f);
        // It creaks, a crack runs along it, and the whole lip lets go.
        float drop=1.24f;Vector3 Lip(float t){float u=Math.Clamp((t-drop)/(hit-drop),0,1);return (seat+SZ*(edge+Up(t))).Lerp(mid-down*.35f+SZ*.7f,u*(.35f+.65f*u))+SZ*(.45f*Crest(u))-SZ*(.06f*Ease(t,.86f,1.0f))+along*(.02f*MathF.Sin(t*70)*Near(MathF.Abs(t-1.05f),.2f));}
        Flesh(f,null,"Cornice",()=>Of("highpass cornice",PasCornice,new(-1.24f,-2.3f,-.66f),new(1.24f,2.3f,.76f),.0515f,p=>new(0,p.Z<-.02f+.05f*MathF.Sin(p.Y*5)?1:MathF.Sin(p.X*13+2*MathF.Sin(p.Y*4))>.75f?.5f:0,p.Z<-.2f?.4f:0)),snow,.05f,hit+.05f,t=>{float u=Math.Clamp((t-drop)/(hit-drop),0,1);return Put(Lip(t),set*new Basis(SY,1.5f*u*u+.08f*Ease(t,.86f,1.0f)),1);},.05f,.05f);
        InkStroke(f,"Crack runs",t=>seat+SZ*(edge+.42f)-down*.35f+along*(2.1f-4.2f*Math.Clamp((t-.84f)/.3f,0,1))+down*(.12f*MathF.Sin(t*60))+face*.25f,t=>(.84f,Math.Clamp(t,.844f,1.14f)),face,SZ,.1f,.4f,.84f,1.4f,(new("9cc8f0"),new("2c5a90"),new("0c1c34")));
        for(int j=0;j<9;j++){int jj=j;float a=(j-4)*.52f;var off=along*a+down*(.3f*MathF.Sin(j*2.1f));Flesh(f,null,"Snow block",()=>Of("highpass block",PasBlock,new(-.58f,-.52f,-.46f),new(.58f,.52f,.46f),.0315f,p=>new(0,p.Z<-.08f?.9f:0,MathF.Sin(p.X*9+p.Y*7)>.7f?.3f:0)),snow,hit-.02f,2.5f,t=>{float u=t-hit;float go=1-MathF.Exp(-4.2f*MathF.Max(0,u));var p=mid-down*.3f+off*(1+.35f*go)+down*((1.3f+.5f*MathF.Sin(jj*1.7f))*go);p.Z=.22f+.75f*MathF.Abs(MathF.Cos(u*7+jj))*MathF.Exp(-3.4f*MathF.Max(0,u))-.9f*Ease(t,2.26f,2.48f);return Put(p,new Basis((along+down*.3f*MathF.Sin(jj)).Normalized(),5f*go+jj),.72f+.22f*MathF.Sin(jj*2.9f));},.02f,.12f);}
        for(int k=0;k<6;k++){int kk=k;Fume(f,null,"Snow smoke",LowBank,(new("a8bcd4"),new("f4f9ff"),PasSky),.8f,hit-.06f+.02f*k,hit+.72f,t=>{float u=Ease(t,hit-.06f,hit+.6f);return Put(mid-down*(.9f-1.9f*u)+along*((kk-2.5f)*.75f*(1+.3f*u))+SZ*(.15f+.5f*u),new Basis(SZ,kk+t),.7f+.75f*u);});}
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);HcBurst(c,HcWorld(m),hit+.01f*j,5f,10);Pop(f.Light("Snow lands",chest+face*.6f,3.6f,new("f4faff"),Surface.Starburst,1),hit-.01f+.01f*j,.2f);Heave(c,m,hit+.01f*j,.1f,down,.55f,.2f,.8f);
            Flesh(f,null,"Drift",()=>Of("highpass drift",p=>MathF.Max(Egg(p,default,new(.98f,.86f,.5f))+.07f*MathF.Sin(p.X*5+1)*MathF.Sin(p.Y*6)+.02f*MathF.Sin(p.X*17+p.Y*11),-p.Z-.1f),new(-1.2f,-1.1f,-.2f),new(1.2f,1.1f,.66f),.0385f,p=>new(0,p.Z<.1f?.8f:0,MathF.Sin(p.X*12+p.Y*9)>.6f?.25f:0)),snow,hit,2.6f,t=>Put(foot+fh*.1f-SZ*(.35f*(1-Ease(t,hit,hit+.1f))+.7f*Ease(t,2.34f,2.58f)),new Basis(SZ,m),.86f),.03f,.12f);}
        Brief(f.Floor("Snow ring",mid+SZ*.06f,8.5f,PasSky,Surface.Wave,1),hit,.5f,.14f);HcLamp(f.Hub("Snow lamp",mid+fh*1.2f+SZ*1.6f),c,PasSky,6,.7f,hit-.03f,2.3f);
        // The giant is hurt, so the ice that was under the snow comes down as well, on the chosen foe.
        var end=HcCrown(c,main)-SZ*.1f;var start=seat+SZ*(edge+.35f)+along*(foot0(c,main)-seat).Dot(along)*.8f;Vector3 foot0(Casting q,int k)=>HcFoot(q,k)with{Z=0};
        Vector3 Ice(float t){if(t<1.7f)return start-down*.45f;float u=Math.Clamp((t-1.7f)/(late-1.7f),0,1);if(t<late)return (start-down*.45f).Lerp(end,u*(.5f+.5f*u))+SZ*(.75f*Crest(u));float w=t-late;var p=end+down*(2.6f*MathF.Min(w,.42f))+x*(1.5f*MathF.Min(w,.42f))+SZ*(.9f*w-11f*w*w);p.Z=MathF.Max(p.Z,.42f-.9f*Ease(t,2.4f,2.6f));return p;}
        Flesh(f,null,"Blue ice",()=>Of("highpass ice",p=>{float d=Egg(p,default,new(.56f,.52f,.5f));foreach(var n in new[]{new Vector3(.7f,.4f,.6f),new(-.6f,.6f,.5f),new(.1f,-.8f,.6f),new(-.7f,-.5f,-.4f),new(.6f,-.3f,-.7f),new(0,.7f,-.7f),new(.95f,.1f,-.1f)})d=MathF.Max(d,p.Dot(n.Normalized())-.42f);return d;},new(-.64f,-.6f,-.58f),new(.64f,.6f,.58f),.0305f,p=>new(MathF.Abs(MathF.Sin(p.X*5+3*MathF.Sin(p.Y*3+p.Z*4)))<.1f?.8f:0,p.Z>.2f?.8f:0,0)),Rocky(new("2f6496"),new("b8dcf4"),new("e8f8ff"),.5f,1.1f,.2f),1.5f,2.62f,t=>Put(Ice(t),new Basis(along,9*MathF.Max(0,t-1.62f)*(t<2.3f?1:0)+(t<2.3f?0:6.1f)),1.05f*Ease(t,1.5f,1.66f)+.01f),.04f,.12f,(q,t)=>q.SetShaderParameter("ember",.3f+.8f*Near(MathF.Abs(t-late),.2f)));
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Ice comes down",t=>Ice(t)+x*(.3f*k),t=>(Math.Clamp(t-.1f,1.74f,late-.004f),Math.Clamp(t-.01f,1.744f,late)),face,x,.11f,.2f,1.74f,late+.18f,(PasWhite,PasSky,new("1c3a5c")));
        HcBurst(c,HcWorld(main,1.2f),late,4.4f,9);Pop(f.Light("Ice lands",end+face*.6f,3.8f,new("f4faff"),Surface.Starburst,1),late-.01f,.2f);Slivers(f,end,down+SZ*.5f,1.5f,10,PasSky,late,.15f);Heave(c,main,late,-.02f,down,.3f,.34f,.5f);
        return 0;
    }

    // ── Shale Shower · the block that comes apart ────────────────────────────
    static float PasLeaf(Vector3 p,int kind)
    {
        // One sheet of shale standing in Y and Z, broken to a rough blade below, with a coiled shell in it.
        float w=.5f+.05f*MathF.Sin(p.Z*5+kind*2)+.025f*MathF.Sin(p.Z*17+kind);float low=-.95f+.62f*MathF.Abs(p.Y+.1f*(kind-1));float top=.86f-.16f*MathF.Abs(MathF.Sin(p.Y*3+kind*1.9f));float d=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,p.Z-top),MathF.Max(low-p.Z,MathF.Abs(p.X+.02f*MathF.Sin(p.Y*5+p.Z*3))-.06f))*.75f;
        var q=new Vector2(p.Y,p.Z-.22f);float r=q.Length(),a=MathF.Atan2(q.Y,q.X);float arm=Frac(MathF.Log(MathF.Max(r,.02f)/.05f)/.72f-a/MathF.Tau+8);if(kind==0&&r<.32f)d=Join(d,Egg(p,new(.05f,0,.22f),new(.07f,.31f,.31f))+.028f*MathF.Exp(-MathF.Min(arm,1-arm)*9)+.008f*MathF.Sin(a*22),.012f);return d;
    }
    float ShaleFall(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,split=.68f,strip=1.3f;
        var f=WakeRoom(c,2.8f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,c.Who.Id)with{Z=0};var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};
        var shale=Rocky(PasSlate,new("8a7a68"),PasSky,.3f,3.0f,.05f);float crown=c.Marks.Max(m=>HcCrown(c,m).Z);var hang=mid+SZ*(crown+1.75f)+fh*.2f;const int n=12;
        // A block of shale hangs over them on edge. It is knocked once, opens like a hand of cards and lets go leaf by leaf.
        for(int j=0;j<n;j++){
            int jj=j,kind=j%3,m=c.Marks[j%c.Marks.Length];bool first=j<c.Marks.Length;var foot=HcFoot(c,m)with{Z=0};float slot=first?(j==0?-.5f:.5f)*(n-1):0;if(!first)slot=j-(n-1)/2f;float fan=slot/((n-1)/2f);float a=j*2.4f;int turn=(j-c.Marks.Length)/c.Marks.Length;
            float ring=(turn-2)*.62f;var goal=first?HcChest(c,m)+fh*.71f+SZ*.24f:foot+(x*(1.05f*MathF.Sin(ring))-fh*(.95f*MathF.Cos(ring)-.25f))+SZ*(.62f+.12f*(turn%2));float go=first?strip-.16f:hit-.26f+.035f*turn,land=first?strip:hit+.03f*turn;
            Vector3 At(float t){float open=Ease(t,split,split+.34f);var p=hang+x*(slot*Mathf.Lerp(.13f,.44f,open))-SZ*(.55f*fan*fan*open)+SZ*(-1.2f*(1-Ease(t,.08f,.4f))+.05f*MathF.Sin(t*5+jj));if(t<go)return p;float u=Math.Clamp((t-go)/(land-go),0,1);return p.Lerp(goal,u*u)-SZ*((first?.0f:.9f)*Ease(t,2.26f,2.5f));}
            Basis Set(float t){float open=Ease(t,split,split+.34f);float edge=1.25f*(1-open*.75f);var b=Stand(face,ScreenUp(face))*new Basis(SZ,edge)*new Basis(SX,-.42f*fan*open);if(t<go-.1f)return b;var stand=first?Stand(face,ScreenUp(face))*new Basis(SX,MathF.PI*.5f):Stand((fh-x*(.45f*MathF.Sin(ring))).Normalized(),(SZ+x*(.3f*MathF.Sin(ring))).Normalized());return new Basis(b.GetRotationQuaternion().Normalized().Slerp(stand.GetRotationQuaternion().Normalized(),Ease(t,go-.1f,land-.03f)));}
            float end=first?1.76f:2.54f;Flesh(f,null,"Shale leaf",()=>Of("highpass shale "+kind,p=>PasLeaf(p,kind),new(-.2f,-.66f,-1.08f),new(.24f,.66f,1.0f),.0265f,p=>{float r=new Vector2(p.Y,p.Z-.22f).Length(),q=MathF.Atan2(p.Z-.22f,p.Y);float arm=Frac(MathF.Log(MathF.Max(r,.02f)/.05f)/.72f-q/MathF.Tau+8);bool shell=kind==0&&r<.29f&&p.X>.02f;float crack=MathF.Abs(p.Y+.1f*MathF.Sin(p.Z*6+kind*2)-.1f*(kind-1));return new(!shell&&crack<.02f?.9f:0,shell?(MathF.Min(arm,1-arm)<.16f?0:.55f):MathF.Abs(p.X)<.03f?.6f:0,shell&&MathF.Sin(q*22)>.6f?.5f:!shell&&MathF.Sin(p.Z*9+4*MathF.Sin(p.Y*3))>.7f?.5f:0);}),shale,.08f,end,t=>Put(At(t),Set(t)*Basis.FromScale(new Vector3(1,.86f,1.12f)),.95f*(.3f+.7f*Ease(t,.08f,.36f))),.05f,.12f,(q,t)=>q.SetShaderParameter("ember",.15f+.9f*Near(MathF.Abs(t-split-.1f),.25f)+.9f*Near(MathF.Abs(t-land),.22f)));
            InkStroke(f,"Leaf falls",t=>At(t)+SZ*.7f,t=>(Math.Clamp(t-.09f,go+.04f,land-.004f),Math.Clamp(t,go+.044f,land)),face,x,.09f,.18f,go+.04f,land+.16f,(PasWhite,PasSky,new("1c2430")));if(!first)TurfKick(f,goal with{Z=0},land,2,.3f);
        }
        Pop(f.Light("Block is split",hang+face*.7f,3.8f,PasWhite,Surface.Starburst,1),split-.01f,.2f);Slivers(f,hang,SZ,1.3f,9,PasSky,split,.12f);HcLamp(f.Hub("Shale lamp",hang+fh*1.0f-SZ*.8f),c,PasSky,5,.7f,.6f,2.0f);
        for(int j=0;j<c.Marks.Length;j++){
            int m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crest=chest+face*.42f;Pop(f.Light("Haste is cut off",crest+face*.5f,2.8f,PasWhite,Surface.Starburst,.95f),strip-.01f,.18f);Slivers(f,crest,x,1.0f,7,new("fff0b0"),strip,.12f);
            float t0=hit+.02f*j;HcBurst(c,HcWorld(m),t0,5f,10);Pop(f.Light("Shale lands",chest+face*.6f,3.6f,PasWhite,Surface.Starburst,1),t0-.01f,.18f);Slivers(f,chest,x*(j==0?-1:1)+SZ*.4f,1.5f,10,new("9aa8b8"),t0,.15f);Stagger(c,m,t0,((foot-home)with{Z=0}).Normalized(),.32f,.42f,.7f);GraveDust(f,foot,t0,.9f,PasSky);
        }
        Brief(f.Floor("Shale ring",mid+SZ*.06f,8f,PasSky,Surface.Wave,.95f),hit,.5f,.14f);
        return 0;
    }

    // ── Landslip · the hillside with its tree on it ──────────────────────────
    static float PasSlump(Vector3 p)
    {
        // A slice of hill. Turf on top, beds in its cut sides, a ragged toe at +X. Z = 0 is the field.
        float top=.86f-.16f*p.X-.1f*p.X*p.X+.05f*MathF.Sin(p.Y*4+p.X*3);float toe=1.12f-.16f*MathF.Sin(p.Y*3.1f+1)-.35f*p.Y*p.Y*.4f;float d=MathF.Max(MathF.Max(p.Z-top,-p.Z-.4f),MathF.Max(MathF.Abs(p.Y)-1.24f-.07f*MathF.Sin(p.Z*5+p.X*3),MathF.Max(p.X-toe+.25f*p.Z,-p.X-1.05f)))*.8f;d+=PasCrag(p)*(p.Z<top-.16f?.9f:.1f);
        if(p.Z>top-.32f)d=Join(d,MathF.Max(MathF.Abs(p.Z-top+.05f)-.11f,MathF.Max(MathF.Abs(p.Y)-1.32f-.05f*MathF.Sin(p.X*14),MathF.Max(p.X-toe+.25f*p.Z-.12f-.05f*MathF.Sin(p.Y*15),-p.X-1.1f)))*.8f,.05f)+.018f*MathF.Sin(p.X*23+p.Y*9)*MathF.Sin(p.Y*21);return d;
    }
    static float PasPine(Vector3 p)
    {
        // A crooked mountain pine, foot at the origin, all its boughs blown one way.
        float d=Chain(p,.03f,(new(0,0,-.2f),.12f),(new(.06f,.02f,.4f),.085f),(new(-.05f,.0f,.95f),.07f),(new(.03f,0,1.5f),.045f),(new(0,0,1.95f),.015f));for(int j=0;j<4;j++){float z=.72f+.33f*j,r=.62f-.13f*j;var q=p-new Vector3(-.1f+.03f*j,.06f*MathF.Sin(j*2),z);float a=MathF.Atan2(q.Y,q.X),o=new Vector2(q.X,q.Y).Length();float spread=r*(.82f+.18f*MathF.Cos(a*7+j));float skirt=MathF.Max(MathF.Abs(q.Z+.34f*o-.02f*MathF.Sin(a*14))-.085f*(1-.5f*o/MathF.Max(.1f,spread)),o-spread)*.7f;d=Join(d,skirt,.03f);}return d;
    }
    static float PasScarp(Vector3 p)
    {
        // What the slice leaves behind: a bitten step of bare beds with a lip of turf.
        float bay=.35f-.5f*(1-MathF.Min(1,p.Y*p.Y/2.2f));float d=MathF.Max(MathF.Max(p.X-bay-.12f*(1-p.Z),-p.X-.95f),MathF.Max(MathF.Abs(p.Y)-1.62f,MathF.Max(p.Z-1.06f+.12f*MathF.Abs(p.Y)-.04f*MathF.Sin(p.Y*5),-p.Z-.3f)))*.8f+PasCrag(p)*.9f;float top=1.06f-.12f*MathF.Abs(p.Y)+.04f*MathF.Sin(p.Y*5);return Join(d,MathF.Max(MathF.Abs(p.Z-top)-.1f,MathF.Max(MathF.Abs(p.Y)-1.7f,MathF.Max(p.X-bay-.12f-.05f*MathF.Sin(p.Y*13),-p.X-1.0f)))*.8f,.04f);
    }
    static Color PasTurfPaint(Vector3 p,float top){if(p.Z>top-.17f+.05f*MathF.Sin(p.X*12+p.Y*15))return new(0,1,MathF.Sin(p.X*23+p.Y*9)*MathF.Sin(p.Y*21)<-.3f?.45f:0);float v=PasBed(p,2.3f);return new(v>.93f?.5f:0,0,v<.12f?.95f:v>.5f&&v<.72f?.55f:0);}
    float HillSlide(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=HighpassStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var hill=Rocky(new("7a5236"),new("5c7226"),PasDawn,.25f,2.4f,.02f);var pine=Rocky(new("4a3322"),new("2c4a2a"),PasDawn,.2f,2.6f,.03f);
        // The hill comes up behind him with its pine on it. A crack opens in the turf and the front of the hill sits down and slides.
        var down=(fh*.92f+far*.36f).Normalized();var set=Stand(down,SZ);var top=foot-down*3.0f;float Up(float t)=>-2.7f*(1-Ease(t,.05f,.44f))-2.4f*Ease(t,2.32f,2.6f);
        float Slide(float t)=>.14f*Ease(t,.98f,1.16f)+2.0f*MathF.Pow(Math.Clamp((t-1.24f)/(hit-1.24f),0,1),1.7f)+.95f*Ease(t,hit,1.96f);
        float Sit(float t)=>.1f*Ease(t,.98f,1.16f)+.32f*Ease(t,1.24f,hit);float Lean(float t)=>-.06f*Ease(t,.98f,1.16f)-.2f*Ease(t,1.24f,1.5f)+.2f*Ease(t,hit,1.96f);
        Transform3D Slice(float t)=>Put(top+down*Slide(t)+SZ*(Up(t)-Sit(t)+.05f*MathF.Sin(t*46)*Ease(t,1.24f,1.4f)*(1-Ease(t,1.8f,1.96f))),set*new Basis(SY,Lean(t)),1.02f);
        Flesh(f,null,"Bare scarp",()=>Of("highpass scarp",PasScarp,new(-1.16f,-1.9f,-.4f),new(.66f,1.9f,1.34f),.0465f,p=>PasTurfPaint(p,1.12f-.12f*MathF.Abs(p.Y))),hill,.05f,2.64f,t=>Put(top-down*.95f+SZ*Up(t),set,1.02f),.05f,.14f);
        Flesh(f,null,"Slice of hill",()=>Of("highpass slump",PasSlump,new(-1.24f,-1.5f,-.5f),new(1.5f,1.5f,1.2f),.0425f,p=>PasTurfPaint(p,.86f-.16f*p.X-.1f*p.X*p.X)),hill,.05f,2.64f,Slice,.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.1f+.8f*Ease(t,1.2f,hit)*(1-Ease(t,1.8f,2.2f))));
        Flesh(f,null,"Pine still standing",()=>Of("highpass pine",PasPine,new(-.84f,-.76f,-.3f),new(.76f,.76f,2.04f),.0315f,p=>{float o=new Vector2(p.X,p.Y).Length();bool wood=o<.13f||p.Z<.5f;return new(0,wood?0:1,wood?.3f:MathF.Sin(MathF.Atan2(p.Y,p.X)*7+p.Z*19)>.45f?.6f:0);}),pine,.05f,2.64f,t=>{var b=Slice(t);float sway=.05f*MathF.Sin(t*9)+.34f*Near(MathF.Abs(t-1.36f),.18f)-.4f*Near(MathF.Abs(t-hit-.12f),.2f)+.14f*MathF.Sin((t-hit)*15)*MathF.Exp(-3*MathF.Max(0,t-hit))*(t>hit?1:0);return new(b.Basis*new Basis(SY,-sway)*Basis.FromScale(Vector3.One*1.3f),b*new Vector3(-.35f,.45f,.84f));},.05f,.14f);
        TurfKick(f,top+down*.6f,.14f,12,1.5f);TurfKick(f,top,1.0f,6,.9f);Pop(f.Light("Turf cracks",top-down*.6f+SZ*1.2f+face*.6f,2.8f,PasWhite,Surface.Starburst,.9f),.99f,.17f);
        for(int k=0;k<4;k++){float go=1.3f+.08f*k;TurfKick(f,top+down*(Slide(go)+1.1f),go,6,.8f);}for(int k=-1;k<2;k++){int kk=k;InkStroke(f,"Hill slides",t=>Slice(t)*new Vector3(-.6f,1.35f*kk,.5f+.2f*(kk&1)),t=>(Math.Clamp(t-.12f,1.3f,hit-.004f),Math.Clamp(t,1.304f,hit)),face,SZ,.12f,.22f,1.3f,hit+.2f,PasInk);}
        for(int k=0;k<3;k++){int kk=k;Fume(f,null,"Hill dust",LowBank,(PasEarth,new("c0a07c"),PasDawn),.65f,hit-.04f+.03f*k,hit+.5f,t=>{float u=Ease(t,hit-.04f,hit+.45f);return Put(foot+down*(.3f+.8f*u)+x*((kk-1)*(.8f+.5f*u))+SZ*.12f,new Basis(SZ,kk*2+t),.6f+.5f*u);});}
        HcBurst(c,HcWorld(m,.25f),hit,5.6f,13);Pop(f.Light("Feet are taken",foot+SZ*.7f+face*.9f,4.2f,PasWhite,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,foot+SZ*.4f,down+SZ*.6f,1.7f,11,PasPale,hit,.15f);Stagger(c,m,hit,down,1.15f,-.75f,1.05f);HcLamp(f.Hub("Hill lamp",foot+fh*1.4f+SZ*1.3f),c,PasDawn,5,.7f,hit-.04f,2.2f);Brief(f.Floor("Hill ring",foot+SZ*.06f,5.4f,PasDawn,Surface.Wave,.9f),hit,.5f,.14f);
        if(s.Resisted){var mine=HcChest(c,self);InkStroke(f,"Giant takes the turn",t=>{float u=Math.Clamp((t-1.72f)/.18f,0,1);return chest.Lerp(mine,u)+SZ*(1.1f*Crest(u));},t=>(Math.Clamp(t-.12f,1.72f,1.896f),Math.Clamp(t,1.724f,1.9f)),face,SZ,.13f,.22f,1.72f,2.1f,(PasWhite,PasSky,new("26405c")));Pop(f.Light("Giant is quicker",mine+face*.6f,2.6f,PasSky,Surface.Starburst,.95f),1.89f,.18f);}

        return 0;
    }

    // ── High Ground · the summit at first light ──────────────────────────────
    static float PasPeak(Vector3 p,Vector3 at,float height,float wide,float turn,out float edge,out float side)
    {
        // One four sided peak with sharp ridges. Edge is 0 on a ridge, side tells which face this is.
        var q=(p-at).Rotated(SZ,turn);float ax=MathF.Abs(q.X),ay=MathF.Abs(q.Y)*1.12f;edge=MathF.Abs(ax-ay);side=ax>ay?(q.X>0?0:2):q.Y>0?1:3;float slope=wide/height;return (MathF.Max(ax,ay)+(q.Z-height)*slope)/MathF.Sqrt(1+slope*slope);
    }
    static float PasSummit(Vector3 p,out float edge,out float side)
    {
        // A whole mountain no taller than two men: a leaning horn with two shoulders.
        var lean=p-new Vector3(0,.16f*Math.Clamp(p.Z/3.2f,0,1)*p.Z*.5f,0);float d=PasPeak(lean,default,3.1f,1.5f,.5f,out edge,out side);foreach(var(at,h,w,turn)in new[]{(new Vector3(.12f,-.98f,0),1.9f,1.05f,.15f),(new Vector3(.1f,.95f,0),1.45f,.95f,.9f),(new Vector3(.75f,.1f,0),1.2f,.74f,.3f)}){float e=PasPeak(p,at,h,w,turn,out float ee,out float ss);if(e<d){d=e;edge=ee;side=ss;}}
        return MathF.Max(d-.16f*MathF.Abs(MathF.Sin(p.X*2.9f+1.6f*MathF.Sin(p.Z*1.3f+p.Y)))*MathF.Abs(MathF.Sin(p.Y*3.3f+1.2f*MathF.Sin(p.Z*1.7f)))-.03f*MathF.Abs(MathF.Sin(p.X*8+p.Z*4+2*MathF.Sin(p.Y*5)))+.09f,-p.Z-.25f);
    }
    float FirstLight(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var face=HcCam(c);var x=SZ.Cross(face);var up=ScreenUp(face);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,c.Who.Id)with{Z=0};var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};
        var rock=Rocky(new("6a4638"),new("c2cede"),PasDawn,.2f,2.2f,.03f);var seat=home.Lerp(mid,.52f)-x*1.35f;const float size=1.06f;float Up(float t)=>-3.9f*(1-Ease(t,.05f,.5f))-3.9f*Ease(t,2.28f,2.6f);
        Flesh(f,null,"Summit",()=>Of("highpass summit",p=>PasSummit(p,out _,out _),new(-1.9f,-2.4f,-.36f),new(1.9f,2.4f,3.3f),.0545f,p=>{PasSummit(p,out float edge,out float side);bool bare=(side==1||side==2)&&MathF.Sin(p.X*7+p.Y*6+p.Z*3.4f+1.5f*MathF.Sin(p.Z*2.3f))>-.1f;bool snow=p.Z>1.0f+.25f*MathF.Sin(p.X*3.1f+p.Y*4)+.1f*MathF.Sin(p.Y*13+p.X*9)&&!bare;var bed=PasBeds(p,1.4f);return new(p.Z>1.2f&&edge<.07f||p.Z>2.95f?1:0,snow?1:0,snow?(side==1||side==2?.45f:side==3?.15f:0):MathF.Max(bed.B*.7f,side==1||side==2?.45f:0));}),rock,.05f,2.62f,t=>Put(seat+SZ*Up(t),Stand(fh,SZ),size),.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.05f+1.1f*Ease(t,.9f,1.5f)*(1-Ease(t,2.0f,2.4f))));TurfKick(f,seat,.14f,13,1.6f);
        // Clouds go round its waist. Light comes down the ridges from the top, then leaves the summit all at once.
        for(int k=0;k<4;k++){int kk=k;Fume(f,null,"Cloud round the summit",LowBank,(new("8c9cb4"),new("f2f6fc"),PasDawn),.7f,.44f+.04f*k,2.3f,t=>{float a=kk*MathF.Tau/4+t*1.3f;return Put(seat+x*(1.6f*MathF.Cos(a))+fh*(1.25f*MathF.Sin(a))+SZ*(1.0f+Up(t)+.1f*MathF.Sin(t*3+kk)),new Basis(SZ,a),.62f);});}
        var tip=seat+Stand(fh,SZ)*new Vector3(0,.24f,2.86f)*size;
        Pop(f.Light("Summit lights",tip+face*.4f,5.2f,PasWhite,Surface.Starburst,1),hit-.13f,.24f);HcLamp(f.Hub("Dawn lamp",tip+fh*.6f),c,PasDawn,9,.85f,1.0f,2.2f);
        for(int k=0;k<7;k++){float a=(k-3)*.44f+MathF.PI/2;var o=x*MathF.Cos(a)+up*MathF.Sin(a);int k0=k;float go=1.06f+.045f*k;InkStroke(f,"Ray of dawn",t=>tip-face*.5f+o*(.4f+(1.7f-.5f*(k0&1))*Math.Clamp((t-go)/.2f,0,1)),t=>(go,Math.Clamp(t,go+.004f,go+.2f)),face,x*MathF.Sin(a)-up*MathF.Cos(a),.09f,.3f,go,go+.44f,(PasWhite,new("ffd08a"),new("b0602c")));}
        for(int j=0;j<c.Marks.Length;j++){
            int m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);float t0=hit+.02f*j;
            for(int k=-1;k<2;k++){int kk=k;InkStroke(f,"Light strikes",t=>{float u=Math.Clamp((t-(hit-.12f))/(t0-hit+.12f),0,1);return tip.Lerp(chest+SZ*(.35f*kk),u);},t=>(Math.Clamp(t-.16f,hit-.12f,t0-.004f),Math.Clamp(t,hit-.116f,t0)),face,SZ,k==0?.26f:.12f,.22f,hit-.12f,t0+.24f,(PasWhite,new("ffd08a"),new("8a3c1c")));}
            HcBurst(c,HcWorld(m),t0,5f,10);Pop(f.Light("Dawn lands",chest+face*.6f,3.8f,PasWhite,Surface.Starburst,1),t0-.01f,.2f);Slivers(f,chest,(foot-seat).Normalized()+SZ*.3f,1.5f,10,new("ffd8a0"),t0,.14f);Stagger(c,m,t0,((foot-seat)with{Z=0}).Normalized(),.4f,.5f,.75f);Brief(f.Floor("Dawn ring",foot+SZ*.06f,3.8f,PasDawn,Surface.Wave,.95f),t0,.45f,.14f);
        }
        return 0;
    }

    // ── Falling Scree · the bird of loose stones ─────────────────────────────
    static float PasBird(Vector3 p)
    {
        // A bearded vulture made of loose stones, flying towards +X. The wings are other pieces.
        float d=9;void S(Vector3 at,Vector3 r)=>d=MathF.Min(d,Egg(p,at,r));S(new(.3f,0,.02f),new(.26f,.23f,.22f));S(new(.02f,.05f,.0f),new(.25f,.24f,.22f));S(new(-.26f,-.03f,.01f),new(.23f,.2f,.18f));S(new(.56f,0,.1f),new(.18f,.15f,.15f));S(new(.78f,0,.16f),new(.17f,.14f,.14f));d=Join(d,Chain(p,.02f,(new(.88f,0,.16f),.08f),(new(1.06f,0,.13f),.055f),(new(1.12f,0,.0f),.015f)),.02f);d=Join(d,Rod(p,new(.94f,0,.08f),new(.96f,0,-.16f),.05f,.01f),.02f);
        for(int k=-2;k<3;k++){float l=.86f-.13f*MathF.Abs(k);var a=new Vector3(-.42f,.05f*k,0);var b=new Vector3(-.42f-l,.17f*k,-.03f);d=MathF.Min(d,MathF.Max(Rod(p,a,b,.09f,.075f),MathF.Abs(p.Z+.015f*MathF.Abs(k))-.045f));}foreach(int k in new[]{-1,1})d=MathF.Min(d,Chain(p,.02f,(new(.1f,.12f*k,-.16f),.07f),(new(.2f,.14f*k,-.4f),.045f),(new(.34f,.14f*k,-.5f),.02f)));
        return d+.02f*MathF.Sin(p.X*15)*MathF.Sin(p.Y*17+p.Z*8);
    }
    static float PasWing(Vector3 p,int k)
    {
        // One wing out along +Y (or -Y), slates for feathers trailing back.
        p=new(p.X,p.Y*k,p.Z);float d=MathF.Min(Rod(p,new(.05f,.05f,0),new(.2f,.66f,.05f),.13f,.1f),Rod(p,new(.2f,.72f,.05f),new(.02f,1.3f,.03f),.095f,.055f));for(int j=0;j<9;j++){float v=j/8f;var a=new Vector3(.12f+.1f*MathF.Sin(v*3)-.12f*v,.1f+1.2f*v,.02f);var o=new Vector3(-1+.55f*v*v,.1f+.75f*v*v,0).Normalized();float l=.52f+.24f*v;d=MathF.Min(d,MathF.Max(Rod(p,a,a+o*l,.085f,.06f),MathF.Abs(p.Z-.02f-.018f*(j%2))-.04f));}return d+.012f*MathF.Sin(p.X*19+p.Y*13);
    }
    static float PasStolen(Vector3 p){float d=9;foreach(int k in new[]{-1,1}){float y=.2f*k;d=Join(d,Chain(p,.01f,(new(0,y-.17f,.34f),.055f),(new(0,y+.15f,0),.07f),(new(0,y-.17f,-.34f),.055f)),.01f);}return d;}
    float ScreeBird(Casting c)
    {
        var s=HighpassStudy!;if(s.Clean)return 0;
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hurt=.62f,hit=1.6f,back=2.06f;
        var f=WakeRoom(c,2.8f);int m=s.Foe,self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var chest=HcChest(c,m);var mine=HcChest(c,self);var home=HcFoot(c,self)with{Z=0};var foot=HcFoot(c,m)with{Z=0};var way=((foot-home)with{Z=0}).Normalized();
        InkStroke(f,"Foe's blow",t=>chest.Lerp(mine,Ease(t,.4f,hurt))+SZ*(.9f*Crest(Ease(t,.4f,hurt))),t=>(Math.Clamp(t-.1f,.4f,hurt-.004f),Math.Clamp(t,.404f,hurt)),face,SZ,.14f,.2f,.4f,hurt+.16f,(new("ffe0d8"),new("ff5a4a"),new("4a1010")));Pop(f.Light("Giant is struck",mine+face*.6f,3.0f,TornSeal.Lightened(.4f),Surface.Starburst,1),hurt-.01f,.18f);Stagger(c,self,hurt,-way,.18f,.16f,.45f);
        var rock=Rocky(new("4e4a4c"),new("a8623c"),PasDawn,.4f,2.8f,.04f);var gold=Rocky(new("2c78a0"),new("8adcf8"),MoonIce,.5f,2.4f,.1f);
        // Stones shaken loose by the blow run together on the ground, get up as a bird, and it goes for his haste.
        var heap=home+way*2.8f+fh*.15f;var high=heap+SZ*3.9f+way*.6f;var grab=HcCrown(c,m)+SZ*.35f;float tall=HcCrown(c,self).Z;var rest=home+SZ*(tall+1.15f)+way*.5f;
        Vector3 Fly(float t){if(t<.98f)return heap+SZ*(.35f+.12f*MathF.Sin(t*20)*Ease(t,.74f,.98f));if(t<1.36f){float u=Ease(t,.98f,1.36f);return (heap+SZ*.35f).Lerp(high,u)-x*(.8f*Crest(u));}if(t<hit){float u=(t-1.36f)/(hit-1.36f);return high.Lerp(grab,u*u);}if(t<back){float u=Ease(t,hit,back);return grab.Lerp(rest,u)+SZ*(1.5f*Crest(u))-x*(.5f*Crest(u));}return rest+(-way*1.2f+SZ*1.6f)*Ease(t,back+.1f,2.6f);}
        Vector3 Nose(float t){var v=Fly(t+.03f)-Fly(t-.03f);var flat=t<1.0f?way:v.Length()<.02f?-way:v.Normalized();if(t>back-.1f)flat=flat.Lerp((-way+SZ*.4f).Normalized(),Ease(t,back-.1f,back+.05f)).Normalized();return flat;}
        Basis Set(float t){var n=Nose(t);if(t>.94f&&t<1.1f)n=way.Lerp(n,Ease(t,.94f,1.1f)).Normalized();if(t>hit-.04f&&t<hit+.16f)n=((grab-high).Normalized()).Lerp((rest-grab+SZ*2f).Normalized(),Ease(t,hit-.04f,hit+.16f));n=(n+x*.0001f).Normalized();return Stand(n,(SZ-n*n.Z).Normalized());}
        float Flap(float t){if(t<.98f)return .9f;if(t>1.34f&&t<hit)return -.75f*Ease(t,1.34f,1.42f)+.2f;return .1f+.72f*MathF.Sin((t-.98f)*21);}const float size=1.3f;float Whole(float t)=>.12f+.88f*Ease(t,.76f,1.0f);
        Flesh(f,null,"Scree vulture",()=>Of("highpass bird",PasBird,new(-1.46f,-.56f,-.6f),new(1.22f,.56f,.42f),.0305f,p=>{float cut=MathF.Abs(MathF.Sin(p.X*12+p.Y*3));bool eye=MathF.Abs(p.X-.86f)<.05f&&MathF.Abs(p.Y)>.09f&&p.Z>.16f&&p.Z<.26f;return new(eye?1:cut<.1f&&p.X>-.45f&&p.X<.7f?.8f:0,p.X>.12f&&p.X<.9f&&p.Z<.1f?.8f:0,p.X<-.5f&&MathF.Sin(p.Y*40)>.3f||p.X>.9f?.8f:0);}),rock,.74f,2.6f,t=>Put(Fly(t),Set(t),size*Whole(t)),.04f,.2f,(q,t)=>q.SetShaderParameter("ember",.3f+.8f*Near(MathF.Abs(t-.98f),.2f)+.8f*Near(MathF.Abs(t-hit),.2f)));
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Slate wing",()=>Of(kk>0?"highpass wing l":"highpass wing r",p=>PasWing(p,kk),new(-1.0f,kk>0?-.16f:-2.0f,-.2f),new(.42f,kk>0?2.0f:.16f,.24f),.0305f,p=>new(p.X>.0f&&MathF.Abs(MathF.Sin(p.Y*9))<.08f?.7f:0,p.X>.02f?.7f:0,p.X<0&&MathF.Sin(p.Y*42)>.5f?.8f:0)),rock,.8f,2.6f,t=>Put(Fly(t)+Set(t)*new Vector3(.12f,.16f*kk,.1f)*size,Set(t)*new Basis(SX,Flap(t)*kk),size*Ease(t,.8f,1.04f)+.01f),.04f,.2f);}
        for(int j=0;j<10;j++){int jj=j;float a=j*2.4f;var from=home+way*(1.5f+.5f*MathF.Sin(a))+(x*MathF.Cos(a)*.7f+fh*MathF.Sin(a))*(.8f+.5f*Frac(j*.37f))+SZ*.12f;float go=hurt+.02f+.012f*j;Flesh(f,null,"Loose stone",()=>Of("highpass scree",p=>Slab(p,default,new(.2f,.16f,.11f),.04f)+.03f*MathF.Sin(p.X*13+1)*MathF.Sin(p.Y*11),new(-.3f,-.26f,-.2f),new(.3f,.26f,.2f),.0225f,p=>new(0,p.Z>.05f?.5f:0,p.Z<-.03f?.6f:0)),rock,go,1.0f,t=>{float u=Ease(t,go,.94f);return Put(from.Lerp(Fly(t),u)+SZ*(.5f*Crest(u*3%1)*(1-u)),new Basis((x+SZ*.3f*MathF.Sin(jj)).Normalized(),t*13+jj),1.0f-.3f*u);},.03f,.06f);}
        TurfKick(f,heap,.98f,8,.9f);GraveDust(f,heap,.96f,1.0f,PasDawn);Pop(f.Light("Stones get up",heap+SZ*.6f+face*.6f,3.0f,PasWhite,Surface.Starburst,.9f),.97f,.18f);
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Bird stoops",t=>Fly(t)+Set(t).Y*(.5f*k),t=>(Math.Clamp(t-.09f,1.38f,hit-.004f),Math.Clamp(t-.01f,1.384f,hit)),face,x,.11f,.2f,1.38f,hit+.18f,PasInk);
        HcBurst(c,HcWorld(m,.8f),hit,5.4f,12);Pop(f.Light("Bird strikes",grab-SZ*.3f+face*.6f,4.2f,PasWhite,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest,way+SZ*.4f,1.6f,11,PasPale,hit,.15f);Stagger(c,m,hit,way,.5f,.5f,.8f);HcLamp(f.Hub("Bird lamp",chest+fh*1.2f),c,PasDawn,4,.7f,hit-.02f,2.0f);
        // The haste comes away in its claws and is dropped on the giant.
        Flesh(f,null,"Stolen haste",()=>Of("highpass stolen",PasStolen,new(-.13f,-.5f,-.46f),new(.13f,.5f,.46f),.0225f,p=>new(p.X>.03f?.6f:0,p.X>.0f?.8f:0,0)),gold,hit,back+.12f,t=>{var p=t<back?Fly(t)-SZ*(.8f*size):(rest-SZ*(.8f*size)).Lerp(mine+SZ*.3f,Ease(t,back,back+.1f));return Put(p,Stand(face,ScreenUp(face)),1.7f);},.02f,.05f);
        Pop(f.Light("Haste is taken",mine+face*.7f,3.2f,new("fff0b0"),Surface.Starburst,.95f),back+.09f,.2f);Brief(f.Floor("Haste ring",home+SZ*.06f,3.8f,LionGold,Surface.Wave,.95f),back+.1f,.42f,.12f);
        return 0;
    }
}
