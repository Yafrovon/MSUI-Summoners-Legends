using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public OrchardCase? SunStudy;

    void ScaleDust(Sculpt f,Vector3 foot,Vector3 d,float at,float width)
    {
        Slivers(f,foot+SZ*.092f,-d,width,7,new Color("bc7644"),at,.129f);
        var dust=Brief(f.Light("Dust",foot+SZ*.165f,width*1.242f,new Color("cc9567"),Surface.Smoke,.527f),at,.39f);
        dust.Travel=-d*width+SZ*.49f;dust.Blend=Blend.Alpha;dust.GrowTo=1.546f;
    }
    float RidgeRush(Casting c)
    {
        c.Beats(.329f,.56f,.939f,1.827f);
        float lead=F21CrestSnap(c);
        var r=c.Stages[0];
        var skull=r.Pieces.Single(p=>p.Name=="Lunge");
        var f=DogJaw(c,1.827f,out var tip);
        var d=W(K9Dir(c));var side=SZ.Cross(d);
        r.Tone=null;
        r.Rig=(_,_)=>{};
        foreach(var ridge in r.Pieces.Where(p=>p.Name.StartsWith("Ridge "))){
            ridge.Colour=DogBone;
            ridge.Scale=1.51f;
        }
        Slivers(f,HcChest(c,c.Marks[0]),-d,1.752f,10,DogBone,.83f,.131f);
        r.AimAfterMotion=true;
        skull.Animate=(p,t)=>{
            var q=tip()+SZ*.186f-d*.252f;
            var rest=new Vector3(q.Dot(d),q.Dot(side),q.Z);
            float reach=Ease(t,.203f,.416f)*(1-Ease(t,.491f,.624f));
            p.Node.Position=rest.Lerp(p.Origin-SX*.354f,reach);
            Seat(p,t,0,.159f,.483f,.683f,Basis.Identity.Scaled(Vector3.One*1.682f));
        };
        SocketLight(f,tip,.045f,.529f,MoonAmber);
        ScaleDust(f,HcFoot(c,c.Who.Id),d,.064f,1.284f);
        ScaleDust(f,-d*2.417f,d,.473f,1.515f);
        return lead;
    }
    float FeatherWind(Casting c)
    {
        float lead=F21HcGust(c);
        var f=DrillFloor(c,2.053f);
        var root=c.Stages[0].Pieces.First(p=>p.Name=="Feather 0").Origin;
        var d=W(K9Dir(c));
        DenTrail(f,HcChest(c,c.Who.Id)-d*1.446f,root,SZ*.409f,MoonAmber,.006f,.178f,1.117f);
        foreach(var feather in c.Stages[0].Pieces.Where(p=>p.Name.StartsWith("Feather ")))
            feather.Sizes.AddRange([(0,.014f),(.352f,1.246f),(.903f,1.246f),(1.191f,.015f)]);
        Slivers(f,root+SZ*.783f,d,1.629f,11,MoonAmber,1.012f,.145f);
        return lead;
    }
    float GougingTip(Casting c)
    {
        c.Beats(.511f,.768f,1.304f,2.177f);
        float lead=F21SickleClaw(c);
        var f=DrillFloor(c,2.177f);int m=c.Marks[0];
        var d=W(K9Dir(c));var side=SZ.Cross(d);
        ScaleDust(f,HcFoot(c,c.Who.Id),d,.044f,1.411f);
        DenTrail(f,-d*3.023f+SZ*.389f,side*1.251f,SZ*.243f,MoonAmber,.372f,.173f,1.234f);
        FuryReaction(c,m,1.18f,.112f);
        return lead;
    }
    float FirePrism(Casting c)
    {
        float lead=F21HcBurningGlass(c);
        var f=DrillFloor(c,2.05f);
        var glass=c.Stages[0].Pieces.Single(p=>p.Name=="Burning glass");
        var q=glass.Origin;var d=W(K9Dir(c));
        glass.Sizes.Clear();glass.Sizes.AddRange([(0,.001f),(.324f,1.899f),(1.139f,1.899f),(1.517f,.01f)]);
        DenTrail(f,q+SZ*3.161f-d*2.385f,q,SZ*.14f,LionGold,.014f,.233f,1.62f);
        Slivers(f,q,-d,1.718f,15,MoonAmber,1.32f,.115f);
        foreach(int m in c.Marks){
            FuryReaction(c,m,.83f,.059f);
        }
        return lead;
    }

    // Scale plates ride the flexion of the digit. The last ivory point
    // sweeps through the chest while the knuckle stays on the near side.
    static void SunTalon(Sculpt f,Vector3 anchor,Vector3 axis,Vector3 forward,Color ridge,
                         float born,float at,float lift,float gone,float span=1)
    {
        var joint=f.Hub("Heel",anchor);
        var normal=forward.Cross(axis).Normalized();
        joint.Animate=(p,t)=>{
            float angle=-1.444f+.413f*Ease(t,born,at-.124f)+1.096f*Ease(t,at-.127f,at+.014f)
                        +.703f*Ease(t,at,lift)-1.273f*Ease(t,lift,gone);
            Seat(p,t,born,at-.079f,lift,gone,new Basis(normal,angle).Scaled(Vector3.One*span));
        };
        Vector3 Tip(float u)=>anchor+forward*(1.229f*u)+axis*(u*u*.875f-.324f*u);
        On(f.Ovoid("Heel scale",anchor,forward,.529f,.704f,ridge,Surface.Bronze),joint);
        for(int i=0;i<6;i++){
            var a=Tip(i/6f);var b=Tip((i+1)/6f);
            On(f.Limb("Horn",a,b,.411f-i*.058f,i<2?MoonShade:DogBone,Surface.Ivory,kind:i==5?Shape.Cone:Shape.Cylinder),joint);
            On(f.Limb("Edge",a+axis*.114f,b+axis*.098f,.162f-i*.022f,ridge,Surface.Mint),joint);
        }
        for(int i=0;i<3;i++)On(f.Ovoid("Gold spur",Tip(.049f+i*.129f)-axis*.187f,axis,.219f,.418f,ridge,Surface.Bronze),joint);
    }
    float TripleRake(Casting c)
    {
        c.Beats(.673f,1.042f,1.784f,2.618f);
        var f=DrillFloor(c,2.618f);int m=c.Marks[0];var s=SunStudy!;
        int marks=s.Single?1:s.Resist?4:s.Off?0:3;
        int bonus=Math.Min(3,marks);
        var d=W(K9Dir(c));var x=SZ.Cross(HcCam(c));var q=HcChest(c,m);
        ScaleDust(f,HcFoot(c,c.Who.Id),d,.103f,1.215f);
        ScaleDust(f,-d*2.763f,d,.447f,1.964f);
        for(int j=0;j<marks;j++){
            var mark=HcChest(c,m)+HcCam(c)*.4f+x*(j-(marks-1)*.5f)*.36f;
            var color=new[]{MoonRed,MoonIce,MoonRot,MoonViolet}[j];
            if(j<bonus)DenTrail(f,mark,-d*1.627f+SZ*1.325f,x*(j-1)*.476f,color,.277f+.112f*j,.326f,.819f);
        }
        for(int j=-1;j<=1;j++){
            float at=1.43f+.23f*j;
            var line=q+x*(j*.574f)+HcCam(c)*.267f;
            var heel=line-d*1.373f+SZ*.731f;
            DenTrail(f,-d*2.478f+SZ*.495f,heel,-d*.475f,MoonAmber,at-.486f,.196f,1.136f);
            SunTalon(f,heel,-SZ,d,MoonAmber,at-.332f,at,at+.094f,at+.245f,1.256f);
            Brief(f.Streak("Rake",line+SZ*1.336f,line-SZ*.982f,.481f+.097f*bonus,MoonAmber,.974f),at-.053f,.348f);
            HcBurst(c,HcWorld(m),at,2.536f+.377f*bonus,6+2*bonus);
            if(j!=-1)FuryReaction(c,m,at,.076f+bonus*.016f);
            ScaleDust(f,HcFoot(c,m)+x*j*.457f,d,at+.093f,1.123f);
        }
        return .642f;
    }
    float ToeClamp(Casting c)
    {
        c.Beats(.739f,.983f,1.635f,2.547f);
        var f=DrillFloor(c,2.547f);int m=c.Marks[0];bool caught=!SunStudy!.Off;
        var d=W(K9Dir(c));var side=SZ.Cross(d);
        var q=HcChest(c,m);var heel=q-d*1.34f;
        ScaleDust(f,-d*2.733f,d,.437f,1.264f);
        DenTrail(f,-d*2.421f+SZ*.417f,heel+SZ*.876f,SZ*.948f,MoonIce,.369f,.401f,1.583f);
        var ankle=-d*2.498f+SZ*.643f;
        var knee=heel-d*.518f+SZ*.362f;
        HcGrow(f.Limb("Icy shank",ankle,knee,.399f,MoonShade,Surface.Runestone),.521f,.314f,1.973f,.229f);
        HcGrow(f.Limb("Tarsus",knee,heel-side*.591f,.352f,MoonIce,Surface.Mint),.681f,.194f,1.348f,.16f);
        HcGrow(f.Limb("Locked",knee,heel+SZ*.965f,.383f,MoonIce,Surface.Mint),1.171f,.119f,2.007f,.185f);
        HcGrow(f.Ovoid("Pivot",knee,SZ,.563f,.527f,WhiteEdge,Surface.Ivory),.694f,.141f,1.951f,.171f);
        SunTalon(f,heel-side*.591f,side,d,MoonIce,.513f,1.2f,1.244f,1.367f,1.343f);
        Brief(f.Streak("Sweep",q-side*1.632f,q+side*1.514f,.837f,MoonIce,.904f),1.132f,.269f);
        HcBurst(c,HcWorld(m),1.2f,2.736f,6);
        SunTalon(f,heel+SZ*.965f,-SZ,d,MoonIce,1.172f,1.426f,1.834f,2.018f,1.563f);
        Brief(f.Light("Catch",q,2.978f,MoonIce,Surface.Starburst,.912f),1.409f,.232f);
        FuryReaction(c,m,1.426f,.153f);
        Brief(f.Floor("Frozen",HcFoot(c,m)+SZ*.069f,3.473f,MoonIce,Surface.Fracture,.84f),1.44f,.711f);
        Slivers(f,q,side,2.317f,13,MoonIce,1.839f);
        return .698f;
    }
    float SkimCut(Casting c)
    {
        c.Beats(.768f,1.029f,1.477f,2.461f);
        var f=DrillFloor(c,2.461f);int m=c.Marks[0];
        var d=W(K9Dir(c));var side=d.Cross(SZ);var q=HcChest(c,m);
        bool low=!SunStudy!.Off;var tint=low?MoonRed:MoonAmber;
        var start=HcFoot(c,c.Who.Id);
        Vector3 Position(float u)=>start.Lerp(side*1.986f,u*u);
        for(int j=0;j<6;j++){
            float u=.1f+j*.165f;
            ScaleDust(f,Position(u)+side*(j%2==0?.294f:-.294f),d,u*1.2f,1.154f+j*.186f);
        }
        var body=Figures[c.Who.Id];
        var root=f.Hub("Running foot",default);
        root.Animate=(p,t)=>{
            p.Node.Position=W(body.GlobalPosition-c.Centre)+SZ*.586f+d*.271f;
            Seat(p,t,.136f,.794f,1.263f,1.531f,new Basis(SZ,-.473f+.652f*Ease(t,.992f,1.206f)));
        };
        On(f.Limb("Lateral talon",default,-side*2.169f+d*.279f,.43f,DogBone,Surface.Ivory,kind:Shape.FacetedBlade),root);
        On(f.Light("Scald",-side*1.169f,1.896f,tint,Surface.Corona,.924f),root).Sparks=(tint,39,1.129f,.673f);
        Brief(f.Streak("Pass",q-d*2.861f-SZ*.537f,q+d*2.427f+SZ*.226f,low?1.039f:.663f,tint,.934f),1.128f,.381f);
        HcBurst(c,HcWorld(m),1.2f,low?5.042f:3.357f,low?19:9);
        Slivers(f,q,d,low?2.717f:1.481f,low?16:8,tint,1.205f);
        ScaleDust(f,side*1.986f+d*2.201f,-d,1.54f,1.906f);
        return .821f;
    }

    float WoundTrail(Casting c)
    {
        c.Beats(.723f,1.202f,1.828f,2.844f);
        var f=DogJaw(c,2.844f,out var jaw);
        int m=c.Marks[0];var q=HcChest(c,m);var d=K9Dir(c);
        var side=d.Cross(Vector3.Up);var x=W(side);
        var from=HcChest(c,c.Who.Id)+W(d)*1.533f;
        Brief(f.Light("Scent",q,1.734f,MoonRed,Surface.Corona,.876f),.017f,.542f);
        for(int i=-1;i<=1;i++)
            DenTrail(f,q,from,x*i*1.26f+SZ*(.793f+i*.641f),i==0?MoonRed:CanineGum,.054f+(i+1)*.119f,.717f,1.534f);
        Vector3 Pursuit(float t){
            float run=Ease(t,.913f,1.603f);
            float home=Ease(t,1.803f,2.693f);
            return c.Source.Lerp(Places[m]-d*2.184f,run*(1-home))+Vector3.Up*(.614f*Crest(run)+.428f*Crest(home))+side*1.575f*Crest(home);
        }
        Basis AimPrey(float t)=>new Basis(side,-.29f*Crest((t-1.315f)/.459f));
        Perform(c,2.76f,Pursuit,AimPrey);
        HuntingStride(c,.897f,1.474f,2.029f);
        SocketLight(f,jaw,.708f,1.92f,MoonRed);
        for(int j=-1;j<=1;j+=2){
            var bite=f.Hub("Scent fang",default);
            bite.Animate=(p,t)=>{
                float strength=Ease(t,1.293f,1.595f)*(1-Ease(t,1.712f,1.895f));
                p.Node.Position=jaw().Lerp(q-W(d)*.821f,strength);
                Seat(p,t,.753f,1.22f,1.671f,1.918f,new Basis(x,j*(.911f-.844f*Ease(t,1.436f,1.603f))));
            };
            for(int i=-1;i<=1;i++){
                var a=x*i*.363f+SZ*j*.292f;
                var b=a+W(d)*(.966f-.172f*i*i);
                On(f.Limb("Spine",a,b,.228f,MoonRed,Surface.Mint),bite);
                On(f.Limb("Tooth",b,b-SZ*j*.386f,.24f,DogBone,Surface.Ivory,kind:Shape.Cone),bite);
            }
        }
        HcBurst(c,HcWorld(m),1.6f,4.212f,13);
        ScaleDust(f,-W(d)*2.29f,W(d),1.59f,1.855f);
        return .935f;
    }
    float EmberTheft(Casting c)
    {
        c.Beats(.558f,1.216f,1.783f,2.88f);
        var f=DrillFloor(c,2.88f);int m=c.Marks[0];var s=SunStudy!;
        var face=HcCam(c);var x=SZ.Cross(face);
        var dest=HcChest(c,m);var source=HcChest(c,c.Who.Id);

        for(int i=-1;i<=1;i+=2){
            int j=i;float go=.58f+j*.111f;
            var p=HcChest(c,m)+face*.35f+x*j*.38f;
            var b=HcChest(c,c.Who.Id)+face*.35f+x*j*.3f;
            if(!s.Off){
                DenTrail(f,p,b,SZ*.671f+x*j*1.557f,j<0?MoonIce:MoonAmber,go,.509f,1.475f);
            }
            var seat=source+x*j*1.442f+SZ*.716f;
            DenTrail(f,seat+SZ*2.05f,seat,x*j*.675f,MoonAmber,.012f,.319f);
            var blade=f.Hub("Scale",seat);
            blade.Animate=(r,t)=>{
                var u=Ease(t,1.262f,1.601f);
                r.Node.Position=seat.Lerp(dest,u)+x*j*1.13f*Crest(u);
                Seat(r,t,.154f,.615f,1.635f,1.79f,new Basis(face,j*(.739f+u*3.553f)));
            };
            On(f.Ovoid("Darkening",seat,SZ,.915f,1.674f,MoonViolet,Surface.Runestone),blade);
            var hot=On(f.Ovoid("Gold",seat+face*.082f,SZ,.936f,1.702f,MoonAmber,Surface.Mint),blade);
            hot.EndAtDuration=true;hot.Duration=1.164f;hot.FadeOut=.567f;
            foreach(int k in new[]{-1,1}){
                var edge=seat+face*.37f;
                On(f.Limb("Bevel",edge-SZ*.776f,edge+x*k*.387f,.129f,WhiteEdge,Surface.Ivory),blade);
            }
            Slivers(f,dest,x*j,2.631f,9,MoonViolet,1.611f,.177f);
        }
        if(s.Awake)Slivers(f,HcChest(c,m)+face*.3f,x,2.266f,12,MoonIce,1.161f);
        Brief(f.Streak("Sever",dest-x*1.364f+SZ,dest+x*1.364f-SZ,1.176f,MoonViolet,.912f),1.543f,.294f);
        HcBurst(c,HcWorld(m),1.6f,4.273f,12);
        return .568f;
    }
}
