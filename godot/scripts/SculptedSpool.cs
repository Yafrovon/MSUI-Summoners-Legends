using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record SpiderCase(int First,string Mode,bool Awake){
        public bool Resist=>Mode=="resist";
        public bool Off=>Mode=="off";
    }
    public SpiderCase? SpiderStudy;
    static readonly Color MineFloss=new("fff6dc"),JetSilk=new("302136"),LimeSap=new("c4ff43"),GlandSkin=new("6eac21");
    Vector3 Spinner(Casting c)=>HcFoot(c,c.Who.Id)+W(c.Facing)*.656f+SZ*.914f;

    static void SilkEnds(Sculpt f,Vector3 p,Vector3 x,float at,Color wool,int n=7)
    {
        for(int i=0;i<n;i++){
            float z=(i%3)*.326f;
            var v=x.Rotated(SZ,i*2.39f);
            var strand=f.Limb("Fray",p,p+v*.52f+SZ*.18f,.082f,wool,Surface.Ivory);
            Brief(strand,at+.012f*i,.467f);
            strand.Path.AddRange([p,p+v*.727f+SZ*z,p+v*1.37f-SZ*.653f]);
            strand.SpinDegreesPerSecond=217+19*i;
            strand.GrowTo=.026f;
        }
    }

    float PitchBead(Casting c){
        float loose=F8VenomSling(c);
        var wheel=c.Stages.First(s=>s.Pieces.Any(a=>a.Name=="Whirl"));wheel.Tone=null;
        var pivot=wheel.Pieces.Single(p=>p.Name=="Whirl");
        pivot.Sizes.AddRange([(0,.048f),(.143f,1.374f),(.41f,1.374f),(.46f,.015f)]);
        foreach(var part in wheel.Pieces){
            if(part.Name.StartsWith("Thread "))part.Width=.178f;
            if(part.Name.StartsWith("Shot"))part.Scale*=1.39f;
            if(part.Name=="Bead glow")part.Scale=1.83f;
            if(part.Name=="Grip")part.Colour=MineFloss;
        }
        var f=DrillFloor(c,1.491f);var p=Spinner(c);var m=c.Marks[0];
        Brief(f.Light("Secrete",p,2.446f,LimeSap,Surface.Accretion,.91f),.012f,.642f);
        // Bow the sling path toward camera so it clears the other guard.
        var toward=HcCam(c);
        var curve=SY*toward.Dot(W(K9Dir(c)).Cross(SZ))*(-1.471f)-SZ*.521f;
        foreach(var head in wheel.Pieces.Where(a=>a.Name.StartsWith("Shot"))){
            for(int i=0;i<head.Path.Count;i++)
                head.Path[i]+=curve*Crest(i/(float)(head.Path.Count-1));
        }
        var shot=wheel.Pieces.Single(a=>a.Name=="Shot");
        for(int i=1;i<shot.Path.Count;i++)
            Brief(wheel.Streak("Toxic wake",shot.Path[i-1],shot.Path[i],.526f,LimeSap,.863f),.42f+.02f*(i-1),.147f);
        SilkEnds(f,p,SZ.Cross(HcCam(c)),.548f,MineFloss,4);
        HcBurst(c,HcWorld(m),.72f,1.782f,6);
        return loose;
    }

    float DrowseWeb(Casting c){
        var release=SculptWeb(c);
        var state=SpiderStudy!;var f=DrillFloor(c,2.363f);
        var face=HcCam(c);var x=SZ.Cross(face);var source=Spinner(c);
        Brief(f.Light("Draw",source,2.457f,MineFloss,Surface.Corona,.917f),.006f,.364f);
        DenTrail(f,source,SZ*.204f,SZ*1.386f,c.Light,.039f,.197f,1.264f);
        var frame=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Web"));
        foreach(var a in frame.Pieces.ToArray()){
            if(a.Name.StartsWith("Post ")){
                Brief(frame.Floor("Socket",a.Origin+SZ*.125f,1.783f,c.Light,Surface.Fracture,.936f),a.StartAt,1.918f);
            }
            if(a.Name.StartsWith("Anchor "))a.Width=.104f;
            if(a.Name=="Web")a.Sizes.AddRange([(0,.029f),(.25f,1),(1.03f,1),(1.334f,.007f)]);
        }
        // Original web has an unconditional drowsing stage for each foe.
        // Rebuild that result only for the successful rolls, after damage.
        foreach(var stage in c.Stages.Where(s=>s.Pieces.Any(p=>p.Name=="Sleep ring")))stage.Pieces.Clear();
        foreach(int m in c.Marks){
            bool asleep=!state.Resist&&(!state.Awake||m==state.First);
            HcBurst(c,HcWorld(m),1.05f,1.553f,5);
            if(asleep){
                Brief(f.Light("Lower lids",HcCrown(c,m),1.861f,SilkBlue,Surface.Smoke,.625f),1.137f,.976f);
            }
            SilkEnds(f,HcChest(c,m),x,1.566f,MineFloss);
            if(!state.Awake)continue;
            Brief(f.Streak("Shed",HcCrown(c,m)+x,HcFoot(c,m)+x,.637f,MoonIce,.896f),1.207f,.437f);
        }
        return release;
    }

    float HatchFog(Casting c){
        var release=F8EggBurst(c);var state=SpiderStudy!;
        var shell=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Lower"));shell.Tone=null;
        var lower=shell.Pieces.Single(p=>p.Name=="Lower");
        var f=DrillFloor(c,2.262f);var face=HcCam(c);var x=SZ.Cross(face);
        // A long hanging thread drove FitToFrame down to 60 percent while
        // the mist stayed full sized. Keep the entire source on one scale.
        shell.Rig=(_,_)=>{};
        var nest=W(shell.Position-c.Centre)+SZ*2.528f;
        shell.Position-=Vector3.Up*.358f;
        var thread=shell.Pieces.Single(p=>p.Name=="Stalk");
        thread.Width=.113f;
        thread.Origin-=SZ*3.637f;
        thread.Height=.563f;thread.Offset=SZ*.2815f;
        // Stretch living silk from a luminous knot to both halves. Each
        // filigree strand is parented to its half, not a static overlay.
        var knot=lower.Origin;
        var anchor=knot+SZ*.591f;
        On(shell.Light("Tether",anchor,1.067f,LimeSap,Surface.Corona,.947f),lower);
        foreach(var side in new[]{-1,1}){
            var lobe=shell.Pieces.Single(a=>a.Name=="Half "+side);
            var sac=shell.Pieces.Single(a=>a.Name=="Sac "+side);
            sac.Surface=Surface.Silk;
            sac.Colour=side==1?new Color("806747"):new Color("604a49");
            foreach(var part in shell.Pieces.Where(a=>a.Parent==lobe&&a.Name.StartsWith("Egg "))){
                part.Colour=LimeSap;part.Scale=1.246f;
            }
            for(int j=0;j<6;j++){
                Vector3 Wrap(float u){
                    var a=j*Mathf.Tau/6+u*(j%2==0?1.666f:-1.104f);
                    var mid=sac.Origin+SZ*(.763f*MathF.Cos(u*Mathf.Pi));
                    return mid+(SX*MathF.Cos(a)+SY*MathF.Sin(a))*(.586f*Crest(u));
                }
                for(int i=0;i<8;i++){
                    var cord=On(shell.Limb("Silken veins",Wrap(i*.125f),Wrap((i+1)*.125f),
                        j%2==0?.045f:.031f,j%2==0?MineFloss:LimeSap,Surface.Ivory),lobe);
                    cord.Lavish=j%2==1;
                }
            }
            On(shell.Limb("Tie",anchor,knot+SX*.152f*side,.062f,MineFloss,Surface.Ivory),lower);
            var light=On(shell.Light("Rip",sac.Origin+SY*side*.225f,2.219f,LimeSap,Surface.Spark,.864f),lobe);
            Brief(light,.469f,.508f);
        }
        var loop=shell.Pieces.Single(p=>p.Name=="Yolk");
        loop.Colour=LimeSap;
        loop.Sizes.AddRange([(0,1),(.503f,1.34f),(.878f,.015f)]);
        lower.Path[0]=lower.Origin+SZ*.729f;
        lower.Path[^1]=lower.Origin+SZ*.628f;
        lower.Sizes=[(0,.009f),(.132f,.064f),(.388f,1.461f),(.559f,1.66f),(.78f,1.312f),(1.179f,.876f),(1.593f,.009f)];
        DenTrail(f,Spinner(c),nest+SZ*.653f,SZ*1.394f,LimeSap,.041f,.233f,1.181f);
        Brief(f.Light("Membrane",nest,2.946f,LimeSap,Surface.Corona,.951f),.232f,.624f);
        Brief(f.Light("Thread end",nest+SZ*.968f,2.711f,LimeSap,Surface.Spark,.948f),1.319f,.526f);
        SilkEnds(f,nest,x,1.381f,MineFloss);
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            DenTrail(f,nest-SZ*.466f,p,SZ*.389f+x*(state.First==m?.525f:-.525f),LimeSap,.676f,.374f,1.177f);
            Brief(f.Light("Bile",p,3.831f,GlandSkin,Surface.Smoke,.857f),1.046f,.725f);
            HcBurst(c,HcWorld(m),1.05f,1.732f,5);
            bool dose=!state.Off&&(!state.Resist||state.First==m);
            bool block=!state.Off&&(!state.Resist||state.First!=m);
            var start=f.Pieces.Count;
            if(dose&&block)foreach(var part in f.Pieces.Skip(start).Where(a=>a.Parent==null))
                part.Animate=(q,t)=>q.Node.Position-=x*.889f;
            start=f.Pieces.Count;
            if(dose&&block)foreach(var part in f.Pieces.Skip(start).Where(a=>a.Parent==null))
                part.Animate=(q,t)=>q.Node.Position+=x*.842f;
        }
        return release;
    }

    float VeilShot(Casting c){
        var release=F8BlindingSilk(c);var state=SpiderStudy!;
        var shot=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Wad"));
        var m=c.Marks[0];var f=DrillFloor(c,2.237f);var id=c.Who.Id;
        var cam=HcCam(c);var x=SZ.Cross(cam);var eyes=HcCrown(c,m)-SZ*.273f;
        if(state.Resist)shot.Pieces.RemoveAll(p=>p.Name.StartsWith("Blindfold ")||p.Name.StartsWith("Dark ")||
            p.Name.StartsWith("Guy ")||p.Name.StartsWith("Web "));
        shot.Pieces.RemoveAll(p=>p.Name.StartsWith("Strand ")||p.Name.StartsWith("Gob "));
        foreach(var p in shot.Pieces){
            if(p.Name=="Wad"||p.Name.StartsWith("Spin "))p.Scale*=1.553f;
        }
        var mouth=shot.Pieces.Single(p=>p.Name=="Wad").Origin;
        for(int i=-1;i<=1;i++)
            {
                var arch=(SZ*1.847f+x*.46f)*i+SZ*.818f;
                DenTrail(f,mouth,eyes,arch,MineFloss,.711f+.026f*i,.339f-.026f*i,.741f);
                for(int j=0;j<10;j++){
                    Vector3 Get(float u)=>mouth.Lerp(eyes,u)+arch*Crest(u);
                    var thread=f.Limb("Silk",Get(.1f*j),Get(.1f*(j+1)),.094f,MineFloss,Surface.Ivory);
                    HcGrow(thread,.703f+j*.031f,.053f,1.084f+j*.021f,.096f);
                }
            }
        Brief(f.Light("Splat",eyes,3.162f,MineFloss,Surface.Starburst,.931f),1.006f,.219f);
        SilkEnds(f,eyes,x,state.Resist?1.098f:1.713f,MineFloss);
        // A bomb is ineligible. The second effect leaves even if Blind failed.
        if(!state.Off){
            DenTrail(f,HcChest(c,id)+cam*.4f,HcChest(c,m)+cam*.4f,SZ*.763f,MoonRed,1.116f,.343f,1.106f);
        }
        return release;
    }

    float BeadReel(Casting c){
        var release=F8SilkSiphon(c);var state=SpiderStudy!;
        var line=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Reel"));line.Tone=null;
        int m=c.Marks[0],id=c.Who.Id;
        var f=DrillFloor(c,2.152f);var hand=HcFoot(c,id)+SZ*.947f;
        var p=HcFoot(c,m)+SZ*1.1f;
        var coil=line.Pieces.Single(a=>a.Name=="Reel");
        coil.Sizes.AddRange([(0,.004f),(.192f,1.839f),(1.302f,1.862f),(1.598f,.011f)]);
        line.Pieces.RemoveAll(a=>a.Name.StartsWith("Bead ")||a.Name.StartsWith("Dragline "));
        int take=state.Off?5:state.Awake?11:9;
        Brief(f.Light("Wind",hand,2.691f,LionGold,Surface.Accretion,.946f),.04f,.511f);
        Lanyard(f,"Tension",_=>hand,t=>hand.Lerp(p,Ease(t,.253f,.448f)*(1-Ease(t,1.577f,1.812f))),.127f,MineFloss,Surface.Ivory,.25f,.34f,1.663f,1.811f);
        for(int i=0;i<take;i++){
            var a=1.039f+i*.031f;
            var bead=Brief(f.Ovoid("Taken",p,SZ,.412f,.418f,LionGold,Surface.Mint),a,.296f);
            bead.Path.AddRange([p,hand]);bead.FadeOut=.039f;
            var lit=Brief(f.Light("Gleam",p,.917f,LionGold,Surface.Spark,.927f),a,.29f);
            lit.Path.AddRange([p,hand]);
        }
        Brief(f.Light("Catch",hand,2.566f,LionGold,Surface.Spark,.907f),1.433f,.483f);
        return release;
    }

    float SnareKnot(Casting c){
        c.Beats(.871f,1.039f,1.789f,2.912f);
        var f=DrillFloor(c,2.912f);var m=c.Marks[0];var state=SpiderStudy!;
        var face=HcCam(c);var x=SZ.Cross(face);
        var floor=HcFoot(c,m);var point=floor+SZ*3.963f;
        var mouth=Spinner(c);
        Brief(f.Light("Red lead",mouth,2.783f,c.Light,Surface.Spark,.949f),.027f,.643f);
        DenTrail(f,mouth,floor+SZ*.181f,SZ*1.749f,MoonRed,.163f,.511f,1.33f);
        DenTrail(f,floor+SZ*.181f,point,x*.985f,MineFloss,.684f,.378f,1.021f);
        Brief(f.Light("Skein",point,2.463f,MoonAmber,Surface.Accretion,.891f),.921f,1.679f);
        float Pull(float t)=>state.Resist?0:Ease(t,1.039f,1.597f)*(1-Ease(t,1.869f,2.514f));
        // Swing the feet about the same axis as their binding. Raise the
        // ankles enough to keep the head and the sword above the grass.
        Vector3 Ankle(float t){
            float u=Pull(t);
            return floor+SZ*(.168f+2.874f*u+.516f*Crest(u))+x*(Crest(u)*.754f);
        }
        var body=Figures[m].GetChild<Node3D>(0);var rest=body.Transform;
        var axis=body.GetParentNode3D().GlobalBasis.Inverse()*new Vector3(face.X,0,-face.Y);
        if(!state.Resist){
            f.Hub("Hang",default).Animate=(_,t)=>{
                float u=Pull(t);
                var displacement=Ankle(t)-floor-SZ*.168f;
                var rot=new Basis(axis.Normalized(),u*2.863f);
                body.Transform=new(rot*rest.Basis,rest.Origin+body.GetParentNode3D().GlobalBasis.Inverse()*
                    new Vector3(displacement.X,displacement.Z,-displacement.Y));
            };
            f.TreeExiting+=()=>{if(IsInstanceValid(body))body.Transform=rest;};
        }
        float drop=state.Resist?1.51f:2.434f;
        foreach(int j in new[]{-1,1}){
            Vector3 Side(float t)=>Ankle(t)+x*j*.251f;
            var loop=f.Add("Hobble",Shape.Torus,floor,1.237f,1.237f,MineFloss,Surface.Ivory);
            loop.Thickness=.164f;
            loop.Animate=(p,t)=>{
                p.Node.Position=Side(t);
                Seat(p,t,.635f,.878f,drop,drop+.229f,Basis.FromScale(Vector3.One*(1.199f-.473f*Ease(t,.921f,1.137f))));
            };
            for(int k=0;k<2;k++){
                int strand=k;
                Vector3 Bend(float t)=>Side(t).Lerp(point,.505f)+x*j*(.139f+.841f*(1-Ease(t,.875f,1.354f)));
                Lanyard(f,"Slip loop",t=>strand==0?Side(t):Bend(t),t=>strand==0?Bend(t):point,
                    .115f,MineFloss,Surface.Ivory,.696f+k*.177f,.936f+k*.137f,drop,drop+.194f);
            }
        }
        SilkEnds(f,floor+SZ*.291f,x,drop+.041f,MineFloss);
        return 1.039f;
    }

    float SpitGland(Casting c){
        c.Beats(.824f,1.109f,1.729f,2.761f);
        var f=DrillFloor(c,2.761f);var m=c.Marks[0];
        var d=W(K9Dir(c));var x=SZ.Cross(d);
        var origin=Spinner(c);var core=origin+d*1.079f+SZ*.719f;
        var p=HcChest(c,m);
        Brief(f.Light("Ferment",origin,3.298f,LimeSap,Surface.Accretion,.958f),.018f,1.666f);
        var press=f.Hub("Pump",core);
        press.Animate=(part,t)=>{
            float force=Ease(t,1.007f,1.217f);
            part.Node.Position=origin.Lerp(core,Ease(t,.071f,.596f))+d*.491f*force;
            Seat(part,t,.094f,.773f,1.299f,1.735f,HcTurnTo(SX,d).ScaledLocal(new(1+.156f*force,1-.519f*force,1-.613f*force)));
        };
        var sac=On(f.Ovoid("Bladder",core,SX,1.978f,3.252f,GlandSkin,Surface.Plasma,.571f),press);
        sac.Blend=Blend.Alpha;sac.UvScroll=new(.251f,-.119f);
        On(f.Ovoid("Heart",core,SX,1.029f,2.719f,LimeSap,Surface.Mint),press);
        foreach(int j in new[]{-1,1}){
            var hinge=On(f.Hub("Pinch",core-SX*1.339f),press);
            hinge.Hinge=SY;hinge.Turn.AddRange([(.154f,-19*j),(.924f,-7*j),(1.188f,8*j)]);
            var a=hinge.Origin;
            var b=core-SX*.538f+SZ*j*1.139f;var h=core+SX*1.016f+SZ*j*.845f;
            On(f.Limb("Carapace",a,b,.447f,JetSilk,Surface.Runestone),hinge);
            On(f.Limb("Serrated jaw",b,h,.389f,JetSilk,Surface.Runestone),hinge);
            On(f.Limb("Fang",h,core+SX*1.537f+SZ*j*.364f,.355f,MineFloss,Surface.Ivory,kind:Shape.Cone),hinge);
            for(int k=0;k<4;k++){
                var v=b.Lerp(h,.159f+k*.227f);
                On(f.Limb("Tooth",v,v-SZ*j*.39f,.183f,MineFloss,Surface.Ivory,kind:Shape.Cone),hinge);
            }
            var nozzle=core+d*1.907f+SZ*j*.216f;
            var bend=SZ*(.716f+j*.837f)+x*j*1.011f;
            DenTrail(f,nozzle,p,bend,LimeSap,1.149f,.451f,1.348f);
            for(int i=0;i<5;i++){
                var drop=f.Ovoid("Jets",nozzle,d,.439f-i*.035f,.887f,LimeSap,Surface.Plasma);
                for(int k=0;k<=10;k++)drop.Path.Add(nozzle.Lerp(p,k*.1f)+bend*Crest(k*.1f));
                Brief(drop,1.142f+i*.027f,.458f);
            }
        }
        Brief(f.Light("Draw husk back",core+d*.492f,3.456f,LimeSap,Surface.Accretion,.891f),1.365f,.593f);
        SilkEnds(f,core,x,1.543f,GlandSkin);
        Brief(f.Light("Squeeze",core+d*1.859f,3.636f,LimeSap,Surface.Spark,.956f),1.096f,.471f);
        Brief(f.Floor("Slick",HcFoot(c,m)+SZ*.079f,4.491f,GlandSkin,Surface.Wave,.924f),1.582f,.752f);
        Slivers(f,p,SZ,1.522f,17,LimeSap,1.603f,.218f);
        HcBurst(c,HcWorld(m),1.6f,2.621f,7);
        return 1.109f;
    }

    float LowTrip(Casting c){
        c.Beats(.727f,.929f,1.376f,2.466f);
        var f=DrillFloor(c,2.466f);int m=c.Marks[0];
        var floss=new Color("d4ff86");var n=HcCam(c);var x=SZ.Cross(n);var feet=HcFoot(c,m);
        Vector3 Jaws()=>W(Figures[c.Who.Id].GlobalPosition-c.Centre)+SZ*.569f;
        var reel=f.Light("Drag",Spinner(c),2.317f,floss,Surface.Corona,.927f);
        Brief(reel,.024f,2.165f);
        reel.Animate=(p,t)=>p.Node.Position=Jaws();
        foreach(int j in new[]{-1,1}){
            var toe=feet+x*j*1.616f+SZ*.346f;
            Vector3 Pin(float t){
                float u=Ease(t,.258f,.831f)*(1-Ease(t,1.561f,1.966f));
                return Jaws().Lerp(toe,u)+(SZ*.437f+x*j*.203f+n*.661f)*Crest(u);
            }
            var dart=f.Hub("Peg",toe);
            dart.Animate=(p,t)=>{
                p.Node.Position=Pin(t);
                Seat(p,t,.136f,.382f,1.843f,2.016f,new Basis(x,1.621f*(1-Ease(t,.535f,.852f))));
            };
            On(f.Limb("Barb",toe+SZ*.879f,toe-SZ*.611f,.435f,MineFloss,Surface.Ivory,kind:Shape.Cone),dart);
            On(f.Ovoid("Black cap",toe+SZ*.816f,SZ,.576f,.297f,JetSilk,Surface.Bronze),dart);
            Brief(f.Floor("Chalk",toe-SZ*.245f,1.764f,floss,Surface.Fracture,.863f),.769f,1.053f);
            Lanyard(f,"Lead",_=>Jaws(),Pin,.081f,JetSilk,Surface.Bark,.296f,.673f,1.654f,1.936f);
            Vector3 Bow(float t)=>Jaws().Lerp(feet+SZ*.374f+n*.137f,Ease(t,.977f,1.191f)*(1-Ease(t,1.434f,1.934f)));
            Lanyard(f,"Trip",Pin,Bow,.174f,floss,Surface.Mint,.625f,.951f,1.687f,1.927f);
            DenTrail(f,toe,feet+SZ*.427f,SZ*.083f,floss,1.084f,.116f,.896f);
        }
        HcBurst(c,HcWorld(m,.181f),1.2f,2.364f,6);
        SilkEnds(f,feet+SZ*.327f,x,1.349f,floss);
        return .929f;
    }

    float LifeThread(Casting c){
        c.Beats(.832f,1.136f,1.871f,2.935f);
        var f=DrillFloor(c,2.935f);int m=c.Marks[0];var state=SpiderStudy!;
        var face=HcCam(c);var x=SZ.Cross(face);var p=HcChest(c,m);var hand=Spinner(c);
        var foe=HcChest(c,state.First);
        Brief(f.Light("Threat",foe,1.691f,MoonRed,Surface.Spark,.853f),.008f,.345f);
        DenTrail(f,foe,p,SZ*.718f,MoonRed,.102f,.343f,.884f);
        FuryReaction(c,m,.445f,.058f);
        Brief(f.Floor("Wounded",HcFoot(c,m)+SZ*.094f,2.829f,MoonRed,Surface.Wave,.917f),.419f,1.209f);
        var ball=Brief(f.Light("Silver knot",hand,2.728f,MineFloss,Surface.Accretion,.949f),.562f,1.074f);
        ball.SpinDegreesPerSecond=246;
        var crown=p+SZ*2.695f;
        DenTrail(f,hand,crown,SZ*1.123f,MoonIce,.754f,.447f,1.416f);
        // The two ends pass behind the shoulders and meet under the ally.
        for(int j=-1;j<=1;j+=2){
            var end=p+x*j*.633f+face*.162f;
            DenTrail(f,crown,end,x*j*.984f,MineFloss,1.203f,.376f,1.184f);
            Vector3 Hook(float t)=>end+SZ*(.557f*Ease(t,1.501f,1.758f)-.471f);
            Lanyard(f,"Lift",_=>crown,Hook,.097f,MineFloss,Surface.Mint,1.232f,1.522f,1.719f,1.962f);
            for(int k=0;k<10;k++){
                Vector3 Loop(float u)=>p+face.Rotated(SZ,j*u*3.142f)*1.332f+SZ*(u*.727f-.46f);
                var arm=f.Limb("Harness",Loop(k*.1f),Loop((k+1)*.1f),.195f,MineFloss,Surface.Ivory);
                HcGrow(arm,1.343f+k*.027f,.089f,1.937f);
                arm.Travel=SZ*.658f;
            }
        }
        var caught=Figures[m].GetChild<Node3D>(0);
        var rest=caught.Position;
        f.Hub("Uplift",default).Animate=(_,t)=>caught.Position=rest+Vector3.Up*(.324f*Crest((t-1.529f)/.691f));
        f.TreeExiting+=()=>{if(IsInstanceValid(caught))caught.Position=rest;};
        var shield=f.Ovoid("Ward",p,SZ,2.833f,3.163f,MoonIce,Surface.Plasma,.396f);
        shield.Blend=Blend.Alpha;
        HcGrow(shield,1.552f,.221f,2.897f,.411f);
        Brief(f.Light("Caught",p,3.316f,MineFloss,Surface.Spark,.923f),1.567f,.383f);
        return 1.136f;
    }

    float StayPress(Casting c){
        c.Beats(.919f,1.222f,1.831f,2.879f);
        var f=DrillFloor(c,2.879f);int m=c.Marks[0];var state=SpiderStudy!;
        var face=HcCam(c);var x=SZ.Cross(face);var p=HcChest(c,m)+SZ*.196f;
        var origin=Spinner(c);var silk=new Color("e398ff");bool heavy=!state.Off;
        Brief(f.Light("Wind up",origin,3.458f,silk,Surface.Accretion,.977f),.017f,.678f);
        DenTrail(f,origin,p+face*1.557f,SZ*1.394f,silk,.263f,.363f,1.241f);
        float Clamp(float t)=>Ease(t,1.237f,1.594f)*(1-Ease(t,1.773f,2.128f));
        Vector3 Lace(float t,int d,int k){
            float u=Clamp(t);float z=k*.436f;
            return p+SZ*z+face*.667f+x*d*((1.042f+.296f*z*z)*(1-.69f*u)+.486f*Ease(t,1.774f,2.17f));
        }
        var shuttle=f.Ovoid("Shuttle",p,SZ,.456f,1.102f,MineFloss,Surface.Mint);
        for(int i=0;i<=40;i++){
            float u=i/40f;
            var v=p+face.Rotated(SZ,u*4*Mathf.Pi)*1.557f+SZ*(u*1.683f-.814f);
            shuttle.Path.Add(v);
            if(i>0)Brief(f.Streak("Spin",shuttle.Path[i-1],v,.516f,silk,.891f),.614f+i*.019f,.279f);
        }
        Brief(shuttle,.608f,.752f);
        foreach(int j in new[]{-1,1}){
            for(int i=-2;i<=2;i++){
                int k=i;float born=.712f+.091f*(i+2);
                var eye=f.Ovoid("Eyelet",p,face,.357f,.223f,MoonAmber,Surface.Bronze);
                eye.Animate=(a,t)=>{
                    a.Node.Position=Lace(t,j,k);
                    Seat(a,t,born,born+.153f,1.857f,2.183f,HcTurnTo(SZ,face));
                };
                if(k==2)continue;
                Lanyard(f,"Rib",t=>Lace(t,j,k),t=>Lace(t,j,k+1),.246f,JetSilk,Surface.Bark,born,born+.147f,1.866f,2.146f);
                Lanyard(f,"Cross stitch",t=>Lace(t,j,k),t=>Lace(t,-j,k+1),.112f,MineFloss,Surface.Ivory,born+.118f,born+.263f,1.721f,1.886f);
            }
            if(heavy){
                var q=p+x*j*2.026f;
                var weight=Brief(f.Ovoid("Counterweight",q,x,.831f,1.348f,silk,Surface.Plasma),1.097f,.611f);
                weight.Path.AddRange([q,q,p]);weight.PathAt.AddRange([0,.244f,.496f]);
            }
            // Return the short stays to the loose strands on each side.
            var unravel=p+x*j*1.396f;
            Brief(f.Light("Unstitch",unravel,2.881f,silk,Surface.Spark,.856f),1.88f,.487f);
            SilkEnds(f,unravel,x,1.939f,MineFloss,9);
            for(int row=-2;row<=2;row+=2){
                int r=row;
                Vector3 Rib(float t,float u){
                    var start=Lace(t,j,r);
                    return start+face*(MathF.Cos(u*Mathf.Pi)-1)*.793f+x*j*(Crest(u)*.485f);
                }
                for(int seg=0;seg<6;seg++){
                    float u=seg/6f;
                    Lanyard(f,"Stay",t=>Rib(t,u),t=>Rib(t,u+1/6f),.132f,MoonAmber,Surface.Bronze,
                        .719f+(r+2)*.091f+u*.131f,1.318f,1.846f,2.13f);
                }
            }
        }
        Brief(f.Light("Crush",p,heavy?4.717f:3.245f,silk,Surface.Starburst,.973f),1.558f,.297f);
        Brief(f.Floor("Tight",HcFoot(c,m)+SZ*.086f,heavy?4.543f:3.021f,silk,Surface.Fracture,.887f),1.511f,.642f);
        HcBurst(c,HcWorld(m),1.6f,heavy?3.632f:1.971f,9);
        if(state.Awake){
            var fall=Figures[m].CreateTween();
            fall.TweenInterval(c.Clock.Real(1.661f));
            fall.TweenCallback(Callable.From(()=>Play(m,"Death",2.167f,.046f)));
            DenTrail(f,p,origin,SZ*1.696f,MoonIce,1.977f,.435f,1.279f);
        }
        return 1.222f;
    }
}
