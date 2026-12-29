using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Felhound Keeper's casts. The gear of a kennel that breeds hounds to eat magic, and the hounds themselves.
public partial class Valley
{
    public MarshalCase? FelpackStudy;
    static readonly Color FelGreen=new("9cf04a"),FelWhite=new("f2ffdc"),FelDeep=new("17380f"),KennelIron=new("6c7a78"),KennelHide=new("6e4634"),KennelBrass=new("d8a24c"),KennelBone=new("dccba0"),KennelHorn=new("6a5040");
    // Where a point on a body is now, with every shove and lean the body has taken since the cast began.
    Func<Vector3> OnBody(Casting c,int m,Vector3 p)
    {
        var body=Figures[m].GetChild<Node3D>(0);var held=body.GlobalTransform.AffineInverse()*(new Vector3(p.X,p.Z,-p.Y)+c.Centre);return ()=>W(body.GlobalTransform*held-c.Centre);
    }

    // ── Hex · the thrown horn yoke ───────────────────────────────────────────
    static float HornYoke(Vector3 p)
    {
        // It lies in the XY plane round the origin. The bone plate is behind and the horn tips meet in front.
        float bend=MathF.Atan2(p.Y,p.X);float d=1e9f;
        foreach(int k in new[]{-1,1})d=Math.Min(d,Chain(p,.05f,(new(-.46f,.12f*k,0),.12f),(new(-.24f,.42f*k,.01f),.125f),(new(.1f,.55f*k,.03f),.112f),(new(.42f,.46f*k,.08f),.086f),(new(.62f,.25f*k,.17f),.055f),(new(.68f,.06f*k,.28f),.008f)));
        d+=.016f*MathF.Sin(bend*26)*Math.Clamp((.5f-p.X)*3,0,1);
        d=Join(d,Slab(p,new(-.52f,0,.02f),new(.075f,.21f,.24f),.06f),.05f);d=Join(d,Egg(p,new(-.6f,0,.1f),new(.09f,.13f,.13f)),.04f);foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(-.68f,.055f*k,.12f),new(.04f,.034f,.04f)),.01f);d=Join(d,Hoop(p,new(-.24f,.42f*k,.01f),new Vector3(.63f,.78f*k,.02f).Normalized(),.135f,.03f),.015f);}
        return d;
    }
    float HornedYoke(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.72f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};var s=FelpackStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var horn=Court(KennelHorn,KennelBone,FelGreen,.9f,.15f,.02f,1.2f);var from=HcChest(c,c.Who.Id)+d*.7f+SZ*.2f;var neck=crown-SZ*.56f;var worn=OnBody(c,m,neck);var behind=chest+d*1.5f+far*1.25f+SZ*.7f;
        Vector3 At(float t)=>t<hit?Track(t,(.1f,from,from,1),(.5f,behind,from.Lerp(behind,.55f)-far*.5f+SZ*1.7f-fh*1.2f,1),(hit,neck,chest+d*1.9f-far*1.0f+SZ*.75f,1.25f)):worn();
        float home=MathF.Atan2(fh.Y,fh.X);float Spin(float t)=>home-(t<hit?23f*(hit-t):0);
        Flesh(f,null,"Horn yoke",()=>Of("kennel yoke",HornYoke,new(-.74f,-.7f,-.26f),new(.74f,.7f,.4f),.0245f,p=>new(p.X>.5f?1:p.X<-.6f&&new Vector2(MathF.Abs(p.Y)-.055f,p.Z-.12f).Length()<.05f?1:0,p.X<-.42f&&MathF.Abs(p.Y)<.22f||MathF.Abs(new Vector2(p.X+.24f,MathF.Abs(p.Y)-.42f).Length())<.15f?1:0,0)),horn,.08f,1.68f,t=>{float tilt=.42f*(1-Ease(t,.56f,hit));float grip=t<hit?1.42f:1.42f-.36f*Ease(t,hit,hit+.09f)+.04f*MathF.Sin((t-hit)*40)*MathF.Exp(-9*(t-hit));return Put(At(t),new Basis(d,tilt)*new Basis(SZ,Spin(t)),grip);},.08f,.24f,(q,t)=>q.SetShaderParameter("ember",.55f+1.0f*Near(MathF.Abs(t-hit),.4f)));
        foreach(int k in new[]{-1,1})InkStroke(f,"Horn's road",t=>At(t)+new Basis(SZ,Spin(t))*new Vector3(.62f,.3f*k,.2f)*1.3f,t=>(Math.Clamp(t-.16f,.14f,hit-.004f),Math.Clamp(t,.144f,hit)),face,SZ,.085f,.2f,.14f,hit+.16f,(FelWhite,FelGreen,FelDeep));
        HcBurst(c,HcWorld(m,.8f),hit,4.0f,9);Pop(f.Light("Yoke shuts",neck+face*.7f,3.3f,FelWhite,Surface.Starburst,1),hit-.01f,.16f);Slivers(f,neck+fh*.4f,-d,1.3f,9,FelGreen,hit,.11f);Stagger(c,m,hit,-d,.24f,.24f,.8f);HcLamp(f.Hub("Yoke lamp",neck+fh*1.1f),c,FelGreen,4,.9f,hit-.02f,1.3f);
        if(!s.Resisted){for(int j=0;j<4;j++){float at=.94f+.11f*j;var tip=neck+fh*.72f+x*(.16f*((j%2)*2-1))+SZ*.2f;var drop=Lit(f.Ovoid("Horn drips",tip,SZ,.14f,.24f,MoonRot,Surface.Plain),.8f);drop.Path.AddRange([tip,(tip-SZ*1.8f)with{Z=.06f}]);drop.Duration=.28f;Brief(drop,at,.3f);}}
        return 0;
    }

    // ── Blight · the paw out of the smoke ────────────────────────────────────
    static float HoundPaw(Vector3 p)
    {
        // Toes along +X, the back of the paw towards +Z, the leg goes back along -X.
        float d=Join(Egg(p,new(.04f,0,0),new(.4f,.37f,.24f)),Chain(p,.1f,(new(-.12f,0,.02f),.25f),(new(-.75f,0,.08f),.21f),(new(-1.5f,0,.02f),.29f)),.12f);
        for(int j=0;j<4;j++){float k=j-1.5f;float reach=1-.05f*k*k;d=Join(d,Chain(p,.04f,(new(.22f,.19f*k,.04f),.13f),(new(.46f*reach,.25f*k,.09f),.125f),(new(.62f*reach,.27f*k,0),.1f)),.05f);d=Join(d,Chain(p,.03f,(new(.62f*reach,.27f*k,.04f),.075f),(new(.88f*reach,.29f*k,.02f),.06f),(new(1.08f*reach,.29f*k,-.16f),.038f),(new(1.14f*reach,.28f*k,-.42f),.006f)),.02f);}
        for(int j=0;j<7;j++){float a=j*.9f;var o=new Vector3(0,MathF.Sin(a),MathF.Cos(a));d=Join(d,Rod(p,new Vector3(-.5f-.12f*(j%3),0,.05f)+o*.17f,new Vector3(-.9f-.12f*(j%3),0,.05f)+o*.36f,.07f,.006f),.05f);}
        return d;
    }
    float SmokePaw(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=FelpackStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var smoke=(new Color("0c1710"),new Color("3d6238"),new Color("c8ff7a"));
        var hide=Court(new("565048"),new("241c22"),FelGreen,.8f,.2f,.016f,1.0f);var start=HcFoot(c,c.Who.Id);var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;
        // The smoke rolls out along the ground first.
        for(int j=0;j<7;j++){int jj=j;float go=.04f+.05f*j;Fume(f,null,"Rolling smoke",LowBank,smoke,.8f,go,1.3f,t=>{float u=Ease(t,go,go+.62f);var way=(mid-start)with{Z=0};var side=way.Normalized().Cross(SZ);return Put((start+way*(.12f+.86f*u)+side*(1.1f*MathF.Sin(jj*2.3f)*u))with{Z=.06f},new Basis(SZ,jj*1.7f+t*2),.7f+.95f*u);});}
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
            var cloud=crown+far*1.0f+SZ*1.15f-fh*.5f;var press=(-far*.62f-SZ*.72f+fh*.2f).Normalized();var back=(fh*.75f+far*.5f+SZ*.3f).Normalized();back=(back-press*back.Dot(press)).Normalized();
            for(int j=0;j<5;j++){int jj=j;var o=(x*MathF.Cos(j*1.26f)*.55f+SZ*MathF.Sin(j*1.26f)*.3f+fh*(.18f*(j%2)));float at=.4f+.05f*j;Fume(f,null,"Smoke overhead",LowBank,smoke,.8f,at,1.9f,t=>Put(cloud+o*(.6f+.5f*Ease(t,at,at+.4f))+SZ*(.05f*MathF.Sin(t*5+jj)),new Basis(SZ,jj+t*1.4f),(.8f+.5f*Ease(t,at,at+.35f))*(1-.35f*Ease(t,1.6f,1.9f))));}
            // The leg is never seen to end. It comes out of its own smoke.
            for(int j=0;j<4;j++){int jj=j;Fume(f,null,"Smoke round the leg",LowBank,smoke,.95f,.6f,1.86f,t=>Put(At(t)-press*((1.25f+.3f*(jj%2))*Size(t))+x*(.24f*MathF.Cos(jj*1.6f))+SZ*(.2f*MathF.Sin(jj*1.6f))+fh*(.25f*(jj%2)),new Basis(fh,jj*1.6f+t*2),(.75f+.1f*jj)*Size(t)));}
            Vector3 At(float t)=>t<hit?Track(t,(.6f,cloud-press*.7f,cloud,1),(.82f,cloud+press*.25f,cloud,1),(.9f,cloud-press*.05f,cloud,1),(hit,chest+fh*.45f+far*.12f+SZ*.12f,cloud+press*.6f+fh*.5f,1.6f)):Track(t,(hit,chest+fh*.45f+far*.12f+SZ*.12f,chest,1),(1.2f,foot-far*.85f+fh*.75f+SZ*.42f,chest-far*.5f+fh*.7f,.8f),(1.34f,foot-far*.85f+fh*.75f+SZ*.42f,foot,1),(1.66f,cloud-press*.5f,chest+fh*1.2f+far*.6f,1.2f));
            float Size(float t)=>(.35f+.75f*Ease(t,.6f,.8f))*(1-.6f*Ease(t,1.5f,1.7f));
            Flesh(f,null,"Hound's paw",()=>Of("kennel paw",HoundPaw,new(-1.82f,-.74f,-.48f),new(1.2f,.74f,.5f),.0365f,p=>{bool claw=p.X>.66f;float vein=MathF.Abs(MathF.Sin(p.X*5+1.5f*MathF.Sin(p.Y*6)));return new(claw&&p.X>1.0f?.85f:!claw&&p.X<.3f&&vein<.06f?.7f:0,claw?1:0,!claw&&MathF.Sin(p.X*30+p.Y*17)>.7f?.35f:0);}),hide,.6f,1.72f,t=>Put(At(t),Stand(press,back)*new Basis(SY,-.3f*(1-Ease(t,.86f,hit))+.25f*Ease(t,hit,1.2f)),Size(t)),.1f,.14f,(q,t)=>q.SetShaderParameter("ember",.5f+1.1f*Near(MathF.Abs(t-hit),.35f)));
            // Three cuts across the body and three in the turf.
            for(int j=0;j<3;j++){int jj=j;float k=j-1;var side=press.Cross(back);var a=chest+far*.7f+SZ*.85f+side*(.24f*k)+face*.35f;var b=chest-far*.62f-SZ*.75f+side*(.26f*k)+face*.45f;InkStroke(f,"Claw cut",t=>{float u=Math.Clamp((t-hit+.05f)/.12f,0,1);return a.Lerp(b,u)+fh*(.3f*Crest(u));},t=>(hit-.05f,Math.Clamp(t,hit-.046f,hit+.07f)),face,side,.11f,.9f,hit-.05f,1.62f,(FelWhite,FelGreen,FelDeep));
                var g=foot-far*.35f+fh*(.72f+.44f*k);Scored(f,"Gouged turf",[(g+far*.35f)with{Z=.07f},(g-far*.2f+fh*.06f)with{Z=.07f},(g-far*.85f)with{Z=.07f}],.09f,j==1?FelGreen:FelGreen.Darkened(.25f),1.12f+.02f*j,.1f,.78f);}
            HcBurst(c,HcWorld(m),hit,4.2f,9);Pop(f.Light("Claws land",chest+face*.6f,3.4f,FelWhite,Surface.Starburst,1),hit-.01f,.16f);Stagger(c,m,hit,-far,.28f,.28f,.85f);TurfKick(f,foot-far*.7f+fh*.6f,1.16f,7,.9f);HcLamp(f.Hub("Paw lamp",chest+fh*1.1f),c,FelGreen,4,.7f,hit-.02f,1.7f);
            if(s.Improved){Pop(f.Light("Boon torn",chest+face*.44f+face*.2f,2.2f,LionGold,Surface.Starburst,1),hit-.01f,.18f);for(int j=0;j<6;j++){var o=x.Rotated(face,j*1.05f);var bit=Lit(f.Limb("Boon scrap",chest+face*.44f+o*.3f,chest+face*.44f+o*.55f,.13f,LionGold,Surface.Mint,kind:Shape.Cone),.6f);Arc(bit,chest+face*.44f+o*.4f,(foot+o*(1.0f+.1f*j))with{Z=.06f},.5f,8);Brief(bit,hit+.005f*j,.5f);}}
        }
        return 0;
    }

    // ── Hunt Order · the post that howls ─────────────────────────────────────
    static float HuntPostForm(Vector3 p)
    {
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float d=MathF.Max(r-.2f-.02f*MathF.Cos(a*6)-.05f*Ease(-p.Z,-.5f,0),MathF.Abs(p.Z-.95f)-.95f)*.85f;d=Join(d,MathF.Max(r-.38f,MathF.Abs(p.Z-.1f)-.1f)*.8f,.05f);
        foreach(float z in new[]{.55f,1.3f})d=Join(d,Hoop(p,new(0,0,z),SZ,.22f,.05f),.02f);d=Join(d,Hoop(p,new(.4f,0,1.12f),SY,.17f,.035f),.02f);
        d=Join(d,Chain(p,.06f,(new(0,0,1.8f),.2f),(new(.04f,0,2.1f),.23f)),.08f);for(int j=0;j<6;j++)d=Join(d,Rod(p,new Vector3(0,0,1.92f)+SX.Rotated(SZ,j*1.05f)*.22f,new Vector3(0,0,1.86f)+SX.Rotated(SZ,j*1.05f)*.42f,.05f,.006f),.02f);return d;
    }
    static float HoundHead(Vector3 p,float gape)
    {
        // The neck is at the origin and the muzzle runs along +X. Two feelers sweep back.
        float d=Join(Egg(p,new(.08f,0,.1f),new(.34f,.25f,.25f)),Chain(p,.05f,(new(.26f,0,.12f),.18f),(new(.72f,0,.07f),.115f)),.08f);d=Join(d,Egg(p,new(.82f,0,.11f),new(.08f,.09f,.07f)),.03f);
        var hinge=new Vector3(.12f,0,-.06f);var q=(p-hinge).Rotated(SY,-gape);d=Join(d,Chain(q,.04f,(new(0,0,-.02f),.12f),(new(.34f,0,-.02f),.085f),(new(.6f,0,0),.07f)),.04f);
        foreach(int k in new[]{-1,1}){for(int j=0;j<4;j++){float u=.36f+.12f*j;d=Join(d,Rod(p,new(u,.095f*k,.0f),new(u+.01f,.095f*k,-.12f-.03f*(j%2)),.028f,.004f),.01f);var w=new Vector3(.22f+.11f*j,.07f*k,.03f);d=Join(d,Rod(q,w,w+SZ*.1f,.024f,.004f),.01f);}
            d=Join(d,Chain(p,.03f,(new(0,.13f*k,.28f),.07f),(new(-.3f,.24f*k,.52f),.06f),(new(-.68f,.3f*k,.5f),.045f),(new(-1.0f,.32f*k,.26f),.05f),(new(-1.08f,.32f*k,.1f),.02f)),.04f);d=Join(d,Chain(p,.02f,(new(.1f,.15f*k,.28f),.06f),(new(.0f,.22f*k,.46f),.008f)),.03f);d=Join(d,Egg(p,new(.27f,.15f*k,.2f),new(.07f,.045f,.05f)),.015f);}
        for(int j=0;j<4;j++)d=Join(d,Rod(p,new(.16f-.12f*j,0,.32f-.05f*j),new(.04f-.14f*j,0,.5f-.06f*j),.045f,.005f),.02f);return d;
    }
    static Color HoundPaint(Vector3 p){bool eye=new Vector3((p.X-.29f)/.08f,(MathF.Abs(p.Y)-.17f)/.05f,(p.Z-.2f)/.05f).Length()<1;return new(eye||p.X<-.96f?1:0,p.X>.32f&&p.Z<.02f&&p.Z>-.16f&&MathF.Abs(p.Y)>.075f||p.Z>.4f?1:0,0);}
    static ArrayMesh HoundHeadMesh(int gape)=>Of("kennel head "+gape,p=>HoundHead(p,gape*.01f),new(-1.16f,-.42f,-.62f),new(.96f,.42f,.62f),.0275f,HoundPaint);
    static ArrayMesh PawPad()=>Of("kennel pad",p=>{float d=MathF.Max(PawPrint(p.Y,p.X),MathF.Abs(p.Z)-.035f)*.7f;for(int j=0;j<4;j++){float a=(j-1.5f)*.58f;var o=new Vector3(MathF.Cos(a)*.215f+.06f,MathF.Sin(a)*.235f,0);var w=new Vector3(MathF.Cos(a),MathF.Sin(a),0);d=Math.Min(d,Rod(p,o+w*.02f,o+w*.11f,.024f,.004f));}return d;},new(-.24f,-.34f,-.06f),new(.42f,.34f,.06f),.0135f,p=>new(PawPrint(p.Y,p.X)>-.03f?.4f:0,PawPrint(p.Y,p.X)>-.05f?1:0,0));
    float HuntPost(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,howl=.44f;
        var f=WakeRoom(c,2.04f);var face=HcCam(c);var fh=(face with{Z=0}).Normalized();
        var iron=Court(new("7a5a40"),new("5a6a70"),FelGreen,.7f,.2f,.02f,1.6f);var bronze=Court(new("46584a"),new("b0905c"),FelGreen,.9f,.2f,.02f,1.2f);var mark=Court(new("2c6a24"),new("6cc83a"),FelGreen,.4f,.1f,.012f,.6f);
        var self=HcFoot(c,c.Who.Id);var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var lead=((mid-self)with{Z=0}).Normalized();var post=self+lead*2.0f;post.Z=0;var look=Stand((lead+fh*.35f).Normalized(),SZ);
        float Lift(float t)=>-2.7f*(1-Ease(t,.04f,.28f));float Nod(float t)=>-.75f*Ease(t,.34f,howl)*(1-Ease(t,.96f,1.1f))+.03f*MathF.Sin(t*60)*(t>howl&&t<.95f?1:0);
        Flesh(f,null,"Hunt post",()=>Of("kennel post",HuntPostForm,new(-.48f,-.48f,-.02f),new(.62f,.48f,2.36f),.0275f,p=>{float r=new Vector2(p.X,p.Y).Length();bool band=MathF.Abs(p.Z-.55f)<.07f||MathF.Abs(p.Z-1.3f)<.07f||p.X>.26f||p.Z<.21f||r>.27f;bool rune=!band&&p.Z is >.66f and <1.2f&&MathF.Abs(MathF.Sin(p.Z*17)*MathF.Cos(MathF.Atan2(p.Y,p.X)*3))>.9f;return new(rune?1:0,band?1:0,0);}),iron,.04f,1.98f,t=>Put(post+SZ*Lift(t),look,1),.04f,.24f);
        foreach(int gape in new[]{12,62})Flesh(f,null,gape>20?"Howling head":"Post head",()=>HoundHeadMesh(gape),bronze,gape>20?howl:.04f,gape>20?1.98f:howl+.012f,t=>Put(post+SZ*(Lift(t)+2.26f),look*new Basis(SY,Nod(t)),1.05f),gape>20?.01f:.04f,gape>20?.24f:.01f,(q,t)=>q.SetShaderParameter("ember",.6f+1.0f*Ease(t,.34f,howl)*(1-Ease(t,1.1f,1.4f))));
        GraveDust(f,post,.05f,.8f,FelGreen);HcGrow(f.Floor("Post bed",post+SZ*.05f,1.8f,SodDark,Surface.Fracture,1),.05f,.1f,1.9f,.3f);
        Vector3 Mouth(float t)=>post+SZ*2.26f+look*new Basis(SY,Nod(t))*new Vector3(.8f,0,-.05f);
        for(int j=0;j<4;j++){int jj=j;float at=howl+.09f*j;InkStroke(f,"Howl",t=>{float u=(t-at)*2.4f;var way=look*new Basis(SY,-.75f)*SX;var side=way.Cross(face).Normalized();return Mouth(howl+.05f)+way*(.2f+1.5f*u)+side*((.12f+.45f*u)*MathF.Sin(t*26+jj*1.6f));},t=>(Math.Clamp(t-.16f,at,at+.4f),Math.Clamp(t,at+.004f,at+.4f)),face,SZ,.08f,.22f,at,at+.6f,(FelWhite,FelGreen,FelDeep));}
        foreach(float at in new[]{howl+.02f,howl+.2f}){var wave=f.Floor("Howl rolls",post+SZ*.06f,1.0f,FelGreen,Surface.Wave,.75f);wave.Sizes.AddRange([(0,.6f),(.5f,6.5f)]);Brief(wave,at,.5f);}
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var chest=HcChest(c,m);var run=(foot-post)with{Z=0};float len=run.Length();var d=run/len;var side=SZ.Cross(d);
            // The pack cannot be seen. Its tracks can.
            const int n=9;for(int j=0;j<n;j++){int jj=j;float u=(j+.6f)/n;float at=.54f+.46f*u;var p=(post+d*(len*u*.95f)+side*(.2f*((j%2)*2-1)+.35f*MathF.Sin(u*3.1f)*(rr==0?1:-1)))with{Z=.075f};Flesh(f,null,"Track",PawPad,mark,at,at+.62f,t=>Put(p,Stand(d,SZ),(1.55f+.1f*(jj%2))*(1.5f-.5f*Ease(t,at,at+.06f))),.02f,.3f,(q,t)=>q.SetShaderParameter("ember",.55f*(1-.8f*Ease(t,at,at+.5f))));for(int k=0;k<2;k++){var clod=f.Ovoid("Turf thrown",p,SZ,.09f,.12f,k==0?SodEarth:SodGreen,Surface.Plain);Arc(clod,p,(p-d*(.4f+.2f*k)+side*(.3f*(k*2-1)))with{Z=.05f},.45f,6);Brief(clod,at,.3f);}}
            var up=(SZ-face*face.Z).Normalized();var Brand=OnBody(c,m,chest+face*.55f);
            Flesh(f,null,"Paw on the chest",PawPad,mark,hit-.012f,1.98f,t=>Put(Brand(),Stand(up,face)*new Basis(SZ,.2f*(rr*2-1)),2.0f*(1.7f-.7f*Ease(t,hit-.012f,hit+.07f))),.01f,.24f,(q,t)=>q.SetShaderParameter("ember",.5f+.7f*Near(MathF.Abs(t-hit),.4f)));
            InkStroke(f,"Leap",t=>{float u=Math.Clamp((t-.94f)/(hit-.94f),0,1);return (foot-d*1.1f+SZ*.1f).Lerp(chest+face*.3f,u)+SZ*(.6f*Crest(u));},t=>(Math.Clamp(t-.08f,.94f,hit-.004f),Math.Clamp(t,.944f,hit)),face,SZ,.16f,.2f,.94f,hit+.16f,(FelWhite,FelGreen,FelDeep));
            HcBurst(c,HcWorld(m),hit,4.0f,9);Pop(f.Light("Pack hits",chest+face*.7f,3.2f,FelWhite,Surface.Starburst,1),hit-.01f,.16f);Slivers(f,chest+face*.3f,d,1.3f,8,FelGreen,hit,.1f);Stagger(c,m,hit,d,.3f,.28f,.85f);HcLamp(f.Hub("Pack lamp",chest+fh*1.0f),c,FelGreen,4,.8f,hit-.02f,1.8f);
        }
        return 0;
    }

    // ── Spell Eater · the feelers ────────────────────────────────────────────
    static float FeelerBead(Vector3 p)
    {
        float r=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float d=MathF.Max(r-.2f+.05f*p.X-.022f*MathF.Cos(p.X*30),MathF.Abs(p.X)-.24f)*.8f;d=Join(d,Hoop(p,new(-.16f,0,0),SX,.19f,.05f),.03f);for(int j=0;j<3;j++){var o=new Vector3(0,MathF.Cos(j*2.094f),MathF.Sin(j*2.094f));d=Join(d,Rod(p,new Vector3(-.1f,0,0)+o*.17f,new Vector3(-.26f,0,0)+o*.36f,.05f,.005f),.02f);}return d;
    }
    static float FeelerMouth(Vector3 p,float open)
    {
        // The throat looks along +X and five hooked petals stand round it.
        float d=Egg(p,new(-.12f,0,0),new(.34f,.27f,.27f));d=Bite(d,Egg(p,new(.24f,0,0),new(.3f,.17f,.17f)),.03f);
        for(int j=0;j<5;j++){var o=new Vector3(0,MathF.Cos(j*1.2566f),MathF.Sin(j*1.2566f));d=Join(d,Chain(p,.03f,(new Vector3(.02f,0,0)+o*.2f,.1f),(new Vector3(.26f,0,0)+o*(.3f+.2f*open),.085f),(new Vector3(.52f,0,0)+o*(.22f+.4f*open),.055f),(new Vector3(.64f,0,0)+o*(.06f+.38f*open),.006f)),.04f);}
        return d;
    }
    float SpellFeelers(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float latch=.72f,hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=FelpackStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var fh=(face with{Z=0}).Normalized();var glow=s.Clean?new Color("e05aff"):LionGold;
        var skin=Court(new("8c4a78"),new("e8b0a0"),glow,.5f,.2f,.02f,1.0f);
        foreach(int k in new[]{-1,1}){
            int kk=k;var root=(foot+x*(1.55f*k)-fh*(.35f+.15f*k))with{Z=-.1f};var grip=chest+x*(.34f*k)+SZ*(.32f+.1f*k)+fh*.42f;
            float Grow(float t)=>Ease(t,.05f,.42f)*(1-Ease(t,1.6f,1.9f));
            Vector3 End(float t){var high=root+SZ*(2.9f+.12f*MathF.Sin(t*9+k))+x*(.25f*k)+fh*(.4f+.15f*MathF.Sin(t*7));var cocked=high+x*(.5f*k)+SZ*.25f;var torn=root+SZ*2.5f+x*(.75f*k)+fh*.5f;if(t<latch)return Track(t,(.05f,root+SZ*.4f,root,1),(.44f,high,root+SZ*2.0f-x*(.3f*k),1),(.58f,cocked,high,1),(latch,grip,high+fh*.9f,1.6f));if(t<hit)return grip+(face*.03f+x*(.02f*k))*MathF.Sin(t*50);return Track(t,(hit,grip,grip,1),(1.24f,torn,grip+fh*1.0f+SZ*.9f,.7f),(1.9f,root+SZ*.4f,torn+SZ*.3f,1.3f));}
            Vector3 Curve(float u,float t){var e=End(t);var a=root;var b=root+SZ*(2.2f*Grow(t)+.1f)+x*(.35f*k*Grow(t));var g=e+(t<latch-.1f||t>hit+.08f?-SZ*.2f-x*(.45f*k):SZ*.75f+x*(.55f*k)+fh*.3f);float v=1-u;return a*(v*v*v)+b*(3*v*v*u)+g*(3*v*u*u)+e*(u*u*u);}
            const int n=15;for(int j=0;j<n;j++){int jj=j;float u=(j+.5f)/n;Flesh(f,null,"Feeler",()=>Of("kennel bead",FeelerBead,new(-.32f,-.4f,-.4f),new(.28f,.4f,.4f),.0265f,p=>{float r=new Vector2(p.Y,p.Z).Length();return new(MathF.Abs(p.X+.16f)<.05f?.7f:0,r>.24f?1:0,0);}),skin,.05f+.012f*j,1.9f,t=>{var a=Curve(u-.5f/n,t);var b=Curve(u+.5f/n,t);var way=b-a;float l=way.Length();if(l<.01f)return Put(a,Basis.Identity,.01f);way/=l;var side=MathF.Abs(way.Dot(fh))>.95f?SZ:fh;return new(Stand(way,(side-way*way.Dot(side)).Normalized())*new Basis(SX,jj*.7f)*Basis.FromScale(new Vector3(l/.42f,1-.52f*u,1-.52f*u)*1.0f),(a+b)*.5f);},.03f,.12f,(q,t)=>{float gulp=0;for(int w=0;w<3;w++)gulp=MathF.Max(gulp,Near(MathF.Abs(u-(1-(t-latch-.03f-.1f*w)/.34f)),.14f));q.SetShaderParameter("ember",.35f+(t>latch&&t<1.6f?2.4f*gulp:0));});}
            foreach(bool shut in new[]{false,true})Flesh(f,null,shut?"Feeler holds":"Feeler opens",()=>Of("kennel mouth "+shut,p=>FeelerMouth(p,shut?.12f:1),new(-.5f,-.72f,-.72f),new(.7f,.72f,.72f),.0285f,p=>{float r=new Vector2(p.Y,p.Z).Length();return new(p.X>-.1f&&p.X<.2f&&r<.16f?1:p.X>.55f?.6f:0,p.X>.1f?1:0,0);}),skin,shut?latch:.2f,shut?1.88f:latch+.012f,t=>{var e=End(t);var way=(e-Curve(.93f,t)).Normalized();var side=MathF.Abs(way.Dot(fh))>.95f?SZ:fh;return Put(e-way*.42f,Stand(way,(side-way*way.Dot(side)).Normalized()),.8f*Ease(t,.12f,.4f)*(1-Ease(t,1.62f,1.88f))+.01f);},shut?.01f:.05f,shut?.1f:.01f,(q,t)=>q.SetShaderParameter("ember",.8f+1.2f*Near(MathF.Abs(t-latch),.3f)));
            InkStroke(f,"Feeler strikes",t=>End(t),t=>(Math.Clamp(t-.08f,.6f,latch-.004f),Math.Clamp(t,.604f,latch)),face,SZ,.09f,.2f,.6f,latch+.14f,(FelWhite,glow,skin.Base));Pop(f.Light("Feeler bites",grip+face*.3f,1.5f,glow,Surface.Starburst,1),latch-.01f,.14f);
            InkStroke(f,"Feeler tears free",t=>End(t),t=>(Math.Clamp(t-.09f,hit,1.236f),Math.Clamp(t,hit+.004f,1.24f)),face,SZ,.15f,.22f,hit,1.42f,(FelWhite,glow,skin.Base));
            GraveDust(f,root with{Z=0},.05f,.55f,glow);HcGrow(f.Floor("Burrow",(root with{Z=.05f}),1.2f,SodDark,Surface.Fracture,1),.04f,.1f,1.86f,.2f);
        }
        if(!s.Clean){HcGrow(f.Light("What is eaten",chest+face*.2f,2.5f,LionGold,Surface.Corona,.7f),.14f,.2f,hit,.03f);for(int j=0;j<7;j++){var o=x.Rotated(face,j*.898f);var bit=Lit(f.Limb("Ward scrap",chest+o*.4f,chest+o*.66f,.14f,LionGold,Surface.Mint,kind:Shape.Cone),.6f);Arc(bit,chest+o*.5f,(foot+o*(1.0f+.1f*j))with{Z=.06f},.5f,8);Brief(bit,hit+.005f*j,.45f);}}
        HcBurst(c,HcWorld(m),hit,4.6f,11);Pop(f.Light("Torn open",chest+face*.7f,3.6f,FelWhite,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+face*.3f,fh,1.4f,10,glow,hit,.11f);Heave(c,m,hit,.16f,fh,.22f,.06f,.85f);HcLamp(f.Hub("Feeler lamp",chest+fh*1.2f),c,glow,4,.7f,latch,1.6f);
        return 0;
    }

    // ── Kennel Raid · the gate and the pack ──────────────────────────────────
    static float KennelArch(Vector3 p)
    {
        float d=1e9f;foreach(int k in new[]{-1,1}){d=Math.Min(d,Slab(p,new(0,1.3f*k,1.05f),new(.17f,.17f,1.05f),.04f)+.01f*MathF.Sin(p.Z*24));d=Join(d,Slab(p,new(0,1.3f*k,.12f),new(.25f,.25f,.12f),.03f),.03f);d=Join(d,Rod(p,new(0,1.3f*k,2.1f),new(0,1.44f*k,2.72f),.1f,.008f),.04f);}
        float o=new Vector2(p.Y,(p.Z-2.0f)*1.5f).Length();d=Join(d,MathF.Max(MathF.Max(MathF.Abs(o-1.3f)-.15f,MathF.Abs(p.X)-.13f),2.0f-p.Z)*.7f,.04f);
        return Join(d,Hoop(p,new(0,0,2.86f),SX,.0f,.2f),.05f);
    }
    static float KennelDoor(Vector3 p,int k)
    {
        // Hung on Y 0. It reaches to Y 1.1 on its own side.
        float y=p.Y*k;float d=1e9f;for(int j=0;j<5;j++){float at=.1f+.235f*j;float top=1.86f+.22f*MathF.Sqrt(MathF.Max(0,at/1.1f));d=Math.Min(d,Rod(p,new(0,at*k,.12f),new(0,at*k,top),.045f,.045f));d=Join(d,Rod(p,new(0,at*k,top),new(0,at*k,top+.2f),.075f,.006f),.02f);}
        foreach(float z in new[]{.35f,1.05f,1.72f})d=Join(d,Slab(p,new(0,.57f*k,z),new(.045f,.55f,.055f),.015f),.02f);return Join(d,Slab(p,new(.04f,.98f*k,1.05f),new(.07f,.11f,.13f),.02f),.02f);
    }
    static float HoundTrunk(Vector3 p)
    {
        float d=Chain(p,.12f,(new(-.52f,0,.04f),.21f),(new(-.1f,0,.04f),.2f),(new(.34f,0,.06f),.29f));d=Join(d,Chain(p,.06f,(new(.4f,0,.16f),.22f),(new(.66f,0,.36f),.16f)),.08f);d=Join(d,Chain(p,.03f,(new(-.62f,0,.12f),.1f),(new(-.95f,0,.26f),.06f),(new(-1.25f,0,.2f),.01f)),.05f);
        for(int j=0;j<7;j++){float u=j/6f;d=Join(d,Rod(p,new(.46f-1.0f*u,0,.3f-.1f*u),new(.32f-1.05f*u,0,.56f-.16f*u),.06f,.006f),.03f);}foreach(int k in new[]{-1,1})for(int j=0;j<3;j++)d=Join(d,Chain(p,.02f,(new(.24f-.15f*j,.05f*k,.26f),.03f),(new(.24f-.15f*j,.25f*k,.06f),.035f),(new(.24f-.15f*j,.12f*k,-.17f),.02f)),.02f);return d;
    }
    static float HoundLeg(Vector3 p,bool fore)
    {
        float b=fore?-1:1;float d=Chain(p,.04f,(default,.14f),(new(.08f*b,0,-.28f),.09f),(new(-.1f*b,0,-.52f),.06f),(new(.0f,0,-.74f),.055f));d=Join(d,Egg(p,new(.07f,0,-.77f),new(.13f,.09f,.06f)),.03f);for(int j=-1;j<2;j++)d=Join(d,Rod(p,new(.16f,.05f*j,-.77f),new(.26f,.06f*j,-.81f),.026f,.004f),.01f);return d;
    }
    float KennelRaid(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float take=1.22f,hit=1.6f,home=2.24f;
        var f=WakeRoom(c,2.8f);var s=FelpackStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color fire=new("ff8a3a"),pale=new("fff0c8"),deep=new("4a1408");
        var iron=Court(new("7c6a62"),KennelBrass,fire,.7f,.2f,.02f,1.4f);var coat=Court(new("8a3428"),new("ecc894"),fire,1.0f,.2f,.014f,.7f);
        var self=HcFoot(c,c.Who.Id);var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var lead=((mid-self)with{Z=0}).Normalized();var gate=self+lead*2.5f;gate.Z=0;var look=Stand(lead,SZ);float Lift(float t)=>-3.2f*(1-Ease(t,.04f,.32f));
        Flesh(f,null,"Kennel arch",()=>Of("kennel arch",KennelArch,new(-.28f,-1.6f,-.02f),new(.28f,1.6f,3.1f),.0365f,p=>new(p.Z>2.68f&&MathF.Abs(p.Y)<.2f?(new Vector2(p.Y,p.Z-2.86f).Length()<.11f?1:0):0,p.Z>2.12f||p.Z<.24f?1:0,MathF.Abs(MathF.Sin(p.Z*12))<.12f&&p.Z<2.1f?.5f:0)),iron,.04f,2.6f,t=>Put(gate+SZ*Lift(t),look,1),.04f,.3f);
        foreach(int k in new[]{-1,1})Flesh(f,null,"Kennel door",()=>Of("kennel door "+k,p=>KennelDoor(p,k),k>0?new(-.1f,-.06f,.04f):new(-.1f,-1.2f,.04f),k>0?new(.14f,1.2f,2.34f):new(.14f,.06f,2.34f),.0265f,p=>new(p.X>.06f&&MathF.Abs(p.Y*k-.98f)<.05f&&MathF.Abs(p.Z-1.05f)<.06f?1:0,p.Z>1.9f||p.X>.055f?1:0,0)),iron,.04f,2.6f,t=>{float rattle=.05f*MathF.Sin(t*70)*Ease(t,.34f,.44f)*(t<.5f?1:0);float swing=t<.5f?rattle:1.75f*(1-MathF.Exp(-9*(t-.5f))*MathF.Cos((t-.5f)*13));return Put(gate+look.Y*(-1.12f*k)+SZ*Lift(t),look*new Basis(SZ,-k*swing),1);},.04f,.3f);
        GraveDust(f,gate,.05f,1.3f,fire);Pop(f.Light("Gate flies open",gate+SZ*1.05f+lead*.3f,3.4f,pale,Surface.Starburst,1),.49f,.18f);HcLamp(f.Hub("Gate lamp",gate+lead*.9f+SZ*1.6f),c,fire,4,.7f,.45f,1.2f);HcGrow(f.Floor("Gate bed",gate+SZ*.05f,3.0f,SodDark,Surface.Fracture,1),.05f,.12f,2.5f,.35f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=((foot-gate)with{Z=0}).Normalized();var side=SZ.Cross(d)*(row==0?1:-1);if(side.Dot(fh)<0&&row==1)side=-side;const float stand=.86f,size=1.08f;float lag=.05f*row;
            var pass=foot-d*.1f+side*.62f+SZ*(stand+.95f);var turn=foot+d*1.9f+side*.5f+SZ*stand;var strike=foot+d*.42f+SZ*(stand+.62f);var back=foot-d*1.9f-side*.45f+SZ*stand;var den=self+lead*1.25f+look.Y*(.55f*(row*2-1))+SZ*stand;
            Vector3 At(float t)=>Track(t,(.44f+lag,gate-lead*1.7f+look.Y*(.3f*(row*2-1))+SZ*stand,gate,1),(.66f+lag,gate+lead*1.0f+look.Y*(.35f*(row*2-1))+SZ*stand,gate+SZ*stand,1),(1.02f,foot-d*1.35f+side*.7f+SZ*stand,gate.Lerp(foot,.55f)+side*.3f+SZ*stand,1),(take,pass,foot-d*.9f+side*.7f+SZ*(stand+.8f),1),(1.4f,turn,foot+d*1.0f+side*1.1f+SZ*(stand+.6f),1),(hit,strike,foot+d*2.2f-side*.35f+SZ*(stand+.3f),1.4f),(1.78f,back,foot-d*.6f-side*.3f+SZ*(stand+.9f),1),(home,den,back.Lerp(den,.5f)+look.Y*(.5f*(row*2-1)),1),(2.8f,den,den,1));
            float Gait(float t)=>MathF.Sin(t*27+rr*1.4f);bool Down(float t)=>At(t).Z<stand+.12f;
            Basis Way(float t){float u=MathF.Min(t,home-.02f);var w=(At(u+.03f)-At(u-.03f));if(w.Length()<.001f)w=d;w=w.Normalized();var flat=(w with{Z=0}).Normalized();if(flat.Length()<.1f)flat=d;var way=(flat+SZ*Math.Clamp(w.Z,-.8f,.8f)).Normalized();return Stand(way,(SZ-way*way.Z).Normalized())*new Basis(SY,t<home?.16f*Gait(t):0);}
            Transform3D Body(float t)=>Put(At(t)+SZ*(t<home&&Down(t)?.12f*MathF.Abs(Gait(t)):0),Way(t),size);float from=.44f+lag,gone=2.72f;
            Flesh(f,null,"Raiding hound",()=>Of("kennel trunk",HoundTrunk,new(-1.32f,-.36f,-.34f),new(.9f,.36f,.72f),.0275f,p=>{bool rib=p.X is >-.12f and <.3f&&MathF.Abs(p.Y)>.12f&&MathF.Abs(MathF.Sin((p.X-.09f)*20.9f))>.93f;return new(p.Z>.42f||p.X<-1.12f?.8f:0,rib||p.Z>.36f?1:0,0);}),coat,from,gone,Body,.05f,.24f);
            Flesh(f,null,"Hound's head",()=>HoundHeadMesh(34),coat,from,gone,t=>{var h=Body(t);return new(h.Basis*new Basis(SY,.12f+.1f*Gait(t+.05f)).Scaled(Vector3.One*.86f),h*new Vector3(.7f,0,.36f));},.05f,.24f,(q,t)=>q.SetShaderParameter("ember",1.0f+.8f*Near(MathF.Abs(t-hit),.4f)));
            foreach(bool fore in new[]{true,false})foreach(int k in new[]{-1,1})Flesh(f,null,"Hound's leg",()=>Of("kennel leg "+fore,p=>HoundLeg(p,fore),new(-.22f,-.16f,-.86f),new(.3f,.16f,.16f),.0225f,p=>new(p.X>.2f?1:0,p.Z<-.7f?1:0,0)),coat,from,gone,t=>{var h=Body(t);float swing=t<home-.05f?(Down(t)?.75f*MathF.Sin(t*27+rr*1.4f+(fore?0:1.5f)+.35f*k):(fore?-.95f:.95f)):.05f*k;return new(h.Basis*new Basis(SY,swing),h*new Vector3(fore?.36f:-.5f,.17f*k,-.02f));},.05f,.24f);
            InkStroke(f,"Hound's road",t=>At(t)-SZ*.1f,t=>(Math.Clamp(t-.13f,.6f,hit+.18f),Math.Clamp(t-.05f,.604f,hit+.184f)),face,SZ,.13f,.22f,.6f,2.0f,(pale,fire,deep));
            if(!s.Clean){
                char boon=row==0?'D':'A';Pop(f.Light("Boon snatched",crown+face*.4f,2.4f,LionGold,Surface.Starburst,1),take-.01f,.18f);
                var jaws=f.Hub("In its jaws",default);HcSpan(jaws,take,home+.02f,.04f);jaws.Animate=(p,l)=>{var h=Body(l+jaws.StartAt);p.Node.Position=h*new Vector3(1.42f,0,.3f);};HcSpan(On(Lit(f.Add("Stolen boon",Shape.Torus,default,.62f,.62f,LionGold,Surface.Mint,Aim(face)),.7f),jaws),take,home+.02f,.04f);HcSpan(On(f.Light("Boon's glow",default,1.4f,LionGold,Surface.Corona,.8f),jaws),take,home+.02f,.04f);
            }
            HcBurst(c,HcWorld(m),hit,4.4f,10);Pop(f.Light("Hound hits",chest+face*.7f,3.6f,pale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+face*.3f,-d,1.4f,9,fire,hit,.11f);Stagger(c,m,hit,-d,.34f,.32f,.95f);HcLamp(f.Hub("Hound lamp",chest+fh*1.1f),c,fire,4,.9f,hit-.02f,2.2f);TurfKick(f,(foot+d*.9f),hit-.14f,6,.8f);
        }
        if(s.Improved){var a=HcChest(c,c.Who.Id)+face*.41f;var b=HcChest(c,s.Other)+face*.41f;InkStroke(f,"Boon shared",t=>{float u=Math.Clamp((t-2.24f)/.12f,0,1);return a.Lerp(b,u)+SZ*(.7f*Crest(u));},t=>(Math.Clamp(t-.09f,2.24f,2.356f),Math.Clamp(t,2.244f,2.36f)),face,SZ,.12f,.2f,2.24f,2.56f,(pale,LionGold,deep));}
        return 0;
    }

    // ── Muzzle ───────────────────────────────────────────────────────────────
    static float GreatMuzzle(Vector3 p)
    {
        // Worn on a head at the origin that looks along +X.
        float a=MathF.Atan2(p.Z,p.Y);float d=1e9f;(float X,float R)[] ring=[(-.16f,.5f),(.2f,.46f),(.5f,.33f),(.72f,.2f)];
        foreach(var (h,r) in ring){float o=new Vector2(p.Y,p.Z).Length()-r;d=Math.Min(d,MathF.Max(MathF.Abs(o)-.035f,MathF.Abs(p.X-h)-.075f)*.8f);}
        for(int j=0;j<6;j++){var o=new Vector3(0,MathF.Cos(j*1.047f+.52f),MathF.Sin(j*1.047f+.52f));for(int k=0;k<3;k++)d=Join(d,Rod(p,new Vector3(ring[k].X,0,0)+o*ring[k].R,new Vector3(ring[k+1].X,0,0)+o*ring[k+1].R,.05f,.05f),.02f);foreach(var (h,r) in ring)d=Join(d,Egg(p,new Vector3(h,0,0)+o*(r+.04f),Vector3.One*.05f),.01f);d=Join(d,Rod(p,new Vector3(.36f,0,0)+o*.42f,new Vector3(.48f,0,0)+o*.66f,.055f,.005f),.02f);}
        d=Join(d,MathF.Max(new Vector2(p.Y,p.Z).Length()-.2f,MathF.Abs(p.X-.74f)-.045f)*.8f,.02f);foreach(int k in new[]{-1,1}){var b=new Vector3(-.16f,.54f*k,0);d=Join(d,MathF.Max(Slab(p,b,new(.12f,.045f,.12f),.02f),-Slab(p,b,new(.07f,.2f,.07f),.01f)),.01f);}
        return d;
    }
    float SpellMuzzle(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float one=.94f,two=1.2f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=FelpackStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var fh=(face with{Z=0}).Normalized();Color ice=new("7ae0ff"),white=new("eefcff"),deep=new("12304a");
        var hide=Court(new("7c4a34"),KennelBrass,ice,.8f,.2f,.016f,1.0f);var head=crown-SZ*.34f;var worn=OnBody(c,m,head);var front=(-d+fh*.45f).Normalized();var look=Stand(front,SZ);const float size=1.06f;
        Vector3 At(float t){var wait=head+front*2.1f+SZ*.45f;if(t<hit)return Track(t,(.06f,wait+SZ*.5f,wait,1),(.36f,wait,wait,1),(1.36f,wait+SZ*(.06f*MathF.Sin(t*6)),wait,1),(1.46f,wait+front*.5f+SZ*.1f,wait,1),(hit,head,wait-front*.6f,1.7f));return worn();}
        float Gape(float t)=>.34f*Ease(t,.2f,.5f)+.66f*Ease(t,1.32f,1.46f)-(t<hit-.05f?0:Ease(t,hit-.05f,hit+.015f));
        foreach(int k in new[]{-1,1})Flesh(f,null,"Great muzzle",()=>Of("kennel muzzle "+k,p=>MathF.Max(GreatMuzzle(p),-p.Z*k),k>0?new(-.34f,-.74f,-.03f):new(-.34f,-.74f,-.74f),k>0?new(.84f,.74f,.74f):new(.84f,.74f,.03f),.0245f,p=>{float r=new Vector2(p.Y,p.Z).Length();bool brass=p.X<-.05f&&MathF.Abs(p.Y)>.5f||r>.56f||p.X>.7f&&r>.17f;bool rune=p.X>.76f&&MathF.Abs(r-.09f)<.03f||MathF.Abs(MathF.Sin(MathF.Atan2(p.Z,p.Y)*15))<.16f&&MathF.Abs(p.X-.2f)<.03f;return new(rune?1:0,brass?1:0,0);}),hide,.06f,2.56f,t=>{var hinge=new Vector3(-.16f,0,0);var turn=new Basis(SY,-k*.85f*Gape(t));return new(look*(turn*new Basis(SX,t<1.3f?.12f*MathF.Sin(t*5):0)).Scaled(Vector3.One*size),At(t)+look*(hinge-turn*hinge)*size);},.14f,.3f,(q,t)=>q.SetShaderParameter("ember",.6f+1.2f*Near(MathF.Abs(t-hit),.5f)));
        // Its two loose straps lash out, one for each boon.
        for(int j=0;j<2;j++){int jj=j;float at=j==0?one:two;float side=.74f*(j*2-1);var seal=HcChest(c,m)+face*.43f+x*(side*.7f);
            InkStroke(f,"Strap lashes",t=>{float u=Math.Clamp((t-at+.14f)/.14f,0,1);var a=At(at)+look.Y*(.5f*(jj*2-1));return a.Lerp(seal,u)+(SZ*.8f+fh*.5f)*(Crest(u)*.8f)+x*(.16f*MathF.Sin(u*9+jj));},t=>(Math.Clamp(at-.14f+Math.Max(0,t-at-.1f)*1.2f,at-.14f,at-.004f),Math.Clamp(t,at-.136f,at)),face,SZ,.12f,.6f,at-.14f,at+.3f,(new Color("ffc890"),new Color("b8683c"),new Color("3a1c10")));
            if(!s.Clean){Pop(f.Light("Boon lashed off",seal+face*.3f,2.6f,LionGold,Surface.Starburst,1),at-.01f,.18f);for(int k=0;k<6;k++){var o=x.Rotated(face,k*1.05f);var bit=Lit(f.Limb("Boon scrap",seal+o*.3f,seal+o*.55f,.13f,LionGold,Surface.Mint,kind:Shape.Cone),.6f);Arc(bit,seal+o*.4f,(foot+o*(1.0f+.1f*k)+x*side)with{Z=.06f},.4f,8);Brief(bit,at+.005f*k,.5f);}}
            else Pop(f.Light("Strap cracks",seal+face*.3f,1.5f,white,Surface.Starburst,.8f),at-.01f,.14f);
        }
        InkStroke(f,"Muzzle's road",t=>At(t)-front*.2f,t=>(Math.Clamp(t-.1f,1.46f,hit-.004f),Math.Clamp(t,1.464f,hit)),face,SZ,.2f,.2f,1.46f,hit+.16f,(white,ice,deep));
        HcBurst(c,HcWorld(m,.85f),hit,4.8f,11);Pop(f.Light("Muzzle shuts",head+face*.8f,3.8f,white,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,head+front*.5f,d,1.4f,10,ice,hit,.11f);Stagger(c,m,hit,d,.34f,.3f,1.0f);HcLamp(f.Hub("Muzzle lamp",head+fh*1.3f),c,ice,4,.8f,hit-.02f,2.3f);
        // What it was about to say stays inside.
        for(int j=0;j<5;j++){int jj=j;float at=1.72f+.09f*j;var hub=f.Hub("Word kept in",default);HcSpan(hub,at,at+.34f,.05f);hub.Animate=(p,l)=>{float u=Math.Clamp(l/.3f,0,1);p.Node.Position=At(at+l)+look*new Vector3(.35f+.2f*Crest(u),.16f*(jj%3-1),.1f*(jj%2)-.18f*u);p.Node.Basis=Turned(p,new Basis(SZ,l*8+jj));};HcSpan(On(Lit(f.Add("Word",Shape.Torus,default,.17f,.17f,j%2==0?ice:white,Surface.Mint),.7f),hub),at,at+.34f,.05f);}
        return 0;
    }

    // ── Unleashed · the collar that breaks its stake ─────────────────────────
    static float SpikedCollar(Vector3 p)
    {
        // A ring in the XY plane, hinged at -X. Teeth inside, spikes outside.
        float a=MathF.Atan2(p.Y,p.X);float r=new Vector2(p.X,p.Y).Length();float d=MathF.Max(MathF.Abs(r-.6f)-.06f,MathF.Abs(p.Z)-.14f)*.85f;foreach(float z in new[]{-.13f,.13f})d=Join(d,Hoop(p,new(0,0,z),SZ,.61f,.04f),.02f);
        float cell=MathF.PI/6;float b=(MathF.Floor(a/cell)+.5f)*cell;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);d=Join(d,Rod(p,o*.64f,o*.95f,.085f,.006f),.02f);d=Join(d,Rod(p,o*.56f,o*.32f,.07f,.006f),.02f);return Join(d,Rod(p,new(-.66f,0,-.17f),new(-.66f,0,.17f),.09f,.09f),.02f);
    }
    float SnappedLeash(Casting c)
    {
        c.Beats(.66f,1.3f,1.86f,2.62f);
        const float gain=.46f,snap=1.24f,hit=1.6f,home=1.94f;
        var f=WakeRoom(c,2.8f);var s=FelpackStudy!;int m=s.Foe;var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var foot=HcFoot(c,m);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id);var d=((foot-self)with{Z=0}).Normalized();
        var iron=Court(new("465450"),new("8c9c7c"),FelGreen,.7f,.2f,.02f,1.3f);var links=Court(new("7c8c84"),KennelBrass,FelGreen,.4f,.2f,.02f,1.4f);
        // The foe is given immunity.
        var seal=chest+face*.35f;float last=s.Resisted?2.72f:hit;
        ShellSeal(f,c,m,gain,last,true);
        HcGrow(f.Light("Immune",chest+face*.2f,2.7f,LionGold,Surface.Corona,.7f),gain,.2f,last,.05f);Pop(f.Light("Immunity comes",seal+face*.3f,2.6f,new("fff4cc"),Surface.Starburst,1),gain-.01f,.2f);
        // The collar feels it and pulls.
        var stake=(self+d*1.15f+x*.1f)with{Z=0};var slack=stake+d*.85f+SZ*.3f;var taut=stake+d*1.75f+SZ*1.15f;
        Flesh(f,null,"Stake",()=>Of("kennel stake",p=>Join(MathF.Max(Rod(p,new(0,0,.9f),new(0,0,-.3f),.16f,.08f),p.Z-.94f),Hoop(p,new(.16f,0,.74f),SY,.12f,.035f),.02f)+.008f*MathF.Sin(p.Z*40),new(-.22f,-.22f,-.02f),new(.34f,.22f,1.0f),.0185f,p=>new(MathF.Abs(p.Z-.42f)<.03f?1:0,p.X>.17f||p.Z>.86f?1:0,0)),iron,.04f,2.5f,t=>Put(stake,Stand(d,SZ)*new Basis(SY,.14f*Ease(t,.6f,1.0f)+.02f*MathF.Sin(t*60)*Ease(t,.8f,1.1f)*(t<snap?1:0)-.3f*Tug(t,snap,.4f)),1.15f),.1f,.3f);
        Vector3 At(float t){if(t<snap)return Track(t,(.04f,slack,slack,1),(.5f,slack,slack,1),(.74f,taut,slack+SZ*.9f,1.4f))+(face*.05f+SZ*.04f)*MathF.Sin(t*47)*Ease(t,.72f,1.1f);var mouth=seal-(seal-taut).Normalized()*1.15f;if(t<hit)return Track(t,(snap,taut,taut,1),(1.48f,mouth,taut.Lerp(seal,.5f)+SZ*1.5f,1),(hit,seal,mouth,1.5f));if(s.Resisted)return Track(t,(hit,seal,seal,1),(2.1f,(foot-d*1.5f+fh*.6f)with{Z=.18f},seal-d*1.6f+SZ*.9f,1));return Track(t,(hit,seal,seal,1),(1.78f,seal,seal,1),(2.12f,(foot-d*.9f+fh*1.0f)with{Z=.18f},seal+fh*.8f+SZ*.4f,1.2f));}
        Basis Way(float t){var lean=SZ*.8f+fh*.6f;var a=Stand(d,(lean-d*lean.Dot(d)).Normalized());var go=(seal-taut).Normalized();var b=Stand((go+x*.001f).Normalized(),(face-go*go.Dot(face)).Normalized());var g=Stand(d,SZ);float u=Ease(t,snap,1.42f),v=Ease(t,1.82f,2.1f);if(s.Resisted)v=Ease(t,hit,2.05f);var q=a.GetRotationQuaternion().Normalized().Slerp(b.GetRotationQuaternion().Normalized(),u).Normalized().Slerp(g.GetRotationQuaternion().Normalized(),v).Normalized();return new(q);}
        float Open(float t)=>.95f*Ease(t,snap+.04f,1.44f)*(1-Ease(t,hit-.06f,hit+.01f))+(s.Resisted?.5f*Ease(t,hit+.01f,hit+.12f):0);
        foreach(int k in new[]{-1,1})Flesh(f,null,"Spiked collar",()=>Of("kennel collar "+k,p=>MathF.Max(SpikedCollar(p),-p.Y*k),k>0?new(-1.0f,-.03f,-.28f):new(-1.0f,-1.0f,-.28f),k>0?new(1.0f,1.0f,.28f):new(1.0f,.03f,.28f),.0265f,p=>{float r=new Vector2(p.X,p.Y).Length();float a=MathF.Atan2(p.Y,p.X);return new(r>.55f&&r<.68f&&MathF.Abs(MathF.Sin(a*9))<.2f&&MathF.Abs(p.Z)<.07f?1:0,r>.72f||r<.5f?1:0,0);}),iron,.04f,2.6f,t=>{var h=Way(t);var hinge=new Vector3(-.66f,0,0);var turn=new Basis(SZ,k*.9f*Open(t));float q=1.0f*(t>=hit&&!s.Resisted?1-.3f*Ease(t,hit,hit+.12f):1);return new((h*turn).Scaled(Vector3.One*q),At(t)+h*(hinge-turn*hinge)*q);},.1f,.3f,(q,t)=>q.SetShaderParameter("ember",.4f+1.3f*Ease(t,.6f,1.1f)*(1-Ease(t,1.8f,2.2f))));
        for(int j=0;j<8;j++){int jj=j;float u=(j+.5f)/8;Flesh(f,null,"Leash",LinkMesh,links,.06f,snap+.7f,t=>{var a=stake+SZ*.86f+d*.24f;var b=At(MathF.Min(t,snap))-d*.66f;var twist=jj%2==0?face:SZ;if(t<snap){float len=(b-a).Length();float sag=.4f*(1-Ease(t,.5f,.74f));Vector3 P(float w)=>a.Lerp(b,w)-SZ*(sag*Crest(w));var way=(P(u+.05f)-P(u-.05f)).Normalized();return new(Stand(way,(twist-way*way.Dot(twist)).Normalized())*Basis.FromScale(new Vector3(len/8/.36f,1,1)*1.1f),P(u));}
            float l=t-snap;var o=a.Lerp(b,u);bool tail=jj<4;var p2=tail?o-d*(1.1f*l*(jj+1)*.5f)+SZ*(1.3f*l*(jj+1)*.4f-4f*l*l):o+d*(2.2f*l)+x*(1.6f*(jj-5.5f)*l)+SZ*(2.4f*l-4.5f*l*l);p2.Z=MathF.Max(.08f,p2.Z);return Put(p2,Stand(d,SZ).Rotated(x,l*(12+jj)),1.1f);},.08f,.25f);}
        Pop(f.Light("Leash breaks",stake.Lerp(taut,.55f)+SZ*.4f+face*.4f,3.0f,FelWhite,Surface.Starburst,1),snap-.01f,.18f);Slivers(f,stake.Lerp(taut,.55f)+SZ*.4f,d,1.1f,8,KennelBrass,snap,.1f);GraveDust(f,stake,.05f,.5f,FelGreen);TurfKick(f,stake+d*.3f,.72f,5,.6f);
        InkStroke(f,"Collar's road",t=>At(t),t=>(Math.Clamp(t-.13f,snap,hit-.004f),Math.Clamp(t-.02f,snap+.004f,hit)),face,SZ,.16f,.22f,snap,hit+.18f,(FelWhite,FelGreen,FelDeep));
        HcBurst(c,HcWorld(m,.95f),hit,3.4f,7);Pop(f.Light(s.Resisted?"Collar rebounds":"Immunity crushed",seal+face*.5f,s.Resisted?2.4f:3.6f,s.Resisted?LionGold:FelWhite,Surface.Starburst,1),hit-.01f,.2f);Stagger(c,m,hit,d,.12f,.16f,.7f);
        if(!s.Resisted){for(int j=0;j<10;j++){var o=x.Rotated(face,j*.628f);var bit=Lit(f.Limb("Immunity scrap",seal+o*.3f,seal+o*.6f,.15f,j%2==0?LionGold:new("fff4cc"),Surface.Mint,kind:Shape.Cone),.6f);Arc(bit,seal+o*.45f,(foot+o*(1.1f+.1f*(j%4)))with{Z=.06f},.6f,8);Brief(bit,hit+.004f*j,.6f);}}
        var hurt=HcChest(c,c.Who.Id);for(int j=0;j<3;j++){int jj=j;InkStroke(f,"Wind in its sails",t=>{float u=Math.Clamp((t-hit)/(home-hit),0,1);return seal.Lerp(hurt,u)+(SZ*1.0f+x*(.6f*(jj-1)))*Crest(u);},t=>(Math.Clamp(t-.1f,hit,home-.004f),Math.Clamp(t,hit+.004f,home)),face,SZ,.09f,.2f,hit,home+.18f,(FelWhite,FelGreen,FelDeep));}
        Pop(f.Light("Keeper quickens",hurt+face*.6f,2.6f,FelGreen,Surface.Starburst,1),home-.01f,.2f);
        return 0;
    }

    // ── Soul Feed · the bowl ─────────────────────────────────────────────────
    static float HoundBowl(Vector3 p)
    {
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float wall=.72f+.3f*MathF.Pow(Math.Clamp((p.Z-.18f)/.55f,0,1),.6f);float d=MathF.Max(MathF.Abs(r-wall)-.055f,MathF.Abs(p.Z-.46f)-.28f)*.7f;d=Join(d,MathF.Max(r-.74f,MathF.Abs(p.Z-.22f)-.05f)*.8f,.05f);d=Join(d,Hoop(p,new(0,0,.74f),SZ,1.02f,.075f),.03f);
        float cell=MathF.Tau/12;float b=(MathF.Floor(a/cell)+.5f)*cell;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);d=Join(d,Rod(p,o*1.04f+SZ*.78f,o*1.1f+SZ*1.02f,.06f,.006f),.02f);
        for(int j=0;j<4;j++){var w=SX.Rotated(SZ,j*1.571f+.785f);d=Join(d,Chain(p,.04f,(w*.72f+SZ*.3f,.12f),(w*.98f+SZ*.24f,.1f),(w*1.04f+SZ*.07f,.09f)),.05f);for(int k=-1;k<2;k++){var e=w.Rotated(SZ,.11f*k);d=Join(d,Rod(p,e*1.08f+SZ*.07f,e*1.26f+SZ*.02f,.05f,.006f),.02f);}}
        return d;
    }
    static float SoulForm(Vector3 p)
    {
        // A face at the front along +X and a tail that thins out behind.
        float d=Join(Egg(p,new(.1f,0,0),new(.32f,.27f,.3f)),Chain(p,.05f,(new(0,0,-.02f),.22f),(new(-.45f,.05f,.02f),.15f),(new(-.85f,-.05f,.08f),.09f),(new(-1.3f,.06f,.04f),.008f)),.08f);foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(.36f,.11f*k,.07f),new(.09f,.065f,.08f)),.02f);d=Join(d,Chain(p,.03f,(new(-.05f,.2f*k,-.05f),.07f),(new(-.4f,.36f*k,-.12f),.045f),(new(-.7f,.32f*k,-.06f),.006f)),.05f);}return Bite(d,Egg(p,new(.4f,0,-.12f),new(.08f,.06f,.1f)),.02f);
    }
    float SoulBowl(Casting c)
    {
        c.Beats(.66f,1.3f,1.86f,2.62f);
        const float hold=1.24f,hit=1.6f,home=2.02f;
        var f=WakeRoom(c,2.8f);var s=FelpackStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color pale=new("fff6da"),gold=new("ffcf6a"),deep=new("6a3a10"),mist=new("cfe8ff");
        var iron=Court(new("3e3632"),new("b0905e"),gold,.55f,.2f,.02f,1.3f);var soul=Court(new("cfe2ee"),new("fff2d0"),mist,.9f,.05f,.012f,.8f);
        var self=HcFoot(c,c.Who.Id);var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var lead=((mid-self)with{Z=0}).Normalized();var spot=(self+lead*2.5f)with{Z=0};const float size=1.0f;var lip=spot+SZ*(.82f*size);
        Flesh(f,null,"Feeding bowl",()=>Of("kennel bowl",HoundBowl,new(-1.34f,-1.34f,-.04f),new(1.34f,1.34f,1.06f),.0385f,p=>{float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);bool rune=r is >.8f and <1.1f&&p.Z is >.4f and <.62f&&MathF.Abs(MathF.Sin(a*8)*MathF.Cos(p.Z*22))>.72f;return new(rune?1:0,p.Z>.7f||p.Z<.12f&&r>.9f?1:0,0);}),iron,.04f,2.62f,t=>{float drop=t<.3f?2.2f*(1-MathF.Pow(Math.Clamp((t-.04f)/.26f,0,1),2)):.16f*MathF.Abs(MathF.Sin((t-.3f)*16))*MathF.Exp(-9*(t-.3f));return Put(spot+SZ*drop,new Basis(SZ,.3f)*new Basis(SX,.07f*MathF.Sin((t-.3f)*22)*MathF.Exp(-6*MathF.Max(0,t-.3f))*(t>.3f?1:0)),size);},.06f,.3f,(q,t)=>q.SetShaderParameter("ember",.45f+1.2f*Ease(t,1.9f,2.1f)));
        GraveDust(f,spot,.3f,1.1f,gold);TurfKick(f,spot,.3f,7,1.1f);Pop(f.Light("Bowl set down",spot+SZ*.3f+face*.3f,2.2f,gold,Surface.Starburst,.8f),.29f,.14f);
        Fluid(f,null,"Souls in the bowl",spot+SZ*(.42f*size),()=>Turnery([(0,.05f),(.45f,.05f),(.85f,.03f),(.96f,0)],56,.03f,8),1.0f,2.6f,(q,t)=>{q.SetShaderParameter("deep",new Color("4a7ca0"));q.SetShaderParameter("pale",new Color("e8f6ff"));q.SetShaderParameter("body",.95f);q.SetShaderParameter("lift",.25f*Ease(t,hit,home+.1f)*(1-Ease(t,2.2f,2.6f)));q.SetShaderParameter("fall",Ease(t,1.0f,1.2f)*(1-Ease(t,2.4f,2.6f)));q.SetShaderParameter("grain",new Vector2(9,3));q.SetShaderParameter("speed",2.2f);});
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=((foot-spot)with{Z=0}).Normalized();var side=SZ.Cross(d);float lag=.05f*row;
            // Three strands of light plaited into one line, from the bowl to the chest.
            Vector3 Line(float u,int j,float t){float turn=u*13f-t*7+j*2.094f;float wide=.2f*Crest(Math.Clamp(u*1.02f,0,1))+.02f;float slack=t<1.36f?1:1-.75f*Ease(t,1.36f,1.5f);return lip.Lerp(chest,u)+SZ*(1.15f*slack*Crest(u))+(side*MathF.Cos(turn)+SZ*MathF.Sin(turn))*wide;}
            for(int j=0;j<3;j++){int jj=j;float now=0;InkStroke(f,"Plaited light",u=>Line(Math.Clamp(u,0,1),jj,now),t=>{now=t;float a=Ease(t,.7f+lag,hold);return(t<hit?0:Math.Clamp((t-hit)/.3f,0,.99f)*0,Math.Clamp(a*(t<hit?1:1-Ease(t,hit+.04f,home)),.004f,1));},face,SZ,.07f,9f,.7f+lag,home+.03f,(j==1?gold:j==0?mist:new Color("8ab8ff"),j==1?gold:mist,deep));}
            Pop(f.Light("Plait takes hold",chest+face*.5f,1.9f,gold,Surface.Starburst,1),hold-.01f,.16f);
            // At 1.6 it comes away with something on the end.
            Vector3 Soul(float t){float u=Math.Clamp((t-hit)/(home-hit),0,1);u=u*u*(2-u);var a=chest+SZ*.2f+face*.4f;return a.Lerp(lip+SZ*.1f,u)+(SZ*(1.5f+.4f*rr)+side*(.5f*(rr*2-1)))*Crest(u);}
            Flesh(f,null,"Soul drawn",()=>Of("kennel soul",SoulForm,new(-1.36f,-.46f,-.36f),new(.5f,.46f,.36f),.0265f,p=>new(MathF.Abs(MathF.Sin(p.X*8+3*MathF.Sin(p.Y*7)))<.1f&&p.X<.1f?.8f:.06f,p.X>.2f?1:0,p.X>.26f&&(new Vector2(MathF.Abs(p.Y)-.11f,p.Z-.07f).Length()<.075f||new Vector2(p.Y/.7f,p.Z+.12f).Length()<.09f)?.95f:0)),soul,hit-.012f,home+.04f,t=>{var w=(Soul(MathF.Min(t,home-.03f)+.03f)-Soul(MathF.Min(t,home-.03f)));if(w.Length()<.001f)w=-d;w=w.Normalized();var look=(fh*.75f+w).Normalized().Lerp(w,Ease(t,1.72f,1.9f)).Normalized();return Put(Soul(t),Stand(look,(SZ-look*look.Z).Normalized())*new Basis(SX,.2f*MathF.Sin(t*14)),(1.0f+.25f*Near(MathF.Abs(t-hit-.1f),.2f))*(1-.65f*Ease(t,home-.12f,home+.03f)));},.01f,.03f,(q,t)=>q.SetShaderParameter("ember",.5f+.8f*Near(MathF.Abs(t-hit),.4f)));
            InkStroke(f,"Soul's wake",t=>Soul(t),t=>(Math.Clamp(t-.16f,hit,home-.004f),Math.Clamp(t-.06f,hit+.004f,home)),face,SZ,.15f,.22f,hit,home+.2f,(pale,mist,new Color("3a5a80")));
            HcBurst(c,HcWorld(m),hit,4.4f,9);Pop(f.Light("Soul torn",chest+face*.7f,3.4f,pale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+face*.3f,-d,1.3f,8,mist,hit,.1f);Stagger(c,m,hit,-d,.36f,.32f,.95f);HcLamp(f.Hub("Soul lamp",chest+fh*1.1f),c,mist,4,.8f,hit-.02f,2.1f);
        }
        // Fed.
        Pop(f.Light("Bowl fills",lip+face*.3f,3.4f,pale,Surface.Starburst,1),home-.01f,.2f);HcLamp(f.Hub("Bowl lamp",lip+SZ*.9f),c,gold,5,.8f,home,2.5f);for(int j=0;j<9;j++){var o=SX.Rotated(SZ,j*.698f);var drop=Lit(f.Ovoid("Spilled light",lip,SZ,.13f,.2f,j%2==0?mist:gold,Surface.Plain),.7f);Arc(drop,lip+o*.5f,(spot+o*(1.6f+.1f*(j%3)))with{Z=.06f},.9f,8);Brief(drop,home+.004f*j,.42f);}
        int[] fed=[c.Who.Id,s.Other];for(int i=0;i<2;i++){int ii=i;var to=HcChest(c,fed[i]);float at=home+.03f,end=2.24f;for(int j=0;j<3;j++){int jj=j;InkStroke(f,"Feeding",t=>{float u=Math.Clamp((t-at)/(end-at),0,1);return lip.Lerp(to,u)+(SZ*(.9f+.25f*jj)+x*(.3f*(jj-1)))*Crest(u);},t=>(Math.Clamp(t-.1f,at,end-.004f),Math.Clamp(t,at+.004f,end)),face,SZ,.09f,.2f,at,end+.2f,(pale,gold,deep));}
            Pop(f.Light("Fed",to+face*.5f,2.6f,gold,Surface.Starburst,1),end-.01f,.2f);GreenRise(f,c,fed[i],end+.02f+.04f*i);}
        return 0;
    }

    // ── Iron Leash · the windlass ────────────────────────────────────────────
    static float WindlassFrame(Vector3 p)
    {
        // The drum's axle lies along Y at Z 1.0.
        float d=1e9f;foreach(int k in new[]{-1,1}){foreach(int j in new[]{-1,1})d=Join(d,Rod(p,new(.62f*j,.72f*k,.06f),new(.0f,.6f*k,1.16f),.11f,.1f),.03f);d=Join(d,Slab(p,new(0,.74f*k,.08f),new(.86f,.12f,.085f),.03f),.03f);d=Join(d,Hoop(p,new(0,.6f*k,1.0f),SY,.13f,.06f),.02f);d=Join(d,Rod(p,new(0,.6f*k,1.16f),new(0,.62f*k,1.52f),.09f,.006f),.03f);}
        return Join(d,Rod(p,new(-.5f,-.7f,.26f),new(-.5f,.7f,.26f),.07f,.07f),.03f);
    }
    static float WindlassDrum(Vector3 p)
    {
        float r=new Vector2(p.X,p.Z).Length(),a=MathF.Atan2(p.Z,p.X);float d=MathF.Max(r-.3f-.028f*MathF.Cos(p.Y*36),MathF.Abs(p.Y)-.42f)*.8f;foreach(int k in new[]{-1,1})d=Join(d,MathF.Max(r-.46f-(k>0?.045f*(Frac(a*14/MathF.Tau)-.5f):0),MathF.Abs(p.Y-.45f*k)-.05f)*.8f,.02f);
        d=Join(d,MathF.Max(r-.07f,MathF.Abs(p.Y)-.86f),.02f);d=Join(d,Rod(p,new(0,.84f,0),new(.44f,.88f,0),.06f,.055f),.02f);return Join(d,Rod(p,new(.44f,.86f,0),new(.44f,1.16f,0),.055f,.065f),.02f);
    }
    static float PlaitedLeash(Vector3 p)
    {
        // One length of three-strand plait along X, from -.3 to .3.
        float d=1e9f;for(int j=0;j<3;j++){float a=p.X*10.472f+j*2.094f;d=Join(d,(new Vector2(p.Y-.075f*MathF.Sin(a),p.Z-.04f*MathF.Sin(a*2)).Length()-.062f)*.75f,.01f);}return MathF.Max(d,MathF.Abs(p.X)-.31f);
    }
    float IronLeash(Casting c)
    {
        c.Beats(.66f,1.3f,1.86f,2.62f);
        const float grab=.98f,hit=1.6f;
        var f=WakeRoom(c,2.8f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id);var d=((foot-self)with{Z=0}).Normalized();Color violet=new("b07aff"),pale=new("f4eaff"),deep=new("26124a");
        var wood=Court(new("4a3228"),new("66707e"),violet,.5f,.2f,.02f,1.4f);var strap=Court(new("74442e"),new("b8874a"),violet,.45f,.15f,.012f,1.0f);var iron=Court(new("525c74"),new("98a4c0"),violet,.7f,.2f,.02f,1.3f);
        var spot=(self+d*1.7f)with{Z=0};var look=Stand(d,SZ);var axle=spot+SZ*1.0f;var lead=axle+SZ*.3f+d*.1f;var neck=crown-SZ*.58f;float reach=(neck-lead).Length();
        float Drop(float t)=>-2.0f*(1-Ease(t,.04f,.3f));
        Flesh(f,null,"Windlass",()=>Of("kennel windlass",WindlassFrame,new(-.9f,-.9f,-.02f),new(.9f,.9f,1.56f),.0325f,p=>new(p.Z is >.3f and <.9f&&MathF.Abs(MathF.Sin(p.Z*21))<.1f?.8f:0,p.Z<.18f||p.Z>1.2f||new Vector2(p.X,p.Z-1).Length()<.2f?1:0,0)),wood,.04f,2.62f,t=>Put(spot+SZ*Drop(t),look*new Basis(SY,.08f*Tug(t,hit,.5f)),1),.04f,.3f);
        float Turn(float t)=>t<grab?9f*Ease(t,.5f,grab):t<1.3f?9:t<hit?9-1.6f*Ease(t,1.3f,1.44f):7.4f-8.5f*Ease(t,hit,2.0f);
        Flesh(f,null,"Drum",()=>Of("kennel drum",WindlassDrum,new(-.54f,-.92f,-.54f),new(.54f,1.24f,.54f),.0285f,p=>{float r=new Vector2(p.X,p.Z).Length();return new(MathF.Abs(MathF.Abs(p.Y)-.45f)<.06f&&r is >.3f and <.37f?1:0,MathF.Abs(p.Y)<.4f?0:1,0);}),strap,.04f,2.62f,t=>Put(axle+SZ*Drop(t),look*new Basis(SY,Turn(t)),1),.04f,.3f);GraveDust(f,spot,.05f,1.0f,violet);HcGrow(f.Floor("Windlass bed",spot+SZ*.05f,2.2f,SodDark,Surface.Fracture,1),.05f,.12f,2.5f,.35f);
        var Neck=OnBody(c,m,neck);Vector3 End(float t)=>t<grab?Track(t,(.5f,lead+d*.3f,lead,1),(grab,neck,lead.Lerp(neck,.5f)+SZ*1.9f,.85f)):Neck();
        Vector3 Line(float u,float t){var a=lead;var b=End(t);float sag=t<grab?-.55f*Crest((t-.5f)/(grab-.5f)):t<1.3f?.85f*Ease(t,grab,1.16f):.85f*(1-Ease(t,1.3f,1.42f));float hum=t>1.4f&&t<hit?.05f*MathF.Sin(t*110)*MathF.Sin(u*MathF.PI*2):0;if(t>hit+.34f)sag=.5f*Ease(t,hit+.34f,2.2f);return a.Lerp(b,u)-SZ*(sag*Crest(u)-hum);}
        const int n=13;for(int j=0;j<n;j++){int jj=j;float u=(j+.5f)/n;Flesh(f,null,"Plaited leash",()=>Of("kennel plait",PlaitedLeash,new(-.32f,-.16f,-.13f),new(.32f,.16f,.13f),.0165f,p=>new(0,MathF.Sin(p.X*10.472f)*p.Y>.05f?.7f:0,0)),strap,.5f,2.5f,t=>{var a=Line(u-.5f/n,t);var b=Line(u+.5f/n,t);var way=b-a;float l=way.Length();if(l<.01f)return Put(a,Basis.Identity,.01f);way/=l;return new(Stand(way,(face-way*way.Dot(face)).Normalized())*Basis.FromScale(new Vector3(l/.6f*1.03f,1.25f,1.25f)),(a+b)*.5f);},.03f,.24f,(q,t)=>q.SetShaderParameter("ember",.3f+1.6f*Ease(t,1.3f,1.44f)*(1-Ease(t,hit+.1f,1.95f))));}
        // The collar has two halves and closes round the neck.
        foreach(int k in new[]{-1,1})Flesh(f,null,"Leash collar",()=>Of("kennel choke "+k,p=>{float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float q=MathF.Max(MathF.Abs(r-.44f)-.055f,MathF.Abs(p.Z)-.11f)*.85f;for(int j=0;j<4;j++){float b=(.22f+.72f*j)*k;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);q=Join(q,Egg(p,o*.5f,Vector3.One*.075f),.02f);}q=Join(q,Hoop(p,new(-.58f,0,0),SZ,.1f,.04f),.02f);return MathF.Max(q,-p.Y*k);},k>0?new(-.76f,-.03f,-.16f):new(-.76f,-.62f,-.16f),k>0?new(.62f,.62f,.16f):new(.62f,.03f,.16f),.0205f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(r>.52f&&p.X>-.45f?1:0,MathF.Abs(p.Z)>.08f||p.X<-.5f?1:0,0);}),iron,.5f,2.5f,t=>{var to=t<grab?(End(t+.02f)-End(t)).Normalized():d;if(to.Length()<.5f)to=d;var flat=(to with{Z=to.Z*.4f}).Normalized();var h=Stand(flat,(SZ-flat*flat.Z).Normalized());float open=1.0f*(1-Ease(t,grab-.05f,grab+.01f));var hinge=new Vector3(-.5f,0,0);var turn=new Basis(SZ,k*open);return new((h*turn).Scaled(Vector3.One*1.12f),End(t)+h*(hinge-turn*hinge)*1.12f);},.04f,.26f,(q,t)=>q.SetShaderParameter("ember",.6f+1.2f*Near(MathF.Abs(t-hit),.4f)));
        Pop(f.Light("Collar shuts",neck+face*.6f,2.4f,pale,Surface.Starburst,1),grab-.01f,.18f);
        InkStroke(f,"Leash goes stiff",t=>Line(Math.Clamp((t-1.36f)/.16f,0,1),1.45f)+face*.12f,t=>(Math.Clamp(t-.09f,1.36f,1.516f),Math.Clamp(t,1.364f,1.52f)),face,SZ,.12f,.18f,1.36f,1.7f,(pale,violet,deep));
        HcBurst(c,HcWorld(m,.8f),hit,5.0f,12);Pop(f.Light("Reeled short",neck+face*.8f,3.8f,pale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,neck,-d,1.5f,11,violet,hit,.12f);Stagger(c,m,hit,-d,.95f,.42f,1.05f);TurfKick(f,foot,hit+.02f,9,1.1f);HcLamp(f.Hub("Leash lamp",chest-d*.8f+fh*1.0f),c,violet,4,.9f,hit-.02f,2.3f);
        for(int j=0;j<2;j++)Scored(f,"Heels dragged",[(foot+x*(.2f*(j*2-1)))with{Z=.07f},(foot-d*.45f+x*(.22f*(j*2-1)))with{Z=.07f},(foot-d*.95f+x*(.2f*(j*2-1)))with{Z=.07f}],.12f,SodDark,hit+.02f,.14f,.95f,Surface.Plain);
        return 0;
    }
}
