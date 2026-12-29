using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    static Sculptor RetiredWrist()=>new("shelf:wrist:book:Neth","wrist draft",(v,c)=>v.WristDraft(c),.158f,CastMode.Close);
    float WristDraft(Casting c)
    {
        float h=c.Contact;
        c.Beats(.52f,h-.54f,h+.21f,h+.99f);
        var f=c.Stage(0,c.Centre);
        var front=HcCam(c);var side=SZ.Cross(front);var chest=HcChest(c,c.Marks[0]);
        var cobalt=new Color("16465f");var bronze=new Color("ac7037");var steel=new Color("98cbdd");
        var elbow=f.Hub("Elbow",chest-side*1.63f);
        Vector3 Sweep(float t){
            float sweep=Ease(t,h-.45f,h+.1f);
            float join=Ease(t,.19f,h-.47f);
            var wrist=W(c.Source-c.Centre)+W(K9Dir(c))*1.45f+SZ*1.32f;
            var plane=chest+side*(-1.86f+2.91f*sweep-1.53f*Ease(t,h+.15f,h+.56f))
                +front*(.46f+Crest(sweep)*.31f)+SZ*(.42f-.74f*sweep);
            return wrist.Lerp(plane,join);
        }
        elbow.Animate=(p,t)=>{
            p.Node.Position=Sweep(t);
            Seat(p,t,.12f,.45f,h+.45f,h+.78f,new Basis(front,-1.13f+1.68f*Ease(t,h-.45f,h+.13f)));
        };
        for(int i=0;i<6;i++){
            var start=SZ*(.27f*i-.73f);
            Rim(f,elbow,start,SZ,.8f+i*.105f,.24f,i%2==0?bronze:cobalt,10);
            var guard=On(f.Ovoid("Overlapping steel",elbow.Origin+start,SZ,.79f+.09f*i,.46f,steel,Surface.Carving),elbow);
            guard.Natural=true;
            var fin=On(f.Hub("Catching vane",elbow.Origin+start+side*.43f),elbow);
            float delay=i*.026f;
            fin.Animate=(p,t)=>p.Node.Basis=new Basis(front,.87f*(1-Ease(t,h-.27f+delay,h+.02f+delay)));
            Vane(f,fin,"Catch",[Vector3.Zero,side*.47f,side*.63f+SZ*.19f,side*.55f+SZ*.41f],front,.117f,bronze);
        }
        ShotLight(f,c,elbow,front*.48f,c.Light,.41f,h+.43f);
        HcWake(f,"Spray",u=>Sweep(h-.45f+.72f*u),h-.45f,.72f,19,.75f,steel,cobalt);
        HcBurst(c,HcWorld(c.Marks[0]),h,1.2f,13);
        var hook=chest+side*.79f+front*.76f;
        Scored(f,"Counter held",[hook+SZ*.69f,hook,hook+side*.33f-SZ*.2f,hook+side*.65f,hook+side*.47f+SZ*.22f],.11f,steel,h+.12f,.22f,.58f);
        return h-.23f;
    }

    float GallowsStep(Casting c)
    {
        float h=c.Contact;
        c.Beats(.58f,h-.74f,h+.14f,h+1.01f);
        var f=c.Stage(0,c.Centre);
        var black=new Color("21152b");var gold=new Color("ee9e41");var ink=new Color("513579");
        var start=W(c.Source-c.Centre);
        var front=HcCam(c);var side=SZ.Cross(front);
        var d=K9Dir(c);var away=Vector3.Up.Cross(d);
        var land=c.Centre-d*2.63f+away*.77f;
        Vector3 Step(float t){
            float drop=Ease(t,.55f,.91f);
            float outOfSky=Ease(t,.92f,1.17f);
            float landfall=Ease(t,1.14f,h);
            var first=c.Source+d*.65f*drop-Vector3.Up*3.25f*drop;
            var last=land+Vector3.Up*(2.16f*(1-landfall)-.19f*Crest((t-h)/.24f));
            return first.Lerp(last,outOfSky).Lerp(c.Source,Ease(t,h+.24f,h+.99f));
        }
        Perform(c,h+1,Step,t=>new Basis(away,.29f*Crest((t-1.16f)/.51f)),t=>t<.89f||t>1.135f);
        Ground(f,start,4.65f,black,ink,false,2.48f);
        Ground(f,W(land-c.Centre),4.1f,black,gold,false,2.53f);
        foreach(int sign in new[]{-1,1}){
            var r=side*sign;
            var hinge=start+r*1.45f+SZ*.16f;
            var hatch=f.Hub("Trapdoor",hinge);
            hatch.Animate=(p,t)=>Seat(p,t,.04f,.39f,.93f,1.3f,new Basis(front,-sign*1.69f*Ease(t,.51f,.82f)));
            for(int j=0;j<7;j++){
                var at=front*((j-3)*.37f);
                Vane(f,hatch,"Plank",[at,at-r*.68f,at-r*1.44f],SZ,.19f,j%2==0?black:ink,Surface.Plank);
            }
            var post=K9Rise(f,"Gallows",hinge-front*.92f,3.8f,.08f,.43f,.77f,.57f);
            Vane(f,post,"Gallows frame",[Vector3.Zero,SZ*2.6f,SZ*3.53f,SZ*3.53f-r*1.45f],front,.2f,black,Surface.Plank);
            Vane(f,post,"Joint",[SZ*2.7f,SZ*3.44f-r*.79f],front,.13f,gold,Surface.Bronze);
        }
        var cut=W(land-c.Centre)+SZ*.12f;
        HcWake(f,"Collapse",HcBend(start,cut,side*.85f+SZ*.24f),.78f,.45f,23,1.36f,ink,black);
        for(int i=0;i<11;i++){
            var r=side.Rotated(SZ,i*.571f);
            var blast=Brief(f.Light("Shock",cut+r*.6f,1.44f,gold,Surface.Smoke,.83f),h,.58f);
            blast.Travel=r*2.45f+SZ*.68f;
        }
        Slivers(f,cut,W(d),2.91f,18,black,h,.27f);
        Brief(f.Floor("Broken shadow",SZ*.11f,4.55f,gold,Surface.Fracture,.92f),h,.81f);
        HcBurst(c,HcWorld(c.Marks[0]),h,1.51f,16);
        return h-.13f;
    }

    float FinalSentence(Casting c)
    {
        float h=c.Contact;
        c.Beats(.68f,h-.64f,h+.14f,h+.97f);
        var f=c.Stage(0,c.Centre);
        var (hand,_,_)=HcFrame(c);var front=HcCam(c);var side=SZ.Cross(front);
        var fire=new Color("fe5711");var pale=new Color("fff4b5");var dark=new Color("441120");
        HcCharge(f,c,hand,fire,pale,.61f);
        var point=HcChest(c,c.Marks[0])+front*.58f;
        for(int j=0;j<7;j++){
            int k=j;
            float go=.41f+.066f*j,flight=.67f;
            var at=point+(side*.58f-SZ*.16f)*(k-3);
            var path=HcBend(hand,at,side*((k-3)*.33f)+SZ*(1.43f+.16f*(j%3)));
            var letter=HcRide(f,"Verdict",path,0,go,flight);
            letter.Animate=(p,t)=>{
                var close=Ease(t,1.39f,h);
                p.Node.Position=p.Node.Position.Lerp(point,close)+SZ*Crest(close)*.27f;
                Seat(p,t,go-.04f,go+.19f,h,h+.19f,new Basis(front,-.58f*close+.55f*Crest((t-go)/flight)));
            };
            Vane(f,letter,"Serif",[-side*.21f+SZ*.53f,SZ*.38f,-SZ*.51f,side*.14f-SZ*.63f],front,.091f,dark);
            for(int i=0;i<3;i++){
                var origin=SZ*(.27f*i-.18f);
                var arm=side*((k&(1<<i))!=0?.3f:-.3f);
                Vane(f,letter,"Script",[origin,origin+arm+SZ*.16f,origin+arm*.85f+SZ*.33f],front,.071f,fire,Surface.Bronze);
            }
            ShotLight(f,c,letter,front*.1f,pale,go,h+.08f,.62f);
            HcWake(f,"Smoke",path,go,flight,8,.45f,fire,dark);
        }
        var diag=side*.71f-SZ*.79f;
        var burn=Brief(f.Streak("Burned letter",point-diag,point+diag,.76f,fire,.9f,Surface.Flame),h,.67f);
        burn.Sparks=(fire,26,1.24f,.84f);
        HcBurst(c,HcWorld(c.Marks[0]),h,1.14f,11);
        Kits.Particles(this,133,"impact",3,5,HcWorld(c.Marks[0]),c.Clock.Real(h),c.K,c.Tone);
        return .61f;
    }

    float SoulTax(Casting c)
    {
        float h=c.Contact;
        c.Beats(.57f,h-.67f,h+.15f,h+.95f);
        var f=c.Stage(0,c.Centre);
        var (hand,d,_) = HcFrame(c);
        var front=HcCam(c);var side=SZ.Cross(front);
        var heart=HcChest(c,c.Marks[0]);
        var venom=new Color("82e958");var night=new Color("241539");
        var chamber=heart-side*1.42f+front*1.32f+SZ*1.03f;
        GiantLens(c,false);
        HcCharge(f,c,hand,night,venom,.47f);
        HcWake(f,"Draw",HcBend(hand,chamber,side*1.59f),.46f,.41f,22,.82f,venom,night);
        for(int j=0;j<8;j++){
            var ray=side.Rotated(front,j*MathF.Tau/8);
            var vein=HcBend(heart,chamber,ray*(.56f+j*.076f));
            float at=.77f+j*.043f;
            for(int k=0;k<13;k++){
                float u=k/13f;
                var part=Brief(f.Limb("Breath",vein(u),vein(u+.09f),.144f-u*.073f,k%2==0?venom:night,Surface.Mint),
                    at+u*(h-at),.33f);
                part.Travel=ray*.12f;
            }
            var claw=HcRide(f,"Accounting claw",HcBend(hand,chamber+ray*.47f,ray*1.72f),0,.32f+j*.036f,.56f);
            var prior=claw.Animate;
            claw.Animate=(p,t)=>{
                prior?.Invoke(p,t);
                p.Node.Position=p.Node.Position.Lerp(chamber,Ease(t,1.72f,2.04f));
            };
            HcGrow(On(f.Limb("Barb",hand,hand-ray*.39f+SZ*.47f,.21f,night,Surface.Carving,kind:Shape.Cone),claw),.34f,.23f,1.99f);
        }
        var debt=HcGrow(f.Ovoid("Uncollected tithe",chamber,SZ,1.02f,1.4f,venom,Surface.Mint),.93f,.71f,2.29f,.12f);
        var fold=HcBend(chamber,heart,front*.37f+SZ*.23f);
        debt.Animate=(p,t)=>{
            float u=Ease(t+.93f,2.03f,2.37f);
            p.Node.Position=fold(u);
            p.Node.Scale*=1-.93f*u;
        };
        HcWake(f,"Trapped breath",fold,2.03f,.33f,9,.51f,venom,night);
        Brief(f.Light("Lock",heart+front*.3f,1.76f,venom,Surface.Corona,.89f),2.26f,.36f,.31f);
        debt.Sparks=(venom,24,1.32f,.89f);
        HcLamp(debt,c,venom,3.9f,2.41f,0,1.49f);
        Brief(f.Light("Seal",chamber,2.94f,venom,Surface.Starburst,.84f),h,.51f);
        HcBurst(c,HcWorld(c.Marks[0]),h,.89f,7);
        return .39f;
    }

    float Condemned(Casting c)
    {
        float h=c.Contact;
        c.Beats(.71f,h-.51f,h+.18f,h+.95f);
        var f=c.Stage(0,c.Centre);
        var front=HcCam(c);var x=SZ.Cross(front);
        var point=HcChest(c,c.Marks[0])+front*.52f;
        var wood=new Color("48202a");var ink=new Color("181526");var ash=new Color("d7a972");
        var hinge=point+SZ*1.49f-x*.9f;
        var foot=-x*1.87f-front*.24f;
        Ground(f,foot,4.16f,wood,ash,false,2.67f);
        var gallows=K9Rise(f,"Warrant post",foot,4.16f,.15f,.52f,1.96f,.44f);
        var bracket=hinge-foot;
        Vane(f,gallows,"Upright",[-SZ*.35f,SZ*1.48f,SZ*bracket.Z,bracket,bracket+x*1.25f],front,.135f,wood,Surface.Plank);
        Vane(f,gallows,"Brace",[SZ*(bracket.Z-.86f),bracket],front,.091f,ash,Surface.Bronze);
        Rim(f,gallows,bracket,front,.4f,.29f,ash);
        GiantLens(c,false);
        var board=f.Hub("Hanging writ",hinge);
        board.Animate=(p,t)=>{
            float fold=Ease(t,1.04f,h);
            p.Node.Position=hinge+x*(.85f*fold)+SZ*(.23f*fold-4.16f*(1-Ease(t,.15f,.67f))-4.46f*Ease(t,1.96f,2.4f));
            p.Node.Basis=new Basis(front,-.96f*(1-fold)+.18f*Crest((t-h)/.31f));
        };
        for(int j=0;j<4;j++){
            var at=-SZ*(1.66f+.33f*j);
            Vane(f,board,"Rough plank",[at-x*1.34f,at,at+x*(1.31f-.046f*j)],front,.18f,j%2==0?ash:wood,Surface.Plank);
        }
        foreach(int s in new[]{-1,1}){
            Vane(f,board,"Wire",[Vector3.Zero,x*s*.87f-SZ*1.64f],front,.058f,ink,Surface.Bronze);
            Vane(f,board,"Cross",[x*.74f*s-SZ*1.56f+front*.22f,-SZ*2.1f+front*.22f,-x*.74f*s-SZ*2.69f+front*.22f],front,.105f,ink);
            var guard=f.Ovoid("Defense",point+x*s*.39f,SZ,.73f,1.54f,ink,Surface.Bronze);
            guard.Animate=(p,t)=>{
                float tear=Ease(t,.91f,1.31f);
                p.Node.Position+=x*(s*1.17f*tear)-SZ*(2.36f*(1-Ease(t,.18f,.58f))+2.67f*Ease(t,1.14f,1.55f));
                p.Node.Basis=new Basis(front,s*tear*.97f);
            };
            Slivers(f,point+x*s*.74f,x*s,.87f,5,ink,1.07f,.15f);
        }
        HcLamp(board,c,ash,3.52f,1.98f,.76f,h+.22f);
        Slivers(f,point,x,1.53f,9,wood,h);
        HcBurst(c,HcWorld(c.Marks[0]),h,1.24f,10);
        return .61f;
    }
}
