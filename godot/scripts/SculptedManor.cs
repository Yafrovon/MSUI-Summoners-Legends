using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Lost Banshee's casts. The furniture of the house it still haunts: scent, clock, chandelier, harp, music box, organ, roses and scissors.
public partial class Valley
{
    public MarshalCase? LamentStudy;
    static readonly Color ManSilver=new("7d8a90"),ManTarnish=new("38464a"),ManEbony=new("2c2226"),ManWalnut=new("4a3026"),ManIvory=new("d8ceb4"),ManGilt=new("b08a3c"),ManRose=new("7a2440"),ManTeal=new("4fe0d0"),ManMist=new("a8e8e8"),ManPale=new("f0fffc"),ManPlum=new("3a2648"),ManDeep=new("0e2c34"),ManSour=new("b8d84a"),ManIce=new("8cc8ea");
    static readonly (Color,Color,Color) ManInk=(ManPale,ManTeal,ManDeep);
    static RotSkin Manored(Color body,Color second,Color glow,float ember=.35f,float grain=1.4f,float gloss=.12f,float metal=0)=>new(body,second,glow,glow.Darkened(.3f),ember,grain,gloss,metal,.2f,.006f);

    // ── Hex · the scent bottle ───────────────────────────────────────────────
    static (float D,float Edge) ManCut(Vector3 p)
    {
        // An eight sided cut glass body with bevelled shoulders. Edge is how near the point is to a line between two faces.
        float a=-9,b=-9;void F(float v){if(v>a){b=a;a=v;}else if(v>b)b=v;}
        for(int k=0;k<8;k++){float t=k*MathF.Tau/8;var n=new Vector3(MathF.Cos(t),MathF.Sin(t),0);F(p.Dot(n)-.46f);F(p.Dot((n*.72f+SZ*.69f).Normalized())-.52f);F(p.Dot((n*.74f-SZ*.67f).Normalized())-.55f);}F(p.Z-.5f);F(-p.Z-.52f);return (a,a-b);
    }
    static float ManFlacon(Vector3 p){var (d,e)=ManCut(p);d+=.02f*MathF.Exp(-e*e*4000);d=Bite(d,Egg(p,new(.52f,0,-.04f),new(.12f,.17f,.22f)),.02f);d=Join(d,Slab(p,new(0,0,-.58f),new(.36f,.36f,.07f),.03f),.03f);return d;}
    static float ManSpout(Vector3 p)
    {
        // Collar, cap with a bird's head for a nozzle, and the pipe to the bulb.
        float d=Rod(p,new(0,0,.46f),new(0,0,.74f),.15f,.13f);foreach(float z in new[]{.5f,.6f,.72f})d=Join(d,Hoop(p,new(0,0,z),SZ,.16f,.04f),.02f);d=Join(d,Egg(p,new(0,0,.86f),new(.19f,.17f,.15f)),.04f);d=Join(d,Rod(p,new(.08f,0,.88f),new(.44f,0,.86f),.09f,.05f),.04f);d=Join(d,Hoop(p,new(.42f,0,.86f),SX,.06f,.03f),.02f);foreach(int k in new[]{-1,1})d=Join(d,Egg(p,new(.12f,.14f*k,.92f),Vector3.One*.05f),.01f);
        for(int k=-1;k<2;k++)d=Join(d,Chain(p,.02f,(new(-.04f,0,.96f),.05f),(new(-.16f,.1f*k,1.14f),.035f),(new(-.28f,.17f*k,1.2f+.06f*(1-Math.Abs(k))),.012f)),.02f);
        return Join(d,Chain(p,.03f,(new(-.12f,0,.84f),.055f),(new(-.36f,0,.98f),.045f),(new(-.62f,0,.86f),.045f),(new(-.74f,0,.6f),.05f)),.03f);
    }
    static float ManBulb(Vector3 p)
    {
        // A silk bulb in a net with a tassel under it. It hangs from the origin.
        float a=MathF.Atan2(p.Y,p.X);var q=p-new Vector3(0,0,-.3f);float d=Egg(q,default,new(.27f,.27f,.3f));float n=MathF.Min(MathF.Abs(MathF.Sin(a*4+q.Z*8)),MathF.Abs(MathF.Sin(a*4-q.Z*8)));d-=.022f*MathF.Exp(-n*n*40);d=Join(d,Hoop(p,new(0,0,-.02f),SZ,.08f,.045f),.02f);d=Join(d,Egg(p,new(0,0,-.66f),new(.09f,.09f,.08f)),.03f);
        float r=new Vector2(p.X,p.Y).Length();float w=.07f+.1f*Math.Clamp((-.7f-p.Z)/.4f,0,1);float t=MathF.Max(MathF.Abs(p.Z+.9f)-.2f,r-w-.016f*MathF.Sin(a*11));return Join(d,t*.8f,.02f);
    }
    float SourScent(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.72f;
        var f=WakeRoom(c,1.74f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var glass=Manored(ManPlum,new("55702a"),ManSour,.35f,.9f,.35f);var gilt=Manored(ManGilt,ManTarnish,ManMist,.25f,1.6f,.25f,.6f);var silk=Manored(ManRose,ManGilt,ManMist,.25f,2.6f,.06f);
        // The bottle comes up out of the air beside the foe, turns its beak to the face and the bulb is pressed by nobody.
        const float size=1.12f;var place=chest-far*2.05f+fh*.35f-SZ*.55f;var look=(far*.97f-fh*.25f).Normalized();
        float Press(float t)=>MathF.Max(.55f*Crest((t-.36f)/.16f),Crest((t-.58f)/.3f)>0&&t>.58f?MathF.Sin(MathF.PI*Math.Clamp((t-.58f)/.34f,0,1)):0);
        Transform3D Set(float t){float rise=Ease(t,.04f,.3f);float kick=Press(t);return Put(place+SZ*(-1.1f*(1-rise)+.05f*MathF.Sin(t*7)+.06f*kick)-look*(.12f*kick)-SZ*(1.3f*Ease(t,1.42f,1.7f)),new Basis(SZ,1.6f*(1-Ease(t,.04f,.34f)))*Stand(look,SZ)*new Basis(SY,.16f-.12f*kick),size);}
        Flesh(f,null,"Scent bottle",()=>Of("manor flacon",ManFlacon,new(-.62f,-.62f,-.74f),new(.62f,.62f,.62f),.0225f,p=>{var (e,g)=ManCut(p);float top=.06f+.03f*MathF.Sin(p.X*9+p.Y*5);return new(g<.03f?.75f:MathF.Abs(p.Z-top)<.025f?.9f:p.Z<top&&p.Z>-.46f?.14f+.2f*MathF.Max(0,MathF.Sin(p.X*8+p.Z*6)*MathF.Sin(p.Y*8-p.Z*5)):0,p.Z<.06f+.03f*MathF.Sin(p.X*9+p.Y*5)?1:0,p.Z<-.5f?.9f:0);}),glass,.04f,1.68f,Set,.07f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.5f*Press(t)));
        Flesh(f,null,"Spout",()=>Of("manor spout",ManSpout,new(-.86f,-.3f,.24f),new(.56f,.3f,1.4f),.0195f,p=>new((p-new Vector3(.12f,0,.92f)).Abs().DistanceTo(new(0,.15f,0))<.05f?1:0,MathF.Sin(p.Z*40)>.75f?.7f:0,0)),gilt,.06f,1.68f,Set,.07f,.14f);
        Flesh(f,null,"Silk bulb",()=>Of("manor bulb",ManBulb,new(-.36f,-.36f,-1.18f),new(.36f,.36f,.12f),.0205f,p=>{float a=MathF.Atan2(p.Y,p.X);float n=MathF.Min(MathF.Abs(MathF.Sin(a*4+(p.Z+.3f)*8)),MathF.Abs(MathF.Sin(a*4-(p.Z+.3f)*8)));return new(p.Z>-.62f&&n<.12f?.3f:0,p.Z<-.6f||n<.16f?.95f:0,0);}),silk,.08f,1.68f,t=>{var b=Set(t);float k=Press(t);return new(b.Basis*new Basis(SY,-.16f+.25f*k)*Basis.FromScale(new Vector3(1-.42f*k,1+.12f*k,1-.05f*k)),b*new Vector3(-.74f,0,.6f));},.07f,.14f);
        Vector3 Beak(float t)=>Set(t)*new Vector3(.5f,0,.86f);var goal=HcCrown(c,m)-SZ*.45f+face*.15f;
        // One small trial puff, then the whole breath.
        var tone=(new Color("5f7a30"),new Color("c4dc78"),ManPale);
        for(int j=0;j<3;j++){int jj=j;float at=.4f+.02f*j;Fume(f,null,"Trial puff",LowBank,tone,.7f,at,at+.3f,t=>Put(Beak(at)+look*(.2f+.9f*(t-at)*(1+.4f*jj))+SZ*(.1f*jj),new Basis(SZ,jj+t*4),.2f+.5f*(t-at)));}
        Fume(f,null,"Sour breath",()=>Turnery(Enumerable.Range(0,14).Select(i=>{float u=i/13f;return(R:.05f+.55f*MathF.Pow(u,.8f)+.06f*MathF.Sin(u*10),Z:u);}).ToArray(),32,.12f,6),tone,1f,.6f,1.2f,t=>{var a=Beak(Math.Min(t,.8f));var v=goal+far*.35f-a;return new(Stand(v.Cross(SZ).Normalized(),v)*Basis.FromScale(new(1,1,v.Length())),a);},(q,t)=>{q.SetShaderParameter("reach",1.3f*Math.Clamp((t-.6f)/(hit-.6f),.02f,1));q.SetShaderParameter("tail",1.15f*Ease(t,.86f,1.2f));},new Vector2(7,4),2.4f);
        for(int j=0;j<9;j++){int jj=j;float at=.6f+.012f*j;float o=(j%3-1)*.22f,z=(j%4-1.5f)*.2f;float land=at+.13f;var drop=f.Add("Scent drop",Shape.Sphere,default,.09f+.03f*(j%2),.09f+.03f*(j%2),j%2==0?ManSour:ManPale,Surface.Mint);Arc(drop,Beak(.62f),goal+x*o*0+fh*o+SZ*z,.12f,5);HcSpan(drop,at,land+.03f,.05f);}
        for(int j=0;j<7;j++){float a=j*.9f;float at=hit+.02f*j;Fume(f,null,"Clinging scent",LowBank,tone,.95f,at,1.6f-.03f*(j%3),t=>Put(goal-SZ*(.2f+.17f*(j%4)+.45f*Ease(t,hit,1.5f))+(x*MathF.Cos(a+t*2)+fh*MathF.Sin(a+t*2))*(.42f+.2f*Ease(t,hit,1.2f)),new Basis(SZ,a+t*3),.42f+.35f*Ease(t,at,at+.3f)));}
        HcBurst(c,HcWorld(m),hit,3.4f,6);Pop(f.Light("Scent lands",goal+face*.5f,2.7f,ManPale,Surface.Starburst,1),hit-.01f,.17f);Spatter(f,goal,far*.6f,8,hit,.9f,ManSour,ManPlum);Stagger(c,m,hit,far,.24f,.3f,.5f);Stagger(c,m,hit+.5f,-far,.02f,.18f,.3f);
        HcLamp(f.Hub("Scent lamp",chest+fh*1.1f),c,ManSour,4,.6f,hit-.05f,1.5f);
        return 0;
    }

    // ── Echo Theft · the clock that runs back ────────────────────────────────
    static float ManCase(Vector3 p)
    {
        // A long case clock looking along +X: feet, plinth, waist with an open door, hood with two pillars and a swan neck top.
        float d=Slab(p,new(0,0,.42f),new(.27f,.44f,.32f),.04f);d=Join(d,Slab(p,new(0,0,.76f),new(.31f,.48f,.05f),.03f),.03f);d=Join(d,Slab(p,new(0,0,.1f),new(.31f,.48f,.06f),.03f),.03f);foreach(int k in new[]{-1,1})d=Join(d,Egg(p,new(.18f,.36f*k,.04f),new(.13f,.12f,.08f)),.03f);
        d=Join(d,Slab(p,new(0,0,1.32f),new(.2f,.32f,.56f),.03f),.03f);d=Bite(d,Slab(p,new(.2f,0,1.3f),new(.26f,.22f,.46f),.05f),.02f);d=Join(d,Slab(p,new(0,0,1.88f),new(.29f,.45f,.05f),.03f),.03f);d=Join(d,Slab(p,new(0,0,2.24f),new(.25f,.41f,.36f),.04f),.03f);
        d=Bite(d,Rod(p,new(.2f,0,2.24f),new(.5f,0,2.24f),.33f,.33f),.02f);d=Join(d,Hoop(p,new(.25f,0,2.24f),SX,.34f,.035f),.015f);foreach(int k in new[]{-1,1}){d=Join(d,Rod(p,new(.27f,.41f*k,1.92f),new(.27f,.41f*k,2.56f),.05f,.045f),.02f);d=Join(d,Hoop(p,new(.27f,.41f*k,2.02f),SZ,.055f,.022f),.01f);d=Join(d,Hoop(p,new(.27f,.41f*k,2.48f),SZ,.055f,.022f),.01f);}
        d=Join(d,Slab(p,new(0,0,2.62f),new(.3f,.47f,.05f),.03f),.03f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(.08f,.44f*k,2.68f),.06f),(new(.08f,.3f*k,2.84f),.07f),(new(.08f,.13f*k,2.94f),.06f)),.03f);d=Join(d,Hoop(p,new(.1f,.14f*k,2.9f),SX,.075f,.04f),.02f);}
        d=Join(d,Chain(p,.03f,(new(.08f,0,2.64f),.09f),(new(.08f,0,2.8f),.05f),(new(.08f,0,2.92f),.075f),(new(.08f,0,3.12f),.01f)),.03f);return d;
    }
    static float ManDial(Vector3 p)
    {
        // A dial facing +X with twelve raised strokes and a small moon cut in the middle.
        float r=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Y,p.Z);float d=MathF.Max(MathF.Abs(p.X)-.03f,r-.36f);float near=MathF.Round(a/(MathF.Tau/12))*(MathF.Tau/12);var q=new Vector2(r*MathF.Sin(a-near),r*MathF.Cos(a-near));bool big=((int)MathF.Round(a/(MathF.Tau/12))+12)%3==0;foreach(float o in big?new[]{-.024f,.024f}:new[]{0f})d=MathF.Min(d,MathF.Max(MathF.Max(MathF.Abs(q.X-o)-.012f,MathF.Abs(q.Y-.28f)-.055f),MathF.Abs(p.X-.03f)-.025f));return d;
    }
    static float ManHand(Vector3 p)
    {
        // A pierced clock hand along +Z, flat in X.
        float d=Chain(p,.02f,(new(0,0,-.12f),.03f),(new(0,0,.2f),.022f),(new(0,0,.62f),.016f));d=Join(d,Egg(p,new(0,0,.6f),new(.03f,.09f,.14f)),.02f);d=Bite(d,Egg(p,new(0,0,.6f),new(.08f,.035f,.07f)),.01f);d=Join(d,Hoop(p,new(0,0,.32f),SX,.055f,.02f),.015f);return Join(d,Egg(p,default,new(.05f,.06f,.06f)),.02f);
    }
    static float ManPendulum(Vector3 p)
    {
        // Hangs down -Z from the origin. The disc carries a sleeping moon face towards +X.
        float d=MathF.Min(Rod(p,new(0,-.05f,0),new(0,-.05f,-1.2f),.022f,.022f),Rod(p,new(0,.05f,0),new(0,.05f,-1.2f),.022f,.022f));foreach(float z in new[]{-.08f,-.6f,-1.08f})d=Join(d,Slab(p,new(0,0,z),new(.03f,.1f,.03f),.01f),.015f);var q=p-new Vector3(0,0,-1.5f);d=Join(d,Egg(q,default,new(.13f,.4f,.4f)),.03f);d=Join(d,Hoop(q,default,SX,.39f,.045f),.02f);foreach(int k in new[]{-1,1}){d=Bite(d,Chain(q,.01f,(new(.12f,.24f*k,.07f),.018f),(new(.14f,.15f*k,.03f),.022f),(new(.13f,.07f*k,.07f),.018f)),.01f);}d=Join(d,Chain(q,.02f,(new(.1f,0,.16f),.03f),(new(.17f,0,-.03f),.045f)),.03f);d=Bite(d,Chain(q,.01f,(new(.11f,-.12f,-.16f),.016f),(new(.13f,0,-.2f),.022f),(new(.11f,.12f,-.16f),.016f)),.01f);return Join(d,Chain(q,.02f,(new(0,0,-.38f),.06f),(new(0,0,-.54f),.015f)),.02f);
    }
    static float ManNumeral(Vector3 p,int k)
    {
        // VI, IX, XII and III, cut from the dial. They face +X.
        float S(float y0,float y1)=>Rod(p*new Vector3(1.4f,1,1),new(0,y0,.2f),new(0,y1,-.2f),.036f,.036f);float d=k switch{0=>MathF.Min(MathF.Min(S(-.24f,-.12f),S(0,-.12f)),S(.14f,.14f)),1=>MathF.Min(MathF.Min(S(-.24f,-.24f),S(-.12f,.16f)),S(.16f,-.12f)),2=>MathF.Min(MathF.Min(S(-.3f,-.06f),S(-.06f,-.3f)),MathF.Min(S(.08f,.08f),S(.22f,.22f))),_=>MathF.Min(MathF.Min(S(-.15f,-.15f),S(0,0)),S(.15f,.15f))};
        foreach(int e in new[]{-1,1})d=Join(d,Rod(p*new Vector3(1.4f,1,1),new(0,-.26f,.22f*e),new(0,.24f,.22f*e),.026f,.026f),.015f);return d*.75f;
    }
    float StolenHours(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=LamentStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var wood=Manored(ManWalnut,ManGilt,ManTeal,.3f,2.2f,.2f);var pale=Manored(ManIvory,ManEbony,ManTeal,.4f,1.2f,.1f);var iron=Manored(ManDeep,ManGilt,ManTeal,.6f,1f,.2f,.4f);var brass=Manored(ManGilt,ManTarnish,ManTeal,.35f,1.5f,.3f,.5f);
        const float size=1.0f;var at=foot-far*1.85f-fh*.25f;var set=Stand((fh+far*.22f).Normalized(),SZ);
        Transform3D Case(float t){float up=Ease(t,.05f,.36f);float shake=.025f*MathF.Sin(t*50)*Near(MathF.Abs(t-hit),.16f);return Put(at-SZ*(3.3f*(1-up)*size+3.3f*Ease(t,1.72f,2.0f)),new Basis(fh,shake)*set,size);}
        Flesh(f,null,"Long case",()=>Of("manor case",ManCase,new(-.42f,-.58f,-.1f),new(.42f,.58f,3.2f),.0285f,p=>new(p.X>.1f&&MathF.Abs(p.Y)<.24f&&p.Z is >.82f and <1.78f&&p.X<.08f?1:0,MathF.Abs(p.Z-.76f)<.06f||MathF.Abs(p.Z-1.88f)<.06f||MathF.Abs(p.Z-2.62f)<.06f||p.Z>2.68f||MathF.Abs(p.Y)>.35f&&p.X>.2f&&p.Z>1.9f?.85f:0,p.X<.06f&&MathF.Abs(p.Y)<.22f&&p.Z is >.84f and <1.76f?.8f:0)),wood,.05f,2.0f,Case,.05f,.14f);TurfKick(f,at,.08f,7,.8f);
        Flesh(f,null,"Dial",()=>Of("manor dial",ManDial,new(-.08f,-.42f,-.42f),new(.1f,.42f,.42f),.0145f,p=>new(p.X>.035f?.35f:0,p.X>.036f?1:0,0)),pale,.05f,2.0f,t=>Case(t)*Put(new(.235f,0,2.24f),Basis.Identity,.9f),.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.8f*Ease(t,.5f,.9f)*(1-Ease(t,1.5f,1.8f))));
        // It strikes the hour, stops, and then both hands run backwards faster and faster.
        float Back(float t)=>t<.5f?.6f*t:.3f-34*MathF.Pow(MathF.Max(0,Math.Min(t,1.44f)-.5f),2.1f);
        foreach(var (l,k,o) in new[]{(.5f,1f,.3f),(.36f,.12f,1.9f)})Flesh(f,null,"Clock hand",()=>Of("manor hand",ManHand,new(-.09f,-.14f,-.19f),new(.09f,.14f,.8f),.0135f,p=>new(p.Z>.45f?.9f:.2f,0,0)),iron,.05f,2.0f,t=>Case(t)*Put(new(.3f+.02f*k,0,2.24f),new Basis(SX,-(Back(t)*k+o)),l),.05f,.14f);
        // The pendulum grows with every swing until the case cannot hold it, and it hits the foe.
        float Big(float t)=>.36f+.72f*Ease(t,.6f,hit)-.6f*Ease(t,1.3f,1.6f);float side=set.Column1.Dot(far)>0?1:-1;
        float Ang(float t)=>t<hit?.16f*MathF.Sin(t*11)*(1-Ease(t,.6f,.74f))-.85f*Ease(t,.62f,.86f)*(1-Ease(t,.88f,hit))+1.18f*MathF.Pow(Math.Clamp((t-.88f)/(hit-.88f),0,1),1.6f):1.18f*MathF.Cos((t-hit)*7)*MathF.Exp(-2.6f*(t-hit));
        Transform3D Pend(float t)=>Case(t)*Put(new(.26f+.12f*Ease(t,.6f,.8f),0,1.76f),new Basis(SX,Ang(t)*side),Big(t));
        Flesh(f,null,"Pendulum",()=>Of("manor pendulum",ManPendulum,new(-.2f,-.5f,-2.12f),new(.24f,.5f,.08f),.0245f,p=>{var q=p-new Vector3(0,0,-1.5f);float r=new Vector2(q.Y,q.Z).Length();return new(q.X>.06f&&r<.3f&&(ManPendulum(p*1.0f)>-.004f)&&(MathF.Abs(MathF.Abs(q.Y)-.15f)<.1f&&MathF.Abs(q.Z-.05f)<.045f||MathF.Abs(q.Z+.18f)<.045f&&MathF.Abs(q.Y)<.13f)?1:0,r>.34f&&r<.45f?.8f:0,0);}),brass,.05f,2.0f,Pend,.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Ease(t,.7f,hit)*(1-Ease(t,1.3f,1.6f))));
        Vector3 Bob(float t,float o=0)=>Pend(t)*new Vector3(.1f,o,-1.5f);foreach(float o in new[]{-.26f,.0f,.26f})InkStroke(f,"Pendulum's sweep",t=>Bob(t,0)+Pend(t).Basis.Column2.Normalized()*o,t=>(Math.Clamp(t-.09f,.88f,hit-.004f),Math.Clamp(t-.01f,.884f,hit)),face,SZ,.1f,.18f,.88f,hit+.16f,ManInk);
        HcBurst(c,HcWorld(m),hit,4.6f,9);Pop(f.Light("Pendulum lands",Bob(hit)+face*.5f,3.3f,ManPale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest,far,1.6f,10,ManMist,hit,.13f);Stagger(c,m,hit,far,.42f,.36f,.6f);HcLamp(f.Hub("Clock lamp",at+fh*1.3f+SZ*1.7f),c,ManTeal,4,.6f,.4f,1.7f);HcLamp(f.Hub("Struck lamp",chest+fh*1.1f),c,ManTeal,4,.6f,hit-.02f,1.5f);
        // His hours come loose and go to the banshee.
        bool more=s.Improved;float take=more?.55f:.45f;
        var home=HcChest(c,self);var hour=Manored(ManDeep,ManTeal,ManTeal,1.0f,1f,.2f);
        for(int j=0;j<(more?5:4);j++){int jj=j;float go=hit+.04f+.035f*j,land=go+.26f;var from=chest+(x*(.3f*(j%3-1))+SZ*(.25f*(j%2)));Vector3 Way(float t){float u=Ease(t,go,land);return from.Lerp(home,u)+SZ*((1.1f+.35f*(jj%2))*Crest(u))+x*(.45f*(jj%3-1)*Crest(u));}
            Flesh(f,null,"Stolen hour",()=>Of("manor numeral "+jj%4,p=>ManNumeral(p,jj%4),new(-.1f,-.42f,-.34f),new(.1f,.42f,.34f),.0165f,_=>new(.8f,0,0)),hour,hit,land+.1f,t=>Put(Way(t),new Basis(face,.5f*MathF.Sin(t*9+jj))*Stand(fh,SZ),1.15f*Ease(t,hit,go+.05f)*(1-.6f*Ease(t,go+.1f,land))),.04f,.06f);InkStroke(f,"Hour's trail",Way,t=>(Math.Clamp(t-.09f,go,land-.004f),Math.Clamp(t-.02f,go+.004f,land)),face,SZ,.09f,.18f,go,land+.12f,ManInk);}
        Pop(f.Light("Hours arrive",home+face*.5f,2.4f,ManPale,Surface.Starburst,.9f),1.42f,.18f);HcLamp(f.Hub("Home lamp",home+fh*1.2f),c,ManTeal,4,.6f,1.36f,1.95f);
        return 0;
    }

    // ── Nova · the chandelier ────────────────────────────────────────────────
    static float ManChandelier(Vector3 p)
    {
        // Hangs from the top of its stem. Eight curled arms, two hoops, cups for the candles and ice drops under the rim.
        float a=MathF.Atan2(p.Y,p.X),step=MathF.Tau/8;float n=a-MathF.Round(a/step)*step;float r=new Vector2(p.X,p.Y).Length();var q=new Vector3(r*MathF.Cos(n),r*MathF.Sin(n),p.Z);
        float d=Chain(p,.03f,(new(0,0,1.02f),.04f),(new(0,0,.8f),.09f),(new(0,0,.6f),.05f),(new(0,0,.34f),.13f),(new(0,0,.1f),.07f),(new(0,0,-.16f),.15f),(new(0,0,-.42f),.015f));d=Join(d,Hoop(p,new(0,0,1.1f),SX,.09f,.035f),.02f);d=Join(d,Hoop(p,default,SZ,.96f,.05f),.02f);d=Join(d,Hoop(p,new(0,0,.44f),SZ,.5f,.035f),.02f);
        d=Join(d,Chain(q,.03f,(new(.08f,0,-.08f),.05f),(new(.36f,0,-.24f),.045f),(new(.7f,0,-.12f),.04f),(new(.96f,0,.02f),.045f)),.03f);d=Join(d,Chain(q,.02f,(new(.94f,0,0),.03f),(new(.72f,0,.26f),.026f),(new(.5f,0,.44f),.03f),(new(.1f,0,.78f),.026f)),.02f);
        d=Join(d,Rod(q,new(.96f,0,.03f),new(.96f,0,.12f),.05f,.11f),.02f);d=Join(d,Rod(q,new(.96f,0,.12f),new(.96f,0,.36f),.055f,.05f),.015f);d=Join(d,Chain(q,.02f,(new(.96f,0,-.03f),.055f),(new(.96f,0,-.26f),.006f)),.02f);d=Join(d,Chain(q,.02f,(new(.5f,0,.4f),.045f),(new(.5f,0,.18f),.006f)),.02f);float h=MathF.Abs(n)-step/2;var w=new Vector3(r*MathF.Cos(h),r*MathF.Sin(h),p.Z);return Join(d,Chain(w,.02f,(new(.96f,0,-.03f),.045f),(new(.96f,0,-.42f),.005f)),.02f);
    }
    static float ManFlame(Vector3 p)=>Chain(p,.05f,(new(0,0,.05f),.085f),(new(.02f,0,.16f),.075f),(new(-.02f,.01f,.3f),.035f),(new(.02f,0,.42f),.006f));
    static float ManIceGrip(Vector3 p)
    {
        // Crystals standing round someone, tall behind and low in front. Front is +X.
        float d=9;for(int j=0;j<11;j++){float a=j*MathF.Tau/11+.15f*MathF.Sin(j*5f);float back=.5f-.5f*MathF.Cos(a);float tall=.55f+1.25f*back+.25f*MathF.Sin(j*3.7f);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var b=o*(.62f+.06f*(j%3));var z=(SZ+o*(.24f+.1f*(j%3))).Normalized();var q=p-b;float h=q.Dot(z);var g=q-z*h;var u=o.Cross(z).Normalized();var v=z.Cross(u);float w=.2f+.05f*(j%3);float hex=-9;for(int k=0;k<6;k++){float t=k*MathF.Tau/6+j;hex=MathF.Max(hex,g.Dot(u*MathF.Cos(t)+v*MathF.Sin(t))-w*Math.Clamp((tall-h)/.36f,0,1));}d=MathF.Min(d,MathF.Max(hex*.85f,MathF.Max(-h-.15f,h-tall)));}
        return d;
    }
    float IceChandelier(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,snap=.8f;
        var f=WakeRoom(c,2.04f);var s=LamentStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Aggregate(Vector3.Zero,(u,m)=>u+(HcFoot(c,m)with{Z=0}))/c.Marks.Length+fh*.5f;
        var iron=Manored(ManTarnish,ManSilver,ManMist,.3f,1.8f,.25f,.4f);var ice=Manored(ManDeep,ManMist,ManMist,.7f,1.1f,.3f);var flame=Manored(new("2a7ab8"),ManPale,ManMist,1.4f,.8f,0);
        const float size=1.22f,high=3.15f,low=.62f;
        Vector3 Hang(float t){float drop=2.2f*(1-Ease(t,.04f,.36f));float u=Math.Clamp((t-snap)/(hit-snap),0,1);return mid+SZ*(high+drop-(high-low)*u*u)+x*(.16f*MathF.Sin(t*6)*Ease(t,.2f,.5f)*(1-u));}
        Basis Tip(float t)=>new Basis(fh,.1f*MathF.Cos(t*6)*(1-Ease(t,snap,hit))+.3f*Ease(t,hit,hit+.12f)-.12f*Crest((t-hit-.12f)/.2f))*new Basis(SZ,.5f*t);
        Transform3D Set(float t)=>Put(Hang(t)-SZ*(1.6f*Ease(t,1.72f,2.0f)),Tip(t),size);
        Flesh(f,null,"Chandelier",()=>Of("manor chandelier",ManChandelier,new(-1.14f,-1.14f,-.52f),new(1.14f,1.14f,1.3f),.029f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(p.Z<-.1f&&r>.8f?.8f:0,p.Z is >.12f and <.4f&&r>.86f?1:p.Z<-.08f&&r>.8f?1:0,0);}),iron,.04f,2.0f,Set,.06f,.16f,(q,t)=>q.SetShaderParameter("ember",.25f+.7f*Ease(t,.3f,.7f)));
        // The chain it hangs by. It parts high up and the end whips away.
        for(int j=0;j<7;j++){int jj=j;Flesh(f,null,"Chain link",()=>Of("manor link",p=>MathF.Min(Hoop(p*new Vector3(1,1,.62f),default,SY,.1f,.032f),9)*.9f,new(-.17f,-.08f,-.26f),new(.17f,.08f,.26f),.017f,_=>default),iron,.04f+.01f*j,jj>2?snap+.3f:2.0f,t=>{var a=Set(t)*new Vector3(0,0,1.22f);var p=t<snap?a+SZ*(.3f*jj):jj<=2?a+SZ*(.24f*jj*(1-.6f*Ease(t,hit,hit+.1f)))+x*(.16f*jj*Ease(t,hit,hit+.12f)):mid+SZ*(high+size*1.2f+.3f*jj+1.6f*(t-snap))+x*(.35f*MathF.Sin((t-snap)*16+jj*.7f)*(5-jj)*.3f);return Put(p,new Basis(SZ,(jj%2)*MathF.PI/2),1.05f);},.05f,.12f);}
        Pop(f.Light("Chain parts",mid+SZ*(high+size*1.2f+.8f)+face*.3f,1.9f,ManPale,Surface.Starburst,1),snap-.01f,.15f);
        // Eight cold flames light one after another.
        for(int j=0;j<8;j++){int jj=j;float a=j*MathF.Tau/8;float lit=.26f+.05f*j;var cup=new Vector3(.96f*MathF.Cos(a),.96f*MathF.Sin(a),.36f);Flesh(f,null,"Cold flame",()=>Of("manor flame",ManFlame,new(-.16f,-.16f,-.1f),new(.16f,.16f,.5f),.0165f,p=>new(p.Z<.22f?1:.5f,p.Z>.12f?1:0,0)),flame,lit,hit+.02f,t=>{var b=Set(t);float fall=Ease(t,snap,hit);return new(new Basis(x,.2f*MathF.Sin(t*17+jj))*Basis.FromScale(new Vector3(1.1f,1.1f,1.15f+.2f*MathF.Sin(t*23+jj*2)+1.1f*fall)*size),b*cup);},.05f,.04f);}
        HcLamp(f.Hub("Candle lamp",mid+SZ*2.2f+fh*1.2f),c,ManIce,5.5f,.6f,.3f,hit);
        // It lands between them and every flame jumps to a foe as ice.
        foreach(float o in new[]{-.5f,0f,.5f})InkStroke(f,"Falls",t=>Hang(t)+x*(o*1.8f)+SZ*.4f,t=>(Math.Clamp(t-.08f,snap,hit-.004f),Math.Clamp(t-.02f,snap+.004f,hit)),face,x,.1f,.16f,snap,hit+.14f,ManInk);
        Pop(f.Light("It lands",mid+SZ*.7f+face*1.0f,4.2f,ManPale,Surface.Starburst,1),hit-.01f,.18f);var ring=f.Floor("Cold runs out",mid+SZ*.05f,5.4f,ManMist,Surface.Wave,.9f);HcGrow(ring,hit,.16f,hit+.6f,.3f);Slivers(f,mid+SZ*.6f,SZ,2.2f,16,ManMist,hit,.16f);TurfKick(f,mid,hit,8,1.4f);
        int row=0;foreach(int m in c.Marks){var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var way=(foot-mid+fh*.5f);way=way.Length()>.1f?way.Normalized():x;int r=row++;
            for(int j=0;j<4;j++){int jj=j;float go=hit-.03f+.012f*j,land=hit+.1f+.015f*j;var from=mid+SZ*(.9f+.1f*j)+way*.8f;var to=foot+SZ*(.4f+.35f*j)+x*(.2f*(j%2==0?-1:1));InkStroke(f,"Flame jumps",t=>{float u=Ease(t,go,land);return from.Lerp(to,u)+SZ*(.4f*Crest(u));},t=>(Math.Clamp(t-.06f,go,land-.004f),Math.Clamp(t,go+.004f,land)),face,SZ,.1f,.18f,go,land+.12f,(ManPale,ManIce,ManDeep));}
            HcBurst(c,HcWorld(m),hit,4.2f,8);Pop(f.Light("Cold bites",chest+face*.6f,3.0f,ManPale,Surface.Starburst,1),hit-.01f,.18f);HcLamp(f.Hub("Ice lamp",chest+fh*1.2f),c,ManIce,4,.6f,hit,1.9f);
            bool held=!s.Resisted;float tall=MathF.Max(.8f,HcCrown(c,m).Z*.52f);
            if(held)Flesh(f,null,"Ice grip",()=>Of("manor ice",ManIceGrip,new(-1.4f,-1.4f,-.2f),new(1.3f,1.4f,2.2f),.034f,p=>new(ManIceGrip(p+new Vector3(.02f,.02f,.02f))>ManIceGrip(p)+.026f?.35f:0,p.Z>.5f+.4f*MathF.Sin(p.X*4+p.Y*3)?.9f:.25f,p.Z<.1f?.4f:0)),ice,hit+.04f,2.0f,t=>Put(foot-SZ*.03f,new Basis(SZ,r*.7f-.3f)*Stand(fh,SZ)*Basis.FromScale(new Vector3(1,1,MathF.Max(.02f,Ease(t,hit+.03f,hit+.2f)))),tall*.86f),.03f,.14f,(q,t)=>q.SetShaderParameter("ember",.9f-.55f*Ease(t,1.15f,1.5f)));
            else Slivers(f,chest,way,1.4f,9,ManMist,hit+.04f,.13f);
            if(held)Stagger(c,m,hit,way,.12f,.14f,.16f);else Stagger(c,m,hit,way,.3f,.3f,.5f);
            }
        return 0;
    }

    // ── Shattered Hymn · the harp ────────────────────────────────────────────
    const int ManStrings=9;
    static (Vector3 A,Vector3 B) ManString(int j){float u=(j+.5f)/ManStrings;return (new(0,-.6f+1.12f*u,2.38f-.62f*u+.22f*MathF.Sin(u*MathF.Tau)),new(0,-.52f+1.32f*u,.42f+1.12f*u));}
    static float ManHarp(Vector3 p)
    {
        // Plane of the strings is X = 0 and the player's side is +Y. Pillar with a heron, a neck like a wave, a ribbed sound box.
        float d=Chain(p,.03f,(new(0,-.72f,.24f),.12f),(new(0,-.74f,.5f),.075f),(new(0,-.76f,1.3f),.07f),(new(0,-.74f,2.06f),.075f),(new(0,-.72f,2.3f),.11f));float a=MathF.Atan2(p.X,p.Y+.75f);if(p.Z is >.55f and <2.0f)d+=.014f*MathF.Sin(a*3+p.Z*13);foreach(float z in new[]{.46f,.56f,1.98f,2.1f})d=Join(d,Hoop(p,new(0,-.74f,z),SZ,.085f,.035f),.02f);
        d=Join(d,Chain(p,.05f,(new(0,-.72f,2.42f),.11f),(new(0,-.42f,2.52f),.085f),(new(0,-.1f,2.3f),.08f),(new(0,.24f,1.98f),.085f),(new(0,.56f,1.86f),.095f),(new(0,.84f,1.74f),.11f)),.05f);
        d=Join(d,Chain(p,.06f,(new(0,.86f,1.72f),.12f),(new(0,.4f,1.12f),.17f),(new(0,-.1f,.62f),.2f),(new(0,-.58f,.22f),.22f)),.05f);for(int k=0;k<4;k++){float u=.2f+.2f*k;var o=new Vector3(0,.86f,1.72f).Lerp(new(0,-.58f,.22f),u);foreach(int e in new[]{-1,1})d=Bite(d,Egg(p,o+new Vector3(.19f*e,.05f,-.05f),new(.09f,.06f,.08f)),.015f);}
        d=Join(d,Slab(p,new(0,-.52f,.09f),new(.3f,.5f,.08f),.05f),.04f);foreach(int e in new[]{-1,1})foreach(float y in new[]{-.9f,-.14f})d=Join(d,Egg(p,new(.22f*e,y,.05f),new(.1f,.12f,.08f)),.03f);
        // The heron on the pillar.
        d=Join(d,Chain(p,.04f,(new(0,-.7f,2.5f),.12f),(new(0,-.78f,2.68f),.08f),(new(0,-.68f,2.84f),.055f),(new(0,-.8f,2.99f),.07f)),.04f);d=Join(d,Chain(p,.02f,(new(0,-.84f,3.0f),.045f),(new(0,-1.12f,2.9f),.01f)),.02f);d=Join(d,Chain(p,.02f,(new(0,-.76f,3.02f),.03f),(new(0,-.5f,3.08f),.008f)),.02f);foreach(int e in new[]{-1,1})d=Join(d,Egg((p-new Vector3(.1f*e,-.58f,2.54f)).Rotated(SX,-.5f),default,new(.035f,.24f,.1f)),.02f);
        for(int j=0;j<ManStrings;j++)d=Join(d,Rod(p,ManString(j).A-SX*.12f+SZ*.05f,ManString(j).A+SX*.12f+SZ*.05f,.026f,.026f),.01f);return d;
    }
    float BrokenHarp(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=LamentStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Aggregate(Vector3.Zero,(u,m)=>u+(HcFoot(c,m)with{Z=0}))/c.Marks.Length;var d=GunWay(c,mid)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);bool any=!s.Clean;
        var gilt=Manored(ManGilt,ManEbony,ManTeal,.35f,1.7f,.25f,.45f);
        const float size=.96f;var at=mid-far*.55f+fh*3.0f;var set=Stand((fh+far*.12f).Normalized(),SZ);if(set.Column1.Dot(far)>0)set=set*new Basis(SZ,MathF.PI);
        Transform3D Frame(float t)=>Put(at-SZ*(3.2f*(1-Ease(t,.05f,.4f))+3.3f*Ease(t,2.34f,2.66f)),new Basis(fh,.05f*MathF.Sin((t-hit)*22)*MathF.Exp(-5*MathF.Max(0,t-hit))*(t>hit?1:0))*set,size);
        Flesh(f,null,"Harp",()=>Of("manor harp",ManHarp,new(-.44f,-1.26f,-.06f),new(.44f,1.12f,3.22f),.0285f,p=>new(p.Z is >.6f and <1.95f&&p.Y<-.62f&&MathF.Sin(MathF.Atan2(p.X,p.Y+.75f)*3+p.Z*13)<-.85f?.7f:MathF.Abs(p.X)>.13f&&p.Y>-.5f&&p.Z<1.6f&&p.Z>.3f&&ManHarp(p*1.02f)<0?.25f:0,p.Y>-.62f&&p.Z<1.66f&&p.Z<.62f+1.05f*(p.Y+.3f)+.45f?.75f:0,0)),gilt,.05f,2.68f,Frame,.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.6f*Ease(t,.5f,1.3f)*(1-Ease(t,1.7f,2.1f))));TurfKick(f,at,.08f,7,.9f);
        // Three quiet chords, then four strings part one after another. Each takes one blessing off a foe.
        (int J,float At,int Who,float Side)[] snaps=[(1,1.2f,0,-.75f),(3,1.3f,1,-.75f),(5,1.4f,0,.75f),(7,1.5f,1,.75f)];
        for(int j=0;j<ManStrings;j++){int jj=j;var (a,b)=ManString(j);var gone=snaps.Where(q=>q.J==jj).Select(q=>(float?)q.At).FirstOrDefault();float until=gone??hit+.02f*(jj%3);var A=Frame(1)*a;var B=Frame(1)*b;var side=(face.Cross(B-A)).Normalized();Color tone=jj%4==0?ManRose.Lightened(.35f):ManPale;
            float Ring(float t){float v=0;foreach(var (k,w) in new[]{(0,.5f),(1,.76f),(2,1.02f)})if(jj%3==k&&t>w)v+=MathF.Exp(-6*(t-w));return v;}
            for(int q=0;q<4;q++){float u0=q/4f,u1=(q+1)/4f;var limb=f.Limb("String",A.Lerp(B,u0)+side*(.07f*Crest(u0)*(jj%2==0?1:-1)*.4f),A.Lerp(B,u1)+side*(.07f*Crest(u1)*(jj%2==0?1:-1)*.4f),.04f,tone,Surface.Mint);HcGrow(limb,.4f+.02f*jj,.08f,until+.02f,.03f);}
            float pluck=jj%3==0?.5f:jj%3==1?.76f:1.02f;Pop(f.Light("Plucked",A.Lerp(B,.5f)+face*.1f,.7f,ManTeal,Surface.Starburst,.8f),pluck+.012f*jj,.14f);_=Ring(0);
            // What is left of a broken string curls at the neck.
            InkStroke(f,"Loose string",t=>{float u=t-MathF.Floor(t);return A.Lerp(B,.3f*u)+side*(.12f*MathF.Sin(u*9+jj));},_=>(0f,.98f),face,SZ,.03f,.1f,until+.02f,until+.5f,(ManPale,ManGilt,ManEbony));
        }
        for(int j=0;j<3;j++){float when=.5f+.26f*j;var o=at+far*(.7f)+SZ*1.5f;for(int k=0;k<3;k++){int kk=k;InkStroke(f,"Chord",t=>{float u=(t-when)/.34f;return o+far*(2.1f*u)+SZ*(.22f*(kk-1)+.16f*MathF.Sin(u*8+kk));},t=>(Math.Clamp(t-.1f,when,when+.336f),Math.Clamp(t,when+.004f,when+.34f)),face,SZ,.05f,.16f,when,when+.44f,ManInk);}}
        foreach(var (j,when,who,shift) in snaps){if(who>=c.Marks.Length)continue;int m=c.Marks[who];var (a,b)=ManString(j);var A=Frame(1)*a;var B=Frame(1)*b;var home=A.Lerp(B,.45f);var goal=HcChest(c,m)+face*.41f+x*(shift*.38f);float land=MathF.Min(when+.12f,hit);if(who==1&&shift>0)land=hit;if(!any)goal=HcChest(c,m)-far*.5f;
            Pop(f.Light("String parts",home+face*.3f,2.2f,ManPale,Surface.Starburst,1),when-.01f,.15f);Slivers(f,home,far,.9f,5,ManPale,when,.08f);
            InkStroke(f,"String lashes",t=>{float u=Ease(t,when,land);return home.Lerp(goal,u)+SZ*(.7f*Crest(u)+.2f*MathF.Sin(u*14)*(1-u));},t=>(Math.Clamp(t-.09f,when,land-.004f),Math.Clamp(t,when+.004f,land)),face,SZ,.1f,.2f,when,land+.18f,ManInk);
            if(any){Pop(f.Light("Blessing parts",goal+face*.4f,2.5f,ManPale,Surface.Starburst,1),land-.01f,.16f);Slivers(f,goal,far-SZ*.4f,1.2f,8,shift<0?LionGold:ManGilt.Lightened(.3f),land,.12f);}}
        Pop(f.Light("Hymn breaks",at+SZ*1.5f+face*.5f,3.6f,ManPale,Surface.Starburst,1),hit-.01f,.2f);HcLamp(f.Hub("Harp lamp",at+fh*1.2f+SZ*1.5f),c,ManTeal,5,.6f,.4f,2.2f);Brief(f.Floor("Last chord",at+SZ*.05f,3.6f,ManTeal,Surface.Wave,.8f),hit,.5f,.3f);
        int row=0;foreach(int m in c.Marks){int r=row++;var chest=HcChest(c,m);if(any){HcBurst(c,HcWorld(m),hit,2.8f,5);Stagger(c,m,hit,far,.14f,.22f,.5f);HcLamp(f.Hub("Quiet lamp",chest+fh*1.1f),c,ManTeal,4,.5f,hit-.02f,2.0f);}}
        return 0;
    }

    // ── Name Forgotten · the music box ───────────────────────────────────────
    static float ManBox(Vector3 p)
    {
        // An open casket looking along +X: four feet, inlaid panels, corner posts and a comb inside.
        float d=Slab(p,new(0,0,.34f),new(.56f,.82f,.3f),.05f);d=Bite(d,Slab(p,new(0,0,.6f),new(.46f,.72f,.44f),.03f),.02f);d=Join(d,Slab(p,new(0,0,.07f),new(.61f,.87f,.05f),.03f),.02f);d=Join(d,MathF.Max(Slab(p,new(0,0,.62f),new(.6f,.86f,.04f),.02f),-Slab(p,new(0,0,.62f),new(.47f,.73f,.2f),.02f)),.02f);
        foreach(int i in new[]{-1,1})foreach(int k in new[]{-1,1}){d=Join(d,Rod(p,new(.55f*i,.81f*k,.06f),new(.55f*i,.81f*k,.62f),.06f,.06f),.02f);d=Join(d,Egg(p,new(.54f*i,.8f*k,-.03f),new(.12f,.12f,.1f)),.03f);}
        foreach(float y in new[]{-.42f,.42f}){var q=p-new Vector3(.56f,y,.34f);d=Bite(d,Hoop(q,default,SX,.17f,.022f),.01f);for(int k=0;k<4;k++){float a=k*MathF.PI/2+.78f;d=Bite(d,Egg(q,new(.02f,.09f*MathF.Cos(a),.09f*MathF.Sin(a)),new(.05f,.035f,.035f)),.01f);}}
        d=Join(d,Slab(p,new(.57f,0,.44f),new(.05f,.1f,.13f),.03f),.01f);d=Bite(d,Egg(p,new(.63f,0,.46f),new(.05f,.03f,.04f)),.01f);return d;
    }
    static float ManLid(Vector3 p)
    {
        // Hinge along Y at the origin. Closed, it reaches out along +X. A domed lid with a wreath in relief on top.
        var q=p-new Vector3(.6f,0,0);float d=MathF.Max(Slab(q,new(0,0,.06f),new(.6f,.86f,.09f),.04f),-Slab(q,new(0,0,-.08f),new(.5f,.76f,.14f),.03f));d=Join(d,MathF.Max(Egg(q,new(0,0,.08f),new(.56f,.82f,.26f)),-(p.Z-.06f)),.04f);d=Join(d,Hoop(q*new Vector3(1.3f,1,1),new(0,0,.26f),SZ,.46f,.04f),.02f);for(int k=0;k<10;k++){float a=k*MathF.Tau/10;d=Join(d,Egg(q,new(.36f*MathF.Cos(a),.47f*MathF.Sin(a),.29f),new(.06f,.06f,.05f)),.015f);}d=Join(d,Egg(q,new(0,0,.36f),new(.1f,.1f,.08f)),.02f);return Join(d,Slab(p,new(1.2f,0,.02f),new(.04f,.1f,.12f),.03f),.01f);
    }
    static float ManBarrel(Vector3 p)
    {
        // Pinned barrel along Y.
        float r=new Vector2(p.X,p.Z).Length(),a=MathF.Atan2(p.Z,p.X);float d=MathF.Max(r-.24f,MathF.Abs(p.Y)-.6f);foreach(int k in new[]{-1,1})d=Join(d,Hoop(p,new(0,.6f*k,0),SY,.24f,.04f),.02f);float cy=MathF.Round(p.Y/.12f),ca=MathF.Round(a/(MathF.Tau/14));if(MathF.Abs(cy)<5&&MathF.Sin(cy*5.1f+ca*3.7f)>.1f){float t=ca*MathF.Tau/14;d=MathF.Min(d,Rod(p,new(.22f*MathF.Cos(t),cy*.12f,.22f*MathF.Sin(t)),new(.3f*MathF.Cos(t),cy*.12f,.3f*MathF.Sin(t)),.022f,.014f));}return d*.85f;
    }
    static float ManSwan(Vector3 p)
    {
        // A small swan on a pin, looking along +X.
        float d=Join(Egg(p,new(0,0,.3f),new(.28f,.17f,.15f)),Chain(p,.04f,(new(.2f,0,.34f),.1f),(new(.34f,0,.52f),.06f),(new(.24f,0,.7f),.048f),(new(.3f,0,.84f),.06f)),.05f);d=Join(d,Chain(p,.02f,(new(.34f,0,.84f),.035f),(new(.47f,0,.79f),.01f)),.02f);foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.04f,(new(.12f,.14f*k,.38f),.07f),(new(-.14f,.17f*k,.48f),.08f),(new(-.34f,.12f*k,.56f),.015f)),.03f);d=Join(d,Chain(p,.03f,(new(-.24f,0,.34f),.06f),(new(-.42f,0,.44f),.01f)),.03f);return Join(d,Chain(p,.02f,(new(0,0,.2f),.03f),(new(0,0,-.1f),.03f)),.02f);
    }
    static float ManKey(Vector3 p)
    {
        // A winding key along +Y with a two eared bow.
        float d=Rod(p,default,new(0,.34f,0),.04f,.04f);d=Join(d,Hoop(p,new(0,.08f,0),SY,.05f,.022f),.01f);foreach(int k in new[]{-1,1})d=Join(d,Hoop(p,new(0,.46f,.13f*k),SX,.11f,.04f),.03f);return Join(d,Egg(p,new(0,.36f,0),new(.05f,.07f,.09f)),.02f);
    }
    float LockedAway(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=LamentStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var wood=Manored(new("3a2430"),new("9c8658"),ManTeal,.35f,1.6f,.25f);var brass=Manored(ManGilt,ManTarnish,ManTeal,.3f,1.4f,.3f,.55f);var bird=Manored(ManIvory,ManGilt,ManTeal,.4f,1.2f,.15f);
        const float size=1.12f;var at=foot-far*1.75f+fh*1.15f;var set=Stand((fh+far*.35f).Normalized(),SZ);
        Transform3D Box(float t){float jolt=.12f*Crest((t-hit)/.16f)*(t>hit?1:0);return Put(at+SZ*(.1f-1.4f*(1-Ease(t,.05f,.34f))+jolt-1.6f*Ease(t,2.36f,2.66f)),set*new Basis(SX,.05f*MathF.Sin((t-hit)*30)*MathF.Exp(-7*MathF.Max(0,t-hit))*(t>hit?1:0)),size);}
        float Open(float t)=>1.95f*Ease(t,.34f,.6f)*(1-MathF.Pow(Math.Clamp((t-1.46f)/(hit-1.46f),0,1),2));
        Flesh(f,null,"Music box",()=>Of("manor box",ManBox,new(-.74f,-1.0f,-.2f),new(.74f,1.0f,.76f),.026f,p=>new(p.Z>.2f&&MathF.Abs(p.X)<.44f&&MathF.Abs(p.Y)<.7f&&p.Z<.5f?.9f:0,p.X>.5f&&MathF.Abs(MathF.Abs(p.Y)-.42f)<.22f&&ManBox(p+SX*.02f)>.012f&&p.Z is >.12f and <.56f?.0f:MathF.Abs(p.Z-.62f)<.05f||MathF.Abs(p.Z-.07f)<.05f?.9f:MathF.Abs(MathF.Abs(p.Y)-.42f)<.2f&&MathF.Abs(p.Z-.34f)<.2f&&p.X>.48f&&p.X<.555f?.9f:0,0)),wood,.05f,2.68f,Box,.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.2f+.8f*Ease(t,.5f,.9f)*(1-Ease(t,1.6f,1.8f))));
        Flesh(f,null,"Lid",()=>Of("manor lid",ManLid,new(-.12f,-1.0f,-.2f),new(1.36f,1.0f,.56f),.026f,p=>new(0,p.Z>.26f||p.Z<.0f?.9f:0,0)),wood,.05f,2.68f,t=>Box(t)*Put(new(-.6f,0,.68f),new Basis(SY,-Open(t)),1),.05f,.14f);
        Flesh(f,null,"Pinned barrel",()=>Of("manor barrel",ManBarrel,new(-.36f,-.7f,-.36f),new(.36f,.7f,.36f),.0205f,p=>new(new Vector2(p.X,p.Z).Length()>.26f?.7f:0,0,0)),brass,.3f,1.62f,t=>Box(t)*Put(new(-.06f,0,.5f+.06f*Ease(t,.4f,.6f)),new Basis(SY,-3.4f*MathF.Max(0,t-.5f)),.92f),.08f,.03f);
        Flesh(f,null,"Swan",()=>Of("manor swan",ManSwan,new(-.5f,-.28f,-.18f),new(.54f,.28f,.96f),.0185f,p=>new(0,p.X>.36f||p.Z<.12f?.9f:0,0)),bird,.4f,hit,t=>Box(t)*Put(new(.1f,0,.52f+.38f*Ease(t,.46f,.66f)-.6f*Ease(t,1.42f,1.56f)),new Basis(SZ,4.2f*MathF.Max(0,t-.5f)),.95f*Ease(t,.4f,.62f)*(1-.75f*Ease(t,1.42f,1.56f))),.06f,.02f);
        Flesh(f,null,"Winding key",()=>Of("manor key",ManKey,new(-.14f,-.1f,-.34f),new(.14f,.66f,.34f),.0175f,_=>default),brass,.05f,2.68f,t=>Box(t)*Put(new(0,.74f,.34f),new Basis(SY,t<hit?-5*MathF.Max(0,t-.5f):-5*(hit-.5f)+6.28f*Ease(t,1.7f,1.92f)),1.1f),.05f,.14f);
        // The tune goes round the foe on three thin lines.
        var inside=Box(1.2f)*new Vector3(.05f,0,.75f);HcLamp(f.Hub("Box lamp",inside+SZ*.9f+fh*.6f),c,ManTeal,4.5f,.7f,.5f,hit);
        foreach(int k in new[]{-1,0,1}){int kk=k;InkStroke(f,"Tune",t=>{float u=(t-.58f)/.9f;float a=u*7+2;var ring=foot+SZ*(.5f+1.5f*u)+(x*MathF.Cos(a)+fh*MathF.Sin(a))*(.95f-.15f*u);return inside.Lerp(ring,Ease(u,0,.22f))+SZ*(.11f*kk);},t=>(Math.Clamp(t-.34f,.58f,1.476f),Math.Clamp(t,.584f,1.48f)),face,SZ,.045f,.14f,.58f,1.62f,ManInk);}
        // Everything that was ever said for him goes into the box, one blessing after another.
        (char Code,float Shift,float At)[] boon=[('D',-1.35f,.98f),('A',0f,1.12f),('S',1.35f,1.26f)];foreach(var (code,shift,go) in boon){var from=HcChest(c,m)+face*.41f+x*(shift*.36f);float land=go+.26f;Pop(f.Light("Blessing lets go",from+face*.4f,2.1f,ManPale,Surface.Starburst,.95f),go-.01f,.15f);
            Vector3 Way(float t){float u=Ease(t,go,land);var flat=from.Lerp(inside,u);float a=u*6.3f;return flat+(x*MathF.Sin(a)*.4f+SZ*(.55f*Crest(u)))*(1-u*.4f);}
            Flesh(f,null,"Blessing",()=>Of("manor gem "+code,p=>code=='D'?MathF.Max(Slab(p,default,new(.07f,.2f,.24f),.05f),-(p.Z+.3f-MathF.Abs(p.Y)*.7f)):code=='A'?MathF.Min(Rod(p,new(0,-.2f,-.1f),new(0,0,.16f),.06f,.06f),Rod(p,new(0,.2f,-.1f),new(0,0,.16f),.06f,.06f)):Egg(p,default,new(.08f,.2f,.24f)),new(-.14f,-.32f,-.34f),new(.14f,.32f,.34f),.0165f,_=>new(.5f,0,0)),Manored(code=='S'?ManIce:ManGilt,ManPale,code=='S'?ManMist:LionGold,.8f,1f,.25f,.3f),go-.02f,land+.02f,t=>Put(Way(t),new Basis(SZ,t*9)*Stand(fh,SZ),1.2f*(1-.55f*Ease(t,go,land))),.03f,.04f);foreach(int q in new[]{-1,1})InkStroke(f,"Blessing's trail",t=>Way(t)+SZ*(.07f*q),t=>(Math.Clamp(t-.1f,go,land-.004f),Math.Clamp(t-.01f,go+.004f,land)),face,SZ,.08f,.18f,go,land+.12f,(ManPale,code=='S'?AquaEdge:LionGold,ManDeep));}
        // The lid falls shut.
        Pop(f.Light("Lid shuts",Box(hit)*new Vector3(.5f,0,.7f)+face*.4f,3.8f,ManPale,Surface.Starburst,1),hit-.01f,.2f);HcBurst(c,HcWorld(m),hit,3.4f,6);Slivers(f,Box(hit)*new Vector3(.3f,0,.8f),SZ,1.5f,11,ManMist,hit,.12f);Brief(f.Floor("Shut",at+SZ*.05f,3.6f,ManTeal,Surface.Wave,.9f),hit,.5f,.3f);GraveDust(f,at,hit+.02f,.8f,ManMist);
        Stagger(c,m,hit,-far,.14f,.28f,.7f);HcLamp(f.Hub("Empty lamp",chest+fh*1.1f),c,ManTeal,4,.5f,hit-.02f,2.0f);Pop(f.Light("Locked",Box(1.8f)*new Vector3(.64f,0,.46f)+face*.2f,1.5f,ManTeal,Surface.Starburst,.9f),1.9f,.18f);
        return 0;
    }

    // ── Scream · the organ ───────────────────────────────────────────────────
    static float ManPipe(Vector3 p)
    {
        // One organ pipe with a face: mouth open, eyes shut tight. Foot at the origin, looks along +X, two units tall.
        float r=new Vector2(p.X,p.Y).Length();float d=MathF.Max(r-.2f,MathF.Max(.3f-p.Z,p.Z-2f));d=Join(d,Rod(p,new(0,0,.02f),new(0,0,.34f),.05f,.19f),.03f);d=Bite(d,Rod(p,new(0,0,1.7f),new(0,0,2.2f),.155f,.155f),.015f);foreach(float z in new[]{.36f,1.92f})d=Join(d,Hoop(p,new(0,0,z),SZ,.2f,.035f),.015f);
        d=Join(d,Egg(p,new(.1f,0,.92f),new(.19f,.2f,.36f)),.05f);d=Bite(d,Egg(p,new(.28f,0,.74f),new(.17f,.105f,.17f)),.02f);d=Join(d,Hoop((p-new Vector3(.24f,0,.74f))*new Vector3(1,1.5f,1),default,SX,.17f,.03f),.02f);foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(.27f,.09f*k,1.02f),new(.06f,.06f,.06f)),.02f);d=Bite(d,Chain(p,.01f,(new(.25f,.15f*k,1.03f),.012f),(new(.28f,.04f*k,1.0f),.018f)),.006f);d=Join(d,Chain(p,.02f,(new(.23f,.16f*k,1.13f),.02f),(new(.28f,.04f*k,1.09f),.03f)),.02f);}return Join(d,Chain(p,.02f,(new(.26f,0,1.08f),.025f),(new(.32f,0,.93f),.035f)),.025f);
    }
    static float ManOrgan(Vector3 p)
    {
        // The case: a console with two rows of keys, a rail the pipes stand on and a carved arch at either side.
        float d=Slab(p,new(0,0,.32f),new(.4f,1.5f,.32f),.04f);d=Join(d,Slab(p,new(0,0,.66f),new(.46f,1.56f,.05f),.03f),.03f);d=Join(d,Slab(p,new(.02f,0,.05f),new(.48f,1.58f,.06f),.03f),.03f);d=Bite(d,Slab(p,new(.42f,0,.42f),new(.16f,.72f,.14f),.03f),.02f);foreach(var (sx,sz) in new[]{(.36f,.31f),(.29f,.41f)}){float y=p.Y-MathF.Round(p.Y/.1f)*.1f;if(MathF.Abs(p.Y)<.68f)d=Join(d,Slab(p with{Y=y},new(sx,0,sz),new(.1f,.04f,.03f),.012f),.006f);}
        foreach(int k in new[]{-1,1}){d=Join(d,Rod(p,new(.1f,1.42f*k,.66f),new(.1f,1.42f*k,2.0f),.1f,.085f),.03f);foreach(float z in new[]{.78f,1.36f,1.94f})d=Join(d,Hoop(p,new(.1f,1.42f*k,z),SZ,.11f,.04f),.02f);d=Join(d,Chain(p,.03f,(new(.1f,1.42f*k,2.04f),.12f),(new(.1f,1.42f*k,2.28f),.05f),(new(.1f,1.42f*k,2.42f),.09f),(new(.1f,1.42f*k,2.72f),.01f)),.03f);foreach(var (y,z) in new[]{(1.1f,.3f),(1.1f,.46f)})d=Join(d,Hoop(p,new(.4f,y*k,z-.03f),SX,.07f,.025f),.01f);}
        return d;
    }
    static float ManCry(Vector3 p)
    {
        // A cry with a face: brow, hollow eyes and a long open mouth, thinning away behind into three tails along -X.
        float d=Egg(p,new(0,0,0),new(.34f,.3f,.42f));d=Bite(d,Egg(p,new(.3f,0,-.18f),new(.26f,.13f,.21f)),.03f);foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(.32f,.12f*k,.13f),new(.12f,.075f,.06f)),.025f);d=Join(d,Chain(p,.02f,(new(.24f,.22f*k,.18f),.025f),(new(.33f,.06f*k,.25f),.035f)),.025f);}for(int k=-1;k<2;k++)d=Join(d,Chain(p,.05f,(new(-.12f,.12f*k,.1f*(1-Math.Abs(k))),.2f),(new(-.55f,.22f*k,.14f-.16f*Math.Abs(k)),.12f),(new(-1.0f,.2f*k+.08f,.02f),.06f),(new(-1.42f,.3f*k-.04f,.1f*k),.01f)),.06f);return d;
    }
    float PipesScream(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;const int n=7;
        var f=WakeRoom(c,2.8f);var s=LamentStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Aggregate(Vector3.Zero,(u,m)=>u+(HcFoot(c,m)with{Z=0}))/c.Marks.Length;var set=Stand(fh,SZ);
        var wood=Manored(ManWalnut,ManIvory,ManTeal,.3f,2f,.2f);var tin=Manored(ManSilver,ManTarnish,ManTeal,.5f,1.3f,.25f,.35f);var cry=Manored(ManDeep.Lightened(.15f),ManMist,ManTeal,.9f,1.2f,.05f);
        const float size=1.02f;var at=mid-fh*1.55f;float Up(float t)=>-3.4f*(1-Ease(t,.05f,.42f))-3.8f*Ease(t,2.34f,2.66f);
        Flesh(f,null,"Organ",()=>Of("manor organ",ManOrgan,new(-.58f,-1.72f,-.08f),new(.6f,1.72f,2.82f),.0335f,p=>new(0,p.X>.16f&&MathF.Abs(p.Y)<.67f&&p.Z is >.26f and <.46f?1:MathF.Abs(p.Z-.66f)<.05f?.4f:0,p.X<.3f&&MathF.Abs(p.Y)<.7f&&p.Z is >.3f and <.55f?.7f:0)),wood,.05f,2.68f,t=>Put(at+SZ*Up(t),new Basis(fh,.02f*MathF.Sin(t*60)*Near(MathF.Abs(t-hit),.2f))*set,size),.05f,.14f);foreach(int k in new[]{-1,0,1})TurfKick(f,at+x*(1.2f*k),.09f,5,.7f);
        // It draws breath in two short chords and then every pipe screams at once.
        float Loud(int j,float t){float v=0;foreach(var (when,who) in new[]{(.62f,0),(.94f,1)})if(j%2==who)v=MathF.Max(v,.55f*Near(MathF.Max(0,t-when)+(t<when?9:0),.2f));return MathF.Max(v,Ease(t,1.46f,hit)*(1-Ease(t,1.95f,2.3f)));}
        for(int j=0;j<n;j++){int jj=j;float y=(j-3)*.4f;float tall=.95f+.28f*(3-MathF.Abs(j-3))/1.5f;var root=at+set*new Vector3(.02f,y,.68f)*size;float born=.2f+.045f*MathF.Abs(j-3);
            Flesh(f,null,"Pipe",()=>Of("manor pipe",ManPipe,new(-.28f,-.3f,-.06f),new(.42f,.3f,2.08f),.0215f,p=>new(p.X>.12f&&(p-new Vector3(.24f,0,.74f)).Length()<.17f&&p.X<.24f?1:MathF.Abs(MathF.Abs(p.Y)-.09f)<.05f&&MathF.Abs(p.Z-1.01f)<.025f&&p.X>.2f?.9f:0,MathF.Abs(p.Z-.36f)<.04f||MathF.Abs(p.Z-1.92f)<.04f?.9f:MathF.Sin(p.Z*3+p.Y*5)>.85f?.4f:0,p.X>.1f&&(p-new Vector3(.24f,0,.74f)).Length()<.15f?.8f:0)),tin,born,2.68f,t=>{float l=Loud(jj,t);return new(new Basis(fh,.05f*l*MathF.Sin(t*47+jj))*set*Basis.FromScale(new Vector3(size*(1+.12f*l),size*(1+.12f*l),size*tall*(1+.1f*l))),root+SZ*(Up(t)-1.2f*(1-Ease(t,born,born+.2f))+.12f*l));},.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.25f+1.1f*Loud(jj,t)));
            foreach(var (when,who) in new[]{(.62f,0),(.94f,1)})if(j%2==who)Fume(f,null,"Pipe breath",PuffRing,(ManTarnish,ManMist,ManPale),.7f,when,when+.42f,t=>Put(root+SZ*(.74f*tall)+fh*(.35f+1.1f*Ease(t,when,when+.4f)),HcTurnTo(SZ,fh),.14f+.3f*Ease(t,when,when+.36f)),null,new Vector2(6,1.6f));}
        HcLamp(f.Hub("Organ lamp",at+fh*1.4f+SZ*1.6f),c,ManTeal,5.5f,.6f,.5f,2.2f);
        int row=0;foreach(int m in c.Marks){int r=row++;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);bool picked=m==c.Marks[0];
            for(int j=0;j<3;j++){int jj=j;float go=1.44f+.03f*j;float pass=go+(hit-1.44f);float end=pass+.44f;var from=at+x*((foot-at).Dot(x)*.6f+.45f*(j-1))+SZ*(1.55f+.2f*(j%2));var through=chest+x*(.3f*(j-1))+SZ*(.32f*(j==1?1:-.1f));var to=through+fh*(1.7f+.3f*j)+x*(.75f*(j-1))+SZ*.4f;
                Vector3 Way(float t)=>t<pass?from.Lerp(through,MathF.Pow(Math.Clamp((t-go)/(pass-go),0,1),1.3f)):through.Lerp(to,1-MathF.Pow(1-Math.Clamp((t-pass)/(end-pass),0,1),1.7f));
                Flesh(f,null,"Cry",()=>Of("manor cry",ManCry,new(-1.5f,-.44f,-.5f),new(.44f,.44f,.52f),.0255f,p=>new(p.X>.08f&&p.X<.3f&&((p-new Vector3(.2f,0,-.18f)).Length()<.18f||MathF.Abs(MathF.Abs(p.Y)-.12f)<.07f&&MathF.Abs(p.Z-.13f)<.06f)?.9f:0,p.X<-.3f||p.Z>.2f?.8f:.2f,0)),cry,go,end,t=>{var v=(Way(t+.02f)-Way(t-.02f));v=v.Length()<.001f?fh:v.Normalized();var y=SZ.Cross(v).Normalized();return Put(Way(t),new(v,y,v.Cross(y)),(.5f+.3f*Ease(t,go,pass))*(jj==1?1.15f:.9f));},.04f,.26f);
                InkStroke(f,"Cry's air",t=>Way(t)-SZ*.1f,t=>(Math.Clamp(t-.1f,go,end-.004f),Math.Clamp(t-.05f,go+.004f,end)),face,SZ,.08f,.18f,go,end+.1f,ManInk);}
            HcBurst(c,HcWorld(m),hit,4.8f,10);Pop(f.Light("Scream lands",chest+face*.6f,3.4f,ManPale,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,chest,fh,1.6f,9,ManMist,hit,.13f);Stagger(c,m,hit,fh,.44f,.4f,.75f);HcLamp(f.Hub("Scream lamp",chest+fh*1.2f),c,ManTeal,4,.6f,hit-.02f,2.0f);
            bool stuns=!s.Resisted&&!(picked&&s.Improved);
            }
        Brief(f.Floor("Scream on turf",mid+SZ*.05f,6f,ManTeal,Surface.Wave,.8f),hit,.5f,.3f);
        return 0;
    }

    // ── Borrowed Life · the white roses ──────────────────────────────────────
    static float ManBloom(Vector3 p)
    {
        // An open rose with its throat along +Z: five rings of cupped petals, each turned against the last, and the green cup below.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float d=9;for(int k=0;k<4;k++){float turn=k+(a+MathF.PI)/MathF.Tau;float rad=.07f+.145f*turn;float lobe=MathF.Abs(MathF.Sin(turn*MathF.Tau*.72f));float edge=.36f-.1f*turn+.2f*MathF.Pow(lobe,.6f);float lip=(.02f+.05f*turn)*Math.Clamp((p.Z-edge+.2f)/.2f,0,1);float wall=(rad+.07f*lobe)*MathF.Sqrt(Math.Clamp((p.Z+.32f)/.42f,0,1.3f))+lip;float shell=MathF.Max(MathF.Abs(r-wall)-.037f,MathF.Max(p.Z-edge,-.3f-p.Z));d=MathF.Min(d,shell*.6f);}
        d=Join(d,Egg(p,new(0,0,-.3f),new(.2f,.2f,.16f)),.04f);for(int k=0;k<5;k++){float t=k*MathF.Tau/5;var o=new Vector3(MathF.Cos(t),MathF.Sin(t),0);d=Join(d,Chain(p,.02f,(o*.12f-SZ*.32f,.06f),(o*.42f-SZ*.32f,.04f),(o*.6f-SZ*.46f,.01f)),.02f);}return d;
    }
    static readonly Vector3[] ManStemPath=[new(-.1f,0,-.1f),new(-.32f,.1f,.45f),new(-.4f,-.04f,1.0f),new(-.18f,.02f,1.5f),new(.18f,0,1.66f),new(.5f,0,1.52f)];
    static float ManStem(Vector3 p)
    {
        // A thorned stem that rises, bends over and offers its bloom along +X, with three leaves.
        float d=9;for(int j=0;j<ManStemPath.Length-1;j++)d=Join(d,Rod(p,ManStemPath[j],ManStemPath[j+1],.1f-.008f*j,.092f-.008f*j),.05f);for(int j=0;j<9;j++){float u=.4f+j*.42f;int k=Math.Min((int)u,ManStemPath.Length-2);var o=ManStemPath[k].Lerp(ManStemPath[k+1],u-k);float a=j*2.3f;var w=new Vector3(MathF.Cos(a),MathF.Sin(a),0);d=Join(d,Chain(p,.01f,(o,.045f),(o+w*.13f+SZ*.02f,.022f),(o+w*.2f-SZ*.05f,.003f)),.02f);}
        foreach(var (o,w) in new[]{(ManStemPath[1],new Vector3(.5f,.75f,.3f)),(ManStemPath[2],new Vector3(-.3f,-.9f,.3f)),(ManStemPath[3],new Vector3(-.8f,.5f,.3f))}){var z=w.Normalized();var q=p-o;float h=q.Dot(z);var u=z.Cross(SZ).Normalized();var v=u.Cross(z);float wide=.17f*MathF.Sqrt(Math.Clamp(1-MathF.Pow((h-.32f)/.24f,2),0,1))+.012f*MathF.Sin(h*70);d=Join(d,Rod(p,o,o+z*.14f,.022f,.018f),.02f);d=MathF.Min(d,MathF.Max(MathF.Max(MathF.Abs(q.Dot(u))-wide,MathF.Abs(q.Dot(v)+.4f*MathF.Abs(q.Dot(u))-.03f)-.02f),MathF.Abs(h-.32f)-.24f)*.75f);}
        return d;
    }
    static float ManPetal(Vector3 p){float w=.17f*MathF.Sqrt(Math.Clamp(1-MathF.Pow(p.X/.23f,2),0,1))*(p.X>.12f?1-.8f*MathF.Exp(-p.Y*p.Y*400)*(p.X-.12f)/.11f:1);float z=p.Z-.9f*p.Y*p.Y*2-.5f*p.X*p.X;return MathF.Max(MathF.Abs(p.Y)-w,MathF.Abs(z)-.02f)*.7f;}
    float WhiteRoses(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=LamentStudy!;int ally=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var home=HcChest(c,ally);var bed=HcFoot(c,ally)with{Z=0};
        var stem=Manored(new("28452e"),new("6e8a4a"),ManTeal,.3f,1.8f,.08f);Color white=new("b9ad98"),red=new("a01232");
        int row=0;foreach(int m in c.Marks){int r=row++;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);float size=MathF.Max(.85f,chest.Z/1.1f);
            // One white rose for each of them comes up out of the turf, leans over and lays its bloom on the heart.
            var root=foot-far*1.3f+fh*.55f;var look=(chest-root)with{Z=0};look=look.Normalized();float from=.08f+.08f*r;
            Transform3D Stem(float t){float grow=Ease(t,from,.62f);float lean=-.5f*(1-Ease(t,.7f,1.2f))+.12f*Ease(t,1.46f,hit)*(1-Ease(t,hit,1.9f))+.05f*MathF.Sin(t*4+r);float sip=.03f*MathF.Sin(t*19)*Ease(t,1.2f,1.3f)*(1-Ease(t,1.5f,hit));return Put(root-SZ*(2.2f*(1-grow)*.4f+2.4f*Ease(t,2.36f,2.66f)),Stand(look,SZ)*new Basis(SY,lean+sip),size*(.2f+.8f*grow));}
            Flesh(f,null,"Rose stem",()=>Of("manor stem",ManStem,new(-.95f,-.75f,-.18f),new(.66f,.72f,1.9f),.0285f,p=>new(0,MathF.Sin(p.Z*9+p.X*7)>.7f||p.X>.4f?.8f:0,0)),stem,from,2.68f,Stem,.05f,.14f);TurfKick(f,root,from+.02f,5,.6f);
            Flesh(f,null,"White rose",()=>Of("manor bloom",ManBloom,new(-.84f,-.84f,-.54f),new(.84f,.84f,.56f),.0255f,p=>{float q=new Vector2(p.X,p.Y).Length();return new(q<.16f&&p.Z>-.05f?.8f:0,0,p.Z<-.34f&&q>.1f?1:p.Z<.12f&&q<.55f?.7f:p.Z<.24f&&q<.3f?.4f:0);}),Manored(white,new("28452e"),new("ffe6c0"),.3f,.7f,.05f),from+.2f,2.68f,t=>{var b=Stem(t);float open=.35f+.65f*Ease(t,.44f,.8f);float gulp=1+.1f*MathF.Sin(t*19)*Ease(t,1.2f,1.3f)*(1-Ease(t,1.5f,hit))+.2f*Crest((t-hit)/.2f);var z=(b.Basis.Column0.Normalized()*.62f+fh*.7f+SZ*.35f).Normalized();var o=b*ManStemPath[^1];return new(Stand(z.Cross(SZ).Normalized(),z)*Basis.FromScale(new Vector3(open,open,1.0f)*(size*.86f*gulp)),o+z*(.29f*size));},.06f,.14f,(q,t)=>{float drunk=Ease(t,1.2f,hit)*(1-Ease(t,1.72f,2.0f));q.SetShaderParameter("base",white.Lerp(red,drunk));q.SetShaderParameter("ember",.25f+.7f*drunk);});
            // It drinks: the white goes red from the throat, and at the last pull the foe's strength comes away.
            var kiss=chest+face*.15f-far*.15f;for(int j=0;j<4;j++){float go=1.2f+.09f*j;int jj=j;InkStroke(f,"Drawn warmth",t=>{float u=(t-go)/.16f;return kiss+far*(.5f*(1-u))+SZ*((.3f*(jj%3-1))*(1-u));},t=>(Math.Clamp(t-.06f,go,go+.156f),Math.Clamp(t,go+.004f,go+.16f)),face,SZ,.08f,.18f,go,go+.26f,(new("ffe6e0"),red.Lightened(.2f),new("38040f")));}
            HcBurst(c,HcWorld(m),hit,4.6f,9);Pop(f.Light("Rose pulls",kiss+face*.5f,3.3f,new("ffe8e4"),Surface.Starburst,1),hit-.01f,.18f);Slivers(f,kiss,-far,1.4f,8,red.Lightened(.2f),hit,.13f);Stagger(c,m,hit,-far,.34f,.36f,.65f);HcLamp(f.Hub("Rose lamp",chest+fh*1.1f),c,red.Lightened(.3f),4,.6f,1.3f,2.0f);
            // Red petals carry it to the friend who needs it most.
            for(int j=0;j<7;j++){int jj=j;float go=hit+.05f+.025f*j,land=go+.32f;float a=jj*.9f+r*2.2f;var rest=home+(x*MathF.Cos(a)+SZ*(.5f*MathF.Sin(a)))*.62f+face*.35f;Vector3 Way(float t){float u=Ease(t,go,land);return kiss.Lerp(rest,u)+SZ*((1.1f+.25f*(jj%3))*Crest(u))+x*(.4f*MathF.Sin(u*6+jj)*(1-u));}
                Flesh(f,null,"Petal",()=>Of("manor petal",ManPetal,new(-.28f,-.24f,-.08f),new(.28f,.24f,.16f),.0145f,p=>new(p.X<-.1f?.5f:0,0,0)),Manored(red,red,new("ff9aa0"),.5f,.7f,.06f),go,2.6f,t=>{float u=Ease(t,go,land);var fall=SZ*(-.35f*Ease(t,2.1f,2.6f));return Put(Way(Math.Min(t,land))+fall,new Basis(face,a+t*(6*(1-u)+.5f))*Stand(x,face)*new Basis(SX,.6f*MathF.Sin(t*5+jj)),1.25f);},.04f,.2f);if(j%2==0)InkStroke(f,"Petal's trail",Way,t=>(Math.Clamp(t-.1f,go,land-.004f),Math.Clamp(t-.02f,go+.004f,land)),face,SZ,.08f,.18f,go,land+.12f,(new("ffe6e0"),red.Lightened(.2f),new("38040f")));}
        }
        Pop(f.Light("Warmth arrives",home+face*.5f,3.0f,new("fff0ea"),Surface.Starburst,1),2.02f,.2f);GreenRise(f,c,ally,2.06f);HcLamp(f.Hub("Heal lamp",home+fh*1.2f),c,new("ff9a9a"),4,.7f,1.98f,2.7f);Brief(f.Floor("Warm ground",bed+SZ*.05f,2.6f,new("ff9a9a"),Surface.Wave,.8f),2.04f,.5f,.3f);
        return 0;
    }

    // ── Last Word · the stork scissors ───────────────────────────────────────
    static float ManBlade(Vector3 p)
    {
        // Half a pair of stork scissors in the plane Y = 0, pivot at the origin. The blade is half the beak along +X, the body lies behind and the leg ends in a ring.
        float d;{float h=p.X;float w=.11f*Math.Clamp((1.25f-h)/1.25f,0,1);float z=p.Z-w*.42f;d=MathF.Max(MathF.Max(MathF.Abs(z)-w,MathF.Abs(p.Y)-.035f*Math.Clamp((1.3f-h)/.9f,.2f,1)),MathF.Max(-h-.05f,h-1.25f))*.8f;}
        d=Join(d,Egg(p,new(-.04f,0,.03f),new(.19f,.075f,.17f)),.04f);d=Join(d,Hoop(p,default,SY,.05f,.03f),.01f);d=Join(d,Chain(p,.04f,(new(-.14f,0,.04f),.09f),(new(-.34f,0,.15f),.07f),(new(-.52f,0,.17f),.09f)),.04f);d=Join(d,Egg((p-new Vector3(-.76f,0,.2f)).Rotated(SY,.12f),default,new(.32f,.075f,.16f)),.05f);
        for(int k=0;k<4;k++)d=Bite(d,Chain(p,.005f,(new(-.62f-.08f*k,.075f,.32f-.02f*k),.012f),(new(-.78f-.09f*k,.08f,.13f),.014f)),.008f);d=Join(d,Chain(p,.02f,(new(-1.0f,0,.24f),.06f),(new(-1.2f,0,.32f),.02f)),.03f);
        d=Join(d,Chain(p,.03f,(new(-.84f,0,.1f),.05f),(new(-1.12f,0,.08f),.036f),(new(-1.3f,0,.2f),.036f)),.03f);return Join(d,Hoop(p*new Vector3(.86f,1,1),new(-1.36f,0,.3f),SY,.18f,.042f),.025f);
    }
    static float ManGirdle(Vector3 p)
    {
        // Half a ward worn like a belt: a plate band with studs, a border and a shield in front. The half is Y > 0 and front is +X.
        float r=new Vector2(p.X,p.Y).Length();float a=MathF.Atan2(p.Y,p.X);float d=MathF.Max(MathF.Abs(r-.74f)-.035f,MathF.Abs(p.Z)-.1f);foreach(int k in new[]{-1,1})d=Join(d,Hoop(p,new(0,0,.11f*k),SZ,.75f,.035f),.02f);float near=MathF.Round(a/.5f)*.5f;d=Join(d,Egg(p,new(.78f*MathF.Cos(near),.78f*MathF.Sin(near),0),Vector3.One*.065f),.02f);var q=p-new Vector3(.8f,0,0);d=Join(d,MathF.Max(Slab(q,default,new(.05f,.26f,.32f),.03f),-(q.Z+.36f-MathF.Abs(q.Y)*.8f)),.02f);return MathF.Max(d,-p.Y-.0f);
    }
    float StorkScissors(Casting c)
    {
        var s=LamentStudy!;if(s.Clean)return 0;
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float gift=.62f,hit=1.6f;
        var f=WakeRoom(c,2.8f);int m=s.Foe,self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var home=HcChest(c,self);var d=(chest-home)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var up=ScreenUp(face);
        var steel=Manored(ManSilver,ManGilt,ManTeal,.35f,1.3f,.3f,.55f);var ward=Manored(new("2a6a96"),ManMist,ManMist,.7f,1.2f,.25f,.2f);
        // Someone gives the foe a shield.
        float girth=MathF.Max(.74f,crown.Z*.4f);var waist=foot+SZ*(chest.Z-.08f);
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Ward half",()=>Of("manor girdle",ManGirdle,new(-.9f,-.07f,-.46f),new(.96f,.92f,.46f),.0245f,p=>new(p.X>.8f&&MathF.Abs(p.Y)<.05f?1:p.X>.78f&&MathF.Abs(p.Z)<.05f?.7f:0,MathF.Abs(MathF.Abs(p.Z)-.11f)<.04f||p.X>.8f?.9f:0,0)),ward,gift-.1f,2.3f,t=>{float land=Ease(t,gift-.1f,gift+.04f);float o=Math.Clamp((t-hit)/.36f,0,1);var way=x*kk;var set=Stand(fh,SZ);var b=kk>0?set:set*new Basis(SX,MathF.PI);float side=b.Column1.Dot(x)>0?1:-1;way=x*side;var p=waist+SZ*(1.5f*(1-land))+way*(.95f*o)+fh*(.25f*o)+SZ*(.45f*Crest(o)-(waist.Z-.35f)*o*o);return Put(p,new Basis(fh,-side*1.25f*o)*b,girth);},.05f,.2f,(q,t)=>q.SetShaderParameter("ember",.4f+.9f*Near(MathF.Abs(t-gift),.2f)));}
        Pop(f.Light("Ward given",chest+face*.6f,2.8f,AquaEdge,Surface.Starburst,.95f),gift,.2f);HcLamp(f.Hub("Ward lamp",chest+fh*1.1f),c,ManIce,4,.6f,gift-.05f,hit);
        // The scissors were lying at the banshee's side. They open, fly like a stork and close on the front of the ward.
        var goal=waist+fh*(.8f*girth)+face*.12f;const float size=1.12f;
        Vector3 At(float t){var rest=home+SZ*.75f+fh*.7f+far*.2f;if(t<.86f)return rest+SZ*(.12f*MathF.Sin(t*5));var before=goal-far*1.5f+up*.18f;return Track(t,(.86f,rest,default,1),(1.34f,before,rest.Lerp(before,.5f)+SZ*2.0f,1.2f),(1.5f,goal-far*1.62f+up*.2f,before,1),(hit,goal-far*.62f,goal-far*1.2f,1.7f),(1.78f,goal-far*.7f,goal-far*.66f,1),(2.3f,rest+SZ*.4f,rest.Lerp(goal,.5f)+SZ*2.0f,1));}
        Vector3 Look(float t){if(t is >.86f and <1.34f){var v=At(t+.03f)-At(t-.03f);var w=(v-face*v.Dot(face));var aim=w.Length()>.02f?w.Normalized():far;return aim.Lerp(far,Ease(t,1.2f,1.34f)).Normalized();}return t>1.84f?(far-up*.15f).Normalized():far;}
        float Gape(float t)=>t<gift?.05f:t<1.34f?.16f+.16f*MathF.Sin((t-gift)*17)*Ease(t,gift,.8f):t<1.5f?.16f+.36f*Ease(t,1.34f,1.5f):t<hit?.52f*(1-MathF.Pow((t-1.5f)/(hit-1.5f),2)):.03f+.05f*Crest((t-hit)/.2f);
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Stork scissors",()=>Of("manor blade",ManBlade,new(-1.68f,-.16f,-.24f),new(1.34f,.16f,.62f),.0215f,p=>new((p-new Vector3(-.02f,.07f,.05f)).Length()<.045f?1:0,p.X is >-1.12f and <-.2f&&p.Z>0?.85f:p.X<-1.12f?.6f:0,0)),steel,.08f,2.62f,t=>{var z=face.Cross(Look(t)).Normalized();if(z.Dot(up)<0)z=-z;var l=Look(t);var y=z.Cross(l);var b=new Basis(l,y,z);if(kk<0)b=b*new Basis(SX,MathF.PI);return Put(At(t)+face*(.04f*kk),b*new Basis(SY,-Gape(t)),size*(.3f+.7f*Ease(t,.08f,.36f)));},.08f,.2f,(q,t)=>q.SetShaderParameter("ember",.25f+.8f*Ease(t,gift,.8f)*(1-Ease(t,1.9f,2.3f))));
            InkStroke(f,"Scissors fly",t=>At(t)-Look(t)*.9f+up*(.2f*kk),t=>(Math.Clamp(t-.12f,.9f,1.336f),Math.Clamp(t-.02f,.904f,1.34f)),face,SZ,.08f,.18f,.9f,1.5f,ManInk);}
        Pop(f.Light("Eyes light",At(gift)+face*.3f,1.6f,ManTeal,Surface.Starburst,.9f),gift+.04f,.18f);
        // Snip.
        Pop(f.Light("Snip",goal+face*.4f,3.8f,ManPale,Surface.Starburst,1),hit-.01f,.2f);HcBurst(c,HcWorld(m),hit,4.0f,8);Slivers(f,goal,up,1.6f,12,ManIce.Lightened(.2f),hit,.14f);Scored(f,"Cut",[goal+up*.55f+far*.05f,goal+far*.02f,goal-up*.55f-far*.05f],.12f,ManPale,hit-.02f,.05f,.16f);Stagger(c,m,hit,far,.16f,.3f,.7f);HcLamp(f.Hub("Cut lamp",chest+fh*1.1f),c,ManTeal,4,.6f,hit,2.1f);
        return 0;
    }
}
