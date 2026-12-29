using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Orc Raider's casts. A raid is mostly things that have to be carried: the totem, the horn, the stone, the drum, the wagon.
public partial class Valley
{
    public MarshalCase? RaidStudy;
    static readonly Color RaidIron=new("747b88"),RaidIronDark=new("3e444f"),RaidWood=new("8f6238"),RaidWoodDark=new("4c3019"),RaidBone=new("a8925f"),RaidHide=new("9a6a42"),RaidRed=new("a52a1a"),RaidBlood=new("ff4a24"),RaidStone=new("8d8a80"),RaidSoot=new("2a2020");
    static RotSkin Raided(Color body,Color second,Color glow,float ember=.45f,float metal=0,float dim=.35f,float line=.012f,float grain=4)=>new(body,second,glow,glow.Darkened(dim),ember,grain,.35f,metal,.15f,line);
    static float WheelForm(Vector3 p,float r,int spokes)
    {
        // Turns about X.
        float q=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float d=MathF.Max(MathF.Abs(q-r)-.055f,MathF.Abs(p.X)-.07f);d=Join(d,MathF.Max(MathF.Abs(q-r-.06f)-.02f,MathF.Abs(p.X)-.085f),.01f);d=Join(d,MathF.Max(q-.13f*r/.5f,MathF.Abs(p.X)-.13f),.02f);
        float w=MathF.Tau/spokes;float b=a-w*MathF.Round(a/w);d=Join(d,MathF.Max(MathF.Max(MathF.Abs(q*MathF.Sin(b))-.034f,MathF.Abs(p.X)-.04f),q-r),.02f);for(int j=0;j<8;j++){float n=j*.785f+.39f;d=Join(d,Egg(p,new(0,(r+.085f)*MathF.Cos(n),(r+.085f)*MathF.Sin(n)),new(.04f,.035f,.035f)),.01f);}return d*.9f;
    }
    static ArrayMesh RaidWheel(float r,int n)=>Of($"raid wheel {r} {n}",p=>WheelForm(p,r,n),new(-.16f,-r-.14f,-r-.14f),new(.16f,r+.14f,r+.14f),.0195f,p=>{float q=new Vector2(p.Y,p.Z).Length();return new(q<.1f&&MathF.Abs(p.X)>.09f?.8f:0,q>r+.03f?.95f:0,0);});

    // ── Fang · four tusks on a boss ──────────────────────────────────────────
    static float TuskStar(Vector3 p)
    {
        // Spins about Z.
        float d=Egg(p,default,new(.24f,.24f,.13f));d=Join(d,Hoop(p,default,SZ,.235f,.045f),.02f);d=Join(d,Rod(p,new(0,0,-.17f),new(0,0,.17f),.07f,.05f),.03f);
        for(int j=0;j<4;j++){var q=p.Rotated(SZ,-j*MathF.PI/2);d=Join(d,Chain(q,.02f,(new(.16f,0,0),.1f),(new(.46f,.0f,0),.088f),(new(.8f,.13f,0),.062f),(new(1.02f,.42f,0),.034f),(new(1.05f,.74f,0),.006f)),.02f);foreach(float x in new[]{.29f,.37f})d=Join(d,Hoop(q,new(x,.01f,0),SX,.095f,.026f),.01f);}return d;
    }
    float TuskWheel(Casting c)
    {
        c.Beats(.36f,.6f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();float sg=far.Dot(x)>0?1:-1;
        var bone=Raided(RaidBone,RaidRed,c.Main,.55f,0,.3f,.02f);const float size=.88f;
        // It winds up in the air, leans over, and saws its way in.
        var wait=chest+far*1.9f+SZ*.75f+fh*.35f;var bite=chest+far*.5f+fh*.4f+SZ*.1f;
        Vector3 At(float t){if(t<.5f)return wait+SZ*(.5f*(1-Ease(t,.06f,.3f)))+far*(.35f*Ease(t,.3f,.5f));if(t<hit){float u=(t-.5f)/(hit-.5f);return (wait+far*.35f).Lerp(bite,u*u)+SZ*(.35f*Crest(u))+fh*(.5f*Crest(u));}return bite-far*(.18f*Ease(t,hit,hit+.2f)+.26f*Tug(t,hit,.6f))-SZ*(.75f*MathF.Pow(MathF.Max(0,t-1.12f)/.4f,2)*.7f);}
        float Turn(float t)=>t<hit?22*t*t+4*t:22*hit*hit+4*hit+2.6f*(1-MathF.Exp(-6*(t-hit)));
        Basis Plane(float t)=>new Basis(far,.35f*MathF.Sin(t*5)*(t<hit?1:0))*new Basis(SZ,.35f)*Stand((-far).Normalized(),fh)*new Basis(SZ,sg*Turn(t));
        Flesh(f,null,"Tusk wheel",()=>Of("tusk wheel",TuskStar,new(-1.1f,-1.1f,-.2f),new(1.1f,1.1f,.2f),.0235f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(r<.1f?1f:r>.62f&&MathF.Sin(r*34)>.55f?.75f:0,r is >.25f and <.4f?.95f:0,r<.24f&&r>.12f?.55f:0);}),bone,.05f,1.5f,t=>Put(At(t),Plane(t),size),.12f,.22f,(q,t)=>q.SetShaderParameter("ember",.35f+.7f*Ease(t,.3f,.6f)+.9f*Near(MathF.Abs(t-hit),.16f)));
        for(int j=0;j<4;j++){int jj=j;InkStroke(f,"Tusk arc",t=>At(t)+Plane(t)*(new Vector3(1.0f,.62f,0)*size).Rotated(SZ,jj*MathF.PI/2),t=>(Math.Clamp(t-.075f,.34f,hit-.004f),Math.Clamp(t,.344f,hit)),face,SZ,.055f,.16f,.34f,hit+.16f,(c.Light,c.Main,RaidSoot));}
        var spot=bite-far*.2f+face*.3f;HcBurst(c,HcWorld(m),hit,3.6f,8);Pop(f.Light("Tusks bite",spot,3.3f,c.Light,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,spot,-far,1.3f,8,RaidBone,hit,.11f);Stagger(c,m,hit,-far,.26f,.2f,.6f);HcLamp(f.Hub("Tusk lamp",spot),c,c.Light,6,2f,hit-.02f,1.1f);
        // The cord it was bound with comes loose and runs home.
        var post=HcCrown(c,c.Who.Id)+SZ*.5f;for(int k=0;k<3;k++){int kk=k;float go=.88f+.07f*k;InkStroke(f,"Red cord",t=>{float u=Math.Clamp((t-go)/.36f,0,1);return bite.Lerp(post,u)+SZ*((1.0f+.25f*kk)*Crest(u))+x*(.16f*MathF.Sin(u*11+kk*2));},t=>(Math.Clamp(t-.12f,go,go+.355f),Math.Clamp(t,go+.004f,go+.36f)),face,SZ,.06f,.2f,go,go+.5f,(c.Light,RaidBlood,RaidRed));}
        return 0;
    }

    // ── Rally · the totem ────────────────────────────────────────────────────
    static float TotemFace(Vector3 p,int k)
    {
        // Looks along +X. Each block is a cask with a head cut out of it.
        float r=new Vector2(p.X,p.Y).Length();float d=MathF.Max(r-.37f-.02f*MathF.Cos(MathF.Atan2(p.Y,p.X)*8),MathF.Abs(p.Z)-.33f)*.85f;d=Join(d,Hoop(p,new(0,0,.32f),SZ,.36f,.05f),.02f);d=Join(d,Hoop(p,new(0,0,-.32f),SZ,.36f,.05f),.02f);
        foreach(int s in new[]{-1,1}){d=Bite(d,Egg(p,new(.36f,s*.17f,.09f),new(.13f,.1f,.065f)),.015f);d=Join(d,Egg(p,new(.31f,s*.17f,.08f),new(.05f,.065f,.045f)),.005f);d=Join(d,Rod(p,new(.4f,s*.05f,k==2?.16f:.13f),new(.34f,s*.3f,.22f),.055f,.045f),.03f);}
        if(k==0){d=Join(d,Slab(p,new(.46f,0,-.05f),new(.2f,.12f,.075f),.05f),.05f);d=Join(d,Egg(p,new(.66f,0,-.0f),new(.06f,.08f,.05f)),.02f);d=Join(d,Slab(p,new(.42f,0,-.25f),new(.17f,.1f,.04f),.03f),.04f);foreach(int s in new[]{-1,1}){d=Join(d,Rod(p,new(.6f,s*.08f,-.1f),new(.61f,s*.08f,-.22f),.034f,.006f),.01f);d=Join(d,Rod(p,new(-.02f,s*.32f,.22f),new(-.08f,s*.52f,.5f),.13f,.03f),.04f);}}
        else if(k==1){d=Join(d,Egg(p,new(.42f,0,.0f),new(.1f,.09f,.1f)),.04f);d=Join(d,Slab(p,new(.4f,0,-.22f),new(.1f,.24f,.09f),.06f),.05f);d=Bite(d,Slab(p,new(.48f,0,-.13f),new(.12f,.19f,.03f),.02f),.01f);foreach(int s in new[]{-1,1}){d=Join(d,Chain(p,.02f,(new(.47f,s*.17f,-.18f),.06f),(new(.56f,s*.2f,-.02f),.05f),(new(.55f,s*.19f,.16f),.008f)),.02f);d=Join(d,Rod(p,new(0,s*.36f,.02f),new(-.1f,s*.62f,.12f),.09f,.025f),.03f);}}
        else{d=Join(d,Chain(p,.03f,(new(.36f,0,.06f),.13f),(new(.56f,0,.02f),.1f),(new(.68f,0,-.14f),.02f)),.04f);d=Join(d,Rod(p,new(.36f,0,-.16f),new(.52f,0,-.19f),.08f,.02f),.04f);for(int j=-2;j<=2;j++)d=Join(d,Rod(p,new(-.05f,j*.1f,.3f),new(-.3f,j*.2f,.74f-.05f*MathF.Abs(j)),.065f,.02f),.02f);foreach(int s in new[]{-1,1})for(int j=0;j<3;j++)d=Join(d,Rod(p,new(-.05f,s*.33f,.2f-.16f*j),new(-.22f,s*(.95f-.16f*j),.3f-.24f*j),.075f,.025f),.03f);}
        return d;
    }
    static ArrayMesh TotemMesh(int k)=>Of("raid totem "+k,p=>TotemFace(p,k),new(-.42f,-1.04f,-.42f),new(.76f,1.04f,.82f),.0245f,p=>new(p.X>.24f&&new Vector2(MathF.Abs(p.Y)-.17f,p.Z-.08f).Length()<.06f?1f:p.X>.36f&&p.Z<-.1f&&p.Z>-.19f&&MathF.Abs(p.Y)<.2f?.8f:0,k switch{0=>p.X>.3f&&p.Z<.03f?.7f:MathF.Abs(p.Z)>.28f?.95f:0,1=>p.X>.45f&&MathF.Abs(p.Y)>.12f?.95f:MathF.Abs(p.Z)>.28f?.95f:0,_=>MathF.Abs(p.Y)>.6f||p.Z>.55f||MathF.Abs(p.Z)>.28f&&p.Z<.4f?.95f:0},0));
    float RaidTotem(Casting c)
    {
        c.Beats(.5f,.84f,1.34f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.06f);var s=RaidStudy!;int home=c.Who.Id;var face=HcCam(c);var d=WatchWay(c,s.Foe);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Select(q=>HcFoot(c,q)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var post=(mid+d*2.0f)with{Z=0};
        Color hot=RaidBlood,white=new("ffe0b8");RotSkin[] coat=[Raided(new("8a6a4a"),RaidRed,hot,.35f,0,.25f),Raided(new("6f7f45"),RaidBone,hot,.35f,0,.25f),Raided(new("a07a3c"),RaidRed,hot,.35f,0,.25f)];
        // Up out of the turf, one head at a time. Each finds its man and turns to him.
        for(int k=0;k<3;k++){int kk=k;float at=.04f+.1f*k;int who=c.Marks[k%c.Marks.Length];var look=((HcFoot(c,who)-post)with{Z=0}).Normalized();float seat=.34f+.68f*k;float goal=MathF.Atan2(fh.Cross(look).Z,fh.Dot(look));
            Vector3 Seat(float t)=>post+SZ*(seat-2.3f*(1-Ease(t,at,at+.3f)))+look*(.1f*Near(MathF.Abs(t-hit),.12f));
            Basis Look(float t){float turn=goal*Ease(t,.5f+.09f*kk,.74f+.09f*kk);float shake=t>hit&&t<1.4f?.05f*MathF.Sin(t*60)*MathF.Exp(-7*(t-hit)):0;return Stand(fh.Rotated(SZ,turn+shake+.5f*(1-Ease(t,at,at+.36f))),SZ);}
            Flesh(f,null,"Totem head",()=>TotemMesh(kk),coat[k],at,1.9f,t=>Put(Seat(t),Look(t),1.02f),.06f,.28f,(q,t)=>q.SetShaderParameter("ember",.05f+.5f*Ease(t,.52f+.09f*kk,.66f+.09f*kk)+.7f*Near(MathF.Abs(t-hit),.14f)));
            Pop(f.Light("Totem wakes",post+SZ*seat+fh*.5f,1.5f,hot,Surface.Corona,.9f),.56f+.09f*k,.24f);
            // The shout is fire, and it goes to one man.
            var mouth=post+SZ*(seat-.1f)+look*.6f;var chest=HcChest(c,who);for(int b=0;b<4;b++){int bb=b;InkStroke(f,"Totem shout",t=>{float u=Math.Clamp((t-.86f)/.19f,0,1);var side=look.Cross(SZ);return mouth.Lerp(chest,u)+(side*MathF.Cos(bb*1.57f+u*5)+SZ*MathF.Sin(bb*1.57f+u*5))*(.24f*MathF.Sin(u*MathF.PI));},t=>(Math.Clamp(t-.13f,.86f,hit-.004f),Math.Clamp(t,.864f,hit)),face,SZ,.085f,.2f,.86f,hit+.2f,(white,hot,RaidRed));}
            var foot=HcFoot(c,who);Pop(f.Light("Shout lands",chest+face*.6f,2.6f,white,Surface.Starburst,.95f),hit-.01f,.18f);Brief(f.Floor("Shout ring",foot+SZ*.06f,2.6f,hot,Surface.Wave,.9f),hit,.44f,.3f);Stagger(c,who,hit,look,.12f,-.12f,.45f);for(int j=0;j<7;j++){float a=j*.9f;var o=SX.Rotated(SZ,a);HcGrow(Lit(f.Limb("War flame",foot+o*.72f+SZ*.03f,foot+o*.86f+SZ*(.45f+.16f*(j%3)),.12f,j%2==0?hot:white,Surface.Flame,kind:Shape.Cone),.8f),hit+.02f+.012f*j,.09f,1.84f,.25f);}
            }
        GraveDust(f,post,.05f,.9f,RaidHide);TurfKick(f,post with{Z=.05f},.07f,9,1.1f);HcGrow(f.Floor("Totem earth",post+SZ*.04f,2.7f,SodDark,Surface.Fracture,1),.04f,.18f,1.92f,.3f);HcLamp(f.Hub("Totem lamp",post+SZ*1.1f+fh*.9f),c,hot,4.5f,.9f,.5f,1.7f);
        for(int j=0;j<6;j++){var o=SX.Rotated(SZ,j*1.047f);var stone=f.Ovoid("Totem stone",post+o*.62f+SZ*.1f,(o+SZ*.4f).Normalized(),.24f,.32f,j%2==0?RaidStone:RaidStone.Darkened(.25f),Surface.Masonry);HcGrow(stone,.14f+.02f*j,.1f,1.86f,.25f);}
        return 0;
    }

    // ── Hooked Axe · the axe with a jaw ──────────────────────────────────────
    static float WolfAxeHead(Vector3 p)
    {
        // The haft runs down Z. The wolf looks along +X, flat as a blade.
        float d=Chain(p,.02f,(new(0,0,.95f),.06f),(new(.0f,0,.2f),.062f),(new(-.05f,0,-.7f),.062f),(new(-.02f,0,-1.45f),.07f))+.008f*MathF.Sin(p.Z*46);foreach(float z in new[]{.98f,.36f,-.65f,-1.4f})d=Join(d,Hoop(p,new(z<-.5f?-.04f:0,0,z),SZ,.07f,.035f),.015f);d=Join(d,Rod(p,new(-.02f,0,-1.45f),new(0,0,-1.72f),.06f,.008f),.02f);
        float thin(Vector3 at,Vector3 r)=>Egg(p,at,r);d=Join(d,thin(new(.16f,0,.72f),new(.34f,.095f,.27f)),.04f);d=Join(d,Slab(p,new(.64f,0,.65f),new(.42f,.045f,.085f),.05f),.07f);d=Join(d,thin(new(1.08f,0,.7f),new(.07f,.055f,.06f)),.02f);foreach(var (a,b) in new[]{(new Vector3(-.02f,.03f,.9f),new Vector3(-.34f,.07f,1.34f)),(new Vector3(.08f,-.03f,.92f),new Vector3(-.14f,-.07f,1.42f))})d=Join(d,Rod(p,a,b,.13f,.012f),.03f);
        for(int j=0;j<4;j++)d=Join(d,Rod(p,new(-.1f-.03f*j,0,.75f-.12f*j),new(-.5f+.04f*j,0,.86f-.2f*j),.075f,.01f),.03f);for(int j=0;j<8;j++)d=Join(d,Rod(p,new(.32f+.1f*j,0,.59f),new(.33f+.1f*j,0,j is 6 or 2?.34f:.46f),.045f,.005f),.01f);
        // The brow is the cutting edge.
        d=Join(d,MathF.Max(MathF.Abs(p.Y)-.06f*Math.Clamp(1.2f-new Vector2(p.X-.58f,p.Z-.3f).Length()/.68f,.12f,1),MathF.Max(new Vector2(p.X-.58f,p.Z-.3f).Length()-.68f,MathF.Max(.68f-p.Z,.2f-p.X)))*.6f,.015f);return Bite(d,Egg(p,new(.3f,p.Y>0?.09f:-.09f,.8f),new(.075f,.04f,.045f)),.01f);
    }
    static float WolfAxeJaw(Vector3 p){float d=Chain(p,.02f,(default,.085f),(new(.22f,0,-.12f),.075f),(new(.5f,0,-.16f),.06f),(new(.94f,0,-.06f),.035f));d=MathF.Max(d,MathF.Abs(p.Y)-.055f);for(int j=0;j<7;j++)d=Join(d,Rod(p,new(.24f+.11f*j,0,-.1f),new(.25f+.11f*j,0,j==5?.17f:.05f),.042f,.005f),.01f);return Join(d,Rod(p,new(.1f,0,-.12f),new(.02f,0,-.34f),.06f,.01f),.03f);}
    float WolfAxe(Casting c)
    {
        c.Beats(.5f,.78f,1.4f,1.92f);
        const float one=.98f,two=1.225f;
        var f=WakeRoom(c,2.08f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();float sg=far.Dot(x)>0?1:-1;var steel=Raided(new("8a93a0"),RaidWood,MoonRot,.5f,.25f,.35f,.008f);const float size=1.12f;
        // Axe turns about a hand nobody can see. It goes up, over and in, and then the jaw shuts and it hauls.
        var hold=chest+far*1.75f-SZ*.35f+fh*.45f;
        Vector3 Hand(float t){var p=hold+SZ*(.35f*Ease(t,.5f,.78f)-.55f*(1-Ease(t,.08f,.34f)));p+=(-far*.5f+SZ*-.0f)*Ease(t,.82f,one);p+=(-SZ*.18f)*Ease(t,one,1.1f);p+=(far*.75f+fh*.25f)*(Ease(t,1.17f,1.34f)-.0f);return p-SZ*(.3f*Ease(t,1.5f,1.8f));}
        // Lean 0 = upright. Positive leans toward the foe.
        float Lean(float t)=>t<.78f?-.75f*Ease(t,.46f,.76f):t<one?Mathf.Lerp(-.75f,1.05f,MathF.Pow((t-.78f)/(one-.78f),1.8f)):1.05f+.08f*MathF.Sin((t-one)*50)*MathF.Exp(-12*(t-one))-.45f*Ease(t,1.17f,1.34f)-.4f*Ease(t,1.5f,1.8f);
        float Jaw(float t)=>.95f*Ease(t,.5f,.7f)*(1-.6f*Near(MathF.Abs(t-one),.05f))*(1-Ease(t,two-.075f,two))+.12f*Ease(t,1.42f,1.6f);
        Basis Tilt(float t)=>new Basis(fh.Cross(SZ).Cross(SZ).Length()>0?fh:fh,sg*Lean(t))*new Basis(SZ,.22f*sg)*Stand(-far,SZ);
        Transform3D Pose(float t)=>Put(Hand(t)-Tilt(t)*new Vector3(0,0,-.75f)*size,Tilt(t),size);
        Flesh(f,null,"Wolf axe",()=>Of("wolf axe",WolfAxeHead,new(-.6f,-.15f,-1.76f),new(1.2f,.16f,1.5f),.0245f,p=>new(new Vector2(p.X-.3f,p.Z-.8f).Length()<.065f?1f:p.X>.28f&&p.Z is <.6f and >.34f&&p.X<.86f&&p.Z<.55f?.35f:new Vector2(p.X-.58f,p.Z-.3f).Length()>.62f&&p.Z>.7f&&p.X>.2f&&p.X<1.1f?.7f:0,p.Z<.34f&&MathF.Abs(p.X)<.09f||p.X<-.08f?.95f:0,0)),steel,.08f,1.7f,Pose,.2f,.28f,(q,t)=>q.SetShaderParameter("ember",.4f+.5f*Ease(t,.5f,.7f)+1.0f*(Near(MathF.Abs(t-one),.12f)+Near(MathF.Abs(t-two),.12f))));
        Flesh(f,null,"Axe jaw",()=>Of("wolf axe jaw",WolfAxeJaw,new(-.12f,-.1f,-.38f),new(1.02f,.1f,.24f),.0175f,p=>new(p.Z>-.04f&&p.X>.16f?.45f:0,p.X<.06f?.8f:0,0)),steel,.08f,1.7f,t=>{var h=Pose(t);return new(h.Basis*new Basis(SY,Jaw(t)),h*new Vector3(.12f,0,.42f));},.2f,.28f,(q,t)=>q.SetShaderParameter("ember",.4f+1.4f*Near(MathF.Abs(t-two),.14f)));
        InkStroke(f,"Axe fall",t=>Pose(t)*new Vector3(.9f,0,.75f),t=>(Math.Clamp(t-.085f,.79f,one-.004f),Math.Clamp(t,.794f,one)),face,SZ,.1f,.2f,.79f,one+.2f,(RotPale,MoonRot,RotDeep));
        var spot=chest+far*.12f+fh*.4f+SZ*.2f;
        foreach(float at in new[]{one,two}){bool last=at==two;HcBurst(c,HcWorld(m),at,last?3.8f:4.0f,last?8:10);Pop(f.Light(last?"Jaw shuts":"Axe lands",spot+face*.5f,last?3.3f:3.7f,RotPale,Surface.Starburst,1),at-.01f,.17f);Slivers(f,spot,last?far:-far,1.3f,8,last?MoonRot:RaidIron,at,.11f);Stagger(c,m,at,last?(far+fh*.3f).Normalized():-far,last?.36f:.16f,last?.26f:.2f,last?.7f:.24f);
            for(int j=0;j<7;j++){var o=x.Rotated(face,j*.9f+at*3);var drop=Lit(f.Ovoid("Axe venom",spot,SZ,.09f,.16f,j%2==0?MoonRot:RotPale,Surface.Plain),.7f);Arc(drop,spot+o*.25f,(foot+o*(.7f+.1f*j))with{Z=.05f},.5f,8);Brief(drop,at+.008f*j,.42f);}}
        for(int j=0;j<6;j++){int jj=j;float at=.5f+.07f*j;var hub=f.Hub("Jaw drip",default);HcSpan(hub,at,at+.34f,.03f);var born=Pose(at)*new Vector3(.4f+.08f*(jj%5),0,.4f);hub.Animate=(p,l)=>p.Node.Position=born-SZ*(3.2f*l*l);HcSpan(On(Lit(f.Ovoid("Jaw drop",default,SZ,.08f,.17f,MoonRot,Surface.Plain),.6f),hub),at,at+.32f,.04f);}
        HcGrow(f.Floor("Haul mark",foot+SZ*.05f,2.5f,SodDark,Surface.Fracture,1),two,.08f,1.95f,.3f);HcLamp(f.Hub("Axe lamp",spot),c,MoonRot,5,2.1f,one-.02f,1.7f);
        return 0;
    }

    // ── Siege Horn · the horn on wheels ──────────────────────────────────────
    static float GreatHorn(Vector3 p)
    {
        // The mouth opens along +X. It curls back, down and under itself.
        var line=new[]{(new Vector3(1.05f,0,.3f),.46f),(new Vector3(.72f,0,.22f),.33f),(new Vector3(.3f,0,.08f),.26f),(new Vector3(-.2f,0,.0f),.215f),(new Vector3(-.68f,0,.1f),.175f),(new Vector3(-.98f,0,.42f),.14f),(new Vector3(-.92f,0,.8f),.105f),(new Vector3(-.58f,0,.98f),.075f),(new Vector3(-.24f,0,.9f),.05f)};
        float d=1e6f;for(int j=0;j<line.Length-1;j++)d=Join(d,Rod(p,line[j].Item1,line[j+1].Item1,line[j].Item2,line[j+1].Item2),.05f);d+=.012f*MathF.Sin(new Vector2(p.X+.2f,p.Z-.5f).Length()*42)*(p.X<.7f?1:0);
        var w=(line[0].Item1-line[1].Item1).Normalized();d=MathF.Max(d,(p-line[0].Item1).Dot(w)-.02f);d=Bite(d,Rod(p,line[0].Item1+w*.12f,line[2].Item1,.42f,.17f),.02f);d=Join(d,Hoop(p,line[0].Item1,w,.455f,.05f),.02f);
        for(int j=2;j<7;j+=2){var q=(line[j+1].Item1-line[j-1].Item1).Normalized();d=Join(d,Hoop(p,line[j].Item1,q,line[j].Item2+.015f,.045f),.015f);}for(int j=0;j<5;j++){float a=-1.9f+.95f*j;var o=new Vector3(0,MathF.Sin(a),MathF.Cos(a));d=Join(d,Rod(p,line[0].Item1+o*.44f,line[0].Item1+o*.68f+w*.12f,.055f,.008f),.02f);}return d;
    }
    static float HornCart(Vector3 p)
    {
        // Rolls along X. The horn sits in the crutch.
        float d=Rod(p,new(0,-.78f,0),new(0,.78f,0),.06f,.06f);d=Join(d,Slab(p,new(-.1f,0,.04f),new(.75f,.12f,.07f),.03f),.02f);foreach(int s in new[]{-1,1}){d=Join(d,Rod(p,new(.05f,s*.5f,0),new(.02f,s*.36f,.66f),.075f,.06f),.03f);d=Join(d,Egg(p,new(.02f,s*.36f,.72f),new(.09f,.09f,.09f)),.02f);d=Join(d,Rod(p,new(-.55f,s*.08f,.03f),new(-1.35f,s*.3f,-.42f),.06f,.045f),.02f);}
        d=Join(d,Rod(p,new(.02f,-.42f,.6f),new(.02f,.42f,.6f),.05f,.05f),.02f);foreach(int s in new[]{-1,1})d=Join(d,Rod(p,new(.6f,s*.1f,.05f),new(.98f,s*.16f,.0f),.06f,.008f),.02f);return d;
    }
    float SiegeHorn(Casting c)
    {
        c.Beats(.5f,.84f,1.34f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.06f);var s=RaidStudy!;var face=HcCam(c);var x=SZ.Cross(face);var d=WatchWay(c,s.Foe);var mid=c.Marks.Select(q=>HcFoot(c,q)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;Color wind=new("8dffb0"),pale=new("effff2");
        // It is run up in front of the line and swung round to face its own side.
        var post=(mid+d*2.35f)with{Z=.5f};var way=((mid-post)with{Z=0}).Normalized();var side=way.Cross(SZ);if(side.Dot(x)<0)side=-side;float Roll(float t)=>2.6f*(1-Ease(t,.02f,.44f));
        Vector3 At(float t)=>post+side*Roll(t)-way*(.14f*(Kick(t,.72f)+Kick(t,.9f)+Kick(t,hit)));static float Kick(float t,float at)=>t<at?0:Crest(MathF.Min(1,(t-at)/.16f));
        Basis Face(float t)=>Stand((-side).Lerp(way,Ease(t,.26f,.5f)).Normalized(),SZ);float Tip(float t)=>-.12f-.34f*Ease(t,.46f,.66f)+.1f*(Kick(t,.72f)+Kick(t,.9f)+Kick(t,hit))+.4f*Ease(t,1.5f,1.75f);
        var wood=Raided(RaidWood,RaidIronDark,wind,.35f);var horn=Raided(new("a58f64"),RaidIron,wind,.45f,.05f,.3f);
        Flesh(f,null,"Horn cart",()=>Of("horn cart",HornCart,new(-1.42f,-.84f,-.5f),new(1.02f,.84f,.84f),.0265f,p=>new(0,p.X>.62f||p.Z>.66f||MathF.Abs(p.Y)>.7f?.95f:0,0)),wood,.04f,1.92f,t=>Put(At(t),Face(t),.98f),.1f,.3f);
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Horn wheel",()=>RaidWheel(.46f,8),wood,.04f,1.92f,t=>{var b=Face(t);return Put(At(t)+b*new Vector3(0,.68f*kk,0)*.98f,b*new Basis(SY,Roll(t)/.5f)*new Basis(SZ,MathF.PI/2),.98f);},.1f,.3f);}
        Vector3 Mouth(float t)=>At(t)+Face(t)*(new Vector3(.02f,0,.72f)*.98f+new Basis(SY,Tip(t))*(new Vector3(1.05f,0,.32f)*1.06f));
        Flesh(f,null,"Siege horn",()=>Of("siege horn",GreatHorn,new(-1.18f,-.72f,-.42f),new(1.4f,.72f,1.12f),.0285f,p=>{float q=new Vector2(p.Y,p.Z-.3f).Length();return new(p.X>.42f&&new Vector2(p.Y,p.Z-.22f-.24f*(p.X-.72f)).Length()<.185f+.27f*(p.X-.3f)?.8f:MathF.Abs(MathF.Sin(p.X*8+p.Z*5))<.07f&&p.X<.7f?.5f:0,p.X>1.0f&&q>.4f?.95f:0,p.X>.5f&&q<.2f?.3f:0);}),horn,.04f,1.92f,t=>{var b=Face(t);return Put(At(t)+b*new Vector3(.02f,0,.72f)*.98f,b*new Basis(SY,Tip(t)),1.06f);},.1f,.3f,(q,t)=>q.SetShaderParameter("ember",.25f+.9f*(Near(MathF.Abs(t-.74f),.1f)+Near(MathF.Abs(t-.92f),.1f)+Near(MathF.Abs(t-hit),.16f))));
        // Three calls. The third is the one they run on.
        float[] calls=[.72f,.9f,hit];for(int n=0;n<3;n++){int k=n;float at=calls[k];float big=k==2?1.35f:.9f;var mouth=Mouth(at);var to=((mid+SZ*.9f)-mouth).Normalized();var up=(SZ-to*SZ.Dot(to)).Normalized();var out1=to.Cross(up);for(int j=0;j<5;j++){int jj=j;float len=k==2?.34f:.24f,far=k==2?3.6f:1.9f;InkStroke(f,"Horn breath",t=>{float u=Math.Clamp((t-at)/len,0,1);float a=u*(k==2?11:8)+jj*MathF.Tau/5;return mouth+to*(far*u)+(up*MathF.Cos(a)+out1*MathF.Sin(a))*(.36f+(big*.75f-.36f)*u);},t=>(Math.Clamp(t-.2f,at,at+len-.004f),Math.Clamp(t,at+.004f,at+len)),face,SZ,.075f,.2f,at,at+len+.18f,(pale,wind,new Color("1c5a34")));}
            Pop(f.Light("Horn mouth",mouth+to*.3f,k==2?3f:1.9f,pale,Surface.Starburst,.9f),at-.02f,.16f);GraveDust(f,post with{Z=.02f},at,.5f,wind);
            for(int j=0;j<6;j++){float a=(j-2.5f)*.24f;var o=to.Rotated(SZ,a);o.Z=0;var p0=(mouth+o*.5f)with{Z=.06f};InkStroke(f,"Blown grass",t=>p0+o*(3.4f*Math.Clamp((t-at)/.3f,0,1))+SZ*(.06f+.12f*MathF.Sin(t*30+a*9)),t=>(Math.Clamp(t-.09f,at,at+.296f),Math.Clamp(t,at+.004f,at+.3f)),SZ,face,.05f,.14f,at,at+.4f,(pale,wind,new Color("1c5a34")));}}
        foreach(int m in c.Marks){int row=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);Stagger(c,m,hit,d,.18f,.14f,.5f);Brief(f.Floor("Called",foot+SZ*.06f,2.5f,wind,Surface.Wave,.9f),hit+.02f*row,.42f,.3f);for(int j=0;j<5;j++){var o=x*(.7f*((j%2)*2-1))-d*(.2f+.15f*j);InkStroke(f,"At their heels",t=>foot+o*.6f+SZ*(.15f+.22f*j)+d*(1.5f*Math.Clamp((t-hit-.03f*j)/.3f,0,1)-.7f),t=>(Math.Clamp(t-.1f,hit+.03f*j,hit+.03f*j+.296f),Math.Clamp(t,hit+.03f*j+.004f,hit+.03f*j+.3f)),face,SZ,.055f,.16f,hit+.03f*j,hit+.03f*j+.42f,(pale,wind,new Color("1c5a34")));}
            }
        HcLamp(f.Hub("Horn lamp",post+SZ*.9f+way*.9f),c,wind,5.5f,2f,.7f,1.5f);
        return 0;
    }

    // ── Blood Fury · the grindstone ──────────────────────────────────────────
    static float StoneWheel(Vector3 p){float q=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float d=MathF.Max(q-.66f-.012f*MathF.Sin(a*7+1)-.008f*MathF.Sin(a*17),MathF.Abs(p.X)-.15f);d=Bite(d,Hoop(p,new(0,0,0),SX,.68f,.035f),.02f);foreach(int s in new[]{-1,1}){float w=MathF.Tau/5,b=a-w*MathF.Round(a/w);d=Bite(d,MathF.Max(MathF.Max(MathF.Abs(q*MathF.Sin(b))-.028f,MathF.Abs(q-.36f)-.17f),MathF.Abs(p.X-s*.15f)-.03f),.01f);}return Join(d,MathF.Max(q-.12f,MathF.Abs(p.X)-.2f),.02f);}
    static float StoneFrame(Vector3 p){float d=Rod(p,new(-.42f,0,0),new(.62f,0,0),.05f,.05f);foreach(int s in new[]{-1,1}){foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(s*.32f,0,.06f),new(s*.36f,k*.62f,-1.0f),.07f,.075f),.03f);d=Join(d,Rod(p,new(s*.36f,-.4f,-.62f),new(s*.36f,.4f,-.62f),.05f,.05f),.02f);d=Join(d,Hoop(p,new(s*.32f,0,0),SX,.09f,.045f),.02f);}d=Join(d,Slab(p,new(0,0,-.84f),new(.3f,.5f,.09f),.04f),.02f);d=Bite(d,Slab(p,new(0,0,-.76f),new(.23f,.42f,.08f),.03f),.02f);d=Join(d,Chain(p,.02f,(new(.62f,0,0),.045f),(new(.62f,.0f,-.3f),.045f),(new(.86f,0,-.3f),.055f)),.02f);foreach(int s in new[]{-1,1})d=Join(d,Chain(p,.02f,(new(s*.32f,0,.1f),.06f),(new(s*.4f,.0f,.42f),.05f),(new(s*.32f,0,.7f),.008f)),.02f);return d;}
    static float WarAxe(Vector3 p){float d=Rod(p,new(0,0,-1.1f),new(0,0,.42f),.045f,.045f);foreach(float z in new[]{-1.05f,-.6f,-.5f,.4f})d=Join(d,Hoop(p,new(0,0,z),SZ,.055f,.026f),.012f);d=Join(d,Rod(p,new(0,0,.4f),new(0,0,.66f),.05f,.006f),.02f);foreach(int s in new[]{-1,1}){var q=new Vector3(p.X*s,p.Y,p.Z-.15f);float r=new Vector2(q.X-.1f,q.Z).Length();float b=MathF.Max(MathF.Max(r-.52f,MathF.Abs(q.Z)-.13f-.72f*MathF.Max(0,q.X-.02f)),MathF.Abs(q.Y)-.05f*Math.Clamp(1.1f-r/.52f,.04f,1));b=Bite(b,Egg(q,new(.3f,0,0),new(.05f,.2f,.07f)),.01f);d=Join(d,b*.7f,.015f);}return d;}
    static ArrayMesh WarAxeMesh()=>Of("raid war axe",WarAxe,new(-.66f,-.09f,-1.16f),new(.66f,.09f,.7f),.0185f,p=>new(new Vector2(MathF.Abs(p.X)-.1f,p.Z-.15f).Length()>.46f&&MathF.Abs(p.X)>.2f?.95f:0,MathF.Abs(p.X)<.07f&&p.Z<.38f?.95f:0,0));
    float FuryStone(Casting c)
    {
        c.Beats(.5f,.84f,1.34f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.06f);var s=RaidStudy!;int home=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var d=WatchWay(c,s.Foe);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Select(q=>HcFoot(c,q)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;Color gold=new("ffb02e"),white=new("fff2c8"),ember=new("ff5a1c");
        var post=(mid+d*2.1f)with{Z=1.04f};var set=Stand(fh,SZ);var wood=Raided(RaidWood,RaidIronDark,gold,.35f);var rock=Raided(RaidStone,new("6b645a"),ember,.4f,0,.2f,.02f);var steel=Raided(new("8d95a2"),RaidWood,white,.5f,.3f,.45f,.006f);
        float Turn(float t){float v=MathF.Max(0,t-.2f);return t<1.3f?16*v*v*.9f+2*v:16*1.21f*.9f+2.2f+30*(1-MathF.Exp(-2.4f*(t-1.3f)))/2.4f;}Vector3 Seat(float t)=>post-SZ*(1.5f*(1-Ease(t,.04f,.28f)))+x*(.012f*MathF.Sin(t*70)*Ease(t,.5f,.7f)*(1-Ease(t,1.3f,1.5f)));
        Flesh(f,null,"Stone frame",()=>Of("stone frame",StoneFrame,new(-.5f,-.74f,-1.1f),new(.94f,.74f,.74f),.0245f,p=>new(0,MathF.Abs(p.X)>.4f||p.Z>.12f?.95f:0,0)),wood,.04f,1.92f,t=>Put(Seat(t),set,1),.1f,.28f);
        Flesh(f,null,"Stone wheel",()=>Of("stone wheel",StoneWheel,new(-.22f,-.7f,-.7f),new(.22f,.7f,.7f),.0215f,p=>{float q=new Vector2(p.Y,p.Z).Length();float a=MathF.Atan2(p.Z,p.Y),w=MathF.Tau/5,b=a-w*MathF.Round(a/w);return new(MathF.Abs(q*MathF.Sin(b))<.035f&&q is >.2f and <.52f&&MathF.Abs(p.X)>.1f?.85f:q>.62f?.6f:0,q>.64f?.6f:0,0);}),rock,.04f,1.92f,t=>Put(Seat(t),set*new Basis(SX,-Turn(t)),1),.1f,.28f,(q,t)=>q.SetShaderParameter("ember",.1f+1.2f*Ease(t,.5f,.9f)*(1-.8f*Ease(t,1.35f,1.7f))));
        // The edge comes down on the stone and is drawn across it.
        var touch=post+SZ*.66f;Transform3D Blade(float t){float on=Ease(t,.34f,.54f)*(1-Ease(t,1.24f,1.42f));float draw=t<1.24f?-.16f+.32f*Ease(t,.56f,1.05f):.16f;var tilt=set*new Basis(SX,1.12f)*new Basis(SZ,MathF.PI/2);var p=touch+x*(.0f)+SZ*(.5f+.75f*(1-on))+x*(.35f*(1-on));return Put(p+tilt*new Vector3(0,0,draw)-tilt*new Vector3(0,0,.15f),tilt*new Basis(SZ,.12f*MathF.Sin(t*55)*on*.3f),.95f);}
        Flesh(f,null,"Whetted axe",WarAxeMesh,steel,.2f,1.9f,Blade,.14f,.28f,(q,t)=>q.SetShaderParameter("ember",.15f+1.3f*Ease(t,.56f,1.05f)));
        for(int j=0;j<26;j++){int jj=j;float at=.56f+.025f*j;float a=-.35f+.5f*((j*7)%10)/10f;var way=(-x*(MathF.Cos(a)*(1+.3f*(j%3)))+SZ*(.45f+.55f*MathF.Sin(a+.6f))+fh*(.3f*((j%5)-2)*.3f)).Normalized();InkStroke(f,"Stone spark",t=>{float l=Math.Clamp((t-at)/.3f,0,1);return touch+way*(1.5f*l)-SZ*(.95f*l*l);},t=>(Math.Clamp(t-.055f,at,at+.296f),Math.Clamp(t,at+.004f,at+.3f)),face,SZ,.06f+.015f*(j%3),.14f,at,at+.4f,(white,gold,ember));}
        // One long shower to each of them, and their own edges take it.
        foreach(int m in c.Marks){int row=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);for(int k=0;k<5;k++){int kk=k;float go=.78f+.012f*k;InkStroke(f,"Fury shower",t=>{float u=Math.Clamp((t-go)/(hit-go),0,1);return touch.Lerp(chest+x*(.14f*(kk-2)),u)+SZ*((1.0f+.16f*kk)*Crest(u))+x*(.12f*(kk-2)*Crest(u));},t=>(Math.Clamp(t-.13f,go,hit-.004f),Math.Clamp(t,go+.004f,hit)),face,SZ,.06f,.18f,go,hit+.2f,(white,gold,ember));}
            Pop(f.Light("Fury lands",chest+face*.6f,2.8f,white,Surface.Starburst,.95f),hit-.01f,.18f);Slivers(f,chest+face*.3f,SZ,1.1f,9,gold,hit,.09f);Stagger(c,m,hit,d,.08f,-.12f,.45f);Brief(f.Floor("Fury ring",foot+SZ*.06f,2.4f,gold,Surface.Wave,.9f),hit,.42f,.3f);
            for(int j=0;j<5;j++){float a=.63f+j*1.257f;var o=SX.Rotated(SZ,a);var edge=Lit(f.Limb("Fury edge",foot+o*.66f+SZ*.12f,foot+o*.92f+SZ*.85f,.13f,j%2==0?gold:ember,Surface.Plain,kind:Shape.FacetedBlade),.7f);HcGrow(edge,hit+.03f+.02f*j,.1f,1.84f,.25f);}
            }
        GraveDust(f,post with{Z=.02f},.06f,.8f,RaidHide);HcGrow(f.Floor("Stone earth",post with{Z=.04f},2.6f,SodDark,Surface.Fracture,1),.04f,.18f,1.92f,.3f);HcLamp(f.Hub("Stone lamp",touch+fh*.5f),c,gold,5.5f,2.4f,.56f,1.4f);
        return 0;
    }

    // ── War Song · the drum between the tusks ────────────────────────────────
    static float DrumShell(Vector3 p)
    {
        // The skin looks along +X.
        float q=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float bulge=.86f+.1f*MathF.Cos(p.X*1.9f);float d=MathF.Max(q-bulge,MathF.Abs(p.X)-.55f)*.85f;d=Bite(d,MathF.Max(q-.8f,-(p.X-.5f)),.01f);foreach(int s in new[]{-1,1})d=Join(d,Hoop(p,new(s*.5f,0,0),SX,.9f,.06f),.02f);float z=Math.Abs(((a/MathF.Tau*14+100)%1)-.5f)*2;float lace=MathF.Abs(p.X/.5f-(z*2-1))*.18f;d=Join(d,MathF.Max(lace-.022f,MathF.Abs(q-bulge-.01f)-.035f)*.7f,.01f);for(int j=0;j<14;j++){float b=j*MathF.Tau/14;d=Join(d,Rod(p,new(.5f,.93f*MathF.Cos(b),.93f*MathF.Sin(b)),new(.42f,1.06f*MathF.Cos(b),1.06f*MathF.Sin(b)),.045f,.01f),.01f);}return d;
    }
    static float DrumTusks(Vector3 p){float d=1e6f;foreach(int s in new[]{-1,1}){d=Math.Min(d,Chain(p,.05f,(new(0,s*.75f,-1.35f),.2f),(new(0,s*1.12f,-.8f),.18f),(new(0,s*1.3f,-.1f),.15f),(new(0,s*1.22f,.6f),.1f),(new(0,s*.9f,1.16f),.012f)));foreach(float z in new[]{-1.0f,-.2f,.3f})d=Join(d,Hoop(p,new(0,s*(z<-.5f?1.0f:z<0?1.28f:1.28f),z),SZ,.19f-.03f*(z+1),.045f),.02f);d=Join(d,Rod(p,new(0,s*.9f,0),new(0,s*1.28f,0),.07f,.07f),.03f);}return Join(d,Rod(p,new(0,-.8f,-1.3f),new(0,.8f,-1.3f),.1f,.1f),.05f);}
    static float DrumMallet(Vector3 p){float d=Chain(p,.03f,(default,.06f),(new(.5f,0,.0f),.045f),(new(1.0f,0,0),.06f));foreach(int s in new[]{-1,1})d=Join(d,Egg(p,new(0,s*.055f,0),new(.09f,.07f,.08f)),.03f);d=Join(d,Egg(p,new(1.12f,0,0),new(.2f,.17f,.17f)),.03f);foreach(float x in new[]{.92f,1.02f})d=Join(d,Hoop(p,new(x,0,0),SX,x<1?.075f:.16f,.03f),.015f);return d;}
    static float WarCloth(Vector3 p,float wave){float z=p.Z;float w=.4f-.03f*MathF.Sin(z*5);float low=-1.5f+.16f*MathF.Abs(MathF.Sin(p.Y*11))+.1f*MathF.Sin(p.Y*5);float bow=(.09f*MathF.Sin(z*4.2f+wave)+.03f*MathF.Sin(p.Y*8+z*3))*Math.Clamp(-z*1.4f,0,1);return MathF.Max(MathF.Max(MathF.Abs(p.X-bow)-.018f,MathF.Abs(p.Y)-w),MathF.Max(z,low-z))*.62f;}
    static ArrayMesh ClothMesh(int k)=>Of("war cloth "+k,p=>{float d=WarCloth(p,k*2.1f);d=Join(d,Rod(p,new(0,-.52f,.02f),new(0,.52f,.02f),.05f,.05f),.02f);foreach(int s in new[]{-1,1})d=Join(d,Rod(p,new(0,s*.52f,.02f),new(0,s*.66f,.16f),.06f,.008f),.02f);return d;},new(-.18f,-.7f,-1.6f),new(.18f,.7f,.2f),.0235f,p=>{float v=MathF.Abs(MathF.Abs(p.Y)-.16f*(1+p.Z+.7f))<.03f&&p.Z is <-.3f and >-1.1f?.8f:new Vector2(p.Y,p.Z+.62f).Length() is >.21f and <.27f?.8f:0;return new(v,p.Z>-.06f?.95f:0,0);});
    float DrumSong(Casting c)
    {
        c.Beats(.68f,1.32f,1.86f,2.62f);
        const float hit=1.6f;float[] beats=[.9f,1.25f,hit];
        var f=WakeRoom(c,2.8f);var s=RaidStudy!;int foe=s.Foe;var face=HcCam(c);var d=WatchWay(c,foe);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Select(q=>HcFoot(c,q)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;Color hot=RaidBlood,white=new("ffe6c0");
        var post=(mid+d*2.7f)with{Z=1.42f};var way=(((mid-post)with{Z=0}).Normalized()+fh*.9f).Normalized();var set=Stand(way,SZ);var hide=Raided(new("a87a50"),RaidRed,hot,.4f,0,.25f);var ivory=Raided(RaidBone,RaidIronDark,hot,.35f,0,.35f);var red=Raided(new("a02a1c"),RaidIronDark,new("ffb23a"),.45f,0,.3f,.006f,2.5f);
        static float Thump(float t,float at)=>t<at?0:MathF.Exp(-9*(t-at))*MathF.Cos((t-at)*40);float Boom(float t)=>beats.Sum(b=>Thump(t,b));Vector3 Seat(float t)=>post-SZ*(2.6f*(1-Ease(t,.04f,.4f)));
        Flesh(f,null,"War drum",()=>Of("war drum shell",DrumShell,new(-.62f,-1.12f,-1.12f),new(.62f,1.12f,1.12f),.0325f,p=>{float q=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);bool skin=p.X>.42f&&q<.82f;return new(skin&&(MathF.Abs(q-.55f)<.05f||q<.16f||q<.5f&&MathF.Abs(MathF.Sin(a*1.5f))<.16f)?.85f:0,!skin&&q<.94f&&MathF.Abs(p.X)<.4f?.9f:0,0);}),hide,.04f,2.5f,t=>new(set*Basis.FromScale(new Vector3(1+.12f*Boom(t),1-.05f*Boom(t),1-.05f*Boom(t))),Seat(t)),.1f,.34f,(q,t)=>q.SetShaderParameter("ember",.16f+.55f*beats.Max(b=>t<b?0:MathF.Exp(-9*(t-b)))));
        Flesh(f,null,"Drum tusks",()=>Of("drum tusks",DrumTusks,new(-.26f,-1.5f,-1.6f),new(.26f,1.5f,1.24f),.0325f,p=>new(p.Z>.5f&&MathF.Sin(p.Z*22)>.5f?.6f:0,MathF.Abs(p.Y)<.85f&&p.Z<-1.1f?.7f:0,0)),ivory,.04f,2.5f,t=>Put(Seat(t),set,1),.1f,.34f);
        // Nobody holds the sticks. Left, right, and then both.
        foreach(int k in new[]{-1,1}){int kk=k;float Swing(float t){float v=0;for(int j=0;j<3;j++)if(j==2||(j==0)==(kk<0)){float b=beats[j];v+=t<b?Ease(t,b-.3f,b-.09f)*(1-MathF.Pow(Math.Clamp((t-b+.09f)/.09f,0,1),2)):.4f*Crest(Math.Clamp((t-b)/.2f,0,1));}return .1f+1.25f*v;}
            Flesh(f,null,"Drum mallet",()=>Of("drum mallet",DrumMallet,new(-.12f,-.2f,-.2f),new(1.36f,.2f,.2f),.0195f,p=>new(p.X>1.0f&&MathF.Sin(p.X*30)>.4f?.6f:0,p.X>.96f?.95f:0,0)),ivory,.44f,2.42f,t=>{var grip=Seat(t)+set*new Vector3(.78f,1.28f*kk,.45f);var aim=set*new Vector3(-.2f,-1.0f*kk,-.32f).Normalized();var b=Stand(aim,SZ);return Put(grip,new Basis(set*SZ,-kk*-Swing(t)*-1)*b,1.05f);},.14f,.3f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Near(MathF.Abs(t-hit),.2f)));}
        foreach(int k in new[]{-1,1}){int kk=k;float at=k<0?.98f:1.32f;var mast=post with{Z=0}+set*new Vector3(-.35f,1.75f*k,0);HcGrow(f.Limb("Song mast",mast,mast+SZ*3.1f,.11f,RaidWood,Surface.Bark),.3f,.3f,2.46f,.3f);HcGrow(f.Limb("Song spike",mast+SZ*3.05f,mast+SZ*3.45f,.2f,RaidIron,Surface.Bronze,kind:Shape.Cone),.42f,.2f,2.46f,.3f);
            for(int j=0;j<3;j++){int jj=j;float a=at+.0f;Flesh(f,null,"Song cloth",()=>ClothMesh(jj),red,a,2.46f,t=>{int now=(int)(t*9)%3;float show=now==jj?1:.001f;float drop=Ease(t,at,at+.22f);return new(set*new Basis(SY,.06f*MathF.Sin(t*4+kk))*Basis.FromScale(new Vector3(1.25f,1.2f,1.15f*drop+.01f)*show),mast+SZ*2.95f+set*SX*.1f);},.03f,.3f);}}
        for(int b=0;b<3;b++){float at=beats[b];bool last=b==2;var skin=post+way*.62f;Pop(f.Light("Drum beat",skin+face*.3f,last?3.4f:2.2f,white,Surface.Starburst,.9f),at-.01f,.17f);Brief(f.Floor("Beat ring",(post+way*1.0f)with{Z=.06f},last?8.5f:5.5f,hot,Surface.Wave,1),at,.44f,.12f);Brief(f.Floor("Beat ring",(post+way*1.0f)with{Z=.07f},last?6.5f:4f,white,Surface.Wave,.7f),at+.05f,.38f,.12f);GraveDust(f,post with{Z=.02f},at,.5f,RaidHide);foreach(int m in c.Marks)Stagger(c,m,at+.04f,d,last?.14f:.05f,last?-.14f:.06f,last?.5f:.2f);}
        foreach(int m in c.Marks){int row=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);Pop(f.Light("Song lands",chest+face*.6f,2.7f,white,Surface.Starburst,.95f),hit+.02f,.18f);for(int j=0;j<7;j++){float a=j*.9f;var o=SX.Rotated(SZ,a);HcGrow(Lit(f.Limb("Song flame",foot+o*.72f+SZ*.03f,foot+o*.86f+SZ*(.45f+.15f*(j%3)),.12f,j%2==0?hot:new Color("ffb23a"),Surface.Flame,kind:Shape.Cone),.8f),hit+.05f+.012f*j,.1f,2.5f,.25f);}}
        // One of the others takes it personally.
        var prey=HcChest(c,foe);var born=post+way*.5f+SZ*.5f;InkStroke(f,"Song insult",t=>{float u=Math.Clamp((t-hit)/.26f,0,1);return born.Lerp(prey,u)+SZ*(1.1f*Crest(u));},t=>(Math.Clamp(t-.12f,hit,hit+.256f),Math.Clamp(t,hit+.004f,hit+.26f)),face,SZ,.09f,.2f,hit,hit+.42f,(white,hot,RaidRed));Pop(f.Light("Insult lands",prey+face*.6f,2.2f,hot,Surface.Starburst,.9f),hit+.25f,.18f);Stagger(c,foe,hit+.26f,-d,.16f,-.16f,.4f);HcLamp(f.Hub("Song lamp",post+way*1.2f),c,hot,4.5f,.5f,.88f,2.1f);
        return 0;
    }

    // ── Axe Relay · the axe that is passed on ────────────────────────────────
    static float TideAxe(Vector3 p)
    {
        // Haft along Z. One wide wave of a blade each way, curled at the tips.
        float d=Chain(p,.02f,(new(0,0,-.95f),.05f),(new(.04f,0,-.3f),.045f),(new(0,0,.5f),.05f));foreach(float z in new[]{-.9f,-.42f,.1f,.48f})d=Join(d,Hoop(p,new(.01f,0,z),SZ,.06f,.03f),.012f);
        foreach(int s in new[]{-1,1}){var q=new Vector3(p.X*s,p.Y,p.Z-.22f);float r=new Vector2(q.X+.05f,q.Z).Length();float outer=.66f+.05f*MathF.Sin(MathF.Atan2(q.Z,q.X)*9);float b=MathF.Max(MathF.Max(r-outer,MathF.Max(.27f-new Vector2(q.X-.09f,MathF.Abs(q.Z)-.56f).Length(),-q.X+.02f)),MathF.Abs(q.Y)-.075f*Math.Clamp(1.25f-r/.66f,.34f,1));d=Join(d,b*.7f,.02f);d=Join(d,Chain(q,.01f,(new(.42f,0,.42f),.05f),(new(.32f,0,.62f),.04f),(new(.16f,0,.6f),.01f)),.03f);d=Join(d,Chain(q,.01f,(new(.42f,0,-.42f),.05f),(new(.32f,0,-.6f),.04f),(new(.18f,0,-.56f),.01f)),.03f);}return d;
    }
    float AxeRelay(Casting c)
    {
        c.Beats(.52f,.88f,1.46f,2.3f);
        const float one=.96f,two=1.2f,take=1.5f,three=1.82f;
        var f=WakeRoom(c,2.48f);var s=RaidStudy!;int m=c.Marks[0],mate=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color water=new("3fb0e6"),pale=new("dcf7ff"),deep=new("123a56");
        var ice=new RotSkin(new("4f88a4"),RaidWood,pale,water.Darkened(.15f),.5f,2f,.12f,.1f,.2f,.006f);var palm=HcChest(c,mate)+SZ*.35f+d*.5f;
        // Out to one side, through, round, back through, and then to someone else.
        var a0=chest+far*2.1f+SZ*.7f;var turn1=chest-far*1.9f+SZ*.45f-fh*.3f;
        Vector3 At(float t){if(t<.78f)return a0+SZ*(.35f*(1-Ease(t,.08f,.34f))+.12f*MathF.Sin(t*6))+far*(.4f*Ease(t,.5f,.76f));if(t<one)return (a0+far*.4f).Lerp(chest+fh*.45f,MathF.Pow((t-.78f)/(one-.78f),1.5f));if(t<two){float u=(t-one)/(two-one);var p=chest+fh*.45f;var q=chest+fh*.45f+SZ*.25f;return p*MathF.Pow(1-u,3)+3*u*(1-u)*(1-u)*(turn1+SZ*.5f-far*.6f)+3*u*u*(1-u)*(turn1-SZ*.1f-far*.6f)+q*u*u*u;}if(t<take){float u=(t-two)/(take-two);var p=chest+fh*.45f+SZ*.25f;return p.Lerp(palm,u)+SZ*(1.5f*Crest(u))+far*(.7f*Crest(u));}if(t<1.62f)return palm-d*(.35f*Ease(t,take,1.6f))+SZ*(.2f*Ease(t,take,1.6f));if(t<three){float u=(t-1.62f)/(three-1.62f);return (palm-d*.35f+SZ*.2f).Lerp(chest+fh*.4f+SZ*.12f,u)+SZ*(.55f*Crest(u));}return chest+fh*.4f+SZ*.12f+(chest-palm).Normalized()*(.12f+.3f*Tug(t,three,.6f));}
        float Spin(float t)=>t<.5f?.9f*Ease(t,.1f,.5f):t<take?.9f+30*(t-.5f)*Math.Clamp((t-.5f)/.25f,0,1):t<1.62f?.9f+30*(take-.5f)-.6f*Ease(t,take,1.6f):t<three?.3f+30*(take-.5f)+26*(t-1.62f):.3f+30*(take-.5f)+26*(three-1.62f)+.2f*MathF.Sin((t-three)*40)*MathF.Exp(-9*(t-three));
        Basis Plane(float t)=>Stand((x-face*x.Dot(face)).Normalized(),face)*new Basis(SX,-.35f)*new Basis(SZ,-Spin(t))*new Basis(SX,-MathF.PI/2);
        Flesh(f,null,"Tide axe",()=>Of("tide axe",TideAxe,new(-.76f,-.1f,-1.02f),new(.76f,.1f,.92f),.0205f,p=>{float r=new Vector2(MathF.Abs(p.X)+.05f,p.Z-.22f).Length();return new(r>.56f&&MathF.Abs(p.X)>.12f?.9f:MathF.Abs(MathF.Sin(r*24))<.16f&&MathF.Abs(p.X)>.12f?.5f:0,MathF.Abs(p.X)<.08f&&p.Z<.52f?.95f:0,0);}),ice,.08f,2.3f,t=>Put(At(t),Plane(t),1.12f),.14f,.24f,(q,t)=>q.SetShaderParameter("ember",.4f+1.0f*(Near(MathF.Abs(t-one),.1f)+Near(MathF.Abs(t-two),.1f)+Near(MathF.Abs(t-three),.12f))));
        foreach(var (from,to) in new[]{(.79f,take),(1.62f,three)})foreach(int k in new[]{-1,1}){int kk=k;float ff=from,tt=to;InkStroke(f,"Tide trail",t=>At(t)+Plane(t)*new Vector3(.62f*kk,0,.22f),t=>(Math.Clamp(t-.1f,ff,tt-.004f),Math.Clamp(t,ff+.004f,tt)),face,SZ,.085f,.2f,ff,tt+.2f,(pale,water,deep));}
        foreach(var (at,big,way) in new[]{(one,3.6f,-far),(two,3.8f,far),(three,4.4f,(chest-palm)with{Z=0})}){bool last=at==three;var w=way.Normalized();HcBurst(c,HcWorld(m),at,big,last?11:8);Pop(f.Light("Axe passes",chest+fh*.4f+face*.5f,big*.9f,pale,Surface.Starburst,1),at-.01f,.18f);Slivers(f,chest+face*.4f,w,1.5f,8,water,at,.11f);Stagger(c,m,at,w,last?.3f:.16f,last?.26f:.16f,last?.62f:.23f);
            for(int j=0;j<7;j++){var o=x.Rotated(face,j*.9f+at*2);var drop=Lit(f.Ovoid("Axe water",chest,SZ,.08f,.18f,j%2==0?pale:water,Surface.Plain),.45f);Arc(drop,chest+face*.3f+o*.25f,(foot+o*(.75f+.1f*j))with{Z=.05f},.55f,8);Brief(drop,at+.008f*j,.42f);}}
        // The strongest friend steps up for it.
        var stand=HcFoot(c,mate);Brief(f.Floor("Next hand",stand+SZ*.06f,2.6f,water,Surface.Wave,1),1.3f,.4f,.3f);HcGrow(f.Floor("Next hand",stand+SZ*.07f,2.2f,pale,Surface.Corona,.8f),1.3f,.14f,2.1f,.3f);Pop(f.Light("Caught",palm+face*.3f,2.3f,pale,Surface.Starburst,.9f),take-.01f,.16f);Stagger(c,mate,take,-d,.12f,-.14f,.12f);Stagger(c,mate,1.63f,d,.36f,.32f,.5f);HcLamp(f.Hub("Relay lamp",chest+fh*.4f),c,water,6,2.2f,one-.02f,2.1f);
        return 0;
    }

    // ── Raid the Stores · the wagon ──────────────────────────────────────────
    static float PlunderWagon(Vector3 p)
    {
        // Rolls along X, open at +X where the tailgate hangs.
        float d=Slab(p,new(0,0,0),new(1.0f,.52f,.05f),.02f);for(int k=0;k<3;k++)foreach(int s in new[]{-1,1})d=Join(d,Slab(p,new(0,s*(.52f+.05f*k),.16f+.19f*k),new(1.0f,.035f,.075f),.02f)+.008f*MathF.Sin(p.X*23+k),.01f);foreach(int s in new[]{-1,1})foreach(float x in new[]{-.9f,-.3f,.3f,.9f}){d=Join(d,Rod(p,new(x,s*.53f,-.05f),new(x,s*.7f,.72f),.045f,.045f),.015f);d=Join(d,Rod(p,new(x,s*.7f,.7f),new(x,s*.8f,1.0f),.06f,.006f),.02f);}
        for(int k=0;k<3;k++)d=Join(d,Slab(p,new(-1.0f-.03f*k,0,.16f+.19f*k),new(.035f,.5f,.075f),.02f),.01f);foreach(float x in new[]{-.62f,.62f})d=Join(d,Rod(p,new(x,-.7f,-.2f),new(x,.7f,-.2f),.055f,.055f),.02f);d=Join(d,Slab(p,new(0,0,-.12f),new(.8f,.09f,.07f),.02f),.02f);foreach(int s in new[]{-1,1})d=Join(d,Rod(p,new(-1.0f,s*.1f,-.1f),new(-1.8f,s*.2f,-.35f),.05f,.04f),.02f);
        // What is already in it.
        d=Join(d,Egg(p,new(-.62f,.14f,.32f),new(.3f,.26f,.3f)),.03f);d=Join(d,Hoop(p,new(-.62f,.14f,.58f),SZ,.09f,.04f),.02f);d=Join(d,Slab(p,new(-.55f,-.26f,.24f),new(.26f,.18f,.2f),.02f),.01f);return d;
    }
    static float StoreCask(Vector3 p){float q=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float r=.27f+.08f*MathF.Cos(p.X*2.9f);float w=MathF.Tau/12,b=a-w*MathF.Round(a/w);float d=MathF.Max(q-r+.012f*MathF.Max(0,1-MathF.Abs(MathF.Abs(b)-w/2)*q*40),MathF.Abs(p.X)-.42f)*.85f;foreach(int s in new[]{-1,1}){d=Bite(d,MathF.Max(q-.23f,MathF.Abs(p.X-s*.43f)-.04f),.01f);foreach(float x in new[]{.18f,.36f})d=Join(d,Hoop(p,new(s*x,0,0),SX,.27f+.08f*MathF.Cos(x*2.9f)+.005f,.032f),.01f);}return Join(d,Rod(p,new(0,0,.3f),new(0,0,.42f),.05f,.04f),.015f);}
    static float WagonGate(Vector3 p){float d=1e6f;for(int k=0;k<3;k++)d=Math.Min(d,Slab(p,new(0,0,.12f+.24f*k),new(.03f,.5f,.105f),.02f));foreach(int s in new[]{-1,1})d=Join(d,Slab(p,new(.04f,s*.32f,.36f),new(.025f,.05f,.36f),.015f),.01f);return d+.006f*MathF.Sin(p.Y*21+p.Z*3);}
    float PlunderStores(Casting c)
    {
        c.Beats(.54f,.92f,1.46f,2.3f);
        const float grab=.72f,one=.98f,two=1.2f;
        var f=WakeRoom(c,2.48f);var s=RaidStudy!;bool ward=!s.Clean&&!s.Improved;int m=c.Marks[0],home=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color wind=new("7dffa0"),pale=new("eafff0"),deep=new("124a30");
        var wood=Raided(new("c4894a"),RaidIron,wind,.3f);var cask=Raided(new("d08a42"),RaidIron,wind,.5f,.05f,.25f);
        // It backs up to them. The gate drops. Everything the raid has already taken comes out at once.
        var stop=(foot+far*2.85f+fh*.35f)with{Z=.72f};var way=((foot-stop)with{Z=0}).Normalized();float Roll(float t)=>1.9f*(1-Ease(t,.02f,.42f))+5.5f*MathF.Pow(MathF.Max(0,t-1.56f),1.6f);float Rear(float t)=>.3f*Ease(t,.62f,.8f)*(1-Ease(t,1.4f,1.6f));
        Vector3 At(float t)=>stop-way*Roll(t)+SZ*(.02f*MathF.Sin(t*60)*(1-Ease(t,.3f,.44f))+.35f*Rear(t));Basis Set(float t)=>Stand(way,SZ)*new Basis(SY,Rear(t));
        Flesh(f,null,"Plunder wagon",()=>Of("plunder wagon",PlunderWagon,new(-1.86f,-.86f,-.44f),new(1.08f,.86f,1.06f),.0325f,p=>new(p.Z>.76f&&MathF.Abs(p.Y)>.68f?.6f:0,p.Z>.7f||p.X<-1.1f?.95f:new Vector2(p.X+.62f,p.Y-.14f).Length()<.3f&&p.Z>.1f?.45f:0,0)),wood,.04f,2.14f,t=>Put(At(t),Set(t),1),.1f,.32f);
        foreach(float at0 in new[]{-.62f,.62f})foreach(int k in new[]{-1,1}){int kk=k;float ax=at0;Flesh(f,null,"Wagon wheel",()=>RaidWheel(.4f,6),wood,.04f,2.14f,t=>{var b=Set(t);return Put(At(t)+b*new Vector3(ax,.7f*kk,-.2f),b*new Basis(SY,-Roll(t)/.45f)*new Basis(SZ,MathF.PI/2),1);},.1f,.32f);}
        Flesh(f,null,"Wagon gate",()=>Of("wagon gate",WagonGate,new(-.08f,-.56f,-.02f),new(.1f,.56f,.78f),.0195f,p=>new(0,p.X>.045f?.95f:0,0)),wood,.04f,2.14f,t=>{var b=Set(t);float open=2.05f*Ease(t,.56f,.66f)+.12f*MathF.Sin((t-.66f)*40)*(t>.66f?MathF.Exp(-9*(t-.66f)):0);return Put(At(t)+b*new Vector3(1.0f,0,.02f),b*new Basis(SY,open),1);},.1f,.32f);
        if(ward){
            // A hook on a line takes the good thing first.
            var gold=new RotSkin(new("8a6a24"),RaidIron,pale,wind.Darkened(.3f),.5f,5f,.3f,.45f,.2f,.03f);var held=chest+fh*.5f+SZ*.1f;Vector3 Bed(float t)=>At(t)+Set(t)*new Vector3(.35f,0,.75f);Vector3 Prize(float t){if(t<grab)return held;float u=Ease(t,grab,1.02f);if(t<1.4f)return held.Lerp(Bed(t),u)+SZ*(1.1f*Crest(u));float v=Ease(t,1.4f,1.86f);return Bed(1.4f).Lerp(HcCrown(c,home)+SZ*.7f,v)+SZ*(1.6f*Crest(v));}
            Flesh(f,null,"Stolen ward",()=>Of("stolen store ward",p=>{float q=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float r=.48f+.04f*MathF.Cos(a*6);float e=MathF.Max(MathF.Abs(p.X-.12f+.45f*q*q)-.035f,q-r)*.75f;e=Join(e,Hoop(p,new(.02f,0,0),SX,.45f,.045f),.02f);e=Join(e,Egg(p,new(.14f,0,0),new(.09f,.14f,.14f)),.02f);for(int j=0;j<6;j++){float b=j*1.047f;e=Join(e,Rod(p,new(.12f,.1f*MathF.Cos(b),.1f*MathF.Sin(b)),new(.02f,.42f*MathF.Cos(b),.42f*MathF.Sin(b)),.03f,.025f),.015f);}return e;},new(-.14f,-.58f,-.58f),new(.28f,.58f,.58f),.0215f,p=>{float q=new Vector2(p.Y,p.Z).Length();return new(q<.1f?.9f:0,q>.4f?.9f:0,0);}),gold,.1f,2.4f,t=>Put(Prize(t),new Basis(face,t<grab?0:-7*(t-grab)*(1-Ease(t,1.5f,1.86f)*0))*Stand(fh,SZ),t<1.4f?.95f:.95f-.25f*Ease(t,1.4f,1.86f)),.16f,.2f);
            Vector3 Line(float u,float t){var a=Bed(t);var b=t<grab?a.Lerp(held,Ease(t,.6f,grab)):Prize(MathF.Min(t,1.02f));return a.Lerp(b,u)-SZ*(.25f*Crest(u)*(t<grab?1:.3f));}for(int j=0;j<9;j++){int jj=j;Flesh(f,null,"Snatch line",()=>Of("snatch link",p=>MathF.Max(MathF.Abs(new Vector2(MathF.Max(0,MathF.Abs(p.X)-.09f),p.Y).Length()-.07f)-.03f,MathF.Abs(p.Z)-.035f),new(-.22f,-.12f,-.06f),new(.22f,.12f,.06f),.013f,p=>new(0,.9f,0)),wood,.6f,1.04f,t=>{var p=Line((jj+.5f)/9,t);var w=Line((jj+1f)/9,t)-Line(jj/9f,t);float l=MathF.Max(.02f,w.Length());w/=l;return new(new Basis(w,(jj%2==0?0:1.4f))*Stand(w,SZ)*Basis.FromScale(new Vector3(l/.3f,1,1)),p);},.02f,.05f);}
            Pop(f.Light("Ward snatched",held+face*.5f,2.6f,pale,Surface.Starburst,1),grab-.01f,.16f);Stagger(c,m,grab,far,.12f,.08f,.2f);
        }
        for(int k=0;k<2;k++){int kk=k;float at=k==0?one:two,go=at-.32f;Vector3 Way(float t){var lip=At(go)+Set(go)*new Vector3(.4f,.12f*(kk*2-1),.34f);var ground=(foot+far*1.6f+fh*(.2f-.35f*kk))with{Z=.36f};var spot=chest+far*.42f-SZ*.05f+fh*.15f;float u=Math.Clamp((t-go)/(at-go),0,1);if(u<.42f)return lip.Lerp(ground,u/.42f)+SZ*(.25f*Crest(u/.42f));float v=(u-.42f)/.58f;return ground.Lerp(spot,v)+SZ*(.55f*Crest(v));}
            Flesh(f,null,"Store cask",()=>Of("store cask",StoreCask,new(-.5f,-.4f,-.4f),new(.5f,.4f,.46f),.0205f,p=>{float q=new Vector2(p.Y,p.Z).Length();bool hoop=MathF.Abs(MathF.Abs(p.X)-.18f)<.035f||MathF.Abs(MathF.Abs(p.X)-.36f)<.035f;return new(!hoop&&MathF.Abs(p.X)<.12f&&MathF.Abs(MathF.Sin(MathF.Atan2(p.Z,p.Y)*3))<.2f?.8f:0,hoop?.95f:0,0);}),cask,.12f,at,t=>{if(t<go)return Put(At(t)+Set(t)*new Vector3(.4f-.0f*kk,.2f*(kk*2-1),.36f),Set(t)*new Basis(SZ,MathF.PI/2),.98f);float r=-(t-go)*15;return Put(Way(t),new Basis(SZ,.0f)*Stand(way,SZ)*new Basis(SY,-r)*new Basis(SZ,MathF.PI/2),1.02f);},.1f,.0f,(q,t)=>q.SetShaderParameter("ember",.35f+.8f*Ease(t,go,at)));
            var spot=chest+far*.25f+fh*.2f;bool last=k==1;HcBurst(c,HcWorld(m),at,last?4.8f:4.2f,last?12:9);Pop(f.Light("Cask bursts",spot+face*.7f,last?4.2f:3.6f,pale,Surface.Starburst,1),at-.01f,.19f);Stagger(c,m,at,-far,last?.42f:.22f,last?.34f:.18f,last?.95f:.2f);HcGrow(f.Floor("Spilled stores",foot+SZ*(.05f+.01f*k),2.7f+.5f*k,k==0?SodDark:wind.Darkened(.5f),Surface.Fracture,.9f),at,.08f,2.2f,.4f);
            for(int j=0;j<9;j++){var o=x.Rotated(face,j*.698f+k);var stave=f.Limb("Cask stave",spot-o*.2f,spot+o*.24f,.17f,j%3==0?RaidIron:new Color("d08a42"),Surface.Plank);Arc(stave,spot+o*.25f,(foot+o*(.85f+.12f*(j%4)))with{Z=.06f},.65f,9);stave.SwingDegrees=230-60*(j%3);Brief(stave,at+.004f*j,.72f,.3f);}
            for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f+.3f);var ap=Lit(f.Ovoid("Spilled apple",spot,SZ,.2f,.21f,j%2==0?new Color("d8401c"):new Color("d8b23a"),Surface.Plain),.35f);Arc(ap,spot+face*.2f,(foot+o*(.6f+.14f*j))with{Z=.08f},.8f,9);Brief(ap,at+.01f*j,.7f,.3f);}
            InkStroke(f,"Cask wind",t=>Way(t)-SZ*.1f,t=>(Math.Clamp(t-.12f,go,at-.004f),Math.Clamp(t,go+.004f,at)),face,SZ,.08f,.2f,go,at+.18f,(pale,wind,deep));}
        GraveDust(f,stop with{Z=.02f},.3f,.9f,wind);GraveDust(f,stop with{Z=.02f},1.64f,.8f,wind);HcLamp(f.Hub("Stores lamp",chest+far*.4f),c,wind,6,2.2f,one-.02f,1.9f);
        return 0;
    }

    // ── Ride Together · the chariot ──────────────────────────────────────────
    static float WolfChariot(Vector3 p)
    {
        // Drives along +X. A curved breastwork, a wolf on the prow, a pole for a team that is not there.
        float q=new Vector2(p.X+.05f,p.Y).Length(),a=MathF.Atan2(p.Y,p.X+.05f);float top=.78f+.12f*MathF.Cos(a*2)-.3f*Math.Clamp(MathF.Abs(a)-1.3f,0,1);float d=MathF.Max(MathF.Abs(q-.55f)-.04f,MathF.Max(MathF.Abs(a)-2.2f,MathF.Max(p.Z-top,.02f-p.Z)))*.8f;d=Join(d,MathF.Max(q-.55f,MathF.Abs(p.Z-.03f)-.045f),.02f);d=Join(d,MathF.Max(MathF.Abs(q-.55f)-.065f,MathF.Max(MathF.Abs(p.Z-top)-.045f,MathF.Abs(a)-2.2f))*.8f,.01f);
        for(int j=-3;j<=3;j++){float b=j*.6f;d=Join(d,Rod(p,new(-.05f+.6f*MathF.Cos(b),.6f*MathF.Sin(b),.1f),new(-.05f+.6f*MathF.Cos(b),.6f*MathF.Sin(b),.72f),.03f,.03f),.015f);}
        d=Join(d,Egg(p,new(.68f,0,.92f),new(.2f,.17f,.17f)),.05f);d=Join(d,Slab(p,new(.92f,0,.87f),new(.15f,.08f,.055f),.04f),.04f);d=Join(d,Slab(p,new(.86f,0,.74f),new(.12f,.06f,.025f),.02f),.03f);foreach(int s in new[]{-1,1}){d=Join(d,Rod(p,new(.6f,s*.1f,1.02f),new(.5f,s*.16f,1.3f),.07f,.01f),.03f);d=Bite(d,Egg(p,new(.8f,s*.14f,.96f),new(.06f,.05f,.035f)),.01f);for(int j=0;j<3;j++)d=Join(d,Rod(p,new(.5f-.05f*j,s*.14f,.9f-.1f*j),new(.12f-.1f*j,s*(.3f+.05f*j),1.04f-.14f*j),.06f,.008f),.03f);}
        d=Join(d,Chain(p,.03f,(new(.45f,0,.06f),.06f),(new(1.0f,0,.0f),.05f),(new(1.75f,0,.3f),.045f)),.03f);d=Join(d,Rod(p,new(1.7f,-.55f,.3f),new(1.7f,.55f,.3f),.05f,.05f),.03f);foreach(int s in new[]{-1,1})d=Join(d,Hoop(p,new(1.72f,s*.42f,.14f),SX,.17f,.035f),.02f);return Join(d,Rod(p,new(-.05f,-.85f,-.02f),new(-.05f,.85f,-.02f),.055f,.055f),.02f);
    }
    float SunChariot(Casting c)
    {
        c.Beats(.68f,1.32f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=RaidStudy!;var face=HcCam(c);var x=SZ.Cross(face);var d=WatchWay(c,s.Foe);var fh=(face with{Z=0}).Normalized();Color gold=new("ffc84a"),white=new("fff6da"),amber=new("c07a14");var order=c.Marks.OrderBy(q=>HcFoot(c,q).Dot(x)).ToArray();int slow=s.Other;if(!c.Marks.Contains(slow))slow=order[^1];
        var body=Raided(new("a8813a"),new("8c3a22"),white,.5f,.3f,.35f,.006f);var rim=Raided(new("9a7236"),new("c49a48"),gold,.45f,.3f,.3f,.006f);
        // It comes along the whole front of the line and nobody is left standing where they were.
        var first=HcFoot(c,order[0]);var last=HcFoot(c,order[^1]);var line=((last-first)with{Z=0});float span=line.Length();line=line.Normalized();var ahead=(d-line*d.Dot(line)).Normalized();var from=first-line*4.2f+ahead*1.6f;float length=span+8.6f;
        float Go(float t)=>length*(t<.3f?0:MathF.Pow(Math.Clamp((t-.3f)/1.5f,0,1),1.25f));Vector3 Road(float g){float u=g/length;return (from+line*g+ahead*(.9f*u*u+.25f*MathF.Sin(u*6)))with{Z=.5f};}Basis Set(float t){var w=(Road(Go(t)+.05f)-Road(Go(t)-.05f)).Normalized();return Stand(w,SZ)*new Basis(SY,-.05f+.035f*MathF.Sin(t*23));}Vector3 At(float t)=>Road(Go(t))+SZ*(.05f*MathF.Abs(MathF.Sin(t*17)));
        Flesh(f,null,"Wolf chariot",()=>Of("wolf chariot",WolfChariot,new(-.72f,-.92f,-.14f),new(1.84f,.92f,1.36f),.0285f,p=>new(new Vector2(p.X-.8f,p.Z-.96f).Length()<.05f&&MathF.Abs(p.Y)>.08f?1f:p.X<.6f&&p.Z is >.16f and <.7f&&MathF.Abs(MathF.Sin(MathF.Atan2(p.Y,p.X+.05f)*5))<.13f?.7f:p.Z>.68f&&p.X<.5f?.35f:0,p.X<.62f&&p.Z is >.1f and <.66f?.85f:0,0)),body,.3f,1.94f,t=>Put(At(t),Set(t),1.02f),.14f,.24f,(q,t)=>q.SetShaderParameter("ember",.5f+.7f*Near(MathF.Abs(t-hit),.3f)));
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Chariot wheel",()=>RaidWheel(.5f,10),rim,.3f,1.94f,t=>{var b=Set(t);return Put(At(t)+b*new Vector3(-.05f,.82f*kk,.04f),b*new Basis(SY,Go(t)/.52f)*new Basis(SZ,MathF.PI/2),1.02f);},.14f,.24f);
            InkStroke(f,"Wheel fire",t=>Road(Go(t))with{Z=.08f}+Set(t)*new Vector3(-.2f,.82f*kk,0)*1.02f,t=>(Math.Clamp(t-.34f,.36f,1.79f),Math.Clamp(t,.364f,1.8f)),SZ,face,.11f,.4f,.36f,2.3f,(white,gold,amber));}
        for(int j=0;j<14;j++){float at=.5f+.09f*j;var p0=(Road(Go(at))-Set(at)*SX*.5f)with{Z=.05f};var o=SX.Rotated(SZ,j*2.4f);var clod=Lit(f.Ovoid("Gold clod",p0,o,.11f,.17f,j%2==0?gold:SodEarth,Surface.Bark),j%2==0?.6f:0);Arc(clod,p0,p0-line*.5f+o*.4f,.5f,7);Brief(clod,at,.42f);}
        // The orc is not swinging at anyone, so the hand weapon stays plain.
        var plain=f.Hub("Plain hand",default);HcSpan(plain,.01f,2.7f,0);plain.Animate=(_,_)=>{if(Infused)Discharge();};
        // Two reins stream from the yoke with no one in the harness.
        for(int k=0;k<4;k++){int kk=k;InkStroke(f,"Loose rein",t=>{float back=.0f;return At(t-back)+Set(t)*new Vector3(1.72f,.42f*((kk%2)*2-1),.34f+.14f*(kk/2))+SZ*(.12f*MathF.Sin(t*21+kk*2));},t=>(Math.Clamp(t-.22f,.42f,1.78f),Math.Clamp(t,.424f,1.784f)),face,SZ,.045f,.12f,.42f,1.92f,(white,gold,amber));}
        foreach(int m in c.Marks){int row=Array.IndexOf(order,m);var foot=HcFoot(c,m);float g=(foot-from).Dot(line);float pass=.3f+1.5f*MathF.Pow(Math.Clamp(g/length,0,1),.8f);var chest=HcChest(c,m);
            // The one it passes takes hold.
            InkStroke(f,"Thrown rein",t=>{float u=Math.Clamp((t-pass)/.14f,0,1);var a=At(pass)+SZ*.5f;return a.Lerp(chest+d*.3f,u)+SZ*(.6f*Crest(u));},t=>(pass,Math.Clamp(t,pass+.004f,pass+.14f)),face,SZ,.06f,.3f,pass,pass+.46f,(white,gold,amber));Pop(f.Light("Rein caught",chest+face*.5f,1.9f,white,Surface.Starburst,.9f),pass+.12f,.16f);Stagger(c,m,pass+.14f,line,.24f,.18f,.4f);
            Pop(f.Light("Drawn on",chest+face*.6f,2.7f,white,Surface.Starburst,.95f),hit-.01f+.02f*row,.18f);Stagger(c,m,hit+.02f*row,d,.34f,.2f,.55f);Brief(f.Floor("Drawn on",foot+SZ*.06f,2.6f,gold,Surface.Wave,.95f),hit+.02f*row,.44f,.3f);for(int k=0;k<4;k++){int kk=k;float go=hit+.03f*k;var o=x*(.55f*((k%2)*2-1));InkStroke(f,"Drawn on",t=>foot+o+SZ*(.2f+.3f*kk)+d*(2.0f*Math.Clamp((t-go)/.3f,0,1)-.9f),t=>(Math.Clamp(t-.2f,go,go+.296f),Math.Clamp(t,go+.004f,go+.3f)),face,SZ,.05f,.2f,go,go+.46f,(white,gold,amber));}
            }
        HcLamp(f.Hub("Chariot lamp",(first+last)*.5f+ahead*1.4f+SZ*1.2f),c,gold,6,2.2f,.7f,1.9f);
        return 0;
    }

    // ── No Quarter · the pillory ─────────────────────────────────────────────
    static float PilloryBoard(Vector3 p,bool upper)
    {
        // Lies in YZ, seen from +X. The meeting edge is Z=0.
        float s=upper?1:-1;float d=Slab(p,new(0,0,s*.2f),new(.075f,.98f,.19f),.025f)+.007f*MathF.Sin(p.Y*17+p.Z*4);d=Bite(d,Rod(p,new(-.3f,0,0),new(.3f,0,0),.17f,.17f),.015f);foreach(int k in new[]{-1,1}){d=Bite(d,Rod(p,new(-.3f,k*.52f,0),new(.3f,k*.52f,0),.085f,.085f),.015f);d=Join(d,Slab(p,new(.0f,k*.78f,s*.2f),new(.1f,.05f,.2f),.01f),.01f);d=Join(d,Slab(p,new(.0f,k*.29f,s*.23f),new(.1f,.035f,.16f),.01f),.01f);}
        if(upper){for(int k=-3;k<=3;k++)d=Join(d,Rod(p,new(0,k*.28f,.36f),new(0,k*.3f,.62f-.03f*k*k),.06f,.006f),.02f);foreach(int k in new[]{-1,1})d=Bite(d,Egg(p,new(.08f,k*.0f+k*.13f,.3f),new(.05f,.06f,.035f)),.01f);}return d;
    }
    static float PilloryPosts(Vector3 p){float d=1e6f;foreach(int s in new[]{-1,1}){d=Math.Min(d,Slab(p,new(0,s*1.08f,.95f),new(.1f,.095f,1.1f),.03f)+.01f*MathF.Sin(p.Z*13+p.Y*30));d=Join(d,Rod(p,new(0,s*1.08f,2.0f),new(0,s*1.12f,2.4f),.12f,.01f),.04f);foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(0,s*1.08f,.7f),new(k*.5f,s*1.12f,0),.06f,.07f),.03f);foreach(float z in new[]{.5f,1.9f})d=Join(d,Slab(p,new(0,s*1.08f,z),new(.125f,.12f,.05f),.02f),.01f);}return d;}
    static float HeadsAxe(Vector3 p)
    {
        // Falls blade down along -Z. The haft goes up.
        float d=Rod(p,new(0,0,.2f),new(0,0,2.1f),.065f,.055f);foreach(float z in new[]{.3f,.75f,1.3f,2.05f})d=Join(d,Hoop(p,new(0,0,z),SZ,.075f,.035f),.015f);float w=.24f+.62f*MathF.Pow(Math.Clamp((.4f-p.Z)/.85f,0,1),1.4f);float low=-.42f-.12f*MathF.Cos(p.Y*2.2f);float b=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,MathF.Max(p.Z-.4f,low-p.Z)),MathF.Abs(p.X)-.075f*Math.Clamp((p.Z-low)/.5f,.05f,1));b=Bite(b,Egg(p,new(0,0,.02f),new(.3f,.1f,.15f)),.015f);foreach(int s in new[]{-1,1}){b=Bite(b,Egg(p,new(0,s*.62f,.12f),new(.3f,.26f,.24f)),.02f);b=Join(b,Rod(p,new(0,s*.2f,.36f),new(0,s*.42f,.62f),.06f,.008f),.03f);}return Join(d,b*.75f,.02f);
    }
    float RaidPillory(Casting c)
    {
        c.Beats(.54f,.98f,1.46f,2.3f);
        const float shut=.8f,hit=1.2f;
        var f=WakeRoom(c,2.48f);var s=RaidStudy!;bool low=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var fh=(face with{Z=0}).Normalized();Color dark=new("c03cff"),pale=new("f4dcff"),deep=new("2a0a3e");
        var wood=Raided(new("6e5040"),RaidIron,dark,.4f,0,.25f);var steel=Raided(new("7d7690"),RaidWood,dark,.5f,.3f,.3f,.006f);var at0=foot with{Z=0}+fh*.34f;var set=Stand(fh,SZ);float neck=crown.Z-.36f;
        // It comes up round them. If they are weak enough to be held it closes, and then there is only one way this goes.
        float Rise(float t)=>2.7f*(1-Ease(t,.04f,.36f));
        Flesh(f,null,"Pillory posts",()=>Of("pillory posts",PilloryPosts,new(-.6f,-1.24f,-.02f),new(.6f,1.24f,2.44f),.0285f,p=>new(0,p.Z>2.02f||MathF.Abs(p.Z-.5f)<.06f||MathF.Abs(p.Z-1.9f)<.06f?.95f:0,0)),wood,.04f,2.12f,t=>Put(at0-SZ*Rise(t),set,1),.08f,.34f);
        foreach(bool top in new[]{false,true}){bool up=top;Flesh(f,null,"Pillory board",()=>Of("pillory board "+up,p=>PilloryBoard(p,up),new(-.14f,-1.04f,up?-.02f:-.44f),new(.14f,1.04f,up?.68f:.02f),.0225f,p=>new(up&&p.X>.02f&&new Vector2(MathF.Abs(p.Y)-.13f,p.Z-.3f).Length()<.06f?1f:MathF.Abs(p.Z)<.035f?.45f:0,MathF.Abs(MathF.Abs(p.Y)-.78f)<.06f||MathF.Abs(MathF.Abs(p.Y)-.29f)<.045f||p.Z>.4f?.95f:0,0)),wood,.04f,low?2.0f:2.12f,t=>{float z=neck-Rise(t);float tilt=0;var shift=Vector3.Zero;if(up){float open=low?1-MathF.Pow(Math.Clamp((t-.7f)/(shut-.7f),0,1),2):1-.3f*Crest(Math.Clamp((t-.7f)/.2f,0,1));z+=.62f*open;}if(low&&t>hit){float l=t-hit;shift=(up?SZ*.3f:Vector3.Zero)+fh*(.7f*l)+x*((up?1:-1)*.8f*l)-SZ*(3.2f*l*l);tilt=(up?1.5f:-1.1f)*l*2;float floor=.12f;if(z+shift.Z<floor)shift.Z=floor-z;}else if(!low&&t>hit)tilt=.05f*MathF.Sin((t-hit)*40)*MathF.Exp(-6*(t-hit));return Put(at0 with{Z=0}+SZ*z+shift,new Basis(fh,tilt)*set,1);},.08f,.3f,(q,t)=>q.SetShaderParameter("ember",.2f+(low?1.1f:.2f)*Ease(t,shut-.04f,shut+.06f)));}
        GraveDust(f,foot,.06f,1.0f,dark);HcGrow(f.Floor("Pillory earth",foot+SZ*.04f,3.0f,SodDark,Surface.Fracture,1),.04f,.18f,2.16f,.35f);
        if(low){Pop(f.Light("Pillory shuts",at0+SZ*neck+face*.3f,2.5f,pale,Surface.Spark,.95f),shut-.01f,.16f);foreach(int k in new[]{-1,1})Slivers(f,at0+SZ*neck+x*(.5f*k),x*k,.8f,5,RaidIron,shut,.08f);Stagger(c,m,shut,-fh,.05f,-.1f,.3f);}
        // Something hangs over them, and then it does not.
        Vector3 Axe(float t){float up=low?1.15f:.8f;var wait=at0 with{Z=0}+SZ*(neck+.95f+up*Ease(t,.6f,1.04f))-fh*.12f;if(t<1.06f)return wait+x*(.05f*MathF.Sin(t*9));float u=Math.Clamp((t-1.06f)/(hit-1.06f),0,1);var end=at0 with{Z=0}+SZ*(neck+(low?.12f:.42f))-fh*.12f;var p=wait.Lerp(end,u*u);return t<hit?p:end+SZ*(low?-.12f*Ease(t,hit,hit+.06f)+1.7f*Ease(t,hit+.22f,hit+.6f):.2f*Ease(t,hit+.1f,hit+.5f));}
        Flesh(f,null,"Headsman axe",()=>Of("headsman axe",HeadsAxe,new(-.12f,-.96f,-.6f),new(.12f,.96f,2.16f),.0265f,p=>new(p.Z<-.36f?.95f:MathF.Abs(new Vector2(p.Y,(p.Z-.02f)*.7f).Length()-.17f)<.03f?.7f:0,MathF.Abs(p.Y)<.1f&&p.Z>.4f?.95f:0,0)),steel,.42f,1.86f,t=>Put(Axe(t),new Basis(fh,.04f*MathF.Sin(t*8)*(t<1.06f?1:0))*set,low?1.12f:.92f),.2f,.3f,(q,t)=>q.SetShaderParameter("ember",.25f+(low?.9f:.35f)*Ease(t,.84f,1.05f)+.9f*Near(MathF.Abs(t-hit),.18f)));
        foreach(int k in new[]{-1,0,1}){int kk=k;InkStroke(f,"Axe falls",t=>Axe(t)+x*(.62f*kk)-SZ*.3f,t=>(Math.Clamp(t-.16f,1.07f,hit-.004f),Math.Clamp(t,1.074f,hit)),face,x,.07f,.2f,1.07f,hit+.24f,(pale,dark,deep));}
        var spot=crown-SZ*.35f+fh*.4f;HcBurst(c,HcWorld(m,.9f),hit,low?5.8f:4.2f,low?16:9);Pop(f.Light("No quarter",spot+face*.7f,low?5.2f:3.6f,pale,Surface.Starburst,1),hit-.01f,.22f);Slivers(f,spot,SZ,low?2.0f:1.3f,low?14:8,dark,hit,.12f);Stagger(c,m,hit,-fh,low?.4f:.22f,low?.45f:.2f,.95f);HcLamp(f.Hub("Pillory lamp",spot),c,dark,7,low?3f:2f,hit-.02f,1.9f);Brief(f.Floor("No quarter",foot+SZ*.07f,low?5f:3.2f,dark,Surface.Wave,1),hit,.46f,.3f);
        if(low)for(int j=0;j<12;j++){var o=x.Rotated(face,j*.5236f);var chip=f.Limb("Pillory splinter",spot-o*.18f,spot+o*.18f,.09f,j%3==0?RaidIron:new Color("6e5040"),Surface.Plank);Arc(chip,spot+o*.3f,(foot+o*(.9f+.12f*(j%5)))with{Z=.06f},.7f,9);chip.SwingDegrees=250-50*(j%4);Brief(chip,hit+.004f*j,.75f,.3f);}
        return 0;
    }
}
