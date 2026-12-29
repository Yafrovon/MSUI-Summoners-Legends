using Godot;
namespace ScrollsAndSlots;

public partial class Valley
{
    // One draw for ground plants, including seed heads and patches of wildflowers.
    // Sample in world space so paths stay bare even during low tracking shots.
    void LaneGrowth(int area,bool lane){
        var random=new Random(9103+area);
        float R()=>random.NextSingle();
        var st=new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        void Vertex(Vector3 v,Color color){
            st.SetNormal(Vector3.Up);
            st.SetColor(color);
            st.AddVertex(v);
        }
        if(area is 28 or 30 or 33 or 38)return;
        bool dry=area is 1 or 6 or 10 or 12 or 17 or 20 or 23 or 26;
        bool frost=area is 2 or 37;
        var deep=new Color(frost?"667579":dry?"765326":"395128");
        var lit=new Color(frost?"cad0aa":dry?"dfac52":"97af48");
        for(int i=0;i<(lane?3400:1050);i++){
            float x=(R()-.5f)*(lane?17:22),z=9-R()*(lane?39:21);
            float edge=Mathf.Abs(x-.32f*Mathf.Sin(z*.33f));
            if(lane?edge<1.62f+R()*1.59f:Math.Abs(x)<2.1f&&Math.Abs(z)<4)continue;
            if(!lane&&R()<(dry?.82f:frost?.88f:.34f))continue;
            float height=(.085f+R()*.197f)*(lane?1:.8f);
            float y=OnRoad(x,z).Y;
            Color top=deep.Lerp(lit,.21f+R()*.79f);
            for(int j=0;j<9;j++){
                float a=R()*Mathf.Tau;
                var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var root=new Vector3(x,y-.035f,z)+dir*(.23f*R());
                var w=new Vector3(-dir.Z,0,dir.X)*(.012f+R()*.024f);
                var tip=root+(Vector3.Up*(.52f+R()*.91f)+.52f*dir+Vector3.Right*.29f)*height;
                Vertex(root+w,deep);Vertex(root-w,deep);Vertex(tip,top);
                if(j==0&&i%4==0){
                    var dye=new Color(i%12==0?"baa5e4":i%8==0?"fbc75c":"fff1cc");
                    for(int k=0;k<5;k++){
                        var v=Vector3.Right.Rotated(Vector3.Up,k*1.257f)*.038f;
                        Vertex(tip,new("e89229"));Vertex(tip+v+Vector3.Up*.022f,dye);
                        Vertex(tip+v.Rotated(Vector3.Up,1.24f)+Vector3.Up*.017f,dye);
                    }
                }
            }
        }
        var mesh=st.Commit();
        AddChild(new MeshInstance3D{Mesh=mesh,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            MaterialOverride=new StandardMaterial3D{CullMode=BaseMaterial3D.CullModeEnum.Disabled,VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true}});
    }

    public void Carry(int id,string key,int socket=1){
        var body=Figures[id].GetChild<Node3D>(0);
        if(body.FindChild("Attachment_"+socket,true,false) is not Node3D anchor||anchor.GetChildCount()>0)return;
        var piece=media.Model(key+"-"+socket,War.School.Light,true);
        anchor.AddChild(piece);
        if(socket==1)weapons[id]=piece;
    }
}
