using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Infernal. A foundry that walks: ruin stone, black iron and metal hot enough to pour. Five members carry
// armour plates, and each of them spends a plate by turning it into a different piece of foundry work.
public partial class Valley
{
    static readonly Color ThreeForgeIron=new("565a78"),ThreeForgeLit=new("ffb03a"),ThreeForgeHot=new("ff5a1e"),ThreeFel=new("9be84a"),ThreeRuin=new("a9a3b8");

    static void ThreeCastsInfernal(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Infernal:1:Falling Stone"]=((v,c)=>v.ThreeKeystone(c),.1f,CastMode.Stand);
        t["catalog:Infernal:2:Ruin"]=((v,c)=>v.ThreeColonnade(c),.1f,CastMode.Stand);
        t["catalog:Infernal:2:Cinder Armor"]=((v,c)=>v.ThreeTileKiln(c),.03f,CastMode.Stand);
        t["book:Pyre"]=((v,c)=>v.ThreeHotAnvil(c),.1f,CastMode.Stand);
        t["book:Brakk"]=((v,c)=>v.ThreeIronUmbrella(c),.05f,CastMode.Stand);
        t["book:Cindor"]=((v,c)=>v.ThreeIngots(c),.04f,CastMode.Stand);
        t["book:Velta"]=((v,c)=>v.ThreeCresset(c),.06f,CastMode.Stand);
        t["book:Mord"]=((v,c)=>v.ThreeSplitMould(c),.09f,CastMode.Stand);
    }
    // One plate as it hangs before the Infernal: a riveted iron shield-boss with a hot rune. Leaves when `go` says so.
    Piece ThreeForgePlate(Sculpt f,Vector3 at,Vector3 x,Vector3 face,float size=1)
    {
        var hub=f.Hub("Armour plate",at);
        On(ThreeSlab(f,"Plate iron",at,x,SZ,[new(-.7f,.62f),new(0,.8f),new(.7f,.62f),new(.78f,-.1f),new(.34f,-.82f),new(-.34f,-.82f),new(-.78f,-.1f)],.26f,ThreeForgeIron,Surface.Mint,.08f),hub).Natural=true;
        On(ThreeSlab(f,"Hot rune",at+face*.16f,x,SZ,[new(-.1f,.5f),new(.1f,.5f),new(.1f,.14f),new(.44f,-.02f),new(.36f,-.2f),new(.1f,-.08f),new(.1f,-.56f),new(-.1f,-.56f),new(-.1f,-.08f),new(-.36f,-.2f),new(-.44f,-.02f),new(-.1f,.14f)],.08f,ThreeForgeLit,Surface.Mint,.02f),hub).Natural=true;
        foreach(var (a,b) in new[]{(-.52f,.44f),(.52f,.44f),(-.54f,-.16f),(.54f,-.16f)})On(f.Ovoid("Rivet",at+face*.16f+x*a+SZ*b,face,.17f,.14f,ThreeFel,Surface.Mint),hub).Natural=true;
        return hub;
    }

    // ── Falling Stone · the burning keystone ─────────────────────────────────
    float ThreeKeystone(Casting c)
    {
        c.Beats(.34f,.44f,.86f,1.86f);
        var f=DrillFloor(c,1.86f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();
        var from=HcCrown(c,c.Who.Id)+SZ*3.4f+W(K9Dir(c))*1.6f;var hit=HcCrown(c,m)+SZ*.62f+flat*.3f;var rest=HcFoot(c,m)+flat*1.5f-x*1.3f+SZ*.6f;
        // It is lifted out of the turf at the caster's side, turned point down overhead and dropped along one steep line.
        var bed=HcFoot(c,c.Who.Id)+W(K9Dir(c))*1.3f-SZ*1.5f;
        Vector3 Way(float t)=>t<.42f?bed.Lerp(from,Ease(t,.02f,.4f)):t<.72f?HcLob(from,hit,1.1f)(MathF.Pow((t-.42f)/.3f,1.35f)):hit.Lerp(rest,Ease(t,.76f,1.0f))+SZ*(.9f*Crest(Ease(t,.76f,1.0f)))-SZ*(2.4f*Ease(t,1.42f,1.78f));
        float Lean(float t)=>.5f*(1-Ease(t,.05f,.36f))-1.25f*Ease(t,.78f,1.02f)-.3f*Ease(t,.42f,.7f)*(1-Ease(t,.7f,.74f));
        var hub=f.Hub("Keystone",from);ThreeMove(hub,Way,t=>new Basis(cam,Lean(t)));
        Piece S(Piece p){On(p,hub).Natural=true;return p;}
        S(ThreeSlab(f,"Wedge stone",from,x,SZ,[new(-1.02f,1.0f),new(-.4f,1.14f),new(.4f,1.14f),new(1.02f,1.0f),new(.88f,.3f),new(.52f,-1.0f),new(-.52f,-1.0f),new(-.88f,.3f)],1.0f,ThreeRuin,Surface.Mint,.15f));
        S(ThreeSlab(f,"Carved brow",from+cam*.54f+SZ*.62f,x,SZ,[new(-.74f,.2f),new(.74f,.2f),new(.66f,-.02f),new(.2f,-.16f),new(0,-.04f),new(-.2f,-.16f),new(-.66f,-.02f)],.18f,ThreeForgeIron,Surface.Mint,.05f));
        foreach(float e in new[]{-1f,1f})S(ThreeSlab(f,"Hot eye",from+cam*.58f+x*(.36f*e)+SZ*.3f,x,SZ,[new(-.24f*e,.02f),new(.22f*e,.17f),new(.16f*e,-.12f)],.12f,ThreeForgeLit,Surface.Mint,.03f));
        S(ThreeSlab(f,"Hot mouth",from+cam*.58f-SZ*.28f,x,SZ,[new(-.44f,.12f),new(-.2f,.02f),new(0,.12f),new(.2f,.02f),new(.44f,.12f),new(.26f,-.24f),new(-.26f,-.24f)],.12f,ThreeForgeHot,Surface.Mint,.03f));
        // Fire hangs off its upper face only while it falls.
        for(int i=0;i<3;i++){int k=i;float r=.34f-.07f*i;ThreeTube(f,"Falling fire",16,8,(u,t)=>Way(Math.Max(.4f,t-.13f*u))+SZ*(.9f+.5f*u)+x*((k-1)*.5f*(1-u*.4f)+.16f*MathF.Sin(9*u+17*t+k*2)*u),(u,t)=>r*(1-u*.86f)*Ease(t,.4f,.5f)*(1-Ease(t,.7f,.86f)),ThreeMatter(new("c22a08"),ThreeForgeLit,new("fff1b8"),.95f,.9f,new(2,5),new(0,-3),.66f),.4f,.88f,0,0);}
        HcBurst(c,HcWorld(m),.72f,3.4f,3);
        // What it breaks is the foe's own breastplate: two halves of a shield crack along the wedge and part.
        if(!s.Miss)foreach(float e in new[]{-1f,1f}){
            var at0=HcChest(c,m)+cam*.7f;var half=f.Hub("Split breastplate",at0);var away=x*(1.5f*e)+flat*.7f;float drop=at0.Z-HcFoot(c,m).Z-.12f;
            ThreeMove(half,t=>{float u=Math.Clamp((t-.78f)/.5f,0,1);return at0+away*u+SZ*(1.6f*u*(1-u)-drop*u*u)-SZ*(.8f*Ease(t,1.5f,1.78f));},t=>new Basis(cam,-1.5f*e*Ease(t,.78f,1.28f))*new Basis(x,-1.2f*Ease(t,.86f,1.28f)),t=>Ease(t,.6f,.68f));
            On(ThreeSlab(f,"Breastplate half",at0,x*e,SZ,[new(0,.74f),new(.66f,.6f),new(.62f,-.14f),new(.0f,-.8f),new(.17f,-.3f),new(-.08f,.08f),new(.14f,.36f)],.16f,new Color("7c8fc0"),Surface.Mint,.05f),half).Natural=true;
            On(ThreeSlab(f,"Breastplate trim",at0+cam*.1f,x*e,SZ,[new(.5f,.58f),new(.64f,.55f),new(.6f,-.12f),new(.06f,-.72f),new(.1f,-.52f),new(.48f,-.08f)],.06f,LionGold,Surface.Mint,.015f),half).Natural=true;
        }
        Slivers(f,hit,SZ+flat*.4f,1.6f,10,ThreeForgeLit,.73f,.14f);Brief(f.Floor("Bedded",rest-SZ*.55f,2.6f,ThreeForgeHot,Surface.Wave,.8f),1.0f,.32f,.3f);
        if(s.Miss)ThreeShrug(f,c,m,.98f,1.76f);
        return .44f;
    }

    // ── Ruin · the falling column ────────────────────────────────────────────
    float ThreeColonnade(Casting c)
    {
        c.Beats(.62f,.78f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var s=ThreeStudy!;var cam=HcCam(c);var (mid,along,order)=ThreeRank(c,c.Marks);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f;
        // It stands up out of the ground beyond the first foe, leans, and comes down along the whole line in front of them.
        var foot=mid-along*(half+2.3f)+flat*.75f;float tall=half*2+3.6f;var axis=along;var hinge=flat.Cross(SZ).Dot(along)>0?flat:-flat;
        float Tip(float t)=>MathF.PI*.5f*(.05f*Ease(t,.5f,.74f)+.95f*MathF.Pow(Math.Clamp((t-.7f)/.35f,0,1),2.1f))-.05f*MathF.Sin(Math.Clamp((t-1.05f)/.16f,0,1)*MathF.PI);
        // A crack runs ahead of it through the turf and shows where it will fall.
        ThreeLoft(f,"Ruin crack",2,36,(u,v,t)=>{float g=Ease(t,.02f,.6f);float q=Math.Min(v,g);var p=foot+along*(q*tall)+flat*(.22f*MathF.Sin(q*31)+.1f*MathF.Sin(q*77));float w=.26f*MathF.Sin(MathF.PI*Math.Clamp(q/Math.Max(.05f,g),.02f,1))*(1-Ease(t,2.05f,2.42f));return p+flat*((u-.5f)*2*w)+SZ*(.1f+.05f*MathF.Abs(u-.5f));},
            ThreeMatter(new("e03a08"),ThreeForgeLit,new("fff1b8"),1,.9f,new(2,18),new(0,-1),.7f),.02f,2.44f,0,0);
        var hub=f.Hub("Falling column",foot);
        ThreeMove(hub,t=>foot-SZ*((tall+.4f)*(1-Ease(t,.08f,.5f)))+SZ*(.62f*Ease(t,.8f,1.04f)),t=>new Basis(hinge,Tip(t)),t=>t<1.07f?1:.001f);
        void Fluted(Piece parent,Vector3 at,float z0,float len,float shake){
            for(int i=0;i<9;i++){float a=i*MathF.Tau/9;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);On(f.Limb("Flute",at+o*.5f+SZ*z0,at+o*.46f+SZ*(z0+len),.3f,i%2==0?ThreeRuin:new Color("cfc6dc"),Surface.Mint),parent).Natural=true;}
            On(ThreeSpun(f,"Drum core",at+SZ*z0,SZ,[(0,0),(.52f,0),(.5f,len),(0,len)],12,ThreeForgeHot,Surface.Mint),parent).Natural=true;
        }
        const int drums=4;float each=(tall-1.5f)/drums;
        On(ThreeSpun(f,"Column base",foot,SZ,[(0,0),(.95f,0),(.95f,.26f),(.74f,.34f),(.84f,.5f),(.62f,.62f),(0,.62f)],10,ThreeRuin,Surface.Mint),hub).Natural=true;
        for(int i=0;i<drums;i++)Fluted(hub,foot,.64f+each*i,each-.06f,0);
        var cap=foot+SZ*(.62f+each*drums);
        On(ThreeSpun(f,"Capital bell",cap,SZ,[(0,0),(.52f,0),(.6f,.14f),(.56f,.22f),(.9f,.56f),(0,.56f)],12,ThreeRuin,Surface.Mint),hub).Natural=true;
        On(ThreeSlab(f,"Capital slab",cap+SZ*.7f,along,flat,ThreeBoxed(1.9f,1.9f),.28f,new Color("cfc6dc"),Surface.Mint,.06f),hub).Natural=true;
        foreach(float e in new[]{-1f,1f})On(ThreeSpun(f,"Scroll",cap+SZ*.42f+along*(.62f*e)+flat*.52f,flat,[(.0f,-.1f),(.34f,-.1f),(.34f,.12f),(.16f,.2f),(0,.14f)],14,ThreeForgeLit,Surface.Mint),hub).Natural=true;
        // On the ground it is no longer one column: base, drums and capital part, roll a little way and sink.
        for(int i=0;i<drums+2;i++){
            int k=i;bool end=i==0||i==drums+1;float q=i==0?.3f:i==drums+1?tall-.45f:.64f+each*(i-.5f);var at=foot+along*q+SZ*.62f;float roll=(i%2==0?1:-1)*(.55f+.17f*i);
            var piece=f.Hub("Fallen drum",at);ThreeMove(piece,t=>at+flat*(roll*Ease(t,1.06f,1.5f))+along*(.16f*(k-2.5f)*Ease(t,1.06f,1.2f))+SZ*(.34f*Crest(Ease(t,1.06f,1.28f)))-SZ*(1.5f*Ease(t,1.96f+.04f*k,2.4f)),t=>new Basis(along,roll*1.7f*Ease(t,1.06f,1.5f)),t=>t<1.065f?.001f:1);
            if(end){On(ThreeSpun(f,"Fallen end",at-along*.3f,along,i==0?[(0,0),(.95f,0),(.95f,.26f),(.74f,.34f),(.84f,.5f),(.62f,.62f),(0,.62f)]:[(0,0),(.52f,0),(.6f,.14f),(.92f,.56f),(1.05f,.56f),(1.05f,.84f),(0,.84f)],10,ThreeRuin,Surface.Mint),piece).Natural=true;continue;}
            for(int j=0;j<9;j++){float a=j*MathF.Tau/9;var o=flat*MathF.Cos(a)+SZ*MathF.Sin(a);On(f.Limb("Flute",at+o*.48f-along*(each*.48f),at+o*.48f+along*(each*.48f),.3f,j%2==0?ThreeRuin:new Color("cfc6dc"),Surface.Mint),piece).Natural=true;}
            On(ThreeSpun(f,"Hot core",at-along*(each*.5f),along,[(0,0),(.46f,0),(.46f,each),(0,each)],10,ThreeForgeHot,Surface.Mint),piece).Natural=true;
        }
        Brief(f.Floor("Fall line",mid+flat*.7f,5.2f,ThreeForgeLit,Surface.Wave,.75f),1.05f,.4f,.3f);
        foreach(int m in order){HcBurst(c,HcWorld(m),1.05f,3f,3);
            if(s.Miss)ThreeShrug(f,c,m,1.34f,2.4f);}
        return .78f;
    }

    // ── Cinder Armor · the tile kiln ─────────────────────────────────────────
    float ThreeTileKiln(Casting c)
    {
        c.Beats(.62f,.78f,1.2f,2.52f);
        var f=DrillFloor(c,2.52f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);
        var foot=mid-flat*2.5f;Vector3 Post(float t)=>-SZ*(4.4f*(1-Ease(t,.02f,.44f))+4.6f*Ease(t,2.02f,2.44f));
        var kiln=f.Hub("Tile kiln",foot);ThreeMove(kiln,t=>foot+Post(t),null,t=>1+.035f*MathF.Sin(t*30)*Ease(t,.44f,.6f)*(1-Ease(t,1.0f,1.1f)));
        Piece K(Piece p){On(p,kiln).Natural=true;return p;}
        // A squat beehive of brick rings with a hot arched mouth and a chimney collar.
        for(int i=0;i<5;i++){float a=i/5f,b=(i+1)/5f;float R(float q)=>1.62f*MathF.Sqrt(MathF.Max(0,1-q*q*.86f));K(ThreeSpun(f,"Brick ring",foot+SZ*(.62f*i),SZ,[(0,0),(R(a),.03f),(R(a)+.05f,.12f),(R(b)+.05f,.5f),(R(b),.59f),(0,.59f)],14,i%2==0?new Color("b87a4a"):new Color("94583a"),Surface.Mint));}
        K(ThreeSpun(f,"Chimney",foot+SZ*3.05f,SZ,[(.3f,0),(.56f,.04f),(.5f,.42f),(.62f,.5f),(.62f,.64f),(.34f,.66f),(.3f,0)],12,ThreeForgeIron,Surface.Mint));
        var mouth=foot+flat*1.5f+SZ*.72f;
        K(ThreeSlab(f,"Hot mouth",mouth+flat*.06f,along,SZ,[new(-.62f,-.66f),new(.62f,-.66f),new(.62f,.12f),new(.44f,.52f),new(0,.72f),new(-.44f,.52f),new(-.62f,.12f)],.2f,ThreeForgeLit,Surface.Mint,.05f));
        for(int i=0;i<7;i++){float a=MathF.PI*i/6;K(ThreeSlab(f,"Arch brick",mouth+flat*.16f+along*(.78f*MathF.Cos(a))+SZ*(.1f+.76f*MathF.Sin(a)),along*MathF.Cos(a)+SZ*MathF.Sin(a),SZ*MathF.Cos(a)-along*MathF.Sin(a),ThreeBoxed(.34f,.33f),.3f,i%2==0?ThreeRuin:new Color("cfc6dc"),Surface.Mint,.05f));}
        ThreeTube(f,"Kiln fire",14,9,(u,t)=>foot+SZ*(3.3f+1.7f*u)+Post(t)+along*(.22f*MathF.Sin(5*u-14*t)*u),(u,t)=>(.34f*(1-u)+.03f)*Ease(t,.4f,.62f)*(1-Ease(t,1.5f,1.8f)),ThreeMatter(new("d03a10"),ThreeForgeLit,new("fff1b8"),.95f,.85f,new(2,5),new(0,-3),.66f),.38f,1.82f,0,0);
        // Three tiles fly to each ally in turn and stand overlapped before them, still glowing at the edge.
        int n=0;foreach(int m in order){
            int who=n++;var front=HcFoot(c,m)+flat*1.0f;
            for(int i=0;i<3;i++){
                int k=i;float land=1.05f+.09f*i+.03f*who,go=.7f+.09f*i+.03f*who;var set=front+along*(.0f+.34f*(i-1))+SZ*(.62f+.46f*i)+flat*(.13f*i);
                var lob=HcLob(mouth,set,2.1f);var tile=f.Hub("Fired tile",mouth);
                ThreeMove(tile,t=>(t<land?lob(Math.Clamp((t-go)/(land-go),0,1)):set)-SZ*(3.2f*MathF.Pow(Ease(t,2.02f+.04f*k,2.42f),1.6f)),t=>new Basis(along,-6.28f*(1-Ease(t,go,land))),t=>t<go?.001f:Ease(t,go,go+.08f));
                On(ThreeSlab(f,"Tile",mouth,along,SZ,[new(-.74f,.4f),new(.74f,.4f),new(.74f,-.36f),new(-.74f,-.36f)],.16f,i%2==0?new Color("a34f3c"):new Color("8a3f3a"),Surface.Mint,.05f),tile).Natural=true;
                // One fat roll along the top, as on a ridge tile, so the courses read as they overlap, with two hot maker's runes below.
                On(f.Limb("Tile roll",mouth+flat*.08f-along*.8f+SZ*.36f,mouth+flat*.08f+along*.8f+SZ*.36f,.27f,new Color("d08858"),Surface.Mint),tile).Natural=true;
                foreach(float w in new[]{-1f,1f})On(ThreeSlab(f,"Hot rune",mouth+flat*.11f+along*(.32f*w),along,SZ,[new(-.05f,.24f),new(.05f,.24f),new(.05f,.04f),new(.15f,-.08f),new(.07f,-.12f),new(0,-.04f),new(-.07f,-.12f),new(-.15f,-.08f),new(-.05f,.04f)],.06f,ThreeForgeLit,Surface.Mint,.012f),tile).Natural=true;
                Brief(f.Light("Tile set",set+flat*.3f,1.3f,ThreeForgeLit,Surface.Starburst,.85f),land,.15f);
            }
        }
        return .78f;
    }

    // ── Pyre · the white hot anvil ───────────────────────────────────────────
    float ThreeHotAnvil(Casting c)
    {
        c.Beats(.86f,1.26f,1.74f,3.0f);
        var f=DrillFloor(c,3.0f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var hit=HcChest(c,m)+cam*.3f;
        var ready=HcCrown(c,c.Who.Id)+W(K9Dir(c))*1.5f+SZ*1.5f;var go=(hit-ready).Normalized();var up=(SZ-go*SZ.Dot(go)).Normalized();
        bool plate=!s.Off;
        // The last plate softens, folds and is swallowed by the anvil. Without a plate the anvil stays dark.
        if(plate){var p0=ready-SZ*.1f+cam*1.0f;var hub0=ThreeForgePlate(f,p0,x,cam);ThreeMove(hub0,t=>p0+SZ*(.7f*(1-Ease(t,.04f,.3f)))-cam*(1.0f*Ease(t,.62f,.92f)),t=>new Basis(x,-1.4f*Ease(t,.6f,.92f)),t=>Ease(t,.04f,.2f)*(1-.999f*Ease(t,.84f,.94f)));
            for(int i=0;i<5;i++){float a=(i-2)*.28f;var drop=p0+x*a-SZ*.6f;HcSpan(f.Add("Melt drop",Shape.Sphere,drop,.2f,.3f,ThreeForgeLit,Surface.Mint),.56f+.05f*i,.8f+.05f*i,.03f).Path.AddRange([drop,drop-SZ*.5f-cam*.9f]);}}
        Vector3 Way(float t)=>t<1.26f?ready-SZ*(4.4f*(1-Ease(t,.02f,.5f)))-go*(1.0f*Ease(t,.96f,1.26f)):t<1.6f?(ready-go).Lerp(hit-go*1.5f,MathF.Pow((t-1.26f)/.34f,1.9f)):hit-go*1.5f+(-go*.9f+cam*.9f)*Ease(t,1.66f,2.0f)+SZ*(.7f*Crest(Ease(t,1.66f,2.0f)))-SZ*((hit.Z-HcFoot(c,m).Z-.75f)*Ease(t,1.72f,2.06f)+3.6f*Ease(t,2.44f,2.9f));
        var anvil=f.Hub("Anvil",ready);var level=new Basis(go,up.Cross(go),up);
        ThreeMove(anvil,Way,t=>new Basis(up.Cross(go).Normalized(),-.5f*Ease(t,1.0f,1.24f)*(1-Ease(t,1.3f,1.5f))+.0f));
        // Black iron until the plate has gone into it at .92, white hot from then on.
        foreach(bool lit in plate?new[]{false,true}:new[]{false}){Color skin=lit?ThreeForgeHot:ThreeForgeIron;bool hot=lit;
        var state=On(f.Hub("Anvil state",ready),anvil);state.Animate=(p,t)=>{p.Node.Position=Vector3.Zero;p.Node.Basis=Basis.Identity.Scaled(Vector3.One*(plate&&hot!=t>=.92f?.001f:1));};
        Piece A(Piece p){On(p,state).Natural=true;return p;}
        // Side outline: long horn forward, step, face, heel, waist and spread foot.
        A(ThreeSlab(f,"Anvil body",ready,go,up,[new(1.66f,.34f),new(1.1f,.5f),new(.6f,.52f),new(.58f,.62f),new(-1.02f,.62f),new(-1.06f,.26f),new(-.5f,.04f),new(-.36f,-.3f),new(-.72f,-.56f),new(-.76f,-.78f),new(.64f,-.78f),new(.6f,-.56f),new(.24f,-.3f),new(.36f,.0f),new(.98f,.1f)],.92f,skin,Surface.Mint,.13f));
        A(ThreeSlab(f,"Bright face",ready+up*.65f-go*.22f,go,up.Cross(go),ThreeBoxed(1.56f,.86f),.1f,lit?new Color("fff0b0"):new Color("aab6dc"),Surface.Mint,.03f));
        foreach(float e in new[]{-1f,1f})A(ThreeSlab(f,"Fel rune",ready+up.Cross(go)*(.5f*e)-go*.24f+up*.3f,go,up,[new(-.42f,.12f),new(.0f,.2f),new(.42f,.12f),new(.1f,.02f),new(.0f,-.2f),new(-.1f,.02f)],.06f,lit?ThreeForgeLit:ThreeFel,Surface.Mint,.015f));}
        if(plate)Brief(f.Light("Anvil lights",ready+cam*.9f,3.2f,ThreeForgeLit,Surface.Starburst,.9f),.92f,.26f);
        if(plate)for(int i=0;i<12;i++){int k=i;float lag=.013f*(k+1);ThreePuff(f,"Heat trail",t=>Way(Math.Max(1.2f,t-lag))-go*(.7f+.09f*k)+up*(.3f*MathF.Sin(k*2.1f)+.06f*MathF.Sin(k+t*20)),t=>(.4f-.024f*k)*Ease(t,1.24f+lag,1.36f+lag)*(1-Ease(t,1.58f,1.82f))+.001f,k*1.3f,ThreeFlare(k),1.24f,1.86f);}
        HcBurst(c,HcWorld(m),1.6f,plate?4.4f:2.8f,plate?4:2);Slivers(f,hit,-go+SZ*.7f,plate?2.2f:1.4f,plate?14:7,ThreeForgeLit,1.61f,.14f);
        if(plate){
            // The guard it went through is left standing in the air with a horn-sized hole, then drops.
            var g0=hit-go*.35f;var guard=f.Hub("Pierced guard",g0);ThreeMove(guard,t=>g0+cam*.3f+x*(.7f*Ease(t,1.72f,2.0f))-SZ*((g0.Z-HcFoot(c,m).Z+1.2f)*MathF.Pow(Math.Clamp((t-1.9f)/.6f,0,1),2)),t=>new Basis(cam,-1.1f*Ease(t,1.78f,2.4f)),t=>Ease(t,1.34f,1.46f));
            for(int i=0;i<6;i++){float a=i*MathF.Tau/6+.2f;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);On(ThreeSlab(f,"Guard petal",g0+o*.62f,o,cam.Cross(o),[new(-.3f,-.12f),new(.1f,-.36f),new(.36f,-.26f),new(.36f,.26f),new(.1f,.36f),new(-.3f,.12f)],.13f,i%2==0?new Color("7c8fc0"):new Color("9fb0dc"),Surface.Mint,.035f),guard).Natural=true;}
        }
        Brief(f.Floor("Anvil down",HcFoot(c,m)+cam*1.2f+SZ*.06f,3f,ThreeForgeHot,Surface.Wave,.8f),2.04f,.36f,.3f);
        return 1.26f;
    }

    // ── Brakk · the iron umbrella ────────────────────────────────────────────
    float ThreeIronUmbrella(Casting c)
    {
        c.Beats(.86f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,s.Allies);
        float span=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.5f;int plates=s.Off?0:2;var foot=mid-flat*2.2f;float tall=5.1f;var top=foot+SZ*tall;
        Vector3 Post(float t)=>-SZ*(6.6f*(1-Ease(t,.2f,.66f))+7.4f*Ease(t,2.62f,3.04f));
        // Spent plates melt off the caster and run as iron drops to the crown of the umbrella.
        for(int i=0;i<plates;i++){
            var p0=HcCrown(c,c.Who.Id)+SZ*(1.5f)+cam*.5f+along*(1.2f*(i-.5f)+.8f);float d=.1f*i;var pl=ThreeForgePlate(f,p0,along,cam);
            ThreeMove(pl,t=>p0+SZ*(.6f*(1-Ease(t,.02f+d,.24f+d)))-SZ*(.3f*Ease(t,.56f+d,.8f+d)),null,t=>Ease(t,.02f+d,.18f+d)*(1-.999f*Ease(t,.7f+d,.92f+d)));
            for(int j=0;j<7;j++){float g=.62f+d+.035f*j;var lob=HcLob(p0+along*(.14f*(j-3)),top,1.2f);var drop=f.Hub("Iron drop",p0);ThreeMove(drop,t=>lob(Math.Clamp((t-g)/.44f,0,1)),null,t=>Ease(t,g,g+.05f)*(t>g+.45f?.001f:1));On(f.Ovoid("Drop",p0,SZ,.24f,.34f,ThreeForgeLit,Surface.Mint),drop).Natural=true;}
        }
        var um=f.Hub("Iron umbrella",foot);ThreeMove(um,t=>foot+Post(t));
        On(ThreeSpun(f,"Umbrella pole",foot,SZ,[(0,0),(.16f,0),(.16f,.3f),(.09f,.4f),(.09f,tall-.4f),(.24f,tall-.3f),(.24f,tall),(.1f,tall+.1f),(.16f,tall+.4f),(0,tall+.78f)],10,ThreeForgeIron,Surface.Mint),um).Natural=true;
        // Eleven ribs swing up from the pole and the iron skin draws tight between them. It leans toward the foes.
        float Open(float t)=>Ease(t,1.04f,1.6f)*(1-Ease(t,2.44f,2.7f));
        const int ribs=11;Vector3 Rib(float a,float q,float t){
            float o=Open(t);var dir=along*MathF.Cos(a)*span*1.05f+flat*MathF.Sin(a)*2.3f;float r=q*(.1f+.9f*o);
            return top+Post(t)+dir*r-SZ*(q*q*1.1f*o+q*3.6f*(1-o))-flat*(.0f);}
        for(int i=0;i<ribs;i++){float a=i*MathF.Tau/ribs;ThreeTube(f,"Iron rib",12,7,(u,t)=>Rib(a,u,t),(u,t)=>.1f*(1-.35f*u),ThreeMatter(ThreeForgeIron,new("8f9ccc"),new("dfe6ff"),1,.2f,new(2,6),Vector2.Zero,.8f),.2f,3.06f,0,0);
            Brief(f.Light("Rib locked",Rib(a,1,1.6f)+SZ*.0f,1.1f,ThreeForgeLit,Surface.Starburst,.85f),1.56f+.01f*(i%4),.18f).Lavish=i%2==1;}
        ThreeLoft(f,"Iron skin",66,8,(u,v,t)=>{float a=u*MathF.Tau;float k=u*ribs;float sag=MathF.Abs(MathF.Sin(k*MathF.PI));float q=.06f+.92f*v*(1-.09f*sag);return Rib(a,q,t)-SZ*(.17f*sag*v*Open(t))+SZ*.03f;},
            ThreeMatter(new("3f4468"),new("7884b8"),ThreeForgeLit,.96f,.2f,new(22,4),Vector2.Zero,.86f,0,.42f),1.0f,2.72f,.05f,.02f);
        // A row of drops falls on it and runs off: the shield, not the weather, is what stays.
        int n=0;foreach(int m in order){float d=.04f*n++;Brief(f.Floor("Sheltered",HcFoot(c,m)+SZ*.06f,2.8f,ThreeForgeLit,Surface.Wave,.8f),1.6f+d,.45f,.3f);
            }
        if(s.Improved){for(int i=0;i<plates;i++){var at0=top;var to=HcChest(c,c.Who.Id)+cam*.5f;var lob=HcLob(at0,to,.6f);float g=1.9f+.12f*i;var drop=f.Hub("Returned iron",at0);ThreeMove(drop,t=>lob(Math.Clamp((t-g)/.36f,0,1)),null,t=>Ease(t,g,g+.05f)*(t>g+.37f?.001f:1));On(f.Ovoid("Cooled drop",at0,SZ,.4f,.56f,ThreeGood,Surface.Mint),drop).Natural=true;Brief(f.Light("Taken back",to,1.7f,ThreeGood,Surface.Starburst,.9f),g+.36f,.2f);}}
        return 1.2f;
    }

    // ── Cindor · the two ingots ──────────────────────────────────────────────
    float ThreeIngots(Casting c)
    {
        c.Beats(.9f,1.26f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int id=c.Who.Id;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();var chest=HcChest(c,id)+flat*.7f;
        Vector2[] bar=[new(-.84f,-.26f),new(.84f,-.26f),new(.64f,.26f),new(-.64f,.26f)];
        if(s.Off){
            // Nothing to melt. A hot bar lies on the ground before Cindor and three blows of its own weight flatten it into a plate.
            var at0=HcFoot(c,id)-flat*1.5f+x*2.2f+SZ*.55f;var hub=f.Hub("Hot ingot",at0);
            float Flat(float t)=>.33f*(Ease(t,.92f,1.0f)+Ease(t,1.26f,1.34f)+Ease(t,1.56f,1.62f));
            ThreeMove(hub,t=>at0-SZ*(1.6f*(1-Ease(t,.04f,.5f)))+(chest+SZ*1.6f+x*.9f-at0)*Ease(t,1.8f,2.3f)-SZ*(5.6f*MathF.Pow(Ease(t,2.66f,3.06f),1.6f)));
            var ingot=On(ThreeSlab(f,"Ingot",at0,x,SZ,bar,.7f,ThreeForgeHot,Surface.Mint,.1f),hub);ingot.Natural=true;
            ingot.Animate=(p,t)=>{float q=Flat(t);p.Node.Scale=t>1.61f?Vector3.One*.001f:new Vector3(1+.24f*q,1+.24f*q,1-.62f*q);};
            var made=ThreeForgePlate(f,at0,x,cam);made.Parent=hub;ThreeMove(made,_=>Vector3.Zero,t=>new Basis(x,-1.35f*(1-Ease(t,1.8f,2.2f))),t=>t<1.6f?.001f:1);
            for(int i=0;i<3;i++){float at=.95f+.325f*i;var ram=f.Hub("Drop hammer",at0);int k=i;ThreeMove(ram,t=>at0+SZ*(.5f+3.0f*(1-MathF.Pow(Math.Clamp((t-at+.26f)/.26f,0,1),2))+3.4f*Ease(t,at+.04f,at+.22f)),null,t=>t<at-.26f||t>at+.22f?.001f:1);
                On(ThreeSpun(f,"Hammer block",at0,SZ,[(0,0),(.6f,0),(.66f,.1f),(.66f,.62f),(.4f,.8f),(.16f,.86f),(.16f,1.9f),(0,1.9f)],8,ThreeForgeIron,Surface.Mint),ram).Natural=true;
                Brief(f.Light("Hammer fall",at0+SZ*.3f+cam*.5f,2f+.4f*i,ThreeForgeLit,Surface.Starburst,.9f),at,.18f);Slivers(f,at0+SZ*.3f,SX+SZ*.5f,1.5f,7,ThreeForgeLit,at,.1f);}
            Brief(f.Light("Plate forged",chest+SZ*1.6f+x*.9f,2.4f,ThreeForgeLit,Surface.Starburst,.9f),2.3f,.24f);
            return 1.26f;
        }
        for(int i=0;i<2;i++){
            float e=i==0?-1:1,d=.12f*i;var hang=HcCrown(c,id)+SZ*1.2f+x*(1.55f+1.15f*e);var tray=HcFoot(c,id)-flat*1.7f+x*(2.2f+1.2f*e)+SZ*.3f;
            var pl=ThreeForgePlate(f,hang,x,cam);ThreeMove(pl,t=>hang+SZ*(.6f*(1-Ease(t,.02f+d,.24f+d))),t=>new Basis(cam,-.2f*e),t=>Ease(t,.02f+d,.18f+d)*(1-.999f*Ease(t,.62f+d,1.1f+d)));
            // The mould: an open iron tray that comes up to catch the run.
            var mould=f.Hub("Ingot mould",tray);ThreeMove(mould,t=>tray-SZ*(1.3f*(1-Ease(t,.1f+d,.44f+d))+1.5f*Ease(t,1.9f+d,2.3f+d)));
            foreach(float w in new[]{-1f,1f}){On(ThreeSlab(f,"Mould side",tray+flat*(.42f*w),x,SZ,[new(-.96f,-.3f),new(.96f,-.3f),new(1.04f,.26f),new(-1.04f,.26f)],.14f,ThreeForgeIron,Surface.Mint,.04f),mould).Natural=true;On(ThreeSlab(f,"Mould end",tray+x*(.96f*w),flat,SZ,ThreeBoxed(.9f,.56f),.14f,ThreeForgeIron,Surface.Mint,.04f),mould).Natural=true;}
            ThreeTube(f,"Running slag",22,9,(u,t)=>{var a=hang-SZ*.5f;return a.Lerp(tray,u)+cam*(.9f*Crest(u))-SZ*0+x*(.07f*MathF.Sin(9*u-16*t));},(u,t)=>{float head=Ease(t,.52f+d,.84f+d),tail=Ease(t,1.0f+d,1.3f+d);return u>head||u<tail?.004f:.2f*(1-.3f*u)+.05f*MathF.Sin(u*16-t*22);},ThreeMatter(new("e0480c"),ThreeForgeLit,new("fff6cf"),1,.9f,new(2,8),new(0,-4),.62f),.5f+d,1.34f+d,0,0);
            // The filled bar cools from orange to living green, lifts out and is pressed into the Infernal's chest.
            float land=1.6f+.22f*i;var enter=chest+SZ*(.2f-.5f*i);var lob=HcLob(tray,enter,1.7f);
            foreach(bool hot in new[]{true,false}){var ing=f.Hub("Ingot",tray);bool h=hot;ThreeMove(ing,t=>t<land-.3f?tray:lob(Math.Clamp((t-land+.3f)/.3f,0,1))-flat*(.8f*Ease(t,land,land+.2f)),t=>new Basis(cam,-6.28f*Ease(t,land-.3f,land)),t=>{float g=Ease(t,.86f+d,1.24f+d);if(h!=t<land-.24f)return .001f;return Math.Max(.001f,g)*(t>land+.2f?.001f:1);});
                On(ThreeSlab(f,"Ingot bar",tray,x,SZ,bar,.6f,hot?ThreeForgeLit:ThreeGood,Surface.Mint,.09f),ing).Natural=true;On(ThreeSlab(f,"Ingot stamp",tray+flat*.32f,x,SZ,[new(-.4f,.08f),new(-.08f,.08f),new(0,.17f),new(.08f,.08f),new(.4f,.08f),new(.08f,-.08f),new(0,-.17f),new(-.08f,-.08f)],.06f,ThreePale,Surface.Mint,.015f),ing).Natural=true;}
            Brief(f.Light("Pressed home",enter+flat*.5f,2.6f,ThreeGood,Surface.Starburst,.9f),land,.24f);Slivers(f,enter+flat*.3f,SX+SZ*.5f,1.5f,8,ThreeForgeLit,land,.1f);
        }
        Brief(f.Floor("Warm ground",HcFoot(c,id)+SZ*.06f,3.6f,ThreeGood,Surface.Wave,.8f),1.6f,.5f,.3f);
        return 1.26f;
    }

    // ── Velta · the iron cresset ─────────────────────────────────────────────
    float ThreeCresset(Casting c)
    {
        c.Beats(.9f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();var ahead=(HcFoot(c,s.Foes[0])-HcFoot(c,c.Who.Id));ahead=(ahead-SZ*ahead.Z).Normalized();
        int plates=s.Off?0:1;var foot=HcFoot(c,c.Who.Id)+ahead*3.0f;float tall=3.5f;var cup=foot+SZ*tall;
        Vector3 Post(float t)=>-SZ*(5.4f*(1-Ease(t,.04f,.52f))+6.2f*Ease(t,2.56f,3.0f));
        var post=f.Hub("Iron cresset",foot);ThreeMove(post,t=>foot+Post(t));Piece P(Piece p){On(p,post).Natural=true;return p;}
        P(ThreeSpun(f,"Cresset pole",foot,SZ,[(0,0),(.62f,0),(.5f,.2f),(.17f,.36f),(.13f,1.7f),(.28f,1.8f),(.28f,1.94f),(.13f,2.04f),(.13f,tall-.7f),(.4f,tall-.5f),(0,tall-.5f)],10,ThreeForgeIron,Surface.Mint));
        // A basket of seven bent claws round a heap of coals.
        for(int i=0;i<7;i++){float a=i*MathF.Tau/7;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(f.Limb("Basket claw",cup-SZ*.55f+o*.3f,cup+SZ*.15f+o*.92f,.17f,ThreeForgeIron,Surface.Mint));P(f.Limb("Claw tip",cup+SZ*.12f+o*.92f,cup+SZ*.86f+o*.74f,.14f,LionGold,Surface.Mint));}
        P(ThreeSpun(f,"Basket hoop",cup+SZ*.12f,SZ,[(.84f,-.1f),(1.02f,-.1f),(1.02f,.1f),(.84f,.1f),(.84f,-.1f)],16,LionGold,Surface.Mint));
        for(int i=0;i<9;i++){float a=i*2.4f,r=.2f+.055f*i;P(f.Ovoid("Coal",cup+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,.02f*(9-i)),new Vector3(MathF.Sin(a),1,.4f),.5f,.44f,i%3==0?ThreeForgeLit:ThreeForgeHot,Surface.Mint));}
        float Roar(float t)=>Ease(t,.5f,.8f)*(.55f+.75f*Ease(t,.96f,1.24f)-.5f*Ease(t,1.7f,1.95f))*(1-Ease(t,2.4f,2.7f));
        // Lumps of fire climb out of the coals one after another. Each is spent at the top of its climb.
        for(int i=0;i<13;i++){int k=i;float a=i*2.4f;ThreePuff(f,"Challenge flame",t=>{float q=(t*1.5f+k/13f)%1f;return cup+Post(t)+new Vector3(MathF.Cos(a+q*2),MathF.Sin(a+q*2),0)*(.42f*(1-q*.8f))+SZ*(.12f+2.3f*q*Roar(t));},t=>{float q=(t*1.5f+k/13f)%1f;return .62f*MathF.Min(1,q*7)*(1-MathF.Pow(q,1.3f))*Math.Min(1,Roar(t)*1.5f)+.001f;},k*1.3f,ThreeFlare(k),.46f,2.74f);}
        // The spent plate is a reflector: it swings in behind the fire and turns it on the other foe.
        if(plates>0){var p0=HcCrown(c,c.Who.Id)+SZ*1.5f+cam*.4f;var back=cup-ahead*1.35f+SZ*.7f;var pl=ThreeForgePlate(f,p0,x,cam);ThreeMove(pl,t=>p0.Lerp(back,Ease(t,.5f,.98f))+SZ*(.8f*Crest(Ease(t,.5f,.98f)))+(t>2.5f?Post(t):Vector3.Zero),t=>new Basis(SZ,1.0f*Ease(t,.6f,1f)-1.9f*Ease(t,1.7f,1.98f)),t=>1.15f*Ease(t,.04f,.2f));}
        int n=0;foreach(int m in s.Foes){
            bool anchor=m==s.Foes[0];bool called=anchor||(plates>0&&!s.Miss);var to=HcChest(c,m)+cam*.2f;var from=cup+SZ*.5f;var lob=HcLob(from,to,1.5f);n++;
            // Each foe is struck by a burning tongue with a barbed head that stays joined to the basket.
            // A tongue of fire is thrown at each foe: lumps in one file, the largest first, strung on the same arc.
            for(int q0=0;q0<11;q0++){int k=q0;float lag=.026f*k;ThreePuff(f,"Fire tongue",t=>lob(MathF.Pow(Math.Clamp((t-1.24f-lag)/.36f,0,1),1.5f))+SZ*(.1f*MathF.Sin(k*1.9f-t*18)),t=>(.42f-.018f*k)*Ease(t,1.24f+lag,1.32f+lag)*(1-Ease(t,1.66f+lag*.6f,1.94f+lag*.4f))+.001f,k*1.7f+n,ThreeFlare(k+n),1.24f+lag,2.06f);}
            HcBurst(c,HcWorld(m),1.6f,3.2f,2);
            if(!called)if(plates>0)ThreeShrug(f,c,m,2.06f,3.0f);
        }
        if(plates>0&&!s.Miss&&s.Foes.Length>1){
            // The turned light finds the second foe: a hard gold beam from the plate.
            var other=HcFoot(c,s.Foes[1])+SZ*.1f;Brief(f.Floor("Found by the light",other,3f,ThreeForgeLit,Surface.Wave,.9f),2.0f,.4f,.3f);
        }
        return 1.24f;
    }

    // ── Mord · the split mould ───────────────────────────────────────────────
    float ThreeSplitMould(Casting c)
    {
        c.Beats(.62f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();
        var hit=HcChest(c,foe)+cam*.2f;var cast=HcCrown(c,id)+SZ*1.7f+W(K9Dir(c))*1.3f;var go=(hit-cast).Normalized();
        // The foe strikes first: a short red cut on Mord is what sets the rest off.
        var wound=HcChest(c,id)+W(K9Dir(c))*.6f;var foeDir=(wound-HcChest(c,foe)).Normalized();var bolt=f.Hub("Foe's blow",hit);ThreeMove(bolt,t=>hit.Lerp(wound,Math.Clamp((t-.12f)/.3f,0,1)),null,t=>t<.12f||t>.44f?.001f:1);
        On(ThreeSpun(f,"Foe's bolt",hit,foeDir,[(0,-.9f),(.12f,-.8f),(.12f,.1f),(.3f,.16f),(0,.8f)],6,ThreeBad,Surface.Mint),bolt).Natural=true;HcWake(f,"Bolt streak",u=>hit.Lerp(wound,u),.12f,.3f,12,.36f,ThreeBad,new Color("8a3a46"));
        Brief(f.Light("Struck",wound,2.4f,ThreeBad,Surface.Starburst,.9f),.42f,.22f);Slivers(f,wound,-foeDir,1.4f,7,ThreeForgeLit,.42f,.12f);
        // The plate splits edge from edge, each half thickens into one side of a mould, and they clap shut.
        foreach(float e in new[]{-1f,1f}){
            var half=f.Hub("Mould half",cast);float side=e;
            float Gap(float t)=>1.5f*(1-Ease(t,.72f,.94f))+1.7f*Ease(t,1.2f,1.34f);
            ThreeMove(half,t=>cast+x*(side*Gap(t))-flat*((side>0?3.4f:1.2f)*Ease(t,1.22f,1.7f))+SZ*(.8f*(1-Ease(t,.46f,.7f)))-SZ*((cast.Z-HcFoot(c,id).Z+1.4f)*MathF.Pow(Math.Clamp((t-1.36f)/.6f,0,1),2)),t=>new Basis(SZ,side*.7f*(1-Ease(t,.72f,.94f)))*new Basis(cam,-side*1.3f*Ease(t,1.24f,1.8f)),t=>Ease(t,.46f,.62f));
            On(ThreeSlab(f,"Mould block",cast+x*(.5f*e),x*e,SZ,[new(-.44f,-.9f),new(.36f,-.9f),new(.56f,-.6f),new(.56f,.6f),new(.36f,.9f),new(-.44f,.9f),new(-.44f,.62f),new(-.12f,.4f),new(-.04f,0),new(-.12f,-.4f),new(-.44f,-.62f)],1.3f,ThreeForgeIron,Surface.Mint,.1f),half).Natural=true;
            On(ThreeSlab(f,"Mould rune",cast+x*(.72f*e)+cam*.68f,x,SZ,[new(-.12f,.5f),new(.12f,.5f),new(.2f,0),new(.12f,-.5f),new(-.12f,-.5f),new(-.2f,0)],.08f,ThreeFel,Surface.Mint,.02f),half).Natural=true;
            foreach(float z in new[]{-.66f,.66f})On(f.Limb("Clamp pin",cast+x*(.1f*e)+SZ*z+cam*.66f,cast+x*(.8f*e)+SZ*z+cam*.66f,.16f,LionGold,Surface.Mint),half).Natural=true;
        }
        Brief(f.Light("Mould shut",cast+cam*.8f,2.6f,ThreeForgeLit,Surface.Starburst,.9f),.94f,.2f);
        ThreeTube(f,"Pour",12,8,(u,t)=>cast+SZ*(2.6f-1.8f*u),(u,t)=>{float a=Ease(t,.92f,1.0f),b=Ease(t,1.08f,1.18f);return u>a||u<b?.004f:.17f+.03f*MathF.Sin(u*14-t*20);},ThreeMatter(new("e0480c"),ThreeForgeLit,new("fff6cf"),1,.9f,new(2,6),new(0,-4),.62f),.9f,1.2f,0,0);
        // Out of it comes one flanged iron head, still hot, thrown straight back at whoever struck.
        var back=hit-go*1.1f-x*.4f;float floor=HcFoot(c,foe).Z+.6f;
        Vector3 Way(float t)=>t<1.6f?cast.Lerp(hit-go*.6f,MathF.Pow(Math.Clamp((t-1.26f)/.34f,0,1),1.5f)):(hit-go*.6f).Lerp(new Vector3(back.X,back.Y,floor)+flat*.9f,Ease(t,1.64f,2.0f))+SZ*(1.1f*Crest(Ease(t,1.64f,2.0f)))-SZ*(1.9f*Ease(t,2.44f,2.86f));
        var ball=f.Hub("Cast head",cast);ThreeMove(ball,Way,t=>new Basis(go,9f*Math.Clamp(t-1.26f,0,.34f))*new Basis(x,-3f*Ease(t,1.64f,2.0f)),t=>t<1.14f?.001f:Ease(t,1.12f,1.2f));
        On(ThreeSpun(f,"Head core",cast,go,[(0,-.72f),(.3f,-.66f),(.36f,-.3f),(.5f,0),(.4f,.4f),(.16f,.74f),(0,.92f)],10,ThreeForgeHot,Surface.Mint),ball).Natural=true;
        var p1=go.Cross(SZ).Normalized();var p2=go.Cross(p1);for(int i=0;i<6;i++){float a=i*MathF.Tau/6;var o=p1*MathF.Cos(a)+p2*MathF.Sin(a);On(ThreeSlab(f,"Flange",cast+o*.4f,go,o,[new(-.62f,0),new(-.4f,.46f),new(.1f,.56f),new(.62f,.12f),new(.6f,-.05f),new(-.6f,-.05f)],.15f,i%2==0?ThreeForgeIron:ThreeForgeLit,Surface.Mint,.04f),ball).Natural=true;}
        HcWake(f,"Counter streak",u=>Way(1.26f+.34f*u),1.26f,.34f,14,.6f,ThreeForgeLit,ThreeForgeHot);
        HcBurst(c,HcWorld(foe),1.6f,4f,3);Slivers(f,hit,-go+SZ*.6f,1.9f,12,ThreeForgeLit,1.61f,.14f);
        if(s.Miss){
            // The study's killing case: the foe falls and the hot head rises off the ground as a new plate.
            ThreeFell(c,foe,1.66f);var home=HcCrown(c,id)+SZ*1.7f+cam*.4f;var lie=Way(2.2f);var pl=ThreeForgePlate(f,lie,x,cam);var lob=HcLob(lie,home,1.6f);
            ThreeMove(pl,t=>lob(Math.Clamp((t-2.1f)/.46f,0,1)).Lerp(HcFoot(c,id)-flat*1.1f-SZ*1.8f,MathF.Pow(Ease(t,2.72f,3.02f),1.4f)),t=>new Basis(SZ,6.28f*(1-Ease(t,2.1f,2.56f))),t=>t<2.08f?.001f:Ease(t,2.08f,2.2f));Brief(f.Light("New plate",home,2.2f,ThreeForgeLit,Surface.Starburst,.9f),2.56f,.24f);
        }
        return 1.24f;
    }
}
