using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Treant's casts. What an old wood does to people: it grips, it winds, it shelters and it drinks. Amber sap is the light in all of it.
public partial class Valley
{
    public MarshalCase? OldwoodStudy;
    static readonly Color TreBark=new("46362a"),TreHeart=new("9a5c34"),TreRoot=new("6a4a30"),TrePith=new("c8a070"),TreSap=new("ffac38"),TreMoss=new("5e6a26"),TreWine=new("a8182c"),TrePale=new("fff3d0"),TreDark=new("2a1c12"),TreStone=new("6e6c66"),TreEarth=new("4e3a26");
    static readonly (Color,Color,Color) TreInk=(TrePale,TreSap,TreDark);
    static RotSkin Oaken(Color body,Color second,Color glow,float ember=.3f,float grain=2.2f,float gloss=.06f)=>new(body,second,glow,glow.Darkened(.35f),ember,grain,gloss,0,.2f,.008f);
    static float TreGrain(Vector3 p)=>.022f*MathF.Sin(MathF.Atan2(p.Y,p.X)*7+2.4f*MathF.Sin(p.Z*2.6f))+.012f*MathF.Sin(p.Z*13+3*MathF.Sin(p.X*5));
    // One length of twisted root, Z from 0 to 1, that is stretched between two moving points.
    static float TreCable(Vector3 p){float d=9;for(int k=0;k<3;k++){float a=k*MathF.Tau/3+p.Z*7;d=Join(d,(new Vector2(p.X-.2f*MathF.Cos(a),p.Y-.2f*MathF.Sin(a)).Length()-.2f-.05f*MathF.Sin(p.Z*17+k*2)),.06f);}return MathF.Max(d,MathF.Abs(p.Z-.5f)-.5f)*.5f;}
    static void TreCord(Sculpt f,string name,RotSkin skin,float gauge,float from,float until,Func<float,(Vector3 A,Vector3 B)> ends,float fall=.12f)=>Flesh(f,null,name,()=>Of("oldwood cable",TreCable,new(-.6f,-.6f,-.14f),new(.6f,.6f,1.14f),.042f,p=>{float a=MathF.Atan2(p.Y,p.X)*3-p.Z*21;return new(MathF.Cos(a)<-.8f?.7f:0,MathF.Sin(p.Z*23+a)>.5f?.6f:0,MathF.Cos(a)<-.5f?.7f:0);}),skin,from,until,t=>{var(a,b)=ends(t);var w=b-a;float l=MathF.Max(.01f,w.Length());w/=l;return new(Stand(w,MathF.Abs(w.Z)>.95f?SX:SZ)*new Basis(SY,MathF.PI/2)*Basis.FromScale(new Vector3(gauge,gauge,l)),a);},.04f,fall);
    // An oak leaf lying in X and Y, its stalk at the origin and its tip out along +X.
    static float TreLeaf(Vector3 p){float u=Math.Clamp(p.X,0,1);float w=(.1f+.24f*MathF.Sin(u*MathF.PI*.92f))*(1+.32f*MathF.Cos(u*22));float z=p.Z-.12f*MathF.Sin(u*2.6f)+.35f*MathF.Abs(p.Y)*MathF.Abs(p.Y);float d=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,p.X-1),MathF.Max(-p.X,MathF.Abs(z)-.035f))*.6f;return Join(d,Rod(p,new(-.16f,0,-.02f),new(.7f,0,.12f),.03f,.012f),.02f);}
    static Func<ArrayMesh> TreLeafMesh=>()=>Of("oldwood leaf",TreLeaf,new(-.24f,-.52f,-.2f),new(1.1f,.52f,.26f),.0215f,p=>new(MathF.Abs(p.Y)<.03f?.7f:0,MathF.Abs(p.Y)>.2f?.8f:0,MathF.Abs(MathF.Abs(p.Y)-.35f*Frac(p.X*5))<.02f?.6f:0));

    // ── Sunder · the stone the roots kept ────────────────────────────────────
    static float TreMaulHaft(Vector3 p)
    {
        // A twisted trunk, the hand at the origin, that ends in five open root fingers at the top.
        float d=9;for(int k=0;k<3;k++){float a=k*MathF.Tau/3+p.Z*3.2f;float w=.085f+.02f*p.Z;d=Join(d,new Vector2(p.X-w*MathF.Cos(a),p.Y-w*MathF.Sin(a)).Length()-.085f,.05f);}
        d=MathF.Max(d,MathF.Abs(p.Z-.36f)-.96f)*.75f;d=Join(d,Egg(p,new(0,0,-.6f),new(.2f,.19f,.16f)),.06f);
        for(int j=0;j<5;j++){float a=j*MathF.Tau/5;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);d=Join(d,Chain(p,.03f,(o*.07f+SZ*1.2f,.1f),(o*.36f+SZ*1.46f,.075f),(o*.44f+SZ*(1.78f+.06f*(j%2)),.05f),(o*.3f+SZ*(2.02f+.05f*(j%2)),.018f)),.04f);}
        return d+TreGrain(p)*.5f;
    }
    static float TreKeptStone(Vector3 p)
    {
        // A river boulder with three roots grown round it and a tuft of fern on its crown.
        float d=Egg(p,new(.03f,0,.02f),new(.54f,.42f,.4f))+.045f*MathF.Sin(p.X*6+2)*MathF.Sin(p.Y*7+p.Z*4);d=MathF.Max(d,p.Dot(new Vector3(.6f,.5f,.62f).Normalized())-.35f);d=MathF.Max(d,p.Dot(new Vector3(-.7f,.3f,.5f).Normalized())-.36f);d=MathF.Max(d,p.Dot(new Vector3(.2f,-.8f,.4f).Normalized())-.33f);
        d=Join(d,Hoop(p,default,new Vector3(.25f,.2f,.95f).Normalized(),.44f,.075f),.02f);d=Join(d,Hoop(p,default,new Vector3(.9f,.3f,.2f).Normalized(),.41f,.065f),.02f);d=Join(d,Hoop(p,default,new Vector3(-.3f,.92f,.2f).Normalized(),.44f,.06f),.02f);return d;
    }
    float RootMaul(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.78f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};AfterBodies(f);var s=OldwoodStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var wood=Oaken(TreRoot,TreMoss,TreSap,.35f);var stone=Oaken(TreStone,TreRoot,TreSap,.4f,1.6f,.05f);
        float tall=MathF.Max(HcCrown(c,self).Z,1.8f);const float size=.98f;
        // It goes straight up over the treant's head, and the roots let the stone out on a line as it comes down.
        Vector3 Grip(float t)=>Runner(c)+SZ*(tall*.58f+.55f*Ease(t,.18f,.5f)-.75f*Ease(t,.62f,hit)+.2f*Ease(t,1.0f,1.3f))+fh*.55f+far*(.1f+.35f*Ease(t,.6f,hit)*(1-Ease(t,1.0f,1.3f)));
        float Turn(float t)=>-.12f-.55f*Ease(t,.2f,.54f)+1.95f*MathF.Pow(Math.Clamp((t-.6f)/(hit-.6f),0,1),1.7f)-1.4f*Ease(t,1.0f,1.34f);
        Vector3 Haft(float t)=>(SZ*MathF.Cos(Turn(t))+far*MathF.Sin(Turn(t))).Normalized();Vector3 Fork(float t)=>Grip(t)+Haft(t)*(1.7f*size);
        var goal=chest+SZ*.35f+fh*.3f;Vector3 Stone(float t){if(t<.62f)return Fork(t);if(t<hit){float u=(t-.62f)/(hit-.62f);return Fork(t).Lerp(goal,u*u)+(SZ*.9f-far*.3f)*Crest(u);}if(t<.9f)return goal-SZ*(.16f*Ease(t,hit,.86f));return (goal-SZ*.16f).Lerp(Fork(t),Ease(t,.9f,1.14f))+SZ*(.35f*Crest((t-.9f)/.24f));}
        Flesh(f,null,"Root maul",()=>Of("oldwood haft",TreMaulHaft,new(-.66f,-.66f,-.86f),new(.66f,.66f,2.2f),.0345f,p=>new(p.Z>1.9f?.8f:0,p.Z<1.2f&&MathF.Sin(MathF.Atan2(p.Y,p.X)*3-p.Z*9)>.72f?.8f:0,MathF.Sin(MathF.Atan2(p.Y,p.X)*3-p.Z*9.6f)<-.6f?.8f:0)),wood,.05f,1.6f,t=>{var z=Haft(t);return Put(Grip(t),Stand((face-z*face.Dot(z)).Normalized(),z),size*(.4f+.6f*Ease(t,.05f,.28f)));},.06f,.16f);
        Flesh(f,null,"Kept stone",()=>Of("oldwood stone",TreKeptStone,new(-.62f,-.62f,-.62f),new(.62f,.62f,.62f),.0305f,p=>{float a=MathF.Abs(MathF.Sin(p.X*9+3*MathF.Sin(p.Y*5+p.Z*4)));bool root=new[]{new Vector3(.25f,.2f,.95f),new Vector3(.9f,.3f,.2f),new Vector3(-.3f,.92f,.2f)}.Any(n=>MathF.Abs(p.Dot(n.Normalized()))<.075f);return new(!root&&a<.09f?.9f:0,root?1:0,!root&&a<.16f?.6f:0);}),stone,.05f,1.6f,t=>Put(Stone(t),new Basis(x,(far.Dot(x)>0?1:-1)*(4.5f*Ease(t,.6f,hit)))*Stand(fh,SZ),1.06f*size*(.4f+.6f*Ease(t,.05f,.28f))),.06f,.16f,(q,t)=>q.SetShaderParameter("ember",.2f+1.1f*Ease(t,.5f,hit)*(1-Ease(t,1.0f,1.3f))));
        TreCord(f,"Stone's root",wood,.16f,.6f,1.14f,t=>(Fork(t)-Haft(t)*.3f,Stone(t)));
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Stone falls",t=>Stone(t)+far*(.3f*k),t=>(Math.Clamp(t-.09f,.62f,hit-.004f),Math.Clamp(t-.01f,.624f,hit)),face,x,.1f,.2f,.62f,hit+.18f,TreInk);
        HcBurst(c,HcWorld(m),hit,5f,11);Pop(f.Light("Stone lands",goal+face*.6f,3.7f,TrePale,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,goal,far-SZ*.4f,1.6f,11,TrePith,hit,.13f);Heave(c,m,hit,-.02f,far,.3f,.34f,.55f);TurfKick(f,foot+fh*.3f,hit+.02f,8,.9f);HcLamp(f.Hub("Stone lamp",chest+fh*1.1f),c,TreSap,4,.7f,hit-.02f,1.4f);
        if(s.Improved){
            // Awake, the blow feeds it. Green light runs from the wound into the treant's chest, wherever it has walked to.
            Vector3 Over(float t)=>Runner(c)+SZ*(tall*.58f)+fh*.5f;GreenRise(f,c,self,1.04f);
            for(int j=0;j<3;j++){int jj=j;float go=hit+.04f*j;InkStroke(f,"Life runs back",t=>{float u=Math.Clamp((t-go)/.2f,0,1);return chest.Lerp(Over(t),u)+SZ*(.7f*Crest(u))+x*((jj-1)*.3f*Crest(u));},t=>(Math.Clamp(t-.12f,go,go+.196f),Math.Clamp(t,go+.004f,go+.2f)),face,SZ,.09f,.2f,go,go+.36f,(new("f0ffe0"),new("8ae070"),new("1c4a20")));}
        }
        return 0;
    }

    // ── Root Snare · the stump that bites down ───────────────────────────────
    static float TreStumpHead(Vector3 p)
    {
        // A wide old stump with a face in it towards +X. The mouth is a split it can hold things in.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float wide=.74f+.04f*MathF.Sin(a*3+1)+.42f*MathF.Exp(-p.Z*3.4f)*(1+.5f*MathF.Cos(a*6+.4f));float jag=1.55f+.1f*MathF.Sin(a*4)+.06f*MathF.Sin(a*9);float bark=.05f*MathF.Abs(MathF.Sin(a*8+1.4f*MathF.Sin(p.Z*3)));float d=MathF.Max(r-wide-bark,MathF.Max(p.Z-jag,-p.Z-.12f))*.8f;d=Bite(d,Egg(p,new(0,0,1.72f),new(.55f,.55f,.24f)),.05f);
        d=Join(d,Chain(p,.06f,(new(.72f,-.5f,1.24f),.1f),(new(.88f,-.2f,1.1f),.14f),(new(.92f,0,1.0f),.12f),(new(.88f,.2f,1.1f),.14f),(new(.72f,.5f,1.24f),.1f)),.06f);d=Join(d,Egg(p,new(.95f,0,.84f),new(.16f,.14f,.17f)),.06f);
        foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(.86f,.31f*k,.94f),new(.2f,.2f,.15f)),.03f);d=Join(d,Egg(p,new(.76f,.31f*k,.94f),new(.12f,.13f,.105f)),.01f);d=Join(d,Chain(p,.04f,(new(.1f,.7f*k,.9f),.12f),(new(.05f,1.0f*k,1.25f),.08f),(new(.12f,1.05f*k,1.6f),.02f)),.06f);}
        d=Bite(d,Slab(p,new(.92f,0,.52f),new(.34f,.42f,.1f),.08f),.03f);for(int j=-2;j<3;j++){d=Join(d,Rod(p,new(.86f,.15f*j,.62f),new(.88f,.155f*j,.5f),.05f,.02f),.015f);d=Join(d,Rod(p,new(.88f,.15f*j+.07f,.4f),new(.88f,.15f*j+.07f,.5f),.05f,.02f),.015f);}return d;
    }
    static float TreAnklet(Vector3 p){float a=MathF.Atan2(p.Y,p.X);float d=9;for(int k=0;k<3;k++){float z=-.34f+.34f*k+.1f*MathF.Sin(a+k*2);float o=new Vector2(p.X,p.Y).Length()-.46f-.04f*MathF.Sin(a*3+k);d=Join(d,MathF.Sqrt(o*o+(p.Z-z)*(p.Z-z))-.085f-.02f*MathF.Sin(a*7+k*3),.04f);}for(int j=0;j<7;j++){float b=j*MathF.Tau/7;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);d=Join(d,Rod(p,o*.5f+SZ*(-.34f+.34f*(j%3)),o*.72f+SZ*(-.2f+.34f*(j%3)),.045f,.008f),.03f);}return d*.8f;}
    float StumpReel(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=OldwoodStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Aggregate(Vector3.Zero,(u,m)=>u+(HcFoot(c,m)with{Z=0}))/c.Marks.Length;var home=HcFoot(c,c.Who.Id)with{Z=0};var way=(mid-home).Normalized();var side0=c.Marks.Select(m=>HcFoot(c,m)with{Z=0}).OrderBy(q=>q.Dot(x)).First();var seat=side0-x*2.7f+fh*.9f;var look=(x*.62f+fh*.8f).Normalized();_=way;
        var bark=Oaken(TreBark.Lightened(.06f),new("4a5226"),TreSap,.6f,2.4f);var root=Oaken(TreRoot,TrePith.Darkened(.25f),TreSap,.35f);
        const float size=1.2f;float Up(float t)=>-2.3f*(1-Ease(t,.03f,.26f))-2.4f*Ease(t,1.72f,1.96f);
        // It spits its roots out low, bites down on them and leans back with all its weight.
        float Lean(float t)=>.22f*Crest((t-.3f)/.24f)-.42f*MathF.Pow(Math.Clamp((t-.93f)/(hit-.93f),0,1),1.4f)*(1-Ease(t,1.5f,1.75f))+.05f*MathF.Sin(t*40)*Near(MathF.Abs(t-1.2f),.2f);
        var tip=look.Cross(SZ).Normalized();Transform3D Pose(float t)=>Put(seat+SZ*Up(t),new Basis(tip,-Lean(t))*Stand(look,SZ),size);
        Flesh(f,null,"Old stump",()=>Of("oldwood stump",TreStumpHead,new(-1.44f,-1.44f,-.22f),new(1.44f,1.44f,1.9f),.0455f,p=>{float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();bool eye=p.X>.62f&&MathF.Abs(MathF.Abs(p.Y)-.31f)<.14f&&MathF.Abs(p.Z-.94f)<.115f;bool top=r<.6f&&p.Z>1.3f;bool mouth=p.X>.5f&&MathF.Abs(p.Y)<.42f&&MathF.Abs(p.Z-.5f)<.1f&&r<.84f;return new(eye?1:mouth?.55f:top&&MathF.Sin(r*42)>.7f?.5f:0,!top&&!eye&&p.Z>1.32f&&MathF.Sin(a*5+p.Z*4)>.1f?.8f:0,!top&&MathF.Abs(MathF.Sin(a*8+1.4f*MathF.Sin(p.Z*3)))<.3f?.8f:mouth?.5f:0);}),bark,.03f,1.98f,Pose,.05f,.12f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Ease(t,.86f,hit)*(1-Ease(t,1.45f,1.75f))));TurfKick(f,seat,.09f,10,1.1f);TurfKick(f,seat,hit,8,.9f);
        HcLamp(f.Hub("Stump lamp",seat+look*1.6f+SZ),c,TreSap,5,.6f,.4f,1.6f);Pop(f.Light("Stump bites",seat+look*1.2f+SZ*.7f+face*.5f,3.0f,TrePale,Surface.Starburst,.95f),hit-.02f,.18f);
        Vector3 Mouth(float t)=>Pose(t)*new Vector3(.86f,0,.5f);
        for(int j=0;j<c.Marks.Length;j++){
            int jj=j,m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var pull=(seat-foot).Normalized();float go=.36f+.04f*j,arrive=.8f+.04f*j;float hold=s.Resisted?1.12f:1.72f;var knot=foot+SZ*.55f;var on=OnBody(c,m,knot);
            Vector3 Tip(float t){float u=Ease(t,go,arrive);var a=Mouth(t);var b=t<hit?knot:on();return a.Lerp(b+pull*.4f,u)-SZ*(.35f*Crest(u))+pull.Cross(SZ)*(.5f*MathF.Sin(u*9)*(1-u));}
            TreCord(f,"Stump's root",root,.17f,go,hold,t=>(Mouth(t),Tip(t)));TurfKick(f,foot+pull*1.4f,go+.2f,4,.5f);
            Flesh(f,null,"Root round his legs",()=>Of("oldwood anklet",TreAnklet,new(-.84f,-.84f,-.6f),new(.84f,.84f,.6f),.0355f,p=>new(new Vector2(p.X,p.Y).Length()>.62f?.6f:0,MathF.Sin(p.Z*19+MathF.Atan2(p.Y,p.X)*5)>.45f?.7f:0,MathF.Sin(p.Z*18.5f)<-.7f?.6f:0)),root,arrive-.04f,s.Resisted?1.2f:1.98f,t=>{float g=Ease(t,arrive-.04f,arrive+.12f),tight=Ease(t,hit-.06f,hit);var at=t<hit?knot:on();return new(new Basis(SZ,3.5f*(1-g))*Basis.FromScale(new Vector3(1.5f-.55f*g-.12f*tight,1.5f-.55f*g-.12f*tight,.3f+.65f*g)*(s.Resisted?1+.9f*Ease(t,hit+.04f,1.2f):1)),at);},.03f,.12f,(q,t)=>q.SetShaderParameter("ember",.25f+.9f*Near(MathF.Abs(t-hit),.2f)));
            HcBurst(c,HcWorld(m),hit,4.4f,8);Pop(f.Light("Root bites",chest-SZ*.2f+face*.6f,2.9f,TrePale,Surface.Starburst,.95f),hit-.01f,.18f);Slivers(f,knot,pull,1.3f,8,TrePith,hit,.12f);Stagger(c,m,hit,pull,s.Resisted?.25f:.75f,s.Resisted?.2f:.5f,s.Resisted?.45f:.8f);TurfKick(f,foot,hit,6,.8f);
        }
        return 0;
    }

    // ── Guard · the cone that opens ──────────────────────────────────────────
    static float TreScale(Vector3 p)
    {
        // One scale of a pine cone: the stalk at the origin, out along +X, its lip thick with a hooked point.
        float u=Math.Clamp(p.X,0,1);float w=.1f+.36f*MathF.Pow(u,.8f)*(1-.55f*MathF.Pow(u,7));float z=p.Z-.16f*u*u+.45f*p.Y*p.Y;float d=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,MathF.Abs(z)-.055f-.05f*MathF.Pow(u,4)),MathF.Max(-p.X,p.X-1f))*.65f;d=Join(d,Egg(p,new(.9f,0,.16f),new(.14f,.3f,.1f)),.05f);d=Join(d,Rod(p,new(.94f,0,.2f),new(1.02f,0,.4f),.06f,.008f),.04f);foreach(int k in new[]{-1,0,1})d=Join(d,Rod(p,new(.1f,.04f*k,-.03f),new(.86f,.22f*k,.12f),.022f,.022f),.02f);return d;
    }
    static Func<ArrayMesh> TreScaleMesh=>()=>Of("oldwood scale",TreScale,new(-.12f,-.58f,-.3f),new(1.16f,.58f,.5f),.0275f,p=>new(p.Z<-.02f+.1f*p.X&&p.X<.8f?.35f:p.X>.96f?.7f:0,p.X>.74f?.9f:0,p.X<.7f&&MathF.Abs(MathF.Sin(MathF.Atan2(p.Y,p.X+.1f)*16))<.25f?.6f:0));
    float ConeGuard(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,open=.5f;
        var f=WakeRoom(c,2.04f);var s=OldwoodStudy!;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*2.8f;
        var scale=Oaken(new("4e3220"),new("8a5a32"),TreSap,.3f,2.4f);var core=Oaken(TreHeart,TreBark,TreSap,.9f,1.6f);
        float Up(float t)=>-2.9f*(1-Ease(t,.03f,.24f))-2.9f*Ease(t,1.72f,1.95f);float Open(float t)=>Ease(t,open,open+.2f)-.45f*Ease(t,1.15f,1.5f)+.1f*MathF.Sin((t-open)*26)*MathF.Exp(-6*MathF.Max(0,t-open))*(t>open?1:0);float Spin(float t)=>.7f*Ease(t,.03f,open)+.5f*Ease(t,open,1.2f);
        Flesh(f,null,"Cone's heart",()=>Of("oldwood cone core",p=>Egg(p,new(0,0,1.25f),new(.36f,.36f,1.35f))+.05f*MathF.Sin(p.Z*13+MathF.Atan2(p.Y,p.X)*3),new(-.5f,-.5f,-.24f),new(.5f,.5f,2.74f),.0385f,p=>new(MathF.Sin(p.Z*13+MathF.Atan2(p.Y,p.X)*3)<0?.9f:.2f,0,0)),core,.03f,1.97f,t=>Put(seat+SZ*Up(t),new Basis(SZ,Spin(t)),1.05f),.04f,.12f,(q,t)=>q.SetShaderParameter("ember",.2f+1.2f*Ease(t,open-.04f,open+.12f)*(1-Ease(t,1.3f,1.7f))));
        // Six rings of scales, laid shut like tiles. They lift from the bottom ring to the top.
        for(int ring=0;ring<6;ring++){int n=ring==5?4:7;for(int k=0;k<n;k++){int rr=ring;float a=k*MathF.Tau/n+ring*.45f;float z=.18f+.4f*ring;float r=ring switch{0=>.3f,1=>.38f,2=>.38f,3=>.32f,4=>.22f,_=>.1f};float len=ring switch{0=>.62f,1=>.78f,2=>.8f,3=>.72f,4=>.58f,_=>.42f};
            Flesh(f,null,"Cone scale",TreScaleMesh,scale,.03f,1.97f,t=>{var o=new Vector3(MathF.Cos(a+Spin(t)),MathF.Sin(a+Spin(t)),0);float g=Open(t-.018f*rr);float lift=.32f+1.0f*g;var dir=(o*MathF.Sin(lift)+SZ*MathF.Cos(lift)).Normalized();var y=SZ.Cross(o).Normalized();return Put(seat+SZ*(Up(t)+z*1.05f)+o*r,new Basis(dir,y,dir.Cross(y)),len*1.12f);},.04f,.12f);}}
        TurfKick(f,seat,.1f,10,1.2f);Pop(f.Light("Cone opens",seat+SZ*1.5f+face*1.0f,4.2f,TrePale,Surface.Starburst,.95f),open+.02f,.2f);HcLamp(f.Hub("Cone lamp",seat+fh*1.4f+SZ*1.4f),c,TreSap,5,.7f,open-.05f,1.5f);
        for(int j=0;j<14;j++){float a=j*2.4f;Spatter(f,seat+SZ*(1.0f+.1f*j),new Vector3(MathF.Cos(a),MathF.Sin(a),.4f),1,open+.02f,1.3f,TreSap,new("7a4a10"));}
        for(int j=0;j<c.Marks.Length;j++){
            int jj=j,m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};float go=open+.12f+.07f*j,land=hit-.015f*(c.Marks.Length-1-j);var spot=foot+foes*1.15f+fh*.4f;var from=seat+SZ*1.9f;var guard=(fh*.95f+foes*.3f).Normalized();
            // A great scale flies to each friend, turning like a maple key, and stands point up in the turf before it.
            Vector3 At(float t){float u=Math.Clamp((t-go)/(land-go),0,1);return from.Lerp(spot-SZ*.12f,u*u*(3-2*u))+SZ*(1.7f*Crest(u))-SZ*(1.9f*Ease(t,1.74f-.02f*jj,1.94f));}
            Flesh(f,null,"Shield scale",TreScaleMesh,Oaken(new("56371f"),new("96643a"),TreSap,.4f,2.4f),go,1.97f,t=>{float u=Math.Clamp((t-go)/(land-go),0,1);var stand=new Basis(SZ,SZ.Cross(-guard).Normalized(),SZ.Cross(SZ.Cross(-guard).Normalized()));var b=new Basis(guard,(1-u)*(1-u)*11)*stand;float rock=.14f*MathF.Sin((t-land)*30)*MathF.Exp(-8*MathF.Max(0,t-land))*(t>land?1:0);return Put(At(t),new Basis(guard.Cross(SZ).Normalized(),rock-.1f)*b,.6f+1.02f*Ease(t,go,land));},.02f,.12f,(q,t)=>q.SetShaderParameter("ember",.25f+1.0f*Near(MathF.Abs(t-hit),.25f)));
            InkStroke(f,"Scale flies",At,t=>(Math.Clamp(t-.12f,go,land-.004f),Math.Clamp(t-.02f,go+.004f,land)),face,SZ,.1f,.2f,go,land+.18f,TreInk);
            TurfKick(f,spot,land,6,.5f);Pop(f.Light("Scale stands",spot+SZ*.8f+face*.6f,2.7f,TrePale,Surface.Starburst,.95f),land-.01f,.18f);Brief(f.Floor("Guarded ground",foot+SZ*.06f,3.2f,TreSap,Surface.Wave,.9f),hit,.42f,.12f);
        }
        return 0;
    }

    // ── Root Bond · the living bridge ────────────────────────────────────────
    static float TreBraid(Vector3 p)
    {
        // One length of plaited roots, along X from 0 to 1, with a few rootlets hanging under it.
        float d=9;for(int k=0;k<3;k++){float a=k*MathF.Tau/3+p.X*MathF.Tau;d=Join(d,new Vector2(p.Y-.17f*MathF.Cos(a),p.Z-.1f*MathF.Sin(a*1f)).Length()-.13f-.015f*MathF.Sin(p.X*19+k),.04f);}d=MathF.Max(d,MathF.Abs(p.X-.5f)-.56f)*.8f;d=Join(d,Chain(p,.02f,(new(.3f,.05f,-.1f),.05f),(new(.34f,.09f,-.36f),.03f),(new(.28f,.06f,-.56f),.008f)),.04f);return Join(d,Chain(p,.02f,(new(.74f,-.08f,-.1f),.045f),(new(.7f,-.12f,-.28f),.025f),(new(.76f,-.1f,-.42f),.008f)),.04f);
    }
    static float TreBead(Vector3 p)=>Egg(p,default,new(.3f,.24f,.24f))+.02f*MathF.Sin(p.X*14)*MathF.Sin(p.Y*13);
    float RootBridge(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,meet=.98f;
        var f=WakeRoom(c,2.8f);int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var home=HcFoot(c,self)with{Z=0};var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);var way=(foot-home).Normalized();
        var root=Oaken(TreRoot,new("64582e"),TreSap,.45f);var leaf=Oaken(new("7a4a1e"),new("b0822e"),TreSap,.3f,1.4f,.05f);var sap=Oaken(new("c06a10"),new("ffc860"),new("ffe6a0"),.8f,1.0f,.25f);
        // It springs out of the ground on the far side of each, and arches over behind their heads.
        var back=-fh*.75f;var a0=home-way*1.0f+back;var a1=foot+way*1.0f+back;float high=MathF.Max(HcCrown(c,self).Z,crown.Z)+.75f;Vector3 Road(float u)=>a0.Lerp(a1,.5f-.5f*MathF.Cos(u*MathF.PI)*(1-.12f*Crest(u)))+SZ*(high*MathF.Pow(MathF.Max(0,MathF.Sin(Math.Clamp(u,0,1)*MathF.PI)),.72f)-.12f);
        const int n=12;float Sink(float t)=>-3.6f*Ease(t,2.34f,2.6f);
        for(int j=0;j<n;j++){int jj=j;float u0=(float)j/n,u1=(j+1f)/n;float order=MathF.Min(j,n-1-j)/(n/2f-.5f);float born=.1f+(meet-.2f)*order;var A=Road(u0);var B=Road(u1);var dir=(B-A).Normalized();float len=(B-A).Length();var side=MathF.Abs(dir.Z)>.97f?fh:SZ;bool left=j<n/2;
            Flesh(f,null,"Living bridge",()=>Of("oldwood braid",TreBraid,new(-.18f,-.44f,-.66f),new(1.18f,.44f,.36f),.0315f,p=>new(MathF.Sin(MathF.Atan2(p.Z,p.Y)*3-p.X*MathF.Tau*3)<-.86f?.8f:0,p.Z>.1f?.85f:0,MathF.Sin(MathF.Atan2(p.Z,p.Y)*3-p.X*MathF.Tau*3)<-.6f?.7f:0)),root,born,2.62f,t=>{float g=Ease(t,born,born+.14f);var start=left?A:B-dir*(len*g);float wave=.05f*MathF.Sin(t*6+jj);float swell=1+.16f*Near(MathF.Abs(t-(1.18f+.42f*((jj+.5f)/n))),.09f);return new(Stand(dir,side)*Basis.FromScale(new Vector3(len*MathF.Max(.05f,g),1.0f*swell*(.4f+.6f*g),1.0f*swell*(.4f+.6f*g))),start+SZ*(Sink(t)+wave*.4f));},.03f,.14f,(q,t)=>q.SetShaderParameter("ember",.15f+1.3f*Near(MathF.Abs(t-(1.18f+.42f*((jj+.5f)/n))),.12f)+.3f*Ease(t,hit,hit+.1f)));
            if(j is >1 and <10){foreach(int k in new[]{-1,1}){int kk=k;float at=meet+.03f+.035f*MathF.Abs(j-5.5f);Flesh(f,null,"Bridge leaf",TreLeafMesh,leaf,at,2.62f,t=>{float g=Ease(t,at,at+.16f);var o=(face*.5f+SZ*(.55f+.2f*kk)+way*(.5f*kk)).Normalized();return Put(Road((u0+u1)*.5f)+SZ*(.12f+Sink(t))+face*.12f,new Basis(way,.18f*MathF.Sin(t*7+jj+kk))*Stand(o,face),.52f*g+.02f);},.02f,.14f);}}
        }
        foreach(var q in new[]{a0,a1}){TurfKick(f,q with{Z=0},.12f,8,.8f);TurfKick(f,q with{Z=0},.4f,4,.5f);}Pop(f.Light("Bridge meets",Road(.5f)+face*.6f,3.2f,TrePale,Surface.Starburst,.95f),meet-.01f,.2f);Slivers(f,Road(.5f),SZ,.9f,7,TrePith,meet,.1f);
        // Three beads of sap are carried over it from the treant to the friend.
        for(int j=0;j<3;j++){int jj=j;float go=1.12f+.05f*j,end=hit-.1f+.05f*j;Vector3 At(float t){float u=Ease(t,go,end);return Road(.1f+.62f*u).Lerp(chest+face*.3f,Ease(t,end-.12f,end))+SZ*.3f+face*.25f;}
            Flesh(f,null,"Sap bead",()=>Of("oldwood bead",TreBead,new(-.4f,-.34f,-.34f),new(.4f,.34f,.34f),.0215f,p=>new(p.Z<.05f?.85f:.3f,p.Z>.1f?.9f:0,0)),sap,go,end,t=>Put(At(t),Stand((At(t+.01f)-At(t-.01f)+way*.001f).Normalized(),face),.85f+.1f*jj),.04f,.03f);InkStroke(f,"Sap runs",At,t=>(Math.Clamp(t-.14f,go,end-.004f),Math.Clamp(t-.03f,go+.004f,end)),face,SZ,.1f,.22f,go,end+.2f,(TrePale,TreSap,new("6a3208")));}
        Pop(f.Light("Sap lands",chest+face*.6f,3.6f,TrePale,Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Bond ring",foot+SZ*.06f,3.6f,TreSap,Surface.Wave,1),hit,.5f,.16f);HcLamp(f.Hub("Bond lamp",chest+fh*1.1f),c,TreSap,4,.8f,hit-.05f,2.2f);Heave(c,m,hit,.1f,way,.02f,.08f,.4f);
        GreenRise(f,c,m,hit+.14f);
        return 0;
    }

    // ── Green Heart · what beats under the bark ──────────────────────────────
    static float TreRibTrunk(Vector3 p)
    {
        // A trunk with a hollow in front, towards +X, a heavy brow of bark above it and roots spread below.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float wide=.72f-.06f*p.Z+.5f*MathF.Exp(-p.Z*3)*(1+.5f*MathF.Cos(a*5+2.6f));float bark=.05f*MathF.Abs(MathF.Sin(a*8+1.5f*MathF.Sin(p.Z*2.4f)));float d=MathF.Max(r-wide-bark,MathF.Max(p.Z-2.6f-.25f*MathF.Sin(a*3+1)-.1f*MathF.Sin(a*8),-p.Z-.12f))*.8f;d=Bite(d,Egg(p,new(.62f,0,1.4f),new(.66f,.52f,.82f)),.06f);
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.05f,(new(0,.5f*k,2.1f),.16f),(new(-.05f,1.0f*k,2.55f),.11f),(new(.05f,1.25f*k,3.05f),.03f)),.08f);d=Join(d,Chain(p,.03f,(new(-.03f,.95f*k,2.5f),.07f),(new(.05f,1.4f*k,2.5f),.02f)),.04f);}return d;
    }
    static float TreRib(Vector3 p,int side){float d=9;for(int j=0;j<4;j++){float z=-.54f+.36f*j;d=MathF.Min(d,Chain(p,.03f,(new(.02f,0,z+.1f),.085f),(new(.3f,.22f*side,z+.04f),.075f),(new(.36f,.42f*side,z-.03f),.06f),(new(.28f,.56f*side,z-.1f),.02f)));}return Join(d,Rod(p,new(0,0,-.62f),new(0,0,.68f),.09f,.09f),.04f)+TreGrain(p)*.4f;}
    static (float Lift,float Rib) TreLay(Vector3 p)
    {
        // Leaves laid like roof tiles, tips down, every second row shifted by half a leaf. Lift is highest at a tip, Rib is 1 on the middle vein.
        float row=(p.Z+.7f)/.2f;float n=MathF.Floor(row),v=row-n;float along=(MathF.Atan2(p.Y,MathF.Abs(p.X)+.22f))/.42f+(((int)n&1)==0?0:.5f);float w=along-MathF.Round(along);float tip=MathF.Abs(w)*1.5f;bool on=v>tip*.9f;return(on?1-v*.8f:.05f,on&&MathF.Abs(w)<.07f?1:0);
    }
    static float TreHeartForm(Vector3 p)
    {
        // A heart folded out of young leaves, two lobes and a point, with cut stems for its vessels.
        float d=Join(Rod(p,new(0,-.21f,.2f),new(0,.02f,-.42f),.25f,.06f),Rod(p,new(0,.21f,.2f),new(0,.0f,-.42f),.24f,.06f),.05f);d-=.075f*TreLay(p).Lift;d=Join(d,Chain(p,.03f,(new(0,.03f,.24f),.09f),(new(-.02f,-.04f,.54f),.075f),(new(0,-.22f,.62f),.065f)),.04f);return Join(d,Rod(p,new(0,.18f,.34f),new(0,.27f,.6f),.065f,.055f),.03f);
    }
    static float TreSprout(Vector3 p){float d=Chain(p,.02f,(new(0,0,-.1f),.05f),(new(.02f,0,.3f),.04f),(new(0,0,.5f),.03f));foreach(int k in new[]{-1,1}){var q=(p-new Vector3(0,.02f*k,.46f)).Rotated(SX,-.55f*k);float u=Math.Clamp(q.Y*k/.6f,0,1);float w=.19f*MathF.Sin(MathF.Pow(u,.8f)*MathF.PI*.97f)+.01f;d=Join(d,MathF.Max(MathF.Max(MathF.Abs(q.X)-w,MathF.Abs(q.Z-.12f*MathF.Sin(u*3)-.5f*q.X*q.X)-.035f),MathF.Max(-q.Y*k,q.Y*k-.6f))*.7f,.02f);}return d;}
    float GreenHeart(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;float[] beat=[.92f,1.26f,hit];
        var f=WakeRoom(c,2.8f);var s=OldwoodStudy!;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var mid=(c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length)with{Z=0};var foes=(WatchWay(c,s.Foe)with{Z=0}).Normalized();var seat=mid+foes*3.8f;var look=(fh*.95f-foes*.2f).Normalized();
        var bark=Oaken(TreBark,TreRoot,new("c8ff70"),.3f,2.4f);var rib=Oaken(TreHeart,TrePith,new("c8ff70"),.3f,2.0f);var heart=Oaken(new("33501a"),new("7f9a3c"),new("d8ff80"),.3f,2.6f,.02f);var young=Oaken(new("5a8a24"),new("c0dc5a"),new("eaffb0"),.5f,1.1f,.1f);
        const float size=1.08f;float Up(float t)=>-3.5f*(1-Ease(t,.03f,.3f))-3.6f*Ease(t,2.3f,2.6f);float Open(float t)=>Ease(t,.46f,.78f)*(1-Ease(t,2.02f,2.26f));float Beat(float t)=>beat.Sum(b=>t<b?0:MathF.Exp(-9*(t-b))*(b==hit?1.5f:1))+beat.Sum(b=>.5f*Near(MathF.Abs(t-b+.09f),.07f));
        var set=Stand(look,SZ);Vector3 In(Vector3 q,float t)=>seat+SZ*Up(t)+set*q*size;
        Flesh(f,null,"Heartwood trunk",()=>Of("oldwood rib trunk",TreRibTrunk,new(-1.36f,-1.5f,-.22f),new(1.36f,1.5f,3.16f),.0485f,p=>{float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();bool hollow=Egg(p,new(.62f,0,1.4f),new(.68f,.54f,.84f))<.04f;return new(hollow?.12f+.12f*MathF.Sin(p.Z*13):0,!hollow&&MathF.Sin(a*4+p.Z*3)>.5f?.6f:0,!hollow&&MathF.Abs(MathF.Sin(a*8+1.5f*MathF.Sin(p.Z*2.4f)))<.32f?.85f:0);}),bark,.03f,2.62f,t=>Put(seat+SZ*Up(t),set,size*(1+.015f*Beat(t))),.05f,.14f,(q,t)=>q.SetShaderParameter("ember",.1f+.7f*Open(t)*(.35f+.65f*Beat(t))));TurfKick(f,seat,.12f,11,1.3f);
        foreach(int k in new[]{-1,1}){int kk=k;Flesh(f,null,"Bark ribs",()=>Of(kk>0?"oldwood ribs r":"oldwood ribs l",p=>TreRib(p,-kk),new(-.2f,-.72f,-.86f),new(.52f,.72f,.86f),.0305f,p=>new(0,MathF.Sin(p.Z*31+p.Y*9)>.5f?.6f:0,p.X<.1f?.5f:0)),rib,.03f,2.62f,t=>Put(In(new(.44f,.5f*kk,1.4f),t),set*new Basis(SZ,kk*1.75f*Open(t)),size*1.05f),.05f,.14f);}
        Flesh(f,null,"Green heart",()=>Of("oldwood heart",TreHeartForm,new(-.42f,-.62f,-.66f),new(.42f,.62f,.8f),.0265f,p=>{var l=TreLay(p);bool stem=p.Z>.42f;return new(!stem&&l.Rib>0?.75f:0,!stem&&l.Lift>.62f?.75f:0,stem?.8f:l.Lift<.1f?.85f:l.Lift<.4f?.35f:0);}),heart,.3f,2.6f,t=>{float b=Beat(t);return new(set*new Basis(SX,.12f*MathF.Sin(t*3))*Basis.FromScale(new Vector3(1+.2f*b,1+.24f*b,1-.05f*b)*size*1.22f),In(new(.52f,0,1.44f),t));},.06f,.14f,(q,t)=>q.SetShaderParameter("ember",.12f+.5f*Beat(t)));
        HcLamp(f.Hub("Heart lamp",seat+look*1.7f+SZ*1.6f),c,new("c8ff70"),5,.8f,.6f,2.2f);
        for(int b=0;b<3;b++){bool last=b==2;var p=In(new(.9f,0,1.42f),beat[b]);Pop(f.Light("Heart beats",p+face*.4f,last?4.4f:2.6f,new("f4ffd8"),Surface.Starburst,.95f),beat[b]-.01f,.18f);Brief(f.Floor("Beat ring",seat+SZ*.06f,last?8f:4.6f,new("c8ff70"),Surface.Wave,.9f),beat[b],.5f,.12f);}
        for(int j=0;j<c.Marks.Length;j++){
            int jj=j,m=c.Marks[j];var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var from=seat+look*1.0f+SZ*.12f;var spot=foot+foes*.95f+fh*.55f;var bow=(spot-from).Normalized().Cross(SZ)*(.5f*(j-1));Vector3 Road(float u)=>from.Lerp(spot,u)+bow*Crest(u)+SZ*(.07f+.1f*MathF.Abs(MathF.Sin(u*11)));
            // A root lies along the ground to each friend, and every beat sends the light farther down it.
            for(int k=0;k<5;k++){float u0=k/5f,u1=(k+1)/5f;float born=.5f+.07f*k;var A=Road(u0);var B=Road(u1);TreCord(f,"Heart's root",bark,.13f,born,2.5f,t=>(A+SZ*(-.5f*Ease(t,2.26f,2.5f)),A.Lerp(B,Ease(t,born,born+.09f)+.03f)+SZ*(-.5f*Ease(t,2.26f,2.5f))));}
            for(int b=0;b<3;b++){float go=beat[b],reach=b==0?.38f:b==1?.7f:1,span=b==2?.14f:.2f;InkStroke(f,"Sap runs down",t=>Road(reach*Math.Clamp((t-go)/span,0,1))+SZ*.14f,t=>(Math.Clamp(t-.12f,go,go+span-.004f),Math.Clamp(t,go+.004f,go+span)),face,SZ,.13f,.22f,go,go+span+.2f,(new("f8ffe0"),new("c8f060"),new("2c4a10")));}
            float land=hit+.14f+.02f*j;Flesh(f,null,"New shoot",()=>Of("oldwood sprout",TreSprout,new(-.3f,-.74f,-.2f),new(.3f,.74f,1.14f),.0235f,p=>new(MathF.Abs(p.X)<.025f&&p.Z>.45f?.8f:0,MathF.Abs(p.Y)>.3f?.8f:0,p.Z<.3f?.4f:0)),young,land-.02f,2.62f,t=>{float g=Ease(t,land-.02f,land+.2f);return new(set*new Basis(SX,.12f*MathF.Sin(t*8+jj))*Basis.FromScale(new Vector3(g,.25f+.75f*g,.2f+.8f*g)*1.15f+Vector3.One*.01f),spot-SZ*(.02f+.9f*Ease(t,2.34f,2.58f)));},.02f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.6f*Near(MathF.Abs(t-land),.25f)));
            TurfKick(f,spot,land,4,.35f);Pop(f.Light("Life lands",chest+face*.6f,2.8f,new("f4ffd8"),Surface.Starburst,.95f),land,.18f);Brief(f.Floor("Life ring",foot+SZ*.06f,3.2f,new("c8ff70"),Surface.Wave,.9f),land,.45f,.12f);
        }
        return 0;
    }

    // ── Tangled Feet · the root mat ──────────────────────────────────────────
    static float TreWeave(Vector3 p)
    {
        // One slat of a mat woven from roots: 1 long in X, 3.4 across in Y. Strands go over and under.
        float d=9;for(int k=0;k<4;k++){float x0=-.375f+.25f*k;float z=.05f*MathF.Sin(p.Y*12.566f*.5f+k*MathF.PI);d=MathF.Min(d,new Vector2(p.X-x0-.02f*MathF.Sin(p.Y*5+k),p.Z-z).Length()-.085f-.015f*MathF.Sin(p.Y*9+k));}
        float n=MathF.Round(p.Y/.25f);float yy=n*.25f;if(MathF.Abs(yy)<1.66f){float z=-.05f*MathF.Cos((p.X+.375f)/.25f*MathF.PI)*(((int)MathF.Abs(n)&1)==0?1:-1);d=Join(d,new Vector2(p.Y-yy-.02f*MathF.Sin(p.X*6+n),p.Z-z).Length()-.075f,.02f);}
        d=MathF.Max(d,MathF.Max(MathF.Abs(p.X)-.54f,MathF.Abs(p.Y)-1.68f))*.8f;foreach(int k in new[]{-1,1})for(int j=-1;j<2;j++)d=Join(d,Chain(p,.02f,(new(.32f*j,1.62f*k,0),.06f),(new(.36f*j+.05f,1.86f*k,.05f),.035f),(new(.3f*j,2.02f*k,-.02f),.008f)),.03f);return d;
    }
    static float TreTaproot(Vector3 p)
    {
        // A fat old taproot standing on its point, Z = 0 at the shoulder, ringed like a turnip, with a cut crown of stalks and two bent arms.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X+.08f*MathF.Sin(p.Z*2.2f),p.Y).Length();float u=Math.Clamp((-p.Z+.35f)/2.5f,0,1);float wide=.62f*MathF.Pow(1-u,.8f)*(1-MathF.Pow(1-Math.Clamp(u*7,0,1),3))+.02f;float ring=.03f*MathF.Pow(MathF.Abs(MathF.Sin(p.Z*9+.6f*MathF.Sin(a*2))),6);float d=MathF.Max(r-wide+ring,p.Z-.36f)*.7f;
        for(int j=0;j<6;j++){float b=j*MathF.Tau/6;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);d=Join(d,Chain(p,.02f,(o*.13f+SZ*.28f,.09f),(o*.24f+SZ*.6f,.07f),(o*.42f+SZ*(.86f+.1f*(j%2)),.045f)),.05f);}
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.04f,(new(.1f,.4f*k,-.15f),.14f),(new(.45f,.74f*k,-.3f),.1f),(new(.86f,.62f*k,-.16f),.075f),(new(1.05f,.4f*k,-.2f),.05f),(new(.98f,.24f*k,-.34f),.012f)),.07f);d=Bite(d,Chain(p,.01f,(new(.5f,.34f*k,.06f),.012f),(new(.58f,.2f*k,-.02f),.035f),(new(.62f,.08f*k,-.05f),.012f)),.01f);}
        return Bite(d,Chain(p,.01f,(new(.55f,-.2f,-.36f),.014f),(new(.58f,0,-.3f),.03f),(new(.55f,.2f,-.36f),.014f)),.01f);
    }
    float MatPull(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=OldwoodStudy!;var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Aggregate(Vector3.Zero,(u,m)=>u+(HcFoot(c,m)with{Z=0}))/c.Marks.Length;var home=HcFoot(c,c.Who.Id)with{Z=0};
        // The mat runs along the way from the treant to the foes, so that it can be drawn out from under them.
        var way=(mid-home).Normalized();var across=SZ.Cross(way).Normalized();var weave=Oaken(TreRoot,TrePith.Darkened(.2f),TreSap,.35f);var tap=Oaken(new("b07a48"),TreMoss,TreSap,.35f,1.6f,.08f);
        const int n=6;const float slat=.92f;float Yank(float t)=>1.9f*MathF.Pow(Math.Clamp((t-1.5f)/(hit+.06f-1.5f),0,1),1.5f);
        var near=mid-way*2.6f;
        for(int j=0;j<n;j++){int jj=j;float far0=.4f+slat*j;float born=.34f+.11f*j;
            Flesh(f,null,"Root mat",()=>Of("oldwood weave",TreWeave,new(-.62f,-2.12f,-.24f),new(.62f,2.12f,.24f),.0375f,p=>new(MathF.Abs(p.Z)<.02f?.5f:0,p.Z>.075f&&MathF.Sin(p.Y*23+p.X*9)>-.1f?.7f:0,p.Z<.02f?.75f:0)),weave,born,2.3f,t=>{float wave=Crest((t-born)/.34f)*.42f+.8f*Crest((t-1.52f-.028f*jj)/.24f);float tilt=.6f*Crest((t-born)/.34f)*MathF.Cos((t-born)*12)+.9f*MathF.Sin(Math.Clamp((t-1.52f-.028f*jj)/.24f,0,1)*MathF.Tau);var at=near+way*(far0*Ease(t,born-.1f,born+.14f)-Yank(t))+SZ*(.09f+wave-.5f*Ease(t,2.06f,2.28f));return Put(at,new Basis(across,-tilt)*Stand(way,SZ),1);},.03f,.14f,(q,t)=>q.SetShaderParameter("ember",.15f+.8f*Near(MathF.Abs(t-hit),.2f)));}
        TurfKick(f,near,.36f,8,1f);TurfKick(f,mid,.8f,8,1.2f);
        // A taproot with a face puts its shoulders up, takes the mat's edge and dives.
        var seat=near-way*.55f+fh*.1f;float Tz(float t)=>-2.9f+3.5f*Ease(t,.12f,.46f)+.3f*Ease(t,1.2f,1.44f)-4.2f*MathF.Pow(Math.Clamp((t-1.5f)/.16f,0,1),1.7f);const float size=1.18f;
        Flesh(f,null,"Old taproot",()=>Of("oldwood taproot",TreTaproot,new(-.8f,-1.0f,-2.3f),new(1.22f,1.0f,1.1f),.0445f,p=>{bool eye=p.X>.3f&&new Vector3(p.X-.57f,MathF.Abs(p.Y)-.2f,p.Z+.0f).Length()<.15f&&p.Z<.08f;float ring=MathF.Abs(MathF.Sin(p.Z*9+.6f*MathF.Sin(MathF.Atan2(p.Y,p.X)*2)));return new(eye&&false?1:0,p.Z>.3f?.9f:0,eye||p.X>.42f&&MathF.Abs(p.Y)<.24f&&MathF.Abs(p.Z+.34f+.5f*p.Y*p.Y)<.05f?1:ring>.95f?.7f:0);}),tap,.12f,1.74f,t=>Put(seat+SZ*Tz(t)*size-way*(.4f*Ease(t,1.2f,1.46f)),new Basis(across,-.3f*Ease(t,1.2f,1.46f)+.12f*MathF.Sin(t*13)*Near(MathF.Abs(t-.8f),.35f))*Stand((way*.45f+fh*.9f).Normalized(),SZ),size),.05f,.06f,(q,t)=>q.SetShaderParameter("ember",.2f+.7f*Ease(t,1.3f,1.5f)));
        TurfKick(f,seat,.16f,9,.9f);TurfKick(f,seat,hit-.02f,14,1.6f);GraveDust(f,seat,hit,1.0f,TreSap);HcLamp(f.Hub("Mat lamp",mid+SZ*1.4f+fh*.6f),c,TreSap,5,.7f,hit-.05f,2.1f);
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Mat is pulled",t=>mid+way*(1.7f-3.4f*Math.Clamp((t-1.5f)/.12f,0,1))+across*(1.1f*k)+SZ*.3f,t=>(Math.Clamp(t-.07f,1.5f,1.616f),Math.Clamp(t,1.504f,1.62f)),face,SZ,.12f,.2f,1.5f,1.82f,TreInk);
        foreach(int m in c.Marks){var foot=HcFoot(c,m)with{Z=0};HcBurst(c,HcWorld(m,.2f),hit,5f,11);Pop(f.Light("Feet go",foot+SZ*.5f+face*.7f,3.6f,TrePale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,foot+SZ*.3f,-way+SZ*.4f,1.5f,10,TrePith,hit,.13f);Heave(c,m,hit,.62f,way,1.15f,.2f,.95f);TurfKick(f,foot,hit+.02f,8,1f);
            if(!s.Resisted){var on=OnBody(c,m,foot+SZ*.3f);Flesh(f,null,"Knot at his feet",()=>Of("oldwood anklet",TreAnklet,new(-.84f,-.84f,-.6f),new(.84f,.84f,.6f),.0355f,p=>new(new Vector2(p.X,p.Y).Length()>.62f?.6f:0,MathF.Sin(p.Z*19+MathF.Atan2(p.Y,p.X)*5)>.45f?.7f:0,MathF.Sin(p.Z*18.5f)<-.7f?.6f:0)),weave,hit+.04f,2.74f,t=>{float g=Ease(t,hit+.04f,hit+.24f);return new(new Basis(SZ,4*(1-g))*Basis.FromScale(new Vector3(1.6f-.72f*g,1.6f-.72f*g,.4f+.12f*g)),on());},.04f,.14f);}}
        return 0;
    }

    // ── Living Fence · the hedge knight ──────────────────────────────────────
    static float TreClip(Vector3 p)=>.034f*MathF.Sin(p.X*19+2*MathF.Sin(p.Z*7))*MathF.Sin(p.Y*18+p.Z*5)+.02f*MathF.Sin(p.Z*27+p.Y*9);
    static float TreKnight(Vector3 p)
    {
        // A hawthorn bush clipped as a knight from the waist up: helm with a slit, plume, pauldrons, on a knotted stem. It faces +X.
        float leaf=TreClip(p);float d=Chain(p,.14f,(new(0,0,.72f),.42f),(new(0,0,1.12f),.5f),(new(0,0,1.4f),.4f))+leaf;d=Join(d,Egg(p,new(0,0,.52f),new(.62f,.62f,.17f))+leaf,.05f);foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(0,.56f*k,1.42f),new(.33f,.31f,.26f))+leaf,.04f);d=Join(d,Egg(p,new(.02f,.64f*k,1.26f),new(.28f,.25f,.16f))+leaf,.03f);}
        d=Join(d,Chain(p,.05f,(new(.02f,0,1.72f),.27f),(new(.02f,0,2.06f),.29f))+leaf*.7f,.04f);d=Join(d,Chain(p,.03f,(new(.3f,0,1.68f),.08f),(new(.36f,0,1.95f),.06f),(new(.24f,0,2.32f),.04f)),.05f);d=Bite(d,Slab(p,new(.3f,0,2.03f),new(.18f,.24f,.045f),.03f),.02f);
        d=Join(d,Chain(p,.06f,(new(.05f,0,2.34f),.1f),(new(-.15f,0,2.62f),.16f),(new(-.45f,0,2.56f),.14f),(new(-.6f,0,2.3f),.05f))+leaf,.05f);d=Join(d,Chain(p,.04f,(new(0,0,-.1f),.17f),(new(.05f,.03f,.2f),.11f),(new(0,0,.55f),.13f)),.05f);for(int j=0;j<5;j++){float b=j*MathF.Tau/5;d=Join(d,Rod(p,new(0,0,.12f),new(.42f*MathF.Cos(b),.42f*MathF.Sin(b),-.08f),.08f,.04f),.05f);}return d*.85f;
    }
    static Color TreKnightPaint(Vector3 p)
    {
        bool slit=p.X>.05f&&MathF.Abs(p.Y)<.25f&&MathF.Abs(p.Z-2.03f)<.06f;float cell=MathF.Sin(p.X*23+3*MathF.Sin(p.Z*5))*MathF.Sin(p.Y*25+1.7f)*MathF.Sin(p.Z*22+p.X*4);bool trim=p.Z>1.36f&&MathF.Abs(p.Y)>.46f||p.Z<.62f&&p.Z>.38f;bool bloom=trim&&cell>.3f||p.Z>2.4f&&cell>-.45f;bool haw=!trim&&p.Z<1.5f&&cell<-.7f;return new(slit?1:haw?.8f:0,bloom&&!slit?1:0,slit?.3f:p.Z<.36f?.9f:MathF.Abs(p.Z-1.6f)<.07f||MathF.Abs(p.Z-.72f)<.06f?.8f:MathF.Sin(p.X*19+2*MathF.Sin(p.Z*7))*MathF.Sin(p.Y*18+p.Z*5)<-.4f?.3f:0);
    }
    static float TreHedgeShield(Vector3 p)
    {
        // A kite shield woven from thorn stems, its face to +X, rimmed in clipped leaf.
        float w=.52f*MathF.Sqrt(Math.Clamp(1-MathF.Pow(MathF.Max(0,-p.Z)/1.0f,2),0,1))*(p.Z>.2f?1-.3f*MathF.Pow((p.Z-.2f)/.45f,2):1);float bow=.12f-.35f*p.Y*p.Y+.02f*MathF.Sin(p.Y*30+p.Z*30)*MathF.Sin(p.Y*30-p.Z*30);float d=MathF.Max(MathF.Max(MathF.Abs(p.Y)-w,MathF.Abs(p.X-bow)-.05f),MathF.Max(p.Z-.62f,-p.Z-.98f))*.75f;float rim=MathF.Max(MathF.Abs(MathF.Abs(p.Y)-w)-.07f,MathF.Abs(p.X-bow)-.1f);rim=MathF.Max(rim,MathF.Max(p.Z-.66f,-p.Z-.98f))*.7f;d=Join(d,rim+TreClip(p)*.5f,.03f);
        d=Join(d,Rod(p,new(.17f,0,-.8f),new(.17f,0,.56f),.055f,.055f),.02f);d=Join(d,Rod(p,new(.13f,-.4f,.12f),new(.13f,.4f,.12f),.05f,.05f),.02f);for(int j=0;j<5;j++)foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(.17f,0,.45f-.26f*j),new(.36f,.1f*k,.52f-.26f*j),.04f,.006f),.02f);return d;
    }
    static float TreThornBlade(Vector3 p){float d=Chain(p,.02f,(new(0,0,-.3f),.06f),(new(.02f,0,.5f),.055f),(new(-.02f,0,1.1f),.045f),(new(.03f,0,1.7f),.008f));for(int j=0;j<7;j++){float z=.1f+.2f*j;int k=j%2==0?1:-1;d=Join(d,Rod(p,new(0,0,z),new(.02f,.24f*k*(1-.09f*j),z+.12f),.045f,.006f),.03f);}d=Join(d,Rod(p,new(0,-.26f,0),new(0,.26f,0),.06f,.05f),.03f);return d;}
    float HedgeKnight(Casting c)
    {
        var s=OldwoodStudy!;if(s.Clean)return 0;
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hurt=.62f,hit=1.6f;
        var f=WakeRoom(c,2.8f);int m=s.Foe,friend=s.Other;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var chest=HcChest(c,m);var harm=HcChest(c,friend);var foot=HcFoot(c,friend)with{Z=0};var way=((HcFoot(c,m)-foot)with{Z=0}).Normalized();
        InkStroke(f,"Foe's blow",t=>chest.Lerp(harm,Ease(t,.4f,hurt))+SZ*(.9f*Crest(Ease(t,.4f,hurt))),t=>(Math.Clamp(t-.1f,.4f,hurt-.004f),Math.Clamp(t,.404f,hurt)),face,SZ,.14f,.2f,.4f,hurt+.16f,(new("ffe0d8"),new("ff5a4a"),new("4a1010")));Pop(f.Light("Friend is struck",harm+face*.6f,3.0f,TornSeal.Lightened(.4f),Surface.Starburst,1),hurt-.01f,.18f);Stagger(c,friend,hurt,-way,.3f,.3f,.5f);
        var leaf=Oaken(new("35571f"),new("d8ccb4"),new("ff4a2c"),.55f,1.6f,.03f);var weft=Oaken(new("4a3020"),new("76542f"),TreSap,.35f,2.6f,.03f);var thorn=Oaken(TreRoot,TrePith,TreSap,.4f,1.8f,.08f);
        // Where the friend was hurt, a hawthorn comes up already clipped, sets its feet and knocks on its own shield.
        var seat=foot+way*1.75f+fh*.25f;var look=(way*.7f+fh*.75f).Normalized();var set=Stand(look,SZ);const float size=1.06f;const float born=.74f;float Grow(float t)=>Ease(t,born,born+.26f)+.12f*MathF.Sin((t-born-.2f)*20)*MathF.Exp(-7*MathF.Max(0,t-born-.2f))*(t>born+.2f?1:0);float Down(float t)=>-3.2f*Ease(t,2.34f,2.6f);float Kick(float t)=>Crest((t-hit)/.22f);
        Transform3D Body(float t){float g=MathF.Max(.04f,Grow(t));return new(new Basis(look.Cross(SZ).Normalized(),-.16f*Kick(t)-.1f*Ease(t,1.2f,1.5f)*(1-Ease(t,hit,1.8f)))*set*Basis.FromScale(new Vector3(.4f+.6f*g,.4f+.6f*g,g)*size),seat+SZ*Down(t));}
        Flesh(f,null,"Hedge knight",()=>Of("oldwood knight",TreKnight,new(-.86f,-1.02f,-.24f),new(.76f,1.02f,2.92f),.0415f,TreKnightPaint),leaf,born,2.62f,Body,.02f,.14f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Ease(t,1.3f,hit)*(1-Ease(t,2.0f,2.4f))));TurfKick(f,seat,born+.03f,12,1.2f);Pop(f.Light("Hedge comes up",seat+SZ*1.2f+face*.9f,3.2f,TrePale,Surface.Starburst,.9f),born+.1f,.18f);
        Vector3 ShieldAt(float t)=>Body(t)*new Vector3(.62f+.12f*Kick(t),-.36f,1.1f);
        Flesh(f,null,"Thorn shield",()=>Of("oldwood hedge shield",TreHedgeShield,new(-.4f,-.72f,-1.12f),new(.46f,.72f,.82f),.0315f,p=>{float w=.52f;bool rim=MathF.Abs(p.Y)>w*.82f||p.Z>.5f;return new(p.X>.26f?.7f:0,rim||p.X>.15f?.9f:MathF.Sin(p.Y*30+p.Z*30)*MathF.Sin(p.Y*30-p.Z*30)>0?.45f:0,!rim&&MathF.Abs(MathF.Sin(p.Y*30+p.Z*30))<.3f?.7f:0);}),weft,1.0f,2.62f,t=>Put(ShieldAt(t),set*new Basis(SZ,-.15f),size*(.2f+.8f*Ease(t,1.0f,1.18f))),.04f,.14f,(q,t)=>q.SetShaderParameter("ember",.25f+1.1f*Near(MathF.Abs(t-hit),.25f)));
        float Arm(float t)=>-.5f-.9f*Ease(t,1.24f,1.46f)+2.15f*MathF.Pow(Math.Clamp((t-1.48f)/(hit-1.48f),0,1),1.5f)-1.3f*Ease(t,1.7f,2.0f);
        Flesh(f,null,"Thorn blade",()=>Of("oldwood blade",TreThornBlade,new(-.16f,-.4f,-.46f),new(.16f,.4f,1.84f),.0265f,p=>new(MathF.Abs(p.Y)>.14f?.7f:0,MathF.Sin(p.Z*17)>.4f?.6f:0,p.Z<-.02f?.7f:0)),thorn,1.0f,2.62f,t=>{var hand=Body(t)*new Vector3(.45f,.72f,1.15f);var up=(set*new Vector3(.45f+.2f*MathF.Sin(Arm(t)),-MathF.Sin(MathF.Max(0,Arm(t)))*1.1f,MathF.Cos(Arm(t)))).Normalized();return Put(hand,Stand((face-up*face.Dot(up)).Normalized(),up),size*(.2f+.8f*Ease(t,1.0f,1.18f)));},.04f,.14f);
        var knock=ShieldAt(hit)+look*.3f;Pop(f.Light("Knocks on its shield",knock+face*.5f,4.4f,TrePale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,knock,look,1.3f,9,new("f4ead8"),hit,.12f);Spatter(f,knock,way+SZ*.3f,8,hit,1.2f,new("ff4a2c"),new("6a1008"));Brief(f.Floor("Fence ring",seat+SZ*.06f,5.4f,TreSap,Surface.Wave,1),hit,.5f,.14f);HcLamp(f.Hub("Hedge lamp",seat+fh*1.2f+SZ*1.6f),c,TreSap,5,.7f,1.0f,2.3f);
        for(int k=-1;k<2;k++){int kk=k;InkStroke(f,"The call goes over",t=>{float u=Math.Clamp((t-hit)/.18f,0,1);return knock.Lerp(chest,u)+SZ*((.7f+.3f*kk)*Crest(u))+x*(.3f*kk*Crest(u));},t=>(Math.Clamp(t-.1f,hit,hit+.176f),Math.Clamp(t,hit+.004f,hit+.18f)),face,SZ,.11f,.22f,hit,hit+.4f,(TrePale,new("ff8a4a"),new("4a1408")));}
        Stagger(c,m,hit+.18f,-way,.22f,.25f,.5f);Pop(f.Light("Foe is called",chest+face*.6f,2.8f,TrePale,Surface.Starburst,.95f),hit+.17f,.18f);Pop(f.Light("Friend is covered",harm+face*.6f,2.4f,TrePale,Surface.Starburst,.9f),hit+.1f,.17f);
        return 0;
    }

    // ── Leech Root · the sap tap ─────────────────────────────────────────────
    static float TreSpile(Vector3 p)
    {
        // A tap cut from a branch. The point goes in along +X; the open spout runs back and down along -X.
        float d=Rod(p,new(.1f,0,0),new(.62f,0,.03f),.13f,.03f);d=Join(d,Chain(p,.04f,(new(.12f,0,0),.17f),(new(-.3f,0,-.04f),.15f),(new(-.78f,0,-.2f),.12f)),.05f);d=Bite(d,Chain(p,.02f,(new(-.05f,0,.12f),.075f),(new(-.36f,0,.06f),.085f),(new(-.9f,0,-.12f),.085f)),.02f);d=Join(d,Hoop(p,new(.1f,0,0),SX,.18f,.05f),.02f);d=Join(d,Chain(p,.03f,(new(-.12f,0,.12f),.07f),(new(-.1f,.12f,.4f),.05f),(new(-.06f,.22f,.56f),.02f)),.04f);return Join(d,Rod(p,new(-.62f,0,-.24f),new(-.6f,0,-.42f),.045f,.05f),.03f);
    }
    static float TrePail(Vector3 p)
    {
        // A pail of staves, Z = 0 at its foot, with two withy hoops and a bent handle.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float w=.38f+.13f*p.Z+.018f*MathF.Abs(MathF.Sin(a*7));float d=MathF.Max(MathF.Abs(r-w)-.05f,MathF.Abs(p.Z-.42f)-.42f)*.85f;d=MathF.Min(d,MathF.Max(r-w,MathF.Abs(p.Z-.05f)-.05f));foreach(float z in new[]{.16f,.68f})d=Join(d,Hoop(p,new(0,0,z),SZ,.42f+.13f*z,.04f),.01f);return Join(d,Chain(p,.02f,(new(0,-.5f,.78f),.045f),(new(0,-.4f,1.12f),.035f),(new(0,0,1.28f),.045f),(new(0,.4f,1.12f),.035f),(new(0,.5f,.78f),.045f)),.02f);
    }
    static float TreMallet(Vector3 p){float d=MathF.Max(Rod(p,new(-.42f,0,0),new(.42f,0,0),.27f+.0f,.27f),MathF.Abs(p.X)-.42f);d=Join(d,Hoop(p,new(-.33f,0,0),SX,.27f,.04f),.01f);d=Join(d,Hoop(p,new(.33f,0,0),SX,.27f,.04f),.01f);d=Join(d,Chain(p,.03f,(new(0,0,-.2f),.075f),(new(.04f,0,-.8f),.06f),(new(-.02f,0,-1.35f),.075f)),.03f);return d+TreGrain(p)*.5f;}
    float SapTap(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=OldwoodStudy!;int m=c.Marks[0],self=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var home=HcFoot(c,self)with{Z=0};var mine=HcChest(c,self);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);
        var wood=Oaken(new("5a3a22"),new("8a6238"),new("ff5a48"),.35f,2.6f,.03f);var pail=Oaken(new("7a5636"),TreDark,new("ff5a48"),.3f,2.2f);var life=Oaken(new("7a0c1c"),new("d83a3a"),new("ff8a70"),.6f,1.0f,.22f);var hammer=Oaken(TreRoot,TreDark,TreSap,.35f);
        const float size=1.35f;var bite=chest-far*.12f+fh*.22f;var inward=(far*.95f-fh*.12f).Normalized();var side=-far;
        // The tap floats up to him and lines itself up. The mallet takes one long swing.
        Vector3 Tap(float t){var off=side*(1.35f-.35f*Ease(t,.7f,1.3f))+SZ*(.12f*MathF.Sin(t*6)*(1-Ease(t,1.2f,1.5f)));if(t<1.545f)return bite+off;return bite+off.Lerp(side*.5f*size,Math.Clamp((t-1.545f)/(hit-1.545f),0,1));}
        var on=OnBody(c,m,bite+side*(.5f*size));Vector3 Now(float t)=>t<hit?Tap(t):on();var set=Stand(inward,SZ);
        Flesh(f,null,"Sap tap",()=>Of("oldwood spile",TreSpile,new(-1.02f,-.36f,-.58f),new(.76f,.42f,.7f),.0285f,p=>new(p.X<0&&p.Z>-.16f+.1f*p.X&&MathF.Abs(p.Y)<.08f?.8f:0,MathF.Sin(MathF.Atan2(p.Y,p.Z)*5+p.X*9)>.5f?.6f:0,MathF.Abs(p.X-.1f)<.07f?.7f:0)),wood,.16f,2.3f,t=>Put(Now(t),set*new Basis(SX,2.2f*(1-Ease(t,.16f,.7f))),size*(.4f+.6f*Ease(t,.16f,.4f))),.06f,.14f,(q,t)=>q.SetShaderParameter("ember",.15f+1.1f*Ease(t,hit-.04f,hit+.08f)*(1-Ease(t,2.0f,2.3f))));
        // Mallet: the hand end stays out to the side, the head goes back, up and through.
        float Swing(float t)=>.35f-1.05f*Ease(t,.6f,1.34f)+1.25f*MathF.Pow(Math.Clamp((t-1.44f)/(hit-1.44f),0,1),1.7f)-.7f*Ease(t,hit+.06f,2.0f);var strike=bite+side*(.98f*size);
        Transform3D Mallet(float t){float a=Swing(t);var pivot=strike+side*.6f-SZ*1.5f+fh*.15f;const float arm=1.5f;float lean=a-.55f;var head=pivot+(SZ*MathF.Cos(lean)+far*MathF.Sin(lean))*arm;var z=(SZ*MathF.Cos(lean)+far*MathF.Sin(lean)).Normalized();var fwd=(far*MathF.Cos(lean)-SZ*MathF.Sin(lean)).Normalized();return Put(head,Stand(fwd,z),1.4f);}
        Flesh(f,null,"Root mallet",()=>Of("oldwood mallet",TreMallet,new(-.56f,-.42f,-1.5f),new(.56f,.42f,.42f),.0315f,p=>new(MathF.Abs(p.X)>.38f&&p.Z>-.3f?.6f:0,MathF.Abs(MathF.Abs(p.X)-.33f)<.06f&&p.Z>-.32f?.9f:0,MathF.Sin(MathF.Atan2(p.Y,p.X)*5+p.Z*7)>.7f?.6f:0)),hammer,.34f,2.1f,Mallet,.1f,.16f);
        foreach(int k in new[]{-1,0,1})InkStroke(f,"Mallet comes",t=>Mallet(t).Origin+SZ*(.24f*k),t=>(Math.Clamp(t-.08f,1.45f,hit-.004f),Math.Clamp(t-.008f,1.454f,hit)),face,SZ,.12f,.2f,1.45f,hit+.18f,TreInk);
        HcBurst(c,HcWorld(m),hit,5.4f,12);Pop(f.Light("Tap goes in",bite+face*.7f,4.2f,TrePale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,bite,far,1.7f,12,TrePith,hit,.14f);Stagger(c,m,hit,far,.5f,.4f,.8f);HcLamp(f.Hub("Tap lamp",chest+fh*1.1f),c,new("ff7a5a"),4,.7f,hit-.02f,2.1f);
        // His life runs out of the spout into a pail, and the pail goes home and is tipped over the treant's roots.
        const float full=2.02f,pour=2.34f;Vector3 Spout(float t)=>Now(t)+set*new Vector3(-.8f,0,-.24f)*size;var under=bite+side*(.5f*size+.86f*size)-SZ*1.3f;Vector3 Pail(float t){var stand0=(under with{Z=.06f})+SZ*(-1.2f*(1-Ease(t,1.2f,1.42f)));if(t<full)return stand0;var over=home+(foot-home).Normalized()*.75f+SZ*(MathF.Max(mine.Z,1.2f)+.75f)+fh*.4f;float u=Ease(t,full,pour);return stand0.Lerp(over,u)+SZ*(1.3f*Crest(u));}
        float Tip(float t)=>1.95f*Ease(t,pour-.04f,pour+.14f);var toHome=((home-foot)with{Z=0}).Normalized();var tipAxis=SZ.Cross(toHome).Normalized();
        Flesh(f,null,"Sap pail",()=>Of("oldwood pail",TrePail,new(-.66f,-.66f,-.1f),new(.66f,.66f,1.42f),.0315f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(r<.36f?.4f:0,MathF.Abs(p.Z-.16f)<.05f||MathF.Abs(p.Z-.68f)<.05f||p.Z>.9f?.8f:0,MathF.Abs(MathF.Sin(MathF.Atan2(p.Y,p.X)*7))<.2f?.6f:0);}),pail,1.2f,2.74f,t=>Put(Pail(t),new Basis(tipAxis,Tip(t))*Stand(x,SZ),.98f),.05f,.12f);
        Flesh(f,null,"Life in the pail",()=>Of("oldwood pail life",p=>{float r=new Vector2(p.X,p.Y).Length();return MathF.Max(r-.4f,MathF.Abs(p.Z-.05f*MathF.Sin(p.X*9)*MathF.Sin(p.Y*8))-.06f)*.8f;},new(-.5f,-.5f,-.18f),new(.5f,.5f,.18f),.0265f,p=>new(MathF.Sin(new Vector2(p.X,p.Y).Length()*24)>.4f?.7f:0,MathF.Sin(p.X*9+p.Y*7)>.3f?.7f:0,0)),life,hit+.1f,pour+.16f,t=>Put(Pail(t)+new Basis(tipAxis,Tip(t))*(SZ*(.12f+.6f*Ease(t,hit+.1f,full)*(1-Ease(t,pour,pour+.14f)))),new Basis(tipAxis,Tip(t)*.6f)*new Basis(SZ,t*3),.96f),.05f,.08f);
        Flesh(f,null,"Running life",()=>Of("oldwood stream",p=>MathF.Max(new Vector2(p.X-.05f*MathF.Sin(p.Z*13),p.Y-.05f*MathF.Cos(p.Z*11)).Length()-.13f-.03f*MathF.Sin(p.Z*21),MathF.Abs(p.Z-.5f)-.5f)*.7f,new(-.28f,-.28f,-.1f),new(.28f,.28f,1.1f),.0245f,p=>new(MathF.Sin(p.Z*21+p.X*9)>.2f?.8f:0,p.X>0?.7f:0,0)),life,hit+.05f,full,t=>{var a=Spout(t);var b=Pail(t)+SZ*.45f;var w=b-a;float l=MathF.Max(.05f,w.Length()*Ease(t,hit+.05f,hit+.16f));w=w.Normalized();return new(Stand(w,MathF.Abs(w.Z)>.95f?SX:SZ)*new Basis(SY,MathF.PI/2)*new Basis(SZ,t*20)*Basis.FromScale(new Vector3(.85f,.85f,l)),a);},.03f,.08f);
        for(int j=0;j<5;j++){int jj=j;float go=pour+.04f+.025f*j;var to=home+x*(.35f*(jj-2))+SZ*.15f+fh*.3f;InkStroke(f,"Life is poured",t=>{float u=Math.Clamp((t-go)/.14f,0,1);return Pail(pour+.1f).Lerp(to,u*u)+toHome*(.3f*Crest(u));},t=>(Math.Clamp(t-.12f,go,go+.136f),Math.Clamp(t,go+.004f,go+.14f)),face,x,.15f,.2f,go,go+.3f,(new("ffe0d0"),new("ff6a50"),new("5a0a14")));}
        float drunk=pour+.16f;Pop(f.Light("Treant drinks",mine+face*.7f,3.4f,new("ffe8d8"),Surface.Starburst,.95f),drunk,.18f);Brief(f.Floor("Drinking roots",home+SZ*.06f,4f,new("ff8a60"),Surface.Wave,1),drunk,.3f,.1f);
        return 0;
    }
}
