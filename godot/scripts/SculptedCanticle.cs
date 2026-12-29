using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record SirenCase(string Mode,bool Awake,int Ward,int Foe){
        public bool Off=>Mode=="off";
    }
    public SirenCase? SirenStudy;
    static readonly Color SeaFoam=new("87fadb"),ShellRose=new("fa7068"),Tarnished=new("482950");

    float PinkPearl(Casting c)
    {
        var go=F17HcStormPearl(c);
        var stage=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Pearl body"));
        var bead=stage.Pieces.Single(p=>p.Name=="Pearl");
        var bud=stage.Hub("Cup",bead.Origin);
        bud.Sizes.AddRange([(0,.022f),(.27f,1.671f),(.411f,1.823f),(.619f,.012f)]);
        bead.Scale=1.563f;
        var bend=HcCam(c)*1.663f-SZ*.641f;
        for(int j=2;j<bead.Path.Count;j++){
            float u=(j-1f)/(bead.Path.Count-2);
            bead.Path[j]+=bend*Crest(u);
        }
        foreach(var part in stage.Pieces){
            if(part.Name.StartsWith("Pearl wake "))part.Origin+=bend*Crest((part.Name[^1]-'0'+.5f)/6);
            if(part.Name.StartsWith("Prong ")||part.Name=="Coral stem"){
                part.Parent=bud;part.Colour=ShellRose;part.Lavish=false;
            }
            if(part.Name.StartsWith("Fork ")){part.Lavish=false;part.Width=.292f;part.Surface=Surface.Mint;
                part.FlashEvery=0;part.Duration=.478f;part.Colour=new Color("6e32f4");
                part.Origin=HcChest(c,c.Marks[0])+((part.Origin-HcChest(c,c.Marks[0]))*new Vector3(1.521f,1.521f,1));
                part.Height*=1.328f;}
            if(part.Name.StartsWith("Pearl half ")){part.Scale=1.819f;part.Colour=ShellRose;part.Surface=Surface.Mint;}
        }
        var f=DrillFloor(c,1.723f);
        Brief(f.Light("Shed",bead.Origin,2.866f,ShellRose,Surface.Corona,.94f),.441f,.316f);
        return go;
    }

    float AnthemShell(Casting c)
    {
        float go=F17SirenSong(c);var f=DrillFloor(c,2.153f);
        var shell=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Tip"));
        foreach(var ring in shell.Pieces.Where(p=>p.Name.StartsWith("Song "))){
            ring.Lavish=false;ring.Thickness=.103f;ring.GrowTo=5.341f;
            ring.Travel=SX*4.373f;ring.Duration=.644f;
            ring.StartAt-=.177f;
        }
        var n=HcCam(c);var x=SZ.Cross(n);
        foreach(var m in c.Marks){
            // The song settles as one warm pearl in each breast.
            var p=HcChest(c,m)+n*.47f;
            HcGrow(f.Ovoid("Song pearl",p,n,.43f,.34f,ShellRose,Surface.Mint),1.064f,.173f,2.057f);
            HcGrow(f.Light("Pearl light",p,1.94f,LionGold,Surface.Corona,.81f),1.096f,.171f,2.074f,.24f);
            Brief(f.Floor("Song lands",HcFoot(c,m)+SZ*.07f,2.93f,LionGold,Surface.Wave,.83f),1.077f,.473f,.16f);
        }
        return go;
    }

    float KelpWound(Casting c)
    {
        float go=F17KelpBalm(c);
        var f=DrillFloor(c,2.294f);var state=SirenStudy!;
        foreach(var stage in c.Stages.Where(s=>s.Pieces.Any(p=>p.Name=="Balm"))){
            stage.Tone=null;
            foreach(var part in stage.Pieces){
                if(part.Name.StartsWith("Frond ")||part.Name.StartsWith("Float ")){
                    part.Lavish=false;
                    if(part.Name.StartsWith("Frond ")){
                        part.Width*=1.838f;part.Colour=new Color("4ac66c");part.Surface=Surface.Mint;
                    }else{part.Scale=1.363f;part.Colour=LionGold;}
                    if(part.Name.StartsWith("Float light"))continue;
                    part.Sizes.AddRange([(part.Duration-.119f,1),(part.Duration,.042f)]);
                    part.Travel=-SZ*.099f;
                }
            }
        }
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            Brief(f.Floor("Weed bed",foot+SZ*.06f,2.735f,SeaFoam,Surface.Wave,.82f),.032f,1.934f,.19f);
            if(!(state.Off&&state.Ward==m))GreenRise(f,c,m,1.06f);
        }
        return go;
    }

    float GlassChoir(Casting c)
    {
        float go=F17HcChimes(c);var f=DrillFloor(c,2.282f);var state=SirenStudy!;
        var chimes=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Chimes"));
        var rail=chimes.Pieces.First(p=>p.Name=="Chimes");
        rail.Sizes.Clear();
        rail.Sizes.AddRange([(0,.024f),(.34f,1.459f),(1.377f,1.459f),(1.721f,.019f)]);
        DenTrail(f,HcChest(c,c.Who.Id),rail.Origin,SZ*1.296f,WhiteEdge,.002f,.287f,1.223f);
        foreach(var p in chimes.Pieces){
            if(p.Name.StartsWith("Tube ")||p.Name.StartsWith("Rung "))p.Lavish=false;
            if(p.Name.StartsWith("Note ")){
                p.Thickness=.071f;
                if(p.Path.Count==3){
                    p.Path[0]=rail.Origin+(p.Path[0]-rail.Origin)*1.459f;
                    p.Path[1]=(p.Path[0]+p.Path[2])*.5f;
                }
            }
        }
        if(state.Off)chimes.Pieces.RemoveAll(p=>p.Name.StartsWith("Dark drop ")||p.Name.StartsWith("Splash "));
        var x=SZ.Cross(HcCam(c));
        for(int i=-3;i<=3;i++){
            var a=rail.Origin+x*(i*.389f);
            Slivers(f,a,x,1.331f,4,i%2==0?WhiteEdge:AquaEdge,1.442f+.041f*i,.159f);
            Brief(f.Light("Recall",a,1.462f,AquaEdge,Surface.Starburst,.823f),1.449f+.041f*i,.316f);
        }
        foreach(int m in c.Marks){
            if(!state.Off){
                // Separate burdens from the sounding tubes. Keep a single blocked heal
                // on the wolf, a toxin on the singer and two motes on the middle ally.
                var a=HcChest(c,m)+HcCam(c)*.637f;
                HcGrow(f.Ovoid("Burden",a,SZ,.507f,.677f,Tarnished,Surface.Ivory),.013f,.078f,1.025f);Slivers(f,a,x,1.1f,6,Tarnished,1.03f,.13f);

            }
            GreenRise(f,c,m,1.113f);
        }
        return go;
    }

    float SurfVoices(Casting c)
    {
        float go=F17HcSurfDance(c);
        var f=DrillFloor(c,2.245f);var state=SirenStudy!;
        var song=c.Stages.First(s=>s.Pieces.Any(p=>p.Name.StartsWith("Wavelet ")));
        song.Tone=null;
        foreach(var part in song.Pieces.Where(p=>p.Name.StartsWith("Note "))){
            if(part.Path.Count>0)part.Scale=1.231f;
            else{part.Colour=LionGold;part.Surface=Surface.Mint;}
        }
        foreach(int m in c.Marks){
            if(!(state.Off&&m==state.Ward))GreenRise(f,c,m,1.05f);
            Slivers(f,HcCrown(c,m),HcCam(c),.877f,6,LionGold,1.391f,.143f);
        }
        return go;
    }

    float BrineCouplet(Casting c)
    {
        c.Beats(.502f,.738f,1.794f,2.888f);
        var f=DrillFloor(c,2.888f);var n=HcCam(c);var x=SZ.Cross(n);
        var src=HcChest(c,c.Who.Id);
        for(int i=0;i<2;i++){
            float at=.223f+i*.419f;
            var a=src+x*(i==0?-.639f:.639f);
            var tint=i==0?ShellRose:SeaFoam;
            Brief(f.Light("Sing",a,2.226f,tint,Surface.Corona,.852f),at-.167f,.604f);
            var start=x*(-3.011f)+SZ*(1.103f+i*.346f);
            DenTrail(f,a,start,SZ*(.838f+i*.412f),tint,at-.182f,.462f);
            // Two colored fronts roll in from the singer. Break the crest into thin foamy bands.
            for(int j=0;j<5;j++){
                var edge=n*(j-2)*.644f;
                Vector3 Curl(float u)=>start+edge+x*u*6.908f+SZ*MathF.Sin(6*u+j*.456f)*.384f;
                for(int k=0;k<18;k++){
                    float u=k/18f;
                    var strip=f.Limb("Stripe",Curl(u),Curl(u+.057f),j==2?.243f:.111f,j==0?WhiteEdge:tint,Surface.Mint);
                    HcGrow(strip,at+.264f+u*.692f,.084f,at+.551f+u*.69f,.172f);
                    if(k%3==0)Brief(f.Light("Crest",Curl(u),1.076f,tint,Surface.Smoke,.541f),at+.286f+u*.696f,.372f).Travel=SZ*.556f;
                }
            }
        }
        foreach(int m in c.Marks){
            int count=SirenStudy!.Off?0:m==c.Who.Id?0:m==SirenStudy.Ward?3:1;
            for(int j=0;j<count;j++){
                var q=HcChest(c,m)+HcCam(c)*.52f+x*((j-(count-1)*.5f)*.44f)+SZ*(.21f*(j%2)-.12f);
                float at=j==2?2.761f:.965f+.478f*j;
                var curse=f.Ovoid("Salt",q,SZ,.41f,.56f,Tarnished,Surface.Runestone);
                HcGrow(curse,.021f,.091f,j==2?at:at+.426f);
                if(j==2)continue;
                curse.Path.AddRange([q,q,q+SZ*.746f+x*.343f,q+x*.727f-SZ*.467f]);
                curse.PathAt.AddRange([0,at-.021f,at+.163f,at+.386f]);
                Slivers(f,q+SZ*.51f,x,1.136f,5,Tarnished,at+.204f,.213f);
            }
            if(count==0)continue;
            var p=HcChest(c,m);
            for(int j=0;j<Math.Min(2,count);j++){
                Brief(f.Light("Lift",p+x*.42f*j,2.821f,Vow,Surface.Corona,.934f),1.564f+j*.088f,.472f).Travel=SZ*.891f;
            }
            GreenRise(f,c,m,1.6f);
        }
        return .672f;
    }

    float PumpReef(Casting c){
        c.Beats(.625f,.987f,1.787f,3.15f);
        var f=DrillFloor(c,3.169f);var n=HcCam(c);var x=SZ.Cross(n);
        var stone=-n*2.988f+SZ*.105f;var pump=stone+SZ*1.213f;
        DenTrail(f,HcFrame(c).Hand,stone,SZ*1.347f,SeaFoam,.016f,.311f,1.266f);
        Brief(f.Floor("Spawning",stone,3.585f,SeaFoam,Surface.Wave,.917f),.218f,2.184f,.245f);
        var bed=f.Hub("Polyp",stone);
        bed.Sizes.AddRange([(0,.018f),(.287f,.025f),(.728f,1.138f),(1.029f,.887f),(1.374f,1.21f),(1.629f,.819f),(1.854f,1.023f),(2.223f,.018f)]);
        for(int j=0;j<7;j++){
            var d=x.Rotated(SZ,j*.8976f);
            var knee=stone+d*.785f+SZ*.678f;
            var tip=pump+d*.575f+SZ*.388f;
            On(f.Limb("Column",stone+d*.422f,knee,.436f,ShellRose,Surface.Ivory),bed);
            On(f.Limb("Finger",knee,tip,.257f,new Color("da374b"),Surface.Ivory),bed);
            On(f.Ovoid("Pore",tip,SZ,.396f,.418f,WhiteEdge,Surface.Bronze),bed);
            On(f.Ovoid("Outgrowth",knee+.165f*d,SZ,.228f,.362f,WhiteEdge,Surface.Ivory),bed);
        }
        On(f.Ovoid("Bladder",pump,SZ,1.382f,1.531f,SeaFoam,Surface.Mint),bed);
        On(f.Light("Bile",pump,2.473f,SeaFoam,Surface.Corona,.718f),bed);
        foreach(int m in c.Marks){
            bool torn=SirenStudy!.Ward==m;
            var chest=HcChest(c,m);var curve=HcBend(pump,chest,SZ*.971f);
            for(int i=0;i<12;i++){
                float u=i/12f;
                var hose=f.Limb("Vein",curve(u),curve(u+.084f),.187f,SeaFoam,Surface.Veil,.686f);
                HcGrow(hose,.718f+.606f*u,.087f,1.924f-.227f*u,.108f);
            }
            for(int i=0;i<3;i++)DenTrail(f,pump,chest,SZ*.971f,SeaFoam,.946f+.101f*i,.454f,.819f);
            float end=torn?2.118f:2.576f;
            HcGrow(f.Ovoid("Ward",chest,SZ,2.169f,2.879f,AquaEdge,Surface.Veil,.461f),1.552f,.178f,end,.081f);
            var first=f.Pieces.Count;
            foreach(var bar in f.Pieces.Skip(first))bar.Origin+=SZ*1.069f;
            if(!torn){
                // Show two ward ticks, then one, then intact expiry.
                var ticks=f.Pieces.Take(first).Where(p=>p.Name=="Duration").TakeLast(2).ToArray();
                if(ticks.Length==2)SpUntil(ticks[1],2.197f,.083f);
            }
            if(torn){
                DenTrail(f,HcChest(c,SirenStudy.Foe),chest,SZ*.447f,TornSeal,1.754f,.349f,1.04f);
                Slivers(f,chest,x,1.424f,12,AquaEdge,2.073f,.309f);
            }else{
                Brief(f.Light("Evaporate",chest,2.979f,SeaFoam,Surface.Corona,.79f),2.457f,.392f).Travel=SZ*.947f;
            }
        }
        return .885f;
    }

    float AirBelow(Casting c){
        c.Beats(.626f,.945f,1.839f,2.993f);
        int m=c.Marks[0];var f=DrillFloor(c,3.001f);
        var n=HcCam(c);var x=SZ.Cross(n);var foot=HcFoot(c,m)+SZ*.076f;
        DenTrail(f,HcFrame(c).Hand,foot,SZ*.687f,SeaFoam,.029f,.316f,1.127f);
        Brief(f.Floor("Under",foot,3.742f,DeepSea,Surface.Accretion,.971f),.156f,2.419f,.174f).SpinDegreesPerSecond=132;
        var chest=HcChest(c,m);
        for(int j=0;j<15;j++){
            float a=MathF.Tau*j/15;
            var d=x.Rotated(SZ,a);
            var basePoint=foot+d*1.167f;
            bool near=d.Dot(n)>.13f;
            var lip=basePoint+SZ*(2.28f+.297f*MathF.Sin(3*a));
            var sheet=f.Limb("Water sheet",basePoint,lip,.522f,j%2==0?AquaEdge:SeaFoam,Surface.Veil,near?.142f:.441f);
            sheet.Blend=Blend.Alpha;
            sheet.UvScroll=new(0,-2.143f);
            float at=.374f+.021f*j;
            sheet.StartAt=at;
            sheet.Path.AddRange([basePoint-SZ*2.687f,basePoint,basePoint,basePoint-SZ*2.685f]);
            sheet.PathAt.AddRange([0,1.139f-at,1.37f-at,1.748f-at+.111f*MathF.Sin(a)]);
            HcSpan(sheet,at,1.918f,.13f);
            var crest=f.Ovoid("Foam",lip,d,.151f,.204f,WhiteEdge,Surface.Ivory);
            crest.Path.AddRange(sheet.Path.Select(p=>p+lip-basePoint));crest.PathAt.AddRange(sheet.PathAt);
            HcSpan(crest,at,1.837f,.174f);
            var bubble=f.Ovoid("Air",foot+d*.639f,SZ,.193f,.219f,WhiteEdge,Surface.Mint);
            Brief(bubble,.189f+.023f*j,.892f,.05f);
            bubble.Travel=SZ*(.674f+j*.071f);bubble.GrowTo=1.381f;
        }
        // The patient's own skin stays in the death pose under the water.
        var drowned=new Color("071733").Worn(true);
        var shade=new StandardMaterial3D{
            Transparency=BaseMaterial3D.TransparencyEnum.Alpha,
            ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoColor=Colors.Transparent
        };
        var skins=Figures[m].GetChild<Node3D>(0).FindChildren("*","MeshInstance3D",true,false)
            .OfType<MeshInstance3D>().Select(mesh=>(mesh,prior:mesh.MaterialOverlay)).ToArray();
        foreach(var (mesh,_) in skins)mesh.MaterialOverlay=shade;
        void Lift(){
            foreach(var (mesh,prior) in skins)
                if(IsInstanceValid(mesh)&&mesh.MaterialOverlay==shade)mesh.MaterialOverlay=prior;
        }
        f.TreeExiting+=Lift;
        HcGrow(f.Hub("Submerge",foot),0,.01f,2.986f).Animate=(_,t)=>{
            shade.AlbedoColor=drowned with{A=.84f*Ease(t,.344f,.917f)*(1-Ease(t,1.441f,1.677f)) };
            if(t>=1.678f)Lift();
        };
        var breath=foot+SZ*1.754f;
        for(int j=0;j<7;j++){
            float t=1.091f+.055f*j;
            DenTrail(f,breath+x.Rotated(SZ,j*.898f)*1.445f+SZ*.696f,breath,SZ*.418f,WhiteEdge,t,1.604f-t,.814f);
        }
        Brief(f.Light("Breathe",breath,3.272f,WhiteEdge,Surface.Starburst,.759f),1.53f,.367f);
        Slivers(f,breath,x,2.121f,17,SeaFoam,1.581f,.198f);
        GreenRise(f,c,m,1.608f);
        HcGrow(f.Ovoid("Airshell",chest,SZ,2.237f,2.83f,AquaEdge,Surface.Veil,.471f),1.617f,.143f,2.836f);
        return .986f;
    }

    float DissonantCry(Casting c){
        c.Beats(.812f,1.146f,1.807f,2.863f);
        var f=DrillFloor(c,2.863f);var n=HcCam(c);var x=SZ.Cross(n);
        int source=SirenStudy!.Foe,ward=SirenStudy.Ward;
        var hurt=HcChest(c,ward);var foe=HcChest(c,source);var song=hurt+SZ*1.644f;
        HcGrow(f.Ovoid("Defense",hurt,SZ,2.028f,2.71f,AquaEdge,Surface.Veil,.494f),.012f,.079f,.554f,.055f);
        DenTrail(f,foe,hurt,SZ*.968f,TornSeal,.104f,.427f,1.06f);
        FuryReaction(c,ward,.531f,.068f);
        Slivers(f,hurt,x,1.81f,11,AquaEdge,.526f,.238f);
        DenTrail(f,HcFrame(c).Hand,song,SZ*.606f,SeaFoam,.543f,.354f,1.122f);
        foreach(int s in new[]{1,-1}){
            bool hostile=s>0;var hue=hostile?ShellRose:SeaFoam;
            var target=hostile?foe:hurt;
            var travel=HcBend(song,target,x*s*.852f+SZ*.431f);
            var note=HcRide(f,"Dissonance",travel,.68f,1.137f,.462f);
            HcSpin(note,n,s*2.692f);
            On(HcGrow(f.Light("Chord",song,1.886f,hue,Surface.Corona,.712f),.718f,.218f,1.761f),note);
            note.Sizes.AddRange([(0,.034f),(.297f,1.34f),(.897f,1.094f),(1.142f,.021f)]);
            for(int j=0;j<19;j++){
                Vector3 At(int i){
                    float t=i/18f;
                    return song+x*(t-.5f)*1.549f+SZ*s*(.212f+.457f*MathF.Sin(t*8)*Crest(t));
                }
                On(HcGrow(f.Limb("Harmonic",At(j),At(j+1),.146f,hue,Surface.Mint),.673f+.011f*j,.098f,1.784f),note);
            }
            HcWake(f,"Echo",travel,1.151f,.439f,7,.722f,hue,DeepSea);
            Brief(f.Light("Resolve",target,2.724f,hue,Surface.Corona,.816f),1.547f,.466f);
        }
        GreenRise(f,c,ward,1.6f);
        // The answering note shuts in the singer's throat.
        var throat=HcChest(c,source)+SZ*.61f+n*.43f;
        Brief(f.Light("Note dies",throat,1.83f,TornSeal,Surface.Corona,.87f),1.603f,.614f,.27f);
        Slivers(f,throat,x,1.117f,7,Tarnished,1.764f,.173f);
        return 1.121f;
    }
}
