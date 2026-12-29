using Godot;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // The figure is far enough away for recognition by gesture. Hide the
    // uniform of the borrowed rig, keep a rim of light on the staff.
    void OnTheRidge(Node3D figure){
        var body=figure.GetChild<Node3D>(0);
        foreach(var mesh in body.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
            if(mesh.GetParent().Name.ToString().Contains("Attachment"))continue;
            for(int i=0;i<mesh.GetSurfaceOverrideMaterialCount();i++){
                if(mesh.GetActiveMaterial(i) is not StandardMaterial3D src)continue;
                var dark=(StandardMaterial3D)src.Duplicate();
                dark.AlbedoColor=new("221d2b");
                mesh.SetSurfaceOverrideMaterial(i,dark);
            }
        }
        var cloth=new StandardMaterial3D{AlbedoColor=new("281d2b"),Roughness=1,CullMode=BaseMaterial3D.CullModeEnum.Disabled};
        var drape=new SurfaceTool();drape.Begin(Mesh.PrimitiveType.Triangles);
        Vector3 Fold(float u,float v)=>new((.37f+.26f*v)*u,1.87f-v*1.66f+.08f*Mathf.Cos(u*8)*v,
            .27f+.32f*v+.055f*Mathf.Sin(14*u)-u*u*.23f);
        for(int i=0;i<32;i++){
            float a=i/16f-1,b=a+.0625f;
            foreach(var point in new[]{Fold(a,0),Fold(a,1),Fold(b,0),Fold(b,0),Fold(a,1),Fold(b,1)})drape.AddVertex(point);
        }
        drape.GenerateNormals();
        figure.AddChild(new MeshInstance3D{Mesh=drape.Commit(),MaterialOverride=cloth});
        figure.AddChild(new OmniLight3D{Position=new(-.34f,1.8f,-.45f),OmniRange=4,LightEnergy=3.1f,LightColor=new("ee5540")});
        var embers=new CpuParticles3D{Amount=43,Lifetime=1.55f,Position=Vector3.Up*.64f,
            EmissionShape=CpuParticles3D.EmissionShapeEnum.Sphere,EmissionSphereRadius=.68f,
            Direction=Vector3.Up,Gravity=Vector3.Up*.78f,InitialVelocityMin=.51f,InitialVelocityMax=1.46f,
            ScaleAmountMin=.013f,ScaleAmountMax=.043f,Mesh=new SphereMesh{RadialSegments=6,Rings=3},
            MaterialOverride=new StandardMaterial3D{AlbedoColor=new("ffc48a"),EmissionEnabled=true,Emission=new("ff5331"),EmissionEnergyMultiplier=3.8f}};
        figure.AddChild(embers);
    }

    Node3D? RoadBinding(bool show){
        if(!show)return null;
        var circle=new Node3D{Position=valley.OnRoad(0,-4,.065f)};
        valley.AddChild(circle);
        var seal=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/circle_seal.gdshader")};
        seal.SetShaderParameter("ink",new Color("be83ff"));
        seal.SetShaderParameter("ignite",1);
        seal.SetShaderParameter("power",.93f);
        var patch=new SurfaceTool();
        patch.Begin(Mesh.PrimitiveType.Triangles);
        void Mark(int i,int j){
            var uv=new Vector2(i/16f,j/16f);
            patch.SetUV(uv);
            patch.AddVertex(valley.OnRoad((uv.X-.5f)*3.4f,-4+(uv.Y-.5f)*3.4f,.058f)-circle.Position);
        }
        for(int i=0;i<16;i++)for(int j=0;j<16;j++){
            Mark(i,j);Mark(i+1,j);Mark(i,j+1);
            Mark(i,j+1);Mark(i+1,j);Mark(i+1,j+1);
        }
        circle.AddChild(new MeshInstance3D{Mesh=patch.Commit(),MaterialOverride=seal});
        return circle;
    }

    Node3D RoadEvidence(string motif,bool ending){
        var root=new Node3D();
        valley.AddChild(root);
        MeshInstance3D Piece(Mesh geometry,string color,float x,float y,float z,float angle=0){
            var n=new MeshInstance3D{Mesh=geometry,Position=new(x,y,z),RotationDegrees=new(0,angle,0),
                MaterialOverride=new StandardMaterial3D{AlbedoColor=new(color),Roughness=.82f}};
            root.AddChild(n);
            return n;
        }
        void Bar(float w,float h,float d,string color,float x,float y,float z,float angle=0)=>
            Piece(new BoxMesh{Size=new(w,h,d)},color,x,y,z,angle);
        void Disc(float radius,float h,string color,float x,float y,float z)=>
            Piece(new CylinderMesh{Height=h,TopRadius=radius,BottomRadius=radius},color,x,y,z);
        if(motif=="Scent"&&!ending){
            Bar(.13f,.044f,.22f,"3d2417",0,0,0);
            Piece(new SphereMesh{Radius=.094f,Height=.12f},"93472b",0,.043f,.035f);
            Disc(.079f,.15f,"a15e3c",0,.084f,-.065f);
            Disc(.066f,.015f,"361d12",0,.16f,-.065f);
            return root;
        }
        bool letter=motif=="Seal"||motif=="Bargain"&&!ending||motif=="Well"&&ending;
        bool coins=motif=="Purse"||motif=="Scent"&&ending||motif=="Thirst"&&!ending;
        bool garden=motif is "Seed" or "Burns"&&ending;
        bool hardware=motif is "Die" or "Mould"||ending&&motif is "Convoy" or "Ore" or "Iron";
        if(!coins&&!letter&&!garden&&!hardware&&!(motif=="Rookery"&&!ending)){
            root.Hide();return root;
        }
        var crate=media.Model("westfallcrate");
        root.AddChild(crate);
        var bounds=Valley.Bounds(crate);
        crate.Scale=new(1.16f/bounds.Size.X,.72f/bounds.Size.Y,.78f/bounds.Size.Z);
        bounds=Valley.Bounds(crate);
        crate.Position=new(-bounds.GetCenter().X,-bounds.Position.Y,-bounds.GetCenter().Z);
        if(garden||motif=="Rookery"){
            Bar(.69f,.082f,.47f,"473326",0,.76f,0);
            foreach(int side in new[]{-1,1}){
                Bar(.75f,.13f,.03f,"97592f",0,.804f,side*.247f);
                Bar(.03f,.13f,.47f,"75452a",side*.36f,.804f,0);
            }
            if(motif=="Rookery"){
                for(int i=0;i<3;i++)
                    Piece(new SphereMesh{Radius=.092f,Height=.256f},i==0?"bdd7ce":"d7ebf6",
                        (i-1)*.209f,.899f,.04f*(i%2==0?1:-1)).RotationDegrees=new(47,25*i,8*i);
            }else for(int i=0;i<9;i++){
                float x=i%3*.19f-.19f,z=i/3*.125f-.127f;
                if(motif=="Burns"){
                    Piece(new SphereMesh{Radius=.034f,Height=.049f},"b47a40",x,.815f,z);
                    continue;
                }
                float top=.91f+.056f*Mathf.Sin(i*2);
                Disc(.007f,top-.8f,"739634",x,(top+.8f)/2,z);
                for(int j=0;j<3;j++){
                    var leaf=Piece(new SphereMesh{Radius=.029f,Height=.16f},j==0?"bad54b":"548f36",x,top,z);
                    leaf.RotationDegrees=new(0,i*47+j*120,54);
                    leaf.Position+=leaf.Basis.Y*.052f;
                    leaf.Scale=new(1,1,.28f);
                }
            }
            return root;
        }
        if(hardware){
            void Ring(float x,float z,float radius,string color){
                Piece(new TorusMesh{InnerRadius=radius-.021f,OuterRadius=radius+.021f},color,x,.755f,z);
            }
            if(motif=="Ore"){
                for(int i=0;i<5;i++)
                    Bar(.37f,.1f,.14f,i>=3?"b99980":"92796a",-.16f,.78f+.103f*(i/3),
                        (i%3-1)*.15f+i/3*.073f,3*i);
            }else if(motif is "Convoy" or "Iron"||motif=="Mould"&&!ending){
                Ring(-.17f,0,.22f,"66636c");
                Bar(.079f,.071f,.114f,"af8546",.055f,.77f,0);
                Bar(.016f,.004f,.048f,"231b1c",.055f,.807f,0);
                if(motif=="Convoy")return root;
            }
            for(int j=0;j<(motif=="Die"&&!ending?3:1);j++){
                float x=motif=="Die"?ending?0:.215f*(j-1):.268f;
                string brass=j%2==0?"d3a14e":"ad753a";
                Ring(x,-.154f,.068f,brass);
                Bar(.036f,.032f,.193f,brass,x,.756f,.01f);
                bool bent=motif=="Die"&&ending||motif=="Mould"&&!ending;
                Bar(.036f,.032f,.173f,brass,x+(bent?.043f:0),.756f,.168f,bent?34:0);
                for(int i=0;i<3;i++)
                    Bar(i==1?.055f:.086f,.028f,.022f,brass,x+.043f+(bent?.033f+i*.024f:0),
                        .756f,.124f+i*.04f,bent?34:0);
            }
            return root;
        }
        if(coins){
            for(int i=0;i<22;i++){
                var p=Vector2.Right.Rotated(i*2.4f)*(.04f+.011f*i);
                Disc(.051f,.012f,i%3==0?"f7cc72":"c8903a",p.X,.73f+.003f*(22-i),p.Y);
            }
            Piece(new SphereMesh{Radius=.159f,Height=.32f},"6b3726",.31f,.84f,-.14f);
            Disc(.052f,.098f,"41241a",.31f,1,-.14f);
            return root;
        }
        Bar(.69f,.012f,.56f,"e4c28c",0,.73f,0);
        bool chart=motif is "Seal" or "Well";
        if(chart){
            for(int i=0;i<35;i++){
                float x=.017f*i-.29f;
                Bar(.021f,.003f,.009f,"245c96",x,.74f,Mathf.Sin(i*.27f)*.12f);
                if(i%3==0)Bar(.028f,.003f,.009f,"963019",x,.74f,Mathf.Cos(i*.24f)*.14f);
            }
        }else for(int row=0;row<5;row++){
            Bar(.49f,.002f,.004f,"997744",0,.738f,-.17f+row*.088f);
            if(row==4&&motif=="Bargain")continue;
            for(int i=0;i<20+row;i++)
                Bar(.009f,.002f,.008f+.025f*Mathf.Abs(Mathf.Cos(row+i)),"4d3727",-.24f+i*.015f,.74f,-.19f+row*.088f,25+i%4*14);
        }
        if(motif=="Bargain")
            Piece(new CylinderMesh{Height=.45f,TopRadius=.012f,BottomRadius=.004f},"cfab5f",.43f,.74f,0).RotationDegrees=new(90,0,0);
        else Disc(.06f,.021f,"982a1e",.24f,.746f,.16f);
        return root;
    }
}
