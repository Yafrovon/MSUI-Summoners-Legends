using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Quillboar Scout's casts. Everything here grew with a point on it, on a back, on a briar or out of dry ground.
public partial class Valley
{
    public MarshalCase? RazorStudy;
    static readonly Color RazorIvory=new("cdb88c"),RazorBand=new("3c2a22"),RazorBriar=new("8a6238"),RazorHide=new("9a6444"),RazorDirt=new("5a4028");
    static RotSkin Razor(Color body,Color second,Color glow,float ember=.4f,float dim=.35f,float line=.008f,float grain=.8f)=>new(body,second,glow,glow.Darkened(dim),ember,grain,.35f,0,.15f,line);

    // ── Rend · the banded quill ──────────────────────────────────────────────
    static float BandedQuill(Vector3 p)
    {
        // The point is at +X. It is ringed like a porcupine's and has hooks behind the point.
        float a=MathF.Atan2(p.Z,p.Y);float d=Chain(p,.03f,(new(-1.12f,0,0),.055f),(new(-.86f,0,0),.115f),(new(-.1f,0,.02f),.125f),(new(.66f,0,.01f),.085f),(new(1.3f,0,0),.008f))+.007f*MathF.Cos(a*7);
        for(int j=0;j<9;j++){float b=j*2.4f,h=.98f-.075f*j;var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));d=Join(d,Rod(p,new Vector3(h,0,0)+o*.03f,new Vector3(h-.2f,0,0)+o*(.15f+.006f*j),.032f,.005f),.015f);}
        d=Join(d,Egg(p,new(-1.14f,0,0),new(.1f,.12f,.12f)),.04f);for(int j=0;j<7;j++){float b=j*.898f;var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));d=Join(d,Rod(p,new(-1.14f,0,0),new Vector3(-1.5f+.05f*(j%3),0,0)+o*(.12f+.03f*(j%2)),.04f,.006f),.02f);}
        return d;
    }
    static ArrayMesh QuillMesh()=>Of("banded quill",BandedQuill,new(-1.54f,-.21f,-.21f),new(1.32f,.21f,.21f),.0185f,p=>{float b=MathF.Sin(p.X*10.5f);return new(p.X>-1f&&p.X<.9f&&MathF.Abs(b-.1f)<.16f?.75f:p.X>1.0f?.8f:b<=.1f?.12f:0,p.X<-1.0f?.8f:b>.1f&&p.X<.95f?1:0,0);});
    float DrillQuill(Casting c)
    {
        c.Beats(.36f,.6f,1.02f,1.62f);
        const float hit=.78f,size=1.12f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color fire=new("ff8a2a"),pale=new("fff0c8"),deep=new("5a1c0c");
        var skin=Razor(new("ecd6a4"),RazorBand,fire,.35f,.12f);var aim=(-far*.86f-SZ*.5f+fh*.06f).Normalized();var spot=chest+far*.1f+fh*.3f+SZ*.05f;var seat=spot-aim*(1.04f*size);
        // Straight up, over, back, and in, turning all the time.
        Vector3 Way(float t){var w=(SZ+far*.12f).Lerp(aim,Ease(t,.26f,.52f)).Normalized();if(t>hit)w=(w+SZ*(.12f*MathF.Sin((t-hit)*52)*MathF.Exp(-8*(t-hit)))).Normalized();return w.Lerp((-SZ-far*.25f).Normalized(),Ease(t,1.08f,1.34f)).Normalized();}
        Vector3 At(float t){var p=seat+far*.55f+SZ*(.45f-.9f*(1-Ease(t,.03f,.28f)));p=p.Lerp(seat-aim*.75f,Ease(t,.3f,.62f));if(t>.64f)p=p.Lerp(seat,MathF.Pow(Math.Clamp((t-.64f)/(hit-.64f),0,1),1.7f));if(t>1.08f){float u=Math.Clamp((t-1.08f)/.32f,0,1);p=seat+far*(.75f*u)+SZ*(.35f*Crest(u*.6f))-SZ*((seat.Z-1.35f)*0+.35f*u*u);}return p;}
        float Spin(float t)=>t<hit?26*MathF.Pow(MathF.Max(0,t-.2f),1.6f):26*MathF.Pow(hit-.2f,1.6f)+1.1f*(1-MathF.Exp(-14*(t-hit)));
        Transform3D Pose(float t)=>Put(At(t),Stand(Way(t),face)*new Basis(SX,Spin(t)),size);
        Flesh(f,null,"Banded quill",QuillMesh,skin,.03f,1.56f,Pose,.16f,.24f,(q,t)=>q.SetShaderParameter("ember",.35f+.5f*Ease(t,.4f,hit)*(1-Ease(t,.9f,1.2f))));
        foreach(int k in new[]{0,1}){int kk=k;float now=0;InkStroke(f,"Drill curl",u=>{float q=u*11+kk*MathF.PI-now*30;float rr=.3f+.1f*u;return Pose(now)*new Vector3(1.15f-1.7f*u,rr*MathF.Cos(q),rr*MathF.Sin(q));},t=>{now=t;float g=Ease(t,.44f,.62f);return (1.0f*Ease(t,hit-.02f,hit+.14f),MathF.Max(.02f,g));},face,SZ,.05f,.3f,.44f,hit+.15f,(pale,fire,deep));}
        HcBurst(c,HcWorld(m),hit,3.7f,9);Pop(f.Light("Quill bites",spot+face*.5f,3.3f,pale,Surface.Starburst,1),hit-.01f,.17f);Slivers(f,spot+face*.2f,aim,1.4f,8,fire,hit,.11f);Stagger(c,m,hit,-far,.26f,.24f,.6f);HcLamp(f.Hub("Quill lamp",spot),c,fire,5,2,hit-.02f,1.3f);
        for(int j=0;j<7;j++){var o=x.Rotated(face,j*.9f);var chip=f.Limb("Quill chip",spot-o*.05f,spot+o*.16f,.08f,j%2==0?RazorIvory:RazorBand,Surface.Ivory,kind:Shape.Cone);Arc(chip,spot+face*.2f,(foot+o*(.7f+.1f*j))with{Z=.05f},.5f,7);Brief(chip,hit+.006f*j,.45f);}
        // Three small quills come up round the feet where the big one was standing.
        for(int j=0;j<3;j++){int jj=j;var g=(foot+far*(1.35f+.3f*j)+fh*(.45f-.35f*j))with{Z=0};Flesh(f,null,"Turf quill",QuillMesh,skin,.02f+.04f*j,.8f+.05f*j,t=>Put(g+SZ*(.5f*Ease(t,.02f+.04f*jj,.26f+.04f*jj)-.25f),Stand((SZ+far*(.25f*(jj-1))+fh*.1f).Normalized(),face),.36f+.05f*jj),.1f,.2f);TurfKick(f,g,.05f+.04f*j,4,.4f);}
        return 0;
    }

    // ── Pounce · the thorn hoop ──────────────────────────────────────────────
    static float ThornHoopForm(Vector3 p)
    {
        // Three canes plaited into a ring. It turns about X.
        const float r=.86f;float q=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float d=1e6f;
        for(int k=0;k<3;k++){float h=a*5+k*2.0944f;d=Join(d,new Vector2(q-r-.085f*MathF.Cos(h),p.X-.085f*MathF.Sin(h)).Length()-.058f-.008f*MathF.Sin(a*23+k),.02f);}
        for(int j=0;j<13;j++){float b=j*.4833f;var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));var w=new Vector3(0,-o.Z,o.Y);d=Join(d,Rod(p,o*(r+.06f),o*(r+.42f+.05f*(j%2))+w*.2f+SX*(.13f*(j%3-1)),.075f,.006f),.03f);}
        for(int j=0;j<6;j++){float b=j*1.047f+.3f;var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));d=Join(d,Rod(p,o*(r-.05f)+SX*.08f,o*(r-.24f)+SX*.16f,.045f,.006f),.02f);}
        return d*.85f;
    }
    float CinchHoop(Casting c)
    {
        c.Beats(.5f,.78f,1.4f,1.92f);
        const float hit=.98f,burst=1.54f;
        var f=WakeRoom(c,2.08f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color fire=new("ff7a26"),pale=new("ffe6b8"),deep=new("5a1c0c");
        var cane=Razor(RazorBriar,new("e2c48e"),fire,.35f,.15f);
        // It stands up across the lane, the scout goes through it, and it follows the scout.
        var gate=(foot-d*2.05f)with{Z=1.0f};
        Vector3 At(float t)=>t<.62f?gate-SZ*(2.1f*(1-Ease(t,.04f,.36f))):t<hit?Track(t,(.62f,gate,gate,1),(.86f,crown+SZ*.75f,gate+SZ*2.4f+d*.5f,.9f),(hit,chest-SZ*.12f,crown+SZ*.4f,1.6f)):chest-SZ*(.12f-.03f*MathF.Sin(t*30)*Ease(t,1.1f,1.3f));
        Vector3 Axis(float t)=>(d+SZ*.02f).Lerp((SZ+fh*.22f).Normalized(),Ease(t,.64f,.88f)).Normalized();
        float Wide(float t)=>t<.62f?1.1f:t<hit?Mathf.Lerp(1.1f,1.0f,Ease(t,.62f,hit)):Mathf.Lerp(1.0f,.6f,Ease(t,hit-.0f,hit+.1f))-.035f*Near(MathF.Abs(t-1.2f),.06f)-.035f*Near(MathF.Abs(t-1.36f),.06f)+.12f*Ease(t,burst-.08f,burst);
        Transform3D Pose(float t){float w=Wide(t);var ax=Axis(t);var b=Stand(ax,MathF.Abs(ax.Z)>.8f?-d:SZ);return new(b*new Basis(SX,1.6f*t+9*MathF.Pow(Math.Clamp((t-.62f)/(hit-.62f),0,1),1.4f))*Basis.FromScale(new Vector3(1.15f,w,w)),At(t));}
        Flesh(f,null,"Thorn hoop",()=>Of("thorn hoop",ThornHoopForm,new(-.3f,-1.38f,-1.38f),new(.3f,1.38f,1.38f),.0255f,p=>{float q=new Vector2(p.Y,p.Z).Length();return new(q>1.2f?.9f:MathF.Abs(MathF.Sin(MathF.Atan2(p.Z,p.Y)*7.5f))<.1f&&q<.98f?.5f:0,q>1.02f||q<.68f?1:0,0);}),cane,.04f,burst,Pose,.2f,.02f,(q,t)=>q.SetShaderParameter("ember",.35f+.8f*Near(MathF.Abs(t-hit),.2f)+.7f*Ease(t,1.36f,burst)));
        TurfKick(f,gate with{Z=.02f},.08f,9,.9f);GraveDust(f,gate with{Z=.02f},.1f,.9f,fire);
        for(int k=0;k<3;k++){float a=k*2.094f;InkStroke(f,"Hoop fall",t=>Pose(t)*new Vector3(0,1.05f*MathF.Cos(a),1.05f*MathF.Sin(a)),t=>(Math.Clamp(t-.1f,.64f,hit-.004f),Math.Clamp(t,.644f,hit)),face,SZ,.06f,.2f,.64f,hit+.18f,(pale,fire,deep));}
        HcBurst(c,HcWorld(m,.75f),hit,4.6f,12);Pop(f.Light("Hoop shuts",chest+fh*.5f+face*.5f,4.0f,pale,Surface.Starburst,1),hit-.01f,.19f);HcGrow(f.Floor("Hoop print",foot+SZ*.05f,3.0f,SodDark,Surface.Fracture,1),hit,.08f,1.95f,.3f);Heave(c,m,hit,.0f,-far,.12f,.26f,.5f);Slivers(f,chest+face*.4f,-SZ,1.4f,9,fire,hit,.11f);HcLamp(f.Hub("Hoop lamp",chest+fh*.6f),c,fire,5,2.2f,hit-.02f,1.7f);
        // Too tight. It lets go all at once.
        Pop(f.Light("Hoop gives",chest+face*.6f,2.8f,fire,Surface.Starburst,.9f),burst-.01f,.15f);
        for(int j=0;j<9;j++){float a=j*.698f;var o=x.Rotated(SZ,a);var side=SZ.Cross(o);var from=chest+o*.55f;var bit=f.Limb("Sprung cane",from-side*.26f,from+side*.26f,.11f,j%2==0?RazorBriar:new Color("b07a44"),Surface.Bark);Arc(bit,from,(foot+o*(1.25f+.14f*(j%4)))with{Z=.06f},.55f,8);bit.SwingDegrees=260-90*(j%3);Brief(bit,burst+.004f*j,.44f);
            var tip=f.Limb("Sprung thorn",from,from+o*.3f,.1f,new("e2c48e"),Surface.Ivory,kind:Shape.Cone);Arc(tip,from,(foot+o*(1.7f+.12f*(j%3)))with{Z=.06f},.8f,8);Brief(tip,burst+.006f*j,.42f);}
        return 0;
    }

    // ── Spine Fan · the crest rack ───────────────────────────────────────────
    static float RackFrame(Vector3 p)
    {
        // It throws along +X. It is all timber, hide and tusk, and leans from the ground.
        float d=1e6f;foreach(int k in new[]{-1,1}){d=Join(d,Rod(p,new(0,.78f*k,0),new(0,.6f*k,1.12f),.095f,.075f),.02f);d=Join(d,Rod(p,new(-.62f,.7f*k,0),new(-.02f,.66f*k,.74f),.07f,.055f),.02f);d=Join(d,Chain(p,.03f,(new(.05f,.78f*k,.12f),.1f),(new(.4f,.86f*k,.06f),.08f),(new(.62f,.84f*k,.3f),.012f)),.03f);foreach(float z in new[]{.42f,.96f})d=Join(d,Hoop(p,new(0,(.78f-.16f*z)*k,z),SZ,.095f,.032f),.015f);}
        d=Join(d,Chain(p,.03f,(new(0,-.98f,1.04f),.03f),(new(.02f,-.5f,1.2f),.085f),(new(.03f,0,1.26f),.095f),(new(.02f,.5f,1.2f),.085f),(new(0,.98f,1.04f),.03f)),.02f);d=Join(d,Rod(p,new(0,-.72f,.36f),new(0,.72f,.36f),.06f,.06f),.02f);
        float edge=.6f-.06f*MathF.Cos(p.Z*9);d=Join(d,MathF.Max(MathF.Abs(p.X-.05f*MathF.Cos(p.Y*3)+.02f)-.032f,MathF.Max(MathF.Abs(p.Y)-edge,MathF.Abs(p.Z-.78f)-.34f))*.8f,.02f);
        for(int j=0;j<7;j++){float y=-.54f+.18f*j;d=Join(d,Rod(p,new(.07f,y,1.02f),new(.1f,y+.04f,1.24f),.022f,.022f),.01f);}
        return d;
    }
    static ArrayMesh CrestQuill()=>Of("crest quill",p=>{float d=Chain(p,.02f,(new(0,0,0),.035f),(new(.3f,0,0),.075f),(new(1.0f,0,.02f),.062f),(new(1.72f,0,0),.006f));for(int j=0;j<5;j++)foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(.34f+.11f*j,0,0),new(.2f+.11f*j,.17f*k,.0f),.022f,.005f),.01f);return d;},new(-.05f,-.2f,-.1f),new(1.74f,.2f,.1f),.0155f,p=>new(p.X>1.3f?.8f:MathF.Abs(p.X-.82f)<.05f||MathF.Abs(p.X-1.06f)<.04f?.8f:0,MathF.Abs(p.Y)>.07f&&p.X<.9f?1:p.X is >.82f and <1.06f?.7f:0,0));
    float CrestRack(Casting c)
    {
        c.Beats(.5f,.8f,1.42f,1.88f);
        const float one=1.05f,two=1.35f;
        var f=WakeRoom(c,2.04f);var face=HcCam(c);var home=HcFoot(c,c.Who.Id);var foes=c.Marks.Take(2).ToArray();var mid=foes.Aggregate(Vector3.Zero,(a,m)=>a+HcFoot(c,m))/foes.Length;var d=((mid-home)with{Z=0}).Normalized();var side=SZ.Cross(d);Color water=new("36a8f0"),pale=new("dff6ff"),deep=new("0e3050");
        var wood=Razor(new("8f6238"),new("d8b488"),water,.7f,.15f,.016f,1.5f);var bone=Razor(new("d9cba4"),new("3f7fb8"),water,.4f,.1f);
        var stand=home.Lerp(mid,.42f)with{Z=0};const float size=1.25f;
        float Lean(float t)=>-.42f*Ease(t,.44f,.76f)+(t>.78f?1.0f*Ease(t,.78f,.86f):0)-(t>.92f?.95f*Ease(t,.92f,1.06f):0)+(t>1.08f?1.05f*Ease(t,1.08f,1.16f):0)-.55f*Ease(t,1.24f,1.5f)+(t>.86f&&t<.95f?.05f*MathF.Sin(t*90):0);
        Transform3D Rack(float t)=>Put(stand-SZ*(1.7f*(1-Ease(t,.04f,.36f))),Stand(d,SZ)*new Basis(SY,Lean(t)),size);
        Flesh(f,null,"Crest rack",()=>Of("crest rack",RackFrame,new(-.72f,-1.04f,-.12f),new(.68f,1.04f,1.4f),.0285f,p=>{bool hide=MathF.Abs(p.Y)<.56f&&MathF.Abs(p.Z-.78f)<.32f&&MathF.Abs(p.X)<.14f;float y=MathF.Abs(p.Y);bool tusk=hide&&y<.36f&&(MathF.Abs(p.Z-.66f-y*.75f)<.03f||MathF.Abs(p.Z-.78f-y*.75f)<.03f)||hide&&new Vector2(y,p.Z-.58f).Length()<.045f;bool tie=!hide&&(MathF.Abs(p.Z-.42f)<.05f||MathF.Abs(p.Z-.96f)<.05f);return new(tusk?1:p.X>.52f?.7f:0,hide&&!tusk||tie||p.X>.2f?1:0,0);}),wood,.04f,1.96f,Rack,.2f,.3f);
        TurfKick(f,stand,.06f,10,1.0f);GraveDust(f,stand,.1f,1.1f,water);
        for(int j=0;j<8;j++){
            int jj=j,v=j%2;float at=v==0?one:two,go=v==0?.835f:1.135f;float lane=(j-3.5f)*.2f;bool left=lane>0;var foe=foes.OrderByDescending(q=>side.Dot(HcFoot(c,q)-mid)*(left?1:-1)).First();var chest=HcChest(c,foe);var end=chest+side*(.16f*((j/2)%2*2-1))+SZ*(.18f*((j/2)%2)-.02f)+face*.2f;
            Transform3D Seat(float t){var r=Rack(t);var b=r.Basis.Orthonormalized();return Put(r*new Vector3(.05f,lane,1.2f),b*new Basis(SX,-lane*.85f)*new Basis(SY,-MathF.PI/2),.98f*Ease(t,.24f+.02f*jj,.48f+.02f*jj)+.001f);}
            var lip=Seat(go)*new Vector3(.8f,0,0);Vector3 Fly(float u)=>lip.Lerp(end,u)+SZ*(1.0f*Crest(u)*(1-.3f*u));
            Transform3D Pose(float t){if(t<go)return Seat(t);float u=MathF.Min(1,(t-go)/(at-go));var w=(Fly(MathF.Min(1,u+.02f))-Fly(u-.02f)).Normalized();if(t>at)w=(w+SZ*(.1f*MathF.Sin((t-at)*55+jj)*MathF.Exp(-9*(t-at)))).Normalized();return Put(Fly(u)-w*(1.35f*Ease(t,go,go+.05f)*1.0f),Stand(w,face)*new Basis(SX,(t<at?t-go:at-go)*16),1);}
            Flesh(f,null,"Crest quill",CrestQuill,bone,.22f+.02f*j,at+.52f,Pose,.12f,.24f,(q,t)=>q.SetShaderParameter("ember",.4f+.7f*Ease(t,go,at)*(1-Ease(t,at,at+.3f))));
            InkStroke(f,"Quill road",t=>Fly((t-go)/(at-go)),t=>(Math.Clamp(t-.1f,go,at-.004f),Math.Clamp(t,go+.004f,at)),face,SZ,.05f,.18f,go,at+.16f,(pale,water,deep));
        }
        foreach(float go in new[]{.835f,1.135f}){float g=go;Pop(f.Light("Rack lets go",Rack(g)*new Vector3(.2f,0,1.4f),2.4f,pale,Surface.Starburst,.8f),g-.01f,.14f);}
        foreach(int m in foes){var chest=HcChest(c,m);foreach(float at in new[]{one,two}){bool last=at==two;HcBurst(c,HcWorld(m),at,last?3.9f:3.5f,8);Pop(f.Light("Quills land",chest+face*.6f,last?3.5f:3.0f,pale,Surface.Starburst,1),at-.01f,.17f);Slivers(f,chest+face*.3f,d,1.3f,7,water,at,.1f);Stagger(c,m,at,d,last?.3f:.14f,last?.24f:.14f,last?.55f:.24f);}
            }
        return 0;
    }

    // ── Snout Rush · the bone plate ──────────────────────────────────────────
    static float SnoutPlate(Vector3 p)
    {
        // A boar's head in bone. It looks along +X.
        float d=Egg(p,new(-.3f,0,.1f),new(.52f,.46f,.46f));d=Join(d,Rod(p,new(-.1f,0,.06f),new(.62f,0,-.06f),.36f,.235f),.12f);d=Join(d,MathF.Max(new Vector2(p.Y*.9f,p.Z+.05f).Length()-.31f,MathF.Abs(p.X-.72f)-.09f),.05f);
        foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(.82f,.125f*k,-.03f),new(.12f,.062f,.1f)),.02f);d=Bite(d,Egg(p,new(.02f,.37f*k,.24f),new(.14f,.12f,.1f)),.03f);d=Join(d,Rod(p,new(-.16f,.16f*k,.5f),new(.2f,.37f*k,.38f),.085f,.06f),.05f);d=Join(d,Rod(p,new(-.2f,.44f*k,-.02f),new(.24f,.34f*k,-.06f),.08f,.06f),.05f);
            d=Join(d,Chain(p,.05f,(new(.26f,.24f*k,-.22f),.15f),(new(.56f,.46f*k,-.3f),.13f),(new(.86f,.56f*k,-.06f),.09f),(new(.92f,.52f*k,.4f),.012f)),.04f);
            d=Join(d,Chain(p,.06f,(new(-.4f,.3f*k,.42f),.17f),(new(-.5f,.46f*k,.68f),.13f),(new(-.42f,.56f*k,.98f),.02f)),.07f);}
        for(int j=0;j<4;j++)d=Join(d,Hoop(p,new(.24f+.12f*j,0,.0f-.017f*j),SX,.3f-.02f*j,.022f),.03f);
        return d;
    }
    static float SplitWard(Vector3 p,int k)
    {
        // Half a dished shield, broken along a jagged line. It looks along +X.
        float q=new Vector2(p.Y,p.Z).Length();float zig=.07f*(MathF.Abs(Frac(p.Z*3.1f)*2-1)*2-1);float d=MathF.Max(MathF.Abs(p.X-.1f+.32f*q*q)-.036f,q-.64f)*.8f;d=Join(d,Hoop(p,new(-.03f,0,0),SX,.61f,.05f),.02f);d=Join(d,Egg(p,new(.13f,0,0),new(.08f,.15f,.15f)),.02f);
        for(int j=0;j<8;j++){float b=j*.785f+.39f;d=Join(d,Rod(p,new(.11f,.14f*MathF.Cos(b),.14f*MathF.Sin(b)),new(0,.58f*MathF.Cos(b),.58f*MathF.Sin(b)),.03f,.022f),.015f);}
        return MathF.Max(d,-k*(p.Y-zig)+.006f);
    }
    float SnoutRush(Casting c)
    {
        c.Beats(.5f,.78f,1.38f,1.92f);
        const float split=.8f,hit=.98f,size=1.2f;
        var f=WakeRoom(c,2.08f);var s=RazorStudy!;bool ward=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color gold=new("ffcf4a"),pale=new("fff6d8"),deep=new("6a4a12");
        var bone=Razor(new("ead2a0"),new("a8683a"),gold,.25f,.12f,.004f,1.2f);var brass=new RotSkin(new("d8a02c"),new("8a5a14"),gold,gold.Darkened(.35f),.4f,1f,.22f,.7f,.1f,.006f);
        // Head down, two scrapes, and then the whole length of the turf in one go.
        var run=(-far+fh*.5f).Normalized();var rest=(foot+far*2.35f-fh*.15f)with{Z=.66f};var guard=(foot+far*.98f+fh*.12f)with{Z=1.12f};var on=(foot+far*.78f+fh*.12f)with{Z=.95f};
        Vector3 At(float t){float scrape=.2f*(Near(MathF.Abs(t-.42f),.07f)+Near(MathF.Abs(t-.56f),.07f));var p=rest+far*scrape-SZ*(1.3f*(1-Ease(t,.03f,.3f)));if(t<.62f)return p;var wall=guard+far*(.95f*size-.1f);if(ward){if(t<split)return rest.Lerp(wall with{Z=.9f},MathF.Pow((t-.62f)/(split-.62f),1.5f));if(t<.86f)return (wall with{Z=.9f})+far*(.07f*Crest((t-split)/.06f));if(t<hit)return (wall with{Z=.9f}).Lerp(on+far*(.62f*size),MathF.Pow((t-.86f)/(hit-.86f),1.3f));}else if(t<hit)return rest.Lerp(on+far*(.62f*size),MathF.Pow((t-.62f)/(hit-.62f),1.6f));
            var stop=on+far*(.62f*size);return stop-far*(.22f*Ease(t,hit,hit+.12f))+SZ*(.38f*Ease(t,hit,hit+.14f)-.3f*Ease(t,1.3f,1.5f))+far*(.9f*Ease(t,1.32f,1.7f));}
        float Pitch(float t)=>.16f+.2f*(Near(MathF.Abs(t-.42f),.08f)+Near(MathF.Abs(t-.56f),.08f))+.18f*Ease(t,.6f,.7f)-.95f*Ease(t,hit-.02f,hit+.13f)+.6f*Ease(t,1.24f,1.44f);
        Basis Set(float t)=>Stand(run,SZ)*new Basis(SY,Pitch(t))*new Basis(SX,.05f*MathF.Sin(t*36)*(t is >.62f and <hit?1:0));Transform3D Pose(float t)=>Put(At(t),Set(t),size);
        Flesh(f,null,"Snout plate",()=>Of("snout plate",SnoutPlate,new(-.9f,-.76f,-.56f),new(1.04f,.76f,1.06f),.0265f,p=>{float y=MathF.Abs(p.Y);float eye=new Vector2(p.X-.03f,p.Z-.24f).Length();bool side=y>.2f&&y<.46f;bool nose=p.X>.72f&&new Vector2(y-.125f,p.Z+.03f).Length()<.09f;bool stripe=p.Z>.16f&&p.X is >-.5f and <.6f&&MathF.Abs(y-.1f-.05f*MathF.Sin(p.X*9))<.022f;float shade=MathF.Max(.7f*Math.Clamp(-.02f-p.Z,0,.4f)/.4f,y>.34f&&p.X<.2f&&p.Z<.4f?.35f:0);return new(side&&eye<.055f?1:stripe?.8f:0,p.X>.6f&&y>.4f?0:p.Z>.72f||p.X>.78f?.9f:.0f,nose||side&&eye<.15f&&eye>.055f?1:shade);}),bone,.03f,1.86f,Pose,.2f,.3f,(q,t)=>q.SetShaderParameter("ember",.35f+.7f*Ease(t,.4f,.64f)*(1-Ease(t,1.2f,1.5f))));
        Flesh(f,null,"Nose ring",()=>Of("nose ring",p=>Join(Hoop(p,new(0,0,-.17f),SX,.17f,.04f),Egg(p,new(0,0,-.34f),new(.06f,.075f,.06f)),.02f),new(-.09f,-.23f,-.42f),new(.09f,.23f,.05f),.0125f,p=>new(p.Z<-.3f?.6f:0,0,0)),brass,.03f,1.86f,t=>{var h=Pose(t);float sw=.35f*MathF.Sin(t*19)+.7f*Ease(t,.62f,.72f)*(1-Ease(t,hit-.02f,hit+.05f));return Put(h*new Vector3(.86f,0,-.12f),Set(t)*new Basis(SY,sw-Pitch(t)*.6f),size*1.15f);},.2f,.3f);
        foreach(float at in new[]{.42f,.56f}){TurfKick(f,(rest+far*.3f)with{Z=.04f},at,7,.8f);GraveDust(f,(rest+far*.4f)with{Z=.02f},at,.5f,gold);}for(int j=0;j<5;j++){float at=.64f+.06f*j;var p=((rest).Lerp(on,(j+.5f)/5))with{Z=.04f};TurfKick(f,p,at,5,.7f);HcGrow(f.Floor("Rush furrow",p+SZ*.02f,1.0f,SodDark,Surface.Fracture,.9f),at,.06f,1.9f,.3f);}
        foreach(int k in new[]{-1,1}){int kk=k;InkStroke(f,"Rush wind",t=>At(t)+Set(t)*new Vector3(.3f,.62f*kk,.2f),t=>(Math.Clamp(t-.12f,.63f,hit-.004f),Math.Clamp(t,.634f,hit)),face,SZ,.07f,.2f,.63f,hit+.2f,(pale,gold,deep));}
        if(ward){
            var glass=new RotSkin(new("cfd8e2"),new("d8a83a"),pale,gold.Darkened(.2f),.5f,.8f,.22f,.25f,.2f,.02f);
            foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Ward half",()=>Of("snout ward "+kk,p=>SplitWard(p,kk),new(-.14f,-.7f,-.7f),new(.24f,.7f,.7f),.0215f,p=>{float q=new Vector2(p.Y,p.Z).Length();return new(q<.1f?.8f:0,q>.54f||q<.17f?1:0,0);}),glass,.06f,1.36f,t=>{float l=MathF.Max(0,t-split);var b=Stand((far+fh*.42f).Normalized(),SZ);return Put(guard+b.Y*(kk*(1.7f*l))+far*(-.3f*l)+fh*(.8f*l)+SZ*(1.5f*l-3.4f*l*l),b*new Basis(SX,-kk*5.5f*l)*new Basis(SY,2.4f*l),1.12f);},.14f,.24f,(q,t)=>q.SetShaderParameter("ember",.5f+1.2f*Near(MathF.Abs(t-split),.12f)));}
            Pop(f.Light("Ward splits",guard+face*.4f,3.2f,pale,Surface.Starburst,1),split-.01f,.16f);Slivers(f,guard+face*.2f,SZ,1.2f,8,gold,split,.11f);
        }
        HcBurst(c,HcWorld(m),hit,4.9f,12);Pop(f.Light("Snout lands",on+face*.7f,4.3f,pale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.3f,(-far+SZ).Normalized(),1.6f,9,gold,hit,.12f);Heave(c,m,hit,.42f,-far,.34f,.1f,.8f);HcLamp(f.Hub("Shade lamp",rest+fh*1.5f+SZ*1.5f-far*.5f),c,new Color("fff0cc"),4.5f,1.5f,.05f,1.7f);HcLamp(f.Hub("Snout lamp",chest+far*.5f+fh*.5f),c,gold,5,1.8f,hit-.02f,1.6f);
        return 0;
    }

    // ── Triple Barb · the goat's head seed ───────────────────────────────────
    static float GoatSeed(Vector3 p)
    {
        // Three great thorns lie in the XZ plane. It tumbles about Y.
        float d=Egg(p,default,new(.36f,.3f,.36f))+.02f*MathF.Sin(p.X*17)*MathF.Sin(p.Z*17)*MathF.Cos(p.Y*14);
        for(int j=0;j<3;j++){float a=j*2.0944f;var o=new Vector3(MathF.Cos(a),0,MathF.Sin(a));var w=new Vector3(-o.Z,0,o.X);d=Join(d,Chain(p,.05f,(o*.2f,.23f),(o*.55f+w*.04f,.15f),(o*.9f+w*.045f,.075f),(o*1.24f,.006f)),.07f);
            var b=(o+w*1.1f).Normalized();d=Join(d,Rod(p,b*.26f,b*.62f,.1f,.006f),.04f);foreach(int k in new[]{-1,1})d=Join(d,Rod(p,o*.2f+SY*(.16f*k),o*.34f+SY*(.46f*k),.09f,.006f),.04f);}
        return d;
    }
    float TripleBarb(Casting c)
    {
        c.Beats(.52f,.88f,1.54f,2.3f);
        const float one=.96f,two=1.2f,three=1.46f,size=1.12f;
        var f=WakeRoom(c,2.48f);var s=RazorStudy!;bool weak=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color fire=new("ff5a22"),pale=new("ffe2b0"),deep=new("4a120a");
        var skin=Razor(new("a8763c"),new("e8cf98"),fire,.4f,.12f,.02f,1.6f);var spot=chest+fh*.3f;
        // One point for each hit. It rocks back off the first, over the top off the second, and comes down on the third.
        Vector3 Off(float a,float b)=>(far*a+SZ*b).Normalized();var o0=Off(.95f,.2f);var o1=Off(.3f,.95f);var o2=Off(.78f,.6f);float reach=1.0f*size;
        Vector3 At(float t){if(t<.62f){float u=Ease(t,.05f,.6f);return (foot+fh*.3f)with{Z=.62f}+far*(3.0f-.75f*u)+SZ*(.5f*MathF.Abs(MathF.Sin(u*6.3f))*(1-u));}
            if(t<three)return Track(t,(.62f,(foot+fh*.3f+far*2.25f)with{Z=.62f},foot,1),(one,spot+o0*reach,spot+far*2.1f+SZ*.9f,1.6f),(1.0f,spot+o0*(reach+.02f),spot+o0*reach,1),(1.1f,spot+o1*(reach+.75f),spot+far*1.9f+SZ*.6f,.7f),(two,spot+o1*reach,spot+o1*(reach+.5f),1.5f),(1.24f,spot+o1*(reach+.02f),spot+o1*reach,1),(1.35f,spot+o2*(reach+1.25f),spot+o1*(reach+1.1f),.7f),(three,spot+o2*reach,spot+o2*(reach+.7f),1.7f));
            float v=Math.Clamp((t-1.62f)/.34f,0,1);var fallen=(foot+far*1.75f+fh*.45f)with{Z=.5f};return (spot+o2*(reach-.06f)).Lerp(fallen,v)+SZ*(.35f*Crest(v))-SZ*(.05f*Ease(t,1.96f,2.0f));}
        // Turns so that a fresh point is leading every time.
        float Ang(Vector3 o)=>MathF.Atan2(-o.Z,-o.Dot(far));float a0=Ang(o0),a1=Ang(o1)-2*2.0944f,a2=Ang(o2)-2.0944f;while(a1<a0+2.4f)a1+=MathF.Tau;while(a2<a1+4.2f)a2+=MathF.Tau;
        float Roll(float t){if(t<one)return a0-7.5f*(1-MathF.Pow(Ease(t,0,one)*.35f+t/one*.65f,1.2f));if(t<1.0f)return a0;if(t<two)return Mathf.Lerp(a0,a1,Ease(t,1.0f,two-.02f));if(t<1.24f)return a1;if(t<three)return Mathf.Lerp(a1,a2,Ease(t,1.24f,three-.02f));return a2+.07f*MathF.Sin((t-three)*44)*MathF.Exp(-9*(t-three))+1.5f*Ease(t,1.62f,1.96f);}
        Transform3D Pose(float t){var y=SZ.Cross(far).Normalized();return Put(At(t),new Basis(far,y,SZ)*new Basis(SY,-Roll(t)),size*(1+(weak?.14f:0)*Ease(t,1.26f,1.38f)));}
        Flesh(f,null,"Goat's head seed",()=>Of("goat seed",GoatSeed,new(-.98f,-.5f,-1.26f),new(1.28f,.5f,1.26f),.0275f,p=>{float q=new Vector2(p.X,p.Z).Length();float a=MathF.Atan2(p.Z,p.X);float near=MathF.Abs(a-2.0944f*MathF.Round(a/2.0944f));return new(q>.92f?.85f:q is >.36f and <.42f&&near<.7f?.7f:0,q>.62f&&near<.4f||MathF.Abs(p.Y)>.3f?1:0,0);}),skin,.05f,2.3f,Pose,.18f,.32f,(q,t)=>q.SetShaderParameter("ember",.4f+(weak?2.0f:.5f)*Ease(t,1.26f,three)*(1-Ease(t,1.6f,1.8f))));
        for(int j=0;j<3;j++){float a=.1f+.19f*j;var g=At(a)with{Z=.03f};TurfKick(f,g,a,5,.6f);GraveDust(f,g,a,.4f,fire);}
        foreach(var (p0,p1,k) in new[]{(.64f,one,0),(1.02f,two,2),(1.26f,three,1)}){float a=k*2.0944f,from=p0,to=p1;InkStroke(f,"Barb sweep",t=>Pose(t)*new Vector3(1.15f*MathF.Cos(a),0,1.15f*MathF.Sin(a)),t=>(Math.Clamp(t-.11f,from,to-.004f),Math.Clamp(t,from+.004f,to)),face,SZ,.08f,.2f,from,to+.2f,(pale,fire,deep));}
        foreach(var (at,o,big) in new[]{(one,o0,3.4f),(two,o1,3.6f),(three,o2,weak?5.2f:4.0f)}){bool last=at==three;HcBurst(c,HcWorld(m),at,big,last?12:8);Pop(f.Light("Barb goes in",spot+face*.5f,big*.88f,pale,Surface.Starburst,1),at-.01f,.17f);Slivers(f,spot+face*.1f,-o,1.3f,last&&weak?14:7,fire,at,.11f);var w=(-o with{Z=0}).Normalized();Stagger(c,m,at,w,last?.36f:.13f,last?.3f:.16f,last?.7f:.22f);
            HcGrow(Lit(f.Limb("Puncture",spot-o*.3f,spot+o*.14f,.13f,fire,Surface.Plain,kind:Shape.Cone),.9f),at,.04f,at+.34f);}
        // A guard already weak in the arm is where the third one was meant to go.
        if(weak){Pop(f.Light("Barb finds weakness",crown+SZ*1.1f+face*.3f,2.6f,fire,Surface.Starburst,1),three,.2f);HcGrow(f.Floor("Third barb",foot+SZ*.06f,3.6f,fire.Darkened(.4f),Surface.Fracture,1),three,.08f,2.2f,.4f);for(int j=0;j<9;j++){var o=x.Rotated(face,j*.698f+.2f);var sp=Lit(f.Limb("Burst thorn",spot,spot+o*.42f,.13f,j%2==0?fire:pale,Surface.Plain,kind:Shape.Cone),.6f);Arc(sp,spot+o*.4f,(foot+o*(1.3f+.12f*(j%4)))with{Z=.05f},.6f,8);Brief(sp,three+.004f*j,.5f);}}
        HcLamp(f.Hub("Barb lamp",spot+fh*.4f),c,fire,5,2.2f,one-.02f,2.0f);GraveDust(f,(foot+far*1.75f+fh*.45f)with{Z=.02f},1.95f,.7f,fire);
        return 0;
    }

    // ── Scout Ahead · the hedgehog ───────────────────────────────────────────
    static Vector3 Prick(int j,int n){float z=1-2*(j+.5f)/n,r=MathF.Sqrt(1-z*z),a=j*2.39996f;return new(r*MathF.Cos(a),r*MathF.Sin(a),z);}
    static float HogBody(Vector3 p)
    {
        // It looks along +X. The belly is at Z .1.
        float d=Egg(p,new(-.06f,0,.44f),new(.56f,.4f,.36f));float coat=d;
        if(d<.4f)for(int j=0;j<92;j++){var o=Prick(j,92);if(o.Z<-.12f||o.X>.72f)continue;var root=new Vector3(-.06f+.5f*o.X,.35f*o.Y,.44f+.32f*o.Z);var w=(o+new Vector3(-.75f,0,.15f)).Normalized();coat=Math.Min(coat,Rod(p,root,root+w*.36f,.05f,.005f));}
        d=Join(coat,Rod(p,new(.36f,0,.4f),new(.86f,0,.3f),.24f,.06f),.05f);d=Join(d,Egg(p,new(.9f,0,.31f),new(.06f,.055f,.05f)),.01f);
        foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.36f,.21f*k,.58f),new(.05f,.09f,.1f)),.02f);d=Join(d,Egg(p,new(.6f,.13f*k,.45f),new(.045f,.035f,.045f)),.005f);}
        return d;
    }
    static float HogBall(Vector3 p){float d=p.Length()-.44f;if(d<.42f)for(int j=0;j<84;j++){var o=Prick(j,84);d=Math.Min(d,Rod(p,o*.38f,o*.8f+new Vector3(-o.Y,o.X,0)*.08f,.058f,.005f));}return d;}
    float ScoutHedgehog(Casting c)
    {
        c.Beats(.56f,.9f,1.44f,2.3f);
        const float hit=1.2f,curl=.92f,uncurl=1.56f,size=1.32f;
        var f=WakeRoom(c,2.48f);var s=RazorStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color water=new("3aa6ec"),pale=new("dcf6ff"),deep=new("0f3352");
        var coat=Razor(new("a88a6a"),new("2f5f8c"),water,.35f,.05f);
        // Nose down, left, right, left, round the front of them. Then it knows.
        var look=(foot+far*1.75f+fh*.75f)with{Z=0};Vector3 Trail(float t)=>Track(t,(.04f,foot-d*3.1f+fh*.4f,foot,1),(.22f,foot-d*2.1f+fh*1.35f,foot-d*2.7f+fh*1.4f,1),(.38f,foot-d*.9f+fh*.75f,foot-d*1.5f+fh*.6f,1),(.54f,foot+far*.55f+fh*1.5f,foot-far*.3f+fh*1.0f,1),(.68f,look,foot+far*1.25f+fh*1.9f,1.2f))with{Z=0};
        var land=(foot+far*2.0f+fh*.5f)with{Z=0};Vector3 Away(float t)=>land+(fh*.8f-far*.35f)*(2.6f*MathF.Pow(MathF.Max(0,t-1.78f),1.4f));
        var toFoe=((foot-look)with{Z=0}).Normalized();
        Vector3 Head(float t){if(t<.68f){var w=Trail(t+.02f)-Trail(t-.02f);var h=w.LengthSquared()<1e-7f?toFoe:w.Normalized();return h.Lerp(toFoe,Ease(t,.6f,.72f)).Normalized();}if(t<uncurl)return toFoe;return toFoe.Lerp((fh*.8f-far*.35f).Normalized(),Ease(t,1.68f,1.84f)).Normalized();}
        Vector3 Ground(float t)=>t<uncurl-.05f?Trail(t):Away(t);
        Transform3D Hog(float t){bool moving=t<.66f||t>1.8f;float bob=moving?.05f*MathF.Abs(MathF.Sin(t*42)):0;float nose=t<.66f?.12f:t<curl?-.32f*Ease(t,.7f,.8f)+.05f*MathF.Sin(t*70):.25f*(1-Ease(t,uncurl,uncurl+.12f));return Put(Ground(t)+SZ*bob,Stand(Head(t),SZ)*new Basis(SZ,moving?.12f*MathF.Sin(t*42):0)*new Basis(SY,nose),size);}
        foreach(var (from,to,up,down) in new[]{(.04f,curl,.14f,.03f),(uncurl-.03f,2.36f,.04f,.34f)}){
            Flesh(f,null,"Hedgehog",()=>Of("scout hedgehog",HogBody,new(-.98f,-.68f,.04f),new(1.0f,.68f,1.12f),.0255f,p=>{bool eye=new Vector3(p.X-.6f,MathF.Abs(p.Y)-.15f,p.Z-.45f).Length()<.062f;float r=((p-new Vector3(-.06f,0,.44f))/new Vector3(.56f,.4f,.36f)).Length();return new(eye?1:r>1.6f&&p.X<.3f?.8f:0,(p.Z>.36f+.3f*MathF.Max(0,p.X)&&p.X<.3f)||r>1.06f&&p.X<.34f||p.X>.85f?1:0,0);}),coat,from,to,Hog,up,down,(q,t)=>q.SetShaderParameter("ember",.35f+.8f*Ease(t,.7f,.82f)));
            for(int j=0;j<4;j++){int jj=j;Flesh(f,null,"Hedgehog foot",()=>Of("hog foot",p=>Join(Rod(p,new(0,0,.1f),new(.02f,0,-.06f),.075f,.06f),Egg(p,new(.07f,0,-.09f),new(.12f,.07f,.045f)),.03f),new(-.12f,-.1f,-.16f),new(.22f,.1f,.2f),.0155f),coat,from,to,t=>{var h=Hog(t);float step=(t<.66f||t>1.8f)?MathF.Sin(t*42+(jj%3==0?0:MathF.PI)):0;return new(h.Basis,h*new Vector3((jj<2?.26f:-.34f)+.12f*step,jj%2==0?.24f:-.24f,.14f+.05f*MathF.Max(0,step)));},up,down);}}
        InkStroke(f,"Scout's wake",t=>Trail(t)+SZ*.14f,t=>(Math.Clamp(t-.3f,.05f,.676f),Math.Clamp(t,.054f,.68f)),SZ,SX,.13f,.4f,.05f,1.05f,(pale,water,deep));for(int j=0;j<9;j++){float a=.08f+.065f*j;var p=Trail(a);Brief(f.Floor("Scout print",p+SZ*.05f,.7f,j%2==0?water:pale,Surface.Wave,.9f),a,.34f,.3f);}
        // It has found someone.
        Brief(f.Floor("Quarry found",foot+SZ*.06f,2.9f,water,Surface.Wave,1),.74f,.36f,.3f);HcGrow(f.Floor("Quarry ring",foot+SZ*.07f,2.3f,pale,Surface.Corona,.75f),.76f,.12f,2.1f,.3f);Pop(f.Light("Nose up",look+SZ*.9f+toFoe*.8f,1.3f,pale,Surface.Spark,1),.76f,.16f);
        Vector3 Ball(float t){var a=look+SZ*.62f;var b=chest+far*.62f+fh*.25f+SZ*.12f;if(t<hit)return Track(t,(curl-.04f,a,a,1),(.98f,a-SZ*.12f,a,1),(hit,b,crown+far*1.5f+SZ*2.3f,1.25f));return Track(t,(hit,b,b,1),(1.42f,land+SZ*.6f,crown+far*1.6f+SZ*.6f,1.1f),(1.5f,land+far*.12f+SZ*.6f,land+far*.08f+SZ*.95f,1),(1.7f,land+far*.12f+SZ*.6f,land+SZ*.6f,1));}
        Flesh(f,null,"Curled hedgehog",()=>Of("curled hedgehog",HogBall,new(-.84f,-.84f,-.84f),new(.84f,.84f,.84f),.0265f,p=>{float r=p.Length();return new(r>.68f?.9f:0,1,0);}),coat,curl-.03f,uncurl+.02f,t=>Put(Ball(t),new Basis(face,-(far.Dot(x)>0?-1:1)*(t<hit?30*MathF.Max(0,t-.98f):30*(hit-.98f)-16*(t-hit)))*Stand(x,SZ),size*(.9f+.16f*Ease(t,.98f,1.1f)-.1f*Ease(t,1.3f,1.5f))),.05f,.05f,(q,t)=>q.SetShaderParameter("ember",.5f+1.0f*Ease(t,1.0f,hit)*(1-Ease(t,1.24f,1.4f))));
        InkStroke(f,"Hedgehog's arc",Ball,t=>(Math.Clamp(t-.13f,.98f,hit-.004f),Math.Clamp(t,.984f,hit)),face,SZ,.12f,.25f,.98f,hit+.2f,(pale,water,deep));
        HcBurst(c,HcWorld(m),hit,4.8f,11);Pop(f.Light("Hedgehog lands",chest+far*.2f+face*.7f,4.2f,pale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.4f,-far,1.5f,10,water,hit,.11f);Stagger(c,m,hit,-far,.36f,.28f,.85f);HcLamp(f.Hub("Scout lamp",chest+far*.6f+fh*.5f),c,water,5,2,hit-.02f,1.9f);TurfKick(f,land,1.42f,8,.8f);
        for(int j=0;j<9;j++){var o=x.Rotated(face,j*.698f);var q=Lit(f.Limb("Shed prickle",chest+face*.3f,chest+face*.3f+o*.36f,.08f,j%2==0?pale:water,Surface.Plain,kind:Shape.Cone),.5f);Arc(q,chest+o*.4f+face*.3f,(foot+o*(1.0f+.1f*j))with{Z=.05f},.6f,8);Brief(q,hit+.005f*j,.5f);}
        return 0;
    }

    // ── Pinning Quill · the briar bow ────────────────────────────────────────
    static float BriarBowForm(Vector3 p)
    {
        // It shoots along +X. The limbs run up and down Z.
        float d=Rod(p,new(0,0,-.2f),new(0,0,.2f),.1f,.1f);foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(0,0,.12f*k),.1f),(new(.1f,0,.42f*k),.095f),(new(.02f,0,.78f*k),.078f),(new(-.24f,0,1.08f*k),.055f),(new(-.26f,0,1.32f*k),.035f),(new(-.1f,0,1.46f*k),.006f)),.03f);d=Join(d,Chain(p,.02f,(new(.04f,.09f,.16f*k),.045f),(new(.18f,-.08f,.46f*k),.04f),(new(.06f,.1f,.8f*k),.03f),(new(-.18f,-.05f,1.02f*k),.012f)),.02f);
            for(int j=0;j<6;j++){float z=.28f+.16f*j;float cx=j<3?.1f:.1f-.1f*(j-2);d=Join(d,Rod(p,new(cx,0,z*k),new(cx+.24f,.05f*(j%2*2-1),(z+.12f)*k),.05f,.005f),.02f);}}
        for(int j=0;j<5;j++)d=Join(d,Hoop(p,new(0,0,-.14f+.07f*j),SZ,.095f,.026f),.01f);return d;
    }
    static float PinNeedle(Vector3 p)
    {
        // The point is at +X and the eye behind.
        float d=Chain(p,.03f,(new(-.72f,0,0),.07f),(new(-.1f,0,0),.075f),(new(.5f,0,0),.055f),(new(1.05f,0,0),.004f));d=Join(d,Egg(p,new(-.86f,0,0),new(.24f,.055f,.13f)),.04f);d=Bite(d,Egg(p,new(-.88f,0,0),new(.14f,.2f,.06f)),.01f);for(int j=0;j<4;j++)d=Join(d,Hoop(p,new(-.5f+.09f*j,0,0),SX,.07f,.022f),.01f);return d;
    }
    static float SnagCloak(Vector3 p,int k)
    {
        // It hangs from Z 0 down to -1.5, with a torn hem.
        float u=Math.Clamp(-p.Z/1.5f,0,1);float half=.24f+.4f*u;float fold=.075f*u*MathF.Sin(p.Y*13+k*2.1f)+.09f*u*MathF.Sin(p.Z*5+k*2.1f);float hem=-1.3f-.18f*MathF.Abs(Frac(p.Y*2.6f+.5f)*2-1);return MathF.Max(MathF.Abs(p.X-fold)-.026f,MathF.Max(MathF.Abs(p.Y)-half,MathF.Max(p.Z,hem-p.Z)))*.65f;
    }
    static float NailedCloak(Vector3 p)
    {
        // Pulled to one point. Every fold runs to the nail, and the loose corners lift.
        float u=Math.Clamp(-p.Z/1.5f,0,1);float half=.05f+.34f*MathF.Pow(1-u,1.1f);float a=p.Y/(half+.02f);float fold=.07f*MathF.Pow(1-u,.6f)*MathF.Sin(a*7.5f)-.16f*Crest(u);return MathF.Max(MathF.Abs(p.X-fold)-.026f,MathF.Max(MathF.Abs(p.Y)-half-.04f*MathF.Abs(MathF.Sin(p.Z*11)),MathF.Max(p.Z,-1.5f-p.Z)))*.55f;
    }
    float PinningQuill(Casting c)
    {
        c.Beats(.54f,.98f,1.46f,2.3f);
        const float loose=1.09f,hit=1.2f,pin=1.25f;
        var f=WakeRoom(c,2.48f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color wind=new("6cf08c"),pale=new("ecffe6"),deep=new("14482a");
        var cane=Razor(RazorBriar,new("dcc48a"),wind,.35f,.15f);var bone=Razor(new("dccfa6"),new("4a9a52"),wind,.4f,.1f);var wool=Razor(new("5c9a4c"),new("d8c070"),wind,.12f,.3f,.004f);
        // It grows out of the bank, bends itself, and takes its time.
        var hold=chest+far*2.0f+SZ*.85f+fh*.25f;var nail=(foot-far*.35f+fh*1.02f)with{Z=.06f};var through=chest+fh*.42f-SZ*.05f;var aim=(through-hold).Normalized();const float size=1.08f;
        float Draw(float t)=>t<loose?Ease(t,.46f,.96f):0;float Buzz(float t)=>t<loose?0:.09f*MathF.Sin((t-loose)*95)*MathF.Exp(-9*(t-loose));
        Vector3 At(float t)=>hold+SZ*(-1.5f*(1-Ease(t,.04f,.36f))+.02f*MathF.Sin(t*30)*Draw(t))-aim*(.12f*Near(MathF.Abs(t-loose-.05f),.08f));Basis Set(float t)=>Stand(aim.Lerp((aim+SZ*.5f).Normalized(),1-Ease(t,.3f,.7f)).Normalized(),SZ);
        Transform3D Bow(float t){float w=Draw(t)+Buzz(t);return new(Set(t)*Basis.FromScale(new Vector3(1+.9f*w,1,1-.12f*w)*size),At(t));}
        Flesh(f,null,"Briar bow",()=>Of("briar bow",BriarBowForm,new(-.36f,-.18f,-1.5f),new(.44f,.18f,1.5f),.0205f,p=>new(MathF.Abs(p.Z)<.19f&&MathF.Abs(MathF.Sin(p.Z*45))<.3f?.6f:p.X>.27f?.8f:0,p.X>.2f||MathF.Abs(p.Z)>1.3f?1:0,0)),cane,.04f,1.9f,Bow,.2f,.32f);
        Vector3 Nock(float t)=>At(t)+Set(t).X*(-.27f*size-.72f*Draw(t)+Buzz(t));
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Briar string",()=>Of("briar string",p=>Rod(p,default,SX,.022f,.022f),new(-.03f,-.03f,-.03f),new(1.03f,.03f,.03f),.0125f,p=>new(.6f,1,0)),cane,.1f,1.9f,t=>{var a=Bow(t)*new Vector3(-.25f,0,1.3f*kk);var b=Nock(t);var w=b-a;float l=w.Length();return new(Stand(w/l,face)*Basis.FromScale(new Vector3(l,1,1)),a);},.16f,.32f);}
        TurfKick(f,hold with{Z=.03f},.06f,8,.8f);
        Vector3 Go(float t){if(t<hit)return (hold-aim*.1f).Lerp(through,Math.Clamp((t-loose)/(hit-loose),0,1));return through.Lerp(nail,Math.Clamp((t-hit)/(pin-hit),0,1));}var down=(-SZ+far*.42f-fh*.3f).Normalized();
        Transform3D Needle(float t){if(t<loose)return Put(Nock(t)+Set(t).X*.86f,Set(t),1);var w=t<hit?aim:aim.Lerp(down,Ease(t,hit,pin)).Normalized();if(t>pin)w=(w+x*(.12f*MathF.Sin((t-pin)*60)*MathF.Exp(-8*(t-pin)))).Normalized();return Put(Go(t)-w*(t<hit?.6f:.62f),Stand(w,face),1.02f);}
        Flesh(f,null,"Pinning needle",()=>Of("pin needle",PinNeedle,new(-1.12f,-.12f,-.17f),new(1.07f,.12f,.17f),.0155f,p=>new(p.X>.62f?.8f:MathF.Abs(p.X+.36f)<.19f&&MathF.Abs(MathF.Sin((p.X+.5f)*35))<.5f?.6f:0,p.X is <-.2f and >-.56f?1:0,0)),bone,.3f,2.34f,Needle,.14f,.3f,(q,t)=>q.SetShaderParameter("ember",.4f+.9f*Ease(t,.6f,loose)*(1-Ease(t,1.4f,1.7f))));
        // Its thread is still going through the cloth when it stops.
        InkStroke(f,"Needle's thread",t=>{var h=Needle(t);return h*new Vector3(-.9f,0,0)+SZ*(.05f*MathF.Sin(t*60));},t=>(Math.Clamp(t-.16f,loose,pin-.004f),Math.Clamp(t,loose+.004f,pin)),face,SZ,.06f,.3f,loose,pin+.4f,(pale,wind,deep));
        // The cloak it nails.
        Vector3 Neck(float t)=>(chest+SZ*.4f-fh*.2f+far*.14f).Lerp(chest+SZ*.2f+fh*.2f-far*.12f,Ease(t,hit,pin+.03f));
        for(int j=0;j<3;j++){int jj=j;Flesh(f,null,"Snagged cloak",()=>Of("snag cloak "+jj,p=>SnagCloak(p,jj),new(-.22f,-.68f,-1.5f),new(.22f,.68f,.03f),.0205f,p=>new(0,p.Z<-1.14f||MathF.Abs(p.Y)>.19f-.38f*p.Z/1.5f?1:0,0)),wool,.08f,hit+.012f,t=>{int now=(int)(t*10)%3;var h=(far*(.86f+.08f*MathF.Sin(t*9))-SZ*.62f-fh*.1f).Normalized();var w=(fh+SZ*.3f);w=(w-h*w.Dot(h)).Normalized();return new(Stand(w,-h)*Basis.FromScale(Vector3.One*(now==jj?.94f:.001f)),Neck(t));},.16f,.01f);}
        Flesh(f,null,"Nailed cloak",()=>Of("nailed cloak",NailedCloak,new(-.3f,-.46f,-1.52f),new(.16f,.46f,.03f),.0195f,p=>new(0,MathF.Abs(p.Y)>.24f*(1-Math.Clamp(-p.Z/1.5f,0,1))+.02f?1:0,0)),wool,hit,2.34f,t=>{var a=Neck(t);var h=nail+SZ*.12f-a;float l=h.Length();h/=l;var w=(fh-far*.35f);w=(w-h*w.Dot(h)).Normalized();return new(Stand(w,-h)*new Basis(SZ,.05f*MathF.Sin(t*30)*MathF.Exp(-3*(t-hit)))*Basis.FromScale(new Vector3(1,1,l/1.5f*Ease(t,hit-.04f,pin))),a);},.01f,.3f);
        HcBurst(c,HcWorld(m),hit,4.6f,10);Pop(f.Light("Needle goes through",through+face*.6f,3.9f,pale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,through+face*.2f,aim,1.5f,9,wind,hit,.11f);Pop(f.Light("Hem nailed",nail+SZ*.2f+face*.3f,2.2f,wind,Surface.Starburst,1),pin-.005f,.16f);TurfKick(f,nail,pin,8,.7f);HcGrow(f.Floor("Pin crack",nail with{Z=.05f},1.9f,SodDark,Surface.Fracture,1),pin,.06f,2.3f,.3f);
        // Down it goes, and it cannot get up again in time.
        Stagger(c,m,hit,((nail-foot)with{Z=0}).Normalized(),.42f,.5f,1.15f);HcLamp(f.Hub("Pin lamp",through+fh*.4f),c,wind,5,2,hit-.02f,1.9f);
        for(int j=0;j<7;j++){var o=x.Rotated(face,j*.9f);var bit=LeafBit(f,"Briar leaf",hold,o,.14f,.3f,j%2==0?new Color("7ab04a"):new Color("c8c060"),Surface.Leaf);Arc(bit,hold+face*.2f,(hold+o*.9f)with{Z=.05f},.3f,8);bit.SwingDegrees=200;Brief(bit,loose+.01f*j,.6f);}
        return 0;
    }

    // ── Prickly Hide · the prickly pear ──────────────────────────────────────
    static float PearPad(Vector3 p)
    {
        // A flat pad that stands on Z 0 and looks along X. The spines sit in clusters.
        float swell=.26f+.17f*Math.Clamp(p.Z/.5f,0,1);float d=MathF.Min(Egg(p,new(0,0,.54f),new(.13f,.42f,.5f)),1e6f);d=Join(d,Egg(p,new(0,0,.14f),new(.1f,swell*.6f,.2f)),.08f);if(d>.35f)return d;
        for(int r=0;r<4;r++)for(int j=0;j<4;j++){float z=.24f+.2f*r,y=(j-1.5f)*.2f+(r%2==0?0:.1f);if(new Vector2(y/.36f,(z-.54f)/.44f).Length()>1)continue;foreach(int k in new[]{-1,1}){var q=new Vector3(.1f*k,y,z);d=Join(d,Egg(p,q,new(.035f,.035f,.035f)),.01f);d=Math.Min(d,Rod(p,q,q+new Vector3(.24f*k,.05f*(j%2*2-1),.09f),.016f,.004f));d=Math.Min(d,Rod(p,q,q+new Vector3(.18f*k,-.08f*(j%2*2-1),-.05f),.014f,.004f));}}
        for(int j=0;j<13;j++){float a=-.6f+j*.361f;var o=new Vector3(0,MathF.Cos(a),MathF.Sin(a));var q=new Vector3(0,.41f*o.Y,.54f+.49f*o.Z);d=Math.Min(d,Rod(p,q-o*.05f,q+o*.27f,.03f,.004f));}
        return d;
    }
    static ArrayMesh PadMesh()=>Of("pear pad",PearPad,new(-.38f,-.74f,-.08f),new(.38f,.74f,1.34f),.0205f,p=>{float e=new Vector2(p.Y/.42f,(p.Z-.54f)/.5f).Length();bool spine=MathF.Abs(p.X)>.135f||e>1.04f&&p.Z>.2f;return new(spine?.7f:0,spine?1:0,p.Z<.12f?.6f:spine?0:.45f*Ease(e,.78f,1.0f));});
    static float PearFlower(Vector3 p){float d=Egg(p,new(0,0,.1f),new(.12f,.12f,.16f));for(int j=0;j<9;j++){float a=j*.698f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);d=Join(d,Rod(p,o*.08f+SZ*.2f,o*.27f+SZ*(.38f+.05f*(j%2)),.075f,.045f),.02f);}return Join(d,Egg(p,new(0,0,.32f),new(.07f,.07f,.1f)),.01f);}
    float PricklyPear(Casting c)
    {
        c.Beats(.66f,1.3f,1.86f,2.62f);
        const float blow=.5f,fling=1.3f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=RazorStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);var hurt=HcChest(c,c.Who.Id);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=((foot-home)with{Z=0}).Normalized();var side=SZ.Cross(d);var fh=(face with{Z=0}).Normalized();Color gold=new("ffd048"),pale=new("fff8dc"),foe=new("ff6a4a");
        var plain=f.Hub("Plain hand",default);HcSpan(plain,.01f,2.7f,0);plain.Animate=(_,_)=>{if(Infused)Discharge();};
        var pad=Razor(new("5c8a48"),new("f0d890"),gold,.4f,.1f,.014f,1.6f);var bloom=Razor(new("f2b83a"),new("e0607a"),gold,.5f,.2f,.01f);
        // The blow lands on him first.
        InkStroke(f,"Foe's blow",t=>{float u=Math.Clamp((t-.24f)/(blow-.24f),0,1);return chest.Lerp(hurt,u)+SZ*(.9f*Crest(u));},t=>(Math.Clamp(t-.12f,.24f,blow-.004f),Math.Clamp(t,.244f,blow)),face,SZ,.1f,.2f,.24f,blow+.16f,(new Color("ffd8c0"),foe,new Color("5a140c")));HcBurst(c,HcWorld(c.Who.Id),blow,3.0f,7);Pop(f.Light("He is hit",hurt+face*.6f,2.8f,foe,Surface.Starburst,1),blow-.01f,.18f);Stagger(c,c.Who.Id,blow,-d,.24f,.2f,.6f);
        // Where the blood or the temper falls, something comes up pad by pad.
        var root=(home+d*1.45f+fh*.15f)with{Z=0};var up0=Stand((fh*.8f+d*.55f).Normalized(),SZ);const float size=1.12f;
        float Whip(float t)=>-.42f*Ease(t,1.06f,1.24f)+1.0f*Ease(t,1.24f,fling+.02f)-.58f*Ease(t,1.4f,1.7f)+.05f*MathF.Sin(t*22)*Ease(t,.7f,.8f)*MathF.Exp(-2*MathF.Max(0,t-1.4f));
        Basis Bend(float t,float part)=>new Basis(side,Whip(t)*part);
        (Vector3 At,float Lean,float Size,float When,int On)[] plan={(default,0,1.18f,.6f,-1),(new(0,-.24f,1.0f),-.5f,.92f,.72f,0),(new(0,.24f,.98f),.55f,1.0f,.8f,0),(new(0,-.02f,1.02f),-.12f,.86f,.9f,1),(new(0,.06f,1.04f),.05f,1.02f,.98f,2)};
        Transform3D Pad(int j,float t){var q=plan[j];float grow=Ease(t,q.When,q.When+.16f)*(1+.18f*MathF.Sin(Math.Clamp((t-q.When)/.3f,0,1)*MathF.PI));var bend=Bend(t,.38f);if(q.On<0)return Put(root,bend*up0,q.Size*size*grow+.001f);var h=Pad(q.On,t);var b=h.Basis.Orthonormalized();return Put(h.Origin+b*(q.At*(plan[q.On].Size*size*Ease(t,plan[q.On].When,plan[q.On].When+.16f)*.94f)),bend*b*new Basis(SX,-q.Lean),q.Size*size*grow+.001f);}
        for(int j=0;j<4;j++){int jj=j;Flesh(f,null,"Pear pad",PadMesh,pad,plan[j].When-.02f,2.36f-.05f*j,t=>Pad(jj,t),.04f,.34f,(q,t)=>q.SetShaderParameter("ember",.25f+.7f*Near(MathF.Abs(t-fling),.2f)));}
        // The top one goes.
        var goal=chest-d*.32f+face*.25f-SZ*.1f;Vector3 from=default;bool set=false;Transform3D Thrown(float t){if(t<fling)return Pad(4,t);if(!set){from=Pad(4,fling)*new Vector3(0,0,.5f);set=true;}float u=MathF.Min(1,(t-fling)/(hit-fling));var mid=from.Lerp(goal,u)+SZ*(1.25f*Crest(u));var last=Stand((fh*.9f-d*.45f).Normalized(),(SZ*.85f+x*.5f).Normalized());var b=u<1?new Basis(face,-(d.Dot(x)>0?1:-1)*13*(1-u))*last:new Basis(face,.1f*MathF.Sin((t-hit)*40)*MathF.Exp(-9*(t-hit)))*last;float big=plan[4].Size*size*Mathf.Lerp(1,.88f,u);return Put(mid-b.Z*(.5f*big)-SZ*(.35f*Ease(t,2.2f,2.5f)),b,big);}
        Flesh(f,null,"Flung pad",PadMesh,pad,plan[4].When-.02f,2.52f,Thrown,.04f,.3f,(q,t)=>q.SetShaderParameter("ember",.25f+.9f*Ease(t,1.2f,hit)*(1-Ease(t,1.7f,2.0f))));
        Flesh(f,null,"Pear flower",()=>Of("pear flower",PearFlower,new(-.38f,-.38f,-.08f),new(.38f,.38f,.52f),.0165f,p=>new(new Vector2(p.X,p.Y).Length()<.09f&&p.Z>.28f?.9f:0,p.Z<.24f?1:0,0)),bloom,1.02f,2.52f,t=>{var h=Thrown(t);return Put(h*new Vector3(0,0,1.0f),h.Basis.Orthonormalized(),1.25f*Ease(t,1.02f,1.18f)+.001f);},.04f,.3f);
        InkStroke(f,"Pad's road",t=>Thrown(t)*new Vector3(0,0,.5f),t=>(Math.Clamp(t-.13f,fling+.004f,hit-.004f),Math.Clamp(t,fling+.008f,hit)),face,SZ,.12f,.25f,fling,hit+.2f,(pale,gold,new Color("6a4a10")));
        TurfKick(f,root,.6f,12,1.0f);GraveDust(f,root,.62f,.9f,gold);HcGrow(f.Floor("Pear ground",root+SZ*.05f,2.6f,RazorDirt,Surface.Fracture,1),.58f,.12f,2.3f,.4f);for(int j=1;j<5;j++)Pop(f.Light("Pad opens",Pad(j,plan[j].When+.2f)*new Vector3(0,0,.5f)+face*.4f,1.0f,pale,Surface.Spark,.9f),plan[j].When,.16f);HcLamp(f.Hub("Pear lamp",root+SZ*1.6f+fh*1.2f),c,gold,5,.35f,.7f,2.2f);
        HcBurst(c,HcWorld(m),hit,4.6f,11);Pop(f.Light("Pad lands",goal+face*.7f,4.0f,pale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,goal+face*.3f,d,1.5f,10,gold,hit,.11f);Stagger(c,m,hit,d,.36f,.26f,.9f);HcLamp(f.Hub("Pad lamp",chest+fh*.9f),c,gold,5,1.4f,hit-.02f,2.3f);
        for(int j=0;j<10;j++){var o=x.Rotated(face,j*.628f);var sp=f.Limb("Pear spine",goal+o*.2f,goal+o*.52f,.055f,j%2==0?new Color("f0d890"):gold,Surface.Ivory,kind:Shape.Cone);Arc(sp,goal+o*.35f,(foot+o*(1.1f+.12f*(j%4)))with{Z=.05f},.5f,8);Brief(sp,hit+.005f*j,.5f);}
        return 0;
    }

    // ── Barbed Tip · the opening thorn ───────────────────────────────────────
    static float BlackThorn(Vector3 p)
    {
        // The point is at +X. Four slots behind the point hold what comes out later.
        float a=MathF.Atan2(p.Z,p.Y);float d=Chain(p,.05f,(new(-1.35f,0,.16f),.035f),(new(-.8f,0,.04f),.085f),(new(-.1f,0,0),.115f),(new(.5f,0,0),.15f),(new(.78f,0,0),.12f),(new(1.3f,0,0),.005f))+.007f*MathF.Cos(a*4+p.X*3.2f);d=Join(d,Hoop(p,new(.42f,0,0),SX,.15f,.045f),.02f);d=Join(d,Hoop(p,new(-.72f,0,.03f),SX,.09f,.03f),.02f);for(int j=0;j<5;j++){float b=j*2.4f;d=Join(d,Rod(p,new(-1.0f+.2f*j,0,.05f),new(-1.16f+.2f*j,.17f*MathF.Cos(b),.05f+.17f*MathF.Sin(b)),.035f,.005f),.02f);}return d;
    }
    static float BackBarb(Vector3 p)=>Join(Chain(p,.03f,(default,.07f),(new(-.3f,0,.05f),.07f),(new(-.62f,0,.04f),.045f),(new(-.86f,0,-.1f),.005f)),MathF.Max(MathF.Abs(p.Y)-.02f,MathF.Max(MathF.Abs(p.Z+.02f)-.07f,MathF.Abs(p.X+.36f)-.3f)),.03f);
    float OpeningThorn(Casting c)
    {
        c.Beats(.56f,.96f,1.7f,2.3f);
        const float hit=1.2f,flare=1.4f,rip=1.6f;
        var f=WakeRoom(c,2.48f);var s=RazorStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color violet=new("a04dff"),pale=new("efdcff"),night=new("22103a");
        var thorn=Razor(new("46325c"),new("b890e0"),violet,.7f,.05f,.03f,1.4f);const float size=1.05f;
        // In like a needle. Out like an umbrella in the wrong wind.
        var aim=(-far*.76f-SZ*.6f-fh*.1f).Normalized();var spot=chest+fh*.34f+SZ*.06f;var seat=spot-aim*(.62f*size);
        float Out(float t)=>1.15f*(t<.98f?1:1-MathF.Pow(Math.Clamp((t-.98f)/(hit-.98f),0,1),1.8f))+.32f*Ease(t,.7f,.96f)*(1-Ease(t,1.0f,1.1f))+.34f*Ease(t,flare,rip-.03f)+1.15f*Ease(t,rip-.02f,rip+.16f);
        Vector3 At(float t)=>seat-aim*Out(t)+SZ*(.03f*MathF.Sin(t*7)-.7f*(1-Ease(t,.04f,.36f))+.12f*Ease(t,rip,1.8f));float Roll(float t)=>.4f+2.2f*Ease(t,.1f,.98f)+1.0f*Ease(t,flare,rip);
        Transform3D Pose(float t){var w=aim;if(t>hit&&t<flare)w=(w+SZ*(.1f*MathF.Sin((t-hit)*56)*MathF.Exp(-10*(t-hit)))).Normalized();return Put(At(t),Stand(w,face)*new Basis(SX,Roll(t)),size);}
        Flesh(f,null,"Black thorn",()=>Of("black thorn",BlackThorn,new(-1.42f,-.26f,-.24f),new(1.32f,.26f,.32f),.0195f,p=>{float a=MathF.Atan2(p.Z,p.Y);return new(MathF.Abs(MathF.Sin(a*2+p.X*1.6f))<.13f&&p.X is >-.6f and <.95f?.85f:0,p.X>1.0f||MathF.Abs(p.X-.42f)<.05f?1:0,0);}),thorn,.05f,2.0f,Pose,.18f,.34f,(q,t)=>q.SetShaderParameter("ember",.5f+1.0f*Near(MathF.Abs(t-hit),.14f)+1.1f*Near(MathF.Abs(t-rip),.2f)));
        float Open(float t)=>.07f+.06f*MathF.Sin(t*20)*Ease(t,.5f,.7f)*(1-Ease(t,.9f,1.0f))+1.05f*Ease(t,flare,flare+.1f)+.35f*Near(MathF.Abs(t-rip),.08f)-.5f*Ease(t,1.8f,2.0f);
        for(int j=0;j<4;j++){int jj=j;Flesh(f,null,"Back barb",()=>Of("back barb",BackBarb,new(-.9f,-.09f,-.13f),new(.09f,.09f,.14f),.0135f,p=>new(p.X<-.66f?.9f:0,p.X<-.6f?1:0,0)),thorn,.05f,2.0f,t=>{var h=Pose(t);return new(h.Basis*new Basis(SX,jj*MathF.PI/2+.78f)*new Basis(SY,Open(t))*Basis.FromScale(Vector3.One*1.15f),h*(new Vector3(.62f,0,0)+new Basis(SX,jj*MathF.PI/2+.78f)*new Vector3(0,0,.13f)));},.18f,.34f,(q,t)=>q.SetShaderParameter("ember",.5f+1.6f*Near(MathF.Abs(t-flare-.05f),.2f)));}
        InkStroke(f,"Thorn's road",t=>Pose(t)*new Vector3(1.2f,0,0),t=>(Math.Clamp(t-.1f,.98f,hit-.004f),Math.Clamp(t,.984f,hit)),face,SZ,.09f,.2f,.98f,hit+.18f,(pale,violet,night));
        HcBurst(c,HcWorld(m),hit,4.4f,9);Pop(f.Light("Thorn goes in",spot+face*.5f,3.7f,pale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,spot+face*.1f,aim,1.4f,8,violet,hit,.11f);Stagger(c,m,hit,-far,.22f,.2f,.19f);
        Pop(f.Light("Barbs open",spot+face*.6f,2.3f,violet,Surface.Starburst,.9f),flare+.03f,.16f);Stagger(c,m,flare+.02f,(far+fh*.2f).Normalized(),.5f,.3f,.9f);
        // What comes out on the barbs is the voice.
        var mouth=crown-SZ*.25f+fh*.3f;Vector3 Cord(float u,float t){var b=Pose(t)*new Vector3(.45f,0,0);return mouth.Lerp(b,u)+SZ*(.2f*MathF.Sin(u*9-t*16)*Crest(u))-SZ*(.12f*Crest(u));}
        const float cut=1.9f;for(int j=0;j<9;j++){int jj=j;float u=(j+.6f)/9.4f,born=rip-.06f+.02f*(8-j);var hub=f.Hub("Voice bead",default);HcSpan(hub,born,2.24f,.04f);hub.Animate=(p,l)=>{float t=l+born;var at=Cord(u*Ease(t,rip-.06f,rip+.12f)+(1-Ease(t,rip-.06f,rip+.12f))*.05f,MathF.Min(t,cut));float v=MathF.Max(0,t-cut);p.Node.Position=at-SZ*(2.6f*v*v)+x*(.1f*v*(jj%2*2-1));};float h=.12f+.1f*MathF.Abs(MathF.Sin(j*1.9f+.5f));HcSpan(On(Lit(f.Limb("Voice bar",-SZ*h,SZ*h,.09f,j%2==0?pale:violet,Surface.Plain),.75f),hub),born,2.2f,.24f);}
        Pop(f.Light("Voice cut",mouth.Lerp(seat,.35f)+face*.4f,2.4f,pale,Surface.Starburst,1),cut-.01f,.16f);HcLamp(f.Hub("Thorn lamp",spot+fh*.5f),c,violet,5,2.2f,hit-.02f,2.0f);
        for(int j=0;j<7;j++){var o=x.Rotated(face,j*.9f);var chip=Lit(f.Limb("Torn splinter",spot,spot+o*.24f,.08f,j%2==0?new Color("6a5478"):violet,Surface.Plain,kind:Shape.Cone),.3f);Arc(chip,spot+o*.2f+face*.2f,(foot+o*(.8f+.1f*j))with{Z=.05f},.5f,8);Brief(chip,rip+.006f*j,.45f);}
        return 0;
    }
}
