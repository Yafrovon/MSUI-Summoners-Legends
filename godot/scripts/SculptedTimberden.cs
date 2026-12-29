using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Timbermaw's casts. What a clan of bears makes from wood, honey and drum skin through a long winter, and the old bear spirit behind it.
public partial class Valley
{
    public MarshalCase? TimberStudy;
    static readonly Color TimBark=new("3e2a1c"),TimPine=new("7a5230"),TimBirch=new("b9a680"),TimOchre=new("a83e1c"),TimTeal=new("1d6a6c"),TimHoney=new("ffb02e"),TimPaper=new("8a6a42"),TimSpirit=new("6fe0ff"),TimNight=new("1c2c44"),TimPale=new("fff4d8"),TimDark=new("2a1a10"),TimRope=new("8c7448"),TimHide=new("c2a27a"),TimEarth=new("5a4028");
    static readonly (Color,Color,Color) TimInk=(TimPale,TimHoney,TimDark);
    static RotSkin Timbered(Color body,Color second,Color glow,float ember=.35f,float grain=1.4f,float gloss=.08f,float metal=0)=>new(body,second,glow,glow.Darkened(.3f),ember,grain,gloss,metal,.2f,.008f);
    // Three sets of waves crossed at sixty degrees: high inside each cell of a comb.
    static float TimComb(float u,float v,float pitch){float k=MathF.Tau/pitch/.866f;return(MathF.Cos(k*v)+MathF.Cos(k*(.866f*u+.5f*v))+MathF.Cos(k*(.866f*u-.5f*v)))/3;}
    static float TimCordMesh(Vector3 p){float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();return MathF.Max(r-.36f-.08f*MathF.Cos(a*2-p.Z*22),MathF.Abs(p.Z-.5f)-.5f)*.55f;}
    // A rope between two moving points.
    static void TimCord(Sculpt f,string name,RotSkin skin,float gauge,float from,float until,Func<float,(Vector3 A,Vector3 B)> ends)=>Flesh(f,null,name,()=>Of("timber cord",TimCordMesh,new(-.6f,-.6f,-.14f),new(.6f,.6f,1.14f),.042f,p=>new(0,MathF.Cos(MathF.Atan2(p.Y,p.X)*2-p.Z*22)>.3f?.8f:0,MathF.Cos(MathF.Atan2(p.Y,p.X)*2-p.Z*22)<-.6f?.8f:0)),skin,from,until,t=>{var(a,b)=ends(t);var w=b-a;float l=MathF.Max(.01f,w.Length());w/=l;return new(Stand(w,MathF.Abs(w.Z)>.95f?SX:SZ)*new Basis(SY,MathF.PI/2)*Basis.FromScale(new Vector3(gauge,gauge,l)),a);},.05f,.1f);

    // ── Rend · the hive on a branch ──────────────────────────────────────────
    static float TimHive(Vector3 p)
    {
        // A wild hive built round the crook of a bough. The bough runs down -Z to the hand. One side, +X, is torn open to the comb.
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float body=Egg(p,new(0,0,.62f),new(.56f,.56f,.7f));float lay=.035f*MathF.Sin(p.Z*21+1.3f*MathF.Sin(a*2)+.4f*MathF.Sin(a*5));float d=body+lay+.02f*MathF.Sin(a*4+p.Z*3);
        d=Bite(d,Egg(p,new(.6f,.1f,.7f),new(.3f,.4f,.46f)),.03f);float comb=MathF.Max(Egg(p,new(.02f,.05f,.68f),new(.48f,.46f,.52f)),p.X-.3f-.05f*MathF.Sin(p.Z*5));comb=MathF.Max(comb,-MathF.Max(MathF.Abs(p.X-.36f)-.12f,-(TimComb(p.Y,p.Z,.155f)-.12f)*.06f));d=MathF.Min(d,comb);
        d=Bite(d,Egg(p,new(.42f,-.18f,.14f),new(.16f,.1f,.09f)),.02f);d=Join(d,Chain(p,.05f,(new(-.05f,.02f,1.42f),.05f),(new(0,0,1.18f),.1f),(new(-.08f,.03f,.5f),.12f),(new(.03f,-.02f,-.1f),.1f),(new(-.03f,.02f,-.7f),.085f),(new(.02f,0,-1.2f),.1f)),.05f);
        d=Join(d,Chain(p,.03f,(new(0,0,1.16f),.07f),(new(-.1f,.3f,1.42f),.04f),(new(-.02f,.46f,1.66f),.015f)),.05f);foreach(float z in new[]{-.62f,-.72f,-.82f,-.92f})d=Join(d,Hoop(p,new(0,0,z),SZ,.1f,.03f),.01f);return d*.85f;
    }
    static float TimBee(Vector3 p)
    {
        // A fat forest bee flying along +X.
        float d=Join(Egg(p,new(-.26f,0,-.03f),new(.36f,.23f,.23f)),Egg(p,new(.18f,0,.03f),new(.2f,.21f,.2f)),.05f);d=Join(d,Egg(p,new(.4f,0,0),new(.13f,.15f,.14f)),.03f);d=Join(d,Rod(p,new(-.58f,0,-.05f),new(-.76f,0,-.08f),.05f,.008f),.02f);
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.01f,(new(.48f,.07f*k,.08f),.024f),(new(.62f,.14f*k,.2f),.02f),(new(.74f,.16f*k,.16f),.024f)),.01f);var q=(p-new Vector3(.12f,.16f*k,.2f));q=new(q.X,q.Y*k,q.Z);var w=q.Rotated(SX,-.5f);float e=new Vector2((w.X+.1f)/.24f,(w.Y-.34f)/.36f).Length();d=MathF.Min(d,MathF.Max((e-1)*.24f,MathF.Abs(w.Z)-.028f)*.8f);}return d;
    }
    static float TimHoneyDrip(Vector3 p){float d=Egg(p,new(0,0,.1f),new(.16f,.46f,.24f));foreach(var (y,z) in new[]{(-.3f,-.35f),(-.08f,-.72f),(.16f,-.45f),(.33f,-.6f)}){d=Join(d,Rod(p,new(.02f,y,.05f),new(.03f,y*.95f,z),.07f,.03f),.08f);d=Join(d,Egg(p,new(.04f,y*.95f,z),new(.06f,.065f,.085f)),.03f);}return d;}
    float HiveClub(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};AfterBodies(f);var s=TimberStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var hive=Timbered(TimPaper,TimBark,TimHoney,.45f,1.8f,.06f);var bee=Timbered(new("d08a1c"),TimDark,TimHoney,.4f,1.1f,.18f);var honey=Timbered(new("a85a0a"),new("e89a22"),new("ffd46a"),.45f,1.1f,.3f);
        // The bough with the hive on it goes up over the bear's shoulder, round and into the foe from the near side.
        float tall=MathF.Max(HcCrown(c,self).Z,1.7f);const float size=1.02f;var side=-far;
        Vector3 Grip(float t){var rest=Runner(c)+SZ*(tall*.62f)+fh*.5f+side*.15f;float o=Ease(t,.6f,hit),b=Ease(t,.98f,1.3f);return rest+SZ*(.45f*Ease(t,.2f,.52f)*(1-o))+(far*.35f+fh*.35f)*(o*(1-b));}
        // Angle of the bough in the picture: 0 is straight up, positive is over towards the foe.
        float Turn(float t){float a=-.35f-.75f*Ease(t,.22f,.54f);a+=2.55f*MathF.Pow(Math.Clamp((t-.6f)/(hit-.6f),0,1),1.6f);a+=.28f*Crest((t-hit)/.2f);return a-1.75f*Ease(t,1.02f,1.36f);}
        Vector3 Bough(float t)=>(SZ*MathF.Cos(Turn(t))+far*MathF.Sin(Turn(t))).Normalized();
        Flesh(f,null,"Hive club",()=>Of("timber hive",TimHive,new(-.72f,-.72f,-1.4f),new(.72f,.72f,1.76f),.0345f,p=>{bool open=p.X>.18f&&new Vector2((p.Y-.1f)/.4f,(p.Z-.7f)/.46f).Length()<1;bool cell=open&&TimComb(p.Y,p.Z,.155f)>.12f;float a=MathF.Atan2(p.Y,p.X);return new(cell?.95f:open?.35f:(p-new Vector3(.42f,-.18f,.14f)).Length()<.16f?.7f:0,p.Z<-.04f||p.Z>1.3f?.9f:MathF.Sin(p.Z*21+1.3f*MathF.Sin(a*2)+.4f*MathF.Sin(a*5))<-.35f&&!open?.7f:0,cell?0:(p-new Vector3(.42f,-.18f,.14f)).Length()<.15f?.8f:0);}),hive,.05f,1.6f,t=>{var z=Bough(t);return Put(Grip(t),Stand((face-z*face.Dot(z)).Normalized(),z)*new Basis(SZ,.25f*MathF.Sin(t*24)*Ease(t,hit,hit+.05f)*(1-Ease(t,1f,1.2f))),size*(.4f+.6f*Ease(t,.05f,.3f)));},.06f,.16f,(q,t)=>q.SetShaderParameter("ember",.35f+.8f*Ease(t,.4f,hit)*(1-Ease(t,1.0f,1.4f))));
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Hive swings",t=>Grip(t)+Bough(t)*(size*(.75f+.36f*k)),t=>(Math.Clamp(t-.09f,.6f,hit-.004f),Math.Clamp(t-.015f,.604f,hit)),face,SZ,.1f,.2f,.6f,hit+.18f,TimInk);
        // It bursts: honey, paper and every bee at home.
        HcBurst(c,HcWorld(m),hit,4.8f,10);Pop(f.Light("Hive lands",chest+face*.5f-far*.3f,3.6f,TimPale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+fh*.4f,far,1.6f,12,TimPaper.Lightened(.2f),hit,.13f);Spatter(f,chest+fh*.4f,far+SZ*.3f,9,hit,1.1f,TimHoney,new("8a4a0a"));Stagger(c,m,hit,far,.4f,.4f,.6f);HcLamp(f.Hub("Honey lamp",chest+fh*1.1f),c,TimHoney,4,.7f,hit-.02f,1.4f);
        var on=OnBody(c,m,chest+face*.42f+SZ*.12f);
        Flesh(f,null,"Honey on him",()=>Of("timber drip",TimHoneyDrip,new(-.24f,-.56f,-.9f),new(.24f,.56f,.42f),.0265f,p=>new(p.Z<-.3f?.5f:.15f,p.X>.06f?.7f:0,0)),honey,hit,1.6f,t=>{float g=Ease(t,hit,hit+.06f);return new(Stand(face,SZ)*Basis.FromScale(new Vector3(.9f,.95f*(1.35f-.35f*g),.55f+.45f*Ease(t,hit,1.3f))),on());},.02f,.2f,(q,t)=>q.SetShaderParameter("ember",.3f+.7f*Near(MathF.Abs(t-hit),.25f)));
        var head=crown-SZ*.2f;
        for(int j=0;j<9;j++){int jj=j;float ph=j*MathF.Tau/9,go=hit+.012f*j,on2=go+.2f;var home=chest-far*.25f+face*.2f;
            // Resisted, they have had enough and go home.
            Vector3 At(float t){var ring=(jj%3==0?chest:head)+x*(MathF.Cos(ph+t*(6.5f+.5f*(jj%3)))*(.62f+.1f*(jj%3)))+face*(MathF.Sin(ph+t*(6.5f+.5f*(jj%3)))*.5f+.25f)+SZ*(.2f*MathF.Sin(t*9+jj*1.7f));var p=home.Lerp(ring,Ease(t,go,on2))+SZ*(.5f*Crest((t-go)/(on2-go)));if(s.Resisted)p=p.Lerp(crown+SZ*(2.2f+.2f*jj)+far*(1.0f*(jj%3-1)),Ease(t,1.0f,1.42f));return p;}
            Flesh(f,null,"Bee",()=>Of("timber bee",TimBee,new(-.86f,-.76f,-.32f),new(.84f,.76f,.62f),.0305f,p=>{bool wing=MathF.Abs(p.Y)>.27f&&p.Z>.12f;return new(wing?.35f:0,wing?0:p.X>.32f||MathF.Sin((p.X+.6f)*19)>.15f&&p.X<.02f?.95f:0,0);}),bee,go,1.62f,t=>{var v=At(t+.012f)-At(t-.012f);v=(v-face*(v.Dot(face)*.6f));v=v.Length()<.002f?far:v.Normalized();var b=Stand(v,MathF.Abs(v.Z)>.95f?face:SZ);return new(b*Basis.FromScale(new Vector3(1,1,1+.25f*MathF.Sin(t*130+jj))*.235f),At(t));},.02f,.14f);
            InkStroke(f,"Bee's path",At,t=>(Math.Clamp(t-.11f,go,1.55f),Math.Clamp(t-.02f,go+.004f,1.56f)),face,SZ,.035f,.12f,go,1.6f,(new("ffe39a"),TimHoney,new("6a3a08")));}
        return 0;
    }

    // ── Log Slam · the hanging ram ───────────────────────────────────────────
    static float TimRam(Vector3 p)
    {
        // A pine trunk hung level, +X the striking end, cut into a bear with its jaw set. Rope is bound round it in two places.
        float a=MathF.Atan2(p.Z,p.Y),r=new Vector2(p.Y,p.Z).Length();float bark=.03f*MathF.Abs(MathF.Sin(a*7+1.3f*MathF.Sin(p.X*4)))+.02f*MathF.Sin(p.X*9+a*3);float d=MathF.Max(r-.4f-bark*Ease(.35f-p.X,0,.2f),MathF.Max(p.X-.75f,-1.5f-p.X));
        d=Bite(d,Hoop(p,new(-1.5f,0,0),SX,.2f,.025f),.01f);d=Join(d,Rod(p,new(-1.05f,.3f,.2f),new(-1.2f,.62f,.42f),.09f,.05f),.04f);
        d=Join(d,Egg(p,new(.72f,0,.03f),new(.5f,.5f,.5f)),.1f);d=Join(d,Slab(p,new(1.2f,0,-.08f),new(.28f,.24f,.19f),.1f),.08f);d=Join(d,Egg(p,new(1.47f,0,.05f),new(.1f,.14f,.09f)),.02f);d=Bite(d,Slab(p,new(1.28f,0,-.14f),new(.3f,.3f,.03f),.02f),.015f);for(int j=0;j<5;j++)foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(1.42f-.1f*j,.2f*k,-.09f),new(1.42f-.1f*j,.21f*k,-.17f),.035f,.012f),.008f);
        foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.46f,.4f*k,.42f),new(.09f,.17f,.17f)),.03f);d=Bite(d,Egg(p,new(.55f,.42f*k,.43f),new(.06f,.09f,.1f)),.015f);d=Join(d,Rod(p,new(.98f,.1f*k,.32f),new(1.0f,.36f*k,.36f),.075f,.06f),.03f);d=Bite(d,Egg(p,new(1.08f,.23f*k,.2f),new(.12f,.1f,.075f)),.015f);d=Join(d,Egg(p,new(1.02f,.23f*k,.19f),new(.09f,.07f,.055f)),.006f);foreach(int j in new[]{0,1})d=Bite(d,Chain(p,.01f,(new(.82f,.47f*k,.12f-.16f*j),.02f),(new(.6f,.5f*k,.02f-.16f*j),.028f),(new(.4f,.43f*k,-.02f-.16f*j),.015f)),.01f);}
        foreach(float at in new[]{-.95f,.12f})for(int j=-1;j<2;j++)d=Join(d,Hoop(p,new(at+.085f*j,0,0),SX,.44f,.045f),.01f);return d*.85f;
    }
    static float TimGallows(Vector3 p)
    {
        // Two crossed pairs of poles with a ridge pole over them along X, all lashed.
        float d=Rod(p,new(-1.62f,0,2.72f),new(1.62f,.02f,2.66f),.1f,.085f);foreach(int e in new[]{-1,1}){foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(1.34f*e,.92f*k,-.1f),new(1.18f*e,-.16f*k,3.05f),.1f,.06f),.02f);for(int j=0;j<3;j++)d=Join(d,Hoop(p,new(1.2f*e+.07f*(j-1),0,2.68f),SX,.14f,.035f),.01f);d=Join(d,Rod(p,new(1.31f*e,.68f,.6f),new(1.31f*e,-.68f,.6f),.055f,.055f),.02f);}
        return d+.012f*MathF.Sin(p.Z*7+p.X*3)*MathF.Sin(p.Y*17+p.Z*2);
    }
    float RamSwing(Casting c)
    {
        c.Beats(.5f,.78f,1.38f,1.92f);
        const float hit=.98f;
        var f=WakeRoom(c,2.08f);var s=TimberStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var wood=Timbered(TimPine,TimBark,TimHoney,.35f,2.4f,.08f);var ram=Timbered(new("8a6238"),TimTeal,TimHoney,.4f,2.4f,.12f);var rope=Timbered(TimRope,TimBark,TimHoney,.3f,1.6f,.04f);
        // The frame stands beside the foe. The ram hangs under it on two ropes and swings like a bell's tongue.
        const float size=1.0f,rope0=1.5f;var seat=foot-far*2.3f+fh*1.0f;var along=(far*2.3f-fh*.9f).Normalized();float Up(float t)=>-3.3f*(1-Ease(t,.03f,.26f))-3.5f*Ease(t,1.72f,1.96f);
        float Swing(float t){const float back=-1.02f,strike=.62f;if(t<.3f)return 0;if(t<.76f)return back*Ease(t,.3f,.72f);if(t<hit)return back+(strike-back)*MathF.Pow((t-.76f)/(hit-.76f),1.6f);float u=t-hit;return strike*MathF.Exp(-2.4f*u)*MathF.Cos(u*6.2f);}
        Vector3 Hang(float t){float a=Swing(t);return seat+SZ*(2.62f+Up(t))+along*(rope0*MathF.Sin(a))-SZ*(rope0*MathF.Cos(a));}
        var set=Stand(along,SZ);
        Flesh(f,null,"Ram frame",()=>Of("timber gallows",TimGallows,new(-1.8f,-1.1f,-.24f),new(1.8f,1.1f,3.2f),.0465f,p=>new(0,MathF.Sin(p.Z*5+p.X*2+p.Y*3)>.45f?.7f:0,MathF.Abs(p.Z-2.68f)<.17f&&MathF.Abs(MathF.Abs(p.X)-1.2f)<.13f?.55f:0)),wood,.03f,1.98f,t=>Put(seat+SZ*Up(t),new Basis(fh,-.05f*MathF.Sin(Swing(t)))*set,size),.05f,.12f);
        foreach(int k in new[]{-1,1})TurfKick(f,seat+along*(1.3f*k),.08f,5,.6f);
        Flesh(f,null,"Bear ram",()=>Of("timber ram",TimRam,new(-1.64f,-.74f,-.66f),new(1.68f,.74f,.74f),.0365f,p=>{bool eye=p.X is >.92f and <1.2f&&(new Vector3(1.04f,.23f*MathF.Sign(p.Y),.19f)-p).Length()<.12f;bool band=MathF.Abs(MathF.Abs(p.X+.415f)-.535f)<.15f;return new(eye?1:0,p.X<.3f&&!band&&p.X>-1.46f?0:p.X>.5f&&(p.Z>.24f||MathF.Abs(p.Y)>.42f)?.9f:0,p.X<.3f&&!band&&MathF.Abs(MathF.Sin(MathF.Atan2(p.Z,p.Y)*7+1.3f*MathF.Sin(p.X*4)))<.35f?.85f:p.X>1.05f&&MathF.Abs(p.Z+.14f)<.05f?.9f:band?.45f:0);}),ram,.04f,1.98f,t=>Put(Hang(t),new Basis(fh,.0f)*set*new Basis(SX,.06f*MathF.Sin(t*9)),size),.05f,.12f,(q,t)=>q.SetShaderParameter("ember",.3f+1.1f*Ease(t,.6f,hit)*(1-Ease(t,1.2f,1.6f))));
        foreach(float at in new[]{-.95f,.12f}){float a0=at;TimCord(f,"Ram rope",rope,.13f,.05f,1.97f,t=>(Hang(t)+along*(a0*size)+SZ*.38f,seat+SZ*(2.66f+Up(t))+along*(a0*size)));}
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Ram comes",t=>Hang(t)+along*(-1.2f+.1f*k)+SZ*(.36f*k),t=>(Math.Clamp(t-.09f,.77f,hit-.004f),Math.Clamp(t-.01f,.774f,hit)),face,SZ,.11f,.2f,.77f,hit+.18f,TimInk);
        var front=Hang(hit)+along*1.45f;
        HcBurst(c,HcWorld(m),hit,5.4f,12);Pop(f.Light("Ram lands",front+face*.5f,4.2f,TimPale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,front,far,2f,14,TimPine.Lightened(.25f),hit,.15f);Stagger(c,m,hit,far,.85f,.55f,.85f);GraveDust(f,foot+far*.4f,hit+.06f,.7f,TimHoney);TurfKick(f,foot+far*.3f,hit+.02f,8,1.0f);HcLamp(f.Hub("Ram lamp",chest+fh*1.1f),c,TimHoney,4,.7f,hit-.02f,1.5f);
        return 0;
    }

    // ── Guard · the nesting bears ────────────────────────────────────────────
    static float TimNestR(float z)=>z<.12f?.5f+.13f*MathF.Sin(Math.Clamp((z+.62f)/.74f,0,1)*MathF.PI*.72f):z<.42f?Mathf.Lerp(.6f,.42f,Ease(z,.12f,.42f)):.42f*MathF.Sqrt(Math.Clamp(1-MathF.Pow((z-.55f)/.44f,2),0,1))+.0f;
    static float TimNest(Vector3 p)
    {
        // A turned and painted bear that opens at the waist, Z = 0. Its face is along +X.
        float r=new Vector2(p.X,p.Y).Length();float d=MathF.Max((r-TimNestR(p.Z))*.8f,MathF.Max(-p.Z-.62f,p.Z-.99f));foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(0,.31f*k,.92f),new(.09f,.14f,.14f)),.03f);d=Bite(d,Egg(p,new(.09f,.31f*k,.93f),new(.05f,.075f,.08f)),.01f);d=Join(d,Egg(p,new(.39f,.15f*k,.66f),new(.035f,.045f,.05f)),.006f);
            d=Join(d,Chain(p,.03f,(new(.18f,.56f*k,.1f),.1f),(new(.5f,.38f*k,-.12f),.1f),(new(.6f,.14f*k,-.06f),.09f)),.03f);for(int j=0;j<3;j++)d=Bite(d,Rod(p,new(.68f,.1f*k+.045f*k*j,-.14f),new(.66f,.1f*k+.045f*k*j,-.02f),.012f,.012f),.006f);}
        d=Join(d,Egg(p,new(.4f,0,.52f),new(.13f,.15f,.11f)),.03f);d=Join(d,Egg(p,new(.52f,0,.57f),new(.045f,.07f,.045f)),.008f);d=Bite(d,Rod(p,new(.53f,-.07f,.47f),new(.53f,.07f,.47f),.012f,.012f),.006f);
        d=Join(d,Hoop(p,new(0,0,-.55f),SZ,.55f,.045f),.02f);return Bite(d,Hoop(p,default,SZ,.625f,.022f),.01f);
    }
    static float TimNestTop(Vector3 p){float r=new Vector2(p.X,p.Y).Length();return MathF.Max(MathF.Max(TimNest(p),-p.Z),-MathF.Max((r-TimNestR(p.Z)+.09f)*.8f,p.Z-.8f));}
    static float TimNestLow(Vector3 p){float r=new Vector2(p.X,p.Y).Length();return MathF.Max(MathF.Max(TimNest(p),p.Z),-MathF.Max((r-TimNestR(p.Z)+.09f)*.8f,-p.Z-.5f));}
    static Color TimNestPaint(Vector3 p)
    {
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);bool eye=p.X>.34f&&MathF.Abs(MathF.Abs(p.Y)-.15f)<.06f&&MathF.Abs(p.Z-.66f)<.065f;bool inside=r<TimNestR(p.Z)-.05f;bool muzzle=p.X>.3f&&new Vector2(p.Y/.19f,(p.Z-.52f)/.14f).Length()<1;bool belly=p.X>.3f&&new Vector2(p.Y/.34f,(p.Z+.2f)/.34f).Length()<1;bool star=belly&&MathF.Cos(MathF.Atan2(p.Z+.2f,p.Y)*5)>.35f&&new Vector2(p.Y,p.Z+.2f).Length()<.2f;bool band=p.Z is >-.45f and <-.34f&&MathF.Sin(a*14)>0;
        return new(eye?0:inside?.55f:star?.8f:0,muzzle||belly||band||inside?.95f:0,eye?1:p.X>.5f&&MathF.Abs(p.Z-.57f)<.05f?.9f:MathF.Abs(p.Z)<.04f?.6f:0);
    }
    static float TimBuckler(Vector3 p){float r=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float bow=.1f-.24f*r*r;float d=MathF.Max(MathF.Abs(p.X-bow)-.05f,r-.5f);d=Join(d,Hoop(p,new(.04f,0,0),SX,.5f,.055f),.02f);d=Join(d,Egg(p,new(.13f,0,-.07f),new(.07f,.17f,.13f)),.015f);foreach(float y in new[]{-.2f,-.07f,.07f,.2f})d=Join(d,Egg(p,new(.12f,y,.13f+.1f*MathF.Cos(y*7)),new(.06f,.05f,.065f)),.012f);return d*.8f;}
    float NestingBears(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,open=.5f;
        var f=WakeRoom(c,2.04f);var s=TimberStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*2.7f;var look=(fh+foes*.1f).Normalized();
        RotSkin[] coats=[Timbered(new("1c5456"),TimBirch,TimHoney,.5f,2.6f,.05f),Timbered(new("8a3018"),TimBirch,TimHoney,.5f,2.6f,.05f),Timbered(new("4c5a1e"),TimBirch,TimHoney,.5f,2.6f,.05f),Timbered(new("2c3568"),TimBirch,TimHoney,.5f,2.6f,.05f)];
        Func<ArrayMesh> top=()=>Of("timber nest top",TimNestTop,new(-.76f,-.76f,-.08f),new(.76f,.76f,1.14f),.0305f,TimNestPaint),low=()=>Of("timber nest low",TimNestLow,new(-.76f,-.76f,-.74f),new(.82f,.76f,.08f),.0305f,TimNestPaint);
        const float big=1.45f;float Up(float t)=>-2.6f*(1-Ease(t,.03f,.22f))-2.6f*Ease(t,1.72f,1.94f);float Wob(float t)=>.12f*MathF.Sin((t-.24f)*22)*MathF.Exp(-7*MathF.Max(0,t-.24f))*(t>.24f?1:0)+.05f*MathF.Sin(t*60)*Near(MathF.Abs(t-open+.06f),.1f);
        Vector3 Base(float t)=>seat+SZ*(.62f*big+Up(t));
        // The big one opens at the waist. Its top hangs in the air, tipped back like a hat.
        float Lid(float t)=>Ease(t,open-.03f,open+.16f)*(1-Ease(t,1.24f,1.44f));
        Flesh(f,null,"Great bear, lower half",low,coats[0],.03f,1.96f,t=>Put(Base(t),new Basis(fh,Wob(t))*Stand(look,SZ),big),.04f,.12f);
        Flesh(f,null,"Great bear, upper half",top,coats[0],.03f,1.96f,t=>Put(Base(t)+SZ*(1.25f*Lid(t))-foes*(.2f*Lid(t)),new Basis(fh,Wob(t)+.45f*Lid(t)*(foes.Dot(x)>0?1:-1))*Stand(look,SZ)*new Basis(SZ,Lid(t)*.4f*MathF.Sin(t*7)),big),.04f,.12f,(q,t)=>q.SetShaderParameter("ember",.3f+.8f*Lid(t)));
        TurfKick(f,seat,.1f,9,1.2f);Pop(f.Light("Bear opens",seat+SZ*(big*.8f)+face*.6f,3.2f,TimPale,Surface.Starburst,.95f),open-.02f,.18f);HcLamp(f.Hub("Nest lamp",seat+fh*1.2f+SZ),c,TimHoney,5,.7f,open-.05f,1.5f);
        for(int j=0;j<c.Marks.Length;j++){
            int jj=j,m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};float go=open+.05f+.1f*j,land=hit-.02f*(c.Marks.Length-1-j);var spot=foot+foes*1.15f+fh*.45f;float grown=.78f;var from=seat+SZ*(.7f*big);var coat=coats[1+j%3];
            // Out jumps a smaller one for each friend, hops across and stands guard in front of it.
            Vector3 At(float t){float u=Math.Clamp((t-go)/(land-go),0,1);float half=u<.5f?u*2:u*2-1;var mark=from.Lerp(spot+SZ*(.62f*grown),u);return mark+SZ*((u<.5f?1.0f:.75f)*Crest(half)*(u<1?1:0)-(u is >0 and <1?.12f*u:0))-SZ*(1.6f*Ease(t,1.74f-.02f*jj,1.94f));}
            float Sz(float t)=>.42f+(grown-.42f)*Ease(t,go,land);float Squash(float t)=>1-.18f*Crest((t-land)/.2f)+.1f*Crest((t-go)/.2f);
            Transform3D Pose(float t){float u=Math.Clamp((t-go)/(land-go),0,1);float lean=.3f*MathF.Sin(u*MathF.Tau);float q=Squash(t);var guard=(fh*.75f+foes*.65f).Normalized();return new(new Basis(fh,lean)*Stand(look.Lerp(guard,u).Normalized(),SZ)*Basis.FromScale(new Vector3(2-q,2-q,q)*Sz(t)),At(t)-SZ*(.62f*Sz(t)*(1-q)));}
            Flesh(f,null,"Small bear, lower half",low,coat,go,1.96f,Pose,.02f,.12f);Flesh(f,null,"Small bear, upper half",top,coat,go,1.96f,Pose,.02f,.12f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Near(MathF.Abs(t-hit),.25f)));
            TurfKick(f,spot,land,4,.4f);Pop(f.Light("Bear stands guard",spot+SZ*.7f+face*.5f,2.6f,TimPale,Surface.Starburst,.95f),land-.01f,.17f);Brief(f.Floor("Guarded ground",foot+SZ*.06f,3.2f,TimHoney,Surface.Wave,.9f),hit,.4f,.12f);
            if(s.Improved){float at=1.26f+.03f*j;Flesh(f,null,"Small bear's shield",()=>Of("timber buckler",TimBuckler,new(-.24f,-.66f,-.66f),new(.3f,.66f,.66f),.0265f,p=>{bool paw=p.X>.1f&&new Vector2(p.Y,p.Z).Length()<.3f;float r=new Vector2(p.Y,p.Z).Length();return new(paw?.9f:0,r>.44f?.9f:MathF.Abs(Frac(p.Y*4+.5f)-.5f)<.06f?0:.0f,MathF.Abs(Frac(p.Y*4+.5f)-.5f)<.07f&&r<.44f?.7f:0);}),Timbered(TimPine,TimTeal,TimSpirit,.6f,2f,.12f),at-.06f,1.96f,t=>{var o=Pose(t);var b=o.Basis.Orthonormalized();float g=Ease(t,at-.06f,at+.06f);return Put(o.Origin+b*new Vector3(.82f*grown,0,-.1f*grown)+SZ*(.8f*(1-g)),b,.95f*grown*g+.05f);},.03f,.12f);}
        }
        return 0;
    }

    // ── Spirit of the Claw · the rubbing tree ────────────────────────────────
    static float TimSnag(Vector3 p)
    {
        // A dead pine that every bear of the clan has used. The side towards +X is scraped to the pale wood and scored.
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float wide=.42f-.07f*p.Z+.34f*MathF.Exp(-p.Z*4)*(1+.45f*MathF.Sin(a*5+1));float jag=2.62f+.32f*MathF.Sin(a*3+.6f)+.16f*MathF.Sin(a*7);bool bare=MathF.Cos(a)>.35f&&p.Z>.55f;float bark=.045f*MathF.Abs(MathF.Sin(a*6+1.5f*MathF.Sin(p.Z*3)))+.02f*MathF.Sin(p.Z*11+a*2);
        float peel=Ease(MathF.Cos(a),.25f,.5f)*Ease(p.Z,.5f,.75f)*(1-Ease(p.Z,2.3f,2.5f));float d=MathF.Max(r-wide-bark*(1-peel)+.055f*peel,MathF.Max(p.Z-jag,-p.Z-.12f))*.8f;_=bare;
        d=Join(d,Chain(p,.03f,(new(-.05f,.3f,1.9f),.1f),(new(-.1f,.72f,2.15f),.06f),(new(-.02f,.98f,2.5f),.02f)),.05f);d=Join(d,Chain(p,.03f,(new(-.05f,-.28f,1.45f),.09f),(new(-.1f,-.68f,1.62f),.045f),(new(-.16f,-.8f,1.5f),.015f)),.05f);
        foreach(float y in new[]{-.21f,-.07f,.07f,.21f})d=Bite(d,Chain(p,.02f,(new(.42f,y+.06f,2.15f),.012f),(new(.4f,y+.02f,1.6f),.045f),(new(.47f,y-.05f,.85f),.012f)),.015f);return d;
    }
    static float TimGhostPaw(Vector3 p)
    {
        // A great forepaw, the arm out along -X, the palm down, -Z, and five hooked claws forward.
        float fur=.03f*MathF.Sin(p.X*13+3*MathF.Sin(p.Y*7))*MathF.Sin(MathF.Atan2(p.Z,p.Y)*7);float d=Chain(p,.12f,(new(-1.5f,0,.42f),.1f),(new(-1.0f,0,.24f),.26f),(new(-.4f,0,.06f),.27f))+fur*1.3f;d=Join(d,Egg(p,new(.02f,0,0),new(.42f,.44f,.22f))+fur*.6f,.1f);
        for(int j=-2;j<3;j++){float y=.225f*j,xx=.46f-.06f*j*j;d=Join(d,Chain(p,.03f,(new(.05f,y*.7f,0),.13f),(new(xx-.08f,y*.95f,.05f),.11f),(new(xx+.06f,y,-.01f),.105f)),.03f);d=Join(d,Chain(p,.01f,(new(xx+.12f,y,.02f),.06f),(new(xx+.42f,y*1.08f,.03f),.05f),(new(xx+.66f,y*1.14f,-.17f),.01f)),.01f);d=Join(d,Egg(p,new(xx,y,-.13f),new(.07f,.055f,.04f)),.01f);}return Join(d,Egg(p,new(.02f,0,-.2f),new(.2f,.27f,.06f)),.02f);
    }
    static float TimShaving(Vector3 p)
    {
        // A curl of bark that has set hard into a hooked claw, out along +X and down.
        float u=Math.Clamp(p.X/1.0f,0,1);float z=p.Z-.32f*MathF.Sin(u*MathF.PI*.9f);float w=.15f*(1-u*u)+.008f;float d=MathF.Max(MathF.Abs(p.Y)-w,MathF.Abs(z+.7f*p.Y*p.Y)-.045f*(1-.6f*u));d=MathF.Max(d,MathF.Max(-p.X,p.X-1.02f))*.6f;return Join(d,Hoop(p,new(.0f,0,.0f),SY,.09f,.035f),.02f);
    }
    float RubbingTree(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;float[] rake=[.46f,.74f,hit];
        var f=WakeRoom(c,2.04f);var s=TimberStudy!;int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*2.9f;
        var snag=Timbered(TimBark,new("b08a56"),TimHoney,.4f,2.4f,.06f);var ghost=Timbered(TimNight.Lightened(.06f),new("5c8aa4"),TimSpirit,.55f,1.8f,.04f);var curl=Timbered(new("c08a48"),TimBark,TimHoney,.5f,2.0f,.14f);
        const float size=1.0f;var look=fh;var set=Stand(look,SZ);float Up(float t)=>-3.1f*(1-Ease(t,.03f,.24f))-3.1f*Ease(t,1.7f,1.92f);float Jar(float t)=>rake.Sum(b=>t<b-.08f?0:MathF.Exp(-11*MathF.Max(0,t-b))*MathF.Sin((t-b)*48))*.03f;
        Flesh(f,null,"Rubbing tree",()=>Of("timber snag",TimSnag,new(-.86f,-1.06f,-.2f),new(.92f,1.14f,3.2f),.0435f,p=>{float a=MathF.Atan2(p.Y,p.X);bool peel=MathF.Cos(a)>.38f&&p.Z is >.62f and <2.42f&&MathF.Abs(p.Y)<.4f;bool cut=peel&&new[]{-.21f,-.07f,.07f,.21f}.Any(y=>MathF.Abs(p.Y-y-.02f-.06f*(p.Z-1.5f))<.032f)&&p.Z is >.9f and <2.15f;return new(cut?.9f:0,peel?.95f:p.Z>2.45f?.7f:0,!peel&&MathF.Abs(MathF.Sin(a*6+1.5f*MathF.Sin(p.Z*3)))<.3f?.8f:0);}),snag,.03f,1.94f,t=>Put(seat+SZ*Up(t),new Basis(fh,Jar(t))*set,size),.05f,.12f,(q,t)=>q.SetShaderParameter("ember",.15f+.55f*Ease(t,rake[0]-.05f,rake[0]+.05f)+.6f*Ease(t,.98f,hit)*(1-Ease(t,1.3f,1.6f))));TurfKick(f,seat,.09f,8,.9f);
        // The old bear's paw comes out of the air and rakes the wood three times.
        Vector3 Paw(float t){var hi=seat+fh*1.05f+SZ*3.35f;var lo=seat+fh*1.1f+SZ*1.85f;for(int j=0;j<3;j++){float b=rake[j],a=j==0?.14f:rake[j-1]+.02f;if(t<=b){float up=Ease(t,a,b-.1f),dn=MathF.Pow(Math.Clamp((t-b+.09f)/.09f,0,1),1.4f);var shift=x*(.12f*(j-1));return (j==0?hi+SZ*.7f:lo).Lerp(hi+shift+fh*.25f*(1-dn),up).Lerp(lo+shift,dn);}}return lo.Lerp(hi+SZ*.5f+fh*.4f,Ease(t,hit+.1f,1.5f));}
        Flesh(f,null,"Old bear's paw",()=>Of("timber ghost paw",TimGhostPaw,new(-1.7f,-.78f,-.42f),new(1.24f,.78f,.74f),.0385f,p=>{bool claw=p.X>.6f-.06f*MathF.Pow(p.Y/.225f,2);float gap=MathF.Abs(Frac(p.Y/.225f+.5f)-.5f);return new(claw?.95f:0,claw?.9f:p.X is >.2f and <.45f&&gap<.2f?.35f:0,claw?0:p.X>.05f&&gap>.38f?.9f:p.X<-.9f?.5f:0);}),ghost,.14f,1.56f,t=>{float tip=0;foreach(float b in rake)tip=MathF.Max(tip,Near(MathF.Abs(t-b+.04f),.1f));var fwd=(-fh*(.12f+.45f*tip)-SZ-x*.62f).Normalized();var y=fh.Cross(fwd).Normalized();return Put(Paw(t),new Basis(fwd,y,fwd.Cross(y)),1.3f);},.12f,.2f,(q,t)=>q.SetShaderParameter("ember",.6f+.6f*rake.Max(b=>Near(MathF.Abs(t-b),.12f))));
        for(int j=0;j<3;j++){float at=rake[j];bool last=j==2;var p=seat+fh*.62f+SZ*1.5f;foreach(int k in new[]{-1,0,1}){int kk=k;float a0=at-.09f;InkStroke(f,"Claw rakes",t=>Paw(Math.Min(t,at))-fh*.25f+x*(.24f*kk)-SZ*.85f,t=>(Math.Clamp(t-.1f,a0,at-.004f),Math.Clamp(t,a0+.004f,at)),face,x,.09f,.22f,a0,at+.2f,(TimPale,TimSpirit,TimNight));}
            Pop(f.Light("Claws bite",p+face*.5f,last?3.8f:2.4f,TimPale,Surface.Starburst,.95f),at-.02f,.17f);Slivers(f,p,fh,last?1.8f:1.2f,last?12:7,new("d8b078"),at-.02f,.13f);}
        HcLamp(f.Hub("Tree lamp",seat+fh*1.5f+SZ*1.4f),c,TimHoney,5,.6f,.4f,1.6f);
        for(int j=0;j<c.Marks.Length;j++){
            int m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var from=seat+fh*.6f+SZ*1.5f;float land=hit+.26f+.03f*j;var base0=chest+foes*.7f+face*.3f;
            // Three curls of bark fly to each friend and set as a new hand of claws in front of it.
            for(int k=-1;k<2;k++){int kk=k;var rest=base0+SZ*(.36f*k);
                Vector3 Road(float t){float u=Ease(t,hit,land);return from.Lerp(rest,u)+SZ*(1.3f*Crest(u))+x*(.2f*kk*Crest(u));}
                Flesh(f,null,"Bark claw",()=>Of("timber shaving",TimShaving,new(-.18f,-.24f,-.18f),new(1.12f,.24f,.44f),.0205f,p=>new(p.X>.72f?.95f:MathF.Abs(p.Y)<.02f?.4f:0,MathF.Sin(p.X*19+p.Y*9)>.4f?.6f:0,p.Z<.02f&&p.X<.12f?.6f:0)),curl,hit,1.98f,t=>{float u=Ease(t,hit,land),swipe=Crest((t-land-.06f)/.24f);var b=Stand(foes,face)*new Basis(SZ,-.18f*kk+.0f);b*=new Basis(SX,(1-u)*11+kk);var set2=Stand(foes,SZ)*new Basis(SY,-.1f*kk);var q=b.GetRotationQuaternion().Normalized().Slerp(set2.GetRotationQuaternion().Normalized(),Ease(t,land-.1f,land+.02f)).Normalized();return Put(Road(t)+foes*(.35f*swipe)-SZ*(.2f*swipe),new Basis(q),.4f+.55f*u);},.02f,.14f,(q,t)=>q.SetShaderParameter("ember",.35f+.8f*Near(MathF.Abs(t-land),.3f)));
                InkStroke(f,"Curl flies",Road,t=>(Math.Clamp(t-.12f,hit,land-.004f),Math.Clamp(t-.02f,hit+.004f,land)),face,SZ,.05f,.16f,hit,land+.16f,TimInk);}
            Pop(f.Light("Claws set",base0+face*.4f+foes*.4f,2.6f,TimPale,Surface.Starburst,.95f),land-.01f,.17f);Heave(c,m,land,.08f,-foes,.05f,.08f,.35f);
        }
        return 0;
    }

    // ── Clan Sign · the paw stamp ────────────────────────────────────────────
    static float TimPawPads(Vector3 p,float deep)
    {
        // A bear's print, toes along +X, standing up out of Z = 0.
        float pad=MathF.Max(new Vector2((p.X+.16f)/.34f,p.Y/(.46f-.1f*p.X)).Length()-1,0)*.34f;float d=MathF.Max(MathF.Max(new Vector2((p.X+.16f)/.34f,p.Y/.48f).Length()-1,-(new Vector2((p.X+.56f)/.3f,p.Y/.22f).Length()-1)*.8f)*.34f,MathF.Abs(p.Z)-deep);_=pad;
        for(int j=-2;j<3;j++){float y=.215f*j,q=.38f-.055f*j*j;d=MathF.Min(d,MathF.Max((new Vector2((p.X-q)/.12f,(p.Y-y)/.092f).Length()-1)*.09f,MathF.Abs(p.Z)-deep));d=MathF.Min(d,MathF.Max(Rod(p with{Z=0},new(q+.2f,y*1.06f,0),new(q+.34f,y*1.12f,0),.035f,.012f),MathF.Abs(p.Z)-deep));}return d;
    }
    static float TimStamp(Vector3 p)
    {
        // A slab of trunk with the paw cut proud on its underside, and a sitting bear for a handle that looks along +X.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float d=MathF.Max(r-.86f-.03f*MathF.Abs(MathF.Sin(a*9+MathF.Sin(p.Z*9))),MathF.Abs(p.Z-.22f)-.17f);for(int j=0;j<18;j++){float b=j*MathF.Tau/18+.07f*MathF.Sin(j*5);var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);d=Join(d,Rod(p,o*.87f+SZ*.07f,o*(.89f+.02f*(j%3))+SZ*(.33f+.03f*(j%2)),.07f,.05f),.02f);}d=MathF.Min(d,TimPawPads(p,.09f));
        d=Join(d,Egg(p,new(-.06f,0,.72f),new(.34f,.36f,.4f)),.06f);d=Join(d,Egg(p,new(.06f,0,1.24f),new(.27f,.29f,.26f)),.05f);d=Join(d,Slab(p,new(.32f,0,1.16f),new(.15f,.13f,.1f),.05f),.04f);d=Join(d,Egg(p,new(.47f,0,1.22f),new(.045f,.065f,.045f)),.01f);d=Bite(d,Rod(p,new(.48f,-.1f,1.12f),new(.48f,.1f,1.12f),.014f,.014f),.006f);
        foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(0,.24f*k,1.44f),new(.06f,.1f,.1f)),.02f);d=Join(d,Egg(p,new(.27f,.12f*k,1.31f),new(.035f,.035f,.04f)),.005f);d=Join(d,Chain(p,.04f,(new(0,.32f*k,.92f),.11f),(new(.26f,.32f*k,.72f),.1f),(new(.34f,.14f*k,.6f),.09f)),.03f);d=Join(d,Chain(p,.05f,(new(0,.3f*k,.5f),.15f),(new(.36f,.34f*k,.48f),.12f),(new(.46f,.36f*k,.62f),.09f)),.04f);}
        return d;
    }
    static float TimTray(Vector3 p){float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float wall=.98f+.02f*MathF.Sin(a*3);float d=MathF.Max(MathF.Abs(r-wall)-.05f,MathF.Abs(p.Z-.12f)-.14f-.02f*MathF.Sin(a*5));d=Join(d,MathF.Max(r-.98f,MathF.Abs(p.Z+.0f)-.03f),.03f);for(int j=0;j<14;j++){float b=j*MathF.Tau/14;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);d=Join(d,Rod(p,o*1.0f+SZ*.27f,o*1.07f+SZ*.1f,.028f,.028f),.01f);}return d;}
    float PawStamp(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,dip=.5f;
        var f=WakeRoom(c,2.04f);var s=TimberStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Aggregate(Vector3.Zero,(u,m)=>u+(HcFoot(c,m)with{Z=0}))/c.Marks.Length;var home=HcFoot(c,c.Who.Id)with{Z=0};var way=(mid-home).Normalized();var goal=mid+fh*.75f;var tray=goal-way*3.0f+fh*.2f;
        var wood=Timbered(TimPine,TimBark,new("ff6a2a"),.45f,2.2f,.12f);var birch=Timbered(TimBirch,TimBark,TimHoney,.3f,1.8f,.06f);var paint=Timbered(new("8a2a12"),new("c8501c"),new("ff8a3a"),.55f,1.1f,.22f);
        const float size=1.42f;var toes=(-fh).Normalized();var set=Stand(fh,SZ);
        // A birch tray of red ochre, and the clan's stamp that comes down into it.
        Flesh(f,null,"Ochre tray",()=>Of("timber tray",TimTray,new(-1.18f,-1.18f,-.12f),new(1.18f,1.18f,.4f),.0365f,p=>{float a=MathF.Atan2(p.Y,p.X);return new(0,MathF.Sin(a*31+p.Z*5)>.7f||p.Z>.25f?.8f:0,0);}),birch,.03f,1.3f,t=>Put(tray+SZ*(.04f-.8f*(1-Ease(t,.03f,.16f))-.8f*Ease(t,1.06f,1.26f)),set,size*.92f),.04f,.1f);
        Flesh(f,null,"Ochre",()=>Of("timber ochre",p=>{float r=new Vector2(p.X,p.Y).Length();return MathF.Max(MathF.Abs(p.Z-.025f*MathF.Sin(r*16)-.02f*MathF.Sin(p.X*7)*MathF.Sin(p.Y*6))-.05f,r-.93f)*.7f;},new(-1.06f,-1.06f,-.18f),new(1.06f,1.06f,.18f),.0385f,p=>new(MathF.Sin(new Vector2(p.X,p.Y).Length()*16)>.5f?.5f:0,MathF.Sin(p.X*8+p.Y*5)>.2f?.7f:0,0)),paint,.04f,1.28f,t=>Put(tray+SZ*(.2f-.8f*(1-Ease(t,.03f,.16f))-.8f*Ease(t,1.06f,1.26f)+.04f*Tug(t,dip,.25f)),new Basis(SZ,t),size*.92f),.04f,.1f);
        Vector3 At(float t){var over=tray+SZ*2.3f;if(t<dip)return Track(t,(.06f,over+SZ*1.2f,over,1),(.34f,over,over,1),(dip,tray+SZ*.3f,over,1.7f));var high=goal+SZ*3.0f;return t<hit?Track(t,(dip,tray+SZ*.3f,default,1),(.6f,tray+SZ*.45f,tray+SZ*.4f,1),(.92f,high,tray.Lerp(high,.5f)+SZ*2.0f,1.1f),(hit,goal+SZ*.06f,high,2.1f)):Track(t,(hit,goal+SZ*.06f,default,1),(1.34f,goal+SZ*.06f,default,1),(1.56f,goal+SZ*2.6f-way*1.2f,goal+SZ*1.5f,1.2f),(1.9f,goal+SZ*3.6f-way*2.2f,goal+SZ*3.2f-way*1.8f,1));}
        bool Wet(float t)=>t>dip;float Press(float t)=>MathF.Max(Tug(t,dip,.18f),1.2f*Tug(t,hit,.24f));
        Flesh(f,null,"Clan stamp",()=>Of("timber stamp",TimStamp,new(-1.08f,-1.08f,-.2f),new(1.08f,1.08f,1.66f),.0405f,p=>{float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();bool eye=p.X>.22f&&MathF.Abs(MathF.Abs(p.Y)-.12f)<.05f&&MathF.Abs(p.Z-1.31f)<.055f;return new(eye?.9f:p.Z<.03f?.8f:0,r>.82f&&p.Z<.42f?(MathF.Sin(a*18)>.2f?.9f:.35f):p.Z>1.35f&&MathF.Abs(p.Y)>.17f?.6f:0,p.X>.42f&&p.Z>1.17f?.9f:0);}),wood,.05f,1.92f,t=>{float tilt=.25f*Crest((t-.62f)/.36f)+.3f*Ease(t,1.4f,1.8f);float q=Press(t);return new(new Basis(way.Cross(SZ).Normalized(),-tilt)*set*Basis.FromScale(new Vector3(1+.07f*q,1+.07f*q,1-.12f*q)*size*(.5f+.5f*Ease(t,.05f,.26f))),At(t));},.08f,.18f,(q,t)=>q.SetShaderParameter("ember",Wet(t)?.55f+.4f*Near(MathF.Abs(t-hit),.2f):.15f));
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Stamp falls",t=>At(t)+x*(.95f*k)+SZ*.7f,t=>(Math.Clamp(t-.08f,.93f,hit-.004f),Math.Clamp(t-.01f,.934f,hit)),face,x,.12f,.2f,.93f,hit+.18f,(TimPale,new("ff9a4a"),new("4a1408")));
        Pop(f.Light("Stamp dips",tray+SZ*.6f+face*.5f,2.4f,new("ffb27a"),Surface.Starburst,.9f),dip-.01f,.16f);Spatter(f,tray+SZ*.4f,SZ,7,dip,.8f,new("ff7a3a"),new("8a2a12"));
        // It lands. The clan's paw stays on the ground, wet and burning.
        Pop(f.Light("Stamp lands",goal+SZ*.9f+face*1.0f,5.0f,TimPale,Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Stamp ring",goal+SZ*.05f,7f,new("ff9a4a"),Surface.Wave,1),hit,.45f,.2f);Spatter(f,goal+SZ*.2f,SZ,14,hit,1.7f,new("ff7a3a"),new("8a2a12"));TurfKick(f,goal,hit,12,1.8f);foreach(int k in new[]{-1,1})GraveDust(f,goal+x*(1.1f*k),hit,.8f,new("ffb27a"));HcLamp(f.Hub("Print lamp",goal+SZ*1.2f+fh*.6f),c,new("ff8a3a"),5,.7f,hit-.02f,1.9f);
        Flesh(f,null,"Clan's paw",()=>Of("timber print",p=>TimPawPads(p,.045f)-.012f,new(-.66f,-.68f,-.12f),new(.86f,.68f,.12f),.0205f,p=>new(p.Z>.02f?.45f:.15f,MathF.Sin(p.X*15+p.Y*11)>.5f?.6f:0,p.Z<.01f?.7f:0)),paint,hit,2.0f,t=>new(Stand(-toes,SZ)*new Basis(SZ,MathF.PI)*Basis.FromScale(new Vector3(1.25f,1,.7f)*size*1.45f),goal+SZ*.1f-fh*.1f),.01f,.14f,(q,t)=>q.SetShaderParameter("ember",.5f+.9f*Near(MathF.Abs(t-hit),.2f)+.7f*Near(MathF.Abs(t-1.5f),.16f)));
        foreach(int m in c.Marks){var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var off=(foot-goal).Normalized();HcBurst(c,HcWorld(m),hit,4.4f,8);Pop(f.Light("Ochre lands",chest+face*.5f,2.8f,TimPale,Surface.Starburst,.95f),hit+.01f,.17f);Spatter(f,chest-off*.2f,off,6,hit+.03f,.7f,new("ff7a3a"),new("8a2a12"));Heave(c,m,hit,.34f,off,.3f,.15f,.6f);
            }
        return 0;
    }

    // ── Rolling Beat · the fish drum ─────────────────────────────────────────
    static float TimFish(Vector3 p)
    {
        // A whole trunk hollowed and cut as a salmon, nose along +X, with the slit for the sound along its back.
        float u=Math.Clamp((p.X+1.5f)/2.9f,0,1);float tall=.12f+.5f*MathF.Pow(MathF.Sin(MathF.Pow(u,.85f)*MathF.PI*.93f+.1f),.8f);var q=new Vector2(p.Y/.78f,p.Z);float r=q.Length();float d=MathF.Max(r-tall,MathF.Max(p.X-1.4f,-1.5f-p.X))*.75f;
        // Scales in staggered rows.
        float a=MathF.Atan2(p.Z,p.Y);float row=(p.X+1.2f)/.17f;int n=(int)MathF.Floor(row);float sx=Frac(row),sa=Frac(a/MathF.Tau*14+(n&1)*.5f)-.5f;if(p.X is >-1.15f and <.62f&&MathF.Abs(a-MathF.PI/2)>.35f)d-=.045f*Math.Clamp(1-MathF.Abs(sx+1.6f*sa*sa-.6f)*2.2f,0,1);
        d=Join(d,Chain(p,.04f,(new(1.22f,0,.14f),.14f),(new(1.56f,0,.12f),.1f),(new(1.7f,0,-.04f),.05f)),.06f);d=Join(d,Chain(p,.04f,(new(1.1f,0,-.18f),.13f),(new(1.5f,0,-.2f),.075f),(new(1.62f,0,-.08f),.03f)),.04f);d=Bite(d,Slab(p,new(1.4f,0,-.05f),new(.3f,.3f,.045f),.03f),.02f);
        foreach(int k in new[]{-1,1}){d=Bite(d,Hoop(p,new(1.02f,.3f*k,.16f),SY,.11f,.03f),.01f);d=Join(d,Egg(p,new(1.02f,.3f*k,.16f),new(.075f,.06f,.075f)),.006f);d=Bite(d,Chain(p,.01f,(new(.72f,.2f*k,.48f),.02f),(new(.62f,.44f*k,0),.03f),(new(.74f,.24f*k,-.46f),.02f)),.012f);d=Join(d,MathF.Max(MathF.Abs(p.Y-.46f*k-.22f*(.5f-p.X)*k)-.035f,new Vector2((p.X-.22f)/.3f,(p.Z+.28f)/.15f).Length()*.2f-.2f),.03f);}
        // Tail and back fin.
        d=MathF.Min(d,MathF.Max(MathF.Abs(p.Y)-.06f,MathF.Max(MathF.Max(MathF.Abs(p.Z)-.16f-.75f*(-1.35f-p.X),p.X+1.33f),-(p.X+1.98f-.42f*(1-MathF.Abs(p.Z)/.5f)))*.8f));
        d=MathF.Max(d,-MathF.Max(new Vector2(p.Y/.7f,p.Z).Length()-tall+.13f,MathF.Abs(p.X+.2f)-.8f));d=Bite(d,Slab(p,new(-.15f,0,.6f),new(.68f,.05f,.4f),.03f),.015f);foreach(int e in new[]{-1,1})d=Bite(d,Slab(p,new(-.15f+.68f*e,0,.6f),new(.05f,.17f,.4f),.03f),.015f);return d;
    }
    static float TimCradle(Vector3 p){float d=9;foreach(int e in new[]{-1,1}){foreach(int k in new[]{-1,1})d=MathF.Min(d,Rod(p,new(.72f*e,.5f*k,-.1f),new(.66f*e,-.42f*k,1.06f),.085f,.06f));d=Join(d,Hoop(p,new(.68f*e,0,.56f),SX,.1f,.045f),.02f);}return Join(d,Rod(p,new(-.72f,0,.3f),new(.72f,0,.3f),.05f,.05f),.03f)+.01f*MathF.Sin(p.Z*13+p.X*5);}
    static float TimMallet(Vector3 p){float a=MathF.Atan2(p.Y,p.X);float d=Rod(p,new(0,0,-1.0f),new(0,0,.1f),.045f,.05f);d=Join(d,Egg(p,new(0,0,.2f),new(.2f,.2f,.24f))+.016f*MathF.Sin(a*9+p.Z*22),.02f);for(int j=0;j<3;j++)d=Join(d,Hoop(p,new(0,0,-.1f-.07f*j),SZ,.06f,.03f),.008f);return d;}
    float FishDrum(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;float[] beat=[.5f,.8f,1.06f,1.27f,1.44f];
        var f=WakeRoom(c,2.8f);int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Aggregate(Vector3.Zero,(u,m)=>u+(HcFoot(c,m)with{Z=0}))/c.Marks.Length;var home=HcFoot(c,self)with{Z=0};var way=(mid-home).Normalized();var far=x*(way.Dot(x)<0?-1:1);var seat=mid-way*4.5f+fh*.7f;
        var wood=Timbered(new("8a4a2a"),TimTeal,TimHoney,.45f,2.2f,.14f);var post=Timbered(TimPine,TimBark,TimHoney,.3f,2.2f,.06f);var stick=Timbered(TimBirch,TimOchre,TimHoney,.35f,1.6f,.1f);var turf=Timbered(TimEarth,new("4c6228"),TimHoney,.4f,2.2f,.03f);
        const float size=1.12f;float Up(float t)=>-2.6f*(1-Ease(t,.03f,.28f))-2.6f*Ease(t,2.3f,2.6f);float[] all=[..beat,hit];float Ring(float t)=>all.Sum(b=>t<b?0:MathF.Exp(-13*(t-b))*MathF.Cos((t-b)*52));var set=Stand(far,SZ);var hang=seat+SZ*(1.16f*size);
        Flesh(f,null,"Drum cradle",()=>Of("timber cradle",TimCradle,new(-.94f,-.72f,-.24f),new(.94f,.72f,1.22f),.0315f,p=>new(0,MathF.Sin(p.Z*9+p.X*3)>.4f?.7f:0,(MathF.Abs(p.Z-.56f)<.12f)?.5f:0)),post,.03f,2.62f,t=>Put(seat+SZ*Up(t),set,size),.05f,.14f);
        Flesh(f,null,"Fish drum",()=>Of("timber fish",TimFish,new(-2.16f,-.86f,-.78f),new(1.86f,.86f,.78f),.0405f,p=>{bool eye=new Vector2(p.X-1.02f,p.Z-.16f).Length()<.07f&&MathF.Abs(p.Y)>.24f;bool slit=MathF.Abs(p.Y)<.2f&&p.Z>.24f&&p.X is >-.95f and <.7f;return new(eye?1:slit&&p.Z<.47f?.9f:0,p.Z>.2f&&p.X<.62f||p.X<-1.3f||p.X>.72f&&p.X<.9f?.85f:0,slit?.7f:p.X>1.15f&&MathF.Abs(p.Z+.05f)<.07f?.9f:p.X is >-1.15f and <.62f&&Frac((p.X+1.2f)/.17f)<.2f?.6f:0);}),wood,.04f,2.62f,t=>new(new Basis(fh,.03f*Ring(t))*set*Basis.FromScale(new Vector3(1+.02f*Ring(t),1+.06f*Ring(t),1-.07f*Ring(t))*size),hang+SZ*(Up(t)-.05f*Ring(t))),.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.25f+1.0f*all.Max(b=>t<b?0:MathF.Exp(-6*(t-b)))));
        foreach(int e in new[]{-1,1})TurfKick(f,seat+far*(.8f*e),.1f,5,.5f);
        // Nobody holds the sticks. They take turns, faster and faster, and strike together at the end.
        for(int k=0;k<2;k++){int kk=k;float[] mine=k==0?[beat[0],beat[2],beat[4]-.17f+.0f,hit]:[beat[1],beat[3],beat[4],hit];mine=k==0?[beat[0],beat[2],beat[4],hit]:[beat[1],beat[3],hit];float sgn=k==0?-1:1;
            float Lift(float t){float prev=.2f;foreach(float b in mine){if(t<b){float span=b-prev;float up=Ease(t,prev+.03f,b-MathF.Min(.09f,span*.4f)),dn=MathF.Pow(Math.Clamp((t-b+.08f)/.08f,0,1),2);return(b==hit?1.5f:1.05f)*up*(1-dn);}prev=b;}return .7f*Ease(t,hit+.05f,hit+.4f);}
            Flesh(f,null,"Drum stick",()=>Of("timber mallet",TimMallet,new(-.28f,-.28f,-1.12f),new(.28f,.28f,.54f),.0245f,p=>new(0,p.Z>-.02f?.9f:0,p.Z is >-.3f and <-.05f?.6f:0)),stick,.18f,2.6f,t=>{float l=Lift(t);var head=hang+far*(.42f*sgn-.15f)+SZ*(.62f*size+.16f+.75f*l+Up(t))+face*.12f;var arm=(-far*(.55f*sgn)*-1-SZ*(-.35f+.9f*l)+fh*.35f).Normalized();var z=-arm;return Put(head,Stand((face-z*face.Dot(z)).Normalized(),z),1.05f);},.1f,.2f);}
        for(int j=0;j<all.Length;j++){float at=all[j];bool last=j==all.Length-1;var p=hang+SZ*.6f;Pop(f.Light("Drum beat",p+face*.5f,last?4.0f:1.9f+.15f*j,TimPale,Surface.Starburst,.95f),at-.01f,.17f);
            // Each beat goes off under the turf as a ridge. They get bigger, and the last throws the foes.
            float reach=last?4.4f:3.6f,span=last?.34f:.5f;float begin=at-(last?.24f:0);float tallness=last?1.9f:.55f+.12f*j;var dir=way;
            for(int k=-2;k<3;k++){int kk=k;float fan=k*(last?.2f:.17f);var lane=dir.Rotated(SZ,fan);float bigg=(last?.66f:.42f+.03f*j)*(1-.1f*MathF.Abs(k));float skew=.03f*MathF.Abs(k);Flesh(f,null,"Turf rolls",()=>Of("troop hump",TurfHump,new(-1.16f,-1.16f,-.2f),new(1.16f,1.16f,.7f),.0385f,p=>{float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float crack=MathF.Abs(MathF.Sin(a*2.5f+1.6f*MathF.Sin(r*4)));return new(crack<.12f&&r<.95f?.8f:0,crack>.45f&&p.Z>.22f&&MathF.Sin(p.X*9+p.Y*6)>-.3f?.8f:0,crack<.2f?.5f:0);}),turf,begin,begin+span+skew+.1f,t=>{float u=Math.Clamp((t-begin-skew)/span,0,1);float g=1.0f+reach*(1-MathF.Pow(1-u,1.25f));float up=Crest(u*.9f+.05f);return new(Stand(lane,SZ)*Basis.FromScale(new Vector3(.62f,1.05f,tallness*(.3f+.7f*up))*(bigg*(.35f+.65f*up)*(1+.16f*g*.5f))),seat+lane*g-SZ*.02f);},.03f,.1f,(q,t)=>q.SetShaderParameter("ember",.3f+.6f*(1-Ease(t,begin,begin+span))));}
            if(j%2==0||last)TurfKick(f,mid-way*(last?.3f:1.6f),at+(last?.0f:.3f),last?14:4,last?1.9f:.5f);}
        HcLamp(f.Hub("Drum lamp",seat+fh*1.3f+SZ*1.2f),c,TimHoney,5,.6f,.4f,2.1f);
        int row=0;foreach(int m in c.Marks){int q0=row++;var chest=HcChest(c,m);var foot=HcFoot(c,m)with{Z=0};HcBurst(c,HcWorld(m,up:.4f),hit,5.0f,10);Pop(f.Light("Ridge lands",chest-SZ*.3f+face*.5f,3.4f,TimPale,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,foot+SZ*.3f,SZ,1.6f,8,TimEarth.Lightened(.2f),hit,.15f);GraveDust(f,foot,hit+.02f,.8f,TimHoney);Heave(c,m,hit,.75f,way,.5f,.12f,.75f);
            }
        return 0;
    }

    // ── Shared Breath · the sleeping bear's belly ────────────────────────────
    static float TimSitter(Vector3 p)
    {
        // A carved bear that sits with its head thrown back and its mouth open, looking along +X. The belly is a piece of its own.
        float d=Egg(p,new(-.16f,0,.62f),new(.56f,.62f,.7f));d=Join(d,Egg(p,new(-.02f,0,1.5f),new(.4f,.42f,.38f)),.12f);d=Join(d,Chain(p,.05f,(new(.2f,0,1.56f),.24f),(new(.52f,0,1.78f),.17f)),.06f);d=Join(d,Egg(p,new(.62f,0,1.93f),new(.07f,.1f,.06f)),.015f);d=Join(d,Chain(p,.04f,(new(.22f,0,1.4f),.17f),(new(.56f,0,1.5f),.1f)),.05f);d=Bite(d,Egg(p,new(.56f,0,1.65f),new(.24f,.15f,.075f)),.02f);
        foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(-.2f,.34f*k,1.8f),new(.08f,.15f,.15f)),.03f);d=Bite(d,Egg(p,new(-.1f,.35f*k,1.81f),new(.06f,.085f,.085f)),.012f);d=Bite(d,Chain(p,.01f,(new(.26f,.3f*k,1.66f),.02f),(new(.34f,.22f*k,1.74f),.025f),(new(.4f,.17f*k,1.8f),.015f)),.01f);
            d=Join(d,Chain(p,.05f,(new(-.04f,.5f*k,1.12f),.17f),(new(.28f,.72f*k,.78f),.15f),(new(.56f,.62f*k,.62f),.14f)),.05f);d=Join(d,Chain(p,.06f,(new(-.05f,.4f*k,.2f),.25f),(new(.62f,.52f*k,.16f),.2f),(new(.84f,.54f*k,.34f),.17f)),.06f);for(int j=-1;j<2;j++)d=Join(d,Egg(p,new(.98f,.54f*k+.11f*j,.46f-.03f*j*j),new(.06f,.05f,.055f)),.01f);d=Join(d,Egg(p,new(.99f,.54f*k,.29f),new(.05f,.11f,.09f)),.012f);}
        d=Bite(d,Egg(p,new(.46f,0,.62f),new(.36f,.44f,.46f)),.03f);return MathF.Max(d+.01f*MathF.Sin(p.Z*23+4*MathF.Sin(p.Y*3)),-p.Z);
    }
    static float TimBellows(Vector3 p){float r=p.Length(),a=MathF.Atan2(p.Z,p.Y);float w=new Vector2(p.Y,p.Z).Length();return (Egg(p,default,new(.42f,.44f,.46f))+.05f*MathF.Sin(w*34)*Math.Clamp(p.X*4,0,1)+.0f*a*r)*.7f;}
    static float TimCup(Vector3 p)
    {
        // A stitched cup of birch bark with a carved handle. Open at the top.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float wall=.4f+.09f*p.Z;float d=MathF.Max(MathF.Abs(r-wall)-.045f,MathF.Abs(p.Z-.3f)-.4f);d=Join(d,MathF.Max(r-wall,MathF.Abs(p.Z+.07f)-.05f),.02f);d=Join(d,Hoop(p,new(0,0,.7f),SZ,.47f,.05f),.015f);d=Join(d,Hoop(p,new(0,0,-.08f),SZ,.41f,.05f),.015f);for(int j=0;j<7;j++)d=Join(d,Rod(p,new(.45f+.008f*j,-.05f+.1f*(j%2),0+.09f*j),new(.45f+.008f*j,.05f-.1f*(j%2),.07f+.09f*j),.024f,.024f),.008f);
        return Join(d,Chain(p,.03f,(new(0,.46f,.58f),.05f),(new(0,.72f,.6f),.06f),(new(0,.78f,.28f),.05f),(new(0,.44f,.1f),.05f)),.02f)+.0f*a;
    }
    float EvenCups(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=TimberStudy!;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*3.3f;var look=(fh*.9f-foes*.35f).Normalized();
        var wood=Timbered(TimPine,TimBark,new("8ff0ff"),.4f,2.4f,.1f);var belly=Timbered(new("a88a5c"),TimTeal,new("8ff0ff"),.4f,1.2f,.1f);var bark=Timbered(TimBirch,TimBark,TimHoney,.25f,1.8f,.06f);var water=Timbered(new("0f4a66"),new("2a86a0"),new("7fe4f4"),.35f,1.0f,.25f);
        const float size=1.2f;float Up(float t)=>-2.8f*(1-Ease(t,.03f,.28f))-2.8f*Ease(t,2.3f,2.6f);
        // It breathes in slowly from every cup and out again into all of them alike.
        const float draw0=.62f,draw1=1.34f;float Full(float t)=>Ease(t,draw0,draw1)*(1-Ease(t,1.5f,1.78f));var set=Stand(look,SZ);Vector3 Mouth(float t)=>seat+SZ*Up(t)+set*new Vector3(.6f,0,1.68f)*size;
        Flesh(f,null,"Breathing bear",()=>Of("timber sitter",TimSitter,new(-.86f,-.98f,-.1f),new(1.14f,.98f,2.12f),.0385f,p=>{bool mouth=p.X>.3f&&MathF.Abs(p.Z-1.65f)<.09f&&MathF.Abs(p.Y)<.16f;bool pad=p.X>.96f&&p.Z<.6f;return new(mouth?.95f:0,pad||p.Z>1.7f&&MathF.Abs(p.Y)>.26f||MathF.Sin(p.Z*23+4*MathF.Sin(p.Y*3))>.75f?.75f:0,p.X>.6f&&p.Z>1.86f?1:0);}),wood,.03f,2.62f,t=>Put(seat+SZ*Up(t),set*new Basis(SY,-.1f*Full(t)+.12f*Near(MathF.Abs(t-hit),.2f)),size),.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.25f+.9f*Full(t)));
        Flesh(f,null,"Bear's belly",()=>Of("timber bellows",TimBellows,new(-.54f,-.58f,-.6f),new(.58f,.58f,.6f),.0275f,p=>{float w=new Vector2(p.Y,p.Z).Length();return new(MathF.Sin(w*34)>.55f&&p.X>.05f?.7f:0,MathF.Sin(w*34)>.1f&&p.X>.05f?.7f:0,MathF.Sin(w*34)<-.7f?.6f:0);}),belly,.03f,2.62f,t=>{float g=.55f+.85f*Full(t);return new(set*Basis.FromScale(new Vector3(g*1.05f,.8f+.4f*Full(t),.8f+.35f*Full(t))*size),seat+SZ*Up(t)+set*new Vector3(.3f,0,.64f)*size);},.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.2f+1.2f*Full(t)));TurfKick(f,seat,.1f,9,1.0f);
        HcLamp(f.Hub("Breath lamp",seat+fh*1.3f+SZ*1.6f),c,new("8ff0ff"),5,.6f,.7f,2.2f);Pop(f.Light("Bear breathes out",seat+SZ*(1.68f*size)+fh*.9f+face*.3f,4.2f,TimPale,Surface.Starburst,1),hit-.1f,.2f);
        float[] had=[.92f,.28f,.6f];float even=.6f;
        for(int j=0;j<c.Marks.Length;j++){
            int jj=j,m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var spot=foot+foes*1.1f+fh*.5f+SZ*.32f;const float cup=.95f;float born=.2f+.06f*j;float Rise(float t)=>-1.2f*(1-Ease(t,born,born+.18f))-1.3f*Ease(t,2.34f-.03f*jj,2.56f);
            float Level(float t)=>t<1.45f?had[jj%3]*(1-Ease(t,draw0,draw1)):even*Ease(t,1.5f+.02f*jj,1.74f);
            Flesh(f,null,"Birch cup",()=>Of("timber cup",TimCup,new(-.62f,-.62f,-.24f),new(.62f,.94f,.86f),.0275f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(0,MathF.Abs(p.Z-.7f)<.06f||MathF.Abs(p.Z+.08f)<.06f||p.X>.44f&&MathF.Abs(p.Y)<.08f?.9f:MathF.Sin(p.Z*41+3*MathF.Sin(MathF.Atan2(p.Y,p.X)*3))>.9f?.8f:0,r<.36f&&p.Z>0?.5f:0);}),bark,born,2.6f,t=>Put(spot+SZ*Rise(t),set*new Basis(SZ,.3f*jj-.3f),cup),.04f,.14f);
            // The water stands up out of the cup so that its height can be read.
            Flesh(f,null,"Life in the cup",()=>Of("timber life",p=>{float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);return MathF.Max(r-.36f+.02f*MathF.Sin(a*4+p.Z*9),MathF.Abs(p.Z-.5f)-.5f+.04f*MathF.Sin(p.X*9)*MathF.Sin(p.Y*8))*.8f;},new(-.46f,-.46f,-.12f),new(.46f,.46f,1.14f),.0295f,p=>new(p.Z>.9f&&new Vector2(p.X,p.Y).Length()>.2f?.8f:MathF.Sin(p.Z*13+MathF.Atan2(p.Y,p.X)*3)>.6f?.5f:0,p.Z>.8f?.9f:0,0)),water,born+.06f,2.56f,t=>new(set*new Basis(SZ,t*2)*Basis.FromScale(new Vector3(1,1,.06f+1.55f*Level(t))*cup),spot+SZ*Rise(t)),.06f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.35f*Near(MathF.Abs(t-1.74f),.3f)));
            foreach(int w in new[]{-1,1}){Vector3 lip=spot+SZ*.85f;Vector3 Bend(float u,float lift)=>SZ*(lift*Crest(u))+face*(.12f*w*MathF.Sin(u*9))+SZ*(.1f*w*MathF.Sin(u*11));
                InkStroke(f,"Breath drawn",t=>{float u=Math.Clamp((t-draw0-.04f*jj)/.56f,0,1);return lip.Lerp(Mouth(1),u)+Bend(u,1.0f);},t=>(Math.Clamp(t-.22f,draw0+.04f*jj,draw0+.04f*jj+.556f),Math.Clamp(t,draw0+.04f*jj+.004f,draw0+.04f*jj+.56f)),face,SZ,.11f,.2f,draw0+.04f*jj,draw1+.2f,(new("e8feff"),new("7fe4f4"),new("124a5c")));
                InkStroke(f,"Breath given",t=>{float u=Math.Clamp((t-1.46f)/.2f,0,1);return Mouth(1.5f).Lerp(lip,u)+Bend(u,.9f);},t=>(Math.Clamp(t-.1f,1.46f,1.656f),Math.Clamp(t,1.464f,1.66f)),face,SZ,.14f,.22f,1.46f,1.9f,(new("f4ffff"),new("9ff2ff"),new("124a5c")));}
            Fume(f,null,"Warm breath",PuffRing,(new("2f8ea4"),new("c8f8ff"),TimPale),.7f,1.5f,2.0f,t=>{float u=Ease(t,1.5f,1.72f);return Put(Mouth(1.5f).Lerp(chest,u)+SZ*(.7f*Crest(u)),HcTurnTo(SZ,(chest-Mouth(1.5f)).Normalized()),.4f+.55f*u);},null,new Vector2(6,1.6f));
            Pop(f.Light("Breath lands",chest+face*.6f,2.9f,new("c8fbff"),Surface.Starburst,.95f),1.66f,.18f);Brief(f.Floor("Even ring",foot+SZ*.06f,3.2f,new("8ff0ff"),Surface.Wave,.9f),1.66f,.42f,.12f);
        }
        return 0;
    }

    // ── Totem Wall · the beasts that fit ─────────────────────────────────────
    static float TimBeast(Vector3 p,int kind)
    {
        // A thick plank, 1.1 wide and 2.1 tall, cut on its front, +X, as one of three beasts. A tongue on its right side, +Y, and a socket on its left.
        float top=2.0f+(kind==1?.06f:.1f)*MathF.Cos(p.Y*2.6f);float d=MathF.Max(Slab(p,new(0,0,.95f),new(.13f,.55f,1.15f),.05f),p.Z-top);d=MathF.Max(d,-p.Z);
        if(kind<2)d=Join(d,Join(Slab(p,new(0,.62f,.85f),new(.12f,.14f,.11f),.03f),Egg(p,new(0,.76f,.85f),new(.12f,.13f,.2f)),.03f),.02f);if(kind>0)d=Bite(d,Join(Slab(p,new(0,-.48f,.85f),new(.3f,.14f,.13f),.03f),Egg(p,new(0,-.34f,.85f),new(.3f,.15f,.22f)),.03f),.012f);
        if(kind==0){d=Join(d,Slab(p,new(.2f,0,1.3f),new(.16f,.34f,.3f),.12f),.06f);d=Join(d,Slab(p,new(.42f,0,1.14f),new(.16f,.18f,.12f),.06f),.04f);d=Join(d,Egg(p,new(.59f,0,1.22f),new(.05f,.09f,.055f)),.01f);d=Bite(d,Slab(p,new(.45f,0,1.09f),new(.17f,.22f,.022f),.01f),.01f);foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.12f,.36f*k,1.76f),new(.1f,.15f,.17f)),.03f);d=Bite(d,Egg(p,new(.22f,.36f*k,1.76f),new(.06f,.08f,.1f)),.01f);d=Bite(d,Egg(p,new(.38f,.18f*k,1.42f),new(.07f,.08f,.055f)),.012f);d=Join(d,Chain(p,.03f,(new(.14f,.42f*k,.72f),.12f),(new(.28f,.22f*k,.5f),.12f)),.03f);foreach(int j in new[]{-1,0,1})d=Join(d,Rod(p,new(.36f,.22f*k+.075f*j,.46f),new(.4f,.22f*k+.085f*j,.32f),.032f,.008f),.01f);}}
        else if(kind==1){foreach(int k in new[]{-1,1}){d=Join(d,Hoop(p,new(.16f,.25f*k,1.5f),SX,.2f,.05f),.02f);d=Join(d,Egg(p,new(.18f,.25f*k,1.5f),new(.09f,.1f,.1f)),.01f);d=Join(d,Chain(p,.03f,(new(.16f,.08f*k,1.72f),.06f),(new(.18f,.36f*k,1.86f),.07f),(new(.12f,.5f*k,2.06f),.02f)),.03f);d=Join(d,Slab(p,new(.12f,.4f*k,.72f),new(.09f,.11f,.42f),.06f),.03f);for(int j=0;j<3;j++)d=Bite(d,Rod(p,new(.22f,.32f*k,.98f-.2f*j),new(.22f,.48f*k,.88f-.2f*j),.018f,.018f),.01f);foreach(int j in new[]{-1,0,1})d=Join(d,Rod(p,new(.18f,.14f*k+.05f*j,.2f),new(.24f,.14f*k+.06f*j,.06f),.03f,.012f),.01f);}d=Join(d,Chain(p,.02f,(new(.18f,0,1.46f),.075f),(new(.32f,0,1.34f),.05f),(new(.28f,0,1.2f),.01f)),.02f);for(int j=0;j<4;j++)for(int i=-1;i<2;i++)d=Join(d,Egg(p,new(.14f,.15f*i+(j%2)*.07f-.035f,1.02f-.17f*j),new(.045f,.075f,.085f)),.01f);}
        else{d=Join(d,Slab(p,new(.17f,0,1.42f),new(.13f,.32f,.24f),.1f),.05f);d=Join(d,Chain(p,.04f,(new(.24f,0,1.36f),.15f),(new(.5f,0,1.2f),.1f)),.04f);d=Join(d,Egg(p,new(.6f,0,1.25f),new(.05f,.075f,.05f)),.01f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.02f,(new(.12f,.22f*k,1.64f),.12f),(new(.12f,.32f*k,1.94f),.06f),(new(.12f,.36f*k,2.08f),.015f)),.03f);d=Bite(d,Rod(p,new(.33f,.12f*k,1.47f),new(.3f,.24f*k,1.54f),.035f,.02f),.01f);foreach(int j in new[]{0,1})d=Join(d,Rod(p,new(.44f-.1f*j,.1f*k,1.17f),new(.45f-.1f*j,.11f*k,1.04f),.03f,.008f),.008f);}for(int j=0;j<5;j++)foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.01f,(new(.14f,.03f*k,.98f-.17f*j),.045f),(new(.17f,.2f*k,.86f-.17f*j),.045f),(new(.13f,.4f*k,.9f-.17f*j),.015f)),.015f);}
        return d+.006f*MathF.Sin(p.Z*31+5*MathF.Sin(p.Y*4));
    }
    static Color TimBeastPaint(Vector3 p,int kind)
    {
        bool eye=kind==0?p.X>.3f&&new Vector2(MathF.Abs(p.Y)-.18f,p.Z-1.42f).Length()<.08f:kind==1?p.X>.17f&&new Vector2(MathF.Abs(p.Y)-.25f,p.Z-1.5f).Length()<.1f:p.X>.25f&&MathF.Abs(MathF.Abs(p.Y)-.18f)<.08f&&MathF.Abs(p.Z-1.5f)<.05f;
        bool ring=kind==1&&p.X>.13f&&new Vector2(MathF.Abs(p.Y)-.25f,p.Z-1.5f).Length()<.27f;return new(eye?1:0,ring||p.X>.2f&&p.Z>1.55f||p.X>.16f&&p.Z<1.05f&&MathF.Sin(p.Z*18)>.0f||MathF.Abs(p.Y)>.6f?.9f:0,p.X>.52f&&p.Z>1.17f?1:p.X>.13f&&p.X<.2f?.35f:0);
    }
    float BeastPanels(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;float[] rise=[.3f,.62f,.94f];
        var f=WakeRoom(c,2.8f);var s=TimberStudy!;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*3.0f;
        // The wall is seen from the side that has the faces, so it is turned a little towards the camera.
        var look=(foes*.35f+fh*.95f).Normalized();var set=Stand(look,SZ);var row=set.Column1;RotSkin[] coats=[Timbered(TimPine,TimTeal,TimHoney,.45f,2.4f,.1f),Timbered(TimPine,TimOchre,TimHoney,.45f,2.4f,.1f),Timbered(TimPine,new("4a4a8a"),TimHoney,.45f,2.4f,.1f)];
        const float size=1.16f;float Shut(float t)=>t<hit?.12f*Ease(t,1.3f,1.46f)-1.12f*0+MathF.Pow(Math.Clamp((t-1.46f)/(hit-1.46f),0,1),1.8f)*.88f:1;
        for(int j=0;j<3;j++){int jj=j;float at=rise[j];Vector3 At(float t){float gap=(j0(jj))*(1.1f+.75f*(1-Shut(t)));return seat+row*(gap*size)+SZ*(-2.7f*(1-Ease(t,at-.12f,at+.06f))+.16f*Crest((t-at-.04f)/.2f)-2.8f*Ease(t,2.32f+.03f*jj,2.6f))+look*(jj==1?.0f:.12f);}static int j0(int q)=>q-1;
            Flesh(f,null,"Beast of the wall",()=>Of("timber beast "+jj,p=>TimBeast(p,jj),new(-.24f,-.68f,-.08f),new(.76f,1.0f,2.24f),.0365f,p=>TimBeastPaint(p,jj)),coats[j],at-.12f,2.64f,t=>Put(At(t),new Basis(look,.04f*MathF.Sin((t-at)*31)*MathF.Exp(-9*MathF.Max(0,t-at))+.05f*MathF.Sin((t-hit)*44)*MathF.Exp(-11*MathF.Max(0,t-hit))*(t>hit?1:0))*set*new Basis(SZ,(1-jj)*.0f),size),.03f,.12f,(q,t)=>q.SetShaderParameter("ember",.3f+.7f*Near(MathF.Abs(t-at-.08f),.16f)+1.0f*Ease(t,hit-.02f,hit+.03f)*(1-Ease(t,1.9f,2.3f))));
            TurfKick(f,seat+row*((j-1)*1.85f*size),at-.04f,7,.8f);Pop(f.Light("Beast wakes",seat+row*((j-1)*1.85f*size)+SZ*(1.45f*size)+face*.7f,1.9f,TimPale,Surface.Starburst,.9f),at+.05f,.17f);}
        // Tongue into socket, twice, at the same moment.
        foreach(int k in new[]{-1,1}){var p=seat+row*(.55f*size*k)+SZ*(.95f*size)+face*.6f;Pop(f.Light("Joint shuts",p,3.4f,TimPale,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,p-face*.3f,SZ,1.2f,8,TimPine.Lightened(.3f),hit,.12f);foreach(int w in new[]{-1,1}){int kk=k,ww=w;InkStroke(f,"Panel slides",t=>seat+row*((kk*(1.1f+.75f*(1-Shut(t)))+.5f*kk)*size)+SZ*((1.0f+.5f*ww)*size)+face*.3f,t=>(Math.Clamp(t-.08f,1.46f,hit-.004f),Math.Clamp(t,1.464f,hit)),face,SZ,.1f,.18f,1.46f,hit+.16f,TimInk);}}
        Brief(f.Floor("Wall ring",seat+SZ*.05f,7.5f,TimHoney,Surface.Wave,1),hit,.45f,.15f);HcLamp(f.Hub("Wall lamp",seat+fh*1.6f+SZ*1.2f),c,TimHoney,5.5f,.7f,.4f,2.2f);
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);bool chosen=s.Improved&&m==s.Other;Pop(f.Light("Friend is covered",chest+face*.6f,2.5f,TimPale,Surface.Starburst,.9f),hit+.03f,.17f);Brief(f.Floor("Covered ground",foot+SZ*.06f,3.2f,TimHoney,Surface.Wave,.9f),hit+.03f,.42f,.12f);
            float lift=chosen?-1.0f:-.72f;}
        return 0;
    }

    // ── War Drum · the twist drum ────────────────────────────────────────────
    static float TimTwist(Vector3 p)
    {
        // A round two-faced drum on a stick. The faces are along +X and -X.
        float r=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float d=MathF.Max(r-.78f-.05f*MathF.Cos(p.X*5),MathF.Abs(p.X)-.3f);foreach(int k in new[]{-1,1}){d=Join(d,Hoop(p,new(.27f*k,0,0),SX,.79f,.06f),.015f);d=Bite(d,MathF.Max(r-.7f,MathF.Abs(p.X-.34f*k)-.075f),.02f);for(int j=0;j<16;j++){float b=j*MathF.Tau/16;d=Join(d,Egg(p,new(.2f*k,.84f*MathF.Cos(b),.84f*MathF.Sin(b)),new(.04f,.04f,.04f)),.01f);}
            // A bear's face in low relief on the skin.
            d=Join(d,Egg(p,new(.27f*k,0,-.12f),new(.045f,.2f,.15f)),.02f);foreach(int e in new[]{-1,1}){d=Join(d,Egg(p,new(.27f*k,.22f*e,.13f),new(.04f,.075f,.06f)),.01f);d=Join(d,Hoop(p,new(.26f*k,.36f*e,.38f),SX,.1f,.035f),.012f);}}
        d=Join(d,Chain(p,.03f,(new(0,0,-.72f),.1f),(new(0,0,-1.2f),.075f),(new(0,0,-1.9f),.09f)),.04f);foreach(int k in new[]{-1,1})d=Join(d,Hoop(p,new(0,.86f*k,0),SX,.07f,.03f),.015f);return Join(d,Egg(p,new(0,0,.9f),new(.09f,.09f,.13f)),.03f)+.0f*a;
    }
    static float TimKnob(Vector3 p){float a=MathF.Atan2(p.Y,p.X);float d=Egg(p,default,new(.24f,.24f,.24f));d=Bite(d,Hoop(p,default,SZ,.245f,.025f),.01f);d=Bite(d,Hoop(p,default,SX,.245f,.025f),.01f);return Join(d,Hoop(p,new(0,0,.26f),SY,.05f,.025f),.012f)+.008f*MathF.Sin(a*9+p.Z*20);}
    float TwistDrum(Casting c)
    {
        var s=TimberStudy!;if(s.Clean)return 0;
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hurt=.62f,hit=1.6f;float[] tap=[.92f,1.1f,1.25f,1.37f];
        var f=WakeRoom(c,2.8f);int m=s.Foe,self=c.Who.Id,friend=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var chest=HcChest(c,m);var foot=HcFoot(c,m)with{Z=0};var home=HcFoot(c,self)with{Z=0};var way=((foot-home)with{Z=0}).Normalized();var far=x*(way.Dot(x)<0?-1:1);
        // A friend's turn bar is knocked back by the foe.
        var harm=HcChest(c,friend);InkStroke(f,"Foe's blow",t=>chest.Lerp(harm,Ease(t,.42f,hurt))+SZ*(.9f*Crest(Ease(t,.42f,hurt))),t=>(Math.Clamp(t-.1f,.42f,hurt-.004f),Math.Clamp(t,.424f,hurt)),face,SZ,.13f,.2f,.42f,hurt+.16f,(new("ffe0d8"),new("ff5a4a"),new("4a1010")));Pop(f.Light("Friend is struck",harm+face*.6f,2.8f,TornSeal.Lightened(.4f),Surface.Starburst,1),hurt-.01f,.18f);Stagger(c,friend,hurt,-way,.2f,.25f,.45f);
        var wood=Timbered(new("8a3018"),new("94704a"),TimHoney,.3f,1.6f,.06f);var knob=Timbered(TimBark,TimHoney.Darkened(.2f),TimHoney,.5f,1.4f,.2f);var cord=Timbered(TimRope,TimBark,TimHoney,.3f,1.6f,.04f);
        const float size=1.12f;var seat=home+way*3.3f+fh*.3f+SZ*2.35f;float Up(float t)=>-3.4f*(1-Ease(t,.12f,.56f))-3.4f*Ease(t,2.22f,2.58f);
        // It twists one way and the other between the taps, and lets the last one go.
        float Twist(float t){if(t<.7f)return .15f*MathF.Sin(t*5);float v=0,prev=.7f;for(int j=0;j<tap.Length;j++){float sgn=j%2==0?1:-1;if(t<tap[j])return Mathf.Lerp(v,.75f*sgn,Ease(t,prev,tap[j]));v=.75f*sgn;prev=tap[j];}if(t<1.44f)return Mathf.Lerp(v,-1.15f,Ease(t,prev,1.44f));return t<1.54f?Mathf.Lerp(-1.15f,1.0f,Ease(t,1.44f,1.54f)):1.0f*(1-Ease(t,1.7f,2.1f));}
        Basis Look(float t)=>new Basis(SZ,Twist(t))*Stand(fh,(SZ+face*0).Normalized());Vector3 At(float t)=>seat+SZ*(Up(t)+.06f*MathF.Sin(t*5));
        Flesh(f,null,"Twist drum",()=>Of("timber twist",TimTwist,new(-.46f,-1.04f,-2.06f),new(.46f,1.04f,1.12f),.0385f,p=>{float r=new Vector2(p.Y,p.Z).Length();bool skin=r<.72f&&p.Z>-.72f;bool mark=skin&&(new Vector2(p.Y/.2f,(p.Z+.12f)/.15f).Length()<1||new Vector2((MathF.Abs(p.Y)-.22f)/.075f,(p.Z-.13f)/.06f).Length()<1.1f||MathF.Abs(new Vector2(MathF.Abs(p.Y)-.36f,p.Z-.38f).Length()-.1f)<.045f);return new(0,skin?.95f:0,mark?1f:r>.8f&&MathF.Abs(p.X)<.12f&&p.Z>-.7f&&MathF.Sin(MathF.Atan2(p.Z,p.Y)*16)>.3f?.6f:0);}),wood,.12f,2.6f,t=>Put(At(t),Look(t),size),.08f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*tap.Append(1.52f).Max(b=>t<b?0:MathF.Exp(-9*(t-b)))));
        foreach(int k in new[]{-1,1}){int kk=k;bool thrown=k==1;
            Vector3 Ring(float t)=>At(t)+Look(t)*new Vector3(0,.93f*kk,0)*size;
            Vector3 Ball(float t){if(thrown&&t>1.5f){var from=Ring(1.5f)+far*.5f;if(t<hit)return from.Lerp(chest+face*.15f,(t-1.5f)/(hit-1.5f))+SZ*(.6f*Crest((t-1.5f)/(hit-1.5f)));var land=foot+far*.7f+fh*.5f+SZ*.2f;float u=Math.Clamp((t-hit)/.4f,0,1);return chest.Lerp(land,u)+SZ*(.9f*Crest(u));}
                // The knob trails the turn and swings in on the skin.
                float lagTwist=Twist(t-.05f);float speed=(Twist(t)-Twist(t-.04f))/.04f;var outw=(new Basis(SZ,lagTwist-Twist(t))*Look(t)).Column1*kk;float swing=Math.Clamp(MathF.Abs(speed)*.12f,0,1);return Ring(t)+outw*(.35f*swing)+Look(t).Column0*((Twist(t)>0?1:-1)*kk*.28f*(1-swing))-SZ*(.62f*(1-.7f*swing));}
            Flesh(f,null,"Drum knob",()=>Of("timber knob",TimKnob,new(-.34f,-.34f,-.34f),new(.34f,.34f,.42f),.0205f,p=>new(MathF.Abs(p.Z)<.035f||MathF.Abs(p.X)<.035f?.8f:0,p.Z>.2f?.8f:0,0)),knob,.14f,2.58f,t=>Put(Ball(t)+(thrown&&t>1.5f?default:default),thrown&&t>1.5f?new Basis(x,(Math.Min(t,2.0f)-1.5f)*22):Basis.Identity,size*(thrown?1.15f+.6f*Ease(t,1.5f,hit)*(1-Ease(t,hit+.1f,hit+.4f)):1.15f)),.08f,.14f,(q,t)=>q.SetShaderParameter("ember",.35f+(thrown?1.1f*Ease(t,1.46f,hit)*(1-Ease(t,1.9f,2.2f)):0)));
            TimCord(f,"Knob cord",cord,.075f,.14f,thrown?1.5f:2.56f,t=>(Ring(t),Ball(t)+SZ*.18f));
            if(thrown)foreach(int w in new[]{-1,1})InkStroke(f,"Knob flies",t=>Ball(t)+SZ*(.12f*w),t=>(Math.Clamp(t-.09f,1.504f,hit-.004f),Math.Clamp(t-.006f,1.508f,hit)),face,SZ,.12f,.2f,1.504f,hit+.18f,TimInk);}
        for(int j=0;j<tap.Length;j++){var p=At(tap[j])+face*.6f;Pop(f.Light("Drum taps",p,1.9f+.2f*j,TimPale,Surface.Starburst,.9f),tap[j]-.01f,.15f);Brief(f.Floor("Tap ring",home+way*3.1f+SZ*.06f,3.6f+.8f*j,TimHoney,Surface.Wave,.8f),tap[j],.36f,.1f);}
        HcLamp(f.Hub("Twist lamp",seat+fh*1.2f),c,TimHoney,5,.6f,.6f,2.1f);
        HcBurst(c,HcWorld(m),hit,5.0f,10);Pop(f.Light("Knob lands",chest+face*.6f,3.8f,TimPale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest,far,1.6f,10,TimPine.Lightened(.3f),hit,.13f);Stagger(c,m,hit,far,.42f,.45f,.75f);HcLamp(f.Hub("Knob lamp",chest+fh*1.1f),c,TimHoney,4,.6f,hit-.02f,2.0f);
        // Every friend moves up by the same small step, the struck one too.
        int row=0;foreach(var a in new[]{self,friend}){float was=a==friend?.35f:.45f;Pop(f.Light("Friend answers",HcChest(c,a)+face*.6f,2.4f,TimPale,Surface.Starburst,.9f),hit+.1f,.17f);row++;}
        return 0;
    }

    // ── Spirit Hide · the mother bear ────────────────────────────────────────
    static float TimFur(Vector3 p)=>.035f*MathF.Sin(p.Z*15+4*MathF.Sin(p.Y*4+p.X*3))*MathF.Sin(MathF.Atan2(p.Y,p.X)*9+p.Z*3);
    static float TimMother(Vector3 p)
    {
        // The old bear from the hips up, leaning over whatever is in front of her, +X.
        float d=Chain(p,.2f,(new(-.55f,0,-.1f),.62f),(new(-.42f,0,.9f),.7f),(new(-.2f,0,1.6f),.52f))+TimFur(p)*1.4f;d=Join(d,Egg(p,new(.12f,0,2.02f),new(.42f,.44f,.38f))+TimFur(p)*.8f,.15f);d=Join(d,Chain(p,.05f,(new(.4f,0,1.92f),.19f),(new(.7f,0,1.76f),.13f)),.06f);d=Join(d,Egg(p,new(.82f,0,1.82f),new(.07f,.09f,.06f)),.012f);d=Bite(d,Chain(p,.01f,(new(.62f,-.13f,1.68f),.012f),(new(.82f,0,1.7f),.016f),(new(.62f,.13f,1.68f),.012f)),.008f);
        foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(-.02f,.36f*k,2.36f),new(.09f,.16f,.16f)),.04f);d=Bite(d,Egg(p,new(.08f,.37f*k,2.36f),new(.07f,.09f,.09f)),.012f);d=Bite(d,Chain(p,.01f,(new(.44f,.28f*k,2.06f),.016f),(new(.5f,.2f*k,2.02f),.024f),(new(.5f,.12f*k,2.04f),.014f)),.008f);}return d;
    }
    static float TimArm(Vector3 p)
    {
        // Her left arm from the shoulder at the origin, out along +X and bent in towards -Y, with the paw at the end.
        float fur=.03f*MathF.Sin(p.X*14+3*MathF.Sin(p.Z*6))*MathF.Sin(MathF.Atan2(p.Z,p.Y)*7);float d=Chain(p,.14f,(default,.36f),(new(.62f,.12f,-.3f),.29f),(new(1.12f,-.18f,-.46f),.23f))+fur;d=Join(d,Egg(p,new(1.3f,-.34f,-.48f),new(.26f,.25f,.27f))+fur*.5f,.08f);for(int j=-2;j<3;j++){var o=new Vector3(1.42f-.02f*j*j,-.5f,-.48f+.12f*j);d=Join(d,Egg(p,o,new(.09f,.11f,.065f)),.03f);d=Join(d,Chain(p,.01f,(o+new Vector3(.02f,-.08f,0),.036f),(o+new Vector3(.0f,-.22f,-.01f),.028f),(o+new Vector3(-.08f,-.3f,-.03f),.006f)),.01f);}return d;
    }
    static float TimCharm(Vector3 p)
    {
        // A small standing bear cut from amber, on a thong.
        float d=Egg(p,new(0,0,-.1f),new(.17f,.2f,.28f));d=Join(d,Egg(p,new(.04f,0,.24f),new(.15f,.16f,.14f)),.04f);d=Join(d,Egg(p,new(.18f,0,.2f),new(.09f,.075f,.06f)),.02f);foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(0,.13f*k,.36f),new(.04f,.06f,.06f)),.012f);d=Join(d,Chain(p,.02f,(new(.02f,.17f*k,.04f),.065f),(new(.16f,.1f*k,-.1f),.055f)),.02f);d=Join(d,Egg(p,new(.06f,.11f*k,-.34f),new(.1f,.075f,.08f)),.02f);}return Join(d,Hoop(p,new(0,0,.45f),SX,.07f,.026f),.012f);
    }
    float MotherBear(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,wipe=1.06f;
        var f=WakeRoom(c,2.8f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);
        var fur=Timbered(TimNight.Lightened(.06f),new("5c8aa4"),TimSpirit,.5f,1.8f,.04f);var amber=Timbered(new("8a4408"),new("c8781a"),new("ffe28a"),.3f,1.0f,.3f);
        float size=MathF.Max(.95f,crown.Z*.52f);var look=(fh+x*.12f).Normalized();var seat=foot-look*(.85f*size);var set=Stand(look,SZ);
        // Two curses hang on the friend. She comes up out of the ground behind it, breathing.
        float Up(float t)=>-3.2f*size*(1-Ease(t,.12f,.62f))-.2f;float Bend(float t)=>.34f*Ease(t,1.36f,hit)-.12f*Crest((t-.62f)/.5f)+.03f*MathF.Sin(t*4);float Gone(float t)=>Ease(t,1.98f,2.3f);
        Transform3D Body(float t)=>new(set*new Basis(SY,Bend(t))*Basis.FromScale(Vector3.One*(size*(1-.75f*Gone(t)))),(seat+SZ*Up(t)).Lerp(chest,Gone(t)));
        Color Pelt(Vector3 p){bool tip=MathF.Sin(p.Z*15+4*MathF.Sin(p.Y*4+p.X*3))*MathF.Sin(MathF.Atan2(p.Y,p.X)*9+p.Z*3)>.42f;return new(tip?.4f:0,tip?.85f:0,0);}
        Flesh(f,null,"Mother bear",()=>Of("timber mother",TimMother,new(-1.42f,-1.0f,-.9f),new(1.02f,1.0f,2.68f),.0465f,p=>{bool eye=p.X>.36f&&MathF.Abs(MathF.Abs(p.Y)-.2f)<.11f&&MathF.Abs(p.Z-2.03f)<.045f;bool nose=p.X>.77f&&p.Z>1.77f;var v=Pelt(p);return eye?new(1,0,0):nose?new(0,0,1):p.X>.45f&&p.Z>1.55f?new(0,.55f,0):v;}),fur,.12f,2.34f,Body,.1f,.12f,(q,t)=>q.SetShaderParameter("ember",.45f+.5f*Near(MathF.Abs(t-hit),.35f)+1.0f*Gone(t)));
        // One paw wipes the curses off. Then both arms close round the friend.
        foreach(int k in new[]{-1,1}){int kk=k;float Open(float t)=>k==1?.95f*(1-Ease(t,.72f,.9f))+.95f*(-.55f*Crest((t-.9f)/.34f))+.8f*(Ease(t,1.2f,1.36f)-Ease(t,1.4f,hit)):.95f*(1-Ease(t,1.38f,hit));float Lift(float t)=>k==1?-.85f*Ease(t,.72f,.92f)*(1-Ease(t,1.02f,1.26f)):-.25f*(1-Ease(t,1.3f,hit));
            Flesh(f,null,"Mother bear's arm",()=>Of("timber mother arm",TimArm,new(-.52f,-1.0f,-1.0f),new(1.72f,.6f,.52f),.0385f,p=>{bool claw=p.Y<-.6f&&p.X>1.2f;bool tip=MathF.Sin(p.X*14+3*MathF.Sin(p.Z*6))*MathF.Sin(MathF.Atan2(p.Z,p.Y)*7)>.4f;return new(claw?.9f:tip?.35f:0,claw||tip?.85f:0,0);}),fur,.12f,2.34f,t=>{var o=Body(t);var b=o.Basis*Basis.FromScale(new Vector3(1,kk,1));return new(b*new Basis(SZ,Open(t))*new Basis(SY,Lift(t)),o*new Vector3(-.12f,.62f*kk,1.36f));},.1f,.12f,(q,t)=>q.SetShaderParameter("ember",.45f+.5f*Near(MathF.Abs(t-hit),.35f)+1.0f*Gone(t)));}
        foreach(int j in new[]{-1,0,1})Scored(f,"Curse wiped",[chest+face*.63f+SZ*(.17f+.24f*j)-x*1.1f,chest+face*.74f+SZ*(.31f+.24f*j),chest+face*.63f+SZ*(-.04f+.24f*j)+x*1.1f],.09f,TimSpirit,wipe-.04f+.02f*(j+1),.14f,.12f);
        foreach(int k in new[]{-1,1}){var at=chest+face*.47f+x*(.46f*k);Pop(f.Light("Curse goes",at+face*.2f,2.0f,TimPale,Surface.Starburst,.95f),wipe+.06f*(k+1),.17f);Slivers(f,at,x*k+SZ*.4f,1.2f,7,TornSeal.Darkened(.2f),wipe+.06f*(k+1),.11f);}
        TurfKick(f,seat,.2f,10,1.2f);Pop(f.Light("Hug closes",chest+face*.9f,3.8f,new("d8f8ff"),Surface.Starburst,.95f),hit-.01f,.2f);Brief(f.Floor("Warm ground",foot+SZ*.06f,4.6f,TimSpirit,Surface.Wave,1),hit,.5f,.16f);HcLamp(f.Hub("Mother lamp",chest+fh*1.5f+SZ*.6f),c,TimSpirit,5,.6f,.6f,2.5f);Heave(c,m,hit,.1f,fh,0,.12f,.5f);
        // She folds up small and stays with it as an amber charm, for two turns and one death.
        var hang=chest+fh*.71f+SZ*.07f;Flesh(f,null,"Bear charm",()=>Of("timber charm",TimCharm,new(-.28f,-.34f,-.5f),new(.36f,.34f,.62f),.0195f,p=>new(p.Z>.38f?0:MathF.Sin(p.Z*15+p.Y*8)>.3f?.7f:.25f,p.X>.08f?.7f:0,0)),amber,2.1f,2.74f,t=>{float g=Ease(t,2.1f,2.34f);return Put(chest.Lerp(hang,g)+SZ*(.05f*MathF.Sin(t*6)),Stand(face,SZ)*new Basis(SZ,.35f*MathF.Sin(t*5)),1.35f*(.3f+.7f*g));},.05f,.1f,(q,t)=>q.SetShaderParameter("ember",.22f+.3f*Near(MathF.Abs(t-2.34f),.2f)));
        foreach(int k in new[]{-1,1})Scored(f,"Thong",[hang+SZ*.6f,hang+SZ*.95f+x*(.22f*k),hang+SZ*1.2f],.05f,TimRope,2.34f,.08f,.3f);Pop(f.Light("Charm hangs",hang+face*.4f,2.4f,new("ffe28a"),Surface.Starburst,.9f),2.32f,.18f);
        return 0;
    }
}
