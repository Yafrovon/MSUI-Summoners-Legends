using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    // Single-use preview inputs. The combat resolver will supply the affected ally and
    // the actual spent slots before these actions can enter the live roster.
    public sealed record TreasuryCase(int Robbed,bool Awakened,IReadOnlyDictionary<int,int> Spent);
    public TreasuryCase? TreasuryPreview { get; set; }

    // A hinged vault standing across the lane. The two opposed catches are mechanical
    // beats. Only the closing pressure reaches the enemy line.
    float SealVault(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.72f,.94f,hit+.21f,hit+1.04f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (jaw,d,wing)=HcFrame(c);
        var face=HcCam(c);var x=SZ.Cross(face);
        var bronze=new Color("b65719");var metal=new Color("28172a");var fire=new Color("ff6927");var rim=new Color("ffdf81");
        var foot=face*.38f-d*4.36f-x*2.67f;
        var center=foot+SZ*2.02f;
        HcCharge(f,c,jaw,fire,rim,.37f);
        Ground(f,foot,5.4f,metal,fire,false,2.68f);
        foreach(int sign in new[]{-1,1}){
            var arc=HcBend(jaw,foot+SZ*.17f,wing*sign*1.13f+SZ*.89f);
            HcWake(f,"Forge breath",arc,.08f,.36f,18,1.14f,rim,fire);
            var spark=HcRide(f,"Spark",arc,0,.08f,.36f);
            Brief(On(f.Light("Fusing heat",jaw,1.52f,fire,Surface.Flame,.98f),spark),.05f,.56f,.19f);
        }
        var mount=K9Rise(f,"Vault carriage",center,5.17f,.29f,.45f,2.06f,.46f);
        mount.Hinge=x;mount.Turn.AddRange([(.29f,-42),(.77f,-9),(1.74f,-9),(2.43f,-84)]);
        foreach(float diameter in new[]{4.47f,4.04f,3.16f,1.21f}){
            var ring=On(f.Add("Cast bezel",Shape.Torus,center+face*.19f,diameter,diameter,
                diameter==4.04f?metal:bronze,Surface.Bronze,Aim(face)),mount);
            ring.Thickness=diameter==4.04f?.096f:.058f;ring.Segments=32;ring.Natural=true;
        }
        var tumbler=On(f.Hub("Combination",center),mount);
        tumbler.Hinge=face;tumbler.Turn.AddRange([(.51f,-108),(1.09f,12),(1.37f,-11),(1.56f,0)]);
        for(int j=0;j<12;j++){
            var r=SZ.Rotated(face,j*Mathf.Tau/12);
            var across=face.Cross(r);
            var leaf=On(f.Hub("Sliding leaf",center+r*1.91f),tumbler);
            float at=.54f+.025f*j;
            leaf.Hinge=across;
            leaf.Turn.AddRange([(0,88),(at,88),(at+.35f,0),(1.92f,0),(2.18f,82)]);
            Forged(f,leaf,"Black iron",[-r*.04f,-r*.69f,-r*1.53f],face,'K',.37f,j%2==1?metal:bronze,Surface.Carving);
            Forged(f,leaf,"Gilded tooth",[face*.32f,face*.32f-r*.48f+across*.18f,face*.32f-r*1.28f],face,'V',.091f,rim,Surface.Ivory);
            var stud=On(f.Ovoid("Hot rivet",center+r*1.98f+face*.41f,face,.22f,.18f,rim,Surface.Bronze),mount);
            stud.Natural=true;
        }
        On(f.Ovoid("Pressure core",center,face,1.13f,.83f,fire,Surface.Plasma),mount);
        foreach(int sign in new[]{-1,1}){
            float at=sign<0?1.09f:1.39f;
            var p=center+x*sign*1.73f+face*.68f+SZ*sign*.19f;
            var bolt=On(f.Hub("Dog bolt",p),mount);
            bolt.Path.AddRange([p,p,p-x*sign*1.05f,p-x*sign*1.05f,p]);
            bolt.PathAt.AddRange([0,at-.18f,at,1.83f,2.02f]);
            Forged(f,bolt,"Bolt",[-x*.7f,x*.7f],SZ,'P',.177f,rim,Surface.Bronze);
            var flash=Brief(On(f.Light("Catch",p-x*sign*1.05f,1.87f,fire,Surface.Spark,.97f),mount),at,.34f,.13f);
            flash.Sparks=(rim,21,1.83f,.68f);
        }
        HcLamp(mount,c,fire,5.2f,3.3f,.43f,2.31f);
        Brief(On(f.Light("Compression",center+face*.93f,4.47f,rim,Surface.Starburst,.96f),mount),1.37f,.47f,.18f);
        foreach(int m in c.Marks){
            var target=HcChest(c,m);
            var wave=HcBend(center,target,SZ*.91f);
            HcWake(f,"Venting",wave,1.32f,.28f,17,1.04f,rim,fire);
            var jet=HcRide(f,"Pneumatic pulse",wave,0,1.32f,.28f);
            Brief(On(f.Light("Comet",center,2.18f,rim,Surface.Flame,.96f),jet),1.35f,.41f,.12f);
            HcBurst(c,Places[m]+Vector3.Up,hit,1.18f,10);
            var ring=Brief(f.Add("Pressure ring",Shape.Torus,target,2.29f,2.29f,fire,Surface.Mint),hit,.62f,.23f);
            ring.Thickness=.17f;ring.GrowFrom=.2f;ring.Travel=SZ*.69f;
        }
        return .42f;
    }

    // Two halves of a buried seam come apart underneath the formation. The first
    // contact fractures the armor. The second drives wedges up through the split.
    float RendVault(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.61f,1.04f,hit+.39f,hit+1.02f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (jaw,dir,left)=HcFrame(c);
        var near=HcCam(c);
        var a=W(Places[c.Marks.First()]-c.Centre);var b=W(Places[c.Marks.Last()]-c.Centre);
        var x=a.DistanceTo(b)>.2f?(b-a).Normalized():left;var y=SZ.Cross(x);
        var teal=new Color("168b99");var slate=new Color("152741");var gold=new Color("ffbc35");var glint=new Color("fff3aa");
        HcCharge(f,c,jaw,teal,glint,.44f);
        var course=HcBend(jaw,SZ*.21f,dir*.36f+SZ*.87f);
        HcWake(f,"Hammer spark",course,.11f,.44f,19,1.03f,glint,teal);
        var bur=HcRide(f,"Burrowing ice",course,0,.11f,.44f);
        Brief(On(f.Light("Drill",jaw,1.76f,glint,Surface.Spark,.99f),bur),.1f,.61f,.11f);
        Vector3 Seam(int k)=> (b-a+x*2.92f)*(k/16f)+SZ*.16f+y*(.25f*MathF.Sin(k*1.71f));
        for(int i=-8;i<8;i++){
            float at=.51f+MathF.Abs(i)*.074f;
            var p=Seam(i);var q=Seam(i+1);
            Brief(f.Floor("Undercut",p,2.24f,slate,Surface.Fracture,.93f),at,2.56f-at,.21f);
            HcGrow(f.Limb("Mineral seam",p,q,.235f,gold,Surface.Mint),at,.12f,2.51f);
            foreach(int sign in new[]{-1,1}){
                var v=y*sign;
                var root=(p+q)*.5f+v*.37f;
                var crust=K9Rise(f,"Parting crust",root,1.13f,at+.07f,.29f,2.15f,.26f);
                crust.Hinge=x;crust.Turn.AddRange([(1.35f,0),(1.61f,sign*56),(2.32f,0)]);
                Forged(f,crust,"Lode",[Vector3.Zero,v*.65f,v*1.13f],x,'P',.29f,i%2==0?slate:teal,Surface.Masonry);
                Forged(f,crust,"Edge",[SZ*.25f,SZ*.25f+v*.65f],x,'V',.083f,gold,Surface.Ivory);
            }
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre);
            CrackGuard(f,HcChest(c,m)+SZ*.67f+near*.46f,near,hit);
            HcBurst(c,Places[m]+Vector3.Up*.72f,hit,.81f,7);
            for(int k=0;k<6;k++){
                var r=x.Rotated(SZ,k*Mathf.Tau/6);
                var start=foot+r*.62f;
                float h=1.92f+.68f*(k%3)-.63f*r.Dot(near);
                var wedge=K9Rise(f,"Gem thrust",start,h+.86f,1.72f+.012f*k,.15f,2.06f+.018f*k,.32f);
                wedge.Hinge=r.Cross(SZ);wedge.Turn.AddRange([(1.89f,0),(2.11f,26),(2.43f,0)]);
                var column=On(f.Add("Basalt",Shape.Cylinder,start+SZ*h*.47f,.91f,h,slate,Surface.Masonry),wedge);
                column.Segments=6;
                var cap=On(f.Add("Gold cap",Shape.Cylinder,start+SZ*h*.96f,.92f,.19f,gold,Surface.Bronze),wedge);
                cap.Segments=6;
                Forged(f,wedge,"Mineral seam",[near*.46f,near*.46f+SZ*h*.59f+x*.23f,near*.46f+SZ*h],r.Cross(SZ),'V',.115f,glint,Surface.Ivory);
                var splinter=Brief(f.Ovoid("Crystal chip",start+SZ*1.13f,r,.19f,.48f,gold,Surface.Ivory),1.89f+.013f*k,.48f,.14f);
                Arc(splinter,splinter.Origin,foot+r*1.83f,1.32f);
            }
            HcBurst(c,Places[m]+Vector3.Up,hit+.32f,1.23f,13);
        }
        Quake(c,1.92f,.17f,.14f);
        return .44f;
    }

    float ThiefScale(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.70f,.94f,hit+.19f,hit+1.04f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (jaw,d,left)=HcFrame(c);
        var near=HcCam(c);var x=SZ.Cross(near);
        var gold=new Color("ffa535");var pale=new Color("ffed9e");var jade=new Color("88ffad");var dark=new Color("352137");
        var thief=HcChest(c,c.Marks[0]);
        var robbed=TreasuryPreview?.Robbed??c.Who.Id;
        var source=HcChest(c,robbed);
        var foot=near*1.74f-d*3.71f;
        var beam=foot+SZ*2.69f;
        var theft=HcBend(source,thief,left*.76f+SZ*1.54f);
        var coin=HcRide(f,"Theft",theft,0,.11f,.43f);
        Brief(f.Light("Lost blessing",source,2.36f,pale,Surface.Spark,.96f),0,.38f,.16f);
        HcGrow(On(f.Ovoid("Stolen blessing",source,near,.84f,.18f,gold,Surface.Ivory),coin),.06f,.13f,.59f);
        HcWake(f,"Pickpocket",theft,.11f,.43f,15,.74f,pale,gold);
        HcCharge(f,c,jaw,gold,jade,.55f);
        Ground(f,foot,4.37f,dark,gold,false,2.63f);
        var mast=K9Rise(f,"Balance stand",beam,4.45f,.37f,.43f,1.98f,.48f);
        Forged(f,mast,"Column",[-SZ*2.94f,-SZ*.23f,SZ*.43f],x,'J',.183f,dark,Surface.Bronze);
        var arm=On(f.Hub("Unequal exchange",beam),mast);
        arm.Hinge=near;arm.Turn.AddRange([(.74f,0),(.96f,-16),(1.21f,24),(1.42f,10),(1.87f,0)]);
        Forged(f,arm,"Beam",[-x*2.06f,Vector3.Zero,x*2.06f],SZ,'P',.141f,gold,Surface.Bronze);
        On(f.Ovoid("Pivot",beam+near*.14f,near,.57f,.34f,pale,Surface.Ivory),arm);
        foreach(int sign in new[]{-1,1}){
            var point=beam+x*sign*1.89f;
            var pan=On(f.Hub("Pendulum",point),arm);
            pan.Hinge=near;pan.Turn.AddRange([(.74f,0),(.96f,16),(1.21f,-24),(1.42f,-10),(1.87f,0)]);
            var baseAt=point-SZ*1.23f;
            On(f.Ovoid("Weigh pan",baseAt,SZ,1.61f,.33f,gold,Surface.Bronze),pan);
            for(int j=0;j<3;j++){
                var r=x.Rotated(SZ,j*Mathf.Tau/3);
                On(f.Limb("Suspension",point,baseAt+r*.73f,.068f,pale,Surface.Ivory),pan);
            }
            var orb=On(f.Ovoid("Payment",baseAt+SZ*.38f,SZ,.66f,.66f,sign>0?gold:jade,Surface.Mint),pan);
            HcGrow(orb,.73f,.17f,sign>0?1.29f:TreasuryPreview?.Awakened==true?1.04f:1.81f);
        }
        var intake=HcBend(thief,beam+x*1.87f-SZ*.64f,SZ*.72f);
        HcWake(f,"Reclaim",intake,.55f,.36f,13,.94f,gold,dark);
        var smash=HcBend(beam+x*1.76f-SZ*1.63f,thief,SZ*1.61f);
        var weight=HcRide(f,"Judgment weight",smash,0,1.21f,.39f);
        HcGrow(On(f.Ovoid("Bullion",smash(0),near,1.06f,.74f,gold,Surface.Bronze),weight),1.18f,.13f,1.72f);
        HcWake(f,"Reprisal",smash,1.21f,.39f,16,1.03f,gold,pale);
        var burst=Brief(f.Light("Forfeit",thief,3.18f,gold,Surface.Flame,.96f),1.57f,.39f,.14f);
        burst.Sparks=(pale,21,2.11f,.83f);
        HcBurst(c,Places[c.Marks[0]]+Vector3.Up,hit,1.17f,11);
        bool early=TreasuryPreview?.Awakened==true;
        float go=early?.97f:1.71f;
        var heal=HcBend(beam-x*1.79f-SZ*(early?1.44f:.93f),jaw,SZ*1.16f);
        var bead=HcRide(f,"Reimbursement",heal,0,go,.37f);
        Brief(On(f.Light("Restored blessing",heal(0),1.88f,jade,Surface.Spark,.97f),bead),go,.51f,.13f);
        HcWake(f,"Full measure",heal,go,.37f,19,.99f,jade,pale);
        Brief(f.Light("Renewal",jaw,3.12f,jade,Surface.Corona,.96f),go+.34f,.53f,.19f);
        return .37f;
    }

    float GildedPrison(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.62f,.96f,hit+.23f,hit+1.02f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (jaw,forward,side)=HcFrame(c);
        var face=HcCam(c);var across=SZ.Cross(face);
        var hot=new Color("fff1a1");var gold=new Color("f19a1e");var shade=new Color("502139");
        HcCharge(f,c,jaw,gold,hot,.46f);
        Vector3 Wrap(float u)=>face.Rotated(SZ,(u-1)*Mathf.Tau*2.25f)*(1.43f+.54f*(1-u))+SZ*(.24f+3.09f*u);
        var pour=HcBend(jaw,Wrap(0),SZ*1.77f-side*.56f);
        HcWake(f,"Casting stream",pour,.17f,.51f,26,1.07f,hot,gold);
        var slug=HcRide(f,"Ingot",pour,0,.17f,.51f,SX);
        HcGrow(On(f.Ovoid("Liquid gold",jaw,SX,.53f,.93f,hot,Surface.Mint),slug),.13f,.17f,.84f);
        Ground(f,Vector3.Zero,3.64f,shade,gold,false,2.64f);
        HcWake(f,"Wrapping flame",Wrap,.63f,.91f,42,.86f,hot,gold);
        for(int i=0;i<28;i++){
            float u=i/28f,t=.66f+u*.87f,drip=1.85f+.27f*(1-u);
            var p=Wrap(u);var q=Wrap(u+1/28f);var dir=(q-p).Normalized();
            var pivot=(p+q)*.5f;
            var n=SZ.Cross(dir).Normalized().Rotated(dir,i%2==0?.37f:1.79f);
            var spill=HcBend(pivot,pivot*.43f-SZ*(pivot.Z*.43f+.32f),across*.29f);
            var carrier=HcRide(f,"Recasting",spill,0,drip,.33f);
            var link=On(f.Add("Interlocked gold",Shape.Torus,pivot,.93f,.93f,gold,Surface.Bronze,Aim(n)),carrier);
            link.Segments=12;link.Thickness=.124f;link.Natural=true;
            var edge=On(f.Add("Gold wire",Shape.Torus,pivot+face*.068f,.86f,.86f,hot,Surface.Ivory,Aim(n)),carrier);
            edge.Segments=12;edge.Thickness=.045f;
            HcGrow(edge,t+.053f,.08f,drip+.31f);
            HcGrow(link,t,.11f,drip+.36f);
            var glow=On(f.Light("Molten bead",pivot,.89f,hot,Surface.Flame,.87f),carrier);
            Brief(glow,drip-.01f,.45f,.14f);
            Brief(f.Light("Solder",pivot,.84f,hot,Surface.Spark,.92f),t-.04f,.31f,.11f);
        }
        var end=Wrap(1);
        var lockAt=end-SZ*.46f+face*.12f;
        var path=HcBend(lockAt,SZ*.06f,face*.64f);
        var pad=HcRide(f,"Lock release",path,0,1.82f,.51f);
        var hasp=On(f.Add("Shackle",Shape.Torus,end,.86f,.86f,hot,Surface.Bronze,Aim(face)),pad);
        hasp.Thickness=.16f;HcGrow(hasp,1.42f,.18f,2.37f);
        HcGrow(On(f.Add("Deadlock",Shape.BevelBlock,lockAt,1.13f,.91f,gold,Surface.Bronze,Aim(face)),pad),1.48f,.12f,2.39f);
        HcGrow(On(f.Ovoid("Keyway",lockAt+face*.59f,SZ,.23f,.48f,shade,Surface.Plain),pad),1.58f,.08f,2.31f);
        Brief(f.Light("Catch",end,3.26f,hot,Surface.Starburst,.98f),1.55f,.41f,.17f);
        HcLamp(pad,c,gold,4.09f,2.81f,1.27f,2.43f);
        HcBurst(c,Places[c.Marks[0]]+Vector3.Up,hit,1.06f,9);
        return .22f;
    }

    float VoidTithe(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.74f,1.01f,hit+.23f,hit+1.02f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (jaw,d,_)=HcFrame(c);var face=HcCam(c);
        var a=W(Places[c.Marks.First()]-c.Centre);var b=W(Places[c.Marks.Last()]-c.Centre);
        var x=a.DistanceTo(b)>.1f?(b-a).Normalized():SZ.Cross(face);
        var ink=new Color("120e23");var violet=new Color("973ce4");var edge=new Color("ffc973");
        var axis=(a+b)*.5f+face*.42f+SZ*.13f;
        float span=(b-a).Length()*.5f+1.52f;
        HcCharge(f,c,jaw,violet,edge,.41f);
        HcWake(f,"Black exhalation",HcBend(jaw,axis,d*.31f+SZ*.67f),.07f,.37f,21,1.18f,violet,ink);
        for(int i=-12;i<=12;i++){
            float u=i/12f;
            var point=axis+x*u*span;
            float open=.31f+.41f*MathF.Abs(u);
            float close=2.61f-.24f*MathF.Abs(u);
            var voidEye=f.Ovoid("Devouring seam",point,SZ,1.81f-.76f*u*u,.17f,ink,Surface.Plain);
            voidEye.Natural=true;
            HcGrow(voidEye,open,.23f,close,.19f);
            foreach(int sign in new[]{-1,1}){
                var lip=point+face*sign*(.87f-.38f*u*u)+SZ*.03f;
                HcGrow(f.Limb("Breach lip",lip-x*.19f,lip+x*.19f,.14f,violet,Surface.Mint),open,.23f,close,.18f);
            }
        }
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);
            var gate=W(Places[m]-c.Centre)+face*.42f+SZ*.14f;
            int count=Math.Clamp(TreasuryPreview?.Spent.GetValueOrDefault(m)??0,0,2);
            for(int k=0;k<11;k++){
                float at=.58f+.036f*k;
                var radial=x.Rotated(SZ,k*2.4f);
                var baseAt=gate+radial*.47f-SZ*.19f;
                var apex=chest+radial*1.31f+SZ*(1.09f+.53f*(k%4));
                var route=HcTour(f,"Coin vortex",t=>{
                    float u=Mathf.SmoothStep(at,1.22f+.029f*k,t);
                    float down=Mathf.SmoothStep(1.29f+.03f*k,1.66f+.047f*k,t);
                    return baseAt.Lerp(apex,u).Lerp(baseAt-SZ*.57f,down*down)
                        +SZ.Cross(radial)*MathF.Sin(u*Mathf.Pi)*1.12f;
                },0,2.29f);
                route.Hinge=x;
                route.Turn.AddRange([(at,-129),(1.2f+.02f*k,17),(1.61f+.04f*k,97)]);
                On(f.Ovoid("Obol",baseAt,face,.64f,.126f,ink,Surface.Carving),route).Natural=true;
                var edgeCoin=On(f.Add("Milled edge",Shape.Torus,baseAt+face*.073f,.61f,.61f,edge,Surface.Bronze,Aim(face)),route);
                edgeCoin.Thickness=.079f;edgeCoin.Segments=10;
                Brief(On(f.Light("Glint",baseAt+face*.13f,.61f,violet,Surface.Spark,.89f),route),1.07f+.04f*k,.39f);
            }
            for(int j=0;j<count;j++){
                var from=gate+x*(j==0?-1.12f:1.12f);
                var stack=K9Rise(f,"Outstanding debt",from,3.94f,.77f+.11f*j,.44f,1.39f,.26f);
                var streak=Brief(f.Limb("Crushing column",from+SZ*3.71f,from,.56f,edge,Surface.Mint,.86f,Shape.Cone),1.47f,.32f,.14f);
                streak.Travel=-SZ*.98f;
                var billow=Brief(f.Light("Expelled shadow",from+SZ*.54f,2.89f,violet,Surface.Smoke,.86f),1.58f,.56f,.19f);
                billow.Travel=SZ*1.18f+x*(j==0?-.97f:.97f);
                for(int k=0;k<8;k++){
                    var p=from+SZ*(.14f+.34f*k);
                    On(f.Ovoid("Loaded coin",p,SZ,1.15f,.31f,k%2==0?edge:violet,Surface.Bronze),stack);
                }
            }
            HcBurst(c,Places[m]+Vector3.Up*.47f,hit,.79f+.32f*count,8+6*count);
            var flash=Brief(f.Light("Collection",gate+SZ*.59f,2.59f+.86f*count,violet,Surface.Flame,.98f),1.46f,.69f,.14f);
            flash.Sparks=(edge,16+10*count,1.97f,.76f);
            HcLamp(f.Hub("Abyss",gate),c,violet,3.96f,1.76f+count,.82f,2.35f);
        }
        return .31f;
    }
}
