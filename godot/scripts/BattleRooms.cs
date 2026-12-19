using Godot;
using War;
namespace ScrollsAndSlots;

public partial class Valley
{
    bool largeBoss;
    public static bool HasRoute(Trip t)=>t.Scenario||t.Instance;
    public static string Landmark(Trip t,int wave){
        if(!HasRoute(t))return "";
        if(t.Scenario&&t.Area>0)return Book.Regions[t.Area].Name;
        if(t.Instance&&Book.Lighting.ContainsKey(t.Area))
            return wave==t.Waves?t.BossName:Book.Patrols[(t.Area,wave)][0].Name;
        int n=wave-1;
        if(t.Scenario)return new[]{"Vine rows","Timber crossing","Abbey road","Timber yard","Market green","Orchard","Riverpaw camp"}[(n+t.Stage-1)%7];
        return (t.Mode==Mode.Dungeon?new[]{"Keep courtyard","Silverlaine’s hall","Fenrus’s lair","Arugal’s tower"}:
            new[]{"Lucifron’s cavern","Magmadar’s den","Garr’s pass","Golemagg’s forge","The Firelord’s pool"})[n];
    }

    void Backdrop(Trip t,int wave,Godot.Environment env,MeshInstance3D floor)
    {
        var sun=GetChildren().OfType<DirectionalLight3D>().First();
        eye=new(0,9.3f,14.7f);
        look=new(-.2f,.57f,0);
        Camera.Position=eye;Camera.LookAt(look);
        void Light(Vector3 pos,string color,float power,float range=6){
            if(pos.Z<0)pos.Z-=StageExtension;
            AddChild(new OmniLight3D{Position=pos,LightColor=new(color),LightEnergy=power,OmniRange=range});
        }
        void Place(string name,float x,float depth,float h,float yaw=0){
            var n=media.Model(name);AddChild(n);n.Rotation=new(0,yaw,0);
            n.Scale=Vector3.One*h/Math.Max(.1f,Bounds(n).Size.Y);
            var b=Bounds(n);
            n.Position+=new Vector3(x-b.GetCenter().X,-b.Position.Y,-depth-b.End.Z-StageExtension);
            var test=Bounds(n).Grow(.25f);
            if(test.Intersects(ClearStage))throw new InvalidDataException(name);
            scenery.Add((name,test));
        }
        if(t.Scenario&&t.Area!=0){
            var region=Book.Landscape[t.Area];
            int view=(t.Stage-1)*3+wave-1;
            var random=new Random(t.Area*673+view);
            env.FogDensity=.009f;
            bool eerie=t.Area is 5 or 9 or 13 or 24 or 32 or 34 or 35 or 39;
            bool hot=t.Area is 23 or 26 or 28 or 30 or 33 or 38;
            env.FogLightColor=new(eerie?"657488":hot?"d29571":"93afc7");
            sun.LightColor=new(eerie?"a3c5ff":hot?"ffc594":wave==2?"ffcf94":"ffedcc");
            sun.LightEnergy=eerie?.57f:.81f;
            sun.RotationDegrees=new(-39,42+view*26,0);
            if(floor.MaterialOverride is ShaderMaterial ground){
                BindTexture(ground,"grass",media.Texture(region[0])!);
                BindTexture(ground,"road",media.Texture(region[1])!);
                ground.SetShaderParameter("tint",new Color(eerie?"a8b4ce":"fff9ec"));
                ground.SetShaderParameter("route",1f);
            }
            int main=(t.Stage+wave*2)%5;
            float center=(wave==1?-4:wave==2?5:0)+random.Next(-2,3);
            Place(region[3+main],center,6.3f,7.4f+random.Next(6),.62f*(view%7));
            Place(region[3+(main+1+t.Stage%4)%5],center>0?-10:11,10,8.7f,1.2f+view*.4f);
            for(int i=0;i<13;i++)
                Place(region[2],(i-6)*3.2f,14+random.Next(7),10+random.Next(7),i);
            foreach(int s in new[]{1,-1})
                Place(region[2],s*(10+random.Next(4)),6.7f,6+random.Next(4),view+s);
            if(eerie)Light(new(center,2,-6),"7adcb2",5);
            return;
        }
        if(t.Scenario){
            var index=(wave+t.Stage-2)%7;
            env.FogDensity=.007f;
            sun.LightEnergy=.65f;
            sun.RotationDegrees=new(-39,35+index*14,0);
            sun.LightColor=new(index==1?"ffc069":"ffdb98");
            env.AmbientLightColor=new(index==1?"93b5df":"b6d6ff");
            env.AmbientLightEnergy=.61f;
            if(floor.MaterialOverride is ShaderMaterial land)land.SetShaderParameter("route",index+1f);
            for(int j=0;j<14;j++)Place(j%3==1?"elwynnpine01":"elwynntreemid01",(j-6.5f)*4,13+j%3*2,14+j%4,j*.71f);
            for(int side=-1;side<=1;side+=2){
                Place("elwynntreemid01",side*10,7.6f,10,side*.6f);
                for(int n=0;n<5;n++)Prop("elwynnbush09",new(side*9,0,-4+n*1.65f),1,n,1.6f);
                if(index==2)Place("lamppost",side*7.2f,6.3f,4.15f,side*1.55f);
                Light(new(side*6,2.7f,-4),"ffb236",3);
            }
            switch(index){
                case 0:
                    Place("westfallshed",-5,9,6,.4f);
                    for(int i=0;i<4;i++)Place("elwynnvineyard01",i*3.5f-4.3f,6.5f+i%2,1.9f,.52f);
                    Place("westfallscarecrow",3,6,3.6f,.15f);break;
                case 1:
                    Place("elwynnwidebridge",0,6.2f,5.8f,.2f);
                    Place("elwynncliffrock01",-6.5f,6,4);break;
                case 2:
                    Place("nsabbey",.4f,7.4f,16,1.27f);
                    foreach(int sign in new[]{-1,1})Place("stormwindlionbanner",sign*4,6,4.4f,1.5f);break;
                case 3:Place("redridge_stable",-3,7.2f,6.3f,.3f);Place("gemminecar02",4,6,2.3f,1);break;
                case 4:Place("stormwindvendorawning01",-3,7,4.6f);Place("well",2.2f,6,3.4f);break;
                case 5:Place("westfallwagon01",1,7,4,.87f);Place("westfallbarrel01",-3,6,1.5f);break;
                case 6:Place("gnolltent03",-1,7,5.3f,1.9f);Place("generalweaponrack01",4,6,2.4f);break;
            }
            return;
        }
        bool core=t.Mode==Mode.Raid;
        if(t.MidEncounter(wave)){
            eye=new(0,11.4f,16.7f);
            look=new(-.11f,1.71f,0);
            Camera.Fov=39.5f;
            Camera.Position=eye;Camera.LookAt(look);
        }
        if(wave==t.Waves){
            largeBoss=true;
            eye=new(0,12.4f,17.6f);
            look=new(.06f,core?2.45f:2.42f,0);
            Camera.Fov=40.6f;
            Camera.Position=eye;Camera.LookAt(look);
        }
        bool expanded=Book.Lighting.TryGetValue(t.Area,out var colors);
        string prefix=expanded?$"wing-{t.Area}":core?"core":"keep";
        var room=media.Model(expanded?$"{prefix}-{wave}":$"{prefix}-room-{wave}");AddChild(room);
        room.Position+=Vector3.Forward*StageExtension;
        var bounds=Bounds(room).Grow(.25f);
        if(bounds.Intersects(ClearStage))throw new InvalidDataException("Room enters stage");
        scenery.Add((prefix,bounds));
        env.Sky=null;
        env.BackgroundMode=Godot.Environment.BGMode.Color;
        if(expanded){
            var tint=new Color(colors.Ambient);
            env.BackgroundColor=env.FogLightColor=tint.Darkened(.46f);
            env.FogDensity=.011f;env.AmbientLightColor=tint.Lerp(Colors.White,.62f);env.AmbientLightEnergy=.72f;
            sun.LightColor=tint.Lerp(Colors.White,.54f);sun.LightEnergy=.76f;
            sun.RotationDegrees=new(-48,32+wave*47,0);
            floor.MaterialOverride=new StandardMaterial3D{AlbedoTexture=media.Texture($"{prefix}-{wave}"),Uv1Scale=new(15,15,15),
                AlbedoColor=tint.Lerp(Colors.White,.69f).Darkened(t.Area is 6 or 8 or 10 or 11 or 17 or 23?.32f:.09f),Roughness=.94f};
            for(int side=-1;side<=1;side+=2){
                float x=side*(3.2f+wave%3*1.55f);
                Light(new(x,2.6f,-6.45f),colors.Torch,4.2f,11);
                if(t.Area is 5 or 8 or 18 or 19 or 26){
                    Place(wave%2==0?"humanbraziermagic":"generalcandelabra01",x,6.32f,2.16f);
                }else if(t.Area is 0 or 14 or 15 or 16 or 21 or 22)
                    Place("volcanicventmed01",x,6.55f,1.63f+wave*.41f,side);
            }
            Light(new(0,3,3),"ffefcf",1.6f,11);
            return;
        }
        env.BackgroundColor=env.FogLightColor=new(core?"5c170d":"283451");
        env.FogDensity=core?wave==2?.05f:.018f:.014f;
        env.AmbientLightColor=new(core?"ba8990":"98b4e8");
        env.AmbientLightEnergy=core?.55f:.64f;
        sun.LightColor=new(core?"ffae75":"abc7ff");sun.LightEnergy=core?.8f:.68f;
        sun.RotationDegrees=new(-48,126,0);
        int slot=(core?new[]{0,9,3,0,1}:new[]{27,49,33,33})[wave-1];
        var tile=media.Texture($"{prefix}-floor-{slot}");
        if(core){
            var shader=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/core.gdshader")};
            BindTexture(shader,"basalt",tile!);
            BindTexture(shader,"lava",media.Texture("core-floor-5")!);
            shader.SetShaderParameter("channel",(wave-1)*.25f);
            if(wave==2){
                for(int i=-3;i<=3;i++)Place("volcanicventmed01",i*3.7f,7.4f+Math.Abs(i),3.6f+.78f*Math.Abs(i),i);
            }
            if(wave==3)Place("blackrocklavafalls01",-3,8,9);
            if(wave==4)foreach(int side in new[]{-1,1})Place("volcanicventlarge01",side*5.3f,6,4.8f,side);
            if(wave==5)Place("blackrocklavafalls02",1,8,9);
            floor.MaterialOverride=shader;
            foreach(var mesh in room.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
                // Managed handles on the room's shared mesh, materials and textures are let go at once: see Media.Prototype.
                using var shape=mesh.Mesh;
                for(int i=0;i<shape.GetSurfaceCount();i++){
                    using var surface=mesh.GetActiveMaterial(i);
                    if(surface is StandardMaterial3D mat&&mat.ResourceName is "core_5" or "core_21" or "core_12"){
                        using var lava=mat.AlbedoTexture;
                        mat.EmissionEnabled=true;mat.EmissionTexture=lava;
                        mat.Emission=new("ff6814");mat.EmissionEnergyMultiplier=3;
                    }
                }
            }
            for(int i=-1;i<=1;i++)Light(new(i*6,1.2f,-4.3f),"ff4409",5,9);
            Light(new(0,3,4),"ffb689",1.7f,11);
            var ash=new CpuParticles3D{Amount=100,Lifetime=3,EmissionShape=CpuParticles3D.EmissionShapeEnum.Box,
                EmissionBoxExtents=new(10,0,3),Position=new(0,0,-6),Gravity=new(.3f,.92f,0),
                Direction=Vector3.Up,InitialVelocityMin=.4f,InitialVelocityMax=1.5f,ScaleAmountMin=.017f,ScaleAmountMax=.052f,
                Mesh=Arpg.Client.Vfx.VfxBuild.Ball,MaterialOverride=new StandardMaterial3D{EmissionEnabled=true,Emission=new Color("ff660e"),EmissionEnergyMultiplier=3}};
            AddChild(ash);
        }else{
            floor.MaterialOverride=new StandardMaterial3D{AlbedoTexture=tile,Uv1Scale=new(16,16,16),AlbedoColor=new("a9a5b6"),Roughness=.86f};
            if(wave==2){
                for(int side=-1;side<=1;side+=2){
                    Place("shadowfangtable02",side*4,6.1f,1.35f,side*.4f);
                    Place("shadowfangchair01",side*4,7.9f,2.3f);
                    Place("shadowfangbanner02",side*6,8,5,1.5f);
                }
                var runner=new MeshInstance3D{Mesh=new PlaneMesh{Size=new(3,26)},Position=Vector3.Up*.012f,
                    MaterialOverride=new StandardMaterial3D{AlbedoTexture=media.Texture("keep-floor-1"),Uv1Scale=new(1,6,1)}};
                AddChild(runner);
            }
            for(int side=-1;side<=1;side+=2){
                Light(new(5*side,3,-5),wave>=3?wave==4?"9861ff":"1fd4fa":"ff8a31",6,10);
                if(wave>=3)Place("humanbraziermagic",side*(wave==3?3:6),6.5f,2.7f);
                if(wave==3)Place("generalbookstacktall01",side*5,6.1f,1.6f);
                if(wave==1)Place("silverpinetree01",side*7.9f,6.4f,9,side*.54f);
            }
            Light(new(1,2,4),"afbbff",1.9f,11);
        }
    }
    public void Arrive(float duration){
        foreach(var (id,actor) in Figures){
            if(!actor.Visible||id==-1&&largeBoss)continue;
            var dest=Places[id];
            actor.Position=dest+new Vector3(id>0?-1.7f:1.5f,0,-.32f);
            Play(id,"Run",1.25f);
            var t=actor.CreateTween();
            t.TweenProperty(actor,"position",dest,duration*.85f).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
            t.TweenCallback(Callable.From(()=>Play(id,"Stand")));
        }
    }
}
