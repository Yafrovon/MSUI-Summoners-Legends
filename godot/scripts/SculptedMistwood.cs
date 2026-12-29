using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Jungle Silverback's casts. Old temple stone, tree frogs, big nuts, rope bridges and the smaller apes of its troop.
public partial class Valley
{
    public MarshalCase? TroopStudy;
    static readonly Color MistStone=new("6b675a"),MistMoss=new("3f472a"),MistJade=new("1f6a58"),MistHusk=new("5e3c22"),MistPulp=new("b79a68"),MistGold=new("ffc65a"),MistClay=new("9a3f26"),MistPale=new("fff6dc"),MistFrog=new("28307c"),MistBark=new("55402e"),MistLeaf=new("3c6a2a"),MistRope=new("8a7146"),MistDark=new("3a2a12");
    static readonly (Color,Color,Color) MistInk=(MistPale,MistGold,MistDark);
    static RotSkin Misted(Color body,Color second,Color glow,float ember=.35f,float grain=1.4f,float gloss=.08f,float metal=0)=>new(body,second,glow,glow.Darkened(.3f),ember,grain,gloss,metal,.2f,.008f);

    // ── Sunder · the nut and the hammerstone ─────────────────────────────────
    static float NutHalf(Vector3 p)
    {
        // Half of a great jungle nut. The outside is towards +X and the split is at X = 0.
        float a=MathF.Atan2(p.Y,p.X),e=Egg(p,default,new(.9f,.9f,1.08f));float ridge=.035f*MathF.Sin(a*9+2*MathF.Sin(p.Z*3))+.014f*MathF.Sin(a*27+p.Z*9);
        float d=MathF.Max(e-.08f-ridge,-(e+.05f));d=Join(d,Chain(p,.05f,(new(.02f,0,1.1f),.16f),(new(.06f,0,1.3f),.07f),(new(.12f,0,1.42f),.05f)),.08f);foreach(int k in new[]{-1,0,1})d=Join(d,Rod(p,new(.2f,.2f*k,1.06f),new(.42f,.42f*k,.82f),.07f,.02f),.05f);return MathF.Max(d,-p.X)*.85f;
    }
    static float HammerStone(Vector3 p)
    {
        // A river stone with a worn hollow for each hand and an ape's face cut in the side that is seen, +X.
        float d=Join(Slab(p,new(0,0,.02f),new(.42f,.54f,.6f),.26f),Egg(p,new(0,0,-.2f),new(.46f,.52f,.5f)),.1f)+.02f*MathF.Sin(p.X*7+p.Z*5)*MathF.Sin(p.Y*8+1);foreach(var (n,o) in new[]{(new Vector3(.3f,.6f,.75f),.66f),(new Vector3(.25f,-.7f,.6f),.68f),(new Vector3(-.4f,.2f,.9f),.6f),(new Vector3(.35f,.62f,-.7f),.64f),(new Vector3(.3f,-.55f,-.75f),.66f)})d=MathF.Max(d,p.Dot(n.Normalized())-o);foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(-.05f,.68f*k,.1f),new(.3f,.2f,.26f)),.06f);d=Bite(d,Hoop(p,new(.43f,.2f*k,.16f),SX,.1f,.028f),.012f);d=Join(d,Egg(p,new(.44f,.2f*k,.16f),new(.05f,.05f,.05f)),.01f);}
        d=Bite(d,Chain(p,.01f,(new(.42f,-.36f,.3f),.03f),(new(.5f,0,.38f),.036f),(new(.42f,.36f,.3f),.03f)),.012f);d=Bite(d,Chain(p,.01f,(new(.42f,-.26f,-.16f),.028f),(new(.5f,0,-.24f),.034f),(new(.42f,.26f,-.16f),.028f)),.012f);foreach(int k in new[]{-1,1})d=Bite(d,Egg(p,new(.52f,.05f*k,-.02f),new(.05f,.025f,.035f)),.01f);
        foreach(float z in new[]{-.4f,-.5f})d=Join(d,Hoop(p*new Vector3(1,.86f,1),new(0,0,z),SZ,.47f+.35f*(z+.4f),.04f),.012f);return d;
    }
    float CrackNut(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};AfterBodies(f);var s=TroopStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var husk=Misted(MistHusk,MistPulp,MistGold,.35f,2.2f,.08f);var stone=Misted(MistStone,MistMoss,MistGold,.35f,1.6f,.12f);
        float size=MathF.Max(.8f,crown.Z*.5f);var heart=foot+SZ*(1.1f*size);
        // Two halves of a nut come out of the turf on either side and shut round the foe.
        foreach(int k in new[]{-1,1}){int kk=k;
            Flesh(f,null,"Nut half",()=>Of("troop nut",NutHalf,new(-.08f,-1.06f,-1.28f),new(1.08f,1.06f,1.54f),.0325f,p=>{float e=Egg(p,default,new(.9f,.9f,1.08f));float a=MathF.Atan2(p.Y,p.X);return new(p.X<.05f?.85f:0,e<.02f?1:MathF.Sin(a*27+p.Z*9)>.7f?.35f:0,e>.02f&&MathF.Sin(a*9+2*MathF.Sin(p.Z*3))<-.4f?.6f:0);}),husk,.06f,1.7f,t=>{
                float shut=MathF.Pow(Ease(t,.12f,.5f),1.5f);float u=Math.Clamp((t-hit)/.36f,0,1);float rock=.1f*MathF.Sin((t-hit-.36f)*16)*MathF.Exp(-6*MathF.Max(0,t-hit-.36f))*(t>hit+.36f?1:0);
                var at=heart+x*(kk*(1.75f*(1-shut)+1.12f*u))+SZ*(-1.5f*(1-Ease(t,.06f,.26f))+.55f*Crest(u)-.42f*size*u);return Put(at,new Basis(face,-kk*(.45f*(1-shut)+1.18f*u+rock))*Stand(x*kk,SZ),size);},.06f,.16f,(q,t)=>q.SetShaderParameter("ember",.15f+.9f*Near(MathF.Abs(t-hit),.16f)));
            TurfKick(f,foot+x*(1.5f*k),.12f,5,.6f);}
        // The stone goes up over the silverback's head in both hands and comes down on the seam.
        float tall=MathF.Max(HcCrown(c,self).Z,1.7f);var top=heart+SZ*(1.5f*size)+face*.1f;
        Vector3 Path(float t){var over=Runner(c)+SZ*(tall+.55f+.55f*Ease(t,.26f,.56f))+fh*.15f;float u=MathF.Pow(Math.Clamp((t-.6f)/(hit-.6f),0,1),1.7f);var p=over.Lerp(top,u)+SZ*(.45f*Crest(u));float o=Math.Clamp((t-hit)/.4f,0,1);if(t>hit)p=top+(-far*.9f+fh*1.35f)*o+SZ*(.5f*Crest(o)-(top.Z-.45f)*o*o);return p;}
        Flesh(f,null,"Hammerstone",()=>Of("troop stone",HammerStone,new(-.62f,-.74f,-.8f),new(.66f,.74f,.8f),.0265f,p=>new(p.X>.3f&&HammerStone(p*1.02f)<.004f?.7f:0,p.Z>.5f+.06f*MathF.Sin(p.Y*9)?.7f:p.Z is <-.36f and >-.56f?.9f:0,p.X>.3f&&HammerStone(p*1.03f)<.004f?.5f:0)),stone,.08f,1.68f,t=>{float o=Math.Clamp((t-hit)/.4f,0,1);return Put(Path(t),new Basis(x,-.35f*Ease(t,.3f,.58f)+.6f*Ease(t,.62f,hit)+1.4f*o)*Stand(fh,SZ),.82f*(.5f+.5f*Ease(t,.08f,.28f)));},.07f,.16f,(q,t)=>q.SetShaderParameter("ember",.2f+.7f*Ease(t,.4f,hit)*(1-Ease(t,.9f,1.2f))));
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Stone falls",t=>Path(t)+x*(.36f*k)+SZ*.3f,t=>(Math.Clamp(t-.1f,.6f,hit-.004f),Math.Clamp(t-.02f,.604f,hit)),face,SZ,.11f,.18f,.6f,hit+.16f,MistInk);
        // The crack runs down the front.
        var rim=heart+fh*(.98f*size)+face*.08f;Vector3[] split=[rim+SZ*(1.05f*size)-fh*(.5f*size),rim+SZ*(.62f*size)+x*.07f-fh*(.14f*size),rim+SZ*(.2f*size)-x*.08f,rim-SZ*(.25f*size)+x*.06f,rim-SZ*(.75f*size)-fh*(.3f*size)];Scored(f,"Nut splits",split,.1f,MistPale,hit-.02f,.06f,.12f);
        HcBurst(c,HcWorld(m),hit,4.8f,10);Pop(f.Light("Stone lands",top+face*.4f,3.6f,MistPale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,heart+SZ*.4f,far,1.7f,12,MistHusk.Lightened(.15f),hit,.14f);Heave(c,m,hit,.05f,far,.22f,.2f,.7f);HcLamp(f.Hub("Nut lamp",chest+fh*1.1f),c,MistGold,4,.7f,hit-.02f,1.3f);GraveDust(f,foot,hit+.02f,.7f,MistPulp);
        return 0;
    }

    // ── Dig · the idol that was buried ───────────────────────────────────────
    static float OldIdol(Vector3 p)
    {
        // The head of a stone ape, looking along +X, with round ears, a stepped crown and its mouth open.
        float d=Slab(p,new(0,0,.08f),new(.58f,.7f,.78f),.3f);d=Join(d,Egg(p,new(.58f,0,-.34f),new(.42f,.56f,.42f)),.1f);d=Join(d,Chain(p,.05f,(new(.5f,-.58f,.34f),.11f),(new(.64f,-.26f,.46f),.15f),(new(.6f,0,.38f),.12f),(new(.64f,.26f,.46f),.15f),(new(.5f,.58f,.34f),.11f)),.05f);
        foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(.68f,.28f*k,.18f),new(.2f,.19f,.15f)),.03f);d=Join(d,Egg(p,new(.55f,.28f*k,.18f),new(.12f,.1f,.1f)),.01f);d=Join(d,Egg(p,new(-.05f,.84f*k,.14f),new(.14f,.24f,.3f)),.05f);d=Bite(d,Egg(p,new(.1f,.86f*k,.14f),new(.12f,.13f,.18f)),.03f);d=Bite(d,Egg(p,new(.98f,.09f*k,-.12f),new(.08f,.045f,.05f)),.015f);d=Bite(d,Chain(p,.01f,(new(.62f,.56f*k,-.05f),.025f),(new(.8f,.5f*k,-.3f),.03f),(new(.72f,.5f*k,-.58f),.025f)),.015f);}
        d=Bite(d,Egg(p,new(.95f,0,-.44f),new(.42f,.36f,.17f)),.03f);for(int j=0;j<5;j++)d=Join(d,Slab(p,new(.84f-.03f*MathF.Abs(j-2),-.22f+.11f*j,-.32f),new(.05f,.045f,.07f),.02f),.008f);
        for(int j=0;j<3;j++){d=Join(d,Slab(p,new(-.04f,0,.92f+.17f*j),new(.5f-.12f*j,.62f-.15f*j,.075f),.03f),.012f);for(int q=-1;q<2;q++)if(Math.Abs(q)<=2-j)d=Join(d,Hoop(p,new(.47f-.12f*j,.32f*q*(1-.25f*j),.92f+.17f*j),SX,.05f,.022f),.008f);}
        d=Join(d,Slab(p,new(-.05f,0,-.9f),new(.48f,.56f,.2f),.06f),.04f);d=Bite(d,Chain(p,.005f,(new(.5f,-.1f,.9f),.02f),(new(.62f,-.18f,.6f),.018f),(new(.56f,-.02f,.36f),.014f),(new(.7f,-.12f,.02f),.004f)),.01f);return d+.008f*MathF.Sin(p.X*21+p.Z*5)*MathF.Sin(p.Y*17+p.Z*13);
    }
    static float IdolTongue(Vector3 p)
    {
        // Out along +X for one length, then over the lip.
        float z=p.Z+.5f*p.X*p.X;float w=.2f*MathF.Sqrt(Math.Clamp(1-MathF.Pow(Math.Clamp((p.X-.55f)/.45f,0,1),2),0,1))+.012f*MathF.Sin(p.X*20);float d=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,MathF.Abs(z)-.05f),MathF.Max(-p.X,p.X-1.0f));return Bite(d*.7f,Rod(p with{Z=z},new(.05f,0,.06f),new(.8f,0,.06f),.022f,.016f),.012f);
    }
    static float TurfHump(Vector3 p)
    {
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float crack=MathF.Abs(MathF.Sin(a*2.5f+1.6f*MathF.Sin(r*4)));float d=Egg(p,default,new(1f,1f,.55f))+.05f*MathF.Sin(p.X*8+1)*MathF.Sin(p.Y*9);return MathF.Max(d+.12f*MathF.Exp(-crack*crack*90)*Math.Clamp(1.1f-r,0,1),-p.Z-.12f)*.8f;
    }
    float BuriedIdol(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=TroopStudy!;int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,self)with{Z=0};var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var way=(mid-home).Normalized();var seat=mid-fh*.45f;
        var stone=Misted(MistStone,MistMoss,MistGold,.3f,2.2f,.08f);var earth=Misted(new("5a4028"),new("47522a"),MistGold,.35f,2.2f,.03f);var lick=Misted(new("8c2f3e"),new("d0707a"),new("ffd0a0"),.3f,1.2f,.2f);
        // Two blows on the ground in front of the ape, and the blow runs off under the turf.
        foreach(var (at,k) in new[]{(.16f,-1),(.32f,1)}){var p=home+way*1.15f+x*(.42f*k);Pop(f.Light("Ground is struck",p+SZ*.3f,1.9f,MistPale,Surface.Starburst,.9f),at-.01f,.15f);TurfKick(f,p with{Z=.04f},at,6,.7f);GraveDust(f,p,at,.4f,MistGold);}
        for(int j=0;j<7;j++){float u=(j+.5f)/7;float at=.36f+.34f*u;var p=home+way*1.4f+(seat-home-way*1.4f)*u+way.Cross(SZ)*(.16f*MathF.Sin(j*2.4f));int jj=j;Flesh(f,null,"Ground runs",()=>Of("troop hump",TurfHump,new(-1.16f,-1.16f,-.2f),new(1.16f,1.16f,.7f),.0385f,p=>{float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float crack=MathF.Abs(MathF.Sin(a*2.5f+1.6f*MathF.Sin(r*4)));return new(crack<.12f&&r<.95f?.8f:0,crack>.45f&&p.Z>.22f&&MathF.Sin(p.X*9+p.Y*6)>-.3f?.8f:0,crack<.2f?.5f:0);}),earth,at,at+.32f,t=>new(new Basis(SZ,jj*1.7f)*Basis.FromScale(new Vector3(.5f,.5f,.62f)*(.3f+.7f*Crest((t-at)/.32f))),p-SZ*.02f),.03f,.1f);TurfKick(f,p with{Z=.04f},at+.03f,3,.4f);}
        // The turf over it swells and cracks.
        Flesh(f,null,"Turf swells",()=>Of("troop hump",TurfHump,new(-1.16f,-1.16f,-.2f),new(1.16f,1.16f,.7f),.0385f),earth,.62f,hit+.04f,t=>{float g=Ease(t,.62f,1.0f);return new(new Basis(SZ,.05f*MathF.Sin(t*70))*Basis.FromScale(new Vector3(.8f+.45f*g,.8f+.45f*g,.25f+1.0f*g)),seat-SZ*.03f);},.04f,.03f,(q,t)=>q.SetShaderParameter("ember",.2f+1.2f*Ease(t,.7f,hit)));
        // Out it comes.
        const float size=1.02f;float Rise(float t)=>-2.9f*(1-Ease(t,hit-.05f,hit+.09f))+.42f*Crest((t-hit-.05f)/.3f)-2.9f*MathF.Pow(Ease(t,1.72f,1.96f),1.4f);float Nod(float t)=>-.2f*Crest((t-hit)/.34f)+.1f*MathF.Sin((t-1.3f)*34)*Near(MathF.Abs(t-1.42f),.22f);Basis Look(float t)=>Stand((fh*1.0f-way*.25f).Normalized(),SZ)*new Basis(SY,Nod(t));Vector3 At(float t)=>seat+SZ*(1.02f*size+Rise(t));
        Flesh(f,null,"Stone idol",()=>Of("troop idol",OldIdol,new(-.72f,-1.1f,-1.18f),new(1.12f,1.1f,1.44f),.0345f,p=>{bool eye=p.X>.42f&&new Vector2(MathF.Abs(p.Y)-.28f,p.Z-.18f).Length()<.1f;bool mouth=p.X>.45f&&new Vector2(p.Y/.36f,(p.Z+.44f)/.17f).Length()<1.02f;return new(eye?1:0,p.Z>.82f+.2f*MathF.Sin(p.Y*7+p.X*4)||p.Z<-.8f?.85f:MathF.Sin(p.X*5+p.Y*4+p.Z*3)>.82f?.6f:0,mouth?1:0);}),stone,hit-.05f,2.0f,t=>Put(At(t),Look(t),size),.02f,.1f,(q,t)=>q.SetShaderParameter("ember",.3f+1.1f*Ease(t,hit+.06f,hit+.2f)));
        // And it puts its tongue out at both of them.
        Flesh(f,null,"Idol's tongue",()=>Of("troop tongue",IdolTongue,new(-.05f,-.28f,-.64f),new(1.06f,.28f,.12f),.0185f,p=>new(MathF.Abs(p.Y)<.03f?.4f:0,p.X>.7f?.8f:.2f,0)),lick,hit+.14f,1.86f,t=>{float g=Ease(t,hit+.14f,hit+.26f)*(1-Ease(t,1.7f,1.84f));var b=Look(t);return new(b*new Basis(SX,.35f*MathF.Sin(t*30)*Near(MathF.Abs(t-1.44f),.26f))*new Basis(SZ,.3f*MathF.Sin(t*19)*g)*Basis.FromScale(new Vector3(1.05f*g+.01f,1.15f,1f+.12f*MathF.Sin(t*60))),At(t)+b*new Vector3(.66f,0,-.46f)*size);},.02f,.06f);
        Pop(f.Light("Idol breaks out",seat+SZ*1.0f+face*1.1f,4.4f,MistPale,Surface.Starburst,1),hit-.01f,.18f);Brief(f.Floor("Broken ground",seat+SZ*.05f,5.6f,MistGold,Surface.Fracture,1),hit,.7f,.3f);GraveDust(f,seat+x*.8f,hit,.9f,MistGold);GraveDust(f,seat-x*.8f,hit,.9f,MistGold);TurfKick(f,seat,hit,12,2.0f);HcLamp(f.Hub("Idol lamp",seat+fh*1.6f+SZ),c,MistGold,5,.7f,hit-.02f,1.7f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var off=(foot-seat).Normalized();
            for(int j=0;j<5;j++){int jj=j;var from=seat+SZ*.4f+off*.4f;float land=hit+.03f+.02f*j;var to=chest+SZ*(.35f*(j-2)*.6f)-off*.3f+x*(.1f*(j%3-1));var fall=foot+off*(.5f+.22f*j)+x*(.25f*(j%3-1));
                Flesh(f,null,"Clod",()=>Of("troop hump",TurfHump,new(-1.16f,-1.16f,-.2f),new(1.16f,1.16f,.7f),.0385f),earth,hit-.03f,1.7f,t=>{float u=Math.Clamp((t-hit+.03f)/(land-hit+.03f),0,1),z=Math.Clamp((t-land)/.26f,0,1);var p=t<land?from.Lerp(to,u):to.Lerp(fall with{Z=.1f},z)+SZ*(.35f*Crest(z));return Put(p,new Basis((x+SZ*.4f*(jj%2)).Normalized(),(t<land+.26f?t:land+.26f)*14+jj),.2f+.05f*(jj%3));},.01f,.2f);}
            HcBurst(c,HcWorld(m),hit+.03f,4.2f,8);Pop(f.Light("Clods land",chest+face*.5f,2.6f,MistPale,Surface.Starburst,.95f),hit+.02f,.17f);Stagger(c,m,hit+.03f,off,.26f,.32f,.6f);
            if(!s.Resisted){var lip=seat+SZ*.75f+fh*1.0f;var to=HcCrown(c,m)+SZ*.2f;foreach(int w in new[]{-1,1})InkStroke(f,"Rude noise",t=>{float u=Math.Clamp((t-1.24f)/.16f,0,1);return lip.Lerp(to,u)+SZ*(.6f*Crest(u)+.1f*MathF.Sin(u*24+w));},t=>(Math.Clamp(t-.09f,1.24f,1.396f),Math.Clamp(t,1.244f,1.4f)),face,SZ,.07f,.14f,1.24f,1.54f,(new("ffe0c8"),new("ff7a6a"),new("5a1820")));}
        }
        return 0;
    }

    // ── Chest Beat · the frog chorus ─────────────────────────────────────────
    static float TreeFrog(Vector3 p)
    {
        // Sitting, looking along +X.
        float d=Chain(p,.12f,(new(-.44f,0,-.14f),.26f),(new(.02f,0,.08f),.36f),(new(.44f,0,.2f),.27f));d=Join(d,Egg(p,new(.66f,0,.22f),new(.25f,.32f,.15f)),.08f);d=Bite(d,Slab(p,new(.8f,0,.17f),new(.3f,.42f,.014f),.01f),.01f);
        foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.48f,.25f*k,.45f),new(.17f,.15f,.16f)),.03f);d=Bite(d,Egg(p,new(.9f,.08f*k,.28f),new(.03f,.02f,.02f)),.008f);
            d=Join(d,Chain(p,.04f,(new(-.36f,.26f*k,-.1f),.17f),(new(.1f,.6f*k,.04f),.13f),(new(-.38f,.6f*k,-.32f),.085f),(new(.06f,.72f*k,-.44f),.06f)),.05f);foreach(int j in new[]{-1,0,1}){var tip=new Vector3(.32f-.05f*j*j,.72f*k+.17f*j,-.46f);d=Join(d,Rod(p,new(.05f,.72f*k,-.44f),tip,.04f,.028f),.02f);d=Join(d,Egg(p,tip,new(.07f,.07f,.04f)),.01f);}
            d=Join(d,Chain(p,.04f,(new(.32f,.3f*k,.02f),.12f),(new(.4f,.5f*k,-.16f),.08f),(new(.52f,.4f*k,-.43f),.06f)),.05f);foreach(int j in new[]{-1,0,1}){var tip=new Vector3(.74f-.04f*j*j,.4f*k+.15f*j,-.47f);d=Join(d,Rod(p,new(.52f,.4f*k,-.44f),tip,.035f,.026f),.02f);d=Join(d,Egg(p,tip,new(.06f,.06f,.036f)),.01f);}}
        return d+.006f*MathF.Sin(p.X*31)*MathF.Sin(p.Y*29+p.Z*11);
    }
    static Color FrogPaint(Vector3 p)
    {
        foreach(int k in new[]{-1,1}){var e=p-new Vector3(.48f,.25f*k,.45f);if((e/new Vector3(.17f,.15f,.16f)).Length()<1.12f&&e.Dot(new(.6f,.5f*k,.35f))>.06f)return MathF.Abs(e.Z-.03f)<.03f?new(0,0,1):new(1,.4f,0);}
        float back=MathF.Sin(MathF.Abs(p.Y)*17+p.X*2.4f);bool limb=MathF.Abs(p.Y)>.42f;return new(p.Z>.02f&&!limb&&back>.72f?.45f:0,limb&&MathF.Sin(p.X*16+p.Z*13)>.25f||p.Z>.0f&&!limb&&back>.45f?.95f:0,p.Z<-.2f&&!limb?.5f:0);
    }
    static float FrogThroat(Vector3 p){float a=MathF.Atan2(p.Y,p.X);return Egg(p,default,new(.32f,.4f,.33f))+.02f*MathF.Sin(a*15)*Math.Clamp(1-MathF.Abs(p.Z)*2.6f,0,1)+.008f*MathF.Sin(p.Z*46);}
    void Frog(Sculpt f,RotSkin hide,RotSkin skin,float from,float until,Func<float,Transform3D> pose,Func<float,float> puff)
    {
        Flesh(f,null,"Tree frog",()=>Of("troop frog",TreeFrog,new(-.82f,-1.02f,-.56f),new(1.0f,1.02f,.7f),.0285f,FrogPaint),hide,from,until,t=>{var o=pose(t);return new(o.Basis*Basis.FromScale(new Vector3(1+.03f*puff(t),1+.08f*puff(t),1+.05f*puff(t))),o.Origin);},.04f,.14f,(q,t)=>q.SetShaderParameter("ember",.35f+.5f*puff(t)));
        Flesh(f,null,"Frog's throat",()=>Of("troop throat",FrogThroat,new(-.42f,-.5f,-.42f),new(.42f,.5f,.42f),.0225f,p=>{float a=MathF.Atan2(p.Y,p.X);return new(MathF.Sin(a*15)<-.35f?.75f:.1f,MathF.Sin(a*15)>.2f?.6f:0,p.Z>.2f?.5f:0);}),skin,from,until,t=>{var o=pose(t);float g=puff(t);return new(o.Basis*Basis.FromScale(new Vector3(.35f+.85f*g,.6f+.6f*g,.45f+.75f*g)),o*new Vector3(.56f+.2f*g,0,.0f-.04f*g));},.04f,.14f,(q,t)=>q.SetShaderParameter("ember",.15f+.95f*puff(t)));
    }
    float FrogChorus(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;float[] call=[.34f,.68f,hit];
        var f=WakeRoom(c,2.04f);var s=TroopStudy!;int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var hide=Misted(MistFrog,MistGold,new("ffe08a"),.35f,1.2f,.22f);var skin=Misted(new("7a5aa8"),new("c8a8d8"),new("ffd27a"),.35f,1.2f,.16f);
        var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*3.1f;
        // Drawn in slowly, let go all at once.
        float Puff(float t,float[] beats){float v=0;foreach(float b in beats)v=MathF.Max(v,t<b?MathF.Pow(Ease(t,b-.24f,b),2)*(b==hit?1.15f:.8f):(b==hit?1.15f:.8f)*(1-Ease(t,b+.02f,b+.16f)));return v;}
        var look=(fh+foes*.15f).Normalized();const float big=1.18f;Vector3 At(float t)=>seat+SZ*(.5f*big-1.9f*(1-Ease(t,.03f,.2f))-1.9f*Ease(t,1.72f,1.92f)+.12f*Tug(t,hit,.3f));
        Frog(f,hide,skin,.03f,1.94f,t=>Put(At(t),Stand(look,SZ)*new Basis(SY,-.16f*Puff(t,call)),big),t=>Puff(t,call));
        // What it sits on: a mossy step of the old temple.
        var step=Misted(MistStone,MistMoss,MistGold,.3f,2f,.08f);Flesh(f,null,"Temple step",()=>Of("troop step",p=>{float d=Slab(p,default,new(1.0f,1.05f,.2f),.05f);d=Bite(d,Slab(p,new(1.0f,0,0),new(.05f,.8f,.09f),.02f),.015f);for(int j=-2;j<3;j++)d=Join(d,Hoop(p,new(.97f,.32f*j,0),SX,.06f,.024f),.01f);return d+.014f*MathF.Sin(p.X*9+1)*MathF.Sin(p.Y*8);},new(-1.1f,-1.16f,-.3f),new(1.12f,1.16f,.3f),.0365f,p=>new(p.X>.93f&&MathF.Abs(p.Z)<.09f?.5f:0,p.Z>.12f&&MathF.Sin(p.X*5+p.Y*3)*MathF.Sin(p.Y*6)>.15f?.9f:0,0)),step,.03f,1.94f,t=>Put((At(t)with{Z=0})+SZ*(.06f-.8f*(1-Ease(t,.03f,.18f))-.8f*Ease(t,1.74f,1.92f)),Stand(look,SZ),1.0f),.04f,.12f);TurfKick(f,seat,.1f,9,1.5f);
        for(int j=0;j<3;j++){float at=call[j];bool last=j==2;var throat=seat+SZ*.55f+look*.95f;Pop(f.Light("Frog calls",throat+face*.5f,last?3.6f:2.3f,new("ffe9b0"),Surface.Starburst,.9f),at-.005f,.16f);Brief(f.Floor("Call ring",seat+SZ*.07f,last?8.5f:4.6f,new("ffd27a"),Surface.Wave,1),at,.42f,.12f);
            // The call itself: curls of warm air that go out over the friends.
            for(int m0=0;m0<c.Marks.Length;m0++){var to=HcChest(c,c.Marks[m0])+SZ*.2f;for(int w=-1;w<2;w++){int ww=w;float a0=at,span=last?.12f:.2f;if(last)continue;InkStroke(f,"Frog's call",t=>{float u=Math.Clamp((t-a0)/span,0,1);return throat.Lerp(to,u)+SZ*(.7f*Crest(u)+.13f*ww*Crest(u))+x*(.09f*MathF.Sin(u*16+ww));},t=>(Math.Clamp(t-.08f,a0,a0+span-.004f),Math.Clamp(t,a0+.004f,a0+span)),face,SZ,.06f,.14f,a0,a0+span+.14f,(MistPale,MistGold,new("4a3270")));}}}
        HcLamp(f.Hub("Chorus lamp",seat+fh+SZ),c,new("ffd27a"),5,.6f,.3f,1.5f);
        for(int j=0;j<c.Marks.Length;j++){
            int jj=j,m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);float go=.46f+.05f*j,land=go+.36f;var spot=foot+foes*.95f+fh*.35f+x*(j%2==0?.35f:-.2f);var back=seat+SZ*1.35f-look*.2f;var turn=((spot-seat)with{Z=0}).Normalized();float[] own=[hit];
            // A little one jumps off its back to each friend and sings with it.
            Frog(f,hide,skin,go-.12f,1.9f-.03f*j,t=>{float u=Math.Clamp((t-go)/(land-go),0,1),a=Ease(t,go-.12f,go);var p=back.Lerp(spot+SZ*.24f,u)+SZ*(1.5f*Crest(u));float sit=Ease(t,land,land+.12f);var way=turn.Lerp((fh*.8f+foes*.5f).Normalized(),sit).Normalized();float pitch=(1-u)*-.7f+.5f*u*(1-sit);return Put(p-SZ*(.6f*Ease(t,1.76f,1.9f)),Stand(way,SZ)*new Basis(SY,u>0&&t<land?pitch:0),.5f*a);},t=>Puff(t,own));
            TurfKick(f,spot,land,3,.35f);Pop(f.Light("Song lands",chest+face*.6f,2.7f,new("ffe9b0"),Surface.Starburst,.95f),hit+.01f,.17f);Brief(f.Floor("Song ring",foot+SZ*.06f,3.2f,MistGold,Surface.Wave,.9f),hit,.36f,.1f);Heave(c,m,hit+.01f,.2f,foes,-.1f,.1f,.45f);
        }
        return 0;
    }

    // ── Pounding Fists · war paint ───────────────────────────────────────────
    static float PaintMortar(Vector3 p)
    {
        // A stone bowl on three feet with a cut band and two ears for lifting.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float d=MathF.Max(Egg(p,new(0,0,.1f),new(.82f,.82f,.68f)),p.Z-.36f);d=Join(d,Hoop(p,new(0,0,.34f),SZ,.75f,.075f),.03f);float w=MathF.Abs(Frac(a/MathF.Tau*12)-.5f)*.28f;d=Bite(d,MathF.Max(MathF.Abs(p.Z-.02f-w+.07f)-.022f,MathF.Abs(r-.82f)-.06f),.012f);foreach(float z in new[]{.16f,-.14f})d=Join(d,Hoop(p,new(0,0,z),SZ,z>0?.815f:.765f,.026f),.01f);
        for(int j=0;j<3;j++){var o=new Vector3(MathF.Cos(j*2.094f+.5f),MathF.Sin(j*2.094f+.5f),0);d=Join(d,Rod(p,o*.42f-SZ*.36f,o*.58f-SZ*.74f,.16f,.1f),.05f);}foreach(int k in new[]{-1,1})d=Join(d,Hoop(p,new(0,.86f*k,.16f),SX,.12f,.05f),.03f);
        return Bite(d,Egg(p,new(0,0,.32f),new(.64f,.64f,.5f)),.03f);
    }
    static float PaintPestle(Vector3 p)
    {
        // The working end is at the origin and an ape's head is at the top, looking along +X.
        float d=Chain(p,.08f,(new(0,0,.02f),.27f),(new(0,0,.26f),.23f),(new(0,0,.6f),.17f),(new(0,0,.98f),.2f));foreach(float z in new[]{.5f,.6f,.7f,.98f})d=Join(d,Hoop(p,new(0,0,z),SZ,z>.9f?.21f:.18f,.035f),.015f);p.Z+=.12f;
        d=Join(d,Egg(p,new(-.02f,0,1.4f),new(.25f,.25f,.28f)),.05f);d=Join(d,Egg(p,new(.2f,0,1.3f),new(.16f,.17f,.14f)),.04f);d=Join(d,Chain(p,.02f,(new(.14f,-.19f,1.47f),.045f),(new(.24f,0,1.47f),.05f),(new(.14f,.19f,1.47f),.045f)),.03f);foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(.25f,.095f*k,1.41f),new(.06f,.05f,.04f)),.012f);d=Join(d,Egg(p,new(-.02f,.27f*k,1.42f),new(.05f,.07f,.09f)),.02f);d=Bite(d,Egg(p,new(.37f,.045f*k,1.35f),new(.03f,.02f,.02f)),.006f);}return Bite(d,Chain(p,.01f,(new(.3f,-.12f,1.25f),.014f),(new(.37f,0,1.23f),.018f),(new(.3f,.12f,1.25f),.014f)),.008f);
    }
    static float PaintHand(Vector3 p)
    {
        // An ape's hand pressed flat in wet paint. It lies in Y and Z and is seen along X.
        var q=new Vector3(p.X*3.2f,p.Y,p.Z);float d=Join(Egg(q,new(0,0,-.12f),new(.2f,.27f,.25f)),Egg(q,new(0,-.12f,-.28f),new(.17f,.14f,.13f)),.06f);for(int j=0;j<4;j++){float y=-.23f+.155f*j;float l=.44f+.1f*MathF.Sin((j+.6f)*.9f);var a=new Vector3(0,y,.08f);var b=new Vector3(0,y*1.55f,l);d=Join(d,Rod(q,a,b,.075f,.07f),.02f);d=Join(d,Egg(q,b,new(.13f,.085f,.1f)),.02f);}
        d=Join(d,Chain(q,.02f,(new(0,.2f,-.2f),.085f),(new(0,.4f,-.08f),.075f),(new(0,.47f,.06f),.07f)),.03f);foreach(var (y,z,l) in new[]{(-.12f,-.36f,.34f),(.05f,-.32f,.22f),(.16f,-.28f,.42f)}){d=Join(d,Rod(q,new(0,y,z),new(0,y,z-l),.04f,.026f),.02f);d=Join(d,Egg(q,new(0,y,z-l),new(.08f,.045f,.06f)),.01f);}return d*.36f;
    }
    float WarPaint(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;float[] pound=[.46f,.76f,hit];
        var f=WakeRoom(c,2.04f);var s=TroopStudy!;int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color hot=new("ff6a3a"),paint=new("b8321c"),dry=new("4a1008");var stone=Misted(MistStone,MistMoss,hot,.35f,2f,.1f);var jade=Misted(new("6a6a58"),MistMoss,MistGold,.35f,1.8f,.14f);var wet=Misted(paint,new("e0682a"),new("ffd08a"),.35f,1.2f,.25f);
        var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*2.4f+SZ*.8f;var look=(fh+foes*.1f).Normalized();
        float Sink(float t)=>-2f*(1-Ease(t,.03f,.22f))-2f*Ease(t,1.72f,1.92f);float Jolt(float t)=>pound.Sum(b=>t<b?0:MathF.Exp(-12*(t-b))*MathF.Cos((t-b)*45));
        Flesh(f,null,"Paint mortar",()=>Of("troop mortar",PaintMortar,new(-.96f,-1.12f,-.92f),new(.96f,1.12f,.5f),.0325f,p=>{float r=new Vector2(p.X,p.Y).Length();bool inside=p.Z>-.1f&&r<.66f;return new(inside?.5f:MathF.Abs(p.Z-.02f)<.1f&&PaintMortar(p*1.02f)<.002f?.7f:0,p.Z<-.3f||MathF.Sin(p.X*7+p.Y*5)>.75f?.7f:0,inside?.6f:0);}),stone,.03f,1.94f,t=>new(Stand(look,SZ)*Basis.FromScale(new Vector3(1+.04f*Jolt(t),1+.04f*Jolt(t),1-.06f*Jolt(t))*1.12f),seat+SZ*Sink(t)),.05f,.12f);
        Flesh(f,null,"Wet paint",()=>Of("troop pool",p=>{float r=new Vector2(p.X,p.Y).Length();return MathF.Max(MathF.Abs(p.Z-.03f*MathF.Sin(r*20)-.04f*MathF.Sin(p.X*6)*MathF.Sin(p.Y*7))-.06f,r-.62f)*.7f;},new(-.72f,-.72f,-.18f),new(.72f,.72f,.18f),.0285f,p=>new(MathF.Sin(new Vector2(p.X,p.Y).Length()*20)>.4f?.7f:0,MathF.Sin(p.X*9+p.Y*4)>.2f?.7f:0,0)),wet,.12f,1.9f,t=>Put(seat+SZ*(.26f+Sink(t)+.06f*Jolt(t)),new Basis(SZ,t*2.2f),1.12f),.05f,.1f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Ease(t,.4f,hit)*(1-Ease(t,1.2f,1.6f))));
        // Nobody holds the pestle. Three blows, the last from the highest.
        float Lift(float t){float v=.75f*(1-Ease(t,.05f,.24f)*.4f);if(t<pound[0])v=.55f*(1-MathF.Pow(Math.Clamp((t-.3f)/(pound[0]-.3f),0,1),2));else for(int j=0;j<3;j++){float a=pound[j],b=j<2?pound[j+1]:9;if(t>=a&&t<b)v=j==2?.12f*Tug(t,a,.4f):(j==0?.75f:1.05f)*(t<b-.09f?Ease(t,a+.02f,b-.12f):1-MathF.Pow(Math.Clamp((t-b+.09f)/.09f,0,1),2));}return v;}
        Flesh(f,null,"Pestle",()=>Of("troop pestle",PaintPestle,new(-.36f,-.42f,-.3f),new(.44f,.42f,1.76f),.0225f,p=>{bool eye=p.X>.12f&&new Vector2(MathF.Abs(p.Y)-.095f,p.Z-1.29f).Length()<.05f;return new(eye?1:p.Z<.2f?.35f:0,p.Z<.24f+.05f*MathF.Sin(MathF.Atan2(p.Y,p.X)*5)?0:MathF.Sin(p.Z*17+p.Y*8)>.7f?.7f:0,p.X>.2f&&p.Z is >1.08f and <1.15f?.8f:0);}),jade,.05f,1.92f,t=>Put(seat+SZ*(.32f+Lift(t)+Sink(t))+look*.04f,Stand(look,(SZ+x*(.12f*MathF.Sin(t*6))).Normalized())*new Basis(SZ,.5f*MathF.Sin(t*5)),1.18f),.06f,.12f,(q,t)=>q.SetShaderParameter("ember",.3f+.8f*Near(MathF.Abs(t-hit),.2f)));
        for(int j=0;j<3;j++){float at=pound[j];bool last=j==2;var lip=seat+SZ*.45f;Pop(f.Light("Pestle lands",lip+face*.6f,last?3.8f:2.3f,new("ffe2c0"),Surface.Starburst,.95f),at-.01f,.17f);Brief(f.Floor("Pounding ring",(seat with{Z=.06f}),last?8f:4.4f,hot,Surface.Wave,1),at,.42f,.12f);Spatter(f,lip,SZ,last?10:5,at,last?1.3f:.8f,hot,paint);GraveDust(f,seat with{Z=0},at,.6f,hot);}
        HcLamp(f.Hub("Paint lamp",seat+fh*1.2f+SZ*.4f),c,hot,5,.6f,.4f,1.6f);
        for(int j=0;j<c.Marks.Length;j++){
            int jj=j,m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);float land=hit+.24f+.02f*j;var from=seat+SZ*.5f;var on=chest+face*.62f+SZ*.05f;
            // A handful of it jumps out of the bowl and lands on each friend as the print of a hand.
            Vector3 Road(float t){float u=Math.Clamp((t-hit)/(land-hit),0,1);return from.Lerp(on,u)+SZ*(1.5f*Crest(u));}
            Flesh(f,null,"Flung paint",()=>Of("troop glob",p=>Join(Egg(p,default,new(.2f,.2f,.2f)),Chain(p,.05f,(new(-.1f,0,0),.15f),(new(-.45f,.04f,.03f),.07f),(new(-.75f,-.03f,0),.01f)),.06f)+.02f*MathF.Sin(p.X*17)*MathF.Sin(p.Y*15+p.Z*12),new(-.84f,-.3f,-.3f),new(.3f,.3f,.3f),.0225f,p=>new(p.X>.05f?.5f:.1f,MathF.Sin(p.X*14)>0?.7f:0,0)),wet,hit,land+.02f,t=>{var v=Road(t+.015f)-Road(t-.015f);v=v.Length()<.01f?SZ:v.Normalized();return Put(Road(t),Stand(v,MathF.Abs(v.Z)>.95f?fh:SZ),1.2f);},.01f,.02f);
            InkStroke(f,"Flung paint trail",Road,t=>(Math.Clamp(t-.13f,hit,land-.004f),Math.Clamp(t-.03f,hit+.004f,land)),face,SZ,.12f,.22f,hit,land+.2f,(new("ffd0a0"),hot,dry));
            Flesh(f,null,"Hand of paint",()=>Of("troop hand",PaintHand,new(-.13f,-.5f,-.82f),new(.13f,.64f,.72f),.0195f,p=>new(p.Z<-.4f?.2f:MathF.Sin(p.Y*31+p.Z*12)>.55f?.6f:.12f,MathF.Sin(p.Z*23+p.Y*7)>.5f?.75f:0,0)),wet,land-.01f,1.98f,t=>{float g=Ease(t,land-.01f,land+.05f);return new(Stand(face,SZ)*Basis.FromScale(new Vector3(1,jj%2==0?1:-1,1)*(.95f*(1.5f-.5f*g))),on+face*(.02f*MathF.Sin(t*9)));},.02f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+1.0f*Near(MathF.Abs(t-land),.22f)));
            Pop(f.Light("Hand lands",on+face*.4f,2.6f,new("ffe2c0"),Surface.Starburst,.95f),land-.01f,.16f);Spatter(f,on,face*.3f+SZ*.2f,5,land,.6f,hot,paint);Stagger(c,m,land,-foes,.06f,.08f,.3f);
        }
        return 0;
    }

    // ── Double Fist · the temple ball ────────────────────────────────────────
    static float TempleBall(Vector3 p)
    {
        // A cut stone ball. A band runs round it, X is the axle, and each half carries faces.
        float r=p.Length();float d=r-1;float a=MathF.Atan2(p.Z,p.Y);float w=MathF.Sqrt(p.Y*p.Y+p.Z*p.Z);
        d=Join(d,MathF.Max(MathF.Abs(r-1.02f)-.05f,MathF.Abs(p.X)-.2f),.02f);float q=(Frac(a/MathF.Tau*10)-.5f)*MathF.Tau/10*w;d=Bite(d,MathF.Max(MathF.Max(MathF.Abs(q)-.13f,MathF.Abs(p.X)-.1f),-(r-1.02f)),.012f);
        for(int j=0;j<4;j++){float b=j*MathF.PI/2+.4f;var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));foreach(int k in new[]{-1,1}){var n=(o+SX*(.62f*k)).Normalized();var t=n.Cross(o).Normalized();var u=t.Cross(n);foreach(int e in new[]{-1,1}){d=Bite(d,Egg(p,n*1.0f+t*(.13f*e)+u*.08f,Vector3.One*.075f),.015f);}d=Join(d,Rod(p,n*.98f-t*.24f+u*.19f,n*.98f+t*.24f+u*.19f,.05f,.05f),.02f);d=Join(d,Egg(p,n*.99f-u*.1f,new(.13f,.13f,.13f)),.03f);d=Bite(d,Rod(p,n*1.09f-t*.12f-u*.16f,n*1.09f+t*.12f-u*.16f,.022f,.022f),.01f);}}
        foreach(int k in new[]{-1,1}){d=Bite(d,Hoop(p,new(.9f*k,0,0),SX,.3f,.035f),.012f);d=Bite(d,Egg(p,new(1.0f*k,0,0),new(.1f,.14f,.14f)),.02f);}return d+.008f*MathF.Sin(p.X*19)*MathF.Sin(p.Y*17+p.Z*13);
    }
    static float TempleRamp(Vector3 p)
    {
        // Steps up on the left and a worn channel down to the right, along +X. The base is at Z = 0.
        float h=1.25f*(1-Ease(p.X,-.55f,1.15f))+.05f;float d=MathF.Max(MathF.Max((p.Z-h)*.72f,-p.Z-.1f),MathF.Max(MathF.Abs(p.X)-1.2f,MathF.Abs(p.Y)-.72f));d=Join(d,Slab(p,new(-1.05f,0,.72f),new(.16f,.76f,.74f),.03f),.01f);foreach(int k in new[]{-1,1}){d=Join(d,MathF.Max(MathF.Max((p.Z-h-.24f)*.72f,-p.Z-.1f),MathF.Max(MathF.Abs(p.X)-1.18f,MathF.Abs(p.Y-.68f*k)-.1f)),.012f);for(int j=0;j<4;j++)d=Bite(d,Hoop(p,new(-.8f+.42f*j,.8f*k,.3f+.2f*(3-j)*.5f-.12f),SY,.085f,.025f),.01f);}
        return d+.01f*MathF.Sin(p.X*13+p.Z*5)*MathF.Sin(p.Y*11+p.Z*7);
    }
    float RollingBall(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,turn=1.78f,again=1.96f;
        var f=WakeRoom(c,2.8f);var s=TroopStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var row=c.Marks.OrderBy(m=>HcFoot(c,m).Dot(x)).ToArray();var a0=HcFoot(c,row[0])with{Z=0};var b0=HcFoot(c,row[^1])with{Z=0};var line=row.Length>1?(b0-a0).Normalized():x;float span=(b0-a0).Length();var mid=(a0+b0)*.5f+fh*.25f;
        var stone=Misted(MistStone,MistMoss,MistGold,.35f,1.9f,.1f);const float r=.84f;float left=-span*.5f-2.5f,right=span*.5f+1.25f;
        // It waits at the top, tips over, runs through both of them, meets a stone and runs back.
        float S(float t)=>t<1.12f?left-.55f+.06f*MathF.Sin(t*30)*Near(MathF.Abs(t-1.02f),.14f):t<hit?Mathf.Lerp(left-.55f,0,MathF.Pow((t-1.12f)/(hit-1.12f),1.8f)):t<turn?right*(t-hit)/(turn-hit):t<again?right*(1-(t-turn)/(again-turn)):Mathf.Lerp(0,left+1.55f,1-MathF.Pow(1-Math.Clamp((t-again)/.42f,0,1),2));
        float High(float v)=>v>left+1.15f?0:1.25f*(1-Ease(v-left,-.55f,1.15f));Vector3 At(float t){float v=S(t);return mid+line*v+SZ*(r+High(v)+.1f*MathF.Abs(MathF.Sin(v*2.2f))*(t>1.3f&&t<2.3f?1:0)-3f*(1-Ease(t,.3f,.62f))-2.2f*Ease(t,2.4f,2.66f));}
        var axle=SZ.Cross(line).Normalized();var rest=Stand(axle,SZ);
        Flesh(f,null,"Temple ball",()=>Of("troop ball",TempleBall,Vector3.One*-1.2f,Vector3.One*1.2f,.0385f,p=>{bool cut=TempleBall(p*1.03f)<.006f;return new(cut?.8f:0,MathF.Sin(p.X*4+p.Y*3)*MathF.Sin(p.Z*4)>.35f?.75f:0,cut?.5f:0);}),stone,.3f,2.68f,t=>Put(At(t),new Basis(axle,S(t)/r)*rest,r),.05f,.12f,(q,t)=>q.SetShaderParameter("ember",.15f+.75f*Ease(t,.9f,1.3f)*(1-Ease(t,2.1f,2.5f))));
        Flesh(f,null,"Temple ramp",()=>Of("troop ramp",TempleRamp,new(-1.32f,-.9f,-.2f),new(1.28f,.9f,1.6f),.0365f,p=>new(MathF.Abs(p.Y)>.76f&&TempleRamp(p*1.02f)<.002f?.55f:0,p.Z>.2f&&MathF.Sin(p.X*5+p.Y*6)*MathF.Sin(p.Y*4-p.X*7)>.35f?.8f:0,0)),stone,.1f,2.68f,t=>Put(mid+line*left-SZ*(1.9f*(1-Ease(t,.1f,.42f))+1.9f*Ease(t,2.4f,2.66f)),Stand(line,SZ),1.0f),.04f,.12f);
        var stop=mid+line*(right+r+.22f);Flesh(f,null,"Stop stone",()=>Of("troop stop",p=>{float d=Slab(p,new(0,0,.55f),new(.2f,.52f,.62f),.07f);d=Join(d,Slab(p,new(.02f,0,1.2f),new(.16f,.36f,.1f),.04f),.02f);d=Bite(d,Egg(p,new(-.3f,0,.62f),new(.17f,.32f,.32f)),.03f);d=Join(d,Hoop(p,new(-.19f,0,.62f),SX,.36f,.035f),.012f);return d+.01f*MathF.Sin(p.Y*12)*MathF.Sin(p.Z*10);},new(-.34f,-.62f,-.16f),new(.3f,.62f,1.4f),.0265f,p=>new(p.X<-.1f&&MathF.Abs(new Vector2(p.Y,p.Z-.62f).Length()-.36f)<.04f?.6f:0,p.Z>1.0f||p.Z<.1f?.9f:0,0)),stone,.7f,2.68f,t=>Put(stop-SZ*(1.6f*(1-Ease(t,.7f,.94f))+1.6f*Ease(t,2.4f,2.66f)),Stand(line,SZ)*new Basis(SY,.2f*Tug(t,turn,.3f)),1.05f),.04f,.12f);
        TurfKick(f,mid+line*left,.2f,8,1.4f);TurfKick(f,stop,.76f,6,.8f);Pop(f.Light("Ball tips",mid+line*(left-.4f)+SZ*2.1f+face*.9f,2.0f,MistPale,Surface.Starburst,.9f),1.08f,.16f);
        foreach(int k in new[]{-1,1})foreach(var (from,to) in new[]{(1.24f,turn),(turn+.004f,2.3f)})InkStroke(f,"Ball's track",t=>(At(t)with{Z=.07f})+axle*(.3f*k),t=>(Math.Clamp(t-.3f,from,to-.004f),Math.Clamp(t,from+.004f,to)),SZ,axle,.12f,.3f,from,to+.3f,MistInk);
        for(int j=0;j<9;j++){float at=1.26f+.115f*j;GraveDust(f,At(at)with{Z=.02f},at,.4f,MistPulp);}
        Pop(f.Light("Ball turns",stop-line*.3f+SZ*.7f+face*.5f,3.0f,MistPale,Surface.Starburst,.95f),turn-.01f,.16f);Slivers(f,stop+SZ*.7f,-line,1.0f,7,MistStone.Lightened(.2f),turn,.12f);HcLamp(f.Hub("Ball lamp",mid+fh*1.3f+SZ),c,MistGold,5,.7f,1.5f,2.2f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);float v=(foot-mid).Dot(line);
            // The moment the ball is at this one, each way.
            float t1=hit+.012f*MathF.Sign(v),t2=again-.012f*MathF.Sign(v);if(v<-.2f){float want=MathF.Pow(Math.Clamp((v-left+.55f)/(-left+.55f),0,1),1/1.8f);t1=1.12f+want*(hit-1.12f);t2=again+.05f;}else if(v>.2f){t1=hit+(turn-hit)*v/right*.6f;t2=turn+(again-turn)*(1-v/right);}
            foreach(var (at,dir,n) in new[]{(t1,line,0),(t2,-line,1)}){Pop(f.Light("Ball strikes",chest-SZ*.2f+face*.6f,n==0?3.2f:3.6f,MistPale,Surface.Starburst,1),at-.01f,.17f);HcBurst(c,HcWorld(m),at,n==0?4.2f:4.8f,8);Slivers(f,foot+SZ*.5f,dir,1.2f,6,MistStone.Lightened(.2f),at,.11f);Heave(c,m,at,n==0?.42f:.55f,dir,n==0?.34f:.42f,.1f,n==0?.26f:.5f);}
        }
        return 0;
    }

    // ── Chest Drum · the hollow log ──────────────────────────────────────────
    static float HollowLog(Vector3 p)
    {
        // A drum cut from a whole trunk. It lies along X and calls out of the lips at +X.
        float r=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float bark=.026f*MathF.Sin(a*9+1.2f*MathF.Sin(p.X*3))+.014f*MathF.Sin(a*21+p.X*8);float d=MathF.Max(r-.5f-bark,MathF.Abs(p.X)-1.12f);
        d=Join(d,Hoop(p,new(1.1f,0,0),SX,.47f,.13f),.05f);d=Join(d,Hoop(p,new(-1.08f,0,0),SX,.42f,.09f),.04f);foreach(float x in new[]{-.62f,-.5f,.6f,.72f})d=Join(d,Hoop(p,new(x,0,0),SX,.53f,.036f),.012f);
        d=Join(d,Chain(p,.05f,(new(-.2f,.4f,.3f),.16f),(new(-.3f,.62f,.52f),.11f),(new(-.32f,.7f,.72f),.09f)),.06f);d=Bite(d,Egg(p,new(-.33f,.72f,.82f),new(.06f,.06f,.1f)),.02f);
        // Eyes over the mouth, and the long slit on top that a drum speaks through.
        foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.94f,.27f*k,.5f),new(.13f,.15f,.13f)),.03f);d=Bite(d,Hoop(p,new(1.05f,.27f*k,.52f),SX,.06f,.02f),.008f);}
        d=Bite(d,Rod(p,new(-.82f,0,0),new(1.5f,0,0),.34f,.37f),.03f);d=Bite(d,Slab(p,new(.02f,0,.5f),new(.38f,.045f,.24f),.02f),.015f);foreach(float x in new[]{-.36f,.4f})d=Bite(d,Slab(p,new(x,0,.5f),new(.07f,.16f,.24f),.03f),.015f);
        for(int j=0;j<4;j++){float b=-.5f-.3f*j;d=Join(d,Egg(p,new(-.75f+.13f*j,.53f*MathF.Cos(b),.53f*MathF.Sin(b)+.05f),new(.15f,.16f,.045f)),.012f);}return d;
    }
    static float LogBeater(Vector3 p)
    {
        // Held at the origin. A river stone lashed in a split stick at +X.
        float d=Chain(p,.02f,(new(-.4f,0,0),.055f),(new(.2f,.02f,0),.045f),(new(.82f,0,0),.055f));d=Join(d,Egg(p,new(1.02f,0,0),new(.2f,.2f,.26f)),.02f);foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.02f,(new(.74f,0,0),.045f),(new(.98f,.21f*k,0),.045f),(new(1.24f,.05f*k,0),.03f)),.02f);foreach(float x in new[]{.66f,.73f,.8f})d=Join(d,Hoop(p,new(x,0,0),SX,.07f,.03f),.01f);return Join(d,Hoop(p,new(-.36f,0,0),SX,.055f,.035f),.012f);
    }
    static float LeafWreath(Vector3 p)
    {
        // Broad leaves laid over each other in a ring round X. They stream back.
        float a=MathF.Atan2(p.Z,p.Y);float step=MathF.Tau/11;float d=1e9f;for(int j=-1;j<2;j++){float b=step*(MathF.Round(a/step)+j);var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));var t=SX.Cross(o);var way=(t*.72f-SX*.52f+o*.42f).Normalized();var q=p-o*.72f;float u=Math.Clamp(q.Dot(way),-.12f,.62f);var s=(o-way*o.Dot(way)).Normalized();var n=way.Cross(s);float w=.19f*MathF.Pow(MathF.Max(0,MathF.Sin(MathF.PI*Math.Clamp((u+.12f)/.74f,0,1))),.7f);var e=q-way*u;float cup=e.Dot(n)-.25f*e.Dot(s)*e.Dot(s);d=MathF.Min(d,Join(MathF.Max(MathF.Abs(cup)-.026f,MathF.Abs(e.Dot(s))-w)*.7f,(e-n*.01f).Length()-.026f,.02f));}
        return Join(d,Hoop(p,default,SX,.72f,.05f),.02f);
    }
    float LogDrum(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;float[] beat=[.56f,.94f,1.32f];
        var f=WakeRoom(c,2.8f);var s=TroopStudy!;int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,self)with{Z=0};var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var way=(mid-home).Normalized();
        var wood=Misted(MistBark,MistMoss,MistGold,.35f,2.4f,.06f);var leaf=Misted(new("7a3a1c"),new("c88a34"),new("ffe08a"),.3f,1.4f,.1f);var tool=Misted(MistRope,MistStone,MistGold,.3f,1.8f,.1f);
        var seat=home+way*2.5f+SZ*1.02f;float Ring(float t)=>beat.Sum(b=>t<b?0:MathF.Exp(-10*(t-b))*MathF.Cos((t-b)*42));float Low(float t)=>-2.2f*(1-Ease(t,.05f,.36f))-2.2f*Ease(t,2.4f,2.66f);
        var set=Stand(way+SZ*.12f,SZ);Vector3 At(float t)=>seat+SZ*Low(t)-way*(.3f*Tug(t,beat[2],.4f));
        Flesh(f,null,"Hollow log",()=>Of("troop log",HollowLog,new(-1.28f,-.74f,-.74f),new(1.34f,.92f,.98f),.0325f,p=>{float r=new Vector2(p.Y,p.Z).Length();bool inside=r<.4f&&p.X>-.9f;bool slit=p.Z>.3f&&MathF.Abs(p.Y)<.17f&&MathF.Abs(p.X)<.5f&&HollowLog(p*1.03f)<.01f;bool eye=p.X>.98f&&new Vector2(MathF.Abs(p.Y)-.27f,p.Z-.52f).Length()<.085f;return new(inside?.85f:slit||eye?.9f:0,!inside&&p.Z>.2f&&MathF.Sin(p.X*5+p.Y*4)*MathF.Sin(p.X*3-p.Y*9)>.05f?.85f:0,inside?.2f:0);}),wood,.05f,2.68f,t=>new(set*Basis.FromScale(new Vector3(1-.05f*Ring(t),1+.07f*Ring(t),1+.07f*Ring(t))*1.12f),At(t)),.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.2f+1.0f*beat.Max(b=>t<b?.4f*Ease(t,b-.2f,b):MathF.Exp(-7*(t-b)))));
        foreach(float u in new[]{-.7f,.66f})foreach(int k in new[]{-1,1}){var foot=home+way*(2.5f+u)+way.Cross(SZ)*(.62f*k);HcGrow(f.Limb("Forked rest",foot,foot-way.Cross(SZ)*(1.05f*k)+SZ*.98f,.13f,MistBark,Surface.Bark),.12f,.26f,2.5f,.2f);TurfKick(f,foot,.14f,3,.4f);}
        // One beater, three blows on top of the log.
        float Lift(float t){float v=1.05f;for(int j=0;j<3;j++){float a=j==0?.2f:beat[j-1],b=beat[j];if(t>=a&&t<b)v=(j==2?1.45f:1.05f)*(t<b-.1f?Ease(t,a+.02f,b-.12f):1-MathF.Pow(Math.Clamp((t-b+.1f)/.1f,0,1),2));}if(t>=beat[2])v=.8f*Ease(t,beat[2]+.03f,beat[2]+.35f);return v;}
        var side=way.Cross(SZ);if(side.Dot(face)<0)side=-side;Flesh(f,null,"Log beater",()=>Of("troop beater",LogBeater,new(-.52f,-.32f,-.34f),new(1.36f,.32f,.34f),.0215f,p=>new(p.X>.84f&&MathF.Sin(p.Z*20)>.6f?.6f:0,p.X>.8f?.95f:0,0)),tool,.2f,2.3f,t=>{var grip=At(t)+side*.95f-way*.25f+SZ*(.75f+.35f*Lift(t));var tip=(At(t)+SZ*.66f-way*.02f-grip).Normalized();float a=.95f*Lift(t);var up=(SZ-tip*tip.Z).Normalized();return Put(grip,Stand(tip*MathF.Cos(a)+up*MathF.Sin(a),up*MathF.Cos(a)-tip*MathF.Sin(a)),1.0f);},.08f,.2f);
        for(int j=0;j<3;j++){float at=beat[j];bool last=j==2;var top=seat+SZ*.62f;Pop(f.Light("Log is struck",top+face*.5f,last?3.4f:2.2f,MistPale,Surface.Starburst,.95f),at-.01f,.17f);Brief(f.Floor("Log ring",seat with{Z=.06f},last?6.4f:4f,MistGold,Surface.Wave,.9f),at,.4f,.12f);GraveDust(f,seat with{Z=0},at,.5f,MistPulp);if(!last)InkStroke(f,"Log clears its throat",t=>{float u=Math.Clamp((t-at)/.2f,0,1);return seat+way*(1.3f+1.1f*u)+SZ*(.12f+.3f*u+.1f*MathF.Sin(u*18));},t=>(Math.Clamp(t-.09f,at,at+.196f),Math.Clamp(t,at+.004f,at+.2f)),face,SZ,.11f,.2f,at,at+.34f,(MistPale,new("cfe07a"),new("3a4a18")));}
        // The third one goes out of the mouth as a wreath of leaves for each foe.
        var mouth=seat+way*1.35f+SZ*.16f;Pop(f.Light("Log calls",mouth+face*.4f,3.8f,new("f4ffd0"),Surface.Starburst,1),beat[2]+.01f,.18f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var go=(chest-mouth).Normalized();Vector3 Road(float t)=>mouth.Lerp(chest,MathF.Pow(Math.Clamp((t-beat[2])/(hit-beat[2]),0,1),.9f));
            Flesh(f,null,"Leaf wreath",()=>Of("troop wreath",LeafWreath,new(-.56f,-1.2f,-1.2f),new(.2f,1.2f,1.2f),.0315f,p=>new(LeafWreath(p)<-.012f?.5f:.12f,MathF.Sin(MathF.Atan2(p.Z,p.Y)*11+p.X*9)>.1f?.8f:0,new Vector2(p.Y,p.Z).Length()<.7f?.35f:0)),leaf,beat[2],hit+.2f,t=>{float u=Math.Clamp((t-beat[2])/(hit-beat[2]),0,1),z=Ease(t,hit,hit+.2f);return Put(Road(t),Stand(go,SZ)*new Basis(SX,t*9),(.42f+.62f*u)*(1+.5f*z));},.02f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.6f*Near(MathF.Abs(t-hit),.12f)));
            for(int k=0;k<4;k++){int kk=k;Fume(f,null,"Canopy dust",LowBank,(new("4a4a26"),new("b8b070"),new("eaffb0")),.6f,beat[2]+.02f*k,hit+.5f,t=>{var p=Road(t-.03f*kk);return Put(p-SZ*(.5f*Ease(t,hit,hit+.4f))+x*(.2f*(kk-1.5f)),new Basis(SZ,kk+t*4),.55f+.5f*Ease(t,beat[2],hit+.3f));});}
            foreach(int w in new[]{-1,0,1})InkStroke(f,"Call's road",t=>Road(t)+x*(.42f*w*MathF.Cos(t*22))+SZ*(.42f*MathF.Sin(t*22+w*2.1f)),t=>(Math.Clamp(t-.11f,beat[2],hit-.004f),Math.Clamp(t-.02f,beat[2]+.004f,hit)),face,SZ,.08f,.16f,beat[2],hit+.16f,(MistPale,new("cfe07a"),new("3a4a18")));
            // It bursts and the leaves come down round him.
            for(int j=0;j<7;j++){int jj=j;var o=SX.Rotated(SZ,j*.9f+.3f);float land=hit+.34f+.05f*(j%4);var down=foot+o*(.7f+.24f*(j%3));Flesh(f,null,"Loose leaf",()=>Of("troop leaf",p=>{float u=Math.Clamp(p.X,-.4f,.4f);float w=.17f*MathF.Pow(MathF.Max(0,MathF.Cos(u*3.7f)),.7f);return Join(MathF.Max(MathF.Abs(p.Z-.5f*p.Y*p.Y+.12f*p.X*p.X)-.02f,MathF.Max(MathF.Abs(p.Y)-w,MathF.Abs(p.X)-.42f))*.7f,Rod(p,new(-.56f,0,-.02f),new(.36f,0,-.01f),.024f,.012f),.02f);},new(-.64f,-.24f,-.1f),new(.5f,.24f,.1f),.0165f,p=>new(MathF.Abs(p.Y)<.02f?.4f:0,MathF.Sin(MathF.Abs(p.Y)*38-p.X*16)>.3f?.6f:0,0)),leaf,hit,2.6f-.03f*j,t=>{float u=Math.Clamp((t-hit)/(land-hit),0,1);var p=chest.Lerp(down with{Z=.09f},u)+SZ*(1.0f*Crest(u))+x*(.18f*MathF.Sin(u*12+jj)*(1-u));return Put(p,new Basis(SZ,jj*1.3f+3*u)*new Basis(SX,(1-u)*(7+jj)),.8f+.15f*(jj%3));},.01f,.18f);}
            HcBurst(c,HcWorld(m),hit,4.4f,8);Pop(f.Light("Call lands",chest+face*.6f,3.1f,new("f4ffd0"),Surface.Starburst,1),hit-.01f,.18f);Stagger(c,m,hit,way,.32f,.34f,.7f);
        }
        HcLamp(f.Hub("Log lamp",mouth+fh*.6f),c,MistGold,5,.7f,.5f,1.9f);
        // Awakened, a wreath goes back to the weakest friend and becomes a shield for one turn.
        if(s.Improved&&!s.Resisted){int weak=s.Other;var a=mid+SZ*1.6f;var b=HcChest(c,weak);Flesh(f,null,"Leaf wreath",()=>Of("troop wreath",LeafWreath,new(-.56f,-1.2f,-1.2f),new(.2f,1.2f,1.2f),.0315f),leaf,1.9f,2.74f,t=>{float u=Ease(t,1.9f,2.16f);return Put(a.Lerp(b,u)+SZ*(1.2f*Crest(u)),Stand(face,SZ)*new Basis(SX,t*4),.4f+.6f*u);},.04f,.16f,(q,t)=>q.SetShaderParameter("ember",.3f+.8f*Near(MathF.Abs(t-2.16f),.2f)));Pop(f.Light("Wreath shields",b+face*.7f,2.6f,WhiteEdge,Surface.Starburst,.95f),2.15f,.18f);WardShell(f,c,weak,AquaEdge,2.17f,2.68f);}
        return 0;
    }

    // ── Under the Canopy · the night nest ────────────────────────────────────
    static float NestRing(Vector3 p)
    {
        // Six long boughs plaited into one ring round Z, with the ends sticking out.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float d=1e9f;for(int j=0;j<6;j++){float b=a*4+j*MathF.Tau/6*1.0f,b2=a*(j%2==0?1:-1)+j*1.05f;float rr=1+.1f*MathF.Cos(b*(j%2==0?1:-1)+j)+.02f*MathF.Sin(a*13+j),zz=.13f*MathF.Sin(b+b2);d=Join(d,new Vector2(r-rr,p.Z-zz).Length()-(.058f+.012f*MathF.Sin(a*7+j*2)),.012f);}
        d*=.72f;for(int j=0;j<9;j++){float b=j*.698f+.2f;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);var t=new Vector3(-o.Y,o.X,0)*(j%2==0?1:-1);d=Join(d,Rod(p,o*1.04f,o*(1.24f+.05f*(j%3))+t*.3f+SZ*(.16f*((j%3)-1)+.06f),.05f,.014f),.02f);}return d;
    }
    static float NestLeaf(Vector3 p)
    {
        // Grows up Z from the origin and bends over towards -X. A thick rib, a cupped blade, torn edges.
        float u=Math.Clamp(p.Z/1.95f,0,1);float bend=-.95f*u*u;float w=.44f*MathF.Pow(MathF.Max(0,MathF.Sin(MathF.PI*MathF.Pow(Math.Clamp((u-.08f)/.92f,0,1),.8f))),.6f);float tear=MathF.Pow(MathF.Abs(MathF.Sin(p.Z*8.5f+MathF.Abs(p.Y)*4)),14)*.3f;float d=MathF.Max(MathF.Max(MathF.Abs(p.X-bend-.35f*p.Y*p.Y-.02f*MathF.Sin(p.Z*17+MathF.Abs(p.Y)*9))-.026f,MathF.Abs(p.Y)-w*(1-tear*Math.Clamp(MathF.Abs(p.Y)*4,0,1))),MathF.Max(-p.Z,p.Z-1.95f));
        return Join(d,MathF.Max(new Vector2(p.X-bend+.02f,p.Y).Length()-.06f*(1.15f-u),MathF.Max(-p.Z-.02f,p.Z-1.9f)),.03f)*.62f;
    }
    float NightNest(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;float[] land=[.62f,.88f,1.14f];
        var f=WakeRoom(c,2.8f);int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);float k0=Math.Clamp(crown.Z*.52f,.85f,1.25f);
        var twig=Misted(MistBark,new("7a6a3a"),MistGold,.35f,2.2f,.06f);var leaf=Misted(MistLeaf,new("7f9a3a"),new("e8ffa0"),.3f,1.3f,.12f);
        // Boughs run in from the silverback, wind themselves into rings and drop one on another.
        var from=HcChest(c,self)+SZ*.3f;for(int j=0;j<3;j++){int jj=j;float born=.12f+.24f*j;float at=land[j];float high=.18f+.3f*j;float wide=k0*(1.02f+.09f*j);
            foreach(int w in new[]{-1,1}){float a0=born-.06f;InkStroke(f,"Boughs come",t=>{float u=Math.Clamp((t-a0)/.24f,0,1);var o=(foot-from)with{Z=0};var ring=foot+fh.Rotated(SZ,w*(2.6f-2.4f*u))*(wide*1.1f)+SZ*(1.9f-.2f*jj);return from.Lerp(ring,Ease(u,0,1))+SZ*(1.1f*Crest(u));},t=>(Math.Clamp(t-.12f,a0,a0+.236f),Math.Clamp(t,a0+.004f,a0+.24f)),face,SZ,.09f,.18f,a0,a0+.42f,(MistPale,new("cfe07a"),new("3a4a18")));}
            Flesh(f,null,"Nest ring",()=>Of("troop nest",NestRing,new(-1.5f,-1.5f,-.34f),new(1.5f,1.5f,.42f),.0335f,p=>{float a=MathF.Atan2(p.Y,p.X);return new(MathF.Sin(a*19+p.Z*20)>.86f?.6f:0,MathF.Sin(a*4+p.Z*16)>.3f?.8f:0,new Vector2(p.X,p.Y).Length()<.94f?.5f:0);}),twig,born,2.7f,t=>{float g=Ease(t,born,born+.2f);float u=Ease(t,at-.16f,at);float give=.08f*Tug(t,at,.24f)+(jj<2?.06f*Tug(t,land[jj+1],.2f):0)+.05f*Tug(t,hit,.3f);return new(new Basis(SZ,jj*.7f+(jj%2==0?1:-1)*(1-Ease(t,born,at))*5)*Basis.FromScale(new Vector3(wide,wide,k0*(1.25f-give*2))*(.45f+.55f*g)),foot+SZ*(Mathf.Lerp(2.3f+.2f*jj,high*k0,u*u)-give*.5f));},.1f,.2f,(q,t)=>q.SetShaderParameter("ember",.15f+.7f*Near(MathF.Abs(t-at),.2f)+.6f*Near(MathF.Abs(t-hit),.25f)));
            Brief(f.Floor("Ring lands",foot+SZ*(.05f+.01f*j),3.4f+.5f*j,new("cfe07a"),Surface.Wave,.8f),at,.32f,.1f);TurfKick(f,foot+fh*.9f,at,5,.8f);Pop(f.Light("Ring lands",foot+fh*(wide)+SZ*(high+.1f)+face*.3f,1.9f,MistPale,Surface.Starburst,.8f),at-.01f,.14f);}
        // Six broad leaves stand up round the rim and fold over into a roof. The side towards us stays open.
        for(int j=0;j<6;j++){int jj=j;float a=(j-2.5f)*.86f;var o=(-fh).Rotated(SZ,a);float grow=1.02f+.045f*j;float shut=hit-.05f+.02f*Math.Abs(j-2.5f);
            Flesh(f,null,"Nest leaf",()=>Of("troop nest leaf",NestLeaf,new(-1.16f,-.54f,-.1f),new(.24f,.54f,2.04f),.0295f,p=>{float u=Math.Clamp(p.Z/1.95f,0,1);bool rib=MathF.Abs(p.Y)<.05f;return new(rib?.45f:MathF.Abs(MathF.Sin(MathF.Abs(p.Y)*16-p.Z*13))<.12f?.4f:0,rib?.9f:MathF.Sin(MathF.Abs(p.Y)*16-p.Z*13)>.35f?.55f:0,u<.12f?.5f:0);}),leaf,grow,2.7f,t=>{float g=Ease(t,grow,grow+.3f);float fold=Ease(t,grow+.2f,shut);float open=.95f*(1-fold)+.05f*MathF.Sin(t*5+jj)-.1f*Tug(t,hit,.3f);return new(new Basis(SZ.Cross(o).Normalized(),open)*Stand(o,SZ)*Basis.FromScale(new Vector3(.6f+.4f*fold,1,1)*(k0*1.0f*(.1f+.9f*g))),foot+o*(k0*1.08f)+SZ*(.75f*k0));},.05f,.2f,(q,t)=>q.SetShaderParameter("ember",.2f+.7f*Near(MathF.Abs(t-hit),.25f)));}
        Pop(f.Light("Roof shuts",crown+SZ*.4f+face*.9f,3.8f,new("f4ffd0"),Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Shelter",foot+SZ*.07f,5.4f,new("cfe07a"),Surface.Wave,1),hit,.45f,.12f);Heave(c,m,hit+.01f,.03f,fh,-.04f,.1f,.4f);HcLamp(f.Hub("Nest lamp",chest+fh*.8f),c,new("e8ffa0"),4,.7f,1.3f,2.5f);
        for(int j=0;j<6;j++){int jj=j;float at=hit+.05f*j;var glow=f.Hub("Firefly",default);HcSpan(glow,at,2.66f,.1f);glow.Animate=(q,l)=>{float t=at+l;q.Node.Position=foot+SX.Rotated(SZ,jj*1.05f+t*1.1f)*(.62f*k0)+SZ*(.8f+.16f*jj+.12f*MathF.Sin(t*5+jj*2));};HcSpan(Lit(On(f.Ovoid("Firefly",default,SZ,.075f,.1f,new("f0ff9a"),Surface.Plain),glow),1f),at,2.66f,.1f);}
        return 0;
    }

    // ── Canopy Crash · the rope bridge ───────────────────────────────────────
    static float BridgeBay(Vector3 p)
    {
        // One length of bridge along +X: three worn boards, two foot ropes, two hand ropes and the ties between.
        float d=1e9f;for(int j=0;j<3;j++){float x=.17f+.33f*j;var q=p-new Vector3(x,.03f*(j-1),.012f*(j%2));q=q.Rotated(SZ,.05f*(j-1));float b=Slab(q,default,new(.125f,.56f-.05f*(j%2),.04f),.02f)+.008f*MathF.Sin(q.Y*9+j*2)+.006f*MathF.Sin(q.X*60);if(j==1)b=Bite(b,Egg(q,new(.1f,.5f,0),new(.09f,.1f,.1f)),.02f);d=MathF.Min(d,b);}
        foreach(int k in new[]{-1,1}){float ro(float z,float g){var c=p-new Vector3(0,.46f*k,z);float r=new Vector2(c.Y,c.Z).Length(),a=MathF.Atan2(c.Z,c.Y);return MathF.Max(r-g-.012f*MathF.Sin(a*2+p.X*40),MathF.Max(-p.X-.03f,p.X-1.03f));}d=Join(d,ro(-.05f,.045f),.012f);d=Join(d,ro(.62f+.05f*MathF.Cos(p.X*MathF.Tau),.05f),.012f);foreach(float x in new[]{.17f,.83f}){d=Join(d,Rod(p,new(x,.46f*k,-.05f),new(x+.05f,.46f*k,.66f),.026f,.026f),.02f);d=Join(d,Hoop(p,new(x+.05f,.46f*k,.66f),SX,.05f,.026f),.01f);}}return d*.85f;
    }
    static float BridgePost(Vector3 p)
    {
        float a=MathF.Atan2(p.Y,p.X);float d=Rod(p,new(0,0,-.1f),new(.04f,0,2.5f),.17f,.13f)+.018f*MathF.Sin(a*7+p.Z*2)+.01f*MathF.Sin(p.Z*13+a*3);d=Join(d,Rod(p,new(-.55f,0,0),new(-.04f,0,1.35f),.1f,.08f),.04f);foreach(float z in new[]{1.72f,1.8f,1.88f,2.3f,2.38f})d=Join(d,Hoop(p,new(.03f,0,z),SZ,.16f,.04f),.012f);
        d=Join(d,Chain(p,.03f,(new(.04f,0,2.5f),.16f),(new(.1f,0,2.66f),.13f),(new(.02f,0,2.82f),.03f)),.04f);foreach(int k in new[]{-1,1})d=Bite(d,Egg(p,new(.2f,.07f*k,2.62f),new(.06f,.035f,.04f)),.01f);return d;
    }
    static float IdolBlock(Vector3 p)
    {
        // A cube of temple stone with an ape's face cut into every side.
        float d=Slab(p,default,new(.56f,.56f,.52f),.07f);foreach(var (n,t) in new[]{(SX,SY),(-SX,SY),(SY,SX),(-SY,SX)}){foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,n*.58f+t*(.2f*k)+SZ*.13f,Vector3.One*.1f),.02f);d=Join(d,Egg(p,n*.55f+t*(.2f*k)+SZ*.13f,Vector3.One*.055f),.01f);d=Bite(d,Hoop(p,n*.57f+t*(.44f*k)+SZ*.36f,n,.05f,.018f),.008f);}d=Join(d,Rod(p,n*.55f-t*.32f+SZ*.27f,n*.55f+t*.32f+SZ*.27f,.06f,.06f),.02f);d=Bite(d,Rod(p,n*.58f-t*.24f-SZ*.2f,n*.58f+t*.24f-SZ*.2f,.05f,.05f),.015f);}
        return d+.01f*MathF.Sin(p.X*14+p.Z*3)*MathF.Sin(p.Y*12+p.Z*9);
    }
    float BridgeFalls(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float snap=1.22f,hit=1.6f;const int bays=8;
        var f=WakeRoom(c,2.8f);var s=TroopStudy!;bool whole=!s.Clean;int m0=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var row=c.Marks.OrderBy(m=>HcFoot(c,m).Dot(x)).ToArray();var a0=HcFoot(c,row[0])with{Z=0};var b0=HcFoot(c,row[^1])with{Z=0};var line=row.Length>1?(b0-a0).Normalized():x;float span=(b0-a0).Length();
        var wood=Misted(new("6a5236"),new("a08a5a"),MistGold,.3f,2.4f,.05f);var post=Misted(MistBark,MistMoss,MistGold,.35f,2.2f,.06f);var stone=Misted(MistStone,MistMoss,MistGold,.35f,1.9f,.1f);
        var left=a0-line*1.55f;var right=b0+line*1.3f;float full=(right-left).Length();float high=2.75f;
        Vector3 Deck(float u)=>left.Lerp(right,u)+SZ*(high-.42f*MathF.Sin(MathF.PI*u));
        foreach(int k in new[]{-1,1}){int kk=k;var at=k<0?left:right;Flesh(f,null,"Bridge post",()=>Of("troop post",BridgePost,new(-.72f,-.28f,-.18f),new(.32f,.28f,2.94f),.0315f,p=>new(p.X>.13f&&p.Z>2.56f&&p.Z<2.7f?1:0,p.Z<.5f||MathF.Sin(p.Z*5+p.Y*9)>.7f?.8f:0,p.Z is >1.68f and <1.92f?.4f:0)),post,.06f+.1f*(k+1),2.68f,t=>Put(at-line*(kk*.1f)*-1-SZ*(3.4f*(1-Ease(t,.06f+.1f*(kk+1),.36f+.1f*(kk+1)))+3.4f*Ease(t,2.38f,2.66f)),Stand(-line*kk,SZ)*new Basis(SY,-.16f*Tug(t,snap,.3f)),1.12f),.04f,.12f);TurfKick(f,at,.1f+.1f*(k+1),6,.8f);}
        // It is laid out board by board, sways, and lets go in the middle.
        for(int j=0;j<bays;j++){
            int jj=j;float u0=(float)j/bays,u1=(float)(j+1)/bays;float born=.34f+.055f*j;float slip=snap+.035f*MathF.Abs(j-3.5f);float land=hit+.02f*(j%3)-.02f;var away=((j*7)%3-1)*fh*.45f;float roll=(j%2==0?1:-1)*(1.3f+.4f*(j%3));
            Flesh(f,null,"Bridge bay",()=>Of("troop bay",BridgeBay,new(-.1f,-.68f,-.16f),new(1.1f,.68f,.8f),.0245f,p=>new(MathF.Abs(p.Y)>.4f&&p.Z>.55f&&MathF.Sin(p.X*40+MathF.Atan2(p.Z-.62f,p.Y)*2)>.8f?.4f:0,MathF.Abs(MathF.Abs(p.Y)-.46f)<.08f&&(p.Z<-.02f||p.Z>.06f)?.95f:MathF.Sin(p.Y*31+p.X*3)>.7f?.4f:0,p.Z<-.02f&&MathF.Abs(p.Y)<.38f?.6f:0)),wood,born,2.62f-.03f*(j%4),t=>{
                float sway=.07f*MathF.Sin(t*6+jj*.5f)*Ease(t,.8f,1.0f)+(whole?.22f*Near(MathF.Abs(u0-.45f),.4f)*Ease(t,.9f,1.0f):0);var p0=Deck(u0)-SZ*sway;var p1=Deck(u1)-SZ*sway;var way=(p1-p0).Normalized();var b=Stand(way,SZ);float g=Ease(t,born,born+.12f);
                float u=Math.Clamp((t-slip)/(land-slip),0,1);var ground=(p0+away)with{Z=.16f+.1f*(jj%2)};float z=p0.Z+(ground.Z-p0.Z)*u*u;var p=p0.Lerp(ground,u)with{Z=z};float bounce=.22f*Crest((t-land)/.22f);float tilt=(jj<4?1:-1)*.75f*Crest(u*.9f);
                var spin=new Basis(SY,tilt+.12f*(jj%3-1)*u)*new Basis(SX,roll*u*(jj%3==0?1:.12f));return new(b*spin*Basis.FromScale(new Vector3(full/bays*g,.95f,1f-.55f*u)),p+SZ*(bounce+(1-g)*.3f));},.03f,.16f,(q,t)=>q.SetShaderParameter("ember",.2f+.7f*Near(MathF.Abs(t-snap),.16f)));
            if(j%2==0)GraveDust(f,(Deck(u0+.06f)+away)with{Z=0},land,.6f,MistPulp);
        }
        var broke=Deck(.5f);Pop(f.Light("Ropes part",broke+face*.6f+SZ*.3f,2.8f,MistPale,Surface.Starburst,1),snap-.01f,.16f);Slivers(f,broke,SZ*.4f,1.2f,9,MistRope.Lightened(.2f),snap,.11f);
        // Rope ends whip away to both posts.
        foreach(int k in new[]{-1,1})foreach(int e in new[]{-1,1}){var home=(k<0?left:right)+SZ*(high+.55f);var a=broke+fh*(.46f*e)+SZ*.6f;InkStroke(f,"Rope whips back",t=>{float u=Math.Clamp((t-snap)/.26f,0,1);return a.Lerp(home,u)-SZ*(.9f*Crest(u))+SZ*(.25f*MathF.Sin(u*13));},t=>(Math.Clamp(t-.12f,snap,snap+.256f),Math.Clamp(t,snap+.004f,snap+.26f)),face,SZ,.06f,.16f,snap,snap+.42f,(new("fff0cc"),MistRope,MistDark));}
        // Someone left a block of the temple on it. It falls on the chosen foe if he is still unhurt.
        var prey=HcFoot(c,m0)with{Z=0};
        if(whole){float along=Math.Clamp((prey-left).Dot(line)/full,.1f,.9f);Vector3 On0(float t)=>Deck(along)+SZ*(.55f-.22f*Ease(t,.9f,1.0f)-.07f*MathF.Sin(t*6));var strike=HcCrown(c,m0)+SZ*.35f;var end=(prey+fh*1.25f+line*.35f)with{Z=.5f};
            Flesh(f,null,"Temple block",()=>Of("troop block",IdolBlock,Vector3.One*-.7f,Vector3.One*.7f,.0265f,p=>{bool cut=IdolBlock(p*1.035f)<.006f&&MathF.Abs(p.Z)<.46f;return new(cut?.85f:0,p.Z>.46f&&MathF.Sin(p.X*9+p.Y*7)>0?.8f:0,cut?.5f:0);}),stone,.78f,2.66f,t=>{float drop=1-Ease(t,.78f,.92f);float u=Math.Clamp((t-snap-.04f)/(hit-snap-.04f),0,1),o=Math.Clamp((t-hit)/.34f,0,1);var p=t<hit?On0(Math.Min(t,snap)).Lerp(strike,u)with{Z=Mathf.Lerp(On0(Math.Min(t,snap)).Z,strike.Z,u*u)}:strike.Lerp(end,o)with{Z=strike.Z+(end.Z-strike.Z)*o*o+.35f*Crest(o)};return Put(p+SZ*(1.1f*drop),new Basis(x,.35f*u+1.22f*o)*new Basis(line,.15f*u)*Stand(fh,SZ),.86f);},.05f,.16f,(q,t)=>q.SetShaderParameter("ember",.2f+.8f*Ease(t,snap,hit)*(1-Ease(t,1.8f,2.2f))));
            Pop(f.Light("Block lands on boards",Deck(along)+face*.5f,1.8f,MistPale,Surface.Starburst,.85f),.91f,.15f);Pop(f.Light("Block lands",strike+face*.6f,4.4f,MistPale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,strike,line,1.7f,10,MistStone.Lightened(.2f),hit,.15f);Brief(f.Floor("Block's crack",prey+SZ*.05f,4.6f,MistGold,Surface.Fracture,1),hit+.02f,.7f,.3f);TurfKick(f,end with{Z=.04f},hit+.32f,7,.9f);}
        foreach(int m in c.Marks){bool hard=whole&&m==m0;var chest=HcChest(c,m);HcBurst(c,HcWorld(m),hit,hard?5.6f:4.2f,hard?13:8);Pop(f.Light("Boards land",chest+face*.6f,hard?3.4f:2.9f,MistPale,Surface.Starburst,1),hit-.01f,.18f);Heave(c,m,hit,.04f,fh,hard?.5f:.32f,hard?.3f:.18f,hard?.95f:.65f);}
        HcLamp(f.Hub("Bridge lamp",(a0+b0)*.5f+fh*1.3f+SZ*1.6f),c,MistGold,6,.6f,.8f,2.1f);
        return 0;
    }

    // ── Family Fury · the chain of apes ──────────────────────────────────────
    static float ApeHead(Vector3 p,float k)
    {
        // Looks along +X.
        p/=k;float d=Join(Egg(p,default,new(.25f,.24f,.25f)),Egg(p,new(.17f,0,-.08f),new(.17f,.17f,.13f)),.05f);d=Join(d,Chain(p,.02f,(new(.13f,-.17f,.09f),.045f),(new(.23f,0,.08f),.05f),(new(.13f,.17f,.09f),.045f)),.03f);foreach(int e in new[]{-1,1}){d=Bite(d,Egg(p,new(.24f,.09f*e,.03f),new(.06f,.05f,.04f)),.012f);d=Join(d,Egg(p,new(-.02f,.27f*e,.03f),new(.05f,.08f,.1f)),.02f);d=Bite(d,Egg(p,new(.03f,.28f*e,.03f),new(.04f,.045f,.06f)),.012f);}return Bite(d,Chain(p,.01f,(new(.27f,-.13f,-.12f),.014f),(new(.35f,0,-.15f),.018f),(new(.27f,.13f,-.12f),.014f)),.008f)*k;
    }
    static float SittingApe(Vector3 p)
    {
        float d=Join(Egg(p,new(-.02f,0,-.06f),new(.25f,.27f,.33f)),Egg(p,new(-.02f,0,.18f),new(.21f,.27f,.18f)),.06f);d=Join(d,ApeHead(p-new Vector3(.05f,0,.52f),.95f),.04f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(-.02f,.18f*k,-.28f),.13f),(new(.34f,.23f*k,-.04f),.1f),(new(.3f,.2f*k,-.36f),.07f),(new(.44f,.21f*k,-.38f),.055f)),.03f);d=Join(d,Chain(p,.03f,(new(0,.27f*k,.22f),.1f),(new(.2f,.4f*k,.02f),.075f),(new(.42f,.17f*k,.06f),.075f)),.03f);}
        return Join(d,Chain(p,.03f,(new(-.24f,0,-.3f),.06f),(new(-.5f,.1f,-.36f),.045f),(new(-.6f,.12f,-.1f),.04f),(new(-.46f,.1f,.06f),.045f)),.03f);
    }
    static float HangingApe(Vector3 p)
    {
        // Hands at the origin, body down -Z, feet and tail ready for the next one.
        float d=Join(Egg(p,new(-.03f,0,-.62f),new(.21f,.23f,.3f)),Egg(p,new(-.03f,0,-.44f),new(.19f,.26f,.17f)),.06f);d=Join(d,ApeHead(p-new Vector3(.13f,0,-.3f),.8f),.04f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(-.03f,.24f*k,-.42f),.095f),(new(-.02f,.27f*k,-.17f),.07f),(new(0,.08f*k,.0f),.065f)),.03f);d=Join(d,Chain(p,.02f,(new(0,.08f*k,.0f),.07f),(new(.09f,.06f*k,.07f),.05f),(new(.1f,.04f*k,-.03f),.035f)),.02f);d=Join(d,Chain(p,.03f,(new(-.03f,.13f*k,-.8f),.12f),(new(.13f,.2f*k,-.96f),.085f),(new(0,.13f*k,-1.14f),.06f),(new(.12f,.1f*k,-1.2f),.05f)),.03f);}
        return Join(d,Chain(p,.03f,(new(-.2f,0,-.82f),.055f),(new(-.42f,.05f,-.9f),.042f),(new(-.5f,.07f,-.68f),.036f),(new(-.38f,.05f,-.56f),.04f)),.03f);
    }
    static Color ApePaint(Vector3 p,Vector3 head,float k){var h=(p-head)/k;bool eye=h.X>.12f&&new Vector2(MathF.Abs(h.Y)-.09f,h.Z-.03f).Length()<.052f;bool muzzle=h.X>.14f&&h.Z<.06f&&h.Length()<.42f;return new(eye?1:MathF.Abs(MathF.Sin(p.Z*7+3*MathF.Sin(p.Y*5+p.X*3)))<.05f?.45f:0,muzzle&&!eye?.95f:0,0);}
    static float MossBough(Vector3 p)
    {
        float d=Chain(p,.06f,(new(-1.5f,.05f,.18f),.17f),(new(-.6f,0,.02f),.15f),(new(.2f,.03f,.05f),.13f),(new(1.0f,-.05f,-.06f),.09f),(new(1.5f,0,.08f),.03f));d+=.016f*MathF.Sin(p.X*7+MathF.Atan2(p.Z,p.Y)*3);d=Join(d,Chain(p,.03f,(new(-.7f,0,.05f),.09f),(new(-.45f,.3f,.35f),.06f),(new(-.1f,.4f,.55f),.015f)),.05f);d=Join(d,Chain(p,.03f,(new(.6f,0,0),.07f),(new(.95f,-.25f,.22f),.045f),(new(1.25f,-.3f,.4f),.012f)),.05f);
        for(int j=0;j<7;j++){float x=-1.25f+.38f*j;float l=.24f+.14f*((j*3)%4);d=Join(d,Chain(p,.02f,(new(x,.06f*(j%2),-.06f),.05f),(new(x+.05f*MathF.Sin(j),.05f,-.12f-l*.6f),.035f),(new(x+.08f*MathF.Sin(j*2),.05f,-.1f-l),.008f)),.05f);}return d;
    }
    float ApeChain(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float struck=.62f,hit=1.6f;const int links=3;
        var f=WakeRoom(c,2.8f);var s=TroopStudy!;if(s.Clean)return 0;int m=s.Foe,self=c.Who.Id,pal=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var home=HcFoot(c,self)with{Z=0};var way=((foot-home)with{Z=0}).Normalized();var far=x*(way.Dot(x)<0?-1:1);
        RotSkin[] jades=[Misted(new("1f6a58"),new("a8c8a0"),new("b8ffd0"),.35f,1.2f,.25f),Misted(new("8a7030"),new("d8cc9a"),new("fff0a8"),.35f,1.2f,.25f),Misted(new("2f4a80"),new("a8bcd0"),new("c0e4ff"),.35f,1.2f,.25f)];var bough=Misted(MistBark,MistMoss,new("b8ffd0"),.25f,2.2f,.05f);(Color,Color,Color) ink=(new("f0fff4"),new("7ff0b8"),new("0f4030"));
        // Three small apes of green stone sit in front of the big one and look about.
        const float size=.92f,link=1.02f;Vector3 Bench(int j)=>home+way*(.55f+.1f*j)+x*(-1.2f+.88f*j)+fh*1.55f+SZ*(.44f*size);
        // A friend is hit hard.
        var palChest=HcChest(c,pal);foreach(int k in new[]{-1,1})InkStroke(f,"Foe's blow",t=>{float u=Math.Clamp((t-.36f)/(struck-.36f),0,1);return chest.Lerp(palChest,u)+SZ*(.9f*Crest(u)+.1f*k);},t=>(Math.Clamp(t-.1f,.36f,struck-.004f),Math.Clamp(t,.364f,struck)),face,SZ,.11f,.2f,.36f,struck+.16f,(new("ffe8d8"),TornSeal,new("4a1410")));HcBurst(c,HcWorld(pal),struck,3.4f,7);Pop(f.Light("Friend is hurt",palChest+face*.5f,2.6f,new("ffe0d0"),Surface.Starburst,.95f),struck-.01f,.17f);Stagger(c,pal,struck,-way,.2f,.28f,.5f);
        // The bough comes in over the foe.
        float drop=link*links*.96f;var pivot=chest+face*.3f+SZ*(drop-.35f);Flesh(f,null,"Mossy bough",()=>Of("troop bough",MossBough,new(-1.76f,-.32f,-.9f),new(1.6f,.52f,.66f),.0345f,p=>new(MathF.Sin(p.X*21)>.93f?.5f:0,p.Z>.03f||p.Z<-.2f?.9f:0,0)),bough,.7f,2.5f,t=>Put(pivot+far*(1.6f*(1-Ease(t,.7f,1.0f))+1.6f*Ease(t,2.26f,2.5f))+SZ*(.05f*MathF.Sin(t*7)-.14f*Tug(t,hit-.1f,.5f)),Stand(-far,SZ)*new Basis(SY,.08f*MathF.Sin(t*5)),1.0f),.14f,.2f);
        // They swing on each other's feet. Every one follows the one above a moment later.
        float Arc0(float t)=>t<1.24f?-1.05f-.2f*Ease(t,1.08f,1.24f):t<hit?-1.25f+1.25f*MathF.Pow((t-1.24f)/(hit-1.24f),2):t<1.84f?.75f*MathF.Sin((t-hit)/.24f*MathF.PI/2):.75f*MathF.Cos((t-1.84f)*6);
        Vector3 Joint(int k,float t){var p=pivot-SZ*.1f;for(int j=0;j<k;j++){float a=Arc0(t+(j==0?-.02f:j==1?-.01f:0)*(t>1.3f&&t<1.75f?1:0));p+=far*(MathF.Sin(a)*link)-SZ*(MathF.Cos(a)*link);}return p;}
        for(int j=0;j<links;j++){
            int jj=j;float go=.8f+.09f*j,grab=go+.24f,off=2.1f-.06f*j,back=off+.28f;var bench=Bench(j);var look=(fh*.7f+way*.5f).Normalized();
            Flesh(f,null,"Jade ape sits",()=>Of("troop sitter",SittingApe,new(-.72f,-.54f,-.52f),new(.56f,.54f,.86f),.0245f,p=>ApePaint(p,new(.05f,0,.52f),.95f)),jades[j],.05f,go+.03f,t=>Put(bench-SZ*(.9f*(1-Ease(t,.05f+.05f*jj,.26f+.05f*jj)))+SZ*(.06f*MathF.Abs(MathF.Sin((t-struck)*24))*Near(MathF.Abs(t-struck-.1f),.12f)),Stand(look,SZ)*new Basis(SZ,.35f*MathF.Sin(t*5+jj*2)*(1-Ease(t,struck,struck+.05f)))*new Basis(SY,.16f*Ease(t,go-.1f,go)),size),.05f,.02f,(q,t)=>q.SetShaderParameter("ember",.15f+1.0f*Ease(t,struck,struck+.08f)));
            Flesh(f,null,"Jade ape hangs",()=>Of("troop hanger",HangingApe,new(-.62f,-.44f,-1.32f),new(.5f,.44f,.22f),.0245f,p=>ApePaint(p,new(.13f,0,-.3f),.8f)),jades[j],go,back,t=>{
                var a=Joint(jj,t);var b=Joint(jj+1,t);var z=(a-b).Normalized();var held=Stand(fh,z);if(t<grab){float u=(t-go)/(grab-go);var p=(bench+SZ*.4f).Lerp(Joint(jj,grab),u)+SZ*(1.0f*Crest(u));var qa=Stand(fh,(SZ*.3f+way).Normalized()).Orthonormalized().GetRotationQuaternion().Normalized();var qb=held.Orthonormalized().GetRotationQuaternion().Normalized();return Put(p,new Basis(qa.Slerp(qb,u))*new Basis(SY,MathF.Tau*u*(jj%2==0?1:-1)),size);}
                if(t>off){float u=Math.Clamp((t-off)/(back-off),0,1);var p=Joint(jj,off).Lerp(bench+SZ*.45f,u)+SZ*(1.4f*Crest(u));return Put(p,held*new Basis(SY,MathF.Tau*u),size);}return Put(a,held,size);},.02f,.02f,(q,t)=>q.SetShaderParameter("ember",.45f+.7f*Near(MathF.Abs(t-hit),.16f)));
            Flesh(f,null,"Jade ape sits again",()=>Of("troop sitter",SittingApe,new(-.72f,-.54f,-.52f),new(.56f,.54f,.86f),.0245f,p=>ApePaint(p,new(.05f,0,.52f),.95f)),jades[j],back-.02f,2.76f,t=>Put(bench-SZ*(.12f*Tug(t,back,.2f)),Stand(look,SZ),size),.02f,.14f);
            InkStroke(f,"Ape leaps",t=>{float u=Math.Clamp((t-go)/(grab-go),0,1);return (bench+SZ*.4f).Lerp(Joint(jj,grab),u)+SZ*(1.0f*Crest(u)-.4f);},t=>(Math.Clamp(t-.12f,go,grab-.004f),Math.Clamp(t-.02f,go+.004f,grab)),face,SZ,.09f,.2f,go,grab+.18f,ink);TurfKick(f,bench with{Z=.04f},go,3,.35f);Pop(f.Light("Hands close",Joint(jj,grab)+face*.4f,1.5f,ink.Item1,Surface.Starburst,.85f),grab-.01f,.13f);TurfKick(f,bench with{Z=.04f},back,3,.4f);
        }
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Chain swings",t=>Joint(links,t)+far*(.12f*k)+SZ*(.22f*k),t=>(Math.Clamp(t-.11f,1.28f,1.8f),Math.Clamp(t-.01f,1.284f,1.804f)),face,SZ,.11f,.2f,1.28f,1.98f,ink);
        var blow=chest+face*.4f;HcBurst(c,HcWorld(m),hit,5.2f,11);Pop(f.Light("Chain lands",blow+face*.3f,4.0f,ink.Item1,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,blow,far,1.5f,9,new("7ff0b8"),hit,.13f);Stagger(c,m,hit,far,.4f,.44f,.9f);HcLamp(f.Hub("Troop lamp",chest+fh*1.1f),c,new("7ff0b8"),4,.7f,hit-.03f,2.0f);
        return 0;
    }
}
