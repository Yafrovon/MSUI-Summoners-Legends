using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Skeletal Mage. Bone and frost made into household things. The five books are stronger when an ally's shield was
// broken since the last turn: the splinters of that shield fly in first and become part of the subject.
public partial class Valley
{
    static readonly Color ThreeCryptBone=new("f6ead0"),ThreeCryptOld=new("cdb68a"),ThreeCryptBlue=new("4fb4ff"),ThreeCryptIce=new("bfeaff"),ThreeCryptRed=new("e2375f"),ThreeCryptDark=new("2b2346"),ThreeCryptGold=new("f0b84a"),ThreeCryptTeal=new("3fdcc0"),ThreeCryptPlum=new("8a4fd6");

    static void ThreeCastsMage(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Skeletal Mage:1:Marrow Dart"]=((v,c)=>v.ThreeFishbone(c),.08f,CastMode.Stand);
        t["catalog:Skeletal Mage:2:Rattle"]=((v,c)=>v.ThreeBeadCurtain(c),.08f,CastMode.Stand);
        t["catalog:Skeletal Mage:2:Bone Dust"]=((v,c)=>v.ThreePowderPuff(c),.06f,CastMode.Stand);
        t["book:Venn"]=((v,c)=>v.ThreeEggBeater(c),.1f,CastMode.Stand);
        t["book:Hesh"]=((v,c)=>v.ThreeIceTray(c),.1f,CastMode.Stand);
        t["book:Nox"]=((v,c)=>v.ThreeCastanets(c),.09f,CastMode.Stand);
        t["book:Arel"]=((v,c)=>v.ThreeIgloo(c),.04f,CastMode.Stand);
        t["book:Rasp"]=((v,c)=>v.ThreeFineComb(c),.1f,CastMode.Stand);
    }
    // Splinters of the ally's broken shield: they hang where it broke, then fly one by one to where each cast wants them.
    void ThreeSplinters(Sculpt f,Casting c,int from,int n,float go,float each,Func<int,float,Vector3> to,Color tone)
    {
        var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var o=HcChest(c,from)+cam*.8f;
        for(int i=0;i<n;i++){int k=i;float a=i*MathF.Tau/n+.3f,r=.55f+.25f*(i%3),leave=go+each*i;var d=x*MathF.Cos(a)+up*MathF.Sin(a);var home=o+d*r;var hub=f.Hub("Shield splinter",home);Vector2[] cut=(i%3)switch{0=>[new(-.2f,-.16f),new(.22f,-.1f),new(.04f,.26f)],1=>[new(-.16f,-.2f),new(.12f,-.22f),new(.2f,.1f),new(-.06f,.2f)],_=>[new(-.24f,-.05f),new(.06f,-.2f),new(.24f,.12f)]};
            ThreeMove(hub,t=>{float q=Ease(t,leave,leave+.26f);var rest=o+d*(r*Ease(t,.04f,.2f))+SZ*(.06f*MathF.Sin(t*5+k));return rest.Lerp(to(k,t),q)+SZ*(.9f*Crest(q*.999f));},t=>new Basis(cam,a+t*3)*new Basis(x,.4f*MathF.Sin(t*4+k)),t=>Ease(t,.04f,.16f)*(t<leave+.26f?1:.001f));On(ThreeSlab(f,"Splinter glass",home,x,up,cut,.09f,tone,Surface.Mint,.02f,.45f),hub).Natural=true;}
    }

    // ── Marrow Dart · the fishbone ───────────────────────────────────────────
    float ThreeFishbone(Casting c)
    {
        c.Beats(.3f,.46f,.86f,1.88f);
        var f=DrillFloor(c,1.92f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var home=HcCrown(c,id)+SZ*.75f+x*.9f;var hit=HcChest(c,foe)+cam*.35f;var way=HcLob(home,hit,.9f);float leave=s.Miss?.86f:1.3f;
        Vector3 Way(float t)=>way(MathF.Pow(Math.Clamp((t-.46f)/.26f,0,1),1.25f))-SZ*(2.6f*(1-Ease(t,.02f,.26f)))+ThreeLoose(t,leave,.4f,-x*.7f+cam*.4f,4.4f);var d0=(hit-home).Normalized();
        Basis Lean(float t){float u=Math.Clamp((t-.46f)/.26f,0,1);var d=(way(MathF.Min(1,u+.05f))-way(MathF.Max(0,u-.05f))).Normalized();return new Basis(cam,-1.1f*Ease(t,leave,leave+.36f)+.1f*MathF.Sin(t*24)*(1-Ease(t,.8f,1.1f)))*ThreePointed(t<.46f?d0:d,cam);}
        // Head leads along x. The spine bends as it swims; ribs shorten to the tail.
        var hub=f.Hub("Fishbone",Vector3.Zero);ThreeMove(hub,Way,Lean,t=>1.05f);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSlab(f,"Fish skull",SX*.0f,SX,SY,[new(-.62f,-.3f),new(-.3f,-.44f),new(.1f,-.36f),new(.42f,-.16f),new(.2f,-.02f),new(.5f,.08f),new(.2f,.36f),new(-.2f,.46f),new(-.62f,.3f)],.3f,ThreeCryptBone,Surface.Mint,.08f));P(f.Ovoid("Fish socket",new Vector3(-.12f,.16f,.15f),SZ,.28f,.14f,ThreeCryptDark,Surface.Mint));P(f.Ovoid("Fish ember",new Vector3(-.12f,.16f,.21f),SZ,.13f,.1f,ThreeCryptRed,Surface.Mint));for(int i=0;i<4;i++)P(ThreeSpun(f,"Fish tooth",new Vector3(.12f+.09f*i,-.1f+.02f*i,.02f),i%2==0?SY:-SY,[(0,-.05f),(.05f,0),(0,.13f)],5,Colors.White,Surface.Mint));P(ThreeSlab(f,"Gill bone",new Vector3(-.56f,0,.1f),SX,SY,[new(-.1f,-.34f),new(.06f,-.24f),new(.1f,0),new(.06f,.24f),new(-.1f,.34f),new(-.02f,0)],.12f,ThreeCryptOld,Surface.Mint,.03f));
        const int n=9;for(int i=0;i<n;i++){int k=i;float bx=-.72f-.24f*i;var joint=f.Hub("Spine joint",SX*bx);On(joint,hub);joint.Animate=(p,t)=>{float sway=.16f*MathF.Sin(t*26-k*.7f)*(k/8f)*(1-Ease(t,.72f,.8f)*.7f);p.Node.Position=new Vector3(bx,sway,0);p.Node.Basis=new Basis(SZ,sway*.9f);};Piece J(Piece p){On(p,joint).Natural=true;return p;}var o=SX*bx;
            var marrow=f.Ovoid("Vertebra",o,SX,.2f,.26f,ThreeCryptBone,Surface.Mint);J(marrow);J(f.Limb("Spine",o-SX*.14f,o+SX*.14f,.1f,ThreeCryptRed,Surface.Mint));if(i<n-1){float len=.62f-.055f*i;foreach(float e in new[]{-1f,1f})J(ThreeSlab(f,"Rib bone",o,SX,SY*e,[new(-.05f,.04f),new(.05f,.04f),new(-.08f,len*.6f),new(-.26f,len),new(-.18f,len*.55f)],.09f,i%2==0?ThreeCryptBone:ThreeCryptOld,Surface.Mint,.02f));}
            else foreach(float e in new[]{-1f,1f})J(ThreeSlab(f,"Tail bone",o,-SX,SY*e,[new(0,.02f),new(.3f,.06f),new(.66f,.44f),new(.4f,.4f),new(.12f,.22f)],.11f,ThreeCryptBone,Surface.Mint,.03f));}
        // The marrow burns white on the way: red drops are shed and the trail turns pale.
        for(int i=0;i<8;i++){int k=i;float born=.48f+.028f*i;var at=way(MathF.Pow((born-.46f)/.26f,1.25f));ThreePuff(f,"Shed marrow",t=>at-SZ*(3.2f*MathF.Pow(MathF.Max(0,t-born),2))+x*(.1f*(k%3-1)),t=>.13f*Ease(t,born,born+.05f)*(1-Ease(t,born+.35f,born+.6f))+.001f,k,ThreeMatter(new("7a1030"),ThreeCryptRed,Colors.White,1,.45f,new(3,4),new(0,1),.8f-.03f*i),born,born+.62f);}HcWake(f,"White wake",u=>way(u),.46f,.26f,10,.4f,Colors.White,ThreeCryptIce);
        HcBurst(c,HcWorld(foe,.45f),.72f,1.7f,1);Slivers(f,hit,SX+SZ*.5f,1.4f,7,ThreeCryptBone,.73f,.12f);if(s.Miss){ThreeShrug(f,c,foe,.92f,1.8f);return .46f;}
        for(int i=0;i<5;i++){int k=i;float born=.84f+.07f*i;var drop=f.Ovoid("Marrow venom",hit,SZ,.14f,.24f,ThreeCryptTeal,Surface.Mint);drop.Natural=true;var at=hit-d0*(.3f+.34f*i);ThreeMove(drop,t=>at-SZ*(5*MathF.Pow(MathF.Max(0,t-born-.08f),2)),null,t=>t<born||t>born+.66f?.001f:Ease(t,born,born+.08f));}return .46f;
    }

    // ── Rattle · the bead curtain ────────────────────────────────────────────
    float ThreeBeadCurtain(Casting c)
    {
        c.Beats(.44f,.8f,1.46f,2.6f);
        var f=DrillFloor(c,2.62f);var s=ThreeStudy!;var (mid,along,_)=ThreeRank(c,c.Marks);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var spread=c.Marks.Select(m=>(HcFoot(c,m)-mid).Dot(x)).ToArray();float half=MathF.Max(2.2f,(spread.Max()-spread.Min())*.5f+1.1f);var center=mid+x*((spread.Max()+spread.Min())*.5f);
        // The rail follows the foes: it is laid along their line, not square to the lens.
        var lineDir=c.Marks.Length>1?(HcFoot(c,c.Marks[0])-HcFoot(c,c.Marks[1])):x;lineDir-=SZ*lineDir.Z;lineDir=lineDir.LengthSquared()<.01f?x:lineDir.Normalized();if(lineDir.Dot(x)<0)lineDir=-lineDir;var toFoe=-SZ.Cross(lineDir);if(toFoe.Dot(flat)>0)toFoe=-toFoe;
        var rail=center-toFoe*1.55f+SZ*3.15f;Vector3 Rail(float t)=>rail+SZ*(3.8f*(1-Ease(t,.02f,.42f)))+toFoe*(.55f*Ease(t,.86f,1.05f)-.4f*Ease(t,1.1f,1.24f)+.4f*Ease(t,1.28f,1.39f)-.55f*Ease(t,1.5f,1.8f))+SZ*(5.4f*MathF.Pow(Ease(t,1.96f,2.42f),1.5f));
        var hub=f.Hub("Curtain rail",rail);ThreeMove(hub,Rail);Piece P(Piece p){On(p,hub).Natural=true;return p;}P(f.Limb("Long bone rail",rail-lineDir*half,rail+lineDir*half,.2f,ThreeCryptBone,Surface.Mint));foreach(float e in new[]{-1f,1f}){P(f.Ovoid("Rail knuckle",rail+lineDir*(e*(half+.1f))+SZ*.12f,lineDir,.36f,.34f,ThreeCryptBone,Surface.Mint));P(f.Ovoid("Rail knuckle",rail+lineDir*(e*(half+.1f))-SZ*.12f,lineDir,.36f,.34f,ThreeCryptBone,Surface.Mint));}P(ThreeSlab(f,"Rail skull",rail+flat*.2f+SZ*.08f,x,SZ,ThreeOval(.62f,.62f,14),.4f,ThreeCryptBone,Surface.Mint,.12f));foreach(float e in new[]{-1f,1f})P(f.Ovoid("Rail eye",rail+flat*.42f+x*(.14f*e)+SZ*.08f,flat,.19f,.12f,ThreeCryptRed,Surface.Mint));
        float Swing(float t,float lag){t-=lag;return 1.0f*(-.35f*Ease(t,.82f,.94f)+1.25f*Ease(t,.95f,1.05f)-1.35f*Ease(t,1.1f,1.26f)+1.4f*Ease(t,1.29f,1.39f)-.95f*Ease(t,1.44f,1.62f))+.16f*MathF.Sin((t-1.62f)*13)*MathF.Exp(-MathF.Max(0,t-1.62f)*3)*Ease(t,1.62f,1.7f)+.07f*MathF.Sin(t*8+lag*60);}
        int strands=11;for(int i=0;i<strands;i++){float q=(i+.5f)/strands*2-1;var top=lineDir*(q*(half-.12f));int k=i;int beads=8-(i%3==1?1:0);float length=0;
            for(int j=0;j<beads;j++){int row=j;float size=(j%4)switch{0=>.24f,1=>.17f,2=>.3f,_=>.19f};length+=size*.5f+.06f;float down=length+.08f;length+=size*.5f+.06f;Vector3 Hang(float t){float a=Swing(t,.007f*row+.004f*(k%3));float bend=a*(.7f+.045f*row);return top+toFoe*(MathF.Sin(bend)*down)-SZ*(MathF.Cos(bend)*down);}
                var bead=f.Hub("Curtain bead",rail);On(bead,hub);bead.Animate=(p,t)=>{p.Node.Position=Hang(t);p.Node.Basis=new Basis(lineDir,-Swing(t,.007f*row)*.8f)*new Basis(SZ,k+row+t*(row%2==0?2:-2));};var tone=(i+j)%5==0?ThreeCryptRed:(i+j)%5==2?ThreeCryptBlue:(j%2==0?ThreeCryptBone:ThreeCryptOld);
                if(j%4==2){On(f.Limb("Knuckle bone",rail-SZ*(size*.55f),rail+SZ*(size*.55f),.12f,tone,Surface.Mint),bead).Natural=true;foreach(float e in new[]{-1f,1f})On(f.Ovoid("Bone end",rail+SZ*(e*size*.55f),x,.19f,.19f,tone,Surface.Mint),bead).Natural=true;}else On(f.Ovoid("Bone bead",rail,SZ,size,size*1.05f,tone,Surface.Mint),bead).Natural=true;}}
        for(int i=0;i<strands;i++){float q=(i+.5f)/strands*2-1;var top=lineDir*(q*(half-.12f));int k=i;ThreeTube(f,"Curtain cord",18,5,(u,t)=>{float row=u*8;float a=Swing(t,.007f*row+.004f*(k%3));float bend=a*(.7f+.045f*row),down=u*2.75f;return Rail(t)+top+toFoe*(MathF.Sin(bend)*down)-SZ*(MathF.Cos(bend)*down);},(u,t)=>.028f,ThreeCarvedSkin(ThreeCryptRed.Darkened(.35f),ThreeCryptRed,ThreeCryptOld,.1f),.02f,2.58f,0,0);}
        foreach(int m in c.Marks){HcBurst(c,HcWorld(m,.45f),1.05f,1.7f,1);HcBurst(c,HcWorld(m,.45f),1.39f,1.9f,1);ThreeFlinch(c,m,1.39f,.06f);var o=HcChest(c,m)+cam*.4f;Slivers(f,o,SX+SZ*.5f,1.6f,7,ThreeCryptBone,1.06f,.12f);Slivers(f,o,-SZ+x*.3f,1.7f,8,ThreeCryptIce,1.4f,.12f);
            // Loose beads rain down and lie under the boots, which is what slows them.
            if(s.Miss){ThreeShrug(f,c,m,1.56f,2.5f);continue;}var g=HcFoot(c,m);for(int i=0;i<10;i++){int k=i;float a=i*2.4f,r=.45f+.09f*i,start=1.39f+.012f*i;var land=g+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,.13f);float z=.2f+.06f*(i%3);var bead=f.Ovoid("Rolling bead",land,SZ,z,z,i%4==0?ThreeCryptRed:i%4==2?ThreeCryptBlue:ThreeCryptBone,Surface.Mint);bead.Natural=true;ThreeMove(bead,t=>{float u=Math.Clamp((t-start)/.26f,0,1);return o.Lerp(land,u)+SZ*(1.2f*u*(1-u)*2+.22f*MathF.Abs(MathF.Sin((t-start-.26f)*14))*MathF.Exp(-MathF.Max(0,t-start-.26f)*7)*(u<1?0:1))-SZ*(.5f*Ease(t,2.2f+.01f*k,2.46f));},null,t=>t<start?.001f:1);}}
        return .8f;
    }

    // ── Bone Dust · the powder puff ──────────────────────────────────────────
    float ThreePowderPuff(Casting c)
    {
        c.Beats(.42f,.74f,1.2f,2.6f);
        var f=DrillFloor(c,2.62f);var s=ThreeStudy!;int id=c.Who.Id,foe=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var stand=HcCrown(c,id)+SZ*.75f+x*1.5f;var face=HcCrown(c,foe)-SZ*.35f+cam*.6f;
        // The compact: a round case whose lid holds a mirror. It snaps open, lets the puff out and shuts on nothing.
        Vector3 Case(float t)=>stand-SZ*(3.4f*(1-Ease(t,.02f,.3f))+4.8f*MathF.Pow(Ease(t,1.9f,2.4f),1.5f))+SZ*(.05f*MathF.Sin(t*6));var box=f.Hub("Compact",stand);var tray=(SZ*.72f+cam*.7f).Normalized();var ty=(tray.Cross(x)).Normalized();ThreeMove(box,Case,t=>new Basis(cam,.08f*MathF.Sin(t*5)));Piece P(Piece p){On(p,box).Natural=true;return p;}
        P(ThreeSpun(f,"Compact case",stand,tray,[(0,-.2f),(.7f,-.2f),(.86f,-.08f),(.86f,.08f),(.72f,.1f),(.68f,.0f),(0,.0f)],30,ThreeCryptPlum,Surface.Mint));P(ThreeSpun(f,"Pressed dust",stand+tray*.01f,tray,[(0,0),(.66f,0),(.6f,.06f),(0,.08f)],26,ThreeCryptBone,Surface.Mint));P(ThreeSpun(f,"Case trim",stand,tray,[(.82f,-.05f),(.93f,0),(.82f,.05f)],30,ThreeCryptGold,Surface.Mint));P(ThreeSlab(f,"Case clasp",stand-ty*.9f,x,tray,ThreeBoxed(.3f,.2f),.14f,ThreeCryptGold,Surface.Mint,.03f));
        var hinge=stand+ty*.86f;var lid=f.Hub("Compact lid",hinge);On(lid,box);lid.Animate=(p,t)=>{p.Node.Position=hinge-stand;p.Node.Basis=new Basis(x,1.75f*Ease(t,.3f,.44f)-1.75f*Ease(t,1.68f,1.84f)-.0f);};var lm=stand+tray*.14f;On(ThreeSpun(f,"Lid shell",lm,tray,[(0,.1f),(.7f,.1f),(.86f,.0f),(.84f,-.04f),(0,-.04f)],30,ThreeCryptPlum,Surface.Mint),lid).Natural=true;On(ThreeSpun(f,"Lid mirror",lm-tray*.05f,-tray,[(0,0),(.68f,0),(.64f,.04f),(0,.04f)],30,ThreeCryptIce,Surface.Mint),lid).Natural=true;On(ThreeSlab(f,"Lid skull",lm+tray*.12f,x,ty,ThreeOval(.4f,.42f,14),.12f,ThreeCryptBone,Surface.Mint,.04f),lid).Natural=true;foreach(float e in new[]{-1f,1f})On(f.Ovoid("Lid eye",lm+tray*.2f+x*(.09f*e)+ty*.02f,tray,.12f,.07f,ThreeCryptDark,Surface.Mint),lid).Natural=true;
        // The puff itself, soft with a ribbon handle. It takes the caster's harm with it when there is one.
        var way=HcLob(stand+tray*.5f,face,1.0f);var toFace=(face-stand).Normalized();Vector3 Puff(float t){float dab=.18f*Crest(Math.Clamp((t-.52f)/.1f,0,1))+.18f*Crest(Math.Clamp((t-.63f)/.1f,0,1));var rest=Case(MathF.Min(t,.74f))+tray*(.3f+.45f*Ease(t,.4f,.52f)-dab*1.6f);var p=t<.74f?rest:way(MathF.Pow(Math.Clamp((t-.74f)/.31f,0,1),1.4f)).Lerp(rest,1-Ease(t,.74f,.8f));p+=(-toFace*.7f+SZ*.2f)*Ease(t,1.12f,1.22f)*(1-Ease(t,1.24f,1.3f));p+=(-toFace*.7f+SZ*.2f)*Ease(t,1.38f,1.48f);return p+ThreeLoose(t,1.5f,.46f,-x*.6f,5.6f);}
        Basis Turn(float t){var n=tray.Lerp(-toFace,Ease(t,.76f,1.0f)).Normalized();var a=(x-n*x.Dot(n)).Normalized();return new Basis(a,n.Cross(a).Normalized(),n);}
        var puff=f.Hub("Powder puff",Vector3.Zero);ThreeMove(puff,Puff,Turn,t=>(t<.36f?.001f:1)*(1+.12f*Crest(Math.Clamp((t-1.04f)/.14f,0,1))));Piece Q(Piece p){On(p,puff).Natural=true;return p;}Q(ThreeSpun(f,"Puff back",SZ*.1f,SZ,[(0,-.08f),(.5f,-.08f),(.56f,.02f),(.4f,.13f),(0,.16f)],26,new Color("ff9ab8"),Surface.Mint));Q(ThreeSlab(f,"Ribbon loop",SZ*.36f,SX,SZ,[new(-.36f,-.1f),new(-.3f,.16f),new(0,.24f),new(.3f,.16f),new(.36f,-.1f),new(.22f,-.1f),new(.16f,.06f),new(0,.11f),new(-.16f,.06f),new(-.22f,-.1f)],.2f,ThreeCryptRed,Surface.Mint,.03f));for(int ring=0;ring<3;ring++){int m=ring==0?13:ring==1?9:4;for(int i=0;i<m;i++){float a=i*MathF.Tau/m+ring*.4f,r=.52f-.2f*ring;Q(f.Ovoid("Puff tuft",new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,-.12f-.05f*ring),new Vector3(MathF.Cos(a)*.6f,MathF.Sin(a)*.6f,-1).Normalized(),.27f,.32f,(i+ring)%3==0?new Color("ffd7e2"):new Color("fff4f0"),Surface.Mint));}}
        // Two dabs, then a cloud that hangs on this one face and sinks off it.
        var dust=ThreeReek(new("8d7a5c"),new("e9d9b4"),Colors.White);for(int hit=0;hit<2;hit++){float at=hit==0?1.05f:1.33f;int h=hit;HcBurst(c,HcWorld(foe,.7f),at,h==0?2.3f:1.2f,h==0?1:0);if(h==1)ThreeFlinch(c,foe,at,.03f);for(int i=0;i<13;i++){int k=i+h*13;float a=i*2.4f+h,z=1-2f*(i+.5f)/13,r=MathF.Sqrt(MathF.Max(0,1-z*z));var d=x*(MathF.Cos(a)*r)+cam*(MathF.Sin(a)*r*.6f)+SZ*(z*.8f);bool cling=!s.Miss&&i%2==0;ThreePuff(f,"Bone dust",t=>{float g=MathF.Max(0,t-at);return face-cam*.1f+d*((cling?.72f:1.25f)*(1-MathF.Exp(-g*9)))-SZ*((cling?.2f:.7f)*g*g+(cling?2.6f*MathF.Pow(MathF.Max(0,t-2.05f),2):0));},t=>(.3f+.05f*(k%3))*(1-MathF.Exp(-MathF.Max(0,t-at)*16))*(cling?1-Ease(t,2.1f,2.5f):1-Ease(t,at+.25f,at+.65f))+.001f,k*1.3f,dust,at,cling?2.52f:at+.67f);}}
        if(!s.Off){ThreeEssence(f,c,"defdown",.1f,1.42f,t=>{var over=HcCrown(c,id)+SZ*1.0f-x*.55f;return t<.52f?over:over.Lerp(Puff(t)+cam*.45f,Ease(t,.52f,.7f));},t=>.62f*Ease(t,.1f,.22f)*(1-Ease(t,1.34f,1.42f)));}
        if(s.Miss)ThreeShrug(f,c,foe,1.36f,2.4f,-.5f);return .74f;
    }

    // ── Venn · the egg beater ────────────────────────────────────────────────
    float ThreeEggBeater(Casting c)
    {
        c.Beats(.5f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,ally=s.Pick;var (mid,_,_)=ThreeRank(c,c.Marks);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var home=HcCrown(c,id)+SZ*.9f+x*1.5f;var pit=mid+flat*.7f+SZ*.55f;
        // Origin at the tips of the whisks. The handle is up.
        Vector3 Way(float t){var p=home-SZ*(4.0f*(1-Ease(t,.02f,.42f)));p=p.Lerp(pit,Ease(t,1.24f,1.52f))+SZ*(1.3f*Crest(Math.Clamp((t-1.24f)/.28f,0,1)));return p+x*(.12f*MathF.Sin(t*16)*Ease(t,1.52f,1.6f)*(1-Ease(t,2.3f,2.4f)))+SZ*(5.8f*MathF.Pow(Ease(t,2.36f,2.8f),1.5f));}
        float Crank(float t)=>3*t+26*Ease(t,1.0f,2.4f);var hub=f.Hub("Egg beater",Vector3.Zero);ThreeMove(hub,Way,t=>new Basis(cam,-.12f+.05f*MathF.Sin(t*9)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(f.Limb("Beater spine",SZ*1.25f,SZ*2.5f,.18f,ThreeCryptGold,Surface.Mint));P(ThreeSlab(f,"Beater yoke",SZ*1.3f,x,SZ,ThreeBoxed(1.0f,.2f),.26f,ThreeCryptGold,Surface.Mint,.05f));P(ThreeSpun(f,"Thigh handle",SZ*2.45f,SZ,[(0,0),(.24f,.02f),(.17f,.16f),(.13f,.5f),(.2f,.72f),(.3f,.82f),(.26f,.98f),(0,1.02f)],14,ThreeCryptBone,Surface.Mint));P(ThreeSpun(f,"Handle band",SZ*2.5f,SZ,[(.16f,-.06f),(.29f,0),(.16f,.06f)],16,ThreeCryptRed,Surface.Mint));
        var gearAt=SZ*1.85f+cam*.24f;var gear=f.Hub("Beater gear",gearAt);On(gear,hub);gear.Animate=(p,t)=>{p.Node.Position=gearAt;p.Node.Basis=new Basis(cam,-Crank(t)*.5f);};var up=cam.Cross(x).Normalized();On(ThreeSlab(f,"Gear teeth",gearAt,x,up,Enumerable.Range(0,36).Select(i=>{float a=i*MathF.Tau/36,r=i%4<2?.58f:.48f;return new Vector2(r*MathF.Cos(a),r*MathF.Sin(a));}).ToArray(),.14f,ThreeCryptRed,Surface.Mint,.03f),gear).Natural=true;On(ThreeSpun(f,"Gear boss",gearAt+cam*.06f,cam,[(0,0),(.2f,0),(.14f,.12f),(0,.14f)],14,ThreeCryptGold,Surface.Mint),gear).Natural=true;for(int i=0;i<3;i++){float a=i*MathF.Tau/3;On(f.Ovoid("Gear eye",gearAt+(x*MathF.Cos(a)+up*MathF.Sin(a))*.33f+cam*.05f,cam,.17f,.1f,ThreeCryptDark,Surface.Mint),gear).Natural=true;}On(f.Limb("Crank arm",gearAt+cam*.16f,gearAt+cam*.2f+x*.55f,.12f,ThreeCryptGold,Surface.Mint),gear).Natural=true;On(f.Limb("Crank knob",gearAt+cam*.16f+x*.55f,gearAt+cam*.5f+x*.55f,.2f,ThreeCryptBone,Surface.Mint),gear).Natural=true;
        foreach(float e in new[]{-1f,1f}){float q=e;var foot=x*(.34f*e);var whisk=f.Hub("Whisk",foot);On(whisk,hub);whisk.Animate=(p,t)=>{p.Node.Position=foot;p.Node.Basis=new Basis(SZ,q*Crank(t));};On(f.Limb("Whisk axle",foot+SZ*.0f,foot+SZ*1.3f,.09f,ThreeCryptGold,Surface.Mint),whisk).Natural=true;for(int b=0;b<4;b++){float a=b*MathF.PI/2;var d=x*MathF.Cos(a)+flat*MathF.Sin(a);Vector3 Rib(float u)=>foot+SZ*(1.15f*u)+d*(.42f*MathF.Pow(MathF.Sin(MathF.PI*MathF.Pow(u,.75f)),.8f));for(int j=0;j<7;j++)On(f.Limb("Whisk rib",Rib(j/7f+.001f),Rib(MathF.Min(.999f,(j+1.06f)/7f)),.095f,ThreeCryptBone,Surface.Mint),whisk).Natural=true;}}
        if(full){ThreeSplinters(f,c,ally,8,.5f,.07f,(k,t)=>Way(t)+SZ*(.5f+.1f*(k%3))+x*(.3f*(k%2==0?1:-1)),ThreePale);
            for(int i=0;i<8;i++){int k=i;float a0=i*MathF.PI/4,born=.76f+.07f*i;var chip=f.Hub("Whipped splinter",Vector3.Zero);chip.StartAt=born;ThreeMove(chip,g=>{float t=born+g;float a=a0+Crank(t)*.42f;float wide=.55f+2.0f*Ease(t,1.5f,1.64f)+.35f*MathF.Sin(k*2.1f);return Way(MathF.Min(t,2.36f))+x*(MathF.Cos(a)*wide*1.35f)+flat*(MathF.Sin(a)*wide*.8f)+SZ*(.45f+.16f*(k%4)+.2f*MathF.Sin(a*2)-6*MathF.Pow(MathF.Max(0,t-2.36f),2));},g=>new Basis(SZ,g*14+k)*new Basis(x,.5f),g=>born+g>2.84f?.001f:1.25f);On(ThreeSlab(f,"Splinter blade",Vector3.Zero,x,SZ,k%2==0?[new(-.2f,-.17f),new(.24f,-.1f),new(.04f,.28f)]:[new(-.24f,-.08f),new(.08f,-.2f),new(.26f,.14f)],.1f,ThreePale,Surface.Mint,.02f,.45f),chip).Natural=true;}}
        // The froth of ground bone climbs out of the whisks and is flung round in lumps.
        var foam=ThreeMatter(new("bda97c"),ThreeCryptBone,Colors.White,1,.3f,new(4,4),new(.3f,-.6f),.8f);for(int i=0;i<(full?26:16);i++){int k=i;float a0=i*2.4f,born=1.5f+.03f*(i%14),life=.6f+.05f*(i%4);ThreePuff(f,"Marrow froth",t=>{float g=MathF.Max(0,t-born);float a=a0+g*9*MathF.Exp(-g*1.6f);float w=.35f+(full?2.5f:1.9f)*(1-MathF.Exp(-g*4.5f));return pit+x*(MathF.Cos(a)*w)+flat*(MathF.Sin(a)*w*.75f)+SZ*(.15f+(1.4f+.3f*(k%3))*g-2.4f*g*g);},t=>(.24f+.06f*(k%4))*Ease(t,born,born+.1f)*(1-Ease(t,born+life*.55f,born+life))+.001f,k*1.1f,foam,born,born+life+.02f);}
        foreach(int m in c.Marks){HcBurst(c,HcWorld(m,.45f),1.6f,full?2.9f:2.2f,1);Slivers(f,HcChest(c,m)+cam*.4f,SX+SZ*.5f,1.8f,8,full?ThreePale:ThreeCryptBone,1.61f,.13f);if(full){ThreeFlinch(c,m,1.86f,.04f);}}
        if(full&&s.Improved){int m=c.Marks[0];var o=HcChest(c,m);HcBurst(c,HcWorld(m,.45f),2.2f,2.5f,1);ThreeFlinch(c,m,2.2f,.07f);for(int i=0;i<3;i++){int k=i;var from=pit+SZ*(1.2f+.3f*i)+x*(.5f*(i-1));var big=f.Hub("Last splinter",from);ThreeMove(big,t=>from.Lerp(o+cam*.3f+x*(.25f*(k-1)),MathF.Pow(Math.Clamp((t-2.02f-.03f*k)/.15f,0,1),1.5f))-SZ*(6*MathF.Pow(MathF.Max(0,t-2.3f),2)),t=>HcTurnTo(SX,(o-from).Normalized()),t=>t<2.0f||t>2.86f?.001f:1);On(ThreeSlab(f,"Splinter spear",from,SX,SY,[new(-.6f,-.1f),new(.1f,-.22f),new(.75f,0),new(.1f,.2f),new(-.5f,.12f)],.12f,ThreePale,Surface.Mint,.03f,.45f),big).Natural=true;}}
        return 1.24f;
    }

    // ── Hesh · the ice tray ──────────────────────────────────────────────────
    float ThreeIceTray(Casting c)
    {
        c.Beats(.5f,1.22f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,foe=s.Foes[0],ally=s.Pick;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var home=HcCrown(c,id)+SZ*1.45f+x*1.25f;var hit=HcChest(c,foe)+cam*.3f;
        Vector3 Way(float t)=>home-SZ*(4.2f*(1-Ease(t,.02f,.42f)))+SZ*(.07f*MathF.Sin(t*6)+.5f*Ease(t,1.0f,1.2f)-.3f*Ease(t,1.22f,1.3f))+ThreeLoose(t,2.0f,.55f,-x*.7f,5.8f);
        // Two halves that wring against each other: the crack that frees the cubes.
        float Wring(float t)=>.5f*Ease(t,1.06f,1.2f)-1.0f*Ease(t,1.21f,1.27f)+.5f*Ease(t,1.32f,1.6f);var face=(cam*.8f+SZ*.6f).Normalized();var fy=face.Cross(x).Normalized();var hub=f.Hub("Ice tray",home);ThreeMove(hub,Way,t=>new Basis(cam,-.12f));
        Vector3 Cell(int k)=>x*(-1.0f+.5f*(k%5))+fy*(k<5?-.27f:.27f);foreach(float e in new[]{-1f,1f}){float q=e;var part=f.Hub("Tray half",home);On(part,hub);part.Animate=(p,t)=>{p.Node.Position=Vector3.Zero;p.Node.Basis=new Basis(x,q*Wring(t));};void P(Piece p){On(p,part).Natural=true;}
            P(ThreeSlab(f,"Tray wall",home+x*(e*.66f)-face*.12f,x,fy,ThreeBoxed(1.32f,1.2f),.14f,ThreeCryptRed.Darkened(.1f),Surface.Mint,.04f));for(int i=0;i<4;i++)P(ThreeSlab(f,"Tray rib",home+x*(e*(.02f+.42f*i+.01f)),x,fy,ThreeBoxed(.08f,1.16f),.32f,ThreeCryptBone,Surface.Mint,.02f));foreach(float r in new[]{-.56f,0f,.56f})P(ThreeSlab(f,"Tray rail",home+x*(e*.66f)+fy*r,x,fy,ThreeBoxed(1.32f,.08f),.34f,ThreeCryptBone,Surface.Mint,.02f));P(ThreeSlab(f,"Tray grip",home+x*(e*1.5f),x,fy,[new(-.18f,-.4f),new(.16f*1,-.3f),new(.2f,.3f),new(-.18f,.4f)],.2f,ThreeCryptGold,Surface.Mint,.05f));}
        if(full)ThreeSplinters(f,c,ally,8,.48f,.06f,(k,t)=>Way(t)+Cell(k+1)+face*.1f,ThreePale);
        // Ten cubes jump out. In a broken-shield tray each has a splinter frozen in it.
        int cubes=10;var g0=HcFoot(c,foe);for(int i=0;i<cubes;i++){int k=i;float go=1.24f+.014f*i,land=1.56f+.018f*i;var at=Cell(i);bool green=i==4;var target=green?HcChest(c,id)+SZ*.3f:hit+x*(.55f*MathF.Cos(i*2.4f))+SZ*(.6f*MathF.Sin(i*2.4f));if(green){go=1.5f;land=2.0f;}var tone=green?ThreeGood:i%3==0?Colors.White:ThreeCryptIce;
            float a=k*MathF.Tau/8;int slot=k<4?k:k-1;var seat=g0+(x*MathF.Cos(slot*MathF.Tau/9)+cam*0+SZ.Cross(x)*MathF.Sin(slot*MathF.Tau/9))*.85f+SZ*.42f;var cube=f.Hub("Ice cube",home);ThreeMove(cube,t=>{var rest=Way(t)+new Basis(cam,-.12f)*(at+face*.06f)-face*(.25f*(1-Ease(t,.06f*k,.1f+.05f*k)));if(t<go)return rest;float u=Math.Clamp((t-go)/(land-go),0,1);var p=(home+at).Lerp(target,u)+SZ*((green?1.6f:1.3f)*4*u*(1-u));if(t>land&&!green){float h=t-land;if(full)p=target.Lerp(seat,Ease(t,land+.02f,land+.24f))+SZ*(.5f*Crest(Math.Clamp(h/.24f,0,1)))-SZ*(1.6f*MathF.Pow(Ease(t,2.7f,3.0f),1.4f));else p=target+(x*MathF.Cos(a)+cam*.4f)*(1.6f*h)+SZ*(1.6f*h-7*h*h);}return p;},t=>new Basis(x*.6f+SZ*.8f,t<go?0:(t<land+.24f||!full?(MathF.Min(t,land+(full?.24f:9))-go)*11:0)),t=>green&&t>land?MathF.Max(.001f,1-Ease(t,land,land+.06f)):t>2.9f&&!full?.001f:1);
            On(ThreeSlab(f,"Cube ice",home,x,fy,ThreeBoxed(.4f,.42f),.42f,tone,Surface.Mint,.08f,full&&!green?.12f:.06f),cube).Natural=true;if(full&&!green)On(ThreeSlab(f,"Frozen splinter",home+face*.22f,x,fy,[new(-.12f,-.1f),new(.14f,-.04f),new(.0f,.16f)],.05f,ThreeCryptBlue,Surface.Mint,.01f),cube).Natural=true;}
        HcBurst(c,HcWorld(foe,.45f),1.6f,2.8f,1);Slivers(f,hit,SX+SZ*.5f,1.9f,12,ThreeCryptIce,1.61f,.13f);Brief(f.Light("Cool draught",HcChest(c,id)+SZ*.3f+cam*.5f,2f,ThreeGood,Surface.Starburst,.9f),2.0f,.18f);
        if(full){// The ring of cubes freezes shut: ice blades grow up between them, tall behind and low in front.
            var back=SZ.Cross(x);for(int i=0;i<13;i++){int k=i;float a=i*MathF.Tau/13,born=1.96f+.014f*i;var d=x*MathF.Cos(a)+back*MathF.Sin(a);bool front=d.Dot(cam)>0;float tall=front?.75f+.2f*(i%2):1.5f+.45f*(i%3);var at=g0+d*.95f;var ice=ThreeSpun(f,"Frost needle",at,(SZ+d*(.12f+.1f*(i%2))).Normalized(),[(0,-.4f),(.26f,-.3f),(.22f,tall*.55f),(.1f,tall*.86f),(0,tall)],6,i%3==0?Colors.White:ThreeCryptIce,Surface.Mint);ice.Natural=true;ThreeMove(ice,t=>at-SZ*(2.2f*(1-MathF.Pow(Ease(t,born,born+.16f),.6f))+2.3f*MathF.Pow(Ease(t,2.74f+.008f*k,3.04f),1.3f)));}
            Brief(f.Light("Frozen shut",hit+cam*.8f,2.8f,ThreeCryptIce,Surface.Starburst,.95f),2.14f,.2f);}
        return 1.22f;
    }

    // ── Nox · the castanets ──────────────────────────────────────────────────
    float ThreeCastanets(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,ally=s.Pick;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var marks=ThreeAcross(c,c.Marks);var me=HcCrown(c,id)+SZ*1.35f+x*1.35f;var give=HcChest(c,id)+SZ*.3f;
        if(full)ThreeSplinters(f,c,ally,8,.48f,.06f,(k,t)=>me+x*(k%2==0?-.65f:.65f)+SZ*(.1f*(k%3)),ThreePale);
        for(int n=0;n<marks.Length;n++){int m=marks[n],q=n;var hit=HcChest(c,m)+cam*.55f+SZ*.1f;var start=me+x*((n-(marks.Length-1)*.5f)*1.5f);float over=full?2.02f:1.86f;
            Vector3 Way(float t)=>(start-SZ*(4.0f*(1-Ease(t,.02f+.05f*q,.4f+.05f*q)))+SZ*(.16f*MathF.Abs(MathF.Sin(t*11+q*1.6f))*(1-Ease(t,1.1f,1.2f)))).Lerp(hit,MathF.Pow(Math.Clamp((t-1.2f)/.36f,0,1),1.3f))+SZ*(1.2f*Crest(Math.Clamp((t-1.2f)/.36f,0,1)))+ThreeLoose(t,over+.22f,.5f,x*(q==0?-.7f:.7f)+cam*.3f,5.6f);
            // The gape: two warning clacks by the mage, one on the foe, one more to take the beat away.
            float Gape(float t){float g=.62f;foreach(float at in new[]{.66f+.06f*q,.96f+.06f*q})g-=.58f*Crest(Math.Clamp((t-at+.06f)/.12f,0,1));g+=.32f*Ease(t,1.24f,1.4f)-.86f*Ease(t,1.52f,1.6f)+.6f*Ease(t,1.68f,1.8f);if(full)g-=.6f*Ease(t,1.94f,2.02f)-.5f*Ease(t,2.12f,2.24f);return MathF.Max(.04f,g);}
            Basis Lean(float t)=>new Basis(cam,(q==0?.35f:-.35f)*(1-Ease(t,1.2f,1.5f))+.12f*MathF.Sin(t*9+q)*(1-Ease(t,1.4f,1.5f)));var hub=f.Hub("Castanet pair",start);ThreeMove(hub,Way,Lean,t=>1.06f);var knot=start+up*.95f;
            foreach(float e in new[]{-1f,1f}){float w=e;var shell=f.Hub("Castanet",knot);On(shell,hub);shell.Animate=(p,t)=>{p.Node.Position=knot-start;p.Node.Basis=new Basis(cam,w*Gape(t));};void P(Piece p){On(p,shell).Natural=true;}var bowl=start+x*(e*.05f);
                // A scalloped bone bowl seen half from the side, hollow toward its partner.
                P(ThreeSpun(f,"Castanet bowl",bowl,(x*e+cam*.35f).Normalized(),[(.3f,.04f),(.74f,-.02f),(.8f,.06f),(.72f,.22f),(.46f,.38f),(.2f,.44f),(0,.45f)],26,full?ThreeCryptBone:ThreeCryptOld,Surface.Mint));P(ThreeSpun(f,"Castanet lip",bowl,(x*e+cam*.35f).Normalized(),[(.7f,-.05f),(.83f,.0f),(.8f,.07f),(.7f,.04f),(.7f,-.05f)],26,ThreeCryptTeal,Surface.Mint));P(ThreeSlab(f,"Castanet ear",start+up*.82f+x*(e*.2f),x,up,[new(-.2f,-.2f),new(.2f,-.2f),new(.16f,.14f),new(-.16f,.14f)],.26f,ThreeCryptBone,Surface.Mint,.05f));var star=bowl+(x*e+cam*.35f).Normalized()*.36f+cam*.12f;P(f.Ovoid("Bowl stud",star,cam,.22f,.18f,ThreeCryptRed,Surface.Mint));for(int i=0;i<4;i++){float a=i*MathF.PI/2+.7f;P(f.Ovoid("Bowl dot",star+(SZ*MathF.Sin(a)+x*(e*.5f*MathF.Cos(a)))*.36f-(x*e)*.05f,cam,.11f,.1f,ThreeCryptTeal,Surface.Mint));}}
            void H(Piece p){On(p,hub).Natural=true;}H(ThreeSpun(f,"Cord knot",knot,cam,[(0,-.16f),(.2f,-.12f),(.24f,0),(.2f,.12f),(0,.16f)],14,ThreeCryptRed,Surface.Mint));foreach(float e in new[]{-1f,1f}){H(f.Limb("Cord loop",knot,knot+up*.42f+x*(e*.26f),.09f,ThreeCryptRed,Surface.Mint));H(f.Limb("Cord loop",knot+up*.42f+x*(e*.26f),knot+up*.62f,.09f,ThreeCryptRed,Surface.Mint));H(f.Limb("Cord tail",knot,knot+up*.12f+x*(e*.5f)-up*.3f,.08f,ThreeCryptRed,Surface.Mint));H(ThreeSpun(f,"Cord tassel",knot+x*(e*.5f)-up*.18f,-up,[(0,-.05f),(.09f,0),(.13f,.28f),(0,.26f)],8,ThreeCryptGold,Surface.Mint));}
            foreach(float at in new[]{.66f+.06f*q,.96f+.06f*q})Brief(f.Light("Warning clack",start+cam*.9f,1.1f,ThreeCryptBone,Surface.Starburst,.75f),at,.1f);
            HcBurst(c,HcWorld(m,.45f),1.6f,2.5f,1);Slivers(f,hit,SX+SZ*.5f,1.8f,9,ThreeCryptBone,1.61f,.13f);
            // Bone flakes are thrown outward by the clap and spin down.
            for(int i=0;i<9;i++){int k=i;float a=i*2.4f+q;var d=x*MathF.Cos(a)+SZ*(.5f+.6f*MathF.Sin(a))+cam*.3f;var flake=f.Hub("Bone flake",hit);ThreeMove(flake,t=>{float g=MathF.Max(0,t-1.6f);return hit+d*(2.3f*(1-MathF.Exp(-g*3.4f)))-SZ*(4.6f*g*g);},t=>new Basis(d.Cross(cam).Normalized(),(t-1.6f)*13+k),t=>t<1.6f||t>2.5f?.001f:1);On(ThreeSlab(f,"Flake bone",hit,x,up,k%2==0?[new(-.17f,-.08f),new(.12f,-.13f),new(.2f,.08f),new(-.06f,.14f)]:[new(-.14f,-.1f),new(.18f,-.02f),new(-.04f,.16f)],.06f,k%3==0?ThreeCryptIce:ThreeCryptBone,Surface.Mint,.02f),flake).Natural=true;}
            if(!full)continue;ThreeFlinch(c,m,2.02f,.03f);Brief(f.Light("Second clack",hit+cam*.5f,1.7f,ThreeCryptTeal,Surface.Starburst,.9f),2.02f,.14f);
            var arc=HcLob(hit,give,1.5f+.5f*q);var beat=f.Hub("Taken beat",hit);ThreeMove(beat,t=>arc(Math.Clamp((t-2.06f)/.36f,0,1)),t=>new Basis(cam,t*8),t=>Ease(t,2.02f,2.08f)*(t>2.44f?.001f:1));On(ThreeSlab(f,"Beat wedge",hit,x,up,[new(-.28f,-.16f),new(.2f,-.16f),new(.32f,.16f),new(-.16f,.16f)],.2f,ThreeCool,Surface.Mint,.04f),beat).Natural=true;HcWake(f,"Beat trail",u=>arc(u),2.08f,.34f,9,.34f,Colors.White,ThreeCryptTeal);}
        if(full){Brief(f.Light("Beats kept",give+cam*.4f,1.9f,ThreeCryptTeal,Surface.Starburst,.9f),2.43f,.18f);}
        return 1.2f;
    }

    // ── Arel · the igloo ─────────────────────────────────────────────────────
    float ThreeIgloo(Casting c)
    {
        c.Beats(.5f,1.0f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int ally=s.Pick;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var marks=ThreeAcross(c,c.Marks);
        // One bone trowel-shaped knife would be a tool; here the blocks come by themselves. Each ally gets its own little house of ivory.
        if(full)ThreeSplinters(f,c,ally,9,.46f,.05f,(k,t)=>{var m=marks[k%marks.Length];return HcFoot(c,m)+SZ*2.2f+flat*(-.6f)+x*(.4f*(k/3-1));},ThreePale);
        for(int n=0;n<marks.Length;n++){int m=marks[n],q=n;var g=HcFoot(c,m);float tall=MathF.Max(1.9f,HcCrown(c,m).Z-g.Z+.25f),wide=Math.Clamp(tall*.62f,1.15f,1.55f);int courses=full?5:2;float begin=.5f+.05f*n;int laid=0;float total=0;for(int r=0;r<courses;r++)total+=9-r;
            for(int r=0;r<courses;r++){float a0=r/(float)5*MathF.PI*.5f,a1=(r+1)/5f*MathF.PI*.5f;int count=9-r;float gap=.62f;// open toward the lens
                for(int i=0;i<count;i++){int k=laid++;float span=MathF.Tau-gap*2;float b0=gap+span*i/count,b1=gap+span*(i+1)/count;bool odd=(i+r)%3==0;Vector3 On3(float b,float a,float grow)=>g+(flat*MathF.Cos(b)+x*MathF.Sin(b))*(wide*MathF.Cos(a)*grow)+SZ*(tall*MathF.Sin(a)*grow);float am=(a0+a1)*.5f,bm=(b0+b1)*.5f;var at=On3(bm,am,1);var side=(On3(b1,am,1)-On3(b0,am,1));float wd=side.Length();side/=wd;var rise=(On3(bm,a1,1)-On3(bm,a0,1));float hd=rise.Length();rise=(rise-side*rise.Dot(side)).Normalized();var normal=side.Cross(rise).Normalized();
                    float born=begin+1.0f*(k/total);var from=at+(at-g-SZ*tall*.4f).Normalized()*2.0f+SZ*1.4f;var hub=f.Hub("Ivory block",at);ThreeMove(hub,t=>from.Lerp(at,MathF.Pow(Math.Clamp((t-born)/.16f,0,1),1.6f))-SZ*((tall+.7f)*MathF.Pow(Ease(t,2.56f+.02f*q,3.0f),1.5f)),t=>new Basis(normal,1.5f*(1-Ease(t,born,born+.16f))),t=>Ease(t,born,born+.05f));float cut=.05f;
                    Vector2[] rough=k%3==0?[new(-wd*.5f+cut,-hd*.5f+cut),new(wd*.5f-cut,-hd*.5f+cut*.6f),new(wd*.42f,hd*.5f-cut),new(-wd*.5f+cut,hd*.42f)]:k%3==1?[new(-wd*.46f,-hd*.5f+cut),new(wd*.5f-cut,-hd*.42f),new(wd*.5f-cut,hd*.5f-cut),new(-wd*.4f,hd*.5f-cut*.6f)]:[new(-wd*.5f+cut,-hd*.44f),new(wd*.4f,-hd*.5f+cut),new(wd*.5f-cut,hd*.4f),new(-wd*.3f,hd*.5f-cut)];
                    On(ThreeSlab(f,"Ivory plate",at,side,rise,rough,.2f,full&&k%4==1?ThreePale:odd?ThreeCryptOld:ThreeCryptBone,Surface.Mint,.05f,full&&k%4==1?.1f:0),hub).Natural=true;}}
            // Mortar runs up the joints as a bright line and hardens.
            for(int r=1;r<=courses;r++){int row=r;float a=r/5f*MathF.PI*.5f;float at=begin+1.0f*r/courses+.06f;if(r==5)break;ThreeTube(f,"Mortar line",34,6,(u,t)=>{float b=.62f+(MathF.Tau-1.24f)*u*Ease(t,at,at+.2f);return g+(flat*MathF.Cos(b)+x*MathF.Sin(b))*(wide*MathF.Cos(a)*1.06f)+SZ*(tall*MathF.Sin(a)*1.06f)-SZ*((tall+.7f)*MathF.Pow(Ease(t,2.56f+.02f*q,3.0f),1.5f));},(u,t)=>.075f*(1-.5f*Ease(t,1.7f,2.0f)),ThreeMatter(new("e09a20"),new("ffe08a"),Colors.White,1,.8f,new(1,12),new(0,-2),.66f),at,3.02f,0,0);}
            if(full){var cap=g+SZ*(tall+.05f);var key=f.Hub("Keystone",cap);ThreeMove(key,t=>cap+SZ*(3.0f*(1-MathF.Pow(Ease(t,1.42f,1.6f),2)))-SZ*((tall+.9f)*MathF.Pow(Ease(t,2.56f+.02f*q,3.0f),1.5f)),t=>new Basis(SZ,3*(1-Ease(t,1.42f,1.6f))),t=>t<1.42f?.001f:1);On(ThreeSpun(f,"Keystone bone",cap,SZ,[(0,-.2f),(.34f,-.14f),(.44f,.04f),(.26f,.2f),(.12f,.42f),(0,.46f)],8,ThreeCryptGold,Surface.Mint),key).Natural=true;}
            Brief(f.Light("House shut",g+SZ*(full?tall:.8f)+cam*.8f,full?2.6f:1.8f,new Color("ffeeb8"),Surface.Starburst,.95f),1.6f,.2f);}
        return 1.0f;
    }

    // ── Rasp · the fine comb ─────────────────────────────────────────────────
    float ThreeFineComb(Casting c)
    {
        c.Beats(.5f,1.02f,1.74f,3.06f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;bool full=!s.Off;int id=c.Who.Id,ally=s.Pick,anchor=c.Marks[0];var (mid,_,_)=ThreeRank(c,c.Marks);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var home=HcCrown(c,id)+SZ*1.7f+x*1.7f;var marks=ThreeAcross(c,c.Marks);
        var a=HcCrown(c,marks[0]);var b=HcCrown(c,marks[^1]);var line=marks.Length>1?(b-a).Normalized():x;float half=MathF.Max(1.9f,(b-a).Length()*.5f+.75f);var over=(a+b)*.5f+SZ*1.35f+cam*.5f;var toFoe=(cam-line*cam.Dot(line)).Normalized();var down=toFoe.Cross(line).Normalized();if(down.Z>0)down=-down;
        // Origin on the spine. Teeth hang along `down`. First it combs, then it turns over and strikes with its back.
        Vector3 Way(float t){var p=home-SZ*(4.6f*(1-Ease(t,.02f,.42f)));p=p.Lerp(over,Ease(t,1.02f,1.2f));p+=down*(1.35f*Ease(t,1.2f,1.38f))-down*(1.9f*Ease(t,1.4f,1.5f))+down*(1.75f*MathF.Pow(Math.Clamp((t-1.52f)/.08f,0,1),1.6f));return p-down*(.4f*Ease(t,1.7f,1.86f))+SZ*(6.2f*MathF.Pow(Ease(t,2.34f,2.84f),1.5f));}
        var baseTurn=new Basis(line,-down,line.Cross(-down).Normalized());Basis Lean(float t)=>new Basis(cam,-.3f*(1-Ease(t,1.02f,1.2f)))*baseTurn*new Basis(SX,MathF.PI*Ease(t,1.4f,1.5f));var hub=f.Hub("Fine comb",Vector3.Zero);ThreeMove(hub,Way,Lean,t=>.62f+.38f*Ease(t,1.02f,1.2f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSlab(f,"Comb spine",SY*.16f,SX,SY,[new(-half,-.24f),new(half,-.24f),new(half+.12f,.0f),new(half-.2f,.22f),new(half*.5f,.3f),new(.45f,.46f),new(0,.62f),new(-.45f,.46f),new(-half*.5f,.3f),new(-half+.2f,.22f),new(-half-.12f,.0f)],.34f,ThreeCryptDark.Lightened(.16f),Surface.Mint,.08f));P(ThreeSlab(f,"Spine inlay",SY*.02f+SZ*.17f,SX,SY,ThreeBoxed(half*1.8f,.12f),.06f,ThreeCryptPlum.Lightened(.15f),Surface.Mint,.02f));P(ThreeSlab(f,"Spine inlay",SY*.02f-SZ*.17f,SX,SY,ThreeBoxed(half*1.8f,.12f),.06f,ThreeCryptPlum.Lightened(.15f),Surface.Mint,.02f));foreach(float z in new[]{-1f,1f}){P(f.Ovoid("Comb jewel",SY*.4f+SZ*(.16f*z),SZ,.32f,.2f,ThreeCryptRed,Surface.Mint));foreach(float e in new[]{-1f,1f})P(f.Ovoid("Comb pearl",new Vector3(e*half*.45f,.24f,.16f*z),SZ,.2f,.14f,ThreeCryptBone,Surface.Mint));}
        int teeth=(int)(half*2/.2f);for(int i=0;i<teeth;i++){float q=(i+.5f)/teeth*2-1;bool end=i<2||i>=teeth-2;float len=end?1.05f:.86f+.06f*MathF.Sin(i*1.7f);bool glass=full&&i%4==1;P(ThreeSpun(f,"Comb tooth",new Vector3(q*(half-.08f),-.06f,0),-SY,[(end?.1f:.066f,0),(end?.09f:.06f,len*.7f),(0,len)],6,glass?ThreePale:end?ThreeCryptPlum:ThreeCryptBone,Surface.Mint,glass?.12f:0));}
        if(full)ThreeSplinters(f,c,ally,8,.46f,.055f,(k,t)=>Way(t)+Lean(t)*new Vector3((k/7f*2-1)*half*.55f,-.3f,.1f),ThreePale);
        foreach(int m in marks){var o=HcChest(c,m)+cam*.45f;// The buff is dragged off by the teeth before the blow and goes up with the comb.
            float at0=1.26f;var stay=HcCrown(c,m)+SZ*1.0f+cam*.2f;float off=(HcCrown(c,m)-over).Dot(line);ThreeEssence(f,c,"atkup",.16f,2.86f,t=>t<at0?stay:Way(t)+Lean(t)*new Vector3(off,-.42f,.25f),t=>.8f*Ease(t,.16f,.28f)*(1-Ease(t,2.76f,2.86f)));
            for(int i=0;i<7;i++){int k=i;float born=1.24f+.015f*i;var from=o+x*(.22f*(i-3))+SZ*.3f;ThreePuff(f,"Combed ash",t=>{float g=MathF.Max(0,t-born);return from+x*(.5f*(k-3)*.3f*g*3)+SZ*(1.3f*g-3.6f*g*g);},t=>.17f*Ease(t,born,born+.08f)*(1-Ease(t,born+.3f,born+.6f))+.001f,k,ThreeReek(new("2c2440"),new("7f6aa8"),new("e4d8ff")),born,born+.62f);}
            HcBurst(c,HcWorld(m,.5f),1.6f,2.8f,1);Slivers(f,o,SX+SZ*.5f,1.9f,9,full?ThreePale:ThreeCryptPlum.Lightened(.3f),1.61f,.13f);if(!full)continue;
            // Broken teeth stay stuck in the next skill: its rest grows by one.
            for(int i=0;i<4;i++){int k=i;float born=1.66f+.03f*i;var sit=o+x*(.26f*(i-1.5f))+SZ*(.1f*(i%2));var tooth=ThreeSpun(f,"Stuck tooth",sit,(cam*.6f+SZ*.7f+x*(.2f*(i-1.5f))).Normalized(),[(0,-.2f),(.075f,0),(.07f,.5f),(0,.56f)],6,ThreePale,Surface.Mint);tooth.Natural=true;ThreeMove(tooth,t=>sit+cam*(1.0f*(1-Ease(t,born,born+.08f)))-SZ*(8.5f*MathF.Pow(MathF.Max(0,t-2.5f-.02f*k),2)),null,t=>t<born||t>3.02f?.001f:1);}
            }
        return 1.02f;
    }
}
