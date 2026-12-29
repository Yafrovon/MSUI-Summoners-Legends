using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Healing as light in the body. No cross and no bar: the fight display reports the amount.
public partial class Valley
{
    // Seeds of green light climb round the ally from the feet, sink into the chest one after another and warm it.
    void TwoMendLight(Sculpt f,Casting c,int m,float at)
    {
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)+SZ*.2f;var chest=HcChest(c,m)+face*.41f;
        var warm=Brief(f.Light("Warmth",chest,2.71f,TwoLife,Surface.Corona,.67f),at+.07f,.571f,.31f);warm.Travel=SZ*.23f;
        for(int i=0;i<9;i++){
            int n=i;float go=at+.037f*i,a=i*2.4f,wide=.83f+.11f*(i%3);var seed=f.Hub("Mending seed",default);seed.StartAt=go;SpUntil(seed,go+.487f,0);
            seed.Animate=(p,t)=>{
                float u=Math.Clamp(t/.471f,0,1),q=a+u*(4.3f+.5f*(n%2)),near=1-Ease(u,.57f,1);var ring=(x*MathF.Cos(q)+face*MathF.Sin(q))*(wide*near);
                p.Node.Position=foot.Lerp(chest,Ease(u,0,.91f))+ring+SZ*(.31f*Crest(u));p.Node.Basis=new Basis(SZ,q)*new Basis(SX,.5f);p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(u,0,.17f)*(1-.7f*Ease(u,.83f,1)));};
            On(f.Ovoid("Mending kernel",default,SZ,.147f,.271f,i%3==0?TwoCream:TwoLife,Surface.Mint),seed);
            On(f.Light("Mending gleam",default,.79f,TwoLife,Surface.Corona,.61f),seed);
        }
    }
}
