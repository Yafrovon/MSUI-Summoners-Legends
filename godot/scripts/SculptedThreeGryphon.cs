using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Gryphon. High places and clean escapes: gold, pale crag stone and sky. Five of its casts take an ally off
// the ground so that a blow goes by underneath, and no two of them get off the ground the same way.
public partial class Valley
{
    static readonly Color ThreeAerieGold=new("ffcb52"),ThreeCrag=new("b9c4dc"),ThreeSky=new("8fdcff"),ThreeDown=new("fff3d6"),ThreeTawny=new("d98a3a");

    static void ThreeCastsGryphon(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Gryphon:1:Beak Strike"]=((v,c)=>v.ThreeStoop(c),.08f,CastMode.Stand);
        t["catalog:Gryphon:2:Watchful Wing"]=((v,c)=>v.ThreeSentinels(c),.05f,CastMode.Stand);
        t["catalog:Gryphon:2:Updraft"]=((v,c)=>v.ThreeWeathervane(c),.02f,CastMode.Stand);
        t["book:Crest"]=((v,c)=>v.ThreeRescueHarness(c),.03f,CastMode.Stand);
        t["book:Breaker"]=((v,c)=>v.ThreeSeaStack(c),.06f,CastMode.Stand);
        t["book:Taran"]=((v,c)=>v.ThreeWindRotor(c),.03f,CastMode.Stand);
        t["book:Glintwing"]=((v,c)=>v.ThreeSunBasket(c),.02f,CastMode.Stand);
        t["book:Cowl"]=((v,c)=>v.ThreeFalconHood(c),.04f,CastMode.Stand);
    }
    // An ally the study leaves out of the fight altogether.
    public void ThreeAbsent(int id)=>Figures[id].Visible=false;
    // Takes only the figure off the ground. Its floor mark stays where it stood.
    void ThreeCarry(Casting c,int m,Func<float,float> high,float end)
    {
        var body=Figures[m].GetChild<Node3D>(0);var home=body.Position;var ride=body.CreateTween();
        ride.TweenMethod(Callable.From<float>(time=>body.Position=home+Vector3.Up*high(c.Clock.Map(time))),0f,c.Clock.Real(end),c.Clock.Real(end));
        ride.TweenCallback(Callable.From(()=>body.Position=home));
    }
    // The blow that would have landed: a dark iron dart from the foe goes through the empty place and into the turf.
    void ThreePassUnder(Sculpt f,Casting c,int m,float at)
    {
        var from=HcChest(c,ThreeStudy!.Foes[0]);var low=HcFoot(c,m)+SZ*.8f;var dir=(low-from).Normalized();float run=from.DistanceTo(low)+1.5f;
        var dart=f.Hub("Foe's dart",from);ThreeMove(dart,t=>from+dir*(run*Math.Clamp((t-at+.2f)/.28f,0,1))-SZ*(1.6f*Ease(t,at+.34f,at+.6f)),_=>HcTurnTo(SX,dir),t=>t<at-.2f||t>at+.62f?.001f:1);
        On(ThreeSpun(f,"Dart iron",from,SX,[(0,-.95f),(.09f,-.9f),(.09f,.1f),(.27f,.14f),(0,.8f)],6,new Color("6b3340"),Surface.Mint),dart).Natural=true;
        HcWake(f,"Dart streak",u=>from+dir*(run*u),at-.2f,.28f,10,.34f,ThreeBad,new Color("8a3a46"));
        Brief(f.Floor("Turf struck",low+dir*1.2f-SZ*.72f,1.8f,ThreeWarm,Surface.Wave,.7f),at+.08f,.3f,.3f);
    }

    // ── Beak Strike · the stooping gryphon ───────────────────────────────────
    float ThreeStoop(Casting c)
    {
        c.Beats(.34f,.44f,0.86f,1.8f);
        var f=DrillFloor(c,1.8f);int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);var hit=HcChest(c,m)+cam*.2f;
        var perch=HcCrown(c,c.Who.Id)+W(K9Dir(c))*.9f+SZ*.8f;var high=perch.Lerp(hit,.42f)+SZ*2.1f;var off=hit+x*2.6f+SZ*.6f;
        // Up off the shoulder, over the top, wings shut on the way down, open again to pull out.
        Vector3 Way(float t)=>t<.44f?perch.Lerp(high,Ease(t,.12f,.44f))+SZ*(.5f*Crest(Ease(t,.12f,.44f))):t<.72f?high.Lerp(hit,MathF.Pow((t-.44f)/.28f,1.5f)):hit.Lerp(off,Ease(t,.72f,1.06f))-SZ*(1.0f*Crest(Ease(t,.72f,1.06f)))+(x*4.5f+SZ*5.5f)*MathF.Pow(Math.Clamp((t-1.02f)/.74f,0,1),1.6f);
        Basis Pose(float t){var v=Way(t+.02f)-Way(t-.02f);if(v.LengthSquared()<1e-6f)v=high-perch;v=v.Normalized();var s=v.Cross(SZ).Normalized();return new Basis(v,s.Cross(v),s);}
        var bird=f.Hub("Stooping gryphon",perch);ThreeMove(bird,Way,Pose,t=>Ease(t,.02f,.18f));
        // Body along x, up along y. Chest, haunch, neck, hooked face, two folded legs and a tufted tail.
        On(ThreeSpun(f,"Body",perch,SX,[(0,-1.05f),(.24f,-.88f),(.34f,-.5f),(.27f,-.1f),(.4f,.32f),(.33f,.66f),(.24f,.86f),(0,.98f)],11,ThreeAerieGold,Surface.Mint),bird).Natural=true;
        On(f.Ovoid("Head",perch+SX*1.08f+SY*.16f,SX,.52f,.62f,ThreeDown,Surface.Mint),bird).Natural=true;
        On(ThreeSlab(f,"Hooked face",perch+SX*1.3f+SY*.14f,SX,SY,[new(-.05f,.2f),new(.24f,.17f),new(.46f,.0f),new(.5f,-.24f),new(.34f,-.12f),new(.08f,-.14f),new(-.05f,-.08f)],.24f,ThreeTawny,Surface.Mint,.06f),bird).Natural=true;
        foreach(float e in new[]{-1f,1f}){
            On(f.Ovoid("Lit eye",perch+SX*1.2f+SY*.26f+SZ*(.22f*e),SZ,.13f,.13f,ThreeSky,Surface.Mint),bird).Natural=true;
            On(ThreeSlab(f,"Ear",perch+SX*.92f+SY*.38f+SZ*(.14f*e),-SX+SY,SY+SX*.3f,[new(0,-.08f),new(.46f,0),new(0,.12f)],.08f,ThreeTawny,Surface.Mint,.02f),bird).Natural=true;
            On(f.Limb("Tucked leg",perch+SX*.5f-SY*.3f+SZ*(.18f*e),perch+SX*1.02f-SY*.5f+SZ*(.18f*e),.15f,ThreeTawny,Surface.Mint),bird).Natural=true;
            // Wings: one arm and six long blades. They clap shut against the body in the fall.
            var root=perch+SX*.42f+SY*.24f+SZ*(.26f*e);var wing=On(f.Hub("Wing",root),bird);float side=e;
            float Open(float t)=>1-.86f*(Ease(t,.44f,.54f)-Ease(t,.7f,.82f));
            wing.Animate=(p,t)=>{p.Node.Position=root-perch;float o=Open(t),beat=.34f*MathF.Sin(t*26)*o*(t>.44f&&t<.8f?0:1);p.Node.Basis=new Basis(SX,side*(-.35f-beat-.5f*(1-o)))*new Basis(SY,side*(1.25f*(1-o)));};
            for(int i=0;i<6;i++){float a=.16f+.2f*i;var way=(SZ*side*MathF.Cos(a*.9f)-SX*MathF.Sin(a*1.1f)).Normalized();float l=1.95f-.17f*i;
                On(ThreeSlab(f,"Flight blade",root-SX*(.05f*i),way,way.Cross(SY),[new(0,-.09f),new(l*.6f,-.17f),new(l*.93f,-.09f),new(l,.02f),new(l*.8f,.14f),new(0,.1f)],.06f,i%2==0?ThreeDown:ThreeAerieGold,Surface.Mint,.018f),wing).Natural=true;}
        }
        On(f.Limb("Tail",perch-SX*.95f,perch-SX*1.75f+SY*.16f,.08f,ThreeTawny,Surface.Mint),bird).Natural=true;On(f.Ovoid("Tail tuft",perch-SX*1.85f+SY*.18f,SX,.22f,.42f,ThreeDown,Surface.Mint),bird).Natural=true;
        HcWake(f,"Stoop line",u=>Way(.46f+.26f*u),.46f,.26f,14,.46f,ThreeDown,ThreeAerieGold);
        HcBurst(c,HcWorld(m),.72f,3f,2);Slivers(f,hit,x+SZ*.3f,1.6f,10,ThreeWarm,.73f,.12f);
        // The strike shaves a long curl of horn off whatever the foe wears. It springs away and rolls to rest.
        var curl0=hit+cam*.3f;ThreeLoft(f,"Horn curl",4,40,(u,v,t)=>{
            float g=Math.Max(0,t-.74f),k=Ease(t,.72f,.92f);float a=v*MathF.Tau*2.2f*k+g*7;float r=.12f+.34f*v;
            var at=curl0+x*(-1.6f*Math.Min(g,.62f))+SZ*(Math.Max(HcFoot(c,m).Z+.42f-curl0.Z,2.0f*g-6.4f*g*g)-2.2f*Ease(t,1.5f,1.74f));
            return at+(x*MathF.Cos(a)+SZ*MathF.Sin(a))*(r*k)+cam*((u-.5f)*.4f*k+.16f*v);
        },ThreeMatter(new("b06a24"),new("ffd98a"),ThreeDown,1,.3f,new(2,22),Vector2.Zero,.72f,.4f),.72f,1.76f,0,0);
        return .44f;
    }

    // ── Watchful Wing · the two sentinels ────────────────────────────────────
    float ThreeSentinels(Casting c)
    {
        c.Beats(.62f,.78f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);
        float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.35f;var line=mid-flat*2.1f;
        foreach(float e in new[]{-1f,1f}){
            // Two crag stone watchers stand up behind the party, facing in.
            var foot=line+along*(half*e);var inw=-along*e;float d=e<0?0:.05f;
            var post=f.Hub("Stone sentinel",foot);ThreeMove(post,t=>foot-SZ*(4.6f*(1-Ease(t,.03f+d,.5f+d))+4.9f*Ease(t,1.96f+d,2.4f+d)));
            Piece P(Piece p){On(p,post).Natural=true;return p;}
            P(ThreeSpun(f,"Plinth",foot,SZ,[(0,0),(.72f,0),(.72f,.22f),(.56f,.3f),(.52f,.62f),(.66f,.7f),(.62f,.82f),(0,.82f)],8,ThreeCrag,Surface.Masonry));
            P(ThreeSlab(f,"Gold rune",foot+flat*.56f+SZ*.46f,along,SZ,[new(0,.15f),new(.2f,0),new(0,-.15f),new(-.2f,0)],.06f,ThreeAerieGold,Surface.Mint,.02f));
            var hip=foot+SZ*.8f;
            P(ThreeSlab(f,"Seated body",hip-inw*.05f,inw,SZ,[new(-.62f,0),new(.42f,0),new(.5f,.12f),new(.4f,.3f),new(.44f,1.05f),new(.28f,1.42f),new(-.06f,1.4f),new(-.32f,.95f),new(-.66f,.62f),new(-.74f,.25f)],.62f,ThreeCrag,Surface.Mint,.16f));
            P(f.Limb("Fore leg",hip+inw*.34f+SZ*.9f+flat*.18f,hip+inw*.52f+flat*.18f,.22f,ThreeCrag,Surface.Mint));
            P(ThreeSpun(f,"Gold collar",hip+SZ*1.32f+inw*.1f,(SZ+inw*.3f).Normalized(),[(.3f,-.08f),(.4f,-.05f),(.4f,.06f),(.3f,.09f)],12,ThreeAerieGold,Surface.Mint));
            // The head turns from the party to the foe when the wings meet.
            var nape=hip+SZ*1.55f+inw*.12f;var head=On(f.Hub("Watching head",nape),post);head.Animate=(p,t)=>{p.Node.Position=nape-foot;p.Node.Basis=new Basis(SZ,e*(-.9f+.9f*Ease(t,.62f,.9f)));};
            Piece H(Piece p){On(p,head).Natural=true;return p;}
            H(f.Ovoid("Stone head",nape+SZ*.12f+inw*.1f,inw,.62f,.78f,ThreeCrag,Surface.Mint));
            H(ThreeSlab(f,"Stone beak",nape+inw*.42f+SZ*.1f,inw,SZ,[new(-.05f,.2f),new(.26f,.14f),new(.44f,-.06f),new(.42f,-.3f),new(.28f,-.14f),new(-.05f,-.12f)],.24f,ThreeAerieGold,Surface.Mint,.05f));
            foreach(float w in new[]{-1f,1f}){H(f.Ovoid("Waking eye",nape+inw*.36f+SZ*.2f+flat*(.25f*w),flat,.17f,.17f,ThreeSky,Surface.Mint));
                H(ThreeSlab(f,"Stone ear",nape-inw*.06f+SZ*.36f+flat*(.16f*w),SZ,inw,[new(0,-.12f),new(.42f,-.04f),new(0,.14f)],.1f,ThreeCrag,Surface.Mint,.03f));}
            // One wing each, thrown inward over the line until the two gold tips lock.
            var shoulder=hip+SZ*1.2f-inw*.1f-flat*.1f;var wing=On(f.Hub("Thrown wing",shoulder),post);
            float Spread(float t)=>Ease(t,.56f+d,1.05f)*(1-Ease(t,1.72f+d,1.98f+d));
            wing.Animate=(p,t)=>{p.Node.Position=shoulder-foot;p.Node.Basis=new Basis(flat,-e*1.05f*(1-Spread(t)))*Basis.Identity.Scaled(Vector3.One*1f);};
            float span=half+.15f;
            for(int i=0;i<9;i++){
                float q=(i+.5f)/9;int me=i;var top=inw*(span*q)+SZ*(.62f+.95f*MathF.Sin(q*MathF.PI*.62f));float l=1.5f+.85f*q;var way=(-SZ+inw*(.12f+.5f*q)).Normalized();
                var blade=On(f.Hub("Stone plume",shoulder+top),wing);blade.Animate=(p,t)=>{p.Node.Position=top*(.32f+.68f*Spread(t));p.Node.Basis=new Basis(flat,-e*(.9f-.8f*q)*(1-Spread(t)));};
                On(ThreeSlab(f,"Plume",shoulder+top,way,way.Cross(flat),[new(-.12f,-.16f),new(.3f,-.26f),new(l*.8f,-.24f),new(l,0),new(l*.8f,.2f),new(.3f,.24f),new(-.12f,.14f)],.17f,i%2==0?ThreeCrag:new Color("dbe4f6"),Surface.Mint,.05f),blade).Natural=true;
                On(ThreeSlab(f,"Lit quill",shoulder+top+flat*.1f,way,way.Cross(flat),[new(0,-.035f),new(l*.86f,0),new(0,.035f)],.04f,ThreeAerieGold,Surface.Mint,.01f),blade).Natural=true;
                Brief(f.Light("Plume set",foot+shoulder-foot+top+way*(l*.5f)+flat*.3f,1.1f,ThreeWarm,Surface.Starburst,.8f),.82f+.025f*me,.14f).Lavish=me%2==1;
            }
        }
        Brief(f.Light("Tips locked",line+SZ*3.4f+flat*.3f,2.8f,ThreeAerieGold,Surface.Starburst,.95f),1.05f,.26f);
        foreach(int m in c.Marks){Brief(f.Floor("Watched ground",HcFoot(c,m)+SZ*.06f,2.8f,ThreeAerieGold,Surface.Wave,.8f),1.07f,.45f,.3f);}
        return .78f;
    }

    // ── Updraft · the gold weathervane ───────────────────────────────────────
    float ThreeWeathervane(Casting c)
    {
        c.Beats(.62f,.78f,1.2f,2.46f);
        var f=DrillFloor(c,2.46f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var ahead=W(K9Dir(c));ahead=(ahead-SZ*ahead.Z).Normalized();
        var foot=mid-flat*2.3f;var hub=foot+SZ*3.1f;
        Vector3 Post(float t)=>-SZ*(4.6f*(1-Ease(t,.03f,.44f))+5f*Ease(t,1.94f,2.36f));
        // It hunts about in still air, then the gust takes it and it swings hard round to point at the foe.
        float Bear(float t)=>2.5f+.5f*MathF.Sin(t*7)*Ease(t,.3f,.5f)*(1-Ease(t,.66f,.8f))-2.5f*Ease(t,.74f,1.05f)+.34f*MathF.Sin((t-1.05f)*17)*MathF.Exp(-Math.Max(0,t-1.05f)*6)*(t>1.05f?1:0);
        var post=f.Hub("Vane post",foot);ThreeMove(post,t=>foot+Post(t));
        On(ThreeSpun(f,"Post iron",foot,SZ,[(0,0),(.5f,.02f),(.42f,.18f),(.16f,.34f),(.11f,1.3f),(.22f,1.4f),(.22f,1.52f),(.1f,1.62f),(.08f,2.8f),(.24f,2.9f),(.08f,3.05f),(0,3.05f)],10,new Color("5a78c8"),Surface.Mint),post).Natural=true;
        for(int i=0;i<4;i++){float a=i*MathF.PI/2+.4f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);On(f.Limb("Quarter arm",foot+SZ*1.46f,foot+SZ*1.46f+o*.72f,.09f,ThreeAerieGold,Surface.Mint),post).Natural=true;On(f.Ovoid("Quarter ball",foot+SZ*1.46f+o*.82f,o,.24f,.24f,ThreeSky,Surface.Mint),post).Natural=true;}
        var vane=f.Hub("Vane",hub);ThreeMove(vane,t=>hub+Post(t),t=>new Basis(SZ,Bear(t)));var y=SZ;
        Piece V(Piece p){On(p,vane).Natural=true;return p;}
        V(f.Limb("Vane shaft",hub-ahead*1.7f,hub+ahead*1.7f,.12f,ThreeAerieGold,Surface.Mint));
        V(ThreeSlab(f,"Arrow head",hub+ahead*1.7f,ahead,y,[new(-.1f,-.34f),new(.75f,0),new(-.1f,.34f),new(.08f,0)],.14f,ThreeAerieGold,Surface.Mint,.04f));
        V(ThreeSlab(f,"Arrow tail",hub-ahead*1.7f,ahead,y,[new(.35f,0),new(-.1f,.44f),new(-.62f,.44f),new(-.26f,0),new(-.62f,-.44f),new(-.1f,-.44f)],.12f,ThreeSky,Surface.Mint,.04f));
        // The striding gryphon cut out of plate on top of it.
        V(ThreeSlab(f,"Striding gryphon",hub+SZ*.12f,ahead,y,[new(-.86f,.0f),new(-.7f,.0f),new(-.58f,.42f),new(-.3f,.48f),new(.16f,.4f),new(.3f,.0f),new(.46f,.0f),new(.44f,.46f),new(.72f,.5f),new(.78f,.32f),new(.92f,.44f),new(.62f,.72f),new(.6f,1.0f),new(.78f,1.0f),new(.98f,.88f),new(.96f,1.12f),new(.72f,1.32f),new(.44f,1.36f),new(.3f,1.56f),new(.26f,1.26f),new(.1f,1.02f),new(-.2f,1.7f),new(-.5f,1.98f),new(-.96f,2.02f),new(-.72f,1.76f),new(-1.02f,1.62f),new(-.7f,1.44f),new(-.86f,1.24f),new(-.5f,1.08f),new(-.62f,.78f),new(-.94f,.6f),new(-1.18f,.84f),new(-1.12f,1.14f),new(-1.34f,1.2f),new(-1.32f,.76f),new(-1.04f,.4f)],.16f,ThreeAerieGold,Surface.Mint,.045f));
        V(f.Ovoid("Vane eye",hub+ahead*.7f+SZ*1.25f+flat*.09f,flat,.15f,.12f,ThreeSky,Surface.Mint));
        // The gust itself: three broad ribbons of air come up out of the grass, bend with the vane and run ahead.
        for(int i=0;i<3;i++){
            int m=order[Math.Min(i,order.Length-1)];var low=HcFoot(c,m)-ahead*1.7f+flat*.2f;int me=i;
            ThreeLoft(f,"Rising gust",6,36,(u,v,t)=>{
                float head=Ease(t,.78f+.06f*me,1.3f+.06f*me),tail=Ease(t,1.12f+.06f*me,1.74f+.06f*me);float q=Mathf.Lerp(tail,head,v);
                var p=low+ahead*(6.2f*q*q)+SZ*(-.3f+3.1f*MathF.Sin(q*2.0f)*(1-.25f*q))+flat*(.5f*MathF.Sin(q*7+me));float w=(u-.5f)*2;
                return p+(flat*.5f+SZ*.62f)*(w*.5f*MathF.Sin(MathF.PI*v))+ahead*(.14f*(1-w*w));
            },ThreeMatter(new("5fb6ea"),new("d4f3ff"),Colors.White,.42f,.5f,new(3,9),new(0,-4),.62f,.5f,0,.8f),.78f+.06f*me,1.74f+.06f*me,0,0);
            // Loose down goes up with it.
            for(int j=0;j<4;j++){float a=j*2.4f+i;var at=HcFoot(c,m)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.8f;float go=.84f+.07f*j+.05f*i;
                var down=ThreeSlab(f,"Loose down",at,ahead+SZ*.4f,flat,[new(-.4f,0),new(-.1f,-.14f),new(.3f,-.1f),new(.5f,0),new(.3f,.1f),new(-.1f,.14f)],.04f,j%2==0?ThreeDown:ThreeAerieGold,Surface.Mint,.012f);down.Natural=true;
                down.Path.AddRange([at-SZ*.3f,at+SZ*1.6f+ahead*.5f,at+SZ*2.6f+ahead*2.6f,at+SZ*2.4f+ahead*6f,at+SZ*.4f+ahead*8.5f-SZ*1.4f]);down.PathAt.AddRange([0,.2f,.44f,.74f,1.15f]);down.SpinDegreesPerSecond=300;HcSpan(down,go,go+1.15f,.02f);}
            ThreeCarry(c,m,t=>.62f*Ease(t,.94f+.05f*me,1.14f+.05f*me)*(1-Ease(t,1.3f+.05f*me,1.54f+.05f*me)),1.7f);
        }
        return .78f;
    }

    // ── Crest · the rescue harness ───────────────────────────────────────────
    float ThreeRescueHarness(Casting c)
    {
        c.Beats(.84f,1.22f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;bool alone=s.Miss;int m=alone?c.Who.Id:c.Marks[0],foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var foot=HcFoot(c,m);var chest=HcChest(c,m);float fat=alone?1.15f:.72f;var ember=new Color("ff7a2a");
        float High(float t)=>alone?0:2.3f*Ease(t,.86f,1.24f)*(1-Ease(t,2.3f,2.66f));
        if(!alone)ThreeCarry(c,m,High,2.7f);
        // Three straps of glowing hide come down on a line, close round the body and are drawn tight on gold buckles.
        float Drop(float t)=>7f*(1-Ease(t,.04f,.46f))+7.5f*Ease(t,2.66f,3.04f);
        Vector3 At(float t)=>chest+SZ*(High(t)+Drop(t));Vector3 Eye(float t)=>At(t)+SZ*(1.9f+.12f*MathF.Sin(t*6)*(1-Ease(t,.8f,.9f)));
        var hide=new Func<ShaderMaterial>(()=>ThreeMatter(new("7a2414"),ember,new("ffd98a"),1,.35f,new(2,18),new(0,.6f),.74f,.7f));
        for(int i=0;i<2;i++){float z=i==0?.34f:-.32f;int me=i;
            ThreeLoft(f,"Hide belt",3,32,(u,v,t)=>{float a=v*MathF.Tau,shut=Ease(t,.46f+.08f*me,.68f+.08f*me);float r=fat*(1.55f-.55f*shut)+.03f*MathF.Sin(t*30)*(t>.86f&&t<1.0f?1:0);return At(t)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r+SZ*(z+(u-.5f)*.26f);},hide(),.04f,3.04f,0,0);
            var buckle=f.Hub("Gold buckle",chest);ThreeMove(buckle,t=>At(t)+flat*(fat*(1.55f-.55f*Ease(t,.46f+.08f*me,.68f+.08f*me))+.08f)+SZ*z);
            On(ThreeSlab(f,"Buckle",chest,x,SZ,[new(-.26f,-.2f),new(.26f,-.2f),new(.32f,0),new(.26f,.2f),new(-.26f,.2f),new(-.32f,0)],.12f,ThreeAerieGold,Surface.Mint,.04f),buckle).Natural=true;
            Brief(f.Light("Buckled",chest+flat*fat+SZ*z,1.4f,ThreeWarm,Surface.Starburst,.9f),.66f+.08f*i,.16f);}
        for(int i=0;i<4;i++){float a=i*MathF.PI/2+.7f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            ThreeLoft(f,"Riser",3,12,(u,v,t)=>(At(t)+o*fat+SZ*.34f).Lerp(Eye(t),v)+o*(.1f*MathF.Sin(v*MathF.PI))+SZ.Cross(o)*((u-.5f)*.17f),hide(),.04f,3.04f,0,0);}
        var ring=f.Hub("Lifting ring",chest);ThreeMove(ring,Eye);
        var rim=On(f.Add("Ring gold",Shape.Torus,chest,.72f,.72f,ThreeAerieGold,Surface.Mint,Aim(flat)),ring);rim.Thickness=.16f;rim.Natural=true;
        // The line above it is a live cord of fire. After the miss it leaves the ring and becomes a whip.
        bool answer=!alone&&!s.Off;const float crack=2.02f;var goal=HcChest(c,foe)+cam*.2f;
        ThreeTube(f,"Fire line",60,7,(u,t)=>{
            var from=Eye(t)+SZ*.3f;var hung=from+SZ*(10f*u)+x*(.1f*MathF.Sin(u*9-t*8));if(!answer||t<1.7f)return hung;
            float g=Ease(t,1.7f,crack),back=Ease(t,2.14f,2.42f);float reach=Mathf.Lerp(g,0,back);
            var whip=from.Lerp(goal,u*reach)+SZ*(2.6f*MathF.Sin(MathF.PI*u)*(1-g)+.35f*MathF.Sin(u*13-t*34)*(1-u)*(1-.6f*g))+SZ*(4.2f*u*Crest(g));
            return hung.Lerp(whip,Ease(t,1.7f,1.82f)*(1-back))+(back>0?SZ*(10f*u*0):Vector3.Zero);
        },(u,t)=>.085f*(1-.55f*u)+.02f*MathF.Sin(u*50-t*20),ThreeMatter(new("c22a10"),ember,new("fff0b0"),1,.9f,new(2,30),new(0,-3),.62f),.04f,3.04f,0,0);
        if(!alone){
            Brief(f.Floor("Left ground",foot+SZ*.06f,2.6f,ThreeWarm,Surface.Wave,.8f),.9f,.4f,.3f);
            if(!s.Off)ThreePassUnder(f,c,m,1.6f);
            if(answer){HcBurst(c,HcWorld(foe),crack,3.6f,3);ThreeFlinch(c,foe,crack,.12f);Slivers(f,goal,(goal-chest).Normalized(),2.2f,14,ember,crack,.14f);Brief(f.Light("Whip crack",goal,3f,ThreeWarm,Surface.Starburst,.95f),crack,.2f);
                }
            Brief(f.Floor("Set down",foot+SZ*.06f,2.4f,ThreeWarm,Surface.Wave,.8f),2.64f,.36f,.3f);
        }else{Brief(f.Light("Drawn tight",chest+cam*.8f,2.6f,ThreeWarm,Surface.Starburst,.85f),1.58f,.24f);}
        return 1.22f;
    }

    // ── Breaker · the sea stack ──────────────────────────────────────────────
    float ThreeSeaStack(Casting c)
    {
        c.Beats(.84f,1.22f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;bool alone=s.Miss;int m=alone?c.Who.Id:c.Marks[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam);
        var foot=HcFoot(c,m);var slate=new Color("4e6f8c");var pale=new Color("7fa6bd");var brine=new Color("5fe0d0");
        float High(float t)=>alone?0:2.35f*Ease(t,.62f,1.2f)*(1-Ease(t,2.38f,2.76f));
        if(!alone)ThreeCarry(c,m,High,2.8f);
        // Eleven six sided pillars, no two of a height, come up shoulder to shoulder and take the ally with them.
        for(int i=0;i<11;i++){
            float a=i*2.4f,r=i==0?0:alone?1.7f:.52f+.2f*(i%3);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r;int me=i;float drop=i==0?0:alone?0:.12f+.62f*((i*7)%5)/4f;float late=.03f*(i%4);var home=foot+o;
            if(alone&&i==0)continue;float stand=1.3f+.35f*(i%3);
            var pillar=f.Hub("Basalt pillar",home);ThreeMove(pillar,t=>home+SZ*(alone?-3.3f+(3.3f-2.9f+stand)*Ease(t,.4f+late,1.0f+late)-stand*0-(3.4f)*Ease(t,2.5f,2.95f):High(Math.Max(0,t-late*(t<1.5f?1:0)))-3f-drop*Ease(t,.66f,1.1f)));
            On(ThreeSpun(f,"Pillar stone",home,SZ,[(0,-1.6f),(.44f,-1.6f),(.44f,2.86f),(.36f,2.98f),(0,3.0f)],6,i%2==0?slate:pale,Surface.Mint),pillar).Natural=true;
            for(int j=0;j<2;j++)On(ThreeSpun(f,"Tide line",home+SZ*(2.2f-1.05f*j-.2f*(i%3)),SZ,[(.43f,-.05f),(.485f,0),(.43f,.05f)],6,brine,Surface.Mint),pillar).Natural=true;
        }
        // Water it brought up with it runs off the sides and stands in a skirt at the bottom.
        if(!alone)ThreeTurn(f,"Running brine",30,14,_=>foot,_=>Basis.Identity,(u,v,t)=>{float h=High(t),g=Ease(t,.66f,1.0f);float z=h*(1-v);float r=1.12f+.1f*MathF.Sin(u*MathF.Tau*9+v*3)+.55f*MathF.Pow(v,4)+.07f*MathF.Sin(v*20-t*20);return (r*g,Math.Max(.03f,z-.1f)-.3f*Ease(t,2.5f,2.8f));},
            ThreeMatter(new("1d7f94"),brine,Colors.White,.34f,.45f,new(16,5),new(0,-3.4f),.6f,0,.7f),.66f,2.8f,.05f,.1f);
        Brief(f.Floor("Broken ground",foot+SZ*.06f,3.6f,brine,Surface.Wave,.85f),.64f,.5f,.3f);
        if(!alone){
            // Two old troubles do not come up with it: they slide off the edge.
            ThreeLifted(f,c,m,"slow",.84f,-.62f);ThreeLifted(f,c,m,"poison",1.0f,.62f);
            if(!s.Off){ThreePassUnder(f,c,m,1.6f);
                Brief(f.Light("Stone struck",foot+SZ*1f+cam*1.2f,2.6f,ThreeWarm,Surface.Starburst,.9f),1.52f,.2f);
                for(int i=0;i<9;i++){float a=i*2.4f;var chip=ThreeSlab(f,"Stone chip",foot+SZ*1.1f+cam*1.1f,SX,SY,[new(-.16f,-.1f),new(.1f,-.16f),new(.18f,.08f),new(-.06f,.17f)],.14f,i%2==0?slate:pale,Surface.Mint,.04f);chip.Natural=true;
                    Arc(chip,foot+SZ*1.1f+cam*1.1f,foot+x*(1.9f*MathF.Cos(a))+flat*(1.6f+.6f*MathF.Sin(a))-SZ*.2f,1f+.3f*(i%3));Brief(chip,1.54f,.6f);chip.FadeOut=.02f;chip.SpinDegreesPerSecond=400;}
                ThreeTurn(f,"Spray crown",24,6,_=>foot+SZ*.4f,_=>Basis.Identity,(u,v,t)=>{float k=Math.Clamp((t-1.54f)/.5f,0,1);return (1.2f+1.3f*k*v,(2.1f*MathF.Sin(MathF.PI*MathF.Pow(k,.7f))*(.6f+.4f*MathF.Cos(u*MathF.Tau*7)))*v);},ThreeMatter(new("1d7f94"),brine,Colors.White,.6f,.45f,new(12,4),new(0,-3),.55f),1.54f,2.04f,0,.08f);
                if(s.Improved){
                    HcGrow(f.Floor("Salt spring",foot+SZ*.07f,2.6f,ThreeGood,Surface.Wave,.8f),2.2f,.2f,2.9f);}
            }
        }
        return 1.22f;
    }

    // ── Taran · the wind rotor ───────────────────────────────────────────────
    float ThreeWindRotor(Casting c)
    {
        c.Beats(.82f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;bool alone=s.Miss;int m=alone?c.Who.Id:c.Marks[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var foot=HcFoot(c,m)+SZ*.12f;var jade=new Color("4fd69a");var mint=new Color("c4ffe2");
        float High(float t)=>alone?0:2.2f*Ease(t,.7f,1.14f)*(1-Ease(t,2.26f,2.62f))+.07f*MathF.Sin(t*9)*Ease(t,1.1f,1.2f)*(1-Ease(t,2.2f,2.3f));
        if(!alone)ThreeCarry(c,m,High,2.66f);
        // Eight pitched blades of jade round a gold cup. It spins up under the feet and flies.
        float Turn(float t)=>t<.3f?0:34f*(MathF.Pow(Math.Clamp((t-.3f)/.9f,0,1),2)*.45f+Math.Max(0,t-1.2f))-(t>2.4f?17f*(t-2.4f):0);
        Vector3 Seat(float t)=>foot+SZ*(alone?1.35f*Ease(t,.6f,1.0f):High(t))-SZ*(2.2f*(1-Ease(t,.03f,.34f))+(alone?5.0f:2.4f)*Ease(t,2.66f,3.04f));
        Basis Pose(float t)=>alone?new Basis(SZ.Cross(W(K9Dir(c))).Normalized(),1.35f*Ease(t,.66f,1.1f))*new Basis(SZ,Turn(t)):new Basis(flat,.07f*MathF.Sin(t*8))*new Basis(SZ,Turn(t));
        if(alone)foot+=W(K9Dir(c))*1.7f;
        var rotor=f.Hub("Wind rotor",foot);ThreeMove(rotor,Seat,Pose);
        On(ThreeSpun(f,"Gold cup",foot,SZ,[(0,-.42f),(.2f,-.34f),(.42f,-.1f),(.58f,.02f),(.5f,.08f),(.3f,0),(0,-.04f)],14,ThreeAerieGold,Surface.Mint),rotor).Natural=true;
        On(f.Ovoid("Cup stone",foot-SZ*.42f,SZ,.26f,.34f,mint,Surface.Mint),rotor).Natural=true;
        for(int i=0;i<8;i++){float a=i*MathF.Tau/8;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var side=(SZ.Cross(o)*.86f+SZ*.5f).Normalized();
            On(ThreeSlab(f,"Jade blade",foot+o*.46f,o,side,[new(0,-.12f),new(.5f,-.34f),new(1.25f,-.4f),new(1.52f,-.1f),new(1.42f,.24f),new(.9f,.2f),new(0,.14f)],.08f,i%2==0?jade:mint,Surface.Mint,.025f),rotor).Natural=true;
            On(ThreeSlab(f,"Gold tip",foot+o*1.96f,o,side,[new(-.16f,-.3f),new(.04f,-.08f),new(-.06f,.2f),new(-.2f,.2f)],.11f,ThreeAerieGold,Surface.Mint,.03f),rotor).Natural=true;}
        // Its down draught: a fluted sleeve of air that presses the grass flat.
        if(!alone){
            ThreeTurn(f,"Down draught",32,12,_=>HcFoot(c,m)+SZ*.04f,_=>Basis.Identity,(u,v,t)=>{float g=Ease(t,.72f,.96f)*(1-Ease(t,2.3f,2.6f));float h=Math.Max(.05f,High(t)-.1f);return ((1.15f+.85f*MathF.Pow(1-v,2.4f)+.1f*MathF.Sin(u*MathF.Tau*8+v*7-t*26))*g,h*v);},
                ThreeMatter(new("2f9f78"),jade,Colors.White,.2f,.45f,new(16,5),new(2.2f,4f),.62f,0,.5f,.86f),.72f,2.6f,.06f,.1f);
            for(int i=0;i<4;i++)Brief(f.Floor("Pressed grass",HcFoot(c,m)+SZ*.06f,3.2f+.3f*i,mint,Surface.Wave,.7f),.84f+.34f*i,.42f,.4f);
            if(!s.Off){ThreePassUnder(f,c,m,1.6f);
                // The near miss feeds it: four gold tips fly off the blades and are paid into the bar.
                var end=HcCrown(c,m)+SZ*.62f;for(int i=0;i<4;i++){float a=i*MathF.PI/2;var from=foot+SZ*2.2f+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.9f;float go=1.66f+.03f*i;
                    var chip=ThreeSlab(f,"Paid tip",from,SX,SZ,[new(-.2f,-.12f),new(.26f,0),new(-.2f,.12f)],.1f,ThreeAerieGold,Surface.Mint,.03f);chip.Natural=true;Arc(chip,from,end+SZ.Cross(cam)*(-.6f+.4f*i),.9f);Brief(chip,go,.24f);chip.FadeOut=.01f;chip.SpinDegreesPerSecond=700;}
                }
        }
        return 1.2f;
    }

    // ── Glintwing · the sun basket ───────────────────────────────────────────
    float ThreeSunBasket(Casting c)
    {
        c.Beats(.84f,1.22f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;bool alone=s.Miss;int m=alone?c.Who.Id:c.Marks[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var foot=HcFoot(c,m);var wick=new Color("ffe08a");float fat=alone?1.7f:1.02f,tall=alone?2.5f:1.35f;bool share=!alone&&!s.Off;const float part=1.68f;
        float High(float t)=>alone?0:2.2f*Ease(t,.86f,1.24f)*(1-Ease(t,2.2f,2.56f));
        if(!alone)ThreeCarry(c,m,High,2.6f);
        // Twenty four golden withies grow round the ally and weave themselves into a basket. Loops of the same
        // stuff go over the top into a handle, and a sun bead hangs from it. After the miss the basket comes apart
        // strand by strand and is woven again as three shields, one before each ally.
        int n=36;var posts=share?s.Allies:[m];
        for(int i=0;i<n;i++){
            float a0=i*MathF.Tau/n;int me=i;int to=posts[i%posts.Length];var pf=HcFoot(c,to)+flat*1.35f+SZ*1.2f;var x=SZ.Cross(flat);int nth=i/posts.Length;
            Vector3 Wove(float v,float t){float g=Ease(t,.06f+.012f*(me%8),.7f);float q=Math.Min(v,g);float a=a0+(me%2==0?1:-1)*1.5f*q;float r=fat*(.55f+.55f*MathF.Sin(.35f+q*1.5f))*(1+.05f*(me%2==0?1:-1)*MathF.Cos(q*26));return foot+SZ*(High(t)+tall*q-.05f)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r;}
            Vector3 Shield(float v,float t){float k=(nth-5.5f)/5.5f;bool warp=nth%2==0;float w=(v-.5f)*2;float bulge=.34f*(1-.5f*(w*w+k*k));float reach=MathF.Sqrt(Math.Max(.08f,1-k*k*.82f));
                return pf+(warp?x*(k*1.02f)+SZ*(w*1.2f*reach):x*(w*1.02f*reach)+SZ*(k*1.2f))+flat*(bulge+.06f*MathF.Cos(w*9+me));}
            ThreeTube(f,"Golden withy",26,5,(v,t)=>{
                var p=Wove(v,t);if(share){float g=Ease(t,part+.012f*(me%9),part+.34f+.012f*(me%9));if(g>0)p=p.Lerp(Shield(v,t),g)+SZ*(1.2f*Crest(g));p-=SZ*(3.4f*Ease(t,2.68f,3.06f));}
                else p+=alone?-SZ*(3.6f*Ease(t,2.6f,3.04f)):SZ*(9.5f*MathF.Pow(Math.Clamp((t-2.44f)/.62f,0,1),1.8f));
                return p;},(v,t)=>.058f,ThreeMatter(new("8a4f0c"),new("e8a02c"),wick,1,.26f,new(2,12),new(0,-.6f),.7f),.06f+.012f*(me%8),3.08f,0,0);
        }
        if(!alone){
            var top=foot+SZ*(tall+1.45f);Vector3 Ride(float t)=>SZ*High(t)+(s.Off?SZ*(9.5f*MathF.Pow(Math.Clamp((t-2.44f)/.62f,0,1),1.8f)):Vector3.Zero);
            for(int e=0;e<2;e++){var o=e==0?SX:SY;ThreeTube(f,"Handle",30,6,(u,t)=>{float g=Ease(t,.5f,.8f),w=(u*2-1)*g;var p=foot+Ride(t)+o*(fat*w)+SZ*(tall-.1f+1.5f*MathF.Sqrt(Math.Max(0,1-w*w)));return s.Off||t<part?p:p-SZ*(9f*MathF.Pow(t-part,2)*2)+o*(1.4f*(t-part)*(u-.5f));},(u,t)=>.075f*Ease(t,.5f,.56f),ThreeMatter(new("8a4f0c"),new("e8a02c"),wick,1,.26f,new(2,16),new(0,-.6f),.72f),.5f,s.Off?3.08f:2.36f,0,0);}
            var bead=f.Hub("Sun bead",top);ThreeMove(bead,t=>top+Ride(t)+(s.Off?Vector3.Zero:SZ*(9.5f*MathF.Pow(Math.Clamp((t-part)/.8f,0,1),1.8f))),t=>new Basis(SZ,t*2),t=>Ease(t,.7f,.86f));
            On(ThreeSpun(f,"Bead",top,SZ,[(0,-.4f),(.3f,-.24f),(.42f,0),(.3f,.24f),(0,.4f)],8,new Color("fff2b0"),Surface.Mint),bead).Natural=true;On(f.Light("Bead glow",top,2.4f,ThreeAerieGold,Surface.Corona,.6f),bead);
            for(int i=0;i<8;i++){float a=i*MathF.Tau/8;var o=SZ.Cross(cam)*MathF.Cos(a)+SZ*MathF.Sin(a);On(ThreeSlab(f,"Bead ray",top+o*.52f,o,o.Cross(cam),[new(0,-.07f),new(i%2==0?.42f:.26f,0),new(0,.07f)],.06f,ThreeAerieGold,Surface.Mint,.015f),bead).Natural=true;}
            Brief(f.Floor("Lifted off",foot+SZ*.06f,2.6f,ThreeAerieGold,Surface.Wave,.8f),.9f,.4f,.3f);
            if(share){ThreePassUnder(f,c,m,1.6f);foreach(int a in posts){Brief(f.Light("Woven shut",HcChest(c,a)+flat*1.7f,2.2f,ThreeAerieGold,Surface.Starburst,.85f),2.06f,.24f);}}

        }
        return 1.22f;
    }

    // ── Cowl · the falcon hood ───────────────────────────────────────────────
    float ThreeFalconHood(Casting c)
    {
        c.Beats(.84f,1.22f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;bool alone=s.Miss;int m=alone?c.Who.Id:c.Marks[0],foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var foot=HcFoot(c,m);var prey=HcFoot(c,foe);bool hunt=!alone&&!s.Off;var hide=new Color("3a1f63");float big=alone?1.75f:1.12f,tall=alone?3.2f:2.3f;
        float High(float t)=>alone?0:2.15f*Ease(t,.8f,1.2f)*(1-(s.Off?Ease(t,2.2f,2.52f):Ease(t,1.72f,1.98f)));
        if(!alone)ThreeCarry(c,m,High,2.6f);
        const float hit=2.04f;
        // A hood of dark hide: closed over the ally it is a refuge. Turned over in the air it is a claw.
        Vector3 Place(float t){
            var over=foot+SZ*(6.5f*(1-Ease(t,.04f,.5f))+High(t));if(!hunt)return over+SZ*(alone?-4.2f*Ease(t,2.66f,3.06f):Math.Max(0,2.15f*Ease(t,2.2f,2.52f))+8f*MathF.Pow(Math.Clamp((t-2.48f)/.56f,0,1),1.7f));
            if(t<1.7f)return over;var lift=foot+SZ*3.4f;float a=Ease(t,1.68f,1.84f),b=MathF.Pow(Math.Clamp((t-1.84f)/(hit-1.84f),0,1),1.4f),d=Ease(t,2.16f,2.5f);
            var p=(foot+SZ*2.15f).Lerp(lift,a);p=p.Lerp(prey+SZ*.1f,b)+SZ*(1.6f*Crest(b));p=p.Lerp(foot+SZ*2.9f,d)+SZ*(1.6f*Crest(d));return p-(SZ*7.5f-flat*0)*MathF.Pow(Math.Clamp((t-2.62f)/.44f,0,1),1.6f)-flat*(2.6f*Ease(t,2.56f,2.8f));}
        float Flare(float t)=>.55f*(1-Ease(t,.4f,.66f))+(hunt?.75f*Ease(t,1.7f,1.86f)*(1-Ease(t,hit-.02f,hit+.1f)):0);
        Vector3 Skin(float u,float v,float t){
            float a=u*MathF.Tau;float r=big*(.98f-.1f*v-.95f*MathF.Pow(v,5))*(1+Flare(t)*(1-v))+.09f*MathF.Cos(9*a)*(1-v);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            float hem=-.14f*MathF.Cos(9*a)*(1-v)*(1-v);float lean=.5f*v*v*v;return Place(t)+o*r+SZ*(tall*v+hem+.03f*MathF.Sin(t*11+a*3))-W(K9Dir(c))*(lean*.6f);}
        ThreeLoft(f,"Falcon hood",54,18,(u,v,t)=>Skin(u,v,t),ThreeMatter(new("1b0d33"),new("5e38a0"),new("e9c25a"),1,.14f,new(9,6),new(0,.1f),.86f,0,0,wet:.35f),.04f,3.08f,0,0);
        // Gold lacing up the seams, two gold eye bosses and a plume on the crown.
        for(int i=0;i<4;i++){float u0=i/4f+.03f;ThreeTube(f,"Gold seam",22,5,(v,t)=>{var p=Skin(u0,v*.93f,t);var q=Place(t)+SZ*(p-Place(t)).Dot(SZ);return p+(p-q).Normalized()*.04f;},(v,t)=>.04f+.025f*MathF.Abs(MathF.Sin(v*44)),ThreeMatter(new("b07a1c"),ThreeAerieGold,ThreeDown,1,.35f,new(2,24),Vector2.Zero,.8f),.04f,3.08f,0,0);}
        ThreeTube(f,"Gold hem",72,6,(u,t)=>Skin(u,.02f,t),(u,t)=>.065f,ThreeMatter(new("b07a1c"),ThreeAerieGold,ThreeDown,1,.35f,new(2,40),Vector2.Zero,.8f),.04f,3.08f,0,0);
        var ahead=W(K9Dir(c));foreach(float e in new[]{-1f,1f}){var o=(flat*.86f+x*(.5f*e)).Normalized();float ua=MathF.Atan2(o.Y,o.X)/MathF.Tau;ua-=MathF.Floor(ua);
            var boss=f.Hub("Eye boss",foot);ThreeMove(boss,t=>Skin(ua,.62f,t)+o*.05f);On(ThreeSpun(f,"Boss gold",foot,o,[(.34f*big,0),(.3f*big,.1f),(.2f*big,.12f),(.17f*big,.06f),(0,.06f)],12,ThreeAerieGold,Surface.Mint),boss).Natural=true;On(f.Ovoid("Boss stone",foot+o*.1f,o,.3f*big,.16f,new Color("b48cff"),Surface.Mint),boss).Natural=true;}
        var plume=f.Hub("Crown plume",foot);ThreeMove(plume,t=>Skin(0,1,t),t=>new Basis(x,.16f*MathF.Sin(t*8)));
        for(int i=0;i<5;i++){float a=(i-2)*.34f;var way=(SZ*MathF.Cos(a)+x*MathF.Sin(a)).Normalized();float l=1.05f-.12f*Math.Abs(i-2);On(ThreeSlab(f,"Plume",foot,way,way.Cross(flat),[new(0,-.05f),new(l*.6f,-.14f),new(l,0),new(l*.6f,.13f),new(0,.05f)],.06f,i%2==0?new Color("8a5fd8"):ThreeAerieGold,Surface.Mint,.018f),plume).Natural=true;}
        if(alone){return 1.22f;}
        Brief(f.Floor("Taken up",foot+SZ*.06f,2.6f,new Color("9b6cff"),Surface.Wave,.8f),.84f,.4f,.3f);
        if(!hunt)return 1.22f;
        ThreePassUnder(f,c,m,1.6f);
        HcWake(f,"Stoop shade",u=>Place(1.84f+.2f*u)+SZ*1.2f,1.84f,.2f,10,.7f,new Color("9b6cff"),hide);
        HcBurst(c,HcWorld(foe),hit,3.8f,3);ThreeFlinch(c,foe,hit,.12f);Brief(f.Floor("Hood shut",prey+SZ*.06f,4f,new Color("9b6cff"),Surface.Wave,.85f),hit,.45f,.3f);
        // It comes back with the foe's oldest blessing and lets it fall into the ally's keeping.
        var own=HcCrown(c,foe)+SZ*1.25f;var last=HcCrown(c,m)+SZ*1.25f;
        ThreeEssence(f,c,"buff",.3f,3.06f,t=>t<hit?own:t<2.5f?Place(t)+SZ*(tall*.35f)+cam*(big+1.1f):(foot+SZ*(2.9f+tall*.35f)+cam*(big+1.1f)).Lerp(last,Ease(t,2.5f,2.7f)),t=>.8f*Ease(t,.3f,.42f)*(1-Ease(t,2.98f,3.05f)));
        Brief(f.Light("Prize kept",last,2f,ThreeAerieGold,Surface.Starburst,.9f),2.7f,.22f);
        return 1.22f;
    }
}
