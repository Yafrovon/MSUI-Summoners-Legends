using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record ShoalCase(string Mode,bool Awake,int Low,int Other,int Blue){
        public bool Clean=>Mode=="off";
    }
    public ShoalCase? ShoalStudy;
    static readonly Color BrineInk=new("214155"),KelpBlue=new("128386"),ScaleGlint=new("b8f5f6"),FinOrange=new("ff8134"),
        DivingBrass=new("cd8130"),Brackish=new("745033"),SandGold=new("edc572");

    static void ShoalPool(Sculpt f,Vector3 foot,float at,float life,float width)
    {
        var p=foot+SZ*.082f;
        var deep=Brief(f.Floor("Pool",p,width,BrineInk,Surface.Veil,.799f),at,life,.12f);
        deep.Blend=Blend.Alpha;
        var surface=Brief(f.Floor("Shoal",p+SZ*.038f,width*.963f,KelpBlue,Surface.Accretion,.854f),at,life,.137f);
        surface.SpinDegreesPerSecond=134;
        foreach(var layer in new[]{surface,deep})layer.Sizes.AddRange([(0,.081f),(life*.24f,1),(life*.73f,1),(life,.012f)]);
        Brief(f.Floor("Ripple",p+SZ*.058f,width*.781f,ScaleGlint,Surface.Wave,.812f),at+life*.624f,life*.417f,.224f).GrowTo=1.29f;
    }

    float SpittingFish(Casting c)
    {
        c.Tone=null;
        float go=F6HcBubble(c);
        var cast=c.Stages.First(a=>a.Pieces.Any(p=>p.Name=="Bubble"));
        var bubble=cast.Pieces.Single(p=>p.Name=="Bubble");
        var n=HcCam(c);
        bubble.Scale=1.328f;
        for(int j=0;j<bubble.Path.Count;j++){
            float u=(bubble.PathAt[j]-.4f)/.26f;
            if(u>0&&u<1)bubble.Path[j]+=n*(Crest(u)*3.66f);
        }
        // Keep the wake in the same lane as the fish instead of leaving
        // droplets over an untouched enemy.
        foreach(var p in cast.Pieces){
            if(p.Name.StartsWith("Spray")||p.Name.StartsWith("Drip")||p.Name.StartsWith("Plip")){
                float age=p.StartAt-(p.Name.StartsWith("Plip")?.2f:0);
                var drift=n*3.66f*Crest(Math.Clamp((age-.4f)/.26f,0,1));
                p.Origin+=drift;
                for(int k=0;k<p.Path.Count;k++)p.Path[k]+=drift;
            }
            if(p.Name=="Skin"){p.Blend=Blend.Alpha;p.Alpha=.242f;}
            if(p.Name=="Sheen")p.Alpha=.302f;
            if(p.Name=="Flop")p.Animate=(p,t)=>p.Node.Basis=new Basis(W(c.Facing.Normalized()),t*11).Scaled(Vector3.One*(1.79f-1.76f*Mathf.SmoothStep(.58f,.791f,t)));
        }
        var f=DrillFloor(c,1.821f);int m=c.Marks[0];var fall=cast.Pieces.Single(p=>p.Name=="Flop").Path[^1];
        ShoalPool(f,fall with{Z=0},.943f,.769f,1.885f);
        return go;
    }

    // One mesh assembly per fish all the way from the orbit to the dive.
    static void ShoalFish(Sculpt f,Piece hub,Vector3 p,float size,float at,float end,Color side)
    {
        Piece Body(Piece part)=>HcGrow(On(part,hub),at,.114f,end,.119f);
        Body(f.Ovoid("Silver",p,SX,.474f*size,1.18f*size,side,Surface.Mint));
        foreach(int s in new[]{-1,1}){
            Body(f.Ovoid("Eye",p+(SX*.368f+SY*s*.173f+SZ*.08f)*size,SZ,.123f*size,.135f*size,FlagInk,Surface.Runestone));
            Body(f.Limb("Tail",p-(SX*.853f+SZ*s*.262f)*size,p-SX*.382f*size,.252f*size,FinOrange,Surface.Folio,kind:Shape.Cone));
        }
        Body(f.Limb("Fin",p+SZ*.127f*size,p+(-SX*.184f+SZ*.498f)*size,.238f*size,FinOrange,Surface.Folio,kind:Shape.Cone));
    }

    float RingShoal(Casting c)
    {
        c.Beats(formed:.384f,act:.722f,settle:1.189f,end:2.171f);
        var f=DrillFloor(c,2.212f);var n=HcCam(c);var x=SZ.Cross(n);
        var pool=n*.27f;
        ShoalPool(f,pool,0,1.524f,4.237f);
        for(int j=0;j<4;j++){
            int index=j;
            var goal=j<c.Marks.Length?HcFoot(c,c.Marks[j]):pool;
            Vector3 Swim(float t){
                float v=Math.Clamp(t/.724f,0,1);float a=v*v*6.168f+index*1.571f;
                var pos=pool+1.356f*(x*MathF.Cos(a)+n*MathF.Sin(a))+SZ*(.153f+.746f*Mathf.SmoothStep(0,.281f,t));
                float u=Math.Clamp((t-.724f)/.392f,0,1);
                return pos.Lerp(goal,u)+SZ*(Crest(u)*.891f);
            }
            var fish=f.Hub("Swimmer",Swim(0));
            fish.Animate=(p,t)=>{
                p.Node.Position=Swim(t);
                var axis=Swim(t+.021f)-Swim(t-.021f);
                if(axis.LengthSquared()>.00001f)p.Node.Basis=HcTurnTo(SX,axis.Normalized());
            };
            ShoalFish(f,fish,Swim(0),1.04f,.04f*j,1.148f,ScaleGlint);
            DenTrail(f,Swim(.724f),goal,SZ*.896f,Glowglass,.746f,.373f,.661f);
            Brief(f.Floor("Dive",goal+SZ*.143f,1.971f,ScaleGlint,Surface.Wave,.899f),1.051f,.624f,.186f);
        }
        return .724f;
    }
    float FinsCup(Casting c)
    {
        c.Tone=null;float go=F6HcMend(c);
        var f=DrillFloor(c,2.212f);
        foreach(var fin in c.Stages.SelectMany(s=>s.Pieces).Where(p=>p.Name.StartsWith("Fin "))){
            fin.Path.AddRange([fin.Origin-SZ*1.241f,fin.Origin,fin.Origin,fin.Origin-SZ*1.634f]);
            fin.PathAt.AddRange([0,.207f,.802f,1.296f]);
            ShoalPool(f,fin.Origin with{Z=0},0,1.562f,2.378f);
        }
        foreach(int m in c.Marks){
            GreenRise(f,c,m,1.05f);
        }
        return go;
    }

    float ReefBreaker(Casting c)
    {
        c.Tone=null;
        float go=F6HcTideRush(c);
        var stage=c.Stages.First(s=>s.Pieces.Any(p=>p.Name=="Breaker"));
        var bank=stage.Pieces.Single(p=>p.Name=="Breaker");
        // The original far end ran below the caption. Keep the broad lip
        // across the party line and roll the near edge away from the camera.
        var run=HcCam(c);
        var old=W(c.Facing.Normalized());
        float angle=MathF.Atan2(run.Y,run.X)-MathF.Atan2(old.Y,old.X);
        bank.Path[0]=-run*2.384f;bank.Path[1]=bank.Path[0];bank.Path[2]=run*2.014f;
        bank.Hinge=SZ;
        bank.Turn.AddRange([(0,Mathf.RadToDeg(angle)),(1.28f,Mathf.RadToDeg(angle))]);
        foreach(var piece in stage.Pieces.Where(p=>p.Name.StartsWith("Wake line")||p.Name.StartsWith("Wash ")))piece.Alpha=0;
        var f=DrillFloor(c,2.224f);
        foreach(int m in c.Marks){
            ShoalPool(f,HcFoot(c,m),.872f,1.138f,2.383f);
            GreenRise(f,c,m,1.05f);
        }
        return go;
    }

    float GoldSponge(Casting c)
    {
        c.Tone=null;
        float go=F6HcSponge(c);
        var f=DrillFloor(c,2.224f);
        var stage=c.Stages.First(a=>a.Pieces.Any(p=>p.Name.StartsWith("Sponge half")));
        bool clean=ShoalStudy?.Clean==true;
        foreach(var p in stage.Pieces){
            if(p.Name.StartsWith("Sponge half")){
                p.Scale=1.646f;
                p.Path.AddRange([p.Origin-SZ*1.283f,p.Origin,p.Origin,p.Origin-SZ*3.161f]);
                p.PathAt.AddRange([0,.29f,.987f,1.425f]);
            }
            if(p.Name.StartsWith("Hole ")){p.Width*=1.39f;p.Lavish=false;}
            if(p.Name.StartsWith("Salt crust")){
                if(clean)p.Scale=.0001f;
                else {p.StartAt=.018f;p.Path.Insert(0,p.Origin);p.PathAt.Insert(0,0);
                    for(int j=1;j<p.PathAt.Count;j++)p.PathAt[j]+=.832f;
                    p.Duration=1.528f;p.Width*=1.513f;}
            }
        }
        ShoalPool(f,SZ*.026f+HcCam(c)*.5f,1.187f,.861f,2.647f);
        foreach(int m in c.Marks){
            if(!clean)WindKnot(f,c,m,.818f,1.035f,.298f,SZ*1.031f);
            GreenRise(f,c,m,1.055f);
        }
        return go;
    }
    float ForkedConch(Casting c)
    {
        c.Tone=null;
        float go=RainSong(c);
        var f=DrillFloor(c,2.899f);
        var n=HcCam(c);var x=SZ.Cross(n);
        foreach(int m in c.Marks){
            if(ShoalStudy?.Clean!=true){
                WindKnot(f,c,m,1.318f,1.593f,.546f,SZ*1.486f+x*.497f);
                WindKnot(f,c,m,0,2.69f,-.546f,default);
            }
            GreenRise(f,c,m,1.612f);
            for(int k=-2;k<=2;k++){
                var p=HcFoot(c,m)+x*(k*.316f)+n*.311f;
                var jet=f.Streak("Shower",p+SZ*3.447f,p+SZ*2.512f,.13f,ScaleGlint,.875f,Surface.Slipstream);
                Brief(jet,1.359f+.063f*(k+2),.416f,.4f).Travel=-SZ*2.381f;
            }
        }
        return go;
    }
    void ShoalPoison(Sculpt f,Casting c,int m,bool clear)
    {
        if(!clear)return;
        var n=HcCam(c);var x=SZ.Cross(n);
        var p=HcChest(c,m)+n*.48f;
        var venom=f.Hub("Poison",p);
        {
            venom.Path.AddRange([p,p,p+x*1.438f+SZ*1.386f]);
            venom.PathAt.AddRange([0,1.205f,1.539f]);
            venom.Sizes.AddRange([(0,1),(1.35f,1),(1.549f,.026f)]);
            Brief(f.Light("Antidote",venom.Path[^1],1.642f,WhiteEdge,Surface.Starburst,.894f),1.464f,.242f);
        }
        {
            var spot=p;
            HcGrow(On(f.Ovoid("Dose",spot,SZ,.437f,.53f,MoonRot,Surface.Mint),venom),.022f,.083f,1.54f);
        }
    }
    float ShoalFins(Casting c)
    {
        c.Beats(formed:.58f,act:.917f,settle:1.816f,end:2.821f);
        var f=DrillFloor(c,2.857f);var n=HcCam(c);var x=SZ.Cross(n);
        if(ShoalStudy is {} s){
            if(!s.Clean)ShoalPoison(f,c,s.Low,s.Awake);
            ShoalPoison(f,c,s.Other,false);
        }
        foreach(int side in new[]{-1,1}){
            Vector3 Swim(float u)=>x*(8.216f*u-4.108f)+n*(side*1.151f*MathF.Sin(2.714f*MathF.PI*u))+SZ*.08f;
            var first=Swim(0);
            var fin=HcRide(f,"Cresting fin",Swim,.02f,.354f,1.373f);
            fin.Sizes.AddRange([(0,.012f),(.372f,1),(.831f,1.21f),(1.495f,.858f),(1.766f,.014f)]);
            // Curved, continuous membrane. The raised edge runs back
            // from the nose to the tip, with a concave trailing edge.
            Vector3 Fan(float u,float v){
                var tail=-1.126f+.443f*Crest(v);
                float forward=.987f-2.113f*v*v;
                return x*Mathf.Lerp(tail,forward,u)+SZ*1.83f*v+n*(.32f*Crest(u)*Crest(v)+.332f*v*v);
            }
            using var skin=new SurfaceTool();
            skin.Begin(Mesh.PrimitiveType.Triangles);
            void Vertex(float u,float v){skin.SetUV(new(u,v));skin.AddVertex(Fan(u,v));}
            for(int k=0;k<12;k++)for(int j=0;j<8;j++){
                float u=j/8f,b=(j+1)/8f,v=k/12f,d=(k+1)/12f;
                Vertex(u,v);Vertex(b,v);Vertex(b,d);Vertex(u,v);Vertex(b,d);Vertex(u,d);
                Vertex(b,d);Vertex(b,v);Vertex(u,v);Vertex(u,d);Vertex(b,d);Vertex(u,v);
            }
            skin.GenerateNormals();
            var web=On(f.Add("Fin web",Shape.Rect,first,1,1,side>0?KelpBlue:BlueRidge,Surface.Folio),fin);
            web.Loft=skin.Commit();web.Blend=Blend.Solid;
            for(int k=0;k<12;k++){
                var a=first+Fan(1,k/12f);var b=first+Fan(1,(k+1)/12f);
                On(f.Limb("Leading edge",a,b,.124f,BrineInk,Surface.Mint),fin);
            }
            for(int i=0;i<7;i++){
                float u=i/6f;
                for(int k=0;k<5;k++){
                    var a=first+Fan(u,k*.193f);var b=first+Fan(u,(k+1)*.193f);
                    On(f.Limb("Fin rib",a+n*.046f,b+n*.046f,.057f,i%2==0?ScaleGlint:HighSky,Surface.Mint),fin);
                }
            }
            for(int j=0;j<19;j++){
                float u=j/18f;
                var wake=Brief(f.Floor("Foam",Swim(u),1.564f,HighSky,Surface.Accretion,.716f),.261f+1.378f*u,.689f,.251f);
                wake.SpinDegreesPerSecond=157*side;
            }
            ShoalPool(f,Swim(1),1.469f,.936f,2.367f);
        }
        foreach(int m in c.Marks){
            GreenRise(f,c,m,1.609f);
        }
        return .354f;
    }

    float BaitSphere(Casting c)
    {
        c.Beats(formed:.638f,act:1.091f,settle:1.776f,end:2.841f);
        var f=DrillFloor(c,2.862f);var n=HcCam(c);var x=SZ.Cross(n);
        var centre=SZ*2.485f-n*.42f;
        ShoalPool(f,-n*.413f,.017f,1.916f,4.577f);
        DenTrail(f,HcChest(c,c.Who.Id),centre,SZ*.894f,ScaleGlint,.026f,.412f);
        foreach(int m in c.Marks){
            int index=Array.IndexOf(c.Marks,m);
            var goal=HcChest(c,m);
            for(int j=0;j<8;j++){
                float z=(j%4-1.5f)*.693f;
                float radius=1.596f-.426f*Math.Abs(z);
                float start=j*.074f+index*2.094f+j*.823f;
                var fish=f.Hub("Minnow",default);
                fish.Animate=(p,t)=>{
                    float swirl=start+t*4.922f;
                    float up=Mathf.SmoothStep(.065f,.663f,t);
                    float scatter=Mathf.SmoothStep(1.062f,1.621f,t);
                    float under=Mathf.SmoothStep(1.634f,1.916f,t);
                    var shift=(x*MathF.Cos(swirl)+n*MathF.Sin(swirl))*radius+SZ*z;
                    var at=centre.Lerp(goal,scatter)+SZ*(.798f*Crest(scatter)-2.538f*(1-up));
                    p.Node.Position=at.Lerp(HcFoot(c,m),under)+shift*(1-.766f*scatter);
                    var vel=n*MathF.Cos(swirl)-x*MathF.Sin(swirl);
                    p.Node.Basis=HcTurnTo(SX,(vel-SZ*under*2.07f).Normalized()).Scaled(Vector3.One*(1-under*.985f));
                };
                ShoalFish(f,fish,default,.577f,.031f+j*.029f,1.915f,j%3==0?SunShaft:ScaleGlint);
            }
            DenTrail(f,centre,goal,SZ*.869f,ScaleGlint,1.11f,.505f,1.211f);
            ShoalPool(f,HcFoot(c,m),1.527f,.959f,2.061f);
            GreenRise(f,c,m,1.623f);
        }
        Brief(f.Light("Living pearl",centre,4.785f,SunShaft,Surface.Corona,.854f),.218f,1.091f,.214f).Sparks=(WhiteEdge,51,1.181f,1.837f);
        return .379f;
    }

    float PearlDiver(Casting c)
    {
        c.Beats(formed:.726f,act:1.144f,settle:1.792f,end:2.941f);
        var f=DrillFloor(c,2.941f);int m=c.Marks[0];
        var n=HcCam(c);var x=SZ.Cross(n);var q=HcFoot(c,m);
        var inlet=q+x*3.754f-n*2.458f;
        ShoalPool(f,inlet,.03f,2.773f,5.118f);
        ShoalPool(f,q,.466f,2.35f,3.932f);
        DenTrail(f,HcChest(c,c.Who.Id),inlet,SZ*2.282f,SunShaft,.02f,.418f,1.433f);
        var diver=f.Hub("Pearl diver",default);
        Vector3 Dive(float t)=>inlet+SZ*(-1.731f+3.936f*Ease(t,.317f,.928f)-4.168f*Ease(t,1.957f,2.533f))-x*.547f*Ease(t,.977f,1.522f);
        diver.Animate=(p,t)=>{
            p.Node.Position=Dive(t);
            p.Node.Basis=new Basis(n,-.235f+.411f*Ease(t,.798f,1.522f)-.496f*Ease(t,1.755f,2.309f));
        };
        Piece Fit(Piece p)=>On(p,diver);
        Fit(f.Ovoid("Helmet",default,SZ,2.03f,2.184f,DivingBrass,Surface.Bronze));
        Fit(f.Ovoid("Suit",-SZ*1.847f,SZ,2.342f,2.382f,BrineInk,Surface.Bark));
        Fit(f.Ovoid("Collar",-SZ*.908f,SZ,2.471f,.438f,DivingBrass,Surface.Bronze));
        var lens=n*.933f;
        Fit(f.Ovoid("Glass",lens,n,1.467f,.248f,KelpBlue,Surface.Mint));
        Fit(HaloLoop(f,lens+n*.137f,n,1.429f,.189f,SandGold,.107f,2.788f));
        foreach(int s in new[]{-1,1}){
            var shoulder=x*s*1.021f-SZ*1.278f;
            var palm=shoulder-x*.435f+n*.753f-SZ*.44f;
            Fit(f.Limb("Sleeve",shoulder,palm,.653f,Brackish,Surface.Bark));
            Fit(f.Ovoid("Mitts",palm,SZ,.684f,.709f,DivingBrass,Surface.Bronze));
            Fit(f.Limb("Vent",x*s*.874f,x*s*1.274f,.558f,SandGold,Surface.Bronze));
            if(s==1)for(int i=-1;i<=1;i++){
                var a=lens+n*.203f+x*.294f*i;
                Fit(f.Limb("Grille",a-SZ*.568f,a+SZ*.568f,.069f,DivingBrass,Surface.Bronze));
            }
            for(int i=0;i<7;i++){
                float u=.293f+.223f*i;
                var bubble=HaloLoop(f,inlet+x*s*(.874f+.239f*(i%3))+SZ*.105f,n,.319f+.127f*(i%3),.12f,Glowglass,u,u+.741f);
                bubble.Travel=SZ*(1.894f+.223f*i)+x*s*.517f;
            }
        }
        var lamp=SZ*1.018f+n*.158f;
        Fit(f.Ovoid("Diver lamp",lamp,n,.701f,.72f,SunShaft,Surface.Mint));
        Fit(Brief(f.Light("Beacon",lamp+n*.433f,2.842f,SunShaft,Surface.Corona,.953f),.539f,1.827f,.21f));
        // The float leads the tow. Slack returns after the light leaves it.
        Vector3 Tow(float t)=>inlet.Lerp(q,Ease(t,.688f,1.588f))+SZ*(.124f+.922f*Crest(Ease(t,.658f,1.624f)))+n*2.347f*Crest(Ease(t,.688f,1.588f));
        Vector3 Cord(float u,float t){
            var hand=Dive(t)-x*1.482f-SZ*1.71f+n*.784f;
            float slack=1-Ease(t,.827f,1.342f)+Ease(t,1.62f,2.066f);
            float a=u*MathF.Tau*2.362f;
            var arc=SZ*(.317f+.506f*MathF.Cos(a))+x*.739f*MathF.Sin(a);
            var p=hand.Lerp(Tow(t),u)+Crest(u)*(slack*arc+SZ*.398f);
            return p with{Z=Math.Max(.094f,p.Z)-.373f*Ease(t,1.787f+u*.248f,2.041f+u*.239f)};
        }
        for(int j=0;j<28;j++){
            int k=j;
            var rope=f.Hub("Towline",default);
            rope.Animate=(p,t)=>{
                var a=Cord(k/28f,t);var b=Cord((k+1)/28f,t);var d=b-a;
                p.Node.Position=a;
                p.Node.Basis=d.LengthSquared()<.00001f?Basis.FromScale(Vector3.One*.001f):
                    HcTurnTo(SX,d.Normalized())*Basis.FromScale(new(d.Length()+.02f,1,1));
            };
            HcGrow(On(f.Limb("Twine",default,SX,.172f,k%2==0?WhiteEdge:DivingBrass,Surface.Folio),rope),.662f+.006f*k,.097f,2.3f);
        }
        var lost=f.Hub("Towed shadow",default);
        lost.Animate=(p,t)=>p.Node.Position=Tow(t);
        lost.Sizes.AddRange([(0,.001f),(.648f,.015f),(.981f,1),(1.448f,1),(1.646f,.012f)]);
        On(f.Ovoid("Shadow",default,x,.622f,1.529f,BrineInk,Surface.Veil),lost);
        On(f.Ovoid("Shadow head",-x*.776f,SZ,.58f,.584f,BrineInk,Surface.Veil),lost);
        On(f.Ovoid("Pearl",SZ*.537f,SZ,.747f,.747f,WhiteEdge,Surface.Mint),lost);
        On(Brief(f.Light("Gleam",SZ*.536f,2.661f,SunShaft,Surface.Corona,.924f),.81f,.903f,.211f),lost);
        HcBurst(c,HcWorld(m),1.6f,5,0);
        Brief(f.Light("Pearl burst",q+SZ*1.086f,5.042f,WhiteEdge,Surface.Starburst,.976f),1.559f,.539f,.193f).Sparks=(SunShaft,54,2.498f,1.672f);
        for(int j=-4;j<=4;j++){
            var end=q+x*(j*.587f)+n*.613f;
            DenTrail(f,q+SZ*.372f,end,SZ*(2.661f-.303f*Math.Abs(j)),ScaleGlint,1.539f+.017f*Math.Abs(j),.741f,.813f);
        }
        GreenRise(f,c,m,1.619f);
        return .42f;
    }

    float MudSalve(Casting c)
    {
        c.Beats(formed:.814f,act:1.214f,settle:1.799f,end:2.917f);
        var f=DrillFloor(c,2.94f);int m=c.Marks[0];
        var n=HcCam(c);var x=SZ.Cross(n);var q=HcChest(c,m)+n*.481f+SZ*.612f;
        if(ShoalStudy is {} s){
            var bolt=HcChest(c,s.Blue);
            foreach(int id in new[]{m,s.Other}){
                float t=id==m?.428f:1.983f;
                DenTrail(f,bolt,HcChest(c,id),SZ*.688f,MoonRed,t-.367f,.367f);
                Brief(f.Light("Wound",HcChest(c,id),2.517f,MoonRed,Surface.Starburst,.889f),t-.016f,.281f);
                FuryReaction(c,id,t,.062f);
            }
        }
        DenTrail(f,HcChest(c,c.Who.Id),q,SZ*1.199f,Brackish,.476f,.297f);
        var mud=f.Hub("Salve",q);
        mud.Sizes.AddRange([(0,.001f),(.671f,.013f),(.963f,1.105f),(1.431f,1),(1.636f,.872f),(2.006f,.017f)]);
        On(f.Ovoid("Blister",q,SZ,1.958f,1.924f,Brackish,Surface.Bark),mud);
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9;
            var radial=x*MathF.Cos(a)+SZ*MathF.Sin(a);
            var lump=q+radial*.809f+n*.663f;
            var plate=On(f.Ovoid("Plug",lump,n,.954f,.514f,i%2==1?new Color("a37343"):Brackish,Surface.Bark),mud);
            HcGrow(plate,.771f+i*.058f,.166f,1.838f);
            var chip=f.Ovoid("Slurry",lump,SZ,.342f,.469f,Brackish,Surface.Bark);
            chip.Path.AddRange([lump,lump+radial*.489f,(lump+radial*.768f) with{Z=.058f}]);
            Brief(chip,1.571f+i*.027f,.454f,.722f);
        }
        Brief(f.Light("Seal",q,3.561f,HighSky,Surface.Starburst,.934f),1.581f,.43f,.14f);
        ShoalPool(f,HcFoot(c,m),1.343f,1.183f,2.89f);
        return .433f;
    }
}
