using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Ogre Magus. Two heads that never agree: blunt household magic thrown once, and thrown again at whoever is
// left. The five book casts all repeat themselves on a second foe, each in the way its own object would.
public partial class Valley
{
    static readonly Color ThreeOgreBlue=new("6f9bff"),ThreeOgreInk=new("38406e"),ThreeOgreGold=new("ffce55"),ThreeOgreEmber=new("ff7a33"),ThreeOak=new("b9774a");

    static void ThreeCastsOgre(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Ogre Magus:1:Two Words"]=((v,c)=>v.ThreeTwoWords(c),.08f,CastMode.Stand);
        t["catalog:Ogre Magus:2:Stagger"]=((v,c)=>v.ThreeTwoFacedMallet(c),.1f,CastMode.Stand);
        t["catalog:Ogre Magus:2:Bad Temper"]=((v,c)=>v.ThreeSootBucket(c),.06f,CastMode.Stand);
        t["book:Groll"]=((v,c)=>v.ThreeFireBoomerang(c),.08f,CastMode.Stand);
        t["book:Moggu"]=((v,c)=>v.ThreeButtingHeads(c),.1f,CastMode.Stand);
        t["book:Ulga"]=((v,c)=>v.ThreeCrackedWalnut(c),.08f,CastMode.Stand);
        t["book:Thrum"]=((v,c)=>v.ThreeShuttle(c),.06f,CastMode.Stand);
        t["book:Vuld"]=((v,c)=>v.ThreeJudgesGavel(c),.1f,CastMode.Stand);
    }
    // The echo found nobody else to argue with: its share comes home.
    void ThreeNoEcho(Sculpt f,Casting c,float at,float end){Brief(f.Light("Share kept",HcChest(c,c.Who.Id)+HcCam(c)*.6f,2f,ThreeCool,Surface.Starburst,.9f),at,.22f);}

    // ── Two Words · the clapping runes ───────────────────────────────────────
    float ThreeTwoWords(Casting c)
    {
        c.Beats(.34f,.44f,.86f,1.8f);
        var f=DrillFloor(c,1.8f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var hit=HcChest(c,m)+cam*.35f+SZ*.15f;var mouth=HcCrown(c,c.Who.Id)+W(K9Dir(c))*.7f;
        // Two different letters, one spoken by each head. Each is cut from one thick block of stone with a bright face.
        Vector2[][] first=[[new(-.5f,.95f),new(-.1f,.95f),new(-.1f,.3f),new(.52f,.78f),new(.52f,.3f),new(.08f,-.05f),new(.52f,-.42f),new(.52f,-.9f),new(-.1f,-.36f),new(-.1f,-.95f),new(-.5f,-.95f)]];
        Vector2[][] second=[[new(-.2f,-.95f),new(.2f,-.95f),new(.2f,-.08f),new(.7f,.36f),new(.7f,.86f),new(0,.3f),new(-.7f,.86f),new(-.7f,.36f),new(-.2f,-.08f)]];
        for(int i=0;i<2;i++){
            float e=i==0?-1:1;var tone=i==0?ThreeOgreBlue:ThreeOgreEmber;var from=mouth+x*(.7f*e);var side=hit+x*(2.7f*e)+SZ*.8f;var meet=hit+x*(.62f*e);
            // Out of the mouth, round to one side of the foe, then hard inward.
            Vector3 Way(float t){if(t<.5f){float u=Ease(t,.1f,.5f);return from.Lerp(side,u)+SZ*(1.5f*Crest(u));}
                if(t<.72f)return side.Lerp(meet,MathF.Pow((t-.5f)/.22f,1.7f));
                float g=Math.Clamp((t-.8f)/.5f,0,1);return meet+x*(1.5f*e*g)+flat*(.6f*g)+SZ*(1.9f*g*(1-g)-(meet.Z-HcFoot(c,m).Z-.55f)*g*g)-SZ*(1.9f*Ease(t,1.42f,1.74f));}
            var hub=f.Hub("Spoken rune",from);ThreeMove(hub,Way,t=>new Basis(SZ,e*(.9f*(1-Ease(t,.1f,.3f))))*new Basis(cam,-e*(.35f*Ease(t,.4f,.5f)-.35f*Ease(t,.6f,.72f))-e*1.45f*Ease(t,.82f,1.3f)),t=>Ease(t,.03f,.24f)*1.12f);
            foreach(var line in i==0?first:second){On(ThreeSlab(f,"Rune stone",from,x,SZ,line,.46f,ThreeOgreInk,Surface.Mint,.08f),hub).Natural=true;On(ThreeSlab(f,"Rune light",from+cam*.2f,x,SZ,line.Select(p=>p*.8f).ToArray(),.14f,tone,Surface.Mint,.04f),hub).Natural=true;}
            HcWake(f,"Word trail",u=>Way(.12f+.6f*u),.12f,.6f,16,.5f,tone,tone.Lerp(Colors.White,.4f));
            Slivers(f,hit,x*e+SZ*.5f,1.7f,7,tone,.73f,.12f);
        }
        HcBurst(c,HcWorld(m),.72f,3.2f,1);Brief(f.Light("Words collide",hit+cam*.4f,2.9f,WhiteEdge,Surface.Starburst,.9f),.72f,.2f);
        if(s.Miss)ThreeShrug(f,c,m,.96f,1.74f);
        return .44f;
    }

    // ── Stagger · the two-faced mallet ───────────────────────────────────────
    float ThreeTwoFacedMallet(Casting c)
    {
        c.Beats(.56f,.74f,1.2f,2.46f);
        var f=DrillFloor(c,2.46f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var neck=HcChest(c,m)+SZ*.55f+cam*.3f;var pivot=neck-x*.5f+SZ*3.7f;float len=3.65f;
        // It hangs from nothing by the end of its handle, draws back to the left and swings through the neck.
        float Swing(float t)=>-1.75f*Ease(t,.34f,.74f)+1.75f*MathF.Pow(Math.Clamp((t-.78f)/.27f,0,1),1.6f)+.42f*MathF.Sin(Math.Clamp((t-1.05f)/.5f,0,1)*MathF.PI)*(t>1.05f?1:0);
        Vector3 Hang(float t)=>pivot+SZ*(4.6f*(1-Ease(t,.03f,.4f)))-(SZ*6.4f-flat*1.4f+x*.8f)*MathF.Pow(Math.Clamp((t-1.62f)/.62f,0,1),1.7f);
        var hub=f.Hub("Mallet",pivot);ThreeMove(hub,Hang,t=>new Basis(cam,-Swing(t)-1.3f*Ease(t,1.64f,2.2f)));Piece H(Piece p){On(p,hub).Natural=true;return p;}
        var head=pivot-SZ*len;
        H(ThreeSpun(f,"Handle",pivot,-SZ,[(0,-.2f),(.2f,-.16f),(.24f,0),(.14f,.14f),(.12f,1.6f),(.16f,2.8f),(.13f,3.0f),(.13f,len),(0,len)],10,ThreeOak,Surface.Mint));
        for(int i=0;i<4;i++)H(ThreeSpun(f,"Grip band",pivot-SZ*(.4f+.26f*i),SZ,[(.16f,-.07f),(.21f,0),(.16f,.07f)],10,i%2==0?ThreeOgreBlue:ThreeOgreGold,Surface.Mint));
        H(ThreeSpun(f,"Barrel",head-x*1.0f,x,[(0,0),(.56f,0),(.62f,.1f),(.7f,.6f),(.72f,1.0f),(.7f,1.4f),(.62f,1.9f),(.56f,2.0f),(0,2.0f)],14,ThreeOak,Surface.Mint));
        foreach(float e in new[]{-1f,1f}){
            var o=x*e;H(ThreeSpun(f,"Iron hoop",head+o*.72f,o,[(.68f,-.13f),(.77f,-.1f),(.75f,.1f),(.64f,.13f)],14,ThreeOgreInk,Surface.Mint));
            // Each end wears a brass ogre face. The one that lands is scowling, the other laughs.
            var face=head+o*1.02f;var u=flat;
            H(ThreeSpun(f,"Face plate",face-o*.05f,o,[(0,0),(.6f,0),(.6f,.08f),(.44f,.22f),(0,.3f)],14,ThreeOgreGold,Surface.Mint));
            H(f.Ovoid("Brass nose",face+o*.28f-SZ*.02f,o,.24f,.36f,ThreeOgreGold,Surface.Mint));
            foreach(float w in new[]{-1f,1f}){H(f.Ovoid("Lit eye",face+o*.22f+u*(.24f*w)+SZ*.16f,o,.16f,.16f,ThreeOgreBlue,Surface.Mint));H(f.Limb("Tusk",face+o*.2f+u*(.22f*w)-SZ*.26f,face+o*.36f+u*(.27f*w)-SZ*(.04f),.11f,ThreePale,Surface.Mint));}
        }
        HcWake(f,"Swing arc",q=>pivot+new Basis(cam,-Swing(.78f+.27f*q))*(-SZ*len),.8f,.26f,16,.7f,ThreeOgreGold,ThreeOak);
        HcBurst(c,HcWorld(m),1.05f,3.6f,2);Slivers(f,neck,x+SZ*.3f,1.9f,10,ThreeWarm,1.06f,.13f);
        if(s.Miss)ThreeShrug(f,c,m,1.3f,2.4f);
        else{
            // Some of the foe's haste is knocked clean out of it.
            var struck=HcChest(c,m)+cam*.5f;ThreeWisp(f,"haste",t=>{float g=Math.Max(0,t-1.07f);return struck+x*(2.6f*g)+SZ*(2.9f*g-5.4f*g*g);},t=>.85f*Ease(t,1.05f,1.12f)*(1-Ease(t,1.62f,1.86f)),t=>.5f*Ease(t,1.5f,1.86f),1.05f,1.86f);
        }
        return .74f;
    }

    // ── Bad Temper · the soot bucket ─────────────────────────────────────────
    float ThreeSootBucket(Casting c)
    {
        c.Beats(.56f,.72f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var hold=HcCrown(c,c.Who.Id)+SZ*1.5f+W(K9Dir(c))*1.2f;var worn=HcCrown(c,m)+SZ*.42f;float drop=worn.Z-HcFoot(c,m).Z;var lob=HcLob(hold,worn,2.7f);
        Vector3 Way(float t){if(t<.72f)return hold-SZ*(.5f*(1-Ease(t,.02f,.3f)))+x*(.09f*MathF.Sin(t*44)*Ease(t,.34f,.5f));if(t<1.05f)return lob(MathF.Pow((t-.72f)/.33f,1.2f));
            float g=Math.Clamp((t-1.86f)/.5f,0,1);return worn+x*(1.9f*g)+SZ*(1.9f*g*(1-g)-(drop+.9f)*g*g)+x*(.07f*MathF.Sin(t*30)*(1-Ease(t,1.05f,1.6f)));}
        // Upright while it fills, end over end in flight, upside down on the foe's head.
        var hub=f.Hub("Soot bucket",hold);ThreeMove(hub,Way,t=>new Basis(cam,-(MathF.PI*3)*Ease(t,.72f,1.05f)-2.2f*Ease(t,1.86f,2.34f)-.2f*MathF.Sin(t*22)*(t>1.05f?MathF.Exp(-(t-1.05f)*5):0)),t=>Ease(t,.02f,.2f)*1.18f);
        for(int i=0;i<11;i++){float a=i*MathF.Tau/11;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);var side=o.Cross(SZ);On(ThreeSlab(f,"Stave",hold+o*.6f,side,(SZ+o*.2f).Normalized(),[new(-.15f,-.68f),new(.15f,-.68f),new(.2f,.68f),new(-.2f,.68f)],.14f,i%2==0?ThreeOak:new Color("8f5a8a"),Surface.Mint,.03f),hub).Natural=true;}
        foreach(float z in new[]{-.4f,.36f})On(ThreeSpun(f,"Bright hoop",hold+SZ*z,SZ,[(.6f+z*.2f,-.09f),(.72f+z*.2f,-.08f),(.74f+z*.2f,.08f),(.62f+z*.2f,.09f)],16,ThreeOgreBlue,Surface.Mint),hub).Natural=true;
        On(ThreeSpun(f,"Bucket floor",hold-SZ*.62f,SZ,[(0,-.05f),(.5f,-.05f),(.5f,.05f),(0,.05f)],14,ThreeOgreInk,Surface.Mint),hub).Natural=true;
        for(int i=0;i<8;i++){float a=MathF.PI*i/8,b=MathF.PI*(i+1)/8;On(f.Limb("Bail handle",hold+SZ*(.62f+.62f*MathF.Sin(a))+x*(.76f*MathF.Cos(a)),hold+SZ*(.62f+.62f*MathF.Sin(b))+x*(.76f*MathF.Cos(b)),.09f,ThreeOgreGold,Surface.Mint),hub).Natural=true;}
        foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Cross brow",hold+flat*.72f+x*(.24f*e)-SZ*.02f,x,SZ,[new(-.18f,.02f*e),new(.18f,.02f*-e+.0f),new(.14f,-.16f),new(-.14f,-.16f)],.08f,ThreeOgreGold,Surface.Mint,.02f),hub).Natural=true;
        // Soot boils in it and runs down over the foe's face when it lands.
        for(int i=0;i<5;i++){float a=i*2.4f;int k=i;var from=hold+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.28f+SZ*.6f;var lump=On(f.Ovoid("Soot lump",from,SZ,.5f,.46f,k%2==0?new Color("3a3158"):new Color("55468a"),Surface.Mint),hub);lump.Natural=true;lump.Animate=(p,t)=>p.Node.Position=from-hold+SZ*(.12f*MathF.Sin(t*13+k*2)*(1-Ease(t,.72f,.8f)));}
        if(!s.Miss)for(int i=0;i<6;i++){float a=(i-2.5f)*.36f;int k=i;var top=worn+x*MathF.Sin(a)*.62f+cam*(.55f+.1f*MathF.Cos(a))-SZ*.6f;float l=.7f+.3f*(k*5%3);ThreeTube(f,"Soot run",12,8,(u,t)=>top-SZ*(l*u*Ease(t,1.06f+.03f*k,1.4f)+3.6f*Ease(t,1.96f,2.4f)*Ease(t,1.96f,2.4f)),(u,t)=>(.11f+.07f*u*(u>.9f?.6f:1))*Ease(t,1.05f,1.14f),ThreeMatter(new("241d3a"),new("6a58a8"),new("b9a6ff"),1,.2f,new(2,5),new(0,-1),.8f),1.05f,2.44f,0,.05f);}
        HcBurst(c,HcWorld(m),1.05f,3f,1);Brief(f.Light("Clang",worn+cam*.8f,2.6f,ThreeOgreGold,Surface.Starburst,.9f),1.05f,.2f);
        if(!s.Off){
            // The caster's own trouble is shaken off, falls into the bucket and is on the foe when it lands.
            var own=HcCrown(c,c.Who.Id)+SZ*1.25f-W(K9Dir(c))*.4f;var into=HcLob(own,hold+SZ*.5f,1.1f);var worn2=HcCrown(c,m)+SZ*2.0f-x*(s.Miss?0:.78f);
            ThreeEssence(f,c,"poison",.06f,.76f,t=>t<.4f?own+x*(.1f*MathF.Sin(t*40)*Ease(t,.2f,.4f)):into(Ease(t,.4f,.7f)),t=>.75f*Ease(t,.06f,.18f)*(1-.7f*Ease(t,.6f,.72f)));
            ThreeEssence(f,c,"poison",1.14f,2.44f,t=>worn2-SZ*(1.2f*(1-Ease(t,1.14f,1.4f))),t=>.95f*Ease(t,1.14f,1.34f)*(1-Ease(t,2.34f,2.44f)));
        }
        if(s.Miss)ThreeShrug(f,c,m,1.3f,2.4f,s.Off?0:1.1f);
        return .72f;
    }

    // ── Groll · the burning boomerang ────────────────────────────────────────
    float ThreeFireBoomerang(Casting c)
    {
        c.Beats(.86f,1.2f,1.74f,3.08f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int m=c.Marks[0];bool two=s.Foes.Length>1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=(cam*.72f+SZ*.7f).Normalized();
        var hand=HcCrown(c,c.Who.Id)+SZ*1.1f+W(K9Dir(c))*1.1f;var hit=HcChest(c,m)+cam*.3f;var next=two?HcChest(c,s.Foes[1])+cam*.3f:hit+x*2.4f+SZ*1.6f;var home=HcCrown(c,c.Who.Id)+SZ*.9f-W(K9Dir(c))*.2f;
        // Out to the right, through the first foe, round to the second and home again: one flat loop.
        var a0=hand.Lerp(hit,.5f)+x*2.1f+SZ*1.4f;var a1=hit.Lerp(next,.5f)+SZ*(two?1.3f:.9f);var a2=next.Lerp(home,.5f)-x*1.6f+SZ*1.7f;
        Vector3 Q(Vector3 a,Vector3 b,Vector3 d,float u)=>a.Lerp(b,u).Lerp(b.Lerp(d,u),u);
        Vector3 Way(float t)=>t<1.2f?hand+SZ*(.24f*MathF.Sin(t*5)):t<1.6f?Q(hand,a0,hit,MathF.Pow((t-1.2f)/.4f,1.25f)):t<2.04f?Q(hit,a1,next,(t-1.6f)/.44f):Q(next,a2,home,Ease(t,2.04f,2.56f));
        float Spin(float t)=>9f*Math.Max(0,t-.5f)*(t<1.2f?.9f:1)+16f*Math.Max(0,t-1.2f);
        var hub=f.Hub("Boomerang",hand);ThreeMove(hub,t=>Way(t)-SZ*(7.4f*MathF.Pow(Ease(t,2.6f,3.0f),1.6f)),t=>new Basis(up,Spin(Math.Min(t,2.62f))),t=>Ease(t,.04f,.3f)*1.15f);
        var p=up.Cross(x).Normalized();var q=up.Cross(p);
        Vector2[] arms=[new(0,.42f),new(.5f,.3f),new(1.2f,-.18f),new(1.72f,-.86f),new(1.6f,-1.1f),new(1.28f,-1.02f),new(.84f,-.46f),new(.3f,-.16f),new(0,-.12f),new(-.3f,-.16f),new(-.84f,-.46f),new(-1.28f,-1.02f),new(-1.6f,-1.1f),new(-1.72f,-.86f),new(-1.2f,-.18f),new(-.5f,.3f)];
        On(ThreeSlab(f,"Boomerang wood",hand,q,p,arms,.26f,new Color("8a3d6b"),Surface.Mint,.07f),hub).Natural=true;
        On(ThreeSlab(f,"Painted flame",hand+up*.14f,q,p,arms.Select(v=>new Vector2(v.X*.86f,v.Y*.84f+.02f)).ToArray(),.06f,ThreeOgreEmber,Surface.Mint,.015f),hub).Natural=true;
        foreach(float e in new[]{-1f,1f}){On(ThreeSpun(f,"Gold tip",hand+q*(1.52f*e)-p*.95f,up,[(0,-.17f),(.24f,-.14f),(.24f,.14f),(0,.19f)],9,ThreeOgreGold,Surface.Mint),hub).Natural=true;On(f.Ovoid("Band eye",hand+q*(.62f*e)+p*.02f+up*.18f,up,.2f,.14f,ThreeOgreBlue,Surface.Mint),hub).Natural=true;
            // Fire peels off each tip and follows the turning.
            float w=e;ThreeTube(f,"Tip fire",20,8,(u,t)=>{float b=t-.13f*u;return Way(b)+new Basis(up,Spin(b))*((q*(1.6f*w)-p*.95f)*1.15f);},(u,t)=>.27f*(1-u*.9f)*Ease(t,.6f,.9f)*(1-Ease(t,2.4f,2.6f)),ThreeMatter(new("d0340c"),ThreeForgeLit,new("fff1b8"),.96f,.9f,new(2,6),new(0,-4),.62f),.56f,2.62f,0,0);}
        HcBurst(c,HcWorld(m),1.6f,3.6f,2);Slivers(f,hit,x+SZ*.5f,1.9f,10,ThreeOgreEmber,1.61f,.14f);
        if(two){HcBurst(c,HcWorld(s.Foes[1]),2.04f,2.8f,1);ThreeFlinch(c,s.Foes[1],2.04f,.06f);Slivers(f,next,-x+SZ*.5f,1.6f,8,ThreeOgreGold,2.05f,.13f);
            // Part of the second foe's guard is simply cut out of the way.
            var g0=next+cam*.4f;foreach(float e in new[]{-1f,1f}){var h=f.Hub("Cut guard",g0);float w=e;ThreeMove(h,t=>{float g=Math.Clamp((t-2.06f)/.5f,0,1);return g0+x*(1.2f*w*g)+SZ*(1.2f*g*(1-g)-(g0.Z-HcFoot(c,s.Foes[1]).Z+.7f)*g*g);},t=>new Basis(cam,-1.8f*w*Ease(t,2.06f,2.56f)),t=>Ease(t,1.84f,1.94f));
                On(ThreeSlab(f,"Guard half",g0,x*e,SZ,[new(.03f,.62f),new(.5f,.48f),new(.48f,-.1f),new(.03f,-.62f)],.14f,new Color("9fb0dc"),Surface.Mint,.04f),h).Natural=true;}}
        else ThreeNoEcho(f,c,2.56f,3.04f);
        return 1.2f;
    }

    // ── Moggu · the butting heads ────────────────────────────────────────────
    float ThreeButtingHeads(Casting c)
    {
        c.Beats(.9f,1.26f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0];bool two=s.Foes.Length>1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var stone=new Color("8fb4e8");var dark=new Color("5a78c0");
        // Two stone ogre heads rise behind the caster. One charges brow first, the other waits its turn.
        for(int i=0;i<2;i++){
            float e=i==0?1:-1;bool second=i==1;var wait=HcCrown(c,c.Who.Id)+SZ*(1.5f)+x*(1.15f+1.35f*e)+W(K9Dir(c))*.4f;bool idle=second&&!two;int foe=second&&two?s.Foes[1]:m;
            var hit=idle?wait+SZ*.2f:HcChest(c,foe)+SZ*.35f+cam*.25f;var dir=idle?W(K9Dir(c)):(hit-wait).Normalized();var stop=hit-dir*.85f;float con=second?2.04f:1.6f,go=con-.36f;
            // They charge brow first with the face half turned to us, so it is always a face.
            var level=(cam-SZ*cam.Dot(SZ)).Normalized();var fwd=((dir-SZ*dir.Z).Normalized()*.75f+level*.85f).Normalized();var side=SZ.Cross(fwd).Normalized();var crown=SZ;
            Vector3 Way(float t){var p=wait-SZ*(5.2f*(1-Ease(t,.04f+.08f*i,.56f+.08f*i)));if(idle)return p-SZ*(5.4f*MathF.Pow(Ease(t,2.5f,3.04f),1.5f));
                if(t<go)return p-dir*(.4f*Ease(t,go-.34f,go-.02f));if(t<con)return (wait-dir*.4f).Lerp(stop,MathF.Pow((t-go)/.36f,1.9f));
                float back=Ease(t,con+.03f,con+.42f);var stand=second?wait:wait;return stop.Lerp(stand,back)+SZ*(1.0f*Crest(back))+SZ*(7.4f*MathF.Pow(Ease(t,2.56f,3.04f),1.6f));}
            float Nod(float t)=>idle?0:-.5f*Ease(t,go-.34f,go)+1.05f*Ease(t,go,con)-.55f*Ease(t,con+.04f,con+.36f);
            var hub=f.Hub("Stone head",wait);ThreeMove(hub,Way,t=>new Basis(side,Nod(t)));Piece H(Piece p){On(p,hub).Natural=true;return p;}
            // One carved skull: brow shelf, sunken eyes, a broad nose, round cheeks and a jaw that leads.
            float Knob(Vector3 n,float a,float b,float w){float da=n.X-a,db=n.Z-b;return n.Y<0?0:MathF.Exp(-(da*da+db*db)/(w*w));}
            var skin=ThreeMatter(i==0?new("3c5688"):new("28396e"),i==0?stone:dark,i==0?new("dceaff"):new("a8bcf4"),1,.14f,new(4,5),Vector2.Zero,.8f,0,0,0,0,.2f);
            H(ThreeLoft(f,"Carved skull",52,34,(u,v,t)=>{float th=v*MathF.PI,ph=u*MathF.Tau;var n=new Vector3(MathF.Sin(th)*MathF.Cos(ph),MathF.Sin(th)*MathF.Sin(ph),MathF.Cos(th));
                float r=.9f+.2f*MathF.Exp(-MathF.Pow((n.Z-.34f)/.12f,2))*Ease(n.Y,.1f,.6f)-.24f*(Knob(n,.4f,.1f,.2f)+Knob(n,-.4f,.1f,.2f))+.12f*(Knob(n,.58f,-.2f,.22f)+Knob(n,-.58f,-.2f,.22f))+.26f*Knob(n,0,-.72f,.42f)-.09f*Knob(n,0,-.42f,.16f)-.08f*Ease(n.Z,.6f,1f);
                return wait+(side*(n.X*1.02f)+fwd*(n.Y*.96f)+crown*(n.Z*1.04f))*r;},skin,0,3.2f,0,0));
            H(f.Ovoid("Broad nose",wait+fwd*.96f+crown*.0f,side,.36f,.5f,i==0?stone:dark,Surface.Mint));H(ThreeSlab(f,"Grim mouth",wait+fwd*.93f-crown*.42f,side,crown,[new(-.46f,-.1f),new(-.2f,.02f),new(.2f,.02f),new(.46f,-.1f),new(.4f,-.18f),new(0,-.1f),new(-.4f,-.18f)],.16f,ThreeOgreInk,Surface.Mint,.03f));
            foreach(float w in new[]{-1f,1f}){H(f.Ovoid("Glowing eye",wait+fwd*.72f+side*(.36f*w)+crown*.1f,fwd,.3f,.24f,ThreeOgreGold,Surface.Mint));H(f.Ovoid("Eye pupil",wait+fwd*.84f+side*(.34f*w)+crown*.09f,fwd,.12f,.1f,ThreeOgreInk,Surface.Mint));H(ThreeSlab(f,"Angry brow",wait+fwd*.98f+side*(.36f*w)+crown*.4f,side*w,crown,[new(-.32f,-.12f),new(.34f,.06f),new(.3f,.2f),new(-.3f,.04f)],.2f,i==0?dark:stone,Surface.Mint,.05f));
                H(ThreeSpun(f,"Tusk",wait+fwd*1.02f+side*(.32f*w)-crown*.5f,(crown+fwd*.25f+side*(.25f*w)).Normalized(),[(0,-.08f),(.12f,0),(.08f,.28f),(0,.48f)],10,ThreePale,Surface.Mint));H(ThreeSlab(f,"Ear",wait+side*(.82f*w)+crown*.08f,(side*w-fwd*.35f).Normalized(),crown,[new(-.1f,-.2f),new(.2f,-.16f),new(.66f,.34f),new(.12f,.32f),new(-.1f,.18f)],.16f,i==0?stone:dark,Surface.Mint,.05f));H(ThreeSpun(f,"Ear ring",wait+side*(1.02f*w)-crown*.18f,fwd,[(.1f,-.03f),(.17f,0),(.1f,.03f)],14,ThreeOgreGold,Surface.Mint));}
            // One blunt horn on the first, a crest on the second: they stay two people.
            if(i==0)H(ThreeSpun(f,"Forehead horn",wait+fwd*.45f+crown*.78f,(crown+fwd*.7f).Normalized(),[(0,-.1f),(.28f,0),(.18f,.4f),(0,.86f)],9,ThreeOgreGold,Surface.Mint));else for(int j=0;j<4;j++)H(ThreeSlab(f,"Crest blade",wait-fwd*(.4f*j-.4f)+crown*(.86f-.05f*j),fwd,crown,[new(-.2f,-.1f),new(.2f,-.1f),new(.02f,.42f),new(-.16f,.36f)],.14f,ThreeOgreEmber,Surface.Mint,.03f));
            if(!idle){HcWake(f,"Charge line",u=>Way(go+.36f*u),go,.36f,12,.7f,i==0?ThreeOgreBlue:ThreeCool,stone);HcBurst(c,HcWorld(foe),con,second?3f:4f,second?1:3);if(second)ThreeFlinch(c,foe,con,.07f);Slivers(f,hit,-dir+SZ*.6f,1.9f,10,ThreePale,con+.01f,.13f);}
        }
        if(two){
            // Half of what the echo took comes back on the recoil: a thick red-gold stream into the caster, turning green.
            var from=HcChest(c,s.Foes[1])+cam*.3f;var to=HcChest(c,c.Who.Id)+cam*.5f;var lob=HcLob(from,to,1.7f);
            ThreeTube(f,"Drawn health",28,9,(u,t)=>lob(u)+SZ*(.1f*MathF.Sin(12*u-16*t)),(u,t)=>{float h=Ease(t,2.08f,2.5f),l=Ease(t,2.42f,2.8f);return u>h||u<l?.004f:.15f+.06f*MathF.Sin(u*18-t*20);},ThreeMatter(new("2c9a4c"),ThreeGood,new("f4ffe0"),1,.8f,new(2,9),new(0,-4),.64f),2.06f,2.84f,0,0);
            Brief(f.Light("Health in",to,2.4f,ThreeGood,Surface.Starburst,.9f),2.5f,.3f);
        }else ThreeNoEcho(f,c,2.2f,3.04f);
        return 1.26f;
    }

    // ── Ulga · the cracked walnut ────────────────────────────────────────────
    float ThreeCrackedWalnut(Casting c)
    {
        c.Beats(.86f,1.22f,1.74f,3.08f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int m=c.Marks[0];bool two=s.Foes.Length>1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var ready=HcCrown(c,c.Who.Id)+SZ*1.9f+W(K9Dir(c))*.8f;var hit=HcCrown(c,m)+SZ*.25f+cam*.3f;var lob=HcLob(ready,hit,2.0f);
        // It is a thought: a great wrinkled nut that shakes, fails to make up its mind and comes apart on the first skull.
        var next=two?HcCrown(c,s.Foes[1])+SZ*.2f+cam*.3f:HcCrown(c,c.Who.Id)+SZ*.6f;var hop=HcLob(hit,next,1.7f);
        for(int i=0;i<2;i++){
            float e=i==0?-1:1;int k=i;var floor=HcFoot(c,m)+x*(1.7f)+flat*1.0f+SZ*.4f;var land=two?HcFoot(c,s.Foes[1])-x*1.5f+flat*.9f+SZ*.4f:next;
            Vector3 Way(float t){if(t<1.22f)return ready-SZ*(.7f*(1-Ease(t,.03f,.36f)))+x*(.07f*MathF.Sin(t*46)*Ease(t,.5f,.8f));if(t<1.6f)return lob(MathF.Pow((t-1.22f)/.38f,1.2f));
                if(k==0){float g=Math.Clamp((t-1.62f)/.42f,0,1);return hit.Lerp(floor,g)+SZ*(1.5f*4*g*(1-g)*.6f)-SZ*(1.8f*Ease(t,2.6f,3.0f));}
                float h=Math.Clamp((t-1.62f)/.42f,0,1);var p=hop(h);if(!two)return p-SZ*(.0f);float d=Math.Clamp((t-2.08f)/.4f,0,1);return h<1?p:next.Lerp(land,d)+SZ*(1.1f*4*d*(1-d)*.6f)-SZ*(1.8f*Ease(t,2.6f,3.0f));}
            var hub=f.Hub("Walnut half",ready);float Gape(float t)=>.1f*Ease(t,.6f,.66f)+.12f*Ease(t,.84f,.9f);
            ThreeMove(hub,t=>Way(t)+x*(e*Gape(t)*(t<1.6f?1:0)),t=>(t<1.6f?new Basis(cam,-7f*Ease(t,1.22f,1.6f)):new Basis(cam,-7f)*new Basis(k==0?flat:x,(k==0?-7f:9f)*Math.Clamp(t-1.6f,0,k==0?.44f:two?.88f:.42f)))*new Basis(SZ,e*.0f),t=>Ease(t,.03f,.3f)*(!two&&k==1?1-Ease(t,2.02f,2.14f):1));
            // Shell: half an egg with five wandering ridges and a proud seam. Inside, two lit lobes.
            On(ThreeSpun(f,"Shell half",ready,x*e,[(.96f,-.02f),(1.0f,.1f),(.9f,.42f),(.62f,.74f),(.3f,.9f),(0,.95f)],15,new Color("c48a52"),Surface.Mint),hub).Natural=true;
            On(ThreeSpun(f,"Seam lip",ready,x*e,[(.8f,-.05f),(1.08f,-.05f),(1.08f,.11f),(.8f,.11f),(.8f,-.05f)],15,new Color("8d5638"),Surface.Mint),hub).Natural=true;
            for(int j=0;j<5;j++){float a=j*MathF.Tau/5+.3f;Vector3 Shell(float b,float w){float aa=a+w;return ready+(SZ*MathF.Cos(aa)+cam*MathF.Sin(aa))*(1.0f*MathF.Cos(b))+x*(e*.98f*MathF.Sin(b));}for(int q=0;q<3;q++)On(f.Limb("Wrinkle",Shell(.2f+.4f*q,.14f*MathF.Sin(q*2+j)),Shell(.64f+.4f*q,.14f*MathF.Sin((q+1)*2+j)),.17f,new Color("9b6040"),Surface.Mint),hub).Natural=true;}
            foreach(float z in new[]{-1f,1f}){On(f.Ovoid("Lit kernel",ready+x*(e*.12f)+SZ*(.38f*z),SZ,.72f,.62f,new Color("d6ff9a"),Surface.Mint),hub).Natural=true;On(f.Ovoid("Kernel fold",ready+x*(e*.06f)+SZ*(.38f*z)+cam*.3f,SZ,.4f,.5f,ThreeGood,Surface.Mint),hub).Natural=true;}
            HcWake(f,"Nut trail",u=>k==0?Way(1.22f+.38f*u):Way(1.64f+.38f*u),k==0?1.22f:1.64f,.38f,14,.55f,new Color("d6ff9a"),new Color("c48a52"));
        }
        HcBurst(c,HcWorld(m),1.6f,3.6f,2);Slivers(f,hit,SX+SZ*.5f,2f,12,new Color("d6ff9a"),1.61f,.14f);Brief(f.Light("Crack",hit+cam*.5f,3f,WhiteEdge,Surface.Starburst,.9f),1.6f,.2f);
        // In the improved study the first stun slips, which is what sends the stun on with the echo.
        bool slip=s.Miss||s.Improved;if(slip)ThreeShrug(f,c,m,1.82f,3.0f);
        if(two){HcBurst(c,HcWorld(s.Foes[1]),2.04f,2.8f,1);ThreeFlinch(c,s.Foes[1],2.04f,.06f);Slivers(f,next,SX+SZ*.5f,1.6f,8,new Color("c48a52"),2.05f,.13f);
            }
        else ThreeNoEcho(f,c,2.06f,3.04f);
        return 1.22f;
    }

    // ── Thrum · the flying shuttle ──
    float ThreeShuttle(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.08f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int m=c.Marks[0];bool two=s.Foes.Length>1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var dir=W(K9Dir(c));
        var start=HcFoot(c,c.Who.Id)+dir*1.9f+SZ*1.7f;var hit=HcChest(c,m)+cam*.4f;var next=two?HcChest(c,s.Foes[1])+cam*.4f:HcChest(c,c.Who.Id)+dir*3.0f+cam*.4f;var rest=two?next-x*2.0f+flat*1.5f-SZ*.4f:next-dir*.5f+x*.5f-SZ*.5f;var turn=(hit+next)*.5f+dir*3.0f+SZ*1.2f;
        // It is thrown through the first foe, swings about behind the line and comes back through the second, as on a loom.
        Vector3 Way(float t){
            if(t<1.3f)return start-SZ*(3.4f*(1-Ease(t,.04f,.42f)))+x*(.42f*MathF.Sin((t-.42f)*9)*Ease(t,.42f,.6f)*(1-Ease(t,1.06f,1.2f)))-dir*(.75f*Ease(t,1.02f,1.28f));
            if(t<1.6f)return (start-dir*.75f).Lerp(hit,MathF.Pow((t-1.3f)/.3f,1.3f));
            if(t<2.04f){float u=(t-1.6f)/.44f;return hit*((1-u)*(1-u))+turn*(2*u*(1-u))+next*(u*u);}
            return next.Lerp(rest,1-MathF.Exp(-(t-2.04f)*7))-SZ*(4.6f*MathF.Pow(Ease(t,2.58f,2.95f),1.5f));}
        float Aim(float t){Vector3 d=t<1.3f?dir:t>2.3f?Way(2.3f)-Way(2.26f):Way(t+.02f)-Way(t-.02f);return MathF.Atan2(d.Dot(up),d.Dot(x));}
        float held=Aim(1.2f);float Turned(float t){float a=t<1.3f?held+.12f*MathF.Sin(t*9)*(1-Ease(t,1.1f,1.28f)):Aim(t);return a;}
        Basis Pose(float t)=>new Basis(cam,Turned(t));float Grow(float t)=>1.05f*Ease(t,.03f,.2f);
        var hub=f.Hub("Boat shuttle",start);ThreeMove(hub,Way,Pose,Grow);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // A hollow boat of oak: two bowed rails, a brass point at each end and a floor under the bobbin.
        foreach(float e in new[]{-1f,1f}){
            P(ThreeSlab(f,"Bowed rail",start,x,up*e,[new(-1.14f,.12f),new(-.78f,.32f),new(-.3f,.41f),new(.3f,.41f),new(.78f,.32f),new(1.14f,.12f),new(1.02f,.62f*.05f),new(.68f,.18f),new(.26f,.25f),new(-.26f,.25f),new(-.68f,.18f),new(-1.02f,.62f*.05f)],.5f,ThreeOak,Surface.Mint,.05f));
            P(ThreeSpun(f,"Brass point",start+x*(e*.98f),x*e,[(0,0),(.27f,0),(.29f,.1f),(.2f,.3f),(.09f,.62f),(0,.74f)],12,ThreeOgreGold,Surface.Mint));P(ThreeSpun(f,"Point ring",start+x*(e*.94f),x*e,[(.22f,0),(.35f,.02f),(.35f,.11f),(.22f,.13f)],12,ThreeOgreEmber,Surface.Mint));
            for(int i=0;i<3;i++)P(ThreeSlab(f,"Lit inlay",start+up*(e*.33f)+x*(.42f*(i-1))+cam*.26f,x,up,[new(-.13f,0),new(0,-.075f),new(.13f,0),new(0,.075f)],.08f,i==1?ThreeCool:ThreeOgreBlue,Surface.Mint,.02f));}
        P(ThreeSlab(f,"Shuttle floor",start-cam*.17f,x,up,ThreeBoxed(1.7f,.54f),.1f,ThreeOgreInk,Surface.Mint,.03f));P(f.Limb("Bobbin pin",start-x*.86f,start+x*.86f,.09f,ThreeOgreGold,Surface.Mint));foreach(float e in new[]{-1f,1f})P(ThreeSpun(f,"Bobbin cheek",start+x*(e*.6f),x*e,[(0,0),(.25f,0),(.25f,.07f),(0,.07f)],12,ThreeOgreInk,Surface.Mint));
        // The bobbin fattens with every measure of time it winds.
        var yarn=f.Hub("Bobbin yarn",start);ThreeMove(yarn,t=>Way(t)+cam*.03f,t=>Pose(t)*new Basis(x,t*(t<1.3f?5:26)*(t>2.4f?0:1)),t=>Grow(t)*(.55f+.24f*Ease(t,1.62f,1.84f)+(two?.24f:.1f)*Ease(t,2.06f,2.28f)));
        On(ThreeSpun(f,"Wound yarn",start-x*.62f,x,[(0,0),(.2f,.04f),(.34f,.24f),(.29f,.3f),(.4f,.46f),(.35f,.54f),(.42f,.62f),(.35f,.7f),(.4f,.78f),(.29f,.94f),(.34f,1.0f),(.2f,1.2f),(0,1.24f)],14,ThreeCool,Surface.Mint),yarn).Natural=true;for(int i=0;i<5;i++){float a=i*2.5f;On(f.Limb("Yarn lay",start+x*(-.44f+.18f*i)+(up*MathF.Cos(a)+cam*MathF.Sin(a))*.36f,start+x*(-.3f+.18f*i)+(up*MathF.Cos(a+1.1f)+cam*MathF.Sin(a+1.1f))*.36f,.07f,ThreePale,Surface.Mint),yarn).Natural=true;}
        // The weft runs out behind it along the way it has come.
        ThreeTube(f,"Weft",30,7,(u,t)=>{float b=MathF.Max(.42f,t-.34f*u);return Way(b)-(Pose(b)*x)*(.9f*Math.Min(1,u*6))+up*(.12f*MathF.Sin(u*14+t*10)*u);},(u,t)=>.075f*(1-.75f*u)*Ease(t,1.24f,1.36f)*(1-Ease(t,2.3f,2.52f))+.001f,ThreeMatter(new("2c7ab8"),ThreeCool,Colors.White,1,.8f,new(2,14),new(0,-5),.7f),1.24f,2.54f,0,0);
        // Time comes off like thread: one end leaves the foe's chest, the other laps onto the bobbin.
        void Wind(int who,float at){var chest=HcChest(c,who)+cam*.45f;ThreeTube(f,"Drawn thread",28,6,(u,t)=>{var hold=Way(t);float a=u*22+t*20;var axis=Pose(t)*x;var side=Pose(t)*up;return u<.5f?chest.Lerp(hold,u*2)+SZ*(.5f*Crest(u*2)):hold+axis*(.45f-.9f*(u-.5f)*2)+(side*MathF.Cos(a)+cam*MathF.Sin(a))*.42f;},(u,t)=>{float h=Ease(t,at,at+.12f),l=Ease(t,at+.2f,at+.4f);return u>h||u<l?.004f:.07f;},ThreeMatter(new("2c7ab8"),ThreeCool,Colors.White,1,.7f,new(2,12),new(0,-4),.7f),at,at+.42f,0,0);}
        Wind(m,1.6f);HcBurst(c,HcWorld(m),1.6f,3.2f,1);Slivers(f,hit,dir+SZ*.5f,1.8f,9,ThreeOgreGold,1.61f,.13f);
        if(two){Wind(s.Foes[1],2.04f);HcBurst(c,HcWorld(s.Foes[1]),2.04f,2.8f,1);ThreeFlinch(c,s.Foes[1],2.04f,.06f);Slivers(f,next,-x+SZ*.5f,1.6f,8,ThreeOgreBlue,2.05f,.13f);}
        else Brief(f.Light("Thread kept",HcChest(c,c.Who.Id)+cam*.6f,2f,ThreeCool,Surface.Starburst,.9f),2.04f,.24f);
        return 1.2f;
    }

    // ── Vuld · the judge's gavel ─────────────────────────────────────────────
    float ThreeJudgesGavel(Casting c)
    {
        c.Beats(.9f,1.26f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0];bool two=s.Foes.Length>1;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var black=new Color("5b4a8c");var violet=new Color("c08aff");
        var h1=HcCrown(c,m)+SZ*.5f+cam*.2f;var h2=two?HcCrown(c,s.Foes[1])+SZ*.5f+cam*.2f:h1;float reach=2.5f;var lean=(x*.9f+flat*.35f).Normalized();
        // The end of the handle stays in an unseen hand; the head rises and falls. It moves over for the second verdict.
        Vector3 Hand(float t)=>(two?h1.Lerp(h2,Ease(t,1.72f,1.92f)):h1)+lean*reach+SZ*(.35f+4.6f*(1-Ease(t,.03f,.5f)))+(lean*2.2f+SZ*6.4f)*MathF.Pow(Ease(t,2.36f,2.86f),1.6f);
        float Raise(float t)=>1.35f*Ease(t,.9f,1.24f)*(1-MathF.Pow(Math.Clamp((t-1.38f)/.22f,0,1),1.7f))+(two?1.2f*Ease(t,1.66f,1.84f)*(1-MathF.Pow(Math.Clamp((t-1.88f)/.16f,0,1),1.6f)):0)+.5f*Ease(t,two?2.1f:1.7f,two?2.36f:2.0f);
        var axis=lean.Cross(SZ).Normalized();var hub=f.Hub("Judge's gavel",h1+lean*reach);ThreeMove(hub,Hand,t=>new Basis(axis,-Raise(t)));var end=h1+lean*reach;Piece G(Piece p){On(p,hub).Natural=true;return p;}
        G(ThreeSpun(f,"Gavel handle",end,-lean,[(0,-.24f),(.2f,-.18f),(.22f,0),(.12f,.16f),(.1f,.9f),(.17f,1.3f),(.1f,1.7f),(.12f,reach),(0,reach)],10,ThreeOak,Surface.Mint));
        G(ThreeSpun(f,"Gavel head",end-lean*reach-SZ*.86f,SZ,[(0,0),(.62f,0),(.7f,.08f),(.7f,.26f),(.5f,.36f),(.54f,.8f),(.54f,.96f),(.5f,1.4f),(.7f,1.5f),(.7f,1.68f),(.62f,1.76f),(0,1.76f)],16,black,Surface.Mint));
        foreach(float z in new[]{-.68f,.7f})G(ThreeSpun(f,"Gold band",end-lean*reach+SZ*z,SZ,[(.68f,-.06f),(.76f,-.04f),(.76f,.06f),(.68f,.08f)],16,ThreeOgreGold,Surface.Mint));
        for(int i=0;i<5;i++)G(f.Limb("Tally stroke",end-lean*reach+cam*.56f+x*(-.3f+.15f*i)-SZ*.24f,end-lean*reach+cam*.56f+x*(-.3f+.15f*i+(i==4?-.62f:0))+SZ*.28f,.08f,violet,Surface.Mint));
        if(s.Improved){ThreeLifted(f,c,m,"buff",.86f,0);}
        // Each blow leaves its burning tally across the brow.
        void Verdict(int who,Vector3 at,float t0,float power){HcBurst(c,HcWorld(who),t0,power,2);Brief(f.Floor("Verdict",HcFoot(c,who)+SZ*.08f,3.2f,violet,Surface.Wave,.85f),t0,.36f,.3f);Slivers(f,at,SX+SZ*.5f,1.8f,9,violet,t0+.01f,.13f);
            var brow=HcCrown(c,who)-SZ*.25f+cam*.75f;for(int i=0;i<5;i++){var a=i<4?brow+x*(-.42f+.28f*i)+SZ*.32f:brow+x*.62f+SZ*.2f;var b=i<4?a-SZ*.64f:brow-x*.62f-SZ*.2f;float go=t0+.03f*i;var mark=f.Limb("Burnt tally",a,b,.12f,i<4?new Color("ff6a3c"):new Color("fff0b0"),Surface.Mint);mark.Natural=true;HcGrow(mark,go,.07f,t0+.62f,.12f);}}
        Verdict(m,h1,1.6f,4f);
        if(two){ThreeFlinch(c,s.Foes[1],2.04f,.07f);Verdict(s.Foes[1],h2,2.04f,3.2f);}
        else ThreeNoEcho(f,c,2.06f,3.04f);
        return 1.26f;
    }
}
