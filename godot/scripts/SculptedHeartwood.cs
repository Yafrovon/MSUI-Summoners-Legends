using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public bool HeartwoodAwake,HeartwoodResisted;
    static readonly Color CorkBrown=new("623126"),SapGold=new("ffbf48"),BudGreen=new("b8db44");

    float AntlerRake(Casting c)
    {
        c.Beats(.36f,.572f,.933f,1.763f);
        int m=c.Marks[0];
        var dir=K9Dir(c);
        var chest=HcWorld(m,.55f);
        var grip=GraniteGrip(c,1.835f,(t,h)=>{
            float sweep=Ease(t,.682f,.893f);
            var snag=chest+Vector3.Up*(sweep-.45f)*2.131f+Camera.GlobalTransform.Basis.X*(sweep-.45f)*.789f;
            return (h+dir*.983f+Vector3.Up*.299f).Lerp(snag,Ease(t,.488f,.687f))
                .Lerp(h+dir*.159f,Ease(t,.859f,1.024f));
        });
        grip.Tone=null;grip.Lasts(1.17f);
        Brief(grip.Light("Budding",default,1.731f,SapGold,Surface.Spark,.946f),.016f,.604f,.164f)
            .Sparks=(BudGreen,15,1.113f,.493f);
        var fork=SZ*.656f;
        var stem=HcGrow(grip.Limb("Crown stem",default,fork,.433f,CorkBrown,Surface.Bark),.058f,.164f,1.023f,.037f);
        stem.Sizes.AddRange([(.775f,1),(.944f,.046f)]);
        for(int i=-1;i<2;i++){
            var bend=SX*i*.803f+SZ*(1.288f-.151f*i*i);
            var tip=SX*i*.631f+SZ*1.841f-SY*.286f;
            HcGrow(grip.Limb("Crook",fork-SZ*.078f,bend,.281f,CorkBrown,Surface.Bark),.179f,.153f,.857f,.052f);
            HcGrow(grip.Limb("Horn",bend,tip,.328f,SapGold,Surface.Ivory,kind:Shape.Cone),.249f,.145f,.847f,.042f);
            HcGrow(grip.Ovoid("Budding leaf",bend+SY*.068f,(bend-fork).Normalized(),.296f,.567f,BudGreen,Surface.Folio),.204f,.147f,.838f,.041f);
            HcGrow(grip.Limb("Sap seam",fork-SY*.138f,bend-SY*.13f,.119f,SapGold,Surface.Mint),.218f,.122f,.841f,.044f);
        }
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(1.763f);
        var cam=HcCam(c);var x=HcAcross(cam);var p=HcChest(c,m)+cam*.411f;
        for(int i=-1;i<2;i++){
            var b=p+x*i*.322f;
            Scored(f,"Peel",[b-SZ*.641f-x*.351f,b,b+SZ*.728f+x*.177f,b+SZ*.871f+x*.489f],
                .169f,SapGold,.733f,.131f,.294f);
        }
        Brief(f.Light("Snap",p,2.635f,SapGold,Surface.Starburst,.953f),.773f,.233f,.084f).Sparks=(SapGold,16,2.143f,.46f);
        for(int j=0;j<12;j++){
            var a=p+x*((j%3)-1)*.307f;
            var end=(p+x*(Mathf.Sin(2.4f*j)*1.317f)-cam*(.771f+.171f*(j%5))) with {Z=-.22f};
            var fall=HcLob(a,end,.717f+.329f*(j%4));
            bool leaf=j%2==0;
            var sprig=HcRide(f,"Torn shoot",fall,.801f,.819f,leaf?.849f:.57f);
            HcSpin(sprig,cam,8.951f+j*.61f);
            if(leaf)On(f.Ovoid("Leaf",a,x,.253f,.53f,BudGreen,Surface.Folio),sprig);
            else On(f.Limb("Bark shard",a-x*.319f,a+x*.319f,.145f,j%3==0?SapGold:CorkBrown,Surface.Bark,kind:Shape.Cone),sprig);
        }
        return .572f;
    }

    float YearWheel(Casting c)
    {
        c.Beats(.406f,.739f,1.255f,2.18f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.18f);
        var cam=HcCam(c);var x=HcAcross(cam);
        var foot=W(K9Open(c.Centre+c.Facing.Normalized()*2.41f,1.56f,c.Facing.Normalized())-c.Centre);
        var from=foot-x*2.91f;
        var start=W(c.Source-c.Centre)+SZ*.133f;
        Scored(f,"Sap trail",[start,start.Lerp(from,.493f)+x*.488f,from+SZ*.132f],.24f,SapGold,.017f,.136f,.4f);
        for(int j=0;j<6;j++){
            var p=from.Lerp(foot,j/5f);
            float t=.087f+j*.089f;
            var hollow=Brief(f.Floor("Sawdust bed",p+SZ*.083f,2.317f,CorkBrown,Surface.Veil,.963f),t,j==5?2.089f-t:.659f,.127f);
            hollow.Blend=Blend.Alpha;hollow.FadeOut=.214f;
            Brief(f.Floor("Cut",p+SZ*.105f,2.203f,SapGold,Surface.Fracture,.894f),t+.024f,j==5?2.135f-t:.618f,.106f);
            Brief(f.Light("Dust",p+SZ*.346f,1.536f,SapGold,Surface.Smoke,.562f),t+.117f,.493f)
                .Sparks=(SapGold,9,1.348f,.421f);
        }
        const float r=1.549f;
        var seat=foot+SZ*r;
        var low=from-SZ*1.96f;
        var wheel=f.Hub("Oak cross section",low);
        wheel.Path.AddRange([low,low,from+SZ*r,seat,seat+SZ*.108f,seat,seat,foot-SZ*2.075f]);
        wheel.PathAt.AddRange([0,.161f,.407f,.739f,.806f,.877f,1.421f,1.906f]);
        wheel.Animate=(piece,t)=>piece.Node.Basis=new Basis(cam,(piece.Node.Position-from).Dot(x)/r);
        Piece Mount(Piece a)=>On(a,wheel);
        Mount(f.Add("Bark",Shape.Cylinder,low,2*r,.58f,CorkBrown,Surface.Bark,Aim(cam))).Segments=36;
        var face=low+cam*.313f;
        Mount(f.Add("Cut face",Shape.Cylinder,face,2*r-.269f,.087f,new Color("d9904b"),Surface.Carving,Aim(cam))).Segments=36;
        for(int j=0;j<19;j++){
            var d=x.Rotated(cam,j*Mathf.Tau/19);
            Mount(f.Limb("Rough bark",low+d*1.467f-cam*.288f,low+d*1.467f+cam*.316f,.233f+(j%4)*.043f,CorkBrown,Surface.Bark)).Segments=6;
        }
        for(int j=0;j<5;j++){
            float rad=.241f+j*.25f;
            var at=face+cam*.071f+x*.054f*Mathf.Sin(j*1.966f);
            var groove=Mount(f.Add("Summer",Shape.Torus,at,2*rad,2*rad,CorkBrown,Surface.Bark,Aim(cam)));
            groove.Thickness=.064f/rad;groove.Segments=36;
            var glow=Mount(f.Add("Spring",Shape.Torus,at+cam*.073f,2*rad,2*rad,SapGold,Surface.Mint,Aim(cam)));
            glow.Thickness=.053f/rad;glow.Segments=36;
            Brief(glow,.703f+j*.059f,.674f,.085f);
        }
        Brief(f.Light("Heart",seat+cam*.458f,2.927f,SapGold,Surface.Spark,.972f),.73f,.777f,.182f);
        foreach(int m in c.Marks){
            var q=HcFoot(c,m);var p=HcChest(c,m);
            var branch=HcLob(seat+cam*.483f,q+SZ*.168f,.851f);
            HcWake(f,"Return",branch,.792f,.258f,14,.667f,SapGold,BudGreen);
            float size=m==c.Who.Id?3.854f:2.426f;
            var ring=f.Add("Years",Shape.Torus,q+SZ*.18f,size,size,SapGold,Surface.Mint);
            ring.Thickness=.081f;ring.Segments=36;
            Brief(ring,1.039f,.828f,.081f);
            if(!HeartwoodAwake)WardShell(f,c,m,SapGold,1.052f,1.854f);
            if(HeartwoodAwake){
                var shell=Brief(f.Ovoid("Shield",p,SZ,size,size*1.12f,BudGreen,Surface.Mint,.421f),1.135f,.953f,.123f);
                shell.Blend=Blend.Alpha;shell.FadeOut=.219f;
            }
        }
        Brief(f.Light("Amber dust",foot+SZ*.374f,3.317f,SapGold,Surface.Smoke,.657f),1.493f,.643f)
            .Sparks=(SapGold,23,1.787f,.432f);
        return .739f;
    }
}
