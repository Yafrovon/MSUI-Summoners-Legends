using Arpg.Client.Vfx;
using Godot;
using War;
using static Arpg.Client.Vfx.VfxBuild;
namespace ScrollsAndSlots;

public partial class Valley
{
    static void Fireball(VfxNode fx,VfxPalette p,Vector3 from,Vector3 at,float h,float size){
        Vector3 Path(float t)=>from.Lerp(at,t*t)+Up*Arch(t)*.79f;
        Flight(fx,p,Path,0,h,size);
        var ember=Instance(Ball,SolidMaterial(0,new Color("271526"),p.Light,2.75f),from,Vector3.One*.3f*size);
        fx.Add(ember,0,h,animate:(part,t)=>{
            ember.Position=Path(t);ember.Rotation=new(7*t,t*3,0);
            ember.Scale=part.BaseScale*(.23f+.77f*t);
        });
        for(int j=0;j<3;j++){
            float a=j*2.0944f;
            Trail(fx,p,t=>Path(t)+new Vector3(0,Mathf.Cos(a+t*10),Mathf.Sin(a+t*10))*.31f*size*Arch(t),0,h,.17f*size);
        }
        Glow(fx,p,at,1.85f*size,h,h*.45f);
    }
    static void Fracture(VfxNode fx,VfxPalette p,float h,float d){
        Disc(fx,4,p,2.16f,h-.1f*d,.53f*d,3.2f,pattern:2);
        Shockwave(fx,p,2.24f,h,.37f*d);
        for(int i=0;i<7;i++){
            float phi=i*2.4f,reach=1.62f+i%3*.35f;
            Trail(fx,p,t=>Orbit(phi+.065f*Mathf.Sin(t*22),reach*t,.1f),h,.16f*d,.19f,1.4f);
            Trail(fx,p,t=>Orbit(phi,.65f+t,.12f+Arch(t)*reach*.91f),h,.31f*d,.1f,.4f);
        }
        Scatter(fx,p,Up*.22f,h,d,29,true);
    }
    static void Storm(VfxNode fx,VfxPalette p,float h,float d){
        Disc(fx,4,p,1.66f,0,d*.92f,pattern:1,spin:1.18f);
        for(int i=0;i<4;i++){
            float a=i*Mathf.Pi/2;
            var high=Orbit(a,1.59f,3.47f);
            var strike=Orbit(a,.45f,.14f);
            float time=h+d*(i-.9f)*.048f;
            Trail(fx,p,t=>Orbit(a-2.3f*(1-t),1.59f*t,2.32f+1.15f*t),.04f*d,.31f*d,.16f);
            Glow(fx,p,high,1.47f,.29f*d,time-.25f*d);
            Lightning(fx,p,high+Up*2.3f,high,.1f,d*.3f,time-d*.26f,2,1);
            Lightning(fx,p,high,strike,.179f,time,.18f*d,3.75f,3);
            Lightning(fx,p,strike,Orbit(a,1.8f,.1f),.08f,time+.06f*d,.21f*d,3,2);
            Star(fx,p,strike,time,.15f*d,.79f);
        }
        Shockwave(fx,p,1.89f,h,.31f*d);
    }
    static void Eclipse(VfxNode fx,VfxPalette p,float h,float d){
        var moon=Up*2.28f;
        var night=Instance(new SphereMesh{Radius=1,Height=2,RadialSegments=40,Rings=20},
            SolidMaterial(1,new Color("100926"),p.Mid,2.1f),moon,Vector3.One*.97f);
        fx.Add(night,0,h,animate:(part,t)=>night.Scale=part.BaseScale*Math.Min(1,Math.Min(t*3,(1-t)*6)));
        Disc(fx,4,p,1.86f,.08f*d,.87f*d,2,pattern:4,spin:2.6f);
        for(int i=0;i<5;i++){
            float a=i*1.25664f;
            Vector3 Halo(float t){
                float k=a+4.8f*t;
                return moon+new Vector3(MathF.Cos(k),MathF.Sin(k),-.4f*MathF.Sin(k))*(1+1.1f*(1-t)*(1-t));
            }
            Trail(fx,i==0?VfxPalette.For("Holy"):p,Halo,0,h*.9f,.25f,.58f);
            Trail(fx,p,t=>Halo(1).Lerp(Up*.3f,t)+Orbit(a+4*t,Arch(t)*.62f),h*.78f,h*.39f,.17f,.65f);
        }
        Shell(fx,p,Up,1.48f,h,.34f*d);
        Cut(fx,p,h,.26f*d,-.38f,0,1.91f);
    }
    static void Fan(VfxNode fx,VfxPalette p,Vector3 from,float h,float d){
        // Scimitar silhouettes flare in the caster's plane then home on the target.
        var tangent=from.Cross(Up).Normalized();
        var metal=SolidMaterial(1,p.Mid,p.Light,1.66f);
        var blade=ArcMesh(.48f,.63f,2.07f,false);
        for(int i=-2;i<=2;i++){
            float angle=i*.66f;
            var offset=Up*(MathF.Cos(angle)*2.25f)+tangent*(MathF.Sin(angle)*2.38f);
            Vector3 Path(float t)=>from.Lerp(Up,t*t)+offset*Arch(t);
            float length=h+d*i*.031f;
            Trail(fx,p,Path,0,length,.21f,.53f);
            var knife=Instance(blade,metal,from,Vector3.One);
            fx.Add(knife,0,length,animate:(_,t)=>{
                knife.Position=Path(t);
                knife.Rotation=new(Mathf.Pi*.5f,angle,t*9);
                knife.Scale=Vector3.One*(.25f+Arch(t));
            });
            Cut(fx,p,length-.06f*d,.14f*d,angle*.58f,angle*.45f,1.06f);
        }
    }
    static void Vortex(VfxNode fx,VfxPalette p,float h,float d,int count,bool blades){
        for(int i=0;i<count;i++){
            float a=i*Mathf.Tau/count;
            Trail(fx,p,t=>Orbit(a+11*t,.35f+1.12f*Arch(t),.11f+t*(blades?2.45f:3.52f)),.15f*d,.58f*d,blades?.24f:.19f,.38f);
            if(blades)Slash(fx,p,1.69f,280,h+(.064f*i-.19f)*d,.31f*d,2.36f,.18f,.37f+i*.35f,.33f*MathF.Cos(a),yaw:a);
        }
        Disc(fx,4,p,1.78f,h*.55f,.59f*d,pattern:4,spin:-4);
    }
    void Hunt(Fighter f,VfxNode fx,VfxPalette p,Vector3 origin,float h,float d,float scale){
        var side=origin.Cross(Up).Normalized();
        var original=Figures[f.Id].GetChild<Node3D>(0);
        foreach(int s in new[]{-1,1}){
            var spirit=media.Model(f.Model.ToString());
            spirit.Scale=original.Scale*(.92f/scale);
            spirit.Rotation=original.Rotation;
            var mat=SolidMaterial(1,p.Mid,p.Light,1.47f);
            foreach(var m in spirit.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
                m.MaterialOverride=mat;m.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
            }
            Vector3 Path(float t)=>origin*(1-t)+side*(s*(f.Kind==4?1.52f:.72f)*Arch(t))+Up*(f.Kind==4?.39f:.79f)*Arch(t);
            float length=h+s*.061f*d;
            fx.Add(spirit,0,length,mat,(a,t)=>{
                spirit.Position=Path(t);spirit.Scale=a.BaseScale*(.1f+.9f*Arch(t));
            });
            var player=spirit.FindChildren("*","AnimationPlayer",true,false).OfType<AnimationPlayer>().FirstOrDefault();
            if(player!=null&&player.HasAnimation("Run"))player.Play("Run",0,1.15f/d);
            Trail(fx,p,t=>Path(t)+Up*.53f,0,length,.32f);
        }
        for(int i=-1;i<=1;i++)
            Cut(fx,p,h+i*.085f*d,.18f*d,f.Kind==3?i*2.09f:i*.61f,i*.34f,1.59f);
        if(f.Kind==4)Slash(fx,p,1.74f,243,h,.32f*d,3,.37f,1,-1.15f);
    }
    static void Bless(Fighter f,int slot,VfxNode fx,VfxPalette p,Vector3 from,float h,float d){
        if(slot==1&&f.Skill(slot)!="Mend"){
            if(f.Skill(slot)=="Howl"){
                for(int j=0;j<3;j++)Shockwave(fx,p,1.32f,.16f*d*j,.52f*d,height:.22f+.56f*j);
                Gather(fx,p,Up*1.75f,0,h,4,1.35f,-1.7f);
            }else if(f.Skill(slot)=="Guard"){
                Shell(fx,p,Up,1.25f,.14f*d,.83f*d,1.56f);
                Disc(fx,4,p,1.33f,0,d,pattern:0);
            }else for(int i=-1;i<=1;i++){
                float x=i*.52f;
                Vector3 Path(float t)=>new(x,.14f+2.35f*t-.41f*Math.Abs(x),.51f);
                Flight(fx,p,Path,.09f*d,h,.61f,true);
                Star(fx,p,Path(1),h,.32f*d,.53f);
            }
            return;
        }
        if(slot==1){
            Ripples(fx,p,h,d,false);
            Flight(fx,p,t=>from.Lerp(Up,t)+Up*Arch(t)*(f.Style==13?1.92f:.87f),0,h,.49f);
            Star(fx,p,Up*1.61f,h,.38f*d,.83f);return;
        }
        if(f.Kind==6){Ripples(fx,p,h,d,true);return;}
        if(f.Kind==13){
            Disc(fx,4,p,1.56f,0,d,2.16f,3,spin:.87f);
            for(int i=-1;i<=1;i++){
                var start=new Vector3(i*1.58f,3.15f-.68f*Math.Abs(i),0);
                Vector3 Path(float t)=>start.Lerp(Up,t*t)+new Vector3(-start.X*.23f,.46f,1.32f)*Arch(t);
                Star(fx,p,start,.02f*d,.32f*d,.91f);
                Flight(fx,p,Path,.19f*d,h-.19f*d,.95f);
                float a=i*2.0944f;
                Trail(fx,p,t=>Orbit(a+5*t,.47f+t,.11f+2.42f*t),h,.28f*d,.15f);
            }
            Star(fx,p,Up*1.34f,h,.35f*d,1.63f);
        }else{
            for(int j=0;j<2;j++){
                float a=j*Mathf.Pi;
                Vector3 Path(float t)=>Orbit(a+t*9.8f,1.38f-.49f*t,.11f+2.78f*t);
                Trail(fx,p,Path,.02f*d,.74f*d,.41f,.47f);
                for(int k=0;k<4;k++)Star(fx,p,Path(.23f*k),(.05f+.17f*k)*d,.19f*d,.45f);
            }
            Shockwave(fx,p,1.64f,h,.32f*d);
        }
        Shell(fx,p,Up,1.23f,h,.43f*d,1.1f);
        Scatter(fx,p,Up*.37f,h,d,22);
    }
}
