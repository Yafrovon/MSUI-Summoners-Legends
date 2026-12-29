using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record SpineCase(int[] Friends,bool Awake,bool Success,bool Broken);
    public SpineCase? SpineStudy;
    static readonly Color Dune=new("bb6933"),Tusk=new("ffeab6"),Stripe=new("43263d"),Gouge=new("fa5841"),Sunline=new("ffbd47");

    static Sculpt SpineStage(Casting c,float end)
    {
        var f=c.Stage(0,default);f.Tone=null;f.Lasts(end);
        var axes=f.Frame.Basis;f.Rig=(_,_)=>f.Frame.GlobalTransform=new(axes,c.Centre);
        f.AimAfterMotion=true;
        return f;
    }

    // A socket and a point define the shaft. The collar stays round when the
    // blade length changes. The pointed end always lies at the sampled tip.
    static void Barb(Sculpt f,Func<float,Vector3> socket,Func<float,Vector3> tip,
        Color root,Color edge,float girth,float open,float held,float fall,float spent)
    {
        var b=f.Hub("Barb",default);
        b.Animate=(p,t)=>{
            var a=socket(t);var axis=tip(t)-a;var turn=HcTurnTo(SZ,axis);
            p.Node.Position=a;
            Seat(p,t,open,held,fall,spent,turn*Basis.FromScale(new(1,1,Math.Max(.005f,axis.Length()))));
        };
        On(f.Limb("Flute",default,SZ*.953f,girth,root,Surface.Carving,kind:Shape.Cone),b);
        On(f.Limb("Barbed tip",SZ*.566f,SZ,girth*.563f,edge,Surface.Ivory,kind:Shape.Cone),b);
        On(f.Ovoid("Collar",SZ*.132f,SZ,girth*1.072f,.096f,edge,Surface.Bronze),b);
    }
    float TailTeeth(Casting c)
    {
        c.Beats(.346f,.581f,.939f,1.682f);
        var f=SpineStage(c,1.682f);int m=c.Marks[0];
        var actor=Figures[c.Who.Id];var body=actor.GetChild<Node3D>(0);
        var face=HcCam(c);var x=SZ.Cross(face);var hit=HcChest(c,m)+face*.173f;
        Vector3 Rear()=>-W(body.GlobalBasis*Vector3.Right).Normalized();
        Vector3 Knob(float t){
            var joint=W(actor.GlobalPosition-c.Centre)+Rear()*1.516f+SZ*.526f;
            var rest=joint+Rear()*.933f;
            // Keep the extended side of the turn in the lane in front of blue.
            rest+=face*1.245f*Crest(Ease(t,.391f,.747f));
            float u=Ease(t,.526f,.982f);
            var sweep=hit+x*(u-.57f)*3.158f-SZ*.312f;
            return rest.Lerp(sweep,Ease(t,.534f,.735f)*(1-Ease(t,.847f,1.075f)));
        }
        for(int i=0;i<4;i++){
            int j=i;int s=i%2==0?-1:1;
            Vector3 Pod(float t)=>Knob(t)+Rear()*(j-1.5f)*.287f;
            Vector3 Point(float t)=>Pod(t)+x*s*.781f+SZ*(1.254f-.133f*j)+Rear()*.416f;
            var spark=Brief(f.Light("Spur",default,1.35f,Sunline,Surface.Accretion,.763f),.116f+i*.043f,1.017f);
            spark.Animate=(p,t)=>p.Node.Position=Pod(t+.116f+j*.043f);
            Barb(f,Pod,Point,Dune,Tusk,.396f,.173f+i*.041f,.36f+i*.042f,1.03f+i*.045f,1.155f+i*.045f);
        }
        for(int i=0;i<8;i++){
            float u=i/7f;
            var knuckle=f.Ovoid("Tail scale",default,SZ,.493f-.176f*u,.382f,Tusk,Surface.Carving);
            knuckle.Animate=(p,t)=>{
                p.Node.Position=(W(actor.GlobalPosition-c.Centre)+Rear()*1.133f+SZ*.499f).Lerp(Knob(t),u);
                Seat(p,t,.094f,.273f,1.124f,1.368f,Basis.Identity);
            };
        }
        Brief(f.Streak("Swipe",hit-x*1.312f,hit+x*1.223f,.547f,Tusk,.866f),.733f,.193f);
        HcBurst(c,HcWorld(m),.78f,4.355f,11);
        return .581f;
    }

    float BlackQuills(Casting c)
    {
        c.Beats(.294f,.487f,1.176f,2.062f);
        var f=SpineStage(c,2.062f);
        var home=HcFoot(c,c.Who.Id);var dir=(-home).Normalized();var x=SZ.Cross(dir);
        for(int j=0;j<6;j++){
            var a=home+SZ*1.173f+dir*(.73f-j*.274f);
            Brief(f.Streak("Bristle",a,a+SZ*(.816f+.491f*Crest(j/6f)),.387f,Tusk,.784f),.011f+.047f*j,.369f);
        }
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);
            var ahead=(chest-home).Normalized();var foot=HcFoot(c,m);
            FuryReaction(c,m,.701f,.046f);
            for(int wave=0;wave<2;wave++){
                float hit=wave==0?.701f:1.05f;float loose=hit-.297f;
                for(int j=-1;j<=1;j++){
                    var a=home+dir*(3.081f-1.294f*wave)+x*(.347f*j+foot.Dot(x)*.412f)+SZ*.238f;
                    var target=chest+x*j*.369f+SZ*(.252f-wave*.357f);
                    var stop=foot+x*j*.642f+dir*(.76f+wave*.381f)+SZ*.074f;
                    float open=.045f+wave*.063f+.036f*(j+1);
                    var mound=HcGrow(f.Ovoid("Sandstone",a,SZ,.793f,.824f,Dune,Surface.Masonry),open,.152f,loose+.371f);
                    mound.Path.AddRange([a-SZ*.631f,a,a,a-SZ*.813f]);mound.PathAt.AddRange([0,.157f,loose-open,loose+.291f-open]);
                    Vector3 End(float t){
                        float u=Ease(t,loose,hit);
                        var wind=a+(SZ*1.76f-ahead*.678f).Lerp(ahead*1.788f,Ease(t,loose-.127f,loose));
                        return (wind.Lerp(target,u)+SZ*1.053f*Crest(u)).Lerp(stop,Ease(t,hit,hit+.141f))-SZ*.392f*Ease(t,hit+.132f,hit+.293f);
                    }
                    Vector3 Base(float t)=>a.Lerp(End(t)-ahead*1.657f+SZ*Ease(t,hit-.104f,hit+.129f)-SZ*1.433f*Ease(t,hit+.14f,hit+.312f),Ease(t,loose,hit-.148f));
                    Barb(f,Base,End,Stripe,Sunline,.332f,open+.041f,open+.208f,hit+.286f,hit+.392f);
                    Slivers(f,stop,x,1.164f,6,Stripe,hit+.171f,.171f);
                    var pit=Brief(f.Floor("Hole",stop,1.304f,Stripe,Surface.Veil,.987f),hit+.055f,.587f);
                    pit.Blend=Blend.Alpha;
                }
                HcBurst(c,HcWorld(m),hit,3.472f,7);
            }
        }
        return .487f;
    }

    float ClayBow(Casting c)
    {
        c.Beats(.371f,.539f,1.178f,2.148f);
        var f=SpineStage(c,2.148f);var home=HcFoot(c,c.Who.Id);
        var dir=(-home).Normalized();var x=SZ.Cross(dir);
        var start=home+dir*1.917f;
        Slivers(f,start,x,1.387f,13,Dune,.038f);
        var tool=f.Hub("Plough",default);
        tool.Animate=(p,t)=>{
            float u=Ease(t,.491f,1.062f);float outIn=Ease(t,.084f,.371f)*(1-Ease(t,.976f,1.291f));
            p.Node.Position=start*(1-u)+SZ*(2.227f*outIn-1.977f);
            p.Node.Basis=new Basis(x,-.517f+u*.898f+MathF.Sin(t*46)*.044f);
        };
        for(int s=-1;s<=1;s+=2){
            Vector3 P(int j)=>dir*(.971f-.246f*j)+SZ*(.016f*j*j)+x*s*(.094f+.149f*j);
            for(int j=0;j<9;j++){
                On(f.Limb("Share",P(j),P(j+1),.388f,Tusk,Surface.Ivory),tool);
                On(f.Limb("Sideboard",P(j),P(j)+SZ*.526f,.327f,Dune,Surface.Carving),tool);
            }
            On(f.Limb("Brace",P(7),-dir*2.051f+SZ*1.283f,.278f,Stripe,Surface.Carving),tool);
            for(int j=0;j<4;j++)Rim(f,tool,P(7)+dir*.124f*j,dir,.554f,.121f,Sunline,12);
        }
        for(int j=0;j<=21;j++){
            float u=j/21f;
            var a=start*(1-u)+x*(.107f*MathF.Sin(j*2.172f));
            float at=.484f+.568f*MathF.Acos(1-2*u)/MathF.PI;
            var rut=Brief(f.Floor("Gouge",a+SZ*.065f,2.318f+.591f*MathF.Cos(j),Stripe,Surface.Veil,.974f),at,.914f);
            rut.Blend=Blend.Alpha;
            if(j%3==0)Slivers(f,a,x,1.979f,7,Dune,at,.206f);
            for(int s=-1;s<=1;s+=2){
                var outcrop=x*s*(.586f+.146f*MathF.Sin(j*4+s)+u*u*c.Spread*.764f);
                var q=a+outcrop+x*.326f*MathF.Sin(3.174f*j+s*7.31f);
                var clod=Brief(f.Ovoid("Bank",a,(outcrop+SZ*.415f).Normalized(),.728f+.314f*MathF.Sin(j+s),1.221f+.435f*MathF.Sin(j*2),j%4==0?Stripe:Dune,Surface.Masonry),at,.896f);
                clod.Path.AddRange([a-SZ*.593f,q+SZ*(.322f+.457f*u),q+outcrop*.236f,q+outcrop*.381f-SZ*.815f]);
                clod.PathAt.AddRange([0,.124f,.384f,.657f]);
                clod.SpinDegreesPerSecond=118+j*7;
            }
        }
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            Slivers(f,foot+SZ*.654f,x,2.145f,15,Dune,1.025f,.284f);
            HcBurst(c,Places[m],1.05f,4.212f,9);
            if(!SpineStudy!.Success)continue;
        }
        if(SpineStudy!.Awake){
            ShellSeal(f,c,c.Who.Id,1.399f,2.1f,false);
        }
        return .539f;
    }

    float ScuteFan(Casting c)
    {
        c.Beats(.435f,.676f,1.358f,2.414f);var f=SpineStage(c,2.414f);
        var actor=Figures[c.Who.Id];var face=HcCam(c);var x=SZ.Cross(face);
        Vector3 Sail()=>W(actor.GlobalPosition-c.Centre)+SZ*1.424f;
        for(int i=0;i<7;i++){
            var glow=Brief(f.Light("Rib",default,1.245f,Sunline,Surface.Corona,.468f),.049f+i*.057f,.676f);
            int j=i;glow.Animate=(p,t)=>p.Node.Position=Sail()+SZ*(j*.197f-.562f);
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);var dir=HcFoot(c,m).Normalized();
            FuryReaction(c,m,.814f,.057f);
            for(int wave=0;wave<2;wave++){
                float hit=wave==0?.814f:1.2f;int s=wave==0?1:-1;
                for(int j=-3;j<=3;j++){
                    int k=j;float order=(j+3)*.018f;
                    Vector3 Axis(float t){
                        float pass=Ease(t,hit-.167f,hit+.098f);
                        float angle=s*((pass-.5f)*1.477f)+k*.203f;
                        return (p-Sail()).Normalized().Rotated(SZ,angle)+SZ*(k*.067f+.486f*(1-Ease(t,hit-.272f,hit)));
                    }
                    Vector3 Reach(float t)=>Axis(t)*(.836f+(p-Sail()).Length()*Ease(t,hit-.221f,hit));
                    Vector3 Fall(float t)=>SZ*(2.881f+.196f*k)*Ease(t,hit+.041f,hit+.246f+order*.355f);
                    Vector3 Root(float t)=>Sail()+Reach(t)*.733f*Ease(t,hit,hit+.184f)-Fall(t);
                    Barb(f,Root,t=>Sail()+Reach(t)-Fall(t),k%2==0?Gouge:Stripe,Tusk,.414f,hit-.471f+order,hit-.162f,hit+.219f,hit+.326f);
                    Slivers(f,HcFoot(c,m)+x*(k*.572f)+SZ*.183f,x*s,1.336f,4,Tusk,hit+.182f,.194f);
                }
                HcBurst(c,HcWorld(m),hit,4.149f,9);
                Slivers(f,p+dir*.737f,x*s,1.825f,12,Tusk,hit+.16f);
            }
        }
        return .676f;
    }

    float RollScale(Casting c)
    {
        c.Beats(.478f,.646f,1.748f,2.862f);
        var f=SpineStage(c,2.862f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var dir=(Places[m]-c.Source).Normalized();var axle=Vector3.Up.Cross(dir);
        var forward=new Vector3(face.X,0,-face.Y);
        var lateral=new Vector3(x.X,0,-x.Y);
        var stop=Places[m]-lateral*1.891f+forward*.318f;
        float Tuck(float t)=>Ease(t,.073f,.55f)*(1-Ease(t,1.889f,2.056f));
        float Spin(float t)=>MathF.Tau*2*(Ease(t,.528f,1.615f)-Ease(t,1.63f,2.054f));
        Vector3 Pivot(float t){
            var homeward=Ease(t,1.61f,2.057f);
            float u=Ease(t,.528f,1.615f)*(1-homeward);
            return c.Source.Lerp(stop,u)+forward*Crest(u)*1.984f+Vector3.Up*(.713f+.481f*Tuck(t)+.898f*Crest(homeward)+.165f*MathF.Abs(MathF.Sin(Spin(t)*2)));
        }
        Basis Curl(float t)=>new Basis(axle,Spin(t))*Basis.FromScale(Vector3.One*(1-.476f*Tuck(t)));
        Perform(c,2.233f,t=>Pivot(t)-Curl(t)*Vector3.Up*.713f,Curl);
        for(int j=0;j<12;j++){
            int index=j;float arc=j*MathF.Tau/12;var axis=W(axle);
            var plate=f.Hub("Scute",default);
            plate.Animate=(q,t)=>{
                var spin=new Basis(axis,arc+Spin(t));
                float spread=Ease(t,.049f,.412f)*(1-Ease(t,1.858f,2.036f));
                q.Node.Position=W(Pivot(t)-c.Centre)+spin*SZ*(1.178f*spread);
                Seat(q,t,.017f+.027f*index,.246f+.026f*index,1.798f+.012f*index,1.977f+.012f*index,spin);
            };
            On(f.Ovoid("Armor",default,axis,1.038f,2.175f,j%2==0?Dune:Stripe,Surface.Carving),plate);
            On(f.Ovoid("Bright rim",W(dir)*.312f,axis,.486f,2.023f,Sunline,Surface.Bronze),plate);
            On(f.Limb("Keel",SZ*.297f,SZ*.779f-W(dir)*.451f,.441f,Tusk,Surface.Ivory,kind:Shape.Cone),plate);
        }
        for(int j=0;j<7;j++){
            float at=.647f+j*.137f;
            Slivers(f,W(Pivot(at)-c.Centre) with{Z=.155f},x,1.544f,5,Dune,at,.167f);
        }
        HcBurst(c,HcWorld(m),1.6f,5.633f,16);
        Slivers(f,HcChest(c,m),x,2.715f,16,Dune,1.609f,.216f);
        if(SpineStudy!.Awake){
            var p=HcChest(c,c.Who.Id)+face*.31f;
            var poison=HcGrow(f.Ovoid("Toxin",p,SZ,.739f,.884f,new("99cf37"),Surface.Mint),.022f,.177f,2.101f);
            poison.Animate=(q,t)=>q.Node.Position=p+W(Pivot(t+.022f)-c.Source);
            Slivers(f,p+SZ*.321f,x,1.647f,9,new("99cf37"),2.091f);
        }
        if(SpineStudy.Broken)SutureHeal(f,HcChest(c,c.Who.Id)+face*.414f,face,2.286f);
        return .646f;
    }

    float RidgeTurn(Casting c)
    {
        c.Beats(.417f,.692f,1.354f,2.432f);
        var f=SpineStage(c,2.432f);var actor=Figures[c.Who.Id];var body=actor.GetChild<Node3D>(0);
        var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0];
        var hit=HcChest(c,m);
        bool strip=SpineStudy!.Success;

        for(int j=0;j<7;j++){
            int k=j;float offset=(j-3)*.39f;
            Vector3 Root(float t)=>W(actor.GlobalPosition-c.Centre)+W(body.GlobalBasis*Vector3.Right).Normalized()*offset+SZ*.933f;
            Vector3 Edge(float t){
                var normal=Root(t)+SZ*(1.318f+.68f*Crest(k/6f));
                var reach=normal.Lerp(hit+face*.6f+SZ*offset*.617f-x*offset*.246f,Ease(t,.573f,.801f)*(1-Ease(t,.816f,.939f)));
                var path=hit-x*offset*.26f+SZ*(offset*.959f+.835f-1.694f*Ease(t,1.093f,1.325f));
                return reach.Lerp(path,Ease(t,.888f,1.161f)*(1-Ease(t,1.309f,1.521f)));
            }
            Barb(f,Root,Edge,Stripe,Tusk,.329f,.187f+j*.035f,.427f+j*.041f,1.396f+j*.043f,1.628f+j*.048f);
        }
        HcBurst(c,HcWorld(m),1.2f,4.177f,12);
        if(strip)PlateLoss(f,c,m,.981f,Glowglass);
        for(int j=-1;j<=1;j++){
            var p=hit+x*j*.437f+face*.291f;
            Brief(f.Streak("Rake",p+SZ*.916f,p-SZ*.878f,.427f,Sunline,.906f),1.158f,.32f);
        }
        return .692f;
    }

    float DarkPin(Casting c)
    {
        c.Beats(.617f,.836f,1.364f,2.418f);
        var f=SpineStage(c,2.418f);
        int m=c.Marks[0];var actor=Figures[c.Who.Id];var face=HcCam(c);var x=SZ.Cross(face);
        var foot=HcFoot(c,m);
        var shadow=foot+face*1.379f+x*.701f;
        for(int j=0;j<9;j++){
            float u=j/8f;var a=foot.Lerp(shadow,u)+SZ*.088f;
            var mask=HcGrow(f.Floor("Long shadow",a,2.071f-.538f*u,Stripe,Surface.Veil,.95f),.314f+.032f*j,.129f,1.785f-.028f*j,.209f);
            mask.Blend=Blend.Alpha;
            mask.Animate=(p,t)=>p.Node.Position=a.Lerp(foot+SZ*.083f,Ease(t,1.354f,1.699f));
        }
        Vector3 CrestPos()=>W(actor.GlobalPosition-c.Centre)+SZ*1.821f;
        var gleam=Brief(f.Light("Crest light",default,3.631f,Sunline,Surface.Starburst,.969f),.187f,.943f);
        gleam.Animate=(p,t)=>p.Node.Position=CrestPos();
        for(int j=0;j<10;j++){
            float u=j/10f;
            var lit=Brief(f.Light("Beam",default,1.569f,Tusk,Surface.Accretion,.693f),.341f+u*.221f,.571f);
            lit.Animate=(p,t)=>p.Node.Position=CrestPos().Lerp(shadow,u);
        }
        var staple=f.Hub("Shadow clamp",default);
        staple.Animate=(p,t)=>{
            float u=Ease(t,.704f,1.056f);float dive=Ease(t,1.031f,1.244f);
            p.Node.Position=(CrestPos()+SZ*1.041f).Lerp(shadow+SZ*3.997f,u)+SZ*(1.027f*Crest(u)-2.732f*dive-2.275f*Ease(t,1.388f,1.711f));
            Seat(p,t,.363f,.659f,1.637f,1.802f,new Basis(x,-2.043f*(1-u)));
        };
        foreach(int s in new[]{-1,1}){
            var a=x*.844f*s;
            On(f.Limb("Prong",a,a-SZ*1.971f,.51f,Tusk,Surface.Ivory,kind:Shape.Cone),staple);
            On(f.Limb("Grip",a,a-SZ*.462f,.549f,Stripe,Surface.Bronze),staple);
            Rim(f,staple,a-SZ*.387f,SZ,.592f,.167f,Sunline);
            Slivers(f,shadow+a+SZ*.127f,x*s,1.512f,8,Dune,1.179f);
        }
        for(int j=0;j<12;j++){
            Vector3 Bend(int k)=>x*MathF.Cos(k*MathF.PI/12)*.844f+SZ*.691f*MathF.Sin(k*MathF.PI/12);
            var arch=On(f.Limb("Enamel",Bend(j),Bend(j+1),.349f,j%2==0?Sunline:Tusk,Surface.Mint),staple);
            HcSpan(arch,0,1.464f,.075f);
        }
        Slivers(f,shadow+SZ*1.57f,x,1.94f,14,Tusk,1.389f,.211f);
        HcBurst(c,Places[m],1.2f,5.414f,11);
        if(SpineStudy!.Success){
            // The knock goes on ringing through the body.
            Slivers(f,HcChest(c,m)+face*.52f,x,1.64f,11,Sunline,1.541f,.195f);
            Brief(f.Floor("Ringing",HcFoot(c,m)+SZ*.08f,2.71f,Sunline,Surface.Wave,.86f),1.541f,.517f,.18f);
        }
        return .836f;
    }
    float SpringCrest(Casting c)
    {
        c.Beats(.719f,1.153f,1.746f,2.791f);
        var f=SpineStage(c,2.791f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var source=HcChest(c,m);var back=HcFoot(c,c.Who.Id)+SZ*1.349f;
        var dir=(source-back).Normalized();
        var shot=Brief(f.Streak("Incoming",source,source-dir*1.875f,.654f,Glowglass,.921f),.023f,.387f);
        shot.Travel=back-source+dir*1.872f;
        HcBurst(c,HcWorld(c.Who.Id),.366f,3.842f,8);
        FuryReaction(c,c.Who.Id,.366f,.067f);
        Perform(c,1.395f,t=>c.Source,t=>Basis.FromScale(new(1,1-.234f*Ease(t,.316f,.511f)*(1-Ease(t,.892f,1.161f)),1)));
        float k(float t)=>Ease(t,.369f,.721f)*(1-Ease(t,.951f,1.211f));
        for(int i=0;i<13;i++){
            float angle=(i-6)*.246f;
            Vector3 To(float t)=>back+SZ.Rotated(face,angle+2.12f*k(t))*(1.427f+.742f*(1-k(t))) - SZ*.496f*k(t);
            Vector3 From(float t)=>back-SZ*.458f*k(t);
            Barb(f,From,To,Stripe,Tusk,.358f,.271f+i*.024f,.543f+.024f*i,1.282f+i*.022f,1.549f+.021f*i);
        }
        Vector3 Head(float t){
            float u=Ease(t,1.183f,1.6f);
            return (back+SZ*1.211f).Lerp(source,u)+face*Crest(u)*1.017f;
        }
        Barb(f,t=>Head(t)-dir*1.938f,t=>Head(t),Dune,Sunline,.651f,1.009f,1.212f,1.597f,1.697f);
        for(int j=0;j<9;j++){
            var glow=Brief(f.Light("Return",Head(1.196f+j*.047f),1.215f,Sunline,Surface.Corona,.481f),1.209f+j*.047f,.217f);
            glow.Travel=dir*.413f;
        }
        HcBurst(c,HcWorld(m),1.6f,4.851f,13);
        Slivers(f,source,x,1.641f,13,Tusk,1.608f);
        int rank=0;
        foreach(int friend in SpineStudy!.Friends)ShellSeal(f,c,friend,1.706f+.137f*rank++,2.674f,false);
        return 1.153f;
    }
}
