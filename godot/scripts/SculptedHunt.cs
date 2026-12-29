using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    float OuterRake(Casting c)
    {
        float h=c.Contact;
        c.Beats(.25f,h-.17f,h+.09f,h+.71f);
        var f=c.Stage(0,c.Centre);
        var (_,d,left)=HcFrame(c);
        var ochre=new Color("af5024");var nail=new Color("ffde91");
        for(int j=-1;j<=1;j++){
            var a=-d*1.54f+left*(.41f*j-.86f)+HcCam(c)*.51f;
            var b=d*1.61f+left*(.53f*j+.62f)+HcCam(c)*.51f;
            Vector3 Gouge(float u)=>a.Lerp(b,u)+SZ*(.09f+1.05f*MathF.Pow(1-u,3))+left*(.42f*Crest(u));
            var path=Enumerable.Range(0,10).Select(i=>Gouge(i/9f)).ToArray();
            Scored(f,"Furrow",path,.14f,ochre,h-.17f,.24f,.47f,Surface.Masonry);
            for(int k=0;k<8;k++)Brief(f.Streak("Hot edge",path[k]+SZ*.26f,path[k+2]+SZ*.23f,.46f,nail,.96f),h-.17f+k*.031f,.34f);
            Slivers(f,b,d,.82f,4,ochre,h+.05f,.11f);
        }
        var turf=Brief(f.Add("Divot",Shape.BevelBlock,d,.43f,.26f,new Color("725026"),Surface.Bark),h+.08f,.59f);
        Arc(turf,d,d*2.3f+left,.98f,8);turf.SpinDegreesPerSecond=612;
        HcBurst(c,HcWorld(c.Marks[0],.23f),h,.71f,5);
        return h-.17f;
    }
    float QuarryCry(Casting c)
    {
        float h=c.Contact;
        c.Beats(.31f,.52f,h+.12f,h+.8f);
        var f=c.Stage(0,c.Centre);
        var (_,d,left)=HcFrame(c);
        var mouth=W(c.Source-c.Centre)+d*1.58f+SZ*1.48f;
        var pt=HcChest(c,c.Marks[0]);
        var scent=new Color("fb7839");var heat=new Color("ffe270");
        HcCharge(f,c,mouth,scent,heat,.48f);
        var bark=HcRide(f,"Throat",HcBend(mouth,pt,HcCam(c)*1.19f),0,.46f,h-.46f);
        var breath=On(f.Add("Scent knot",Shape.Sphere,mouth,.63f,.63f,heat,Surface.Plasma,glow:.72f),bark);
        HcGrow(breath,.11f,.31f,h,.12f);
        HcLamp(bark,c,scent,3.9f,2.3f,.19f,h+.11f);
        breath.Sparks=(heat,21,.86f,.32f);
        HcWake(f,"Exhalation",HcBend(mouth,pt,HcCam(c)*1.19f),.46f,h-.46f,14,.79f,heat,scent);
        for(int i=0;i<5;i++){
            float a=i*1.2566f;
            Vector3 Lure(float u)=>mouth.Lerp(pt,u)+HcCam(c)*(1.19f*Crest(u))+(SZ*MathF.Cos(a+u*4)+left*MathF.Sin(a+u*4))*(.07f+.92f*Crest(u));
            for(int j=0;j<14;j++)Brief(f.Streak("Call",Lure(j/15f),Lure((j+2)/15f),.23f,i%2==0?scent:heat,.81f),.46f+j*.039f,.21f);
        }
        var near=HcCam(c);var x=SZ.Cross(near);
        var apex=pt+near*.51f+SZ*.8f;
        foreach(int i in new[]{1,-1})
            Scored(f,"Scent",[apex,apex+x*.51f*i+SZ*.72f,apex+x*.18f*i+SZ*.52f],.119f,scent,h,.17f,.55f);
        HcBurst(c,HcWorld(c.Marks[0]),h,.88f,6);
        return .46f;
    }
    float HipSlam(Casting c)
    {
        float h=c.Contact;
        c.Beats(.46f,.74f,h+.21f,h+.79f);
        var f=c.Stage(0,c.Centre);
        var d=K9Dir(c);var cross=d.Cross(Vector3.Up);
        float Turn(float t)=>Ease(t,.52f,h)*(1-Ease(t,h+.09f,h+.54f));
        Perform(c,h+.82f,t=>c.Source.Lerp(c.Centre-d*1.21f,Ease(t,.16f,h)*(1-Ease(t,h+.13f,h+.81f)))
            +cross*Crest(t/h)*1.15f-Vector3.Up*(.14f*Turn(t)),t=>new Basis(Vector3.Up,Turn(t)*1.42f));
        HuntingStride(c,.05f,.69f,1.78f);
        HuntingStride(c,h+.19f,h+.8f,1.93f);
        var clay=new Color("3a6fae");var dust=new Color("ffb84c");
        for(int i=0;i<5;i++){
            var from=W(cross)*(.32f*(i-2))+SZ*.12f;
            var to=from+W(d)*(1.95f+.29f*(i%3));
            Brief(f.Streak("Skid",from,to,.42f,dust,.8f),h+.022f*i,.45f);
            Slivers(f,to,W(d),.75f,3,clay,h+.12f,.15f);
        }
        Brief(f.Floor("Displaced earth",SZ*.08f,3.98f,clay,Surface.Fracture,.85f),h,.62f,.21f);
        HcBurst(c,HcWorld(c.Marks[0]),h,1.21f,9);
        Quake(c,h,.114f,.21f);
        return .69f;
    }
    float JawAges(Casting c,int tracks)
    {
        float h=c.Contact;
        c.Beats(.54f,1.19f,h+.13f,h+.99f);
        var f=c.Stage(0,c.Centre);
        var d=K9Dir(c);var side=Vector3.Up.Cross(d);
        var rock=new Color("763725");var ore=new Color("f6ca63");var bone=new Color("b8986f");
        GiantLens(c,false);
        var a=W(d);var x=W(side);
        var fulcrum=-a*.87f;
        HuntingStride(c,.06f,1.03f,1.56f);
        HuntingStride(c,h+.26f,h+.96f,1.93f);
        float Snap(float t)=>Ease(t,h-.23f,h)*(1-Ease(t,h+.08f,h+.37f));
        Perform(c,h+.96f,t=>c.Source.Lerp(c.Centre-d*2.31f,Ease(t,.09f,1.29f)*(1-Ease(t,h+.19f,h+.94f))),
            t=>new Basis(side,.18f*Crest((t-.53f)/.91f)-.27f*Snap(t)));
        for(int i=0;i<4;i++){
            var pos=fulcrum+SZ*(.36f+.39f*i);
            var slab=f.Hub("Stratum",pos);int layer=i;
            float when=h-.045f*i;
            slab.Animate=(p,t)=>{
                float split=Ease(t,when,when+.28f);
                p.Node.Position=pos+split*(x*(layer%2==0?-1:1)*1.31f-SZ*2.19f)-SZ*2.15f*(1-Ease(t,.17f+.14f*layer,.41f+.15f*layer));
                p.Node.Basis=new Basis(a,split*(layer-1.5f));
            };
            Vane(f,slab,"Shale",[-x*1.17f,-x*.5f,x*.62f,x*1.19f],a,.29f,rock.Lightened(i*.08f),Surface.Masonry);
            Vane(f,slab,"Seam",[-x*1.08f+SZ*.14f,SZ*.18f,x*1.11f+SZ*.16f],a,.085f,ore);
            Slivers(f,pos,a,.97f+i*.29f,7,rock,when,.24f);
        }
        foreach(int sign in new[]{1,-1}){
            var pivot=fulcrum-a*1.4f+SZ*1.25f;
            var jaw=f.Hub("Fossil jaw",pivot);
            jaw.Animate=(p,t)=>{
                p.Node.Position=pivot-SZ*3.46f*(1-Ease(t,.76f,1.2f)+Ease(t,h+.1f,h+.5f));
                p.Node.Basis=new Basis(x,sign*(-.41f+.65f*Snap(t)));
            };
            var tip=a*2.14f+SZ*sign*.51f;
            foreach(int edge in new[]{-1,1}){
                var arc=x*.71f*edge;
                Vane(f,jaw,"Jawbone",[Vector3.Zero,arc+a*.61f+SZ*sign*.49f,arc*.92f+tip-a*.4f,tip],x,.27f,bone,Surface.Ivory);
                for(int i=0;i<4;i++){
                    var pt=pivot+arc*(.89f-.084f*i)+a*(.88f+i*.34f)+SZ*sign*.52f;
                    On(f.Limb("Serration",pt,pt-SZ*sign*(i==2&&tracks>=2?1.04f:.54f),.21f,i==2?ore:bone,Surface.Ivory,kind:Shape.Cone),jaw);
                }
            }
        }
        Ground(f,fulcrum,5.12f,rock,ore,false,h+.81f);
        HcBurst(c,HcWorld(c.Marks[0]),h,1.4f,12);
        Quake(c,h,.125f,.19f);
        return 1.28f;
    }
    float ApexHunt(Casting c,int tracks)
    {
        float h=c.Contact;
        c.Beats(.75f,h-.54f,h+.16f,h+1.03f);
        var f=c.Stage(0,c.Centre);
        var d=K9Dir(c);var right=Vector3.Up.Cross(d);
        var chest=HcChest(c,c.Marks[0]);
        var crimson=new Color("981b1d");var amber=new Color("ffbc67");
        var mark=c.Centre-d*1.29f;
        Vector3 Prowl(float t){
            float step=Ease(t,.13f,.43f)+Ease(t,.46f,.78f);
            float leap=Ease(t,.94f,h),u=Math.Clamp((t-1.06f)/.54f,0,1);
            float pull=Ease(t,h+.17f,h+.94f);
            return (c.Source+d*(step*.78f)+right*(.37f*MathF.Sin(step*2.78f))).Lerp(mark,leap).Lerp(c.Source,pull)
                +Vector3.Up*(3.99f*u*(1-u)*1.23f-.21f*Crest((t-.59f)/.54f)) + right*(1.12f*Crest(pull));
        }
        Perform(c,h+1,Prowl,t=>new Basis(right,.34f*Crest((t-1.02f)/.39f)-.27f*Crest((t-1.37f)/.42f)));
        var actor=Figures[c.Who.Id];
        HuntingStride(c,.08f,1.06f,.91f);
        HuntingStride(c,h+.24f,h+.97f,1.87f);
        var camera=Camera.Transform;
        if(!c.Clock.Fast){
            var lens=actor.CreateTween();
            lens.TweenMethod(Callable.From<float>(a=>{
                float t=c.Clock.Map(a),k=Ease(t,.05f,.72f)*(1-Ease(t,h+.11f,h+.81f));
                var aim=Prowl(t)+Vector3.Up*1.08f+d*1.07f;
                var eye=aim+camera.Basis.Z*10.61f+right*1.48f-Vector3.Up*1.63f;
                Camera.Transform=camera.InterpolateWith(new Transform3D(Basis.Identity,eye).LookingAt(aim,Vector3.Up),k);
            }),0f,c.Clock.Real(h+.88f),c.Clock.Real(h+.88f));
            lens.TweenCallback(Callable.From(()=>Camera.Transform=camera));
        }
        for(int i=0;i<3;i++){
            float t=.35f+.32f*i;
            var toe=W(Prowl(t)-c.Centre)+W(right)*(.38f*(i%2==0?1:-1));
            Brief(f.Floor("Footfall",toe+SZ*.03f,1.88f,crimson,Surface.Pawprint,.92f),t,.49f,.24f);
            Slivers(f,toe,-W(d),.86f,6,new Color("65432a"),t,.13f);
            Quake(c,t,.042f,.083f);
        }
        for(int j=-1;j<=1;j++){
            Vector3 Path(float u)=>W(Prowl(1.04f+u*.56f)-c.Centre)+W(d)*1.28f+W(right)*(.44f*j)+SZ*1.22f;
            HcWake(f,"Pounce",Path,1.04f,.56f,14,.55f,amber,crimson);
        }
        HcBurst(c,HcWorld(c.Marks[0]),h,1.5f,14);
        for(int i=0;i<tracks;i++){
            float at=h+.08f+.09f*i;
            var end=W(Prowl(at+.41f)-c.Centre)+SZ*.89f;
            var path=HcBend(chest,end,SZ*(1.32f-.28f*i)+W(right)*(.71f*i-.61f));
            var life=HcRide(f,"Vitality",path,0,at,.41f);
            var mote=On(f.Add("Pulse",Shape.Sphere,chest,.57f,.57f,amber,Surface.Plasma,glow:.94f),life);
            HcGrow(mote,at,.07f,at+.37f);
            HcLamp(life,c,amber,2.2f,1.65f,at,at+.44f);
            HcWake(f,"Draw",path,at,.41f,11,.38f,amber,crimson);
        }
        return h;
    }
    void HuntingStride(Casting c,float from,float to,float pace)
    {
        var animation=Figures[c.Who.Id].CreateTween();
        animation.TweenInterval(c.Clock.Real(from));
        animation.TweenCallback(Callable.From(()=>Play(c.Who.Id,"Run",pace/Math.Max(.5f,c.K),.06f)));
        animation.TweenInterval(c.Clock.Real(to)-c.Clock.Real(from));
        animation.TweenCallback(Callable.From(()=>Play(c.Who.Id,"Stand",1,.1f)));
    }

    float RaceBeast(Casting c,int tracks)
    {
        float h=c.Contact;
        c.Beats(.56f,1.11f,h+.13f,h+1.07f);
        var f=c.Stage(0,c.Centre);
        var d=K9Dir(c);var side=d.Cross(Vector3.Up);
        Vector3 Flank(float t){
            float u=Ease(t,.1f,h),leave=Ease(t,h+.1f,h+1f);
            var tangent=c.Centre-d*1.89f+side*.51f;
            return c.Source.Lerp(tangent,u).Lerp(c.Source,leave)+side*(2.16f*Crest(u)-1.08f*Crest(leave));
        }
        Perform(c,h+1.02f,Flank,t=>new Basis(d,.36f*Crest((t-.31f)/1.15f))*
            new Basis(Vector3.Up,-.62f*Crest(t/.91f)+.76f*Crest((t-.86f)/.93f)+Mathf.Tau*Ease(t,h+.01f,h+.99f)));
        HuntingStride(c,.09f,1.1f,1.46f);
        HuntingStride(c,h+.21f,h+.99f,1.8f);
        var fire=new Color("ef8c2d");var speed=new Color("ffe694");
        for(int i=0;i<9;i++){
            float t=.17f+i*.144f;
            var sole=W(Flank(t)-c.Centre)+W(side)*(i%2==0?.44f:-.44f);
            Brief(f.Floor("Stride",sole+SZ*.09f,1.61f,speed,Surface.Pawprint,.87f),t,.77f,.24f);
            Slivers(f,sole,-W(d),.78f,3,new Color("76412c"),t,.098f);
        }
        Vector3 Course(float u)=>W(Flank(.24f+u*1.35f)-c.Centre)+SZ*.69f;
        HcWake(f,"Slipstream",Course,.24f,1.35f,27,.83f,speed,fire);
        var chest=HcChest(c,c.Marks[0]);
        for(int i=-1;i<2;i++){
            Vector3 Trail(float u)=>Course(u)+W(side)*i*.48f+SZ*(.38f*i+.33f);
            for(int j=0;j<18;j++)Brief(f.Streak("Draft",Trail(j/19f),Trail((j+2)/19f),.22f,speed,.82f),.26f+j*.071f,.32f);
            Brief(f.Streak("Cut",Trail(1),chest+W(d)*.6f+SZ*.51f*i,.36f,speed,.92f),h-.07f,.22f);
        }
        HcBurst(c,HcWorld(c.Marks[0]),h,1.31f,13);
        if(tracks>=3)foreach(int m in FourthSide(c)){
            var end=W(Places[m]-c.Centre)+SZ*.29f;
            var slip=HcBend(chest,end,SZ*1.1f-W(side)*1.63f);
            HcWake(f,"Downwind",slip,h+.07f,.63f,15,.49f,speed,fire);
            for(int j=0;j<14;j++)Brief(f.Streak("Return",slip(j/15f),slip((j+2)/15f),.26f,speed,.92f),h+.06f+j*.04f,.25f);
            Brief(f.Floor("Sprint",end-SZ*.16f,2.83f,fire,Surface.Slipstream,.9f),h+.65f,.41f,.35f);
        }
        return h;
    }
    float Territory(Casting c,int tracks)
    {
        float h=c.Contact;
        c.Beats(.71f,.99f,h+.14f,h+1.07f);
        var f=c.Stage(0,c.Centre);
        var (_,d,left)=HcFrame(c);
        var side=Vector3.Up.Cross(K9Dir(c));
        var amber=new Color("ff9e39");var sand=new Color("ffe69a");
        var sole=W(c.Source-c.Centre);var maw=sole+d*1.65f+SZ*1.7f;
        Perform(c,h+.57f,t=>c.Source+Vector3.Up*(.13f*Crest(t/.69f)-.13f*Crest((t-.69f)/.38f)),
            t=>new Basis(side,.25f*Crest(t/1.02f)-.23f*Crest((t-1)/.67f)));
        for(int i=0;i<2;i++){
            var pt=sole+left*(i==0?.58f:-.58f);
            Slivers(f,pt,-d,1.42f,7,new Color("734a2c"),.24f+i*.34f,.15f);
            Quake(c,.24f+i*.34f,.052f,.12f);
        }
        HcCharge(f,c,maw,amber,sand,.91f);
        var throat=f.Hub("Larynx",maw);
        HcLamp(throat,c,amber,4.68f,4.1f,.45f,1.22f);
        var plume=Brief(f.Light("Roar",maw,2.58f,amber,Surface.Corona,.91f),.61f,.65f,.15f);
        plume.Sparks=(sand,37,1.46f,.42f);
        for(int k=-4;k<=4;k++){
            var rim=left*(k*.78f);
            var path=HcBend(maw,rim+SZ*.19f,-SZ*.65f+rim*.23f);
            HcWake(f,"Rolling thunder",path,.84f,.76f,10,.93f,k%2==0?amber:new Color("6fdcff"),new Color(k%2==0?"94401f":"5f9cb8"));
            var ripple=Brief(f.Floor("Wind shear",path(.62f) with{Z=.12f},2.01f,new Color("8fe6ff"),Surface.Wave,.84f),1.24f,.48f,.19f);
            ripple.Travel=d*2.9f;
            Slivers(f,rim,d,.92f,4,new Color("a77537"),1.49f,.16f);
        }
        float range=c.Marks.Max(m=>Math.Abs(W(Places[m]-c.Centre).Dot(left)))+1.21f;
        for(int j=0;j<3;j++){
            float go=.84f+j*.086f;
            for(int i=-14;i<=14;i++){
                float section=i/14f;
                Vector3 Front(float u,float a)=>maw.Lerp(left*range*a+SZ*.61f,u)+SZ*(.39f+.37f*j)*Crest(u)
                    -d*(a*a*.96f*Crest(u)+j*.41f*u);
                var carrier=HcRide(f,"Pressure",u=>Front(u,section),0,go,h-go);
                var link=On(f.Streak("Sound wall",maw-left*.18f,maw+left*.18f,.36f,j==0?sand:j==1?new Color("6fdcff"):amber,.45f),carrier);
                HcGrow(link,go,.24f,h+.04f,.21f);
                if(i%3==0){
                    var roll=Brief(f.Light("Rolling dust",left*section*range+SZ*.21f,1.49f,amber,Surface.Smoke,.56f),h-.04f+j*.047f,.74f,.17f);
                    roll.Travel=d*(1.15f+j*.33f)+SZ*.91f;roll.Blend=Blend.Alpha;
                }
            }
        }
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i];var foot=W(Places[m]-c.Centre);
            bool up=i==0&&tracks>0;
            for(int j=0;j<7;j++){
                var a=left.Rotated(SZ,j*.898f);
                var near=foot+a*.76f+SZ*.17f;
                var far=foot+a*.42f+SZ*2.08f;
                Brief(f.Streak("Answer",up?near:far,up?far:near,.33f,up?sand:amber,.86f),h+.014f*j,.46f,.28f).Travel=SZ*(up?.59f:-.31f);
            }
            Brief(f.Floor("Territory",foot+SZ*.11f,3.43f,amber,Surface.Wave,.85f),h,.89f,.34f);
            HcBurst(c,HcWorld(m),h,1.03f,9);
        }
        return .95f;
    }
    float BoneKing(Casting c)
    {
        float h=c.Contact;
        c.Beats(1f,1.28f,h+.11f,h+1.07f);
        var f=c.Stage(0,c.Centre);
        var (hand,d,_)=HcFrame(c);
        var ivory=new Color("b59269");var ruby=new Color("b92428");var earth=new Color("603529");
        var front=HcCam(c);
        var root=hand-d*.61f-SZ*hand.Z+SZ*.13f;
        HcWake(f,"Fault",HcLob(root,SZ*.17f,.06f),.08f,.35f,17,.56f,ruby,earth);
        var bed=c.Stage(.27f,c.Centre);
        Ground(bed,Vector3.Zero,4.79f,ruby,ivory,false,2.38f);
        var tomb=f.Hub("Grave glow",SZ*.4f);
        HcLamp(tomb,c,ruby,4.74f,4.75f,.39f,2.31f);
        for(int i=0;i<11;i++){
            float go=.39f+.041f*i;
            var radial=front.Rotated(SZ,i*2.856f);
            var across=SZ.Cross(radial);var baseAt=radial*1.96f;
            float tall=(1.98f+.36f*(i%4))*(radial.Dot(front)>.52f?.68f:1);
            var rib=f.Hub("Fossil",baseAt);
            rib.Animate=(p,t)=>{
                float close=Ease(t,1.27f,h),sink=Ease(t,h+.07f,h+.59f);
                p.Node.Position=baseAt-SZ*(tall+.44f)*(1-Ease(t,go,go+.32f)+sink)-radial*(.29f*close);
                p.Node.Basis=new Basis(across,.21f-.96f*close);
            };
            Vane(f,rib,"Rib",[-SZ*.39f,SZ*tall*.28f+radial*.09f,SZ*tall*.71f,SZ*tall*.9f-radial*.24f],across,.28f,ivory,Surface.Ivory);
            var tip=baseAt+SZ*tall*.84f-radial*.15f;
            On(f.Limb("Broken tooth",tip,tip+SZ*tall*.24f-radial*.36f,.38f,ivory,Surface.Ivory,kind:Shape.Cone),rib);
            Rim(f,rib,SZ*.49f,SZ,.58f,.32f,earth,8);
            Slivers(f,baseAt,radial,.87f,4,earth,go+.14f,.14f);
            Slivers(f,radial*.73f+SZ*.73f,radial,1.23f,5,ivory,h,.16f);
        }
        HcBurst(c,HcWorld(c.Marks[0]),h,1.5f,19);
        Brief(f.Floor("Burial",SZ*.13f,4.67f,ruby,Surface.Fracture,.94f),h,.92f,.23f);
        return .19f;
    }
}
