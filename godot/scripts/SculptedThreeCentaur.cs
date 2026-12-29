using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Centaur Windcaller. Things that carry a pace: harness, measure, vane, wheel and baton. The five book casts
// trade the bars of two allies, and each trade is made by a different mechanism in full view.
public partial class Valley
{
    static readonly Color ThreePlainsGold=new("ffc65a"),ThreePlainsHide=new("a8603c"),ThreePlainsRed=new("f0653f"),ThreePlainsTeal=new("36c9b4"),ThreePlainsSky=new("9fe4ff"),ThreePlainsWood=new("c58a50");

    static void ThreeCastsCentaur(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Centaur Windcaller:1:Wind Dart"]=((v,c)=>v.ThreeSailDart(c),.08f,CastMode.Stand);
        t["catalog:Centaur Windcaller:2:Running Song"]=((v,c)=>v.ThreeHarnessBells(c),.03f,CastMode.Stand);
        t["catalog:Centaur Windcaller:2:Long Step"]=((v,c)=>v.ThreeStridingDividers(c),.04f,CastMode.Stand);
        t["book:Arukh"]=((v,c)=>v.ThreeWindsocks(c),.03f,CastMode.Stand);
        t["book:Mereh"]=((v,c)=>v.ThreeWaterwheel(c),.05f,CastMode.Stand);
        t["book:Kharu"]=((v,c)=>v.ThreeRelayBaton(c),.04f,CastMode.Stand);
        t["book:Asha"]=((v,c)=>v.ThreeWattleFence(c),.04f,CastMode.Stand);
        t["book:Dorn"]=((v,c)=>v.ThreeCleanBroom(c),.03f,CastMode.Stand);
    }
    void ThreeSlowShield(Sculpt f,Casting c,int who,float at,float end,float part=.27f){Brief(f.Floor("Shielded",HcFoot(c,who)+SZ*.06f,2.8f,ThreePale,Surface.Wave,.8f),at,.4f,.3f);}
    // The two allies in the trade. With nobody to trade with both are the caster.
    (int Donor,int Taker,bool Alone) ThreeTraders(Casting c)=>c.Marks.Length>1?(c.Marks[0],c.Marks[1],false):(c.Marks[0],c.Marks[0],true);

    // ── Wind Dart · the sail-finned dart ─────────────────────────────────────
    float ThreeSailDart(Casting c)
    {
        c.Beats(.34f,.46f,.86f,1.8f);
        var f=DrillFloor(c,1.8f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var from=HcCrown(c,c.Who.Id)+SZ*.7f+W(K9Dir(c))*1.5f;var hit=HcChest(c,m)+cam*.2f;var dir=(hit-from).Normalized();var up=(SZ-dir*SZ.Dot(dir)).Normalized();var side=dir.Cross(up);
        // It goes clean through and sticks in the turf behind.
        var land=HcFoot(c,m)+dir*2.1f+x*.5f;land.Z=HcFoot(c,m).Z+.5f;
        Vector3 Way(float t)=>t<.46f?from-dir*(.7f*Ease(t,.3f,.46f)):t<.72f?(from-dir*.7f).Lerp(hit,(t-.46f)/.26f):hit.Lerp(land,Ease(t,.72f,.84f))-SZ*(2.2f*Ease(t,1.36f,1.72f));
        var hub=f.Hub("Sail dart",from);ThreeMove(hub,Way,t=>new Basis(dir,t<.84f?16*t:16*.84f+.12f*MathF.Sin((t-.84f)*50)*MathF.Exp(-(t-.84f)*8))*new Basis(side,.35f*Ease(t,.74f,.84f)),t=>Ease(t,.03f,.28f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Glass point",from,dir,[(0,-.1f),(.2f,.0f),(.24f,.22f),(.12f,.8f),(0,1.5f)],8,ThreePlainsSky,Surface.Mint));
        P(ThreeSpun(f,"Gold collar",from-dir*.12f,dir,[(0,-.16f),(.26f,-.12f),(.3f,.02f),(.24f,.14f),(0,.16f)],10,ThreePlainsGold,Surface.Mint));
        P(ThreeSpun(f,"Dart shaft",from-dir*1.7f,dir,[(0,0),(.09f,.02f),(.12f,1.0f),(.09f,1.6f),(0,1.62f)],9,ThreePlainsHide,Surface.Mint));
        for(int i=0;i<3;i++){float a=i*MathF.Tau/3;var o=up*MathF.Cos(a)+side*MathF.Sin(a);
            P(ThreeSlab(f,"Sail fin",from-dir*1.0f+o*.1f,-dir,o,[new(-.5f,0),new(-.1f,.36f),new(.5f,.92f),new(1.0f,1.02f),new(.82f,.5f),new(.84f,0)],.07f,i==0?ThreePlainsRed:ThreePlainsTeal,Surface.Mint,.02f));
            P(f.Limb("Fin rib",from-dir*.5f+o*.1f,from-dir*1.98f+o*1.1f,.07f,ThreePlainsGold,Surface.Mint));}
        // Three thin rings of pressed air are left hanging along its line; the foe wears the last one.
        for(int i=0;i<4;i++){float u=.2f+.26f*i,t0=.46f+.26f*u;bool last=i==3;var p0=last?hit:(from-dir*.7f).Lerp(hit,u);ThreeLoft(f,"Air ring",8,30,(uu,v,t)=>{float a=v*MathF.Tau,b=uu*MathF.Tau;float k=Ease(t,t0,t0+.3f);float r=.3f+(last?1.15f:.75f)*k,w=.12f*(1-k*.7f);var o=up*MathF.Cos(a)+side*MathF.Sin(a);return p0+o*(r+w*MathF.Cos(b))+dir*(w*MathF.Sin(b)-.4f*k);},ThreeMatter(new("49a9d8"),ThreePlainsSky,Colors.White,.8f,.35f,new(2,12),new(0,2),.7f),t0,t0+.46f,.02f,.2f);}
        HcBurst(c,HcWorld(m),.72f,2.6f,0);Slivers(f,hit,dir,1.6f,8,ThreePlainsSky,.73f,.12f);
        // A pinhole of daylight stays in the foe's chest, and its pace leaks out of it.
        if(!s.Miss){var hole=f.Ovoid("Pinhole",hit+cam*.4f,cam,.34f,.34f,ThreePale,Surface.Mint);hole.Natural=true;HcGrow(hole,.74f,.05f,1.7f,.1f);ThreeTube(f,"Leaking air",16,7,(u,t)=>hit+cam*(.45f+.5f*u)-x*(1.3f*u)+SZ*(.16f*MathF.Sin(9*u-14*t)*u-.6f*u*u),(u,t)=>.05f+.12f*u*(1-u)*2.4f*(1-Ease(t,1.4f,1.7f)),ThreeMatter(new("49a9d8"),ThreePlainsSky,Colors.White,.7f,.3f,new(2,6),new(0,-4),.66f,0,.6f),.8f,1.7f,.1f,.14f);}
        else ThreeShrug(f,c,m,.94f,1.72f);
        return .46f;
    }

    // ── Running Song · the harness bells ─────────────────────────────────────
    float ThreeHarnessBells(Casting c)
    {
        c.Beats(.56f,.74f,1.2f,2.46f);
        var f=DrillFloor(c,2.46f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.4f;
        // One long hide strap with nine round bells behind the party. A crack runs along it from the caster's end and every bell jumps in turn.
        Vector3 Strap(float u,float t){float w=Math.Clamp((t-.74f)/.62f,0,1)*1.5f-.25f;float hump=MathF.Exp(-MathF.Pow((u-w)*7,2))*Ease(t,.72f,.8f);var p=mid-flat*1.6f+along*((u*2-1)*half)+SZ*(2.2f-.8f*4*u*(1-u)+1.5f*hump);
            return p-SZ*(5f*(1-Ease(t,.03f+.12f*u,.42f+.12f*u))+5.4f*MathF.Pow(Ease(t,1.92f+.12f*u,2.32f+.12f*u),1.5f));}
        ThreeLoft(f,"Hide strap",4,60,(u,v,t)=>{var p=Strap(v,t);var way=(Strap(Math.Min(1,v+.01f),t)-Strap(Math.Max(0,v-.01f),t)).Normalized();var n=way.Cross(flat).Normalized();return p+n*((u-.5f)*.44f)+flat*(.05f*MathF.Cos((u-.5f)*3));},ThreeMatter(new("6d3620"),ThreePlainsHide,new("ffb27a"),1,.14f,new(4,40),Vector2.Zero,.86f,0,0,0,0,.4f),.03f,2.44f,0,0);
        for(int i=0;i<9;i++){
            float u=(i+.5f)/9,ring=.74f+.62f*((u+.25f)/1.5f);int k=i;var home=mid;var bell=f.Hub("Harness bell",home);
            ThreeMove(bell,t=>Strap(u,t)-SZ*.46f+flat*.14f,t=>new Basis(along,.9f*MathF.Sin((t-ring)*24)*MathF.Exp(-Math.Max(0,t-ring)*4)*(t>ring?1:0))*new Basis(flat,.7f*MathF.Sin((t-ring)*19+k)*MathF.Exp(-Math.Max(0,t-ring)*4)*(t>ring?1:0)));
            float r=.36f+.05f*(k%3);
            On(ThreeSpun(f,"Bell shell",home,SZ,[(0,-r),(r*.7f,-r*.74f),(r,-r*.1f),(r*1.1f,0),(r,r*.1f),(r*.72f,r*.72f),(r*.2f,r),(0,r*1.02f)],14,ThreePlainsGold,Surface.Mint),bell).Natural=true;
            On(ThreeSlab(f,"Bell mouth",home+flat*(r*.94f)-SZ*(r*.3f),along,SZ,[new(-r*.6f,.05f),new(r*.6f,.05f),new(r*.6f,-.05f),new(-r*.6f,-.05f)],.1f,new Color("6a3d2a"),Surface.Mint,.02f),bell).Natural=true;
            On(ThreeSpun(f,"Bell loop",home+SZ*(r+.08f),flat,[(.06f,-.05f),(.16f,-.05f),(.16f,.05f),(.06f,.05f),(.06f,-.05f)],10,ThreePlainsTeal,Surface.Mint),bell).Natural=true;
            Brief(f.Light("Bell rings",Strap(u,ring)-SZ*.2f+flat*.5f,1.5f,ThreePlainsGold,Surface.Starburst,.9f),ring,.18f);
        }
        // Each ally is passed by the crest in its turn, and its bar runs on.
        for(int i=0;i<order.Length;i++){int m=order[i];float at=1.05f+.08f*i;var foot=HcFoot(c,m)+SZ*.08f;Brief(f.Floor("Beat of the song",foot,3f,ThreePlainsTeal,Surface.Wave,.85f),at,.42f,.3f);
            HcWake(f,"Song goes on",u=>foot+flat*(1.0f)+W(K9Dir(c))*(-1f+3.4f*u)+SZ*(.5f+.5f*MathF.Abs(MathF.Sin(u*9))),at,.4f,12,.34f,ThreePlainsGold,ThreePlainsTeal);
            }
        return .74f;
    }

    // ── Long Step · the striding dividers ────────────────────────────────────
    float ThreeStridingDividers(Casting c)
    {
        c.Beats(.56f,.74f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);
        // A pair of gold dividers walks along the line in long arcs, one point at a time, and pricks a mark behind each ally.
        var pts=order.Select(m=>HcFoot(c,m)-flat*1.15f).ToList();var first=pts[0]-(pts[1]-pts[0]);pts.Insert(0,first);float[] land=[.44f,.74f,1.05f,1.36f];pts.Add(pts[^1]+(pts[^1]-pts[^2]));float leg=3.7f;
        // Foot a stands on even marks, foot b on odd ones. While one swings the other is planted.
        Vector3 Foot(int which,float t){
            int k=-1;for(int i=0;i<land.Length;i++)if(t>=land[i])k=i;
            int stand=k;if(k<0)return pts[which==0?0:1]+SZ*(5.4f*(1-Ease(t,.03f,.44f)))+(which==1?SZ*.8f:Vector3.Zero);
            bool planted=(stand%2)==which;if(planted||k>=land.Length-1&&false)return pts[stand];
            int prev=Math.Max(0,stand-1),next=Math.Min(pts.Count-1,stand+1);float t0=land[stand],t1=stand+1<land.Length?land[stand+1]:1.68f;float u=Ease(t,t0+.03f,t1);return pts[prev==stand?1:prev].Lerp(pts[next],stand==0?1:u)+SZ*((stand==0?.8f*(1-u):0)+1.1f*4*u*(1-u)*.6f);}
        float Gone(float t)=>MathF.Pow(Ease(t,1.84f,2.34f),1.5f);
        Vector3 At(int w,float t)=>Foot(w,Math.Min(t,1.68f))-SZ*(5.6f*Gone(t));
        Vector3 Hinge(float t){var a=At(0,t);var b=At(1,t);var m=(a+b)*.5f;float d=a.DistanceTo(b)*.5f;return m+SZ*MathF.Sqrt(MathF.Max(.3f,leg*leg-d*d));}
        for(int i=0;i<2;i++){int w=i;var tone=i==0?ThreePlainsGold:new Color("ffe09a");
            var hub=f.Hub("Divider leg",mid);ThreeMove(hub,t=>At(w,t),t=>HcTurnTo(SZ,(Hinge(t)-At(w,t)).Normalized()));
            On(ThreeSpun(f,"Steel point",mid,SZ,[(0,0),(.07f,.3f),(.12f,.66f),(0,.66f)],8,ThreePlainsSky,Surface.Mint),hub).Natural=true;
            On(ThreeSpun(f,"Leg",mid+SZ*.62f,SZ,[(0,0),(.13f,0),(.2f,.12f),(.13f,.3f),(.17f,1.4f),(.26f,2.2f),(.18f,2.4f),(.2f,3.0f),(0,3.05f)],9,tone,Surface.Mint),hub).Natural=true;
            On(ThreeSpun(f,"Leg band",mid+SZ*1.5f,SZ,[(.14f,-.12f),(.25f,-.08f),(.25f,.08f),(.14f,.12f)],10,ThreePlainsTeal,Surface.Mint),hub).Natural=true;}
        var top=f.Hub("Divider hinge",mid);ThreeMove(top,Hinge,t=>new Basis(flat,.3f*MathF.Sin(t*9)*(t>.44f&&t<1.7f?1:0)));
        On(ThreeSpun(f,"Hinge disc",mid-flat*.2f,flat,[(0,0),(.44f,0),(.5f,.08f),(.5f,.32f),(.44f,.4f),(0,.4f)],18,ThreePlainsGold,Surface.Mint),top).Natural=true;On(f.Ovoid("Hinge stone",mid+flat*.24f,flat,.42f,.26f,ThreePlainsRed,Surface.Mint),top).Natural=true;
        On(ThreeSpun(f,"Hand loop",mid+SZ*.82f,flat,[(.24f,-.1f),(.4f,-.08f),(.4f,.08f),(.24f,.1f),(.24f,-.1f)],16,ThreePlainsGold,Surface.Mint),top).Natural=true;
        // The arc scribed by each stride stays on the ground as a bright rope of light.
        for(int i=0;i<3;i++){float t0=land[i],t1=land[i+1];var a=pts[i];var b=pts[i+1];ThreeTube(f,"Scribed arc",22,6,(u,t)=>{float q=u*Ease(t,t0,t1);return a.Lerp(b,q)+flat*(-1.0f*MathF.Sin(q*MathF.PI))+SZ*.12f;},(u,t)=>.09f,ThreeMatter(new("1d8f86"),ThreePlainsTeal,Colors.White,1,.7f,new(2,10),new(0,-2),.76f),t0,2.3f,0,.2f);}
        for(int i=0;i<order.Length;i++){int m=order[i];float at=land[i+1];Brief(f.Floor("Pricked mark",pts[i+1]+SZ*.08f,2.4f,ThreePlainsGold,Surface.Wave,.85f),at,.36f,.3f);Brief(f.Light("Point down",pts[i+1]+SZ*.3f+flat*.2f,1.5f,ThreePale,Surface.Starburst,.9f),at,.16f);
            }
        return .74f;
    }

    // ── Arukh · the crossed windsocks ────────────────────────────────────────
    float ThreeWindsocks(Casting c)
    {
        c.Beats(.86f,1.2f,1.74f,3.08f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (donor,taker,alone)=ThreeTraders(c);
        var a=HcFoot(c,donor)-flat*1.5f;var b=alone?a:HcFoot(c,taker)-flat*1.5f;var toward=alone?SZ.Cross(cam).Normalized():(b-a).Normalized();
        // A sock on a pole stands behind each of the two. At first the full one points away and the other hangs limp; then the wind turns.
        for(int i=0;i<(alone?1:2);i++){
            int k=i;var foot=i==0?a:b;var tone=i==0?ThreePlainsRed:ThreePlainsTeal;var aim=i==0?toward:-toward;float high=i==0?3.7f:3.3f;var who=i==0?donor:taker;
            Vector3 Post(float t)=>-SZ*(5f*(1-Ease(t,.03f+.06f*k,.5f+.06f*k))+5.6f*MathF.Pow(Ease(t,2.56f,3.02f),1.4f));
            var post=f.Hub("Windsock pole",foot);ThreeMove(post,t=>foot+Post(t));Piece P(Piece p){On(p,post).Natural=true;return p;}
            P(ThreeSpun(f,"Pole",foot,SZ,[(0,0),(.34f,0),(.26f,.16f),(.1f,.3f),(.08f,high),(.2f,high+.06f),(.2f,high+.2f),(0,high+.42f)],9,ThreePlainsWood,Surface.Mint));P(f.Ovoid("Pole ball",foot+SZ*(high+.5f),SZ,.36f,.36f,ThreePlainsGold,Surface.Mint));
            // Full = how hard the wind fills it. The two swap that too.
            float Full(float t)=>k==0?Mathf.Lerp(.95f,.22f,Ease(t,1.5f,1.9f)):Mathf.Lerp(.2f,.95f,Ease(t,1.4f,1.7f));
            var flow0=k==0?-toward:-toward;Vector3 Way(float t){float turn=Ease(t,1.02f,1.5f);return flow0.Rotated(SZ,(k==0?1:-1)*MathF.PI*turn);}
            Vector3 Line(float u,float t){float full=Full(t);var w=Way(t);float drop=(1-full);float ang=drop*1.45f*MathF.Sqrt(u);return foot+SZ*high+Post(t)+w*(.2f+2.5f*u*MathF.Cos(ang))-SZ*(2.4f*u*MathF.Sin(ang))+SZ*(.14f*MathF.Sin(u*8-t*15)*u*full);}
            ThreeLoft(f,"Windsock",16,30,(u,v,t)=>{var p=Line(v,t);var way=(Line(Math.Min(1,v+.02f),t)-Line(Math.Max(0,v-.02f),t)).Normalized();var n=way.Cross(cam).Normalized();var o=way.Cross(n);float r=(.52f-.26f*v)*(.34f+.66f*Full(t))*(1+.05f*MathF.Sin(v*22-t*18));float g=u*MathF.Tau;return p+(n*MathF.Cos(g)+o*MathF.Sin(g))*r;},ThreeMatter(tone.Darkened(.35f),tone,ThreePale,1,.16f,new(1,5),Vector2.Zero,.52f,0,0,0,0,.2f),.05f,3.04f,0,0);
            var hoop=f.Hub("Sock hoop",foot);ThreeMove(hoop,t=>Line(.02f,t),t=>HcTurnTo(SZ,Way(t)));On(ThreeSpun(f,"Mouth ring",foot,SZ,[(.44f,-.08f),(.58f,-.06f),(.58f,.08f),(.44f,.08f),(.44f,-.08f)],16,ThreePlainsGold,Surface.Mint),hoop).Natural=true;
            // The bar itself is blown out of one and into the other as a string of bright beads.
            if(!alone)for(int j=0;j<7;j++){float go=1.24f+.045f*j;var from=HcCrown(c,who)+SZ*.4f;var to=HcCrown(c,k==0?taker:donor)+SZ*.4f;var lob=HcLob(from,to,k==0?2.5f:1.3f);var bead=f.Hub("Blown pace",from);if(k==1&&j>2)continue;ThreeMove(bead,t=>lob(Math.Clamp((t-go)/.36f,0,1)),null,t=>t<go||t>go+.36f?.001f:1);On(f.Ovoid("Pace bead",from,SZ,.32f,.32f,k==0?ThreePlainsRed.Lightened(.3f):ThreePlainsTeal.Lightened(.3f),Surface.Mint),bead).Natural=true;}
        }
        if(!alone){Brief(f.Light("Winds cross",(a+b)*.5f+SZ*3.2f+cam*.5f,2.8f,ThreePale,Surface.Starburst,.9f),1.6f,.22f);}
        ThreeSlowShield(f,c,alone?donor:s.Pick,1.74f,3.02f);
        return 1.2f;
    }

    // ── Mereh · the waterwheel ───────────────────────────────────────────────
    float ThreeWaterwheel(Casting c)
    {
        c.Beats(.86f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (donor,taker,alone)=ThreeTraders(c);
        var a=HcFoot(c,donor);var b=alone?a+SZ.Cross(cam).Normalized()*2f:HcFoot(c,taker);var along=(b-a).Normalized();var foot=(a+b)*.5f-flat*1.8f;float r=1.75f;var axle=foot+SZ*2.0f;
        Vector3 Post(float t)=>-SZ*(5.2f*(1-Ease(t,.03f,.54f))+5.6f*MathF.Pow(Ease(t,2.58f,3.04f),1.4f));float Turn(float t)=>-MathF.Tau*(.9f*Ease(t,.8f,1.9f)+.05f*Math.Max(0,t-1.5f));
        var frame=f.Hub("Wheel frame",foot);ThreeMove(frame,t=>foot+Post(t));foreach(float e in new[]{-1f,1f}){On(f.Limb("Frame leg",foot+along*(1.0f*e)+flat*.62f,axle+flat*.62f,.22f,ThreePlainsHide,Surface.Mint),frame).Natural=true;On(f.Limb("Rear leg",foot+along*(1.0f*e)-flat*.62f,axle-flat*.62f,.22f,ThreePlainsHide,Surface.Mint),frame).Natural=true;}
        On(f.Limb("Axle",axle-flat*.8f,axle+flat*.8f,.26f,ThreePlainsGold,Surface.Mint),frame).Natural=true;On(f.Ovoid("Axle boss",axle+flat*.82f,flat,.56f,.36f,ThreePlainsTeal,Surface.Mint),frame).Natural=true;
        var wheel=f.Hub("Waterwheel",axle);ThreeMove(wheel,t=>axle+Post(t),t=>new Basis(flat,Turn(t)));Piece P(Piece p){On(p,wheel).Natural=true;return p;}
        foreach(float e in new[]{-.42f,.42f})P(ThreeSpun(f,"Wheel rim",axle+flat*e,flat,[(r-.2f,-.08f),(r+.04f,-.08f),(r+.04f,.08f),(r-.2f,.08f),(r-.2f,-.08f)],24,ThreePlainsWood,Surface.Mint));
        for(int i=0;i<8;i++){float g=i*MathF.Tau/8;var o=along*MathF.Cos(g)+SZ*MathF.Sin(g);P(f.Limb("Spoke",axle+o*.2f+flat*.4f,axle+o*(r-.1f)+flat*.4f,.15f,ThreePlainsHide,Surface.Mint));
            // Buckets with water in them: the full ones ride over from the donor's side.
            var side=flat.Cross(o);P(ThreeSlab(f,"Bucket",axle+o*(r-.04f),o,side,[new(-.18f,-.3f),new(.36f,-.36f),new(.42f,.02f),new(.1f,.16f),new(-.18f,.1f)],.84f,i%2==0?ThreePlainsGold:ThreePlainsWood,Surface.Mint,.05f));
            P(f.Ovoid("Bucket water",axle+o*(r+.12f)-side*.06f,o,.5f,.44f,ThreePlainsSky,Surface.Mint));}
        // Water is scooped from one ally's bar on one side, and poured into the other's on the far side.
        if(!alone){var up0=HcCrown(c,donor)+SZ*.5f;var down0=HcCrown(c,taker)+SZ*.5f;
            void Pour(string name,Vector3 p,Vector3 q,float t0,float t1,float w){var lob=HcLob(p,q,.8f);ThreeTube(f,name,18,8,(u,t)=>lob(u)+SZ*(.05f*MathF.Sin(12*u-18*t)),(u,t)=>{float h=Ease(t,t0,t0+.24f),l=Ease(t,t1-.24f,t1);return u>h||u<l?.004f:w;},ThreeMatter(new("1f7fc0"),ThreePlainsSky,Colors.White,.92f,.3f,new(2,6),new(0,-4),.6f),t0,t1,0,0);}
            Pour("Bar drawn up",up0,axle-along*r+SZ*.3f,.9f,1.5f,.19f);Pour("Bar poured",axle+along*r+SZ*.3f,down0,1.3f,1.96f,.19f);Pour("Small return",axle+along*r*.6f-SZ*.7f,up0,1.42f,1.9f,.09f);}
        ThreeSlowShield(f,c,alone?donor:s.Pick,1.74f,3.04f);
        // What runs off the wheel is let go over the foes: a low wave if enough changed hands, one jet if it did not.
        if(!alone){
            var struck=s.Off?new[]{s.Foes[0]}:s.Foes;
            foreach(int m in struck){var p=axle+along*.2f-SZ*1.3f;var q=HcFoot(c,m)+SZ*.3f;var way=(q-p);var acr=SZ.Cross(way).Normalized();float wide=s.Off?.5f:1.15f;int mm=m;
                ThreeLoft(f,"Headwater",12,26,(u,v,t)=>{float h=Ease(t,1.62f,2.06f),l=Ease(t,1.96f,2.5f);float qv=Mathf.Lerp(l,h,v);var g=p+way*qv;g.Z=Mathf.Lerp(p.Z,q.Z,MathF.Min(1,qv*2.2f));float crest=MathF.Exp(-MathF.Pow((v-.88f)*6,2));return g+acr*((u-.5f)*2*wide*(.5f+.5f*qv))+SZ*((.16f+1.0f*crest*(1-l))*MathF.Sin(u*MathF.PI)-.1f);},ThreeMatter(new("17679e"),ThreePlainsTeal,Colors.White,.93f,.25f,new(4,7),new(0,-3),.6f,.4f,.5f),1.6f,2.56f,.05f,.1f);
                Brief(f.Light("Water breaks",HcChest(c,mm)+cam*.4f,2.4f,ThreePlainsSky,Surface.Starburst,.9f),2.06f,.2f);ThreeFlinch(c,mm,2.06f,.04f);}
        }
        return 1.2f;
    }

    // ── Kharu · the relay baton ──────────────────────────────────────────────
    float ThreeRelayBaton(Casting c)
    {
        c.Beats(.86f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (donor,taker,alone)=ThreeTraders(c);
        var a=HcCrown(c,donor)+SZ*1.2f+cam*.3f;var b=alone?a+SZ*.4f:HcCrown(c,taker)+SZ*1.2f+cam*.3f;
        // The long red one is the donor's lead, the short teal one is all the other had. They are swapped hand to hand in mid air.
        for(int i=0;i<(alone?1:2);i++){
            int k=i;var from=i==0?a:b;var to=alone?a:i==0?b:a;float len=i==0?2.5f:1.25f;var tone=i==0?ThreePlainsRed:ThreePlainsTeal;var lob=HcLob(from,to,i==0?1.9f:-.5f);
            Vector3 Way(float t)=>t<1.2f?from+SZ*(4f*(1-Ease(t,.04f+.06f*k,.5f+.06f*k)))+SZ*(.1f*MathF.Sin(t*6+k)):lob(Ease(t,1.2f,1.6f))-SZ*(5.4f*MathF.Pow(Ease(t,2.46f,3.0f),1.6f));
            var hub=f.Hub("Relay baton",from);ThreeMove(hub,Way,t=>new Basis(cam,-(alone?1:2)*MathF.PI*2*Ease(t,1.2f,1.6f)*(k==0?1:-1)+.3f*(1-Ease(t,.7f,1.1f))-.9f*Ease(t,2.46f,3.0f)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
            P(ThreeSpun(f,"Baton body",from-x*(len*.5f),x,[(0,0),(.22f,0),(.28f,.08f),(.28f,len-.08f),(.22f,len),(0,len)],12,tone,Surface.Mint));
            int bands=i==0?5:3;for(int j=0;j<bands;j++){float p=len*((j+.5f)/bands-.5f);P(ThreeSpun(f,"Gold band",from+x*p,x,[(.27f,-.09f),(.35f,-.06f),(.35f,.06f),(.27f,.09f)],12,ThreePlainsGold,Surface.Mint));}
            foreach(float e in new[]{-1f,1f}){P(f.Ovoid("End stone",from+x*(len*.52f*e),x,.42f,.4f,ThreePlainsSky,Surface.Mint));P(ThreeSlab(f,"Baton wing",from+x*(len*.4f*e)+SZ*.24f,(SZ-x*(e*.7f)).Normalized(),x,[new(0,-.16f),new(.5f,-.2f),new(.85f,.0f),new(.4f,.1f),new(0,.14f)],.09f,ThreePale,Surface.Mint,.03f));}
            if(!alone)HcWake(f,"Handing over",u=>lob(u),1.2f,.4f,16,k==0?.6f:.36f,tone,ThreePlainsGold);
            // Runners' feet: a track of quick hoof stamps leads from one ally to the other under the longer baton.
            if(!alone&&k==0)for(int j=0;j<6;j++){var g=HcFoot(c,donor).Lerp(HcFoot(c,taker),(j+.5f)/6)-flat*(1.0f+.3f*(j%2))+SZ*.08f;Brief(f.Floor("Running step",g,1.0f,ThreePlainsGold,Surface.Wave,.85f),1.2f+.06f*j,.4f,.3f);}
        }
        Brief(f.Light("Caught",(alone?a:b)+cam*.4f,2.6f,ThreePale,Surface.Starburst,.9f),1.6f,.22f);
        if(!alone){Brief(f.Light("Caught",a+cam*.4f,2f,ThreePale,Surface.Starburst,.9f),1.6f,.22f);}
        ThreeSlowShield(f,c,alone?donor:s.Pick,1.76f,3.02f);
        return 1.2f;
    }

    // ── Asha · the wattle fence ──────────────────────────────────────────────
    float ThreeWattleFence(Casting c)
    {
        c.Beats(.86f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (donor,taker,alone)=ThreeTraders(c);
        var a=HcFoot(c,donor)-flat*1.5f;var b=alone?a+SZ.Cross(cam).Normalized()*.8f:HcFoot(c,taker)-flat*1.5f;var along=(b-a).Normalized();float wide=1.75f,tall=2.95f;
        // It comes up behind the faster runner, slides over on two runners to the other and back, and stays with the one who gave.
        Vector3 Way(float t)=>a.Lerp(b,Ease(t,1.02f,1.42f)*(1-(alone?1:1)*Ease(t,1.62f,2.0f)))-SZ*(3.6f*(1-Ease(t,.04f,.5f))+3.9f*MathF.Pow(Ease(t,2.62f,3.06f),1.4f));
        float Tilt(float t)=>.12f*(Ease(t,1.02f,1.14f)-2*Ease(t,1.38f,1.7f)+Ease(t,1.92f,2.06f));
        var hub=f.Hub("Wattle fence",a);ThreeMove(hub,Way,t=>new Basis(flat,Tilt(t)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        for(int i=0;i<5;i++)P(f.Limb("Stake",a+along*(wide*(i-2)*.5f)+SZ*.1f,a+along*(wide*(i-2)*.5f)+SZ*(tall+.18f*(i%2)),.17f,ThreePlainsHide,Surface.Mint));
        // Nine withies woven in front of one stake and behind the next.
        for(int j=0;j<8;j++){int row=j;float z=.42f+.32f*j;var tone=(j%3)switch{0=>ThreePlainsGold,1=>ThreePlainsWood,_=>new Color("e6b070")};
            // Each is one long bent rod, so it sways and tilts with the panel.
            ThreeTube(f,"Withy",34,8,(u,t)=>{var o=along*((u*2-1)*wide*1.14f)+flat*(.2f*MathF.Cos(u*MathF.PI*4+(row%2)*MathF.PI))+SZ*(z+.03f*MathF.Sin(u*9+row));return Way(t)+new Basis(flat,Tilt(t))*o;},(u,t)=>.15f-.05f*MathF.Abs(u*2-1),ThreeMatter(tone.Darkened(.45f),tone,ThreePale,1,.12f,new(3,12),Vector2.Zero,.9f,0,0,0,0,.35f),.03f,3.08f,0,0);}
        foreach(float e in new[]{-1f,1f}){P(ThreeSlab(f,"Runner",a+along*(wide*.8f*e)+SZ*.1f,flat,SZ,[new(-.9f,-.06f),new(.7f,-.06f),new(1.0f,.2f),new(.9f,.3f),new(.66f,.1f),new(-.9f,.1f)],.16f,ThreePlainsTeal,Surface.Mint,.04f));P(f.Ovoid("Sun knot",a+along*(wide*.5f*e)+SZ*2.0f+flat*.3f,flat,.6f,.3f,ThreePale,Surface.Mint));}
        // Wind that would have reached them piles up on its far side and goes over the top.
        for(int i=0;i<4;i++){int k=i;float z=.7f+.6f*i;ThreeTube(f,"Turned wind",22,6,(u,t)=>{var p=Way(t)+along*((k-1.5f)*.6f);float g=u*3.4f-2.6f;return p+flat*g*(1f)+SZ*(z+(g>-.6f?1.6f*Ease(g,-.6f,.8f)*(1.4f-.25f*k):0)+.05f*MathF.Sin(g*6-t*14));},(u,t)=>{float h=Math.Clamp((t-1.5f-.06f*k)/.4f,0,1),l=Math.Clamp((t-1.8f-.06f*k)/.5f,0,1);return u>h||u<l?.003f:.12f;},ThreeMatter(new("4fb6dd"),ThreePlainsSky,Colors.White,.85f,.4f,new(2,8),new(0,-5),.7f),1.48f,2.56f,0,0);}
        HcWake(f,"Fence slides",u=>a.Lerp(b,u)+SZ*.2f,1.02f,.4f,14,.4f,ThreePlainsGold,ThreePlainsWood);
        if(!alone){
            if(s.Pick!=donor)ThreeSlowShield(f,c,s.Pick,1.76f,3.04f);Brief(f.Floor("Sheltered",HcFoot(c,donor)+SZ*.06f,3f,ThreePlainsGold,Surface.Wave,.8f),2.02f,.4f,.3f);}
        else ThreeSlowShield(f,c,donor,1.76f,3.04f);
        return 1.2f;
    }

    // ── Dorn · the clean broom ───────────────────────────────────────────────
    float ThreeCleanBroom(Casting c)
    {
        c.Beats(.8f,1.0f,1.74f,3.08f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (donor,taker,alone)=ThreeTraders(c);
        var a=HcFoot(c,donor)+flat*1.2f;var b=alone?a+x*1.8f:HcFoot(c,taker)+flat*1.2f;var along=(b-a).Normalized();
        // Muddy hoof marks lie before both. A broom sweeps once each way, and the haste goes over with the dust.
        var start=a-along*1.4f;var stop=b+along*1.4f;
        Vector3 Head(float t){float go=Ease(t,.72f,1.3f),back=Ease(t,1.36f,1.72f);return start.Lerp(stop,go*(1-.62f*back))+SZ*(.3f+4.6f*(1-Ease(t,.03f,.5f))+.55f*Crest(Ease(t,1.24f,1.44f)))+flat*(.3f*MathF.Sin(go*9))+(SZ*11f+along*1.5f)*MathF.Pow(Ease(t,2.02f,2.7f),1.6f);}
        float Lean(float t)=>.55f*Ease(t,.6f,.8f)-1.1f*Ease(t,1.28f,1.42f)+.55f*Ease(t,1.72f,1.9f);
        var hub=f.Hub("Broom",start);ThreeMove(hub,Head,t=>new Basis(flat,Lean(t)*(along.Dot(x)>0?1:-1))*new Basis(SZ,.12f*MathF.Sin(t*17)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Broomstick",start+SZ*.9f,SZ,[(0,0),(.14f,0),(.12f,1.4f),(.16f,1.6f),(.12f,1.8f),(.11f,3.1f),(.2f,3.2f),(0,3.4f)],10,ThreePlainsWood,Surface.Mint));P(f.Ovoid("Stick stone",start+SZ*4.3f,SZ,.4f,.44f,ThreePlainsTeal,Surface.Mint));
        for(int ring=0;ring<2;ring++)for(int i=0;i<10;i++){float g=i*MathF.Tau/10+.3f*ring;var o=along*MathF.Cos(g)*(ring==0?1:.55f)+flat*MathF.Sin(g)*(ring==0?.62f:.34f);P(ThreeSpun(f,"Straw",start+SZ*1.1f+o*.2f,(-SZ+o*.62f).Normalized(),[(0,0),(.12f,.05f),(.17f,.7f),(.13f,1.12f),(0,1.36f)],6,(i+ring)%2==0?ThreePlainsGold:new Color("e8a548"),Surface.Mint));}
        foreach(float z in new[]{.98f,.78f})P(ThreeSpun(f,"Red binding",start+SZ*z,SZ,[(.2f,-.08f),(.38f,-.06f),(.38f,.06f),(.2f,.08f)],12,ThreePlainsRed,Surface.Mint));
        // Dust and mud run ahead of the straw as small solid clods.
        for(int i=0;i<14;i++){float u=(i+.5f)/14;int k=i;var p0=start.Lerp(stop,.12f+.76f*u)+flat*(.5f*MathF.Sin(i*2.4f))+SZ*.12f;float hit=.72f+.58f*(.08f+.8f*u);var clod=f.Hub("Mud clod",p0);var o=along*(1.1f+.5f*(k%3))+flat*(.4f*MathF.Cos(k*1.7f));
            ThreeMove(clod,t=>{float g=Math.Clamp((t-hit)/.5f,0,1);return p0-SZ*(.4f*(1-Ease(t,.1f,.4f)))+o*g+SZ*(3.2f*g*(1-g)-1.0f*Ease(t,hit+.5f,hit+.74f));},t=>new Basis(flat,7*Math.Max(0,t-hit)));On(f.Ovoid("Clod",p0,flat,.4f+.1f*(k%3),.26f,k%2==0?new Color("7a4a34"):new Color("94603e"),Surface.Mint),clod).Natural=true;}
        void Clean(int who,string sign,float at){ThreeLifted(f,c,who,sign,at);Brief(f.Floor("Clean ground",HcFoot(c,who)+SZ*.06f,2.9f,ThreePlainsTeal,Surface.Wave,.85f),at,.4f,.3f);}
        if(!alone){
            // Hard control goes first, then the lesser trouble on the other, and only then the trade.
            Clean(donor,"stun",.9f);Clean(taker,"slow",1.2f);
            foreach(var (p,q,w,h) in new[]{(donor,taker,.2f,1.5f),(taker,donor,.1f,.7f)}){var from=HcCrown(c,p)+SZ*.4f;var to=HcCrown(c,q)+SZ*.4f;var lob=HcLob(from,to,h);float ww=w;ThreeTube(f,"Swept bar",22,7,(u,t)=>lob(u),(u,t)=>{float hh=Ease(t,1.34f,1.58f),l=Ease(t,1.5f,1.76f);return u>hh||u<l?.004f:ww;},ThreeMatter(new("2c7ab8"),ThreeCool,Colors.White,1,.6f,new(2,8),new(0,-4),.66f),1.32f,1.8f,0,0);}
            }
        else Clean(donor,"slow",.96f);
        ThreeSlowShield(f,c,alone?donor:s.Pick,1.78f,3.02f);
        return 1.0f;
    }
}
