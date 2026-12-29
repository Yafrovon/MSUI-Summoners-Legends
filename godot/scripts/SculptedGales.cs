using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record HarpyCase(int[] Allies,string Mode,bool Awake){
        public bool Off=>Mode=="off";
        public bool Resist=>Mode=="resist";
    }
    public HarpyCase? HarpyStudy;
    static readonly Color Squall=new("68f4dc"),GaleIndigo=new("243961"),HarpyRose=new("ff5063"),ThunderIce=new("b1fafa");
    Vector3 BirdVoice(Casting c)=>HcFoot(c,c.Who.Id)+SZ*2.708f+W(c.Facing)*.528f;
    static void DustDown(Sculpt f,Vector3 at,Vector3 v,float when,Color col,int n){
        for(int i=0;i<n;i++){
            var r=v.Rotated(SZ,2.4f*i);
            var p=at+r*.318f;var q=p+r*(1.023f+.28f*(i%4));
            var fleck=f.Ovoid("Barb",p,r+SZ*.4f,.227f,.706f,i%3==0?WhiteEdge:col,Surface.Ivory);
            Brief(fleck,when+i*.008f,.663f);
            fleck.Path.AddRange([p,q+SZ*(.341f+.131f*(i%5)),q+r*.671f-SZ*.842f]);
            fleck.SwingDegrees=219+78*i;fleck.GrowTo=.07f;
        }
    }

    float SparkFork(Casting c){
        var go=F10ShockTalon(c);
        var m=c.Marks[0];var f=DrillFloor(c,1.634f);
        var origin=BirdVoice(c);var x=SZ.Cross(HcCam(c));
        var twig=c.Stages.First(a=>a.Pieces.Any(p=>p.Name.StartsWith("Twig "))).Pieces.Single(p=>p.Name.StartsWith("Twig "));
        var wood=c.Stages.First(a=>a.Pieces.Contains(twig));
        foreach(var p in wood.Pieces.Where(p=>p.Name.StartsWith("Tine "))){
            p.Colour=LionGold;p.Width=.135f;
        }
        foreach(int s in new[]{-1,1}){
            On(wood.Light("Tine fire",twig.Origin+SZ*.576f+SX*s*.207f,.353f,AquaEdge,Surface.Starburst,.96f),twig);
            var streak=Brief(f.Streak("Forked shock",HcChest(c,m),HcChest(c,m)+x*1.258f*s+SZ*.528f,.387f,AquaEdge,.941f),.731f,.236f);
            streak.JitterDegrees=17;
        }
        var wrist=twig.Origin-W(c.Centre)+SZ*.514f;
        for(int i=0;i<twig.Path.Count;i++)twig.Path[i]+=SZ*.514f*(1-i/8f);
        twig.Sizes.AddRange([(0,.088f),(.101f,1.739f),(.375f,1.676f),(.479f,.015f)]);
        DenTrail(f,origin+x*1.413f,wrist,x*.861f+SZ*.8f,LionGold,.028f,.358f,1.052f);
        var tip=HcChest(c,m);
        Slivers(f,tip,x,1.421f,11,GuardSteel,.784f,.299f);
        Brief(f.Light("Arcburn",tip,2.863f,LionGold,Surface.Corona,.834f),.691f,.253f);
        return go;
    }

    // A harpy's wings and face can both rise through the ordinary ground-actor HUD.
    static void OverWings(Sculpt f,int first){
        foreach(var mark in f.Pieces.Skip(first))mark.Origin+=SZ*1.796f;
    }

    float CloudTalon(Casting c){
        var go=F10HcWindTheft(c);
        var claws=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Foot"));
        // The forward toe, ankle and returning catch must clear the nearer guard.
        // FitToFrame scales about the average of all pieces. A long flight
        // must stay registered to BOTH endpoints. Stage the turn in the free
        // lane between the two parties and use the guard as our real anchor.
        int mark=c.Marks[0];
        claws.Rig=(s,_)=>s.Position=Places[mark];
        var lane=HcCam(c);
        Vector3 Veer(float u){
            u=Math.Clamp(u,0,1);
            return (lane*(2.437f+2.147f*(1-u))-SZ*1.604f)*Crest(u);
        }
        foreach(var p in claws.Pieces){
            if(p.Name is "Foot" or "Whirlwind"){
                for(int i=0;i<p.Path.Count;i++){
                    float t=p.StartAt+p.PathAt[i];
                    p.Path[i]+=Veer(1-(t-.72f)/.26f)+Veer((t-1.08f)/.45f);
                }
            }else if(p.Name.StartsWith("Stoop "))p.Origin+=Veer(1-(p.Name[^1]-'0'+.5f)/5);
            else if(p.Name.StartsWith("Climb "))p.Origin+=Veer((p.Name[^1]-'0'+.5f)/6);
        }
        int m=c.Marks[0],id=c.Who.Id;
        var f=DrillFloor(c,2.316f);
        claws.Pieces.Single(p=>p.Name=="Foot").Scale=.846f;
        var q=BirdVoice(c);var x=SZ.Cross(HcCam(c));
        for(int i=0;i<3;i++){
            var spiral=f.Add("Ankle wind",Shape.Torus,q-SZ*.964f,1.735f,1.735f,Squall,Surface.Mint,new(17,8,0));
            spiral.Thickness=.093f;
            Brief(spiral,.009f+i*.065f,.471f);
            spiral.Travel=SZ*1.654f;spiral.GrowTo=.058f;
        }
        int head=f.Pieces.Count;
        OverWings(f,head);
        DustDown(f,q,x,1.612f,Squall,7);
        Brief(f.Light("Lift",q,2.943f,ThunderIce,Surface.Starburst,.917f),1.574f,.377f);
        return go;
    }

    float CrackedCry(Casting c){
        float go=F10BlindingScreech(c);
        var cry=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Throat"));
        var f=DrillFloor(c,2.264f);var state=HarpyStudy!;
        int m=c.Marks[0],id=c.Who.Id;
        var x=SZ.Cross(HcCam(c));var mouth=BirdVoice(c);
        if(state.Resist)cry.Pieces.RemoveAll(p=>p.Name.StartsWith("Blindfold ")||p.Name.StartsWith("Dark "));
        foreach(var p in cry.Pieces){
            if(p.Name=="Throat")p.Origin=mouth;
            if(p.Name.StartsWith("Screech ")||p.Name.StartsWith("Wave ")){
                var j=p.Name[^1]-'0';
                var face=p.Path[^1];
                p.Path.Clear();
                for(int k=0;k<=12;k++){
                    float u=k/12f;
                    p.Path.Add(mouth.Lerp(face,u)+(HcCam(c)*3.602f-SZ*.492f)*Crest(u));
                }
                p.Lavish=false;
                p.StartAt=.351f+.109f*j;p.Duration=.272f;p.GrowTo=3.087f;
            }
        }
        for(int i=-1;i<=1;i++)
            DenTrail(f,mouth+x*i*1.392f+SZ*.959f,mouth,x*i*.441f,HarpyRose,.042f+i*.032f,.421f,.852f);
        int first=f.Pieces.Count;
        OverWings(f,first);
        if(!state.Off){
            int post=f.Pieces.Count;
            OverWings(f,post);
            DenTrail(f,HcChest(c,id)+HcCam(c)*.4f,HcChest(c,m)+HcCam(c)*.4f,SZ*1.175f,MoonRot,1.141f,.372f,1.436f);
        }
        Slivers(f,HcCrown(c,m)-SZ*.347f,x,1.33f,9,WhiteEdge,1.045f);
        return go;
    }

    float DoubleComb(Casting c){
        float go=F10QuillStorm(c);
        var comb=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Twig bar"));
        var f=DrillFloor(c,2.449f);var x=SZ.Cross(HcCam(c));
        foreach(var p in comb.Pieces.Where(p=>p.Name=="Bar"||p.Name.StartsWith("Quill "))){
            for(int j=0;j<8;j++)if(j is 0 or 1 or 3 or 4 or 7)p.Path[j]+=SZ*1.169f;
            p.Sizes.AddRange([(0,.024f),(.318f,1.001f),(1.45f,1),(1.678f,.013f)]);
        }
        comb.Pieces.RemoveAll(p=>p.Name.StartsWith("Vane ")||p.Name.StartsWith("Cross vane "));
        comb.Pieces.Single(p=>p.Name=="Twig bar").Width=.097f;
        foreach(int m in c.Marks){
            var support=comb.Pieces.Single(p=>p.Name=="Quill "+m);
            for(int i=0;i<7;i++){
                var a=support.Origin+SZ*(.457f+i*.136f);
                foreach(int s in new[]{-1,1}){
                    var tip=a+x*s*(.216f+.307f*Crest(i/7f))+SZ*.358f;
                    var barb=comb.Limb("Flight barb",a,tip,.181f,s<0?GaleIndigo:ThunderIce,Surface.Ivory,kind:Shape.Cone);
                    On(HcGrow(barb,.084f+.019f*i,.104f,1.681f),support);
                }
            }
            var nib=comb.Pieces.Single(p=>p.Name=="Nib "+m);
            nib.Colour=LionGold;nib.Width=.532f;
            var q=HcFoot(c,m)+SZ*2.393f+HcCam(c)*.712f;
            DenTrail(f,BirdVoice(c),q,SZ*1.071f,ThunderIce,.012f,.276f,1.351f);
            FuryReaction(c,m,1.35f,.1f);
            DustDown(f,q,x,1.714f,SteelBlue,11);
            Brief(f.Light("Moult",q,2.536f,ThunderIce,Surface.Corona,.968f),1.651f,.318f);
        }
        return go;
    }

    float SleetLine(Casting c){
        var go=F10HcHail(c);
        var hail=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Hailstone 0"));
        foreach(var p in hail.Pieces){
            if(p.Name.StartsWith("Ice ")||p.Name.StartsWith("Knob ")){
                p.Surface=Surface.Ivory;p.Colour=p.Name.StartsWith("Knob ")?AquaEdge:ThunderIce;
            }
            if(p.Name.StartsWith("Frost patch ")){
                p.Scale=1.676f;p.Lavish=false;p.Alpha=.839f;
            }
        }
        var f=DrillFloor(c,2.237f);
        foreach(var crystal in hail.Pieces.Where(p=>p.Name.StartsWith("Hailstone ")).ToArray()){
            var edge=On(hail.Light("Ice rim",crystal.Origin,.787f,ThunderIce,Surface.Corona,.916f),crystal);
            HcSpan(edge,crystal.StartAt,1.53f,.337f);
            On(HcGrow(hail.Limb("Facet",crystal.Origin-SZ*.224f,crystal.Origin+SZ*.291f,.287f,WhiteEdge,Surface.Mint,kind:Shape.Cone),crystal.StartAt,.082f,1.534f),crystal);
        }
        var x=SZ.Cross(HcCam(c));
        for(int j=-1;j<=1;j+=2)DenTrail(f,BirdVoice(c)+x*j*1.624f,HcFrame(c).Hand,SZ*.713f,ThunderIce,.007f,.35f,1.229f);
        return go;
    }

    float CuttingSqualls(Casting c){
        c.Beats(.446f,.968f,1.761f,2.713f);
        var f=DrillFloor(c,2.813f);var n=HcCam(c);var x=SZ.Cross(n);
        var home=BirdVoice(c);
        foreach(int s in new[]{-1,1}){
            var d=x*s;
            var start=home+d*1.481f;
            var edge=d*4.066f+SZ*.713f+n*1.805f;
            var tint=s<0?ThunderIce:new Color("ffac3d");
            var split=HcBend(start,edge,d*2.178f+SZ*.822f);
            DenTrail(f,start,edge,d*2.178f+SZ*.822f,tint,.03f,.691f,1.431f);
            HcWake(f,"Shear",split,.03f,.691f,12,1.548f,tint,GaleIndigo);
            // Each funnel winds along its own horizontal axis before they pass through one another.
            Vector3 Route(float t){
                float z=Ease(t,1.171f,2.022f);
                return edge-d*8.47f*z+n*(-1.794f+1.881f*MathF.Cos(z*6.284f))+SZ*(.117f*MathF.Cos(t*9));
            }
            var wind=HcTour(f,"Eddy",t=>Route(t+.527f),.527f,2.319f);
            wind.Sizes.AddRange([(0,.018f),(.367f,.853f),(1.037f,1.094f),(1.752f,.022f)]);
            HcSpin(wind,d,12);
            for(int i=0;i<3;i++){
                Vector3 Curl(float u)=>Route(.527f)+d*(2.53f*u-1.311f)+
                    (n*MathF.Cos(6*u+2.094f*i)+SZ*MathF.Sin(6*u+2.094f*i))*(.214f+u*1.042f);
                for(int j=0;j<15;j++){
                    var a=Curl(j/15f);var b=Curl((j+1)/15f);
                    On(HcGrow(f.Limb("Curl",a,b,.138f+.009f*j,i==2?WhiteEdge:tint,Surface.Mint),.546f+.019f*j,.104f,2.316f),wind);
                }
            }
            for(int j=0;j<15;j++){
                var at=.786f+j*.083f;var q=Route(at) with{Z=.159f};
                var dust=Brief(f.Light("Chaff",q,1.524f,new Color("c09963"),Surface.Smoke,.553f),at,.438f);
                dust.Travel=SZ*.616f-d*.872f;
                dust.GrowTo=1.687f;dust.Blend=Blend.Alpha;
            }
            Brief(f.Streak("Cut",d*3.361f+SZ*.316f+n*1.486f,-d*3.394f+SZ*.54f-n*1.003f,.693f,tint,.843f,Surface.Slipstream),1.497f,.256f);
        }
        foreach(int m in c.Marks){
            var q=HcFoot(c,m)+SZ*.287f;
            HcBurst(c,HcWorld(m),1.6f,3.8f,12);
            Brief(f.Floor("Swath",q,3.284f,WhiteEdge,Surface.Wave,.921f),1.59f,.497f);
        }
        return .915f;
    }

    float Sliptube(Casting c){
        c.Beats(.643f,.954f,1.796f,2.896f);
        var f=DrillFloor(c,2.896f);var n=HcCam(c);var x=SZ.Cross(n);
        var state=HarpyStudy!;int m=c.Marks[0],id=c.Who.Id;
        var src=BirdVoice(c);var end=HcChest(c,m);var d=(end-src).Normalized();
        var side=d.Cross(SZ).Normalized();var top=d.Cross(side);
        HcCharge(f,c,src,AquaEdge,ThunderIce,.941f);
        Vector3 Stream(float u)=>src.Lerp(end,u)+n*(.91f+3.271f*Ease(u,.273f,.687f))*Crest(u);
        for(int i=0;i<7;i++){
            int rib=i;
            Vector3 Flow(float u){
                float a=rib*MathF.Tau/7+u*3.737f;
                return Stream(u)+(top*MathF.Cos(a)+side*MathF.Sin(a))*(1-u)*(1.071f+.201f*MathF.Sin(u*8));
            }
            for(int j=0;j<16;j++){
                float l=j/16f;float at=.527f+l*1.04f;
                var ridge=f.Limb("Flute",Flow(l),Flow(l+.064f),.161f-.088f*l,i%2==0?Squall:ThunderIce,Surface.Mint);
                if(i==0){
                    var fog=Brief(f.Light("Spindrift",Stream(l),2.721f-1.829f*l,AquaEdge,Surface.Smoke,.396f),at,.732f);
                    fog.Travel=d*.849f;
                }
                HcGrow(ridge,at,.169f,1.687f+(1-l)*.39f,.145f);
            }
            DenTrail(f,src+(Flow(0)-src)*1.761f,Flow(0),SZ*.633f,ThunderIce,.042f+i*.03f,.497f,.937f);
        }
        for(int j=0;j<5;j++){
            var ring=f.Add("Pulse",Shape.Torus,src,1.403f,1.403f,WhiteEdge,Surface.Mint,Aim(d)+new Vector3(90,0,0));
            ring.Thickness=.114f;
            Brief(ring,.69f+j*.117f,.936f-.093f*j);
            for(int k=0;k<=12;k++)ring.Path.Add(Stream(k/12f));
            ring.GrowTo=.027f;
        }
        var recoil=Figures[m];var position=recoil.Position;
        var push=recoil.CreateTween();
        push.TweenMethod(Callable.From<float>(dt=>{
            float t=c.Clock.Map(dt);
            recoil.Position=position+c.Facing*(.851f*Ease(t,1.579f,1.752f)*(1-Ease(t,1.846f,2.151f)));
        }),0f,c.Clock.Real(2.195f),c.Clock.Real(2.195f));
        push.TweenCallback(Callable.From(()=>recoil.Position=position));
        Brief(f.Light("Skewer",end,4.347f,ThunderIce,Surface.Starburst,.934f),1.554f,.296f);
        HcBurst(c,HcWorld(m),1.6f,4.104f,12);
        var head=f.Pieces.Count;
        OverWings(f,head);
        if(!state.Off)DenTrail(f,end,src,n*3.459f-SZ*.622f,LionGold,1.751f,.364f,1.487f);
        head=f.Pieces.Count;
        var crown=HcCrown(c,id);
        if(!state.Off&&state.Awake){
            Brief(f.Light("More",HcChest(c,id)+n*.57f,1.522f,LionGold,Surface.Starburst,.928f),2.082f,.297f);
        }
        OverWings(f,head);
        return .754f;
    }

    float RakingFan(Casting c){
        c.Beats(.569f,.776f,1.77f,2.755f);
        var f=DrillFloor(c,2.755f);var n=HcCam(c);var x=SZ.Cross(n);var src=BirdVoice(c);
        foreach(int m in c.Marks){
            bool peel=!HarpyStudy!.Off&&(!HarpyStudy.Resist||m==c.Marks[0]);
            var q=HcChest(c,m);var end=peel?1.269f:2.651f;
            if(!HarpyStudy.Off){
                HcGrow(f.Ovoid("Film",q,SZ,1.974f,2.846f,AquaEdge,Surface.Veil,.403f),.022f,.11f,end,.093f);
                if(peel){
                    Slivers(f,q,x,1.984f,10,AquaEdge,1.225f,.291f);
                    Brief(f.Light("Breach",q,3.875f,AquaEdge,Surface.Starburst,.951f),1.211f,.216f);
                }
            }
            int s=m==c.Marks[0]?-1:1;
            // Eight pinions grow outward from the shoulder. The low barb flies ahead.
            for(int j=0;j<8;j++){
                bool lead=j==0;
                var root=src+x*s*(.421f+.326f*j)+SZ*(.453f+.634f*Crest(j/8f));
                var d=(x*s*(j+.68f)+SZ*(6-j)).Normalized();
                var b=n.Cross(d);
                float at=.056f+.039f*j,go=lead?.78f:1.087f+.016f*j,hit=lead?1.242f:1.549f+.012f*j;
                var land=q+x*s*(j-3)*.191f+SZ*(lead?0:(j-4)*.161f);
                var arch=x*s*(lead?1.198f:.773f)+SZ*(lead?.366f:.991f);
                var path=HcBend(root,land,arch);
                var quill=HcRide(f,"Vane",path,at,go,hit-go);
                quill.Sizes.AddRange([(0,.026f),(.288f,1),(hit-at-.02f,1),(hit-at+.167f,.017f)]);
                quill.Animate=(p,t)=>{
                    var size=p.Node.Scale;
                    var u=Ease(t+at,go-.116f,hit);
                    p.Node.Basis=new Basis(n,s*1.931f*u);
                    p.Node.Scale=size;
                };
                On(HcGrow(f.Limb("Quill",root-d*.48f,root+d*1.413f,.132f,lead?LionGold:WhiteEdge,Surface.Ivory),at,.073f,hit+.159f),quill);
                for(int k=0;k<6;k++){
                    var a=root+d*(.204f*k-.171f);
                    float span=.271f-.026f*k;
                    foreach(int r in new[]{-1,1})
                        On(HcGrow(f.Limb("Blade",a,a+d*.418f+b*span*r,.222f,lead?LionGold:r==s?GaleIndigo:Squall,Surface.Ivory,kind:Shape.Cone),at+.04f+k*.019f,.075f,hit+.163f),quill);
                }
                if(lead)DustDown(f,land,x*s,hit,LionGold,5);
                if(j%2==0)HcWake(f,"Shed",path,go,hit-go,6,.61f,lead?LionGold:Squall,GaleIndigo);
            }
            DustDown(f,q,x*s,1.608f,Squall,10);
            HcBurst(c,HcWorld(m),1.6f,4.26f,13);
            Brief(f.Streak("Raze",q-x*s*1.714f+SZ*.761f,q+x*s*1.964f-SZ*.573f,.845f,WhiteEdge,.967f),1.568f,.259f);
        }
        return .78f;
    }

    static void GaleArc(Sculpt f,Vector3 src,Vector3 tgt,Vector3 x,float at,float dur,Color col,int seed){
        Vector3 last=src;
        for(int i=1;i<=14;i++){
            Vector3 next=src.Lerp(tgt,i/14f)+x*(i==14?0:.426f*MathF.Sin(13.9f*i+seed));
            var p=f.Streak("Fork",last,next,.369f,col,.978f);
            Brief(p,at+.006f*i,dur);
            p.FlashEvery=.088f;p.FlashOn=.067f;
            if(i%4==2)Brief(f.Streak("Branch",last,next+x*MathF.Sin(seed+4*i)*.913f,.159f,col,.787f),at+.006f*i,dur*.704f);
            last=next;
        }
    }

    float ThunderGuide(Casting c){
        c.Beats(.586f,.839f,1.81f,2.943f);
        var f=DrillFloor(c,2.943f);var n=HcCam(c);var x=SZ.Cross(n);
        var src=BirdVoice(c);var state=HarpyStudy!;
        int friend=state.Off?state.Allies[^1]:state.Allies[0];
        foreach(int m in c.Marks){
            int s=m==c.Marks[0]?-1:1;
            var vane=src;
            for(int j=0;j<6;j++){
                float t=.047f+j*.093f;
                var tip=src+x*s*(.624f+.298f*j)+SZ*(.186f+.585f*Crest(j/6f));
                Brief(f.Light("Runner",tip,1.167f,LionGold,Surface.Starburst,.931f),t,.584f);
                Brief(f.Streak("Lead",vane,tip,.332f,ThunderIce,.971f),t,.464f);
                vane=tip;
            }
            var cloud=HcFoot(c,m)+n*.856f+SZ*3.416f;
            DenTrail(f,vane,cloud,SZ*1.544f+x*s*.82f,LionGold,.714f,.578f,1.361f);
            HcGrow(f.Light("Thunderhead",cloud,2.94f,LionGold,Surface.Corona,.853f),1.071f,.356f,1.907f,.336f);
            for(int i=0;i<6;i++){
                var q=cloud+SpScatter(i,.919f);
                var puff=Brief(f.Light("Storm",q,1.841f,new Color("5f9c98"),Surface.Smoke,.611f),1.133f+.023f*i,.795f);
                puff.Blend=Blend.Alpha;puff.Travel=x*.446f*s;
            }
            GaleArc(f,cloud,HcChest(c,m),x,1.491f,.247f,ThunderIce,7*s);
            GaleArc(f,cloud,HcFoot(c,m),x,1.549f,.161f,LionGold,s);
            Brief(f.Light("Return stroke",HcChest(c,m),3.521f,WhiteEdge,Surface.Starburst,.96f),1.553f,.274f);
            HcBurst(c,HcWorld(m),1.6f,4.487f,12);
        }
        var target=HcChest(c,friend);
        var top=n*3.442f+SZ*1.831f;
        foreach(int m in c.Marks)DenTrail(f,n*.856f+SZ*3.416f+HcFoot(c,m),top,SZ*.716f,WhiteEdge,1.721f,.241f,.921f);
        GaleArc(f,top,target,x,1.954f,.289f,LionGold,3);
        var p=HcChest(c,friend)+n*.51f;
        HcGrow(f.Light("Thunder kept",p,1.67f,LionGold,Surface.Corona,.84f),2.161f,.137f,2.697f,.23f);
        Slivers(f,p,x,1.137f,7,LionGold,2.161f,.146f);
        return .732f;
    }

    float CopperPeal(Casting c){
        c.Beats(.693f,1.224f,1.88f,2.863f);
        var f=DrillFloor(c,2.916f);var m=c.Marks[0];var n=HcCam(c);var x=SZ.Cross(n);
        var src=BirdVoice(c);var q=HcChest(c,m)+SZ*.361f+n*.244f;
        var copper=new Color("ec762a");var shadow=new Color("712333");
        DenTrail(f,src,q,SZ*.637f,HarpyRose,.041f,.429f,1.42f);
        HcGrow(f.Light("Hum",q,3.869f,HarpyRose,Surface.Corona,.843f),.388f,.433f,1.797f);
        for(int j=0;j<6;j++){
            var d=x.Rotated(SZ,j*MathF.Tau/6+.241f);
            var tangent=d.Cross(SZ);var point=q+d*1.133f-SZ*1.033f;
            var lid=f.Hub("Reed",point);
            lid.Hinge=tangent;
            lid.Turn.AddRange([(0,57),(.463f,32),(.819f,-16),(1.037f,21),(1.224f,-19),(1.357f,8),(1.481f,-22),(1.583f,-8),(1.626f,-18),(1.936f,113)]);
            lid.Sizes.AddRange([(0,.012f),(.438f,.023f),(.752f,1),(1.723f,1),(2.125f,.019f)]);
            lid.Path.AddRange([point,point,point+d*1.442f+SZ*1.225f,point+d*2.193f]);
            lid.PathAt.AddRange([0,1.605f,1.871f,2.082f]);
            Piece Set(Piece p)=>On(HcSpan(p,.402f,2.126f),lid);
            Set(f.Limb("Brass pin",point-tangent*.479f,point+tangent*.479f,.231f,shadow,Surface.Bronze));
            Set(f.Limb("Tongue",point,point+SZ*2.147f,.492f,copper,Surface.Bronze));
            Set(f.Ovoid("Rivet",point+d*.238f+SZ*.423f,d,.273f,.156f,LionGold,Surface.Mint));
            for(int k=0;k<2;k++){
                var a=point+SZ*.771f+tangent*(k==0?-.263f:.263f);
                Set(f.Limb("Trim",a,a+SZ*1.132f,.116f,LionGold,Surface.Mint));
                Set(f.Limb("Hook",a+SZ*1.132f,point+SZ*2.319f-d*.279f,.174f,copper,Surface.Bronze));
            }
            Brief(f.Streak("Toll",point,point+SZ*2.018f,.266f,LionGold,.87f),1.258f+.041f*j,.31f);
            Slivers(f,point+d*1.29f+SZ*1.162f,d,1.015f,5,copper,1.878f,.248f);
        }
        foreach(float t in new[]{.812f,1.217f,1.465f,1.589f}){
            var ring=f.Add("Compression",Shape.Torus,q,.491f,.491f,HarpyRose,Surface.Mint,new(11,6,0));
            ring.Thickness=.116f;Brief(ring,t,.378f);ring.GrowTo=t>1.56f?6.337f:2.421f;
        }
        Brief(f.Light("Blast",q,5.368f,WhiteEdge,Surface.Starburst,.973f),1.553f,.337f);
        HcBurst(c,HcWorld(m),1.6f,4.86f,19);
        return .45f;
    }
}
