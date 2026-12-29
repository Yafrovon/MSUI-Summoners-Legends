using Godot;
using Arpg.Client.Vfx;
namespace ScrollsAndSlots;

public partial class Valley
{
    public bool AbbeySet;
    void DressNorthshire(Godot.Environment env){
        LaneGrowth(0,true);
        env.FogDensity=.011f;
        env.FogLightColor=new("d9c9b4");env.FogSkyAffect=.59f;
        env.AmbientLightColor=new("b2c1e4");env.AmbientLightEnergy=.53f;
        var sun=GetChildren().OfType<DirectionalLight3D>().Single();
        sun.LightColor=new("ffe2a9");sun.LightEnergy=1.05f;
        sun.RotationDegrees=new(-31,53,0);
        AddChild(new DirectionalLight3D{RotationDegrees=new(-24,-137,0),LightColor=new("fff2d0"),LightEnergy=.49f});
        // Stage around the road's centre line. Building origins in the local
        // pack can be inside the foundations, well away from the front steps.
        void PutProp(string name,float x,float z,float height,float yaw=0,bool facade=false){
            var prop=media.Model(name);
            AddChild(prop);
            prop.Rotation=new(0,yaw,0);
            prop.Scale=Vector3.One*(height/Math.Max(.01f,Bounds(prop).Size.Y));
            var box=Bounds(prop);
            float cx=box.GetCenter().X;
            if(name is "elwynnwoodfence01" or "elwynnvineyard01" or "stormwindlionbanner")
                cx=x<0?box.End.X:box.Position.X;
            prop.Position+=new Vector3(x-cx,-box.Position.Y-.05f,z-(facade?box.Position.Z:box.GetCenter().Z));
        }
        PutProp("nsabbey",0,10,20,1.45f+Mathf.Pi,true);
        PutProp("westfallwagon01",2.95f,-24.1f,2.34f,-.61f);
        PutProp("westfallcrate",1.5f,-21.75f,.95f,-.83f);
        PutProp("westfallshed",8,-18,6,.45f);
        PutProp("westfallwagon01",-5.65f,-5.4f,2.8f,.12f);
        PutProp("westfallbarrel01",-3.64f,-3.65f,1.21f);
        PutProp("westfallcrate",-4.46f,-2.57f,1.14f,.28f);
        PutProp("westfallcrate",3.76f,-1,.89f,-.3f);
        PutProp("westfallcrate",4.65f,-1.35f,1.22f,.19f);
        PutProp("westfallbarrel01",4.59f,-.19f,1.19f,.7f);
        PutProp("westfallscarecrow",5,-10,3.1f,.8f);
        var rng=new Random(137);
        foreach(int side in new[]{-1,1}){
            PutProp("stormwindlionbanner",side*5.4f,6.3f,5.9f,side*.34f+1.57f);
            PutProp("lamppost",side*3.5f,-2.09f,4.15f,side*1.56f);
            AddChild(new OmniLight3D{Position=new(side*3.46f,2.86f,-2.04f),LightColor=new("ff9d3c"),LightEnergy=3.25f,OmniRange=5});
            for(int i=0;i<8;i++)PutProp("elwynnvineyard01",side*(5.45f+i%2),-9-3*i,1.78f,1.53f);
            for(int i=0;i<5;i++)PutProp("elwynnwoodfence01",side*4.65f,-7.95f-i*5,1.23f,1.58f);
            for(int i=0;i<13;i++){
                PutProp(i%3==2?"elwynnpine01":"elwynntreemid01",side*(9+rng.NextSingle()*4),11-i*3.8f,11+rng.NextSingle()*7,i);
                PutProp("elwynnbush09",side*(5.7f+rng.NextSingle()*1.7f),9-i*2.7f,.9f+rng.NextSingle(),i*.71f);
            }
            for(int i=0;i<5;i++)PutProp("elwynncliffrock01",side*(14+i*1.7f),11-11*i,9+i,side*i);
        }
        // Close the far end of the road even for the low tracking camera.
        for(int i=-6;i<=6;i++){
            PutProp("elwynncliffrock01",i*4,-41+i%3,10+i%4,i*.71f);
            PutProp(i%2==0?"elwynntreemid01":"elwynnpine01",i*4,-32+i%2,12+i%3,i);
            PutProp("elwynnbush09",i*3.47f,-30+i%3,2.94f+i%2,i);
        }
        AddChild(new CpuParticles3D{Amount=154,Lifetime=9,Preprocess=8,EmissionShape=CpuParticles3D.EmissionShapeEnum.Box,
            EmissionBoxExtents=new(7,3,10),Position=new(0,3,-5),Direction=new(.74f,.2f,.12f),Spread=39,
            Gravity=new(0,-.076f,0),InitialVelocityMin=.2f,InitialVelocityMax=.8f,
            ScaleAmountMin=.008f,ScaleAmountMax=.019f,Mesh=VfxBuild.Ball,
            MaterialOverride=new StandardMaterial3D{AlbedoColor=new("ffe3a4"),EmissionEnabled=true,Emission=new("ffda77"),EmissionEnergyMultiplier=1.2f}});
    }
}
