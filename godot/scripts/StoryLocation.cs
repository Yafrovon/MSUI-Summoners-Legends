using Godot;
namespace ScrollsAndSlots;

public partial class Valley
{
    // Stage marks relative to locations.txt. Local -Z points at the landmark.
    // Each return revisits the same landmarks with a different camera path.
    static readonly (float X,float Z,float Bearing)[] Marks=[
        (-9,9,-17),(21,-1.5f,114),(-12.5f,14.5f,-89),(38,-26,113),(-4,-18,138),
        (-3.5f,-9,-75),(-17,18,4),(33,-33,-142),(1,-26,0),(27,16,-29),
        (14.5f,-3,-88),(-5.5f,-2.5f,174),(30,-3,38),(24,10,121),(-12,-16.5f,-171),
        (6,21.5f,137),(-3,14.5f,171),(15,-2,-35),(-18.5f,-3,-15),(1.5f,2,-157),
        (-32,-32,-29),(16,-8,119),(-12,2,-118),(14,7,44),(5,-10,72),
        (-32,-12,-99),(-1,-5,-138),(34,31,-20),(3,-2,-14),(0,-28,51),
        (-1,6,-87),(30,21,35),(-4,-10,-66),(-4,16,-144),(30,15,22),
        (-26,32,-59),(-2,31,-90),(2,4,46),(17,10,6),(-6,-19,-85)
    ];
    Vector2 storyMark;
    float? storyAngle;
    bool OffStage(float[] p){
        if(!storyAngle.HasValue||OS.GetCmdlineUserArgs().Contains("--scout"))return false;
        var v=new Vector2(p[0],p[2])-storyMark;
        v=v.Rotated(storyAngle.Value);
        return v.Y>24||v.LengthSquared()>88*88||Math.Abs(v.X)>34+Math.Max(0,-v.Y)*1.65f;
    }
    Transform3D stageToWorld=Transform3D.Identity;
    public Vector3 OnRoad(float x,float z,float rise=0){
        if(districtRoot==null)return new(x,rise,z);
        var p=stageToWorld*new Vector3(x,0,z);
        return new(x,Ground(p.X,p.Z)-stageToWorld.Origin.Y+rise,z);
    }
    public void Survey(int view){
        float a=Mathf.DegToRad(view*45);
        var forward=new Vector3(-Mathf.Sin(a),0,-Mathf.Cos(a));
        Camera.Position=view==8?new(0,63,.01f):-forward*7+Vector3.Up*2.4f;
        Camera.LookAt(view==8?Vector3.Zero:forward*6+Vector3.Up*2.7f);
        Camera.Fov=view==8?67:49;
    }
    void UplandPass(){
        // Keep the middle clear for the prisoner. The road winds between
        // two rows of trees on the far side of the Syndicate camp.
        void Place(string key,float x,float z,float size,float yaw){
            var prop=media.Model(key);
            AddChild(prop);
            prop.Rotation=new(0,yaw,0);
            prop.Scale=Vector3.One*(size/Math.Max(.01f,Bounds(prop).Size.Y));
            var box=Bounds(prop);
            prop.Position+=OnRoad(x,z,-.11f)-new Vector3(box.GetCenter().X,box.Position.Y,box.GetCenter().Z);
        }
        for(int i=0;i<16;i++){
            int side=i%2==0?-1:1;
            Place("elwynnpine01",side*(6+i%5*1.71f),-4.5f-1.6f*i,8+(i*13%7)*1.41f,i);
            if(i%3==1)Place("elwynncliffrock01",side*8,-10-i,3.24f+i%4,.32f*i);
        }
        Place("westfallwagon01",8.22f,-14.3f,2.2f,-.68f);
        for(int i=0;i<2;i++){
            float x=i==0?-4.4f:4.87f,z=i==0?-6.7f:-13.1f;
            Place("lamppost",x,z,3.8f,.42f);
            AddChild(new OmniLight3D{Position=OnRoad(x,z,2.88f),LightColor=new("ff9856"),LightEnergy=3.8f,OmniRange=6.48f});
        }
    }
    void SetLocation(int area,Godot.Environment env){
        var (x,z,angle)=Marks[area];
        storyAngle=Mathf.DegToRad(angle);
        storyMark=new(x,z);
        ReadPlace("story-"+area,false);
        stageToWorld=new(new Basis(Vector3.Up,Mathf.DegToRad(angle)),OnMap(x,z));
        districtRoot!.Transform=stageToWorld.AffineInverse();
        if(area==18)UplandPass();
        bool night=area is 5 or 9 or 13 or 18 or 24 or 32 or 34 or 35 or 36 or 39;
        bool forest=area is 3 or 14 or 25 or 27 or 31;
        bool dry=area is 1 or 6 or 10 or 12 or 17 or 20 or 23 or 26 or 28 or 30 or 33 or 38;
        env.FogLightColor=new(night?"53627e":forest?"8299b0":dry?"f1b889":"b2cce0");
        env.FogDensity=night?.017f:forest?.015f:.0105f;
        env.FogSkyAffect=.97f;
        env.AmbientLightColor=new(night?"9db7eb":forest?"c9d2ff":"d5e5ff");
        env.AmbientLightEnergy=night?.41f:.56f;
        var sun=GetChildren().OfType<DirectionalLight3D>().Single();
        sun.LightColor=new(night?"9dc9ff":area==2?"fff4e2":dry?"ffce91":"ffdfaf");
        sun.LightEnergy=night?.56f:area==2?.36f:area is 0 or 7 or 15?.61f:.79f;
        if(area==2)env.AmbientLightEnergy=.39f;
        sun.RotationDegrees=new(-38,area%2==0?-32:38,0);
        if(night){
            env.BackgroundMode=Godot.Environment.BGMode.Color;
            env.BackgroundColor=new("233152");
            AddChild(new OmniLight3D{Position=OnRoad(-1,2,2),OmniRange=8,LightEnergy=1.48f,LightColor=new("ffb56b")});
        }
    }
}
