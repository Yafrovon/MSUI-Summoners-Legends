using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Necromancer. Things from a sickroom and a parlour kept too long. In the five books the most recently fallen ally
// gets up for one bite and lies down again: each cast wakes it by its own means. With everyone alive the same thing strikes twice.
public partial class Valley
{
    static readonly Color ThreeMournInk=new("2a1f44"),ThreeMournIron=new("5b4c8c"),ThreeMournBone=new("f2e6cc"),ThreeMournViolet=new("a259ee"),ThreeMournGreen=new("7af0a8"),ThreeMournBrass=new("eab04a"),ThreeMournRose=new("ff5d8f"),ThreeMournSea=new("58bdf4"),ThreeMournEmber=new("ff7a2e");

    static void ThreeCastsNecromancer(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Necromancer:1:Grave Pin"]=((v,c)=>v.ThreeSafetyPin(c),.09f,CastMode.Stand);
        t["catalog:Necromancer:2:Mourning Bell"]=((v,c)=>v.ThreeGramophone(c),.03f,CastMode.Stand);
        t["catalog:Necromancer:2:Cold Hand"]=((v,c)=>v.ThreeThermometer(c),.06f,CastMode.Stand);
        t["book:Morten"]=((v,c)=>v.ThreeMarionette(c),.08f,CastMode.Stand);
        t["book:Velis"]=((v,c)=>v.ThreePlanchette(c),.1f,CastMode.Stand);
        t["book:Arvik"]=((v,c)=>v.ThreeStethoscope(c),.07f,CastMode.Stand);
        t["book:Ossa"]=((v,c)=>v.ThreeLinenRoll(c),.08f,CastMode.Stand);
        t["book:Nyrell"]=((v,c)=>v.ThreeSyringe(c),.09f,CastMode.Stand);
    }

    // Where a borrowed body is while it is up: off its place, one leap to the foe, one leap home.
    static Vector3 ThreeBorrowedStep(float t,Vector3 home,Vector3 there,float bite)
    {
        float go=Ease(t,bite-.24f,bite),back=Ease(t,bite+.16f,bite+.46f);float q=go*(1-back);
        return (there-home)*q+SZ*(1.3f*(4*go*(1-go)+4*back*(1-back)));
    }
    // The fallen ally itself rises, leaps, bites and drops where it lay. No light and no revival belongs to this helper.
    void ThreeBorrowed(Casting c,int corpse,int foe,float rise,float bite)
    {
        var body=Figures[corpse].GetChild<Node3D>(0);var start=body.GlobalPosition;var home=HcFoot(c,corpse);var there=HcFoot(c,foe);there+=(home-there).Normalized()*1.45f;
        float end=bite+.62f;var walk=Figures[corpse].CreateTween();
        walk.TweenMethod(Callable.From<float>(time=>{var d=ThreeBorrowedStep(c.Clock.Map(time),home,there,bite);body.GlobalPosition=start+new Vector3(d.X,d.Z,-d.Y);}),0f,c.Clock.Real(end),c.Clock.Real(end));
        walk.TweenCallback(Callable.From(()=>body.GlobalPosition=start));
        void At(float t,Action act){var wait=Figures[corpse].CreateTween();wait.TweenInterval(c.Clock.Real(t));wait.TweenCallback(Callable.From(act));}
        float Pace(string clip,float a,float b)=>Math.Clamp(ClipLength(corpse,clip)/Math.Max(.05f,c.Clock.Real(b)-c.Clock.Real(a)),.5f,6);
        At(rise,()=>Play(corpse,"Stand",1,.16f*c.K));
        At(bite-.24f,()=>Play(corpse,"AttackUnarmed",Pace("AttackUnarmed",bite-.24f,bite+.3f),.05f*c.K));
        At(bite+.4f,()=>{if(!players.TryGetValue(corpse,out var player)||player.GetAnimationList().FirstOrDefault(k=>k.EndsWith("Death")) is not {} clip)return;player.GetAnimation(clip).LoopMode=Animation.LoopModeEnum.None;player.Play(clip,.08f*c.K,Pace("Death",bite+.4f,bite+.8f));});
        ThreeFlinch(c,foe,bite,.06f);
    }

    // ── Grave Pin · the safety pin ───────────────────────────────────────────
    float ThreeSafetyPin(Casting c)
    {
        c.Beats(.3f,.48f,.86f,1.88f);
        var f=DrillFloor(c,1.92f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var from=HcCrown(c,id)+SZ*.75f+x*.7f;var to=HcChest(c,foe)+cam*.3f+SZ*.05f;float leave=s.Miss?.9f:1.46f;
        var way=HcLob(from,to,1.0f);Vector3 Way(float t)=>way(Math.Clamp((t-.36f)/.34f,0,1))-SZ*(2.2f*(1-Ease(t,.02f,.24f)))+(t<.72f?Vector3.Zero:x*(.12f*MathF.Sin((t-.72f)*50)*MathF.Exp(-(t-.72f)*9)))+ThreeLoose(t,leave,.36f,(-x*.6f+cam*.5f).Normalized(),4.2f);
        Basis Lean(float t)=>new Basis(cam,-.75f*(1-Ease(t,.36f,.5f))-MathF.Tau*Ease(t,.36f,.69f)+1.1f*Ease(t,leave,leave+.36f));
        // Open jaws on the way, shut round the foe at the hit, open again when it lets go.
        float Open(float t)=>.16f+.5f*Ease(t,.2f,.36f)-(s.Miss?.42f:.66f)*Ease(t,.67f,.735f)+(s.Miss?.4f:.55f)*Ease(t,leave,leave+.12f);
        var o=from;var hub=f.Hub("Safety pin",o);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        var heel=o-x*1.2f;P(ThreeSpun(f,"Pin coil",heel,cam,[(.14f,-.13f),(.3f,-.13f),(.38f,0),(.3f,.13f),(.14f,.13f),(.14f,-.13f)],22,ThreeMournIron,Surface.Mint));P(f.Ovoid("Coil jewel",heel+cam*.05f,cam,.24f,.24f,ThreeMournGreen,Surface.Mint));P(f.Limb("Pin back",heel-up*.32f,o+x*1.0f-up*.32f,.15f,ThreeMournIron,Surface.Mint));for(int i=0;i<5;i++)P(ThreeSpun(f,"Back collar",heel-up*.32f+x*(.42f+.32f*i),x,[(.06f,-.05f),(.12f,-.03f),(.12f,.03f),(.06f,.05f)],10,ThreeMournBrass,Surface.Mint));
        // The clasp is a small skull. The needle shuts into its mouth.
        var skull=o+x*1.28f;P(ThreeSlab(f,"Clasp skull",skull+up*.08f,x,up,ThreeOval(.42f,.42f,14,0),.44f,ThreeMournBone,Surface.Mint,.12f));P(ThreeSlab(f,"Clasp jaw",skull-up*.36f,x,up,[new(-.26f,.14f),new(.26f,.14f),new(.2f,-.16f),new(-.2f,-.16f)],.34f,ThreeMournBone,Surface.Mint,.05f));foreach(float e in new[]{-1f,1f}){P(f.Ovoid("Skull eye",skull+up*.06f+x*(.17f*e)+cam*.22f,cam,.19f,.14f,ThreeMournInk,Surface.Mint));P(f.Ovoid("Eye spark",skull+up*.05f+x*(.17f*e)+cam*.29f,cam,.08f,.07f,ThreeMournGreen,Surface.Mint));}for(int i=0;i<3;i++)P(f.Limb("Skull tooth",skull+x*(.12f*(i-1))-up*.22f+cam*.18f,skull+x*(.12f*(i-1))-up*.38f+cam*.18f,.06f,ThreeMournInk,Surface.Mint));
        var hinge=heel+up*.3f;var arm=f.Hub("Pin needle",hinge);On(arm,hub);arm.Animate=(p,t)=>{p.Node.Position=hinge-o;p.Node.Basis=new Basis(cam,Open(t));};
        On(f.Limb("Needle shaft",hinge,hinge+x*1.75f,.13f,new Color("a99bdc"),Surface.Mint),arm).Natural=true;On(ThreeSpun(f,"Needle point",hinge+x*1.74f,x,[(0,-.02f),(.068f,0),(.04f,.25f),(0,.5f)],10,ThreeMournGreen,Surface.Mint),arm).Natural=true;
        // Its flight draws a line of ash in the grass.
        for(int i=0;i<12;i++){float q=(i+.5f)/12;float born=.36f+.34f*q;var g=way(q);var at=new Vector3(g.X,g.Y,HcFoot(c,foe).Z+.08f);int k=i;ThreePuff(f,"Ash line",t=>at+SZ*(.35f*Ease(t,born,born+.5f)),t=>.19f*Ease(t,born,born+.1f)*(1-Ease(t,born+.35f,born+.8f))+.001f,k,ThreeReek(new("241d33"),new("6d6386"),new("cfc6e0")),born,born+.82f);}
        HcBurst(c,HcWorld(foe,.45f),.72f,1.7f,1);if(s.Miss){ThreeShrug(f,c,foe,.96f,1.8f);return .48f;}
        Brief(f.Light("Clasp shut",to+x*1.2f+cam*.4f,1.7f,ThreeMournGreen,Surface.Starburst,.95f),.73f,.16f);
        for(int i=0;i<6;i++){int k=i;float born=.84f+.08f*i;var at=to+x*(.55f-.24f*i)+cam*.2f;var drop=f.Ovoid("Venom bead",at,SZ,.13f,.22f,ThreeMournGreen,Surface.Mint);drop.Natural=true;ThreeMove(drop,t=>at-SZ*(5.4f*MathF.Pow(MathF.Max(0,t-born-.1f),2)),null,t=>t<born||t>born+.68f?.001f:Ease(t,born,born+.1f));}
        return .48f;
    }

    // ── Mourning Bell · the gramophone ───────────────────────────────────────
    float ThreeGramophone(Casting c)
    {
        c.Beats(.44f,.78f,1.2f,2.6f);
        var f=DrillFloor(c,2.62f);var s=ThreeStudy!;var (mid,_,_)=ThreeRank(c,c.Marks);var order=ThreeAcross(c,c.Marks);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var foot=mid-flat*3.1f;Vector3 Way(float t)=>foot-SZ*(5.2f*(1-Ease(t,.1f,.44f))+5.2f*MathF.Pow(Ease(t,2.06f,2.54f),1.4f));var hub=f.Hub("Gramophone",foot);ThreeMove(hub,Way);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSlab(f,"Case",foot+SZ*.55f,x,flat,ThreeBoxed(1.9f,1.7f),.8f,ThreeMournInk.Lightened(.12f),Surface.Mint,.08f));P(ThreeSlab(f,"Case foot",foot+SZ*.12f,x,flat,ThreeBoxed(2.14f,1.94f),.2f,ThreeMournViolet.Darkened(.25f),Surface.Mint,.06f));P(ThreeSlab(f,"Case lip",foot+SZ*1.0f,x,flat,ThreeBoxed(2.04f,1.84f),.12f,ThreeMournBrass,Surface.Mint,.04f));foreach(float e in new[]{-1f,0f,1f})P(ThreeSlab(f,"Case panel",foot+SZ*.56f+flat*.86f+x*(.6f*e),x,SZ,[new(-.22f,-.24f),new(.22f,-.24f),new(.22f,.1f),new(0,.28f),new(-.22f,.1f)],.07f,e==0?ThreeMournBrass:ThreeMournIron,Surface.Mint,.02f));
        // The crank turns by itself. The record runs backward from the first toll.
        var pin=foot+SZ*.6f+x*.98f;var crank=f.Hub("Crank",pin);On(crank,hub);crank.Animate=(p,t)=>{p.Node.Position=pin-foot;p.Node.Basis=new Basis(x,t*9);};On(f.Limb("Crank axle",pin,pin+x*.3f,.1f,ThreeMournBrass,Surface.Mint),crank).Natural=true;On(f.Limb("Crank arm",pin+x*.3f,pin+x*.3f+SZ*.36f,.1f,ThreeMournBrass,Surface.Mint),crank).Natural=true;On(f.Limb("Crank grip",pin+x*.26f+SZ*.36f,pin+x*.58f+SZ*.36f,.16f,ThreeMournBone,Surface.Mint),crank).Natural=true;
        var plate=foot+SZ*1.13f+flat*.12f;var disc=f.Hub("Record",plate);On(disc,hub);disc.Animate=(p,t)=>{p.Node.Position=plate-foot;p.Node.Basis=new Basis(SZ,t<.78f?-3*t:-2.34f+13*(t-.78f));};On(ThreeSpun(f,"Record face",plate,SZ,[(0,-.04f),(.8f,-.04f),(.82f,0),(.78f,.04f),(.6f,.03f),(.56f,.045f),(.42f,.03f),(.38f,.045f),(.28f,.05f),(0,.05f)],30,ThreeMournInk,Surface.Mint),disc).Natural=true;On(ThreeSpun(f,"Record label",plate+SZ*.05f,SZ,[(0,0),(.26f,0),(.24f,.03f),(0,.03f)],16,ThreeMournRose,Surface.Mint),disc).Natural=true;On(ThreeSlab(f,"Label mark",plate+SZ*.09f+x*.12f,x,flat,ThreeBoxed(.14f,.06f),.03f,ThreeMournBone,Surface.Mint,.01f),disc).Natural=true;
        // Horn: eight petals, dark outside, lit within. It leans over the row and swells on every toll.
        float Toll(float t){float v=0;foreach(float at in new[]{1.05f,1.31f,1.57f})v+=Crest(Math.Clamp((t-at+.05f)/.24f,0,1));return v;}var root=foot+SZ*1.35f-flat*.72f;var axis=(flat*.82f+SZ*.5f).Normalized();var h1=x;var h2=axis.Cross(h1).Normalized();P(f.Limb("Horn elbow",foot+SZ*1.0f-flat*.8f,root,.24f,ThreeMournBrass,Surface.Mint));P(f.Limb("Tone arm",root-SZ*.05f,plate+SZ*.14f+x*.34f,.1f,ThreeMournBrass,Surface.Mint));P(f.Ovoid("Sound box",plate+SZ*.16f+x*.34f,SZ,.24f,.16f,ThreeMournBone,Surface.Mint));
        var bend=root+SZ*1.0f-flat*.25f;
        Vector3 Horn(float a,float v,float t,float inset){float fold=MathF.Pow(MathF.Abs(MathF.Cos(a*4)),.8f);float r=(.12f+.16f*v+1.0f*MathF.Pow(v,2.6f))*(1+(.42f*fold-.2f)*v*v+.13f*Toll(t)*v*v)-inset;float b=MathF.Pow(1-v,2);return Way(t)-foot+root*b+bend*(2*v*(1-v))+(root+SZ*1.25f+axis*.75f)*(v*v)+(h1*MathF.Cos(a)+h2*MathF.Sin(a))*r+axis*((.34f*fold-.12f)*MathF.Pow(v,5));}
        ThreeLoft(f,"Horn shell",64,20,(u,v,t)=>Horn(u*MathF.Tau,v,t,0),ThreeCarvedSkin(ThreeMournInk,ThreeMournIron,ThreeMournBrass,.12f),.02f,2.58f,0,0);
        ThreeLoft(f,"Horn throat",64,20,(u,v,t)=>Horn(u*MathF.Tau,v,t,.04f)+axis*.05f,ThreeCarvedSkin(ThreeMournInk,ThreeMournViolet,ThreeMournRose,.3f),.02f,2.58f,0,0);
        // A brass rib runs up the middle of every petal and ends in a knob, and a bone thread marks each fold between them.
        for(int i=0;i<16;i++){float a=i*MathF.PI/8;bool rib=i%2==0;ThreeTube(f,rib?"Petal rib":"Petal fold",18,6,(u,t)=>Horn(a,.12f+.88f*u,t,rib?.09f:.07f)+axis*.07f,(u,t)=>(rib?.034f:.018f)+(rib?.055f:0)*MathF.Pow(u,14),rib?ThreeCarvedSkin(ThreeMournBrass.Darkened(.3f),ThreeMournBrass,Colors.White,.2f):ThreeCarvedSkin(ThreeMournBone.Darkened(.2f),ThreeMournBone,Colors.White,.2f),.02f,2.58f,0,0);}
        // Every ally's own tiredness lies on the grass as a shadow. The toll gets a fingernail under it and the horn swallows it.
        var mouth=root+SZ*1.25f+axis*.75f;for(int i=0;i<order.Length;i++){int m=order[i],k=i;float at=1.05f+.05f*i;var g=HcFoot(c,m);var toward=(new Vector3(mouth.X,mouth.Y,g.Z)-g).Normalized();var side=SZ.Cross(toward);
            ThreeLoft(f,"Lifted shadow",26,26,(u,v,t)=>{float w=(u-.5f)*2,l=(v-.5f)*2;float edge=MathF.Sqrt(MathF.Max(0,1-l*l))*(1+.16f*MathF.Sin(l*9+k)*Ease(l,-1,.4f));float peel=Ease(t,at-.03f,at+.34f),fly=Ease(t,at+.24f,at+.62f);float slack=Ease(t,.3f,.6f);float arc=2.3f*peel;float z=(1-l)*.5f*arc;var flatP=g-toward*(1.1f*l)*1f+side*(1.1f*edge*w)*slack;float r=1.2f;var up=g+toward*1.1f-toward*(r*MathF.Sin(z)*1.0f)+SZ*(r*(1-MathF.Cos(z)));var p=flatP.Lerp(up+side*(1.1f*edge*w*(1-.35f*peel)),peel)+SZ*.07f;float draw=MathF.Pow(fly,1.2f+1.6f*(l*.5f+.5f));return p.Lerp(mouth+side*(.2f*w)+axis*(.5f*(1-fly)),draw)+SZ*(.05f*MathF.Sin(w*4+l*5-t*16)*peel);},ThreeMatter(new("120c22"),new("4a2f86"),new("b98cff"),.96f,.3f,new(5,5),new(0,-1),.84f),.3f,at+.64f,.1f,.04f);
            ThreeLifted(f,c,m,"restlong",at+.02f,.75f);Brief(f.Floor("Light again",g+SZ*.05f,2.5f,ThreeMournBone,Surface.Wave,.7f),at+.3f,.4f,.3f);}
        foreach(float at in new[]{1.05f,1.31f,1.57f})Brief(f.Light("Toll",mouth+cam*.3f,2.2f,ThreeMournRose,Surface.Starburst,.85f),at,.16f);
        return .78f;
    }

    // ── Cold Hand · the thermometer ──────────────────────────────────────────
    float ThreeThermometer(Casting c)
    {
        c.Beats(.42f,.8f,1.2f,2.6f);
        var f=DrillFloor(c,2.62f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var home=HcChest(c,id);
        var rest=HcFoot(c,foe)+flat*.55f-x*.75f+SZ*.55f;var sky=rest+SZ*1.0f-x*2.4f+flat*.8f;Vector3 Way(float t)=>sky.Lerp(rest,Ease(t,.8f,1.04f))-SZ*(4.4f*(1-Ease(t,.02f,.38f)))+SZ*(.5f*Crest(Math.Clamp((t-.8f)/.25f,0,1)))-SZ*(4.6f*MathF.Pow(Ease(t,2.02f,2.52f),1.4f));
        Basis Lean(float t)=>new Basis(cam,.16f*(1-Ease(t,.8f,1.04f))-.2f*Ease(t,.8f,1.05f)+.05f*MathF.Sin(t*38)*Ease(t,1.05f,1.1f)*(1-Ease(t,1.3f,1.6f)));
        var hub=f.Hub("Thermometer",rest);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}var b=rest;
        P(ThreeSlab(f,"Bone board",b+SZ*1.35f-cam*.12f,x,SZ,[new(-.5f,-1.55f),new(.5f,-1.55f),new(.62f,-1.1f),new(.46f,-.6f),new(.46f,1.2f),new(.6f,1.5f),new(.3f,1.72f),new(0,1.6f),new(-.3f,1.72f),new(-.6f,1.5f),new(-.46f,1.2f),new(-.46f,-.6f),new(-.62f,-1.1f)],.16f,ThreeMournBone,Surface.Mint,.06f));
        for(int i=0;i<8;i++){float z=.75f+.27f*i;P(f.Limb("Scale mark",b+SZ*z+x*.2f,b+SZ*z+x*(i%2==0?.43f:.33f),.05f,ThreeMournInk,Surface.Mint));}P(ThreeSlab(f,"Hot mark",b+SZ*2.72f-x*.3f+cam*.02f,x,SZ,[new(-.09f,-.12f),new(.09f,-.12f),new(.1f,.04f),new(0,.18f),new(-.1f,.04f)],.05f,ThreeMournEmber,Surface.Mint,.02f));P(ThreeSpun(f,"Cold mark",b+SZ*.78f-x*.31f+cam*.0f,cam,[(0,0),(.11f,0),(.08f,.06f),(0,.07f)],6,ThreeMournSea,Surface.Mint));
        // Five finger bones hold the glass to the board.
        for(int i=0;i<5;i++){float z=.92f+.42f*i;float e=i%2==0?-1:1;var a=b+SZ*z+x*(.46f*e);var k1=b+SZ*(z+.06f)+x*(.27f*e)+cam*.2f;var k2=b+SZ*(z+.02f)-x*(.06f*e)+cam*.26f;P(f.Limb("Finger bone",a,k1,.13f,ThreeMournIron.Lightened(.2f),Surface.Mint));P(f.Limb("Finger tip",k1,k2,.11f,ThreeMournIron.Lightened(.35f),Surface.Mint));P(f.Ovoid("Knuckle",k1,cam,.17f,.17f,ThreeMournBrass,Surface.Mint));}
        P(ThreeSpun(f,"Glass stem",b+SZ*.35f+cam*.08f,SZ,[(.17f,0),(.17f,2.35f),(.12f,2.5f),(0,2.54f)],16,new Color("cfeaff"),Surface.Mint,.26f));P(f.Ovoid("Glass bulb",b+SZ*.12f+cam*.12f,SZ,.78f,.78f,new Color("cfeaff"),Surface.Mint,.26f));P(ThreeSpun(f,"Bulb ring",b+SZ*.46f+cam*.08f,SZ,[(.16f,-.07f),(.25f,-.05f),(.25f,.05f),(.16f,.07f)],16,ThreeMournBrass,Surface.Mint));
        // The heat inside: up to the top on touching, then three drops down as the bar is taken.
        float Drop(int n,float t)=>Ease(t,1.12f+.2f*n,1.24f+.2f*n);float High(float t)=>.5f+1.55f*Ease(t,.95f,1.07f)-.68f*(Drop(0,t)+Drop(1,t)+Drop(2,t))+.02f*MathF.Sin(t*30);
        var heat=ThreeMatter(new("d02038"),ThreeMournRose,new("ffe6b0"),1,.6f,new(3,6),new(0,-3),.74f);ThreeTube(f,"Red column",14,10,(u,t)=>Way(t)+Lean(t)*(cam*.12f+SZ*(.1f+(High(t)+.25f)*u)),(u,t)=>.125f*(1-MathF.Pow(u,24)*.8f),heat,.02f,2.58f,0,0);ThreePuff(f,"Red bulb",t=>Way(t)+Lean(t)*(cam*.16f+SZ*.12f),t=>.3f+.05f*Crest(Math.Clamp((t-1.05f)/.2f,0,1))-.05f*Ease(t,1.2f,1.7f),2,heat,.02f,2.58f);
        float[] left=[.65f,.5f,.35f],gain=[.3f,.45f,.6f];
        for(int i=0;i<3;i++){int k=i;float go=1.17f+.2f*i,land=go+.32f;var arc=HcLob(b+SZ*.1f+cam*.3f,home,1.2f+.25f*i);var tone=i==2?ThreeMournEmber:ThreeMournRose;ThreePuff(f,"Stolen warmth",t=>arc(MathF.Pow(Math.Clamp((t-go)/(land-go),0,1),1.15f)),t=>.3f*Ease(t,go,go+.06f)*(1-Ease(t,land,land+.1f))+.001f,k,heat,go,land+.1f);HcWake(f,"Warm trail",u=>arc(u),go,land-go,9,.36f,new("ffe6b0"),tone);
            Brief(f.Light("Warmed",home+cam*.4f,1.5f,ThreeMournRose,Surface.Starburst,.8f),land,.13f);}
        // What is left behind is cold: frost blades stand up round its boots.
        var g0=HcFoot(c,foe);for(int i=0;i<9;i++){int k=i;float a=i*2.4f,born=1.2f+.05f*i,tall=.45f+.3f*(i%3);var d=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var at=g0+d*(.75f+.2f*(i%2));var ice=ThreeSpun(f,"Frost blade",at,(SZ+d*.35f).Normalized(),[(0,-.3f),(.13f,-.2f),(.12f,tall*.6f),(0,tall)],5,i%3==0?Colors.White:new Color("9fdcff"),Surface.Mint);ice.Natural=true;ThreeMove(ice,t=>at-SZ*(1.1f*(1-Ease(t,born,born+.14f))+1.3f*Ease(t,2.1f+.02f*k,2.44f)));}
        HcBurst(c,HcWorld(foe,.45f),1.05f,2.2f,1);return .8f;
    }

    // ── Morten · the marionette ──────────────────────────────────────────────
    float ThreeMarionette(Casting c)
    {
        c.Beats(.5f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];bool up=!s.Off;int dead=up?s.Pick:-1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();float bite=2.32f;
        var first=HcCrown(c,id)+SZ*1.7f+x*1.3f;var over=HcCrown(c,foe)+SZ*1.15f;var g=up?HcFoot(c,dead):Vector3.Zero;var there=HcFoot(c,foe);if(up)there+=(g-there).Normalized()*1.45f;var lift=g+SZ*3.0f;
        Vector3 Pull(float t)=>SZ*(.55f*Ease(t,1.58f,1.68f)*(1-Ease(t,1.72f,1.9f)));
        Vector3 Way(float t){var p=first+SZ*(3.2f*(1-Ease(t,.03f,.44f)));p=p.Lerp(over,Ease(t,1.24f,1.56f))+SZ*(.8f*Crest(Math.Clamp((t-1.24f)/.32f,0,1)))+Pull(t);
            if(up){p=p.Lerp(lift,Ease(t,1.76f,1.98f));p+=ThreeBorrowedStep(t,g,there,bite)*Ease(t,1.9f,2.0f);return p+SZ*(8.5f*MathF.Pow(Ease(t,2.7f,3.0f),1.5f));}
            return p+SZ*(.7f*Ease(t,1.86f,2.02f)*(1-Ease(t,2.08f,2.16f))+.5f*Ease(t,2.2f,2.28f))+SZ*(5.4f*MathF.Pow(Ease(t,2.6f,2.98f),1.5f));}
        Basis Lean(float t)=>new Basis(cam,.16f*MathF.Sin(t*6)+(up?.42f*MathF.Sin((t-1.9f)*17)*Ease(t,1.9f,2.0f)*(1-Ease(t,2.6f,2.8f)):0))*new Basis(x,.3f+.2f*MathF.Sin(t*5));
        var o=first;var hub=f.Hub("Control bar",o);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}var fore=x.Cross(SZ).Normalized();
        P(ThreeSlab(f,"Long bar",o,fore,SZ.Cross(fore),[new(-1.15f,-.13f),new(-.95f,-.2f),new(.95f,-.2f),new(1.2f,-.1f),new(1.2f,.1f),new(.95f,.2f),new(-.95f,.2f),new(-1.15f,.13f)],.2f,new Color("6b3a2a"),Surface.Mint,.05f));P(ThreeSlab(f,"Cross bar",o+SZ*.16f+fore*.35f,x,fore,[new(-1.25f,-.1f),new(-1.0f,-.18f),new(1.0f,-.18f),new(1.25f,-.1f),new(1.25f,.1f),new(1.0f,.18f),new(-1.0f,.18f),new(-1.25f,.1f)],.2f,new Color("8c4a30"),Surface.Mint,.05f));P(ThreeSlab(f,"Tail bar",o+SZ*.14f-fore*.7f,x,fore,ThreeBoxed(1.3f,.26f),.18f,new Color("8c4a30"),Surface.Mint,.05f));P(ThreeSpun(f,"Bar boss",o+SZ*.26f+fore*.35f,SZ,[(0,0),(.27f,0),(.2f,.12f),(.1f,.3f),(0,.34f)],14,ThreeMournBrass,Surface.Mint));P(f.Ovoid("Boss coal",o+SZ*.62f+fore*.35f,SZ,.26f,.3f,ThreeMournEmber,Surface.Mint));
        // Five hot threads: two from the cross bar, two from the tail, one from the nose.
        Vector3[] hook=[x*1.18f+fore*.35f+SZ*.1f,-x*1.18f+fore*.35f+SZ*.1f,x*.58f-fore*.7f+SZ*.08f,-x*.58f-fore*.7f+SZ*.08f,fore*1.12f];Vector3[] join=[x*.42f+SZ*1.3f,-x*.42f+SZ*1.25f,x*.3f+SZ*.55f,-x*.3f+SZ*.5f,SZ*1.95f];float dz=HcCrown(c,foe).Z-HcFoot(c,foe).Z;foreach(var h in hook)P(ThreeSpun(f,"Thread eye",o+h,SZ,[(.05f,-.09f),(.12f,-.06f),(.12f,.06f),(.05f,.09f)],10,ThreeMournBrass,Surface.Mint));
        for(int i=0;i<5;i++){int k=i;Vector3 Top(float t)=>Way(t)+Lean(t)*hook[k];Vector3 End(float t){var hang=Top(t)-SZ*(1.5f+.18f*(k%3))+x*(.22f*MathF.Sin(t*7+k*2));var onFoe=HcFoot(c,foe)+join[k]*(dz/2.0f)+cam*.3f;float hold=Ease(t,1.42f+.02f*k,1.58f)*(1-Ease(t,1.74f,1.84f));if(!up)hold=MathF.Max(hold*0+Ease(t,1.42f+.02f*k,1.58f)*(1-Ease(t,2.34f,2.5f)),0);var p=hang.Lerp(onFoe,hold);if(up){float grip=Ease(t,1.88f+.015f*k,1.98f)*(1-Ease(t,2.66f,2.76f));var limb=g+ThreeBorrowedStep(t,g,there,bite)+x*(join[k].Dot(x)*1.5f)+SZ*(k==4?1.25f:.95f)+(k==4?(there-g).Normalized()*.8f:Vector3.Zero);p=p.Lerp(limb,grip);}return p;}
            ThreeTube(f,"Ember thread",20,6,(u,t)=>Top(t).Lerp(End(t),u)+x*(.1f*MathF.Sin(u*MathF.PI)*MathF.Sin(t*13+k)),(u,t)=>.045f+.03f*Crest(Math.Clamp((t-1.56f)/.2f-u*.2f,0,1)),ThreeMatter(new("c0341a"),new("ff9a3a"),new("fff0b0"),1,.9f,new(1,10),new(0,-4),.62f),.03f,3.04f,0,0);var bead=f.Hub("Thread cuff",o);ThreeMove(bead,End,t=>Lean(t));On(ThreeSpun(f,"Hot cuff",o,SZ,[(.07f,-.1f),(.17f,-.07f),(.17f,.07f),(.07f,.1f),(.07f,-.1f)],12,ThreeMournEmber,Surface.Mint),bead).Natural=true;}
        HcBurst(c,HcWorld(foe,.45f),1.6f,2.8f,1);Slivers(f,HcChest(c,foe)+cam*.3f,SX+SZ*.5f,1.8f,10,ThreeMournEmber,1.61f,.12f);
        if(up){ThreeBorrowed(c,dead,foe,1.94f,bite);Slivers(f,HcChest(c,foe)+cam*.3f,SX-SZ*.5f,1.5f,8,ThreeMournBone,bite,.13f);HcBurst(c,HcWorld(foe,.4f),bite,1.9f,0);}
        else{ThreeFlinch(c,foe,2.16f,.08f);Slivers(f,HcChest(c,foe)+cam*.3f,SX+SZ*.5f,2.1f,13,ThreeMournEmber,2.16f,.13f);HcBurst(c,HcWorld(foe,.45f),2.16f,2.8f,1);}
        return 1.24f;
    }

    // ── Velis · the spirit board ─────────────────────────────────────────────
    float ThreePlanchette(Casting c)
    {
        c.Beats(.5f,1.3f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int foe=s.Foes[0];bool up=!s.Off;int dead=up?s.Pick:-1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,_,_)=ThreeRank(c,s.Allies);float bite=2.34f;
        var desk=mid-flat*3.3f+x*.5f;Vector3 Sunk(float t)=>-SZ*(1.6f*(1-Ease(t,.02f,.34f))+1.8f*MathF.Pow(Ease(t,2.6f,2.98f),1.4f));Basis Tilt=new(x,.34f);var board=f.Hub("Spirit board",desk+SZ*.75f);ThreeMove(board,t=>desk+SZ*.75f+Sunk(t),_=>Tilt);var d0=desk+SZ*.75f;Piece B(Piece p){On(p,board).Natural=true;return p;}
        B(ThreeSlab(f,"Board",d0,x,flat*-1,[new(-2.1f,-.8f),new(-1.8f,-1.1f),new(1.8f,-1.1f),new(2.1f,-.8f),new(2.1f,.8f),new(1.8f,1.1f),new(-1.8f,1.1f),new(-2.1f,.8f)],.22f,ThreeMournInk.Lightened(.1f),Surface.Mint,.07f));B(ThreeSlab(f,"Board inlay",d0+SZ*.1f,x,flat*-1,[new(-1.88f,-.7f),new(-1.68f,-.92f),new(1.68f,-.92f),new(1.88f,-.7f),new(1.88f,.7f),new(1.68f,.92f),new(-1.68f,.92f),new(-1.88f,.7f)],.08f,new Color("2f6fa8"),Surface.Mint,.02f));
        Vector3 On2(float a,float b)=>d0+x*a-flat*b+SZ*.16f;B(ThreeSpun(f,"Sun",On2(-1.45f,.52f),SZ,[(0,0),(.24f,0),(.2f,.06f),(0,.08f)],16,ThreeMournBrass,Surface.Mint));for(int i=0;i<8;i++){float a=i*MathF.PI/4;var r=x*MathF.Cos(a)+flat*MathF.Sin(a);B(f.Limb("Sun ray",On2(-1.45f,.52f)+r*.28f,On2(-1.45f,.52f)+r*.42f,.07f,ThreeMournBrass,Surface.Mint));}B(ThreeSlab(f,"Moon",On2(1.45f,.52f)+SZ*.02f,x,flat*-1,[new(-.02f,-.3f),new(.24f,-.18f),new(.32f,.04f),new(.22f,.26f),new(0,.34f),new(.1f,.14f),new(.12f,0),new(.08f,-.14f)],.08f,ThreeMournBone,Surface.Mint,.02f));
        for(int row=0;row<2;row++)for(int i=0;i<9;i++){float a=(i-4)*.32f;var at=On2(a*(1.05f+.06f*row),.12f-.44f*row+.3f*MathF.Cos(a*.8f)*1f-.1f);B(ThreeSlab(f,"Board rune",at,x,flat*-1,(i+row)%3==0?[new(-.07f,-.12f),new(.07f,-.12f),new(.02f,.13f)]:(i+row)%3==1?ThreeBoxed(.06f,.24f):[new(-.09f,-.1f),new(-.02f,-.1f),new(.09f,.1f),new(.02f,.12f)],.06f,ThreeMournBone,Surface.Mint,.01f));}
        // The heart-shaped pointer: three legs, a sea-glass lens. It spells, strikes with its point, then sets its lens over the one who fell.
        var onBoard=d0+SZ*.62f;var hit=HcChest(c,foe)+(HcChest(c,c.Who.Id)-HcChest(c,foe)).Normalized()*.75f;var g=up?HcFoot(c,dead):Vector3.Zero;var there=HcFoot(c,foe);if(up)there+=(g-there).Normalized()*1.45f;var guard=g+SZ*2.2f-flat*.4f;
        Vector3 Spell(float t){float q=Ease(t,.44f,.62f),r=Ease(t,.68f,.88f),w=Ease(t,.94f,1.12f);return x*(-1.25f*q+2.5f*r-1.25f*w)-flat*(.42f*q-.1f*r-.7f*w);}
        Vector3 Way(float t){var p=onBoard+Sunk(MathF.Min(t,1.3f))+Spell(t);var b=onBoard+Spell(2);p=p.Lerp(hit,MathF.Pow(Math.Clamp((t-1.3f)/.3f,0,1),1.6f))+SZ*(.9f*Crest(Math.Clamp((t-1.3f)/.3f,0,1)));if(up){p=p.Lerp(guard,Ease(t,1.68f,1.96f))+SZ*(1.0f*Crest(Math.Clamp((t-1.68f)/.28f,0,1)));return p+(-flat*.6f)*Ease(t,2.66f,2.9f)-SZ*(3.6f*MathF.Pow(Ease(t,2.66f,3.02f),1.5f));}
            float pull=Ease(t,1.7f,1.96f)*(1-MathF.Pow(Math.Clamp((t-2.02f)/.14f,0,1),2));return p+((b-hit).Normalized()*1.5f+SZ*.5f)*pull+ThreeLoose(t,2.4f,.44f,-x,4.6f);}
        var road=(hit-onBoard);var yaw=(road-SZ*road.Z).Normalized();Basis Lean(float t){var fwd=-flat;float q=Ease(t,1.24f,1.4f)*(up?1-Ease(t,1.7f,1.9f):1);var a=fwd.Lerp(yaw,q).Normalized();var n=(SZ+cam*(up?.9f*Ease(t,1.76f,1.96f):0)).Normalized();a=(a-n*a.Dot(n)).Normalized();return new Basis(a.Cross(n).Normalized(),a,n)*new Basis(SX,-.12f*q)*new Basis(SZ,.18f*MathF.Sin(t*9)*(1-Ease(t,1.2f,1.3f)));}
        var o=Vector3.Zero;var hub=f.Hub("Planchette",o);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSlab(f,"Pointer heart",o,SX,SY,[new(0,1.15f),new(-.42f,.55f),new(-.78f,.05f),new(-.8f,-.35f),new(-.52f,-.66f),new(-.18f,-.62f),new(0,-.46f),new(.18f,-.62f),new(.52f,-.66f),new(.8f,-.35f),new(.78f,.05f),new(.42f,.55f)],.2f,new Color("b87a4a"),Surface.Mint,.06f));P(ThreeSpun(f,"Lens rim",o,SZ,[(.32f,-.16f),(.46f,-.12f),(.46f,.12f),(.32f,.16f),(.32f,-.16f)],24,ThreeMournBrass,Surface.Mint));P(f.Ovoid("Sea lens",o,SZ,.66f,.26f,new Color("8fe0ff"),Surface.Mint));P(ThreeSpun(f,"Point cap",o+SY*.8f,SY,[(.0f,-.02f),(.17f,0),(.1f,.24f),(0,.44f)],8,ThreeMournBrass,Surface.Mint));foreach(var leg in new[]{new Vector3(-.52f,-.3f,0),new Vector3(.52f,-.3f,0),new Vector3(0,.72f,0)}){P(f.Limb("Pointer leg",o+leg,o+leg-SZ*.36f,.12f,ThreeMournBone,Surface.Mint));P(f.Ovoid("Leg ball",o+leg-SZ*.4f,SZ,.18f,.18f,ThreeMournBrass,Surface.Mint));}foreach(float e in new[]{-1f,1f})P(f.Ovoid("Heart stud",o+new Vector3(.5f*e,.08f,.12f),SZ,.14f,.1f,ThreeMournSea,Surface.Mint));
        foreach(var (at,where) in new[]{(.62f,On2(-1.25f,.42f)),(.88f,On2(1.25f,.32f)),(1.12f,On2(0,-.38f))})Brief(f.Light("Answered",where+SZ*.7f+cam*.2f,1.3f,ThreeMournSea,Surface.Starburst,.8f),at,.16f);HcWake(f,"Pointer wake",u=>(onBoard+Spell(2)).Lerp(hit,u)+SZ*(3.6f*u*(1-u)),1.32f,.28f,12,.42f,new("d8f6ff"),ThreeMournSea);
        HcBurst(c,HcWorld(foe,.45f),1.6f,3.1f,1);Slivers(f,hit,SX+SZ*.5f,1.9f,11,ThreeMournSea,1.61f,.12f);
        if(up){ThreeBorrowed(c,dead,foe,1.98f,bite);Brief(f.Light("Lens lit",guard+cam*.4f,2.4f,ThreeMournSea,Surface.Starburst,.95f),1.96f,.24f);ThreeTube(f,"Lens beam",18,12,(u,t)=>Way(t).Lerp(g+SZ*.4f+ThreeBorrowedStep(t,g,there,bite)*Ease(t,bite-.3f,bite-.2f),u*Ease(t,1.96f,2.06f)),(u,t)=>(.2f+.34f*u)*(1-Ease(t,2.12f,2.24f))+.001f,ThreeMatter(new("2a7ac8"),new("9fe8ff"),Colors.White,.42f,.7f,new(3,4),new(0,-3),.7f),1.96f,2.26f,0,0);
            Slivers(f,HcChest(c,foe)+cam*.3f,SX-SZ*.5f,2.2f,15,new Color("fff0a8"),bite,.16f);Brief(f.Light("Clean bite",HcChest(c,foe)+cam*.5f,3.4f,new Color("ffe27a"),Surface.Starburst,1),bite,.2f);HcBurst(c,HcWorld(foe,.4f),bite,2.6f,1);}
        else{ThreeFlinch(c,foe,2.16f,.08f);Slivers(f,hit,SX+SZ*.5f,2.1f,13,ThreeMournSea,2.16f,.13f);HcBurst(c,HcWorld(foe,.45f),2.16f,2.9f,1);}
        return 1.3f;
    }

    // ── Arvik · the stethoscope ──────────────────────────────────────────────
    float ThreeStethoscope(Casting c)
    {
        c.Beats(.5f,1.26f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];bool up=!s.Off;int dead=up?s.Pick:-1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,_,_)=ThreeRank(c,s.Allies);float bite=2.3f;
        // A brass Y hangs over the row. One hose runs to the necromancer, one to the dead, the third ends in the listening disc.
        var knot=mid-flat*2.4f+SZ*2.7f;Vector3 Knot(float t)=>knot+SZ*(3.8f*(1-Ease(t,.03f,.44f))+.1f*MathF.Sin(t*4)+7f*MathF.Pow(Ease(t,2.7f,3.0f),1.5f));var me=HcChest(c,id)+x*.35f+cam*.3f;var g=up?HcFoot(c,dead):Vector3.Zero;var there=HcFoot(c,foe);if(up)there+=(g-there).Normalized()*1.45f;var press=HcChest(c,foe)+(HcChest(c,id)-HcChest(c,foe)).Normalized()*.42f+cam*.3f;var idle=knot+x*1.0f-SZ*1.0f-flat*.6f;
        Vector3 Disc(float t){var p=idle+Knot(t)-knot+x*(.2f*MathF.Sin(t*5))+SZ*(.1f*MathF.Sin(t*7));p=p.Lerp(press,MathF.Pow(Math.Clamp((t-1.26f)/.34f,0,1),1.7f))+SZ*(.8f*Crest(Math.Clamp((t-1.26f)/.34f,0,1)));if(!up)p+=(press-HcChest(c,foe)).Normalized()*(1.2f*Ease(t,1.72f,1.96f)*(1-MathF.Pow(Math.Clamp((t-2.02f)/.14f,0,1),2)));float off=Ease(t,2.56f,2.76f);return p.Lerp(Knot(t)-SZ*1.3f+x*.4f,off);}
        Vector3 Mine(float t)=>(Knot(t)-x*.8f-SZ*1.1f).Lerp(me,Ease(t,.5f,.74f)*(1-Ease(t,2.72f,2.84f)));Vector3 Theirs(float t){var hang=Knot(t)+x*.9f-SZ*1.0f+flat*.4f;return up?hang.Lerp(g+SZ*.55f+cam*.2f+ThreeBorrowedStep(t,g,there,bite)*(1-Ease(t,2.12f,2.16f)),Ease(t,1.62f,1.8f)*(1-Ease(t,2.02f,2.16f))):hang;}
        Vector3 Hose(Vector3 a,Vector3 b,float u,float sag)=>a.Lerp(b,u)-SZ*(sag*4*u*(1-u));
        // A heartbeat is a bulge that runs through the hose. Steal beats go from the foe to the living end, the wake-up beat to the dead one.
        float Beat(float u,float t,float go,float span){float q=(t-go)/span;return q<-.1f||q>1.1f?0:MathF.Exp(-MathF.Pow((u-q)/.08f,2));}
        var rubber=ThreeMatter(new("1c6a50"),new("54d8a0"),new("eafff2"),1,.35f,new(2,12),new(0,-2),.82f);
        ThreeTube(f,"Disc hose",40,9,(u,t)=>Hose(Disc(t),Knot(t),u,.55f*(1-Ease(t,1.4f,1.6f))+.12f),(u,t)=>.09f+.15f*(Beat(u,t,1.62f,.16f)+(up?Beat(u,t,2.34f,.12f)+Beat(u,t,2.42f,.12f)+Beat(u,t,2.5f,.12f):Beat(u,t,2.18f,.16f))),rubber,.03f,3.06f,0,0);
        ThreeTube(f,"Living hose",40,9,(u,t)=>Hose(Knot(t),Mine(t),u,.4f),(u,t)=>.09f+.15f*(up?Beat(u,t,2.46f,.14f)+Beat(u,t,2.54f,.14f)+Beat(u,t,2.62f,.14f):0),rubber,.03f,3.06f,0,0);
        ThreeTube(f,"Dead hose",40,9,(u,t)=>Hose(Knot(t),Theirs(t),u,.4f),(u,t)=>.09f+.15f*(up?Beat(u,t,1.78f,.14f):0),rubber,.03f,3.06f,0,0);
        var y0=f.Hub("Brass knot",knot);ThreeMove(y0,Knot,t=>new Basis(cam,.12f*MathF.Sin(t*4)));Piece Y(Piece p){On(p,y0).Natural=true;return p;}Y(f.Ovoid("Knot ball",knot,SZ,.5f,.5f,ThreeMournBrass,Surface.Mint));Y(f.Limb("Knot arm",knot,knot-x*.45f-SZ*.35f,.2f,ThreeMournBrass,Surface.Mint));Y(f.Limb("Knot arm",knot,knot+x*.45f-SZ*.35f,.2f,ThreeMournBrass,Surface.Mint));Y(ThreeSlab(f,"Knot skull",knot+cam*.26f+SZ*.04f,x,SZ,ThreeOval(.2f,.2f,12,0),.16f,ThreeMournBone,Surface.Mint,.05f));foreach(float e in new[]{-1f,1f})Y(f.Ovoid("Knot eye",knot+cam*.36f+SZ*.03f+x*(.08f*e),cam,.09f,.06f,ThreeMournInk,Surface.Mint));
        var face=(HcChest(c,foe)-HcChest(c,id)).Normalized();var disc=f.Hub("Listening disc",idle);ThreeMove(disc,Disc,t=>new Basis(SZ,.5f*MathF.Sin(t*5)*(1-Ease(t,1.26f,1.4f))),t=>1);Piece D(Piece p){On(p,disc).Natural=true;return p;}var back=(-face+cam*.55f).Normalized();
        D(ThreeSpun(f,"Disc body",idle,back,[(0,-.2f),(.58f,-.2f),(.66f,-.1f),(.64f,.06f),(.44f,.16f),(.2f,.22f),(.16f,.4f),(0,.42f)],28,new Color("d6deee"),Surface.Mint));D(ThreeSpun(f,"Disc gold rim",idle-back*.12f,back,[(.56f,-.08f),(.72f,-.05f),(.72f,.05f),(.56f,.08f),(.56f,-.08f)],28,ThreeMournBrass,Surface.Mint));var hx=SZ.Cross(back).Normalized();var hy=back.Cross(hx).Normalized();D(ThreeSlab(f,"Disc heart",idle+back*.2f-hy*.0f+hx*.0f,hx,hy,[new(0,-.32f),new(.3f,.02f),new(.29f,.22f),new(.14f,.3f),new(0,.18f),new(-.14f,.3f),new(-.29f,.22f),new(-.3f,.02f)],.18f,ThreeMournGreen,Surface.Mint,.05f));
        foreach(var (end,name) in new[]{((Func<float,Vector3>)Mine,"Living"),(Theirs,"Dead")}){var plug=f.Hub(name+" earpiece",knot);ThreeMove(plug,end,t=>new Basis(cam,.2f*MathF.Sin(t*6)));On(f.Ovoid("Ear bulb",knot,SZ,.34f,.4f,name=="Dead"?ThreeMournViolet:ThreeMournBone,Surface.Mint),plug).Natural=true;On(ThreeSpun(f,"Ear collar",knot+SZ*.18f,SZ,[(.06f,-.07f),(.17f,-.05f),(.17f,.05f),(.06f,.07f)],12,ThreeMournBrass,Surface.Mint),plug).Natural=true;}
        HcBurst(c,HcWorld(foe,.45f),1.6f,2.7f,1);Slivers(f,press,SX+SZ*.5f,1.7f,9,ThreeMournGreen,1.61f,.12f);
        if(up){Brief(f.Light("First beat",g+SZ*.7f+cam*.5f,2.6f,ThreeMournGreen,Surface.Starburst,.95f),1.92f,.2f);ThreeBorrowed(c,dead,foe,1.94f,bite);HcBurst(c,HcWorld(foe,.4f),bite,1.9f,0);Slivers(f,HcChest(c,foe)+cam*.3f,SX-SZ*.5f,1.5f,8,ThreeMournBone,bite,.13f);
            Brief(f.Light("Beats kept",me+cam*.3f,2f,ThreeMournGreen,Surface.Starburst,.85f),2.64f,.2f);
            if(s.Improved){int next=s.Allies.First(a=>a!=id);var arc=HcLob(knot,HcChest(c,next),.5f);ThreePuff(f,"Shared beat",t=>arc(Math.Clamp((t-2.56f)/.2f,0,1)),t=>.24f*Ease(t,2.54f,2.6f)*(1-Ease(t,2.76f,2.84f))+.001f,3,rubber,2.54f,2.85f);}}
        else{ThreeFlinch(c,foe,2.16f,.08f);Slivers(f,press,SX+SZ*.5f,2.0f,12,ThreeMournGreen,2.16f,.13f);HcBurst(c,HcWorld(foe,.45f),2.16f,2.7f,1);}
        return 1.26f;
    }

    // ── Ossa · the roll of linen ─────────────────────────────────────────────
    float ThreeLinenRoll(Casting c)
    {
        c.Beats(.5f,1.28f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];bool up=!s.Off;int dead=up?s.Pick:-1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,_,_)=ThreeRank(c,s.Allies);float bite=2.32f;
        var o=mid-flat*2.7f+SZ*1.75f;Vector3 Way(float t)=>o+SZ*(.12f*MathF.Sin(t*5)-3.9f*(1-Ease(t,.03f,.42f))+.35f*Crest(Math.Clamp((t-1.2f)/.26f,0,1)))-SZ*(4.2f*MathF.Pow(Ease(t,2.66f,3.02f),1.4f));float Turned(float t)=>-3*t-14*Ease(t,1.28f,1.6f)-9*Ease(t,1.66f,2.5f);var axle=(x*.8f+flat*.6f).Normalized();var side=SZ.Cross(axle).Normalized();
        Color cloth=new("fff3da"),shade=new("e8cf9c");var hub=f.Hub("Linen roll",o);ThreeMove(hub,Way,t=>new Basis(axle,Turned(t)));Piece P(Piece p){On(p,hub).Natural=true;return p;}float half=.62f;
        P(ThreeSpun(f,"Wound linen",o-axle*half,axle,[(.2f,0),(.84f,0),(.9f,.06f),(.9f,half*2-.06f),(.84f,half*2),(.2f,half*2)],26,cloth,Surface.Mint));for(int i=0;i<3;i++)foreach(float e in new[]{-1f,1f})P(ThreeSpun(f,"Winding edge",o+axle*(e*(half+.01f)),axle*e,[(.34f+.18f*i,-.02f),(.42f+.18f*i,-.02f),(.42f+.18f*i,.035f),(.34f+.18f*i,.035f),(.34f+.18f*i,-.02f)],24,shade,Surface.Mint));foreach(float e in new[]{-1f,1f}){P(ThreeSpun(f,"Roll cap",o+axle*(e*half),axle*e,[(0,-.1f),(.26f,-.1f),(.3f,.1f),(.16f,.2f),(.2f,.34f),(0,.4f)],14,ThreeMournBrass,Surface.Mint));}for(int i=0;i<5;i++){float a=i*MathF.Tau/5;var r=SZ*MathF.Cos(a)+side*MathF.Sin(a);P(ThreeSlab(f,"Grave token",o+r*.93f,axle,r.Cross(axle),ThreeOval(.18f,.22f,10,0),.08f,ThreeMournBrass,Surface.Mint,.02f));}
        // One long end cracks at the foe. The strip is a real width of cloth with a twist in it.
        ShaderMaterial linen()=>ThreeMatter(new("d9b878"),new("fff0d0"),Colors.White,1,.2f,new(4,30),new(0,-1.2f),.86f,0,0,.1f);
        void Strip(string name,Func<float,float,Vector3> way,float wide,float at,float end)=>ThreeLoft(f,name,6,44,(u,v,t)=>{var p=way(v,t);var d=(way(MathF.Min(1,v+.02f),t)-way(MathF.Max(0,v-.02f),t));d=d.LengthSquared()<1e-7f?x:d.Normalized();var n=d.Cross(cam);n=n.LengthSquared()<1e-5f?SZ:n.Normalized();var tw=(n*MathF.Cos(v*5-t*4)*.35f+n*.65f).Normalized();return p+tw*((u-.5f)*wide)+cam*(.05f*MathF.Sin(u*MathF.PI));},linen(),at,end,0,0);
        var chest=HcChest(c,foe)+cam*.3f;void Crack(string name,float go,float land)=>Strip(name,(v,t)=>{var a=Way(t)+side*-.2f+SZ*.8f;float outq=MathF.Pow(Math.Clamp((t-go)/(land-go),0,1),1.5f)*(1-Ease(t,land+.08f,land+.3f));var b=a.Lerp(chest,outq);var bow=SZ*((1.5f*(1-outq)+.35f)*4*v*(1-v)*outq);return a.Lerp(b,v)+bow+x*(.4f*MathF.Sin(v*8-t*16)*(1-v)*v*3*outq*(1-Ease(t,land-.06f,land)));},.46f,go,land+.32f);
        Crack("Whipped linen",1.28f,1.6f);HcBurst(c,HcWorld(foe,.45f),1.6f,2.9f,1);Slivers(f,chest,SX+SZ*.5f,2.0f,12,new Color("fff2c0"),1.61f,.13f);
        if(up){var g=HcFoot(c,dead);var there=HcFoot(c,foe);there+=(g-there).Normalized()*1.45f;var lay=(HcFoot(c,foe)-g).Normalized();var across=SZ.Cross(lay);
            Vector3 Beast(float t)=>g+ThreeBorrowedStep(t,g,there,bite)+SZ*(.45f+.35f*Ease(t,1.94f,2.08f)*(1-Ease(t,2.74f,2.9f)));Strip("Leading strip",(v,t)=>(Way(t)+SZ*.5f).Lerp(Beast(t),MathF.Min(v,Ease(t,1.66f,1.84f)))-SZ*(.4f*4*v*(1-v)),.4f,1.66f,2.06f);
            // Three turns of cloth hold the dead limbs together while they are borrowed.
            for(int i=0;i<4;i++){int k=i;float at=1.8f+.05f*i;ThreeLoft(f,"Body wrap",30,5,(u,v,t)=>{float a=u*MathF.Tau*Ease(t,at,at+.14f)+k;float r=.62f-.05f*k+.05f*MathF.Sin(a*3+k);float slack=1+1.1f*Ease(t,2.7f,2.9f);return Beast(t)+lay*(-.75f+.5f*k+(v-.5f)*.3f+.16f*MathF.Sin(a))+across*(r*slack*MathF.Cos(a))+SZ*(MathF.Max(-.42f,r*MathF.Sin(a)*.85f)-.9f*Ease(t,2.7f,2.92f));},linen(),at,2.94f,0,0);}
            ThreeBorrowed(c,dead,foe,1.96f,bite);HcBurst(c,HcWorld(foe,.4f),bite,1.9f,0);Slivers(f,chest,SX-SZ*.5f,1.5f,8,ThreeMournBone,bite,.13f);}
        else{Crack("Second crack",1.98f,2.16f);ThreeFlinch(c,foe,2.16f,.08f);Slivers(f,chest,SX+SZ*.5f,2.2f,14,new Color("fff2c0"),2.16f,.13f);HcBurst(c,HcWorld(foe,.45f),2.16f,2.9f,1);}
        // The rest of the cloth is woven into a small stiff screen in front of each one covered, fastened with a grave token.
        var cover=up?ThreeAcross(c,s.Allies):[id];for(int n=0;n<cover.Length;n++){int m=cover[n],q=n;float at=2.42f+.05f*n;var stand=HcFoot(c,m)+flat*.95f+SZ*.62f+x*.25f;var px=(x*.94f+flat*-.2f).Normalized();var pn=px.Cross(SZ)*-1;pn=pn.Dot(cam)<0?-pn:pn;var pane=f.Hub("Linen screen",stand);ThreeMove(pane,t=>stand-SZ*(1.9f*MathF.Pow(Ease(t,2.8f,2.96f),1.4f)),t=>new Basis(px,-.12f));
            for(int i=0;i<4;i++)for(int h=0;h<2;h++){float w=(i-1.5f)*.27f;bool flatways=h==0;float born=at+.025f*(i+h*3);var from=(flatways?px*-1.4f:SZ*1.6f);var strip=f.Hub("Woven strip",stand);On(strip,pane);strip.Animate=(p,t)=>{float g=Ease(t,born,born+.12f);p.Node.Position=from*(1-g);p.Node.Scale=Vector3.One*(t<born?.001f:1);};On(ThreeSlab(f,"Screen band",stand+(flatways?SZ*w:px*w)+pn*((i%2==0)==flatways?.05f:-.02f),flatways?px:SZ,flatways?SZ:px,ThreeBoxed(1.2f,.22f),.07f,i%2==0?cloth:shade,Surface.Mint,.02f),strip).Natural=true;}
            var stud=ThreeSpun(f,"Screen token",stand+pn*.1f,pn,[(0,0),(.25f,0),(.25f,.06f),(.14f,.13f),(0,.16f)],14,ThreeMournBrass,Surface.Mint);On(stud,pane).Natural=true;Late(stud,at+.2f);Brief(f.Light("Token set",stand+pn*.3f,1.6f,new Color("ffe9a8"),Surface.Starburst,.9f),at+.22f,.16f);}
        return 1.28f;
    }

    // ── Nyrell · the syringe ─────────────────────────────────────────────────
    float ThreeSyringe(Casting c)
    {
        c.Beats(.5f,1.28f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];bool up=!s.Off,kill=s.Improved;int dead=up?s.Pick:-1;int prey=kill?s.Foes[1]:foe;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();float bite=2.36f;
        var me=HcChest(c,id)+cam*.35f;var hit=HcChest(c,foe)+cam*.3f;var g=up?HcFoot(c,dead):Vector3.Zero;var limb=g+SZ*.5f+cam*.2f;
        // Needle tip and pointing direction are scripted; the barrel hangs behind them. Local frame: the needle runs along +x.
        var d0=(-x*.75f-SZ*.65f).Normalized();var d1=(hit-me).Normalized();var d2=(-x*.35f-SZ*.95f).Normalized();
        Vector3 Tip(float t){var draw=me+(-d0)*.05f;var p=(draw-d0*2.2f+SZ*2.6f*(1-Ease(t,.03f,.3f))).Lerp(draw,Ease(t,.3f,.44f));var aim=me+x*1.6f+SZ*1.2f;p=p.Lerp(aim,Ease(t,.94f,1.2f));p=p.Lerp(hit,MathF.Pow(Math.Clamp((t-1.28f)/.32f,0,1),1.8f));if(up){p=p.Lerp(limb-d2*1.0f+SZ*.6f,Ease(t,1.7f,1.9f));p=p.Lerp(limb,Ease(t,1.9f,1.98f));p-=d2*(2.0f*Ease(t,2.1f,2.3f));if(kill)p-=Vector3.Zero;}else p-=d1*(.8f*Ease(t,1.74f,1.94f)*(1-MathF.Pow(Math.Clamp((t-2.04f)/.12f,0,1),2)));return p+(up?SZ*(4.6f*MathF.Pow(Ease(t,2.66f,3.02f),1.5f)):ThreeLoose(t,2.5f,.44f,-x,4.4f));}
        Vector3 Dir(float t){var d=d0.Lerp(d1,Ease(t,.94f,1.2f)).Normalized();return up?d.Lerp(d2,Ease(t,1.7f,1.9f)).Normalized():d;}
        Basis Pose(float t){var d=Dir(t);var n=(cam-d*cam.Dot(d)).Normalized();return new Basis(d,n.Cross(d).Normalized(),n);}
        // The glass shows what it holds: filled from the necromancer, half into the foe, half into the dead.
        float Fill(float t)=>.04f+.96f*Ease(t,.48f,.9f)-(up?.5f:.45f)*Ease(t,1.6f,1.7f)-(up?.48f*Ease(t,1.98f,2.1f):.52f*Ease(t,2.16f,2.26f));
        var o=Vector3.Zero;var hub=f.Hub("Syringe",o);ThreeMove(hub,Tip,Pose);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Needle",o-SX*.95f,SX,[(.0f,0),(.07f,0),(.055f,.7f),(0,.98f)],10,new Color("e4e9f8"),Surface.Mint));P(ThreeSpun(f,"Needle hub",o-SX*1.25f,SX,[(0,0),(.26f,0),(.24f,.12f),(.12f,.22f),(.12f,.36f),(0,.38f)],14,ThreeMournBrass,Surface.Mint));P(ThreeSpun(f,"Glass barrel",o-SX*2.75f,SX,[(.36f,0),(.36f,1.5f),(.2f,1.58f)],22,new Color("cfe4ff"),Surface.Mint,.24f));foreach(float a in new[]{-2.75f,-2.0f,-1.27f})P(ThreeSpun(f,"Barrel band",o+SX*a,SX,[(.34f,-.07f),(.43f,-.05f),(.43f,.05f),(.34f,.07f),(.34f,-.07f)],22,ThreeMournBrass,Surface.Mint));foreach(float e in new[]{-1f,1f}){P(ThreeSpun(f,"Finger ring",o+new Vector3(-2.8f,.62f*e,0),SZ,[(.16f,-.06f),(.27f,-.05f),(.27f,.05f),(.16f,.06f),(.16f,-.06f)],18,ThreeMournBrass,Surface.Mint));}for(int i=0;i<5;i++)P(f.Limb("Barrel mark",o+new Vector3(-2.55f+.26f*i,-.12f,.36f),o+new Vector3(-2.55f+.26f*i,.12f,.36f),.045f,ThreeMournInk,Surface.Mint));
        var rod=f.Hub("Plunger",o);On(rod,hub);rod.Animate=(p,t)=>p.Node.Position=-SX*(1.32f*Fill(t));On(f.Limb("Plunger rod",o-SX*1.42f,o-SX*3.05f,.12f,ThreeMournIron,Surface.Mint),rod).Natural=true;On(ThreeSpun(f,"Plunger seal",o-SX*1.44f,SX,[(0,-.06f),(.33f,-.06f),(.33f,.06f),(0,.06f)],18,ThreeMournInk,Surface.Mint),rod).Natural=true;On(ThreeSpun(f,"Thumb ring",o-SX*3.24f,SZ,[(.17f,-.06f),(.28f,-.05f),(.28f,.05f),(.17f,.06f),(.17f,-.06f)],18,ThreeMournBrass,Surface.Mint),rod).Natural=true;
        var blood=ThreeMatter(new("6a1a9a"),new("e04aa8"),new("ffd0f0"),1,.55f,new(4,6),new(.6f,-1.6f),.76f);ThreeTube(f,"Drawn life",12,16,(u,t)=>Tip(t)+Pose(t)*(-SX*(1.3f+1.28f*Fill(t)*u)),(u,t)=>.3f,blood,.4f,up?2.12f:2.28f,0,0);
        Brief(f.Light("Price drawn",me+cam*.2f,1.5f,ThreeMournRose,Surface.Starburst,.85f),.48f,.2f);
        HcBurst(c,HcWorld(foe,.45f),1.6f,3.0f,1);Slivers(f,hit,SX+SZ*.5f,1.9f,11,new Color("ff8ad8"),1.61f,.12f);
        for(int i=0;i<7;i++){int k=i;float a=i*2.4f;var way=x*MathF.Cos(a)+SZ*(.4f+MathF.Sin(a)*.6f);foreach(float at in up?new[]{1.62f}:new[]{1.62f,2.18f}){float go=at;var p0=HcChest(c,foe);ThreePuff(f,"Violet burst",t=>{float q=MathF.Max(0,t-go);return p0+way*(1.9f*(1-MathF.Exp(-q*5)))-SZ*(4.4f*q*q);},t=>(.22f+.05f*(k%3))*Ease(t,go,go+.05f)*(1-Ease(t,go+.35f,go+.6f))+.001f,k,blood,go,go+.62f);}}
        if(kill){ThreeFell(c,foe,1.66f);var ret=HcLob(hit,me,1.5f);ThreePuff(f,"Price returned",t=>ret(Math.Clamp((t-1.68f)/.26f,0,1)),t=>.3f*Ease(t,1.66f,1.72f)*(1-Ease(t,1.94f,2.02f))+.001f,1,blood,1.66f,2.03f);HcWake(f,"Returned trail",u=>ret(u),1.68f,.26f,9,.36f,new("ffd0f0"),ThreeMournRose);}
        if(up){Brief(f.Light("Dose",limb+cam*.4f,2.2f,ThreeMournRose,Surface.Starburst,.9f),2.04f,.2f);ThreeBorrowed(c,dead,prey,2.06f,bite);HcBurst(c,HcWorld(prey,.4f),bite,1.9f,0);Slivers(f,HcChest(c,prey)+cam*.3f,SX-SZ*.5f,1.5f,8,ThreeMournBone,bite,.13f);var a0=HcChest(c,prey);var arc=HcLob(a0,me,1.6f);for(int i=0;i<3;i++){int k=i;float go=bite+.02f+.05f*i;ThreePuff(f,"Life brought back",t=>arc(Math.Clamp((t-go)/.24f,0,1)),t=>.24f*Ease(t,go,go+.05f)*(1-Ease(t,go+.24f,go+.3f))+.001f,k,ThreeMatter(new("1f8a50"),ThreeMournGreen,Colors.White,1,.6f,new(4,5),new(0,-2),.74f),go,go+.31f);}}
        else{ThreeFlinch(c,foe,2.16f,.08f);Slivers(f,hit,SX+SZ*.5f,2.1f,13,new Color("ff8ad8"),2.16f,.13f);HcBurst(c,HcWorld(foe,.45f),2.16f,2.9f,1);}
        return 1.28f;
    }
}
