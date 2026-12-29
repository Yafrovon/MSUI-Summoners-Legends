using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record NightCase(bool Success,bool Awake,bool Trigger,int Patient);
    public NightCase? NightStudy;
    static readonly Color SootInk=new("1b1129"),AmethystInk=new("743a9c"),VioletGas=new("dd9cff"),
        DimSilver=new("6c7099"),Spectre=new("9cfff4"),Taper=new("ffcf69"),BloodWax=new("ff5b45");

    // Anchor the light after the last physical part passes it.
    static void NightGate(Sculpt f,Vector3 p,Vector3 face,float width,float at,float end,Color tint)
    {
        var well=HcGrow(f.Ovoid("Throat",p,face,width,.189f,SootInk,Surface.Runestone),at,.139f,end,.114f);
        well.Sizes.AddRange([(end-at-.18f,1),(end-at,.012f)]);
        for(int j=0;j<2;j++){
            var ring=HcGrow(f.Add("Lining",Shape.Torus,p+face*.097f,width*(.88f+j*.18f),width,tint,Surface.Mint,Aim(face)),at,.117f,end);
            ring.Thickness=.082f-j*.035f;ring.Segments=27;
            ring.Sizes.AddRange([(end-at-.133f,1),(end-at,.02f)]);
        }
        var smoke=Brief(f.Light("Mist",p,width*1.83f,tint,Surface.Accretion,.672f),at,end-at+.143f,.042f);
        smoke.SpinDegreesPerSecond=155;
        smoke.Sparks=(tint,23,1.27f,.355f);
    }


    float SeerClaw(Casting c)
    {
        c.Beats(.267f,.382f,.843f,1.491f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Lasts(1.491f);f.Tone=null;
        var cam=HcCam(c);var x=HcAcross(cam);
        var start=HcFrame(c).Hand+SZ*.351f;var end=HcChest(c,m)+cam*.476f;
        HcCharge(f,c,start,AmethystInk,VioletGas,.41f);
        var arc=HcBend(start,end,SZ*.921f-x*.594f);
        var claw=HcRide(f,"Seer",arc,.051f,.382f,.338f);
        claw.Sizes.AddRange([(0,.032f),(.231f,1),(.698f,1.17f),(.832f,1.07f),(1.049f,.019f)]);
        HcLamp(claw,c,VioletGas,4.13f,2.26f,0,1.05f);
        On(f.Ovoid("Palm",start,cam,1.15f,.477f,SootInk,Surface.Runestone),claw);
        On(f.Limb("Torn wrist",start-SZ*.329f,start-SZ*1.184f-cam*.224f,.756f,SootInk,Surface.Runestone,kind:Shape.Cone),claw);
        for(int i=0;i<5;i++){
            float a=(i-1.66f)*.452f+(i==4?.689f:0);
            var along=SZ*MathF.Cos(a)+x*MathF.Sin(a);
            var p=start+along*.451f;var knuckle=p+along*(i==4?.423f:.669f);
            var digit=On(f.Hub("Tendon",p),claw);digit.Hinge=along.Cross(cam);
            digit.Turn.AddRange([(0,67),(.199f,-9),(.613f,-18),(.737f,73),(.891f,117)]);
            On(f.Limb("Bone",p,knuckle,.217f,SootInk,Surface.Runestone),digit);
            On(f.Ovoid("Joint",knuckle,along,.229f,.268f,AmethystInk,Surface.Bronze),digit);
            var tip=knuckle+along*.506f+cam*.237f;
            On(f.Limb("Nail",knuckle,tip,.218f,SootInk,Surface.Runestone,kind:Shape.Cone),digit);
            On(f.Limb("Rim",knuckle+cam*.11f,tip,.054f,VioletGas,Surface.Mint),digit);
        }
        var lens=start+cam*.292f;
        On(HcGrow(f.Ovoid("Vitreous",lens,cam,.781f,.242f,VioletGas,Surface.Mint),.193f,.145f,1.106f),claw);
        On(HcGrow(f.Ovoid("Slit",lens+cam*.138f,SZ,.136f,.571f,SootInk,Surface.Runestone),.282f,.141f,1.113f),claw);
        HcWake(f,"Smoke",arc,.382f,.338f,13,1.41f,VioletGas,SootInk);
        HcBurst(c,HcWorld(m),.72f,3.85f,9);
        NightGate(f,end-cam*.156f,cam,1.53f,.735f,1.296f,VioletGas);
        Brief(f.Light("Inhale",end,3.58f,VioletGas,Surface.Accretion,.982f),.869f,.464f,.091f).SpinDegreesPerSecond=-254;
        if(NightStudy?.Success==true){
            HcGrow(f.Ovoid("Curse",end+cam*.201f,cam,.729f,.18f,VioletGas,Surface.Mint),.934f,.139f,1.459f);
            HcGrow(f.Ovoid("Pupil",end+cam*.31f,SZ,.094f,.568f,SootInk,Surface.Runestone),.979f,.138f,1.457f);
        }
        return .382f;
    }

    float Keyhole(Casting c)
    {
        c.Beats(.473f,.721f,1.202f,2.106f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Lasts(2.106f);f.Tone=null;
        var cam=HcCam(c);var x=HcAcross(cam);var chest=HcChest(c,m);
        var hand=HcFrame(c).Hand;
        var outward=x*(HcFoot(c,m).Dot(x)>0?1:-1);
        var at=HcFoot(c,m)+outward*2.371f-cam*.889f;
        var front=(cam*.796f-outward*.606f).Normalized();var side=HcAcross(front);
        var walnut=new Color("582535");var oak=new Color("a86237");
        StrataShot(c,Places[m].Lerp(c.Source,.392f),17.397f);
        HcCharge(f,c,hand,Taper,VioletGas,.313f);
        HcWake(f,"Key dust",HcLob(hand,at,1.179f),.038f,.227f,11,1.226f,Taper,AmethystInk);
        Rift(f,at,3.049f,.156f,2.065f,Taper);
        var rise=K9Rise(f,"Cupboard",at,3.69f,.231f,.311f,1.412f,.396f);
        for(int j=-3;j<=3;j++){
            var a=at+side*j*.295f;
            On(f.Limb("Back",a-SZ*.169f,a+SZ*3.023f,.446f,j is -3 or 3?oak:walnut,Surface.Plank),rise);
        }
        for(int s=-1;s<=1;s+=2){
            var corner=at+side*s*1.053f+front*.344f;
            On(f.Limb("Post",corner-SZ*.104f,corner+SZ*3.185f,.421f,walnut,Surface.Plank),rise);
            for(int j=0;j<3;j++){
                var p=corner+SZ*(.317f+j*1.269f);
                On(f.Ovoid("Ferrule",p,SZ,.497f,.118f,Taper,Surface.Bronze),rise);
            }
            var hinge=On(f.Hub("Hinge",corner+front*.194f),rise);
            hinge.Hinge=SZ;
            float swing=-s*92;
            hinge.Turn.AddRange([(0,0),(.487f,0),(.723f,swing),(1.241f,swing),(1.359f,0),(1.389f,s*6),(1.441f,0)]);
            for(int j=0;j<4;j++){
                var p=hinge.Origin-side*s*(.136f+.249f*j);
                var slat=On(f.Limb("Door",p+SZ*.264f,p+SZ*2.904f,.361f,j%2==0?oak:walnut,Surface.Plank),hinge);
                slat.Segments=5;
            }
            On(f.Ovoid("Pull",hinge.Origin-side*s*.753f+front*.255f+SZ*1.432f,front,.21f,.225f,Taper,Surface.Bronze),hinge);
        }
        var middle=at+SZ*1.551f+front*.317f;
        On(f.Ovoid("Inside",middle,SZ,1.047f,2.292f,SootInk,Surface.Runestone),rise);
        for(int j=0;j<3;j++){
            var p=at+front*.289f+SZ*(3.02f+j*.132f);
            On(f.Limb("Cornice",p-side*(1.144f+j*.096f),p+side*(1.144f+j*.096f),.26f,j==1?Taper:oak,Surface.Plank),rise);
        }
        var prize=chest+cam*.27f;
        for(int s=-1;s<=1;s+=2){
            var basepoint=middle+front*.369f+side*.277f*s;var grab=prize+SZ*.204f*s;
            var reach=f.Hub("Pilfer",basepoint);reach.StartAt=.719f;
            reach.Path.AddRange([basepoint,grab,basepoint]);reach.PathAt.AddRange([0,.331f,.501f]);
            var wrist=On(f.Ovoid("Hand",basepoint,front,.489f,.378f,DimSilver,Surface.Mint),reach);
            HcSpan(wrist,.719f,1.251f);
            for(int j=-1;j<=1;j++)
                HcSpan(On(f.Limb("Finger",basepoint+SZ*j*.109f,basepoint+(grab-basepoint).Normalized()*.531f+SZ*j*.175f,.113f,Spectre,Surface.Mint),reach),.723f,1.254f);
            HcWake(f,"Sleeve",HcBend(basepoint,grab,cam*.125f),.719f,.331f,10,.726f,Spectre,AmethystInk);
        }
        HcBurst(c,HcWorld(m),1.05f,4.17f,13);
        var test=NightStudy!;float amount=test.Success?(test.Awake?.55f:.45f):0;
        if(test.Success){
            var lockAt=middle+front*.618f;
            var light=Brief(f.Light("Prize",prize,1.566f,Taper,Surface.Spark,1),1.05f,.807f);
            light.Path.AddRange([prize,lockAt,lockAt,hand]);light.PathAt.AddRange([0,.186f,.334f,.692f]);
            light.Sparks=(Taper,27,1.4f,.28f);
            HcWake(f,"Escape",HcBend(lockAt,hand,Vector3.Zero),1.384f,.358f,16,1.107f,Taper,AmethystInk);
            Brief(f.Light("Received",hand,2.57f,Taper,Surface.Starburst,.95f),1.717f,.369f);
        }
        return .721f;
    }

    float HauntWeb(Casting c)
    {
        c.Beats(.487f,.779f,1.203f,2.122f);
        var f=c.Stage(0,c.Centre);f.Lasts(2.122f);f.Tone=null;
        var cam=HcCam(c);var x=HcAcross(cam);var hand=HcFrame(c).Hand;
        StrataShot(c,c.Centre,14.56f);
        HcCharge(f,c,hand,VioletGas,Spectre,.323f);
        foreach(int m in c.Marks){
            var crown=HcCrown(c,m);var p=crown+SZ*1.819f;
            HcWake(f,"Night cloth",HcLob(hand,p,1.371f),.044f,.268f,11,1.216f,VioletGas,SootInk);
            Brief(f.Limb("Rift",p-x*1.629f,p+x*1.629f,.248f,AmethystInk,Surface.Mint),.239f,1.678f,.192f);
            for(int i=-1;i<=1;i++){
                var a=p+x*i*1.117f+cam*(i==0?-.643f:.264f);
                NightGate(f,a,SZ,.971f,.222f,1.862f,VioletGas);
                var spool=f.Hub("Spool",a);
                spool.Hinge=cam;
                spool.Turn.AddRange([(0,0),(.439f,-18),(.686f,26),(.938f,-12),(1.071f,3),(1.387f,0)]);
                for(int j=0;j<=6;j++){
                    float t=.309f+.029f*(6-j)+.028f*Math.Abs(i);
                    float end=1.498f+j*.039f;
                    var q=a-SZ*(.199f+j*.399f);
                    var joint=On(f.Hub("Drop",q),spool);
                    joint.StartAt=t;
                    joint.Path.AddRange([a,q+SZ*(.071f*j),q+SZ*(.071f*j),q,q,a]);
                    joint.PathAt.AddRange([0,.249f-.029f*(6-j),.845f-t,1.05f-t,1.387f-t,end-t]);
                    if(j==6){
                        HcSpan(On(f.Ovoid("Weight",q,SZ,.484f,.742f,AmethystInk,Surface.Bronze),joint),t,end,.039f);
                        HcSpan(On(f.Ovoid("Ember",q+cam*.211f,SZ,.222f,.446f,Spectre,Surface.Mint),joint),t,end,.037f);
                    }else{
                        var link=HcSpan(On(f.Add("Link",Shape.Torus,q,.518f,.518f,j%2==0?DimSilver:Taper,Surface.Bronze,Aim(cam.Rotated(SZ,j%2==0?.231f:1.062f))),joint),t,end,.037f);
                        link.Thickness=.285f;link.Segments=12;
                    }
                }
            }
            HcBurst(c,HcWorld(m),1.05f,4.38f,8);
        }
        return .779f;
    }


    float ForgeSnare(Casting c)
    {
        c.Beats(.697f,1.176f,1.781f,2.829f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Lasts(2.829f);f.Tone=null;
        var cam=HcCam(c);
        var a=HcFrame(c).Hand+SZ*.532f;
        var b=HcChest(c,m)+cam*.441f;var dir=(b-a).Normalized();
        HcCharge(f,c,a,BloodWax,Taper,.722f);
        StrataShot(c,c.Centre.Lerp(c.Source,.382f),15.366f,true);
        NightGate(f,a,dir,1.698f,.138f,2.59f,BloodWax);
        NightGate(f,b,-dir,1.451f,.864f,2.593f,Taper);
        int count=Math.Clamp((int)Math.Round(a.DistanceTo(b)/.522f),8,24);
        float pitch=a.DistanceTo(b)/count;
        Vector3 Link(float u,float time){
            float slack=1-Ease(time,1.183f,1.597f);
            float broken=Ease(time,1.856f,2.383f);
            float k=u<.5f?u*(1-broken):1-(1-u)*(1-broken);
            return a.Lerp(b,k)+MathF.Sin(Mathf.Pi*k)*(slack*(SZ*.361f+cam*1.621f)+SZ*(1.151f*broken));
        }
        HcWake(f,"Pilot",u=>Link(u,0),.177f,.747f,21,1.056f,Taper,SootInk);
        for(int j=0;j<count;j++){
            float u=(j+.5f)/count;var p=Link(u,0);
            float t=.219f+u*.796f;
            var hub=HcTour(f,"Pull",s=>Link(u,s+t),t,2.419f);
            var normal=dir.Cross(SZ).Normalized().Rotated(dir,j%2==0?.338f:1.321f);
            var ring=On(f.Add("Anchor link",Shape.Torus,p,pitch*1.381f,pitch*1.381f,j%3==1?Taper:DimSilver,Surface.Bronze,Aim(normal)),hub);
            ring.Thickness=.291f;ring.Segments=16;
            HcGrow(ring,t,.123f,2.381f,.078f);
            var glass=On(f.Add("Phantom",Shape.Torus,p,pitch*1.427f,pitch*1.427f,BloodWax,Surface.Mint,Aim(normal)),hub);
            glass.Thickness=.157f;glass.Segments=16;
            Brief(glass,t,.417f,.027f);
        }
        Brief(f.Streak("Taut",a,b,.319f,Taper,.977f),1.488f,.406f,.035f);
        HcBurst(c,HcWorld(m),1.6f,6.79f,21);
        var star=Brief(f.Light("Part",a.Lerp(b,.5f),2.541f,BloodWax,Surface.Starburst,.938f),1.849f,.431f);
        star.Sparks=(Taper,33,2.511f,.31f);
        return 1.176f;
    }

    // Shadow figures use linked hip, knee and foot pivots. Carry the outline with
    // the torso, so a foot can remain planted during the next half stride.
    static void InkFigure(Sculpt f,Piece root,Vector3 forward,float size,bool walk,Color skin)
    {
        var o=root.Origin;var side=forward.Cross(SZ).Normalized();
        var hip=o+SZ*.92f*size;
        var shoulder=hip+SZ*.791f*size+forward*.223f*size;
        var head=shoulder+(SZ*.282f+forward*.104f)*size;
        var body=On(f.Hub("Spine",hip),root);body.Hinge=side;
        body.Turn.AddRange([(0,-37),(.413f,8),(.751f,-14),(1.25f,-4),(1.71f,-38)]);
        On(f.Limb("Chest",shoulder,hip,.736f*size,skin,Surface.Runestone,kind:Shape.Cone),body);
        On(f.Ovoid("Robe",hip+SZ*.216f*size,SZ,.48f*size,.892f*size,skin,Surface.Runestone),body);
        On(f.Ovoid("Cowl",head,SZ,.478f*size,.667f*size,skin,Surface.Runestone),body);
        for(int s=-1;s<=1;s+=2){
            var arm=shoulder+side*(s*.331f*size);
            var hand=arm+(forward*.391f-SZ*.686f)*size;
            var elbow=arm+(-forward*.112f-SZ*.396f)*size;
            var swing=On(f.Hub("Reach",arm),body);swing.Hinge=side;
            var leg=hip+side*(s*.173f*size);
            var knee=leg+(forward*.124f-SZ*.461f)*size;
            var foot=leg-SZ*.882f*size;
            var stride=On(f.Hub("Hip",leg),root);stride.Hinge=side;
            var ankle=On(f.Hub("Knee",knee),stride);ankle.Hinge=side;
            for(int i=0;i<6;i++){
                float phase=(i%2==0?s:-s);
                float t=i*.291f;
                swing.Turn.Add((t,walk?phase*44:-58+i*16));
                stride.Turn.Add((t,walk?-phase*39:phase*11));
                ankle.Turn.Add((t,walk?phase>0?23:2:8));
            }
            On(f.Ovoid("Shoulder",arm,SZ,.379f*size,.402f*size,skin,Surface.Runestone),swing);
            On(f.Limb("Arm",arm,elbow,.258f*size,skin,Surface.Runestone),swing);
            On(f.Limb("Sleeve",elbow,hand,.214f*size,skin,Surface.Runestone),swing);
            On(f.Limb("Thigh",leg,knee,.297f*size,skin,Surface.Runestone),stride);
            On(f.Limb("Shin",knee,foot,.231f*size,skin,Surface.Runestone),ankle);
            On(f.Limb("Heel",foot,foot+forward*.283f*size,.191f*size,skin,Surface.Runestone),ankle);
            On(f.Ovoid("Eye",head+forward*.226f*size+side*(s*.091f*size),forward,.095f*size,.089f*size,VioletGas,Surface.Mint),body);
            On(f.Limb("Cowl cord",arm,head+side*s*.173f*size,.043f*size,VioletGas,Surface.Mint),body);
        }
    }

    float BorrowedFaces(Casting c)
    {
        c.Beats(.843f,1.137f,1.753f,2.879f);
        int first=c.Marks[0];var f=c.Stage(0,c.Centre);f.Lasts(2.879f);f.Tone=null;
        var cam=HcCam(c);var x=HcAcross(cam);var hand=HcFrame(c).Hand;
        StrataShot(c,c.Centre,13.78f,true);
        HcCharge(f,c,hand,AmethystInk,Spectre,.468f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);var dir=m==first?-x:x;
            var from=foot+dir*1.228f-cam*.69f;
            HcWake(f,"Ink",HcBend(hand,from,-SZ*.447f),.119f,.338f,15,1.583f,AmethystInk,SootInk);
            Rift(f,from,3.776f,.37f,2.791f,VioletGas);
            for(int j=0;j<3;j++){
                float lag=j*.108f;float size=1.303f-j*.221f;
                var start=from+dir*j*.391f;
                var far=foot-dir*(.945f-j*.133f)+cam*(.431f-j*.355f);
                var at=foot+cam*(.324f-j*.297f);
                var shadow=f.Hub("Afterimage",start);shadow.StartAt=.457f;
                shadow.Path.AddRange([start-SZ*3.73f,start-SZ*3.73f,start,far,at,start,start-SZ*3.73f]);
                shadow.PathAt.AddRange([0,.017f+lag,.451f+lag,.747f+lag,1.143f,1.338f+lag,1.756f+lag]);
                InkFigure(f,shadow,(dir+cam*.761f).Normalized(),size,false,j==0?SootInk:j==1?AmethystInk:DimSilver);
                HcWake(f,"Vapor",HcBend(start+SZ,far+SZ,cam*.296f),.908f+lag,.296f,6,1.36f,VioletGas,SootInk);
            }
            HcBurst(c,HcWorld(m),1.6f,5.5f,11);
        }
        return 1.137f;
    }


    float BreathLock(Casting c)
    {
        c.Beats(.631f,1.026f,1.795f,2.763f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.763f);
        var cam=HcCam(c);var x=HcAcross(cam);var hand=HcFrame(c).Hand;
        StrataShot(c,c.Centre,12.712f);
        HcCharge(f,c,hand,DimSilver,Spectre,.961f);
        foreach(int m in c.Marks){
            var p=HcCrown(c,m)-SZ*.348f+cam*.583f;
            var head=p+SZ*.826f;
            for(int i=-6;i<=6;i++){
                float h=.313f+(.527f+.374f*MathF.Cos(i*1.714f+m))*(1-Math.Abs(i)/7f);
                var a=p+x*i*.182f;
                var sound=f.Hub("Voice",a);
                sound.Hinge=cam;
                sound.Turn.AddRange([(0,0),(1.271f,0),(1.601f,89)]);
                var line=On(f.Limb("Tone",a-SZ*h,a+SZ*h,.119f,i%2==0?Spectre:DimSilver,Surface.Mint),sound);
                HcGrow(line,.181f+Math.Abs(i)*.055f,.281f,1.964f);
                line.Sizes.AddRange([(.466f,.699f),(.798f,1.106f),(1.601f-line.StartAt,.533f),(1.912f-line.StartAt,.031f)]);
            }
            for(int s=-1;s<=1;s+=2){
                var top=p+SZ*s*1.291f;
                var sheet=HcBend(hand,top,SZ*s*.526f);
                HcWake(f,"Fold",sheet,.368f,.651f,12,.94f,Spectre,DimSilver);
                var rail=f.Hub("Press",hand);
                rail.StartAt=.369f;
                rail.Path.AddRange([hand,sheet(.5f),top,top,p,p]);
                rail.PathAt.AddRange([0,.32f,.65f,.821f,1.231f,1.38f]);
                rail.Sizes.AddRange([(0,.033f),(.65f,1),(1.312f,1),(1.751f,.029f)]);
                for(int j=0;j<4;j++){
                    var a=hand-cam*j*.259f;
                    HcSpan(On(f.Limb("Sheet",a-x*1.744f,a+x*1.744f,.148f,j==0?Spectre:DimSilver,Surface.Mint),rail),.371f,2.126f);
                }
            }
            Brief(f.Light("Exhale",p,3.491f,Spectre,Surface.Smoke,.734f),1.571f,.731f).Travel=SZ*.699f;
            if(NightStudy?.Success==true){
                // The voice is pressed out of the throat as one dark breath.
                var throat=HcChest(c,m)+SZ*.57f+cam*.41f;
                Brief(f.Light("Last breath",throat,1.94f,SootInk,Surface.Smoke,.91f),1.643f,.741f,.31f).Travel=-SZ*.83f;
                Slivers(f,throat,x,1.17f,9,Spectre,1.668f,.187f);
            }
        }
        return 1.026f;
    }

    float LoomSoul(Casting c)
    {
        c.Beats(.791f,1.189f,1.744f,2.954f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.954f);
        var test=NightStudy!;int m=c.Marks[0];int ward=test.Patient;
        var hand=HcFrame(c).Hand+SZ*.497f;var cam=HcCam(c);var x=HcAcross(cam);
        var chest=HcChest(c,m)+cam*.316f;var wolf=HcChest(c,ward);
        HcCharge(f,c,hand,VioletGas,Spectre,.814f);
        var health=new Color("6efb99");
        for(int s=-1;s<=1;s+=2){
            var basepoint=hand+x*s*.533f;
            var cup=f.Hub("Bowl",basepoint);cup.Hinge=cam;
            cup.Turn.AddRange([(0,0),(.41f,s*76),(.931f,s*14),(1.617f,s*9),(2.016f,s*53),(2.331f,-s*57)]);
            HcGrow(On(f.Ovoid("Palm",basepoint,SZ,.942f,.367f,DimSilver,Surface.Mint),cup),.202f,.278f,2.359f,.233f);
            for(int i=-2;i<=2;i++){
                var p=basepoint+x*.291f*s+cam*.157f*i;var q=p+x*s*.236f+SZ*.399f;
                var point=q+SZ*(.401f-i*i*.054f)-x*.138f*s;
                HcGrow(On(f.Limb("Joint",p,q,.165f,Spectre,Surface.Mint),cup),.275f,.234f,2.337f,.223f);
                HcGrow(On(f.Limb("Tip",q,point,.161f,Spectre,Surface.Mint,kind:Shape.Cone),cup),.482f,.148f,2.283f,.179f);
            }
            var sparks=Brief(f.Light("Open",basepoint,2.089f,Spectre,Surface.Spark,.816f),2.062f,.463f);
            sparks.Sparks=(Spectre,29,1.82f,.43f);
        }
        var start=hand+SZ*.564f;
        // Bow toward the viewer, well below the unmarked guard in projection.
        var thread=HcBend(start,chest,cam*3.318f+SZ*.367f);
        for(int i=0;i<24;i++){
            float u=i/24f;var p=thread(u);var q=thread(u+1f/24);
            float t=.744f+u*.856f;
            var line=HcGrow(f.Limb("Thread",p,q,.078f,Spectre,Surface.Mint),t,.038f,2.099f-u*.406f,.049f);
            Brief(f.Streak("Silk",p,q,.326f,VioletGas,.735f),t,2.093f-u*.413f-t);
        }
        HcBurst(c,HcWorld(m),1.6f,4.863f,13);
        var pearl=HcRide(f,"Pearl",u=>thread(1-u),1.6f,1.649f,.415f);
        HcSpan(On(f.Ovoid("Core",chest,SZ,.596f,.669f,VioletGas,Surface.Mint),pearl),1.6f,2.184f);
        On(Brief(f.Light("Light",chest,2.282f,Spectre,Surface.Spark,.972f),1.6f,.662f),pearl);
        Brief(f.Light("Handoff",start,2.891f,Spectre,Surface.Starburst,.942f),2.046f,.439f,.137f);
        if(test.Trigger){
            var relay=HcLob(start,wolf,1.532f);
            HcWake(f,"Life",relay,2.083f,.307f,12,1.325f,health,AmethystInk);
            var bead=HcRide(f,"Gift",relay,2.069f,2.083f,.307f);
            HcSpan(On(f.Ovoid("Seed",start,SZ,.592f,.629f,health,Surface.Mint),bead),2.07f,2.542f);
            var shine=Brief(f.Light("Heal",wolf,3.879f,health,Surface.Spark,.921f),2.372f,.507f);
            HcLamp(shine,c,health,4.681f,2.079f,0,.391f);
            GreenRise(f,c,ward,2.29f);
        }
        return 1.189f;
    }

    float ShadowFlight(Casting c)
    {
        if(NightStudy?.Trigger!=true)return 0;
        c.Beats(.754f,1.006f,1.752f,2.896f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.896f);
        int m=c.Marks[0];var cam=HcCam(c);var crown=HcCrown(c,m)+SZ*.486f;
        var from=HcFoot(c,m)+cam*.692f;var to=HcFoot(c,c.Who.Id)-cam*2.09f+HcAcross(cam)*2.816f;
        var forward=(to-from).Normalized();var x=HcAcross(forward);
        var flare=Brief(f.Light("Passive fired",crown,2.155f,Taper,Surface.Starburst,.988f),.042f,.643f,.082f);
        flare.Sparks=(Taper,17,1.161f,.391f);
        Rift(f,from,3.19f,.273f,1.486f,VioletGas);
        var mouth=to+SZ*1.528f;
        NightGate(f,mouth,(cam*.993f-forward*.571f).Normalized(),3.481f,1.476f,2.682f,VioletGas);
        var body=f.Hub("Escaping shadow",from);
        body.StartAt=.348f;
        body.Path.AddRange([from-SZ*3.895f,from,from]);
        body.PathAt.AddRange([0,.469f,.627f]);
        var path=HcBend(from,to,-cam*1.116f);
        for(int i=1;i<=16;i++){
            float u=i/16f;
            body.Path.Add(path(u)+SZ*(.227f*MathF.Abs(MathF.Sin(u*Mathf.Pi*4))));
            body.PathAt.Add(.627f+u*1.24f);
            if(i%4==0){
                var a=path(u)+x*(i%8==0?.184f:-.184f)+SZ*.118f;
                var step=Brief(f.Floor("Footprint",a,.947f,SootInk,Surface.Veil,.929f),.975f+u*1.24f,.497f);
                step.Blend=Blend.Alpha;
            }
        }
        InkFigure(f,body,forward,1.232f,true,SootInk);
        body.Sizes.AddRange([(0,1),(1.773f,1),(1.988f,.008f)]);
        body.Path.Add(mouth);body.PathAt.Add(1.988f);
        HcWake(f,"Peel",path,1.023f,1.223f,18,1.363f,AmethystInk,SootInk);
        var pull=Brief(f.Light("Collection",mouth,4.76f,VioletGas,Surface.Accretion,.929f),2.081f,.609f);
        pull.SpinDegreesPerSecond=-279;
        return 1.006f;
    }
}
