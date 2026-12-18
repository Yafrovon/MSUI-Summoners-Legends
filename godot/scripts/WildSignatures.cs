using Arpg.Client.Vfx;
using Godot;
using War;
using static Arpg.Client.Vfx.VfxBuild;
namespace ScrollsAndSlots;

public partial class Valley
{
    // Authored pairs in orders.txt. All shapes use recipient-local space.
    // The first phase converges at the combat contact. The second releases.
    void WildSignature(VfxNode fx,VfxPalette p,Book.Order recipe,Vector3 from,float h,float d,int index){
        bool detail=index==0||VfxQuality.High;
        Vector3 Plane(float a,float radius)=>new(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,0);
        void Spike(Vector3 origin,Vector3 end,float radius,float delay,float time){
            var delta=end-origin;
            var piece=Instance(Cone,SolidMaterial(1,p.Cool,p.Light,1.35f),origin,new(radius,delta.Length(),radius));
            piece.Quaternion=new Quaternion(Up,delta.Normalized());
            fx.Add(piece,delay,time,animate:(part,t)=>{
                float k=MathF.Sqrt(Arch(t));
                piece.Scale=part.BaseScale*Math.Max(.001f,k);piece.Position=origin+delta*(.5f*k);
            });
        }
        switch(recipe.Opening){
            case "Fang":
                for(int j=-1;j<=1;j+=2){
                    float s=j;
                    Trail(fx,p,t=>Up+Plane((t-.5f)*2.93f+(s>0?0:Mathf.Pi),1.76f-.65f*t),0,h,.23f,.82f);
                    for(int k=-2;k<=2;k++){
                        float angle=(s>0?0:Mathf.Pi)+.47f*k;
                        Spike(Up+Plane(angle,1.47f),Up+Plane(angle,.38f),.19f,h-.24f*d,.39f*d);
                    }
                }
                break;
            case "Spear":
                for(int i=-1;i<=1;i++){
                    float lane=i,delay=(i+1)*.084f*d;
                    Flight(fx,p,t=>from.Lerp(Up,t)+new Vector3(0,.72f+lane*1.48f,lane*1.87f)*Arch(t),delay,h-delay,.92f,true);
                }
                break;
            case "Wing":
                for(int j=-1;j<=1;j+=2)for(int i=0;i<4;i++){
                    float s=j,y=3.68f-.55f*i;
                    Vector3 Wing(float t)=>new(s*(1-t*t)*(1.29f+.97f*Arch(t)),y*(1-t)+t+.6f*Arch(t),.51f-t);
                    Trail(fx,p,Wing,i*.044f*d,h-i*.044f*d,.21f,.66f,1.2f,.64f);
                }
                break;
            case "Hammer":{
                var maul=Instance(Basalt(),SolidMaterial(0,new("5e4c45"),p.Light,.44f),Up*4,new(2.66f,1.48f,1.37f));
                fx.Add(maul,.08f*d,h,animate:(part,t)=>{
                    maul.Position=Up*(4.15f-3.61f*t*t);
                    maul.Rotation=new(t*3.1f,.27f,t*.68f-.51f);
                    maul.Scale=part.BaseScale*Mathf.Clamp(7*(1-t),.01f,1);
                });
                for(int i=-1;i<=1;i++){
                    float x=i*.86f;
                    Trail(fx,p,t=>Up*(4.45f-3.53f*t*t)+Vector3.Right*x,.07f*d,h,.13f);
                }
                break;}
            case "Lance":
                for(int j=-1;j<=1;j+=2){
                    var pivot=Up*2.65f+Vector3.Right*(1.21f*j);
                    Lightning(fx,p,from,pivot,.087f,.03f*d,h*.82f,2,1);
                    Flight(fx,p,t=>pivot.Lerp(Up,t*t),.18f*d,h-.18f*d,.97f,true);
                    Lightning(fx,p,pivot,Up,.138f,.32f*d,h*.66f,3,2);
                }
                break;
            case "Star":
                for(int i=0;i<5;i++){
                    float a=i*Mathf.Tau/5;
                    Trail(fx,p,t=>Orbit(a,1.53f).Lerp(Orbit(a+Mathf.Tau*.4f,1.53f),t)+Up*(3.4f-1.81f*t),.03f*i*d,h-.03f*i*d,.117f,1.7f);
                    Flight(fx,p,t=>Orbit(a,(1-t*t)*1.53f,3.4f-2.51f*t*t),.23f*d,h-.23f*d,.52f);
                }
                break;
            case "Echo":
                for(int i=-1;i<=1;i+=2){
                    float s=i;
                    var ghost=Instance(Ball,SolidMaterial(0,p.Cool,p.Mid,.82f),from,new(.37f,.91f,.37f));
                    Vector3 Ghost(float t)=>Up+new Vector3(3.15f*s*(1-2*t),.8f*Arch(t),s*Mathf.Sin(t*Mathf.Tau));
                    fx.Add(ghost,.12f*d,h+.14f*d,animate:(part,t)=>{
                        ghost.Position=Ghost(t);ghost.Scale=part.BaseScale*MathF.Sqrt(Arch(t));
                    });
                    for(int k=-1;k<=1;k++){
                        var high=Up*(k*.35f);
                        Trail(fx,p,t=>Ghost(t)+high,.12f*d,h+.14f*d,.13f);
                    }
                }
                break;
            case "Rift":
                for(int j=-1;j<=1;j+=2){
                    float s=j;
                    Vector3 Edge(float t)=>new(s*1.08f*Arch(t),3.35f*t,-.58f);
                    Trail(fx,p,Edge,.04f*d,h,.19f,2);
                    Lightning(fx,p,Edge(.45f),Up,.09f,h*.51f,h*.54f,2,1);
                }
                var slit=Instance(Ball,SolidMaterial(0,new("150c21"),new("7014a5"),.44f),Up*1.65f+Vector3.Forward*.58f,new(1,1.67f,.24f));
                fx.Add(slit,0,h+.11f*d,animate:(part,t)=>slit.Scale=part.BaseScale*new Vector3(MathF.Pow(Arch(t),3),1,1));
                break;
            case "Root":
                for(int i=0;i<6;i++){
                    float a=i*Mathf.Tau/6;
                    Vector3 Root(float t)=>Orbit(a+.45f*Mathf.Sin(t*6),2.34f*(1-t),.1f+1.32f*t*t);
                    Trail(fx,p,Root,i*.026f*d,h-i*.026f*d,.15f,1.67f);
                    Spike(Root(.48f),Root(.48f)+Orbit(a+.65f,.68f,1.36f),.16f,.19f*d,.5f*d);
                }
                break;
            case "Orbit":
                for(int i=0;i<4;i++){
                    float a=i*Mathf.Pi*.5f;
                    Flight(fx,p,t=>Orbit(a+6.51f*t,1.94f*(1-t*t),1+t*(1-t)*5.3f),.035f*d,h-.035f*d,.77f,true);
                }
                break;
            case "Coil":
                for(int i=0;i<2;i++){
                    float a=i*Mathf.Pi;
                    Flight(fx,p,t=>Orbit(a+9.1f*t,1.63f*(1-t*t),3.12f-2.21f*t),0,h,.86f);
                }
                break;
            case "Rune":
                for(int j=-1;j<=1;j+=2){
                    float s=j;
                    Trail(fx,p,t=>Up*1.51f+Plane(t*Mathf.Tau,1.51f).Rotated(Vector3.Right,s*.83f),0,h,.112f,2f);
                    for(int k=0;k<3;k++)Star(fx,p,Up*1.51f+Plane(k*Mathf.Tau/3,1.51f).Rotated(Vector3.Right,s*.83f),.17f*d,.39f*d,.43f);
                }
                Disc(fx,4,p,1.58f,0,h+.19f*d,2,0,spin:1.42f);break;
            case "Thorn":
                for(int i=0;i<6;i++){
                    float a=i*Mathf.Tau/6;
                    var root=Orbit(a,1.41f);
                    Spike(root,Orbit(a+.58f,.6f,2.49f),.31f,.04f*i*d,.7f*d);
                    Trail(fx,p,t=>root.Lerp(Orbit(a+.58f,.6f,2.49f),t)+Orbit(a,.41f*Arch(t)),i*.04f*d,.34f*d,.108f);
                }
                break;
            case "Rain":
                for(int i=-2;i<=2;i++){
                    float x=i,delay=(i+2)*.063f*d;
                    Flight(fx,p,t=>new Vector3(-2.21f+x,4.53f,x*.7f).Lerp(new(x*.48f,.42f,0),t*t),delay,h-delay,.63f,true);
                }
                break;
            case "Spiral":
                Gather(fx,p,Up*1.75f,0,h,7,2,-1.72f);
                Trail(fx,p,t=>Orbit(t*14,1.48f-.61f*t,t*2.66f),0,h,.35f,.71f);break;
            case "Surge":
                for(int i=-2;i<=2;i++){
                    float x=.58f*i;
                    Trail(fx,p,t=>new(x,.1f+(2.39f-.83f*Mathf.Abs(x))*Arch(t),2.51f*t-1.8f),.03f*d,h,.29f,.89f,1.24f);
                }
                break;
            default:throw new InvalidDataException(recipe.Opening);
        }
        float life=d*.38f;
        switch(recipe.Finish){
            case "Quake":Fracture(fx,p,h,d);break;
            case "Tide":
                for(int i=0;i<3;i++)Shockwave(fx,p,1.92f-i*.33f,h+i*d*.067f,d*.26f,2.44f,.16f,.12f+i*.56f);
                break;
            case "Shard":Stone(fx,p,h,d,7,.96f);break;
            case "Talons":
                for(int i=-1;i<=1;i++)Cut(fx,p,h+(i+1)*.048f*d,life*.66f,-1.02f+i*.17f,i*.44f,1.74f);
                break;
            case "Rain":
                for(int i=0;i<8;i++){
                    float a=i*.897f;
                    var top=Orbit(a,1.76f,2.74f);
                    Trail(fx,p,t=>top-Up*(2.64f*t*t),h+.034f*d*(i%4),life*.72f,.098f);
                    Star(fx,p,top,h,.23f*d,.37f);
                }
                break;
            case "Vortex":case "Geyser":
                bool jet=recipe.Finish=="Geyser";
                for(int i=-1;i<=1;i+=2){
                    float s=i;
                    Trail(fx,p,t=>jet?new Vector3(s*t*t*1.71f,t*3.39f,0):Orbit(s*7*t,1.89f*t,t*2.63f),h,life,.32f,.74f);
                }
                if(jet)Pillar(fx,p,.54f,2.86f,h,life);
                break;
            case "Petals":
                for(int i=0;i<8;i++){
                    float a=i*Mathf.Tau/8;
                    Trail(fx,p,t=>Orbit(a+.32f*Arch(t),1.89f*Arch(t),.34f+1.43f*t),h,life,.22f,1.22f);
                }
                break;
            case "Crown":
                for(int i=0;i<5;i++){
                    float a=i*Mathf.Tau/5;
                    Spike(Orbit(a,1.03f,.94f),Orbit(a,1.72f,2.56f),.3f,h,life);
                }
                Shockwave(fx,p,1.82f,h,life,height:1.34f);break;
            case "Void":
                var hole=Instance(Ball,SolidMaterial(0,new("090213"),p.Cool,.08f),Up,Vector3.One);
                fx.Add(hole,h,life,animate:(_,t)=>hole.Scale=Vector3.One*MathF.Sqrt(Arch(t)));
                Trail(fx,p,t=>Up+Plane(t*Mathf.Tau,1.25f),h,life,.19f,1.33f);break;
            case "Spark":
                for(int i=0;i<4;i++)Lightning(fx,p,Up,Orbit(i*1.57f,1.69f,2.59f),.108f,h,life*.83f,3,1);
                break;
            case "Chains":
                for(int i=0;i<4;i++){
                    float a=i*1.57f+.41f;
                    Trail(fx,p,t=>Orbit(a,1.94f*(1-t),.07f+t),h,life,.099f,1.88f);
                    Spike(Orbit(a,.87f,.77f),Up*1.51f,.21f,h,life);
                }
                break;
            case "Shell":Shell(fx,p,Up,1.43f,h,life);break;
            case "Scars":Cut(fx,p,h,life,.69f);Cut(fx,p,h+.05f*d,.31f*d,-.69f);break;
            case "Burst":
                for(int i=0;i<12;i++){
                    float a=i*Mathf.Pi/6;
                    Trail(fx,p,t=>Orbit(a,2.16f*t,.24f+.92f*Arch(t)),h,life,.093f);
                }
                break;
            case "Sweep":Slash(fx,p,2.11f,264,h,life,2.6f,.32f,.69f,-.21f);break;
            default:throw new InvalidDataException(recipe.Finish);
        }
        Scatter(fx,p,Up,h,d,detail?24:10);
    }
}
