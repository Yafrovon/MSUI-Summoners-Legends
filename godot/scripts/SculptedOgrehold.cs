using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Ogre Brute's casts. Everything is heavy, badly mended and used for something it was not made for.
public partial class Valley
{
    public MarshalCase? OgreStudy;
    static readonly Color OgreStone=new("6e6250"),OgreGrit=new("a5977c"),OgreMoss=new("5c7030"),OgreIron=new("34302e"),OgreEmber=new("ff8a3a"),OgrePale=new("ffe6c0"),OgreRope=new("8a6a3e"),OgreHide=new("7a4e30"),OgreDark=new("3a1c0a"),OgreBark=new("4c3522"),OgreWood=new("b98c56");
    static RotSkin Ogrish(Color body,Color second,Color glow,float ember=.5f,float grain=1.6f,float gloss=.06f,float metal=0)=>new(body,second,glow,glow.Darkened(.25f),ember,grain,gloss,metal,.12f,.012f);
    Vector3 OgreFoot(Casting c)=>Runner(c)with{Z=0};

    // ── Sunder · the roped millstone ─────────────────────────────────────────
    static float Millstone(Vector3 p)
    {
        // A wheel that turns about Y, with a square eye and cut furrows on both faces.
        float r=new Vector2(p.X,p.Z).Length(),a=MathF.Atan2(p.Z,p.X);float d=MathF.Max(r-.62f-.016f*MathF.Sin(a*7)-.01f*MathF.Sin(a*17+1),MathF.Abs(p.Y)-.17f+.05f*Ease(r,.4f,.62f))-.02f;d=Bite(d,Slab(p,default,new(.12f,.4f,.12f),.02f),.02f);
        float cell=MathF.Tau/9;float b=a-MathF.Floor(a/cell+.5f)*cell;float x=r*MathF.Cos(b),y=r*MathF.Sin(b);foreach(float o in new[]{0,.12f})d=Bite(d,MathF.Max(MathF.Max(MathF.Abs(y-o)-.022f,.2f+o-x),.13f-MathF.Abs(p.Y)),.015f);
        return Bite(d,Egg(p,new(.58f,.1f,.3f),new(.16f,.12f,.12f)),.03f);
    }
    static float OgreKnot(Vector3 p)
    {
        // The rope goes through the eye, round the wheel and up along +Z.
        float d=1e9f;var q=p;foreach(int k in new[]{-1,1}){d=Join(d,Chain(p,.03f,(new(0,.24f*k,0),.055f),(new(0,.235f*k,.34f),.055f),(new(0,.19f*k,.66f),.055f),(new(0,.04f*k,.86f),.055f)),.02f);}
        d=Join(d,Rod(p,new(0,-.26f,0),new(0,.26f,0),.055f,.055f),.02f);d=Join(d,Egg(p,new(0,0,.88f),new(.12f,.1f,.12f)),.03f);foreach(int k in new[]{-1,1})d=Join(d,Chain(p,.02f,(new(0,0,.86f),.04f),(new(.16f*k,.04f,.98f),.035f),(new(.26f*k,.02f,.84f),.02f)),.02f);
        return d+.014f*MathF.Sin(q.Z*46+q.X*20);
    }
    static float RopeLength(Vector3 p)
    {
        // One unit of three-strand rope along Z.
        float d=1e9f;for(int j=0;j<3;j++){float a=p.Z*22+j*2.0944f;d=Join(d,new Vector2(p.X-.034f*MathF.Cos(a),p.Y-.034f*MathF.Sin(a)).Length()-.036f,.008f);}return MathF.Max(d*.75f,MathF.Abs(p.Z-.5f)-.5f);
    }
    float RopedMillstone(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float hit=.72f;
        var f=WakeRoom(c,1.74f);f.Rig=(_,_)=>{};AfterBodies(f);var s=OgreStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var stone=Ogrish(OgreStone,OgreGrit,OgreEmber,.5f,2.2f);var rope=Ogrish(OgreRope,new("c8a86a"),OgreEmber,.1f,1.2f);var side=d.Cross(SZ);
        Vector3 Fist(float t)=>Runner(c)+SZ*(2.15f+.25f*Ease(t,.2f,.5f)-.75f*Ease(t,.6f,.74f))+d*(.35f+.35f*Ease(t,.6f,.74f))+side*.3f;
        float Angle(float t)=>-2.5f+.5f*Ease(t,.04f,.3f)-3.1f*MathF.Pow(Math.Clamp((t-.3f)/(hit-.3f),0,1),2.1f);
        var blow=chest+face*.3f+SZ*.2f-d*.35f;var fall=(foot+far*.75f+fh*1.75f)with{Z=.24f};
        Vector3 At(float t){if(t<hit){var fist=Fist(t);float a=Angle(t);var p=fist+d*(2.05f*MathF.Cos(a))-SZ*(2.05f*MathF.Sin(-a)*-1);p.Z=MathF.Max(.7f,p.Z);return p.Lerp(blow,MathF.Pow(Math.Clamp((t-.54f)/(hit-.54f),0,1),2));}
            // It drops, bounces once on its rim and rolls off.
            return Track(t,(hit,blow,blow,1),(.88f,blow.Lerp(fall,.3f)with{Z=.68f},blow+SZ*.25f-far*.2f,1),(1.02f,blow.Lerp(fall,.55f)with{Z=.68f},blow.Lerp(fall,.42f)with{Z=1.35f},1),(1.34f,fall with{Z=.66f},blow.Lerp(fall,.8f)with{Z=.66f},.8f),(1.52f,fall with{Z=.2f},fall with{Z=.6f},1.4f));}
        Basis Set(float t){if(t<hit){var up=(Fist(t)-At(t)).Normalized();var y=side;var xx=y.Cross(up).Normalized();return new(xx,up.Cross(xx),up);}var to=(fall-blow)with{Z=0};to=to.Normalized();var axis=SZ.Cross(to);var b=new Basis(to,axis,SZ);float tip=1.45f*Ease(t,1.3f,1.52f)+.12f*MathF.Sin(t*26)*(1-Ease(t,1.2f,1.5f));return new Basis(to,-tip)*b*new Basis(SY,8.5f*(t-hit)*(1-.35f*Ease(t,1.0f,1.5f)));}
        Flesh(f,null,"Millstone",()=>Of("ogre millstone",Millstone,new(-.7f,-.24f,-.7f),new(.7f,.24f,.7f),.0225f,p=>{float r=new Vector2(p.X,p.Z).Length(),a=MathF.Atan2(p.Z,p.X);float cell=MathF.Tau/9;float b=a-MathF.Floor(a/cell+.5f)*cell;float y=r*MathF.Sin(b);bool cut=MathF.Abs(p.Y)<.165f&&r is >.2f and <.56f&&(MathF.Abs(y)<.026f||MathF.Abs(y-.12f)<.026f);return new(cut?.75f:0,r>.58f?.8f:0,r<.18f?.6f:0);}),stone,.04f,1.6f,t=>Put(At(t),Set(t),1.02f),.1f,.2f,(q,t)=>q.SetShaderParameter("ember",.15f+.5f*Ease(t,.3f,hit)+.8f*Near(MathF.Abs(t-hit),.2f)*(1-Ease(t,1.0f,1.4f))));
        Flesh(f,null,"Millstone knot",()=>Of("ogre knot",OgreKnot,new(-.32f,-.32f,-.08f),new(.32f,.32f,1.05f),.0175f,p=>new(0,MathF.Sin(p.Z*46+p.X*20)>.5f?.6f:0,0)),rope,.04f,1.6f,t=>Put(At(t),t<hit?Set(t):Set(t),1.02f),.1f,.2f);
        // The rope runs from the fist to the knot until he lets go of it.
        Flesh(f,null,"Swinging rope",()=>Of("ogre rope",RopeLength,new(-.08f,-.08f,-.01f),new(.08f,.08f,1.01f),.0085f,p=>new(0,MathF.Sin(p.Z*66)>.6f?.7f:0,0)),rope,.06f,.92f,t=>{var a=At(t)+Set(t)*new Vector3(0,0,.88f);var b=t<hit+.03f?Fist(t):Fist(hit+.03f).Lerp(a+SZ*.5f-d*.4f,Ease(t,hit+.03f,.9f));var w=b-a;float l=MathF.Max(.1f,w.Length());w/=l;return new(Stand((side-w*w.Dot(side)).Normalized(),w)*Basis.FromScale(new Vector3(1.1f,1.1f,l)),a);},.08f,.12f);
        InkStroke(f,"Millstone's arc",t=>At(t)-Set(t).X*.1f,t=>(Math.Clamp(t-.14f,.34f,hit-.004f),Math.Clamp(t,.344f,hit)),x,SZ,.3f,.2f,.34f,hit+.18f,(OgrePale,OgreEmber,OgreDark));
        HcBurst(c,HcWorld(m),hit,4.6f,10);Pop(f.Light("Millstone lands",blow+face*.7f,3.6f,OgrePale,Surface.Starburst,1),hit-.01f,.17f);GraveDust(f,foot,hit+.02f,.7f,OgreEmber);Slivers(f,blow,d,1.3f,8,OgreGrit,hit,.13f);TurfKick(f,foot+fh*.3f,hit+.01f,8,1.0f);Stagger(c,m,hit,d,.3f,.34f,.85f);HcLamp(f.Hub("Millstone lamp",chest+fh*1.1f),c,OgreEmber,4,.8f,hit-.02f,1.3f);
        var rut=blow.Lerp(fall,.3f)with{Z=.05f};foreach(var (at,p) in new[]{(.88f,rut),(1.02f,blow.Lerp(fall,.55f)with{Z=.05f}),(1.5f,fall with{Z=.05f})}){GraveDust(f,p,at,.45f,OgreEmber);TurfKick(f,p,at,5,.6f);}Scored(f,"Rolling rut",[blow.Lerp(fall,.55f)with{Z=.05f},blow.Lerp(fall,.78f)with{Z=.05f},fall with{Z=.05f}],.2f,SodDark,1.03f,.28f,.4f);
        return 0;
    }

    // ── Dig · the stump put back wrong ───────────────────────────────────────
    static float GreatStump(Vector3 p)
    {
        // The cut face looks up +Z at .95. The roots leave below zero.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float wall=.62f+.16f*MathF.Exp(-p.Z*2.2f)+.045f*MathF.Sin(a*5+.6f)+.03f*MathF.Sin(a*11+p.Z*3)+.012f*MathF.Sin(a*31);float d=MathF.Max(r-wall,MathF.Max(p.Z-.95f-.03f*MathF.Sin(p.X*4),-p.Z-.1f))*.8f;d=Bite(d,Egg(p,new(.3f,.1f,1.0f),new(.22f,.16f,.14f)),.03f);
        for(int j=0;j<8;j++){float b=j*.7854f+.2f*MathF.Sin(j*3);var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);var t=new Vector3(-o.Y,o.X,0);float s=((j%2)*2-1);d=Join(d,Chain(p,.07f,(o*.42f-SZ*.02f,.22f),(o*.82f-SZ*(.26f+.05f*(j%3)),.15f),(o*(1.08f+.06f*(j%3))+t*(.16f*s)-SZ*(.62f+.08f*(j%2)),.095f),(o*(1.0f+.1f*(j%2))+t*(.34f*s)-SZ*(.98f+.1f*(j%3)),.05f),(o*(1.2f+.1f*(j%2))+t*(.42f*s)-SZ*(1.18f+.12f*(j%3)),.012f)),.1f);if(j%2==0)d=Join(d,Chain(p,.03f,(o*.86f-SZ*.32f,.09f),(o*.8f-t*(.24f*s)-SZ*.66f,.05f),(o*.94f-t*(.36f*s)-SZ*.92f,.01f)),.04f);}
        return d;
    }
    float WrongStump(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float torn=.4f,hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=OgreStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id);var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length+fh*1.35f;mid.Z=0;var lead=((mid-self)with{Z=0}).Normalized();var out0=(mid-lead*1.7f)with{Z=0};var axis=SZ.Cross(lead);
        var bark=Ogrish(OgreBark,OgreWood,OgreEmber,.5f,2.6f);const float size=1.02f;
        // It shakes, comes up with its roots, turns over in the air and is put down on its head.
        Vector3 At(float t)=>Track(t,(.1f,out0-SZ*1.0f,out0,1),(torn,out0+SZ*.15f+x*(.05f*MathF.Sin(t*70)),out0-SZ*.8f,1.6f),(.82f,mid+SZ*3.0f,out0+SZ*2.8f,.8f),(hit,mid+SZ*(.9f*size),mid+SZ*2.7f,1.9f),(1.13f,mid+SZ*(.86f*size),mid+SZ*.98f,1),(2.0f,mid+SZ*(.86f*size),mid+SZ*(.86f*size),1));
        float Turn(float t)=>MathF.PI*Ease(t,.42f,.98f)+.12f*MathF.Sin(t*60)*(1-Ease(t,.3f,.46f))+.1f*Tug(t,hit,.35f);
        Flesh(f,null,"Great stump",()=>Of("ogre stump",GreatStump,new(-1.5f,-1.5f,-1.46f),new(1.5f,1.5f,1.02f),.044f,p=>{float r=new Vector2(p.X,p.Y).Length();bool cut=p.Z>.86f&&r<.62f;float ring=MathF.Abs(MathF.Sin(r*24+.6f*MathF.Sin(MathF.Atan2(p.Y,p.X)*3)));return new(cut?(ring<.24f?.6f:0):p.Z<-1.05f?.55f:0,cut?1:p.Z<-.5f?.45f:0,cut?0:p.Z>.1f&&MathF.Sin(MathF.Atan2(p.Y,p.X)*16)>.6f?.7f:0);}),bark,.1f,1.96f,t=>{float grow=1+.05f*MathF.Sin(t*9)*Ease(t,1.2f,1.4f);return new(new Basis(axis,Turn(t))*new Basis(SZ,.6f+.5f*Ease(t,.42f,.98f))*Basis.FromScale(new Vector3(size*grow,size*grow,size*(1-.08f*Tug(t,hit,.25f)))),At(t)-SZ*(1.3f*Ease(t,1.72f,1.96f)));},.05f,.2f,(q,t)=>q.SetShaderParameter("ember",.15f+.9f*Near(MathF.Abs(t-hit),.3f)+.5f*Ease(t,1.2f,1.4f)));
        TurfKick(f,out0,.12f,8,.9f);TurfKick(f,out0,torn-.04f,12,1.6f);GraveDust(f,out0,torn-.04f,.9f,OgreEmber);GraveDust(f,out0,.18f,.6f,OgreEmber);HcGrow(f.Floor("Stump's hole",out0+SZ*.05f,2.5f,SodDark,Surface.Fracture,1),.14f,.2f,1.9f,.2f);
        for(int j=0;j<14;j++){float a=j*1.7f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);float at=.44f+.035f*j;var p=At(at)+o*.7f;var clod=f.Ovoid("Earth off the roots",p,o,.12f+.04f*(j%3),.17f,j%3==0?SodGreen:SodEarth,Surface.Bark);Arc(clod,p,(p+o*.5f+lead*.4f)with{Z=.05f},.25f,7);Brief(clod,at,.5f);}
        InkStroke(f,"Stump comes down",t=>At(t)+SZ*.9f,t=>(Math.Clamp(t-.12f,.84f,hit-.004f),Math.Clamp(t,.844f,hit)),face,SZ,.42f,.2f,.84f,hit+.16f,(OgrePale,OgreEmber,OgreDark));
        Pop(f.Light("Stump lands",mid+SZ*.3f+face*.5f,4.6f,OgrePale,Surface.Starburst,1),hit-.01f,.18f);GraveDust(f,mid,hit,1.3f,OgreEmber);TurfKick(f,mid,hit,16,2.2f);HcGrow(f.Floor("Broken turf",mid+SZ*.055f,3.4f,SodDark,Surface.Fracture,1),hit-.01f,.07f,1.9f,.2f);HcLamp(f.Hub("Stump lamp",mid+SZ*1.2f+fh*.8f),c,OgreEmber,5,.8f,hit-.02f,1.7f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var way=(foot-mid)with{Z=0};float len=way.Length();way/=len;
            // The ground heaves all the way to their feet.
            for(int j=0;j<4;j++){int jj=j;float at=hit-.07f+.022f*j;var p=mid+way*(len*(.34f+.2f*j));float tall=.55f+.16f*j;Flesh(f,null,"Heaved turf",()=>Of("ogre clod "+jj%2,q=>{float w=.42f*(1-Ease(q.Z,.1f,1.05f)*.72f);return Slab(q,new(.05f*q.Z,0,.42f),new(w*.5f,w,.52f),.06f)+.05f*MathF.Sin(q.X*9+jj)*MathF.Sin(q.Y*8)+.03f*MathF.Sin(q.Z*15+q.Y*9);},new(-.4f,-.52f,-.14f),new(.46f,.52f,1.08f),.032f,q=>new(q.Z<.16f?.7f:0,q.Z>.72f||q.X>.17f?.9f:0,0)),Ogrish(new("5a4028"),SodGreen,OgreEmber,.4f,2.4f),at,1.72f,t=>{float up=Ease(t,at,at+.07f)*(1-Ease(t,1.45f,1.72f));return new(Stand((way-SZ*.45f).Normalized(),(SZ+way*.45f).Normalized())*Basis.FromScale(new Vector3(1,1.15f,up+.01f)*tall),p-SZ*(.2f*(1-up)));},.01f,.12f);TurfKick(f,p,at,3,.6f);}
            HcBurst(c,HcWorld(m),hit,4.3f,9);Pop(f.Light("Ground bucks",chest+face*.6f,3.0f,OgrePale,Surface.Starburst,1),hit-.01f,.17f);Heave(c,m,hit,.5f,way,.24f,.12f,.75f);
            if(!s.Resisted){
                // The roots stick up in the air and wave at them.
                InkStroke(f,"Rude root",t=>{float u=Math.Clamp((t-1.24f)/.24f,0,1);var a=mid+SZ*(1.9f*size);var b=chest+SZ*.4f+face*.3f;return a.Lerp(b,u)+SZ*(.9f*Crest(u));},t=>(Math.Clamp(t-.14f,1.24f,1.476f),Math.Clamp(t,1.244f,1.48f)),face,SZ,.1f,.2f,1.24f,1.66f,(OgrePale,OgreEmber,OgreDark));
            }
        }
        return 0;
    }

    // ── Belly Laugh · the quoits ─────────────────────────────────────────────
    static float LaughHoop(Vector3 p)
    {
        // A fat ring in XY. Three laughing faces are cut into its rim.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();const float cell=MathF.Tau/3;float b=a-MathF.Floor(a/cell+.5f)*cell;float u=b*.82f;float cheek=MathF.Exp(-9*u*u);float d=(new Vector2(r-.78f,p.Z).Length()-.15f-.07f*cheek)*.85f;
        float smile=MathF.Abs(p.Z+.06f-.7f*u*u)-(.085f-.55f*u*u);d=Bite(d,MathF.Max(MathF.Max(smile,MathF.Abs(u)-.32f),.84f-r),.015f);foreach(int k in new[]{-1,1}){float w=u-.17f*k;d=Bite(d,MathF.Max(MathF.Abs(p.Z-.15f+5f*w*w)-.022f,MathF.Max(MathF.Abs(w)-.09f,.84f-r)),.01f);}
        if(MathF.Abs(u)<.3f&&r>.84f)for(int k=-2;k<3;k++){float w=k*.105f;d=Join(d,Egg(new Vector3(r,u,p.Z),new(.92f,w,.0f+.7f*w*w),new(.05f,.045f,.055f)),.006f);}
        return d;
    }
    float LaughingQuoits(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;float[] laughs=[.16f,.34f,.52f];
        var f=WakeRoom(c,2.04f);var s=OgreStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();int self=c.Who.Id;var belly=HcChest(c,self)-SZ*.18f;Color mirth=new("ffb02e"),deep=new("7a2c06");
        var ring=Ogrish(new("c85c10"),new("f2e2b4"),mirth,.4f,1.2f,.12f);var marks=c.Marks.OrderBy(m=>m==self?1:0).ToArray();var front=marks.Where(m=>m!=self).Select(m=>HcFoot(c,m)).DefaultIfEmpty(HcFoot(c,self)+x).Aggregate(Vector3.Zero,(a,b)=>a+b)/Math.Max(1,marks.Count(m=>m!=self));var lead=((front-HcFoot(c,self))with{Z=0}).Normalized();var out0=belly+(lead+fh*.6f).Normalized()*.75f;
        for(int j=0;j<marks.Length;j++){
            int jj=j,m=marks[j];float at=laughs[j%3]+.0f;var foot=HcFoot(c,m)with{Z=0};var crown=HcCrown(c,m);bool own=m==self;var way=((foot-out0)with{Z=0});float len=way.Length();way=own?fh:way/len;var hop=own?(foot+fh*1.7f)with{Z=.75f}:out0.Lerp(foot,.45f)with{Z=.78f};var side=SZ.Cross(way);float girth=own?1.3f:1.05f;
            // It is shaken loose, bounces once and lands round a friend like a quoit.
            Vector3 At(float t)=>Track(t,(at,out0,out0,1),(at+.22f,hop,out0.Lerp(hop,.5f)+SZ*1.1f,1.1f),(hit,foot+SZ*.34f,hop.Lerp(foot,.55f)+SZ*(crown.Z+2.0f),1.0f),(2.04f,foot+SZ*.34f,foot+SZ*.34f,1));
            Basis Set(float t){float u=Ease(t,at+.2f,hit-.12f);float roll=(t-at)*9;var up=(side*(1-u)+SZ*u).Normalized();var flat=way;flat=(flat-up*up.Dot(flat)).Normalized();float wob=.3f*Ease(t,hit-.06f,hit)*MathF.Exp(-4.2f*MathF.Max(0,t-hit));return new Basis(new Vector3(MathF.Cos(t*24),MathF.Sin(t*24),0),wob)*Stand(flat,up)*new Basis(SZ,(1-u)*roll+t*2);}
            Flesh(f,null,"Laughing hoop",()=>Of("ogre laugh",LaughHoop,new(-1.06f,-1.06f,-.26f),new(1.06f,1.06f,.26f),.0245f,p=>{float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();const float cell=MathF.Tau/3;float b=a-MathF.Floor(a/cell+.5f)*cell;float u=b*.82f;bool tooth=false;for(int k=-2;k<3;k++){float w=k*.105f;tooth|=new Vector3((r-.92f)/.06f,(u-w)/.055f,(p.Z-.7f*w*w)/.065f).Length()<1.05f;}bool mouth=r>.8f&&MathF.Abs(u)<.33f&&MathF.Abs(p.Z+.06f-.7f*u*u)<.1f-.55f*u*u;float eye=MathF.Abs(MathF.Abs(u)-.17f);bool lid=r>.82f&&eye<.1f&&MathF.Abs(p.Z-.15f+5f*eye*eye)<.035f;return new(tooth?0:mouth?.5f:0,tooth?1:0,mouth&&!tooth||lid?1:0);}),ring,at,1.86f,t=>new(Set(t).Scaled(Vector3.One*(girth*(.35f+.65f*Ease(t,at,at+.14f))*(1+.12f*Tug(t,hit,.3f)))),At(t)+SZ*(own?0:0)),.05f,.28f,(q,t)=>q.SetShaderParameter("ember",.4f+.8f*Near(MathF.Abs(t-at),.12f)+.9f*Near(MathF.Abs(t-hit),.25f)));
            InkStroke(f,"Hoop's road",t=>At(t),t=>(Math.Clamp(t-.16f,at,hit-.004f),Math.Clamp(t-.02f,at+.004f,hit)),face,SZ,.12f,.2f,at,hit+.16f,(OgrePale,mirth,deep));
            // One roll of the belly for each laugh.
            Pop(f.Light("Laugh",out0+face*.2f,2.2f,OgrePale,Surface.Starburst,.9f),at-.01f,.15f);for(int k=0;k<3;k++){int kk=k;InkStroke(f,"Laugh rings",t=>{float u=(t-at)/.2f;float a=-.9f+1.8f*Frac((u*3)%1);var o=(lead+fh*.6f).Normalized();return out0+o*(.25f+.22f*kk)+(SZ.Cross(o)*MathF.Sin(a)+SZ*MathF.Cos(a))*(.5f+.22f*kk);},t=>(at,Math.Clamp(at+(t-at-.03f*kk)*1.2f,at+.004f,at+.066f)),face,SZ,.07f,.16f,at+.03f*k,at+.3f,(OgrePale,mirth,deep));}
            TurfKick(f,hop with{Z=.04f},at+.22f,5,.6f);GraveDust(f,hop with{Z=.02f},at+.22f,.35f,mirth);
            Pop(f.Light("Hoop lands",foot+SZ*.4f+face*.5f,2.8f,OgrePale,Surface.Starburst,.95f),hit-.01f,.17f);Brief(f.Floor("Hoop thump",foot+SZ*.06f,3.6f,mirth,Surface.Wave,.9f),hit,.34f,.1f);TurfKick(f,foot,hit,7,1.2f);Heave(c,m,hit+.02f,own?.1f:.3f,fh,.02f,.1f,.45f);
        }
        foreach(float at in laughs)Heave(c,self,at-.03f,.08f,lead,-.1f,.14f,.17f);HcLamp(f.Hub("Mirth lamp",belly+fh*1.3f),c,mirth,5,.7f,.12f,1.6f);
        return 0;
    }

    // ── Headbutt · the brow griddle ──────────────────────────────────────────
    static float BrowGriddle(Vector3 p)
    {
        // The cooking face looks along +X. The handle points up +Z.
        float r=new Vector2(p.Y,p.Z).Length();float d=MathF.Max(r-.62f,MathF.Abs(p.X)-.06f)-.02f;d=Join(d,MathF.Max(MathF.Max(MathF.Abs(r-.62f)-.05f,MathF.Abs(p.X-.05f)-.12f),-1),.03f);for(int j=-4;j<5;j++)d=Join(d,MathF.Max(Rod(p,new(.07f,j*.125f,-.6f),new(.07f,j*.125f,.6f),.03f,.03f),r-.57f),.01f);
        d=Join(d,Chain(p,.03f,(new(0,0,.6f),.1f),(new(-.06f,0,.95f),.07f),(new(-.1f,0,1.3f),.085f)),.05f);d=Join(d,Hoop(p,new(-.1f,0,1.42f),SX,.08f,.035f),.02f);
        foreach(int k in new[]{-1,1}){d=Join(d,Slab(p,new(-.1f,.56f*k,0),new(.1f,.07f,.12f),.03f),.02f);d=Join(d,Hoop(p,new(-.12f,.68f*k,0),SX,.09f,.03f),.01f);}return d;
    }
    static float GriddleStrap(Vector3 p)
    {
        // A wide strap round the back of the head, with a buckle.
        var q=new Vector3((p.X+.12f)*1.12f,p.Y,0);float r=new Vector2(q.X,q.Y).Length();float d=MathF.Max(MathF.Max(MathF.Abs(r-.66f)-.03f,MathF.Abs(p.Z)-.1f),p.X+.12f)*.8f;foreach(int k in new[]{-1,1})d=Join(d,Slab(p,new(-.62f,.3f*k,0),new(.05f,.09f,.13f),.02f),.02f);return d;
    }
    float GriddleBrow(Casting c)
    {
        c.Beats(.5f,.78f,1.38f,1.92f);
        const float hit=.98f;
        var f=WakeRoom(c,2.08f);AfterBodies(f);var s=OgreStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var far=x*(d.Dot(x)<0?-1:1);var fh=(face with{Z=0}).Normalized();
        var iron=Ogrish(OgreIron,new("8a8078"),OgreEmber,.6f,1.6f,.25f,.5f);var leather=Ogrish(OgreHide,new("d8a050"),OgreEmber,.1f,1.4f);float head=HcCrown(c,c.Who.Id).Z-1.15f;var blow=chest+SZ*.45f-d*.42f+face*.2f;
        // It is strapped to his brow, and goes where he goes, until it has done its work.
        float Low(float t)=>.25f*Ease(t,.5f,.7f)-.55f*Ease(t,.8f,.9f)+.95f*Ease(t,.9f,hit)-.6f*Ease(t,1.04f,1.3f);
        Vector3 Worn(float t){var body=Runner(c)+SZ*head+d*(.8f+.25f*Low(t))-SZ*(.25f*MathF.Max(0,Low(t)));return body.Lerp(blow,Ease(t,.9f,hit)*(1-Ease(t,hit,hit+.02f)));}
        var held=default(Vector3);bool loose=false;var land=(foot-far*1.7f+fh*.85f)with{Z=.14f};
        Vector3 At(float t){if(t<hit+.02f){held=Worn(t);return held;}loose=true;return Track(t,(hit+.02f,held,held,1),(1.42f,land+SZ*.1f,held.Lerp(land,.5f)+SZ*3.2f,.85f),(1.54f,land+far*-.25f,land-far*.12f+SZ*.45f,1),(2.08f,land+far*-.25f,land-far*.25f,1));}
        Basis Set(float t){var b=Stand((d-SZ*(.35f*Low(t))).Normalized(),(SZ+d*(.35f*Low(t))).Normalized());if(!loose||t<hit+.02f)return b;float u=Ease(t,hit+.02f,1.54f);var rest=Stand((SZ+fh*.12f).Normalized(),(fh-SZ*.12f).Normalized());float spin=(1-u)*13;return (new Basis(face,spin)*b).Orthonormalized().Slerp(rest.Orthonormalized(),Ease(t,1.3f,1.5f)).Orthonormalized();}
        float size=1.12f;
        Flesh(f,null,"Brow griddle",()=>Of("ogre griddle",BrowGriddle,new(-.24f,-.84f,-.7f),new(.2f,.84f,1.56f),.0275f,p=>{float r=new Vector2(p.Y,p.Z).Length();bool rib=p.X>.075f&&r<.58f&&MathF.Abs(MathF.IEEERemainder(p.Y,.125f))<.03f;return new(p.X>0&&r<.56f&&!rib?.7f:0,rib||r>.6f&&r<.7f?.85f:p.Z>1.0f?.5f:0,0);}),iron,.04f,1.98f,t=>Put(At(t),Set(t),size*(.4f+.6f*Ease(t,.04f,.2f))),.08f,.24f,(q,t)=>q.SetShaderParameter("ember",.15f+.75f*Ease(t,.3f,.9f)*(1-Ease(t,1.2f,1.7f))+.9f*Near(MathF.Abs(t-hit),.15f)));
        Flesh(f,null,"Griddle strap",()=>Of("ogre strap",GriddleStrap,new(-.82f,-.76f,-.16f),new(.02f,.76f,.16f),.0225f,p=>new(0,p.X<-.52f&&MathF.Abs(MathF.Abs(p.Y)-.3f)<.12f||MathF.Abs(MathF.Abs(p.Z)-.07f)<.014f?1:0,0)),leather,.1f,1.98f,t=>Put(At(t),Set(t),size*(.4f+.6f*Ease(t,.1f,.24f))),.08f,.24f);
        Pop(f.Light("Buckled on",HcCrown(c,c.Who.Id)+face*.5f,1.6f,OgrePale,Surface.Starburst,.9f),.22f,.14f);
        InkStroke(f,"Griddle's run",t=>Runner(c)+SZ*(head+.1f)+d*.3f,t=>(t,t+.001f),face,SZ,.001f,.1f,.45f,.46f,(OgrePale,OgreEmber,OgreDark));
        // It rings like a bell. The sound can be seen.
        Flesh(f,null,"Bell note",()=>Of("ogre note",p=>{float a=MathF.Atan2(p.Z,p.Y),r=new Vector2(p.Y,p.Z).Length();return (new Vector2(r-1-.05f*MathF.Sin(a*8),p.X*.8f).Length()-.06f)*.8f;},new(-.1f,-1.14f,-1.14f),new(.1f,1.14f,1.14f),.0285f,p=>new(1,0,0)),Ogrish(new("b06a20"),OgrePale,new("ffc070"),.8f,.5f),hit,1.32f,t=>{float u=(t-hit)/.34f;return new(Stand((face-d*.6f).Normalized(),SZ)*Basis.FromScale(new Vector3(1,1,1)*(.4f+1.3f*u)),blow+face*(.5f*u));},.01f,.2f);
        Flesh(f,null,"Bell note",()=>Of("ogre note",p=>{float a=MathF.Atan2(p.Z,p.Y),r=new Vector2(p.Y,p.Z).Length();return (new Vector2(r-1-.05f*MathF.Sin(a*8),p.X*.8f).Length()-.06f)*.8f;},new(-.1f,-1.14f,-1.14f),new(.1f,1.14f,1.14f),.0285f,p=>new(1,0,0)),Ogrish(new("8a4a18"),OgrePale,OgreEmber,.8f,.5f),hit+.08f,1.46f,t=>{float u=(t-hit-.08f)/.38f;return new(Stand((face-d*.6f).Normalized(),SZ)*Basis.FromScale(new Vector3(1,1,1)*(.3f+1.0f*u)),blow+face*(.4f*u));},.01f,.2f);
        HcBurst(c,HcWorld(m,.85f),hit,5.2f,12);Pop(f.Light("Griddle rings",blow+face*.8f,4.2f,OgrePale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,blow,SZ,1.4f,10,OgreEmber,hit,.12f);Stagger(c,m,hit,d,.5f,.42f,.95f);HcLamp(f.Hub("Griddle lamp",chest+fh*1.1f),c,OgreEmber,4.5f,.9f,hit-.02f,1.5f);TurfKick(f,land with{Z=.04f},1.42f,6,.7f);GraveDust(f,land with{Z=.02f},1.42f,.4f,OgreEmber);
        return 0;
    }

    // ── Ground Pound · the two fists ─────────────────────────────────────────
    static float StoneFist(Vector3 p)
    {
        // Knuckles down along -Z. The wrist leaves along +Z. Thumb at +X.
        float d=Slab(p,new(0,.02f,.1f),new(.44f,.34f,.36f),.16f);for(int j=0;j<4;j++){float y=-.33f+.22f*j;d=Join(d,Slab(p,new(y,.18f,-.24f),new(.1f,.2f,.22f),.08f),.02f);d=Join(d,Slab(p,new(y,-.24f,-.16f),new(.095f,.14f,.24f),.07f),.02f);d=Join(d,Egg(p,new(y,.05f,-.42f),new(.115f,.2f,.115f)),.02f);}
        d=Join(d,Chain(p,.05f,(new(.44f,.0f,.16f),.17f),(new(.4f,-.26f,-.02f),.14f),(new(.12f,-.42f,-.1f),.11f)),.03f);d=Join(d,Chain(p,.12f,(new(0,.02f,.42f),.3f),(new(0,.03f,.8f),.27f),(new(.02f,.0f,1.16f),.33f)),.1f);d=MathF.Max(d,p.Z-1.18f-.06f*MathF.Sin(p.X*9)-.05f*MathF.Sin(p.Y*11));
        return d+.028f*MathF.Sin(p.X*8+1)*MathF.Sin(p.Y*9)*MathF.Sin(p.Z*8+2)+.012f*MathF.Sin(p.X*21+p.Z*7)*MathF.Sin(p.Y*19);
    }
    float TwoFists(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float one=1.6f,two=1.96f;
        var f=WakeRoom(c,2.8f);var s=OgreStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length+fh*1.25f;mid.Z=0;
        var stone=Ogrish(OgreStone,OgreMoss,OgreEmber,.6f,2.4f);const float size=1.12f;
        Vector3 At(float t,int k){var side=x*(.72f*k);var top=mid+side+SZ*3.1f;var down=mid+side*.86f+SZ*(.52f*size);var from=mid+x*(1.9f*k)+fh*.4f-SZ*1.6f;return Track(t,(.08f+.05f*(k+1),from,from,1),(.62f,mid+x*(1.7f*k)+SZ*2.1f,from+SZ*2.6f,.8f),(1.28f,top+x*(.18f*k),top+x*(.6f*k)+SZ*.3f,1),(one,down,top+SZ*.1f,2.2f),(1.66f,down,down,1),(1.86f,top-SZ*.75f,down+SZ*1.4f,.8f),(two,down,top-SZ*.8f,2.0f),(2.2f,down,down,1),(2.62f,down-SZ*1.9f,down,1.4f));}
        foreach(int k in new[]{-1,1}){
            int kk=k;Flesh(f,null,"Stone fist",()=>Of("ogre fist",StoneFist,new(-.56f,-.62f,-.6f),new(.66f,.5f,1.28f),.031f,p=>{bool knuckle=p.Z<-.36f;float crack=MathF.Abs(MathF.Sin(p.X*5+2*MathF.Sin(p.Y*4+p.Z*3))*MathF.Sin(p.Z*6+p.Y*3));return new(crack<.06f?.8f:knuckle?.35f:0,p.Z>.5f&&MathF.Sin(p.X*7+p.Y*5)>.1f||p.Z>1.05f?.85f:0,0);}),stone,.08f+.05f*(k+1),2.6f,t=>{var b=new Basis(x*kk,fh*-1*kk,SZ);b=new Basis(x*kk,SZ.Cross(x*kk),SZ);float lean=.5f*(1-Ease(t,.7f,1.3f))+.12f*MathF.Sin(t*6+kk)*(1-Ease(t,1.2f,1.35f));return new(new Basis(face,-lean*kk)*b*Basis.FromScale(new Vector3(size,size,size*(1-.1f*Tug(t,one,.2f)-.1f*Tug(t,two,.2f)))),At(t,kk));},.06f,.2f,(q,t)=>q.SetShaderParameter("ember",.2f+.5f*Ease(t,.7f,1.5f)+.9f*MathF.Max(Near(MathF.Abs(t-one),.18f),Near(MathF.Abs(t-two),.2f))-.5f*Ease(t,2.1f,2.5f)));
            TurfKick(f,(mid+x*(1.9f*k)+fh*.4f)with{Z=.03f},.22f,10,1.1f);GraveDust(f,(mid+x*(1.9f*k)+fh*.4f)with{Z=.02f},.22f,.8f,OgreEmber);HcGrow(f.Floor("Fist's hole",(mid+x*(1.9f*k)+fh*.4f)with{Z=.05f},1.7f,SodDark,Surface.Fracture,1),.16f,.12f,2.5f,.3f);
            for(int j=0;j<10;j++){float at=.4f+.08f*j;var p=At(at,k)+x*(.35f*((j%3)-1))-SZ*.1f;var clod=f.Ovoid("Earth off the fist",p,SZ,.09f+.03f*(j%3),.13f,j%2==0?SodEarth:SodGreen,Surface.Bark);Arc(clod,p,p with{Z=.05f},.05f,6);Brief(clod,at,.36f);}
            foreach(var (a,b) in new[]{(1.34f,one),(1.87f,two)})InkStroke(f,"Fist falls",t=>At(t,kk)+SZ*.9f,t=>(Math.Clamp(t-.11f,a,b-.004f),Math.Clamp(t,a+.004f,b)),face,SZ,.36f,.18f,a,b+.14f,(OgrePale,OgreEmber,OgreDark));
        }
        foreach(var (at,big) in new[]{(one,1f),(two,1.25f)}){
            Pop(f.Light("Fists land",mid+SZ*.3f+face*.6f,4.2f*big,OgrePale,Surface.Starburst,1),at-.01f,.18f);GraveDust(f,mid+x*.7f,at,.9f*big,OgreEmber);GraveDust(f,mid-x*.7f,at,.9f*big,OgreEmber);TurfKick(f,mid,at,12,1.9f*big);Brief(f.Floor("Pound ring",mid+SZ*.06f,7.5f*big,OgreEmber,Surface.Wave,.9f),at,.42f,.12f);
            for(int row=0;row<c.Marks.Length;row++){int m=c.Marks[row];var way=((HcFoot(c,m)-mid)with{Z=0}).Normalized();var chest=HcChest(c,m);HcBurst(c,HcWorld(m),at,3.9f*big,9);Pop(f.Light("Earth strikes",chest+face*.7f,2.9f*big,OgrePale,Surface.Starburst,1),at-.01f,.17f);Heave(c,m,at,at==one?.38f:.62f,way,.2f*big,.1f,at==one?.32f:.85f);}
        }
        HcGrow(f.Floor("Pounded turf",mid+SZ*.052f,3.6f,SodDark,Surface.Fracture,1),one-.01f,.06f,2.62f,.2f);HcLamp(f.Hub("Fist lamp",mid+SZ*1.0f+fh*1.0f),c,OgreEmber,5,.9f,one-.02f,2.3f);
        // Slabs of earth stand up behind the blow, a second row taller than the first.
        for(int j=0;j<14;j++){
            int jj=j;bool late=j>=7;int k=j%7;float a=-.25f+k*.62f;var o=(-fh).Rotated(SZ,(k-3)*.42f);float r=late?2.2f:1.45f;float at=(late?two:one)-.02f+.012f*MathF.Abs(k-3);var p=mid+o*r;float tall=(late?1.25f:.85f)*(1-.09f*MathF.Abs(k-3));Flesh(f,null,"Standing earth",()=>Of("ogre slab "+jj%3,q=>Slab(q,new(0,.06f*MathF.Sin(q.Z*4+jj%3),.46f),new(.13f,.4f-.16f*Ease(q.Z,.4f,1.05f),.56f),.05f)+.05f*MathF.Sin(q.Y*8+jj%3)*MathF.Sin(q.Z*7+1)+.02f*MathF.Sin(q.Y*19+q.Z*13),new(-.24f,-.52f,-.16f),new(.24f,.52f,1.12f),.031f,q=>{float layer=MathF.Sin(q.Z*17+q.Y*2);return new(layer>.93f?.45f:0,q.Z>.86f?1:layer>.3f?.0f:0,layer<-.4f?.5f:0);}),Ogrish(new("6a4c30"),SodGreen,OgreEmber,.5f,2.2f),at,2.56f,t=>{float up=Ease(t,at,at+.08f)*(1-Ease(t,2.24f,2.56f));return new(Stand(o,(SZ+o*(.25f+.2f*(1-up))).Normalized())*Basis.FromScale(new Vector3(1.1f,1.1f,up+.01f)*tall),p-SZ*(.12f*(1-up)));},.01f,.16f);if(k%2==0)TurfKick(f,p,at,3,.6f);
        }
        if(s.Improved){var top=HcChest(c,c.Who.Id)+face*.3f;Pop(f.Light("Weight breaks",top+face*.4f,2.4f,OgrePale,Surface.Starburst,1),two+.04f,.2f);Slivers(f,top,-SZ,1.1f,12,new("8a3a22"),two+.05f,.2f);}
        return 0;
    }

    // ── Belly Flop · the great skin ──────────────────────────────────────────
    static Vector2 BellySpin(Vector3 p){var q=new Vector2(p.Y,p.Z-.2f);return new(q.Length(),MathF.Atan2(q.Y,q.X));}
    static float GreatBelly(Vector3 p)
    {
        // An ogre's paunch and nothing else. The navel looks along +X. Rolls of fat, a belt under the hang, straps over the top and a ruff of fur.
        float a=MathF.Atan2(p.Y,p.X);float d=Egg(p,new(0,0,.06f),new(.84f,.94f,.8f));d=Join(d,Egg(p,new(.26f,0,-.14f),new(.84f,.86f,.7f)),.1f);foreach(int k in new[]{-1,1}){d=Join(d,Egg(p,new(-.06f,.62f*k,-.18f),new(.5f,.44f,.4f)),.06f);}
        d=Bite(d,Egg(p,new(1.03f,0,.2f),new(.2f,.1f,.13f)),.08f);d=Join(d,Hoop(p,new(.98f,0,.2f),(SX+SZ*.3f).Normalized(),.15f,.05f),.06f);foreach(float z in new[]{-.2f,-.34f})d=Bite(d,MathF.Max(MathF.Abs(p.Z-z-.25f*p.Y*p.Y)-.016f,MathF.Max(.7f-p.X,MathF.Abs(p.Y)-.5f)),.05f);
        float belt=MathF.Max(MathF.Abs(Egg(p,new(.02f,0,-.05f),new(.98f,1.0f,.92f)))-.05f,MathF.Abs(p.Z+.5f+.1f*p.X)-.11f)*.8f;d=Join(d,belt,.02f);d=Join(d,Slab(p,new(.92f,0,-.6f),new(.09f,.2f,.17f),.05f),.02f);
        // Two braces go over the top and down to the belt behind.
        foreach(int k in new[]{-1,1}){float way=k*(.42f+.2f*p.X);float strap=MathF.Max(MathF.Max(MathF.Abs(Egg(p,new(.1f,0,.02f),new(.98f,.99f,.9f)))-.045f,MathF.Abs(p.Y-way)-.085f),-.5f-p.Z)*.8f;d=Join(d,strap,.02f);}
        return d+.008f*MathF.Sin(p.X*21+p.Z*9)*MathF.Sin(p.Y*19)*MathF.Sin(p.Z*17);
    }
    float BellyFlop(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=OgreStudy!;bool hurt=!s.Clean;int m=c.Marks[0];var face=HcCam(c);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var fh=(face with{Z=0}).Normalized();int me=c.Who.Id;var self=HcFoot(c,me)with{Z=0};var d=((foot-self)with{Z=0}).Normalized();Color blue=new("6fd8ff"),deep=new("0c3a5c");
        var skin=Ogrish(new("74868a"),new("4a2610"),hurt?new("ff5a3a"):blue,.5f,.9f,.12f);float size=hurt?1.32f:1.1f;
        var spot=self+d*1.9f+fh*.25f;float high=HcCrown(c,m).Z+1.55f;var over=foot+SZ*high+fh*.15f;var rest=foot+fh*.15f+SZ*(.86f*size);
        // Three hops, each higher, one long hang, and then all of it comes down.
        Vector3 At(float t){var a=spot+SZ*(.84f*size);return Track(t,(.36f,a,a,1),(.64f,a+d*.15f,a+SZ*1.3f,1),(.98f,a.Lerp(rest,.35f)with{Z=a.Z},a.Lerp(rest,.2f)+SZ*2.3f,1),(1.36f,over,a.Lerp(rest,.6f)+SZ*(high+.2f),.8f),(hit,rest-SZ*(.3f*size),over-SZ*.2f,2.4f),(1.68f,rest-SZ*(.34f*size),rest-SZ*(.34f*size),1),(2.12f,a+d*.2f,rest.Lerp(a,.5f)+SZ*3.4f,.9f),(2.3f,self+SZ*1.0f+d*.3f,a+SZ*.9f,1));}
        float Flat(float t)=>.24f*Near(MathF.Abs(t-.36f),.08f)+.26f*Near(MathF.Abs(t-.64f),.08f)+.3f*Near(MathF.Abs(t-.98f),.09f)+.42f*Ease(t,hit-.03f,hit+.02f)*(1-Ease(t,1.66f,1.78f))-.2f*Ease(t,1.4f,1.56f)*(1-Ease(t,1.56f,hit))-.18f*Near(MathF.Abs(t-1.84f),.1f)+.2f*Near(MathF.Abs(t-2.12f),.08f);
        Flesh(f,null,"Great belly",()=>Of("ogre belly",GreatBelly,new(-1.0f,-1.16f,-.98f),new(1.2f,1.16f,1.08f),.0355f,p=>{var q=BellySpin(p);bool front=p.X>.5f&&q.X>.17f&&q.X<.5f;float arm=MathF.Abs(MathF.IEEERemainder(q.Y-7.5f*q.X,MathF.Tau/3))*q.X;bool ink=front&&arm<.045f;bool leather=MathF.Abs(p.Z+.5f+.1f*p.X)<.115f&&new Vector2(p.X,p.Y).Length()>.7f;foreach(int k in new[]{-1,1})leather|=p.Z>-.5f&&MathF.Abs(p.Y-k*(.42f+.2f*p.X))<.09f;bool buckle=p.X>.82f&&MathF.Abs(p.Y)<.21f&&MathF.Abs(p.Z+.6f)<.18f;return new(buckle?0:ink?1:q.X<.12f&&p.X>.7f?.5f:0,leather&&!buckle?1:0,buckle?.7f:p.X>.7f&&MathF.Min(MathF.Abs(p.Z+.2f-.25f*p.Y*p.Y),MathF.Abs(p.Z+.34f-.25f*p.Y*p.Y))<.03f&&MathF.Abs(p.Y)<.5f?.6f:0);}),skin,.06f,2.36f,t=>{float q=Flat(t);float swell=(.25f+.75f*Ease(t,.06f,.3f))*(1-.62f*Ease(t,2.12f,2.34f));var b=Stand((fh*.8f+d*.45f).Normalized(),SZ)*new Basis(SY,.16f*MathF.Sin(t*7)*(1-Ease(t,1.2f,1.3f))+1.35f*Ease(t,1.34f,1.54f)*(1-Ease(t,1.68f,1.95f)));return new(Basis.FromScale(new Vector3(1+.55f*q,1+.55f*q,1-q))*b*Basis.FromScale(Vector3.One*(size*swell)),At(t));},.08f,.12f,(q,t)=>q.SetShaderParameter("ember",(hurt?.55f:.4f)+.6f*Ease(t,1.0f,1.5f)*(1-Ease(t,1.7f,2.0f))+.5f*Near(MathF.Abs(t-hit),.2f)));
        foreach(var (at,p) in new[]{(.36f,At(.36f)),(.64f,At(.64f)),(.98f,At(.98f)),(2.12f,At(2.12f))}){var g=p with{Z=.03f};GraveDust(f,g,at,.55f,blue);TurfKick(f,g,at,6,1.0f);Brief(f.Floor("Hop ring",g+SZ*.03f,3.4f,blue,Surface.Wave,.8f),at,.3f,.1f);}
        HcSpan(f.Floor("Shadow of it",foot+fh*.15f+SZ*.06f,2.7f,new("141a10"),Surface.Smoke,.75f),1.05f,hit,.12f);
        InkStroke(f,"Belly comes down",t=>At(t)+SZ*(1.0f*size),t=>(Math.Clamp(t-.1f,1.38f,hit-.004f),Math.Clamp(t,1.384f,hit)),face,SZ,.7f,.16f,1.38f,hit+.12f,(new Color("e6faff"),blue,deep));
        HcBurst(c,HcWorld(m),hit,hurt?6.2f:4.8f,14);Pop(f.Light("Flop",chest+face*1.6f,hurt?5.6f:4.2f,new("f0fcff"),Surface.Starburst,1),hit-.01f,.2f);GraveDust(f,foot,hit,1.5f,blue);TurfKick(f,foot,hit,18,2.5f);HcGrow(f.Floor("Flattened turf",foot+SZ*.052f,3.6f,SodDark,Surface.Fracture,1),hit-.01f,.06f,2.62f,.25f);Brief(f.Floor("Flop ring",foot+SZ*.07f,hurt?9:6.5f,blue,Surface.Wave,1),hit,.46f,.12f);if(hurt)Brief(f.Floor("Second ring",foot+SZ*.08f,7,new("ff8a6a"),Surface.Wave,1),hit+.09f,.46f,.12f);
        // The foe is flat for as long as it sits there.
        Heave(c,m,hit,0,d,.12f,.62f,1.0f);HcLamp(f.Hub("Flop lamp",chest+fh*1.8f),c,blue,5,.8f,hit-.02f,2.2f);
        // What is left of the skin becomes a shield on him.
        var guard=HcChest(c,me);Pop(f.Light("Skin becomes a shield",guard+face*.6f,3.0f,blue,Surface.Starburst,1),2.32f,.2f);
        for(int j=0;j<6;j++){int jj=j;float a=j*1.0472f;Flesh(f,null,"Hide plate",()=>Of("ogre hideplate",p=>{float d2=Slab(p,new(0,0,0),new(.05f,.3f,.36f),.05f)+.06f*(p.Y*p.Y)*2;foreach(float y in new[]{-.2f,.2f})foreach(float z in new[]{-.24f,.24f})d2=Join(d2,Egg(p,new(.07f,y,z),Vector3.One*.04f),.01f);return d2;},new(-.14f,-.38f,-.44f),new(.16f,.38f,.44f),.0215f,p=>new(MathF.Abs(MathF.Abs(p.Y)-.29f)<.03f||MathF.Abs(MathF.Abs(p.Z)-.35f)<.03f?.8f:0,p.X>.06f?1:0,0)),skin,2.32f+.015f*j,2.76f,t=>{float u=Ease(t,2.32f,2.44f);var o=new Vector3(MathF.Cos(a+t*1.2f),MathF.Sin(a+t*1.2f),0);return Put(guard+o*(.2f+.92f*u)+SZ*(.05f*MathF.Sin(t*9+jj)),Stand(o,SZ),.95f);},.03f,.14f);}
        return 0;
    }

    // ── Rockslide · the ledge ────────────────────────────────────────────────
    static float ScreeSlab(Vector3 p,int kind)
    {
        // A split plate of slate. It is thin along Z and broken all round.
        float a=MathF.Atan2(p.Y,p.X*.72f),r=new Vector2(p.X*.72f,p.Y).Length();float edge=.5f+.06f*MathF.Sin(a*3+kind*2)+.05f*MathF.Sin(a*5+kind)+.03f*MathF.Sin(a*11);float step=.03f*MathF.Floor((p.X+.2f*p.Y+kind*.1f)*4);float d=MathF.Max(r-edge,MathF.Abs(p.Z)-.085f+step*.5f)-.015f;return (d+.012f*MathF.Sin(p.X*17+kind)*MathF.Sin(p.Y*19))*.7f;
    }
    static float ScreeLedge(Vector3 p)
    {
        // Layers that lean out over +X. Grass on top.
        float d=1e9f;for(int j=0;j<6;j++){float z=.18f+.36f*j;float reach=.42f+.13f*j;d=MathF.Min(d,Slab(p,new(-.3f+.5f*reach+.05f*MathF.Sin(j*2.3f),.06f*MathF.Cos(j*3),z),new(reach+.1f*MathF.Sin(j*1.7f),.95f-.05f*j+.08f*MathF.Sin(j*4),.17f),.04f));}
        return (d+.045f*MathF.Sin(p.X*5+p.Z*2)*MathF.Sin(p.Y*4+p.Z*7)+.018f*MathF.Sin(p.X*13)*MathF.Sin(p.Y*15+p.Z*3))*.8f;
    }
    float LooseLedge(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float crack=.84f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=OgreStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color dust=new("9fe8a0"),pale=new("f0ffe6"),deep=new("24401e");
        var slate=Ogrish(new("3e454c"),new("6a746e"),new("6fc070"),.35f,2.6f);var grass=Ogrish(new("454c52"),new("3f6420"),new("6fc070"),.3f,2.8f);var feet=c.Marks.Select(m=>HcFoot(c,m)with{Z=0}).OrderBy(p=>p.Dot(x)).ToArray();var a0=feet[0];var b0=feet[^1];var way=((b0-a0)with{Z=0}).Normalized();if(feet.Length==1)way=x;var ledge=a0-way*3.0f+fh*.1f;var side=SZ.Cross(way);float run=(b0-a0).Length()+1.7f;
        Flesh(f,null,"Ledge",()=>Of("ogre ledge",ScreeLedge,new(-1.0f,-1.12f,-.06f),new(1.5f,1.12f,2.28f),.052f,p=>{float seam=MathF.Abs(MathF.IEEERemainder(p.Z,.36f));return new(seam<.03f&&p.X>-.2f&&p.Z<1.95f?.7f:0,p.Z>2.0f?1:0,seam<.07f?.7f:0);}),grass,.06f,1.62f,t=>{float up=Ease(t,.06f,.5f);float shake=.035f*MathF.Sin(t*80)*Ease(t,.5f,.8f);float slump=Ease(t,crack,1.4f);return new(Stand(way,SZ)*new Basis(SY,.12f*Ease(t,.6f,crack)+.5f*slump)*Basis.FromScale(new Vector3(1.05f,1.1f,1.1f*(1-.55f*slump))),ledge+side*shake-SZ*(2.6f*(1-up)+.5f*slump));},.08f,.26f,(q,t)=>q.SetShaderParameter("ember",.1f+.9f*Ease(t,.55f,crack)*(1-Ease(t,1.0f,1.4f))));
        TurfKick(f,ledge,.12f,12,1.4f);GraveDust(f,ledge,.14f,1.1f,dust);HcGrow(f.Floor("Ledge's root",ledge+SZ*.05f,3.0f,SodDark,Surface.Fracture,1),.1f,.2f,2.5f,.3f);Pop(f.Light("Ledge cracks",ledge+way*.9f+SZ*1.7f+face*.6f,2.6f,pale,Surface.Starburst,1),crack-.01f,.16f);
        // Each slab that peels away is wider than the one before.
        const int rows=5;for(int j=0;j<rows;j++)for(int k=0;k<=j&&k<4;k++){
            int id=j*4+k,jj=j,kk=k;float w=.62f+.14f*j;float off=(k-(Math.Min(j,3))*.5f)*.62f;float go=crack+.055f*j+.02f*k;float at=hit-.09f+.035f*j;float reach=run*(.42f+.145f*j);var from=ledge+way*(.75f+.05f*j)+SZ*(2.2f-.3f*j)+side*(off*.6f);var end=ledge+way*(1.3f+reach)+side*(off*1.05f+.1f*MathF.Sin(id*2.1f))+SZ*(.13f+.07f*(id%3));
            Vector3 At(float t)=>Track(t,(go,from,from,1),(go+.2f,from.Lerp(end,.24f)with{Z=.5f},from+way*.5f+SZ*.15f,1.5f),(at+.12f,end,from.Lerp(end,.65f)with{Z=.55f+.25f*(id%2)},.9f));
            Flesh(f,null,"Loose slab",()=>Of("ogre scree "+id%3,p=>ScreeSlab(p,id%3),new(-.92f,-.68f,-.17f),new(.92f,.68f,.17f),.0285f,p=>{float r=new Vector2(p.X*.72f,p.Y).Length();return new(r>.44f&&MathF.Abs(p.Z)<.05f?.7f:0,p.Z>.05f&&MathF.Sin(p.X*5+p.Y*7)>.4f?.6f:0,MathF.Sin(p.X*9-p.Y*4)>.7f?.4f:0);}),slate,go,2.6f,t=>{float u=Ease(t,go,at+.12f);float roll=(1-u)*(4.5f+.7f*(id%3));var rest=new Basis(way,.16f*MathF.Sin(id*1.7f))*new Basis(side,.2f*MathF.Cos(id*2.3f));return Put(At(t)-SZ*(.4f*Ease(t,2.3f,2.6f)),new Basis(side,roll)*rest*Stand(way,SZ)*new Basis(SZ,id*1.3f),w*1.15f);},.04f,.24f,(q,t)=>q.SetShaderParameter("ember",.15f+.6f*Near(MathF.Abs(t-hit),.25f)));if(k%2==0)TurfKick(f,end with{Z=.04f},at+.1f,3,.6f);
        }
        for(int j=0;j<22;j++){float at=crack+.05f+.03f*j;float o=(j*.618f)%1-.5f;var p=ledge+way*(1.0f+run*.24f*(j%4))+side*(o*1.8f)+SZ*.9f;var e=p+way*(1.2f+.4f*(j%3))+side*(o*.4f);var chip=f.Ovoid("Scree",p,way,.1f+.04f*(j%3),.15f,j%3==0?new("8f9a90"):new("565c58"),Surface.Bark);Arc(chip,p,e with{Z=.06f},.35f,7);Brief(chip,at,.44f);}
        for(int j=0;j<7;j++){float at=1.04f+.09f*j;var p=ledge+way*(1.2f+run*.14f*j);GraveDust(f,p with{Z=.03f},at,.8f,dust);}
        for(int row=0;row<c.Marks.Length;row++){int m=c.Marks[row];var chest=HcChest(c,m);HcBurst(c,HcWorld(m),hit,4.7f,12);Pop(f.Light("Slide strikes",chest-way*.3f+face*.7f,3.6f,pale,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,chest-SZ*.2f,way,1.4f,9,new("8f9a90"),hit,.15f);Stagger(c,m,hit,way,.55f,.44f,1.0f);HcLamp(f.Hub("Slide lamp",chest+fh*1.1f),c,dust,4,.6f,hit-.02f,2.1f);}
        // One more plate comes down on the chosen foe's next turn and breaks it in half.
        {int m=c.Marks[0];var bar=HcCrown(c,m)+SZ*.44f+face*.15f;const float snap=1.9f;Vector3 At(float t)=>Track(t,(1.62f,bar+SZ*1.5f-x*.4f,bar+SZ*1.5f,1),(1.74f,bar+SZ*1.35f+x*.3f,bar+SZ*1.7f,1),(snap,bar+SZ*.12f+x*.36f,bar+SZ*1.2f+x*.4f,2.2f),(2.24f,(HcFoot(c,m)+x*1.25f+fh*.9f)with{Z=.12f},bar+x*1.0f+SZ*.9f,1.5f));
            Flesh(f,null,"Last plate",()=>Of("ogre scree 1",p=>ScreeSlab(p,1),new(-.92f,-.68f,-.17f),new(.92f,.68f,.17f),.0285f,p=>new(0,0,0)),slate,1.62f,2.6f,t=>{var stand=Stand(face,x);return Put(At(t),new Basis(face,3.5f*Ease(t,snap,2.24f))*stand,.72f);},.06f,.2f,(q,t)=>q.SetShaderParameter("ember",.3f+1.0f*Near(MathF.Abs(t-snap),.15f)));
            Pop(f.Light("Bar breaks",bar+x*.35f+face*.4f,2.6f,pale,Surface.Starburst,1),snap-.01f,.18f);for(int j=0;j<7;j++){var p=bar+x*(.0f+.12f*j)+face*.1f;var chip=Lit(f.Limb("Turn broken off",p-x*.055f,p+x*.055f,.16f,AquaEdge,Surface.Mint),.7f);Arc(chip,p,(p+x*(.3f+.1f*j)+fh*(.4f+.1f*(j%3)))with{Z=.06f},.5f,8);Brief(chip,snap+.006f*j,.55f);}Stagger(c,m,snap+.02f,way,.1f,.12f,.4f);}
        return 0;
    }

    // ── Both Hands · the great clap ──────────────────────────────────────────
    static float GreatHand(Vector3 p)
    {
        // An open hand. The palm looks along +X, the fingers go up +Z and the thumb is at +Y.
        float d=Slab(p,new(-.02f,0,.08f),new(.15f,.46f,.46f),.14f);d=Bite(d,Egg(p,new(.24f,0,.08f),new(.16f,.32f,.34f)),.08f);float[] tall=[.66f,.86f,.92f,.76f];for(int j=0;j<4;j++){float y=-.39f+.26f*j;float spread=(j-1.5f)*.2f;var a=new Vector3(-.02f,y,.48f);var b=a+new Vector3(-.03f,spread*.5f,tall[3-j]*.45f);var e=a+new Vector3(.03f,spread,tall[3-j]*.8f);var g=a+new Vector3(.12f,spread*1.15f,tall[3-j]*1.1f);d=Join(d,Chain(p,.05f,(a,.125f),(b,.108f),(e,.1f),(g,.07f)),.03f);foreach(var q in new[]{b,e})d=Join(d,Egg(p,q-SX*.03f,new(.115f,.118f,.085f)),.02f);}
        d=Join(d,Chain(p,.06f,(new(0,.36f,-.16f),.17f),(new(.05f,.66f,.12f),.14f),(new(.12f,.8f,.4f),.09f)),.05f);d=Join(d,Chain(p,.1f,(new(-.03f,0,-.32f),.33f),(new(-.04f,0,-.72f),.28f),(new(-.02f,0,-1.12f),.32f)),.1f);
        return MathF.Max(d,-p.Z-1.14f-.05f*MathF.Sin(p.Y*11))+.018f*MathF.Sin(p.X*9+p.Z*4)*MathF.Sin(p.Y*8)*MathF.Sin(p.Z*7);
    }
    float GreatClap(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=OgreStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var fh=(face with{Z=0}).Normalized();Color sun=new("ffd86a"),white=new("fffbe6"),deep=new("7a4a0c");
        var clay=Ogrish(new("6e4a2a"),new("a88458"),new("ffb848"),.55f,2.2f);float size=1.3f;var across=(x*.94f+fh*.34f).Normalized();var mid=foot+fh*.12f+SZ*1.12f;
        foreach(int k in new[]{-1,1}){
            int kk=k;var o=across*k;var root=mid+o*1.75f-SZ*2.7f;Vector3 At(float t)=>Track(t,(.08f+.04f*(k+1),root,root,1),(.52f,mid+o*1.7f,root+SZ*3.2f,1),(.82f,mid+o*1.55f+SZ*.12f,mid+o*1.6f+SZ*.2f,1),(1.3f,mid+o*2.35f+SZ*.3f,mid+o*2.2f+SZ*.35f,1),(1.4f,mid+o*2.4f+SZ*.28f,mid+o*2.4f+SZ*.3f,1),(hit,mid+o*(.27f*size),mid+o*1.7f+SZ*.2f,2.1f),(1.72f,mid+o*(.3f*size),mid+o*(.27f*size),1),(2.0f,mid+o*1.35f+SZ*.15f,mid+o*.8f,1),(2.6f,root,mid+o*1.7f-SZ*.8f,1.2f));
            Flesh(f,null,"Great hand",()=>Of("ogre hand",GreatHand,new(-.42f,-.82f,-1.18f),new(.36f,1.0f,1.7f),.0315f,p=>{float palm=new Vector2(p.Y,p.Z-.08f).Length();float line=MathF.Min(MathF.Abs(p.Z-.2f-.18f*MathF.Sin(p.Y*3)),MathF.Min(MathF.Abs(p.Z+.02f+.2f*p.Y),MathF.Abs(p.Y-.14f-.3f*p.Z*p.Z)));bool inside=p.X>-.02f&&palm<.42f;bool nail=p.X<-.0f&&p.Z>1.12f;return new(inside&&line<.03f?1:0,nail||p.X>.02f&&p.Z>.5f?.7f:inside?.35f:0,p.X<-.1f&&p.Z<.0f?.5f:0);}),clay,.08f+.04f*(k+1),2.58f,t=>{var look=(-o+fh*(.75f*(1-Ease(t,1.44f,1.56f)*(1-Ease(t,1.72f,1.95f))))).Normalized();var up=(SZ+o*(.12f*Ease(t,.9f,1.3f)-.12f*Ease(t,1.4f,hit))).Normalized();look=(look-up*up.Dot(look)).Normalized();float wag=.1f*MathF.Sin(t*9+kk)*(1-Ease(t,1.2f,1.34f));var b=Stand(look,up);if(kk>0)b=b*Basis.FromScale(new Vector3(1,1,1));return new(new Basis(look,wag+.12f*kk)*b*Basis.FromScale(new Vector3(size*(1-.25f*Tug(t,hit,.2f)),size*(1+.06f*Tug(t,hit,.2f)),size)),At(t));},.06f,.2f,(q,t)=>q.SetShaderParameter("ember",.25f+.7f*Ease(t,.9f,1.5f)*(1-Ease(t,1.8f,2.2f))+.7f*Near(MathF.Abs(t-hit),.2f)));
            TurfKick(f,(foot+o*1.75f)with{Z=.03f},.16f,10,1.0f);GraveDust(f,(foot+o*1.75f)with{Z=.02f},.16f,.8f,sun);HcGrow(f.Floor("Hand's hole",(foot+o*1.75f)with{Z=.05f},1.7f,SodDark,Surface.Fracture,1),.12f,.14f,2.5f,.3f);Pop(f.Light("Spit in the palm",mid+o*1.5f+SZ*.2f+face*.3f,1.4f,sun,Surface.Starburst,.8f),.8f,.18f);
            for(int j=-1;j<2;j++){int jj=j;InkStroke(f,"Hand's sweep",t=>At(t)+SZ*(.5f*jj*size+.2f)+o*.2f,t=>(Math.Clamp(t-.11f,1.41f,hit-.004f),Math.Clamp(t,1.414f,hit)),face,SZ,.18f,.16f,1.41f,hit+.14f,(white,sun,deep));}
        }
        // The clap goes out in a ring that stands on edge between the hands.
        foreach(var (at,wide) in new[]{(hit,3.4f),(hit+.07f,2.5f)})Flesh(f,null,"Clap ring",()=>Of("ogre clap",p=>{float a=MathF.Atan2(p.Z,p.Y),r=new Vector2(p.Y,p.Z).Length();return (new Vector2(r-1+.06f*MathF.Sin(a*8),p.X*.9f).Length()-.075f)*.8f;},new(-.11f,-1.18f,-1.18f),new(.11f,1.18f,1.18f),.0295f,p=>new(1,0,0)),Ogrish(new("b07a20"),white,sun,.8f,.5f),at,at+.38f,t=>{float u=(t-at)/.38f;return new(Stand((across*.5f+face).Normalized(),SZ)*Basis.FromScale(new Vector3(1,1,1)*(.4f+wide*(1-(1-u)*(1-u))*.62f)),mid+SZ*.2f);},.01f,.2f);
        HcBurst(c,HcWorld(m),hit,6.0f,15);Pop(f.Light("Clap",chest+face*1.3f,5.4f,white,Surface.Starburst,1),hit-.01f,.22f);Slivers(f,chest,SZ,1.8f,12,sun,hit,.14f);GraveDust(f,foot,hit,1.0f,sun);TurfKick(f,foot,hit,12,1.7f);Heave(c,m,hit,0,-fh,.05f,-.42f,.42f);Stagger(c,m,1.96f,-fh,.22f,.5f,.8f);HcLamp(f.Hub("Clap lamp",chest+fh*1.6f),c,sun,5,1.0f,hit-.02f,2.2f);
        // That was all he had. He is slow for a turn.
        return 0;
    }

    // ── Big Brother · the patchwork ──────────────────────────────────────────
    static float PatchPlate(Vector3 p,int kind)
    {
        // Different things that were once something else. All face +X and all are about a unit wide.
        float d=kind switch{
            0=>Join(MathF.Max(new Vector2(p.Y,p.Z).Length()-.47f,MathF.Abs(p.X+.25f*(p.Y*p.Y+p.Z*p.Z)-.05f)-.035f)*.8f,Join(Egg(p,new(.06f,0,0),new(.12f,.12f,.12f)),Hoop(p,new(-.01f,0,0),SX,.45f,.045f),.02f),.02f),
            1=>MathF.Min(MathF.Min(Slab(p,new(0,-.3f,0),new(.05f,.13f,.48f),.02f),Slab(p,new(0,0,.02f),new(.05f,.13f,.47f),.02f)),MathF.Min(Slab(p,new(0,.3f,-.01f),new(.05f,.13f,.48f),.02f),MathF.Min(Slab(p,new(.06f,0,.28f),new(.03f,.45f,.06f),.01f),Slab(p,new(.06f,0,-.28f),new(.03f,.45f,.06f),.01f)))),
            2=>Join(MathF.Max(Slab(p,default,new(.045f,.46f,.46f),.05f)-.0f,-1),Join(Rod(p,new(.05f,-.4f,-.4f),new(.05f,.4f,.4f),.04f,.04f),Rod(p,new(.05f,.4f,-.4f),new(.05f,-.4f,.4f),.04f,.04f),.02f),.02f),
            _=>Slab(p,new(-.02f,0,0),new(.05f,.47f,.45f),.07f)+.03f*MathF.Sin(p.Y*7)*MathF.Sin(p.Z*6)};
        foreach(int a in new[]{-1,1})foreach(int b in new[]{-1,1})d=Join(d,Egg(p,new(.06f,.38f*a,.38f*b),Vector3.One*.05f),.01f);return d;
    }
    static float PatchLace(Vector3 p)
    {
        // Rope laced between two plates, along Z.
        float d=1e9f;for(int j=0;j<4;j++){float z=-.36f+.24f*j;d=Join(d,Chain(p,.01f,(new(.06f,-.12f,z-.08f),.028f),(new(.1f,0,z),.032f),(new(.06f,.12f,z+.08f),.028f)),.01f);}return d;
    }
    float PatchworkLine(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=OgreStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();int me=c.Who.Id;Color warm=new("c89aff"),white=new("f6ecff"),deep=new("2c1450");
        RotSkin[] stuff=[Ogrish(new("54505c"),new("b0a6bc"),warm,.4f,1.4f,.3f,.5f),Ogrish(new("6a4526"),new("8a8078"),warm,.35f,2.2f),Ogrish(new("7a3a2c"),new("c89a54"),warm,.35f,1.6f),Ogrish(new("5c4a34"),new("a08050"),warm,.35f,1.8f)];var rope=Ogrish(OgreRope,new("d8b878"),warm,.1f,1.2f);
        var party=c.Marks.OrderBy(m=>HcFoot(c,m).Dot(x)).ToArray();var mid=party.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/party.Length;var foes=WatchWay(c,s.Foe)with{Z=0};foes=foes.Normalized();var line=SZ.Cross(foes).Normalized();if(line.Dot(x)<0)line=-line;var centre=(mid+foes*2.1f)with{Z=0};const int wide=5,tallN=2;const float cell=1.0f;
        // It starts as one square bundle, and opens plate by plate like a folded cloth.
        for(int i=0;i<wide;i++)for(int j=0;j<tallN;j++){
            int ii=i,jj=j,id=i*2+j,kind=(i*3+j*2+(i>2?1:0))%4;int step=Math.Abs(i-2);float born=.06f+.02f*j;float open=.5f+.2f*step+.12f*j;int owner=party[Math.Clamp(i*party.Length/wide,0,party.Length-1)];
            Vector3 Home(float t){float bob=.04f*MathF.Sin(t*3+ii);return centre+line*((ii-2)*cell)+foes*(-.14f*(ii-2)*(ii-2)*.5f)+SZ*(.62f+jj*cell+bob);}
            Transform3D Pose(float t){
                float u=Ease(t,open,open+.24f);var stack=centre+foes*(.12f*id-.5f)+SZ*(.75f+.35f*Ease(t,.06f,.3f));var home=Home(t);var arc=stack.Lerp(home,u)+foes*(.75f*Crest(u))+SZ*(.25f*Crest(u));float flip=(1-u)*MathF.PI*(ii<2?-1:1);var b=Stand(foes,SZ);if(ii!=2)b=new Basis(SZ,flip*(step>0?1:0))*b;else b=new Basis(line,(1-u)*jj*2.8f)*b;
                float brace=.1f*Tug(t,hit,.35f);return Put(arc-foes*brace,b,.98f*(.4f+.6f*Ease(t,born,born+.18f)));}
            Flesh(f,null,"Patch",()=>Of("ogre patch "+kind,p=>PatchPlate(p,kind),new(-.18f,-.56f,-.56f),new(.24f,.56f,.56f),.0265f,p=>{float r=new Vector2(p.Y,p.Z).Length();bool rivet=MathF.Abs(MathF.Abs(p.Y)-.38f)<.06f&&MathF.Abs(MathF.Abs(p.Z)-.38f)<.06f&&p.X>.05f;bool edge=MathF.Max(MathF.Abs(p.Y),MathF.Abs(p.Z))>.44f;return new(rivet?.9f:kind==0&&MathF.Abs(r-.3f)<.02f?.7f:kind==3&&MathF.Abs(MathF.Abs(p.Y)-MathF.Abs(p.Z))<.03f?.6f:0,kind==0?(r>.4f||r<.13f?1:0):kind==1?(MathF.Abs(MathF.Abs(p.Z)-.28f)<.07f&&p.X>.05f?1:0):kind==2?(MathF.Abs(MathF.Abs(p.Y)-MathF.Abs(p.Z))<.06f?1:0):edge?.8f:0,edge&&kind!=3?.4f:0);}),stuff[kind],born,2.5f,Pose,.06f,.3f,(q,t)=>q.SetShaderParameter("ember",.15f+.7f*Near(MathF.Abs(t-open-.22f),.12f)+1.0f*Near(MathF.Abs(t-hit),.3f)));
            if(i<wide-1)Flesh(f,null,"Lacing",()=>Of("ogre lace",PatchLace,new(.0f,-.18f,-.5f),new(.16f,.18f,.44f),.0145f,p=>new(p.X>.1f?.3f:0,MathF.Sin(p.Z*60+p.Y*40)>.4f?.6f:0,0)),rope,1.0f+.08f*step+.05f*j,2.5f,t=>Put(Home(t)+line*(cell*.5f)-foes*(.1f*Tug(t,hit,.35f)),Stand(foes,SZ),1.0f),.12f,.3f);
            Pop(f.Light("Patch lands",centre+line*((i-2)*cell)+SZ*(.62f+j*cell)+face*.3f,1.0f,white,Surface.Starburst,.8f),open+.22f,.1f);
        }
        foreach(int k in new[]{-1,1}){var p=centre+line*(2.62f*k)-foes*.3f;HcGrow(f.Limb("Tent pole",p,p+SZ*2.35f,.12f,OgreBark,Surface.Bark),.96f,.16f,2.5f,.3f);HcGrow(f.Limb("Pole cap",p+SZ*2.33f,p+SZ*2.55f,.2f,new("b0a6bc"),Surface.Bronze,kind:Shape.Cone),1.06f,.1f,2.5f,.3f);TurfKick(f,p,.98f,4,.5f);}
        // He puts his weight behind it, and the whole line stands.
        Pop(f.Light("Line stands",centre+SZ*1.1f+face*.8f,4.4f,white,Surface.Starburst,1),hit-.01f,.2f);Brief(f.Floor("Line's ring",(mid with{Z=.06f}),8.5f,warm,Surface.Wave,1),hit,.45f,.12f);GraveDust(f,centre+line*1.5f,hit,.7f,warm);GraveDust(f,centre-line*1.5f,hit,.7f,warm);HcLamp(f.Hub("Patchwork lamp",centre+fh*1.2f+SZ*1.2f),c,warm,5,.7f,1.2f,2.3f);
        int weak=s.Other;
        for(int row=0;row<c.Marks.Length;row++){int m=c.Marks[row],rr=row;var chest=HcChest(c,m);Pop(f.Light("Covered",chest+face*.6f,2.4f,white,Surface.Starburst,.95f),hit+.03f,.18f);Heave(c,m,hit+.02f,.06f,foes,-.06f,.08f,.4f);}
        // One rope goes from his belt to the weakest of them. What hurts that one goes through him.
        var a0=HcChest(c,me)-SZ*.25f;var b0=HcChest(c,weak)-SZ*.05f;var w0=(b0-a0);float len=w0.Length();w0/=len;var up0=(SZ-w0*w0.Z).Normalized();
        Flesh(f,null,"Guard rope",()=>Of("ogre rope",RopeLength,new(-.08f,-.08f,-.01f),new(.08f,.08f,1.01f),.0085f,p=>new(0,MathF.Sin(p.Z*66)>.6f?.7f:0,0)),rope,1.7f,2.7f,t=>{float u=Ease(t,1.7f,1.9f);return new(Stand(up0,w0)*Basis.FromScale(new Vector3(1.35f,1.35f,len*u+.01f)),a0+SZ*(.05f*MathF.Sin(t*30)*(1-Ease(t,1.9f,2.1f))));},.02f,.16f,(q,t)=>q.SetShaderParameter("ember",.3f));
        Flesh(f,null,"Guard plate",()=>Of("ogre patch 0",p=>PatchPlate(p,0),new(-.18f,-.56f,-.56f),new(.24f,.56f,.56f),.0265f,p=>new(MathF.Abs(new Vector2(p.Y,p.Z).Length()-.3f)<.02f?.7f:0,new Vector2(p.Y,p.Z).Length()>.4f?1:0,0)),stuff[0],1.84f,2.72f,t=>Put(b0+(foes+fh*.8f).Normalized()*(.62f+.6f*(1-Ease(t,1.84f,1.98f))),Stand((foes+fh*.8f).Normalized(),SZ),.95f),.06f,.18f,(q,t)=>q.SetShaderParameter("ember",.3f+.9f*Near(MathF.Abs(t-1.97f),.15f)));
        Pop(f.Light("Guarded",b0+face*.8f,2.4f,white,Surface.Starburst,1),1.95f,.18f);
        return 0;
    }
}
