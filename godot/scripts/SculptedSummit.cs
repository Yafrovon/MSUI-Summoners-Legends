using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    float SummitDive(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.62f,hit-.62f,hit+.26f,hit+1.06f);
        var f=c.Stage(0,c.Centre);
        var actor=Figures[c.Who.Id];
        var initial=actor.Transform;
        var d=K9Dir(c);
        var side=Vector3.Up.Cross(d);
        var touchdown=c.Centre-d*2.09f;
        var flying=c.Source.Lerp(touchdown,.34f)+Vector3.Up*2.12f+side*.55f;
        var originalView=Camera.Transform;
        Vector3 Flight(float t){
            float lift=Mathf.SmoothStep(.16f,.95f,t);
            float dive=Math.Clamp((t-.95f)/(hit-.95f),0,1);
            float back=Mathf.SmoothStep(hit+.21f,hit+1.03f,t);
            return c.Source.Lerp(flying,lift).Lerp(touchdown,dive*dive).Lerp(c.Source,back)
                +MathF.Sin(back*MathF.PI)*(Vector3.Up*1.36f-side*.84f);
        }
        var swoop=actor.CreateTween();
        swoop.TweenMethod(Callable.From<float>(real=>{
            float t=c.Clock.Map(real);
            float bank=Mathf.SmoothStep(.07f,.65f,t)-Mathf.SmoothStep(.69f,1.18f,t);
            float drop=Mathf.SmoothStep(.86f,1.38f,t)-Mathf.SmoothStep(1.49f,1.75f,t);
            float rake=Mathf.SmoothStep(hit-.08f,hit+.17f,t)-Mathf.SmoothStep(hit+.18f,hit+.6f,t);
            actor.Position=Flight(t);
            // Leave room for the raised wing even at accelerated speed.
            float room=Mathf.SmoothStep(.08f,.78f,t)-Mathf.SmoothStep(1.22f,1.87f,t);
            Camera.Position=originalView.Origin+Vector3.Up*room*.94f+originalView.Basis.Z*room*1.3f;
            actor.Basis=new Basis(Vector3.Up,-.94f*rake)*new Basis(side,.57f*drop-.32f*bank)
                *new Basis(d,-.47f*bank)*initial.Basis;
            actor.GetChild<Node3D>(1).Visible=t<.19f||t>hit+.95f;
        }),0f,c.Clock.Real(hit+1.04f),c.Clock.Real(hit+1.04f));
        swoop.TweenCallback(Callable.From(()=>{actor.Transform=initial;Camera.Transform=originalView;actor.GetChild<Node3D>(1).Visible=true;}));
        var red=new Color("b81f2c");var flame=new Color("ffce64");
        var trail=f.Hub("Downdraft",Vector3.Zero);
        trail.Animate=(p,t)=>p.Node.Position=W(Flight(t)-c.Centre)+SZ;
        HcLamp(trail,c,flame,4.21f,2.84f,.74f,1.81f);
        foreach(int sign in new[]{-1,1}){
            Vector3 Tip(float u)=>W(Flight(.74f+.86f*u)-c.Centre+side*(sign*(1.47f-.57f*u)))+SZ*1.16f;
            HcWake(f,"Wing tip vortices",Tip,.74f,.86f,21,.67f,flame,red);
            for(int j=0;j<12;j++){
                float u=j/12f;
                var streak=f.Streak("Incandescent edge",Tip(u),Tip(u+.1f),.61f,flame,.87f);
                Brief(streak,.74f+u*.86f,.28f);
            }
        }
        Ground(f,Vector3.Zero,4.71f,new Color("441a11"),red,false,2.47f);
        for(int j=0;j<18;j++){
            float u=j/17f;
            var ray=W(d.Rotated(Vector3.Up,(u-.52f)*2.62f));
            var at=W(touchdown-c.Centre)+ray*1.2f;
            var talon=f.Limb("Raking sweep",at+SZ*.17f,at+ray*1.14f+SZ*(.65f+u),.21f,flame,Surface.Flame,.84f,Shape.Cone);
            Brief(talon,hit-.06f+.23f*u,.36f,.24f);
            talon.Travel=ray*1.41f;
            var rock=f.Add("Split stone",Shape.BevelBlock,at,.36f,.49f,new Color("63362c"),Surface.Masonry);
            Arc(rock,at,at+ray*2.14f,.94f+.49f*(j%3));
            rock.SpinDegreesPerSecond=342;
            Brief(rock,hit+.13f*u,.57f);
        }
        HcBurst(c,c.Centre+Vector3.Up*.62f,hit,1.71f,19);
        foreach(var pair in Places.Where(v=>v.Key<0&&v.Key!=c.Marks[0])){
            var from=SZ*.91f;
            var end=W(pair.Value-c.Centre)+SZ*.83f;
            var stroke=HcBend(from,end,W(d)*1.29f+SZ*.66f);
            HcWake(f,"Wing sweep",stroke,hit,.22f,14,.57f,flame,red);
            HcBurst(c,pair.Value+Vector3.Up,hit+.22f,.71f,6);
        }
        return hit-.08f;
    }

    float WinterLock(Casting c,int? slowed=null)
    {
        float hit=c.Contact;
        c.Beats(.68f,hit-.64f,hit+.18f,hit+.98f);
        var f=c.Stage(0,c.Centre);
        f.Tone=null;
        var face=HcCam(c);var side=SZ.Cross(face);
        var (hand,d,left)=HcFrame(c);
        var cold=new Color("387fc3");var glow=new Color("aefffc");var steel=new Color("24223f");
        var gold=new Color("ebb465");
        HcCharge(f,c,hand,cold,glow,.69f);
        var hub=SZ*1.59f+face*2.06f;
        var socket=hub with {Z=.13f};
        Ground(f,socket,4.83f,steel,cold,false,2.66f);
        var draft=HcBend(hand,socket,SZ*.66f);
        HcWake(f,"Frost key",draft,.04f,.37f,19,.84f,glow,cold);
        var dial=f.Hub("Escapement",hub);
        dial.Animate=(p,t)=>{
            float q=Mathf.SmoothStep(.38f,.91f,t);
            p.Node.Position=hub-SZ*(4.24f*(1-q+Mathf.SmoothStep(2.02f,2.47f,t)));
            float turn=Math.Min(t,hit-.08f)*4.82f;
            p.Node.Basis=new Basis(side,-.27f)*new Basis(face,turn);
        };
        foreach(float r in new[]{.52f,1.32f,1.54f}){
            var ring=On(f.Add("Lapped wheel",Shape.Torus,hub,r*2,r*2,r==1.32f?steel:gold,Surface.Bronze,Aim(face)),dial);
            ring.Thickness=r==1.32f?.28f:.121f;
        }
        for(int j=0;j<12;j++){
            var r=side.Rotated(face,j*MathF.Tau/12);
            var cross=r.Cross(face);
            Forged(f,dial,"Cog",[r*1.36f,r*1.81f],face,'P',.214f,steel,Surface.Bronze);
            Forged(f,dial,"Gold face",[r*1.63f-cross*.136f+face*.14f,r*1.63f+cross*.136f+face*.14f],face,'K',.068f,gold,Surface.Ivory);
            if(j%2==0)On(f.Limb("Spoke",hub+r*.39f,hub+r*1.28f,.137f,gold,Surface.Bronze),dial);
        }
        On(f.Ovoid("Glass spindle",hub,face,.84f,.56f,cold,Surface.Mint),dial);
        var thread=HcBend(hand,hub,SZ*1.16f+left*.81f);
        HcWake(f,"Winter wind",thread,.51f,.62f,29,.76f,glow,cold);
        HcLamp(dial,c,glow,5.31f,3.7f,.78f,2.11f);
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre);
            var line=HcBend(hub,foot+SZ*.38f,face*.52f);
            HcWake(f,"Rime",line,1.21f,.39f,15,.46f,glow,cold);
            Brief(f.Floor("Ice sheet",foot+SZ*.146f,3.72f,cold,Surface.Fracture,1.25f),1.36f,.96f,.32f);
            if(m==slowed){
                for(int k=0;k<7;k++){
                    var r=face.Rotated(SZ,k*Mathf.Tau/7);
                    var at=foot+r*.67f;
                    float h=1.89f-r.Dot(face)*.96f;
                    var block=K9Rise(f,"Caught in time",at,h+.36f,hit+k*.013f,.19f,2.26f,.28f);
                    Forged(f,block,"Frozen second",[Vector3.Zero,SZ*(h*.56f),r*.36f+SZ*h],SZ.Cross(r),'K',.39f,cold,Surface.Mint);
                    Forged(f,block,"Cyan blade",[face*.27f,face*.27f+SZ*h*.44f,r*.36f+SZ*h],SZ.Cross(r),'V',.11f,glow,Surface.Ivory);
                }
            }
            HcBurst(c,Places[m]+Vector3.Up*.51f,hit,.81f,7);
        }
        for(int j=0;j<15;j++){
            var axis=side.Rotated(face,j*2.4f);
            var point=hub+axis*(1.92f+.17f*(j%4))+face*.32f;
            var spike=f.Limb("Glass wedge",point,hub+axis*.61f+face*.31f,.38f,cold.Lerp(glow,.29f*(j%4)),Surface.Mint,kind:Shape.Cone);
            HcGrow(spike,1.13f+.023f*j,.15f,2.22f,.12f);
            spike.Path.AddRange([spike.Origin,spike.Origin,spike.Origin-SZ*4.18f]);
            spike.PathAt.AddRange([0,1.91f-spike.StartAt,2.19f-spike.StartAt]);
            var chip=f.Ovoid("Escaped tooth",point,axis,.19f,.517f,glow,Surface.Ivory);
            Arc(chip,point,(point+axis*.71f) with {Z=.13f},.42f);
            chip.SpinDegreesPerSecond=287;
            Brief(chip,1.94f+.011f*j,.36f);
        }
        Brief(f.Light("Jammed",hub+face*.51f,4.22f,glow,Surface.Starburst,1.1f),1.47f,.36f,.31f);
        return .53f;
    }
}
