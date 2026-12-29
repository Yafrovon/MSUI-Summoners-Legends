using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Cloud Serpent's casts. Everything a mountain town sends up to please the weather belongs to it: kites, chimes, a wind sack, a lion that breathes incense, a junk that sails on cloud, cords, folded paper, pinwheels and a temple roof.
// Silk and paper are matte, bronze is old, and a charge shows in the seams before anything strikes.
public partial class Valley
{
    public MarshalCase? SkyfairStudy;
    static readonly Color KfSilk=new("cdc3ae"),KfInk=new("25356a"),KfRed=new("a3341f"),KfGold=new("c08c38"),KfVolt=new("7fc4ff"),KfPearl=new("d9dcd6"),KfRose=new("a8788a"),KfJade=new("3f7466"),KfBronze=new("5c5236"),KfNight=new("23264a"),KfBamboo=new("8a7238"),KfLacquer=new("2b1a1c"),KfWhite=new("f4fbff"),KfDark=new("121a3a");
    static readonly (Color,Color,Color) KfWind=(KfWhite,new("a9d8ee"),new("27466a")),KfSpark=(KfWhite,KfVolt,KfDark);
    static RotSkin Kiting(Color body,Color second,float ember=.2f,float grain=1.2f,float gloss=.05f,float metal=0)=>new(body,second,KfVolt,KfVolt.Darkened(.25f),ember,grain,gloss,metal,.12f,.005f);
    static float KfPoly(Vector2 p,params Vector2[] q){float d=-1e9f;for(int j=0;j<q.Length;j++){var e=(q[(j+1)%q.Length]-q[j]).Normalized();d=MathF.Max(d,(p-q[j]).Dot(new Vector2(e.Y,-e.X)));}return d;}
    // Lightning in seven crooked lengths with a blue edge.
    static void KfBolt(Sculpt f,Vector3 face,Vector3 a,Vector3 b,float at,float wide,int seed,float last=.17f)
    {
        var w=b-a;var side=w.Cross(face).Normalized();float l=w.Length();const int n=7;Vector3 P(int i)=>a.Lerp(b,i/(float)n)+side*(i==0||i==n?0:l*.075f*MathF.Sin(seed*7.3f+i*4.1f)+.05f*l*(i%2*2-1));
        for(int i=0;i<n;i++){float t=at+.005f*i,g=wide*(1.15f-.5f*i/n);HcGrow(f.Limb("Bolt edge",P(i)-face*.06f,P(i+1)-face*.06f,g*2.2f,KfVolt,Surface.Plain),t,.015f,at+last);HcGrow(f.Limb("Bolt",P(i),P(i+1),g,KfWhite,Surface.Plain),t,.015f,at+last);if(i==2||i==4)HcGrow(f.Limb("Bolt fork",P(i),P(i)+(w/l*.6f+side*(i==2?.8f:-.8f))*(l*.16f),g*.6f,KfVolt.Lightened(.4f),Surface.Plain),t+.01f,.015f,at+last*.8f);}
    }

    // ── Spark · the storm kite and the key ───────────────────────────────────
    static float KfKiteEdge(Vector3 p){float y=MathF.Abs(p.Y),z=MathF.Abs(p.Z);return MathF.Max(y-.78f,y*.42f+z*.907f-1.08f);}
    static float KfKite(Vector3 p){var q=new Vector3(p.X+.2f*p.Y*p.Y,p.Y,p.Z);float d=MathF.Max(MathF.Abs(q.X)-.03f,KfKiteEdge(p))*.9f;d=Join(d,Rod(q,new(.05f,0,-1.24f),new(.05f,0,1.26f),.045f,.04f),.01f);foreach(float z in new[]{-.55f,.55f})d=Join(d,Rod(q,new(.05f,-.86f,z),new(.05f,.86f,z),.038f,.038f),.01f);return d;}
    static float KfKey(Vector3 p){float d=Rod(p,new(0,0,.05f),new(0,0,-.62f),.055f,.055f);foreach(var q in new[]{new Vector3(0,0,.36f),new(0,-.16f,.14f),new(0,.16f,.14f)})d=Join(d,Hoop(p,q,SX,.125f,.05f),.03f);d=Join(d,Hoop(p,new(0,0,-.06f),SZ,.06f,.035f),.02f);float bit=Slab(p,new(0,.15f,-.48f),new(.04f,.13f,.13f),.015f);bit=Bite(bit,Slab(p,new(0,.24f,-.48f),new(.1f,.07f,.03f),.01f),.01f);return Join(d,bit,.01f);}
    float StormKite(Casting c)
    {
        c.Beats(.36f,.5f,1.02f,1.62f);
        const float hit=.72f,strike=.5f;
        var f=WakeRoom(c,1.7f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var silk=Kiting(KfSilk,KfInk,.2f);var brass=Kiting(new("8a5e1e"),new("c08c38"),.3f,1.2f,.16f,.3f);const float size=1.2f;var spot=chest+far*1.35f-fh*1.1f+SZ*1.95f;
        // A fighting kite rides over him on a wet line with a key at the end of it. The sky takes the kite, and the key passes it on.
        Vector3 At(float t)=>spot+(far*1.6f+SZ*2.6f)*(1-Ease(t,.02f,.26f))+x*(.14f*MathF.Sin(t*8))+SZ*(.1f*MathF.Sin(t*11)-.3f*Near(MathF.Abs(t-strike-.04f),.05f))+(far*.9f+SZ*3.6f)*Ease(t,.86f,1.4f);Basis Set(float t)=>Stand((face+far*-.15f).Normalized(),ScreenUp(face))*new Basis(SX,.2f*MathF.Sin(t*8+1)-.12f)*new Basis(SY,-.2f);
        Flesh(f,null,"Storm kite",()=>Of("skyfair kite",KfKite,new(-.26f,-.96f,-1.36f),new(.2f,.96f,1.38f),.0265f,p=>{float e=KfKiteEdge(p),o=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);bool cane=p.X+.2f*p.Y*p.Y>.055f;bool curl=o<.62f&&MathF.Sin(a*2-o*11)>.1f&&o>.12f;return new(cane?.35f:o<.12f?1:0,!cane&&(curl||e>-.1f)?.95f:0,cane?.4f:e>-.13f&&e<-.1f?.6f:0);}),silk,.02f,1.62f,t=>Put(At(t),Set(t),size),.03f,.08f,(q,t)=>q.SetShaderParameter("ember",.12f+1.2f*Near(MathF.Abs(t-strike-.05f),.14f)));
        Vector3 Key(float t){var rest=chest+far*1.0f+fh*.25f+SZ*.55f+x*(.08f*MathF.Sin(t*9));var p=rest+(far*1.4f+SZ*2.2f)*(1-Ease(t,.06f,.3f));if(t<hit){float u=Ease(t,.54f,hit);p=p.Lerp(chest+far*.3f+fh*.25f+SZ*.55f,u*u);}else p=(chest+far*.3f+fh*.25f+SZ*.55f).Lerp(rest,Ease(t,hit,.92f))+far*(.2f*MathF.Sin((t-hit)*12)*MathF.Exp(-3*(t-hit)));return p+(far*.9f+SZ*3.6f)*Ease(t,.88f,1.42f);}
        float Lean(float t)=>(far.Dot(x)>0?1:-1)*(.5f*Near(MathF.Abs(t-.62f),.14f)-.4f*Near(MathF.Abs(t-hit-.05f),.1f));Basis KeySet(float t)=>Stand(fh,SZ)*new Basis(SX,Lean(t));
        Flesh(f,null,"Brass key",()=>Of("skyfair key",KfKey,new(-.15f,-.4f,-.74f),new(.15f,.4f,.6f),.0185f,p=>new(0,p.Z>-.02f||p.Y>.12f?.7f:0,0)),brass,.04f,1.62f,t=>Put(Key(t),KeySet(t),1.45f),.03f,.08f,(q,t)=>q.SetShaderParameter("ember",.15f+1.5f*Ease(t,.6f,.68f)*(1-Ease(t,.8f,1.0f))));
        Vector3 Knot(float t)=>Key(t)+KeySet(t)*new Vector3(0,0,.5f)*1.45f;TreCord(f,"Kite line",Kiting(new("8f8468"),KfVolt,.3f),.035f,.05f,1.62f,t=>(At(t)+Set(t)*new Vector3(.08f,0,-.2f)*size,Knot(t)),.06f);
        Vector3 Tail(float t,float q)=>At(t)+Set(t)*new Vector3(0,0,-1.2f)*size+(far*.35f-SZ*.5f).Normalized()*(q*1.5f)+x*(.2f*q*MathF.Sin(t*10-q*4));for(int j=0;j<4;j++){int jj=j;TreCord(f,"Kite tail",Kiting(KfRed,KfGold,.1f),.03f,.05f,1.62f,t=>(Tail(t,jj*.25f),Tail(t,jj*.25f+.26f)),.06f);Flesh(f,null,"Paper bow",()=>Of("skyfair bow",p=>MathF.Max(MathF.Abs(p.X)-.025f-.05f*MathF.Abs(p.Y),MathF.Max(MathF.Abs(p.Z)-.05f-.55f*MathF.Abs(p.Y),MathF.Abs(p.Y)-.24f))*.8f,new(-.08f,-.3f,-.24f),new(.08f,.3f,.24f),.0145f,p=>new(0,MathF.Abs(p.Y)>.19f?.9f:0,MathF.Abs(p.Y)<.04f?.8f:0)),Kiting(KfRed,KfGold,.1f),.05f,1.62f,t=>Put(Tail(t,jj*.25f+.25f),Stand(face,ScreenUp(face))*new Basis(SX,.5f*MathF.Sin(t*10-jj)),1.1f),.03f,.08f);}
        KfBolt(f,face,spot+SZ*3.6f-far*.9f,spot+SZ*1.1f,strike,.13f,3);Pop(f.Light("Kite is struck",spot+SZ*1.0f+face*.4f,3.2f,KfWhite,Surface.Starburst,1),strike-.01f,.16f);
        InkStroke(f,"Charge runs down",t=>(At(t)+Set(t)*new Vector3(.08f,0,-.2f)*size).Lerp(Knot(t),Ease(t,.52f,.66f))+face*.08f,t=>(Math.Clamp(t-.07f,.52f,.656f),Math.Clamp(t,.524f,.66f)),face,x,.15f,.14f,.52f,.8f,KfSpark);
        KfBolt(f,face,chest+far*.42f+fh*.3f+SZ*.2f,chest-far*.25f+fh*.2f-SZ*.35f,hit,.1f,5,.13f);HcBurst(c,HcWorld(m),hit,5f,11);Pop(f.Light("Key lands",chest+far*.2f+face*.6f,3.8f,KfWhite,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest,SZ*.4f-far,1.5f,11,KfVolt,hit,.13f);Stagger(c,m,hit,(-far+d*.4f).Normalized(),.28f,.36f,.6f);HcLamp(f.Hub("Kite lamp",chest+fh*1.1f),c,KfVolt,4,.7f,strike,1.2f);TurfKick(f,foot,hit+.02f,4,.6f);
        return 0;
    }

    // ── Arc Spines · the chimes ──────────────────────────────────────────────
    static float KfLid(Vector3 p){float o=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float u=Math.Clamp(o/.86f,0,1.2f);float rib=MathF.Abs(MathF.Cos(a*4));float h=.46f*MathF.Pow(MathF.Max(0,1-u),1.5f)+.2f*u*u*u*u*rib*rib;float d=MathF.Max(MathF.Abs(p.Z-h-.03f*MathF.Pow(rib,12))-.05f,o-.8f-.12f*rib*rib)*.6f;return Join(d,Chain(p,.03f,(new(0,0,.44f),.12f),(new(0,0,.6f),.07f),(new(0,0,.74f),.1f),(new(0,0,.98f),.015f)),.03f);}
    static float KfTube(Vector3 p){float o=new Vector2(p.X,p.Y).Length();float d=MathF.Max(MathF.Abs(o-.072f)-.022f,MathF.Max(p.Z-.02f,-p.Z-1.3f-p.Y*3.4f))*.72f;d=Join(d,Hoop(p,new(0,0,-.12f),SZ,.09f,.02f),.01f);return Join(d,Hoop(p,new(0,0,-.95f),SZ,.09f,.02f),.01f);}
    float ArcChimes(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,second=1.38f;
        var f=WakeRoom(c,2.04f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};
        var bronze=Kiting(KfBronze,KfGold,.25f,1.8f,.12f,.25f);var pipe=Kiting(new("5e5a3c"),new("b8923e"),.3f,1.2f,.18f,.35f);const float size=1.35f;var top=mid-fh*.35f+SZ*3.35f;
        // A ring of cut bronze tubes hangs between them under a little roof. Each time the roof is struck two tubes let go and fly.
        Vector3 At(float t)=>top+SZ*(4.2f*(1-Ease(t,.02f,.26f))+.1f*MathF.Sin((t-.26f)*18)*MathF.Exp(-6*MathF.Max(0,t-.26f))*(t>.26f?1:0)+4.6f*Ease(t,1.7f,1.96f));Basis Set(float t)=>new Basis(x,.1f*MathF.Sin(t*7)+.12f*(Near(MathF.Abs(t-.84f),.06f)-Near(MathF.Abs(t-1.2f),.06f)))*new Basis(SZ,.5f+t*.9f);
        Flesh(f,null,"Chime roof",()=>Of("skyfair lid",KfLid,new(-1.04f,-1.04f,-.16f),new(1.04f,1.04f,1.1f),.0365f,p=>{float o=new Vector2(p.X,p.Y).Length(),rib=MathF.Abs(MathF.Cos(MathF.Atan2(p.Y,p.X)*4));return new(o>.3f&&rib<.12f?.5f:0,rib>.96f||o>.76f||p.Z>.5f?.9f:0,Frac(o*7)<.2f&&p.Z<.5f?.4f:0);}),bronze,.02f,1.98f,t=>Put(At(t),Set(t),size),.03f,.08f,(q,t)=>q.SetShaderParameter("ember",.15f+1.2f*(Near(MathF.Abs(t-.84f),.12f)+Near(MathF.Abs(t-1.2f),.12f))));
        TreCord(f,"Clapper cord",Kiting(new("7a5a3a"),KfGold,.1f),.03f,.02f,1.98f,t=>(At(t),At(t)-SZ*1.65f+x*(.22f*MathF.Sin(t*13))),.08f);Vector3 Clap(float t,float z)=>At(t)-SZ*z+x*(.13f*z*MathF.Sin(t*13));
        Flesh(f,null,"Clapper",()=>Of("skyfair clapper",p=>MathF.Max(new Vector2(p.X,p.Y).Length()-.19f,MathF.Abs(p.Z)-.045f)*.9f,new(-.25f,-.25f,-.1f),new(.25f,.25f,.1f),.0165f,p=>new(0,0,.4f)),Kiting(new("5a3520"),KfGold,.1f),.02f,1.98f,t=>Put(Clap(t,.8f),Stand(fh,SZ),size),.03f,.08f);Flesh(f,null,"Prayer slip",()=>Of("skyfair slip",p=>MathF.Max(MathF.Abs(p.X-.05f*MathF.Sin(p.Z*7))-.02f,MathF.Max(MathF.Abs(p.Y)-.13f,MathF.Abs(p.Z)-.36f))*.85f,new(-.13f,-.19f,-.42f),new(.13f,.19f,.42f),.0165f,p=>new(0,MathF.Abs(p.Y)<.05f&&Frac(p.Z*4.2f)>.3f?.9f:0,0)),Kiting(KfSilk,KfRed,.1f),.02f,1.98f,t=>Put(Clap(t,1.75f),new Basis(x,.35f*MathF.Sin(t*13-.6f))*Stand(face with{Z=0},SZ)*new Basis(SZ,.7f*MathF.Sin(t*5)),1.1f),.03f,.08f);
        for(int j=0;j<7;j++){int jj=j;float a=j*MathF.Tau/7;bool flies=j<4;int k=j%2;int m=c.Marks[Math.Min(k,c.Marks.Length-1)];float land=(j<2?hit:second)+.012f*k,go=land-.2f;var chest=HcChest(c,m);var foot=HcFoot(c,m)with{Z=0};var o=((foot-mid)with{Z=0}).Normalized();float len=.9f+.16f*MathF.Sin(j*2.3f);
            Vector3 Hang(float t)=>At(t)+Set(t)*(new Vector3(MathF.Cos(a)*.52f,MathF.Sin(a)*.52f,-.12f)*size);Vector3 Swing(float t)=>(-SZ+x*(.16f*MathF.Sin(t*13+a)+.2f*Near(MathF.Abs(t-.84f),.08f)*MathF.Sin(a))).Normalized();
            var stuck=foot+o*(.55f+.3f*(j/2))+fh*(.45f-.5f*(j/2));var lie=(-SZ+o*.35f-fh*.2f*(j/2)).Normalized();
            Transform3D Pose(float t){if(!flies||t<go){var w=Swing(t);return Put(Hang(t),Stand(w.Cross(SY).Normalized(),-w),size*len);}if(t<land){float u=(t-go)/(land-go);var from=Hang(go);var w0=Swing(go);var w1=(chest-from).Normalized();var w=w0.Lerp(w1,Ease(u,0,.4f)).Normalized();var tip=(from+w0*(1.25f*size*len)).Lerp(chest,u*u);return Put(tip-w*(1.25f*size*len),Stand(w.Cross(SY).Normalized(),-w),size*len);}{float u=Ease(t,land,land+.07f);var w=(chest-Hang(go)).Normalized().Lerp(lie,u).Normalized();var tip=chest.Lerp(stuck-SZ*.25f,u);return Put(tip-w*(1.25f*size*len)-SZ*(1.6f*Ease(t,1.72f,1.96f)),Stand(w.Cross(SY).Normalized(),-w),size*len);}}
            Flesh(f,null,"Chime tube",()=>Of("skyfair tube",KfTube,new(-.15f,-.15f,-1.64f),new(.15f,.15f,.08f),.0165f,p=>new(p.Z<-1.1f?.3f:0,p.Z<-1.0f||p.Z>-.16f?.85f:0,MathF.Abs(MathF.Sin(p.Z*9))<.1f?.4f:0)),pipe,.02f,1.98f,Pose,.03f,.08f,(q,t)=>q.SetShaderParameter("ember",.2f+(flies?1.4f*Ease(t,go-.05f,go)*(1-Ease(t,land+.05f,land+.35f)):.6f*Near(MathF.Abs(t-.84f),.12f))));
            if(!flies)continue;
            InkStroke(f,"Tube flies",t=>{var q=Pose(MathF.Min(t,land));return q.Origin-q.Basis.Z.Normalized()*.5f;},t=>(Math.Clamp(t-.09f,go,land-.004f),Math.Clamp(t,go+.004f,land)),face,SZ,.13f,.2f,go,land+.18f,KfSpark);
            KfBolt(f,face,chest+SZ*.9f-o*.5f,chest+o*.2f-SZ*.4f,land,.08f,j+2,.12f);HcBurst(c,HcWorld(m),land,4.8f,10);Pop(f.Light("Tube lands",chest+face*.6f,3.5f,KfWhite,Surface.Starburst,1),land-.01f,.18f);Slivers(f,chest,o+SZ*.4f,1.5f,10,KfVolt,land,.14f);Stagger(c,m,land,o,.26f,.34f,j<2?.32f:.62f);TurfKick(f,stuck,land+.06f,4,.5f);}
        foreach(var(at,n)in new[]{(.8f,2),(1.16f,6)}){KfBolt(f,face,top+SZ*4.6f+x*(n==2?1.1f:-1.2f),top+SZ*1.3f,at,.16f,n);Pop(f.Light("Roof is struck",top+SZ*1.3f+face*.4f,3.6f,KfWhite,Surface.Starburst,1),at,.16f);}
        HcLamp(f.Hub("Chime lamp",mid+SZ*1.6f+fh*1.2f),c,KfVolt,6,.7f,.8f,1.7f);
        return 0;
    }

    // ── Gust · the wind sack ─────────────────────────────────────────────────
    static float KfSack(Vector3 p){float a=MathF.Atan2(p.Z,p.Y);float d=Egg(p,new(-.22f,0,-.1f),new(.72f,.74f,.6f));d=Join(d,Egg(p,new(-.5f,.18f,-.22f),new(.42f,.5f,.4f)),.12f);d=Join(d,Chain(p,.12f,(new(.2f,0,.02f),.44f),(new(.56f,0,.14f),.26f),(new(.84f,0,.2f),.15f)),.14f);var q=p-new Vector3(.9f,0,.21f);float o=new Vector2(q.Y,q.Z).Length(),w=MathF.Atan2(q.Z,q.Y);d=Join(d,MathF.Max(MathF.Abs(o-.12f-.95f*MathF.Max(0,q.X)-.05f*MathF.Cos(w*7))-.04f,MathF.Max(-.05f-q.X,q.X-.32f-.07f*MathF.Sin(w*5))),.03f);float near=Math.Clamp((p.X+.25f)*1.3f,0,1)*Math.Clamp((.95f-p.X)*5,0,1);d+=.055f*MathF.Cos(a*8+p.X*1.5f)*near+.05f*(CogMottle(p.X*3+5,a*1.3f+4)-.5f)*(1-near);return Bite(d,Rod(p,new(.98f,0,.2f),new(1.5f,0,.2f),.08f,.3f),.02f)*.72f;}
    // Where a patch is sewn on: 1 inside, 2 on its stitches.
    static int KfPatch(Vector3 p){foreach(var(x,y,z,r,t)in new[]{(-.3f,.5f,.35f,.3f,.3f),(-.62f,-.4f,.3f,.26f,1.0f),(.2f,-.35f,.32f,.2f,.6f),(-.75f,.4f,-.4f,.28f,.2f),(-.1f,-.6f,-.3f,.26f,.9f),(-.35f,.05f,.52f,.22f,.7f)}){var q=p-new Vector3(x,y,z);if(q.Length()>r*1.5f)continue;float c=MathF.Cos(t),k=MathF.Sin(t);float u=q.X*c+(q.Y-q.Z)*k*.8f,v=-q.X*k+(q.Y-q.Z)*c*.8f;float e=MathF.Max(MathF.Abs(u),MathF.Abs(v)*1.25f);if(e<r*.8f)return 1;if(e<r*.98f)return 2;}return 0;}
    static float KfCloud(Vector3 p){float d=Egg(p,new(0,.08f,.02f),new(.2f,.46f,.4f));d=Join(d,Egg(p,new(.02f,.48f,-.12f),new(.17f,.3f,.27f)),.05f);d=Join(d,Egg(p,new(.02f,-.4f,-.14f),new(.16f,.3f,.24f)),.05f);d=Join(d,Chain(p,.04f,(new(0,-.55f,-.22f),.13f),(new(0,-1.0f,-.2f),.08f),(new(0,-1.5f,-.3f),.012f)),.06f);return d+.026f*KfCurl(p);}
    static float KfCurl(Vector3 p){float d=0;foreach(var(y,z,r)in new[]{(.08f,.02f,.4f),(.48f,-.12f,.26f),(-.4f,-.14f,.25f)}){float qy=p.Y-y,qz=p.Z-z,o=MathF.Sqrt(qy*qy+qz*qz);if(o<r)d=MathF.Max(d,MathF.Cos(MathF.Atan2(qz,qy)-o/r*11)*Math.Clamp((r-o)*12,0,1));}return -d;}
    static ArrayMesh KfCloudMesh()=>Of("skyfair cloud",KfCloud,new(-.28f,-1.62f,-.52f),new(.3f,.86f,.54f),.0305f,p=>{float k=-KfCurl(p);return new(0,k>.45f?.9f:0,k<.1f&&p.Z<-.2f?.4f:0);});
    static void KfCloudAt(Sculpt f,Color second,float from,float until,Func<float,Transform3D> pose)=>Flesh(f,null,"Curled cloud",KfCloudMesh,Kiting(KfPearl,second,.12f,1.1f,.04f),from,until,pose,.04f,.12f);
    float WindSack(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,open=.78f;
        var f=WakeRoom(c,2.04f);int self=c.Who.Id;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,self)with{Z=0};var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var way=(mid-home).Normalized();var side=SZ.Cross(way).Normalized();
        var silk=Kiting(new("31527a"),new("8a6a3c"),.15f,1.6f,.03f);var seat=home+way*2.3f+fh*.1f+SZ*1.35f;
        // The sack swells until the rope slips off its neck. What was in it goes across the field in curls.
        float Full(float t)=>.34f+.66f*Ease(t,.08f,.68f)+.05f*MathF.Sin(t*42)*Ease(t,.5f,.7f)*(1-Ease(t,.78f,.9f))-.6f*Ease(t,open+.04f,1.3f);Vector3 At(float t)=>seat+SZ*(1.7f*(1-Ease(t,.02f,.2f))+.08f*MathF.Sin(t*6)-.75f*Ease(t,1.1f,1.5f)-1.4f*Ease(t,1.72f,1.94f))-way*(.45f*Ease(t,open,.9f)*(1-Ease(t,1.2f,1.5f)));var set=Stand(way,SZ)*new Basis(SY,-.12f);const float size=1.25f;
        Flesh(f,null,"Wind sack",()=>Of("skyfair sack",KfSack,new(-1.1f,-.94f,-.86f),new(1.4f,.94f,.86f),.0385f,p=>{int k=KfPatch(p);float a=MathF.Atan2(p.Z,p.Y);bool fold=p.X>-.1f&&MathF.Cos(a*8+p.X*1.5f)>.55f;return new(0,k==1?.8f:0,k==2?.8f:k==0&&fold?.45f:p.X>.98f?.3f:0);}),silk,.02f,1.96f,t=>{float g=MathF.Max(.2f,Full(t));return new(set*Basis.FromScale(new Vector3(.8f+.2f*g,.35f+.65f*g,.2f+.8f*g)*size),At(t));},.03f,.1f,(q,t)=>q.SetShaderParameter("ember",.1f+.8f*Ease(t,.5f,open)*(1-Ease(t,1.0f,1.2f))));
        Flesh(f,null,"Neck rope",()=>Of("skyfair rope",p=>{float a=MathF.Atan2(p.Z,p.Y);float d=1e9f;foreach(float o in new[]{-.05f,.05f})d=MathF.Min(d,Hoop(p,new(o,0,0),SX,.19f,.04f));foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.02f,(new(0,.1f*k,-.17f),.035f),(new(.04f,.2f*k,-.4f),.035f),(new(0,.16f*k,-.62f),.045f)),.01f);return d+.006f*MathF.Sin(a*14+p.X*40);},new(-.16f,-.34f,-.74f),new(.16f,.34f,.32f),.0205f,p=>new(0,p.Z<-.5f?.9f:0,0)),Kiting(KfRed,KfGold,.1f,1.4f,.04f),.02f,1.5f,t=>{float u=MathF.Max(0,t-open);return Put(At(MathF.Min(t,open))+set*new Vector3(.86f,0,.2f)*size+(way*2.6f+SZ*2.4f+fh*.8f)*u-SZ*(5.6f*u*u),set*new Basis(SY,u*14),size*(1+.35f*Ease(t,.6f,open)));},.03f,.1f);
        var mouth=seat+way*1.4f+SZ*.25f;Pop(f.Light("Rope slips",mouth+face*.4f,3.0f,KfWhite,Surface.Starburst,.95f),open-.01f,.16f);
        foreach(var(j,off,lift,g)in new[]{(0,-2.6f,.6f,1.0f),(1,2.5f,.3f,.95f),(2,-.15f,1.2f,1.2f),(3,.35f,-.9f,.8f),(4,-.45f,-.4f,.75f)}){float go=open+.02f*j;var end=mid+way*3.2f+side*off*1.4f+SZ*(lift+1.5f);KfCloudAt(f,j%2==0?new("6f9cc0"):KfRose,go,1.62f,t=>{float u=(t-go)/.62f;var p=mouth.Lerp(end,Math.Clamp(u,0,1.3f)) with{Z=.0f};p.Z=Mathf.Lerp(mouth.Z,.55f,Ease(u,0,.22f))+(end.Z-.55f)*Ease(u,.5f,.95f)+.1f*MathF.Sin(u*7+j);return Put(p,Stand(face,ScreenUp(face))*new Basis(SX,.18f*MathF.Sin(u*8+j)+.35f),g*(.35f+.9f*Ease(u,0,.4f))*.85f);});}
        for(int k=0;k<6;k++){float o=-2.3f+.92f*k;float go=open+.03f*(k%3);var end=mid+way*2.4f+side*o+SZ*(.6f+.35f*(k%3));InkStroke(f,"Wind out of the sack",t=>mouth.Lerp(end,(t-go)/.42f)+SZ*(.3f*MathF.Sin(t*17+k)),t=>(Math.Clamp(t-.2f,go,go+.416f),Math.Clamp(t,go+.004f,go+.42f)),face,SZ,.12f,.26f,go,go+.72f,KfWind);}
        for(int k=0;k<4;k++){float go=open+.08f*k;Fume(f,null,"Breath",PuffRing,(new("8aa6b8"),KfPearl,KfVolt),.8f,go,go+.5f,t=>{float u=(t-go)/.5f;return Put(mouth+way*(1.6f*u),Stand(way,SZ)*new Basis(SX,t*4),.5f+1.1f*u);});}
        TurfKick(f,mid-way*1.2f,hit-.08f,10,1.6f);HcLamp(f.Hub("Wind lamp",mid+SZ*1.4f+fh*1.2f),c,KfWhite,6,.5f,open,1.5f);
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];float t0=hit+.015f*j;var chest=HcChest(c,m);HcBurst(c,HcWorld(m),t0,5f,10);Pop(f.Light("Wind lands",chest-way*.3f+face*.6f,3.4f,KfWhite,Surface.Starburst,1),t0-.01f,.18f);Slivers(f,chest,way+SZ*.3f,1.7f,11,KfPearl,t0,.15f);Stagger(c,m,t0,way,.5f,.5f,.8f);TurfKick(f,HcFoot(c,m)with{Z=0},t0,5,.8f);}
        return 0;
    }

    // ── Mist Veil · the incense lion ─────────────────────────────────────────
    static float KfPot(Vector3 p){float o=new Vector2(p.X,p.Y).Length();float d=Egg(p,new(0,0,.62f),new(.56f,.56f,.38f));d=Join(d,MathF.Max(MathF.Abs(o-.44f)-.06f,MathF.Abs(p.Z-.92f)-.07f),.03f);d=Join(d,Hoop(p,new(0,0,.62f),SZ,.555f,.035f),.02f);for(int j=0;j<3;j++){float a=j*MathF.Tau/3;var q=new Vector3(MathF.Cos(a),MathF.Sin(a),0);d=Join(d,Chain(p,.03f,(q*.36f+SZ*.42f,.13f),(q*.52f+SZ*.2f,.08f),(q*.46f+SZ*.02f,.06f),(q*.56f-SZ*.02f,.06f)),.05f);}foreach(int k in new[]{-1,1})d=Join(d,Hoop(p,new(0,.62f*k,.88f),SX,.15f,.045f),.03f);return d;}
    static float KfLion(Vector3 p)
    {
        // Seated on the lid with one paw up, its face to +X and its mouth open.
        float d=Join(Egg(p,new(-.14f,0,.24f),new(.32f,.27f,.3f)),Egg(p,new(.06f,0,.46f),new(.24f,.23f,.28f)),.08f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(.16f,.17f*k,.4f),.085f),(new(.24f,.18f*k,.16f),.07f),(new(.33f,.18f*k,.03f),.08f)),.04f);d=Join(d,Egg(p,new(-.08f,.27f*k,.1f),new(.22f,.1f,.13f)),.04f);}
        var h=p-new Vector3(.22f,0,.84f);d=Join(d,Egg(h,default,new(.25f,.25f,.23f)),.06f);d=Join(d,Egg(h,new(.22f,0,-.05f),new(.15f,.17f,.12f)),.04f);d=Bite(d,Egg(h,new(.36f,0,-.09f),new(.2f,.115f,.055f)),.015f);d=Join(d,Egg(h,new(.35f,0,.03f),new(.05f,.07f,.045f)),.02f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(h,.02f,(new(.18f,.05f*k,.12f),.05f),(new(.2f,.16f*k,.15f),.045f),(new(.12f,.24f*k,.2f),.025f)),.02f);d=Bite(d,Egg(h,new(.24f,.1f*k,.055f),new(.05f,.045f,.035f)),.01f);d=Join(d,Rod(h,new(.31f,.065f*k,-.05f),new(.32f,.06f*k,-.12f),.022f,.006f),.01f);}
        for(int j=0;j<9;j++){float a=-.6f+j*(MathF.PI+1.2f)/8;var q=new Vector3(-.05f,MathF.Cos(a)*.29f,MathF.Sin(a)*.27f);d=Join(d,Egg(h,q,new(.12f,.095f,.095f)),.02f);if(j%2==0)d=Join(d,Egg(h,q*1.05f-SX*.16f,new(.12f,.1f,.1f)),.02f);}
        return Join(d,Chain(p,.03f,(new(-.42f,0,.2f),.07f),(new(-.6f,0,.5f),.11f),(new(-.5f,0,.86f),.02f)),.03f);
    }
    float LionCenser(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=SkyfairStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var bronze=Kiting(new("4c5a48"),new("b48c40"),.3f,2.0f,.1f,.25f);var seat=foot-far*1.95f-fh*.35f;var front=(far*.75f+fh*.8f).Normalized();var set=Stand(front,SZ);const float size=1.3f;float Up(float t)=>-2.6f*(1-Ease(t,.03f,.24f))+.12f*Crest((t-.2f)/.14f)-2.8f*Ease(t,1.72f,1.94f);
        // A bronze lion sits on an incense pot. It draws in, breathes out, and the smoke ties itself round his eyes.
        Flesh(f,null,"Incense pot",()=>Of("skyfair pot",KfPot,new(-.78f,-.9f,-.2f),new(.78f,.9f,1.16f),.0345f,p=>{float o=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);bool band=MathF.Abs(p.Z-.62f)<.055f||p.Z>.86f;bool key=p.Z>.68f&&p.Z<.82f&&o>.4f&&Frac(a*3.4f)<.45f;return new(p.Z>.9f&&o<.4f?1:0,band||key||p.Z<.16f?.85f:0,MathF.Abs(p.Y)>.6f?.4f:0);}),bronze,.03f,1.96f,t=>Put(seat+SZ*Up(t),set,size),.03f,.1f);
        float Draw(float t)=>.1f*Ease(t,.34f,.56f)*(1-Ease(t,.58f,.66f))-.07f*Ease(t,.6f,.68f)*(1-Ease(t,1.1f,1.4f));
        Flesh(f,null,"Incense lion",()=>Of("skyfair lion",KfLion,new(-.82f,-.52f,-.14f),new(.76f,.52f,1.32f),.0315f,p=>{var h=p-new Vector3(.22f,0,.84f);bool eye=h.X>.18f&&MathF.Abs(MathF.Abs(h.Y)-.1f)<.05f&&MathF.Abs(h.Z-.055f)<.04f;bool maw=h.X>.16f&&MathF.Abs(h.Y)<.12f&&MathF.Abs(h.Z+.09f)<.06f;bool mane=h.X<.04f&&new Vector2(h.Y,h.Z).Length()>.2f||p.X<-.44f;return new(eye||maw?1:0,mane?.8f:0,mane&&MathF.Sin(h.Y*34)*MathF.Sin(h.Z*34)>.3f?.6f:0);}),bronze,.03f,1.96f,t=>Put(seat+SZ*(Up(t)+.94f*size),set*new Basis(SY,-Draw(t)*2.4f),size*(1.05f+Draw(t))),.03f,.1f,(q,t)=>q.SetShaderParameter("ember",.2f+.9f*Ease(t,.4f,.62f)*(1-Ease(t,1.2f,1.5f))));
        var jaws=seat+SZ*((.94f+.8f)*size)+front*(.6f*size);var eyes=crown-SZ*.75f;float R(float v)=>.86f-.42f*v;
        Vector3 Road(float t){float u=(t-.6f)/.62f;if(u<.3f){float w=u/.3f;var start=eyes+(-far*R(0));return jaws.Lerp(start,w)+SZ*(.45f*Crest(w))+fh*(.3f*Crest(w));}float v=Math.Clamp((u-.3f)/.7f,0,1);float a=v*MathF.Tau*2f;return eyes+(-far*MathF.Cos(a)+fh*MathF.Sin(a))*(R(v)+.1f*MathF.Sin(a*1.5f+1))+SZ*(.42f-.4f*v+.2f*MathF.Sin(a+.8f));}
        for(int k=0;k<2;k++){int kk=k;InkStroke(f,"Smoke goes round",t=>Road(t-.05f*kk)+SZ*(.2f*kk-.08f),t=>(Math.Clamp(t-.42f,.6f,1.216f),Math.Clamp(t,.604f,1.22f)),face,SZ,.13f-.05f*k,.36f,.6f,s.Resisted?1.34f:1.9f,(KfPearl,new("8fa2ae"),new("46525e")));}
        for(int k=0;k<5;k++){float go=.58f+.05f*k;Fume(f,null,"Incense",LowBank,(new("8d9aa4"),KfPearl,KfVolt),.75f,go,go+.6f,t=>{float u=(t-go)/.6f;return Put(jaws.Lerp(eyes+x*(.3f*MathF.Sin(k*2.1f)),Ease(u,0,.8f))+SZ*(.35f*Crest(u)),new Basis(SZ,k+t*3),.4f+.22f*u);});}
        HcBurst(c,HcWorld(m,.8f),hit,4.8f,10);Pop(f.Light("Smoke shuts",eyes+face*.7f,3.6f,KfWhite,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,eyes,far+SZ*.3f,1.4f,9,KfPearl,hit,.14f);Heave(c,m,hit,.0f,far,.1f,.16f,.8f);HcLamp(f.Hub("Censer lamp",jaws+fh*.8f),c,new("ffd9a0"),4,.6f,.5f,1.6f);TurfKick(f,seat,.1f,7,.8f);
        // Its own weight goes over to him whether or not the smoke holds.
        var mine=HcChest(c,self)+face*.44f;var his=HcChest(c,m)+face*.44f;InkStroke(f,"Weight is passed",t=>mine.Lerp(his,Ease(t,.76f,1.2f))+SZ*(1.0f*Crest(Ease(t,.76f,1.2f))),t=>(Math.Clamp(t-.09f,.76f,1.196f),Math.Clamp(t,.764f,1.2f)),face,SZ,.09f,.2f,.76f,1.38f,(EmberHot,EmberRed,new("4a1a10")));
        return 0;
    }

    // ── Tailwind Arc · the storm junk ────────────────────────────────────────
    static float KfHull(Vector3 p)
    {
        // A small junk, bow at +X, high at both ends, its deck near Z = 0.
        float q=p.X/1.35f,e=MathF.Min(1,MathF.Abs(q));float low=-.42f+.34f*q*q*q*q+.1f*MathF.Max(0,q),deck=.04f+.3f*q*q+(q<0?.12f*q*q:0);float w=.4f*MathF.Pow(MathF.Max(0,1-MathF.Pow(e,q>0?2.6f:5f)),.6f)*(.5f+.5f*Ease(p.Z,low,low+.35f))+.02f;float d=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,MathF.Max(low-p.Z,p.Z-deck)),MathF.Abs(p.X)-1.36f)*.6f;d=Bite(d,Slab(p,new(.05f,0,.18f),new(.85f,.26f,.16f),.03f),.02f);
        d=Join(d,Slab(p,new(-.98f,0,.42f),new(.28f,.27f,.18f),.03f),.02f);d=Join(d,Slab(p,new(-.98f,0,.64f),new(.36f,.34f,.035f),.02f),.02f);foreach(var(x,h)in new[]{(.78f,1.25f),(.05f,1.75f),(-.72f,1.35f)})d=Join(d,Rod(p,new(x,0,-.1f),new(x-.04f,0,h),.045f,.028f),.02f);return Join(d,Rod(p,new(1.2f,0,.3f),new(1.62f,0,.52f),.04f,.02f),.02f);
    }
    static float KfSailEdge(Vector2 q)=>KfPoly(q,new(-.24f,.0f),new(.62f,.06f),new(.7f,.7f),new(.34f,1.32f),new(-.18f,1.5f));
    static float KfSail(Vector3 p){float y=p.Y-.2f*MathF.Sin(Math.Clamp((p.X+.24f)/.94f,0,1)*MathF.PI);float d=MathF.Max(MathF.Abs(y)-.028f,KfSailEdge(new(p.X,p.Z)))*.8f;var q=new Vector3(p.X,y,p.Z);for(int j=0;j<6;j++){float z=.03f+.24f*j;float r=j<4?.72f:j==4?.6f:.42f;d=Join(d,Rod(q,new(-.27f,0,z-.02f),new(r,0,z+.05f+.02f*j),.034f,.03f),.01f);}return d;}
    float StormJunk(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,gybe=1.4f;
        var f=WakeRoom(c,2.8f);int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var run=(x+fh*.12f).Normalized();run=(run with{Z=0}).Normalized();
        var hull=Kiting(KfLacquer,KfGold,.25f,1.6f,.1f);var cloth=Kiting(KfRed,new("d9a34a"),.15f,1.2f,.03f);const float size=1.6f;var lane=mid-fh*2.05f+SZ*1.3f;
        // A junk sails in behind them on its own bank of cloud. Its sails slam over and the whole wind lands on their backs.
        Vector3 At(float t){float go=-6.4f+6.2f*Ease(t,.05f,1.3f)+.25f*Ease(t,1.3f,2.0f);float away=Ease(t,2.0f,2.7f);return lane+run*(go+3.6f*away*away)+SZ*(.09f*MathF.Sin(t*5)+2.8f*away*away);}Basis Set(float t)=>Stand(run,SZ)*new Basis(SY,.06f*MathF.Sin(t*5+1)-.32f*Ease(t,2.0f,2.5f))*new Basis(SX,.05f*MathF.Sin(t*4)-.2f*Near(MathF.Abs(t-gybe-.08f),.12f));
        Flesh(f,null,"Storm junk",()=>Of("skyfair junk",KfHull,new(-1.5f,-.56f,-.56f),new(1.76f,.56f,1.88f),.0445f,p=>{float q=p.X/1.35f;float strake=Frac((p.Z-.25f*q*q)*6.5f);var e=new Vector2(p.X-1.0f,p.Z-.1f).Length();bool eye=p.X>.78f&&e<.13f&&MathF.Abs(p.Y)>.03f;return new(p.X<-.75f&&p.Z>.32f&&p.Z<.52f&&MathF.Abs(p.X+.98f)<.12f?1:0,eye&&e>.055f?1:!eye&&(p.Z>.02f+.28f*q*q&&p.Z<.5f&&p.X>-.65f||MathF.Abs(p.Z-.64f)<.06f&&p.X<-.6f)?.85f:0,eye?0:strake<.16f?.7f:0);}),hull,.05f,2.72f,t=>Put(At(t),Set(t),size),.06f,.2f);
        float Swing(float t)=>-.62f+1.35f*Ease(t,gybe,gybe+.1f)+.08f*MathF.Sin((t-1.5f)*24)*MathF.Exp(-5*MathF.Max(0,t-1.5f))*(t>1.5f?1:0);foreach(var(mx,mz,g)in new[]{(.78f,.34f,.62f),(.05f,.28f,1.0f),(-.72f,.72f,.5f)})Flesh(f,null,"Ribbed sail",()=>Of("skyfair sail",KfSail,new(-.38f,-.14f,-.1f),new(.86f,.34f,1.64f),.0285f,p=>{float z=(p.Z-.03f)/.24f;bool rib=MathF.Abs(z-MathF.Round(z))<.16f;return new(0,rib?.9f:0,!rib&&MathF.Sin(p.X*17+MathF.Floor(z)*2)>.86f?.5f:0);}),cloth,.05f,2.72f,t=>Put(At(t)+Set(t)*new Vector3(mx,0,mz)*size,Set(t)*new Basis(SZ,Swing(t)),size*g*1.05f),.06f,.2f);
        foreach(var(j,px,g)in new[]{(0,1.3f,.85f),(1,.35f,1.05f),(2,-.65f,1.0f),(3,-1.5f,.8f)})KfCloudAt(f,j%2==0?new("6f9cc0"):new("8a94b8"),.05f,2.72f,t=>Put(At(t)+run*(px*size)+fh*.45f-SZ*(.62f+.06f*MathF.Sin(t*7+j*2)),Stand(face,ScreenUp(face))*new Basis(SX,.08f*MathF.Sin(t*6+j)),g*1.05f));
        for(int k=0;k<4;k++){float go=.4f+.22f*k;Fume(f,null,"Wake",LowBank,(new("8aa0b4"),KfPearl,KfVolt),.7f,go,go+.8f,t=>Put(At(go)-run*1.9f-SZ*.6f-run*(.5f*(t-go)),new Basis(SZ,k+t),.9f+.5f*(t-go)));}
        Pop(f.Light("Sails slam",lane+SZ*1.6f+face*.6f,3.6f,KfWhite,Surface.Starburst,.95f),gybe+.05f,.16f);KfBolt(f,face,lane+SZ*5.4f+x*.8f,lane+SZ*2.7f,gybe+.02f,.13f,4);
        for(int k=0;k<8;k++){float o=-3.0f+.86f*k;float go=gybe+.05f+.01f*(k%3);var a=lane+run*(o*.55f)+SZ*(.4f+.5f*(k%3));var b=mid+run*o+fh*2.7f+SZ*(.5f+.4f*(k%3));InkStroke(f,"Wind off the sails",t=>a.Lerp(b,(t-go)/.3f)+SZ*(.18f*MathF.Sin(t*21+k)),t=>(Math.Clamp(t-.15f,go,go+.296f),Math.Clamp(t,go+.004f,go+.3f)),face,SZ,.19f,.3f,go,go+.6f,KfWind);}
        Brief(f.Floor("Wind ring",mid+fh*.5f+SZ*.06f,9f,KfWhite,Surface.Wave,.95f),hit,.5f,.14f);HcLamp(f.Hub("Junk lamp",mid+SZ*1.6f+fh*1.2f),c,KfVolt,6,.6f,gybe,2.1f);
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];float t0=hit+.015f*j;var chest=HcChest(c,m);HcBurst(c,HcWorld(m),t0,5.2f,11);Pop(f.Light("Wind lands",chest+face*.6f,3.8f,KfWhite,Surface.Starburst,1),t0-.01f,.18f);Slivers(f,chest,fh+SZ*.3f,1.7f,12,KfPearl,t0,.15f);Stagger(c,m,t0,fh,.5f,.55f,.8f);TurfKick(f,HcFoot(c,m)with{Z=0},t0,6,.9f);}
        var mine=HcChest(c,self);foreach(int k in new[]{-1,1})InkStroke(f,"Tail wind",t=>(lane-run*.8f+SZ*.8f).Lerp(mine,Ease(t,1.68f,1.96f))+SZ*(1.0f*Crest(Ease(t,1.68f,1.96f))+.25f*k),t=>(Math.Clamp(t-.13f,1.68f,1.956f),Math.Clamp(t,1.684f,1.96f)),face,SZ,.13f,.24f,1.68f,2.2f,KfWind);Pop(f.Light("Wind behind it",mine+face*.7f,2.8f,AquaEdge.Lightened(.4f),Surface.Starburst,.95f),1.96f,.2f);
        return 0;
    }

    // ── Storm Knot · the endless knot ────────────────────────────────────────
    static float KfEndless(Vector3 p)
    {
        // Three cords each way, woven over and under, with a loop at every turn. It stands on a corner, its face to +X.
        float u=(p.Y+p.Z)*.7071f,v=(p.Z-p.Y)*.7071f;const float g=.085f,s=.4f,e=.56f;float d=1e9f;
        for(int i=-1;i<=1;i++){float wu=.07f*MathF.Cos(MathF.PI*(v/s+i));d=MathF.Min(d,MathF.Sqrt((u-i*s)*(u-i*s)+(p.X-wu)*(p.X-wu)+MathF.Pow(MathF.Max(0,MathF.Abs(v)-e),2))-g);float wv=-.07f*MathF.Cos(MathF.PI*(u/s+i));d=MathF.Min(d,MathF.Sqrt((v-i*s)*(v-i*s)+(p.X-wv)*(p.X-wv)+MathF.Pow(MathF.Max(0,MathF.Abs(u)-e),2))-g);}
        float Loop(float a,float b){float q=MathF.Sqrt(a*a+b*b)-s*.5f;return MathF.Max(MathF.Sqrt(q*q+p.X*p.X)-g,-b);}
        d=MathF.Min(d,MathF.Min(Loop(u-.5f*s,v-e),Loop(u+.5f*s,-v-e)));d=MathF.Min(d,MathF.Min(Loop(v+.5f*s,u-e),Loop(v-.5f*s,-u-e)));
        foreach(var(a,b)in new[]{(1,1),(-1,1),(1,-1),(-1,-1)}){float qa=u*a-e-.1f,qb=v*b-e-.1f;float q=MathF.Sqrt(qa*qa+qb*qb)-.22f;if(a!=b||true)d=MathF.Min(d,MathF.Max(MathF.Sqrt(q*q+p.X*p.X)-g*.9f,-(qa+qb)-.18f));}return d*.85f;
    }
    static float KfTassel(Vector3 p){float a=MathF.Atan2(p.Y,p.X),o=new Vector2(p.X,p.Y).Length();float d=Join(Egg(p,default,new(.1f,.1f,.11f)),Hoop(p,new(0,0,-.1f),SZ,.075f,.03f),.02f);return Join(d,MathF.Max(o-.075f-.1f*Ease(-p.Z,.1f,.7f)+.018f*MathF.Cos(a*11),MathF.Max(p.Z+.08f,-p.Z-.78f-.03f*MathF.Sin(a*5)))*.8f,.02f);}
    float EndlessKnot(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var cord=Kiting(new("8e2418"),new("b98a3a"),.3f,1.2f,.04f);var spot=chest-far*1.9f-fh*.8f+SZ*1.25f;
        // The knot hangs loose beside him with its ends round him three times. When it is pulled, everything on the cord shuts at once.
        float Pull(float t)=>.18f*Ease(t,.95f,1.15f)+.82f*MathF.Pow(Ease(t,1.38f,hit),1.6f);Vector3 At(float t)=>spot+SZ*(3.8f*(1-Ease(t,.04f,.36f))+.07f*MathF.Sin(t*5)+4.4f*Ease(t,2.44f,2.72f))-far*(.25f*Pull(t));Basis Set(float t)=>Stand((face+far*.12f).Normalized(),ScreenUp(face))*new Basis(SX,.05f*MathF.Sin(t*4)+.06f*MathF.Sin(t*70)*Near(MathF.Abs(t-hit-.04f),.12f));float Size(float t)=>1.62f-.72f*Pull(t);
        Flesh(f,null,"Endless knot",()=>Of("skyfair endless",KfEndless,new(-.24f,-1.32f,-1.32f),new(.24f,1.32f,1.32f),.0345f,p=>{return new(0,p.X>.11f?.75f:0,p.X<.02f?.6f:0);}),cord,.04f,2.74f,t=>Put(At(t),Set(t),Size(t)),.05f,.1f,(q,t)=>q.SetShaderParameter("ember",.15f+1.4f*Ease(t,1.36f,1.56f)*(1-Ease(t,1.8f,2.2f))));
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Tassel",()=>Of("skyfair tassel",KfTassel,new(-.24f,-.24f,-.9f),new(.24f,.24f,.16f),.0205f,p=>new(0,p.Z>-.14f?.9f:0,MathF.Cos(MathF.Atan2(p.Y,p.X)*11)>.5f?.5f:0)),Kiting(new("a87a2c"),KfRed,.1f,1.2f,.04f),.04f,2.74f,t=>Put(At(t)-SZ*(1.02f*Size(t))+x*(.2f*kk*Size(t)),new Basis(face,.18f*MathF.Sin(t*6+kk))*Stand(fh,SZ),1.15f),.05f,.1f);}
        for(int k=0;k<3;k++){int kk=k;float go=.42f+.12f*k;Vector3 Ring(float t)=>foot+SZ*(.62f+.42f*kk+.12f*MathF.Sin(t*4+kk)*(1-Pull(t))+4.4f*Ease(t,2.44f,2.72f));float Rad(float t)=>1.25f-.12f*kk-(.78f-.1f*kk)*Pull(t);Basis Tilt(float t)=>new Basis(x,(.22f*(1-kk))*(1-.6f*Pull(t)))*new Basis(SZ,t*(1.4f+kk)*(1-Pull(t)));
            Flesh(f,null,"Cord round him",()=>Of("skyfair ring",p=>Hoop(p,default,SZ,1,.085f)+.012f*MathF.Sin(MathF.Atan2(p.Y,p.X)*30),new(-1.2f,-1.2f,-.2f),new(1.2f,1.2f,.2f),.0415f,p=>{return new(0,p.Z>.045f?.75f:0,p.Z<-.04f?.6f:0);}),cord,go,2.6f,t=>new(Tilt(t)*Basis.FromScale(new Vector3(Rad(t),Rad(t),.95f)),Ring(t)),.08f,.12f,(q,t)=>q.SetShaderParameter("ember",.15f+1.5f*Ease(t,1.4f,1.58f)*(1-Ease(t,1.85f,2.2f))));
            TreCord(f,"Cord to the knot",cord,.075f,go,2.6f,t=>(Ring(t)-far*(Rad(t)*.96f),At(t)-SZ*(.75f*Size(t))+far*((.1f+.25f*kk)*Size(t))),.1f);}
        for(int k=0;k<4;k++){float a=k*1.7f+.4f;var o=(x*MathF.Cos(a)+SZ*MathF.Sin(a)).Normalized();KfBolt(f,face,chest+o*1.5f+fh*.3f,chest+fh*.3f+o*.1f,hit+.012f*k,.09f,k+3,.15f);}KfBolt(f,face,spot+SZ*4.6f+far*.5f,spot+SZ*1.2f,1.48f,.15f,8);
        HcBurst(c,HcWorld(m),hit,5.6f,13);Pop(f.Light("Knot shuts",chest+face*.7f,4.6f,KfWhite,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest,SZ+far*.3f,1.8f,14,KfVolt,hit,.16f);Heave(c,m,hit,.16f,far,.18f,.12f,.7f);TurfKick(f,foot,hit+.02f,7,.8f);HcLamp(f.Hub("Knot lamp",chest+fh*1.2f),c,KfVolt,5,.9f,1.46f,2.2f);
        return 0;
    }

    // ── Riding the Jet · the paper crane ─────────────────────────────────────
    static float KfCraneWave(float a,float b){float r=MathF.Floor(b*4.6f);float u=Frac(a*2.3f+.5f*(r%2))-.5f,v=Frac(b*4.6f);float o=MathF.Sqrt(u*u+v*v*.3f);return MathF.Min(MathF.Abs(o-.44f),MathF.Abs(o-.24f)+.03f);}
    static float KfCrane(Vector3 p)
    {
        // Folded paper, beak at +X. The wings are other pieces.
        float d=(MathF.Abs(p.X)/.52f+MathF.Abs(p.Y)/.17f+MathF.Abs(p.Z-.02f)/.24f-1)*.12f;
        float Fold(Vector3 a,Vector3 b,float ra,float rb){float o=MathF.Max(Rod(new(p.X,0,p.Z),a,b,ra,rb),MathF.Abs(p.Y)-.035f-.25f*MathF.Max(0,ra*.4f-MathF.Abs(o2(p,a,b))));return o*.8f;}
        static float o2(Vector3 p,Vector3 a,Vector3 b){var w=(b-a).Normalized();var q=new Vector3(p.X,0,p.Z)-a;return (q-w*q.Dot(w)).Length();}
        d=MathF.Min(d,Fold(new(.2f,0,.02f),new(.98f,0,.66f),.12f,.04f));d=MathF.Min(d,Fold(new(.95f,0,.67f),new(1.3f,0,.5f),.055f,.008f));return MathF.Min(d,Fold(new(-.2f,0,.02f),new(-1.12f,0,.6f),.12f,.012f));
    }
    static float KfWing(Vector3 p){float z=p.Z-.1f*MathF.Abs(p.X+.04f)-.06f*p.Y;return MathF.Max(MathF.Abs(z)-.024f,KfPoly(new(p.X,p.Y),new(.36f,-.04f),new(-.02f,1.36f),new(-.3f,1.42f),new(-.44f,-.04f)))*.85f;}
    float PaperCrane(Casting c)
    {
        var s=SkyfairStudy!;if(s.Clean)return 0;
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,gain=.56f;
        var f=WakeRoom(c,2.8f);int m=s.Foe,self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,self)with{Z=0};var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var way=((foot-home)with{Z=0}).Normalized();var paper=Kiting(new("d6d2c6"),KfInk,.12f,1.1f,.03f);
        // A foe jumps ahead. A printed sheet folds itself up beside the serpent, catches the same wind and overtakes him.
        Pop(f.Light("Foe jumps ahead",HcCrown(c,m)+SZ*.44f+x*.5f+face*.5f,2.4f,AquaEdge.Lightened(.4f),Surface.Starburst,.95f),gain,.18f);
        var perch=home+way*2.0f+fh*.35f+SZ*1.9f;const float size=1.45f;
        Flesh(f,null,"Printed sheet",()=>Of("skyfair sheet",p=>MathF.Max(MathF.Abs(p.X-.05f*MathF.Sin(p.Y*4)*MathF.Cos(p.Z*3))-.022f,MathF.Max(MathF.Abs(p.Y),MathF.Abs(p.Z))-.82f)*.85f,new(-.14f,-.9f,-.9f),new(.14f,.9f,.9f),.0285f,p=>new(0,KfCraneWave(p.Y,p.Z)<.07f?.9f:0,MathF.Abs(MathF.Abs(p.Y)-MathF.Abs(p.Z))<.02f?.4f:0)),paper,.1f,1.06f,t=>{float u=Ease(t,.72f,1.04f);return new(Stand(face,ScreenUp(face))*new Basis(SX,.785f*Ease(t,.5f,.74f)+.1f*MathF.Sin(t*5))*Basis.FromScale(new Vector3(1+u*3,1-.72f*Ease(t,.62f,.82f),1-.62f*Ease(t,.82f,1.04f))*1.3f),perch+SZ*(1.6f*(1-Ease(t,.1f,.34f))+.06f*MathF.Sin(t*6)));},.04f,.05f);
        Vector3 Path(float t){if(t<1.24f)return perch+SZ*(.1f*MathF.Sin(t*6)-.18f*Ease(t,1.12f,1.24f))-way*(.4f*Ease(t,1.08f,1.24f));float u=(t-1.24f)/(hit-1.24f);var a=perch-way*.4f-SZ*.18f;var w=(chest-a);var o=SZ.Cross(w).Normalized();if(o.Dot(x)>0)o=-o;if(u<=1){float v=u*(.35f+.65f*u);return a.Lerp(chest,v)+o*(1.5f*Crest(v))+SZ*(.8f*Crest(v));}float z=t-hit;return chest+way*(3.0f*z)-o*(1.4f*z)+SZ*(3.4f*z+1.5f*z*z);}
        Vector3 Dir(float t)=>t<1.24f?(way+SZ*.08f).Normalized():(Path(t+.012f)-Path(t-.012f)).Normalized();Basis Set(float t){var w=t<1.24f?Dir(t):Dir(1.24f).Lerp(Dir(t),Ease(t,1.24f,1.34f)).Normalized();if(t<1.02f)w=w.Rotated(SZ,-2.2f*(1-Ease(t,.9f,1.2f)));return Stand(w,(SZ-w*w.Z).Normalized())*new Basis(SX,.3f*MathF.Sin(t*7)*Ease(t,1.24f,1.4f));}
        void Crane(string name,float g,float from,float until,Func<float,Transform3D> pose,float phase,Func<float,float> spread){Flesh(f,null,name,()=>Of("skyfair crane",KfCrane,new(-1.26f,-.28f,-.32f),new(1.44f,.28f,.86f),.0285f,p=>new(0,p.X<-.95f?.9f:0,p.X>1.1f?.8f:MathF.Abs(p.Y)<.012f?.4f:0)),paper,from,until,pose,.04f,.1f);foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,name+" wing",()=>Of("skyfair wing "+kk,p=>KfWing(new(p.X,p.Y*kk,p.Z)),new(-.54f,kk>0?-.14f:-1.54f,-.12f),new(.46f,kk>0?1.54f:.14f,.26f),.0225f,p=>new(0,p.Y*kk>.35f&&KfCraneWave(p.X,p.Y*kk)<.07f||p.Y*kk>1.24f?.9f:0,MathF.Abs(p.X+.04f)<.02f?.4f:0)),paper,from,until,t=>{var q=pose(t);float up=spread(t)+.12f+.34f*MathF.Sin(t*24+phase)*Ease(t,1.06f,1.16f);return q*new Transform3D(new Basis(SX,kk*up),new(.02f,.05f*kk,.1f));},.04f,.1f);}}
        Crane("Paper crane",size,.98f,2.3f,t=>Put(Path(t),Set(t),size*(.55f+.45f*Ease(t,.98f,1.1f))),0,t=>1.35f*(1-Ease(t,1.02f,1.18f)));
        for(int j=0;j<4;j++){int jj=j;float late=.035f*(1+j/2);int k=j%2*2-1;Crane("Little crane",.5f,1.1f+.02f*j,2.3f,t=>{var w=Set(t-late);return Put(Path(t-late)+w.Y*(k*(.75f+.5f*(jj/2)))-w.X*(.7f+.5f*(jj/2))+SZ*(.08f*MathF.Sin(t*9+jj)),w,.5f);},j,_=>0);}
        foreach(int k in new[]{-1,1})InkStroke(f,"Slipstream",t=>Path(t)+Set(t).Y*(1.5f*k)-Set(t).X*.3f,t=>(Math.Clamp(t-.16f,1.24f,hit+.1f),Math.Clamp(t,1.244f,hit+.12f)),face,SZ,.08f,.26f,1.24f,hit+.4f,KfWind);
        HcBurst(c,HcWorld(m),hit,5.4f,12);Pop(f.Light("Crane lands",chest+face*.7f,4.2f,KfWhite,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest,way+SZ*.4f,1.7f,13,KfPearl,hit,.15f);Stagger(c,m,hit,way,.42f,.48f,.75f);TurfKick(f,foot,hit+.02f,5,.7f);HcLamp(f.Hub("Crane lamp",chest+fh*1.1f),c,KfVolt,5,.6f,hit-.05f,2.1f);
        var mine=HcChest(c,self);InkStroke(f,"Wind comes back",t=>chest.Lerp(mine,Ease(t,1.66f,1.92f))+SZ*(1.0f*Crest(Ease(t,1.66f,1.92f))),t=>(Math.Clamp(t-.12f,1.66f,1.916f),Math.Clamp(t,1.664f,1.92f)),face,SZ,.14f,.22f,1.66f,2.14f,(KfWhite,AquaEdge,new("123c5a")));Pop(f.Light("Serpent gains",mine+face*.7f,2.8f,AquaEdge.Lightened(.4f),Surface.Starburst,.95f),1.92f,.18f);
        if(s.Improved){int ally=s.Other;var to=HcChest(c,ally);InkStroke(f,"Some goes to a friend",t=>mine.Lerp(to,Ease(t,1.96f,2.12f))+SZ*(.6f*Crest(Ease(t,1.96f,2.12f))),t=>(Math.Clamp(t-.1f,1.96f,2.116f),Math.Clamp(t,1.964f,2.12f)),face,SZ,.12f,.2f,1.96f,2.32f,(KfWhite,AquaEdge,new("123c5a")));Pop(f.Light("Friend gains",to+face*.7f,2.2f,AquaEdge.Lightened(.4f),Surface.Starburst,.95f),2.12f,.16f);}
        return 0;
    }

    // ── Broken Squall · the pinwheels ────────────────────────────────────────
    static float KfVanes(Vector3 p){float o=new Vector2(p.Y,p.Z).Length(),s=Frac(MathF.Atan2(p.Z,p.Y)/MathF.Tau*8+4);float x=.42f*s*s*o;float d=MathF.Max(MathF.Abs(p.X-x)-.03f,MathF.Max(o-1.0f+.34f*s,(.07f-s)*o*.785f))*.62f;return MathF.Min(d,Egg(p,new(.06f,0,0),new(.12f,.13f,.13f)));}
    static ArrayMesh KfVaneMesh()=>Of("skyfair vanes",KfVanes,new(-.16f,-1.12f,-1.12f),new(.52f,1.12f,1.12f),.0305f,p=>{float o=new Vector2(p.Y,p.Z).Length(),w=MathF.Atan2(p.Z,p.Y)/MathF.Tau*8+4,s=Frac(w);return new(o<.14f?.6f:0,o<.14f||((int)w&1)==0&&s<.8f?.95f:0,s>.8f?.55f:0);});
    float Pinwheels(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,part=1.14f;
        var f=WakeRoom(c,2.8f);int self=c.Who.Id;var party=F33Allies(c).ToArray();var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(party.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/party.Length)with{Z=0};var foes=(WatchWay(c,HcFoesOne(c))with{Z=0}).Normalized();
        var paper=Kiting(KfRed,new("d8b878"),.15f,1.1f,.03f);var cane=Kiting(KfBamboo,new("c8b070"),.1f,1.6f,.05f);var seat=mid+foes*3.0f;var hub=seat+SZ*2.25f;var look=(face+SZ*.0f).Normalized();
        ArrayMesh Pole()=>Of("skyfair pole",p=>Join(MathF.Max(new Vector2(p.X,p.Y).Length()-.05f,MathF.Abs(p.Z-.5f)-.5f),MathF.Min(Hoop(p,new(0,0,.33f),SZ,.05f,.02f),Hoop(p,new(0,0,.68f),SZ,.05f,.02f)),.01f),new(-.12f,-.12f,-.06f),new(.12f,.12f,1.06f),.0165f,p=>new(0,MathF.Abs(p.Z-.33f)<.03f||MathF.Abs(p.Z-.68f)<.03f?.8f:0,0));
        // One great pinwheel takes the squall in and breaks in three. Each friend gets a piece of it to stand behind them.
        float Rise(float t)=>-3.4f*(1-Ease(t,.04f,.32f));float Spin(float t)=>9*Ease(t,.3f,1.1f)*MathF.Max(0,t-.3f)*1.6f;
        Flesh(f,null,"Great pinwheel",KfVaneMesh,paper,.04f,part+.02f,t=>Put(hub+SZ*Rise(t)+look*.15f,Stand(look,ScreenUp(face))*new Basis(SX,-Spin(t)),1.42f+.12f*Near(MathF.Abs(t-part),.1f)),.04f,.03f,(q,t)=>q.SetShaderParameter("ember",.1f+.8f*Ease(t,.7f,part)));Flesh(f,null,"Great pole",Pole,cane,.04f,1.5f,t=>new(Basis.FromScale(new Vector3(1.5f,1.5f,2.3f)),seat+SZ*(Rise(t)-2.8f*Ease(t,part+.1f,1.46f))),.04f,.1f);TurfKick(f,seat,.08f,7,.8f);
        for(int k=0;k<7;k++){float go=.42f+.09f*k,a=k*2.4f;var from=hub+(x*MathF.Cos(a)+SZ*(.6f*MathF.Sin(a)))*3.0f-fh*1.2f;InkStroke(f,"Squall goes in",t=>{float u=(t-go)/.34f;return from.Lerp(hub,u)+(-x*MathF.Sin(a)+SZ*MathF.Cos(a))*(.8f*Crest(u));},t=>(Math.Clamp(t-.17f,go,go+.336f),Math.Clamp(t,go+.004f,go+.34f)),face,SZ,.12f,.24f,go,go+.5f,KfWind);}
        Pop(f.Light("Pinwheel breaks",hub+face*.7f,4.4f,KfWhite,Surface.Starburst,1),part-.01f,.2f);Slivers(f,hub,SZ,1.8f,14,KfRed.Lightened(.3f),part,.16f);HcLamp(f.Hub("Squall lamp",hub+fh*.8f),c,KfWhite,6,.6f,part-.1f,2.0f);
        for(int j=0;j<party.Length;j++){int jj=j,m=party[j];float land=hit+.02f*j;var foot=HcFoot(c,m)with{Z=0};var crown=HcCrown(c,m);var chest=HcChest(c,m);var post=foot-x*1.1f-fh*.55f;var top=post+SZ*1.75f;
            Vector3 At(float t){float u=Ease(t,part,land);return hub.Lerp(top,u)+SZ*(.9f*Crest(u))+(x*(jj-1))*(.7f*Crest(u))-SZ*(3.2f*Ease(t,2.44f,2.7f));}Flesh(f,null,"Small pinwheel",KfVaneMesh,Kiting(j==1?new("24566a"):KfRed,new("d8b878"),.15f,1.1f,.03f),part,2.72f,t=>Put(At(t)+look*.12f,Stand(look,ScreenUp(face))*new Basis(SX,-Spin(part)-(t-part)*16),.42f+.24f*Ease(t,part,land)),.03f,.08f,(q,t)=>q.SetShaderParameter("ember",.1f+.8f*Near(MathF.Abs(t-land),.2f)));
            Flesh(f,null,"Small pole",Pole,cane,land-.18f,2.72f,t=>new(Basis.FromScale(new Vector3(1,1,1.75f)),post+SZ*(-1.8f*(1-Ease(t,land-.18f,land))-3.2f*Ease(t,2.44f,2.7f))),.03f,.08f);TurfKick(f,post,land-.12f,3,.4f);
            foreach(int k in new[]{-1,0,1})InkStroke(f,"Pinwheel blows",t=>top.Lerp(chest+x*1.7f+SZ*(.3f*k+.5f),(t-land)/.3f)+SZ*(.16f*MathF.Sin(t*19+k)),t=>(Math.Clamp(t-.15f,land,land+.296f),Math.Clamp(t,land+.004f,land+.3f)),face,SZ,.11f,.22f,land,land+.5f,KfWind);
            var tag=chest+face*.43f;Slivers(f,tag,x+SZ*.3f,1.3f,9,EmberHot,land,.13f);Pop(f.Light("Weight is blown off",tag+face*.5f,2.8f,KfWhite,Surface.Starburst,.95f),land-.01f,.18f);Brief(f.Floor("Haste ring",foot+SZ*.06f,3.2f,MoonIce,Surface.Wave,.95f),land,.45f,.12f);
            }
        return 0;
    }
    int HcFoesOne(Casting c)=>SkyfairStudy!.Foe;

    // ── Pressure Drop · the temple roof ──────────────────────────────────────
    static (float H,float E,bool Side) KfRoofAt(float ax,float ay){float ex=ax/1.12f,ey=MathF.Max(0,ay-.72f)/.92f;float e=MathF.Max(ex,ey);float h=.92f*MathF.Pow(MathF.Max(0,1-e),1.35f)+.34f*MathF.Pow(Math.Clamp(ex*ey,0,1.2f),2.2f);return (h,e,ex>ey);}
    static float KfRoof(Vector3 p)
    {
        float ax=MathF.Abs(p.X),ay=MathF.Abs(p.Y);var q=new Vector3(ax,ay,p.Z);var(h,e,sx)=KfRoofAt(ax,ay);float tile=.03f*MathF.Cos((sx?p.Y:p.X)*26);float d=MathF.Max(MathF.Abs(p.Z-h-tile)-.075f,e-1)*.5f;
        d=Join(d,Slab(q,new(0,0,-.02f),new(.86f,1.36f,.06f),.02f),.02f);d=Join(d,Rod(q,new(0,0,.98f),new(0,.74f,.98f),.09f,.09f),.03f);d=Join(d,Chain(q,.03f,(new(0,.72f,.98f),.09f),(new(.5f,1.15f,.42f),.07f),(new(.95f,1.5f,.3f),.065f),(new(1.12f,1.66f,.5f),.02f)),.03f);
        return Join(d,Chain(q,.03f,(new(0,.74f,1.02f),.13f),(new(0,.94f,1.16f),.11f),(new(0,.98f,1.4f),.07f),(new(0,.8f,1.56f),.05f),(new(0,.68f,1.5f),.012f)),.03f);
    }
    float RoofFalls(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,drop=1.4f;
        var f=WakeRoom(c,2.8f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};
        var tiles=Kiting(new("2c3a5c"),new("b08438"),.3f,1.6f,.1f);const float size=1.2f;var seat=mid-fh*1.15f;var set=Stand(fh,SZ);
        // There is a roof up there and nothing under it. It comes down a step, and then all the way.
        float Z(float t){if(t<drop)return 3.9f+3.6f*(1-Ease(t,.04f,.5f))-.35f*Ease(t,.86f,.96f)-.3f*Ease(t,1.18f,1.28f)+.04f*MathF.Sin(t*60)*(Near(MathF.Abs(t-.98f),.08f)+Near(MathF.Abs(t-1.3f),.08f));if(t<hit){float u=(t-drop)/(hit-drop);return Mathf.Lerp(3.25f,.22f,u*u);}return .22f+.1f*MathF.Sin((t-hit)*30)*MathF.Exp(-9*(t-hit))-2.6f*Ease(t,2.36f,2.72f);}
        Basis Set(float t)=>set*new Basis(SX,.05f*MathF.Sin(t*3)*(t<drop?1:0)+.05f*MathF.Exp(-6*MathF.Max(0,t-hit))*(t>hit?MathF.Sin((t-hit)*26):0));
        Flesh(f,null,"Temple roof",()=>Of("skyfair roof",KfRoof,new(-1.32f,-1.84f,-.2f),new(1.32f,1.84f,1.72f),.0485f,p=>{float ax=MathF.Abs(p.X),ay=MathF.Abs(p.Y);var(h,e,sx)=KfRoofAt(ax,ay);bool ridge=p.Z>h+.1f;bool under=p.Z<h-.03f;float row=Frac(e*7);return new(under?.75f:0,ridge||e>.93f?.95f:0,ridge?0:row<.18f?.6f:MathF.Cos((sx?p.Y:p.X)*26)<-.5f?.5f:0);}),tiles,.04f,2.74f,t=>Put(seat+SZ*Z(t),Set(t),size),.08f,.1f,(q,t)=>q.SetShaderParameter("ember",.15f+1.0f*Ease(t,1.0f,1.36f)*(1-Ease(t,1.8f,2.2f))));
        for(int j=0;j<4;j++){int jj=j;int kx=j%2*2-1,ky=j/2*2-1;Flesh(f,null,"Eave bell",()=>Of("skyfair bell",p=>{float o=new Vector2(p.X,p.Y).Length();float d=MathF.Max(MathF.Abs(o-.1f-.06f*MathF.Pow(Math.Clamp(-p.Z/.3f,0,1),2)*1.4f)-.022f,MathF.Max(p.Z+.02f,-p.Z-.32f));d=Join(d*.8f,Egg(p,new(0,0,-.02f),new(.12f,.12f,.07f)),.02f);return Join(d,Rod(p,new(0,0,0),new(0,0,.16f),.018f,.018f),.01f);},new(-.26f,-.26f,-.4f),new(.26f,.26f,.24f),.0185f,p=>new(0,.4f,0)),Kiting(KfGold,new("e6cf92"),.1f,1.2f,.14f,.3f),.04f,2.6f,t=>Put(seat+SZ*Z(t)+Set(t)*new Vector3(1.08f*kx,1.6f*ky,.32f)*size,Set(t)*new Basis(SX,.4f*MathF.Sin(t*11+jj)),1.2f),.08f,.1f);}
        foreach(var(at,n)in new[]{(.94f,0),(1.26f,1),(1.42f,2)})for(int k=0;k<5+n;k++){float a=k*2.4f+n;var p=mid+x*(2.5f*MathF.Cos(a))+fh*(.9f*MathF.Sin(a)-.2f);InkStroke(f,"Air is pushed down",t=>p+SZ*(3.4f-3.2f*Ease(t,at,at+.18f)),t=>(Math.Clamp(t-.1f,at,at+.176f),Math.Clamp(t,at+.004f,at+.18f)),face,x,.1f,.2f,at,at+.32f,(KfWhite,new("9ab0e8"),KfNight));}
        foreach(var m in c.Marks)foreach(float at in new[]{.96f,1.28f})Heave(c,m,at,.0f,-fh,.04f,.12f,.24f);
        for(int k=0;k<10;k++){float a=k*MathF.Tau/10;var o=(x*MathF.Cos(a)+fh*MathF.Sin(a)).Normalized();if(k%2==0)GraveDust(f,seat+o*1.9f,hit,.7f,KfVolt);TurfKick(f,seat+o*1.8f,hit,3,.8f);}
        Pop(f.Light("Roof lands",seat+fh*1.3f+SZ*.5f+face*.5f,5.0f,KfWhite,Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Pressure ring",mid+SZ*.06f,10f,KfVolt,Surface.Wave,1),hit,.55f,.14f);HcLamp(f.Hub("Roof lamp",mid+SZ*1.2f+fh*1.2f),c,KfVolt,6,.8f,1.2f,2.1f);foreach(int k in new[]{-1,1})KfBolt(f,face,seat+SZ*1.6f+x*(.9f*k),mid+x*(1.7f*k)+SZ*1.2f,hit,.1f,3+k,.15f);
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];float t0=hit+.012f*j;bool quick=j==0;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var push=((foot-seat)with{Z=0}).Normalized();HcBurst(c,HcWorld(m),t0,5.4f,12);Pop(f.Light("Pressure lands",chest+face*.6f,3.8f,KfWhite,Surface.Starburst,1),t0-.01f,.18f);Slivers(f,chest,push+SZ*.3f,1.7f,11,KfVolt,t0,.15f);Heave(c,m,t0,.05f,push,.5f,.28f,.85f);
            // Only the hasted one loses part of its bar.
            }
        return 0;
    }
}
