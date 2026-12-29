using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Riverpaw Gnoll's casts. Everything here was somebody's: a farm's tools, a farm's supper, a farm's scarecrow.
// The pack has tied its teeth to them and painted them, and now they do what the pack wants.
public partial class Valley
{
    public MarshalCase? RiverpawStudy;
    static readonly Color PackIron=new("46474f"),PackSteel=new("8d94a2"),PackRust=new("8e4c26"),PackWood=new("94683c"),PackWoodDark=new("4c3220"),PackFang=new("c4ad80"),PackRoast=new("a0401f"),PackFat=new("dcb878"),PackStraw=new("c99a34"),PackCoat=new("47603a"),PackSack=new("a98a5c");
    static RotSkin Stolen(Color body,Color second,Color vein,float ember=.6f,float metal=.3f,float dim=.35f)=>new(body,second,vein,vein.Darkened(dim),ember,4.5f,.4f,metal,.2f,.045f);
    static float FangCharm(Vector3 p){float d=Rod(p,default,new(0,0,-.34f),.02f,.02f);d=Join(d,Egg(p,new(0,0,-.27f),new(.065f,.065f,.05f)),.012f);return Join(d,Chain(p,.03f,(new(0,0,-.36f),.072f),(new(.03f,0,-.53f),.058f),(new(.12f,0,-.7f),.008f)),.02f);}
    // The pack's teeth, hung on whatever it took. They swing behind the thing they are tied to.
    void Charms(Sculpt f,Func<float,Vector3> at,Vector3 face,Color glow,int n,float from,float until,float size=.8f)
    {
        var across=SZ.Cross(face).Normalized();
        for(int j=0;j<n;j++){int jj=j;Flesh(f,null,"Pack charm",()=>Of("fang charm",FangCharm,new(-.12f,-.1f,-.74f),new(.18f,.1f,.05f),.0165f,p=>new(p.Z is >-.33f and <-.21f?1f:0,p.Z>-.2f?.9f:0,0)),Stolen(PackFang,PackWoodDark,glow,.35f,0),from,until,t=>{
            var v=(at(t)-at(t-.04f))/.04f;float a=Math.Clamp(-v.Dot(across)*.11f,-1.25f,1.25f)+.22f*MathF.Sin(t*(8+jj)+jj*2);return Put(at(t)+across*(.17f*(jj-(n-1)*.5f)),new Basis(face,a)*Stand(across,SZ),size*(1-.12f*(jj%2)));},.12f,.22f);}
    }
    // Along a set of beats, each reached by its own bend and its own hurry.
    static Vector3 Track(float t,params (float T,Vector3 P,Vector3 Via,float Pow)[] k)
    {
        if(t<=k[0].T)return k[0].P;for(int j=1;j<k.Length;j++)if(t<=k[j].T){float u=MathF.Pow((t-k[j-1].T)/(k[j].T-k[j-1].T),k[j].Pow);return k[j-1].P*((1-u)*(1-u))+k[j].Via*(2*u*(1-u))+k[j].P*(u*u);}return k[^1].P;
    }
    // The body itself is thrown up, or pressed down, and comes back to where it stood.
    void Heave(Casting c,int m,float t,float up,Vector3 way,float lean,float squash,float seconds,bool stays=false)
    {
        var body=Figures[m].GetChild<Node3D>(0);var dir=new Vector3(way.X,0,-way.Y).Normalized();Transform3D rest=default;var tween=Figures[m].CreateTween();tween.TweenInterval(Math.Max(.001f,c.Clock.Real(t)));tween.TweenCallback(Callable.From(()=>rest=body.Transform));
        tween.TweenMethod(Callable.From<float>(u=>{
            float h=u<.55f?Crest(u/.55f):0,s=u<.12f?u/.12f:1-Ease(u,.35f,1);if(stays)s=u<.92f?Ease(u,.1f,.5f):1-Ease(u,.92f,1);float q=squash*(u<.1f?u/.1f:MathF.Exp(-5*(u-.1f))*MathF.Cos((u-.1f)*22));
            var basis=new Basis(Vector3.Up.Cross(dir).Normalized(),lean*s)*Basis.FromScale(new Vector3(1+q*.6f,1-q,1+q*.6f))*rest.Basis;body.Transform=u>=1?rest:new(basis,rest.Origin+Vector3.Up*(up*h)+dir*(.3f*up*s));
        }),0f,1f,seconds*Math.Max(.45f,c.K));
    }
    void TurfKick(Sculpt f,Vector3 at,float when,int n,float reach)
    {
        for(int j=0;j<n;j++){var o=SX.Rotated(SZ,j*2.4f);var clod=f.Ovoid("Pack turf",at,o,.09f+.03f*(j%3),.15f,j%2==0?SodGreen:SodEarth,Surface.Bark);Arc(clod,at+SZ*.06f,at+o*(reach*(.6f+.14f*(j%4)))+SZ*.05f,.4f+.12f*(j%3),7);Brief(clod,when+.004f*j,.4f);}
    }

    // ── Rend · the hay fork ──────────────────────────────────────────────────
    static float HayFork(Vector3 p)
    {
        float d=Rod(p,new(-2.2f,0,0),new(-.1f,0,0),.062f,.074f)+.01f*MathF.Sin(p.X*9)*MathF.Sin(p.X*23+p.Z*20);d=Join(d,Rod(p,new(-.5f,0,0),new(-.02f,0,0),.1f,.09f),.02f);foreach(float x in new[]{-.62f,-.52f,-1.35f,-1.45f,-2.1f})d=Join(d,Hoop(p,new(x,0,0),SX,.075f,.036f),.015f);
        foreach(int k in new[]{-1,0,1}){float z=.48f*k;d=Join(d,k==0?Chain(p,.04f,(default,.09f),(new(.55f,.1f,0),.068f),(new(1.2f,.13f,0),.052f),(new(1.9f,-.02f,0),.007f)):Chain(p,.05f,(new(-.02f,0,0),.09f),(new(.14f,.03f,z*.75f),.08f),(new(.42f,.09f,z),.07f),(new(1.1f,.13f,z*1.05f),.052f),(new(1.75f,-.02f,z*.96f),.007f)),.07f);}
        return d;
    }
    float HexFork(Casting c)
    {
        c.Beats(.36f,.6f,1.02f,1.62f);
        const float hit=.78f,set=.87f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};var s=RiverpawStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        const float size=.98f;var iron=Stolen(PackIron,PackWood,c.Main,.7f,.4f,.25f);var front=fh*.62f;
        // It hangs over the shoulder with its teeth down. Then it comes down the whole front and stands in the turf.
        var wA=(over*.95f-SZ*.35f).Normalized();var wB=(over*.55f-SZ*.8f).Normalized();var wC=(over*.3f-SZ*.95f).Normalized();
        var A=chest-over*1.9f+SZ*1.25f+front;var B=chest-wB*(1.0f*size)+SZ*.15f+front;var C=foot+over*.62f+front-wC*(1.62f*size);
        Vector3 Way(float t){if(t<.64f)return(wA+SZ*(.35f*(1-Ease(t,.12f,.5f)))+SZ*(.25f*Ease(t,.52f,.64f))).Normalized();if(t<hit){float u=(t-.64f)/(hit-.64f);return(wA+SZ*.25f).Lerp(wB,u*u).Normalized();}float q=t>set?.09f*MathF.Sin((t-set)*52)*MathF.Exp(-6*(t-set)):0;return(wB.Lerp(wC,Math.Clamp((t-hit)/(set-hit),0,1))+over*q).Normalized();}
        Vector3 Neck(float t){if(t<.64f)return A-SZ*(1.1f*(1-Ease(t,.08f,.5f)))-over*(.3f*Ease(t,.5f,.64f));float u=Math.Clamp((t-.64f)/(hit-.64f),0,1);if(t<hit)return(A-over*.3f).Lerp(B,u*u);return B.Lerp(C,Math.Clamp((t-hit)/(set-hit),0,1));}
        Basis Set(float t){var w=Way(t);return Stand(w,w.Cross(face));}
        Flesh(f,null,"Hay fork",()=>Of("hay fork",HayFork,new(-2.36f,-.16f,-.64f),new(2f,.24f,.64f),.029f,p=>new(p.X>.35f?.85f*Math.Clamp((p.X-.35f)/1.1f,0,1):0,p.X<-.5f?.95f:0,p.X is >-.68f and <-.46f?.4f:0)),iron,.05f,1.5f,t=>Put(Neck(t),Set(t),size),.24f,.28f,(q,t)=>q.SetShaderParameter("ember",.6f+1.2f*Near(MathF.Abs(t-hit),.16f)));
        Charms(f,t=>Neck(t)-Way(t)*.56f,face,c.Light,3,.2f,1.46f,.85f);
        foreach(int k in new[]{-1,0,1}){int kk=k;InkStroke(f,"Fork furrow",t=>Neck(t)+Set(t)*new Vector3(1.6f,0,.47f*kk)*size+fh*.05f,t=>(.665f+.2f*Ease(t,1.0f,1.22f),Math.Clamp(t,.67f,set)),face,x,.105f,.36f,.665f,1.24f,(c.Light,c.Main,PackRust));}
        HcBurst(c,HcWorld(m),hit,3.6f,9);Pop(f.Light("Fork bites",chest+face*.8f,3.8f,c.Light,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+face*.3f,d,1.4f,8,c.Light,hit,.1f);Stagger(c,m,hit,d,.18f,.16f,.55f);HcLamp(f.Hub("Fork lamp",chest),c,c.Light,6,2.2f,hit-.02f,1.1f);
        var holes=foot+over*.62f+front;HcGrow(f.Floor("Fork holes",holes with{Z=.05f},1.5f,SodDark,Surface.Fracture,1),set-.01f,.06f,1.66f,.3f);TurfKick(f,holes with{Z=.05f},set,8,.9f);
        // What the teeth drew out of the arm runs down the iron.
        if(!s.Resisted){for(int j=0;j<6;j++){float at=.9f+.05f*j;var from=chest+front+x*(.25f*(j%3-1))+SZ*.3f;var bead=Lit(f.Ovoid("Strength drawn",from,SZ,.09f,.19f,j%2==0?TornSeal:c.Main,Surface.Plain),.9f);bead.Path.AddRange([from,from-SZ*.7f,holes with{Z=.08f}]);Brief(bead,at,.34f);}}
        return 0;
    }

    // ── Pounce · the smith's anvil ───────────────────────────────────────────
    static float PawPrint(float u,float v){float d=new Vector2(u/1.15f,v+.05f).Length()-.115f;for(int j=0;j<4;j++){float a=(j-1.5f)*.58f;var o=new Vector2(MathF.Sin(a)*.235f,MathF.Cos(a)*.215f-.03f);d=Math.Min(d,new Vector2((u-o.X)/.85f,v-o.Y).Length()-.056f);}return d;}
    static float Anvil(Vector3 p)
    {
        float d=Slab(p,new(-.05f,0,.36f),new(.55f,.25f,.16f),.03f);d=Join(d,Chain(p,.06f,(new(.4f,0,.38f),.21f),(new(.72f,0,.4f),.16f),(new(1.08f,0,.45f),.035f)),.09f);d=Join(d,Slab(p,new(-.62f,0,.42f),new(.18f,.2f,.09f),.03f),.04f);d=Join(d,Slab(p,new(0,0,0),new(.25f,.17f,.3f),.05f),.22f);
        d=Join(d,Slab(p,new(0,0,-.36f),new(.52f,.31f,.12f),.04f),.14f);foreach(int s in new[]{-1,1}){d=Bite(d,Egg(p,new(s*.56f,0,-.5f),new(.18f,.5f,.13f)),.03f);d=Bite(d,Egg(p,new(0,s*.36f,-.5f),new(.26f,.13f,.12f)),.03f);}
        d=Bite(d,Slab(p,new(-.62f,0,.52f),new(.05f,.05f,.1f),.01f),.01f);foreach(var (x,y) in new[]{(.2f,.26f),(-.35f,-.26f),(.02f,-.27f)})d=Bite(d,Egg(p,new(x,y,.53f),new(.1f,.06f,.05f)),.02f);foreach(int s in new[]{-1,1})d=Bite(d,MathF.Max(PawPrint(p.X,p.Z-.06f),MathF.Abs(p.Y-s*.2f)-.055f),.012f);return d;
    }
    static float PackLink(Vector3 p){float q=new Vector2(MathF.Max(MathF.Abs(p.X)-.09f,0),p.Z).Length()-.085f;return MathF.Sqrt(q*q+p.Y*p.Y)-.034f;}
    static ArrayMesh LinkMesh()=>Of("pack link",PackLink,new(-.23f,-.05f,-.14f),new(.23f,.05f,.14f),.0145f,p=>new(0,0,0));
    float AnvilDrop(Casting c)
    {
        c.Beats(.52f,.78f,1.36f,1.92f);
        const float hit=.98f,down=1.3f,gone=.79f;
        var f=WakeRoom(c,2.08f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var d=GunWay(c,HcChest(c,m));var over=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        const float size=1.2f;var iron=Stolen(PackIron,PackSteel,c.Main,.55f,.55f,.2f);var hang=crown+SZ*1.22f;var seat=crown+SZ*.42f;var rest=(foot+over*1.25f+fh*.75f)with{Z=.56f};
        // Hauled up on a chain, let go, and off the head into the grass.
        Transform3D Block(float t){
            float sway=.16f*MathF.Sin(t*11)*Ease(t,.2f,.4f)*(1-Ease(t,.7f,gone));var look=new Basis(SZ,.38f)*Stand(over,SZ);if(t<gone)return Put(hang+SZ*(.16f*Ease(t,.6f,gone))-SZ*(1.6f*(1-Ease(t,.1f,.42f)))-over*(.8f*(1-Ease(t,.1f,.42f))),new Basis(fh,sway)*look,size);
            if(t<hit){float u=(t-gone)/(hit-gone);return Put((hang+SZ*.16f).Lerp(seat,u*u),look,size);}
            float v=Math.Clamp((t-hit-.02f)/(down-hit-.02f),0,1);var p=seat.Lerp(rest,v)+SZ*(1.0f*4*v*(1-v)*(1-.25f*v));float roll=-over.Dot(x)*(MathF.Tau*v+.2f*Ease(t,down,down+.06f));return Put(p,new Basis(fh,roll)*look,size);}
        Flesh(f,null,"Anvil",()=>Of("pack anvil",Anvil,new(-.86f,-.37f,-.54f),new(1.16f,.37f,.66f),.0265f,p=>{bool side=MathF.Abs(p.Y)>.1f&&PawPrint(p.X,p.Z-.06f)<.03f;return new(side?1f:p.Z<-.43f?.65f:0,p.Z>.46f?.9f:0,p.Z is >-.24f and <.2f&&!side?.35f:0);}),iron,.08f,1.86f,Block,.24f,.3f,(q,t)=>q.SetShaderParameter("ember",.4f+.9f*Ease(t,.5f,.8f)+1.0f*Near(MathF.Abs(t-hit),.14f)-.7f*Ease(t,1.3f,1.7f)));
        for(int j=0;j<7;j++){int jj=j;var up=SZ*(.92f+.3f*j);Flesh(f,null,"Haul chain",LinkMesh,Stolen(PackIron,PackSteel,c.Main,.4f,.6f),.1f+.01f*j,gone+.42f,t=>{var b=Stand(SZ,jj%2==0?over:fh);if(t<gone){var q=Block(t).Origin;return Put(q+up+over*(.03f*MathF.Sin(t*30+jj)*Ease(t,.6f,gone)),b,1.15f);}float l=t-gone;return Put(hang+up+SZ*(1.2f*l*(jj+1)*.5f-3f*l*l)+over*((jj%2==0?1:-1)*1.3f*l),new Basis(fh,l*(9+jj))*b,1.15f);},.1f,.2f);}
        Pop(f.Light("Chain parts",hang+SZ*.9f+face*.3f,1.8f,c.Light,Surface.Spark,.95f),gone-.01f,.16f);Charms(f,t=>Block(t)*new Vector3(-.62f,-.24f,.4f),face,c.Light,2,.2f,hit,.8f);
        foreach(int k in new[]{-1,1}){int kk=k;InkStroke(f,"Anvil fall",t=>Block(t).Origin+over*(.5f*kk)+SZ*.5f,t=>(Math.Clamp(t-.1f,gone,hit-.004f),Math.Clamp(t,gone+.004f,hit)),face,x,.13f,.2f,gone,hit+.22f,(c.Light,c.Main,PackRust));}
        HcBurst(c,HcWorld(m,.9f),hit,5f,12);Pop(f.Light("Anvil lands",crown+face*.7f,4.8f,c.Light,Surface.Starburst,1),hit-.01f,.21f);HcLamp(f.Hub("Anvil lamp",crown),c,c.Light,7,3f,hit-.02f,1.4f);Heave(c,m,hit,0,d,.05f,.42f,.8f);
        foreach(var (r,j) in new[]{(1.7f,0),(1.25f,1)}){var ring=Brief(f.Add("Anvil ring",Shape.Torus,seat-SZ*.3f,r,r,j==0?c.Light:c.Main,Surface.Plain,Aim(SZ)),hit+.05f*j,.34f,.3f);ring.Thickness=.06f;Lit(ring,1f);}
        HcGrow(f.Floor("Driven earth",foot+SZ*.05f,3.3f,SodDark,Surface.Fracture,1),hit,.08f,1.98f,.35f);Brief(f.Floor("Driven ring",foot+SZ*.07f,3.6f,c.Main,Surface.Wave,.9f),hit,.4f,.25f);TurfKick(f,foot with{Z=.05f},hit,11,1.6f);Slivers(f,crown+face*.3f,d,1.5f,9,c.Light,hit,.11f);
        Pop(f.Light("Anvil thud",rest+face*.4f,2f,c.Main,Surface.Starburst,.8f),down-.01f,.16f);TurfKick(f,rest with{Z=.05f},down,8,1.0f);for(int j=0;j<2;j++){int kk=j==0?-1:1;Fume(f,null,"Anvil dust",LowBank,(DustDark,DustPale,c.Light),.7f,down,down+.5f,t=>Put((rest+over*(kk*(.3f+.9f*Ease(t,down,down+.45f))))with{Z=.05f},new Basis(SZ,kk+t*2),.4f+.4f*Ease(t,down,down+.4f)),null,new Vector2(6,2.2f));}HcGrow(f.Floor("Anvil bed",rest with{Z=.05f},2.1f,SodDark,Surface.Fracture,1),down,.08f,1.98f,.3f);
        return 0;
    }

    // ── Hamstring · the cart wheel ───────────────────────────────────────────
    static float CartWheel(Vector3 p)
    {
        float r=new Vector2(p.X,p.Z).Length(),a=MathF.Atan2(p.Z,p.X);float d=MathF.Max(MathF.Abs(r-.78f)-.075f,MathF.Abs(p.Y)-.075f)+.008f*MathF.Sin(a*24);d=Join(d,MathF.Max(MathF.Abs(r-.885f)-.034f,MathF.Abs(p.Y)-.1f),.012f);
        float n=MathF.Round(a/(MathF.Tau/8)),fold=a-n*(MathF.Tau/8);var q=new Vector3(r*MathF.Cos(fold),p.Y,r*MathF.Sin(fold));bool cracked=((int)n+8)%8==3;d=Join(d,Rod(q,new(.1f,0,0),new(cracked?.42f:.76f,cracked?.05f:0,0),.058f,cracked?.02f:.045f),.03f);d=Join(d,MathF.Max(r-.2f,MathF.Abs(p.Y)-.19f),.03f);d=Join(d,MathF.Abs(p.Y)<.25f?new Vector2(r,MathF.Abs(p.Y)-.19f).Length()-.12f:1e6f,.02f);
        float n2=MathF.Round(a/(MathF.Tau/11)),g=a-n2*(MathF.Tau/11);float tilt=((int)n2&1)==0?.05f:-.05f;d=Join(d,Chain(new(r*MathF.Cos(g),p.Y,r*MathF.Sin(g)),.02f,(new(.88f,0,0),.05f),(new(1.0f,tilt*.5f,.01f),.036f),(new(1.15f,tilt,.05f),.005f)),.015f);return d;
    }
    float RuttedWheel(Casting c)
    {
        c.Beats(.5f,.78f,1.4f,1.92f);
        const float one=.98f,two=1.24f,R=.95f;
        var f=WakeRoom(c,2.08f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();float turn=over.Dot(x)>0?1:-1;
        var wood=Stolen(PackWood,PackIron,MoonRot,.6f,.2f,.3f);var lane=foot+fh*.62f;var knee=foot+SZ*.75f;
        // Through the legs, round, and back through them.
        float Run(float t){if(t<one){float u=Math.Clamp((t-.12f)/(one-.12f),0,1);return -3.0f*(1-MathF.Pow(u,2.1f));}if(t<1.11f)return 1.55f*MathF.Sin((t-one)/(1.11f-one)*1.571f);if(t<two){float u=(t-1.11f)/(two-1.11f);return 1.55f*(1-u*u);}return -2.5f*(1-MathF.Exp(-3.4f*(t-two)));}
        Transform3D Wheel(float t){float g=Run(t);float hop=.2f*Crest((t-one+.03f)/.13f)+.16f*Crest((t-two+.03f)/.13f)+.05f*MathF.Abs(MathF.Sin(t*19))*(t<one?1:0);float lean=turn*.0f+.18f*Crest((t-one)/.26f)-1.35f*MathF.Pow(Ease(t,1.44f,1.74f),1.5f);var axis=fh.Rotated(SZ,.34f*turn*(1-.6f*Crest((t-one)/.26f)));var way=SZ.Cross(axis);var up=SZ.Rotated(way,-lean);var side=up.Cross(way).Normalized();
var b=new Basis(-side,-g*turn/R)*Stand(way,up);return Put(lane+over*g+SZ*(R*(MathF.Cos(lean)*.86f+.14f)+hop+.03f),b,1.02f);}
        Flesh(f,null,"Cart wheel",()=>Of("pack wheel",CartWheel,new(-1.19f,-.33f,-1.19f),new(1.19f,.33f,1.19f),.031f,p=>{float r=new Vector2(p.X,p.Z).Length();return new(r>.95f?.9f:r<.14f?.7f:0,r>.86f?.95f:r<.22f?.8f:0,0);}),wood,.06f,2.0f,Wheel,.22f,.24f,(q,t)=>q.SetShaderParameter("ember",.5f+1.2f*(Near(MathF.Abs(t-one),.12f)+Near(MathF.Abs(t-two),.12f))));
        InkStroke(f,"Wheel rut",t=>lane+over*Run(t)+SZ*.08f,t=>(Math.Max(.16f,t-.62f),Math.Clamp(t,.164f,1.11f)),SZ,face,.12f,.4f,.16f,1.62f,(RotPale,MoonRot,RotDeep));
        InkStroke(f,"Wheel rut back",t=>lane+fh*.22f+over*Run(t)+SZ*.09f,t=>(1.112f,Math.Clamp(t,1.116f,1.8f)),SZ,face,.12f,.4f,1.112f,1.98f,(RotPale,MoonRot,RotDeep));
        foreach(var (at,way) in new[]{(one,over),(two,-over)}){
            HcBurst(c,HcWorld(m,.35f),at,at==two?3.8f:3.1f,8);Pop(f.Light("Wheel bites",knee+face*.9f,at==two?3.6f:3f,RotPale,Surface.Starburst,1),at-.01f,.17f);Heave(c,m,at,at==two?.1f:.24f,way,-.2f,.0f,at==two?.6f:.24f);Slivers(f,knee+face*.4f,way,1.2f,7,PackWood,at,.12f);TurfKick(f,lane with{Z=.05f},at,6,1.0f);
            for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f+(at==two?.4f:0));var drop=Lit(f.Ovoid("Wheel venom",knee,SZ,.08f,.14f,j%2==0?MoonRot:RotPale,Surface.Plain),.7f);Arc(drop,knee+face*.4f,(foot+o*(.7f+.11f*j))with{Z=.05f},.5f,9);Brief(drop,at+.008f*j,.4f);}
        }
        for(int j=0;j<7;j++){float at=.3f+.1f*j;var p=lane+over*Run(at)-over*.6f;Fume(f,null,"Wheel dust",LowBank,(DustDark,DustPale,RotPale),.55f,at,at+.5f,t=>Put(p with{Z=.05f}-over*(.4f*(t-at)),new Basis(SZ,at*9+t),.25f+.35f*Ease(t,at,at+.4f)),null,new Vector2(6,2.2f));}
        HcLamp(f.Hub("Wheel lamp",knee),c,MoonRot,5,2f,one-.02f,1.8f);
        return 0;
    }

    // ── War Yip · somebody's supper ──────────────────────────────────────────
    static float Haunch(Vector3 p,int bites)
    {
        float bone=Rod(p,new(-1.02f,0,0),new(.4f,0,0),.07f,.09f);foreach(int s in new[]{-1,1})bone=Join(bone,Egg(p,new(-1.07f,0,s*.075f),new(.11f,.1f,.1f)),.04f);bone=Join(bone,Egg(p,new(.42f,0,0),new(.12f,.13f,.13f)),.05f);if(bites>2)return Join(bone,Egg(p,new(-.1f,.02f,.05f),new(.14f,.1f,.09f)),.04f);
        float meat=Join(Egg(p,new(.02f,0,0),new(.5f,.36f,.38f)),Egg(p,new(-.4f,0,-.02f),new(.32f,.2f,.22f)),.14f);meat=Join(meat,Egg(p,new(.02f,0,.2f),new(.42f,.3f,.24f)),.05f)+.014f*MathF.Sin(p.X*21)*MathF.Sin(p.Z*17+p.Y*13);meat=MathF.Max(meat,p.X-.37f);
        void Take(Vector3 at,float r){for(int j=0;j<5;j++){float a=(j-2)*.42f;meat=Bite(meat,Egg(p,at+new Vector3(MathF.Sin(a)*r,(j%2-.5f)*.06f,-MathF.Cos(a)*r*.32f*MathF.Sign(at.Z)),new(.15f,.55f,.2f)),.02f);}}
        if(bites>0)Take(new(.12f,0,.4f),.34f);if(bites>1){Take(new(.02f,0,-.36f),.38f);meat=Bite(meat,Egg(p,new(.34f,0,.05f),new(.2f,.5f,.3f)),.03f);}
        return Join(bone,meat,.03f);
    }
    static ArrayMesh HaunchMesh(int k)=>Of("haunch "+k,p=>Haunch(p,k),new(-1.24f,-.42f,-.44f),new(.6f,.42f,.5f),.0285f,p=>{float r=new Vector2(p.Y,p.Z).Length();bool bone=p.X<-.66f||r<.125f||k>2;bool eaten=k>0&&!bone&&Haunch(p,0)<-.045f;return new(!bone&&!eaten&&MathF.Sin(p.X*15+p.Z*7)>.72f?.75f:p.X>.33f&&r<.1f?1f:eaten?.18f:0,bone?1f:!eaten&&p.Z>.24f?.75f:0,eaten?.0f:0);});
    static float RoastSpit(Vector3 p)
    {
        float d=Rod(p,new(-1.85f,0,1.2f),new(1.85f,0,1.2f),.045f,.045f);d=Join(d,Chain(p,.02f,(new(1.85f,0,1.2f),.045f),(new(1.85f,0,.95f),.045f),(new(2.02f,0,.95f),.05f)),.02f);foreach(int s in new[]{-1,1}){d=Join(d,Rod(p,new(s*1.56f,.03f,-.3f),new(s*1.6f,0,1.0f),.075f,.06f)+.012f*MathF.Sin(p.Z*17),.03f);foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(s*1.6f,0,1.0f),.06f),(new(s*1.6f+k*.13f,0,1.2f),.05f),(new(s*1.6f+k*.16f,0,1.42f),.025f)),.03f);}return d;
    }
    float PackSupper(Casting c)
    {
        c.Beats(.5f,.84f,1.34f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.06f);var s=RiverpawStudy!;var face=HcCam(c);var x=SZ.Cross(face);var d=WatchWay(c,s.Foe);var home=HcFoot(c,c.Who.Id);var fh=(face with{Z=0}).Normalized();Color gold=new("ffc23a"),white=new("fff0c0"),coal=new("ff8a26");
        var roast=new RotSkin(PackRoast,PackFat,gold,new("c06a14"),.4f,5f,.28f,0,.25f,.03f);var fire=home+d*1.55f+x*.55f;fire.Z=0;float Off(int j)=>.62f+.05f*j;
        Flesh(f,null,"Roasting spit",()=>Of("roast spit",RoastSpit,new(-1.96f,-.12f,-.36f),new(2.1f,.16f,1.48f),.0285f,p=>new(p.Z is >1.1f and <1.3f&&MathF.Abs(p.X)<1.3f?.35f:0,p.Z>1.1f||p.X>1.75f?1:0,0)),Stolen(PackWood,PackIron,coal,.3f,.1f),.04f,1.72f,t=>Put(fire-SZ*(.9f*(1-Ease(t,.04f,.26f))),Stand(x,SZ),1),.1f,.3f);
        HcGrow(f.Floor("Cook earth",fire with{Z=.05f},2.6f,SodDark,Surface.Fracture,1),.04f,.16f,1.9f,.35f);HcGrow(f.Floor("Cook coals",fire with{Z=.07f},2.4f,coal,Surface.Corona,.9f),.12f,.3f,1.7f,.35f);HcLamp(f.Hub("Cook lamp",fire+SZ*.7f),c,coal,5.5f,2f,.15f,1.5f);
        for(int j=0;j<9;j++){float at=.16f+.09f*j;int jj=j;var p=fire+x*(.95f*(((j*4)%7)-3)/3f)+fh*(.12f*(j%3-1));for(int k=0;k<2;k++){int kk=k;InkStroke(f,"Cook flame",t=>{float u=Math.Clamp((t-at)/.4f,0,1);return p+x*(.13f*MathF.Sin(u*7+jj*2+kk*2.4f)*(1-.5f*u)+.1f*kk)+SZ*(.05f+(1.05f-.3f*kk)*u);},t=>(Math.Clamp(t-.2f,at,at+.39f),Math.Clamp(t,at+.004f,at+.4f)),face,SZ,.14f-.04f*kk,.16f,at,at+.6f,(white,coal,new Color("7a1c08")));}}
        // The yip knocks it off the fire.
        var muzzle=HcCrown(c,c.Who.Id)-SZ*.4f+d*.55f;for(int j=0;j<3;j++){int jj=j;float at=.54f+.05f*j;var ring=Brief(f.Add("Yip",Shape.Torus,muzzle+d*(.35f*j),.5f+.35f*j,.5f+.35f*j,j==0?white:gold,Surface.Plain,Aim(d)),at,.22f,.4f);ring.Thickness=.09f;Lit(ring,1f);}
        foreach(int m in c.Marks){
            int row=Array.IndexOf(c.Marks,m);float off=Off(row);var crown=HcCrown(c,m);var spot=fire+x*(.95f*(row-1))+SZ*1.2f;var mouth=crown-SZ*.32f+d*.72f+fh*.15f;var drop=(HcFoot(c,m)+d*1.25f+x*.25f)with{Z=.13f};float sg=row%2==0?1:-1;
            Transform3D Joint(float t){
                var hang=Stand(x*sg,SZ);if(t<off)return Put(spot,new Basis(x,t*8+row)*hang,.82f);
                if(t<hit){float u=(t-off)/(hit-off);return Put(spot.Lerp(mouth,u)+SZ*(1.1f*Crest(u)),new Basis(fh,sg*MathF.Tau*u+.5f*u)*new Basis(x,(off*8+row)*(1-u))*hang,.82f+.1f*u);}
                float tug=t<hit+.3f?.12f*Crest(((t-hit)%.12f)/.12f):0;var held=new Basis(fh,.5f)*hang;if(t<hit+.3f)return Put(mouth-d*tug+SZ*(tug*.4f),new Basis(d,tug*2)*held,.92f);float v=Math.Clamp((t-hit-.3f)/.24f,0,1);var p=mouth.Lerp(drop,v);p.Z=Mathf.Lerp(mouth.Z,drop.Z,v*v)+(v>=1?.12f*MathF.Abs(MathF.Sin((t-hit-.54f)*14))*MathF.Exp(-8*(t-hit-.54f)):0);return Put(p,new Basis(fh,-sg*(1.8f*v))*held,.92f);
            }
            void Cut(int k,float a,float b,float rise,float fall)=>Flesh(f,null,"Haunch",()=>HaunchMesh(k),roast,a,b,Joint,rise,fall,(q,t)=>q.SetShaderParameter("ember",.35f+.9f*Near(MathF.Abs(t-hit),.12f)));
            Cut(0,.1f+.03f*row,hit,.2f,0);Cut(1,hit,hit+.12f,0,0);Cut(2,hit+.12f,hit+.27f,0,0);Cut(3,hit+.27f,1.92f,0,.26f);
            InkStroke(f,"Supper trail",t=>Joint(t).Origin,t=>(Math.Clamp(t-.16f,off,hit-.004f),Math.Clamp(t,off+.004f,hit)),face,SZ,.17f,.2f,off,hit+.2f,(white,gold,new Color("a04a10")));
            for(int b=0;b<3;b++){float at=hit+.12f*b;Pop(f.Light("Bite",mouth+face*.4f,b==0?2.6f:1.7f,b==0?white:gold,Surface.Starburst,.95f),at-.01f,.14f);if(b<2)Stagger(c,m,at-.03f,d,.16f,.14f,.13f);for(int j=0;j<5;j++){var o=x.Rotated(face,j*1.257f+b);var crumb=Lit(f.Ovoid("Crumb",mouth,o,.06f,.1f,j%2==0?PackRoast:gold,Surface.Plain),.5f);Arc(crumb,mouth+face*.2f,(mouth+o*(.7f+.1f*j))with{Z=.06f},.25f,8);Brief(crumb,at+.005f*j,.38f);}}
            // And then they are up and away.
            float gain=s.Improved?.2f:.15f;
            var foot=HcFoot(c,m);Brief(f.Floor("Fed ring",foot+SZ*.06f,2.5f,gold,Surface.Wave,.9f),hit+.24f,.42f,.3f);for(int j=0;j<8;j++){float a=j*.785f;var o=SX.Rotated(SZ,a);var tuft=Lit(f.Limb("Hackle",foot+o*.75f+SZ*.03f,foot+o*.98f+SZ*(.5f+.14f*(j%3)),.13f,j%2==0?gold:coal,Surface.Plain,kind:Shape.Cone),.75f);HcGrow(tuft,hit+.24f+.012f*j,.09f,1.8f,.25f);}
        }
        return 0;
    }

    // ── Scrap Fight · the scrap flail ────────────────────────────────────────
    static float ScrapForm(Vector3 p,int k)
    {
        // Each lies in the XY plane with its back to the ball.
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);
        switch(k){
            case 0:{float q=MathF.Max(MathF.Abs(r-.25f)-.062f,MathF.Abs(p.Z)-.04f);q=Bite(q,Slab(p,new(-.3f,0,0),new(.2f,.13f,.2f),.02f),.02f);for(int j=0;j<6;j++){float b=-2f+.8f*j;q=Bite(q,Egg(p,new(.25f*MathF.Cos(b),.25f*MathF.Sin(b),.04f),new(.025f,.025f,.04f)),.01f);}return q;}
            case 1:{float n=MathF.Cos(a*9)>0?.3f:.235f;float q=MathF.Max(r-n,MathF.Abs(p.Z)-.05f)*.8f;q=Bite(q,MathF.Max(r-.09f,-1),.015f);for(int j=0;j<4;j++){float b=j*1.571f+.4f;q=Bite(q,Egg(p,new(.165f*MathF.Cos(b),.165f*MathF.Sin(b),0),new(.045f,.045f,.2f)),.01f);}return q;}
            case 2:{float w=.24f*(1-Math.Clamp((p.X+.3f)/.8f,0,1));float q=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,-p.X-.32f),MathF.Abs(p.Z-.45f*p.X*p.X)-.035f)*.8f;return Join(q,Rod(p,new(-.3f,0,0),new(.25f,0,.05f),.05f,.02f),.02f);}
            case 3:{float w=.1f-.05f*Math.Clamp(p.X,0,.6f);float q=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,MathF.Max(-p.X-.2f,p.X-.5f-.12f*MathF.Sin(p.Y*40)))*.8f,MathF.Abs(p.Z)-(.045f-.3f*MathF.Abs(p.Y)));q=Join(q,Slab(p,new(-.2f,0,0),new(.035f,.2f,.045f),.02f),.02f);return Join(q,Rod(p,new(-.2f,0,0),new(-.42f,0,0),.045f,.05f),.02f);}
            default:{float q=MathF.Max(MathF.Abs(p.Z-.09f+.7f*r*r)-.03f,r-.31f)*.8f;q=Join(q,Hoop(p,new(0,0,.03f),SZ,.3f,.03f),.02f);return Join(q,Hoop(p,new(0,0,.14f),SY,.07f,.022f),.015f);}
        }
    }
    static ArrayMesh Scrap(int k)=>Of("scrap "+k,p=>ScrapForm(p,k),new(-.5f,-.36f,-.12f),new(.68f,.36f,.26f),.0205f,p=>new(p.Z<-.02f?.4f:0,MathF.Sin(p.X*23+k)*MathF.Sin(p.Y*19)>.15f?.9f:0,0));
    static float ScrapCore(Vector3 p){float d=Egg(p,default,new(.29f,.29f,.29f));foreach(var n in new Vector3[]{SX,SY,new(.6f,.6f,.5f)})d=Join(d,Hoop(p,default,n.Normalized(),.29f,.04f),.02f);for(int j=0;j<14;j++){float z=1-(j+.5f)/7f,q=MathF.Sqrt(1-z*z),a=j*2.4f;var o=new Vector3(q*MathF.Cos(a),q*MathF.Sin(a),z);d=Join(d,Rod(p,o*.22f,o*.48f,.045f,.006f),.02f);}return d;}
    static float FlailGrip(Vector3 p){float d=Rod(p,new(-.95f,0,0),default,.07f,.08f)+.01f*MathF.Sin(p.X*30);foreach(float x in new[]{-.9f,-.05f})d=Join(d,Hoop(p,new(x,0,0),SX,.075f,.035f),.02f);return Join(d,Hoop(p,new(.09f,0,0),SY,.075f,.026f),.02f);}
    float ScrapFlail(Casting c)
    {
        c.Beats(.5f,.9f,1.46f,2.3f);
        const float one=.74f,two=.97f,hit=1.2f,apart=1.52f;
        var f=WakeRoom(c,2.48f);var s=RiverpawStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color hot=new("ff8a2a"),white=new("ffe6b0");
        var junk=new RotSkin(PackSteel.Darkened(.25f),PackRust,c.Main,hot.Darkened(.15f),.5f,5f,.4f,.5f,.2f,.05f);var hand=chest-over*1.75f+SZ*.95f+fh*.6f;var near=fh*.55f;var lies=(foot+over*.75f+fh*1.0f)with{Z=.62f};
        // Three swings of one chain, and every swing comes back heavier.
        Vector3 Ball(float t)=>Track(t,(.1f,hand-SZ*1.4f-over*.2f,default,1),(.5f,hand+SZ*1.25f-over*.55f,hand-over*1.7f+SZ*.2f,1),(one,chest-over*.45f+SZ*.35f+near,hand+SZ*1.9f+over*1.5f,2.2f),(.83f,chest-over*1.35f-SZ*.95f+near,chest-over*1.1f+SZ*.1f+near,.7f),(two,chest-over*.35f-SZ*.35f+near*1.3f,chest-over*.7f-SZ*1.35f+near,2f),(1.07f,hand+SZ*1.55f+over*.1f,chest-over*1.7f+SZ*.3f+near,.7f),(hit,chest-over*.25f+SZ*.55f+near,chest+SZ*2.7f-over*.2f+near,2.4f),(1.38f,lies,chest+over*.7f+SZ*.6f+near*1.6f,1.4f));
        float Grown(float t)=>1f+.28f*Ease(t,.76f,.95f)+.34f*Ease(t,1.0f,1.17f);
        Basis Roll(float t){float a=t<hit?t*9:hit*9+1.2f*(1-MathF.Exp(-5*(t-hit)));return new Basis((SZ*.4f+fh).Normalized(),a);}
        Vector3 Tip(float t){var way=(Ball(t)-hand).Normalized();return hand+(way*.7f+SZ*.25f).Normalized()*.35f;}
        Flesh(f,null,"Flail grip",()=>Of("flail grip",FlailGrip,new(-1.06f,-.13f,-.2f),new(.22f,.13f,.2f),.0205f,p=>new(0,p.X is >-.86f and <-.1f?.9f:0,0)),junk with{Second=PackWood},.08f,1.46f,t=>{var way=(Ball(t)-hand).Normalized();way=(way*.7f+SZ*.25f).Normalized();return Put(Tip(t),Stand(way,(way.Cross(face)).Normalized()),1f);},.2f,.24f);
        Charms(f,t=>Tip(t)-SZ*.05f,face,c.Light,2,.2f,1.42f,.75f);
        for(int j=0;j<9;j++){int jj=j;Flesh(f,null,"Flail link",LinkMesh,Stolen(PackSteel.Darkened(.2f),PackRust,c.Main,.4f,.6f),.1f,1.5f,t=>{float u=(jj+.6f)/9f;var a=Tip(t);var b=Ball(t);float len=(b-a).Length();float sag=Math.Max(0,2.3f-len)*.45f;Vector3 At(float w)=>a.Lerp(b,w)-SZ*(sag*Crest(w));var way=(At(u+.05f)-At(u-.05f)).Normalized();var spread=way.Cross(jj%2==0?face:(face+way.Cross(face)).Normalized()).Normalized();return Put(At(u),Stand(way,spread),1.0f*Math.Clamp(len/2.1f,.75f,1.25f));},.16f,.24f);}
        Flesh(f,null,"Flail heart",()=>Of("scrap core",ScrapCore,Vector3.One*-.52f,Vector3.One*.52f,.0265f,p=>new(p.Length()<.3f?.7f:0,p.Length()>.36f?.6f:0,0)),junk,.1f,1.9f,t=>Put(Ball(t),Roll(t),.95f+.15f*(Grown(t)-1)),.2f,.3f,(q,t)=>q.SetShaderParameter("ember",.5f+1.2f*Ease(t,1.02f,hit)*(1-Ease(t,1.4f,1.8f))));
        // What was lying about gets up and joins in.
        for(int j=0;j<17;j++){
            int jj=j,tier=j<5?0:j<10?1:2;float z=1-2*(j+.5f)/17f,rr=MathF.Sqrt(1-z*z),a=j*2.4f;var o=new Vector3(rr*MathF.Cos(a),rr*MathF.Sin(a),z);float go=tier==0?.12f+.03f*j:tier==1?.72f+.02f*(j-5):.95f+.018f*(j-10),dock=go+(tier==0?.24f:.15f),reach=tier==0?.3f:tier==1?.46f:.62f;
            var lay=(foot+SX.Rotated(SZ,j*2.1f)*(1.2f+.14f*(j%5))+fh*.5f)with{Z=.08f};var spin=new Vector3(j%2==0?1:-.5f,.4f*(j%3-1),1).Normalized();var set=Stand((o.Cross(MathF.Abs(o.Z)>.9f?SX:SZ)).Normalized(),o);var fling=(SX.Rotated(SZ,j*2.4f)*(.6f+.12f*(j%4)));
            Flesh(f,null,"Flying scrap",()=>Scrap(jj%5),junk,go-.02f,2.02f+.02f*(j%6),t=>{
                float size=1.0f+.16f*(jj%3);var seat=Ball(t)+Roll(t)*o*(reach*(tier==0?Mathf.Lerp(1,1.1f,Grown(t)-1):1));var on=Roll(t)*set;
                if(t<dock){float u=Math.Clamp((t-go)/(dock-go),0,1);u*=u;return Put(lay.Lerp(seat,u)+SZ*(.5f*Crest(u)),on*new Basis(spin,(1-u)*7),size*(.6f+.4f*u));}
                float cut=apart+.012f*jj;if(t<cut)return Put(seat,on,size);float l=t-cut;var from=Ball(cut)+Roll(cut)*o*reach;var p=from+fling*(1.5f*(1-MathF.Exp(-3*l)))+SZ*(1.1f*l-5.5f*l*l);if(p.Z<.09f)p.Z=.09f;return Put(p,new Basis(spin,Math.Min(l,.42f)*9)*(Roll(cut)*set),size);
            },tier==0?.12f:.04f,.26f,(q,t)=>q.SetShaderParameter("ember",.35f+1.1f*Near(MathF.Abs(t-dock),.09f)+1.3f*Ease(t,1.02f,hit)*(1-Ease(t,1.36f,1.7f))));
        }
        foreach(var (a,b,w) in new[]{(.56f,one,.2f),(.85f,two,.26f),(1.08f,hit,.36f)})InkStroke(f,"Flail road",t=>Ball(t),t=>(Math.Clamp(t-.09f,a,b-.004f),Math.Clamp(t,a+.004f,b)),face,SZ,w,.2f,a,b+.2f,(white,hot,PackRust));
        foreach(var (at,power,way) in new[]{(one,2.8f,over),(two,3.2f,over*.4f+SZ*.6f),(hit,4.6f,d)}){
            bool last=at==hit;var spot=chest+near*.6f+SZ*(at==two?-.3f:.3f);HcBurst(c,HcWorld(m),at,power,last?13:7);Pop(f.Light("Scrap lands",spot+face*.5f,power,last?white:hot,Surface.Starburst,1),at-.01f,last?.2f:.15f);Slivers(f,spot,over,last?1.8f:1.2f,last?12:7,last?hot:PackSteel,at,.12f);
            if(last)Stagger(c,m,at,d,.3f,-.24f,.85f);else Heave(c,m,at,at==two?.2f:0,over,at==two?-.12f:.16f,0,.21f);
        }
        if(!s.Clean){
            // The heavy one finds the gap.
            var spot=chest+SZ*.35f+face*.9f;for(int j=0;j<10;j++){var o=x.Rotated(face,j*.628f+.15f);var ray=Lit(f.Limb("Clean hit",spot+o*.55f,spot+o*(1.55f+.55f*(j%2)),.24f,j%2==0?white:hot,Surface.Plain,kind:Shape.Cone),1f);Brief(ray,hit+.004f*j,.2f);}Pop(f.Light("Clean hit glow",spot,5.2f,hot,Surface.Corona,.9f),hit+.02f,.42f);Brief(f.Floor("Clean hit ring",foot+SZ*.07f,3.8f,hot,Surface.Wave,.95f),hit,.42f,.25f);
        }
        HcLamp(f.Hub("Scrap lamp",chest),c,hot,6,2.4f,one-.02f,1.8f);HcGrow(f.Floor("Scrap bed",lies with{Z=.05f},2.0f,SodDark,Surface.Fracture,1),1.37f,.08f,2.36f,.3f);TurfKick(f,lies with{Z=.05f},1.37f,8,1.1f);
        return 0;
    }

    // ── Soft Throat · the river gaff ─────────────────────────────────────────
    static float RiverGaff(Vector3 p)
    {
        // The pole runs back along -X. The hook hangs off the front and its point comes back at you.
        float d=Rod(p,new(-2.5f,0,0),new(0,0,0),.062f,.075f)+.01f*MathF.Sin(p.X*8)*MathF.Sin(p.X*21);for(int j=0;j<7;j++)d=Join(d,Hoop(p,new(-.95f+.09f*j,0,0),SX,.07f,.034f),.012f);d=Join(d,Rod(p,new(-.36f,0,0),new(.05f,0,0),.105f,.085f),.02f);
        d=Join(d,Chain(p,.05f,(new(.0f,0,0),.085f),(new(.5f,0,-.06f),.085f),(new(.86f,0,.08f),.09f),(new(1.03f,0,.4f),.085f),(new(.9f,0,.74f),.07f),(new(.6f,0,.84f),.052f),(new(.26f,0,.66f),.006f)),.05f);d=Join(d,Chain(p,.03f,(new(.56f,0,.8f),.05f),(new(.68f,0,.58f),.006f)),.03f);return Bite(d,Slab(p,new(.98f,.09f,.3f),new(.05f,.04f,.3f),.02f),.02f);
    }
    static float ThroatSeam(Vector3 p){float u=Math.Clamp(MathF.Abs(p.X)/.6f,0,1),mid=-.22f*(1-u*u)+.02f*MathF.Sin(p.X*26),w=.085f*MathF.Pow(1-u,.6f);return(MathF.Max(MathF.Abs(p.Z-mid)-w,MathF.Abs(p.Y+.25f*p.X*p.X)-.05f))*.7f;}
    float RiverHook(Casting c)
    {
        c.Beats(.56f,.98f,1.46f,2.3f);
        const float seated=.96f,hit=1.2f,free=1.4f;
        var f=WakeRoom(c,2.48f);var s=RiverpawStudy!;bool soft=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        Color wet=new("4fc3ff"),pale=new("d8f6ff"),deep=new("143a52"),red=new("ff3b30"),flesh=new("ffd0a0");var iron=new RotSkin(PackIron.Lerp(PackSteel,.45f),PackWood,wet,wet.Darkened(.4f),.5f,5f,.3f,.55f,.35f,.045f);
        var figure=Figures[m].GetChild<Node3D>(0);Vector3? stood=null;Vector3 Body(){var q=W(figure.GlobalPosition-c.Centre);stood??=q;return q-stood.Value;}
        var throat=crown-SZ*.62f;float rise=soft?1.0f:.55f;
        // It comes over the shoulder, goes in under the jaw, takes up the slack, and is pulled.
        float Lift(float t)=>t<hit?0:Crest(Math.Clamp((t-hit)/.36f,0,1)*.62f)*rise;
        Vector3 Bowl(float t){if(t<free){var p=Track(t,(.1f,throat+SZ*2.1f+over*1.4f,default,1),(.56f,throat+over*1.05f+SZ*.55f,throat+SZ*1.9f+over*1.5f,1.1f),(.76f,throat+over*.8f-SZ*.55f,throat+over*1.1f,1),(seated,throat+over*.12f-SZ*.22f,throat+over*.3f-SZ*.7f,1),(1.1f,throat+over*.12f-SZ*.34f,throat+over*.12f-SZ*.28f,1),(hit,throat+over*.08f-SZ*.05f,throat+over*.1f-SZ*.2f,2));return p+SZ*Lift(t)-over*(.35f*Ease(t,hit,free))+fh*.5f;}float l=t-free;return Bowl(free-.001f)+(SZ*1.6f-over*1.5f)*(1-MathF.Exp(-4*l));}
        Vector3 Shaft(float t){float a=Mathf.Lerp(.95f,.42f,Ease(t,.5f,seated))+.5f*Ease(t,hit,free+.1f);return(over*MathF.Sin(a)-SZ*MathF.Cos(a)).Normalized();}
        Transform3D Gaff(float t){var w=Shaft(t);var up=w.Cross(face)*-1;if(up.Dot(over)>0)up=-up;var b=Stand(w,up);return Put(Bowl(t)-b*new Vector3(.95f,0,.4f)*1.0f,b,1.0f);}
        Flesh(f,null,"River gaff",()=>Of("river gaff",RiverGaff,new(-2.6f,-.14f,-.2f),new(1.18f,.14f,.96f),.0265f,p=>new(p.X>.05f&&p.Z>.5f?.55f*Near(p.X-.26f,.7f):0,p.X<-.36f?.95f:0,p.X is >-1.02f and <-.36f?.35f:0)),iron,.06f,1.9f,Gaff,.24f,.34f,(q,t)=>q.SetShaderParameter("ember",.45f+1.1f*Near(MathF.Abs(t-hit),.2f)));
        Charms(f,t=>Gaff(t)*new Vector3(-.4f,.05f,-.05f),face,pale,3,.2f,1.84f,.85f);
        for(int j=0;j<4;j++){int jj=j;var weed=f.Hub("Gaff weed",default);HcSpan(weed,.22f+.04f*j,1.8f,.02f);weed.Animate=(p,l)=>{float t=l+weed.StartAt;p.Node.Position=Gaff(t)*new Vector3(.2f+.24f*jj,0,-.06f+.05f*jj*jj*.4f);p.Node.Basis=Turned(p,new Basis(face,.3f*MathF.Sin(t*7+jj)));};HcGrow(On(Forged(f,weed,"River weed",[default,-SZ*.2f+x*.05f,-SZ*.42f-x*.05f,-SZ*(.58f+.1f*(j%2))],face,'F',.055f,j%2==0?WeedDark:WeedDark.Lightened(.2f),Surface.Bark),weed),.22f+.04f*j,.2f,1.76f,.3f);}
        for(int j=0;j<14;j++){float at=.26f+.055f*j;var q=Gaff(at)*new Vector3(-.4f+.3f*(j%5),0,0);var drip=Lit(f.Ovoid("Gaff water",q,SZ,.07f,.18f,j%3==0?pale:wet,Surface.Plain),.6f);drip.Path.AddRange([q,q-SZ*(q.Z*.3f),q with{Z=.06f}]);Brief(drip,at,.34f);drip.FadeOut=.03f;}
        Pop(f.Light("Point seats",throat+face*.7f,1.7f,pale,Surface.Starburst,.9f),seated-.01f,.14f);
        InkStroke(f,"Gaff haul",t=>Bowl(t)-SZ*.1f,t=>(Math.Clamp(t-.14f,hit,1.62f),Math.Clamp(t,hit+.004f,1.66f)),face,x,.2f,.24f,hit,1.84f,(pale,wet,deep));
        // Low on blood, the throat is only a seam. It opens.
        var seam=new RotSkin(red.Darkened(.25f),flesh,red,red.Darkened(.05f),1.1f,5f,.4f,0,.3f,.06f);float wide=soft?1.0f:.55f;
        Flesh(f,null,"Throat seam",()=>Of("throat seam",ThroatSeam,new(-.66f,-.16f,-.4f),new(.66f,.1f,.14f),.0165f,p=>new(.95f,0,0)),seam,hit-.02f,soft?1.66f:1.52f,t=>{var b=Stand(x,SZ);float open=Ease(t,hit-.02f,hit+.1f);return new(b*Basis.FromScale(new Vector3(wide*open,wide,wide*(.5f+.9f*open))),throat+Body()+face*.62f+SZ*.08f);},.0f,.12f);
        int spray=soft?16:7;for(int j=0;j<spray;j++){var o=x.Rotated(face,-.5f+4.1f*j/spray);var bead=Lit(f.Ovoid("Throat light",throat,o,.09f,.2f,j%3==0?flesh:red,Surface.Plain),.85f);Arc(bead,throat+face*.6f,(foot+o*(.8f+.1f*(j%5))+fh*.4f)with{Z=.06f},.5f+.14f*(j%4),9);Brief(bead,hit+.012f*j,.44f);}
        if(soft){for(int j=0;j<7;j++){var o=x.Rotated(face,(j-3)*.42f+1.571f);var fan=Lit(f.Limb("Throat fan",throat+face*.7f+o*.2f,throat+face*.7f+o*(1.5f-.12f*Math.Abs(j-3)),.17f,j%2==0?red:flesh,Surface.Plain,kind:Shape.Cone),1f);Brief(fan,hit+.006f*j,.22f);}Pop(f.Light("Throat opens",throat+face*.9f,3.6f,red,Surface.Corona,.9f),hit+.02f,.5f);}
        HcBurst(c,HcWorld(m,.75f),hit,soft?5f:3.4f,soft?13:7);Pop(f.Light("Gaff pulls",throat+face*.9f,soft?3.3f:2.6f,pale,Surface.Starburst,1),hit-.01f,.2f);HcLamp(f.Hub("Gaff lamp",throat),c,soft?red:wet,6,2.6f,hit-.02f,1.8f);bool kill=s.Improved;Heave(c,m,hit,rise,kill?d:-over,kill?-1.35f:-.3f,0,kill?1.12f:.66f,kill);
        TurfKick(f,foot with{Z=.05f},1.57f,8,1.1f);
        float held=soft?.42f:.86f;
        if(kill){int home=c.Who.Id;for(int j=0;j<5;j++){float at=1.42f+.035f*j;var from=chest+face*.4f+x*(.18f*(j-2));var to=HcCrown(c,home)+SZ*.44f+x*(.14f*j-.1f);var hub=f.Hub("Kill share",default);HcSpan(hub,at,at+.4f,.02f);hub.Animate=(p,l)=>{float u=Math.Clamp(l/.38f,0,1);p.Node.Position=from.Lerp(to,u)+SZ*(1.0f*Crest(u));};HcSpan(On(Lit(f.Ovoid("Kill bead",default,SZ,.14f,.2f,AquaEdge,Surface.Plain),.9f),hub),at,at+.4f,.05f);}}
        return 0;
    }

    // ── Scavenger · the scarecrow ────────────────────────────────────────────
    static float CrowCoat(Vector3 p)
    {
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X*1.25f,p.Y).Length();float hem=-.16f+.09f*MathF.Sin(a*5+1)+.06f*MathF.Sin(a*11);float fold=.02f*MathF.Sin(a*9+p.Z*3)*Math.Clamp((.7f-p.Z)*1.6f,0,1);float wide=.21f+.19f*Math.Clamp((.95f-p.Z)/1.1f,0,1);float d=MathF.Max(r-wide+fold,MathF.Max(p.Z-.98f,hem-p.Z))*.8f;d=Bite(d,MathF.Max(r-wide+.07f,p.Z-.2f),.02f);d=Join(d,Egg(p,new(0,0,.88f),new(.2f,.34f,.16f)),.08f);
        foreach(int s in new[]{-1,1}){float y=p.Y*s,cuff=1.02f+.07f*MathF.Sin(MathF.Atan2(p.Z-.84f,p.X)*5+s);float arm=MathF.Max(new Vector2(p.X,p.Z-.86f+.06f*y).Length()-(.12f+.075f*Math.Clamp(y,0,1))+.012f*MathF.Sin(y*21),MathF.Max(y-cuff,.05f-y))*.85f;d=Join(d,arm,.09f);}
        d=Join(d,Hoop(p,new(0,0,.42f),SZ,.3f,.035f),.02f);d=Join(d,Chain(p,.02f,(new(.29f,.06f,.42f),.045f),(new(.34f,.1f,.24f),.03f),(new(.33f,.06f,.1f),.03f)),.02f);d=Join(d,Rod(p,new(0,0,-1.0f),new(0,0,.9f),.05f,.045f),.02f);return Join(d,Rod(p,new(0,-1.25f,.86f),new(0,1.25f,.86f),.042f,.042f),.02f);
    }
    static float CrowHead(Vector3 p)
    {
        float d=Join(Egg(p,new(0,0,.05f),new(.3f,.27f,.31f)),Egg(p,new(.05f,0,-.12f),new(.24f,.22f,.18f)),.1f)+.01f*MathF.Sin(p.Z*24+p.Y*9);foreach(int s in new[]{-1,1}){d=Join(d,Chain(p,.05f,(new(-.03f,s*.17f,.26f),.09f),(new(-.05f,s*.3f,.46f),.05f),(new(-.05f,s*.34f,.56f),.012f)),.06f);d=Bite(d,Slab(p.Rotated(SX,-s*.5f),new(.27f,s*.115f,.075f),new(.12f,.075f,.04f),.02f),.015f);}
        d=Bite(d,Slab(p,new(.28f,0,-.12f+.9f*p.Y*p.Y),new(.1f,.17f,.02f),.01f),.01f);for(int j=-2;j<=2;j++)d=Join(d,Rod(p,new(.27f-.02f*Math.Abs(j),j*.065f,-.19f+.9f*(j*.065f)*(j*.065f)),new(.27f-.02f*Math.Abs(j),j*.065f+.015f,-.05f+.9f*(j*.065f)*(j*.065f)),.014f,.014f),.008f);
        d=Join(d,Hoop(p,new(0,0,-.29f),SZ,.13f,.035f),.03f);return Join(d,MathF.Max(new Vector2(p.X,p.Y).Length()-(.13f+.35f*Math.Clamp(-.29f-p.Z,0,.2f)),MathF.Max(p.Z+.27f,-.44f-p.Z)),.03f);
    }
    static float CrowHat(Vector3 p){float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float d=MathF.Max(MathF.Abs(p.Z-.05f*MathF.Sin(a*2+.6f)*r*2+.12f*r*r)-.028f,r-.56f-.035f*MathF.Sin(a*7)-.02f*MathF.Sin(a*13))*.75f;d=Join(d,Chain(p,.08f,(new(0,0,.02f),.25f),(new(0,0,.28f),.18f),(new(-.08f,.02f,.5f),.1f),(new(-.28f,.05f,.62f),.05f),(new(-.42f,.05f,.52f),.015f)),.06f);return Join(d,Hoop(p,new(0,0,.12f),SZ,.235f,.035f),.015f);}
    static float StrawTuft(Vector3 p){float d=1e6f;for(int j=0;j<13;j++){float a=j*2.4f,o=.06f+.028f*(j%5);d=Math.Min(d,Rod(p,new(0,.03f*MathF.Cos(a),.03f*MathF.Sin(a)),new(.34f+.09f*(j%4),o*1.7f*MathF.Cos(a),o*1.7f*MathF.Sin(a)),.021f,.009f));}return d;}
    static ArrayMesh Tuft()=>Of("straw tuft",StrawTuft,new(-.04f,-.34f,-.34f),new(.68f,.34f,.34f),.0165f,p=>new(p.X>.42f?.5f:0,p.X<.12f?.7f:0,0));
    float LooseScarecrow(Casting c)
    {
        c.Beats(.66f,1.34f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=RiverpawStudy!;int m=s.Foe,dead=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var bed=HcFoot(c,dead);var fh=(face with{Z=0}).Normalized();var to=(foot-bed)with{Z=0};to=to.Normalized();
        Color green=new("7dff5a"),pale=new("e6ffc0"),dark=new("1d4a22");var cloth=Stolen(PackCoat,PackWoodDark,green,.35f,0,.25f);var sack=Stolen(PackSack,PackWoodDark,green,.3f,0,.1f);var straw=Stolen(PackStraw,PackWoodDark,pale,.2f,0,.3f);
        // The kill lies where it fell. What it was wearing gets up without it.
        const float size=1.06f;var post=bed+fh*.35f+to*.25f;
        Vector3 Root(float t){var up=post+SZ*(1.06f*size+.07f*MathF.Sin(t*9)*Ease(t,1f,1.1f));if(t<1.36f)return up-to*(.45f*Ease(t,1.16f,1.36f))+SZ*(.55f*Ease(t,1.12f,1.36f));float u=Math.Clamp((t-1.36f)/(hit-1.36f),0,1);u*=u;var a=up-to*.45f+SZ*.55f;return a.Lerp(chest-to*.5f-SZ*.55f+fh*.35f,u)+SZ*(.7f*Crest(u));}
        Basis Look(float t){float turn=Ease(t,1.0f,1.34f),fly=Ease(t,1.36f,1.56f);var look=(fh.Lerp((to*.75f+fh*.75f).Normalized(),turn)).Normalized();var b=Stand(look,SZ);var tip=SZ.Cross(to).Normalized();return new Basis(tip,-.35f*Ease(t,1.14f,1.34f)*(1-fly)+.95f*fly)*new Basis(look,.12f*MathF.Sin(t*13)*(1-fly))*b;}
        Transform3D Body(float t)=>Put(Root(t),Look(t),size);
        Transform3D Join3(float t,float go,Vector3 lies,Vector3 seat,Basis turn,float grow,int n){float u=Math.Clamp((t-go)/.3f,0,1);u=u*u*(3-2*u);var b=Body(t);var goal=b*seat;var from=(bed+lies)with{Z=lies.Z};var spin=new Vector3(n%2==0?1:-.5f,n%3-1,.7f).Normalized();return Put(from.Lerp(goal,u)+SZ*(.9f*Crest(u))+x*(.6f*(n%2==0?1:-1)*Crest(u)),Look(t)*new Basis(spin,(1-u)*(2.2f+n))*turn,size*grow);}
        Flesh(f,null,"Crow coat",()=>Of("crow coat",CrowCoat,new(-.46f,-1.3f,-1.06f),new(.46f,1.3f,1.08f),.0315f,p=>{bool wood=new Vector2(p.X,p.Y).Length()<.06f||MathF.Abs(p.Y)>1.06f||p.Z<-.3f;bool patch=MathF.Abs(p.Y-.14f)<.1f&&MathF.Abs(p.Z-.62f)<.1f||MathF.Abs(p.Y+.16f)<.09f&&MathF.Abs(p.Z-.16f)<.11f;bool rope=MathF.Abs(p.Z-.42f)<.05f&&p.X*p.X+p.Y*p.Y>.07f;return new(p.X>.1f&&MathF.Abs(p.Y)<.035f&&p.Z is >.45f and <.9f?.5f:0,wood||patch||rope?.9f:0,0);}),cloth,.34f,hit+.24f,t=>{float u=Ease(t,.36f,.78f);var b=Body(t);return new(new Basis(x,-1.35f*(1-u))*b.Basis,(post+SZ*.16f).Lerp(b.Origin,u));},.24f,.22f);
        Flesh(f,null,"Crow head",()=>Of("crow head",CrowHead,new(-.36f,-.42f,-.5f),new(.4f,.42f,.62f),.0215f,p=>{bool eye=p.X>.12f&&MathF.Abs(MathF.Abs(p.Y)-.115f)<.09f&&p.Z is >.0f and <.16f&&CrowHead(p+new Vector3(.07f,0,0))<.0f&&p.X<.255f;bool mouth=p.X>.14f&&MathF.Abs(p.Y)<.19f&&MathF.Abs(p.Z+.12f-.9f*p.Y*p.Y)<.028f;return new(eye?1f:mouth?.9f:0,p.Z<-.24f&&p.Z>-.34f?1:0,0);}),sack,.4f,hit+.2f,t=>Join3(t,.66f,new(.5f,-.35f,.25f),new(0,0,1.36f),Basis.Identity,1.08f,1),.2f,.2f,(q,t)=>q.SetShaderParameter("heart",new Color("1a2a14").Lerp(green,Ease(t,1.02f,1.14f))));
        // The hat goes on last and comes off last.
        Vector3 hatFrom=default;Basis hatWay=Basis.Identity;Flesh(f,null,"Crow hat",()=>Of("crow hat",CrowHat,new(-.66f,-.64f,-.2f),new(.66f,.64f,.72f),.0245f,p=>new(0,MathF.Abs(p.Z-.12f)<.045f&&new Vector2(p.X,p.Y).Length()<.29f?.9f:0,0)),Stolen(PackWoodDark.Lightened(.12f),PackRust,green,.35f,0),.44f,2.56f,t=>{var on=Join3(t,.84f,new(-.7f,.4f,.15f),new(-.02f,0,1.66f),new Basis(SY,-.12f),1.0f,2);if(t<hit){hatFrom=on.Origin;hatWay=on.Basis.Orthonormalized();return on;}float u=Math.Clamp((t-hit)/.42f,0,1);var seat=HcChestAt(c,m,crown-SZ*.16f);var flat=Stand(fh,(SZ+x*.16f).Normalized());return Put(hatFrom.Lerp(seat,u)+SZ*(1.25f*Crest(u)),new Basis(SZ,(1-u)*8)*new Basis(hatWay.GetRotationQuaternion().Slerp(flat.GetRotationQuaternion(),u)),size*1.0f);},.2f,.3f);
        foreach(var (seat,way,g,n) in new[]{(new Vector3(0,1.0f,.82f),SY,1.0f,0),(new Vector3(0,-1.0f,.82f),-SY,1.0f,1),(new Vector3(.02f,0,1.02f),new Vector3(.5f,.3f,.8f),.7f,2),(new Vector3(.02f,0,1.02f),new Vector3(.4f,-.5f,.6f),.7f,3),(new Vector3(0,.12f,-.05f),new Vector3(.2f,.3f,-1),.9f,4),(new Vector3(0,-.14f,-.05f),new Vector3(.1f,-.35f,-1),.85f,5)}){int nn=n;Flesh(f,null,"Crow straw",Tuft,straw,.6f+.05f*n,hit+.2f,t=>Body(t)*Put(seat,Stand(way.Normalized(),MathF.Abs(way.Normalized().Z)>.8f?SX:SZ)*new Basis(SY,.16f*MathF.Sin(t*17+nn)),g*Ease(t,.6f+.05f*nn,.78f+.05f*nn)),.1f,.2f);}
        // Wind does the lifting.
        for(int j=0;j<6;j++){int jj=j;float at=.12f+.12f*j;InkStroke(f,"Scavenge wind",t=>{float u=Math.Clamp((t-at)/.7f,0,1);float a=u*8+jj*1.05f,r=1.15f-.55f*u;return post+x*(MathF.Cos(a)*r)+fh*(MathF.Sin(a)*r*.7f)+SZ*(.12f+2.5f*u);},t=>(Math.Clamp(t-.26f,at,at+.69f),Math.Clamp(t,at+.004f,at+.7f)),face,SZ,.055f+.02f*(j%2),.35f,at,at+.96f,(pale,green,dark));}
        for(int j=0;j<14;j++){float at=.2f+.05f*j;int jj=j;var hub=f.Hub("Blown straw",default);HcSpan(hub,at,at+.6f,.02f);hub.Animate=(p,l)=>{float u=l/.6f,a=u*7+jj*2.4f,r=1.3f-.9f*u;p.Node.Position=post+x*(MathF.Cos(a)*r)+fh*(MathF.Sin(a)*r)+SZ*(.1f+1.9f*u);p.Node.Basis=Turned(p,new Basis(new Vector3(.3f,1,.4f).Normalized(),l*11+jj));};HcSpan(On(f.Limb("Straw",-SX*.17f,SX*.17f,.035f,jj%3==0?PackStraw.Lightened(.25f):PackStraw,Surface.Plain),hub),at,at+.6f,.1f);}
        HcGrow(f.Floor("Kill light",bed+SZ*.05f,2.6f,green,Surface.Corona,.8f),.08f,.3f,1.4f,.35f);HcLamp(f.Hub("Crow lamp",post+SZ*2f+fh*.5f),c,green,4.5f,1.5f,.9f,1.5f);
        Pop(f.Light("Eyes open",post+SZ*(2.55f*size)+face*.5f,2f,pale,Surface.Starburst,.9f),1.06f,.18f);
        foreach(int k in new[]{-1,0,1}){int kk=k;InkStroke(f,"Crow flight",t=>Body(t)*new Vector3(-.1f,1.15f*kk,kk==0?1.5f:.86f),t=>(Math.Clamp(t-.12f,1.37f,hit-.004f),Math.Clamp(t,1.374f,hit)),face,SZ,kk==0?.12f:.09f,.24f,1.37f,hit+.24f,(pale,green,dark));}
        HcBurst(c,HcWorld(m),hit,4.4f,9);Pop(f.Light("Crow lands",chest+face*.8f,4.4f,pale,Surface.Starburst,1),hit-.01f,.22f);Pop(f.Light("Crow glow",chest+face*.6f,3.2f,green,Surface.Corona,.85f),hit+.03f,.55f);Stagger(c,m,hit,to,.34f,-.24f,.85f);HcLamp(f.Hub("Crow strike",chest),c,green,6,2.6f,hit-.02f,2.2f);
        for(int j=0;j<30;j++){var o=x.Rotated(face,j*2.4f);var stalk=f.Limb("Burst straw",chest+o*.2f,chest+o*(.52f+.05f*(j%4)),.04f+.012f*(j%2),j%4==0?PackStraw.Lightened(.3f):PackStraw,Surface.Plain);var a=chest+o*.35f+face*.3f;float far=.45f+.31f*((j*7)%5)*.5f;stalk.Path.AddRange([a,a+o*far+to*(.35f+.18f*(j%3))+SZ*(.15f+.22f*(j%4)),(foot+o*(far+.25f)+to*(.4f+.25f*(j%3)))with{Z=.06f}]);Brief(stalk,hit+.004f*(j%9),.6f+.05f*(j%4));stalk.SwingDegrees=240;}
        return 0;
    }

    // ── Jawbreaker · the trodden rake ────────────────────────────────────────
    static float GardenRake(Vector3 p)
    {
        float d=Rod(p,new(.0f,0,0),new(2.6f,0,0),.066f,.055f)+.008f*MathF.Sin(p.X*11)*MathF.Sin(p.X*27);d=Join(d,Egg(p,new(2.6f,0,0),new(.09f,.08f,.08f)),.03f);d=Join(d,Slab(p,new(0,0,0),new(.075f,.72f,.07f),.03f),.03f);foreach(int s in new[]{-1,1})d=Join(d,Rod(p,new(.5f,0,0),new(.02f,s*.44f,0),.034f,.034f),.03f);d=Join(d,Hoop(p,new(.5f,0,0),SX,.075f,.036f),.015f);
        for(int j=0;j<8;j++){float y=(j-3.5f)*.19f;d=Join(d,Chain(p,.02f,(new(0,y,.03f),.045f),(new(-.02f,y,.24f),.036f),(new(.06f,y,.42f),.006f)),.02f);}return d;
    }
    static float PackPaw(Vector3 p)
    {
        float d=Join(Egg(p,new(-.05f,0,.13f),new(.32f,.24f,.15f)),Egg(p,new(.2f,0,.11f),new(.2f,.27f,.11f)),.08f);for(int j=0;j<4;j++){float y=(j-1.5f)*.145f,l=.42f-.05f*MathF.Abs(j-1.5f);d=Join(d,Chain(p,.03f,(new(.22f,y*.85f,.13f),.085f),(new(l,y*1.15f,.09f),.08f)),.035f);d=Join(d,Chain(p,.02f,(new(l+.04f,y*1.18f,.1f),.045f),(new(l+.17f,y*1.25f,.02f),.006f)),.02f);}
        d=Join(d,Chain(p,.08f,(new(-.14f,0,.2f),.18f),(new(-.3f,0,.62f),.15f),(new(-.12f,0,1.12f),.21f),(new(-.02f,0,1.4f),.25f)),.1f);float a=MathF.Atan2(p.Y,p.X+.2f);return d+.02f*MathF.Sin(a*8+p.Z*15)*Math.Clamp((p.Z-.3f)*2,0,1);
    }
    float TroddenRake(Casting c)
    {
        c.Beats(.5f,.92f,1.46f,2.3f);
        const float one=.86f,lain=1.02f,tread=1.1f,hit=1.2f;
        var f=WakeRoom(c,2.48f);var s=RiverpawStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?1:-1);var fh=(face with{Z=0}).Normalized();float turn=over.Dot(x)>0?1:-1;
        Color gold=new("ffcf4a"),white=new("fff3cc");var rake=new RotSkin(new("b07a24"),new("7c848f"),gold,new("d08a1c"),.55f,4.5f,.35f,.3f,.3f,.05f);var paw=new RotSkin(new("c08428"),new("8f5d1f"),gold,new("c98420"),.6f,4f,.35f,0,.4f,.05f);var jaw=crown-SZ*.5f;
        // Over the top on to the head. Then it falls with its teeth up, and somebody steps on it.
        const float len=2.42f;var near=fh*.5f;var grip=foot-over*2.2f+near;grip.Z=crown.Z+.12f;var bed=(foot-over*1.18f+near)with{Z=.1f};float strikeAng=MathF.Atan2(jaw.Z-.1f,1.18f);
        float Turn(float t){if(t<one){float raise=Mathf.Lerp(3.1f,3.62f,Ease(t,.12f,.56f));float u=Math.Clamp((t-.66f)/(one-.66f),0,1);return Mathf.Lerp(raise,2.98f,u*u);}if(t<lain)return Mathf.Lerp(2.98f,0,Ease(t,one+.01f,lain));if(t<tread)return .05f*Crest((t-lain)/.07f);float v=Math.Clamp((t-tread)/(hit-tread),0,1);if(t<hit)return strikeAng*v*v;float l=t-hit;return strikeAng-.28f*(1-MathF.Exp(-7*l))+.09f*MathF.Sin(l*48)*MathF.Exp(-6*l)-.7f*Ease(t,1.62f,2.0f);}
        Vector3 Handle(float t){float a=Turn(t);return over*MathF.Cos(a)+SZ*MathF.Sin(a);}Vector3 Teeth(float t){float a=Turn(t);return -over*MathF.Sin(a)+SZ*MathF.Cos(a);}
        Vector3 Head(float t){if(t<one)return grip-Handle(t)*len-SZ*(1.2f*(1-Ease(t,.08f,.46f)));var struck=grip-(over*MathF.Cos(2.98f)+SZ*MathF.Sin(2.98f))*len;if(t<lain){float u=(t-one)/(lain-one);return struck.Lerp(bed,u)+SZ*(.55f*Crest(u));}return bed;}
        Transform3D Rake(float t)=>Put(Head(t),Stand(Handle(t),Teeth(t))*new Basis(SX,.5f*turn*(1-Ease(t,lain-.1f,lain))),len/2.6f);
        Flesh(f,null,"Garden rake",()=>Of("garden rake",GardenRake,new(-.12f,-.8f,-.12f),new(2.74f,.8f,.46f),.0275f,p=>new(p.X>2.4f?.9f:p.Z>.2f?.8f:0,p.X<.1f?1f:MathF.Abs(p.X-.5f)<.05f?1:0,0)),rake,.06f,2.06f,Rake,.24f,.34f,(q,t)=>q.SetShaderParameter("ember",.5f+1.2f*(Near(MathF.Abs(t-one),.12f)+Near(MathF.Abs(t-hit),.2f))));
        Charms(f,t=>Rake(t)*new Vector3(.62f,0,0),face,white,3,.2f,1.96f,.8f);
        InkStroke(f,"Rake wake",t=>Head(t),t=>(Math.Clamp(t-.12f,.67f,one-.004f),Math.Clamp(t,.674f,one)),face,SZ,.2f,.22f,.67f,one+.2f,(white,gold,new Color("9a5a10")));
        // The foot is the pack's own, and it is made of light.
        Transform3D Tread(float t){float u=Math.Clamp((t-.98f)/(tread-.98f),0,1);var at=bed-over*.12f+SZ*(1.7f*(1-u*u)+.04f);return Put(at+SZ*(.25f*Ease(t,1.5f,1.8f)),Stand(-over,SZ),.95f);}
        Flesh(f,null,"Treading paw",()=>Of("pack paw",PackPaw,new(-.52f,-.36f,-.06f),new(.66f,.36f,1.6f),.0285f,p=>new(p.X>.42f&&p.Z<.2f&&p.X-.42f>.02f?.8f:p.Z>1.2f?.5f:0,p.Z>.25f?.55f*Math.Clamp(MathF.Sin(p.Z*13+MathF.Atan2(p.Y,p.X+.2f)*3),0,1):0,0)),paw,.88f,1.84f,Tread,.12f,.3f);
        Pop(f.Light("Tread",bed+SZ*.2f+face*.4f,2.4f,gold,Surface.Starburst,.95f),tread-.01f,.16f);Brief(f.Floor("Tread ring",bed with{Z=.06f},2.4f,gold,Surface.Wave,.9f),tread,.34f,.3f);TurfKick(f,bed with{Z=.05f},tread,7,.9f);
        InkStroke(f,"Handle whip",t=>Head(t)+Handle(t)*(len*.98f),t=>(tread-.004f,Math.Clamp(t,tread,hit)),face,over,.24f,.24f,tread-.004f,hit+.32f,(white,gold,new Color("9a5a10")));InkStroke(f,"Handle whip in",t=>Head(t)+Handle(t)*(len*.7f),t=>(tread-.004f,Math.Clamp(t,tread,hit)),face,over,.1f,.2f,tread-.004f,hit+.24f,(white,gold,new Color("9a5a10")));
        HcBurst(c,HcWorld(m,.95f),one,3f,7);Pop(f.Light("Rake bonks",crown+face*.7f,3f,gold,Surface.Starburst,1),one-.01f,.16f);Heave(c,m,one,0,d,.08f,.22f,.26f);Slivers(f,crown+face*.3f,over,1.1f,6,gold,one,.1f);
        HcBurst(c,HcWorld(m,.85f),hit,4.8f,12);Pop(f.Light("Jaw shuts",jaw+face*.8f,5f,white,Surface.Starburst,1),hit-.01f,.22f);Pop(f.Light("Jaw glow",jaw+face*.6f,3.4f,gold,Surface.Corona,.85f),hit+.03f,.5f);Heave(c,m,hit,.62f,over,.34f,0,.8f);HcLamp(f.Hub("Rake lamp",jaw),c,gold,7,2.8f,hit-.02f,1.9f);
        for(int j=0;j<9;j++){var o=(SZ*.9f+x*(.35f*(j-4))).Normalized();var tooth=Lit(f.Ovoid("Loose tooth",jaw,o,.08f,.14f,j%2==0?white:gold,Surface.Ivory),.5f);Arc(tooth,jaw+face*.4f,(foot+x*(.32f*(j-4))+fh*(.5f+.1f*(j%3)))with{Z=.06f},1.5f+.25f*(j%3),10);Brief(tooth,hit+.006f*j,.6f);}
        for(int j=0;j<7;j++){var o=x.Rotated(face,.6f+.33f*j);var ray=Lit(f.Limb("Jaw ray",jaw+face*.7f+o*.6f,jaw+face*.7f+o*(1.5f+.3f*(j%2)),.17f,j%2==0?white:gold,Surface.Plain,kind:Shape.Cone),1f);Brief(ray,hit+.005f*j,.19f);}
        return 0;
    }

    // ── Weak Spot · the paw brand ────────────────────────────────────────────
    static float PawFace(Vector3 p){float u=-p.Y,v=p.Z;float pad=MathF.Abs(new Vector2(u/1.25f,(v+.13f)*(1+.35f*u*u*4)).Length()-.2f)-.045f;float d=pad;for(int j=0;j<4;j++){float a=(j-1.5f)*.6f;var o=new Vector2(MathF.Sin(a)*.44f,MathF.Cos(a)*.4f-.07f);d=Math.Min(d,MathF.Abs(new Vector2((u-o.X)/.8f,v-o.Y).Length()-.095f)-.04f);}return d;}
    static float PawIron(Vector3 p)
    {
        float d=MathF.Max(PawFace(p),MathF.Abs(p.X)-.055f)*.8f;d=Join(d,MathF.Max(MathF.Min(MathF.Abs(p.Y)-.04f,MathF.Abs(p.Z)-.04f),MathF.Max(new Vector2(p.Y,p.Z).Length()-.42f,MathF.Abs(p.X+.07f)-.035f)),.02f);float tw=.02f*MathF.Sin(p.X*22+MathF.Atan2(p.Z,p.Y)*4)*Math.Clamp((-.35f-p.X)*3,0,1)*Math.Clamp((p.X+1.75f)*3,0,1);d=Join(d,Rod(p,new(-.08f,0,0),new(-2.2f,0,0),.06f,.055f)+tw,.03f);foreach(int s in new[]{-1,1})d=Join(d,Rod(p,new(-.5f,0,0),new(-.07f,0,s*.3f),.035f,.035f),.03f);
        d=Join(d,Rod(p,new(-1.75f,0,0),new(-2.25f,0,0),.085f,.085f),.02f);return Join(d,Hoop(p,new(-2.42f,0,0),SY,.16f,.04f),.02f);
    }
    static float PawMark(Vector3 p)=>MathF.Max(PawFace(p),MathF.Abs(p.X)-.045f)*.8f;
    float PawBrand(Casting c)
    {
        c.Beats(.66f,1.34f,1.86f,2.62f);
        const float hit=1.6f,lift=1.82f;
        var f=WakeRoom(c,2.8f);var s=RiverpawStudy!;bool marked=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var home=HcFoot(c,c.Who.Id);var d=WatchWay(c,m);var fh=(face with{Z=0}).Normalized();
        Color violet=new("a24dff"),pale=new("ecd2ff"),night=new("2a1440"),sear=new("ff5ac8");var iron=new RotSkin(PackIron,PackWoodDark,violet,violet.Darkened(.1f),.4f,5f,.4f,.5f,.25f,.05f);var skin=chest+fh*.42f+SZ*.08f;
        // First it is found. A seam runs up from the hip and stops where it is thin.
        var hip=foot+SZ*.75f-x*.32f+fh*.55f;Vector3 Seam(float u)=>hip.Lerp(crown-SZ*.6f+x*.18f+fh*.5f,u)+x*(.1f*MathF.Sin(u*24)*(1-.4f*u))+fh*(.16f*Crest(u));
        InkStroke(f,"Weak seam",t=>Seam(Math.Clamp((t-.24f)/.62f,0,1)),t=>(.24f,Math.Clamp(t,.244f,.86f)),face,x,.14f,.9f,.24f,marked?1.62f:1.62f,(pale,sear,violet));
        for(int j=0;j<7;j++){float u=.08f+.14f*j;var p=Seam(u)+fh*.05f;var w=(x+SZ*.35f).Normalized();HcGrow(Lit(f.Limb("Seam stitch",p-w*.14f,p+w*.14f,.05f,pale,Surface.Plain),.9f),.28f+.62f*u,.07f,1.56f,.08f);}
        var spot=f.Light("Weak spot",skin+face*.25f,1.5f,sear,Surface.Corona,.9f);HcGrow(spot,.88f,.14f,hit,.05f);Pop(f.Light("Found",skin+face*.4f,2.0f,pale,Surface.Starburst,.95f),.87f,.2f);
        for(int j=0;j<2;j++){var ring=Brief(f.Add("Found ring",Shape.Torus,skin+face*.3f,1.5f-.5f*j,1.5f-.5f*j,sear,Surface.Plain,Aim(face)),.9f+.12f*j,.4f,1.6f);ring.Thickness=.05f;Lit(ring,.9f);}
        // The iron heats beside its owner, then goes straight for it.
        var way=(skin-(home+SZ*1.75f+d*1.4f)).Normalized();var press=(way*.62f-fh*.62f-SZ*.12f).Normalized();const float size=1.36f;
        Vector3 Head(float t){var wait=home+d*1.5f+SZ*(1.95f+.05f*MathF.Sin(t*6))+x*.1f-SZ*(.7f*(1-Ease(t,.1f,.4f)));if(t<1.0f)return wait-way*(.35f*Ease(t,.8f,1.0f));var ready=skin-press*1.35f;var from=home+d*1.5f+SZ*(1.95f+.05f*MathF.Sin(6f))+x*.1f-way*.35f;if(t<1.4f){float u=(t-1.0f)/.4f;u=u*u*(3-2*u);return from.Lerp(ready,u)+SZ*(.55f*Crest(u));}if(t<hit){float u=Math.Clamp((t-1.46f)/(hit-1.46f),0,1);return ready-press*(.18f*Ease(t,1.4f,1.46f)*(1-u))+(skin-ready)*(u*u);}if(t<lift)return skin;return skin-press*(1.5f*Ease(t,lift,2.2f))+SZ*(.4f*Ease(t,lift,2.2f));}
        Vector3 Way(float t){var idle=(way+SZ*(.5f*(1-Ease(t,.3f,.9f)))).Normalized();return idle.Lerp(press,Ease(t,1.05f,1.4f)).Normalized();}
        Flesh(f,null,"Paw iron",()=>Of("paw iron",PawIron,new(-2.62f,-.62f,-.42f),new(.09f,.62f,.52f),.0275f,p=>new(p.X>-.09f?1f:p.X>-.6f?.25f*Near(-.09f-p.X,.5f):0,p.X<-1.74f&&p.X>-2.27f?.95f:0,p.X<-.6f?.25f:0)),iron,.1f,2.24f,t=>Put(Head(t),Stand(Way(t),(SZ-Way(t)*Way(t).Z).Normalized())*new Basis(SX,4.7f*(1-Ease(t,.2f,.95f))),size),.24f,.32f,(q,t)=>{float heat=Ease(t,.35f,.98f);q.SetShaderParameter("heart",new Color("1c0e2a").Lerp(violet.Darkened(.22f).Lerp(sear,.2f),heat*(1-.75f*Ease(t,lift,2.1f))));q.SetShaderParameter("ember",.2f+.7f*heat+1.0f*Near(MathF.Abs(t-hit),.2f));});
        Charms(f,t=>Head(t)-Way(t)*1.0f,face,sear,3,.24f,2.16f,.85f);
        var coals=home+d*1.5f+x*.1f;HcGrow(f.Floor("Brand coals",coals with{Z=.06f},1.9f,violet,Surface.Corona,.85f),.12f,.2f,1.2f,.3f);
        for(int j=0;j<8;j++){float at=.22f+.09f*j;int jj=j;var p=coals+x*(.32f*((j*3%5)-2)/2f);InkStroke(f,"Brand flame",t=>{float u=Math.Clamp((t-at)/.4f,0,1);return p+x*(.13f*MathF.Sin(u*7+jj*2)*(1-.4f*u))+SZ*(.06f+1.55f*u);},t=>(Math.Clamp(t-.22f,at,at+.39f),Math.Clamp(t,at+.004f,at+.4f)),face,SZ,.13f,.16f,at,at+.6f,(pale,violet,night));}
        HcLamp(f.Hub("Heat lamp",coals+SZ*1.2f),c,violet,4.5f,1.8f,.2f,1.1f);
        InkStroke(f,"Iron road",t=>Head(t),t=>(Math.Clamp(t-.2f,1.0f,hit-.004f),Math.Clamp(t,1.004f,hit)),face,SZ,.12f,.26f,1.0f,hit+.24f,(pale,violet,night));
        HcBurst(c,HcWorld(m),hit,4.2f,9);Pop(f.Light("Brand bites",skin+face*.7f,4.2f,pale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,skin+face*.2f,d,1.4f,9,sear,hit,.1f);Stagger(c,m,hit,d,.16f,-.14f,.9f);HcLamp(f.Hub("Brand lamp",chest),c,sear,6,2.6f,hit-.02f,2.3f);
        for(int j=0;j<4;j++){int jj=j;float at=hit+.02f+.03f*j;InkStroke(f,"Sear smoke",t=>{float u=Math.Clamp((t-at)/.55f,0,1);return skin+x*(.22f*(jj-1.5f)+.17f*MathF.Sin(u*6+jj*2))+SZ*(.1f+1.5f*u)+fh*.2f;},t=>(Math.Clamp(t-.3f,at,at+.54f),Math.Clamp(t,at+.004f,at+.55f)),face,x,.1f,.3f,at,at+.8f,(pale,new Color("8a6aa8"),night));}
        // The mark stays on the one it was made for. On whole skin it will not take.
        var glow=new RotSkin(violet.Darkened(.45f),night,sear,sear.Lerp(violet,.35f).Darkened(.25f),.8f,5f,.4f,0,.4f,.06f);var show=(fh*.95f-d*.15f+SZ*.12f).Normalized();
        Flesh(f,null,"Paw mark",()=>Of("paw mark",PawMark,new(-.07f,-.62f,-.42f),new(.07f,.62f,.52f),.0185f,p=>new(.9f,0,0)),glow,lift-.06f,marked?2.7f:2.16f,t=>Put(HcChestAt(c,m,skin)+show*.22f,Stand(show,(SZ-show*show.Z).Normalized()),1.12f*(1+.12f*Near(MathF.Abs(t-lift-.06f),.12f))),.06f,marked?.3f:.34f,(q,t)=>q.SetShaderParameter("ember",marked?.9f:.9f*(1-Ease(t,1.8f,2.1f))));
        return 0;
    }
}
