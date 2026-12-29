using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Dragonhawk. Fire that is played with, then five roads laid at an enemy's feet. A road costs nothing until a
// foe on a bonus turn runs along it, and every road takes its toll by its own mechanism.
public partial class Valley
{
    static readonly Color ThreeHawkGold=new("ffc23e"),ThreeHawkRed=new("f2502b"),ThreeHawkFlame=new("ff8f2e"),ThreeHawkBrown=new("7a3b26"),ThreeHawkSea=new("3ea7f0"),ThreeHawkDusk=new("7b4bd0");

    static void ThreeCastsDragonhawk(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Dragonhawk:1:Featherbolt"]=((v,c)=>v.ThreeCatherineWheel(c),.06f,CastMode.Stand);
        t["catalog:Dragonhawk:2:Thermal"]=((v,c)=>v.ThreeCandleCarousel(c),.03f,CastMode.Stand);
        t["catalog:Dragonhawk:2:Burning Wake"]=((v,c)=>v.ThreeSkippingRope(c),.06f,CastMode.Stand);
        t["book:Ember"]=((v,c)=>v.ThreeCoalWalk(c),.07f,CastMode.Stand);
        t["book:Vaela"]=((v,c)=>v.ThreeTurnstile(c),.06f,CastMode.Stand);
        t["book:Windsong"]=((v,c)=>v.ThreeGroundZip(c),.06f,CastMode.Stand);
        t["book:Lyren"]=((v,c)=>v.ThreeRopeBridge(c),.05f,CastMode.Stand);
        t["book:Sable"]=((v,c)=>v.ThreeTollBoom(c),.07f,CastMode.Stand);
    }
    // Stage direction from a foe toward the party, level with the ground.
    Vector3 ThreeRoad(Casting c,int m){var d=HcFoot(c,c.Who.Id)-HcFoot(c,m);d.Z=0;return d.Normalized();}
    // The foe runs `reach` along the road on its bonus turn, then springs back to its place.
    void ThreeCross(Casting c,int m,float reach,float go,float there,float leave,float home,float rise=0)
    {
        var body=Figures[m].GetChild<Node3D>(0);var rest=body.GlobalPosition;var d=Places[c.Who.Id]-Places[m];d.Y=0;d=d.Normalized();var run=body.CreateTween();float end=c.Clock.Real(home+.02f);
        run.TweenMethod(Callable.From<float>(time=>{float t=c.Clock.Map(time);float u=Ease(t,go,there),b=Ease(t,leave,home);body.GlobalPosition=rest+d*(reach*u*(1-b))+Vector3.Up*(rise*u*(1-b)+(b>0&&b<1?1.1f*4*b*(1-b):0));}),0f,end,end);
        run.TweenCallback(Callable.From(()=>body.GlobalPosition=rest));
        var clip=body.CreateTween();clip.TweenInterval(c.Clock.Real(go));clip.TweenCallback(Callable.From(()=>Play(m,"Run",1.8f/Math.Max(.5f,c.K),.05f)));
        clip.TweenInterval(Math.Max(.05f,c.Clock.Real(there)-c.Clock.Real(go)));clip.TweenCallback(Callable.From(()=>Play(m,"Stand",1,.12f)));
    }

    // ── Featherbolt · the Catherine wheel ────────────────────────────────────
    float ThreeCatherineWheel(Casting c)
    {
        c.Beats(.36f,.44f,.86f,1.86f);
        var f=DrillFloor(c,1.86f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();
        var from=HcCrown(c,c.Who.Id)+SZ*.5f+W(K9Dir(c))*1.3f;var hit=HcChest(c,m)+cam*.75f;var lob=HcLob(from,hit,1.0f);float die=s.Miss?.92f:1.5f;
        // It spins up at the hawk's breast, rolls through the air and pins itself to the foe, where it runs down.
        float Spin(float t)=>-(t<.72f?22*t*t+4*t:22*.5184f+2.88f+13f*(1-MathF.Exp(-(t-.72f)*(s.Miss?9:2.6f))));
        Vector3 Way(float t)=>(t<.44f?from:lob(Math.Clamp((t-.44f)/.28f,0,1)))-SZ*(3.6f*MathF.Pow(Ease(t,die,die+.34f),1.6f));
        var hub=f.Hub("Catherine wheel",from);ThreeMove(hub,Way,t=>new Basis(cam,Spin(t)),t=>Ease(t,.02f,.3f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Wheel rim",from,cam,[(.74f,-.1f),(.92f,-.08f),(.92f,.08f),(.74f,.1f),(.74f,-.1f)],20,ThreeHawkRed,Surface.Mint));P(ThreeSpun(f,"Wheel boss",from,cam,[(0,-.16f),(.26f,-.12f),(.26f,.12f),(.1f,.26f),(0,.28f)],12,ThreeHawkGold,Surface.Mint));
        for(int i=0;i<3;i++){float g=i*MathF.PI/3;var o=x*MathF.Cos(g)+SZ*MathF.Sin(g);P(f.Limb("Wheel spoke",from-o*.8f,from+o*.8f,.13f,ThreeHawkBrown,Surface.Mint));}
        for(int i=0;i<6;i++){float g=i*MathF.Tau/6;var o=(x*MathF.Cos(g)+SZ*MathF.Sin(g));var tan=cam.Cross(o).Normalized();var p=from+o*1.02f+cam*.06f;
            P(ThreeSpun(f,"Rocket case",p-tan*.36f,tan,[(0,-.02f),(.16f,0),(.17f,.6f),(.1f,.74f),(0,.86f)],9,i%2==0?ThreeHawkGold:ThreePale,Surface.Mint));P(f.Limb("Paper band",p-tan*.12f,p-tan*.02f,.38f,ThreeHawkRed,Surface.Mint));
            // Fire comes out of the open end and is flung round behind the spin.
            float gg=g;ThreeTube(f,"Rocket fire",12,7,(u,t)=>{float a=gg+Spin(t);float r=1.02f+.85f*u*u;float b=a+u*1.05f+.3f;var q=x*MathF.Cos(b)+SZ*MathF.Sin(b);return Way(t)+q*r*Ease(t,.02f,.3f)+cam*.05f;},(u,t)=>.17f*(1-u*.8f)*(1+.25f*MathF.Sin(t*50+gg*7))*Ease(t,.14f,.34f)*(1-Ease(t,die-.12f,die+.04f)),ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.95f,.9f,new(2,5),new(0,5),.6f,0,.35f),.12f,die+.06f,.02f,.04f);}
        HcWake(f,"Spark trail",u=>lob(u),.44f,.28f,18,.6f,ThreeHawkGold,ThreeHawkFlame);HcBurst(c,HcWorld(m),.72f,3f,1);Slivers(f,hit,-W(K9Dir(c))+SZ*.6f,2.1f,12,ThreeHawkGold,.73f,.13f);
        for(int i=0;i<4&&!s.Miss;i++)Brief(f.Light("Spark spat",hit+(x*MathF.Cos(i*2f)+SZ*MathF.Sin(i*2f))*1.2f,.9f,ThreeHawkGold,Surface.Starburst,.8f),.84f+.13f*i,.16f);
        if(s.Miss)ThreeShrug(f,c,m,1.0f,1.8f);
        return .46f;
    }

    // ── Thermal · the candle carousel ────────────────────────────────────────
    float ThreeCandleCarousel(Casting c)
    {
        c.Beats(.6f,.76f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var foot=mid-flat*2.7f+along*.5f;
        // Four candles warm a brass fan, the fan turns, and four gilt hawks fly round on their chains.
        Vector3 Post(float t)=>foot-SZ*(6f*(1-Ease(t,.03f,.52f))+6.4f*MathF.Pow(Ease(t,2.0f,2.46f),1.4f));
        float Turn(float t)=>.3f+7.5f*(t-.6f>0?(t-.6f)*(t-.6f)/(.3f+(t-.6f)):0);float Out(float t)=>Ease(t,.76f,1.2f);
        var baseHub=f.Hub("Carousel base",foot);ThreeMove(baseHub,Post);Piece B(Piece p){On(p,baseHub).Natural=true;return p;}
        B(ThreeSpun(f,"Brass dish",foot,SZ,[(0,0),(1.5f,0),(1.62f,.14f),(1.5f,.3f),(.3f,.24f),(.16f,.5f),(.1f,4.1f),(.2f,4.2f),(0,4.34f)],20,ThreeHawkGold,Surface.Mint));
        for(int i=0;i<4;i++){float g=i*MathF.PI/2+.5f;var p=foot+(along*MathF.Cos(g)+flat*MathF.Sin(g))*1.08f+SZ*.24f;int k=i;B(ThreeSpun(f,"Candle",p,SZ,[(0,0),(.24f,0),(.22f,.1f),(.21f,.9f+.12f*(i%2)),(.12f,.98f+.12f*(i%2)),(0,.92f+.12f*(i%2))],10,ThreePale,Surface.Mint));B(ThreeSpun(f,"Candle cup",p,SZ,[(.22f,-.02f),(.36f,.06f),(.32f,.18f),(.22f,.14f)],10,ThreeHawkRed,Surface.Mint));
            ThreeTube(f,"Candle flame",8,8,(u,t)=>Post(t)+(p-foot)+SZ*(1.0f+.12f*(k%2)+.85f*u)+along*(.1f*MathF.Sin(t*11+k*2+u*3)*u),(u,t)=>.2f*MathF.Sin(MathF.PI*(.18f+.8f*u))*(1-u*.4f)*Ease(t,.52f+.05f*k,.7f+.05f*k)*(1-Ease(t,1.86f,2.04f)),ThreeMatter(ThreeHawkFlame,ThreeHawkGold,Colors.White,.95f,1,new(2,4),new(0,-4),.5f),.5f,2.06f,.02f,.02f);}
        var fan=f.Hub("Carousel fan",foot+SZ*4.0f);ThreeMove(fan,t=>Post(t)+SZ*4.0f,t=>new Basis(SZ,Turn(t)));Piece F(Piece p){On(p,fan).Natural=true;return p;}var top=foot+SZ*4.0f;
        F(ThreeSpun(f,"Fan collar",top-SZ*.12f,SZ,[(0,0),(.34f,.02f),(.34f,.24f),(0,.3f)],12,ThreeHawkRed,Surface.Mint));
        for(int i=0;i<10;i++){float g=i*MathF.Tau/10;var o=along*MathF.Cos(g)+flat*MathF.Sin(g);var w=SZ.Cross(o);F(ThreeSlab(f,"Fan vane",top+o*.3f,o,(w+SZ*.38f).Normalized(),[new(0,-.08f),new(1.3f,-.34f),new(1.42f,.0f),new(1.2f,.3f),new(0,.1f)],.05f,i%2==0?ThreeHawkGold:new Color("ffdf86"),Surface.Mint,.015f));}
        for(int i=0;i<4;i++){
            int k=i;Vector3 At(float t){float g=Turn(t)+k*MathF.PI/2;var o=along*MathF.Cos(g)+flat*MathF.Sin(g);return Post(t)+SZ*(4.0f-1.7f+.5f*Out(t))+o*(1.35f+1.0f*Out(t));}
            ThreeSpan(f,"Hawk chain",t=>{float g=Turn(t)+k*MathF.PI/2;return Post(t)+SZ*3.98f+(along*MathF.Cos(g)+flat*MathF.Sin(g))*1.32f;},t=>At(t)+SZ*.14f,.06f,ThreePale,Surface.Mint,.06f,2.44f,fade:0).Natural=true;
            var home=At(0);var hawk=f.Hub("Gilt hawk",home);var fly=SX;ThreeMove(hawk,At,t=>{float g=Turn(t)+k*MathF.PI/2;var o=along*MathF.Cos(g)+flat*MathF.Sin(g);var go=SZ.Cross(o);return new Basis(go,o,SZ).Orthonormalized();},t=>.68f);Piece H(Piece p){On(p,hawk).Natural=true;return p;}
            H(ThreeSpun(f,"Hawk body",home-fly*.6f,fly,[(0,0),(.1f,.1f),(.22f,.5f),(.24f,.8f),(.14f,1.05f),(.17f,1.2f),(.1f,1.36f),(0,1.5f)],9,ThreeHawkGold,Surface.Mint));
            foreach(float e in new[]{-1f,1f}){H(ThreeSlab(f,"Hawk wing",home+fly*.1f+SY*(.12f*e),(SY*e+SZ*.42f).Normalized(),fly,[new(0,-.28f),new(.62f,-.42f),new(1.1f,-.5f),new(.86f,-.05f),new(.5f,.26f),new(0,.24f)],.07f,new Color("fff0b8"),Surface.Mint,.02f));H(ThreeSlab(f,"Tail streamer",home-fly*.5f+SY*(.04f*e),(-fly+SY*(.35f*e)).Normalized(),SZ.Cross(-fly).Normalized(),[new(0,-.07f),new(.9f,-.12f),new(1.15f,0),new(.9f,.12f),new(0,.07f)],.05f,ThreeHawkGold,Surface.Mint,.015f));}
        }
        // The warm air itself winds up through the party and carries each of them a little way off the ground.
        for(int i=0;i<order.Length;i++){int m=order[i];float at=1.05f+.06f*i;var g0=HcFoot(c,m);int k=i;
            ThreeLoft(f,"Rising heat",3,34,(u,v,t)=>{float h=Ease(t,at-.2f,at+.3f),l=Ease(t,at+.1f,at+.62f);float q=Mathf.Lerp(l,h,v);float a=q*9+k+t*3;return g0+(along*MathF.Cos(a)+flat*MathF.Sin(a))*(1.25f-.35f*q)+SZ*(.1f+2.9f*q+(u-.5f)*.34f);},ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.75f,.7f,new(2,9),new(0,-3),.6f,0,.4f),at-.18f,at+.62f,.04f,.06f);
            ThreeCarry(c,m,t=>.5f*Ease(t,at,at+.24f)*(1-Ease(t,at+.36f,at+.62f)),2.0f);}
        return .76f;
    }

    // ── Burning Wake · the skipping rope ─────────────────────────────────────
    float ThreeSkippingRope(Casting c)
    {
        c.Beats(.5f,.7f,1.2f,2.4f);
        var f=DrillFloor(c,2.4f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);float half=order.Length>1?HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.5f:2f;
        // Two handles with nobody on them turn a rope of fire. It comes down in front of the line and passes under it twice.
        var axis=mid+SZ*1.35f;
        // Angle zero is straight down. Down is reached exactly at both contacts.
        float Swing(float t)=>t<1.05f?-MathF.Tau*(1-(t<.5f?.35f*Ease(t,.1f,.5f):.35f+.65f*MathF.Pow((t-.5f)/.55f,1.5f))):t<1.42f?MathF.Tau*(t-1.05f)/.37f:MathF.Tau+2.6f*(1-MathF.Exp(-(t-1.42f)*4));
        float Bow(float t)=>1.32f*Ease(t,.12f,.5f)*(1+.35f*MathF.Abs(MathF.Sin(Swing(t)*.5f)));
        Vector3 End(int e,float t){float a=Swing(t);var o=-SZ*MathF.Cos(a)-flat*MathF.Sin(a);return axis+along*(e*half)+o*.22f-SZ*(4.4f*MathF.Pow(Ease(t,1.88f,2.32f),1.5f))+(along*e*3f+SZ*2.4f)*(1-Ease(t,.02f,.34f));}
        for(int e=-1;e<=1;e+=2){int k=e;var at=axis+along*(e*half);var hub=f.Hub("Rope handle",at);ThreeMove(hub,t=>End(k,t),t=>new Basis(along,Swing(t)),t=>Ease(t,.02f,.12f));Piece P(Piece p){On(p,hub).Natural=true;return p;}var o=along*e;
            P(ThreeSpun(f,"Handle",at-o*.12f,o,[(.0f,-.06f),(.2f,-.04f),(.24f,.08f),(.17f,.24f),(.2f,.6f),(.16f,1.0f),(.25f,1.16f),(.2f,1.32f),(0,1.36f)],11,ThreeHawkRed,Surface.Mint));for(int j=0;j<3;j++)P(ThreeSpun(f,"Handle band",at+o*(.3f+.24f*j),o,[(.17f,-.05f),(.26f,-.03f),(.26f,.03f),(.17f,.05f)],11,ThreeHawkGold,Surface.Mint));}
        float Burn(float t)=>Ease(t,.24f,.5f)*(1-Ease(t,1.62f,1.9f));
        Vector3 Rope(float u,float t){float a=Swing(t)-.35f*MathF.Sin(u*MathF.PI);var o=-SZ*MathF.Cos(a)-flat*MathF.Sin(a);return End(-1,t).Lerp(End(1,t),u)+o*(Bow(t)*MathF.Pow(MathF.Max(0,MathF.Sin(u*MathF.PI)),.55f))+SZ*.08f;}
        ThreeTube(f,"Rope core",46,7,Rope,(u,t)=>.11f*Ease(t,.12f,.3f),ThreeMatter(ThreeHawkBrown,ThreeHawkFlame,ThreePale,1,.7f,new(3,40),new(0,2),.6f),.12f,2.36f,0,0);
        ThreeTube(f,"Rope fire",46,9,(u,t)=>{float a=Swing(t);var back=(flat*MathF.Cos(a)-SZ*MathF.Sin(a));return Rope(u,t)+back*(.18f+.05f*MathF.Sin(u*40-t*30));},(u,t)=>(.2f+.1f*MathF.Sin(u*34+t*26)+.06f*MathF.Sin(u*61-t*40))*MathF.Sqrt(MathF.Max(.02f,MathF.Sin(u*MathF.PI)))*Burn(t),ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.82f,.95f,new(3,16),new(0,-3),.55f,0,0,.4f),.2f,1.92f,.02f,.02f);
        // Tongues of fire stream back from it along the way it has just come.
        for(int i=0;i<13;i++){float w=.1f+.8f*i/12f;int k=i;float lag=.045f+.03f*MathF.Abs(MathF.Sin(i*2.3f));ThreeTube(f,"Rope tongue",10,7,(u,t)=>Rope(w+.02f*MathF.Sin(u*5-t*30+k)*u,Math.Max(.2f,t-lag*u)),(u,t)=>.2f*MathF.Pow(1-u,.8f)*(1+.3f*MathF.Sin(t*44+k*2))*Burn(t)+.002f,ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.9f,.95f,new(2,5),new(0,-5),.55f),.3f,1.9f,.02f,.02f);}
        foreach(float con in new[]{1.05f,1.42f}){
            foreach(int m in order){HcBurst(c,HcWorld(m,.25f),con,con<1.2f?2.4f:2.8f,con<1.2f?1:2);Slivers(f,HcFoot(c,m)+SZ*.4f,SZ+flat*.5f,1.7f,7,ThreeHawkGold,con+.01f,.12f);if(con>1.2f)ThreeFlinch(c,m,con,.05f);}
            ThreeLoft(f,"Scorched line",3,30,(u,v,t)=>mid+along*((v*2-1)*(half-.5f))+flat*((u-.5f)*(.3f+.5f*Ease(t,con,con+.3f)))+SZ*.09f,ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.7f,.8f,new(2,18),new(1,0),.6f,.5f,.2f),con,con+.46f,.03f,.3f);}
        for(int i=0;i<order.Length;i++){if(s.Miss&&order[i]!=s.Foes[0])ThreeShrug(f,c,order[i],1.6f,2.34f);}
        return .7f;
    }

    // ── Ember · the coal walk ────────────────────────────────────────────────
    float ThreeCoalWalk(Casting c)
    {
        c.Beats(.94f,1.24f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=s.Foes[0];var cam=HcCam(c);var road=ThreeRoad(c,m);var side=SZ.Cross(road);float len=5.4f,wide=.95f;var near=HcFoot(c,m)+road*.7f;
        Vector3 Sunk(float t)=>-SZ*(1.3f*(1-Ease(t,.04f,.44f))+1.5f*Ease(t,2.72f,3.06f));
        // An iron trough opens from the hawk's end to the foe's feet, and coals come tumbling along it.
        var bed=f.Hub("Iron trough",near);ThreeMove(bed,t=>near+Sunk(t));Piece P(Piece p){On(p,bed).Natural=true;return p;}
        P(ThreeSlab(f,"Trough floor",near+SZ*.05f,road,side,[new(0,-wide),new(len,-wide),new(len+.3f,0),new(len,wide),new(0,wide),new(-.3f,0)],.12f,new Color("4a3340"),Surface.Mint,.04f));
        foreach(float e in new[]{-1f,1f}){P(ThreeSlab(f,"Trough rail",near+side*(wide*e)+SZ*.24f,road,SZ,[new(-.1f,-.2f),new(len+.1f,-.2f),new(len,.18f),new(0,.18f)],.16f,new Color("6a4a58"),Surface.Mint,.04f));for(int j=0;j<4;j++){var p=near+road*(.5f+(len-1)*j/3f)+side*(wide*e);P(ThreeSpun(f,"Rail post",p,SZ,[(0,-.1f),(.2f,-.1f),(.17f,.4f),(.24f,.5f),(.16f,.68f),(0,.8f)],8,ThreeHawkGold,Surface.Mint));}}
        bool first=!s.Off&&!s.Miss;
        for(int i=0;i<44;i++){
            int row=i/4,col=i%4;float u=(row+.5f)/11;float jig=MathF.Sin(i*12.9f);var rest=near+road*(len*(1-u)+.14f*jig)+side*((col-1.5f)*.46f+.1f*MathF.Cos(i*7.7f))+SZ*(.24f+.1f*MathF.Abs(jig));float at=.42f+.5f*u;
            var hub=f.Hub("Live coal",rest);var start=near+road*(len+.6f)+side*((col-1.5f)*.4f)+SZ*2.2f;var lob=HcLob(start,rest,.7f);int k=i;
            ThreeMove(hub,t=>lob(Ease(t,at-.3f,at))+(Sunk(t)-Sunk(1f))*Ease(t,2.6f,2.62f)+SZ*(.3f*Crest(Math.Clamp((t-2.26f-.1f*u)/.22f,0,1))*(s.Off?0:1)),t=>new Basis(side,-9*(1-Ease(t,at-.3f,at)))*new Basis(SZ,k),t=>t<at-.3f?.001f:1);
            float r=.44f+.1f*MathF.Abs(MathF.Cos(i*3.3f));On(ThreeSpun(f,"Coal crust",rest,(SZ+side*jig*.4f).Normalized(),[(0,-r*.5f),(r*.5f,-r*.4f),(r*.62f,0),(r*.44f,r*.36f),(0,r*.44f)],6,i%3==0?ThreeHawkFlame:i%3==1?new Color("5a2a26"):ThreeHawkRed,Surface.Mint),hub).Natural=true;On(f.Ovoid("Coal heart",rest+SZ*(r*.2f),SZ,r*.8f,r*.6f,ThreeHawkGold,Surface.Mint),hub).Natural=true;}
        // Flame runs up the bed and off its end, over both foes.
        for(int i=0;i<s.Foes.Length;i++){int foe=s.Foes[i];int k=i;var a=near+road*len+SZ*.4f;var b=near+SZ*.5f;var end=HcChest(c,foe);
            ThreeTube(f,"Running flame",26,9,(u,t)=>{var p=u<.7f?a.Lerp(b,u/.7f):b.Lerp(end,(u-.7f)/.3f)+SZ*(.9f*4*(u-.7f)/.3f*(1-(u-.7f)/.3f));return p+side*(.3f*MathF.Sin(u*12-t*18+k*3))+SZ*(.2f*MathF.Sin(u*20-t*24));},(u,t)=>{float h=Ease(t,1.2f,1.6f),l=Ease(t,1.46f,1.84f);return u>h||u<l?.004f:.36f*MathF.Sin(MathF.PI*Math.Clamp((u-l)/Math.Max(.05f,h-l),.12f,.95f));},ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.92f,.95f,new(3,8),new(0,-5),.55f,0,0,.3f),1.18f,1.86f,0,0);
            HcBurst(c,HcWorld(foe),1.6f,3.6f,2);Slivers(f,end,-road+SZ*.8f,2f,9,ThreeHawkGold,1.61f,.13f);}
        if(!s.Off){
            ThreeCross(c,m,4.3f,2.0f,2.4f,2.5f,2.8f,.25f);
            // Every step kicks fire up. The first runner lights the whole bed at once; later ones do not.
            for(int j=0;j<5;j++){var p=near+road*(.6f+.85f*j)+SZ*.5f;Brief(f.Light("Hot step",p+cam*.2f,first?1.8f:1.2f,ThreeHawkGold,Surface.Starburst,.9f),2.04f+.075f*j,.18f);}
            var there=HcWorld(m)+(Places[c.Who.Id]-Places[m]).Normalized()*4.3f;HcBurst(c,there,2.34f,2.6f,1);ThreeFlinch(c,m,2.34f,.05f);
            if(first){
                for(int j=0;j<9;j++){int k=j;var p=near+road*(.3f+len*j/9f)+side*(j%2==0?.5f:-.5f)+SZ*.3f;ThreeTube(f,"Flare",9,8,(u,t)=>p+SZ*(2.3f*u*Ease(t,2.36f,2.52f))+side*(.16f*MathF.Sin(u*6-t*22+k)),(u,t)=>.42f*MathF.Sin(MathF.PI*(.2f+.78f*u))*(1-.5f*u)*Ease(t,2.36f+.01f*k,2.48f)*(1-Ease(t,2.56f,2.76f)),ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.92f,1,new(2,4),new(0,-6),.5f),2.35f,2.78f,0,0);}
                HcBurst(c,there,2.46f,3.4f,2);ThreeFlinch(c,m,2.46f,.06f);}
        }
        return 1.24f;
    }

    // ── Vaela · the turnstile ────────────────────────────────────────────────
    float ThreeTurnstile(Casting c)
    {
        c.Beats(.94f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=s.Foes[0];var cam=HcCam(c);var road=ThreeRoad(c,m);var side=SZ.Cross(road);var foot=HcFoot(c,m)+road*3.0f;var caster=c.Who.Id;
        Vector3 Post(float t)=>foot+SZ*(6.5f*(1-Ease(t,.06f,.6f)))-SZ*(4.2f*MathF.Pow(Ease(t,2.62f,3.06f),1.5f));
        float Turn(float t)=>MathF.PI/4+MathF.Tau*2*Ease(t,1.0f,1.62f)+(s.Off?0:MathF.PI/2*Ease(t,2.14f,2.32f));
        // A sea-blue post with four brass arms. Three lamps on its cap count what may still be paid.
        var post=f.Hub("Turnstile post",foot);ThreeMove(post,Post);Piece P(Piece p){On(p,post).Natural=true;return p;}
        P(ThreeSpun(f,"Post foot",foot,SZ,[(0,0),(.78f,0),(.82f,.12f),(.5f,.3f),(.3f,.5f),(.26f,1.0f),(.34f,1.06f),(0,1.1f)],16,ThreeHawkSea,Surface.Mint));P(ThreeSpun(f,"Post cap",foot+SZ*1.62f,SZ,[(0,0),(.34f,0),(.3f,.2f),(.5f,.5f),(.44f,.7f),(.16f,.9f),(0,1.14f)],16,ThreeHawkSea,Surface.Mint));
        var x=SZ.Cross(cam).Normalized();
        for(int i=0;i<3;i++){var p=foot+SZ*2.15f+x*((i-1)*.36f)+cam*.46f;P(f.Ovoid("Count lamp",p,cam,.3f,.2f,new Color("24507a"),Surface.Mint));if(i==0&&!s.Off){var lit=P(f.Ovoid("Lit lamp",p+cam*.08f,cam,.34f,.2f,ThreeHawkGold,Surface.Mint));Late(lit,2.24f);}}
        var arms=f.Hub("Turnstile arms",foot+SZ*1.35f);var centre=foot+SZ*1.35f;ThreeMove(arms,t=>Post(t)+SZ*1.35f,t=>new Basis(SZ,Turn(t)));Piece A(Piece p){On(p,arms).Natural=true;return p;}
        A(ThreeSpun(f,"Arm hub",centre-SZ*.26f,SZ,[(0,0),(.4f,.02f),(.44f,.26f),(.4f,.5f),(0,.52f)],14,ThreeHawkGold,Surface.Mint));
        for(int i=0;i<4;i++){float g=i*MathF.PI/2;var o=road*MathF.Cos(g)+side*MathF.Sin(g);A(ThreeSpun(f,"Brass arm",centre+o*.34f,o,[(0,0),(.12f,.02f),(.1f,.2f),(.1f,1.5f),(.18f,1.56f),(.22f,1.72f),(.14f,1.88f),(0,1.92f)],10,i%2==0?ThreeHawkGold:new Color("ffdf86"),Surface.Mint));A(f.Limb("Arm band",centre+o*1.1f,centre+o*1.3f,.3f,ThreeHawkRed,Surface.Mint));}
        // Spinning down, the arms throw a ring of burning water off both sides.
        foreach(int foe in s.Foes){var end=HcChest(c,foe);var d=(end-centre);d.Z=0;d=d.Normalized();var a=centre+d*1.8f;int mm=foe;var acr=SZ.Cross(d);
            ThreeLoft(f,"Thrown bow",10,26,(u,v,t)=>{float go=Ease(t,1.3f,1.6f);float past=Ease(t,1.6f,1.9f);float g=(v-.5f)*2.1f;var p=a.Lerp(end,go)+d*(1.2f*past);float r=.5f+1.0f*go;return p-d*(r*(1-MathF.Cos(g)))+acr*(r*1.25f*MathF.Sin(g))+(SZ*MathF.Cos(u*MathF.PI*2)+d*MathF.Sin(u*MathF.PI*2))*(.27f*MathF.Cos(g*.7f)*(1-past));},ThreeMatter(new("1b5fb4"),ThreeHawkSea,Colors.White,.95f,.45f,new(4,9),new(0,3),.6f),1.28f,1.92f,.03f,.02f);
            HcBurst(c,HcWorld(foe),1.6f,3.4f,1);Slivers(f,end,d+SZ*.6f,1.9f,9,ThreePlainsSky,1.61f,.13f);}
        if(!s.Off){
            ThreeCross(c,m,4.2f,1.98f,2.34f,2.5f,2.8f);
            var there=HcWorld(m)+(Places[caster]-Places[m]).Normalized()*3.4f;HcBurst(c,there,2.28f,2.8f,1);ThreeFlinch(c,m,2.28f,.06f);Brief(f.Light("Click",foot+SZ*2.15f-x*.36f+cam*.7f,1.8f,ThreeHawkGold,Surface.Starburst,.95f),2.24f,.2f);
            var from=foot+SZ*2.5f;var to=HcCrown(c,caster)+SZ*.55f;var lob=HcLob(from,to,1.5f);var coin=f.Hub("Fare",from);ThreeMove(coin,t=>lob(Ease(t,2.3f,2.64f)),t=>new Basis(SZ,t*16)*new Basis(road,.3f),t=>t<2.28f||t>2.66f?.001f:1);
            On(ThreeSpun(f,"Fare disc",from-cam*.07f,cam,[(0,0),(.38f,0),(.44f,.05f),(.38f,.14f),(0,.14f)],14,ThreePlainsSky,Surface.Mint),coin).Natural=true;On(f.Ovoid("Fare stone",from+cam*.1f,cam,.32f,.2f,ThreeHawkGold,Surface.Mint),coin).Natural=true;HcWake(f,"Fare flies",u=>lob(u),2.3f,.34f,14,.4f,ThreePlainsSky,ThreeHawkSea);
            }
        return 1.2f;
    }

    // ── Windsong · the zip in the ground ─────────────────────────────────────
    float ThreeGroundZip(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=s.Foes[0];var cam=HcCam(c);var road=ThreeRoad(c,m);var side=SZ.Cross(road);float len=6.4f;var near=HcFoot(c,m)+road*.3f;
        // `u` runs from the foe's end to the hawk's. The slide opens the seam on its way up and shuts it on its way back.
        float Slide(float t){float open=MathF.Pow(Math.Clamp((t-1.1f)/.5f,0,1),1.4f);float back=s.Off?Ease(t,2.3f,2.72f):Ease(t,2.16f,2.56f);return 1-open+back;}
        float Sunk(float t)=>-.5f*(1-Ease(t,.04f,.5f))-.9f*Ease(t,2.76f,3.08f);
        float Gape(float u,float t){float at=Slide(t);return u<at-.02f?0:1.0f*MathF.Sqrt(Math.Clamp((u-at)/.3f,0,1))*(1-.55f*Math.Clamp((u-.8f)/.2f,0,1));}
        float Reach(float t)=>Ease(t,.1f,.8f);
        Vector3 Line(float u)=>near+road*(len*u)+side*(.3f*MathF.Sin(u*5));
        foreach(float e in new[]{-1f,1f}){float k=e;
            ThreeLoft(f,"Zip tape",6,44,(u,v,t)=>{float q=1-(1-v)*Reach(t);return Line(q)+side*(k*(Gape(q,t)*.8f+.14f+.62f*u))+SZ*(.12f+.16f*MathF.Sin(u*MathF.PI)+Sunk(t));},ThreeMatter(new("7a1f1c"),ThreeHawkRed,ThreeHawkGold,1,.12f,new(6,30),Vector2.Zero,.86f,0,0,0,0,.3f),.05f,3.08f,0,0);
            for(int i=0;i<24;i++){float u=(i+(k>0?.5f:0))/24;float show=.1f+.7f*(1-u);var home=Line(u);var hub=f.Hub("Zip tooth",home);ThreeMove(hub,t=>home+side*(k*(Gape(u,t)*.8f+.06f))+SZ*(.24f+Sunk(t)),t=>new Basis(SZ,k*.5f*Gape(u,t)),t=>t<show?.001f:1);
                On(ThreeSlab(f,"Brass tooth",home,side*k,road,[new(-.22f,-.08f),new(.2f,-.1f),new(.2f,.1f),new(-.22f,.08f),new(-.28f,0)],.2f,ThreeHawkGold,Surface.Mint,.04f),hub).Natural=true;}}
        // Fire stands in the open seam only.
        for(int i=0;i<17;i++){float w=(i+.6f)/17;int k=i;float lean=MathF.Sin(i*5.1f);float tall=1.15f+.55f*MathF.Abs(MathF.Cos(i*2.7f));
            ThreeTube(f,"Seam flame",12,8,(u,t)=>{float g=Gape(w,t);return Line(w)+side*(lean*.42f*g+.16f*MathF.Sin(u*5-t*17+k)*u*g)+road*(.13f*MathF.Sin(u*4-t*13+k*2)*u)+SZ*(.05f+Sunk(t)+tall*g*u*(1+.16f*MathF.Sin(t*21+k*1.7f)));},(u,t)=>(.1f+.24f*MathF.Pow(MathF.Sin(MathF.PI*(.2f+.66f*u)),1.2f))*(1-.94f*MathF.Pow(u,2.2f))*Gape(w,t)+.001f,ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.92f,.95f,new(3,4),new(0,-5),.55f),1.08f,2.78f,0,0);}
        var pull=f.Hub("Zip slide",near);var at0=near+SZ*.42f;ThreeMove(pull,t=>Line(Math.Clamp(Slide(t),0,1))+SZ*(.42f+Sunk(t)-2.2f*Ease(t,2.8f,3.06f)+4.6f*(1-Ease(t,.3f,.86f))),t=>new Basis(SZ,.08f*MathF.Sin(t*40)*Ease(t,1.1f,1.2f)*(1-Ease(t,2.6f,2.7f))));Piece P(Piece p){On(p,pull).Natural=true;return p;}
        P(ThreeSlab(f,"Slide body",near,road,side,[new(-.5f,-.24f),new(.1f,-.56f),new(.5f,-.46f),new(.3f,0),new(.5f,.46f),new(.1f,.56f),new(-.5f,.24f)],.4f,ThreePale,Surface.Mint,.09f));
        P(ThreeSpun(f,"Slide bridge",near+SZ*.26f-side*.12f,side,[(.12f,0),(.3f,0),(.3f,.24f),(.12f,.24f),(.12f,0)],10,ThreeHawkGold,Surface.Mint));
        P(ThreeSlab(f,"Pull tab",near-road*.1f+SZ*.4f,(-road+SZ*.55f).Normalized(),side,[new(0,-.18f),new(1.0f,-.32f),new(1.3f,-.14f),new(1.3f,.14f),new(1.0f,.32f),new(0,.18f)],.14f,ThreeHawkGold,Surface.Mint,.04f));
        foreach(int foe in s.Foes){int mm=foe;var end=HcChest(c,foe);var a=near+road*1.3f+SZ*.6f;var lob=HcLob(a,end,.9f);ThreeTube(f,"Seam bursts",18,9,(u,t)=>lob(u)+side*(.18f*MathF.Sin(u*9-t*24)),(u,t)=>{float h=Ease(t,1.4f,1.6f),l=Ease(t,1.56f,1.84f);return u>h||u<l?.004f:.34f*(.5f+.5f*u);},ThreeMatter(ThreeHawkRed,ThreeHawkFlame,Colors.White,.92f,.95f,new(3,6),new(0,-5),.55f),1.38f,1.86f,0,0);HcBurst(c,HcWorld(foe),1.6f,3.2f,1);Slivers(f,end,-road+SZ*.7f,1.9f,8,ThreeHawkGold,1.61f,.12f);}
        if(!s.Off){
            // Stitched shut before it burns: the healing is blocked first, then the crossing hurts.
            ThreeCross(c,m,4.0f,1.96f,2.36f,2.52f,2.82f);
            Brief(f.Light("Seam sews",Line(.35f)+SZ*.6f,1.6f,ThreePale,Surface.Starburst,.9f),2.18f,.2f);
            var there=HcWorld(m)+(Places[c.Who.Id]-Places[m]).Normalized()*4.0f;HcBurst(c,there,2.42f,3f,1);ThreeFlinch(c,m,2.42f,.06f);}
        return 1.2f;
    }

    // ── Lyren · the rope bridge ──────────────────────────────────────────────
    float ThreeRopeBridge(Casting c)
    {
        c.Beats(.94f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=s.Foes[0];var cam=HcCam(c);var road=ThreeRoad(c,m);var side=SZ.Cross(road);float len=5.6f,wide=.78f;var near=HcFoot(c,m)+road*.6f;var x=SZ.Cross(cam).Normalized();
        float Sunk(float t)=>-3.4f*(1-Ease(t,.03f,.46f))-3.6f*MathF.Pow(Ease(t,2.66f,3.08f),1.4f);
        // u: 0 at the foe, 1 at the hawk. A shiver sent from the hawk's end runs to the foe and cracks there.
        float Ripple(float u,float t){float w=1.2f-1.25f*Math.Clamp((t-1.2f)/.4f,0,1);return t<1.18f||t>1.72f?0:1.1f*MathF.Exp(-MathF.Pow((u-w)*6,2));}
        Vector3 Deck(float u,float t)=>near+road*(len*u)+SZ*(1.05f-.62f*4*u*(1-u)+Ripple(u,t)+Sunk(t));
        for(int e=0;e<2;e++)foreach(float k in new[]{-1f,1f}){var p=near+road*(len*e)+side*(wide*1.2f*k);var hub=f.Hub("Bridge post",p);ThreeMove(hub,t=>p+SZ*Sunk(t));On(ThreeSpun(f,"Post",p,SZ,[(0,-.2f),(.28f,-.2f),(.24f,.2f),(.17f,.4f),(.16f,2.0f),(.28f,2.1f),(.3f,2.26f),(.12f,2.42f),(0,2.7f)],10,ThreeHawkGold,Surface.Mint),hub).Natural=true;On(ThreeSpun(f,"Post binding",p+SZ*1.0f,SZ,[(.15f,-.18f),(.26f,-.12f),(.26f,.12f),(.15f,.18f)],10,ThreeHawkRed,Surface.Mint),hub).Natural=true;}
        foreach(float k in new[]{-1f,1f}){float kk=k;ThreeTube(f,"Hand rope",34,7,(u,t)=>{var p=near+road*(len*u)+side*(wide*1.2f*kk);return p+SZ*(2.0f-.75f*4*u*(1-u)+Ripple(u,t)*.8f+Sunk(t));},(u,t)=>.1f*Ease(t,.3f+.4f*(1-u),.4f+.4f*(1-u))+.002f,ThreeMatter(new("a8662c"),ThreePale,ThreeHawkGold,1,.2f,new(3,46),Vector2.Zero,.5f),.28f,3.1f,0,0);
            ThreeTube(f,"Deck rope",30,6,(u,t)=>Deck(u,t)+side*(wide*kk)-SZ*.1f,(u,t)=>.09f*Ease(t,.3f+.4f*(1-u),.4f+.4f*(1-u))+.002f,ThreeMatter(new("a8662c"),ThreePale,ThreeHawkGold,1,.2f,new(3,46),Vector2.Zero,.5f),.28f,3.1f,0,0);}
        // Planks drop in from the hawk's end. The ones the runner has used leave the bridge for the weakest ally.
        int who=s.Pick;var stand=HcFoot(c,who)+(HcFoot(c,m)-HcFoot(c,who)).Normalized()*.95f;stand.Z=HcFoot(c,who).Z;
        for(int i=0;i<11;i++){float u=(i+.5f)/11;int k=i;var home=Deck(u,1f);var hub=f.Hub("Bridge plank",home);float land=.44f+.42f*(1-u);bool goes=!s.Off&&i>=2&&i<=8;float off=2.06f+.035f*i;float slot=(i-5)*.36f;var set=stand+x*slot+SZ*(1.15f+.18f*MathF.Cos(slot*1.3f));
            var turn0=Basis.Identity;var wall=new Basis(side,Vector3.Zero,Vector3.Zero);
            ThreeMove(hub,t=>{var p=Deck(u,t)+SZ*(4f*(1-Ease(t,land-.34f,land)));if(!goes||t<off)return p;float q=Ease(t,off,off+.34f);return p.Lerp(set-SZ*(2.8f*MathF.Pow(Ease(t,2.74f,3.08f),1.4f)),q)+SZ*(1.7f*4*q*(1-q));},
                t=>{float q=goes?Ease(t,off,off+.34f):0;return Basis.Identity.Slerp(HcTurnTo(side,SZ).Orthonormalized(),q)*new Basis(road,goes?6.28f*q:0);},t=>t<land-.34f?.001f:1);
            On(ThreeSlab(f,"Sun plank",home,side,road,[new(-wide*1.08f,-.2f),new(wide*1.02f,-.22f),new(wide*1.1f,0),new(wide*1.04f,.2f),new(-wide*1.04f,.22f),new(-wide*1.12f,.02f)],.16f,i%2==0?new Color("ffd36a"):new Color("f0a744"),Surface.Mint,.04f),hub).Natural=true;foreach(float e in new[]{-1f,1f})On(f.Ovoid("Plank peg",home+side*(wide*.8f*e)+SZ*.1f,SZ,.2f,.16f,ThreePale,Surface.Mint),hub).Natural=true;}
        foreach(int foe in s.Foes){HcBurst(c,HcWorld(foe),1.6f,3.2f,1);var a=near+SZ*1.4f;var end=HcChest(c,foe);int mm=foe;var lob=HcLob(a,end,.8f);ThreeTube(f,"Crack of light",14,7,(u,t)=>lob(u),(u,t)=>{float h=Ease(t,1.5f,1.6f),l=Ease(t,1.56f,1.78f);return u>h||u<l?.004f:.22f;},ThreeMatter(ThreeHawkFlame,ThreeHawkGold,Colors.White,1,1,new(2,6),new(0,-5),.5f),1.48f,1.8f,0,0);Slivers(f,end,-road+SZ*.8f,1.9f,9,ThreePale,1.61f,.13f);}
        if(!s.Off){
            ThreeCross(c,m,4.6f,1.96f,2.36f,2.6f,2.86f,.75f);
            // The shield is up before the runner gets to do anything.
            Brief(f.Floor("Planks set",HcFoot(c,who)+SZ*.06f,2.9f,ThreeHawkGold,Surface.Wave,.85f),2.4f,.4f,.3f);
            var there=HcWorld(m)+(Places[c.Who.Id]-Places[m]).Normalized()*4.6f;HcBurst(c,there,2.52f,2.8f,1);ThreeFlinch(c,m,2.52f,.06f);}
        return 1.2f;
    }

    // ── Sable · the toll boom ────────────────────────────────────────────────
    float ThreeTollBoom(Casting c)
    {
        c.Beats(.94f,1.26f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var road=ThreeRoad(c,m);
        var a=HcFoot(c,m);var b=s.Foes.Length>1?HcFoot(c,s.Foes[1]):a-x*3f;var bar=(b-a);bar.Z=0;float span=bar.Length()+1.9f;bar=bar.Normalized();var face=SZ.Cross(bar);if(face.Dot(road)<0)face=-face;
        // A black toll house beside the line, its long striped boom standing straight up until it comes down on both of them.
        var foot=a-bar*1.55f+face*.55f;var pin=foot+SZ*1.55f;
        Vector3 Post(float t)=>-SZ*(4.4f*(1-Ease(t,.04f,.56f))+(span+4.2f)*MathF.Pow(Ease(t,2.6f,3.04f),1.5f));
        float Up(float t){float fall=MathF.Pow(Math.Clamp((t-1.28f)/.32f,0,1),2.2f);float lift=s.Off?0:.62f*(Ease(t,1.94f,2.1f)-Ease(t,2.36f,2.48f));float bounce=t>1.6f?.16f*MathF.Abs(MathF.Sin((t-1.6f)*16))*MathF.Exp(-(t-1.6f)*7):0;return 1.42f*(1-fall)+.1f*Crest(Math.Clamp((t-1.1f)/.18f,0,1))+lift+bounce+1.4f*Ease(t,2.6f,2.9f);}
        var house=f.Hub("Toll house",foot);ThreeMove(house,t=>foot+Post(t));Piece P(Piece p){On(p,house).Natural=true;return p;}
        P(ThreeSpun(f,"House post",foot,SZ,[(0,0),(.62f,0),(.66f,.16f),(.44f,.3f),(.42f,1.3f),(.6f,1.4f),(.6f,1.72f),(.4f,1.86f),(.5f,2.0f),(0,2.7f)],8,new Color("3b2768"),Surface.Mint));P(f.Ovoid("Toll lamp",foot+SZ*2.85f,SZ,.42f,.46f,ThreeHex,Surface.Mint));
        P(ThreeSpun(f,"Toll bowl",foot+face*.72f+SZ*.8f,SZ,[(0,0),(.26f,.04f),(.44f,.24f),(.48f,.36f),(.36f,.3f),(0,.14f)],12,ThreeHawkGold,Surface.Mint));P(f.Limb("Bowl arm",foot+SZ*.7f,foot+face*.7f+SZ*.84f,.18f,ThreeHawkGold,Surface.Mint));
        var boom=f.Hub("Toll boom",pin);var rise=bar.Cross(SZ).Normalized();ThreeMove(boom,t=>pin+Post(t),t=>new Basis(rise,Up(t)));Piece B(Piece p){On(p,boom).Natural=true;return p;}
        B(ThreeSpun(f,"Counterweight",pin-bar*.4f,-bar,[(0,-.1f),(.3f,0),(.42f,.12f),(.42f,.6f),(.3f,.72f),(0,.76f)],8,new Color("2c1d52"),Surface.Mint));B(ThreeSpun(f,"Boom hub",pin-face*.36f,face,[(0,0),(.36f,0),(.4f,.1f),(.4f,.62f),(.3f,.76f),(0,.8f)],14,ThreeHawkGold,Surface.Mint));
        int bands=9;for(int i=0;i<bands;i++){float u0=i/(float)bands,u1=(i+1)/(float)bands;float r0=.25f-.09f*u0,r1=.25f-.09f*u1;B(ThreeSpun(f,"Boom band",pin+bar*(span*u0),bar,[(0,0),(r0,0),(r1,span/bands),(0,span/bands)],10,i%2==0?ThreeHawkDusk:ThreePale,Surface.Mint));}
        for(int i=1;i<bands;i+=2)B(ThreeSpun(f,"Boom thorn",pin+bar*(span*(i+.5f)/bands)-SZ*.12f,-SZ,[(0,-.1f),(.12f,0),(.06f,.24f),(0,.42f)],7,ThreeHawkGold,Surface.Mint));B(f.Ovoid("Boom tip",pin+bar*(span+.06f),bar,.38f,.42f,ThreeHawkRed,Surface.Mint));
        ThreeLoft(f,"Boom's sweep",10,24,(u,v,t)=>{float tt=t-.1f*u;var ang=new Basis(rise,Up(Math.Max(1.2f,tt)));return pin+ang*(bar*(span*(.25f+.75f*v)));},ThreeMatter(new("2c1d52"),ThreeHawkDusk,ThreeHex,.6f,.7f,new(4,8),new(3,0),.6f,.1f,.2f,.4f,.5f),1.32f,1.74f,.04f,.12f);
        foreach(int foe in s.Foes){HcBurst(c,HcWorld(foe),1.6f,3.8f,2);Slivers(f,HcChest(c,foe),SZ+road*.5f,2f,9,ThreeHex,1.61f,.13f);}
        Brief(f.Floor("Boom lands",(a+b)*.5f+SZ*.06f,5f,ThreeHawkDusk,Surface.Wave,.9f),1.6f,.4f,.3f);
        if(!s.Off){
            ThreeCross(c,m,3.4f,2.04f,2.36f,2.6f,2.88f);
            // The boom lets it under and keeps its good fortune: the star is hooked off and dropped in the bowl.
            var from=HcCrown(c,m)+SZ*1.55f;var bowl=foot+face*.72f+SZ*1.1f;var lob=HcLob(from,bowl,.6f);ThreeEssence(f,c,"buff",2.12f,2.5f,t=>lob(Ease(t,2.14f,2.44f)),t=>1-.45f*Ease(t,2.14f,2.44f));HcWake(f,"Toll paid",u=>lob(u),2.14f,.3f,12,.34f,ThreeHawkGold,ThreeHawkFlame);Brief(f.Light("Bowl rings",bowl+cam*.3f,1.7f,ThreeHawkGold,Surface.Starburst,.95f),2.46f,.2f);
            var there=HcWorld(m)+(Places[c.Who.Id]-Places[m]).Normalized()*3.4f;HcBurst(c,there,2.42f,3f,1);ThreeFlinch(c,m,2.42f,.06f);
            }
        return 1.26f;
    }
}
