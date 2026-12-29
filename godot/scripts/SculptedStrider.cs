using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Plainstrider's casts. Barred plumes, a two-toed foot, torn turf, a bird of dust and a neck that keeps going.
public partial class Valley
{
    public MarshalCase? StriderStudy;
    static readonly Color PlumePink=new("d9708c"),PlumeDark=new("4a2238"),PlumeQuill=new("fff0d6"),ScaleHide=new("b98a55"),ScaleDark=new("5b3d2c"),NailBlack=new("2a2026"),SodGreen=new("5f8f32"),SodEarth=new("5a3b26"),SodDark=new("2f1f18"),
        DustPale=new("e6d3a4"),DustDark=new("8d7446");

    // ── Shared forms ─────────────────────────────────────────────────────────
    // One plume lies along X, broad across Y. Its barbs are split and it curves away at the tip.
    static float Plume(Vector3 p)
    {
        float u=p.X/1.5f,bend=-.2f*u*u+.03f;float shaft=Rod(new(p.X,p.Y,p.Z-bend),new(-.12f,0,0),new(1.42f,0,0),.036f,.008f);
        float wide=u<=.1f?0:.27f*MathF.Pow(Math.Clamp((u-.1f)/.32f,0,1),.6f)*MathF.Pow(Math.Clamp((1.02f-u)/.42f,0,1),.55f);float y=MathF.Abs(p.Y),along=p.X-y*.75f;
        wide*=1+.05f*MathF.Sin(along*46);foreach(float cut in new[]{.42f,.71f,.98f})if(MathF.Abs(along-cut-(p.Y>0?.09f:0))<.022f*y/.2f)wide*=.45f;
        float vane=MathF.Max(MathF.Abs(p.Z-bend+.35f*y*y)-(.03f-.05f*y),y-wide)*.62f;return Join(shaft,vane,.02f);
    }
    static ArrayMesh PlumeMesh()=>Of("strider plume",Plume,new(-.18f,-.34f,-.3f),new(1.6f,.34f,.12f),.0225f,p=>{float along=p.X-MathF.Abs(p.Y)*.75f;return new(.9f*Near(MathF.Abs(p.Y),.035f)+.55f*Math.Clamp((p.X-1.15f)*3,0,1),MathF.Sin(along*13)>.35f?.95f:0,p.X<.3f?.3f:0);});
    static RotSkin PlumeSkin(Casting c,float ember=.8f)=>new(PlumePink.Lerp(c.Main,.35f),PlumeDark.Lerp(c.Main.Darkened(.6f),.3f),c.Light,c.Light,ember,7f,.3f,0,.25f,.03f);
    static float StriderFoot(Vector3 p)
    {
        float d=Chain(p,.06f,(new(-.05f,0,.42f),.15f),(new(.25f,0,.25f),.145f),(new(.6f,0,.15f),.125f),(new(.9f,0,.12f),.1f));
        d=Join(d,Chain(p,.05f,(new(0,-.05f,.36f),.12f),(new(.2f,-.26f,.18f),.095f),(new(.46f,-.4f,.1f),.075f)),.08f);
        d=Join(d,Chain(p,.05f,(new(-.05f,0,.42f),.15f),(new(-.12f,0,.8f),.095f),(new(-.2f,0,1.35f),.11f),(new(-.24f,0,1.65f),.17f)),.08f);
        foreach(var (x,r) in new[]{(.2f,.1f),(.5f,.1f),(.82f,.08f)})d=Join(d,Egg(p,new(x,0,.1f),new(r*1.2f,r*1.15f,r)),.05f);
        for(int j=0;j<7;j++){float u=j/6f;d=Join(d,Egg(p,new(.18f+.72f*u,0,.4f-.21f*u-.02f*MathF.Sin(u*3)),new(.075f,.13f-.04f*u,.05f)),.018f);}
        for(int j=0;j<8;j++){float z=.62f+.13f*j;d=Join(d,Egg(p,new(.0f-.115f*(z-.4f)-.02f*j*.2f+.065f,0,z),new(.06f,.1f+.004f*j,.075f)),.016f);}
        d=Join(d,StriderNails(p),.02f);return d;
    }
    static float StriderNails(Vector3 p)=>Math.Min(Math.Min(Chain(p,.04f,(new(.92f,0,.14f),.095f),(new(1.12f,0,.12f),.066f),(new(1.32f,0,.0f),.012f)),Chain(p,.03f,(new(.48f,-.41f,.11f),.066f),(new(.6f,-.47f,.09f),.045f),(new(.72f,-.52f,.0f),.01f))),
        Chain(p,.03f,(new(-.14f,0,.58f),.07f),(new(-.38f,0,.54f),.045f),(new(-.6f,0,.38f),.01f)));
    Vector3 Runner(Casting c)=>W(Figures[c.Who.Id].GlobalPosition-c.Centre);
    // Bodies are moved by tweens, after the casts have been posed. What a running bird wears is posed by a later tween,
    // so it sits on the bird at every speed and frame rate.
    static void AfterBodies(Sculpt f)
    {
        void Begin(){
            f.SetProcess(false);float last=0;const float room=60;
            f.CreateTween().TweenMethod(Callable.From<float>(now=>{float step=now-last;last=now;f._Process(step);}),0f,room,room);
        }
        Callable.From(()=>{if(IsInstanceValid(f)&&f.IsInsideTree())Begin();}).CallDeferred();
    }

    // ── Fang · the ruff ──────────────────────────────────────────────────────
    float QuillRuff(Casting c)
    {
        c.Beats(.36f,.6f,1.02f,1.62f);
        const float hit=.78f;const int n=15;
        var f=WakeRoom(c,1.72f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);var skin=PlumeSkin(c,.75f);AfterBodies(f);
        // Basic attacks are enlarged about the foe. This one also stands on the caster, so it keeps its own measure.
        f.Rig=(_,_)=>{};
        // It stands open behind the running bird's neck, then goes past the bird and shuts on the foe.
        float Go(float t)=>Math.Clamp((t-.6f)/(hit-.6f),0,1);
        Vector3 Root(float t){var neck=Runner(c)+SZ*1.45f+d*.05f;float u=Go(t);var on=chest-d*.95f+SZ*.15f;return neck.Lerp(on,u*u)-d*(.25f*Ease(t,1.0f,1.4f))+SZ*(.45f*Ease(t,1.05f,1.5f));}
        float Open(float t){float o=1.5f-.18f*MathF.Sin(t*22)*Math.Clamp((.5f-t)*3,0,1)+.22f*Ease(t,.5f,.62f);float u=Go(t);o=Mathf.Lerp(o,-.2f,u*u*u);if(t>hit)o=-.2f+.07f*MathF.Sin((t-hit)*42)*MathF.Exp(-9*(t-hit))+1.9f*Ease(t,1.0f,1.42f);return o;}
        for(int j=0;j<n;j++){
            int jj=j;float a=MathF.Tau*(j+.5f)/n,late=.012f*(j*7%n);var radial=side*MathF.Cos(a)+SZ*MathF.Sin(a);
            Flesh(f,null,"Ruff quill",PlumeMesh,skin,.16f+late,1.4f+.02f*(j%6),t=>{float o=Open(t);var way=d*MathF.Cos(o)+radial*MathF.Sin(o);var top=radial*MathF.Cos(o)-d*MathF.Sin(o);float shut=Go(t);return Put(Root(t)+radial*(.2f+.5f*shut*shut),Stand(way,top)*new Basis(SX,.25f*(jj%2==0?1:-1)*(1-shut)),(.6f+.3f*Ease(t,.17f+late,.4f)+.45f*shut)*Ease(t,.14f+late,.28f+late));},.14f,.24f,(q,t)=>q.SetShaderParameter("ember",.75f+1.3f*Ease(t,.6f,hit)*(1-Ease(t,.9f,1.2f))));
        }
        for(int j=0;j<7;j++){float at=.3f+.05f*j;var bit=Lit(f.Ovoid("Ruff spark",default,SZ,.06f,.16f,c.Light,Surface.Plain),1f);var hub=f.Hub("Shed spark",default);HcSpan(hub,at,at+.3f,.02f);Vector3? born=null;hub.Animate=(q,l)=>{born??=Runner(c)+SZ*1.3f;q.Node.Position=born.Value+(side*(j%2==0?1:-1)*.8f+SZ*.6f)*l*2-SZ*(2*l*l);};HcSpan(On(bit,hub),at,at+.3f,.1f);}
        HcBurst(c,HcWorld(m),hit,3.2f,8);Pop(f.Light("Ruff shut",chest+face*.7f,4.4f,c.Light,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+face*.3f,d,1.6f,9,c.Light,hit,.13f);Stagger(c,m,hit,d,.16f,-.1f,.5f);
        // A drift of small down is left in the air.
        for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f)+SZ*.3f;int jj=j;Flesh(f,null,"Loose down",PlumeMesh,skin,hit+.02f*j,1.62f,t=>{float l=t-hit-.02f*jj;return Put(chest+o*(.35f+.75f*(1-MathF.Exp(-4*l)))-SZ*(.55f*l*l)+x*(.14f*MathF.Sin(l*7+jj)),new Basis(face,jj+1.2f*MathF.Sin(l*5+jj))*Stand(x,face),.42f);},0,.3f);}
        // What it takes is time.
        for(int j=0;j<5;j++){float at=.86f+.045f*j;var hub=f.Hub("Stolen time",default);HcSpan(hub,at,at+.42f,.02f);int jj=j;hub.Animate=(q,l)=>{float u=Math.Clamp(l/.4f,0,1);q.Node.Position=chest.Lerp(Runner(c)+SZ*1.3f,u)+SZ*(.7f*Crest(u))+side*(.3f*(jj-2)*Crest(u));};HcSpan(On(Lit(f.Ovoid("Time bead",default,SZ,.18f,.26f,AquaEdge,Surface.Plain),.9f),hub),at,at+.42f,.05f);}
        return 0;
    }

    // ── Talon Kick · two toes and a spur ─────────────────────────────────────
    float SpurKick(Casting c)
    {
        c.Beats(.46f,.72f,1.36f,1.92f);
        const float one=.98f,two=1.24f;
        var f=WakeRoom(c,2.06f);var s=StriderStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var foot=HcFoot(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);if(side.Dot(x)<0)side=-side;
        // The leg cocks high, rakes down, swings round and comes back across.
        (Vector3 At,float Pitch,float Roll) Leg(float t){
            var high=chest-d*1.75f+SZ*1.0f+side*.2f;var hitA=chest-d*1.15f-SZ*.25f;var wide=chest-d*.95f+side*1.75f+SZ*.6f;var hitB=chest-d*.95f+side*.55f-SZ*.35f;
            if(t<.84f){float u=Ease(t,.12f,.6f);return(high-SZ*(1.2f*(1-u))+SZ*(.25f*Ease(t,.6f,.82f))-d*(.3f*Ease(t,.6f,.82f)),-.35f-.55f*Ease(t,.5f,.82f),0);}
            if(t<one){float u=(t-.84f)/(one-.84f);u*=u;return((high+SZ*.25f-d*.3f).Lerp(hitA,u),Mathf.Lerp(-.9f,.5f,u),0);}
            if(t<1.12f){float u=Ease(t,one+.02f,1.12f);return(hitA.Lerp(wide,u)-SZ*(.5f*Crest(u)),Mathf.Lerp(.5f,-.35f,u),-.6f*u);}
            if(t<two){float u=(t-1.12f)/(two-1.12f);u*=u;return(wide.Lerp(hitB,u),Mathf.Lerp(-.35f,.2f,u),Mathf.Lerp(-.6f,.55f,u));}
            float v=Ease(t,two+.05f,1.62f);return(hitB.Lerp(chest-d*1.3f+SZ*1.2f+side*1.2f,v),Mathf.Lerp(.2f,-.4f,v),.55f*(1-v));
        }
        Transform3D Pose(float t){var (at,pitch,roll)=Leg(t);var way=t>1.1f&&t<two+.2f?(d*.8f-side*.45f*Ease(t,1.1f,two)):d;return Put(at,Stand(way.Normalized(),SZ)*new Basis(SY,pitch)*new Basis(SX,roll),1.72f);}
        // Its top is a cuff of live plumes, so nothing ends in a stump.
        var plume=PlumeSkin(c,.8f);
        for(int j=0;j<11;j++){float a=j*.571f;int jj=j;Flesh(f,null,"Leg plume",PlumeMesh,plume,.12f+.01f*j,1.62f,t=>{var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var way=(o*(.62f+.2f*MathF.Sin(t*9+jj))+SZ*(jj%3!=0?1.0f:-.5f)).Normalized();return Pose(t)*Put(new Vector3(-.25f,0,1.66f)+o*.1f,Stand(way,o-way*o.Dot(way)),.36f);},.25f,.3f);}
        // Each pass leaves the spur's green furrow in the air.
        foreach(var (at,a,b,bow) in new[]{(one,chest-x*.75f+SZ*1.0f,chest+x*.55f-SZ*.75f,.25f),(two,chest+x*.95f+SZ*.35f,chest-x*.8f-SZ*.1f,-.2f)}){
            for(int j=-1;j<=1;j+=2){var o=(b-a).Normalized().Cross(face)*(.13f*j);InkStroke(f,"Spur furrow",t=>{float u=Math.Clamp((t-at+.06f)/.13f,0,1);return a.Lerp(b,u)+face*(.5f+.2f*Crest(u))+o+SZ*(bow*Crest(u));},t=>(at-.06f,Math.Clamp(t,at-.055f,at+.07f)),face,SZ,j<0?.075f:.05f,.5f,at-.06f,at+.62f,(RotPale,MoonRot,RotDeep));}
            HcBurst(c,HcWorld(m),at,at==two?3.4f:2.7f,7);Pop(f.Light("Kick",chest+face*.7f,at==two?3.4f:2.7f,c.Light,Surface.Starburst,1),at-.01f,.17f);Stagger(c,m,at,at==two?-x:d,.14f,-.09f,.3f);
            for(int j=0;j<7;j++){var o=x.Rotated(face,j*.9f+(at==two?1:0));var drop=Lit(f.Ovoid("Spur venom",chest,SZ,.08f,.13f,j%2==0?MoonRot:RotDeep,Surface.Plain),.7f);Arc(drop,chest+face*.3f,(foot+o*(.7f+.1f*j))with{Z=.05f},.5f,9);Brief(drop,at+.01f*j,.4f);}
        }
        if(!s.Resisted){
            for(int j=0;j<5;j++)HcGrow(Lit(f.Ovoid("Venom bead",chest+face*.4f+x*(-.3f+.15f*j)+SZ*(.2f-.12f*j),face,.12f,.1f,MoonRot,Surface.Plain),.7f),two+.05f*j,.09f,1.98f,.15f);
        }
        return 0;
    }

    // ── Gust · the plume wheel ───────────────────────────────────────────────
    static float WheelHub(Vector3 p)
    {
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float d=Egg(p,default,new(.36f,.36f,.17f));
        for(int j=0;j<26;j++){float u=j/25f,b=u*MathF.Tau*1.6f,q=.05f+.27f*u;foreach(int k in new[]{-1,1})d=Join(d,Egg(p,new(q*MathF.Cos(b*k),q*MathF.Sin(b*k),k*(.165f-.35f*q*q)),new(.034f,.034f,.03f)),.02f);}
        return Join(d,MathF.Sqrt((r-.35f)*(r-.35f)+p.Z*p.Z)-(.05f+.012f*MathF.Sin(a*20+p.Z*14)),.03f);
    }
    float PlumeWheel(Casting c)
    {
        c.Beats(.42f,.66f,1.28f,1.86f);
        const float hit=1.05f;const int n=11;
        var f=WakeRoom(c,2.0f);var s=StriderStudy!;var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);var row=c.Marks.Length>1?(HcFoot(c,c.Marks[0])-HcFoot(c,c.Marks[^1])).Normalized():x;if(row.Dot(x)<0)row=-row;var skin=PlumeSkin(c,.85f);
        const float r=1.42f;var start=home+(-home).Normalized()*1.2f;var before=-row*2.6f+face*.5f;
        // Down the lane, a turn, and then along the row between them.
        Vector3 Way(float t){
            if(t<.42f)return start+SZ*r*.95f;float u=Math.Clamp((t-.42f)/(hit-.42f),0,1);u=.35f*u+.65f*u*u;var q=start*((1-u)*(1-u))+before*(2*u*(1-u));if(t<=hit)return q+SZ*(r*.95f+.32f*MathF.Abs(MathF.Sin(u*MathF.PI*2))*(1-u));
            float v=t-hit;return row*(4.6f*v)+SZ*(r*.95f+.3f*MathF.Abs(MathF.Sin(v*8)));
        }
        float Roll(float t)=>t<.42f?-3*Ease(t,.1f,.42f)*t:-1.0f-(t-.42f)*(9+7*Ease(t,.5f,hit));
        Transform3D Wheel(float t){var way=(Way(t+.03f)-Way(t-.03f))with{Z=0};if(t<.46f)way=-start;if(way.LengthSquared()<1e-5f)way=row;way=way.Normalized();float lean=.18f*Ease(t,.6f,.95f)*(1-Ease(t,1.05f,1.2f));return Put(Way(t),new Basis(way,lean)*Stand(way,way.Cross(SZ)),1);}
        Flesh(f,null,"Wheel boss",()=>Of("wheel boss",WheelHub,new(-.48f,-.48f,-.24f),new(.48f,.48f,.24f),.0235f,p=>new(MathF.Abs(p.Z)>.12f?.5f*Near(MathF.Abs(MathF.Sin(new Vector2(p.X,p.Y).Length()*24)),.5f):0,new Vector2(p.X,p.Y).Length()>.3f?.9f:0,0)),new(new("cfa468"),ScaleDark,c.Light,c.Light,1f,5f,.4f,0,.3f,.04f),.06f,1.6f,t=>Wheel(t)*Put(default,new Basis(SZ,Roll(t)),1.0f*Ease(t,.06f,.2f)),.12f,.28f);
        for(int j=0;j<n;j++){
            float a=j*MathF.Tau/n;int jj=j;bool shed=j%3==1;float gone=hit+.03f*j;
            Flesh(f,null,"Wheel plume",PlumeMesh,skin,.1f+.022f*j,shed?gone:1.62f,t=>{float g=Ease(t,.1f+.022f*jj,.3f+.022f*jj);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);float sweep=.28f*Ease(t,.45f,.8f);var way=(o-new Vector3(-o.Y,o.X,0)*(-sweep)).Normalized();return Wheel(t)*Put(default,new Basis(SZ,Roll(t)),1)*Put(o*.3f,Stand(way,SZ)*new Basis(SX,.55f),.86f*g)*new Transform3D(Basis.FromScale(new(1,1.55f,1)),default);},.12f,shed?0:.28f);
            if(shed)Flesh(f,null,"Shed plume",PlumeMesh,skin,gone,1.86f,t=>{float l=t-gone;var from=Way(gone);var o=(-row).Rotated(SZ,.7f*(jj-5));return Put(from+o*(1.5f*l)+SZ*(.9f*l-1.9f*l*l),new Basis(face,jj+l*(jj%2==0?5:-6))*Stand(x,face),.7f);},0,.3f);
        }
        // It drags the wind after it and throws it out to both sides as it goes between them.
        for(int j=0;j<2;j++){int k=j==0?1:-1;Fume(f,null,"Wheel wind",()=>Coil(1.5f,.5f,1.25f,2.6f,.26f),(c.Main.Darkened(.25f),c.Light,c.Light),.75f,.5f,1.3f,t=>{var a=Way(t);var way=(Way(t-.02f)-Way(t-.08f))with{Z=0};if(way.LengthSquared()<1e-6f)way=-start;way=-way.Normalized();return new(Stand(way.Cross(SZ),way)*new Basis(SZ,k*t*9),a-SZ*.25f);},(q,t)=>q.SetShaderParameter("reach",1.3f*Ease(t,.5f,.8f)),new Vector2(2,8),.5f);}
        for(int j=0;j<12;j++){
            int jj=j;float a=(j%6-2.5f)*.34f+(j<6?0:MathF.PI);var o=row.Rotated(SZ,a);float high=.35f+.42f*(j%4),go=hit-.03f+.018f*(j%5),far=2.0f+.35f*(j%3);var bend=o.Cross(SZ)*(j%2==0?.55f:-.55f);
            InkStroke(f,"Thrown wind",t=>{float u=Math.Clamp((t-go)/.42f,0,1);u=1-(1-u)*(1-u);return o*(.35f+far*u)+bend*Crest(u)+SZ*(high+.3f*u*u);},t=>(Math.Clamp(t-.2f,go,go+.415f),Math.Clamp(t,go+.004f,go+.42f)),SZ,face,.075f+.03f*(j%3),.35f,go,go+.62f,(c.Light,c.Main.Lerp(c.Light,.35f),c.Main.Darkened(.35f)));
        }
        HcBurst(c,c.Centre+Vector3.Up*.4f,hit,2.6f,10);Pop(f.Light("Wind struck",SZ*1.2f+face*.5f,4.2f,c.Light,Surface.Starburst,.75f),hit-.01f,.2f);Brief(f.Floor("Flattened grass",SZ*.06f,c.Spread*2.1f,c.Light,Surface.Wave,.8f),hit,.5f,.2f);HcLamp(f.Hub("Wheel lamp",SZ*1.2f),c,c.Light,7,2f,.8f,1.4f);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);var off=(foot with{Z=0}).Normalized();HcBurst(c,HcWorld(m),hit,2.6f,6);Pop(f.Light("Blown back",chest+face*.6f,2.5f,c.Light,Surface.Starburst,.95f),hit,.18f);Stagger(c,m,hit,off,.24f,-.16f,.6f);
            float held=s.Clean?.2f:.85f,left=Math.Max(0,held-.35f);
            for(int j=0;j<(int)MathF.Round((held-left)*20);j++){var from=HcCrown(c,m)+SZ*.44f+face*.2f+x*(-.4f+.16f*j);var chip=Lit(f.Ovoid("Blown time",from,SZ,.13f,.18f,AquaEdge,Surface.Plain),.9f);chip.Path.AddRange([from,from+off*.6f+SZ*.3f,from+off*1.7f-SZ*.2f]);Brief(chip,hit+.03f+.015f*j,.42f);}
        }
        return 0;
    }

    // ── Flying Kick · steps burned in the air ────────────────────────────────
    static float TwoToes(Vector3 p)
    {
        float d=Chain(p,.06f,(new(-.42f,0,0),.17f),(new(-.1f,.02f,0),.2f),(new(.25f,.06f,0),.18f),(new(.55f,.08f,0),.13f),(new(.86f,.07f,0),.02f));d=Join(d,Chain(p,.05f,(new(-.18f,-.12f,0),.16f),(new(.08f,-.34f,0),.14f),(new(.32f,-.47f,0),.1f),(new(.54f,-.55f,0),.015f)),.05f);
        d=MathF.Max(d,MathF.Abs(p.Z)-.062f+.02f*MathF.Sin(p.X*9+p.Y*7));foreach(var (x,y) in new[]{(.05f,.04f),(.36f,.075f),(-.33f,0f),(.14f,-.37f)})d=Bite(d,Egg(p,new(x,y,.1f),new(.14f,.105f,.075f)),.02f);return d;
    }
    float SkySteps(Casting c)
    {
        c.Beats(.44f,.92f,1.42f,2.3f);
        const float hit=1.2f;
        var f=WakeRoom(c,2.48f);AfterBodies(f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var foot=HcFoot(c,m);var home=HcFoot(c,c.Who.Id);var d=GunWay(c,chest);var side=SZ.Cross(d);
        Color coal=new("8a2a14"),ember=new("ff7a26"),white=new("ffe2a0");var cinder=new RotSkin(coal,new("35161a"),ember,white,.9f,5f,.35f,0,.35f,.06f);
        // Up the air, five strides, each printed under a foot that is not there. The sixth is on the chest.
        const int n=6;var at=new Vector3[n];var when=new float[n];var start=home+d*.9f;var end=chest-d*.25f;
        for(int j=0;j<n;j++){float u=j/(n-1f);at[j]=start.Lerp(end,u)with{Z=.12f+3.1f*MathF.Sin(u*2.35f)*(1-.05f*u)};at[j]+=side*(j%2==0?.24f:-.24f)*(1-u);when[j]=.2f+.86f*MathF.Pow(u,.82f);}at[n-1]=end;when[n-1]=hit;
        for(int j=0;j<n;j++){
            int jj=j;bool last=j==n-1;var way=last?d:(at[j+1]-at[j]).Normalized();var up=last?-d:(SZ*.55f+face*1.1f-way*(SZ*.55f+face*1.1f).Dot(way)).Normalized();float size=last?1.45f:1.0f+.09f*j,until=last?2.32f:when[j]+.85f;
            var seat=last?Stand((-SZ*.55f+x*.3f+d*.0f).Normalized()*-1,(face*.8f-d*.6f).Normalized()):Stand(way,up);if(last){var n0=(face*.8f-d*.35f).Normalized();var v=(SZ*.9f-x*.35f);v=(v-n0*v.Dot(n0)).Normalized();seat=Stand(v,n0);}
            Flesh(f,null,last?"Branded step":"Air step",()=>Of("two toes",TwoToes,new(-.64f,-.6f,-.12f),new(.92f,.3f,.12f),.0225f,p=>new(p.Z>.02f?.75f*Near(MathF.Abs(new Vector2(p.X-.05f,p.Y-.04f).Length()-.05f),.12f)+.25f:.15f,MathF.Abs(p.Z)<.05f?.8f:0,0)),cinder,when[j]-.05f,until,t=>{float l=t-when[jj];float press=l<0?1.5f-.5f*Ease(t,when[jj]-.05f,when[jj]):1+.16f*MathF.Exp(-14*l)*MathF.Cos(l*40);var p=last?HcChestAt(c,m,chest)-d*.28f+face*.35f:at[jj]-up*(.16f*MathF.Exp(-8*Math.Max(0,l))*0)-SZ*(.35f*Math.Max(0,l-.35f)*Math.Max(0,l-.35f));return Put(p,seat,size*press*Ease(t,when[jj]-.05f,when[jj]));},0,last?.4f:.34f,(q,t)=>q.SetShaderParameter("ember",.8f+2.4f*MathF.Exp(-5*Math.Max(0,t-when[jj]))));
            if(!last){
                var ring=Brief(f.Add("Step ring",Shape.Torus,at[j]-up*.05f,1.5f,1.5f,ember,Surface.Plain,Aim(up)),when[j],.3f,.3f);ring.Thickness=.08f;Lit(ring,1f);Pop(f.Light("Step flash",at[j]+face*.3f,1.8f,white,Surface.Starburst,.9f),when[j]-.01f,.15f);
                for(int i=0;i<5;i++){var o=SX.Rotated(SZ,i*1.257f+j);var spark=Lit(f.Ovoid("Step spark",at[j],SZ,.06f,.15f,i%2==0?white:ember,Surface.Plain),1f);Arc(spark,at[j],at[j]+o*.7f-SZ*.9f,.25f,7);Brief(spark,when[j]+.01f*i,.34f);}
                for(int i=0;i<3;i++){var p=at[j]+way*(-.25f+.25f*i);var lick=On(Lit(Forged(f,f.Hub("Step fire",p),"Step flame",[default,up*.22f+x*.05f,up*.5f-way*.12f],face,'A',.085f,i==1?white:ember,Surface.Plain),1f),f.Hub("Step fire seat",p));Brief(lick,when[j]+.02f,.42f,.3f);}
            }
        }
        // One rope of fire runs through every step.
        Vector3 Road(float t){int j=0;while(j<n-2&&t>when[j+1])j++;float u=Math.Clamp((t-when[j])/(when[j+1]-when[j]),0,1);return at[j].Lerp(at[j+1],u)+SZ*(.3f*Crest(u));}
        InkStroke(f,"Kick road",Road,t=>(Math.Clamp(t-.34f,when[0],hit-.01f),Math.Clamp(t,when[0]+.004f,hit)),face,SZ,.1f,.3f,when[0],hit+.34f,(white,ember,coal));
        HcBurst(c,HcWorld(m),hit,4.4f,11);Pop(f.Light("Kick lands",chest+face*.8f,4.4f,white,Surface.Starburst,1),hit-.01f,.22f);Pop(f.Light("Kick glow",chest+face*.7f,3.2f,ember,Surface.Corona,.9f),hit+.03f,.55f);Slivers(f,chest+face*.3f,d,1.7f,12,ember,hit,.11f);Stagger(c,m,hit,d,.34f,-.2f,.7f);HcLamp(f.Hub("Kick lamp",chest),c,ember,7,3.2f,hit-.02f,1.7f);HcGrow(f.Floor("Singed turf",foot+d*.4f+SZ*.05f,2.6f,ember,Surface.Corona,.6f),hit,.15f,2.36f,.4f);
        // He lands quicker than he left.
        for(int j=0;j<10;j++){float go=1.62f+.03f*j;var hub=f.Hub("Quick spark",default);HcSpan(hub,go,go+.45f,.02f);int jj=j;hub.Animate=(p,l)=>{float a=jj*.63f+l*11;p.Node.Position=Runner(c)+SX.Rotated(SZ,a)*(.75f-.5f*l)+SZ*(.2f+2.6f*l);};HcSpan(On(Lit(f.Ovoid("Quick mote",default,SZ,.09f,.22f,j%2==0?MoonIce:ember,Surface.Plain),.8f),hub),go,go+.45f,.12f);}
        return 0;
    }
    Vector3 HcChestAt(Casting c,int m,Vector3 chest)=>chest+(W(Figures[m].GlobalPosition-c.Centre)-HcFoot(c,m));

    // ── Buck · the sod ───────────────────────────────────────────────────────
    static float Sod(Vector3 p)
    {
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float edge=.72f+.06f*MathF.Sin(a*3+1)+.04f*MathF.Sin(a*7);
        float d=MathF.Max(Egg(p,new(0,0,.12f),new(edge,edge*.92f,.62f)),p.Z-.2f-.03f*MathF.Sin(p.X*8)*MathF.Cos(p.Y*7));foreach(var (x,y,z,q) in new[]{(.4f,.3f,-.12f,.16f),(-.45f,.1f,-.14f,.18f),(.05f,-.45f,-.12f,.17f),(.0f,.1f,-.4f,.17f),(-.2f,-.25f,-.3f,.15f)})d=Join(d,Egg(p,new(x,y,z),new(q,q*.9f,q*.8f)),.05f);
        return Join(d,SodRoots(p),.05f);
    }
    static float SodRoots(Vector3 p)
    {
        float d=1e6f;for(int j=0;j<9;j++){float a=j*2.4f,q=.12f+.05f*j;var o=new Vector3(MathF.Cos(a)*q,MathF.Sin(a)*q,-.34f+.3f*q);d=Math.Min(d,Chain(p,.03f,(o,.05f),(o+new Vector3(.1f*MathF.Cos(a+1),.1f*MathF.Sin(a+1),-.22f),.034f),(o+new Vector3(.02f*MathF.Cos(a),.16f*MathF.Sin(a+.5f),-.44f-.03f*(j%4)),.01f)));}
        return d;
    }
    static float SodLump(Vector3 p,int k)
    {
        float d=Slab(p,new(0,0,-.03f),new(.27f-.03f*k,.17f+.03f*k,.1f+.02f*k),.03f);var q=p.Rotated(new Vector3(.3f,.8f,.52f).Normalized(),.7f+k);d=MathF.Max(d,Slab(q,new(.02f*k,0,0),new(.27f,.24f-.02f*k,.2f),.03f));
        d+=.018f*MathF.Sin(p.X*21+k)*MathF.Sin(p.Y*17+2*k)*MathF.Sin(p.Z*19);d=Join(d,Chain(p,.02f,(new(-.12f,.03f,-.1f),.035f),(new(-.2f,.09f,-.2f),.02f),(new(-.17f,.14f,-.28f),.008f)),.03f);
        return Join(d,Chain(p,.02f,(new(.12f,-.05f,-.1f),.03f),(new(.17f,-.03f,-.2f),.016f),(new(.24f,-.08f,-.27f),.008f)),.03f);
    }
    float ThrownSod(Casting c)
    {
        c.Beats(.46f,.94f,1.42f,2.3f);
        const float hit=1.2f,boot=1.0f;
        var f=WakeRoom(c,2.48f);var s=StriderStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);if(side.Dot(x)<0)side=-side;
        Color wet=new("4fc3ff"),pale=new("d8f6ff");var earth=new RotSkin(SodEarth,SodGreen,wet,pale,.75f,4.5f,.3f,0,.3f,.045f);Color Paint(Vector3 p)=>new(.55f*Near(MathF.Max(0,SodRoots(p)),.012f),p.Z>.1f?1:0,p.Z<-.3f?.3f:0);ArrayMesh Block()=>Of("river sod",Sod,new(-.88f,-.84f,-.98f),new(.88f,.84f,.34f),.033f,Paint);
        // The bank gives way beside the lane and a whole sod comes up out of it, roots and water with it.
        var bed=foot-d*2.5f-side*.2f;var set=bed+SZ*1.55f;var head=crown-SZ*.12f;
        Vector3 At(float t){if(t<.94f)return bed.Lerp(set,Ease(t,.18f,.7f))+SZ*(.06f*MathF.Sin(t*9)-.18f*Ease(t,.84f,.95f));if(t<boot)return set-SZ*.18f;float u=Math.Clamp((t-boot)/(hit-boot),0,1);return set.Lerp(head,u)+SZ*(.75f*Crest(u));}
        Basis Tilt(float t){float u=Math.Clamp((t-boot)/(hit-boot),0,1);return new Basis(side,(t<boot?.12f*MathF.Sin(t*6):0)+MathF.PI*u)*Stand(d,SZ)*new Basis(SZ,.6f*Ease(t,.18f,.9f));}
        var hollow=bed+SZ*.05f;HcGrow(f.Floor("Hollow",hollow,2.9f,SodDark,Surface.Fracture,1),.12f,.2f,2.36f,.35f);
        Fluid(f,null,"Seep",hollow,()=>Turnery([(0,.02f),(.4f,.03f),(.75f,.05f),(.95f,0)],44,.07f,7),.2f,2.3f,(q,t)=>{q.SetShaderParameter("deep",new Color("1d4a6a"));q.SetShaderParameter("pale",new Color("3f8fbf"));q.SetShaderParameter("body",.6f);q.SetShaderParameter("fall",Ease(t,.2f,.5f)*(1-Ease(t,1.9f,2.3f)));q.SetShaderParameter("grain",new Vector2(9,3));q.SetShaderParameter("speed",1.6f);});
        for(int j=0;j<8;j++){float a=new[]{.2f,.75f,1.05f,2.3f,2.75f,3.9f,4.2f,5.5f}[j];var o=SX.Rotated(SZ,a);int k=j%3,jj=j;var from=hollow+o*.85f;var to=hollow+o*new[]{1.25f,1.7f,1.3f,1.5f,1.2f,1.35f,1.95f,1.4f}[j];Flesh(f,null,"Turned earth",()=>Of("sod lump "+k,p=>SodLump(p,k),new(-.42f,-.34f,-.3f),new(.42f,.34f,.3f),.03f,p=>new(p.Z<-.17f?.35f:0,p.Z>.045f?.95f:0,p.Z<-.05f?.3f:0)),earth,.16f+.015f*j,2.34f,t=>{float u=Ease(t,.16f+.015f*jj,.44f);return Put(from.Lerp(to,u)+SZ*(.45f*Crest(u)+.08f),new Basis(o,(jj%3-1)*.9f*u)*new Basis(SZ,a*3),new[]{1.25f,.6f,.85f,1.1f,.55f,1.3f,.7f,.9f}[jj]);},.05f,.3f);}
        Flesh(f,null,"Thrown sod",Block,earth,.16f,hit+.012f,t=>Put(At(t),Tilt(t),1.02f),.16f,0,(q,t)=>q.SetShaderParameter("ember",.7f+1.2f*Ease(t,boot-.05f,hit)));
        void Grass(Func<float,Transform3D> pose,float from,float until,float size,int n){for(int j=0;j<n;j++){float a=j*2.4f,r=.14f+.055f*j;var o=new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,.18f);var tuft=f.Hub("Tuft",default);HcSpan(tuft,from,until,.02f);tuft.Animate=(p,l)=>{var q=pose(l+from);p.Node.Transform=q;};HcSpan(On(Forged(f,tuft,"Grass",[o,o*1.08f+SZ*(.18f*size),o*1.25f+new Vector3(.05f*MathF.Cos(a*3),.05f*MathF.Sin(a*3),.4f*size)],SX.Rotated(SZ,a),'F',.045f,j%3==0?new Color("a8d04a"):SodGreen,Surface.Bark),tuft),from,until,.04f);}}
        Grass(t=>Put(At(t),Tilt(t),1.02f),.24f,hit,1f,11);
        for(int j=0;j<18;j++){float at=.34f+.034f*j;var o=SX.Rotated(SZ,j*2.4f)*(.15f+.07f*(j%6));var p=At(at)+o-SZ*.75f;var drip=Lit(f.Ovoid("Root water",p,SZ,.075f,.2f,j%3==0?pale:wet,Surface.Plain),.6f);drip.Path.AddRange([p,p-SZ*(p.Z*.3f),p with{Z=.06f}]);Brief(drip,at,.3f);drip.FadeOut=.03f;}
        // The kick.
        var sole=set-d*.72f-SZ*.1f;foreach(int k in new[]{-1,1})Pop(f.Light("Heel",sole+side*(.2f*k)+face*.25f,1.7f,pale,Surface.Starburst,1),boot-.01f,.15f);Brief(f.Add("Kick ring",Shape.Torus,sole,1.7f,1.7f,wet,Surface.Plain,Aim(d)),boot,.26f,.3f).Thickness=.09f;
        InkStroke(f,"Sod water",t=>At(t)-SZ*.1f,t=>(Math.Max(boot,t-.14f),Math.Clamp(t,boot+.004f,hit)),face,SZ,.2f,.2f,boot,hit+.2f,(pale,wet,new Color("2a5f86")));
        // It breaks over the head. Mud, water and grass go outward.
        HcBurst(c,HcWorld(m,.8f),hit,4.2f,14);Pop(f.Light("Sod breaks",head+face*.8f,4f,pale,Surface.Starburst,1),hit-.01f,.2f);Stagger(c,m,hit,d,.22f,-.22f,s.Resisted?.5f:1.1f);
        for(int j=0;j<13;j++){float a=j*2.4f;int k=j%3,jj=j;var o=(SX.Rotated(SZ,a)+SZ*(.35f+.12f*(j%4))+d*.25f);float fast=1.7f+.35f*(j%4);var from=head+o*.35f;Flesh(f,null,"Sod piece",()=>Of("sod lump "+k,p=>SodLump(p,k),new(-.42f,-.34f,-.3f),new(.42f,.34f,.3f),.03f,p=>new(p.Z<-.17f?.35f:0,p.Z>.045f?.95f:0,p.Z<-.05f?.3f:0)),earth,hit,1.95f+.03f*(j%5),t=>{float l=t-hit;var p=from+o*(fast*l)-SZ*(4.6f*l*l);bool down=p.Z<.12f;if(down){float z=from.Z-.12f,v=fast*o.Z;float land=(v+MathF.Sqrt(v*v+18.4f*z))/9.2f;p=from+o*(fast*land);p.Z=.12f;l=land;}return Put(p,new Basis(o.Cross(SZ).Normalized(),l*(7+jj%4))*new Basis(SZ,jj*1.3f),new[]{1.15f,.5f,.8f,.6f,1.0f}[jj%5]);},0,.3f);}
        for(int j=0;j<14;j++){var o=SX.Rotated(SZ,j*.449f);var gout=Lit(f.Ovoid("Sod splash",head,o,.09f,.24f,j%3==0?pale:wet,Surface.Plain),.6f);Arc(gout,head+o*.3f,foot+o*(1.3f+.15f*(j%3))+SZ*.05f,.6f+.12f*(j%4),9);Brief(gout,hit+.004f*j,.44f);gout.FadeOut=.04f;}
        if(!s.Resisted){
            // The top of it stays on, grass side down over the eyes.
            Transform3D Cap(float t){var body=W(Figures[m].GlobalPosition-c.Centre)-foot;float l=t-hit;return Put(crown+body-SZ*(.5f+.3f*Ease(l,0,.16f)*0)+x*(.05f*MathF.Sin(l*5)),new Basis(face,.12f*MathF.Sin(l*5)+.16f)*new Basis(d,.1f*MathF.Cos(l*4)),.62f);}
            Flesh(f,null,"Worn sod",Block,earth,hit+.005f,2.4f,t=>Cap(t)*Put(SZ*.16f,Basis.Identity,1),0,.3f);Grass(t=>Cap(t)*Put(SZ*.16f,Basis.Identity,1),hit+.01f,2.2f,.8f,9);
            var ring=f.Hub("Stars",default);HcSpan(ring,hit+.1f,2.4f,.02f);ring.Animate=(p,l)=>{p.Node.Position=crown+(W(Figures[m].GlobalPosition-c.Centre)-foot)+SZ*.05f;p.Node.Basis=Turned(p,new Basis(SZ,l*5));};for(int j=0;j<4;j++){var o=SX.Rotated(SZ,j*1.571f)*.85f;HcGrow(On(Lit(f.Ovoid("Seen star",o,SZ,.17f,.17f,LionGold,Surface.Plain),1f),ring),hit+.12f+.04f*j,.1f,2.36f,.15f);}
        }
        return 0;
    }

    // ── Dust Run · the runner made of the road ───────────────────────────────
    static float DustBird(Vector3 p)
    {
        float d=Join(Egg(p,new(0,0,1.15f),new(.52f,.32f,.34f)),Egg(p,new(-.3f,0,1.2f),new(.42f,.27f,.28f)),.1f);d=Join(d,Chain(p,.08f,(new(.34f,0,1.25f),.17f),(new(.62f,0,1.62f),.1f),(new(.72f,0,2.05f),.08f),(new(.88f,0,2.32f),.1f)),.12f);d=Join(d,Egg(p,new(.95f,0,2.36f),new(.2f,.14f,.14f)),.05f);
        d=Join(d,Chain(p,.03f,(new(1.08f,0,2.35f),.085f),(new(1.32f,0,2.3f),.05f),(new(1.5f,0,2.2f),.012f)),.04f);foreach(int s in new[]{-1,1}){d=Bite(d,Egg(p,new(1.02f,s*.13f,2.4f),new(.05f,.04f,.05f)),.01f);for(int j=0;j<3;j++)d=Join(d,Chain(p,.03f,(new(.1f-.1f*j,s*.28f,1.3f-.05f*j),.1f),(new(-.35f-.12f*j,s*(.42f+.05f*j),1.34f-.1f*j),.06f),(new(-.75f-.1f*j,s*(.45f+.1f*j),1.42f-.14f*j),.012f)),.05f);}
        for(int j=0;j<5;j++){float y=.13f*(j-2);d=Join(d,Chain(p,.03f,(new(-.55f,y*.7f,1.28f),.09f),(new(-.92f,y*1.6f,1.52f-.06f*MathF.Abs(j-2)),.06f),(new(-1.35f,y*2.6f,1.5f-.14f*MathF.Abs(j-2)),.012f)),.05f);}
        for(int j=0;j<4;j++)d=Join(d,Chain(p,.02f,(new(.9f-.06f*j,0,2.45f-.03f*j),.04f),(new(.72f-.1f*j,0,2.66f-.1f*j),.012f)),.03f);return d;
    }
    static float DustLeg(Vector3 p){float d=Chain(p,.06f,(new(0,0,.05f),.17f),(new(.12f,0,-.3f),.12f),(new(-.1f,0,-.62f),.065f),(new(-.02f,0,-1.02f),.055f));d=Join(d,Chain(p,.03f,(new(-.02f,0,-1.03f),.065f),(new(.2f,.03f,-1.08f),.05f),(new(.36f,.04f,-1.1f),.015f)),.04f);return Join(d,Chain(p,.03f,(new(0,0,-1.04f),.055f),(new(.18f,-.12f,-1.08f),.04f),(new(.28f,-.17f,-1.1f),.012f)),.04f);}
    float DustRunner(Casting c)
    {
        c.Beats(.62f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=StriderStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=(foot-home)with{Z=0};float span=d.Length();d=d.Normalized();var side=SZ.Cross(d);if(side.Dot(x)>0)side=-side;
        Color lit=c.Light;var dust=new RotSkin(DustDark.Lerp(c.Main,.12f),new Color("5f4a2c"),DustPale.Lerp(lit,.35f),lit,.42f,3.4f,.12f,0,1.6f,.07f);
        // It gets up out of the road behind the caster, passes, goes once round the foe and then straight through.
        const float lap=1.35f;Vector3 Way(float t){
            var a=home-d*.3f+side*1.35f;var gate=foot-d*lap+side*.25f;
            if(t<.6f)return a;if(t<1.1f){float u=(t-.6f)/.5f;u=u*u*(1.7f-.7f*u);return a.Lerp(gate,u)+side*(.45f*Crest(u));}
            if(t<1.46f){float u=(t-1.1f)/.36f,ang=MathF.PI+u*MathF.Tau;return foot+d*(MathF.Cos(ang)*lap)+side*(MathF.Sin(ang)*lap*(-1)+.25f*(1-u));}
            float v=(t-1.46f)/(hit-1.46f);return foot-d*(lap*(1-v))+d*(t>hit?0:0)*0+d*(MathF.Max(0,v-1)*lap*.0f);
        }
        Vector3 Run(float t)=>t<=hit?Way(t):foot+d*(6.2f*(t-hit));
        Vector3 Look(float t){var q=(Run(t+.02f)-Run(t-.02f))with{Z=0};return t<.63f||q.LengthSquared()<1e-5f?d:q.Normalized();}
        float Pace(float t)=>t<.6f?0:(t-.6f)*21;
        Transform3D Bird(float t){float up=Ease(t,.12f,.56f);var way=Look(t);float lean=.16f*Ease(t,.6f,.8f)+(t is >1.1f and <1.46f?.0f:0);return Put(Run(t)+SZ*(-1.2f*(1-up)+.12f*MathF.Abs(MathF.Sin(Pace(t)))),Stand(way,SZ)*new Basis(SY,lean)*new Basis(SX,t is >1.12f and <1.46f?.24f:0),1.06f);}
        void Feed(ShaderMaterial q,float t){q.SetShaderParameter("ember",.36f+.6f*Ease(t,1.1f,hit)*(1-Ease(t,1.75f,2.1f)));}
        Flesh(f,null,"Dust bird",()=>Of("dust bird",DustBird,new(-1.45f,-.75f,.7f),new(1.58f,.75f,2.78f),.037f,p=>new(p.X>.95f&&p.Z>2.36f&&MathF.Abs(p.Y)>.08f?1:.18f*Near(MathF.Abs(MathF.Sin(p.X*6+p.Z*4)),.2f),MathF.Sin(p.X*9-p.Z*7+p.Y*5)>.3f?.8f:0,p.Z<1f?.3f:0)),dust,.1f,2.16f,Bird,.42f,.44f,Feed);
        foreach(int k in new[]{-1,1})Flesh(f,null,"Dust leg",()=>Of("dust leg",DustLeg,new(-.3f,-.3f,-1.2f),new(.46f,.24f,.3f),.029f,p=>new(p.Z<-.95f?.4f:0,p.Z<-.6f?.7f:0,0)),dust,.1f,2.12f,t=>Bird(t)*Put(new(-.02f,.14f*k,1.05f),new Basis(SY,t<.6f?0:.95f*MathF.Sin(Pace(t)+(k>0?MathF.PI:0))-.1f),1),.42f,.4f,Feed);
        // The road goes up behind its feet.
        for(int j=0;j<13;j++){float at=.64f+.074f*j;var p=Run(at)with{Z=.12f};bool turn=at is >1.08f and <1.46f;Fume(f,null,"Kicked dust",()=>Turnery([(.1f,0),(.42f,.1f),(.55f,.34f),(.46f,.62f),(.2f,.84f),(.03f,.92f)],24,.14f,5),(DustDark,DustPale,lit),.8f,at,at+.62f,t=>Put(p+SZ*(.3f*(t-at))-Look(at)*(.5f*(t-at)),new Basis(SZ,t*3+at*9),(turn?.55f:.7f)+1.0f*Ease(t,at,at+.5f)),null,new Vector2(5,2.2f));}
        for(int j=0;j<9;j++){float at=.64f+.105f*j;if(at>hit)break;var p=Run(at)with{Z=.05f};HcGrow(f.Floor("Runner print",p+SZ.Cross(Look(at))*(j%2==0?.16f:-.16f),.62f,lit,Surface.Corona,.75f),at,.05f,at+.6f,.3f);}
        // Its lap stands the dust up into a funnel round them.
        for(int j=0;j<2;j++){int jj=j;Fume(f,null,"Dust funnel",()=>Coil(2.4f,.7f,1.35f,2.5f,.42f),(DustDark,DustPale,lit),.95f,1.16f+.05f*j,2.16f,t=>Put(foot+SZ*.05f+d*(.9f*Ease(t,1.75f,2.15f)),new Basis(SZ,jj*MathF.PI-(t-1.1f)*9),1+.25f*Ease(t,hit,1.95f)),(q,t)=>{q.SetShaderParameter("reach",1.35f*Ease(t,1.16f,1.5f));q.SetShaderParameter("tail",1.1f*Ease(t,1.72f,2.1f));},new Vector2(2,8),.6f);}
        HcBurst(c,HcWorld(m),hit,3.6f,10);Pop(f.Light("Run through",chest+face*.7f,3.8f,lit,Surface.Starburst,1),hit-.01f,.22f);Slivers(f,chest+face*.2f,d,1.6f,10,DustPale,hit,.1f);Stagger(c,m,hit,d,.3f,-.18f,.75f);Brief(f.Floor("Run ring",foot+SZ*.06f,3.8f,lit,Surface.Wave,.85f),hit,.45f,.25f);HcGrow(f.Floor("Worn turf",foot+SZ*.05f,3.2f,DustDark,Surface.Corona,.7f),1.2f,.3f,2.66f,.4f);
        // The lead is lost to the road. Nobody gets it back.
        float held=s.Clean?.15f:.8f,left=Math.Max(0,held-.3f);
        for(int j=0;j<(int)MathF.Round((held-left)*20);j++){var from=crown+SZ*.44f+face*.2f+x*(-.5f+.17f*j);var chip=Lit(f.Ovoid("Lost lead",from,SZ,.13f,.18f,j%2==0?AquaEdge:DustPale,Surface.Plain),.8f);chip.Path.AddRange([from,from+d*.8f+SZ*.2f,(from+d*2.4f)with{Z=.5f},(from+d*3.2f)with{Z=.1f}]);Brief(chip,hit+.03f+.015f*j,.55f);}
        return 0;
    }

    // ── Long Reach · the neck ────────────────────────────────────────────────
    static float NeckRuffle(Vector3 p)
    {
        float r=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float skirt=.2f+.13f*Math.Clamp((.18f-p.X)/.36f,0,1);float lip=-.17f-.055f*MathF.Abs(MathF.Sin(a*4.5f));float shell=MathF.Abs(r-skirt+.012f*MathF.Cos(a*9))-.028f;shell=MathF.Max(shell,MathF.Max(lip-p.X,p.X-.17f))*.8f;return Join(shell,Rod(p,new(-.24f,0,0),new(.24f,0,0),.165f,.165f),.05f);
    }
    static float NeckHead(Vector3 p)
    {
        float d=Join(Egg(p,new(0,0,.02f),new(.34f,.25f,.25f)),Egg(p,new(-.22f,0,-.02f),new(.22f,.19f,.19f)),.08f);d=Join(d,Chain(p,.05f,(new(.24f,0,.02f),.17f),(new(.6f,0,-.0f),.105f),(new(.95f,0,-.06f),.07f),(new(1.2f,0,-.17f),.012f)),.07f);
        d=Join(d,Chain(p,.04f,(new(.2f,0,.17f),.05f),(new(.55f,0,.105f),.045f),(new(.9f,0,.02f),.03f)),.05f);d=Bite(d,NeckEyes(p),.02f);d=Bite(d,Slab(p,new(.78f,0,-.055f),new(.42f,.3f,.013f),.01f),.015f);
        foreach(int s in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(-.02f,s*.2f,.2f),.045f),(new(.22f,s*.23f,.2f),.035f)),.04f);d=Bite(d,Egg(p,new(.62f,s*.1f,.05f),new(.06f,.025f,.02f)),.01f);}
        return d;
    }
    static float NeckEyes(Vector3 p)=>Math.Min(Egg(p,new(.12f,.24f,.09f),new(.085f,.07f,.075f)),Egg(p,new(.12f,-.24f,.09f),new(.085f,.07f,.075f)));
    float LongNeck(Casting c)
    {
        c.Beats(.5f,1.0f,1.42f,2.3f);
        const float hit=1.2f;const int n=15;
        var f=WakeRoom(c,2.48f);var s=StriderStudy!;int m=c.Marks[0];bool kill=!s.Clean;var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var foot=HcFoot(c,m);var d=GunWay(c,chest);
        Color gold=new("ffcf5a"),white=new("fff6d6"),down=new("e8d3a2");var soft=new RotSkin(down,new("a4743a"),gold,white,.55f,5f,.25f,0,.3f,.035f);var horn=new RotSkin(new("d9b46a"),new("5a3a22"),gold,white,.6f,4f,.5f,.1f,.2f,.04f);
        // It grows out of the bird's own shoulders, folds back on itself, and lets go.
        AfterBodies(f);Vector3 Base()=>Runner(c)+SZ*1.15f-d*.1f;
        (Vector3 Mid,Vector3 Tip) Fold(float t){
            var b=Base();float grow=Ease(t,.14f,.62f),cock=Ease(t,.6f,1.0f);var tip=b+SZ*(2.35f*grow)+d*(.25f-.95f*cock)+x*(.12f*MathF.Sin(t*5));var mid=b+SZ*(1.5f*grow)-d*(.75f*grow+.15f*cock);
            var to=chest+d*.15f;var arch=b.Lerp(to,.5f)+SZ*1.35f;if(t>1.03f){float u=Math.Clamp((t-1.03f)/(hit-1.03f),0,1);u*=u;tip=tip.Lerp(to,u)+SZ*(.35f*Crest(u));mid=mid.Lerp(arch,u);}
            if(t>1.4f){float v=Ease(t,1.4f,1.9f);tip=to.Lerp(b+SZ*1.7f+d*.35f,v);mid=arch.Lerp(b+SZ*1.0f-d*.45f,v);}return(mid,tip);
        }
        Vector3 Line(float t,float u){var b=Base();var (mid,tip)=Fold(t);return b*((1-u)*(1-u))+mid*(2*u*(1-u))+tip*(u*u)+x*(.13f*MathF.Sin(u*7+t*4)*u*(1-u)*4*(1-Ease(t,1.0f,hit)));}
        for(int j=0;j<n;j++){
            int jj=j;float u=(j+.5f)/(n+.6f);Flesh(f,null,"Neck down",()=>Of("neck ruffle",NeckRuffle,new(-.28f,-.4f,-.4f),new(.28f,.4f,.4f),.0265f,p=>new(p.X<-.15f?.35f:0,MathF.Sin(MathF.Atan2(p.Z,p.Y)*9)>.55f?.7f:0,p.X>.08f?.5f:0)),soft,.12f+.022f*j,2.02f-.026f*j,t=>{var a=Line(t,u-.02f);var b=Line(t,u+.02f);var gap=(Line(t,u+.5f/(n+.6f))-Line(t,u-.5f/(n+.6f))).Length();var way=(b-a).Normalized();float fat=(1.25f-.5f*u)*Ease(t,.12f+.022f*jj,.32f+.022f*jj);var set=Stand(way,(SZ-way*way.Z+face*.01f).Normalized());return new(set*Basis.FromScale(new Vector3(Math.Max(.05f,gap/.3f),fat,fat)),Line(t,u));},.12f,.2f,(q,t)=>q.SetShaderParameter("ember",.45f+(kill?1.5f:.6f)*Near(MathF.Abs(u-(t-.72f)/.45f),.3f)));
        }
        Transform3D Skull(float t){var tip=Line(t,1);var way=(tip-Line(t,.93f)).Normalized();float look=Ease(t,.55f,.98f);var aim=(chest-tip).Normalized();if(t<1.4f)way=way.Lerp(aim,.35f+.6f*look).Normalized();else way=way.Lerp((d+SZ*.1f).Normalized(),Ease(t,1.4f,1.7f)).Normalized();var top=(SZ-way*way.Z).Normalized();return Put(tip-way*(t is >1.03f and <1.42f?.75f:.1f),Stand(way,top),1.12f*Ease(t,.24f,.56f));}
        Flesh(f,null,"Reaching head",()=>Of("neck head",NeckHead,new(-.5f,-.36f,-.36f),new(1.28f,.36f,.4f),.0245f,p=>new(.9f*Near(NeckEyes(p),.03f)+(p.X>.4f?.35f*Near(MathF.Abs(p.Z+.055f),.03f):0),p.X>.36f?.0f:p.Z>.14f?.7f:0,p.X>.4f&&p.Z<-.06f?.4f:0)),horn,.22f,1.66f,Skull,.2f,.26f,(q,t)=>q.SetShaderParameter("ember",.6f+(kill?1.6f:.4f)*Ease(t,.8f,hit)*(1-Ease(t,1.4f,1.7f))));
        for(int j=0;j<6;j++){int jj=j;var plume=new RotSkin(white,new("d79a3a"),gold,white,.9f,7f,.3f,0,.3f,.03f);Flesh(f,null,"Crest",PlumeMesh,plume,.3f+.02f*j,1.62f,t=>{float lift=.35f+.75f*Ease(t,.55f,.95f)-.8f*Ease(t,1.03f,hit)+.5f*Ease(t,1.4f,1.7f);var way=new Vector3(-MathF.Cos(lift*(.6f+.12f*jj)),.16f*(jj-2.5f),MathF.Sin(lift*(.6f+.12f*jj)+.1f)).Normalized();return Skull(t)*Put(new(-.12f-.03f*jj,.05f*(jj-2.5f),.2f),Stand(way,(SZ-way*way.Z).Normalized()),.33f);},.14f,.28f);}
        // The strike.
        InkStroke(f,"Reach light",t=>Skull(t)*new Vector3(1.15f,0,-.15f),t=>(Math.Clamp(t-.09f,1.04f,hit-.01f),Math.Clamp(t,1.045f,hit)),face,SZ,kill?.17f:.1f,.2f,1.04f,hit+.2f,(white,gold,new Color("a0601c")));
        HcBurst(c,HcWorld(m),hit,kill?4.6f:3f,kill?12:6);Pop(f.Light("Peck",chest+face*.8f,kill?4.8f:3f,white,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.3f,d,kill?1.9f:1.1f,kill?14:7,gold,hit,.11f);Stagger(c,m,hit,d,kill?.36f:.18f,kill?-.24f:-.1f,.7f);HcLamp(f.Hub("Reach lamp",chest),c,gold,7,kill?3.4f:1.6f,hit-.02f,1.7f);
        if(kill){
            // Below half, the light goes in with the beak and comes out on the far side.
            for(int j=0;j<9;j++){var o=x.Rotated(face,j*.698f);var ray=Lit(f.Limb("Through light",chest+d*.1f+o*.12f,chest+d*(.9f+.2f*(j%3))+o*(.55f+.12f*(j%2)),.12f,j%2==0?white:gold,Surface.Plain,kind:Shape.Cone),1f);Brief(ray,hit+.006f*j,.34f);}
            Pop(f.Light("Spent life",chest+face*.7f,3.4f,gold,Surface.Corona,.95f),hit+.03f,.7f);Brief(f.Floor("Reach ring",foot+SZ*.06f,4.2f,gold,Surface.Wave,.9f),hit,.45f,.25f);
        }
        for(int j=0;j<8;j++){int jj=j;var o=x.Rotated(face,j*.785f);Flesh(f,null,"Lost down",PlumeMesh,soft,hit+.03f*j,2.2f,t=>{float l=t-hit-.03f*jj;return Put(chest+o*(.3f+.9f*(1-MathF.Exp(-4*l)))-SZ*(.4f*l*l)+x*(.15f*MathF.Sin(l*6+jj)),new Basis(face,jj+1.4f*MathF.Sin(l*4+jj))*Stand(x,face),.26f);},0,.3f);}
        float held=kill?.42f:.86f;
        return 0;
    }

    // ── Feather Flick · two crossed quills ───────────────────────────────────
    float CrossedQuills(Casting c)
    {
        c.Beats(.6f,1.12f,1.82f,2.6f);
        const float lift=1.34f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=StriderStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var side=SZ.Cross(d);if(side.Dot(x)<0)side=-side;
        Color violet=new("a24dff"),pale=new("ecd2ff"),night=new("241733");var skin=new RotSkin(new("6a3a8c"),night,violet,pale,.85f,7f,.4f,0,.3f,.035f);
        // The tail goes up behind him, seven bars wide.
        var tail=home-d*.35f+SZ*1.15f;
        for(int j=0;j<7;j++){
            int jj=j;bool thrown=j is 1 or 5;float a=(j-3)*.36f,born=.08f+.03f*Math.Abs(j-3),leave=j==1?.9f:1.1f;
            Flesh(f,null,"Tail quill",PlumeMesh,skin,born,thrown?leave:2.1f-.04f*Math.Abs(j-3),t=>{float open=Ease(t,born,.58f)+.1f*MathF.Sin(t*4+jj);float snap=.3f*Crest((t-leave+.1f)/.2f);var way=(SZ*MathF.Cos(a*open)+x*MathF.Sin(a*open)-d*(.2f-snap)).Normalized();var back=face-way*face.Dot(way);return Put(tail+way*.15f,Stand(way,back.Normalized()),1.12f*Ease(t,born,.42f));},.2f,thrown?0:.35f);
        }
        // First quill: low, wide, and up under whatever protects them.
        var charm=chest+face*.45f;
        Transform3D First(float t){
            float u=Math.Clamp((t-.9f)/(lift-.9f),0,1);u=u*u*(1.6f-.6f*u);var a=tail+SZ*.8f-side*.5f;var b=home.Lerp(foot,.6f)-side*2.4f+SZ*.7f;var e=charm-side*.4f-SZ*.35f;var at=a*((1-u)*(1-u))+b*(2*u*(1-u))+e*(u*u);float spin=(1-u)*13;
            if(t>lift){float v=t-lift;at=e+side*(2.3f*v)+SZ*(3.4f*v-1.5f*v*v);spin=-2.2f*v;}return Put(at,new Basis(face,spin)*Stand((side*.75f+SZ*.66f).Normalized(),face),1.12f);
        }
        Transform3D Second(float t){
            float u=Math.Clamp((t-1.1f)/(hit-1.1f),0,1);u=u*u*(1.6f-.6f*u);var a=tail+SZ*.8f+side*.5f;var b=home.Lerp(foot,.55f)+side*2.3f+SZ*2.1f;var e=chest+face*.35f;var at=a*((1-u)*(1-u))+b*(2*u*(1-u))+e*(u*u);if(t>hit)at=e+(-side*1.0f-SZ*.55f+d*.3f)*(3.2f*(1-MathF.Exp(-5*(t-hit))));
            return Put(at,new Basis(face,-(1-u)*15)*Stand((-side*.85f-SZ*.5f).Normalized(),face),1.2f);
        }
        Flesh(f,null,"First quill",PlumeMesh,skin with{Ember=1.3f},.9f,2.05f,First,0,.3f);Flesh(f,null,"Second quill",PlumeMesh,skin with{Ember=1.5f},1.1f,2.0f,Second,0,.3f);
        InkStroke(f,"First road",t=>First(t)*new Vector3(1.2f,0,-.1f),t=>(Math.Clamp(t-.13f,.9f,1.7f),Math.Clamp(t,.905f,1.72f)),face,SZ,.06f,.25f,.9f,1.84f,(pale,violet,night));InkStroke(f,"Second road",t=>Second(t)*new Vector3(1.2f,0,-.1f),t=>(Math.Clamp(t-.12f,1.1f,hit),Math.Clamp(t,1.105f,hit+.02f)),face,SZ,.07f,.25f,1.1f,hit+.2f,(pale,violet,night));
        if(!s.Clean){
            // The blessing rides off on the first quill's tip and comes apart up there.
            var boon=f.Hub("Boon",default);HcSpan(boon,.16f,1.84f,.02f);boon.Animate=(p,l)=>{float t=l+.16f;p.Node.Position=t<lift?charm+SZ*(.05f*MathF.Sin(t*5)):First(t)*new Vector3(1.0f,0,.1f);p.Node.Basis=Turned(p,new Basis(face,t<lift?0:5*(t-lift)));};
            void B(Piece q)=>HcSpan(On(q,boon),.16f,1.78f,.05f);B(f.Light("Boon glow",default,1.72f,GorgetBlue,Surface.Corona,.92f));B(Lit(f.Ovoid("Boon seed",default,SZ,.27f,.34f,AquaEdge,Surface.Plain),.8f));
            Pop(f.Light("Lifted",charm+face*.4f,2.2f,AquaEdge,Surface.Starburst,.95f),lift-.01f,.2f);var high=First(1.8f)*new Vector3(1.0f,0,.1f);for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f);var shard=f.Limb("Boon shard",high+o*.08f,high+o*.38f,.2f,j%2==0?GorgetBlue:violet,Surface.Ivory,kind:Shape.FacetedBlade);Brief(shard,1.78f,.42f);shard.Travel=o*.7f-SZ*.8f;shard.SwingDegrees=150;}
        }
        // The second cut closes the cross.
        foreach(var (at,a,b) in new[]{(lift+.02f,chest-side*.85f-SZ*.7f,chest+side*.8f+SZ*.85f),(hit,chest+side*.95f+SZ*.55f,chest-side*.95f-SZ*.5f)})InkStroke(f,"Quill cut",t=>a.Lerp(b,Math.Clamp((t-at+.05f)/.12f,0,1))+face*.55f,t=>(at-.05f,Math.Clamp(t,at-.046f,at+.07f)),face,SZ,at==hit?.12f:.055f,.4f,at-.05f,at+(at==hit?.62f:.5f),(pale,violet,night));
        HcBurst(c,HcWorld(m),hit,3.8f,9);Pop(f.Light("Crossed",chest+face*.8f,3.8f,pale,Surface.Starburst,1),hit-.01f,.2f);Pop(f.Light("Crossed glow",chest+face*.7f,2.8f,violet,Surface.Corona,.85f),hit+.03f,.5f);Slivers(f,chest+face*.3f,-side,1.5f,10,violet,hit,.1f);Stagger(c,m,hit,d,.22f,-.14f,.7f);HcLamp(f.Hub("Quill lamp",chest),c,violet,6,2.4f,1.3f,2f);
        for(int j=0;j<9;j++){int jj=j;var o=x.Rotated(face,j*.698f);Flesh(f,null,"Night down",PlumeMesh,skin,hit+.02f*j,2.5f,t=>{float l=t-hit-.02f*jj;return Put(chest+o*(.3f+1.0f*(1-MathF.Exp(-4*l)))-SZ*(.42f*l*l)+x*(.16f*MathF.Sin(l*6+jj)),new Basis(face,jj+1.4f*MathF.Sin(l*4+jj))*Stand(x,face),.28f);},0,.35f);}
        return 0;
    }
}
