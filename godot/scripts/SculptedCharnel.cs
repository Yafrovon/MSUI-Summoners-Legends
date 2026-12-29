using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Grave Ghoul's casts. It lives off a churchyard: broken monuments, finger bones, other people's teeth and food gone bad.
public partial class Valley
{
    public MarshalCase? GhoulStudy;
    static readonly Color GhoulMarble=new("716c60"),GhoulLichen=new("59683a"),GhoulWisp=new("8dffb8"),GhoulPale=new("eafff0"),GhoulDeep=new("143d30"),GhoulBone=new("8f8163"),GhoulMarrow=new("bfae84"),GhoulHide=new("6b4a3c"),GhoulBrass=new("8a6426"),GhoulGold=new("ffc84a"),GhoulGum=new("7c3a42"),GhoulBronze=new("4a4a32");
    static readonly (Color,Color,Color) GhoulInk=(GhoulPale,GhoulWisp,GhoulDeep);
    static RotSkin Ghoulish(Color body,Color second,Color glow,float ember=.35f,float grain=1.4f,float gloss=.08f,float metal=0)=>new(body,second,glow,glow.Darkened(.3f),ember,grain,gloss,metal,.2f,.008f);

    // ── Rend · the angel's broken wing ───────────────────────────────────────
    static Vector3 WingArm(float u)=>u<.5f?new Vector3(0,0,.1f).Lerp(new(-.3f,0,.95f),u*2):new Vector3(-.3f,0,.95f).Lerp(new(.12f,0,1.75f),u*2-1);
    static (Vector3 Root,Vector3 Way,float Long) WingQuill(int j){float u=j/10f;float a=-1.0f+2.05f*u;return(WingArm(u),new(MathF.Cos(a),0,MathF.Sin(a)),.55f+.75f*u);}
    static float AngelWing(Vector3 p)
    {
        // Marble. The shoulder is broken off below the origin, the feathers point along +X and up, Y is the thickness.
        var q=new Vector3(p.X,p.Y*2.4f,p.Z);float d=Chain(p,.05f,(new(.02f,0,-.3f),.1f),(new(0,0,.1f),.13f),(new(-.3f,0,.95f),.12f),(new(.12f,0,1.75f),.055f));
        for(int j=0;j<11;j++){var (a,way,l)=WingQuill(j);var r=q-SY*(.14f*(j%2==0?1:-1));d=Join(d,Chain(r,.02f,(a,.12f),(a+way*l*.6f,.18f),(a+way*l*.9f,.12f),(a+way*l,.03f))*.5f,.012f);}
        for(int j=0;j<9;j++){float u=(j+.5f)/9;var a=WingArm(u);float b=-1.0f+2.0f*u;var way=new Vector3(MathF.Cos(b),0,MathF.Sin(b));foreach(int k in new[]{-1,1})d=Join(d,Chain(q-SY*(.3f*k),.02f,(a,.12f),(a+way*.34f,.15f),(a+way*.54f,.04f))*.5f,.01f);}
        return Bite(d,Slab(p,new(0,0,-.34f),new(.3f,.3f,.09f+.05f*MathF.Sin(p.X*22)*MathF.Cos(p.Y*17)),.01f),.01f);
    }
    static Color WingPaint(Vector3 p)
    {
        float best=9;for(int j=0;j<11;j++){var (a,way,l)=WingQuill(j);var r=new Vector3(p.X,0,p.Z)-a;float h=Math.Clamp(r.Dot(way),0,l);best=MathF.Min(best,(r-way*h).Length()+(h<.4f?.2f:0));}
        return new(best<.02f||p.Z<-.2f?.7f:0,MathF.Sin(p.X*6+p.Z*3)*MathF.Sin(p.Z*7)>.55f?.8f:0,best is >.07f and <.12f?.6f:0);
    }
    static float StoneQuill(Vector3 p)
    {
        var q=new Vector3(p.X,p.Y*2.4f,p.Z);float d=Chain(q,.02f,(new(0,0,-.5f),.02f),(new(.02f,0,-.15f),.15f),(new(.03f,0,.25f),.2f),(new(-.02f,0,.6f),.04f))*.5f;return Bite(d,Rod(p,new(-.2f,0,.36f),new(.02f,0,.3f),.012f,.002f),.01f);
    }
    float StoneWing(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};AfterBodies(f);var s=GhoulStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();var up=(SZ-face*face.Z).Normalized();
        var marble=Ghoulish(GhoulMarble,GhoulLichen,GhoulGold,.4f,2.2f,.12f);
        // It is held by the stump, goes back over the shoulder and comes down feathers first.
        float Lean(float t)=>-.5f-.75f*Ease(t,.3f,.62f)+3.0f*MathF.Pow(Math.Clamp((t-.62f)/(.84f-.62f),0,1),1.7f);
        Vector3 Fist(float t)=>Runner(c)+SZ*(1.55f+.3f*Ease(t,.3f,.6f)-.35f*Ease(t,.66f,.8f))+far*(.1f+.35f*Ease(t,.64f,.8f))+fh*.45f;
        Basis Set(float t){float a=Lean(t);return Stand(far*MathF.Cos(a)-up*MathF.Sin(a),up*MathF.Cos(a)+far*MathF.Sin(a));}
        Flesh(f,null,"Angel's wing",()=>Of("ghoul wing",AngelWing,new(-.56f,-.3f,-.46f),new(1.5f,.3f,3.1f),.0285f,WingPaint),marble,.05f,.9f,t=>Put(Fist(t),Set(t),.86f*(.4f+.6f*Ease(t,.05f,.26f))),.1f,.05f,(q,t)=>q.SetShaderParameter("ember",.2f+.5f*Ease(t,.4f,hit)));
        foreach(float along in new[]{1.0f,1.55f,2.05f})InkStroke(f,"Feather edge",t=>Fist(t)+Set(t)*new Vector3(.62f,0,along),t=>(Math.Clamp(t-.1f,.6f,.836f),Math.Clamp(t,.604f,.84f)),face,SZ,.14f,.2f,.6f,1.04f,(GhoulPale,GhoulGold,new("5a3c10")));
        var blow=chest+face*.35f;HcBurst(c,HcWorld(m),hit,4.6f,10);Pop(f.Light("Wing lands",blow+face*.4f,3.4f,GhoulPale,Surface.Starburst,1),hit-.01f,.17f);Slivers(f,blow,far,1.4f,9,GhoulMarble.Lightened(.2f),hit,.12f);Stagger(c,m,hit,far,.26f,.32f,.8f);HcLamp(f.Hub("Wing lamp",chest+fh*1.1f),c,GhoulGold,4,.7f,hit-.02f,1.3f);
        // It breaks. The feathers fly on and stand in the turf like little headstones.
        for(int j=0;j<8;j++){int jj=j;float a=-.7f+j*.42f;var o=(far*MathF.Cos(a)+fh*(MathF.Sin(a)*.9f)).Normalized();float land=hit+.24f+.03f*(j%4);var from=blow+up*(.45f-.12f*j)+far*.2f;var to=(foot+o*(.95f+.3f*(j%3)))with{Z=.42f};float turn=(j%2==0?1:-1)*(7+j%3);
            Flesh(f,null,"Stone feather",()=>Of("ghoul quill",StoneQuill,new(-.3f,-.16f,-.6f),new(.32f,.16f,.74f),.0215f,p=>new(MathF.Abs(p.X-.02f)<.02f?.7f:0,p.Z<-.1f&&MathF.Sin(p.Z*19)>.4f?.7f:0,0)),marble,hit,1.7f-.02f*j,t=>{float u=Math.Clamp((t-hit)/(land-hit),0,1);var p=from.Lerp(to,u)+SZ*(.75f*Crest(u));var rest=new Basis(face,.2f*((jj%3)-1))*Stand(x,-SZ);var b=t<land?new Basis((o+SZ*.3f).Normalized(),turn*(t-land))*rest:rest;return Put(p-SZ*(.5f*Ease(t,1.5f,1.7f)),b*new Basis(SY,.05f*MathF.Sin((t-land)*50)*(t>land?MathF.Exp(-9*(t-land)):0)),.86f+.12f*(jj%3));},.01f,.14f);
            TurfKick(f,to with{Z=.04f},land,3,.35f);}
        return 0;
    }

    // ── Claw Flay · the finger-bone lash ─────────────────────────────────────
    static float FingerBone(Vector3 p)
    {
        float d=Chain(p,.05f,(new(0,0,0),.15f),(new(0,0,.24f),.085f),(new(0,0,.7f),.075f),(new(0,0,.96f),.12f));foreach(int k in new[]{-1,1})d=Join(d,Egg(p,new(.07f*k,0,1.0f),new(.09f,.11f,.09f)),.02f);return Bite(d,Rod(p,new(0,-.2f,1.08f),new(0,.2f,1.08f),.05f,.05f),.03f);
    }
    static float FingerClaw(Vector3 p)=>Join(Chain(p,.04f,(new(0,0,0),.15f),(new(.02f,0,.3f),.12f),(new(.1f,0,.72f),.075f),(new(.3f,0,1.1f),.008f)),Hoop(p,new(0,0,.1f),SZ,.12f,.05f),.03f);
    static float BoneHaft(Vector3 p)
    {
        // A shin bone with a rag round the grip and a cuff the tails hang from.
        float d=Chain(p,.06f,(new(0,0,-.55f),.13f),(new(.02f,0,-.3f),.075f),(new(.03f,0,.2f),.07f),(new(0,0,.5f),.12f));foreach(int k in new[]{-1,1})d=Join(d,Egg(p,new(.09f*k,0,-.6f),new(.09f,.1f,.09f)),.03f);
        for(int j=0;j<5;j++)d=Join(d,Hoop(p,new(.02f,0,-.24f+.09f*j),(SZ+SX*.3f).Normalized(),.075f,.032f),.012f);return Join(d,Hoop(p,new(0,0,.52f),SZ,.13f,.045f),.02f);
    }
    float BoneLash(Casting c)
    {
        c.Beats(.5f,.78f,1.38f,1.92f);
        const float hit=.98f,second=1.31f;
        var f=WakeRoom(c,2.08f);AfterBodies(f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();var up=(SZ-face*face.Z).Normalized();
        var bone=Ghoulish(GhoulBone,new("3f3a26"),GhoulWisp,.35f,1.6f,.12f);
        Vector3 Way(float a)=>up*MathF.Cos(a)+far*MathF.Sin(a);
        float Swing(float t)=>t<1.06f?-.9f-.9f*Ease(t,.34f,.7f)+4.1f*Ease(t,.7f,1.0f):2.3f-3.6f*Ease(t,1.1f,1.42f);
        Vector3 Fist(float t)=>Runner(c)+SZ*(1.6f+.25f*Ease(t,.3f,.66f)-.3f*Ease(t,.72f,.98f)+.35f*Ease(t,1.12f,1.36f))+far*(.4f*Ease(t,.7f,.95f))+fh*.45f;
        Flesh(f,null,"Shin bone haft",()=>Of("ghoul haft",BoneHaft,new(-.24f,-.18f,-.74f),new(.24f,.18f,.66f),.0195f,p=>new(p.Z>.46f?.5f:0,p.Z is >-.32f and <.2f?.85f:0,0)),bone,.06f,1.78f,t=>{var z=Way(Swing(t+.02f));return Put(Fist(t),Stand(face.Cross(z),z),.74f);},.14f,.18f);
        const float link=.31f;
        // Every joint follows the one before it a moment later.
        Vector3 Joint(int tail,int k,float t){float fan=(tail-2)*(.09f+.13f*(1-Ease(t,.72f,.94f))+.1f*Near(MathF.Abs(t-1.08f),.1f));var p=Fist(t)+Way(Swing(t+.02f))*.5f+face*((tail-2)*.05f);for(int j=0;j<k;j++)p+=Way(Swing(t-.013f*(j+1))+fan*(1+.12f*j)+.1f*MathF.Sin(t*17+tail+j)*(1-Ease(t,.7f,.8f)))*link;return p;}
        for(int tail=0;tail<5;tail++){int q=tail;for(int k=0;k<6;k++){int kk=k;bool claw=k==5;
            Flesh(f,null,claw?"Finger claw":"Finger bone",()=>claw?Of("ghoul claw",FingerClaw,new(-.2f,-.2f,-.18f),new(.4f,.2f,1.2f),.0245f,p=>new(p.Z>.5f?.55f:0,p.Z>.24f?.9f:0,0)):Of("ghoul finger",FingerBone,new(-.22f,-.2f,-.2f),new(.22f,.2f,1.14f),.0235f,p=>new(p.Z is <-.04f or >1.0f?.55f:0,MathF.Sin(p.Z*9+q)>.8f?.6f:0,0)),bone,.12f+.03f*k,1.74f-.02f*k,t=>{var a=Joint(q,kk,t);var b=Joint(q,kk+1,t);var z=(b-a).Normalized();float g=claw?.36f:link;return new(Stand(face.Cross(z)*(Swing(t)>0&&t>1.06f?-1:1),z)*Basis.FromScale(new Vector3(.36f,.36f,g)),a);},.05f,.14f,(p,t)=>p.SetShaderParameter("ember",.2f+.6f*Near(MathF.Abs(t-hit),.14f)+.6f*Near(MathF.Abs(t-second),.14f)));}
            if(tail%2==0)foreach(bool back in new[]{false,true}){float a=back?1.12f:.76f,b=back?1.42f:1.03f;InkStroke(f,"Lash trail",t=>Joint(q,6,t),t=>(Math.Clamp(t-.075f,a,b-.004f),Math.Clamp(t,a+.004f,b)),face,SZ,.055f,.17f,a,b+.18f,GhoulInk);}}
        foreach(var (at,sign,n) in new[]{(hit,1,0),(second,-1,1)}){
            var p=chest+face*.42f;Pop(f.Light("Lash lands",p+face*.2f,n==0?2.8f:3.4f,GhoulPale,Surface.Starburst,1),at-.01f,.16f);HcBurst(c,HcWorld(m),at,n==0?3.6f:4.6f,8);Stagger(c,m,at,far*sign,.16f,.26f*sign,.32f+.3f*n);
            for(int j=0;j<5;j++){float o=(j-2)*.17f;var run=(far*sign+up*(sign*-.62f)).Normalized();var side=run.Cross(face).Normalized();var mid=p+side*o;Scored(f,"Claw line",[mid-run*(.5f-.05f*MathF.Abs(j-2)),mid+side*.05f,mid+run*(.5f-.05f*MathF.Abs(j-2))],.055f,j%2==0?GhoulWisp:GhoulPale,at+.008f*j,.05f,n==0?.18f:.24f);}
            Slivers(f,p,far*sign,1.1f,5,GhoulMarrow,at,.09f);}
        Spatter(f,chest,far*-.6f,8,second,.9f,MoonRot,new("35501a"));HcLamp(f.Hub("Lash lamp",chest+fh*1.1f),c,GhoulWisp,4,.6f,hit-.02f,1.6f);
        return 0;
    }

    // ── Howl · the skin pipes ────────────────────────────────────────────────
    static float PipeBag(Vector3 p)
    {
        // A whole hide sewn shut: the legs are tied off, the seams stand up and it hangs heavy at the bottom.
        float d=Join(Egg(p,new(0,0,0),new(.52f,.27f,.34f)),Egg(p,new(.1f,0,-.14f),new(.38f,.24f,.28f)),.16f);foreach(var (a,b,r) in new[]{(new Vector3(-.36f,0,-.22f),new Vector3(-.52f,.02f,-.5f),.1f),(new(.4f,0,-.24f),new(.56f,-.03f,-.5f),.09f),(new(.42f,0,.1f),new(.72f,0,.24f),.11f)}){d=Join(d,Rod(p,a,b,r+.04f,r*.55f),.09f);d=Join(d,Hoop(p,a.Lerp(b,.72f),(b-a).Normalized(),r*.75f,.03f),.02f);d=Join(d,Egg(p,b,Vector3.One*(r*.8f)),.02f);}
        float seam=MathF.Abs(p.X+.12f*MathF.Sin(p.Z*7));d-=.022f*MathF.Exp(-900*seam*seam);foreach(int k in new[]{-1,1}){d=Join(d,Slab(p-new Vector3(.2f,.24f*k,.02f),default,new(.13f,.03f,.11f),.02f),.02f);d=Join(d,Slab((p-new Vector3(-.24f,.23f*k,-.08f)).Rotated(SY,.4f),default,new(.12f,.03f,.13f),.02f),.02f);}return d+.012f*MathF.Sin(p.X*15+p.Z*4)*MathF.Sin(p.Z*13);
    }
    static readonly (Vector3 At,Vector3 Way,float Long)[] PipeDrone=[(new(-.26f,.03f,.24f),new(-.42f,.1f,1),1.25f),(new(-.02f,-.02f,.3f),new(-.08f,-.05f,1),.95f),(new(.2f,.03f,.26f),new(.26f,.05f,1),.7f)];
    static float PipeBones(Vector3 p)
    {
        float d=1e9f;foreach(var (a,w,l) in PipeDrone){var way=w.Normalized();d=Join(d,Rod(p,a-way*.08f,a+way*(l*.5f),.075f,.06f),.02f);d=Join(d,Rod(p,a+way*(l*.5f),a+way*l,.05f,.045f),.02f);foreach(float h in new[]{.05f,.48f,.56f,.9f})d=Join(d,Hoop(p,a+way*(l*h),way,.055f,.034f),.015f);float along=(p-a).Dot(way);float r=(p-a-way*along).Length();float bell=MathF.Max(MathF.Abs(r-(.05f+.55f*MathF.Pow(Math.Clamp(along-l+.05f,0,.3f),1.35f)))-.024f,MathF.Max(l-.05f-along,along-l-.2f))*.7f;d=Join(d,bell,.02f);}
        d=Join(d,Chain(p,.02f,(new(.68f,0,.22f),.05f),(new(.86f,0,-.1f),.055f),(new(.98f,0,-.5f),.075f)),.02f);for(int j=0;j<4;j++)d=Bite(d,Egg(p,new(.83f+.035f*j,-.07f,-.04f-.1f*j),new(.03f,.04f,.03f)),.008f);return d;
    }
    static float HowlFace(Vector3 p)
    {
        // A head that is nearly all mouth, with a tail of torn breath. It looks along +X.
        float d=Join(Egg(p,new(0,0,.14f),new(.29f,.25f,.24f)),Egg(p,new(.08f,0,-.3f),new(.2f,.17f,.26f)),.16f);for(int j=0;j<7;j++){float b=j*.9f+.3f;var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));d=Join(d,Chain(p,.03f,(o*.17f+SX*-.05f,.09f),(o*(.27f+.05f*(j%2))+SX*-.4f,.05f),(o*(.2f+.12f*(j%3))+SX*(-.7f-.12f*(j%2)),.004f)),.05f);}d=Join(d,Chain(p,.08f,(new(-.12f,0,0),.24f),(new(-.55f,.04f,.1f),.17f),(new(-.95f,-.04f,.02f),.09f),(new(-1.4f,.05f,.16f),.006f)),.1f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.04f,(new(-.3f,.14f*k,-.05f),.09f),(new(-.7f,.27f*k,-.14f),.05f),(new(-1.08f,.3f*k,-.05f),.005f)),.06f);d=Bite(d,Egg(p,new(.24f,.115f*k,.17f),new(.14f,.075f,.085f)),.02f);d=Join(d,Rod(p,new(.27f,.03f*k,.24f),new(.17f,.2f*k,.36f),.035f,.02f),.03f);}
        return Bite(d,Egg(p,new(.24f,0,-.28f),new(.2f,.115f,.24f)),.025f);
    }
    float SkinPipes(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;float[] squeeze=[.26f,.44f,.62f];
        var f=WakeRoom(c,2.04f);int self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var hide=Ghoulish(GhoulHide,new("9a7a5a"),GhoulWisp,.35f,2.2f,.1f);var bone=Ghoulish(GhoulBone,new("2e2a1c"),GhoulWisp,.4f,1.4f,.14f);var breath=Ghoulish(new("1f5a48"),new("74b898"),GhoulPale,.5f,1.4f,.06f);
        var others=c.Marks.Where(m=>m!=self).ToArray();var lead=others.Length>0?((others.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/others.Length-HcFoot(c,self))with{Z=0}).Normalized():x;
        var at0=HcChest(c,self)+lead*1.15f+fh*.25f+SZ*.6f;var set=Stand(-x,SZ)*new Basis(SY,-.12f);const float size=.84f;
        float Press(float t)=>squeeze.Sum(q=>.34f*Tug(t,q,.17f));Vector3 At(float t)=>at0+SZ*(.05f*MathF.Sin(t*7)+.1f*Press(t)-1.1f*(1-Ease(t,.03f,.2f)));Basis Set(float t)=>set*new Basis(SY,.14f*Press(t)*MathF.Sin(t*40));
        Flesh(f,null,"Skin bag",()=>Of("ghoul bag",PipeBag,new(-.7f,-.42f,-.7f),new(.94f,.42f,.52f),.0245f,p=>{float seam=MathF.Abs(p.X+.12f*MathF.Sin(p.Z*7));bool patch=MathF.Abs(p.Y)>.16f&&(new Vector2(p.X-.2f,p.Z-.02f).Length()<.15f||new Vector2(p.X+.24f,p.Z+.08f).Length()<.16f);return new(seam<.045f&&MathF.Sin(p.Z*44)>-.2f?.85f:0,patch||seam<.03f?.85f:0,p.Z<-.3f?.4f:0);}),hide,.03f,1.8f,t=>{float g=Press(t);float full=.72f+.28f*Ease(t,.05f,.24f)-.16f*Ease(t,.62f,.8f);return new(Set(t)*Basis.FromScale(new Vector3(size*(1+.14f*g),size*full*(1+.3f*g),size*full*(1-g))),At(t));},.1f,.22f,(q,t)=>q.SetShaderParameter("ember",.2f+1.1f*Press(t)));
        Flesh(f,null,"Bone drones",()=>Of("ghoul drones",PipeBones,new(-.98f,-.34f,-.7f),new(1.18f,.34f,1.72f),.0255f,p=>{bool bell=false;foreach(var (a,w,l) in PipeDrone)bell|=(p-a).Dot(w.Normalized())>l-.02f;return new(bell?.65f:0,MathF.Sin(p.Z*21)>.75f?.7f:0,0);}),bone,.03f,1.8f,t=>Put(At(t),Set(t),size),.1f,.22f,(q,t)=>q.SetShaderParameter("ember",.25f+1.4f*Press(t)));
        var order=others.Append(self).Where(m=>c.Marks.Contains(m)).ToArray();
        for(int j=0;j<order.Length;j++){
            int jj=j,m=order[j];float go=squeeze[j%3];var (a,w,l)=PipeDrone[j%3];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);Vector3 Bell(float t)=>At(t)+Set(t)*(a+w.Normalized()*(l+.12f))*size;
            // Each squeeze lets one howl out. It flies up, turns once round its friend and goes in.
            Vector3 Road(float t){float u=Math.Clamp((t-go)/(hit-go),0,1);var b=Bell(go);if(u<.62f){float v=u/.62f;var over=crown+SZ*.55f-lead*.7f;return b.Lerp(over,Ease(v,0,1))+SZ*(1.1f*Crest(v));}float z=(u-.62f)/.38f;float ang=z*MathF.Tau;return (crown+SZ*.55f).Lerp(chest,z*z)-lead.Rotated(SZ,ang)*(.7f*(1-.75f*z));}
            Flesh(f,null,"Howl",()=>Of("ghoul howl",HowlFace,new(-1.5f,-.52f,-.68f),new(.42f,.52f,.56f),.0275f,p=>{bool eye=p.X>.06f&&new Vector2((MathF.Abs(p.Y)-.115f)/.075f,(p.Z-.17f)/.085f).Length()<1.02f;bool mouth=p.X>.02f&&new Vector2(p.Y/.115f,(p.Z+.28f)/.24f).Length()<1.02f;return new(eye?1:p.X<-.5f?.35f:0,mouth||eye?0:Ease(p.X,-.5f,.25f)*.9f,mouth?1:0);}),breath,go,hit+.04f,t=>{var v=(Road(t+.02f)-Road(t-.02f)).Normalized();v=(v*.7f+face).Normalized();var b=Stand(v,(SZ-v*v.Z).Normalized());float g=Ease(t,go,go+.14f)*(1-.55f*Ease(t,hit-.12f,hit+.04f));return Put(Road(t),b*new Basis(SX,.2f*MathF.Sin(t*22)),.86f*g);},.02f,.05f);
            foreach(int k in new[]{-1,1})InkStroke(f,"Howl's breath",t=>Road(t)+x*(.12f*k*MathF.Sin(t*26))+SZ*(.12f*k),t=>(Math.Clamp(t-.16f,go,hit-.004f),Math.Clamp(t-.03f,go+.004f,hit)),face,SZ,.08f,.2f,go,hit+.18f,GhoulInk);
            Pop(f.Light("Squeeze",Bell(go)+face*.2f,1.7f,GhoulPale,Surface.Starburst,.9f),go-.01f,.15f);
            Pop(f.Light("Howl goes in",chest+face*.5f,2.8f,GhoulPale,Surface.Starburst,.95f),hit-.01f,.17f);Brief(f.Floor("Howl ring",foot+SZ*.06f,3.2f,GhoulWisp,Surface.Wave,.8f),hit,.34f,.1f);Heave(c,m,hit+.01f,.22f,lead,-.12f,.1f,.45f);
        }
        HcLamp(f.Hub("Pipe lamp",at0+fh*.9f),c,GhoulWisp,4,.6f,.1f,1.2f);
        return 0;
    }

    // ── Corpse Gas · the ledger stone that hops ──────────────────────────────
    static float SkullRelief(Vector3 p)
    {
        // A carved death's head with two crossed bones, on a face that looks up +Z.
        float d=Join(Egg(p,new(.02f,0,0),new(.2f,.17f,.09f)),Slab(p,new(-.17f,0,0),new(.09f,.09f,.07f),.03f),.05f);foreach(int k in new[]{-1,1})d=Bite(d,Egg(p,new(0,.075f*k,.08f),new(.055f,.05f,.07f)),.015f);d=Bite(d,Egg(p,new(-.09f,0,.08f),new(.035f,.022f,.05f)),.01f);for(int j=-1;j<2;j++)d=Bite(d,Rod(p,new(-.27f,.05f*j,.07f),new(-.18f,.05f*j,.07f),.012f,.012f),.006f);
        foreach(int k in new[]{-1,1}){d=Join(d,Rod(p,new(-.42f,.3f*k,0),new(-.2f,-.3f*k,0),.035f,.035f),.02f);foreach(var e in new[]{new Vector3(-.42f,.3f*k,0),new Vector3(-.2f,-.3f*k,0)})d=Join(d,Egg(p,e,Vector3.One*.055f),.02f);}return d;
    }
    static float LedgerSlab(Vector3 p)
    {
        // A long flat gravestone. The head is at +X. The lettering has worn to four lines.
        float d=Slab(p,default,new(1.0f,.56f,.1f),.03f);d=Bite(d,MathF.Max(Slab(p,new(0,0,.12f),new(.9f,.46f,.055f),.01f),-Slab(p,new(0,0,.12f),new(.86f,.42f,.2f),.01f)),.01f);d=Join(d,SkullRelief(p-new Vector3(.52f,0,.1f)),.02f);
        for(int j=0;j<4;j++)d=Bite(d,MathF.Max(Slab(p,new(-.08f-.17f*j,0,.1f),new(.04f,.32f-.05f*(j%2),.03f),.01f),-.012f+.03f*MathF.Sin(p.Y*38+j*2)),.008f);d=Bite(d,Slab(p,new(-1.02f,.5f,0),new(.16f,.13f+.05f*MathF.Sin(p.Z*30),.3f),.02f),.02f);
        d=Bite(d,Rod(p,new(-.2f,-.6f,.11f),new(.12f,.1f,.11f),.016f,.004f),.008f);return d;
    }
    static float GraveKerb(Vector3 p)
    {
        // Rough blocks round an open pit.
        float d=MathF.Max(Slab(p,default,new(1.2f,.76f,.14f),.03f),-Slab(p,default,new(.94f,.5f,.4f),.03f));for(int j=-2;j<3;j++)d=Bite(d,Slab(p,new(j*.48f+.02f*MathF.Sin(j*5),0,.1f),new(.014f,2,.12f),.004f),.02f);foreach(int k in new[]{-1,1})d=Bite(d,Slab(p,new(k*1.1f,0,.1f),new(.3f,.014f,.12f),.004f),.02f);
        foreach(int k in new[]{-1,1})foreach(int j in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(1.1f*k,.66f*j,.1f),.11f),(new(1.1f*k,.66f*j,.34f),.07f),(new(1.1f*k,.66f*j,.44f),.09f)),.03f);return d+.01f*MathF.Sin(p.X*21)*MathF.Sin(p.Y*17);
    }
    float HoppingLedger(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float blown=1.38f,hit=1.6f;float[] hops=[.6f,.84f,1.08f];float[] tall=[.24f,.42f,.66f];
        var f=WakeRoom(c,2.8f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id)with{Z=0};var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length+fh*1.75f;mid.Z=0;var lead=((mid-self)with{Z=0}).Normalized();var along=(x+fh*.15f).Normalized();if(along.Dot(lead)<0)along=-along;var set=Stand(along,SZ);
        var stone=Ghoulish(GhoulMarble,GhoulLichen,MoonRot,.4f,2.4f,.08f);(Color,Color,Color) gas=(new("8a7420"),new("dcc868"),new("f6ff9a"));
        // The smell runs under the grass from the ghoul to the grave.
        for(int j=0;j<7;j++){float u=(j+1)/8f;float at=.12f+.05f*j;var p=self.Lerp(mid,u)+SZ.Cross(lead)*(.12f*MathF.Sin(j*2.2f));Flesh(f,null,"Gas under the turf",()=>Of("ghoul hump",q=>MathF.Max(Egg(q,new(0,0,-.1f),new(.46f,.36f,.36f))+.03f*MathF.Sin(q.X*13)*MathF.Sin(q.Y*11),-q.Z-.12f),new(-.56f,-.46f,-.2f),new(.56f,.46f,.36f),.034f,q=>new(MathF.Abs(MathF.Sin(q.X*6+q.Y*3))<.12f?.8f:0,q.Z<.05f?.7f:0,0)),Ghoulish(new("3f5220"),SodEarth,MoonRot,.3f,2.6f),at,at+.34f,t=>Put(p-SZ*.05f,new Basis(SZ,u*3)*Basis.FromScale(new Vector3(1,1,.2f+Crest(Math.Clamp((t-at)/.34f,0,1)))),1),.06f,.12f);}
        float Rise(float t)=>-.5f*(1-Ease(t,.3f,.52f));
        Flesh(f,null,"Grave kerb",()=>Of("ghoul kerb",GraveKerb,new(-1.3f,-.86f,-.2f),new(1.3f,.86f,.6f),.0315f,p=>{bool inside=MathF.Abs(p.X)<.97f&&MathF.Abs(p.Y)<.53f;return new(inside?.8f:0,!inside&&p.Z>.1f&&MathF.Sin(p.X*5)*MathF.Sin(p.Y*6+p.X)>.35f?.9f:0,0);}),stone,.3f,2.62f,t=>Put(mid+SZ*(.1f+Rise(t)-.6f*Ease(t,2.4f,2.62f)),set,1),.04f,.2f,(q,t)=>q.SetShaderParameter("ember",.3f+.6f*Ease(t,.6f,blown)));
        HcGrow(f.Floor("Open pit",mid+SZ*.07f,2.0f,new("0c120a"),Surface.Smoke,1),.4f,.1f,2.5f,.12f);
        // The stone lies still, then hops higher each time. The fourth time it does not come back down flat.
        float Hop(float t){float h=0;for(int j=0;j<3;j++){float u=(t-hops[j])/.2f;if(u is >0 and <1)h=tall[j]*Crest(u);}return h;}
        float Tip(float t){float h=0;for(int j=0;j<3;j++){float u=(t-hops[j])/.2f;if(u is >0 and <1)h=(j%2==0?1:-1)*.22f*tall[j]/.26f*Crest(u);}return h;}
        var stand=(mid-along*.2f-fh*1.5f)with{Z=.72f};var last=Stand(SZ,fh)*new Basis(SY,-.13f);
        Vector3 Lid(float t)=>t<blown?mid+SZ*(.33f+Rise(t)+Hop(t)):Track(t,(blown,mid+SZ*.33f,mid,1),(1.98f,stand+SZ*.05f,(mid+stand)*.5f+SZ*4.0f,.9f),(2.06f,stand-SZ*.1f,stand,1),(2.7f,stand-SZ*.1f,stand,1));
        Basis Face(float t){if(t<blown)return set*new Basis(SX,Tip(t))*new Basis(SY,Tip(t)*.4f);float u=Math.Clamp((t-blown)/(1.98f-blown),0,1);var q0=set.GetRotationQuaternion().Normalized();var q1=last.Orthonormalized().GetRotationQuaternion().Normalized();return new Basis(x,-MathF.Tau*u)*new Basis(q0.Slerp(q1,Ease(u,.1f,1)));}
        Flesh(f,null,"Ledger stone",()=>Of("ghoul ledger",LedgerSlab,new(-1.1f,-.66f,-.18f),new(1.1f,.66f,.3f),.0225f,p=>{bool cut=p.Z>.03f&&p.Z<.092f&&MathF.Abs(p.X)<.95f;return new(cut?.7f:0,MathF.Sin(p.X*5+1)*MathF.Sin(p.Y*6)>.5f?.85f:0,p.Z>.12f&&p.Z<.17f?.35f:0);}),stone,.3f,2.64f,t=>Put(Lid(t)-SZ*(1.3f*Ease(t,2.42f,2.64f)),Face(t),1.04f),.04f,.2f,(q,t)=>q.SetShaderParameter("ember",.2f+.7f*Ease(t,.6f,blown)*(1-Ease(t,1.9f,2.2f))));
        for(int j=0;j<3;j++){float at=hops[j];for(int k=0;k<4+j;k++){float a=k*MathF.Tau/(4+j)+j;var o=along*(1.05f*MathF.Cos(a))+SZ.Cross(along)*(.62f*MathF.Sin(a));var go=o.Normalized();Fume(f,null,"Belch",LowBank,gas,.9f,at,at+.42f,t=>Put(mid+o*1.05f+go*(.75f*Ease(t,at,at+.36f))+SZ*(.26f+.35f*Ease(t,at,at+.4f)),new Basis(SZ,a+t*3),.5f+.5f*Ease(t,at,at+.3f)));}GraveDust(f,mid+along*.6f,at+.2f,.4f,MoonRot);Pop(f.Light("Stone claps",mid+SZ*.4f+face*.5f,1.5f+.4f*j,new("e8ff8a"),Surface.Starburst,.8f),at+.19f,.12f);}
        // Then it all comes out: one column up and a bank that rolls along the ground to each foe.
        for(int j=0;j<9;j++){float at=blown+.03f*j;float a=j*2.4f;Fume(f,null,"Column",LowBank,gas,1.1f,at,at+.62f,t=>{float u=(t-at)/.62f;return Put(mid+new Vector3(MathF.Cos(a+u*4),MathF.Sin(a+u*4),0)*(.2f+.35f*u)+SZ*(.3f+2.0f*MathF.Pow(u,.7f)),new Basis(SZ,a+t*4)*new Basis(SX,.3f*MathF.Sin(j)),.8f+.9f*u);});}
        Pop(f.Light("Stone blown off",mid+SZ*.6f+face*.5f,4.4f,new("f2ffc0"),Surface.Starburst,1),blown-.01f,.18f);TurfKick(f,mid,blown,10,1.5f);HcLamp(f.Hub("Gas lamp",mid+SZ*1.0f+fh*.6f),c,MoonRot,5,.8f,.7f,2.2f);TurfKick(f,stand with{Z=.04f},1.98f,9,1.0f);GraveDust(f,stand with{Z=.02f},1.98f,.7f,MoonRot);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var way=((foot-mid)with{Z=0});float len=way.Length();way/=len;var side=SZ.Cross(way);
            for(int j=0;j<7;j++){int jj=j;float at=blown+.02f*j;float o=(j%3-1)*.42f;Fume(f,null,"Rolling gas",LowBank,gas,.72f,at,2.5f-.04f*(j%4),t=>{float u=Ease(t,at,hit+.02f*jj);float late=Ease(t,hit,2.4f);return Put(mid.Lerp(foot-way*.15f+side*o,u)+way*(.35f*late*(jj%2))+SZ*(.08f+.4f*(jj%3)*u+.2f*late),new Basis(SZ,jj*1.3f+t*(jj%2==0?2.2f:-1.8f)),.62f+.5f*u-.2f*late);},(q,t)=>q.SetShaderParameter("reach",1.1f));}
            for(int k=0;k<2;k++){int kk=k;InkStroke(f,"Gas curl",t=>{float u=Math.Clamp((t-blown)/(hit-blown),0,1);return mid.Lerp(foot,u)+SZ*(.4f+.7f*Crest(u))+side*(.3f*MathF.Sin(u*7+kk*3));},t=>(Math.Clamp(t-.13f,blown,hit-.004f),Math.Clamp(t,blown+.004f,hit)),face,SZ,.12f,.2f,blown,hit+.24f,(new("f2ffc0"),MoonRot,new("35501a")));}
            HcBurst(c,HcWorld(m),hit,3.6f,7);Pop(f.Light("Gas lands",chest+face*.7f,2.9f,new("f2ffc0"),Surface.Starburst,.95f),hit-.01f,.17f);Stagger(c,m,hit,way,.2f,.3f,.4f);Stagger(c,m,hit+.42f,way,.03f,.3f,.24f);
        }
        return 0;
    }

    // ── Grave Robbery · the house of the dead ────────────────────────────────
    static float TombHouse(Vector3 p)
    {
        // A small stone house with four pillars. The door is an open hole that looks along +X.
        float d=Slab(p,new(0,0,.09f),new(.74f,1.12f,.1f),.02f);d=Join(d,Slab(p,new(.02f,0,.24f),new(.62f,1.0f,.07f),.02f),.01f);d=Join(d,Slab(p,new(-.14f,0,1.1f),new(.42f,.88f,.86f),.02f),.01f);d=Bite(d,Slab(p,new(.2f,0,1.0f),new(.5f,.42f,.72f),.03f),.02f);
        foreach(int k in new[]{-1,1})foreach(float y in new[]{.54f,.86f}){d=Join(d,Rod(p,new(.46f,y*k,.3f),new(.46f,y*k,1.86f),.095f,.08f),.01f);d=Join(d,Slab(p,new(.46f,y*k,.36f),new(.12f,.12f,.05f),.02f),.01f);d=Join(d,Slab(p,new(.46f,y*k,1.84f),new(.12f,.12f,.06f),.02f),.01f);}
        d=Join(d,Slab(p,new(.02f,0,2.0f),new(.64f,1.06f,.11f),.02f),.01f);float roof=MathF.Max(MathF.Max(MathF.Abs(p.X-.02f)-.68f,(p.Z-2.1f-(1.1f-MathF.Abs(p.Y))*.5f)*.89f),2.08f-p.Z);d=Join(d,roof,.01f);d=Bite(d,MathF.Max(MathF.Max(MathF.Abs(p.X-.72f)-.07f,(p.Z-2.14f-(.86f-MathF.Abs(p.Y))*.44f)*.9f),2.18f-p.Z),.01f);
        var head=new Vector3(p.Z-2.36f,p.Y,p.X-.66f);d=Join(d,SkullRelief(head+new Vector3(.02f,0,0))+(p.Z<2.18f?.1f:0),.02f);d=Join(d,Chain(p,.03f,(new(.1f,0,2.6f),.09f),(new(.1f,0,2.76f),.05f),(new(.1f,0,2.86f),.1f),(new(.1f,0,3.0f),.012f)),.03f);
        return d+.008f*MathF.Sin(p.Y*13)*MathF.Sin(p.Z*11);
    }
    static float TombDoor(Vector3 p,int k)
    {
        // One bronze leaf. The hinge is at the origin and the leaf runs towards -k in Y.
        var q=p with{Y=p.Y*-k};float d=Slab(q,new(0,.21f,.71f),new(.04f,.205f,.7f),.015f);foreach(float z in new[]{.36f,1.06f}){d=Bite(d,Slab(q,new(.05f,.21f,z),new(.03f,.14f,.27f),.01f),.008f);d=Join(d,Slab(q,new(.02f,.21f,z),new(.03f,.09f,.2f),.02f),.01f);}
        d=Join(d,Hoop(q,new(.08f,.34f,.68f),SX,.06f,.02f),.008f);d=Join(d,Egg(q,new(.05f,.34f,.75f),Vector3.One*.035f),.01f);foreach(float z in new[]{.12f,.7f,1.3f})d=Join(d,Rod(q,new(.045f,0,z),new(.045f,.3f,z),.022f,.012f),.01f);return d;
    }
    static float GhoulHand(Vector3 p,int k)
    {
        // Palm down, fingers along +X, spread and hooked. The thumb is on the side of k.
        float d=Join(Slab(p,new(.17f,0,0),new(.17f,.17f,.065f),.05f),Rod(p,new(-.24f,0,0),new(.04f,0,0),.085f,.1f),.08f);for(int j=0;j<4;j++){float y=(-.15f+.1f*j)*k*-1;float l=1-.13f*MathF.Abs(j-1.3f);var a=new Vector3(.3f,y,.01f);var b=a+new Vector3(.24f*l,y*.35f,.05f);var e=b+new Vector3(.17f*l,y*.2f,-.07f);var t=e+new Vector3(.1f*l,0,-.17f);d=Join(d,Chain(p,.02f,(a,.052f),(b,.05f),(e,.042f),(t,.007f)),.025f);d=Join(d,Egg(p,b+SZ*.012f,Vector3.One*.058f),.015f);d=Join(d,Rod(p,new(.06f,y*.6f,.055f),a+SZ*.03f,.018f,.022f),.02f);}
        d=Join(d,Chain(p,.03f,(new(.06f,.13f*k,-.01f),.07f),(new(.2f,.29f*k,-.03f),.055f),(new(.35f,.33f*k,-.08f),.045f),(new(.46f,.29f*k,-.17f),.007f)),.05f);return d;
    }
    static float GhoulForearm(Vector3 p)
    {
        // One unit long, thin as two bones with loose rag round it.
        float d=Join(Rod(p,new(0,.03f,.02f),new(1,.01f,0),.085f,.06f),Rod(p,new(0,-.05f,-.02f),new(1,-.02f,0),.07f,.055f),.03f);for(int j=0;j<6;j++)d=Join(d,Hoop(p,new(.5f+.075f*j,0,0),(SX+SZ*(j%2==0?.5f:-.4f)).Normalized(),.078f,.022f),.012f);return d;
    }
    float TombRobbers(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float take=1.08f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=GhoulStudy!;bool empty=s.Improved;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var home=HcChest(c,self);var fh=(face with{Z=0}).Normalized();
        var stone=Ghoulish(GhoulMarble,GhoulLichen,GhoulWisp,.35f,2.2f,.08f);var bronze=Ghoulish(GhoulBronze,new("6f9a78"),GhoulWisp,.3f,2f,.25f,.35f);var skin=Ghoulish(new("6c7258"),GhoulMarrow,GhoulWisp,.25f,1.8f,.08f);
        var base0=foot-fh*1.35f;var out0=(fh+x*.12f).Normalized();var set=Stand(out0,SZ);var side=SZ.Cross(out0);const float size=1.06f;
        Vector3 House(float t)=>base0-SZ*(3.4f*(1-Ease(t,.06f,.5f))+3.4f*Ease(t,2.3f,2.66f))+x*(.03f*MathF.Sin(t*70)*(1-Ease(t,.42f,.54f)));
        Flesh(f,null,"Tomb house",()=>Of("ghoul tomb",TombHouse,new(-.86f,-1.24f,-.08f),new(.92f,1.24f,3.12f),.036f,p=>{bool door=MathF.Abs(p.Y)<.41f&&p.Z is >.3f and <1.7f&&p.X<.27f&&p.X>-.34f;return new(door?1:p.X>.6f&&p.Z>2.16f&&MathF.Abs(p.Y)<.12f?.5f:0,!door&&MathF.Sin(p.Y*5+p.Z*2)*MathF.Sin(p.Z*4+p.X*5)>.45f?.85f:0,door?.35f:p.X<.32f&&p.Z<1.86f&&p.Z>.35f?.35f:0);}),stone,.06f,2.66f,t=>Put(House(t),set,size),.05f,.2f,(q,t)=>q.SetShaderParameter("ember",.2f+.6f*Ease(t,.6f,.8f)*(1-Ease(t,1.96f,2.06f))));
        foreach(int k in new[]{-1,1}){int kk=k;float Open(float t)=>1.75f*Ease(t,.54f,.76f)*(1-MathF.Pow(Math.Clamp((t-1.86f)/.14f,0,1),2))+.05f*Tug(t,2.0f,.3f);
            Flesh(f,null,"Bronze door",()=>Of("ghoul door "+kk,p=>TombDoor(p,kk),new(-.1f,kk>0?-.5f:-.1f,-.06f),new(.18f,kk>0?.1f:.5f,1.5f),.0195f,p=>new(0,p.X>.03f&&p.Z is >.1f and <1.32f?.55f:0,0)),bronze,.06f,2.66f,t=>Put(House(t)+set*new Vector3(.29f,.42f*kk,.3f)*size,set*new Basis(SZ,Open(t)*kk),size),.05f,.2f);}
        TurfKick(f,base0+fh*.5f,.1f,12,1.5f);GraveDust(f,base0+fh*.6f,.12f,1.0f,GhoulWisp);GraveDust(f,base0+fh*.6f,.42f,.7f,GhoulWisp);Pop(f.Light("Doors shut",base0+out0*.6f+SZ*1.3f+face*.4f,2.6f,GhoulPale,Surface.Starburst,.9f),1.995f,.16f);HcLamp(f.Hub("Tomb lamp",base0+out0*.9f+SZ*1.2f),c,GhoulWisp,4,.7f,.6f,2.0f);
        // Two arms come out of the dark, over his shoulders, and feel for what he carries.
        foreach(int k in new[]{-1,1}){
            int kk=k;var inside=base0+set*new Vector3(-.05f,.2f*k,1.35f)*size;var boon=chest+SZ*.12f+fh*.46f+x*(.47f*k*(side.Dot(x)>0?1:-1));var ear=chest+SZ*.38f+x*(.34f*k*(side.Dot(x)>0?1:-1))+fh*.12f;var wide=ear+x*(1.05f*k*(side.Dot(x)>0?1:-1))+SZ*.25f+fh*.3f;
            Vector3 Palm(float t)=>Track(t,(.66f,inside,inside,1),(.96f,boon+SZ*.35f+x*(.05f*kk),inside+SZ*1.1f+x*(.8f*kk*(side.Dot(x)>0?1:-1)),.9f),(take,boon,boon+SZ*.3f,1.4f),(1.34f,empty?wide:inside+out0*.4f,(boon+inside)*.5f+SZ*.7f,1),(1.46f,wide,inside+out0*.6f+SZ*.3f,1),(hit,ear,wide,2.2f),(1.7f,ear,ear,1),(1.88f,inside,ear+SZ*.4f,1));
            Vector3 Elbow(float t)=>inside.Lerp(Palm(t),.45f)+SZ*(.45f*Ease(t,.7f,.95f)*(1-Ease(t,1.74f,1.88f)))+x*(.42f*kk*(side.Dot(x)>0?1:-1)*Ease(t,.7f,.95f)*(1-Ease(t,1.74f,1.88f)));
            Transform3D Bone(Vector3 a,Vector3 b){var w=b-a;float l=MathF.Max(.05f,w.Length());w/=l;return new(Stand(w,(face-w*w.Dot(face)).Normalized())*Basis.FromScale(new Vector3(l,1.05f,1.05f)),a);}
            Flesh(f,null,"Upper arm",()=>Of("ghoul arm",GhoulForearm,new(-.12f,-.18f,-.16f),new(1.1f,.16f,.16f),.0215f,p=>new(0,p.X is >.46f and <.92f?.8f:0,0)),skin,.68f,1.88f,t=>Bone(inside,Elbow(t)),.05f,.04f);
            Flesh(f,null,"Forearm",()=>Of("ghoul arm",GhoulForearm,new(-.12f,-.18f,-.16f),new(1.1f,.16f,.16f),.0215f),skin,.68f,1.88f,t=>Bone(Elbow(t),Palm(t)),.05f,.04f);
            Flesh(f,null,"Grave hand",()=>Of("ghoul hand "+kk,p=>GhoulHand(p,kk),new(-.38f,-.46f,-.34f),new(.92f,.46f,.2f),.0195f,p=>new(0,p.Z<-.12f?.9f:0,0)),skin,.68f,1.88f,t=>{var w=(Palm(t)-Elbow(t)).Normalized();float slap=Ease(t,1.4f,1.52f)*(1-Ease(t,1.7f,1.8f));var toward=x*(-kk*(side.Dot(x)>0?1:-1));w=(w*(1-slap)+(fh*.2f+SZ*.9f)*slap).Normalized();var back=(face*(1-slap)-toward*slap);back=(back-w*w.Dot(back)).Normalized();return Put(Palm(t),Stand(w,back),1.25f);},.05f,.04f);
            char code=k<0?'A':'D';float shift=.72f*k*(side.Dot(x)>0?1:-1);
            if(!empty){
                Pop(f.Light("Boon taken",boon+face*.3f,2.4f,LionGold,Surface.Starburst,1),take-.01f,.17f);
                // What they took glows between the fingers and then goes home.
                var bead=f.Hub("Stolen boon",default);HcSpan(bead,take,2.06f,.02f);var send=base0+set*new Vector3(.6f,.12f*k,1.1f);bead.Animate=(q,l)=>{float t=take+l;q.Node.Position=t<1.34f?Palm(t)-SZ*.12f+face*.1f:t<1.7f?inside+out0*.3f:send.Lerp(home+face*.42f+x*(shift*.4f),Ease(t,1.7f,2.06f))+SZ*(1.4f*Crest(Math.Clamp((t-1.7f)/.36f,0,1)));};
                HcSpan(On(Lit(f.Ovoid("Boon",default,SZ,.3f,.36f,LionGold,Surface.Mint),.9f),bead),take,2.06f,.04f);HcSpan(On(f.Light("Boon glow",default,1.1f,GhoulGold,Surface.Corona,.5f),bead),take,2.06f,.04f);
                InkStroke(f,"Boon goes home",t=>send.Lerp(home+face*.42f+x*(shift*.4f),Ease(t,1.7f,2.06f))+SZ*(1.4f*Crest(Math.Clamp((t-1.7f)/.36f,0,1))),t=>(Math.Clamp(t-.12f,1.7f,2.056f),Math.Clamp(t,1.704f,2.06f)),face,SZ,.1f,.2f,1.7f,2.24f,(GhoulPale,GhoulGold,new("5a3c10")));
            }else{for(int j=0;j<3;j++)HcSpan(f.Ovoid("Dust in the hand",boon+x*(.08f*(j-1))-SZ*(.12f+.1f*j),SZ,.06f,.08f,DustPale,Surface.Bark),take+.04f*j,take+.3f,.05f);}
        }
        HcBurst(c,HcWorld(m,.9f),hit,5.0f,11);Pop(f.Light("Hands clap",chest+SZ*.38f+face*.6f,3.6f,GhoulPale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+SZ*.4f+face*.3f,face,1.4f,8,GhoulMarrow,hit,.11f);Heave(c,m,hit,.12f,fh,.34f,.22f,.8f);
        return 0;
    }

    // ── Carrion Bite · somebody else's teeth ─────────────────────────────────
    static (Vector3 At,float Turn) ToothSeat(int j){float a=j*.29f;return(new(.02f+.66f*MathF.Cos(a),.56f*MathF.Sin(a),0),a);}
    static float DentureHalf(Vector3 p,int set0)
    {
        // Half a set of teeth. The gum lies in XY with the front at +X and the teeth hang down -Z. The hinge is at the back.
        float d=1e9f;for(int j=-5;j<5;j++){var (a,_)=ToothSeat(j);var (b,_)=ToothSeat(j+1);d=Join(d,Rod(p,a+SZ*(.04f+.05f*Near(j+.5f,2)),b+SZ*(.04f+.05f*Near(j+.5f,2)),.1f,.1f),.04f);}
        foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(.05f,.54f*k,.05f),new(-.28f,.46f*k,.0f),.075f,.06f),.04f);
        for(int j=-5;j<6;j++){if(j==(set0==0?3:-2))continue;var (a,turn)=ToothSeat(j);bool fang=MathF.Abs(j)==(set0==0?2:3);float l=.3f+(fang?.1f:0)-.035f*((j*j+set0)%3)-(j==(set0==0?-4:4)?.07f:0);var q=(p-a).Rotated(SZ,-turn-.12f*MathF.Sin(j*4+set0*2)).Rotated(SX,.12f*MathF.Sin(j*7+set0)).Rotated(SY,-.22f);float w=fang?.08f*Math.Clamp(1.15f+q.Z*2.0f,.15f,1):.088f;d=Join(d,Slab(q,new(.02f,0,-.05f-l*.5f),new(.065f,w,l*.5f+.05f),.035f),.012f);}
        return d;
    }
    static Color DenturePaint(Vector3 p,int set0)
    {
        bool gum=p.Z>-.075f;int best=0;float near=9;for(int j=-5;j<6;j++){float o=(ToothSeat(j).At with{Z=0}).DistanceTo(p with{Z=0});if(o<near){near=o;best=j;}}bool gold=!gum&&best==(set0==0?-1:2);return new(gold?.9f:0,gum?1:0,!gum&&!gold&&(best==4||best==-3||p.Z>-.11f)?.6f:0);
    }
    static float WindKey(Vector3 p)
    {
        // The stem runs along -X. Two loops to hold it by.
        float d=Rod(p,new(.1f,0,0),new(-.42f,0,0),.045f,.04f);foreach(int k in new[]{-1,1})d=Join(d,MathF.Max((new Vector2(p.X+.62f,p.Y-.17f*k).Length()-.15f),MathF.Abs(p.Z)-.035f),.03f);foreach(int k in new[]{-1,1})d=Bite(d,Rod(p,new(-.62f,.17f*k,-.2f),new(-.62f,.17f*k,.2f),.07f,.07f),.015f);d=Join(d,Hoop(p,new(-.36f,0,0),SX,.055f,.03f),.01f);return Join(d,Egg(p,new(-.62f,0,0),new(.06f,.06f,.06f)),.02f);
    }
    float OtherTeeth(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float go=.66f,leap=1.34f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=GhoulStudy!;bool rich=!s.Clean;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var home=HcChest(c,self);var d=GunWay(c,chest);var fh=(face with{Z=0}).Normalized();
        var bone=Ghoulish(new("a5946c"),GhoulGum,GhoulGold,.45f,1.2f,.2f);var brass=Ghoulish(GhoulBrass,new("3c2a12"),GhoulGold,.25f,1.4f,.25f,.35f);
        var from=(HcFoot(c,self)with{Z=0})+d*1.5f+fh*.5f+SZ*.62f;var bite=foot-d*.42f+fh*.1f+SZ*(chest.Z*.92f);var way0=((bite-from)with{Z=0}).Normalized();const float size=1.12f;const int steps=4;
        // Wound up, it chatters away over the grass in four hops and jumps for the ribs.
        Vector3 At(float t){if(t<go)return from-SZ*(1.0f*(1-Ease(t,.05f,.24f)))+SZ*(.03f*MathF.Abs(MathF.Sin(t*40)));if(t<leap){float u=(t-go)/(leap-go)*steps;int n=Math.Min(steps-1,(int)u);float v=u-n;var a=from.Lerp(foot-d*1.75f+fh*.15f+SZ*.62f,(n+Ease(v,.1f,.9f))/steps);return a+SZ*(.62f*Crest(v));}
            var last=foot-d*1.75f+fh*.15f+SZ*.62f;return Track(t,(leap,last,last,1),(hit,bite,last.Lerp(bite,.55f)+SZ*1.0f,1.2f),(1.98f,bite-d*(.12f*MathF.Abs(MathF.Sin((t-hit)*17))),bite,1),(2.22f,foot-d*1.35f+fh*.45f+SZ*.3f,bite-d*.6f+SZ*.8f,1),(2.7f,foot-d*1.35f+fh*.45f+SZ*.3f,foot-d*1.35f+fh*.45f+SZ*.3f,1));}
        float Hop(float t){float u=(t-go)/(leap-go)*steps;return u-MathF.Floor(u);}
        float Gape(float t)=>t<go?.12f+.2f*MathF.Abs(MathF.Sin(t*26))*Ease(t,.3f,.4f):t<leap?.1f+.62f*Crest(Hop(t)):t<hit?.3f+.85f*Ease(t,leap,1.5f)-1.05f*MathF.Pow(Math.Clamp((t-1.5f)/.1f,0,1),2):t<2.0f?.1f+.1f*MathF.Abs(MathF.Sin((t-hit)*17)):.1f+.6f*Ease(t,2.0f,2.1f)-.35f*Ease(t,2.14f,2.3f);
        Basis Set(float t){float pitch=t<go?0:t<leap?-.3f*MathF.Cos(Hop(t)*MathF.PI):t<hit?-.35f*(1-Ease(t,1.46f,hit)):0;float shake=t>hit&&t<2.0f?.3f*MathF.Sin((t-hit)*34)*(1-Ease(t,1.8f,2.0f)):0;float roll=1.2f*Ease(t,2.02f,2.24f);pitch-=t<leap?.3f:.3f*(1-Ease(t,1.46f,hit));var look=(way0+face with{Z=0}*(t<go?.7f:.3f)).Normalized();return Stand(look,SZ)*new Basis(SZ,shake)*new Basis(SY,pitch)*new Basis(SX,roll);}
        foreach(int k in new[]{0,1}){int kk=k;Flesh(f,null,k==0?"Upper teeth":"Lower teeth",()=>Of("ghoul teeth "+kk,p=>DentureHalf(p,kk),new(-.42f,-.86f,-.62f),new(1.02f,.86f,.26f),.0265f,p=>DenturePaint(p,kk)),bone,.05f,2.62f,t=>{float g=Gape(t);var pivot=new Vector3(-.26f,0,0);var b=new Basis(SY,-g*.5f);var half=kk==0?b:new Basis(SX,MathF.PI)*b;var seat=pivot-half*pivot+SZ*(kk==0?.26f:-.26f);return Put(At(t)+Set(t)*seat*size-SZ*(.8f*Ease(t,2.44f,2.62f)),Set(t)*half,size);},.12f,.16f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Near(MathF.Abs(t-hit),.25f)));}
        Flesh(f,null,"Winding key",()=>Of("ghoul key",WindKey,new(-.86f,-.42f,-.16f),new(.18f,.42f,.16f),.0185f,p=>new(0,MathF.Abs(p.X+.36f)<.05f?.7f:0,0)),brass,.05f,2.62f,t=>{float wind=t<go?-9*Ease(t,.14f,.56f):-9+16*Ease(t,go,2.3f);return Put(At(t)+Set(t)*new Vector3(-.24f,0,0)*size-SZ*(.8f*Ease(t,2.44f,2.62f)),Set(t)*new Basis(SX,wind),1.15f);},.12f,.16f);
        for(int j=0;j<3;j++){float at=.2f+.12f*j;Pop(f.Light("Key clicks",At(at)+face*.6f,1.1f,GhoulPale,Surface.Starburst,.8f),at,.1f);}
        for(int j=0;j<=steps;j++){float at=go+(leap-go)*j/steps;var p=At(at)with{Z=.05f};TurfKick(f,p,at,4,.55f);GraveDust(f,p,at,.36f,GhoulGold);}
        foreach(int k in new[]{-1,1})InkStroke(f,"Leap",t=>At(t)-Set(t)*new Vector3(.1f,.5f*k,0),t=>(Math.Clamp(t-.12f,go,hit-.004f),Math.Clamp(t,go+.004f,hit)),face,SZ,.08f,.2f,go,hit+.16f,(GhoulPale,GhoulGold,new("5a3c10")));
        var wound=bite+way0*.55f+face*.35f;HcBurst(c,HcWorld(m),hit,5.0f,11);Pop(f.Light("Teeth shut",wound+face*.3f,3.7f,GhoulPale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,wound,-d,1.3f,8,GhoulMarrow,hit,.1f);Stagger(c,m,hit,d,.14f,.24f,.3f);Stagger(c,m,hit+.32f,-d,.1f,.16f,.3f);HcLamp(f.Hub("Teeth lamp",wound+fh*.6f),c,GhoulGold,4,.6f,hit-.02f,2.1f);
        // What it tore out goes back to the ghoul: twice as much from somebody already sick.
        int lumps=rich?2:1;
        for(int j=0;j<lumps;j++){float a=1.94f+.09f*j,b=2.24f+.09f*j;var end=home+SZ*.1f;Vector3 Road(float t)=>wound.Lerp(end,Ease(t,a,b))+SZ*(1.7f*Crest(Math.Clamp((t-a)/(b-a),0,1)));Flesh(f,null,"Torn life",()=>Of("ghoul morsel",q=>Join(Egg(q,default,new(.2f,.15f,.15f)),Chain(q,.04f,(new(-.1f,0,0),.12f),(new(-.32f,.05f,.04f),.05f),(new(-.5f,-.03f,0),.005f)),.05f)+.02f*MathF.Sin(q.X*19)*MathF.Sin(q.Y*17+q.Z*9),new(-.56f,-.24f,-.24f),new(.28f,.24f,.24f),.019f,q=>new(.45f,q.X>.05f?.7f:0,0)),Ghoulish(new("8a2438"),new("e88a7a"),new("ffb0a0"),.6f,1.6f,.2f),a,b+.02f,t=>{var v=(Road(t+.02f)-Road(t-.02f)).Normalized();return Put(Road(t),Stand(v,(SZ-v*v.Z).Normalized())*new Basis(SX,t*14),1.25f);},.04f,.03f);
            InkStroke(f,"Life goes home",Road,t=>(Math.Clamp(t-.1f,a,b-.004f),Math.Clamp(t,a+.004f,b)),face,SZ,.1f,.2f,a,b+.16f,(new("ffe6e0"),new("ff8a80"),new("5a1420")));Pop(f.Light("Life lands",end+face*.6f,2.3f,new("ffe6e0"),Surface.Starburst,.9f),b-.01f,.16f);GreenRise(f,c,self,b+.04f);}
        return 0;
    }

    // ── Last Supper · the table that charges ─────────────────────────────────
    static float FeastTop(Vector3 p)
    {
        // A long board with a cloth over it. The cloth hangs in folds and its hem is torn.
        float edge=MathF.Atan2(p.Y*2,p.X);float fold=.03f*MathF.Sin(p.X*13)+.03f*MathF.Sin(p.Y*13);float drop=Math.Clamp(-p.Z/.4f,0,1);float d=MathF.Max(Slab(p,new(0,0,-.2f),new(1.08f+fold*drop+.05f*drop,.56f+fold*drop+.05f*drop,.25f),.05f),-Slab(p,new(0,0,-.34f),new(1.02f+fold*drop,.5f+fold*drop,.3f),.03f));d=Bite(d,p.Z+.33f+.07f*MathF.Sin(edge*9)+.04f*MathF.Sin(edge*23),.02f)*.8f;
        return Join(d,Slab(p,new(0,0,-.03f),new(1.0f,.48f,.05f),.02f),.01f);
    }
    static float LionLeg(Vector3 p)
    {
        // A turned leg along -Z with a lion's foot, one unit long.
        float d=Chain(p,.03f,(new(0,0,.02f),.1f),(new(.03f,0,-.24f),.13f),(new(.0f,0,-.5f),.07f),(new(-.03f,0,-.78f),.06f),(new(.0f,0,-.92f),.085f));d=Join(d,Hoop(p,new(.01f,0,-.4f),SZ,.09f,.03f),.015f);d=Join(d,Slab(p,new(.05f,0,-.95f),new(.12f,.1f,.05f),.04f),.04f);foreach(int k in new[]{-1,0,1})d=Join(d,Chain(p,.02f,(new(.12f,.07f*k,-.92f),.045f),(new(.2f,.08f*k,-.95f),.03f),(new(.25f,.08f*k,-1.0f),.008f)),.02f);return d;
    }
    static float Candelabrum(Vector3 p)
    {
        // Three arms with a candle in each. The flames are part of it.
        float d=Chain(p,.03f,(new(0,0,.03f),.17f),(new(0,0,.1f),.05f),(new(0,0,.3f),.075f),(new(0,0,.62f),.04f));d=MathF.Max(d,-p.Z);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.02f,(new(0,0,.34f),.035f),(new(.17f*k,0,.3f),.032f),(new(.3f*k,0,.42f),.03f),(new(.3f*k,0,.54f),.03f)),.02f);}
        foreach(var (cx,cz) in new[]{(0f,.62f),(-.3f,.54f),(.3f,.54f)}){d=Join(d,Egg(p,new(cx,0,cz),new(.085f,.085f,.03f)),.01f);d=Join(d,Rod(p,new(cx,0,cz),new(cx,0,cz+.2f),.045f,.042f),.008f);d=Join(d,Egg(p,new(cx+.045f,0,cz+.12f),new(.022f,.022f,.05f)),.01f);d=Join(d,Chain(p,.02f,(new(cx,0,cz+.27f),.042f),(new(cx+.015f,0,cz+.35f),.03f),(new(cx-.01f,0,cz+.45f),.004f)),.004f);}return d;
    }
    static float FeastCup(Vector3 p){float r=new Vector2(p.X,p.Y).Length();float wall=.05f+.13f*Ease(p.Z,.14f,.32f);float d=MathF.Max(MathF.Abs(r-wall)-.02f,MathF.Max(.17f-p.Z,p.Z-.42f))*.8f;d=Join(d,Egg(p,new(0,0,.2f),new(.1f,.1f,.05f)),.02f);d=Join(d,Rod(p,new(0,0,.02f),new(0,0,.18f),.03f,.03f),.02f);d=Join(d,Egg(p,new(0,0,.01f),new(.12f,.12f,.025f)),.02f);return Join(d,Egg(p,new(0,0,.33f),new(.15f,.15f,.03f)),.01f);}
    static float FeastPlate(Vector3 p){float r=new Vector2(p.X,p.Y).Length();float d=(MathF.Abs(p.Z-.1f*Ease(r,.14f,.3f))-.02f);d=MathF.Max(d,r-.3f)*.7f;d=Join(d,Hoop(p,new(0,0,.1f),SZ,.3f,.02f),.01f);foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(-.14f,.05f*k,.05f),new(.14f,-.05f*k,.05f),.028f,.028f),.01f);foreach(var e in new[]{new Vector3(-.15f,.05f,.05f),new(.15f,-.05f,.05f),new(-.15f,-.05f,.05f),new(.15f,.05f,.05f)})d=Join(d,Egg(p,e,Vector3.One*.042f),.01f);return d;}
    static float FeastBird(Vector3 p)
    {
        // A roast gone grey, on a dish, with both legs up and most of one side eaten to the ribs.
        float d=Egg(p,new(0,0,.2f),new(.32f,.22f,.19f));for(int j=0;j<4;j++)d=Bite(d,Egg(p,new(.02f+.09f*j-.12f,-.22f,.24f),new(.03f,.1f,.14f)),.012f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(-.12f,.17f*k,.2f),.11f),(new(-.3f,.2f*k,.3f),.075f),(new(-.42f,.2f*k,.44f),.032f)),.04f);d=Join(d,Egg(p,new(-.45f,.2f*k,.47f),Vector3.One*.05f),.01f);d=Join(d,Chain(p,.03f,(new(.16f,.19f*k,.22f),.06f),(new(.0f,.27f*k,.24f),.045f)),.03f);}
        return Join(d,MathF.Max(Egg(p,new(0,0,.03f),new(.5f,.36f,.05f)),-p.Z),.015f);
    }
    float ChargingTable(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float go=.7f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=GhoulStudy!;bool dying=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id)with{Z=0};
        var cloth=Ghoulish(new("9a8e74"),new("5c3a20"),GhoulWisp,.3f,1.6f,.06f);var wood=Ghoulish(new("4a2c18"),GhoulBrass,GhoulWisp,.2f,2.2f,.14f);var silver=Ghoulish(new("6c6a5e"),GhoulMarrow,new("ffd27a"),.55f,1.6f,.25f,.35f);var meat=Ghoulish(new("6e5030"),new("7f8a58"),GhoulWisp,.3f,2.4f,.14f);
        const float size=1.12f,tall=.98f;var from=self+d*2.0f+fh*.85f;var stop=foot-d*1.55f+fh*.12f;var way=((stop-from)with{Z=0}).Normalized();
        float Run(float t)=>MathF.Pow(Math.Clamp((t-go)/(hit-go),0,1),1.55f);float Gait(float t)=>MathF.PI*2*(4.2f*Run(t));
        // It paws the ground, gallops with its cloth flying and stops dead against him.
        Vector3 At(float t){var p=from.Lerp(stop,Run(t));float air=.16f*MathF.Abs(MathF.Sin(Gait(t)*.5f))*(t<hit?1:0);p+=way*(-.22f*Ease(t,.46f,go)*(1-Ease(t,go,go+.12f)));if(t>hit)p-=way*(.22f*Ease(t,hit+.03f,1.9f));return p+SZ*(tall*size*(1-.55f*Ease(t,2.3f,2.6f))+air-1.4f*(1-Ease(t,.04f,.34f)));}
        Basis Set(float t){float pitch=t<go?.12f*Ease(t,.46f,go):t<hit?.13f*MathF.Sin(Gait(t)):.42f*Tug(t,hit,.42f);return Stand(way,SZ)*new Basis(SY,pitch)*new Basis(SX,.05f*MathF.Sin(t*23)*(t<hit?1:0));}
        Flesh(f,null,"Laid table",()=>Of("ghoul table",FeastTop,new(-1.26f,-.74f,-.52f),new(1.26f,.74f,.12f),.0285f,p=>{bool stain=new Vector2(p.X-.4f,p.Y+.1f).Length()<.16f+.03f*MathF.Sin(p.X*30)||new Vector2(p.X+.55f,p.Y-.2f).Length()<.12f;return new(p.Z is <-.2f and >-.26f?.55f:0,stain||p.Z<-.3f?.8f:0,p.Z<-.1f&&MathF.Sin(p.X*13)+MathF.Sin(p.Y*13)<-.4f?.5f:0);}),cloth,.04f,2.6f,t=>Put(At(t),Set(t),size),.08f,.2f,(q,t)=>q.SetShaderParameter("ember",.2f+.5f*Ease(t,go,hit)*(1-Ease(t,1.9f,2.2f))));
        for(int j=0;j<4;j++){int fore=j<2?1:-1,k=j%2==0?1:-1;float beat=(fore>0?0:2.2f)+(k>0?0:.7f);Flesh(f,null,"Lion's leg",()=>Of("ghoul leg",LionLeg,new(-.18f,-.18f,-1.08f),new(.34f,.18f,.16f),.0205f,p=>new(0,p.Z<-.86f||MathF.Abs(p.Z+.4f)<.045f?.9f:0,0)),wood,.04f,2.6f,t=>{float swing=t<go?(fore>0&&k>0?.6f*MathF.Max(0,MathF.Sin((t-.44f)*22))*Ease(t,.44f,.5f):0):t<hit?.85f*MathF.Sin(Gait(t)+beat):fore*-.18f*Ease(t,hit,hit+.08f)+fore*1.1f*Ease(t,2.3f,2.55f);var b=Set(t);return Put(At(t)+b*new Vector3(.82f*fore,.38f*k,-.06f)*size,b*new Basis(SY,-swing),tall*size);},.08f,.2f);}
        for(int j=0;j<7;j++){float at=go+(hit-go)*(.12f+.13f*j);var p=At(at)with{Z=.05f};TurfKick(f,p+fh*.3f*((j%2)*2-1),at,3,.5f);GraveDust(f,p-way*.8f,at,.42f,GhoulWisp);}
        foreach(int k in new[]{-1,1})InkStroke(f,"Table's charge",t=>At(t)+Set(t)*new Vector3(-1.1f,.5f*k,-.05f),t=>(Math.Clamp(t-.16f,go,hit-.004f),Math.Clamp(t,go+.004f,hit)),face,SZ,.1f,.2f,go,hit+.16f,GhoulInk);
        // The dishes ride along. If he is nearly done for they do not stop when the table does.
        var set0=new(string Name,Func<Vector3,float> Form,Vector3 Lo,Vector3 Hi,Vector3 Seat,RotSkin Skin,float Late,float Spin)[]{
            ("candelabrum",Candelabrum,new(-.46f,-.26f,-.05f),new(.46f,.26f,1.16f),new(-.05f,.04f,.04f),silver,.1f,7),("bird",FeastBird,new(-.58f,-.44f,-.05f),new(.58f,.44f,.6f),new(.62f,0,.04f),meat,.05f,9),("cup",FeastCup,new(-.24f,-.24f,-.06f),new(.24f,.24f,.5f),new(.36f,.33f,.04f),silver,.15f,12),("cup",FeastCup,new(-.24f,-.24f,-.06f),new(.24f,.24f,.5f),new(-.62f,-.3f,.04f),silver,.24f,-11),("plate",FeastPlate,new(-.4f,-.4f,-.07f),new(.4f,.4f,.2f),new(-.72f,.16f,.04f),silver,.2f,14),("plate",FeastPlate,new(-.4f,-.4f,-.07f),new(.4f,.4f,.2f),new(.22f,-.3f,.04f),silver,.18f,-15)};
        for(int j=0;j<set0.Length;j++){int jj=j;var dish=set0[j];float land=hit+dish.Late+.06f;var mark=chest+SZ*(.45f-.17f*j)+x*(.12f*((j%3)-1))-d*.15f;var fall=(foot+d.Rotated(SZ,-.9f+.36f*j)*(.7f+.16f*(j%3))+fh*.35f)with{Z=.12f};
            Vector3 Seat(float t)=>At(t)+Set(t)*(dish.Seat+SZ*(.05f*MathF.Abs(MathF.Sin(t*27+jj))*(t>go&&t<hit?1:0)))*size;
            Flesh(f,null,"Dish",()=>Of("ghoul "+dish.Name,dish.Form,dish.Lo,dish.Hi,.0205f,p=>dish.Name switch{"candelabrum"=>new(p.Z>(MathF.Abs(p.X)<.15f?.83f:.75f)?1:0,p.Z>(MathF.Abs(p.X)<.15f?.64f:.56f)?1:0,0),"bird"=>new(0,p.Z<.05f?0:MathF.Sin(p.X*14)*MathF.Sin(p.Y*13+p.Z*9)>.4f?.9f:0,p.Z<.05f?.5f:0),"cup"=>new(p.Z is >.31f and <.39f&&new Vector2(p.X,p.Y).Length()<.15f?.8f:0,0,0),_=>new(0,p.Z>.03f&&new Vector2(p.X,p.Y).Length()<.2f?.9f:0,0)}),dish.Skin,.1f,dying?2.5f:2.56f,t=>{
                if(!dying||t<hit)return Put(Seat(t)+(t>hit?way*(.16f*Tug(t,hit,.3f))+SZ*(.2f*Tug(t,hit,.24f)):Vector3.Zero),Set(t),size);
                float u=Math.Clamp((t-hit)/(land-hit),0,1),v=Math.Clamp((t-land)/.3f,0,1);var a=Seat(hit);var p=t<land?a.Lerp(mark,u)+SZ*(.35f*Crest(u)):mark.Lerp(fall,v)+SZ*(.4f*Crest(v)-.0f);return Put(p,new Basis(SZ.Cross(way),dish.Spin*(MathF.Min(t,land+.3f)-hit))*Set(hit),size);},.08f,.12f);
            if(dying){Pop(f.Light("Dish lands",mark+face*.5f,1.9f+.2f*(j%2),j%2==0?GhoulPale:new("ffe0a0"),Surface.Starburst,.95f),land-.01f,.13f);Slivers(f,mark,-way,.9f,3,j==1?new("7a5a34"):GhoulMarble.Lightened(.2f),land,.09f);TurfKick(f,fall with{Z=.04f},land+.3f,2,.3f);}}
        var blow=foot-d*.35f+SZ*(tall*size)+face*.2f;HcBurst(c,HcWorld(m,.5f),hit,5.2f,12);Pop(f.Light("Table rams",blow+face*.4f,3.8f,GhoulPale,Surface.Starburst,1),hit-.01f,.18f);TurfKick(f,foot,hit,8,1.1f);HcLamp(f.Hub("Table lamp",chest+fh*1.0f),c,new("ffd27a"),4,.7f,hit-.02f,2.1f);
        if(dying){HcBurst(c,HcWorld(m),1.76f,4.6f,9);Fell(c,m,1.7f,d,2.78f);}
        else{Stagger(c,m,hit,d,.42f,.36f,.9f);}
        return 0;
    }

    // ── Spoiled Meat · the cut that turns ────────────────────────────────────
    static float CutLine(Vector3 p){var q=new Vector2(p.X,p.Z);float a=MathF.Atan2(q.Y,q.X);float r=.74f+.12f*MathF.Cos(a-.5f)+.09f*MathF.Cos(2*a+.6f)+.03f*MathF.Sin(5*a);float d=q.Length()-r;float nick=new Vector2(q.X-.02f,q.Y+.86f).Length()-.2f;return MathF.Max(d,-nick);}
    static float CutBone(Vector3 p)=>Join(Chain(p,.05f,(new(-.4f,0,.44f),.09f),(new(.02f,0,.4f),.07f),(new(.42f,0,.46f),.1f)),Chain(p,.05f,(new(.02f,0,.4f),.07f),(new(-.02f,0,.0f),.055f),(new(.02f,0,-.38f),.075f)),.06f);
    static float SteakCut(Vector3 p)
    {
        // A thick cut on the bone. The cut face looks along -Y and +Y.
        float line=CutLine(p);float d=MathF.Max(line,MathF.Abs(p.Y)-.15f+.05f*Ease(line,-.14f,0));d=(-Join(-d,-(line+MathF.Max(0,MathF.Abs(p.Y)-.08f)*1.2f),.05f)+.012f*MathF.Sin(p.X*17+p.Z*5)*MathF.Sin(p.Z*13))*.8f;d=Bite(d,MathF.Max(MathF.Abs(line+.13f)-.012f,.11f-MathF.Abs(p.Y)),.015f);return Join(d,CutBone(p with{Y=MathF.Max(0,MathF.Abs(p.Y)-.13f)}),.025f);
    }
    static float MeatGrub(Vector3 p){float d=1e9f;for(int j=0;j<6;j++)d=Join(d,Egg(p,new(.09f*MathF.Sin(j*.6f),0,.1f*j),new(.075f-.005f*j,.075f-.005f*j,.075f)),.02f);return d;}
    float TurnedMeat(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float healed=.62f,smell=1.02f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=GhoulStudy!;bool caught=!s.Clean;int m=s.Foe,self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var fh=(face with{Z=0}).Normalized();var up=(SZ-face*face.Z).Normalized();var nose=HcChest(c,self)+SZ*.45f+(chest-HcChest(c,self)).Normalized()*.6f;
        // He is always sniffing.
        for(int k=0;k<3;k++){int kk=k;float a=.1f+.16f*k;InkStroke(f,"Sniff",t=>{float u=Math.Clamp((t-a)/.4f,0,1);var o=(x*MathF.Cos(k*2.1f)+up*MathF.Sin(k*2.1f+.6f));return nose+o*(1.1f*(1-u))+face*.2f+up*(.12f*MathF.Sin(u*9+kk));},t=>(Math.Clamp(t-.16f,a,a+.396f),Math.Clamp(t,a+.004f,a+.4f)),face,SZ,.07f,.2f,a,a+.55f,GhoulInk);}
        if(!caught)return 0;
        // A friend of the foe heals him. Good food, straight off the block.
        Pop(f.Light("Healed",chest+face*.6f,2.6f,new("fff2c8"),Surface.Starburst,.9f),healed-.01f,.18f);for(int j=0;j<7;j++){float a=j*.9f;var o=SX.Rotated(SZ,a);HcSpan(Lit(f.Limb("Healing",foot+o*.6f+SZ*.1f,foot+o*.55f+SZ*(1.2f+.3f*(j%3)),.07f,new("bfe88a"),Surface.Plain),.8f),healed+.012f*j,healed+.3f,.08f);}
        GreenRise(f,c,m,healed+.02f);
        var hang=crown+SZ*1.05f+face*.25f;var slap=chest+SZ*.42f+face*.45f-x*.5f;var fall=(foot+fh*.95f+x*.25f)with{Z=.16f};
        float Rot(float t)=>Ease(t,smell+.1f,hit-.06f);
        Vector3 At(float t)=>Track(t,(.84f,crown+SZ*1.4f+face*.2f,crown+SZ*1.4f,1),(1.06f,hang,crown+SZ*1.5f+face*.3f,1),(1.46f,hang-SZ*(.06f*Rot(t))+x*(.04f*MathF.Sin(t*30)*Rot(t)),hang,1),(hit,slap,hang+SZ*.35f,1.8f),(1.84f,slap-SZ*.12f,slap,1),(2.06f,fall,slap-SZ*.2f+fh*.6f,1.5f),(2.7f,fall,fall,1));
        Basis Set(float t){var b=Stand(x,up);float flop=1.35f*Ease(t,1.9f,2.06f);return new Basis(x,-flop)*b*new Basis(SY,.12f*MathF.Sin(t*4)-.25f*Ease(t,1.46f,hit));}
        Flesh(f,null,"Cut of meat",()=>Of("ghoul cut",SteakCut,new(-1.02f,-.28f,-.96f),new(1.04f,.28f,1.0f),.0255f,p=>{float line=CutLine(p);bool bone=CutBone(p with{Y=0})<.025f&&MathF.Abs(p.Y)>.1f;float vein=MathF.Abs(MathF.Sin(p.X*9+2*MathF.Sin(p.Z*5))+.4f*MathF.Sin(p.Z*13));return new(bone?.45f:0,bone||line>-.12f?1:vein<.14f?.8f:0,!bone&&line is >-.16f and <-.12f?.6f:0);}),Ghoulish(new("8c2a24"),new("d8bd90"),new("fff0b0"),.4f,1.2f,.22f),.84f,2.6f,t=>{float g=.35f+.65f*Ease(t,.84f,1.0f);return new(Set(t)*Basis.FromScale(new Vector3(1+.1f*Rot(t),1-.25f*Rot(t)-.3f*Tug(t,hit,.3f),1+.12f*Tug(t,hit,.3f)-.1f*Rot(t))*.86f*g),At(t));},.04f,.22f,(q,t)=>{
            float r=Rot(t);q.SetShaderParameter("base",new Color("8c2a24").Lerp(new("4c2c3c"),r));q.SetShaderParameter("second",new Color("d8bd90").Lerp(new("8c9a4c"),r));q.SetShaderParameter("vein",new Color("fff0b0").Lerp(MoonRot,r));q.SetShaderParameter("ember",.45f*(1-r)+.7f*r);q.SetShaderParameter("line",.004f+.02f*r);q.SetShaderParameter("crawl",.1f+.9f*r);});
        // The ghoul's breath finds it and it goes off from the edge inwards.
        foreach(int k in new[]{-1,0,1}){int kk=k;InkStroke(f,"Bad breath",t=>{float u=Math.Clamp((t-smell)/.3f,0,1);return nose.Lerp(hang,u)+SZ*(.8f*Crest(u))+x*(.28f*kk*MathF.Sin(u*6))+up*(.18f*kk*Crest(u));},t=>(Math.Clamp(t-.16f,smell,smell+.296f),Math.Clamp(t,smell+.004f,smell+.3f)),face,SZ,.11f,.2f,smell,smell+.5f,(new("f2ffc0"),MoonRot,new("35501a")));}
        for(int j=0;j<6;j++){int jj=j;float a=j*1.05f+.3f;float at=1.2f+.045f*j;var seat=new Vector3(.52f*MathF.Cos(a),-.1f,.5f*MathF.Sin(a));Flesh(f,null,"Grub",()=>Of("ghoul grub",MeatGrub,new(-.14f,-.12f,-.12f),new(.2f,.12f,.62f),.0165f,p=>new(0,p.Z>.46f?.9f:0,MathF.Sin(p.Z*62)>.6f?.5f:0)),Ghoulish(new("a59c6c"),new("4a3018"),MoonRot,.2f,1f,.2f),at,2.5f,t=>{var b=Set(t);float peep=Ease(t,at,at+.16f)*(.8f+.2f*MathF.Sin(t*11+jj));return Put(At(t)+b*(seat with{Y=-.02f-.22f*peep})*.86f,b*new Basis(SX,MathF.PI*.5f+.4f*MathF.Sin(t*9+jj))*new Basis(SZ,a),.62f);},.03f,.1f);}
        for(int j=0;j<7;j++){int jj=j;float at=1.22f+.03f*j;var fly=f.Hub("Fly",default);HcSpan(fly,at,2.5f,.03f);fly.Animate=(q,l)=>{float t=at+l;float a=t*(9+jj)+jj*2;q.Node.Position=At(t)+x*((.85f+.1f*(jj%3))*MathF.Cos(a))+up*(.6f*MathF.Sin(a*1.3f+jj))+face*(.35f*MathF.Sin(a*.7f));};HcSpan(On(f.Ovoid("Fly body",default,x,.07f,.12f,new("141810"),Surface.Bronze),fly),at,2.5f,.03f);HcSpan(On(f.Ovoid("Fly wing",up*.05f,up,.05f,.1f,new("b8c8a0"),Surface.Veil),fly),at,2.5f,.03f);}
        HcBurst(c,HcWorld(m,.85f),hit,3.6f,7);Pop(f.Light("Meat slaps",slap+face*.4f,3.0f,new("f2ffc0"),Surface.Starburst,1),hit-.01f,.17f);Spatter(f,slap,fh*.4f,10,hit,1.1f,new("7d9a3a"),new("4a3a1c"));Stagger(c,m,hit,-fh,.1f,.26f,.6f);HcLamp(f.Hub("Meat lamp",hang+fh*.6f),c,MoonRot,4,.5f,1.1f,2.2f);
        for(int j=0;j<5;j++){float a=j*1.26f;float at=hit+.03f*j;Fume(f,null,"Stink",LowBank,(new("5f7a24"),new("a9b95a"),MoonRot),.7f,at,at+.6f,t=>Put(slap+x*(.4f*MathF.Cos(a))+up*(.3f*MathF.Sin(a)+.5f*(t-at)),new Basis(SZ,a+t*2),.24f+.3f*(t-at)));}
        return 0;
    }
}
