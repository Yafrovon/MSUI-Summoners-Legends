using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Brine Hydra's casts. Sea water, stomach acid and salt, each with a will of its own.
public partial class Valley
{
    public MarshalCase? HydraStudy;
    static readonly Color SeaDeep=new("0c3f66"),SeaMid=new("104a72"),SeaCream=new("86bace"),SeaLight=new("7fe6f0"),AcidDeep=new("3e4e06"),AcidPale=new("c2b830"),AcidLight=new("c6e02a"),SaltBody=new("7e796e"),SaltEdge=new("b4ac9a"),FathomInk=new("0b1020"),FathomLight=new("9a6cff");
    static RotSkin Briny(Color body,Color second,Color glow,float ember=.3f,float grain=.8f,float gloss=.24f)=>new(body,second,glow,glow.Darkened(.25f),ember,grain,gloss,0,1.1f,.004f);
    static readonly (Color,Color,Color) SprayTone=(new("5fa4c0"),new("e2f6fa"),new("ffffff"));
    static float Cube(Vector3 p,Vector3 at,float half,float turn,float lean){var q=(p-at).Rotated(SZ,-turn).Rotated(SX,-lean);float d=Slab(q,default,Vector3.One*half,.012f);return Bite(d,Slab(q,SZ*half,new(half*.6f,half*.6f,half*.22f),.01f),.008f);}
    static float SprayCrown(Vector3 p,int n,float flare)
    {
        // Water thrown up in a ring: a torn skirt and fingers that end in beads.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float cell=MathF.Tau/n;float id=MathF.Floor(a/cell+.5f);float b=a-id*cell;id=((id%n)+n)%n;float tall=.62f+.36f*Frac(MathF.Sin(id*12.9f+n)*437.5f);
        float wall=.3f+flare*.55f*MathF.Pow(Math.Clamp(p.Z,0,1),1.4f);float skirt=MathF.Max(MathF.Abs(r-wall)-.045f+.02f*p.Z,MathF.Max(-p.Z,p.Z-.3f-.1f*MathF.Cos(b*n)))*.65f;var q=new Vector3(r,b*r,p.Z);
        float d=Join(skirt,Chain(q,.03f,(new(.3f+flare*.1f,0,.26f),.075f),(new(.3f+flare*.34f*tall,0,tall*.72f),.045f),(new(.3f+flare*.55f*tall,0,tall*.95f),.022f)),.07f);return Join(d,Egg(q,new(.3f+flare*.6f*tall,0,tall*1.02f),new(.055f,.055f,.075f)),.03f);
    }
    // Water that is thrown up at once and falls back down.
    static void Splash(Sculpt f,string name,Vector3 at,int n,float flare,RotSkin skin,float wide,float tall,float when,float life)
    {
        Flesh(f,null,name,()=>Of($"hydra crown {n} {flare}",p=>SprayCrown(p,n,flare),new(-1.02f,-1.02f,-.03f),new(1.02f,1.02f,1.14f),.036f,p=>new(p.Z>.55f?.35f:0,MathF.Min(1,Ease(p.Z,.3f,.8f)+(p.Z<.06f?.7f:0)),p.Z<.3f?.3f:0)),skin,when,when+life,t=>{float u=(t-when)/life;float up=MathF.Sin(MathF.PI*MathF.Pow(Math.Clamp(u,0,1),.6f));return new(new Basis(SZ,when*7)*Basis.FromScale(new Vector3(wide*(.55f+.6f*u),wide*(.55f+.6f*u),MathF.Max(.02f,tall*up))),at);},.01f,life*.3f);
    }

    // ── Spark · the water lance ──────────────────────────────────────────────
    static float LanceOfWater(Vector3 p)
    {
        // The point is at +X. Three strands are wound into it and a bulb of foam drags behind.
        float a=MathF.Atan2(p.Z,p.Y),r=new Vector2(p.Y,p.Z).Length();float u=Math.Clamp((p.X+1.1f)/2.6f,0,1);float R=.23f*MathF.Pow(1-u,.62f)+.004f;float d=MathF.Max((r-R*(1+.2f*MathF.Cos(3*a+7*p.X)))*.7f,MathF.Max(-p.X-1.1f,p.X-1.5f));
        for(int j=0;j<7;j++){float b=j*2.4f;d=Join(d,Egg(p,new(-1.12f-.05f*(j%3),.15f*MathF.Cos(b),.15f*MathF.Sin(b)),Vector3.One*(.13f+.03f*(j%3))),.05f);}return Join(d,Chain(p,.05f,(new(-1.2f,0,0),.12f),(new(-1.5f,.05f,.04f),.05f),(new(-1.72f,-.03f,.02f),.006f)),.08f);
    }
    float SpitLance(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float loose=.44f,hit=.72f;
        var f=WakeRoom(c,1.74f);var s=HydraStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var fh=(face with{Z=0}).Normalized();
        var water=Briny(SeaMid,SeaCream,SeaLight,.32f);var from=HcChest(c,c.Who.Id)+d*1.35f+SZ*.75f;var blow=chest-d*.25f+face*.1f;var way=(blow-from).Normalized();
        Vector3 At(float t){float u=MathF.Pow(Math.Clamp((t-loose)/(hit-loose),0,1),1.25f);return from.Lerp(blow-way*.9f,u)+SZ*(.35f*Crest(u))-way*(.3f*Ease(t,.3f,loose)*(1-Ease(t,loose,loose+.06f)));}
        Basis Set(float t){var v=t<loose+.01f?way:(At(t+.01f)-At(t-.01f)).Normalized();return Stand(v,(SZ-v*v.Z).Normalized())*new Basis(SX,t*16);}
        Flesh(f,null,"Water lance",()=>Of("hydra lance",LanceOfWater,new(-1.75f,-.36f,-.36f),new(1.52f,.36f,.36f),.0265f,p=>{float a=MathF.Atan2(p.Z,p.Y);float strand=MathF.Cos(3*a+7*p.X);return new(p.X>1.0f?.7f:0,p.X<-1.0f?.55f:strand>.72f?.75f:0,strand<-.6f?.6f:0);}),water,.06f,hit+.05f,t=>{float g=Ease(t,.06f,.34f);return new(Set(t)*Basis.FromScale(new Vector3(.3f+.7f*g,1.15f-.15f*g,1.15f-.15f*g)*1.02f),At(t));},.14f,.05f,(q,t)=>q.SetShaderParameter("ember",.25f+.35f*Ease(t,.3f,loose)));
        // Four hoops close over it one after another and hold it together.
        for(int j=0;j<4;j++){int jj=j;float on=.12f+.07f*j;Flesh(f,null,"Lance hoop",()=>Of("hydra hoop",p=>{float a=MathF.Atan2(p.Z,p.Y),r=new Vector2(p.Y,p.Z).Length();return(new Vector2(r-.3f-.025f*MathF.Sin(a*5),p.X-.03f*MathF.Sin(a*3)).Length()-.045f)*.8f;},new(-.1f,-.4f,-.4f),new(.1f,.4f,.4f),.0165f,p=>new(.35f,p.Y>.1f?1:0,0)),water,on,hit+.03f,t=>{float g=Ease(t,on,on+.12f);float w=(1.05f-.17f*jj)*(1+1.4f*(1-g));return new(Set(t)*new Basis(SX,-t*26)*Basis.FromScale(new Vector3(1,w,w)),At(t)+Set(t).X*(-.85f+.48f*jj));},.04f,.04f);}
        foreach(int k in new[]{0,1})InkStroke(f,"Lance's wake",t=>At(t)-Set(t).X*1.1f+(x*MathF.Cos(t*30+k*3.14f)+SZ*MathF.Sin(t*30+k*3.14f))*.17f,t=>(Math.Clamp(t-.12f,loose,hit-.004f),Math.Clamp(t,loose+.004f,hit)),face,SZ,.09f,.2f,loose,hit+.18f,(new Color("ffffff"),SeaLight,SeaMid));
        for(int j=0;j<9;j++){float at=loose+.028f*j;var p=At(at)-way*.7f;var drop=f.Ovoid("Drips",p,SZ,.09f,.14f,j%2==0?SeaCream:SeaLight,Surface.Mint);Arc(drop,p,(p+x*(.2f*((j%3)-1)))with{Z=.05f},.12f,6);Brief(drop,at,.4f);}
        // It goes up behind the foe in a column.
        Splash(f,"Column of spray",(foot-fh*.35f+d*.3f)with{Z=.03f},5,.55f,water,1.7f,2.35f,hit-.01f,.62f);Splash(f,"Ring of spray",foot with{Z=.03f},11,1.25f,water,1.15f,.85f,hit,.42f);
        for(int j=0;j<5;j++){float a=j*1.26f;Fume(f,null,"Mist",LowBank,SprayTone,.6f,hit+.02f*j,hit+.75f,t=>Put(foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(.4f+1.1f*(t-hit))+SZ*(.05f+.2f*(j%2)),new Basis(SZ,a+t),.4f+.35f*(t-hit)));}
        HcBurst(c,HcWorld(m),hit,4.2f,9);Pop(f.Light("Lance lands",blow+face*.7f,3.2f,new("f2fdff"),Surface.Starburst,1),hit-.01f,.16f);Slivers(f,blow,d,1.4f,8,SeaLight,hit,.1f);Stagger(c,m,hit,d,.36f,.32f,.85f);HcLamp(f.Hub("Lance lamp",chest+fh*1.1f),c,SeaLight,4,.6f,hit-.02f,1.3f);
        return 0;
    }

    // ── Corroding Spit · the acid head ───────────────────────────────────────
    static float AcidHead(Vector3 p)
    {
        // A neck out of the ground and a crested head with its mouth open towards +X. It is dripping.
        float d=Chain(p,.12f,(new(-.1f,0,-.1f),.3f),(new(-.34f,0,.55f),.23f),(new(-.3f,0,1.15f),.2f),(new(.02f,0,1.6f),.21f));d=Join(d,Egg(p,new(.18f,0,1.74f),new(.36f,.27f,.24f)),.12f);d=Join(d,Chain(p,.05f,(new(.3f,0,1.84f),.17f),(new(.7f,0,1.92f),.12f),(new(.92f,0,1.88f),.075f)),.08f);d=Join(d,Chain(p,.05f,(new(.24f,0,1.58f),.15f),(new(.56f,0,1.42f),.1f),(new(.76f,0,1.38f),.06f)),.06f);
        foreach(int k in new[]{-1,1}){d=Join(d,Rod(p,new(.84f,.07f*k,1.84f),new(.86f,.075f*k,1.64f),.035f,.004f),.015f);d=Join(d,Rod(p,new(.6f,.09f*k,1.84f),new(.62f,.1f*k,1.7f),.03f,.004f),.015f);d=Join(d,Rod(p,new(.68f,.05f*k,1.4f),new(.7f,.05f*k,1.54f),.028f,.004f),.015f);d=Join(d,Egg(p,new(.34f,.2f*k,1.86f),Vector3.One*.075f),.02f);d=Join(d,Chain(p,.03f,(new(.05f,.2f*k,1.82f),.09f),(new(-.3f,.36f*k,2.0f),.05f),(new(-.56f,.44f*k,2.02f),.008f)),.05f);}
        for(int j=0;j<6;j++){float z=.45f+.26f*j;float x0=-.5f+.02f*j+(j>3?.14f*(j-3):0);d=Join(d,Chain(p,.02f,(new(x0+.1f,0,z),.09f),(new(x0-.14f,0,z+.16f),.04f),(new(x0-.2f,0,z+.3f),.006f)),.04f);}
        foreach(var (q,l) in new[]{(new Vector3(.5f,.05f,1.34f),.3f),(new(.3f,-.1f,1.44f),.42f),(new(-.1f,.17f,1.4f),.3f),(new(-.2f,-.18f,.95f),.26f)})d=Join(d,Chain(p,.02f,(q,.05f),(q-SZ*l*.7f,.022f),(q-SZ*l,.04f)),.04f);return d+.012f*MathF.Sin(p.X*11)*MathF.Sin(p.Z*9)*MathF.Sin(p.Y*12);
    }
    static float AcidGlob(Vector3 p)
    {
        float d=Egg(p,default,new(.4f,.36f,.36f));for(int j=0;j<6;j++){float b=j*2.4f;d=Join(d,Egg(p,new(.2f-.12f*j,.24f*MathF.Cos(b),.24f*MathF.Sin(b)),Vector3.One*(.12f+.02f*(j%3))),.06f);}
        d=Join(d,Chain(p,.05f,(new(-.3f,0,0),.2f),(new(-.66f,.05f,.03f),.09f),(new(-1.0f,-.03f,0),.02f)),.1f);d=Join(d,Egg(p,new(-1.12f,.02f,.02f),Vector3.One*.06f),.02f);return Join(d,Egg(p,new(-.8f,.16f,-.08f),Vector3.One*.05f),.02f);
    }
    static float AcidCoat(Vector3 p)
    {
        // It is poured over the shoulders. Z 0 is the top and the drips reach down to -1.35.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();const int n=9;float cell=MathF.Tau/n;float id=MathF.Floor(a/cell+.5f);float b=a-id*cell;id=((id%n)+n)%n;float len=.62f+.7f*Frac(MathF.Sin(id*7.7f)*91.3f);float wall=.4f-.05f*p.Z*(1+p.Z)-.25f*Ease(p.Z,-.26f,0);
        float sheet=MathF.Max(MathF.Abs(r-wall)-.045f,MathF.Max(p.Z-.02f,-p.Z-.4f-.1f*MathF.Cos(b*n)))*.7f;var q=new Vector3(r,b*r,p.Z);float d=Join(sheet,Chain(q,.02f,(new(wall,0,-.32f),.075f),(new(.42f,0,-len*.8f),.045f),(new(.42f,0,-len),.07f)),.06f);return d;
    }
    float HeadSpit(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float spit=.72f,hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=HydraStudy!;int m=c.Marks[0];var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var self=HcFoot(c,c.Who.Id)with{Z=0};var lead=((foot-self)with{Z=0}).Normalized();var root=self+lead*2.7f+fh*.1f;var side=SZ.Cross(lead);
        var acid=Briny(AcidDeep,AcidPale,AcidLight,.3f,.9f,.24f);
        Transform3D Neck(float t){float up=Ease(t,.05f,.36f)*(1-Ease(t,1.3f,1.75f));float rear=-.42f*Ease(t,.36f,.62f)*(1-Ease(t,.64f,spit))+.36f*Ease(t,.64f,spit)*(1-Ease(t,.9f,1.2f))+.05f*MathF.Sin(t*8);return new(Stand(lead,SZ)*new Basis(SY,rear)*Basis.FromScale(new Vector3(1,1,.1f+.9f*up)*1.12f),root-SZ*(.6f*(1-up)));}
        Vector3 Mouth(float t)=>Neck(t)*new Vector3(.72f,0,1.66f);
        Flesh(f,null,"Acid head",()=>Of("hydra acid head",AcidHead,new(-.76f,-.52f,-.2f),new(1.02f,.52f,2.42f),.036f,p=>{float eye=new Vector3(p.X-.34f,MathF.Abs(p.Y)-.2f,p.Z-1.86f).Length();bool gullet=p.X>.2f&&p.X<.6f&&MathF.Abs(p.Z-1.64f)<.14f&&MathF.Abs(p.Y)<.13f;bool tooth=p.X>.56f&&p.Z>1.45f&&p.Z<1.8f;float belly=MathF.Sin(p.Z*21);return new(eye<.085f||gullet?1:0,tooth?1:p.X>-.1f&&p.Z<1.4f&&belly>.35f?.7f:0,p.X<-.45f||p.Z<.3f?.5f:0);}),acid,.05f,1.8f,Neck,.12f,.3f,(q,t)=>q.SetShaderParameter("ember",.25f+.6f*Ease(t,.4f,.66f)*(1-Ease(t,.8f,1.1f))));
        Fluid(f,null,"Acid it rises from",root+SZ*.05f,()=>Turnery([(0,.02f),(.4f,.04f),(.72f,.06f),(.95f,0)],48,.05f,7),.03f,1.85f,(q,t)=>{q.SetShaderParameter("deep",AcidDeep);q.SetShaderParameter("pale",AcidPale);q.SetShaderParameter("body",.9f);q.SetShaderParameter("fall",Ease(t,.03f,.3f));q.SetShaderParameter("fade",1-Ease(t,1.5f,1.85f));q.SetShaderParameter("speed",1.2f);});
        // The glob swells between the jaws and is thrown over the field.
        var blow=chest+SZ*.55f+face*.15f-lead*.2f;Vector3 held=default;Vector3 At(float t){if(t<=spit){held=Mouth(t);return held;}float u=(t-spit)/(hit-spit);return held.Lerp(blow,Math.Clamp(u,0,1))+SZ*(1.15f*Crest(Math.Clamp(u,0,1)));}
        Flesh(f,null,"Acid glob",()=>Of("hydra glob",AcidGlob,new(-1.2f,-.46f,-.46f),new(.44f,.46f,.46f),.0255f,p=>new(p.X>.2f?.55f:0,MathF.Sin(p.X*9+p.Y*7)*MathF.Sin(p.Z*8)>.45f||p.X<-.7f?.9f:0,p.Z<-.2f?.4f:0)),acid,.4f,hit+.04f,t=>{var v=t<spit+.01f?lead:(At(t+.01f)-At(t-.01f)).Normalized();float w=.1f*MathF.Sin(t*38);return new(Stand(v,(SZ-v*v.Z).Normalized())*new Basis(SX,t*5)*Basis.FromScale(new Vector3((t<spit?.45f:1)+w,1-w,1-w)*(.2f+.95f*Ease(t,.4f,.68f))),At(t));},.1f,.04f,(q,t)=>q.SetShaderParameter("ember",.35f));
        for(int j=0;j<8;j++){float at=spit+.04f*j;var p=At(at);var drop=f.Ovoid("Acid drops",p,SZ,.09f,.13f,j%2==0?AcidPale:AcidLight,Surface.Mint);Arc(drop,p,(p+side*(.25f*((j%3)-1)))with{Z=.05f},.1f,6);Brief(drop,at,.42f);HcGrow(f.Floor("Burnt spot",((p+side*(.25f*((j%3)-1)))with{Z=.05f}),.34f,SodDark,Surface.Smoke,.8f),at+.4f,.06f,1.9f,.2f);}
        InkStroke(f,"Glob's road",t=>At(t),t=>(Math.Clamp(t-.13f,spit,hit-.004f),Math.Clamp(t-.03f,spit+.004f,hit)),face,SZ,.13f,.2f,spit,hit+.16f,(new Color("f4ffd0"),AcidLight,AcidDeep));
        Splash(f,"Acid crown",blow-SZ*.25f,10,1.3f,acid,.95f,.85f,hit-.01f,.36f);HcBurst(c,HcWorld(m),hit,4.6f,10);Pop(f.Light("Acid bursts",blow+face*.7f,3.6f,new("f4ffd0"),Surface.Starburst,1),hit-.01f,.18f);Slivers(f,blow,SZ,1.3f,9,AcidLight,hit,.11f);Stagger(c,m,hit,lead,.2f,.26f,.8f);HcLamp(f.Hub("Acid lamp",chest+fh*1.1f),c,AcidLight,4,.6f,hit-.02f,1.8f);
        // It runs down the foe and the turf under it goes brown.
        var over=OnBody(c,m,crown-SZ*.4f);Flesh(f,null,"Acid coat",()=>Of("hydra coat",AcidCoat,new(-.56f,-.56f,-1.44f),new(.56f,.56f,.1f),.0285f,p=>new(p.Z<-.45f&&MathF.Sin(p.Z*13)>.3f?.6f:.1f,p.Z>-.1f?.4f:0,0)),acid,hit,1.96f,t=>new(new Basis(SZ,.4f)*Basis.FromScale(new Vector3(1.08f,1.08f,.12f+.9f*Ease(t,hit,1.55f))),over()-SZ*(.22f*Ease(t,1.5f,1.96f))),.03f,.3f,(q,t)=>q.SetShaderParameter("ember",.25f+.5f*Near(MathF.Abs(t-hit),.3f)));
        Fluid(f,null,"Acid puddle",foot+SZ*.05f,()=>Turnery([(0,.02f),(.4f,.03f),(.7f,.045f),(.9f,0)],48,.06f,8),1.2f,2.0f,(q,t)=>{q.SetShaderParameter("deep",AcidDeep);q.SetShaderParameter("pale",AcidPale);q.SetShaderParameter("body",.8f);q.SetShaderParameter("fall",Ease(t,1.2f,1.7f));q.SetShaderParameter("fade",1-Ease(t,1.85f,2.0f));q.SetShaderParameter("speed",.8f);});
        for(int j=0;j<5;j++){int jj=j;float a=j*1.26f;float at=1.14f+.09f*j;Fume(f,null,"Hiss",LowBank,(new Color("8aa050"),new Color("e6f0b0"),AcidLight),.5f,at,at+.5f,t=>Put(over()+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.45f-SZ*(.2f+.18f*jj)+SZ*(1.0f*(t-at)),new Basis(SZ,a+t*2),.22f+.3f*(t-at)));}
        return 0;
    }

    // ── Nova · the brine globe ───────────────────────────────────────────────
    static float SaltKnot(Vector3 p){float d=1e9f;for(int j=0;j<6;j++){float b=j*2.4f;d=MathF.Min(d,Cube(p,new(.13f*MathF.Cos(b),.13f*MathF.Sin(b),.1f*((j%3)-1)),.13f-.012f*j,j*.9f,.5f*j));}return d;}
    static float BrineSpout(Vector3 p)
    {
        // One leaning jet with flutes that breaks into a curl and beads at the top.
        float a=MathF.Atan2(p.Y,p.X);float bend=.3f*p.Z*p.Z;var q=new Vector3(p.X-bend,p.Y,p.Z);float r=new Vector2(q.X,q.Y).Length();float R=.2f*(1-.72f*Ease(p.Z,0,.9f))+.14f*MathF.Exp(-9*MathF.Max(0,p.Z));float d=MathF.Max((r-R*(1+.16f*MathF.Cos(MathF.Atan2(q.Y,q.X)*5+p.Z*5)))*.7f,MathF.Max(-p.Z,p.Z-.94f));
        d=Join(d,Chain(p,.04f,(new(.26f,0,.92f),.075f),(new(.46f,0,1.04f),.07f),(new(.62f,0,.94f),.045f),(new(.64f,0,.8f),.012f)),.07f);foreach(var (o,g) in new[]{(new Vector3(.72f,.05f,.72f),.045f),(new(.5f,-.1f,1.16f),.04f),(new(.36f,.12f,1.1f),.035f)})d=Join(d,Egg(p,o,Vector3.One*g),.02f);return d;
    }
    static float SaltCling(Vector3 p)
    {
        // Crystals that have settled round a body, thickest at the feet. Z 0 is the ground.
        float d=1e9f;for(int j=0;j<20;j++){float b=j*2.4f;float z=j<11?.1f+.03f*(j%3):.35f+.13f*(j-11);float r=j<11?.44f+.09f*(j%2):.4f;float h=j<11?.15f-.025f*(j%3):.1f-.005f*(j-11);d=MathF.Min(d,Cube(p,new(r*MathF.Cos(b),r*MathF.Sin(b),z),h,b+.4f*j,.25f*(j%4)));}return d;
    }
    float SaltNova(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float land=.7f,hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=HydraStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id)with{Z=0};var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length+fh*.9f;mid.Z=0;var lead=((mid-self)with{Z=0}).Normalized();
        var water=Briny(SeaMid,SeaCream,SeaLight,.28f);var salt=new RotSkin(SaltBody,SaltEdge,new("bff4ff"),SeaLight,.35f,1.2f,.3f,0,.2f,.006f);var from=self+lead*1.5f+SZ*2.0f;var hang=mid+SZ*1.35f;
        Vector3 At(float t)=>Track(t,(.1f,from,from,1),(.3f,from+SZ*.12f,from+SZ*.2f,1),(land,hang,from.Lerp(hang,.5f)+SZ*2.0f,.9f),(hit,hang+SZ*.1f,hang-SZ*.15f,1.4f));float Big(float t)=>.12f+.5f*Ease(t,.06f,.32f)+.5f*MathF.Pow(Ease(t,land,hit),1.8f)+.05f*MathF.Sin(t*24)*(1-Ease(t,.9f,hit));
        var globe=Fluid(f,null,"Brine globe",default,()=>Turnery(Enumerable.Range(0,17).Select(i=>{float a=-MathF.PI/2+MathF.PI*i/16f;return(R:MathF.Max(.004f,MathF.Cos(a)),Z:MathF.Sin(a));}).ToArray(),44,.03f,5),.04f,hit+.02f,(q,t)=>{q.SetShaderParameter("deep",SeaMid);q.SetShaderParameter("pale",new Color("e6fbff"));q.SetShaderParameter("body",.26f);q.SetShaderParameter("fall",1f);q.SetShaderParameter("fade",1f);q.SetShaderParameter("speed",1.6f);q.SetShaderParameter("grain",new Vector2(8,5));});
        globe.Animate=GlobePose(globe.Animate,At,Big);
        for(int j=0;j<7;j++){int jj=j;float b=j*2.4f;Flesh(f,null,"Salt in the globe",()=>Of("hydra salt knot",SaltKnot,Vector3.One*-.36f,Vector3.One*.36f,.0225f,p=>new(0,MathF.Sin(p.X*13)*MathF.Sin(p.Y*11)>0?.6f:0,0)),salt,.16f,hit+.03f,t=>{var o=new Vector3(MathF.Cos(b+t*4),MathF.Sin(b+t*4)*.8f,.7f*MathF.Sin(b*1.7f+t*3));return Put(At(t)+o*(.52f*Big(t)),new Basis(new Vector3(1,jj,2).Normalized(),t*5+jj),(.62f+.25f*Ease(t,.2f,hit))*Big(t)*1.15f);},.08f,.03f);}
        InkStroke(f,"Globe's road",At,t=>(Math.Clamp(t-.15f,.32f,land-.004f),Math.Clamp(t-.06f,.324f,land)),face,SZ,.2f,.22f,.32f,land+.2f,(new Color("ffffff"),SeaLight,SeaMid));for(int j=0;j<7;j++){float at=.34f+.05f*j;var p=At(at)-SZ*.4f;var drop=f.Ovoid("Globe drips",p,SZ,.1f,.15f,SeaLight,Surface.Mint);Arc(drop,p,p with{Z=.05f},.05f,6);Brief(drop,at,.36f);}
        Pop(f.Light("Globe bursts",hang+face*.7f,5.2f,new("f4feff"),Surface.Starburst,1),hit-.01f,.2f);HcLamp(f.Hub("Globe lamp",hang+fh*.8f),c,SeaLight,5.5f,.8f,land,1.7f);
        // Two rings of spouts stand up round the place it burst.
        for(int j=0;j<13;j++){int jj=j;bool outer=j>=5;int n=outer?8:5;float a=(outer?j-5:j)*MathF.Tau/n+(outer?.2f:0);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);float at=outer?hit+.07f:hit-.01f;float r=outer?1.75f:.7f;float tall=(outer?1.25f:1.75f)*(1+.12f*MathF.Sin(j*5));Flesh(f,null,"Spout",()=>Of("hydra spout",BrineSpout,new(-.4f,-.4f,-.02f),new(.82f,.4f,1.24f),.0315f,p=>new(p.Z>.8f?.4f:0,p.Z>.8f?.9f:p.Z<.05f?.6f:MathF.Cos(MathF.Atan2(p.Y,p.X-.3f*p.Z*p.Z)*5+p.Z*5)>.7f?.7f:0,0)),water,at,at+.52f,t=>{float u=(t-at)/.52f;float up=MathF.Sin(MathF.PI*MathF.Pow(Math.Clamp(u,0,1),.55f));return new(Stand(o,SZ)*Basis.FromScale(new Vector3(1+.5f*u,1,MathF.Max(.02f,up))*tall),(mid+o*(r+.25f*u))with{Z=.03f});},.01f,.16f);TurfKick(f,mid+o*r,at,2,.5f);}
        for(int j=0;j<9;j++){float a=j*.7f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);Fume(f,null,"Brine mist",LowBank,SprayTone,.6f,hit+.05f,hit+.8f,t=>Put(mid+o*(.8f+1.6f*(t-hit))+SZ*.06f,new Basis(SZ,a+t),.5f+.3f*(t-hit)));}
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var way=((foot-mid)with{Z=0}).Normalized();HcBurst(c,HcWorld(m),hit,4.2f,9);Pop(f.Light("Salt strikes",chest+face*.7f,2.9f,new("f4feff"),Surface.Starburst,1),hit+.01f,.17f);
            for(int j=0;j<6;j++){int jj=j;var a=hang;var b=chest+x*(.25f*(jj-2.5f))*.6f+SZ*(.15f*((jj%3)-1));Flesh(f,null,"Flying salt",()=>Of("hydra salt knot",SaltKnot,Vector3.One*-.36f,Vector3.One*.36f,.0225f,p=>new(0,.5f,0)),salt,hit-.02f,hit+.1f+.01f*j,t=>Put(a.Lerp(b,Math.Clamp((t-hit+.02f)/.1f,0,1)),new Basis(SX,t*20+jj),.42f),0,.02f);}
            Stagger(c,m,hit+.04f,way,.22f,.24f,s.Resisted?.75f:.5f);var at=OnBody(c,m,foot);
            Flesh(f,null,"Salt on the foe",()=>Of("hydra salt cling",SaltCling,new(-.76f,-.76f,-.04f),new(.76f,.76f,1.6f),.0305f,p=>new(MathF.Sin(p.X*15)*MathF.Sin(p.Z*13+p.Y*9)>.7f?.5f:0,MathF.Sin(p.X*21+p.Z*7)*MathF.Sin(p.Y*19)>0?.6f:0,p.Z<.08f?.4f:0)),salt,hit+.04f,s.Resisted?1.42f:2.02f,t=>new(new Basis(SZ,.6f+rr)*Basis.FromScale(new Vector3(1,1,.1f+.9f*Ease(t,hit+.04f,hit+.3f))),at()+SZ*.02f),.04f,s.Resisted?.2f:.1f,(q,t)=>q.SetShaderParameter("ember",.25f+.7f*Near(MathF.Abs(t-hit-.12f),.25f)));
            if(s.Resisted)Slivers(f,chest-SZ*.3f,SZ,1.1f,10,SaltEdge,1.36f,.2f);
        }
        return 0;
    }
    // A piece of water that also has to move: the fluid keeps its own animation and is carried along.
    static Action<Piece,float> GlobePose(Action<Piece,float>? own,Func<float,Vector3> at,Func<float,float> big)=>(p,l)=>{own?.Invoke(p,l);float t=l+p.StartAt;foreach(var n in p.Node.GetChildren())if(n is MeshInstance3D m)m.Transform=Put(at(t),new Basis(SZ,t*2)*new Basis(SX,.3f*MathF.Sin(t*5)),big(t));};

    // ── Brine Spit · the lobbed drops ────────────────────────────────────────
    static float GreatDrop(Vector3 p)
    {
        // The belly leads along +X and the tail is drawn out behind.
        float d=Egg(p,new(.12f,0,0),new(.38f,.36f,.36f));d=Join(d,Chain(p,.05f,(new(-.05f,0,0),.29f),(new(-.42f,.02f,.02f),.15f),(new(-.78f,-.03f,0),.06f),(new(-1.08f,.02f,.02f),.006f)),.12f);float a=MathF.Atan2(p.Z,p.Y);return (d+.018f*MathF.Cos(3*a+6*p.X))*.85f;
    }
    float SixDrops(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,two=1.38f;
        var f=WakeRoom(c,2.04f);var s=HydraStudy!;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id)with{Z=0};var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var lead=((mid-self)with{Z=0}).Normalized();var side=SZ.Cross(lead);Color glow=new("fff0b0");
        var water=Briny(new("185878"),new("a8c4bc"),glow,.3f);var salt=new RotSkin(SaltBody,SaltEdge,glow,glow.Darkened(.2f),.3f,1.2f,.3f,0,.2f,.006f);
        for(int j=0;j<6;j++){
            int jj=j,k=j%3;bool late=j>=3;float end=(late?two:hit)+(k==2?.05f:0);float go=(late?.62f:.22f)+.06f*k;int m=c.Marks[Math.Min(k,c.Marks.Length-1)];var goal=k<c.Marks.Length&&k<2?HcChest(c,m)+SZ*.35f:(mid+fh*1.5f)with{Z=.2f};var from=self+lead*1.3f+side*(.55f*(k-1))+SZ*(1.7f+.25f*(k%2));
            Vector3 At(float t)=>Track(t,(go-.16f,from,from,1),(go,from-lead*.15f+SZ*.05f,from,1),(end,goal,from.Lerp(goal,.55f)+SZ*(4.6f+.35f*k),1.05f));
            Transform3D Pose(float t){var v=t<go+.01f?(lead+SZ*1.4f).Normalized():(At(t+.01f)-At(t-.01f)).Normalized();float w=.13f*MathF.Sin(t*27+jj*2);float g=Ease(t,go-.16f,go);return new(Stand(v,(face-v*v.Dot(face)).Normalized())*Basis.FromScale(new Vector3((.45f+.55f*g)*(1+w),1-w*.6f,1-w*.6f)*(.35f+.72f*g)),At(t));}
            Flesh(f,null,"Great drop",()=>Of("hydra drop",GreatDrop,new(-1.12f,-.42f,-.42f),new(.54f,.42f,.42f),.0265f,p=>{float a=MathF.Atan2(p.Z,p.Y);return new(p.X>.34f?.45f:0,MathF.Cos(3*a+6*p.X)>.78f||p.X<-.6f?.8f:0,p.X<.2f&&MathF.Cos(3*a+6*p.X)<-.6f?.4f:0);}),water,go-.16f,end+.02f,Pose,.06f,.02f);
            foreach(int b in new[]{0,1}){float o=b*MathF.PI+jj;Flesh(f,null,"Circling bead",()=>Of("hydra bead",p=>Egg(p,default,new(.13f,.1f,.1f)),Vector3.One*-.14f,Vector3.One*.14f,.0165f,p=>new(.3f,p.X>0?.8f:0,0)),water,go-.06f,end,t=>{var q=Pose(t);return new(q.Basis.Orthonormalized(),q*new Vector3(.1f,.6f*MathF.Cos(t*13+o),.6f*MathF.Sin(t*13+o)));},.05f,.02f);}
            InkStroke(f,"Drop's road",At,t=>(Math.Clamp(t-.13f,go,end-.004f),Math.Clamp(t-.07f,go+.004f,end)),face,SZ,.08f,.2f,go,end+.14f,(new Color("ffffff"),SeaLight,SeaMid));
            var g0=goal with{Z=.03f};Splash(f,"Salt splash",g0,k==2?13:9,1.3f,water,k==2?1.15f:.95f,k==2?.95f:1.35f,end-.01f,.4f);
            for(int i=0;i<4;i++){int ii=i;float a=i*1.57f+j;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var p0=goal;var p1=(g0+o*(.75f+.2f*(i%2)))with{Z=.09f};Flesh(f,null,"Salt left behind",()=>Of("hydra salt knot",SaltKnot,Vector3.One*-.36f,Vector3.One*.36f,.0225f,p=>new(0,.5f,0)),salt,end,2.0f,t=>{float u=Ease(t,end,end+.26f);return Put(p0.Lerp(p1,u)+SZ*(.7f*Crest(u)),new Basis(o,u*6+ii),.38f);},.02f,.2f);}
            Pop(f.Light("Drop bursts",goal+face*.6f,k==2?2.2f:3.0f,new("fffdf0"),Surface.Starburst,.95f),end-.01f,.16f);
        }
        for(int row=0;row<c.Marks.Length;row++){int m=c.Marks[row];var chest=HcChest(c,m);foreach(float at in new[]{hit,two}){HcBurst(c,HcWorld(m),at,3.6f,7);Heave(c,m,at,0,lead,.12f,.24f,at==hit?.3f:.6f);}HcLamp(f.Hub("Drop lamp",chest+fh*1.1f),c,glow,3.5f,.5f,hit-.02f,1.9f);}
        return 0;
    }

    // ── Caustic Spray · the melting ward ─────────────────────────────────────
    static float MeltingPlate(Vector3 p,int stage)
    {
        // A pointed plate that faces +X. Each stage has sagged and dripped a little more.
        float g=stage/3f;p.Z+=.16f*g*(1-3f*p.Y*p.Y)*Ease(p.Z,-.5f,.6f);p.Y*=1-.18f*g*Ease(-p.Z,0,.6f);float wide=.36f*(1-MathF.Pow(Math.Clamp(-(p.Z+.05f)/.62f,0,1),2.2f));float d=MathF.Max(MathF.Max(MathF.Abs(p.X+.25f*p.Y*p.Y)-.055f,MathF.Abs(p.Y)-wide),MathF.Max(p.Z-.5f,-p.Z-.66f))*.8f-.015f;
        d=Join(d,Chain(new(p.X,MathF.Abs(p.Y),p.Z),.01f,(new(.05f,0,.44f),.035f),(new(.03f,.3f,.44f),.035f),(new(.03f,.31f,.0f),.035f),(new(.05f,.0f,-.58f),.035f)),.02f);d=Join(d,Egg(p,new(.06f,0,.06f),new(.07f,.13f,.13f)),.02f);if(stage==0)return d;
        for(int j=0;j<2+stage;j++){float b=j*2.4f;d=Bite(d,Egg(p,new(.02f,.2f*MathF.Cos(b),.2f*MathF.Sin(b)+.05f),new(.2f,(.05f+.05f*g*(1+j%2)),.06f+.07f*g)),.03f);}
        for(int j=0;j<6;j++){float y=-.27f+.108f*j;float top=-.3f+.2f*(j%2);float l=g*(.35f+.3f*Frac(j*.62f));d=Join(d,Chain(p,.02f,(new(.03f,y,top),.045f),(new(.03f,y,top-l*.75f),.022f),(new(.03f,y,top-l),.045f)),.03f);}return d;
    }
    float ThreeStreams(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var self=HcFoot(c,c.Who.Id)with{Z=0};var lead=((foot-self)with{Z=0}).Normalized();var side=SZ.Cross(lead);
        Color bile=new("b8d428"),pale=new("e4ec84"),deep=new("39560c");var acid=Briny(new("424e06"),new("c2b830"),bile,.32f,.9f,.24f);var plate=new RotSkin(new("4c5a86"),new("d8b45a"),new("cfe0ff"),new("8fa8ff"),.35f,1.2f,.3f,.5f,.12f,.01f);
        var stand=(-lead+fh*.9f).Normalized();var guard=chest+stand*.78f;
        // Three heads, three heights, one meeting place.
        for(int k=0;k<3;k++){
            int kk=k;var from=self+lead*(1.2f-.15f*k)+side*(.62f*(k-1))+SZ*(1.0f+.62f*k);var goal=guard+side*(.2f*(k-1))+SZ*(.2f*(k-1));Vector3 Road(float u)=>from.Lerp(goal,u)+SZ*((.35f+.5f*kk)*Crest(u))+side*((kk-1)*.55f*Crest(u));
            Pop(f.Light("Spit",from,1.2f,pale,Surface.Starburst,.9f),.24f+.05f*k,.14f);
            for(int j=0;j<9;j++){int jj=j;float go=.26f+.05f*k+.055f*j;const float fly=.34f;if(go+fly>hit+.03f)continue;float w=(.34f-.02f*j)*(j==0?1.25f:1);Flesh(f,null,"Gob",()=>Of("hydra gob "+jj%2,p=>{float d=Chain(p,.06f,(new(.2f,0,0),.24f),(new(-.15f,.02f,.03f),.2f),(new(-.6f,-.03f,0),.07f),(new(-.95f,.02f,.02f),.012f));d=Join(d,Egg(p,new(.05f,.2f,.1f*(jj%2*2-1)),Vector3.One*.13f),.05f);return Join(d,Egg(p,new(-.3f,-.16f,-.08f),Vector3.One*.09f),.05f);},new(-1.0f,-.34f,-.34f),new(.5f,.4f,.34f),.0285f,p=>new(p.X>.2f?.5f:0,p.X<-.45f||MathF.Sin(p.X*9+p.Z*8)>.6f?.8f:0,p.Z<-.12f?.4f:0)),acid,go,go+fly,t=>{float u=Math.Clamp((t-go)/fly,0,1);var v=(Road(MathF.Min(1,u+.03f))-Road(MathF.Max(0,u-.03f))).Normalized();return Put(Road(u),Stand(v,(face-v*v.Dot(face)).Normalized())*new Basis(SX,t*9+jj),w*2.0f*(.5f+.5f*Ease(u,0,.2f)));},.03f,.02f);}
            InkStroke(f,"Stream",t=>Road(Math.Clamp((t-.24f-.05f*kk)/.34f,0,1)),t=>(Math.Clamp(t-.4f,.24f+.05f*kk,.576f+.05f*kk),Math.Clamp(t,.244f+.05f*kk,.58f+.05f*kk)),face,SZ,.05f,.5f,.24f+.05f*k,1.1f,(pale,bile,deep));
        }
        // The ward is three plates. It sags, runs and drips away.
        for(int k=0;k<3;k++)for(int g=0;g<4;g++){int kk=k,gg=g;float a=k==1?.04f:.1f+.03f*k;float[] step=[a,.68f+.05f*k,.8f+.04f*k,.92f+.03f*k,1.3f];Flesh(f,null,"Ward plate",()=>Of("hydra plate "+gg,p=>MeltingPlate(p,gg),new(-.18f,-.44f,-1.02f),new(.18f,.44f,.56f),.0245f,p=>{bool rim=p.Z>.38f||MathF.Abs(p.Y)>.27f;bool boss=new Vector2(p.Y,p.Z-.06f).Length()<.14f&&p.X>.03f;return new(boss?.4f:0,rim&&gg<3?1:0,0);}),gg<2?plate:new RotSkin(gg==2?new("3c5a4c"):new("424e06"),new("c2b830"),bile,bile.Darkened(.2f),.32f,1f,.3f,gg==2?.3f:0,.8f,.006f),step[g],step[g+1],t=>{var o=stand;var y=SZ.Cross(o);float sink=gg==3?1.1f*MathF.Pow(Math.Clamp((t-step[3])/(step[4]-step[3]),0,1),2):0;return new(Stand((o+y*(.42f*(kk-1))).Normalized(),SZ)*new Basis(SX,(kk-1)*-.22f)*Basis.FromScale(new Vector3(1,1,1+.25f*sink)*(1.3f*Ease(t,a,a+.14f)+.001f)),guard+y*(.62f*(kk-1))-SZ*(kk==1?.0f:.1f)-SZ*sink+o*(kk==1?.06f:-.02f));},g==0?.08f:0,g==3?.24f:0,(q,t)=>q.SetShaderParameter("ember",.35f+.5f*Ease(t,.66f,1.0f)));}
        for(int j=0;j<10;j++){float at=.72f+.05f*j;var p=guard+x*(.13f*((j*7)%10-4.5f))-SZ*.45f;var drop=f.Ovoid("Melted ward",p,SZ,.1f,.16f,j%2==0?bile:new Color("cfe86a"),Surface.Mint);Arc(drop,p,p with{Z=.05f},.02f,5);Brief(drop,at,.26f);}
        Fluid(f,null,"What is left of it",(guard with{Z=.05f}),()=>Turnery([(0,.02f),(.4f,.035f),(.75f,.05f),(1.0f,0)],48,.07f,9),.86f,2.0f,(q,t)=>{q.SetShaderParameter("deep",deep);q.SetShaderParameter("pale",pale);q.SetShaderParameter("body",.85f);q.SetShaderParameter("fall",Ease(t,.86f,1.4f));q.SetShaderParameter("fade",1-Ease(t,1.8f,2.0f));q.SetShaderParameter("speed",.8f);});
        Splash(f,"Acid bursts through",chest-SZ*.25f+stand*.25f,9,1.35f,acid,.95f,.95f,hit-.01f,.38f);HcBurst(c,HcWorld(m),hit,4.9f,11);Pop(f.Light("Acid lands",chest+face*.8f,3.8f,pale,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,chest,lead,1.4f,10,bile,hit,.12f);Stagger(c,m,hit,lead,.42f,.36f,.85f);HcLamp(f.Hub("Spray lamp",chest+fh*1.1f),c,bile,4.5f,.6f,.7f,1.8f);
        for(int j=0;j<5;j++){int jj=j;float a=j*1.26f,at=.8f+.12f*j;Fume(f,null,"Hiss",LowBank,(new Color("7f9850"),new Color("e6f0b0"),bile),.5f,at,at+.5f,t=>Put(guard+x*(.4f*MathF.Cos(a))-SZ*.3f+SZ*(1.2f*(t-at)),new Basis(SZ,a+t*2),.24f+.3f*(t-at)));}
        return 0;
    }

    // ── Salt Lock · the boiled sea ───────────────────────────────────────────
    static float SaltPan(Vector3 p)
    {
        // A dried sea floor in curling plates, radius one.
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float best=9,next=9;for(int j=0;j<17;j++){float b=j*2.4f,q=.235f*MathF.Sqrt(j+.4f);float e=new Vector2(p.X-q*MathF.Cos(b),p.Y-q*MathF.Sin(b)).Length();if(e<best){next=best;best=e;}else if(e<next)next=e;}
        float seam=next-best;float edge=.93f+.05f*MathF.Sin(a*7)+.03f*MathF.Sin(a*13);float top=.03f+.055f*(1-Ease(seam,.02f,.16f));return MathF.Max(MathF.Max(p.Z-top,-p.Z-.02f),MathF.Max(r-edge,.022f-seam*.7f))*.7f;
    }
    static float SaltBoot(Vector3 p)
    {
        // Stepped cubes that climb the shins. Lower and wider outside, tight and tall inside.
        float d=1e9f;for(int j=0;j<30;j++){float b=j*2.39996f;int ring=j<9?0:j<19?1:2;float r=ring==0?.27f:ring==1?.45f:.66f;float h=ring==0?.17f:ring==1?.15f:.11f;float z=ring==0?.62f+.1f*(j%3):ring==1?.32f+.09f*(j%3):.09f+.05f*(j%2);d=MathF.Min(d,Cube(p,new(r*MathF.Cos(b),r*MathF.Sin(b),z),h,b*1.7f,.22f*(j%3)));}
        float q=new Vector2(p.X,p.Y).Length();return MathF.Min(d,MathF.Max(MathF.Abs(q-.34f)-.1f,MathF.Max(-p.Z,p.Z-.5f)));
    }
    float BoiledSea(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float flood=.78f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=HydraStudy!;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id)with{Z=0};Color heat=new("ff7a2e"),pale=new("fff0d8");
        var salt=new RotSkin(new("8c8278"),new("d2c8b6"),heat,heat.Darkened(.2f),.3f,1.3f,.2f,0,.25f,.01f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m)with{Z=0};var way=((foot-self)with{Z=0}).Normalized();float lag=.04f*row;
            // The sea comes in over the turf round their feet.
            InkStroke(f,"Sea comes in",t=>{float u=Math.Clamp((t-.1f-lag)/.4f,0,1);return self.Lerp(foot,.12f+.8f*u)+SZ*.09f+SZ.Cross(way)*(.35f*MathF.Sin(u*7+rr*2)*(1-u));},t=>(Math.Clamp(t-.3f,.1f+lag,.496f+lag),Math.Clamp(t,.104f+lag,.5f+lag)),SZ,SZ,.34f,.3f,.1f+lag,.86f+lag,(new Color("f0fbff"),SeaLight,SeaMid));
            Fluid(f,null,"Sea round the feet",foot+SZ*.04f,()=>Turnery([(0,.1f),(.5f,.11f),(1.0f,.15f),(1.32f,.12f),(1.5f,0)],64,.045f,9),.4f+lag,1.56f,(q,t)=>{float dry=Ease(t,1.02f,1.54f);q.SetShaderParameter("deep",new Color("145a80").Lerp(new("a8764a"),dry));q.SetShaderParameter("pale",new Color("e6fbff"));q.SetShaderParameter("body",.72f-.3f*dry);q.SetShaderParameter("fall",Ease(t,.4f+lag,flood)*(1-.75f*dry));q.SetShaderParameter("fade",1-Ease(t,1.46f,1.56f));q.SetShaderParameter("speed",1.4f+3*dry);});
            HcGrow(f.Floor("Heat under it",foot+SZ*.06f,3.1f,heat,Surface.Fracture,1),.86f,.3f,1.66f,.3f);HcLamp(f.Hub("Boil lamp",foot+fh*1.0f+SZ*.6f),c,heat,4,.8f,.9f,2.1f);
            for(int j=0;j<16;j++){float a=j*2.4f;float at=.92f+.038f*j;var p=foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(.3f+.055f*j)+SZ*.1f;Pop(f.Ovoid("Boiling",p,SZ,.13f+.05f*(j%3),.13f+.05f*(j%3),j%2==0?SeaCream:SeaLight,Surface.Mint),at,.13f);}
            for(int j=0;j<9;j++){int jj=j;float a=j*2.4f;float at=.96f+.06f*j;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);Fume(f,null,"Steam",LowBank,(new("b0a498"),new("fbf4ea"),pale),.85f,at,at+.62f,t=>Put(foot+o*(.75f+.3f*(jj%2))+SZ*(.05f+1.1f*(t-at)),new Basis(SZ,a+t*2),.34f+.55f*(t-at)));}
            // What it carried stays behind.
            Flesh(f,null,"Salt pan",()=>Of("hydra salt pan",SaltPan,new(-1.03f,-1.03f,-.03f),new(1.03f,1.03f,.12f),.0275f,p=>new(0,p.Z>.05f?.8f:0,MathF.Sin(p.X*9)*MathF.Sin(p.Y*8+1)>.6f?.35f:0)),salt,1.12f,2.62f,t=>new(new Basis(SZ,rr*1.3f)*Basis.FromScale(new Vector3(1.38f,1.38f,1.1f)),foot+SZ*.03f),.42f,.3f,(q,t)=>q.SetShaderParameter("ember",.3f));
            bool freed=s.Resisted&&rr==0;Flesh(f,null,"Salt boot",()=>Of("hydra salt boot",SaltBoot,new(-.92f,-.92f,-.02f),new(.92f,.92f,1.08f),.0335f,p=>new(MathF.Sin(p.X*17+p.Z*5)*MathF.Sin(p.Y*16)>.72f?.5f:0,MathF.Sin(p.X*23+p.Z*11)*MathF.Sin(p.Y*21)>0?.65f:0,p.Z<.06f?.5f:0)),salt,1.14f,freed?2.0f:2.66f,t=>{float g=.55f*Ease(t,1.14f,1.52f)+.45f*Ease(t,hit-.03f,hit+.04f);return new(new Basis(SZ,rr*.8f)*Basis.FromScale(new Vector3(.8f+.28f*g,.8f+.28f*g,.06f+(rr==0?1.16f:.66f)*g)),foot+SZ*.02f);},.1f,.2f,(q,t)=>q.SetShaderParameter("ember",.3f+1.0f*Near(MathF.Abs(t-hit),.3f)));
            HcBurst(c,HcWorld(m,.35f),hit,4.4f,11);Pop(f.Light("Salt locks",foot+SZ*.6f+face*.8f,3.6f,pale,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,foot+SZ*.5f,SZ,1.4f,10,SaltEdge,hit,.12f);Heave(c,m,hit,0,way,.1f,.2f,freed?.4f:.9f);
            // Whoever was already slow is held fast. The other only becomes slow.
            if(rr==0){if(freed){Slivers(f,foot+SZ*.6f,SZ,1.5f,14,SaltEdge,1.94f,.24f);Heave(c,m,1.94f,.24f,-way,.2f,.05f,.5f);}}
        }
        return 0;
    }

    // ── Drowning Grip · the throat of water ──────────────────────────────────
    static float WaterThroat(Vector3 p,bool shut)
    {
        // Four bands wind upwards and end in curling teeth. Shut, the teeth meet over the middle.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float z=Math.Clamp(p.Z/2.3f,0,1);float R=shut?.86f*MathF.Sqrt(MathF.Max(.0f,1-MathF.Pow(z,3.2f)))+.1f:.74f+.52f*MathF.Pow(z,1.6f)+.16f*MathF.Exp(-6*z);const float cell=MathF.Tau/4;float turn=a-(shut?3.0f:1.9f)*p.Z;float b=turn-MathF.Floor(turn/cell+.5f)*cell;float w=.34f*(1-.7f*Ease(z,.55f,1))+.1f*MathF.Exp(-7*z);float across=b*MathF.Max(r,.25f)*.72f;
        float d=MathF.Max(MathF.Abs(r-R-.05f*MathF.Cos(across*8))-.085f*(1-.45f*z),MathF.Max(MathF.Abs(across)-w,MathF.Max(-p.Z,p.Z-2.3f)))*.62f;float ta=(shut?3.0f:1.9f)*2.22f;
        for(int j=0;j<4;j++){float q=ta+j*cell;var o=new Vector3(MathF.Cos(q),MathF.Sin(q),0);var o2=new Vector3(MathF.Cos(q+.5f),MathF.Sin(q+.5f),0);d=Join(d,shut?Chain(p,.03f,(o*.42f+SZ*2.14f,.12f),(o2*.22f+SZ*2.36f,.08f),(o2*.05f+SZ*2.2f,.01f)):Chain(p,.03f,(o*1.2f+SZ*2.2f,.14f),(o2*1.16f+SZ*2.5f,.1f),(o2*.84f+SZ*2.62f,.055f),(o2*.62f+SZ*2.46f,.008f)),.08f);}
        return Join(d,Hoop(p,new(0,0,.05f),SZ,shut?.95f:.98f,.1f),.08f);
    }
    static Color ThroatPaint(Vector3 p,bool shut){float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();const float cell=MathF.Tau/4;float turn=a-(shut?3.0f:1.9f)*p.Z;float b=turn-MathF.Floor(turn/cell+.5f)*cell;float across=MathF.Abs(b*MathF.Max(r,.25f)*.72f);float z=p.Z/2.3f;float w=.34f*(1-.7f*Ease(z,.55f,1));return new(p.Z>2.24f?.6f:MathF.Abs(across-w*.45f)<.02f?.6f:0,across>w-.07f||p.Z<.12f||p.Z>2.3f?1:0,across<w*.3f?.45f:0);}
    float ClosingThroat(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var self=HcFoot(c,c.Who.Id)with{Z=0};var way=((foot-self)with{Z=0}).Normalized();
        var water=Briny(new("0e4670"),new("8cc4d8"),SeaLight,.34f);float Spin(float t)=>-(2.2f*t+3.2f*t*t);
        Fluid(f,null,"Whirlpool",foot+SZ*.04f,()=>Turnery([(.0f,.02f),(.5f,.03f),(1.1f,.12f),(1.6f,.15f),(1.85f,0)],72,.05f,9),.06f,2.6f,(q,t)=>{q.SetShaderParameter("deep",SeaDeep);q.SetShaderParameter("pale",new Color("d8f6ff"));q.SetShaderParameter("body",.85f);q.SetShaderParameter("fall",Ease(t,.06f,.6f));q.SetShaderParameter("fade",1-Ease(t,2.2f,2.6f));q.SetShaderParameter("grain",new Vector2(5,9));q.SetShaderParameter("speed",-2.4f);});
        for(int j=0;j<3;j++){float a=j*2.094f;InkStroke(f,"Eddy",t=>{float u=(t-.14f)*1.2f;float r=1.75f-.9f*Frac(u*.35f+j*.33f);return foot+new Vector3(MathF.Cos(a-u*6),MathF.Sin(a-u*6),0)*r+SZ*.2f;},t=>(Math.Clamp(t-.22f,.14f,1.56f),Math.Clamp(t,.144f,1.57f)),SZ,SZ,.13f,.25f,.14f,1.75f,(new Color("ffffff"),SeaLight,SeaMid));}
        Flesh(f,null,"Open throat",()=>Of("hydra throat",p=>WaterThroat(p,false),new(-1.42f,-1.42f,-.06f),new(1.42f,1.42f,2.74f),.054f,p=>ThroatPaint(p,false)),water,.34f,hit+.02f,t=>{float up=Ease(t,.34f,1.0f);float grip=1-.3f*Ease(t,1.06f,1.5f)-.12f*Ease(t,1.5f,hit);float gulp=.05f*MathF.Sin(t*13)*Ease(t,.9f,1.2f);return new(new Basis(SZ,Spin(t))*Basis.FromScale(new Vector3(grip+gulp,grip+gulp,.05f+.8f*up-gulp)),foot+SZ*.03f);},.16f,.03f,(q,t)=>q.SetShaderParameter("ember",.3f+.6f*Ease(t,1.0f,1.55f)));
        Flesh(f,null,"Shut throat",()=>Of("hydra throat shut",p=>WaterThroat(p,true),new(-1.12f,-1.12f,-.06f),new(1.12f,1.12f,2.5f),.05f,p=>ThroatPaint(p,true)),water,hit-.03f,2.2f,t=>{float sq=.2f*Tug(t,hit,.3f);float fall=Ease(t,1.92f,2.2f);return new(new Basis(SZ,Spin(hit)-1.2f*(t-hit))*Basis.FromScale(new Vector3(.9f+sq*.8f+.6f*fall,.9f+sq*.8f+.6f*fall,(.9f-sq)*(1-.94f*fall))),foot+SZ*.03f);},.02f,.1f,(q,t)=>q.SetShaderParameter("ember",.5f+.8f*Near(MathF.Abs(t-hit),.25f)));
        // The last breath goes up through it.
        for(int j=0;j<10;j++){int jj=j;float at=.9f+.075f*j;var a=j*2.4f;var p=chest+SZ*.55f+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.12f;var bub=f.Ovoid("Last breath",p,SZ,.11f+.04f*(j%3),.11f+.04f*(j%3),new("e2fbff"),Surface.Mint);Arc(bub,p,p+SZ*(1.2f+.2f*(j%3))+x*(.2f*((j%3)-1)),.1f,6);Brief(bub,at,.42f);}
        HcBurst(c,HcWorld(m),hit,5.0f,12);Pop(f.Light("Throat shuts",chest+SZ*.2f+face*1.2f,4.4f,new("f0fdff"),Surface.Starburst,1),hit-.01f,.2f);Splash(f,"Swallow",crown+SZ*.2f,9,1.2f,water,.8f,.8f,hit,.4f);Splash(f,"Water falls back",foot with{Z=.03f},15,1.35f,water,1.7f,.75f,2.06f,.5f);
        Heave(c,m,.8f,.12f,way,.05f,.02f,.7f);Heave(c,m,hit,.0f,way,.05f,-.24f,.6f);HcLamp(f.Hub("Throat lamp",chest+fh*1.5f),c,SeaLight,5,.7f,1.0f,2.2f);
        return 0;
    }

    // ── Tidal Pull · the undertow ────────────────────────────────────────────
    static float UndertowHook(Vector3 p)
    {
        // A claw of dark water. It comes out of the ground at -X, goes over and hooks back down towards the caster.
        float d=Chain(p,.08f,(new(.62f,0,-.1f),.2f),(new(.78f,0,.4f),.19f),(new(.6f,0,.86f),.165f),(new(.16f,0,1.02f),.13f),(new(-.2f,0,.82f),.085f),(new(-.36f,0,.52f),.01f));foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.05f,(new(.72f,.12f*k,.1f),.13f),(new(.7f,.36f*k,.46f),.1f),(new(.36f,.48f*k,.66f),.06f),(new(.06f,.44f*k,.46f),.008f)),.08f);}
        float a=MathF.Atan2(p.Z-.4f,p.X-.2f);return d+.014f*MathF.Cos(p.Y*24+a*2);
    }
    static float SeaPebble(Vector3 p,int kind)=>Egg(p,default,kind switch{0=>new(.3f,.24f,.17f),1=>new(.22f,.26f,.2f),_=>new(.27f,.2f,.22f)})+.012f*MathF.Sin(p.X*9+kind)*MathF.Sin(p.Y*8);
    static float LowCrest(Vector3 p)
    {
        // A long low wavelet that breaks towards +X.
        float y=p.Y+.1f*MathF.Sin(p.Y*3);float h=.2f*(1-MathF.Pow(MathF.Abs(p.Y)/1.35f,2.4f))*(1+.2f*MathF.Sin(y*6));float x=p.X-.09f*MathF.Sin(p.Y*2.3f);float back=MathF.Exp(-MathF.Pow(MathF.Max(0,-x)/.3f,2)*1.3f)*MathF.Exp(-MathF.Pow(MathF.Max(0,x)/.1f,2));float d=MathF.Max((p.Z-h*back)*.5f,-p.Z);return Join(d,Rod(p,new(.06f+.09f*MathF.Sin(-1.0f*2.3f),-1.0f,.1f),new(.06f+.09f*MathF.Sin(1.0f*2.3f),1.0f,.1f),.02f,.02f),.05f);
    }
    static ArrayMesh SeaTongue(float length)
    {
        // Runs along +X and gets wider. Both banks are eaten by little bays. UV.y goes with the flow.
        const int nx=60,ny=14;var st=new SurfaceTool();st.Begin(Mesh.PrimitiveType.Triangles);
        (Vector3 P,Vector2 T) At(int i,int j){float u=i/(float)nx,v=j/(float)ny*2-1;float bank=.8f+1.75f*Ease(u,0,.75f)+.16f*MathF.Sin(u*23+(v>0?0:2))+.1f*MathF.Sin(u*41+(v>0?1:4));float x=length*u+(u>.9f?.5f*(1-v*v)*(u-.9f)*10:0)+.12f*MathF.Sin(v*9)*Ease(u,.6f,1);return(new(x,v*bank,.05f*MathF.Sin(u*31+v*2)*(1-v*v)),new(j/(float)ny,u));}
        for(int i=0;i<nx;i++)for(int j=0;j<ny;j++)foreach(var (a,b) in new[]{(0,0),(1,0),(1,1),(0,0),(1,1),(0,1)}){var q=At(i+a,j+b);st.SetUV(q.T);st.SetNormal(SZ);st.AddVertex(q.P);}
        return st.Commit();
    }
    float Undertow(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();int me=c.Who.Id;var self=HcFoot(c,me)with{Z=0};var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var lead=((mid-self)with{Z=0});float len=lead.Length();lead/=len;var side=SZ.Cross(lead);Color green=new("8affc4"),deep=new("0f4c4a"),mint=new("e0fff0");
        var water=Briny(new("0f4e50"),new("8cc8b4"),green,.32f);
        // On top the sea runs out, away from the hydra.
        var shallow=Fluid(f,null,"Shallow sea",(self+lead*.7f)with{Z=.05f},()=>SeaTongue(len+1.6f),.05f,2.62f,(q,t)=>{q.SetShaderParameter("deep",deep);q.SetShaderParameter("pale",mint);q.SetShaderParameter("body",.5f);q.SetShaderParameter("fall",.04f+.96f*Ease(t,.05f,.8f));q.SetShaderParameter("lift",.98f*Ease(t,2.0f,2.6f)+.004f);q.SetShaderParameter("fade",1f);q.SetShaderParameter("grain",new Vector2(7,11));q.SetShaderParameter("speed",2.6f);});
        {var own=shallow.Animate;shallow.Animate=(p,l)=>{own?.Invoke(p,l);foreach(var n in p.Node.GetChildren())if(n is MeshInstance3D mesh)mesh.Transform=new(Stand(lead,SZ),default);};}
        for(int j=0;j<9;j++){int jj=j;float go=.12f+.13f*j;const float run=.82f;if(go>hit-.25f)continue;Flesh(f,null,"Wavelet",()=>Of("hydra crest",LowCrest,new(-.72f,-1.4f,-.02f),new(.42f,1.4f,.3f),.036f,p=>new(p.X>.02f&&p.Z>.08f?.35f:0,Ease(p.Z,.1f,.17f),p.X<-.3f?.3f:0)),water,go,go+run,t=>{float u=(t-go)/run;return new(Stand(lead,SZ)*Basis.FromScale(new Vector3(.85f,(.5f+1.0f*Ease(u,0,.8f))*(1+.1f*MathF.Sin(jj)),1.5f*Crest(MathF.Min(1,.12f+u*.88f)))),(self+lead*(1.0f+(len+.9f)*u)+side*(.3f*MathF.Sin(jj*2.1f)))with{Z=.04f});},.1f,.2f);}
        // Underneath the stones come the other way.
        for(int j=0;j<30;j++){int jj=j;float go=.34f+.036f*j;float o=Frac(j*.618f)*2-1;float speed=.95f+.25f*Frac(j*.37f);var from=mid+lead*(1.2f-1.1f*Frac(j*.29f))+side*(o*2.3f);var to=self+lead*(1.3f+.7f*Frac(j*.53f))+side*(o*1.35f);float end=MathF.Min(2.5f,go+speed);float w=.62f+.3f*Frac(j*.71f);Flesh(f,null,"Pebble",()=>Of("hydra pebble "+jj%3,p=>SeaPebble(p,jj%3),new(-.33f,-.29f,-.25f),new(.33f,.29f,.25f),.0245f,p=>new(MathF.Abs(p.X+.4f*p.Y-.04f)<.028f?.8f:0,MathF.Abs(p.X+.4f*p.Y+.1f)<.02f?.5f:0,p.Z<-.08f?.4f:0)),Ogrish(jj%3==0?new("3e4c50"):jj%3==1?new("5a5248"):new("48584e"),new("8c9c8c"),green,.6f,1.6f,.18f),go,end+.18f,t=>{float u=Math.Clamp((t-go)/(end-go),0,1);u=u*u*(3-2*u);var p=from.Lerp(to,u);return Put(p+SZ*(.14f+.13f*MathF.Abs(MathF.Sin(u*15+jj))*(1-u)),new Basis(side,-u*16*(1+jj%3*.2f))*new Basis(SZ,jj),w);},.06f,.16f);;}
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var back=((self-foot)with{Z=0}).Normalized();
            Flesh(f,null,"Undertow",()=>Of("hydra undertow",UndertowHook,new(-.42f,-.62f,-.14f),new(1.04f,.62f,1.2f),.0345f,p=>new(p.X<-.05f&&p.Z<.9f?.7f:0,MathF.Cos(p.Y*24+MathF.Atan2(p.Z-.4f,p.X-.2f)*2)>.72f||p.Z>1.08f?.85f:0,p.X>.6f?.4f:0)),water,1.0f+.04f*row,2.14f,t=>{float up=Ease(t,1.0f+.04f*rr,1.34f);float pull=Ease(t,hit-.05f,hit+.3f);return new(Stand(-back,SZ)*new Basis(SY,-.35f*(1-up)-.3f*Ease(t,hit-.05f,hit+.05f))*Basis.FromScale(new Vector3(1.5f,1.7f,.08f+1.45f*up*(1-.7f*Ease(t,1.8f,2.14f)))),foot-back*.25f+back*(1.3f*pull)+SZ*.02f);},.06f,.24f,(q,t)=>q.SetShaderParameter("ember",.35f+.9f*Near(MathF.Abs(t-hit),.3f)));
            HcBurst(c,HcWorld(m,.3f),hit,4.2f,10);Pop(f.Light("Undertow pulls",foot+SZ*.55f+face*.8f,3.4f,mint,Surface.Starburst,1),hit-.01f,.18f);Splash(f,"Feet go",(foot+back*.3f)with{Z=.03f},11,1.3f,water,1.15f,.95f,hit-.01f,.46f);Stagger(c,m,hit,back,.75f,-.5f,1.0f);HcLamp(f.Hub("Undertow lamp",chest+fh*1.1f),c,green,4,.6f,hit-.02f,2.1f);
        }
        // One of them loses its haste to the pull.
        int prey=c.Marks[0];var a0=HcChest(c,prey)+face*.5f;var b0=HcChest(c,me)+face*.5f;
        for(int j=0;j<2;j++){int jj=j;float go=hit+.08f+.07f*j;Vector3 At(float t){float u=Ease(t,go,go+.42f);var low=a0.Lerp(b0,.5f)with{Z=.35f};return a0.Lerp(low,u).Lerp(low.Lerp(b0,u),u);}var drop=f.Hub("Stolen haste",default);HcSpan(drop,go,go+.44f,.03f);drop.Animate=(q,l)=>q.Node.Position=At(go+l);HcSpan(On(f.Ovoid("Stolen water",default,SZ,.37f,.37f,MoonIce,Surface.Plasma),drop),go,go+.44f,.03f);HcSpan(On(f.Light("Stolen glow",default,1.31f,MoonIce,Surface.Corona,.83f),drop),go,go+.44f,.03f);InkStroke(f,"Haste goes",At,t=>(Math.Clamp(t-.14f,go,go+.416f),Math.Clamp(t,go+.004f,go+.42f)),face,SZ,.09f,.2f,go,go+.6f,(new Color("ffffff"),MoonIce,SeaMid));}
        Pop(f.Light("Haste arrives",HcChest(c,me)+face*.6f,2.2f,MoonIce,Surface.Starburst,.95f),2.12f,.18f);
        return 0;
    }

    // ── Voiceless Sea · the waterline in the air ─────────────────────────────
    static float Shout(Vector3 p)
    {
        // A torn breath: four crescents of different length, thick in the middle, that lean out of true and ripple. It goes to +X.
        float d=1e9f;for(int j=0;j<3;j++){float R=.18f+.22f*j;float lean=.16f*MathF.Sin(j*2.3f+.6f);var q=new Vector2(p.X+.12f,p.Z);float r=q.Length(),a=MathF.Atan2(q.Y,q.X)-lean;float half=.95f-.13f*(j%2);float u=Math.Clamp(MathF.Abs(a)/half,0,1);float g=.062f*(1-u*u)+.004f;float w=.03f*MathF.Sin(a*9+j*2)*(j+1)*.24f;d=MathF.Min(d,new Vector3(r-R-w,p.Y-.05f*MathF.Sin(a*4+j),MathF.Max(0,MathF.Abs(a)-half)*r).Length()-g);}return d*.8f;
    }
    static float SmallFish(Vector3 p)
    {
        // Swims along +X.
        float d=Egg(p,default,new(.34f,.09f,.15f));d=Join(d,Chain(p,.03f,(new(-.26f,0,0),.06f),(new(-.42f,0,.13f),.035f),(new(-.56f,0,.2f),.006f)),.04f);d=Join(d,Chain(p,.03f,(new(-.26f,0,0),.06f),(new(-.42f,0,-.13f),.035f),(new(-.56f,0,-.2f),.006f)),.04f);d=Join(d,Chain(p,.02f,(new(.08f,0,.12f),.04f),(new(-.1f,0,.26f),.02f),(new(-.2f,0,.24f),.005f)),.03f);foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(.1f,.07f*k,-.03f),new(-.08f,.19f*k,-.08f),.03f,.006f),.02f);return d;
    }
    float SilentWaterline(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,R=2.75f;
        var f=WakeRoom(c,2.8f);var s=HydraStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;Color light=new("fff2c0"),white=new("ffffff"),deep=new("1a5c7c");
        float high=c.Marks.Max(m=>HcCrown(c,m).Z)+.12f;float Line(float t)=>MathF.Max(.04f,high*(.55f*Ease(t,.12f,1.1f)+.45f*Ease(t,1.1f,hit))*(1-Ease(t,2.18f,2.6f))+.03f*MathF.Sin(t*5));
        // A round piece of sea with nothing to hold it. The top has a real swell on it.
        void Sea(string name,Func<ArrayMesh> mesh,float body,Vector2 grain,float speed,Func<float,Transform3D> pose){var part=Fluid(f,null,name,mid,mesh,.06f,2.64f,(q,t)=>{q.SetShaderParameter("deep",deep);q.SetShaderParameter("pale",new Color("eafcff"));q.SetShaderParameter("body",body);q.SetShaderParameter("fall",1f);q.SetShaderParameter("fade",Ease(t,.06f,.3f)*(1-Ease(t,2.4f,2.64f)));q.SetShaderParameter("grain",grain);q.SetShaderParameter("speed",speed);});var own=part.Animate;part.Animate=(p,l)=>{own?.Invoke(p,l);foreach(var n in p.Node.GetChildren())if(n is MeshInstance3D m)m.Transform=pose(l+p.StartAt);};}
        Sea("Waterline",()=>Turnery([(0,.0f),(.4f,.05f),(.8f,-.03f),(1.25f,.055f),(1.7f,-.03f),(2.1f,.05f),(2.45f,.0f),(R,.05f)],80,.012f,11),.3f,new(16,8),.9f,t=>new(new Basis(SZ,t*.25f),SZ*Line(t)));Sea("Standing wall",()=>Turnery([(R-.03f,0),(R+.02f,.35f),(R-.02f,.7f),(R,1)],80,.012f,11),.1f,new(26,3),-.7f,t=>new(new Basis(SZ,t*.25f)*Basis.FromScale(new Vector3(1,1,Line(t))),default));
        var foam=Briny(new("2f7898"),new("a4ccd8"),light,.3f);Flesh(f,null,"Edge of the sea",()=>Of("hydra lip",p=>{float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float g=.075f+.03f*MathF.Sin(a*19)+.02f*MathF.Sin(a*31+1);float o=r-R-.04f*MathF.Sin(a*11);return(MathF.Sqrt(o*o+MathF.Pow(p.Z-.03f*MathF.Sin(a*13),2))-g)*.75f;},new(-R-.2f,-R-.2f,-.17f),new(R+.2f,R+.2f,.17f),.044f,p=>new(p.Z>.06f?.4f:0,p.Z>.0f?1:.2f,0)),foam,.1f,2.6f,t=>new(new Basis(SZ,t*.25f)*Basis.FromScale(Vector3.One*(.2f+.8f*Ease(t,.08f,.5f))),mid+SZ*(Line(t)+.05f)),.12f,.2f);
        for(int j=0;j<6;j++){int jj=j;float r=1.0f+.28f*j;float o=j*2.1f;Flesh(f,null,"Small fish",()=>Of("hydra fish",SmallFish,new(-.6f,-.22f,-.24f),new(.36f,.22f,.3f),.0225f,p=>new(p.X>.18f&&MathF.Abs(p.Z-.03f)<.03f&&MathF.Abs(p.Y)>.03f?1:p.X<.1f&&MathF.Abs(p.Z)<.02f?.6f:0,p.Z<-.02f?.9f:0,p.Z>.1f?.4f:0)),Briny(new("8a4c12"),new("d8a850"),light,.35f,1.2f,.3f),.95f+.05f*j,2.3f,t=>{float a=o+t*(1.7f+.2f*jj);var v=new Vector3(-MathF.Sin(a),MathF.Cos(a),.12f*MathF.Cos(t*5+jj)).Normalized();return Put(mid+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r+SZ*(Line(t)*(.3f+.09f*jj)+.05f),Stand(v,(SZ-v*v.Z).Normalized())*new Basis(SZ,.28f*MathF.Sin(t*19+jj)),.8f);},.14f,.2f);}
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var mouth=crown-SZ*.22f;var o=((rr==0?x:-x)*.8f+SZ*.45f).Normalized();
            HcSpan(f.Floor("Ring where they stand",foot+SZ*.07f,1.5f,SeaLight,Surface.Wave,.8f),.4f,1.2f,.2f);
            // They shout. The first shouts get out. The ones after the water has them do not.
            for(int j=0;j<4;j++){int jj=j;float at=.34f+.36f*j+.05f*rr;bool dead=j>1&&!(s.Resisted&&j==3);if(j==3)at=1.52f+.04f*rr;var dir=(o+SZ*(.1f*jj)).Normalized();
                Flesh(f,null,"Shout",()=>Of("hydra shout",Shout,new(-.24f,-.17f,-.66f),new(.82f,.17f,.66f),.0245f,p=>new(p.X>.25f?.5f:.15f,p.Y<-.02f?.8f:0,0)),Briny(new("7a3c08"),new("e0a030"),new("ffe08a"),.45f,.9f,.35f),at,at+(dead?.36f:.5f),t=>{float u=(t-at)/.5f;float g=(.8f+1.1f*u)*(dead?1-.75f*Ease(t,at+.14f,at+.36f):1);return Put(mouth+dir*(.35f+(dead?.4f:1.1f)*u),Stand(dir,(face-dir*dir.Dot(face)).Normalized().Cross(dir)),g);},.03f,dead?.08f:.16f);Heave(c,m,at-.02f,0,o,.03f,-.05f,.18f);
                if(dead)for(int i=0;i<3;i++){int ii=i;float go=at+.2f+.05f*i;Flesh(f,null,"Shout in a bubble",()=>Of("hydra bubble",p=>{float r=p.Length();float shell=MathF.Max(MathF.Abs(r-.3f)-.022f,-(new Vector3(p.X-.12f,p.Y-.3f,p.Z-.1f).Length()-.24f));return Join(shell,Shout(p*2.6f+new Vector3(.28f,0,0))/2.6f,.01f);},Vector3.One*-.37f,Vector3.One*.37f,.0165f,p=>new(p.Length()<.25f?1:0,p.Length()<.25f?0:1,0)),Briny(new("1f5c80"),new("7ab4cc"),new("ffd870"),.5f,.7f,.4f),go,2.3f,t=>{float u=MathF.Min(1,(t-go)/.5f);var p=mouth+dir*.6f+x*(.28f*(ii-1))+SZ*(.05f*MathF.Sin(t*6+ii));p.Z=Mathf.Lerp(p.Z-.3f,Line(t)-.12f,u);return Put(p,Stand(face,x)*new Basis(SX,.3f*MathF.Sin(t*3+ii)),.42f+.1f*ii);},.06f,.1f);}}
            Pop(f.Light("Waterline closes",crown+face*.6f,3.0f,white,Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Ring over the head",crown+SZ*.14f,3.4f,SeaLight,Surface.Wave,1),hit,.42f,.12f);Splash(f,"It shuts over them",crown+SZ*.06f,11,1.3f,foam,.8f,.5f,hit-.01f,.36f);Heave(c,m,hit,.0f,-o,.1f,.08f,.7f);HcLamp(f.Hub("Waterline lamp",chest+fh*1.1f+SZ*.5f),c,light,4,.6f,1.3f,2.3f);
        }
        return 0;
    }

    // ── Seven Fathoms · the bite from below ──────────────────────────────────
    static float DeepSkull(Vector3 p)
    {
        // The upper half of the head. The hinge is at the origin and the snout goes to +X.
        float d=Chain(p,.08f,(new(-.15f,0,.14f),.26f),(new(.3f,0,.22f),.25f),(new(.78f,0,.16f),.17f),(new(1.12f,0,.08f),.1f));foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.42f,.2f*k,.32f),new(.14f,.08f,.1f)),.04f);d=Join(d,Chain(p,.04f,(new(.0f,.2f*k,.28f),.1f),(new(-.4f,.4f*k,.48f),.06f),(new(-.78f,.46f*k,.5f),.008f)),.05f);d=Join(d,Chain(p,.04f,(new(-.1f,.24f*k,.05f),.1f),(new(-.46f,.5f*k,.02f),.06f),(new(-.8f,.54f*k,-.06f),.008f)),.05f);for(int j=0;j<6;j++){float x0=.36f+.14f*j;float l=.3f-.03f*MathF.Abs(j-3);d=Join(d,Rod(p,new(x0,(.17f-.016f*j)*k,.06f),new(x0+.03f,(.16f-.016f*j)*k,.02f-l),.032f,.003f),.012f);}}
        for(int j=0;j<5;j++)d=Join(d,Chain(p,.02f,(new(.62f-.24f*j,0,.32f+.03f*j),.07f),(new(.46f-.24f*j,0,.6f+.05f*(j%2)),.03f),(new(.36f-.24f*j,0,.72f+.05f*(j%2)),.005f)),.03f);d=Join(d,Chain(p,.02f,(new(.5f,0,.44f),.035f),(new(.86f,0,.8f),.022f),(new(1.18f,0,.74f),.02f)),.02f);d=Join(d,Egg(p,new(1.22f,0,.68f),Vector3.One*.085f),.02f);return d;
    }
    static float DeepJaw(Vector3 p)
    {
        float d=Chain(p,.06f,(new(-.05f,0,-.06f),.19f),(new(.4f,0,-.12f),.16f),(new(.82f,0,-.1f),.11f),(new(1.04f,0,-.06f),.07f));foreach(int k in new[]{-1,1})for(int j=0;j<5;j++){float x0=.38f+.14f*j;d=Join(d,Rod(p,new(x0,(.12f-.014f*j)*k,-.04f),new(x0+.02f,(.12f-.014f*j)*k,.22f-.02f*j),.028f,.003f),.012f);}return d;
    }
    static float DeepBone(Vector3 p){float d=Egg(p,default,new(.3f,.24f,.24f));d=Join(d,Chain(p,.03f,(new(0,0,.16f),.1f),(new(-.14f,0,.42f),.05f),(new(-.24f,0,.56f),.006f)),.06f);foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(0,.14f*k,-.04f),.09f),(new(-.12f,.36f*k,-.08f),.05f),(new(-.24f,.46f*k,-.04f),.006f)),.05f);return d;}
    static float FathomRing(Vector3 p)
    {
        // One fathom of black water with the mark for it cut in the rim.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float g=.1f+.025f*MathF.Sin(a*7)+.015f*MathF.Sin(a*13+1);float d=(MathF.Sqrt(MathF.Pow(r-.9f-.03f*MathF.Sin(a*5),2)+MathF.Pow((p.Z-.03f*MathF.Sin(a*4))*.8f,2))-g)*.8f;const int n=9;float cell=MathF.Tau/n;float id=MathF.Floor(a/cell+.5f);float b=a-id*cell;id=((id%n)+n)%n;float l=.16f+.2f*Frac(MathF.Sin(id*5.3f)*77);var q=new Vector3(r,b*r,p.Z);d=Join(d,Chain(q,.02f,(new(.92f,0,-.04f),.06f),(new(.92f,0,-l*.75f),.025f),(new(.92f,0,-l),.045f)),.05f);
        for(int j=-1;j<2;j++)d=Join(d,Slab(p,new(1.0f,.13f*j,.03f),new(.05f,.028f,.11f),.015f),.01f);return d;
    }
    float SevenDeep(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        float[] bites=[1.6f,1.84f,2.08f];
        var f=WakeRoom(c,2.8f);var s=HydraStudy!;bool mute=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var self=HcFoot(c,c.Who.Id)with{Z=0};var way=((foot-self)with{Z=0}).Normalized();var far=x*(way.Dot(x)<0?-1:1);Color white=new("efe6ff");
        var black=new RotSkin(new("0e1428"),new("5c549a"),FathomLight,FathomLight.Darkened(.2f),mute?.9f:.45f,1.0f,.4f,0,.8f,.008f);var bone=new RotSkin(new("1a2140"),new("d8d0f0"),new("ffd86a"),FathomLight,.7f,1.4f,.4f,0,.3f,.01f);
        var hole=(foot-far*1.35f+fh*.35f)with{Z=0};foreach(var (at,r,t0) in new[]{(hole,.95f,.06f),(foot,1.25f,.9f)})Fluid(f,null,"Black water",at+SZ*.045f,()=>Turnery([(0,.02f),(.4f,.03f),(.8f,.05f),(1.0f,0)],56,.04f,8),t0,2.62f,(q,t)=>{q.SetShaderParameter("deep",FathomInk);q.SetShaderParameter("pale",new Color("6a5cb0"));q.SetShaderParameter("body",.95f);q.SetShaderParameter("fall",Ease(t,t0,t0+.4f)*(r/1.25f));q.SetShaderParameter("fade",1-Ease(t,2.3f,2.62f));q.SetShaderParameter("speed",1.1f);});
        // It comes up beside the foe, looks, and goes straight down on it. Three times.
        var look=(far+fh*.35f).Normalized();var high=foot-far*.55f+fh*.2f+SZ*(crown.Z+1.05f);var bite=chest+SZ*.5f-far*.3f+fh*.15f;
        Vector3 Head(float t)=>Track(t,(.3f,hole-SZ*.9f,hole,1),(.95f,high-far*.3f,hole+SZ*2.0f-far*.4f,1),(1.42f,high+SZ*.12f,high,1),(bites[0],bite,high+far*.2f,2.2f),(1.72f,high-SZ*.45f,bite+SZ*.6f-far*.3f,1),(bites[1],bite,high-SZ*.1f,2.0f),(1.96f,high-SZ*.3f,bite+SZ*.6f-far*.3f,1),(bites[2],bite,high,2.0f),(2.2f,bite+SZ*.1f,bite,1),(2.56f,hole-SZ*1.1f,hole+SZ*1.7f,1.1f));
        float Down(float t){float v=Ease(t,.5f,.95f)*.25f-.55f*Ease(t,1.2f,1.42f);foreach(float b in bites)v+=.95f*Near(MathF.Abs(t-b),.11f);return v+(t>1.45f&&t<2.2f?.35f:0);}
        float Gape(float t){float v=.1f+.42f*Ease(t,1.0f,1.42f);if(t>1.42f)v=.52f;foreach(float b in bites)if(t>b-.03f&&t<b+.09f)v=.05f;return t>2.1f?.05f:v;}
        Basis Set(float t)=>Stand(look,SZ)*new Basis(SY,Down(t));const float size=1.05f;
        Flesh(f,null,"Deep skull",()=>Of("hydra deep skull",DeepSkull,new(-.86f,-.64f,-.42f),new(1.36f,.64f,.86f),.0335f,p=>{float eye=new Vector3((p.X-.46f)/.1f,(MathF.Abs(p.Y)-.24f)/.08f,(p.Z-.33f)/.07f).Length();bool lure=new Vector3(p.X-1.22f,p.Y,p.Z-.68f).Length()<.11f;bool tooth=p.X>.3f&&p.Z<.02f&&MathF.Abs(p.Y)>.05f;return new(eye<1.1f||lure?1:0,tooth?1:p.Z>.6f||MathF.Abs(p.Y)>.36f?.5f:0,p.Z<.05f&&!tooth?.5f:0);}),bone,.3f,2.56f,t=>Put(Head(t),Set(t)*new Basis(SY,-.4f*Gape(t)),size),.12f,.16f,(q,t)=>q.SetShaderParameter("ember",.6f+.6f*bites.Max(b=>Near(MathF.Abs(t-b),.12f))));
        Flesh(f,null,"Deep jaw",()=>Of("hydra deep jaw",DeepJaw,new(-.28f,-.24f,-.32f),new(1.14f,.24f,.26f),.0265f,p=>new(p.Z>-.06f&&p.X<.6f&&MathF.Abs(p.Y)<.08f?.8f:0,p.Z>.0f&&p.X>.3f?1:0,p.Z<-.16f?.4f:0)),bone,.3f,2.56f,t=>Put(Head(t),Set(t)*new Basis(SY,.75f*Gape(t)),size),.12f,.16f);
        for(int j=0;j<9;j++){int jj=j;float u0=(j+.6f)/9.6f;Vector3 Spine(float t,float u){var a=hole-SZ*.35f;var h=Head(t)-Set(t).X*.2f;var b=hole+SZ*(1.1f+.4f*h.Z)-far*(.75f+.1f*MathF.Sin(t*3));return a.Lerp(b,u).Lerp(b.Lerp(h,u),u);}Flesh(f,null,"Deep neck",()=>Of("hydra deep bone",DeepBone,new(-.34f,-.5f,-.28f),new(.34f,.5f,.6f),.0295f,p=>new(MathF.Abs(p.X)<.03f&&p.Z<.2f?.7f:0,p.Z>.35f||MathF.Abs(p.Y)>.32f?.6f:0,0)),black,.34f+.02f*(8-j),2.5f,t=>{var p=Spine(t,u0);var v=(Spine(t,MathF.Min(1,u0+.05f))-Spine(t,u0-.05f)).Normalized();var up=(-far-v*v.Dot(-far)+SZ*.001f).Normalized();return Put(p,Stand(v,up),1.0f-.03f*jj);},.1f,.14f);}
        // Each bite pulls more black water up round the foe. There are seven fathoms in all.
        for(int j=0;j<7;j++){int jj=j;int n=j<2?0:j<4?1:2;float at=bites[n]+.015f*(j-(n==0?0:n==1?2:4));float z=.24f+.4f*j;Flesh(f,null,"Fathom",()=>Of("hydra fathom",FathomRing,new(-1.12f,-1.12f,-.46f),new(1.12f,1.12f,.2f),.037f,p=>new(p.X>.93f&&MathF.Abs(p.Y)<.17f&&p.Z>-.09f?1:0,p.Z>.05f?.8f:p.Z<-.2f?.5f:0,p.Z<-.02f?.4f:0)),black,at,2.62f,t=>{float up=Ease(t,at,at+.1f);float fall=MathF.Pow(Ease(t,2.3f+.02f*(6-jj),2.56f+.01f*(6-jj)),1.6f);float w=(.86f+.045f*jj)*(mute?1.12f:.95f)*(1+.25f*Tug(t,at,.2f));return new(new Basis(new Vector3(MathF.Cos(jj*2.4f+t),MathF.Sin(jj*2.4f+t),0),.09f+.03f*(jj%3))*Stand(fh.Rotated(SZ,.35f*MathF.Sin(jj*2)),SZ)*Basis.FromScale(new Vector3(w,w,1.05f)),foot+SZ*(z*up*(1-fall)+.05f));},.02f,.08f,(q,t)=>q.SetShaderParameter("ember",(mute?.7f:.35f)+.8f*Near(MathF.Abs(t-at),.2f)));}
        for(int n=0;n<3;n++){float at=bites[n];bool last=n==2;HcBurst(c,HcWorld(m),at,(mute?4.6f:3.6f)+.5f*n,9);Pop(f.Light("Bite",chest+SZ*.2f+face*.8f,(mute?3.6f:2.7f)+.5f*n,white,Surface.Starburst,1),at-.01f,.16f);Splash(f,"Black spray",foot with{Z=.04f},11,1.25f,black,1.2f+.2f*n,.8f+.45f*n,at-.01f,.36f);Heave(c,m,at,last?.3f:.14f,far,.1f,.16f,last?.6f:.2f);if(mute)Slivers(f,crown+SZ*.2f,SZ,1.2f,7,new("d9b8ff"),at,.12f);}
        HcLamp(f.Hub("Fathom lamp",chest+fh*1.4f),c,FathomLight,5,.9f,1.0f,2.4f);
        if(s.Improved){Pop(f.Light("Three clean bites",HcCrown(c,c.Who.Id)+face*.5f,2.4f,AquaEdge,Surface.Starburst,1),2.24f,.2f);}
        return 0;
    }
}
