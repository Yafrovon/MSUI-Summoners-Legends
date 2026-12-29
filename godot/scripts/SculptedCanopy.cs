using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Jungle Stalker's casts. In its jungle the traps are old, the stones have eyes, and some of the plants are not plants.
public partial class Valley
{
    public MarshalCase? CanopyStudy;
    static readonly Color CanLeaf=new("2c6b34"),CanLeafDark=new("173d24"),CanLeafPale=new("6fa04a"),CanStone=new("a3a78c"),CanMoss=new("5f8a34"),CanCane=new("a08a42"),CanCaneDark=new("5c5a26"),CanFang=new("cbb682"),CanFur=new("1b1a24"),CanWood=new("6b4a2c"),CanGold=new("c8963a");
    static RotSkin Wild(Color body,Color second,Color glow,float ember=.5f,float metal=0,float dim=.35f,float line=.03f)=>new(body,second,glow,glow.Darkened(dim),ember,5f,.35f,metal,.25f,line);

    static Piece LeafBit(Sculpt f,string name,Vector3 at,Vector3 o,float w,float l,Color tint,Surface s)=>f.Limb(name,at-o*(l*.5f),at+o*(l*.5f),w,tint,s,kind:Shape.FacetedBlade);

    // ── Fang · the charm on a thong ──────────────────────────────────────────
    static float CharmFang(Vector3 p)
    {
        // The point is at +X. The cap and its ring are behind.
        float d=1e6f;for(int j=0;j<7;j++){float u=j/7f,v=(j+1)/7f;d=Join(d,Rod(p,new(-.55f+1.25f*u,0,.42f*u*u),new(-.55f+1.25f*v,0,.42f*v*v),.175f*(1-u*.92f),.175f*(1-v*.92f)),.02f);}
        float a=MathF.Atan2(p.Z-.03f,p.Y);d-=.012f*MathF.Max(0,MathF.Sin(a*2+p.X*16))*(p.X<.3f?1:0);d=Join(d,Rod(p,new(-.72f,0,0),new(-.46f,0,.0f),.13f,.195f),.02f);foreach(float x in new[]{-.7f,-.46f})d=Join(d,Hoop(p,new(x,0,0),SX,x<-.6f?.14f:.2f,.035f),.015f);return Join(d,Hoop(p,new(-.86f,0,0),SY,.12f,.045f),.02f);
    }
    static float ThongBead(Vector3 p)=>Join(Egg(p,default,new(.17f,.115f,.115f)),Hoop(p,default,SX,.105f,.03f),.02f)+.008f*MathF.Sin(MathF.Atan2(p.Y,p.Z)*6);
    float ThongFang(Casting c)
    {
        c.Beats(.36f,.6f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();float turn=over.Cross(fh).Z>0?1:-1;
        var ivory=Wild(CanFang,new("8a5a1c"),c.Main,.6f,.05f,.3f,.05f);var bead=Wild(CanWood,CanGold,c.Main,.5f,.1f,.3f,.04f);const float size=1.05f;
        // Once round them, closer all the way, and in.
        Vector3 Orbit(float t){float u=Math.Clamp((t-.1f)/(hit-.1f),0,1);float a=-2.5f+2.5f*MathF.Pow(u,1.35f)*1f;float full=-MathF.Tau*1.12f*(1-MathF.Pow(u,1.4f));float r=Mathf.Lerp(2.1f,.5f,MathF.Pow(u,.8f));var o=(over*.93f+fh*.36f).Normalized().Rotated(SZ,turn*full);return chest+o*r+SZ*(.55f*(1-u)+.12f)+0*a*SZ;}
        Vector3 Tip(float t)=>t<hit?Orbit(t):Orbit(hit)-over*(.26f*Ease(t,hit,hit+.05f)+.26f*Tug(t,hit,.6f));
        Flesh(f,null,"Fang charm",()=>Of("charm fang",CharmFang,new(-1.04f,-.3f,-.3f),new(.76f,.3f,.66f),.0215f,p=>new(p.X is >-.4f and <.3f&&MathF.Sin(MathF.Atan2(p.Z-.03f,p.Y)*2+p.X*16)<-.55f?.9f:p.X>.5f?.5f:0,p.X<-.42f?.95f:0,p.X<-.3f&&p.X>-.42f?.4f:0)),ivory,.1f,1.42f,t=>{var tan=(Orbit(MathF.Min(t,hit-.01f)+.01f)-Orbit(MathF.Min(t,hit-.01f)-.01f)).Normalized();float bite=Ease(t,hit-.12f,hit);var way=tan.Lerp((-over-fh*.12f-SZ*.22f).Normalized(),bite).Normalized();var side=way.Cross(SZ).Normalized();float shake=t>hit?.1f*MathF.Sin((t-hit)*55)*MathF.Exp(-8*(t-hit)):0;var b=new Basis(side,shake)*new Basis(way,side.Cross(way).Cross(way),side.Cross(way));return Put(Tip(t)-way*(.5f*size),b,size);},.12f,.24f,(q,t)=>q.SetShaderParameter("ember",.4f+1.5f*Near(MathF.Abs(t-hit),.18f)));
        // The thong is beads, and it follows the way the fang went. The beads are what the cat gets back.
        var post=HcCrown(c,c.Who.Id)+SZ*.5f;const int n=15;
        for(int j=0;j<n;j++){int jj=j;float lag=.03f+.0225f*j,go=.86f+.011f*(n-j);Vector3 Trail(float t)=>Orbit(MathF.Max(.1f,MathF.Min(t,hit)-lag))+SZ*(.03f*MathF.Sin(t*30+jj));
            Flesh(f,null,"Thong bead",()=>Of("thong bead",ThongBead,new(-.2f,-.16f,-.16f),new(.2f,.16f,.16f),.0155f,p=>new(MathF.Abs(p.X)<.03f?.9f:0,MathF.Abs(p.X)>.11f?.9f:0,0)),bead,.16f+.012f*j,go+.4f,t=>{if(t<go){var a=Trail(t);var w=(Trail(t+.012f)-a);if(w.Length()<.001f)w=turn*x;return Put(a,Stand(w.Normalized(),SZ),j_size(jj));}float u=Ease(t,go,go+.38f);var from=Trail(go);var p=from.Lerp(post,u)+SZ*(1.0f*Crest(u))+x*(.25f*MathF.Sin(jj*2.1f)*Crest(u));return Put(p,new Basis(face,t*9+jj),j_size(jj)*(1-.35f*u));},.05f,.06f,(q,t)=>q.SetShaderParameter("ember",.3f+1.2f*Ease(t,go-.1f,go+.1f)));}
        static float j_size(int j)=>1.05f-.02f*j;
        InkStroke(f,"Charm swing",t=>Tip(t),t=>(Math.Clamp(t-.13f,.2f,hit-.004f),Math.Clamp(t,.204f,hit)),SZ,face,.2f,.2f,.2f,hit+.2f,(c.Light,c.Main,CanFur));
        var spot=chest+over*.3f+fh*.35f+SZ*.1f;HcBurst(c,HcWorld(m),hit,3.6f,8);Pop(f.Light("Fang bites",spot+face*.5f,3.3f,c.Light,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,spot,-over+fh*.4f,1.3f,8,CanFang,hit,.11f);Stagger(c,m,hit,-over,.26f,.2f,.6f);HcLamp(f.Hub("Fang lamp",spot),c,c.Light,6,2f,hit-.02f,1.1f);
        return 0;
    }

    // ── Pounce · the temple guardian ─────────────────────────────────────────
    static float GuardBody(Vector3 p)
    {
        float d=Join(Egg(p,new(.38f,0,.02f),new(.36f,.3f,.33f)),Egg(p,new(-.1f,0,.03f),new(.48f,.24f,.25f)),.14f);d=Join(d,Egg(p,new(-.52f,0,.0f),new(.33f,.28f,.31f)),.14f);d=Join(d,Rod(p,new(.55f,0,.14f),new(.82f,0,.32f),.23f,.2f),.1f);d=Join(d,Egg(p,new(.98f,0,.36f),new(.25f,.225f,.21f)),.06f);d=Join(d,Slab(p,new(1.17f,0,.33f),new(.12f,.13f,.075f),.05f),.05f);
        // An open mouth, a flat brow, square ears, a stepped collar: carved by someone, not born.
        d=Join(d,Slab(p,new(1.1f,0,.16f),new(.13f,.1f,.04f),.03f),.03f);foreach(int s in new[]{-1,1}){d=Join(d,Rod(p,new(1.24f,s*.08f,.28f),new(1.25f,s*.08f,.16f),.034f,.01f),.01f);d=Join(d,Slab(p,new(.86f,s*.17f,.56f),new(.05f,.075f,.09f),.03f),.03f);d=Bite(d,Egg(p,new(1.14f,s*.12f,.44f),new(.07f,.06f,.045f)),.015f);d=Join(d,Slab(p,new(1.09f,s*.12f,.505f),new(.1f,.08f,.028f),.015f),.02f);}
        d=Join(d,Hoop(p,new(.68f,0,.24f),new Vector3(.8f,0,.55f).Normalized(),.25f,.05f),.02f);d=Join(d,Chain(p,.05f,(new(-.78f,0,.12f),.09f),(new(-1.1f,0,.2f),.075f),(new(-1.3f,.05f,.5f),.075f),(new(-1.16f,.1f,.8f),.08f),(new(-.95f,.1f,.78f),.085f)),.06f);
        float cell=.21f;var g=new Vector2(p.X/cell+.5f*MathF.Floor(p.Z/cell),p.Z/cell);g-=new Vector2(MathF.Round(g.X),MathF.Round(g.Y));float ring=MathF.Abs(MathF.Max(MathF.Abs(g.X),MathF.Abs(g.Y))-.28f);if(p.X<.5f&&p.X>-.8f&&MathF.Abs(p.Y)>.12f)d+=.014f*Math.Clamp(1-ring*14,0,1);return d+.007f*MathF.Sin(p.X*23+p.Z*11)*MathF.Sin(p.Y*29+p.Z*17);
    }
    static float GuardLegs(Vector3 p,bool fore)
    {
        // Hangs from the origin and reaches down.
        float d=1e6f;foreach(int s in new[]{-1,1}){float y=s*.23f;d=Math.Min(d,fore?Chain(p,.08f,(new(0,y,.02f),.17f),(new(.05f,y,-.34f),.125f),(new(.0f,y,-.66f),.105f)):Chain(p,.08f,(new(0,y,.04f),.22f),(new(.18f,y,-.24f),.15f),(new(-.12f,y,-.46f),.085f),(new(.02f,y,-.68f),.09f)));d=Join(d,Slab(p,new(.09f,y,-.72f),new(.17f,.13f,.07f),.05f),.05f);for(int k=-1;k<=1;k++)d=Join(d,Rod(p,new(.22f,y+k*.08f,-.71f),new(.36f,y+k*.085f,-.77f),.036f,.01f),.02f);d=Join(d,Hoop(p,new(.02f,y,-.52f),SZ,.115f,.035f),.02f);}return d;
    }
    float TempleGuardian(Casting c)
    {
        c.Beats(.52f,.78f,1.36f,1.92f);
        const float hit=.98f,spring=.62f;
        var f=WakeRoom(c,2.08f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?1:-1);var fh=(face with{Z=0}).Normalized();var stone=Wild(CanStone,CanMoss,c.Main,.6f,0,.25f,.012f);const float size=1.06f;
        // It has sat there so long it is part of the ground. Its eyes come on. It gets off its stone.
        var seat=(foot-over*2.5f-fh*.35f)with{Z=.78f};var on=chest-over*.95f+SZ*.32f;var down=(foot-over*.75f+fh*.1f)with{Z=.8f};var w0=(over+fh*.45f).Normalized();
        Vector3 At(float t){if(t<spring)return seat-SZ*(1.7f*(1-Ease(t,.06f,.34f))+.2f*Ease(t,.46f,.6f))-w0*(.14f*Ease(t,.46f,.6f));if(t<hit){float u=(t-spring)/(hit-spring);return (seat-SZ*.2f-w0*.14f).Lerp(on,u)+SZ*(.95f*Crest(u));}float v=Ease(t,hit+.02f,1.24f);return on.Lerp(down,v)+SZ*(.12f*Crest(v));}
        float Pitch(float t)=>t<spring?.0f+.14f*Ease(t,.46f,.6f):t<hit?Mathf.Lerp(-.62f,.12f,Ease(t,spring+.04f,hit)):Mathf.Lerp(.12f,0,Ease(t,hit,1.24f));
        float Fore(float t)=>t<spring?.0f+.28f*Ease(t,.46f,.6f):t<hit?-1.25f*Ease(t,spring,spring+.12f)+.25f*Ease(t,hit-.09f,hit):Mathf.Lerp(-1.0f,0,Ease(t,hit+.05f,1.24f));
        float Hind(float t)=>t<spring?-.3f*Ease(t,.46f,.6f):t<hit?1.15f*Ease(t,spring,spring+.1f)*(1-.4f*Ease(t,hit-.12f,hit)):Mathf.Lerp(.69f,0,Ease(t,hit+.05f,1.24f));
        Basis Body(float t)=>new Basis(w0.Cross(SZ).Normalized(),-Pitch(t))*Stand(w0,SZ);
        void Part(string name,Func<ArrayMesh> mesh,Func<float,Transform3D> pose)=>Flesh(f,null,name,mesh,stone,.06f,1.6f,pose,.08f,.34f,(q,t)=>q.SetShaderParameter("ember",.1f+1.1f*Ease(t,.36f,.5f)+.9f*Near(MathF.Abs(t-hit),.16f)-.9f*Ease(t,1.26f,1.42f)));
        Part("Temple guardian",()=>Of("temple guardian",GuardBody,new(-1.44f,-.4f,-.44f),new(1.34f,.4f,.96f),.0275f,p=>{float cell=.21f;var g=new Vector2(p.X/cell+.5f*MathF.Floor(p.Z/cell),p.Z/cell);g-=new Vector2(MathF.Round(g.X),MathF.Round(g.Y));bool glyph=p.X is <.5f and >-.8f&&MathF.Abs(p.Y)>.12f&&MathF.Max(MathF.Abs(g.X),MathF.Abs(g.Y))<.2f;bool eye=p.X>1.06f&&MathF.Abs(p.Z-.44f)<.05f&&MathF.Abs(MathF.Abs(p.Y)-.12f)<.07f;return new(eye?1f:glyph?.75f:p.X>1.02f&&p.Z is <.27f and >.2f?.7f:0,p.Z>.16f&&p.X<.7f&&MathF.Sin(p.X*9+p.Y*13)>.05f?.85f:0,0);}),t=>Put(At(t),Body(t),size));
        Part("Guardian forelegs",()=>Of("guardian forelegs",p=>GuardLegs(p,true),new(-.24f,-.46f,-.84f),new(.42f,.46f,.24f),.0245f,p=>new(MathF.Abs(p.Z+.52f)<.03f?.8f:p.X>.26f?.7f:0,p.Z>-.1f?.6f:0,0)),t=>{var b=Body(t);return Put(At(t)+b*new Vector3(.42f,0,-.08f)*size,b*new Basis(SY,Fore(t)),size);});
        Part("Guardian hind legs",()=>Of("guardian hind legs",p=>GuardLegs(p,false),new(-.3f,-.5f,-.84f),new(.46f,.5f,.3f),.0245f,p=>new(MathF.Abs(p.Z+.52f)<.03f?.8f:0,p.Z>-.1f?.6f:0,0)),t=>{var b=Body(t);return Put(At(t)+b*new Vector3(-.5f,0,-.06f)*size,b*new Basis(SY,Hind(t)),size);});
        Flesh(f,null,"Guardian plinth",()=>Of("guardian plinth",p=>{float d0=Slab(p,new(0,0,0),new(1.05f,.6f,.13f),.03f);d0=Join(d0,Slab(p,new(0,0,.14f),new(.9f,.48f,.07f),.02f),.01f);for(int j=-3;j<=3;j++)d0=Bite(d0,Slab(p,new(j*.28f,.6f,0),new(.08f,.05f,.06f),.01f),.01f);return Bite(d0,Egg(p,new(.95f,-.5f,.1f),new(.4f,.3f,.3f)),.04f)+.01f*MathF.Sin(p.X*17)*MathF.Sin(p.Y*19);},new(-1.12f,-.68f,-.18f),new(1.12f,.68f,.26f),.0285f,p=>new(p.Y>.5f&&MathF.Abs(p.Z)<.05f?.7f:0,p.Z>.15f&&MathF.Sin(p.X*8+p.Y*7)>.2f?.9f:0,0)),stone,.04f,1.8f,t=>Put(seat with{Z=-.02f}-SZ*(.5f*(1-Ease(t,.04f,.26f))),Stand(w0,SZ),.98f),.06f,.34f);
        GraveDust(f,seat,.1f,.9f,c.Light);TurfKick(f,seat with{Z=.05f},spring,8,1.1f);for(int j=0;j<7;j++){var o=SX.Rotated(SZ,j*.9f);var chip=f.Ovoid("Moss crumb",seat,o,.12f,.18f,j%2==0?CanMoss:CanStone,Surface.Bark);Arc(chip,seat+o*.3f-SZ*.2f,(seat+o*(.9f+.12f*(j%3)))with{Z=.05f},.5f,8);Brief(chip,spring+.01f*j,.5f);}
        foreach(int k in new[]{-1,1}){int kk=k;InkStroke(f,"Guardian leap",t=>At(t)+Body(t)*new Vector3(-.35f,.3f*kk,.1f)+SZ*(.14f*kk),t=>(Math.Clamp(t-.15f,spring,hit-.004f),Math.Clamp(t,spring+.004f,hit)),face,x,.075f,.2f,spring,hit+.2f,(c.Light,c.Main,CanFur));}
        HcBurst(c,HcWorld(m),hit,5f,12);Pop(f.Light("Guardian lands",chest+face*.8f,4.6f,c.Light,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.3f,over,1.6f,10,CanStone,hit,.12f);Heave(c,m,hit,.12f,over,.5f,.18f,1.0f);HcLamp(f.Hub("Guardian lamp",chest),c,c.Light,7,2.6f,hit-.02f,1.4f);HcGrow(f.Floor("Guardian crack",foot+SZ*.05f,3.0f,SodDark,Surface.Fracture,1),hit,.07f,1.96f,.35f);Brief(f.Floor("Guardian wave",foot+SZ*.07f,3.8f,c.Main,Surface.Wave,.9f),hit,.44f,.3f);
        // It goes back to being stone, and then to rubble.
        for(int j=0;j<12;j++){var o=SX.Rotated(SZ,j*2.4f);var from=down+o*(.3f+.05f*(j%4))+SZ*(.1f*(j%5)-.1f);var lump=f.Ovoid("Guardian rubble",from,o,.17f+.05f*(j%3),.26f,j%3==0?CanMoss:CanStone,Surface.Masonry);Arc(lump,from,(down+o*(.55f+.1f*(j%5)))with{Z=.08f},.12f,7);Brief(lump,1.3f+.012f*j,.55f);}
        return 0;
    }

    // ── Stalk · what is standing behind the leaves ───────────────────────────
    static float EarLeaf(Vector3 p)
    {
        // The stalk starts at the origin. The blade goes up Z and faces +X.
        float z=p.Z-.75f;float u=Math.Clamp(z/1.5f,0,1);float w=z<0?.62f*MathF.Sqrt(MathF.Max(0,1-MathF.Pow(z/.34f,2))):.62f*MathF.Pow(1-u,.62f)*(1+.25f*MathF.Sin(u*3));float ay=MathF.Abs(p.Y);float bow=.24f*ay*ay-.2f*u*u+.05f*MathF.Sin(ay*14-z*8)*Math.Clamp(ay*2.5f,0,1);
        float d=MathF.Max(MathF.Abs(p.X-bow)-.02f,MathF.Max(ay-w,z-1.5f))*.62f;if(z<.05f)d=MathF.Max(d,-(.13f-ay-.25f*MathF.Max(0,z+.34f)));d=Join(d,Chain(p,.03f,(new(-.02f,0,0),.05f),(new(-.05f,0,.4f),.045f),(new(0,0,.78f),.05f),(new(-.06f,0,1.5f),.03f),(new(-.18f,0,2.15f),.01f)),.03f);
        for(int j=0;j<5;j++)foreach(int s in new[]{-1,1}){float b=.85f+.24f*j,reach=.52f-.07f*j;var a=new Vector3(-.2f*MathF.Pow((b-.75f)/1.5f,2),0,b);var e=new Vector3(.24f*reach*reach-.2f*MathF.Pow((b-.75f)/1.5f,2),s*reach,b+.16f-(j==0?.3f:0));d=Join(d,Rod(p,a,e,.024f,.008f),.025f);}return d;
    }
    static ArrayMesh EarMesh()=>Of("elephant ear leaf",EarLeaf,new(-.34f,-.78f,-.04f),new(.24f,.78f,2.28f),.0275f,p=>{float vein=MathF.Abs(p.Y)<.04f&&p.Z>.5f?.6f:0;for(int j=0;j<5;j++){float b=.85f+.24f*j,r=.52f-.07f*j;float on=MathF.Abs(p.Z-b-(.16f-(j==0?.3f:0))*MathF.Abs(p.Y)/r);if(on<.02f&&MathF.Abs(p.Y)<r)vein=.75f;}return new(vein,p.Z<.6f?.8f:MathF.Sin(p.Y*9+p.Z*7)>.6f?.4f:0,MathF.Abs(p.Y)>.5f?.35f:0);});
    static float NightPaw(Vector3 p)
    {
        // The arm comes from -X. The claws point +X and hook down.
        float d=Chain(p,.08f,(new(-1.05f,0,.3f),.13f),(new(-.6f,0,.2f),.12f),(new(-.24f,0,.05f),.15f));d=Join(d,Egg(p,new(.04f,0,0),new(.33f,.42f,.2f)),.07f);for(int k=0;k<4;k++){float o=MathF.Abs(k-1.5f),y=(k-1.5f)*.215f;d=Join(d,Egg(p,new(.33f-.08f*o,y,0),new(.19f,.115f,.14f)),.02f);var a=new Vector3(.46f-.08f*o,y,.04f);d=Join(d,Chain(p,.015f,(a,.065f),(a+new Vector3(.27f,0,.0f),.05f),(a+new Vector3(.47f,0,-.24f),.006f)),.015f);}return d;
    }
    float LeafStand(Casting c)
    {
        c.Beats(.5f,.82f,1.36f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.06f);var s=CanopyStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var way=WatchWay(c,s.Foe);var leaf=new RotSkin(CanLeaf,CanLeafDark,c.Main,c.Main.Darkened(.35f),.4f,5f,.45f,0,.3f,.012f);var fur=new RotSkin(new("2f2c44"),new("6a5f8c"),c.Light,c.Main.Darkened(.1f),.6f,5f,.4f,0,.2f,.008f);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i],row=i;var foot=HcFoot(c,m);var chest=HcChest(c,m);float lag=.05f*i,strike=hit+.02f*i;var over=x*(way.Dot(x)<0?1:-1);
            // Three leaves come up beside each foe, on the side they are not watching.
            var root=(foot-over*1.35f-fh*.45f)with{Z=0};var look=Stand((fh+over*.35f).Normalized(),SZ);
            for(int k=0;k<4;k++){int kk=k;float yaw=(k-1.5f)*.34f,at=.08f+.05f*k+lag,part=(k<2?-1:1)*(.24f+.14f*(k is 0 or 3?1:0));var p0=root+look*new Vector3(k is 0 or 3?-.12f:.12f,(k-1.5f)*.24f,0);float big=(k is 0 or 3?.95f:1.12f);
                Flesh(f,null,"Ear leaf",EarMesh,leaf,at,1.94f,t=>{float up=Ease(t,at,at+.36f);float open=Ease(t,.72f+lag,.9f+lag)*(1-.5f*Ease(t,strike+.3f,strike+.6f));float sway=.05f*MathF.Sin(t*5+kk*1.7f)+(t>strike?.16f*MathF.Sin((t-strike)*18+kk)*MathF.Exp(-4*(t-strike)):0);var lean=new Basis(look*SX,-(yaw*.8f+part*open*1.5f+sway));return new((lean*look*new Basis(SY,.25f+.5f*(1-up)))*Basis.FromScale(new Vector3(big,big*(.25f+.75f*up),big*(.15f+.85f*up))),p0);},.1f,.3f,(q,t)=>q.SetShaderParameter("ember",.2f+.7f*Near(MathF.Abs(t-strike),.3f)));}
            GraveDust(f,root,.1f+lag,.6f,c.Main);HcGrow(f.Floor("Leaf shade",root+SZ*.04f,2.3f,SodDark,Surface.Fracture,.9f),.06f+lag,.2f,1.96f,.35f);
            // Two eyes, a long look, and then a paw.
            var watch=root+SZ*1.35f+fh*.12f+over*.1f;var amber=new Color("ffb53a");var mask=new RotSkin(new("1d1b2c"),new("4a4368"),amber,new("d87a10"),.6f,5f,.4f,0,.2f,.006f);
            Flesh(f,null,"Night face",()=>Of("night face",p=>{float d=Egg(p,default,new(.27f,.34f,.29f));d=Join(d,Egg(p,new(.24f,0,-.1f),new(.17f,.17f,.12f)),.06f);d=Join(d,Rod(p,new(.1f,0,.14f),new(.34f,0,-.02f),.09f,.05f),.05f);foreach(int e in new[]{-1,1}){d=Join(d,Rod(p,new(-.02f,e*.22f,.2f),new(-.03f,e*.3f,.42f),.13f,.05f),.03f);d=Bite(d,Egg(p,new(.24f,e*.15f,.06f),new(.09f,.085f,.055f)),.012f);d=Join(d,Egg(p,new(.19f,e*.15f,.06f),new(.06f,.07f,.05f)),.005f);}return d;},new(-.32f,-.42f,-.36f),new(.46f,.42f,.52f),.0185f,p=>new(p.X>.16f&&new Vector2((MathF.Abs(p.Y)-.15f)/1.3f,p.Z-.06f).Length()<.05f?1f:0,p.X>.36f&&p.Z<-.02f?.9f:0,0)),mask,.56f+lag,1.72f,t=>Put(watch-fh*.1f+SZ*.12f*Ease(t,.56f+lag,.8f+lag),Stand((face with{Z=.12f}).Normalized(),SZ),1.12f),.12f,.2f,(q,t)=>q.SetShaderParameter("ember",.9f+.4f*MathF.Sin(t*9)));
            var hold=watch+SZ*.35f-over*.35f;var past=chest+over*.75f-SZ*.5f+fh*.35f;
            Vector3 Paw(float t){if(t<.94f+lag)return hold.Lerp(hold+SZ*.55f+over*.1f,Ease(t,.78f+lag,.93f+lag));float u=Math.Clamp((t-.94f-lag)/(strike+.1f-.94f-lag),0,1);var from=hold+SZ*.55f+over*.1f;var mid=chest+SZ*.55f+fh*.55f;var go=(1-u)*(1-u)*from+2*u*(1-u)*mid+u*u*past;return go.Lerp(hold-over*.5f,Ease(t,strike+.2f,strike+.46f));}
            Flesh(f,null,"Night paw",()=>Of("night paw",NightPaw,new(-1.22f,-.52f,-.32f),new(.98f,.52f,.5f),.0245f,p=>new(p.X>.5f-.08f*MathF.Abs(p.Y)/.215f+.02f?.95f:0,p.X<-.1f&&MathF.Sin(p.X*19)*MathF.Sin(MathF.Atan2(p.Z-.1f,p.Y)*3)>.45f?.9f:0,p.X>.12f&&p.X<.42f&&MathF.Abs(MathF.Sin((p.Y+.107f)/.215f*MathF.PI))<.2f?.7f:0)),fur,.76f+lag,strike+.52f,t=>{float u=Ease(t,.94f+lag,strike+.1f);var w=(over+fh*.25f+SZ*Mathf.Lerp(.35f,-.75f,u)).Normalized();var y=SZ.Cross(w).Normalized();var b=new Basis(w,y,w.Cross(y))*new Basis(SX,-.5f*(over.Dot(x)));return Put(Paw(t),b,1.2f);},.12f,.2f,(q,t)=>q.SetShaderParameter("ember",.4f+1.2f*Near(MathF.Abs(t-strike),.16f)));
            for(int k=0;k<4;k++){float o=(k-1.5f)*.34f;InkStroke(f,"Paw mark",t=>Paw(t)-over*.25f*0+(over*.75f+SZ*.55f)*o+face*.25f-SZ*.25f,t=>(Math.Clamp(t-.12f,.95f+lag,strike+.096f),Math.Clamp(t,.954f+lag,strike+.1f)),face,x,.055f-.008f*MathF.Abs(k-1.5f),.4f,.95f+lag,strike+.42f,(c.Light,c.Main,CanFur));}
            HcBurst(c,HcWorld(m,.75f),strike,3.4f,7);Pop(f.Light("Paw lands",chest+face*.7f,3.1f,c.Light,Surface.Starburst,1),strike-.01f,.17f);Stagger(c,m,strike,over,.28f,.24f,.6f);HcLamp(f.Hub("Leaf lamp",watch+fh*.5f),c,c.Main,4,1.5f,.6f+lag,1.6f);
            for(int j=0;j<7;j++){var o=x.Rotated(face,j*.9f+i);var bit=LeafBit(f,"Torn leaf",watch,o,.17f,.34f,j%2==0?CanLeafPale:CanLeaf,Surface.Bark);Arc(bit,watch+o*.3f,(foot+o*(.7f+.1f*j))with{Z=.05f},.5f,8);bit.SwingDegrees=220;Brief(bit,strike+.01f*j,.55f);}
        }
        return 0;
    }

    // ── Rake · the tiger's hand ──────────────────────────────────────────────
    static float TigerHand(Vector3 p)
    {
        // A bar along Y with a ring at each end. Four blades go out along +X and hook down.
        float d=Slab(p,new(0,0,0),new(.075f,.62f,.055f),.04f)+.006f*MathF.Sin(p.Y*38);foreach(int s in new[]{-1,1}){d=Join(d,Hoop(p,new(-.02f,s*.8f,0),SZ,.17f,.05f),.03f);d=Join(d,Egg(p,new(.0f,s*.8f,.06f),new(.07f,.07f,.05f)),.01f);}
        for(int k=0;k<4;k++){float y=(k-1.5f)*.33f;for(int j=0;j<6;j++){float u=j/6f,v=(j+1)/6f;Vector3 Q(float a)=>new(.05f+1.0f*a,y+.05f*(k-1.5f)*a,.16f*MathF.Sin(a*2.3f)-.42f*a*a*a);var a0=Q(u);var b0=Q(v);var ab=b0-a0;float h=Math.Clamp((p-a0).Dot(ab)/ab.LengthSquared(),0,1);var q=p-a0-ab*h;float w=.12f*(1-.88f*(u+(v-u)*h));d=Join(d,new Vector3(q.X,q.Y*2.6f,q.Z).Length()*.55f-w*.55f,.012f);}d=Join(d,Hoop(p,new(.12f,y,.02f),SX,.1f,.035f),.02f);}
        return d;
    }
    float TigerRake(Casting c)
    {
        c.Beats(.5f,.78f,1.4f,1.92f);
        const float one=.98f,two=1.22f;
        var f=WakeRoom(c,2.08f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?1:-1);var fh=(face with{Z=0}).Normalized();var brass=new RotSkin(new("c0a65a"),new("6d3a20"),MoonRot,MoonRot.Darkened(.35f),.5f,5f,.4f,.15f,.2f,.006f);const float size=1.08f;
        // Down across them, a turn of the wrist, and back the other way.
        var plane=chest+fh*.62f;var a0=plane-over*1.3f+SZ*1.35f;var a1=plane+over*.12f-SZ*.02f;var b0=plane-over*.35f-SZ*.12f;var b1=plane+over*1.55f+SZ*.5f;
        Vector3 Path(float t){if(t<.84f)return a0-over*.35f*Ease(t,.1f,.7f)+SZ*(.25f*Ease(t,.4f,.76f)+.5f*(1-Ease(t,.08f,.36f)));if(t<1.03f){float u=(t-.84f)/.19f;return (a0-over*.35f+SZ*.25f).Lerp(a1,u*u*(3-2*u));}if(t<1.15f)return a1.Lerp(b1,Ease(t,1.03f,1.15f))+fh*(.35f*Crest((t-1.03f)/.12f));if(t<1.29f){float u=(t-1.15f)/.14f;return b1.Lerp(b0,u);}return b0-over*(.35f*Ease(t,1.29f,1.6f))+SZ*(.1f*Ease(t,1.3f,1.6f));}
        Basis Hand(float t){var first=(a1-a0).Normalized();var back=(b0-b1).Normalized();var w=t<1.03f?first.Lerp((over*.5f-fh*.5f-SZ*.3f).Normalized(),1-Ease(t,.6f,.86f)).Normalized():first.Lerp(back,Ease(t,1.03f,1.14f)+.0001f);if(w.Length()<.2f)w=-fh;w=w.Normalized();var up=face;var y=up.Cross(w).Normalized();return new Basis(w,y,w.Cross(y));}
        Flesh(f,null,"Tiger hand",()=>Of("tiger hand",TigerHand,new(-.3f,-1.06f,-.5f),new(1.12f,1.06f,.24f),.0245f,p=>new(p.X>.18f&&p.Z>.0f?.35f:p.X>.8f?.85f:0,MathF.Abs(p.Y)<.6f&&MathF.Abs(p.X)<.08f&&MathF.Sin(p.Y*38)>.2f?.9f:0,0)),brass,.08f,1.66f,t=>Put(Path(t),Hand(t),size),.2f,.3f,(q,t)=>q.SetShaderParameter("ember",.45f+1.2f*(Near(MathF.Abs(t-one),.12f)+Near(MathF.Abs(t-two),.12f))));
        // Four lines each time. Together they make a cage of cuts.
        foreach(var (from,to,start,stop,at) in new[]{(a0,a1,.87f,1.03f,one),(b1,b0,1.15f,1.29f,two)}){var dir=(to-from).Normalized();var across=dir.Cross(face).Normalized();for(int k=0;k<4;k++){int kk=k;InkStroke(f,"Rake line",t=>Path(t)+Hand(t)*new Vector3(.75f,(kk-1.5f)*.36f,0)*size,t=>(start,Math.Clamp(t,start+.004f,stop)),face,across,.05f,.6f,start,at+.52f,(RotPale,MoonRot,RotDeep));}
            HcBurst(c,HcWorld(m),at,at==two?3.8f:3.2f,8);Pop(f.Light("Rake cuts",chest+fh*.5f+face*.5f,at==two?3.6f:3.0f,RotPale,Surface.Starburst,1),at-.01f,.17f);Stagger(c,m,at,dir with{Z=0},.24f,at==two?-.22f:.22f,at==two?.65f:.23f);Slivers(f,chest+face*.4f,dir,1.3f,7,CanGold,at,.11f);
            for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f+at);var drop=Lit(f.Ovoid("Rake venom",chest,SZ,.09f,.15f,j%2==0?MoonRot:RotPale,Surface.Plain),.7f);Arc(drop,chest+face*.5f+o*.3f,(foot+o*(.7f+.1f*j))with{Z=.05f},.5f,9);Brief(drop,at+.008f*j,.42f);}}
        for(int j=0;j<6;j++){int jj=j;float at=.4f+.09f*j;var hub=f.Hub("Blade drip",default);HcSpan(hub,at,at+.36f,.03f);Vector3 born=Path(at)+Hand(at)*new Vector3(.9f,(jj%4-1.5f)*.33f,-.2f);hub.Animate=(p,l)=>p.Node.Position=born-SZ*(3.2f*l*l);HcSpan(On(Lit(f.Ovoid("Blade drop",default,SZ,.09f,.17f,MoonRot,Surface.Plain),.6f),hub),at,at+.34f,.04f);}
        HcLamp(f.Hub("Rake lamp",chest),c,MoonRot,5,2.2f,one-.02f,1.8f);
        return 0;
    }

    // ── Brush Ambush · the bent canes ────────────────────────────────────────
    static float CaneJoint(Vector3 p){float r=new Vector2(p.X,p.Y).Length();float w=.085f-.012f*MathF.Sin(Math.Clamp(p.Z,0,1)*MathF.PI);float d=MathF.Max(r-w,MathF.Abs(p.Z-.5f)-.52f);d=Join(d,Hoop(p,new(0,0,.02f),SZ,.085f,.028f),.02f);d=Join(d,Hoop(p,new(0,0,.09f),SZ,.078f,.016f),.01f);return d;}
    static float CaneSpray(Vector3 p){float d=Rod(p,default,new(0,0,.5f),.05f,.02f);for(int j=0;j<6;j++){float a=j*2.4f,z=.08f+.08f*j;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),.55f).Normalized();var q=p-new Vector3(0,0,z);float u=q.Dot(o);var s=o.Cross(SZ).Normalized();var t=s.Cross(o);float w=.075f*MathF.Sin(Math.Clamp(u/.62f,0,1)*MathF.PI);d=Join(d,MathF.Max(MathF.Max(MathF.Abs(q.Dot(s))-w,MathF.Abs(q.Dot(t)-.3f*u*u+.1f*u)-.012f),MathF.Abs(u-.31f)-.31f)*.65f,.01f);}return d;}
    static float CaneHook(Vector3 p)=>Join(Chain(p,.03f,(new(0,0,0),.06f),(new(0,0,.3f),.055f),(new(.14f,0,.52f),.05f),(new(.36f,0,.5f),.045f),(new(.42f,0,.3f),.012f)),Hoop(p,new(0,0,.06f),SZ,.08f,.035f),.02f);
    static float SmallWard(Vector3 p){float w=.46f-.42f*MathF.Pow(Math.Clamp(-p.Z+.02f,0,1),1.7f);float bow=.12f-.4f*p.Y*p.Y;float d=MathF.Max(MathF.Abs(p.X-bow)-.035f,MathF.Max(MathF.Abs(p.Y)-w,MathF.Max(p.Z-.42f-.1f*MathF.Abs(p.Y),-p.Z-.62f)))*.75f;d=Join(d,Egg(p,new(.14f,0,.04f),new(.08f,.13f,.13f)),.02f);return Join(d,MathF.Max(MathF.Abs(MathF.Abs(p.Y)-w+.05f)-.03f,MathF.Max(MathF.Abs(p.X-bow)-.06f,MathF.Max(p.Z-.38f,-p.Z-.45f)))*.75f,.015f);}
    float BentCanes(Casting c)
    {
        c.Beats(.52f,.88f,1.46f,2.3f);
        const float pluck=.72f,one=.96f,two=1.2f;
        var f=WakeRoom(c,2.48f);var s=CanopyStudy!;bool ward=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?1:-1);var fh=(face with{Z=0}).Normalized();Color hot=new("ff7a1e"),white=new("ffe3a8"),ash=new("7a2208");
        var cane=new RotSkin(CanCane,CanCaneDark,hot,new("c24a10"),.35f,5f,.5f,0,.2f,.02f);var spray=new RotSkin(CanLeafPale,CanLeaf,hot,new("d05a12"),.5f,5f,.35f,0,.25f,.04f);const int n=8;const float link=.4f;
        // A cane is a row of joints. Tied down it bends away. Let go, it comes over.
        void Cane(Vector3 root,Vector3 to,float loose,float strike,float reach,bool hook,float born){to=(to with{Z=0}).Normalized();var axis=SZ.Cross(to).Normalized();
            float Bend(float t){float tied=-2.15f*Ease(t,born+.18f,born+.4f);if(t<loose)return tied-.05f*MathF.Abs(MathF.Sin(t*42))*Ease(t,loose-.16f,loose);if(t<strike){float u=(t-loose)/(strike-loose);return Mathf.Lerp(-2.15f,reach,u*u);}float l=t-strike;return reach+.5f*MathF.Sin(l*15)*MathF.Exp(-4.2f*l)-(reach-.25f)*Ease(l,.12f,.6f);}
            (Vector3 p,Vector3 w) At(float q,float t){float k=Bend(t);var p=root;var w=SZ;int whole=(int)q;for(int j=0;j<=whole&&j<n;j++){float a=k*(j+.5f)/n;w=SZ.Rotated(axis,a);p+=w*(link*(j<whole?1:q-whole));}return(p,w);}
            for(int j=0;j<n;j++){int jj=j;Flesh(f,null,"Cane joint",()=>Of("cane joint",CaneJoint,new(-.14f,-.14f,-.06f),new(.14f,.14f,1.04f),.0205f,p=>new(p.Z<.05f?.7f:0,p.Z is >.05f and <.16f?.9f:0,p.Z>.8f?.3f:0)),cane,born+.02f*j,2.02f+.03f*(n-j),t=>{float up=Ease(t,born+.02f*jj,born+.2f+.02f*jj);var (p,w)=At(jj,t);var y=axis;var b=new Basis(y.Cross(w).Normalized(),y,w);float slim=1.15f-.07f*jj;return new(b*Basis.FromScale(new Vector3(slim,slim,link*up+.001f)),p-SZ*(.3f*(1-up)));},.06f,.3f,(q,t)=>q.SetShaderParameter("ember",.2f+1.0f*Near(MathF.Abs(t-strike),.2f)+.02f*jj));}
            Flesh(f,null,hook?"Cane hook":"Cane spray",hook?()=>Of("cane hook",CaneHook,new(-.14f,-.14f,-.08f),new(.52f,.14f,.62f),.0185f,p=>new(p.X>.1f?.7f:0,p.Z<.12f?.9f:0,0)):()=>Of("cane spray",CaneSpray,new(-.62f,-.62f,-.08f),new(.62f,.62f,.98f),.0225f,p=>new(new Vector2(p.X,p.Y).Length()>.36f?.85f:0,p.Z<.2f?.5f:0,0)),hook?cane:spray,born+.14f,2.02f,t=>{float up=Ease(t,born+.14f,born+.36f);var (p,w)=At(n-.001f,t);var b=new Basis(axis.Cross(w).Normalized(),axis,w);return Put(p,b,(hook?1.15f:1.4f)*up+.001f);},.06f,.3f,(q,t)=>q.SetShaderParameter("ember",.4f+1.3f*Near(MathF.Abs(t-strike),.3f)+(hook?0:.35f*Ease(t,loose-.2f,loose))));
            // The rope that holds it burns through.
            Vector3 Peg()=>At(n-.001f,loose-.2f).p with{Z=.05f};var peg=Peg();HcGrow(f.Limb("Cane peg",peg-SZ*.1f,peg+SZ*.3f+to*.1f,.12f,CanWood,Surface.Bark),born+.12f,.12f,1.9f,.3f);var tie=HcSpan(f.Limb("Cane rope",peg+SZ*.2f,At(n-.001f,loose-.02f).p,.05f,CanCaneDark,Surface.Bark),born+.38f,loose,.02f);InkStroke(f,"Rope fire",t=>{float u=Math.Clamp((t-loose+.26f)/.26f,0,1);return peg+SZ*(.15f+.5f*u)+x*(.07f*MathF.Sin(u*14));},t=>(Math.Clamp(t-.12f,loose-.26f,loose-.004f),Math.Clamp(t,loose-.256f,loose)),face,SZ,.16f,.2f,loose-.26f,loose+.2f,(white,hot,ash));Pop(f.Light("Rope parts",peg+SZ*.35f+face*.3f,1.5f,white,Surface.Spark,.95f),loose-.01f,.15f);
            InkStroke(f,"Cane whip",t=>At(n-.001f,t).p,t=>(Math.Clamp(t-.075f,loose+.02f,strike-.004f),Math.Clamp(t,loose+.024f,strike)),face,SZ,hook?.07f:.1f,.2f,loose+.02f,strike+.22f,(white,hot,ash));GraveDust(f,root,born,.45f,hot);TurfKick(f,root with{Z=.05f},born+.02f,5,.6f);}
        var right=(foot-over*1.75f+fh*.25f)with{Z=0};var back=(foot-over*.35f-fh*1.75f)with{Z=0};
        if(ward){Cane((foot-over*1.0f-fh*1.2f)with{Z=0},over+fh*.3f,.58f,pluck,.95f,true,.03f);
            // What it takes off them is there to be seen first.
            var gold=new RotSkin(new("8a6a24"),CanGold,white,hot.Darkened(.3f),.5f,5f,.3f,.45f,.2f,.03f);var held=chest+fh*.5f+SZ*.15f;Flesh(f,null,"Plucked ward",()=>Of("small ward",SmallWard,new(-.12f,-.56f,-.7f),new(.28f,.56f,.56f),.0225f,p=>new(p.X>.16f?.9f:0,MathF.Abs(p.Y)>.3f||p.Z>.34f?.9f:0,0)),gold,.1f,1.36f,t=>{float l=MathF.Max(0,t-pluck);return Put(held+over*(2.3f*l)+SZ*(3.3f*l-5.2f*l*l),new Basis(face,-over.Dot(x)*7*l)*Stand(fh,SZ),.95f);},.16f,.26f);Pop(f.Light("Ward plucked",held+face*.5f,2.8f,white,Surface.Starburst,1),pluck-.01f,.16f);Slivers(f,held,over+SZ,1.1f,7,CanGold,pluck,.11f);Stagger(c,m,pluck,over,.1f,.06f,.2f);}
        Cane(right,over,.8f,one,1.5f,false,.06f);Cane(back,(foot-back),1.04f,two,1.5f,false,.1f);
        foreach(var (at,way,big) in new[]{(one,over,false),(two,fh,true)}){var spot=chest+SZ*.25f;HcBurst(c,HcWorld(m,.8f),at,big?4.8f:4.0f,big?12:9);Pop(f.Light("Cane cracks",spot+face*.8f,big?4.3f:3.5f,white,Surface.Starburst,1),at-.01f,.19f);Slivers(f,spot+face*.3f,way,1.5f,9,hot,at,.11f);Stagger(c,m,at,way,big?.45f:.24f,big?.4f:.2f,big?.95f:.23f);
            for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f+at);var bit=LeafBit(f,"Burning leaf",spot,o,.14f,.3f,j%2==0?hot:CanLeafPale,Surface.Bark);Lit(bit,j%2==0?.8f:.1f);Arc(bit,spot+face*.3f,(foot+o*(.8f+.1f*j))with{Z=.05f},.6f,8);bit.SwingDegrees=240;Brief(bit,at+.008f*j,.55f);}}
        HcLamp(f.Hub("Cane lamp",chest),c,hot,6,2.6f,one-.02f,1.9f);
        return 0;
    }

    // ── Claw Flurry · the river's teeth ──────────────────────────────────────
    static float RedBelly(Vector3 p,bool open)
    {
        // Swims +X. Deep in the body, thin across, all jaw.
        float u=(p.X+.55f)/1.1f;float deep=.34f*MathF.Pow(MathF.Max(0,MathF.Sin(Math.Clamp(u,0,1)*MathF.PI*.94f+.1f)),.6f);float d=new Vector3(p.X*.56f,p.Y*2.1f,p.Z*(1.06f+.35f*MathF.Max(0,-p.X)))*1f is var e?(e.Length()-.33f)*.5f:0;_=deep;
        d=Join(d,MathF.Max(MathF.Abs(p.Y)-.022f,MathF.Max(MathF.Abs(p.X+.74f)-.2f,MathF.Abs(p.Z)-.1f-.95f*MathF.Max(0,-p.X-.6f)))*.7f,.03f);d=Bite(d,Egg(p,new(-1.0f,0,0),new(.14f,.1f,.14f)),.02f);
        d=Join(d,MathF.Max(MathF.Abs(p.Y)-.02f,MathF.Max(MathF.Abs(p.X+.08f)-.26f,MathF.Max(p.Z-.52f+.45f*MathF.Abs(p.X+.2f),.2f-p.Z)))*.7f,.02f);d=Join(d,MathF.Max(MathF.Abs(p.Y)-.02f,MathF.Max(MathF.Abs(p.X+.22f)-.18f,MathF.Max(-p.Z-.46f+.4f*MathF.Abs(p.X+.3f),.2f+p.Z)))*.7f,.02f);
        float gape=open?.42f:.1f;var hinge=new Vector3(.18f,0,-.05f);var q=p-hinge;float ang=MathF.Atan2(q.Z,q.X);if(q.X>0&&MathF.Abs(ang+.12f)<gape)d=MathF.Max(d,MathF.Min(gape-MathF.Abs(ang+.12f),q.X)*q.Length()*.8f);
        for(int k=0;k<5;k++)foreach(int s in new[]{-1,1})foreach(int j in new[]{-1,1}){float a=-.12f+j*gape,r=.2f+.055f*k;var root=hinge+new Vector3(r*MathF.Cos(a),s*.085f*(1-k*.14f),r*MathF.Sin(a));d=Join(d,Rod(p,root,root+new Vector3(-MathF.Sin(a)*-j*.0f,0,-j*.085f),.026f,.004f),.008f);}
        foreach(int s in new[]{-1,1})d=Join(d,Egg(p,new(.3f,s*.125f,.13f),new(.055f,.03f,.055f)),.01f);return d;
    }
    static ArrayMesh BellyMesh(bool open)=>Of("red belly "+open,p=>RedBelly(p,open),new(-1.0f,-.2f,-.52f),new(.66f,.2f,.58f),.0205f,p=>new(MathF.Abs(p.Y)>.12f&&new Vector2(p.X-.3f,p.Z-.13f).Length()<.05f?1f:p.X>.2f&&MathF.Abs(p.Z+.09f)<.12f&&MathF.Abs(p.Y)<.06f?.6f:0,p.Z<-.1f+.05f*p.X?.95f:0,p.Z>.12f?.55f:MathF.Abs(p.X-.16f)<.018f&&p.Z>-.1f?.8f:0));
    float RiverTeeth(Casting c)
    {
        c.Beats(.5f,.66f,1.46f,2.3f);
        var hits=new[]{.72f,.96f,1.2f};
        var f=WakeRoom(c,2.48f);int m=c.Marks[0],home=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?1:-1);var fh=(face with{Z=0}).Normalized();Color water=new("3aa0d8"),pale=new("d6f4ff"),deep=new("0f3450");var scale=new RotSkin(new("5f93a8"),new("c23a1c"),pale,water.Darkened(.2f),.45f,.7f,.12f,0,.12f,.004f);
        // The grass under them is a river now.
        HcGrow(f.Floor("Dark river",foot+SZ*.05f,3.6f,deep,Surface.Corona,1),.06f,.3f,2.2f,.4f);HcGrow(f.Floor("River skin",foot+SZ*.07f,3.4f,water,Surface.Wave,.8f),.1f,.3f,2.2f,.4f);for(int k=0;k<5;k++)Brief(f.Floor("River ring",foot+SZ*.08f,2.2f+.4f*k,k%2==0?water:pale,Surface.Wave,.75f),.14f+.2f*k,.5f,.35f);
        (Vector3 a,Vector3 b,Vector3 z)[] way=[(foot-over*1.9f+fh*.6f,chest-SZ*.05f+fh*.38f-over*.1f,foot+over*1.5f+fh*.8f),(foot+over*1.75f-fh*.75f,chest+SZ*.34f+fh*.38f+over*.1f,foot-over*1.55f+fh*.75f),(foot-over*1.4f+fh*1.2f,chest+fh*.44f-over*.12f+SZ*.12f,default)];
        for(int k=0;k<3;k++){int kk=k;var (a,b,z)=way[k];float at=hits[k],go=at-.3f;a.Z=-.3f;z.Z=-.3f;bool last=k==2;
            // Before each jump a fin goes round.
            var fin=f.Hub("Circling fin",default);HcSpan(fin,.2f+.06f*k,go+.02f,.05f);fin.Animate=(p,l)=>{float t=l+fin.StartAt;float g=kk*2.1f+t*3.4f;var o=SX.Rotated(SZ,g);var at0=(foot+o*1.35f).Lerp(a with{Z=0},Ease(t,go-.18f,go));p.Node.Position=at0 with{Z=.05f};p.Node.Basis=Turned(p,new Basis(SZ,g+MathF.PI/2));};HcSpan(On(f.Limb("Fin",new(-.12f,0,0),new(.1f,0,.36f),.2f,new Color("3f6f86"),Surface.Mint,kind:Shape.Cone),fin),.2f+.06f*k,go+.02f,.05f);
            Vector3 Swim(float t){if(t<at){float u=Math.Clamp((t-go)/.3f,0,1);return a.Lerp(b,u)+SZ*(.55f*Crest(u));}if(!last){float u=Math.Clamp((t-at-.03f)/.36f,0,1);return b.Lerp(z,u)+SZ*(.6f*Crest(u));}return b+over*(.05f*MathF.Sin((t-at)*34)*MathF.Exp(-2.5f*(t-at)))-SZ*(1.5f*Ease(t,1.72f,1.96f));}
            foreach(bool wide in new[]{true,false}){bool gap=wide;Flesh(f,null,"Red belly",()=>BellyMesh(gap),scale,gap?go:at-.012f,gap?at-.012f:last?1.96f:at+.42f,t=>{float e=.012f;var w=last&&t>at?(b-a+SZ*.4f).Normalized():(Swim(t+e)-Swim(t-e));if(w.Length()<.001f)w=over;w=w.Normalized();float wag=.14f*MathF.Sin(t*38+kk);w=w.Rotated(SZ,wag*(last&&t>at?.9f:.5f));var y=SZ.Cross(w).Normalized();return Put(Swim(t)-w*.55f,new Basis(w,y,w.Cross(y)),1.26f);},gap?.04f:.004f,gap?.004f:.08f,(q,t)=>q.SetShaderParameter("ember",.35f+1.1f*Near(MathF.Abs(t-at),.14f)));}
            foreach(var (p,t) in last?new[]{(a,go)}:new[]{(a,go),(z,at+.37f)}){var pool=p with{Z=.07f};Brief(f.Floor("Leap ring",pool,1.7f,pale,Surface.Wave,.9f),t,.36f,.3f);for(int j=0;j<6;j++){var o=SX.Rotated(SZ,j*1.05f+k);var drop=Lit(f.Ovoid("River drop",pool,SZ,.08f,.17f,j%2==0?pale:water,Surface.Plain),.45f);Arc(drop,pool,pool+o*(.4f+.08f*j),.75f,8);Brief(drop,t+.006f*j,.36f);}}
            InkStroke(f,"River leap",t=>Swim(t)-SZ*.02f,t=>(Math.Clamp(t-.15f,go,at-.004f),Math.Clamp(t,go+.004f,at)),face,SZ,.09f,.2f,go,at+.18f,(pale,water,deep));
            HcBurst(c,HcWorld(m),at,last?4.6f:3.3f,last?11:6);Pop(f.Light("River bite",b+face*.7f,last?4.1f:3.0f,pale,Surface.Starburst,1),at-.01f,.18f);Stagger(c,m,at,((b-a)with{Z=0}).Normalized(),last?.3f:.18f,last?.28f:.14f,last?.95f:.23f);}
        // The last one does not let go, and what it drinks goes home.
        var bite=way[2].b;var post=HcChest(c,home)+face*.3f;for(int j=0;j<9;j++){float at=1.3f+.05f*j;int jj=j;var hub=f.Hub("Drunk life",default);HcSpan(hub,at,at+.46f,.03f);hub.Animate=(p,l)=>{float u=Math.Clamp(l/.45f,0,1);p.Node.Position=bite.Lerp(post,u*u*(3-2*u))+SZ*(1.3f*Crest(u))+x*(.16f*MathF.Sin(jj*2.3f+u*5));};HcSpan(On(Lit(f.Ovoid("Life drop",default,SZ,.15f,.22f,j%3==0?pale:Vow,Surface.Plain),.95f),hub),at,at+.46f,.05f);}
        GreenRise(f,c,home,1.76f);HcLamp(f.Hub("River lamp",chest),c,water,6,2.2f,hits[0]-.02f,1.9f);
        return 0;
    }

    // Someone who has been killed goes down and does not get up while the scene lasts.
    void Fell(Casting c,int m,float t,Vector3 way,float until)
    {
        var body=Figures[m].GetChild<Node3D>(0);var dir=new Vector3(way.X,0,-way.Y).Normalized();Transform3D rest=default;var tween=Figures[m].CreateTween();tween.TweenInterval(Math.Max(.001f,c.Clock.Real(t)));tween.TweenCallback(Callable.From(()=>rest=body.Transform));
        tween.TweenMethod(Callable.From<float>(l=>{float h=l<.44f?Crest(l/.44f):l<.62f?.12f*Crest((l-.44f)/.18f):0,s=Ease(l,.05f,.46f);body.Transform=new(new Basis(Vector3.Up.Cross(dir).Normalized(),1.45f*s)*rest.Basis,rest.Origin+Vector3.Up*(.95f*h)+dir*(.5f*s));}),0f,until-t,(until-t)*Math.Max(.45f,c.K));
        tween.TweenInterval(.6f);tween.TweenCallback(Callable.From(()=>body.Transform=rest));
    }

    // ── Flying Pounce · the log on two vines ─────────────────────────────────
    static float SwingLog(Vector3 p)
    {
        // Along X. The front is a cat's face, cut with an axe.
        float r=new Vector2(p.Y,p.Z).Length(),a=MathF.Atan2(p.Z,p.Y);float bark=.02f*MathF.Sin(a*11+.7f*MathF.Sin(p.X*4))+.012f*MathF.Sin(a*23+p.X*7);float d=MathF.Max(r-.4f-(p.X<.62f?bark:0),MathF.Abs(p.X+.15f)-1.1f)*.8f;d=Join(d,Rod(p,new(-.5f,.3f,.15f),new(-.42f,.62f,.4f),.09f,.075f),.04f);foreach(float x in new[]{-.85f,.42f})foreach(float o in new[]{-.05f,.05f})d=Join(d,Hoop(p,new(x+o,0,0),SX,.42f,.045f),.015f);
        d=Join(d,Egg(p,new(.98f,0,-.09f),new(.17f,.19f,.13f)),.04f);foreach(int s in new[]{-1,1}){d=Join(d,Rod(p,new(.7f,s*.26f,.26f),new(.74f,s*.36f,.56f),.13f,.03f),.04f);d=Bite(d,Egg(p,new(.99f,s*.19f,.12f),new(.12f,.11f,.065f)),.015f);d=Join(d,Rod(p,new(1.0f,s*.08f,.2f),new(.95f,s*.33f,.27f),.045f,.035f),.02f);d=Join(d,Rod(p,new(1.0f,s*.13f,-.2f),new(1.04f,s*.13f,-.42f),.045f,.008f),.015f);for(int k=0;k<2;k++)d=Bite(d,Rod(p,new(1.0f,s*.17f,-.08f-.06f*k),new(.92f,s*.4f,-.05f-.1f*k),.016f,.016f),.008f);}
        return Bite(d,Slab(p,new(1.0f,0,-.24f),new(.1f,.2f,.025f),.01f),.015f);
    }
    static float TwistVine(Vector3 p){float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float z=Math.Clamp(p.Z,0,1);return MathF.Max(r-.055f-.016f*MathF.Sin(a*2+z*44),MathF.Abs(p.Z-.5f)-.5f)*.75f;}
    float VineLog(Casting c)
    {
        c.Beats(.56f,.98f,1.46f,2.3f);
        const float hit=1.2f,go=.84f;
        var f=WakeRoom(c,2.48f);var s=CanopyStudy!;bool kill=!s.Clean&&!s.Improved;int m=c.Marks[0],home=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?1:-1);var fh=(face with{Z=0}).Normalized();Color wind=new("7dffa0"),pale=new("eafff0"),deep=new("124a30");
        var wood=new RotSkin(new("6d4c2e"),new("b58a50"),wind,new("2a9a50"),.45f,5f,.25f,0,.2f,.015f);var vine=new RotSkin(CanLeaf,CanLeafPale,wind,new("2a9a50"),.3f,5f,.35f,0,.25f,.02f);const float size=1.12f,arm=5.2f;var way=(over+fh*.42f).Normalized();
        // It hangs from something too high to see. It is drawn back, it waits, and it is let go.
        var rest=chest+SZ*.18f-way*(1.12f*size+.2f);var pivot=rest+SZ*arm;
        float Angle(float t){float drawn=-1.0f;if(t<go)return drawn-.05f*Ease(t,.6f,go-.06f)+.03f*MathF.Sin(t*6)*(1-Ease(t,.4f,.7f));if(t<hit){float u=(t-go)/(hit-go);return Mathf.Lerp(-1.05f,0,u*u*(1.6f-.6f*u));}float l=t-hit;return .3f*MathF.Sin(MathF.Min(l*3.0f,MathF.PI))-.16f*Ease(l,1.0f,1.3f);}
        Vector3 At(float t){float a=Angle(t);var drop=(-SZ).Rotated(SZ.Cross(way).Normalized(),-a);return pivot+drop*arm+SZ*(3.4f*(1-Ease(t,.08f,.46f)));}
        Basis Log(float t)=>new Basis(SZ.Cross(way).Normalized(),-Angle(t)*.55f)*Stand(way,SZ);
        Flesh(f,null,"Swinging log",()=>Of("swinging log",SwingLog,new(-1.34f,-.52f,-.52f),new(1.2f,.72f,.66f),.0285f,p=>{bool eye=p.X>.85f&&MathF.Abs(MathF.Abs(p.Y)-.19f)<.1f&&MathF.Abs(p.Z-.12f)<.06f&&p.X<1.0f;return new(eye?1f:p.X>.88f&&MathF.Abs(p.Z+.24f)<.03f&&MathF.Abs(p.Y)<.2f?.8f:0,p.X>.66f||p.X<-1.2f?.85f:0,p.X<.6f&&MathF.Sin(MathF.Atan2(p.Z,p.Y)*11)<-.4f?.5f:0);}),wood,.1f,2.12f,t=>Put(At(t),Log(t),size),.2f,.34f,(q,t)=>q.SetShaderParameter("ember",.3f+.6f*Ease(t,.6f,.8f)+1.0f*Near(MathF.Abs(t-hit),.2f)));
        foreach(float at in new[]{-.85f,.42f})foreach(int half in new[]{0,1}){int hh=half;float xx=at;Flesh(f,null,"Hanging vine",()=>Of("hanging vine",TwistVine,new(-.085f,-.085f,-.01f),new(.085f,.085f,1.01f),.0155f,p=>new(MathF.Sin(MathF.Atan2(p.Y,p.X)*2+p.Z*44)<-.7f?.5f:0,MathF.Sin(p.Z*21)>.7f?.9f:0,0)),vine,.1f,2.14f,t=>{var a=At(t)+Log(t)*new Vector3(xx,0,.4f)*size;var top=pivot+way*(xx*.9f)+SZ*(3.4f*(1-Ease(t,.08f,.46f)));var w=top-a;float len=w.Length()*.5f;w=w.Normalized();a+=w*(len*hh);var y=way.Cross(w).Normalized();return new(new Basis(y.Cross(w),y,w)*Basis.FromScale(new Vector3(1.1f,1.1f,len)),a);},.2f,.34f);}
        InkStroke(f,"Log rush",t=>At(t)-SZ*.1f,t=>(Math.Clamp(t-.13f,go,hit-.004f),Math.Clamp(t,go+.004f,hit)),face,SZ,.1f,.2f,go,hit+.22f,(pale,wind,deep));foreach(int k in new[]{-1,1}){int kk=k;InkStroke(f,"Log wind",t=>At(t)+SZ*(.45f*kk),t=>(Math.Clamp(t-.18f,go+.06f,hit-.004f),Math.Clamp(t,go+.064f,hit)),face,SZ,.06f,.2f,go+.06f,hit+.3f,(pale,wind,deep));}
        for(int j=0;j<9;j++){int jj=j;float at=.12f+.05f*j;var hub=f.Hub("Falling leaf",default);HcSpan(hub,at,at+1.0f,.08f);var from=rest-way*(3.0f-.4f*(j%5))+SZ*(2.6f+.2f*(j%3))+fh*(.3f*(j%3-1));hub.Animate=(p,l)=>{p.Node.Position=from-SZ*(1.9f*l)+x*(.25f*MathF.Sin(l*6+jj));p.Node.Basis=Turned(p,new Basis(fh,l*4+jj)*new Basis(SX,l*3));};HcSpan(On(LeafBit(f,"Canopy leaf",default,SZ,.16f,.32f,j%2==0?CanLeafPale:CanLeaf,Surface.Bark),hub),at,at+1.0f,.1f);}
        var spot=chest+SZ*.15f;HcBurst(c,HcWorld(m),hit,5.4f,14);Pop(f.Light("Log lands",spot+face*.9f,4.9f,pale,Surface.Starburst,1),hit-.01f,.22f);Slivers(f,spot+face*.3f,way,1.9f,12,new("b58a50"),hit,.12f);HcLamp(f.Hub("Log lamp",chest),c,wind,7,2.8f,hit-.02f,1.9f);if(kill)Fell(c,m,hit,way,3.2f);else Heave(c,m,hit,.5f,way,.55f,.1f,1.14f);foreach(int j in new[]{0,1}){var ring=Brief(f.Add("Log wind ring",Shape.Torus,spot+way*(.3f+.35f*j),1.3f+.6f*j,1.3f+.6f*j,j==0?pale:wind,Surface.Plain,Aim(way)),hit+.05f*j,.34f,.9f);ring.Thickness=.05f;Lit(ring,1);}
        if(kill){for(int j=0;j<6;j++){int jj=j;float at=1.5f+.04f*j;var hub=f.Hub("Kill wind",default);HcSpan(hub,at,at+.4f,.03f);var a=chest;var b=HcCrown(c,home)+SZ*.5f;hub.Animate=(p,l)=>{float u=Math.Clamp(l/.38f,0,1);p.Node.Position=a.Lerp(b,u)+SZ*(1.1f*Crest(u))+x*(.12f*(jj-2.5f)*Crest(u));};HcSpan(On(Lit(f.Ovoid("Kill mote",default,SZ,.12f,.2f,wind,Surface.Plain),.9f),hub),at,at+.4f,.05f);}}

        return 0;
    }

    // ── Still as Grass · the mantis ──────────────────────────────────────────
    static float MantisBody(Vector3 p)
    {
        // Stands along Z, looks along +X. Everything about it is a leaf or a stem.
        float d=Chain(p,.05f,(new(-.62f,0,.42f),.05f),(new(-.42f,0,.5f),.15f),(new(-.1f,0,.62f),.12f),(new(.06f,0,.8f),.075f),(new(.16f,0,1.35f),.055f),(new(.2f,0,1.72f),.075f));d=Join(d,Egg(p,new(.28f,0,1.83f),new(.13f,.1f,.11f)),.04f);foreach(int s in new[]{-1,1}){d=Join(d,Egg(p,new(.27f,s*.14f,1.92f),new(.08f,.075f,.095f)),.02f);d=Join(d,Chain(p,.02f,(new(.32f,s*.05f,1.93f),.018f),(new(.5f,s*.16f,2.22f),.014f),(new(.42f,s*.3f,2.5f),.006f)),.015f);
            // Shield-shaped flaps on the neck, and four stem legs.
            var q=p-new Vector3(.12f,s*.13f,1.3f);d=Join(d,MathF.Max(MathF.Abs(q.X-.4f*q.Y*q.Y)-.016f,new Vector2(q.Y/.17f,q.Z/.34f).Length()*.17f-.17f)*.7f,.02f);d=Join(d,Chain(p,.03f,(new(-.02f,s*.08f,.62f),.045f),(new(.2f,s*.52f,.78f),.03f),(new(.34f,s*.78f,.0f),.02f)),.03f);d=Join(d,Chain(p,.03f,(new(-.3f,s*.08f,.52f),.045f),(new(-.5f,s*.5f,.78f),.03f),(new(-.72f,s*.72f,.0f),.02f)),.03f);}
        return d;
    }
    static float MantisWing(Vector3 p){float u=(p.Z+.1f)/1.5f;float w=.3f*MathF.Pow(MathF.Max(0,MathF.Sin(Math.Clamp(u,0,1)*MathF.PI)),.7f);float d=MathF.Max(MathF.Max(MathF.Abs(p.X-.35f*p.Y*p.Y)-.014f,MathF.Abs(p.Y)-w),MathF.Abs(p.Z-.65f)-.75f)*.68f;return Join(d,Rod(p,new(0,0,-.1f),new(.02f,0,1.38f),.026f,.008f),.02f);}
    static float MantisArm(Vector3 p,bool fore)
    {
        // Upper: the hinge is at the origin and it reaches +X. Fore: it folds back against that, with hooks inside.
        if(!fore){float d=Chain(p,.03f,(default,.06f),(new(.35f,0,.03f),.095f),(new(.82f,0,0),.055f));for(int k=0;k<6;k++)d=Join(d,Rod(p,new(.2f+.1f*k,0,-.06f),new(.23f+.1f*k,0,-.17f),.022f,.004f),.01f);return d;}
        float e=Chain(p,.03f,(default,.055f),(new(.4f,0,-.02f),.065f),(new(.82f,0,-.1f),.035f),(new(1.02f,0,-.26f),.006f));for(int k=0;k<7;k++)e=Join(e,Rod(p,new(.14f+.095f*k,0,-.05f),new(.11f+.095f*k,0,-.18f),.022f,.004f),.01f);return e;
    }
    float GrassMantis(Casting c)
    {
        c.Beats(.68f,1.34f,1.86f,2.62f);
        const float blow=.62f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=CanopyStudy!;int m=s.Foe,friend=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var hurt=HcChest(c,friend);var d=GunWay(c,chest);var over=x*(d.Dot(x)<0?1:-1);var fh=(face with{Z=0}).Normalized();Color gold=new("ffd25e"),white=new("fffbe2"),amber=new("c88a1e");
        var body=new RotSkin(new("c79a9c"),new("9a3f62"),gold,new("d08a18"),.5f,5f,.35f,0,.15f,.004f);var petal=new RotSkin(new("d0a8a4"),new("a8446c"),gold,new("c86a5a"),.4f,5f,.35f,0,.15f,.004f);var blade=new RotSkin(new("9c9a42"),new("d8c878"),gold,new("c89018"),.4f,5f,.35f,0,.3f,.03f);
        // A stand of pale grass that was not there before. It does nothing. Then someone hits a friend.
        var post=(foot-over*1.9f+fh*.2f)with{Z=0};var look=Stand((over+fh*.45f).Normalized(),SZ);const float size=1.36f;
        for(int j=0;j<15;j++){int jj=j;float a=j*2.4f,r=.18f+.055f*j;var p0=post+new Vector3(MathF.Cos(a),MathF.Sin(a)*.8f,0)*r;float tall=1.5f+.42f*((j*5)%4)/3f,at=.05f+.014f*j;var lean0=(new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.16f+SZ).Normalized();
            Flesh(f,null,"Still grass",()=>Of("still grass",p=>{float u=Math.Clamp(p.Z,0,1);float w=.055f*MathF.Pow(1-u,.55f);return MathF.Max(MathF.Max(MathF.Abs(p.X-3.2f*p.Y*p.Y-.1f*u*u)-.011f,MathF.Abs(p.Y)-w),MathF.Abs(p.Z-.5f)-.5f)*.7f;},new(-.03f,-.075f,-.01f),new(.14f,.075f,1.01f),.0135f,p=>new(MathF.Abs(p.Y)<.012f?.7f:0,p.Z<.35f?.9f:0,0)),blade,at,1.5f,t=>{float up=Ease(t,at,at+.26f);float quake=t>blow&&t<1.1f?.09f*MathF.Sin(t*48+jj)*Near(MathF.Abs(t-.86f),.24f):0;float part=1.9f*Ease(t,1.0f,1.18f);var lay=(lean0+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*part+x*quake).Normalized();var y=lay.Cross(SX.Rotated(SZ,a)).Normalized();return new(new Basis(y.Cross(lay),y,lay)*Basis.FromScale(new Vector3(1.3f,1.7f,tall*up+.001f)),p0);},.06f,.3f);}
        GraveDust(f,post,.08f,.6f,gold);
        // The blow that starts it.
        var from=chest+SZ*.2f;Color foe=new("ff6a4a");InkStroke(f,"Foe's blow",t=>{float u=Math.Clamp((t-.36f)/.26f,0,1);return from.Lerp(hurt,u)+SZ*(.8f*Crest(u));},t=>(Math.Clamp(t-.13f,.36f,blow-.004f),Math.Clamp(t,.364f,blow)),face,SZ,.1f,.2f,.36f,blow+.16f,(new Color("ffd8c0"),foe,new Color("5a140c")));HcBurst(c,HcWorld(friend),blow,2.8f,6);Pop(f.Light("Friend struck",hurt+face*.7f,2.6f,foe,Surface.Starburst,1),blow-.01f,.18f);Stagger(c,friend,blow,(hurt-from)with{Z=0},.24f,.2f,.7f);
        // Two eyes, and then the grass stands up.
        float Rise(float t)=>Ease(t,.84f,1.22f);float Lunge(float t)=>t<hit?.2f*MathF.Pow(Math.Clamp((t-1.36f)/(hit-1.36f),0,1),2)-.18f*Ease(t,1.24f,1.36f)*(1-Ease(t,1.38f,1.46f)):.2f-.2f*Ease(t,1.8f,2.1f);
        Vector3 Base(float t)=>post+look*SX*Lunge(t)-SZ*(1.0f*(1-Rise(t)));Basis Tall(float t){float bow=.5f*(1-Rise(t))+.3f*Math.Clamp((t-1.4f)/.2f,0,1)*(1-Ease(t,1.8f,2.1f))+.05f*MathF.Sin(t*4);return new Basis(look*SY,bow)*look;}
        Flesh(f,null,"Grass mantis",()=>Of("grass mantis",MantisBody,new(-.84f,-.86f,-.03f),new(.6f,.86f,2.54f),.0275f,p=>new(p.Z>1.84f&&MathF.Abs(p.Y)>.1f&&p.Z<2.03f?1f:MathF.Abs(MathF.Abs(p.Y)-.13f)<.02f&&p.Z is >1f and <1.6f?.6f:0,p.Z<.8f&&MathF.Abs(p.Y)>.12f?.8f:p.Z<.6f?.5f:0,0)),body,.84f,2.44f,t=>Put(Base(t),Tall(t),size),.14f,.36f,(q,t)=>q.SetShaderParameter("ember",.35f+.8f*Near(MathF.Abs(t-hit),.24f)));
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Mantis wing",()=>Of("mantis wing",MantisWing,new(-.05f,-.34f,-.14f),new(.12f,.34f,1.44f),.0195f,p=>new(MathF.Abs(MathF.Sin(p.Z*17-MathF.Abs(p.Y)*9))<.14f?.55f:MathF.Abs(p.Y)<.03f?.8f:0,p.Z>.95f?.8f:0,0)),petal,1.0f,2.4f,t=>{float spread=Ease(t,1.1f,1.32f)*(1-.55f*Ease(t,1.8f,2.1f));var b=Tall(t);return Put(Base(t)+b*new Vector3(-.22f,.07f*kk,.68f)*size,b*new Basis(SX,-kk*(.2f+.62f*spread))*new Basis(SY,-.8f+.45f*spread),size*1.05f);},.12f,.34f);
            float Up(float t)=>t<1.3f?.55f:t<hit?Mathf.Lerp(.55f,-.02f,MathF.Pow(Math.Clamp((t-1.38f)/(hit-1.38f),0,1),1.6f)):Mathf.Lerp(-.02f,.5f,Ease(t,1.82f,2.1f));float Fold(float t)=>t<hit-.12f?2.7f:t<hit-.02f?Mathf.Lerp(2.7f,.25f,Ease(t,hit-.12f,hit-.02f)):t<1.8f?Mathf.Lerp(.25f,1.15f,Ease(t,hit-.02f,hit+.06f)):Mathf.Lerp(1.15f,2.4f,Ease(t,1.8f,2.1f));
            Transform3D Shoulder(float t){var b=Tall(t);return Put(Base(t)+b*new Vector3(.2f,.12f*kk,1.42f)*size,b*new Basis(SZ,kk*(.42f-.22f*Ease(t,1.4f,hit)))*new Basis(SY,-Up(t)),size*1.12f);}
            Flesh(f,null,"Mantis arm",()=>Of("mantis upper",p=>MantisArm(p,false),new(-.1f,-.13f,-.2f),new(.92f,.13f,.16f),.0175f,p=>new(p.Z<-.09f?.8f:0,p.X>.6f?.7f:0,0)),body,.92f,2.42f,Shoulder,.1f,.36f);
            Flesh(f,null,"Mantis hook",()=>Of("mantis fore",p=>MantisArm(p,true),new(-.09f,-.11f,-.32f),new(1.06f,.11f,.1f),.0175f,p=>new(p.Z<-.09f||p.X>.82f?.95f:0,p.X<.2f?.7f:0,0)),body,.92f,2.42f,t=>{var h=Shoulder(t);return new(h.Basis*new Basis(SY,Fold(t)),h*new Vector3(.82f,0,0));},.1f,.36f,(q,t)=>q.SetShaderParameter("ember",.4f+1.4f*Near(MathF.Abs(t-hit),.2f)));
            InkStroke(f,"Hook flash",t=>{var h=Shoulder(t);return h*new Vector3(.82f,0,0)+h.Basis*(new Basis(SY,Fold(t))*new Vector3(.9f,0,-.1f));},t=>(Math.Clamp(t-.07f,1.46f,hit-.004f),Math.Clamp(t,1.464f,hit)),face,SZ,.08f,.2f,1.46f,hit+.22f,(white,gold,amber));}
        HcBurst(c,HcWorld(m,.75f),hit,4.7f,11);Pop(f.Light("Hooks land",chest+fh*.3f+face*.7f,4.3f,white,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.4f,over,1.6f,10,gold,hit,.11f);Stagger(c,m,hit,-over,.3f,.24f,.95f);HcLamp(f.Hub("Mantis lamp",post+SZ*1.6f+fh*.7f),c,gold,5,2.2f,.9f,2.3f);
        for(int j=0;j<10;j++){var o=x.Rotated(face,j*.628f);var bit=LeafBit(f,"Gold grass",chest,o,.1f,.36f,j%2==0?gold:new Color("a8a04a"),Surface.Bark);Arc(bit,chest+face*.3f,(foot+o*(.8f+.1f*(j%5)))with{Z=.05f},.6f,8);bit.SwingDegrees=200;Brief(bit,hit+.006f*j,.6f);}
        return 0;
    }

    // ── Feed the Pride · the plants that swallow ─────────────────────────────
    static float PitcherCup(Vector3 p)
    {
        // The mouth is at the origin and opens along +X. The belly hangs behind and below it.
        float d=1e6f;var line=new[]{(new Vector3(0,0,0),.42f),(new Vector3(-.4f,0,-.04f),.38f),(new Vector3(-.85f,0,-.2f),.4f),(new Vector3(-1.2f,0,-.52f),.34f),(new Vector3(-1.42f,0,-.95f),.16f),(new Vector3(-1.46f,0,-1.4f),.075f)};for(int j=0;j<line.Length-1;j++)d=Join(d,Rod(p,line[j].Item1,line[j+1].Item1,line[j].Item2,line[j+1].Item2),.08f);
        float inner=1e6f;for(int j=0;j<3;j++)inner=Join(inner,Rod(p,line[j].Item1+SX*(j==0?.25f:0),line[j+1].Item1,line[j].Item2-.06f,line[j+1].Item2-.07f),.05f);d=Bite(d,inner,.02f);d=MathF.Max(d,p.X-.06f);float a=MathF.Atan2(p.Z,p.Y);d=Join(d,Hoop(p,new(.05f,0,0),SX,.42f,.075f)+.012f*MathF.Sin(a*26),.02f);
        for(int k=0;k<9;k++){float b=-2.6f+.52f*k-.48f;var o=new Vector3(0,MathF.Cos(b),MathF.Sin(b));if(o.Z>.55f)continue;d=Join(d,Rod(p,o*.38f+SX*.06f,o*.25f+SX*.17f,.036f,.005f),.012f);}
        foreach(int s in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(-.05f,s*.43f,-.1f),.025f),(new(-.55f,s*.44f,-.22f),.035f),(new(-1.1f,s*.34f,-.62f),.02f)),.03f);return d;
    }
    static float PitcherLid(Vector3 p){float r=new Vector2((p.X-.42f)/.55f,p.Y/.5f).Length();float d=MathF.Max(MathF.Abs(p.Z-.12f+.4f*MathF.Pow(p.X-.42f,2)+.3f*p.Y*p.Y)-.028f,(r-1)*.45f)*.72f;d=Join(d,Rod(p,default,new(.8f,0,.09f),.05f,.015f),.03f);return Join(d,Rod(p,new(-.02f,-.1f,0),new(-.02f,.1f,0),.055f,.055f),.02f);}
    float PitcherPride(Casting c)
    {
        c.Beats(.68f,1.34f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);int home=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color blood=new("ff3a5a"),pale=new("ffd2d8"),plum=new("3a0f34");var cup=new RotSkin(new("5e2348"),new("4c7a34"),blood,new("b01030"),.45f,5f,.5f,0,.35f,.05f);var stem=new RotSkin(new("3d5c2c"),new("6a2a48"),blood,new("c01838"),.35f,5f,.4f,0,.3f,.03f);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i],row=i;var foot=HcFoot(c,m);var crown=HcCrown(c,m);float lag=.06f*i,gulp=hit+.02f*i;var side=x*(i%2==0?-1:1);if(side.Dot(WatchWay(c,s_foe()))<0&&c.Marks.Length==1)side=-side;var root=(foot-fh*1.0f+side*.95f)with{Z=0};var peak=root+SZ*(crown.Z+1.15f)-fh*.1f;float size=.98f;
            var way=((foot-root)with{Z=0}).Normalized();var above=crown+SZ*.62f-way*.1f;var down=crown-SZ*.28f;
            // It comes up shut, opens over their heads, thinks about it, and eats.
            Vector3 Mouth(float t){float up=Ease(t,.12f+lag,.72f+lag);var rise=root.Lerp(peak-SZ*.35f,up);var wait=above+SZ*(.06f*MathF.Sin(t*5+row));var p=rise.Lerp(wait,Ease(t,.7f+lag,1.12f+lag));if(t>1.44f)p=p.Lerp(down,MathF.Pow(Math.Clamp((t-1.44f)/(gulp-1.44f),0,1),2));if(t>gulp)p=down.Lerp(peak-SZ*.2f,Ease(t,1.92f+lag,2.3f+lag))+SZ*(.07f*MathF.Sin((t-gulp)*26)*MathF.Exp(-3*(t-gulp)));return p;}
            Vector3 Gape(float t){float over_=Ease(t,.7f+lag,1.12f+lag)*(1-Ease(t,1.92f+lag,2.26f+lag));return (SZ*.75f+way*.4f).Normalized().Lerp((-SZ*1.0f+way*.22f).Normalized(),over_)is var g&&g.Length()>.15f?g.Normalized():way;}
            Basis Cup(float t){var w=Gape(t);var y=SZ.Cross(way).Normalized();var z=w.Cross(y).Normalized();return new Basis(w,y,z);}
            float Bulge(float t)=>1+.16f*Crest((t-gulp)/.24f)+.05f*MathF.Sin(t*7);
            Flesh(f,null,"Pitcher",()=>Of("pitcher cup",PitcherCup,new(-1.6f,-.56f,-1.5f),new(.24f,.56f,.56f),.0285f,p=>new(p.X>.0f?.85f:MathF.Abs(MathF.Sin(p.X*9+p.Z*6+2*MathF.Sin(p.Y*7)))<.1f?.6f:0,p.X<-.95f?.9f:MathF.Sin(p.X*13+p.Y*9)>.75f?.5f:0,p.X is >-.3f and <0&&new Vector2(p.Y,p.Z).Length()<.34f?.9f:0)),cup,.12f+lag,2.5f,t=>new(Cup(t)*Basis.FromScale(new Vector3(size,size*Bulge(t),size*Bulge(t))*(.35f+.65f*Ease(t,.12f+lag,.62f+lag))),Mouth(t)),.1f,.36f,(q,t)=>q.SetShaderParameter("ember",.3f+1.2f*Near(MathF.Abs(t-gulp-.05f),.24f)));
            Flesh(f,null,"Pitcher lid",()=>Of("pitcher lid",PitcherLid,new(-.1f,-.56f,-.14f),new(1.02f,.56f,.2f),.0215f,p=>new(MathF.Abs(MathF.Sin(MathF.Atan2(p.Y,p.X)*9))<.16f?.6f:0,p.X>.75f?.7f:0,0)),cup,.12f+lag,2.5f,t=>{var b=Cup(t);float open=1.9f*Ease(t,.84f+lag,1.16f+lag)*(1-Ease(t,gulp+.24f,gulp+.4f));float k=size*(.35f+.65f*Ease(t,.12f+lag,.62f+lag));return Put(Mouth(t)+b*new Vector3(.05f,0,.44f)*k,b*new Basis(SY,1.5f-open),k*1.0f);},.1f,.36f);
            // The stem is one living line from the ground to the cup.
            const int n=9;Vector3 Vine(float u,float t){var top=Mouth(t)+Cup(t)*new Vector3(-1.46f,0,-1.4f)*size*(.35f+.65f*Ease(t,.12f+lag,.62f+lag));var lift=root+SZ*(top.Z*.55f+.2f)-way*.55f;float v=1-u;return v*v*root+2*u*v*lift+u*u*top;}
            for(int j=0;j<n;j++){int jj=j;Flesh(f,null,"Pitcher stem",()=>Of("pitcher stem",p=>MathF.Max(new Vector2(p.X,p.Y).Length()-.075f-.012f*MathF.Sin(MathF.Atan2(p.Y,p.X)*3+p.Z*7),MathF.Abs(p.Z-.5f)-.54f)*.8f,new(-.11f,-.11f,-.06f),new(.11f,.11f,1.06f),.0185f,p=>new(MathF.Sin(MathF.Atan2(p.Y,p.X)*3+p.Z*7)<-.8f?.6f:0,p.Z>.8f?.6f:0,0)),stem,.1f+lag,2.5f,t=>{var a=Vine(jj/(float)n,t);var w=Vine((jj+1)/(float)n,t)-a;float len=MathF.Max(.01f,w.Length());w/=len;var y=w.Cross(way).Normalized();float swallow=Near(MathF.Abs((1-Math.Clamp((t-gulp-.12f)/.36f,0,1))*n-jj-.5f),1.1f)*(t>gulp+.1f&&t<gulp+.5f?1:0);float r=1.35f-.04f*jj+1.5f*swallow;return new(new Basis(y.Cross(w),y,w)*Basis.FromScale(new Vector3(r,r,len)),a);},.08f,.36f,(q,t)=>q.SetShaderParameter("ember",.25f+1.6f*Near(MathF.Abs((1-Math.Clamp((t-gulp-.12f)/.36f,0,1))*n-jj-.5f),1.2f)*(t>gulp+.1f&&t<gulp+.5f?1:0)));}
            GraveDust(f,root,.12f+lag,.7f,blood);TurfKick(f,root with{Z=.05f},.14f+lag,7,.8f);HcGrow(f.Floor("Pitcher roots",root+SZ*.04f,2.3f,SodDark,Surface.Fracture,1),.1f+lag,.2f,2.6f,.4f);
            for(int j=0;j<3;j++){float at=1.16f+.1f*j+lag;int jj=j;var hub=f.Hub("Pitcher drool",default);HcSpan(hub,at,at+.34f,.03f);hub.Animate=(p,l)=>p.Node.Position=above-SZ*(.1f+3.4f*l*l)+x*(.16f*(jj-1));HcSpan(On(Lit(f.Ovoid("Drool",default,SZ,.08f,.2f,blood,Surface.Plain),.6f),hub),at,at+.32f,.04f);}
            HcBurst(c,HcWorld(m,.95f),gulp,3.5f,7);Pop(f.Light("Pitcher eats",crown+face*.8f,3.2f,pale,Surface.Starburst,1),gulp-.01f,.18f);Heave(c,m,gulp,.16f,way,.08f,.12f,.6f);HcLamp(f.Hub("Pitcher lamp",crown+fh*.4f),c,blood,5,2f,gulp-.02f,2.3f);
            // The swallow goes down the stem, under the turf, and comes up at home.
            var a0=root with{Z=.07f};var b0=HcFoot(c,home)with{Z=.07f};var bend=a0.Lerp(b0,.5f)+(SZ.Cross(b0-a0)).Normalized()*(.6f*(i%2==0?1:-1));Vector3 Root(float u)=>(1-u)*(1-u)*a0+2*u*(1-u)*bend+u*u*b0;float leave=gulp+.46f;InkStroke(f,"Fed root",t=>Root(Math.Clamp((t-leave)/.3f,0,1)),t=>(Math.Clamp(t-.16f,leave,leave+.296f),Math.Clamp(t,leave+.004f,leave+.3f)),SZ,face,.12f,.25f,leave,2.62f,(pale,blood,plum));var lump=f.Hub("Fed lump",default);HcSpan(lump,leave,leave+.31f,.02f);lump.Animate=(p,l)=>p.Node.Position=Root(Math.Clamp(l/.3f,0,1));HcSpan(On(Lit(f.Ovoid("Swallow",default,SZ,.26f,.2f,blood.Darkened(.25f),Surface.Bark),.6f),lump),leave,leave+.31f,.03f);
            GreenRise(f,c,home,leave+.3f);
        }
        int s_foe()=>CanopyStudy!.Foe;
        return 0;
    }
}
