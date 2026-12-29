using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Void Terror. Things made for looking, with something behind the glass that looks back. The five books strike two foes
// and keep watching them. When both turn on the same ally the watcher answers once, and only the second of them pays.
public partial class Valley
{
    static readonly Color ThreeGazeInk=new("2b1a4a"),ThreeGazePlum=new("7a3fd0"),ThreeGazeRed=new("ff4257"),ThreeGazeAcid=new("b6f23c"),ThreeGazeBrass=new("f0b548"),ThreeGazeBone=new("f6ecd8"),ThreeGazeSea=new("49c6f0"),ThreeGazeMint=new("7ff0c0"),ThreeGazeFire=new("ff8a2a"),ThreeGazeSteel=new("c9d2ea");

    static void ThreeCastsTerror(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Void Terror:1:Gaze"]=((v,c)=>v.ThreeSpyglass(c),.06f,CastMode.Stand);
        t["catalog:Void Terror:2:Many Eyes"]=((v,c)=>v.ThreeEyeDice(c),.07f,CastMode.Stand);
        t["catalog:Void Terror:2:Night Veil"]=((v,c)=>v.ThreeNightCap(c),.08f,CastMode.Stand);
        t["book:Vorr"]=((v,c)=>v.ThreeCuckoo(c),.08f,CastMode.Stand);
        t["book:Azel"]=((v,c)=>v.ThreeSpectacles(c),.07f,CastMode.Stand);
        t["book:Duskir"]=((v,c)=>v.ThreeTapeMeasure(c),.07f,CastMode.Stand);
        t["book:Yzora"]=((v,c)=>v.ThreeMagicLantern(c),.07f,CastMode.Stand);
        t["book:Khar"]=((v,c)=>v.ThreeVenetianBlind(c),.07f,CastMode.Stand);
    }

    // One eye made of parts: ball, coloured iris, pupil and a spark, all facing `n`.
    void ThreeEyeball(Sculpt f,Func<Piece,Piece> to,Vector3 at,Vector3 n,float size,Color iris)
    {
        to(f.Ovoid("Eye white",at,n,size,size*.8f,ThreeGazeBone,Surface.Mint));to(f.Ovoid("Eye iris",at+n*(size*.27f),n,size*.62f,size*.36f,iris,Surface.Mint));to(f.Ovoid("Eye pupil",at+n*(size*.38f),n,size*.3f,size*.26f,ThreeGazeInk,Surface.Mint));to(f.Ovoid("Eye spark",at+n*(size*.47f)+SZ*(size*.13f),n,size*.13f,size*.1f,Colors.White,Surface.Mint));
    }
    // A foe takes its own turn against an ally: it lunges with its weapon and an iron shard crosses the field.
    void ThreeFoeTurn(Sculpt f,Casting c,int foe,int ally,float at,bool blocked=false,Vector3? stop=null)
    {
        void At(float t,Action act){var wait=Figures[foe].CreateTween();wait.TweenInterval(Math.Max(.01f,c.Clock.Real(t)));wait.TweenCallback(Callable.From(act));}
        At(at-.3f,()=>Play(foe,"AttackUnarmed",Math.Clamp(1.5f/Math.Max(.35f,c.K),1.2f,3.4f),.05f));At(at+.26f,()=>Play(foe,"Stand",1,.14f));
        var from=HcChest(c,foe)+HcCam(c)*.35f;var to=stop??HcChest(c,ally)+HcCam(c)*.25f;var arc=HcLob(from,to,.55f);var hub=f.Hub("Foe's shard",from);var dir=(to-from).Normalized();ThreeMove(hub,t=>arc(Math.Clamp((t-at+.2f)/.2f,0,1)),t=>new Basis(dir,t*18),t=>t<at-.2f||t>at+.02f?.001f:1);
        On(ThreeSpun(f,"Shard iron",from,dir,[(0,-.7f),(.16f,-.3f),(.22f,.1f),(0,.62f)],5,new Color("b04a5a"),Surface.Mint),hub).Natural=true;On(ThreeSpun(f,"Shard collar",from-dir*.1f,dir,[(.17f,-.05f),(.28f,-.03f),(.28f,.05f),(.17f,.07f)],5,new Color("5a2838"),Surface.Mint),hub).Natural=true;
        HcWake(f,"Shard streak",u=>arc(u),at-.2f,.2f,10,.36f,ThreeBad,new Color("8a3a46"));Slivers(f,to,SZ-dir*.5f,1.3f,6,blocked?ThreePale:ThreeBad,at,.11f);if(!blocked)ThreeFlinch(c,ally,at,.06f);
    }
    // Who struck first, who struck second, whom they struck, and whether there is only one of them.
    (int First,int Second,int Victim,int Spare,bool Alone) ThreeWatched(Casting c)
    {
        var s=ThreeStudy!;int second=s.Foes[0];bool alone=s.Foes.Length<2;int first=alone?second:s.Foes[1];var others=s.Allies.Where(a=>a!=c.Who.Id).ToArray();return (first,second,others[0],others[^1],alone);
    }
    // The two turns. Off sends the second blow at somebody else. Alone nobody takes a turn at all.
    const float ThreeFirstTurn=1.98f,ThreeSecondTurn=2.4f;
    bool ThreeFocus(Sculpt f,Casting c,bool guarded=false,Vector3? stop=null)
    {
        var s=ThreeStudy!;var (first,second,victim,spare,alone)=ThreeWatched(c);if(alone)return false;ThreeFoeTurn(f,c,first,victim,ThreeFirstTurn);ThreeFoeTurn(f,c,second,s.Off?spare:victim,ThreeSecondTurn,guarded&&!s.Off,s.Off?null:stop);return !s.Off;
    }

    // ── Gaze · the spyglass ──────────────────────────────────────────────────
    float ThreeSpyglass(Casting c)
    {
        c.Beats(.34f,.48f,.86f,1.88f);
        var f=DrillFloor(c,1.92f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var hit=HcChest(c,foe)+cam*.25f+SZ*.1f;
        var start=HcCrown(c,id)+SZ*.7f+x*1.5f;var dir=(hit-start).Normalized();float gap=(hit-start).Length();var mid=start+dir*(gap*.42f);float reach=gap*.58f-.75f;
        // The big barrel glides half way. Three smaller tubes slide out of it and the last one jabs the foe.
        Vector3 Way(float t)=>(start-SZ*(3.4f*(1-Ease(t,.02f,.3f)))).Lerp(mid,Ease(t,.3f,.56f))-dir*(.35f*Crest(Math.Clamp((t-.72f)/.24f,0,1)))-SZ*(4.4f*MathF.Pow(Ease(t,1.3f,1.84f),1.6f));float Out(float t)=>MathF.Pow(Math.Clamp((t-.5f)/.22f,0,1),1.5f)*(1-Ease(t,1.02f,1.28f));
        var y=SZ.Cross(dir).Normalized();var z=dir.Cross(y).Normalized();Basis Lean(float t)=>new Basis(y,-.5f*(1-Ease(t,.12f,.38f))+.75f*Ease(t,1.3f,1.8f))*new Basis(dir,.5f*MathF.Sin(t*4));
        float[] radius=[.5f,.41f,.33f,.26f];for(int i=0;i<4;i++){int k=i;var tube=f.Hub("Spyglass tube",Vector3.Zero);ThreeMove(tube,t=>Way(t)+Lean(t)*(dir*(k*(reach/3*Out(t)+.13f))),Lean);Piece P(Piece p){On(p,tube).Natural=true;return p;}float r=radius[i],l=i==0?1.5f:reach/3+.42f;
            P(ThreeSpun(f,"Tube wall",-dir*(l*.62f),dir,[(r*.72f,0),(r,.02f),(r,l-.05f),(r*.86f,l)],22,k==0?ThreeGazePlum:k%2==1?ThreeGazeBrass:new Color("d58a34"),Surface.Mint));P(ThreeSpun(f,"Tube collar",dir*(l*.38f-.16f),dir,[(r,-.09f),(r+.09f,-.05f),(r+.09f,.09f),(r,.14f)],22,k==0?ThreeGazeBrass:ThreeGazeBone,Surface.Mint));
            if(k==0){P(ThreeSpun(f,"Eyepiece",-dir*(l*.62f+.24f),dir,[(0,0),(.24f,.02f),(.42f,.0f),(.34f,.14f),(.4f,.26f)],20,ThreeGazeInk,Surface.Mint));for(int j=0;j<5;j++){float a=j*MathF.Tau/5;var o=y*MathF.Cos(a)+z*MathF.Sin(a);P(f.Limb("Hide lacing",-dir*.7f+o*(r+.02f),dir*.2f+(y*MathF.Cos(a+.7f)+z*MathF.Sin(a+.7f))*(r+.02f),.07f,ThreeGazeAcid,Surface.Mint));}}
            if(k==3){var tip=dir*(l*.38f+.05f);P(ThreeSpun(f,"Lens hood",tip-dir*.1f,dir,[(r,-.06f),(.42f,.08f),(.5f,.3f),(.42f,.32f),(.34f,.12f)],20,ThreeGazeBrass,Surface.Mint));ThreeEyeball(f,P,tip+dir*.1f,(dir*.55f+cam*.7f).Normalized(),.56f,ThreeGazeAcid);}}
        // Its stare is a thread of acid that scorches a jagged outline round the foe's near side.
        HcBurst(c,HcWorld(foe,.45f),.72f,2.4f,1);Slivers(f,hit,SZ-dir*.4f,1.7f,10,ThreeGazeAcid,.73f,.12f);var body=HcFoot(c,foe);float tall=(HcCrown(c,foe)-body).Z;for(int i=0;i<11;i++){int k=i;float u=i/10f;float a=-MathF.PI*.32f+u*MathF.PI*1.64f;var p0=body+SZ*(tall*(.52f+.5f*MathF.Sin(a)))+x*(.62f*MathF.Cos(a))+cam*.25f;var way=(x*MathF.Cos(a)+SZ*MathF.Sin(a)).Normalized();float born=.74f+.02f*i;var burr=ThreeSpun(f,"Scorch burr",p0,way,[(0,-.1f),(.1f,.0f),(.07f,.12f),(0,.3f+.12f*(k%3))],5,k%3==0?ThreeGazeBone:k%3==1?ThreeGazeAcid:new Color("6d9a1c"),Surface.Mint);burr.Natural=true;ThreeMove(burr,g=>p0+way*(.12f*Ease(g,0,.1f))-SZ*(18f*MathF.Pow(MathF.Max(0,g+born-1.24f-.012f*k),2)),g=>new Basis(cam,3*MathF.Max(0,g+born-1.24f)),g=>Ease(g,0,.06f));HcSpan(burr,born,1.88f,0);}
        HcWake(f,"Stare",u=>mid.Lerp(hit,u),.6f,.14f,10,.3f,Colors.White,ThreeGazeAcid);if(s.Miss)ThreeShrug(f,c,foe,1.0f,1.84f);return .48f;
    }

    // ── Many Eyes · the dice ─────────────────────────────────────────────────
    float ThreeEyeDice(Casting c)
    {
        c.Beats(.44f,.76f,1.2f,2.6f);
        var f=DrillFloor(c,2.62f);var s=ThreeStudy!;int id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var order=ThreeAcross(c,c.Marks);
        // Pips by face: value and the direction it looks. Opposite faces make seven.
        (int Value,Vector3 N,Vector3 U)[] faces=[(5,SX,SY),(2,-SX,SY),(6,SY,SZ),(1,-SY,SZ),(4,SZ,SX),(3,-SZ,SX)];Vector2[][] spots=[[],[new(0,0)],[new(-.26f,-.26f),new(.26f,.26f)],[new(-.28f,-.28f),new(0,0),new(.28f,.28f)],[new(-.26f,-.26f),new(.26f,-.26f),new(-.26f,.26f),new(.26f,.26f)],[new(-.29f,-.29f),new(.29f,-.29f),new(-.29f,.29f),new(.29f,.29f),new(0,0)],[new(-.24f,-.31f),new(.24f,-.31f),new(-.24f,0),new(.24f,0),new(-.24f,.31f),new(.24f,.31f)]];
        for(int i=0;i<order.Length;i++){int m=order[i],k=i;var from=HcCrown(c,id)+SZ*1.5f+x*(1.0f+1.3f*i)-flat*(.3f*i);var hit=HcChest(c,m)+cam*.7f;var land=HcFoot(c,m)+flat*1.15f+x*(k==0?-.75f:.75f)+SZ*.62f;var arc=HcLob(from,hit,2.0f+.3f*i);
            // Up out of the turf, a shake, one throw, a crack on the foe's chest, one bounce and it lies still.
            Vector3 Way(float t){if(t<.76f)return from-SZ*(4.0f*(1-Ease(t,.03f+.05f*k,.4f+.04f*k)))+x*(.13f*MathF.Sin(t*44)*Ease(t,.46f,.52f)*(1-Ease(t,.7f,.76f)));if(t<1.05f)return arc(MathF.Pow((t-.76f)/.29f,1.1f));float u=Ease(t,1.05f,1.34f);return hit.Lerp(land,u)+SZ*(.9f*4*u*(1-u)*(1-u))+SZ*(.22f*MathF.Abs(MathF.Sin((t-1.34f)*13))*MathF.Exp(-MathF.Max(0,t-1.34f)*7)*Ease(t,1.33f,1.34f))-SZ*(2.2f*MathF.Pow(Ease(t,2.1f+.04f*k,2.52f),1.5f));}
            var axis=new Vector3(.5f,.8f,.33f).Normalized();var show=(k==0?new Basis(SZ,.3f):new Basis(SZ,-.25f));Basis Lean(float t)=>(new Basis((x+SZ*.4f).Normalized(),(1.34f-MathF.Min(t,1.34f))*-13f)*new Basis(axis,(1.34f-MathF.Min(t,1.34f))*5))*show*(t<.76f?new Basis(SZ,t*3):Basis.Identity);
            var hub=f.Hub("Eyed die",Vector3.Zero);ThreeMove(hub,Way,Lean,t=>1.0f);Piece P(Piece p){On(p,hub).Natural=true;return p;}var skin=k==0?ThreeGazeInk.Lightened(.1f):ThreeGazePlum.Darkened(.3f);
            Vector2[] round=[new(-.5f,-.62f),new(.5f,-.62f),new(.62f,-.5f),new(.62f,.5f),new(.5f,.62f),new(-.5f,.62f),new(-.62f,.5f),new(-.62f,-.5f)];P(ThreeSlab(f,"Die body",Vector3.Zero,SX,SY,round,1.24f,skin,Surface.Mint,.12f));foreach(float e in new[]{-1f,1f})for(int j=0;j<4;j++){float a=j*MathF.PI/2+MathF.PI/4;P(f.Ovoid("Die corner",new Vector3(MathF.Cos(a)*.76f,MathF.Sin(a)*.76f,e*.54f),SZ,.2f,.2f,ThreeGazeBrass,Surface.Mint));}
            foreach(var (value,n,u0) in faces){var v0=n.Cross(u0);foreach(var spot in spots[value]){var at=n*.6f+u0*spot.X+v0*spot.Y;float size=value==1?.5f:.27f;ThreeEyeball(f,P,at,n,size,value%2==0?ThreeGazeRed:ThreeGazeAcid);
                // Heavy lids cover every pip until the blow. They roll back into the die all at once, a hair apart.
                var lid=f.Hub("Eyelid",Vector3.Zero);On(lid,hub);float snap=1.05f+.05f*((spot.X+.5f)+(spot.Y+.5f)*.5f);lid.Animate=(p,t)=>{float open=Ease(t,snap,snap+.06f)*(1-.9f*Crest(Math.Clamp((t-1.62f)/.14f,0,1)))*(1-Ease(t,2.02f,2.1f));p.Node.Position=n*(-size*.62f*open);};On(f.Ovoid("Lid",at+n*(size*.02f),n,size*1.24f,size*1.18f,skin.Lightened(.22f),Surface.Mint),lid).Natural=true;}}
            HcWake(f,"Die wake",u=>arc(u),.78f,.27f,12,.5f,ThreeGazeBone,ThreeGazePlum);HcBurst(c,HcWorld(m,.45f),1.05f,2.2f,1);Slivers(f,hit,SX+SZ*.5f,1.7f,9,ThreeGazeRed,1.06f,.12f);Brief(f.Light("Eyes open",land+SZ*.6f+cam*.3f,2.1f,ThreeGazeAcid,Surface.Starburst,.85f),1.36f,.18f);
            // The foe already carries one trouble with a turn left. Seen by so many eyes, it lasts one more.
            if(s.Miss)ThreeShrug(f,c,m,1.5f,2.5f,.6f);}
        return .76f;
    }

    // ── Night Veil · the night cap ───────────────────────────────────────────
    float ThreeNightCap(Casting c)
    {
        c.Beats(.44f,.8f,1.2f,2.6f);
        var f=DrillFloor(c,2.62f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];int friend=s.Allies.First(a=>a!=id);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        // Open end up over the troubled ally it scoops the trouble in. Then it flips and is dragged down over the foe's eyes.
        var over=HcCrown(c,friend)+SZ*2.35f;var crown=HcCrown(c,foe);var above=crown+SZ*1.7f;var on=crown-SZ*.62f;var arc=HcLob(over,above,1.0f);
        Vector3 Way(float t){var p=over+SZ*(3.4f*(1-Ease(t,.02f,.36f)))-SZ*(.55f*Crest(Math.Clamp((t-.42f)/.3f,0,1)));if(t>.72f)p=arc(Ease(t,.72f,.95f));if(t>.95f)p=above.Lerp(on,MathF.Pow(Math.Clamp((t-.95f)/.1f,0,1),1.4f));return p-SZ*(.14f*Crest(Math.Clamp((t-1.05f)/.2f,0,1)))-SZ*(4.2f*MathF.Pow(Ease(t,2.04f,2.5f),1.8f))+x*(.9f*Ease(t,2.04f,2.4f));}
        float Flip(float t)=>MathF.PI*(1-Ease(t,.7f,.93f))+.9f*Ease(t,2.04f,2.46f);var spin=flat;
        // The cap is one knitted skin. Its long end bends over and lags behind every move.
        Vector3 Spine(float v,float t){float bend=1.9f*MathF.Pow(v,1.8f)+.5f*MathF.Sin((t-1.05f)*13)*v*v*MathF.Exp(-MathF.Max(0,t-1.05f)*3)*Ease(t,1.03f,1.06f)+.18f*MathF.Sin(t*6)*v;return SZ*(2.1f*MathF.Sin(MathF.Min(1.2f,bend))/MathF.Max(.35f,bend)*v+.12f*v)+x*(1.05f*(1-MathF.Cos(MathF.Min(2.2f,bend)))*v);}
        Vector3 Knit(float u,float v,float t){float a=u*MathF.Tau;float r=.72f*MathF.Pow(1-v*.93f,.85f)*(1+.05f*MathF.Cos(a*14))*(1+.025f*MathF.Sin(v*60));if(v<.12f)r*=1.12f+.04f*MathF.Cos(a*14);return Way(t)+new Basis(spin,Flip(t))*(Spine(v,t)+(x*MathF.Cos(a)+flat*MathF.Sin(a))*r);}
        var wool=ThreeCarvedSkin(new("2a1c58"),new("5a3fc0"),new("a98cff"),.12f);ThreeLoft(f,"Knitted cap",70,40,Knit,wool,.02f,2.56f,0,0);ThreeLoft(f,"Cap cuff",70,8,(u,v,t)=>{float a=u*MathF.Tau;float b=v*MathF.Tau;float r=.8f*(1+.05f*MathF.Cos(a*14))+.13f*MathF.Cos(b);return Way(t)+new Basis(spin,Flip(t))*((x*MathF.Cos(a)+flat*MathF.Sin(a))*r+SZ*(.1f+.2f*MathF.Sin(b)));},ThreeCarvedSkin(new("8c6a30"),ThreeGazeBone,Colors.White,.12f),.02f,2.56f,0,0);
        // Stars and a moon are stitched on. A bell hangs on the end.
        for(int i=0;i<9;i++){int k=i;float u=(i*.382f)%1,v=.2f+.07f*i;var star=f.Hub("Stitched star",Vector3.Zero);ThreeMove(star,t=>Knit(u,v,t),t=>{var here=Knit(u,v,t);var n=(here-(Way(t)+new Basis(spin,Flip(t))*Spine(v,t))).Normalized();return HcTurnTo(SZ,n);},t=>1.1f-.06f*k);On(ThreeSlab(f,"Star",SZ*.03f,SX,SY,k==1?[new(-.02f,-.2f),new(.14f,-.12f),new(.19f,.04f),new(.12f,.17f),new(0,.22f),new(.06f,.08f),new(.05f,-.08f)]:Enumerable.Range(0,10).Select(j=>{float a=j*MathF.PI/5,r=j%2==0?.17f:.07f;return new Vector2(r*MathF.Cos(a),r*MathF.Sin(a));}).ToArray(),.06f,k%3==0?ThreeGazeAcid:ThreeGazeBrass,Surface.Mint,.01f),star).Natural=true;}
        var bell=f.Hub("Cap bell",Vector3.Zero);ThreeMove(bell,t=>Knit(0,.985f,t)-SZ*.12f,t=>new Basis(cam,.5f*MathF.Sin(t*17)));On(f.Ovoid("Bell ball",Vector3.Zero,SZ,.4f,.42f,ThreeGazeBrass,Surface.Mint),bell).Natural=true;On(ThreeSpun(f,"Bell band",Vector3.Zero,SZ,[(.19f,-.04f),(.235f,-.02f),(.235f,.02f),(.19f,.04f)],16,ThreeGazeRed,Surface.Mint),bell).Natural=true;On(f.Limb("Bell slit",-SZ*.2f+cam*.1f-x*.09f,-SZ*.2f+cam*.1f+x*.09f,.05f,ThreeGazeInk,Surface.Mint),bell).Natural=true;
        // The transferred trouble: off the ally, into the wool, out again on the foe.
        var sign0=HcCrown(c,friend)+SZ*.75f;ThreeEssence(f,c,"brand",.16f,.74f,t=>sign0.Lerp(Way(t),MathF.Pow(Ease(t,.44f,.7f),1.4f)),t=>.7f*Ease(t,.16f,.28f)*(1-.8f*Ease(t,.6f,.73f)));Brief(f.Light("Trouble taken",over+cam*.3f,2.0f,ThreeGazePlum,Surface.Starburst,.85f),.68f,.18f);HcWake(f,"Cap wake",u=>arc(u),.74f,.22f,12,.5f,ThreeGazeBone,ThreeGazePlum);
        HcBurst(c,HcWorld(foe,.7f),1.05f,3.0f,1);Slivers(f,on+cam*.4f,SX-SZ*.5f,2.0f,12,ThreeGazeBrass,1.06f,.13f);if(s.Miss)ThreeShrug(f,c,foe,1.4f,2.5f,.6f);return .8f;
    }

    // ── Vorr · the cuckoo box ────────────────────────────────────────────────
    float ThreeCuckoo(Casting c)
    {
        c.Beats(.5f,1.3f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (first,second,victim,_,alone)=ThreeWatched(c);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,_,_)=ThreeRank(c,s.Allies);
        var foot=mid-flat*2.7f-x*.5f;Vector3 Sunk(float t)=>-SZ*(4.6f*(1-Ease(t,.03f,.42f))+4.8f*MathF.Pow(Ease(t,2.7f,3.03f),1.4f));float Kick(float t)=>.12f*(Crest(Math.Clamp((t-1.32f)/.2f,0,1))+Crest(Math.Clamp((t-2.12f)/.2f,0,1)));var o=foot+SZ*2.0f;
        var hub=f.Hub("Cuckoo box",foot);ThreeMove(hub,t=>foot+Sunk(t),t=>new Basis(x,-Kick(t)));Piece P(Piece p){On(p,hub).Natural=true;return p;}var wood=new Color("7a3a22");var dark=new Color("4a2030");
        // It looks at the foes, so the party sees its back door, its roof and the carved eye in the gable.
        P(ThreeSpun(f,"Box post",foot-SZ*.2f,SZ,[(.3f,0),(.16f,.2f),(.12f,.9f),(.2f,1.05f),(.3f,1.12f),(0,1.14f)],12,dark,Surface.Mint));P(ThreeSlab(f,"Box house",o,x,SZ,[new(-.8f,-.85f),new(.8f,-.85f),new(.8f,.35f),new(0,1.1f),new(-.8f,.35f)],1.3f,wood,Surface.Mint,.07f));foreach(float e in new[]{-1f,1f}){P(ThreeSlab(f,"Roof board",o+x*(e*.52f)+SZ*.88f,(x*e*.74f-SZ*.7f).Normalized(),flat,ThreeBoxed(1.55f,1.75f),.16f,ThreeGazeRed.Darkened(.15f),Surface.Mint,.05f));for(int i=0;i<4;i++)P(ThreeSlab(f,"Roof flame",o+x*(e*(.18f+.36f*i))+SZ*(1.18f-.33f*i)+flat*.9f,x,SZ,[new(-.13f,-.12f),new(.13f,-.12f),new(.1f,.1f),new(.02f,.34f),new(-.08f,.12f)],.1f,i%2==0?ThreeGazeFire:ThreeGazeBrass,Surface.Mint,.02f));}
        ThreeEyeball(f,P,o+flat*.68f+SZ*.32f,(flat+SZ*.25f).Normalized(),.56f,ThreeGazeFire);P(ThreeSlab(f,"Back door",o+flat*.68f-SZ*.42f,x,SZ,[new(-.34f,-.36f),new(.34f,-.36f),new(.34f,.12f),new(0,.36f),new(-.34f,.12f)],.1f,ThreeGazeBrass,Surface.Mint,.03f));foreach(float e in new[]{-1f,1f}){P(ThreeSpun(f,"Fir cone weight",o+x*(.45f*e)-SZ*1.5f,SZ,[(0,-.3f),(.14f,-.2f),(.2f,.0f),(.14f,.24f),(0,.3f)],10,dark.Lightened(.2f),Surface.Mint));P(f.Limb("Weight chain",o+x*(.45f*e)-SZ*.85f,o+x*(.45f*e)-SZ*1.22f,.06f,ThreeGazeBrass,Surface.Mint));P(ThreeSlab(f,"House leaf",o+x*(.88f*e)-SZ*.1f+flat*.5f,x*e,SZ,[new(0,-.4f),new(.26f,-.1f),new(.16f,.06f),new(.3f,.26f),new(0,.46f)],.1f,ThreeGazeAcid.Darkened(.35f),Surface.Mint,.02f));}
        // A fire bird on a coil. Each has its own door, its own way and its own moment.
        void Bird(int foe,float go,float land,float back,float side,bool big,float hold){var home=o-flat*.5f+x*side+SZ*.05f;var hit=HcChest(c,foe)+(home-HcChest(c,foe)).Normalized()*.5f+cam*.2f;var arc=HcLob(home,hit,.7f);float U(float t)=>MathF.Pow(Math.Clamp((t-go)/(land-go),0,1),1.4f)*(1-Ease(t,hold,back));Vector3 Way(float t)=>arc(U(t))+Sunk(t);var dir=(hit-home).Normalized();
            var bird=f.Hub("Fire cuckoo",Vector3.Zero);ThreeMove(bird,Way,t=>ThreePointed((arc(MathF.Min(1,U(t)+.06f))-arc(MathF.Max(0,U(t)-.02f))).LengthSquared()>1e-6f?arc(MathF.Min(1,U(t)+.06f))-arc(MathF.Max(0,U(t)-.02f)):dir,SZ),t=>U(t)<.02f?.001f:(big?1.35f:1.0f));Piece B(Piece p){On(p,bird).Natural=true;return p;}
            B(f.Ovoid("Bird body",Vector3.Zero,SX,.62f,.95f,ThreeGazeFire,Surface.Mint));B(f.Ovoid("Bird head",SX*.5f+SZ*.16f,SX,.5f,.52f,ThreeGazeRed,Surface.Mint));B(ThreeSpun(f,"Bird beak",SX*.68f+SZ*.12f,SX,[(0,0),(.17f,.02f),(.1f,.24f),(0,.5f)],8,ThreeGazeBrass,Surface.Mint));foreach(float e in new[]{-1f,1f}){B(f.Ovoid("Bird eye",SX*.62f+SZ*.28f+SY*(.17f*e),SY*e,.15f,.1f,ThreeGazeBone,Surface.Mint));B(ThreeSlab(f,"Bird wing",SY*(.3f*e)+SZ*.06f,(-SX+SY*(.5f*e)).Normalized(),SZ,[new(-.2f,-.1f),new(.3f,-.16f),new(.75f,.12f),new(.42f,.2f),new(.56f,.38f),new(.1f,.26f),new(-.16f,.16f)],.09f,ThreeGazeBrass,Surface.Mint,.02f));}for(int i=0;i<3;i++)B(ThreeSlab(f,"Bird crest",SX*(.42f-.13f*i)+SZ*.4f,SX,SZ,[new(-.08f,-.06f),new(.08f,-.06f),new(-.1f,.34f)],.07f,i%2==0?ThreeGazeBrass:ThreeGazeRed,Surface.Mint,.01f));
            ThreeTube(f,"Bird coil",110,6,(u,t)=>{float q=U(t);var p=(home+Sunk(t)).Lerp(Way(t),u)+SZ*(.7f*4*u*q*(1-u*q)*0);p=arc(u*q)+Sunk(t);var side1=dir.Cross(SZ).Normalized();var up1=side1.Cross(dir);float a=u*MathF.Tau*13;return p+(side1*MathF.Cos(a)+up1*MathF.Sin(a))*(.2f*MathF.Min(1,q*8));},(u,t)=>U(t)<.02f?.0005f:.042f,ThreeCarvedSkin(new("5a4a6a"),ThreeGazeSteel,Colors.White,.2f),go,back+.02f,0,0);
            HcBurst(c,HcWorld(foe,.45f),land,big?3.2f:2.5f,1);ThreeLateChips(f,hit,SX+SZ*.5f,1.8f,11,ThreeGazeFire,land+.01f,.13f);for(int i=0;i<4;i++){int k=i;float w=i*1.6f;ThreePuff(f,"Bird fire",t=>hit+(x*MathF.Cos(w)+SZ*MathF.Sin(w))*(.3f+1.0f*(1-MathF.Exp(-(t-land)*7)))+SZ*(.4f*(t-land)),t=>.3f*Ease(t,land,land+.05f)*(1-Ease(t,land+.12f,land+.36f))+.001f,k*2.2f,ThreeFlare(k),land,land+.38f);}}
        if(alone)Bird(second,1.32f,1.6f,2.1f,0,true,1.76f);else{Bird(first,1.32f,1.6f,1.96f,-.42f,false,1.7f);Bird(second,1.32f,1.6f,1.96f,.42f,false,1.7f);}
        if(ThreeFocus(f,c)){float land=ThreeSecondTurn+.12f;Bird(second,2.2f,land,2.86f,0,true,2.62f);
            // Two buffs are pecked loose, then the foe sees stars.
            ThreeLifted(f,c,second,"atkup",land+.02f,-.5f);ThreeLifted(f,c,second,"critup",land+.08f,.5f);ThreeFlinch(c,second,land,.08f);}
return 1.3f;
    }

    // ── Azel · the spectacles ────────────────────────────────────────────────
    float ThreeSpectacles(Casting c)
    {
        c.Beats(.5f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int id=c.Who.Id;var (first,second,victim,_,alone)=ThreeWatched(c);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var order=alone?new[]{second,second}:ThreeAcross(c,[first,second]);var pL=HcChest(c,order[0])+cam*.55f+SZ*.15f;var pR=HcChest(c,order[1])+cam*.55f+SZ*.15f;if(alone){pL-=x*.62f;pR+=x*.62f;}float R=alone?.62f:MathF.Min(.86f,(pR-pL).Length()*.42f);var src=HcCrown(c,id)+SZ*1.9f+x*1.6f;
        // Each round glass has its own seat; the bridge stretches between them. They fly over folded and are clapped on at 1.60.
        Vector3 Seat(int e,float t){var rest=src+x*((e==0?-1:1)*R*1.18f)+SZ*(.09f*MathF.Sin(t*5))-SZ*(4.4f*(1-Ease(t,.03f,.44f)));var to=e==0?pL:pR;var p=rest.Lerp(to+flat*.5f+SZ*.3f,Ease(t,1.24f,1.5f))+SZ*(.8f*Crest(Math.Clamp((t-1.24f)/.26f,0,1)));p=p.Lerp(to,MathF.Pow(Math.Clamp((t-1.5f)/.1f,0,1),1.5f));return p-SZ*(5.0f*MathF.Pow(Ease(t,2.72f,3.04f),1.5f));}
        bool answer=!s.Off&&!alone;float bite=ThreeSecondTurn+.06f;int hot=order[0]==second?0:1;float Fill(int e,float t){float v=.0f+.12f*Ease(t,1.6f,1.8f);if(answer)v=e==hot?v+.72f*Ease(t,bite,bite+.12f)*(1-.8f*Ease(t,bite+.14f,bite+.4f)):v+.6f*Ease(t,bite+.1f,bite+.3f)*(1-Ease(t,bite+.22f,bite+.44f));return v;}
        for(int e=0;e<2;e++){int q=e;float g=e==0?-1:1;var hub=f.Hub("Spectacle rim",Vector3.Zero);ThreeMove(hub,t=>Seat(q,t),t=>new Basis(SZ,.4f*g*(1-Ease(t,1.3f,1.55f))+.08f*MathF.Sin((t-1.6f)*40)*MathF.Exp(-MathF.Max(0,t-1.6f)*8)*Ease(t,1.6f,1.61f)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
            // Tortoise rim built from faceted lengths, gold pins, and the eye that looks out through it.
            int n=20;for(int i=0;i<n;i++){float a0=i*MathF.Tau/n,a1=(i+1.1f)*MathF.Tau/n;P(f.Limb("Shell rim",(x*MathF.Cos(a0)+SZ*MathF.Sin(a0))*R,(x*MathF.Cos(a1)+SZ*MathF.Sin(a1))*R,.17f,i%3==0?new Color("a85a22"):i%3==1?new Color("5c2c1c"):new Color("d98a34"),Surface.Mint));}
            P(ThreeSlab(f,"Hinge plate",x*(g*(R+.12f))+SZ*(R*.3f),x,SZ,ThreeBoxed(.26f,.34f),.24f,ThreeGazeBrass,Surface.Mint,.05f));P(f.Limb("Temple arm",x*(g*(R+.16f))+SZ*(R*.3f),x*(g*(R+.2f))+SZ*(R*.3f)-flat*1.0f,.12f,new Color("5c2c1c"),Surface.Mint));P(f.Limb("Temple hook",x*(g*(R+.2f))+SZ*(R*.3f)-flat*1.0f,x*(g*(R+.05f))+SZ*(R*.3f-.42f)-flat*1.22f,.12f,new Color("a85a22"),Surface.Mint));
            var glass=f.Ovoid("Glass eye",cam*.02f,cam,R*1.9f,.1f,new Color("bfeaff"),Surface.Mint,.2f);P(glass);var pupil=f.Hub("Watching pupil",Vector3.Zero);On(pupil,hub);pupil.Animate=(p,t)=>{var look=x*(.32f*R*MathF.Sin(t*6))+SZ*(.12f*R*MathF.Sin(t*9));look=look.Lerp((x*(-.32f)-SZ*.34f)*R,Ease(t,1.86f,1.96f));p.Node.Position=look;};On(f.Ovoid("Pupil ring",cam*.1f,cam,R*.72f,.12f,ThreeGazeSea,Surface.Mint),pupil).Natural=true;On(f.Ovoid("Pupil",cam*.17f,cam,R*.36f,.1f,ThreeGazeInk,Surface.Mint),pupil).Natural=true;On(f.Ovoid("Pupil spark",cam*.23f+SZ*(R*.1f)+x*(R*.06f),cam,R*.12f,.05f,Colors.White,Surface.Mint),pupil).Natural=true;
            // What is drunk rises inside the glass like wine.
            ThreeLoft(f,"Drunk life",26,10,(u,v,t)=>{float fill=Fill(q,t);float top=-R*.93f+2*R*.93f*fill;float z=-R*.93f+(top+R*.93f)*v+.04f*MathF.Sin(u*12-t*16)*v*(fill>.05f?1:0);float w=MathF.Sqrt(MathF.Max(0,R*R*.86f-z*z));return Seat(q,t)+x*((u*2-1)*w)+SZ*z+cam*.14f;},ThreeMatter(new("a01038"),ThreeGazeRed,new("ffb0b8"),.94f,.4f,new(5,3),new(0,-1.4f),.74f),1.58f,3.05f,0,0);}
        ThreeTube(f,"Nose bridge",20,8,(u,t)=>{var a=Seat(0,t)+x*(R*.96f)+SZ*(R*.25f);var b=Seat(1,t)-x*(R*.96f)+SZ*(R*.25f);return a.Lerp(b,u)+SZ*(.3f*4*u*(1-u))+cam*.05f;},(u,t)=>.09f+.07f*(answer?MathF.Exp(-MathF.Pow((u-(hot==0?1:0)*Ease(t,bite+.1f,bite+.26f)-(hot==0?0:1)*(1-Ease(t,bite+.1f,bite+.26f)))/.16f,2))*Ease(t,bite+.08f,bite+.12f)*(1-Ease(t,bite+.24f,bite+.3f)):0),ThreeCarvedSkin(new("5c2c1c"),ThreeGazeBrass,ThreeGazeBone,.2f),.04f,3.05f,0,0);
        foreach(int m in c.Marks){HcBurst(c,HcWorld(m,.45f),1.6f,alone?3.3f:2.5f,1);Slivers(f,HcChest(c,m)+cam*.6f,SX+SZ*.5f,1.8f,10,ThreeGazeSea,1.61f,.13f);}HcWake(f,"Glass wake",u=>src.Lerp((pL+pR)*.5f,u)+SZ*(3.2f*u*(1-u)),1.28f,.28f,12,.5f,Colors.White,ThreeGazeSea);
        ThreeFocus(f,c);if(answer){ThreeFlinch(c,second,bite,.06f);
            var spout=(hot==0?1:0);var mouth=Seat(spout,2.5f)-SZ*R;var chest=HcChest(c,id)+cam*.3f;ThreeTube(f,"Poured life",34,8,(u,t)=>{float head=Ease(t,bite+.2f,bite+.36f),tail=Ease(t,bite+.3f,bite+.46f);float q=tail+(head-tail)*u;return mouth.Lerp(chest,q)+SZ*(1.5f*4*q*(1-q)+.05f*MathF.Sin(q*24-t*22));},(u,t)=>(.05f+.1f*MathF.Pow(MathF.Max(0,MathF.Sin(MathF.PI*Math.Clamp(u,0,1))),.6f))*Ease(t,bite+.2f,bite+.24f)+.001f,ThreeMatter(new("a01038"),ThreeGazeRed,new("ffb0b8"),1,.4f,new(2,8),new(0,-4),.72f),bite+.2f,bite+.47f,0,0);}
        return 1.24f;
    }

    // ── Duskir · the tape measure ────────────────────────────────────────────
    float ThreeTapeMeasure(Casting c)
    {
        c.Beats(.5f,1.28f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (first,second,victim,_,alone)=ThreeWatched(c);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,_,_)=ThreeRank(c,s.Allies);bool answer=!s.Off&&!alone;
        var o=mid-flat*2.9f+SZ*1.35f-x*.4f;Vector3 Way(float t)=>o-SZ*(3.8f*(1-Ease(t,.03f,.42f))+4.2f*MathF.Pow(Ease(t,2.74f,3.04f),1.4f))+SZ*(.2f*Crest(Math.Clamp((t-1.28f)/.2f,0,1)));float Crank(float t)=>5*t-26*Ease(t,1.3f,1.6f)+(answer?34*Ease(t,2.44f,2.7f):22*Ease(t,2.3f,2.7f));
        var axis=(cam*.75f+x*.5f).Normalized();var h=SZ.Cross(axis).Normalized();var w=axis.Cross(h).Normalized();var hub=f.Hub("Tape case",o);ThreeMove(hub,Way);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Leather case",o-axis*.26f,axis,[(0,0),(.86f,0),(.98f,.08f),(.98f,.44f),(.86f,.52f),(0,.52f)],30,new Color("2f7f6a"),Surface.Mint));P(ThreeSpun(f,"Case band",o,axis,[(.97f,-.12f),(1.06f,-.09f),(1.06f,.09f),(.97f,.12f)],30,ThreeGazeBrass,Surface.Mint));ThreeEyeball(f,P,o+axis*.3f+SZ*.0f,axis,.7f,ThreeGazeMint);for(int i=0;i<10;i++){float a=i*MathF.Tau/10;P(f.Ovoid("Case stud",o+(h*MathF.Cos(a)+w*MathF.Sin(a))*.76f+axis*.26f,axis,.13f,.1f,ThreeGazeBrass,Surface.Mint));}P(ThreeSlab(f,"Tape mouth",o-flat*.55f+SZ*.72f,x,SZ,ThreeBoxed(.62f,.3f),.4f,ThreeGazeBrass,Surface.Mint,.05f));
        var crank=f.Hub("Folding crank",o);On(crank,hub);crank.Animate=(p,t)=>{p.Node.Position=axis*.0f;p.Node.Basis=new Basis(axis,Crank(t));};On(f.Limb("Crank arm",o+axis*.44f,o+axis*.44f+h*.66f,.12f,ThreeGazeSteel,Surface.Mint),crank).Natural=true;On(f.Limb("Crank knob",o+axis*.42f+h*.66f,o+axis*.76f+h*.66f,.2f,ThreeGazeRed,Surface.Mint),crank).Natural=true;
        // The sightline is a steel tongue. It cracks across the first foe, turns on his chest and hooks the second.
        var root=o-flat*.6f+SZ*.8f;var pa=HcChest(c,first)+cam*.5f;var pb=HcChest(c,second)+cam*.5f;if(alone)pa=root.Lerp(pb,.6f)+SZ*.8f;Vector3 Road(float u){float k=.72f;return u<k?root.Lerp(pa,u/k)+SZ*(.55f*4*(u/k)*(1-u/k)):pa.Lerp(pb,(u-k)/(1-k))+SZ*(.35f*4*((u-k)/(1-k))*(1-(u-k)/(1-k)));}
        float pull=ThreeSecondTurn+.06f;float Out(float t)=>MathF.Pow(Math.Clamp((t-1.34f)/.26f,0,1),1.2f)*(1-(answer?Ease(t,pull+.12f,pull+.34f):Ease(t,2.42f,2.72f)));
        Vector3 Tape(float u,float t){float q=u*Out(t);var p=Road(q);float slack=Ease(t,1.66f,1.84f)*(answer?1-Ease(t,pull-.06f,pull+.02f):1);p-=SZ*(.45f*slack*MathF.Sin(MathF.PI*Math.Clamp(q,0,1)));p+=SZ*(.12f*MathF.Sin(q*22-t*30)*(answer?Ease(t,pull,pull+.04f)*(1-Ease(t,pull+.1f,pull+.2f)):0));return p+Way(t)-o-(Way(t)-o)*q;}
        Vector3 Blade(float u,float v,float t,float wide){var p=Tape(u,t);var d=(Tape(MathF.Min(1,u+.01f),t)-Tape(MathF.Max(0,u-.01f),t));d=d.LengthSquared()>1e-7f?d.Normalized():-flat;var n=cam.Cross(d);n=n.LengthSquared()>1e-5f?n.Normalized():SZ;float y=(v-.5f)*2;return p+n*(y*wide)+cam*(.09f*(1-y*y));}
        ThreeLoft(f,"Steel tape",90,6,(u,v,t)=>Blade(u,v,t,.21f),ThreeCarvedSkin(new("c08a1c"),new("ffd84a"),Colors.White,.16f),1.33f,2.78f,0,0);ThreeLoft(f,"Tape ticks",420,2,(u,v,t)=>{float m=(u*Out(t)*42)%1;bool tick=m<.24f;int no=(int)(u*Out(t)*42);float tall=no%5==0?.2f:.11f;return Blade(u,.5f,t,.2f)+(Blade(u,1,t,.2f)-Blade(u,0,t,.2f))*(.5f-(tick?(1-v)*tall*2.2f:0))+cam*.03f;},ThreeCarvedSkin(ThreeGazeInk,ThreeGazeInk,ThreeGazePlum,.0f),1.33f,2.78f,0,0);
        var hook=f.Hub("Tape hook",Vector3.Zero);ThreeMove(hook,t=>Tape(1,t),t=>{var d=Tape(1,t)-Tape(.96f,t);return ThreePointed(d.LengthSquared()>1e-6f?d:-flat,cam);},t=>t<1.33f||t>2.76f?.001f:1.1f);On(ThreeSlab(f,"Hook plate",Vector3.Zero,SX,SY,[new(-.3f,-.24f),new(.12f,-.24f),new(.26f,-.5f),new(.42f,-.44f),new(.36f,.0f),new(.42f,.44f),new(.26f,.5f),new(.12f,.24f),new(-.3f,.24f)],.16f,ThreeGazeSteel,Surface.Mint,.04f),hook).Natural=true;foreach(float e in new[]{-.12f,.12f})On(f.Ovoid("Hook rivet",new Vector3(-.12f,e,.1f),SZ,.12f,.09f,ThreeGazeRed,Surface.Mint),hook).Natural=true;
        foreach(int m in c.Marks){HcBurst(c,HcWorld(m,.45f),1.6f,alone?3.3f:2.4f,1);Slivers(f,HcChest(c,m)+cam*.5f,SX+SZ*.5f,1.7f,10,m==first?ThreeGazeBrass:ThreeGazeMint,1.61f,.13f);}
        ThreeFocus(f,c);if(answer){float land=pull+.36f;ThreeFlinch(c,second,pull+.02f,.07f);
            // Three measured lengths of the foe's own time ride home on the tape and are tossed to the one he struck.
            var to=HcCrown(c,victim)+SZ*.3f;for(int i=0;i<3;i++){int k=i;float go=pull+.1f+.02f*i;Vector3 Ride(float t){float q=Ease(t,go,go+.15f);var p=pb.Lerp(root,q)+SZ*(.8f*4*q*(1-q)+.16f*(k-1));float u=Ease(t,go+.13f,go+.26f);return p.Lerp(to+x*(.3f*(k-1)),u)+SZ*(.8f*4*u*(1-u));}var len=f.Hub("Stolen length",Vector3.Zero);ThreeMove(len,Ride,t=>new Basis(cam,t*8+k),t=>t<go||t>go+.28f?.001f:1);On(ThreeSlab(f,"Length of time",Vector3.Zero,x,SZ,ThreeBoxed(.62f,.24f),.16f,ThreeCool,Surface.Mint,.05f),len).Natural=true;On(ThreeSlab(f,"Length mark",cam*.09f,x,SZ,ThreeBoxed(.06f,.2f),.05f,ThreeGazeInk,Surface.Mint,.01f),len).Natural=true;}
            HcWake(f,"Snap home",u=>pb.Lerp(root,u)+SZ*(.8f*4*u*(1-u)),pull+.1f,.2f,12,.4f,Colors.White,ThreeGazeMint);Brief(f.Light("Time given",HcChest(c,victim)+cam*.6f,2.4f,ThreeCool,Surface.Starburst,.9f),land,.2f);}
        return 1.28f;
    }

    // ── Yzora · the magic lantern ────────────────────────────────────────────
    float ThreeMagicLantern(Casting c)
    {
        c.Beats(.5f,1.26f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (first,second,victim,_,alone)=ThreeWatched(c);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,_,_)=ThreeRank(c,s.Allies);bool answer=!s.Off&&!alone;float late=ThreeSecondTurn+.12f;
        var foot=mid-flat*2.6f-x*.9f;var o=foot+SZ*1.55f;Vector3 Sunk(float t)=>-SZ*(4.0f*(1-Ease(t,.03f,.44f))+4.4f*MathF.Pow(Ease(t,2.74f,3.04f),1.4f));var goal=(HcChest(c,first)+HcChest(c,second))*.5f;var dir=(goal-o);dir-=SZ*(dir.Z*.8f);dir=dir.Normalized();var side=SZ.Cross(dir).Normalized();var up=dir.Cross(side).Normalized();
        var hub=f.Hub("Magic lantern",foot);ThreeMove(hub,t=>foot+Sunk(t)-dir*(.16f*Crest(Math.Clamp((t-1.58f)/.18f,0,1))+.2f*Crest(Math.Clamp((t-late+.02f)/.18f,0,1))));Piece P(Piece p){On(p,hub).Natural=true;return p;}var red=new Color("b02a4a");
        P(ThreeSlab(f,"Lantern box",o-dir*.35f,dir,up,ThreeBoxed(1.5f,1.15f),1.0f,red,Surface.Mint,.08f));P(ThreeSlab(f,"Box roof",o-dir*.35f+up*.64f,dir,side*-1,ThreeBoxed(1.66f,1.16f),.14f,ThreeGazeBrass,Surface.Mint,.04f));foreach(float e in new[]{-1f,1f}){P(ThreeSlab(f,"Box window",o-dir*.35f+side*(.52f*e),dir,up,[new(-.45f,-.3f),new(.45f,-.3f),new(.45f,.12f),new(0,.36f),new(-.45f,.12f)],.07f,new Color("ffd65a"),Surface.Mint,.02f));for(int i=0;i<2;i++)P(f.Limb("Box leg",o-dir*(1.0f-1.3f*i)+side*(.4f*e)-up*.55f,foot-dir*(1.15f-1.6f*i)+side*(.6f*e)-SZ*.2f,.14f,ThreeGazeInk.Lightened(.15f),Surface.Mint));}
        P(ThreeSpun(f,"Chimney",o-dir*.5f+up*.7f,SZ,[(.24f,0),(.24f,.5f),(.34f,.52f),(.34f,.66f),(.2f,.72f),(.2f,.84f),(.42f,.9f),(.1f,1.14f),(0,1.16f)],16,ThreeGazeInk.Lightened(.12f),Surface.Mint));P(ThreeSpun(f,"Lens barrel",o+dir*.4f,dir,[(.46f,0),(.46f,.14f),(.36f,.18f),(.36f,.62f),(.44f,.66f),(.48f,.95f),(.38f,.96f),(.3f,.7f)],22,ThreeGazeBrass,Surface.Mint));P(ThreeSpun(f,"Lens glass",o+dir*1.18f,dir,[(0,.14f),(.2f,.1f),(.36f,0),(0,0)],20,new Color("fff3b8"),Surface.Mint));
        // Three round slides ride through the gate in a long frame. The last one shows a single pupil.
        var slide=f.Hub("Slide frame",o);float Slot(float t)=>1.35f*(1-Ease(t,.66f,1.02f))-1.1f*Ease(t,late-.26f,late-.06f);ThreeMove(slide,t=>o+Sunk(t)+dir*.52f+side*Slot(t));Piece L(Piece p){On(p,slide).Natural=true;return p;}L(ThreeSlab(f,"Slide wood",o,side,up,ThreeBoxed(3.3f,.86f),.14f,new Color("8a5230"),Surface.Mint,.04f));for(int i=0;i<3;i++){var at=o+side*(1.1f*(i-1));L(ThreeSlab(f,"Slide glass",at-dir*.05f,side,up,ThreeOval(.7f,.7f,16),.12f,i==2?ThreeGazePlum:ThreeGazeBone,Surface.Mint,.03f));L(ThreeSlab(f,"Slide eye",at-dir*.14f,side,up,[new(-.28f,0),new(-.1f,-.14f),new(.1f,-.14f),new(.28f,0),new(.1f,.14f),new(-.1f,.14f)],.05f,i==2?new Color("ffe37a"):ThreeGazePlum,Surface.Mint,.01f));}
        // A projected eye is not a picture on a wall. It leaves the beam as a solid gold thing with weight.
        var lens=o+dir*1.3f;var gold=new Color("ffe37a");void Shown(int foe,float go,float land,float size,float hold){var hit=HcChest(c,foe)+cam*.6f;var arc=HcLob(lens,hit,.5f);var n=cam;var eye=f.Hub("Shown eye",Vector3.Zero);ThreeMove(eye,t=>arc(MathF.Pow(Math.Clamp((t-go)/(land-go),0,1),1.3f))-SZ*((hold>2.6f?36f:16f)*MathF.Pow(MathF.Max(0,t-hold),2)),t=>new Basis(cam,-.7f*(1-Ease(t,go,land))+(t>hold?(t-hold)*5:0)),t=>t<go?.001f:(.35f+.65f*Ease(t,go,land))*size*(1+.25f*Crest(Math.Clamp((t-land)/.12f,0,1))));Piece E(Piece p){On(p,eye).Natural=true;return p;}
            E(ThreeSlab(f,"Eye frame",Vector3.Zero,x,SZ,[new(-.95f,0),new(-.55f,-.34f),new(0,-.5f),new(.55f,-.34f),new(.95f,0),new(.55f,.34f),new(0,.5f),new(-.55f,.34f)],.2f,gold,Surface.Mint,.06f));E(ThreeSlab(f,"Eye field",cam*.08f,x,SZ,[new(-.72f,0),new(-.42f,-.24f),new(0,-.36f),new(.42f,-.24f),new(.72f,0),new(.42f,.24f),new(0,.36f),new(-.42f,.24f)],.12f,Colors.White,Surface.Mint,.03f));E(f.Ovoid("Shown iris",cam*.14f,cam,.6f,.16f,new Color("ff9a2a"),Surface.Mint));E(f.Ovoid("Shown pupil",cam*.21f,cam,.3f,.12f,ThreeGazeInk,Surface.Mint));for(int i=0;i<7;i++){float a=MathF.PI*(.14f+.72f*i/6f);var d=x*MathF.Cos(a)+SZ*MathF.Sin(a);E(ThreeSpun(f,"Eye ray",d*(.42f+.34f*MathF.Abs(MathF.Cos(a)))+SZ*.06f,d,[(.09f,0),(.07f,.14f),(0,.42f)],6,i%2==0?gold:Colors.White,Surface.Mint));}
            ThreeTube(f,"Lantern beam",22,14,(u,t)=>lens.Lerp(arc(MathF.Pow(Math.Clamp((t-go)/(land-go),0,1),1.3f)),u),(u,t)=>(.12f+.5f*size*u)*(1-Ease(t,land+.06f,land+.24f))+.001f,ThreeMatter(new("e0a030"),new("fff0a8"),Colors.White,.36f,.7f,new(3,5),new(0,-3),.7f),go,land+.26f,.03f,0);HcBurst(c,HcWorld(foe,.45f),land,size*2.6f,1);ThreeLateChips(f,hit,SX+SZ*.5f,1.9f,12,gold,land+.01f,.14f);Brief(f.Light("Seen",hit+cam*.3f,2.4f*size,Colors.White,Surface.Starburst,.9f),land,.18f);}
        Brief(f.Light("Lamp lit",o+up*.2f+cam*.7f,2.2f,gold,Surface.Starburst,.85f),1.1f,.2f);if(alone){Shown(second,1.34f,1.6f,1.3f,1.98f);
            // With one foe in view the second beam falls on him at once.
            Shown(second,1.92f,2.16f,.95f,2.5f);ThreeFlinch(c,second,2.16f,.07f);}
        else{Shown(first,1.34f,1.6f,.95f,2.0f);Shown(second,1.34f,1.6f,.95f,2.0f);}
        ThreeFocus(f,c);if(answer){Shown(second,late-.24f,late,1.45f,2.7f);ThreeFlinch(c,second,late,.09f);}return 1.26f;
    }

    // ── Khar · the venetian blind ────────────────────────────────────────────
    float ThreeVenetianBlind(Casting c)
    {
        c.Beats(.5f,1.22f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (first,second,victim,_,alone)=ThreeWatched(c);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();bool answer=!s.Off&&!alone;float shut=ThreeSecondTurn-.12f;
        var mid=(HcFoot(c,first)+HcFoot(c,second))*.5f;var strike=mid+SZ*3.0f+flat*.9f;var post=HcFoot(c,victim)+SZ*2.75f-flat*1.35f;float wide=1.9f+(HcFoot(c,first)-HcFoot(c,second)).Length()*.36f;float guard=.62f;
        // It hangs over the foes, swings back and claps shut on both. Then it goes to stand before the one they will both choose.
        Vector3 Way(float t){var p=strike+SZ*(4.6f*(1-Ease(t,.03f,.46f)))+flat*(1.1f*Ease(t,1.2f,1.44f)-2.1f*MathF.Pow(Math.Clamp((t-1.46f)/.14f,0,1),1.5f)+1.0f*Ease(t,1.66f,1.76f));p=p.Lerp(post,Ease(t,1.7f,1.96f))+SZ*(1.0f*Crest(Math.Clamp((t-1.7f)/.26f,0,1)));return p+SZ*(7.6f*MathF.Pow(Ease(t,2.72f,3.0f),1.5f))-flat*(.0f)+flat*(.2f*Crest(Math.Clamp((t-ThreeSecondTurn)/.2f,0,1))*(answer?1:0));}
        float Size(float t)=>1-(1-guard)*Ease(t,1.7f,1.94f);float Swing(float t)=>-.55f*Ease(t,1.2f,1.44f)+.95f*MathF.Pow(Math.Clamp((t-1.46f)/.14f,0,1),1.5f)-.4f*Ease(t,1.62f,1.78f);Basis Lean(float t)=>new Basis(x,Swing(t));
        // Slat angle: a quarter turn lies open, nought is closed.
        float Open(float t)=>1.25f*(1-MathF.Pow(Math.Clamp((t-1.5f)/.1f,0,1),1.4f))+1.2f*Ease(t,1.78f,1.92f)*(answer?1-MathF.Pow(Math.Clamp((t-shut)/.08f,0,1),1.3f):1);float Drop(float t)=>.16f+.84f*Ease(t,.42f,.8f);
        int n=9;var rail=f.Hub("Blind rail",Vector3.Zero);ThreeMove(rail,Way,Lean,Size);Piece R(Piece p){On(p,rail).Natural=true;return p;}R(ThreeSlab(f,"Head rail",Vector3.Zero,x,SZ,ThreeBoxed(wide*2+.24f,.3f),.36f,ThreeGazeBrass,Surface.Mint,.06f));foreach(float e in new[]{-1f,1f}){R(ThreeSpun(f,"Rail end",x*(e*(wide+.12f)),x*e,[(0,-.04f),(.24f,0),(.2f,.12f),(.08f,.3f),(0,.32f)],12,ThreeGazeRed,Surface.Mint));}
        float step=.31f;for(int i=0;i<n;i++){int k=i;var slat=f.Hub("Blind slat",Vector3.Zero);Vector3 Local(float t)=>-SZ*(.26f+step*(k+.5f)*Drop(t));ThreeMove(slat,t=>Way(t)+Lean(t)*(Local(t)*Size(t)),t=>Lean(t)*new Basis(x,Open(t)+.12f*MathF.Sin((t-1.6f)*50+k)*MathF.Exp(-MathF.Max(0,t-1.6f)*8)*Ease(t,1.6f,1.61f)),Size);On(ThreeSlab(f,"Slat",Vector3.Zero,x,SZ,[new(-wide,-.13f),new(-wide+.1f,-.18f),new(wide-.1f,-.18f),new(wide,-.13f),new(wide,.13f),new(wide-.1f,.18f),new(-wide+.1f,.18f),new(-wide,.13f)],.07f,i%2==0?ThreeGazePlum:ThreeGazePlum.Darkened(.22f),Surface.Mint,.02f),slat).Natural=true;foreach(float e in new[]{-.62f,.62f})On(f.Ovoid("Cord knot",x*(wide*e)+cam*.05f,SZ,.14f,.2f,ThreeGazeBone,Surface.Mint),slat).Natural=true;}
        foreach(float e in new[]{-.62f,.62f})ThreeTube(f,"Blind cord",20,6,(u,t)=>Way(t)+Lean(t)*((x*(wide*e)+cam*.1f-SZ*(.1f+(step*n+.25f)*Drop(t)*u))*Size(t)),(u,t)=>.035f*Size(t),ThreeCarvedSkin(new("a08a60"),ThreeGazeBone,Colors.White,.1f),.04f,3.05f,0,0);
        // Behind the slats two red eyes keep watch. They show only while it stands open.
        foreach(float e in new[]{-1f,1f}){var eye=f.Hub("Eye behind",Vector3.Zero);float g=e;ThreeMove(eye,t=>Way(t)+Lean(t)*((x*(g*.55f+.18f*MathF.Sin(t*7))-SZ*(.3f+step*4.4f*Drop(t))+flat*.14f)*Size(t)),t=>Basis.Identity,t=>Size(t)*Math.Clamp(Open(t)*1.3f,0.001f,1)*Ease(t,.6f,.8f)+.001f);ThreeEyeball(f,p=>{On(p,eye).Natural=true;return p;},Vector3.Zero,cam,.52f,ThreeGazeRed);}
        foreach(int m in c.Marks){HcBurst(c,HcWorld(m,.45f),1.6f,alone?3.3f:2.5f,1);Slivers(f,HcChest(c,m)+cam*.6f,SX+SZ*.5f,1.8f,10,ThreeGazePlum,1.61f,.13f);}
        var stop=HcChest(c,victim)-flat*1.5f+SZ*.2f;
        ThreeFocus(f,c,true,stop);if(answer){Brief(f.Light("Clapped shut",stop+cam*.3f+SZ*.3f,2.5f,ThreePale,Surface.Starburst,.9f),shut+.06f,.18f);Brief(f.Floor("Shielded",HcFoot(c,victim)+SZ*.06f,2.8f,ThreePale,Surface.Wave,.8f),shut+.06f,.4f,.3f);if(s.Improved)ThreeLifted(f,c,second,"atkup",shut+.02f);}
        return 1.22f;
    }
}
