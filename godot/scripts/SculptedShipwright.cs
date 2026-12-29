using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    // One cable with interleaving links. A course returns points on the
    // moving line at (time along the cast, fraction of the paid-out length).
    static void Rigging(Sculpt f,int links,float at,float end,float gauge,Color iron,Color trim,Func<float,float,Vector3> course)
    {
        for(int i=0;i<links;i++){
            var link=f.Hub("Link",Vector3.Zero);
            float a=(float)i/links,b=(float)(i+1)/links;
            var cross=i%2==0?SX:SY;
            var loop=Enumerable.Range(0,13).Select(j=>SZ*(.5f+.69f*MathF.Cos(j*MathF.Tau/12))+cross*(.29f*MathF.Sin(j*MathF.Tau/12))).ToArray();
            Forged(f,link,"Rivet",loop,SZ.Cross(cross),'J',.097f,i%2==0?iron:trim,Surface.Bronze);
            Brief(link,at,end-at);
            link.Animate=(p,t)=>{
                var from=course(t+at,a);
                var extent=course(t+at,b)-from;
                float length=extent.Length(),w=Math.Min(gauge,length*1.42f);
                p.Node.Position=from;
                p.Node.Basis=length<.0001f?Basis.Identity.Scaled(Vector3.One*.001f):
                    HcTurnTo(SZ,extent/length).ScaledLocal(new(w,w,length));
            };
        }
    }

    float Keelhaul(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.34f,.63f,hit+.132f,hit+.82f);
        var (hand,d,left)=HcFrame(c);
        var f=c.Stage(0,c.Centre);
        var salt=new Color("80f7e7");var hemp=new Color("d59249");var wet=new Color("33202a");
        var ankle=SZ*.29f+HcCam(c)*.28f;
        var lead=HcBend(hand,ankle,left*1.35f+SZ*.29f);
        HcCharge(f,c,hand,hemp,salt,.39f);
        Vector3 Knot(float t,float u){
            float run=Mathf.SmoothStep(.25f,.93f,t);
            float pull=Mathf.SmoothStep(hit,hit+.53f,t);
            var wrap=left.Rotated(SZ,u*12.57f);
            var bend=MathF.Sin(u*MathF.PI);
            var line=hand.Lerp(lead(run),u*(1-pull));
            return line+left*bend*(1-run)*1.12f-SZ*.86f*bend*run*(1-pull)
                +wrap*(.46f*(1-run)+.18f*pull);
        }
        Rigging(f,18,.21f,1.58f,.51f,hemp,wet,Knot);
        var noose=f.Hub("Running noose",ankle);
        for(int i=0;i<2;i++){
            var turn=On(f.Add("Strand",Shape.Torus,ankle+SZ*(.166f*i),1.48f,1.48f,i==0?hemp:salt,Surface.Bark),noose);
            turn.Natural=true;turn.Thickness=.175f;turn.Segments=26;
        }
        noose.Animate=(p,t)=>{
            float cinch=Mathf.SmoothStep(.86f,hit,t),pull=Mathf.SmoothStep(hit,hit+.53f,t);
            p.Node.Position=lead(Mathf.SmoothStep(.28f,.87f,t)).Lerp(hand,pull)+SZ*.39f*MathF.Sin(MathF.PI*pull);
            float size=Math.Max(.001f,Mathf.SmoothStep(.17f,.39f,t)*(1.12f-.59f*cinch)*(1-pull));
            p.Node.Basis=new Basis(left,.8f*(1-cinch)+pull*2).Scaled(Vector3.One*size);
        };
        HcWake(f,"Rope spray",lead,.28f,.59f,11,.45f,salt,wet);
        var steal=HcBend(ankle,hand,SZ*.37f);
        HcWake(f,"Stolen momentum",steal,hit,.53f,16,.66f,salt,hemp);
        var prize=HcRide(f,"Salvage",steal,hit,hit,.53f);
        var ember=On(f.Ovoid("Hot end",ankle,d,.41f,.77f,salt,Surface.Plasma,.97f),prize);
        Brief(ember,hit,.65f);
        ember.Sparks=(salt,28,1.1f,.91f);
        HcLamp(prize,c,salt,3.4f,2.1f,0,.56f);
        HcBurst(c,c.Centre+Vector3.Up*.31f,hit,1.16f,9);
        Brief(f.Floor("Salt furrow",SZ*.12f,2.54f,hemp,Surface.Wave,.98f),hit-.04f,.54f,.32f).Travel=-d*1.69f;
        return .27f;
    }

    float DeepGuard(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.62f,.83f,hit+.13f,hit+.79f);
        var f=c.Stage(0,c.Centre);
        var near=HcCam(c);var side=SZ.Cross(near);
        var hull=-near*3.53f+side*.38f;
        var oak=new Color("70342e");var brass=new Color("df9842");var wash=new Color("62d5df");
        HcCharge(f,c,HcFrame(c).Hand,brass,wash,.37f);
        Ground(f,hull,5.34f,oak,wash,true,1.82f);
        for(int i=-5;i<=5;i++){
            float u=i/5f;
            var seat=hull+side*(3.81f*u)+near*(1.09f*u*u);
            var rib=f.Hub("Ship rib",seat);
            float at=.19f+Math.Abs(i)*.059f;
            rib.Animate=(p,t)=>{
                float q=Mathf.SmoothStep(at,at+.33f,t);
                float fold=Mathf.SmoothStep(1.22f,1.68f,t);
                p.Node.Position=seat-SZ*(2.71f*(1-q)+2.67f*fold);
                p.Node.Basis=new Basis(near,u*(q-1)*1.47f)*new Basis(side,.38f*(1-q));
            };
            var prow=SZ*(1.74f+.56f*u*u)-near*.44f;
            Forged(f,rib,"Curved knee",[-SZ*.31f,SZ*.29f,SZ*.84f-near*.39f,prow],side,'J',.153f,oak,Surface.Bark);
            for(int j=0;j<4;j++){
                float h=(j+.52f)/4;
                var level=prow*h+near*(.23f+.06f*MathF.Cos(j*1.72f));
                var run=(side+near*(u*.57f))*.41f;
                var plank=Forged(f,rib,"Strake",[level-run*1.21f,level-run*.9f,level+run*.9f,level+run*1.21f],near,'P',.261f,
                    j==3?brass:oak.Lerp(brass,.174f*j),j==3?Surface.Bronze:Surface.Plank);
                HcGrow(plank,at+.16f+.044f*j,.12f,1.74f);
                On(f.Ovoid("Brass tack",seat+level+near*.13f,near,.116f,.082f,brass,Surface.Bronze),rib).Natural=true;
            }
            var beam=On(f.Limb("Crest",seat+prow-side*.38f,seat+prow+side*.38f,.138f,wash,Surface.Plain,.91f),rib);
            var crest=On(f.Add("Wave shield",Shape.Torus,seat+prow*.62f+near*.41f,.73f,.73f,brass,Surface.Bronze,Aim(near)),rib);
            crest.Thickness=.17f;crest.Natural=true;
            On(f.Ovoid("Boss",seat+prow*.62f+near*.43f,near,.54f,.35f,wash,Surface.Mint),rib).Natural=true;
            Brief(beam,.65f+.039f*Math.Abs(i),.44f);
        }
        foreach(var m in c.Marks){
            var chest=HcChest(c,m);
            var line=HcBend(hull+SZ*1.83f+side*chest.Dot(side),chest,SZ*.47f);
            HcWake(f,"Foam over the gunwale",line,hit-.27f,.27f,9,.37f,wash,brass);
            var coat=f.Hub("Hull plate",chest+near*.62f);
            HcGrow(coat,hit-.08f,.14f,hit+.65f,.26f);
            for(int i=-1;i<=1;i++){
                var a=side*(i*.35f);
                Forged(f,coat,"Joint",[a+SZ*.47f,a-SZ*(.71f-.24f*Math.Abs(i))],near,'K',.157f,i==0?brass:oak,Surface.Bronze);
            }
            HcLamp(coat,c,wash,2.62f,1.91f,0,.55f);
        }
        return .44f;
    }

    // The rescue cutter moves across the victim's flank. Its thrown grapnel
    // stays behind. Only the lantern changes course and flies to the patient.
    float Lifeboat(Casting c,int? patient)
    {
        float hit=c.Contact;
        c.Beats(.68f,hit-.61f,hit+.18f,hit+1.03f);
        var f=c.Stage(0,c.Centre);
        var (hand,d,left)=HcFrame(c);
        var near=HcCam(c);
        var oak=new Color("732f21");var brass=new Color("e5992f");var linen=new Color("e5d2ac");
        var sea=new Color("195979");var foam=new Color("81e5ed");var sun=new Color("ffed8c");
        var origin=(hand+d*.63f) with{Z=.53f};
        HcCharge(f,c,hand,sea,sun,.52f);
        var flank=near*1.76f+SZ*.53f-d*2.32f;
        Ground(f,origin with{Z=0},3.87f,sea,foam,true,1.02f);
        var flood=c.Stage(1.19f,c.Centre);
        Ground(flood,(flank+d*.93f) with{Z=0},4.57f,sea,foam,true,1.39f);
        var cross=HcBend(origin,flank,near*2.19f+SZ*.53f);
        var hull=HcRide(f,"Pilot cutter",cross,0,.48f,hit-.58f,SX);
        var pose=hull.Animate;
        hull.Animate=(p,t)=>{
            pose?.Invoke(p,t);
            float dive=Ease(t,hit+.13f,hit+.71f);
            p.Node.Basis*=new Basis(SX,.18f*MathF.Sin(9*t)+.36f*dive);
            p.Node.Position+=d*Ease(t,hit-.1f,hit+.53f)*1.01f-SZ*3.98f*(1-Ease(t,.15f,.52f)+dive);
        };
        Forged(f,hull,"Keel",[-SX*1.41f,-SX*.84f-SZ*.36f,SX*.74f-SZ*.36f,SX*1.71f+SZ*.44f],SY,'J',.184f,oak,Surface.Plank);
        foreach(int s in new[]{-1,1}){
            var outboard=SY*s;
            for(int j=0;j<4;j++){
                var rail=SZ*(j*.164f-.32f);
                var curve=outboard*(.38f+.088f*j);
                Forged(f,hull,"Clinker planks",[-SX*1.43f+rail+SZ*.27f,-SX+curve+rail,SX*.69f+curve+rail,SX*1.64f+SZ*.32f+rail],
                    outboard,'J',.118f,j==3?brass:oak.Lerp(brass,.17f*j),j==3?Surface.Bronze:Surface.Plank);
            }
            On(f.Limb("Stay",origin+SX*(s*1.28f)+SZ*.24f,origin+SZ*2.24f,.054f,oak,Surface.Bark),hull).Natural=true;
        }
        On(f.Limb("Mast",origin,origin+SZ*2.41f,.115f,oak,Surface.Plank),hull).Natural=true;
        for(int i=0;i<10;i++){
            float v=i/10f;
            var high=SZ*(.48f+v*1.74f);
            var width=.91f-.36f*v;
            Forged(f,hull,"Canvas",[high-SY*width,high+SX*(.29f+.21f*MathF.Sin(v*3.14f)),high+SY*width],SX,'J',.116f,
                i is 1 or 7?brass:linen,Surface.Folio);
        }
        for(int i=0;i<19;i++){
            float u=i/18f;
            var pos=cross(u) with{Z=.14f};
            var wash=Brief(f.Floor("Foam",pos,2.72f,sea,Surface.Smoke,.71f),.27f+u*(hit-.55f),.81f,.38f);
            wash.Natural=true;wash.Travel=-d*.47f;
            foreach(int sign in new[]{-1,1}){
                var plume=f.Streak("Bow spray",pos-d*.83f+left*sign,pos+SZ*.27f,.71f,foam,.8f);
                plume.Natural=true;plume.Travel=left*(sign*.65f);
                Brief(plume,.49f+u*(hit-.61f),.41f,.33f);
            }
        }
        var bow=flank+SZ*.51f+d*.62f;
        var target=HcChest(c,c.Marks[0]);
        Rigging(f,8,hit-.22f,hit+.46f,.51f,oak,brass,(t,u)=>
            bow.Lerp(target,Mathf.SmoothStep(hit-.22f,hit,t)*u).Lerp(target,Mathf.SmoothStep(hit+.22f,hit+.46f,t)));
        var hook=HcRide(f,"Grapnel",HcLob(bow,target,.22f),hit-.22f,hit-.22f,.22f,SX);
        for(int i=0;i<3;i++){
            var barb=SY.Rotated(SX,i*MathF.Tau/3)*.32f;
            HcSpan(Forged(f,hook,"Fluke",[-SX*.58f,SX*.17f,barb,-SX*.21f+barb],SX.Cross(barb).Normalized(),'I',.088f,
                brass,Surface.Bronze),hit-.22f,hit+.51f);
        }
        HcBurst(c,c.Centre+Vector3.Up*.74f,hit,1.39f,12);
        var buoy=On(f.Ovoid("Beacon",origin+SZ*2.45f,SZ,.53f,.62f,sun,Surface.Ivory),hull);
        HcSpan(buoy,.34f,hit+.08f);
        buoy.Sparks=(sun,14,1.1f,.77f);
        HcLamp(hull,c,sun,4.78f,2.51f,.32f,hit+.16f);
        if(patient is int id&&Places.ContainsKey(id)){
            var dest=HcChest(c,id);
            var rescue=HcBend(flank+SZ*2.45f,dest,SZ*1.01f-left*1.77f);
            var lantern=HcRide(f,"Beacon returns",rescue,hit,hit,.57f);
            var core=On(f.Ovoid("Soul light",rescue(0),SZ,.61f,.82f,sun,Surface.Ivory),lantern);
            core.Sparks=(sun,24,1.4f,1.13f);
            Brief(core,hit,.65f);
            HcLamp(lantern,c,sun,4.4f,3,0,.91f);
            HcWake(f,"Life line",rescue,hit,.57f,22,.78f,sun,brass);
            Brief(f.Light("Rescued",dest,2.83f,sun,Surface.Starburst,.94f),hit+.54f,.46f,.17f);
        }
        return .52f;
    }
}
