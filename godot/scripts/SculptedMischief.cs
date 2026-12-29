using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Forest Grell's casts. Everything here was lying about in a hedge or was taken from a kitchen: a ladle, a mushroom, a moth, string, a boot, a jug, a signpost, a honey stick and a box that is not a present.
// Old wood, leather, stoneware and copper, all matte. A pale violet light sits in the holes and cracks when a trick is about to go off.
public partial class Valley
{
    public MarshalCase? MischiefStudy;
    static readonly Color PfBark=new("4b3726"),PfMoss=new("6c7440"),PfCopper=new("80452a"),PfPlum=new("5a2f5e"),PfHoney=new("c07a1c"),PfCream=new("cbbb94"),PfIron=new("3b393e"),PfHide=new("5b3a24"),PfFae=new("d9a6ff"),PfSprout=new("a6e05c"),PfNight=new("2a1630"),PfPale=new("f3e6ff");
    static readonly (Color,Color,Color) PfTrick=(PfPale,PfFae,PfNight);
    static RotSkin Pilfered(Color body,Color second,float ember=.2f,float grain=1.4f,float gloss=.05f,float metal=0)=>new(body,second,PfFae,PfFae.Darkened(.25f),ember,grain,gloss,metal,.12f,.005f);

    // ── Hex · the brew ladle ─────────────────────────────────────────────────
    static float PfLadle(Vector3 p)
    {
        float d=MathF.Max(MathF.Abs(p.Length()-.42f)-.045f,p.Z-.08f);d=Join(d,Hoop(p,new(0,0,.08f),SZ,.42f,.055f),.02f);
        d=Join(d,Chain(p,.03f,(new(-.42f,0,.06f),.075f),(new(-.6f,0,.42f),.06f),(new(-1.02f,0,.86f),.055f),(new(-1.85f,0,1.3f),.05f),(new(-2.06f,0,1.32f),.055f),(new(-2.16f,0,1.14f),.045f),(new(-2.04f,0,1.0f),.025f)),.03f);
        foreach(var q in new[]{new Vector3(-1.02f,0,.86f),new(-1.2f,0,.96f),new(-1.38f,0,1.05f)})d=Join(d,Egg(p,q,new(.09f,.09f,.09f)),.02f);return Join(d,Slab(p,new(.44f,0,.09f),new(.09f,.11f,.03f),.02f),.03f);
    }
    float BrewLadle(Casting c)
    {
        c.Beats(.36f,.5f,1.02f,1.62f);
        const float hit=.72f;
        var f=WakeRoom(c,1.7f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var copper=Pilfered(PfCopper,new("a8743c"),.2f,1.8f,.14f,.3f);var brew=Pilfered(new("5c2a66"),new("a8c050"),.14f,1.2f,.12f);var spill=Pilfered(new("5c2a66"),new("93509f"),.1f,1.2f,.1f);const float size=1.2f;var stand=Stand((far+fh*.35f).Normalized(),SZ);
        // Someone reaches out of the hedge with a ladle, raps him on the head with it and then lets him have what is in it.
        Vector3 At(float t){if(t<.5f)return crown-far*1.0f+SZ*(1.5f+2.6f*(1-Ease(t,.03f,.28f))+.35f*Ease(t,.34f,.5f));if(t<hit){float u=(t-.5f)/(hit-.5f);return (crown-far*1.0f+SZ*1.85f).Lerp(crown+SZ*.38f-far*.05f,u*u);}return crown-far*.05f+SZ*(.38f+.75f*Ease(t,hit+.01f,.86f)+3.8f*Ease(t,1.24f,1.62f))-far*(1.4f*Ease(t,1.24f,1.62f));}
        float Nod(float t)=>-.5f*Ease(t,.34f,.5f)+.75f*Ease(t,.5f,hit)-.25f*Ease(t,hit,.86f);float Tip(float t)=>2.1f*Ease(t,.86f,1.0f)-1.6f*Ease(t,1.24f,1.4f);Basis Set(float t)=>stand*new Basis(SX,(stand.Y.Dot(face)>0?-1:1)*Tip(t))*new Basis(SY,Nod(t));
        Flesh(f,null,"Brew ladle",()=>Of("mischief ladle",PfLadle,new(-2.28f,-.56f,-.54f),new(.62f,.56f,1.46f),.0325f,p=>new(0,p.Z>.02f&&p.X>-.5f||p.X<-.96f&&p.X>-1.46f?.8f:0,p.Length()<.4f?.7f:0)),copper,.03f,1.62f,t=>Put(At(t),Set(t),size),.03f,.08f);
        Flesh(f,null,"Brew",()=>Of("mischief brew",p=>{float d=Egg(p,default,new(.39f,.39f,.07f));foreach(var(a,r,z)in new[]{(.4f,.17f,.09f),(2.2f,.22f,.07f),(3.9f,.13f,.1f),(5.2f,.25f,.06f)})d=Join(d,Egg(p,new(r*MathF.Cos(a),r*MathF.Sin(a),.05f),Vector3.One*z),.02f);return d;},new(-.46f,-.46f,-.12f),new(.46f,.46f,.22f),.0225f,p=>new(p.Z>.1f?.5f:0,p.Z>.09f?.9f:0,0)),brew,.03f,.98f,t=>Put(At(t)+Set(t)*new Vector3(0,0,.07f)*size,Set(t)*new Basis(SZ,t*5),size),.03f,.04f);
        // The pour, then what stays on him.
        Flesh(f,null,"Pour",()=>Of("mischief pour",p=>{float d=1e9f;foreach(var(y,w,l,q)in new[]{(0f,.16f,1.0f,0f),(.17f,.1f,.78f,1f),(-.16f,.11f,.9f,2f),(.05f,.08f,1.12f,3f)})d=Join(d,Chain(p,.04f,(new(.05f*MathF.Sin(q),y*.6f,0),w),(new(.06f*MathF.Sin(q*2+1),y,-.4f*l),w*.65f),(new(0,y*1.15f,-l),w*.95f)),.05f);return d;},new(-.36f,-.42f,-1.36f),new(.36f,.42f,.26f),.0285f,p=>new(p.Z<-.85f?.3f:0,CogMottle(p.Y*13+3,p.Z*13)>.78f?.7f:0,CogMottle(p.Y*7,p.Z*2.5f+4)>.6f?.45f:0)),spill,.9f,1.34f,t=>new(Stand(face with{Z=0},SZ)*Basis.FromScale(new Vector3(1.1f,1.1f,.15f+1.0f*Ease(t,.9f,1.04f))),At(MathF.Min(t,1.2f))-SZ*(.15f+1.1f*Ease(t,1.1f,1.32f))),.02f,.1f);
        for(int j=0;j<7;j++){float a=j*.9f;var o=(x*MathF.Cos(a)+fh*MathF.Sin(a));float go=1.0f+.03f*j;Flesh(f,null,"Drip",()=>Of("mischief drip",p=>Chain(p,.03f,(new(0,0,0),.15f),(new(0,0,.16f),.09f),(new(0,0,.38f),.01f)),new(-.2f,-.2f,-.2f),new(.2f,.2f,.44f),.0225f,p=>new(0,p.Z<-.03f?.8f:0,0)),spill,go,1.6f,t=>{float u=t-go;return Put(crown+o*(.24f+.5f*u)+SZ*(-.25f-1.4f*u-1.6f*u*u),Stand(o,SZ),.75f);},.03f,.1f);}
        Fume(f,null,"Steam off it",LowBank,(new("4a2350"),new("a8c456"),PfFae),.7f,1.0f,1.62f,t=>Put(chest+SZ*(.3f+.8f*(t-1.0f)),new Basis(SZ,t*2),.8f+.4f*(t-1)));
        HcBurst(c,HcWorld(m,.8f),hit,4.8f,10);Pop(f.Light("Ladle raps",crown+face*.6f,3.4f,PfPale,Surface.Starburst,1),hit-.01f,.17f);Slivers(f,crown,SZ*.4f+far,1.4f,9,new("e0a060"),hit,.13f);Heave(c,m,hit,.0f,far,.14f,.24f,.6f);HcLamp(f.Hub("Brew lamp",crown+fh*1.1f),c,PfFae,4,.6f,hit,1.3f);TurfKick(f,foot,hit+.02f,4,.5f);
        return 0;
    }

    // ── Spore Pouch · the earthstar ──────────────────────────────────────────
    static float PfRay(Vector3 p){float u=Math.Clamp(p.X/1.4f,0,1);float z=p.Z-.26f*u*u;float w=.4f*MathF.Pow(MathF.Max(0,1-u),.7f)+.02f;float d=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,-p.X-.06f),MathF.Max(MathF.Abs(z)-(.13f-.08f*u)-.05f*(1-MathF.Abs(p.Y)/MathF.Max(w,.05f)),p.X-1.4f))*.7f;return d+.02f*(CogMottle(p.X*7+3,p.Y*9+5)-.5f);}
    static float PfSac(Vector3 p){float a=MathF.Atan2(p.Y,p.X),o=new Vector2(p.X,p.Y).Length();float d=Egg(p,new(0,0,.46f),new(.58f,.56f,.48f));d+=.035f*(CogMottle(a*2.4f+9,p.Z*5+2)-.5f)+.02f*MathF.Cos(a*9)*Math.Clamp((p.Z-.5f)*2,0,1);d=Join(d,Hoop(p,new(0,0,.88f),SZ,.2f,.05f),.04f);d=Join(d,Rod(p,new(0,0,.84f),new(0,0,1.14f),.2f-.03f*MathF.Cos(a*7),.075f),.04f);return Bite(d,Rod(p,new(0,0,.98f),new(0,0,1.4f),.05f,.07f),.02f)*.85f;}
    float Earthstar(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};
        var peel=Pilfered(new("4e3a26"),new("a08c5e"),.15f,2.0f,.03f);var sac=Pilfered(new("6e6248"),new("9c8f68"),.3f,2.2f,.02f);const float size=1.45f;var seat=mid-fh*.35f;
        // A brown bulb in the grass splits seven ways, stands up on its own peel and is squeezed three times.
        float Open(float t)=>Ease(t,.28f,.6f)+.08f*MathF.Sin((t-.6f)*22)*MathF.Exp(-7*MathF.Max(0,t-.6f))*(t>.6f?1:0);float Squeeze(float t)=>Near(MathF.Abs(t-.8f),.09f)+.75f*Near(MathF.Abs(t-1.02f),.09f)+.6f*Near(MathF.Abs(t-1.26f),.1f);float Lift(float t)=>-1.5f*(1-Ease(t,.03f,.24f))+.75f*Open(t)-2.6f*Ease(t,1.7f,1.94f);
        for(int j=0;j<7;j++){float a=j*MathF.Tau/7+.3f;var o=(x*MathF.Cos(a)+fh*MathF.Sin(a)).Normalized();Flesh(f,null,"Peel",()=>Of("mischief ray",PfRay,new(-.16f,-.52f,-.26f),new(1.5f,.52f,.5f),.0335f,p=>{float u=Math.Clamp(p.X/1.4f,0,1);bool inside=p.Z-.26f*u*u>.02f;return new(0,inside?.85f:0,inside?(CogMottle(p.X*8,p.Y*8+3)>.62f?.45f:0):CogMottle(p.X*9,p.Y*12)>.55f?.5f:0);}),peel,.03f,1.96f,t=>Put(seat+o*(.34f*size)+SZ*(Lift(t)+.12f),Stand(o,SZ)*new Basis(SY,Mathf.Lerp(-1.42f,.62f,Open(t))),size),.03f,.1f);}
        Flesh(f,null,"Spore sac",()=>Of("mischief sac",PfSac,new(-.74f,-.72f,-.14f),new(.74f,.72f,1.26f),.0365f,p=>{float o=new Vector2(p.X,p.Y).Length();return new(p.Z>1.02f&&o<.09f?1:0,p.Z>.86f&&p.Z<.95f?.9f:CogMottle(p.X*6+4,p.Y*6+p.Z*7)>.6f?.55f:0,p.Z>.95f?.6f:p.Z<.2f?.4f:0);}),sac,.03f,1.96f,t=>{float q=Squeeze(t);return new(Stand(fh,SZ)*Basis.FromScale(new Vector3(1+.16f*q,1+.16f*q,1-.34f*q)*size*.95f),seat+SZ*(Lift(t)+.1f));},.03f,.1f,(q,t)=>q.SetShaderParameter("ember",.2f+.9f*Squeeze(t)));
        var pore=seat+SZ*(.75f+1.15f*size);
        foreach(var(at,n,g)in new[]{(.78f,3,1.0f),(1.0f,2,.8f),(1.24f,2,.7f)}){Pop(f.Light("Puff",pore+face*.4f,2.2f*g,PfPale,Surface.Starburst,.9f),at,.14f);for(int k=0;k<n;k++){int kk=k;Fume(f,null,"Spores up",PuffRing,(new("4a3320"),new("b89a5a"),PfFae),.85f*g,at+.02f*k,at+.62f,t=>{float u=(t-at)/.6f;return Put(pore+SZ*(.9f*u+.25f*kk)+x*(.2f*MathF.Sin(t*6+kk)),Stand(SZ,face)*new Basis(SX,t*3+kk),g*(.5f+1.0f*u));});}}
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];float t0=hit+.02f*j;var chest=HcChest(c,m);var foot=HcFoot(c,m)with{Z=0};var way=((foot-seat)with{Z=0}).Normalized();
            for(int k=0;k<5;k++){float go=.8f+.045f*k;Fume(f,null,"Spores over him",LowBank,(new("4a3320"),new("b89a5a"),PfFae),.9f,go,1.86f,t=>{float u=Ease(t,go,go+.26f);return Put(pore.Lerp(chest+SZ*(.45f-.3f*k*.5f)+x*(.35f*MathF.Sin(k*2.3f)),u)+SZ*(.7f*Crest(u)-.5f*Ease(t,1.3f,1.86f)),new Basis(SZ,k+t*1.5f),.55f+.45f*u);});}
            HcBurst(c,HcWorld(m),t0,4.6f,9);Pop(f.Light("Spores land",chest+face*.6f,3.2f,PfPale,Surface.Starburst,1),t0-.01f,.17f);Slivers(f,chest,way+SZ*.3f,1.4f,9,new("c8a85e"),t0,.14f);Stagger(c,m,t0,way,.26f,.42f,.75f);
            }
        HcLamp(f.Hub("Earthstar lamp",mid+SZ*1.4f+fh*1.2f),c,new("ffd9a0"),6,.5f,.78f,1.6f);TurfKick(f,seat,.08f,8,.9f);TurfKick(f,seat,.5f,6,1.2f);
        return 0;
    }

    // ── Mischief Dust · the moth ─────────────────────────────────────────────
    static float PfLeafed(Vector2 p,Vector2 at,Vector2 r,float turn){var q=(p-at).Rotated(turn);float a=MathF.Atan2(q.Y/r.Y,q.X/r.X);return (new Vector2(q.X/r.X,q.Y/r.Y).Length()-1+.035f*MathF.Cos(a*13))*MathF.Min(r.X,r.Y);}
    static readonly Vector2 PfForeAt=new(.4f,.8f),PfHindAt=new(-.42f,.6f);
    static float PfMothWing(Vector3 p){var q=new Vector2(p.X,p.Y);float z=p.Z-.05f*p.Y*p.Y;float fore=MathF.Min(PfLeafed(q,PfForeAt,new(.4f,.88f),.42f),PfLeafed(q,new(.15f,.3f),new(.26f,.4f),.2f));float hind=MathF.Min(PfLeafed(q,PfHindAt,new(.44f,.62f),-.5f),PfLeafed(q,new(-.15f,.25f),new(.25f,.32f),0));float d=MathF.Min(MathF.Max(fore,MathF.Abs(z-.03f)-.026f),MathF.Max(hind,MathF.Abs(z+.02f)-.026f));return d*.8f;}
    static Color PfMothPaint(Vector3 p){var q=new Vector2(p.X,p.Y);float a=(q-new Vector2(.5f,1.0f)).Length(),b=(q-new Vector2(-.5f,.72f)).Length();float e=MathF.Min(a,b*1.15f);if(e<.07f)return new(1,0,0);if(e<.15f)return new(0,0,.95f);if(e<.21f)return new(0,1,0);float rim=MathF.Min(PfLeafed(q,PfForeAt,new(.4f,.88f),.42f),PfLeafed(q,PfHindAt,new(.44f,.62f),-.5f));float r=q.Length()+.08f*CogMottle(p.X*8+3,p.Y*8);return new(0,rim>-.1f?.75f:0,rim>-.17f&&rim<-.1f?.8f:Frac(r*2.6f)<.16f?.55f:0);}
    static float PfMothBody(Vector3 p){float d=Join(Egg(p,new(.05f,0,.02f),new(.32f,.22f,.21f)),Egg(p,new(.4f,0,.02f),new(.15f,.15f,.13f)),.05f);d=Join(d,Chain(p,.03f,(new(-.25f,0,0),.17f),(new(-.6f,0,-.02f),.15f),(new(-1.0f,0,-.05f),.04f)),.06f);d+=.03f*(CogMottle(p.X*16+4,p.Y*16+p.Z*13)-.5f);foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.47f,.1f*k,.05f),Vector3.One*.06f),.01f);d=Join(d,Chain(p,.01f,(new(.5f,.05f*k,.08f),.03f),(new(.74f,.24f*k,.13f),.045f),(new(.86f,.5f*k,.12f),.012f)),.02f);}return d;}
    static ArrayMesh PfWeightMesh()=>Of("mischief weight",p=>{float o=new Vector2(p.X,p.Y).Length();float d=MathF.Max(o-(.2f+.16f*MathF.Floor((-p.Z+.36f)*4)/3),MathF.Abs(p.Z)-.36f)*.8f;return Join(d,Hoop(p,new(0,0,.46f),SY,.14f,.045f),.02f);},new(-.48f,-.48f,-.42f),new(.48f,.48f,.7f),.0265f,p=>new(0,p.Z<.12f&&p.Z>-.12f?.95f:0,p.Z>.4f?.5f:0));
    float DustMoth(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=MischiefStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var wing=Pilfered(new("7a5f48"),new("d6b98c"),.5f,1.4f,.02f);var fur=Pilfered(new("9a8262"),new("d6b98c"),.6f,2.2f,.02f);const float size=1.12f;
        // The moth picks the weight up off the grell, carries it over and shuts its wings on the foe's face while the weight is hung on him.
        var pick=HcCrown(c,self)+SZ*2.0f;var perch=crown-fh*.5f-SZ*.32f;var hang=HcFoot(c,m)with{Z=.44f}+far*.93f+fh*.63f;
        Vector3 At(float t){float bob=.09f*MathF.Sin(t*17);if(t<.42f)return pick+SZ*(2.0f*(1-Ease(t,.03f,.3f))+bob);if(t<.96f){float u=Ease(t,.42f,.96f);return pick.Lerp(perch,u)+SZ*(1.5f*Crest(u)+bob*(1-u));}float w=Ease(t,1.24f,1.66f);return perch+(-far*4.6f+SZ*6.2f)*(w*w)+SZ*(bob*w);}
        Basis Set(float t){float fly=Ease(t,.42f,.5f)*(1-Ease(t,.84f,.96f));return new Basis(face,(far.Dot(x)>0?-1:1)*(.85f*fly)+.12f*MathF.Sin(t*6))*Stand(ScreenUp(face),face);}
        float Fold(float t)=>1.45f*Ease(t,.98f,hit)*(1-Ease(t,1.2f,1.34f));float Beat(float t)=>.2f+.55f*MathF.Sin(t*36)*(1-Ease(t,.94f,1.0f)*(1-Ease(t,1.24f,1.36f)));
        Flesh(f,null,"Moth",()=>Of("mischief moth",PfMothBody,new(-1.14f,-.6f,-.28f),new(.96f,.6f,.32f),.0245f,p=>new(p.X>.42f&&MathF.Abs(MathF.Abs(p.Y)-.1f)<.05f&&p.Z>.06f?1:0,p.X>.22f&&p.X<.36f?.8f:0,p.X<-.2f&&Frac(p.X*6)<.22f?.5f:0)),fur,.03f,1.96f,t=>Put(At(t),Set(t),size),.04f,.1f);
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Moth wing",()=>Of("mischief moth wing "+kk,p=>PfMothWing(new(p.X,p.Y*kk,p.Z)),new(-1.16f,kk>0?-.14f:-1.84f,-.12f),new(1.02f,kk>0?1.84f:.14f,.34f),.0265f,p=>PfMothPaint(new(p.X,p.Y*kk,p.Z))),wing,.03f,1.96f,t=>Put(At(t),Set(t),size)*new Transform3D(new Basis(SX,kk*(Beat(t)+Fold(t))),new(0,.08f*kk,.02f)),.04f,.1f,(q,t)=>q.SetShaderParameter("ember",.2f+.9f*Ease(t,.9f,hit)*(1-Ease(t,1.3f,1.6f))));}
        Flesh(f,null,"Carried weight",PfWeightMesh,Pilfered(PfIron,new("b0402a"),.1f,1.6f,.08f,.3f),.36f,1.26f,t=>{float u=Ease(t,.96f,1.2f);return Put((At(MathF.Min(t,.96f))-SZ*1.0f).Lerp(hang-SZ*.1f,u)+SZ*(.5f*Crest(u)),Stand(face with{Z=0},SZ)*new Basis(SX,.35f*MathF.Sin(t*13)*(1-u)),1.0f);},.04f,.06f);
        var eyes=crown-SZ*.4f;for(int k=0;k<6;k++){float go=.98f+.04f*k;Fume(f,null,"Wing dust",LowBank,(new("6a4a58"),new("d8b27a"),PfFae),.8f,go,go+.75f,t=>{float u=(t-go)/.75f;return Put(eyes+fh*.35f+x*(.5f*MathF.Sin(k*2.2f))+SZ*(.35f-1.0f*u),new Basis(SZ,k+t*3),.5f+.4f*u);});}
        for(int k=0;k<5;k++){float t0=.5f+.1f*k;Slivers(f,At(t0)-SZ*.3f,-SZ,.9f,4,new("e8c890"),t0,.2f);}
        HcBurst(c,HcWorld(m,.8f),hit,4.8f,10);Pop(f.Light("Wings shut",eyes+face*.9f,3.6f,PfPale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,eyes+face*.4f,far+SZ*.2f,1.5f,12,new("e8c890"),hit,.15f);Heave(c,m,hit,.0f,-fh,.16f,.18f,.8f);HcLamp(f.Hub("Moth lamp",eyes+fh*1.1f),c,PfFae,4,.6f,.95f,1.6f);
        return 0;
    }

    // ── Web · the cat's cradle ───────────────────────────────────────────────
    static readonly Vector3[] PfTips=[new(1.1f,-.78f,.18f),new(1.0f,-.27f,.24f),new(1.36f,.24f,.18f),new(.92f,.72f,.22f)];
    static float PfTwigHand(Vector3 p)
    {
        // Fingers along +X, palm to +Z. The arm is a branch that goes on into the ground.
        float d=Join(Slab(p,new(.14f,0,0),new(.22f,.32f,.09f),.08f),Chain(p,.06f,(new(0,0,0),.17f),(new(-.6f,.08f,-.05f),.14f),(new(-1.3f,-.04f,.02f),.19f),(new(-2.3f,.05f,0),.25f)),.12f);
        for(int j=0;j<4;j++){var t=PfTips[j];var a=new Vector3(.3f,-.3f+.2f*j,0);var b=new Vector3(Mathf.Lerp(a.X,t.X,.5f),Mathf.Lerp(a.Y,t.Y,.55f),-.06f);d=Join(d,Chain(p,.03f,(a,.12f),(b,.1f),(t,.07f),(t+new Vector3(.12f,.02f,.05f),.015f)),.04f);d=Join(d,Egg(p,b,Vector3.One*.135f),.03f);}
        d=Join(d,Chain(p,.03f,(new(-.02f,-.28f,.04f),.12f),(new(.1f,-.66f,.16f),.1f),(new(.34f,-.86f,.26f),.03f)),.05f);foreach(var(q,o)in new[]{(new Vector3(-.6f,.2f,.05f),new Vector3(.22f,.3f,.1f)),(new(-1.1f,-.2f,0),new(.25f,-.32f,.05f))})d=Join(d,Chain(p,.02f,(q,.06f),(q+o,.03f),(q+o*1.5f,.012f)),.03f);
        return d+.028f*(CogMottle(p.X*4+7,MathF.Atan2(p.Z,p.Y)*2.2f+5)-.5f);
    }
    static float PfHedgeLeaf(Vector3 p){float u=Math.Clamp(p.X/.5f,0,1);float w=.19f*MathF.Sin(MathF.Pow(u,.75f)*MathF.PI);return MathF.Max(MathF.Abs(p.Z-.12f*u*u-.35f*MathF.Abs(p.Y))-.02f,MathF.Max(MathF.Abs(p.Y)-w-.008f,MathF.Abs(p.X-.25f)-.27f))*.75f;}
    float CatsCradle(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=MischiefStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var feet=c.Marks.Select(m=>HcFoot(c,m)with{Z=0}).ToArray();var mid=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;var line=((feet[^1]-feet[0])with{Z=0}).Normalized();if(feet.Length<2)line=x;if(line.Dot(x)<0)line=-line;float half=feet.Max(q=>MathF.Abs((q-mid).Dot(line)))+.95f;
        var bark=Pilfered(PfBark,PfMoss,.2f,2.2f,.02f);var silk=Pilfered(new("e6dcf6"),PfPale,.55f,1.0f,.04f);const float size=1.4f;
        // Two hands made of hedge play cat's cradle over the enemy's heads. The figure changes twice and then it is put down on them.
        float Down(float t)=>Ease(t,.88f,hit);float Z(float t)=>-3.2f+4.95f*Ease(t,.03f,.3f)+.06f*MathF.Sin(t*8)-1.5f*Down(t)-3.4f*Ease(t,1.6f,1.94f);
        Transform3D Hand(int k,float t){float lean=.12f+.2f*Down(t)+.1f*(Near(MathF.Abs(t-.5f),.09f)+Near(MathF.Abs(t-.74f),.09f));var root=mid+line*(k*(half-.22f*Near(MathF.Abs(t-.5f),.09f)-.22f*Near(MathF.Abs(t-.74f),.09f)))+SZ*Z(t);var up=(SZ-line*(k*lean)).Normalized();var palm=(-line*k*.75f+fh);palm=(palm-up*palm.Dot(up)).Normalized();return Put(root,Stand(up,palm),size);}
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Hedge hand",()=>Of("mischief hand "+kk,p=>PfTwigHand(new(p.X,p.Y*kk,p.Z)),new(-2.4f,-1.08f,-.4f),new(1.62f,1.08f,.52f),.0425f,p=>{var q=new Vector3(p.X,p.Y*kk,p.Z);bool moss=CogMottle(q.X*3+2,q.Y*4+8)>.62f&&q.Z<.05f;bool tip=PfTips.Any(w=>(q-w).Length()<.13f);return new(tip?.5f:0,moss?.85f:0,CogMottle(q.X*9,MathF.Atan2(q.Z,q.Y)*3)>.6f?.55f:0);}),bark,.03f,1.96f,t=>Hand(kk,t),.03f,.1f);
            for(int j=0;j<5;j++){int jj=j;var at=new Vector3(-.35f-.26f*j,(j%2*2-1)*.14f,-.05f+.05f*(j%3));Flesh(f,null,"Hedge leaf",()=>Of("mischief leaf",PfHedgeLeaf,new(-.07f,-.26f,-.08f),new(.58f,.26f,.26f),.0165f,p=>new(0,MathF.Abs(p.Y)<.02f?.9f:0,Frac(p.X*9+MathF.Abs(p.Y)*8)<.2f?.4f:0)),Pilfered(new("4d5a2a"),new("8f9a52"),.1f,1.4f,.04f),.05f,1.94f,t=>Hand(kk,t)*new Transform3D(new Basis(SZ,(jj%2*2-1)*(1.0f+.1f*MathF.Sin(t*7+jj)))*new Basis(SX,.5f*jj),at),.05f,.1f);}}
        // Six strings. Each end sits on a fingertip and slides to another when the figure changes.
        int[][] figure=[[0,1,2,3,0,3],[2,3,0,1,1,2],[3,0,1,2,2,1]];int[] own=[0,1,2,3,2,1];Vector3 Tip(int k,int j,float t)=>Hand(k,t)*PfTips[j];
        for(int n=0;n<6;n++){int nn=n;(Vector3,Vector3) Ends(float t){float a=Ease(t,.46f,.54f),b=Ease(t,.7f,.78f);var r=Tip(1,figure[0][nn],t).Lerp(Tip(1,figure[1][nn],t),a).Lerp(Tip(1,figure[2][nn],t),b);var l=Tip(-1,own[nn],t);float drop=Ease(t,1.36f,1.62f);var low=SZ*(-l.Z*drop*.95f);return (l+low,r+SZ*(-r.Z*drop*.95f));}TreCord(f,"Cradle string",silk,.085f,.22f,1.72f,Ends,.1f+.05f*(n%3));}
        foreach(float at in new[]{.5f,.74f})Pop(f.Light("Figure changes",mid+SZ*3.2f+face*.4f,2.6f,PfPale,Surface.Starburst,.85f),at,.14f);HcLamp(f.Hub("Cradle lamp",mid+SZ*1.8f+fh*1.2f),c,PfFae,6,.7f,.4f,1.6f);foreach(int k in new[]{-1,1})TurfKick(f,mid+line*(k*half),.08f,6,.7f);
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];float t0=hit+.02f*j;var chest=HcChest(c,m);HcBurst(c,HcWorld(m),t0,4.6f,9);Pop(f.Light("Strings land",chest+face*.6f,3.3f,PfPale,Surface.Starburst,1),t0-.01f,.17f);Slivers(f,chest,SZ,1.5f,10,PfFae,t0,.14f);Heave(c,m,t0,.0f,fh,.12f,.26f,.85f);
            }
        return 0;
    }

    // ── Shoe Snare · the boot ────────────────────────────────────────────────
    static float PfBoot(Vector3 p)
    {
        // An old boot, toe to +X, its sole at Z = 0. The toe has come open and the nails show like teeth.
        float d=Join(Chain(p,.12f,(new(-.3f,0,.36f),.29f),(new(.1f,0,.38f),.27f),(new(.5f,0,.33f),.25f),(new(.84f,0,.34f),.24f)),Rod(p,new(-.28f,0,.42f),new(-.4f,0,1.5f),.27f,.33f),.12f);d=Join(d,Hoop(p,new(-.4f,0,1.5f),new Vector3(.12f,0,1).Normalized(),.32f,.075f),.04f);d=Bite(d,Rod(p,new(-.35f,0,1.0f),new(-.42f,0,2.0f),.2f,.3f),.03f);
        d=Join(d,Chain(p,.03f,(new(-.12f,0,1.1f),.1f),(new(.0f,0,1.5f),.12f),(new(.16f,0,1.82f),.09f)),.03f);d=Bite(d,Slab(p,new(1.0f,0,.17f),new(.46f,.5f,.05f),.02f),.02f);d=Join(d,Slab(p,new(.3f,0,.07f),new(.82f,.26f,.05f),.03f),.02f);d=Join(d,Slab(p,new(-.36f,0,-.03f),new(.24f,.25f,.09f),.03f),.02f);
        for(int j=-2;j<=2;j++)d=Join(d,Rod(p,new(1.0f-.05f*j*j,.09f*j,.3f),new(1.02f-.05f*j*j,.09f*j,.16f),.028f,.008f),.01f);foreach(var(xx,z)in new[]{(.26f,.62f),(.06f,.76f),(.0f,.98f),(-.03f,1.2f)})foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(xx,-.15f*k,z-.05f),new(xx-.02f,.15f*k,z+.06f),.034f,.034f),.01f);
        return d+.02f*(CogMottle(p.X*5+3,p.Z*5+p.Y*4+4)-.5f);
    }
    float BootHop(float t){foreach(var(a,b,h)in new[]{(.1f,.42f,.9f),(.42f,.74f,.9f),(.74f,1.04f,.8f),(1.56f,1.84f,.7f)})if(t>a&&t<b)return h*Crest((t-a)/(b-a));return 0;}
    float OldBoot(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=MischiefStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var hide=Pilfered(PfHide,new("a98a58"),.25f,2.0f,.07f);var lace=Pilfered(new("b59a66"),PfFae,.12f,1.2f,.03f);const float size=1.3f;var a0=foot-far*3.1f+fh*3.0f;var a1=foot-far*1.75f+fh*.35f;
        // A boot with nobody in it hops up to him, ties its laces round both his feet and jumps backwards.
        Vector3 At(float t){float u=(Ease(t,.12f,.4f)+Ease(t,.44f,.72f)+Ease(t,.76f,1.02f))/3;return a0.Lerp(a1,u)+SZ*(BootHop(t)-2.6f*(1-Ease(t,.02f,.1f))*(t<.1f?1:0)-3.0f*Ease(t,2.42f,2.72f))-far*(.95f*Ease(t,1.56f,1.84f));}
        float Squash(float t){float q=0;foreach(float z in new[]{.1f,.43f,.75f,1.05f,1.5f,1.86f})q=MathF.Max(q,Near(MathF.Abs(t-z),.09f));return q;}Basis Set(float t){var to=(a1-a0).Normalized().Lerp(far,Ease(t,.76f,1.0f)).Normalized();return Stand(to,SZ)*new Basis(SY,.35f*BootHop(t)*(t<1.2f?-1:1)+.12f*Near(MathF.Abs(t-1.5f),.08f));}
        Flesh(f,null,"Old boot",()=>Of("mischief boot",PfBoot,new(-.86f,-.46f,-.2f),new(1.24f,.46f,2.02f),.0365f,p=>{bool lac=p.X>-.12f&&p.X<.34f&&p.Z>.55f&&p.Z<1.3f&&MathF.Abs(p.Y)<.17f&&Join(Rod(p,new(.26f,0,.62f),new(.06f,0,.76f),.12f,.12f),Rod(p,new(.0f,0,.98f),new(-.03f,0,1.2f),.12f,.12f),.01f)<0;bool patch=p.Y<-.1f&&MathF.Abs(p.X-.45f)<.2f&&MathF.Abs(p.Z-.42f)<.13f;bool sole=p.Z<.125f;bool maw=p.X>.6f&&p.X<.98f&&MathF.Abs(p.Y)<.19f&&p.Z>.12f&&p.Z<.22f;return new(maw||p.Z>1.0f&&(new Vector2(p.X+.39f,p.Y)).Length()<.24f?.6f:0,lac||patch||p.Z>1.42f?.8f:0,sole?.8f:MathF.Abs(p.X-.68f-.3f*MathF.Abs(p.Y))<.02f?.6f:CogMottle(p.X*6,p.Z*6+p.Y*3)>.68f?.35f:0);}),hide,.03f,2.74f,t=>{float q=Squash(t);return new(Set(t)*Basis.FromScale(new Vector3(1+.12f*q,1+.12f*q,1-.24f*q)*size),At(t));},.03f,.1f,(q,t)=>q.SetShaderParameter("ember",.15f+1.1f*Ease(t,1.08f,1.4f)*(1-Ease(t,1.8f,2.2f))));
        foreach(float z in new[]{.42f,.74f,1.04f})TurfKick(f,At(z)with{Z=0},z,5,.8f);TurfKick(f,(At(1.84f))with{Z=0},1.84f,5,.8f);
        // Laces. They leave the tongue, run along the turf and shut round his ankles in a bow.
        for(int k=0;k<2;k++){int kk=k;float side=k*2-1;Vector3 Root(float t)=>At(t)+Set(t)*new Vector3(.1f,.12f*side,1.25f)*size;Vector3 Mid(float t)=>(Root(t)with{Z=0}).Lerp(foot,.55f)+fh*(.55f*side)+SZ*(.14f+.5f*Ease(t,1.5f,hit));Vector3 End(float t)=>foot-far*.28f+fh*(.12f*side)+SZ*.26f;Vector3 Reach(float t,Vector3 q,float from)=>Root(t).Lerp(q,Ease(t,from,from+.14f));
            TreCord(f,"Bootlace",lace,.055f,1.06f,2.44f,t=>(Root(t),Reach(t,Mid(t),1.06f)),.16f);TreCord(f,"Bootlace",lace,.055f,1.16f,2.44f,t=>(Mid(t),Mid(t).Lerp(End(t),Ease(t,1.16f,1.28f))),.08f);
            Flesh(f,null,"Bow",()=>Of("mischief bow",p=>MathF.Min(Chain(p,.02f,(new(0,0,0),.055f),(new(.2f,0,.2f),.045f),(new(.46f,0,.2f),.045f),(new(.5f,0,.02f),.045f),(new(.22f,0,-.02f),.045f),(new(0,0,0),.055f)),Chain(p,.02f,(new(0,0,0),.05f),(new(.2f,0,-.16f),.045f),(new(.3f,0,-.24f),.02f))),new(-.12f,-.1f,-.34f),new(.6f,.1f,.32f),.0195f,p=>new(0,0,p.X>.4f?.4f:0)),lace,1.3f,2.44f,t=>Put(End(t)-far*.05f+fh*.2f,Stand((far*(-side)).Normalized(),SZ),1.15f*Ease(t,1.3f,1.4f)+.01f),.03f,.1f);}
        for(int k=0;k<2;k++){int kk=k;Flesh(f,null,"Lace round his feet",()=>Of("mischief loop",p=>Hoop(p,default,SZ,1,.11f)+.02f*MathF.Sin(MathF.Atan2(p.Y,p.X)*18),new(-1.22f,-1.22f,-.22f),new(1.22f,1.22f,.22f),.0435f,p=>new(0,0,p.Z<-.04f?.4f:0)),lace,1.2f+.05f*k,2.44f,t=>Put(foot+SZ*(.2f+.17f*kk),new Basis(x,.1f*(kk*2-1)),.78f-.36f*Ease(t,1.24f+.05f*kk,1.42f)),.04f,.1f);}
        HcBurst(c,HcWorld(m,.4f),hit,5.4f,12);Pop(f.Light("Feet go",foot+SZ*.6f+face*.6f,4.2f,PfPale,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,foot+SZ*.4f,-far+SZ*.4f,1.7f,12,new("e2c78c"),hit,.15f);Heave(c,m,hit,.3f,-far,.55f,.3f,.9f);TurfKick(f,foot,hit+.02f,9,1.0f);TurfKick(f,foot-far*.6f,hit+.24f,6,.8f);HcLamp(f.Hub("Boot lamp",foot+SZ*1.0f+fh*1.2f),c,PfFae,5,.7f,1.3f,2.1f);
        bool both=s.Improved&&!s.Resisted;
        return 0;
    }

    // ── Corked Charm · the greybeard jug ─────────────────────────────────────
    static float PfJug(Vector3 p)
    {
        // A stoneware jug with a bearded face on its shoulder, looking along +X.
        float o=new Vector2(p.X,p.Y).Length();float d=Egg(p,new(0,0,.64f),new(.6f,.6f,.6f));d=Join(d,MathF.Max(o-.36f,MathF.Abs(p.Z-.05f)-.06f),.06f);d=Join(d,Rod(p,new(0,0,1.05f),new(0,0,1.62f),.27f,.19f),.1f);d=Join(d,Hoop(p,new(0,0,1.62f),SZ,.19f,.065f),.02f);d=Bite(d,Rod(p,new(0,0,1.36f),new(0,0,2.0f),.12f,.17f),.02f);
        d=Join(d,Chain(p,.04f,(new(-.2f,0,1.5f),.08f),(new(-.6f,0,1.46f),.075f),(new(-.72f,0,1.15f),.075f),(new(-.54f,0,.9f),.09f)),.05f);
        d=Join(d,PfWhiskers(p),.03f);d=Join(d,Chain(p,.03f,(new(.5f,0,.96f),.07f),(new(.68f,0,.76f),.115f),(new(.62f,0,.7f),.1f)),.04f);foreach(int k in new[]{-1,1})d=Bite(d,Egg(p,new(.52f,.2f*k,.9f),new(.16f,.105f,.085f)),.015f);
        return Bite(d,Egg(p,new(.62f,0,.5f),new(.14f,.15f,.055f)),.015f);
    }
    static float PfWhiskers(Vector3 p){float d=1e9f;foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(.56f,.07f*k,1.0f),.06f),(new(.48f,.26f*k,1.08f),.07f),(new(.34f,.42f*k,1.0f),.03f)),.02f);d=Join(d,Chain(p,.03f,(new(.63f,.06f*k,.6f),.08f),(new(.56f,.26f*k,.56f),.07f),(new(.44f,.46f*k,.68f),.025f)),.03f);}foreach(var(y,x0,x1,z)in new[]{(-.3f,.46f,.5f,.3f),(-.17f,.54f,.68f,.1f),(-.03f,.57f,.74f,.0f),(.12f,.55f,.7f,.12f),(.27f,.48f,.54f,.26f)})d=Join(d,Chain(p,.05f,(new(x0,y*.8f,.42f),.12f),(new(x1,y*1.05f+.04f,(z+.42f)*.5f),.095f),(new(x1+.03f,y*1.1f-.05f,z),.02f)),.045f);return d;}
    static ArrayMesh PfCorkMesh()=>Of("mischief cork",p=>{float o=new Vector2(p.X,p.Y).Length();float d=MathF.Max(o-(.15f+.05f*(p.Z+.2f)),MathF.Abs(p.Z)-.2f)+.02f*(CogMottle(p.X*14+4,p.Y*14+p.Z*12)-.5f);foreach(var a in new[]{SX,SY})d=Join(d,Rod(p,a*-.2f+SZ*.2f,a*.2f+SZ*.2f,.022f,.022f),.01f);return Join(d,Hoop(p,new(0,0,.06f),SZ,.18f,.022f),.01f);},new(-.3f,-.3f,-.28f),new(.3f,.3f,.3f),.0175f,p=>new(0,p.Z>.17f||MathF.Abs(p.Z-.06f)<.03f&&new Vector2(p.X,p.Y).Length()>.17f?.8f:0,CogMottle(p.X*18,p.Y*18+p.Z*15)>.74f?.5f:0));
    float GreybeardJug(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,shut=.94f,pop=1.45f;
        var f=WakeRoom(c,2.8f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var clay=Pilfered(new("7c5836"),new("a9a294"),.3f,1.6f,.08f);const float size=1.3f;var seat=foot-far*2.0f-fh*.2f;var turn=SZ.Cross(far).Normalized();
        // The jug takes a breath and his ward goes down its neck. It corks itself, thinks about it, and gives him the cork.
        float Lean(float t)=>.55f*Ease(t,.36f,.5f)-.75f*Ease(t,.86f,shut)+.62f*Ease(t,1.24f,1.4f)-.75f*Ease(t,pop,1.52f)+.33f*Ease(t,1.6f,1.9f);float Shake(float t)=>.06f*MathF.Sin(t*74)*Ease(t,1.0f,1.4f)*(1-Ease(t,1.44f,1.47f));
        Vector3 At(float t)=>seat+SZ*(3.8f*MathF.Pow(1-Ease(t,.02f,.22f),2)-2.8f*Ease(t,2.42f,2.72f)+.3f*Crest((t-.88f)/.12f))-far*(.3f*Ease(t,pop,1.54f)*(1-Ease(t,1.7f,1.95f)));Basis Set(float t)=>new Basis(turn,Lean(t)+Shake(t))*Stand((fh+far*.12f).Normalized(),SZ);float Swell(float t)=>1-.07f*Ease(t,.4f,.7f)*(1-Ease(t,.7f,.92f))+.1f*Ease(t,.98f,1.42f)*(1-Ease(t,pop,1.5f));
        Flesh(f,null,"Greybeard jug",()=>Of("mischief jug",PfJug,new(-.9f,-.72f,-.1f),new(.96f,.72f,1.78f),.0345f,p=>{float o=new Vector2(p.X,p.Y).Length();bool eye=p.X>.3f&&MathF.Abs(MathF.Abs(p.Y)-.2f)<.105f&&MathF.Abs(p.Z-.9f)<.085f&&o<.54f;bool maw=p.X>.44f&&MathF.Abs(p.Y)<.15f&&MathF.Abs(p.Z-.5f)<.05f;bool hair=PfWhiskers(p)<.012f;return new(eye||maw||p.Z>1.4f&&o<.13f?1:0,!eye&&!maw&&hair||MathF.Abs(p.Z-1.5f)<.035f?.95f:0,hair&&p.Z<.5f&&CogMottle(p.Y*16+2,p.Z*4)>.55f?.5f:p.Z<.08f?.4f:0);}),clay,.02f,2.74f,t=>Put(At(t),Set(t),size*Swell(t)),.02f,.1f,(q,t)=>q.SetShaderParameter("ember",.2f+.5f*Ease(t,.45f,.6f)+.9f*Ease(t,1.0f,1.42f)*(1-Ease(t,1.5f,1.8f))));TurfKick(f,seat,.22f,8,.9f);
        Vector3 Neck(float t)=>At(t)+Set(t)*new Vector3(0,0,1.66f)*size;Vector3 Up(float t)=>Set(t)*SZ;
        var ward=HcChest(c,m)+fh*.44f;for(int k=0;k<5;k++){float go=.52f+.05f*k;var from=ward+x*(.4f*MathF.Cos(k*1.3f))+SZ*(.4f*MathF.Sin(k*1.3f));InkStroke(f,"Ward goes in",t=>{float u=Ease(t,go,go+.2f);return from.Lerp(Neck(.7f),u)+SZ*(.5f*Crest(u));},t=>(Math.Clamp(t-.1f,go,go+.196f),Math.Clamp(t,go+.004f,go+.2f)),face,SZ,.1f,.18f,go,go+.34f,(PfPale,AquaEdge,new("123c5a")));}Pop(f.Light("Ward taken",ward+face*.5f,2.8f,AquaEdge.Lightened(.4f),Surface.Starburst,.95f),.74f,.16f);
        // The cork: waits over the neck, goes in, comes out at him and drops.
        Vector3 fly0=Neck(pop)+Up(pop)*.15f;Flesh(f,null,"Cork",PfCorkMesh,Pilfered(new("b08a58"),PfIron,.12f,1.6f,.02f),.87f,2.6f,t=>{if(t<shut){float u=Ease(t,.82f,shut);return Put(Neck(t)+Up(t)*(1.1f-.95f*u*u)+x*(.12f*MathF.Sin(t*9)*(1-u)),Set(t),1.35f);}if(t<pop)return Put(Neck(t)+Up(t)*.15f,Set(t),1.35f);var w=(chest-fly0).Normalized();if(t<hit){float u=(t-pop)/(hit-pop);return Put(fly0.Lerp(chest,u),Stand(w.Cross(SY).Normalized(),w)*new Basis(SZ,t*20),1.5f);}float v=t-hit;var land=chest-far*(1.9f*v)+fh*(1.2f*v)+SZ*(2.2f*v-6.5f*v*v);if(land.Z<.2f){land=chest-far*1.25f+fh*.8f;land.Z=.2f;}return Put(land,Stand(w.Cross(SY).Normalized(),w)*new Basis(SX,MathF.Min(v,.62f)*11),1.35f);},.04f,.1f);
        Pop(f.Light("Cork goes",fly0+face*.4f,3.4f,PfPale,Surface.Starburst,1),pop-.01f,.16f);for(int k=0;k<4;k++){float o=.22f*(k-1.5f);InkStroke(f,"What was in the jug",t=>{float u=Math.Clamp((t-pop)/(hit-pop),0,1);return fly0.Lerp(chest+SZ*o,u)+SZ*(o*.8f*Crest(u));},t=>(Math.Clamp(t-.1f,pop,hit-.004f),Math.Clamp(t,pop+.004f,hit)),face,SZ,.13f,.24f,pop,hit+.34f,PfTrick);}
        for(int k=0;k<3;k++){float go=pop+.03f*k;Fume(f,null,"Breath of the jug",LowBank,(PfNight,new("a884c4"),PfFae),.8f,go,go+.6f,t=>{float u=(t-go)/.6f;return Put(fly0+far*(1.0f*u)+SZ*(.5f*u),Stand(far,SZ)*new Basis(SX,t*4),.5f+.8f*u);});}
        HcBurst(c,HcWorld(m),hit,5.4f,12);Pop(f.Light("Cork lands",chest+face*.7f,4.2f,PfPale,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,chest,far+SZ*.3f,1.7f,13,PfFae,hit,.15f);Stagger(c,m,hit,(far+d*.4f).Normalized(),.4f,.48f,.8f);TurfKick(f,foot,hit+.02f,5,.7f);HcLamp(f.Hub("Jug lamp",seat+SZ*1.6f+fh*1.2f),c,PfFae,5,.7f,.45f,2.0f);
        return 0;
    }

    // ── Wrong Turn · the signpost ────────────────────────────────────────────
    static float PfPost(Vector3 p)
    {
        float d=Chain(p,.05f,(new(0,0,-.1f),.15f),(new(.06f,.02f,.8f),.13f),(new(-.05f,-.02f,1.7f),.12f),(new(.0f,0,2.3f),.11f));float a=MathF.Atan2(p.Y,p.X),o=new Vector2(p.X,p.Y).Length();d+=.016f*MathF.Cos(a*9+p.Z*2);
        d=Join(d,MathF.Max(MathF.Abs(o*.8f+p.Z-2.72f+.05f*MathF.Cos(a*8))-.05f,o-.46f)*.7f,.02f);foreach(var(z,b,r)in new[]{(.4f,.5f,.16f),(.55f,1.1f,.12f),(1.05f,3.6f,.14f)})d=Join(d,Egg(p,new(MathF.Cos(b)*.16f,MathF.Sin(b)*.16f,z),new(r,r,.045f)),.02f);return d;
    }
    static float PfBoard(Vector3 p){float w=p.X>1.12f?MathF.Max(.0f,.32f-(p.X-1.12f)*.75f):.2f;float d=MathF.Max(MathF.Max(MathF.Abs(p.Z+.02f*MathF.Sin(p.X*5))-w,MathF.Abs(p.Y)-.08f),MathF.Max(-p.X-.34f+.5f*MathF.Max(0,.2f-MathF.Abs(p.Z)),p.X-1.56f))*.72f;d=Join(d,Hoop(p,default,SZ,.16f,.04f),.02f);return Bite(d,Slab(p,new(.72f,0,.2f),new(.05f,.2f,.05f),.01f),.02f);}
    float Fingerpost(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};
        var wood=Pilfered(new("5a4631"),PfMoss,.2f,2.2f,.03f);var plank=Pilfered(new("4e3a24"),new("cfc19a"),.2f,1.2f,.02f);const float size=1.22f;
        // The post does not know the way either. Its arms go round faster and faster, find the two of them and stop.
        float Z(float t)=>-3.4f*(1-Ease(t,.03f,.28f))+.1f*Crest((t-.26f)/.14f)-3.6f*Ease(t,2.42f,2.72f);Basis Lean(float t)=>new Basis(face,.05f*MathF.Sin(t*5)+.09f*MathF.Sin(t*26)*Ease(t,1.0f,1.5f)*(1-Ease(t,hit,1.9f)));
        Flesh(f,null,"Signpost",()=>Of("mischief post",PfPost,new(-.56f,-.56f,-.32f),new(.56f,.56f,2.88f),.0395f,p=>{float o=new Vector2(p.X,p.Y).Length();bool shelf=o>.18f&&p.Z<1.2f;return new(shelf&&p.Z<.0f?.4f:0,shelf||p.Z>2.3f&&CogMottle(p.X*7+2,p.Y*7)>.4f?.85f:0,p.Z>2.3f?.3f:CogMottle(MathF.Atan2(p.Y,p.X)*5,p.Z*3)>.6f?.6f:0);}),wood,.03f,2.74f,t=>Put(mid+SZ*Z(t),Lean(t)*Stand(fh,SZ),size),.03f,.1f);TurfKick(f,mid,.08f,8,.9f);
        for(int j=0;j<3;j++){int jj=j;float h=(j==0?1.12f:j==1?1.42f:1.86f);Vector3 to=j<2?((HcFoot(c,c.Marks[Math.Min(j,c.Marks.Length-1)])-mid)with{Z=0}).Normalized():fh;if(j==1&&c.Marks.Length<2)to=-to;float turns=j==2?-11:14.2f;float Go(float t){float u=Math.Clamp((t-.62f)/(hit-.62f),0,1);float slow=.22f*MathF.Sin(t*4+jj*2)*(1-Ease(t,.6f,.8f));if(t<hit)return -turns*(1-MathF.Pow(u,2.3f))+slow;float v=t-hit;return MathF.Sign(turns)*(.75f*(1-MathF.Exp(-7*v))*(1+.0f)+.25f*MathF.Sin(v*16)*MathF.Exp(-5*v));}
            Flesh(f,null,"Finger board",()=>Of("mischief board",PfBoard,new(-.46f,-.22f,-.42f),new(1.68f,.22f,.42f),.0255f,p=>{bool arrow=p.X>.22f&&p.X<1.0f&&MathF.Abs(p.Z)<.05f||p.X>.9f&&p.X<1.34f&&MathF.Abs(p.Z)<.19f-(p.X-.9f)*.43f;return new(0,arrow&&MathF.Abs(p.Y)>.025f?.95f:0,Frac(p.Z*7+MathF.Sin(p.X*4)*.3f)<.12f&&!arrow?.4f:0);}),plank,.05f,2.74f,t=>{var w=to.Rotated(SZ,Go(t));return Put(mid+SZ*(Z(t)+h*size),Lean(t)*Stand(w,SZ)*new Basis(SY,.05f*MathF.Sin(t*6+jj)),size*(j==2?.85f:1.08f));},.03f,.1f,(q,t)=>q.SetShaderParameter("ember",.15f+.9f*Ease(t,1.2f,1.56f)*(1-Ease(t,1.8f,2.2f))));
            if(j<2)InkStroke(f,"Board goes round",t=>mid+to.Rotated(SZ,Go(t))*(1.6f*size)+SZ*(h*size),t=>(Math.Clamp(t-.09f,1.06f,hit-.004f),Math.Clamp(t,1.064f,hit)),face,SZ,.15f,.18f,1.06f,hit+.26f,PfTrick);}
        for(int j=0;j<c.Marks.Length;j++){int m=c.Marks[j];float t0=hit+.01f*j;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var o=((foot-mid)with{Z=0}).Normalized();var push=SZ.Cross(o);HcBurst(c,HcWorld(m),t0,5.2f,11);Pop(f.Light("Board lands",chest-o*.3f+face*.6f,3.9f,PfPale,Surface.Starburst,1),t0-.01f,.18f);Slivers(f,chest,push+SZ*.3f,1.7f,11,new("e2c78c"),t0,.15f);Stagger(c,m,t0,(push+o*.5f).Normalized(),.5f,.5f,.85f);TurfKick(f,foot,t0,5,.8f);
            // Prints that start out from his feet and bend away from where he was going.
            var step=foot+push*.25f;for(int k=0;k<5;k++){int kk=k;var w=push.Rotated(SZ,-.46f*k).Normalized();step+=w*.6f;var p=step+w.Cross(SZ)*(.17f*(k%2*2-1))+SZ*.05f;Flesh(f,null,"Bent footprint",()=>Of("mischief print",q=>MathF.Max(MathF.Min(Egg(q,new(.1f,0,0),new(.17f,.1f,.2f)),Egg(q,new(-.17f,0,0),new(.085f,.075f,.2f))),MathF.Abs(q.Z)-.025f),new(-.3f,-.14f,-.05f),new(.32f,.14f,.05f),.0135f,q=>new(.35f,0,0)),Pilfered(new("4a2f56"),PfFae,.3f,1.0f,.03f),1.72f+.06f*k,2.6f,t=>Put(p,Stand(w,SZ),1.25f),.04f,.12f);}
            }
        HcLamp(f.Hub("Post lamp",mid+SZ*1.5f+fh*1.2f),c,PfFae,6,.7f,1.1f,2.1f);
        return 0;
    }

    // ── Sweet Theft · the honey stick ────────────────────────────────────────
    static float PfDipper(Vector3 p){float o=new Vector2(p.Y,p.Z).Length();float d=Egg(p,new(.42f,0,0),new(.52f,.36f,.36f));float g=MathF.Cos((p.X-.42f)*33);d+=.075f*Math.Clamp(g*1.6f+.3f,0,1)*Math.Clamp((.42f-MathF.Abs(p.X-.42f))*6,0,1);d=Join(d,Rod(p,new(.0f,0,0),new(-1.75f,0,0),.085f,.06f),.05f);d=Join(d,Egg(p,new(-1.78f,0,0),new(.13f,.11f,.11f)),.03f);return Join(d,Hoop(p,new(-1.55f,0,0),SX,.07f,.03f),.01f)*.8f;}
    static float PfHoneyCoat(Vector3 p){float a=MathF.Atan2(p.Z,p.Y);float d=Egg(p,new(.44f,0,0),new(.5f,.38f,.38f))+.05f*(CogMottle(p.X*5+2,a*1.5f+6)-.35f);d=MathF.Max(d,-(p.X-.16f-.16f*MathF.Sin(a*3+1)));foreach(var(y,z,l)in new[]{(.2f,.2f,.3f),(-.24f,.1f,.42f),(.05f,-.3f,.36f),(-.08f,.28f,.24f)})d=Join(d,Chain(p,.03f,(new(.7f,y,z),.11f),(new(.78f+l,y*.7f,z*.7f),.06f),(new(.84f+l,y*.66f,z*.66f),.085f)),.05f);return d*.85f;}
    float HoneyStick(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,self)with{Z=0};var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var way=((foot-home)with{Z=0}).Normalized();var far=x*(way.Dot(x)<0?-1:1);var mine=HcCrown(c,self);
        var wood=Pilfered(new("8a6236"),new("5c3d20"),.1f,1.8f,.04f);var honey=new RotSkin(PfHoney,new("e0a93c"),new("ffd98a"),new("ffc45a"),.5f,.9f,.22f,0,.2f,.006f);const float size=1.35f;
        // A honey stick is the right tool for this. It knocks him on the head, winds his healing up like syrup and takes it home.
        var a0=home+way*2.0f+fh*.3f+SZ*2.7f;var over=crown+SZ*1.0f-far*.9f;var back=mine+SZ*2.6f+way*1.5f+fh*.3f;
        Vector3 Head(float t){if(t<1.02f)return a0+SZ*(3.0f*(1-Ease(t,.03f,.32f))+.1f*MathF.Sin(t*6));if(t<1.42f){float u=Ease(t,1.02f,1.42f);return a0.Lerp(over+SZ*.7f,u)+SZ*(.9f*Crest(u));}if(t<hit){float u=(t-1.42f)/(hit-1.42f);return (over+SZ*.7f).Lerp(crown-SZ*.05f-far*.18f,u*u);}if(t<1.8f){float a=(t-hit)/.2f*MathF.Tau;return crown-far*(.18f+.25f*MathF.Sin(a))+SZ*(.75f*Ease(t,hit,1.72f)+.2f*(1-MathF.Cos(a)));}{float u=Ease(t,1.8f,2.12f);return (crown-far*.18f+SZ*.75f).Lerp(back,u)+SZ*(1.3f*Crest(u)+3.4f*Ease(t,2.34f,2.7f));}}
        // Which way the head of the stick points.
        Vector3 Point(float t){var rest=(-SZ+far*.35f+way*.2f).Normalized();var cock=(SZ*.7f-far*.7f).Normalized();var blow=(far*.8f-SZ*.6f).Normalized();var w=rest.Lerp(cock,Ease(t,1.1f,1.4f)).Lerp(blow,MathF.Pow(Ease(t,1.42f,hit),1.5f)).Lerp(rest,Ease(t,1.64f,1.8f));return w.Normalized();}
        Basis Set(float t){var w=Point(t);var q=(face-w*face.Dot(w)).Normalized();return Stand(w,q)*new Basis(SX,t*4+22*Ease(t,hit+.02f,2.0f));}Transform3D Pose(float t){var b=Set(t);return Put(Head(t)-b.X*(.42f*size),b,size);}
        Flesh(f,null,"Honey stick",()=>Of("mischief dipper",PfDipper,new(-1.98f,-.46f,-.46f),new(1.04f,.46f,.46f),.0335f,p=>{float g=MathF.Cos((p.X-.42f)*33);return new(0,p.X>-.08f&&g>.1f||p.X<-1.66f?.8f:0,Frac(MathF.Atan2(p.Z,p.Y)*1.3f+p.X*.3f)<.12f?.4f:0);}),wood,.03f,2.76f,Pose,.04f,.1f);
        Flesh(f,null,"Honey on it",()=>Of("mischief honey",PfHoneyCoat,new(-.12f,-.52f,-.52f),new(1.4f,.52f,.52f),.0325f,p=>new(p.X>1.0f?.5f:0,CogMottle(p.X*5+1,MathF.Atan2(p.Z,p.Y)*2)>.55f?.7f:0,0)),honey,.05f,2.76f,t=>{var q=Pose(t);float g=.92f+.22f*Ease(t,1.64f,1.8f);return q*new Transform3D(Basis.FromScale(new Vector3(.95f+.1f*MathF.Sin(t*7),g,g)),new(.02f,0,0));},.04f,.1f,(q,t)=>q.SetShaderParameter("ember",.35f+.7f*Ease(t,1.62f,1.8f)));
        // His healing comes off him in green thread and goes round the stick.
        for(int k=0;k<4;k++){float go=1.62f+.035f*k;InkStroke(f,"Healing wound up",t=>{float u=(t-go)/.24f,a=u*MathF.Tau*1.6f+k*1.6f;var h=Head(t);return (chest+SZ*.2f).Lerp(h,Ease(u,0,.5f))+(x*MathF.Cos(a)+SZ*(.5f*MathF.Sin(a)))*(.75f-.3f*u);},t=>(Math.Clamp(t-.13f,go,go+.236f),Math.Clamp(t,go+.004f,go+.24f)),face,SZ,.1f,.2f,go,go+.42f,(PfPale,PfSprout,new("24401a")));}
        // A string of honey all the way home. It thins, lets go of him and drops.
        TreCord(f,"Honey string",honey,.13f,1.8f,2.5f,t=>((chest+SZ*.2f).Lerp(Head(t)-SZ*1.1f,.8f*Ease(t,2.16f,2.46f))-SZ*(1.3f*Ease(t,2.16f,2.46f)),Head(t)+Point(t)*.7f),.5f);
        for(int k=0;k<7;k++){float go=1.86f+.045f*k;var p0=Head(go)+Point(go)*.8f;Flesh(f,null,"Honey drop",()=>Of("mischief drip",p=>Chain(p,.03f,(new(0,0,0),.15f),(new(0,0,.16f),.09f),(new(0,0,.38f),.01f)),new(-.2f,-.2f,-.2f),new(.2f,.2f,.44f),.0225f,p=>new(0,p.Z<-.03f?.8f:0,0)),honey,go,go+.5f,t=>{float v=t-go;var q=p0-SZ*(5.5f*v*v);if(q.Z<.1f)q.Z=.1f;return Put(q,Basis.Identity,.95f);},.03f,.08f);}
        HcBurst(c,HcWorld(m,.8f),hit,5.2f,11);Pop(f.Light("Stick lands",crown+face*.7f,4.0f,new("fff0c8"),Surface.Starburst,1),hit-.01f,.18f);Slivers(f,crown,far+SZ*.4f,1.6f,12,new("ffc45a"),hit,.15f);Heave(c,m,hit,.0f,far,.24f,.3f,.8f);TurfKick(f,foot,hit+.02f,5,.7f);HcLamp(f.Hub("Honey lamp",crown+fh*1.2f),c,new("ffc870"),5,.7f,1.5f,2.1f);
        Pop(f.Light("Healing arrives",HcChest(c,self)+face*.6f,3.0f,new("fff0c8"),Surface.Starburst,.95f),2.16f,.2f);
        return 0;
    }

    // ── Bad Bargain · the box ────────────────────────────────────────────────
    static float PfBox(Vector3 p){float d=Slab(p,new(0,0,.42f),new(.5f,.5f,.42f),.04f);d=Bite(d,Slab(p,new(0,0,.62f),new(.42f,.42f,.4f),.03f),.01f);foreach(int k in new[]{-1,1}){d=Join(d,Slab(p,new(.5f*k,0,.42f),new(.025f,.085f,.42f),.015f),.01f);d=Join(d,Slab(p,new(0,.5f*k,.42f),new(.085f,.025f,.42f),.015f),.01f);}return d+.012f*(CogMottle(p.X*6+p.Y*5,p.Z*6+3)-.5f);}
    static float PfLid(Vector3 p){float d=Slab(p,new(0,0,.08f),new(.56f,.56f,.09f),.04f);d=Join(d,Slab(p,new(0,0,.17f),new(.57f,.085f,.025f),.015f),.01f);d=Join(d,Slab(p,new(0,0,.17f),new(.085f,.57f,.025f),.015f),.01f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.02f,(new(0,0,.22f),.07f),(new(.02f,.2f*k,.42f),.06f),(new(.0f,.42f*k,.38f),.06f),(new(-.02f,.36f*k,.2f),.055f),(new(0,0,.2f),.07f)),.03f);d=Join(d,Chain(p,.02f,(new(.05f,0,.22f),.055f),(new(.3f,.14f*k,.24f),.05f),(new(.5f,.24f*k,.14f),.02f)),.02f);}return d;}
    static float PfSpring(Vector3 p){const float pitch=1f/7;float o=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y)/MathF.Tau;float h=p.X-a*pitch;h-=MathF.Round(h/pitch)*pitch;return MathF.Max(MathF.Sqrt((o-.17f)*(o-.17f)+h*h)-.034f,MathF.Abs(p.X-.5f)-.5f)*.8f;}
    static float PfImp(Vector3 p)
    {
        // A carved grin with long ears, its nose along +X.
        float d=Egg(p,default,new(.32f,.32f,.31f));d=Join(d,Egg(p,new(.12f,0,-.2f),new(.22f,.24f,.17f)),.05f);d=Join(d,Chain(p,.02f,(new(.26f,0,.02f),.085f),(new(.46f,0,.0f),.065f),(new(.62f,0,-.1f),.02f)),.03f);float grin=MathF.Max(MathF.Abs(p.Z+.16f-.9f*p.Y*p.Y)-.045f,MathF.Max(MathF.Abs(p.Y)-.24f,.14f-p.X));d=Bite(d,grin,.01f);
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(-.02f,.28f*k,.04f),.1f),(new(-.08f,.55f*k,.16f),.085f),(new(-.18f,.92f*k,.22f),.015f)),.04f);d=Bite(d,Egg(p,new(.3f,.13f*k,.1f),new(.09f,.065f,.055f)),.01f);d=Join(d,Rod(p,new(.3f,.04f*k,.15f),new(.24f,.23f*k,.24f),.04f,.03f),.02f);}
        return Join(d,Chain(p,.04f,(new(-.04f,0,.22f),.25f),(new(-.14f,.05f,.5f),.14f),(new(-.3f,.2f,.66f),.07f),(new(-.42f,.36f,.56f),.09f)),.04f);
    }
    float SprungBox(Casting c)
    {
        var s=MischiefStudy!;if(s.Clean)return 0;
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,open=1.5f,taken=.7f;
        var f=WakeRoom(c,2.8f);int m=s.Foe,friend=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var cloth=Pilfered(PfPlum,new("c9a24e"),.2f,1.6f,.04f);var steel=Pilfered(new("7d7a80"),PfFae,.3f,1.2f,.16f,.4f);var imp=Pilfered(new("7a5230"),new("8e2f2c"),.4f,1.8f,.05f);const float size=1.12f;var seat=foot-far*1.75f+fh*.25f;
        // A foe helps himself to a friend's ward. It comes with a box. He should have read the label.
        var his=HcChest(c,friend)+fh*.44f;var ward=chest+fh*.44f;InkStroke(f,"Ward is stolen",t=>his.Lerp(ward,Ease(t,.44f,taken))+SZ*(1.1f*Crest(Ease(t,.44f,taken))),t=>(Math.Clamp(t-.12f,.44f,taken-.004f),Math.Clamp(t,.444f,taken)),face,SZ,.14f,.2f,.44f,.9f,(PfPale,AquaEdge,new("123c5a")));
        float Drop(float t)=>4.4f*(1-Ease(t,.74f,.98f))*(1-Ease(t,.74f,.98f))+.22f*Crest((t-.98f)/.14f);float Rattle(float t)=>Ease(t,1.12f,1.46f)*(1-Ease(t,open,open+.03f));var to=(crown-SZ*.3f)-(seat+SZ*.9f);var front=(to with{Z=0}).Normalized();Basis Box(float t)=>new Basis(fh,.1f*MathF.Sin(t*55)*Rattle(t))*Stand(front,SZ)*new Basis(SZ,.35f);Vector3 At(float t)=>seat+SZ*(Drop(t)+.1f*MathF.Abs(MathF.Sin(t*40))*Rattle(t)-2.4f*Ease(t,2.42f,2.72f));
        Flesh(f,null,"Box",()=>Of("mischief box",PfBox,new(-.64f,-.64f,-.08f),new(.64f,.64f,.94f),.0325f,p=>{bool band=MathF.Min(MathF.Abs(p.X),MathF.Abs(p.Y))<.09f&&MathF.Max(MathF.Abs(p.X),MathF.Abs(p.Y))>.5f;bool inside=MathF.Max(MathF.Abs(p.X),MathF.Abs(p.Y))<.44f&&p.Z>.18f;return new(inside?.8f:0,band?.95f:0,p.Z<.08f?.5f:MathF.Sin((p.X+p.Y+p.Z)*17)>.88f?.4f:0);}),cloth,.74f,2.74f,t=>Put(At(t),Box(t),size),.03f,.1f);TurfKick(f,seat,.98f,8,.8f);
        Flesh(f,null,"Lid",()=>Of("mischief lid",PfLid,new(-.68f,-.68f,-.08f),new(.68f,.68f,.6f),.0325f,p=>new(0,p.Z>.185f||MathF.Min(MathF.Abs(p.X),MathF.Abs(p.Y))<.09f?.95f:0,p.Z<.02f?.5f:0)),cloth,.74f,2.4f,t=>{float v=MathF.Max(0,t-open);var p=At(t)+Box(t)*new Vector3(0,0,.84f)*size-front*(2.0f*v)+fh*(.9f*v)+SZ*(4.6f*v-7.0f*v*v);if(p.Z<.12f)p.Z=.12f;return Put(p,Box(t)*new Basis(SY,-MathF.Min(v,.72f)*8.7f),size);},.03f,.1f);
        // The spring is as long as it needs to be.
        var root=seat+SZ*.45f;var mouth=crown-SZ*.42f-far*.3f;float Reach(float t){if(t<open)return .12f;if(t<hit)return Mathf.Lerp(.12f,1,MathF.Pow((t-open)/(hit-open),.8f));float v=t-hit;return .62f+.38f*MathF.Exp(-5*v)*MathF.Cos(v*24);}Vector3 Tip(float t){float v=MathF.Max(0,t-hit);var up=root+SZ*1.5f-far*.1f;var aim=mouth.Lerp(up,Ease(v,.05f,.4f))+x*(.16f*MathF.Sin(v*15)*MathF.Exp(-2*v)*(v>0?1:0));return root.Lerp(aim,t<hit?Reach(t):1)-SZ*(2.4f*Ease(t,2.42f,2.72f))+SZ*(.2f*(Reach(t)-.62f)*(t>hit?1:0));}
        Flesh(f,null,"Spring",()=>Of("mischief spring",PfSpring,new(-.05f,-.27f,-.27f),new(1.05f,.27f,.27f),.0145f,p=>new(0,0,MathF.Sin(p.X*44)>.6f?.4f:0)),steel,open-.01f,2.72f,t=>{var a=root-SZ*(2.4f*Ease(t,2.42f,2.72f));var b=Tip(t);var w=b-a;float l=MathF.Max(.1f,w.Length());w/=l;var q=(face-w*face.Dot(w)).Normalized();return new(Stand(w,q)*Basis.FromScale(new Vector3(l,1.25f,1.25f)),a);},.01f,.1f);
        Flesh(f,null,"Grinning head",()=>Of("mischief imp",PfImp,new(-.62f,-1.04f,-.46f),new(.74f,1.04f,.86f),.0315f,p=>{bool eye=p.X>.18f&&MathF.Abs(MathF.Abs(p.Y)-.13f)<.07f&&MathF.Abs(p.Z-.1f)<.055f;bool grin=p.X>.12f&&MathF.Abs(p.Y)<.23f&&MathF.Abs(p.Z+.16f-.9f*p.Y*p.Y)<.045f;bool cap=p.Z>.24f-.3f*p.X&&MathF.Abs(p.Y)<.42f&&p.X<.22f;return new(eye||grin?1:0,cap?.95f:0,MathF.Abs(p.Y)>.6f?.4f:cap&&p.Z<.3f?.4f:0);}),imp,open-.01f,2.72f,t=>{var w=(t<hit?(mouth-root):(mouth-root).Lerp(front*1.6f+fh*1.2f,Ease(t,hit+.05f,hit+.4f))).Normalized();var q=(SZ-w*w.Z).Normalized();return Put(Tip(t),Stand(w,q)*new Basis(SX,.3f*MathF.Sin((t-hit)*15)*(t>hit?1:0)),1.2f);},.01f,.1f);
        Pop(f.Light("Lid goes",seat+SZ*1.0f+face*.4f,3.0f,PfPale,Surface.Starburst,.95f),open-.01f,.16f);Pop(f.Light("Head lands",mouth+face*.6f,3.6f,PfPale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,mouth,far+SZ*.4f,1.6f,12,PfFae,hit,.15f);Slivers(f,seat+SZ*.9f,SZ,1.5f,10,new("c9a24e"),open,.2f);Stagger(c,m,hit,(far+d*.3f).Normalized(),.34f,.42f,.75f);HcLamp(f.Hub("Box lamp",seat+SZ*1.3f+fh*1.2f),c,PfFae,5,.7f,1.14f,2.1f);
        // His voice is gone, and the ward goes back where it came from.
        InkStroke(f,"Ward goes home",t=>ward.Lerp(his,Ease(t,1.68f,1.96f))+SZ*(1.1f*Crest(Ease(t,1.68f,1.96f))),t=>(Math.Clamp(t-.12f,1.68f,1.956f),Math.Clamp(t,1.684f,1.96f)),face,SZ,.14f,.2f,1.68f,2.16f,(PfPale,AquaEdge,new("123c5a")));Pop(f.Light("Ward is back",his+face*.5f,2.8f,AquaEdge.Lightened(.4f),Surface.Starburst,.95f),1.96f,.18f);
        return 0;
    }
}
