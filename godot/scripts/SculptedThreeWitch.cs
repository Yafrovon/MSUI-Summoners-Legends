using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Troll Witch Doctor. A pincushion, a tipping bamboo, a teapot, and five masks. Every mask waits for one curse
// and takes it, but each has its own way of taking it: it chews, licks, breathes in, turns it aside or sews it up.
public partial class Valley
{
    static readonly Color ThreeWitchClay=new("c8552e"),ThreeWitchMoss=new("5f9a3a"),ThreeWitchBone=new("f3e7c8"),ThreeWitchTeal=new("2fb0a4"),ThreeWitchPlum=new("6a3a8a"),ThreeWitchSun=new("ffc844"),ThreeWitchInk=new("2c2140"),ThreeWitchWood=new("8a5230");

    static void ThreeCastsWitch(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Troll Witch Doctor:1:Fetish Pin"]=((v,c)=>v.ThreePincushion(c),.05f,CastMode.Stand);
        t["catalog:Troll Witch Doctor:2:Spirit Water"]=((v,c)=>v.ThreeTippingBamboo(c),.03f,CastMode.Stand);
        t["catalog:Troll Witch Doctor:2:Quick Brew"]=((v,c)=>v.ThreeTeapot(c),.03f,CastMode.Stand);
        t["book:Senji"]=((v,c)=>v.ThreeChewingMask(c),.03f,CastMode.Stand);
        t["book:Talu"]=((v,c)=>v.ThreeFrogMask(c),.03f,CastMode.Stand);
        t["book:Omai"]=((v,c)=>v.ThreeWindMask(c),.03f,CastMode.Stand);
        t["book:Zali"]=((v,c)=>v.ThreeSunMask(c),.03f,CastMode.Stand);
        t["book:Zulra"]=((v,c)=>v.ThreeStitchedMask(c),.03f,CastMode.Stand);
    }
    // A hollow carved shell from an outline. The outline, the depth and everything on it belong to the mask.
    static Piece ThreeCarvedFace(Sculpt f,string name,Vector3 o,Vector3 bx,Vector3 by,Vector3 bz,Func<float,float> edge,float deep,ShaderMaterial skin,Piece hub){var p=ThreeLoft(f,name,48,14,(u,v,t)=>{float a=u*MathF.Tau;float r=edge(a)*MathF.Min(1,v*1.18f);float back=MathF.Max(0,v-.85f)/.15f;return o+(bx*MathF.Cos(a)+by*MathF.Sin(a))*r+bz*(deep*(1-MathF.Pow(MathF.Min(1,v*1.18f),2.6f))-.28f*back);},skin,0,3.2f,0,0);On(p,hub);return p;}
    // Impact chips for a late beat. They are in the grass before the stage closes.
    static void ThreeLateChips(Sculpt f,Vector3 from,Vector3 dir,float radius,int n,Color tone,float at,float size)
    {
        for(int i=0;i<n;i++){var way=dir.Rotated(SZ,2.4f*i);var to=from+way*radius*(.5f+.5f*(i%4)/3);var chip=Brief(f.Add("Late chips",Shape.BevelBlock,from,size*(.6f+i%3*.3f),size*(1.2f+i%2*.7f),tone,Surface.Masonry),at+.006f*i,.3f+.02f*(i%4),.12f);Arc(chip,from,to with {Z=-.16f},.35f+.16f*(i%5),9);chip.Natural=true;chip.SpinDegreesPerSecond=320+i*28;}
    }
    static ShaderMaterial ThreeCarvedSkin(Color deep,Color body,Color pale,float glow=.16f)=>ThreeMatter(deep,body,pale,1,glow,new(3,9),Vector2.Zero,.86f,0,0,0,0,.35f);
    Vector3 ThreeMaskSeat(Casting c,int m)=>HcCrown(c,m)+SZ*2.05f+HcCam(c)*.25f;
    // One curse on its way from a foe to whatever will take it.
    void ThreeCurseSent(Sculpt f,Casting c,string sign,int foe,Func<float,Vector3> into,float go,float gone)
    {
        var from=HcCrown(c,foe)+SZ*.5f;var to=into(gone);ThreeEssence(f,c,sign,go-.16f,gone+.02f,t=>{float q=MathF.Pow(Math.Clamp((t-go)/(gone-go),0,1),1.3f);return from.Lerp(into(t),q)+SZ*(1.3f*4*q*(1-q));},t=>.72f*Ease(t,go-.16f,go)*(1-.55f*Ease(t,gone-.08f,gone)));HcWake(f,"Curse trail",u=>from.Lerp(to,u)+SZ*(1.3f*4*u*(1-u)),go,gone-go,14,.34f,ThreeWitchPlum,ThreeWitchMoss);
    }

    // ── Fetish Pin · the pincushion ──────────────────────────────────────────
    float ThreePincushion(Casting c)
    {
        c.Beats(.36f,.5f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var o=HcCrown(c,c.Who.Id)+SZ*1.05f+x*.55f;var chest=HcChest(c,m)+cam*.2f;
        Vector3 Cushion(float t)=>o+SZ*(.08f*MathF.Sin(t*8)-5.8f*MathF.Pow(Ease(t,1.06f,1.74f),1.5f))-(chest-o).Normalized()*(.3f*Crest(Math.Clamp((t-.5f)/.24f,0,1)));
        var hub=f.Hub("Pincushion",o);ThreeMove(hub,Cushion,t=>new Basis(x,.35f)*new Basis(SZ,.25f*MathF.Sin(t*5)),t=>Ease(t,.02f,.22f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // A fat stuffed cushion in ten gathered lobes, tied over with cord, a felt star on top.
        for(int i=0;i<10;i++){float a=i*MathF.Tau/10;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(f.Ovoid("Cushion lobe",o+r*.44f,SZ,.6f,.72f,i%2==0?new Color("8a3a86"):new Color("b0528f"),Surface.Mint));P(f.Limb("Cream braid",o+r.Rotated(SZ,.314f)*.74f-SZ*.3f,o+r.Rotated(SZ,.314f)*.74f+SZ*.3f,.07f,ThreeWitchBone,Surface.Mint));}
        for(int i=0;i<5;i++){float a=(i+.5f)*MathF.Tau/5;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(ThreeSlab(f,"Felt leaf",o+SZ*.44f+r*.06f,SZ.Cross(r),(r-SZ*.25f).Normalized(),[new(-.08f,0),new(.08f,0),new(.13f,.26f),new(0,.5f),new(-.13f,.26f)],.07f,ThreeWitchBone,Surface.Mint,.02f));}
        P(ThreeSpun(f,"Cushion cord",o,SZ,[(.66f,-.06f),(.8f,0),(.66f,.06f)],30,ThreeWitchSun,Surface.Mint));P(f.Ovoid("Cushion button",o+SZ*.5f,SZ,.24f,.16f,ThreeWitchSun,Surface.Mint));for(int i=0;i<6;i++){float a=i*2.4f;var d=new Vector3(MathF.Cos(a)*.75f,MathF.Sin(a)*.75f,.8f).Normalized();var root=o+d*.42f;P(f.Limb("Short pin",root,root+d*.62f,.045f,ThreeWitchBone,Surface.Mint));P(f.Ovoid("Pin head",root+d*.66f,d,.2f,.2f,i%3==0?ThreeWitchTeal:i%3==1?ThreeWitchSun:ThreeWitchPlum,Surface.Mint));}
        // The long one: a bone needle with a glass bulb of venom for a head.
        var draw=o+SZ*.4f;var up=SZ;var turn=HcTurnTo(up,(chest-(draw+SZ*1.6f)).Normalized());Vector3 Tip(float t){if(t<.5f)return draw+SZ*(1.7f*Ease(t,.18f,.44f));if(t<.72f)return (draw+SZ*1.7f).Lerp(chest,MathF.Pow((t-.5f)/.22f,1.4f));float g=MathF.Max(0,t-(s.Miss?.78f:1.32f));return chest+(s.Miss?-(chest-o).Normalized()*(1.4f*g):Vector3.Zero)+SZ*(s.Miss?2.0f*g:0)-SZ*(8.5f*g*g);}
        var pin=f.Hub("Long pin",draw);Basis Held(float t){var b=new Quaternion(Basis.Identity).Slerp(new Quaternion(turn),Ease(t,.36f,.52f));float g=MathF.Max(0,t-(s.Miss?.78f:1.32f));return new Basis(cam,(s.Miss?7f:1.6f)*g+.12f*MathF.Sin(t*60)*(t>.72f?MathF.Exp(-(t-.72f)*12):0))*new Basis(b);}ThreeMove(pin,Tip,Held,t=>Ease(t,.12f,.24f));
        On(ThreeSpun(f,"Bone needle",draw,-SZ,[(0,-.12f),(.035f,.0f),(.06f,.4f),(.075f,1.5f),(.05f,1.62f),(0,1.64f)],10,ThreeWitchBone,Surface.Mint),pin).Natural=true;for(int i=0;i<3;i++)On(ThreeSpun(f,"Needle thread",draw-SZ*(1.0f+.17f*i),SZ,[(.06f,-.05f),(.13f,0),(.06f,.05f)],10,i==1?ThreeWitchSun:ThreeWitchClay,Surface.Mint),pin).Natural=true;
        foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Pin feather",draw-SZ*1.45f,SX*e,(SX*e*.8f-SZ*.6f).Normalized(),[new(-.05f,0),new(.05f,0),new(.13f,.3f),new(0,.66f),new(-.1f,.3f)],.05f,e<0?ThreeWitchTeal:ThreeWitchPlum,Surface.Feather,.015f),pin).Natural=true;
        ThreeTurn(f,"Venom bulb",20,14,t=>Tip(t)+Held(t)*(-SZ*1.86f),Held,(u,v,t)=>{float a=v*MathF.PI;float full=s.Miss?1:1-.62f*Ease(t,.76f,1.1f);float r=.3f*Ease(t,.12f,.24f)*full;return (r*MathF.Sin(a),-r*1.15f*MathF.Cos(a));},ThreeMatter(new("2f7a1c"),new("a4ee4a"),new("f4ffd0"),.92f,.8f,new(3,4),new(.2f,-.6f),.8f),.12f,1.86f,0,0);
        // It empties itself: green runs in fine branches away from the wound.
        if(!s.Miss)for(int i=0;i<8;i++){int k=i;float a=i*MathF.Tau/8+.2f;var y=cam.Cross(x).Normalized();var d=x*MathF.Cos(a)+y*MathF.Sin(a);ThreeTube(f,"Venom vein",16,7,(u,t)=>chest+cam*.12f+d*(.95f*u*Ease(t,.76f,1.08f))+y*(.13f*MathF.Sin(u*9+k)*u)-cam*(.35f*u*u),(u,t)=>(.075f*(1-.75f*u))*Ease(t,.76f,.86f)*(1-Ease(t,1.4f,1.78f))+.001f,ThreeMatter(new("2f7a1c"),new("a4ee4a"),new("f4ffd0"),1,.8f,new(2,8),new(0,-4),.78f),.76f,1.8f,0,0);}
        HcBurst(c,HcWorld(m),.72f,2.8f,1);Slivers(f,chest,(o-chest).Normalized()+SZ*.6f,1.4f,7,ThreeWitchMoss,.73f,.11f);if(s.Miss)ThreeShrug(f,c,m,.98f,1.84f);
        return .5f;
    }

    // ── Spirit Water · the tipping bamboo ────────────────────────────────────
    float ThreeTippingBamboo(Casting c)
    {
        c.Beats(.55f,.82f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var foot=mid-flat*3.1f+along*.2f;float side0=along.Dot(SZ.Cross(cam))>0?1:-1;var right=along*side0;
        Vector3 Sunk(float t)=>-SZ*(4.0f*(1-Ease(t,.02f,.46f))+4.2f*MathF.Pow(Ease(t,1.86f,2.36f),1.4f));var hub=f.Hub("Bamboo stand",foot);ThreeMove(hub,t=>foot+Sunk(t));Piece P(Piece p){On(p,hub).Natural=true;return p;}var axle=foot+SZ*1.75f;
        // Two green posts, a cross pin, a stone bowl below, and a spout that never stops running.
        foreach(float e in new[]{-1f,1f}){var root=foot+flat*(.42f*e);P(f.Limb("Bamboo post",root,root+SZ*2.15f,.24f,ThreeWitchMoss,Surface.Mint));foreach(float z in new[]{.55f,1.2f,2.1f})P(ThreeSpun(f,"Bamboo knot",root+SZ*z,SZ,[(.1f,-.05f),(.17f,0),(.1f,.05f)],12,new Color("a8cf5a"),Surface.Mint));}P(f.Limb("Bamboo axle",axle-flat*.62f,axle+flat*.62f,.15f,ThreeWitchClay,Surface.Mint));
        var bowl=foot+right*1.5f;P(ThreeSpun(f,"Stone bowl",bowl,SZ,[(0,0),(.6f,0),(1.0f,.3f),(1.12f,.62f),(.94f,.64f),(.8f,.36f),(0,.24f)],22,new Color("8c93b4"),Surface.Mint));for(int i=0;i<8;i++){float a=i*MathF.Tau/8;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(f.Ovoid("Bowl stud",bowl+r*1.02f+SZ*.44f,r,.18f,.12f,ThreeWitchTeal,Surface.Mint));}
        // It fills, hangs, tips over all at once on the beat, empties and knocks back.
        float Tilt(float t)=>.5f-.18f*Ease(t,.55f,.92f)-1.2f*MathF.Pow(Math.Clamp((t-.93f)/.12f,0,1),1.6f)+1.0f*MathF.Pow(Ease(t,1.42f,1.58f),2);var tube=f.Hub("Tipping bamboo",axle);ThreeMove(tube,t=>axle+Sunk(t),t=>new Basis(right.Cross(SZ),Tilt(t)));Piece T(Piece p){On(p,tube).Natural=true;return p;}
        T(ThreeSpun(f,"Bamboo barrel",axle-right*1.15f,right,[(0,0),(.3f,.02f),(.32f,.9f),(.34f,1.8f),(.36f,2.5f),(.28f,2.5f),(.26f,1.9f),(0,1.85f)],18,new Color("8cc04a"),Surface.Mint));foreach(float w in new[]{-1.05f,-.35f,.4f,1.2f})T(ThreeSpun(f,"Barrel ring",axle+right*w,right,[(.3f,-.07f),(.41f,-.02f),(.41f,.02f),(.3f,.07f)],18,w is >.3f and <.5f?ThreeWitchClay:new Color("d4e88a"),Surface.Mint));
        var mouth=axle+right*1.4f;ThreeTube(f,"Feeding spout",18,8,(u,t)=>axle+right*.95f+SZ*(2.2f-1.95f*u*Ease(t,.42f,.56f))+Sunk(t),(u,t)=>.1f*(1+.15f*MathF.Sin(u*22-t*30))*Ease(t,.42f,.5f)*(1-Ease(t,.9f,.98f))+.001f,ThreeMatter(new("1c6fa8"),new("6fe0f0"),Colors.White,.94f,.4f,new(2,9),new(0,-6),.76f),.42f,1.0f,0,0);
        ThreeTube(f,"Poured water",26,12,(u,t)=>{var a=axle+new Basis(right.Cross(SZ),Tilt(t))*(right*1.35f)+Sunk(t);var b=bowl+SZ*.45f+Sunk(t);return a.Lerp(b,u)+right*(.42f*4*u*(1-u));},(u,t)=>(.24f+.05f*MathF.Sin(u*16-t*34))*Ease(t,1.0f,1.05f)*(1-Ease(t,1.36f,1.46f))+.001f,ThreeMatter(new("1c6fa8"),new("6fe0f0"),Colors.White,.96f,.4f,new(4,9),new(0,-7),.72f),1.0f,1.48f,0,0);
        // The bowl spills in three runs through the grass, one to each ally, and closes round its feet.
        for(int i=0;i<order.Length;i++){int m=order[i],k=i;var to=HcFoot(c,m);float go=1.05f+.05f*i,arrive=1.24f+.05f*i;ThreeLoft(f,"Runnel",8,30,(u,v,t)=>{float h=Ease(t,go,arrive),l=Ease(t,1.62f,1.86f);float q=Mathf.Lerp(l,h,v);var a=bowl+SZ*.1f;var p=a.Lerp(to-(to-a).Normalized()*.7f,q);var d=(to-a).Normalized();var n=SZ.Cross(d);return p+n*((u-.5f)*(.62f-.2f*MathF.Abs(v-.5f))+.22f*MathF.Sin(q*9+k*2)*(1-q)*q*3)+SZ*(.06f+.17f*MathF.Sin(u*MathF.PI)*MathF.Sin(MathF.PI*Math.Clamp(v,.02f,.98f)));},ThreeMatter(new("1c6fa8"),new("6fe0f0"),Colors.White,.94f,.4f,new(4,12),new(0,-5),.76f,.2f),go,1.88f,0,0);
            // Each run fills a shallow swirling pool under its ally; drops leap from it, then the grass drinks it.
            ThreeLoft(f,"Healing pool",48,12,(u,v,t)=>{float a=u*MathF.Tau+1.6f*(1-v)*Ease(t,arrive,arrive+.5f),g=Ease(t,arrive-.02f,arrive+.2f),d=Ease(t,1.86f,2.24f);float r=(1.12f+.09f*MathF.Sin(a*3+k)+.05f*MathF.Sin(a*7-k*2))*g*v;
                float h=(.2f*(1-v*v)+.05f*MathF.Sin(v*15-t*17)*(1-v*.6f)+.05f*MathF.Sin(a*2+v*9-t*8)*v*(1-v)*3)*g+.05f;return to+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,h-.42f*d);},ThreeMatter(new("1c6fa8"),new("6fe0f0"),Colors.White,.94f,.45f,new(9,5),new(1.4f,-1.6f),.74f,0,.12f),arrive-.02f,2.26f,0,0);
            for(int j=0;j<7;j++){int q=j;float a=j*2.4f+k,born=arrive+.07f+.045f*j,high=1.0f+.32f*(j%3),life=.42f+.05f*(j%3);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);ThreeTurn(f,"Leaping drop",10,8,t=>{float g=Math.Clamp((t-born)/life,0,1);return to+o*(.55f+.5f*g)+SZ*(.12f+high*4*g*(1-g)*.9f-.3f*MathF.Pow(g,6));},_=>Basis.Identity,(u,v,t)=>{float g=Math.Clamp((t-born)/life,0,1),b=v*MathF.PI,w=(.12f+.03f*(q%2))*Ease(g,0,.14f);return (w*MathF.Sin(b),-w*1.5f*MathF.Cos(b)*(1+.5f*(v>.5f?1-g:g)));},ThreeMatter(new("1c6fa8"),new("8cecf4"),Colors.White,.96f,.5f,new(3,3),new(0,-2),.74f),born,born+life,0,0);}
            ThreeLifted(f,c,m,i==0?"slow":i==1?"poison":"defdown",arrive+.06f);}
        return .82f;
    }

    // ── Quick Brew · the teapot ──────────────────────────────────────────────
    float ThreeTeapot(Casting c)
    {
        c.Beats(.5f,.8f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var x=SZ.Cross(flat).Normalized();if(HcFoot(c,order[0]).Dot(x)>HcFoot(c,order[^1]).Dot(x))order=order.Reverse().ToArray();
        // Three gourd cups wait in front of the party. The pot goes down the row and fills each one on the move.
        Vector3 Cup(int i)=>HcFoot(c,order[i])+x*1.05f+flat*.35f;var over=Cup(0);var last=Cup(order.Length-1);Vector3 Way(float t){float q=Ease(t,.96f,1.42f);var p=Cup(0).Lerp(last,q)-x*1.0f+SZ*2.9f;return p-x*(4.0f*0)+SZ*(2.6f*(1-Ease(t,.08f,.5f)))-flat*(1.2f*Ease(t,1.5f,1.9f))-SZ*(5.4f*MathF.Pow(Ease(t,1.62f,2.3f),1.6f));}
        Basis Lean(float t)=>new Basis(flat,-.62f*Ease(t,.8f,1.0f)*(1-Ease(t,1.46f,1.62f))+.07f*MathF.Sin(t*30)*Ease(t,.5f,.7f)*(1-Ease(t,.78f,.84f)));var o=Way(.6f);var pot=f.Hub("Teapot",o);ThreeMove(pot,Way,Lean,t=>.68f*Ease(t,.03f,.24f));Piece P(Piece p){On(p,pot).Natural=true;return p;}
        P(ThreeSpun(f,"Pot belly",o-SZ*.7f,SZ,[(0,0),(.5f,0),(.62f,.08f),(.95f,.42f),(1.02f,.74f),(.86f,1.12f),(.56f,1.34f),(.5f,1.38f),(0,1.38f)],28,ThreeWitchClay,Surface.Mint));P(ThreeSpun(f,"Pot band",o+SZ*.04f,SZ,[(1.0f,-.12f),(1.08f,-.08f),(1.08f,.08f),(1.0f,.12f)],28,ThreeWitchTeal,Surface.Mint));for(int i=0;i<10;i++){float a=i*MathF.Tau/10;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);P(ThreeSlab(f,"Painted tooth",o+r*1.07f-SZ*.02f,SZ.Cross(r),SZ,[new(-.2f,-.1f),new(.2f,-.1f),new(0,.14f)],.06f,i%2==0?ThreeWitchBone:ThreeWitchSun,Surface.Mint,.02f));}
        var lid=f.Hub("Pot lid",o);ThreeMove(lid,t=>Way(t)+Lean(t)*SZ*(.09f*MathF.Abs(MathF.Sin(t*26))*Ease(t,.45f,.6f)*(1-Ease(t,1.5f,1.7f))),Lean,t=>.68f*Ease(t,.03f,.24f));On(ThreeSpun(f,"Lid dome",o+SZ*.68f,SZ,[(.6f,0),(.62f,.06f),(.4f,.24f),(.12f,.3f),(0,.3f)],22,ThreeWitchTeal,Surface.Mint),lid).Natural=true;On(f.Ovoid("Lid knob",o+SZ*1.08f,SZ,.28f,.26f,ThreeWitchSun,Surface.Mint),lid).Natural=true;
        Vector3 Spout(float q)=>o+x*(.8f+.95f*q)+SZ*(-.12f+.62f*q*q+.12f*q);On(ThreeTube(f,"Pot spout",18,12,(u,t)=>Spout(u),(u,t)=>.26f-.13f*u+.05f*Ease(u,.85f,1f),ThreeCarvedSkin(ThreeWitchClay.Darkened(.4f),ThreeWitchClay,ThreeWitchSun),0,2.5f,0,0),pot);On(ThreeTube(f,"Pot handle",20,9,(u,t)=>{float a=(.5f+u)*MathF.PI;return o+x*(-.82f+.62f*MathF.Cos(a))+SZ*(.05f+.52f*MathF.Sin(a));},(u,t)=>.12f,ThreeCarvedSkin(ThreeWitchInk,ThreeWitchPlum,ThreeWitchBone),0,2.5f,0,0),pot);
        // A sleepy face is painted on the side toward us.
        foreach(float e in new[]{-1f,1f}){P(f.Ovoid("Pot eye",o+flat*.93f+x*(.32f*e)+SZ*.32f,flat,.3f,.16f,ThreeWitchBone,Surface.Mint));P(f.Ovoid("Pot pupil",o+flat*1.02f+x*(.32f*e)+SZ*.29f,flat,.14f,.1f,ThreeWitchInk,Surface.Mint));}
        for(int i=0;i<6;i++){int k=i;ThreePuff(f,"Tea steam",t=>{float q=(t*1.5f+k/6f)%1f;return Way(t)+Lean(t)*(x*1.2f+SZ*.36f)+SZ*(1.1f*q)+x*(.22f*MathF.Sin(k*2+t*4)*q);},t=>{float q=(t*1.5f+k/6f)%1f;return (.05f+.2f*q)*(1-MathF.Pow(q,5))*Ease(t,.42f,.6f)*(1-Ease(t,1.6f,1.9f))+.001f;},k,ThreeReek(new("b8a890"),new("f0e6d4"),Colors.White),.42f,1.92f);}
        for(int i=0;i<order.Length;i++){int m=order[i],k=i;var at=Cup(i);float hit=1.05f+.13f*i;Vector3 CupAt(float t){var seat=HcCrown(c,m)+SZ*.25f+x*.35f+flat*.25f;return (at-SZ*(1.0f*(1-Ease(t,.3f+.05f*k,.56f+.05f*k)))).Lerp(seat,Ease(t,hit+.12f,hit+.34f))-SZ*(3.4f*MathF.Pow(Ease(t,1.82f,2.26f),1.5f))+flat*(.7f*Ease(t,1.8f,1.95f));}
            var cup=f.Hub("Gourd cup",at);ThreeMove(cup,CupAt,t=>new Basis(flat,.95f*Ease(t,hit+.32f,hit+.46f)));On(ThreeSpun(f,"Cup shell",at,SZ,[(0,0),(.2f,.02f),(.34f,.2f),(.36f,.42f),(.3f,.46f),(.26f,.24f),(0,.12f)],16,i==1?ThreeWitchTeal:ThreeWitchMoss,Surface.Mint),cup).Natural=true;On(ThreeSpun(f,"Cup rim",at+SZ*.42f,SZ,[(.3f,-.03f),(.4f,-.02f),(.4f,.05f),(.3f,.06f)],16,ThreeWitchSun,Surface.Mint),cup).Natural=true;
            ThreeTube(f,"Poured brew",18,9,(u,t)=>{float h=Ease(t,hit-.08f,hit),l=Ease(t,hit+.05f,hit+.13f);float q=Mathf.Lerp(l,h,u);var a=Way(t)+Lean(t)*((Spout(1)-o)*.68f);return a.Lerp(at+SZ*.3f,q)+x*(.2f*4*q*(1-q));},(u,t)=>.1f+.03f*MathF.Sin(u*18-t*40),ThreeMatter(new("a8501a"),new("ffb84a"),new("fff2c8"),.96f,.5f,new(3,7),new(0,-7),.76f),hit-.08f,hit+.14f,0,0);Brief(f.Light("Cup filled",at+SZ*.45f+cam*.3f,.9f,ThreeWitchSun,Surface.Starburst,.9f),hit,.14f);
            for(int j=0;j<5;j++){int q=j;float born=hit+.42f+.04f*j,w=j*2.4f+m;var from=HcChest(c,m)+SZ*.25f+new Vector3(MathF.Cos(w),MathF.Sin(w),0)*.3f;var off=new Vector3(MathF.Cos(w),MathF.Sin(w),0);ThreePuff(f,"Warm breath",t=>{float g=MathF.Max(0,t-born);return from+off*(1.1f*g)+SZ*(2.0f*g);},t=>.24f*Crest(Math.Clamp((t-born)/.5f,0,1))+.001f,q,ThreeReek(new("c8742a"),new("ffd08a"),new("fff6e0")),born,born+.5f);}
            }
        return .8f;
    }

    // ── Senji · the mask that chews ──────────────────────────────────────────
    float ThreeChewingMask(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var o=HcCrown(c,c.Who.Id)+SZ*1.75f+x*.35f;var seat=ThreeMaskSeat(c,m);bool fed=!s.Off;
        Vector3 Way(float t){float q=Ease(t,1.24f,1.6f);return o.Lerp(seat,q)+SZ*(.9f*4*q*(1-q)+2.6f*(1-Ease(t,.04f,.42f))+.05f*MathF.Sin(t*4))+cam*(.9f*Ease(t,2.6f,2.76f))-SZ*(5.2f*MathF.Pow(Ease(t,2.62f,3.0f),1.5f));}Basis Lean(float t)=>new Basis(up,.35f*MathF.Sin(t*3)*(1-Ease(t,1.2f,1.5f)))*new Basis(cam,.16f*MathF.Sin(t*27)*(fed?Ease(t,2.26f,2.3f)*(1-Ease(t,2.5f,2.58f)):0)+.9f*Ease(t,2.64f,3.0f));
        var hub=f.Hub("Chewing mask",o);ThreeMove(hub,Way,Lean,t=>Ease(t,.03f,.2f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // A tall war face in red wood: heavy brow, ringed eyes, broad nose and a lower jaw on pegs.
        ThreeCarvedFace(f,"Red wood face",o+up*.18f,x,up,cam,a=>{float cx=MathF.Abs(MathF.Cos(a)),sy=MathF.Sin(a);return .98f/MathF.Pow(MathF.Pow(cx/.78f,3.4f)+MathF.Pow(MathF.Abs(sy)/(sy>0?.95f:.62f),3.4f),1/3.4f);},.42f,ThreeCarvedSkin(new("5a1c14"),ThreeWitchClay,ThreeWitchSun),hub);
        P(ThreeSlab(f,"Brow",o+up*.52f+cam*.4f,x,up,[new(-.78f,-.02f),new(-.2f,-.16f),new(0,-.06f),new(.2f,-.16f),new(.78f,-.02f),new(.7f,.24f),new(0,.16f),new(-.7f,.24f)],.24f,ThreeWitchInk,Surface.Mint,.05f));P(f.Limb("Nose",o+up*.42f+cam*.5f,o-up*.1f+cam*.62f,.26f,ThreeWitchWood,Surface.Mint));P(f.Limb("Nose bone",o-up*.08f+cam*.62f-x*.5f,o-up*.08f+cam*.62f+x*.5f,.1f,ThreeWitchBone,Surface.Mint));
        foreach(float e in new[]{-1f,1f}){P(ThreeSpun(f,"Eye ring",o+up*.2f+x*(.38f*e)+cam*.4f,cam,[(.16f,-.04f),(.28f,0),(.26f,.1f),(.16f,.1f)],18,ThreeWitchBone,Surface.Mint));P(f.Ovoid("Lit eye",o+up*.2f+x*(.38f*e)+cam*.42f,cam,.28f,.2f,new Color("ff9a2a"),Surface.Mint));P(f.Limb("Cheek scar",o-up*.12f+x*(.5f*e)+cam*.38f,o-up*.02f+x*(.8f*e)+cam*.26f,.08f,ThreeWitchSun,Surface.Mint));P(ThreeSpun(f,"Ear plug",o+up*.05f+x*(.84f*e)+cam*.05f,x*e,[(0,0),(.22f,.02f),(.26f,.1f),(.2f,.18f),(0,.2f)],14,ThreeWitchTeal,Surface.Mint));}
        for(int i=0;i<7;i++){float a=(i-3)*.3f;var d=(up*MathF.Cos(a)+x*MathF.Sin(a)).Normalized();P(ThreeSlab(f,"Flame crest",o+up*.92f+x*(.2f*(i-3)),d.Cross(cam),d,[new(-.15f,-.15f),new(.15f,-.15f),new(.17f,.18f),new(.05f,.42f),new(.09f,.72f-.05f*Math.Abs(i-3)),new(-.08f,.46f),new(-.16f,.2f)],.13f,i%2==0?new Color("ff7a22"):ThreeWitchSun,Surface.Mint,.03f));}for(int i=0;i<5;i++)P(ThreeSlab(f,"Upper tooth",o-up*.36f+x*(.24f*(i-2))+cam*.36f,x,-up,[new(-.1f,-.06f),new(.1f,-.06f),new(.07f,.18f),new(-.07f,.18f)],.14f,ThreeWitchBone,Surface.Mint,.03f));
        // The jaw hangs open for the curse, shuts on it and grinds.
        float Jaw(float t)=>.12f+.05f*MathF.Sin(t*5)+(fed?.42f*Ease(t,1.98f,2.16f)*(1-MathF.Pow(Math.Clamp((t-2.2f)/.05f,0,1),2))+.2f*MathF.Abs(MathF.Sin((t-2.26f)*21))*Ease(t,2.26f,2.3f)*(1-Ease(t,2.5f,2.56f)):0);var jaw=f.Hub("Mask jaw",o);ThreeMove(jaw,t=>Way(t)-Lean(t)*up*Jaw(t),Lean,t=>Ease(t,.03f,.2f));Piece J(Piece p){On(p,jaw).Natural=true;return p;}J(ThreeSlab(f,"Jaw block",o-up*.72f+cam*.16f,x,up,[new(-.6f,.12f),new(.6f,.12f),new(.5f,-.22f),new(.22f,-.4f),new(-.22f,-.4f),new(-.5f,-.22f)],.42f,new Color("9a3a22"),Surface.Mint,.08f));for(int i=0;i<4;i++)J(ThreeSlab(f,"Lower tooth",o-up*.58f+x*(.27f*(i-1.5f))+cam*.36f,x,up,[new(-.1f,-.05f),new(.1f,-.05f),new(.05f,.2f),new(-.05f,.2f)],.13f,ThreeWitchBone,Surface.Mint,.03f));for(int i=0;i<3;i++)J(f.Limb("Beard fibre",o-up*1.05f+x*(.18f*(i-1))+cam*.16f,o-up*(1.5f+.12f*(i%2))+x*(.24f*(i-1))+cam*.16f,.12f,ThreeWitchSun,Surface.Mint));
        // First gift when it settles, the second when it has swallowed.
        Brief(f.Floor("Mask set",HcFoot(c,m)+SZ*.06f,2.6f,ThreeWitchClay,Surface.Wave,.85f),1.6f,.45f,.3f);
        if(fed){ThreeCurseSent(f,c,"defdown",s.Foes[0],t=>Way(t)-up*.5f+cam*.45f,1.98f,2.22f);for(int i=0;i<12;i++){int k=i;float a=i*2.4f;var d=x*(1.5f*MathF.Cos(a))+cam*.9f+SZ*(1.0f+.8f*(i%3));var mouth=seat-up*.55f+cam*.5f;float at=2.26f+.018f*i;var crumb=f.Hub("Curse crumb",mouth);ThreeMove(crumb,t=>{float g=Math.Max(0,t-at);return mouth+d*g-SZ*(16f*g*g);},t=>new Basis(cam,t*12+k),t=>t<at?.001f:1);On(ThreeSlab(f,"Crumb",mouth,x,up,[new(-.1f,-.08f),new(.12f,-.05f),new(0,.14f)],.08f,k%3==0?ThreeWitchPlum:k%3==1?new Color("ff7a22"):ThreeWitchSun,Surface.Mint,.02f),crumb).Natural=true;}Brief(f.Floor("Swallowed",HcFoot(c,m)+SZ*.07f,2.2f,ThreeGood,Surface.Wave,.8f),2.52f,.35f,.25f);}
        return 1.2f;
    }

    // ── Talu · the frog mask ─────────────────────────────────────────────────
    float ThreeFrogMask(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var o=HcCrown(c,c.Who.Id)+SZ*1.55f+x*.4f;var seat=ThreeMaskSeat(c,m)-SZ*.1f;bool fed=!s.Off;
        // It hops: from the grass to the Doctor's hand, and from there onto the ally.
        Vector3 Way(float t){float q=Ease(t,1.3f,1.6f);return o.Lerp(seat,q)+SZ*(1.7f*4*q*(1-q)-4.0f*(1-Ease(t,.04f,.3f))+.7f*Crest(Math.Clamp((t-.26f)/.3f,0,1)))+cam*(.9f*Ease(t,2.6f,2.76f))-SZ*(5.0f*MathF.Pow(Ease(t,2.66f,3.02f),1.5f)-.5f*Crest(Math.Clamp((t-2.52f)/.22f,0,1)));}Basis Lean(float t)=>new Basis(x,-.3f*Crest(Math.Clamp((t-1.3f)/.3f,0,1))+.25f*Ease(t,2.7f,3f))*new Basis(cam,.1f*MathF.Sin(t*4));
        var hub=f.Hub("Frog mask",o);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        ThreeCarvedFace(f,"Frog face",o,x,up,cam,a=>{float sy=MathF.Sin(a);return 1.08f/MathF.Pow(MathF.Pow(MathF.Abs(MathF.Cos(a))/1.12f,2.5f)+MathF.Pow(MathF.Abs(sy)/(sy>0?.62f:.72f),2.5f),1/2.5f);},.5f,ThreeCarvedSkin(new("0f5a54"),ThreeWitchTeal,new("d8fff0"),.24f),hub);
        foreach(float e in new[]{-1f,1f}){var eye=o+up*.72f+x*(.58f*e)+cam*.22f;P(f.Ovoid("Eye mound",eye,up,.68f,.62f,new Color("279a8e"),Surface.Mint));P(f.Ovoid("Frog eye",eye+cam*.17f+up*.02f,cam,.5f,.4f,ThreeWitchSun,Surface.Mint));P(f.Ovoid("Frog slit",eye+cam*.35f+up*.02f,x,.12f,.3f,ThreeWitchInk,Surface.Mint));P(f.Ovoid("Nostril",o+up*.12f+x*(.16f*e)+cam*.52f,cam,.12f,.08f,ThreeWitchInk,Surface.Mint));for(int i=0;i<3;i++)P(f.Ovoid("Frog spot",o+x*((.62f+.14f*(i%2))*e)+up*(.26f-.24f*i)+cam*(.34f-.05f*i),cam,.2f-.03f*i,.1f,i==1?ThreeWitchSun:ThreeWitchMoss,Surface.Mint));}
        On(ThreeTube(f,"Frog lip",30,9,(u,t)=>o+x*(.92f*(2*u-1))+up*(-.22f-.2f*MathF.Sin(u*MathF.PI)*1f+.12f*MathF.Abs(2*u-1))+cam*(.5f-.32f*MathF.Pow(MathF.Abs(2*u-1),2)),(u,t)=>.09f,ThreeCarvedSkin(ThreeWitchInk,new("1c6a66"),ThreeWitchSun),0,3.1f,0,0),hub);for(int i=0;i<6;i++){float w=-.75f+.3f*i;P(ThreeSpun(f,"Throat bead",o-up*(.72f+.1f*MathF.Cos(w*1.6f))+x*w+cam*.16f,cam,[(0,0),(.12f,.02f),(.14f,.1f),(0,.18f)],10,i%2==0?ThreeWitchBone:ThreeWitchClay,Surface.Mint));}
        // The tongue. Twice for what the ally already carries, once for the curse in the air.
        Vector3 Mouth(float t)=>Way(t)+Lean(t)*(cam*.52f-up*.34f);void Lick(float at,Func<float,Vector3> catchAt,float size){ThreeTube(f,"Frog tongue",26,10,(u,t)=>{float q=Ease(t,at-.09f,at)*(1-Ease(t,at+.03f,at+.15f));var a=Mouth(t);var b=a.Lerp(catchAt(at),q);return a.Lerp(b,u)+(SZ*.35f+cam*.9f)*(4*u*(1-u)*q)+x*(.05f*MathF.Sin(u*12-t*40)*q);},(u,t)=>(.075f+.1f*MathF.Pow(u,6))*size,ThreeMatter(new("a82a5a"),new("ff7a9a"),new("ffe4ec"),1,.35f,new(2,7),new(0,-2),.82f),at-.1f,at+.16f,0,0);Brief(f.Light("Tongue tip",catchAt(at)+cam*.2f,.9f,ThreeWitchTeal,Surface.Starburst,.9f),at,.13f);}
        var held=HcCrown(c,m)+SZ*.5f;string[] old=["poison","slow"];for(int i=0;i<2;i++){float at=1.64f+.17f*i;var p0=held+x*(i==0?-1.25f:1.25f);Lick(at,_=>p0,.9f);ThreeEssence(f,c,old[i],.08f,at+.15f,t=>p0.Lerp(Mouth(t),Ease(t,at+.02f,at+.14f)),t=>.62f*Ease(t,.08f,.2f)*(1-.6f*Ease(t,at+.05f,at+.15f)));}
        foreach(int a in s.Allies){var at=HcCrown(c,a)+SZ*(a==m?.1f:1.1f)+(a==m?-x*1.3f:Vector3.Zero);if(a==m)continue;float gone=fed?2.44f:3.0f;ThreeEssence(f,c,"defdown",.2f,gone+(fed?.3f:0),t=>at+SZ*(fed?.9f*Ease(t,gone,gone+.3f):0),t=>.6f*Ease(t,.2f,.32f)*(fed?1-Ease(t,gone+.1f,gone+.3f):1));}
        if(fed){var from=HcCrown(c,s.Foes[0])+SZ*.5f;var meet=from.Lerp(seat,.62f)+SZ*1.0f;ThreeEssence(f,c,"healblock",1.86f,2.4f,t=>{float q=Ease(t,2.0f,2.22f);var p=from.Lerp(meet,q);return t<2.22f?p:meet.Lerp(Mouth(t),Ease(t,2.25f,2.38f));},t=>.7f*Ease(t,1.86f,1.98f)*(1-.6f*Ease(t,2.3f,2.4f)));Lick(2.22f,_=>meet,1.15f);
            // Swallowed, it comes out as clean water over everyone.
            foreach(int a in s.Allies){var foot=HcFoot(c,a);int row=Array.IndexOf(s.Allies,a);
                ThreeLoft(f,"Clean pool",44,10,(u,v,t)=>{float w=u*MathF.Tau,g=Ease(t,2.38f,2.56f),d=Ease(t,2.74f,3.0f);float r=(1.12f+.1f*MathF.Sin(w*3+row)+.05f*MathF.Sin(w*5-row))*g*v;return foot+new Vector3(MathF.Cos(w)*r,MathF.Sin(w)*r,.05f+(.14f*(1-v*v)+.05f*MathF.Sin(v*14-t*19)*(1-v*.6f))*g-.4f*d);},ThreeMatter(new("147a90"),new("6fe8e0"),Colors.White,.94f,.45f,new(8,5),new(1.2f,-1.6f),.74f,0,.12f),2.38f,3.02f,0,0);
                // Three little frogs of the same teal hop out of the pool and away into the grass.
                for(int j=0;j<3;j++){int k=j;float w=j*2.1f+row*1.3f-.6f,born=2.42f+.05f*j;var d0=new Vector3(MathF.Cos(w),MathF.Sin(w),0);var n0=SZ.Cross(d0);var small=f.Hub("Hopping frog",foot);ThreeMove(small,t=>{float g=Math.Clamp((t-born)/.42f,0,1);return foot+d0*(.35f+1.3f*g)+SZ*(-.25f+1.35f*4*g*(1-g)-.35f*MathF.Pow(g,5));},t=>new Basis(n0,-.7f+1.5f*Math.Clamp((t-born)/.42f,0,1)),t=>t<born||t>born+.43f?.001f:1);Piece F(Piece q){On(q,small).Natural=true;return q;}
                    F(f.Ovoid("Frog back",foot,d0,.42f,.56f,j==1?new Color("8be07a"):new Color("35b8a4"),Surface.Mint));F(f.Ovoid("Frog belly",foot-SZ*.08f+d0*.05f,d0,.34f,.46f,new Color("eafbd8"),Surface.Mint));foreach(float e in new[]{-1f,1f}){F(f.Ovoid("Frog eye",foot+d0*.17f+n0*(.13f*e)+SZ*.18f,SZ,.15f,.16f,new Color("ffd24a"),Surface.Mint));F(f.Limb("Frog thigh",foot-d0*.12f+n0*(.17f*e),foot-d0*.42f+n0*(.27f*e)-SZ*.1f,.12f,new Color("1f8c80"),Surface.Mint));F(f.Limb("Frog shin",foot-d0*.42f+n0*(.27f*e)-SZ*.1f,foot-d0*.62f+n0*(.2f*e)-SZ*.24f,.08f,new Color("1f8c80"),Surface.Mint));}}}}
        return 1.2f;
    }

    // ── Omai · the mask of the four winds ────────────────────────────────────
    float ThreeWindMask(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0],foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var o=HcCrown(c,c.Who.Id)+SZ*1.75f+x*.35f;var seat=ThreeMaskSeat(c,m)+SZ*.05f;bool fed=!s.Off;
        Vector3 Way(float t){float q=Ease(t,1.24f,1.6f);return o.Lerp(seat,q)+SZ*(.5f*4*q*(1-q)+.12f*MathF.Sin(t*3))-x*(4.2f*0)+SZ*(2.8f*(1-Ease(t,.04f,.46f)))+x*(.5f*MathF.Sin(t*7)*(1-Ease(t,.04f,.46f)))+cam*(.9f*Ease(t,2.66f,2.78f))-SZ*(5.2f*MathF.Pow(Ease(t,2.68f,3.02f),1.5f));}
        // Breath: a small one for the ally, then in with the curse and out again at the one who sent it.
        float Puff(float t)=>.55f*Ease(t,1.36f,1.54f)*(1-Ease(t,1.58f,1.7f))+(fed?1.0f*Ease(t,2.0f,2.26f)*(1-Ease(t,2.34f,2.52f)):0);Basis Lean(float t)=>new Basis(up,.4f*Ease(t,1.9f,2.1f)*(fed?1:0))*new Basis(cam,.08f*MathF.Sin(t*5));
        var hub=f.Hub("Wind mask",o);ThreeMove(hub,Way,Lean,t=>Ease(t,.03f,.22f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        ThreeCarvedFace(f,"Leaf face",o,x,up,cam,a=>.88f*(1+.05f*MathF.Cos(a*2)+.04f*MathF.Abs(MathF.Sin(a*6))),.45f,ThreeCarvedSkin(new("2a6a4a"),new("7fc88a"),new("f0ffe0"),.22f),hub);
        // Curling locks of cloud all round the brow and chin, no two the same length.
        for(int i=0;i<11;i++){int k=i;float a=-.35f+i*(MathF.PI+.7f)/10;var d=x*MathF.Cos(a)+up*MathF.Sin(a);var n=cam.Cross(d);float way=i<5?1:-1,len=.42f+.12f*((i*3)%4);On(ThreeTube(f,"Cloud lock",20,8,(u,t)=>{float b=u*4.4f;float r=.26f*(1-.55f*u);return o+d*(.8f+len*MathF.Min(1,u*2))+(d*(MathF.Cos(b)-1)+n*(way*MathF.Sin(b)))*r;},(u,t)=>.15f*(1-.7f*u),ThreeCarvedSkin(k%2==0?new("6a9ab0"):new("9ab8a0"),k%2==0?new("d8f2f4"):new("f2f8e4"),Colors.White,.3f),0,3.1f,0,0),hub);}
        foreach(float e in new[]{-1f,1f}){P(ThreeSlab(f,"Leaf brow",o+up*.36f+x*(.36f*e)+cam*.42f,x*e,up,[new(-.3f,-.1f),new(0,.02f),new(.36f,.12f),new(.1f,.24f),new(-.24f,.08f)],.12f,ThreeWitchMoss,Surface.Mint,.03f));P(f.Ovoid("Shut eye",o+up*.18f+x*(.34f*e)+cam*.4f,x,.36f,.16f,ThreeWitchBone,Surface.Mint));P(f.Limb("Eyelid",o+up*.16f+x*(.18f*e)+cam*.5f,o+up*.2f+x*(.52f*e)+cam*.46f,.05f,ThreeWitchInk,Surface.Mint));
            // The cheeks do the talking.
            var cheek=f.Hub("Wind cheek",o);var spot=x*(.46f*e)-up*.2f+cam*.3f;ThreeMove(cheek,t=>Way(t)+Lean(t)*spot,Lean,t=>Ease(t,.03f,.22f)*(1+.75f*Puff(t)));On(f.Ovoid("Cheek",o,cam,.54f,.46f,new Color("f29a7a"),Surface.Mint),cheek).Natural=true;On(ThreeSlab(f,"Cheek swirl",o+cam*.24f,x,up,[new(-.12f,-.02f),new(.02f,.12f),new(.14f,0),new(.02f,-.12f)],.05f,ThreeWitchBone,Surface.Mint,.015f),cheek).Natural=true;}
        P(f.Limb("Small nose",o+up*.16f+cam*.46f,o-up*.02f+cam*.62f,.18f,new Color("a8dc9a"),Surface.Mint));P(ThreeSpun(f,"Blowing mouth",o-up*.36f+cam*.42f,cam,[(.09f,-.02f),(.21f,0),(.23f,.1f),(.17f,.2f),(.1f,.18f)],16,new Color("d85a4a"),Surface.Mint));P(f.Ovoid("Mouth dark",o-up*.36f+cam*.46f,cam,.2f,.1f,ThreeWitchInk,Surface.Mint));
        Vector3 Mouth(float t)=>Way(t)+Lean(t)*(cam*.66f-up*.36f);var home=HcChest(c,m);
        void Gust(string name,Func<float,Vector3> a,Vector3 b,float at,float span,int n,float wide,Color tone){var d=(b-a(at)).Normalized();var p=d.Cross(SZ).Normalized();var q0=p.Cross(d);for(int i=0;i<n;i++){int k=i;ThreeTube(f,name,34,7,(u,t)=>{float h=Ease(t,at+.02f*k,at+span+.02f*k),l=Ease(t,at+span*.7f+.02f*k,at+span*1.7f+.02f*k);float q=Mathf.Lerp(l,h,u);float w=k*MathF.Tau/n+q*8;float r=wide*(.25f+.75f*MathF.Sin(MathF.PI*Math.Clamp(q,0,1)));return a(t).Lerp(b,q)+(p*MathF.Cos(w)+q0*MathF.Sin(w))*r;},(u,t)=>.02f+.085f*MathF.Sin(MathF.PI*Math.Clamp(u,.02f,.98f)),ThreeMatter(tone.Darkened(.5f),tone,Colors.White,.92f,.5f,new(2,9),new(0,-6),.76f),at,at+span*1.75f+.02f*n,0,0);}}
        Gust("Kind breath",Mouth,HcFoot(c,m)+SZ*.2f,1.54f,.16f,4,.8f,new("8ce8c0"));
        if(fed){ThreeCurseSent(f,c,"slow",foe,Mouth,1.98f,2.24f);var chest=HcChest(c,foe);Gust("Answering wind",Mouth,chest,2.34f,.16f,6,.7f,new("7fd8e8"));ThreeFlinch(c,foe,2.5f,.05f);ThreeLateChips(f,chest,SX+SZ*.5f,1.4f,8,new("8ce8c0"),2.5f,.1f);Gust("Pace brought back",t=>chest,home,2.54f,.16f,3,.4f,ThreeCool);}
        return 1.2f;
    }

    // ── Zali · the sun mask ──────────────────────────────────────────────────
    float ThreeSunMask(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var o=HcCrown(c,c.Who.Id)+SZ*1.85f+x*.35f;var seat=ThreeMaskSeat(c,m)+SZ*.15f;bool fed=!s.Off;
        // It rises like the thing it is, from behind the Doctor, and sets the same way.
        Vector3 Way(float t){float q=Ease(t,1.24f,1.6f);return o.Lerp(seat,q)+SZ*(1.0f*4*q*(1-q)-4.6f*(1-Ease(t,.03f,.48f)))-flat*(1.1f*(1-Ease(t,.3f,.5f)))+cam*(.9f*Ease(t,2.62f,2.74f))-SZ*(5.2f*MathF.Pow(Ease(t,2.64f,3.02f),1.5f));}Basis Lean(float t)=>new Basis(cam,.05f*MathF.Sin(t*3));var hub=f.Hub("Sun mask",o);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        ThreeCarvedFace(f,"Gilt face",o,x,up,cam,a=>.74f,.42f,ThreeCarvedSkin(new("b8701a"),ThreeWitchSun,new("fff6d0"),.45f),hub);P(ThreeSpun(f,"Gilt rim",o,cam,[(.66f,-.1f),(.84f,-.06f),(.86f,.06f),(.68f,.14f)],36,ThreeWitchClay,Surface.Mint));for(int i=0;i<16;i++){float a=(i+.5f)*MathF.Tau/16;P(f.Ovoid("Rim bead",o+(x*MathF.Cos(a)+up*MathF.Sin(a))*.78f+cam*.1f,cam,.13f,.1f,ThreeWitchTeal,Surface.Mint));}
        foreach(float e in new[]{-1f,1f}){P(ThreeSlab(f,"Calm eye",o+up*.12f+x*(.27f*e)+cam*.4f,x*e,up,[new(-.17f,0),new(0,-.07f),new(.2f,.02f),new(0,.09f)],.09f,ThreeWitchInk,Surface.Mint,.02f));P(ThreeSlab(f,"Arched brow",o+up*.3f+x*(.27f*e)+cam*.38f,x*e,up,[new(-.2f,-.06f),new(.02f,.05f),new(.24f,-.06f),new(.02f,.12f)],.09f,ThreeWitchClay,Surface.Mint,.02f));}P(f.Limb("Straight nose",o+up*.24f+cam*.42f,o-up*.12f+cam*.54f,.13f,new Color("ffe08a"),Surface.Mint));P(ThreeSlab(f,"Smile",o-up*.32f+cam*.38f,x,up,[new(-.26f,.08f),new(0,0),new(.26f,.08f),new(.1f,-.09f),new(-.1f,-.09f)],.1f,ThreeWitchClay,Surface.Mint,.02f));P(ThreeSlab(f,"Forehead jewel",o+up*.5f+cam*.3f,x,up,[new(0,-.13f),new(.1f,0),new(0,.14f),new(-.1f,0)],.12f,ThreeWitchTeal,Surface.Mint,.03f));
        // Twelve rays are pegged into the rim. Four are for each ally when the curse has been turned aside.
        var allies=s.Allies;for(int i=0;i<12;i++){int k=i,who=allies[i%allies.Length],slot=i/allies.Length;float a=i*MathF.Tau/12;var d=x*MathF.Cos(a)+up*MathF.Sin(a);float len=i%2==0?.78f:.54f;var rest=o+d*.86f;var guard=HcFoot(c,who)+flat*1.15f+x*(.42f*(slot-1.5f))+SZ*.1f;float go=2.34f+.025f*slot,land=go+.24f;var ray=f.Hub("Sun ray",rest);var flip=HcTurnTo(d,SZ);
            ThreeMove(ray,t=>{var on=Way(t)+Lean(t)*(new Basis(cam,.6f*(1-Ease(t,.3f,.6f)))*(d*(.86f+.09f*MathF.Max(0,MathF.Sin(t*6-k)))));if(!fed||t<go)return on;float q=Ease(t,go,land);return on.Lerp(guard,q)+SZ*(1.3f*4*q*(1-q)-1.7f*MathF.Pow(Ease(t,2.84f,3.04f),1.4f));},t=>{var b=Lean(t)*new Basis(cam,.6f*(1-Ease(t,.3f,.6f)));if(!fed||t<go)return b;return new Basis(new Quaternion(b.Orthonormalized()).Slerp(new Quaternion(flip.Orthonormalized()),Ease(t,go,land)));});
            On(ThreeSlab(f,"Ray blade",rest,d.Cross(cam),d,i%2==0?[new(-.15f,-.05f),new(.15f,-.05f),new(.18f,.2f),new(0,len+.1f),new(-.18f,.2f)]:[new(-.1f,-.05f),new(.1f,-.05f),new(.03f,.2f),new(.12f,.38f),new(0,len+.1f),new(-.06f,.36f),new(-.14f,.2f)],.13f,i%2==0?ThreeWitchSun:new Color("ff9a3a"),Surface.Mint,.03f),ray).Natural=true;}
        Brief(f.Light("Noon",seat+cam*.4f,2.6f,ThreeWitchSun,Surface.Corona,.7f),1.6f,.3f,.2f);
        if(fed){var edge=seat+x*.2f+cam*.6f;ThreeCurseSent(f,c,"brand",s.Foes[0],_=>edge,1.98f,2.24f);Brief(f.Light("Turned aside",edge,2.4f,new Color("fff2b8"),Surface.Starburst,.95f),2.24f,.16f);Slivers(f,edge,x+SZ,1.9f,12,ThreeWitchSun,2.24f,.12f);}
        return 1.2f;
    }

    // ── Zulra · the stitched mask ────────────────────────────────────────────
    float ThreeStitchedMask(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0],foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var o=HcCrown(c,c.Who.Id)+SZ*1.75f+x*.35f;var seat=ThreeMaskSeat(c,m)+SZ*.05f;bool fed=!s.Off;
        Vector3 Way(float t){float q=Ease(t,1.24f,1.6f);return o.Lerp(seat,q)+SZ*(.35f*4*q*(1-q)+.06f*MathF.Sin(t*3)-4.4f*(1-Ease(t,.03f,.46f)))+cam*(.9f*Ease(t,2.66f,2.78f))-SZ*(5.2f*MathF.Pow(Ease(t,2.68f,3.02f),1.5f));}Basis Lean(float t)=>new Basis(cam,.3f*MathF.Sin(t*2.2f)*(1-Ease(t,1.2f,1.5f))-.1f*Ease(t,1.7f,1.9f));var hub=f.Hub("Stitched mask",o);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // A long pale face, heart shaped at the brow and narrow at the chin, two hollow eyes and no mouth to speak of.
        ThreeCarvedFace(f,"Pale face",o,x,up,cam,a=>{float sy=MathF.Sin(a),cx=MathF.Cos(a);return .84f*(1+.3f*MathF.Max(0,-sy)-.12f*MathF.Exp(-MathF.Pow((a-MathF.PI/2)/.3f,2))-.16f*MathF.Abs(cx)*MathF.Max(0,-sy)*2);},.42f,ThreeCarvedSkin(new("8a7a94"),ThreeWitchBone,Colors.White,.24f),hub);
        foreach(float e in new[]{-1f,1f}){P(f.Ovoid("Hollow eye",o+up*.22f+x*(.33f*e)+cam*.34f,(up+x*(.4f*e)).Normalized(),.34f,.5f,ThreeWitchInk,Surface.Mint));P(f.Ovoid("Eye ember",o+up*.18f+x*(.32f*e)+cam*.5f,cam,.13f,.1f,new Color("d88aff"),Surface.Mint));P(ThreeSlab(f,"Painted tear",o-up*.26f+x*(.36f*e)+cam*.35f,x,up,[new(-.06f,.2f),new(.06f,.2f),new(.08f,-.08f),new(0,-.2f),new(-.08f,-.08f)],.07f,ThreeWitchPlum,Surface.Mint,.02f));P(ThreeSlab(f,"Hair plait",o+up*.35f+x*(.86f*e),x,-up,[new(-.13f,-.3f),new(.13f,-.3f),new(.17f,.3f),new(.09f,.9f),new(0,1.25f),new(-.09f,.9f),new(-.17f,.3f)],.18f,ThreeWitchInk,Surface.Mint,.05f));for(int i=0;i<3;i++)P(ThreeSpun(f,"Plait ring",o+up*(.05f-.36f*i)+x*(.86f*e),up,[(.12f,-.05f),(.22f,-.02f),(.22f,.02f),(.12f,.05f)],12,i==1?ThreeWitchTeal:ThreeWitchClay,Surface.Mint));}
        for(int i=0;i<5;i++){float a=(i-2)*.32f;var d=(up*MathF.Cos(a)+x*MathF.Sin(a)).Normalized();P(ThreeSlab(f,"Black plume",o+up*.68f+x*(.2f*(i-2)),d.Cross(cam),d,[new(-.07f,0),new(.07f,0),new(.16f,.4f),new(.02f,.86f),new(-.14f,.42f)],.07f,i%2==0?ThreeWitchPlum:ThreeWitchInk,Surface.Feather,.02f));}
        // Five stitches hold the mouth shut. When the curse is in, the thread is drawn out of them and used on somebody else.
        P(f.Limb("Mouth seam",o-up*.52f-x*.34f+cam*.4f,o-up*.52f+x*.34f+cam*.4f,.05f,ThreeWitchInk,Surface.Mint));for(int i=0;i<5;i++){int k=i;var at=o-up*.52f+x*(.15f*(i-2))+cam*.44f;var knot=f.Hub("Own stitch",at);ThreeMove(knot,t=>Way(t)+Lean(t)*(at-o+up*(.5f*Ease(t,2.28f+.03f*k,2.38f+.03f*k)*(fed?1:0))),Lean,t=>fed&&t>2.38f+.03f*k?.001f:1);On(f.Limb("Own stitch",at-up*.13f,at+up*.13f,.065f,new Color("c060ff"),Surface.Mint),knot).Natural=true;}
        Brief(f.Floor("Pale gift",HcFoot(c,m)+SZ*.06f,2.4f,ThreeWitchPlum,Surface.Wave,.85f),1.6f,.45f,.3f);
        if(fed){ThreeCurseSent(f,c,"silence",foe,t=>Way(t)-up*.4f+cam*.45f,1.98f,2.24f);var lips=HcCrown(c,foe)-SZ*.28f+cam*.42f;Vector3 Sew(float q){float w=q*5;int i=Math.Min(4,(int)w);float r=w-i;return lips+x*(.17f*(i-2)+.17f*r)+up*(i%2==0?-.17f+.34f*r:.17f-.34f*r);}
            ThreeTube(f,"Drawn thread",40,6,(u,t)=>{var a=Way(t)+Lean(t)*(-up*.52f+cam*.46f);float h=Ease(t,2.28f,2.44f);float l=Ease(t,2.52f,2.68f);float q=Mathf.Lerp(l,h,u);return a.Lerp(lips-x*.34f,q)+SZ*(.8f*4*q*(1-q)*(1-.7f*Ease(t,2.44f,2.52f)))+x*(.12f*MathF.Sin(q*17-t*20)*(1-q));},(u,t)=>.045f,ThreeMatter(ThreeWitchPlum,new("c060ff"),new("f8e4ff"),1,.8f,new(2,16),new(0,-6),.76f),2.28f,2.7f,0,0);
            ThreeTube(f,"Sewn shut",36,6,(u,t)=>Sew(u*Ease(t,2.42f,2.6f))-SZ*(1.9f*MathF.Pow(Ease(t,2.86f,3.04f),1.5f)),(u,t)=>.06f,ThreeMatter(ThreeWitchPlum,new("c060ff"),new("f8e4ff"),1,.8f,new(2,12),Vector2.Zero,.8f),2.42f,3.04f,0,0);
            if(s.Improved){ThreeFlinch(c,foe,2.52f,.09f);HcBurst(c,HcWorld(foe),2.52f,4.2f,2);ThreeLateChips(f,lips,x+SZ*.6f,1.9f,12,new Color("c060ff"),2.52f,.12f);}}
        return 1.2f;
    }
}
