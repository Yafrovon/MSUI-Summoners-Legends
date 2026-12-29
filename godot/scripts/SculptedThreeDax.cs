using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Pterrordax. A hunter's tools. The five books ask whether the foe is prey, the last one to have moved. The
// tracks sign marks prey, and every tool does one thing more for it than it does for anybody else.
public partial class Valley
{
    static readonly Color ThreeDaxRust=new("d8582c"),ThreeDaxTeal=new("1f7f86"),ThreeDaxBone=new("f4e6c4"),ThreeDaxIndigo=new("34306a"),ThreeDaxGold=new("f2b640"),ThreeDaxVenom=new("8fe04a"),ThreeDaxSea=new("58c8ee"),ThreeDaxDusk=new("8a5ad8");

    static void ThreeCastsDax(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Pterrordax:1:Hooked Beak"]=((v,c)=>v.ThreeFishingFly(c),.05f,CastMode.Stand);
        t["catalog:Pterrordax:2:Wingbeat"]=((v,c)=>v.ThreeChalkFelts(c),.06f,CastMode.Stand);
        t["catalog:Pterrordax:2:Crosscut"]=((v,c)=>v.ThreeCrosscutSaw(c),.08f,CastMode.Stand);
        t["book:Krax"]=((v,c)=>v.ThreeCoalIron(c),.09f,CastMode.Stand);
        t["book:Sira"]=((v,c)=>v.ThreeHandPump(c),.06f,CastMode.Stand);
        t["book:Talon"]=((v,c)=>v.ThreeNutcracker(c),.07f,CastMode.Stand);
        t["book:Arin"]=((v,c)=>v.ThreeCanvasGlider(c),.05f,CastMode.Stand);
        t["book:Yarro"]=((v,c)=>v.ThreePickaxe(c),.1f,CastMode.Stand);
    }

    // ── Hooked Beak · the fishing fly ────────────────────────────────────────
    float ThreeFishingFly(Casting c)
    {
        c.Beats(.36f,.5f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0],id=c.Who.Id;var cam=HcCam(c);var beak=HcCrown(c,id)+W(K9Dir(c))*.9f;var chest=HcChest(c,m)+cam*.2f;var lob=HcLob(beak+SZ*1.1f,chest,1.5f);var dir=(chest-beak).Normalized();var side=dir.Cross(SZ).Normalized();var up=side.Cross(dir);var land=HcFoot(c,id)+W(K9Dir(c))*1.7f;
        // Cast out over the lane, one bite, then a hard pull home on the line.
        Vector3 Way(float t){if(t<.4f)return beak+SZ*(1.1f+.25f*MathF.Sin(t*9));if(t<.72f)return lob(MathF.Pow((t-.4f)/.32f,1.2f));if(t<.92f)return chest+dir*(.12f*MathF.Sin((t-.72f)*40)*(1-Ease(t,.72f,.92f)));float q=Ease(t,.92f,1.36f);return chest.Lerp(land+SZ*.7f,q)+SZ*(1.7f*4*q*(1-q)-2.2f*MathF.Pow(Ease(t,1.42f,1.84f),1.4f));}
        Basis Lean(float t)=>new Basis(side,t<.4f?1.25f:t<.72f?1.25f-1.25f*Ease(t,.4f,.7f):-1.4f*Ease(t,.92f,1.1f))*new Basis(dir,1.6f*(1-Ease(t,.4f,.7f)));
        var hub=f.Hub("Fishing fly",beak);ThreeMove(hub,Way,Lean,t=>Ease(t,.02f,.2f));Piece P(Piece p){On(p,hub).Natural=true;return p;}var o=beak;
        // A gilt hook: straight shank, round bend, one barb, and a dressed fly tied on behind.
        Vector3 Bend(float q){if(q<.42f)return o-dir*(1.35f-1.35f*q/.42f);float a=(q-.42f)/.58f*3.7f;return o+dir*(.46f*MathF.Sin(a))+up*(.46f-.46f*MathF.Cos(a));}
        On(ThreeTube(f,"Gilt hook",34,10,(u,t)=>Bend(u),(u,t)=>.115f*(1-.55f*Ease(u,.8f,1f)),ThreeMatter(new("a86a1c"),ThreeDaxGold,new("fff4c8"),1,.35f,new(3,8),new(0,.2f),.8f),0,1.9f,0,0),hub);
        var tip=Bend(1);var run=(Bend(1)-Bend(.97f)).Normalized();P(ThreeSpun(f,"Hook point",tip,run,[(.05f,-.05f),(.13f,.02f),(.05f,.2f),(0,.42f)],8,ThreeDaxGold,Surface.Mint));P(f.Limb("Hook barb",tip+run*.05f,tip-run*.24f-dir*.2f,.09f,ThreeDaxGold,Surface.Mint));P(ThreeSpun(f,"Hook eye",o-dir*1.46f,side,[(.07f,-.05f),(.17f,-.03f),(.17f,.03f),(.07f,.05f)],14,ThreeDaxGold,Surface.Mint));
        P(ThreeSpun(f,"Fly body",o-dir*1.2f,dir,[(0,0),(.17f,.08f),(.22f,.3f),(.18f,.62f),(.1f,.86f),(0,.9f)],12,ThreeDaxTeal,Surface.Mint));for(int i=0;i<3;i++)P(ThreeSpun(f,"Fly thread",o-dir*(1.0f-.22f*i),dir,[(.17f,-.03f),(.25f,0),(.17f,.03f)],12,i==1?ThreeDaxBone:ThreeDaxRust,Surface.Mint));
        for(int i=0;i<9;i++){float a=i*MathF.Tau/9;var r=up*MathF.Cos(a)+side*MathF.Sin(a);P(ThreeSlab(f,"Hackle",o-dir*1.12f+r*.1f,r.Cross(dir).Normalized(),(r*.75f+dir*.65f).Normalized(),[new(-.05f,0),new(.05f,0),new(.13f,.42f),new(.03f,.86f),new(-.08f,.5f)],.045f,i%3==0?ThreeDaxBone:i%3==1?ThreeDaxRust:ThreeDaxSea,Surface.Feather,.012f));}
        foreach(float e in new[]{-1f,1f}){P(f.Ovoid("Fly eye",o-dir*1.26f+side*(.15f*e),side,.17f,.14f,ThreeDaxBone,Surface.Mint));P(f.Ovoid("Fly pupil",o-dir*1.26f+side*(.22f*e),side,.08f,.06f,ThreeDaxIndigo,Surface.Mint));}
        // The line hangs slack on the way out and goes straight as a bar when it is pulled.
        ThreeTube(f,"Fishing line",30,6,(u,t)=>{var a=beak;var b=Way(t)-Lean(t)*dir*1.5f;float slack=t<.72f?.8f*Ease(t,.4f,.55f):.8f*(1-Ease(t,.72f,.8f));return a.Lerp(b,u)-SZ*(slack*4*u*(1-u)*.5f)+side*(.06f*MathF.Sin(u*20-t*60)*(t>.72f&&t<1.2f?1:0)*u*(1-u)*4);},(u,t)=>.032f*Ease(t,.04f,.16f)*(1-Ease(t,1.4f,1.6f))+.001f,ThreeMatter(ThreeDaxBone,ThreeDaxSea,Colors.White,1,.7f,new(2,20),new(0,-7),.75f),.04f,1.62f,0,0);
        // What it brings back: three scales of the foe's own pace, strung along the line.
        for(int i=0;i<3;i++){int k=i;var scale=f.Hub("Caught pace",chest);ThreeMove(scale,t=>{float q=Ease(t,.94f+.06f*k,1.3f+.06f*k);return chest.Lerp(HcCrown(c,id)+SZ*.6f,q)+SZ*(1.3f*4*q*(1-q));},t=>new Basis(side,t*13+k),t=>t<.74f||t>1.32f+.06f*k?.001f:Ease(t,.74f,.84f));On(ThreeSlab(f,"Pace scale",chest,side,up,[new(0,-.3f),new(.24f,0),new(.14f,.26f),new(-.14f,.26f),new(-.24f,0)],.12f,ThreeDaxSea,Surface.Mint,.04f),scale).Natural=true;}
        HcBurst(c,HcWorld(m),.72f,3.2f,1);Slivers(f,chest,-dir+SZ*.6f,1.5f,8,ThreeDaxGold,.73f,.11f);
        return .5f;
    }

    // ── Wingbeat · the chalk felts ───────────────────────────────────────────
    float ThreeChalkFelts(Casting c)
    {
        c.Beats(.5f,.78f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var s=ThreeStudy!;int m=c.Marks[0],id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var chest=HcChest(c,m)+cam*.25f;var crown=HcCrown(c,id);
        // Two blackboard felts. The first wipes the caster's own trouble off, then both close on the foe like hands.
        var token=crown+SZ*1.1f;var gone=chest+SZ*1.9f;
        Vector3 Way(int e,float t){var a=e<0?token+x*(1.5f-2.1f*Ease(t,.34f,.6f)):token+x*1.9f+SZ*.7f;var b=chest+x*(e*1.75f);float q=Ease(t,.6f,.92f);var p=a.Lerp(b,q)+SZ*(1.1f*4*q*(1-q));float clap=MathF.Pow(Math.Clamp((t-.95f)/.1f,0,1),2)-.62f*Ease(t,1.12f,1.36f);return p-x*(e*1.32f*clap)-SZ*(4.4f*MathF.Pow(Ease(t,1.5f,2.2f),1.5f))+SZ*(1.6f*(1-Ease(t,.02f,.32f)));}
        for(int i=0;i<2;i++){int e=i==0?-1:1;var o=token;var hub=f.Hub("Chalk felt",o);ThreeMove(hub,t=>Way(e,t),t=>new Basis(cam,e*(.9f*(1-Ease(t,.6f,.92f))+.55f*Ease(t,1.16f,1.5f))+.07f*MathF.Sin(t*40)*(e<0?Ease(t,.34f,.38f)*(1-Ease(t,.58f,.62f)):0)),t=>Ease(t,.02f,.22f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
            var face=-x*e;var tone=i==0?ThreeDaxTeal:ThreeDaxRust;
            P(ThreeSlab(f,"Felt back",o-face*.32f,cam,up,[new(-.5f,-1.0f),new(.5f,-1.0f),new(.56f,-.8f),new(.56f,.8f),new(.5f,1.0f),new(-.5f,1.0f),new(-.56f,.8f),new(-.56f,-.8f)],.22f,tone,Surface.Mint,.06f));for(int j=0;j<5;j++)P(ThreeSlab(f,"Felt strip",o-face*.02f+up*(-.76f+.38f*j),cam,up,[new(-.5f,-.16f),new(.5f,-.16f),new(.5f,.16f),new(-.5f,.16f)],.46f,j%2==0?ThreeDaxBone:new Color("d8cfe8"),Surface.Mint,.07f));
            P(f.Limb("Felt handle",o-face*.6f-up*.5f,o-face*.6f+up*.5f,.2f,ThreeDaxGold,Surface.Mint));foreach(float z in new[]{-.5f,.5f})P(f.Limb("Handle post",o-face*.4f+up*z,o-face*.62f+up*z,.16f,ThreeDaxGold,Surface.Mint));P(ThreeSlab(f,"Chalk wing",o-face*.44f+cam*.0f,up,cam,[new(-.3f,-.3f),new(0,-.12f),new(.3f,-.3f),new(.12f,.0f),new(.0f,.34f),new(-.12f,0)],.06f,ThreeDaxBone,Surface.Mint,.02f));}
        // The wiped sign rides on the first felt and is clapped onto the foe. If it holds, it goes home again.
        ThreeEssence(f,c,"defdown",.05f,s.Miss?2.36f:1.05f,t=>{if(t<.46f)return token;var on=Way(-1,t)+x*.75f+cam*.2f;if(!s.Miss)return token.Lerp(on,Ease(t,.46f,.6f));return token.Lerp(on,Ease(t,.46f,.6f)*(1-Ease(t,1.12f,1.5f)));},t=>.74f*Ease(t,.05f,.16f)*(1-.25f*Ease(t,.6f,.9f)));
        // Chalk dust. It bursts from between the felts, hangs as a bank before the eyes and then settles.
        for(int i=0;i<16;i++){int k=i;float a=i*2.4f,r=.5f+.075f*i;var o=chest+SZ*.35f;var d=x*(MathF.Cos(a)*r)+up*(MathF.Sin(a)*r*.75f)+cam*(.2f*MathF.Sin(a*3));ThreePuff(f,"Chalk dust",t=>{float g=Math.Max(0,t-1.05f);return o+d*(1-MathF.Exp(-g*9))-SZ*(3.6f*MathF.Pow(Ease(t,1.6f+.02f*k,2.3f),1.6f));},t=>(.2f+.24f*((k*3)%5)/4f)*(1-MathF.Exp(-Math.Max(0,t-1.05f)*13)),k,ThreeReek(new("a99bd0"),k%4==0?new("ffd9b0"):k%4==1?new("c6e8f0"):new("ece6fa"),Colors.White),1.05f,2.36f);}
        HcBurst(c,HcWorld(m),1.05f,4.2f,2);Slivers(f,chest,SX+SZ*.5f,2f,12,ThreeDaxBone,1.06f,.12f);
        if(s.Miss)ThreeShrug(f,c,m,1.46f,2.36f);
        return .78f;
    }

    // ── Crosscut · the two-handed saw ────────────────────────────────────────
    float ThreeCrosscutSaw(Casting c)
    {
        c.Beats(.5f,.8f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var chest=HcChest(c,m)+cam*.55f+SZ*.15f;var road=ThreeRoad(c,m);
        // One stroke out at 1.05, one stroke home at 1.42. Between them it hangs at the end of its travel.
        float Slide(float t)=>-3.4f*(1-Ease(t,.08f,.5f))-1.25f*Ease(t,.5f,.8f)+2.35f*MathF.Pow(Math.Clamp((t-.98f)/.2f,0,1),.8f)-2.3f*MathF.Pow(Math.Clamp((t-1.35f)/.2f,0,1),.8f);
        Vector3 Way(float t)=>chest+x*Slide(t)+SZ*(1.5f*(1-Ease(t,.5f,.92f))+.35f*Crest(Math.Clamp((t-1.18f)/.17f,0,1))-4.4f*MathF.Pow(Ease(t,1.72f,2.32f),1.5f));Basis Lean(float t)=>new Basis(cam,.32f*(1-Ease(t,.5f,.92f))-.12f*Ease(t,1.0f,1.2f)+.2f*Ease(t,1.35f,1.5f)-.8f*Ease(t,1.72f,2.3f))*new Basis(x,-.25f);
        var hub=f.Hub("Crosscut saw",chest);ThreeMove(hub,Way,Lean,t=>Ease(t,.02f,.2f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        var edge=new List<Vector2>{new(-1.9f,.34f),new(-1.95f,-.02f)};for(int i=0;i<15;i++){float q=(i+.5f)/15,w=-1.86f+3.72f*q;float belly=-.1f-.34f*MathF.Sin(q*MathF.PI);bool rake=i%5==4;edge.Add(new(w-.1f,belly));edge.Add(new(w,belly-(rake?.12f:.27f)));edge.Add(new(w+.1f,belly));}edge.Add(new(1.95f,-.02f));edge.Add(new(1.9f,.34f));edge.Add(new(.9f,.46f));edge.Add(new(-.9f,.46f));
        P(ThreeSlab(f,"Saw blade",chest,x,up,edge.ToArray(),.1f,new Color("8fa6c8"),Surface.Mint,.03f));P(ThreeSlab(f,"Saw spine",chest+up*.33f,x,up,[new(-1.8f,-.07f),new(1.8f,-.07f),new(1.0f,.1f),new(-1.0f,.1f)],.2f,ThreeDaxIndigo,Surface.Mint,.04f));for(int i=0;i<5;i++)P(f.Ovoid("Saw rivet",chest+up*.12f+x*(-1.2f+.6f*i)+cam*.07f,cam,.2f,.1f,ThreeDaxGold,Surface.Mint));
        foreach(float e in new[]{-1f,1f}){P(f.Limb("Saw handle",chest+x*(1.98f*e)-up*.2f,chest+x*(1.98f*e)+up*1.05f,.2f,ThreeDaxRust,Surface.Mint));P(f.Ovoid("Handle knob",chest+x*(1.98f*e)+up*1.12f,up,.32f,.28f,ThreeDaxGold,Surface.Mint));foreach(float z in new[]{.05f,.6f})P(ThreeSpun(f,"Handle ferrule",chest+x*(1.98f*e)+up*z,up,[(.1f,-.06f),(.17f,-.04f),(.17f,.04f),(.1f,.06f)],12,ThreeDaxGold,Surface.Mint));}
        // Venom runs along the teeth and drips off them the whole time.
        for(int i=0;i<9;i++){int k=i;float w=-1.6f+.4f*i;float belly=-.38f-.34f*MathF.Sin((w+1.86f)/3.72f*MathF.PI);var tooth=chest+x*w+up*belly;ThreeTube(f,"Venom drip",10,8,(u,t)=>{float q=(t*1.9f+k*.37f)%1f;var at=Way(t)+Lean(t)*(tooth-chest);return at-SZ*(.75f*q*q+.2f*(1-u)*-1*(1-q)*.5f+.16f*u);},(u,t)=>{float q=(t*1.9f+k*.37f)%1f;return (.03f+.085f*u)*MathF.Sin(MathF.PI*Math.Clamp(u,.03f,.92f))*Ease(t,.5f,.7f)*(1-Ease(q,.8f,1f))*(1-Ease(t,1.8f,2.1f))+.001f;},ThreeMatter(new("3c8a24"),ThreeDaxVenom,new("f0ffc8"),1,.6f,new(2,3),new(0,-2),.78f),.5f,2.12f,0,0);}
        // Each stroke throws a curl of dust the way the blade was going.
        for(int j=0;j<2;j++){float at=j==0?1.05f:1.42f;float way=j==0?1:-1;for(int i=0;i<7;i++){int k=i;var d=x*(way*(1.5f+.35f*(i%3)))+SZ*(1.6f+.5f*(i%4))+cam*(.3f*MathF.Sin(i*2f));Vector3 Fly(float g){g=Math.Max(0,g);return chest-SZ*.2f+d*g-SZ*(6.5f*g*g);}ThreeTube(f,"Saw curl",12,6,(u,t)=>Fly(t-at-.14f*(1-u))+up*(.09f*MathF.Sin(u*13+k)),(u,t)=>.02f+.055f*MathF.Sin(u*MathF.PI),ThreeMatter(new("a86a2c"),k%3==0?ThreeDaxVenom:ThreeDaxBone,Colors.White,1,.35f,new(2,4),new(0,-1),.82f),at,at+.72f,0,0);}HcBurst(c,HcWorld(m,.1f),at,j==0?3.4f:4.2f,1);}
        ThreeFlinch(c,m,1.42f);if(s.Miss)ThreeShrug(f,c,m,1.56f,2.36f);
        return .8f;
    }

    // ── Krax · the charcoal iron ─────────────────────────────────────────────
    float ThreeCoalIron(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];bool prey=!s.Off,low=s.Miss;var cam=HcCam(c);var road=ThreeRoad(c,m);road.Z=0;road=road.Normalized();var side=SZ.Cross(-road).Normalized();var foe=HcFoot(c,m);var chest=HcChest(c,m)+road*.2f;float run=6.2f;var start=foe+road*run;
        // Prints first: the last one to run has left a warm trail, and the iron only has to follow it.
        Vector3 Print(int i)=>foe+road*(run-.55f-.78f*i)+side*(i%2==0?.24f:-.24f)+SZ*.05f;
        if(prey)for(int i=0;i<7;i++){int k=i;var at=Print(i);var hub=f.Hub("Warm print",at);float lit=.12f+.05f*(6-i),hot=.92f+.075f*i;ThreeMove(hub,t=>at-SZ*(.2f*(1-Ease(t,lit,lit+.16f))+.3f*Ease(t,hot+.55f,hot+.95f)),_=>Basis.Identity);On(ThreeSlab(f,"Print sole",at-road*.12f,side,-road,[new(-.14f,-.3f),new(.14f,-.3f),new(.2f,.1f),new(.12f,.36f),new(-.12f,.36f),new(-.2f,.1f)],.09f,ThreeDaxRust,Surface.Mint,.03f,.35f),hub).Natural=true;On(ThreeSlab(f,"Print heel",at+road*.42f,side,-road,[new(-.12f,-.12f),new(.12f,-.12f),new(.13f,.1f),new(-.13f,.1f)],.09f,ThreeDaxGold,Surface.Mint,.03f,.35f),hub).Natural=true;Brief(f.Floor("Print heat",at,1.1f,ThreeDaxRust,Surface.Smoke,.7f),hot,.3f,.4f);}
        // Glide on the prints, then a leap from the last one.
        Vector3 Way(float t){float g=Ease(t,.86f,1.42f);var p=start-road*((run-1.5f)*g)+SZ*(.12f+3.1f*(1-Ease(t,.06f,.46f))+.05f*MathF.Sin(t*50)*Ease(t,.86f,.9f)*(1-g));if(t>1.42f){float q=Math.Clamp((t-1.42f)/.18f,0,1);p=p.Lerp(chest+road*.95f-SZ*.25f,q)+SZ*(.6f*4*q*(1-q));}return p+road*(.7f*Ease(t,1.66f,1.95f))-SZ*(4.6f*MathF.Pow(Ease(t,2.0f,2.8f),1.6f));}
        Basis Lean(float t)=>new Basis(side,-.55f*(1-Ease(t,.1f,.46f))-.2f*Ease(t,.8f,.88f)*(1-Ease(t,.94f,1.1f))-.75f*Ease(t,1.42f,1.54f)+.45f*Ease(t,1.62f,1.85f)-.5f*Ease(t,2.0f,2.7f));
        var iron=f.Hub("Coal iron",start);ThreeMove(iron,Way,Lean,t=>Ease(t,.03f,.24f));Piece P(Piece p){On(p,iron).Natural=true;return p;}var fw=-road;
        Vector2[] Boat(float k,float nose)=>[new(-1.05f*k,-.58f*k),new(.1f,-.6f*k),new(.72f*nose,-.36f*k),new(1.25f*nose,0),new(.72f*nose,.36f*k),new(.1f,.6f*k),new(-1.05f*k,.58f*k)];
        P(ThreeSlab(f,"Iron sole",start+SZ*.1f,fw,side,Boat(1.08f,1.08f),.2f,new Color("c9d2e6"),Surface.Mint,.05f));P(ThreeSlab(f,"Iron body",start+SZ*.5f,fw,side,Boat(.95f,.95f),.62f,ThreeDaxRust.Darkened(.12f),Surface.Mint,.08f));P(ThreeSlab(f,"Iron waist",start+SZ*.8f,fw,side,Boat(1.02f,1.0f),.1f,ThreeDaxGold,Surface.Mint,.03f));
        for(int i=0;i<5;i++)foreach(float e in new[]{-1f,1f})P(f.Ovoid("Coal eye",start+fw*(-.8f+.34f*i)+side*(.56f*e)+SZ*.48f,side,.24f,.14f,i%2==0?new Color("ffd05a"):new Color("ff8a2a"),Surface.Mint));
        var lid=f.Hub("Iron lid",start);var hinge=start-fw*.95f+SZ*.86f;ThreeMove(lid,t=>{var turn=Lean(t)*new Basis(side,low?.95f*Ease(t,1.5f,1.66f):0);return Way(t)+Lean(t)*(hinge-start)+turn*(start-hinge);},t=>Lean(t)*new Basis(side,low?.95f*Ease(t,1.5f,1.66f):0),t=>Ease(t,.03f,.24f));Piece L(Piece p){On(p,lid).Natural=true;return p;}
        L(ThreeSlab(f,"Lid plate",start+SZ*.93f,fw,side,Boat(.92f,.92f),.16f,ThreeDaxIndigo,Surface.Mint,.05f));foreach(float e in new[]{-.55f,.4f})L(f.Limb("Handle post",start+fw*e+SZ*.98f,start+fw*(e*.9f)+SZ*1.5f,.13f,ThreeDaxGold,Surface.Mint));L(ThreeSpun(f,"Iron grip",start+fw*-.72f+SZ*1.55f,fw,[(0,0),(.14f,.03f),(.19f,.3f),(.16f,.66f),(.2f,1.05f),(.13f,1.3f),(0,1.34f)],12,ThreeDaxBone,Surface.Mint));L(ThreeSpun(f,"Iron funnel",start+fw*.78f+SZ*1.0f,SZ,[(.1f,0),(.16f,0),(.13f,.26f),(.22f,.46f),(.15f,.46f),(.1f,.2f)],12,ThreeDaxGold,Surface.Mint));
        // Steam at the funnel while it works.
        for(int i=0;i<7;i++){int k=i;ThreePuff(f,"Iron steam",t=>{float q=(t*1.7f+k/7f)%1f;return Way(t)+Lean(t)*(fw*.78f+SZ*1.5f)+road*(1.2f*q)+SZ*(.9f*q)+side*(.2f*MathF.Sin(k*3+t*4)*q);},t=>{float q=(t*1.7f+k/7f)%1f;return (.05f+.22f*q)*(1-MathF.Pow(q,5))*Ease(t,.4f,.6f)*(1-Ease(t,1.7f,2.0f))+.001f;},k,ThreeReek(new("8a90b0"),new("dfe6f6"),Colors.White),.4f,2.02f);}
        // The blow. Coals fly on every foe, more on prey, and the open lid empties itself over prey that is nearly down.
        int coals=low?20:prey?13:6;for(int i=0;i<coals;i++){int k=i;float a=i*2.4f,v0=(low?5.4f:4.2f)+.5f*(i%4),out0=.9f+.3f*(i%4);var d=side*(MathF.Cos(a)*out0)+road*(MathF.Sin(a)*out0)+SZ*v0;float at=1.6f+(low?.012f*i:0);var coal=f.Hub("Live coal",chest);ThreeMove(coal,t=>{float g=Math.Max(0,t-at);return chest+d*g-SZ*(7.5f*g*g);},t=>new Basis(new Vector3(1,k%3,.5f).Normalized(),t*9+k),t=>t<at?.001f:1);On(f.Ovoid("Coal",chest,SZ,.26f+.05f*(i%3),.22f+.04f*(i%3),i%3==0?new Color("ffd05a"):i%3==1?new Color("ff7a2a"):new Color("5a2a3a"),Surface.Mint),coal).Natural=true;}
        for(int i=0;i<(low?14:prey?9:4);i++){int k=i;float a=i*2.4f;var d=(side*MathF.Cos(a)+road*(.7f*MathF.Sin(a))+SZ*(.5f+.3f*(i%3)))*(.7f+.06f*i);ThreePuff(f,"Iron fire",t=>{float g=Math.Max(0,t-1.6f);return chest+d*(1-MathF.Exp(-g*10))+SZ*(.8f*(1-MathF.Exp(-g*4))-6f*MathF.Pow(Math.Max(0,g-.3f),1.8f));},t=>(low?.46f:.38f)*(1-MathF.Exp(-Math.Max(0,t-1.6f)*16)),k*1.3f,ThreeFlare(k),1.6f,2.42f);}
        HcBurst(c,HcWorld(m),1.6f,low?6f:prey?5f:3.2f,3);Slivers(f,chest,road+SZ*.7f,2.2f,prey?14:7,ThreeDaxGold,1.61f,.14f);if(low){ThreeFlinch(c,m,1.76f,.09f);}
        return 1.2f;
    }

    // ── Sira · the hand pump ─────────────────────────────────────────────────
    float ThreeHandPump(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0],id=c.Who.Id;bool prey=!s.Off;var cam=HcCam(c);var road=ThreeRoad(c,m);road.Z=0;road=road.Normalized();var fw=-road;var side=SZ.Cross(fw).Normalized();var foe=HcFoot(c,m);var foot=foe+road*3.0f;var chest=HcChest(c,m)+road*.15f;var home=HcChest(c,id)+W(K9Dir(c))*.4f;
        Vector3 Sunk(float t)=>-SZ*(3.7f*(1-Ease(t,.02f,.42f))+3.9f*MathF.Pow(Ease(t,2.5f,2.98f),1.4f));var hub=f.Hub("Hand pump",foot);ThreeMove(hub,t=>foot+Sunk(t));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Pump foot",foot,SZ,[(0,0),(.9f,0),(.95f,.14f),(.55f,.26f),(.4f,.4f),(0,.4f)],20,ThreeDaxIndigo,Surface.Mint));P(ThreeSpun(f,"Pump barrel",foot,SZ,[(.34f,.3f),(.38f,.6f),(.4f,1.5f),(.52f,1.66f),(.54f,2.2f),(.44f,2.36f),(.3f,2.5f),(0,2.54f)],20,ThreeDaxTeal,Surface.Mint));foreach(var (z,r) in new[]{(.5f,.36f),(1.1f,.39f),(1.62f,.5f),(2.24f,.52f)})P(ThreeSpun(f,"Pump band",foot+SZ*z,SZ,[(r-.04f,-.07f),(r+.08f,-.05f),(r+.08f,.05f),(r-.04f,.07f)],20,ThreeDaxGold,Surface.Mint));
        // A curling spout toward the foe and a long lever at the back.
        var lip=foot+fw*1.05f+SZ*1.72f;P(f.Limb("Spout neck",foot+fw*.3f+SZ*1.9f,foot+fw*.8f+SZ*2.0f,.34f,ThreeDaxTeal,Surface.Mint));P(f.Limb("Spout bend",foot+fw*.78f+SZ*2.02f,lip,.32f,ThreeDaxTeal,Surface.Mint));P(ThreeSpun(f,"Spout lip",lip,(fw*.7f-SZ*.6f).Normalized(),[(.12f,-.08f),(.24f,-.06f),(.27f,.1f),(.14f,.1f)],14,ThreeDaxGold,Surface.Mint));
        var pin=foot+SZ*2.5f+road*.1f;float Stroke(float t){float a=.42f*MathF.Sin(MathF.Tau*(t-.6f)/.34f)*Ease(t,.58f,.62f)*(1-Ease(t,1.24f,1.28f));a+=.75f*Ease(t,1.3f,1.46f)-1.25f*Ease(t,1.52f,1.6f)+.5f*Ease(t,1.66f,1.8f);if(prey)a+=.6f*MathF.Sin(MathF.Tau*(t-1.84f)/.2f)*Ease(t,1.84f,1.86f)*(1-Ease(t,2.4f,2.44f));else a+=.6f*MathF.Sin(MathF.Tau*(t-1.9f)/.3f)*Ease(t,1.9f,1.92f)*(1-Ease(t,2.18f,2.2f));return a;}
        var lever=f.Hub("Pump lever",pin);ThreeMove(lever,t=>pin+Sunk(t),t=>new Basis(side,-Stroke(t)));Piece L(Piece p){On(p,lever).Natural=true;return p;}L(f.Limb("Lever arm",pin-road*-.35f*-1+SZ*.05f,pin+road*1.1f-SZ*.1f,.2f,ThreeDaxRust,Surface.Mint));L(f.Limb("Lever tail",pin+road*1.05f-SZ*.1f,pin+road*1.75f-SZ*.75f,.18f,ThreeDaxRust,Surface.Mint));L(f.Ovoid("Lever knob",pin+road*1.8f-SZ*.8f,SZ,.38f,.38f,ThreeDaxGold,Surface.Mint));P(f.Ovoid("Lever pin",pin,side,.42f,.5f,ThreeDaxGold,Surface.Mint));
        // Three dribbles while it is primed, then one solid slug of water.
        for(int i=0;i<3;i++){float at=.72f+.2f*i;ThreeTube(f,"Pump dribble",9,8,(u,t)=>{float g=Math.Max(0,t-at-.06f*(1-u));return lip+fw*(.9f*g)-SZ*(5.5f*g*g);},(u,t)=>.03f+.12f*MathF.Pow(u,1.4f)*(1-MathF.Pow(u,8)),ThreeMatter(new("1c5fa8"),ThreeDaxSea,Colors.White,.94f,.35f,new(2,3),new(0,-2),.78f),at,at+.62f,0,0);}
        ThreeTube(f,"Water slug",30,14,(u,t)=>{float h=Ease(t,1.5f,1.6f),l=Ease(t,1.68f,1.84f);float q=Mathf.Lerp(l,h,u);return lip.Lerp(chest,q)+SZ*(.4f*4*q*(1-q));},(u,t)=>(.14f+.24f*MathF.Pow(u,1.6f))*(1+.1f*MathF.Sin(u*20-t*40))*Ease(t,1.5f,1.54f)*(1-.5f*Ease(t,1.7f,1.84f)),ThreeMatter(new("1450a0"),ThreeDaxSea,Colors.White,.96f,.35f,new(5,9),new(0,-7),.74f),1.5f,1.84f,0,0);
        for(int i=0;i<16;i++){int k=i;float a=i*2.4f,v0=3.6f+.6f*(i%4),out0=1.3f+.3f*(i%3);var d=side*(MathF.Cos(a)*out0)+fw*(.8f*MathF.Sin(a)*out0)+SZ*v0;Vector3 Fly(float g){g=Math.Max(0,g);return chest+d*g-SZ*(8.5f*g*g);}ThreeTube(f,"Water spray",12,8,(u,t)=>Fly(t-1.6f-.13f*(1-u)),(u,t)=>.02f+.12f*MathF.Pow(u,1.4f)*(1-MathF.Pow(u,8)),ThreeMatter(new("1450a0"),ThreeDaxSea,Colors.White,.95f,.35f,new(2,4),new(0,-2),.76f),1.6f,2.36f,0,0);}
        HcBurst(c,HcWorld(m),1.6f,4.6f,2);Slivers(f,chest,fw+SZ*.6f,1.9f,11,ThreeDaxSea,1.61f,.13f);
        // Prey: three more strokes draw its pace up through the ground and out to the Pterrordax. Others: one stroke of the pump's own water.
        int pulls=prey?3:1;
        for(int i=0;i<pulls;i++){int k=i;float at=prey?1.88f+.2f*i:1.96f;if(prey){ThreeTube(f,"Drawn pace",30,9,(u,t)=>{float h=Ease(t,at,at+.18f),l=Ease(t,at+.14f,at+.32f);float q=Mathf.Lerp(l,h,u);return foe.Lerp(foot,q)+SZ*(.16f+.1f*MathF.Sin(q*14+k))+side*(.35f*MathF.Sin(q*8+k*2)*(1-q));},(u,t)=>.03f+.15f*MathF.Sin(MathF.PI*Math.Clamp(u,.02f,.98f)),ThreeMatter(new("2a5ad0"),new("9ae8ff"),Colors.White,.96f,.6f,new(3,7),new(0,-5),.76f),at,at+.32f,0,0);}
            ThreeTube(f,"Poured pace",44,9,(u,t)=>{float h=Ease(t,at+.14f,at+.36f),l=Ease(t,at+.3f,at+.5f);float q=Mathf.Lerp(l,h,u);return (foot+SZ*2.5f).Lerp(home,q)+SZ*(1.0f*4*q*(1-q))+side*(.12f*MathF.Sin(q*12+k));},(u,t)=>.025f+.19f*MathF.Pow(MathF.Abs(MathF.Sin(u*MathF.PI*4)),1.5f)*MathF.Sin(MathF.PI*Math.Clamp(u,.02f,.98f)),ThreeMatter(new("2a5ad0"),new("9ae8ff"),Colors.White,.96f,.6f,new(3,7),new(0,-5),.76f),at+.14f,at+.5f,0,0);}
        return 1.2f;
    }

    // ── Talon · the nutcracker ───────────────────────────────────────────────
    float ThreeNutcracker(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];bool prey=!s.Off;var cam=HcCam(c);var road=ThreeRoad(c,m);road.Z=0;road=road.Normalized();var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var chest=HcChest(c,m)+cam*.35f;float hand=MathF.Sign(road.Dot(x)+.001f);var reach=-x*hand;
        // Two jade levers on one gold hinge. It bites wherever something hard is put between them.
        var nutA=chest+x*(hand*1.9f)+SZ*1.0f;var bite=nutA-reach*1.15f;var hold=chest-reach*1.55f;
        Vector3 Way(float t)=>(bite-reach*(3.6f*(1-Ease(t,.08f,.5f)))+SZ*(1.0f*(1-Ease(t,.08f,.5f)))).Lerp(hold,Ease(t,1.44f,1.56f))-reach*(.5f*Ease(t,1.72f,1.95f))-SZ*(4.7f*MathF.Pow(Ease(t,2.16f,2.8f),1.5f));
        float Snap(float t,float at)=>MathF.Pow(Math.Clamp((t-at+.07f)/.07f,0,1),2)*(1-Ease(t,at+.05f,at+.14f));float Gape(float t)=>.62f*Ease(t,.2f,.5f)-(prey?.4f*Snap(t,1.1f)+.4f*Snap(t,1.34f):0)-.42f*MathF.Pow(Math.Clamp((t-1.54f)/.06f,0,1),2)+.3f*Ease(t,1.72f,1.95f)-.4f*Ease(t,2.1f,2.3f);
        foreach(float e in new[]{-1f,1f}){var o=bite;var arm=f.Hub("Cracker arm",o);ThreeMove(arm,Way,t=>new Basis(cam,.25f*(1-Ease(t,.08f,.5f))*hand)*new Basis(cam,-hand*e*Math.Max(.07f,Gape(t))),t=>Ease(t,.02f,.2f));Piece P(Piece p){On(p,arm).Natural=true;return p;}
            Vector3 L(float q)=>o+reach*(2.75f*q)+up*(e*(.16f+.34f*MathF.Sin(MathF.PI*Math.Clamp(q*1.05f,0,1))-.1f*q));On(ThreeTube(f,"Cracker lever",26,12,(u,t)=>L(u),(u,t)=>.17f*(1-.3f*u)*(1+.1f*MathF.Sin(u*40)*Ease(u,.62f,.7f)),ThreeMatter(new("0f5a48"),new("4fd0a0"),new("e4fff0"),1,.3f,new(3,9),new(0,.15f),.8f),0,3.1f,0,0),arm);P(f.Ovoid("Lever end",L(1),reach,.36f,.42f,ThreeDaxGold,Surface.Mint));foreach(float q in new[]{.2f,.62f})P(ThreeSpun(f,"Lever ring",L(q),reach,[(.13f,-.07f),(.24f,-.04f),(.24f,.04f),(.13f,.07f)],12,ThreeDaxGold,Surface.Mint));
            for(int i=0;i<4;i++)P(ThreeSlab(f,"Cracker tooth",L(.3f+.075f*i)-up*(e*.12f),reach,-up*e,[new(-.1f,0),new(.1f,0),new(0,.24f)],.3f,ThreeDaxBone,Surface.Mint,.02f));if(e>0){P(f.Ovoid("Hinge",o+cam*.12f,cam,.56f,.4f,ThreeDaxGold,Surface.Mint));P(f.Ovoid("Hinge pin",o+cam*.32f,cam,.24f,.16f,ThreeDaxRust,Surface.Mint));}}
        // Prey's two blessings are taken out of it as nuts and cracked one after the other.
        if(prey)for(int i=0;i<2;i++){int k=i;float crack=i==0?1.1f:1.34f;var o=chest;Vector3 Nut(float t){float q=Ease(t,.3f+.12f*k,.62f+.12f*k);var wait=nutA+SZ*(k==0?0:1.25f);var p=(HcCrown(c,m)+SZ*1.0f+x*(k==0?-.5f:.5f)).Lerp(wait,q)+SZ*(.5f*4*q*(1-q));if(k==1)p-=SZ*(1.25f*Ease(t,1.16f,1.26f));return p;}
            foreach(float e in new[]{-1f,1f}){var half=f.Hub("Nut half",o);ThreeMove(half,t=>{float g=Math.Max(0,t-crack);return Nut(Math.Min(t,crack))+up*(e*1.6f*g)+x*(e*.7f*g)+cam*(.8f*g)-SZ*(6.5f*g*g);},t=>new Basis(cam,e*7*Math.Max(0,t-crack))*new Basis(x,.4f),t=>Ease(t,.1f+.06f*k,.26f+.06f*k));On(ThreeSpun(f,"Nut shell",o,up*e,[(.38f,0),(.44f,.03f),(.41f,.2f),(.27f,.38f),(.08f,.5f),(0,.52f)],14,new Color("b0703a"),Surface.Mint),half).Natural=true;for(int j=0;j<5;j++){float a=j*MathF.Tau/5;var r=x*MathF.Cos(a)+cam*MathF.Sin(a);On(f.Limb("Shell ridge",o+r*.4f+up*(e*.08f),o+r*.12f+up*(e*.46f),.08f,new Color("7a4424"),Surface.Mint),half).Natural=true;}}
            ThreeEssence(f,c,"buff",.06f,crack+.36f,t=>{float g=Math.Max(0,t-crack);return Nut(Math.Min(t,crack))+cam*.55f+SZ*(1.5f*g-7f*g*g);},t=>.52f*Ease(t,.06f,.16f)*(1-Ease(t,crack+.24f,crack+.36f)));Slivers(f,nutA,up,1.4f,8,ThreeDaxGold,crack,.1f);Brief(f.Light("Nut crack",nutA+cam*.5f,1.5f,ThreeDaxBone,Surface.Starburst,.95f),crack,.14f);}
        HcBurst(c,HcWorld(m),1.6f,4.6f,2);Slivers(f,chest,SX+SZ*.5f,2f,13,new Color("4fd0a0"),1.61f,.13f);
        for(int i=0;i<10;i++){int k=i;float a=i*2.4f;var d=x*(MathF.Cos(a)*(1.3f+.2f*(i%3)))+up*(1.6f+1.2f*MathF.Sin(a))+cam*.4f;var chip=f.Hub("Jade chip",chest);ThreeMove(chip,t=>{float g=Math.Max(0,t-1.6f);return chest+d*g-SZ*(6.5f*g*g);},t=>new Basis(new Vector3(1,.4f,k).Normalized(),t*11),t=>t<1.6f?.001f:1);On(ThreeSlab(f,"Chip",chest,x,up,[new(-.14f,-.1f),new(.16f,-.06f),new(.02f,.2f)],.09f,k%2==0?new Color("4fd0a0"):ThreeDaxGold,Surface.Mint,.02f),chip).Natural=true;}
        return 1.2f;
    }

    // ── Arin · the canvas glider ─────────────────────────────────────────────
    float ThreeCanvasGlider(Casting c)
    {
        c.Beats(.5f,1.16f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0],id=c.Who.Id,ally=s.Pick>=0?s.Pick:id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var chest=HcChest(c,m)+SZ*.2f;var road=ThreeRoad(c,m);road.Z=0;road=road.Normalized();var origin=HcCrown(c,id)+SZ*1.7f+W(K9Dir(c))*.6f;var weak=HcFoot(c,ally);
        var fw=(chest-origin);fw.Z=0;fw=fw.Normalized();var side=SZ.Cross(fw).Normalized();var shelter=weak+fw*1.5f+SZ*1.1f;
        // Out along the lane, nose into the foe, up and over in a loop, and down before the one who needs it.
        Vector3 Way(float t){if(t<.9f)return origin+SZ*(.2f*MathF.Sin(t*5));if(t<1.6f){float q=MathF.Pow((t-.9f)/.7f,1.5f);return origin.Lerp(chest+road*.75f,q)+SZ*(1.5f*4*q*(1-q)*.55f);}if(t<2.2f){float q=Ease(t,1.6f,2.2f);return (chest+road*.75f).Lerp(shelter,q)+SZ*(2.3f*4*q*(1-q));}return shelter-SZ*(3.4f*MathF.Pow(Ease(t,2.5f,2.96f),1.5f));}
        Basis Lean(float t){float pitch=-.12f*Ease(t,.4f,.8f)+.3f*Ease(t,.9f,1.1f)*(1-Ease(t,1.45f,1.6f))-.0f;float loop=-MathF.Tau*Ease(t,1.62f,2.14f);float stand=-1.15f*Ease(t,2.06f,2.26f);return new Basis(side,-(pitch+loop*-1*0f)+loop+stand*-1)*new Basis(fw,.22f*MathF.Sin(t*4)*(1-Ease(t,.9f,1.1f)));}
        var hub=f.Hub("Canvas glider",origin);ThreeMove(hub,Way,Lean,t=>Ease(t,.03f,.3f));Piece P(Piece p){On(p,hub).Natural=true;return p;}float half=2.05f;Vector3 Rib(float w)=>origin+fw*(1.05f-1.15f*MathF.Abs(w))+side*(half*w);
        // Canvas in eight sewn gores, bellied up by the air between a gold frame.
        for(int g=0;g<8;g++){int k=g;float w0=-1+.25f*g,w1=w0+.25f;ThreeLoft(f,"Canvas gore",6,12,(u,v,t)=>{float w=Mathf.Lerp(w0,w1,u);float chord=1.75f-1.05f*MathF.Abs(w);float belly=.2f*MathF.Sin(v*MathF.PI)*MathF.Sin(u*MathF.PI)+.24f*MathF.Sin(v*MathF.PI*.9f)*(1-MathF.Abs(w)*.5f);var p=Rib(w)-fw*(chord*v)+SZ*(belly-.18f*MathF.Abs(w)+.05f*MathF.Sin(v*9-t*16+k)*v);float size=Ease(t,.03f,.3f);return Way(t)+Lean(t)*((p-origin)*size);},ThreeMatter((k%2==0?ThreeDaxBone:ThreeDaxGold).Darkened(.32f),k%2==0?ThreeDaxBone:ThreeDaxGold,Colors.White,1,.2f,new(4,6),Vector2.Zero,.9f),.03f,2.98f,0,0);}
        foreach(float e in new[]{-1f,1f}){P(f.Limb("Glider spar",origin+fw*1.08f,Rib(e),.13f,ThreeDaxRust,Surface.Mint));P(f.Limb("Glider wire",origin-SZ*.95f+side*(.5f*e),Rib(e*.72f),.035f,ThreeDaxGold,Surface.Mint));P(f.Limb("Trapeze leg",origin+SZ*.02f,origin-SZ*.95f+side*(.5f*e),.08f,ThreeDaxGold,Surface.Mint));P(f.Ovoid("Wing tip",Rib(e),side,.24f,.3f,ThreeDaxGold,Surface.Mint));}P(f.Limb("Trapeze bar",origin-SZ*.95f-side*.56f,origin-SZ*.95f+side*.56f,.1f,ThreeDaxRust,Surface.Mint));P(f.Limb("Glider keel",origin+fw*1.1f,origin-fw*1.0f+SZ*.08f,.12f,ThreeDaxRust,Surface.Mint));P(ThreeSpun(f,"Glider beak",origin+fw*1.0f,fw,[(.0f,-.1f),(.2f,-.05f),(.18f,.15f),(.09f,.5f),(0,.72f)],10,ThreeDaxGold,Surface.Mint));foreach(float e in new[]{-1f,1f})P(f.Ovoid("Glider eye",origin+fw*1.08f+side*(.16f*e)+SZ*.08f,side,.15f,.12f,ThreeDaxIndigo,Surface.Mint));
        for(int i=0;i<3;i++){int k=i;ThreeTube(f,"Slipstream",26,7,(u,t)=>{float tt=Math.Max(.9f,t-.3f*(1-u));return Way(tt)+Lean(tt)*(side*(half*(k-1)*.96f)-fw*.3f);},(u,t)=>.075f*u*(1-MathF.Pow(u,9))*Ease(t,.94f,1.1f)*(1-Ease(t,2.1f,2.3f))+.001f,ThreeMatter(ThreeDaxGold,ThreeDaxBone,Colors.White,.8f,.6f,new(2,10),new(0,-5),.74f),.92f,2.32f,0,0);}
        HcBurst(c,HcWorld(m,.1f),1.6f,4.6f,2);Slivers(f,chest,fw+SZ*.6f,2f,13,ThreeDaxGold,1.61f,.14f);
        Brief(f.Floor("Shelter set down",weak+SZ*.06f,2.8f,ThreeDaxGold,Surface.Wave,.85f),2.22f,.5f,.35f);
        return 1.16f;
    }

    // ── Yarro · the pickaxe ──────────────────────────────────────────────────
    float ThreePickaxe(Casting c)
    {
        c.Beats(.5f,1.14f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];bool prey=!s.Off;var cam=HcCam(c);var road=ThreeRoad(c,m);road.Z=0;road=road.Normalized();var side=SZ.Cross(-road).Normalized();var foe=HcFoot(c,m);var chest=HcChest(c,m);
        // The foe's own guard: a plate it holds toward the road.
        var stand=foe+road*1.15f;Vector3 PlateAt(float t)=>stand-SZ*(2.6f*(1-Ease(t,.16f,.5f)))-road*(prey?0:.55f*MathF.Pow(Math.Clamp((t-1.6f)/.06f,0,1),2)-.2f*Ease(t,1.7f,1.9f))+road*(prey?1.0f*Ease(t,1.74f,2.1f):0)-SZ*(3.2f*MathF.Pow(Ease(t,2.2f,2.8f),1.5f));Basis PlateTurn(float t)=>new Basis(side,prey?-1.35f*MathF.Pow(Ease(t,1.7f,2.1f),1.6f):.3f*Ease(t,1.6f,1.66f)-.5f*Ease(t,1.8f,2.2f));
        var plate=f.Hub("Guard plate",stand);ThreeMove(plate,PlateAt,PlateTurn);Piece G(Piece p){On(p,plate).Natural=true;return p;}G(ThreeSlab(f,"Guard face",stand+SZ*.95f,side,SZ,[new(-.62f,-.95f),new(.62f,-.95f),new(.74f,.3f),new(.6f,.9f),new(0,1.08f),new(-.6f,.9f),new(-.74f,.3f)],.16f,new Color("6f7fa8"),Surface.Mint,.06f));G(ThreeSlab(f,"Guard boss plate",stand+SZ*.95f+road*.12f,side,SZ,[new(0,-.6f),new(.36f,0),new(0,.62f),new(-.36f,0)],.12f,ThreeDaxGold,Surface.Mint,.04f));for(int i=0;i<6;i++){float a=i*MathF.Tau/6+.5f;G(f.Ovoid("Guard rivet",stand+SZ*(.95f+.72f*MathF.Sin(a))+side*(.52f*MathF.Cos(a))+road*.1f,road,.16f,.1f,ThreeDaxGold,Surface.Mint));}
        // The pick turns about the butt of its handle. Against prey the hands stand high, so the spike clears the plate and comes down behind it.
        var grip=prey?chest+road*2.35f+SZ*1.35f:chest+road*3.0f+SZ*.9f;float strike=prey?0:.12f;float Swing(float t)=>2.35f*Ease(t,.1f,.5f)+.3f*Ease(t,.9f,1.36f)-(2.65f-strike)*MathF.Pow(Math.Clamp((t-1.4f)/.2f,0,1),1.8f)+(prey?0:.4f*Ease(t,1.62f,1.8f));
        Vector3 Way(float t)=>grip+road*(1.4f*(1-Ease(t,.06f,.46f)))-SZ*(3.4f*(1-Ease(t,.04f,.46f))+7.6f*MathF.Pow(Ease(t,2.1f,2.9f),1.5f))+(prey?SZ*(.7f*Ease(t,1.84f,2.1f)):Vector3.Zero);Basis Lean(float t)=>new Basis(side,-Swing(t)-.5f*Ease(t,1.9f,2.3f)*(prey?1:0));var fw=-road;
        var pick=f.Hub("Pickaxe",grip);ThreeMove(pick,Way,Lean,t=>Ease(t,.04f,.2f));Piece P(Piece p){On(p,pick).Natural=true;return p;}var head=grip+fw*2.35f;
        P(ThreeSpun(f,"Pick handle",grip-fw*.35f,fw,[(0,0),(.2f,.03f),(.16f,.3f),(.12f,1.2f),(.13f,2.3f),(.19f,2.85f),(0,2.9f)],12,new Color("8a4a2c"),Surface.Mint));for(int i=0;i<4;i++)P(ThreeSpun(f,"Handle wrap",grip+fw*(-.1f+.24f*i),fw,[(.13f,-.07f),(.21f,-.03f),(.21f,.03f),(.13f,.07f)],12,i%2==0?ThreeDaxDusk:ThreeDaxIndigo,Surface.Mint));
        // One long spike curving back to the hands, one chisel end above.
        Vector3 Head(float q){float a=(q-.5f)*1.9f;return head+fw*(1.35f*(MathF.Cos(a)-1)+.05f)-SZ*(1.35f*MathF.Sin(a));}On(ThreeTube(f,"Pick head",34,10,(u,t)=>Head(u*1.06f-.02f),(u,t)=>.03f+.2f*MathF.Pow(MathF.Max(0,MathF.Sin(MathF.PI*Math.Clamp(.12f+.88f*u,0,1))),.8f),ThreeMatter(ThreeDaxIndigo,ThreeDaxDusk,new("efe0ff"),1,.4f,new(3,9),new(0,.2f),.82f),0,3.1f,0,0),pick);P(ThreeSpun(f,"Pick collar",head-fw*.22f,fw,[(.14f,-.05f),(.32f,0),(.34f,.3f),(.26f,.46f),(0,.5f)],12,ThreeDaxGold,Surface.Mint));P(ThreeSlab(f,"Pick chisel",Head(-.02f)+SZ*.12f,side,(Head(-.02f)-Head(.06f)).Normalized(),[new(-.12f,-.25f),new(.12f,-.25f),new(.24f,.22f),new(-.24f,.22f)],.12f,ThreeDaxDusk,Surface.Mint,.03f));foreach(float e in new[]{-1f,1f})P(f.Ovoid("Pick rune",head+side*(.24f*e),side,.24f,.16f,new Color("ff7ad8"),Surface.Mint));
        ThreeTube(f,"Swing shade",26,8,(u,t)=>{float tt=Math.Max(1.38f,t-.12f*(1-u));return Way(tt)+Lean(tt)*(Head(.98f)-grip);},(u,t)=>.13f*u*(1-MathF.Pow(u,9))*(1-Ease(t,1.62f,1.76f))+.001f,ThreeMatter(ThreeDaxIndigo,ThreeDaxDusk,new("ffc8f4"),.9f,.6f,new(2,7),new(0,-5),.78f),1.4f,1.78f,0,0);
        var hit=prey?chest+SZ*.35f-road*.1f:stand+SZ*1.3f;HcBurst(c,HcWorld(m,prey?.35f:0),1.6f,prey?5.4f:3.6f,3);Slivers(f,hit,prey?SZ-road*.4f:road+SZ*.5f,2.1f,13,prey?ThreeDaxDusk:ThreeDaxGold,1.61f,.14f);
        // Behind the guard the blow opens violet. On the guard it only knocks sparks and splinters loose.
        if(prey)for(int i=0;i<9;i++){int k=i;float a=i*MathF.Tau/9;var d=side*MathF.Cos(a)+SZ*(.8f+.6f*MathF.Sin(a))-road*.3f;Vector3 Fly(float g){g=Math.Max(0,g);return hit+d*(3.0f*g)-SZ*(7f*g*g);}ThreeTube(f,"Dark spill",12,8,(u,t)=>Fly(t-1.6f-.14f*(1-u)),(u,t)=>.02f+.14f*MathF.Pow(u,1.4f)*(1-MathF.Pow(u,8)),ThreeMatter(ThreeDaxIndigo,k%2==0?ThreeDaxDusk:new("ff7ad8"),new("f4e0ff"),.96f,.5f,new(2,4),new(0,-2),.78f),1.6f,2.3f,0,0);}
        else for(int i=0;i<8;i++){int k=i;float a=i*2.4f;var d=road*(1.4f+.3f*(i%3))+side*(1.4f*MathF.Cos(a))+SZ*(2.2f+.5f*(i%4));var chip=f.Hub("Guard chip",hit);ThreeMove(chip,t=>{float g=Math.Max(0,t-1.6f);return hit+d*g-SZ*(7f*g*g);},t=>new Basis(new Vector3(k,1,.5f).Normalized(),t*12),t=>t<1.6f?.001f:1);On(ThreeSlab(f,"Chip",hit,side,SZ,[new(-.13f,-.1f),new(.15f,-.05f),new(0,.18f)],.08f,k%2==0?new Color("6f7fa8"):ThreeDaxGold,Surface.Mint,.02f),chip).Natural=true;}
        return 1.14f;
    }
}
