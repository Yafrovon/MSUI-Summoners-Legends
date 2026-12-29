using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Tauren Spiritwalker. Camp and trail goods kept by the ancestors. In the five books one thing ties two allies together:
// a heal given to one of them runs along it to the other, and one killing blow is split between them and breaks it.
public partial class Valley
{
    static readonly Color ThreeTrailHide=new("d79a5b"),ThreeTrailBark=new("f4dfb4"),ThreeTrailWood=new("8a5230"),ThreeTrailTurq=new("35d6c8"),ThreeTrailRed=new("ea4f3b"),ThreeTrailGold=new("f6b93f"),ThreeTrailBone=new("fff3dc"),ThreeTrailBlue=new("4a8ff0"),ThreeTrailNight=new("3b2f6e"),ThreeTrailMint=new("a4ffd4");

    static void ThreeCastsTauren(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Tauren Spiritwalker:1:Spirit Touch"]=((v,c)=>v.ThreeSnowshoe(c),.05f,CastMode.Stand);
        t["catalog:Tauren Spiritwalker:2:Ancestral Rain"]=((v,c)=>v.ThreeCanoe(c),.03f,CastMode.Stand);
        t["catalog:Tauren Spiritwalker:2:Echo Step"]=((v,c)=>v.ThreeMoccasins(c),.05f,CastMode.Stand);
        t["book:Ahro"]=((v,c)=>v.ThreeStringPhone(c),.03f,CastMode.Stand);
        t["book:Kena"]=((v,c)=>v.ThreeWashboard(c),.04f,CastMode.Stand);
        t["book:Tovan"]=((v,c)=>v.ThreeRockingBison(c),.04f,CastMode.Stand);
        t["book:Eska"]=((v,c)=>v.ThreeTepee(c),.04f,CastMode.Stand);
        t["book:Huran"]=((v,c)=>v.ThreeNecklace(c),.04f,CastMode.Stand);
    }

    // The pair from left to right on screen, and the third ally who stands outside the link.
    (int A,int B,int Other) ThreeLinked(Casting c){var o=ThreeAcross(c,c.Marks);return (o[0],o[^1],ThreeStudy!.Allies.FirstOrDefault(a=>!c.Marks.Contains(a),c.Who.Id));}
    // The third ally gives a direct heal. It leaves the hands, flies over and sinks into the one it was meant for.
    void ThreeGiven(Sculpt f,Casting c,int from,int to,float at)
    {
        var a=HcChest(c,from)+HcCam(c)*.6f;var b=HcChest(c,to)+HcCam(c)*.45f;var arc=HcLob(a,b,1.3f);
        var act=Figures[from].CreateTween();act.TweenInterval(Math.Max(.01f,c.Clock.Real(at-.42f)));act.TweenCallback(Callable.From(()=>Play(from,"SpellCastDirected",Math.Clamp(1.4f/Math.Max(.35f,c.K),1.2f,3.4f),.05f)));var rest=Figures[from].CreateTween();rest.TweenInterval(c.Clock.Real(at+.3f));rest.TweenCallback(Callable.From(()=>Play(from,"Stand",1,.14f)));
        ThreeEssence(f,c,"heal",at-.36f,at+.06f,t=>arc(Ease(t,at-.24f,at)),t=>.66f*Ease(t,at-.36f,at-.26f)*(1-.6f*Ease(t,at-.02f,at+.05f)));HcWake(f,"Given heal",u=>arc(u),at-.24f,.24f,10,.34f,ThreeTrailBone,ThreeGood);Brief(f.Light("Heal taken",HcChest(c,to)+HcCam(c)*.6f,2.3f,ThreeGood,Surface.Starburst,.9f),at,.2f);
    }
    // One killing blow aimed at the first ally. Each of the pair pays half and both live.
    void ThreeSplitBlow(Sculpt f,Casting c,int a,int b,float before,float at,float end,float after=-1)
    {
        ThreeFoeBolt(f,c,HcChest(c,a)-(HcCam(c)-SZ*HcCam(c).Dot(SZ)).Normalized()*.35f,at);ThreeFlinch(c,a,at,.07f);ThreeFlinch(c,b,at+.1f,.05f);
    }

    // ── Spirit Touch · the snowshoe ──────────────────────────────────────────
    float ThreeSnowshoe(Casting c)
    {
        c.Beats(.34f,.46f,.86f,1.88f);
        var f=DrillFloor(c,1.92f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var home=HcCrown(c,id)+SZ*1.5f+x*1.3f;var hit=HcChest(c,foe)+cam*.55f+SZ*.15f;var foot=HcFoot(c,foe)+flat*.55f+SZ*.16f;var arc=HcLob(home,hit,1.5f);
        Vector3 Way(float t){var p=arc(MathF.Pow(Math.Clamp((t-.46f)/.26f,0,1),1.25f))-SZ*(3.8f*(1-Ease(t,.02f,.3f)));p=p.Lerp(foot,MathF.Pow(Ease(t,.86f,1.04f),1.5f));return p-SZ*(1.0f*MathF.Pow(Ease(t,1.5f,1.86f),1.4f));}
        // Local frame: across, toward the toe, out of the sole. It stands, slaps flat against the foe, then lies down under his boot.
        Basis Face(Vector3 up,Vector3 outward){var y=up.Normalized();var z=(outward-y*outward.Dot(y)).Normalized();return new Basis(y.Cross(z).Normalized(),y,z);}
        var stand=Face(SZ+x*.35f,cam);var swing=Face(SZ-x*.9f,cam);var slap=Face(SZ+x*.12f,cam);var lie=Face(x*.75f-flat*.66f,SZ);
        Basis Lean(float t){var b=stand.Slerp(swing,Ease(t,.32f,.45f)).Slerp(slap,Ease(t,.5f,.7f)).Slerp(lie,Ease(t,.86f,1.02f));return new Basis(cam,.1f*MathF.Sin((t-.72f)*46)*MathF.Exp(-MathF.Max(0,t-.72f)*10)*Ease(t,.72f,.73f))*b;}
        var hub=f.Hub("Spirit snowshoe",Vector3.Zero);ThreeMove(hub,Way,Lean,t=>1.14f);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // Bent ash frame: round toe turned up, long tail.
        Vector3 Rim(float a){float y=MathF.Cos(a),w=.62f*MathF.Pow(MathF.Max(0,MathF.Sin(a>MathF.PI?MathF.Tau-a:a)),.72f)*(y>0?1:.55f+.45f*(1+y));return new Vector3(a>MathF.PI?-w:w,y>0?y*.95f:y*1.35f,.28f*MathF.Pow(MathF.Max(0,y),3));}
        int n=26;for(int i=0;i<n;i++)P(f.Limb("Ash frame",Rim(i*MathF.Tau/n),Rim((i+1.12f)*MathF.Tau/n),.15f,i%2==0?ThreeTrailWood:new Color("a5673c"),Surface.Mint));P(f.Limb("Ash tail",new(0,-1.28f,0),new(0,-1.86f,.04f),.17f,ThreeTrailWood,Surface.Mint));P(f.Ovoid("Tail knob",new(0,-1.9f,.04f),SY,.24f,.26f,ThreeTrailTurq,Surface.Mint));
        foreach(float y in new[]{.42f,-.42f})P(f.Limb("Cross bar",new(-.57f,y,.03f),new(.57f,y,.03f),.13f,ThreeTrailWood,Surface.Mint));
        // The web is spirit gut: real cords, lit where they cross, with a palm knotted into the middle.
        for(int i=-5;i<=5;i++)foreach(float e in new[]{-1f,1f}){float y=i*.24f;var a=new Vector3(-.5f*e,y-.3f,0);var b=new Vector3(.5f*e,y+.3f,0);if(y>.72f||y<-1.0f)continue;float w=y<-.5f?.55f:1;P(f.Limb("Gut cord",new(a.X*w,a.Y,0),new(b.X*w,b.Y,0),.045f,e>0?ThreeTrailMint:ThreeTrailBone,Surface.Mint));}
        P(ThreeSlab(f,"Knotted palm",new(0,-.04f,.07f),SX,SY,ThreeOval(.46f,.44f,12),.13f,ThreeTrailTurq,Surface.Mint,.04f));for(int i=0;i<5;i++){float a=(i-2)*.36f;var d=new Vector3(MathF.Sin(a),MathF.Cos(a),0);if(i==0)d=new Vector3(-.9f,.35f,0).Normalized();P(f.Limb("Palm finger",new Vector3(0,-.04f,.08f)+d*.16f,new Vector3(0,-.04f,.08f)+d*(i==0?.38f:.5f),.13f,ThreeTrailTurq,Surface.Mint));}
        foreach(float e in new[]{-1f,1f}){P(f.Limb("Binding",new(e*.34f,-.42f,.08f),new(e*.2f,.3f,.2f),.09f,ThreeTrailRed,Surface.Mint));for(int i=0;i<2;i++)P(f.Ovoid("Tail bead",new(e*.1f,-1.5f-.17f*i,.05f),SY,.16f,.16f,i==0?ThreeTrailRed:ThreeTrailGold,Surface.Mint));}
        // The touch goes through: three palm prints leave the foe's back one after another and drop.
        for(int k=0;k<3;k++){int q=k;float born=.73f+.05f*k;var through=(hit-home);through-=SZ*through.Z;through=through.Normalized();var print=f.Hub("Palm print",Vector3.Zero);ThreeMove(print,t=>{float g=MathF.Max(0,t-born);return hit-cam*.7f+through*(2.6f*(1-MathF.Exp(-g*(4.4f-.9f*q))))+SZ*(.9f*g-6.5f*g*g);},t=>slap*new Basis(SX,(t-born)*4),t=>t<born?.001f:.95f+.25f*q);
            On(ThreeSlab(f,"Print palm",Vector3.Zero,SX,SY,ThreeOval(.5f,.46f,12),.1f,ThreeTrailMint,Surface.Mint,.03f),print).Natural=true;for(int i=0;i<5;i++){float a=(i-2)*.36f;var d=i==0?new Vector3(-.9f,.35f,0).Normalized():new Vector3(MathF.Sin(a),MathF.Cos(a),0);On(f.Limb("Print finger",d*.18f,d*(i==0?.42f:.56f),.13f,ThreeTrailMint,Surface.Mint),print).Natural=true;}}
        HcWake(f,"Shoe wake",u=>arc(u),.48f,.24f,12,.5f,ThreeTrailBone,ThreeTrailTurq);HcBurst(c,HcWorld(foe,.45f),.72f,2.3f,1);Slivers(f,hit,SX+SZ*.5f,1.6f,9,ThreeTrailMint,.73f,.12f);
        // Powder snow jumps where the shoe is trodden down.
        for(int i=0;i<9;i++){int k=i;float a=i*2.4f,r=.55f+.3f*(i%3);var d=x*MathF.Cos(a)+flat*MathF.Sin(a);ThreePuff(f,"Trodden snow",t=>{float g=MathF.Max(0,t-1.0f);return foot+d*(r*(1-MathF.Exp(-g*7)))+SZ*(.8f*g-2.2f*g*g+.05f);},t=>(.2f+.05f*(k%3))*Ease(t,1.0f,1.06f)*(1-Ease(t,1.35f,1.7f))+.001f,k*1.7f,ThreeReek(new("b9d3e8"),Colors.White,Colors.White),1.0f,1.72f);}
        if(s.Miss)ThreeShrug(f,c,foe,1.0f,1.84f);return .46f;
    }

    // ── Ancestral Rain · the canoe ───────────────────────────────────────────
    float ThreeCanoe(Casting c)
    {
        c.Beats(.44f,.78f,1.2f,2.6f);
        var f=DrillFloor(c,2.62f);var (mid,_,_)=ThreeRank(c,c.Marks);var order=ThreeAcross(c,c.Marks);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var over=mid-flat*1.7f+SZ*3.1f;Vector3 Way(float t)=>over-x*(7.5f*MathF.Pow(1-Ease(t,.02f,.74f),1.4f))+SZ*(.1f*MathF.Sin(t*7)-.3f*Crest(Math.Clamp((t-.7f)/.2f,0,1)))+x*(19f*MathF.Pow(Ease(t,1.82f,2.52f),1.8f))+SZ*(1.2f*Ease(t,1.9f,2.5f));
        float Roll(float t)=>.12f*MathF.Sin(t*6)+1.5f*Ease(t,.78f,1.0f)-1.5f*Ease(t,1.62f,1.86f);Basis Lean(float t)=>new Basis(x,Roll(t))*new Basis(-flat,.05f*MathF.Sin(t*5)-.1f*Ease(t,1.86f,2.1f));float half=2.5f;
        // Hull section: high at both ends, round amidships.
        float Wide(float a)=>.68f*MathF.Pow(MathF.Max(0,1-a*a),.62f);float Keel(float a)=>-.62f+.5f*MathF.Pow(MathF.Abs(a),4);float Rail(float a)=>.12f+.62f*MathF.Pow(MathF.Abs(a),3.2f);
        Vector3 Hull(float a,float w,float inset){float r=MathF.Abs(w);float y=Wide(a)*MathF.Sign(w)*MathF.Pow(MathF.Max(0,1-MathF.Pow(1-r,2.2f)),.6f);float z=Keel(a)+(Rail(a)-Keel(a))*MathF.Pow(r,1.7f);return x*(a*half*(1+.05f*z))+flat*(y*(1-inset))+SZ*(z+inset*.6f);}
        ThreeLoft(f,"Bark hull",44,18,(u,v,t)=>Way(t)+Lean(t)*Hull(u*2-1,v*2-1,0),ThreeCarvedSkin(new("a56a35"),ThreeTrailBark,Colors.White,.12f),.02f,2.6f,0,0);ThreeLoft(f,"Hull inside",44,18,(u,v,t)=>Way(t)+Lean(t)*Hull(u*2-1,v*2-1,.09f),ThreeCarvedSkin(new("5a3018"),ThreeTrailWood,ThreeTrailHide,.1f),.02f,2.6f,0,0);
        foreach(float e in new[]{-1f,1f})ThreeTube(f,"Gunwale",40,7,(u,t)=>Way(t)+Lean(t)*(x*((u*2-1)*half*1.01f)+flat*(e*Wide(u*2-1))+SZ*(Rail(u*2-1)+.03f)),(u,t)=>.065f,ThreeCarvedSkin(new("6a3418"),ThreeTrailRed,ThreeTrailGold,.14f),.02f,2.6f,0,0);
        var hub=f.Hub("Canoe fittings",Vector3.Zero);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}foreach(float a in new[]{-.5f,0f,.5f})P(f.Limb("Thwart",x*(a*half)-flat*Wide(a)+SZ*.14f,x*(a*half)+flat*Wide(a)+SZ*.14f,.12f,ThreeTrailWood,Surface.Mint));foreach(float e in new[]{-1f,1f}){P(f.Limb("Stem post",x*(e*half*.97f)-SZ*.2f,x*(e*half*1.05f)+SZ*.92f,.15f,ThreeTrailRed,Surface.Mint));P(f.Ovoid("Stem bead",x*(e*half*1.06f)+SZ*.98f,SZ,.26f,.28f,ThreeTrailTurq,Surface.Mint));for(int i=0;i<2;i++)P(ThreeSlab(f,"Stem feather",x*(e*(half*1.05f-.02f))+SZ*(.8f-.2f*i),new Vector3(0,0,-1)-x*(e*.35f),x*e,[new(0,-.06f),new(.4f,-.1f),new(.62f,0),new(.4f,.1f),new(0,.06f)],.04f,i==0?ThreeTrailBone:ThreeTrailBlue,Surface.Mint,.01f));}
        // Painted along the bark: three walking ancestors and stitched seams.
        for(int i=0;i<3;i++){float a=-.42f+.42f*i;var at=x*(a*half)+flat*(Wide(a)*.93f)-SZ*.1f;P(ThreeSlab(f,"Painted ancestor",at,x,SZ,[new(-.12f,-.24f),new(-.03f,-.05f),new(.06f,-.24f),new(.14f,-.24f),new(.09f,.06f),new(.2f,.02f),new(.08f,.16f),new(.07f,.3f),new(-.06f,.3f),new(-.07f,.14f),new(-.17f,.0f),new(-.08f,.04f)],.08f,i==1?ThreeTrailRed:ThreeTrailBlue,Surface.Mint,.01f));}foreach(float a in new[]{-.66f,-.22f,.2f,.64f})for(int i=0;i<4;i++)P(f.Limb("Bark stitch",x*(a*half-.05f)+flat*(Wide(a)*(1.0f-.05f*i))+SZ*(.08f-.13f*i),x*(a*half+.05f)+flat*(Wide(a)*(1.0f-.05f*i))+SZ*(.03f-.13f*i),.05f,ThreeTrailWood,Surface.Mint));
        // It carries a load of clear water that tips out as a sheet and breaks into rain over each ally.
        ThreeLoft(f,"Carried water",36,8,(u,v,t)=>{float a=(u*2-1)*.86f,w=v*2-1;float left=1-Ease(t,.92f,1.5f);return Way(t)+Lean(t)*(x*(a*half)+flat*(w*Wide(a)*.86f))+SZ*(-.02f-.42f*(1-left)+.05f*MathF.Sin(a*9-t*13));},ThreeMatter(new("1f7fd0"),new("5fd0ff"),Colors.White,.94f,.4f,new(6,3),new(1.2f,0),.72f),.02f,1.52f,0,.02f);
        Vector3 Lip(float a,float t)=>Way(t)+Lean(t)*(x*(a*half)+flat*Wide(a)+SZ*Rail(a));
        ThreeLoft(f,"Pouring sheet",34,14,(u,v,t)=>{float a=(u*2-1)*.72f;float go=.9f+.05f*MathF.Abs(a),q=Math.Clamp((t-go)/.34f,0,1),tail=Math.Clamp((t-1.36f-.08f*MathF.Abs(a))/.3f,0,1);float d=(tail+(q-tail)*v)*(1.2f+.35f*MathF.Sin(a*14+3)*v);return Lip(a,t)+flat*(.55f*MathF.Sqrt(MathF.Max(0,d))+.05f*MathF.Sin(a*22-t*20))-SZ*(1.15f*d*d+.12f*d);},ThreeMatter(new("2f95e0"),new("8fe2ff"),Colors.White,.82f,.4f,new(16,3),new(0,-3),.6f,.0f,0,.5f),.9f,1.72f,0,.06f);
        string[] ill=["poison","brand","slow"];for(int i=0;i<order.Length;i++){int m=order[i],k=i;float at=1.05f+.06f*i;var g=HcFoot(c,m);var top=HcCrown(c,m);
            for(int j=0;j<16;j++){int q=j;float a=j*2.4f,r=.18f+.055f*j,start=at-.12f+.045f*(j%9);var land=g+(x*MathF.Cos(a)+flat*MathF.Sin(a))*r+SZ*.04f;var from=land+SZ*2.7f-flat*.7f;var drop=f.Hub("Rain drop",from);ThreeMove(drop,t=>{float u=Math.Clamp((t-start)/.17f,0,1);return from.Lerp(land,u*u*.4f+u*.6f)-SZ*(.4f*Ease(t,start+.17f,start+.22f));},null,t=>t<start||t>start+.24f?.001f:1);On(ThreeSpun(f,"Drop body",from-SZ*.2f,SZ,[(0,0),(.075f,.05f),(.09f,.13f),(.05f,.3f),(0,.52f)],8,q%3==0?Colors.White:new Color("7fdcff"),Surface.Mint),drop).Natural=true;
                if(j%4==0)for(int w=0;w<3;w++){float b=w*2.1f+j;var d=x*MathF.Cos(b)+flat*MathF.Sin(b);var bit=f.Ovoid("Splash bead",land,SZ,.12f,.12f,new Color("c8f4ff"),Surface.Mint);bit.Natural=true;ThreeMove(bit,h=>land+d*(1.6f*h)+SZ*(2.4f*h-10f*h*h));HcSpan(bit,start+.17f,start+.55f,0);}}
            ThreeLifted(f,c,m,ill[i%3],at+.02f,.75f);Brief(f.Light("Washed",HcChest(c,m)+cam*.6f,2.0f,ThreeTrailMint,Surface.Starburst,.8f),at+.34f,.2f);}
        return .78f;
    }

    // ── Echo Step · the moccasins ────────────────────────────────────────────
    float ThreeMoccasins(Casting c)
    {
        c.Beats(.44f,.8f,1.2f,2.6f);
        var f=DrillFloor(c,2.62f);var order=ThreeAcross(c,c.Marks);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        Vector3 Spot(int i)=>HcFoot(c,order[Math.Clamp(i,0,order.Length-1)])-flat*1.75f+x*(i<0?-1.9f:i>=order.Length?2.0f:-.05f);float Beat(int i)=>1.05f+.18f*i;
        // Left foot takes the first and third ally, right foot the second. Each is a whole shoe with nobody in it.
        for(int e=0;e<2;e++){int side=e;int[] steps=side==0?[0,2]:[1,3];var hub=f.Hub(side==0?"Left moccasin":"Right moccasin",Vector3.Zero);
            Vector3 Way(float t){var rest=Spot(side==0?-1:-1)+x*(side==0?-.1f:.75f)-flat*(.55f*side)-SZ*(1.9f*(1-Ease(t,.04f+.05f*side,.4f+.05f*side)));var p=rest;foreach(int k in steps){float at=Beat(k),go=at-.27f;float u=Ease(t,go,at);if(t<go)break;var from=k==steps[0]?rest:Spot(steps[0]);p=from.Lerp(Spot(k),u)+SZ*(1.25f*4*u*(1-u));}float off=Ease(t,2.0f+.06f*side,2.5f);return p+x*(1.3f*off)+SZ*(1.0f*4*off*(1-off)*.6f-2.3f*off*off);}
            float Tip(float t){float a=0;foreach(int k in steps){float at=Beat(k);a+=.65f*Ease(t,at-.27f,at-.2f)*(1-Ease(t,at-.18f,at-.06f))-.5f*Ease(t,at-.14f,at-.06f)*(1-Ease(t,at-.02f,at+.03f));}return a+.7f*Ease(t,2.0f,2.4f);}
            var fwd=(x*.8f+flat*.6f).Normalized();var across=SZ.Cross(fwd).Normalized();ThreeMove(hub,Way,t=>new Basis(across,Tip(t)),t=>1.12f);Piece P(Piece p){On(p,hub).Natural=true;return p;}
            P(ThreeSlab(f,"Rawhide sole",SZ*.09f,fwd,across,[new(-.72f,-.2f),new(-.5f,-.33f),new(.0f,-.3f),new(.5f,-.42f),new(.88f,-.3f),new(1.0f,0),new(.88f,.3f),new(.5f,.42f),new(0,.3f),new(-.5f,.33f),new(-.72f,.2f)],.17f,ThreeTrailWood,Surface.Mint,.05f));
            P(f.Ovoid("Toe box",fwd*.42f+SZ*.27f,fwd,.62f,1.04f,ThreeTrailHide,Surface.Mint));P(f.Ovoid("Heel cup",-fwd*.36f+SZ*.36f,SZ,.62f,.72f,ThreeTrailHide,Surface.Mint));P(ThreeSpun(f,"Ankle cuff",-fwd*.3f+SZ*.56f,(SZ-fwd*.14f).Normalized(),[(.27f,-.1f),(.34f,.05f),(.36f,.5f),(.44f,.62f),(.36f,.66f),(.29f,.5f),(.25f,.1f)],16,new Color("c08040"),Surface.Mint));P(ThreeSlab(f,"Tongue",fwd*.1f+SZ*.6f,across,(SZ*.85f-fwd*.5f).Normalized(),[new(-.18f,-.3f),new(.18f,-.3f),new(.22f,.2f),new(0,.42f),new(-.22f,.2f)],.09f,ThreeTrailBark,Surface.Mint,.03f));
            for(int i=0;i<10;i++){float a=i*MathF.Tau/10;var d=fwd*MathF.Cos(a)+across*MathF.Sin(a);var top=-fwd*.36f+SZ*1.12f+d*.42f;P(f.Limb("Cuff fringe",top,top-SZ*.36f+d*.14f,.06f,i%2==0?ThreeTrailBark:ThreeTrailRed,Surface.Mint));}
            // Beaded flower on the toe, in the element of the walk.
            var bloom=fwd*.52f+SZ*.6f;for(int i=0;i<6;i++){float a=i*MathF.Tau/6;P(f.Ovoid("Beadwork",bloom+(fwd*MathF.Cos(a)+across*MathF.Sin(a))*.2f-SZ*.03f,SZ,.17f,.12f,i%2==0?ThreeTrailTurq:ThreeTrailBlue,Surface.Mint));}P(f.Ovoid("Bead heart",bloom+SZ*.02f,SZ,.17f,.15f,ThreeTrailGold,Surface.Mint));for(int i=0;i<4;i++)foreach(float q in new[]{-1f,1f})P(f.Limb("Side lacing",fwd*(.3f-.26f*i)+across*(q*.31f)+SZ*.2f,fwd*(.2f-.26f*i)+across*(q*.3f)+SZ*.42f,.055f,ThreeTrailRed,Surface.Mint));}
        // Every stride is repeated twice, lower and lighter: two soles of turquoise run on to the ally and pass under.
        for(int i=0;i<order.Length;i++){int m=order[i];float at=Beat(i);var g=HcFoot(c,m);var from=Spot(i)+SZ*.05f;Slivers(f,from+SZ*.2f,SX+SZ*.5f,1.4f,8,ThreeTrailTurq,at,.13f);HcBurst(c,W(from)+c.Centre,at,1.2f,0);
            for(int k=0;k<2;k++){int q=k;float go=at+.05f+.12f*k,land=go+.16f;var to=g+flat*(.75f+.2f*k)+x*(k==0?-.42f:.42f)+SZ*.07f;var echo=f.Hub("Echo sole",from);var walk=(to-from).Normalized();var y=SZ.Cross(walk).Normalized();ThreeMove(echo,t=>{float u=Ease(t,go,land);return from.Lerp(to,u)+SZ*((.95f-.3f*q)*4*u*(1-u)-1.0f*Ease(t,1.95f+.05f*q,2.4f));},t=>new Basis(y,.7f*Crest(Math.Clamp((t-go)/(land-go),0,1))),t=>t<go?.001f:1);
                On(ThreeSlab(f,"Echo print",from,walk,y,[new(-.6f,-.17f),new(-.42f,-.28f),new(0,-.2f),new(.42f,-.32f),new(.72f,-.2f),new(.8f,0),new(.72f,.2f),new(.42f,.32f),new(0,.2f),new(-.42f,.28f),new(-.6f,.17f)],.13f,q==0?ThreeTrailTurq:ThreeTrailMint,Surface.Mint,.04f),echo).Natural=true;for(int j=0;j<3;j++)On(f.Ovoid("Print stud",from+walk*(-.35f+.36f*j)+SZ*.08f,SZ,.13f,.1f,ThreeTrailBone,Surface.Mint),echo).Natural=true;Brief(f.Light("Echo lands",to+SZ*.4f+cam*.3f,1.5f-.3f*k,ThreeTrailTurq,Surface.Starburst,.8f),land,.14f);}
            }
        return .8f;
    }

    // ── Ahro · the string telephone ──────────────────────────────────────────
    float ThreeStringPhone(Casting c)
    {
        c.Beats(.5f,1.14f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (a,b,other)=ThreeLinked(c);int id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();float cut=s.Miss?2.16f:9;float leave=2.72f;
        // Each can hangs behind its ally's shoulder with the mouth to the head. The cord between them is pulled straight at 1.60.
        Vector3 Seat(int m)=>HcCrown(c,m)+SZ*.75f-flat*.75f+x*(m==a?.62f:-.62f);var src=HcCrown(c,id)+SZ*2.2f-flat*.8f;float Out(float t)=>MathF.Pow(Ease(t,leave,3.04f),1.5f);
        Vector3 Can(int m,float t){var p=src+x*(m==a?-.55f:.75f)+SZ*(3.6f*(1-Ease(t,.03f,.42f)));p=p.Lerp(Seat(m),Ease(t,1.0f,1.42f))+SZ*(.6f*Crest(Math.Clamp((t-1.0f)/.42f,0,1))+.06f*MathF.Sin(t*5+m));if(t>cut)p-=SZ*(6.5f*MathF.Pow(t-cut-.0f,2))-(x*(m==a?-.9f:.9f))*(t-cut);else p-=SZ*(5.2f*Out(t));return p;}
        Vector3 Mouth(int m)=>((HcCrown(c,m)-SZ*.25f)-Seat(m)).Normalized();
        foreach(int m in new[]{a,b}){int who=m;var axis=Mouth(m);var hub=f.Hub("Ember can",Vector3.Zero);ThreeMove(hub,t=>Can(who,t),t=>new Basis(cam,(1-Ease(t,1.1f,1.42f))*(.25f*MathF.Sin(t*5+who))+(t>cut?(t-cut)*(who==a?7:-7):.1f*MathF.Sin(t*30)*Ease(t,1.6f,1.61f)*MathF.Exp(-MathF.Max(0,t-1.6f)*7))),t=>1.05f);Piece P(Piece p){On(p,hub).Natural=true;return p;}
            P(ThreeSpun(f,"Can wall",-axis*.42f,axis,[(0,0),(.4f,0),(.46f,.04f),(.42f,.09f),(.42f,.22f),(.455f,.26f),(.42f,.3f),(.42f,.52f),(.455f,.56f),(.42f,.6f),(.42f,.8f),(.48f,.86f),(.45f,.9f),(.38f,.86f),(.37f,.2f),(0,.18f)],24,new Color("e2e8f0"),Surface.Mint));P(ThreeSpun(f,"Can label",-axis*.1f,axis,[(.425f,-.02f),(.45f,0),(.45f,.2f),(.425f,.22f)],24,who==a?ThreeTrailRed:ThreeTrailGold,Surface.Mint));
            var side=cam-axis*cam.Dot(axis);side=side.Normalized();var up=axis.Cross(side).Normalized();P(ThreeSlab(f,"Label flame",side*.47f,axis,up,[new(-.02f,-.1f),new(.1f,-.13f),new(.24f,0),new(.12f,.05f),new(.14f,.14f),new(-.02f,.1f)],.05f,ThreeTrailBone,Surface.Mint,.01f));P(f.Ovoid("Cord knot",-axis*.46f,axis,.2f,.16f,ThreeTrailTurq,Surface.Mint));
            // Two soul flames breathe in turn, one out while the other draws in.
            for(int i=0;i<3;i++){int k=i;ThreePuff(f,"Soul flame",t=>Can(who,t)+axis*(.38f+.16f*k*Breath(who,t))+SZ*(.1f*k*Breath(who,t)),t=>(.27f-.06f*k)*(.62f+.55f*Breath(who,t))*Ease(t,.4f+.05f*k,.6f+.05f*k)*(t>cut?1-Ease(t,cut+.2f,cut+.5f):1)+.001f,k*2.1f+who,ThreeFlare(k),.38f,3.05f);}}
        float Breath(int m,float t)=>Math.Clamp(.5f+.5f*MathF.Sin(t*9+(m==a?0:MathF.PI))+.9f*Crest(Math.Clamp((t-1.56f)/.24f,0,1)),0,1.5f);
        // The cord. Slack at first, straight when linked, and a coal runs along it when a heal is shared.
        Vector3 Cord(float u,float t){var p=Can(a,t)-Mouth(a)*.46f;var q=Can(b,t)-Mouth(b)*.46f;float slack=(1-Ease(t,1.42f,1.58f));float hum=.13f*MathF.Sin((t-1.6f)*52)*MathF.Exp(-MathF.Max(0,t-1.6f)*6)*Ease(t,1.59f,1.61f)*MathF.Sin(u*MathF.PI*2);return p.Lerp(q,u)-SZ*((1.1f*slack+.08f)*4*u*(1-u))+SZ*hum;}
        float gift=2.08f,arrive=2.36f;bool heal=!s.Off&&!s.Miss;var twine=ThreeCarvedSkin(new("8a2a10"),ThreeTrailRed,ThreeTrailGold,.4f);
        float Lump(float u,float t){if(!heal)return 0;float v=0;for(int k=0;k<(s.Improved?2:1);k++){float q=(t-gift-.05f-.08f*k)/.2f;if(q>0&&q<1)v+=MathF.Exp(-MathF.Pow((u-q)/.05f,2));}return v;}
        if(cut>3)ThreeTube(f,"Red cord",44,7,(u,t)=>Cord(u,t),(u,t)=>.05f+.13f*Lump(u,t),twine,.05f,3.05f,0,0);
        else{ThreeTube(f,"Red cord",44,7,(u,t)=>Cord(u,t),(u,t)=>.05f,twine,.05f,cut,0,0);for(int e=0;e<2;e++){int m=e==0?a:b;float sg=e==0?1:-1;var end=ThreeCarvedSkin(new("8a2a10"),ThreeTrailRed,ThreeTrailGold,.4f);ThreeTube(f,"Snapped cord",26,7,(u,t)=>{float h=t-cut;var root=Can(m,t)-Mouth(m)*.46f;float back=1-.55f*Ease(t,cut,cut+.16f);return root+x*(sg*(HcFoot(c,b)-HcFoot(c,a)).Length()*.5f*u*back)+SZ*(.5f*MathF.Sin(u*7-h*24)*u*MathF.Exp(-h*3)-1.6f*h*u);},(u,t)=>.05f,end,cut,3.05f,0,0);}}
        // Before the link: one warm breath each.
        foreach(int m in new[]{a,b}){Slivers(f,HcCrown(c,m)+cam*.2f,Mouth(m),1.1f,7,ThreeTrailGold,1.6f,.12f);Brief(f.Light("Warm breath",HcCrown(c,m)+cam*.4f,1.9f,ThreeTrailGold,Surface.Starburst,.85f),1.6f,.2f);}
        float level=s.Improved?.34f:.46f;if(heal){ThreeGiven(f,c,other,a,gift);for(int k=0;k<(s.Improved?2:1);k++){int q=k;ThreePuff(f,"Shared coal",t=>Cord(Math.Clamp((t-gift-.05f-.08f*q)/.2f,0,1),t),t=>.2f*Ease(t,gift,gift+.06f)*(1-Ease(t,arrive+.02f+.08f*q,arrive+.12f+.08f*q))+.001f,q*2f,ThreeFlare(1),gift,arrive+.24f);}Brief(f.Light("Share arrives",HcCrown(c,b)+cam*.4f,s.Improved?2.9f:2.2f,ThreeTrailGold,Surface.Starburst,.9f),arrive,.22f);}
        else if(s.Miss){ThreeSplitBlow(f,c,a,b,level,cut,3.02f);Slivers(f,Cord(.5f,cut-.01f),x,1.8f,12,ThreeTrailGold,cut,.13f);}

        return 1.14f;
    }

    // ── Kena · the washboard ─────────────────────────────────────────────────
    float ThreeWashboard(Casting c)
    {
        c.Beats(.5f,1.16f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (a,b,other)=ThreeLinked(c);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();float cut=s.Miss?2.16f:9;bool heal=!s.Off&&!s.Miss;
        var mid=(HcFoot(c,a)+HcFoot(c,b))*.5f;var foot=mid-flat*2.0f;Vector3 Sunk(float t)=>-SZ*(4.4f*(1-Ease(t,.03f,.42f))+4.6f*MathF.Pow(Ease(t,2.66f,3.02f),1.4f));var up=(SZ-flat*.34f).Normalized();var front=x.Cross(up).Normalized();
        Vector3 Half(int e,float t){if(t<cut)return Vector3.Zero;float h=t-cut;return x*((e==0?-1f:1f)*1.5f*h)+SZ*(.8f*h-5.0f*h*h);}
        // Wooden frame, ridged glass, a shelf for the soap. Built as two halves so that the fatal blow can part them.
        for(int e=0;e<2;e++){int q=e;float g=e==0?-1:1;var hub=f.Hub(e==0?"Washboard left":"Washboard right",foot);ThreeMove(hub,t=>foot+Sunk(t)+Half(q,t),t=>t<cut?Basis.Identity:new Basis(front,-g*1.6f*(t-cut)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
            P(ThreeSlab(f,"Side post",foot+x*(g*1.05f)+up*1.55f,x,up,ThreeBoxed(.26f,3.1f),.26f,ThreeTrailWood,Surface.Mint,.06f));P(ThreeSpun(f,"Post cap",foot+x*(g*1.05f)+up*3.12f,up,[(0,-.05f),(.19f,0),(.21f,.1f),(.1f,.22f),(0,.24f)],12,ThreeTrailTurq,Surface.Mint));P(ThreeSlab(f,"Head board",foot+x*(g*.48f)+up*2.72f,x,up,ThreeBoxed(.94f,.62f),.2f,new Color("b5713f"),Surface.Mint,.05f));P(ThreeSlab(f,"Lower rail",foot+x*(g*.48f)+up*.42f,x,up,ThreeBoxed(.94f,.26f),.2f,new Color("b5713f"),Surface.Mint,.05f));P(ThreeSlab(f,"Backing",foot+x*(g*.48f)+up*1.48f-front*.05f,x,up,ThreeBoxed(.96f,1.9f),.08f,new Color("2a6fae"),Surface.Mint,.02f));
            for(int i=0;i<10;i++)P(f.Limb("Glass ridge",foot+x*(g*.02f)+up*(.66f+.182f*i)+front*.05f,foot+x*(g*.94f)+up*(.66f+.182f*i)+front*.05f,.14f,i%2==0?new Color("7fd8ff"):new Color("bff0ff"),Surface.Mint));P(ThreeSlab(f,"River mark",foot+x*(g*.48f)+up*2.72f+front*.12f,x,up,[new(-.32f,-.1f),new(-.1f,.06f),new(.1f,-.08f),new(.32f,.08f),new(.32f,.18f),new(.1f,.03f),new(-.1f,.17f),new(-.32f,.01f)],.06f,ThreeTrailTurq,Surface.Mint,.01f));}
        // The soap goes down the ridges and back, twice: once for each trouble the two allies carry.
        float Rub(float t){float v=0;foreach(float at in new[]{1.18f,1.44f})v+=Crest(Math.Clamp((t-at)/.24f,0,1));return v;}var soap=f.Hub("Soap",foot);ThreeMove(soap,t=>foot+up*(2.42f-1.6f*Rub(t))+front*(.24f+.05f*MathF.Sin(t*40)*Rub(t))+x*(.35f*MathF.Sin(t*9)*Rub(t))+Sunk(t)+(t<cut?Vector3.Zero:SZ*(1.6f*(t-cut)-6*(t-cut)*(t-cut))+front*(1.2f*(t-cut))),t=>new Basis(front,.3f*MathF.Sin(t*13)*Rub(t)+(t<cut?0:(t-cut)*9)));On(ThreeSlab(f,"Soap bar",foot,x,up,ThreeBoxed(.78f,.46f),.32f,new Color("fff0a6"),Surface.Mint,.1f),soap).Natural=true;On(ThreeSlab(f,"Soap stamp",foot+front*.17f,x,up,ThreeOval(.4f,.22f,12),.05f,ThreeTrailHide,Surface.Mint,.01f),soap).Natural=true;
        for(int i=0;i<14;i++){int k=i;float born=(i<7?1.24f:1.5f)+.03f*(i%7);float d=((i*5)%9-4)*.2f;ThreePuff(f,"Suds",t=>{float h=MathF.Max(0,t-born);return foot+x*(d*(1+h))+up*(1.5f-.25f*(k%4))+front*(.35f+.5f*h)+SZ*(.5f*h-1.9f*h*h);},t=>(.13f+.05f*(k%3))*Ease(t,born,born+.06f)*(1-Ease(t,born+.3f,born+.62f))+.001f,k*1.9f,ThreeReek(new("a8dcf4"),Colors.White,Colors.White),born,born+.64f);}
        // The river: out of the board's foot to both allies, one unbroken bed. It runs dark, then clear.
        Vector3 Bed(float u,float t){float q=u*2-1;var end=q<0?HcFoot(c,a):HcFoot(c,b);var from=foot+flat*.5f;from.Z=mid.Z;float w=MathF.Abs(q);var p=from.Lerp(end+flat*.35f+x*(q*.25f),w);return p+flat*(.5f*MathF.Sin(w*MathF.PI))+SZ*(.12f+.03f*MathF.Sin(u*30-t*14))-SZ*(.5f*Ease(t,2.7f,2.98f));}
        float gift=2.08f,arrive=2.38f;float Swell(float u,float t){if(!heal)return 0;float q=(t-gift-.04f)/(arrive-gift-.04f);return q<0||q>1?0:MathF.Exp(-MathF.Pow((u-q)/.07f,2));}
        ThreeLoft(f,"Clear river",60,8,(u,v,t)=>{float grow=Ease(t,1.3f,1.6f);float q=(u*2-1)*grow;float uu=(q+1)*.5f;var p=Bed(uu,t);float w=(.34f+.06f*MathF.Sin(uu*17)+.2f*Swell(uu,t))*MathF.Min(1,(1-MathF.Abs(u*2-1))*7+.12f);if(t>cut){float gap=Ease(t,cut,cut+.3f);w*=MathF.Max(0,1-gap*1.2f*(1-MathF.Abs(u*2-1)*.6f));}var along=(Bed(MathF.Min(1,uu+.01f),t)-Bed(MathF.Max(0,uu-.01f),t));along-=SZ*along.Z;var n=SZ.Cross(along.Normalized());float y=(v-.5f)*2;return p+n*(y*w)+SZ*((.16f+.42f*Swell(uu,t))*(1-y*y));},ThreeMatter(new("1c7fd4"),new("5fdcff"),Colors.White,1,.35f,new(18,3),new(2.4f,0),.7f),1.3f,3.0f,0,0);
        string[] ills=["poison","burn","brand","slow"];int n0=0;foreach(int m in new[]{a,b}){for(int j=0;j<2;j++){float at=j==0?1.3f:1.56f;ThreeLifted(f,c,m,ills[n0++],at,j==0?-.55f:.6f);
                // What was washed off runs downstream as a stain and leaves by the outer end.
                int who=m,jj=j;var tone=(n0%2==0)?new Color("8a4a2a"):new Color("6a8a2a");ThreePuff(f,"Stain",t=>Bed(Math.Clamp(.5f+(who==a?-1:1)*.5f*Ease(t,at+.02f,at+.42f),0,1),t)+SZ*.12f-SZ*(.6f*Ease(t,at+.4f,at+.56f)),t=>.2f*Ease(t,at,at+.08f)+.001f,jj*2+who,ThreeReek(tone.Darkened(.4f),tone,tone.Lightened(.3f)),at,at+.58f);}
            Brief(f.Light("Clean",HcChest(c,m)+cam*.6f,2.0f,ThreeTrailMint,Surface.Starburst,.85f),1.6f,.22f);}
        float level=.46f;if(heal){ThreeGiven(f,c,other,a,gift);Slivers(f,HcFoot(c,b)+SZ*.3f+flat*.3f,SX+SZ*.5f,1.5f,9,new Color("9fecff"),arrive,.13f);}
        else if(s.Miss){ThreeSplitBlow(f,c,a,b,level,cut,3.02f);Slivers(f,foot+up*1.6f+front*.2f,up,2.1f,14,new Color("bff0ff"),cut,.14f);}

        return 1.16f;
    }

    // ── Tovan · the rocking bison ────────────────────────────────────────────
    float ThreeRockingBison(Casting c)
    {
        c.Beats(.5f,1.12f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (a,b,other)=ThreeLinked(c);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();float cut=s.Miss?2.16f:9;bool heal=!s.Off&&!s.Miss;float gift=2.08f,arrive=2.36f;
        var mid=(HcFoot(c,a)+HcFoot(c,b))*.5f;var foot=mid-flat*2.1f;Vector3 Sunk(float t)=>-SZ*(4.4f*(1-Ease(t,.03f,.42f))+4.6f*MathF.Pow(Ease(t,2.68f,3.02f),1.4f));var y=(x*.94f+flat*.34f).Normalized();var z=y.Cross(SZ).Normalized();
        // It rocks harder and harder, stops dead at 1.60, is tugged toward the healed ally and plunges at the other one.
        float Rock(float t){float v=.42f*MathF.Sin((t-1.6f)*11.5f)*Ease(t,.42f,.9f)*(1-Ease(t,1.62f,1.9f));if(heal)v+=.5f*Ease(t,gift,gift+.12f)-.95f*MathF.Pow(Math.Clamp((t-gift-.13f)/(arrive-gift-.13f),0,1),1.5f)+.45f*Ease(t,arrive+.02f,arrive+.3f);else if(s.Off)v+=.05f*MathF.Sin((t-1.8f)*5)*Ease(t,1.8f,2.0f);return v;}
        // Turning on a round runner: the pivot is high, so the ground contact rolls along.
        const float round=2.9f;Vector3 Place(float t){float q=Rock(MathF.Min(t,cut));return foot+SZ*round+Sunk(t)-x*(round*q*.35f);}Basis Lean(float t)=>new Basis(z,-Rock(MathF.Min(t,cut)));
        Vector3 Half(int e,float t)=>t<cut?Vector3.Zero:y*((e==0?-1.7f:1.7f)*(t-cut))+SZ*(1.5f*(t-cut)-6.5f*MathF.Pow(t-cut,2));var hide=ThreeTrailHide;var shag=new Color("7a4426");
        for(int e=0;e<2;e++){int q=e;float g=e==0?-1:1;var hub=f.Hub(e==0?"Bison hind half":"Bison fore half",Vector3.Zero);ThreeMove(hub,t=>Place(t)+Half(q,t),t=>Lean(t)*(t<cut?Basis.Identity:new Basis(z,-g*2.6f*(t-cut))));Piece P(Piece p){On(p,hub).Natural=true;return p;}var o=-SZ*(round-1.62f);
            // Turned wooden body, cut clean in the middle. The hump and the shaggy head belong to the fore half.
            if(e==1){P(ThreeSpun(f,"Fore body",o,y,[(0,0),(.52f,0),(.6f,.3f),(.62f,.6f),(.48f,.95f),(.2f,1.12f),(0,1.14f)],18,hide,Surface.Mint));P(f.Ovoid("Bison hump",o+y*.5f+SZ*.42f,y,.86f,1.15f,shag,Surface.Mint));P(f.Ovoid("Bison head",o+y*1.24f+SZ*.12f,(y-SZ*.7f).Normalized(),.72f,.92f,shag,Surface.Mint));P(f.Ovoid("Bison muzzle",o+y*1.5f-SZ*.2f,(y-SZ*.6f).Normalized(),.44f,.42f,hide,Surface.Mint));P(ThreeSpun(f,"Bison beard",o+y*1.28f-SZ*.22f,(-SZ+y*.12f).Normalized(),[(0,-.06f),(.18f,.02f),(.13f,.3f),(0,.58f)],9,shag.Darkened(.25f),Surface.Mint));
                foreach(float n in new[]{-1f,1f}){P(f.Limb("Horn root",o+y*1.12f+SZ*.36f+z*(n*.3f),o+y*1.14f+SZ*.42f+z*(n*.56f),.17f,ThreeTrailBone,Surface.Mint));P(ThreeSpun(f,"Horn tip",o+y*1.14f+SZ*.4f+z*(n*.55f),(SZ+z*(n*.35f)+y*.2f).Normalized(),[(0,-.06f),(.085f,0),(.06f,.24f),(0,.46f)],9,ThreeTrailBone,Surface.Mint));P(f.Ovoid("Bison eye",o+y*1.42f+SZ*.14f+z*(n*.31f),z*n,.15f,.1f,ThreeTrailTurq,Surface.Mint));P(f.Limb("Bridle",o+y*1.62f-SZ*.06f+z*(n*.2f),o+y*.98f+SZ*.3f+z*(n*.38f),.07f,ThreeTrailRed,Surface.Mint));}}
            else{P(ThreeSpun(f,"Hind body",o,-y,[(0,0),(.52f,0),(.5f,.4f),(.46f,.8f),(.28f,1.05f),(0,1.12f)],18,hide.Darkened(.1f),Surface.Mint));P(f.Limb("Bison tail",o-y*1.02f+SZ*.16f,o-y*1.32f-SZ*.12f,.1f,shag,Surface.Mint));P(ThreeSpun(f,"Tail tuft",o-y*1.32f-SZ*.1f,(-SZ-y*.3f).Normalized(),[(0,-.04f),(.12f,.04f),(.1f,.26f),(0,.46f)],8,shag.Darkened(.2f),Surface.Mint));}
            // Blanket, legs and a half of each runner.
            P(ThreeSlab(f,"Saddle blanket",o+y*(g*.23f)+SZ*.52f,y,z,ThreeBoxed(.44f,.94f),.1f,e==0?ThreeTrailRed:ThreeTrailBlue,Surface.Mint,.02f));foreach(float n in new[]{-1f,1f}){P(ThreeSlab(f,"Blanket fall",o+y*(g*.23f)+SZ*.26f+z*(n*.6f),y,(SZ-z*(n*.22f)).Normalized(),[new(-.22f,.28f),new(-.22f,-.3f),new(-.11f,-.44f),new(0,-.3f),new(.11f,-.44f),new(.22f,-.3f),new(.22f,.28f)],.08f,e==0?ThreeTrailRed:ThreeTrailBlue,Surface.Mint,.02f));P(ThreeSlab(f,"Blanket mark",o+y*(g*.23f)+SZ*.28f+z*(n*.66f),y,SZ,ThreeOval(.24f,.24f,4),.05f,ThreeTrailGold,Surface.Mint,.01f));
                var knee=o+y*(g*.72f)-SZ*.2f+z*(n*.34f);Vector3 Rail(float u){float w=u*.62f;return y*(g*round*MathF.Sin(w))-SZ*(round*MathF.Cos(w)-.09f)+z*(n*.5f);}P(f.Limb("Bison leg",knee,Rail(.52f)+SZ*.08f,.24f,hide.Darkened(.18f),Surface.Mint));P(f.Ovoid("Bison hoof",Rail(.52f)+SZ*.1f,SZ,.32f,.22f,ThreeTrailNight,Surface.Mint));for(int i=0;i<7;i++)P(f.Limb("Ash runner",Rail(i/7f),Rail((i+1.12f)/7f),.17f,i%2==0?ThreeTrailWood:new Color("a5673c"),Surface.Mint));P(f.Ovoid("Runner tip",Rail(1.03f),SZ,.28f,.28f,ThreeTrailTurq,Surface.Mint));if(n>0)P(f.Limb("Runner bar",Rail(.86f),Rail(.86f)-z*1.0f,.12f,ThreeTrailGold,Surface.Mint));}}
        // A rein from the bridle to one ally and from the crupper to the other: that is the link.
        foreach(int m in new[]{a,b}){int who=m;float g=m==a?-1:1;Vector3 Tie(float t)=>Place(t)+Half(m==a?0:1,t)+Lean(t)*(-SZ*(round-1.62f)+(m==a?-y*1.02f+SZ*.2f:y*1.58f-SZ*.02f));var hand=HcChest(c,m)+SZ*.1f+x*(-g*.32f)-flat*.1f;Vector3 End(float t){var loose=Tie(t)+x*(g*.3f)-SZ*1.0f+x*(.2f*MathF.Sin(t*8));var p=loose.Lerp(hand,Ease(t,1.22f,1.5f))+SZ*(.8f*Crest(Math.Clamp((t-1.22f)/.28f,0,1)));return t<cut?p.Lerp(loose,Ease(t,2.62f,2.76f)):hand-SZ*(7f*MathF.Pow(t-cut,2));}
            ThreeTube(f,"Braided rein",26,7,(u,t)=>{float slack=t<cut?1-Ease(t,1.46f,1.6f)*(1-Ease(t,2.6f,2.7f)):1;var p=(t<cut?Tie(t):hand+(Tie(cut)-hand)*(1-.6f*Ease(t,cut,cut+.2f))-SZ*(5f*MathF.Pow(t-cut,2))).Lerp(End(t),u);return p-SZ*((.6f*slack+.05f)*4*u*(1-u));},(u,t)=>.05f+(heal?.1f*MathF.Exp(-MathF.Pow((u-(who==a?1-Ease(t,gift,gift+.1f):Ease(t,arrive-.12f,arrive)))/.09f,2))*Ease(t,gift,gift+.03f)*(1-Ease(t,arrive,arrive+.05f)):0),ThreeCarvedSkin(new("8a2a10"),ThreeTrailRed,ThreeTrailGold,.24f),.06f,3.05f,0,0);var loop=f.Hub("Rein loop",Vector3.Zero);ThreeMove(loop,End,t=>new Basis(cam,.3f*MathF.Sin(t*7)));On(f.Ovoid("Rein bead",Vector3.Zero,SZ,.24f,.28f,ThreeTrailTurq,Surface.Mint),loop).Natural=true;}
        // Wind is told by feathers thrown off the runners, never by a drawn ring.
        void Feathers(int m,float at,int n,Color tone){var g=HcFoot(c,m);var from0=foot+x*(m==a?-1.5f:1.5f)+SZ*1.0f;for(int i=0;i<n;i++){int k=i;float go=at-.2f+.02f*i;var from=from0+SZ*(.25f*(k%3));var to=g+x*(.85f*MathF.Cos(k*2.4f))+flat*(.6f*MathF.Sin(k*2.4f))+SZ*(.5f+.35f*(k%4));var hub=f.Hub("Wind feather",from);ThreeMove(hub,t=>{float u=Ease(t,go,go+.24f);float h=MathF.Max(0,t-go-.24f);return from.Lerp(to,u)+SZ*(.7f*4*u*(1-u)-14f*h*h)+(x*(MathF.Cos(k*2.4f+u*4)-MathF.Cos(k*2.4f)))*.4f*u;},t=>new Basis(SZ,k+t*8)*new Basis(x,.7f*MathF.Sin(t*10+k)),t=>t<go?.001f:.9f);On(ThreeSlab(f,"Feather vane",from,x,SZ,[new(0,-.4f),new(.13f,-.12f),new(.14f,.18f),new(0,.42f),new(-.1f,.2f),new(-.12f,-.1f)],.05f,k%2==0?tone:ThreeTrailBone,Surface.Mint,.01f),hub).Natural=true;On(f.Limb("Feather quill",from-SZ*.55f,from+SZ*.3f,.04f,ThreeTrailWood,Surface.Mint),hub).Natural=true;}HcWake(f,"Runner gust",u=>from0.Lerp(HcChest(c,m)+cam*.3f,u)+SZ*(.5f*4*u*(1-u)),at-.2f,.24f,10,.34f,Colors.White,ThreeTrailTurq);}
        foreach(int m in new[]{a,b}){Feathers(m,1.6f,5,ThreeTrailTurq);}HcBurst(c,W(foot+flat*.4f)+c.Centre,1.6f,1.4f,1);
        float level=.4f;if(heal){ThreeGiven(f,c,other,a,gift);Feathers(b,arrive,8,ThreeGood);}
        else if(s.Miss){ThreeSplitBlow(f,c,a,b,level,cut,3.02f);Slivers(f,foot+SZ*1.7f+flat*.6f,SX+SZ*.5f,1.9f,12,ThreeTrailGold,cut,.13f);}

        return 1.12f;
    }

    // ── Eska · the tepee ─────────────────────────────────────────────────────
    float ThreeTepee(Casting c)
    {
        c.Beats(.5f,1.1f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (a,b,other)=ThreeLinked(c);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();float cut=s.Miss?2.16f:9;bool heal=!s.Off&&!s.Miss;float gift=2.08f,arrive=2.4f;
        var mid=(HcFoot(c,a)+HcFoot(c,b))*.5f;float gap=(HcFoot(c,b)-HcFoot(c,a)).Length()*.5f;var o=mid-flat*.45f;float R=gap+1.25f,H=3.7f;var peak=o-flat*.5f+SZ*H;
        // Local angle: 0 is screen right, a quarter turn is straight behind, half a turn is screen left. The front stays open.
        Vector3 Foot(float r)=>o+x*(R*MathF.Cos(r))-flat*(R*.78f*MathF.Sin(r));
        float Down(float t)=>5.0f*MathF.Pow(Ease(t,2.64f,3.02f),1.4f);
        // Five poles drop in one after another and cross at the top.
        for(int i=0;i<5;i++){int k=i;float r=-.12f+i*(MathF.PI+.24f)/4;float at=.12f+.085f*i;var g=Foot(r);var way=(peak-g).Normalized();var hub=f.Hub("Lodge pole",g);float fall=i<2?1:i>2?-1:0;ThreeMove(hub,t=>g+SZ*(5.5f*(1-Ease(t,at,at+.26f)))-SZ*(.2f+Down(t))+(t<cut?Vector3.Zero:-SZ*(2.2f*MathF.Pow(MathF.Max(0,t-cut-.1f),2)*3)),t=>t<cut?Basis.Identity:new Basis(flat,fall*1.5f*Ease(t,cut+.04f,cut+.6f)));
            On(f.Limb("Pole",g,g+way*((peak-g).Length()+.85f),.15f,i%2==0?ThreeTrailWood:new Color("a5673c"),Surface.Mint),hub).Natural=true;On(ThreeSlab(f,"Pole pennant",g+way*((peak-g).Length()+.78f),x,SZ,[new(0,0),new(.5f,.1f),new(0,.24f)],.05f,i%2==0?ThreeTrailRed:ThreeTrailTurq,Surface.Mint,.01f),hub).Natural=true;}
        // One hide is thrown round the poles from the middle outward and is laced shut on both shoulders at 1.60.
        float Rip(float t)=>Ease(t,cut,cut+.5f);
        Vector3 Hide(float u,float v,float t){float open=Ease(t,1.1f,1.58f);float q=(u-.5f)*2;float r=MathF.PI*.5f-q*(MathF.PI*.5f+.12f)*(.06f+.94f*open);float h=v*.86f;var g=Foot(r)+SZ*.05f;var p=g.Lerp(peak,h);p+=(p-(o-flat*.2f)).Normalized()*(.1f+.05f*MathF.Sin(q*26+v*5)*(1-v)-.12f*MathF.Abs(MathF.Sin(q*MathF.PI*2)));float un=1-Ease(t,.62f,1.08f);p+=SZ*(un*(3.6f-p.Z+o.Z)*(.0f+v*.0f))+SZ*(4.2f*(1-Ease(t,.6f,1.0f)));
            if(t>cut){float g2=Rip(t),sg=q<0?-1:1;p+=x*(-sg*(1.5f*g2*(1-MathF.Abs(q)*.4f)))-SZ*(3.4f*g2*g2*(p.Z-o.Z)/H*1.4f);}return p-SZ*Down(t);}
        void Sheet(float u0,float u1,string name){ThreeLoft(f,name,30,18,(u,v,t)=>Hide(u0+(u1-u0)*u,v,t),ThreeCarvedSkin(new("b8743a"),ThreeTrailBark,Colors.White,.14f),.6f,3.05f,0,0);
            // Painted bands: a red hem with teeth and a row of blue hills. They belong to the hide and move with it.
            ThreeLoft(f,name+" hem",60,2,(u,v,t)=>{float uu=u0+(u1-u0)*u;float tooth=.05f+.09f*MathF.Abs(((uu*14)%1)*2-1);var p=Hide(uu,.03f+v*tooth,t);return p+(cam*.07f);},ThreeCarvedSkin(ThreeTrailRed.Darkened(.3f),ThreeTrailRed,ThreeTrailGold,.16f),.6f,3.05f,0,0);ThreeLoft(f,name+" sky",60,2,(u,v,t)=>{float uu=u0+(u1-u0)*u;var p=Hide(uu,.72f+v*(.1f+.04f*MathF.Sin(uu*40)),t);return p+cam*.07f;},ThreeCarvedSkin(ThreeTrailBlue.Darkened(.4f),ThreeTrailBlue,ThreeTrailTurq,.2f),.6f,3.05f,0,0);}
        if(cut<3){Sheet(0,.5f,"Lodge hide right");Sheet(.5f,1,"Lodge hide left");}else Sheet(0,1,"Lodge hide");
        // Seven suns are painted across it. A shared heal walks from the first ally's sun to the second's.
        for(int i=0;i<7;i++){float u=.88f-.76f*i/6f;int k=i;var sun=f.Hub("Painted sun",o);Vector3 At(float t)=>Hide(u,.42f,t)+cam*.1f;float lit=gift+.03f+(arrive-gift-.05f)*k/6f;ThreeMove(sun,At,t=>new Basis(cam,.4f*MathF.Sin(k*2f)),t=>t<.6f?.001f:heal?1+.75f*Crest(Math.Clamp((t-lit+.03f)/.2f,0,1)):1);On(ThreeSlab(f,"Sun face",o,x,SZ,Enumerable.Range(0,16).Select(j=>{float w=j*MathF.PI/8,r=j%2==0?.27f:.16f;return new Vector2(r*MathF.Cos(w),r*MathF.Sin(w));}).ToArray(),.08f,k%2==0?ThreeTrailGold:ThreeTrailRed,Surface.Mint,.02f),sun).Natural=true;On(f.Ovoid("Sun heart",o+cam*.06f,cam,.17f,.08f,ThreeTrailBone,Surface.Mint),sun).Natural=true;if(heal)Brief(f.Light("Sun wakes",At(lit)+cam*.2f,1.1f,ThreeTrailGold,Surface.Starburst,.8f),lit,.14f);}
        Brief(f.Light("Lodge stands",peak+cam*.4f,2.6f,ThreeTrailGold,Surface.Starburst,.9f),1.6f,.2f);foreach(int m in new[]{a,b}){Brief(f.Floor("Sheltered",HcFoot(c,m)+SZ*.06f,2.6f,ThreePale,Surface.Wave,.7f),1.6f,.4f,.3f);}
        float level=.4f;if(heal){ThreeGiven(f,c,other,a,gift);}
        else if(s.Miss){ThreeSplitBlow(f,c,a,b,level,cut,3.02f);Slivers(f,peak-SZ*.4f,SX-SZ*.5f,2.1f,13,ThreeTrailBark,cut,.14f);}

        return 1.1f;
    }

    // ── Huran · the necklace ─────────────────────────────────────────────────
    float ThreeNecklace(Casting c)
    {
        c.Beats(.5f,1.12f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var (a,b,other)=ThreeLinked(c);int id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        // Here the plain film shows the fatal blow and the resisted one a shared heal.
        bool fatal=!s.Off&&!s.Miss,heal=s.Miss;float cut=fatal?2.1f:9,gift=2.08f,arrive=2.38f;Vector3 Hook(int m)=>HcCrown(c,m)+SZ*1.35f-flat*.75f+x*(m==a?-.35f:.35f);var src=HcCrown(c,id)+SZ*2.5f-flat*.7f+x*.4f;
        Vector3 End(int m,float t){var p=src+x*(m==a?-.75f:.75f)+SZ*(4.2f*(1-Ease(t,.03f,.44f)));return p.Lerp(Hook(m),Ease(t,1.12f,1.58f))+SZ*(.05f*MathF.Sin(t*5+m)+9f*MathF.Pow(Ease(t,2.66f,2.99f),1.5f));}
        Vector3 Hang(float u,float t){var p=End(a,t);var q=End(b,t);float sag=1.75f-.15f*Ease(t,1.2f,1.58f)+.16f*MathF.Sin((t-1.6f)*15)*MathF.Exp(-MathF.Max(0,t-1.6f)*5)*Ease(t,1.58f,1.62f);return p.Lerp(q,u)-SZ*(sag*4*u*(1-u))+x*(.05f*MathF.Sin(t*4+u*6));}
        int n=17;for(int i=0;i<n;i++){float u=(i+.5f)/n;if(i==n/2)continue;int k=i;float sg=u<.5f?-1:1;
            // The break starts beside the struck ally, runs along the string and drops the stones on both sides.
            float free=cut+.05f+.3f*u*.6f;var v=x*(sg*(.8f+.25f*(k%3)))+flat*(.9f+.35f*(k%2))+SZ*(1.3f+.4f*(k%3));var hub=f.Hub("Strung stone",Vector3.Zero);float glow=gift+.04f+(arrive-gift-.06f)*u;
            Vector3 Way(float t){if(t<free)return Hang(u,t);float h=t-free;var p=Hang(u,free)+v*h-SZ*(8.5f*h*h);float floor=HcFoot(c,a).Z+.12f;if(p.Z<floor&&t<2.8f){float d=floor-p.Z;p.Z=floor+.2f*MathF.Abs(MathF.Sin(d*4))*MathF.Exp(-d*1.6f);}return p-SZ*(.9f*Ease(t,2.74f,3.0f));}
            ThreeMove(hub,Way,t=>{var way=(Hang(MathF.Min(1,u+.03f),t)-Hang(MathF.Max(0,u-.03f),t)).Normalized();return ThreePointed(way,cam)*(t<free?Basis.Identity:new Basis(SZ,(t-free)*(sg*13)));},t=>heal?1+.55f*Crest(Math.Clamp((t-glow+.05f)/.16f,0,1)):1);Piece P(Piece p){On(p,hub).Natural=true;return p;}
            if(k%4==1)P(ThreeSpun(f,"Bear claw",SY*.1f,(-SY+SX*(.25f*-sg)).Normalized(),[(0,-.12f),(.12f,-.06f),(.13f,.1f),(.09f,.36f),(.03f,.62f),(0,.66f)],9,ThreeTrailBone,Surface.Mint));
            else if(k%4==3){P(f.Ovoid("Turquoise",Vector3.Zero,SX,.4f,.36f,ThreeTrailTurq,Surface.Mint));P(ThreeSpun(f,"Silver cap",SX*.15f,SX,[(.05f,-.04f),(.16f,-.02f),(.13f,.05f),(.05f,.06f)],12,new Color("e6ebf5"),Surface.Mint));P(ThreeSpun(f,"Silver cap",-SX*.15f,-SX,[(.05f,-.04f),(.16f,-.02f),(.13f,.05f),(.05f,.06f)],12,new Color("e6ebf5"),Surface.Mint));}
            else{P(ThreeSpun(f,"Horn tube",-SX*.16f,SX,[(.05f,0),(.12f,.02f),(.09f,.16f),(.12f,.3f),(.05f,.32f)],12,k%2==0?ThreeTrailRed:ThreeTrailNight.Lightened(.2f),Surface.Mint));}}
        // In the middle hangs a dark gorget with a pale line where it will part.
        for(int e=0;e<2;e++){float g=e==0?-1:1;int m=e==0?a:b;var hub=f.Hub("Half gorget",Vector3.Zero);float part=cut+.16f;Vector3 Rest(float t)=>Hang(.5f,t)-SZ*.42f;var to=HcChest(c,m)+cam*.6f+SZ*.2f;Vector3 Way(float t){if(t<part)return Rest(t);var from=Rest(part);float u=Ease(t,part,part+.2f);var p=from.Lerp(to,u)+SZ*(.7f*4*u*(1-u));float h=MathF.Max(0,t-part-.26f);return p-SZ*(8f*h*h)+flat*(.8f*h);}ThreeMove(hub,Way,t=>new Basis(cam,t<part?.12f*MathF.Sin(t*5):-g*(5*(t-part))),t=>1.1f);Piece P(Piece p){On(p,hub).Natural=true;return p;}var y=SZ;
            P(ThreeSlab(f,"Gorget half",x*(g*.02f),x,y,e==1?[new(0,.42f),new(.36f,.46f),new(.62f,.24f),new(.56f,-.16f),new(.3f,-.46f),new(0,-.62f),new(.09f,-.3f),new(-.05f,-.06f),new(.07f,.18f)]:[new(0,.42f),new(.07f,.18f),new(-.05f,-.06f),new(.09f,-.3f),new(0,-.62f),new(-.3f,-.46f),new(-.56f,-.16f),new(-.62f,.24f),new(-.36f,.46f)],.22f,ThreeTrailNight,Surface.Mint,.06f));P(ThreeSlab(f,"Gorget rim",x*(g*.38f)+cam*.1f,x,y,[new(-.05f*g,.34f),new(.16f*g,.18f),new(.12f*g,-.12f),new(-.1f*g,-.36f),new(-.05f*g,-.2f),new(.03f*g,-.06f),new(.05f*g,.12f)],.1f,ThreeTrailTurq,Surface.Mint,.02f));P(f.Ovoid("Gorget eye",x*(g*.18f)+cam*.13f+SZ*.1f,cam,.17f,.1f,ThreeTrailGold,Surface.Mint));}
        ThreeTube(f,"Necklace string",50,5,(u,t)=>Hang(u,t),(u,t)=>t>cut&&u<Math.Clamp((t-cut)/.16f,0,1)?.0005f:.035f,ThreeCarvedSkin(new("4a2a1a"),ThreeTrailHide,ThreeTrailBone,.12f),.04f,fatal?cut+.17f:3.05f,0,0);foreach(int m in new[]{a,b}){int who=m;var knot=f.Hub("End feather",Vector3.Zero);ThreeMove(knot,t=>End(who,t),t=>new Basis(cam,.2f*MathF.Sin(t*6+who)));On(f.Ovoid("End knot",Vector3.Zero,SZ,.24f,.24f,ThreeTrailRed,Surface.Mint),knot).Natural=true;foreach(float e in new[]{-.3f,.25f})On(ThreeSlab(f,"End plume",SZ*.05f,(SZ+x*e).Normalized(),x,[new(0,-.05f),new(.3f,-.11f),new(.66f,0),new(.3f,.11f),new(0,.05f)],.05f,e<0?ThreeTrailBone:ThreeTrailBlue,Surface.Mint,.01f),knot).Natural=true;}
        foreach(int m in new[]{a,b}){Slivers(f,HcCrown(c,m)+cam*.2f,SX-SZ*.5f,1.2f,7,ThreeTrailMint,1.6f,.12f);Brief(f.Light("Mended first",HcChest(c,m)+cam*.6f,2f,ThreeTrailTurq,Surface.Starburst,.85f),1.6f,.2f);}
        float level=.4f;if(fatal){float mend=cut+.38f;ThreeSplitBlow(f,c,a,b,level,cut,3.02f,mend);Slivers(f,Hang(.1f,cut-.01f),x,1.8f,12,ThreeTrailTurq,cut+.02f,.13f);Slivers(f,Hang(.5f,cut-.01f)-SZ*.4f,SX-SZ*.5f,2.0f,12,ThreeTrailGold,cut+.16f,.14f);foreach(int m in new[]{a,b}){Brief(f.Light("Kept alive",HcChest(c,m)+cam*.6f,2.6f,ThreeGood,Surface.Starburst,.95f),mend,.24f);}}
        else if(heal){ThreeGiven(f,c,other,a,gift);}

        return 1.12f;
    }
}
