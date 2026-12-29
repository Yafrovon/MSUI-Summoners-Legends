using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Gnome Tinker. Clever brass that runs on blue spark: every cast is a different mechanism doing its one job.
public partial class Valley
{
    static readonly Color ThreeBrassLit=new("ffcf62"),ThreeCopper=new("ff9a5c"),ThreeBlued=new("5b7fd6"),ThreeSparkBlue=new("8fe9ff"),ThreeGunmetal=new("46507a");

    static void ThreeCastsTinker(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Gnome Tinker:1:Spanner"]=((v,c)=>v.ThreeSpanner(c),.08f,CastMode.Stand);
        t["catalog:Gnome Tinker:2:Field Repair"]=((v,c)=>v.ThreeFieldRepair(c),.02f,CastMode.Stand);
        t["catalog:Gnome Tinker:2:Wind Up"]=((v,c)=>v.ThreeWindUp(c),.03f,CastMode.Stand);
        t["book:Fizz"]=((v,c)=>v.ThreeSightingGlass(c),.03f,CastMode.Stand);
        t["book:Brix"]=((v,c)=>v.ThreeSpringTurret(c),.05f,CastMode.Stand);
        t["book:Wizzle"]=((v,c)=>v.ThreeEscapement(c),.03f,CastMode.Stand);
        t["book:Pip"]=((v,c)=>v.ThreeShoulderBunker(c),.05f,CastMode.Stand);
        t["book:Hexley"]=((v,c)=>v.ThreeStaticCartridge(c),.04f,CastMode.Stand);
    }
    // Where a gadget sits on its bearer: above the near shoulder, clear of the head.
    (Vector3 Seat,Vector3 X,Vector3 Flat,Vector3 Aim) ThreeShoulder(Casting c,int m)
    {
        var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();var seat=HcCrown(c,m)+SZ*.95f;
        return (seat,x,flat,(HcChest(c,ThreeStudy!.Foes[0])-seat).Normalized());
    }
    // The bearer's own basic, reported where it lands: it is what sets a gadget off.
    void ThreeBearerHits(Sculpt f,Casting c,int foe,float at)
    {
        var p=HcChest(c,foe);Brief(f.Light("Bearer's blow",p,2f,WhiteEdge,Surface.Starburst,.9f),at,.2f);Slivers(f,p,SX+SZ*.5f,1.1f,6,ThreeWarm,at,.1f);ThreeFlinch(c,foe,at,.05f);
    }

    // ── Spanner · the open jaw ───────────────────────────────────────────────
    float ThreeSpanner(Casting c)
    {
        c.Beats(.34f,.44f,0.86f,1.82f);
        var f=DrillFloor(c,1.82f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();
        var hand=HcChest(c,c.Who.Id)+W(K9Dir(c))*1.1f+SZ*.9f;var nut=HcChest(c,m)+cam*.55f;var shaft=(-x*.92f-SZ*.38f).Normalized();
        // Jaw centre rides the arc; the handle whips twice round it on the way over.
        Vector3 Jaw(float t){float u=Math.Clamp((t-.44f)/.28f,0,1);var p=(hand+x*1.2f).Lerp(nut,u)+SZ*(1.2f*Crest(u));
            float gone=Math.Clamp((t-1.24f)/.5f,0,1);if(s.Miss)gone=Math.Clamp((t-.84f)/.5f,0,1);return p+(s.Miss?x*(1.1f*Ease(t,.76f,.9f)):Vector3.Zero)+flat*(1.3f*Ease(gone,0,.5f))-SZ*(5.2f*gone*gone);}
        float Turn(float t)=>-MathF.Tau*2*Ease(t,.44f,.72f)-(s.Miss?.9f*Ease(t,.74f,.86f):.62f*Ease(t,.78f,.86f)+.62f*Ease(t,.94f,1.02f))+2.2f*(1-Ease(t,.02f,.3f));
        var hub=f.Hub("Spanner",nut);ThreeMove(hub,Jaw,t=>new Basis(cam,Turn(t)),t=>Ease(t,.02f,.26f));
        var y=cam.Cross(shaft).Normalized();
        Vector2[] body=[new(-.62f,-.3f),new(-.74f,-.62f),new(-.42f,-.92f),new(.1f,-.94f),new(.52f,-.7f),new(.78f,-.32f),new(2.5f,-.25f),new(2.78f,-.46f),new(3.12f,-.34f),new(3.2f,0),new(3.12f,.34f),new(2.78f,.46f),new(2.5f,.25f),new(.78f,.32f),new(.52f,.7f),new(.1f,.94f),new(-.42f,.92f),new(-.74f,.62f),new(-.62f,.3f),new(-.1f,.42f),new(.24f,.2f),new(.24f,-.2f),new(-.1f,-.42f)];
        On(ThreeSlab(f,"Spanner body",nut,shaft,y,body,.34f,ThreeBlued,Surface.Mint,.07f),hub).Natural=true;
        On(ThreeSlab(f,"Lit inlay",nut+cam*.18f,shaft,y,[new(.9f,-.1f),new(2.4f,-.07f),new(2.5f,0),new(2.4f,.07f),new(.9f,.1f)],.05f,ThreeSparkBlue,Surface.Mint,.015f),hub).Natural=true;
        for(int i=0;i<3;i++)On(ThreeSpun(f,"Grip ring",nut+shaft*(1.3f+.5f*i),shaft,[(.3f,-.07f),(.35f,0),(.3f,.07f)],10,ThreeBrassLit,Surface.Mint),hub).Natural=true;
        On(ThreeSpun(f,"Hanging eye",nut+shaft*2.92f+cam*.12f,cam,[(.1f,-.05f),(.2f,-.02f),(.2f,.08f),(.1f,.1f)],12,ThreeBrassLit,Surface.Mint),hub).Natural=true;
        HcWake(f,"Whirl",u=>Jaw(.44f+.28f*u)+shaft.Rotated(cam,Turn(.44f+.28f*u))*2.8f,.46f,.26f,14,.42f,ThreeSparkBlue,ThreeBrassLit);
        // The part it bites is a bright hex nut that was holding the foe's pace together.
        float off=1.02f;var hex=f.Hub("Hex nut",nut);var fall=nut+x*1.7f-SZ*(nut.Z-HcFoot(c,m).Z-.15f)+flat*.5f;
        ThreeMove(hex,t=>{if(s.Miss||t<off)return nut+cam*(.12f*Ease(t,.78f,1.02f));float u=Math.Clamp((t-off)/.34f,0,1);return u<1?nut.Lerp(fall,u)+SZ*(1.5f*4*u*(1-u)):fall+x*(.5f*Ease(t,1.36f,1.6f))-SZ*(.7f*Ease(t,1.5f,1.76f));},
            t=>new Basis(cam,Turn(Math.Clamp(t,.72f,1.02f))-Turn(.72f))*new Basis(x,t>off&&!s.Miss?(t-off)*15*(1-Ease(t,1.3f,1.5f)*.0f):0),t=>Ease(t,.6f,.7f)*(s.Miss?1-Ease(t,1.02f,1.2f):1));
        On(ThreeSpun(f,"Nut",nut,cam,[(.2f,-.17f),(.44f,-.17f),(.48f,-.1f),(.48f,.1f),(.44f,.17f),(.2f,.17f),(.2f,-.17f)],6,ThreeBrassLit,Surface.Mint),hex).Natural=true;
        for(int i=0;i<2;i++){float at=i==0?.79f:.95f;Brief(f.Light("Ratchet spark",nut+cam*.4f,1.7f+.5f*i,ThreeSparkBlue,Surface.Starburst,.9f),at,.16f);Slivers(f,nut,(x+SZ*.4f)*(i==0?-1:1),1.3f,6,ThreeWarm,at,.09f);}
        HcBurst(c,HcWorld(m),.72f,2.5f,0);
        if(s.Miss)ThreeShrug(f,c,m,1f,1.76f);
        return .44f;
    }

    // ── Field Repair · the screw clamp ───────────────────────────────────────
    float ThreeFieldRepair(Casting c)
    {
        c.Beats(.6f,.76f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();int n=0;
        foreach(int m in c.Marks){
            float d=.05f*n++;var foot=HcFoot(c,m)+flat*.5f;float tall=HcCrown(c,m).Z-foot.Z+1.35f;
            Vector3 Rise(float t)=>-SZ*((tall+2.1f)*(1-Ease(t,.04f+d,.44f+d)+Ease(t,2.0f+d,2.38f+d)));
            var clamp=f.Hub("Screw clamp",foot);ThreeMove(clamp,t=>foot+Rise(t));
            // A long bowed frame stands at the ally's side and reaches over the head and under the feet.
            On(ThreeSlab(f,"Clamp frame",foot-x*.1f,x,SZ,[new(.42f,-.12f),new(-.82f,-.12f),new(-1.22f,.2f),new(-1.34f,tall*.5f),new(-1.22f,tall-.1f),new(-.8f,tall+.26f),new(.5f,tall+.26f),new(.5f,tall-.12f),new(-.66f,tall-.12f),new(-.94f,tall-.36f),new(-1.02f,tall*.5f),new(-.94f,.34f),new(-.7f,.12f),new(.42f,.12f)],.34f,ThreeBlued,Surface.Mint,.07f),clamp).Natural=true;
            On(ThreeSlab(f,"Frame inlay",foot-x*1.27f+flat*.19f,SZ,x,[new(.5f,-.05f),new(tall*.5f,-.09f),new(tall-.4f,-.05f),new(tall-.4f,.05f),new(tall*.5f,.09f),new(.5f,.05f)],.05f,ThreeSparkBlue,Surface.Mint,.015f),clamp).Natural=true;
            var head=foot+SZ*tall;var press=HcCrown(c,m)+SZ*.42f;float gap=head.Z-press.Z;
            float Down(float t)=>gap*(Ease(t,.5f+d,1.05f+d*.3f)-Ease(t,1.72f+d,2.0f+d));
            var screw=On(f.Hub("Turning screw",head),clamp);screw.Animate=(p,t)=>{p.Node.Position=head-foot-SZ*Down(t);p.Node.Basis=new Basis(SZ,-16f*Down(t)/gap);};
            On(ThreeSpun(f,"Screw",head,SZ,Enumerable.Range(0,17).Select(i=>(i%2==0?.13f:.2f,-.3f+.105f*i)).Prepend((0f,-.3f)).Append((0f,1.42f)).ToArray(),12,ThreeBrassLit,Surface.Mint),screw).Natural=true;
            On(f.Limb("Tommy bar",head+SZ*1.24f-x*.55f,head+SZ*1.24f+x*.55f,.11f,ThreeBrassLit,Surface.Mint),screw).Natural=true;
            foreach(float e in new[]{-1f,1f})On(f.Ovoid("Bar end",head+SZ*1.24f+x*(.58f*e),x,.22f,.2f,ThreeCopper,Surface.Mint),screw).Natural=true;
            // What it presses home is a copper patch with a row of proud pins. They are driven flush one after another.
            var patch=On(f.Hub("Patch",head-SZ*.36f),clamp);patch.Animate=(p,t)=>p.Node.Position=head-SZ*.36f-foot-SZ*Down(t);
            On(ThreeSlab(f,"Patch plate",head-SZ*.36f,x,flat,[new(-.72f,-.4f),new(-.56f,-.54f),new(.56f,-.54f),new(.72f,-.4f),new(.72f,.4f),new(.56f,.54f),new(-.56f,.54f),new(-.72f,.4f)],.15f,ThreeCopper,Surface.Mint,.04f),patch).Natural=true;
            for(int i=0;i<4;i++){
                float at=1.12f+.11f*i+d;var q=head-SZ*.28f+x*(-.48f+.32f*i)+flat*.3f;
                var pin=On(ThreeSpun(f,"Pin",q,SZ,[(0,-.1f),(.09f,-.1f),(.09f,.18f),(.17f,.2f),(.15f,.31f),(0,.34f)],9,ThreeSparkBlue,Surface.Mint),patch);pin.Natural=true;
                pin.Path.AddRange([q+SZ*.26f,q+SZ*.26f,q]);pin.PathAt.AddRange([0,at-.04f,at]);HcSpan(pin,0,2.5f,0);
                Brief(f.Light("Pin set",press+x*(-.48f+.32f*i)+flat*.5f,1.0f,ThreeSparkBlue,Surface.Starburst,.9f),at,.14f);
            }
            Brief(f.Floor("Reseated",HcFoot(c,m)+SZ*.06f,2.8f,ThreeGood,Surface.Wave,.8f),1.05f,.45f,.3f);
            if(!s.Off){
                // The buff already there lasts longer: it lights up again inside the body.
                var lit=HcChest(c,m)+HcCam(c)*.5f;Brief(f.Light("Buff renewed",lit,2.6f,ThreeGood,Surface.Corona,.8f),1.6f+d,.5f,.3f);Slivers(f,lit,SZ,1.2f,7,ThreeGood,1.62f+d,.12f);
            }
        }
        return .76f;
    }

    // ── Wind Up · the butterfly key ──────────────────────────────────────────
    float ThreeWindUp(Casting c)
    {
        c.Beats(.56f,.72f,1.2f,2.46f);
        var f=DrillFloor(c,2.46f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();int n=0;
        foreach(int m in c.Marks){
            float d=.05f*n++;var foot=HcFoot(c,m)+SZ*.05f;var back=HcCrown(c,m)+SZ*.18f;var axis=(SZ*.94f+x*.34f).Normalized();var face=(cam-axis*cam.Dot(axis)).Normalized();var across=axis.Cross(face);
            // It comes down out of the air, seats with a click, turns three times ever faster, and is thrown off.
            Vector3 Seat(float t){float leave=Math.Clamp((t-1.62f-d)/.62f,0,1);return back+axis*(4.6f*MathF.Pow(1-Ease(t,.02f+d,.42f+d),1.5f))+(x*1.5f+flat*.9f)*leave+SZ*(6.4f*leave*(1-leave)-5.4f*leave*leave);}
            float Wound(float t)=>.25f*Ease(t,.5f+d,.68f+d)+2.75f*MathF.Pow(Math.Clamp((t-.7f-d)/(.86f-d),0,1),2.2f);
            var key=f.Hub("Winding key",back);ThreeMove(key,Seat,t=>new Basis(axis,MathF.Tau*Wound(t)-9f*Math.Max(0,t-1.62f-d))*new Basis(x,-5f*Math.Max(0,t-1.62f-d)),t=>Ease(t,.02f+d,.14f+d));
            On(ThreeSpun(f,"Key shaft",back,axis,[(0,-.2f),(.17f,-.2f),(.17f,.22f),(.36f,.26f),(.36f,.42f),(.15f,.48f),(.12f,.95f),(.24f,1.02f),(.24f,1.2f),(.1f,1.26f),(0,1.26f)],12,ThreeBrassLit,Surface.Mint),key).Natural=true;
            foreach(float e in new[]{-1f,1f}){
                var wing=back+axis*1.72f+across*(.7f*e);
                On(ThreeSpun(f,"Key wing",wing,face,[(.46f,-.1f),(.66f,-.1f),(.74f,0),(.66f,.1f),(.46f,.1f),(.4f,0),(.46f,-.1f)],22,ThreeBrassLit,Surface.Mint),key).Natural=true;
                On(f.Ovoid("Wing stone",wing+axis*.78f,axis,.24f,.36f,ThreeSparkBlue,Surface.Mint),key).Natural=true;
            }
            // The mainspring lies round the feet. Each turn draws it tighter; when the key lets go it runs out.
            float Coil(float t)=>1.62f-.86f*Ease(t,.7f+d,1.56f+d)+1.5f*Ease(t,1.62f+d,1.84f+d);
            ThreeLoft(f,"Mainspring",3,70,(u,v,t)=>{float a=v*MathF.Tau*3.2f-MathF.Tau*Wound(t)*.4f,r=.34f+(Coil(t)-.34f)*v;return foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r+SZ*(.3f*u*Ease(t,.4f+d,.64f+d)-.5f*Ease(t,1.86f+d,2.2f+d));},
                ThreeMatter(new("3f63c4"),ThreeSparkBlue,Colors.White,1,.45f,new(2,30),new(0,3),.74f,.4f),.4f+d,2.24f+d,0,0);
            for(int i=0;i<4;i++){float at=(new[]{.68f,1.12f,1.36f,1.52f})[i]+d;Brief(f.Light("Click",back+axis*.34f+cam*.3f,.9f+.25f*i,ThreeWarm,Surface.Starburst,.9f),at,.13f);}
            Brief(f.Floor("Run out",foot,3.4f,ThreeSparkBlue,Surface.Wave,.85f),1.62f+d,.4f,.3f);
        }
        return .72f;
    }

    // ── Fizz · the sighting glass ────────────────────────────────────────────
    float ThreeSightingGlass(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.08f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;int m=c.Marks[0],foe=s.Foes[0];var (seat,x,flat,aim)=ThreeShoulder(c,m);var cam=HcCam(c);var up=(SZ-aim*SZ.Dot(aim)).Normalized();var side=aim.Cross(up);
        var rig=f.Hub("Sighting glass",seat);
        ThreeMove(rig,t=>seat+SZ*(3.4f*(1-Ease(t,.04f,.42f)))-(SZ*6.0f+flat*1.6f)*MathF.Pow(Math.Clamp((t-2.6f)/.42f,0,1),1.5f),t=>new Basis(up,1.5f*(1-Ease(t,.5f,1.1f)))*new Basis(side,-.8f*Ease(t,2.6f,2.9f)),t=>Ease(t,.04f,.2f));
        On(ThreeSlab(f,"Rail",seat-up*.72f,aim,up,[new(-1.0f,-.06f),new(1.5f,-.06f),new(1.62f,.05f),new(1.5f,.12f),new(-1.0f,.12f)],.2f,ThreeGunmetal,Surface.Mint,.03f),rig).Natural=true;
        On(ThreeSpun(f,"Shoulder clip",seat-up*1.0f,up,[(0,-.3f),(.3f,-.28f),(.36f,-.1f),(.16f,.02f),(.16f,.3f),(0,.3f)],10,ThreeBrassLit,Surface.Mint),rig).Natural=true;
        // Three lenses, each smaller, stand folded beside the rail and swing up into one line.
        for(int i=0;i<3;i++){
            float r=.86f-.2f*i,at=.62f+.18f*i;var foot=seat-up*.7f+aim*(-.72f+.95f*i);int me=i;
            var arm=On(f.Hub("Lens arm",foot),rig);arm.Animate=(p,t)=>{p.Node.Position=foot-seat;p.Node.Basis=new Basis(aim,(me%2==0?1.75f:-1.75f)*(1-Ease(t,at,at+.16f)));};
            var eye=foot+up*(.7f);
            On(f.Limb("Lens post",foot,eye-up*r,.13f,ThreeGunmetal,Surface.Mint),arm).Natural=true;
            On(ThreeSpun(f,"Lens rim",eye,aim,[(r*.84f,-.1f),(r,-.12f),(r*1.1f,0),(r,.12f),(r*.84f,.1f),(r*.84f,-.1f)],24,ThreeBrassLit,Surface.Mint),arm).Natural=true;
            var glass=On(ThreeSpun(f,"Lens glass",eye,aim,[(0,-.14f),(r*.5f,-.1f),(r*.86f,0),(r*.5f,.1f),(0,.14f)],20,i==2?new Color("ff6a5c"):ThreeSparkBlue,Surface.Mint),arm);glass.Natural=true;glass.Blend=Blend.Alpha;glass.Alpha=.46f;
            Brief(f.Light("Lens set",eye,1.3f*r+.5f,i==2?ThreeBad:ThreeSparkBlue,Surface.Starburst,.9f),at+.15f,.2f);
        }
        Brief(f.Floor("Clipped on",HcFoot(c,m)+SZ*.06f,2.8f,ThreeWarm,Surface.Wave,.8f),1.6f,.4f,.3f);Brief(f.Light("Clipped",seat,1.9f,WhiteEdge,Surface.Starburst,.8f),1.6f,.2f);
        if(s.Off){return 1.2f;}
        // Wide red light gathers through the glasses until it is one hard line.
        var eyeOut=seat+aim*1.2f;var goal=HcChest(c,foe)+cam*.2f;float shut=s.Improved?2.72f:2.5f;
        ThreeTube(f,"Red line",26,8,(u,t)=>eyeOut.Lerp(goal,u*Ease(t,1.62f,1.72f)),(u,t)=>(.05f+.42f*(1-Ease(t,1.66f,1.94f))*(1-.6f*u))*(1-Ease(t,shut-.1f,shut)),ThreeMatter(new("ff2a1c"),new("ff7a5c"),Colors.White,.86f,1.1f,new(2,26),new(0,-5),.78f),1.62f,shut,0,0);
        // First the blessing is burned off its hook, then the brand is written, then the bearer strikes.
        var own=HcCrown(c,foe)+SZ*1.3f;
        ThreeEssence(f,c,"buff",.2f,2.5f,t=>{float g=Math.Max(0,t-1.9f);return own+x*(2.6f*g)+SZ*(2.2f*g-9f*g*g);},t=>.8f*Ease(t,.2f,.32f));
        Brief(f.Light("Hook burned",own,2f,ThreeBad,Surface.Starburst,.95f),1.88f,.2f);
        ThreeBearerHits(f,c,foe,2.14f);
        if(s.Improved){
            float shot=2.52f;var slug=f.Hub("Red shot",eyeOut);ThreeMove(slug,t=>eyeOut.Lerp(goal,Math.Clamp((t-2.38f)/(shot-2.38f),0,1)),t=>new Basis(aim,t*30),t=>t<2.38f||t>shot+.02f?.001f:1);
            On(ThreeSpun(f,"Shot",eyeOut,aim,[(0,-.7f),(.16f,-.5f),(.26f,.2f),(.12f,.62f),(0,.84f)],8,new("ff7a5c"),Surface.Mint),slug).Natural=true;
            HcWake(f,"Shot wake",u=>eyeOut.Lerp(goal,u),2.38f,.14f,10,.5f,ThreeBad,ThreeWarm);HcBurst(c,HcWorld(foe),shot,2.8f,2);ThreeFlinch(c,foe,shot,.09f);
        }
        return 1.2f;
    }

    // ── Brix · the spring turret ─────────────────────────────────────────────
    float ThreeSpringTurret(Casting c)
    {
        c.Beats(.84f,1.24f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0],foe=s.Foes[0];var (seat,x,flat,aim)=ThreeShoulder(c,m);var cam=HcCam(c);var low=(aim-SZ*aim.Z).Normalized();var side=SZ.Cross(low);
        const float shot=2.34f;bool wait=s.Off,marked=!s.Miss;
        // A shut brass box hops onto the shoulder and opens: four leaves fall outward and the gun stands up out of it.
        var box=f.Hub("Turret box",seat);
        ThreeMove(box,t=>seat+SZ*(2.6f*Crest(Ease(t,.02f,.44f)))-(low*3.2f+SZ*.7f)*(1-Ease(t,.02f,.44f))-(SZ*4.4f+flat*1.4f)*MathF.Pow(Math.Clamp((t-2.7f)/.36f,0,1),1.4f)-low*(.22f*ThreeKick(t,shot)),t=>new Basis(side,-MathF.Tau*(1-Ease(t,.02f,.44f))),t=>Ease(t,.02f,.14f));
        On(ThreeSlab(f,"Turret floor",seat-SZ*.5f,low,side,ThreeBoxed(1.0f,1.0f),.14f,ThreeGunmetal,Surface.Mint,.04f),box).Natural=true;
        for(int i=0;i<4;i++){
            var o=(i%2==0?low:side)*(i<2?1:-1);var root=seat-SZ*.46f+o*.5f;float at=.56f+.06f*i;var leaf=On(f.Hub("Leaf",root),box);var ax=SZ.Cross(o);
            leaf.Animate=(p,t)=>{p.Node.Position=root-seat;p.Node.Basis=new Basis(ax,1.85f*Ease(t,at,at+.14f)*(1-Ease(t,2.5f,2.68f)));};
            On(ThreeSlab(f,"Brass leaf",root+SZ*.5f,ax,SZ,[new(-.5f,-.5f),new(.5f,-.5f),new(.5f,.36f),new(.32f,.5f),new(-.32f,.5f),new(-.5f,.36f)],.1f,ThreeBrassLit,Surface.Mint,.03f),leaf).Natural=true;
            On(f.Ovoid("Leaf stud",root+SZ*.55f+o*.07f,o,.2f,.12f,ThreeSparkBlue,Surface.Mint),leaf).Natural=true;
        }
        var pivot=seat+SZ*.25f;var gun=On(f.Hub("Gun",pivot),box);float Up(float t)=>Ease(t,.78f,1.04f)*(1-Ease(t,2.44f,2.62f));
        gun.Animate=(p,t)=>{p.Node.Position=pivot-seat-SZ*(.55f*(1-Up(t)));p.Node.Basis=HcTurnTo(SX,(low*Up(t)+SZ*(1-Up(t))).Lerp(aim,Ease(t,1.1f,1.36f)*Up(t)).Normalized()).Scaled(Vector3.One*Math.Max(.05f,Up(t)));};
        On(ThreeSpun(f,"Breech",pivot,SX,[(0,-.62f),(.3f,-.6f),(.4f,-.42f),(.4f,-.06f),(.24f,.02f),(0,.02f)],8,ThreeGunmetal,Surface.Mint),gun).Natural=true;
        On(ThreeSpun(f,"Barrel",pivot,SX,[(.13f,0),(.13f,1.5f),(.27f,1.56f),(.31f,1.84f),(.18f,1.86f),(.18f,1.5f)],10,ThreeBrassLit,Surface.Mint),gun).Natural=true;
        // The spring round the barrel is what throws the shot. It is drawn back slowly and let go at once.
        float Drawn(float t)=>.9f*Ease(t,1.3f,1.98f)*(1-Ease(t,shot-.03f,shot+.02f))+.12f*MathF.Sin((t-shot)*50)*MathF.Exp(-Math.Max(0,t-shot)*12)*(t>shot?1:0);
        var coil=On(ThreeTube(f,"Coil spring",72,5,(u,t)=>{float a=u*MathF.Tau*7;return pivot+new Vector3(.05f+1.4f*u*(1-.62f*Drawn(t)),.36f*MathF.Cos(a),.36f*MathF.Sin(a));},(u,t)=>.062f,ThreeMatter(new("3f7ff0"),ThreeSparkBlue,Colors.White,1,.6f,new(2,40),new(0,2),.7f),0,3.06f,0,0),gun);
        Brief(f.Light("Clipped",seat,1.9f,WhiteEdge,Surface.Starburst,.8f),1.6f,.2f);Brief(f.Floor("Bolted on",HcFoot(c,m)+SZ*.06f,2.8f,ThreeWarm,Surface.Wave,.8f),1.6f,.4f,.3f);
        if(wait){return 1.24f;}
        ThreeBearerHits(f,c,foe,2.06f);
        var muzzle=pivot+aim*1.9f;var goal=HcChest(c,foe)+cam*.15f;float size=marked?1.35f:.9f;float land=shot+.1f;
        var dart=f.Hub("Spring dart",muzzle);ThreeMove(dart,t=>t<land?muzzle.Lerp(goal,Math.Clamp((t-shot)/.1f,0,1)):goal+aim*.2f-SZ*(3.4f*MathF.Pow(Math.Clamp((t-2.74f)/.32f,0,1),2)),t=>HcTurnTo(SX,aim),t=>t<shot?.001f:size);
        On(ThreeSpun(f,"Dart head",muzzle,SX,[(.1f,-.1f),(.34f,.05f),(.2f,.4f),(0,.9f)],4,ThreeSparkBlue,Surface.Mint),dart).Natural=true;On(f.Limb("Dart shank",muzzle-SX*1.1f,muzzle,.13f,ThreeGunmetal,Surface.Mint),dart).Natural=true;
        for(int i=0;i<3;i++){float a=i*MathF.Tau/3;var o=new Vector3(0,MathF.Cos(a),MathF.Sin(a));On(ThreeSlab(f,"Dart vane",muzzle-SX*.9f,SX,o,[new(-.4f,.04f),new(-.5f,.4f),new(-.1f,.36f),new(.3f,.04f)],.05f,ThreeBrassLit,Surface.Mint,.015f),dart).Natural=true;}
        Brief(f.Light("Spring thrown",muzzle,2f,ThreeSparkBlue,Surface.Starburst,.95f),shot,.18f);HcWake(f,"Dart wake",u=>muzzle.Lerp(goal,u),shot,.1f,9,.44f,ThreeSparkBlue,ThreeBrassLit);
        HcBurst(c,HcWorld(foe),land,marked?3.8f:2.4f,marked?4:1);ThreeFlinch(c,foe,land,marked?.12f:.07f);if(marked)Slivers(f,goal,aim,2.4f,14,ThreeBad,land,.14f);
        return 1.24f;
    }
    static float ThreeKick(float t,float at)=>t<at?0:MathF.Exp(-(t-at)*14)*Ease(t,at,at+.03f)*1.5f;

    // ── Wizzle · the escapement ──────────────────────────────────────────────
    float ThreeEscapement(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0];var (seat,x,flat,aim)=ThreeShoulder(c,m);var cam=HcCam(c);var y=cam.Cross(x).Normalized();var heart=seat+SZ*.35f;const int teeth=10;
        const float tick=.2f,first=.62f;float go=2.2f;
        // One tick every fifth of a second until the bearer strikes. Then it lets one tooth go for nothing.
        float Steps(float t){float q=Math.Clamp((Math.Min(t,2.78f)-first)/tick,0,99);int i=(int)q;return i+Ease(q-i,0,.32f);}
        var rig=f.Hub("Escapement",heart);ThreeMove(rig,t=>heart-SZ*(6.2f*MathF.Pow(Math.Clamp((t-2.64f)/.38f,0,1),1.5f))+SZ*(3.2f*(1-Ease(t,.03f,.44f))),t=>new Basis(SZ,2.6f*(1-Ease(t,.03f,.5f))),t=>Ease(t,.03f,.16f));
        var wheel=On(f.Hub("Escape wheel",heart),rig);wheel.Animate=(p,t)=>{p.Node.Basis=new Basis(cam,-MathF.Tau/teeth*Steps(t));p.Node.Position=Vector3.Zero;};
        // Every tooth leans forward like a breaking wave: that hook is what makes it an escape wheel and not a cog.
        var rim=new List<Vector2>();for(int i=0;i<teeth;i++){float a=i*MathF.Tau/teeth,w=MathF.Tau/teeth;Vector2 P(float r,float b)=>new(r*MathF.Cos(a+b),r*MathF.Sin(a+b));rim.AddRange([P(.8f,0),P(1.18f,-.16f*w),P(1.12f,.02f*w),P(.86f,.42f*w)]);}
        On(ThreeSlab(f,"Wheel plate",heart,x,y,rim.ToArray(),.2f,ThreeBrassLit,Surface.Mint,.04f),wheel).Natural=true;
        for(int i=0;i<5;i++){float a=i*MathF.Tau/5;var o=x*MathF.Cos(a)+y*MathF.Sin(a);On(ThreeSlab(f,"Lit window",heart+o*.5f+cam*.12f,o,cam.Cross(o),[new(-.2f,-.05f),new(.2f,-.15f),new(.24f,0),new(.2f,.15f),new(-.2f,.05f)],.05f,ThreeSparkBlue,Surface.Mint,.015f),wheel).Natural=true;}
        On(ThreeSpun(f,"Arbor",heart+cam*.08f,cam,[(.24f,0),(.24f,.1f),(.12f,.2f),(0,.22f)],12,ThreeCopper,Surface.Mint),wheel).Natural=true;
        // The anchor rocks above it. One arm drops as the other lifts, and a short pendulum keeps it honest.
        var pin=heart+y*1.5f+cam*.05f;var anchor=On(f.Hub("Anchor",pin),rig);
        float Rock(float t)=>.17f*MathF.Cos(MathF.PI*Steps(t));anchor.Animate=(p,t)=>{p.Node.Position=pin-heart;p.Node.Basis=new Basis(cam,Rock(t)*(t>go&&t<go+.3f&&!s.Off?2.1f:1));};
        On(ThreeSlab(f,"Anchor arms",pin,x,y,[new(-.12f,.2f),new(-.62f,.02f),new(-1.08f,-.42f),new(-1.12f,-.74f),new(-.92f,-.7f),new(-.84f,-.44f),new(-.5f,-.2f),new(0,-.12f),new(.5f,-.2f),new(.84f,-.44f),new(.92f,-.7f),new(1.12f,-.74f),new(1.08f,-.42f),new(.62f,.02f),new(.12f,.2f)],.22f,ThreeBlued,Surface.Mint,.05f),anchor).Natural=true;
        foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Ruby pallet",pin+x*(1.0f*e)-y*.72f,x,y,[new(-.1f,.12f),new(.1f,.12f),new(.07f,-.14f),new(-.07f,-.14f)],.26f,new Color("ff5a7a"),Surface.Mint,.03f),anchor).Natural=true;
        On(f.Limb("Pendulum rod",pin+cam*.24f,pin-y*2.55f+cam*.24f,.08f,ThreeBrassLit,Surface.Mint),anchor).Natural=true;On(ThreeSpun(f,"Bob",pin-y*2.65f+cam*.24f,cam,[(0,-.12f),(.34f,-.05f),(.4f,.02f),(.3f,.1f),(0,.14f)],18,ThreeCopper,Surface.Mint),anchor).Natural=true;
        Brief(f.Light("Clipped",seat,1.9f,WhiteEdge,Surface.Starburst,.8f),1.6f,.2f);Brief(f.Floor("In beat",HcFoot(c,m)+SZ*.06f,2.8f,ThreeCool,Surface.Wave,.8f),1.6f,.4f,.3f);
        if(s.Off){return 1.2f;}
        ThreeBearerHits(f,c,s.Foes[0],2.1f);
        // The spare tick: a loose golden tooth jumps off the wheel and is spent on the bearer's bar.
        void Spare(int to,float at,float land){
            var end=HcCrown(c,to)+SZ*.4f;var from=heart+x*1.1f;var way=HcLob(from,end,1.3f);var tooth=f.Hub("Spare tick",from);
            ThreeMove(tooth,t=>way(Ease(t,at,land)),t=>new Basis(cam,-14*Math.Max(0,t-at)),t=>t<at||t>land+.02f?.001f:1);
            On(ThreeSlab(f,"Loose tooth",from,x,y,[new(-.42f,-.24f),new(.5f,-.1f),new(.18f,.14f),new(-.3f,.3f)],.2f,new Color("fff0a8"),Surface.Mint,.05f),tooth).Natural=true;
            HcWake(f,"Tick trail",way,at,land-at,8,.4f,ThreeWarm,ThreePale);Brief(f.Light("Tick spent",end,1.8f,ThreeWarm,Surface.Starburst,.9f),land,.2f);}
        Spare(m,go,2.4f);
        if(s.Improved&&s.Pick>=0){Spare(s.Pick,2.36f,2.62f);}
        return 1.2f;
    }

    // ── Pip · the shoulder bunker ────────────────────────────────────────────
    float ThreeShoulderBunker(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0];var (seat,x,flat,aim)=ThreeShoulder(c,m);var cam=HcCam(c);var foot=HcFoot(c,m);float tall=HcCrown(c,m).Z-foot.Z+.75f;
        // Folded, it is a stack of curved plates no bigger than a satchel, riding on the shoulder.
        float open=1.86f;float Open(int i,float t)=>s.Off?0:Ease(t,open+.05f*i,open+.13f+.05f*i)*(1-Ease(t,2.66f+.04f*(4-i),2.8f+.04f*(4-i)));
        float Gone(float t)=>MathF.Pow(Math.Clamp((t-2.8f)/.3f,0,1),1.4f);
        var look=(aim-SZ*aim.Z).Normalized();float front=MathF.Atan2(look.Y,look.X);
        for(int i=0;i<5;i++){
            int me=i;float band=tall/4.4f;
            ThreeLoft(f,"Nested plate",30,7,(u,v,t)=>{
                float o=Open(me,t),come=Ease(t,.03f,.46f);
                float sweep=Mathf.Lerp(1.2f,2.7f,o),a=front+(u*2-1)*sweep;float ridge=.05f*MathF.Exp(-60*MathF.Pow(v-.86f,2))+.05f*MathF.Exp(-60*MathF.Pow(v-.14f,2));
                // Shut: small arcs one inside another. Open: a stepped dome, each plate standing in the collar of the last.
                float shutR=.62f+.15f*me,openR=1.62f-.16f*me-(me==4?.28f*v:0);float r=Mathf.Lerp(shutR,openR,o)+ridge*1.4f;
                var shutAt=seat+SZ*(v*1.05f-.62f+3.2f*(1-come));var openAt=foot+SZ*(band*me*.94f+v*band*1.12f);
                return shutAt.Lerp(openAt,o)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(r*Ease(t,.03f,.2f))-SZ*(4.6f*Gone(t));
            },ThreeMatter(i%2==0?new("3c4a86"):new("55659e"),i%2==0?ThreeBlued:new("a8b8f0"),ThreeBrassLit,1,.24f,new(10,4),Vector2.Zero,.93f,0,.9f),.03f,3.12f,0,0);
            // Rivets hold each plate, and each is a point of blue spark.
            for(int j=0;j<5;j++){float u=.12f+.19f*j;var stud=f.Ovoid("Plate rivet",seat,SZ,.15f,.15f,ThreeSparkBlue,Surface.Mint);stud.Natural=true;HcSpan(stud,0,3.12f,0);
                stud.Animate=(p,t)=>{float o=Open(me,t),a=front+(u*2-1)*Mathf.Lerp(1.2f,2.7f,o),r=Mathf.Lerp(.62f+.15f*me,1.62f-.16f*me,o)+.05f;p.Node.Position=(seat+SZ*(3.2f*(1-Ease(t,.03f,.46f)))).Lerp(foot+SZ*(band*me*.94f+.55f*band),o)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r-SZ*(4.6f*Gone(t));p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.03f,.2f));};}
        }
        Brief(f.Light("Clipped",seat,1.9f,WhiteEdge,Surface.Starburst,.8f),1.6f,.2f);Brief(f.Floor("Strapped on",foot+SZ*.06f,2.8f,ThreeWarm,Surface.Wave,.8f),1.6f,.4f,.3f);
        if(s.Off){return 1.2f;}
        for(int i=0;i<5;i++)Brief(f.Light("Plate home",foot+SZ*(tall*(.1f+.2f*i))+cam*1.5f,1.1f+.1f*i,ThreeWarm,Surface.Starburst,.8f),open+.13f+.05f*i,.13f);
        // Only once it is dug in does the bearer strike.
        ThreeBearerHits(f,c,s.Foes[0],2.4f);
        return 1.2f;
    }

    // ── Hexley · the static cartridge ────────────────────────────────────────
    float ThreeStaticCartridge(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0],foe=s.Foes[0];var (seat,x,flat,aim)=ThreeShoulder(c,m);var cam=HcCam(c);var up=(SZ-aim*SZ.Dot(aim)).Normalized();var side=aim.Cross(up);var volt=new Color("c08bff");
        const float fire=2.24f;
        // A glass jar between two copper caps. The coil inside is dull until the clip closes, then it fills with storm.
        var jar=f.Hub("Cartridge",seat);const float spent=2.5f;
        ThreeMove(jar,t=>{float g=Math.Clamp((t-spent)/.52f,0,1);return seat+SZ*(3.4f*(1-Ease(t,.03f,.42f)))-aim*(.25f*ThreeKick(t,fire)*(s.Off?0:1))+(x*-1.3f+flat*1.1f)*g+SZ*(4.6f*g*(1-g)-7.4f*g*g);},t=>new Basis(up,1.4f*(1-Ease(t,.03f,.6f)))*new Basis(side,-7f*Math.Max(0,t-spent)),t=>Ease(t,.03f,.16f));
        foreach(float e in new[]{-1f,1f})On(ThreeSpun(f,"Copper cap",seat+aim*(.72f*e),aim*e,[(.46f,-.2f),(.56f,-.16f),(.56f,.05f),(.4f,.16f),(.22f,.2f),(.18f,.42f),(.09f,.5f),(0,.5f)],16,ThreeCopper,Surface.Mint),jar).Natural=true;
        var glass=On(ThreeSpun(f,"Jar glass",seat,aim,[(.44f,-.62f),(.5f,-.3f),(.5f,.3f),(.44f,.62f)],18,volt,Surface.Mint),jar);glass.Natural=true;glass.Blend=Blend.Alpha;glass.Alpha=.3f;
        float Charge(float t)=>Ease(t,.62f,1.58f)*(s.Off?1:1-Ease(t,fire,fire+.12f));
        On(ThreeTube(f,"Live coil",60,5,(u,t)=>{float a=u*MathF.Tau*6+t*9*Charge(t);return seat+aim*(-.6f+1.2f*u)+(up*MathF.Cos(a)+side*MathF.Sin(a))*(.28f+.03f*MathF.Sin(t*60+u*30)*Charge(t));},(u,t)=>.045f+.035f*Charge(t),ThreeMatter(new("5a2aa8"),volt,Colors.White,1,1f,new(2,30),new(0,-6),.66f),0,3.1f,0,0),jar);
        On(ThreeSlab(f,"Spring clip",seat-up*.72f,aim,up,[new(-.4f,-.34f),new(.4f,-.34f),new(.3f,.24f),new(.14f,.3f),new(-.14f,.3f),new(-.3f,.24f)],.5f,ThreeGunmetal,Surface.Mint,.05f),jar).Natural=true;
        for(int i=0;i<4;i++){float at=.7f+.22f*i;float a=i*2.2f;Slivers(f,seat+aim*(i%2==0?.6f:-.6f),up*MathF.Cos(a)+side*MathF.Sin(a),.7f,4,volt,at,.1f);}
        Brief(f.Light("Clipped",seat,1.9f,WhiteEdge,Surface.Starburst,.8f),1.6f,.2f);Brief(f.Floor("Loaded",HcFoot(c,m)+SZ*.06f,2.8f,volt,Surface.Wave,.8f),1.6f,.4f,.3f);
        if(s.Off){return 1.2f;}
        ThreeBearerHits(f,c,foe,2.06f);
        // It goes off along its own thread: a corkscrew of discharge bores across and winds itself shut round the throat.
        var muzzle=seat+aim*1.25f;var throat=HcChest(c,foe)+SZ*.5f;float run=muzzle.DistanceTo(throat);var way=(throat-muzzle).Normalized();var u1=(SZ-way*SZ.Dot(way)).Normalized();var u2=way.Cross(u1);
        ThreeTube(f,"Corkscrew",110,6,(u,t)=>{
            float head=Ease(t,fire,fire+.18f),tail=Ease(t,fire+.12f,fire+.3f),q=Mathf.Lerp(tail,head,u);float a=q*MathF.Tau*7-t*20;float r=.52f*MathF.Sin(MathF.PI*Math.Clamp(q*.9f+.06f,0,1))+.06f*MathF.Sin(u*90+t*70);
            return muzzle+way*(run*q)+(u1*MathF.Cos(a)+u2*MathF.Sin(a))*r;},(u,t)=>.04f+.075f*u,ThreeMatter(new("6a2ed0"),volt,new("f0e2ff"),1,.75f,new(2,60),new(0,-8),.72f),fire,fire+.3f,0,0);
        ThreeTube(f,"Throat coil",60,6,(u,t)=>{float a=u*MathF.Tau*2.5f+t*7;return throat-SZ*(.16f*(u-.5f)*4)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(1.2f-.72f*Ease(t,fire+.18f,fire+.34f)+.03f*MathF.Sin(u*50+t*60))-SZ*(3.4f*MathF.Pow(Math.Clamp((t-2.86f)/.24f,0,1),2));},(u,t)=>.065f,ThreeMatter(new("6a34c0"),volt,Colors.White,1,.9f,new(2,40),new(0,5),.6f),fire+.18f,3.1f,0,0);
        HcBurst(c,HcWorld(foe),fire+.18f,2.9f,0);ThreeFlinch(c,foe,fire+.18f,.1f);Slivers(f,throat,way,1.9f,12,volt,fire+.18f,.12f);
        return 1.2f;
    }
}
