using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Mountain Ram. Things a mountain village keeps by the door. The five books wait for the first direct blow, let
// something stand in its way so that part of it is lost there, and then answer out of that same thing.
public partial class Valley
{
    static readonly Color ThreeRamIce=new("bfe9ff"),ThreeRamSnow=new("f4fbff"),ThreeRamRed=new("d23c3c"),ThreeRamWood=new("9c6236"),ThreeRamIron=new("56607f"),ThreeRamGold=new("ffc650"),ThreeRamWool=new("ffe39a"),ThreeRamDusk=new("4a3570");

    static void ThreeCastsRam(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Mountain Ram:1:Horn Hook"]=((v,c)=>v.ThreeIceAxe(c),.08f,CastMode.Stand);
        t["catalog:Mountain Ram:2:Brace"]=((v,c)=>v.ThreeRopeTeam(c),.05f,CastMode.Stand);
        t["catalog:Mountain Ram:2:Cliff Rush"]=((v,c)=>v.ThreeSled(c),.1f,CastMode.Stand);
        t["book:Bryn"]=((v,c)=>v.ThreeHotBrazier(c),.09f,CastMode.Stand);
        t["book:Rusk"]=((v,c)=>v.ThreeSnowman(c),.04f,CastMode.Stand);
        t["book:Cairn"]=((v,c)=>v.ThreeSwingBalls(c),.04f,CastMode.Stand);
        t["book:Orin"]=((v,c)=>v.ThreeWoolBall(c),.04f,CastMode.Stand);
        t["book:Slate"]=((v,c)=>v.ThreeAlphorn(c),.06f,CastMode.Stand);
    }
    // The spot in the open between the ram and the line where the answering thing stands.
    Vector3 ThreeRamFront(Casting c,float far){var d=W(K9Dir(c));d.Z=0;return HcFoot(c,c.Who.Id)+d.Normalized()*far;}

    // ── Horn Hook · the ice axe ──────────────────────────────────────────────
    float ThreeIceAxe(Casting c)
    {
        c.Beats(.34f,.5f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=cam.Cross(x).Normalized();var road=ThreeRoad(c,m);float side=MathF.Sign(road.Dot(x));if(side==0)side=-1;var to=x*side;
        // The pick swings about the hand end of its shaft, so the tip travels one clean quarter circle into the chest.
        var chest=HcChest(c,m)+cam*.35f+y*.15f;var grip=chest+to*2.35f-y*1.5f;var from=HcCrown(c,c.Who.Id)+SZ*.3f+W(K9Dir(c))*1.3f;var lob=HcLob(from,grip,1.0f);
        float Swing(float t)=>side*(-1.1f*Ease(t,.34f,.54f)+1.1f*MathF.Pow(Math.Clamp((t-.56f)/.16f,0,1),2)-.42f*Ease(t,.86f,1.06f));Vector3 Way(float t)=>lob(Ease(t,.16f,.5f))+to*(.75f*Ease(t,.88f,1.1f))-SZ*(3.8f*MathF.Pow(Ease(t,1.2f,1.62f),1.7f));
        var hub=f.Hub("Ice axe",from);ThreeMove(hub,Way,t=>new Basis(cam,Swing(t)),t=>.1f+.9f*Ease(t,.02f,.2f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        var tip=from+(chest-grip);var head=from+y*1.72f+to*-.55f;var shaft=(head-from).Normalized();
        P(f.Limb("Ash shaft",from-shaft*.35f,head,.24f,ThreeRamWood,Surface.Mint));P(ThreeSpun(f,"Shaft spike",from-shaft*.3f,-shaft,[(.17f,-.1f),(.17f,.08f),(.07f,.3f),(0,.62f)],8,ThreeRamIron,Surface.Mint));for(int i=0;i<4;i++)P(ThreeSpun(f,"Grip wrap",from+shaft*(.1f+.2f*i),shaft,[(.12f,-.07f),(.17f,0),(.12f,.07f)],9,ThreeRamRed,Surface.Mint));
        var back=-to;P(ThreeSlab(f,"Toothed pick",head,back,y,[new(-.12f,.2f),new(.5f,.24f),new(1.1f,.06f),new(1.72f,-.34f),new(1.5f,-.3f),new(1.38f,-.36f),new(1.26f,-.2f),new(1.1f,-.28f),new(.96f,-.12f),new(.8f,-.2f),new(.5f,-.08f),new(-.12f,-.16f)],.16f,ThreeRamIce,Surface.Mint,.05f));P(ThreeSlab(f,"Adze",head,to,y,[new(.0f,-.15f),new(.42f,-.12f),new(.78f,-.38f),new(.86f,.1f),new(.44f,.2f),new(.0f,.2f)],.3f,ThreeRamIron,Surface.Mint,.06f));P(f.Ovoid("Head rivet",head+cam*.12f,cam,.26f,.16f,ThreeRamGold,Surface.Mint));
        ThreeStrand(f,"Swing edge",7,(u,t)=>{float q=Math.Max(0,t-.09f*u);var w=new Basis(cam,Swing(q))*(tip-from);return Way(q)+w;},t=>.24f*Ease(t,.56f,.62f)*(1-Ease(t,.72f,.84f)),i=>i%2==0?ThreeRamSnow:ThreeRamIce,Surface.Wave,.56f,.86f);
        HcBurst(c,HcWorld(m),.72f,3.6f,2);Slivers(f,chest,to+SZ*.5f,1.8f,10,ThreeRamIce,.73f,.13f);
        if(s.Miss){ThreeShrug(f,c,m,1.02f,1.82f);return .5f;}
        // The pick comes back with a plate on its teeth and the plate is thrown down.
        var land=HcFoot(c,m)+to*2.2f+cam*.6f-SZ*.25f;var pl=f.Hub("Hooked plate",chest);Vector3 Tip(float t)=>Way(t)+new Basis(cam,Swing(t))*(chest-grip);ThreeMove(pl,t=>t<1.02f?Tip(t):HcLob(Tip(1.02f),land,.5f)(Math.Clamp((t-1.02f)/.4f,0,1)),t=>new Basis(cam,-side*3.2f*Math.Max(0,t-.86f)),t=>t<.74f||t>1.43f?.001f:1);
        On(ThreeSlab(f,"Shoulder plate",chest,x,y,ThreeOval(1.25f,.95f,8,.2f),.18f,new Color("8b9ac0"),Surface.Mint,.06f),pl).Natural=true;On(ThreeSlab(f,"Plate crest",chest+cam*.12f,x,y,[new(-.3f,-.1f),new(0,-.32f),new(.3f,-.1f),new(0,.3f)],.12f,ThreeRamGold,Surface.Mint,.03f),pl).Natural=true;
        return .5f;
    }

    // ── Brace · the rope team ────────────────────────────────────────────────
    float ThreeRopeTeam(Casting c)
    {
        c.Beats(.5f,.8f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);
        // A ring piton is driven beside every ally, clipped, and one rope runs through them all. Pulling it tight locks the row.
        Vector3 At(int i)=>HcFoot(c,order[i])+flat*.95f+along*.62f;Vector3 Ring(int i,float t)=>At(i)+SZ*(1.18f-1.6f*MathF.Pow(Ease(t,1.96f,2.36f),1.4f)-.12f*Ease(t,.6f,.66f));
        for(int i=0;i<order.Length;i++){int k=i;var at=At(i);float hit=.4f+.09f*i;var pin=f.Hub("Piton",at);ThreeMove(pin,t=>at+SZ*(3.4f*(1-MathF.Pow(Ease(t,hit-.3f,hit),2)))-SZ*(.12f*Ease(t,hit+.16f,hit+.2f)+1.7f*MathF.Pow(Ease(t,1.96f,2.36f),1.4f)),t=>new Basis(flat,.12f*MathF.Sin((t-hit)*50)*MathF.Exp(-Math.Max(0,t-hit)*14)*(t>hit?1:0)),t=>Ease(t,.02f,.14f));Piece P(Piece p){On(p,pin).Natural=true;return p;}
            P(ThreeSlab(f,"Piton blade",at+SZ*.4f,along,SZ,[new(0,-.9f),new(.2f,-.2f),new(.24f,.5f),new(-.24f,.5f),new(-.2f,-.2f)],.24f,ThreeRamIron,Surface.Mint,.06f));P(ThreeSpun(f,"Piton eye",at+SZ*1.12f,flat,[(.24f,-.08f),(.4f,-.06f),(.4f,.06f),(.24f,.08f),(.24f,-.08f)],16,ThreeRamGold,Surface.Mint));P(f.Ovoid("Piton cap",at+SZ*1.52f,SZ,.44f,.24f,ThreeRamIron,Surface.Mint));
            Brief(f.Floor("Driven in",at+SZ*.06f,1.7f,ThreeRamSnow,Surface.Wave,.8f),hit,.3f,.3f);for(int j=0;j<5;j++){float a=j*MathF.Tau/5+i;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var arc=HcLob(at+o*.2f,at+o*.85f-SZ*.12f,.55f);var chip=f.Ovoid("Rock chip",at,SZ,.2f,.15f,j%2==0?ThreeRamSnow:new Color("8b93b0"),Surface.Mint);chip.Natural=true;ThreeMove(chip,t=>arc(Math.Clamp((t-hit)/.36f,0,1)),t=>new Basis(o,t*12),t=>t<hit||t>hit+.37f?.001f:1);}
            // Snow packs up round the braced feet as a low rampart, open at the back.
            var foot=HcFoot(c,order[i]);ThreeLoft(f,"Packed snow",22,9,(u,v,t)=>{float g=Ease(t,1.05f,1.34f),d=Ease(t,1.94f,2.34f);float a=(u-.5f)*4.3f+MathF.Atan2(flat.Y,flat.X);float bump=.12f*MathF.Sin(u*19+k)+.07f*MathF.Sin(u*41);float w=v*MathF.PI;float r=1.12f+.27f*MathF.Cos(w)+bump*.5f;float end=MathF.Pow(MathF.Max(0,MathF.Sin(u*MathF.PI)),.5f);return foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r+SZ*((.5f+bump)*MathF.Sin(w)*g*end-1.3f*d-.02f);},ThreeMatter(new("4f86c8"),new("a9d4f4"),Colors.White,1,.12f,new(16,5),Vector2.Zero,.8f),1.05f,2.38f,0,0);
            HcBurst(c,HcWorld(order[i],-.6f),1.07f+.02f*i,2.4f,1);}
        float Tight(float t)=>Ease(t,.92f,1.05f);for(int i=0;i<order.Length-1;i++){int k=i;ThreeTube(f,"Climbing rope",40,8,(u,t)=>{float g=Ease(t,.56f+.1f*k,.84f+.06f*k);float w=u*g;var a=Ring(k,t);var b=Ring(k+1,t);float slack=.95f*(1-Tight(t));return a.Lerp(b,w)-SZ*(slack*4*w*(1-w))+SZ*(.05f*MathF.Sin(t*70+u*12)*Tight(t)*MathF.Exp(-Math.Max(0,t-1.05f)*9)*MathF.Sin(w*MathF.PI));},(u,t)=>.105f*Ease(t,.56f+.1f*k,.62f+.1f*k)+.001f,ThreeMatter(new("8f1f2a"),ThreeRamRed,ThreeRamSnow,1,.15f,new(2,34),Vector2.Zero,.62f),.55f,2.4f,0,0);}
        for(int e=0;e<2;e++){int i=e==0?0:order.Length-1;float d=e==0?-1:1;ThreeTube(f,"Rope end",16,7,(u,t)=>Ring(i,t)+along*(d*(.55f+.35f*Tight(t))*u)-SZ*(1.0f*u*u*(1-.3f*Tight(t))),(u,t)=>.1f*Ease(t,.6f,.74f)+.001f,ThreeMatter(new("8f1f2a"),ThreeRamRed,ThreeRamSnow,1,.15f,new(2,12),Vector2.Zero,.62f),.6f,2.4f,0,0);}
        return .8f;
    }

    // ── Cliff Rush · the sled ────────────────────────────────────────────────
    float ThreeSled(Casting c)
    {
        c.Beats(.5f,.62f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var road=ThreeRoad(c,m);var go=-road;var side=SZ.Cross(go).Normalized();var stop=HcFoot(c,m)+road*1.0f;float run=6.0f;
        // A bank of snow heaves up into a slope that ends at the foe's feet. The sled waits on its lip.
        float High(float d)=>2.7f*MathF.Pow(Math.Clamp((d-.6f)/(run-.6f),0,1),1.35f);float Rise(float t)=>Ease(t,.03f,.42f)*(1-Ease(t,1.5f,2.1f));
        ThreeLoft(f,"Snow slope",14,30,(u,v,t)=>{float d=-.5f+(run+2.4f)*v;float w=(u-.5f)*2;float edge=MathF.Sqrt(MathF.Max(0,1-w*w));float lip=1-Ease(d,run+1.0f,run+1.85f);return stop+road*d+side*(w*(1.25f+.12f*MathF.Sin(d*3)))+SZ*(((High(d)+.22f)*MathF.Pow(edge,.6f)*lip+.06f*MathF.Sin(d*5+w*4)*edge)*Rise(t)-.25f*(1-Rise(t)));},ThreeMatter(new("6fa6e0"),new("e2f3ff"),Colors.White,1,.16f,new(7,18),Vector2.Zero,.88f),.03f,2.14f,0,0);
        for(int i=0;i<5;i++){float d=1.7f+1.0f*i;int k=i;float w=(i%2==0?1:-1)*.92f;var root=stop+road*d+side*w;var fir=f.Hub("Little fir",root);ThreeMove(fir,t=>root+SZ*(High(d)*.62f*Rise(t)-1.6f*(1-Rise(t))),t=>new Basis(road,.07f*MathF.Sin(t*9+k)));for(int j=0;j<3;j++)On(ThreeSpun(f,"Fir tier",root+SZ*(.18f+.3f*j),SZ,[(0,0),(.4f-.1f*j,-.02f),(.36f-.1f*j,.08f),(.06f,.46f),(0,.5f)],9,j==2?ThreeRamSnow:j==1?new Color("3f8a6a"):new Color("2f6e58"),Surface.Mint),fir).Natural=true;}
        float D(float t)=>t<1.05f?run-(run-.1f)*MathF.Pow(Math.Clamp((t-.62f)/.43f,0,1),1.7f):.1f+1.0f*MathF.Sin(Math.Clamp((t-1.05f)/.3f,0,1)*MathF.PI*.5f);float Up(float t)=>t<1.05f?High(D(t))*Rise(t)+.3f:.3f+.7f*Crest(Math.Clamp((t-1.05f)/.32f,0,1));float Pitch(float t){if(t>=1.05f)return -.35f*Crest(Math.Clamp((t-1.05f)/.32f,0,1));float d=D(t);return -MathF.Atan2(High(d+.25f)-High(d-.25f),.5f)*Rise(t);}
        var start=stop+road*run+SZ*.3f;var sled=f.Hub("Racing sled",start);var pose=new Basis(go,side,SZ);ThreeMove(sled,t=>stop+road*D(t)+SZ*(Up(t)-2.0f*MathF.Pow(Ease(t,1.66f,2.1f),1.4f)),t=>new Basis(side,-Pitch(t))*new Basis(SZ,.5f*Ease(t,1.05f,1.35f)),t=>.05f+.95f*Ease(t,.12f,.4f));Piece P(Piece p){On(p,sled).Natural=true;return p;}
        foreach(float e in new[]{-1f,1f}){var o=start+side*(.5f*e);Vector3[] q=[o-go*1.15f,o-go*.4f,o+go*.7f,o+go*1.15f+SZ*.16f,o+go*1.38f+SZ*.48f,o+go*1.3f+SZ*.82f,o+go*1.06f+SZ*.92f];for(int i=0;i<q.Length-1;i++)P(f.Limb("Sled runner",q[i],q[i+1],.17f,ThreeRamGold,Surface.Mint));foreach(float g in new[]{-.7f,.05f,.75f})P(f.Limb("Sled strut",o+go*g,o+go*g*.92f+SZ*.46f-side*(.06f*e),.13f,ThreeRamWood,Surface.Mint));}
        for(int i=0;i<5;i++)P(ThreeSlab(f,"Sled slat",start+SZ*.52f+side*((i-2)*.24f)-go*.05f,go,side,ThreeBoxed(2.1f-.14f*Math.Abs(i-2),.19f),.12f,i%2==0?ThreeRamRed:new Color("f0dcb4"),Surface.Mint,.03f));P(f.Limb("Sled bar",start+go*1.08f+SZ*.92f-side*.55f,start+go*1.08f+SZ*.92f+side*.55f,.15f,ThreeRamGold,Surface.Mint));
        // It carries a load of mountain rock roped on.
        foreach(var (a,b,w) in new[]{(-.45f,.1f,.86f),(.25f,-.12f,.78f),(-.1f,.0f,.7f)})P(f.Add("Sled rock",Shape.BevelBlock,start+go*a+side*b+SZ*(w<.75f?1.25f:.9f),w,w,w<.8f?new Color("7d8bb5"):new Color("66729c"),Surface.Mint,new(a*2,.4f,a*3+1)));P(ThreeTorusBand(f,start+go*-.1f+SZ*.9f,go,.78f,ThreeRamRed));
        for(int i=0;i<14;i++){int k=i;float at=.66f+.028f*i;var p0=stop+road*D(at)+side*((k%2==0?1:-1)*.7f);p0+=SZ*(High(D(at))+.1f);var arc=HcLob(p0,p0+side*((k%2==0?1:-1)*(.8f+.1f*(k%4)))+road*.5f-SZ*(High(D(at))+.35f),.7f);var puff=f.Ovoid("Thrown snow",p0,SZ,.34f+.1f*(k%3),.3f,k%3==0?ThreeRamIce:ThreeRamSnow,Surface.Mint);puff.Natural=true;ThreeMove(puff,t=>arc(Math.Clamp((t-at)/.4f,0,1)),t=>new Basis(go,t*8),t=>t<at||t>at+.41f?.001f:1);}
        HcBurst(c,HcWorld(m),1.05f,4.6f,3);Slivers(f,HcChest(c,m),go+SZ*.7f,2.4f,14,ThreeRamSnow,1.06f,.16f);
        if(s.Miss)ThreeShrug(f,c,m,1.34f,2.36f);
        return .62f;
    }
    Piece ThreeTorusBand(Sculpt f,Vector3 at,Vector3 axis,float r,Color tint)=>ThreeSpun(f,"Load strap",at,axis,[(r-.06f,-.08f),(r+.06f,-.06f),(r+.06f,.06f),(r-.06f,.08f),(r-.06f,-.08f)],12,tint,Surface.Mint);

    // ── Bryn · the brazier ───────────────────────────────────────────────────
    float ThreeHotBrazier(Casting c)
    {
        c.Beats(.36f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=cam.Cross(x).Normalized();var foot=ThreeRamFront(c,2.5f);var bowl=foot+SZ*1.75f;var hit=HcChest(c,foe)+cam*.3f;
        // Three legs, a riveted bowl, live coals. It is up before the blow gets there and takes the edge off it.
        var hub=f.Hub("Brazier",foot);ThreeMove(hub,t=>foot-SZ*(3.4f*(1-Ease(t,.01f,.3f))+3.6f*MathF.Pow(Ease(t,2.4f,2.9f),1.4f)),t=>new Basis(cam,.22f*MathF.Sin(Math.Max(0,t-.46f)*26)*MathF.Exp(-Math.Max(0,t-.46f)*6)-.5f*Crest(Math.Clamp((t-1.16f)/.3f,0,1))));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        for(int i=0;i<3;i++){float a=i*MathF.Tau/3+.5f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(f.Limb("Brazier leg",foot+o*.95f,bowl-SZ*.5f+o*.4f,.17f,ThreeRamIron,Surface.Mint));P(f.Limb("Brazier brace",foot+o*.72f+SZ*.5f,foot+new Vector3(MathF.Cos(a+2.094f),MathF.Sin(a+2.094f),0)*.72f+SZ*.5f,.1f,ThreeRamIron,Surface.Mint));P(f.Ovoid("Claw foot",foot+o*1.0f+SZ*.08f,SZ,.36f,.26f,ThreeRamGold,Surface.Mint));}
        P(ThreeSpun(f,"Fire bowl",bowl-SZ*.6f,SZ,[(0,0),(.4f,.03f),(.8f,.28f),(1.02f,.66f),(1.16f,.7f),(1.14f,.84f),(.92f,.8f),(.7f,.46f),(0,.4f)],18,ThreeRamIron,Surface.Mint));for(int i=0;i<9;i++){float a=i*MathF.Tau/9;P(f.Ovoid("Bowl rivet",bowl+SZ*.02f+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.04f,SZ,.17f,.17f,ThreeRamGold,Surface.Mint));}
        for(int i=0;i<17;i++){float a=i*2.4f,r=.2f+.16f*(i%5);int k=i;var at=bowl+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,.02f+.2f*(1-r)+.06f*(i%3));P(f.Add("Coal",Shape.BevelBlock,at,.36f+.05f*(i%3),.36f+.05f*(i%3),i%3==0?new Color("ffb640"):i%3==1?new Color("ff6a24"):new Color("5a2a30"),Surface.Mint,new(i*.7f,i*1.3f,i)));}
        for(int i=0;i<7;i++){float a=i*MathF.Tau/7;int k=i;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);ThreeTube(f,"Brazier flame",12,8,(u,t)=>{float g=(.5f+.5f*Ease(t,.42f,.6f)+.8f*Ease(t,.7f,1.1f)*(1-Ease(t,1.3f,1.5f)))*(1-Ease(t,2.0f,2.5f));return bowl+o*(.5f*(1-.6f*u))+SZ*(.15f+1.35f*u*g*(.7f+.15f*(k%3)))+x*(.16f*MathF.Sin(u*5-t*15+k)*u);},(u,t)=>(.05f+.24f*MathF.Sin(MathF.PI*Math.Clamp(.18f+.8f*u,0,1))*(1-.5f*u))*Ease(t,.2f,.34f)*(1-Ease(t,2.2f,2.5f))+.001f,ThreeMatter(new("c23a12"),k%2==0?new("ff8a2a"):new("ffb640"),new("fff3c4"),.94f,.95f,new(2,4),new(0,-4),.62f),.2f,2.52f,0,0);}
        // The foe's own iron sticks in the coals, goes from red to white and is kicked back where it came from.
        var from=HcChest(c,foe);var inDir=(bowl-from).Normalized();var stand=bowl+SZ*.55f+inDir*.1f;var out0=(hit-stand).Normalized();var fall=HcFoot(c,foe)+ThreeRoad(c,foe)*.9f+cam*.5f+SZ*.15f;var tumble=HcLob(hit-out0*.5f,fall,.5f);
        Vector3 Iron(float t)=>t<.46f?from.Lerp(stand,MathF.Pow(Math.Clamp((t-.14f)/.32f,0,1),1.2f)):t<1.26f?stand+SZ*(.05f*MathF.Sin(t*60)*MathF.Exp(-(t-.46f)*8)+.8f*Ease(t,1.12f,1.26f)):t<1.6f?(stand+SZ*.8f).Lerp(hit-out0*.5f,MathF.Pow((t-1.26f)/.34f,1.3f)):tumble(Ease(t,1.66f,2.0f))-SZ*(.9f*Ease(t,2.4f,2.8f));
        Basis Turn(float t){var a=HcTurnTo(SX,inDir).Orthonormalized();var b=HcTurnTo(SX,(inDir*.4f-SZ).Normalized()).Orthonormalized();var d=HcTurnTo(SX,out0).Orthonormalized();return t<.4f?a:t<1.1f?a.Slerp(b,Ease(t,.4f,.52f)):t<1.6f?b.Slerp(d,Ease(t,1.1f,1.26f)):d*new Basis(SY,1.6f*Ease(t,1.66f,2.0f));}
        void Rod(string name,Color tone,Color tip,Func<float,bool> seen){var h=f.Hub(name,from);ThreeMove(h,Iron,Turn,t=>t>.13f&&t<2.82f&&seen(t)?1:.001f);On(ThreeSpun(f,"Iron bolt",from-SX*.9f,SX,[(0,0),(.16f,.06f),(.14f,.9f),(.4f,.86f),(.28f,1.3f),(0,1.95f)],8,tone,Surface.Mint),h).Natural=true;foreach(float e in new[]{0f,1f,2f}){float a=e*MathF.Tau/3;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);On(ThreeSlab(f,"Bolt fin",from-SX*.7f+o*.1f,SX,o,[new(-.24f,0),new(-.3f,.34f),new(.0f,.3f),new(.24f,0)],.08f,tip,Surface.Mint,.02f),h).Natural=true;}}
        Rod("Cold iron",new("8a4152"),ThreeBad,t=>t<.66f);Rod("Red iron",new("ff5a2a"),new("d23c1c"),t=>t>=.66f&&t<.94f||t>=2.1f);Rod("White iron",new("fff0b4"),new("ffb640"),t=>t>=.94f&&t<2.1f);
        Brief(f.Light("Blow taken",stand+cam*.4f,2.6f,ThreeBad,Surface.Starburst,.9f),.46f,.2f);Slivers(f,bowl+SZ*.4f,SZ-inDir*.5f,2f,12,new("ffb640"),.46f,.13f);ThreeFlinch(c,id,.48f,.03f);
        HcWake(f,"White iron path",u=>(stand+SZ*.8f).Lerp(hit,u),1.26f,.34f,14,.55f,new("fff0b4"),new("ff8a2a"));HcBurst(c,HcWorld(foe),1.6f,4.2f,3);Slivers(f,hit,-out0+SZ*.6f,2f,12,new("ffb640"),1.61f,.14f);
        return 1.2f;
    }

    // ── Rusk · the snowman ───────────────────────────────────────────────────
    float ThreeSnowman(Casting c)
    {
        c.Beats(.36f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var go=W(K9Dir(c));go.Z=0;go=go.Normalized();var side=SZ.Cross(go);bool low=s.Miss;
        // It stands in the way with its hat on. Below half health a second one stands behind it.
        int men=low?2:1;var struck=ThreeRamFront(c,2.7f)+SZ*1.9f;ThreeFoeBolt(f,c,struck+go*.55f,.44f);if(low)Brief(f.Light("Second block",ThreeRamFront(c,1.75f)+SZ*1.6f+side*.9f+cam*.4f,2f,ThreeRamIce,Surface.Starburst,.9f),.58f,.2f);
        for(int n=0;n<men;n++){int q=n;var foot=ThreeRamFront(c,n==0?2.7f:1.75f)+side*(n==0?0:.95f);float rise=.02f+.06f*n;var man=f.Hub("Snowman",foot);float Melt(float t)=>Ease(t,.86f+.08f*q,1.5f);
            ThreeMove(man,t=>foot-SZ*(3.6f*(1-Ease(t,rise,rise+.28f))+.3f*Melt(t)),t=>{var b=new Basis(side,-.16f*MathF.Sin(Math.Max(0,t-.44f)*22)*MathF.Exp(-Math.Max(0,t-.44f)*7));float k=Melt(t);return b.Scaled(new Vector3(1+.35f*k,1+.35f*k,1-.94f*k));},t=>t>1.56f+.08f*q?.001f:1);Piece P(Piece p){On(p,man).Natural=true;return p;}
            P(ThreeSpun(f,"Snow belly",foot,SZ,[(0,0),(.7f,.02f),(.95f,.3f),(.98f,.62f),(.8f,1.0f),(.52f,1.16f),(.7f,1.36f),(.72f,1.64f),(.56f,1.92f),(.34f,2.02f),(.5f,2.18f),(.54f,2.44f),(.42f,2.7f),(0,2.84f)],18,ThreeRamSnow,Surface.Mint));
            P(ThreeSpun(f,"Scarf",foot+SZ*2.0f,SZ,[(.38f,-.12f),(.56f,-.06f),(.58f,.08f),(.42f,.14f)],14,ThreeRamRed,Surface.Mint));P(ThreeSlab(f,"Scarf tail",foot+SZ*1.72f+cam*.62f+x*.28f,x,SZ,[new(-.14f,.3f),new(.14f,.3f),new(.2f,-.5f),new(-.06f,-.5f)],.1f,ThreeRamRed,Surface.Mint,.03f));
            P(ThreeSpun(f,"Hat brim",foot+SZ*2.66f,SZ,[(0,0),(.7f,0),(.72f,.09f),(.42f,.12f),(.4f,.66f),(.44f,.74f),(0,.76f)],14,ThreeRamDusk,Surface.Mint));P(ThreeSpun(f,"Hat band",foot+SZ*2.84f,SZ,[(.4f,-.07f),(.46f,-.05f),(.46f,.07f),(.4f,.09f)],14,ThreeRamGold,Surface.Mint));
            var face=(go*.35f+cam*.9f).Normalized();var fx=SZ.Cross(face).Normalized();P(ThreeSpun(f,"Carrot",foot+SZ*2.36f+face*.42f,face,[(0,-.05f),(.13f,0),(.08f,.3f),(0,.66f)],8,new Color("ff8a2a"),Surface.Mint));foreach(float e in new[]{-1f,1f}){P(f.Ovoid("Coal eye",foot+SZ*2.54f+face*.46f+fx*(.19f*e),face,.15f,.12f,new Color("231a34"),Surface.Mint));var arm=foot+SZ*1.6f+side*(.6f*e);P(f.Limb("Twig arm",arm,arm+side*(.85f*e)+SZ*.5f,.1f,ThreeRamWood,Surface.Mint));P(f.Limb("Twig finger",arm+side*(.6f*e)+SZ*.35f,arm+side*(.7f*e)+SZ*.8f,.07f,ThreeRamWood,Surface.Mint));}for(int i=0;i<3;i++)P(f.Ovoid("Coal button",foot+SZ*(1.0f+.36f*i)+face*(i==0?.8f:.7f),face,.17f,.12f,new Color("231a34"),Surface.Mint));
            // Melting leaves the hat on a spreading pool, and the pool runs back to the ram and climbs him.
            var hat=f.Hub("Left hat",foot);ThreeMove(hat,t=>foot+SZ*(.3f-1.2f*Ease(t,2.2f,2.7f)),t=>new Basis(cam,.3f),t=>t<1.55f+.08f*q||t>2.74f?.001f:1);On(ThreeSpun(f,"Fallen hat",foot,SZ,[(0,0),(.7f,0),(.72f,.09f),(.42f,.12f),(.4f,.66f),(.44f,.74f),(0,.76f)],14,ThreeRamDusk,Surface.Mint),hat).Natural=true;}
        for(int i=0;i<9;i++){float a=i*2.4f;var d=(-go*.4f+side*MathF.Cos(a)+SZ*(.4f+.5f*MathF.Abs(MathF.Sin(a)))).Normalized();var arc=HcLob(struck,struck+d*1.5f-SZ*(struck.Z-HcFoot(c,id).Z+.25f),.5f);int k=i;var bit=f.Ovoid("Snow lump",struck,SZ,.32f+.08f*(i%3),.3f,i%2==0?ThreeRamSnow:ThreeRamIce,Surface.Mint);bit.Natural=true;ThreeMove(bit,t=>arc(Math.Clamp((t-.44f)/.5f,0,1)),t=>new Basis(d,t*7+k),t=>t<.44f||t>.95f?.001f:1);}
        ThreeFlinch(c,id,.48f,.03f);var root=HcFoot(c,id);var src=ThreeRamFront(c,2.6f);
        // One broad tongue of meltwater runs home and lies shallow under him; seven snowdrops of the same snow stand up out of it, ring once and bow back in.
        ThreeLoft(f,"Melt water",10,30,(u,v,t)=>{float h=Ease(t,1.02f,1.4f),l=Ease(t,1.56f,1.84f);float q=Mathf.Lerp(l,h,v);var p=src.Lerp(root+go*.8f,q);return p+side*((u-.5f)*(1.2f-.45f*q+.18f*MathF.Sin(q*9-t*5))+.2f*MathF.Sin(q*6+1)*(1-q)*q*4)+SZ*(.05f+.18f*MathF.Sin(u*MathF.PI)*MathF.Sin(MathF.PI*Math.Clamp(v,.02f,.98f)));},ThreeMatter(new("1c6fa8"),new("8fdcff"),Colors.White,.94f,.4f,new(4,12),new(0,-5),.76f,.2f),1.02f,1.86f,0,0);
        ThreeLoft(f,"Melt pool",48,12,(u,v,t)=>{float a=u*MathF.Tau+1.2f*(1-v)*Ease(t,1.36f,1.9f),g=Ease(t,1.34f,1.58f),d=Ease(t,2.44f,2.86f);float r=(1.45f+.12f*MathF.Sin(a*3)+.06f*MathF.Sin(a*7))*g*v;float h=(.15f*(1-v*v)+.04f*MathF.Sin(v*15-t*15)*(1-v*.6f))*g+.05f;return root+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,h-.42f*d);},ThreeMatter(new("1c6fa8"),new("8fdcff"),Colors.White,.94f,.45f,new(9,5),new(1.4f,-1.6f),.74f,0,.12f),1.34f,2.88f,0,0);
        for(int i=0;i<7;i++){int k=i;float a=i*2.4f+.5f,born=1.42f+.035f*i,tall=1.0f+.28f*(i%3);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var at=root+o*(.98f+.22f*(i%2));var plant=f.Hub("Snowdrop",at);ThreeMove(plant,t=>at-SZ*(2.0f*(1-Ease(t,born,born+.22f))+2.2f*Ease(t,2.32f+.03f*k,2.74f)),t=>new Basis(SZ.Cross(o),.14f*MathF.Sin((t-born)*17+k)*MathF.Exp(-Math.Max(0,t-born)*2.4f)+.7f*Ease(t,2.2f+.03f*k,2.6f)),t=>t<born||t>2.8f?.001f:1);
            var top=at+SZ*tall+o*.1f;var bend=top+o*.3f+SZ*.12f;var lip=top+o*.48f-SZ*.1f;foreach(var (p,q) in new[]{(at-SZ*.3f,top),(top,bend),(bend,lip)})On(f.Limb("Drop stem",p,q,.09f,new Color("3f9a55"),Surface.Mint),plant).Natural=true;On(ThreeSlab(f,"Drop leaf",at+SZ*(.3f*tall)-o*.12f,SZ.Cross(o),SZ,[new(-.05f,-.4f),new(.09f,-.3f),new(.16f,.2f),new(.02f,.56f),new(-.09f,.1f)],.07f,new Color("55b862"),Surface.Mint,.02f),plant).Natural=true;
            On(ThreeSpun(f,"Drop cap",lip,-SZ,[(0,-.06f),(.13f,0),(.15f,.1f),(.08f,.14f)],10,new Color("6fd070"),Surface.Mint),plant).Natural=true;for(int j=0;j<3;j++){float b=j*MathF.Tau/3+a;var e=new Vector3(MathF.Cos(b),MathF.Sin(b),0);On(f.Ovoid("Drop petal",lip-SZ*.3f+e*.13f,(-SZ+e*.38f).Normalized(),.2f,.5f,j==0?Colors.White:ThreeRamSnow,Surface.Mint),plant).Natural=true;}}
        Brief(f.Floor("Thaw",root+SZ*.06f,3f,ThreeGood,Surface.Wave,.9f),1.6f,.5f,.3f);
        return 1.2f;
    }

    // ── Cairn · the swinging balls ───────────────────────────────────────────
    float ThreeSwingBalls(Casting c)
    {
        c.Beats(.36f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var go=W(K9Dir(c));go.Z=0;go=go.Normalized();var side=SZ.Cross(go);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        // Five stone balls hang in a row from a timber frame. The blow lands on the first, and only the last one moves.
        var foot=ThreeRamFront(c,3.0f)+flat*.35f;float tall=3.3f,drop=2.05f,gap=.64f;Vector3 Sunk(float t)=>-SZ*(5.0f*(1-Ease(t,.01f,.3f))+5.2f*MathF.Pow(Ease(t,2.5f,2.98f),1.4f));
        var frame=f.Hub("Swing frame",foot);ThreeMove(frame,t=>foot+Sunk(t),t=>new Basis(side,.03f*MathF.Sin(Math.Max(0,t-.44f)*30)*MathF.Exp(-Math.Max(0,t-.44f)*5)));Piece P(Piece p){On(p,frame).Natural=true;return p;}
        foreach(float g in new[]{-1f,1f}){foreach(float e in new[]{-1f,1f}){P(f.Limb("Frame leg",foot+go*(2.0f*g)+side*(.95f*e)-SZ*.2f,foot+go*(1.8f*g)+side*(.12f*e)+SZ*(tall+.1f),.2f,ThreeRamWood,Surface.Mint));}P(f.Limb("Frame tie",foot+go*(1.92f*g)+side*.6f+SZ*1.1f,foot+go*(1.92f*g)-side*.6f+SZ*1.1f,.13f,ThreeRamGold,Surface.Mint));P(f.Ovoid("Frame knob",foot+go*(1.8f*g)+SZ*(tall+.2f),SZ,.46f,.46f,ThreeRamGold,Surface.Mint));}
        P(f.Limb("Top beam",foot-go*1.95f+SZ*tall,foot+go*1.95f+SZ*tall,.24f,ThreeRamWood,Surface.Mint));
        // Ball 0 takes the blow, ball 4 is nearest the ram. The two ends trade the swing three times, a little less each time.
        float Beat(float t)=>t<.44f?0:(t-.44f)/.387f;float Angle(int i,float t){if(t<.44f)return 0;float n=Beat(t);float k=MathF.Exp(-.16f*n);int half=(int)MathF.Floor(n);float q=n-half;float a=1.05f*k*MathF.Sin(q*MathF.PI);if(t>2.1f)a*=1-Ease(t,2.1f,2.5f);return half%2==0?(i==4?-a:0):(i==0?a:0);}
        Color[] tone=[new("6fd8c0"),new("8a97c4"),new("a3aed6"),new("8a97c4"),new("6fd8c0")];for(int i=0;i<5;i++){int k=i;var pin=foot+go*((2-i)*gap)+SZ*(tall-.1f);var arm=f.Hub("Hung ball",pin);ThreeMove(arm,t=>pin+Sunk(t),t=>new Basis(side,-Angle(k,t)));var at=pin-SZ*drop;
            On(f.Ovoid("Stone ball",at,SZ,gap*.98f,gap*.98f,tone[i],Surface.Mint),arm).Natural=true;On(ThreeSpun(f,"Ball band",at,SZ,[(.3f,-.07f),(.345f,-.05f),(.345f,.05f),(.3f,.07f)],16,ThreeRamGold,Surface.Mint),arm).Natural=true;On(f.Ovoid("Ball staple",at+SZ*.34f,SZ,.16f,.16f,ThreeRamGold,Surface.Mint),arm).Natural=true;foreach(float e in new[]{-1f,1f})On(f.Limb("Ball cord",at+SZ*.36f,pin+side*(.1f*e),.055f,ThreeRamSnow,Surface.Mint),arm).Natural=true;}
        var first=foot+go*(2*gap)+SZ*(tall-.1f-drop);ThreeFoeBolt(f,c,first+go*.3f,.44f);ThreeFlinch(c,id,.5f,.03f);
        // Each time the last ball swings out it pushes a gust into the ram. The third push is the full one.
        // The wind shows by what it carries: dandelion seeds, a few with each small push and a whole head of them with the third.
        var root=HcFoot(c,id);void Fluff(int k,float at,float span,Vector3 a0,Vector3 b0,float rise){var hub=f.Hub("Dandelion seed",a0);ThreeMove(hub,t=>{float q=Math.Clamp((t-at)/span,0,1);return a0.Lerp(b0,1-MathF.Pow(1-q,1.5f))+SZ*(rise*4*q*(1-q)+.14f*MathF.Sin(q*13+k))+side*(.16f*MathF.Sin(q*9+k*1.7f))-SZ*(1.5f*MathF.Pow(Ease(q,.8f,1f),2));},t=>new Basis(go,.5f*MathF.Sin(t*9+k))*new Basis(side,-.55f+.3f*MathF.Sin(t*7+k)),t=>t<at||t>=at+span?.001f:1.15f);
            void P(Piece p){On(p,hub).Natural=true;}P(f.Ovoid("Seed husk",a0-SZ*.3f,SZ,.11f,.3f,new Color("b8733a"),Surface.Mint));P(f.Limb("Seed stalk",a0-SZ*.2f,a0+SZ*.16f,.045f,ThreeRamSnow,Surface.Mint));for(int i=0;i<8;i++){float a=i*MathF.PI/4;var tip=a0+SZ*.3f+(side*MathF.Cos(a)+go*MathF.Sin(a))*.27f;P(f.Limb("Seed down",a0+SZ*.16f,tip,.045f,i%2==0?Colors.White:new Color("d8fff0"),Surface.Mint));P(f.Ovoid("Seed tuft",tip,SZ,.1f,.08f,Colors.White,Surface.Mint));}}
        for(int n=0;n<2;n++)for(int i=0;i<3+n;i++)Fluff(i+n*5,.6f+.774f*n+.03f*i,.44f,foot-go*(2*gap+.55f)-SZ*foot.Z+SZ*(root.Z+.7f+.25f*i)+side*(.4f*(i-1)),root+go*(.95f-.1f*i)+SZ*(.5f+.2f*i)+side*(.45f*(i-1)),.25f);
        for(int i=0;i<14;i++){float e=i%2==0?-1:1;Fluff(i+20,1.56f+.035f*i,.8f+.05f*(i%3),root+go*(1.9f-.1f*(i%4))+side*(e*(.35f+.12f*(i%4)))+SZ*(.5f+.16f*(i%5)),root-go*(2.4f+.3f*(i%3))+side*(e*(1.1f+.3f*(i%4)))+SZ*(.9f+.35f*(i%4)),.35f);}
        foreach(float e in new[]{-1f,1f})for(int i=0;i<2;i++){float q=e,h=.6f+.6f*i;HcWake(f,"Gust streak",u=>root+go*(1.9f-4.2f*u)+side*(q*(.6f+.55f*MathF.Sin(u*MathF.PI)))+SZ*(h+.25f*MathF.Sin(u*5)),1.58f+.12f*i,.36f,11,.3f,Colors.White,new("aef7d2"));}
        for(int i=0;i<10;i++){int k=i;float e=i%2==0?-1:1,go0=1.62f+.045f*i;var a0=root+go*(1.3f-.2f*(i%4))+side*(e*(.95f+.12f*(i%3)))+SZ*.2f;var tuft=f.Ovoid("Torn grass",a0,go,.13f,.42f,i%3==0?new Color("aef7d2"):new Color("6fae4a"),Surface.Mint);tuft.Natural=true;ThreeMove(tuft,t=>{float q=Math.Clamp((t-go0)/.55f,0,1);return a0-go*(2.9f*q)+SZ*(1.3f*4*q*(1-q)*.8f-.3f*q*q);},t=>new Basis(side,(t-go0)*11+k),t=>t<go0||t>go0+.55f?.001f:1);}
        Brief(f.Floor("Gust",root+SZ*.06f,3.2f,ThreeRamIce,Surface.Wave,.85f),1.6f,.5f,.3f);
        if(s.Improved){var b=HcChest(c,foe);HcWake(f,"Back draught",u=>first.Lerp(b,u),1.86f,.28f,12,.4f,new("aef7d2"),new("49a88a"));}
        return 1.2f;
    }

    // ── Orin · the ball of wool ──────────────────────────────────────────────
    float ThreeWoolBall(Casting c)
    {
        c.Beats(.36f,1.1f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var go=W(K9Dir(c));go.Z=0;go=go.Normalized();var side=SZ.Cross(go);var rest=ThreeRamFront(c,2.6f)+SZ*1.35f;var others=c.Marks.OrderBy(m=>HcFoot(c,m).DistanceTo(HcFoot(c,id))).ToArray();
        ThreeFoeBolt(f,c,rest+go*.95f,.44f);ThreeFlinch(c,id,.48f,.03f);
        // It gives under the blow like a cushion, springs back round and starts to run off its own thread.
        float Small(float t)=>1-.86f*Ease(t,.96f,2.0f);Vector3 Way(float t)=>rest+SZ*(3.8f*(1-MathF.Pow(Ease(t,.0f,.3f),2))*1f+.12f*MathF.Sin(t*8)*Ease(t,.6f,.9f))-go*(.5f*Crest(Math.Clamp((t-.42f)/.4f,0,1)))-SZ*(1.7f*Ease(t,2.1f,2.6f));
        var ball=f.Hub("Wool ball",rest);ThreeMove(ball,Way,t=>{float q=.34f*MathF.Exp(-Math.Max(0,t-.44f)*5)*MathF.Cos(Math.Max(0,t-.44f)*20)*(t>.42f?1:0);var sq=HcTurnTo(SX,go).Orthonormalized();return sq*Basis.FromScale(new Vector3(1-q,1+q*.5f,1+q*.5f))*sq.Inverse()*new Basis(cam,-11*Math.Max(0,t-.92f));},t=>t>2.62f?.001f:Small(t));Piece P(Piece p){On(p,ball).Natural=true;return p;}
        P(f.Ovoid("Wool heart",rest,SZ,2.0f,2.0f,new Color("f2b53a"),Surface.Mint));for(int i=0;i<11;i++){var ax=new Vector3(MathF.Sin(i*2.4f)*.9f,MathF.Cos(i*2.4f)*.9f,-1+.19f*i).Normalized();var p1=ax.Cross(new Vector3(.3f,.2f,.9f)).Normalized();var p2=ax.Cross(p1);for(int j=-1;j<=1;j++){float o=.17f*j,r=MathF.Sqrt(1.04f*1.04f-o*o);var skin=i%3==0?ThreeRamWool:i%3==1?new Color("ffc650"):new Color("fff3cf");P(ThreeSpun(f,"Wound yarn",rest+ax*o,ax,[(r-.05f,-.075f),(r+.05f,-.04f),(r+.05f,.04f),(r-.05f,.075f),(r-.05f,-.075f)],26,skin,Surface.Mint));}}
        // One thread for each friend. It runs over, winds up from the feet and closes as a ribbed coat.
        for(int i=0;i<others.Length;i++){int m=others[i],k=i;var foot=HcFoot(c,m);float start=.96f+.08f*i,done=1.60f+.03f*i;float turns=5,r0=.86f;var enter=foot+new Vector3(MathF.Cos(k),MathF.Sin(k),0)*r0+SZ*.15f;
            ThreeTube(f,"Running yarn",30,7,(u,t)=>{float h=Ease(t,start,start+.28f);var a=Way(t);var w=u*h;return a.Lerp(enter,w)+SZ*(1.2f*4*w*(1-w)*.6f)+cam*(.15f*MathF.Sin(w*13+t*9));},(u,t)=>.085f*Ease(t,start,start+.05f)*(1-Ease(t,2.0f,2.1f))+.001f,ThreeMatter(new("c8881c"),ThreeRamWool,Colors.White,1,.3f,new(2,30),new(0,-3),.66f),start,2.12f,0,0);
            ThreeLoft(f,"Knitted coat",40,46,(u,v,t)=>{float g=Ease(t,start+.2f,done);float w=v*g;float rib=MathF.Abs(MathF.Sin(v*MathF.PI*turns));float cable=.05f*MathF.Sin(u*MathF.Tau*11+v*30);float a=u*MathF.Tau;float r=(r0+.09f*rib+cable-.16f*v*v)*(1+.12f*Crest(Math.Clamp((t-done)/.2f,0,1)));return foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r+SZ*(.1f+1.1f*w-1.4f*MathF.Pow(Ease(t,2.5f,2.98f),1.4f));},ThreeMatter(new("d08a1e"),ThreeRamWool,Colors.White,.96f,.3f,new(22,14),Vector2.Zero,.72f,0,.06f),start+.2f,3.0f,0,0);
            Brief(f.Light("Coat closed",HcCrown(c,m)+cam*.2f,1.9f,ThreeRamWool,Surface.Starburst,.9f),done,.2f);}
        return 1.1f;
    }

    // ── Slate · the alphorn ──────────────────────────────────────────────────
    float ThreeAlphorn(Casting c)
    {
        c.Beats(.36f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var go=W(K9Dir(c));go.Z=0;go=go.Normalized();var side=SZ.Cross(go);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        // A long horn lies along the ground with its bell turned up at the enemy.
        var back=ThreeRamFront(c,.4f)+SZ*1.75f+flat*.95f;var bend=ThreeRamFront(c,3.5f)+SZ*.42f+flat*.5f;var bell=bend+go*.75f+SZ*1.25f;Vector3 Bore(float u){float q=1-u;return back*(q*q*q)+(back.Lerp(bend,.55f)-SZ*.1f)*(3*q*q*u)+(bend-SZ*.35f+go*.35f)*(3*q*u*u)+bell*(u*u*u);}
        float Up(float t)=>-(3.2f*(1-Ease(t,.01f,.3f))+3.6f*MathF.Pow(Ease(t,2.44f,2.94f),1.4f));float Swell(float u,float t){float w=t<1.0f?1-Ease(t,.46f,.96f):Ease(t,1.24f,1.6f);bool on=t>.44f&&t<1.62f;return on?.17f*MathF.Exp(-MathF.Pow((u-w)/.09f,2)):0;}
        ThreeTube(f,"Alphorn",46,14,(u,t)=>Bore(u)+SZ*Up(t),(u,t)=>.1f+.09f*u+.62f*MathF.Pow(MathF.Max(0,(u-.72f)/.28f),2.2f)+Swell(u,t),ThreeMatter(new("4a2a1c"),new("b87338"),new("ffdca0"),1,.12f,new(5,9),Vector2.Zero,.82f),.01f,2.98f,0,0);
        var hub=f.Hub("Horn fittings",back);ThreeMove(hub,t=>back+SZ*Up(t));Piece P(Piece p){On(p,hub).Natural=true;return p;}var lipAxis=(Bore(1)-Bore(.97f)).Normalized();P(ThreeSpun(f,"Bell rim",bell-lipAxis*.02f,lipAxis,[(.72f,-.1f),(.88f,-.06f),(.9f,.06f),(.76f,.08f),(.7f,-.04f),(.72f,-.1f)],22,ThreeRamGold,Surface.Mint));P(ThreeSpun(f,"Horn throat",bell-lipAxis*.16f,lipAxis,[(0,0),(.66f,.03f),(0,.06f)],18,new Color("22142e"),Surface.Mint));
        for(int i=0;i<4;i++){float u=.16f+.17f*i;var at=Bore(u);var d=(Bore(u+.02f)-Bore(u-.02f)).Normalized();P(ThreeSpun(f,"Horn binding",at,d,[(.13f+.09f*u,-.13f),(.2f+.09f*u,-.1f),(.2f+.09f*u,.1f),(.13f+.09f*u,.13f)],12,i%2==0?ThreeRamDusk:ThreeRamGold,Surface.Mint));}P(f.Ovoid("Mouthpiece",back,(Bore(.03f)-back).Normalized(),.34f,.36f,ThreeRamGold,Surface.Mint));foreach(float e in new[]{-1f,1f})P(f.Limb("Horn stand",bend+SZ*.1f,bend+side*(.55f*e)-SZ*.42f,.12f,ThreeRamWood,Surface.Mint));
        ThreeFoeBolt(f,c,bell+go*.1f,.44f);ThreeFlinch(c,id,.5f,.03f);
        // What went in comes back three times as loud: three ribbed rings of sound, each wider than the last.
        var hit=HcChest(c,foe)+cam*.2f;var d0=(hit-bell).Normalized();var p1=d0.Cross(SZ).Normalized();var p2=d0.Cross(p1);
        for(int i=0;i<3;i++){float at=1.30f+.1f*i;int k=i;ThreeLoft(f,"Echo ring",40,8,(u,v,t)=>{float q=Math.Clamp((t-at)/.3f,0,1);float a=u*MathF.Tau,b=v*MathF.Tau;float r=(.5f+.85f*q)*(1+.09f*MathF.Sin(a*8+t*20));float w=(.17f+.06f*k)*(1-.5f*q)*(1-Ease(t,at+.28f,at+.42f));var o=p1*MathF.Cos(a)+p2*MathF.Sin(a);return bell.Lerp(hit,q)+o*(r+w*MathF.Cos(b))+d0*(w*MathF.Sin(b));},ThreeMatter(ThreeRamDusk,new("a678ff"),new("f3e4ff"),.86f,.6f,new(16,2),new(3,0),.74f),at,at+.43f,.02f,.03f);}
        HcBurst(c,HcWorld(foe),1.6f,3.4f,1);ThreeFlinch(c,foe,1.72f,.04f);ThreeFlinch(c,foe,1.84f,.04f);
        // The gold star is blown clean off the foe's head and tumbles into the grass behind.
        var star=HcCrown(c,foe)+SZ*1.35f;var away=HcFoot(c,foe)-ThreeRoad(c,foe)*1.7f-SZ*.35f;var arc2=HcLob(star,away,.55f);ThreeEssence(f,c,"buff",.06f,2.1f,t=>arc2(Math.Clamp((t-1.62f)/.46f,0,1)),t=>.74f*(t>2.08f?.001f:1));
        return 1.24f;
    }
}
