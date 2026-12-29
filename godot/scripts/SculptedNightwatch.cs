using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Risen Watchman's casts. The town is gone and he is still on duty: rusted iron with the forge light left in it,
// grave marble, a gate, a barrier, and bones that know their places.
public partial class Valley
{
    public MarshalCase? WatchStudy;
    static readonly Color RustDeep=new("4a2a20"),WatchRust=new("a24e22"),RustPale=new("d98a48"),IronOld=new("3a3d44"),IronClean=new("aab4c4"),GraveMarble=new("8b94a6"),GraveVein=new("7a808f"),GraveGold=new("e6b84e"),
        WatchBone=new("b39c74"),WatchBoneDark=new("6e5a44"),WatchWood=new("7a5636"),WeedDark=new("20503c"),PoolDark=new("143a52");
    static RotSkin OldIron(Casting c,float ember=.8f)=>new(IronOld.Lerp(WatchRust,.55f),RustDeep,c.Main,c.Main.Lerp(c.Light,.3f).Darkened(.25f),ember,4.5f,.35f,.45f,.12f,.04f);
    Vector3 WatchWay(Casting c,int foe){var d=W(Places[foe]-c.Centre)-HcFoot(c,c.Who.Id);d.Z=0;return d.Normalized();}

    // ── Shared forms ─────────────────────────────────────────────────────────
    static float BoneGrip(Vector3 p)
    {
        float d=Chain(p,.05f,(new(-.05f,-.16f,-.7f),.075f),(new(0,-.17f,-.32f),.06f),(new(0,-.15f,-.12f),.1f));d=Join(d,Chain(p,.05f,(new(.06f,-.2f,-.68f),.05f),(new(.09f,-.19f,-.3f),.045f)),.03f);d=Join(d,Egg(p,new(0,-.13f,0),new(.2f,.07f,.17f)),.07f);
        for(int j=0;j<4;j++){float x=-.17f+.115f*j;d=Join(d,Chain(p,.025f,(new(x,-.13f,.1f),.05f),(new(x,.03f,.17f),.038f),(new(x,.15f,.08f),.042f),(new(x,.13f,-.07f),.024f)),.025f);}
        return Join(d,Chain(p,.03f,(new(-.17f,-.1f,-.1f),.05f),(new(-.14f,.06f,-.15f),.038f),(new(.0f,.15f,-.12f),.026f)),.03f);
    }
    static float WatchSkull(Vector3 p)
    {
        float d=Join(Egg(p,new(-.03f,0,.09f),new(.27f,.21f,.23f)),Egg(p,new(.12f,0,-.07f),new(.15f,.13f,.15f)),.07f);foreach(int s in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(.17f,s*.03f,.06f),.035f),(new(.17f,s*.15f,.07f),.035f)),.04f);d=Join(d,Chain(p,.02f,(new(.15f,s*.14f,-.05f),.036f),(new(-.02f,s*.18f,-.03f),.025f)),.03f);d=Bite(d,Egg(p,new(.21f,s*.085f,.0f),new(.09f,.062f,.058f)),.02f);}
        d=Bite(d,Egg(p,new(.27f,0,-.1f),new(.05f,.03f,.05f)),.01f);for(int j=0;j<5;j++)d=Join(d,Slab(p,new(.225f-.015f*MathF.Abs(j-2),.045f*(j-2),-.21f),new(.025f,.018f,.035f),.01f),.012f);
        return Bite(d,Egg(p,new(-.02f,0,-.28f),new(.13f,.11f,.13f)),.03f);
    }
    static float WatchJaw(Vector3 p){float d=1e6f;foreach(int s in new[]{-1,1})d=Math.Min(d,Chain(p,.04f,(new(-.03f,s*.15f,.0f),.035f),(new(.02f,s*.135f,-.15f),.045f),(new(.2f,s*.05f,-.17f),.045f),(new(.215f,0,-.17f),.047f)));for(int j=0;j<5;j++)d=Join(d,Slab(p,new(.215f-.015f*MathF.Abs(j-2),.045f*(j-2),-.11f),new(.022f,.017f,.03f),.01f),.012f);return d;}
    static float RibCage(Vector3 p)
    {
        float d=Chain(p,.05f,(new(-.17f,0,-.55f),.06f),(new(-.2f,0,0),.055f),(new(-.1f,0,.5f),.055f));for(int j=0;j<9;j++)d=Join(d,Egg(p,new(-.235f+.014f*MathF.Abs(j-3),0,-.5f+.115f*j),new(.075f,.05f,.035f)),.03f);
        d=Join(d,Chain(p,.03f,(new(.2f,0,.36f),.05f),(new(.24f,0,.0f),.035f)),.03f);
        for(int j=0;j<6;j++){float z=.34f-.115f*j,w=.24f+.055f*MathF.Sin((j+1)*.55f),e=j<4?.2f:.12f;foreach(int s in new[]{-1,1})d=Join(d,Chain(p,.02f,(new(-.18f,s*.05f,z+.05f),.034f),(new(-.12f,s*w*.85f,z+.02f),.03f),(new(.06f,s*w,z-.05f),.03f),(new(e,s*(j<4?.06f:.15f),z-.07f),.022f)),.025f);}
        foreach(int s in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(.18f,s*.03f,.4f),.035f),(new(.06f,s*.38f,.45f),.045f)),.03f);d=Join(d,Slab(p.Rotated(SY,.15f),new(-.2f,s*.22f,.25f),new(.025f,.11f,.15f),.03f),.04f);}
        return Join(d,Hoop(p,new(-.06f,0,-.66f),new Vector3(.25f,0,1).Normalized(),.2f,.06f),.08f);
    }
    static float FoldedArm(Vector3 p)
    {
        float d=Chain(p,.03f,(new(0,.42f,.42f),.075f),(new(.04f,.47f,.1f),.042f),(new(.12f,.46f,-.12f),.065f));d=Join(d,Chain(p,.03f,(new(.12f,.46f,-.12f),.055f),(new(.32f,.12f,.08f),.038f),(new(.34f,-.06f,.2f),.045f)),.03f);d=Join(d,Chain(p,.02f,(new(.16f,.43f,-.08f),.035f),(new(.36f,.12f,.13f),.027f)),.02f);
        for(int j=0;j<4;j++)d=Join(d,Chain(p,.015f,(new(.35f,-.06f,.17f+.03f*j),.026f),(new(.37f,-.2f,.17f+.052f*j),.02f),(new(.33f,-.29f,.15f+.055f*j),.012f)),.015f);return d;
    }

    // ── Sunder · the notched falchion ────────────────────────────────────────
    static (float Low,float High) FalchionLine(float x){float u=Math.Clamp((x-.12f)/2.3f,0,1);float low=-.13f-.33f*MathF.Pow(u,1.4f)*MathF.Sqrt(Math.Max(0,1-MathF.Pow(u,9)));float high=.15f-.05f*u-(u>.74f?(u-.74f)*(u-.74f)*6.2f:0);return(low,high);}
    static float Falchion(Vector3 p)
    {
        var (low,high)=FalchionLine(p.X);float wedge=.012f+.055f*Math.Clamp((p.Z-low)/.3f,0,1);float d=MathF.Max(MathF.Max(p.Z-high,low-p.Z)*.72f,MathF.Abs(p.Y)-wedge);d=MathF.Max(d,MathF.Max(.05f-p.X,p.X-2.42f));
        foreach(var (x,r) in new[]{(.72f,.07f),(1.1f,.05f),(1.36f,.1f),(1.83f,.065f),(2.1f,.05f)}){float z=FalchionLine(x).Low;d=Bite(d,Egg(p,new(x,0,z),new(r,.2f,r*1.3f)),.012f);}
        foreach(var (x,z) in new[]{(.55f,.02f),(.95f,-.1f),(1.5f,-.02f),(1.95f,-.16f)})foreach(int s in new[]{-1,1})d=Bite(d,Egg(p,new(x,s*.075f,z),new(.1f,.03f,.06f)),.015f);
        d=Join(d,Slab(p,new(1.05f,0,.1f),new(.95f,.075f,.022f),.02f),.02f);d=Join(d,Chain(p,.04f,(new(.06f,0,-.42f),.06f),(new(.0f,0,-.1f),.075f),(new(.02f,0,.2f),.075f),(new(.12f,0,.36f),.055f)),.04f);
        d=Join(d,Rod(p,new(-.02f,0,0),new(-.6f,0,0),.07f,.062f)+.012f*MathF.Sin(p.X*46),.03f);return Join(d,Egg(p,new(-.7f,0,0),new(.13f,.13f,.13f)),.03f);
    }
    static float RustScab(Vector3 p,int k){float r=new Vector2(p.X*(k%2==0?1:.75f),p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float edge=.3f+.05f*MathF.Sin(a*3+k)+.035f*MathF.Sin(a*7+2*k);float bend=.35f*p.X*p.X+.12f*p.Y;return MathF.Max(MathF.Abs(p.Z-bend+.012f*MathF.Sin(p.X*30+k)*MathF.Sin(p.Y*26))-.022f-.02f*Math.Clamp(1-r/.3f,0,1),r-edge)*.6f;}
    static ArrayMesh Scab(int k)=>Of("rust scab "+k,p=>RustScab(p,k),new(-.44f,-.42f,-.12f),new(.44f,.42f,.16f),.027f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(r>.24f?.75f:0,MathF.Sin(p.X*17+k)*MathF.Sin(p.Y*19)>.1f?.9f:0,0);});
    float RustFalchion(Casting c)
    {
        c.Beats(.36f,.6f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};AfterBodies(f);var s=WatchStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);if(side.Dot(face)<0)side=-side;var iron=OldIron(c,.9f);
        // A fist of bones closes on it. One heave, one cut, and the rust stays behind on the foe.
        float run=d.Dot(x)<0?-1:1;var over=(x*run+d*.25f).Normalized();var pivot=chest-over*1.95f+face*.75f+SZ*.1f;
        float Swing(float t){float up=-.3f-1.35f*Ease(t,.1f,.52f)-.12f*Ease(t,.52f,.64f);float u=Math.Clamp((t-.64f)/(hit-.64f),0,1);float down=up+(1.72f)*u*u;return t>hit?down+.3f*(1-MathF.Exp(-12*(t-hit)))-.5f*Ease(t,1.02f,1.4f):down;}
        Transform3D Blade(float t){float a=Swing(t);var way=over*MathF.Cos(a)-SZ*MathF.Sin(a);var top=SZ*MathF.Cos(a)+over*MathF.Sin(a);var at=pivot+SZ*(.35f*Ease(t,.12f,.5f)-.4f*Ease(t,.64f,hit))-over*(.3f*Ease(t,1.02f,1.4f));return Put(at,Stand(way,top)*new Basis(SX,.18f),1.02f);}
        float Bare(float t)=>Ease(t,.66f,.9f);
        Flesh(f,null,"Falchion",()=>Of("watch falchion",Falchion,new(-.86f,-.2f,-.66f),new(2.5f,.2f,.46f),.0275f,p=>{var (low,_)=FalchionLine(p.X);float edge=p.X>.1f?Near(p.Z-low,.07f):0;return new(edge*.8f+(p.X>.15f&&MathF.Abs(p.Z-.03f)<.018f?.8f:0),p.X<-.02f&&p.X>-.62f?.9f:edge,p.X<.15f?.35f:0);}),iron,.05f,1.44f,Blade,.24f,.26f,(q,t)=>{q.SetShaderParameter("base",WatchRust.Lerp(IronClean,Bare(t)));q.SetShaderParameter("second",RustDeep.Lerp(IronOld,Bare(t)));q.SetShaderParameter("metal",.45f+.4f*Bare(t));q.SetShaderParameter("ember",.9f+1.3f*Near(MathF.Abs(t-hit),.16f));});
        Flesh(f,null,"Bone fist",()=>Of("bone grip",BoneGrip,new(-.27f,-.3f,-.8f),new(.25f,.24f,.26f),.022f,p=>new(0,0,.6f*Near(MathF.Abs(p.Z+.03f),.08f))),new(WatchBone,WatchBoneDark,c.Main,c.Main.Darkened(.3f),.3f,6f,.4f,0,.2f,.03f),.02f,1.42f,t=>Blade(t)*Put(new(-.3f,0,0),new Basis(SX,MathF.PI*.5f),.74f),.18f,.26f);
        InkStroke(f,"Falchion wake",t=>Blade(t)*new Vector3(2.2f,0,-.3f),t=>(Math.Clamp(t-.1f,.64f,hit),Math.Clamp(t,.645f,hit+.02f)),face,SZ,.3f,.25f,.64f,hit+.3f,(c.Light,c.Main,RustDeep));
        // The sheet of rust carries on where the steel stops.
        for(int j=0;j<15;j++){
            int jj=j;float r=.6f+1.6f*(j%8)/7f,go=.715f+.005f*j;var born=Blade(go)*new Vector3(r,0,.02f);var way=over*(1.0f+.25f*(j%4))+face*(.4f*((j*5%7)-3)/3f)-SZ*(.2f*(j%3));
            Flesh(f,null,"Rust scale",()=>Scab(jj%3),iron with{Base=WatchRust,Ember=.7f,Heart=RustPale.Darkened(.35f)},go,1.1f+.04f*(j%6),t=>{float l=t-go;var p=born+way*(1.65f*(1-MathF.Exp(-3.6f*l)))-SZ*(5.2f*l*l);p.Z=Math.Max(.08f,p.Z);return Put(p,new Basis((side+SZ*.3f*(jj%3-1)).Normalized(),l*(9+jj%4)+jj)*new Basis(SZ,jj),.5f+.16f*(jj%4));},0,.26f);
        }
        for(int j=0;j<12;j++){var o=x.Rotated(face,j*.524f);var grit=Lit(f.Ovoid("Rust grit",chest,SZ,.05f,.09f,j%2==0?RustPale:c.Light,Surface.Plain),j%2==0?.4f:.9f);Arc(grit,chest+o*.2f,(foot+d*(.5f+.1f*j)+o*(.6f+.08f*j))with{Z=.05f},.5f+.1f*(j%3),8);Brief(grit,hit+.005f*j,.4f);}
        HcBurst(c,HcWorld(m),hit,3.6f,10);Pop(f.Light("Blade bites",chest+face*.7f,4.0f,c.Light,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+face*.3f,d,1.5f,9,RustPale,hit,.12f);Stagger(c,m,hit,d,.18f,-.14f,.55f);HcLamp(f.Hub("Blade lamp",chest),c,c.Light,6,2.2f,hit-.02f,1.1f);
        if(s.Improved){for(int j=0;j<5;j++){float at=.98f+.05f*j;var hub=f.Hub("Mend spark",default);HcSpan(hub,at,at+.4f,.02f);int jj=j;hub.Animate=(q,l)=>{float a=jj*1.256f+l*7;q.Node.Position=Runner(c)+SX.Rotated(SZ,a)*(.6f-.5f*l)+SZ*(.3f+3.2f*l);};HcSpan(On(Lit(f.Ovoid("Mend mote",default,SZ,.12f,.2f,Vow,Surface.Plain),.7f),hub),at,at+.4f,.1f);}GreenRise(f,c,c.Who.Id,1.16f);}
        return 0;
    }

    // ── Guard · crossed halberds ─────────────────────────────────────────────
    static float Halberd(Vector3 p)
    {
        float d=Rod(p,new(0,0,-.1f),new(0,0,3.05f),.056f,.05f)+.006f*MathF.Sin(p.Z*30);float u=(p.Z-2.62f)/.42f,edge=.62f-.16f*u*u;float web=.13f+.1f*Math.Clamp(p.X/.6f,0,1);
        float axe=MathF.Max(MathF.Max(MathF.Abs(p.Z-2.62f)-(.16f+.42f*MathF.Pow(Math.Clamp(p.X/.62f,0,1),1.6f)),p.X-edge),MathF.Max(-p.X,MathF.Abs(p.Y)-(.05f-.055f*Math.Clamp((p.X-.2f)/.45f,0,.85f))))*.75f;axe=Bite(axe,Egg(p,new(.27f,0,2.62f),new(.07f,.2f,.07f)),.015f);foreach(float z in new[]{2.42f,2.85f})axe=Bite(axe,Egg(p,new(.62f,0,z),new(.09f,.2f,.045f)),.015f);d=Join(d,axe,.03f);
        d=Join(d,Chain(p,.03f,(new(-.03f,0,2.66f),.085f),(new(-.3f,0,2.68f),.055f),(new(-.52f,0,2.5f),.035f),(new(-.58f,0,2.32f),.008f)),.03f);d=Join(d,Chain(p,.02f,(new(0,0,2.98f),.085f),(new(0,0,3.12f),.06f),(new(0,0,3.68f),.006f)),.03f);
        d=Join(d,Slab(p,new(0,0,2.6f),new(.085f,.085f,.36f),.03f),.02f);foreach(float z in new[]{.0f,1.2f,2.18f})d=Join(d,Hoop(p,new(0,0,z),SZ,.06f,.03f),.015f);return d;
    }
    static float WatchLamp(Vector3 p)
    {
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float hex=r*MathF.Cos(MathF.IEEERemainder(a,MathF.PI/3))/1f;float d=1e6f;foreach(float z in new[]{-.27f,.2f})d=Math.Min(d,MathF.Max(MathF.Abs(p.Z-z)-.04f,MathF.Max(hex-.23f,.14f-hex)));
        for(int j=0;j<6;j++){var o=new Vector3(MathF.Cos((j+.5f)*MathF.PI/3),MathF.Sin((j+.5f)*MathF.PI/3),0)*.23f;d=Join(d,Rod(p,o+SZ*-.27f,o+SZ*.2f,.026f,.026f),.02f);}
        float roof=MathF.Max(hex-(.27f-.62f*(p.Z-.22f)),MathF.Max(.22f-p.Z,p.Z-.52f))*.75f;d=Join(d,roof,.02f);d=Join(d,MathF.Max(MathF.Abs(p.Z+.3f)-.025f,hex-.24f),.02f);return Join(d,Hoop(p,new(0,0,.62f),SY,.1f,.026f),.02f);
    }
    float CrossedWatch(Casting c)
    {
        c.Beats(.5f,.84f,1.34f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=WatchStudy!;var face=HcCam(c);var x=SZ.Cross(face);var d=WatchWay(c,s.Foe);var side=(x with{Z=0}).Normalized();var flat=SZ.Cross(side);if(flat.Dot(d)<0)flat=-flat;var iron=OldIron(c,.75f);Color flame=c.Light;
        foreach(int m in c.Marks){
            int row=Array.IndexOf(c.Marks,m);float late=.05f*row;var foot=HcFoot(c,m);var gate=foot+d*1.05f;float lockAt=hit;var knot=gate+SZ*1.37f;
            foreach(int k in new[]{-1,1}){
                int kk=k;var butt=gate+side*(k*.86f)+flat*(k*.08f);
                // Up out of the turf, straight as a parade, then they fall in against each other.
                Transform3D Pole(float t){float rise=Ease(t,.1f+late,.5f+late),fall=Math.Clamp((t-.84f)/(lockAt-.84f),0,1);fall*=fall;float lean=-kk*(.56f*fall);if(t>lockAt)lean*=1+.09f*MathF.Sin((t-lockAt)*50)*MathF.Exp(-10*(t-lockAt));var up=(SZ*MathF.Cos(lean)+side*MathF.Sin(lean)).Normalized();var outward=side*kk;outward=(outward-up*outward.Dot(up)).Normalized();return Put(butt-up*(3.3f*(1-rise)),Stand(-outward,up),.86f);}
                Flesh(f,null,"Halberd",()=>Of("watch halberd",Halberd,new(-.68f,-.13f,-.2f),new(.72f,.13f,3.74f),.031f,p=>{bool head=p.Z>2.2f;return new(head&&p.X>.36f?.75f*Near(MathF.Abs(p.X-.62f+.16f*MathF.Pow((p.Z-2.62f)/.42f,2)),.07f):p.Z>3.1f?.5f:0,!head?.95f:p.X>.42f?.9f:0,0);}),iron with{Second=WatchWood},.1f+late,1.78f,Pole,.1f,.3f,(q,t)=>q.SetShaderParameter("ember",.6f+1.5f*Near(MathF.Abs(t-lockAt-.05f),.18f)));
                HcGrow(f.Floor("Post hole",butt with{Z=.05f},.8f,SodDark,Surface.Fracture,1),.08f+late,.14f,1.96f,.3f);
                for(int j=0;j<4;j++){var o=SX.Rotated(SZ,j*1.7f+k);var clod=f.Ovoid("Post turf",butt,o,.09f,.13f,j%2==0?SodGreen:SodEarth,Surface.Bark);Arc(clod,butt+SZ*.05f,butt+o*.45f+SZ*.05f,.4f,7);Brief(clod,.14f+late+.01f*j,.36f);}
            }
            // The watch lamp is hung where they lock.
            float lit=lockAt+.04f;Transform3D Lamp(float t){float swing=.4f*MathF.Sin((t-lockAt)*13)*MathF.Exp(-2.4f*Math.Max(0,t-lockAt));return new Transform3D(new Basis(d,swing),knot-d*.12f)*Put(SZ*-.78f,new Basis(SZ,.4f),Ease(t,lit-.05f,lit+.08f));}
            Flesh(f,null,"Watch lamp",()=>Of("watch lamp",WatchLamp,new(-.33f,-.33f,-.36f),new(.33f,.33f,.76f),.0245f,p=>new(p.Z is >-.25f and <.18f?.7f:0,p.Z>.2f?.8f:0,0)),iron,lit-.05f,1.92f,Lamp,.08f,.28f);
            var glow=f.Hub("Lamp light",default);HcSpan(glow,lit,1.9f,.03f);glow.Animate=(p,l)=>{float t=l+lit;p.Node.Position=Lamp(t)*(SZ*-.04f);};HcSpan(On(Lit(f.Ovoid("Watch flame",default,SZ,.2f,.34f,flame,Surface.Plain),1f),glow),lit,1.86f,.12f);HcSpan(On(f.Light("Lamp halo",face*.3f,1.9f,flame,Surface.Corona,.75f),glow),lit,1.88f,.25f);
            Pop(f.Light("Halberds lock",knot+face*.4f,2.2f,flame,Surface.Starburst,1),lockAt-.01f,.18f);for(int j=0;j<6;j++){var o=x.Rotated(face,j*1.047f+.3f);var spark=Lit(f.Ovoid("Lock spark",knot,o,.05f,.17f,j%2==0?flame:RustPale,Surface.Plain),1f);Arc(spark,knot,knot+o*.75f-SZ*.6f,.2f,7);Brief(spark,lockAt+.004f*j,.3f);}
            HcGrow(f.Floor("Lamp pool",(foot+d*.35f)with{Z=.05f},3f,flame,Surface.Corona,.7f),lit,.2f,1.96f,.35f);HcLamp(glow,c,flame,4.5f,1.2f,lit,1.9f);
        }
        return 0;
    }

    // ── Helm Crack ───────────────────────────────────────────────────────────
    static float PotHelm(Vector3 p,int half)
    {
        float r=new Vector2(p.X,p.Y*1.06f).Length(),a=MathF.Atan2(p.Y,p.X);float wall=.5f-.13f*Math.Clamp((p.Z-.35f)/.6f,0,1)+.05f*Math.Clamp((.1f-p.Z)/.3f,0,1)+.1f*Math.Clamp(p.X/.5f,0,1)*MathF.Exp(-9*p.Y*p.Y)*Math.Clamp((.9f-p.Z)/.8f,0,1);float dent=.05f*Near(new Vector3(p.X-.4f,p.Y+.32f,p.Z-.62f).Length(),.26f)+.04f*Near(new Vector3(p.X+.1f,p.Y-.5f,p.Z-.25f).Length(),.22f);wall-=dent;
        float shell=MathF.Max(MathF.Abs(r-wall)-.045f,MathF.Max(-.18f-p.Z-.34f*Math.Clamp(p.X,0,.6f),p.Z-.98f));shell=Math.Min(shell,MathF.Max(MathF.Abs(p.Z-.95f+.1f*p.X*p.X)-.045f,r-wall));
        shell=Bite(shell,Slab(p,new(.5f,0,.5f),new(.3f,.42f,.05f),.03f),.02f);for(int j=0;j<3;j++)foreach(int s in new[]{-1,1})shell=Bite(shell,Slab(p,new(.5f,s*(.12f+.08f*j),.14f),new(.3f,.018f,.1f),.015f),.012f);
        shell=Join(shell,MathF.Max(MathF.Abs(r-wall-.05f)-.03f,MathF.Max(MathF.Abs(p.Y)-.06f,MathF.Max(-p.X,MathF.Max(-.2f-p.Z,p.Z-.97f)))),.02f);shell=Bite(shell,Slab(p,new(.6f,0,.5f),new(.12f,.06f,.03f),.01f),.01f);shell=Join(shell,MathF.Max(MathF.Abs(r-wall-.045f)-.03f,MathF.Max(MathF.Abs(p.Z-.63f)-.035f,-p.X-.05f)),.015f);shell=Join(shell,MathF.Max(MathF.Abs(r-wall-.03f)-.03f,MathF.Abs(p.Z-.93f)-.05f),.02f);
        for(int j=0;j<10;j++){float b=j*MathF.Tau/10+.3f;shell=Join(shell,Egg(p,new(.42f*MathF.Cos(b),.41f*MathF.Sin(b),.93f),new(.04f,.04f,.04f)),.012f);}
        float seam=p.X*.35f*0+p.Y+.07f*MathF.Sin(p.Z*13)+.035f*MathF.Sin(p.Z*29+p.X*4);return MathF.Max(shell,half==0?seam+.008f:-seam+.008f)*.9f;
    }
    static ArrayMesh HelmHalf(int k)=>Of("pot helm "+k,p=>PotHelm(p,k),new(-.72f,-.72f,-.46f),new(.8f,.72f,1.06f),.031f,p=>{float seam=MathF.Abs(p.Y+.07f*MathF.Sin(p.Z*13)+.035f*MathF.Sin(p.Z*29+p.X*4));return new(Near(seam,.05f),MathF.Abs(p.Y)<.075f&&p.X>.38f||MathF.Abs(p.Z-.63f)<.045f&&p.X>-.05f?1f:0,new Vector2(p.X,p.Y).Length()<.5f&&p.Z<.88f?.7f:0);});
    static float Pommel(Vector3 p){float d=Join(Egg(p,default,new(.36f,.36f,.3f)),Hoop(p,default,SZ,.35f,.055f),.03f);for(int j=0;j<8;j++){float a=j*MathF.Tau/8;d=Join(d,Egg(p,new(.35f*MathF.Cos(a),.35f*MathF.Sin(a),0),new(.085f,.085f,.12f)),.03f);}d=Join(d,Rod(p,new(0,0,.2f),new(0,0,1.15f),.1f,.085f)+.016f*MathF.Sin(p.Z*34),.05f);d=Join(d,Chain(p,.05f,(new(-.66f,0,1.12f),.075f),(new(0,0,1.22f),.12f),(new(.66f,0,1.12f),.075f)),.04f);return Join(d,MathF.Max(Slab(p,new(0,0,1.75f),new(.2f,.045f,.55f),.03f),0*p.X),.03f);}
    float RungHelm(Casting c)
    {
        c.Beats(.52f,.78f,1.36f,1.92f);
        const float hit=.98f,split=1.2f;
        var f=WakeRoom(c,2.08f);var s=WatchStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);if(side.Dot(x)<0)side=-side;var iron=OldIron(c,.85f);
        var look=(face*.8f-d*.6f)with{Z=0};look=look.Normalized();var seat=crown-SZ*.62f;Vector3 Body()=>W(Figures[m].GlobalPosition-c.Centre)-foot;
        // Down over the head, once round to find the eyes, and still.
        Transform3D Helm(float t){float u=Math.Clamp((t-.2f)/.34f,0,1);u*=u;var at=(seat+SZ*3.1f).Lerp(seat,u);float turn=-2.6f*(1-Ease(t,.12f,.66f));float ring=t>hit?.12f*MathF.Sin((t-hit)*55)*MathF.Exp(-7*(t-hit)):t>.54f?.07f*MathF.Sin((t-.54f)*40)*MathF.Exp(-9*(t-.54f)):0;at-=SZ*(.13f*Near(MathF.Abs(t-hit),.05f));return Put(at+Body(),new Basis(look,ring)*new Basis(SZ,turn)*Stand(look,SZ),1.0f);}
        for(int k=0;k<2;k++){
            int kk=k,sg=k==0?-1:1;var right=SZ.Cross(look);
            Flesh(f,null,"Helm half",()=>HelmHalf(kk),new RotSkin(IronOld.Lerp(IronClean,.35f),new("a8742c"),c.Main,c.Light,.3f,4f,.32f,.6f,.1f,.03f),.1f,1.8f,t=>{if(t<split)return Helm(t);float l=t-split;var from=Helm(split);var away=right*sg;float fall=Math.Min(l,.42f);var at=from.Origin+away*(3.5f*fall)+look*(.5f*fall)+SZ*(1.3f*fall-13f*fall*fall);float floor=.4f;if(at.Z<floor)at.Z=floor;float tip=Math.Min(1.5f,l*4.6f);tip+=l>.4f?.16f*MathF.Sin((l-.4f)*15)*MathF.Exp(-5*(l-.4f)):0;return new(new Basis(look,sg*tip)*from.Basis,at);},.16f,.3f,(q,t)=>{q.SetShaderParameter("ember",.25f+(t>hit?1.5f*MathF.Exp(-3f*(t-hit)):0));q.SetShaderParameter("heart",RustDeep.Darkened(.7f).Lerp(c.Main.Lerp(c.Light,.35f),t<hit?0:Ease(t,hit,hit+.08f)*(1-.7f*Ease(t,1.4f,1.7f))));});
        }
        // The hilt comes down pommel first.
        Transform3D Hilt(float t){float up=Ease(t,.34f,.74f);var at=crown+SZ*(.75f+.6f*up)-d*.5f-x*(.25f*up);float u=Math.Clamp((t-.8f)/(hit-.8f),0,1);at=at.Lerp(crown+SZ*.62f-d*.05f,u*u);if(t>hit)at+=SZ*(.7f*(1-MathF.Exp(-5*(t-hit))))-d*(.5f*Ease(t,hit,1.3f));float lean=.7f*up*(1-u*u)+.3f*Ease(t,hit,1.25f);return Put(at,new Basis(side,-lean*MathF.Sign(side.Dot(SZ.Cross(d))))*Stand(side,SZ),.78f);}
        Flesh(f,null,"Pommel",()=>Of("watch pommel",Pommel,new(-.78f,-.48f,-.34f),new(.78f,.48f,2.36f),.03f,p=>new(p.Z<-.12f?.8f:p.Z>1.3f?.3f+.6f*Near(MathF.Abs(p.X),.04f):0,p.Z is >.24f and <1.1f?.9f:0,0)),iron with{Base=IronOld.Lerp(IronClean,.35f),Second=WatchWood.Darkened(.3f),Metal=.7f},.32f,1.36f,Hilt,.16f,.22f);
        // It rings.
        for(int j=0;j<3;j++){var ring=Brief(f.Add("Helm toll",Shape.Torus,seat+SZ*.45f,1.5f,1.5f,j==0?c.Light:c.Main,Surface.Plain,Aim(SZ)),hit+.055f*j,.34f,.35f);ring.Thickness=.07f-.015f*j;Lit(ring,1f);}
        for(int j=0;j<8;j++){var o=look.Rotated(SZ,j*.785f+.2f);var beam=Lit(f.Limb("Toll light",seat+SZ*.45f+o*.66f,seat+SZ*(.45f+.08f*(j%3))+o*(1.35f+.2f*(j%2)),.05f,c.Light,Surface.Plain,kind:Shape.Cone),1f);Brief(beam,hit+.01f+.006f*j,.18f);}
        HcBurst(c,HcWorld(m,.9f),hit,3.6f,8);Pop(f.Light("Helm rung",crown+SZ*.4f+face*.5f,3.8f,c.Light,Surface.Starburst,1),hit-.01f,.2f);Stagger(c,m,hit,d,.12f,-.12f,s.Resisted?.45f:.9f);HcLamp(f.Hub("Helm lamp",crown),c,c.Light,6,2.6f,hit-.02f,1.5f);
        Pop(f.Light("Helm splits",seat+SZ*.4f+face*.6f,2.6f,c.Light,Surface.Spark,.9f),split-.01f,.2f);Spatter(f,seat+SZ*.4f,SZ*.2f,9,split,.9f,RustPale,c.Light);
        float held=s.Clean?.12f:.8f,left=Math.Max(0,held-.25f);
        for(int j=0;j<(int)MathF.Round((held-left)*20);j++){var from=crown+SZ*.44f+face*.2f+x*(-.4f+.17f*j);var chip=Lit(f.Ovoid("Rung time",from,SZ,.13f,.18f,AquaEdge,Surface.Plain),.9f);chip.Path.AddRange([from,from+x*(.3f*(j-2))+SZ*.6f,(from+x*(.55f*(j-2)))with{Z=.1f}]);Brief(chip,hit+.03f+.015f*j,.48f);}
        if(!s.Resisted){var stars=f.Hub("Rung stars",default);HcSpan(stars,1.3f,2.02f,.02f);stars.Animate=(p,l)=>{p.Node.Position=crown+Body()+SZ*.12f;p.Node.Basis=Turned(p,new Basis(SZ,l*6));};for(int j=0;j<4;j++)HcGrow(On(Lit(f.Ovoid("Rung star",SX.Rotated(SZ,j*1.571f)*.62f,SZ,.15f,.15f,LionGold,Surface.Plain),1f),stars),1.3f+.03f*j,.1f,2.0f,.12f);}
        return 0;
    }

    // ── Grave Guard · the stone knights ──────────────────────────────────────
    static float TombLid(Vector3 p)
    {
        // Lying on its back: X across, Y from the feet to the head, Z up out of the stone.
        float d=Slab(p,new(0,1.2f,0),new(.66f,1.2f,.12f),.05f);d=Bite(d,Slab(p,new(0,1.2f,.12f),new(.55f,1.08f,.035f),.02f),.02f);var q=p-new Vector3(0,0,.1f);
        float k=Join(Egg(q,new(0,2.0f,.1f),new(.17f,.2f,.16f)),Egg(q,new(0,1.5f,.06f),new(.33f,.33f,.15f)),.1f);k=Join(k,Egg(q,new(0,1.15f,.04f),new(.24f,.28f,.13f)),.1f);foreach(int s in new[]{-1,1}){k=Join(k,Egg(q,new(s*.32f,1.68f,.06f),new(.14f,.13f,.13f)),.05f);k=Join(k,Chain(q,.05f,(new(s*.34f,1.62f,.06f),.085f),(new(s*.36f,1.3f,.08f),.075f),(new(s*.07f,1.42f,.2f),.065f)),.04f);k=Join(k,Chain(q,.05f,(new(s*.13f,.98f,.05f),.12f),(new(s*.12f,.6f,.07f),.095f),(new(s*.11f,.3f,.06f),.08f),(new(s*.13f,.2f,.17f),.07f)),.04f);}
        k=Bite(k,Slab(q,new(0,2.0f,.25f),new(.12f,.022f,.05f),.01f),.012f);k=Join(k,Slab(q,new(0,2.02f,.24f),new(.018f,.17f,.03f),.01f),.015f);
        // The sword lies down the middle under his hands.
        k=Join(k,Slab(q,new(0,.8f,.2f),new(.045f,.56f,.03f),.02f),.02f);k=Join(k,Rod(q,new(-.2f,1.38f,.21f),new(.2f,1.38f,.21f),.032f,.032f),.02f);k=Join(k,Egg(q,new(0,1.62f,.23f),new(.06f,.06f,.05f)),.02f);d=Join(d,k,.04f);
        foreach(int s in new[]{-1,1})d=Join(d,Rod(p,new(s*.6f,.1f,.12f),new(s*.6f,2.3f,.12f),.035f,.035f),.02f);foreach(float y in new[]{.08f,2.32f})d=Join(d,Rod(p,new(-.6f,y,.12f),new(.6f,y,.12f),.035f,.035f),.02f);return d;
    }
    float StoneKnights(Casting c)
    {
        c.Beats(.5f,.82f,1.34f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=WatchStudy!;var face=HcCam(c);var d=WatchWay(c,s.Foe);var side=d.Cross(SZ);var stone=new RotSkin(GraveMarble,GraveGold.Darkened(.2f),AquaEdge,AquaEdge.Darkened(.25f),.4f,2.6f,.4f,0,.15f,.025f);
        foreach(int m in c.Marks){
            int row=Array.IndexOf(c.Marks,m);float late=.05f*row,land=hit;var foot=HcFoot(c,m);var hinge=foot+d*.78f;
            // Each lid lies face up in the grass, then stands on its foot and turns its knight to the living.
            Transform3D Lid(float t){float up=Ease(t,.12f+late,.4f+late);float u=Math.Clamp((t-.46f-late)/(land-.46f-late),0,1);u=u*u*(1.35f-.35f*u);float a=u*1.571f;if(t>land)a+=.05f*MathF.Sin((t-land)*46)*MathF.Exp(-11*(t-land));var along=d*MathF.Cos(a)+SZ*MathF.Sin(a);var outw=SZ*MathF.Cos(a)-d*MathF.Sin(a);var bx=along.Cross(outw);return new(new Basis(bx,along,outw).Scaled(Vector3.One*.92f),hinge+SZ*(.12f-.42f*(1-up)));}
            Flesh(f,null,"Tomb lid",()=>Of("tomb lid",TombLid,new(-.74f,-.08f,-.2f),new(.74f,2.5f,.48f),.0335f,p=>{bool knight=p.Z>.16f&&MathF.Abs(p.X)<.5f;bool rim=MathF.Abs(p.X)>.55f||p.Y<.13f||p.Y>2.27f;bool sword=MathF.Abs(p.X)<.055f&&p.Y<1.4f&&p.Z>.28f;return new(sword?.95f:p.Y is >1.97f and <2.03f&&p.Z>.24f&&MathF.Abs(p.X)<.13f?1:0,rim&&p.Z>.09f?.95f:0,knight?0:.35f);}),stone,.12f+late,1.94f,Lid,.24f,.34f,(q,t)=>q.SetShaderParameter("ember",.15f+.6f*Ease(t,land-.04f,land+.1f)*(1-.6f*Ease(t,1.25f,1.7f))));
            HcGrow(f.Floor("Grave cut",(hinge+d*.35f)with{Z=.05f},2.3f,SodDark,Surface.Fracture,1),.1f+late,.16f,1.98f,.3f);
            for(int j=0;j<7;j++){var o=side*(-.8f+.27f*j)+d*(j%2==0?.1f:.6f);var clod=f.Ovoid("Grave turf",hinge,SZ,.1f+.03f*(j%3),.15f,j%2==0?SodGreen:SodEarth,Surface.Bark);Arc(clod,hinge+o+SZ*.1f,hinge+o*1.35f+d*.4f+SZ*.05f,.45f,7);Brief(clod,.5f+late+.02f*j,.4f);}
            // It seats with a breath of cold light along the grass and a pane that joins it to the next.
            for(int j=0;j<2;j++){int sg=j==0?-1:1;InkStroke(f,"Seat light",t=>{float u=Math.Clamp((t-land)/.3f,0,1);return hinge+side*(sg*(.1f+.95f*u))+SZ*(.1f+2.2f*u*u);},t=>(Math.Clamp(t-.2f,land,land+.29f),Math.Clamp(t,land+.004f,land+.3f)),face,SZ,.085f,.4f,land,land+.6f,(WhiteEdge,c.Light,AquaEdge));}
            Pop(f.Light("Lid stands",hinge+SZ*1.2f+face*.6f,3f,c.Light,Surface.Starburst,.9f),land-.01f,.2f);Brief(f.Floor("Seat ring",hinge+SZ*.06f,2.8f,c.Light,Surface.Wave,.8f),land,.4f,.3f);HcLamp(f.Hub("Knight lamp",hinge+SZ*1.4f-d*.7f),c,c.Light,4,1.3f,land,1.9f);
            // The shield itself closes round the one it guards.
            var shell=f.Add("Grave ward",Shape.Sphere,HcChest(c,m)-SZ*.15f,2.3f,2.7f,AquaEdge.Lerp(c.Light,.4f),Surface.Corona,Aim(face));shell.Blend=Blend.Additive;HcGrow(shell,land+.06f,.18f,1.96f,.35f);
        }
        return 0;
    }

    // ── Rally Bones · three sentries ─────────────────────────────────────────
    float BoneMuster(Casting c)
    {
        c.Beats(.72f,1.34f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=WatchStudy!;var face=HcCam(c);var x=SZ.Cross(face);var d=WatchWay(c,s.Foe);var side=SZ.Cross(d);Color coal=new("ff7a26"),white=new("ffe2a0");var bone=new RotSkin(WatchBone,WatchBoneDark,coal,coal.Darkened(.2f),.35f,5f,.35f,0,.3f,.03f);
        ArrayMesh Skull()=>Of("watch skull",WatchSkull,new(-.34f,-.26f,-.28f),new(.32f,.26f,.36f),.0195f,p=>{float socket=new Vector3(p.X-.17f,MathF.Abs(p.Y)-.085f,p.Z).Length();return new(socket<.05f?.9f:0,p.Z<-.15f?.45f:0,socket is >.05f and <.095f?1f:p.X>.17f&&MathF.Abs(p.Y)<.035f&&p.Z is >-.16f and <-.05f?1:p.Z<-.1f&&p.X<.05f?.6f:0);});
        foreach(int m in c.Marks){
            int row=Array.IndexOf(c.Marks,m);float late=.06f*row;var foot=HcFoot(c,m);
            // A sentry stands at each friend's shoulder, on the side the foe is on.
            var stand=foot+d*1.0f+side*.0f;var look=d;Vector3 At(float t)=>stand+SZ*(1.32f+.03f*MathF.Sin(t*5+row))-(d*(.95f*Ease(t,1.94f,2.36f)))-SZ*(.25f*Ease(t,1.94f,2.36f));
            float Scale(float t)=>1.05f*(1-.35f*Ease(t,2.0f,2.4f));
            void Part(string name,Func<ArrayMesh> mesh,Vector3 home,Basis set,Vector3 lies,float go,int n){
                var from=foot+d*lies.X+side*lies.Y+SZ*.16f;var spin=new Vector3(n%2==0?1:-.4f,n%3-1,.6f).Normalized();
                Flesh(f,null,name,mesh,bone,.1f+late+.03f*n,2.42f,t=>{float up=Ease(t,.1f+late+.03f*n,.3f+late+.03f*n);float u=Math.Clamp((t-go)/.34f,0,1);u=u*u*(3-2*u);var body=Stand(look,SZ);var goal=At(t)+body*home*Scale(t);var p=(from-SZ*(.45f*(1-up))).Lerp(goal,u)+SZ*(.75f*Crest(u))+side*(.5f*(n%2==0?1:-1)*Crest(u));float shake=t<go?.12f*MathF.Sin(t*38+n)*Ease(t,go-.3f,go):0;return Put(p,body*new Basis(spin,(1-u)*(1.7f+n)+shake)*set,Scale(t));},.2f,.32f,(q,t)=>q.SetShaderParameter("ember",.3f+.8f*Near(MathF.Abs(t-go-.34f),.12f)+.8f*Near(MathF.Abs(t-hit),.2f)));
                Pop(f.Light("Bone seats",stand+SZ*1.32f+Stand(look,SZ)*home+face*.3f,1.3f,coal,Surface.Starburst,.9f),go+.33f,.13f);
            }
            Part("Rib cage",()=>Of("watch ribs",RibCage,new(-.38f,-.52f,-.8f),new(.36f,.52f,.62f),.027f,p=>new(p.Length()<.2f?.7f:p.X<-.08f&&MathF.Abs(p.Y)<.08f?.35f:0,0,p.X<-.1f?.4f:0)),default,Basis.Identity,new(.7f,-.35f,0),.5f+late,0);
            Part("Arm",()=>Of("watch arm L",FoldedArm,new(-.12f,-.34f,-.22f),new(.44f,.56f,.54f),.021f,p=>new(0,0,p.X>.3f&&p.Y<0?0:.25f)),default,Basis.Identity,new(1.1f,.55f,0),.72f+late,1);
            Part("Arm",()=>Of("watch arm R",p=>FoldedArm(new(p.X-.05f,-p.Y,p.Z+.12f)),new(-.08f,-.56f,-.34f),new(.5f,.34f,.42f),.021f,p=>new(0,0,p.X>.34f&&p.Y>0?0:.25f)),default,Basis.Identity,new(.35f,.75f,0),.86f+late,2);
            Part("Skull",Skull,new(.04f,0,.76f),Basis.Identity.Scaled(Vector3.One*.8f),new(1.3f,-.15f,0),1.04f+late,3);
            Flesh(f,null,"Jaw",()=>Of("watch jaw",WatchJaw,new(-.09f,-.22f,-.25f),new(.29f,.22f,.06f),.0185f,p=>new(0,0,p.X<.1f?.4f:0)),bone,1.2f+late,2.42f,t=>{var body=Stand(look,SZ);float open=t<hit?.7f*Ease(t,1.38f,1.5f)*(1-Math.Clamp((t-1.55f)/.05f,0,1)):.0f;return Put(At(t)+body*new Vector3(.04f,0,.76f)*Scale(t),body*new Basis(SY,open),Scale(t)*.8f);},.14f,.32f);
            // The heap was already warm.
            HcGrow(f.Floor("Charnel earth",(foot+d*.75f)with{Z=.05f},2.7f,SodDark,Surface.Fracture,1),.06f+late,.2f,2.6f,.4f);HcGrow(f.Floor("Charnel fire",(foot+d*.75f)with{Z=.07f},2.3f,coal,Surface.Corona,.8f),.2f+late,.4f,2.5f,.4f);
            for(int j=0;j<6;j++){float at=.3f+late+.16f*j;var p=foot+d*(.4f+.16f*j)+side*(.4f*((j*3%5)-2)/2f);int jj=j;for(int k=0;k<2;k++){int kk=k;InkStroke(f,"Grave flame",t=>{float u=Math.Clamp((t-at)/.42f,0,1);return p+x*((.1f+.05f*jj%.1f)*MathF.Sin(u*7+jj*2+kk*2.4f)*(1-.5f*u)+.09f*kk)+SZ*(.05f+(1.15f-.35f*kk)*u);},t=>(Math.Clamp(t-.2f,at,at+.41f),Math.Clamp(t,at+.004f,at+.42f)),face,SZ,.13f-.04f*kk,.16f,at,at+.62f,(white,coal,new Color("7a1c08")));}}
            // Jaws shut together. The watch is up.
            Pop(f.Light("Watch is up",stand+SZ*1.7f+face*.6f,3.4f,white,Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Muster ring",stand+SZ*.06f,3.2f,coal,Surface.Wave,.9f),hit,.42f,.3f);HcLamp(f.Hub("Sentry lamp",stand+SZ*1.5f),c,coal,5,1.7f,.8f,2.3f);
            for(int j=0;j<7;j++){var o=SX.Rotated(SZ,j*.9f);var spark=Lit(f.Ovoid("Muster spark",stand,SZ,.05f,.13f,j%2==0?white:coal,Surface.Plain),1f);var q=stand+o*.35f+SZ*1.1f;spark.Path.AddRange([q,q+o*.35f+SZ*.6f,q+o*.2f+SZ*1.35f]);Brief(spark,hit+.02f*j,.5f);}
        }
        return 0;
    }

    // ── Rusted Pike ──────────────────────────────────────────────────────────
    static float PikeShaft(Vector3 p)
    {
        float d=Rod(p,default,new(3.3f,0,0),.085f,.062f)+.01f*MathF.Sin(p.X*21+MathF.Atan2(p.Z,p.Y)*2);foreach(float x in new[]{.5f,1.5f,2.4f,3.2f})d=Join(d,Hoop(p,new(x,0,0),SX,.085f,.032f),.02f);
        for(int j=0;j<17;j++){float x=.25f+.17f*j,a=j*2.4f;var o=new Vector3(0,MathF.Cos(a),MathF.Sin(a));float r=.05f+.022f*(j%3);var at=new Vector3(x,0,0)+o*.09f;d=Join(d,Rod(p,at,at+o*r*1.3f,r,r*.55f),.02f);d=Bite(d,Egg(p,at+o*r*1.75f,new(r*.42f,r*.42f,r*.42f)),.01f);}
        return d;
    }
    static float PikeHead(Vector3 p)
    {
        float u=Math.Clamp(p.X/1.15f,0,1),w=.2f*MathF.Sin(MathF.Min(1,u*2.4f)*1.571f)*(1-MathF.Pow(u,2.2f))+.012f;float d=MathF.Max(MathF.Max(MathF.Abs(p.Z)-w,MathF.Max(-p.X,p.X-1.15f))*.8f,MathF.Abs(p.Y)-(.06f*(1-Math.Clamp(MathF.Abs(p.Z)/Math.Max(.02f,w),0,1))+.012f));
        foreach(var (x,z) in new[]{(.35f,.19f),(.62f,-.17f),(.82f,.11f)})d=Bite(d,Egg(p,new(x,0,z),new(.06f,.2f,.045f)),.012f);d=Join(d,Rod(p,new(-.4f,0,0),new(.1f,0,0),.09f,.06f),.03f);foreach(int s in new[]{-1,1})d=Join(d,Chain(p,.02f,(new(-.08f,0,s*.06f),.05f),(new(-.02f,0,s*.26f),.04f),(new(-.14f,0,s*.4f),.01f)),.025f);return d;
    }
    float DrownedPike(Casting c)
    {
        c.Beats(.52f,.98f,1.42f,2.3f);
        const float hit=1.2f,snap=1.36f;
        var f=WakeRoom(c,2.48f);var s=WatchStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);if(side.Dot(x)>0)side=-side;
        Color wet=new("4fc3ff"),pale=new("d8f6ff");var iron=new RotSkin(WatchRust,RustDeep,RustPale,RustPale.Darkened(.45f),.35f,5f,.5f,.3f,.3f,.035f);Vector3 Body()=>W(Figures[m].GlobalPosition-c.Centre)-foot;
        // Someone drowned at his post. The pool opens beside the foe and the pike comes up out of it on a slant.
        var pool=foot-d*1.5f+side*2.3f;pool.Z=0;var aim=(chest-SZ*.05f-(pool+SZ*.1f)).Normalized();
        HcGrow(f.Floor("Pool bed",pool+SZ*.04f,3.1f,PoolDark,Surface.Corona,1),.06f,.3f,2.36f,.4f);
        Fluid(f,null,"Black pool",pool+SZ*.05f,()=>Turnery([(0,.03f),(.5f,.04f),(.95f,.06f),(1.2f,0)],64,.035f,9),.08f,2.34f,(q,t)=>{q.SetShaderParameter("deep",PoolDark);q.SetShaderParameter("pale",new Color("2f6f8e"));q.SetShaderParameter("body",.95f);q.SetShaderParameter("fall",Ease(t,.08f,.42f)*(1-Ease(t,1.9f,2.34f)));q.SetShaderParameter("grain",new Vector2(9,3));q.SetShaderParameter("speed",1.8f);});
        for(int j=0;j<3;j++){var ring=Brief(f.Floor("Pool ring",pool+SZ*.09f,1.4f+.5f*j,pale,Surface.Wave,.7f),.2f+.17f*j,.4f,.3f);}
        const float reach=3.3f*1.1f;float len=(chest-pool).Length();Vector3 Dir(float t){float k=Ease(t,.68f,1.0f);return(aim*(.22f+.78f*k)+SZ*(.97f*(1-k))).Normalized();}
        Vector3 Tip(float t){float r=-.5f+3.55f*Ease(t,.28f,.64f)-1.2f*Ease(t,.72f,1.02f);float u=Math.Clamp((t-1.06f)/(hit-1.06f),0,1);r=Mathf.Lerp(r,len-.3f,u*u);if(t>snap)r-=1.4f*Ease(t,snap+.06f,2.0f);return pool+Dir(t)*r;}
        float Shake(float t)=>t is >hit and <snap?.05f*MathF.Sin((t-hit)*90):.02f*MathF.Sin(t*17)*Ease(t,.4f,.7f)*(1-Ease(t,1.02f,1.1f));
        Basis Way(float t){var w=(Dir(t)+side*Shake(t)).Normalized();return Stand(w,(SZ-w*w.Z).Normalized());}
        Flesh(f,null,"Pike shaft",()=>Of("drowned pike",PikeShaft,new(-.12f,-.28f,-.28f),new(3.42f,.28f,.28f),.0275f,p=>{float r=new Vector2(p.Y,p.Z).Length();return new(r>.17f?.8f:0,r>.115f?0:.45f+.4f*MathF.Sin(p.X*9),0);}),iron with{Base=RustDeep.Lerp(WatchRust,.5f),Second=new Color("9aa08c"),Vein=wet,Heart=wet.Darkened(.45f)},.28f,2.02f,t=>Put(Tip(t)-Way(t).X*(reach+.56f),Way(t),1.1f),.1f,.4f);
        Flesh(f,null,"Pike head",()=>Of("drowned head",PikeHead,new(-.5f,-.14f,-.46f),new(1.2f,.14f,.46f),.0215f,p=>new(MathF.Abs(p.Z)>.12f||p.X>.85f?.7f:MathF.Abs(p.Z)<.02f?.5f:0,MathF.Abs(p.Z)<.05f?.8f:0,0)),iron,.28f,2.3f,t=>{if(t<snap)return Put(Tip(t)-Way(t).X*.5f,Way(t),.92f);float l=t-snap;return Put(Tip(snap)+Body()-aim*.5f,new Basis(side,-.5f*Ease(l,0,.4f)*(side.Dot(SZ.Cross(d))>0?1:-1))*Way(snap),.92f);},.1f,.36f,(q,t)=>q.SetShaderParameter("ember",.35f+.9f*Near(MathF.Abs(t-hit),.18f)));
        // Weed hangs off it and swings with the thrust.
        for(int j=0;j<6;j++){int jj=j;float r=.55f+.42f*j;var weed=f.Hub("Weed",default);HcSpan(weed,.36f+.03f*j,1.9f,.02f);weed.Animate=(p,l)=>{float t=l+weed.StartAt;p.Node.Position=Tip(t)-Way(t).X*(r+.6f);p.Node.Basis=Turned(p,new Basis(side,.25f*MathF.Sin(t*6+jj)-(t is >1.06f and <1.3f?.7f:0)));};HcGrow(On(Forged(f,weed,"Pike weed",[default,-SZ*.25f+side*.05f,-SZ*.5f-side*.06f,-SZ*(.65f+.12f*(j%3))],side,'F',.06f,j%2==0?WeedDark:WeedDark.Lightened(.18f),Surface.Bark),weed),.36f+.03f*j,.2f,1.86f,.3f);}
        for(int j=0;j<16;j++){float at=.4f+.045f*j;var q=Tip(at)-Dir(at)*(.3f+.35f*(j%6));if(q.Z<.2f)continue;var drip=Lit(f.Ovoid("Pike water",q,SZ,.07f,.18f,j%3==0?pale:wet,Surface.Plain),.6f);drip.Path.AddRange([q,q-SZ*(q.Z*.3f),q with{Z=.06f}]);Brief(drip,at,.3f);drip.FadeOut=.03f;}
        InkStroke(f,"Pike water",t=>Tip(t)-aim*.2f,t=>(Math.Clamp(t-.12f,1.06f,hit-.004f),Math.Clamp(t,1.064f,hit)),face,SZ,.2f,.2f,1.06f,hit+.24f,(pale,wet,PoolDark));
        HcBurst(c,HcWorld(m),hit,4f,9);Pop(f.Light("Pike lands",chest+face*.8f,4f,pale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.3f,aim,1.5f,10,wet,hit,.12f);Stagger(c,m,hit,(aim with{Z=0}).Normalized(),.2f,-.16f,.8f);HcLamp(f.Hub("Pike lamp",chest),c,wet,6,2.4f,hit-.02f,1.8f);
        for(int j=0;j<12;j++){var o=SX.Rotated(SZ,j*.524f);var gout=Lit(f.Ovoid("Pike splash",chest,o,.08f,.22f,j%3==0?pale:wet,Surface.Plain),.6f);Arc(gout,chest+o*.2f,(foot+o*(1.1f+.15f*(j%3)))with{Z=.05f},.5f+.12f*(j%4),9);Brief(gout,hit+.004f*j,.44f);gout.FadeOut=.04f;}
        // The shaft goes. The rust it brought does not: it takes hold on the armour and spreads.
        Pop(f.Light("Pike snaps",Tip(snap)-aim*.8f+face*.4f,2f,RustPale,Surface.Spark,.95f),snap-.01f,.16f);Spatter(f,Tip(snap)-aim*.8f,SZ*.2f,8,snap,.7f,RustPale,wet);
        for(int j=0;j<11;j++){
            int jj=j;float a=j*2.4f,z=-.5f+.1f*j,go=hit+.05f+.045f*j,last=s.Resisted?hit+.42f+.02f*j:2.36f;var o=SX.Rotated(SZ,a);var set=Stand(SZ,o);
            Flesh(f,null,"Rust bloom",()=>Scab(jj%3),iron with{Ember=.5f},go,last,t=>{float l=t-go,off=s.Resisted?Ease(t,last-.26f,last):0;return Put(chest+Body()+o*(.3f+.5f*off)+SZ*(z-1.3f*off*off),set*new Basis(SZ,jj*1.1f),(.34f+.13f*(jj%3))*Ease(l,0,.22f));},.05f,.24f);
        }
        return 0;
    }

    // ── Sweep Aside · the turnpike ───────────────────────────────────────────
    static float PikeBoom(Vector3 p)
    {
        float d=Slab(p,new(1.25f,0,0),new(1.75f,.095f-.012f*Math.Clamp(p.X,0,3),.13f-.018f*Math.Clamp(p.X,0,3)),.03f)+.006f*MathF.Sin(p.X*7+p.Z*40);foreach(float x in new[]{.0f,.95f,1.9f,2.85f})d=Join(d,Slab(p,new(x,0,0),new(.05f,.125f,.155f),.015f),.012f);
        d=Join(d,Slab(p,new(-.72f,0,-.06f),new(.3f,.25f,.3f),.07f)+.012f*MathF.Sin(p.X*18)*MathF.Sin(p.Z*16+p.Y*9),.03f);d=Join(d,Hoop(p,new(-.72f,0,-.06f),SX,.33f,.035f),.02f);d=Join(d,Rod(p,new(.0f,0,.1f),new(.0f,0,.36f),.05f,.05f),.02f);foreach(int s in new[]{-1,1})d=Join(d,Rod(p,new(0,s*.05f,.34f),new(1.9f,s*.03f,.14f),.02f,.02f),.015f);return d;
    }
    static float PikePost(Vector3 p){float d=Slab(p,new(0,0,.5f),new(.17f,.17f,.62f),.03f)+.008f*MathF.Sin(p.Z*22+p.X*9);foreach(float z in new[]{.12f,.92f})d=Join(d,Slab(p,new(0,0,z),new(.2f,.2f,.05f),.015f),.012f);d=Join(d,Egg(p,new(0,0,1.14f),new(.16f,.16f,.08f)),.02f);foreach(int s in new[]{-1,1}){d=Join(d,Rod(p,new(s*.1f,0,.6f),new(s*.55f,0,-.05f),.05f,.055f),.03f);d=Join(d,Rod(p,new(0,s*.1f,.6f),new(0,s*.55f,-.05f),.05f,.055f),.03f);}return d;}
    float TurnpikeArm(Casting c)
    {
        c.Beats(.56f,.98f,1.46f,2.3f);
        const float hit=1.2f;
        var f=WakeRoom(c,2.48f);var s=WatchStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);if(side.Dot(x)>0)side=-side;var wood=new RotSkin(new("c2b48c"),new("2f6b34"),c.Main,c.Main.Darkened(.2f),.35f,5f,.3f,0,.3f,.03f);
        // The post comes up behind the foe. The arm starts beside them and goes past the front of them, all the way round.
        var post=foot+d*1.25f;float sg=MathF.Sign(SZ.Cross(-d).Dot(-side));
        float Turn(float t){float back=.28f*Ease(t,.66f,.98f);float u=Math.Clamp((t-1.0f)/(hit-1.0f),0,1);float a=-1.5f-back+(1.5f+back)*u*u;if(t>hit)a=1.75f*(1-MathF.Exp(-4.2f*(t-hit)));return a;}
        Vector3 Arm(float t)=>(-d).Rotated(SZ,sg*Turn(t));
        Transform3D Boom(float t){var w=Arm(t);float drop=Ease(t,.34f,.6f);var way=(w+SZ*(1.6f*(1-drop))).Normalized();return Put(post+SZ*(1.18f-.9f*(1-Ease(t,.1f,.4f))),(Stand(way,(SZ-way*way.Z).Normalized())*Basis.FromScale(new Vector3(1,1.45f,1.45f))),.76f*Ease(t,.12f,.36f));}
        Flesh(f,null,"Turnpike post",()=>Of("turnpike post",PikePost,new(-.66f,-.66f,-.16f),new(.66f,.66f,1.26f),.031f,p=>new(MathF.Abs(p.Z-.92f)<.07f?.5f:0,MathF.Abs(p.Z-.12f)<.06f||MathF.Abs(p.Z-.92f)<.06f?.9f:0,.25f)),wood with{Base=WatchWood},.06f,2.34f,t=>Put(post-SZ*(1.3f*(1-Ease(t,.06f,.36f))),Stand(d,SZ),1),.08f,.34f);
        Flesh(f,null,"Turnpike arm",()=>Of("turnpike arm",PikeBoom,new(-1.12f,-.4f,-.46f),new(3.1f,.4f,.46f),.0325f,p=>{bool block=p.X<-.4f;bool band=MathF.Abs(MathF.IEEERemainder(p.X+.0f,.95f))<.06f;float slant=MathF.Sin((p.X+p.Z*1.2f)*6.6f);return new(!block&&p.X>2.7f?.7f:!block&&band?.45f:0,block?.0f:slant>0?1f:0,block?.62f:0);}),wood,.12f,2.3f,Boom,.2f,.34f,(q,t)=>q.SetShaderParameter("ember",.5f+1.4f*Near(MathF.Abs(t-hit),.22f)));
        HcGrow(f.Floor("Post earth",post with{Z=.05f},1.9f,SodDark,Surface.Fracture,1),.04f,.2f,2.4f,.35f);
        // Air and road dust go ahead of the arm like a bow wave.
        for(int j=0;j<7;j++){float r=.8f+.22f*j,h=.55f+.24f*(j%4);int jj=j;InkStroke(f,"Arm wind",t=>post+Arm(t)*r+SZ*(h+.15f*MathF.Sin(t*20+jj)),t=>(Math.Clamp(t-.2f,1.0f,1.62f),Math.Clamp(t,1.004f,1.66f)),SZ,face,.05f+.02f*(j%3),.35f,1.0f,1.86f,(c.Light,c.Main.Lerp(c.Light,.4f),c.Main.Darkened(.3f)));}
        for(int j=0;j<8;j++){float at=1.04f+.055f*j;var way=Arm(at);var p=post+way*(1.2f+.18f*(j%3));var push=SZ.Cross(way)*sg;Fume(f,null,"Ploughed dust",LowBank,(DustDark,DustPale,c.Light),.7f,at,at+.6f,t=>Put(p with{Z=.05f}+push*(1.5f*(1-MathF.Exp(-4*(t-at))))+SZ*(.25f*(t-at)),new Basis(SZ,t*3+at*9),.4f+.65f*Ease(t,at,at+.5f)),null,new Vector2(6,2.2f));}
        var shove=SZ.Cross(-d)*sg;HcBurst(c,HcWorld(m),hit,4f,11);Pop(f.Light("Arm lands",chest-d*.3f+face*.6f,4.2f,c.Light,Surface.Starburst,1),hit-.01f,.21f);Slivers(f,chest+face*.3f,shove,1.7f,11,c.Light,hit,.12f);Stagger(c,m,hit,shove,.55f,-.3f,.85f);HcLamp(f.Hub("Arm lamp",chest),c,c.Light,6,2.2f,hit-.02f,1.7f);
        float held=s.Clean?.0f:.7f,left=Math.Max(0,held-.2f);
        int home=c.Who.Id;
        for(int j=0;j<4;j++){int jj=j;float at=1.3f+.04f*j;var from=chest+face*.3f+x*(.2f-.13f*j);var to=HcChest(c,home)+face*.3f+x*(-.2f+.13f*j);var hub=f.Hub("Taken ground",default);HcSpan(hub,at,at+.42f,.02f);hub.Animate=(p,l)=>{float u=Math.Clamp(l/.4f,0,1);p.Node.Position=from.Lerp(to,u)+SZ*(.8f*Crest(u))+shove*(.7f*Crest(u));};HcSpan(On(Lit(f.Ovoid("Taken step",default,SZ,.14f,.2f,s.Clean?c.Light:AquaEdge,Surface.Plain),.9f),hub),at,at+.42f,.05f);}

        return 0;
    }

    // ── Halt · the gate of light ─────────────────────────────────────────────
    static float LightGate(Vector3 p)
    {
        float d=1e6f;for(int j=0;j<5;j++){float x=.36f*(j-2);d=Math.Min(d,Slab(p,new(x,0,1.35f),new(.06f,.06f,1.15f),.02f));d=Join(d,Chain(p,.02f,(new(x,0,.24f),.1f),(new(x,0,-.06f),.004f)),.03f);}
        for(int j=0;j<4;j++)d=Join(d,Slab(p,new(0,0,.55f+.52f*j),new(.86f,.045f,.055f),.02f),.015f);for(int j=0;j<5;j++)for(int k=0;k<4;k++)d=Join(d,Egg(p,new(.36f*(j-2),0,.55f+.52f*k),new(.085f,.095f,.085f)),.015f);
        return Join(d,Slab(p,new(0,0,2.52f),new(.95f,.11f,.13f),.04f),.02f);
    }
    static float KerbStone(Vector3 p){float d=Slab(p,new(0,0,.02f),new(.29f,.17f,.17f),.05f)+.012f*MathF.Sin(p.X*13)*MathF.Sin(p.Z*15+p.Y*8);d=Bite(d,Slab(p,new(0,0,.2f),new(.21f,.04f,.05f),.015f),.012f);foreach(int s in new[]{-1,1})d=Bite(d,Slab(p,new(s*.15f,0,.2f),new(.03f,.11f,.05f),.015f),.012f);return d;}
    static float LightSpur(Vector3 p){float d=1e6f;foreach(var (x,y,h,r) in new[]{(0f,0f,.75f,.12f),(.15f,.06f,.5f,.09f),(-.13f,.08f,.56f,.09f),(.04f,-.14f,.42f,.08f),(-.1f,-.1f,.34f,.07f)}){var a=new Vector3(x*.6f,y*.6f,0);var b=new Vector3(x*1.7f,y*1.7f,h);var w=(b-a).Normalized();var q=p-a;float t=q.Dot(w)/(b-a).Length();var o=q-w*q.Dot(w);var u=w.Cross(SY).Normalized();var v=w.Cross(u);float hex=MathF.Max(MathF.Abs(o.Dot(u)),MathF.Max(MathF.Abs(o.Dot(u)*.5f+o.Dot(v)*.866f),MathF.Abs(o.Dot(u)*.5f-o.Dot(v)*.866f)));d=Math.Min(d,MathF.Max(hex-r*Math.Min(1,(1.02f-t)*3.2f),MathF.Max(-t-.1f,t-1)*.4f)*.85f);}return d;}
    float SentryLine(Casting c)
    {
        c.Beats(.62f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=WatchStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);if(side.Dot(x)<0)side=-side;Color gold=new("ffcf5a"),white=new("fff6d6");
        var kerb=new RotSkin(new("7d7566"),new("4a443c"),gold,new("c98a24"),.35f,4f,.2f,0,.2f,.03f);var beam=new RotSkin(new("d08c20"),new("8a5a1c"),gold,new("e0962a"),.7f,4f,.4f,.35f,.5f,.05f);var glass=new RotSkin(new("c98a2c"),new("e6b95c"),gold,new("d08c28"),.55f,3f,.25f,0,.3f,.03f);
        // Stone by stone the line is laid across the road, under the feet of the one who is walking.
        const int n=9;var line=foot-d*.42f;float Lay(int j)=>.26f+.085f*j;
        for(int j=0;j<n;j++){
            int jj=j;var at=line+side*(.62f*(j-4))+d*(.03f*((j*7%3)-1));float go=Lay(j);
            Flesh(f,null,"Kerb stone",()=>Of("watch kerb",KerbStone,new(-.36f,-.24f,-.22f),new(.36f,.24f,.26f),.0245f,p=>new(p.Z>.1f&&(MathF.Abs(p.Y)<.05f&&MathF.Abs(p.X)<.22f||MathF.Abs(MathF.Abs(p.X)-.15f)<.035f&&MathF.Abs(p.Y)<.12f)?1:0,p.Z<-.02f?.8f:0,0)),kerb,go,2.52f-.02f*Math.Abs(j-4),t=>{float u=Ease(t,go,go+.14f);float bump=t>hit?.07f*MathF.Exp(-8*(t-hit))*MathF.Sin((t-hit)*40):0;return Put(at+SZ*(.12f-.42f*(1-u)+.16f*Crest(u)+bump),Stand(side,SZ)*new Basis(SZ,.07f*((jj*5%3)-1)),1);},.04f,.3f,(q,t)=>q.SetShaderParameter("ember",.3f+1.1f*Near(MathF.Abs(t-go-.14f),.16f)+.8f*(t>hit?MathF.Exp(-3*(t-hit)):0)));
            Pop(f.Light("Stone lit",at+SZ*.3f+face*.2f,1.1f,white,Surface.Starburst,.8f),go+.11f,.14f);
        }
        InkStroke(f,"Sentry line",t=>line+side*(.62f*(Math.Clamp((t-Lay(0))/.085f,0,8)-4))+SZ*.36f,t=>(Lay(0),Math.Clamp(t,Lay(0)+.004f,Lay(8))),face,SZ,.06f,1.2f,Lay(0),2.42f,(white,gold,new Color("a0601c")));
        // It freezes. Bright glass shuts round both feet and climbs.
        for(int j=0;j<7;j++){int jj=j;float a=j*.898f,go=1.02f+.035f*j;var o=SX.Rotated(SZ,a);Flesh(f,null,"Held light",()=>Of("light spur",LightSpur,new(-.34f,-.34f,-.12f),new(.36f,.32f,.8f),.0265f,p=>new(.5f*Near(new Vector2(p.X,p.Y).Length(),.07f)+(p.Z>.55f?.5f:0),p.Z>.4f?.7f:0,0)),glass,go,s.Resisted?1.98f:2.46f,t=>Put(foot+o*(.44f+.06f*(jj%2))+SZ*.02f,Stand((SZ.Cross(o)).Normalized(),(SZ+o*.22f).Normalized()),(.62f+.2f*(jj%3))*Ease(t,go,go+.16f)),.04f,.32f,(q,t)=>q.SetShaderParameter("ember",.45f+.6f*Near(MathF.Abs(t-hit),.25f)));}
        HcGrow(f.Floor("Frozen road",foot+SZ*.05f,2.7f,gold,Surface.Corona,.8f),1.0f,.25f,2.6f,.4f);
        // And the gate comes down on the line in front of him.
        var gate=line+d*.02f;Transform3D Gate(float t){float wait=Ease(t,.96f,1.3f);float u=Math.Clamp((t-1.42f)/(hit-1.42f),0,1);float z=Mathf.Lerp(3.3f+.12f*MathF.Sin(t*20)*Ease(t,1.3f,1.42f),0,u*u);if(t>hit)z=.1f*MathF.Exp(-9*(t-hit))*MathF.Abs(MathF.Sin((t-hit)*28));return Put(gate+SZ*(z+.05f),Stand(side,SZ),1.0f*(.9f+.1f*wait));}
        Flesh(f,null,"Gate of light",()=>Of("light gate",LightGate,new(-1.02f,-.18f,-.1f),new(1.02f,.18f,2.7f),.0325f,p=>new(p.Z<.25f?.9f:MathF.Abs(MathF.IEEERemainder(p.X,.36f))<.02f?.55f:0,p.Z>2.36f?.9f:0,0)),beam,.96f,2.2f,Gate,.3f,.4f,(q,t)=>q.SetShaderParameter("ember",.7f+1.4f*Near(MathF.Abs(t-hit-.02f),.18f)));
        foreach(int k in new[]{-1,1})InkStroke(f,"Gate groove",t=>gate+side*(k*.98f)+SZ*(3.0f-3.0f*Math.Clamp((t-1.42f)/(hit-1.42f),0,1)),t=>(Math.Clamp(t-.14f,1.42f,hit-.004f),Math.Clamp(t,1.424f,hit)),face,x,.09f,.3f,1.42f,hit+.3f,(white,gold,new Color("a0601c")));
        HcBurst(c,HcWorld(m),hit,4.4f,11);Pop(f.Light("Gate falls",chest-d*.4f+face*.7f,4.8f,white,Surface.Starburst,1),hit-.01f,.22f);Pop(f.Light("Gate glow",chest+face*.4f,3.4f,gold,Surface.Corona,.85f),hit+.03f,.6f);Slivers(f,chest-d*.3f+face*.3f,d,1.7f,12,gold,hit,.12f);Stagger(c,m,hit,d,.12f,-.2f,.85f);HcLamp(f.Hub("Gate lamp",chest),c,gold,7,3f,hit-.02f,2.2f);Brief(f.Floor("Gate ring",line+SZ*.06f,4.2f,gold,Surface.Wave,.9f),hit,.45f,.25f);
        for(int j=0;j<10;j++){var o=side*(.36f*((j%5)-2));var spark=Lit(f.Ovoid("Gate spark",line,SZ,.06f,.16f,j%2==0?white:gold,Surface.Plain),1f);Arc(spark,line+o+SZ*.1f,line+o*1.5f+(j<5?d:-d)*(.6f+.1f*(j%3))+SZ*.05f,.5f+.1f*(j%3),7);Brief(spark,hit+.004f*j,.38f);}
        if(!s.Resisted){Challenge(c,f,m,1.72f,gold);}
        return 0;
    }

    // ── Defiant Remains · the spine ──────────────────────────────────────────
    static float HexOut(Vector3 p)=>MathF.Max(MathF.Abs(p.Y),MathF.Abs(p.X)*.866f+MathF.Abs(p.Y)*.5f);
    static float WardHex(Vector3 p){float h=HexOut(p),d=MathF.Max(h-.2f,MathF.Abs(p.Z)-.03f)*.85f;d=Join(d,MathF.Max(MathF.Abs(h-.185f)-.022f,MathF.Abs(p.Z)-.055f)*.85f,.012f);return Join(d,Egg(p,new(0,0,.03f),new(.07f,.07f,.045f)),.02f);}
    static float BackBone(Vector3 p)
    {
        float d=Rod(p,new(-.11f,0,0),new(.11f,0,0),.15f,.15f)+.03f*Near(MathF.Abs(p.X),.07f);d=Join(d,Hoop(p,new(0,0,.2f),SX,.1f,.045f),.03f);d=Join(d,Chain(p,.03f,(new(0,0,.27f),.06f),(new(-.08f,0,.46f),.045f),(new(-.16f,0,.6f),.018f)),.03f);foreach(int s in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(0,s*.1f,.14f),.055f),(new(-.02f,s*.3f,.17f),.04f),(new(-.07f,s*.42f,.13f),.02f)),.03f);d=Join(d,Egg(p,new(.08f,s*.11f,.2f),new(.07f,.045f,.05f)),.02f);}return d;
    }
    float SpineLash(Casting c)
    {
        c.Beats(.66f,1.34f,1.86f,2.62f);
        const float broke=.62f,hit=1.6f;const int n=13;
        var f=WakeRoom(c,2.8f);var s=WatchStudy!;int me=c.Who.Id,m=s.Foe;var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,me);var guard=HcChest(c,me);var chest=HcChest(c,m);var d=WatchWay(c,m);var side=SZ.Cross(d);if(side.Dot(x)<0)side=-side;
        Color violet=new("a24dff"),pale=new("ecd2ff"),night=new("241733");var bone=new RotSkin(WatchBone,WatchBoneDark,violet,violet.Darkened(.45f),.45f,5f,.4f,0,.3f,.04f);var ward=guard+d*.85f;
        // The shield he was under, and the blow that breaks it.
        var plateN=(d*.35f+face*.9f).Normalized();var px=SZ.Cross(plateN).Normalized();
        for(int j=0;j<14;j++){
            int jj=j;int col=j<5?j-2:j<9?j-7:j<12?j-10:j-12;float z=j<5?.52f:j<9?.17f:j<12?-.18f:-.5f;float off=(j is >=5 and <9)||j>=12?.5f:0;var at=ward+px*((col+off)*.36f)+SZ*z-plateN*(.07f*(col+off)*(col+off));
            float go=.06f+.012f*j,last=s.Clean?1.72f:broke+.05f+.004f*j;Flesh(f,null,"Ward plate",()=>Of("ward hex",WardHex,new(-.24f,-.24f,-.09f),new(.24f,.24f,.11f),.0175f,p=>{float h=HexOut(p);return new(Near(h-.185f,.03f)+.8f*Near(new Vector2(p.X,p.Y).Length(),.05f),h>.15f?.9f:0,0);}),new RotSkin(GorgetBlue.Darkened(.35f),GorgetBlue,AquaEdge.Darkened(.4f),AquaEdge.Darkened(.62f),.2f,3f,.35f,.2f,.2f,.03f),go,last,t=>Put(at,Stand(px,plateN),Ease(t,go,go+.12f)),.06f,.05f,(q,t)=>q.SetShaderParameter("ember",.2f+1.2f*Near(MathF.Abs(t-broke),.12f)));
        }
        (float X,float Z)[] rim=[(-1.02f,.76f),(0,.86f),(1.02f,.76f),(.94f,.12f),(.6f,-.52f),(0,-1f),(-.6f,-.52f),(-.94f,.12f)];Vector3 R(int q){var (u,z)=rim[q%8];return ward+px*u+SZ*z-plateN*(.1f*u*u);}for(int j=0;j<8;j++){HcGrow(Lit(f.Limb("Ward rim",R(j),R(j+1),.1f,GorgetBlue.Lerp(AquaEdge,.5f),Surface.Bronze),.25f),.06f+.02f*j,.1f,s.Clean?1.72f:broke+.02f,.04f);HcGrow(f.Ovoid("Ward stud",R(j)+plateN*.04f,plateN,.17f,.12f,AquaEdge,Surface.Mint),.09f+.02f*j,.1f,s.Clean?1.72f:broke+.02f,.04f);}
        var shot=f.Hub("Foe's blow",default);HcSpan(shot,.3f,broke,.02f);shot.Animate=(p,l)=>{float u=Math.Clamp(l/(broke-.3f),0,1);p.Node.Position=chest.Lerp(ward+plateN*.1f,u*u)+SZ*(.5f*Crest(u));};HcSpan(On(Lit(f.Ovoid("Blow",default,d,.3f,.56f,LavaVein,Surface.Plain),1f),shot),.3f,broke,.04f);HcSpan(On(f.Light("Blow glow",face*.2f,1.3f,LavaVein,Surface.Corona,.8f),shot),.3f,broke,.04f);
        Pop(f.Light("Blow lands",ward+face*.5f,s.Clean?2.2f:3.4f,s.Clean?AquaEdge:pale,Surface.Starburst,1),broke-.01f,.2f);
        if(s.Clean){for(int j=0;j<6;j++){var o=px.Rotated(plateN,j*1.047f);var chip=Lit(f.Ovoid("Turned blow",ward,o,.07f,.16f,LavaVein,Surface.Plain),.9f);Arc(chip,ward+plateN*.1f,ward+o*.9f+plateN*.5f,.2f,7);Brief(chip,broke+.005f*j,.3f);}Brief(f.Add("Ward holds",Shape.Torus,ward,2.1f,2.1f,AquaEdge,Surface.Plain,Aim(plateN)),broke,.36f,.3f).Thickness=.05f;return 0;}
        for(int j=0;j<12;j++){var o=px.Rotated(plateN,j*.524f);var shard=f.Limb("Ward shard",ward+o*.3f,ward+o*.62f,.18f,j%2==0?AquaEdge:GorgetBlue,Surface.Mint,kind:Shape.FacetedBlade);Brief(shard,broke,.42f);shard.Travel=o*.8f-d*.5f-SZ*.5f;shard.SwingDegrees=170;}
        Stagger(c,me,broke,-d,.16f,.12f,.45f);
        // The bones that were lying loose click home, one on another, until he has a back again. Then he uses it.
        var root=home-d*.5f+side*.55f;float Snap(int j)=>.76f+.045f*j;
        Vector3 Along(float t,float u){
            var tall=root+SZ*(.35f+2.75f*u)-d*(.55f*u*u);float w=Ease(t,1.36f,1.5f);var cocked=root+SZ*(.5f+2.7f*u*(1-.25f*u))-d*(2.0f*u*u);var a=tall.Lerp(cocked,w);
            float k=Math.Clamp((t-1.47f)/(hit-1.47f),0,1);k*=k;var end=chest;var bend=root.Lerp(end,.45f)+SZ*2.3f;var struck=root*((1-u)*(1-u))+SZ*(.5f*(1-u))+bend*(2*u*(1-u))+end*(u*u);float curl=k*k;a=a.Lerp(struck,Math.Clamp(k*1.25f-.25f*(u*(1-k)),0,1));
            if(t>hit)a=struck+SZ*(.16f*MathF.Sin(u*9-(t-hit)*26)*MathF.Exp(-4*(t-hit))*u*(1-u)*4)-SZ*(1.5f*Ease(t,1.9f,2.5f)*u*(1-u));return a;
        }
        for(int j=0;j<n;j++){
            int jj=j;float u=(j+.5f)/n,at=Snap(j);var lay=root+SX.Rotated(SZ,j*2.4f)*(.35f+.06f*j)+SZ*.16f;
            Flesh(f,null,"Backbone",()=>Of("watch vertebra",BackBone,new(-.24f,-.48f,-.2f),new(.2f,.48f,.66f),.0225f,p=>new(MathF.Abs(p.X)>.1f&&p.Z<.12f?.7f:p.Z>.52f?.5f:0,0,MathF.Abs(p.Y)<.1f&&p.Z<.12f?.0f:.25f)),bone,.14f+.02f*j,2.24f+.024f*j,t=>{
                float k=Math.Clamp((t-at+.12f)/.12f,0,1);k*=k;var a=Along(t,u);var way=(Along(t,Math.Min(1,u+.03f))-Along(t,Math.Max(0,u-.03f))).Normalized();var backward=-d;var top=backward-way*backward.Dot(way);if(top.LengthSquared()<.02f)top=SZ-way*way.Z;float gap=(Along(t,Math.Min(1,u+.5f/n))-Along(t,Math.Max(0,u-.5f/n))).Length();
                var set=Stand(way,top.Normalized());var loose=new Basis(SX.Rotated(SZ,jj),1.2f+jj)*Basis.Identity;var q=lay.Lerp(a,k)+SZ*(.25f*Crest(k));float size=(1.15f-.4f*u)*(1+.1f*Near(MathF.Abs(t-at),.05f));var basis=k<1?new Basis(loose.GetRotationQuaternion().Slerp(set.Orthonormalized().GetRotationQuaternion(),k)):set;float stretch=Math.Clamp(gap/.26f,.9f,2.4f);return new(basis*Basis.FromScale(new Vector3(size*(k<1?1:Mathf.Lerp(1,stretch,.75f)),size,size)),q);
            },.16f,.24f,(q,t)=>q.SetShaderParameter("ember",.35f+1.1f*Near(MathF.Abs(t-at),.09f)+.8f*Near(MathF.Abs(t-hit),.2f)));
            Pop(f.Light("Bone clicks",Along(at,u)+face*.3f,.95f,pale,Surface.Starburst,.9f),at-.01f,.1f);
        }
        InkStroke(f,"Marrow",t=>Along(Math.Max(t,.8f),Math.Clamp((t-Snap(0))/(Snap(n-1)-Snap(0)),0,1)),t=>(Snap(0),Math.Clamp(t,Snap(0)+.004f,Snap(n-1))),face,SZ,.05f,.3f,Snap(0),1.42f,(pale,violet,night));
        InkStroke(f,"Lash road",t=>Along(t,1),t=>(Math.Clamp(t-.06f,1.47f,hit-.004f),Math.Clamp(t,1.474f,hit)),face,SZ,.085f,.16f,1.47f,hit+.3f,(pale,violet,night));
        HcBurst(c,HcWorld(m),hit,4.2f,10);Pop(f.Light("Spine lands",chest+face*.8f,4.2f,pale,Surface.Starburst,1),hit-.01f,.22f);Pop(f.Light("Spine glow",chest+face*.6f,3f,violet,Surface.Corona,.85f),hit+.03f,.55f);Slivers(f,chest+face*.3f,d,1.7f,11,violet,hit,.12f);Stagger(c,m,hit,d,.28f,-.18f,.8f);HcLamp(f.Hub("Spine lamp",chest),c,violet,6,2.6f,hit-.02f,2.1f);
        for(int j=0;j<9;j++){var o=x.Rotated(face,j*.698f);var chip=f.Ovoid("Bone chip",chest,o,.06f,.15f,j%2==0?WatchBone:pale,Surface.Ivory);Arc(chip,chest+o*.2f,(HcFoot(c,m)+o*(.9f+.1f*(j%3)))with{Z=.05f},.5f+.1f*(j%3),8);Brief(chip,hit+.005f*j,.45f);}
        return 0;
    }
}
