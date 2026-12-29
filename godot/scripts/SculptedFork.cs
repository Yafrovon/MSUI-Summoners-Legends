using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    // The projections diverge at the shoulders. On the equal-health targets
    // in the study the leading jaw carries the bonus, folded into its bite.
    float SplitHorizon(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.73f,hit-.62f,hit+.18f,hit+.96f);
        var f=c.Stage(0,c.Centre);
        var (hand,_,left)=HcFrame(c);
        var coal=new Color("351524");var iron=new Color("ab3921");
        var ember=new Color("ff7026");var bone=new Color("ffdd98");
        int n=c.Marks.Length;
        for(int i=0;i<2;i++){
            int m=c.Marks[i%n];
            float sign=i==0?-1:1;
            var tip=HcChest(c,m);
            var start=hand+left*(sign*.45f)+SZ*.27f;
            var run=(tip-start).Normalized();
            float impact=hit+(n==1&&i==1?.19f:0);
            float launch=.64f+.088f*i;
            float length=impact-launch;
            var arch=left*(sign*1.69f)+SZ*(i==0?1.33f:1.71f);
            var course=HcBend(start,tip-run*.53f,arch);
            HcCharge(f,c,start,iron,ember,launch);
            HcWake(f,"Cinder plume",course,launch,length,23,1.16f,ember,coal);
            var skull=HcRide(f,"Horned skull",course,0,launch,length);
            float power=i==0&&n>1?1.22f:1;
            skull.Animate=(p,t)=>{
                float u=Mathf.SmoothStep(launch,impact,t);
                var facing=(tip-p.Node.Position).Normalized();
                float size=power*Mathf.SmoothStep(.18f,launch+.21f,t)*(1-Mathf.SmoothStep(impact+.09f,impact+.33f,t));
                p.Node.Basis=HcTurnTo(SX,facing)*new Basis(SX,sign*.47f*(1-u));
                p.Node.Scale=Vector3.One*Math.Max(.001f,size);
            };
            HcLamp(skull,c,ember,4.8f,2.14f,launch-.13f,impact+.28f);
            var fire=On(f.Light("Furnace",start-SX*.46f,1.58f,ember,Surface.Flame,.8f),skull);
            fire.Sparks=(ember,29,1.97f,.75f);
            for(int k=0;k<5;k++){
                var at=-SX*(.32f+k*.225f);
                float size=.58f-.065f*k;
                Forged(f,skull,"Nape",[at+SX*.28f,at,at-SX*.34f],SY,'J',size,coal,Surface.Carving);
                Forged(f,skull,"Crest",[at+SZ*size*.54f,at+SZ*size-SX*.17f,at+SZ*(size+.34f)-SX*.52f],
                    SY,'V',.16f,ember,Surface.Bronze);
            }
            foreach(int half in new[]{-1,1}){
                var axis=SZ*half;
                var jaw=On(f.Hub("Hinge",start),skull);
                jaw.Animate=(p,t)=>{
                    float gape=Mathf.SmoothStep(launch-.12f,impact-.19f,t)*(1-Mathf.SmoothStep(impact-.16f,impact,t));
                    p.Node.Basis=new Basis(SY,-half*(.06f+.69f*gape));
                };
                Forged(f,jaw,"Mandible",[-SX*.66f,axis*.19f,axis*.27f+SX*.58f,axis*.17f+SX*1.16f],
                    SY,'J',half==1?.37f:.25f,iron,Surface.Carving);
                foreach(int flank in new[]{-1,1}){
                    var rim=SY*(flank*.22f);
                    Forged(f,jaw,"Hot seam",[rim-SX*.49f,rim+axis*.14f,rim+axis*.19f+SX*.55f,rim+axis*.13f+SX],
                        SY,'P',.064f,ember,Surface.Mint);
                    for(int k=0;k<4;k++){
                        var root=start+rim+axis*.155f+SX*(.19f+.24f*k+.064f*half);
                        var tooth=On(f.Limb("Fang",root,root-axis*(k==3?.45f:.21f)-SX*.11f,k==3?.18f:.115f,bone,Surface.Ivory,kind:Shape.Cone),jaw);
                        tooth.Natural=true;
                    }
                    if(half<0)continue;
                    Forged(f,jaw,"Swept horn",[rim+SZ*.36f,rim*1.6f-SX*.44f+SZ*.55f,rim*2-SX*.94f+SZ*.66f,
                        rim*2.19f-SX*1.28f+SZ*.95f],SY,'V',.18f,coal,Surface.Carving);
                    var brow=start+rim*1.66f+SZ*.37f+SX*.21f;
                    On(f.Ovoid("Socket",brow,SX,.26f,.44f,coal,Surface.Plain),jaw).Natural=true;
                    On(f.Light("Eye",brow+rim*.64f,.72f,bone,Surface.Starburst,.95f),jaw);
                }
            }
            for(int j=0;j<14;j++){
                float u=j/14f;
                var neck=Brief(f.Ovoid("Vertebra",course(u),course(u+.04f)-course(u),.26f+u*.49f,.76f,iron,Surface.Carving),
                    launch+u*length,.29f,.29f);
                neck.Natural=true;neck.Travel=run*.37f-SZ*.28f;
            }
            var foot=W(Places[m]-c.Centre)+SZ*.04f;
            Brief(f.Floor("Scorch",foot,power*3.14f,iron,Surface.Fracture,.96f),impact,.88f,.18f);
            var snap=Brief(f.Light("Cinders",tip,power*2.54f,bone,Surface.Flame,.89f),impact-.025f,.43f,.14f);
            snap.Sparks=(ember,27,2.4f,1.2f);
            HcBurst(c,Places[m]+Vector3.Up*.83f,impact,power*.87f,10);
        }
        return .64f;
    }

    // One low, coiling stream and one arcing jet. The study uses two
    // successful applications. A lone target only receives the slow.
    float FrozenFork(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.66f,hit-.72f,hit+.18f,hit+1.02f);
        var (hand,d,left)=HcFrame(c);
        var f=c.Stage(0,c.Centre);
        var salt=new Color("cbffff");var tide=new Color("27c9fd");var abyss=new Color("114474");
        var near=HcCam(c);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i];
            bool freeze=i==1;
            var wing=left*(freeze?1:-1);
            var mouth=hand+wing*.39f+d*.27f+SZ*.33f;
            var foot=W(Places[m]-c.Centre);
            var end=freeze?HcChest(c,m):foot+SZ*.29f;
            var jet=HcBend(mouth,end,wing*.95f+SZ*(freeze?1.47f:-.57f));
            float go=freeze?.6f:.73f,span=hit-go;
            HcCharge(f,c,mouth,tide,salt,go);
            for(int j=0;j<9;j++){
                float t=j*.052f;
                var sip=HcBend(mouth+wing*1.27f-d*.66f-SZ*1.06f,mouth,SpScatter(j,.59f));
                var drop=HcRide(f,"Intake",sip,0,t,.23f,SX);
                HcGrow(On(f.Ovoid("Droplet",sip(0),SX,.12f,.38f,tide,Surface.Mint),drop),t,.06f,t+.3f);
            }
            HcWake(f,"Cold mist",jet,go,span,26,.89f,salt,abyss);
            var front=HcRide(f,"Frost front",jet,0,go,span);
            HcLamp(front,c,tide,3.92f,2.37f,go,hit+.22f);
            var spray=On(f.Light("Diamond dust",mouth,.85f,salt,Surface.Plasma,.91f),front);
            spray.Sparks=(salt,24,1.18f,.78f);
            HcSpan(spray,go,hit+.1f);
            for(int strand=-1;strand<=1;strand++){
                Vector3 Flow(float u)=>jet(u)+wing.Rotated(d,18*u)*(.31f*strand*MathF.Sin(u*MathF.PI));
                for(int j=0;j<26;j++){
                    float u=j/26f;
                    var a=Flow(u);var b=Flow(u+.048f);
                    var current=f.Limb("Twisting jet",a,b,strand==0?.31f:.099f,strand==0?tide:salt,Surface.Mint);
                    HcGrow(current,go+u*span,.071f,go+u*span+.38f,.17f);
                    if(strand!=0||j%2==0)continue;
                    var shard=Brief(f.Limb("Frozen crest",a,b+wing.Rotated(d,j*.91f)*.48f,.26f,salt,Surface.Ivory,kind:Shape.Cone),
                        go+u*span+.022f,.4f,.23f);
                    shard.Travel=(b-a)*.88f;
                }
            }
            Brief(f.Floor("Ice sheet",foot+SZ*.06f,3.43f,tide,Surface.Fracture,.94f),hit-.04f,.97f,.16f);
            Brief(f.Light("Hail",end,2.74f,salt,Surface.Starburst,.86f),hit-.032f,.36f,.15f);
            HcBurst(c,Places[m]+Vector3.Up*.55f,hit,.69f,7);
            Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up,c.Clock.Real(hit),c.K,c.Tone);
            if(freeze){
                for(int k=0;k<11;k++){
                    var r=near.Rotated(SZ,k*MathF.Tau/11);
                    float h=1.53f-1.08f*r.Dot(near)+.29f*MathF.Cos(k*2.96f);
                    var at=foot+r*.57f;
                    var pylon=K9Rise(f,"Rime",at,h,hit+k*.014f,.21f,hit+.65f,.27f);
                    Forged(f,pylon,"Glacial prism",[-SZ*.21f,SZ*h*.32f,SZ*h*.64f+r*.17f,SZ*h+r*.42f],
                        SZ.Cross(r),'K',.38f,tide.Lerp(abyss,.47f),Surface.Mint);
                    var edge=near*.28f;
                    Forged(f,pylon,"Glacial edge",[edge,edge+r*.17f+SZ*h*.59f,r*.42f+SZ*h],
                        SZ.Cross(r),'V',.092f,salt,Surface.Ivory);
                    Brief(On(f.Light("Facet",at+r*.4f+SZ*h,.83f,salt,Surface.Starburst,.84f),pylon),hit+.2f+k*.018f,.26f);
                    var crown=at+r*.37f+SZ*(h*.87f);
                    var chip=Brief(f.Limb("Shed facet",crown,crown+r*.19f+SZ*.34f,.16f,salt,Surface.Ivory,kind:Shape.Cone),
                        hit+.47f+k*.014f,.39f,.1f);
                    Arc(chip,crown,foot+r*1.43f,.46f);
                }
            }else{
                for(int j=0;j<23;j++){
                    float u=j/23f;
                    Vector3 Ankle(float a)=>foot+near.Rotated(SZ,a*10.7f)*(.93f-.42f*a)+SZ*(.11f+.72f*a);
                    var band=f.Limb("Frost binding",Ankle(u),Ankle(u+.056f),.15f,salt,Surface.Mint);
                    HcGrow(band,hit+u*.32f,.1f,hit+.83f,.21f);
                }
            }
        }
        return .6f;
    }
}
