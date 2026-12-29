using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    float BlindingEye(Casting c,int? stripped=null)
    {
        float hit=c.Contact;
        c.Beats(.71f,hit-.54f,hit+.12f,hit+.93f);
        var f=c.Stage(0,c.Centre);
        f.Tone=null;
        var (hand,d,left)=HcFrame(c);
        var face=HcCam(c);var side=SZ.Cross(face);
        var black=new Color("240e28");var scarlet=new Color("fb4523");var amber=new Color("ffb23e");var pearl=new Color("fffbbb");
        HcCharge(f,c,hand,scarlet,amber,.57f);
        var iris=hand+d*1.97f+SZ*1.39f;
        var gaze=f.Hub("Sun eye",iris);
        gaze.Animate=(p,t)=>{
            float grow=Mathf.SmoothStep(.18f,.74f,t);
            float blink=Mathf.SmoothStep(1.61f,1.95f,t);
            float q=Math.Max(.001f,grow*(1-blink));
            p.Node.Position=hand.Lerp(iris,grow)+d*(1.32f*Mathf.SmoothStep(.73f,1.39f,t));
            p.Node.Basis=new Basis(side,-.28f).Scaled(new Vector3(q,q,q*(.2f+.8f*grow)*(1-.95f*Mathf.SmoothStep(1.45f,1.69f,t))));
        };
        On(f.Ovoid("Sclera",iris,face,1.86f,1.21f,scarlet,Surface.Ivory),gaze);
        On(f.Ovoid("Solar disc",iris+face*.43f,face,1.49f,.59f,amber,Surface.Plain),gaze);
        for(int i=0;i<32;i++){
            var a=SZ.Rotated(face,i*MathF.Tau/32);
            var start=iris+face*.762f+a*.259f;
            On(f.Limb("Filaments",start,start+a*(.29f+i%3*.09f)-face*.125f,.074f,i%2==0?pearl:scarlet,Surface.Ivory),gaze);
        }
        On(f.Ovoid("Slit",iris+face*.79f,SZ,.41f,1.19f,black,Surface.Plain),gaze);
        On(f.Ovoid("Glint",iris+face*1.01f+SZ*.23f+side*.062f,face,.16f,.11f,pearl,Surface.Plain),gaze);
        foreach(int sign in new[]{-1,1}){
            var up=SZ*sign;
            var lid=f.Hub("Blink",iris);
            On(lid,gaze);
            Vector3[] shell=[-side*2.03f,-side*1.25f+up*.78f,up*1.21f,side*1.26f+up*.7f,side*2.07f];
            Forged(f,lid,"Chitin lid",shell,face,'J',.214f,black,Surface.Bronze);
            Forged(f,lid,"Gilded lid",shell.Select(v=>v+face*.19f).ToArray(),face,'J',.085f,amber,Surface.Ivory);
            for(int i=1;i<4;i++)
                Forged(f,lid,"Ciliary spine",[shell[i],shell[i]*1.23f+up*.16f,shell[i]*1.47f+up*.35f],face,'H',.174f,scarlet,Surface.Bronze);
            lid.Animate=(p,t)=>p.Node.Basis=Basis.Identity.Scaled(new(1,1,
                .04f+.96f*Mathf.SmoothStep(.52f,.89f,t)-.95f*Mathf.SmoothStep(1.48f,1.71f,t)));
        }
        HcLamp(gaze,c,scarlet,5,3.42f,.35f,1.85f);
        var ray=iris+d*1.32f;
        var after=Brief(f.Light("Scalding afterimage",ray,2.77f,amber,Surface.Flame,.86f),1.52f,.58f,.17f);
        after.Sparks=(scarlet,28,1.9f,.75f);
        Brief(f.Light("White out",ray+face*.88f,5.7f,pearl,Surface.Starburst,1.34f),1.24f,.52f,.1f);
        foreach(var m in c.Marks){
            var chest=HcChest(c,m);
            if(m==stripped){
                var shield=Brief(f.Add("Stripped halo",Shape.Torus,chest,1.94f,1.94f,pearl,Surface.Mint,Aim(face)),.46f,.57f,.14f);
                shield.Thickness=.16f;
                for(int j=0;j<9;j++){
                    var v=side.Rotated(face,j*Mathf.Tau/9);
                    var path=HcBend(chest+v*.93f,ray,v*.79f);
                    var bit=HcRide(f,"Stolen facet",path,0,.89f,.44f);
                    HcGrow(On(f.Ovoid("Protective enamel",path(0),v,.24f,.55f,pearl,Surface.Mint),bit),.85f,.12f,1.39f);
                }
                for(int j=0;j<3;j++){
                    var orbit=HcTour(f,"Dazed",t=>chest+SZ*1.42f+side.Rotated(SZ,j*Mathf.Tau/3+t*8)*.87f,hit+.09f,hit+.94f);
                    Brief(On(f.Light("Dazzle",orbit.Origin,1.18f,amber,Surface.Starburst,.99f),orbit),hit+.09f,.82f,.19f);
                }
            }
            var line=HcBend(ray,chest,SZ*.21f);
            for(int i=-1;i<=1;i++){
                var off=left*(.34f*i);
                var beam=f.Limb("Scalding gaze",ray+off,chest,.24f,i==0?pearl:scarlet,Surface.Plain,.93f);
                HcGrow(beam,hit-.23f,.22f,hit+.12f,.1f);
            }
            HcWake(f,"Air boiling",line,hit-.22f,.22f,12,.42f,amber,black);
            HcBurst(c,Places[m]+Vector3.Up,hit,1.25f,9);
            var glint=Brief(f.Light("Blind spot",chest,3.71f,pearl,Surface.Corona,1.4f),hit-.03f,.41f,.31f);
            glint.Sparks=(amber,28,2.2f,1.21f);
            Brief(f.Floor("Retinal burn",chest with {Z=.14f},2.79f,scarlet,Surface.Iris,.79f),hit,.71f,.44f);
        }
        return .69f;
    }

    float RoyalDecree(Casting c,int? branded=null)
    {
        float hit=c.Contact;
        c.Beats(.8f,hit-.57f,hit+.15f,hit+1.01f);
        var f=c.Stage(0,c.Centre);
        var (hand,d,left)=HcFrame(c);
        var face=HcCam(c);var side=SZ.Cross(face);
        var jade=new Color("168072");var ink=new Color("102437");var brass=new Color("e89229");var amber=new Color("ffe681");
        f.Tone=null;
        HcCharge(f,c,hand,jade,amber,.61f);
        var site=face*1.14f+SZ*.28f;
        var apex=site+SZ*1.73f;
        var tablet=f.Hub("The writ",apex);
        tablet.Animate=(p,t)=>{
            float lift=Mathf.SmoothStep(.22f,.97f,t),drop=Math.Clamp((t-1.29f)/.31f,0,1);
            float end=Mathf.SmoothStep(1.81f,2.16f,t);
            p.Node.Position=hand.Lerp(apex,lift)+SZ*(1.28f*MathF.Sin(lift*MathF.PI)-drop*drop*1.73f-end*1.16f);
            float fold=Mathf.SmoothStep(1.11f,1.58f,t);
            p.Node.Basis=(new Basis(SZ,-1.68f*(1-lift))*new Basis(side,-Mathf.Pi*.5f*fold)).Scaled(
                Vector3.One*Math.Max(.001f,Math.Min(1,lift*1.9f)));
        };
        for(int i=-2;i<=2;i++){
            var at=side*(i*.63f);
            float h=1.4f-.147f*MathF.Abs(i);
            Forged(f,tablet,"Stone slab",[at-SZ*h,at+SZ*h],face,'P',.319f,ink,Surface.Masonry);
            Forged(f,tablet,"Jade inset",[at-SZ*(h-.1f)+face*.16f,at+SZ*(h-.1f)+face*.16f],face,'P',.255f,jade,Surface.Carving);
            for(int sign=-1;sign<=1;sign+=2){
                var rim=at+SZ*(sign*h)+face*.1f;
                Forged(f,tablet,"Top binding",[rim-side*.32f,rim+side*.32f],face,'K',.131f,brass,Surface.Bronze);
                var letter=at+SZ*(sign*.41f)+face*.34f;
                Forged(f,tablet,"Chiselled law",[letter-side*.18f,letter+SZ*.21f,letter+side*.18f,letter-SZ*.28f],face,'I',.056f,amber,Surface.Ivory);
            }
        }
        var ring=On(f.Add("Seal",Shape.Torus,apex+face*.46f,1.51f,1.51f,brass,Surface.Bronze,Aim(face)),tablet);
        ring.Thickness=.23f;
        On(f.Ovoid("Amber scarab",apex+face*.48f,SZ,.73f,1.12f,amber,Surface.Bronze),tablet);
        HcLamp(tablet,c,amber,4.76f,2.71f,.64f,1.96f);
        Ground(f,site with{Z=0},4.9f,ink,jade,false,2.46f);
        Brief(f.Floor("Wax imprint",site,4.53f,amber,Surface.ThunderSigil,1.14f),hit-.05f,.86f,.41f);
        for(int i=0;i<22;i++){
            var r=side.Rotated(SZ,2.4f*i);
            var flake=f.Add("Seal chip",Shape.BevelBlock,site+r*.77f,.22f,.41f,i%2==1?jade:brass,Surface.Masonry);
            Arc(flake,flake.Origin,r*(1.89f+.31f*(i%5))+SZ*.14f,.71f+.35f*(i%4));
            flake.SpinDegreesPerSecond=327;
            Brief(flake,hit,.46f+.08f*(i%4));
        }
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);
            var path=HcBend(chest,apex,left*(m%2==0?.64f:-.64f)+SZ*.71f);
            var token=HcRide(f,"Tribute",path,.72f,.88f,.49f);
            var coin=On(f.Ovoid("Tithe",chest,face,.61f,.135f,brass,Surface.Bronze),token);
            coin.Sparks=(amber,12,1,.82f);
            Brief(coin,.72f,.65f);
            HcWake(f,"Tribute dust",path,.88f,.49f,13,.41f,amber,jade);
            if(m==branded){
                var top=chest+SZ*1.44f;
                HcWake(f,"Seal of debt",HcBend(site,top,SZ*.74f),hit,.21f,11,.72f,brass,jade);
                for(int k=0;k<4;k++){
                    var dir=SZ.Rotated(face,k*Mathf.Pi*.5f);
                    var edge=f.Limb("Royal brand",top+dir*.78f,top+dir.Rotated(face,Mathf.Pi*.5f)*.78f,.154f,amber,Surface.Plain);
                    HcGrow(edge,hit+.17f+k*.036f,.095f,hit+.91f);
                }
                Brief(f.Light("Amber core",top,1.35f,amber,Surface.Spark,.91f),hit+.34f,.65f,.17f);
            }
            HcBurst(c,Places[m]+Vector3.Up*.56f,hit,1.25f,13);
        }
        return .46f;
    }
}
