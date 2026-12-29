#if DEBUG
using Godot;
using War;
using static Godot.Mathf;
namespace ScrollsAndSlots;

// A controlled lighting comparison. Never put the review materials on the
// cached model, or charge an investment to inspect a proposed treatment.
public partial class WarGame
{
    readonly List<ShaderMaterial> studyLayers=[];
    readonly List<(Node3D mote,float phase)> studyMotes=[];
    int studyFrame;
    bool subtleStudy;
    // Additional controlled pass. Two different muzzle rigs and one armor fit.
    static readonly (int kind,School school)[] presenceSubjects=[
        (4,School.Wind),(7,School.Light),(0,School.Fire)];
    Node3D? muzzle;
    readonly List<(Node3D puff,float phase,bool trail)> wisps=[];
    void StudyMist(Node3D body,Color color){
        muzzle=body.GetChild<Node3D>(0).FindChild("Attachment_17",true,false) as Node3D
            ?? throw new InvalidDataException("Missing muzzle in presence study");
        var fog=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/awakening_mist.gdshader")};
        fog.SetShaderParameter("ink",new Vector3(color.R,color.G,color.B));
        var plane=new QuadMesh{Size=Vector2.One};
        for(int j=0;j<29;j++){
            var w=new MeshInstance3D{Mesh=plane,MaterialOverride=fog,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            valley.AddChild(w);
            wisps.Add((w,j<17?j/17f:(j-17)/12f,j>=17));
        }
    }
    void FlowMist(float t,int kind){
        if(muzzle==null)return;
        var actor=valley.Figures[4];
        var forward=actor.GlobalBasis*(new Vector3(-.54f,0,.84f));
        var side=forward.Cross(Vector3.Up);
        // Socket 17 moves with the skull on both rigs. Socket 34 sits on the neck.
        var source=muzzle.ToGlobal(kind==4?new Vector3(.015f,.025f,0):new Vector3(.325f,.064f,0));
        foreach(var (w,phase,trail) in wisps){
            float u=PosMod(phase+t*(trail?1.78f:1.14f),1);
            float wave=Sin(phase*38+u*3);
            float pulse=trail?SmoothStep(2.64f,2.96f,t)*(1-SmoothStep(3.46f,4.12f,t)):
                Pow(Max(0,Sin(2.56f*(t+.12f)-u*1.5f)),1.6f);
            float r=(.15f+.29f*u)*Sin(Pi*u)*pulse;
            w.Visible=r>.008f;
            if(!w.Visible)continue;
            w.GlobalPosition=trail?actor.GlobalPosition-forward*(.42f+.73f*u)
                +side*(phase<.5f?.21f:-.21f)+Vector3.Up*(.085f+.18f*u+.06f*wave):
                source+forward*(.015f+(kind==7?.38f:.51f)*u)+side*(.085f*u*wave)
                +Vector3.Up*(u*(-.36f+.23f*u+.09f*Cos(phase*33)));
            w.Scale=new(r*(trail?1.7f:1.1f),r*(trail?.51f:.87f),1);
            w.RotationDegrees=new(0,0,trail?9:25*wave);
        }
    }
    const float Column=2.62f;
    static readonly (int kind,School school)[] auraSubjects=[
        (4,School.Wind),(0,School.Fire),(1,School.Dark),(6,School.Water),(7,School.Light),(0,School.Fire)];
    void AuraSetup(int index){
        studyLayers.Clear();studyMotes.Clear();
        wisps.Clear();muzzle=null;
        bool gearStudy=subtleStudy?index==2:index==5;
        Reset("growth");Scene(p.Camp,portrait:true);
        var (kind,school)=(subtleStudy?presenceSubjects:auraSubjects)[index];
        var a=new Ally{Kind=kind,School=school,Awakened=true};
        Color color=RiteColor(Investment.Awakening,school);
        var bg=valley.GetChildren().OfType<WorldEnvironment>().Single().Environment;
        bg.FogLightColor=new("0d182a");bg.FogMode=Godot.Environment.FogModeEnum.Depth;
        bg.FogDepthBegin=9.9f;bg.FogDepthEnd=19;bg.FogDensity=.96f;bg.AmbientLightEnergy=.34f;
        valley.Camera.Environment=bg;
        var cam=valley.Camera;cam.Projection=Camera3D.ProjectionType.Orthogonal;
        cam.Size=Column*4*9/16;
        float y=kind is 4 or 7?.91f:1.23f;
        cam.Position=new(0,y+1.28f,9.3f);cam.LookAt(new(0,y,0));
        var key=valley.GetChildren().OfType<DirectionalLight3D>().Single();
        key.LightEnergy=.65f;key.LightColor=new("fff5e9");
        foreach(var light in valley.GetChildren().OfType<OmniLight3D>())light.Hide();
        valley.AddChild(new DirectionalLight3D{RotationDegrees=new(-34,154,0),LightColor=new("a2d2ef"),LightEnergy=.43f});
        var haze=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/awakening_haze.gdshader")};
        haze.SetShaderParameter("ink",new Vector3(color.R,color.G,color.B));studyLayers.Add(haze);
        haze.SetShaderParameter("eye_height",y+1.28f);
        cam.Far=32;
        haze.SetShaderParameter("equipment",gearStudy);
        haze.SetShaderParameter("quiet",subtleStudy);
        haze.RenderPriority=121;
        var quad=new MeshInstance3D{Mesh=new QuadMesh{Size=new(2,2)},MaterialOverride=haze,
            ExtraCullMargin=50,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        valley.AddChild(quad);
        Wash(0,0,1280,266,"030b18ff","030b1800");
        Wash(0,488,1280,232,"030b1800","030b18ff");
        Text(gearStudy?"A W A K E N I N G       /       E Q U I P M E N T":$"A W A K E N I N G      /      {school.ToString().ToUpperInvariant()}",0,21,1280,32,16,Gold,true);
        Text(a.Name+"    ·    "+a.Family.Name,0,57,1280,51,32,Cream,true);
        string[] labels=["Current","A    Radiant edge","B    Inner current","C    Rising embers"];
        string[] desc=["Awakened model","Light follows the outline","Energy under the surface","Magic escaping the body"];
        if(gearStudy){
            labels=["Current","A    Armaments","B    Pauldrons","C    Full set"];
            desc=["Awakened model","Blade and shield","Plate shoulders","Equipment and aura"];
        }
        if(subtleStudy){
            labels=gearStudy?["Current","Radiant edge","Full set","Full set + light"]:
                ["Current","Radiant edge","Eyes and claws","Living magic"];
            desc=gearStudy?["Awakened model","Light and fine sparks","Shield, sword and plate","Equipment and subtle aura"]:
                ["Awakened model","Light and fine motes","Elemental accents","Markings, breath and trails"];
        }
        var shader=GD.Load<Shader>("res://shaders/awakening_study.gdshader");
        for(int i=0;i<4;i++){
            Vector3 foot=new((i-1.5f)*Column,0,0);
            valley.AddUnit(i+1,a.Model,school,foot,1.05f,2.29f);
            var body=valley.Figures[i+1];body.GetChild<Node3D>(1).Hide();
            if(kind is 4 or 7)body.Scale=Vector3.One*1.21f;
            if(i>0)Fill(320*i,148,1,425,new("d7c89645"));
            Text(labels[i],320*i,598,320,44,23,i==0?Dim:Gold,true);
            Text(desc[i],320*i,644,320,33,17,Cream,true);
            if(i==0)continue;
            if(gearStudy&&(!subtleStudy||i!=1)){
                void Replace(int socket,string key){
                    if(body.FindChild("Attachment_"+socket,true,false) is not Node3D anchor)return;
                    foreach(var n in anchor.GetChildren().OfType<Node3D>())n.Hide();
                    var item=media.Model(key+"-"+socket,school);
                    if(socket==1)item.Scale*=.60f;
                    anchor.AddChild(item);
                }
                if(subtleStudy||i is 1 or 3){Replace(1,"db-19364-0");Replace(0,"elwynn-off-hand-01");}
                if(i is 2 or 3){Replace(5,"plate-shoulder-01");Replace(6,"plate-shoulder-01");}
                if(i!=3)continue;
            }
            if(subtleStudy&&!gearStudy&&i==3)StudyMist(body,color);
            ShaderMaterial Layer(bool gear,int shell=0){
                var mat=new ShaderMaterial{Shader=shader};
                mat.SetShaderParameter("origin",foot);
                mat.SetShaderParameter("ink",new Vector3(color.R,color.G,color.B));
                mat.SetShaderParameter("mode",subtleStudy?1:i);
                mat.SetShaderParameter("quiet",subtleStudy);
                mat.SetShaderParameter("beast",subtleStudy&&!gearStudy&&i>=2?kind:0);
                mat.SetShaderParameter("marks",i==3&&subtleStudy);
                mat.SetShaderParameter("veil",(float)shell);
                mat.SetShaderParameter("armor",gear);
                if(!subtleStudy&&i==3&&shell<1)mat.NextPass=Layer(gear,shell+1);
                studyLayers.Add(mat);return mat;
            }
            var skin=Layer(false);var equipment=Layer(true);
            foreach(var mesh in body.GetChild(0).FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
                if(mesh.GetActiveMaterial(0) is not StandardMaterial3D source)continue;
                if(source.BlendMode!=BaseMaterial3D.BlendModeEnum.Mix)continue;
                mesh.MaterialOverlay=mesh.GetPath().ToString().Contains("Attachment_")?equipment:skin;
            }
            if(!subtleStudy&&i!=3)continue;
            var spark=new SphereMesh{Radius=.019f,Height=.075f,RadialSegments=5,Rings=2};
            var fire=new StandardMaterial3D{AlbedoColor=color.Lightened(.32f),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
                EmissionEnabled=true,Emission=color,EmissionEnergyMultiplier=.7f};
            for(int j=0;j<(subtleStudy?9:32);j++){
                var mote=new MeshInstance3D{Mesh=spark,MaterialOverride=fire,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
                body.AddChild(mote);studyMotes.Add((mote,j*.61803f));
            }
        }
    }
    void AuraTour(){
        if(studyFrame==0)subtleStudy=Arg("look")=="subtle";
        int len=Arg("quick")=="1"?24:150;
        int sceneIndex=studyFrame/len,frame=studyFrame%len;
        if(sceneIndex==(subtleStudy?presenceSubjects:auraSubjects).Length){GD.Print(subtleStudy?"PRESENCE PASS two beasts and warrior":"AURA PASS five elements and equipment");CloseGame();return;}
        if(frame==0)AuraSetup(sceneIndex);
        float t=frame/30f;
        float spin=sceneIndex==5?.32f+.35f*Sin(t*Tau/5):.24f*Sin(t*Tau/5);
        bool beast=subtleStudy?sceneIndex<2:sceneIndex is 0 or 4;
        if(subtleStudy)spin=beast?.16f+.36f*Sin(t*Tau/5):.13f+.39f*Sin(t*Tau/5);
        for(int i=1;i<=4;i++){
            var actor=valley.Figures[i];actor.Rotation=new(0,spin,0);
            if(!subtleStudy||!beast)continue;
            if(frame==80)valley.Play(i,"Walk",1,.15f);
            if(frame==103)valley.Play(i,"Stand",1,.19f);
            float advance=SmoothStep(2.66f,3.45f,t);
            actor.Position=new((i-2.5f)*Column+.14f-.065f*advance,0,.69f*(advance-.5f));
        }
        if(subtleStudy&&beast)FlowMist(t,presenceSubjects[sceneIndex].kind);
        foreach(var mat in studyLayers)mat.SetShaderParameter("beat",t);
        foreach(var (mote,phase) in studyMotes){
            if(subtleStudy){
                float progress=PosMod(phase+t*(beast?.28f:.39f),1);
                float theta=phase*23+progress*(sceneIndex==0?1.71f:.39f);
                float radius=.54f+.19f*Cos(phase*25)+.16f*progress;
                float height=(beast?1.27f:2.2f)*(.16f+.55f*PosMod(phase*7,1)+.45f*progress);
                mote.Position=new(radius*Cos(theta),height,radius*Sin(theta));
                mote.Scale=new Vector3(.72f,beast?.33f:.52f,.72f)*Max(.001f,Sin(progress*Pi));
                continue;
            }
            float u=PosMod(phase+t*(.62f+.14f*Cos(phase)),1);
            float angle=phase*18+.47f*Sin(phase+t*2);
            float r=(.49f+.19f*Sin(phase*24)+.26f*u)*(sceneIndex is 0 or 4?1:.89f);
            float h=sceneIndex is 0 or 4?1.6f:2.61f;
            mote.Position=new(r*Cos(angle),h*(.12f+.43f*PosMod(phase*19,1)+.64f*u),r*Sin(angle));
            mote.Scale=Vector3.One*Max(.001f,Sin(u*Pi)*(.69f+.35f*Sin(phase*23)));
        }
        if(frame==19)RewardCapture((subtleStudy?"Presence":"Aura")+$"-{sceneIndex}");
        studyFrame++;
    }
}
#endif
