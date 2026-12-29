using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Voidwalker. Containers made of night with a hard violet edge. The five book casts are all paid for in health
// and all hide something; the study's foe strikes the container so that what is inside can come out.
public partial class Valley
{
    static readonly Color ThreeNight=new("3a2f78"),ThreeNightEdge=new("7d5cff"),ThreeVoidLit=new("c9a6ff"),ThreeVoidHot=new("ff7ad9"),ThreeVoidGold=new("ffd277");

    static void ThreeCastsVoidwalker(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Voidwalker:1:Hollow Fist"]=((v,c)=>v.ThreeIrisShutter(c),.09f,CastMode.Stand);
        t["catalog:Voidwalker:2:Draw Fire"]=((v,c)=>v.ThreeAnglerfish(c),.07f,CastMode.Stand);
        t["catalog:Voidwalker:2:Void Veil"]=((v,c)=>v.ThreeNightLens(c),.03f,CastMode.Stand);
        t["book:Vhul"]=((v,c)=>v.ThreeSealedEnvelope(c),.06f,CastMode.Stand);
        t["book:Naruk"]=((v,c)=>v.ThreeNightOnion(c),.04f,CastMode.Stand);
        t["book:Thol"]=((v,c)=>v.ThreeLightPrism(c),.05f,CastMode.Stand);
        t["book:Kesh"]=((v,c)=>v.ThreeNightJigsaw(c),.04f,CastMode.Stand);
        t["book:Zamun"]=((v,c)=>v.ThreeWrappedToffee(c),.05f,CastMode.Stand);
    }
    // The price: a slice of the caster's own health turns red and is gone. It grows back only when the shield is broken.
    void ThreeVoidPrice(Sculpt f,Casting c,float refund,float end){int id=c.Who.Id;if(refund>0){Brief(f.Light("Price returned",HcChest(c,id)+HcCam(c)*.6f,2.2f,ThreeGood,Surface.Starburst,.9f),refund,.26f);}
        var from=HcChest(c,id)+HcCam(c)*.5f;for(int i=0;i<5;i++){float a=i*MathF.Tau/5;var o=(SZ.Cross(HcCam(c))*MathF.Cos(a)+SZ*MathF.Sin(a));var drop=f.Ovoid("Paid drop",from,SZ,.2f,.3f,ThreeBad,Surface.Mint);drop.Natural=true;drop.Path.AddRange([from,from+o*.8f+SZ*.3f,from+o*1.0f-SZ*2.2f]);HcSpan(drop,.46f,.98f,.04f);}}
    // The foe's own blow, a dark flanged bolt that stops on whatever stands before the ally.
    void ThreeFoeBolt(Sculpt f,Casting c,Vector3 to,float at)
    {
        var from=HcChest(c,ThreeStudy!.Foes[0]);var dir=(to-from).Normalized();var hub=f.Hub("Foe's bolt",from);ThreeMove(hub,t=>from.Lerp(to-dir*.4f,MathF.Pow(Math.Clamp((t-at+.26f)/.26f,0,1),1.2f)),t=>new Basis(dir,t*14),t=>t<at-.26f||t>at+.02f?.001f:1);
        On(ThreeSpun(f,"Bolt iron",from,dir,[(0,-1.0f),(.12f,-.9f),(.12f,-.1f),(.34f,-.16f),(.2f,.3f),(0,.8f)],7,new Color("8a4152"),Surface.Mint),hub).Natural=true;
        HcWake(f,"Bolt streak",u=>from.Lerp(to,u),at-.26f,.26f,12,.4f,ThreeBad,new Color("8a3a46"));Brief(f.Light("Bolt lands",to+HcCam(c)*.3f,2.4f,ThreeBad,Surface.Starburst,.9f),at,.2f);Slivers(f,to,-dir+SZ*.4f,1.5f,7,ThreeVoidLit,at,.12f);
    }

    // ── Hollow Fist · the iris shutter ───────────────────────────────────────
    float ThreeIrisShutter(Casting c)
    {
        c.Beats(.34f,.46f,.86f,1.84f);
        var f=DrillFloor(c,1.84f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var ready=HcCrown(c,c.Who.Id)+SZ*1.0f+W(K9Dir(c))*1.2f;var hit=HcChest(c,m)+cam*.62f+SZ*.1f;
        Vector3 Way(float t)=>t<.36f?ready:t<.6f?ready.Lerp(hit,Ease(t,.36f,.6f))+SZ*(.8f*Crest(Ease(t,.36f,.6f))):hit-SZ*((hit.Z-HcFoot(c,m).Z+1.6f)*MathF.Pow(Math.Clamp((t-1.16f)/.58f,0,1),1.8f))+flat*(.7f*Ease(t,1.1f,1.4f));
        float Size(float t)=>(.55f*Ease(t,.02f,.26f)+.6f*Ease(t,.38f,.6f));
        // Seven curved blades turn inside a ring. They stand wide open in flight and slam to a point on the foe.
        float Shut(float t)=>.35f*(1-Ease(t,.1f,.34f))+MathF.Pow(Math.Clamp((t-.6f)/.12f,0,1),1.6f)-.55f*Ease(t,.96f,1.16f);
        var ring=f.Hub("Iris ring",ready);ThreeMove(ring,Way,t=>new Basis(cam,2.4f*Ease(t,.36f,.72f)+1.6f*Ease(t,1.14f,1.7f))*new Basis(x,-1.1f*Ease(t,1.2f,1.7f)),Size);
        On(ThreeSpun(f,"Iris rim",ready,cam,[(1.22f,-.18f),(1.5f,-.14f),(1.58f,.04f),(1.46f,.2f),(1.24f,.2f),(1.22f,-.18f)],22,ThreeNight,Surface.Mint),ring).Natural=true;
        On(ThreeSpun(f,"Lit rim",ready+cam*.16f,cam,[(1.3f,0),(1.4f,.0f),(1.38f,.1f),(1.3f,.1f),(1.3f,0)],22,ThreeVoidLit,Surface.Mint),ring).Natural=true;
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var side=cam.Cross(o);var pin=ready+o*1.26f+cam*(.02f*i-.06f);
            var blade=On(f.Hub("Iris blade",pin),ring);blade.Animate=(p,t)=>{p.Node.Position=pin-ready;p.Node.Basis=new Basis(cam,1.02f*(1-Shut(t)));};
            On(ThreeSlab(f,"Shutter blade",pin,-o,side,[new(-.1f,-.16f),new(.3f,-.5f),new(.86f,-.46f),new(1.3f,.02f),new(.92f,.14f),new(.4f,.3f),new(-.08f,.2f)],.08f,i%2==0?ThreeNight:new Color("54409c"),Surface.Mint,.025f),blade).Natural=true;
            On(ThreeSlab(f,"Cutting edge",pin+cam*.05f,-o,side,[new(.32f,-.5f),new(.86f,-.46f),new(1.3f,.02f),new(.84f,-.36f),new(.34f,-.4f)],.05f,ThreeNightEdge,Surface.Mint,.012f),blade).Natural=true;
            On(f.Ovoid("Blade pin",pin+cam*.12f,cam,.2f,.14f,ThreeVoidGold,Surface.Mint),ring).Natural=true;
        }
        // Everything loose on the foe is dragged into the closing hole.
        for(int i=0;i<9;i++){float a=i*2.4f;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);HcWake(f,"Drawn in",u=>hit+o.Rotated(cam,1.4f*u)*(2.4f*(1-u)),.5f+.012f*i,.22f,5,.3f,ThreeVoidLit,ThreeNightEdge);}
        HcBurst(c,HcWorld(m),.72f,3.2f,1);Brief(f.Light("Iris shut",hit+cam*.3f,2.6f,ThreeVoidLit,Surface.Starburst,.9f),.72f,.2f);
        if(!s.Miss){
            // The foe's breastplate is folded into a crumpled ball and let fall.
            var ball=f.Hub("Crumpled plate",hit);var land=HcFoot(c,m)+flat*1.5f-x*1.3f+SZ*.3f;ThreeMove(ball,t=>{float u=Math.Clamp((t-.98f)/.34f,0,1);return hit.Lerp(land,u)+SZ*(1.2f*4*u*(1-u)*.5f)-SZ*(.9f*Ease(t,1.5f,1.76f));},t=>new Basis(x,-9f*Math.Clamp(t-.98f,0,.42f)),t=>t<.94f?.001f:Ease(t,.94f,1.0f));
            for(int i=0;i<7;i++){float a=i*2.4f,z=1-2*(i+.5f)/7;var o=new Vector3(MathF.Cos(a)*MathF.Sqrt(1-z*z),MathF.Sin(a)*MathF.Sqrt(1-z*z),z);var u=o.Cross(SX+SZ*.2f).Normalized();On(ThreeSlab(f,"Crumple facet",hit+o*.22f,u,o.Cross(u),[new(-.3f,-.18f),new(.24f,-.26f),new(.32f,.16f),new(-.08f,.3f)],.12f,i%3==0?LionGold:new Color("8ea2d8"),Surface.Mint,.03f),ball).Natural=true;}
        }
        if(s.Miss)ThreeShrug(f,c,m,.98f,1.74f);
        return .46f;
    }

    // ── Draw Fire · the anglerfish ───────────────────────────────────────────
    float ThreeAnglerfish(Casting c)
    {
        c.Beats(.62f,.8f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var s=ThreeStudy!;var cam=HcCam(c);var (mid,along,order)=ThreeRank(c,c.Marks);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        // A pool of night opens between the foes and the fish comes up out of it, side on, mouth to the left.
        var pool=mid+flat*.7f;ThreeLoft(f,"Night pool",4,40,(u,v,t)=>{float a=v*MathF.Tau;float r=(u*2.7f+.02f)*Ease(t,.02f,.4f)*(1-Ease(t,2.1f,2.46f))*(1+.06f*MathF.Sin(a*5+t*6));return pool+along*(MathF.Cos(a)*r*1.2f)+flat*(MathF.Sin(a)*r*.72f)+SZ*(.09f+.12f*MathF.Sin(u*9-t*9)*(1-u)*.5f);},ThreeMatter(new("160f3a"),ThreeNightEdge,ThreeVoidLit,.97f,.3f,new(5,9),new(1,0),.8f,.5f),.02f,2.48f,0,0);
        var at0=pool+SZ*1.55f;var head=-along;
        Vector3 Way(float t)=>at0-SZ*(4.4f*(1-Ease(t,.24f,.66f)))+head*(.7f*Ease(t,.84f,1.05f)-1.2f*Ease(t,1.5f,2.1f)*0)+SZ*(.12f*MathF.Sin(t*7))-SZ*(4.8f*MathF.Pow(Ease(t,1.86f,2.36f),1.4f));
        float Gape(float t)=>.24f+.66f*Ease(t,.66f,.92f)*(1-MathF.Pow(Math.Clamp((t-.95f)/.1f,0,1),1.5f))+.2f*Ease(t,1.3f,1.6f);
        var fish=f.Hub("Anglerfish",at0);ThreeMove(fish,Way,t=>new Basis(flat,.22f*Ease(t,.66f,.95f)-.3f*Ease(t,.95f,1.08f)+.7f*Ease(t,1.86f,2.3f)));var up=SZ;Piece P(Piece p,Piece? to=null){On(p,to??fish).Natural=true;return p;}
        P(ThreeSlab(f,"Fish body",at0,head,up,[new(.5f,.1f),new(.46f,.7f),new(.1f,1.1f),new(-.5f,1.12f),new(-1.2f,.72f),new(-1.9f,.24f),new(-1.9f,-.16f),new(-1.2f,-.62f),new(-.5f,-.86f),new(.0f,-.7f)],1.3f,ThreeNight,Surface.Mint,.3f));
        P(f.Ovoid("Fish cheek",at0+head*.1f+up*.35f,head,1.45f,1.5f,ThreeNight,Surface.Mint));
        P(ThreeSlab(f,"Tail fin",at0-head*1.8f,-head,up,[new(-.1f,-.2f),new(.5f,-.66f),new(1.0f,-.9f),new(.78f,0),new(1.0f,.96f),new(.5f,.7f),new(-.1f,.26f)],.13f,ThreeNightEdge,Surface.Mint,.04f));
        for(int i=0;i<5;i++)P(ThreeSlab(f,"Back spine",at0-head*(.1f+.32f*i)+up*(1.06f-.1f*i),(up-head*.5f).Normalized(),head,[new(-.1f,-.14f),new(.62f-.07f*i,0),new(-.1f,.14f)],.1f,ThreeNightEdge,Surface.Mint,.02f));
        P(ThreeSlab(f,"Side fin",at0-head*.5f+flat*.7f-up*.1f,-head,(up*.3f-flat).Normalized(),[new(0,-.2f),new(.8f,-.34f),new(.96f,.0f),new(.7f,.3f),new(0,.22f)],.1f,ThreeNightEdge,Surface.Mint,.03f));
        P(f.Ovoid("Eye",at0+head*.12f+up*.66f+flat*.6f,flat,.46f,.3f,ThreeVoidGold,Surface.Mint));P(f.Ovoid("Pupil",at0+head*.16f+up*.66f+flat*.74f,flat,.18f,.2f,new Color("1c1238"),Surface.Mint));
        // Two jaws on one hinge with long uneven teeth.
        foreach(float e in new[]{1f,-1f}){var hinge=at0+head*.2f+up*.02f;var jaw=On(f.Hub("Jaw",hinge),fish);float w=e;jaw.Animate=(p,t)=>{p.Node.Position=hinge-at0;p.Node.Basis=new Basis(head.Cross(up).Normalized(),w*Gape(t)*(w>0?.6f:1));};
            P(ThreeSlab(f,"Jaw bone",hinge+up*(.14f*e),head,up*e,[new(-.4f,.0f),new(1.0f,-.06f),new(1.34f,.12f),new(1.2f,.4f),new(.4f,.66f),new(-.4f,.6f)],1.2f,ThreeNight,Surface.Mint,.16f),jaw);
            P(ThreeSlab(f,"Lit gum",hinge+up*(.1f*e),head,up*e,[new(-.1f,-.02f),new(1.02f,-.1f),new(1.3f,.1f),new(-.1f,.12f)],1.26f,ThreeVoidHot,Surface.Mint,.04f),jaw);
            for(int i=0;i<6;i++)foreach(float side in new[]{-1f,1f}){float l=.36f+.2f*((i*3+(e>0?1:0))%3);P(ThreeSpun(f,"Tooth",hinge+head*(.2f+.2f*i)+flat*(side*(.52f-.03f*i))+up*(.08f*e),(-up*e+head*.12f).Normalized(),[(0,-.06f),(.09f,0),(0,l)],6,ThreePale,Surface.Mint),jaw);}}
        // The lure hangs before the mouth on a bent rod and flashes just before the bite.
        Vector3 Rod(float u,float t){var root=Way(t)+head*.1f+up*1.05f;return root+up*(1.15f*MathF.Sin(u*2.1f))+head*(2.0f*u*u*.9f)+along*(.0f)+flat*(.12f*MathF.Sin(t*5)*u);}
        ThreeTube(f,"Lure rod",18,7,(u,t)=>Rod(u,t),(u,t)=>.1f*(1-.5f*u),ThreeMatter(ThreeNight,ThreeNightEdge,ThreeVoidLit,1,.3f,new(2,6),Vector2.Zero,.85f),.24f,2.42f,0,0);
        var lure=f.Hub("Lure",at0);ThreeMove(lure,t=>Rod(1,t),null,t=>(t<.24f||t>2.4f?.001f:1)*(1+.35f*Crest(Math.Clamp((t-.7f)/.3f,0,1))));P(f.Ovoid("Lure light",at0-up*.24f,up,.52f,.62f,ThreeVoidGold,Surface.Mint),lure);P(ThreeSpun(f,"Lure cap",at0+up*.06f,up,[(0,-.1f),(.2f,-.08f),(.12f,.12f),(0,.14f)],9,ThreeNightEdge,Surface.Mint),lure);
        Brief(f.Light("Lure flash",Rod(1,.9f)+cam*.3f,3.2f,ThreeVoidGold,Surface.Starburst,.95f),.8f,.34f);
        foreach(int m in order){HcBurst(c,HcWorld(m),1.05f,3f,1);var p=HcChest(c,m);HcWake(f,"Drawn to the lure",u=>p.Lerp(Rod(1,1.0f),u)+SZ*(.4f*Crest(u)),.8f,.24f,10,.34f,ThreeVoidGold,ThreeVoidLit);
            if(s.Miss)ThreeShrug(f,c,m,1.34f,2.4f);}
        return .8f;
    }

    // ── Void Veil · the night lens ───────────────────────────────────────────
    float ThreeNightLens(Casting c)
    {
        c.Beats(.62f,.78f,1.2f,2.52f);
        var f=DrillFloor(c,2.52f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.1f;
        // It stands on edge behind the party, between them and the foes: a thick violet glass in a gold cradle.
        var foot=mid-flat*2.3f;var hub0=foot+SZ*2.7f;Vector3 Post(float t)=>-SZ*(5.6f*(1-Ease(t,.03f,.5f))+6f*Ease(t,2.0f,2.44f));float wide=half,tall=2.1f;
        float Swell(float t)=>.35f+.65f*Ease(t,.6f,1.05f);
        ThreeLoft(f,"Night lens",44,18,(u,v,t)=>{float a=u*MathF.Tau;float r=1-MathF.Abs(v*2-1);float z=(v<.5f?1:-1)*.7f*MathF.Sqrt(MathF.Max(0,1-r*r))*Swell(t);return hub0+Post(t)+along*(MathF.Cos(a)*r*wide)+SZ*(MathF.Sin(a)*r*tall)+flat*z;},ThreeMatter(new("241a5e"),ThreeNightEdge,new("f0e2ff"),.62f,.34f,new(3,5),new(.5f,0),.78f),.02f,2.48f,0,0);
        ThreeLoft(f,"Gold cradle",9,60,(u,v,t)=>{float a=v*MathF.Tau,b=u*MathF.Tau;var o=along*(MathF.Cos(a)*(wide+.06f))+SZ*(MathF.Sin(a)*(tall+.06f));var n=(along*MathF.Cos(a)*tall+SZ*MathF.Sin(a)*wide).Normalized();return hub0+Post(t)+o+n*(.15f*MathF.Cos(b))+flat*(.2f*MathF.Sin(b));},ThreeMatter(new("b0782c"),ThreeVoidGold,new("fff6d0"),1,.25f,new(3,24),Vector2.Zero,.8f),.02f,2.48f,0,0);
        for(int i=0;i<4;i++){float a=MathF.PI/4+i*MathF.PI/2;var p=hub0+along*(MathF.Cos(a)*(wide+.1f))+SZ*(MathF.Sin(a)*(tall+.1f));var claw=f.Hub("Cradle claw",p);ThreeMove(claw,t=>p+Post(t));On(f.Ovoid("Claw stone",p+flat*.16f,flat,.5f,.42f,ThreeVoidHot,Surface.Mint),claw).Natural=true;}
        // Three rays come from the foes, enter the glass and are bent up and over the party.
        int n=0;foreach(int m in order){int k=n++;var from=HcChest(c,ThreeStudy!.Foes[k%ThreeStudy.Foes.Length])+SZ*.4f;var into=hub0+along*((k-1)*wide*.5f)-SZ*.2f;var gone=into+flat*3.4f+SZ*5.6f+along*((k-1)*1.4f);float d=.06f*k;
            ThreeTube(f,"Bent ray",26,7,(u,t)=>u<.55f?from.Lerp(into,u/.55f):into.Lerp(gone,(u-.55f)/.45f)+flat*(.8f*Crest((u-.55f)/.45f)),(u,t)=>{float h=Math.Clamp((t-.82f-d)/.42f,0,1),l=Math.Clamp((t-1.16f-d)/.42f,0,1);return u>h||u<l?.004f:.13f;},ThreeMatter(new("e0506a"),new("ffb27a"),new("fff4d8"),1,.9f,new(2,10),new(0,-5),.7f),.8f,1.66f,0,0);
            Brief(f.Light("Ray bent",into+flat*.8f,2.0f,ThreeVoidLit,Surface.Starburst,.9f),1.05f+d,.22f);Brief(f.Floor("Shaded",HcFoot(c,m)+SZ*.06f,2.8f,ThreeNightEdge,Surface.Wave,.8f),1.05f+d,.45f,.3f);
            }
        return .78f;
    }

    // ── Vhul · the sealed envelope ───────────────────────────────────────────
    float ThreeSealedEnvelope(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();bool hit=!s.Off;float strike=2.2f;
        ThreeVoidPrice(f,c,hit?strike+.06f:-1,3.06f);
        // Four flaps of night paper fold in behind the ally's shoulders toward the foe side and are closed with blood wax.
        var at0=HcChest(c,m)-flat*1.0f+SZ*.5f;float w=1.5f,h=1.25f;var paper=new Color("4a3aa0");
        Vector3 Drop(float t)=>-SZ*(4.4f*(1-Ease(t,.1f,.6f))+(hit?0:5.0f)*MathF.Pow(Ease(t,2.6f,3.06f),1.5f));
        var env=f.Hub("Night envelope",at0);ThreeMove(env,t=>at0+Drop(t),null,t=>hit&&t>strike+.02f?.001f:1);
        On(ThreeSlab(f,"Envelope back",at0,x,SZ,ThreeBoxed(w*2,h*2),.12f,ThreeNight,Surface.Mint,.04f),env).Natural=true;
        for(int i=0;i<4;i++){
            bool side=i%2==0;var o=i==0?x:i==1?SZ:i==2?-x:-SZ;float reach=side?w:h,wide=side?h:w;float at=.8f+.16f*i;var axis=o.Cross(cam).Normalized();var edge=at0+o*reach+flat*.1f;
            var flap=On(f.Hub("Envelope flap",edge),env);flap.Animate=(p,t)=>{p.Node.Position=edge-at0;p.Node.Basis=new Basis(axis,-2.5f*(1-Ease(t,at,at+.24f)));};
            var tone=i switch{0=>paper,1=>new Color("6350c8"),2=>paper,_=>new Color("5544b4")};
            On(ThreeSlab(f,"Paper flap",edge+cam*(.03f*i),-o,cam.Cross(o),[new(0,-wide),new(0,wide),new(reach*1.06f,.12f),new(reach*1.1f,0),new(reach*1.06f,-.12f)],.07f,tone,Surface.Mint,.02f),flap).Natural=true;
            foreach(float e in new[]{-1f,1f})On(f.Limb("Lit fold",edge+cam.Cross(o)*(wide*e)+cam*(.03f*i+.05f),edge-o*(reach*1.06f)+cam*(.03f*i+.05f),.07f,ThreeVoidLit,Surface.Mint),flap).Natural=true;
        }
        // The seal: a thick blob of wax with a pressed eye. It is the answer if the paper is broken.
        var seal0=at0+cam*.32f;var foe=s.Foes[0];var to=HcChest(c,foe)+cam*.2f;var lob=HcLob(seal0,to,1.2f);
        var seal=f.Hub("Blood seal",seal0);ThreeMove(seal,t=>(t<strike?seal0+SZ*(1.7f*(1-Ease(t,1.36f,1.6f)))+Drop(Math.Max(1f,t)):lob(Math.Clamp((t-strike-.02f)/.34f,0,1))),t=>new Basis(cam,t>strike?-14f*(t-strike):0),t=>t<1.34f||t>strike+.37f?.001f:Ease(t,1.34f,1.44f));
        On(ThreeSpun(f,"Wax",seal0,cam,[(0,-.1f),(.6f,-.08f),(.68f,.02f),(.5f,.1f),(.46f,.06f),(0,.06f)],13,new Color("e0304e"),Surface.Mint),seal).Natural=true;On(f.Ovoid("Seal eye",seal0+cam*.1f,cam,.5f,.16f,ThreeVoidGold,Surface.Mint),seal).Natural=true;On(f.Ovoid("Seal pupil",seal0+cam*.17f,cam,.2f,.12f,ThreeNight,Surface.Mint),seal).Natural=true;
        Brief(f.Light("Sealed",seal0+cam*.3f,2.8f,ThreeVoidHot,Surface.Starburst,.9f),1.6f,.22f);
        if(hit){
            ThreeFoeBolt(f,c,at0,strike);
            for(int i=0;i<8;i++){float a=i*2.4f;var o=(x*MathF.Cos(a)+SZ*(.5f+.7f*MathF.Sin(a))+flat*.4f);int k=i;var scrap=f.Hub("Torn paper",at0);ThreeMove(scrap,t=>{float g=Math.Max(0,t-strike);return at0+o*(1.9f*(1-MathF.Exp(-g*3.4f)))+SZ*(.9f*g-6.4f*g*g);},t=>new Basis(o.Normalized(),6f*(t-strike))*new Basis(x,4f*(t-strike)+k),t=>t<strike+.01f?.001f:1);
                On(ThreeSlab(f,"Paper scrap",at0,x,SZ,[new(-.44f,-.3f),new(.2f,-.42f),new(.46f,.1f),new(.02f,.4f),new(-.36f,.22f)],.06f,i%2==0?paper:new Color("6350c8"),Surface.Mint,.02f),scrap).Natural=true;}
            HcWake(f,"Seal returns",u=>lob(u),strike+.02f,.34f,14,.5f,ThreeVoidHot,new Color("e0304e"));HcBurst(c,HcWorld(foe),strike+.36f,3.6f,2);ThreeFlinch(c,foe,strike+.36f,.07f);
            for(int i=0;i<7;i++){float a=i*MathF.Tau/7;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var bit=f.Ovoid("Wax shard",to,o,.3f,.24f,new Color("e0304e"),Surface.Mint);bit.Natural=true;bit.Path.AddRange([to,to+o*1.5f+SZ*.3f,to+o*1.9f-SZ*2.4f]);HcSpan(bit,strike+.36f,strike+.8f,.05f);}
        }
        return 1.2f;
    }

    // ── Naruk · the night onion ──────────────────────────────────────────────
    float ThreeNightOnion(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();bool hit=!s.Off;float strike=2.2f;
        ThreeVoidPrice(f,c,hit?strike+.06f:-1,3.06f);var foot=HcFoot(c,m)+SZ*.04f;float tall=HcCrown(c,m).Z-foot.Z+1.5f;
        // A bulb in three skins closes from the ground up. The two outer ones peel away with an effect stuck to each.
        float Bulb(float v)=>MathF.Pow(MathF.Max(0,MathF.Sin(MathF.PI*Math.Clamp(.1f+.9f*v,0,1))),.62f)*(1-.55f*MathF.Pow(v,5));
        Color[] deep=[new("2a1f6a"),new("3a2f92"),new("1d4f8c")];Color[] crest=[ThreeNightEdge,ThreeVoidLit,ThreeCool];
        for(int k=0;k<3;k++){
            float r=1.62f-.17f*k,go=k==0?1.16f:1.4f;bool core=k==2;int layer=k;
            for(int q=0;q<6;q++){
                float a0=q*MathF.Tau/6+k*.35f;var mida=new Vector3(MathF.Cos(a0+MathF.Tau/12),MathF.Sin(a0+MathF.Tau/12),0);
                ThreeLoft(f,"Onion skin",7,14,(u,v,t)=>{
                    float close=Ease(t,.12f+.12f*layer,.7f+.12f*layer);float peel=core?(hit?Ease(t,strike,strike+.5f):0):Ease(t,go,go+.5f);
                    float a=a0+(u-.5f)*MathF.Tau/6*1.12f*(1-.35f*MathF.Pow(v,4))+MathF.Tau/12;float vv=v*close;float rr=r*Bulb(vv)*1.0f;var p=foot+new Vector3(MathF.Cos(a)*rr,MathF.Sin(a)*rr,vv*tall);
                    // Peeling bends each leaf outward about its root, then it lies down and sinks.
                    float bend=2.0f*peel*v;var root=foot+mida*(r*.6f);var off=p-root;var axis=SZ.Cross(mida);p=root+off.Rotated(axis,bend);float sink=core?(hit?Ease(t,strike+.42f,strike+.86f):Ease(t,2.6f,3.06f)*tall*1.2f):Ease(t,go+.5f,go+.9f);
                    return p-SZ*(core&&!hit?sink:1.1f*sink);
                },ThreeMatter(deep[k],crest[k],new("f3eaff"),core?.52f:.6f,.3f,new(5,2),new(0,.2f),.76f,.35f),.1f+.12f*k,core?(hit?strike+.9f:3.08f):go+.94f,0,0);
            }
        }
        ThreeLoft(f,"Onion tip",10,10,(u,v,t)=>{float a=u*MathF.Tau;float r=.3f*(1-v)*(1-v)+.03f;var top=foot+SZ*(tall*.92f)+SZ*(hit?-6f*MathF.Pow(Math.Clamp((t-strike)/.5f,0,1),2):-(tall*1.3f)*Ease(t,2.6f,3.06f));return top+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,0)+SZ*(1.0f*v)+x*(.35f*v*v);},ThreeMatter(new("2a6a52"),ThreeGood,Colors.White,1,.3f,new(3,4),Vector2.Zero,.86f),.78f,hit?strike+.5f:3.08f,.1f,0);
        ThreeLifted(f,c,m,"poison",1.2f,-.72f);ThreeLifted(f,c,m,"slow",1.44f,.72f);
        Brief(f.Light("Core sealed",HcChest(c,m)+cam*1.4f,2.8f,ThreeCool,Surface.Starburst,.9f),1.6f,.24f);
        if(hit){
            var p0=HcChest(c,m)-flat*1.3f;ThreeFoeBolt(f,c,p0,strike);
            // Each leaf of the core sends one clean petal to every other ally and takes one effect away.
            foreach(int a in s.Allies.Where(a=>a!=m)){var to=HcCrown(c,a)+SZ*.7f;var lob=HcLob(HcChest(c,m)+SZ*.6f,to,1.4f);float land=strike+.4f;var petal=f.Hub("Clean petal",to);ThreeMove(petal,t=>lob(Math.Clamp((t-strike-.04f)/.36f,0,1))-SZ*(5.8f*MathF.Pow(Ease(t,land+.06f,land+.44f),1.6f))+x*(.5f*Ease(t,land+.1f,land+.46f)),t=>new Basis(cam,-6.28f*Ease(t,strike,land)-1.6f*Ease(t,land,land+.4f)),t=>t<strike+.03f?.001f:1);
                On(ThreeSlab(f,"Petal",to,x,SZ,[new(-.12f,-.6f),new(.12f,-.6f),new(.4f,-.1f),new(.28f,.4f),new(0,.72f),new(-.28f,.4f),new(-.4f,-.1f)],.12f,ThreeCool,Surface.Mint,.04f),petal).Natural=true;ThreeLifted(f,c,a,"burn",land);Brief(f.Light("Cleansed",to,2f,ThreeCool,Surface.Starburst,.9f),land,.2f);}
            Brief(f.Light("Cleansed",HcCrown(c,m)+SZ*.5f,2f,ThreeCool,Surface.Starburst,.9f),strike+.3f,.2f);
        }
        return 1.2f;
    }

    // ── Thol · the light prism ───────────────────────────────────────────────
    float ThreeLightPrism(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();bool hit=!s.Off;float strike=2.2f;
        ThreeVoidPrice(f,c,hit?strike+.06f:-1,3.06f);var at0=HcFoot(c,m)-flat*1.35f+SZ*2.0f;float len=2.5f;
        Vector3 Drop(float t)=>-SZ*(5.2f*(1-Ease(t,.08f,.6f))+(hit?0:5.4f)*MathF.Pow(Ease(t,2.62f,3.06f),1.5f));Color[] bands=[new("ff6b8e"),new("ffb24d"),new("fff08a"),new("7dee9a"),new("6ed8ff"),new("a98bff")];
        // One long three-sided bar of violet glass lies across the way to the ally, held in two gold end caps.
        var bar=f.Hub("Light prism",at0);ThreeMove(bar,t=>at0+Drop(t),t=>new Basis(x,1.4f*(1-Ease(t,.2f,.9f))),t=>hit&&t>strike+.01f?.001f:1);
        ThreeLoft(f,"Prism glass",3,10,(u,v,t)=>{if(hit&&t>strike+.01f)return at0-SZ*40;float a=MathF.Round(u*3)*MathF.Tau/3+MathF.PI/2+1.4f*(1-Ease(t,.2f,.9f));return at0+Drop(t)+x*((v-.5f)*len*2)+(SZ*MathF.Sin(a)+flat*MathF.Cos(a))*1.02f;},ThreeMatter(new("4a35b8"),new("a994ff"),Colors.White,.84f,.36f,new(2,7),new(0,.6f),.8f),.06f,hit?strike+.02f:3.08f,0,0);
        for(int i=0;i<3;i++){float a=i*MathF.Tau/3+MathF.PI/2;var o=(SZ*MathF.Sin(a)+flat*MathF.Cos(a))*1.02f;On(f.Limb("Glass edge",at0+o-x*len,at0+o+x*len,.1f,ThreeVoidLit,Surface.Mint),bar).Natural=true;}
        foreach(float e in new[]{-1f,1f}){On(ThreeSpun(f,"Gold cap",at0+x*(len*e),x*e,[(1.12f,-.16f),(1.24f,-.1f),(1.24f,.12f),(.7f,.3f),(0,.34f)],3,ThreeVoidGold,Surface.Mint),bar).Natural=true;}
        // The light inside is squeezed to one white thread that shivers.
        ThreeTube(f,"Squeezed light",20,7,(u,t)=>at0+Drop(t)+x*((u-.5f)*len*1.9f)+SZ*(.14f*MathF.Sin(u*22+t*40)*Ease(t,1.2f,1.6f)),(u,t)=>hit&&t>strike+.01f?.002f:.4f-.26f*Ease(t,1.0f,1.6f),ThreeMatter(ThreeVoidHot,new("ffe0fb"),Colors.White,1,.95f,new(2,12),new(0,5),.6f),.3f,hit?strike+.02f:3.06f,.2f,0);
        Brief(f.Light("Prism set",at0+cam*1f,2.8f,ThreeVoidLit,Surface.Starburst,.9f),1.6f,.24f);
        if(hit){
            ThreeFoeBolt(f,c,at0,strike);
            // It breaks into six bars of its own colours. They fan out over the ally and drive it on.
            for(int i=0;i<6;i++){int k=i;var from=at0+x*((i-2.5f)*.6f);var over=HcCrown(c,m)+SZ*(1.9f+.22f*(i%2))+x*((i-2.5f)*.62f)+flat*.4f;var into=HcCrown(c,m)+SZ*.86f+x*(-.5f+.24f*i)+cam*.2f;float land=strike+.34f+.05f*i;
                var ray=f.Hub("Colour bar",from);ThreeMove(ray,t=>t<strike+.2f?from.Lerp(over,Ease(t,strike,strike+.2f)):over.Lerp(into,MathF.Pow(Math.Clamp((t-strike-.2f)/(land-strike-.2f),0,1),1.5f)),t=>new Basis(cam,(k-2.5f)*-.2f*(1-Ease(t,strike+.2f,land))),t=>t<strike+.01f||t>land+.01f?.001f:1);
                On(ThreeSpun(f,"Colour shard",from,SZ,[(0,-.6f),(.2f,-.44f),(.2f,.4f),(0,.66f)],4,bands[i],Surface.Mint),ray).Natural=true;Brief(f.Light("Bar driven",into,1.0f,bands[i],Surface.Starburst,.9f),land,.14f);}
            for(int i=0;i<8;i++){float a=i*2.4f;var o=x*(1.4f*MathF.Cos(a))+SZ*(.4f+.6f*MathF.Sin(a))+flat*.5f;var p0=at0+x*((i-3.5f)*.6f);var bit=f.Add("Glass break",Shape.BevelBlock,p0,.4f,.5f,new Color("8f78ff"),Surface.Mint);bit.Natural=true;bit.Path.AddRange([p0,p0+o*.8f+SZ*.3f,p0+o*1.3f-SZ*3.2f]);HcSpan(bit,strike,strike+.62f,.04f);}
        }else{
            // Nothing struck it in time. The unused light goes home to the Voidwalker.
            var to=HcChest(c,c.Who.Id)+cam*.5f;var lob=HcLob(at0,to,1.6f);var ball=f.Hub("Unused light",at0);ThreeMove(ball,t=>lob(Ease(t,2.42f,2.8f)),null,t=>t<2.42f||t>2.8f?.001f:1);On(f.Ovoid("Light bead",at0,SZ,.5f,.5f,new Color("ffe0fb"),Surface.Mint),ball).Natural=true;HcWake(f,"Light home",u=>lob(u),2.42f,.38f,14,.4f,ThreeVoidLit,ThreeVoidHot);
        }
        return 1.2f;
    }

    // ── Kesh · the night jigsaw ──
    // The outline of one jigsaw piece, walked round once. Each side is +1 for a tab, -1 for a socket and 0 for a straight edge.
    static Vector2[] ThreeJigsaw(float w,float h,int right,int top,int left,int bottom)
    {
        var made=new List<Vector2>();Vector2[] corner=[new(w,-h),new(w,h),new(-w,h),new(-w,-h)];int[] kind=[right,top,left,bottom];
        (float S,float D)[] knob=[(-.17f,0),(-.2f,.13f),(-.37f,.28f),(-.36f,.5f),(-.17f,.64f),(.17f,.64f),(.36f,.5f),(.37f,.28f),(.2f,.13f),(.17f,0)];
        for(int i=0;i<4;i++){var a=corner[i];var b=corner[(i+1)%4];made.Add(a);if(kind[i]==0)continue;var way=(b-a).Normalized();var outward=new Vector2(way.Y,-way.X);var mid=(a+b)*.5f;foreach(var (s,d) in knob)made.Add(mid+way*s+outward*(d*kind[i]));}
        return made.ToArray();
    }
    float ThreeNightJigsaw(Casting c)
    {
        c.Beats(.9f,1.22f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0],id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();bool hit=!s.Off;float strike=2.2f;
        ThreeVoidPrice(f,c,hit?strike+.06f:-1,3.06f);var one=HcChest(c,id)-flat*1.0f+SZ*.55f;var two=HcChest(c,m)-flat*1.0f+SZ*.55f;var mid=(one+two)*.5f+SZ*2.0f;const float Small=.62f,Half=1.1f;
        // Two pieces of one night sky hang locked together over the gap, come apart and go one to each of them.
        for(int i=0;i<2;i++){
            float e=i==0?-1:1;var home=i==0?one:two;var tone=i==0?ThreeVoidGold:ThreeVoidLit;bool broken=hit&&i==1;var set=mid+x*(e*Half*Small);
            var part=f.Hub("Sky piece",mid);ThreeMove(part,t=>(set+SZ*(3.8f*(1-Ease(t,.06f,.5f)))+x*(e*.3f*Ease(t,.78f,1.0f))).Lerp(home,Ease(t,1.02f,1.56f))-SZ*(5.4f*MathF.Pow(Ease(t,2.62f,2.98f),1.5f)),t=>new Basis(cam,e*(.16f*Ease(t,.78f,1.0f)-.22f*Ease(t,1.06f,1.5f)))*new Basis(up,.12f*MathF.Sin(t*3+i)),t=>(Small+(1-Small)*Ease(t,1.02f,1.5f))*(broken&&t>strike?.001f:1));
            var cut=i==0?ThreeJigsaw(Half,1.24f,1,1,0,-1):ThreeJigsaw(Half,1.24f,0,-1,-1,1);Piece P(Piece p){On(p,part).Natural=true;return p;}
            P(ThreeSlab(f,"Night piece",mid,x,up,cut,.3f,ThreeNight,Surface.Mint,.05f));
            for(int j=0;j<cut.Length;j++){var a=cut[j]*.985f;var b=cut[(j+1)%cut.Length]*.985f;P(f.Limb("Cut edge",mid+x*a.X+up*a.Y+cam*.15f,mid+x*b.X+up*b.Y+cam*.15f,.1f,tone,Surface.Mint));}
            // One constellation crosses the cut, so the two halves of the picture belong together.
            Vector2[] sky=i==0?[new(-.72f,-.7f),new(-.5f,.1f),new(.12f,.42f),new(.7f,.86f)]:[new(-.72f,.9f),new(-.1f,.5f),new(.34f,-.18f),new(.7f,-.82f)];
            for(int j=0;j<4;j++){var p=mid+x*sky[j].X+up*sky[j].Y+cam*.2f;float r=j==1?.3f:.2f;P(ThreeSlab(f,"Sky star",p,x,up,Enumerable.Range(0,10).Select(k=>{float a=k*MathF.PI/5+MathF.PI/2;float q=k%2==0?r:r*.45f;return new Vector2(q*MathF.Cos(a),q*MathF.Sin(a));}).ToArray(),.12f,j==1?ThreeVoidHot:ThreePale,Surface.Mint,.02f));if(j>0){var q=mid+x*sky[j-1].X+up*sky[j-1].Y+cam*.17f;P(f.Limb("Star line",q,p-cam*.03f,.045f,ThreeVoidLit,Surface.Mint));}}
            for(int j=0;j<5;j++){float a=j*2.4f+i;P(f.Ovoid("Small star",mid+x*(.75f*MathF.Cos(a))+up*(.95f*MathF.Sin(a))+cam*.17f,cam,.09f,.07f,ThreePale,Surface.Mint));}On(f.Light("Sky glow",mid+cam*.3f,2.7f,ThreeNightEdge,Surface.Corona,.34f),part);
            Brief(f.Light("Piece given",home+cam*.6f,2.6f,tone,Surface.Starburst,.9f),1.56f,.24f);
            // Struck, it comes apart into smaller pieces of the same puzzle.
            if(broken)for(int j=0;j<9;j++){float a=j*2.4f;var o=x*MathF.Cos(a)+SZ*(.5f+.7f*MathF.Sin(a));var p0=home+x*(.7f*(j%3-1))+up*(.78f*(j/3-1));int k=j;var bit=f.Hub("Small piece",p0);ThreeMove(bit,t=>{float g=Math.Max(0,t-strike);return p0+o*(1.9f*g)+SZ*(1.1f*g-8.2f*g*g);},t=>new Basis(o.Normalized(),6*Math.Max(0,t-strike)*(k%2==0?1:-1)),t=>t<strike+.005f?.001f:1);var small=ThreeJigsaw(Half,1.24f,k%2==0?1:-1,k%3==0?-1:1,k%2==0?-1:1,k%3==0?1:-1).Select(v=>v*.31f).ToArray();On(ThreeSlab(f,"Small piece",p0,x,up,small,.16f,j%3==0?ThreeVoidLit:ThreeNight,Surface.Mint,.015f),bit).Natural=true;On(f.Ovoid("Piece star",p0+cam*.1f,cam,.14f,.08f,j%3==0?ThreeVoidHot:ThreePale,Surface.Mint),bit).Natural=true;}
        }
        // A line of stars stays drawn between the two pieces, so both answer one blow.
        Vector3 End(int i,float t){float e=i==0?-1:1;var home=(i==0?one:two)+up*1.45f;return (mid+x*(e*.5f)+SZ*(.95f+3.8f*(1-Ease(t,.06f,.5f)))).Lerp(home,Ease(t,1.02f,1.56f))-SZ*(5.4f*MathF.Pow(Ease(t,2.62f,2.98f),1.5f));}
        Vector3 Line(float u,float t)=>End(0,t).Lerp(End(1,t),u)+SZ*(.45f*4*u*(1-u)*(hit?1-1.6f*Crest(Math.Clamp((t-strike)/.3f,0,1)):1));
        ThreeTube(f,"Drawn line",26,6,(u,t)=>Line(u*Ease(t,.86f,1.2f),t),(u,t)=>.045f*Ease(t,.84f,.96f)+.001f,ThreeMatter(ThreeNightEdge,ThreeVoidLit,Colors.White,1,.8f,new(2,10),new(0,-3),.7f),.84f,3.06f,0,0);
        for(int i=0;i<7;i++){float u=(i+.5f)/7;int k=i;var star=f.Hub("Joined star",mid);ThreeMove(star,t=>Line(u*Ease(t,.86f,1.2f),t),t=>new Basis(cam,.5f*MathF.Sin(t*3+k)),t=>Ease(t,.9f+.03f*k,1.1f+.03f*k)*(k%2==0?1:.72f));On(ThreeSlab(f,"Joined star",mid,x,up,Enumerable.Range(0,10).Select(j=>{float a=j*MathF.PI/5+MathF.PI/2;float q=j%2==0?.24f:.11f;return new Vector2(q*MathF.Cos(a),q*MathF.Sin(a));}).ToArray(),.14f,k%2==0?ThreeVoidGold:ThreePale,Surface.Mint,.02f),star).Natural=true;}
        if(hit){ThreeFoeBolt(f,c,two,strike);HcWake(f,"Line answers",u=>Line(1-u,2),strike+.02f,.26f,14,.5f,ThreeVoidGold,ThreeVoidLit);}
        return 1.22f;
    }
    // The raised gold edge of an oval, as one ring of short bars.
    Piece ThreeLoftRim(Sculpt f,Vector3 at,Vector3 x,Vector3 y,Vector3 face,float rx,float ry,Color tint)
    {
        var hub=f.Hub("Raised rim",at);for(int i=0;i<20;i++){float a=i*MathF.Tau/20,b=(i+1.08f)*MathF.Tau/20;On(f.Limb("Rim bar",at+face*.1f+x*(rx*MathF.Cos(a))+y*(ry*MathF.Sin(a)),at+face*.1f+x*(rx*MathF.Cos(b))+y*(ry*MathF.Sin(b)),.2f,tint,Surface.Mint),hub).Natural=true;}
        return hub;
    }

    // ── Zamun · the wrapped toffee ────────────────────────────────────────────
    float ThreeWrappedToffee(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0],foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();bool hit=!s.Off&&!s.Improved;float strike=2.2f;
        ThreeVoidPrice(f,c,hit?strike+.06f:-1,3.06f);var at0=HcFoot(c,m)-flat*1.75f+SZ*1.08f;
        // The long way of the sweet, its two cross directions, and how tightly both ends are wound.
        var along=(x*MathF.Cos(.2f)+SZ*MathF.Sin(.2f)).Normalized();var u0=cam.Cross(along).Normalized();var v0=along.Cross(u0).Normalized();
        float Wind(float t)=>.45f*Ease(t,.72f,1.02f)+.55f*Ease(t,1.32f,1.6f);
        Vector3 Way(float t)=>at0-SZ*(3.1f*(1-Ease(t,.04f,.44f)))+SZ*(.2f*Crest(Ease(t,.44f,.66f)))-SZ*((hit?0:3.7f)*MathF.Pow(Ease(t,2.62f,3.06f),1.5f));
        Basis Lean(float t)=>new Basis(cam,.06f*MathF.Sin(t*38)*Ease(t,1.85f,2.12f)*(t<strike&&hit?1:0)+.16f*(1-Ease(t,.04f,.6f)));
        (float R,float Turn) Paper(float z,float a,float t){float k=MathF.Abs(z),w=Wind(t),neck=Mathf.Lerp(.5f,.15f,w);float turn=MathF.Sign(z)*w*4.6f*Ease(k,.72f,1.16f);
            if(k<.98f){float q=k/.98f;return (neck+(.78f-neck)*MathF.Sqrt(MathF.Max(0,1-q*q*q*q)),turn);}
            float e=Math.Clamp((k-.98f)/.74f,0,1);float flare=Mathf.Lerp(neck,.72f,MathF.Pow(e,.8f));return (flare*(1+.24f*e*MathF.Cos(a*7)),turn);}
        // The wrapper is two halves from the start. The blow parts them and each tumbles away from the party.
        Vector3 Skin(float z,float a,float t,float proud,int side){var (r,turn)=Paper(z,a,t);r+=proud;float g=hit?MathF.Max(0,t-strike):0;var mid=along*(side*.85f);var local=along*z+u0*(r*MathF.Cos(a+turn))+v0*(r*MathF.Sin(a+turn));
            local=mid+new Basis(cam,-side*4.2f*g)*(local-mid);return Way(t)+Lean(t)*local+(x*(side*1.9f)-flat*1.1f)*g+SZ*(3.2f*g-9.5f*g*g);}
        // The paper is a slice of night sky: see-through, with stars drifting in it, and the live toffee glows inside.
        var foil=ThreeMatter(new("1c1160"),new("6d4be8"),new("f6efff"),.5f,.55f,new(15,12),new(.35f,-.5f),.8f);var band=ThreeMatter(new("8a2f9e"),new("f08cff"),new("fff0ff"),.8f,.75f,new(2,11),new(0,-1.6f),.7f);
        foreach(int side in new[]{-1,1}){int d=side;ThreeLoft(f,"Star foil",28,26,(u,v,t)=>Skin(d*1.72f*v,u*MathF.Tau,t,0,d),foil,.04f,3.12f,0,0);
            for(int i=0;i<4;i++){float a0=i*MathF.Tau/4+.35f;ThreeLoft(f,"Foil stripe",4,26,(u,v,t)=>Skin(d*1.7f*v,a0+(u-.5f)*.46f,t,.018f+.02f*MathF.Sin(u*MathF.PI),d),band,.04f,3.12f,0,0);}
            for(int i=0;i<5;i++){float z=d*(.18f+.27f*(i%3)),a=.35f+MathF.PI/4+(i%4)*MathF.Tau/4+(i%2)*.12f;var dot=ThreeSlab(f,"Gold star",Vector3.Zero,x,SZ,Enumerable.Range(0,10).Select(j=>{float w=MathF.PI/2+j*MathF.PI/5,q=j%2==0?.17f:.075f;return new Vector2(q*MathF.Cos(w),q*MathF.Sin(w));}).ToArray(),.07f,ThreeVoidGold,Surface.Mint,.02f,.35f);dot.Natural=true;dot.Animate=(p,t)=>{p.Node.Position=Skin(z,a,t,.1f,d);p.Node.Basis=new Basis(cam,.5f*z+(hit?-d*4.2f*MathF.Max(0,t-strike):0)).Scaled(Vector3.One*(t<.04f?.001f:1+.35f*Crest(Math.Clamp((t-1.6f-.05f*MathF.Abs(z))/.22f,0,1))));};}}
        // Drawn before the paper, so that both halves of the wrapper show it.
        var heart=ThreeMatter(new("d83fa8"),new("ff8fe0"),Colors.White,1,.95f,new(4,7),new(.3f,-.8f),.62f,.2f);heart.RenderPriority=-1;
        ThreeLoft(f,"Toffee heart",18,12,(u,v,t)=>{float left=hit?1-Ease(t,strike+.1f,strike+.46f):1;float a=u*MathF.Tau,b=(v-.5f)*MathF.PI;float r=(.5f+.035f*MathF.Sin(t*9))*MathF.Pow(left,.6f)+.001f;return Way(t)+Lean(t)*(along*(r*1.3f*MathF.Sin(b))+(u0*MathF.Cos(a)+v0*MathF.Sin(a))*(r*MathF.Cos(b)*(1+.12f*MathF.Sin(a*3+v*9+t*3))));},heart,.04f,hit?strike+.47f:3.12f,0,0);
        foreach(int side in new[]{-1,1})Brief(f.Light("Wound tight",at0+along*(side*.98f)+cam*.4f,2.2f,ThreeVoidHot,Surface.Starburst,.9f),1.6f,.24f);
        if(hit){
            ThreeFoeBolt(f,c,at0+SZ*.1f,strike);
            // The toffee was inside all along. It pulls out in one string, runs back along the blow and gums up the one who struck.
            var chew=ThreeMatter(new("a02a78"),new("ff5fc4"),new("ffe6fa"),1,.24f,new(3,16),new(0,-1.2f),.74f,.2f);var foot0=HcFoot(c,foe);float high=HcCrown(c,foe).Z-foot0.Z;var core=at0;
            Vector3 Path(float q){var start=foot0+SZ*(high*.2f)+x*.7f;if(q<.36f){float u=q/.36f;return core.Lerp(start,u)+SZ*(1.5f*u*(1-u)*2.4f);}float w=(q-.36f)/.64f,a=w*MathF.Tau*2.25f;return foot0+SZ*(high*(.2f+.58f*w))+(x*MathF.Cos(a)+flat*MathF.Sin(a))*(.7f-.12f*w);}
            float Head(float t)=>Ease(t,strike+.03f,strike+.48f);float Tail(float t)=>.37f*Ease(t,strike+.26f,strike+.54f);
            ThreeTube(f,"Pulled toffee",96,10,(v,t)=>{float q=Mathf.Lerp(Tail(t),Head(t),v);float drop=Ease(t,2.84f,3.1f);return Path(q)-SZ*(.1f*MathF.Sin(q*31)*Ease(t,strike+.5f,2.84f)+3.6f*drop*drop);},(v,t)=>{float q=Mathf.Lerp(Tail(t),Head(t),v);float ends=MathF.Min(1,.25f+v*9);float pat=MathF.Exp(-MathF.Pow((v-.975f)/.03f,2));float cap=v>.985f?MathF.Sqrt(MathF.Max(0,(1-v)/.015f)):1;return ((.135f+.03f*MathF.Sin(q*47))*ends+.2f*pat*Ease(t,strike+.4f,strike+.5f))*cap;},chew,strike,3.12f,0,0);
            ThreeFlinch(c,foe,strike+.48f,.05f);Brief(f.Light("Stuck",HcChest(c,foe)+cam*.6f+SZ*.3f,2.4f,ThreeVoidHot,Surface.Starburst,.9f),strike+.48f,.22f);
        }else if(s.Improved){Brief(f.Light("Kept in peace",HcCrown(c,m)+SZ*.4f,2.6f,ThreePale,Surface.Starburst,.9f),2.6f,.24f);}
        return 1.2f;
    }
}
