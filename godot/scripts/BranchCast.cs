using Arpg.Client.Vfx;
using Godot;
using War;
using static Arpg.Client.Vfx.VfxBuild;
namespace ScrollsAndSlots;

public partial class Valley
{
    void BranchCast(Technique move,VfxNode fx,VfxPalette p,Vector3 from,float h,float d){
        var at=Up*.95f;
        switch(move){
            case Technique.Bash:
                Flight(fx,p,t=>from.Lerp(at,t*t),.04f*d,h-.04f*d,1.12f,true);
                Shell(fx,p,at,1.05f,h-.19f*d,.4f*d);
                Stone(fx,p,h,d,5,.53f);
                break;
            case Technique.Mark:
                Disc(fx,4,p,1.38f,0,.8f*d,2,3,spin:-1.4f);
                Gather(fx,p,at,0,h,6,1.9f,-.6f);
                for(int i=-1;i<=1;i+=2)Cut(fx,p,h-.09f*d,.21f*d,i*.78f);
                break;
            case Technique.Rip:
                Cut(fx,p,h-.13f*d,.2f*d,-.57f,.26f);
                Cut(fx,p,h+.03f*d,.22f*d,-.89f,-.22f);
                break;
            case Technique.Drain:
                Gather(fx,p,at,0,h,3,1.6f,.86f);
                for(int j=0;j<3;j++){
                    float a=j*Mathf.Tau/3;
                    Flight(fx,p,t=>at.Lerp(from,t)+Orbit(a+t*7,.67f*Arch(t),.52f*Arch(t)),h,.37f*d,.55f);
                }
                break;
            case Technique.Volley:
                for(int i=-1;i<=1;i++)for(int j=0;j<2;j++){
                    float side=i,delay=.13f*d*j;
                    Flight(fx,p,t=>from.Lerp(at,t)+new Vector3(side*1.52f,1.13f,side*.59f)*Arch(t),delay,h,.48f,true);
                }
                break;
            case Technique.Plague:
                Shell(fx,p,Up*1.4f,.94f,.06f*d,h);
                VenomWeb(fx,p,h,d);
                break;
            case Technique.Strip:
                Shell(fx,p,at,1.11f,.03f*d,h);
                Cut(fx,p,h-.1f*d,.21f*d,1.15f);
                Slash(fx,p,1.47f,241,h,.32f*d,tilt:-.39f,reverse:true);
                break;
            case Technique.Shield:
            case Technique.Haven:
                Disc(fx,4,p,1.37f,0,d,2.3f,1,spin:.94f);
                Shell(fx,p,at,1.4f,.09f*d,.85f*d);
                if(move==Technique.Haven){
                    Shell(fx,p,at,1.72f,h,.38f*d);
                    Ripples(fx,p,h,d,true);
                }
                break;
            case Technique.Roar:
            case Technique.Purify:
                bool down=move==Technique.Purify;
                if(down)Star(fx,p,Up*2.34f,0,h,1.18f);
                for(int j=0;j<3;j++)Shockwave(fx,p,1.5f,j*.15f*d,.49f*d,height:.22f+(down?2-j:j)*.76f);
                Gather(fx,p,at,0,h,5,1.42f,down?1.3f:-1.3f);
                break;
            case Technique.Pulse:
                for(int j=-1;j<=1;j+=2){
                    float phase=j;
                    Flight(fx,p,t=>from.Lerp(at,t)+Orbit(7*t,phase*.61f*Arch(t),Arch(t)),0,h,.65f);
                }
                Shockwave(fx,p,1.6f,h,.36f*d);
                break;
            case Technique.Execute:
                Flight(fx,p,t=>Up*(4.6f-4.48f*t*t),0,h,1.37f,true);
                Cut(fx,p,h-.13f*d,.19f*d,-1.54f,.44f,2.29f);
                Star(fx,p,at,h,.36f*d,1.59f);
                Fracture(fx,p,h,d);
                break;
            case Technique.Ambush:
                for(int i=-1;i<=1;i+=2){
                    float sign=i;
                    Flight(fx,p,t=>from.Lerp(at,t)+Vector3.Right*sign*2.9f*Arch(t),.05f*d*(i+1),h,.74f);
                    Cut(fx,p,h+.07f*d*i,.19f*d,sign*.62f,.2f*sign,1.77f);
                }
                break;
            case Technique.DrainLife:Harvest(fx,p,from,h,d);break;
            case Technique.Snare:VenomWeb(fx,p,h,d);Vortex(fx,p,h,d,3,false);break;
            case Technique.Prison:Shackles(fx,p,h,d);Star(fx,p,Up*1.78f,h,.31f*d,1.3f);break;
            case Technique.Meteor:
                Fireball(fx,p,new Vector3(2.77f,5,0),at,h,1.44f);
                Stone(fx,p,h,d,8,.78f);
                break;
            case Technique.Bastion:
                FaultRidge(fx,p,h,d);
                Shell(fx,p,at,1.77f,h-.08f*d,.48f*d);
                break;
            case Technique.Revive:
            case Technique.Renew:
                Ripples(fx,p,h,d,true);
                for(int i=0;i<3;i++){
                    float angle=i*Mathf.Tau/3;
                    Trail(fx,p,t=>Orbit(angle+t*5.6f,.32f+Arch(t),t*2.77f),0,h,.27f);
                }
                if(move==Technique.Revive)Star(fx,p,Up*2.66f,h-.15f*d,.55f*d,1.62f);
                break;
            default:throw new InvalidDataException(move.ToString());
        }
        Scatter(fx,p,at,h,d,move.IsSecond()?14:24);
    }
}
