using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    float ForestCall(Casting c)=>F81HcSquirrels(c,true);
    void ForestRally(Sculpt f,Casting c,int m,Vector3 cam,Vector3 perch,float t,float depart)
    {
        var p=perch+SZ*.438f;
        var swirl=Brief(f.Light("Leaf eddy",p,2.827f,BudGreen,Surface.Corona,.969f),depart-.172f,.448f,.261f);
        swirl.Sparks=(SapGold,19,1.872f,.467f);
        for(int j=0;j<7;j++){
            var dir=SX.Rotated(SZ,j*2.399f);
            var leaf=Brief(f.Ovoid("Lift",p,dir,.221f,.521f,j%2==0?SapGold:BudGreen,Surface.Folio),depart-.161f+.019f*j,.458f,.093f);
            leaf.Path.AddRange([p,p+dir*.893f+SZ*.15f,p+dir.Rotated(SZ,1.77f)*.96f+SZ*.641f,p+dir.Rotated(SZ,2.871f)*.836f+SZ*1.214f]);
            leaf.PathAt.AddRange([0,.122f,.288f,.421f]);leaf.SwingDegrees=233;leaf.FadeOut=.22f;
        }
    }

    float BracketClub(Casting c)
    {
        c.Beats(.539f,.737f,1.16f,2.169f);
        int m=c.Marks[0];
        var aim=HcWorld(m,.591f);
        var dir=K9Dir(c);var axis=Camera.GlobalTransform.Basis.X;
        var arm=GraniteGrip(c,3.58f,(t,h)=>{
            var tip=aim+axis*(.5f-Ease(t,.816f,1.144f))*2.92f;
            return (h+dir*1.277f+axis*1.483f+Vector3.Up*1.289f).Lerp(tip,Ease(t,.613f,.906f))
                .Lerp(h+dir*.31f,Ease(t,1.063f,1.277f));
        });
        arm.Tone=null;arm.Lasts(1.439f);
        Brief(arm.Light("Growth",default,2.211f,BudGreen,Surface.Spark,.95f),.044f,.713f,.169f)
            .Sparks=(SapGold,17,1.18f,.674f);
        var shaft=arm.Hub("Club",default);
        shaft.Sizes.AddRange([(0,.001f),(.103f,.026f),(.528f,1),(1.013f,1),(1.243f,.012f)]);
        for(int j=0;j<6;j++){
            var a=SZ*(j*.527f)+SX*(.119f*Mathf.Sin(j*1.78f));
            var b=SZ*((j+1)*.527f)+SX*(.119f*Mathf.Sin((j+1)*1.78f));
            var bark=On(arm.Limb("Wood",a-SZ*.081f,b+SZ*.107f,.557f+.051f*j,j%2==0?CorkBrown:Strata,Surface.Bark),shaft);
            bark.Segments=8;
            On(arm.Limb("Sap",a-SY*.322f,b-SY*.379f,.107f,SapGold,Surface.Mint),shaft);
            if(j>=2){
                var shelf=b+SX*(.34f+.031f*j);
                On(arm.Ovoid("Fungus",shelf,SZ,.771f,.189f,new Color("e0712c"),Surface.Carving),shaft);
                On(arm.Ovoid("Pore",shelf-SZ*.073f,SZ,.726f,.111f,Sunstone,Surface.Ivory),shaft);
            }
        }
        On(arm.Ovoid("Burl",SZ*3.129f,SZ,1.338f,1.29f,CorkBrown,Surface.Bark),shaft);
        On(arm.Ovoid("End grain",SZ*3.674f,SZ,.899f,.232f,SapGold,Surface.Carving),shaft);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.169f);
        var p=HcChest(c,m);var cam=HcCam(c);var x=HcAcross(cam);var root=HcFoot(c,m);
        Rift(f,root,2.757f,.706f,2.111f,BudGreen);
        var loop=f.Hub("Root trap",root);
        loop.Path.AddRange([root-SZ*.836f,root-SZ*.836f,root+SZ*.236f,root+SZ*.369f,root+SZ*.361f,root-SZ*.868f]);
        loop.PathAt.AddRange([0,.861f,.998f,1.079f,1.454f,1.843f]);
        loop.Sizes.AddRange([(0,1),(.989f,1),(1.117f,.632f)]);
        for(int j=0;j<15;j++){
            Vector3 Knot(float u)=>root+x.Rotated(SZ,u*Mathf.Tau/15)*1.25f+SZ*(.124f*Mathf.Cos(2*u));
            On(f.Limb("Root",Knot(j),Knot(j+1.071f),.311f,j%2==0?CorkBrown:Strata,Surface.Bark),loop);
        }
        Brief(f.Light("Timber",p,3.612f,SapGold,Surface.Starburst,.978f),.964f,.278f,.073f)
            .Sparks=(BudGreen,22,2.668f,.394f);
        for(int j=0;j<13;j++){
            var debris=HcLob(p,(p+x*(.547f+.173f*j)+cam*Mathf.Cos(2.4f*j)) with{Z=-.267f},.381f+.233f*(j%5));
            var hub=HcRide(f,"Split",debris,.993f,.997f,.413f+.04f*(j%7));
            HcSpin(hub,cam,j+8);
            On(f.Limb("Bark",p-SZ*.34f,p+SZ*.278f,.161f,j%3==0?SapGold:CorkBrown,Surface.Bark,kind:Shape.Cone),hub);
        }
        if(!HeartwoodResisted){
            var stun=CreateTween();stun.TweenInterval(c.Clock.Real(1.063f));stun.TweenCallback(Callable.From(()=>Reel(m,false)));
        }
        return .737f;
    }

    // A folded leaf pivots about its petiole. Both sides need to read
    // during the swing, even when briefly backlit.
    static void BoughLeaf(Sculpt f,Piece branch,Vector3 stem,Vector3 span,Color tint,float start)
    {
        var leaf=On(f.Hub("Fold",stem),branch);
        var cross=SZ.Cross(span).Normalized();
        Vector3 Rib(float t,float s){
            float arc=MathF.Sin(t*MathF.PI);
            return span*t+cross*(s*.482f*arc*(1+.106f*MathF.Cos(12*MathF.PI*t)))
                +SZ*(arc*(.382f-.219f*Math.Abs(s))-.307f*t*t);
        }
        using var mesh=new SurfaceTool();
        mesh.Begin(Mesh.PrimitiveType.Triangles);
        void Add(float t,float s){mesh.SetUV(new(t,.5f+.5f*s));mesh.AddVertex(Rib(t,s));}
        for(int j=0;j<12;j++){
            float a=j/12f,b=(j+1)/12f;
            for(int k=-1;k<=0;k++){
                Add(a,k);Add(b,k);Add(b,k+1);Add(a,k);Add(b,k+1);Add(a,k+1);
                Add(b,k+1);Add(b,k);Add(a,k);Add(a,k+1);Add(b,k+1);Add(a,k);
            }
        }
        mesh.GenerateNormals();
        var face=On(f.Add("Leaf",Shape.Rect,stem,1,1,tint,Surface.Folio),leaf);
        face.Loft=mesh.Commit();face.Blend=Blend.Solid;
        for(int j=0;j<5;j++)
            On(f.Limb("Vein",stem+Rib(j/5f,0),stem+Rib((j+1)/5f,0),.058f,new Color("c9db68"),Surface.Carving),leaf);
        leaf.Sizes.AddRange([(0,.001f),(start,.001f),(start+.234f,1),(1.386f,1),(1.677f,.012f)]);
        leaf.Hinge=cross;leaf.Turn.AddRange([(0,-69),(start,-69),(start+.241f,0),(1.38f,0),(1.67f,-76)]);
    }

    float UmbrellaBranch(Casting c)
    {
        c.Beats(.58f,.752f,1.294f,2.231f);
        int m=c.Marks[0];bool solo=m==c.Who.Id;
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.231f);
        var cam=HcCam(c);var x=HcAcross(cam);var q=HcFoot(c,m);var p=HcChest(c,m);
        var violet=new Color("c392ff");var dark=new Color("492346");
        float h=solo?3.43f:2.784f;
        var edge=q+x*(solo?2.02f:1.52f)-cam*.493f;
        var hand=W(c.Source-c.Centre)+SZ*1.071f;
        var sap=HcLob(hand,edge+SZ*.127f,.66f);
        HcWake(f,"Sap",sap,.025f,.232f,13,.774f,violet,dark);
        Rift(f,edge,2.253f,.157f,2.21f,violet);
        var bend=f.Hub("Fork",edge);
        bend.Path.AddRange([edge-SZ*(h+2.141f),edge-SZ*(h+2.141f),edge,edge,edge-SZ*(h+2.141f)]);
        bend.PathAt.AddRange([0,.236f,.641f,1.673f,2.01f]);
        bend.Hinge=cam;bend.Turn.AddRange([(0,39),(.635f,39),(1.048f,-2),(1.163f,0),(1.406f,0),(1.672f,39)]);
        Vector3 Twig(float u)=>edge+SZ*(h*(1-(1-u)*(1-u)))-x*(u*u*(solo?3.491f:2.924f));
        for(int i=0;i<11;i++){
            float t=i/11f;
            var a=Twig(t);var b=Twig(t+.097f);
            On(f.Limb("Branch",a,b,.556f-.389f*t,i%2==1?dark:CorkBrown,Surface.Bark),bend);
            On(f.Limb("Sap line",a+cam*.169f,b+cam*.169f,.101f,violet,Surface.Mint),bend);
            if(i<5)continue;
            foreach(int k in new[]{-1,1}){
                var span=cam*k*(.916f+.635f*Mathf.Sin(3*t))-x*(.37f+.583f*t)+SZ*(.238f*Mathf.Cos(2*i+k));
                var stem=b+span*.192f;
                On(f.Limb("Fork",b,stem,.142f,CorkBrown,Surface.Bark),bend);
                BoughLeaf(f,bend,stem,span,i%2==0?new Color("589833"):new Color("286637"),.493f+.023f*i);
                if(i%2==0)On(f.Ovoid("Blossom",stem,SZ,.246f,.271f,SapGold,Surface.Plasma),bend);
            }
        }
        var rim=p+cam*.973f+SZ*.256f;
        if(!solo){
            var link=HcLob(hand,rim,1.013f);
            HcWake(f,"Guard link",link,.722f,.328f,15,.618f,SapGold,dark);
        }
        float size=solo?4.415f:3.273f;
        var shell=Brief(f.Ovoid("Shield",p,SZ,size,size*.936f,violet,Surface.Mint,.483f),1.035f,1.126f,.081f);
        shell.Blend=Blend.Alpha;shell.FadeOut=.269f;
        if(HeartwoodAwake){
            var band=f.Add("Reinforcement",Shape.Torus,p,size,size,SapGold,Surface.Mint);
            band.Thickness=.058f;band.Segments=42;Brief(band,1.125f,.974f,.136f);
        }
        for(int j=0;j<9;j++){
            var from=Twig(.536f+.051f*j);
            var fall=HcLob(from,q+x*(1.72f*Mathf.Cos(j*2.41f))+cam*Mathf.Sin(j*2.4f)-SZ*.173f,.153f);
            var carrier=HcRide(f,"Flutter",fall,1.105f+.034f*j,1.121f+.034f*j,.654f+.021f*j);
            HcSpin(carrier,x,7.143f+j);
            On(f.Ovoid("Falling leaf",from,x,.189f,.479f,BudGreen,Surface.Folio),carrier);
        }
        return .752f;
    }
}
