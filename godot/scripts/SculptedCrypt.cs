using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Bone Guard's casts. It keeps a crypt, and it fights with what is kept there: nails, spades, wreaths, coffins.
public partial class Valley
{
    public MarshalCase? CryptStudy;
    static readonly Color CryptBone=new("b8a47a"),CryptBoneDark=new("5b4a33"),CryptIron=new("3f4149"),CryptSteel=new("7d8492"),CryptGold=new("b98a34"),CryptOak=new("5a3d26"),CryptEarth=new("4a3524"),CryptLaurel=new("2f7038"),CryptIce=new("5f9fc4"),CryptIcePale=new("b9e2f2");
    static RotSkin Kept(Color body,Color second,Color glow,float ember=.55f,float metal=.1f,float dim=.3f)=>new(body,second,glow,glow.Darkened(dim),ember,5f,.4f,metal,.2f,.045f);
    // A long bone with a knuckle at each end.
    static float LongBone(Vector3 p,Vector3 a,Vector3 b,float r)
    {
        var w=(b-a).Normalized();var s=w.Cross(MathF.Abs(w.Y)>.8f?SX:SY).Normalized();float d=Rod(p,a,b,r,r*.9f);foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,a+s*(k*r*.75f),Vector3.One*(r*1.45f)),r*.8f);d=Join(d,Egg(p,b+s*(k*r*.75f),Vector3.One*(r*1.35f)),r*.8f);}return d;
    }
    static float SmallSkull(Vector3 p,float k)
    {
        // Looks along +X.
        p/=k;float d=Join(Egg(p,new(-.06f,0,.08f),new(.3f,.24f,.25f)),Slab(p,new(.12f,0,-.13f),new(.12f,.13f,.1f),.06f),.08f);foreach(int s in new[]{-1,1})d=Bite(d,Egg(p,new(.24f,s*.1f,.05f),new(.1f,.075f,.075f)),.02f);d=Bite(d,Egg(p,new(.27f,0,-.06f),new(.06f,.03f,.05f)),.015f);for(int j=-2;j<=2;j++)d=Bite(d,Slab(p,new(.25f,j*.045f,-.18f),new(.05f,.008f,.05f),.004f),.008f);return d*k;
    }
    static float SkullGlow(Vector3 p,float k){p/=k;return p.X>.04f&&p.X<.235f&&MathF.Abs(MathF.Abs(p.Y)-.1f)<.075f&&MathF.Abs(p.Z-.05f)<.08f&&SmallSkull(p,1)<.012f?1:0;}
    // The same curve Stagger moves a body along, so what holds the body can go with it.
    static float Tug(float t,float at,float seconds){float u=Math.Clamp((t-at)/seconds,0,1);return u<.22f?MathF.Sin(u/.22f*MathF.PI/2):1-Ease(u,.3f,1);}
    void GraveDust(Sculpt f,Vector3 at,float when,float size,Color spark){for(int j=0;j<3;j++){float a=j*2.1f+when*9;Fume(f,null,"Grave dust",LowBank,(DustDark,DustPale,spark),.7f,when,when+.55f,t=>Put((at+SX.Rotated(SZ,a)*(size*(.3f+.7f*Ease(t,when,when+.5f))))with{Z=.05f},new Basis(SZ,a+t*1.5f),size*(.35f+.4f*Ease(t,when,when+.45f))),null,new Vector2(6,2.2f));}}

    // ── Sunder · the coffin nail ─────────────────────────────────────────────
    static float GraveNail(Vector3 p)
    {
        float w=.155f*MathF.Pow(Math.Clamp((1.15f-p.X)/2.2f,0,1),.75f);float a=.35f*(p.X+1);var q=new Vector2(p.Y*MathF.Cos(a)+p.Z*MathF.Sin(a),p.Z*MathF.Cos(a)-p.Y*MathF.Sin(a));float d=MathF.Max(MathF.Max(MathF.Abs(q.X),MathF.Abs(q.Y))-w,MathF.Max(p.X-1.15f,-p.X-1.05f))*.8f;
        d=Bite(d,MathF.Max(MathF.Abs(q.X)-.028f,MathF.Abs(MathF.Abs(q.Y)-w)-.022f),.012f);d=Join(d,Slab(p,new(-1.08f,0,0),new(.075f,.3f,.3f),.05f),.04f);d=Join(d,Egg(p,new(-1.13f,0,0),new(.09f,.23f,.23f)),.05f);foreach(int s in new[]{-1,1})foreach(int k in new[]{-1,1})d=Bite(d,Egg(p,new(-1.1f,s*.32f,k*.32f),new(.2f,.1f,.1f)),.03f);return d;
    }
    static float SextonMaul(Vector3 p)
    {
        float d=LongBone(p,new(0,-1.75f,0),new(0,-.1f,0),.075f);float r=new Vector2(p.Y,p.Z).Length();float oct=MathF.Max(MathF.Max(MathF.Abs(p.Y),MathF.Abs(p.Z)),(MathF.Abs(p.Y)+MathF.Abs(p.Z))*.707f);d=Join(d,MathF.Max(oct-.3f-.03f*MathF.Cos(p.X*3),MathF.Abs(p.X)-.52f)*.85f,.05f);foreach(float x in new[]{-.42f,.42f})d=Join(d,MathF.Max(MathF.Abs(oct-.32f)-.035f,MathF.Abs(p.X-x)-.075f),.02f);
        foreach(int s in new[]{-1,1})d=Join(d,SmallSkull(new Vector3(s*p.Z,p.X,p.Y+0),.62f)+0*r,.03f);return d;
    }
    static float ChestPlate(Vector3 p,int half)
    {
        // Faces +X. The crack is cut once and both halves keep their own side of it.
        float w=.52f-.2f*Math.Clamp(1-MathF.Abs(p.Z+.32f)*3.2f,0,1),x=.15f-.62f*p.Y*p.Y-.12f*p.Z*p.Z+.075f*MathF.Exp(-28*(MathF.Pow(MathF.Abs(p.Y)-.21f,2)+MathF.Pow(p.Z-.16f,2)))-.03f*MathF.Exp(-900*p.Y*p.Y)+.018f*(p.Z<-.02f?MathF.Sin(p.Z*34):0);float d=MathF.Max(MathF.Abs(p.X-x)-.04f,MathF.Max(MathF.Abs(p.Y)-w,MathF.Abs(p.Z)-.5f))*.8f;d=Bite(d,Egg(p,new(0,0,.56f),new(.4f,.2f,.17f)),.03f);foreach(int s in new[]{-1,1})d=Bite(d,Egg(p,new(0,s*.56f,.2f),new(.4f,.15f,.24f)),.03f);d=Join(d,MathF.Max(MathF.Abs(MathF.Abs(p.Y)-w+.05f)-.03f,MathF.Max(MathF.Abs(p.X-x)-.07f,MathF.Abs(p.Z)-.42f)),.02f);
        float crack=p.Y-.07f*MathF.Sin(p.Z*11)-.05f*MathF.Sin(p.Z*27+1);return half==0?d:MathF.Max(d,-half*crack+.008f);
    }
    float CoffinNail(Casting c)
    {
        c.Beats(.36f,.6f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};var s=CryptStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var iron=Kept(CryptIron,PackRust,c.Main,.7f,.5f);var bone=Kept(new Color("a08c62"),CryptIron,c.Light,.4f,.1f,.45f);var way=(over*.86f-SZ*.44f-fh*.24f).Normalized();var front=chest+fh*.42f+SZ*.12f;const float size=.92f;
        // It is set against the breast, and then it is driven.
        Vector3 Tip(float t){var set=front-way*.2f;if(t<hit)return set-way*(.9f*(1-Ease(t,.1f,.46f)))+SZ*(.02f*MathF.Sin(t*30)*Ease(t,.5f,.7f));float u=Math.Clamp((t-hit)/.07f,0,1);return set+way*((s.Resisted?.12f:.62f)*u);}
        Vector3 Eye(float t)=>Tip(t)-way*(1.15f*size);float driven=s.Resisted?1.3f:1.4f;
        Flesh(f,null,"Coffin nail",()=>Of("coffin nail",GraveNail,new(-1.24f,-.34f,-.34f),new(1.2f,.34f,.34f),.0225f,p=>new(p.X is >-.95f and <.5f&&GraveNail(p*new Vector3(1,.8f,.8f))>-.035f&&(MathF.Abs(p.Y)<.03f||MathF.Abs(p.Z)<.03f)?.9f:p.X>.85f?.6f:0,MathF.Sin(p.X*19+p.Y*30)>.55f?.7f:0,0)),iron,.06f,driven,t=>{float shake=t>hit?.05f*MathF.Sin((t-hit)*60)*MathF.Exp(-9*(t-hit)):0;var w=(way+SZ*shake).Normalized();return Put(Eye(t),Stand(w,w.Cross(x)),size);},.22f,.24f,(q,t)=>q.SetShaderParameter("ember",.5f+1.4f*Near(MathF.Abs(t-hit),.16f)));
        // The maul goes round its own grip and stops on the nail's head.
        var head=front-way*(.2f+2.3f*size);var grip=head-over.Cross(way).Normalized().Cross(way)*0+(-over*.35f-SZ*1.0f+way*.1f).Normalized()*1.62f;var arm0=(head-way*.42f-grip);float len=arm0.Length();var ax=arm0.Normalized().Cross(way).Normalized();
        Transform3D Maul(float t){float raise=-1.0f*Ease(t,.14f,.56f),a=t<.62f?raise:t<hit?-1.0f*(1-MathF.Pow((t-.62f)/(hit-.62f),2.2f)):-.38f*(1-MathF.Exp(-9*(t-hit)));var up=arm0.Normalized().Rotated(ax,a);var w=way.Rotated(ax,a);return Put(grip+up*len-SZ*(.5f*(1-Ease(t,.08f,.3f))),new Basis(w,up,w.Cross(up)),.88f);}
        Flesh(f,null,"Sexton maul",()=>Of("sexton maul",SextonMaul,new(-.62f,-2.0f,-.46f),new(.62f,.46f,.46f),.0275f,p=>new(SkullGlow(new Vector3(MathF.Abs(p.Z),p.X,p.Y),.62f)*.95f,MathF.Abs(MathF.Abs(p.X)-.42f)<.09f?.9f:0,p.Y<-.2f?0:.1f)),bone,.08f,1.36f,Maul,.22f,.26f);
        InkStroke(f,"Maul swing",t=>Maul(t).Origin+way*.2f,t=>(Math.Clamp(t-.09f,.64f,hit-.004f),Math.Clamp(t,.644f,hit)),face,x,.26f,.2f,.64f,hit+.2f,(c.Light,c.Main,CryptBoneDark));
        // What it goes through is the foe's guard, shown as the plate it is.
        var gold=new RotSkin(new("566072"),CryptGold,c.Light,c.Main.Darkened(.25f),.45f,5f,.3f,.4f,.2f,.05f);
        foreach(int half in s.Resisted?new[]{0}:new[]{-1,1}){int kk=half;var side=Stand(fh,SZ)*SY;Flesh(f,null,"Breast plate",()=>Of("breast plate "+kk,p=>ChestPlate(p,kk),new(-.2f,-.56f,-.56f),new(.24f,.56f,.56f),.0225f,p=>new(MathF.Abs(p.Y-.07f*MathF.Sin(p.Z*11)-.05f*MathF.Sin(p.Z*27+1))<.03f?1f:0,MathF.Abs(MathF.Abs(p.Y)-.52f+.2f*Math.Clamp(1-MathF.Abs(p.Z+.32f)*3.2f,0,1))<.09f||MathF.Abs(p.Z)>.42f?.95f:0,0)),gold,.26f,s.Resisted?1.5f:1.34f,t=>{float l=Math.Max(0,t-hit);var b=Stand(fh,SZ);var p=chest+fh*.36f+SZ*.08f;if(kk==0)return Put(p-fh*(.12f*Crest(l/.2f)),b,1.0f);return Put(p+side*(kk*1.5f*(1-MathF.Exp(-3.2f*l)))+SZ*(1.5f*l-4.6f*l*l)+fh*(.5f*l),new Basis(fh,-kk*l*3.4f)*new Basis(SZ,kk*l*.9f)*b,1.0f);},.16f,s.Resisted?.3f:.24f,(q,t)=>q.SetShaderParameter("ember",.3f+1.3f*Near(MathF.Abs(t-hit),.14f)));}
        HcBurst(c,HcWorld(m),hit,3.8f,9);Pop(f.Light("Nail head rings",Eye(hit)+face*.4f,2.6f,c.Light,Surface.Starburst,1),hit-.01f,.16f);Pop(f.Light("Nail bites",front+face*.6f,3.4f,c.Light,Surface.Starburst,1),hit+.02f,.18f);Slivers(f,front+face*.2f,way,1.5f,10,CryptGold,hit,.11f);Stagger(c,m,hit,d,.24f,-.18f,.6f);HcLamp(f.Hub("Nail lamp",chest),c,c.Light,6,2.2f,hit-.02f,1.1f);
        if(s.Improved){var post=HcChest(c,c.Who.Id)+face*.3f;for(int j=0;j<6;j++){float at=.9f+.05f*j;var from=chest+face*.4f+x*(.16f*(j-2.5f));int jj=j;var hub=f.Hub("Mending mote",default);HcSpan(hub,at,at+.42f,.02f);hub.Animate=(p,l)=>{float u=Math.Clamp(l/.4f,0,1);p.Node.Position=from.Lerp(post+x*(.12f*(jj-2.5f)),u)+SZ*(1.1f*Crest(u));};HcSpan(On(Lit(f.Ovoid("Mending light",default,SZ,.12f,.18f,Vow,Surface.Plain),.9f),hub),at,at+.42f,.05f);}GreenRise(f,c,c.Who.Id,1.3f);}
        return 0;
    }

    // ── Grave Threat · the funeral wreaths ───────────────────────────────────
    static float Wreath(Vector3 p)
    {
        // Lies in XY with its face up.
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float d=Hoop(p,default,SZ,.62f,.085f)+.012f*MathF.Sin(a*40);
        for(int lay=0;lay<3;lay++){float n=17,step=MathF.Tau/n,off=lay*step/3;float k=MathF.Round((a-off)/step),g=a-off-k*step;var q=new Vector3(r*MathF.Cos(g)-.62f,r*MathF.Sin(g),p.Z);float o=(lay-1)*.62f;var w=new Vector3(MathF.Sin(o),.82f,lay==1?.42f:.12f).Normalized();var s=w.Cross(SZ).Normalized();var t=s.Cross(w);var l=q-w*.15f-new Vector3(MathF.Sin(o)*.06f,0,.03f);float u=l.Dot(w),v=l.Dot(s),h=l.Dot(t);float half=.085f*MathF.Sqrt(Math.Max(0,1-MathF.Pow(u/.2f,2)));d=Join(d,MathF.Max(MathF.Max(MathF.Abs(v)-half,MathF.Abs(u)-.2f),MathF.Abs(h-.8f*v*v)-.018f)*.75f,.012f);}
        foreach(float b in new[]{-1.95f,-1.57f,-1.19f}){var o=new Vector3(MathF.Cos(b)*.64f,MathF.Sin(b)*.64f,.1f);var q=p-o;float rr=q.Length(),aa=MathF.Atan2(q.Y,q.X);d=Join(d,Egg(p,o,new(.13f,.13f,.1f))+.022f*MathF.Sin(rr*70-aa*2),.015f);}return d;
    }
    static ArrayMesh WreathMesh()=>Of("funeral wreath",Wreath,new(-.98f,-.98f,-.16f),new(.98f,.98f,.3f),.0265f,p=>{float r=new Vector2(p.X,p.Y).Length();bool rose=p.Y<-.42f&&MathF.Abs(p.X)<.36f&&p.Z>.05f&&(p-new Vector3(Math.Clamp(MathF.Round(p.X/.235f),-1,1)*.236f,-.63f,.1f)).Length()<.16f;return new(rose?.95f:MathF.Sin(p.X*31+p.Y*27)>.9f?.4f:0,r is >.56f and <.68f&&p.Z<.02f?.8f:0,0);});
    static float WreathPost(Vector3 p)
    {
        float d=Slab(p,new(0,0,.95f),new(.09f,.09f,1.3f),.03f)+.008f*MathF.Sin(p.Z*21)*MathF.Sin(p.Y*40);d=Join(d,Slab(p,new(0,0,1.75f),new(.08f,.78f,.09f),.03f),.03f);foreach(int s in new[]{-1,1}){d=Join(d,Chain(p,.02f,(new(.06f,s*.62f,1.72f),.04f),(new(.22f,s*.62f,1.66f),.035f),(new(.26f,s*.62f,1.8f),.02f)),.02f);d=Join(d,Rod(p,new(0,s*.06f,1.35f),new(0,s*.42f,1.7f),.045f,.045f),.03f);}d=Join(d,SmallSkull(p-new Vector3(.1f,0,1.98f),.85f),.03f);return Join(d,Egg(p,new(0,0,-.05f),new(.34f,.34f,.18f))+.03f*MathF.Sin(p.X*17)*MathF.Sin(p.Y*19),.06f);
    }
    float FuneralWreaths(Casting c)
    {
        c.Beats(.5f,.82f,1.36f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.06f);var s=CryptStudy!;var face=HcCam(c);var x=SZ.Cross(face);var d=WatchWay(c,s.Foe);var home=HcFoot(c,c.Who.Id);var fh=(face with{Z=0}).Normalized();var wood=Kept(CryptOak,CryptBone,c.Main,.5f,0,.2f);var leaf=new RotSkin(CryptLaurel,CryptOak,c.Main,c.Main.Darkened(.2f),.35f,5f,.45f,0,.25f,.035f);
        var post=home+d*1.35f+x*.55f;post.Z=0;var side=Stand(d,SZ)*SY;
        Flesh(f,null,"Wreath post",()=>Of("wreath post",WreathPost,new(-.36f,-.9f,-.4f),new(.42f,.9f,2.32f),.0285f,p=>new(SkullGlow(p-new Vector3(.1f,0,1.98f),.85f),p.Z>1.84f||p.X>.12f&&p.Z>1f?.95f:0,p.Z<.1f?.35f:0)),wood,.04f,1.8f,t=>Put(post-SZ*(2.2f*(1-Ease(t,.04f,.34f))),Stand((d+fh*.7f).Normalized(),SZ),1),.04f,.3f);GraveDust(f,post,.08f,.7f,c.Light);HcLamp(f.Hub("Post lamp",post+SZ*2),c,c.Light,4,1.4f,.2f,1.5f);
        Pop(f.Light("Skull commands",post+SZ*2f+face*.4f,1.8f,c.Light,Surface.Starburst,.9f),.52f,.2f);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i],row=i;float off=.56f+.04f*i,ring=hit+.02f*i;var crown=HcCrown(c,m);var hook=post+side*(.62f*(i%2==0?1:-1))+d*.3f+fh*.2f+SZ*(1.18f-.2f*(i/2));var above=crown+SZ*1.0f;var worn=crown-SZ*.5f+fh*.05f;var hangs=Stand(x,x.Cross(-(d+fh*.7f).Normalized()));var lies=Stand(x,(SZ*.72f+fh*.7f).Normalized());
            Transform3D Lei(float t){if(t<off)return Put(hook-SZ*(2.0f*(1-Ease(t,.08f+.04f*row,.4f))),new Basis(d,.1f*MathF.Sin(t*13+row))*hangs,.92f);if(t<ring){float u=(t-off)/(ring-off);float v=Math.Clamp((u-.72f)/.28f,0,1);var p=hook.Lerp(above,Math.Min(1,u/.72f))+SZ*(1.0f*Crest(Math.Min(1,u/.72f)));p=p.Lerp(worn,v*v);var q=hangs.GetRotationQuaternion().Slerp(lies.GetRotationQuaternion(),Math.Min(1,u*1.2f));return Put(p,new Basis(q)*new Basis(SZ,(1-u)*9),.92f+.08f*u);}
                float l=t-ring;float tight=1-.16f*Ease(t,ring,ring+.1f);var tug=s.Resisted?SZ*(-1.0f*Ease(t,1.2f,1.5f)):-d*(.1f*Crest((t-1.24f)/.16f));return Put(worn+tug+SZ*(.05f*MathF.Sin(l*26)*MathF.Exp(-7*l)),lies,tight);}
            Flesh(f,null,"Funeral wreath",WreathMesh,leaf,.1f+.04f*i,s.Resisted?1.6f:2.0f,Lei,.2f,.3f,(q,t)=>q.SetShaderParameter("ember",.3f+1.2f*Near(MathF.Abs(t-ring),.16f)));
            InkStroke(f,"Wreath flight",t=>Lei(t).Origin,t=>(Math.Clamp(t-.16f,off,ring-.004f),Math.Clamp(t,off+.004f,ring)),face,SZ,.09f,.22f,off,ring+.2f,(c.Light,c.Main,CryptBoneDark));
            // Two ribbons hang off each. When it settles they go tight toward the one who threw it.
            foreach(int k in new[]{-1,1}){int kk=k;InkStroke(f,"Mourning ribbon",t=>{float u=Math.Clamp(t-ring,0,.3f)/.3f;var from=worn-SZ*.1f;var to=post+SZ*2.0f+side*(.1f*kk);return from.Lerp(to,u)-SZ*(.6f*Crest(u))+side*(kk*.16f*MathF.Sin(u*7));},t=>(ring,Math.Clamp(t,ring+.004f,ring+.3f)),face,SZ,.075f,1.2f,ring,s.Resisted?1.34f:1.72f,(c.Light,c.Main,c.Main.Darkened(.55f)));}
            HcBurst(c,HcWorld(m,.8f),ring,3.1f,6);Pop(f.Light("Wreath lands",worn+face*.7f,2.9f,c.Light,Surface.Starburst,1),ring-.01f,.17f);Stagger(c,m,ring,s.Resisted?d:-d,.2f,.14f,.5f);
            for(int j=0;j<9;j++){var o=x.Rotated(face,j*.698f+i);var petal=Lit(f.Ovoid("Wreath petal",worn,o,.09f,.15f,j%3==0?c.Main:CryptLaurel.Lightened(.18f),Surface.Mint),j%3==0?.7f:.1f);Arc(petal,worn+face*.3f,(HcFoot(c,m)+o*(.7f+.1f*j))with{Z=.05f},.4f,8);Brief(petal,ring+.006f*j,.5f);}
        }
        return 0;
    }

    // ── Guard · the giant's shoulder blades ──────────────────────────────────
    static float Scapula(Vector3 p)
    {
        // The flat of it faces +X. Broad at the top, a point in the turf.
        float t=Math.Clamp((p.Z+1.15f)/2.05f,0,1);float w=.1f+.74f*MathF.Pow(t,.8f);float lean=.12f*MathF.Sin(t*3);float x=.17f*(1-MathF.Pow(p.Y/.9f,2))*t-.05f;float d=MathF.Max(MathF.Abs(p.X-x)-(.035f+.05f*Math.Clamp(1-MathF.Abs(MathF.Abs(p.Y-lean)-w+.06f)*9,0,1)),MathF.Max(MathF.Abs(p.Y-lean)-w,MathF.Max(p.Z-.9f+.35f*(p.Y-.2f)*(p.Y-.2f),-p.Z-1.2f)))*.72f;
        d=Join(d,Chain(p,.05f,(new(.12f,-.78f,.42f),.06f),(new(.3f,-.3f,.5f),.085f),(new(.34f,.25f,.62f),.1f),(new(.3f,.78f,.92f),.13f),(new(.2f,.98f,1.08f),.09f)),.09f);d=Join(d,Chain(p,.05f,(new(.05f,.6f,.7f),.13f),(new(.12f,.92f,.62f),.1f),(new(.26f,1.0f,.42f),.045f)),.08f);d=Bite(d,Egg(p,new(.0f,.95f,.82f),new(.2f,.13f,.15f)),.04f);
        foreach(var (y,z) in new[]{(-.5f,.72f),(-.44f,.12f),(.42f,.2f),(.05f,-.55f)})d=Join(d,Egg(p,new(.13f,y,z),new(.08f,.075f,.075f)),.02f);return d+.006f*MathF.Sin(p.Y*31+p.Z*9)*MathF.Sin(p.Z*17);
    }
    static ArrayMesh BladeMesh()=>Of("giant shoulder blade",Scapula,new(-.18f,-1.02f,-1.3f),new(.5f,1.2f,1.24f),.0285f,p=>{float v=MathF.Abs(p.Y-.12f-.16f*MathF.Sin(p.Z*7)-.05f*MathF.Sin(p.Z*19));bool rivet=p.X>.14f&&new[]{(-.5f,.72f),(-.44f,.12f),(.42f,.2f),(.05f,-.55f)}.Any(q=>new Vector2(p.Y-q.Item1,p.Z-q.Item2).Length()<.09f);return new(v<.028f&&p.Z<.4f?.95f:0,rivet?1f:0,p.Z<-.8f?.5f:0);});
    float ShoulderWall(Casting c)
    {
        c.Beats(.5f,.84f,1.34f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.06f);var s=CryptStudy!;var face=HcCam(c);var d=WatchWay(c,s.Foe);var fh=(face with{Z=0}).Normalized();var side=Stand(d,SZ)*SY;Color gold=new("ffc85a");var bone=new RotSkin(new("8d7a54"),CryptIron,gold,new("b06a08"),.5f,5f,.3f,0,.25f,.02f);var home=HcFoot(c,c.Who.Id);
        // Thrown up off the guard's own back, over and over, and down point first between its friends and the foe.
        var back=home-d*.5f+SZ*1.3f;
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;float off=.34f+.07f*row,set=hit-.03f*(1-row);var foot=HcFoot(c,m);var seat=foot+d*1.25f+side*.1f;seat.Z=1.02f;var stand=Stand((fh+d*.22f).Normalized(),SZ);float sg=row%2==0?1:-1;
            Transform3D Blade(float t){if(t<off){float u=Ease(t,.08f+.03f*rr,off);return Put(back+side*(1.05f*(rr-1))+SZ*(1.3f*u-1.0f*(1-u)),new Basis(fh,.35f*(rr-1))*stand,.55f+.2f*u);}if(t<set){float u=(t-off)/(set-off);var from=back+side*(1.05f*(rr-1))+SZ*1.3f;return Put(from.Lerp(seat,u)+SZ*(1.15f*Crest(u)+.0f),new Basis(side,-MathF.Tau*(1-u)*sg)*new Basis(fh,.35f*(rr-1)*(1-u))*stand,Mathf.Lerp(.75f,1.0f,u));}
                float l=t-set;return Put(seat-SZ*(.12f*Ease(t,set,set+.05f)),new Basis(side,.13f*MathF.Sin(l*38)*MathF.Exp(-8*l))*stand,1.0f);}
            Flesh(f,null,"Shoulder blade",BladeMesh,bone,.1f+.03f*row,1.98f,Blade,.2f,.28f,(q,t)=>q.SetShaderParameter("ember",.25f+1.3f*Near(MathF.Abs(t-hit-.12f),.26f)));
            InkStroke(f,"Blade throw",t=>Blade(t).Origin,t=>(Math.Clamp(t-.15f,off,set-.004f),Math.Clamp(t,off+.004f,set)),face,SZ,.15f,.2f,off,set+.2f,(WhiteEdge,gold,CryptBoneDark));
            var land=seat with{Z=.05f};Pop(f.Light("Blade plants",land+SZ*.3f+face*.4f,2.3f,gold,Surface.Starburst,.95f),set-.01f,.17f);TurfKick(f,land,set,9,1.0f);GraveDust(f,land,set,.8f,gold);HcGrow(f.Floor("Blade cleft",land,1.8f,SodDark,Surface.Fracture,1),set,.07f,1.92f,.3f);HcLamp(f.Hub("Blade lamp",seat+SZ*.4f+d*.6f),c,gold,4,1.5f,set,1.8f);
            Brief(f.Floor("Blade ring",foot+SZ*.06f,2.5f,gold,Surface.Wave,.9f),hit+.08f,.42f,.3f);
        }
        // One line of light runs along all three.
        Vector3 Seam(float u){float q=u*(c.Marks.Length-1);int j=Math.Min((int)q,c.Marks.Length-2);var a=HcFoot(c,c.Marks[j])+d*1.4f+SZ*1.5f;var b=HcFoot(c,c.Marks[j+1])+d*1.4f+SZ*1.5f;return a.Lerp(b,q-j)+SZ*(.2f*MathF.Sin(u*20))+fh*.3f;}
        InkStroke(f,"Joined edge",t=>Seam(Math.Clamp((t-1.1f)/.2f,0,1)),t=>(Math.Clamp(t-.22f,1.1f,1.296f),Math.Clamp(t,1.104f,1.3f)),face,SZ,.09f,.4f,1.1f,1.6f,(WhiteEdge,gold,CryptBoneDark));
        return 0;
    }

    // ── Skull Bash · the gravedigger's spade ─────────────────────────────────
    static float GraveSpade(Vector3 p)
    {
        // The blade is at the origin and faces +X. The handle goes up Z.
        float w=.4f-.1f*Math.Clamp((-p.Z-.1f)*1.6f,0,1)-.3f*MathF.Pow(Math.Clamp((-p.Z-.32f)*3.4f,0,1),2);float bow=.5f*p.Y*p.Y+.1f*p.Z*p.Z;float d=MathF.Max(MathF.Abs(p.X-bow)-.03f,MathF.Max(MathF.Abs(p.Y)-w,MathF.Max(p.Z-.42f,-p.Z-.62f)))*.75f;d=Join(d,Slab(p,new(.04f,0,.43f),new(.05f,.4f,.035f),.02f),.02f);d=Join(d,Chain(p,.03f,(new(.03f,0,-.1f),.05f),(new(.02f,0,.45f),.1f),(new(0,0,.72f),.09f)),.05f);
        d=Join(d,Rod(p,new(0,0,.6f),new(0,0,2.1f),.062f,.056f)+.007f*MathF.Sin(p.Z*13)*MathF.Sin(p.Z*31),.02f);foreach(float z in new[]{.62f,.74f,1.95f})d=Join(d,Hoop(p,new(0,0,z),SZ,.075f,.03f),.012f);foreach(int s in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(0,0,2.08f),.055f),(new(0,s*.19f,2.22f),.045f),(new(0,s*.19f,2.42f),.05f)),.03f);d=Join(d,Rod(p,new(0,-.24f,2.42f),new(0,.24f,2.42f),.06f,.06f),.02f);
        float skull=new Vector2((p.Y)/.85f,p.Z-.05f).Length()-.17f;float eyes=Math.Min(new Vector2(p.Y-.07f,p.Z-.06f).Length(),new Vector2(p.Y+.07f,p.Z-.06f).Length())-.045f;return Bite(d,MathF.Max(MathF.Max(MathF.Abs(skull)-.018f,-1),MathF.Abs(p.X-bow-.03f)-.02f),.006f)+0*eyes;
    }
    static bool SpadeFace(Vector3 p){float bow=.5f*p.Y*p.Y+.1f*p.Z*p.Z;if(p.Z>.36f||p.X<bow-.01f)return false;float ring=MathF.Abs(new Vector2(p.Y/.85f,p.Z-.05f).Length()-.17f);float eyes=Math.Min(new Vector2(p.Y-.07f,p.Z-.06f).Length(),new Vector2(p.Y+.07f,p.Z-.06f).Length());bool teeth=MathF.Abs(p.Y)<.09f&&p.Z is >-.27f and <-.15f&&MathF.Sin(p.Y*95)>.1f;return ring<.026f||eyes<.045f||teeth;}
    static float Clod(Vector3 p)=>Join(Egg(p,default,new(.34f,.3f,.24f)),Egg(p,new(.16f,.1f,.08f),new(.2f,.2f,.18f)),.1f)+.035f*MathF.Sin(p.X*19)*MathF.Sin(p.Y*17+2)*MathF.Sin(p.Z*21);
    float DiggerSpade(Casting c)
    {
        c.Beats(.52f,.78f,1.36f,1.92f);
        const float hit=.98f,cut=.36f,fall=1.24f;
        var f=WakeRoom(c,2.08f);var s=CryptStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var d=GunWay(c,HcChest(c,m));var over=x*(d.Dot(x)<0?1:-1);var fh=(face with{Z=0}).Normalized();var iron=Kept(new Color("68707f"),new Color("96683c"),c.Main,.6f,.35f,.25f);var soil=new RotSkin(CryptEarth,SodGreen,c.Main,c.Main.Darkened(.5f),.15f,4f,.8f,0,.1f,.03f);
        // It takes a cut of turf beside them, comes round flat, and lets the turf down after.
        var bite=(foot-over*1.35f+fh*.35f)with{Z=.18f};var jaw=crown-SZ*.4f;const float size=1.12f;
        Vector3 Shaft(float t){var dig=(-over*.42f+SZ).Normalized();var lever=(-over*1.0f+SZ*.55f).Normalized();var wound=(-over*.75f+SZ*.15f-fh*.55f).Normalized();var struck=(-over*.62f-SZ*.38f+fh*.55f).Normalized();if(t<cut)return dig;if(t<.56f)return dig.Lerp(lever,Ease(t,cut+.04f,.54f)).Normalized();if(t<.78f)return lever.Lerp(wound,Ease(t,.56f,.76f)).Normalized();float u=Math.Clamp((t-.8f)/(hit-.8f),0,1);if(t<hit)return wound.Lerp(struck,u*u).Normalized();return struck.Lerp((-over*.9f-SZ*.1f+fh*.3f).Normalized(),1-MathF.Exp(-5*(t-hit))).Normalized();}
        Vector3 Head(float t){if(t<cut){float u=Ease(t,.24f,cut);return bite+SZ*(.62f*(1-u)+.9f*(1-Ease(t,.06f,.24f)))-SZ*.3f*u;}var up=bite+SZ*1.0f-over*.2f;var wind=jaw-over*1.95f+SZ*.35f-fh*.2f;var strike=jaw-over*.34f+fh*.1f;if(t<.56f)return(bite-SZ*.3f).Lerp(up,Ease(t,cut+.04f,.56f));if(t<.8f)return up.Lerp(wind,Ease(t,.56f,.78f));if(t<hit){float u=(t-.8f)/(hit-.8f);return wind.Lerp(strike,u*u)+fh*(.7f*Crest(u*u));}float l=t-hit;return strike-over*(1.0f*(1-MathF.Exp(-4*l)))+SZ*(.12f*l);}
        Transform3D Spade(float t){var z=Shaft(t);var want=t<.56f?over:t<.8f?over.Lerp((over+fh*.4f).Normalized(),Ease(t,.6f,.78f)):over;var y=z.Cross(want).Normalized();float ring=t>hit?.12f*MathF.Sin((t-hit)*70)*MathF.Exp(-7*(t-hit)):0;return Put(Head(t),new Basis(z,ring)*new Basis(y.Cross(z),y,z),size);}
        Flesh(f,null,"Grave spade",()=>Of("grave spade",GraveSpade,new(-.14f,-.46f,-.68f),new(.24f,.46f,2.52f),.0265f,p=>new(SpadeFace(p)?1f:0,p.Z>.8f?.95f:0,p.Z<-.42f?.4f:0)),iron,.05f,1.72f,Spade,.2f,.3f,(q,t)=>q.SetShaderParameter("ember",.35f+1.5f*Near(MathF.Abs(t-hit),.18f)));
        TurfKick(f,bite with{Z=.05f},cut,8,.9f);GraveDust(f,bite,cut,.7f,c.Light);HcGrow(f.Floor("Dug hole",bite with{Z=.05f},1.7f,SodDark,Surface.Fracture,1),cut,.08f,1.98f,.35f);
        // The turf leaves the blade at the top of the wind-up and is in the air through the blow.
        Flesh(f,null,"Cut turf",()=>Of("cut turf",Clod,new(-.4f,-.38f,-.3f),new(.44f,.38f,.32f),.0245f,p=>new(0,p.Z>.1f?.95f:0,0)),soil,cut+.02f,fall+.03f,t=>{if(t<.56f)return Put(Head(t)+over*.12f+SZ*.12f,Stand(over,SZ),1);float u=(t-.56f)/(fall-.56f);var from=bite+SZ*1.12f-over*.08f;return Put(from.Lerp(crown+SZ*.1f,u)+SZ*(1.35f*Crest(u)),new Basis((fh+SZ*.4f).Normalized(),u*6)*Stand(over,SZ),1.05f);},.04f,.03f);
        for(int j=0;j<11;j++){var o=x.Rotated(face,j*.571f);var crumb=f.Ovoid("Turf crumbs",crown,o,.1f+.03f*(j%3),.17f,j%3==0?SodGreen:SodEarth,Surface.Bark);Arc(crumb,crown+face*.2f,(foot+o*(.6f+.12f*(j%5))+fh*.3f)with{Z=.05f},.35f+.1f*(j%3),8);Brief(crumb,fall+.005f*j,.42f);}
        InkStroke(f,"Spade swing",t=>Head(t),t=>(Math.Clamp(t-.09f,.8f,hit-.004f),Math.Clamp(t,.804f,hit)),face,SZ,.3f,.2f,.8f,hit+.22f,(c.Light,c.Main,CryptBoneDark));
        HcBurst(c,HcWorld(m,.9f),hit,4.8f,10);Pop(f.Light("Spade rings",jaw+face*.8f,4.6f,c.Light,Surface.Starburst,1),hit-.01f,.21f);Slivers(f,jaw+face*.3f,over,1.6f,10,c.Light,hit,.11f);HcLamp(f.Hub("Spade lamp",jaw),c,c.Light,7,2.8f,hit-.02f,1.4f);foreach(int j in new[]{0,1}){var ring=Brief(f.Add("Spade note",Shape.Torus,jaw+over*(.15f*j),1.0f+.6f*j,1.0f+.6f*j,j==0?c.Light:c.Main,Surface.Plain,Aim((over+fh*.5f).Normalized())),hit+.05f*j,.32f,.8f);ring.Thickness=.06f;Lit(ring,1f);}Stagger(c,m,hit,over,.42f,.42f,.95f);
        // What was in the head goes out of the ear.
        if(!s.Resisted){for(int j=0;j<7;j++){var o=(over+SZ*(.3f+.12f*j)+x*0).Normalized();var bead=Lit(f.Ovoid("Turn spilled",jaw,o,.1f,.16f,AquaEdge,Surface.Plain),.85f);Arc(bead,jaw+over*.2f+face*.2f,(foot+over*(.9f+.14f*j)+fh*(.12f*(j%3)))with{Z=.06f},.55f,9);Brief(bead,hit+.05f+.02f*j,.44f);}}
        return 0;
    }

    // ── Hook of the Fallen · the ribs that close ─────────────────────────────
    static float SpineRod(Vector3 p)
    {
        float d=Rod(p,new(0,0,.1f),new(0,0,2.25f),.055f,.05f);for(int j=0;j<9;j++){var o=new Vector3(0,0,.2f+.235f*j);d=Join(d,Egg(p,o,new(.135f,.15f,.085f)),.03f);d=Join(d,Chain(p,.02f,(o,.055f),(o+new Vector3(-.26f,0,-.07f),.02f)),.03f);}d=Join(d,SmallSkull(p-new Vector3(.1f,0,2.5f),1.0f),.04f);foreach(int s in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(-.05f,s*.12f,2.68f),.07f),(new(-.12f,s*.34f,2.86f),.055f),(new(.02f,s*.42f,3.08f),.012f)),.04f);return d;
    }
    static float RibHalf(Vector3 p,int s)
    {
        float d=1e6f;for(int j=0;j<5;j++){float z=.62f+.33f*j,w=.7f+.07f*MathF.Sin(j*.9f),drop=.16f+.03f*j;d=Math.Min(d,Chain(p,.05f,(new(.02f,s*.06f,z),.075f),(new(.12f,s*w*.8f,z+.06f),.075f),(new(.6f,s*w,z-.02f),.07f),(new(1.08f,s*w*.72f,z-drop*.7f),.06f),(new(1.3f,s*.05f,z-drop),.018f)));}return Join(d,Chain(p,.02f,(new(.62f,s*.75f,.6f),.03f),(new(.62f,s*.78f,1.95f),.03f)),.02f);
    }
    float RibGate(Casting c)
    {
        c.Beats(.52f,.96f,1.46f,2.3f);
        const float hit=1.2f;
        var f=WakeRoom(c,2.48f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var fh=(face with{Z=0}).Normalized();Color hot=new("ff7a22"),white=new("ffe2ac");var bone=new RotSkin(CryptBone,CryptBoneDark,hot,new("c24a10"),.5f,5f,.4f,0,.25f,.04f);
        // The spine comes up behind them with its ribs open, and the ribs shut.
        var root=foot-fh*.72f;Vector3 drag=((-d)with{Z=0}).Normalized();float Pull(float t)=>.55f*Tug(t,1.33f,.95f);var out_=Stand(fh,SZ);
        Vector3 At(float t)=>root-SZ*(2.9f*(1-Ease(t,.1f,.56f)))+drag*Pull(t)+SZ*(.05f*MathF.Sin((t-hit)*50)*(t>hit?MathF.Exp(-9*(t-hit)):0));
        float Open(float t)=>t<.6f?.25f+.95f*Ease(t,.34f,.62f):t<hit?1.2f+.14f*Ease(t,.9f,1.08f)-1.34f*MathF.Pow(Math.Clamp((t-1.08f)/(hit-1.08f),0,1),2):.05f*MathF.Sin((t-hit)*44)*MathF.Exp(-8*(t-hit));
        Flesh(f,null,"Gate spine",()=>Of("gate spine",SpineRod,new(-.36f,-.5f,0),new(.44f,.5f,3.14f),.0275f,p=>new(SkullGlow(p-new Vector3(.1f,0,2.5f),1f),MathF.Sin(p.Z*26.7f)>.7f?.5f:0,0)),bone,.1f,2.2f,t=>Put(At(t),out_,.86f),.06f,.32f,(q,t)=>q.SetShaderParameter("ember",.3f+1.0f*Ease(t,1.0f,hit)*(1-Ease(t,1.7f,2.1f))));
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Gate ribs",()=>Of("gate ribs "+kk,p=>RibHalf(p,kk),new(-.1f,kk<0?-.9f:-.06f,.28f),new(1.36f,kk<0?.06f:.9f,2.1f),.0255f,p=>new(p.X>1.0f?.85f*Math.Clamp((p.X-1.0f)/.25f,0,1):0,p.X<.12f?.5f:0,0)),bone,.12f,2.16f,t=>Put(At(t),new Basis(SZ,kk*Open(t))*out_,.86f),.06f,.32f,(q,t)=>q.SetShaderParameter("ember",.35f+1.2f*Near(MathF.Abs(t-hit),.24f)));
            InkStroke(f,"Rib sweep",t=>At(t)+new Basis(SZ,kk*Open(t))*out_*new Vector3(1.15f,kk*.2f,1.25f),t=>(Math.Clamp(t-.08f,1.08f,hit-.004f),Math.Clamp(t,1.084f,hit)),SZ,face,.3f,.2f,1.08f,hit+.2f,(white,hot,CryptBoneDark));}
        GraveDust(f,root,.16f,.9f,hot);TurfKick(f,root with{Z=.05f},.18f,9,1.1f);HcGrow(f.Floor("Gate breach",root with{Z=.05f},2.4f,SodDark,Surface.Fracture,1),.12f,.1f,2.2f,.35f);HcGrow(f.Floor("Gate coals",root with{Z=.07f},2.2f,hot,Surface.Corona,.85f),.2f,.2f,1.9f,.4f);
        for(int j=0;j<9;j++){float at=.4f+.1f*j;int jj=j;var p=root+x*(.5f*(((j*4)%7)-3)/3f);InkStroke(f,"Gate fire",t=>{float u=Math.Clamp((t-at)/.42f,0,1);return p+x*(.13f*MathF.Sin(u*7+jj*2))+SZ*(.06f+1.3f*u);},t=>(Math.Clamp(t-.2f,at,at+.41f),Math.Clamp(t,at+.004f,at+.42f)),face,SZ,.12f,.16f,at,at+.6f,(white,hot,new Color("7a1c08")));}
        HcBurst(c,HcWorld(m),hit,4.6f,12);Pop(f.Light("Ribs shut",chest+face*.9f,4.4f,white,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.4f,d,1.6f,10,CryptBone,hit,.12f);HcLamp(f.Hub("Gate lamp",chest),c,hot,7,2.6f,hit-.02f,2.0f);
        // Then the whole thing is hauled toward the guard with them in it.
        Stagger(c,m,1.33f,drag,.55f,.12f,.95f);foreach(int k in new[]{-1,1}){int kk=k;InkStroke(f,"Drag furrow",t=>(foot+Stand(drag,SZ)*SY*(.34f*kk)+drag*(.62f*Ease(t,1.34f,1.52f)-.1f))with{Z=.08f},t=>(1.34f,Math.Clamp(t,1.344f,1.52f)),SZ,face,.14f,.8f,1.34f,2.2f,(SodDark,SodEarth,SodDark));}GraveDust(f,foot+drag*.5f,1.4f,.9f,hot);
        Challenge(c,f,m,1.46f,hot);
        return 0;
    }

    // ── Grave Chill · the coffins of ice ─────────────────────────────────────
    static float CoffinPlan(float y,float z){z-=1.05f;float w=z>.45f?.5f-.42f*(z-.45f):.5f-.17f*(.45f-z);return MathF.Max(MathF.Abs(y)-w,MathF.Abs(z)-1.1f)*.93f;}
    static float IceTrough(Vector3 p)
    {
        float plan=CoffinPlan(p.Y,p.Z);float d=MathF.Max(plan,MathF.Abs(p.X)-.24f);d=Bite(d,MathF.Max(plan+.085f,-p.X-.15f),.02f);for(int j=0;j<9;j++){float a=j*.7f;var o=new Vector3(-.1f,.5f*MathF.Cos(a*2.1f),.3f+.22f*j);d=Join(d,Rod(p,o,o+new Vector3(-.12f,.1f*MathF.Cos(a*2.1f),-.24f),.07f,.008f),.03f);}return d+.008f*MathF.Sin(p.Z*23+p.Y*17);
    }
    static float IceLid(Vector3 p)
    {
        // A lid with a window, so you can see who is in it.
        float plan=CoffinPlan(p.Y,p.Z);float d=MathF.Max(plan,MathF.Abs(p.X)-.06f);d=Bite(d,MathF.Max(plan+.13f,-1),.02f);d=Join(d,Slab(p,new(0,0,.92f),new(.075f,.44f,.085f),.02f),.03f);d=Join(d,Slab(p,new(0,0,.5f),new(.06f,.07f,.5f),.02f),.03f);d=Join(d,Slab(p,new(0,0,1.98f),new(.05f,.3f,.05f),.02f),.03f);for(int j=0;j<7;j++){float y=-.36f+.12f*j;d=Join(d,Rod(p,new(.02f,y,2.0f-.4f*y*y),new(.03f,y+.01f,1.78f-.1f*(j%3)),.035f,.004f),.02f);d=Join(d,Rod(p,new(.02f,y*.9f,.88f),new(.03f,y*.9f,.7f-.07f*((j*2)%3)),.03f,.004f),.02f);}return d;
    }
    float IceCoffins(Casting c)
    {
        c.Beats(.66f,1.34f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=CryptStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color cold=new("5fd0ff"),pale=new("e2f8ff"),deep=new("12344e");var ice=new RotSkin(CryptIce,CryptIcePale,cold,new("1f86c0"),.4f,4f,.16f,0,.2f,.05f);var fog=(new Color("3a6c88"),new Color("a9d8ea"),pale);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i],row=i;var foot=HcFoot(c,m);var chest=HcChest(c,m);float lag=.05f*i,shut=hit+.02f*i;var look=Stand(fh,SZ);float size=1.06f*Math.Clamp(HcCrown(c,m).Z/2.1f,.8f,1.4f);var back=foot-fh*.3f-SZ*.05f;float open=.24f+lag;
            // A grave opens under each, and what is in it stands up round them.
            Flesh(f,null,"Open grave",()=>Of("open grave",p=>MathF.Max(MathF.Max(MathF.Abs(p.X)-.62f,MathF.Abs(p.Y)-.82f)+.05f*MathF.Sin(p.X*9+p.Y*4)*MathF.Sin(p.Y*8),MathF.Abs(p.Z)-.03f)*.8f,new(-.72f,-.92f,-.05f),new(.72f,.92f,.05f),.021f,p=>new(MathF.Max(MathF.Abs(p.X)-.62f,MathF.Abs(p.Y)-.82f)>-.06f?.8f:0,0,.8f)),new RotSkin(new("0a141c"),new("0a141c"),cold,new("1f86c0"),.4f,3f,.08f,0,.1f,.012f),open-.06f,2.6f,t=>Put(foot+SZ*.045f,look,1.1f*size*Ease(t,open-.06f,open+.2f)),.05f,.4f);HcGrow(f.Floor("Grave rime",foot+SZ*.07f,3.4f,cold,Surface.Fracture,.9f),open,.3f,2.6f,.4f);
            for(int k=0;k<4;k++){int kk=k;float at=open+.12f*k;Fume(f,null,"Grave fog",LowBank,fog,.6f,at,at+.9f,t=>Put((foot+SX.Rotated(SZ,kk*1.6f+row)*(.4f+.7f*Ease(t,at,at+.8f)))with{Z=.05f},new Basis(SZ,kk+t),.45f+.35f*Ease(t,at,at+.6f)),null,new Vector2(5,2f));}
            float ends=s.Resisted?1.98f:2.66f;
            Flesh(f,null,"Ice coffin",()=>Of("ice coffin",IceTrough,new(-.4f,-.68f,-.14f),new(.28f,.68f,2.24f),.0265f,p=>new(p.X>.15f&&CoffinPlan(p.Y,p.Z)>-.1f?.55f:0,p.Z>1.9f||p.X<-.12f?.7f:0,p.X<.1f&&CoffinPlan(p.Y,p.Z)<-.1f?.55f:0)),ice,open,ends,t=>{float up=Ease(t,open,1.02f+lag);float l=t-1.74f;var tip=s.Resisted&&l>0?new Basis(x,-1.3f*Ease(t,1.74f,1.96f)):Basis.Identity;return Put(back-SZ*(2.5f*size*(1-up)),tip*look,size);},.1f,s.Resisted?.2f:.36f);
            // The lid is hinged on their left, and shuts all at once.
            Flesh(f,null,"Coffin lid",()=>Of("coffin lid",IceLid,new(-.1f,-.6f,-.1f),new(.12f,.6f,2.2f),.0235f,p=>new(CoffinPlan(p.Y,p.Z)<-.1f&&MathF.Abs(p.Z-.92f)<.09f?.5f:0,p.Z>1.7f?.8f:.2f,0)),ice,open+.04f,ends,t=>{float up=Ease(t,open,1.02f+lag);float ang=t<shut?2.05f*(1-MathF.Pow(Math.Clamp((t-1.4f)/(shut-1.4f),0,1),2.4f))+.08f*MathF.Sin(t*9)*(t<1.4f?1:0):.05f*MathF.Abs(MathF.Sin((t-shut)*40))*MathF.Exp(-9*(t-shut));if(s.Resisted&&t>1.72f)ang=2.6f*Ease(t,1.72f,1.9f);var hinge=back+look*new Vector3(.34f,.5f,0)*size;var b=new Basis(SZ,ang)*look;return Put(hinge-SZ*(2.5f*size*(1-up))-b*new Vector3(0,.5f,0)*size,b,size);},.1f,s.Resisted?.2f:.36f,(q,t)=>q.SetShaderParameter("ember",.3f+1.1f*Near(MathF.Abs(t-shut),.2f)));
            TurfKick(f,foot+SZ*.05f,open+.1f,7,1.1f);HcBurst(c,HcWorld(m),shut,3.6f,8);Pop(f.Light("Lid shuts",chest+fh*.6f+face*.5f,3.6f,pale,Surface.Starburst,1),shut-.01f,.19f);Stagger(c,m,shut,fh,-.12f,.06f,.5f);HcLamp(f.Hub("Coffin lamp",chest),c,cold,5,2f,shut-.02f,2.3f);Brief(f.Floor("Coffin breath",foot+SZ*.08f,3.8f,cold,Surface.Wave,.9f),shut,.42f,.3f);
            for(int j=0;j<10;j++){var o=x.Rotated(face,j*.628f+row);var chip=Lit(f.Limb("Ice chip",chest+o*.2f,chest+o*.42f,.11f,j%2==0?pale:cold,Surface.Mint,kind:Shape.Cone),.35f);Arc(chip,chest+fh*.5f+o*.4f,(foot+o*(1f+.1f*(j%4)))with{Z=.06f},.35f,8);Brief(chip,shut+.005f*j,.46f);}
            if(!s.Resisted){for(int j=0;j<6;j++){int jj=j;var p=foot+x*(.24f*(j-2.5f))+fh*.42f;HcGrow(Lit(f.Limb("Rime spur",p with{Z=.04f},p+x*(.05f*(j-2.5f))+SZ*(.34f+.15f*((j*3)%4)),.13f,j%2==0?CryptIcePale:cold,Surface.Mint,kind:Shape.Cone),.25f),shut+.03f*j,.1f,2.6f,.3f);}}
        }
        return 0;
    }

    // ── Rattletrap · the bone mousetrap ──────────────────────────────────────
    static float TrapBoard(Vector3 p)
    {
        // Lies in XY. The hinge is across the middle, the catch at -X.
        float d=Slab(p,new(0,0,0),new(1.35f,.62f,.07f),.03f)+.007f*MathF.Sin(p.Y*42+MathF.Sin(p.X*4));foreach(float y in new[]{-.21f,.21f})d=Bite(d,Slab(p,new(0,y,.08f),new(1.4f,.012f,.03f),.005f),.008f);foreach(float x in new[]{-1.15f,1.15f})d=Join(d,Slab(p,new(x,0,.03f),new(.08f,.64f,.075f),.02f),.02f);foreach(int s in new[]{-1,1}){d=Join(d,Slab(p,new(0,s*.5f,.17f),new(.09f,.06f,.16f),.03f),.03f);foreach(int k in new[]{-1,1})d=Join(d,Egg(p,new(s*1.15f,k*.48f,.11f),new(.06f,.06f,.05f)),.015f);}
        for(int j=0;j<7;j++)d=Join(d,Hoop(p,new(0,-.33f+.11f*j,.2f),(SY+SX*.2f).Normalized(),.13f,.034f),.01f);return Join(d,SmallSkull(new Vector3(p.Z-.12f,p.Y,-(p.X-.62f)),.75f),.03f);
    }
    static float TrapBar(Vector3 p)
    {
        // Two thighs and a jaw across the end, hinged at the origin, reaching along +X.
        float d=1e6f;foreach(int s in new[]{-1,1})d=Math.Min(d,LongBone(p,new(.02f,s*.44f,0),new(1.42f,s*.44f,0),.05f+.03f*MathF.Pow(MathF.Abs(p.X-.72f),1.5f))+.006f*MathF.Sin(p.X*47)*MathF.Sin(p.Y*60+p.Z*50));float a=MathF.Atan2(p.Y,p.X-1.2f);d=Join(d,Chain(p,.06f,(new(1.3f,-.5f,.02f),.09f),(new(1.56f,-.42f,0),.1f),(new(1.74f,-.16f,-.02f),.11f),(new(1.74f,.16f,-.02f),.11f),(new(1.56f,.42f,0),.1f),(new(1.3f,.5f,.02f),.09f)),.05f);for(int j=0;j<9;j++){float b=-1.15f+.2875f*j;var o=new Vector3(1.2f+.5f*MathF.Cos(b),.5f*MathF.Sin(b),-.06f);d=Join(d,Rod(p,o,o+new Vector3(.02f*MathF.Cos(b),0,-.2f-.05f*((j+1)%2)),.05f,.016f),.015f);}return d+0*a;
    }
    float BoneTrap(Casting c)
    {
        c.Beats(.52f,.98f,1.44f,2.3f);
        const float hit=1.2f,latch=1.06f;
        var f=WakeRoom(c,2.48f);var s=CryptStudy!;bool lured=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var fh=(face with{Z=0}).Normalized();var over=(fh*.84f+x*(d.Dot(x)<0?-.54f:.54f)).Normalized();Color green=new("76f07a"),pale=new("e8ffd6"),dark=new("1f4a26");var bone=new RotSkin(new("8a7648"),CryptIron,green,new("2f8a3a"),.45f,5f,.4f,0,.25f,.04f);var board=Kept(new Color("6e4a2c"),CryptIron,green,.4f,.1f,.45f)with{Line=.01f};
        // The board slides in under them. The bar is lying on the far side, and it does not stay there.
        var hinge=(foot-over*.66f)with{Z=.1f};const float size=1.14f;var plank=Stand(over,SZ);float shake=lured?.02f:.012f;
        Vector3 Base(float t)=>hinge-over*(2.4f*(1-Ease(t,.08f,.42f)))+SZ*(shake*MathF.Sin(t*70)*Ease(t,.62f,1.0f)*(t<latch?1:0)+.16f*Crest((t-hit)/.14f));
        const float land=.6f;float Swing(float t){if(t<latch)return MathF.PI-.06f-.05f*MathF.Abs(MathF.Sin(t*40))*Ease(t,.7f,1.0f);if(t<hit)return Mathf.Lerp(MathF.PI-.06f,land,MathF.Pow((t-latch)/(hit-latch),1.9f));float l=t-hit;return land+.24f*MathF.Abs(MathF.Sin(l*17))*MathF.Exp(-6*l)-.2f*Ease(t,1.6f,1.84f);}
        Flesh(f,null,"Trap board",()=>Of("trap board",TrapBoard,new(-1.44f,-.74f,-.1f),new(1.44f,.74f,.42f),.0275f,p=>new(SkullGlow(new Vector3(p.Z-.12f,p.Y,-(p.X-.62f)),.75f),MathF.Abs(MathF.Abs(p.X)-1.15f)<.09f||MathF.Abs(p.X)<.18f?.95f:0,0)),board,.06f,2.12f,t=>Put(Base(t),plank,size),.16f,.32f,(q,t)=>q.SetShaderParameter("ember",.35f+.9f*Ease(t,.7f,1.05f)*(1-Ease(t,1.5f,1.9f))));
        Transform3D Bar(float t){float a=Swing(t);var w=over*MathF.Cos(a)+SZ*MathF.Sin(a);var up=over*MathF.Sin(a)-SZ*MathF.Cos(a);return Put(Base(t)+SZ*(.2f*size),Stand(w,-up),size);}
        Flesh(f,null,"Trap bar",()=>Of("trap bar",TrapBar,new(-.16f,-.7f,-.36f),new(1.92f,.7f,.2f),.0265f,p=>new(p.Z<-.1f&&p.X>1.3f?.8f:0,0,p.X<.1f?.4f:0)),bone,.08f,2.1f,Bar,.16f,.32f,(q,t)=>q.SetShaderParameter("ember",.3f+(lured?1.4f:.7f)*Near(MathF.Abs(t-hit),.22f)));
        InkStroke(f,"Trap throw",t=>Bar(t)*new Vector3(1.7f,0,0),t=>(latch,Math.Clamp(t,latch+.004f,hit)),face,x,lured?.34f:.2f,.22f,latch,hit+.26f,(pale,green,dark));if(lured)InkStroke(f,"Trap throw in",t=>Bar(t)*new Vector3(1.0f,0,0),t=>(latch,Math.Clamp(t,latch+.004f,hit)),face,x,.16f,.2f,latch,hit+.2f,(pale,green,dark));
        GraveDust(f,hinge,.3f,.8f,green);Pop(f.Light("Latch slips",hinge-over*1.4f+SZ*.3f+face*.3f,1.7f,pale,Surface.Spark,.95f),latch-.02f,.16f);
        // Bait. A foe that has already lost its temper steps right onto it.
        if(lured){var bait=f.Hub("Trap bait",default);HcSpan(bait,.3f,1.16f,.06f);bait.Animate=(p,l)=>{float t=l+bait.StartAt;p.Node.Position=foot+fh*.62f+SZ*(.62f+.06f*MathF.Sin(t*8));p.Node.Basis=Turned(p,new Basis(SZ,t*5));};HcSpan(On(Lit(f.Add("Bait coin",Shape.Cylinder,default,.36f,.07f,CryptGold,Surface.Bronze,Aim(SX)),.5f),bait),.3f,1.16f,.08f);HcSpan(On(f.Light("Bait shine",default,1.2f,green,Surface.Corona,.7f),bait),.3f,1.14f,.08f);}
        var spot=chest+over*.5f-SZ*.1f;HcBurst(c,HcWorld(m),hit,lured?5.2f:3.4f,lured?13:6);Pop(f.Light("Trap shuts",spot+face*.8f,lured?4.2f:2.8f,pale,Surface.Starburst,1),hit-.01f,.21f);Stagger(c,m,hit,over,lured?.42f:.2f,lured?.38f:.18f,.95f);HcLamp(f.Hub("Trap lamp",chest),c,green,6,lured?2.8f:1.6f,hit-.02f,1.9f);Slivers(f,spot+face*.3f,over,lured?1.8f:1.1f,lured?12:6,CryptBone,hit,.12f);
        if(lured){Pop(f.Light("Trap glow",spot+face*.7f,3.0f,green,Surface.Corona,.6f),hit+.02f,.3f);for(int j=0;j<9;j++){var o=x.Rotated(face,.35f+.31f*j);Brief(Lit(f.Limb("Trap ray",spot+face*.6f+o*.6f,spot+face*.6f+o*(1.45f+.4f*(j%2)),.18f,j%2==0?pale:green,Surface.Plain,kind:Shape.Cone),1f),hit+.004f*j,.2f);}}
        // Knuckles shake loose and rattle down.
        int loose=lured?16:7;for(int j=0;j<loose;j++){var o=SX.Rotated(SZ,j*2.4f);var from=Bar(hit)*new Vector3(1.1f+.05f*(j%6),(j%5-2)*.18f,0);var to=(foot+o*(.7f+.13f*(j%6))+fh*.4f)with{Z=.09f};var k=f.Limb("Knuckle",from,from+o*.17f,.1f,j%3==0?CryptBone.Lightened(.2f):CryptBone,Surface.Ivory);k.Path.AddRange([from,from.Lerp(to,.4f)+SZ*(.7f+.1f*(j%4)),from.Lerp(to,.75f)+SZ*.2f,to+SZ*.0f,to+o*.14f+SZ*.12f,to+o*.24f]);Brief(k,hit+.008f*j,.62f+.03f*(j%4));k.SwingDegrees=300;}
        return 0;
    }

    // ── Ossuary · the reliquary arches ───────────────────────────────────────
    static float Reliquary(Vector3 p)
    {
        // Stands in YZ and faces +X. Two posts of stacked bones, a pointed arch, a skull at the point.
        float d=1e6f;foreach(int s in new[]{-1,1}){d=Math.Min(d,Slab(p,new(0,s*.86f,.09f),new(.24f,.22f,.09f),.03f));for(int j=0;j<4;j++)foreach(int k in new[]{-1,1})d=Join(d,LongBone(p,new(k*.07f,s*.86f-.07f*k,.24f+.34f*j),new(k*.07f,s*.86f-.07f*k,.5f+.34f*j),.048f),.015f);d=Join(d,Slab(p,new(0,s*.86f,1.6f),new(.17f,.17f,.05f),.02f),.02f);}
        // The arch is two arcs that lean on each other.
        float yy=MathF.Abs(p.Y);var q=new Vector2(yy+.62f,p.Z-1.62f);float arc=MathF.Abs(q.Length()-1.48f)-.075f;float arch=p.Z>1.58f?MathF.Max(new Vector2(arc,MathF.Abs(p.X)-.1f).Length()*0+MathF.Max(arc,MathF.Abs(p.X)-.12f),1.62f-p.Z):1e6f;d=Join(d,arch,.03f);
        for(int j=0;j<5;j++){float a=.12f+.16f*j;var o=new Vector3(0,1.6f*MathF.Cos(a)-.62f,1.62f+1.6f*MathF.Sin(a));d=Join(d,Chain(p with{Y=yy},.02f,(o-new Vector3(0,.1f*MathF.Cos(a),.1f*MathF.Sin(a)),.05f),(o+new Vector3(0,.04f,.05f),.045f),(o+new Vector3(0,.02f,.16f),.012f)),.02f);}
        d=Join(d,SmallSkull(p-new Vector3(.08f,0,3.0f),1.05f),.04f);foreach(int s in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(0,s*.86f,1.62f),.07f),(new(0,s*.9f,1.95f),.05f),(new(0,s*.9f,2.3f),.01f)),.03f);return d;
    }
    static ArrayMesh ReliquaryMesh()=>Of("reliquary arch",Reliquary,new(-.32f,-1.12f,-.02f),new(.42f,1.12f,3.34f),.0315f,p=>{bool gilt=MathF.Abs(p.Z-1.6f)<.07f||p.Z<.18f||p.Z>1.7f&&p.Z<2.75f&&MathF.Abs(new Vector2(MathF.Abs(p.Y)+.62f,p.Z-1.62f).Length()-1.48f)>.05f;return new(SkullGlow(p-new Vector3(.08f,0,3.0f),1.05f),gilt?.95f:0,0);});
    static float GraveTaper(Vector3 p){float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float d=MathF.Max(r-.075f-.014f*MathF.Max(0,MathF.Sin(a*3+p.Z*5)),MathF.Abs(p.Z-.2f)-.2f);return Join(d,MathF.Max(r-.15f,MathF.Abs(p.Z)-.025f),.03f);}
    float ReliquaryLine(Casting c)
    {
        c.Beats(.68f,1.32f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color gold=new("ffcb5c"),white=new("fff4d2"),amber=new("ff9a30");var bone=new RotSkin(CryptBone,CryptGold,gold,new("c07a18"),.35f,5f,.35f,.15f,.25f,.035f);var wax=new RotSkin(new("c9b48c"),new("a58a58"),amber,new("c06a14"),.3f,4f,.4f,0,.1f,.02f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var crown=HcCrown(c,m);float lag=.1f*row;float size=Math.Clamp(crown.Z/2.5f,.66f,1.02f);var back=foot-fh*.55f;back.Z=0;var look=Stand(fh,SZ);
            // Built from the ground, course by course, round each friend.
            Flesh(f,null,"Reliquary",ReliquaryMesh,bone,.1f+lag,2.62f,t=>Put(back-SZ*(3.4f*size*(1-Ease(t,.1f+lag,.78f+lag))),look,size),.05f,.36f,(q,t)=>q.SetShaderParameter("ember",.2f+1.2f*Near(MathF.Abs(t-hit),.3f)));
            GraveDust(f,back,.14f+lag,.8f,gold);HcGrow(f.Floor("Reliquary bed",back+SZ*.05f,2.4f,SodDark,Surface.Fracture,1),.1f+lag,.14f,2.56f,.35f);
            // Four tapers catch, one after another.
            for(int j=0;j<4;j++){int jj=j;float lit=.92f+.13f*j+.03f*row;var seat=foot+look*new Vector3(.1f+(j is 1 or 2?.5f:0),new[]{-.92f,-.5f,.5f,.92f}[j],0)*size+SZ*.03f;Flesh(f,null,"Taper",()=>Of("grave taper",GraveTaper,new(-.18f,-.18f,-.04f),new(.18f,.18f,.42f),.0165f,p=>new(p.Z>.33f?.7f:0,p.Z<.04f?.9f:0,0)),wax,.62f+.05f*j+lag*.6f,2.6f,t=>Put(seat-SZ*(.4f*(1-Ease(t,.62f+.05f*jj+lag*.6f,.84f+.05f*jj+lag*.6f))),look,1.05f),.08f,.3f);
                var tip=seat+SZ*.44f;Pop(f.Light("Taper lights",tip+face*.2f,1.0f,white,Surface.Starburst,.9f),lit-.01f,.16f);InkStroke(f,"Taper flame",t=>{float u=Math.Clamp((t-lit)/.06f,0,1);return tip+SZ*(.3f*u)+x*(.03f*MathF.Sin(t*15+jj)*u);},t=>(lit,Math.Clamp(t,lit+.004f,lit+.06f)),face,SZ,.11f,2.2f,lit,2.58f,(white,gold,amber));}
            // The flames lean in, and the arch is full of light.
            for(int j=0;j<4;j++){float at=1.32f+.03f*j;var from=foot+look*new Vector3(.3f,new[]{-.92f,-.5f,.5f,.92f}[j],0)*size+SZ*.5f;var to=back+SZ*(2.2f*size)+fh*.1f;InkStroke(f,"Taper light",t=>{float u=Math.Clamp((t-at)/.22f,0,1);return from.Lerp(to,u)+x*(MathF.Sign(from.Dot(x)-to.Dot(x))*.25f*Crest(u));},t=>(Math.Clamp(t-.14f,at,at+.216f),Math.Clamp(t,at+.004f,at+.22f)),face,x,.1f,.2f,at,at+.4f,(white,gold,amber));}
            for(int j=0;j<7;j++){float a=.42f+.38f*j;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var from=back+SZ*(1.62f*size)+fh*.1f;HcGrow(Lit(f.Limb("Arch glory",from+o*(.25f*size),from+o*((j%2==0?1.0f:.8f)*size),.085f,j%2==0?gold:amber,Surface.Plain,kind:Shape.Cone),.8f),hit+.012f*j,.1f,2.3f,.35f);}
            Pop(f.Light("Arch lit",back+SZ*(1.7f*size)+fh*.3f,3.2f,gold,Surface.Corona,.85f),hit-.01f,.6f);Pop(f.Light("Arch star",back+SZ*(3.0f*size)+face*.4f,2.2f,white,Surface.Starburst,1),hit-.01f,.22f);HcLamp(f.Hub("Arch lamp",back+SZ*1.6f+fh*.8f),c,gold,5,2.2f,hit-.02f,2.4f);
            var ring=HcGrow(f.Add("Arch ward",Shape.Torus,foot+SZ*.35f,1.85f,1.85f,gold,Surface.Plain,Aim(SZ)),hit+.04f,.16f,2.5f,.3f);ring.Thickness=.045f;Lit(ring,.9f);Brief(f.Floor("Arch ring",foot+SZ*.07f,3.0f,gold,Surface.Wave,.9f),hit,.45f,.3f);
        }
        return 0;
    }

    // ── Dead Man's Grip · the arm with too many elbows ───────────────────────
    static float Forearm(Vector3 p)
    {
        // Elbow at the origin, wrist at +X.
        float d=Math.Min(Chain(p,.04f,(new(0,-.05f,0),.1f),(new(.3f,-.09f,.02f),.055f),(new(.75f,-.075f,0),.05f),(new(1f,-.04f,0),.075f)),Chain(p,.04f,(new(-.05f,.06f,0),.09f),(new(.3f,.08f,-.02f),.045f),(new(.75f,.07f,0),.045f),(new(1f,.05f,0),.065f)));return Join(d,Chain(p,.03f,(new(-.08f,0,.06f),.09f),(new(-.17f,0,.16f),.03f)),.04f);
    }
    static float DeadHand(Vector3 p,bool shut)
    {
        // Wrist at the origin, fingers along +X, palm down.
        float d=Join(Egg(p,new(.06f,0,0),new(.16f,.15f,.09f)),Egg(p,new(.04f,.07f,.02f),new(.09f,.08f,.08f)),.03f);for(int j=0;j<4;j++){float y=(j-1.5f)*.11f,l=1-.09f*MathF.Abs(j-1.3f);var k=new Vector3(.42f*l,y*1.5f,.05f);d=Join(d,Rod(p,new(.1f,y*.8f,.01f),k,.036f,.034f),.02f);d=Join(d,Egg(p,k,Vector3.One*.058f),.02f);
            var a=shut?k+new Vector3(.2f,-.0f,-.16f):k+new Vector3(.27f*l,y*.35f,.05f);var b=shut?k+new Vector3(.1f,0,-.4f):a+new Vector3(.2f*l,y*.2f,-.03f);var e=shut?k+new Vector3(-.14f,0,-.44f):b+new Vector3(.14f*l,y*.1f,-.1f);d=Join(d,Rod(p,k,a,.038f,.034f),.012f);d=Join(d,Egg(p,a,Vector3.One*.05f),.015f);d=Join(d,Rod(p,a,b,.034f,.03f),.012f);d=Join(d,Rod(p,b,e,.034f,.008f),.012f);}
        var t0=new Vector3(.1f,.16f,-.02f);var t1=shut?new Vector3(.3f,.24f,-.18f):new Vector3(.3f,.38f,-.02f);var t2=shut?new Vector3(.34f,.06f,-.36f):new Vector3(.48f,.46f,-.04f);return Join(d,Chain(p,.015f,(t0,.05f),(t1,.042f),(t2,.012f)),.03f);
    }
    float ManyElbows(Casting c)
    {
        c.Beats(.68f,1.34f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=CryptStudy!;int m=s.Foe,dead=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var bed=HcFoot(c,dead)+SZ*.2f;var fh=(face with{Z=0}).Normalized();var to=(foot-bed)with{Z=0};float span=to.Length();to=to.Normalized();
        Color violet=new("a855ff"),pale=new("eed8ff"),night=new("241038");var bone=new RotSkin(CryptBone.Darkened(.12f),CryptBoneDark,violet,new("4a0f9a"),.5f,5f,.4f,0,.35f,.05f);
        // The arm comes out of the fallen friend and goes on having elbows until it gets there.
        const int n=8;var goal=chest-to*.62f+SZ*.15f+fh*.15f;var joints=new Vector3[n+1];joints[0]=bed;joints[n]=goal;var side=SZ.Cross(to);for(int j=1;j<n;j++){float u=j/(float)n;joints[j]=(bed.Lerp(goal,u)with{Z=j%2==1?1.35f+.2f*MathF.Sin(j*2.1f):.16f})+side*(.24f*MathF.Sin(j*1.9f));}
        joints[n-1]=joints[n-1]with{Z=MathF.Max(1.5f,goal.Z+.55f)};float When(int j)=>.26f+.125f*j;
        float Drag(float t)=>.5f*Tug(t,hit+.03f,.95f);
        Vector3 Joint(int j,float t){var rest=joints[j]-to*(Drag(t)*j/n);if(j==n&&t<hit-.02f){float u=Math.Clamp((t-1.36f)/(hit-1.38f),0,1);rest=(goal-to*.7f+SZ*.55f).Lerp(goal,u*u);}float w=j%2==1?.07f:.02f;return rest+SZ*(w*MathF.Sin(t*9+j*1.7f));}
        for(int j=0;j<n;j++){int jj=j;float go=When(j);float len0=(joints[j+1]-joints[j]).Length();
            Flesh(f,null,"Next forearm",()=>Of("dead forearm",Forearm,new(-.24f,-.19f,-.12f),new(1.1f,.19f,.22f),.0215f,p=>new(p.X is >.12f and <.88f&&MathF.Abs(p.Y)<.035f?.7f:p.X<.02f&&p.Z>.02f?.55f:0,p.X<.1f||p.X>.92f?.35f:0,0)),bone,go,2.3f+.04f*(n-j),t=>{
                // Each one folds out of the last elbow.
                var a=Joint(jj,t);var b=Joint(jj+1,t);float u=Ease(t,go,go+.13f);var w=(b-a);float len=w.Length();w/=len;var fold=new Basis(w.Cross(SZ).Normalized(),(1-u)*2.6f);w=fold*w;var y=SZ.Cross(w).Normalized();var basis=new Basis(w,y,w.Cross(y));return new(basis*Basis.FromScale(new Vector3(len*(.3f+.7f*u),1.25f,1.25f)),a);
            },.05f,.3f,(q,t)=>q.SetShaderParameter("ember",.3f+1.1f*Near(MathF.Abs(t-go-.1f),.12f)+.9f*Near(MathF.Abs(t-hit),.2f)));
            if(j>0&&j%2==0){var tap=joints[j]with{Z=.06f};GraveDust(f,tap,go+.1f,.4f,violet);TurfKick(f,tap,go+.1f,5,.6f);}if(j>0){Pop(f.Light("New elbow",joints[j]+face*.3f,1.0f,pale,Surface.Spark,.9f),go-.01f,.14f);}
        }
        Basis Palm(float t){var a=Joint(n-1,t);var w=(Joint(n,t)-a).Normalized().Lerp(to,.6f).Normalized();var y=SZ.Cross(w).Normalized();return new(w,y,w.Cross(y));}
        float arrive=When(n-1)+.1f;foreach(bool shut in new[]{false,true}){bool k=shut;Flesh(f,null,"Dead hand",()=>Of("dead hand "+k,p=>DeadHand(p,k),new(-.14f,-.42f,-.56f),new(1.08f,.56f,.2f),.0205f,p=>new(p.X>(k?.4f:.75f)?.6f:MathF.Abs(p.X-.1f)<.05f?.5f:0,0,0)),bone,k?hit-.01f:.18f,k?2.4f:hit-.01f,t=>{int at=Math.Clamp((int)((t-.26f)/.125f)+1,1,n);if(!k&&t<arrive){float u=Ease(t,When(at-1),When(at-1)+.13f);var a=Joint(at-1,t);var b=Joint(at,t);var w=(b-a).Normalized();var y=SZ.Cross(w).Normalized();return Put(a.Lerp(b,t<.26f?0:u),new Basis(w,y,w.Cross(y)),1.35f);}return Put(Joint(n,t),Palm(t),1.35f);},k?.01f:.1f,k?.32f:.01f,(q,t)=>q.SetShaderParameter("ember",.4f+1.2f*Near(MathF.Abs(t-hit),.2f)));}
        HcGrow(f.Floor("Fallen light",bed with{Z=.05f},2.4f,violet,Surface.Corona,.8f),.08f,.24f,2.1f,.4f);HcLamp(f.Hub("Fallen lamp",bed+SZ*.8f),c,violet,4,1.6f,.1f,1.3f);
        // Awake, it takes the shield off first and throws it away.
        if(s.Improved){var plate=chest-to*.35f+fh*.2f;const float pluck=1.46f;HcGrow(f.Light("Killer's shield",chest+face*.3f,3.0f,AquaEdge,Surface.Corona,.8f),.16f,.2f,pluck,.02f);for(int j=0;j<9;j++){var o=x.Rotated(face,j*.698f);var shard=Lit(f.Limb("Shield shard",plate+o*.3f,plate+o*.72f,.2f,j%2==0?AquaEdge:pale,Surface.Mint,kind:Shape.Cone),.6f);Arc(shard,plate+o*.5f,(foot+o*(1.2f+.12f*(j%4))-to*.4f)with{Z=.06f},.5f,8);Brief(shard,pluck+.004f*j,.5f);}Pop(f.Light("Shield goes",plate+face*.6f,3.2f,AquaEdge,Surface.Starburst,1),pluck-.01f,.16f);}
        HcBurst(c,HcWorld(m),hit,4.5f,10);Pop(f.Light("Grip shuts",goal+to*.5f+face*.8f,4.2f,pale,Surface.Starburst,1),hit-.01f,.21f);Slivers(f,goal+to*.4f+face*.2f,to,1.5f,9,violet,hit,.11f);HcLamp(f.Hub("Grip lamp",chest),c,violet,6,2.6f,hit-.02f,2.2f);Stagger(c,m,hit+.03f,-to,.5f,.3f,.95f);
        return 0;
    }
}
