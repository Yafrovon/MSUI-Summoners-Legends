using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Magnataur. Things a fairground or a smithy would own, built for a giant. In the five books a foe's skill lands once
// and then follows up: the first blow always gets in, and what stands before the ally is there for the second.
public partial class Valley
{
    static readonly Color ThreeTundraIron=new("56659a"),ThreeTundraIvory=new("fff1d0"),ThreeTundraRed=new("e8412f"),ThreeTundraGold=new("f6b93f"),ThreeTundraIce=new("bfeaff"),ThreeTundraBlue=new("3f86e0"),ThreeTundraWood=new("8a5230"),ThreeTundraTeal=new("2fd0c0"),ThreeTundraNight=new("3a2f72");
    const float ThreeFirstBlow=1.5f,ThreeNextBlow=1.84f;

    static void ThreeCastsMagnataur(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Magnataur:1:Tusk Drive"]=((v,c)=>v.ThreeClawHammer(c),.05f,CastMode.Stand);
        t["catalog:Magnataur:2:Lance Draw"]=((v,c)=>v.ThreeFightersCape(c),.03f,CastMode.Stand);
        t["catalog:Magnataur:2:Iron March"]=((v,c)=>v.ThreeCrampons(c),.05f,CastMode.Stand);
        t["book:Hroth"]=((v,c)=>v.ThreeHighStriker(c),.03f,CastMode.Stand);
        t["book:Ulfra"]=((v,c)=>v.ThreeWindscreen(c),.04f,CastMode.Stand);
        t["book:Branok"]=((v,c)=>v.ThreePinballBumper(c),.04f,CastMode.Stand);
        t["book:Aldis"]=((v,c)=>v.ThreeSnowGlobe(c),.04f,CastMode.Stand);
        t["book:Rogn"]=((v,c)=>v.ThreeSaloonDoors(c),.04f,CastMode.Stand);
    }

    // The way from the party to the foes, level with the ground.
    Vector3 ThreeOnward(Casting c){var d=W(K9Dir(c));d.Z=0;return d.Normalized();}
    // The skill's own hit: it comes over whatever stands in the way and lands on the ally from above.
    void ThreeOverBolt(Sculpt f,Casting c,int who,float at)
    {
        var a=HcChest(c,ThreeStudy!.Foes[0]);var b=HcCrown(c,who)-SZ*.25f;var arc=HcLob(a,b,1.9f);float Q(float t)=>MathF.Pow(Math.Clamp((t-at+.36f)/.36f,0,1),1.1f);
        var hub=f.Hub("Foe's first bolt",Vector3.Zero);ThreeMove(hub,t=>arc(Q(t)*.94f),t=>HcTurnTo(SX,arc(MathF.Min(1,Q(t)+.03f))-arc(MathF.Max(0,Q(t)-.03f))),t=>t<at-.36f||t>at+.02f?.001f:1);
        On(ThreeSpun(f,"First bolt iron",Vector3.Zero,SX,[(0,-1.0f),(.12f,-.9f),(.12f,-.1f),(.34f,-.16f),(.2f,.3f),(0,.8f)],7,new Color("8a4152"),Surface.Mint),hub).Natural=true;
        HcWake(f,"First bolt streak",arc,at-.36f,.36f,14,.4f,ThreeBad,new Color("8a3a46"));Brief(f.Light("First bolt lands",b+HcCam(c)*.4f,2.4f,ThreeBad,Surface.Starburst,.9f),at,.2f);Slivers(f,b,(a-b).Normalized()+SZ*.4f,1.5f,7,ThreeVoidLit,at,.12f);ThreeFlinch(c,who,at+.02f,.06f);
    }

    // ── Tusk Drive · the claw hammer ─────────────────────────────────────────
    float ThreeClawHammer(Casting c)
    {
        c.Beats(.34f,.5f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();float side=MathF.Sign(ThreeRoad(c,m).Dot(x));if(side==0)side=-1;var to=x*side;
        // Local frame: +X is the striking face, -X the two tusks of the claw, +Y runs up the handle.
        var hit=HcChest(c,m)+cam*.45f+to*.3f;float tall=2.2f;var grip=hit+to*.78f-SZ*tall;var set=new Basis(-to,SZ,(-to).Cross(SZ));bool pull=!s.Miss;
        float Raise(float t)=>1.45f*Ease(t,.2f,.52f)-1.45f*MathF.Pow(Math.Clamp((t-.56f)/.16f,0,1),1.9f)+.34f*Crest(Math.Clamp((t-.74f)/.2f,0,1))+(pull?.72f*Ease(t,1.0f,1.16f)-.4f*Ease(t,1.22f,1.4f):.5f*Ease(t,.8f,1.0f));
        float Flip(float t)=>pull?MathF.PI*Ease(t,.78f,.92f):0;Vector3 Way(float t)=>grip+to*(1.6f*(1-Ease(t,.06f,.5f))+.55f*Crest(Math.Clamp((t-.74f)/.24f,0,1))+.5f*Ease(t,1.2f,1.4f))-SZ*(4.6f*(1-Ease(t,.02f,.34f))+5.2f*MathF.Pow(Ease(t,1.36f,1.8f),1.5f));
        var hub=f.Hub("Claw hammer",Vector3.Zero);ThreeMove(hub,Way,t=>new Basis(cam,-side*Raise(t))*set*new Basis(SY,Flip(t)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Hickory handle",new(0,-.7f,0),SY,[(0,0),(.24f,.03f),(.27f,.22f),(.19f,.5f),(.15f,1.2f),(.17f,2.1f),(.2f,3.05f),(0,3.1f)],12,ThreeTundraWood,Surface.Mint));for(int i=0;i<5;i++)P(ThreeSpun(f,"Grip cord",new(0,-.42f+.19f*i,0),SY,[(.17f,-.09f),(.25f,0),(.17f,.09f)],11,i%2==0?ThreeTundraRed:ThreeTundraGold,Surface.Mint));
        P(ThreeSpun(f,"Hammer head",new(-.28f,tall,0),SX,[(0,0),(.3f,.02f),(.34f,.26f),(.33f,.44f),(.21f,.54f),(.21f,.7f),(.37f,.8f),(.39f,1.02f),(.33f,1.06f),(0,1.06f)],14,ThreeTundraIron,Surface.Mint));P(ThreeSpun(f,"Face ring",new(.6f,tall,0),SX,[(.36f,-.06f),(.43f,-.03f),(.43f,.03f),(.36f,.06f)],14,ThreeTundraGold,Surface.Mint));P(ThreeSpun(f,"Eye collar",new(0,tall-.34f,0),SY,[(.2f,-.08f),(.3f,0),(.2f,.08f)],12,ThreeTundraGold,Surface.Mint));
        // The claw is a pair of tusks bound into the back of the head.
        foreach(float e in new[]{-1f,1f}){Vector3 Tusk(float u)=>new(-.2f-.98f*u,tall+.1f-.52f*u*u,e*(.15f+.13f*u*(1-.5f*u)));for(int i=0;i<8;i++){float u=i/8f;P(f.Limb("Tusk claw",Tusk(u),Tusk(u+.15f),.27f*(1-.72f*u),i<2?ThreeTundraGold:ThreeTundraIvory,Surface.Mint));}P(f.Ovoid("Head rune",new(.06f,tall+.02f,e*.33f),SZ,.2f,.12f,ThreeTundraTeal,Surface.Mint,.8f));}
        ThreeStrand(f,"Hammer arc",7,(u,t)=>{float q=MathF.Max(0,t-.09f*u);return Way(q)+new Basis(cam,-side*Raise(q))*set*new Vector3(.75f,tall,0);},t=>.3f*Ease(t,.56f,.62f)*(1-Ease(t,.72f,.84f)),i=>i%2==0?ThreeTundraIvory:ThreeTundraGold,Surface.Wave,.56f,.86f);
        HcBurst(c,HcWorld(m),.72f,3.9f,3);Slivers(f,hit,to+SZ*.6f,1.9f,11,ThreeTundraGold,.73f,.13f);ThreeFlinch(c,m,.73f,.09f);
        if(!pull){ThreeShrug(f,c,m,1.02f,1.82f);return .5f;}
        // The blow lights up what holds the foe's guard together: four boards on one nail. The claw draws the nail and they drop.
        var wall=hit-to*.12f;Vector2[] spots=[new(-.4f,.34f),new(.4f,.3f),new(-.37f,-.36f),new(.4f,-.34f)];var up=SZ;
        for(int i=0;i<4;i++){int k=i;var q=spots[i];var at=wall+x*q.X+up*q.Y+cam*(.04f*i);var land=new Vector3(at.X,at.Y,HcFoot(c,m).Z-.35f)+x*(q.X*1.3f)+cam*(.5f+.1f*i);float go=1.12f+.03f*i;var fall=HcLob(at,land,.45f);var board=f.Hub("Guard board",at);ThreeMove(board,t=>fall(MathF.Pow(Math.Clamp((t-go)/.4f,0,1),1.25f))+cam*(.05f*MathF.Sin(t*60)*Ease(t,1.0f,1.02f)*(1-Ease(t,1.1f,1.12f))),t=>new Basis(cam,(k%2==0?1:-1)*(.1f+5.0f*MathF.Max(0,t-go))),t=>t>go+.41f?.001f:MathF.Max(.001f,Ease(t,.69f,.76f)));
            On(ThreeSlab(f,"Guard plank",at,x,up,ThreeBoxed(.75f,.63f),.14f,i%3==0?new Color("7f8fc4"):new Color("95a5d8"),Surface.Mint,.05f),board).Natural=true;foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Plank strap",at+up*(.22f*e)+cam*.09f,x,up,ThreeBoxed(.68f,.1f),.06f,ThreeTundraNight,Surface.Mint,.02f),board).Natural=true;}
        var nail=f.Hub("Drawn nail",Vector3.Zero);var drawn=hit+to*1.15f+SZ*.55f;var drop=HcLob(drawn,new Vector3(drawn.X,drawn.Y,HcFoot(c,m).Z-.3f)+to*.9f+cam*.5f,.8f);
        ThreeMove(nail,t=>t<1.18f?hit.Lerp(drawn,Ease(t,1.0f,1.16f))+cam*.12f:drop(MathF.Pow(Math.Clamp((t-1.18f)/.42f,0,1),1.1f))+cam*.12f,t=>new Basis(cam,-side*(.5f*Ease(t,1.0f,1.16f)+7*MathF.Max(0,t-1.18f))),t=>t<.72f||t>1.61f?.001f:1);
        On(ThreeSpun(f,"Long nail",Vector3.Zero,to,[(0,-1.15f),(.1f,-.85f),(.12f,-.02f),(.33f,.0f),(.33f,.12f),(.2f,.17f),(0,.18f)],9,ThreeTundraGold,Surface.Mint),nail).Natural=true;Brief(f.Light("Nail out",hit+cam*.5f,1.9f,ThreeTundraIvory,Surface.Starburst,.85f),1.12f,.16f);
        return .5f;
    }

    // ── Lance Draw · the bullfighter's cape ──────────────────────────────────
    float ThreeFightersCape(Casting c)
    {
        c.Beats(.44f,.78f,1.2f,2.6f);
        var f=DrillFloor(c,2.6f);var s=ThreeStudy!;var (mid,along,order)=ThreeRank(c,c.Marks);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var go=ThreeOnward(c);
        // It dips past the whole line, and the points of their lances stay in the cloth.
        var guard=ThreeRamFront(c,4.7f)+cam*.9f+SZ*2.85f;var off=-go*.65f+cam*.75f+SZ*3.0f;var a=HcFoot(c,order[0])-along*2.4f+off;var b=HcFoot(c,order[^1])+along*2.4f+off;var over=HcLob(guard,a,1.1f);var back=HcLob(b,guard,1.5f);float len=(b-a).Length();
        Vector3 Pole(float t){float q=Math.Clamp((t-.8f)/.4f,0,1);var p=t<.8f?over(Ease(t,.42f,.76f)):t<1.24f?a.Lerp(b,q)-SZ*(.35f*MathF.Sin(q*MathF.PI)):back(Ease(t,1.24f,1.62f));return p-SZ*(6.0f*(1-Ease(t,.02f,.36f))+6.4f*MathF.Pow(Ease(t,2.14f,2.56f),1.4f))+x*(.42f*MathF.Sin((t-1.62f)*17)*Ease(t,1.62f,1.7f)*(1-Ease(t,2.08f,2.2f)));}
        Vector3 Lie(float t)=>x.Lerp(along,Ease(t,.5f,.76f)*(1-Ease(t,1.24f,1.6f))).Normalized();
        Vector3 Cloth(float u,float v,float t){float q=t-.15f*MathF.Pow(v,1.3f);var d=Lie(t);var n=d.Cross(SZ);return Pole(q)+d*((u-.5f)*3.1f*(1+.16f*v))-SZ*(2.55f*v-.14f*v*MathF.Cos((u-.5f)*5))+n*((.2f*MathF.Sin(u*13+t*8)+.12f*MathF.Sin(u*5-t*11))*v);}
        ThreeLoft(f,"Scarlet cape",44,18,(u,v,t)=>Cloth(u,v,t),ThreeMatter(new("6e0a20"),new("f02a36"),new("ff8f6a"),1,.12f,new(5,2),Vector2.Zero,.92f),.02f,2.58f,0,0);
        ThreeLoft(f,"Gold hem",44,3,(u,v,t)=>Cloth(u,.9f+.1f*v,t)+cam*.04f,ThreeMatter(new("a86a10"),ThreeTundraGold,ThreeTundraIvory,1,.3f,new(14,1),Vector2.Zero,.7f),.02f,2.58f,0,0);foreach(float e in new[]{0f,1f})ThreeLoft(f,"Gold edge",3,20,(u,v,t)=>Cloth(e==0?u*.035f:1-u*.035f,v,t)+cam*.04f,ThreeMatter(new("a86a10"),ThreeTundraGold,ThreeTundraIvory,1,.3f,new(1,10),Vector2.Zero,.7f),.02f,2.58f,0,0);
        // Two tusks and a sun are stitched on the cloth and move with it.
        foreach(float e in new[]{-1f,1f})ThreeLoft(f,"Stitched tusk",5,18,(u,v,t)=>{float w=.052f*(1-.85f*v)*(u-.5f)*2;return Cloth(.5f+e*(.09f+.19f*MathF.Sin(v*2.5f)+w),.66f-.42f*v+.1f*MathF.Sin(v*MathF.PI)+w*.6f,t)+cam*.06f;},ThreeMatter(new("c89a3a"),ThreeTundraIvory,Colors.White,1,.25f,new(1,3),Vector2.Zero,.8f),.02f,2.58f,0,0);
        ThreeLoft(f,"Stitched sun",24,3,(u,v,t)=>{float q=u*MathF.Tau,r=v*(.075f+.022f*MathF.Cos(q*8));return Cloth(.5f+r*MathF.Cos(q),.34f+r*1.2f*MathF.Sin(q),t)+cam*.06f;},ThreeMatter(new("c8801a"),ThreeTundraGold,ThreeTundraIvory,1,.4f,new(8,1),Vector2.Zero,.6f),.02f,2.58f,0,0);
        for(int i=0;i<7;i++){float u=i/6f;var ball=f.Ovoid("Hem weight",Vector3.Zero,SZ,.28f,.3f,i%2==0?ThreeTundraGold:ThreeTundraIron,Surface.Mint);ball.Natural=true;ThreeMove(ball,t=>Cloth(u,1.03f,t));}
        var stick=f.Hub("Cape stick",Vector3.Zero);ThreeMove(stick,Pole,t=>{var d=Lie(t);return new Basis(d,d.Cross(SZ).Normalized()*-1,SZ);});On(f.Limb("Ash stick",new(-1.75f,0,.03f),new(1.75f,0,.03f),.17f,ThreeTundraWood,Surface.Mint),stick).Natural=true;foreach(float e in new[]{-1f,1f})On(f.Ovoid("Stick knob",new(1.8f*e,0,.03f),SX,.3f,.36f,ThreeTundraGold,Surface.Mint),stick).Natural=true;
        for(int i=0;i<order.Length;i++){int m=order[i],k=i;var chest=HcChest(c,m)+cam*.4f;float at=.8f+.4f*((HcFoot(c,m)+off-a).Dot(along)/len)+.07f;HcBurst(c,HcWorld(m),at,3.0f,1);Slivers(f,chest,along+SZ*.4f,1.7f,10,ThreeTundraGold,at,.13f);ThreeFlinch(c,m,at,.06f);
            if(s.Miss){ThreeShrug(f,c,m,1.4f,2.5f);continue;}
            // The foe's lance point is drawn into the folds and goes home with the cape.
            float u0=order.Length==1?.5f:.2f+.6f*i/(order.Length-1);var lance=f.Hub("Drawn lance",Vector3.Zero);ThreeMove(lance,t=>chest.Lerp(Cloth(u0,.72f,t)+cam*.16f,Ease(t,at,at+.13f)),t=>new Basis(cam,(k%2==0?.5f:-.45f)*Ease(t,at,at+.2f)+.12f*MathF.Sin(t*11+k)),t=>t<at?.001f:1);
            On(f.Limb("Lance shaft",x*-.95f,x*.5f,.13f,ThreeTundraWood,Surface.Mint),lance).Natural=true;On(ThreeSlab(f,"Lance point",x*.82f,x,SZ,[new(-.36f,-.08f),new(-.2f,-.24f),new(.5f,0),new(-.2f,.24f),new(-.36f,.08f)],.12f,ThreeTundraIce,Surface.Mint,.04f),lance).Natural=true;On(f.Ovoid("Lance collar",x*.44f,x,.24f,.2f,ThreeTundraNight,Surface.Mint),lance).Natural=true;
            }
        return .78f;
    }

    // ── Iron March · the crampons ────────────────────────────────────────────
    float ThreeCrampons(Casting c)
    {
        c.Beats(.44f,.8f,1.2f,2.6f);
        var f=DrillFloor(c,2.6f);var cam=HcCam(c);var go=ThreeOnward(c);var y=SZ.Cross(go);var (_,_,order)=ThreeRank(c,c.Marks);
        // One pair to an ally. They march on the spot, left then right, twice, and the second time they stay in.
        for(int n=0;n<order.Length;n++){var foot=HcFoot(c,order[n])+cam*.25f+go*.12f;float late=.03f*n;foreach(float e in new[]{-1f,1f}){float w=e,step=1.05f+late+(e>0?0:.13f),again=step+.36f;var home=foot+y*(.58f*e);var hub=f.Hub("Crampon",Vector3.Zero);
                float Lift(float t){float drop=t<step?3.9f*(1-Ease(t,.02f+late,.44f))+1.5f*(1-MathF.Pow(Math.Clamp((t-step+.13f)/.13f,0,1),2)):0;return drop+.75f*Crest(Math.Clamp((t-again+.24f)/.24f,0,1));}
                ThreeMove(hub,t=>home+SZ*(Lift(t)-.14f*Ease(t,step,step+.03f)-1.5f*MathF.Pow(Ease(t,2.08f,2.52f),1.4f)),t=>{float tip=1.25f*(1-Ease(t,.5f,.86f));return new Basis(go,y,SZ)*new Basis(SY,-tip+.4f*Crest(Math.Clamp((t-again+.24f)/.24f,0,1)))*new Basis(SX,w*3.1f*(1-Ease(t,.06f+late,.5f)));},_=>.92f);Piece P(Piece p){On(p,hub).Natural=true;return p;}
                P(ThreeSlab(f,"Toe plate",new(.42f,0,.42f),SX,SY,[new(-.34f,-.3f),new(.12f,-.38f),new(.44f,-.2f),new(.44f,.2f),new(.12f,.38f),new(-.34f,.3f)],.13f,ThreeTundraIron,Surface.Mint,.04f));P(ThreeSlab(f,"Heel plate",new(-.56f,0,.42f),SX,SY,ThreeOval(.72f,.6f,10),.13f,ThreeTundraIron,Surface.Mint,.04f));P(f.Limb("Link bar",new(-.3f,0,.43f),new(.2f,0,.43f),.15f,ThreeTundraGold,Surface.Mint));
                foreach(var q in new Vector2[]{new(.6f,.24f),new(.6f,-.24f),new(.16f,.3f),new(.16f,-.3f),new(-.72f,.2f),new(-.72f,-.2f)})P(ThreeSpun(f,"Ice point",new(q.X,q.Y,.4f),-SZ,[(.13f,-.04f),(.13f,.05f),(.07f,.3f),(0,.56f)],6,ThreeTundraIce,Surface.Mint));foreach(float q in new[]{-.16f,.16f})P(ThreeSpun(f,"Front point",new(.78f,q,.4f),new Vector3(1,0,-.35f).Normalized(),[(.1f,-.05f),(.08f,.1f),(0,.36f)],6,ThreeTundraIce,Surface.Mint));
                foreach(var (at,r) in new[]{(.36f,.4f),(-.56f,.36f)}){Vector3 Arch(float u)=>new(at,r*MathF.Cos(u*MathF.PI),.46f+.5f*MathF.Sin(u*MathF.PI));for(int i=0;i<6;i++)P(f.Limb("Boot strap",Arch(i/6f),Arch((i+1.1f)/6f),.13f,ThreeTundraRed,Surface.Mint));P(ThreeSlab(f,"Strap buckle",new(at,0,.98f),SX,SY,ThreeBoxed(.24f,.26f),.12f,ThreeTundraGold,Surface.Mint,.03f));}
                foreach(float at in new[]{step,again}){for(int i=0;i<5;i++){int k=i;float a=i*MathF.Tau/5+w;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var arc=HcLob(home+o*.45f,home+o*(1.05f+.12f*(i%2))-SZ*.15f,.6f+.12f*(i%3));var chip=f.Add("Ice chip",Shape.BevelBlock,Vector3.Zero,.22f,.16f,i%2==0?Colors.White:ThreeTundraIce,Surface.Mint);chip.Natural=true;ThreeMove(chip,t=>arc(Math.Clamp((t-at)/.36f,0,1)),t=>new Basis(o,(t-at)*13+k),t=>t<at||t>at+.37f?.001f:1);}Brief(f.Floor("Bitten in",home+SZ*.05f,1.7f,ThreeTundraIce,Surface.Fracture,.8f),at,.42f,.5f);}
            }
            HcBurst(c,HcWorld(order[n],-.55f),1.08f+late,2.0f,1);}
        return .8f;
    }

    // ── Hroth · the high striker ─────────────────────────────────────────────
    float ThreeHighStriker(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0],held=s.Pick;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var go=ThreeOnward(c);bool stop=!s.Off;
        // Every ally gets a sprung pad. The one that is struck drives the puck up to the bell.
        Vector3 Sunk(float t,float d)=>-SZ*((d+.4f)*(1-Ease(t,.03f,.46f))+(d+.8f)*MathF.Pow(Ease(t,2.62f,3.0f),1.4f));Vector3 Pad(int m)=>HcFoot(c,m)+go*1.75f+cam*.3f;float Shove(float t)=>stop?.38f*Crest(Math.Clamp((t-ThreeNextBlow)/.18f,0,1)):0;
        foreach(int m in c.Marks){int who=m;var foot=Pad(m);var hub=f.Hub("Strike pad",Vector3.Zero);ThreeMove(hub,t=>foot+Sunk(t,2.4f),_=>new Basis(go,SZ.Cross(go),SZ));Piece P(Piece p){On(p,hub).Natural=true;return p;}
            P(ThreeSlab(f,"Pad foot",new(0,0,.12f),SX,SY,ThreeBoxed(.9f,.8f),.24f,ThreeTundraNight,Surface.Mint,.06f));foreach(float e in new[]{-1f,1f})P(f.Limb("Pad stay",new(-.3f,.24f*e,.2f),new(-.16f,.16f*e,1.32f),.15f,ThreeTundraWood,Surface.Mint));for(int i=0;i<4;i++)P(ThreeSpun(f,"Pad spring",new(-.14f+.09f*i,0,1.32f),SX,[(.17f,-.04f),(.25f,0),(.17f,.04f)],12,ThreeTundraGold,Surface.Mint));
            var face=f.Hub("Pad face",Vector3.Zero);ThreeMove(face,t=>foot+Sunk(t,2.4f)-go*(who==held?Shove(t):0),_=>new Basis(go,SZ.Cross(go),SZ));On(ThreeSpun(f,"Leather pad",new(.22f,0,1.32f),SX,[(0,0),(.56f,.02f),(.62f,.12f),(.56f,.24f),(.3f,.32f),(0,.34f)],18,ThreeTundraRed,Surface.Mint),face).Natural=true;On(ThreeSpun(f,"Pad bull",new(.52f,0,1.32f),SX,[(.0f,0),(.2f,.02f),(.16f,.08f),(0,.1f)],12,ThreeTundraGold,Surface.Mint),face).Natural=true;}
        var tower=HcFoot(c,held)+go*2.1f-cam*1.35f;float tall=4.3f;Vector3 Stand(float t)=>tower+Sunk(t,5.2f)+x*(.05f*MathF.Sin(t*60)*(stop?MathF.Exp(-MathF.Max(0,t-2.02f)*7)*Ease(t,2.0f,2.02f):0));var set=new Basis(x,cam,SZ);var body=f.Hub("High striker",Vector3.Zero);ThreeMove(body,Stand,_=>new Basis(x,-cam,SZ));Piece T(Piece p){On(p,body).Natural=true;return p;}
        // Local frame: X to the right, -Y toward us, Z up.
        T(ThreeSlab(f,"Striker base",new(0,0,.16f),SX,SY,ThreeBoxed(1.7f,1.0f),.32f,ThreeTundraNight,Surface.Mint,.08f));T(ThreeSlab(f,"Striker board",new(0,.06f,2.2f),SX,SZ,[new(-.5f,-2.0f),new(.5f,-2.0f),new(.4f,1.9f),new(-.4f,1.9f)],.2f,new Color("c9302c"),Surface.Mint,.05f));foreach(float e in new[]{-1f,1f}){T(f.Limb("Striker rail",new(.2f*e,-.1f,.3f),new(.2f*e,-.1f,tall-.35f),.1f,ThreeTundraGold,Surface.Mint));T(f.Limb("Striker stay",new(.75f*e,.1f,.3f),new(.42f*e,.08f,1.7f),.14f,ThreeTundraWood,Surface.Mint));}
        for(int i=0;i<3;i++){int k=i;float z=1.25f+.95f*i;T(ThreeSlab(f,"Score plate",new(0,-.07f,z),SX,SZ,[new(-.44f,-.12f),new(.44f,-.12f),new(.52f,0),new(.44f,.12f),new(-.44f,.12f),new(-.52f,0)],.07f,ThreeTundraIvory,Surface.Mint,.02f));foreach(float e in new[]{-1f,1f})T(f.Ovoid("Score lamp",new(.4f*e,-.17f,z),SY,.2f,.16f,new Color("7a3a1a"),Surface.Mint));if(stop)foreach(float e in new[]{-1f,1f}){var lit=f.Ovoid("Lit lamp",Vector3.Zero,SY,.29f,.24f,new Color("fff0a0"),Surface.Mint,1);lit.Natural=true;float on=ThreeNextBlow+.03f+.05f*k;ThreeMove(lit,t=>Stand(t)+x*(.4f*e)+cam*.2f+SZ*z,null,t=>t<on||t>2.96f?.001f:1);}}
        T(f.Limb("Bell arm",new(0,.05f,tall-.4f),new(0,.05f,tall+.62f),.16f,ThreeTundraWood,Surface.Mint));var bell=f.Hub("Striker bell",Vector3.Zero);ThreeMove(bell,t=>Stand(t)+SZ*(tall+.5f)+cam*.16f,t=>new Basis(cam,stop?.5f*MathF.Sin((t-2.0f)*26)*MathF.Exp(-MathF.Max(0,t-2.0f)*4.5f)*Ease(t,1.99f,2.0f):0));On(ThreeSpun(f,"Bell bronze",Vector3.Zero,-SZ,[(0,-.06f),(.16f,0),(.34f,.12f),(.42f,.42f),(.6f,.62f),(.54f,.68f),(.38f,.5f),(0,.3f)],18,ThreeTundraGold,Surface.Mint),bell).Natural=true;On(f.Ovoid("Bell clapper",-SZ*.6f,SZ,.22f,.24f,ThreeTundraIron,Surface.Mint),bell).Natural=true;
        // The puck: a hot iron slug on the rails.
        float Rise(float t)=>stop?(t<ThreeNextBlow+.02f?0:t<2.02f?1-MathF.Pow(1-(t-ThreeNextBlow-.02f)/.16f,1.6f):1-MathF.Pow(Math.Clamp((t-2.02f)/.34f,0,1),2)):0;var puck=f.Hub("Striker puck",Vector3.Zero);ThreeMove(puck,t=>Stand(t)+cam*.24f+SZ*(.52f+(tall-.85f)*Rise(t)),_=>new Basis(x,-cam,SZ));On(ThreeSpun(f,"Hot puck",Vector3.Zero,SY,[(0,-.12f),(.3f,-.12f),(.36f,-.04f),(.36f,.04f),(.3f,.12f),(0,.12f)],16,new Color("ff7a2a"),Surface.Mint,.5f),puck).Natural=true;On(ThreeSpun(f,"Puck heart",new(0,-.13f,0),-SY,[(.0f,0),(.18f,.01f),(.12f,.05f),(0,.06f)],12,new Color("fff0a0"),Surface.Mint,.9f),puck).Natural=true;
        ThreeOverBolt(f,c,held,ThreeFirstBlow);var ring=Pad(held)+go*.62f+SZ*1.32f;var top=tower+SZ*(tall+.2f)+cam*.3f;
        // A mallet as tall as the striker waits against it.
        var lean=tower+x*1.2f+cam*.3f;var strike=HcCrown(c,foe)+cam*.35f+SZ*.15f;Vector3 Head(float t){var rest=lean+SZ*2.35f;var above=strike+SZ*2.0f-go*1.5f;var p=rest.Lerp(above,Ease(t,2.06f,2.32f))+SZ*(1.4f*Crest(Math.Clamp((t-2.06f)/.26f,0,1)));return p.Lerp(strike,MathF.Pow(Math.Clamp((t-2.32f)/.14f,0,1),1.8f));}
        float sideOn=MathF.Sign(go.Dot(x));if(sideOn==0)sideOn=1;float Tilt(float t)=>stop?.14f-(.6f*Ease(t,2.06f,2.3f)*-1)-(2.2f*MathF.Pow(Math.Clamp((t-2.32f)/.14f,0,1),1.6f))+.35f*Ease(t,2.48f,2.62f):.14f;var mallet=f.Hub("Fair mallet",Vector3.Zero);ThreeMove(mallet,t=>(stop?Head(t):lean+SZ*2.35f)+Sunk(t,5.2f)-(stop?SZ*(1.6f*Ease(t,2.62f,3.0f)):Vector3.Zero),t=>new Basis(cam,sideOn*Tilt(t))*new Basis(x,-cam,SZ));Piece M(Piece p){On(p,mallet).Natural=true;return p;}
        M(ThreeSpun(f,"Mallet head",new(-.62f,0,0),SX,[(0,0),(.4f,.02f),(.46f,.14f),(.42f,.3f),(.42f,.94f),(.46f,1.1f),(.4f,1.22f),(0,1.24f)],16,new Color("b5713f"),Surface.Mint));foreach(float e in new[]{-1f,1f})M(ThreeSpun(f,"Mallet band",new(.4f*e,0,0),SX,[(.42f,-.08f),(.5f,-.05f),(.5f,.05f),(.42f,.08f)],16,ThreeTundraGold,Surface.Mint));M(f.Limb("Mallet shaft",new(0,0,.3f),new(0,0,-2.3f),.2f,ThreeTundraWood,Surface.Mint));for(int i=0;i<4;i++)M(ThreeSpun(f,"Mallet grip",new(0,0,-1.65f-.17f*i),SZ,[(.1f,-.08f),(.17f,0),(.1f,.08f)],10,ThreeTundraRed,Surface.Mint));
        // A slack rope of fire-red cord ties the struck pad to the tower. It snaps taut as the pad goes in.
        ThreeTube(f,"Striker cord",26,7,(u,t)=>{var a=Pad(held)+go*(.1f-Shove(t))+SZ*.6f;var b=tower+cam*.35f+SZ*.45f;return a.Lerp(b,u)-SZ*(.42f*4*u*(1-u)*(1-(stop?Ease(t,ThreeNextBlow,ThreeNextBlow+.05f):0)))+Sunk(t,2.6f);},(_,_)=>.085f,ThreeMatter(new("8f1f2a"),ThreeTundraRed,ThreeTundraGold,1,.2f,new(2,18),Vector2.Zero,.62f),.05f,3.04f,0,0);
        if(!stop)return 1.2f;
        ThreeFoeBolt(f,c,ring,ThreeNextBlow);for(int i=0;i<9;i++){int k=i;HcWake(f,"Puck fire",u=>tower+cam*.2f+x*(.1f*(k%3-1))+SZ*(.5f+(tall-.85f)*u),ThreeNextBlow+.02f+.012f*i,.16f,7,.26f,new Color("ffb640"),new Color("ff5a1e"));if(i==1)break;}
        Brief(f.Light("Bell struck",top,3.4f,new Color("ffd24a"),Surface.Starburst,1),2.0f,.26f);Slivers(f,top,SZ,2.0f,13,ThreeTundraGold,2.0f,.14f);
        // What the bell pays: a flame drops from it to Hroth and mends it.
        var pay=HcLob(top,HcCrown(c,id)-SZ*.4f,.7f);ThreeEssence(f,c,"heal",2.02f,2.34f,t=>pay(Ease(t,2.06f,2.32f)),t=>.8f*Ease(t,2.02f,2.1f)*(1-.5f*Ease(t,2.28f,2.33f)));
        ThreeStrand(f,"Mallet arc",7,(u,t)=>Head(MathF.Max(2.06f,t-.08f*u)),t=>.34f*Ease(t,2.28f,2.34f)*(1-Ease(t,2.46f,2.58f)),i=>i%2==0?new Color("ffd24a"):new Color("ff6a1e"),Surface.Wave,2.2f,2.6f);HcBurst(c,HcWorld(foe),2.46f,4.3f,3);Slivers(f,strike,SZ,2.1f,13,new Color("ffb640"),2.47f,.14f);ThreeFlinch(c,foe,2.47f,.1f);
        return 1.2f;
    }

    // ── Ulfra · the windscreen and its wiper ─────────────────────────────────
    float ThreeWindscreen(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int held=s.Pick;var cam=HcCam(c);var go=ThreeOnward(c);var face=(go*.55f+cam).Normalized();var x=SZ.Cross(face).Normalized();bool stop=!s.Off;string[] ills=["burn","poison","slow","brand"];int n=0;
        foreach(int m in c.Marks.OrderBy(m=>m==held?0:1)){int who=m;bool mine=m==held&&stop;var foot=HcFoot(c,m)+face*1.5f;float wide=1.12f,high=1.9f,low=.45f;
            Vector3 Rock(float t)=>mine?-go*(.22f*Crest(Math.Clamp((t-ThreeNextBlow)/.2f,0,1))):Vector3.Zero;Vector3 Sunk(float t)=>-SZ*(3.4f*(1-Ease(t,.03f+.04f*n,.46f+.04f*n))+3.8f*MathF.Pow(Ease(t,2.6f,3.0f),1.4f));
            // u runs across, v up. The pane is curved about the ally and a little narrower at the top.
            Vector3 Pane(float u,float v){float a=(u-.5f)*2;return x*(a*wide*(1-.16f*v))-face*(.34f*a*a+.35f*v)+SZ*(low+(high-low)*v+.12f*(1-a*a)*v);}
            ThreeLoft(f,"Screen glass",20,10,(u,v,t)=>foot+Sunk(t)+Rock(t)+Pane(u,v),ThreeMatter(new("3a8fd0"),new("9fe4ff"),Colors.White,.34f,.3f,new(2,3),Vector2.Zero,.8f),.03f,3.04f,0,0);
            var frame=f.Hub("Screen frame",Vector3.Zero);ThreeMove(frame,t=>foot+Sunk(t)+Rock(t));Piece P(Piece p){On(p,frame).Natural=true;return p;}for(int i=0;i<10;i++){P(f.Limb("Frame sill",Pane(i/10f,0),Pane((i+1.05f)/10,0),.2f,ThreeTundraIron,Surface.Mint));P(f.Limb("Frame head",Pane(i/10f,1),Pane((i+1.05f)/10,1),.15f,ThreeTundraIron,Surface.Mint));}foreach(float e in new[]{0f,1f}){P(f.Limb("Frame side",Pane(e,0),Pane(e,1),.17f,ThreeTundraIron,Surface.Mint));P(f.Limb("Frame leg",Pane(e,0),Pane(e,0)-SZ*.7f,.2f,ThreeTundraIvory,Surface.Mint));P(f.Ovoid("Frame corner",Pane(e,1),SZ,.27f,.27f,ThreeTundraGold,Surface.Mint));}P(ThreeSpun(f,"Wiper motor",Pane(.5f,0)+face*.05f,face,[(0,0),(.26f,.02f),(.26f,.16f),(.14f,.24f),(0,.25f)],14,ThreeTundraGold,Surface.Mint));
            float Arm(float t){float w=1.12f;float a=-w+2*w*Ease(t,1.06f,1.32f);if(mine){a-=2*w*Ease(t,1.96f,2.08f);a+=2*w*Ease(t,2.08f,2.2f);a-=2*w*Ease(t,2.2f,2.32f);a+=2*w*Ease(t,2.32f,2.46f);}return a;}
            var axle=Pane(.5f,0)+face*.24f;float reach=1.32f;var arm=f.Hub("Wiper arm",Vector3.Zero);ThreeMove(arm,t=>foot+Sunk(t)+Rock(t)+axle,t=>new Basis(x,-face,SZ)*new Basis(SY,Arm(t)));Piece A(Piece p){On(p,arm).Natural=true;return p;}A(f.Limb("Wiper bar",new(0,0,0),new(0,.02f,.85f),.12f,ThreeTundraGold,Surface.Mint));A(f.Limb("Wiper blade",new(0,.06f,.28f),new(0,.2f,reach),.13f,ThreeTundraNight,Surface.Mint));A(f.Limb("Blade back",new(0,-.02f,.32f),new(0,.1f,reach-.05f),.07f,ThreeTundraIvory,Surface.Mint));
            // Grime on the glass. The blade takes each spot as it reaches it and throws the lot off the end of the sweep.
            void Spot(int k,float a0,float r,float born,float from,float till,Color tone,float size){int kk=k;ThreePuff(f,"Grime",t=>{float a=a0;if(t>from)a=MathF.Max(a0,Arm(MathF.Min(t,till)));var p=axle+x*(MathF.Sin(a)*r)+SZ*(MathF.Cos(a)*r)-face*(.1f+.18f*r);float h=MathF.Max(0,t-till);return foot+Sunk(t)+p+x*(2.7f*h)+SZ*(1.1f*h-6.5f*h*h);},t=>size*Ease(t,born,born+.06f)*(1-Ease(t,till+.34f,till+.42f))+.001f,kk*1.7f+who,ThreeReek(tone.Darkened(.45f),tone,tone.Lightened(.25f)),born,till+.43f);}
            var mud=n%2==0?new Color("8a5a2a"):new Color("6f8a2e");for(int i=0;i<5;i++)Spot(i,-.8f+.38f*i,.62f+.3f*((i*2)%3),.62f+.05f*i,1.06f,1.31f,mud,.17f+.04f*(i%2));string ill=ills[n%4];ThreeLifted(f,c,m,ill,1.24f,m==held?-.95f:0);
            if(m==held){if(stop){for(int i=0;i<6;i++)Spot(i+9,-.75f+.3f*i,.55f+.26f*((i*2)%4),ThreeNextBlow,2.08f,2.19f,new Color("8a3a5a"),.2f+.04f*(i%3));ThreeLifted(f,c,m,"brand",2.14f,.95f);ThreeLifted(f,c,m,"slow",2.4f,0);Brief(f.Light("Clear glass",foot+Pane(.5f,.6f)+face*.4f,2.4f,ThreeTundraIce,Surface.Starburst,.9f),2.46f,.24f);}
}
            if(mine)ThreeFoeBolt(f,c,foot+Pane(.5f,.6f)+go*.3f,ThreeNextBlow);n++;}
        ThreeOverBolt(f,c,held,ThreeFirstBlow);return 1.2f;
    }

    // ── Branok · the pinball bumper ──────────────────────────────────────────
    float ThreePinballBumper(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int held=s.Pick;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var go=ThreeOnward(c);bool stop=!s.Off;const float B=.74f;Vector3 At(int m)=>HcFoot(c,m)+go*1.5f+cam*.35f;
        for(int n=0;n<c.Marks.Length;n++){int m=c.Marks[n];bool mine=m==held&&stop;var foot=At(m);float late=.05f*n;float Hit(float t)=>mine?Crest(Math.Clamp((t-ThreeNextBlow)/.13f,0,1))+.5f*Crest(Math.Clamp((t-ThreeNextBlow-.16f)/.12f,0,1)):0;Vector3 Sunk(float t)=>-SZ*(2.6f*(1-Ease(t,.03f+late,.42f+late))+2.9f*MathF.Pow(Ease(t,2.6f,3.0f),1.4f));
            var hub=f.Hub("Bumper",Vector3.Zero);ThreeMove(hub,t=>foot+Sunk(t)+SZ*(.22f*Crest(Math.Clamp((t-.42f-late)/.18f,0,1))),null,_=>B);Piece P(Piece p){On(p,hub).Natural=true;return p;}
            P(ThreeSpun(f,"Bumper foot",Vector3.Zero,SZ,[(0,0),(.86f,.01f),(.9f,.12f),(.7f,.24f),(.5f,.3f),(.46f,1.16f),(0,1.16f)],20,ThreeTundraTeal,Surface.Mint));for(int i=0;i<8;i++){float a=i*MathF.Tau/8;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(ThreeSlab(f,"Skirt flash",o*.52f+SZ*.7f,SZ.Cross(o),SZ,[new(-.12f,-.36f),new(.12f,-.36f),new(.05f,.36f),new(-.05f,.36f)],.06f,i%2==0?ThreeTundraIvory:ThreeTundraRed,Surface.Mint,.02f));}
            P(ThreeSpun(f,"Rubber band",SZ*.98f,SZ,[(.5f,-.17f),(.78f,-.15f),(.86f,0),(.78f,.15f),(.5f,.17f)],20,ThreeTundraIvory,Surface.Mint));P(ThreeSpun(f,"Bumper cap",SZ*1.24f,SZ,[(0,-.05f),(.94f,-.04f),(.98f,.05f),(.86f,.18f),(.5f,.34f),(0,.4f)],22,ThreeTundraRed,Surface.Mint));P(ThreeSpun(f,"Cap rim",SZ*1.25f,SZ,[(.92f,-.08f),(1.05f,-.05f),(1.05f,.05f),(.92f,.08f)],22,ThreeTundraGold,Surface.Mint));
            var star=Enumerable.Range(0,10).Select(i=>{float a=i*MathF.PI/5+MathF.PI*.5f,r=i%2==0?.5f:.21f;return new Vector2(MathF.Cos(a)*r,MathF.Sin(a)*r);}).ToArray();P(ThreeSlab(f,"Cap star",SZ*1.61f,x,(cam*-.3f+SZ.Cross(x)).Normalized(),star,.12f,ThreeTundraIvory,Surface.Mint,.03f));
            // The iron kicker ring drops onto whatever touches the rubber.
            var ring=f.Hub("Kicker ring",Vector3.Zero);ThreeMove(ring,t=>foot+Sunk(t)-SZ*(.42f*Hit(t)),null,_=>B);foreach(float e in new[]{0f,1f,2f}){float a=e*MathF.Tau/3+.4f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);On(f.Limb("Kicker rod",o*.62f+SZ*.6f,o*.62f+SZ*1.3f,.09f,ThreeTundraIron,Surface.Mint),ring).Natural=true;}On(ThreeSpun(f,"Kicker",SZ*1.17f,SZ,[(.62f,-.05f),(1.12f,-.05f),(1.2f,.0f),(1.12f,.06f),(.62f,.05f)],24,ThreeTundraIron,Surface.Mint),ring).Natural=true;
            for(int i=0;i<10;i++){int k=i;float a=i*MathF.Tau/10;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(f.Ovoid("Cap bulb",o*.8f+SZ*1.46f,SZ,.17f,.17f,new Color("a8742a"),Surface.Mint));if(mine){var lit=f.Ovoid("Lit bulb",Vector3.Zero,SZ,.25f,.25f,new Color("fff3a8"),Surface.Mint,1);lit.Natural=true;ThreeMove(lit,t=>foot+Sunk(t)+(o*.82f+SZ*1.48f)*B,null,t=>t<ThreeNextBlow||t>2.96f||MathF.Sin((t-ThreeNextBlow)*26+k*MathF.PI)<-.2f&&t<2.5f?.001f:1);}}
            }
        ThreeOverBolt(f,c,held,ThreeFirstBlow);if(!stop)return 1.2f;
        var hit=At(held)+(go*.86f+SZ*.98f)*B;ThreeFoeBolt(f,c,hit+go*.3f,ThreeNextBlow);Slivers(f,hit,go+SZ*.5f,2.0f,12,new Color("fff3a8"),ThreeNextBlow,.14f);
        // The bolt is batted up and away, end over end.
        var gone=HcLob(hit,hit+go*2.6f+x*.4f-SZ*(hit.Z-HcFoot(c,held).Z+.4f),2.6f);var stray=f.Hub("Batted bolt",Vector3.Zero);ThreeMove(stray,t=>gone(Math.Clamp((t-ThreeNextBlow)/.72f,0,1)),t=>new Basis(cam,-(t-ThreeNextBlow)*17),t=>t<ThreeNextBlow+.01f||t>ThreeNextBlow+.73f?.001f:1);On(ThreeSpun(f,"Batted iron",Vector3.Zero,-go,[(0,-1.0f),(.12f,-.9f),(.12f,-.1f),(.34f,-.16f),(.2f,.3f),(0,.8f)],7,new Color("8a4152"),Surface.Mint),stray).Natural=true;
        // Its push goes the other way: three hoops of wind roll off the rubber and through the ally.
        var root=HcFoot(c,held);for(int i=0;i<3;i++){int k=i;float at0=ThreeNextBlow+.05f+.1f*i;ThreeLoft(f,"Wind hoop",36,7,(u,v,t)=>{float q=Math.Clamp((t-at0)/.42f,0,1);float a=u*MathF.Tau,b=v*MathF.Tau;float R=.62f+.75f*MathF.Sin(q*2.2f),r=.13f*(1-MathF.Pow(q,3))*Ease(q,0,.15f)+.002f;var o=SZ.Cross(go)*MathF.Cos(a)+SZ*MathF.Sin(a);var centre=(hit-go*.4f).Lerp(root-go*1.5f+SZ*1.1f,q);return centre+o*(R+r*MathF.Cos(b))+go*(r*MathF.Sin(b)+.1f*MathF.Sin(a*4+t*13));},ThreeMatter(new("1fae9a"),new("a8ffe4"),Colors.White,.9f,.5f,new(12,2),new(3,0),.7f),at0,at0+.43f,0,0);}
        Brief(f.Floor("Pushed on",root+SZ*.06f,3f,ThreeTundraTeal,Surface.Wave,.85f),2.26f,.45f,.3f);
        return 1.2f;
    }

    // ── Aldis · the snow globe ───────────────────────────────────────────────
    float ThreeSnowGlobe(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int held=s.Pick;var cam=HcCam(c);var go=ThreeOnward(c);bool stop=!s.Off;
        for(int n=0;n<c.Marks.Length;n++){int m=c.Marks[n];bool mine=m==held&&stop;var foot=HcFoot(c,m);float R=m==c.Who.Id?1.7f:1.42f,late=.05f*n;Vector3 Sunk(float t)=>-SZ*(1.6f*(1-Ease(t,.05f+late,.5f+late))+(mine?5.0f:1.9f)*MathF.Pow(Ease(t,2.58f,3.0f),1.4f));float Turn(float t)=>1.3f*(1-Ease(t,.05f,.8f));
            // The carved foot of the globe comes up round each ally first. It already steadies them.
            var hub=f.Hub("Globe foot",Vector3.Zero);ThreeMove(hub,t=>foot+Sunk(t),t=>new Basis(SZ,Turn(t)),_=>R);Piece P(Piece p){On(p,hub).Natural=true;return p;}
            P(ThreeSpun(f,"Ivory plinth",-SZ*.12f,SZ,[(.72f,.12f),(1.0f,0),(1.06f,.1f),(.98f,.2f),(.88f,.27f),(.9f,.38f),(.82f,.44f),(.72f,.4f),(.72f,.12f)],30,ThreeTundraIvory,Surface.Mint));P(ThreeSpun(f,"Gilt band",SZ*.2f,SZ,[(.8f,-.03f),(.93f,-.02f),(.93f,.05f),(.8f,.07f)],30,ThreeTundraGold,Surface.Mint));for(int i=0;i<12;i++){float a=i*MathF.Tau/12;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(i%3==0?f.Ovoid("Plinth pearl",o*1.02f+SZ*.02f,o,.16f,.12f,ThreeTundraGold,Surface.Mint):f.Ovoid("Plinth leaf",o*1.02f+SZ*.0f,SZ,.12f,.2f,new Color("e0c890"),Surface.Mint));}
            float up=1.3f+late;Brief(f.Floor("Steadied",foot+SZ*.06f,2.6f,ThreeTundraGold,Surface.Wave,.8f),up,.4f,.3f);if(!mine)continue;
            // The follow-up finds glass. It closes from the rim to the crown and the shock sets the snow going.
            float tall=HcCrown(c,m).Z-foot.Z,r=MathF.Max(1.55f,tall*.62f+.35f);float low=MathF.Acos(Math.Clamp(R*.76f/r,-1,1));var mid=foot+SZ*(r*MathF.Sin(low)+.2f);float Shut(float t)=>Ease(t,1.58f,1.8f);float Jolt(float t)=>MathF.Sin((t-ThreeNextBlow)*34)*MathF.Exp(-MathF.Max(0,t-ThreeNextBlow)*8)*(t>ThreeNextBlow?1:0);
            Vector3 Skin(float u,float v,float t,float k=1){float a=u*MathF.Tau;float el=-low+(low+MathF.PI*.5f)*v*Shut(t);float rr=r*k*(1+.025f*Jolt(t)*MathF.Cos(a));return mid+Sunk(t)+new Vector3(MathF.Cos(a)*MathF.Cos(el)*rr,MathF.Sin(a)*MathF.Cos(el)*rr,MathF.Sin(el)*rr);}
            ThreeLoft(f,"Globe glass",40,20,(u,v,t)=>Skin(u,v,t),ThreeMatter(new("8fc8f0"),new("eafaff"),Colors.White,.24f,.35f,new(3,3),new(.2f,0),.86f),1.58f,3.04f,0,0);ThreeLoft(f,"Globe lip",40,4,(u,v,t)=>{float g=Shut(t);return Skin(u,1,t,1.02f)+SZ*((v-.5f)*.12f*(1-g*.9f));},ThreeMatter(ThreeTundraGold.Darkened(.3f),ThreeTundraGold,ThreeTundraIvory,1,.4f,new(8,1),Vector2.Zero,.7f),1.58f,1.86f,0,0);
            foreach(var (a0,h0,w0) in new[]{(.55f,.55f,.2f),(.95f,.3f,.12f)}){float yaw=MathF.Atan2(cam.Y,cam.X)+a0;ThreeLoft(f,"Glass glint",6,16,(u,v,t)=>{float a=yaw+(u-.5f)*w0*MathF.Sin(v*MathF.PI),el=(-.1f+h0+.75f*v-.3f);float rr=r*1.012f;return mid+Sunk(t)+new Vector3(MathF.Cos(a)*MathF.Cos(el),MathF.Sin(a)*MathF.Cos(el),MathF.Sin(el))*rr;},ThreeMatter(Colors.White,Colors.White,Colors.White,.75f,.8f,new(1,1),Vector2.Zero,.9f),1.82f,3.04f,.06f,0);}
            for(int i=0;i<34;i++){int k=i;float a0=i*2.399f,rad=r*(.25f+.6f*MathF.Sqrt((i%11)/11f)),z0=-.55f+1.25f*((i*7)%17)/17f;var flake=f.Add("Snowflake",Shape.BevelBlock,Vector3.Zero,.13f+.05f*(i%3),.13f+.05f*(i%3),i%4==0?ThreeTundraIce:Colors.White,Surface.Mint);flake.Natural=true;
                ThreeMove(flake,t=>{float q=MathF.Max(0,t-ThreeNextBlow);float a=a0+3.4f*(1-MathF.Exp(-q*1.5f));float fall=.32f*q;float rise=Ease(t,ThreeNextBlow,ThreeNextBlow+.16f);float el=Mathf.Lerp(-r*.62f,r*z0,rise)-fall;el=MathF.Max(el,-r*MathF.Sin(low)*.9f);float room=MathF.Sqrt(MathF.Max(.05f,r*r*.86f-el*el));float rr=MathF.Min(rad,room);return mid+Sunk(t)+new Vector3(MathF.Cos(a)*rr,MathF.Sin(a)*rr,el);},t=>new Basis(new Vector3(MathF.Sin(k),MathF.Cos(k),.5f).Normalized(),t*3+k),t=>t<ThreeNextBlow-.02f?.001f:1);}
            var struck=mid+go*r;ThreeFoeBolt(f,c,struck+go*.32f,ThreeNextBlow);Slivers(f,struck,go+SZ*.4f,2.0f,12,ThreeTundraIvory,ThreeNextBlow,.14f);for(int j=0;j<2;j++){int k=j;float at0=ThreeNextBlow+.07f*j;ThreeLoft(f,"Ring in the glass",40,4,(u,v,t)=>{float q=Math.Clamp((t-at0)/.42f,0,1);float open=.15f+2.4f*q,w=(v-.5f)*.12f*(1-q);var e1=SZ.Cross(go);var e2=go.Cross(e1);float a=u*MathF.Tau;return mid+(go*MathF.Cos(open+w)+(e1*MathF.Cos(a)+e2*MathF.Sin(a))*MathF.Sin(open+w))*(r*1.02f);},ThreeMatter(ThreeTundraGold,new("fff6d8"),Colors.White,.9f,.8f,new(1,1),Vector2.Zero,.8f),at0,at0+.43f,0,0);}
            Brief(f.Floor("Under glass",foot+SZ*.06f,3.2f,ThreeTundraIvory,Surface.Wave,.8f),ThreeNextBlow+.04f,.45f,.3f);}
        ThreeOverBolt(f,c,held,ThreeFirstBlow);return 1.2f;
    }

    // ── Rogn · the saloon doors ──────────────────────────────────────────────
    float ThreeSaloonDoors(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int held=s.Pick,foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var go=ThreeOnward(c);var way=(go*.62f+cam*.78f).Normalized();var y=SZ.Cross(way);bool stop=!s.Off;var hit=HcChest(c,foe)+cam*.3f;
        // Local frame: X toward the foes, Y across the doorway. The leaves hang on sprung hinges and swing both ways.
        for(int n=0;n<c.Marks.Length;n++){int m=c.Marks[n];bool mine=m==held;float late=.05f*n,k=mine?.92f:.74f;var foot=HcFoot(c,m)+way*1.55f;Vector3 Sunk(float t)=>-SZ*(3.9f*(1-Ease(t,.03f+late,.44f+late))+4.2f*MathF.Pow(Ease(t,2.6f,3.0f),1.4f));
            // The first bolt throws them inward. They are on their way back out when the second arrives.
            float Swing(float t){float a=.22f*MathF.Sin((t-.44f)*13)*MathF.Exp(-MathF.Max(0,t-.44f)*4)*Ease(t,.4f,.46f);if(!mine)return a;float q=t-(ThreeFirstBlow-.07f);if(q>0){float w=MathF.PI/(ThreeNextBlow-ThreeFirstBlow+.07f);if(t<ThreeNextBlow||!stop)a+=-1.35f*MathF.Sin(q*w)*(q*w>MathF.PI?MathF.Exp(-(q-MathF.PI/w)*3.5f)*.8f:1);else{float r=t-ThreeNextBlow;a+=1.15f*MathF.Sin(MathF.Min(MathF.PI*.5f,r*22))*MathF.Exp(-r*3.2f)*MathF.Cos(MathF.Max(0,r-.07f)*11);}}return a;}
            var set=f.Hub("Doorway",Vector3.Zero);var frame=new Basis(way,y,SZ);ThreeMove(set,t=>foot+Sunk(t),_=>frame,_=>k);Piece P(Piece p){On(p,set).Natural=true;return p;}
            foreach(float e in new[]{-1f,1f}){P(ThreeSlab(f,"Door post",new(0,1.12f*e,1.35f),SY,SZ,ThreeBoxed(.28f,2.7f),.3f,new Color("5a3a78"),Surface.Mint,.07f));P(ThreeSpun(f,"Post finial",new(0,1.12f*e,2.7f),SZ,[(0,-.05f),(.2f,0),(.24f,.12f),(.12f,.24f),(.16f,.36f),(0,.5f)],12,ThreeTundraGold,Surface.Mint));P(ThreeSlab(f,"Post foot",new(0,1.12f*e,.1f),SY,SX,ThreeBoxed(.5f,.6f),.2f,ThreeTundraNight,Surface.Mint,.05f));
                float g=e;var leaf=f.Hub("Door leaf",Vector3.Zero);ThreeMove(leaf,t=>foot+Sunk(t)+frame*new Vector3(0,.95f*g*k,0),t=>frame*new Basis(SZ,g*Swing(t)),_=>k);Piece L(Piece p){On(p,leaf).Natural=true;return p;}
                Vector2 Q(float a,float b)=>new(-g*a,b);var cut=new[]{Q(0,.62f),Q(.9f,.62f),Q(.9f,1.72f),Q(.66f,1.86f),Q(.4f,2.08f),Q(.2f,2.36f),Q(0,2.44f)};if(g>0)Array.Reverse(cut);L(ThreeSlab(f,"Batwing leaf",Vector3.Zero,SY,SZ,cut,.14f,new Color("9a4fb0"),Surface.Mint,.04f));
                for(int i=0;i<6;i++)foreach(float d in new[]{-1f,1f})L(ThreeSlab(f,"Louvre",new(.1f*d,-g*.45f,.82f+.17f*i),SY,(SZ+SX*(.5f*d)).Normalized(),ThreeBoxed(.62f,.13f),.05f,i%2==0?new Color("d9a0ea"):new Color("c083d8"),Surface.Mint,.015f));foreach(float d in new[]{-1f,1f}){L(f.Ovoid("Push plate",new(.11f*d,-g*.74f,1.62f),SZ,.2f,.34f,ThreeTundraGold,Surface.Mint));}foreach(float z in new[]{.85f,2.05f})L(f.Limb("Spring hinge",new(0,0,z-.13f),new(0,0,z+.13f),.17f,ThreeTundraIron,Surface.Mint));}}
        // The first blow goes straight through.
        ThreeFoeBolt(f,c,HcChest(c,held)+cam*.1f,ThreeFirstBlow);ThreeFlinch(c,held,ThreeFirstBlow+.02f,.06f);if(!stop)return 1.2f;
        var gate=HcFoot(c,held)+way*1.75f+go*.3f+SZ*1.35f;ThreeFoeBolt(f,c,gate+go*.4f,ThreeNextBlow);Slivers(f,gate,go+SZ*.4f,2.0f,12,new Color("e0b0ff"),ThreeNextBlow,.14f);
        // The doors bat it home. It goes back twice the size, turned about, and takes the striker's own strength with it.
        float land=2.12f;var home=HcLob(gate,hit,.45f);float Fly(float t)=>MathF.Pow(Math.Clamp((t-ThreeNextBlow-.03f)/(land-ThreeNextBlow-.03f),0,1),1.35f);var bolt=f.Hub("Returned bolt",Vector3.Zero);ThreeMove(bolt,t=>home(Fly(t)),t=>HcTurnTo(SX,home(MathF.Min(1,Fly(t)+.03f))-home(MathF.Max(0,Fly(t)-.03f)))*new Basis(SX,t*16),t=>t<ThreeNextBlow+.02f||t>land+.02f?.001f:1.1f+.7f*Ease(t,ThreeNextBlow,land));
        On(ThreeSpun(f,"Returned iron",Vector3.Zero,SX,[(0,-1.0f),(.12f,-.9f),(.12f,-.1f),(.34f,-.16f),(.2f,.3f),(0,.8f)],7,new Color("b06ae0"),Surface.Mint),bolt).Natural=true;foreach(float e in new[]{0f,1f,2f}){float a=e*MathF.Tau/3;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);On(ThreeSlab(f,"Bolt vane",SX*-.6f+o*.1f,SX,o,[new(-.24f,0),new(-.3f,.36f),new(.0f,.32f),new(.24f,0)],.07f,new Color("e0b0ff"),Surface.Mint,.02f),bolt).Natural=true;}
        HcWake(f,"Way home",home,ThreeNextBlow+.03f,land-ThreeNextBlow-.03f,16,.62f,new Color("e0b0ff"),new Color("6a2fb0"));HcBurst(c,HcWorld(foe),land,4.4f,3);Slivers(f,hit,-go+SZ*.6f,2.2f,14,new Color("e0b0ff"),land+.01f,.15f);ThreeFlinch(c,foe,land+.01f,.1f);
        return 1.2f;
    }
}
