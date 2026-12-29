using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static ScrollsAndSlots.Carved;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

// The Human Wizard's casts. Things a tower keeps: cut crystal, instruments, molten glass, a pocket of weather and a page that answers back.
public partial class Valley
{
    public MarshalCase? WizardStudy;
    static readonly Color WizViolet=new("8a5cf0"),WizPale=new("f1eaff"),WizDeep=new("1c0f4a"),WizCrystal=new("5a3cb0"),WizLilac=new("b79cf4"),WizBrass=new("c8944a"),WizIce=new("8fdcff"),WizFrost=new("5aa0d8"),WizSnow=new("dff4ff"),WizNight=new("0c2a5a");
    // A cut crystal from a to b: six flat sides and a point at each end.
    static float Gem(Vector3 p,Vector3 a,Vector3 b,float r,float pa,float pb)
    {
        var w=b-a;float l=w.Length();w/=l;var u=(MathF.Abs(w.Z)>.9f?SX:SZ).Cross(w).Normalized();var v=w.Cross(u);var o=p-a;float h=o.Dot(w);float y=o.Dot(u),z=o.Dot(v);const float s=MathF.PI/3;
        float ang=MathF.Atan2(z,y);ang-=MathF.Floor(ang/s+.5f)*s;float flat=MathF.Sqrt(y*y+z*z)*MathF.Cos(ang);float taper=MathF.Min(1,MathF.Min(h/pa,(l-h)/pb));return MathF.Max(flat-r*taper,MathF.Max(-h,h-l))*.8f;
    }
    // Where two flat sides of that crystal meet, for the light that runs along its edges.
    static float GemEdge(Vector3 p,Vector3 a,Vector3 b)
    {
        var w=(b-a).Normalized();var u=(MathF.Abs(w.Z)>.9f?SX:SZ).Cross(w).Normalized();var v=w.Cross(u);var o=p-a;const float s=MathF.PI/3;float ang=MathF.Atan2(o.Dot(v),o.Dot(u));ang-=MathF.Floor(ang/s+.5f)*s;return MathF.Abs(ang)/(s*.5f);
    }
    static RotSkin Cut(Color body,Color second,Color glow,float ember=.8f)=>new(body,second,glow,glow.Darkened(.1f),ember,.6f,.75f,0,.15f,.008f);

    // ── Spark · the crystal comet ────────────────────────────────────────────
    static float RuneRing(Vector3 p,float r,int teeth)
    {
        float a=MathF.Atan2(p.Y,p.X),q=new Vector2(p.X,p.Y).Length();float d=MathF.Max(MathF.Abs(q-r)-.035f,MathF.Abs(p.Z)-.06f)*.85f;float cell=MathF.Tau/teeth;float b=(MathF.Floor(a/cell)+.5f)*cell;var o=new Vector3(MathF.Cos(b),MathF.Sin(b),0);var t=new Vector3(-o.Y,o.X,0);
        d=Join(d,Rod(p,o*(r+.02f),o*(r+.13f),.035f,.03f),.01f);d=Join(d,Rod(p,o*(r+.12f)-t*.05f,o*(r+.12f)+t*.05f,.025f,.025f),.01f);return Join(d,Hoop(p,new(0,0,.06f),SZ,r,.022f),.01f);
    }
    float SparkComet(Casting c)
    {
        c.Beats(.36f,.58f,1.02f,1.62f);
        const float go=.42f,hit=.72f;
        var f=WakeRoom(c,1.74f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var fh=(face with{Z=0}).Normalized();
        var ice=Cut(new("1f549c"),new("8cc8f0"),WizIce,.55f);var brass=Court(new("8a6a3c"),new("e0b868"),WizIce,.8f,.2f,.02f,1.2f,.4f);
        var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var hand=HcChest(c,c.Who.Id)+d*1.15f+SZ*.55f;var to=chest-d*.1f+face*.25f;var bend=hand.Lerp(to,.5f)+SZ*1.5f-x*.4f;
        Vector3 At(float t)=>t<go?hand+SZ*(.06f*MathF.Sin(t*11)):Track(t,(go,hand,hand,1),(hit,to,bend,1.35f));Vector3 Way(float t){float u=Math.Clamp(t,go+.02f,hit-.02f);return (At(u+.015f)-At(u-.015f)).Normalized();}
        ArrayMesh Shard()=>Of("wizard shard",p=>Gem(p,new(-.42f,0,0),new(.62f,0,0),.17f,.26f,.62f),new(-.46f,-.22f,-.22f),new(.66f,.22f,.22f),.0205f,p=>{float e=GemEdge(p,new(-.42f,0,0),new(.62f,0,0));return new(e>.86f?.9f:p.X>.42f?.7f:.12f,p.X<-.2f?.8f:0,0);});
        // Five shards fly together out of the air and lock.
        for(int j=0;j<5;j++){int jj=j;float a=j*1.2566f;var o=new Vector3(0,MathF.Cos(a),MathF.Sin(a));Flesh(f,null,"Comet shard",Shard,ice,.05f+.03f*j,hit+.01f,t=>{float shut=Ease(t,.08f+.03f*jj,.3f+.02f*jj);var w=Way(t);var up=(SZ-w*w.Z).Normalized();var b=Stand(w,up)*new Basis(SX,t*(t<go?4:13));var q=o*(.17f+1.0f*(1-shut))-SX*(.7f*(1-shut));return Put(At(t)+b*q,b*new Basis(o.Cross(SX),(1-shut)*(1.2f+jj)-.2f*shut),.9f);},.05f,.01f,(q,t)=>q.SetShaderParameter("ember",.5f+.9f*Near(MathF.Abs(t-.33f),.1f)+.5f*Ease(t,go,hit)));}
        Flesh(f,null,"Comet heart",()=>Of("wizard heart",p=>Gem(p,new(-.34f,0,0),new(.56f,0,0),.2f,.25f,.5f),new(-.38f,-.25f,-.25f),new(.6f,.25f,.25f),.021f,p=>new(1,0,0)),Cut(WizIce,WizPale,WizPale,1.1f),.26f,hit+.01f,t=>{var w=Way(t);return Put(At(t),Stand(w,(SZ-w*w.Z).Normalized())*new Basis(SX,-t*9),.85f);},.1f,.01f);
        // Two instrument rings turn round it. They stay in the hand when it is thrown.
        foreach(int k in new[]{0,1})Flesh(f,null,"Turning ring",()=>Of("wizard ring "+k,p=>RuneRing(p,k==0?.66f:.86f,k==0?10:14),new(-1.05f,-1.05f,-.1f),new(1.05f,1.05f,.1f),.0265f,p=>{float q=new Vector2(p.X,p.Y).Length();return new(q>(k==0?.7f:.9f)?1:0,p.Z>.04f?1:0,0);}),brass,.06f+.05f*k,.96f,t=>Put(hand,Stand(d,(SZ-d*d.Z).Normalized())*new Basis(k==0?SY:SZ,t*(k==0?7:-6))*new Basis(SX,.9f*k+.3f),(.55f+.45f*Ease(t,.06f,.26f))*(1+.25f*Tug(t,go,.3f))),.1f,.2f);
        Pop(f.Light("Comet locks",hand+face*.3f,2.2f,WizSnow,Surface.Starburst,1),.35f,.16f);
        for(int j=0;j<3;j++){int jj=j;InkStroke(f,"Comet tail",t=>{var w=Way(t);var side=w.Cross(SZ).Normalized();float a=t*22+jj*2.094f;return At(t)-w*.35f+(side*MathF.Cos(a)+side.Cross(w)*MathF.Sin(a))*.17f;},t=>(Math.Clamp(t-.2f,go,hit-.004f),Math.Clamp(t,go+.004f,hit)),face,SZ,j==0?.14f:.09f,.26f,go,hit+.22f,(WizSnow,WizIce,WizNight));}
        // Splinters shed on the way stand in the grass.
        for(int j=0;j<6;j++){int jj=j;float at=go+.045f*(j+1);var p=At(at);var g=(p+x*(.25f*((j%2)*2-1)))with{Z=0};float land=at+.14f;Flesh(f,null,"Shed splinter",Shard,ice,at,1.5f,t=>{float u=Math.Clamp((t-at)/(land-at),0,1);var fall=(-SZ+d*.35f+x*(.2f*((jj%2)*2-1))).Normalized();return Put(p.Lerp(g+SZ*.14f,u*u),Stand(fall,(fh-fall*fh.Dot(fall)).Normalized())*new Basis(SX,jj),.42f+.06f*(jj%3));},.03f,.25f);Pop(f.Light("Splinter lands",g+SZ*.12f,.6f,WizIce,Surface.Starburst,.8f),land-.01f,.1f);}
        // It bursts into a frost star with six arms.
        Flesh(f,null,"Frost star",()=>Of("wizard frost star",p=>{float d2=Gem(p,new(0,0,-.2f),new(0,0,.2f),.2f,.12f,.12f);float a=MathF.Atan2(p.Y,p.X);float cell=MathF.PI/3;float b=MathF.Floor(a/cell+.5f)*cell;var q=p.Rotated(SZ,-b);d2=Join(d2,Gem(q,new(.05f,0,0),new(1.15f,0,0),.085f,.1f,.4f),.02f);foreach(int k in new[]{-1,1}){d2=Join(d2,Gem(q,new(.46f,0,0),new(.74f,.27f*k,0),.05f,.05f,.2f),.01f);d2=Join(d2,Gem(q,new(.74f,0,0),new(.94f,.18f*k,0),.04f,.05f,.15f),.01f);}return d2;},new(-1.18f,-1.18f,-.22f),new(1.18f,1.18f,.22f),.0285f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(r<.22f||r>.85f?.9f:.2f,r>.5f?.7f:0,0);}),ice,hit-.01f,1.46f,t=>Put(chest+SZ*.1f-face*(.5f+.1f*Ease(t,hit,1.0f)),Stand(x.Rotated(face,.3f+.5f*(t-hit)),face),1.5f*(.35f+.65f*Ease(t,hit-.01f,hit+.07f))),.01f,.26f,(q,t)=>q.SetShaderParameter("ember",.6f+1.2f*Near(MathF.Abs(t-hit),.3f)));
        HcBurst(c,HcWorld(m),hit,4.2f,9);Pop(f.Light("Comet breaks",chest+face*.8f,3.4f,WizSnow,Surface.Starburst,1),hit-.01f,.16f);Slivers(f,chest+face*.3f,d,1.4f,11,WizIce,hit,.11f);Stagger(c,m,hit,d,.26f,.26f,.8f);HcLamp(f.Hub("Comet lamp",chest+fh*1.1f),c,WizIce,4,.9f,hit-.02f,1.3f);
        return 0;
    }

    // ── Nova · the star of spikes ────────────────────────────────────────────
    static float SpikeCluster(Vector3 p,int kind)
    {
        float d=Gem(p,new(0,0,-.12f),new(.06f,0,1.0f),.19f,.1f,.62f);int n=2+kind;for(int j=0;j<n;j++){float a=j*2.1f+kind*1.3f+.6f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);d=MathF.Min(d,Gem(p,o*.1f-SZ*.1f,o*(.34f+.04f*(j%2))+SZ*(.62f-.1f*(j%3)),.11f,.1f,.4f));}return d;
    }
    float SpikeNova(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float sink=.46f,hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=WizardStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var ice=Cut(new("3a2c96"),new("8fa4ec"),new("a8b4ff"),.6f);
        ArrayMesh Cluster(int k)=>Of("wizard spikes "+k,p=>SpikeCluster(p,k),new(-.5f,-.5f,-.14f),new(.5f,.5f,1.02f),.0245f,p=>new(p.Z>.72f?.8f:.08f,p.Z>.5f?.8f:0,p.Z<.2f?.5f:0));
        var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length+fh*1.0f;mid.Z=0;var hand=HcChest(c,c.Who.Id)+SZ*.7f+((mid-HcFoot(c,c.Who.Id))with{Z=0}).Normalized()*.7f;
        Vector3 Seed(float t)=>Track(t,(.04f,hand,hand,1),(.16f,hand,hand,1),(sink,mid,hand.Lerp(mid,.5f)+SZ*2.7f,1.15f));
        Flesh(f,null,"Violet seed",()=>Of("wizard seed",p=>MathF.Min(Gem(p,new(0,0,-.34f),new(0,0,.34f),.22f,.3f,.3f),MathF.Min(Gem(p,new(-.28f,0,0),new(.28f,0,0),.1f,.2f,.2f),Gem(p,new(0,-.28f,0),new(0,.28f,0),.1f,.2f,.2f))),new(-.32f,-.32f,-.38f),new(.32f,.32f,.38f),.0165f,p=>new(p.Length()<.2f||MathF.Abs(p.Z)>.26f?1:.25f,.3f,0)),ice,.04f,sink+.05f,t=>Put(Seed(t)-SZ*(.6f*Ease(t,sink,sink+.05f)),new Basis((SZ+x*.4f).Normalized(),t*11),.4f+.6f*Ease(t,.04f,.16f)),.05f,.03f,(q,t)=>q.SetShaderParameter("ember",1.2f));
        InkStroke(f,"Seed's road",t=>Seed(t),t=>(Math.Clamp(t-.16f,.16f,sink-.004f),Math.Clamp(t,.164f,sink)),face,SZ,.1f,.22f,.16f,sink+.18f,(WizPale,WizLilac,WizDeep));
        Pop(f.Light("Seed sinks",mid+SZ*.25f,2.4f,WizPale,Surface.Starburst,1),sink-.01f,.16f);HcGrow(f.Floor("Frozen turf",mid+SZ*.045f,2.2f,WizSnow,Surface.Fracture,.9f),sink,.2f,1.9f,.2f);HcLamp(f.Hub("Nova lamp",mid+SZ*.9f),c,new("8a8cff"),5,.7f,sink,1.6f);
        // Two rows run to the foes and four to nobody. Each spike is taller than the one before.
        var rows=c.Marks.Select(m=>(To:HcFoot(c,m)with{Z=0},M:m)).ToList();float first=MathF.Atan2(rows[0].To.Y-mid.Y,rows[0].To.X-mid.X);var ends=rows.Select(r=>r.To).ToList();
        for(int k=0;ends.Count<6&&k<12;k++){float a=first+k*MathF.Tau/12+.26f;var w=new Vector3(MathF.Cos(a),MathF.Sin(a),0);if(ends.All(e=>(e-mid).Normalized().Dot(w)<.76f))ends.Add(mid+w*(2.2f+.3f*(k%2)));}
        for(int r=0;r<ends.Count;r++){
            bool foe=r<rows.Count;var way=ends[r]-mid;float len=way.Length();way/=len;const int n=4;
            for(int j=0;j<n;j++){int kind=(r+j)%3,rr=r,jj=j;float u=(j+.7f)/n;float at=.52f+.46f*u;var p=mid+way*(len*u*(foe?.82f:1))+way.Cross(SZ)*(.13f*((j%2)*2-1));float tall=(foe?1:.72f)*(.5f+.85f*u);Flesh(f,null,"Ice spike",()=>Cluster(kind),ice,at,1.86f,t=>{float up=Ease(t,at,at+.09f);float fall=Ease(t,1.5f+.03f*jj,1.74f+.03f*jj);var lean=(SZ+way*(.35f+1.6f*fall)).Normalized();var side=way.Cross(SZ);return new(Stand(side,lean)*new Basis(SZ,rr+jj*1.7f)*Basis.FromScale(new Vector3(.9f,.9f,1.25f*up*(1-.6f*fall)+.02f)*tall),p-SZ*(.5f*fall));},.02f,.14f,(q,t)=>q.SetShaderParameter("ember",.35f+1.1f*Near(MathF.Abs(t-at-.06f),.16f)));TurfKick(f,p,at,2,.45f);}
        }
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var chest=HcChest(c,m);var way=((foot-mid)with{Z=0}).Normalized();
            // The last ring closes on the body, and holds it if the frost takes.
            for(int j=0;j<6;j++){int jj=j;float a=j*1.0472f+row*.7f+.3f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);bool front=o.Dot(fh)>.2f;float tall=(front?.62f:1.5f)*(.85f+.1f*((j*2)%4));float end=s.Resisted?1.34f:1.94f;Flesh(f,null,"Ice round the foe",()=>Cluster(jj%3),ice,hit-.03f,end,t=>new(Stand(o.Cross(SZ),(SZ+o*(front?.42f:.2f)+o*(s.Resisted?1.2f*Ease(t,1.14f,1.34f):0)).Normalized())*new Basis(SZ,jj*2)*Basis.FromScale(new Vector3(.95f,.95f,1.25f*Ease(t,hit-.03f,hit+.05f)+.02f)*tall),(foot+o*.58f)with{Z=0}),.02f,.16f,(q,t)=>q.SetShaderParameter("ember",.4f+1.3f*Near(MathF.Abs(t-hit),.3f)));}
            HcBurst(c,HcWorld(m),hit,4.4f,10);Pop(f.Light("Frost bites",chest+face*.7f,3.5f,WizPale,Surface.Starburst,1),hit-.01f,.17f);Slivers(f,chest-SZ*.2f,SZ,1.3f,10,new("a8b4ff"),hit,.12f);Heave(c,m,hit,.2f,way,.16f,.06f,.7f);
        }
        return 0;
    }

    // ── Counterspell · the struck circle ─────────────────────────────────────
    static float CircleArc(Vector3 p,int k)
    {
        // One sixth of a spell circle in XY, centred on the X axis.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float half=MathF.PI/6-.05f;float d=MathF.Max(MathF.Max(MathF.Abs(r-.86f)-.05f,MathF.Abs(p.Z)-.045f),(MathF.Abs(a)-half)*r)*.85f;d=MathF.Min(d,MathF.Max(MathF.Max(MathF.Abs(r-.62f)-.028f,MathF.Abs(p.Z)-.03f),(MathF.Abs(a)-half)*r)*.85f);
        for(int j=-1;j<2;j++){var o=new Vector3(MathF.Cos(j*.3f),MathF.Sin(j*.3f),0);var t=new Vector3(-o.Y,o.X,0);d=Join(d,Rod(p,o*.6f,o*.86f,.022f,.022f),.01f);switch((k+j+6)%4){case 0:d=Join(d,Hoop(p,o*.74f,SZ,.055f,.02f),.01f);break;case 1:d=Join(d,Rod(p,o*.74f-t*.07f,o*.74f+t*.07f,.022f,.022f),.01f);break;case 2:d=Join(d,Rod(p,o*.68f-t*.06f,o*.78f+t*.06f,.022f,.022f),.01f);break;default:d=Join(d,Egg(p,o*.74f,Vector3.One*.05f),.01f);break;}}
        return Join(d,Rod(p,new(.9f,0,0),new(1.06f,0,0),.05f,.005f),.02f);
    }
    static float BarForm(Vector3 p)
    {
        // The refusing stroke. A long cut crystal along X in three brass collars.
        float d=Gem(p,new(-1.3f,0,0),new(1.3f,0,0),.15f,.45f,.45f);foreach(float at in new[]{-.62f,0,.62f}){d=Join(d,Hoop(p,new(at,0,0),SX,.155f,.045f),.01f);foreach(int k in new[]{-1,1})d=Join(d,Rod(p,new(at,0,.17f*k),new(at,0,.32f*k),.04f,.006f),.02f);}return d;
    }
    float StruckCircle(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float hit=1.05f;
        var f=WakeRoom(c,2.04f);var s=WizardStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color ember=new("ff9a3c");
        var rune=Court(new("a8541c"),new("ffd080"),ember,1.0f,.1f,.012f,.8f);var bar=Cut(WizCrystal,WizBrass,WizViolet,.9f);var hand=HcChest(c,c.Who.Id)+SZ*.6f;
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var chest=HcChest(c,m);var crown=HcCrown(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var mid=chest+face*.85f+SZ*.12f;var look=Stand(x,face);float lag=.05f*row;const float size=.98f;
            // The foe's spell draws itself, piece by piece, and never gets its last piece.
            for(int k=0;k<6;k++){int kk=k;float at=.08f+.11f*k+lag;float a=k*MathF.PI/3+.4f;Flesh(f,null,"Spell circle",()=>Of("wizard arc "+kk,p=>CircleArc(p,kk),new(.48f,-.52f,-.07f),new(1.08f,.52f,.07f),.0175f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(r is >.68f and <.8f||r>.96f?1:.15f,r is >.8f and <.96f?.6f:0,0);}),rune,at,1.7f,t=>{
                    float spin=.9f*MathF.Min(t,hit);float come=Ease(t,at,at+.1f);var b=look*new Basis(SZ,a+spin);if(kk==5)come*=Math.Min(1,.55f+.1f*MathF.Sin(t*40));if(t<hit)return Put(mid+b*new Vector3(.5f*(1-come),0,0),b,size*(.7f+.3f*come));
                    float l=t-hit;var o=look*new Basis(SZ,a+spin)*SX;var p=mid+o*(1.3f*l)+fh*(.5f*l)+SZ*(1.3f*l-5.5f*l*l);p.Z=MathF.Max(.07f,p.Z);return Put(p,b*new Basis((SX+SY*(kk-2)).Normalized(),p.Z>.08f?l*(7+kk):2.2f+kk),size*(1-.3f*Ease(t,1.4f,1.7f)));},.05f,.2f,(q,t)=>q.SetShaderParameter("ember",t<hit?.6f+.3f*MathF.Sin(t*17+kk):.6f*(1-Ease(t,hit,hit+.18f))));}
            for(int k=0;k<3;k++){int kk=k;float at=.3f+.14f*k+lag;var a=look*new Basis(SZ,k*2.094f+.2f)*(SX*.58f);var b=look*new Basis(SZ,(k+1)*2.094f+.2f)*(SX*.58f);var line=Lit(f.Limb("Circle's triangle",mid+a*size,mid+b*size,.055f,ember,Surface.Mint),1);HcGrow(line,at,.1f,hit+.02f,.03f);}
            // The refusal: one long stroke laid across it.
            var tilt=x.Rotated(face,-.72f);Vector3 At(float t)=>Track(t,(.52f+lag,hand+x*(.4f*(rr*2-1)),hand,1),(.72f+lag,hand+SZ*.7f+d*.5f,hand,1),(hit,mid+face*.14f,hand.Lerp(mid,.6f)+SZ*1.7f,1.6f),(1.62f,mid+face*.14f-SZ*.15f,mid+face*.2f,1));
            Flesh(f,null,"Refusing stroke",()=>Of("wizard bar",BarForm,new(-1.33f,-.22f,-.34f),new(1.33f,.22f,.34f),.0245f,p=>{float r=new Vector2(p.Y,p.Z).Length();bool brass=r>.175f;float e=GemEdge(p,new(-1.3f,0,0),new(1.3f,0,0));return new(brass?0:e>.85f||MathF.Abs(p.X)>1.0f?.9f:.15f,brass?1:0,0);}),bar,.52f+lag,1.6f,t=>{float u=Ease(t,.8f,hit-.02f);return Put(At(t),Stand(tilt,(face-tilt*tilt.Dot(face)).Normalized())*new Basis(SZ,(1-u)*9f),(.5f+.6f*Ease(t,.52f+lag,.8f)));},.08f,.2f,(q,t)=>q.SetShaderParameter("ember",.6f+1.2f*Near(MathF.Abs(t-hit),.3f)));
            InkStroke(f,"Refusal's road",t=>At(t),t=>(Math.Clamp(t-.12f,.74f+lag,hit-.004f),Math.Clamp(t-.02f,.744f+lag,hit)),face,SZ,.13f,.2f,.74f+lag,hit+.16f,(WizPale,WizViolet,WizDeep));
            HcBurst(c,HcWorld(m),hit,4.2f,9);Pop(f.Light("Circle breaks",mid+face*.4f,3.5f,WizPale,Surface.Starburst,1),hit-.01f,.17f);Slivers(f,mid,fh,1.4f,10,ember,hit,.1f);Stagger(c,m,hit,d,.28f,.28f,.85f);HcLamp(f.Hub("Refusal lamp",chest+fh*1.4f),c,WizViolet,4,.8f,hit-.02f,1.6f);
            // What it already suffers lasts one turn longer.
            Pop(f.Light("One turn more",crown+SZ*.45f-x*.72f+face*.3f,1.2f,WizLilac,Surface.Starburst,1),1.38f,.18f);
        }
        return 0;
    }

    // ── Arcane Missiles · the rack ───────────────────────────────────────────
    static float FinnedDart(Vector3 p)
    {
        float d=Gem(p,new(-.36f,0,0),new(.74f,0,0),.13f,.14f,.55f);for(int j=0;j<3;j++){var q=p.Rotated(SX,-j*2.094f);d=Join(d,MathF.Max(MathF.Abs(q.Y)-.022f,MathF.Max(MathF.Max(q.Z-.42f-(q.X+.5f)*.1f,.05f-q.Z),MathF.Max(q.X-.12f+q.Z*.9f,-.62f+q.Z*.25f-q.X)))*.75f,.02f);}
        return Join(d,Hoop(p,new(-.34f,0,0),SX,.11f,.035f),.01f);
    }
    float FinnedMissiles(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float one=1.05f,two=1.38f;
        var f=WakeRoom(c,2.04f);var s=WizardStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var gem=Cut(new("7a34c8"),new("e8c8ff"),new("d490ff"),.9f);var brass=Court(new("6a4a80"),WizBrass,new("d490ff"),.8f,.2f,.02f,1.2f);
        var self=HcChest(c,c.Who.Id);var mid=c.Marks.Select(m=>HcChest(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var lead=((mid-self)with{Z=0}).Normalized();var over=self+SZ*1.75f+lead*.3f;var side=lead.Cross(SZ);var aim=Stand(lead,SZ);int n=c.Marks.Length*2;
        // A brass rack in the shape of a bow, with a notch for each dart.
        Flesh(f,null,"Missile rack",()=>Of("wizard rack",p=>{float a=MathF.Atan2(p.Y,p.Z+1.2f),r=new Vector2(p.Y,p.Z+1.2f).Length();float d=MathF.Max(MathF.Max(MathF.Abs(r-1.2f)-.06f,MathF.Abs(p.X)-.09f),(MathF.Abs(a)-.86f)*r)*.85f;for(int j=0;j<4;j++){float b=(j-1.5f)*.46f;var o=new Vector3(0,MathF.Sin(b),MathF.Cos(b));var at=o*1.2f-SZ*1.2f;d=Join(d,Hoop(p,at+o*.2f,SX,.17f,.032f),.015f);}foreach(int k in new[]{-1,1}){var o=new Vector3(0,MathF.Sin(.86f*k),MathF.Cos(.86f*k));d=Join(d,Rod(p,o*1.2f-SZ*1.2f,o*1.2f-SZ*1.2f+new Vector3(0,.16f*k,-.3f),.08f,.006f),.03f);}return d;},new(-.14f,-1.3f,-.86f),new(.14f,1.3f,.42f),.0265f,p=>{float r=new Vector2(p.Y,p.Z+1.2f).Length();return new(r is >1.17f and <1.23f&&MathF.Abs(p.X)>.07f?1:0,r>1.27f?1:0,0);}),brass,.05f,1.5f,t=>Put(over-SZ*(.3f*(1-Ease(t,.05f,.25f)))-lead*(.12f*(Tug(t,.72f,.25f)+Tug(t,1.06f,.25f))),aim,1),.1f,.22f);
        for(int wave=0;wave<2;wave++)for(int j=0;j<n;j++){
            int jj=j,row=j%c.Marks.Length,m=c.Marks[row];float hit=wave==0?one:two;float form=wave==0?.16f+.07f*j:.86f+.03f*j;float go=wave==0?.68f+.03f*j:1.06f+.025f*j;var chest=HcChest(c,m);float b=(j-(n-1)*.5f)*.46f;var seat=over+aim*new Vector3(0,MathF.Sin(b)*1.4f,MathF.Cos(b)*1.4f-1.2f);var aimAt=chest+face*.3f+SZ*(.2f-.4f*(j/c.Marks.Length))+x*(.12f*((j%2)*2-1));var bend=seat.Lerp(aimAt,.5f)+side*((wave==0?1:-1)*(1.4f-.95f*j))+SZ*(1.1f+.35f*(j%2));
            Vector3 At(float t)=>t<go?seat+SZ*(.02f*MathF.Sin(t*30+jj)):Track(t,(go,seat,seat,1),(hit,aimAt,bend,1.3f));Vector3 Way(float t){if(t<go)return lead;float u=Math.Clamp(t,go+.02f,hit-.02f);var w=(At(u+.015f)-At(u-.015f)).Normalized();return lead.Lerp(w,Ease(t,go,go+.05f)).Normalized();}
            Flesh(f,null,"Finned missile",()=>Of("wizard dart",FinnedDart,new(-.66f,-.5f,-.5f),new(.78f,.5f,.5f),.0225f,p=>{float r=new Vector2(p.Y,p.Z).Length();return new(p.X>.45f?1:r>.34f?.8f:GemEdge(p,new(-.36f,0,0),new(.74f,0,0))>.85f&&r<.16f?.7f:.1f,r>.16f&&r<.34f?.5f:0,0);}),gem,form,hit+.008f,t=>{var w=Way(t);return Put(At(t),Stand(w,(SZ-w*w.Z).Normalized())*new Basis(SX,t<go?.3f*jj:(t-go)*20),(.3f+.62f*Ease(t,form,form+.12f)));},.05f,.008f,(q,t)=>q.SetShaderParameter("ember",.6f+.9f*Near(MathF.Abs(t-go),.14f)));
            InkStroke(f,"Missile's road",t=>At(t)-Way(t)*.3f,t=>(Math.Clamp(t-.15f,go,hit-.004f),Math.Clamp(t,go+.004f,hit)),face,SZ,.1f,.24f,go,hit+.2f,(WizPale,new Color("c86aff"),WizDeep));
            Pop(f.Light("Missile bursts",aimAt+face*.35f,2.3f,WizPale,Surface.Starburst,1),hit-.01f,.15f);Slivers(f,aimAt,-Way(hit),1.1f,5,new("d490ff"),hit,.12f);
        }
        for(int row=0;row<c.Marks.Length;row++){int m=c.Marks[row];var chest=HcChest(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();HcBurst(c,HcWorld(m),one,3.4f,7);HcBurst(c,HcWorld(m),two,4.2f,9);Stagger(c,m,one,(d+x*.6f).Normalized(),.18f,.18f,.3f);Stagger(c,m,two,(d-x*.4f).Normalized(),.3f,.3f,.6f);HcLamp(f.Hub("Missile lamp",chest+fh*1.1f),c,new("c86aff"),4,.8f,one-.02f,1.7f);}
        return 0;
    }

    // ── Spellsteal · the crystal gauntlet ────────────────────────────────────
    static float GauntletPalm(Vector3 p)
    {
        // The fingers leave along +X, the thumb at +Y, and the palm looks along -Z.
        float d=Join(Slab(p,new(0,0,.02f),new(.36f,.36f,.1f),.09f),Egg(p,new(-.02f,0,.1f),new(.34f,.32f,.14f)),.05f);for(int j=0;j<4;j++)d=Join(d,Gem(p,new(.2f,-.27f+.18f*j,.14f),new(.46f,-.28f+.187f*j,.16f),.085f,.06f,.12f),.02f);
        d=Join(d,MathF.Max(MathF.Abs(new Vector2(p.Y,p.Z*1.35f-.03f).Length()-(.31f+.16f*Ease(-p.X,.3f,.85f)))-.04f,MathF.Max(p.X+.34f,-p.X-.92f))*.7f,.03f);for(int j=0;j<7;j++){float a=j*.8976f;var o=new Vector3(0,MathF.Cos(a),MathF.Sin(a)*.74f);d=Join(d,Gem(p,new Vector3(-.86f,0,.02f)+o*.45f,new Vector3(-1.1f,0,.02f)+o*.6f,.075f,.05f,.18f),.02f);}
        return Join(d,Gem(p,new(-.02f,0,.12f),new(-.02f,0,.34f),.13f,.05f,.14f),.01f);
    }
    static float SpringCoil(Vector3 p)
    {
        // A flat watch spring lying in XY.
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X)/MathF.Tau;const float pitch=.105f;float turn=r/pitch-a;float d=MathF.Abs(turn-MathF.Floor(turn)-.5f)*pitch-.026f;d=MathF.Max(MathF.Max(d,MathF.Abs(p.Z)-.085f),MathF.Max(r-.5f,.1f-r))*.7f;return Join(d,Rod(p,new(0,0,-.13f),new(0,0,.13f),.075f,.075f),.02f);
    }
    float CrystalGauntlet(Casting c)
    {
        c.Beats(.5f,.8f,1.34f,1.88f);
        const float grab=.84f,hit=1.05f,home=1.44f;
        var f=WakeRoom(c,2.04f);var s=WizardStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var fh=(face with{Z=0}).Normalized();var self=HcChest(c,c.Who.Id);var d=((chest-self)with{Z=0}).Normalized();
        var plate=Cut(new("1f5c9c"),new("8fc0ea"),WizIce,.55f);var spring=Court(new("c0842c"),new("fff0b8"),LionGold,.9f,.05f,.012f,.8f,.4f);const float size=1.12f;
        var near=self+d*1.35f+SZ*.75f;var hold=chest-d*.62f+face*.55f+SZ*.12f;var coil=chest+face*.55f;
        Vector3 At(float t)=>Track(t,(.04f,near,near,1),(.46f,near-d*.25f+SZ*.1f,near,1),(.8f,hold,near.Lerp(hold,.5f)+SZ*1.2f,1.25f),(1.0f,hold+d*.05f,hold,1),(hit,hold-d*.35f+SZ*.12f,hold,1.4f),(home,near-d*.35f+SZ*.3f,hold.Lerp(near,.4f)+SZ*1.5f,1),(2.04f,near-d*.35f+SZ*.36f,near,1));
        Basis Way(float t){var w=(d+SZ*(.12f*MathF.Sin(t*5))).Normalized();var up=(face*.8f+SZ*.6f);up=(up-w*w.Dot(up)).Normalized();float turn=.25f*MathF.Sin(t*7)*(1-Ease(t,.6f,.8f));return Stand(w,up)*new Basis(SX,turn+.5f*Tug(t,hit,.4f));}
        float Shut(float t)=>.18f+.12f*MathF.Sin(t*9)*(1-Ease(t,.5f,.7f))+.92f*Ease(t,.76f,grab)-.85f*Ease(t,home+.02f,home+.18f);
        Flesh(f,null,"Gauntlet",()=>Of("wizard palm",GauntletPalm,new(-1.14f,-.62f,-.5f),new(.5f,.62f,.52f),.0275f,p=>{bool jewel=p.Z>.21f&&new Vector2(p.X+.02f,p.Y).Length()<.14f;bool cuff=p.X<-.32f;return new(jewel?1:cuff&&MathF.Abs(MathF.Sin(p.X*22))<.16f?.8f:.06f,p.X<-.84f||p.X>.24f?.8f:0,0);}),plate,.05f,1.96f,t=>Put(At(t)-Way(t)*SX*(.5f*(1-Ease(t,.05f,.24f))),Way(t),size),.12f,.2f,(q,t)=>q.SetShaderParameter("ember",.5f+1.0f*Near(MathF.Abs(t-hit),.35f)));
        // Fingers of separate cut stones, held by nothing.
        for(int k=0;k<5;k++){int kk=k,links=k==4?2:3;bool thumb=k==4;float length=thumb?.44f:k==1||k==2?.45f:.4f;for(int j=0;j<links;j++){int jj=j;float at=.12f+.04f*k+.05f*j;Flesh(f,null,"Gauntlet finger",()=>Of("wizard phalanx",p=>Join(Gem(p,new(0,0,0),new(1.02f,0,0),.36f,.16f,.3f),Hoop(p,new(.2f,0,0),SX,.33f,.06f),.02f),new(-.03f,-.44f,-.44f),new(1.05f,.44f,.44f),.0285f,p=>new(p.X>.93f?.8f:GemEdge(p,new(.03f,0,0),new(.97f,0,0))>.87f?.5f:.04f,p.X is >.13f and <.27f?1:0,0)),plate,at,1.96f,t=>{
                var b=Way(t);float shut=Shut(t);var root=thumb?new Vector3(-.02f,.4f,-.02f):new Vector3(.5f,-.285f+.19f*kk,.12f);var turn=thumb?new Basis(SZ,.75f-.5f*shut)*new Basis(SX,-.7f):new Basis(SZ,(kk-1.5f)*.1f*(1-shut));var q=root;float bend=thumb?.55f:.82f;var dir=turn;for(int i=0;i<jj;i++){dir*=new Basis(SY,bend*shut*(i==0?.75f:1.15f));q+=dir*SX*(length*(i==0?1.12f:1));}dir*=new Basis(SY,bend*shut*(jj==0?.75f:1.15f));float come=Ease(t,at,at+.14f);return new((b*dir).Scaled(Vector3.One*(size*length*(jj==0?1.04f:1.0f-.05f*jj))),At(t)+b*(q+SX*(.9f*(1-come)))*size);},.05f,.2f,(p,t)=>p.SetShaderParameter("ember",.5f+1.0f*Near(MathF.Abs(t-grab),.3f)));}}
        // What it takes: the spring that winds the foe's next turn.
        Vector3 Spring(float t)=>t<grab?coil:At(t)+Way(t)*new Vector3(.62f,.02f,-.2f)*size;
        Flesh(f,null,"Turn spring",()=>Of("wizard spring",SpringCoil,new(-.53f,-.53f,-.15f),new(.53f,.53f,.15f),.0165f,p=>new(new Vector2(p.X,p.Y).Length()<.1f?1:MathF.Abs(p.Z)>.07f?.4f:0,MathF.Abs(p.Z)>.07f?1:0,0)),spring,.34f,1.7f,t=>{float wind=t<hit?t*2:hit*2-9*(t-hit);return Put(Spring(t),Stand(x,face)*new Basis(SZ,wind),.95f*(.4f+.6f*Ease(t,.34f,.5f))*(1-.5f*Ease(t,home,1.68f)));},.08f,.16f,(q,t)=>q.SetShaderParameter("ember",.4f+.8f*Near(MathF.Abs(t-hit),.3f)));
        // One end stays hooked in the chest until it gives.
        for(int j=0;j<2;j++){int jj=j;InkStroke(f,"Spring unwinds",t=>{float u=Math.Clamp((t-hit)/(home-hit),0,1);var b=Spring(hit+u*(home-hit));return b+(x*MathF.Cos(u*22+jj*3.1f)+SZ*MathF.Sin(u*22+jj*3.1f))*(.2f*Crest(u));},t=>(Math.Clamp(t-.16f,hit,home-.004f),Math.Clamp(t-.02f,hit+.004f,home)),face,SZ,.09f,.24f,hit,home+.2f,(new Color("fff6d0"),LionGold,new Color("6a3a08")));}
        InkStroke(f,"Gauntlet's road",t=>At(t)-d*.7f,t=>(Math.Clamp(t-.14f,.5f,.796f),Math.Clamp(t-.02f,.504f,.8f)),face,SZ,.14f,.2f,.5f,.96f,(WizSnow,WizIce,WizNight));
        Pop(f.Light("Fingers shut",coil+face*.3f,1.8f,LionGold,Surface.Starburst,1),grab-.01f,.14f);HcBurst(c,HcWorld(m),hit,4.6f,11);Pop(f.Light("Spring torn out",chest+face*.7f,3.6f,new("fff6d0"),Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest+face*.3f,-d,1.4f,10,LionGold,hit,.11f);Stagger(c,m,hit,-d,.34f,.3f,.85f);HcLamp(f.Hub("Gauntlet lamp",chest+fh*1.1f),c,LionGold,4,.8f,grab,1.5f);
        Pop(f.Light("Turn wound",self+face*.5f,2.2f,LionGold,Surface.Starburst,1),home+.05f,.2f);
        return 0;
    }

    // ── Stormfront · the thunderhead ─────────────────────────────────────────
    static float CloudForm(Vector3 p,int kind)
    {
        float d=1e9f;for(int j=0;j<9;j++){float a=j*2.4f+kind*1.7f;float r=.16f+.1f*j;var q=new Vector3(MathF.Cos(a)*r*1.25f,MathF.Sin(a)*r*.75f,.34f*(1-r)+.12f*MathF.Sin(j*1.9f+kind));float w=.4f-.018f*j;d=Join(d,Egg(p,q,new(w*1.1f,w,w*.86f)),.2f);}
        for(int j=0;j<4;j++)d=Join(d,Egg(p,new(.18f*(j-1.5f),.1f*MathF.Sin(j*3+kind),.62f+.12f*MathF.Cos(j*2.2f)),new(.3f,.27f,.25f)),.12f);
        float puff=MathF.Abs(MathF.Sin(p.X*4.3f+kind+.6f*MathF.Sin(p.Y*3)))+MathF.Abs(MathF.Sin(p.Y*4.7f+1+.5f*MathF.Sin(p.X*2.6f)))+MathF.Abs(MathF.Sin(p.Z*5.1f+.4f+.5f*MathF.Sin(p.X*3.1f)));float small=MathF.Abs(MathF.Sin(p.X*10.3f+p.Z*2))+MathF.Abs(MathF.Sin(p.Y*11.1f+kind))+MathF.Abs(MathF.Sin(p.Z*10.7f+p.Y));
        d+=.17f-.085f*puff-.03f*small;return MathF.Max(d,-.24f-p.Z+.04f*MathF.Sin(p.X*8)*MathF.Cos(p.Y*7));
    }
    static float ForkForm(Vector3 p,int kind)
    {
        // Falls from the origin to Z -1 with side branches.
        var at=Vector3.Zero;float d=1e9f;for(int j=0;j<7;j++){float u=(j+1)/7f;var to=j==6?new Vector3(0,0,-1):new Vector3(.11f*MathF.Sin(j*2.3f+kind*2),.09f*MathF.Cos(j*2.9f+kind),-u);d=Join(d,Rod(p,at,to,.052f-.004f*j,.048f-.004f*j),.004f);if(j is 1 or 3 or 4){var way=new Vector3((j%2)*2-1,.4f*(kind-1),-1.1f).Normalized();var knee=to+way*.13f;d=Join(d,Rod(p,to,knee,.032f,.026f),.004f);d=Join(d,Rod(p,knee,knee+(way with{X=way.X*.2f}).Normalized()*.14f,.026f,.002f),.004f);}at=to;}return d;
    }
    float Thunderhead(Casting c)
    {
        c.Beats(.7f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=WizardStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color bolt=new("ffe9a0"),spark=new("ffb040");
        var cloud=new RotSkin(new("262935"),new("9aa3bb"),new("ffd98a"),new("ffb850"),.2f,.7f,.05f,0,.3f,.0f);var fire=new RotSkin(new("fff4c8"),new("ffd060"),bolt,spark,1.6f,.6f,.2f,0,.1f,0);
        var self=HcFoot(c,c.Who.Id);var mid=c.Marks.Select(m=>HcCrown(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length+SZ*1.35f+fh*.55f;var lead=((mid-self)with{Z=0}).Normalized();var from=HcCrown(c,c.Who.Id)+lead*1.0f+SZ*.5f;var strikes=new[]{(.98f,0),(1.24f,1)};
        float Flick(float t,int k){float a=0;foreach(var (w,_) in strikes)a=MathF.Max(a,Near(MathF.Abs(t-w),.07f));a=MathF.Max(a,Near(MathF.Abs(t-hit),.12f));a=MathF.Max(a,Near(MathF.Abs(t-hit-.13f),.06f));return MathF.Max(a,.35f*MathF.Max(0,MathF.Sin(t*23+k*2)*MathF.Sin(t*9+k)));}
        // A pocket of weather: it swells over the staff, then rolls out over the field.
        for(int k=0;k<5;k++){int kk=k;var o=x*((k-2)*.86f)+fh*(.25f*((k%2)*2-1))+SZ*(.12f*((k+1)%2));float at=.05f+.06f*k;Flesh(f,null,"Thunderhead",()=>Of("wizard cloud "+kk%3,p=>CloudForm(p,kk%3),new(-1.8f,-1.4f,-.32f),new(1.8f,1.4f,1.1f),.05f,p=>{float low=1-Ease(p.Z,-.24f,.3f);float glow=.5f+.5f*MathF.Sin(p.X*3+2*MathF.Sin(p.Y*2.4f))*MathF.Sin(p.Y*3+p.Z*2);float crease=MathF.Min(MathF.Abs(MathF.Sin(p.X*4.3f+kk%3+.6f*MathF.Sin(p.Y*3))),MathF.Abs(MathF.Sin(p.Y*4.7f+1+.5f*MathF.Sin(p.X*2.6f))));return new(Math.Clamp(low*(.2f+.5f*glow)+(1-Ease(crease,0,.3f))*.45f*glow,0,1),Ease(p.Z,.3f,.95f)*.8f,Math.Clamp(low*.5f+(1-Ease(crease,0,.35f))*.5f,0,1));}),cloud,at,2.12f,t=>{float u=Ease(t,.34f,1.02f);var p=(from+o*.22f).Lerp(mid+o*(1+.35f*Ease(t,1.75f,2.12f)),u)+SZ*(.5f*Crest(u)+.05f*MathF.Sin(t*2.4f+kk)+.5f*Ease(t,1.75f,2.12f));return new(Stand(x,SZ)*new Basis(SZ,kk*1.3f+.25f*t)*Basis.FromScale(new Vector3(1,1,.92f)*((.28f+.34f*Ease(t,at,.4f)+.32f*u)*(1+.03f*MathF.Sin(t*7+kk)))),p);},.16f,.34f,(q,t)=>q.SetShaderParameter("ember",.12f+1.7f*Flick(t,kk)));}
        for(int j=0;j<14;j++){int jj=j;float a=j*.4488f;var o=x*(MathF.Cos(a)*2.3f)+fh*(MathF.Sin(a)*.95f);Fume(f,null,"Loose vapour",LowBank,(new Color("2a2d3a"),new Color("6d7488"),new Color("ffd98a")),.7f,.2f+.02f*j,2.2f,t=>{float u=Ease(t,.34f,1.02f);return Put((from+o*.25f).Lerp(mid+o*(1+.4f*Ease(t,1.75f,2.12f)),u)+SZ*(.5f*Crest(u)-.18f+.07f*MathF.Sin(t*3+jj)),new Basis(SZ,jj+t*(jj%2==0?.8f:-.7f)),(.3f+.45f*u)*(.8f+.3f*(jj%3)));});}
        HcLamp(f.Hub("Storm lamp",mid-SZ*.4f+fh*.4f),c,spark,6,.6f,1.1f,2.0f);
        void Fork(int kind,Vector3 top,Vector3 end,float at,float last,float wide){var w=end-top;float l=w.Length();var up=-(w/l);var side=(x-up*up.Dot(x)).Normalized();Flesh(f,null,"Lightning",()=>Of("wizard fork "+kind,p=>ForkForm(p,kind),new(-.36f,-.3f,-1.03f),new(.36f,.3f,.05f),.0135f,p=>new(1,0,0)),fire,at,at+last,t=>new(Stand(side,up)*Basis.FromScale(new Vector3(wide*(t<at+.05f?1:.7f),wide,l)),top),.008f,.06f,(q,t)=>q.SetShaderParameter("ember",1.8f*(1-Ease(t,at+.05f,at+last))));Pop(f.Light("Lightning lands",end+face*.35f,wide*1.5f,new("fffbe6"),Surface.Starburst,1),at-.005f,.13f);}
        // It tries the ground twice first.
        foreach(var (at,k) in strikes){var g=(mid+x*(k==0?-1.5f:1.35f)+fh*(k==0?.7f:1.0f))with{Z=.05f};Fork(k,mid+x*(k==0?-1.1f:1.0f)-SZ*.1f,g,at,.16f,1.1f);TurfKick(f,g,at,6,.8f);HcGrow(f.Floor("Scorched turf",g+SZ*.01f,1.3f,SodDark,Surface.Fracture,1),at,.04f,2.5f,.3f);}
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=((foot-self)with{Z=0}).Normalized();var top=HcCrown(c,m).Lerp(mid,.35f)with{Z=mid.Z-.1f};
            Fork(2-row,top,chest+face*.2f,hit,.26f,1.7f);Fork(row,top+x*.35f,foot+face*.2f,hit+.12f,.16f,1.0f);HcGrow(f.Floor("Struck turf",foot+SZ*.055f,2.2f,SodDark,Surface.Fracture,1),hit,.05f,2.6f,.3f);
            for(int j=0;j<6;j++){int jj=j;float a=j*1.047f+row;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);InkStroke(f,"Charge runs",t=>{float u=(t-hit)/.3f;return (foot+o*(.25f+1.35f*u)+o.Cross(SZ)*(.16f*MathF.Sin(u*19+jj)))with{Z=.1f};},t=>(Math.Clamp(t-.1f,hit,hit+.296f),Math.Clamp(t,hit+.004f,hit+.3f)),SZ,SX,.075f,.16f,hit,hit+.46f,(new Color("fffbe6"),spark,new Color("6a3208")));}
            HcBurst(c,HcWorld(m),hit,5.0f,12);Pop(f.Light("Struck",chest+face*.7f,4.0f,new("fffbe6"),Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest,SZ,1.4f,10,spark,hit,.11f);Stagger(c,m,hit,d,.36f,.34f,1.0f);
            if(s.Improved){var to=HcChest(c,s.Other);InkStroke(f,"Charge comes home",t=>{float u=Math.Clamp((t-1.98f)/.24f,0,1);return chest.Lerp(to,u)+SZ*(1.3f*Crest(u))+x*(.2f*MathF.Sin(u*17+rr));},t=>(Math.Clamp(t-.1f,1.98f,2.216f),Math.Clamp(t,1.984f,2.22f)),face,SZ,.1f,.2f,1.98f,2.4f,(new Color("fffbe6"),spark,new Color("6a3208")));}
        }
        if(s.Improved){var to=HcChest(c,s.Other);Pop(f.Light("Friend quickens",to+face*.5f,2.4f,bolt,Surface.Starburst,1),2.2f,.2f);}
        return 0;
    }

    // ── Ebb and Flow · the wave that thinks again ────────────────────────────
    static float Billow(Vector3 p)
    {
        // Runs along +X and is wide in Y. The lip curls over the front.
        float h=1-MathF.Pow(Math.Clamp(MathF.Abs(p.Y)/2.75f,0,1),2.6f)*.94f;h*=1+.12f*MathF.Sin(p.Y*1.9f+.5f)+.07f*MathF.Sin(p.Y*4.3f+1)+.035f*MathF.Sin(p.Y*9.7f);var q=new Vector3(p.X/h+.12f*MathF.Sin(p.Y*1.7f),0,p.Z/h);
        float d=Chain(q,.1f,(new(-1.7f,0,-.1f),.09f),(new(-1.05f,0,-.02f),.17f),(new(-.5f,0,.2f),.26f),(new(-.12f,0,.56f),.27f),(new(.06f,0,.92f),.2f),(new(.32f,0,1.14f),.17f),(new(.62f,0,1.12f),.12f),(new(.82f,0,.9f),.085f),(new(.8f,0,.66f),.035f));
        float comb=.035f*MathF.Sin(p.Y*17+p.X*3)*Ease(q.X,.1f,.7f)+(.05f*MathF.Sin(p.Y*2.9f+2*MathF.Sin(p.Y*1.3f)+p.X*1.4f)+.02f*MathF.Sin(p.Y*7.3f+p.X*4))*(1-Ease(q.X,.1f,.5f));d+=comb+.012f*MathF.Sin(p.Y*9+p.Z*6);return MathF.Max(d*h,MathF.Max(MathF.Abs(p.Y)-2.7f,-p.Z-.05f))*.8f;
    }
    float EbbAndFlow(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float pass=.94f,turn=1.24f,hit=1.6f,home=2.16f;
        var f=WakeRoom(c,2.8f);var s=WizardStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var self=HcFoot(c,c.Who.Id);var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var lead=((mid-self)with{Z=0}).Normalized();var side=SZ.Cross(lead);
        var water=new RotSkin(new("0d4a86"),new("cfeef8"),new("4fe0e8"),new("38b8d8"),.45f,.7f,.2f,0,1.2f,.0f);var foam=(new Color("3f88c4"),new Color("dff6ff"),new Color("ffffff"));
        var start=(self+lead*1.25f)with{Z=0};var beyond=mid+lead*1.75f;
        Vector3 At(float t)=>Track(t,(.06f,start,start,1),(.3f,start+lead*.25f,start,1),(turn,beyond,start.Lerp(beyond,.45f),1),(1.34f,beyond+lead*.05f,beyond,1),(hit,mid-lead*.3f,beyond.Lerp(mid,.3f),1.35f),(home,start+lead*.4f,mid.Lerp(start,.45f),.9f),(2.6f,start,start,1));
        Flesh(f,null,"Great wave",()=>Of("wizard wave",Billow,new(-2.15f,-2.76f,-.1f),new(1.2f,2.76f,1.6f),.068f,p=>{float lip=Ease(p.X,.42f,.72f)*Ease(p.Z,.5f,.8f);float crest=Ease(p.Z,.92f,1.12f)*(.65f+.35f*MathF.Sin(p.Y*13));float lace=MathF.Min(MathF.Abs(MathF.Sin(p.Y*2.3f+1.6f*MathF.Sin(p.X*2.9f+p.Y*.8f))),MathF.Abs(MathF.Sin(p.X*4.3f+1.5f*MathF.Sin(p.Y*1.9f+1))));float foamy=(1-Ease(lace,.05f,.16f))*Ease(p.Z,.12f,.7f);float teal=Ease(p.Z,.45f,1.0f)*(1-crest);return new(Math.Clamp(lip*.5f+teal*.28f,0,1),Math.Clamp(lip+crest+foamy*.8f,0,1),1-Ease(p.Z,0,.5f));}),water,.06f,2.5f,t=>{
            // It climbs, folds over on itself and comes back the other way.
            float fold=1-.82f*Crest(Ease(t,1.16f,1.4f));float rise=(.18f+.82f*Ease(t,.08f,.62f))*(1+.32f*Crest(Ease(t,1.05f,1.5f)))*(1-.85f*Ease(t,1.9f,2.45f));float wide=.45f+.8f*Ease(t,.1f,.8f)-.75f*Ease(t,1.75f,2.3f);var b=Stand(lead,SZ)*new Basis(SZ,t<1.28f?0:MathF.PI);return new(b*Basis.FromScale(new Vector3(fold*(.85f+.25f*rise),wide,rise)),At(t)-SZ*(.06f+.4f*Ease(t,2.2f,2.5f)));},.12f,.3f,(q,t)=>q.SetShaderParameter("ember",.3f+.7f*Near(MathF.Abs(t-1.3f),.2f)+.7f*Near(MathF.Abs(t-hit),.25f)));
        for(int j=0;j<9;j++){int jj=j;float y=(j-4)*.5f;Fume(f,null,"Foam at its foot",LowBank,foam,.75f,.18f,2.4f,t=>{float way=t<1.28f?1:-1;float wide=.45f+.8f*Ease(t,.1f,.8f)-.75f*Ease(t,1.75f,2.3f);return Put((At(t)+lead*(way*(.62f+.12f*MathF.Sin(t*13+jj*2)))+side*(y*wide*1.05f))with{Z=.06f},new Basis(SZ,jj+t*2),.34f+.1f*(jj%3));});}
        // Its wake boils behind it, and foam runs off both ends.
        for(int j=0;j<14;j++){int jj=j;bool end=j>=10;float y=end?((j%2)*2-1)*2.55f:(j-4.5f)*.52f;Fume(f,null,"Wake",LowBank,foam,.85f,.16f+.02f*j,2.4f,t=>{float way=t<1.28f?1:-1;float wide=.45f+.8f*Ease(t,.1f,.8f)-.75f*Ease(t,1.75f,2.3f);float back=end?.1f+.5f*(jj/12):-(1.25f+.5f*Frac(jj*.38f)+.12f*MathF.Sin(t*9+jj));return Put((At(t)+lead*(way*back)+side*(y*wide))with{Z=.07f},new Basis(SZ,jj*1.7f+t*2.5f),(end?.55f:.5f)+.12f*(jj%3));});}
        for(int j=0;j<8;j++){int jj=j;float y=(j-3.5f)*.55f;Fume(f,null,"Spindrift",LowBank,foam,.6f,.3f+.03f*j,2.2f,t=>{float way=t<1.28f?1:-1;float wide=.45f+.8f*Ease(t,.1f,.8f)-.75f*Ease(t,1.75f,2.3f);float rise=(.18f+.82f*Ease(t,.08f,.62f))*(1-.85f*Ease(t,1.9f,2.45f));return Put(At(t)+lead*(way*(.1f-.25f*Frac(t*2.1f+jj*.37f)))+side*(y*wide)+SZ*(rise*(1.02f+.22f*Frac(t*2.1f+jj*.37f))-.1f),new Basis(SZ,jj+t*3),.26f+.12f*(jj%3));});}
        for(int j=0;j<16;j++){float at=.4f+.11f*j;bool back=at>1.28f;var p=At(at)+lead*((back?-1:1)*.7f)+side*(((j*7)%16-7.5f)*.26f)+SZ*.95f;var drop=f.Ovoid("Spray",p,SZ,.11f,.16f,j%2==0?WizSnow:WizIce,Surface.Mint);Arc(drop,p,(p+lead*((back?-1:1)*.9f))with{Z=.05f},.55f,7);Brief(drop,at,.36f);}
        foreach(float at in new[]{.7f,1.0f})Scored(f,"Wet line",[(At(at)-side*1.7f)with{Z=.06f},(At(at)+lead*.15f)with{Z=.06f},(At(at)+side*1.7f)with{Z=.06f}],.09f,WizSnow,at+.06f,.12f,.5f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var chest=HcChest(c,m);
            Heave(c,m,pass,.22f,lead,.12f,.04f,.42f);HcBurst(c,HcWorld(m),hit,4.4f,10);Pop(f.Light("Wave comes back",chest+face*.7f,3.4f,WizSnow,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,chest,-lead,1.3f,8,WizIce,hit,.1f);Stagger(c,m,hit,-lead,.5f,.36f,.95f);HcLamp(f.Hub("Wave lamp",chest+fh*1.1f),c,WizIce,4,.7f,hit-.02f,2.1f);
            // The wave drags a little of each foe's haste home in it.
            for(int j=0;j<4;j++){int jj=j;float lag=.03f*j;Vector3 Ride(float t){float u=Math.Clamp((t-hit-lag)/(home-hit),0,1);return (chest+SZ*.3f).Lerp(HcChest(c,c.Who.Id)+SZ*.2f,u)+SZ*(.8f*Crest(u))+side*((.25f*(jj-1.5f)+.5f*(rr*2-1))*Crest(u));}Flesh(f,null,"Haste in the water",()=>Of("wizard haste",p=>Gem(p,new(-.3f,0,0),new(.3f,0,0),.1f,.24f,.24f),new(-.32f,-.13f,-.13f),new(.32f,.13f,.13f),.0135f,p=>new(MathF.Abs(p.X)>.2f?.9f:.15f,.5f,0)),Cut(new("1c7ab0"),AquaEdge,AquaEdge,.5f),hit+lag,home+lag+.02f,t=>Put(Ride(t),new Basis((SZ+x).Normalized(),t*13+jj),1.0f),.02f,.03f);}
        }
        Pop(f.Light("Haste comes home",HcChest(c,c.Who.Id)+face*.5f,2.6f,AquaEdge,Surface.Starburst,1),home+.03f,.2f);
        return 0;
    }

    // ── Glass Prison · the blown cells ───────────────────────────────────────
    static float BlowPipe(Vector3 p)
    {
        // The mouth of the pipe is at the origin and it runs up +Z.
        float r=new Vector2(p.X,p.Y).Length();float d=MathF.Max(MathF.Abs(r-.06f)-.022f,MathF.Abs(p.Z-1.05f)-1.05f);d=Join(d,Hoop(p,new(0,0,.05f),SZ,.09f,.045f),.02f);foreach(float z in new[]{.62f,.74f,1.4f})d=Join(d,Hoop(p,new(0,0,z),SZ,.085f,.03f),.01f);d=Join(d,MathF.Max(MathF.Abs(r-.105f-.01f*MathF.Cos(MathF.Atan2(p.Y,p.X)*8))-.03f,MathF.Abs(p.Z-1.08f)-.24f)*.8f,.02f);
        float bell=.08f+.16f*MathF.Pow(Math.Clamp((p.Z-1.8f)/.35f,0,1),1.6f);return Join(d,MathF.Max(MathF.Abs(r-bell)-.03f,MathF.Abs(p.Z-1.97f)-.17f)*.7f,.02f);
    }
    static float CellFrame(Vector3 p)
    {
        // The thick parts of the cell: a foot ring, six ribs and a pulled knob. Z 0 is the ground and Z 1 the top.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float z=Math.Clamp(p.Z,0,1);float wall=.5f*MathF.Sqrt(MathF.Max(0,1-MathF.Pow(z,2.8f)))+.05f*(1-z);float cell=MathF.PI/3;float b=a-MathF.Floor(a/cell+.5f)*cell;float d=MathF.Max(new Vector2(r-wall,b*r).Length()-.026f,MathF.Max(-p.Z,p.Z-1))*.6f;
        d=Join(d,Hoop(p,new(0,0,.03f),SZ,.55f,.045f),.02f);d=Join(d,Hoop(p,new(0,0,.45f),SZ,.5f,.02f),.015f);d=Join(d,Chain(p,.02f,(new(0,0,1.0f),.07f),(new(0,0,1.07f),.04f),(new(.02f,0,1.15f),.065f),(new(.05f,0,1.26f),.008f)),.02f);return d;
    }
    float GlassCells(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float drop=1.12f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=WizardStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color heat=new("ff8a2a"),white=new("fff2c4"),glass=new("a8ffe0"),clear=new("eafff6");
        var brass=Court(new("5a4a3c"),new("d8a050"),heat,.8f,.2f,.02f,1.3f,.4f);var hot=new RotSkin(new("ff7a1a"),new("ffd060"),white,new("ffb040"),1.2f,.7f,.7f,0,.6f,0);var rib=new RotSkin(new("4fae98"),clear,glass,heat,.3f,.6f,.85f,0,.1f,.006f);
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row],rr=row;var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);float tall=crown.Z+.32f;float lag=.05f*row;var d=GunWay(c,chest)with{Z=0};d=d.Normalized();var tip=foot+SZ*(tall+.72f);var lean=(SZ*.75f+x*(.95f*(rr*2-1))-fh*.1f).Normalized();var from=HcChest(c,c.Who.Id)+d*.9f+SZ*.6f;
            Vector3 Mouth(float t)=>Track(t,(.05f+lag,from,from,1),(.5f+lag,tip,from.Lerp(tip,.5f)+SZ*1.3f,1),(1.3f,tip,tip,1),(1.62f,tip+SZ*.7f+x*(.5f*(rr*2-1)),tip,1))+SZ*(.05f*MathF.Sin(t*8+rr));Vector3 Up(float t)=>d.Lerp(lean,Ease(t,.2f+lag,.55f+lag)).Normalized();
            Flesh(f,null,"Blowpipe",()=>Of("wizard blowpipe",BlowPipe,new(-.26f,-.26f,-.02f),new(.26f,.26f,2.16f),.0195f,p=>new(p.Z<.22f?1:0,p.Z>1.8f||p.Z is >.58f and <.78f?1:0,0)),brass,.05f+lag,1.62f,t=>{var w=Up(t);var q=(face-w*w.Dot(face)).Normalized();return Put(Mouth(t),Stand(q,w)*new Basis(SZ,t*6),.84f);},.1f,.2f);
            // Three breaths fill the gather. Then it lets go and comes down over the foe.
            float Breath(float t)=>.17f+.13f*Ease(t,.52f,.66f)+.14f*Ease(t,.74f,.88f)+.16f*Ease(t,.96f,1.1f);
            Flesh(f,null,"Molten gather",()=>Of("wizard gather",p=>Join(Egg(p,default,new(.95f,.95f,1.0f)),Chain(p,.1f,(new(0,0,.8f),.3f),(new(0,0,1.25f),.12f)),.2f)+.02f*MathF.Sin(p.X*7)*MathF.Sin(p.Y*6+p.Z*5),new(-1.02f,-1.02f,-1.06f),new(1.02f,1.02f,1.4f),.062f,p=>new(Math.Clamp(.55f+.4f*MathF.Sin(p.Z*4+p.X*3),0,1),p.Z>.6f?.8f:0,0)),hot,.05f+lag,drop+.1f,t=>{float r=Breath(t);float slump=Ease(t,drop-.06f,drop+.1f);return new(Stand(x,SZ)*new Basis(SZ,t*6)*Basis.FromScale(new Vector3(r*(1+.7f*slump),r*(1+.7f*slump),r*(1.05f+.15f*MathF.Sin(t*18)*(1-slump)-.5f*slump))),Mouth(t)-Up(t)*(r*1.05f)-SZ*(.75f*slump));},.08f,.05f,(q,t)=>q.SetShaderParameter("ember",.8f+.5f*MathF.Sin(t*14)));HcLamp(f.Hub("Gather lamp",tip-SZ*.6f+fh*.7f),c,heat,4,.7f,.5f+lag,hit);
            float end=s.Resisted?1.78f:2.62f;
            Fluid(f,null,"Glass cell",foot+SZ*.03f,()=>Turnery([(.02f,tall),(.2f,tall*.985f),(.42f,tall*.93f),(.62f,tall*.82f),(.76f,tall*.64f),(.83f,tall*.42f),(.86f,tall*.2f),(.88f,0)],48,.01f,3),drop,end,(q,t)=>{float cool=Ease(t,1.34f,hit);q.SetShaderParameter("deep",heat.Lerp(new("5fc8a8"),cool));q.SetShaderParameter("pale",white.Lerp(clear,cool));q.SetShaderParameter("body",.62f-.5f*cool);q.SetShaderParameter("fall",Ease(t,drop,1.36f));q.SetShaderParameter("grain",new Vector2(3,1.2f));q.SetShaderParameter("speed",.35f*(1-cool));q.SetShaderParameter("fade",1-Ease(t,end-.16f,end));});
            Flesh(f,null,"Cell ribs",()=>Of("wizard cell",CellFrame,new(-.64f,-.64f,-.04f),new(.64f,.64f,1.3f),.0215f,p=>new(p.Z>1.0f?.7f:.12f,p.Z<.09f||p.Z>1.02f?.7f:.15f,0)),rib,1.24f,end,t=>new(Stand(x,SZ)*new Basis(SZ,.4f)*Basis.FromScale(new Vector3(1.68f,1.68f,tall)*(1-.03f*Tug(t,hit,.3f))),foot),.14f,s.Resisted?.06f:.16f,(q,t)=>{float cool=Ease(t,1.34f,hit);q.SetShaderParameter("base",heat.Lerp(new("4fae98"),cool));q.SetShaderParameter("ember",1.4f*(1-cool)+.25f+.9f*Near(MathF.Abs(t-hit),.16f));});
            // It is quenched, and the shock goes through whoever stands inside.
            for(int j=0;j<7;j++){float a=j*.8976f+row;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var steam=(new Color("7a9a94"),new Color("e6fff8"),new Color("ffffff"));int jj=j;Fume(f,null,"Quench steam",LowBank,steam,.75f,hit-.02f,hit+.6f,t=>Put((foot+o*(.9f+.9f*Ease(t,hit,hit+.5f)))with{Z=.06f+.5f*Ease(t,hit,hit+.6f)},new Basis(SZ,jj+t*2),.5f+.4f*Ease(t,hit,hit+.5f)));}
            HcBurst(c,HcWorld(m),hit,4.2f,9);Pop(f.Light("Glass quenched",chest+face*1.0f,3.7f,clear,Surface.Starburst,1),hit-.01f,.18f);Heave(c,m,hit,.14f,d,.12f,.1f,.7f);HcLamp(f.Hub("Quench lamp",chest+fh*1.3f),c,glass,4,.6f,hit-.02f,2.4f);
            if(s.Resisted){Pop(f.Light("Cell bursts",chest+face*.9f,3.2f,clear,Surface.Starburst,1),1.72f,.16f);for(int j=0;j<16;j++){int jj=j;float a=j*.3927f+.1f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var p0=foot+o*.85f+SZ*(tall*(.15f+.8f*Frac(j*.38f)));Flesh(f,null,"Cell shard",()=>Of("wizard cell shard",p=>MathF.Max(Gem(p,new(-.2f,0,0),new(.26f,0,0),.15f,.2f,.35f),MathF.Abs(p.Z)-.035f),new(-.22f,-.18f,-.05f),new(.28f,.18f,.05f),.0125f,p=>new(.3f,1,0)),rib,1.73f,2.5f,t=>{float l=t-1.73f;var p=p0+o*(2.1f*l)+SZ*(1.6f*l-6*l*l);bool down=p.Z<.06f;p.Z=MathF.Max(.06f,p.Z);if(down)p=(p0+o*1.1f)with{Z=.06f};return Put(p,new Basis((o+SZ*.5f).Normalized(),down?jj:l*(8+jj)),1.1f);},.01f,.25f);}}

        }
        return 0;
    }

    // ── Starfall · the constellation ─────────────────────────────────────────
    static float CutStar(Vector3 p)
    {
        // Eight long points and a small heart. It is thin along Z.
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();const float cell=MathF.PI/4;float k=MathF.Floor(a/cell+.5f);float b=a-k*cell;bool major=((int)MathF.Abs(k))%2==0;float reach=major?1:.56f;float x0=r*MathF.Cos(b),y0=MathF.Abs(r*MathF.Sin(b));float w=.2f*(1-x0/reach);return MathF.Max(y0+MathF.Abs(p.Z)*1.1f-w,-1)*.68f;
    }
    float FallenStars(Casting c)
    {
        c.Beats(.68f,1.3f,1.86f,2.62f);
        const float hit=1.6f,extra=1.92f;
        var f=WakeRoom(c,2.8f);var s=WizardStudy!;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();Color sky=new("9cc4ff"),white=new("fffdf0"),gold=new("ffe08a"),deep=new("1a2a6a");
        var star=new RotSkin(new("d8942a"),new("ffd268"),white,gold,.55f,.6f,.7f,0,.1f,.0f);var stone=Court(new("2a2838"),new("4c4860"),gold,.8f,.05f,.02f,1.4f);
        ArrayMesh Star()=>Of("wizard star",CutStar,new(-1.03f,-1.03f,-.22f),new(1.03f,1.03f,.22f),.0265f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(r<.24f||MathF.Abs(p.Z)>.12f?1:.3f,r>.5f?.7f:0,0);});
        var mid=c.Marks.Select(m=>HcCrown(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length+SZ*1.2f+fh*.6f;var up=(SZ-face*face.Z).Normalized();
        // The figure is a sword: seven small stars and one great one in the hilt.
        (float X,float Y)[] figure=[(-2.1f,-.55f),(-1.35f,-.3f),(-.6f,-.06f),(.18f,.2f),(.95f,.46f),(.5f,-.36f),(.0f,.82f),(1.7f,.7f)];(int A,int B)[] lines=[(0,1),(1,2),(2,3),(3,4),(3,5),(3,6),(4,7)];
        Vector3 Sky(int i)=>mid-x*.45f+x*(figure[i].X*1.15f)+up*(figure[i].Y*1.05f);
        for(int i=0;i<lines.Length;i++){var (a,b)=lines[i];float at=.42f+.07f*i;var pa=Sky(a);var pb=Sky(b);var line=Lit(f.Limb("Star line",pa.Lerp(pb,.1f),pa.Lerp(pb,.9f),.05f,sky,Surface.Mint),1);HcGrow(line,at,.1f,1.22f,.06f);}
        var falls=new List<(int Star,Vector3 To,float At,int Row,bool Foe)>();int next=0;int[] order=[0,1,2,5,6,3];
        for(int row=0;row<c.Marks.Length&&row<2;row++){var foot=HcFoot(c,c.Marks[row])with{Z=0};float g=row*2-1;falls.Add((order[next++],foot-fh*.55f+x*(1.05f*g),1.36f+.05f*row,row,false));falls.Add((order[next++],foot+fh*1.05f+x*(.35f*g),1.48f+.04f*row,row,false));falls.Add((order[next++],HcChest(c,c.Marks[row])+face*.25f,hit,row,true));}
        var all=falls.ToList();bool bonus=!s.Clean;var chosen=HcChest(c,c.Marks[0]);all.Add((4,(HcFoot(c,c.Marks[0])-fh*.95f-x*.5f)with{Z=0},1.52f,0,false));if(bonus)all.Add((7,chosen+face*.3f,extra,0,true));
        for(int i=0;i<all.Count;i++){
            var (which,to,at,row,foe)=all[i];int ii=i;bool great=which==7;var seat=Sky(which);float born=.08f+.05f*which;float go=at-.27f;float size=great?1.0f:foe?.64f:.48f;var bend=seat.Lerp(to,.4f)+SZ*.7f-x*.5f;Vector3 At(float t)=>t<go?seat+up*(.03f*MathF.Sin(t*6+ii)):Track(t,(go,seat,seat,1),(at,to,bend,1.7f));
            Flesh(f,null,great?"Great star":"Star",Star,star,born,foe?at+.01f:2.5f,t=>{var p=At(t);float down=Ease(t,at-.02f,at+.02f);bool set=!foe&&t>=at;var b=set?Stand(x,(SZ+x*.5f).Normalized())*new Basis(SZ,ii):Stand(x,face)*new Basis(SZ,.25f*MathF.Sin(t*3+ii)+(t>go?(t-go)*9:0));return Put(set?to+SZ*.24f:p,b,size*(.2f+.8f*Ease(t,born,born+.16f))*(1+.18f*MathF.Sin(t*13+ii*2)*(t<go?1:0)));},.06f,foe?.008f:.3f,(q,t)=>q.SetShaderParameter("ember",.5f+.5f*MathF.Max(0,MathF.Sin(t*9+ii*1.7f))+.7f*Ease(t,go,at)*(1-Ease(t,at,at+.6f))));
            InkStroke(f,"Falling star",t=>At(t),t=>(Math.Clamp(t-.17f,go,at-.004f),Math.Clamp(t-.015f,go+.004f,at)),face,SZ,great?.26f:foe?.18f:.12f,.24f,go,at+.2f,(white,gold,deep));
            if(!foe){
                // Each miss leaves a small lit crater.
                Flesh(f,null,"Star crater",()=>Of("wizard crater",p=>{float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();float rim=.62f+.05f*MathF.Sin(a*3)+.035f*MathF.Sin(a*7+1);float d=new Vector2((r-rim)*.8f,p.Z-.05f).Length()-.12f-.03f*MathF.Sin(a*11);d=Join(d,MathF.Max(r-rim,MathF.Abs(p.Z)-.035f),.06f);return MathF.Max(d,-p.Z-.03f)*.8f;},new(-.92f,-.92f,-.04f),new(.92f,.92f,.26f),.0365f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(r<.3f?.5f:MathF.Abs(MathF.Sin(MathF.Atan2(p.Y,p.X)*5))<.12f?.35f:0,p.Z>.12f?1:0,r<.5f?.5f:0);}),stone,at,2.6f,t=>Put(to with{Z=.0f},new Basis(SZ,ii),.86f*(.5f+.5f*Ease(t,at,at+.08f))),.02f,.3f,(q,t)=>q.SetShaderParameter("ember",1.3f*(1-.75f*Ease(t,at,at+.8f))));
                TurfKick(f,to,at,6,.7f);Pop(f.Light("Star lands",to+SZ*.3f+face*.3f,1.9f,white,Surface.Starburst,1),at-.01f,.14f);
            }
        }
        // Light joins the craters, and the figure is on the ground.
        for(int row=0;row<c.Marks.Length&&row<2;row++){var a=falls[row*3].To;var b=falls[row*3+1].To;var q=HcFoot(c,c.Marks[row])with{Z=0};foreach(var (u,v,w) in new[]{(a,q,1.62f),(b,q,1.66f)})Scored(f,"Line between craters",[(u.Lerp(v,.22f))with{Z=.08f},(u.Lerp(v,.5f))with{Z=.08f},(u.Lerp(v,.82f))with{Z=.08f}],.085f,sky,w,.1f,.85f);}
        if(c.Marks.Length>1){var a=falls[1].To;var b=falls[4].To;Scored(f,"Line between craters",[a.Lerp(b,.18f)with{Z=.08f},a.Lerp(b,.5f)with{Z=.08f},a.Lerp(b,.82f)with{Z=.08f}],.085f,sky,1.72f,.12f,.8f);}
        for(int row=0;row<c.Marks.Length;row++){
            int m=c.Marks[row];var chest=HcChest(c,m);var foot=HcFoot(c,m);var d=GunWay(c,chest)with{Z=0};d=d.Normalized();HcBurst(c,HcWorld(m),hit,4.8f,11);Pop(f.Light("Star strikes",chest+face*.7f,3.8f,white,Surface.Starburst,1),hit-.01f,.19f);Slivers(f,chest+face*.3f,SZ,1.4f,9,gold,hit,.12f);Stagger(c,m,hit,(d+x*.3f).Normalized(),.32f,.32f,row==0&&bonus?.3f:.95f);HcLamp(f.Hub("Star lamp",chest+fh*1.1f),c,gold,5,.8f,hit-.02f,2.3f);
            if(row==0){if(!s.Clean){HcBurst(c,HcWorld(m),extra,5.2f,13);Pop(f.Light("Great star strikes",chest+face*.7f,4.6f,white,Surface.Starburst,1),extra-.01f,.22f);Slivers(f,chest+face*.3f,fh,1.6f,12,gold,extra,.14f);Stagger(c,m,extra,d,.42f,.42f,.8f);TurfKick(f,foot,extra+.02f,8,1.0f);HcGrow(f.Floor("Great crater",foot+SZ*.055f,2.4f,SodDark,Surface.Fracture,1),extra,.06f,2.62f,.25f);}}
        }
        return 0;
    }

    // ── Rebuttal · the page that answers back ────────────────────────────────
    static float LetterForm(Vector3 p,int kind)
    {
        // Upright in XZ, readable from -Y. Broad pen strokes with split feet.
        float Pen(float x0,float z0,float x1,float z1,float w=.055f){var a=new Vector3(x0,0,z0);var b=new Vector3(x1,0,z1);var q=p-a;var ab=b-a;float h=Math.Clamp(q.Dot(ab)/ab.Dot(ab),0,1);var o=q-ab*h;return MathF.Max(new Vector2(o.X,o.Z).Length()-w,MathF.Abs(p.Y)-.05f)*.85f;}
        float Foot(float x0,float z0)=>MathF.Min(Pen(x0-.1f,z0,x0+.1f,z0,.032f),Egg(p,new(x0,0,z0),new(.06f,.06f,.05f)));
        switch(kind%5){
            case 0:return Join(Join(Join(Pen(-.16f,-.3f,-.16f,.34f),Pen(-.16f,.3f,.18f,.12f,.04f),.02f),Pen(-.16f,.02f,.18f,.12f,.04f),.02f),MathF.Min(Foot(-.16f,-.32f),Foot(-.16f,.36f)),.02f);
            case 1:return Join(Join(Join(Pen(0,-.32f,0,.32f),Pen(-.22f,.18f,0,.32f,.04f),.02f),Pen(.22f,.18f,0,.32f,.04f),.02f),Join(Pen(-.18f,-.06f,.18f,-.06f,.035f),Foot(0,-.33f),.02f),.02f);
            case 2:return Join(Join(Hoop(p,new(0,0,.1f),SY,.2f,.05f),Pen(0,-.34f,0,-.1f),.02f),Join(Egg(p,new(0,0,.1f),Vector3.One*.075f),Foot(0,-.34f),.01f),.01f);
            case 3:return Join(Join(Pen(-.2f,-.3f,.2f,.32f),Pen(.2f,-.3f,-.02f,.02f),.02f),MathF.Min(Foot(-.2f,-.32f),MathF.Min(Foot(.2f,-.32f),Foot(.2f,.33f))),.02f);
            default:return Join(Join(Pen(-.18f,-.3f,-.18f,.3f),Pen(.18f,-.3f,.18f,.3f),.02f),Join(Pen(-.18f,.2f,.18f,-.12f,.04f),MathF.Min(Foot(-.18f,-.32f),Foot(.18f,.32f)),.02f),.02f);}
    }
    static float ClosingBracket(Vector3 p)
    {
        // A tall square bracket in XZ that opens towards -X.
        float d=Gem(p,new(.1f,0,-1.15f),new(.1f,0,1.15f),.13f,.15f,.15f);foreach(int k in new[]{-1,1}){d=Join(d,Gem(p,new(.18f,0,1.02f*k),new(-.52f,0,1.02f*k),.11f,.1f,.24f),.02f);d=Join(d,Hoop(p,new(.1f,0,.5f*k),SZ,.14f,.04f),.01f);d=Join(d,Rod(p,new(.2f,0,.5f*k),new(.42f,0,.5f*k),.05f,.005f),.02f);}return Join(d,Hoop(p,new(.1f,0,0),SZ,.14f,.05f),.01f);
    }
    float InvertedScript(Casting c)
    {
        c.Beats(.66f,1.3f,1.86f,2.62f);
        const float meet=1.0f,hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=WizardStudy!;int m=s.Foe;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var chest=HcChest(c,m);var self=HcChest(c,c.Who.Id);var d=((chest-self)with{Z=0}).Normalized();Color green=new("6af0a0"),gd=new("0c4a30");
        var script=Court(new("2c9a64"),new("c8ffd8"),green,.8f,.05f,.01f,.7f);var turned=Cut(WizCrystal,WizPale,WizViolet,1.0f);var up=(SZ-face*face.Z).Normalized();
        // The foe's spell is a line of writing. It heads for the wizard's side.
        const int n=7;var mouth=chest+SZ*.5f+face*.5f-d*.3f;var wall=self.Lerp(chest,.42f)+SZ*.75f+face*.3f;
        var bracketAt=wall-d*.42f;Flesh(f,null,"Closing bracket",()=>Of("wizard bracket",ClosingBracket,new(-.56f,-.2f,-1.18f),new(.46f,.2f,1.18f),.0265f,p=>new(p.X<-.34f?1:GemEdge(p,new(.1f,0,-1.15f),new(.1f,0,1.15f))>.86f?.7f:.12f,MathF.Abs(MathF.Abs(p.Z)-.5f)<.05f||MathF.Abs(p.Z)<.05f?1:0,0)),Cut(WizCrystal,WizBrass,WizViolet,.9f),.58f,2.1f,t=>{var along=(-x*0+d-face*face.Dot(d)).Normalized();return Put(bracketAt-SZ*(1.1f*(1-Ease(t,.58f,.82f)))-d*(.16f*Tug(t,meet+.04f,.4f)),Stand(-along,(up-along*along.Dot(up)).Normalized()),1.05f);},.1f,.26f,(q,t)=>q.SetShaderParameter("ember",.5f+1.1f*Near(MathF.Abs(t-meet-.12f),.3f)));
        for(int j=0;j<n;j++){
            int jj=j;float born=.12f+.06f*j;float touch=meet+.045f*j;float land=j==n-1?hit:1.3f+.05f*j;
            Vector3 Out(float t){float u=Math.Clamp((t-born)/(touch-born),0,1);u=u*u*(1.4f-.4f*u);return mouth.Lerp(wall,u)+up*(.16f*MathF.Sin(u*9+jj*.7f)+.35f*Crest(u));}
            float a=j*MathF.Tau/n;var ring=chest+SZ*.42f+face*.62f+(x*MathF.Cos(a+.4f)*.86f+up*MathF.Sin(a+.4f)*.74f);var strikeAt=j==n-1?chest+SZ*.42f+face*.62f:ring;
            Vector3 Back(float t){float u=Math.Clamp((t-touch)/(land-touch),0,1);u=u*u;return wall.Lerp(strikeAt,u)-up*(.7f*Crest(u)*(jj%2==0?1:-.4f))+fh*(.5f*Crest(u));}
            var read=Stand(x,up);
            Flesh(f,null,"Foe's writing",()=>Of("wizard letter "+jj%5,p=>LetterForm(p,jj),new(-.34f,-.09f,-.42f),new(.34f,.09f,.44f),.0145f,p=>new(MathF.Abs(p.Y)>.04f?.35f:.05f,MathF.Abs(p.Z)>.28f?.7f:0,0)),script,born,touch+.01f,t=>Put(Out(t),read*new Basis(SY,.1f*MathF.Sin(t*8+jj)),.62f+.28f*Ease(t,born,born+.14f)),.06f,.01f);
            // It strikes the bracket, turns over and is the wizard's.
            Flesh(f,null,"Answered writing",()=>Of("wizard letter "+jj%5,p=>LetterForm(p,jj),new(-.34f,-.09f,-.42f),new(.34f,.09f,.44f),.0145f,p=>new(MathF.Abs(p.Y)>.04f?.35f:.05f,MathF.Abs(p.Z)>.28f?.7f:0,0)),turned,touch,s.Resisted?hit+.3f:2.5f,t=>{float u=Ease(t,touch,touch+.12f);bool last=jj==n-1;float size=(last?1.35f:.9f)*(t<land?1:last?1-.35f*Ease(t,land,land+.2f):.8f);var p=t<land?Back(t):strikeAt+(HcChestAt(c,m,chest)-chest);if(s.Resisted&&t>hit){float l=t-hit;var o=(strikeAt-chest).Normalized();p=strikeAt+o*(1.8f*l)+SZ*(1.0f*l-5*l*l);}return Put(p,read*new Basis(SY,MathF.PI*u+(t<land?0:.12f*MathF.Sin(t*6+jj))),size);},.01f,.2f,(q,t)=>q.SetShaderParameter("ember",.5f+1.0f*Near(MathF.Abs(t-land),.16f)+.9f*Near(MathF.Abs(t-touch),.12f)));
            Pop(f.Light("Letter turned",wall+face*.2f,1.1f,WizPale,Surface.Starburst,.9f),touch-.01f,.1f);if(j<n-1)Pop(f.Light("Letter lands",strikeAt+face*.2f,1.0f,WizViolet,Surface.Starburst,.9f),land-.01f,.1f);
            InkStroke(f,"Letter's way back",t=>Back(t),t=>(Math.Clamp(t-.12f,touch,land-.004f),Math.Clamp(t-.02f,touch+.004f,land)),face,SZ,j==n-1?.16f:.08f,.2f,touch,land+.16f,(WizPale,WizViolet,WizDeep));
        }
        InkStroke(f,"Foe speaks",t=>{float u=Math.Clamp((t-.1f)/.8f,0,1);return mouth.Lerp(wall,u)-up*.42f;},t=>(Math.Clamp(t-.4f,.1f,.896f),Math.Clamp(t,.104f,.9f)),face,SZ,.05f,.3f,.1f,1.1f,(new Color("e0ffe8"),green,gd));
        HcBurst(c,HcWorld(m,.8f),hit,5.0f,12);Pop(f.Light("Last word",chest+SZ*.42f+face*.9f,3.9f,WizPale,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+SZ*.3f,d,1.4f,10,WizViolet,hit,.11f);Stagger(c,m,hit,d,.38f,.34f,1.0f);HcLamp(f.Hub("Answer lamp",chest+fh*1.2f),c,WizViolet,4,.9f,hit-.02f,2.3f);
        return 0;
    }

    // ── Static Lock · the splayed hand ───────────────────────────────────────
    static float CopperFinger(Vector3 p)
    {
        // Rises along +Z from the ground and bends over towards +X. The tip is a ball.
        float d=Chain(p,.05f,(new(0,0,-.05f),.17f),(new(-.12f,0,.62f),.13f),(new(-.04f,0,1.22f),.1f),(new(.3f,0,1.68f),.06f));d=Join(d,Egg(p,new(.36f,0,1.76f),Vector3.One*.115f),.02f);foreach(var (q,w) in new[]{(new Vector3(-.12f,0,.62f),.165f),(new Vector3(-.04f,0,1.22f),.135f)})d=Join(d,Egg(p,q,Vector3.One*w),.02f);
        for(int j=0;j<7;j++){float z=.1f+.06f*j;d=Join(d,Hoop(p,new(-.02f-.012f*j*1.4f,0,z),SZ,.165f-.004f*j,.022f),.008f);}for(int j=0;j<4;j++)d=Join(d,Hoop(p,new(-.095f+.012f*j,0,.8f+.07f*j),SZ,.125f,.018f),.008f);return d;
    }
    float StaticHand(Casting c)
    {
        c.Beats(.66f,1.3f,1.86f,2.62f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.8f);var s=WizardStudy!;int m=s.Foe;var face=HcCam(c);var x=SZ.Cross(face);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,m)with{Z=0};var chest=HcChest(c,m);var crown=HcCrown(c,m);Color arc=new("8ff0ff"),white=new("f2feff"),deep=new("0c3c5a");
        var copper=Court(new("9a4f2a"),new("f0a868"),arc,.8f,.05f,.02f,1.2f,.5f);
        // It is already slowed. That is what the hand is waiting for.
        float tall=crown.Z/1.9f;Vector3 Out(int k)=>(x*MathF.Cos(k*1.2566f+.32f)+fh*MathF.Sin(k*1.2566f+.32f)).Normalized();
        Basis Lean(int k,float t){var o=Out(k);float shut=.30f*Ease(t,1.34f,1.5f)-.16f*Ease(t,.7f,1.2f)*(1-Ease(t,1.34f,1.5f))+.12f*Tug(t,hit,.3f)-.46f*Ease(t,1.72f,1.96f);var up=(SZ-o*shut+SZ.Cross(o)*(.03f*MathF.Sin(t*41+k)*Ease(t,.7f,1.0f)*(t<hit?1:0))).Normalized();var to=-o;to=(to-up*up.Dot(to)).Normalized();return Stand(to,up);}
        const float size=1.0f;Vector3 Root(int k)=>foot+Out(k)*1.18f;Vector3 Tip(int k,float t)=>Root(k)+Lean(k,t)*(new Vector3(.36f,0,1.76f)*size*tall)-SZ*(2.1f*(1-Ease(t,.12f+.05f*k,.4f+.05f*k)));
        for(int k=0;k<5;k++){int kk=k;float at=.1f+.05f*k;Flesh(f,null,"Copper finger",()=>Of("wizard finger",CopperFinger,new(-.34f,-.22f,-.1f),new(.5f,.22f,1.9f),.0245f,p=>new((p-new Vector3(.36f,0,1.76f)).Length()<.13f?.5f:0,(p-new Vector3(-.12f,0,.62f)).Length()<.18f||(p-new Vector3(-.04f,0,1.22f)).Length()<.145f||p.Z<.52f&&MathF.Abs(MathF.Sin(p.Z*52))>.7f?1:0,0)),copper,at,2.56f,t=>Put(Root(kk)-SZ*(2.1f*(1-Ease(t,.12f+.05f*kk,.4f+.05f*kk))+2.1f*Ease(t,2.2f,2.56f)),Lean(kk,t),size*tall),.04f,.2f,(q,t)=>q.SetShaderParameter("ember",.3f+1.1f*Ease(t,.6f,1.4f)*(1-Ease(t,1.8f,2.2f))));TurfKick(f,Root(k),at+.04f,4,.6f);HcGrow(f.Floor("Finger's hole",Root(k)+SZ*.05f,.8f,SodDark,Surface.Fracture,1),at,.08f,2.5f,.2f);HcSpan(f.Light("Charged tip",Tip(k,1.0f),.75f,arc,Surface.Corona,.7f),.66f+.05f*k,1.34f,.1f);}
        // Static crawls from finger to finger, faster every time.
        float[] jumps=[.6f,.76f,.9f,1.02f,1.12f,1.2f,1.27f,1.33f,1.39f,1.44f];for(int j=0;j<jumps.Length;j++){int jj=j,a=(j*2)%5,b=(j*2+2)%5;float at=jumps[j];InkStroke(f,"Static",t=>{float u=Math.Clamp((t-at)/.06f,0,1);var pa=Tip(a,at);var pb=Tip(b,at);var w=(pb-pa).Normalized();var q=w.Cross(face).Normalized();return pa.Lerp(pb,u)+q*(.17f*MathF.Sin(u*31+jj*2)*Crest(u))+SZ*(.2f*Crest(u));},t=>(at,Math.Clamp(t,at+.004f,at+.06f)),face,SZ,.075f,.12f,at,at+.17f,(white,arc,deep));Pop(f.Light("Static bites",Tip(b,at)+face*.15f,.9f,white,Surface.Starburst,1),at+.04f,.09f);}
        // All five let go at once into the foe's next turn.
        var bar=crown+SZ*.44f;for(int k=0;k<5;k++){int kk=k;InkStroke(f,"Discharge",t=>{float u=Math.Clamp((t-hit+.08f)/.08f,0,1);var pa=Tip(kk,hit-.08f);var to=bar+x*(.5f*(kk-2))+face*.2f;return pa.Lerp(to,u)+x*(.14f*MathF.Sin(u*27+kk)*Crest(u))+face*(.3f*Crest(u));},t=>(hit-.08f,Math.Clamp(t,hit-.076f,hit)),face,SZ,.12f,.22f,hit-.08f,hit+.24f,(white,arc,deep));}
        for(int j=0;j<12;j++){var p=bar+x*(.22f*(j-5.5f))+face*.2f;var chip=Lit(f.Limb("Turn emptied",p-x*.06f,p+x*.06f,.17f,AquaEdge,Surface.Mint),.7f);Arc(chip,p,(p+x*(.12f*(j-5.5f))+fh*(.5f+.1f*(j%3)))with{Z=.06f},.5f,8);Brief(chip,hit+.006f*j,.6f);}
        HcBurst(c,HcWorld(m,.9f),hit,4.4f,10);Pop(f.Light("Locked",bar+face*.5f,3.8f,white,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,bar,SZ,1.3f,10,arc,hit,.11f);Stagger(c,m,hit,((foot-HcFoot(c,c.Who.Id))with{Z=0}).Normalized(),.14f,.2f,.8f);HcLamp(f.Hub("Static lamp",chest+fh*1.3f),c,arc,4,.8f,.8f,2.2f);
        return 0;
    }
}
