using Godot;
using War;
using static Godot.Mathf;
namespace ScrollsAndSlots;

readonly record struct GrowthTiming(GrowthPreview Plan)
{
    public bool Awakens=>Plan.Kind==Investment.Awakening;
    public bool Trains=>Plan.Kind==Investment.Training;
    public float Impact=>Awakens?4.04f:Trains?1.04f:Plan.FinalStar?3.25f:2.49f;
    public float Show=>Impact+(Awakens?1.47f:Trains?.22f:.67f);
    public float End=>Show+(Awakens?.99f:Trains?.88f:.83f);
    public string Sound=>Awakens?"awaken-"+Plan.After.School.ToString().ToLowerInvariant():
        Trains?(Plan.After.Training==6?"master":"train"):Plan.FinalStar?"crown":"evolve";
}

// In a rite the subject is already standing on the seal. Keep their feet
// registered at the same point even when swapping differently sized rigs.
sealed partial class ArcaneCircle
{
    // Bound poses understate flight height and the width of some idle poses.
    static (float center,float distance) GrowthView(Ally a,float height)=>a.Kind switch{
        10=>(2.82f,12.35f),
        16 when a.Awakened=>(.72f,6.76f),
        13 or 79=>(1.17f,9.5f),
        5 or 26 or 29 or 59 or 89=>(.47f,6.6f),
        33 or 34 or 41 or 49 or 54 or 61 or 83 or 92 or 93 or 94=>(1.04f,9.2f),
        38=>(.76f,6.5f),
        27 or 63 or 85 or 46=>(1.43f,7.27f),
        43=>(1.4f,8.43f),
        60=>(.85f,7.12f),
        68=>(1.43f,8.51f),
        69=>(1.81f,8.45f),
        74=>(1.64f,8.27f),
        75=>(1.4f,12.48f),
        _=>Portrait(a,height)};

    // The spirit rigs include an opaque black emitter and rely on additive
    // layers. On a bright seal only the emitter survives. Shade the visible
    // surfaces on this instance so the prototype and combat skins stay intact.
    Node3D Subject(Ally a,int id,float angle,float height){
        scene.Camera.Environment=sky;
        scene.AddUnit(id,a.Model,a.School,Vector3.Zero,angle,height);
        var actor=scene.Figures[id];actor.GetChild<Node3D>(1).Hide();
        if(a.Kind is not (68 or 69))return actor;
        var shader=GD.Load<Shader>("res://shaders/growth_spirit.gdshader")??throw new InvalidDataException("Missing spirit shader");
        var ghost=new ShaderMaterial{Shader=shader,RenderPriority=2};
        var tint=WarGame.RiteColor(Investment.Awakening,a.School);
        ghost.SetShaderParameter("element",new Vector3(tint.R,tint.G,tint.B));
        ghost.SetShaderParameter("shade",a.Kind==68);
        ghost.SetShaderParameter("awakened",a.Awakened);
        foreach(var mesh in actor.GetChild(0).FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
            if(mesh.GetActiveMaterial(0) is not StandardMaterial3D source)continue;
            string layer=source.ResourceName;
            if(layer.Contains("_blend0_")||a.Kind==68&&layer.Contains("_blend4_")){
                mesh.Hide();continue;
            }
            if(a.Kind==68&&!a.Awakened)continue;
            if(a.Kind==69&&layer.StartsWith("mat_1__"))continue;
            ghost.SetShaderParameter("skin",source.AlbedoTexture);
            mesh.MaterialOverride=ghost;
        }
        return actor;
    }

    public void Study(Ally a,Color hue,bool roster=false){
        Subject(a,a.Id,1.35f,2.54f);
        var (y,d)=GrowthView(a,scene.FigureHeight(a.Id));
        if(roster){
            bool passive=Fighter.Create(a,[]).Trait.Passive!="";
            d*=passive?1.29f:1.12f;
            y-=passive?.066f*d:.021f*d;
        }
        var x=d*(roster?.264f:.24f);
        scene.Camera.Position=new(x,y+1.69f,d);
        scene.Camera.LookAt(new(x,y-.04f,0));
        gate.Hide();shock.Hide();paper.Hide();
        Ink(floor,hue);Ink(mist,hue);
        floor.SetShaderParameter("power",.83f);mist.SetShaderParameter("power",.58f);
        rim.LightColor=hue;lamp.LightColor=hue.Lightened(.72f);
    }

    public Action<float> Grow(GrowthTiming beat,Color hue,bool moves){
        var plan=beat.Plan;
        var before=plan.Before;var after=plan.After;
        bool change=beat.Awakens,train=beat.Trains;
        int id=change?after.Id:-1;
        var old=Subject(before,-1,1.43f,2.47f);
        var next=change?Subject(after,id,1.43f,2.47f):old;
        var from=GrowthView(before,scene.FigureHeight(-1));
        var to=GrowthView(after,scene.FigureHeight(id));
        // The angled shot sees around the left edge of the portrait set.
        if(moves){
            for(int i=0;i<5;i++){
                scene.Prop("elwynnpine01",new(-13.3f-i*.69f,-2,-12.8f+i*3.23f),1,i,14+i%3);
                scene.Prop("silverpinebush01",new(-10.6f-i*.44f,-.24f,-8+i*2.45f),.86f,i,2.2f);
            }
        }
        Streams();
        PrepareLight(debris:false);
        paper.Hide();
        var stone=Surface("ffde89",.75f);stone.AlbedoColor=hue;stone.Emission=hue;
        var side=Surface("fff6c8",.68f);side.AlbedoColor=hue.Lightened(.51f);
        var shard=new CylinderMesh{TopRadius=0,BottomRadius=.122f,Height=.296f,RadialSegments=5};
        var pebble=new CylinderMesh{TopRadius=.122f,BottomRadius=.148f,Height=.19f,RadialSegments=6};
        Node3D[] jewels=new Node3D[train?0:plan.Cost];
        for(int i=0;i<jewels.Length;i++){
            var gem=new Node3D();root.AddChild(gem);
            foreach(int sign in new[]{-1,1})
                Part(gem,change?shard:pebble,sign>0?side:stone,Vector3.Up*((change?.148f:.095f)*sign)).Rotation=new(sign<0?Pi:0,0,0);
            jewels[i]=gem;
        }
        int pose=-1;
        bool airborne=Valley.Airborne(after);
        return t=>{
            float u=t-beat.Impact;
            float release=Ramp(u/.78f),strike=u<0?0:Peak(u);
            float bind=Ramp((t-(change?1.12f:train?.3f:.58f))/(change?1.78f:train?.59f:1.13f));
            float draw=Ramp((u+.72f)/.72f);
            float settle=Ramp((t-beat.Show+.17f)/(train?.46f:.64f));
            float flare=bind*(1-release);
            float lift=change?.63f*Ramp((t-1.33f)/2.32f)*(1-Pow(Clamp(u/.62f,0,1),2)):0;
            float focus=Ramp((u+.18f)/.46f);
            float d=Lerp(from.distance,to.distance,focus),alt=Lerp(from.center,to.center,focus);
            float swing=moves?Sin(Pi*Ramp(t/beat.Impact)):0;
            float forward=moves?1:0;
            float pull=d+1.06f*swing-forward*(draw*(1-release)*.77f+.46f*strike);
            if(train)pull+=1.36f*bind*(1-settle);
            float x=d*.236f*settle;
            var cam=scene.Camera;
            float aim=alt+lift*.72f+.29f*(1-settle)+(train?.39f*bind*(1-settle):0);
            cam.Position=Orbit(Pi*.5f-(train?.14f:.42f)*swing,pull,aim+1.43f+1.1f*swing)+Vector3.Right*x;
            cam.LookAt(new(x,aim,0));
            old.Visible=!change||u<0;
            if(change)next.Visible=u>=0;
            float step=train?Ramp((u+.28f)/.29f)*(1-Ramp((u-.06f)/.47f)):0;
            old.Position=next.Position=new(0,lift,.48f*step);
            // A wingbeat, a brace or a short rush gives the new body its own entrance.
            // The tidecaller's overhead swing needs a longer windup than a staff thrust.
            float start=train?(before.Kind==6?.54f:.66f):change?1.4f:.49f;
            int action=t>=beat.Show+.13f?4:u>=(change?.56f:.07f)?3:u>=0?2:t>=start?1:0;
            if(action!=pose){
                pose=action;
                if(action==1)scene.Play(-1,train?(before.Role=="Guard"?"Attack1H":"AttackUnarmed"):
                    change?"SpellCastOmni":"Ready1H",train?1.17f:.8f);
                if(action==2&&change)scene.Play(id,airborne?"Fly":"SpellCastOmni",1.07f);
                if(action==3&&!train)scene.Play(id,airborne?"Fly":after.Role=="Hunter"?"AttackUnarmed":after.Role=="Guard"?"Ready1H":"SpellCast",.96f);
                if(action==4)scene.Play(id,"Stand",1,.21f);
            }
            for(int i=0;i<jewels.Length;i++){
                float phase=i/(float)jewels.Length;
                float rise=Ramp((t-(change?.39f+i*.145f:.23f+i/3*.085f))/.43f);
                float absorb=Ramp((u+1.19f-phase*.65f)/.49f);
                var gem=jewels[i];gem.Visible=rise>0&&absorb<1;
                float radius=change?1.95f:1.89f+.24f*(i%3);
                float angle=Tau*phase+(change?1:-1)*(t*.82f+bind*1.42f+t*bind*.71f);
                gem.Position=Orbit(angle,radius*(1-absorb),.05f+rise*(.87f+.7f*bind+.33f*Sin(t*4+phase*Tau)+lift));
                gem.Scale=Vector3.One*Max(.001f,rise*(1-absorb));
                gem.Rotation=new(.28f*Cos(t+i),i+t*3,.32f*Sin(i+t));
            }
            float energy=change?1:train?.32f:.73f;
            sky.FogLightColor=new Color("151b36").Lerp(hue,.14f*flare);
            sky.FogDensity=.024f+.045f*flare;
            sky.AmbientLightEnergy=.47f-.29f*flare;
            sun.LightEnergy=.92f-.69f*flare+.31f*release;
            lamp.LightColor=hue.Lightened(.65f);lamp.LightEnergy=1.01f+.8f*flare+strike*4;
            rim.LightColor=hue;rim.LightEnergy=1.65f+flare*3+strike*7;
            void Emit(ShaderMaterial mat,Color ink,float power){
                Ink(mat,ink);mat.SetShaderParameter("power",power);mat.SetShaderParameter("clock",t);
            }
            floor.SetShaderParameter("ignite",.11f+.89f*Ramp(t/(train?.68f:1.22f)));
            Emit(floor,hue,.57f+.66f*flare+strike);
            gate.Visible=!train;
            gate.Scale=Vector3.One*(.48f+.55f*bind+.17f*release);
            Emit(halo,hue,(.76f*bind+.13f)*energy*(1-.8f*release)+strike);
            mist.SetShaderParameter("rays",flare*.38f+strike);
            Emit(mist,hue,.32f+.58f*flare+strike*1.25f);
            float coil=1.07f-.64f*draw+.93f*release;
            helix.SetShaderParameter("coil",coil);counter.SetShaderParameter("coil",coil);
            Emit(helix,hue,energy*flare*1.17f);
            Emit(counter,hue.Lightened(.41f),energy*flare*.87f);
            shock.Visible=u>=0&&u<.82f;
            shock.Scale=Vector3.One*(.38f+6.63f*release);
            Emit(wave,hue,2.07f*(1-release));
            globe.Visible=change&&u>-.97f&&u<.16f;
            if(globe.Visible){
                float size=.01f+Ramp((u+.97f)/.86f)*(1.33f-.27f*draw+.69f*Ramp((u+.11f)/.22f));
                globe.Position=Vector3.Up*(alt+lift)+Vector3.Back*.42f;
                globe.Basis=cam.Basis.Scaled(Vector3.One*size);
                Emit(orb,hue,1.21f+strike*.36f);
                orb.SetShaderParameter("fade",1-Ramp(u/.16f));
            }
            Scatter(u,hue,!train);
            for(int i=0;i<dust.InstanceCount;i++){
                float age=PosMod(i*.618f+t*(.32f+.033f*(i%7)),1);
                float radius=(.35f+PosMod(i*.79f,1)*2.25f)*(1-.59f*draw*(1-release));
                var pos=Orbit(i*2.4f+t*(1+bind),radius,.12f+age*(2.1f+bind*1.42f));
                float width=.012f+.006f*(i%4);
                var tint=i%4==0?new Color("fffac9"):hue;
                tint.A=Sin(age*Pi)*(.38f+.59f*bind)*(1-settle);
                dust.SetInstanceColor(i,tint);
                dust.SetInstanceTransform(i,new(Basis.Identity.Scaled(new(width,width*(1+2*flare),width)),pos));
            }
        };
    }
}
