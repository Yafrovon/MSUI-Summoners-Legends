using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Wisp. A sparkler, a zoetrope and a gas lamp, then five things that go round an ally and wait for a control to come.
// What circles, how it circles and what it does when it is spent are different every time.
public partial class Valley
{
    static readonly Color ThreeWispGold=new("ffc84e"),ThreeWispBlue=new("5fb4ff"),ThreeWispMint=new("8cf0d0"),ThreeWispRose=new("ff8ab0"),ThreeWispInk=new("241f45"),ThreeWispBrass=new("d9973a"),ThreeWispCream=new("fff3d2"),ThreeWispViolet=new("8a62e0");

    static void ThreeCastsWisp(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Wisp:1:Mote"]=((v,c)=>v.ThreeSparkler(c),.05f,CastMode.Stand);
        t["catalog:Wisp:2:Spark Trail"]=((v,c)=>v.ThreeZoetrope(c),.03f,CastMode.Stand);
        t["catalog:Wisp:2:Glow"]=((v,c)=>v.ThreeGasLamp(c),.03f,CastMode.Stand);
        t["book:Flit"]=((v,c)=>v.ThreeFirePoi(c),.03f,CastMode.Stand);
        t["book:Dew"]=((v,c)=>v.ThreeSilkworm(c),.03f,CastMode.Stand);
        t["book:Twirl"]=((v,c)=>v.ThreeYoYo(c),.03f,CastMode.Stand);
        t["book:Gleam"]=((v,c)=>v.ThreeOrrery(c),.03f,CastMode.Stand);
        t["book:Wick"]=((v,c)=>v.ThreePaperCrane(c),.03f,CastMode.Stand);
    }
    // The packed body's four layers are meant to add light to what is behind them. Drawn as solid film one of them is a blue wall.
    public void ThreeKindle(int id)
    {
        foreach(var part in Figures[id].GetChild<Node3D>(0).FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>())
            for(int i=0;i<part.Mesh.GetSurfaceCount();i++)if(part.GetActiveMaterial(i) is BaseMaterial3D skin){var lit=(BaseMaterial3D)skin.Duplicate();lit.BlendMode=BaseMaterial3D.BlendModeEnum.Add;lit.Transparency=BaseMaterial3D.TransparencyEnum.Alpha;lit.ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded;part.SetSurfaceOverrideMaterial(i,lit);part.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;}
    }
    // It has no hands and no attack clip, so the light itself draws back and springs. Home again before the cast ends.
    void ThreeWispSpring(Sculpt f,Casting c,Vector3 toward,float draw,float go,float reach=.55f)
    {
        var body=Figures[c.Who.Id].GetChild<Node3D>(0);var home=body.Position;toward.Z=0;toward=toward.Normalized();var pose=f.Rig;
        f.Rig=(o,t)=>{pose?.Invoke(o,t);float back=Ease(t,draw,go-.06f)*(1-Ease(t,go-.06f,go));float jump=Ease(t,go-.06f,go+.04f)*(1-Ease(t,go+.1f,go+.5f));var d=toward*(reach*(jump-.55f*back))+SZ*(.45f*back+.12f*jump);body.Position=home+body.GetParent<Node3D>().GlobalBasis.Inverse()*new Vector3(d.X,d.Z,-d.Y);};
    }

    // ── Mote · the sparkler ──────────────────────────────────────────────────
    float ThreeSparkler(Casting c)
    {
        c.Beats(.36f,.5f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var chest=HcChest(c,m)+cam*.2f;var o=HcCrown(c,c.Who.Id)+SZ*.9f+x*.5f;var fly=(chest-o).Normalized();ThreeWispSpring(f,c,fly,.3f,.5f);
        // A twisted wire with a loop to hold and a long grey coat that is made to burn. The tip is at the hub.
        float gone=s.Miss?.86f:1.34f;Vector3 Tip(float t){if(t<.5f)return o+SZ*(.9f*Ease(t,.02f,.3f)-.2f)+fly*(-.4f*Crest(Math.Clamp((t-.34f)/.3f,0,1)));if(t<.72f)return (o+SZ*.7f).Lerp(chest,MathF.Pow((t-.5f)/.22f,1.3f));float g=MathF.Max(0,t-gone);return chest-fly*(s.Miss?1.2f*g:.2f*g)-SZ*(8f*g*g);}
        var hub=f.Hub("Sparkler",o);var turn=HcTurnTo(SZ,fly);Basis Held(float t)=>new Basis(cam,1.2f*(1-Ease(t,.04f,.44f)))*new Basis(cam,(s.Miss?7f:2.2f)*MathF.Max(0,t-gone))*new Basis(new Quaternion(Basis.Identity).Slerp(new Quaternion(turn),Ease(t,.32f,.5f)));ThreeMove(hub,Tip,Held,t=>Ease(t,.02f,.18f));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Bare wire",o,-SZ,[(0,0),(.05f,.02f),(.05f,2.2f),(0,2.22f)],8,new Color("b9c4e6"),Surface.Mint));On(ThreeTube(f,"Wire loop",20,7,(u,t)=>{float a=u*MathF.Tau;return o-SZ*2.42f+x*(.2f*MathF.Sin(a))+SZ*(.22f*MathF.Cos(a));},(u,t)=>.05f,ThreeCarvedSkin(new("4a5078"),new("b9c4e6"),Colors.White),0,1.9f,0,0),hub);
        for(int i=0;i<6;i++){int k=i;var bit=f.Hub("Coat bead",o);float burnt=.3f+.11f*k+(k>1?.3f:0);if(s.Miss&&k>1)burnt=9;var at=-SZ*(.14f+.24f*k);ThreeMove(bit,t=>Tip(t)+Held(t)*at,Held,t=>Ease(t,.02f,.18f)*(1-.999f*Ease(t,burnt,burnt+.08f)));On(ThreeSpun(f,"Grey coat",o,SZ,[(0,-.15f),(.12f,-.13f),(.14f,0),(.12f,.13f),(0,.15f)],10,k%2==0?new Color("6a6f92"):new Color("8d86b8"),Surface.Mint),bit).Natural=true;}
        // The burning point eats its way back along the coat and throws crooked sparks the whole time.
        float Point(float t)=>.24f*MathF.Min(6,Ease(t,.28f,.52f)*2+4*Ease(t,.82f,1.34f)*(s.Miss?0:1));Vector3 Fire(float t)=>Tip(t)-Held(t)*SZ*Point(t);float Lit(float t)=>Ease(t,.24f,.32f)*(1-Ease(t,s.Miss?.76f:1.32f,s.Miss?.84f:1.42f));
        for(int i=0;i<16;i++){int k=i;var d=new Vector3(MathF.Cos(k*2.4f)*MathF.Sqrt(1-MathF.Pow(1-2*(k+.5f)/16,2)),MathF.Sin(k*2.4f)*MathF.Sqrt(1-MathF.Pow(1-2*(k+.5f)/16,2)),1-2*(k+.5f)/16);var n=d.Cross(cam+SZ*.1f).Normalized();ThreeTube(f,"Crooked spark",7,5,(u,t)=>{float q=(t*6.5f+k*.37f)%1f;float r=.12f+(.85f+.35f*(k%3))*q;float a=MathF.Max(.05f,r-.5f*q);float w=Mathf.Lerp(a,r,u);return Fire(t)+d*w+n*(.09f*(((int)(u*6))%2==0?1:-1))-SZ*(.35f*w*w*q);},(u,t)=>{float q=(t*6.5f+k*.37f)%1f;return .035f*(1-.6f*u)*(1-q*q)*Lit(t)+.0008f;},ThreeMatter(new("ff8a2a"),new("ffe08a"),Colors.White,1,1.6f,new(1,2),Vector2.Zero,.4f),.24f,1.44f,0,0);}
        ThreePuff(f,"White point",Fire,t=>(.19f+.03f*MathF.Sin(t*70))*Lit(t)+.001f,1,ThreeMatter(new("ffb04a"),new("fff0b8"),Colors.White,1,1.8f,new(3,3),new(0,-3),.4f),.24f,1.44f);
        HcBurst(c,HcWorld(m),.72f,2.8f,1);
        // The hot slag runs down and closes round both feet as a glowing twist.
        if(!s.Miss){var foot=HcFoot(c,m);for(int i=0;i<2;i++){int k=i;ThreeTube(f,"Written ring",60,7,(u,t)=>{float a=u*MathF.Tau+k*MathF.PI+t*1.2f;float r=.82f+.12f*MathF.Sin(a*3+k*MathF.PI);return foot+x*(r*MathF.Cos(a))+x.Cross(SZ)*(r*MathF.Sin(a))+SZ*(.18f+.12f*MathF.Cos(a*3+k*MathF.PI)+1.3f*(1-Ease(t,.86f,1.06f))-.5f*Ease(t,1.62f,1.84f));},(u,t)=>.07f*Ease(t,.86f,1.0f)+.001f,ThreeMatter(new("ff8a2a"),k==0?ThreeWispGold:ThreeWispBlue,Colors.White,1,.9f,new(1,20),new(0,-3),.7f),.86f,1.86f,0,0);}}else ThreeShrug(f,c,m,.98f,1.84f);
        return .5f;
    }

    // ── Spark Trail · the zoetrope ───────────────────────────────────────────
    float ThreeZoetrope(Casting c)
    {
        c.Beats(.5f,.82f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var x=SZ.Cross(flat).Normalized();var foot=mid-flat*2.6f+x*.2f;ThreeWispSpring(f,c,foot-HcFoot(c,c.Who.Id),.55f,.9f);
        Vector3 Sunk(float t)=>-SZ*(3.6f*(1-Ease(t,.02f,.42f))+3.8f*MathF.Pow(Ease(t,1.88f,2.38f),1.4f));var hub=f.Hub("Zoetrope stand",foot);ThreeMove(hub,t=>foot+Sunk(t));void P(Piece p)=>On(p,hub).Natural=true;
        P(ThreeSpun(f,"Turned foot",foot,SZ,[(0,0),(.82f,0),(.86f,.14f),(.4f,.3f),(.2f,.5f),(.3f,.72f),(.2f,.9f),(.34f,1.08f),(0,1.1f)],20,ThreeWispInk,Surface.Mint));P(ThreeSpun(f,"Foot band",foot+SZ*.7f,SZ,[(.28f,-.05f),(.37f,0),(.28f,.05f)],16,ThreeWispBrass,Surface.Mint));
        float Spin(float t)=>MathF.Max(0,t-.4f)*2f+9f*MathF.Pow(Ease(t,.5f,1.05f),2)+MathF.Max(0,t-1.05f)*11f*(1-.45f*Ease(t,1.6f,2.3f));var seat=foot+SZ*1.12f;var drum=f.Hub("Zoetrope drum",seat);ThreeMove(drum,t=>seat+Sunk(t),t=>new Basis(SZ,Spin(t)));void D(Piece p)=>On(p,drum).Natural=true;
        D(ThreeSpun(f,"Drum floor",seat,SZ,[(0,0),(1.3f,0),(1.38f,.08f),(1.38f,.22f),(1.28f,.22f),(1.24f,.1f),(0,.1f)],36,ThreeWispBrass,Surface.Mint));D(ThreeSpun(f,"Drum rim",seat+SZ*1.16f,SZ,[(1.26f,-.06f),(1.38f,-.06f),(1.38f,.07f),(1.26f,.07f),(1.26f,-.06f)],36,ThreeWispBrass,Surface.Mint));
        // Twelve staves with twelve slits between them. The pictures sit inside, below the slits.
        for(int i=0;i<12;i++){float a=i*MathF.Tau/12;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var w=SZ.Cross(r);D(ThreeSlab(f,"Drum stave",seat+SZ*.66f+r*1.31f,w,SZ,[new(-.24f,-.48f),new(.24f,-.48f),new(.24f,.46f),new(-.24f,.46f)],.09f,i%2==0?ThreeWispViolet:new Color("5a4ab8"),Surface.Mint,.02f));if(i%2==0)D(ThreeSlab(f,"Stave star",seat+SZ*.66f+r*1.38f,w,SZ,[new(0,.17f),new(.06f,.05f),new(.17f,0),new(.06f,-.05f),new(0,-.17f),new(-.06f,-.05f),new(-.17f,0),new(-.06f,.05f)],.05f,ThreeWispGold,Surface.Mint,.01f));}
        D(ThreeSpun(f,"Picture strip",seat+SZ*.12f,SZ,[(1.16f,0),(1.2f,0),(1.2f,.5f),(1.16f,.5f),(1.16f,0)],36,ThreeWispCream,Surface.Mint));P(f.Ovoid("Lamp inside",seat+SZ*.5f,SZ,.5f,.6f,ThreeWispGold,Surface.Mint));
        // Three runners from the strip jump the rim while it spins and carry the pace out: a hare, a fox and a colt.
        Vector2[][] shapes=[[new(-.5f,-.05f),new(-.62f,.12f),new(-.4f,.16f),new(-.05f,.28f),new(.28f,.22f),new(.1f,.62f),new(.24f,.6f),new(.44f,.28f),new(.62f,.12f),new(.44f,.02f),new(.66f,-.28f),new(.5f,-.3f),new(.2f,-.08f),new(-.2f,-.1f),new(-.62f,-.34f),new(-.7f,-.24f)],[new(-.95f,.3f),new(-.6f,.28f),new(-.4f,.16f),new(.2f,.16f),new(.34f,.42f),new(.46f,.24f),new(.78f,.06f),new(.46f,.02f),new(.62f,-.3f),new(.48f,-.32f),new(.2f,-.06f),new(-.28f,-.06f),new(-.62f,-.34f),new(-.72f,-.24f),new(-.5f,.02f),new(-.78f,.06f)],[new(-.78f,.16f),new(-.55f,.24f),new(.12f,.2f),new(.34f,.6f),new(.46f,.62f),new(.78f,.36f),new(.7f,.26f),new(.5f,.34f),new(.42f,0),new(.72f,-.42f),new(.6f,-.46f),new(.24f,-.1f),new(-.3f,-.08f),new(-.62f,-.46f),new(-.74f,-.38f),new(-.52f,-.02f),new(-.9f,-.1f)]];Color[] inks=[ThreeWispMint,new("ff9a4a"),ThreeWispBlue];
        for(int i=0;i<order.Length;i++){int m=order[i],k=i;var from=seat+SZ*1.0f;var to=HcFoot(c,m)+flat*.95f+SZ*.45f;float go=.78f+.08f*i,land=1.05f+.08f*i;var way=(to-from).Dot(x)>=0?x:-x;Vector3 Way(float t){float q=Ease(t,go,land);var p=from.Lerp(to,q)+SZ*(1.5f*4*q*(1-q));float r=MathF.Max(0,t-land);return p+way*(3.0f*r*r*0)+SZ*(.32f*MathF.Abs(MathF.Sin(r*9))*(1-Ease(t,1.7f,1.9f))-1.7f*MathF.Pow(Ease(t,1.92f,2.3f),1.4f));}
            var run=f.Hub("Picture runner",from);ThreeMove(run,Way,t=>new Basis(cam,(way.Dot(x)>0?-1:1)*(.5f*(Ease(t,go,land)-.5f)*(1-Ease(t,land,land+.1f)))+.12f*MathF.Sin(t*18)),t=>Ease(t,go-.05f,go+.08f)*(i==1?.95f:.9f));On(ThreeSlab(f,"Runner",from,way,SZ,shapes[k%3],.16f,inks[k%3],Surface.Mint,.04f),run).Natural=true;On(f.Ovoid("Runner eye",from+way*.42f+SZ*.24f+cam*.1f,cam,.1f,.08f,ThreeWispInk,Surface.Mint),run).Natural=true;HcWake(f,"Runner trail",u=>from.Lerp(to,u)+SZ*(1.5f*4*u*(1-u)),go,land-go,12,.3f,ThreeWispGold,inks[k%3]);
            Brief(f.Floor("Pace lands",HcFoot(c,m)+SZ*.06f,2.4f,inks[k%3],Surface.Wave,.9f),land,.34f,.24f);}
        return .82f;
    }

    // ── Glow · the gas lamp ──────────────────────────────────────────────────
    float ThreeGasLamp(Casting c)
    {
        c.Beats(.5f,.82f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var x=SZ.Cross(flat).Normalized();if(HcFoot(c,order[0]).Dot(x)>HcFoot(c,order[^1]).Dot(x))order=order.Reverse().ToArray();var foot=mid-flat*2.1f;ThreeWispSpring(f,c,foot-HcFoot(c,c.Who.Id),.3f,.6f,.4f);
        Vector3 Sunk(float t)=>-SZ*(5.4f*(1-Ease(t,.02f,.44f))+5.6f*MathF.Pow(Ease(t,1.86f,2.38f),1.4f));var hub=f.Hub("Gas lamp",foot);ThreeMove(hub,t=>foot+Sunk(t));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        var iron=new Color("2f5a5c");P(ThreeSpun(f,"Lamp post",foot,SZ,[(0,0),(.56f,0),(.58f,.16f),(.36f,.3f),(.3f,.62f),(.4f,.72f),(.2f,.86f),(.15f,1.7f),(.24f,1.78f),(.24f,1.9f),(.13f,1.98f),(.11f,2.9f),(.22f,3.0f),(0,3.05f)],12,iron,Surface.Mint));foreach(float z in new[]{.68f,1.84f,2.98f})P(ThreeSpun(f,"Lamp collar",foot+SZ*z,SZ,[(.2f,-.06f),(z<1?.44f:.29f,0),(.2f,.06f)],14,ThreeWispBrass,Surface.Mint));
        for(int i=0;i<order.Length;i++){int m=order[i],k=i;float e=i-1;var root=foot+SZ*(i==1?3.0f:2.55f);var hook=i==1?root+SZ*.55f:foot+x*(1.45f*e)+SZ*3.1f;Vector3 Arm(float u)=>i==1||k==1?root.Lerp(hook,u):root+x*(1.45f*e*u)+SZ*(.95f*MathF.Sin(u*2.4f)*.9f*(1-.2f*u))+x*(.18f*e*MathF.Sin(u*MathF.PI));var end=Arm(1);if(k!=1){On(ThreeTube(f,"Curled arm",22,8,(u,t)=>Arm(u),(u,t)=>.09f-.03f*u,ThreeCarvedSkin(iron.Darkened(.4f),iron,ThreeWispMint),0,2.5f,0,0),hub);On(ThreeTube(f,"Arm scroll",20,7,(u,t)=>{float a=u*5.2f;float r=.3f*(1-.7f*u);return root+x*(e*(.42f+r*MathF.Cos(a)))+SZ*(.12f+r*MathF.Sin(a));},(u,t)=>.05f,ThreeCarvedSkin(ThreeWispBrass.Darkened(.4f),ThreeWispBrass,ThreeWispCream),0,2.5f,0,0),hub);}
            // Tulip glass, open upward, with a petal edge. The flame inside lights as the glow is handed on.
            float lit=.7f+.13f*i,give=1.05f+.13f*i;var glass=end+SZ*.1f;P(ThreeSpun(f,"Lamp cup",end,SZ,[(0,-.08f),(.2f,-.06f),(.26f,.06f),(.16f,.12f),(0,.12f)],14,ThreeWispBrass,Surface.Mint));for(int j=0;j<6;j++){float a=j*MathF.Tau/6;var r=x*MathF.Cos(a)+flat*MathF.Sin(a);P(ThreeSlab(f,"Glass petal",glass+r*.24f+SZ*.3f,SZ.Cross(r).Normalized(),(SZ+r*.38f).Normalized(),[new(-.12f,-.28f),new(.12f,-.28f),new(.24f,.12f),new(.1f,.36f),new(0,.44f),new(-.1f,.36f),new(-.24f,.12f)],.05f,k==0?new Color("ffd9a0"):k==1?new Color("ffe9b8"):new Color("ffc7b0"),Surface.Mint,.015f,.3f));}
            ThreePuff(f,"Lamp flame",t=>glass+Sunk(t)+SZ*(.42f+.04f*MathF.Sin(t*13+k)),t=>(.2f+.02f*MathF.Sin(t*31+k))*Ease(t,lit,lit+.08f)*(1-Ease(t,1.8f,1.98f))+.001f,k,ThreeMatter(new("ff9a2a"),new("ffe28a"),Colors.White,1,1.3f,new(3,3),new(0,-2),.5f),lit,2.0f);
            if(k<order.Length-1){var next=foot+(k==0?SZ*3.6f:x*1.45f+SZ*3.1f);}
            // The light spills over the lip as one long drop and fills the ally from the feet up.
            var to=HcFoot(c,m)+SZ*.25f;ThreeTube(f,"Spilled glow",22,10,(u,t)=>{float h=Ease(t,give-.16f,give),l=Ease(t,give,give+.2f);float q=Mathf.Lerp(l,h,u);var a=glass+SZ*.6f;return a.Lerp(to,q)+flat*(.8f*4*q*(1-q))+SZ*(.7f*4*q*(1-q));},(u,t)=>.03f+.2f*MathF.Pow(u,1.5f)*MathF.Sin(MathF.PI*Math.Clamp(u,.02f,.96f)),ThreeMatter(new("ff9a2a"),new("ffe28a"),Colors.White,.96f,1.1f,new(3,6),new(0,-4),.62f),give-.16f,give+.22f,0,0);
            // The spilled light catches as a low ring of gas flame round the ally's feet: blue at the root, gold at the tip, no two alike.
            for(int j=0;j<9;j++){int q=j;float a=j*MathF.Tau/9+k*.3f,born=give+.012f*j,tall=.62f+.34f*MathF.Abs(MathF.Sin(j*1.9f+k));var jet=HcFoot(c,m)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(1.0f+.05f*MathF.Sin(j*2.7f))+SZ*.03f;
                float Up(float t)=>Ease(t,born,born+.14f)*(1-MathF.Pow(Ease(t,give+.42f,give+.72f),1.4f));
                ThreeTurn(f,"Gas flame foot",12,9,_=>jet,_=>Basis.Identity,(u,v,t)=>{float g=Up(t);return ((.15f*MathF.Sin(MathF.PI*(.12f+.88f*v)))*g+.001f,.34f*v*g);},ThreeMatter(new("1c4cd0"),new("4ab8ff"),new("d8f6ff"),.95f,1.1f,new(3,3),new(0,-3),.7f),born,give+.74f,0,0);
                ThreeLoft(f,"Gas flame tip",12,14,(u,v,t)=>{float g=Up(t),b=u*MathF.Tau;float w=.17f*MathF.Pow(MathF.Max(0,MathF.Sin(MathF.PI*(.2f+.8f*v))),.8f)*(1-.35f*v)*g+.001f;var lean=new Vector3(MathF.Sin(t*13+q*2+v*3),MathF.Cos(t*11+q+v*3),0)*(.13f*v*v*g);return jet+lean+new Vector3(MathF.Cos(b)*w,MathF.Sin(b)*w,(.16f+tall*v*(1+.14f*MathF.Sin(t*19+q*3)))*g);},ThreeMatter(new("ff8a1c"),new("ffd86a"),Colors.White,.98f,1.15f,new(3,4),new(0,-4),.68f),born,give+.74f,0,0);}
            }
        // The glow is handed along the arms, left to right.
        HcWake(f,"Glow handed on",u=>{float q=u*2;var a=foot-x*1.45f+SZ*3.6f;var b=foot+SZ*4.0f;var d=foot+x*1.45f+SZ*3.6f;return q<1?a.Lerp(b,q)+SZ*(.5f*4*q*(1-q)):b.Lerp(d,q-1)+SZ*(.5f*4*(q-1)*(2-q));},.72f,.28f,16,.34f,ThreeWispGold,ThreeWispCream);
        return .82f;
    }

    // One control on the way, always the first of the turn, meets whatever is going round.
    Vector3 ThreeOrbitHeart(Casting c,int m)=>HcFoot(c,m)+SZ*1.25f;

    // ── Flit · the fire poi ──────────────────────────────────────────────────
    float ThreeFirePoi(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0],foe=s.Foes[0];bool fed=!s.Off;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=SZ.Cross(x).Normalized();var own=HcCrown(c,c.Who.Id)+SZ*.2f;var heart=ThreeOrbitHeart(c,m);var chest=HcChest(c,foe)+cam*.2f;ThreeWispSpring(f,c,heart-own,1.0f,1.28f,.4f);
        // One hand loop, one chain, one ball of fire. It swings flat: first round the Wisp, then round the ally.
        Vector3 Hold(float t)=>(own+SZ*(1.5f-1.2f*(1-Ease(t,.02f,.3f)))).Lerp(heart+SZ*1.6f,Ease(t,1.24f,1.6f))+SZ*(.9f*4*Ease(t,1.24f,1.6f)*(1-Ease(t,1.24f,1.6f)))-SZ*(fed?5f*MathF.Pow(MathF.Max(0,t-2.36f),2):4.4f*MathF.Pow(Ease(t,2.66f,3.02f),1.5f));
        float A(float t)=>-1.4f+t*4.2f+3.5f*Ease(t,.3f,1.2f)+7.5f*Math.Max(0,t-1.6f)+(fed?0:-3.2f*Math.Max(0,t-2.5f));float R(float t)=>(.3f+1.15f*Ease(t,.12f,.5f))*(1+.1f*Ease(t,1.6f,1.8f))*(fed?1:1-.6f*Ease(t,2.6f,2.95f));
        float let=2.3f;Vector3 Round(float t)=>Hold(t)+(x*MathF.Cos(A(t))+y*MathF.Sin(A(t)))*R(t)-SZ*(1.0f+.25f*MathF.Sin(A(t)*.5f));Vector3 Ball(float t){if(!fed||t<let)return Round(t);var a=Round(let);if(t<2.5f){float q=MathF.Pow((t-let)/.2f,1.2f);return a.Lerp(chest,q)+SZ*(.9f*4*q*(1-q));}float g=t-2.5f;return chest-(chest-a).Normalized()*(1.5f*g)-SZ*(9f*g*g-1.2f*g);}
        var ball=f.Hub("Poi head",own);ThreeMove(ball,Ball,t=>new Basis(SZ,A(t))*new Basis(x,t*5),t=>Ease(t,.05f,.24f));void P(Piece p)=>On(p,ball).Natural=true;for(int i=0;i<4;i++){float a=i*MathF.PI/4;P(ThreeSpun(f,"Fire cage",own,x*MathF.Cos(a)+y*MathF.Sin(a),[(.38f,-.045f),(.45f,0),(.38f,.045f),(.35f,0),(.38f,-.045f)],22,i%2==0?ThreeWispInk:ThreeWispBrass,Surface.Mint));}P(f.Ovoid("Coal",own,SZ,.56f,.56f,new Color("ff7a1c"),Surface.Mint));
        for(int i=0;i<9;i++){int k=i;ThreePuff(f,"Poi flame",t=>{float loose=fed?Ease(t,let-.02f,let+.06f):0;float late=Mathf.Lerp(.028f,.0065f,loose)*k;return Ball(MathF.Max(0,t-late))+SZ*(.09f*k*(1-.6f*loose)*(.4f+.6f*MathF.Abs(MathF.Sin(t*9+k))));},t=>(.42f-.036f*k)*Ease(t,.18f,.4f)*(1-Ease(t,fed?2.62f:2.66f,fed?2.86f:2.96f))+.001f,k*1.3f,ThreeFlare(k),.18f,3.0f);}
        ThreeTube(f,"Poi chain",30,7,(u,t)=>{var a=Hold(t);var b=!fed||t<let?Ball(t)+SZ*.35f:a+(x*MathF.Cos(A(let))+y*MathF.Sin(A(let)))*(1.2f*(1-Ease(t,let,let+.25f)))-SZ*1.2f;return a.Lerp(b,u)-SZ*(.12f*4*u*(1-u));},(u,t)=>(.035f+.04f*MathF.Abs(MathF.Sin(u*MathF.PI*8)))*Ease(t,.05f,.24f),ThreeCarvedSkin(ThreeWispBrass.Darkened(.5f),ThreeWispBrass,ThreeWispCream),0,3.06f,0,0);
        var loop=f.Hub("Hand loop",own);ThreeMove(loop,Hold,t=>new Basis(SZ,A(t)),t=>Ease(t,.05f,.24f));On(ThreeSpun(f,"Loop ring",own,cam,[(.17f,-.05f),(.27f,-.03f),(.27f,.03f),(.17f,.05f),(.17f,-.05f)],18,ThreeWispRose,Surface.Mint),loop).Natural=true;
        Brief(f.Floor("Orbit drawn",HcFoot(c,m)+SZ*.06f,3.2f,ThreeWispGold,Surface.Wave,.85f),1.6f,.45f,.3f);
        if(fed){ThreeCurseSent(f,c,"stun",foe,Round,1.94f,2.22f);Slivers(f,Round(2.24f),SZ+x*.3f,1.8f,10,ThreeWispGold,2.23f,.11f);HcBurst(c,HcWorld(foe),2.5f,4.2f,2);ThreeFlinch(c,foe,2.5f,.1f);for(int i=0;i<8;i++){int k=i;float a=k*2.4f;var d=(x*MathF.Cos(a)+cam*(.3f*MathF.Sin(a))+SZ*(.7f+.25f*(k%3))).Normalized();ThreePuff(f,"Fire scatter",t=>{float g=MathF.Max(0,t-2.5f);return chest+d*(1.5f*(1-MathF.Exp(-g*5)))-SZ*(2.4f*g*g);},t=>{float g=MathF.Max(0,t-2.5f);return (.26f+.05f*(k%3))*(1-MathF.Exp(-g*22))*(1-MathF.Pow(Ease(t,2.66f,2.98f),2))+.001f;},k+3,ThreeFlare(k+1),2.5f,3.0f);}}
        return 1.2f;
    }

    // ── Dew · the silkworm ───────────────────────────────────────────────────
    float ThreeSilkworm(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        // Improved films the unused orbit: nothing comes, and a shorter weave is still spun at the end.
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];bool fed=!s.Off&&!s.Improved,late=s.Improved;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=SZ.Cross(x).Normalized();var foot=HcFoot(c,m);var own=HcCrown(c,c.Who.Id)+SZ*.7f;ThreeWispSpring(f,c,foot-own,1.0f,1.28f,.4f);
        float A(float t)=>.4f-t*2.6f;float spin=fed?2.26f:2.34f;Vector3 Ring(float a,float z)=>foot+(x*MathF.Cos(a)+y*MathF.Sin(a))*1.18f+SZ*z;
        // It walks on nothing: every joint follows the one before it along the same path.
        Vector3 Path(float t){if(t<1.24f){float a=-t*3.4f+1.2f;return own+(x*MathF.Cos(a)*1.05f+y*MathF.Sin(a)*.8f)+SZ*(.5f*t+.14f*MathF.Sin(t*14)-2.6f*(1-Ease(t,.02f,.34f)));}var from=own+(x*MathF.Cos(-1.24f*3.4f+1.2f)*1.05f+y*MathF.Sin(-1.24f*3.4f+1.2f)*.8f)+SZ*(.62f+.14f*MathF.Sin(1.24f*14));float q=Ease(t,1.24f,1.6f);var on=Ring(A(t)*(fed||late?1+0:1)-(fed||late?5.5f*Ease(t,spin,spin+.3f):0),1.55f+.1f*MathF.Sin(t*12));return from.Lerp(on,q)+SZ*(1.0f*4*q*(1-q));}
        Color[] coat=[new("4aa8ff"),new("bff0ff")];for(int i=0;i<8;i++){int k=i;float lag=.055f*i;float r=i==0?.36f:.33f-.018f*i;var joint=f.Hub("Silkworm joint",own);Vector3 At(float t)=>Path(MathF.Max(0,t-lag))-SZ*(2.7f*MathF.Pow(Ease(t-lag*.35f,2.6f,2.9f),1.3f));ThreeMove(joint,t=>At(t)+SZ*(.05f*MathF.Sin(t*16-k*.9f)),t=>{var d=(At(t+.02f)-At(t-.02f));return d.LengthSquared()<.000001f?Basis.Identity:HcTurnTo(x,d.Normalized());},t=>Ease(t,.02f+.02f*k,.2f+.02f*k));void J(Piece p)=>On(p,joint).Natural=true;
            J(f.Ovoid("Worm joint",own,x,r*1.9f,r*1.5f,coat[k%2],Surface.Mint));for(int e=-1;e<=1;e+=2)J(f.Limb("Worm foot",own-SZ*(r*.6f)+y*(.12f*e),own-SZ*(r*1.15f)+y*(.18f*e),.1f,ThreeWispRose,Surface.Mint));if(k%2==1)J(f.Ovoid("Back light",own+SZ*(r*.85f),SZ,.17f,.13f,ThreeWispGold,Surface.Mint));
            if(k==0)for(int e=-1;e<=1;e+=2){J(f.Ovoid("Worm eye",own+x*.26f+y*(.18f*e)+SZ*.12f,x,.16f,.14f,ThreeWispInk,Surface.Mint));J(f.Limb("Worm horn",own+y*(.12f*e)+SZ*.26f,own+y*(.26f*e)+SZ*.56f+x*.06f,.07f,ThreeWispRose,Surface.Mint));J(f.Ovoid("Horn bead",own+y*(.27f*e)+SZ*.6f+x*.06f,SZ,.14f,.14f,ThreeWispGold,Surface.Mint));}}
        // The thread it leaves on its first walk round, thin and loose.
        ThreeTube(f,"Loose silk",60,6,(u,t)=>{float e=MathF.Min(t-.42f,2.6f);return Path(MathF.Max(1.3f,Mathf.Lerp(MathF.Max(1.3f,t-1.0f),MathF.Max(1.31f,e),u)))-SZ*(.28f+(fed||late?0:2f*MathF.Pow(Ease(t,2.6f,2.98f),1.4f)));},(u,t)=>.035f*Ease(t,1.72f,1.8f)*MathF.Sin(MathF.PI*Math.Clamp(u,.03f,.97f))*(1-Ease(t,2.5f,2.7f)*(fed||late?1:0))+.001f,ThreeMatter(ThreeWispBlue,new("dff6ff"),Colors.White,1,.6f,new(1,10),new(0,-2),.7f),1.7f,3.0f,0,0);
        Brief(f.Floor("Orbit drawn",foot+SZ*.06f,3.0f,ThreeWispBlue,Surface.Wave,.85f),1.6f,.45f,.3f);
        if(fed||late){float high=fed?1.5f:.85f;int n=fed?6:4;
            // Woven from the feet up in two slants, open enough to see who is inside.
            for(int side=0;side<2;side++)for(int i=0;i<n;i++){int k=i,q0=side;float sgn=side==0?1:-1;ThreeTube(f,"Woven silk",34,7,(u,t)=>{float h=Ease(t,spin+.02f*k,spin+.3f+.02f*k);float v=u*h;float a=k*MathF.Tau/n+sgn*v*2.3f+q0*.3f;float r=.82f+.2f*MathF.Sin(MathF.PI*(.15f+.75f*v))+.03f*sgn;return foot+(x*MathF.Cos(a)+y*MathF.Sin(a))*r+SZ*(.06f+high*v-(high+.3f)*MathF.Pow(Ease(t,2.76f,2.98f),1.5f));},(u,t)=>.058f*Ease(t,spin,spin+.08f)+.001f,ThreeMatter(new("3a84e0"),k%2==0?new("d8f4ff"):new("9ad8ff"),Colors.White,1,.55f,new(2,12),new(0,-1.5f),.74f),spin,3.05f,0,0);}
            if(fed){ThreeCurseSent(f,c,"freeze",s.Foes[0],Path,1.94f,2.2f);Slivers(f,Path(2.22f),SX+SZ*.5f,1.5f,9,ThreeWispBlue,2.21f,.1f);}}
        return 1.2f;
    }

    // ── Twirl · the yo-yo ────────────────────────────────────────────────────
    float ThreeYoYo(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];bool fed=!s.Off;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var up=cam.Cross(x).Normalized();var own=HcCrown(c,c.Who.Id)+SZ*1.9f+x*.3f;var pin=HcCrown(c,m)+SZ*.55f+cam*.7f;ThreeWispSpring(f,c,pin-own,1.0f,1.28f,.4f);
        // Down and up twice on its string beside the Wisp, then round the world in front of the ally.
        Vector3 Top(float t)=>own.Lerp(pin,Ease(t,1.24f,1.56f))+SZ*(1.0f*4*Ease(t,1.24f,1.56f)*(1-Ease(t,1.24f,1.56f))+2.4f*(1-Ease(t,.02f,.3f))-5f*MathF.Pow(Ease(t,2.66f,3.03f),1.5f))+cam*(.5f*Ease(t,2.6f,2.76f));
        float Len(float t){if(t<1.24f)return .3f+1.15f*MathF.Abs(MathF.Sin(MathF.Max(0,t-.26f)*6.4f));return Mathf.Lerp(.3f,1.6f,Ease(t,1.3f,1.6f))*(1-.8f*Ease(t,2.52f,2.7f));}
        float Ang(float t){float first=MathF.Tau*Ease(t,1.5f,1.98f);float second=fed?MathF.Tau*2*Ease(t,2.06f,2.6f):0;return -first-second+(fed?0:.45f*MathF.Sin((t-1.98f)*7)*Ease(t,1.98f,2.1f)*(1-Ease(t,2.5f,2.66f)));}
        Vector3 Disc(float t)=>Top(t)+(-up*MathF.Cos(Ang(t))+x*MathF.Sin(Ang(t)))*Len(t);var hub=f.Hub("Yo-yo",own);ThreeMove(hub,Disc,t=>new Basis(up,.42f)*new Basis(cam,-t*26),t=>Ease(t,.03f,.22f));void P(Piece p)=>On(p,hub).Natural=true;
        foreach(float e in new[]{-1f,1f}){P(ThreeSpun(f,"Yo-yo cheek",own+cam*(.09f*e),cam*e,[(.12f,-.03f),(.5f,.02f),(.6f,.1f),(.58f,.2f),(.4f,.32f),(0,.36f)],30,e>0?ThreeWispMint:ThreeWispRose,Surface.Mint));P(ThreeSpun(f,"Yo-yo ring",own+cam*(.27f*e),cam*e,[(.42f,-.02f),(.5f,0),(.44f,.08f),(.36f,.06f)],26,ThreeWispGold,Surface.Mint));for(int i=0;i<5;i++){float a=i*MathF.Tau/5;var r=x*MathF.Cos(a)+up*MathF.Sin(a);P(ThreeSlab(f,"Whirl leaf",own+cam*(.42f*e)+r*.17f,cam.Cross(r)*e,r,[new(-.05f,-.1f),new(.08f,-.06f),new(.12f,.08f),new(.02f,.2f),new(-.04f,.06f)],.06f,i%2==0?ThreeWispInk:ThreeWispCream,Surface.Mint,.02f));}}
        ThreeTube(f,"Yo-yo string",24,6,(u,t)=>Top(t).Lerp(Disc(t),u)+x*(.05f*MathF.Sin(u*9+t*30)*MathF.Sin(u*MathF.PI)),(u,t)=>.04f*Ease(t,.03f,.22f)+.001f,ThreeMatter(ThreeWispInk,ThreeWispCream,Colors.White,1,.3f,new(1,12),Vector2.Zero,.8f),0,3.06f,0,0);var loop=f.Hub("String loop",own);ThreeMove(loop,Top,null,t=>Ease(t,.03f,.22f));On(ThreeSpun(f,"Finger loop",own,cam,[(.11f,-.04f),(.2f,-.03f),(.2f,.03f),(.11f,.04f),(.11f,-.04f)],16,ThreeWispGold,Surface.Mint),loop).Natural=true;
        // Air follows the turn as three close bands.
        for(int i=0;i<3;i++){int k=i;ThreeTube(f,"Turning air",32,6,(u,t)=>{float w=t-.02f-.16f*(1-u);return Top(t)+(-up*MathF.Cos(Ang(w))+x*MathF.Sin(Ang(w)))*(Len(t)-.36f+.36f*k)-cam*.1f;},(u,t)=>.075f*MathF.Sin(MathF.PI*Math.Clamp(u,.02f,.98f))*MathF.Min(1,MathF.Abs(Ang(t)-Ang(t-.1f))*.9f)+.001f,ThreeMatter(new("3ab0a0"),ThreeWispMint,Colors.White,.9f,.6f,new(2,6),new(0,-4),.7f),1.5f,2.7f,0,0);}
        if(fed){var hit=Top(2.24f)+x*1.5f;ThreeCurseSent(f,c,"stun",s.Foes[0],_=>hit,1.96f,2.24f);Slivers(f,hit,x+SZ,1.8f,11,ThreeWispMint,2.24f,.11f);}
        return 1.2f;
    }

    // ── Gleam · the orrery ───────────────────────────────────────────────────
    float ThreeOrrery(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0];bool fed=!s.Off;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=SZ.Cross(x).Normalized();var own=HcCrown(c,c.Who.Id)+SZ*1.35f;var over=HcCrown(c,m)+SZ*1.35f;ThreeWispSpring(f,c,over-own,1.0f,1.28f,.4f);
        Vector3 Sun(float t){float q=Ease(t,1.24f,1.58f);return own.Lerp(over,q)+SZ*(1.0f*4*q*(1-q)-3.6f*(1-Ease(t,.02f,.36f))-4.8f*MathF.Pow(Ease(t,2.62f,3.02f),1.5f))+cam*(.9f*Ease(t,2.56f,2.72f));}
        var tilt=new Basis(x,.42f);var hub=f.Hub("Orrery sun",own);ThreeMove(hub,Sun,t=>tilt*new Basis(SZ,t*1.4f));void P(Piece p)=>On(p,hub).Natural=true;P(f.Ovoid("Sun",own,SZ,.72f,.72f,ThreeWispGold,Surface.Mint));for(int i=0;i<10;i++){float a=i*MathF.Tau/10;var r=x*MathF.Cos(a)+y*MathF.Sin(a);P(ThreeSlab(f,"Sun point",own+r*.34f,SZ.Cross(r).Normalized(),r,i%2==0?[new(-.11f,-.04f),new(.11f,-.04f),new(0,.36f)]:[new(-.08f,-.04f),new(.08f,-.04f),new(.05f,.12f),new(.1f,.2f),new(-.02f,.26f),new(-.05f,.1f)],.09f,i%2==0?new Color("ff9a3a"):ThreeWispCream,Surface.Mint,.02f));}P(ThreeSpun(f,"Brass spindle",own,SZ,[(0,-.78f),(.12f,-.7f),(.07f,-.5f),(.07f,.5f),(.14f,.62f),(0,.86f)],12,ThreeWispBrass,Surface.Mint));P(ThreeSpun(f,"Gear plate",own-SZ*.48f,SZ,[(.1f,-.05f),(.4f,-.05f),(.44f,0),(.4f,.05f),(.1f,.05f)],24,ThreeWispBrass,Surface.Mint));for(int i=0;i<12;i++){float a=i*MathF.Tau/12;P(f.Ovoid("Gear tooth",own-SZ*.48f+(x*MathF.Cos(a)+y*MathF.Sin(a))*.45f,SZ,.11f,.1f,ThreeWispBrass,Surface.Mint));}
        // Three arms of different length, each with its own world. Two of them belong to the other allies.
        var others=s.Allies.Where(a=>a!=m).ToArray();float[] reach=[.95f,1.3f,1.68f],rate=[4.6f,-3.1f,2.2f];
        for(int i=0;i<3;i++){int k=i;float r=reach[i];float A(float t)=>k*2.1f+rate[k]*(t+1.6f*Ease(t,1.5f,2.1f));Vector3 On3(float t)=>Sun(t)+tilt*((x*MathF.Cos(A(t))+y*MathF.Sin(A(t)))*r-SZ*(.3f-.18f*k));int who=k==0||k-1>=others.Length?-1:others[k-1];bool leaves=fed&&who!=-1;float go=2.32f+.05f*k,land=go+.2f;var goal=who==-1?Vector3.Zero:HcCrown(c,who)+SZ*1.15f;
            ThreeTube(f,"Orrery arm",14,7,(u,t)=>{var a=Sun(t)+tilt*(-SZ*(.3f-.18f*k));var b=leaves&&t>go?a+tilt*((x*MathF.Cos(A(t))+y*MathF.Sin(A(t)))*r):On3(t);return a.Lerp(b,u)-SZ*(.12f*MathF.Sin(u*MathF.PI));},(u,t)=>.05f,ThreeCarvedSkin(ThreeWispBrass.Darkened(.45f),ThreeWispBrass,ThreeWispCream),0,3.06f,0,0);
            Vector3 World(float t){if(!leaves||t<go)return On3(t);float q=Ease(t,go,land);float g=MathF.Max(0,t-land-.02f);return On3(go).Lerp(goal,q)+SZ*(1.1f*4*q*(1-q)-32f*g*g)+cam*(1.6f*g);}var world=f.Hub("Orrery world",own);ThreeMove(world,World,t=>new Basis(SZ,t*5));void W0(Piece p)=>On(p,world).Natural=true;float size=k==0?.42f:k==1?.6f:.52f;
            W0(f.Ovoid("World",own,SZ,size,size,k==0?new Color("ff8a6a"):k==1?ThreeWispBlue:ThreeWispViolet,Surface.Mint));if(k==1){for(int j=0;j<3;j++){float a=j*2.1f;W0(f.Ovoid("Green land",own+new Vector3(MathF.Cos(a)*.24f,MathF.Sin(a)*.24f,.08f*(j-1)),new Vector3(MathF.Cos(a),MathF.Sin(a),0),.3f,.12f,ThreeWispMint,Surface.Mint));}var moon=own+x*.52f+SZ*.16f;W0(f.Ovoid("Small moon",moon,SZ,.18f,.18f,ThreeWispCream,Surface.Mint));}if(k==2)W0(ThreeSpun(f,"World ring",own,(SZ+x*.35f).Normalized(),[(.36f,-.02f),(.56f,-.02f),(.56f,.03f),(.36f,.03f),(.36f,-.02f)],28,ThreeWispGold,Surface.Mint));if(k==0)W0(ThreeSpun(f,"World band",own,SZ,[(.19f,-.05f),(.235f,0),(.19f,.05f)],20,ThreeWispCream,Surface.Mint));
            if(who!=-1){var mark=goal;ThreeEssence(f,c,k==1?"poison":"defdown",.2f,fed?land+.4f:3.0f,t=>{float g=fed?MathF.Max(0,t-land):0;return mark+x*((k==1?1:-1)*2.6f*g)+SZ*(1.4f*g-7f*g*g);},t=>.6f*Ease(t,.2f,.32f)*(fed?1-Ease(t,land+.2f,land+.4f):1));if(leaves)ThreeLateChips(f,goal,SX+SZ*.5f,1.4f,7,k==1?ThreeWispBlue:ThreeWispViolet,land,.1f);}}
        // One mark goes at once: a flare from the sun peels it.
        ThreeLifted(f,c,m,"slow",1.62f,1.35f);Brief(f.Light("Sun flare",over+cam*.5f,2.6f,ThreeWispCream,Surface.Starburst,.85f),1.6f,.2f,.1f);
        if(fed){ThreeCurseSent(f,c,"stun",s.Foes[0],t=>Sun(t)+cam*.5f,1.96f,2.24f);Brief(f.Light("Sun takes it",over+cam*.5f,3.0f,Colors.White,Surface.Starburst,.95f),2.24f,.2f,.1f);Slivers(f,over,SZ+x*.4f,1.9f,12,ThreeWispGold,2.24f,.12f);}
        return 1.2f;
    }

    // ── Wick · the lamp paper crane ──
    float ThreePaperCrane(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0],foe=s.Foes[0];bool fed=!s.Off;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var y=SZ.Cross(x).Normalized();var up=cam.Cross(x).Normalized();var own=HcCrown(c,c.Who.Id)+SZ*.9f;var foot=HcFoot(c,m);var lips=HcCrown(c,foe)-SZ*.22f+cam*.6f;ThreeWispSpring(f,c,foot-own,1.0f,1.28f,.4f);
        // A folded crane goes round a light. First the Wisp, then the ally, and last it settles where the voice comes out.
        float A(float t)=>1.9f-t*3.6f-1.2f*Ease(t,1.6f,2.2f);Vector3 Near(float t)=>own+(x*MathF.Cos(-t*5)*1.15f+y*MathF.Sin(-t*5)*.8f)+SZ*(.2f*MathF.Sin(t*9)-3.4f*(1-Ease(t,.02f,.36f)));Vector3 Round(float t)=>foot+(x*MathF.Cos(A(t))+y*MathF.Sin(A(t)))*1.35f+SZ*(1.75f+.22f*MathF.Sin(t*11));float go=2.28f,shut=2.5f;
        Vector3 Way(float t){if(!fed||t<go){float q=Ease(t,1.24f,1.6f);return Near(MathF.Min(t,1.24f)).Lerp(Round(t),q)+SZ*(.8f*4*q*(1-q)-(fed?0:4.4f*MathF.Pow(Ease(t,2.62f,3.02f),1.5f)));}float k=Ease(t,go,shut);return Round(go).Lerp(lips,k)+SZ*(.9f*4*k*(1-k)-5.2f*MathF.Pow(Ease(t,2.74f,2.93f),1.5f))+cam*(.7f*Ease(t,2.7f,2.79f));}
        // In the air the back is up and the nose leads. On the mouth the back faces us and the nose is up.
        var set=new Basis(up,-x,cam);Basis Pose(float t){var d=Way(t+.02f)-Way(t-.02f);d.Z=0;d=d.LengthSquared()<.00001f?x:d.Normalized();var fly=new Basis(d,SZ.Cross(d),SZ)*new Basis(Vector3.Up,-.3f);float k=fed?Ease(t,go+.08f,shut):0;return new Basis(new Quaternion(fly.Orthonormalized()).Slerp(new Quaternion(set.Orthonormalized()),k));}
        float Grow(float t)=>Ease(t,.02f,.2f)*1.12f;var hub=f.Hub("Paper crane",Vector3.Zero);ThreeMove(hub,Way,Pose,Grow);void P(Piece p)=>On(p,hub).Natural=true;var shade=new Color("e8b46a");var lit=new Color("ffe9a8");
        // Flat facets with a gold crease on every fold: a keel in two halves, a neck, a bent beak and a tail.
        foreach(float e in new[]{-1f,1f}){P(ThreeSlab(f,"Keel fold",new Vector3(0,.07f*e,-.04f),SX,new Vector3(0,.34f*e,.94f),[new(-.62f,.12f),new(-.05f,-.38f),new(.56f,.1f),new(.1f,.3f),new(-.16f,.3f)],.07f,e<0?ThreeWispCream:lit,Surface.Mint,.02f));P(ThreeSlab(f,"Neck fold",new Vector3(.42f,.035f*e,.02f),new Vector3(.62f,0,.78f),new Vector3(-.78f,.1f*e,.62f),[new(0,-.15f),new(.86f,-.03f),new(.9f,.03f),new(0,.13f)],.05f,e<0?ThreeWispCream:lit,Surface.Mint,.015f));P(ThreeSlab(f,"Tail fold",new Vector3(-.44f,.035f*e,.02f),new Vector3(-.74f,0,.66f),new Vector3(.66f,.1f*e,.74f),[new(0,-.15f),new(.92f,-.02f),new(.92f,.03f),new(0,.13f)],.05f,e<0?shade:ThreeWispCream,Surface.Mint,.015f));}
        P(ThreeSlab(f,"Beak fold",new Vector3(.94f,0,.7f),new Vector3(.86f,0,-.5f),new Vector3(.5f,0,.86f),[new(-.1f,-.05f),new(.36f,0),new(-.02f,.1f)],.09f,ThreeWispRose,Surface.Mint,.02f));P(f.Limb("Back crease",new Vector3(-.5f,0,.24f),new Vector3(.46f,0,.24f),.05f,ThreeWispGold,Surface.Mint));P(f.Limb("Neck crease",new Vector3(.5f,0,.12f),new Vector3(.98f,0,.72f),.045f,ThreeWispGold,Surface.Mint));P(f.Limb("Tail crease",new Vector3(-.52f,0,.12f),new Vector3(-1.08f,0,.62f),.045f,ThreeWispGold,Surface.Mint));On(f.Light("Lamp inside",new Vector3(0,0,.16f),1.9f,ThreeWispGold,Surface.Corona,.55f),hub);
        // Each wing is two sheets with a fold between, so it bends in the beat and shuts flat over the mouth.
        foreach(float e in new[]{-1f,1f}){float side=e;var root=new Vector3(0,.1f*e,.2f);float Beat(float t){float land=fed?Ease(t,shut-.03f,shut+.05f):0;return Mathf.Lerp(.2f+.62f*MathF.Sin(t*24),-.82f,land);}float Bend(float t){float land=fed?Ease(t,shut-.03f,shut+.06f):0;return Mathf.Lerp(.42f*MathF.Sin(t*24-1.1f)-.12f,-.95f,land);}
            var inner=f.Hub("Crane wing",root);ThreeMove(inner,t=>Way(t)+Pose(t)*(root*Grow(t)),t=>Pose(t)*new Basis(SX,side*Beat(t)),Grow);var span=new Vector3(0,e,0);var hinge=root+span*.72f;var tip=f.Hub("Crane wing tip",hinge);ThreeMove(tip,t=>Way(t)+Pose(t)*((root+new Basis(SX,side*Beat(t))*(span*.72f))*Grow(t)),t=>Pose(t)*new Basis(SX,side*(Beat(t)+Bend(t))),Grow);
            void I(Piece p)=>On(p,inner).Natural=true;void T(Piece p)=>On(p,tip).Natural=true;
            I(ThreeSlab(f,"Wing sheet",root,SX,span,[new(-.52f,0),new(.46f,0),new(.36f,.74f),new(-.4f,.74f)],.055f,ThreeWispCream,Surface.Mint,.015f));I(ThreeSlab(f,"Wing pattern",root+SZ*.035f,SX,span,[new(-.3f,.1f),new(.26f,.1f),new(-.02f,.6f)],.04f,ThreeWispRose,Surface.Mint,.012f));I(f.Limb("Wing crease",root+SZ*.04f,root+span*.72f+SX*.34f+SZ*.04f,.04f,ThreeWispGold,Surface.Mint));I(f.Limb("Wing crease",root+SZ*.04f,root+span*.72f-SX*.38f+SZ*.04f,.04f,ThreeWispGold,Surface.Mint));
            T(ThreeSlab(f,"Wing point",hinge,SX,span,[new(-.4f,0),new(.36f,0),new(.1f,.82f)],.05f,lit,Surface.Mint,.015f));T(ThreeSlab(f,"Point pattern",hinge+span*.2f+SZ*.035f,SX,span,[new(-.12f,0),new(.0f,-.1f),new(.12f,0),new(.02f,.3f)],.04f,ThreeWispBlue,Surface.Mint,.01f));T(f.Limb("Fold crease",hinge-SX*.4f+SZ*.03f,hinge+SX*.36f+SZ*.03f,.05f,ThreeWispGold,Surface.Mint));}
        // Small lit squares of the same paper come loose and flutter down into the grass behind it.
        for(int i=0;i<11;i++){int k=i;float at=.42f+.15f*i;var from=Way(at);float low=from.Z-HcFoot(c,m).Z+.35f;var slip=f.Hub("Paper slip",from);ThreeMove(slip,t=>{float g=Math.Clamp((t-at)/.85f,0,1);return from-SZ*(.1f+low*MathF.Pow(g,1.25f))+x*(.24f*MathF.Sin(k*2+g*9));},t=>new Basis(new Vector3(MathF.Sin(k),MathF.Cos(k),.5f).Normalized(),t*9+k),t=>t<at||t>at+.86f?.001f:Ease(t,at,at+.08f));On(ThreeSlab(f,"Paper slip",from,SX,SY,ThreeBoxed(.2f,.2f),.04f,k%3==0?ThreeWispRose:k%3==1?ThreeWispGold:ThreeWispCream,Surface.Mint,.01f),slip).Natural=true;}
        Brief(f.Floor("Orbit drawn",foot+SZ*.06f,3.0f,ThreeWispViolet,Surface.Wave,.85f),1.6f,.45f,.3f);
        if(fed){ThreeCurseSent(f,c,"stun",foe,Way,1.94f,2.22f);ThreeFlinch(c,foe,shut,.04f);Slivers(f,lips,SX+SZ*.5f,1.2f,10,ThreeWispGold,shut,.09f);}
        return 1.2f;
    }
}
