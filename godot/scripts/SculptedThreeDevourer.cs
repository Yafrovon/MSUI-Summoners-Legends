using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Arcane Devourer. It eats time, and what it eats comes out of old amusements: teeth on feet, a straw, a music
// box, a sweet machine. Five books feed on the turns a foe's own skill takes off its rest.
public partial class Valley
{
    static readonly Color ThreeDevViolet=new("8b62ff"),ThreeDevDeep=new("2e1d66"),ThreeDevCyan=new("72e2ff"),ThreeDevPink=new("ff72d2"),ThreeDevCream=new("fff2d8"),ThreeDevGold=new("ffc84a"),ThreeDevMint=new("66e6a4"),ThreeDevRed=new("f0503c");

    static void ThreeCastsDevourer(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Arcane Devourer:1:Arc Bite"]=((v,c)=>v.ThreeChatteringTeeth(c),.09f,CastMode.Stand);
        t["catalog:Arcane Devourer:2:Siphon"]=((v,c)=>v.ThreeBendyStraw(c),.08f,CastMode.Stand);
        t["catalog:Arcane Devourer:2:Fray"]=((v,c)=>v.ThreeSeamRipper(c),.08f,CastMode.Stand);
        t["book:Luxis"]=((v,c)=>v.ThreeMusicBox(c),.03f,CastMode.Stand);
        t["book:Rune"]=((v,c)=>v.ThreeBoxingGlove(c),.12f,CastMode.Stand);
        t["book:Vint"]=((v,c)=>v.ThreeSweetMachine(c),.03f,CastMode.Stand);
        t["book:Lazuli"]=((v,c)=>v.ThreeNestingDolls(c),.03f,CastMode.Stand);
        t["book:Noct"]=((v,c)=>v.ThreeMetronome(c),.03f,CastMode.Stand);
    }
    // The foe's skill takes turns off its own rest. The foe keeps its sign; the Devourer eats the time that went missing.
    void ThreeTimeEaten(Sculpt f,Casting c,float go,float gone,Func<float,Vector3> into)
    {
        int foe=ThreeStudy!.Foes[0];var at=HcCrown(c,foe)+SZ*1.55f;
        ThreeEssence(f,c,"rest",go-.06f,gone,t=>{float q=MathF.Pow(Math.Clamp((t-go)/(gone-go),0,1),1.4f);return at.Lerp(into(t),q)+SZ*(1.0f*4*q*(1-q));},t=>.8f*Ease(t,go-.06f,go+.03f)*(1-.55f*Ease(t,go+.1f,gone)));
        HcWake(f,"Eaten time",u=>at.Lerp(into(go+(gone-go)*u),u)+SZ*(1.0f*4*u*(1-u)),go,gone-go,14,.42f,ThreeDevViolet,ThreeDevCyan);
    }
    // Allies from left to right in the picture.
    int[] ThreeAcross(Casting c,int[] ids){var x=SZ.Cross(HcCam(c));return ids.OrderBy(m=>HcFoot(c,m).Dot(x)).ToArray();}

    // ── Arc Bite · the chattering teeth ──────────────────────────────────────
    float ThreeChatteringTeeth(Casting c)
    {
        c.Beats(.3f,.44f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();
        // It hops over on its own two feet and bites from the side, so the whole set of teeth is in the picture.
        var fwd=(x*.8f+flat*.6f).Normalized();var side=SZ.Cross(fwd).Normalized();var dir=W(K9Dir(c));dir=(dir-SZ*dir.Z).Normalized();var from=HcFoot(c,c.Who.Id)+dir*1.6f+SZ*.95f;var at=HcFoot(c,m)-fwd*.62f+flat*.25f+SZ*1.05f;
        Vector3 Way(float t){float q=Ease(t,.26f,.68f);var p=from.Lerp(at,q)+SZ*(.75f*MathF.Abs(MathF.Sin(q*MathF.PI*3))*(1-.3f*q)-3.2f*(1-Ease(t,.02f,.2f)));
            float arc=Ease(t,.72f,.96f);if(s.Miss)return p-fwd*(1.15f*arc)+SZ*(.7f*Crest(arc)-3.6f*MathF.Pow(Ease(t,1.35f,1.82f),1.6f));
            return p+flat*(.34f*Crest(arc))-SZ*(3.6f*MathF.Pow(Ease(t,1.5f,1.84f),1.6f));}
        float Gape(float t)=>t<.68f?.2f+.24f*MathF.Abs(MathF.Sin(t*38)):t<.73f?Mathf.Lerp(.72f,.03f,Ease(t,.68f,.73f)):s.Miss?.2f+.3f*MathF.Abs(MathF.Sin(t*36))*(1-Ease(t,1.1f,1.4f)):.03f+.09f*MathF.Abs(MathF.Sin(t*26))*Ease(t,.98f,1.04f)*(1-Ease(t,1.35f,1.5f));
        var hub=f.Hub("Chattering teeth",from);ThreeMove(hub,Way,t=>new Basis(SZ,(s.Miss?-.5f:.85f)*Ease(t,.73f,.96f))*new Basis(fwd,.12f*MathF.Sin(t*30)*(1-Ease(t,.7f,.74f))),t=>.25f+.75f*Ease(t,.02f,.2f));
        var hinge=from-fwd*.52f;foreach(int e in new[]{1,-1}){int k=e;var jaw=On(f.Hub(e>0?"Upper jaw":"Lower jaw",hinge),hub);jaw.Animate=(p,t)=>{p.Node.Position=hinge-from;p.Node.Basis=new Basis(side,-k*Gape(t)*(k>0?1:.55f));};Piece J(Piece p){On(p,jaw).Natural=true;return p;}
            Vector3 Shoe(float a,float wide)=>from+fwd*(-.12f+(.72f*wide)*MathF.Cos(a))+side*(.66f*wide*MathF.Sin(a));
            for(int i=0;i<13;i++){float a=(i-6)*.3f;var o=fwd*MathF.Cos(a)+side*MathF.Sin(a);J(f.Ovoid("Gum",Shoe(a,1)+SZ*(.38f*e),SZ.Cross(o),.36f,.42f,i%2==0?ThreeDevPink:new Color("ff8fd8"),Surface.Mint));}
            for(int i=0;i<9;i++){float a=(i-4)*.42f;var o=(fwd*MathF.Cos(a)+side*MathF.Sin(a)).Normalized();var w=SZ.Cross(o);float half=i is 3 or 4 or 5?.15f:.13f,tall=i==4?.36f:i is 2 or 6?.4f:.32f;bool gold=e>0&&i==6;
                J(ThreeSlab(f,"Tooth",Shoe(a,1.04f)+SZ*(.24f*e),w,SZ*-e,[new(-half,-.08f),new(half,-.08f),new(half*1.05f,tall*.7f),new(half*.6f,tall),new(-half*.6f,tall),new(-half*1.05f,tall*.7f)],.17f,gold?ThreeDevGold:ThreeDevCream,Surface.Mint,.05f));}
            J(ThreeSlab(f,"Jaw plate",from-fwd*.08f+SZ*(.54f*e),fwd,side,ThreeOval(1.3f,1.2f,16),.12f,ThreeDevViolet,Surface.Mint,.04f));}
        // Two round boots and a brass key that runs down as it goes.
        foreach(float e in new[]{-1f,1f}){float k=e;var leg=On(f.Hub("Boot",from),hub);leg.Animate=(p,t)=>p.Node.Position=SZ*(.16f*MathF.Max(0,MathF.Sin(t*24+k*1.6f))*(1-Ease(t,.68f,.74f)))+fwd*(.14f*MathF.Sin(t*24+k*1.6f)*(1-Ease(t,.68f,.74f)));On(f.Limb("Shin",from+side*(.3f*e)-SZ*.55f,from+side*(.3f*e)-SZ*.86f,.13f,ThreeDevGold,Surface.Mint),leg).Natural=true;On(f.Ovoid("Boot",from+side*(.3f*e)+fwd*.12f-SZ*.88f,fwd,.32f,.56f,ThreeDevDeep.Lightened(.12f),Surface.Mint),leg).Natural=true;}
        var pin=from-fwd*.62f+flat*.1f;var key=On(f.Hub("Key",pin),hub);key.Animate=(p,t)=>{p.Node.Position=pin-from;p.Node.Basis=new Basis(fwd,-t*9+2.6f*Ease(t,.72f,1.2f));};On(f.Limb("Key shaft",pin+fwd*.2f,pin-fwd*.34f,.1f,ThreeDevGold,Surface.Mint),key).Natural=true;foreach(float e in new[]{-1f,1f})On(ThreeSpun(f,"Key bow",pin-fwd*.42f+SZ*(.2f*e),side,[(.09f,-.05f),(.2f,-.04f),(.2f,.04f),(.09f,.05f),(.09f,-.05f)],14,ThreeDevGold,Surface.Mint),key).Natural=true;
        // The bite is dragged round the foe and leaves one curved cut of light behind it.
        var heart=HcChest(c,m)+cam*.35f-SZ*.25f;HcBurst(c,HcWorld(m,.2f),.72f,3.2f,1);
        if(!s.Miss){ThreeLoft(f,"Sheared arc",34,5,(u,v,t)=>{float h=Ease(t,.72f,.94f),l=Ease(t,.9f,1.2f);float a=Mathf.Lerp(l,h,u)*3.3f-2.5f;float w=.34f*MathF.Sin(MathF.PI*Math.Clamp(u,.01f,.99f))*(1-Ease(t,1.06f,1.24f));return heart+(x*MathF.Cos(a)+flat*MathF.Sin(a))*(1.12f+(v-.5f)*w*.6f)+SZ*((v-.5f)*w+.25f*MathF.Sin(a));},ThreeMatter(ThreeDevViolet,ThreeDevCyan,Colors.White,.98f,1.1f,new(8,2),new(-3,0),.6f,.1f),.72f,1.24f,0,0);}
        else ThreeShrug(f,c,m,1.0f,1.82f);
        Slivers(f,heart,-fwd+SZ*.6f,1.7f,11,ThreeDevCyan,.73f,.12f);
        return .44f;
    }

    // ── Siphon · the bendy straw ─────────────────────────────────────────────
    float ThreeBendyStraw(Casting c)
    {
        c.Beats(.34f,.74f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);int m=c.Marks[0],id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var mouth=HcChest(c,id)+cam*.55f+SZ*.35f;var hit=HcChest(c,m)+cam*.35f+SZ*.1f;
        // One long straw with a pleated elbow. It slides out of the mouth, over the field and into the foe, and is drawn back the same way.
        var elbow=mouth.Lerp(hit,.24f)+SZ*2.5f;Vector3 Line(float u){if(u<.3f){float q=u/.3f;return mouth.Lerp(elbow-SZ*.35f,q);}if(u<.44f){float q=(u-.3f)/.14f;var a=elbow-SZ*.35f;var b=elbow+(hit-elbow).Normalized()*.9f;return a*(1-q)*(1-q)+(elbow+SZ*.3f)*(2*q*(1-q))+b*q*q;}{float q=(u-.44f)/.56f;return (elbow+(hit-elbow).Normalized()*.9f).Lerp(hit,q);}}
        float Out(float t)=>Mathf.Lerp(.16f,1,.32f*Ease(t,.04f,.34f)+.68f*MathF.Pow(Ease(t,.72f,1.05f),1.3f))*(1-Ease(t,1.94f,2.34f));
        // The straw keeps its own length: what shows is its front part, so the elbow bends as it passes.
        Vector3 Way(float u,float t)=>Line(u*Out(t));float Lump(float at,float t){if(t<1.08f||t>1.92f)return 0;float r=0;for(int j=0;j<4;j++){float p=1-(t-1.08f-.13f*j)/.44f;if(p is >-.05f and <1.05f)r+=MathF.Exp(-MathF.Pow((at-p)/.045f,2));}return r;}
        float Thick(float u,float t){float at=u*Out(t);float pleat=at is >.29f and <.45f?.055f*MathF.Abs(MathF.Sin((at-.29f)*MathF.PI/.16f*7)):0;return .19f+pleat+.17f*Lump(at,t);}
        ThreeTube(f,"Straw",110,12,(u,t)=>Way(u,t),Thick,ThreeMatter(new("d8c8ff"),new("fff6ea"),Colors.White,1,.3f,new(2,8),Vector2.Zero,.9f),0,2.38f,0,0);
        // Two stripes wind round it. They ride the wall, swelling with it.
        for(int j=0;j<2;j++){int k=j;ThreeTube(f,"Straw stripe",150,6,(u,t)=>{var p=Way(u,t);var d=(Way(Math.Min(1,u+.01f),t)-Way(Math.Max(0,u-.01f),t)).Normalized();var n=d.Cross(cam).Normalized();var b=d.Cross(n).Normalized();float a=u*Out(t)*62+k*MathF.PI;return p+(n*MathF.Cos(a)+b*MathF.Sin(a))*(Thick(u,t)*.86f);},(u,t)=>.085f,ThreeMatter(k==0?new("7a1f8a"):new("1c4cc8"),k==0?ThreeDevPink:new("4a8cff"),Colors.White,1,.4f,new(2,20),Vector2.Zero,.86f),0,2.38f,0,0);}
        // Light goes down the inside, in gulps. The walls bulge round each one.
        for(int j=0;j<4;j++){int k=j;ThreeTurn(f,"Gulp of light",14,9,t=>{float q=Math.Clamp((t-1.08f-.13f*k)/.44f,0,1);return Line(1-q)+cam*.02f;},_=>Basis.Identity,(u,v,t)=>{float q=(t-1.08f-.13f*k)/.44f;float a=v*MathF.PI,w=.41f*Ease(q,0,.1f)*(1-Ease(q,.93f,1f))+.001f;return (w*MathF.Sin(a),-w*MathF.Cos(a));},ThreeMatter(new("2a5ae0"),ThreeDevCyan,Colors.White,.9f,1.2f,new(3,3),new(0,-3),.6f),1.08f+.13f*k,1.53f+.13f*k,0,0);Brief(f.Light("Swallow",mouth+cam*.4f,1.5f,ThreeDevCyan,Surface.Starburst,.8f),1.51f+.13f*k,.14f);}
        HcBurst(c,HcWorld(m),1.05f,3.8f,2);Slivers(f,hit,(mouth-hit).Normalized()+SZ*.5f,1.8f,12,ThreeDevPink,1.06f,.13f);
        return .74f;
    }

    // ── Fray · the seam ripper ───────────────────────────────────────────────
    float ThreeSeamRipper(Casting c)
    {
        c.Beats(.36f,.62f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=cam.Cross(x).Normalized();var pad=HcChest(c,m)+cam*.75f+SZ*.12f;
        // The foe's boon is a patch sewn over its chest. The ripper opens one seam from top to bottom, then goes in behind it.
        float Off(float t)=>MathF.Max(0,t-1.07f);var patch=f.Hub("Sewn patch",pad);ThreeMove(patch,t=>{float g=Off(t);return pad+x*(1.25f*(1-MathF.Exp(-g*4)))+cam*(.5f*Ease(t,1.07f,1.4f))-SZ*(4.4f*g*g);},t=>new Basis(y,-.85f*Ease(t,.84f,1.06f)-1.6f*Off(t))*new Basis(cam,-1.3f*Off(t)),t=>Ease(t,.03f,.2f));Piece P(Piece p){On(p,patch).Natural=true;return p;}
        P(ThreeSlab(f,"Patch cloth",pad,x,y,[new(-.8f,-.84f),new(-.3f,-.9f),new(.3f,-.84f),new(.84f,-.88f),new(.88f,-.2f),new(.82f,.4f),new(.86f,.88f),new(.2f,.84f),new(-.4f,.9f),new(-.86f,.84f),new(-.82f,.1f)],.12f,ThreeDevGold,Surface.Mint,.04f));P(ThreeSlab(f,"Patch field",pad+cam*.08f,x,y,ThreeBoxed(1.3f,1.36f),.07f,new Color("3f6ad8"),Surface.Mint,.03f));
        P(ThreeSlab(f,"Patch star",pad+cam*.15f,x,y,Enumerable.Range(0,10).Select(i=>new Vector2(MathF.Sin(i*MathF.PI/5)*(i%2==0?.52f:.23f),MathF.Cos(i*MathF.PI/5)*(i%2==0?.52f:.23f))).ToArray(),.1f,ThreeDevCream,Surface.Mint,.03f));for(int i=0;i<5;i++)P(f.Limb("Far stitch",pad+x*.88f+y*(-.66f+.33f*i)+cam*.08f-x*.14f,pad+x*.88f+y*(-.6f+.33f*i)+cam*.08f+x*.12f,.08f,ThreeDevRed,Surface.Mint));
        float Cut(int i)=>.76f+.045f*i;for(int i=0;i<6;i++){int k=i;var o=pad-x*.84f+y*(.7f-.28f*i)+cam*.1f;var st=f.Hub("Near stitch",o);ThreeMove(st,t=>{float g=MathF.Max(0,t-Cut(k));return o+(-x*(1.1f+.2f*k)+cam*.6f)*(1-MathF.Exp(-g*4))+SZ*(1.3f*g-4.6f*g*g);},t=>new Basis(cam,MathF.Max(0,t-Cut(k))*(9+k)),t=>Ease(t,.03f,.2f)*(t>Cut(k)+.7f?.001f:1));On(f.Limb("Stitch",o-x*.17f,o+x*.17f-y*.05f,.1f,ThreeDevRed,Surface.Mint),st).Natural=true;}
        // The ripper: a turned handle, a steel fork, a red bead on the short prong.
        var dir=W(K9Dir(c));var rest=HcCrown(c,c.Who.Id)+SZ*.9f+dir*.9f;var top=pad-x*.88f+y*.92f+cam*.16f;var low=pad-x*.88f-y*.86f+cam*.16f;var stab=HcChest(c,m)+cam*.2f;var lean=(x*.75f-y*.62f-cam*.25f).Normalized();
        Vector3 Tip(float t){var p=rest-SZ*(4f*(1-Ease(t,.02f,.3f)));if(t<.74f)return p.Lerp(top,Ease(t,.42f,.74f))+SZ*(1.0f*Crest(Ease(t,.42f,.74f)));if(t<1.0f)return top.Lerp(low,Ease(t,.76f,.99f));if(t<1.05f)return low.Lerp(stab,Ease(t,1.0f,1.05f));return stab-lean*(1.3f*Ease(t,1.36f,1.6f))-SZ*(5.4f*MathF.Pow(Ease(t,1.62f,2.3f),1.7f));}
        var hub=f.Hub("Seam ripper",rest);Basis Pose(float t){float q=Ease(t,.98f,1.05f);return new Basis(cam,-.75f*(1-Ease(t,.42f,.74f))+.4f*q-.5f*Ease(t,1.5f,2.1f));}ThreeMove(hub,Tip,Pose,t=>.2f+.8f*Ease(t,.02f,.26f));Piece R(Piece p){On(p,hub).Natural=true;return p;}
        var back=-lean;var wing=cam.Cross(lean).Normalized();
        R(ThreeSlab(f,"Long prong",rest,back,wing,[new(0,0),new(.36f,.09f),new(.95f,.13f),new(1.0f,-.05f),new(.62f,-.11f),new(.46f,-.02f)],.1f,new Color("cfe4ff"),Surface.Mint,.03f));R(f.Limb("Short prong",rest+back*.95f+wing*.04f,rest+back*.5f-wing*.3f,.12f,new Color("cfe4ff"),Surface.Mint));R(f.Ovoid("Red bead",rest+back*.46f-wing*.33f,cam,.26f,.26f,ThreeDevRed,Surface.Mint));
        R(ThreeSpun(f,"Collar",rest+back*.92f,back,[(0,0),(.17f,0),(.2f,.1f),(.15f,.24f),(.19f,.34f),(0,.36f)],14,ThreeDevGold,Surface.Mint));R(ThreeSpun(f,"Handle",rest+back*1.24f,back,[(0,0),(.17f,0),(.24f,.16f),(.17f,.34f),(.26f,.7f),(.3f,1.15f),(.22f,1.5f),(.12f,1.62f),(0,1.66f)],16,ThreeDevViolet,Surface.Mint));for(int i=0;i<3;i++)R(ThreeSpun(f,"Handle ring",rest+back*(1.95f+.2f*i),back,[(.25f,-.03f),(.33f,0),(.25f,.03f)],16,i==1?ThreeDevCyan:ThreeDevGold,Surface.Mint));
        // The long red thread comes out of the seam and curls away after the patch.
        ThreeTube(f,"Pulled thread",44,6,(u,t)=>{float g=Off(t);float a=u*17-t*5;var o=pad-x*(.8f+.55f*u*Ease(t,.8f,1.2f))+y*(.8f-1.6f*u*Ease(t,.76f,1.02f))+cam*.2f;return o+(x*MathF.Cos(a)+cam*MathF.Sin(a))*(.3f*u*Ease(t,.95f,1.25f))+x*(.7f*(1-MathF.Exp(-g*3)))-SZ*(3.9f*g*g);},(u,t)=>.045f*Ease(t,.76f,.8f)+.001f,ThreeMatter(new("8a1410"),ThreeDevRed,new("ffc0a8"),1,.3f,new(2,30),Vector2.Zero,.86f),.76f,2.3f,0,0);
        ThreeLifted(f,c,m,"buff",.98f,-.02f);HcBurst(c,HcWorld(m),1.05f,3.8f,2);Slivers(f,pad,cam*.4f+SZ*.6f-x*.4f,1.9f,12,ThreeDevGold,1.06f,.13f);
        return .62f;
    }

    // ── Luxis · the music box ────────────────────────────────────────────────
    float ThreeMusicBox(Casting c)
    {
        c.Beats(.62f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();var row=ThreeAcross(c,c.Marks);var (mid,_,_)=ThreeRank(c,c.Marks);
        var foot=mid-flat*2.9f+x*.2f;Vector3 Place(float t)=>foot-SZ*(4.6f*(1-Ease(t,.03f,.5f))+4.8f*MathF.Pow(Ease(t,2.56f,3.02f),1.4f));var hub=f.Hub("Music box",foot);ThreeMove(hub,Place);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // A lacquered box on ball feet. Its works lie open to us: a pinned brass drum and a steel comb.
        var body=foot+SZ*.95f;P(ThreeSlab(f,"Box side",body,x,SZ,[new(-1.5f,-.55f),new(-1.35f,-.66f),new(1.35f,-.66f),new(1.5f,-.55f),new(1.5f,.4f),new(-1.5f,.4f)],1.9f,ThreeDevRed.Darkened(.18f),Surface.Mint,.09f));P(ThreeSlab(f,"Gold band",body+SZ*.36f,x,flat,ThreeBoxed(3.12f,2.02f),.14f,ThreeDevGold,Surface.Mint,.05f));P(ThreeSlab(f,"Gold skirt",body-SZ*.56f,x,flat,ThreeBoxed(3.1f,2.0f),.14f,ThreeDevGold,Surface.Mint,.05f));foreach(float a in new[]{-1f,1f})foreach(float b in new[]{-1f,1f})P(f.Ovoid("Ball foot",foot+x*(1.25f*a)+flat*(.75f*b)+SZ*.17f,SZ,.38f,.36f,ThreeDevGold,Surface.Mint));
        for(int i=0;i<3;i++)P(ThreeSlab(f,"Inlaid flame",body+flat*.97f+x*((i-1)*.92f)-SZ*.08f,x,SZ,[new(0,-.36f),new(.24f,-.1f),new(.2f,.1f),new(.08f,.02f),new(.02f,.36f),new(-.14f,.08f),new(-.24f,-.1f)],.07f,i==1?ThreeDevGold:ThreeDevCream,Surface.Mint,.02f));
        var barrel=body+SZ*.62f+flat*.3f;var drum=On(f.Hub("Pinned drum",barrel),hub);float Turn(float t)=>7.5f*MathF.Max(0,t-1.0f)-2.4f*MathF.Max(0,t-2.2f);drum.Animate=(p,t)=>{p.Node.Position=barrel-foot;p.Node.Basis=new Basis(x,Turn(t));};On(ThreeSpun(f,"Drum",barrel-x*1.05f,x,[(0,0),(.36f,0),(.4f,.05f),(.4f,2.05f),(.36f,2.1f),(0,2.1f)],22,ThreeDevGold,Surface.Mint),drum).Natural=true;for(int i=0;i<30;i++){float a=i*2.4f;var o=SZ*MathF.Cos(a)+flat*MathF.Sin(a);On(f.Limb("Drum pin",barrel+x*(-.94f+.065f*i)+o*.38f,barrel+x*(-.94f+.065f*i)+o*.52f,.075f,ThreeDevDeep,Surface.Mint),drum).Natural=true;}
        for(int i=0;i<12;i++){int k=i;var root=body+SZ*.55f-flat*.78f+x*(-.93f+.17f*i);var tine=On(f.Hub("Comb tine",root),hub);tine.Animate=(p,t)=>{p.Node.Position=root-foot;p.Node.Basis=new Basis(x,t<1.05f||t>2.5f?0:.2f*MathF.Max(0,MathF.Sin(t*16+k*2.3f)));};On(ThreeSlab(f,"Tine",root+flat*(.36f-.012f*i),x,flat,ThreeBoxed(.13f,.78f-.024f*i),.07f,new Color("d8ecff"),Surface.Mint,.02f),tine).Natural=true;}
        // The lid stands up behind and holds a small dancer of fire over the drum.
        var hinge=body+SZ*.44f-flat*.95f;var lid=On(f.Hub("Box lid",hinge),hub);lid.Animate=(p,t)=>{p.Node.Position=hinge-foot;p.Node.Basis=new Basis(x,-1.75f*Ease(t,.92f,1.12f)+1.75f*Ease(t,2.36f,2.54f));};On(ThreeSlab(f,"Lid",hinge+flat*.95f+SZ*.14f,x,flat,[new(-1.5f,-.95f),new(1.5f,-.95f),new(1.5f,.8f),new(1.3f,.95f),new(-1.3f,.95f),new(-1.5f,.8f)],.22f,ThreeDevRed.Darkened(.1f),Surface.Mint,.07f),lid).Natural=true;On(ThreeSlab(f,"Lid glass",hinge+flat*.95f+SZ*.01f,x,flat,ThreeBoxed(2.5f,1.4f),.06f,ThreeDevGold,Surface.Mint,.03f),lid).Natural=true;On(ThreeSlab(f,"Lid crest",hinge+flat*.95f+SZ*.28f,x,flat,ThreeOval(1.1f,.8f,18),.08f,ThreeDevGold,Surface.Mint,.03f),lid).Natural=true;
        for(int i=0;i<7;i++){int k=i;ThreePuff(f,"Fire dancer",t=>{float a=t*7;return Place(t)+(barrel-foot)+SZ*(.62f+.24f*k)+(x*MathF.Cos(a+k*.7f)+flat*MathF.Sin(a+k*.7f))*(k<4?.1f*k:.42f-.1f*(k-4));},t=>(k==6?.2f:.34f-.03f*k)*Ease(t,1.04f+.02f*k,1.26f+.02f*k)*(1-Ease(t,2.22f,2.42f))+.001f,k*1.7f,ThreeFlare(k),1.04f,2.44f);}
        // The eaten time drops in at the side as a crank, and the works begin.
        var slot=barrel+x*1.75f+SZ*.15f;ThreeTimeEaten(f,c,.5f,.94f,t=>Place(t)+(slot-foot));var crank=On(f.Hub("Crank",slot),hub);crank.Animate=(p,t)=>{p.Node.Position=slot-foot;p.Node.Basis=new Basis(x,Turn(t)*1.3f).Scaled(Vector3.One*Math.Max(.001f,Ease(t,.9f,1.0f)));};void K(Piece p)=>On(p,crank).Natural=true;K(f.Limb("Crank axle",slot-x*.55f,slot+x*.1f,.14f,ThreeDevGold,Surface.Mint));K(f.Limb("Crank arm",slot+x*.1f,slot+x*.1f+SZ*.5f,.14f,ThreeDevGold,Surface.Mint));K(f.Limb("Crank grip",slot+x*.1f+SZ*.5f,slot+x*.5f+SZ*.5f,.2f,ThreeDevCream,Surface.Mint));
        // Three modelled notes, each a different one, go down to the wounded.
        for(int i=0;i<row.Length;i++){int m=row[i],k=i;float land=1.6f+.07f*i,go=land-.44f;var a0=barrel+SZ*.4f+x*((i-1)*.6f);var to=HcChest(c,m)+cam*.45f+SZ*.1f;var arc=HcLob(a0,to,1.7f);var note=f.Hub("Note",a0);ThreeMove(note,t=>arc(MathF.Pow(Math.Clamp((t-go)/.44f,0,1),1.15f))-SZ*(2.6f*MathF.Pow(Ease(t,land+.16f,land+.5f),1.5f)),t=>new Basis(cam,.35f*MathF.Sin(t*14+k)),t=>Ease(t,go-.02f,go+.1f)*(t>land+.5f?.001f:1));void N(Piece p)=>On(p,note).Natural=true;var tone=k==0?ThreeDevGold:k==1?new Color("ff9a5a"):ThreeDevCream;
            var nx=SZ.Cross(cam).Normalized();N(f.Ovoid("Note head",a0,nx+SZ*.35f,.36f,.5f,tone,Surface.Mint));N(f.Limb("Note stem",a0+nx*.2f,a0+nx*.2f+SZ*1.05f,.1f,tone,Surface.Mint));if(k==1){N(f.Ovoid("Second head",a0+nx*.75f+SZ*.1f,nx+SZ*.35f,.36f,.5f,tone,Surface.Mint));N(f.Limb("Second stem",a0+nx*.95f+SZ*.1f,a0+nx*.95f+SZ*1.15f,.1f,tone,Surface.Mint));N(ThreeSlab(f,"Beam",a0+nx*.575f+SZ*1.05f,nx,SZ,[new(-.42f,-.14f),new(.42f,-.04f),new(.42f,.18f),new(-.42f,.08f)],.1f,tone,Surface.Mint,.03f));}else for(int j=0;j<(k==0?1:2);j++)N(ThreeSlab(f,"Flag",a0+nx*.2f+SZ*(1.02f-.26f*j),nx,SZ,[new(0,.08f),new(.12f,-.1f),new(.36f,-.22f),new(.34f,-.46f),new(.2f,-.32f),new(0,-.16f)],.09f,tone,Surface.Mint,.02f));
            HcWake(f,"Note trail",u=>arc(u),go,.44f,10,.36f,ThreeDevGold,ThreeDevRed);Brief(f.Light("Note lands",to+cam*.2f,1.9f,ThreeDevGold,Surface.Starburst,.8f),land,.22f);}
        // Last, the foe finds its strongest skill put off.
        Brief(f.Light("Rest put back",HcChest(c,s.Foes[0])+HcCam(c)*.5f,2.2f,ThreeDevRed,Surface.Starburst,.8f),2.1f,.2f);
        return 1.2f;
    }

    // ── Rune · the boxing glove ──────────────────────────────────────────────
    float ThreeBoxingGlove(Casting c)
    {
        c.Beats(.5f,1.36f,1.74f,3.0f);
        var f=DrillFloor(c,3.0f);var s=ThreeStudy!;int id=c.Who.Id,m=c.Marks[0];bool strip=s.Improved;var cam=HcCam(c);var dir=W(K9Dir(c));dir=(dir-SZ*dir.Z).Normalized();var hit=HcChest(c,m)+cam*.15f;var stand=HcCrown(c,id)+SZ*1.1f+dir*.5f;
        Vector3 Base(float t)=>stand-SZ*(5.2f*(1-Ease(t,.03f,.42f))+0)+SZ*(5.4f*MathF.Pow(Ease(t,2.46f,2.94f),1.5f));
        // Lazy tongs fold up short behind a blue glove. The eaten time is the spring.
        var high=HcCrown(c,m)+SZ*1.5f-dir*.2f;Vector3 Aim(float t)=>strip&&t<1.36f?high:hit;float Far(float t){float jab=strip?Ease(t,1.02f,1.18f)*(1-Ease(t,1.2f,1.36f)):0;float cock=.09f*Ease(t,1.24f,1.4f)*(strip?0:1);return .17f-cock+(.83f)*Math.Max(jab,MathF.Pow(Ease(t,1.42f,1.6f),1.5f)*(1-Ease(t,1.72f,2.3f)))+cock*Ease(t,1.42f,1.6f);}
        Vector3 Dir(float t)=>(Aim(t)-stand).Normalized();Vector3 Fist(float t){var a=Aim(t);var way=(a-stand);return Base(t)+way*Far(t)-way.Normalized()*(.55f*Ease(Far(t),.6f,1));}
        const int cells=8;float link=(hit-stand).Length()/cells*1.12f;Vector3 Perp(float t)=>Dir(t).Cross(cam).Normalized();float Wide(float t){float d=(Fist(t)-Base(t)).Length()/cells;return MathF.Sqrt(MathF.Max(.02f,link*link-d*d));}
        for(int i=0;i<cells;i++)foreach(int e in new[]{-1,1}){int k=i,g=e;Vector3 At(float t,float u,float w)=>Base(t).Lerp(Fist(t),u/cells)+Perp(t)*(Wide(t)*.42f*w)+cam*(.05f*g);ThreeSpan(f,"Tong bar",t=>At(t,k-.02f,g),t=>At(t,k+1.02f,-g),.17f,g>0?ThreeDevGold:new Color("9fb8e8"),Surface.Mint,0,3.0f,fade:0);}
        for(int i=0;i<cells;i++){int k=i;var pin=f.Hub("Tong pin",stand);ThreeMove(pin,t=>Base(t).Lerp(Fist(t),(k+.5f)/cells)+cam*.12f);On(f.Ovoid("Pin head",stand,cam,.2f,.16f,ThreeDevDeep,Surface.Mint),pin).Natural=true;}
        var bx=f.Hub("Spring box",stand);ThreeMove(bx,Base,t=>HcTurnTo((hit-stand).Normalized(),Dir(t)));void B(Piece p)=>On(p,bx).Natural=true;var d0=(hit-stand).Normalized();B(ThreeSpun(f,"Spring box",stand-d0*.75f,d0,[(0,0),(.5f,0),(.62f,.1f),(.62f,.6f),(.74f,.66f),(.74f,.8f),(0,.8f)],10,ThreeDevDeep.Lightened(.1f),Surface.Mint));B(ThreeSpun(f,"Box band",stand-d0*.4f,d0,[(.6f,-.08f),(.7f,-.04f),(.7f,.04f),(.6f,.08f)],10,ThreeDevGold,Surface.Mint));
        // The glove: one fat padded mitt, a tucked thumb, a laced cuff with a ring for each turn it was fed.
        var g0=stand;var up=d0.Cross(cam).Normalized();if(up.Z<0)up=-up;var glove=f.Hub("Boxing glove",g0);ThreeMove(glove,Fist,t=>HcTurnTo(d0,Dir(t))*new Basis(d0,.5f*Ease(t,1.42f,1.6f)),t=>(.3f+.7f*Ease(t,.06f,.34f))*(1+.22f*Ease(t,1.5f,1.6f)*(1-Ease(t,1.7f,1.9f))));void G(Piece p)=>On(p,glove).Natural=true;var blue=new Color("2f7cf0");
        On(ThreeLoft(f,"Padded mitt",30,20,(u,v,t)=>{float a=v*MathF.PI,w=u*MathF.Tau;float along=-MathF.Cos(a),r=MathF.Sin(a);float crown=.62f+.14f*MathF.Exp(-MathF.Pow((along-.35f)/.4f,2));float dent=-.09f*MathF.Exp(-MathF.Pow((along-.45f)/.09f,2))*MathF.Max(0,MathF.Sin(w));return g0+d0*(.35f+.86f*along)+(up*(MathF.Sin(w)*(crown+dent)*r)+cam*(MathF.Cos(w)*.62f*r));},ThreeMatter(new("123a94"),blue,new("bfe0ff"),1,.22f,new(5,4),Vector2.Zero,.84f,0,0,0,0,.7f),0,3.0f,0,0),glove).Natural=true;
        G(f.Ovoid("Thumb",g0+d0*.42f+cam*.5f+up*.34f,(d0+up*-.35f).Normalized(),.42f,.92f,new Color("4a94ff"),Surface.Mint));G(ThreeSpun(f,"Cuff",g0-d0*.92f,d0,[(0,0),(.52f,0),(.6f,.08f),(.5f,.46f),(.44f,.6f),(0,.62f)],18,ThreeDevCream,Surface.Mint));for(int i=0;i<3;i++)G(f.Limb("Lace",g0-d0*(.82f-.16f*i)+cam*.56f-up*.16f,g0-d0*(.74f-.16f*i)+cam*.56f+up*.18f,.07f,ThreeDevDeep,Surface.Mint));
        G(ThreeSlab(f,"Mitt star",g0+d0*.55f+cam*.62f-up*.22f,d0,up,Enumerable.Range(0,10).Select(i=>new Vector2(MathF.Sin(i*MathF.PI/5)*(i%2==0?.26f:.11f),MathF.Cos(i*MathF.PI/5)*(i%2==0?.26f:.11f))).ToArray(),.08f,ThreeDevGold,Surface.Mint,.02f));
        for(int i=0;i<2;i++){int k=i;var ring=On(f.Hub("Fed ring",g0-d0*(.86f-.26f*i)),glove);ring.Animate=(p,t)=>{p.Node.Position=-d0*(.86f-.26f*k);p.Node.Basis=Basis.Identity.Scaled(Vector3.One*Math.Max(.001f,Ease(t,.94f+.08f*k,1.04f+.08f*k)));};On(ThreeSpun(f,"Fed ring",g0-d0*(.86f-.26f*i),d0,[(.52f,-.07f),(.68f,-.04f),(.68f,.04f),(.52f,.07f)],20,ThreeDevGold,Surface.Mint),ring).Natural=true;}
        ThreeTimeEaten(f,c,.48f,.94f,t=>Fist(t)-Dir(t)*.6f+cam*.4f);
        if(strip){ThreeLifted(f,c,m,"buff",1.18f,.9f);Slivers(f,high+SZ.Cross(cam)*.9f,dir+SZ*.4f,1.4f,8,ThreeDevGold,1.18f,.11f);}
        HcWake(f,"Punch line",u=>stand.Lerp(hit,u),1.42f,.18f,12,.6f,ThreeDevCyan,blue);HcBurst(c,HcWorld(m),1.6f,5.2f,4);Slivers(f,hit,-dir+SZ*.6f,2.3f,14,ThreeDevCyan,1.61f,.15f);
        // Splash thrown forward by the blow, as from a wet glove.
        for(int i=0;i<9;i++){int k=i;float a=i*2.4f;var o=(SZ.Cross(cam)*MathF.Cos(a)+SZ*(.5f+.6f*MathF.Abs(MathF.Sin(a)))+dir*.3f).Normalized();ThreeTurn(f,"Knuckle splash",10,8,t=>{float g=MathF.Max(0,t-1.6f);return hit+cam*.3f+o*(1.7f*(1-MathF.Exp(-g*5)))-SZ*(3.4f*g*g);},_=>Basis.Identity,(u,v,t)=>{float g=MathF.Max(0,t-1.6f);float b=v*MathF.PI,w=(.17f+.03f*(k%3))*Ease(g,0,.05f)*(1-Ease(g,.4f,.62f))+.001f;return (w*MathF.Sin(b),-w*1.3f*MathF.Cos(b));},ThreeMatter(new("1c5fc0"),ThreeDevCyan,Colors.White,.96f,.5f,new(3,3),new(0,-2),.74f),1.6f,2.24f,0,0);}
        return 1.36f;
    }

    // ── Vint · the sweet machine ─────────────────────────────────────────────
    float ThreeSweetMachine(Casting c)
    {
        c.Beats(.6f,1.06f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();var row=ThreeAcross(c,c.Marks);var (mid,_,_)=ThreeRank(c,c.Marks);
        var foot=mid-flat*2.9f;float Shake(float t)=>.05f*MathF.Sin(t*60)*Ease(t,1.0f,1.06f)*(1-Ease(t,1.3f,1.4f));Vector3 Place(float t)=>foot+x*Shake(t)-SZ*(6.4f*(1-Ease(t,.03f,.52f))+6.8f*MathF.Pow(Ease(t,2.5f,3.0f),1.4f));var hub=f.Hub("Sweet machine",foot);ThreeMove(hub,Place);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Iron foot",foot,SZ,[(0,0),(1.0f,0),(1.0f,.12f),(.5f,.3f),(.26f,.5f),(.24f,1.1f),(.6f,1.3f),(0,1.3f)],16,ThreeDevDeep.Lightened(.08f),Surface.Mint));P(ThreeSpun(f,"Machine body",foot+SZ*1.24f,SZ,[(0,0),(.95f,0),(1.02f,.1f),(.8f,.9f),(.9f,1.0f),(.9f,1.12f),(0,1.12f)],8,new Color("2fae7a"),Surface.Mint));P(ThreeSpun(f,"Neck band",foot+SZ*2.3f,SZ,[(.7f,-.06f),(1.0f,-.02f),(1.0f,.12f),(.7f,.16f)],18,ThreeDevGold,Surface.Mint));
        // A clear globe two thirds full. Every ball is a small held breeze: two tones, one white cap.
        var globe=foot+SZ*3.5f;for(int i=0;i<34;i++){float h=(i+.5f)/34;float a=i*2.4f;float z=-.86f+1.06f*h;float rr=MathF.Sqrt(MathF.Max(0,1.02f-z*z))*.84f*MathF.Sqrt(((i*7)%11+2)/12.5f);int k=i;var o=globe+new Vector3(MathF.Cos(a)*rr,MathF.Sin(a)*rr,z);var ball=On(f.Hub("Held breeze",o),hub);ball.Animate=(p,t)=>{float j=Ease(t,1.0f,1.08f)*(1-Ease(t,1.5f,1.9f));p.Node.Position=o-foot+new Vector3(MathF.Sin(t*23+k),MathF.Cos(t*19+k*2),MathF.Sin(t*31+k*3))*(.07f*j);p.Node.Basis=new Basis(new Vector3(MathF.Sin(k),MathF.Cos(k),.4f).Normalized(),k+3*t*j);};var tone=(i%4)switch{0=>ThreeDevMint,1=>ThreeDevCyan,2=>ThreeDevGold,_=>ThreeDevViolet};On(f.Ovoid("Breeze ball",o,SZ,.42f,.42f,tone,Surface.Mint),ball).Natural=true;On(ThreeSpun(f,"Ball swirl",o,SZ,[(.19f,-.07f),(.225f,0),(.19f,.07f)],14,ThreeDevCream,Surface.Mint),ball).Natural=true;}
        P(ThreeSpun(f,"Globe glass",globe-SZ*1.12f,SZ,[(.66f,0),(.98f,.4f),(1.16f,.95f),(1.12f,1.4f),(.86f,1.9f),(.5f,2.16f)],28,new Color("c8fff0"),Surface.Mint,.12f));P(ThreeSpun(f,"Globe cap",globe+SZ*1.0f,SZ,[(0,-.04f),(.58f,-.04f),(.62f,.08f),(.4f,.26f),(.14f,.34f),(.18f,.5f),(0,.62f)],16,ThreeDevGold,Surface.Mint));
        // Slot, turning handle, flap.
        var knob=foot+SZ*1.92f+flat*.92f;P(ThreeSpun(f,"Slot plate",knob-flat*.06f,flat,[(0,0),(.4f,0),(.44f,.05f),(0,.08f)],18,ThreeDevGold,Surface.Mint));var turn=On(f.Hub("Handle",knob),hub);turn.Animate=(p,t)=>{p.Node.Position=knob-foot;p.Node.Basis=new Basis(flat,-MathF.Tau*(Ease(t,1.0f,1.14f)+Ease(t,1.16f,1.3f)));};On(ThreeSlab(f,"Handle bar",knob+flat*.12f,x,SZ,[new(-.36f,-.1f),new(-.1f,-.14f),new(.1f,-.14f),new(.36f,-.1f),new(.36f,.1f),new(.1f,.14f),new(-.1f,.14f),new(-.36f,.1f)],.16f,ThreeDevRed,Surface.Mint,.04f),turn).Natural=true;
        var mouth=foot+SZ*1.42f+flat*1.0f;P(ThreeSlab(f,"Chute hood",mouth+SZ*.12f,x,SZ,[new(-.42f,-.3f),new(.42f,-.3f),new(.42f,.12f),new(.2f,.3f),new(-.2f,.3f),new(-.42f,.12f)],.3f,ThreeDevGold,Surface.Mint,.05f));P(ThreeSlab(f,"Chute mouth",mouth+flat*.16f+SZ*.02f,x,SZ,ThreeBoxed(.5f,.38f),.04f,ThreeDevDeep,Surface.Mint,.01f));
        ThreeTimeEaten(f,c,.5f,.96f,t=>Place(t)+(knob-foot)+flat*.25f);
        // One ball for each ally, then one more for the Devourer.
        void Give(int m,float land,int k){float go=land-.42f;var a0=mouth+flat*.25f;var to=HcChest(c,m)+cam*.5f;var arc=HcLob(a0,to,1.5f+.3f*k);var ball=f.Hub("Given breeze",a0);ThreeMove(ball,t=>arc(Math.Clamp((t-go)/.42f,0,1)),t=>new Basis(x,-t*13),t=>.3f+.7f*Ease(t,go,go+.12f)-(t<go||t>land+.03f?1:0));void Q(Piece p)=>On(p,ball).Natural=true;var tone=k==1?ThreeDevCyan:k==2?ThreeDevGold:k==3?ThreeDevViolet:ThreeDevMint;Q(f.Ovoid("Given ball",a0,SZ,.72f,.72f,tone,Surface.Mint));Q(ThreeSpun(f,"Given swirl",a0,SZ,[(.32f,-.12f),(.39f,0),(.32f,.12f)],18,ThreeDevCream,Surface.Mint));Q(ThreeSpun(f,"Given swirl",a0,flat,[(.34f,-.06f),(.385f,0),(.34f,.06f)],18,ThreeDevCream,Surface.Mint));HcWake(f,"Ball trail",u=>arc(u),go,.42f,10,.4f,tone,ThreeDevCream);
            // The shell cracks and the breeze inside runs once round its ally.
            var home=HcFoot(c,m);for(int j=0;j<6;j++){float a=j*2.4f+k;var o=(x*MathF.Cos(a)+SZ*(.5f+.5f*MathF.Sin(a))+cam*.3f).Normalized();var bit=f.Hub("Shell piece",to);ThreeMove(bit,t=>{float g=MathF.Max(0,t-land);return to+o*(1.2f*(1-MathF.Exp(-g*5)))-SZ*(3.6f*g*g);},t=>new Basis(o.Cross(SZ).Normalized(),t*12),t=>t<land||t>land+.6f?.001f:1);On(ThreeSlab(f,"Shell bit",to,x,SZ,[new(-.14f,-.1f),new(.12f,-.14f),new(.16f,.08f),new(-.04f,.16f)],.07f,tone,Surface.Mint,.02f),bit).Natural=true;}
            ThreeTube(f,"Loosed breeze",40,8,(u,t)=>{float h=Ease(t,land,land+.4f),l=Ease(t,land+.2f,land+.62f);float a=Mathf.Lerp(l,h,u)*7.6f+k;return home+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(1.02f-.05f*a*.3f)+SZ*(.2f+.2f*a);},(u,t)=>.13f*MathF.Sin(MathF.PI*Math.Clamp(u,.01f,.99f))*(1-Ease(t,land+.5f,land+.64f))+.001f,ThreeMatter(new("1f8a62"),ThreeDevMint,Colors.White,.9f,.6f,new(2,9),new(0,-6),.7f),land,land+.66f,0,0);}
        for(int i=0;i<row.Length;i++){int m=row[i];float land=1.6f+.06f*i;Give(m,land,i);}
        Give(id,2.06f,3);
        return 1.06f;
    }

    // ── Lazuli · the nesting dolls ───────────────────────────────────────────
    float ThreeNestingDolls(Casting c)
    {
        c.Beats(.6f,1.1f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int weak=s.Pick;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();var (mid,_,_)=ThreeRank(c,c.Marks);var row=ThreeAcross(c,c.Marks);
        // One turned doll: rounded skirt, waist seam, head with scarf, apron with a flower. Only size and coat change.
        void Half(Piece hub,Vector3 o,float z,Color coat,Color shawl,bool top){Piece Q(Piece p){On(p,hub).Natural=true;return p;}
            if(!top){Q(ThreeSpun(f,"Doll skirt",o,SZ,[(0,0),(.56f*z,0),(.72f*z,.12f*z),(.82f*z,.5f*z),(.8f*z,.92f*z),(.74f*z,.98f*z),(0,.98f*z)],24,coat,Surface.Mint));Q(ThreeSpun(f,"Skirt band",o+SZ*(.2f*z),SZ,[(.7f*z,-.05f*z),(.79f*z,0),(.77f*z,.07f*z)],24,ThreeDevGold,Surface.Mint));Q(ThreeSlab(f,"Apron",o+flat*(.74f*z)+SZ*(.54f*z),x,SZ,ThreeOval(.82f*z,.78f*z,18),.16f*z,ThreeDevCream,Surface.Mint,.04f*z));for(int j=0;j<5;j++){float a=j*MathF.Tau/5+.3f;Q(f.Ovoid("Apron petal",o+flat*(.84f*z)+SZ*(.54f*z)+(x*MathF.Cos(a)+SZ*MathF.Sin(a))*(.17f*z),flat,.2f*z,.08f*z,ThreeDevPink,Surface.Mint));}Q(f.Ovoid("Flower heart",o+flat*(.86f*z)+SZ*(.54f*z),flat,.16f*z,.12f*z,ThreeDevGold,Surface.Mint));}
            else{Q(ThreeSpun(f,"Doll bodice",o+SZ*(.98f*z),SZ,[(0,0),(.8f*z,0),(.8f*z,.08f*z),(.7f*z,.42f*z),(.5f*z,.62f*z),(.56f*z,.86f*z),(.6f*z,1.08f*z),(.48f*z,1.4f*z),(.22f*z,1.56f*z),(0,1.6f*z)],24,shawl,Surface.Mint));Q(ThreeSpun(f,"Seam ring",o+SZ*(1.0f*z),SZ,[(.76f*z,-.04f*z),(.86f*z,0),(.76f*z,.05f*z)],24,ThreeDevGold,Surface.Mint));var face=o+SZ*(2.06f*z)+flat*(.44f*z);Q(ThreeSlab(f,"Doll face",face,x,SZ,ThreeOval(.76f*z,.76f*z,18),.2f*z,new Color("ffdcc0"),Surface.Mint,.05f*z));
                foreach(float e in new[]{-1f,1f}){Q(f.Ovoid("Doll eye",face+flat*(.13f*z)+x*(.15f*e*z)+SZ*(.04f*z),SZ,.09f*z,.14f*z,ThreeDevDeep,Surface.Mint));Q(f.Ovoid("Doll cheek",face+flat*(.11f*z)+x*(.24f*e*z)-SZ*(.1f*z),flat,.16f*z,.06f*z,new Color("ff8a8a"),Surface.Mint));Q(ThreeSlab(f,"Scarf knot",o+SZ*(1.6f*z)+flat*(.56f*z)+x*(.16f*e*z),x*e,SZ,[new(-.1f*z,0),new(.2f*z,-.16f*z),new(.26f*z,.06f*z)],.09f*z,ThreeDevGold,Surface.Mint,.02f*z));}Q(f.Ovoid("Doll mouth",face+flat*(.13f*z)-SZ*(.17f*z),x,.07f*z,.15f*z,ThreeDevRed,Surface.Mint));Q(ThreeSlab(f,"Hair",face+flat*(.06f*z)+SZ*(.28f*z),x,SZ,[new(-.33f*z,-.06f*z),new(0,.02f*z),new(.33f*z,-.06f*z),new(.2f*z,.13f*z),new(-.2f*z,.13f*z)],.13f*z,new Color("8a4a2a"),Surface.Mint,.02f*z));}}
        var foot=mid-flat*2.8f;Vector3 Place(float t)=>foot-SZ*(5f*(1-Ease(t,.03f,.5f))+5.2f*MathF.Pow(Ease(t,2.5f,3.0f),1.4f));float big=1.5f;
        var skirt=f.Hub("Great doll",foot);ThreeMove(skirt,Place);Half(skirt,foot,big,new("3a6cf0"),new("f4f0ff"),false);
        // The upper half tips back on the seam to take the time in, then again, wide, to let the others out.
        float Lift(float t)=>.55f*Ease(t,.72f,.84f)*(1-Ease(t,.94f,1.0f))+1.25f*Ease(t,1.08f,1.2f)*(1-Ease(t,1.72f,1.92f));var bodice=f.Hub("Great doll's head",foot);var seam=foot+SZ*(.98f*big)-flat*(.76f*big);ThreeMove(bodice,t=>{var turn=new Basis(x,-Lift(t));return Place(t)+(seam-foot)+turn*(foot-seam);},t=>new Basis(x,-Lift(t)));Half(bodice,foot,big,new("3a6cf0"),new("5a8cff"),true);
        ThreeTimeEaten(f,c,.46f,.92f,t=>Place(t)+SZ*(1.1f*big)+flat*.1f);Brief(f.Light("Time shut in",foot+SZ*(1.3f*big)+cam*.9f,2.6f,ThreeDevCyan,Surface.Starburst,.8f),1.0f,.2f);
        // Three smaller dolls hop out, the largest first. The smallest is gold and goes to the weakest.
        var others=row.Where(m=>m!=weak).ToArray();var posts=others.Append(weak).ToArray();
        for(int i=0;i<posts.Length;i++){int m=posts[i],k=i;bool least=m==weak;float z=k==0?.82f:k==1?.7f:.56f,go=1.12f+.08f*i,land=1.6f+.06f*i;var a0=foot+SZ*(.4f*big);var to=HcFoot(c,m)+x*1.02f+flat*.35f;var arc=HcLob(a0,to,2.6f);
            Vector3 Way(float t)=>(t<go?Place(t)+SZ*(.2f*big):arc(MathF.Pow((Math.Clamp(t,go,land)-go)/(land-go),.95f)))+SZ*(t>land?.32f*MathF.Abs(MathF.Sin((t-land)*11))*MathF.Exp(-(t-land)*6):0)-SZ*(3.0f*MathF.Pow(Ease(t,2.52f,2.96f),1.5f));
            var doll=f.Hub("Little doll",a0);ThreeMove(doll,Way,t=>new Basis(x,.4f*Crest(Ease(t,land+.1f,land+.46f)))*new Basis(SZ,MathF.Tau*Ease(t,go,land)),t=>t<1.06f?.001f:1);Half(doll,a0,z,least?ThreeDevGold.Darkened(.06f):k==0?new("8b62ff"):new("2fb0c8"),least?ThreeDevRed:k==0?ThreeDevPink:ThreeDevMint,false);Half(doll,a0,z,ThreeDevGold,least?ThreeDevRed:k==0?ThreeDevPink:ThreeDevMint,true);
            // Its bow raises a low carved rail of light round the ally.
            var ring=HcFoot(c,m);for(int j=0;j<9;j++){float a=j*MathF.Tau/9;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var post=ring+o*1.16f;int q=j;var pale=f.Hub("Rail post",post);ThreeMove(pale,t=>post-SZ*(1.0f*(1-Ease(t,land+.12f+.012f*q,land+.3f+.012f*q))+1.1f*Ease(t,2.5f,2.86f)));On(ThreeSlab(f,"Carved pale",post+SZ*.28f,SZ.Cross(o),SZ,[new(-.17f,-.34f),new(.17f,-.34f),new(.17f,.16f),new(0,.4f),new(-.17f,.16f)],.1f,j%2==0?ThreeDevCream:new Color("9fc4ff"),Surface.Mint,.03f),pale).Natural=true;}
            }
        return 1.1f;
    }

    // ── Noct · the metronome ─────────────────────────────────────────────────
    float ThreeMetronome(Casting c)
    {
        c.Beats(.56f,.9f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);int m=c.Marks[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();
        var foot=HcFoot(c,m)-flat*2.7f+x*.2f;Vector3 Place(float t)=>foot-SZ*(5.6f*(1-Ease(t,.03f,.48f))+5.8f*MathF.Pow(Ease(t,2.52f,3.0f),1.4f));var hub=f.Hub("Metronome",foot);ThreeMove(hub,Place);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // A dark tapered case with an open face, a long scale and a brass rod. The weight on the rod is a heart.
        var dark=new Color("4a2f78");var body=foot+SZ*1.85f;P(ThreeSlab(f,"Case back",body-flat*.3f,x,SZ,[new(-1.15f,-1.6f),new(1.15f,-1.6f),new(.52f,1.62f),new(.3f,1.86f),new(-.3f,1.86f),new(-.52f,1.62f)],.42f,dark,Surface.Mint,.08f));foreach(float e in new[]{-1f,1f}){var a=foot+SZ*.3f+x*(1.08f*e)+flat*.02f;var b=foot+SZ*3.4f+x*(.48f*e)+flat*.02f;P(f.Limb("Case edge",a,b,.24f,ThreeDevViolet,Surface.Mint));P(f.Limb("Gold edge",a+flat*.14f,b+flat*.14f,.08f,ThreeDevGold,Surface.Mint));}
        P(ThreeSlab(f,"Case foot",foot+SZ*.2f,x,flat,ThreeBoxed(2.75f,1.5f),.4f,ThreeDevViolet.Darkened(.2f),Surface.Mint,.09f));P(ThreeSlab(f,"Foot moulding",foot+SZ*.44f,x,flat,ThreeBoxed(2.5f,1.3f),.1f,ThreeDevGold,Surface.Mint,.03f));P(ThreeSpun(f,"Case finial",foot+SZ*3.68f-flat*.3f,SZ,[(0,-.05f),(.26f,0),(.16f,.14f),(.24f,.3f),(0,.52f)],12,ThreeDevGold,Surface.Mint));P(ThreeSlab(f,"Scale plate",body-flat*.06f+SZ*.2f,x,SZ,[new(-.24f,-1.2f),new(.24f,-1.2f),new(.18f,1.3f),new(-.18f,1.3f)],.06f,ThreeDevCream,Surface.Mint,.02f));for(int i=0;i<9;i++)P(f.Limb("Scale line",body+flat*.0f+SZ*(-.86f+.25f*i)-x*(i%3==0?.17f:.1f),body+flat*.0f+SZ*(-.86f+.25f*i)+x*(i%3==0?.17f:.1f),.04f,ThreeDevDeep,Surface.Mint));
        P(ThreeSlab(f,"Little door",foot+SZ*.86f+flat*.2f,x,SZ,[new(-.44f,-.34f),new(.44f,-.34f),new(.4f,.3f),new(0,.42f),new(-.4f,.3f)],.12f,ThreeDevViolet,Surface.Mint,.04f));P(f.Ovoid("Door knob",foot+SZ*.86f+flat*.3f,flat,.18f,.14f,ThreeDevGold,Surface.Mint));
        // It stands still until the missing beat is put back. Then .90, 1.25 and 1.60, and three slower ones after.
        float A(float t){if(t<.78f)return -.46f*Ease(t,.7f,.78f)*0-.0f;float ph=(t-.9f)/.35f;float amp=.52f*Ease(t,.78f,.9f)*(1-Ease(t,2.1f,2.5f));return amp*MathF.Cos(ph*MathF.PI);}
        var pivot=foot+SZ*.95f+flat*.34f;var rod=On(f.Hub("Rod",pivot),hub);rod.Animate=(p,t)=>{p.Node.Position=pivot-foot;p.Node.Basis=new Basis(flat,-A(t));};void R(Piece p)=>On(p,rod).Natural=true;R(f.Limb("Brass rod",pivot,pivot+SZ*2.95f,.1f,ThreeDevGold,Surface.Mint));R(f.Ovoid("Rod tip",pivot+SZ*2.98f,SZ,.2f,.26f,ThreeDevGold,Surface.Mint));Vector2[] heart=[new(0,-.56f),new(.36f,-.2f),new(.56f,.1f),new(.5f,.38f),new(.28f,.48f),new(.08f,.38f),new(0,.22f),new(-.08f,.38f),new(-.28f,.48f),new(-.5f,.38f),new(-.56f,.1f),new(-.36f,-.2f)];
        var seat=pivot+SZ*1.95f+flat*.1f;var weight=On(f.Hub("Heart weight",seat),rod);weight.Animate=(p,t)=>{float b=0;foreach(float k in new[]{.9f,1.25f,1.6f,1.95f,2.3f})b+=MathF.Exp(-MathF.Pow((t-k-.03f)/.06f,2));p.Node.Position=seat-pivot;p.Node.Basis=Basis.Identity.Scaled(Vector3.One*(1+.28f*b));};On(ThreeSlab(f,"Heart weight",seat,x,SZ,heart,.36f,ThreeDevPink,Surface.Mint,.12f),weight).Natural=true;On(ThreeSlab(f,"Heart rim",seat-flat*.12f,x,SZ,heart.Select(p=>p*1.2f).ToArray(),.2f,ThreeDevGold,Surface.Mint,.05f),weight).Natural=true;
        ThreeTimeEaten(f,c,.34f,.78f,t=>Place(t)+SZ*.9f+flat*.4f);
        // Every beat goes to the ally as a ring over the ground. The first two throw a harm off, the third is a heart of its own.
        var home=HcFoot(c,m);for(int beat=0;beat<3;beat++)for(int j=0;j<4+beat;j++){float b0=new[]{.9f,1.25f,1.6f}[beat];float a=j*MathF.Tau/(4+beat)+beat*.7f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var from=home+o*.5f+SZ*.1f;int q=j;var hop=f.Hub("Beat heart",from);ThreeMove(hop,t=>{float g=MathF.Max(0,t-b0);return from+o*(2.3f*g)+SZ*(3.2f*g-8.2f*g*g);},t=>new Basis(SZ,.6f*MathF.Sin((t-b0)*14+q)),t=>t<b0||t>b0+.5f?.001f:Ease(t,b0,b0+.06f));On(ThreeSlab(f,"Hopping heart",from,SZ.Cross(cam).Normalized(),SZ,[new(0,-.27f),new(.25f,.02f),new(.24f,.2f),new(.12f,.26f),new(0,.15f),new(-.12f,.26f),new(-.24f,.2f),new(-.25f,.02f)],.13f,j%2==0?ThreeDevPink:ThreeDevCream,Surface.Mint,.04f),hop).Natural=true;}
        ThreeLifted(f,c,m,"poison",.92f,-.6f);ThreeLifted(f,c,m,"defdown",1.27f,.6f);
        var a0=foot+SZ*2.9f+flat*.6f;var to=HcChest(c,m)+cam*.4f;var arc=HcLob(a0,to,.7f);var given=f.Hub("Given heart",a0);ThreeMove(given,t=>arc(MathF.Pow(Math.Clamp((t-1.27f)/.33f,0,1),1.2f)),t=>new Basis(SZ,3*MathF.PI*0+.2f*MathF.Sin(t*20)),t=>t<1.27f?.001f:t<1.6f?.45f+.35f*Ease(t,1.27f,1.36f):.8f*(1+.4f*Crest(Ease(t,1.6f,1.74f)))*(1-Ease(t,1.74f,1.94f))+.001f);On(ThreeSlab(f,"Given heart",a0,x,SZ,heart,.4f,new Color("ff9ae0"),Surface.Mint,.13f),given).Natural=true;HcWake(f,"Heart trail",u=>arc(u),1.27f,.33f,12,.4f,ThreeDevPink,ThreeDevViolet);
        Brief(f.Light("Heart goes in",to+cam*.3f,3.0f,ThreeDevPink,Surface.Starburst,.9f),1.6f,.3f);
        return .9f;
    }
}
