using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Silithid Drone. Kitchen and paint-shop things a hive has copied, and three creatures of its own. The five books
// spend stored charges: each subject carries three cells that light before the blow and are empty after it.
public partial class Valley
{
    static readonly Color ThreeHiveShell=new("8a5a2c"),ThreeHiveDark=new("3a2140"),ThreeHiveGold=new("ffc23d"),ThreeHiveAcid=new("b6f23c"),ThreeHiveRose=new("ff5c9a"),ThreeHiveSky=new("5fd0ff"),ThreeHiveMint=new("4fe3a4"),ThreeHiveCream=new("fff1cf"),ThreeHiveFire=new("ff6a2a"),ThreeHiveViolet=new("9a5cf0");

    static void ThreeCastsSilithid(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Silithid Drone:1:Mandible"]=((v,c)=>v.ThreeTweezers(c),.08f,CastMode.Stand);
        t["catalog:Silithid Drone:2:Double Cut"]=((v,c)=>v.ThreePastryWheel(c),.08f,CastMode.Stand);
        t["catalog:Silithid Drone:2:Acid Trail"]=((v,c)=>v.ThreeSnail(c),.08f,CastMode.Stand);
        t["book:Tik"]=((v,c)=>v.ThreeSwatter(c),.13f,CastMode.Stand);
        t["book:Ziri"]=((v,c)=>v.ThreeDragonfly(c),.07f,CastMode.Stand);
        t["book:Rix"]=((v,c)=>v.ThreePaintbrush(c),.09f,CastMode.Stand);
        t["book:Luma"]=((v,c)=>v.ThreeHoneyDipper(c),.1f,CastMode.Stand);
        t["book:Skit"]=((v,c)=>v.ThreeCentipede(c),.09f,CastMode.Stand);
    }
    // Local frame for a thing that points: x along `dir`, z turned to the lens as far as it can.
    static Basis ThreePointed(Vector3 dir,Vector3 cam){var d=dir.Normalized();var n=(cam-d*cam.Dot(d)).Normalized();return new Basis(d,n.Cross(d).Normalized(),n);}
    // A stored charge: dark until its moment, lit while held, dark again once spent.
    static float ThreeCharge(bool has,float t,int k,float spent)=>has?Ease(t,.52f+.16f*k,.62f+.16f*k)*(1-Ease(t,spent,spent+.08f)):0;

    // ── Mandible · the tweezers ──────────────────────────────────────────────
    float ThreeTweezers(Casting c)
    {
        c.Beats(.3f,.46f,.86f,1.88f);
        var f=DrillFloor(c,1.92f);int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var home=HcCrown(c,id)+SZ*.8f+x*.6f;var chest=HcChest(c,foe)+cam*.35f;var aim=(chest-home).Normalized();var give=HcCrown(c,id)+SZ*.35f+x*.5f;
        // The tips lead. Out, shut, back with what they took, open over the drone, gone through the grass.
        Vector3 Way(float t)=>(home+aim*.6f-SZ*(2.6f*(1-Ease(t,.02f,.26f)))-aim*(.4f*Crest(Math.Clamp((t-.3f)/.18f,0,1)))).Lerp(chest+aim*.12f,MathF.Pow(Math.Clamp((t-.46f)/.26f,0,1),1.6f)).Lerp(give+aim*.3f+SZ*.3f,Ease(t,.86f,1.22f))+SZ*(1.0f*Crest(Math.Clamp((t-.86f)/.36f,0,1)))+ThreeLoose(t,1.44f,.38f,-x*.4f+cam*.4f,4.4f);
        Basis Lean(float t)=>new Basis(cam,-.9f*Ease(t,.98f,1.24f)+.05f*MathF.Sin(t*30)*Ease(t,.72f,.74f)*(1-Ease(t,.8f,.9f)))*ThreePointed(aim,cam);
        float Gap(float t)=>.34f*Ease(t,.1f,.3f)+.05f*MathF.Sin(t*26)*(1-Ease(t,.44f,.5f))-.29f*Ease(t,.67f,.73f)+.27f*Ease(t,1.26f,1.33f);
        var o=Vector3.Zero;var hub=f.Hub("Tweezers",o);ThreeMove(hub,Way,Lean);var heel=-SX*2.6f;On(ThreeSpun(f,"Heel band",heel-SX*.1f,SX,[(0,-.2f),(.2f,-.18f),(.27f,-.02f),(.27f,.22f),(.2f,.32f),(0,.32f)],14,ThreeHiveGold,Surface.Mint),hub).Natural=true;On(f.Ovoid("Heel gem",heel-SX*.34f,SX,.26f,.3f,ThreeHiveAcid,Surface.Mint),hub).Natural=true;
        foreach(float e in new[]{-1f,1f}){float s=e;var arm=f.Hub("Tweezer arm",heel);On(arm,hub);arm.Animate=(p,t)=>{p.Node.Position=heel;p.Node.Basis=new Basis(SZ,s*Gap(t));};
            // A mandible: broad bowed blade, hooked tip, three teeth on the inner edge.
            On(ThreeSlab(f,"Mandible blade",heel,SX,SY*s,[new(0,-.02f),new(.5f,.02f),new(1.0f,.1f),new(1.6f,.12f),new(2.2f,.02f),new(2.62f,-.16f),new(2.5f,.12f),new(2.2f,.3f),new(1.6f,.42f),new(1.0f,.38f),new(.5f,.26f),new(0,.16f)],.3f,ThreeHiveShell,Surface.Mint,.07f),arm).Natural=true;
            On(ThreeSlab(f,"Blade ridge",heel+SZ*.15f,SX,SY*s,[new(.3f,.1f),new(1.0f,.2f),new(1.6f,.24f),new(2.2f,.14f),new(2.2f,.2f),new(1.6f,.34f),new(1.0f,.31f),new(.3f,.18f)],.08f,ThreeHiveGold,Surface.Mint,.02f),arm).Natural=true;
            for(int i=0;i<3;i++)On(ThreeSpun(f,"Mandible tooth",heel+SX*(1.2f+.38f*i)+SY*(s*.13f),-SY*s+SX*.3f,[(0,-.04f),(.1f,0),(.05f,.13f),(0,.22f)],6,ThreeHiveCream,Surface.Mint),arm).Natural=true;}
        // What it plucks out is the foe's next moment: a bright seed with a little hand in it.
        var seed=f.Hub("Plucked moment",o);seed.StartAt=.72f;ThreeMove(seed,g=>{float t=g+.72f;var tip=Way(t)-Lean(t)*(SX*.02f);return t<1.28f?tip:tip.Lerp(give,1).Lerp(HcChest(c,id)+SZ*.3f,Ease(t,1.28f,1.4f));},g=>new Basis(cam,g*3),g=>Ease(g,0,.08f)*(g+.72f<1.38f?1:1-Ease(g+.72f,1.38f,1.42f)));On(f.Ovoid("Seed body",o,SZ,.46f,.52f,ThreeHiveGold,Surface.Mint),seed).Natural=true;On(ThreeSlab(f,"Seed hand",cam*.24f,x,SZ,[new(-.03f,-.06f),new(.05f,-.06f),new(.02f,.2f)],.05f,ThreeHiveDark,Surface.Mint,.01f),seed).Natural=true;On(ThreeSlab(f,"Seed hand",cam*.24f,SZ,x,[new(-.03f,-.05f),new(.04f,-.05f),new(.02f,.15f)],.05f,ThreeHiveDark,Surface.Mint,.01f),seed).Natural=true;
        HcWake(f,"Seed trail",u=>(chest.Lerp(give,u)+SZ*(4*u*(1-u)*1.0f)),.88f,.34f,8,.34f,ThreeHiveCream,ThreeHiveGold);HcBurst(c,HcWorld(foe,.45f),.72f,1.7f,1);Slivers(f,chest,SX+SZ*.5f,1.4f,7,ThreeHiveCream,.73f,.11f);
        Brief(f.Light("Moment kept",HcChest(c,id)+SZ*.4f+cam*.4f,1.7f,ThreeHiveGold,Surface.Starburst,.9f),1.39f,.18f);return .46f;
    }

    // ── Double Cut · the pastry wheel ────────────────────────────────────────
    float ThreePastryWheel(Casting c)
    {
        c.Beats(.4f,.76f,1.46f,2.6f);
        var f=DrillFloor(c,2.62f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var o=HcChest(c,foe)+cam*1.0f;var start=HcCrown(c,id)+SZ*1.1f+x*1.2f+cam*.6f;
        var a0=o-x*1.35f+up*1.15f;var a1=o+x*1.3f-up*1.1f;var b0=o+x*1.35f+up*1.15f;var b1=o-x*1.3f-up*1.1f;
        Vector3 Way(float t){var p=(start-SZ*(3.4f*(1-Ease(t,.02f,.34f)))).Lerp(a0,Ease(t,.76f,.96f));p=p.Lerp(a1,Math.Clamp((t-.96f)/.18f,0,1));p=p.Lerp(b0,Ease(t,1.15f,1.3f))+x*(.7f*Crest(Math.Clamp((t-1.15f)/.15f,0,1)));p=p.Lerp(b1,Math.Clamp((t-1.3f)/.18f,0,1));return p+ThreeLoose(t,1.56f,.44f,-x*.8f,5.0f);}
        float Roll(float t)=>-4*t-22*Ease(t,.76f,1.56f);Basis Lean(float t)=>new Basis(cam,-.25f-.35f*Ease(t,.76f,.96f)+1.2f*Ease(t,1.15f,1.3f)-1.6f*Ease(t,1.56f,1.9f));var hub=f.Hub("Pastry wheel",o);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        var spin=f.Hub("Toothed disc",o);On(spin,hub);spin.Animate=(p,t)=>{p.Node.Position=Vector3.Zero;p.Node.Basis=new Basis(cam,Roll(t));};On(ThreeSlab(f,"Zigzag blade",o,x,up,Enumerable.Range(0,28).Select(i=>{float a=i*MathF.Tau/28,r=i%2==0?.86f:.68f;return new Vector2(r*MathF.Cos(a),r*MathF.Sin(a));}).ToArray(),.16f,ThreeHiveAcid,Surface.Mint,.05f),spin).Natural=true;On(ThreeSpun(f,"Disc face",o+cam*.07f,cam,[(0,0),(.56f,0),(.52f,.07f),(.34f,.05f),(.3f,.12f),(0,.14f)],24,ThreeHiveShell,Surface.Mint),spin).Natural=true;for(int i=0;i<4;i++){float a=i*MathF.PI/2;var d=x*MathF.Cos(a)+up*MathF.Sin(a);On(f.Ovoid("Venom port",o+d*.43f+cam*.1f,cam,.15f,.1f,ThreeHiveDark,Surface.Mint),spin).Natural=true;}
        P(f.Ovoid("Axle cap",o+cam*.26f,cam,.24f,.2f,ThreeHiveGold,Surface.Mint));var neck=o+(up*.8f-x*.55f)*1.0f;var hand=(up*.82f-x*.57f).Normalized();P(f.Limb("Fork arm",o+cam*.22f,neck+hand*.3f+cam*.18f,.14f,ThreeHiveGold,Surface.Mint));P(ThreeSpun(f,"Fork collar",neck+hand*.16f+cam*.1f,hand,[(0,0),(.24f,0),(.27f,.1f),(.18f,.24f),(0,.24f)],14,ThreeHiveGold,Surface.Mint));P(ThreeSpun(f,"Turned handle",neck+hand*.38f+cam*.1f,hand,[(0,0),(.13f,0),(.2f,.2f),(.23f,.55f),(.17f,.9f),(.22f,1.12f),(.13f,1.3f),(0,1.33f)],16,ThreeHiveDark.Lightened(.12f),Surface.Mint));P(ThreeSpun(f,"Handle ring",neck+hand*.92f+cam*.1f,hand,[(.2f,-.05f),(.25f,0),(.2f,.05f)],16,ThreeHiveAcid,Surface.Mint));
        // Each pass leaves its crimped cut standing in the air before the foe. The second lies across the first.
        void Cut(string name,Vector3 p0,Vector3 p1,float at,float shift){var along=(p1-p0).Normalized();var off=cam.Cross(along).Normalized();var skin=ThreeMatter(new("5a8a10"),ThreeHiveAcid,Colors.White,1,.75f,new(1,14),new(0,-2),.66f);ThreeTube(f,name,60,6,(u,t)=>{float lead=Math.Clamp((t-at)/.18f,0,1),tail=Ease(t,1.66f+shift,1.98f+shift);float q=tail+(lead-tail)*u;float zig=(MathF.Abs((q*13)%1-.5f)*2-.5f)*.28f;return p0.Lerp(p1,q)-cam*.45f+off*zig;},(u,t)=>.085f*MathF.Sin(MathF.PI*Math.Clamp(u*.96f+.02f,0,1))+.02f,skin,at,1.99f+shift,0,0);}
        Cut("First cut",a0,a1,.96f,0);Cut("Second cut",b0,b1,1.3f,.06f);HcBurst(c,HcWorld(foe,.45f),1.05f,1.7f,1);HcBurst(c,HcWorld(foe,.5f),1.39f,2.1f,1);ThreeFlinch(c,foe,1.39f,.06f);Slivers(f,o-cam*.4f,x-up,1.7f,8,ThreeHiveAcid,1.05f,.11f);Slivers(f,o-cam*.4f,-x-up,1.8f,9,ThreeHiveCream,1.39f,.12f);
        if(s.Miss){ThreeShrug(f,c,foe,1.62f,2.5f,-.4f);ThreeShrug(f,c,foe,1.7f,2.54f,.5f);return .76f;}
        for(int i=0;i<8;i++){int k=i;float born=1.46f+.05f*i;float q=(i*.37f)%1;var at=(i%2==0?a0.Lerp(a1,q):b0.Lerp(b1,q))-cam*.38f;var drop=f.Ovoid("Cut venom",at,SZ,.16f,.27f,i%3==0?ThreeHiveCream:ThreeHiveAcid,Surface.Mint);drop.Natural=true;ThreeMove(drop,t=>at-SZ*(4.8f*MathF.Pow(MathF.Max(0,t-born-.1f),2)),null,t=>t<born||t>born+.82f?.001f:Ease(t,born,born+.1f));}
        return .76f;
    }

    // ── Acid Trail · the snail ───────────────────────────────────────────────
    float ThreeSnail(Casting c)
    {
        c.Beats(.4f,.52f,1.2f,2.6f);
        var f=DrillFloor(c,2.62f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var a=HcFoot(c,id);var b=HcFoot(c,foe);var road=b-a;road-=SZ*road.Z;float len=road.Length();road/=len;var side=SZ.Cross(road);a+=road*1.5f;float run=len-2.55f;
        float Along(float t)=>.1f*Ease(t,.3f,.5f)+.9f*MathF.Pow(Math.Clamp((t-.52f)/.53f,0,1),1.25f);Vector3 Spoor(float q)=>a+road*(run*q)+side*(.62f*MathF.Sin(q*MathF.Tau))+SZ*(b.Z-a.Z)*q;
        float leave=s.Miss?1.3f:1.62f;Vector3 Way(float t)=>Spoor(Along(t))-SZ*(1.9f*(1-Ease(t,.02f,.28f)))-road*(.5f*Ease(t,1.1f,1.34f))-SZ*(2.4f*MathF.Pow(Ease(t,leave,leave+.42f),1.5f));
        Basis Head(float t){float q=Along(t);var d=(Spoor(MathF.Min(1,q+.02f))-Spoor(MathF.Max(0,q-.02f)));d=(d-SZ*d.Z).Normalized();return new Basis(d,SZ.Cross(d),SZ)*new Basis(SY,-.55f*Ease(t,.88f,1.0f)*(1-Ease(t,1.05f,1.16f))+.1f*MathF.Sin(t*22)*Ease(t,.5f,.6f)*(1-Ease(t,1.0f,1.05f)));}
        var hub=f.Hub("Acid snail",Vector3.Zero);ThreeMove(hub,Way,Head,t=>1.18f);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // Foot and neck are one soft body with a frilled edge. The shell is a real coil, thick at the mouth.
        P(ThreeSpun(f,"Snail foot",-SX*1.15f+SZ*.16f,SX,[(0,0),(.12f,.1f),(.27f,.5f),(.36f,1.1f),(.36f,1.6f),(.31f,2.0f),(.2f,2.24f),(0,2.32f)],18,ThreeHiveAcid,Surface.Mint));for(int i=0;i<9;i++)foreach(float e in new[]{-1f,1f})P(f.Ovoid("Foot frill",new Vector3(-.75f+.2f*i,e*(.3f+.05f*MathF.Sin(i*.4f)),.08f),SX,.17f,.24f,i%2==0?ThreeHiveCream:new Color("7cc71f"),Surface.Mint));P(ThreeSpun(f,"Snail neck",new Vector3(.7f,0,.2f),new Vector3(.7f,0,.72f).Normalized(),[(0,-.2f),(.32f,-.1f),(.29f,.3f),(.32f,.55f),(.22f,.78f),(0,.86f)],16,ThreeHiveAcid,Surface.Mint));
        foreach(float e in new[]{-1f,1f}){var root=new Vector3(1.2f,e*.14f,.86f);var tip=root+new Vector3(.26f,e*.26f,.62f);P(f.Limb("Eye stalk",root,tip,.12f,ThreeHiveAcid,Surface.Mint));P(f.Ovoid("Snail eye",tip,SZ,.27f,.27f,ThreeHiveCream,Surface.Mint));P(f.Ovoid("Eye pupil",tip+SX*.09f+SY*(e*.03f)-SY*.02f+SZ*.03f,SX,.15f,.12f,ThreeHiveDark,Surface.Mint));P(f.Limb("Feeler",new Vector3(1.34f,e*.12f,.5f),new Vector3(1.6f,e*.2f,.36f),.08f,ThreeHiveAcid,Surface.Mint));}
        var mid=new Vector3(-.2f,0,1.0f);for(int i=0;i<26;i++){float q=i/25f,ang=-1.3f+q*MathF.Tau*2.15f,r=.68f*MathF.Pow(1-q,1.15f),w=.68f*MathF.Pow(1-q,.8f)+.1f;foreach(float e in new[]{-1f,1f}){var at=mid+new Vector3(MathF.Cos(-ang)*r,e*(.05f+.3f*q),MathF.Sin(-ang)*r);if(e<0&&q<.02f)continue;P(f.Ovoid("Shell coil",at,SY,w,w*.86f,i%4==0?ThreeHiveGold:i%2==0?ThreeHiveShell:new Color("b0702f"),Surface.Mint));}}foreach(float e in new[]{-1f,1f})P(f.Ovoid("Shell star",mid+SY*(e*.5f),SY,.2f,.16f,ThreeHiveRose,Surface.Mint));
        // The spoor: a wet raised track that lies in the grass exactly where it slid, then dries from the start.
        ThreeLoft(f,"Bright spoor",10,70,(u,v,t)=>{float lead=Along(t),dry=Ease(t,1.5f,2.2f)*lead;float q=dry+(lead-dry)*v;var d=(Spoor(MathF.Min(1,q+.02f))-Spoor(MathF.Max(0,q-.02f)));d=(d-SZ*d.Z).Normalized();float w=(u-.5f)*2;float wide=.4f*(1+.14f*MathF.Sin(q*37));float cap=MathF.Min(1,MathF.Min(v,1-v)*12);return Spoor(q)+SZ.Cross(d)*(w*wide*cap)+SZ*(.05f+.09f*(1-w*w)*cap);},ThreeMatter(new("6da80c"),ThreeHiveAcid,Colors.White,.96f,.4f,new(2,16),new(0,.6f),.76f),.42f,2.24f,.06f,0);
        for(int i=0;i<9;i++){int k=i;float q=(i+.6f)/9;float born=.52f+.53f*MathF.Pow(q,.8f)+.05f;var at=Spoor(q)+side*(.2f*(i%2==0?1:-1))+SZ*.1f;ThreePuff(f,"Acid fume",t=>at+SZ*(1.0f*(1-MathF.Exp(-MathF.Max(0,t-born)*2.6f))),t=>.17f*Ease(t,born,born+.12f)*(1-Ease(t,born+.35f,born+.75f))+.001f,k,ThreeReek(new("35560f"),new("a5d84a"),new("f6ffd0")),born,born+.77f);}
        HcBurst(c,HcWorld(foe,.35f),1.05f,2.5f,1);var hit=HcFoot(c,foe)-road*.45f+SZ*.7f;for(int i=0;i<9;i++){int k=i;float ang=i*2.4f;var v=side*(1.5f*MathF.Cos(ang))+SZ*(2.2f+.7f*MathF.Sin(ang*1.7f))-road*.6f;ThreePuff(f,"Acid splash",t=>{float g=MathF.Max(0,t-1.05f);return hit+v*g-SZ*(5.4f*g*g);},t=>(.16f+.05f*(k%3))*Ease(t,1.05f,1.1f)*(1-Ease(t,1.5f,1.66f))+.001f,k,ThreeMatter(new("6da80c"),ThreeHiveAcid,Colors.White,1,.45f,new(3,4),new(0,1),.74f),1.05f,1.67f);}
        if(s.Miss)ThreeShrug(f,c,foe,1.3f,2.4f);return .52f;
    }

    // ── Tik · the swatter ────────────────────────────────────────────────────
    float ThreeSwatter(Casting c)
    {
        c.Beats(.5f,1.18f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var home=HcCrown(c,id)+SZ*2.0f+x*1.1f;var hit=HcChest(c,foe)+cam*.55f;
        // The palm of the paddle is the origin. The handle hangs along -y, the slapping face looks along +z.
        var flatTo=(cam*.75f+SZ*.45f).Normalized();var y1=(x*.55f+SZ*.8f);y1=(y1-flatTo*y1.Dot(flatTo)).Normalized();Basis Rest=new(y1.Cross(flatTo).Normalized(),y1,flatTo);
        Vector3 Way(float t){var up=hit+SZ*1.9f-x*1.5f;var p=(home-SZ*(4.6f*(1-Ease(t,.02f,.42f)))).Lerp(up,Ease(t,1.18f,1.44f))+SZ*(.5f*Crest(Math.Clamp((t-1.18f)/.26f,0,1)));p=p.Lerp(hit,MathF.Pow(Math.Clamp((t-1.44f)/.16f,0,1),2));return p+(cam*.5f+SZ*.7f-x*.3f)*Ease(t,1.74f,2.0f)-SZ*(6.2f*MathF.Pow(Ease(t,2.2f,2.7f),1.5f));}
        Basis Lean(float t)=>new Basis(cam,.5f*(1-Ease(t,1.18f,1.44f))+.08f*MathF.Sin(t*6)*(1-Ease(t,1.1f,1.2f)))*Rest*new Basis(SX,-.95f*Ease(t,1.2f,1.42f)*(1-MathF.Pow(Math.Clamp((t-1.44f)/.16f,0,1),2))+.3f*Crest(Math.Clamp((t-1.6f)/.3f,0,1)));
        var hub=f.Hub("Hive swatter",Vector3.Zero);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Swatter handle",-SY*1.05f,-SY,[(0,0),(.1f,0),(.1f,1.4f),(.17f,1.5f),(.19f,1.9f),(.13f,2.3f),(.17f,2.42f),(0,2.5f)],14,ThreeHiveShell,Surface.Mint));P(ThreeSpun(f,"Handle ferrule",-SY*1.0f,-SY,[(0,0),(.2f,0),(.24f,.12f),(.16f,.34f),(0,.34f)],14,ThreeHiveGold,Surface.Mint));for(int i=0;i<3;i++)P(ThreeSpun(f,"Grip wrap",-SY*(2.66f+.2f*i),SY,[(.12f,-.05f),(.22f,0),(.12f,.05f)],12,ThreeHiveFire,Surface.Mint));
        // Nineteen wax cells make the paddle. Three of them hold fire.
        float r=.3f;int cell=0;(float X,float Y)[] fire=[(0,.52f),(-.45f,-.26f),(.45f,-.26f)];for(int q=-2;q<=2;q++)for(int w=-2;w<=2;w++){if(Math.Abs(q+w)>2)continue;var at=new Vector3(r*MathF.Sqrt(3)*(q+w*.5f),r*1.5f*w,0);int k=cell++;bool rim=Math.Max(Math.Abs(q),Math.Max(Math.Abs(w),Math.Abs(q+w)))==2;var wall=ThreeSpun(f,"Wax cell",at,SZ,[(.2f,-.1f),(.3f,-.1f),(.31f,.1f),(.21f,.12f),(.2f,-.1f)],6,rim?ThreeHiveShell:ThreeHiveGold,Surface.Mint);P(wall);}
        for(int i=0;i<3;i++){int k=i;var at=new Vector3(fire[i].X*1.0f,fire[i].Y,.06f);var coal=f.Hub("Charge cell",at);On(coal,hub);coal.Animate=(p,t)=>{p.Node.Position=at;p.Node.Scale=Vector3.One*MathF.Max(.001f,ThreeCharge(full,t,k,1.6f));};On(ThreeSpun(f,"Held fire",at,SZ,[(0,-.05f),(.36f,-.03f),(.32f,.12f),(.15f,.24f),(0,.27f)],6,ThreeHiveFire,Surface.Mint,.35f),coal).Natural=true;On(f.Ovoid("Fire heart",at+SZ*.2f,SZ,.24f,.16f,new Color("ffe9a0"),Surface.Mint,.5f),coal).Natural=true;}
        if(full)for(int i=0;i<3;i++){float at=.56f+.16f*i;var w0=Way(at+.03f)+Lean(at+.03f)*new Vector3(fire[i].X,fire[i].Y,.3f);Brief(f.Light("Charge caught",w0,1.5f,new Color("ffb04a"),Surface.Starburst,.9f),at,.15f);}
        HcBurst(c,HcWorld(foe,.45f),1.6f,full?3.0f:2.2f,1);Slivers(f,hit,SX+SZ*.5f,1.7f,8,ThreeHiveCream,1.61f,.12f);
        // Every spent cell is its own burst of fire, one after another.
        if(full){for(int n=0;n<3;n++){float at=1.61f+.13f*n;int q=n;var core=HcChest(c,foe)+x*(fire[n].X*1.5f)+SZ*(fire[n].Y*1.2f)+cam*.35f;for(int i=0;i<9;i++){int k=i;float z=1-1.7f*(i+.5f)/9,ang=i*2.4f+n;var d=x*(MathF.Cos(ang)*MathF.Sqrt(MathF.Max(0,1-z*z)))+cam*(MathF.Sin(ang)*.5f)+SZ*z;ThreePuff(f,"Cell fire",t=>{float g=MathF.Max(0,t-at);return core+d*((.95f+.15f*q)*(1-MathF.Exp(-g*12)))+SZ*(1.2f*g-1.5f*g*g);},t=>(.4f-.03f*(k%3))*(1-MathF.Exp(-MathF.Max(0,t-at)*18))*(1-Ease(t,at+.22f,at+.56f))+.001f,k*1.7f+q,ThreeFlare(k),at,at+.58f);}Brief(f.Light("Cell burst",core+cam*.4f,2.1f+.4f*n,new Color("ffd27a"),Surface.Starburst,.95f),at,.15f);if(n>0){HcBurst(c,HcWorld(foe,.45f),at,2.2f,0);ThreeFlinch(c,foe,at,.05f);}}
            if(s.Improved){// The foe's own armour: two plates that swing aside before the paddle and so stop nothing.
                var seat=hit+cam*.35f;foreach(float e in new[]{-1f,1f}){float q=e;var pivot=seat+x*(e*.8f);var plate=f.Hub("Armour plate",pivot);ThreeMove(plate,t=>pivot-SZ*(2.6f*(1-Ease(t,.9f,1.16f))+5.4f*MathF.Pow(Ease(t,2.1f,2.6f),1.5f)),t=>new Basis(SZ,q*1.75f*Ease(t,1.46f,1.57f)),t=>t<.88f?.001f:1);On(ThreeSlab(f,"Plate steel",pivot-x*(e*.4f),x*e,SZ,[new(-.38f,-.7f),new(.3f,-.8f),new(.42f,-.3f),new(.42f,.5f),new(.2f,.8f),new(-.38f,.7f)],.14f,new Color("8fa6cc"),Surface.Mint,.05f),plate).Natural=true;foreach(float z in new[]{-.5f,.5f})On(f.Ovoid("Plate rivet",pivot-x*(e*.2f)+SZ*z+cam*.1f,cam,.14f,.1f,ThreeHiveGold,Surface.Mint),plate).Natural=true;}}}
        return 1.18f;
    }

    // ── Ziri · the dragonfly ─────────────────────────────────────────────────
    float ThreeDragonfly(Casting c)
    {
        c.Beats(.5f,1.3f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var perch=HcCrown(c,id)+SZ*1.35f+x*1.2f;var prey=HcChest(c,foe)+cam*.55f+SZ*.15f;var hand=HcCrown(c,id)+SZ*.8f+x*.9f;
        // Three darts: out along the low side, back along the high side. Without charges only the first is flown.
        float[] strike=[1.6f,2.02f,2.44f];int darts=full?3:1;
        Vector3 Way(float t){var p=perch+SZ*(.12f*MathF.Sin(t*9))+x*(.1f*MathF.Sin(t*6))+(SZ*3.6f-x*2.4f)*(1-Ease(t,.03f,.44f));for(int i=0;i<darts;i++){float hit=strike[i],go=hit-(i==0?.3f:.2f),back=hit+.2f;if(t>=go&&t<hit){float u=MathF.Pow((t-go)/(hit-go),i==0?1.6f:1.2f);return (i==0?perch:hand).Lerp(prey,u)-SZ*(.6f*4*u*(1-u))+flat*(.5f*4*u*(1-u));}if(t>=hit&&t<back){float u=(t-hit)/(back-hit);return prey.Lerp(hand,u)+SZ*((1.1f+.3f*i)*4*u*(1-u));}if(t>=back)p=hand;}
            float last=strike[darts-1]+.2f;return t<last?p:hand+(SZ*8.4f+x*2.6f)*MathF.Pow(Ease(t,last+.06f,last+.42f),1.4f);}
        Vector3 Nose(float t){var v=Way(t+.02f)-Way(t-.02f);var still=(prey-perch).Normalized();return v.Length()<.05f?still:(v.Normalized()*MathF.Min(1,v.Length()*2)+still*MathF.Max(0,1-v.Length()*2)).Normalized();}
        Basis Lean(float t){var d=Nose(t);var z=(SZ*.8f+cam*.75f);z=(z-d*z.Dot(d)).Normalized();return new Basis(d,z.Cross(d).Normalized(),z);}
        var hub=f.Hub("Glass dragonfly",Vector3.Zero);ThreeMove(hub,Way,Lean,t=>1.12f);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(f.Ovoid("Thorax",Vector3.Zero,SX,.52f,.82f,new Color("2f8fd0"),Surface.Mint));P(f.Ovoid("Thorax plate",SZ*.16f,SX,.36f,.66f,ThreeHiveMint,Surface.Mint));P(f.Ovoid("Dragonfly head",SX*.52f,SY,.36f,.46f,new Color("2f8fd0"),Surface.Mint));foreach(float e in new[]{-1f,1f}){P(f.Ovoid("Dragonfly eye",new Vector3(.58f,e*.2f,.08f),SX,.34f,.34f,ThreeHiveRose,Surface.Mint));P(f.Ovoid("Eye glint",new Vector3(.68f,e*.24f,.2f),SX,.09f,.09f,Colors.White,Surface.Mint));P(f.Limb("Jaw hook",new Vector3(.72f,e*.1f,-.08f),new Vector3(.9f,e*.02f,-.14f),.07f,ThreeHiveGold,Surface.Mint));for(int i=0;i<3;i++){var k0=new Vector3(.24f-.2f*i,e*.18f,-.16f);var k1=k0+new Vector3(.12f,e*.22f,-.16f);P(f.Limb("Leg",k0,k1,.06f,ThreeHiveDark,Surface.Mint));P(f.Limb("Shin",k1,k1+new Vector3(.18f,-e*.06f,-.24f),.05f,ThreeHiveDark,Surface.Mint));}}
        for(int i=0;i<8;i++){float a=-.42f-.27f*i;P(f.Ovoid("Tail bead",new Vector3(a,0,.02f*i),SX,.24f-.012f*i,.32f,i%2==0?new Color("2f8fd0"):ThreeHiveSky,Surface.Mint));}P(ThreeSpun(f,"Tail fork",new Vector3(-2.5f,0,.16f),-SX,[(0,0),(.14f,0),(.05f,.2f),(0,.34f)],6,ThreeHiveGold,Surface.Mint));
        // Four veined glass wings on their own hinges.
        for(int n=0;n<4;n++){float e=n%2==0?-1:1;bool rear=n>1;int k=n;var root=new Vector3(rear?-.14f:.16f,e*.16f,.2f);var wing=f.Hub("Wing hinge",root);On(wing,hub);wing.Animate=(p,t)=>{p.Node.Position=root;p.Node.Basis=new Basis(SX,e*(.18f+.5f*MathF.Sin(t*58+(k>1?1.5f:0))))*new Basis(SZ,e*(rear?.34f:-.16f));};float z=rear?.9f:1;var glass=ThreeSlab(f,"Glass wing",root,SY*e,SX*-e,[new(0,-.07f),new(.5f*z,-.2f),new(1.2f*z,-.26f),new(1.72f*z,-.16f),new(1.86f*z,.0f),new(1.66f*z,.14f),new(1.0f*z,.16f),new(.4f*z,.1f),new(0,.06f)],.05f,new Color("bff0ff"),Surface.Mint,.02f,.28f);On(glass,wing).Natural=true;On(f.Limb("Wing vein",root,root+SY*(e*1.7f*z),.05f,ThreeHiveSky,Surface.Mint),wing).Natural=true;On(f.Ovoid("Wing spot",root+SY*(e*1.6f*z)+SZ*.03f,SY,.16f,.22f,ThreeHiveGold,Surface.Mint),wing).Natural=true;}
        // Charges sit along the back as three gold beads and each dart spends one.
        for(int i=0;i<3;i++){int k=i;var at=new Vector3(.2f-.24f*i,0,.38f);var bead=f.Hub("Back charge",at);On(bead,hub);bead.Animate=(p,t)=>{p.Node.Position=at;p.Node.Scale=Vector3.One*MathF.Max(.001f,ThreeCharge(full,t,k,strike[k]));};On(f.Ovoid("Charge bead",at,SZ,.24f,.24f,ThreeHiveGold,Surface.Mint),bead).Natural=true;if(full)Brief(f.Light("Bead lit",perch+Lean(.7f)*at+cam*.2f,1.1f,ThreeHiveGold,Surface.Starburst,.85f),.54f+.16f*i,.14f);}
        for(int i=0;i<darts;i++){int k=i;float at=strike[i];HcBurst(c,HcWorld(foe,.45f),at,i==0?2.8f:1.4f,i==0?1:0);if(i>0)ThreeFlinch(c,foe,at,.04f);Slivers(f,prey,SX+SZ*.5f,i==0?1.9f:1.1f,i==0?11:6,ThreeHiveSky,at,.11f);HcWake(f,"Dart line",u=>(k==0?perch:hand).Lerp(prey,u)-SZ*(2.4f*u*(1-u))+flat*(2f*u*(1-u)),at-(i==0?.28f:.19f),i==0?.28f:.19f,9,.32f,Colors.White,ThreeHiveSky);if(!full)break;
            // The piece of time it carries home in its legs.
            var loot=f.Hub("Stolen piece",Vector3.Zero);loot.StartAt=at;ThreeMove(loot,g=>g<.2f?Way(at+g)+Lean(at+g)*new Vector3(.1f,0,-.42f):hand.Lerp(HcChest(c,id)+SZ*.3f,Ease(g,.2f,.3f)),g=>new Basis(cam,g*7),g=>1-Ease(g,.3f,.34f));On(ThreeSlab(f,"Time wedge",Vector3.Zero,x,SZ,[new(-.24f,-.15f),new(.2f,-.15f),new(.3f,.15f),new(-.14f,.15f)],.2f,ThreeCool,Surface.Mint,.04f),loot).Natural=true;
            Brief(f.Light("Piece kept",hand-SZ*.4f+cam*.4f,1.4f,ThreeHiveSky,Surface.Starburst,.85f),at+.22f,.13f);}
        return 1.3f;
    }

    // ── Rix · the paintbrush ─────────────────────────────────────────────────
    float ThreePaintbrush(Casting c)
    {
        c.Beats(.44f,.78f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var o=HcChest(c,foe)+cam*.85f;var home=HcCrown(c,id)+SZ*1.4f+x*1.3f;
        // Strokes: from, to, begin. The third charge only paints when awakened, and it goes first.
        var strokes=new List<(Vector3 A,Vector3 B,float At,Color Tone,string Name)>();if(full){if(s.Improved)strokes.Add((o+x*1.0f+up*1.2f,o-x*1.0f+up*.95f,.84f,ThreeHiveMint,"Strip"));strokes.Add((o-x*1.05f+up*.62f,o+x*1.05f+up*.35f,s.Improved?1.04f:.98f,ThreeHiveFire,"Brand"));strokes.Add((o+x*1.0f-up*.2f,o-x*1.0f-up*.5f,1.22f,ThreeHiveViolet,"Break"));}
        Vector3 Way(float t){var p=home-SZ*(4.2f*(1-Ease(t,.02f,.4f)))+SZ*(.08f*MathF.Sin(t*7));var last=home;if(strokes.Count>0&&t>.78f){p=home.Lerp(strokes[0].A,Ease(t,.78f,strokes[0].At));for(int i=0;i<strokes.Count;i++){var q=strokes[i];if(t>=q.At)p=q.A.Lerp(q.B,Ease(t,q.At,q.At+.13f));if(i+1<strokes.Count&&t>=q.At+.13f)p=q.B.Lerp(strokes[i+1].A,Ease(t,q.At+.13f,strokes[i+1].At))+cam*(.3f*Crest(Math.Clamp((t-q.At-.13f)/MathF.Max(.02f,strokes[i+1].At-q.At-.13f),0,1)));}last=strokes[^1].B;}
            if(t>1.36f){var high=o+up*1.5f-x*1.3f+cam*.2f;p=last.Lerp(high,Ease(t,1.36f,1.5f)).Lerp(o-up*.05f-x*.2f+cam*.1f,MathF.Pow(Math.Clamp((t-1.5f)/.1f,0,1),1.6f));}return p+ThreeLoose(t,1.86f,.5f,-x*1.0f+cam*.4f,5.2f);}
        // The bristles lead while it paints. For the blow it turns over and strikes with the brass heel of the handle.
        Basis Lean(float t){float a=-.5f;foreach(var q in strokes){float sgn=(q.B-q.A).Dot(x)>0?1:-1;a+=(-.55f*sgn+.5f-(a+.5f)*1f)*Ease(t,q.At-.06f,q.At+.02f);}a+=(MathF.PI*.86f-a)*Ease(t,1.36f,1.5f);a+=.75f*Ease(t,1.5f,1.6f);return new Basis(cam,a-.1f*MathF.Sin(t*6)*(1-Ease(t,.7f,.8f)));}
        var z0=Vector3.Zero;var hub=f.Hub("Great paintbrush",z0);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // Origin near the ferrule: tufts below, handle above.
        P(ThreeSlab(f,"Brass ferrule",up*.12f,x,up,[new(-.62f,-.3f),new(.62f,-.3f),new(.56f,.3f),new(-.56f,.3f)],.42f,ThreeHiveGold,Surface.Mint,.07f));foreach(float e in new[]{-.14f,.3f})P(ThreeSlab(f,"Ferrule bead",up*e,x,up,ThreeBoxed(1.3f,.09f),.48f,new Color("d8902a"),Surface.Mint,.03f));for(int i=0;i<3;i++)P(f.Ovoid("Ferrule rivet",up*.1f+x*(.34f*(i-1))+cam*.22f,cam,.12f,.08f,ThreeHiveCream,Surface.Mint));
        P(ThreeSlab(f,"Brush handle",up*.4f,x,up,[new(-.52f,0),new(.52f,0),new(.44f,.3f),new(.2f,.62f),new(.17f,1.1f),new(.26f,1.6f),new(.2f,1.95f),new(-.2f,1.95f),new(-.26f,1.6f),new(-.17f,1.1f),new(-.2f,.62f),new(-.44f,.3f)],.3f,ThreeHiveShell,Surface.Mint,.1f));P(ThreeSpun(f,"Brass heel",up*2.28f,up,[(0,0),(.28f,0),(.34f,.12f),(.34f,.34f),(.2f,.48f),(0,.5f)],16,ThreeHiveGold,Surface.Mint));
        for(int i=0;i<11;i++){float w=(i-5)/5f;for(int d=0;d<2;d++){var root=up*-.16f+x*(w*.52f)+cam*(d==0?.1f:-.1f);P(ThreeSpun(f,"Bristle lock",root,(-up*1f+x*(w*.16f)).Normalized(),[(0,-.05f),(.085f,0),(.09f,.45f),(.05f,.78f-.08f*(i%3)),(0,.95f-.1f*(i%3))],7,(i+d)%2==0?ThreeHiveCream:new Color("e0c088"),Surface.Mint));}}
        // Three scent wells in the handle, lit by the charges.
        Color[] well=[ThreeHiveFire,ThreeHiveViolet,ThreeHiveMint];for(int i=0;i<3;i++){int k=i;var at=up*(.86f+.4f*i)+cam*.16f;float spent=k==0?1.0f:k==1?1.24f:s.Improved?.86f:1.6f;P(ThreeSpun(f,"Scent well",at,cam,[(.1f,-.03f),(.17f,0),(.15f,.06f),(.1f,.05f)],14,ThreeHiveGold,Surface.Mint));var lamp=f.Hub("Scent charge",at);On(lamp,hub);lamp.Animate=(p,t)=>{p.Node.Position=at;p.Node.Scale=Vector3.One*MathF.Max(.001f,full?Ease(t,.42f+.09f*k,.5f+.09f*k)*(1-Ease(t,spent,spent+.08f)):0);};On(f.Ovoid("Scent drop",at+cam*.05f,cam,.25f,.2f,well[i],Surface.Mint),lamp).Natural=true;}
        // Wet paint stands proud of the foe, runs, and lets go of it as one falling skin.
        foreach(var q in strokes){var (a,b,at,tone,name)=q;var along=(b-a).Normalized();var off=cam.Cross(along).Normalized();float drop=2.36f+.06f*strokes.IndexOf(q),reach=(b-a).Length();
            // Every bristle lock leaves its own track, so the ends are ragged and the ground shows between the last hairs.
            for(int lane=0;lane<9;lane++){int k=lane;float w=(k-4)/4f,head=.09f*MathF.Abs(MathF.Sin(k*2.3f)),tail=1.06f-.24f*MathF.Abs(MathF.Sin(k*1.7f+at*5));var hue=k%3==0?tone.Darkened(.22f):k%3==1?tone:tone.Lightened(.2f);
                ThreeLoft(f,name+" paint",26,6,(u,v,t)=>{float lead=Ease(t,at,at+.13f);float p=head+(tail-head)*u;float y=(v-.5f)*2;float taper=MathF.Min(1,MathF.Min(u*7,(1-u)*3.2f))+.02f;float g=MathF.Max(0,t-drop-.012f*k);float run=k==1||k==3||k==0?Ease(t,at+.15f,at+.9f)*(.34f+.1f*k)*MathF.Pow(MathF.Max(0,1-MathF.Abs(u-.3f-.12f*k)*9),2):0;return a.Lerp(b,MathF.Min(p,lead*tail))-cam*(.4f-.02f*MathF.Sin(k*2f))+off*(w*.36f+y*.062f*taper+.05f*MathF.Sin(p*5+k*.4f)-w*.05f*u)+cam*(.05f*MathF.Sqrt(MathF.Max(0,1-y*y))*taper+.16f*MathF.Sin(p*MathF.PI))-SZ*(run+9f*g*g);},ThreeMatter(hue.Darkened(.4f),hue,hue.Lightened(.3f),1,.12f,new(3,14*reach),new(0,0),.9f),at,drop+.62f,0,0);}
            if(name=="Strip"){ThreeLifted(f,c,foe,"atkup",at+.1f,-.9f);continue;}}
        HcBurst(c,HcWorld(foe,.45f),1.6f,2.9f,1);Slivers(f,o-cam*.3f,SX+SZ*.5f,2.0f,10,full?ThreeHiveFire:ThreeHiveCream,1.61f,.13f);if(full)Slivers(f,o-cam*.3f,SX-SZ*.5f,1.8f,8,ThreeHiveViolet,1.62f,.13f);Brief(f.Light("Heel lands",o+cam*.3f,2.2f,ThreeHiveCream,Surface.Starburst,.95f),1.6f,.16f);return .78f;
    }

    // ── Luma · the honey dipper ──────────────────────────────────────────────
    float ThreeHoneyDipper(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var home=HcCrown(c,id)+SZ*1.7f+x*1.0f;var hit=HcChest(c,foe)+cam*.5f+SZ*.1f;var mouth=HcCrown(c,id)+SZ*.25f+x*.45f;
        Vector3 Way(float t){var high=hit+SZ*2.0f-x*1.0f;var p=(home-SZ*(4.4f*(1-Ease(t,.02f,.42f)))).Lerp(high,Ease(t,1.2f,1.45f)).Lerp(hit,MathF.Pow(Math.Clamp((t-1.45f)/.15f,0,1),2));if(!full)return p+ThreeLoose(t,1.84f,.5f,-x,5.4f);p=p.Lerp(home+SZ*.35f,Ease(t,1.78f,2.06f))+SZ*(.7f*Crest(Math.Clamp((t-1.78f)/.28f,0,1)));return p+SZ*(5.0f*MathF.Pow(Ease(t,2.62f,3.0f),1.5f));}
        Basis Lean(float t)=>new Basis(cam,.55f-1.15f*Ease(t,1.2f,1.45f)+1.3f*MathF.Pow(Math.Clamp((t-1.45f)/.15f,0,1),2)-(full?.62f*Ease(t,1.78f,2.06f):0)+.06f*MathF.Sin(t*6));
        var hub=f.Hub("Honey dipper",Vector3.Zero);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // Seven turned plates on a core, a waisted handle, a bead at the end.
        float[] rad=[.4f,.58f,.7f,.74f,.7f,.58f,.4f];P(f.Limb("Dipper core",-SZ*.8f,SZ*1.0f,.4f,ThreeHiveShell,Surface.Mint));for(int i=0;i<7;i++){float z=-.72f+.24f*i;P(ThreeSpun(f,"Dipper plate",SZ*z,SZ,[(0,-.07f),(rad[i]-.05f,-.07f),(rad[i],-.02f),(rad[i],.02f),(rad[i]-.05f,.07f),(0,.07f)],24,i%2==0?new Color("d08a3c"):new Color("b3702a"),Surface.Mint));}P(ThreeSpun(f,"Dipper handle",SZ*.95f,SZ,[(0,0),(.2f,0),(.12f,.24f),(.12f,1.3f),(.18f,1.55f),(.22f,1.75f),(.13f,1.98f),(0,2.02f)],16,ThreeHiveShell,Surface.Mint));P(ThreeSpun(f,"Handle crown",SZ*2.88f,SZ,[(0,0),(.2f,0),(.26f,.12f),(.14f,.26f),(0,.3f)],8,ThreeHiveGold,Surface.Mint));P(ThreeSpun(f,"Handle band",SZ*1.2f,SZ,[(.12f,-.06f),(.2f,0),(.12f,.06f)],16,ThreeHiveGold,Surface.Mint));
        var jelly=ThreeMatter(new("e08a10"),new("ffd35c"),Colors.White,.97f,.5f,new(3,4),new(0,-.7f),.82f);
        if(full){
            // Three fat rings of royal jelly fill the grooves as the charges come in, and leave one by one.
            float[] take=[2.08f,2.24f,2.4f];for(int i=0;i<3;i++){int k=i;float z=-.48f+.48f*i;var ring=f.Hub("Jelly ring",SZ*z);On(ring,hub);ring.Animate=(p,t)=>{float a=Ease(t,.52f+.16f*k,.66f+.16f*k)*(1-Ease(t,take[k],take[k]+.1f));p.Node.Position=SZ*z;p.Node.Scale=new Vector3(1,1,1)*MathF.Max(.001f,a);};float w=i==1?.8f:.66f;var roll=ThreeSpun(f,"Royal jelly",SZ*z,SZ,[(.3f,-.13f),(w-.08f,-.16f),(w,-.06f),(w+.02f,.05f),(w-.08f,.15f),(.3f,.13f),(.3f,-.13f)],22,ThreeHiveGold,Surface.Mint,.22f);On(roll,ring).Natural=true;for(int j=0;j<4;j++){float a=j*1.7f+i;float hang=.2f+.12f*(j%3);On(f.Ovoid("Jelly run",SZ*(z-hang*.5f-.05f)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(w-.03f),SZ,.17f,hang+.2f,ThreeHiveGold,Surface.Mint,.22f),ring).Natural=true;}Brief(f.Light("Groove filled",home+SZ*(z*.8f)+cam*.7f,1.4f,ThreeHiveGold,Surface.Starburst,.85f),.56f+.16f*i,.15f);}
            // It pulls away from the foe with strings that stretch, thin and snap back up.
            for(int i=0;i<4;i++){int k=i;float a=i*1.6f;var at=hit+x*(.4f*MathF.Cos(a))+SZ*(.35f*MathF.Sin(a))-cam*.2f;ThreeTube(f,"Jelly string",20,8,(u,t)=>{float snap=Ease(t,1.96f+.02f*k,2.08f+.02f*k);var top=Way(t)-SZ*.5f+x*(.2f*MathF.Cos(a));var p=at.Lerp(top,snap+(1-snap)*u);return p-SZ*(.5f*4*u*(1-u)*Ease(t,1.8f,1.95f)*(1-snap));},(u,t)=>(.12f-.075f*Ease(t,1.78f,1.98f)*MathF.Sin(u*MathF.PI))*(1-Ease(t,2.0f+.02f*k,2.1f+.02f*k))+.001f,jelly,1.66f,2.13f+.02f*k,.03f,0);}
            for(int i=0;i<3;i++){int k=i;float go=take[i],land=go+.19f;ThreeTurn(f,"Falling jelly",18,14,t=>{float u=Math.Clamp((t-go)/.19f,0,1);var from=Way(t)+Lean(t)*(SZ*(-.7f));return from.Lerp(mouth,u*u);},t=>Basis.Identity,(u,v,t)=>{float a=v*MathF.PI;float fat=.25f*Ease(t,go,go+.08f)*(1-Ease(t,land,land+.08f));return (fat*MathF.Sin(a)*(1-.35f*MathF.Cos(a)*-1f)+.001f,-.38f*MathF.Cos(a)*Ease(t,go,go+.08f)*(1-Ease(t,land,land+.08f)));},jelly,go,land+.09f,0,0);Brief(f.Light("Fed",mouth+cam*.4f,1.5f+.3f*i,new Color("ffe9a0"),Surface.Starburst,.9f),land,.14f);}
            }
        HcBurst(c,HcWorld(foe,.45f),1.6f,3.0f,1);Slivers(f,hit,SX+SZ*.5f,1.9f,11,full?ThreeHiveGold:ThreeHiveCream,1.61f,.14f);if(full)for(int i=0;i<9;i++){int k=i;float a=i*2.4f;var v=x*(2.0f*MathF.Cos(a))+cam*.5f+SZ*(1.6f+1.2f*MathF.Sin(a*1.3f));ThreePuff(f,"Jelly splash",t=>{float g=MathF.Max(0,t-1.6f);return hit+v*g-SZ*(5.6f*g*g);},t=>(.17f+.05f*(k%3))*Ease(t,1.6f,1.64f)*(1-Ease(t,2.1f,2.3f))+.001f,k,jelly,1.6f,2.31f);}return 1.2f;
    }

    // ── Skit · the centipede ─────────────────────────────────────────────────
    float ThreeCentipede(Casting c)
    {
        c.Beats(.5f,1.0f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,anchor=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var me=HcFoot(c,id);var others=c.Marks.Where(m=>m!=anchor).ToArray();
        // One fixed road through the air, measured by length. The whole body runs along it nose first.
        var knots=new List<Vector3>{me+x*1.2f-flat*1.0f-SZ*7.5f,me+x*1.2f-flat*1.0f-SZ*2.0f,me+x*1.3f-flat*.9f+SZ*1.0f,me+x*1.0f-flat*1.3f+SZ*2.8f,me+x*1.7f-flat*2.0f+SZ*3.6f,me+x*2.5f-flat*2.6f+SZ*3.0f};int rear=knots.Count-1;foreach(int m in others){knots.Add(HcChest(c,m)-x*1.0f+flat*.9f+SZ*.7f);knots.Add(HcChest(c,m)+flat*1.0f+SZ*.1f);knots.Add(HcChest(c,m)+x*1.2f+flat*.7f+SZ*.6f);}
        var hub0=HcChest(c,anchor);int bite=knots.Count;knots.Add(hub0+flat*.9f+cam*.2f+SZ*.05f);for(int i=1;i<=14;i++){float a=-i*MathF.PI/4;knots.Add(hub0+(flat*MathF.Cos(a)-x*MathF.Sin(a))*(1.12f-.012f*i)+SZ*(-.5f+.16f*i));}
        var road=new List<Vector3>();var run=new List<float>();float biteAt=0,rearAt=0;for(int i=0;i<knots.Count-1;i++){Vector3 K(int j)=>knots[Math.Clamp(j,0,knots.Count-1)];if(i==bite)biteAt=run[^1];if(i==rear)rearAt=run[^1];for(int j=0;j<8;j++){float u=j/8f;var a=K(i-1);var b=K(i);var d=K(i+1);var e=K(i+2);var p=.5f*(2*b+(d-a)*u+(2*a-5*b+4*d-e)*(u*u)+(3*b-a-3*d+e)*(u*u*u));run.Add(road.Count==0?0:run[^1]+road[^1].DistanceTo(p));road.Add(p);}}
        Vector3 At(float l){l=Math.Clamp(l,0,run[^1]-.001f);int lo=0,hi=run.Count-1;while(hi-lo>1){int m=(lo+hi)/2;if(run[m]<=l)lo=m;else hi=m;}return road[lo].Lerp(road[hi],(l-run[lo])/MathF.Max(.0001f,run[hi]-run[lo]));}
        float end=MathF.Min(run[^1]-.05f,biteAt+7.4f);float Head(float t)=>rearAt*Ease(t,.02f,.48f)+.25f*MathF.Sin(t*7)*Ease(t,.4f,.5f)*(1-Ease(t,.94f,1.0f))+(biteAt-rearAt)*MathF.Pow(Math.Clamp((t-1.0f)/.6f,0,1),1.35f)+(end-biteAt)*Ease(t,1.68f,2.14f);
        Vector3 Sink(float t)=>-SZ*(5.2f*MathF.Pow(Ease(t,2.58f,3.02f),1.5f));const int N=17;float pitch=.43f;
        for(int i=0;i<N;i++){int k=i;float lag=k*pitch,z=k==0?1.12f:1-.028f*k;var seg=f.Hub(k==0?"Centipede head":"Centipede ring",Vector3.Zero);
            Basis Turn(float t){float l=Head(t)-lag;var d=At(l+.12f)-At(l-.12f);d=d.LengthSquared()<1e-6f?SZ:d.Normalized();var nup=(SZ*.55f+cam*.85f);nup-=d*nup.Dot(d);nup=nup.LengthSquared()<1e-4f?d.Cross(x).Normalized():nup.Normalized();return new Basis(d,nup.Cross(d).Normalized(),nup);}
            ThreeMove(seg,t=>At(Head(t)-lag)+Sink(t),Turn,t=>z*1.12f);Piece P(Piece p){On(p,seg).Natural=true;return p;}bool lit=k is 3 or 7 or 11;
            if(k==0){P(f.Ovoid("Head shell",Vector3.Zero,SX,.62f,.66f,new Color("ff7a3c"),Surface.Mint));foreach(float e in new[]{-1f,1f}){P(f.Ovoid("Centipede eye",new Vector3(.2f,e*.17f,.22f),SX,.17f,.17f,ThreeHiveAcid,Surface.Mint));P(ThreeSlab(f,"Fang",new Vector3(.26f,e*.2f,-.02f),SX,SY*e,[new(-.05f,0),new(.22f,.14f),new(.44f,.06f),new(.52f,-.14f),new(.34f,-.04f),new(.18f,-.02f)],.12f,ThreeHiveCream,Surface.Mint,.03f));for(int j=0;j<5;j++){Vector3 F(float q)=>new(.2f+.95f*q,e*(.1f+.5f*q*q),.24f+.5f*MathF.Sin(q*2.2f));P(f.Limb("Antenna",F(j/5f),F((j+1.1f)/5f),.06f,ThreeHiveGold,Surface.Mint));}}}
            else{P(f.Ovoid("Ring plate",Vector3.Zero,SX,.56f,.5f,k%2==0?new Color("6a35a8"):new Color("8748cc"),Surface.Mint));P(ThreeSlab(f,"Back scale",SZ*.2f,SX,SY,[new(-.24f,-.2f),new(.12f,-.24f),new(.26f,0),new(.12f,.24f),new(-.24f,.2f)],.14f,k%2==0?ThreeHiveDark.Lightened(.1f):ThreeHiveViolet,Surface.Mint,.04f));
                foreach(float e in new[]{-1f,1f}){var root=new Vector3(0,e*.22f,-.04f);var leg=f.Hub("Leg joint",root);On(leg,seg);leg.Animate=(p,t)=>{p.Node.Position=root;p.Node.Basis=new Basis(SZ,.42f*MathF.Sin(Head(t)*5-k*1.1f+(e>0?1.6f:0)));};On(f.Limb("Leg",root,root+new Vector3(.04f,e*.3f,.1f),.085f,ThreeHiveGold,Surface.Mint),leg).Natural=true;On(f.Limb("Claw",root+new Vector3(.04f,e*.3f,.1f),root+new Vector3(-.04f,e*.6f,-.14f),.065f,ThreeHiveFire,Surface.Mint),leg).Natural=true;}
                if(k==N-1)foreach(float e in new[]{-1f,1f})P(f.Limb("Tail spur",new Vector3(-.2f,e*.08f,0),new Vector3(-.75f,e*.26f,.12f),.08f,ThreeHiveGold,Surface.Mint));}
            if(lit){int q=(k-3)/4;var lamp=f.Hub("Ring charge",SZ*.3f);On(lamp,seg);lamp.Animate=(p,t)=>{p.Node.Position=SZ*.3f;p.Node.Scale=Vector3.One*MathF.Max(.001f,ThreeCharge(full,t,q,2.16f));};On(f.Ovoid("Charge pearl",SZ*.3f,SZ,.36f,.36f,ThreeHiveGold,Surface.Mint),lamp).Natural=true;}}
        foreach(int m in c.Marks){bool first=m==anchor;HcBurst(c,HcWorld(m,.45f),1.6f,first?2.6f:2.0f,1);Slivers(f,HcChest(c,m)+cam*.4f,SX+SZ*.5f,1.7f,8,ThreeHiveViolet.Lightened(.2f),1.61f,.12f);if(!full)continue;
            // Shed claws hook into the ground round each foe's boots: that is the slow.
            var g=HcFoot(c,m);for(int i=0;i<6;i++){int k=i;float a=i*1.05f+.4f,born=1.74f+.03f*i;var d=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var at=g+d*.85f;var hook=ThreeSlab(f,"Shed claw",at+SZ*.2f,-d,SZ,[new(-.22f,-.3f),new(-.02f,-.3f),new(.04f,.0f),new(.3f,.26f),new(-.04f,.3f),new(-.22f,.06f)],.14f,i%2==0?ThreeHiveGold:ThreeHiveFire,Surface.Mint,.04f);hook.Natural=true;ThreeMove(hook,t=>at+SZ*(.2f+2.0f*MathF.Pow(1-Math.Clamp((t-born)/.14f,0,1),1.5f)-1.3f*Ease(t,2.68f+.02f*k,2.96f)),null,t=>t<born?.001f:1);}
            }
        if(full){Brief(f.Light("Coil shuts",hub0+cam*1.0f+SZ*.3f,3.0f,ThreeHiveGold,Surface.Starburst,.95f),2.16f,.2f);HcBurst(c,HcWorld(anchor,.5f),2.16f,1.5f,0);ThreeFlinch(c,anchor,2.16f,.05f);if(s.Miss)ThreeShrug(f,c,anchor,2.24f,3.04f,.55f);}
        return 1.0f;
    }
}
