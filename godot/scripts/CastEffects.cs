using Arpg.Client.Vfx;
using Godot;
using War;
using static Arpg.Client.Vfx.VfxBuild;
namespace ScrollsAndSlots;

public partial class Valley
{
    // All paths are relative to the recipient. h is the combat log's contact
    // time. Scaling the choreography with d preserves timing at any speed.
    void Cast(Fighter f,int slot,VfxNode fx,VfxPalette p,Vector3 origin,float h,float d,int index,float scale)
    {
        var from=origin+Up*(LaunchHeight(f)/scale);
        var at=Up*.95f;
        if(index==0||VfxQuality.High)
            Flash(fx,p,at,h-.06f*d,.29f*d,slot==2?5:2.6f);
        if(NativeBoss(f)){
            EncounterSpell(f,slot,fx,p,from,h,d,index);
            return;
        }
        if(f.Alternate(slot)){
            BranchCast(slot==1?f.Second:f.Signature,fx,p,from,h,d);
            return;
        }
        if(slot==2&&f.Variant is {} variant){
            WildSignature(fx,p,variant,from,h,d,index);
            return;
        }
        if(Support(f,slot)){
            Bless(f,slot,fx,p,from,h,d);
            return;
        }
        if(slot==0){
            switch(f.Style){
                case 0: Cut(fx,p,h-.09f*d,d*.18f,-.87f);
                    Slash(fx,p,1.35f,173,h-.16f*d,d*.38f,tilt:.82f,yaw:2.7f);
                    Disc(fx,4,p,1.1f,h,.44f*d,pattern:2);break;
                case 9: Slash(fx,p,1.6f,265,h-.22f*d,d*.51f,tilt:-.32f,reverse:true);break;
                case 22: Cut(fx,p,h-.085f*d,.18f*d,.49f);break;
                case 4: case 3: case 12:
                    for(int i=-1;i<=1;i++)
                        Cut(fx,p,h+(.035f*i-.08f)*d,.15f*d,f.Style==4?i*.48f:-.93f,i*.27f,.92f);
                    break;
                case 11: case 19: Stone(fx,p,h,d,4,.61f);break;
                case 10: Lightning(fx,p,from,at,.105f,h-.15f*d,d*.27f,3,2);break;
                case 6: case 17:
                    for(int i=0;i<(f.Style==6?3:2);i++){
                        float sign=i%2==0?1:-1,arc=1.4f-i*.44f;
                        Flight(fx,p,t=>from.Lerp(at,t)+Arch(t)*(f.Style==6?Up*arc:Orbit(t*6,sign*.64f)),d*(.07f+i*.05f),h-d*(.07f+i*.05f),.48f);
                    }
                    Shockwave(fx,p,1.05f,h,.39f*d);break;
                case 13: Flight(fx,p,t=>from.Lerp(at,t)+Up*Mathf.Sin(t*Mathf.Tau)*.6f,0,h,.72f);
                    Star(fx,p,at,h,.31f*d,.83f);break;
                case 2: Flight(fx,p,t=>from.Lerp(at,t)+Up*Arch(t)*.9f,0,h,.74f);
                    Gather(fx,p,at,.13f*d,h,4,1.25f,.83f);Shell(fx,p,at,.73f,h,.32f*d);break;
                case 1: Flight(fx,p,t=>from.Lerp(at,t),h*.22f,h*.78f,.94f,true);
                    for(int i=0;i<3;i++){
                        float a=i*2.0944f;
                        Trail(fx,p,t=>from.Lerp(at,t)+Orbit(a+t*8,.24f*Arch(t),.23f*MathF.Cos(a+t*8)),h*.22f,h*.78f,.077f);
                    }
                    break;
                case 16: Fireball(fx,p,from,at,h,1);break;
                default:
                    if(f.Family.Role is "Hunter" or "Guard")Cut(fx,p,h-.1f*d,.18f*d,-.53f);
                    else Flight(fx,p,t=>from.Lerp(at,t)+Up*.7f*Arch(t),0,h,.65f);
                    break;
            }
            Glow(fx,p,at,1.54f,h,.28f*d);
            Scatter(fx,p,at,h,d,16);
            return;
        }
        if(slot==1){
            switch(f.Skill(1)){
                case "Pounce":
                    Trail(fx,p,t=>origin.Lerp(Vector3.Zero,t)+Up*(.27f+Arch(t)*1.64f),0,h,.3f);
                    Cut(fx,p,h-.09f*d,.19f*d,f.Style==22?-1.36f:.33f);
                    Shockwave(fx,p,1.5f,h,.45f*d);
                    break;
                case "Dig": Stone(fx,p,h,d,6,.83f);break;
                case "Gust": Vortex(fx,p,h,d,3,false);break;
                case "Nova" when f.Style==16:
                    for(int i=-1;i<=1;i++){
                        float side=i*.53f;
                        Trail(fx,p,t=>from.Lerp(at,t)+Orbit(side*3,Mathf.Abs(side)*t,side*t),.08f*d,h-.08f*d,.42f,.63f);
                    }
                    Shockwave(fx,p,1.79f,h,d*.4f);
                    break;
                case "Nova":
                    Disc(fx,4,p,1.53f,0,.89f*d,2.5f,1,spin:1.4f);
                    for(int i=0;i<7;i++){
                        float a=i*Mathf.Tau/7;
                        var shard=Instance(Cone,SolidMaterial(1,p.Mid,p.Light,1.82f),Orbit(a,.76f),new(.21f,1.63f,.21f));
                        shard.Rotation=new(0,-a,-.42f);
                        fx.Add(shard,h-.07f*d,.49f*d,animate:(part,t)=>{
                            float k=MathF.Pow(Arch(t),.54f);
                            shard.Scale=part.BaseScale*k;
                            shard.Position=Orbit(a,.97f*k,.65f*k);
                        });
                    }
                    break;
                default:
                    Disc(fx,4,p,1.23f,.08f*d,.87f*d,2,4,spin:-1.8f);
                    for(int i=0;i<4;i++){
                        float a=i*Mathf.Pi/2;
                        Trail(fx,p,t=>Orbit(a+4*t,1.26f*(1-t*t),t*1.9f),.12f*d,h,.18f,.8f);
                    }
                    Shell(fx,p,at,.87f,h,.4f*d);
                    break;
            }
            Scatter(fx,p,at,h,d,19);
            return;
        }
        switch(f.Kind){
            case 0:
                if(index==0)Axe(p,fx.Position+origin*scale,fx.Position+Up*(scale-1),h);
                Fracture(fx,p,h,d);break;
            case 1: Storm(fx,p,h,d);break;
            case 2: Eclipse(fx,p,h,d);break;
            case 3: case 4:
                Hunt(f,fx,p,origin,h,d,scale);break;
            case 12:
                for(int i=-1;i<=1;i++){
                    float lane=i*.38f;
                    Trail(fx,p,t=>origin*(1-t)+new Vector3(lane,.33f+Arch(t)*(1.65f+lane),lane),0,h,.18f);
                    Cut(fx,p,h+(.084f*i-.055f)*d,.21f*d,-1.08f,i*.33f,1.28f);
                }
                Slash(fx,p,1.69f,214,h,.31f*d,2.65f,.27f,1.19f,-.43f,true);
                break;
            case 9: Vortex(fx,p,h,d,5,true);break;
            case 10: Fan(fx,p,from,h,d);break;
            case 11: Cage(fx,p,h,d,false);break;
            case 16:
                Disc(fx,4,p,1.45f,0,d*.82f,pattern:3,spin:.97f);
                for(int i=-1;i<=1;i++){
                    float x=i*.85f;
                    Fireball(fx,p,new Vector3(x-3.4f,6.6f+2*x,-1),new(x,.21f,0),h+x*.12f*d,i==0?1.35f:.68f);
                }
                Fracture(fx,p,h,d);break;
            case 19: Stone(fx,p,h,d,9,1.27f);
                for(int i=0;i<3;i++){
                    var end=Orbit(i*2.1f,.74f,.34f);
                    var chunk=Instance(Basalt(),SolidMaterial(0,new Color("675241"),p.Mid,.71f),end,Vector3.One*(.59f+i*.18f));
                    fx.Add(chunk,i*.065f*d,h,animate:(_,t)=>{chunk.Position=end+Up*(1-t*t)*5;chunk.Rotation=new(t*4,2*t,.6f);});
                }
                break;
            case 22:
                for(int i=-1;i<=1;i+=2){
                    float side=i;
                    Flight(fx,p,t=>from.Lerp(at,t)+Arch(t)*new Vector3(0,.71f+1.19f*side,.75f*side),0,h,.94f,true);
                    Cut(fx,p,h+(.05f*i-.12f)*d,.23f*d,i*.73f,0,1.94f);
                }
                Cut(fx,p,h+.12f*d,.15f*d,.04f);
                break;
            case 5: CollapseMine(fx,p,h,d);break;
            case 7: FaultRidge(fx,p,h,d);break;
            case 8: VenomWeb(fx,p,h,d);break;
            case 14: Shackles(fx,p,h,d);break;
            case 15: FoldNight(fx,p,h,d);break;
            case 18: Moonstring(fx,p,from,h,d);break;
            case 20: Harvest(fx,p,from,h,d);break;
            case 21: Stampede(fx,p,origin,h,d);break;
            case 23: Brand(fx,p,h,d);break;
            default:throw new InvalidDataException($"Missing signature for {f.Kind}");
        }
        Scatter(fx,p,at,h,d,29);
    }
}
