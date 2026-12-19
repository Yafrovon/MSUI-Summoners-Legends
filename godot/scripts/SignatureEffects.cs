using Godot;
using War;
using Arpg.Client.Vfx;
using static Arpg.Client.Vfx.VfxBuild;

namespace ScrollsAndSlots;

public partial class Valley
{
    void BossCast(Fighter boss,VfxNode fx,VfxPalette pal,float contact){
        bool fire=boss.Model==11121;
        var at=Vector3.Up*.82f;
        Disc(fx,4,pal,1.45f,0,contact+.2f,pattern:fire?2:1,spin:fire?1:-3);
        var dark=SolidMaterial(0,new Color(fire?"4f1a11":"1d0c2e"),pal.Mid,.54f);
        var hot=SolidMaterial(1,pal.Light,pal.Hot,2.2f);
        if(fire){
            // Slag and gold bands descend together. The head stops on contact.
            void Drop(Mesh mesh,Material mat,Vector3 offset,Vector3 size){
                var part=Instance(mesh,mat,offset,size);
                fx.Add(part,0,contact+.09f,animate:(p,t)=>{
                    float k=Math.Min(1,t*(contact+.09f)/contact);
                    p.Node.Position=offset+Vector3.Up*(1-k*k)*5;
                });
            }
            Drop(Rod,dark,Vector3.Up*1.55f,new(.135f,2.45f,.135f));
            for(int i=0;i<6;i++)Drop(Rod,hot,Vector3.Up*(1.12f+.3f*i),new(.16f,.06f,.16f));
            Drop(Box,dark,Vector3.Up*.54f,new(1.9f,.94f,.89f));
            Drop(Ball,hot,new(0,.55f,.42f),new(.28f,.28f,.14f));
            for(int i=-1;i<=1;i++)Drop(Cone,hot,new(i*.6f,1.18f,0),new(.2f,.55f,.2f));
            foreach(float x in new[]{-.8f,-.36f,.36f,.8f})Drop(Box,hot,new(x,.54f,0),new(.11f,1.03f,1));
            Pillar(fx,pal,1,3.4f,contact,.46f);
            Shockwave(fx,pal,2.32f,contact,.48f);
        }else{
            // Arugal's mark is drawn over each victim. Two glowing eyes
            // close first, then the paired fangs rake down through the seal.
            var brow=Up*1.53f+Vector3.Back*.47f;
            var blood=VfxPalette.For("Blood");
            for(int s=-1;s<=1;s+=2){
                float side=s;
                var eye=brow+Vector3.Right*.35f*side;
                var start=eye+new Vector3(.59f*side,.72f,-.11f);
                Trail(fx,pal,t=>start.Lerp(eye,t)+Up*Arch(t)*.41f,0,contact*.71f,.13f,.8f);
                Trail(fx,blood,t=>eye+new Vector3(side*(.35f-.56f*t),.18f-.26f*t,0),contact*.42f,contact*.51f,.22f,1);
                Glow(fx,blood,eye,.83f,contact*.54f,.47f*contact);
                for(int j=0;j<3;j++){
                    float x=.36f+j*.21f;
                    Trail(fx,pal,t=>new Vector3(side*(x-.31f*t),2.28f-2.12f*t,.42f+.35f*Arch(t)),
                        contact*(.83f-.042f*j),contact*.51f,.15f,.65f);
                }
            }
            Shockwave(fx,pal,1.34f,contact,.47f*contact);
        }
        Glow(fx,pal,at,fire?2.6f:1.33f,contact,contact*.41f);
    }
    static void Cage(VfxNode fx,VfxPalette p,float h,float d,bool chains){
        var mat=SolidMaterial(1,p.Mid,p.Hot,1.22f);
        Disc(fx,4,p,1.84f,0,d*.91f,pattern:0,spin:-1.7f);
        for(int i=0;i<6;i++){
            float angle=i*Mathf.Tau/6;
            Vector3 Path(float t)=>Orbit(angle+.63f*t,1.83f-1.63f*t,.09f+1.08f*t+.61f*Arch(t));
            Trail(fx,p,Path,.1f*d,h-.1f*d,.15f,.9f);
            if(chains){
                for(int j=0;j<8;j++){
                    float u=j/8f;
                    var link=Instance(Link,mat,Path(u),new(.205f,.1f,.112f));
                    link.Rotation=new(j%2*1.39f,-angle,-.36f);
                    fx.Add(link,h*u,h*(1-u)+.21f*d,animate:(part,t)=>{
                        link.Position=Path(u+.15f*t);
                        link.Scale=part.BaseScale*Math.Min(1,Math.Min(6*t,6*(1-t)));
                    });
                }
            }else{
                var rib=Instance(ArcMesh(.84f,1,2.64f,false),mat,Orbit(angle,.27f,1.18f),Vector3.One);
                rib.Rotation=new(0,-angle,Mathf.Pi/2);
                fx.Add(rib,h*.42f,.65f*d,animate:(part,t)=>rib.Scale=part.BaseScale*Arch(t));
            }
        }
        Shockwave(fx,p,1.96f,h,.33f*d);
    }
    void EncounterSpell(Fighter f,int slot,VfxNode fx,VfxPalette p,Vector3 from,float h,float d,int index){
        switch(f.Model,slot){
            case (2353,0): Flight(fx,p,t=>from.Lerp(Up,t)+Up*Arch(t),0,h,1.15f);
                Gather(fx,p,Up,h*.45f,h*.73f,5,1.36f,-.85f);break;
            case (2353,1): Cage(fx,p,h,d,true);break;
            case (3222,0): Cut(fx,p,h-.12f*d,.24f*d,-.37f);
                Trail(fx,p,t=>from.Lerp(Up,t),0,h,.15f);break;
            case (3222,1): Vortex(fx,p,h,d,3,false);Shell(fx,p,Up,1.14f,h,.34f*d);break;
            case (3222,2):
                Disc(fx,4,p,1.56f,0,d*.95f,pattern:4,spin:2.6f);
                for(int i=0;i<3;i++){
                    float a=i*2.0944f;
                    Flight(fx,p,t=>Orbit(a+t*5,1-t,1+t)+from*t*t,h*.29f,h,.67f);
                }
                break;
            case (12110,0): Stone(fx,p,h,d,4,.88f);break;
            case (12110,1): Stone(fx,p,h,d,7,1.03f);Pillar(fx,p,.67f,3,h,.34f*d);break;
            case (12110,2): Cage(fx,p,h,d,true);Fracture(fx,p,h,d);break;
            case (11121,0): Fireball(fx,p,from,Up,h,1.37f);break;
            case (11121,1):
                Trail(fx,p,t=>from.Lerp(Up*.18f,t)+Up*Arch(t)*.61f,0,h,.42f);
                Fracture(fx,p,h,d);break;
            default:
                if(f.Model==2353)Trail(fx,p,t=>from.Lerp(Up*1.62f,t)+Up*Arch(t)*.66f,0,h*.61f,.126f);
                else{
                    Fracture(fx,p,h,d);
                    if(index!=0)break;
                }
                BossCast(f,fx,p,h);break;
        }
        Scatter(fx,p,Up,h,d,23);
    }
    void Axe(VfxPalette pal,Vector3 start,Vector3 end,float contact)
    {
        var flight=new VfxNode{Position=start+Vector3.Up};AddChild(flight);flight.Hold(castLead);
        var core=SolidMaterial(0,new Color("272846"),pal.Mid,.45f);
        var rim=SolidMaterial(1,pal.Light,pal.Hot,1.5f);
        var weapon=new Node3D();
        flight.AddChild(weapon);
        {
            weapon.AddChild(Instance(Rod,core,new(0,-.83f,0),new(.07f,2.14f,.07f)));
            for(int i=0;i<6;i++)weapon.AddChild(Instance(Rod,rim,new(0,-.35f-i*.28f,0),new(.1f,.045f,.1f)));
            weapon.AddChild(Instance(Ball,rim,Vector3.Zero,Vector3.One*.24f));
            foreach(int side in new[]{1,-1}){
                weapon.AddChild(Instance(Box,core,new(.39f*side,0,0),new(.72f,.28f,.24f)));
                foreach(var (r,w,mat) in new[]{(.73f,.28f,core),(.99f,.06f,rim)}){
                    var blade=Instance(ArcMesh(r,r+w,1.63f,false),mat,Vector3.Zero,Vector3.One);
                    blade.Basis=new Basis(Vector3.Back,-side*Mathf.Pi/2)*new Basis(Vector3.Right,Mathf.Pi/2);
                    weapon.AddChild(blade);
                }
            }
            Glow(flight,pal,Vector3.Zero,1.2f,0,contact);
        }
        var trail=new VfxNode{Position=start};AddChild(trail);trail.Hold(castLead);
        foreach(int sign in new[]{-1,1})
            Trail(trail,pal,t=>(end-start)*t*t+Up*(1.1f+Mathf.Sin(Mathf.Pi*t)*1.2f)
                +Vector3.Right.Rotated(Vector3.Back,t*Mathf.Tau)*(.86f*sign),0,contact,.24f,.34f);
        Particles(flight,pal,new Burst{Amount=55,Explosiveness=.1f,Size=.13f,Lifetime=.34f,VelocityMax=1,VelocityMin=.1f},Vector3.Zero,0,contact);
        var light=new OmniLight3D{LightColor=pal.Mid,LightEnergy=3.2f,OmniRange=3.4f};
        flight.AddChild(light);
        flight.Update=(node,dt)=>{
            float t=Math.Clamp(node.Age/contact,0,1);
            weapon.Visible=t<1&&node.Age>=0;
            light.LightEnergy=node.Age<0?0:3.2f*(1-Math.Clamp((node.Age-contact)*4,0,1));
            node.Position=start.Lerp(end,t*t)+Vector3.Up*(1.1f+Mathf.Sin(Mathf.Pi*t)*1.2f);
            weapon.Rotation=new(0,.45f,t*Mathf.Tau);
            weapon.Scale=Vector3.One*Math.Max(.01f,Math.Min(1,4*t)*(1-t*t*t*.75f));
        };
    }
}
