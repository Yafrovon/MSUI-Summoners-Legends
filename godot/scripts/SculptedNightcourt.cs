using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Dreadlord's casts. The furniture of a court that keeps its hours at night: a seal, a bed, a portrait, a glass, a contract, a throne.
public partial class Valley
{
    public MarshalCase? CourtStudy;
    static readonly Color CourtPlum=new("7d6a9c"),CourtGilt=new("e8bc62"),CourtRed=new("9c2438"),CourtWood=new("8a5a44"),CourtVellum=new("f2dfb4");
    static RotSkin Court(Color body,Color second,Color glow,float ember=.4f,float dim=.3f,float line=.012f,float grain=.8f,float metal=0)=>new(body,second,glow,glow.Darkened(dim),ember,grain,.4f,metal,.15f,line);

    // ── Hex · the horned signet ──────────────────────────────────────────────
    static float SlitEye(Vector2 q)=>MathF.Max((q-new Vector2(0,.2f)).Length()-.37f,(q-new Vector2(0,-.2f)).Length()-.37f);
    static float HornedSignet(Vector3 p)
    {
        // The seal is a disc at X 0 and looks along +X. The handle runs back from it.
        var q=new Vector2(p.Y,p.Z);float r=q.Length();float d=MathF.Max(r-.52f,MathF.Abs(p.X+.11f)-.09f);d=Join(d,Hoop(p,new(-.03f,0,0),SX,.48f,.055f),.02f);d=Join(d,Hoop(p,new(-.21f,0,0),SX,.41f,.05f),.04f);
        d=Join(d,MathF.Max(MathF.Abs(SlitEye(q))-.03f,MathF.Abs(p.X+.02f)-.05f),.01f);d=Join(d,Egg(p,new(-.01f,0,0),new(.06f,.04f,.15f)),.01f);
        d=Join(d,Rod(p,new(-.18f,0,0),new(-.5f,0,0),.3f,.12f),.06f);d=Join(d,Egg(p,new(-.62f,0,0),new(.13f,.21f,.21f)),.04f);d=Join(d,Rod(p,new(-.7f,0,0),new(-1.16f,0,0),.09f,.13f),.05f);d=Join(d,Hoop(p,new(-.8f,0,0),SX,.1f,.035f),.02f);d=Join(d,Hoop(p,new(-1.14f,0,0),SX,.14f,.04f),.02f);d=Join(d,Egg(p,new(-1.32f,0,0),new(.2f,.17f,.17f)),.03f);
        foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.05f,(new(-.22f,.34f*k,.06f),.12f),(new(-.42f,.66f*k,.1f),.1f),(new(-.8f,.82f*k,.14f),.07f),(new(-1.18f,.66f*k,.18f),.012f)),.07f);
        return d;
    }
    static float WaxSeal(Vector3 p)
    {
        var q=new Vector2(p.Y,p.Z);float r=q.Length(),a=MathF.Atan2(p.Z,p.Y);float rim=.56f+.045f*MathF.Sin(a*5+.6f)+.03f*MathF.Sin(a*9+2);
        float d=MathF.Max(r-rim,MathF.Abs(p.X)-.06f)*.8f;d=Join(d,Chain(p,.06f,(new(.0f,.53f,.0f),.075f),(new(.02f,.37f,.37f),.09f),(new(0,0,.54f),.075f),(new(.02f,-.4f,.36f),.09f),(new(0,-.54f,0),.08f),(new(.02f,-.38f,-.38f),.09f),(new(0,0,-.55f),.085f),(new(.02f,.39f,-.37f),.08f),(new(0,.53f,0),.075f)),.06f);
        foreach(var (y,l,w) in new[]{(-.3f,.16f,.075f),(.05f,.3f,.085f),(.32f,.09f,.07f)})d=Join(d,Rod(p,new(.0f,y,-.44f),new(.0f,y,-.5f-l),w*.7f,w),.07f);
        d=Bite(d,MathF.Max(MathF.Abs(SlitEye(q))-.035f,-p.X+.02f),.01f);return Bite(d,Egg(p,new(.07f,0,0),new(.06f,.045f,.16f)),.01f);
    }
    float HornedSignetCast(Casting c)
    {
        c.Beats(.36f,.6f,1.02f,1.62f);
        const float hit=.72f;
        var f=WakeRoom(c,1.74f);var s=CourtStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color hot=new("ffb04a"),white=new("fff2d8"),red=new("e0243c"),deep=new("4a0c1c");
        var iron=Court(new("9a86b8"),CourtGilt,hot,.6f,.2f,.016f,1.2f);var wax=Court(new("a01a30"),new("c8304a"),new("a8ff6a"),.5f,.1f,.01f);
        var press=(-fh*.72f+far*-.32f-SZ*.42f).Normalized();var mark=chest-press*.34f;var open=chest+far*1.45f+SZ*1.5f+fh*.2f;const float size=.92f;
        Vector3 Way(float t)=>(fh+SZ*.1f).Lerp(press,Ease(t,.3f,.52f)).Normalized();
        // Wax first.
        InkStroke(f,"Wax pours",t=>{float u=Math.Clamp((t-.24f)/.2f,0,1);return mark+SZ*(2.5f*(1-u*u))+x*(.05f*MathF.Sin(t*30));},t=>(Math.Clamp(t-.17f,.24f,.436f),Math.Clamp(t,.244f,.44f)),face,x,.13f,.5f,.24f,.72f,(hot,red,deep));
        var plate=Stand((-press*.7f+fh*.5f).Normalized(),SZ);
        Flesh(f,null,"Wax blot",()=>Of("court wax blot",p=>{float a=MathF.Atan2(p.Z,p.Y);return Egg(p,default,new(.16f,.4f+.05f*MathF.Sin(a*5),.42f+.04f*MathF.Sin(a*7+1)));},new(-.2f,-.5f,-.5f),new(.2f,.5f,.5f),.0245f),wax,.4f,hit+.012f,t=>Put(mark,plate,.3f+.65f*Ease(t,.4f,.6f)),.03f,.01f,(q,t)=>q.SetShaderParameter("ember",.9f));
        Vector3 At(float t){var back=mark-press*1.0f;if(t<hit)return Track(t,(.04f,open+SZ*.3f,open,1),(.3f,open,open,1),(.54f,back,open-press*.6f,1.1f),(.62f,back-press*.16f,back,1),(hit,mark,back,1.7f));return Track(t,(hit,mark,mark,1),(.9f,mark,mark,1),(1.3f,open+SZ*.2f,back-press*.4f,1));}
        Flesh(f,null,"Horned signet",()=>Of("horned signet",HornedSignet,new(-1.56f,-.94f,-.6f),new(.08f,.94f,.6f),.0275f,p=>{var q=new Vector2(p.Y,p.Z);bool sign=p.X>-.05f&&(MathF.Abs(SlitEye(q))<.045f||new Vector2(p.Y/.05f,p.Z/.16f).Length()<1.1f);bool gilt=p.X<-1.16f||MathF.Abs(p.X+.62f)<.08f||q.Length()>.44f&&p.X>-.26f||MathF.Abs(p.Y)>.6f&&p.X<-.9f;return new(sign?1:0,gilt?1:0,p.X>-.05f&&!sign&&q.Length()<.43f?.55f:0);}),iron,.05f,1.36f,t=>Put(At(t),Stand(Way(t),SZ)*new Basis(SX,.5f*MathF.Sin(t*5)*(1-Ease(t,.3f,.5f))),size),.12f,.24f,(q,t)=>q.SetShaderParameter("ember",.35f+1.1f*Ease(t,.12f,.3f)*(1-Ease(t,.95f,1.2f))));
        InkStroke(f,"Signet's road",t=>At(t)-Way(t)*.9f,t=>(Math.Clamp(t-.12f,.32f,hit-.004f),Math.Clamp(t,.324f,hit)),face,SZ,.1f,.2f,.32f,hit+.14f,(white,hot,red));
        Flesh(f,null,"Wax seal",()=>Of("court wax seal",WaxSeal,new(-.12f,-.72f,-1.24f),new(.14f,.72f,.7f),.0255f,p=>{var q=new Vector2(p.Y,p.Z);return new(p.X>0&&(MathF.Abs(SlitEye(q))<.05f||new Vector2(p.Y/.06f,p.Z/.17f).Length()<1.1f)?1:0,q.Length()>.45f?1:0,0);}),wax,hit,1.7f,t=>new(plate*Basis.FromScale(new Vector3(1,1,1+.14f*Ease(t,hit,1.4f))*.74f),mark-SZ*(.1f*Ease(t,.9f,1.6f))),.01f,.22f,(q,t)=>q.SetShaderParameter("ember",.4f+1.2f*Near(MathF.Abs(t-hit-.1f),.3f)));
        HcBurst(c,HcWorld(m),hit,4.0f,9);Pop(f.Light("Seal set",mark+face*.4f,3.4f,white,Surface.Starburst,1),hit-.01f,.16f);Slivers(f,mark,-press,1.3f,8,red,hit,.11f);Spatter(f,mark,-press,8,hit,1.0f,red,hot);Stagger(c,m,hit,press,.3f,.26f,.8f);HcLamp(f.Hub("Seal lamp",mark-press*.8f),c,hot,4,1.4f,hit-.02f,1.3f);
        if(!s.Resisted){for(int j=0;j<3;j++){float at=.98f+.12f*j;var from=mark+SZ*-.6f+plate.Y*(.2f*(j-1));var drop=Lit(f.Ovoid("Seal weeps",from,SZ,.12f,.2f,MoonRot,Surface.Plain),.8f);drop.Path.AddRange([from,(from-SZ*.9f)with{Z=.06f}]);drop.Duration=.26f;Brief(drop,at,.28f);}}
        return 0;
    }

    // ── Web · the four-poster ────────────────────────────────────────────────
    static float BedPost(Vector3 p)
    {
        float r=new Vector2(p.X,p.Y).Length();float turn=.085f+.035f*MathF.Abs(MathF.Sin(p.Z*3.4f))+(p.Z is >1.1f and <1.9f?.02f*MathF.Sin(p.Z*22+MathF.Atan2(p.Y,p.X)*2):0);float d=MathF.Max(r-turn,MathF.Abs(p.Z-1.7f)-1.7f)*.8f;d=Join(d,Slab(p,new(0,0,.16f),new(.16f,.16f,.16f),.03f),.04f);d=Join(d,Slab(p,new(0,0,3.3f),new(.17f,.17f,.08f),.03f),.03f);d=Join(d,Egg(p,new(0,0,3.5f),new(.13f,.13f,.16f)),.04f);foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.02f,(new(0,.06f*k,3.54f),.06f),(new(0,.2f*k,3.7f),.04f),(new(0,.17f*k,3.92f),.006f)),.03f);return d;
    }
    static float Moon(Vector2 q,float r)=>MathF.Max(q.Length()-r,-((q-new Vector2(r*.42f,r*.2f)).Length()-r*.82f));
    static float HeadBoard(Vector3 p)
    {
        float y=MathF.Abs(p.Y);float top=1.02f+.62f*Crest(Math.Clamp((p.Y+1.1f)/2.2f,0,1))+.14f*Crest(Math.Clamp((y-1.35f)/1.2f,0,1));float d=MathF.Max(MathF.Abs(p.X)-.055f,MathF.Max(y-2.6f,MathF.Max(p.Z-top,.12f-p.Z)))*.85f;float edge=MathF.Max(MathF.Abs(p.X)-.1f,MathF.Max(y-2.62f,MathF.Abs(p.Z-top)-.06f))*.75f;d=Join(d,edge,.02f);
        return Join(d,MathF.Max(Moon(new(p.Y,p.Z-1.16f),.3f),MathF.Abs(p.X-.05f)-.07f),.02f);
    }
    static float Tester(Vector3 p)
    {
        // A roof frame with a scalloped cloth edge hanging from it.
        float X=MathF.Abs(p.X),Y=MathF.Abs(p.Y);float d=MathF.Max(MathF.Max(X-1.14f,Y-2.72f),MathF.Abs(p.Z-.06f)-.07f);d=MathF.Max(d,-MathF.Max(X-.92f,Y-2.5f));
        float wall=MathF.Abs(MathF.Max(X-1.1f,Y-2.68f))-.032f;float along=X-1.1f>Y-2.68f?p.Y:p.X;float hem=-.24f-.16f*MathF.Abs(MathF.Sin(along*4.6f));d=Join(d,MathF.Max(wall-.01f*MathF.Sin(along*18.4f),MathF.Max(p.Z,hem-p.Z))*.8f,.02f);return d;
    }
    static float BedCurtain(Vector3 p)
    {
        // It hangs from Z 0 to -2.9 and is tied at the waist.
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float tie=Near(MathF.Abs(p.Z+1.75f),.75f);float wide=.25f-.14f*tie+.07f*Ease(-p.Z,2.0f,2.9f);float d=MathF.Max(r-wide-(.05f-.02f*tie)*MathF.Cos(a*7+p.Z*.5f),MathF.Abs(p.Z+1.45f)-1.45f)*.7f;d=Join(d,Hoop(p,new(0,0,-1.75f),SZ,.13f,.04f),.02f);return Join(d,Rod(p,new(.15f,0,-1.8f),new(.17f,0,-2.1f),.03f,.06f),.03f);
    }
    static float Pillow(Vector3 p)
    {
        float a=MathF.Abs(p.X)/.5f,b=MathF.Abs(p.Y)/.74f;float h=.27f*MathF.Sqrt(MathF.Max(0,(1-a*a*a)*(1-b*b*b*b)))+.02f;float d=MathF.Max(MathF.Abs(p.Z)-h-.008f*MathF.Sin(p.X*14)*MathF.Sin(p.Y*14),MathF.Max(MathF.Abs(p.X)-.5f,MathF.Abs(p.Y)-.74f))*.6f;foreach(int j in new[]{-1,1})foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.53f*j,.78f*k,0),new(.07f,.07f,.07f)),.04f);d=Join(d,Rod(p,new(.55f*j,.82f*k,0),new(.64f*j,.95f*k,0),.03f,.055f),.03f);}return d;
    }
    float FourPoster(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f,roof=.62f;
        var f=WakeRoom(c,2.04f);var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color rose=new("ff6a7a"),pale=new("fff0e4"),gold=new("ffd27a"),deep=new("5a1024");
        var wood=Court(new("8e5238"),CourtGilt,rose,.4f,.2f,.02f,1.6f);var cloth=Court(new("a8283e"),new("f0c878"),rose,.35f,.15f,.008f);var silk=Court(new("f0dcd0"),new("e08a92"),rose,.5f,.1f,.008f);
        var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();var mid=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;mid.Z=0;var line=feet.Length>1?((feet[1]-feet[0])with{Z=0}).Normalized():x with{Z=0};if(line.Dot(x)<0)line=-line;var front=line.Cross(SZ);if(front.Dot(fh)<0)front=-front;float span=feet.Length>1?(feet[1]-feet[0]).Length():0;float L=(span+2.1f)/5.2f;var look=Stand(front,SZ);if(look.Y.Dot(line)<0)line=look.Y;
        Vector3 Spot(float a,float b,float z)=>mid+front*a+look.Y*(b*L)+SZ*z;
        Color Wood(Vector3 p)=>new(0,MathF.Abs(MathF.Sin(p.Z*3.4f))>.97f||p.Z>3.2f||p.Z<.04f?1:0,0);
        // Posts first, then the board, then the roof.
        for(int j=0;j<4;j++){int jj=j;var at=Spot(j<2?-1.02f:1.02f,j%2==0?-2.6f:2.6f,0);float go=.05f+.04f*j;Flesh(f,null,"Bed post",()=>Of("court bed post",BedPost,new(-.26f,-.26f,-.02f),new(.26f,.26f,3.96f),.0335f,Wood),wood,go,2.0f,t=>Put(at-SZ*(3.9f*(1-Ease(t,go,go+.26f))),look,1),.04f,.24f);GraveDust(f,at,go+.04f,.5f,gold);HcGrow(f.Floor("Post foot",at+SZ*.05f,.9f,SodDark,Surface.Fracture,1),go,.1f,1.96f,.25f);
            Flesh(f,null,"Bed curtain",()=>Of("court bed curtain",BedCurtain,new(-.42f,-.42f,-2.92f),new(.42f,.42f,.02f),.0335f,p=>{float a=MathF.Atan2(p.Y,p.X);return new(0,MathF.Abs(p.Z+1.75f)<.07f||p.Z<-2.74f||p.X>.12f&&p.Z is <-1.75f and >-2.18f&&MathF.Abs(p.Y)<.08f?1:0,MathF.Cos(a*7+p.Z*.5f)<-.35f?.45f:0);}),cloth,roof+.04f,1.98f,t=>new(look*new Basis(SY,.05f*MathF.Sin(t*9+jj))*Basis.FromScale(new Vector3(1,1,.05f+.95f*Ease(t,roof+.04f,roof+.26f))),at-front*(jj<2?-.16f:.16f)-look.Y*(jj%2==0?-.2f:.2f)+SZ*(Roof(t)-.02f)),.03f,.24f);}
        float Roof(float t)=>3.2f+2.4f*(1-Ease(t,.3f,roof))+.07f*MathF.Sin((t-roof)*34)*MathF.Exp(-9*MathF.Max(0,t-roof))*(t>roof?1:0);
        Flesh(f,null,"Headboard",()=>Of("court headboard",HeadBoard,new(-.16f,-2.72f,.06f),new(.18f,2.72f,1.8f),.0345f,p=>{bool moon=p.X>.06f&&Moon(new(p.Y,p.Z-1.16f),.31f)<0;float y=MathF.Abs(p.Y);float top=1.02f+.62f*Crest(Math.Clamp((p.Y+1.1f)/2.2f,0,1))+.14f*Crest(Math.Clamp((y-1.35f)/1.2f,0,1));bool rail=MathF.Abs(p.Z-top)<.08f;float u=Frac(p.Y*1.6f+p.Z*1.6f),v=Frac(p.Y*1.6f-p.Z*1.6f);bool quilt=!rail&&!moon&&p.X>.03f&&(u<.07f||v<.07f);return new(moon?1:0,rail?1:0,quilt?.5f:0);}),wood,.16f,2.0f,t=>new(look*Basis.FromScale(new Vector3(1,L,1)),Spot(-1.02f,0,-1.9f*(1-Ease(t,.16f,.44f)))),.05f,.24f,(q,t)=>q.SetShaderParameter("ember",.3f+1.2f*Ease(t,.9f,hit)));
        Flesh(f,null,"Bed roof",()=>Of("court tester",Tester,new(-1.22f,-2.8f,-.46f),new(1.22f,2.8f,.16f),.0405f,p=>{float X=MathF.Abs(p.X),Y=MathF.Abs(p.Y);float along=X-1.1f>Y-2.68f?p.Y:p.X;float hem=-.24f-.16f*MathF.Abs(MathF.Sin(along*4.6f));return new(0,p.Z>0?(MathF.Max(X-1.14f,Y-2.72f)>-.05f?1:.3f):p.Z<hem+.07f?1:0,0);}),cloth,.28f,2.0f,t=>new(look*Basis.FromScale(new Vector3(1,L,1)),mid+SZ*Roof(t)),.1f,.24f);
        Pop(f.Light("Roof seats",Spot(1.0f,0,3.2f),1.8f,gold,Surface.Starburst,.8f),roof-.01f,.14f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var crown=HcCrown(c,m);var foot=feet[row];var rest=crown-fh*.42f-SZ*.34f+x*.1f;
            Vector3 Drop(float t)=>t<hit?Track(t,(.74f,crown+SZ*2.2f,crown,1),(.84f,crown+SZ*2.1f,crown+SZ*2.2f,1),(hit,crown+SZ*.12f,crown+SZ*1.6f,1.8f)):Track(t,(hit,crown+SZ*.12f,crown,1),(1.14f,crown+SZ*.12f,crown,1),(1.32f,rest,crown+SZ*.3f-fh*.3f,1));
            Flesh(f,null,"Heavy pillow",()=>Of("court pillow",Pillow,new(-.74f,-1.04f,-.34f),new(.74f,1.04f,.34f),.0285f,p=>{bool seam=MathF.Abs(p.Z)<.035f||MathF.Abs(p.X)>.5f;return new(p.Z>.05f&&Moon(new(p.Y,p.X),.24f)<0?1:0,seam?1:0,0);}),silk,.74f,1.98f,t=>{float sq=t<hit?1:1-.5f*MathF.Exp(-9*(t-hit))*MathF.Cos((t-hit)*26);return new(Stand(fh,SZ)*new Basis(SY,(t<hit?.35f:.35f+.75f*Ease(t,1.16f,1.32f)))*new Basis(SZ,.3f*(rr==0?1:-1))*Basis.FromScale(new Vector3(2-sq,1,sq)*1.02f),Drop(t));},.06f,.24f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Near(MathF.Abs(t-hit),.25f)));
            InkStroke(f,"Pillow falls",t=>Drop(t)+SZ*.3f,t=>(Math.Clamp(t-.1f,.86f,hit-.004f),Math.Clamp(t,.864f,hit)),face,x,.13f,.3f,.86f,hit+.14f,(pale,rose,deep));
            HcBurst(c,HcWorld(m),hit,3.8f,8);Pop(f.Light("Pillow lands",crown+face*.6f,3.6f,pale,Surface.Starburst,1),hit-.01f,.18f);Heave(c,m,hit,0,-fh,.24f,.16f,.95f);HcLamp(f.Hub("Bed lamp",foot+SZ*2.4f+fh*1.0f),c,gold,5,.9f,.5f,1.9f);
            for(int j=0;j<9;j++){int jj=j;var o=x.Rotated(face,j*.698f+row);var hub=f.Hub("Down feather",default);HcSpan(hub,hit,1.95f,.12f);var from=crown+face*.3f;hub.Animate=(p,l)=>{float u=1-MathF.Exp(-5*l);p.Node.Position=from+o*((.7f+.12f*(jj%4))*u)+SZ*(.35f*u-.75f*l*l)+x*(.16f*MathF.Sin(l*8+jj));p.Node.Basis=Turned(p,new Basis(face,l*4+jj)*new Basis(SX,l*3));};HcSpan(On(LeafBit(f,"Down",default,SZ,.15f,.34f,j%3==0?rose:pale,Surface.Feather),hub),hit,1.95f,.12f);}
        }
        return 0;
    }

    // ── Mind Thief · the arm through the rent ────────────────────────────────
    static float RentEdge(Vector3 p)
    {
        // A slit with points above and below and a torn edge.
        float y=MathF.Abs(p.Y);float lens=new Vector2(y+.86f,p.Z).Length()-1.46f;return lens+.05f*MathF.Abs(MathF.Sin(p.Z*9+MathF.Sign(p.Y)))+.03f*MathF.Sin(p.Z*23+p.Y*6);
    }
    static float Rent(Vector3 p)=>MathF.Max(RentEdge(p),MathF.Abs(p.X)-.045f)*.7f;
    static float ThiefArm(Vector3 p,bool shut)
    {
        // The wrist is at X 0 and the hand reaches along +X.
        float d=Chain(p,.08f,(new(-.74f,0,0),.125f),(new(-.55f,0,0),.13f),(new(-.1f,0,0),.12f));d=Join(d,Egg(p,new(.06f,0,.02f),new(.22f,.25f,.13f)),.08f);
        foreach(float h in new[]{-.42f,-.58f})d=Join(d,Hoop(p,new(h,0,0),SX,.15f,.04f),.02f);
        foreach(int k in new[]{-1,0,1})d=Join(d,shut?Chain(p,.03f,(new(.18f,.15f*k,.05f),.085f),(new(.36f,.25f*k,.34f),.075f),(new(.64f,.24f*k,.36f),.062f),(new(.82f,.17f*k,.12f),.045f),(new(.8f,.1f*k,-.06f),.01f)):Chain(p,.03f,(new(.18f,.15f*k,.05f),.085f),(new(.42f,.3f*k,.24f),.075f),(new(.74f,.4f*k,.24f),.062f),(new(1.0f,.42f*k,.06f),.045f),(new(1.16f,.4f*k,-.16f),.01f)),.06f);
        return Join(d,shut?Chain(p,.03f,(new(.02f,.1f,-.06f),.09f),(new(.24f,.08f,-.38f),.075f),(new(.52f,.02f,-.4f),.06f),(new(.74f,0,-.2f),.012f)):Chain(p,.03f,(new(.02f,.1f,-.06f),.09f),(new(.2f,.16f,-.42f),.075f),(new(.48f,.14f,-.56f),.06f),(new(.76f,.08f,-.5f),.012f)),.06f);
    }
    static float Mind(Vector3 p)
    {
        float d=1e9f;foreach(int k in new[]{-1,1})d=Math.Min(d,Egg(p,new(0,.13f*k,0),new(.31f,.17f,.23f)));var w=p*13;float fold=MathF.Sin(w.X+1.7f*MathF.Sin(w.Z*.8f))*MathF.Cos(w.Z*.9f+1.3f*MathF.Sin(w.X*.7f+p.Y*8));d+=.022f*MathF.Abs(fold)-.01f;return Join(d,Rod(p,new(-.14f,0,-.16f),new(-.2f,0,-.36f),.07f,.03f),.05f);
    }
    float RentHand(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float grab=.9f,hit=1.05f,crush=1.46f,home=1.66f;
        var f=WakeRoom(c,2.04f);var s=CourtStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();var self=HcCrown(c,c.Who.Id);Color ice=new("8ad8ff"),white=new("f2fbff"),violet=new("a66cff"),deep=new("1c1040");
        var hide=Court(new("8a62b0"),new("2e2440"),ice,.5f,.2f,.02f,1.4f);var rent=Court(new("1c1236"),new("140c26"),violet,1.3f,.1f,.012f,.6f);var mind=Court(new("c8607c"),new("e898a8"),ice,.6f,.1f,.01f,.6f);
        var gate=crown+far*1.6f+SZ*1.12f-fh*.7f;var head=crown-SZ*.05f;var way=(head-gate).Normalized();const float size=1.0f;
        var pane=Stand(face,SZ);if(MathF.Abs(face.Z)>.01f){var up=(SZ-face*face.Z).Normalized();pane=Stand(face,up);}
        float Wide(float t)=>(Ease(t,.06f,.34f)*(1+.05f*MathF.Sin(t*13)))*(1-Ease(t,1.62f,1.86f));
        Flesh(f,null,"Rent in the air",()=>Of("court rent",Rent,new(-.07f,-.7f,-1.26f),new(.07f,.7f,1.26f),.0235f,p=>{float e=RentEdge(p);float a=MathF.Atan2(p.Z,p.Y),r=new Vector2(p.Y,p.Z).Length();float swirl=MathF.Sin(a*2+r*9);return new(e>-.085f?1:swirl>.93f&&r>.2f&&e<-.16f?.22f:0,0,e>-.085f?0:.6f);}),rent,.06f,1.9f,t=>new(pane*Basis.FromScale(new Vector3(1,MathF.Max(.02f,Wide(t)),.25f+.75f*Wide(t))*1.12f),gate-way*.1f-face*.12f),.05f,.1f);
        Pop(f.Light("Air tears",gate+face*.3f,2.4f,violet,Surface.Starburst,1),.05f,.2f);for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f);Brief(f.Streak("Rent edge",gate+o*.6f,gate+o*1.4f,.12f,j%2==0?violet:ice,.9f),.08f+.01f*j,.24f);}
        // Out, over the head, shut, and back with what was in it.
        float reach=(head-gate).Length();float Out(float t){float o=(reach-.5f*size)*Ease(t,.44f,.76f)+.1f*MathF.Sin(t*22)*Ease(t,.72f,.78f)*(1-Ease(t,.86f,grab));if(t>=hit)o=Mathf.Lerp(reach-.5f*size,.5f,1-MathF.Exp(-7*(t-hit)));return o*(1-Ease(t,crush+.08f,1.72f));}float Grown(float t)=>MathF.Max(.02f,Ease(t,.42f,.56f)*(1-Ease(t,1.56f,1.74f)));var lie=Stand(way,(SZ-way*way.Z).Normalized());Transform3D Arm(float t)=>Put(gate+way*Out(t),lie*new Basis(SX,.25f*Ease(t,hit,1.3f)+.03f*MathF.Sin(t*60)*(t>crush-.12f&&t<crush?1:0)),size*Grown(t));
        Flesh(f,null,"Thief's forearm",()=>Of("court thief forearm",p=>Join(Chain(p,.08f,(new(0,0,0),.24f),(new(.4f,0,.03f),.2f),(new(1,0,0),.12f)),Hoop(p,new(.12f,0,0),SX,.22f,.035f),.03f)+.012f*MathF.Sin(p.X*30)*MathF.Sin(MathF.Atan2(p.Z,p.Y)*3),new(-.26f,-.32f,-.32f),new(1.16f,.32f,.32f),.0265f,p=>new(0,p.X<.18f?1:0,0)),hide,.44f,1.76f,t=>{var h=Arm(t);var a=gate-way*.02f;var b=h*new Vector3(-.62f,0,0);float l=MathF.Max(.02f,(b-a).Dot(way));return new(lie*Basis.FromScale(new Vector3(l,Grown(t),Grown(t))),a);},.01f,.12f);
        foreach(bool shut in new[]{false,true})Flesh(f,null,shut?"Thief's grip":"Thief's hand",()=>Of("court thief "+shut,p=>ThiefArm(p,shut),new(-.9f,-.52f,-.68f),new(1.24f,.52f,.52f),.0285f,p=>{bool claw=shut?p.X>.72f||p.X>.6f&&p.Z<-.28f:p.X>.98f||p.X>.6f&&p.Z<-.4f;bool ring=MathF.Abs(p.X+.5f)<.13f;return new(ring&&MathF.Abs(MathF.Sin(MathF.Atan2(p.Z,p.Y)*4))<.25f?.9f:0,claw||ring?1:0,0);}),hide,shut?grab:.42f,shut?1.8f:grab+.012f,Arm,.01f,shut?.12f:.01f);
        var held=new Vector3(.58f,0,-.1f);
        Flesh(f,null,"The mind",()=>Of("court mind",Mind,new(-.4f,-.36f,-.44f),new(.4f,.36f,.3f),.0165f,p=>{var w=p*13;float fold=MathF.Abs(MathF.Sin(w.X+1.7f*MathF.Sin(w.Z*.8f))*MathF.Cos(w.Z*.9f+1.3f*MathF.Sin(w.X*.7f+p.Y*8)));return new(fold<.05f||MathF.Abs(p.Y)<.014f?.5f:0,fold>.75f?1:0,fold is >=.05f and <.22f?.55f:0);}),mind,hit-.01f,crush+.05f,t=>{var h=Arm(t);float q=1-.35f*Ease(t,crush-.08f,crush);return new(h.Basis*Basis.FromScale(new Vector3(1.4f,1.5f,1.5f*q)),h*held);},.02f,.05f,(q,t)=>q.SetShaderParameter("ember",.45f+.9f*Ease(t,1.3f,crush)));
        for(int j=0;j<5;j++){int jj=j;var o=x.Rotated(face,j*1.257f)*.13f;InkStroke(f,"Thought pulled",t=>{float u=Math.Clamp((t-hit)/.3f,0,1);return head.Lerp(Arm(MathF.Max(t,hit))*held,u)+o*(1-u)+face*.12f;},t=>(hit,Math.Clamp(t,hit+.004f,hit+.3f)),face,SZ,.05f,.25f,hit,1.42f,(white,ice,violet));}
        HcBurst(c,HcWorld(m),hit,4.0f,9);Pop(f.Light("It comes away",head-SZ*.2f+face*.4f,2.8f,white,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,head+face*.3f,-way,1.2f,8,ice,hit,.1f);Stagger(c,m,hit,far,.24f,.3f,.85f);HcLamp(f.Hub("Mind lamp",head+fh*1.4f),c,ice,4,.35f,.95f,1.55f);
        // Crushed, and the light goes to whoever sent the hand.
        var spent=gate+way*(Out(crush)+.5f);Pop(f.Light("Mind crushed",spent+face*.4f,2.4f,ice,Surface.Starburst,1),crush-.01f,.18f);
        for(int j=0;j<3;j++){int jj=j;var bow=(SZ*1.3f+x*(.8f*(j-1)));InkStroke(f,"Will goes home",t=>{float u=Math.Clamp((t-crush)/(home-crush),0,1);return spent.Lerp(self,u)+bow*Crest(u);},t=>(Math.Clamp(t-.1f,crush,home-.004f),Math.Clamp(t,crush+.004f,home)),face,SZ,.1f-.02f*Math.Abs(j-1),.2f,crush,home+.18f,(white,ice,violet));}
        Pop(f.Light("Will arrives",self+face*.5f,2.2f,ice,Surface.Starburst,1),home-.01f,.2f);
        return 0;
    }

    // ── Carrion Breath · the bats ────────────────────────────────────────────
    static float BatBody(Vector3 p)
    {
        float d=Egg(p,new(-.1f,0,0),new(.27f,.15f,.15f))+.008f*MathF.Sin(p.X*50)*MathF.Sin(p.Y*40+p.Z*30);d=Join(d,Egg(p,new(.2f,0,.06f),new(.14f,.12f,.115f)),.06f);d=Join(d,Egg(p,new(.32f,0,.03f),new(.07f,.06f,.05f)),.03f);
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.02f,(new(.16f,.07f*k,.13f),.055f),(new(.14f,.13f*k,.24f),.05f),(new(.1f,.15f*k,.4f),.008f)),.03f);d=Join(d,Rod(p,new(.34f,.03f*k,0),new(.36f,.03f*k,-.08f),.016f,.003f),.01f);d=Join(d,Rod(p,new(-.32f,.06f*k,-.04f),new(-.44f,.08f*k,-.1f),.03f,.012f),.03f);}
        return d;
    }
    static float BatWing(Vector3 p,int k)
    {
        // Root at Y 0, tip at 1.15. The skin hangs back between the fingers.
        float y=p.Y*k;float lead=.12f+.2f*Crest(Math.Clamp(y/.9f,0,1))-.3f*Ease(y,.6f,1.15f);float back=-.34f+.1f*y+.17f*MathF.Abs(MathF.Sin(MathF.PI*(y*2.7f+.04f)));float skin=MathF.Max(MathF.Abs(p.Z-.05f*Crest(Math.Clamp(y/1.15f,0,1)))-.015f,MathF.Max(MathF.Max(p.X-lead,back-p.X),MathF.Max(-y,y-1.14f)))*.8f;
        var wrist=new Vector3(.3f,.44f*k,.05f);float d=Join(skin,Chain(p,.02f,(new(.05f,0,0),.05f),(new(.12f,.22f*k,.04f),.036f),(wrist,.04f)),.02f);d=Join(d,Rod(p,wrist,new(.42f,.44f*k,.12f),.025f,.005f),.02f);
        foreach(var (ex,ey) in new[]{(-.14f,1.14f),(-.2f,.8f),(-.27f,.42f)})d=Join(d,Rod(p,wrist,new(ex,ey*k,.01f),.03f,.01f),.015f);return d;
    }
    float CarrionBats(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=CourtStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mouth=HcCrown(c,c.Who.Id)-SZ*.3f;var centre=c.Marks.Select(m=>HcChest(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var d=((centre-mouth)with{Z=0}).Normalized();mouth+=d*.55f;Color sick=new("a8f05a"),pale=new("f0ffd0"),deep=new("24401c"),eye=new("ff4a3a");
        var fur=Court(new("4a4460"),new("8a7a9c"),eye,1.2f,.1f,.012f);var skin=Court(new("5c4c74"),new("7ea64a"),sick,.3f,.2f,.01f,.6f);
        // The breath.
        for(int j=0;j<4;j++){int jj=j;float at=.24f+.07f*j;Fume(f,null,"Carrion breath",PuffRing,(new Color("3c5a2c"),new Color("a0d860"),new Color("e6ffa0")),.9f,at,at+.75f,t=>{float u=Ease(t,at,at+.6f);var up=(SZ-d*d.Z).Normalized();return new(Stand(d,up)*new Basis(SY,MathF.PI/2)*Basis.FromScale(Vector3.One*(.2f+.85f*u)),mouth+d*(2.6f*u)+SZ*(.15f*jj*u));},null,new Vector2(5,2));}
        Pop(f.Light("Breath starts",mouth,1.8f,sick,Surface.Starburst,.9f),.23f,.2f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row];var chest=HcChest(c,m);var crown=HcCrown(c,m);
            for(int i=0;i<3;i++){
                int id=row*3+i;float go=.3f+.045f*id;float big=(i==0?1.0f:i==1?.82f:.68f);var side=x*(i==0?.05f:i==1?.62f:-.6f);var land=chest+side+SZ*(i==0?.55f:i==1?.1f:-.22f)+fh*(i==0?.4f:.26f)-d*.18f;
                var arc=mouth.Lerp(land,.55f)+SZ*(1.7f+.35f*(id%3))+x*(.9f*((id*2%5)-2)*.5f);var leave=crown+SZ*(1.7f+.4f*i)+side*3.2f+d*.6f;
                Vector3 Fly(float t){if(t<hit)return Track(t,(go,mouth,mouth,1),(hit,land,arc,1.12f))+x*(.13f*MathF.Sin((hit-t)*17+id)*Ease(hit-t,0,.2f));float off=1.46f+.04f*i;return Track(t,(hit,land,land,1),(off,land-SZ*.06f,land,1),(1.98f,leave,land+(leave-land)*.4f+fh*1.0f,1.4f));}
                Transform3D Bat(float t){var v=Fly(t+.012f)-Fly(t-.012f);bool on=t>=hit&&t<1.46f+.04f*i;var go2=on||v.LengthSquared()<1e-6f?(d*.8f+SZ*.45f-fh*.4f).Normalized():v.Normalized();var up=(SZ-go2*go2.Z);up=up.LengthSquared()<1e-4f?fh:up.Normalized();var b=Stand(go2,up);if(t>hit-.06f&&t<1.62f+.04f*i){var cling=Stand((SZ*.95f+d*.15f-fh*.1f).Normalized(),fh);float w=Ease(t,hit-.06f,hit)*(1-Ease(t,1.46f+.04f*i,1.6f+.04f*i));b=new Basis(b.Orthonormalized().GetRotationQuaternion().Slerp(cling.Orthonormalized().GetRotationQuaternion(),w));}return Put(Fly(t),b,big);}
                Flesh(f,null,"Bat",()=>Of("court bat",BatBody,new(-.5f,-.22f,-.2f),new(.42f,.22f,.44f),.0145f,p=>{bool e=new Vector3(p.X-.29f,MathF.Abs(p.Y)-.06f,p.Z-.1f).Length()<.032f;return new(e?1:0,p.X>.1f&&p.Z>.18f||p.X>.33f?1:0,0);}),fur,go,1.99f,Bat,.06f,.16f);
                foreach(int k in new[]{-1,1})Flesh(f,null,"Bat wing",()=>Of("court bat wing "+k,p=>BatWing(p,k),k>0?new(-.4f,-.06f,-.06f):new(-.4f,-1.2f,-.06f),k>0?new(.46f,1.2f,.16f):new(.46f,.06f,.16f),.0185f,p=>{float y=p.Y*k;var w=new Vector2(.3f,.44f);var q=new Vector2(p.X,y);float vein=1;foreach(var e in new[]{new Vector2(-.14f,1.14f),new(-.2f,.8f),new(-.27f,.42f)}){var ba=e-w;float h=Math.Clamp((q-w).Dot(ba)/ba.LengthSquared(),0,1);vein=MathF.Min(vein,(q-w-ba*h).Length());}return new(vein<.022f?.35f:0,vein>.05f?1:0,0);}),skin,go,1.99f,t=>{var h=Bat(t);bool on=t>=hit&&t<1.46f+.04f*i;float beat=on?.1f+.4f*MathF.Sin(t*36+id):.15f+.85f*MathF.Sin(t*31+id*1.3f);return new(h.Basis*new Basis(SX,k*beat),h*new Vector3(-.02f,.08f*k,.04f));},.06f,.16f);
                InkStroke(f,"Bat's road",t=>Fly(t),t=>(Math.Clamp(t-.13f,go,hit-.004f),Math.Clamp(t-.03f,go+.004f,hit)),face,SZ,.07f*big,.22f,go,hit+.18f,(pale,sick,deep));
            }
            HcBurst(c,HcWorld(m),hit,3.8f,8);Pop(f.Light("Bats bite",chest+face*.6f,3.4f,pale,Surface.Starburst,1),hit-.01f,.18f);Stagger(c,m,hit,d,.26f,.24f,.85f);Spatter(f,chest+face*.2f,d,7,hit,1.0f,sick,eye);HcLamp(f.Hub("Bat lamp",chest+fh*1.0f),c,sick,4,.9f,hit-.02f,1.8f);
            Fume(f,null,"Breath settles",LowBank,(new Color("35502a"),new Color("98cc58"),new Color("e6ffa0")),.7f,hit,2.0f,t=>Put(HcFoot(c,m)+SZ*.05f,Basis.Identity,1.0f+.5f*(t-hit)));
        }
        return 0;
    }

    // ── Forget · the portrait ────────────────────────────────────────────────
    static float GiltFrame(Vector3 p)
    {
        float Y=MathF.Abs(p.Y),Z=MathF.Abs(p.Z);float box=MathF.Max(Y-1.0f,Z-1.26f);float d=MathF.Max(MathF.Max(box,-(box+.21f)),MathF.Abs(p.X)-.055f);float ridge=MathF.Abs(box+.06f)-.04f;d=Join(d,MathF.Max(ridge,MathF.Abs(p.X-.03f)-.075f),.02f);float bead=Y-1.0f>Z-1.26f?p.Z:p.Y;d=Join(d,MathF.Max(MathF.Abs(box+.17f)-.035f,MathF.Abs(p.X-.03f)-.06f-.02f*MathF.Sin(bead*34)),.01f);
        foreach(int j in new[]{-1,1})foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(.05f,.98f*j,1.24f*k),new(.1f,.2f,.2f)),.05f);d=Join(d,Chain(p,.02f,(new(.06f,.9f*j,1.3f*k),.06f),(new(.06f,1.16f*j,1.36f*k),.05f),(new(.05f,1.22f*j,1.58f*k),.01f)),.03f);}
        d=Join(d,Egg(p,new(.05f,0,1.34f),new(.1f,.3f,.17f)),.05f);foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.02f,(new(.05f,.18f*k,1.4f),.07f),(new(.05f,.42f*k,1.58f),.05f),(new(.05f,.34f*k,1.82f),.008f)),.03f);return d;
    }
    static float BurntCanvas(Vector3 p,int k)
    {
        float d=MathF.Max(MathF.Max(MathF.Abs(p.Y)-.83f,MathF.Abs(p.Z)-1.09f),MathF.Abs(p.X)-.022f);if(k>0){float a=MathF.Atan2(p.Z-.32f,p.Y);d=MathF.Max(d,(.02f+.235f*k+.07f*MathF.Sin(a*5+k)+.05f*MathF.Sin(a*11+k*2)-new Vector2(p.Y,p.Z-.32f).Length())*.8f);}return d;
    }
    static Color Sitter(Vector3 p,int k)
    {
        // Head and shoulders in a cloak, before a gold sky.
        float y=p.Y,z=p.Z;float head=new Vector2(y/.25f,(z-.34f)/.32f).Length();float hair=new Vector2(y/.3f,(z-.42f)/.34f).Length();bool face=head<1&&z<.52f;bool cap=hair<1&&!face;bool cloak=z<.06f&&MathF.Abs(y)<.24f+.42f*Ease(-z,-.06f,.5f);bool neck=z<.14f&&z>-.1f&&MathF.Abs(y)<.11f;bool eyes=face&&MathF.Abs(MathF.Abs(y)-.1f)<.045f&&MathF.Abs(z-.36f)<.025f;bool mouth=face&&MathF.Abs(y)<.07f&&MathF.Abs(z-.17f)<.015f;bool clasp=new Vector2(y,z+.12f).Length()<.07f;
        float glow=clasp?.6f:0;if(k>0){float a=MathF.Atan2(z-.32f,y);float r=new Vector2(y,z-.32f).Length()-(.02f+.235f*k+.07f*MathF.Sin(a*5+k)+.05f*MathF.Sin(a*11+k*2));if(r<.05f)return new(1,0,0);if(r<.12f)return new(0,0,.9f);}
        return new(glow,cloak&&!neck&&!clasp?1:0,eyes||mouth?.95f:cap?.72f:face||neck?0:.22f+.12f*MathF.Sin(y*5+z*3));
    }
    float BurntPortrait(Casting c)
    {
        c.Beats(.7f,1.3f,1.86f,2.62f);
        const float hit=1.6f,gone=1.14f;
        var f=WakeRoom(c,2.8f);var s=CourtStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color fire=new("ff7a24"),pale=new("fff2c8"),deep=new("5a1408");
        var gilt=Court(new("e0a94a"),new("fff0b0"),fire,.35f,.15f,.02f,1.4f);var paint=Court(new("f0c98c"),new("3a6ab8"),fire,1.3f,.05f,.006f);
        var hang=foot+far*1.78f+SZ*1.95f+fh*.1f;var look=Stand((fh*.94f-far*.2f+SZ*.12f).Normalized(),SZ);var across=look.Y;var top=crown+SZ*1.75f;float rest=chest.Z*.92f;var worn=chest with{Z=rest};
        float Flat(float t)=>Ease(t,1.24f,1.44f);Vector3 At(float t){if(t<hit)return Track(t,(.06f,hang+SZ*.7f,hang,1),(.26f,hang,hang,1),(1.22f,hang,hang,1),(1.46f,top,hang+SZ*1.6f,1.1f),(hit,worn,top,1.9f));return worn+SZ*(.05f*MathF.Sin((t-hit)*30)*MathF.Exp(-8*(t-hit)))-SZ*(.3f*Ease(t,2.1f,2.5f));}
        Transform3D Frame(float t){float sway=.12f*MathF.Sin((t-.1f)*9)*MathF.Exp(-2.4f*t);var b=new Basis(across,-1.571f*Flat(t))*new Basis(fh,sway)*look;b=new Basis(far,.16f*Ease(t,hit,hit+.06f))*new Basis(fh,-.12f*Ease(t,hit,hit+.06f))*b;return Put(At(t),b,.96f);}
        Flesh(f,null,"Gilt frame",()=>Of("court gilt frame",GiltFrame,new(-.1f,-1.3f,-1.64f),new(.2f,1.3f,1.88f),.0315f,p=>{float box=MathF.Max(MathF.Abs(p.Y)-1.0f,MathF.Abs(p.Z)-1.26f);bool corner=new Vector2(MathF.Abs(p.Y)-.98f,MathF.Abs(p.Z)-1.24f).Length()<.12f;return new(corner&&p.X>.1f?.9f:0,MathF.Abs(box+.17f)<.05f||MathF.Abs(box+.06f)<.03f?1:0,MathF.Abs(box+.115f)<.022f?.6f:0);}),gilt,.06f,2.54f,Frame,.12f,.34f,(q,t)=>q.SetShaderParameter("ember",.3f+1.0f*Ease(t,.9f,1.2f)*(1-Ease(t,2.0f,2.4f))));
        for(int j=0;j<=5;j++){int k=j;float from=k==0?.08f:.7f+.095f*(k-1),until=.7f+.095f*k;Flesh(f,null,"Painted canvas",()=>Of("court canvas "+k,p=>BurntCanvas(p,k),new(-.05f,-.88f,-1.14f),new(.05f,.88f,1.14f),.0215f,p=>Sitter(p,k)),paint,from,until+.012f,Frame,k==0?.12f:.005f,k==5?.08f:.005f);}
        // It starts at the forehead.
        var brow=hang+SZ*.34f+fh*.12f;Pop(f.Light("It catches",brow+face*.2f,1.6f,pale,Surface.Starburst,1),.66f,.2f);HcLamp(f.Hub("Portrait lamp",hang+fh*1.2f),c,fire,4,1.0f,.68f,1.3f);
        for(int j=0;j<8;j++){int jj=j;float a=j*.785f,at=.72f+.05f*j;var o=across*MathF.Cos(a)+SZ*MathF.Sin(a);float r=.2f+.1f*j;var root=brow+o*MathF.Min(r,.75f);InkStroke(f,"Paint burns",t=>{float u=Math.Clamp((t-at)/.1f,0,1);return root+SZ*(.55f*u)+across*(.09f*MathF.Sin(t*19+jj)*u);},t=>(at,Math.Clamp(t,at+.004f,at+.1f)),face,x,.13f,1.6f,at,at+.42f,(new Color("ffc04a"),fire,deep));}
        for(int j=0;j<9;j++){var from=brow+across*(.16f*(j%5-2))+SZ*(.1f*(j%3));var ash=LeafBit(f,"Burnt scrap",from,SZ.Rotated(face,j),.12f,.2f,j%3==0?fire:new Color("5a4a40"),Surface.Fracture);Arc(ash,from,from+across*(.35f*(j%5-2))+SZ*(1.2f+.1f*j),.2f,8);ash.SwingDegrees=200;Brief(ash,.84f+.04f*j,.6f);}
        if(!s.Clean){HcGrow(f.Light("What was kept",chest+face*.2f,2.5f,LionGold,Surface.Corona,.7f),.14f,.2f,gone,.03f);Pop(f.Light("It goes with the paint",chest+face*.4f,2.6f,LionGold,Surface.Starburst,1),gone-.01f,.18f);for(int j=0;j<7;j++){var o=x.Rotated(face,j*.898f);var bit=Lit(f.Limb("Ward scrap",chest+o*.4f,chest+o*.66f,.14f,LionGold,Surface.Mint,kind:Shape.Cone),.6f);Arc(bit,chest+o*.5f,(foot+o*(1.0f+.1f*j))with{Z=.06f},.5f,8);Brief(bit,gone+.005f*j,.45f);}}
        // Then the frame.
        InkStroke(f,"Frame comes down",t=>At(t),t=>(Math.Clamp(t-.12f,1.3f,hit-.004f),Math.Clamp(t,1.304f,hit)),face,x,.13f,.25f,1.3f,hit+.2f,(pale,fire,deep));
        HcBurst(c,HcWorld(m),hit,4.8f,11);Pop(f.Light("Frame lands",worn+face*.8f,4.0f,pale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,worn+face*.4f,SZ,1.5f,10,fire,hit,.11f);Heave(c,m,hit,0,far,.2f,.14f,1.0f);HcLamp(f.Hub("Frame lamp",worn+fh*1.0f+SZ*.6f),c,fire,5,1.5f,hit-.02f,2.3f);TurfKick(f,foot,hit+.02f,8,1.0f);
        for(int j=0;j<4;j++){int jj=j;var p=new Vector3(.1f,j<2?(j==0?-.9f:.9f):(j==2?-.5f:.55f),j<2?(j==0?.3f:-.4f):(j==2?1.15f:-1.15f));InkStroke(f,"Frame burns",t=>{float u=Math.Clamp((t-hit)/.1f,0,1);return Frame(MathF.Max(t,hit))*p+SZ*(.42f*u)+x*(.06f*MathF.Sin(t*17+jj)*u);},t=>(hit,Math.Clamp(t,hit+.004f,hit+.1f)),face,x,.12f,2f,hit,2.42f,(new Color("ffc04a"),fire,deep));}
        return 0;
    }

    // ── Stolen Will · the standing glass ─────────────────────────────────────
    static float GlassEdge(Vector3 p)=>(new Vector2(p.Y/.7f,p.Z/1.08f).Length()-1)*.78f;
    static float StandingFrame(Vector3 p)
    {
        // The glass is centred on the origin. The feet are at Z -1.62.
        float e=GlassEdge(p);float a=MathF.Atan2(p.Z,p.Y);float d=MathF.Sqrt(e*e+p.X*p.X)-.085f-.018f*MathF.Cos(a*16);d=Join(d,Egg(p,new(0,0,1.2f),new(.1f,.2f,.15f)),.05f);
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(0,.1f*k,1.24f),.08f),(new(0,.36f*k,1.36f),.06f),(new(0,.44f*k,1.58f),.045f),(new(0,.36f*k,1.78f),.008f)),.04f);d=Join(d,Chain(p,.04f,(new(0,.98f*k,.5f),.03f),(new(0,.94f*k,.2f),.07f),(new(0,.96f*k,-.5f),.06f),(new(0,.86f*k,-1.3f),.08f)),.03f);d=Join(d,Rod(p,new(0,.76f*k,0),new(0,.98f*k,0),.06f,.09f),.03f);foreach(int j in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(0,.86f*k,-1.28f),.08f),(new(.3f*j,.9f*k,-1.4f),.07f),(new(.52f*j,.92f*k,-1.58f),.08f)),.05f);}
        return Join(d,Rod(p,new(0,-.86f,-1.26f),new(0,.86f,-1.26f),.05f,.05f),.04f);
    }
    static float StolenShade(Vector3 p)
    {
        // A likeness with no features. It thins to a tail below.
        float d=Egg(p,new(.02f,0,.5f),new(.2f,.19f,.24f));d=Join(d,Rod(p,new(0,0,.3f),new(0,0,.1f),.09f,.12f),.06f);d=Join(d,Egg(p,new(0,0,.02f),new(.17f,.4f,.2f)),.08f);d=Join(d,Chain(p,.06f,(new(0,0,-.05f),.26f),(new(0,.04f,-.4f),.17f),(new(0,-.05f,-.75f),.1f),(new(0,.06f,-1.02f),.02f)),.1f);foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(.02f,.36f*k,.04f),.09f),(new(.16f,.46f*k,-.2f),.07f),(new(.42f,.36f*k,-.12f),.055f),(new(.56f,.32f*k,-.06f),.05f)),.05f);return d+.012f*MathF.Sin(p.Z*16+p.Y*4);
    }
    float StandingGlass(Casting c)
    {
        c.Beats(.66f,1.3f,1.86f,2.62f);
        const float blow=.5f,hit=1.6f,home=1.94f;
        var f=WakeRoom(c,2.8f);var s=CourtStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var hurt=HcChest(c,c.Who.Id);var d=((foot-HcFoot(c,c.Who.Id))with{Z=0}).Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();Color aqua=new("6cd6ff"),white=new("f0fcff"),deep=new("123a5c"),foe=new("ff6a4a");
        InkStroke(f,"Foe's answer",t=>{float u=Math.Clamp((t-.24f)/(blow-.24f),0,1);return chest.Lerp(hurt,u)+SZ*(.9f*Crest(u));},t=>(Math.Clamp(t-.12f,.24f,blow-.004f),Math.Clamp(t,.244f,blow)),face,SZ,.1f,.2f,.24f,blow+.16f,(new Color("ffd8c0"),foe,new Color("5a140c")));HcBurst(c,HcWorld(c.Who.Id),blow,3.0f,7);Pop(f.Light("The lord is hit",hurt+face*.6f,2.8f,foe,Surface.Starburst,1),blow-.01f,.18f);Stagger(c,c.Who.Id,blow,-d,.2f,.16f,.6f);
        var silver=Court(new("a8b4d0"),new("f0e0a8"),aqua,.4f,.15f,.02f,1.4f,.2f);var shade=Court(new("5cb8e8"),new("d8f6ff"),aqua,.9f,.1f,.03f,1.6f);
        var spot=foot+far*1.72f+fh*.05f+SZ*1.86f;var look=Stand((fh*.86f-far*.5f).Normalized(),SZ);const float size=1.08f;
        Transform3D Glass(float t)=>Put(spot-SZ*(3.4f*(1-Ease(t,.62f,.92f))),look*new Basis(SY,-.08f*Tug(t,hit,.6f)),size);
        Flesh(f,null,"Standing glass",()=>Of("court standing frame",StandingFrame,new(-.64f,-1.08f,-1.72f),new(.64f,1.08f,1.82f),.0325f,p=>{float a=MathF.Atan2(p.Z,p.Y);bool ring=MathF.Abs(GlassEdge(p))<.1f;return new(p.Z>1.08f&&p.Z<1.3f&&MathF.Abs(p.Y)<.08f&&p.X>.05f?1:0,ring&&MathF.Cos(a*16)>.2f||p.Z>1.5f||p.Z<-1.5f?1:0,0);}),silver,.6f,2.62f,Glass,.05f,.36f);GraveDust(f,spot with{Z=0},.64f,1.0f,aqua);HcGrow(f.Floor("Glass stands",(spot with{Z=.05f}),2.2f,SodDark,Surface.Fracture,1),.62f,.12f,2.5f,.35f);
        foreach(bool dead in new[]{false,true})Flesh(f,null,dead?"Blind glass":"Living glass",()=>Of("court glass "+dead,p=>MathF.Max(GlassEdge(p)+.03f,MathF.Abs(p.X)-.03f),new(-.06f,-.72f,-1.1f),new(.06f,.72f,1.1f),.0245f,p=>{var q=new Vector2(p.Y-.05f,p.Z-.2f);float a=MathF.Atan2(q.Y,q.X),r=q.Length();if(dead){float crack=MathF.Abs(MathF.Sin(a*3.5f+.35f*MathF.Sin(r*13)))*r;bool web=MathF.Abs(r-.32f-.05f*MathF.Sin(a*6))<.012f&&MathF.Sin(a*2)>0;return new(crack<.016f+.01f*r||r<.05f||web?.9f:0,0,.55f);}float streak=MathF.Abs(Frac((p.Y+p.Z*.7f)*1.1f+.2f)-.5f);return new(GlassEdge(p)>-.12f?.55f:.12f,streak<.07f||streak is >.12f and <.15f?1:0,0);}),dead?Court(new("35425e"),new("6a7c9c"),aqua,1.0f,.1f,.01f):Court(new("3f86b8"),new("bfeaff"),aqua,.8f,.1f,.006f),dead?hit:.6f,dead?2.6f:hit+.012f,Glass,dead?.005f:.05f,dead?.34f:.005f);
        // The likeness looks out, leans out, and is taken.
        var inside=new Vector3(-.13f,0,-.05f);Vector3 Shade(float t){var g=Glass(t);var a=g*(inside+new Vector3(.34f*Ease(t,1.0f,1.3f)+.5f*Ease(t,1.36f,hit),0,0));if(t<hit)return a;var b=hurt+SZ*.3f;float u=Math.Clamp((t-hit)/(home-hit),0,1);u=u*u*(3-2*u);return a.Lerp(b,u)+(SZ*1.5f+fh*.6f)*Crest(u);}
        Flesh(f,null,"Stolen likeness",()=>Of("court shade",StolenShade,new(-.3f,-.62f,-1.1f),new(.68f,.62f,.8f),.0245f,p=>new(MathF.Abs(MathF.Sin(p.Z*9+p.Y*5+p.X*4))<.09f?.8f:p.Z<-.5f?.4f:.05f,p.Z>.1f&&p.X>.02f?1:0,0)),shade,.86f,home+.02f,t=>{var way=(hurt-Glass(hit).Origin).Normalized();var b=look;if(t>hit){float u=Ease(t,hit,hit+.12f);var up=way.Lerp(SZ,.1f).Normalized();var side=fh.Cross(up).Normalized();b=new Basis(look.GetRotationQuaternion().Slerp(new Basis(side.Cross(up)*-1,side,up).Orthonormalized().GetRotationQuaternion(),u));}float grow=1-.7f*Ease(t,home-.14f,home);return new(b*new Basis(SX,.08f*MathF.Sin(t*11))*Basis.FromScale(new Vector3(1,1,1+.3f*Ease(t,hit,hit+.15f))*(.92f*grow)),Shade(t));},.16f,.04f,(q,t)=>q.SetShaderParameter("ember",.5f+1.0f*Ease(t,1.3f,hit)));
        InkStroke(f,"Likeness taken",t=>Shade(t),t=>(Math.Clamp(t-.2f,hit,home-.004f),Math.Clamp(t-.02f,hit+.004f,home)),face,SZ,.13f,.25f,hit,home+.2f,(white,aqua,deep));
        for(int j=0;j<4;j++){int jj=j;var at=chest+x*(.18f*(j-1.5f))+SZ*(.2f*(j%2))+face*.2f;InkStroke(f,"Tie to the glass",t=>{float u=Math.Clamp((t-1.12f-.03f*jj)/.24f,0,1);return at.Lerp(Shade(MathF.Min(t,hit))+SZ*.1f,u)+SZ*(.18f*(jj-1.5f)*Crest(u));},t=>(1.12f+.03f*jj,Math.Clamp(t,1.124f+.03f*jj,1.36f+.03f*jj)),face,SZ,.05f,1.2f,1.12f,hit+.06f,(white,aqua,deep));}
        HcBurst(c,HcWorld(m),hit,4.4f,9);Pop(f.Light("Glass breaks",Glass(hit).Origin+fh*.4f,3.6f,white,Surface.Starburst,1),hit-.01f,.2f);Pop(f.Light("Will goes",chest+face*.6f,3.0f,aqua,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,Glass(hit).Origin+fh*.3f,-far*.4f+fh,1.4f,10,aqua,hit,.12f);Stagger(c,m,hit,far,.3f,.26f,.95f);HcLamp(f.Hub("Glass lamp",spot+fh*1.3f-SZ*.4f),c,aqua,5,1.0f,.8f,2.3f);
        Pop(f.Light("Will is his",hurt+face*.6f,3.0f,white,Surface.Starburst,1),home-.01f,.2f);
        return 0;
    }

    // ── Night Terrors · the mare ─────────────────────────────────────────────
    static float NightMare(Vector3 p)
    {
        // Chest at the ground, head up and forward along +X. Its eyes are blind.
        float d=Chain(p,.16f,(new(-.5f,0,-.35f),.42f),(new(-.2f,0,.1f),.43f),(new(.02f,0,.72f),.3f),(new(.22f,0,1.28f),.215f),(new(.3f,0,1.56f),.19f));d=Join(d,Rod(p,new(.28f,0,1.62f),new(.95f,0,1.22f),.195f,.115f),.08f);d=Join(d,Egg(p,new(.42f,0,1.42f),new(.24f,.13f,.2f)),.06f);d=Join(d,Egg(p,new(.98f,0,1.2f),new(.14f,.12f,.12f)),.04f);d=Join(d,Rod(p,new(.5f,0,1.28f),new(.9f,0,1.06f),.09f,.06f),.03f);
        foreach(int k in new[]{-1,1}){d=Bite(d,Egg(p,new(1.06f,.085f*k,1.24f),new(.05f,.05f,.04f)),.01f);d=Join(d,Chain(p,.02f,(new(.2f,.1f*k,1.76f),.06f),(new(.14f,.14f*k,1.92f),.055f),(new(.18f,.13f*k,2.1f),.008f)),.03f);d=Join(d,Egg(p,new(.5f,.15f*k,1.56f),new(.065f,.05f,.055f)),.015f);d=Join(d,Rod(p,new(.56f,.13f*k,1.4f),new(.9f,.09f*k,1.24f),.035f,.02f),.03f);}
        for(int j=0;j<10;j++){float u=j/9f;int side=(j%3)-1;var at=new Vector3(.26f-.55f*u*u-.06f*u,.03f*side,1.78f-1.45f*u);float l=.75f+.2f*(j%2);d=Join(d,Chain(p,.03f,(at,.085f),(at+new Vector3(-.28f*l,.1f*side,.14f),.075f),(at+new Vector3(-.6f*l,.2f*side,.08f),.05f),(at+new Vector3(-.95f*l,.24f*side,-.12f+.1f*(j%2)),.008f)),.025f);}
        d=Join(d,Chain(p,.02f,(new(.24f,0,1.8f),.06f),(new(.42f,.05f,1.84f),.05f),(new(.62f,.07f,1.66f),.008f)),.02f);
        return d;
    }
    static float MareLeg(Vector3 p)
    {
        float d=Chain(p,.05f,(default,.17f),(new(.34f,0,.1f),.12f),(new(.56f,0,.12f),.1f),(new(.66f,0,-.18f),.065f),(new(.7f,0,-.46f),.075f),(new(.76f,0,-.58f),.06f));return Join(d,MathF.Max(Rod(p,new(.76f,0,-.58f),new(.84f,0,-.78f),.075f,.125f),-(p.Z+.76f)-.02f),.02f);
    }
    float RearingMare(Casting c)
    {
        c.Beats(.7f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=CourtStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color green=new("7cf0a0"),pale=new("eafff0"),deep=new("0e3a28");
        var coat=Court(new("454a68"),new("2c3148"),new("4fd68c"),1.0f,.25f,.012f,1.2f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);float lag=.05f*row;var pool=foot+far*1.42f-fh*.12f;pool.Z=0;var way=(-far+fh*.3f).Normalized();const float size=.98f;
            // The shadow runs out from under them and something stands up in it.
            var hole=HcGrow(f.Floor("Shadow leaves them",foot.Lerp(pool,.55f)+SZ*.04f,3.6f,new Color("0a1016"),Surface.Smoke,1),.1f+lag,.4f,2.6f,.4f);HcGrow(f.Floor("Shadow edge",pool+SZ*.06f,2.6f,green,Surface.Wave,.8f),.3f+lag,.3f,2.5f,.4f);HcGrow(f.Floor("Broken turf",pool+SZ*.05f,2.5f,SodDark,Surface.Fracture,1),.44f+lag,.14f,2.6f,.35f);GraveDust(f,pool,.5f+lag,1.2f,green);TurfKick(f,pool,.52f+lag,10,1.1f);
            float Pitch(float t)=>-.3f*Ease(t,.5f+lag,.8f)-.42f*Ease(t,.86f+lag,1.3f)+1.02f*Ease(t,1.42f,hit)-.24f*Ease(t,1.7f,1.95f)+.05f*MathF.Sin(t*9);
            float Rise(float t)=>-2.7f*(1-Ease(t,.42f+lag,.82f+lag))+.42f*Ease(t,.9f,1.3f)-.34f*Ease(t,1.42f,hit)-2.6f*Ease(t,2.2f,2.62f);
            Transform3D Mare(float t)=>Put(pool+SZ*(.12f+Rise(t))+way*(.3f*Ease(t,1.42f,hit)-.12f*Ease(t,1.0f,1.3f)),Stand(way,SZ)*new Basis(SY,Pitch(t)),size);
            Flesh(f,null,"Night mare",()=>Of("court mare",NightMare,new(-1.6f,-.52f,-.9f),new(1.2f,.52f,2.16f),.0315f,p=>{bool eye=new Vector3(p.X-.5f,MathF.Abs(p.Y)-.17f,p.Z-1.56f).Length()<.065f;bool nose=new Vector2(p.X-1.07f,p.Z-1.24f).Length()<.05f&&MathF.Abs(p.Y)>.04f;float neck=.24f-.62f*Math.Clamp((1.74f-p.Z)/1.35f,0,1)*Math.Clamp((1.74f-p.Z)/1.35f,0,1);bool mane=p.X<neck-.13f&&p.Z>.28f&&MathF.Abs(p.Y)<.24f;return new(eye||nose?1:mane?Math.Clamp((neck-.13f-p.X)/.5f,.25f,.95f):0,0,p.Z>1.55f||p.X>.8f?0:.1f);}),coat,.42f+lag,2.62f,Mare,.06f,.3f,(q,t)=>q.SetShaderParameter("ember",.6f+.9f*Near(MathF.Abs(t-hit),.4f)));
            foreach(int k in new[]{-1,1})Flesh(f,null,"Mare's foreleg",()=>Of("court mare leg",MareLeg,new(-.2f,-.2f,-.92f),new(1.0f,.2f,.28f),.0265f,p=>new(p.Z<-.6f?.45f:p.Z<-.42f&&p.X>.6f?.25f:0,0,0)),coat,.42f+lag,2.62f,t=>{var h=Mare(t);float paw=t<1.42f?.32f*MathF.Sin(t*15+k*1.2f)*Ease(t,.9f,1.1f):0;return new(h.Basis*new Basis(SY,-.55f*Ease(t,.86f+lag,1.2f)+.95f*Ease(t,1.42f,hit)+paw),h*new Vector3(.1f,.27f*k,.22f));},.06f,.3f);
            InkStroke(f,"Hooves come down",t=>Mare(t)*new Vector3(1.0f,0,1.0f),t=>(Math.Clamp(t-.12f,1.4f,hit-.004f),Math.Clamp(t,1.404f,hit)),face,SZ,.15f,.3f,1.4f,hit+.2f,(pale,green,deep));
            for(int j=0;j<2;j++){int jj=j;float at=1.02f+.02f*j;InkStroke(f,"Mare's breath",t=>{var h=Mare(MathF.Min(t,at+.24f));float u=Math.Clamp((t-at)/.24f,0,1);return h*new Vector3(1.1f,.09f*(jj*2-1),1.22f)+way*(.75f*u)-SZ*(.2f*u*u)+SZ.Cross(way)*(.22f*(jj*2-1)*u);},t=>(at,Math.Clamp(t,at+.004f,at+.24f)),face,SZ,.11f,.4f,at,at+.5f,(pale,green,deep));}
            HcBurst(c,HcWorld(m),hit,4.6f,11);Pop(f.Light("Hooves land",chest+far*.2f+face*.7f,3.8f,pale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.3f,-far,1.4f,9,green,hit,.11f);Stagger(c,m,hit,-far,.34f,.3f,1.0f);HcLamp(f.Hub("Mare lamp",pool+fh*1.4f+SZ*1.5f),c,green,5,.5f,.6f,2.4f);
        }
        return 0;
    }

    // ── Pale Covenant · the contract ─────────────────────────────────────────
    static float ContractSheet(Vector3 p)
    {
        // It hangs from Z 0 to -2.2.
        float fold=.035f*MathF.Sin(p.Z*4.2f)+.02f*MathF.Sin(p.Y*3+p.Z*2);return MathF.Max(MathF.Abs(p.X-fold)-.024f,MathF.Max(MathF.Abs(p.Y)-1.18f-.012f*MathF.Sin(p.Z*21)-.01f*MathF.Sin(p.Z*47),MathF.Max(p.Z,-2.2f-p.Z)))*.8f;
    }
    static float ContractRod(Vector3 p)
    {
        float d=Rod(p,new(0,-1.3f,0),new(0,1.3f,0),.13f,.13f);foreach(int k in new[]{-1,1}){d=Join(d,Hoop(p,new(0,1.24f*k,0),SY,.13f,.045f),.02f);d=Join(d,Rod(p,new(0,1.3f*k,0),new(0,1.46f*k,0),.06f,.08f),.03f);d=Join(d,Egg(p,new(0,1.58f*k,0),new(.13f,.15f,.13f)),.03f);d=Join(d,Rod(p,new(0,1.7f*k,0),new(0,1.84f*k,0),.05f,.008f),.03f);}return d;
    }
    static float CourtPen(Vector3 p)
    {
        // The nib is at the origin and the plume rises to Z 1.7.
        float bow=.2f*MathF.Pow(Math.Clamp(p.Z/1.7f,0,1),2);float d=Chain(p,.02f,(default,.006f),(new(0,.0f,.16f),.034f),(new(0,.04f,.8f),.03f),(new(0,.2f,1.7f),.008f));float u=(p.Z-.42f)/1.3f;float w=u is >0 and <1?.27f*MathF.Pow(MathF.Sin(MathF.PI*MathF.Pow(u,.7f)),.6f):-.1f;float off=p.Y-bow;return Join(d,MathF.Max(MathF.Abs(p.X-.03f*MathF.Sin(off*16))-.014f,MathF.Abs(off)-w+.03f*MathF.Abs(MathF.Sin(p.Z*13+MathF.Abs(off)*7)))*.7f,.02f);
    }
    static float SealRosette(Vector3 p)
    {
        var q=new Vector2(p.Y,p.Z);float r=q.Length(),a=MathF.Atan2(p.Z,p.Y);float d=MathF.Max(r-.3f-.03f*MathF.Cos(a*14),MathF.Abs(p.X)-.045f)*.8f;d=Join(d,Hoop(p,new(.04f,0,0),SX,.2f,.028f),.01f);d=Join(d,MathF.Max(MathF.Max(MathF.Abs(p.Y)-.045f,MathF.Abs(p.Z)-.14f),MathF.Abs(p.X-.05f)-.03f),.01f);d=Join(d,MathF.Max(MathF.Max(MathF.Abs(p.Z-.04f)-.035f,MathF.Abs(p.Y)-.11f),MathF.Abs(p.X-.05f)-.03f),.01f);
        foreach(int k in new[]{-1,1}){float c=MathF.Abs(p.Y-.14f*k-.12f*k*(-p.Z-.2f))-.085f;d=Math.Min(d,MathF.Max(MathF.Max(c,MathF.Abs(p.X+.03f)-.018f),MathF.Max(p.Z+.18f,-.72f+.09f*MathF.Abs(c+.085f)/.085f-p.Z))*.8f);}return d;
    }
    float PaleContract(Casting c)
    {
        c.Beats(.68f,1.32f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=CourtStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color gold=new("ffce5c"),white=new("fffaf0"),amber=new("ff9e30"),brown=new("5a3a10");
        var vellum=Court(new("d8b878"),new("4a2c18"),gold,.4f,.15f,.006f,.5f);var ivory=Court(new("cbb48c"),new("d09a3c"),gold,.3f,.15f,.015f,.6f);var seal=Court(new("f0b83c"),new("d8344a"),gold,.6f,.1f,.012f);
        var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();var mid=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;mid.Z=0;var top=mid-fh*2.7f+SZ*4.95f;var look=Stand((fh+SZ*.22f).Normalized(),(SZ-fh*.22f).Normalized());const float size=1.0f;
        float Down(float t)=>.04f+.96f*Ease(t,.24f,.66f)-.9f*Ease(t,2.24f,2.56f);
        Transform3D Sheet(float t)=>new(look*Basis.FromScale(new Vector3(1,1,Down(t))*size),top);
        foreach(bool foot in new[]{false,true})Flesh(f,null,foot?"Lower rod":"Upper rod",()=>Of("court contract rod",ContractRod,new(-.2f,-1.88f,-.2f),new(.2f,1.88f,.2f),.0265f,p=>new(0,MathF.Abs(p.Y)>1.19f?1:0,MathF.Abs(MathF.Sin(p.Y*20))<.08f&&MathF.Abs(p.Y)<1.1f?.4f:0)),ivory,.06f,2.66f,t=>foot?Put(top+look*new Vector3(.02f,0,-2.2f*Down(t)*size),look*new Basis(SY,-14*Down(t)),size):Put(top,look,size),.12f,.3f);
        Flesh(f,null,"Contract",()=>Of("court contract",ContractSheet,new(-.1f,-1.24f,-2.24f),new(.1f,1.24f,.04f),.0215f,p=>{
            float y=p.Y,z=-p.Z;bool text=false;if(z is >.62f and <1.5f&&MathF.Abs(y)<.98f){float row=Frac((z-.62f)/.147f);int n=(int)((z-.62f)/.147f);float word=MathF.Sin(y*17+n*2.1f)+.6f*MathF.Sin(y*31+n*4.7f);text=row is >.25f and <.62f&&word>-.55f&&y<(n%3==2?.35f:.98f)&&!(n<2&&y<-.6f);}
            bool initial=z is >.6f and <.9f&&y is >-.98f and <-.66f;bool head=MathF.Abs(z-.34f)<.1f&&MathF.Abs(y)<.62f&&MathF.Sin(y*23)>-.35f;bool rule=MathF.Abs(z-1.86f)<.014f&&y is >-.95f and <.35f;bool edge=MathF.Abs(y)>1.08f&&MathF.Abs(y)<1.12f;return new(initial||head?.8f:0,text||rule||edge?1:0,0);}),vellum,.2f,2.62f,Sheet,.06f,.26f,(q,t)=>q.SetShaderParameter("ember",.25f+.6f*Near(MathF.Abs(t-hit),.45f)));
        // It is read down, then signed.
        Vector3 On3(float y,float z)=>top+look*new Vector3(.09f,y,-z)*size;
        Vector3 Sign(float t){float u=Math.Clamp((t-.98f)/.42f,0,1);float y=-.86f+1.1f*u;return On3(y,1.76f-.13f*MathF.Sin(u*19)*(1-.5f*u)-.05f*MathF.Sin(u*7));}
        InkStroke(f,"Signature",Sign,t=>(.98f,Math.Clamp(t,.984f,1.4f)),look.X,look.Z,.06f,3f,.98f,2.3f,(amber,new Color("c86a10"),brown));
        Vector3 Nib(float t){var rest=On3(-1.0f,1.0f)+fh*.4f;var tip=Sign(t);return t<.98f?Track(t,(.62f,rest+SZ*.9f,rest,1),(.86f,rest,rest,1),(.98f,Sign(.98f),rest,1)):t<1.4f?tip:tip.Lerp(On3(.9f,1.0f)+fh*.6f+SZ*.6f,Ease(t,1.42f,1.7f));}
        Flesh(f,null,"Court pen",()=>Of("court pen",CourtPen,new(-.08f,-.34f,-.03f),new(.08f,.54f,1.74f),.0185f,p=>{float bow=.2f*MathF.Pow(Math.Clamp(p.Z/1.7f,0,1),2);return new(p.Z<.1f?1:0,p.Z>.42f&&MathF.Abs(p.Y-bow)>.03f&&MathF.Sin(p.Z*13+MathF.Abs(p.Y-bow)*7)>.6f?1:0,0);}),Court(new("8c2038"),new("3a0c1c"),gold,.45f,.1f,.012f,.6f),.62f,1.82f,t=>Put(Nib(t),look*new Basis(SX,-.38f+.12f*MathF.Sin(t*38)*(t is >.98f and <1.4f?1:0)),1.0f),.1f,.16f);
        Pop(f.Light("Pen touches",Sign(.98f)+face*.2f,1.0f,white,Surface.Starburst,1),.97f,.14f);
        // Sealed.
        var stamp=On3(.76f,1.78f);Flesh(f,null,"Great seal",()=>Of("court rosette",SealRosette,new(-.08f,-.4f,-.78f),new(.1f,.4f,.36f),.0165f,p=>{var q=new Vector2(p.Y,p.Z);bool mark=p.X>.05f&&(MathF.Abs(p.Y)<.05f&&MathF.Abs(p.Z)<.15f||MathF.Abs(p.Z-.04f)<.04f&&MathF.Abs(p.Y)<.12f);return new(mark?1:0,p.Z<-.3f?1:0,q.Length() is >.22f and <.25f?.4f:0);}),seal,1.44f,2.56f,t=>Put(stamp+look.X*(1.3f*(1-Ease(t,1.44f,hit))*(1-Ease(t,1.44f,hit))+.03f),look*new Basis(SX,-.16f),1.35f),.05f,.26f);
        Pop(f.Light("Sealed",stamp+face*.4f,3.0f,white,Surface.Starburst,1),hit-.01f,.2f);Pop(f.Light("Contract lit",On3(0,1.1f)-look.X*.4f,5.0f,gold,Surface.Corona,.45f),hit-.01f,.4f);HcLamp(f.Hub("Contract lamp",On3(0,1.1f)+fh*1.6f),c,gold,6,.15f,.5f,2.4f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=feet[row];var chest=HcChest(c,m);var crown=HcCrown(c,m);float tall=Math.Clamp(crown.Z,1.1f,2.5f);float girth=Math.Clamp(tall*.48f,.78f,1.1f);
            InkStroke(f,"Clause goes out",t=>{float u=Math.Clamp((t-hit)/.16f,0,1);return stamp.Lerp(chest,u)+SZ*(.8f*Crest(u))+x*(.5f*(rr-1)*Crest(u));},t=>(Math.Clamp(t-.1f,hit,hit+.156f),Math.Clamp(t,hit+.004f,hit+.16f)),face,SZ,.12f,.2f,hit,hit+.36f,(white,gold,amber));
            // A strip of the contract winds round each friend and holds.
            for(int k=0;k<2;k++){int kk=k;float now=0;InkStroke(f,"Bound by it",u=>{float a=u*7.4f+kk*MathF.PI+now*1.3f;return foot+SX.Rotated(SZ,a)*girth*(1-.12f*u)+SZ*(.18f+tall*.92f*u);},t=>{now=t;return(0,MathF.Max(.02f,Ease(t,hit+.1f,hit+.42f)));},SX,SZ,.075f,9f,hit+.1f,2.62f,(white,kk==0?gold:CourtVellum,amber));}
            Pop(f.Light("Covered",chest+face*.5f,2.6f,gold,Surface.Starburst,.9f),hit+.15f,.2f);HcGrow(f.Light("Cover",chest,MathF.Max(2.2f,tall*1.25f),gold,Surface.Corona,.35f),hit+.16f,.2f,2.55f,.3f);Brief(f.Floor("Covenant ring",foot+SZ*.07f,3.0f,gold,Surface.Wave,.9f),hit+.12f,.45f,.3f);
            if(m==s.Other&&!s.Clean){for(int j=0;j<7;j++){var o=x.Rotated(face,j*.898f);var from=chest+face*.44f;var bit=Lit(f.Ovoid("Struck from the record",from,SZ,.14f,.22f,MoonRot,Surface.Plain),.6f);Arc(bit,from+o*.2f,from+o*(.8f+.1f*(j%3))+SZ*.2f,.3f,8);Brief(bit,hit+.15f+.006f*j,.42f);}}
        }
        return 0;
    }

    // ── Empty Court · the thrones ────────────────────────────────────────────
    static float EmptyThrone(Vector3 p)
    {
        // The seat is at Z .86 and faces +X.
        float Y=MathF.Abs(p.Y);float d=Slab(p,new(-.02f,0,.76f),new(.5f,.6f,.1f),.03f);d=Join(d,Slab(p,new(-.02f,0,.96f-.0f),new(.4f,.46f,.09f),.08f),.02f);
        float arch=2.35f+.95f*(1-MathF.Pow(Math.Clamp(Y/.62f,0,1),1.3f));float back=MathF.Max(MathF.Abs(p.X+.46f+.05f*(p.Z-1))-.075f,MathF.Max(Y-.62f,MathF.Max(p.Z-arch,.5f-p.Z)))*.8f;d=Join(d,back,.03f);float rim=MathF.Max(MathF.Abs(p.X+.44f+.05f*(p.Z-1))-.12f,MathF.Max(-.09f+MathF.Abs(MathF.Max(Y-.6f,(p.Z-arch)*.55f)),.8f-p.Z))*.7f;d=Join(d,rim,.02f);
        foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(-.44f,.6f*k,1.42f),.08f),(new(.1f,.62f*k,1.4f),.085f),(new(.46f,.62f*k,1.38f),.1f)),.04f);d=Join(d,Rod(p,new(.42f,.62f*k,1.34f),new(.42f,.6f*k,.8f),.06f,.07f),.04f);for(int j=-1;j<=1;j++)d=Join(d,Chain(p,.02f,(new(.48f,(.62f+.07f*j)*k,1.4f),.05f),(new(.62f,(.62f+.08f*j)*k,1.36f),.04f),(new(.66f,(.62f+.08f*j)*k,1.2f),.008f)),.02f);
            foreach(int j in new[]{-1,1})d=Join(d,Chain(p,.03f,(new(.4f*j,.5f*k,.7f),.11f),(new(.46f*j,.56f*k,.4f),.08f),(new(.42f*j,.54f*k,.18f),.07f),(new(.54f*j,.58f*k,.06f),.08f)),.05f);
            d=Join(d,Chain(p,.03f,(new(-.5f,.6f*k,2.3f),.1f),(new(-.52f,.82f*k,2.62f),.085f),(new(-.52f,.86f*k,2.98f),.06f),(new(-.52f,.72f*k,3.3f),.008f)),.05f);}
        return Join(d,Egg(p,new(-.52f,0,3.36f),new(.12f,.13f,.18f)),.05f);
    }
    static float EmptyCrown(Vector3 p)
    {
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float top=.17f+.3f*MathF.Pow(MathF.Abs(MathF.Cos(a*3)),2.2f);float d=MathF.Max(MathF.Abs(r-.42f-.1f*MathF.Max(0,p.Z))-.032f,MathF.Max(-p.Z,p.Z-top))*.75f;d=Join(d,Hoop(p,new(0,0,.02f),SZ,.42f,.05f),.02f);d=Join(d,Hoop(p,new(0,0,.15f),SZ,.435f,.03f),.02f);for(int j=0;j<6;j++){float b=j*MathF.PI/3;d=Join(d,Egg(p,new(.47f*MathF.Cos(b),.47f*MathF.Sin(b),.5f),new(.055f,.055f,.065f)),.02f);}return d;
    }
    float EmptyThrones(Casting c)
    {
        c.Beats(.7f,1.3f,1.86f,2.62f);
        const float hit=1.6f,strip=1.22f;
        var f=WakeRoom(c,2.8f);var s=CourtStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color violet=new("a466ff"),pale=new("f2e6ff"),deep=new("24103c");
        var ebony=Court(new("54407a"),new("d8a850"),violet,.7f,.15f,.014f,.45f);var gold=Court(new("d8b060"),new("fff0c0"),violet,.9f,.1f,.018f,1.4f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);float lag=.09f*row;var look=Stand((fh+x*(row==0?.12f:-.12f)).Normalized(),SZ);var seat=foot-fh*.95f;seat.Z=0;bool chosen=row==0;float size=chosen?1.16f:1.0f;
            Transform3D Throne(float t)=>Put(seat-SZ*(4.2f*(1-Ease(t,.1f+lag,.66f+lag))+3.6f*Ease(t,2.2f,2.64f)),look*new Basis(SX,.012f*MathF.Sin(t*70)*(1-Ease(t,.5f+lag,.7f+lag))),size);
            Flesh(f,null,"Empty throne",()=>Of("court throne",EmptyThrone,new(-.72f,-1.02f,-.04f),new(.74f,1.02f,3.58f),.0385f,p=>{float Y=MathF.Abs(p.Y);bool pad=p.Z is >.87f and <1.1f&&p.X>-.4f&&Y<.45f;bool lining=p.X>-.43f-.05f*(p.Z-1)&&p.X<-.28f&&Y<.44f&&p.Z is >1.1f and <2.75f;var q=new Vector2(p.Y,p.Z-2.36f);bool eye=lining&&(MathF.Abs(SlitEye(q*1.3f))<.05f||new Vector2(q.X/.045f,q.Y/.13f).Length()<1);bool stud=lining&&new Vector2(Frac(p.Y*3.4f+.5f)-.5f,Frac(p.Z*3.4f)-.5f).Length()<.13f&&p.Z<2.0f;bool trim=p.X>-.4f&&p.Z>1.2f&&Y>.52f&&p.X<-.28f||p.Z>3.2f||p.X>.56f||Y>.8f&&p.Z>3.0f;return new(eye?1:stud?.7f:0,trim?1:0,lining&&!eye&&!stud?.5f:pad?.35f:0);}),ebony,.08f+lag,2.66f,Throne,.05f,.26f,(q,t)=>q.SetShaderParameter("ember",.35f+1.1f*Ease(t,.8f,strip)*(1-Ease(t,2.1f,2.4f))));
            GraveDust(f,seat+fh*.4f,.16f+lag,1.1f,violet);HcGrow(f.Floor("Throne's place",seat+SZ*.05f,2.9f,SodDark,Surface.Fracture,1),.12f+lag,.16f,2.62f,.35f);TurfKick(f,seat+fh*.5f,.2f+lag,9,1.1f);HcLamp(f.Hub("Throne lamp",seat+fh*1.6f+SZ*2.7f),c,violet,5,1.0f,.4f,2.4f);
            // What they were granted goes back to the empty seat.
            if(!s.Clean){var from=HcChest(c,m)+fh*.42f;var into=seat+SZ*(1.2f*size)+fh*.2f;float at=strip+lag*.5f;Pop(f.Light("Grant withdrawn",from+face*.2f,2.0f,LionGold,Surface.Starburst,1),at-.01f,.16f);for(int j=0;j<3;j++){int jj=j;InkStroke(f,"Grant goes back",t=>{float u=Math.Clamp((t-at)/.24f,0,1);return from.Lerp(into,u)+x*((.9f-.0f*jj)*(jj-1)*Crest(u))+SZ*(.3f*Crest(u));},t=>(Math.Clamp(t-.1f,at,at+.236f),Math.Clamp(t,at+.004f,at+.24f)),face,x,.1f,.2f,at,at+.42f,(pale,LionGold,new Color("7a5210")));}}
            // Then the hush.
            Pop(f.Light("Silence falls",chest+face*.6f,3.2f,violet,Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Silence spreads",foot+SZ*.07f,3.4f,violet,Surface.Wave,1),hit,.5f,.35f);for(int j=0;j<5;j++){int jj=j;float at=hit+.02f*j;var o=x*(.3f*(j-2));InkStroke(f,"Voice sinks",t=>{float u=Math.Clamp((t-at)/.22f,0,1);return crown+o+SZ*(.7f-1.3f*u)+face*.4f;},t=>(Math.Clamp(t-.12f,at,at+.216f),Math.Clamp(t,at+.004f,at+.22f)),face,x,.09f,.25f,at,at+.4f,(pale,violet,deep));}
            Heave(c,m,hit,0,-fh,.14f,.18f,1.0f);
            if(chosen){Vector3 Wreath(float t){var high=seat with{Z=seat.Z+4.5f*size};var over=crown+SZ*1.15f;if(t<hit)return Track(t,(.5f,high-SZ*.5f,high,1),(.8f,high,high,1),(1.28f,over,high+fh*.7f,1),(1.44f,over+SZ*.12f,over,1),(hit,crown-SZ*.1f,over,1.8f));return crown-SZ*(.1f-.05f*MathF.Sin((t-hit)*30)*MathF.Exp(-9*(t-hit)))-SZ*(.12f*Ease(t,hit,hit+.1f)-.12f*Ease(t,2.0f,2.3f));}
                Flesh(f,null,"Crown of nobody",()=>Of("court crown",EmptyCrown,new(-.6f,-.6f,-.06f),new(.6f,.6f,.6f),.0205f,p=>{float a=MathF.Atan2(p.Y,p.X);bool gem=p.Z is >.05f and <.13f&&MathF.Abs(MathF.Sin(a*3))<.22f;return new(p.Z>.45f||gem?1:0,MathF.Abs(p.Z-.15f)<.03f||p.Z<.05f?1:0,0);}),gold,.5f,2.6f,t=>Put(Wreath(t),Stand(fh,SZ)*new Basis(SZ,3.2f*(1-Ease(t,.6f,1.44f)))*new Basis(SX,.1f*Ease(t,hit,hit+.08f)),1.08f),.14f,.3f,(q,t)=>q.SetShaderParameter("ember",.5f+1.2f*Near(MathF.Abs(t-hit),.4f)));
                InkStroke(f,"Crown falls",t=>Wreath(t)+SZ*.3f,t=>(Math.Clamp(t-.1f,1.42f,hit-.004f),Math.Clamp(t,1.424f,hit)),face,x,.12f,.25f,1.42f,hit+.16f,(pale,violet,deep));Pop(f.Light("Crowned",crown+face*.5f,2.8f,pale,Surface.Starburst,1),hit-.01f,.2f);}
        }
        return 0;
    }
}
