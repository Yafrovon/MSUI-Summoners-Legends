using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Great Stag. The woodland's own housekeeping. Five books remember how many friends were healed since the last
// one, up to three, and each keeps that count as part of its object rather than as a number.
public partial class Valley
{
    static readonly Color ThreeStagBark=new("8a5a34"),ThreeStagMoss=new("7fc24a"),ThreeStagLeaf=new("4f9e46"),ThreeStagRusset=new("d9663a"),ThreeStagCream=new("fff0cf"),ThreeStagGold=new("ffc94d"),ThreeStagSky=new("7fd0ff");

    static void ThreeCastsStag(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Great Stag:1:Antler Tap"]=((v,c)=>v.ThreePineCone(c),.07f,CastMode.Stand);
        t["catalog:Great Stag:2:Forest Call"]=((v,c)=>v.ThreeBirdHouse(c),.03f,CastMode.Stand);
        t["catalog:Great Stag:2:Dewfall"]=((v,c)=>v.ThreeFuchsiaTrellis(c),.03f,CastMode.Stand);
        t["book:Russet"]=((v,c)=>v.ThreePatchQuilt(c),.03f,CastMode.Stand);
        t["book:Brook"]=((v,c)=>v.ThreeWashingLine(c),.03f,CastMode.Stand);
        t["book:Hart"]=((v,c)=>v.ThreeDominoes(c),.04f,CastMode.Stand);
        t["book:Halo"]=((v,c)=>v.ThreeGrapes(c),.03f,CastMode.Stand);
        t["book:Fen"]=((v,c)=>v.ThreeBonsai(c),.03f,CastMode.Stand);
    }
    // How many friends the books remember. Off is a fresh start.
    int ThreeCounted()=>ThreeStudy!.Off?0:3;

    // ── Antler Tap · the pine cone ───────────────────────────────────────────
    float ThreePineCone(Casting c)
    {
        c.Beats(.34f,.46f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var dir=W(K9Dir(c));var from=HcCrown(c,c.Who.Id)+dir*1.0f+SZ*.25f;var hit=HcChest(c,m)+cam*.45f;var lob=HcLob(from,hit,1.2f);var land=HcFoot(c,m)+cam*.95f+x*.25f+SZ*.4f;var bounce=HcLob(hit,land,.35f);
        float Open(float t)=>Ease(t,.74f,1.0f);Vector3 Way(float t)=>t<.72f?lob(MathF.Pow(Math.Clamp((t-.44f)/.28f,0,1),1.05f))+SZ*(.5f*Crest(Math.Clamp((t-.3f)/.16f,0,1))):bounce(Ease(t,.74f,.98f))-SZ*(2.2f*MathF.Pow(Ease(t,1.5f,1.86f),1.5f));
        var cone=f.Hub("Pine cone",from);ThreeMove(cone,Way,t=>new Basis(cam,-13*Math.Clamp(t-.44f,0,.28f)-.6f*Ease(t,.74f,.98f)),t=>.2f+.8f*Ease(t,.04f,.32f));
        On(ThreeSpun(f,"Cone heart",from-SZ*.8f,SZ,[(0,0),(.3f,.1f),(.46f,.45f),(.4f,1.0f),(.2f,1.45f),(0,1.62f)],12,ThreeStagBark,Surface.Mint),cone).Natural=true;
        // Thirty-four overlapping scales, each on its own hinge. They stand open once it has struck.
        for(int i=0;i<34;i++){float h=(i+.5f)/34,a=i*2.4f;float r=.46f*MathF.Sin(MathF.PI*(.16f+.72f*h))+.05f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var root=from+SZ*(-.72f+1.4f*h)+o*r;var side=SZ.Cross(o);float wide=.27f*(1-.45f*h);var sc=On(f.Hub("Cone scale",root),cone);sc.Animate=(p,t)=>p.Node.Basis=new Basis(side,-(.12f+.95f*Open(t)));
            On(ThreeSlab(f,"Scale",root,side,SZ,[new(-wide*.6f,-.06f),new(wide*.6f,-.06f),new(wide,.22f),new(.06f,.44f),new(-.06f,.44f),new(-wide,.22f)],.09f,i%3==0?ThreeStagGold:i%3==1?ThreeStagBark:new Color("b77a42"),Surface.Mint,.03f),sc).Natural=true;}
        HcWake(f,"Thrown cone",u=>lob(u),.44f,.28f,10,.4f,ThreeStagMoss,ThreeStagGold);HcBurst(c,HcWorld(m),.72f,3.2f,1);
        for(int i=0;i<9;i++){float a=i*2.4f;var d=x*MathF.Cos(a)+SZ*(.4f+.6f*MathF.Sin(a));var b=HcFoot(c,m)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(1.0f+.12f*i)-SZ*.15f;var arc=HcLob(hit+d*.4f,b,.9f);int k=i;var seed=f.Hub("Winged seed",hit);ThreeMove(seed,t=>arc(Math.Clamp((t-.74f)/(.5f+.03f*k),0,1)),t=>new Basis(SZ,t*15+k)*new Basis(x,.5f),t=>t<.735f||t>1.3f+.03f*k?.001f:1);On(ThreeSlab(f,"Seed wing",hit,x,cam,[new(0,-.07f),new(.44f,-.15f),new(.56f,0),new(.4f,.12f),new(0,.07f)],.05f,ThreeStagCream,Surface.Mint,.015f),seed).Natural=true;}
        if(s.Miss)ThreeShrug(f,c,m,1.0f,1.82f);
        else{
            // Resin runs out of the open scales and holds the foe by both boots.
            var foot=HcFoot(c,m);ThreeTurn(f,"Resin pool",30,9,_=>foot,_=>Basis.Identity,(u,v,t)=>{float g=Ease(t,.84f,1.14f);float r=(1.0f+.16f*MathF.Sin(u*MathF.Tau*3+1)+.1f*MathF.Sin(u*MathF.Tau*5))*v*g;return (r,.05f+.26f*(1-v*v)*g-.5f*Ease(t,1.56f,1.84f));},ThreeMatter(new("a8560e"),new("ffb52e"),new("fff0b8"),.8f,.45f,new(4,3),new(.1f,.2f),.86f,0,.1f),.84f,1.86f,0,0);
            foreach(float e in new[]{-1f,1f}){float k=e;ThreeTube(f,"Resin string",10,7,(u,t)=>foot+x*(k*(.3f+.35f*(1-u)))+cam*.3f+SZ*(.1f+.62f*u*(1+.12f*MathF.Sin(t*9))-.7f*Ease(t,1.5f,1.8f)),(u,t)=>(.13f-.1f*MathF.Sin(u*MathF.PI))*Ease(t,.94f,1.1f)+.001f,ThreeMatter(new("a8560e"),new("ffb52e"),new("fff0b8"),.8f,.45f,new(2,3),Vector2.Zero,.86f),.92f,1.84f,0,0);}
            }
        return .46f;
    }

    // ── Forest Call · the bird house ─────────────────────────────────────────
    float ThreeBirdHouse(Casting c)
    {
        c.Beats(.6f,.74f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var foot=mid-flat*2.4f+along*.7f;
        Vector3 Post(float t)=>foot-SZ*(6.2f*(1-Ease(t,.03f,.5f))+6.4f*MathF.Pow(Ease(t,1.94f,2.38f),1.4f));var hub=f.Hub("Bird house",foot);ThreeMove(hub,Post,t=>new Basis(flat,.07f*MathF.Sin(t*17)*MathF.Exp(-Math.Max(0,t-.5f)*4)*Ease(t,.4f,.5f)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Birch pole",foot,SZ,[(0,-.3f),(.24f,-.3f),(.2f,.4f),(.16f,1.4f),(.18f,2.3f),(0,2.4f)],9,ThreeStagCream,Surface.Mint));for(int i=0;i<4;i++)P(ThreeSpun(f,"Birch mark",foot+SZ*(.4f+.46f*i),SZ,[(.17f,-.04f),(.21f,0),(.17f,.04f)],9,new Color("5a4636"),Surface.Mint));
        // One house, three rounded doors, a mossy roof with deep eaves.
        var wall=foot+SZ*3.3f;P(ThreeSlab(f,"House front",wall,along,SZ,[new(-1.25f,-1.0f),new(1.25f,-1.0f),new(1.25f,.4f),new(0,1.3f),new(-1.25f,.4f)],1.0f,ThreeStagRusset,Surface.Mint,.07f));P(ThreeSlab(f,"House sill",wall-SZ*1.06f+flat*.2f,along,flat,ThreeBoxed(3.0f,1.6f),.18f,ThreeStagBark,Surface.Mint,.05f));
        foreach(float e in new[]{-1f,1f}){var a=(along*e*1.25f-SZ*.9f).Normalized();var n=a.Cross(flat).Normalized();P(ThreeSlab(f,"Roof board",wall+SZ*1.38f+a*.82f,a,flat,ThreeBoxed(2.05f,1.6f),.2f,ThreeStagMoss,Surface.Mint,.06f));for(int j=0;j<4;j++)P(f.Ovoid("Roof moss",wall+SZ*1.5f+a*(.25f+.42f*j)+flat*(.35f*MathF.Sin(j*4+e)),SZ,.46f,.26f,j%2==0?ThreeStagLeaf:ThreeStagMoss,Surface.Mint));}
        Vector3 Door(int i)=>wall+along*((i-1)*.74f)+SZ*(i==1?.42f:-.28f)+flat*.52f;
        for(int i=0;i<3;i++){P(ThreeSpun(f,"Door ring",Door(i),flat,[(.24f,-.05f),(.38f,-.03f),(.38f,.05f),(.24f,.09f)],14,ThreeStagGold,Surface.Mint));P(f.Ovoid("Dark door",Door(i),flat,.52f,.08f,new Color("2c1b18"),Surface.Mint));P(f.Limb("Perch",Door(i)-SZ*.42f,Door(i)-SZ*.42f+flat*.4f,.09f,ThreeStagCream,Surface.Mint));}
        // Three birds answer the call. Each carries one berry down, drops it, sings and flies on over the frame.
        for(int i=0;i<order.Length;i++){
            int m=order[i],k=i;var from=Door(i);var above=HcCrown(c,m)+SZ*.72f+flat*.25f;var way=HcLob(from,above,.8f);float go=.70f+.04f*i,at=1.05f+.05f*i;var away=(along*(i-1)*3f-flat*2f+SZ*6.5f);
            Vector3 Fly(float t)=>t<at?way(Ease(t,go,at)):above+SZ*(.08f*MathF.Sin(t*9))+away*MathF.Pow(Ease(t,1.72f+.05f*k,2.3f),1.7f);var bird=f.Hub("Robin",from);ThreeMove(bird,Fly,t=>{var d=t<at?above-from:t>1.72f?away:flat;d.Z*=.3f;return HcTurnTo(SX,d.Normalized()).Orthonormalized();},t=>t<go-.02f?.001f:.8f);Piece R(Piece p){On(p,bird).Natural=true;return p;}
            R(ThreeSpun(f,"Robin body",from-SX*.52f,SX,[(0,0),(.16f,.06f),(.32f,.36f),(.34f,.6f),(.24f,.86f),(.26f,1.0f),(.16f,1.2f),(.05f,1.28f),(0,1.42f)],11,ThreeStagBark,Surface.Mint));R(f.Ovoid("Red breast",from+SX*.16f-SZ*.12f,SX,.56f,.5f,ThreeStagRusset,Surface.Mint));R(ThreeSpun(f,"Beak",from+SX*.7f,SX,[(0,-.05f),(.08f,0),(0,.26f)],6,ThreeStagGold,Surface.Mint));foreach(float e in new[]{-1f,1f}){R(f.Ovoid("Robin eye",from+SX*.5f+SY*(.17f*e)+SZ*.13f,SY,.1f,.1f,new Color("1c1524"),Surface.Mint));var wing=On(f.Hub("Robin wing",from+SY*(.2f*e)+SZ*.1f),bird);float w=e;wing.Animate=(p,t)=>p.Node.Basis=new Basis(SX,w*(1.0f*MathF.Sin(t*46+k)));On(ThreeSlab(f,"Wing",from+SY*(.2f*e)+SZ*.1f,SY*e,SX,[new(0,-.2f),new(.5f,-.34f),new(.92f,-.2f),new(.7f,.08f),new(.3f,.22f),new(0,.22f)],.06f,new Color("6b4a34"),Surface.Mint,.02f),wing).Natural=true;}R(ThreeSlab(f,"Tail",from-SX*.42f,-SX,SY,[new(0,-.1f),new(.6f,-.2f),new(.52f,0),new(.6f,.2f),new(0,.1f)],.05f,ThreeStagBark,Surface.Mint,.02f));
            var berry=f.Hub("Berry",from);var chest=HcChest(c,m)+cam*.2f;ThreeMove(berry,t=>t<at?Fly(t)-SZ*.42f:(above-SZ*.42f).Lerp(chest,MathF.Pow(Math.Clamp((t-at)/.16f,0,1),1.6f)),null,t=>t<go||t>at+.17f?.001f:1);On(f.Ovoid("Red berry",from,SZ,.34f,.34f,new Color("f23b4e"),Surface.Mint),berry).Natural=true;On(ThreeSlab(f,"Berry leaf",from+SZ*.16f,x,cam,ThreeOval(.4f,.18f,6),.05f,ThreeStagLeaf,Surface.Mint,.02f),berry).Natural=true;
            Brief(f.Floor("Berry heals",HcFoot(c,m)+SZ*.06f,2.3f,ThreeGood,Surface.Wave,.85f),at+.16f,.4f,.3f);for(int j=0;j<3;j++)Brief(f.Light("Note",above+x*(.3f+.2f*j)+SZ*(.3f+.16f*j),.6f,ThreeStagGold,Surface.Starburst,.8f),1.34f+.09f*j+.04f*i,.16f);
        }
        return .74f;
    }

    // ── Dewfall · the fuchsia trellis ────────────────────────────────────────
    float ThreeFuchsiaTrellis(Casting c)
    {
        c.Beats(.6f,.8f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.0f;var back=mid-flat*1.15f;
        Vector3 Sunk(float t)=>-SZ*(5.6f*(1-Ease(t,.03f,.5f))+5.8f*MathF.Pow(Ease(t,2.02f,2.46f),1.4f));var hub=f.Hub("Trellis",back);ThreeMove(hub,t=>back+Sunk(t));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // White laths on two posts, with one stem wound through them.
        foreach(float e in new[]{-1f,1f})P(ThreeSpun(f,"Trellis post",back+along*(half*e),SZ,[(0,-.3f),(.17f,-.3f),(.15f,3.5f),(.26f,3.6f),(.24f,3.76f),(.1f,3.9f),(0,4.06f)],8,ThreeStagCream,Surface.Mint));
        for(int i=0;i<2;i++)P(f.Limb("Top rail",back-along*(half+.3f)+SZ*(3.3f-.62f*i),back+along*(half+.3f)+SZ*(3.3f-.62f*i),.14f,ThreeStagCream,Surface.Mint));int laths=(int)(half*2/.62f);for(int i=0;i<laths;i++){float w=-half+.31f+.62f*i;P(f.Limb("Lath",back+along*w+SZ*2.7f-flat*.06f,back+along*(w+(i%2==0?.5f:-.5f))+SZ*3.3f+flat*.06f,.09f,ThreeStagCream,Surface.Mint));}
        Vector3 Vine(float u,float t)=>back+Sunk(t)+along*(-half+2*half*u)+SZ*(3.02f+.38f*MathF.Sin(u*17))+flat*(.22f*MathF.Cos(u*17));ThreeTube(f,"Wound stem",60,7,(u,t)=>Vine(u*Ease(t,.3f,.72f),t),(u,t)=>.1f,ThreeMatter(new("2c6a2c"),ThreeStagMoss,ThreeStagCream,1,.15f,new(3,30),Vector2.Zero,.84f),.3f,2.48f,0,0);
        for(int i=0;i<14;i++){float u=(i+.5f)/14;var at=Vine(u,1.2f);int k=i;var lf=On(f.Hub("Trellis leaf",at),hub);lf.Animate=(p,t)=>{p.Node.Basis=new Basis(flat,.3f*MathF.Sin(t*5+k)).Scaled(Vector3.One*Math.Max(.001f,Ease(t,.32f+.4f*u,.46f+.4f*u)));};On(ThreeSlab(f,"Leaf",at,(along*(k%2==0?1:-1)+SZ*.5f).Normalized(),SZ,[new(0,-.03f),new(.24f,-.18f),new(.56f,-.05f),new(.72f,.12f),new(.4f,.2f),new(.1f,.12f)],.06f,k%3==0?ThreeStagLeaf:ThreeStagMoss,Surface.Mint,.02f),lf).Natural=true;}
        for(int i=0;i<order.Length;i++){
            int m=order[i],k=i;var foot=HcFoot(c,m);var hang=foot-flat*.75f;hang.Z=back.Z+3.0f;var bloom=f.Hub("Fuchsia",hang);float Tip(float t)=>.5f*Ease(t,.82f,1.02f)*(1-Ease(t,1.5f,1.8f));float Size(float t)=>Ease(t,.46f+.06f*k,.8f);
            ThreeMove(bloom,t=>hang+Sunk(t)-SZ*(.2f*Ease(t,.6f,.8f)),t=>new Basis(along,Tip(t))*new Basis(flat,.1f*MathF.Sin(t*6+k)),Size);Piece B(Piece p){On(p,bloom).Natural=true;return p;}
            B(f.Limb("Bloom stalk",hang,hang-SZ*.4f,.08f,ThreeStagMoss,Surface.Mint));B(ThreeSpun(f,"Bloom tube",hang-SZ*.92f,SZ,[(.3f,0),(.18f,.2f),(.16f,.44f),(.1f,.56f),(0,.58f)],10,new Color("f0447e"),Surface.Mint));
            for(int j=0;j<4;j++){float a=j*MathF.PI/2+.4f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var q=On(f.Hub("Sepal",hang-SZ*.86f),bloom);q.Animate=(p,t)=>p.Node.Basis=new Basis(SZ.Cross(o),-.3f+1.0f*Ease(t,.62f,.9f));On(ThreeSlab(f,"Pink sepal",hang-SZ*.86f+o*.12f,-SZ,SZ.Cross(o),[new(0,-.14f),new(.44f,-.24f),new(1.0f,0),new(.44f,.24f),new(0,.14f)],.07f,new Color("f0447e"),Surface.Mint,.02f),q).Natural=true;}
            B(ThreeSpun(f,"Violet skirt",hang-SZ*1.62f,SZ,[(.44f,.04f),(.5f,0),(.46f,.3f),(.3f,.66f),(.16f,.8f),(.1f,.7f),(.36f,.3f),(.44f,.04f)],14,new Color("7a4be0"),Surface.Mint));for(int j=0;j<4;j++){float a=j*MathF.PI/2;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.12f;B(f.Limb("Stamen",hang-SZ*1.3f+o*.5f,hang-SZ*(2.0f+.08f*j)+o,.05f,ThreeStagCream,Surface.Mint));B(f.Ovoid("Pollen tip",hang-SZ*(2.02f+.08f*j)+o,SZ,.13f,.15f,ThreeStagGold,Surface.Mint));}
            // The stored dew slides down the stamens as three heavy drops and breaks over the ally.
            for(int j=0;j<3;j++){float go=.9f+.075f*j;var a=hang-SZ*2.1f+flat*.3f;var b=HcCrown(c,m)-SZ*.1f;var dew=f.Hub("Dew",a);ThreeMove(dew,t=>a.Lerp(b,MathF.Pow(Math.Clamp((t-go)/.15f,0,1),1.7f)),null,t=>t<go-.1f||t>go+.16f?.001f:Ease(t,go-.1f,go));On(ThreeSpun(f,"Dew drop",a-SZ*.2f,SZ,[(0,0),(.18f,.04f),(.24f,.18f),(.15f,.38f),(.04f,.56f),(0,.6f)],12,new Color("bdeaff"),Surface.Mint),dew).Natural=true;}
            // It runs down over the ally in ten beaded threads and soaks away at the feet.
            for(int j=0;j<10;j++){int kk=j;float a=j*MathF.Tau/10+k;ThreeTube(f,"Running dew",26,7,(u,t)=>{float h=Ease(t,1.06f+.02f*(kk%4),1.4f),l=Ease(t,1.38f,1.82f);float q=Mathf.Lerp(l,h,u);float w=a+.12f*MathF.Sin(q*4+kk);float r=.12f+.8f*MathF.Sin(MathF.PI*.5f*MathF.Min(1,q*1.5f));return foot+new Vector3(MathF.Cos(w),MathF.Sin(w),0)*r+SZ*(2.25f*(1-q*q)+.06f);},(u,t)=>.012f+.085f*MathF.Pow(MathF.Max(0,MathF.Sin(u*MathF.PI*7-t*9)),3)*MathF.Sin(MathF.PI*Math.Clamp(u,.02f,.98f)),ThreeMatter(new("3aa7c8"),new("a8ecff"),Colors.White,.95f,.45f,new(3,8),new(0,-3),.74f),1.06f,1.84f,0,0);}
            Brief(f.Floor("Dew ring",foot+SZ*.06f,2.6f,ThreeGood,Surface.Wave,.8f),1.2f,.45f,.3f);
        }
        return .8f;
    }

    // ── Russet · the patchwork quilt ─────────────────────────────────────────
    float ThreePatchQuilt(Casting c)
    {
        c.Beats(.92f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int n=ThreeCounted();var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);int weak=s.Pick;
        float wide=5.6f,tall=2.7f;var top=mid-flat*1.6f+SZ*4.0f+along*.1f;
        // The quilt hangs in the air behind the party. A shake runs through it and the warmth leaves its lower hem.
        float Roll(float t)=>Ease(t,.16f,.62f);float Shake(float t)=>Crest(Math.Clamp((t-1.24f)/.5f,0,1));float Up(float t)=>6f*MathF.Pow(Ease(t,2.2f,2.7f),1.5f)*1f+4.5f*(1-Ease(t,.02f,.26f));
        Vector3 Cloth(float u,float v,float t)=>top+along*((u-.5f)*wide)-SZ*(tall*v*Roll(t))+SZ*Up(t)-SZ*(.32f*4*(u-.5f)*(u-.5f)*-1+.32f)+flat*(.16f*MathF.Sin(u*9+t*5)*v+.55f*Shake(t)*MathF.Sin(MathF.PI*Math.Clamp(v*1.5f-1.8f*(t-1.24f)+.3f,0,1))+(1-Roll(t))*.3f*MathF.Sin(v*14));
        Color[] dye=[ThreeStagRusset,ThreeStagCream,new("6d9a4a"),new("c84a5a"),ThreeStagGold,new("7b6bb0")];
        for(int r=0;r<3;r++)for(int q=0;q<6;q++){int rr=r,qq=q;bool star=r==1&&(q==1||q==3||q==5)&&(q/2)<n;float puff=.13f;
            ThreeLoft(f,"Quilt patch",8,8,(u,v,t)=>{float uu=(qq+.015f+.97f*u)/6,vv=(rr+.015f+.97f*v)/3;return Cloth(uu,vv,t)+flat*(puff*MathF.Sin(u*MathF.PI)*MathF.Sin(v*MathF.PI)*Roll(t));},ThreeMatter(dye[(r*2+q)%6].Darkened(.4f),dye[(r*2+q)%6],ThreeStagCream,1,star?.4f:.12f,new(7,7),Vector2.Zero,.84f,0,0,0,0,.2f),.02f,2.74f,0,0);
            if(star){int j=q/2;float lit=.7f+.1f*j;var tuft=f.Hub("Remembered patch",default);var x=along;ThreeMove(tuft,t=>Cloth((qq+.5f)/6,(rr+.5f)/3,t)+flat*.2f,t=>new Basis(flat,.4f*(1-Ease(t,lit,lit+.16f))),t=>Ease(t,lit,lit+.16f));On(ThreeSlab(f,"Oak leaf patch",default,along,SZ,[new(0,-.42f),new(.12f,-.2f),new(.32f,-.18f),new(.2f,.0f),new(.36f,.14f),new(.16f,.22f),new(0,.44f),new(-.16f,.22f),new(-.36f,.14f),new(-.2f,0),new(-.32f,-.18f),new(-.12f,-.2f)],.12f,ThreeStagGold,Surface.Mint,.03f),tuft).Natural=true;Brief(f.Light("Patch sewn",Cloth((qq+.5f)/6,.5f,.8f)+flat*.4f,1.2f,ThreeStagGold,Surface.Starburst,.9f),lit+.1f,.2f);}}
        ThreeTube(f,"Quilt hem",40,7,(u,t)=>Cloth(u,1,t),(u,t)=>.1f,ThreeMatter(new("7a2e1c"),ThreeStagRusset,ThreeStagCream,1,.15f,new(2,50),Vector2.Zero,.6f),.02f,2.74f,0,0);
        for(int i=0;i<order.Length;i++){int m=order[i],k=i;var foot=HcFoot(c,m);float share=Math.Clamp((foot-mid).Dot(along)/wide+.5f,.1f,.9f);
            ThreeLoft(f,"Warm air",5,20,(u,v,t)=>{float h=Ease(t,1.42f,1.62f),l=Ease(t,1.62f,1.95f);float q=Mathf.Lerp(l,h,v);var a=Cloth(share,1,1.45f);var b=HcChest(c,m);var p=a.Lerp(b,q)-SZ*(.5f*4*q*(1-q)*.4f);return p+along*((u-.5f)*(.9f-.3f*q)+.12f*MathF.Sin(q*9-t*12));},ThreeMatter(ThreeStagRusset,ThreeStagGold,Colors.White,.5f,.8f,new(5,7),new(0,-3),.7f,.3f,.2f,.3f,.5f),1.42f,1.96f,.03f,.05f);
            Brief(f.Floor("Warmth",foot+SZ*.06f,2.5f,ThreeGood,Surface.Wave,.85f),1.6f,.45f,.3f);}
        // Whoever is still under half gets a corner of their own, stitched round them thick enough to stop a blow.
        // Eighteen of the same patches, bent into a ring, so it is plainly a piece of the quilt.
        var at=HcFoot(c,weak);float wall=s.Improved?1.55f:1.1f;for(int r=0;r<2;r++)for(int q=0;q<9;q++){int rr=r,qq=q;ThreeLoft(f,"Padded wrap",7,7,(u,v,t)=>{float g=Ease(t,2.06f,2.4f),d=Ease(t,2.76f,3.06f);float a=(qq+.02f+.96f*u)/9*MathF.Tau+1.6f*(1-g);float puff=.17f*MathF.Sin(u*MathF.PI)*MathF.Sin(v*MathF.PI);float r0=(1.0f+puff+.08f*rr)*(1.9f-.9f*g);return at+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r0+SZ*(.05f+wall*(rr+.02f+.96f*(1-v))*.5f*g-(wall+.4f)*d);},ThreeMatter(dye[(r*2+q)%6].Darkened(.4f),dye[(r*2+q)%6],ThreeStagCream,1,.18f,new(7,7),Vector2.Zero,.84f),2.06f,3.08f,0,0);}
        return 1.2f;
    }

    // ── Brook · the washing line ─────────────────────────────────────────────
    float ThreeWashingLine(Casting c)
    {
        c.Beats(.92f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int n=ThreeCounted();var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.15f;var row=mid-flat*1.35f;
        Vector3 Sunk(float t)=>-SZ*(5.2f*(1-Ease(t,.03f,.5f))+5.4f*MathF.Pow(Ease(t,2.62f,3.06f),1.4f));
        foreach(float e in new[]{-1f,1f}){var at=row+along*(half*e);var post=f.Hub("Line post",at);ThreeMove(post,t=>at+Sunk(t),t=>new Basis(flat,-e*.05f*MathF.Sin(t*9)));On(ThreeSpun(f,"Forked post",at,SZ,[(0,-.3f),(.2f,-.3f),(.16f,1.6f),(.15f,3.3f),(0,3.34f)],9,ThreeStagBark,Surface.Mint),post).Natural=true;foreach(float g in new[]{-1f,1f})On(ThreeSpun(f,"Post fork",at+SZ*3.2f,(SZ+flat*(.7f*g)).Normalized(),[(0,-.05f),(.13f,0),(.1f,.4f),(0,.6f)],7,ThreeStagBark,Surface.Mint),post).Natural=true;On(f.Ovoid("Post moss",at+SZ*.1f,SZ,.8f,.4f,ThreeStagMoss,Surface.Mint),post).Natural=true;}
        float Wind(float t)=>Ease(t,1.36f,1.6f)*(1-Ease(t,1.95f,2.4f));Vector3 Line(float u,float t)=>row+Sunk(t)+along*(half*(2*u-1))+SZ*(3.34f-.42f*4*u*(1-u)+.12f*MathF.Sin(t*13+u*6)*Wind(t))-flat*(.5f*Wind(t)*4*u*(1-u));
        ThreeTube(f,"Washing line",44,6,Line,(u,t)=>.055f*Ease(t,.44f,.54f)+.001f,ThreeMatter(new("9c8a6a"),ThreeStagCream,Colors.White,1,.1f,new(2,60),Vector2.Zero,.7f),.44f,3.08f,0,0);
        // Whatever troubles an ally is taken off, pegged up, blown clean through and dropped as dirty water.
        string[] bad=["poison","slow"];int took=n>=2?2:1;
        for(int i=0;i<order.Length;i++){int m=order[i];float share=Math.Clamp(((HcFoot(c,m)-row).Dot(along)/half+1)*.5f,.1f,.9f);
            for(int j=0;j<2;j++){float shift=(j-.5f)*.8f;if(j>=took){continue;}
                float go=.66f+.05f*i+.16f*j;var a=HcCrown(c,m)+SZ*1.25f+x*(shift*.72f);float u0=share+(j-.5f)*.15f;Vector3 Peg(float t)=>Line(u0,t)-SZ*.46f;ThreeEssence(f,c,bad[j],.08f,2.62f,t=>{float q=Ease(t,go,go+.28f);var p=a.Lerp(Peg(t),q)+SZ*(.5f*4*q*(1-q));return p-flat*(.7f*Wind(t)*q);},t=>.74f*Ease(t,.08f,.2f)*(t>2.06f+.04f*j?MathF.Max(.001f,1-Ease(t,2.06f,2.3f)):1));
                var peg=f.Hub("Peg",a);ThreeMove(peg,t=>Line(u0,t)-SZ*.06f,t=>new Basis(along,-.9f*Wind(t)),t=>t<go+.2f?.001f:1);foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Peg half",a+flat*(.05f*e),along,SZ,[new(-.07f,-.3f),new(.07f,-.3f),new(.09f,.16f),new(.05f,.24f),new(-.05f,.24f),new(-.09f,.16f)],.08f,j==0?ThreeStagGold:ThreeStagRusset,Surface.Mint,.02f),peg).Natural=true;
                for(int d=0;d<6;d++){float g=1.66f+.07f*d;var p0=Line(u0,1.9f)-SZ*.7f-flat*.5f+along*(.14f*MathF.Sin(d*3));var p1=p0;p1.Z=row.Z-.1f;var drip=f.Ovoid("Dirty drip",p0,SZ,.13f,.26f,d%2==0?new Color("5d7a3a"):ThreeCool,Surface.Mint);drip.Natural=true;ThreeMove(drip,t=>p0.Lerp(p1,MathF.Pow(Math.Clamp((t-g)/.32f,0,1),2)),null,t=>t<g||t>g+.33f?.001f:1);}}
            // The clean gust comes back off the line and heals.
            int kk=i;ThreeLoft(f,"Fresh gust",4,24,(u,v,t)=>{float h=Ease(t,1.34f,1.62f),l=Ease(t,1.56f,1.94f);float q=Mathf.Lerp(l,h,v);var a=Line(share,1.4f)-SZ*.5f-flat*.6f;var b=HcFoot(c,m)+SZ*.5f+flat*.7f;float w=q*7+kk;return a.Lerp(b,q)+along*(.55f*MathF.Cos(w)*q)+SZ*(.3f*MathF.Sin(w)*q+(u-.5f)*.34f);},ThreeMatter(ThreeStagLeaf,new("c9f5b0"),Colors.White,.55f,.5f,new(3,9),new(0,-4),.76f,.2f,.2f,.2f),1.34f,1.96f,.03f,.05f);
            Brief(f.Floor("Fresh ground",HcFoot(c,m)+SZ*.06f,2.4f,ThreeGood,Surface.Wave,.85f),1.6f,.45f,.3f);}
        return 1.2f;
    }

    // ── Hart · the dominoes ──────────────────────────────────────────────────
    float ThreeDominoes(Casting c)
    {
        c.Beats(.92f,1.24f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int n=ThreeCounted();var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.5f;int stones=15;
        along=-along;
        // A curved row of standing stones behind the party, each cut with as many pips as friends remembered.
        Vector3 Spot(float u)=>mid+along*(half*(2*u-1))-flat*(1.75f+.55f*MathF.Sin(u*MathF.PI));Vector3 Ahead(float u){var d=Spot(Math.Min(1.02f,u+.02f))-Spot(u);d.Z=0;return d.Normalized();}float Hit(int i)=>1.26f+.034f*i;
        for(int i=0;i<stones;i++){float u=(i+.5f)/stones;int k=i;var at=Spot(u);var go=Ahead(u);go=(go*.72f+flat*.7f).Normalized();var side=SZ.Cross(go);float rise=.1f+.03f*i;var hub=f.Hub("Domino",at);
            ThreeMove(hub,t=>at-SZ*(2.5f*(1-Ease(t,rise,rise+.34f))+1.2f*Ease(t,2.5f+.02f*k,2.86f+.014f*k)),t=>{float q=Math.Clamp((t-Hit(k))/.2f,0,1);return new Basis(side,(k==stones-1?1.5f:1.17f)*q*q);});
            On(ThreeSlab(f,"Stone",at+SZ*1.05f,side,SZ,[new(-.52f,-1.05f),new(.52f,-1.05f),new(.52f,.94f),new(.4f,1.06f),new(-.4f,1.06f),new(-.52f,.94f)],.26f,k%2==0?new Color("5f9a86"):new Color("d9c08a"),Surface.Mint,.05f),hub).Natural=true;foreach(float e in new[]{-1f,1f}){On(f.Limb("Stone rule",at+SZ*1.05f-side*.4f+go*(.14f*e),at+SZ*1.05f+side*.4f+go*(.14f*e),.07f,ThreeStagBark,Surface.Mint),hub).Natural=true;for(int j=0;j<n;j++){var o=side*((j-1)*.26f)+SZ*(1.55f+(j-1)*.24f);On(f.Ovoid("Pip",at+o+go*(.14f*e),go,.27f,.1f,ThreeStagCream,Surface.Mint),hub).Natural=true;On(f.Ovoid("Pip",at+o-SZ*1.0f+go*(.14f*e),go,.27f,.1f,ThreeStagGold,Surface.Mint),hub).Natural=true;}}}
        // A hoof-shaped knocker starts the run.
        var start=Spot(0)-Ahead(0)*1.5f;var hoof=f.Hub("Knocking hoof",start);ThreeMove(hoof,t=>start+SZ*(1.7f+.5f*(1-Ease(t,.5f,.86f))+.5f*Crest(Math.Clamp((t-1.3f)/.3f,0,1))-4.2f*MathF.Pow(Ease(t,1.42f,1.86f),1.5f))+Ahead(0)*(1.0f*MathF.Pow(Math.Clamp((t-1.12f)/.14f,0,1),2)-.3f*Ease(t,1.0f,1.1f)),t=>Basis.Identity,t=>Ease(t,.5f,.8f));foreach(float e in new[]{-1f,1f})On(ThreeSpun(f,"Hoof half",start+flat*(.17f*e)-SZ*.2f,SZ,[(0,0),(.24f,0),(.26f,.1f),(.17f,.44f),(.12f,.8f),(0,.82f)],9,ThreeStagBark,Surface.Mint),hoof).Natural=true;On(ThreeSpun(f,"Hoof tuft",start+SZ*.5f,SZ,[(0,0),(.34f,.06f),(.3f,.3f),(.18f,.6f),(0,.64f)],9,ThreeStagCream,Surface.Mint),hoof).Natural=true;
        for(int i=0;i<order.Length;i++){int m=order[i];float u=Math.Clamp(((HcFoot(c,m)-mid).Dot(along)/half+1)*.5f,.05f,.95f);float at=1.52f+.17f*u;var foot=HcFoot(c,m);int kk=i;
            // The slap of the stones makes the turf jump: a ring of grass tufts round each ally, up and down again.
            for(int j=0;j<9;j++){float a=j*MathF.Tau/9+kk;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var root=foot+o*1.12f;float go=at-.05f+.02f*(j%4);var tuft=f.Hub("Grass tuft",root);ThreeMove(tuft,t=>root+SZ*(-.75f+.75f*Ease(t,go,go+.12f)+.3f*Crest(Math.Clamp((t-go-.04f)/.3f,0,1))-.8f*Ease(t,2.5f,2.9f)),t=>new Basis(SZ.Cross(o),.2f*MathF.Sin(t*11+a)));for(int q=-1;q<=1;q++){var d=SZ.Cross(o);On(ThreeSlab(f,"Grass blade",root+d*(.12f*q),d,(SZ+d*(.3f*q)).Normalized(),[new(-.1f,-.1f),new(.1f,-.1f),new(.07f,.35f),new(0,.72f-.12f*Math.Abs(q)),new(-.06f,.35f)],.07f,q==0?ThreeStagMoss:ThreeStagLeaf,Surface.Mint,.02f),tuft).Natural=true;}}
            Brief(f.Floor("Hart's ring",foot+SZ*.06f,2.4f,ThreeGood,Surface.Wave,.85f),at,.45f,.3f);
            for(int j=0;j<n;j++){float g=1.9f+.16f*j;Brief(f.Light("Stride given",HcChest(c,m)-SZ*(.5f-.3f*j)+cam*.5f,1.1f+.3f*j,ThreeCool,Surface.Starburst,.85f),g,.15f);}
            }
        return 1.24f;
    }

    // ── Halo · the bunch of grapes ──
    float ThreeGrapes(Casting c)
    {
        c.Beats(.92f,1.26f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);int n=ThreeCounted(),m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=cam.Cross(x).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var foot=HcFoot(c,m);var root=foot-flat*1.1f+x*1.3f-SZ*.45f;var over=foot+SZ*4.1f+cam*.2f;
        Vector3 Sunk(float t)=>-SZ*(7.2f*MathF.Pow(Ease(t,1.94f,2.56f),1.4f));
        // One woody vine breaks the ground, climbs over the ally and lets its bunch hang there.
        Vector3 Vine(float u,float t){var p=root.Lerp(over+SZ*.35f,u*u*.4f+u*.6f);return p+SZ*(1.3f*MathF.Sin(u*MathF.PI)*.7f)+x*(.3f*MathF.Sin(u*9))+cam*(.14f*MathF.Cos(u*13))+Sunk(t);}
        ThreeTube(f,"Grape vine",48,8,(u,t)=>Vine(u*Ease(t,.06f,.78f),t),(u,t)=>(.2f-.1f*u+.025f*MathF.Sin(u*60))*Ease(t,.04f,.2f)+.001f,ThreeMatter(new("5a3420"),ThreeStagBark,ThreeStagCream,1,.18f,new(3,20),Vector2.Zero,.84f),.04f,3.08f,0,0);
        // Broad leaves with five points and a gold vein, not the round leaf of a pea.
        Vector2[] leaf=[new(0,0),new(.16f,-.3f),new(.42f,-.52f),new(.5f,-.28f),new(.82f,-.4f),new(.78f,-.14f),new(1.12f,0),new(.78f,.14f),new(.82f,.4f),new(.5f,.28f),new(.42f,.52f),new(.16f,.3f)];
        for(int i=0;i<6;i++){float u=.2f+.15f*i;int k=i;var at=Vine(u,1);float born=.06f+.72f*MathF.Min(1,u);var lf=f.Hub("Vine leaf",at);ThreeMove(lf,t=>Vine(MathF.Min(u,1),t),t=>new Basis(cam,.16f*MathF.Sin(t*5+k)),t=>t<born?.001f:Ease(t,born,born+.22f)*(k==5?1.15f:.95f));var d=(x*(k%2==0?1:-1)+y*(k==5?.1f:.35f)).Normalized();var w=cam.Cross(d);On(ThreeSlab(f,"Five point leaf",at+cam*.05f,d,w,leaf,.08f,k%2==0?ThreeStagLeaf:ThreeStagMoss,Surface.Mint,.025f),lf).Natural=true;for(int j=-1;j<2;j++)On(f.Limb("Gold vein",at+cam*.1f+d*.08f,at+cam*.1f+d*(j==0?.96f:.6f)+w*(.3f*j),.035f,ThreeStagGold,Surface.Mint),lf).Natural=true;}
        foreach(float e in new[]{-1f,1f}){float k=e;ThreeTube(f,"Vine curl",24,6,(u,t)=>{var p=over+Sunk(t)+SZ*.4f;float a=u*12;return p+x*(k*(.5f+1.0f*u))+(SZ*MathF.Cos(a)+cam*MathF.Sin(a))*(.2f*(1-u*.6f))+SZ*(.2f*u);},(u,t)=>.045f*(1-.6f*u)*Ease(t,.7f,.9f)+.001f,ThreeMatter(new("5a3420"),ThreeStagMoss,ThreeStagCream,1,.2f,new(2,10),Vector2.Zero,.84f),.68f,3.08f,0,0);}
        // Four grapes are always there. Each friend remembered has ripened one more, and those are gold.
        Vector2[] hang=n==0?[new(-.3f,-.42f),new(.3f,-.42f),new(0,-.92f),new(0,-1.46f)]:[new(-.6f,-.44f),new(0,-.36f),new(.6f,-.44f),new(-.31f,-.92f),new(.31f,-.94f),new(0,-1.44f),new(.02f,-.98f)];
        if(n>0){hang[6]=new(-.62f,-1.02f);hang[4]=new(.62f,-1.02f);hang[3]=new(0,-.94f);}int count=hang.Length;
        float Ripe(float t)=>.1f+.9f*Ease(t,.7f,1.08f);var knot=over+SZ*.3f;
        var stalk=f.Hub("Bunch stalk",knot);ThreeMove(stalk,t=>knot+Sunk(t),t=>new Basis(cam,.05f*MathF.Sin(t*6)),t=>Ease(t,.62f,.82f));On(f.Limb("Main stalk",knot,knot-y*1.45f,.1f,ThreeStagBark,Surface.Mint),stalk).Natural=true;for(int i=0;i<count;i++)On(f.Limb("Short stalk",knot-y*MathF.Max(.05f,-hang[i].Y-.42f),knot+x*hang[i].X+y*(hang[i].Y+.18f),.06f,ThreeStagMoss,Surface.Mint),stalk).Natural=true;
        for(int i=0;i<count;i++){int k=i;bool gold=i>=4;var spot=x*hang[i].X+y*hang[i].Y;var at=knot+spot;var goal=HcChest(c,m)+x*(.14f*MathF.Sin(i*3))+cam*.2f;int place=hang.Count(h=>h.Y<hang[k].Y||h.Y==hang[k].Y&&h.X<hang[k].X);float go=1.42f+.045f*place;var grape=f.Hub("Grape",at);var fall=HcLob(at,goal,.05f);ThreeMove(grape,t=>t<go?knot+new Basis(cam,.05f*MathF.Sin(t*6))*spot:fall(MathF.Pow(Math.Clamp((t-go)/.18f,0,1),1.5f)),t=>new Basis(cam,.05f*MathF.Sin(t*6)),t=>t>go+.185f?.001f:Ripe(t));
            var skin=gold?ThreeStagGold:new Color("9ee04a");On(f.Ovoid("Grape",at,y,.56f,.64f,skin,Surface.Mint),grape).Natural=true;On(f.Ovoid("Grape bloom",at+cam*.23f-x*.08f+y*.12f,cam,.17f,.1f,Colors.White,Surface.Mint),grape).Natural=true;On(f.Ovoid("Grape cap",at+y*.31f,y,.2f,.12f,ThreeStagBark,Surface.Mint),grape).Natural=true;On(f.Light("Grape lit",at+cam*.3f,gold?1.15f:.8f,skin,Surface.Corona,gold?.6f:.36f),grape);
            Brief(f.Light("Grape heals",goal+cam*.3f,gold?1.5f:1.1f,gold?ThreeStagGold:ThreeGood,Surface.Starburst,.85f),go+.17f,.16f);}
        Brief(f.Floor("Thawed ground",foot+SZ*.06f,3f,ThreeGood,Surface.Wave,.9f),1.6f,.5f,.3f);
        return 1.26f;
    }

    // ── Fen · the bonsai ─────────────────────────────────────────────────────
    float ThreeBonsai(Casting c)
    {
        c.Beats(.92f,1.24f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int n=ThreeCounted();var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var foot=mid-flat*2.3f+along*.35f;
        Vector3 Post(float t)=>foot-SZ*(5.4f*(1-Ease(t,.03f,.52f))+5.6f*MathF.Pow(Ease(t,2.66f,3.08f),1.4f));var hub=f.Hub("Bonsai",foot);ThreeMove(hub,Post);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Glazed tray",foot,SZ,[(0,0),(1.0f,0),(1.1f,.12f),(1.5f,.52f),(1.62f,.6f),(1.6f,.76f),(1.42f,.74f),(1.3f,.62f),(0,.66f)],8,new Color("4b3f9a"),Surface.Mint));P(f.Ovoid("Tray moss",foot+SZ*.66f,SZ,2.5f,.5f,ThreeStagMoss,Surface.Mint));foreach(float e in new[]{-1f,1f})P(f.Ovoid("Tray stone",foot+SZ*.86f+along*(.9f*e)+flat*.3f,SZ,.5f,.36f,new Color("9a93b8"),Surface.Mint));
        // One leaning trunk with four arms. The buds are the count.
        Vector3 Trunk(float u)=>foot+SZ*(.7f+2.7f*u)+along*(.75f*MathF.Sin(u*3.6f)-.25f*u);ThreeTube(f,"Leaning trunk",26,9,(u,t)=>Trunk(u)+Post(t)-foot,(u,t)=>.34f*(1-.72f*u)+.03f*MathF.Sin(u*40),ThreeMatter(new("3c2438"),new("8a5a6a"),ThreeStagMoss,1,.1f,new(4,14),Vector2.Zero,.86f),.03f,3.1f,0,0);
        (float U,Vector3 Tip)[] arms=[(.42f,along*-1.75f+SZ*.55f),(.6f,along*1.7f+SZ*.45f),(.82f,along*-1.0f+SZ*1.0f),(1f,along*.55f+SZ*.72f)];
        for(int i=0;i<4;i++){var (u0,tip)=arms[i];int k=i;var a=Trunk(u0);var b=a+tip+flat*(.35f*(k%2==0?1:-1));ThreeTube(f,"Bonsai arm",16,7,(u,t)=>a.Lerp(b,u)-SZ*(.3f*MathF.Sin(u*MathF.PI))+Post(t)-foot,(u,t)=>.15f*(1-.6f*u),ThreeMatter(new("3c2438"),new("8a5a6a"),ThreeStagMoss,1,.1f,new(3,8),Vector2.Zero,.86f),.03f,3.1f,0,0);
            for(int j=0;j<4;j++){float g=j*1.7f+k;P(f.Ovoid("Leaf pad",b+along*(.42f*MathF.Cos(g))+flat*(.34f*MathF.Sin(g))+SZ*(.12f*(j%2)),SZ,.86f-.08f*j,.34f,j%2==0?ThreeStagLeaf:new Color("3f7f5a"),Surface.Mint));}}
        for(int i=0;i<3;i++){var (u0,tip)=arms[i];var at=Trunk(u0)+tip+flat*(.35f*(i%2==0?1:-1))+flat*.45f+SZ*.3f;int k=i;bool wakes=i<n;float open=.98f+.2f*i,pulse=1.60f+.16f*i;var flower=On(f.Hub("Bud",at),hub);flower.Animate=(p,t)=>p.Node.Scale=Vector3.One*(.5f+.5f*Ease(t,.6f,.8f)+(wakes?.25f*Crest(Math.Clamp((t-pulse+.08f)/.24f,0,1)):0));
            for(int j=0;j<7;j++){float a=j*MathF.Tau/7;var o=(along*MathF.Cos(a)+SZ*MathF.Sin(a));var q=On(f.Hub("Petal hinge",at),flower);var ax=flat.Cross(o).Normalized();q.Animate=(p,t)=>p.Node.Basis=new Basis(ax,-1.25f+(wakes?1.05f*Ease(t,open,open+.3f):0));On(ThreeSlab(f,"Petal",at,o,flat.Cross(o),[new(.04f,-.08f),new(.4f,-.24f),new(.72f,-.12f),new(.76f,.1f),new(.4f,.24f),new(.04f,.08f)],.07f,j%2==0?new Color("ff9ed0"):new Color("ffc7e4"),Surface.Mint,.02f),q).Natural=true;}
            On(f.Ovoid("Flower heart",at+flat*.06f,flat,.34f,.26f,ThreeStagGold,Surface.Mint),flower).Natural=true;if(!wakes)continue;
            // Each open flower lets three petals go, one for every ally, and each petal mends once.
            for(int j=0;j<order.Length;j++){int m=order[j];var goal=HcChest(c,m)+cam*.2f;var arc=HcLob(at+flat*.2f,goal,.7f);float land=pulse+.02f*j;var pet=f.Hub("Falling petal",at);int kk=j;ThreeMove(pet,t=>arc(Ease(t,land-.3f,land))+along*(.2f*MathF.Sin(t*13+kk)*(1-Ease(t,land-.1f,land))),t=>new Basis(along,t*8+kk)*new Basis(SZ,t*5),t=>t<land-.3f||t>land+.01f?.001f:1);On(ThreeSlab(f,"Loose petal",at,along,flat,[new(-.34f,-.08f),new(0,-.26f),new(.34f,-.06f),new(.3f,.14f),new(0,.24f),new(-.3f,.12f)],.07f,new Color("ff9ed0"),Surface.Mint,.02f),pet).Natural=true;Brief(f.Light("Petal mends",goal+cam*.2f,1.3f,ThreeGood,Surface.Starburst,.85f),land,.16f);}}
        for(int j=0;j<order.Length;j++){int m=order[j];float hp=.3f;for(int i=0;i<n;i++){hp+=.15f;}
            Brief(f.Floor("Fen ring",HcFoot(c,m)+SZ*.06f,2.4f,ThreeGood,Surface.Wave,.8f),1.6f,.5f,.3f);
            // Awakened: when the slow mending has run its course it closes with one more.
            if(s.Improved){Brief(f.Light("Last mend",HcChest(c,m)+cam*.4f,2f,ThreeGood,Surface.Starburst,.9f),2.66f,.2f);}}
        return 1.24f;
    }
}
