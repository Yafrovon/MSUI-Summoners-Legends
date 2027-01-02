using Godot;
using War;
using Arpg.Client.Vfx;
namespace ScrollsAndSlots;

public partial class WarGame
{
    float storyTime;
    int beat;
    bool replay;
    Action<float>? storyMotion;
    static readonly string[] ScriptLines=[
        "","","",
        "Easy, boy. Tom has something for you.",
        "The guard’s hurt. Can you help him?",
        "Get behind my shield. I’ll make a path.",
        "I’ve got the gate. Bring those pickers home."];
    static readonly string[] CallButtons=["","","Call the wind","Call the tide","Call the flame","Gather the party","Choose party"];
    static readonly int[] CallIds=[3,2,1];
    static readonly string[] Promises=[
        "Howl raises the party’s critical rate. Open with it before your allies attack.",
        "Mend heals the party and grants immunity. Save it for a wound or a coming curse.",
        "Sunder can break defense. Follow a successful break with a hard hit."];
    void Opening(int next,bool playback)
    {
        beat=next;replay=playback;storyTime=0;
        if(!replay&&p.OpeningBeat!=beat){p.OpeningBeat=beat;Save();}
        Reset("opening");
        if(beat<3){DirectOpening();return;}
        Scene(0,portrait:true);
        Wash(0,0,1280,163,"060d1cce","060d1c00");
        if(beat<6)CallCompanion();
        else Assemble();
        Text("N O R T H S H I R E     /     "+(beat==6?"THE VINEYARDS":"THE CIRCLE"),40,25,745,53,19,Gold);
        if(beat<6)Button("Skip   ›",1101,28,142,53,SkipOpening,size:19);
        for(int i=0;i<7;i++)Fill(35+i*174,686,166,3,i<=beat?Gold:new("35415b"));
        var response=Put(new Control{MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        int from=ui.GetChildCount();
        Box(31,523,1218,147,"061320fa","b88b53");
        Trim(37,529,1206,135,25);
        Text(beat switch{5=>"Human warrior",6=>"Your first order",_=>"Mara"},62,536,807,36,22,Gold);
        Text(ScriptLines[beat],62,574,798,78,22,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Button(beat==6&&replay?"Back to journal":CallButtons[beat],894,562,320,72,AdvanceOpening,true,size:22);
        while(ui.GetChildCount()>from)ui.GetChild(from).Reparent(response,false);
        if(beat==6&&!replay)Button("Go to camp",1050,29,196,53,()=>EndOpening(false));
        var veil=Put(new ColorRect{Color=new("060918"),MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        var lineFile=media.FileName($"road-call-{beat}.wav");
        AudioStreamPlayer? spoken=null;
        if(p.Sound&&!quietOutput&&File.Exists(lineFile)){
            spoken=new AudioStreamPlayer{Stream=AudioStreamWav.LoadFromFile(lineFile),VolumeDb=-.8f};
            ui.AddChild(spoken);filmTracks.Add(spoken);
        }
        var animate=storyMotion;
        storyMotion=t=>{
            veil.Modulate=new(1,1,1,Math.Max(0,1-t*3));
            response.Visible=beat==6||t>StarterBurst+.47f;
            response.Modulate=new(1,1,1,beat==6?1:Mathf.SmoothStep(StarterBurst+.47f,StarterBurst+.8f,t));
            if(spoken!=null&&t>=(beat==6?.4f:StarterBurst+1.28f)){
                spoken.Play();spoken=null;
            }
            animate?.Invoke(t);
        };
        storyMotion(0);
    }
    void SkipOpening(){
        // The illustrated prologue and the live Northshire sequence are separate skips.
        Opening(beat==0?1:6,replay);
    }
    void AdvanceOpening(){
        if(beat<6)Opening(beat+1,replay);
        else EndOpening(true);
    }
    void EndOpening(bool battle){
        if(replay){RegionalJournal();return;}
        p.OpeningBeat=-1;Save();
        if(battle)Choose(new Trip());else Home();
    }
    void StoryActor(int id,int kind,School school,Vector3 pos,float height,float angle=1.57f){
        valley.AddUnit(id,Book.Families[kind].Models[0],school,pos,angle,height);
        valley.Figures[id].GetChild<Node3D>(1).Hide();
    }
    void InvokeCircle(Vector3 at,School school){
        var fx=new VfxNode{Position=at};valley.AddChild(fx);
        var pal=VfxPalette.For(new[]{"Fire","Frost","Nature","Holy","Arcane"}[(int)school]);
        VfxBuild.Pillar(fx,pal,1.4f,5,.18f,1.52f);
        VfxBuild.Shockwave(fx,pal,3,.65f,1.28f);
        VfxBuild.Particles(fx,pal,new Burst{Amount=130,Direction=Vector3.Up,Spread=42,Gravity=5,Lifetime=1.74f},Vector3.Zero,.3f);
        var light=new OmniLight3D{Position=at+Vector3.Up*.94f,LightColor=Tint(school),OmniRange=5,LightEnergy=3};
        valley.AddChild(light);
        var seal=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/circle_seal.gdshader")};
        seal.SetShaderParameter("ink",Tint(school));
        var ring=new MeshInstance3D{Position=at+Vector3.Up*.048f,Mesh=new PlaneMesh{Size=new(3.49f,3.49f)},MaterialOverride=seal};
        valley.AddChild(ring);
        ring.CreateTween().SetLoops().TweenMethod(Callable.From<float>(t=>{
            seal.SetShaderParameter("clock",t);
            seal.SetShaderParameter("power",.73f+.16f*Mathf.Cos(t*Mathf.Pi));
        }),0f,500f,500);
        ring.CreateTween().TweenMethod(Callable.From<float>(v=>seal.SetShaderParameter("ignite",v)),0f,1f,.74f);
        light.CreateTween().TweenProperty(light,"light_energy",.5f,2);
        if(beat<3)EventSound("summon",-7);
    }
    Ally Starter(int index)=>replay?Profile.Start(173).Unit(CallIds[index]):p.Unit(CallIds[index]);
    Action<float> FirstLight(Ally a,Vector3 at){
        var color=Tint(a.School);
        var mat=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/circle_orb.gdshader")};
        mat.SetShaderParameter("ink",new Vector3(color.R,color.G,color.B));
        var orb=new MeshInstance3D{Mesh=new QuadMesh{Size=new(5,5)},MaterialOverride=mat};
        valley.AddChild(orb);
        var lamp=new OmniLight3D{LightColor=color,OmniRange=4,LightEnergy=0};
        valley.AddChild(lamp);
        var stars=Enumerable.Range(0,a.Stars).Select(i=>SummonStar(a.Stars,i)).ToArray();
        var spray=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,
            Mesh=new SphereMesh{Radius=.5f,Height=1,Rings=2,RadialSegments=5},InstanceCount=62};
        valley.AddChild(new MultiMeshInstance3D{Multimesh=spray,MaterialOverride=new StandardMaterial3D{
            VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency=BaseMaterial3D.TransparencyEnum.Alpha,BlendMode=BaseMaterial3D.BlendModeEnum.Add}});
        bool struck=false;int count=0;
        EventSound("veil",-3);
        return t=>{
            float u=t-StarterBurst;
            float charge=Mathf.SmoothStep(0,.67f,t);
            float release=Mathf.SmoothStep(0,.16f,u);
            var center=at+Vector3.Up*(1.07f+.16f*charge);
            lamp.Position=orb.Position=center;
            orb.Visible=u<.16f;
            float pinch=Mathf.SmoothStep(-.23f,0,u);
            float size=charge*(.71f+.035f*Mathf.Sin(9*t)-.19f*pinch+.87f*release);
            orb.Basis=valley.Camera.Basis.Scaled(Vector3.One*Math.Max(.001f,size));
            mat.SetShaderParameter("clock",t);
            mat.SetShaderParameter("power",1.07f+.48f*pinch);
            mat.SetShaderParameter("fade",1-release);
            lamp.LightEnergy=(1.6f*charge+3*pinch)*(1-Mathf.SmoothStep(0,.47f,u));
            if(u>=0&&!struck){struck=true;EventSound("arrival",-2);}
            spray.VisibleInstanceCount=u>.91f?0:spray.InstanceCount;
            for(int i=0;i<spray.VisibleInstanceCount;i++){
                float angle=i*2.4f+Math.Min(0,u)*(3+i%4);
                var radial=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),Mathf.Sin(i*38.1f)*.8f).Normalized();
                float radius=u<0?.24f+(1-charge)*2.2f:.24f+(2+i%9*.22f)*(1-Mathf.Exp(-u*4));
                var pos=center+radial*radius-Vector3.Up*Mathf.Pow(Math.Max(0,u),2)*2.4f;
                var side=radial.Cross(Vector3.Back).Normalized();
                float w=(.022f+i%4*.012f)*(1-Mathf.SmoothStep(.23f,.89f,u));
                var basis=new Basis(side*w,radial*w*(1+7*Mathf.Exp(-Mathf.Abs(u)*8)),side.Cross(radial)*w);
                spray.SetInstanceTransform(i,new Transform3D(basis,pos));
                spray.SetInstanceColor(i,color.Lightened(i%4*.25f));
            }
            var marker=valley.Camera.UnprojectPosition(center);
            for(int i=0;i<stars.Length;i++){
                float age=u-.43f-i*.21f;
                var star=stars[i];
                star.Visible=age>=0;
                if(age<0)continue;
                if(i>=count){EventSound(i==stars.Length-1?"star-final":"star",-2);count++;}
                float shift=i-(stars.Length-1)*.5f;
                star.Position=new(marker.X+shift*69,94+shift*shift*8);
                star.Scale=Vector2.One*(.84f+.51f*(1-Mathf.SmoothStep(0,.084f,age))+.09f*Mathf.Sin(29*age)*Mathf.Exp(-6*age));
                star.GetChild<Control>(0).Modulate=new(1,1,1,Mathf.Exp(-7*Mathf.Abs(age-.11f)));
            }
        };
    }
    const float StarterBurst=1.04f;
    void CallCompanion(){
        int index=beat-3;
        var a=Starter(index);var f=Fighter.Create(a,[]);
        var at=new Vector3(-1.45f,0,0);
        StoryActor(a.Id,a.Kind,a.School,at,index==2?2.22f:1.98f);
        var actor=valley.Figures[a.Id];actor.Hide();
        InvokeCircle(at,a.School);
        var light=FirstLight(a,at);
        var card=Put(new Control{MouseFilter=MouseFilterEnum.Ignore},0,0,1,1);
        int first=ui.GetChildCount();
        Inlay(699,119,529,352);
        Text($"CALL   {index+1} / 3     •     {a.School}",723,143,481,40,20,Tint(a.School),true);
        Text(a.Name,715,186,495,53,33,Gold,true);
        StarRow(962-(a.Stars-1)*13,259,a.Stars,11);
        Text($"{a.Role}    •    {f.Job}",717,284,493,33,19,Cream,true);
        JewelLine(962,337,206);
        Text(Promises[index],739,347,451,103,20,Cream,true).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        while(ui.GetChildCount()>first)ui.GetChild(first).Reparent(card,false);
        var inspect=Button("Inspect skills",38,441,203,58,()=>InspectStarter(a,index),size:19);
        bool landed=false;
        storyMotion=t=>{
            var cam=valley.Camera;
            cam.Position=new(-.45f+Mathf.SmoothStep(0,1,t/4)*.86f,2.12f,7.8f-Mathf.SmoothStep(0,1,t/3)*.9f);
            cam.LookAt(new(.22f,.81f,0));
            light(t);
            actor.Visible=t>=StarterBurst+.045f;
            float u=Math.Clamp((t-StarterBurst)/.46f,0,1);
            actor.Position=at+(index switch{0=>new Vector3(0,.41f*4*u*(1-u),-.64f*(1-u)),
                1=>new Vector3(0,.27f*(1-u),0),_=>Vector3.Up*(1-u*u)*.36f});
            actor.Scale=Vector3.One*(.16f+.84f*Mathf.SmoothStep(0,.49f,u));
            inspect.Visible=u>=1;
            card.Modulate=new(1,1,1,Math.Clamp((t-1.46f)*2.5f,0,1));
            if(!landed&&u>=1){
                landed=true;valley.Play(a.Id,index switch{0=>"AttackUnarmed",1=>"SpellCastOmni",_=>"Ready1H"});
            }
        };
    }
    void InspectStarter(Ally a,int index){
        Reset("call-skills",true);
        Fill(0,0,1280,720,new("040b19aa"));
        var f=Fighter.Create(a,[]);
        Inlay(355,37,864,645);
        Text(a.School+"    /    "+a.Name,395,63,766,62,32,Gold);
        for(int i=0;i<f.Slots;i++){
            int y=138+i*107;
            Ability(f,i==3?4:i,394,y+10,75);
            Text(f.Skill(i),491,y,680,39,23,Aqua);
            Text(f.Describe(i),491,y+40,665,56,19,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        Button("‹   Circle",400,589,245,60,()=>Opening(index+3,replay));
        Button(CallButtons[beat],713,589,447,60,AdvanceOpening,true);
    }
    void Assemble(){
        for(int i=0;i<3;i++){
            var a=Starter(i);
            StoryActor(a.Id,a.Kind,a.School,new((i-1)*2.26f,0,i==1?0:-.35f),i==2?2.18f:1.62f);
            int x=296+i*242;
            Box(x,416,211,77,"081420ee","a98a54");
            Text(a.Name,x,420,211,35,19,Tint(a.School),true);
            StarRow(x+105-(a.Stars-1)*9,472,a.Stars,7);
        }
        storyMotion=t=>{
            valley.Camera.Position=new(0,2.1f,9.6f-.56f*Mathf.SmoothStep(0,1,t/3));
            valley.Camera.LookAt(new(0,.56f,0));
        };
    }
}
