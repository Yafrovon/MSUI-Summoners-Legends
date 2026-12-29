using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Goblin Sapper. Three workshop tools, then five charges. Every charge is planted at 1.60 and then either
// goes off by itself, is made safe for its reward, or never takes hold. Each has its own trigger and its own safe.
public partial class Valley
{
    static readonly Color ThreeSapBrass=new("e8b23c"),ThreeSapRed=new("d8382c"),ThreeSapGreen=new("8fd33a"),ThreeSapTeal=new("2fb7b0"),ThreeSapWood=new("a5622f"),ThreeSapDark=new("3a2a52"),ThreeSapHot=new("ff7a22");

    static void ThreeCastsSapper(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Goblin Sapper:1:Fuse Tap"]=((v,c)=>v.ThreeFlitGun(c),.07f,CastMode.Stand);
        t["catalog:Goblin Sapper:2:Fuse Cutter"]=((v,c)=>v.ThreeCigarCutter(c),.07f,CastMode.Stand);
        t["catalog:Goblin Sapper:2:Black Powder"]=((v,c)=>v.ThreePepperMill(c),.06f,CastMode.Stand);
        t["book:Fuze"]=((v,c)=>v.ThreePlungerBox(c),.05f,CastMode.Stand);
        t["book:Blix"]=((v,c)=>v.ThreeSeaMine(c),.06f,CastMode.Stand);
        t["book:Snip"]=((v,c)=>v.ThreeCherryBombs(c),.05f,CastMode.Stand);
        t["book:Glint"]=((v,c)=>v.ThreeFlashBulb(c),.05f,CastMode.Stand);
        t["book:Charr"]=((v,c)=>v.ThreeJackBox(c),.06f,CastMode.Stand);
    }
    // The packed goblin has no texture on his crest, so the study gives it one flat dye.
    public void ThreeDyeCrest(int id)
    {
        foreach(var part in Figures[id].GetChild<Node3D>(0).FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>())
            for(int i=0;i<part.Mesh.GetSurfaceCount();i++){var skin=part.GetActiveMaterial(i);if(skin is BaseMaterial3D{AlbedoTexture:null}||skin?.ResourceName.Contains("unbound")==true||part.Mesh.ResourceName.Contains("Geoset_2_c0_v2_s4"))part.SetSurfaceOverrideMaterial(i,new StandardMaterial3D{AlbedoColor=new Color("b5341f"),Roughness=.8f});}
    }

    // One rolling lump of gas, fire or smoke. Where it goes and how it grows belong to the cast.
    static Piece ThreePuff(Sculpt f,string name,Func<float,Vector3> way,Func<float,float> size,float seed,ShaderMaterial skin,float start,float end)=>ThreeTurn(f,name,26,16,way,t=>new Basis(new Vector3(MathF.Sin(seed),MathF.Cos(seed),.6f).Normalized(),seed+t*3.4f),(u,v,t)=>{float a=v*MathF.PI,w=u*MathF.Tau;float lump=.17f*MathF.Sin(w*3+seed+t*4)*MathF.Sin(a*4+seed*2)+.11f*MathF.Sin(w*7-seed*3-t*7)*MathF.Sin(a*7+seed)+.06f*MathF.Sin(w*12+seed)*MathF.Sin(a*11-t*9);float r=size(t)*(1+lump);return (r*MathF.Sin(a),-r*MathF.Cos(a));},skin,start,end,0,0);
    // Dry fire: dark seams, orange body, yellow where it is hottest. No shine, or it turns into fruit.
    static ShaderMaterial ThreeFlare(int k)=>ThreeMatter(k%3==0?new("5a1016"):new("8a1c10"),k%2==0?new("ff6a18"):new("ff9a24"),new("ffd24a"),1,1.1f,new(5,6),new(.3f,-2.4f),.7f,0,0,0,0,0);
    static ShaderMaterial ThreeReek(Color deep,Color body,Color pale)=>ThreeMatter(deep,body,pale,1.5f,.3f,new(4,5),new(.2f,-1.2f),.66f,0,0,0,.62f,0);

    // ── Fuse Tap · the flit gun ──────────────────────────────────────────────
    float ThreeFlitGun(Casting c)
    {
        c.Beats(.34f,.5f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var dir=W(K9Dir(c));dir=(dir-SZ*dir.Dot(SZ)).Normalized();var hit=HcChest(c,m)+cam*.3f+SZ*.25f;
        var rest=HcCrown(c,c.Who.Id)+SZ*.45f+dir*1.1f;var aim=hit-dir*1.75f+SZ*.1f;var lob=HcLob(rest,aim,.9f);
        float Kick(float t)=>-.28f*Crest(Math.Clamp((t-.72f)/.2f,0,1));
        Vector3 Way(float t)=>lob(Ease(t,.3f,.58f))+dir*Kick(t)-SZ*(3.4f*MathF.Pow(Ease(t,1.22f,1.62f),1.7f));
        var gun=f.Hub("Flit gun",rest);ThreeMove(gun,Way,t=>new Basis(SZ.Cross(dir),-.5f*(1-Ease(t,.3f,.56f))+.9f*Ease(t,1.22f,1.6f)),t=>Ease(t,.01f,.16f));Piece P(Piece p){On(p,gun).Natural=true;return p;}
        P(ThreeSpun(f,"Pump barrel",rest-dir*.95f,dir,[(0,0),(.27f,.02f),(.3f,.1f),(.24f,.16f),(.24f,1.5f),(.3f,1.56f),(.28f,1.66f),(.1f,1.86f),(.07f,2.05f),(0,2.05f)],14,ThreeSapRed,Surface.Mint));
        for(int i=0;i<2;i++)P(ThreeSpun(f,"Barrel band",rest-dir*(.5f-.7f*i),dir,[(.23f,-.05f),(.3f,-.03f),(.3f,.03f),(.23f,.05f)],14,ThreeSapBrass,Surface.Mint));
        var low=rest+dir*.62f-SZ*.36f;P(ThreeSpun(f,"Poison tank",low-SZ*.62f,SZ,[(0,0),(.4f,.03f),(.47f,.14f),(.47f,.52f),(.4f,.64f),(.16f,.7f),(.14f,.86f),(0,.86f)],14,ThreeSapGreen,Surface.Mint));P(ThreeSpun(f,"Tank band",low-SZ*.3f,SZ,[(.45f,-.07f),(.52f,-.04f),(.52f,.04f),(.45f,.07f)],14,ThreeSapBrass,Surface.Mint));
        // The plunger is drawn before the flight and driven home on the hit.
        float Out(float t)=>.95f*Ease(t,.16f,.34f)*(1-Ease(t,.62f,.72f));var rod=On(f.Hub("Pump rod",rest),gun);rod.Animate=(p,t)=>p.Node.Position=-dir*Out(t);
        On(f.Limb("Rod",rest-dir*1.35f,rest-dir*.5f,.12f,ThreePale,Surface.Mint),rod).Natural=true;var across=SZ.Cross(dir);On(ThreeSpun(f,"Pump grip",rest-dir*1.36f-across*.38f,across,[(0,0),(.12f,.03f),(.14f,.2f),(.1f,.38f),(.14f,.56f),(.12f,.73f),(0,.76f)],10,ThreeSapWood,Surface.Mint),rod).Natural=true;
        // One hard puff. Fat rolls of gas tumble out of the nozzle, wrap the foe, then sink into the grass.
        for(int i=0;i<13;i++){int k=i;float a=i*2.4f,go=.66f+.012f*i;var up=dir.Cross(across);var o=(across*MathF.Cos(a)+up*MathF.Sin(a))*(.25f+.06f*(i%6));var nose=aim+dir*1.1f;var spread=hit+o*1.7f-dir*(.55f-.1f*(i%5));var low1=spread;low1.Z=HcFoot(c,m).Z-.55f;
            ThreePuff(f,"Poison puff",t=>{float q=1-MathF.Exp(-Math.Max(0,t-go)*11);return nose.Lerp(spread,q).Lerp(low1,MathF.Pow(Ease(t,1.02f+.02f*k,1.44f+.012f*k),1.5f));},t=>(.1f+.36f*(1-MathF.Exp(-Math.Max(0,t-go)*9)))*(.8f+.07f*(k%5)),k,ThreeReek(new("2a6a1c"),k%3==0?new("b9e84a"):ThreeSapGreen,new("f2ffc4")),go,1.62f);}
        HcBurst(c,HcWorld(m,.2f),.72f,2.6f,1);Slivers(f,hit,dir+SZ*.5f,1.6f,10,ThreeSapGreen,.73f,.12f);
        if(s.Miss){ThreeShrug(f,c,m,1.0f,1.82f);for(int i=0;i<5;i++){var a=hit+across*((i-2)*.3f);var b=HcFoot(c,m)+across*((i-2)*.55f)+dir*.5f-SZ*.2f;Arc(Brief(f.Ovoid("Spray blown off",a,SZ,.2f,.24f,ThreeSapGreen,Surface.Mint),.92f+.03f*i,.42f),a,b,.4f);}}

        return .5f;
    }

    // ── Fuse Cutter · the cigar guillotine ───────────────────────────────────
    float ThreeCigarCutter(Casting c)
    {
        c.Beats(.5f,.7f,1.2f,2.4f);
        var f=DrillFloor(c,2.4f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=cam.Cross(x).Normalized();var dir=W(K9Dir(c));
        var from=HcCrown(c,c.Who.Id)+SZ*.7f+dir*1.0f;var star=HcCrown(c,m)+SZ*1.55f;var chest=HcChest(c,m)+cam*.7f;var lob=HcLob(from,star,.7f);
        Vector3 Way(float t)=>t<.86f?lob(Ease(t,.24f,.58f)):star.Lerp(chest,Ease(t,.86f,1.0f))-SZ*(3.8f*MathF.Pow(Ease(t,1.72f,2.2f),1.7f));
        float Blade(float t)=>1.24f*(1-Ease(t,.66f,.74f)+Ease(t,.84f,.94f)-MathF.Pow(Math.Clamp((t-.98f)/.07f,0,1),2));
        var hub=f.Hub("Cigar cutter",from);ThreeMove(hub,Way,t=>new Basis(cam,-1.2f*(1-Ease(t,.2f,.58f))+.14f*Crest(Math.Clamp((t-1.05f)/.3f,0,1))+.5f*Ease(t,1.72f,2.2f)),t=>Ease(t,.01f,.22f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // Two brass cheeks with a round eye, a finger ring on either side and a steel blade between them.
        foreach(float e in new[]{-1f,1f}){P(ThreeSpun(f,"Brass cheek",from+cam*(.13f*e),cam*e,[(.62f,-.05f),(1.02f,-.05f),(1.06f,.0f),(1.0f,.06f),(.7f,.07f),(.62f,.02f),(.62f,-.05f)],22,ThreeSapBrass,Surface.Mint));P(ThreeSpun(f,"Finger ring",from+x*(1.42f*e),cam,[(.3f,-.12f),(.46f,-.08f),(.46f,.08f),(.3f,.12f),(.3f,-.12f)],16,ThreeSapRed,Surface.Mint));for(int i=0;i<3;i++){float a=MathF.PI*(.5f+.36f*(i-1))+(e>0?0:MathF.PI);P(f.Ovoid("Cheek rivet",from+(x*MathF.Cos(a)+y*MathF.Sin(a))*.86f+cam*.22f,cam,.15f,.14f,ThreePale,Surface.Mint));}}
        var blade=On(f.Hub("Drop blade",from),hub);blade.Animate=(p,t)=>p.Node.Position=y*Blade(t);
        On(ThreeSlab(f,"Steel blade",from,x,y,[new(-.62f,-.42f),new(0,-.66f),new(.62f,-.42f),new(.62f,.72f),new(-.62f,.72f)],.12f,new Color("cfe6ff"),Surface.Mint,.05f),blade).Natural=true;On(ThreeSlab(f,"Blade back",from+y*.78f,x,y,ThreeBoxed(1.0f,.24f),.26f,ThreeSapWood,Surface.Mint,.05f),blade).Natural=true;
        // A strand of the foe's gold magic is drawn up out of the body into the eye. The blade cuts it, the loose end burns out and the rest drops away.
        var lit=HcChest(c,m)+cam*.45f;ThreeWisp(f,"buff",t=>lit.Lerp(star,Ease(t,.42f,.66f)),t=>1.05f*Ease(t,.36f,.5f)*(1-Ease(t,.73f,.8f)),_=>0,.36f,.8f);
        ThreeTube(f,"Gold strand",22,8,(u,t)=>lit.Lerp(star,u*Ease(t,.42f,.66f))+x*(.13f*MathF.Sin(u*9-t*15)*MathF.Sin(u*MathF.PI))-SZ*(3.1f*u*Ease(t,.735f,1.0f)),
            (u,t)=>.004f+.12f*MathF.Sqrt(Math.Min(1,(1-u)*8+.05f))*Ease(t,.38f,.5f)*(1-Ease(t,.84f,1.02f)),ThreeMatter(new("7a4210"),ThreeWarm,new("fffbe0"),.95f,.6f,new(3,6),new(.3f,-3),.6f),.38f,1.03f,0,.06f);
        foreach(float e in new[]{-1f,1f}){float k=e;var b=HcFoot(c,m)+x*(1.3f*e)+cam*.7f-SZ*.35f;var drop=HcLob(star,b,.5f);ThreeWisp(f,"buff",t=>drop(Math.Clamp((t-.74f)/.5f,0,1)),t=>.62f*(1-Ease(t,1.05f,1.25f)),t=>.5f*Ease(t,.8f,1.25f),.74f,1.26f);}
        Brief(f.Light("Snip",star+cam*.4f,2.2f,ThreePale,Surface.Starburst,.95f),.73f,.18f);
        HcBurst(c,HcWorld(m),1.05f,3.6f,2);Slivers(f,chest,x+SZ*.4f,2f,12,ThreePale,1.06f,.12f);
        if(s.Miss)ThreeShrug(f,c,m,1.3f,2.32f);
        else{
            // A slice of armour goes the same way.
            var a=chest+x*.2f;var b=HcFoot(c,m)+x*1.7f+cam*.6f-SZ*.3f;var lob2=HcLob(a,b,1.0f);var plate=f.Hub("Cut plate",a);ThreeMove(plate,t=>lob2(Math.Clamp((t-1.06f)/.6f,0,1)),t=>new Basis(cam,-6*Math.Max(0,t-1.06f))*new Basis(x,3*Math.Max(0,t-1.06f)),t=>t<1.055f||t>1.67f?.001f:1);
            On(ThreeSlab(f,"Armour slice",a,x,y,[new(-.4f,-.5f),new(.3f,-.44f),new(.46f,.1f),new(.2f,.5f),new(-.44f,.4f)],.16f,new Color("7f93b8"),Surface.Mint,.05f),plate).Natural=true;}
        return .7f;
    }

    // ── Black Powder · the pepper mill ───────────────────────────────────────
    float ThreePepperMill(Casting c)
    {
        c.Beats(.5f,.7f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);
        var from=HcCrown(c,c.Who.Id)+SZ*.8f+W(K9Dir(c))*1.2f;var over=mid+SZ*2.95f+flat*.4f;var lob=HcLob(from,over,.5f);
        Vector3 Way(float t)=>lob(Ease(t,.2f,.56f))+along*(.9f*MathF.Sin((t-.6f)*9)*Ease(t,.56f,.66f)*(1-Ease(t,1.0f,1.12f)))+(from+SZ*9.5f-W(K9Dir(c))*3f-over)*Ease(t,1.24f,2.1f);
        var mill=f.Hub("Pepper mill",from);ThreeMove(mill,Way,t=>new Basis(flat,.9f*(1-Ease(t,.24f,.56f))+.16f*MathF.Sin(t*14)*Ease(t,.56f,.7f)*(1-Ease(t,1f,1.1f))+.7f*Ease(t,1.24f,1.6f)),t=>Ease(t,.01f,.2f));Piece P(Piece p){On(p,mill).Natural=true;return p;}
        P(ThreeSpun(f,"Mill body",from-SZ*1.05f,SZ,[(0,0),(.58f,0),(.62f,.12f),(.46f,.26f),(.36f,.56f),(.34f,.86f),(.46f,1.14f),(.48f,1.3f),(.3f,1.4f),(0,1.4f)],18,ThreeSapWood,Surface.Mint));P(ThreeSpun(f,"Mill foot",from-SZ*1.06f,SZ,[(.56f,-.03f),(.68f,.0f),(.68f,.12f),(.58f,.16f)],18,ThreeSapBrass,Surface.Mint));P(ThreeSpun(f,"Mill collar",from-SZ*.2f,SZ,[(.32f,-.08f),(.42f,-.04f),(.42f,.04f),(.32f,.08f)],18,ThreeSapBrass,Surface.Mint));
        var head=On(f.Hub("Mill head",from),mill);head.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,-17*Math.Clamp(t-.58f,0,.5f));
        On(ThreeSpun(f,"Turning head",from+SZ*.36f,SZ,[(0,0),(.46f,0),(.52f,.14f),(.44f,.4f),(.22f,.56f),(.16f,.64f),(0,.64f)],18,ThreeSapRed,Surface.Mint),head).Natural=true;On(f.Ovoid("Head knob",from+SZ*1.12f,SZ,.38f,.38f,ThreeSapBrass,Surface.Mint),head).Natural=true;
        On(f.Limb("Crank",from+SZ*.7f,from+SZ*.8f+along*.95f,.14f,ThreePale,Surface.Mint),head).Natural=true;On(ThreeSpun(f,"Crank grip",from+SZ*.66f+along*.95f,SZ,[(0,0),(.14f,.02f),(.16f,.3f),(.12f,.46f),(0,.48f)],10,ThreeSapBrass,Surface.Mint),head).Natural=true;
        // Coarse black grains rattle down over both of them and lie in the grass until they catch.
        for(int i=0;i<44;i++){int m=order[i%order.Length];float a=i*2.4f,r=.25f+.95f*((i*7)%11)/11f;var b=HcFoot(c,m)+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,.08f);float at=.62f+.009f*i;var g=f.Ovoid("Black pepper",over,SZ,.13f+.05f*(i%3),.12f+.04f*(i%2),i%4==0?new Color("5b4a6e"):new Color("1c1524"),Surface.Mint);g.Natural=true;var fall=HcLob(over-SZ*1.0f+along*(.5f*MathF.Sin(i)),b,.1f);float lit=1.05f+.012f*(i%9);
            ThreeMove(g,t=>fall(Math.Clamp((t-at)/.22f,0,1)),t=>new Basis(cam,t*9+i),t=>t<at||t>lit?.001f:1);}
        foreach(int m in order){var foot=HcFoot(c,m);int mm=m;HcBurst(c,HcWorld(m,.3f),1.05f,3.4f,2);
            // The powder goes up as a ground fire: hot rolls first, thin sour smoke after them.
            for(int i=0;i<12;i++){int k=i;float a=i*2.4f+m,rr=.3f+.075f*i;var root=foot+new Vector3(MathF.Cos(a)*rr,MathF.Sin(a)*rr,.05f);float go=1.03f+.012f*(i%6);bool smoke=i%4==3;ThreePuff(f,smoke?"Sour smoke":"Powder fire",t=>root+SZ*((smoke?2.3f:1.45f)*(1-MathF.Exp(-Math.Max(0,t-go)*5))*(.6f+.12f*(k%5))-3.4f*MathF.Pow(Math.Max(0,t-go-.22f),2)*3.2f),t=>(smoke?.3f:.42f)*(1-MathF.Exp(-Math.Max(0,t-go)*16)),k+mm,smoke?ThreeReek(new("3b2a4a"),new("7fae4a"),new("d8f0a0")):ThreeFlare(k),go,1.72f);}
            // The scorch is left as a ragged black patch that sinks.
            ThreeLoft(f,"Scorched patch",22,5,(u,v,t)=>{float a=u*MathF.Tau;float r=(1.25f+.22f*MathF.Sin(a*5+mm)+.12f*MathF.Sin(a*11))*v*Ease(t,1.04f,1.22f);return foot+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,.07f+.05f*(1-v)-.2f*Ease(t,1.95f,2.36f));},ThreeMatter(new("120c18"),new("463a52"),ThreeSapGreen,.9f,.15f,new(9,5),new(0,.2f),.84f,0,.12f),1.04f,2.38f,0,0);
            if(s.Miss&&m!=s.Foes[0])ThreeShrug(f,c,m,1.3f,2.36f);}
        return .7f;
    }

    // ── Fuze · the plunger box ───────────────────────────────────────────────
    float ThreePlungerBox(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();var road=ThreeRoad(c,m);
        bool stuck=!s.Miss,blows=stuck&&!s.Off;var place=HcFoot(c,m)+road*4.6f+x*.5f;float bang=2.34f;
        // A red box with a brass T. The bar stands high all the time the charge is live.
        Vector3 Post(float t)=>-SZ*(3.4f*(1-Ease(t,.03f,.46f))+3.6f*MathF.Pow(Ease(t,2.66f,3.06f),1.4f));float Bar(float t)=>.95f*Ease(t,.6f,.86f)*(1-(blows?MathF.Pow(Math.Clamp((t-2.06f)/.1f,0,1),1.6f):s.Off?.0f:Ease(t,2.2f,2.6f)))+(s.Off?.35f*Crest(Math.Clamp((t-2.14f)/.3f,0,1)):0)+.03f*MathF.Sin(t*60)*Ease(t,1.62f,1.7f)*(1-Ease(t,2.0f,2.06f))*(stuck?1:0);
        var box=f.Hub("Blasting box",place);ThreeMove(box,t=>place+Post(t));Piece P(Piece p){On(p,box).Natural=true;return p;}
        P(ThreeSpun(f,"Box shell",place,SZ,[(0,0),(1.12f,0),(1.16f,.1f),(1.0f,.2f),(.98f,1.08f),(1.12f,1.18f),(1.1f,1.32f),(.3f,1.36f),(0,1.36f)],4,ThreeSapRed,Surface.Mint));foreach(float e in new[]{-1f,1f})P(ThreeSpun(f,"Cable post",place+x*(.42f*e)+flat*.3f+SZ*1.34f,SZ,[(0,0),(.17f,0),(.17f,.1f),(.09f,.14f),(.09f,.26f),(.16f,.3f),(.16f,.4f),(0,.42f)],9,ThreeSapBrass,Surface.Mint));P(ThreeSlab(f,"Warning plate",place+flat*.78f+SZ*.66f,x,SZ,[new(-.36f,-.3f),new(.36f,-.3f),new(0,.36f)],.1f,ThreeSapBrass,Surface.Mint,.03f));
        var bar=On(f.Hub("Plunger",place),box);bar.Animate=(p,t)=>p.Node.Position=SZ*Bar(t);On(f.Limb("Plunger rod",place+SZ*.5f,place+SZ*1.62f,.17f,ThreePale,Surface.Mint),bar).Natural=true;On(ThreeSpun(f,"Plunger bar",place+SZ*1.7f-x*.78f,x,[(0,0),(.17f,.04f),(.19f,.3f),(.12f,.5f),(.12f,1.06f),(.19f,1.26f),(.17f,1.52f),(0,1.56f)],11,ThreeSapBrass,Surface.Mint),bar).Natural=true;
        // Three sticks tied with a cord go over on the end of the cable.
        var throwFrom=HcCrown(c,c.Who.Id)+SZ*.5f+x*.3f;var chest=HcChest(c,m)+cam*.62f;var lob=HcLob(throwFrom,chest,1.5f);var floor=HcFoot(c,m)+road*1.3f+SZ*.2f;var slip=HcLob(chest,floor,.5f);
        Vector3 Sticks(float t)=>t<1.6f?lob(MathF.Pow(Math.Clamp((t-1.2f)/.4f,0,1),.9f)):s.Miss?slip(Ease(t,1.62f,1.95f))-SZ*(1.8f*Ease(t,2.5f,2.9f)):s.Off?slip(Ease(t,2.2f,2.5f))-SZ*(1.8f*Ease(t,2.6f,3.0f)):chest;
        var pack=f.Hub("Red sticks",throwFrom);ThreeMove(pack,Sticks,t=>new Basis(cam,.35f+(t<1.6f?-9*(1.6f-t)*Ease(t,1.2f,1.24f):0)),t=>Ease(t,.5f,.8f)*(blows&&t>bang?.001f:1));
        for(int i=0;i<3;i++){var o=x*((i-1)*.36f)+cam*(i==1?.2f:0);On(ThreeSpun(f,"Red stick",throwFrom+o-SZ*.6f,SZ,[(0,0),(.17f,.0f),(.19f,.04f),(.19f,1.16f),(.17f,1.2f),(0,1.2f)],10,ThreeSapRed,Surface.Mint),pack).Natural=true;On(ThreeSpun(f,"Stick cap",throwFrom+o+SZ*.6f,SZ,[(0,0),(.12f,0),(.06f,.1f),(0,.16f)],8,ThreePale,Surface.Mint),pack).Natural=true;}
        foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Tie cord",throwFrom+SZ*(.26f*e)+cam*.1f,x,SZ,ThreeBoxed(1.16f,.17f),.62f,ThreeSapBrass,Surface.Mint,.05f),pack).Natural=true;
        // The cable is loose on the grass, tight when live and jumps out of its post when it is made safe.
        float Free(float t)=>s.Off?Ease(t,2.12f,2.34f):0;var plug=place+x*.42f+flat*.3f+SZ*1.6f;Vector3 End(float t)=>plug+Post(t)+(x*1.4f+SZ*(.8f*Crest(Free(t)))-SZ*(1.45f*Free(t)))*Free(t);
        ThreeTube(f,"Cable",34,7,(u,t)=>End(t).Lerp(Sticks(t)-SZ*.55f,u)-SZ*((.6f-.4f*Ease(t,1.5f,1.62f)+.5f*Free(t))*4*u*(1-u))+x*(.2f*MathF.Sin(u*9)*(1-Ease(t,1.5f,1.62f))),(u,t)=>.085f*Ease(t,.74f,.9f)*(blows&&t>bang?0:1)+.001f,ThreeMatter(ThreeSapDark,ThreeSapBrass,ThreePale,1,.2f,new(2,40),Vector2.Zero,.6f),.72f,3.02f,0,0);
        HcBurst(c,HcWorld(m),1.6f,3.4f,1);Slivers(f,chest,SZ-road*.4f,1.8f,9,ThreeSapBrass,1.61f,.12f);
        if(s.Miss){ThreeShrug(f,c,m,1.84f,3.04f);return 1.2f;}
        if(blows){
            var spark=f.Hub("Cable spark",plug);ThreeMove(spark,t=>{float u=Ease(t,2.14f,bang);return End(t).Lerp(chest-SZ*.55f,u)-SZ*(.2f*4*u*(1-u));},null,t=>t<2.13f||t>bang?.001f:1);On(f.Light("Spark",plug,1.2f,ThreeSapHot,Surface.Starburst,1),spark);On(f.Ovoid("Spark seed",plug,SZ,.26f,.26f,ThreePale,Surface.Mint),spark).Natural=true;
            // The blast is a ball of fire rolls bursting outward. The outer ones darken to smoke and drop into the grass.
            for(int i=0;i<22;i++){int k=i;float z=1-1.5f*(i+.5f)/22,a=i*2.4f,r=MathF.Sqrt(Math.Max(0,1-z*z));var d=x*(MathF.Cos(a)*r)+road*(MathF.Sin(a)*r)+SZ*z;bool smoke=i%3==2;float reach=smoke?1.75f:1.2f;var skin=smoke?ThreeReek(new("241a30"),new("6b5264"),new("c08a70")):ThreeFlare(k);
                ThreePuff(f,smoke?"Blast smoke":"Blast fire",t=>{float g=Math.Max(0,t-bang);return chest+d*(reach*(1-MathF.Exp(-g*13)))+SZ*(.5f*(1-MathF.Exp(-g*6))-9f*MathF.Pow(Math.Max(0,g-.2f),1.8f));},t=>(smoke?.4f:.56f)*(1-MathF.Exp(-Math.Max(0,t-bang)*18)),k*1.7f,skin,bang,bang+.74f);}
            HcBurst(c,HcWorld(m),bang,5f,3);ThreeFlinch(c,m,bang,.1f);Brief(f.Floor("Blast ring",HcFoot(c,m)+SZ*.06f,5.4f,ThreeSapHot,Surface.Wave,.9f),bang,.42f,.3f);Slivers(f,chest,SX+SZ*.5f,3f,18,ThreeSapHot,bang+.01f,.16f);
        }else{
            // Pulled out of its post the charge is only three sticks, and the unspent spark is shared out.
            Brief(f.Light("Plug out",plug+cam*.3f,1.7f,ThreeCool,Surface.Starburst,.95f),2.13f,.2f);for(int i=0;i<s.Allies.Length;i++){int a=s.Allies[i];var to=HcCrown(c,a)+SZ*.7f;var arc=HcLob(plug,to,1.2f);var bit=f.Hub("Shared spark",plug);float g0=2.16f+.05f*i;ThreeMove(bit,t=>arc(Ease(t,g0,g0+.34f)),t=>new Basis(cam,t*9),t=>t<g0||t>g0+.36f?.001f:1);On(ThreeSlab(f,"Spark bolt",plug,x,SZ,[new(-.1f,.5f),new(.26f,.5f),new(.08f,.1f),new(.3f,.1f),new(-.16f,-.56f),new(-.02f,-.08f),new(-.26f,-.08f)],.16f,ThreeCool,Surface.Mint,.04f),bit).Natural=true;HcWake(f,"Shared path",u=>arc(u),g0,.34f,9,.3f,ThreeCool,ThreeSapTeal);
                }}
        return 1.2f;
    }

    // ── Blix · the sea mine ──────────────────────────────────────────────────
    float ThreeSeaMine(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=cam.Cross(x).Normalized();var road=ThreeRoad(c,m);bool blows=!s.Off&&!s.Miss;float bang=2.36f;
        var start=HcFoot(c,m)+road*5.0f+x*.6f;var from=start+SZ*2.0f;var stick=HcChest(c,m)+road*.95f+SZ*.15f;var lob=HcLob(from,stick,.8f);var roll=HcFoot(c,m)+road*3.0f+x*1.2f+SZ*.8f;var off=HcLob(stick,roll,.6f);
        // It comes up out of a pool, dripping, on its own mooring chain.
        Vector3 Way(float t){float go=MathF.Pow(Math.Clamp((t-1.18f)/.42f,0,1),1.3f);var p=t<1.6f?lob(go)-SZ*(3.6f*(1-Ease(t,.1f,.7f)))+SZ*(.1f*MathF.Sin(t*6)*(1-go)):stick;if(s.Miss)p=t<1.6f?p:off(Ease(t,1.6f,1.98f))-SZ*(2.4f*Ease(t,2.4f,2.9f));if(s.Off&&t>2.3f)p=off(Ease(t,2.3f,2.66f))-SZ*(2.4f*Ease(t,2.68f,3.06f));return p;}
        float Horn(float t)=>s.Off?1-.75f*Ease(t,2.22f,2.34f):1+(blows?.25f*Crest(Math.Clamp((t-2.2f)/.32f,0,1)):0);
        ThreeLoft(f,"Pool",26,6,(u,v,t)=>{float a=u*MathF.Tau;float g=Ease(t,.05f,.36f)*(1-Ease(t,1.3f,1.7f));float r=1.7f*v*g;return start+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,.09f+.1f*MathF.Sin(v*12-t*9)*g*v);},ThreeMatter(new("0f4a78"),ThreePlainsSky,new("d9f4ff"),.92f,.3f,new(8,5),new(.3f,1.6f),.84f,0,.16f),.05f,1.72f,0,0);
        var hub=f.Hub("Sea mine",from);ThreeMove(hub,Way,t=>new Basis(road.Cross(SZ),t<1.2f?.12f*MathF.Sin(t*5):-.9f*Math.Clamp((t-1.2f)/.4f,0,1)*1f+(s.Off?3*Ease(t,2.3f,2.66f):s.Miss?3*Ease(t,1.6f,1.98f):0)),t=>blows&&t>bang?.001f:1+(blows?.12f*Ease(t,2.2f,bang):0));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Mine shell",from-y*.92f,y,[(0,0),(.36f,.06f),(.66f,.24f),(.86f,.54f),(.92f,.86f),(.92f,.98f),(.86f,1.3f),(.66f,1.6f),(.36f,1.78f),(0,1.84f)],18,new Color("1f6c8f"),Surface.Mint));P(ThreeSpun(f,"Mine girdle",from,y,[(.86f,-.16f),(1.0f,-.1f),(1.0f,.1f),(.86f,.16f)],18,ThreeSapBrass,Surface.Mint));
        for(int i=0;i<11;i++){float z=1-2*(i+.5f)/11,a=i*2.4f,r=MathF.Sqrt(1-z*z);var o=(x*(MathF.Cos(a)*r)+cam*(MathF.Sin(a)*r)+y*z).Normalized();var horn=On(f.Hub("Mine horn",from),hub);horn.Animate=(p,t)=>p.Node.Position=o*(-.42f*(1-Horn(t)));
            On(ThreeSpun(f,"Horn",from+o*.84f,o,[(0,0),(.2f,0),(.2f,.1f),(.13f,.14f),(.11f,.4f),(.16f,.46f),(.13f,.6f),(0,.64f)],9,ThreeSapBrass,Surface.Mint),horn).Natural=true;var tip=On(f.Ovoid("Horn lamp",from+o*1.46f,o,.25f,.22f,s.Off?ThreeCool:ThreeSapRed,Surface.Mint),horn);tip.Natural=true;}
        // Three wires cross its face. Only the blue one matters.
        for(int i=0;i<3;i++){float k=i-1;Color col=i==1?ThreeCool:i==0?ThreeSapRed:ThreeSapGreen;for(int e=-1;e<=1;e+=2){int side=e;var q=On(f.Hub("Wire half",from),hub);if(i==1&&s.Off)q.Animate=(p,t)=>p.Node.Basis=new Basis(y,side*.7f*Ease(t,2.2f,2.32f));
            for(int j=0;j<3;j++){Vector3 Wi(float u)=>from+(cam*MathF.Cos(u)+x*MathF.Sin(u))*1.0f+y*(.3f*k+.14f*MathF.Cos(u*4+i));On(f.Limb("Wire",Wi(side*.28f*j),Wi(side*.28f*(j+1)),.11f,col,Surface.Mint),q).Natural=true;}}}
        ThreeSpan(f,"Mooring chain",t=>Way(t)-SZ*.9f,t=>t<1.2f?start-SZ*.3f:Way(t)-SZ*(.9f+1.3f*(1-Ease(t,1.5f,1.9f)))+road*.5f,.16f,ThreePale,Surface.Mint,.4f,1.9f,fade:0).Natural=true;
        HcBurst(c,HcWorld(m),1.6f,3.8f,2);Slivers(f,stick,-road+SZ*.6f,1.9f,10,ThreePlainsSky,1.61f,.13f);
        if(s.Miss){ThreeShrug(f,c,m,1.84f,3.04f);return 1.2f;}
        if(blows){
            // Water stands up as a wall, breaks inward and takes half of what the foe had waited for.
            var foot=HcFoot(c,m)+road*.4f;ThreeTurn(f,"Mine plume",40,16,_=>foot,_=>Basis.Identity,(u,v,t)=>{float g=Ease(t,bang,bang+.12f),d=Ease(t,bang+.2f,bang+.6f);float jag=MathF.Abs(MathF.Sin(u*MathF.Tau*3.5f+1));return ((.85f-.3f*v+.1f*jag)*(.4f+.6f*g),(3.0f*v-.5f*(1-jag)*v*v)*g*(1-d));},ThreeMatter(new("0f4a78"),new("4fc3f2"),new("e4f8ff"),.9f,.3f,new(10,7),new(.1f,-3.4f),.84f,0,.2f),bang,bang+.62f,0,0);
            for(int i=0;i<15;i++){int k=i;float a=i*2.4f,v0=10.6f+.5f*(i%5),side0=1.7f+.32f*(i%4);var d=new Vector3(MathF.Cos(a),MathF.Sin(a),0);Vector3 Jet(float g){g=Math.Max(0,g);return foot+d*(.25f+side0*g)+SZ*(v0*g-22f*g*g);}ThreeTube(f,"Thrown water",16,8,(u,t)=>Jet(t-bang-.13f*(1-u)),(u,t)=>.03f+.17f*MathF.Pow(u,1.5f)*(1-MathF.Pow(u,8)),ThreeMatter(new("0f4a78"),new("5fd0f6"),Colors.White,.92f,.3f,new(3,7),new(0,-4),.78f),bang,bang+.74f,0,0);}
            HcBurst(c,HcWorld(m),bang,4.6f,2);ThreeFlinch(c,m,bang,.09f);Slivers(f,HcChest(c,m),SX+SZ*.5f,2.7f,16,ThreePlainsSky,bang+.01f,.17f);
        }else{
            Brief(f.Light("Blue wire cut",stick+cam*1.2f,2.2f,ThreeCool,Surface.Starburst,.95f),2.2f,.2f);Slivers(f,stick+cam*1.1f,x,1.4f,8,ThreeCool,2.2f,.1f);
            int id=c.Who.Id;var a=stick+cam*1.0f;var to=HcCrown(c,id)+SZ*.6f;var arc=HcLob(a,to,1.6f);ThreeTube(f,"Blue charge",18,7,(u,t)=>arc(Math.Clamp(Ease(t,2.24f,2.64f)-.16f*(1-u),0,1)),(u,t)=>.17f*MathF.Sin(MathF.PI*Math.Clamp(.1f+.85f*u,0,1))+.001f,ThreeMatter(new("1757b8"),ThreeCool,Colors.White,1,.8f,new(3,6),new(0,-5),.7f),2.24f,2.66f,0,0);
            }
        return 1.2f;
    }

    // ── Snip · the cherry bombs ──────────────────────────────────────────────
    float ThreeCherryBombs(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=cam.Cross(x).Normalized();var road=ThreeRoad(c,m);bool safe=s.Off||s.Improved,blows=!safe&&!s.Miss;float bang=2.32f;
        var hold=HcCrown(c,c.Who.Id)+SZ*1.4f+W(K9Dir(c))*1.2f;var hook=HcCrown(c,m)+SZ*.15f+cam*.55f;var lob=HcLob(hold,hook,1.1f);var floor=HcFoot(c,m)+road*1.6f+SZ*.5f;var slip=HcLob(hook,floor,.4f);
        // Hung over the shoulder by its forked stalk, one fruit on either side.
        Vector3 Way(float t)=>t<1.6f?lob(MathF.Pow(Math.Clamp((t-1.18f)/.42f,0,1),1.15f)):s.Miss?slip(Ease(t,1.62f,1.96f))-SZ*(2f*Ease(t,2.4f,2.9f)):hook;
        float Grow(float t)=>.12f+.88f*Ease(t,.12f,.84f);float Sway(float t)=>.35f*MathF.Sin(t*7)*(t<1.6f?.6f:MathF.Exp(-(t-1.6f)*3)+.25f);
        float Open(int e,float t)=>e*(.3f+.35f*Ease(t,1.5f,1.66f))+Sway(t);Vector3 Fruit(int e,float t){float a=Open(e,t);return Way(t)+(x*MathF.Sin(a)-y*MathF.Cos(a))*(1.25f*Grow(t));}
        bool Gone(float t)=>blows&&t>bang||safe&&t>2.26f;
        foreach(int e in new[]{-1,1}){int k=e;ThreeTube(f,"Cherry stalk",14,7,(u,t)=>{var a=Way(t);var b=Fruit(k,t)+y*.4f*Grow(t);return a.Lerp(b,u)+x*(k*.2f*MathF.Sin(u*MathF.PI)*Grow(t));},(u,t)=>(.07f+.03f*u)*Grow(t)*(Gone(t)?0:1)+.001f,ThreeMatter(new("3f7d22"),ThreeSapGreen,new("dcffa0"),1,.1f,new(2,8),Vector2.Zero,.8f),.06f,s.Miss?2.94f:2.36f,0,0);
            float pop=bang+(e>0?.12f:0);var at0=hold;var fruit=f.Hub("Cherry",hold);ThreeMove(fruit,t=>Fruit(k,t),t=>new Basis(cam,Open(k,t)),t=>blows&&t>pop||safe&&t>2.26f?.001f:Grow(t)*(1+(blows?.16f*MathF.Abs(MathF.Sin((t-1.7f)*(8+14*Ease(t,1.8f,2.3f))))*Ease(t,1.7f,1.8f):0)));
            On(ThreeSpun(f,"Cherry flesh",at0-y*.5f,y,[(0,.02f),(.3f,0),(.5f,.2f),(.58f,.48f),(.52f,.78f),(.32f,.94f),(.1f,.88f),(0,.8f)],18,ThreeSapRed,Surface.Mint),fruit).Natural=true;On(f.Ovoid("Cherry shine",at0+cam*.46f+x*-.2f+y*.18f,cam,.2f,.13f,new Color("ffd9d0"),Surface.Mint),fruit).Natural=true;On(ThreeSpun(f,"Cherry cup",at0+y*.36f,y,[(0,0),(.18f,.03f),(.12f,.14f),(.08f,.2f),(0,.2f)],8,ThreeSapBrass,Surface.Mint),fruit).Natural=true;}
        var leaf=f.Hub("Cherry leaf",hold);ThreeMove(leaf,Way,t=>new Basis(cam,.3f*MathF.Sin(t*9)),t=>Gone(t)?.001f:Grow(t));On(ThreeSlab(f,"Leaf",hold,(x+y*.5f).Normalized(),(y-x*.5f).Normalized(),[new(0,0),new(.3f,-.22f),new(.8f,-.2f),new(1.15f,.06f),new(.75f,.24f),new(.3f,.2f)],.06f,ThreeSapGreen,Surface.Mint,.02f),leaf).Natural=true;
        // The stalk end is lit. The spark eats along it while the charge is live.
        var spark=f.Hub("Stalk spark",hold);ThreeMove(spark,t=>Way(t)+y*(.5f*(1-Ease(t,1.7f,bang)))+x*(.12f*MathF.Sin(t*31)),null,t=>t<.9f||s.Miss&&t>1.9f||t>(blows?bang:2.18f)?.001f:1);On(f.Light("Spark",hold,1.1f,ThreeSapHot,Surface.Starburst,1),spark);ThreeTube(f,"Loose fuse",12,6,(u,t)=>Way(t)+y*(.55f*u*(1-Ease(t,1.7f,bang)))+x*(.25f*MathF.Sin(u*4+t*19)*u),(u,t)=>.05f*(Gone(t)?0:1)+.001f,ThreeMatter(ThreeSapWood,ThreePale,ThreePale,1,.1f,new(2,14),Vector2.Zero,.7f),.5f,s.Miss?2.94f:2.36f,.04f,0);
        HcBurst(c,HcWorld(m,.4f),1.6f,3f,1);Slivers(f,hook,SZ-road*.4f,1.7f,9,ThreeSapRed,1.61f,.12f);
        if(s.Miss){ThreeShrug(f,c,m,1.84f,3.04f);return 1.2f;}
        if(blows){
            for(int i=0;i<2;i++){float at=bang+.12f*i;int e=i==0?-1:1;var o=HcChest(c,m)+cam*.7f+x*(.75f*e);HcBurst(c,HcWorld(m,.1f),at,3.8f,2);ThreeFlinch(c,m,at,.07f);
                // Juice and pulp fly as heavy drops, each with its own arc and tail.
                for(int j=0;j<14;j++){int kk=j;float a=j*2.4f+i,up0=3.2f+1.1f*(j%4),out0=1.6f+.35f*(j%3);var d=x*(MathF.Cos(a)*out0)+road*(MathF.Sin(a)*out0)+SZ*up0;Vector3 Fly(float g){g=Math.Max(0,g);return o+d*g-SZ*(20f*g*g);}ThreeTube(f,"Cherry juice",12,9,(u,t)=>Fly(t-at-.1f*(1-u)),(u,t)=>.02f+(.16f+.03f*(kk%4))*MathF.Pow(u,1.3f)*(1-MathF.Pow(u,7)),ThreeMatter(new("8e1420"),j%3==0?ThreeSapHot:ThreeSapRed,new("ffd9c4"),1,.45f,new(2,3),new(0,-2),.8f),at,at+.66f,0,0);if(j<6)ThreePuff(f,"Cherry fire",t=>o+d*(.16f*(1-MathF.Exp(-Math.Max(0,t-at)*14)))-SZ*(7f*MathF.Pow(Math.Max(0,t-at-.12f),1.6f)),t=>.46f*(1-MathF.Exp(-Math.Max(0,t-at)*20)),kk+i*3,ThreeFlare(kk),at,at+.6f);}
                Slivers(f,o,SX+SZ*.5f,2.4f,9,i==0?ThreeSapRed:ThreeSapHot,at+.01f,.14f);}
        }else{
            // Pinched out, the fruit falls open and the hard stones go bowling at both foes' ankles.
            Brief(f.Light("Pinched out",hook+y*.3f,1.5f,ThreeCool,Surface.Starburst,.9f),2.2f,.18f);
            for(int i=0;i<10;i++){int foe=s.Foes[i%s.Foes.Length];var a=hook-y*1.2f+x*((i%2==0?-1:1)*.7f);float g=i*2.4f;var b=HcFoot(c,foe)+new Vector3(MathF.Cos(g)*.8f,MathF.Sin(g)*.8f,.18f);var arc=HcLob(a,b,.7f);int kk=i;var pit=f.Hub("Cherry stone",a);ThreeMove(pit,t=>arc(Ease(t,2.26f,2.5f))-SZ*(.7f*Ease(t,2.74f,3.02f)),t=>new Basis(cam,t*11+kk),t=>t<2.255f?.001f:1);On(f.Ovoid("Stone",a,SZ,.32f,.4f,new Color("e2b98a"),Surface.Mint),pit).Natural=true;On(f.Limb("Stone seam",a-SZ*.18f+cam*.12f,a+SZ*.18f+cam*.12f,.06f,ThreeSapWood,Surface.Mint),pit).Natural=true;}
            foreach(int e in new[]{-1,1}){var a=hook-y*1.2f+x*(.7f*e);var skin=f.Hub("Cherry skin",a);float k=e;ThreeMove(skin,t=>a+x*(k*1.1f*Math.Max(0,t-2.26f))-SZ*(4.2f*MathF.Pow(Math.Max(0,t-2.26f),1.8f)),t=>new Basis(cam,-k*5*Math.Max(0,t-2.26f)),t=>t<2.255f||t>3.02f?.001f:1);On(ThreeSpun(f,"Empty skin",a,y,[(.02f,-.4f),(.4f,-.34f),(.56f,0),(.5f,.1f),(.34f,-.2f),(.02f,-.28f)],14,ThreeSapRed,Surface.Mint),skin).Natural=true;}
            foreach(int foe in s.Foes){ThreeFlinch(c,foe,2.5f,.03f);}
            }
        return 1.2f;
    }

    // ── Glint · the flash bulb ───────────────────────────────────────────────
    float ThreeFlashBulb(Casting c)
    {
        c.Beats(.9f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=cam.Cross(x).Normalized();var road=ThreeRoad(c,m);bool blows=!s.Off&&!s.Miss;float bang=2.34f;
        var hold=HcCrown(c,c.Who.Id)+SZ*1.3f+W(K9Dir(c))*1.3f;var seat=HcChest(c,m)+cam*.55f;var lob=HcLob(hold,seat,1.2f);var fallTo=HcFoot(c,m)+road*1.7f+x*.8f+SZ*.3f;var drop=HcLob(seat,fallTo,.9f);var axis=(cam*.55f+y*.8f).Normalized();
        Vector3 Way(float t){if(t<1.6f)return lob(MathF.Pow(Math.Clamp((t-1.18f)/.42f,0,1),1.1f))+SZ*(2.6f*(1-Ease(t,.04f,.4f)));if(s.Miss)return drop(Ease(t,1.62f,2.0f))-SZ*(1.6f*Ease(t,2.4f,2.8f));if(s.Off)return seat+axis*(.6f*Ease(t,2.0f,2.2f))+(drop(Ease(t,2.22f,2.56f))-seat)-SZ*(1.6f*Ease(t,2.64f,3.02f));return seat;}
        // It screws itself in on arrival and unscrews when it is made safe.
        float Turn(float t)=>(t<1.6f?7*t:11.2f+6.3f*Ease(t,1.6f,1.86f))-(s.Off?9*Ease(t,1.96f,2.2f):0);
        var bulb=f.Hub("Flash bulb",hold);ThreeMove(bulb,Way,t=>new Basis(axis,Turn(t))*new Basis(x,s.Off?2.2f*Ease(t,2.22f,2.56f):s.Miss?2.2f*Ease(t,1.62f,2.0f):0),t=>blows&&t>bang?.001f:Ease(t,.02f,.2f));Piece P(Piece p){On(p,bulb).Natural=true;return p;}
        P(ThreeSpun(f,"Brass cap",hold-axis*.3f,axis,[(0,-.2f),(.16f,-.18f),(.2f,-.08f),(.34f,-.04f),(.3f,.02f),(.36f,.08f),(.32f,.14f),(.38f,.2f),(.34f,.26f),(.42f,.34f),(.46f,.44f),(0,.46f)],16,ThreeSapBrass,Surface.Mint));P(ThreeSpun(f,"Pearl collar",hold+axis*.12f,axis,[(.4f,0),(.52f,.04f),(.52f,.14f),(.4f,.18f)],16,ThreeSapTeal,Surface.Mint));
        for(int i=0;i<13;i++){float a=i*2.4f;var o=(x*MathF.Cos(a)+axis.Cross(x)*MathF.Sin(a));float h=.35f+.95f*((i*5)%13)/13f;P(f.Limb("Bright wool",hold+axis*h+o*(.42f*MathF.Sin(MathF.PI*Math.Clamp(h/1.5f,.1f,.95f))),hold+axis*(h+.28f)-o*.3f,.055f,new Color("fff2b0"),Surface.Mint));}
        ThreeTurn(f,"Bulb glass",26,18,t=>Way(t),t=>{var b=HcTurnTo(SZ,axis);return new Basis(axis,Turn(t))*(s.Off?new Basis(x,2.2f*Ease(t,2.22f,2.56f)):s.Miss?new Basis(x,2.2f*Ease(t,1.62f,2.0f)):Basis.Identity)*b;},(u,v,t)=>{float g=Ease(t,.02f,.2f)*(blows&&t>bang?0:1);float r=v<.2f?Mathf.Lerp(.36f,.46f,v/.2f):.46f+.4f*MathF.Sin((v-.2f)/.8f*MathF.PI*.5f)*1f;if(v>.55f)r=.84f*MathF.Sqrt(MathF.Max(0,1-MathF.Pow((v-.55f)/.45f,2)));return (r*g,(.16f+1.72f*v)*g);},ThreeMatter(new("cfeaff"),new("fff6cf"),Colors.White,.18f,.4f,new(3,4),new(0,.3f),.93f),.02f,3.06f,0,0);
        // A charge whitens the wool while it waits.
        var heart=f.Hub("Wool glow",hold);ThreeMove(heart,t=>Way(t)+axis*.95f,null,t=>s.Miss||t<1.7f||t>(blows?bang:2.0f)?.001f:(.35f+.65f*Ease(t,1.8f,bang))*(1+.2f*MathF.Sin(t*40)));On(f.Light("Glow",hold,2.2f,new Color("fff1a8"),Surface.Corona,.9f),heart);
        HcBurst(c,HcWorld(m),1.6f,3f,1);Slivers(f,seat,axis,1.7f,9,ThreeSapBrass,1.61f,.12f);
        if(s.Miss){ThreeShrug(f,c,m,1.84f,3.04f);return 1.2f;}
        if(blows){
            var o=seat+axis*.8f;for(int i=0;i<14;i++){float a=i*2.4f,z=.2f+.8f*((i*5)%14)/14f;var d=(x*MathF.Cos(a)+y*MathF.Sin(a)*.8f+cam*z*.6f).Normalized();int k=i;var bit=f.Hub("Bulb shard",o);ThreeMove(bit,t=>{float g=Math.Max(0,t-bang);return o+d*(.5f+3.2f*(1-MathF.Exp(-g*3)))-SZ*(12f*g*g);},t=>new Basis(d.Cross(SZ).Normalized(),13*(t-bang)+k),t=>t<bang||t>bang+.68f?.001f:1);On(ThreeSlab(f,"Glass shard",o,x,y,[new(-.24f,-.2f),new(.3f,-.1f),new(.04f,.36f)],.07f,i%3==0?ThreeSapBrass:new Color("dff4ff"),Surface.Mint,.02f),bit).Natural=true;}
            for(int i=0;i<9;i++){float a=i*MathF.Tau/9;var d=x*MathF.Cos(a)+y*MathF.Sin(a);int k=i;ThreeTube(f,"Flash ray",8,7,(u,t)=>o+d*((.35f+(2.3f+.7f*(k%2))*u)*Ease(t,bang,bang+.1f)),(u,t)=>.26f*(1-u)*(1-Ease(t,bang+.12f,bang+.4f))+.001f,ThreeMatter(ThreeSapBrass,new("fff2b0"),Colors.White,.95f,1,new(2,3),new(0,-3),.6f),bang,bang+.42f,0,0);}
            Brief(f.Light("Flash",o,4.6f,Colors.White,Surface.Corona,.95f),bang,.2f);HcBurst(c,HcWorld(m),bang,4f,2);ThreeFlinch(c,m,bang,.08f);
        }else{
            // The thread takes a piece of the breastplate with it, and only then does the blow land.
            var plate=f.Hub("Threaded plate",seat);ThreeMove(plate,t=>Way(t)-axis*.42f,t=>new Basis(axis,Turn(t)-7.3f)*new Basis(x,2.2f*Ease(t,2.22f,2.56f)),t=>t<2.03f?.001f:1);On(ThreeSlab(f,"Plate torn out",seat,x,axis.Cross(x),ThreeOval(1.35f,1.2f,7,.3f),.16f,new Color("8da0c4"),Surface.Mint,.05f),plate).Natural=true;for(int i=0;i<4;i++){float a=i*MathF.PI/2+.4f;On(f.Ovoid("Plate rivet",seat+(x*MathF.Cos(a)+axis.Cross(x)*MathF.Sin(a))*.46f+axis*.1f,axis,.15f,.13f,ThreeSapBrass,Surface.Mint),plate).Natural=true;}
            var hit=HcChest(c,m)+cam*.3f;var a0=HcCrown(c,c.Who.Id)+SZ*.3f;var arc=HcLob(a0,hit,.8f);var nut=f.Hub("Thrown nut",a0);ThreeMove(nut,t=>arc(Ease(t,2.24f,2.5f))-SZ*(3f*MathF.Pow(Ease(t,2.52f,2.9f),1.5f)),t=>new Basis(cam,-t*18),t=>t<2.23f?.001f:1);On(ThreeSpun(f,"Hex nut",a0-cam*.14f,cam,[(.2f,0),(.46f,0),(.5f,.06f),(.5f,.24f),(.46f,.3f),(.2f,.3f),(.2f,0)],6,ThreeSapBrass,Surface.Mint),nut).Natural=true;HcBurst(c,HcWorld(m),2.5f,3f,1);ThreeFlinch(c,m,2.5f,.07f);}
        return 1.2f;
    }

    // ── Charr · the jack in the box ──────────────────────────────────────────
    float ThreeJackBox(Casting c)
    {
        c.Beats(.92f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0],id=c.Who.Id;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();var road=ThreeRoad(c,m);bool blows=!s.Off&&!s.Miss;float bang=2.3f;
        var from=HcCrown(c,id)+SZ*1.0f+W(K9Dir(c))*1.2f;var seat=HcFoot(c,m)+road*1.75f+SZ*.72f;var lob=HcLob(from,seat,1.4f);
        // The box is lobbed shut. It lands on the foe's toes and its handle keeps turning by itself.
        Vector3 Way(float t)=>t<1.6f?lob(MathF.Pow(Math.Clamp((t-1.16f)/.44f,0,1),1.05f)):seat+SZ*(.16f*Crest(Math.Clamp((t-1.6f)/.16f,0,1)))+(s.Miss?(x*2.0f*Ease(t,1.66f,2.1f)):Vector3.Zero)-SZ*(2.6f*MathF.Pow(Ease(t,2.66f,3.06f),1.4f));
        float Yaw(float t)=>.5f+(t<1.6f?6.28f*Math.Clamp((t-1.16f)/.44f,0,1):0)+(s.Miss?2*Ease(t,1.66f,2.1f):0)+.05f*MathF.Sin(t*50)*Ease(t,1.9f,2.0f)*(1-Ease(t,2.2f,bang))*(s.Miss?0:1);
        float Lid(float t)=>blows?2.1f*Ease(t,bang-.05f,bang+.04f):0;var box=f.Hub("Jack's box",from);ThreeMove(box,Way,t=>new Basis(SZ,Yaw(t)),t=>Ease(t,.02f,.4f));Piece P(Piece p){On(p,box).Natural=true;return p;}
        P(ThreeSpun(f,"Box",from-SZ*.72f,SZ,[(0,0),(.98f,0),(1.02f,.08f),(.94f,.14f),(.94f,1.2f),(1.02f,1.26f),(1.0f,1.34f),(.8f,1.34f),(.76f,1.0f),(0,.96f)],4,ThreeSapDark,Surface.Mint));for(int i=0;i<4;i++){float a=i*MathF.PI/2+MathF.PI/4;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var side=SZ.Cross(o);P(ThreeSlab(f,"Diamond",from+o*.7f-SZ*.02f,side,SZ,[new(0,-.42f),new(.34f,0),new(0,.42f),new(-.34f,0)],.1f,i%2==0?ThreeSapRed:ThreeSapBrass,Surface.Mint,.03f));}
        var h=from+new Vector3(.7f,.7f,0)*1.0f;var crank=On(f.Hub("Box crank",from+new Vector3(.67f,.67f,0)),box);var ax=new Vector3(1,1,0).Normalized();crank.Animate=(p,t)=>p.Node.Basis=new Basis(ax,(s.Miss?-9*Math.Min(t,1.7f):s.Off?-9*Math.Min(t,2.0f):-9*t));var ch=from+new Vector3(.67f,.67f,0);On(f.Limb("Crank arm",ch,ch+ax*.24f,.14f,ThreeSapBrass,Surface.Mint),crank).Natural=true;On(f.Limb("Crank throw",ch+ax*.24f,ch+ax*.24f+SZ*.42f,.13f,ThreeSapBrass,Surface.Mint),crank).Natural=true;On(f.Ovoid("Crank knob",ch+ax*.4f+SZ*.42f,ax,.24f,.34f,ThreeSapRed,Surface.Mint),crank).Natural=true;
        // The lid is a thick studded square on a hinge at the back.
        var hinge=from+SZ*.64f-new Vector3(MathF.Cos(MathF.PI/4),MathF.Sin(MathF.PI/4),0)*0;var lid=On(f.Hub("Box lid",from+SZ*.64f),box);Vector3 back=new Vector3(-.68f,0,0)*1f;
        bool gives=s.Off;lid.Animate=(p,t)=>{var b=new Basis(SY,-Lid(t));p.Node.Position=SZ*.64f+(back-b*back);p.Node.Basis=b.Scaled(Vector3.One*(gives&&t>2.18f?.001f:1));};
        On(ThreeSpun(f,"Lid",from+SZ*.6f,SZ,[(0,0),(1.0f,0),(1.04f,.08f),(.96f,.18f),(.4f,.26f),(0,.28f)],4,ThreeSapRed,Surface.Mint),lid).Natural=true;for(int i=0;i<4;i++){float a=i*MathF.PI/2;On(f.Ovoid("Lid stud",from+SZ*.8f+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.68f,SZ,.2f,.18f,ThreeSapBrass,Surface.Mint),lid).Natural=true;}
        HcBurst(c,HcWorld(m),1.6f,3.6f,2);Slivers(f,HcFoot(c,m)+road*.8f+SZ*.5f,-road+SZ*.6f,1.8f,9,ThreeHex,1.61f,.12f);
        if(s.Miss){ThreeShrug(f,c,m,1.84f,3.04f);return 1.2f;}
        if(blows){
            // Out comes a grinning head on a spring. It bites on the foe, bursts, and half of it comes home as health.
            var mouth=seat+SZ*.7f;var chest=HcChest(c,m)+cam*.35f+SZ*.3f;Vector3 Head(float t){float u=1-MathF.Exp(-Math.Max(0,t-bang)*16);float back0=Ease(t,2.56f,2.76f);var p=mouth.Lerp(chest+road*.3f,u*(1-back0));return p+SZ*(1.0f*4*u*(1-u)*(1-back0)+.35f*MathF.Sin((t-bang)*40)*MathF.Exp(-Math.Max(0,t-bang-.08f)*9)*(1-back0));}
            ThreeTube(f,"Spring neck",70,7,(u,t)=>{var a=mouth+Way(t)-seat;var b=Head(t);var w=(b-a);var dn=w.LengthSquared()>1e-5f?w.Normalized():SZ;var p1=dn.Cross(x+SZ*.13f).Normalized();var p2=dn.Cross(p1);float a0=u*MathF.Tau*6;return a.Lerp(b,u)+(p1*MathF.Cos(a0)+p2*MathF.Sin(a0))*.3f;},(u,t)=>.075f,ThreeMatter(new("8b93b8"),ThreePale,Colors.White,1,.15f,new(3,30),Vector2.Zero,.8f),bang,2.8f,0,0);
            var head=f.Hub("Jack head",mouth);ThreeMove(head,Head,t=>new Basis(SZ,.0f)*new Basis(cam,.3f*MathF.Sin(t*30)*MathF.Exp(-Math.Max(0,t-bang)*5)),t=>t<bang||t>2.77f?.001f:1);Piece J(Piece p){On(p,head).Natural=true;return p;}
            var y=cam.Cross(x).Normalized();J(f.Ovoid("Jack face",mouth,y,1.25f,1.3f,new Color("b48be8"),Surface.Mint));foreach(float e in new[]{-1f,1f}){J(f.Ovoid("Jack eye",mouth+cam*.55f+x*(.26f*e)+y*.16f,cam,.3f,.2f,ThreeSapBrass,Surface.Mint));J(ThreeSpun(f,"Jester horn",mouth+y*.42f+x*(.28f*e),(x*e+y*.9f).Normalized(),[(0,-.1f),(.32f,0),(.24f,.4f),(.12f,.8f),(0,.95f)],10,e>0?ThreeSapRed:ThreeSapTeal,Surface.Mint));J(f.Ovoid("Horn bell",mouth+y*(.42f+.66f)+x*((.28f+.72f)*e),SZ,.28f,.28f,ThreeSapBrass,Surface.Mint));}
            J(ThreeSlab(f,"Jack grin",mouth+cam*.58f-y*.22f,x,y,[new(-.44f,.12f),new(-.2f,-.04f),new(.2f,-.04f),new(.44f,.12f),new(.24f,-.26f),new(-.24f,-.26f)],.14f,ThreeSapDark,Surface.Mint,.03f));for(int i=0;i<5;i++)J(ThreeSpun(f,"Jack tooth",mouth+cam*.66f+x*((i-2)*.13f)-y*.12f,-y,[(0,-.04f),(.06f,0),(0,.18f)],5,ThreePale,Surface.Mint));
            float bite=bang+.08f;HcBurst(c,HcWorld(m),bite,4.4f,2);ThreeFlinch(c,m,bite,.09f);
            for(int i=0;i<8;i++){float a=i*MathF.Tau/8;var d=x*MathF.Cos(a)+y*MathF.Sin(a);int k=i;ThreeTube(f,"Dark puff",10,9,(u,t)=>chest+d*((.3f+1.5f*u)*(1-MathF.Exp(-Math.Max(0,t-bite)*8)))+SZ*(.6f*u*Math.Max(0,t-bite)),(u,t)=>(.1f+.42f*MathF.Sin(MathF.PI*Math.Clamp(.1f+.85f*u,0,1)))*Ease(t,bite,bite+.06f)*(1-Ease(t,bite+.16f,bite+.44f))+.001f,ThreeMatter(ThreeSapDark,k%2==0?ThreeHex:ThreeSapHot,new("f6dcff"),.92f,.6f,new(3,5),new(0,-3),.72f),bite,bite+.46f,0,0);}
            var home=HcChest(c,id)+SZ*.3f;var arc=HcLob(chest,home,1.7f);for(int i=0;i<5;i++){float g=2.42f+.035f*i;var drop=f.Hub("Taken health",chest);ThreeMove(drop,t=>arc(Ease(t,g,g+.3f)),t=>new Basis(cam,t*8),t=>t<g||t>g+.31f?.001f:1);On(f.Ovoid("Health bead",chest,SZ,.3f,.36f,ThreeGood,Surface.Mint),drop).Natural=true;}
        }else{
            // Held shut, it gives up its lid. That flies back and hangs before the goblin as a shield.
            var a=seat+SZ*.8f;var hang=HcChest(c,id)+W(K9Dir(c))*1.15f+cam*.3f+SZ*.2f;var arc=HcLob(a,hang,1.6f);var shield=f.Hub("Lid shield",a);var stand=HcTurnTo(SZ,(cam*.7f+W(K9Dir(c))*.6f).Normalized());ThreeMove(shield,t=>arc(Ease(t,2.18f,2.56f))-SZ*(3.4f*MathF.Pow(Ease(t,2.8f,3.08f),1.4f)),t=>Basis.Identity.Slerp(stand.Orthonormalized(),Ease(t,2.18f,2.5f))*new Basis(SZ,8*(1-Ease(t,2.18f,2.56f))),t=>t<2.175f?.001f:1);
            On(ThreeSpun(f,"Lid face",a,SZ,[(0,0),(1.0f,0),(1.04f,.08f),(.96f,.18f),(.4f,.26f),(0,.28f)],4,ThreeSapRed,Surface.Mint),shield).Natural=true;for(int i=0;i<4;i++){float g=i*MathF.PI/2;On(f.Ovoid("Lid boss",a+SZ*.2f+new Vector3(MathF.Cos(g),MathF.Sin(g),0)*.68f,SZ,.2f,.18f,ThreeSapBrass,Surface.Mint),shield).Natural=true;}
            Brief(f.Light("Lid off",a+cam*.4f,1.9f,ThreeHex,Surface.Starburst,.9f),2.17f,.2f);}
        return 1.2f;
    }
}
