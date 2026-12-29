using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Glade Keeper. The body has two open palms, a mane of leaves and its own antlers.
// It carries no staff, so every cast starts at a palm, the mane or a hoof.
public partial class Valley
{
    static readonly Color TwoHorn=new("a8713a"),TwoHornTip=new("f3d9a0"),TwoBarkBrown=new("6a4123"),TwoBloom=new("ff5a3c"),
        TwoBirch=new("cfc9b2"),TwoBirchInk=new("2b3138"),TwoStraw=new("f2b53a"),TwoSprout=new("6fbf3f"),
        TwoWing=new("4a2f86"),TwoWingDark=new("231543"),TwoFel=new("8cf06a"),TwoSilk=new("dcd0ff"),TwoHusk=new("b5562c"),TwoEmberwood=new("4b2c31");

    // ── Spark. A seed sprouts a pair of antlers on its way. They clamp the shins into the turf.
    float TwoAntlerSnare(Casting c)
    {
        c.Beats(.352f,.468f,.934f,2.063f);
        var f=DrillFloor(c,2.063f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;
        var palm=TwoSocket(c,22);var face=HcCam(c);var x=SZ.Cross(face);
        var foot=HcFoot(c,m);var q=HcChest(c,m)+face*.41f;
        SocketLight(f,palm,.006f,.531f,TwoLime);
        for(int i=0;i<5;i++){
            int k=i;var sap=f.Ovoid("Sap",default,SZ,.16f,.31f,k%2==0?TwoLime:TwoSprout,Surface.Mint);
            sap.StartAt=.02f+.02f*k;SpUntil(sap,.337f+.017f*k,0);
            sap.Animate=(p,t)=>{
                float u=Ease(t,0,.31f);float a=k*1.257f+t*9;
                p.Node.Position=palm()+(x*MathF.Cos(a)+SZ*MathF.Sin(a))*(.82f*(1-u));
            };
        }
        var seed=f.Hub("Antler seed",default);
        seed.Animate=(p,t)=>{
            float u=Ease(t,.462f,.72f);
            var at=palm().Lerp(q,u)+SZ*(.72f*Crest(u));
            if(held)at=at.Lerp(foot+face*.51f+SZ*.27f,Ease(t,.727f,.857f))-SZ*(2.47f*Ease(t,1.627f,2.019f));
            else at=at.Lerp(foot+face*1.31f+SZ*.21f,Ease(t,.742f,1.021f))+SZ*(.69f*Crest((t-.742f)/.279f)-1.27f*Ease(t,1.489f,1.872f));
            p.Node.Position=at;
            float grow=Ease(t,.055f,.334f);
            p.Node.Basis=new Basis(face,held?0:5.1f*Ease(t,.742f,1.021f)).Scaled(Vector3.One*Math.Max(.001f,grow));
        };
        On(f.Ovoid("Shell",default,SZ,.49f,.63f,TwoBarkBrown,Surface.Bark),seed);
        // A split husk: five horn scales cup a kernel that shows only in the gaps between them.
        On(f.Ovoid("Kernel",face*.13f,SZ,.37f,.51f,TwoLime,Surface.Bark),seed);
        for(int j=0;j<5;j++){
            float a=j*1.257f+.3f;var way=x*MathF.Cos(a)+SZ*MathF.Sin(a);
            TwoPart(f,seed,"Shell",[way*.31f-face*.13f,way*.33f+face*.17f,way*.09f+face*.37f],way,'Y',.147f,TwoBarkBrown.Lightened(.05f*(j%3)),Surface.Bark);
        }
        for(int s=-1;s<=1;s+=2){
            int side=s;
            var joint=held?On(f.Hub("Antler",default),seed):f.Hub("Broken antler",default);
            var rest=foot+x*(1.47f*side)+face*.38f+SZ*.16f;
            joint.Animate=(p,t)=>{
                float sprout=Ease(t,.303f,.587f);float gape=held?Crest((t-.541f)/.262f):0;float clamp=held?Ease(t,.737f,.853f):0;
                float loose=held?0:Ease(t,.727f,1.087f);
                if(!held){
                    float u=Ease(t,.462f,.72f);
                    p.Node.Position=(palm().Lerp(q,u)+SZ*(.72f*Crest(u))).Lerp(rest,loose)+SZ*(.93f*Crest(loose)-1.46f*Ease(t,1.496f,1.883f));
                }
                p.Node.Basis=new Basis(face,-side*(.13f+.52f*gape-.47f*clamp+3.9f*loose)).Scaled(Vector3.One*Math.Max(.001f,sprout));
            };
            Vector3 V(float a,float b)=>x*side*a+SZ*b;
            TwoPart(f,joint,"Beam",[V(.12f,.14f),V(.51f,.41f),V(.81f,.97f),V(.63f,1.74f)],face,'V',.167f,TwoHorn,Surface.Ivory);
            TwoPart(f,joint,"Brow tine",[V(.45f,.37f),V(.94f,.42f),V(1.18f,.83f)],face,'F',.123f,TwoHornTip,Surface.Ivory);
            TwoPart(f,joint,"Trez tine",[V(.79f,.93f),V(1.21f,1.12f),V(1.31f,1.61f)],face,'F',.112f,TwoHornTip,Surface.Ivory);
            TwoPart(f,joint,"Inner tine",[V(.74f,1.29f),V(.38f,1.38f),V(.24f,1.71f)],face,'F',.092f,TwoHornTip,Surface.Ivory);
            if(!held)TwoGround(f,"two_ground_glade",0,rest,.91f,.79f,face,1.113f,1.971f,TwoLime,TwoGold,4);
        }
        for(int i=1;i<7;i++){
            float u=i/7f;
            var spot=HcChest(c,c.Who.Id).Lerp(q,u);
            var leaf=Brief(f.Ovoid("Dropped leaf",spot,x,.27f,.11f,i%2==0?TwoLeafGreen:TwoLime,Surface.Mint),.468f+.252f*u,.56f);
            leaf.FadeOut=0;Arc(leaf,spot+SZ*(.72f*Crest(u)),spot with{Z=-.24f},.21f,8);leaf.SwingDegrees=290;
        }
        FuryReaction(c,m,.72f,.034f);
        HcBurst(c,HcWorld(m),.72f,3.1f,8);
        Slivers(f,q,x,1.63f,held?7:13,TwoHorn,.727f,.12f);
        Brief(f.Light("Knock",q,2.71f,TwoCream,Surface.Starburst,.91f),.694f,.231f,.3f);
        if(held){
            TwoGround(f,"two_ground_glade",0,foot+face*.31f,1.51f,1.31f,face,.677f,2.053f,TwoLime,TwoGold,6);
        }else TwoGround(f,"two_ground_glade",0,foot+face*1.31f,.91f,.79f,face,1.113f,1.971f,TwoLime,TwoGold,4);
        foreach(var p in f.Pieces.Where(p=>p.Name is "Beam" or "Brow tine" or "Trez tine" or "Inner tine" or "Kernel" or "Shell").ToArray()){
            int part=p.Name=="Kernel"?1:p.Name=="Shell"?2:0;
            TwoLiving(p,"two_snare",p.Parent!,(q,t)=>{
                q.SetShaderParameter("part",part);
                q.SetShaderParameter("grown",t<.62f?Mathf.Lerp(.05f,1.5f,Ease(t,.307f,.593f)):9f);
                q.SetShaderParameter("grip",held?Ease(t,.727f,.857f):0);
                q.SetShaderParameter("spent",held?Ease(t,1.489f,1.853f):Ease(t,.727f,1.089f));
            });
        }
        TwoStrip(f);
        return .468f;
    }

    // ── Mend. A bud of two living leaves closes over each ally and lets one drop fall.
    float TwoBudMend(Casting c)
    {
        c.Beats(.571f,.803f,1.351f,2.621f);
        var f=DrillFloor(c,2.621f);var face=HcCam(c);var x=SZ.Cross(face);
        var hoof=HcFoot(c,c.Who.Id);
        SocketLight(f,TwoSocket(c,22),.004f,.297f,TwoGold);SocketLight(f,TwoSocket(c,21),.004f,.297f,TwoGold);
        int n=0;
        foreach(int m in c.Marks){
            float lag=.031f*n;var foot=HcFoot(c,m);float tall=Math.Max(2.5f,SpEyes(m)+1.02f);
            if(m!=c.Who.Id)DenTrail(f,hoof+SZ*.16f,foot+SZ*.16f,face*.47f,TwoLime,.041f+lag,.228f,.79f);
            for(int s=-1;s<=1;s+=2){
                int side=s;var root=foot+x*side*1.03f;
                TwoGround(f,"two_ground_glade",1,root,.89f,.89f,(x+face).Normalized(),.147f+lag,2.507f,TwoLime,TwoGold,4);
                var leaf=f.Hub("Bud leaf",root);leaf.StartAt=.219f+lag;
                float life(float t)=>t-leaf.StartAt;
                leaf.Path.AddRange([root-SZ*(tall+.32f),root-SZ*.12f,root-SZ*.12f,root-SZ*.3f,root-SZ*(tall+.51f)-x*side*.28f]);
                leaf.PathAt.AddRange([0,life(.641f+lag),life(1.413f),life(1.811f),life(2.427f)]);
                leaf.Hinge=face;
                leaf.Turn.AddRange([(0,side*-4),(life(.587f),side*-31),(life(.761f),side*-34),(life(.949f),side*17),(life(1.352f),side*15),(life(1.803f),side*-47),(life(2.402f),side*-9)]);
                var broad=(face*.87f+x*side*.51f).Normalized();
                TwoBlade(f,leaf,[root,root+x*side*.23f+SZ*tall*.33f,root+x*side*.11f+SZ*tall*.71f,root-x*side*.42f+SZ*tall],
                    broad,.71f,side>0?TwoLeafGreen:TwoSprout,TwoGold,3);
            }
            var top=foot+SZ*(tall+.07f);
            var drop=f.Hub("Falling drop",top);drop.StartAt=.933f;
            var chest=HcChest(c,m)+face*.32f;
            drop.Path.AddRange([top,top-SZ*.08f,chest]);drop.PathAt.AddRange([0,.041f,.117f]);
            drop.Sizes.AddRange([(0,.05f),(.037f,1)]);
            var bead=On(f.Ovoid("Nectar",top,SZ,.41f,.61f,TwoGold,Surface.Mint),drop);SpUntil(bead,1.061f,0);
            var gleam=On(f.Light("Nectar light",top,1.39f,TwoCream,Surface.Corona,.81f),drop);SpUntil(gleam,1.071f,.03f);
            Brief(f.Floor("Dew ring",foot+SZ*.13f,3.24f,TwoGold,Surface.Wave,.86f),1.043f,.571f,.21f);
            TwoMendLight(f,c,m,1.05f);
            n++;
        }
        foreach(var p in f.Pieces.Where(p=>p.Name is "Blade" or "Rib" or "Vein" or "Nectar").ToArray()){
            int part=p.Name=="Blade"?0:p.Name=="Nectar"?2:1;
            TwoLiving(p,"two_bud",p.Parent!,(q,t)=>{
                q.SetShaderParameter("part",part);
                q.SetShaderParameter("climb",part==1?.9f*Ease(t,.571f,.933f):-.2f+1.31f*Ease(t,.571f,.933f));
                q.SetShaderParameter("spent",Ease(t,1.061f,1.613f)+.51f*Ease(t,1.811f,2.401f));
            });
        }
        TwoStrip(f);
        return .803f;
    }

    // ── Forest Wind. The mane lends its leaves to a gust, and the gust brings them home.
    float TwoLentLeaves(Casting c)
    {
        c.Beats(.518f,.741f,1.309f,2.268f);
        var f=DrillFloor(c,2.268f);var face=HcCam(c);var x=SZ.Cross(face);
        var mane=HcChest(c,c.Who.Id)+SZ*.29f;
        SocketLight(f,TwoSocket(c,22),.003f,.418f,TwoCream);
        int n=0;Color[] hue=[TwoLeafGreen,TwoLime,TwoStraw,TwoSprout,new Color("d8722c")];
        foreach(int m in c.Marks){
            int row=n;var foot=HcFoot(c,m);float tall=SpEyes(m)+.94f;
            Vector3 Out(float u){
                // Lift off the shoulders, arch over, then two turns down around this ally alone.
                float w=Math.Clamp(u/.42f,0,1),v=Math.Clamp((u-.42f)/.58f,0,1);
                float a=1.1f+v*Mathf.Tau*1.72f;
                var coil=foot+(x*MathF.Cos(a)+face*MathF.Sin(a))*1.17f+SZ*(tall*(1-v)+.24f);
                var gate=foot+(x*MathF.Cos(1.1f)+face*MathF.Sin(1.1f))*1.17f+SZ*(tall+.24f);
                return u<.42f?mane.Lerp(gate,w)+SZ*(1.19f*Crest(w))-face*(.41f*Crest(w)):coil;
            }
            Vector3 Home(float u,Vector3 from)=>from.Lerp(mane,u)+SZ*(1.83f*Crest(u))+face*(.88f*Crest(u));
            for(int i=0;i<8;i++){
                float go=.049f+.034f*i+.011f*row,land=.899f+.021f*i;
                float back=1.383f+.041f*i;float half=.171f+.041f*(i%3);
                var leaf=f.Hub("Lent leaf",default);leaf.StartAt=go;SpUntil(leaf,back+.468f,0);
                float spin=2.7f+.61f*(i%4);int k=i;
                var ring=foot+SX.Rotated(SZ,k*.785f)*1.23f+SZ*.15f;
                leaf.Animate=(p,t)=>{
                    float now=t+go;
                    var pos=Out(Ease(now,go,land));
                    pos=pos.Lerp(ring+SZ*(.11f*MathF.Sin(9*now+k)),Ease(now,land-.09f,land+.09f));
                    if(now>back)pos=Home(Ease(now,back,back+.451f),ring);
                    p.Node.Position=pos;
                    p.Node.Basis=new Basis(face,now*spin*(k%2==0?1:-1))*new Basis(x,.71f*MathF.Sin(now*5+k));
                };
                var paint=hue[(i+row)%hue.Length];
                TwoPart(f,leaf,"Leaf",[-SZ*.44f,-SZ*.13f+x*.05f,SZ*.19f,SZ*.51f],face,'Y',half,paint,Surface.Mint);
                TwoPart(f,leaf,"Leaf rib",[-SZ*.61f+face*.05f,face*.06f,SZ*.41f+face*.05f],face,'V',.037f,TwoBarkBrown,Surface.Bark);
            }
            for(int i=0;i<13;i++){
                float a=i/13f,b=(i+1)/13f;
                Brief(f.Streak("Gust",Out(a),Out(b),.67f,i%2==0?TwoCream:TwoLime,.59f),.097f+.838f*a,.257f);
                if(i%2==0)Brief(f.Streak("Homeward",Home(a,foot+SZ*.41f),Home(b,foot+SZ*.41f),.53f,TwoCream,.49f),1.401f+.481f*a,.221f);
            }
            Brief(f.Floor("Lift",foot+SZ*.12f,3.17f,TwoLime,Surface.Accretion,.87f),.861f,.677f,.37f).SpinDegreesPerSecond=210;
            TwoMendLight(f,c,m,1.05f);
            n++;
        }
        Brief(f.Light("Mane settles",mane,2.31f,TwoLime,Surface.Corona,.73f),1.811f,.379f);
        int leafy=0;
        foreach(var p in f.Pieces.Where(p=>p.Name is "Leaf" or "Leaf rib").ToArray()){
            float seed=leafy++/2;bool rib=p.Name=="Leaf rib";
            TwoLiving(p,"two_lent",p.Parent!,(q,t)=>{
                q.SetShaderParameter("part",rib?1:0);q.SetShaderParameter("seed",seed);
                q.SetShaderParameter("breath",Ease(t,.049f,.361f)*(1-.71f*Ease(t,1.061f,1.313f))+.61f*Ease(t,1.383f,1.571f));
                q.SetShaderParameter("given",Ease(t,.957f,1.327f));
            });
        }
        TwoStrip(f);
        return .418f;
    }

    // ── Wild Sanctuary. Hawthorns burst up around the party and lace their thorns overhead.
    float TwoHawthornNave(Casting c)
    {
        c.Beats(.927f,1.281f,2.016f,3.142f);
        var f=DrillFloor(c,3.142f);var face=HcCam(c);var x=SZ.Cross(face);
        SocketLight(f,TwoSocket(c,22),.005f,.371f,TwoBloom);SocketLight(f,TwoSocket(c,21),.005f,.371f,TwoBloom);
        var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();
        float left=feet.Min(p=>p.Dot(x)),right=feet.Max(p=>p.Dot(x));
        float back=feet.Min(p=>p.Dot(face)),front=feet.Max(p=>p.Dot(face));
        float mid=(left+right)*.5f,wide=(right-left)*.5f+1.72f;
        // A pair at each end and three behind. The camera side stays open.
        (float u,float v,float h)[] seats=[(-1,.42f,3.02f),(-.93f,-.36f,3.44f),(-.43f,-1,3.71f),(.09f,-1.12f,3.93f),(.57f,-1,3.64f),(.96f,-.31f,3.38f),(1.02f,.47f,2.97f)];
        var root=HcFoot(c,c.Who.Id)+SZ*.15f;
        float depth=(front-back)*.5f+1.63f,centre=(front+back)*.5f;
        for(int i=0;i<seats.Length;i++){
            var (u,v,h)=seats[i];var p=x*(mid+wide*u*(u<0?1.31f:1.06f))+face*(centre+depth*v);
            float lean=Math.Abs(u)>.8f?4:19;
            float at=.253f+.047f*Math.Abs(i-3);
            DenTrail(f,root,p+SZ*.14f,face*.22f,TwoBloom,.031f+.012f*i,at-.031f,.83f);
            TwoGround(f,"two_ground_glade",2,p,1.19f,1.03f,x,at-.053f,3.037f,TwoBloom,TwoCream,5);
            var inward=(x*mid+face*centre-p).Normalized();var axis=SZ.Cross(inward).Normalized();
            var tree=f.Hub("Hawthorn",p);tree.StartAt=at;
            float L(float t)=>t-at;
            tree.Path.AddRange([p-SZ*(h+1.41f),p-SZ*.17f,p-SZ*.17f,p-SZ*(h+1.52f)]);
            tree.PathAt.AddRange([0,L(.931f+.017f*i),L(2.327f+.019f*i),L(2.957f)]);
            tree.Hinge=axis;
            tree.Turn.AddRange([(0,-3),(L(.929f),-13),(L(1.281f),-15),(L(1.589f),lean),(L(2.281f),lean-2),(L(2.603f),-5)]);
            TwoPart(f,tree,"Trunk",[p-SZ*.21f,p-inward*.16f+SZ*h*.31f,p+axis*.11f+SZ*h*.62f,p+inward*.31f+SZ*h*.91f],axis,'Q',.257f,TwoBarkBrown,Surface.Bark);
            TwoPart(f,tree,"Second stem",[p+axis*.19f-SZ*.18f,p+axis*.33f+SZ*h*.29f,p-axis*.05f+SZ*h*.59f],inward,'V',.149f,TwoLoam.Lightened(.09f),Surface.Bark);
            for(int b=-1;b<=1;b++){
                var a=p+SZ*h*(.66f+.09f*Math.Abs(b))+inward*.13f;
                var end=a+axis*b*1.03f+inward*(.79f-.13f*Math.Abs(b))+SZ*(.78f-.21f*Math.Abs(b));
                TwoPart(f,tree,"Bough",[a,a.Lerp(end,.51f)+SZ*.24f,end],inward,'V',.121f,TwoBarkBrown,Surface.Bark);
                TwoPart(f,tree,"Thorn",[a.Lerp(end,.42f)+SZ*.19f,a.Lerp(end,.51f)+SZ*.71f],axis,'F',.071f,TwoHornTip,Surface.Ivory);
                for(int j=0;j<6;j++){
                    // Narrow cut leaves that spring from both sides of the bough at uneven lengths.
                    var tip=a.Lerp(end,.31f+.139f*j)+SZ*(.17f-.03f*(j%3));int turn=j%2*2-1;
                    var way=(axis*(turn*.83f+.31f*b)+SZ*(.71f-.37f*(j%3))-inward*.23f+face*.19f*(j%3-1)).Normalized();
                    float len=.61f+.17f*(j%3);
                    TwoPart(f,tree,"Spray",[tip,tip+way*len*.47f+SZ*.09f,tip+way*len-SZ*.07f],(face+SZ*.61f+axis*.3f*turn).Normalized(),'Y',.129f+.029f*(j%3),j%3==0?TwoLeafGreen:j%3==1?TwoLeafGreen.Darkened(.27f):TwoSprout.Darkened(.19f),Surface.Bark);
                }
                // Blossoms open only when the crowns meet.
                var spot=end+SZ*.09f;
                var bloom=On(f.Hub("Blossom",spot),tree);bloom.StartAt=1.347f+.029f*Math.Abs(b)+.013f*i;
                bloom.Sizes.AddRange([(0,.04f),(.213f,1)]);
                for(int j=0;j<5;j++){
                    var r=x.Rotated(face,j*1.2566f);
                    On(f.Ovoid("Petal",spot+r*.19f,r,.25f,.39f,j%2==0?TwoBloom:new Color("ff8a4c"),Surface.Mint),bloom);
                }
                On(f.Ovoid("Heart",spot+face*.12f,face,.18f,.18f,TwoGold,Surface.Mint),bloom);
            }
        }
        var vault=x*mid+face*centre+SZ*3.61f;
        Brief(f.Light("Crowns meet",vault,5.27f,TwoGold,Surface.Corona,.61f),1.537f,.683f,.41f);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var above=vault.Lerp(chest+SZ*2.31f,.69f);
            for(int j=0;j<5;j++){
                var a=above+x.Rotated(SZ,j*1.257f)*.67f;var b=chest+x.Rotated(SZ,j*1.257f)*.36f;
                var petal=Brief(f.Ovoid("Falling petal",a,x,.21f,.34f,TwoBloom,Surface.Mint),1.289f+.023f*j,.311f-.023f*j);
                petal.FadeOut=0;Arc(petal,a,b,.18f,7);petal.SwingDegrees=310;
            }
            var shell=HcGrow(f.Ovoid("Invincible",HcFoot(c,m)+SZ*1.08f,SZ,2.38f,2.91f,TwoGold,Surface.Plasma,.29f),1.571f,.121f,2.891f,.171f);
            shell.UvScroll=new(.41f,-.37f);
            Brief(f.Floor("Sanctuary",HcFoot(c,m)+SZ*.12f,3.46f,TwoGold,Surface.Sundial,.79f),1.558f,1.291f,.27f);
            TwoMendLight(f,c,m,1.6f);
        }
        foreach(var p in f.Pieces.Where(p=>p.Name is "Trunk" or "Second stem" or "Bough" or "Thorn" or "Spray" or "Petal" or "Falling petal").ToArray()){
            int part=p.Name switch{"Spray"=>1,"Petal" or "Falling petal"=>2,"Thorn"=>3,_=>0};
            float seed=p.Name=="Second stem"?7:3;
            TwoLiving(p,"two_haw",p.Name=="Petal"?p.Parent!.Parent!:p.Parent??p,(q,t)=>{
                float climb=-.4f+5.3f*Ease(t,.871f,1.361f);
                q.SetShaderParameter("part",part);q.SetShaderParameter("seed",seed);
                q.SetShaderParameter("oath",t<2.1f?climb:Mathf.Lerp(4.9f,-.9f,Ease(t,2.187f,2.743f)));
                q.SetShaderParameter("lit",Ease(t,1.143f,1.449f)*(1-Ease(t,2.143f,2.459f)));
                q.SetShaderParameter("crown",Mathf.Lerp(6.3f,-.4f,Ease(t,2.283f,2.931f)));
            });
        }
        TwoStrip(f);
        return 1.281f;
    }

    // ── Bark Veil. One birch gives its bark. The sheet lifts the stains and tightens into a ward.
    float TwoBirchScroll(Casting c)
    {
        c.Beats(.823f,1.291f,1.931f,3.131f);
        var f=DrillFloor(c,3.131f);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0];bool dirty=!TwoStudy!.Off;
        var foot=HcFoot(c,m);var chest=HcChest(c,m);
        var root=foot-face*1.71f+x*1.33f;
        SocketLight(f,TwoSocket(c,22),.004f,.313f,TwoTide);
        DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.16f,root+SZ*.16f,-face*.31f,TwoTide,.027f,.221f);
        TwoGround(f,"two_ground_glade",3,root,1.61f,1.43f,x,.151f,3.021f,TwoTide,TwoCream,7);
        var tree=f.Hub("Birch",root);tree.StartAt=.232f;
        tree.Path.AddRange([root-SZ*4.73f,root-SZ*.14f,root-SZ*.14f,root-SZ*4.86f]);
        tree.PathAt.AddRange([0,.503f,2.307f,2.757f]);
        TwoPart(f,tree,"Bole",[root-SZ*.16f,root+x*.07f+SZ*1.22f,root-x*.05f+SZ*2.47f,root+x*.09f+SZ*3.62f],face,'J',.331f,TwoHornTip.Darkened(.24f),Surface.Bark);
        foreach(int s in new[]{-1,1}){
            var a=root+SZ*(2.71f+.31f*s);var b=a+x*s*1.09f+SZ*.71f;
            TwoPart(f,tree,"Limb",[a,a.Lerp(b,.5f)+SZ*.11f,b],face,'V',.109f,TwoBirch,Surface.Ivory);
            for(int j=0;j<4;j++){
                var p=a.Lerp(b,.42f+.19f*j);var end=p+x*s*(.37f-.23f*j)+SZ*(j%2==0?.47f:-.51f)+face*.17f;
                TwoPart(f,tree,"Birch leaf",[p,p.Lerp(end,.5f)+face*.09f,end],face,'Y',.137f,j%2==0?new Color("4fb6a0"):TwoSprout,Surface.Mint);
            }
        }
        const int panes=38;
        for(int i=0;i<panes;i++){
            int k=i;float u=(i+.5f)/panes;
            float peel=.689f+.451f*u,home=2.043f+.257f*(1-u);
            var pane=f.Hub("Bark sheet",default);pane.StartAt=.232f;
            pane.Animate=(p,time)=>{
                float t=time+.232f;
                float rise=Ease(t,.232f,.735f),sink=Ease(t,2.539f,2.989f);
                float a0=u*Mathf.Tau*2.7f;
                var trunk=root+(x*MathF.Cos(a0)+face*MathF.Sin(a0))*.379f+SZ*(.36f+3.02f*u-4.59f*(1-rise)-4.72f*sink);
                float w=Ease(t,peel,peel+.301f)*(1-Ease(t,home,home+.279f));
                float a1=.62f+u*Mathf.Tau*2.24f-.93f*Ease(t,peel,1.6f);
                float radius=1.46f-.37f*Ease(t,1.431f,1.6f)+.13f*Ease(t,1.94f,2.07f);
                var wrap=foot+(x*MathF.Cos(a1)+face*MathF.Sin(a1))*radius+SZ*(.24f+1.87f*u);
                p.Node.Position=trunk.Lerp(wrap,w)+SZ*(.33f*Crest(w));
                float yaw=Mathf.LerpAngle(a0,a1,w);
                var outward=x*MathF.Cos(yaw)+face*MathF.Sin(yaw);
                p.Node.Basis=new Basis(outward.Cross(SZ),outward,SZ);
            };
            var paper=k%7==3?TwoBirch.Darkened(.11f):TwoBirch;
            TwoPart(f,pane,"Bark sheet",[-SX*.43f-SY*.07f,-SX*.15f,SX*.15f,SX*.43f-SY*.07f],SY,'U',.307f,paper,Surface.Ivory);
        }
        if(dirty)for(int i=0;i<2;i++){
            var over=HcCrown(c,m)+SZ*.79f+x*(i==0?-.54f:.54f);
            float take=1.213f+.109f*i;var inPaper=foot+face*1.13f+x*(i==0?-.41f:.44f)+SZ*(.89f+.41f*i);
            var stain=f.Hub("Stain",over);
            stain.Path.AddRange([over,over,inPaper]);stain.PathAt.AddRange([0,take,take+.231f]);SpUntil(stain,1.6f,0);
            stain.Sizes.AddRange([(0,.02f),(.092f,1),(take,1)]);
            On(f.Ovoid("Blot",over,SZ,.57f,.71f,i==0?TwoRed:new Color("9d4bd6"),Surface.Carving),stain);SpUntil(stain,1.6f,0);
            for(int j=0;j<4;j++){
                var r=x.Rotated(face,.4f+j*1.571f);
                var barb=On(f.Limb("Barb",over+r*.18f,over+r*.61f,.17f,i==0?TwoRed:new Color("9d4bd6"),Surface.Mint,kind:Shape.Cone),stain);SpUntil(barb,1.6f,0);
            }
            foreach(var part in f.Pieces.Where(p=>p.Parent==stain))SpUntil(part,1.6f,0);
            Slivers(f,inPaper,x,1.71f,9,i==0?TwoRed:new Color("9d4bd6"),1.6f,.11f);
        }
        Brief(f.Light("Seal",chest+face*.79f+SZ*.61f,2.43f,TwoTide,Surface.Corona,.89f),1.547f,.471f);
        Brief(f.Floor("Bark ring",foot+SZ*.13f,3.94f,TwoTide,Surface.Wave,.91f),1.571f,.659f,.27f);
        var skin=HcGrow(f.Ovoid("Ward",foot+SZ*1.09f,SZ,2.19f,2.71f,TwoTide,Surface.Plasma,.27f),1.963f,.171f,2.957f,.171f);
        skin.UvScroll=new(.13f,-.29f);
        int sheets=0;
        foreach(var p in f.Pieces.Where(p=>p.Name is "Bark sheet" or "Bole" or "Limb" or "Birch leaf" or "Blot" or "Barb").ToArray()){
            if(p.Loft==null&&p.Name=="Bark sheet")continue;
            int part=p.Name switch{"Bark sheet"=>0,"Bole" or "Limb"=>1,"Birch leaf"=>3,_=>2};
            float seed=part==0?sheets++:0,row=seed/panes;
            TwoLiving(p,"two_birch",p.Parent!,(q,t)=>{
                q.SetShaderParameter("part",part);q.SetShaderParameter("seed",seed);q.SetShaderParameter("row",row);
                q.SetShaderParameter("reading",t<2.0f?1.2f*Ease(t,1.137f,1.6f):1.2f*(1-Ease(t,2.391f,2.813f)));
                q.SetShaderParameter("ink",dirty?Ease(t,1.409f,1.6f)*(1-Ease(t,1.671f,2.003f)):0);
            });
        }
        TwoStrip(f);
        return 1.291f;
    }

    // ── Slow Harvest. A furrow ripens at every ally's feet and one sweep threshes it.
    float TwoRipeFurrow(Casting c)
    {
        c.Beats(1.013f,1.297f,1.979f,3.129f);
        var f=DrillFloor(c,3.129f);var face=HcCam(c);var x=SZ.Cross(face);
        SocketLight(f,TwoSocket(c,22),.004f,.361f,TwoLime);SocketLight(f,TwoSocket(c,21),1.123f,1.637f,TwoStraw);
        float leftmost=c.Marks.Min(m=>HcFoot(c,m).Dot(x)),width=c.Marks.Max(m=>HcFoot(c,m).Dot(x))-leftmost;
        // The thresher crosses the line from the keeper's side as one continuous stroke.
        float Pass(Vector3 p)=>1.297f+.231f*Math.Clamp((p.Dot(x)-leftmost+1.4f)/(width+2.8f),0,1);
        int n=0;
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);var chest=HcChest(c,m);int row=n;
            bool weak=TwoStudy!.Low.Contains(m);
            DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.15f,foot-face*.87f+SZ*.15f,face*.26f,TwoLime,.023f+.019f*n,.219f,.74f);
            // One furrow runs round ahead of the stalks, from the first to the last.
            TwoGround(f,"two_ground_glade",4,foot,1.73f,1.73f,-x,.111f+.017f*row,2.989f,TwoStraw,TwoCream,6,(s,t)=>s.SetShaderParameter("run",Ease(t,.113f+.017f*row,.377f+.017f*row)*1.07f));
            for(int i=0;i<9;i++){
                float a=Mathf.DegToRad(158+28*i);
                var p=foot+(x*MathF.Cos(a)-face*MathF.Sin(a)*-1)*(1.27f+.11f*(i%2));
                float tall=1.71f+.27f*(i%3)-(Math.Abs(i-4)>2?.31f:0),up=.217f+.021f*i+.017f*row,hit=Pass(p);
                var stalk=f.Hub("Wheat",p);stalk.StartAt=up;float L(float t)=>t-up;
                stalk.Path.AddRange([p-SZ*(tall+.71f),p-SZ*.08f,p-SZ*.08f,p-SZ*(tall+.93f)]);
                stalk.PathAt.AddRange([0,L(.829f+.013f*i),L(2.303f+.027f*i),L(2.871f+.013f*i)]);
                stalk.Hinge=-face;
                stalk.Turn.AddRange([(0,0),(L(.94f),5*(i%2*2-1)),(L(hit-.083f),-6),(L(hit),37),(L(hit+.249f),-13),(L(hit+.469f),21),(L(2.227f),27)]);
                var head=p+SZ*tall;
                var stem=TwoPart(f,stalk,"Straw",[p-SZ*.12f,p+x*.05f+SZ*tall*.5f,head],face,'V',.079f,TwoStraw,Surface.Bark);
                TwoRipen(stem,TwoSprout,TwoStraw,.837f,1.187f);
                var blade=TwoPart(f,stalk,"Wheat leaf",[p+SZ*tall*.33f,p+SZ*tall*.55f+x*.31f*(i%2*2-1),p+SZ*tall*.47f+x*.67f*(i%2*2-1)],face,'Y',.092f,TwoStraw,Surface.Mint);
                TwoRipen(blade,TwoLeafGreen,TwoStraw.Darkened(.17f),.893f,1.233f);
                for(int j=0;j<5;j++){
                    var g=head+SZ*(.13f*j-.19f)+x*(j==4?0:.107f*(j%2*2-1));
                    var ear=On(f.Ovoid("Grain",g,SZ+x*.3f*(j==4?0:j%2*2-1),.153f,.273f,TwoGold,Surface.Mint),stalk);
                    TwoRipen(ear,TwoLime,TwoGold,.813f+.041f*j,1.139f+.021f*j);
                    // Threshed grain leaves the ear at the stroke. It does not stay on the straw.
                    SpUntil(ear,hit,0);
                    if((i+j)%2==0||j==4){
                        var fly=Brief(f.Ovoid("Threshed grain",g,x,.153f,.273f,TwoGold,Surface.Mint),hit,1.6f-hit);
                        fly.FadeOut=0;Arc(fly,g+x*.27f,chest+face*.21f+SZ*(.11f*(j-2)),.31f,8);fly.SwingDegrees=410;
                    }
                }
            }
            Brief(f.Light("Gathered grain",chest+face*.31f,2.43f,TwoGold,Surface.Corona,.83f),1.557f,.451f);
            Brief(f.Floor("Harvest",foot+SZ*.12f,3.61f,TwoStraw,Surface.Wave,.86f),1.573f,.621f,.24f);
            TwoMendLight(f,c,m,1.6f);
            if(weak){
                for(int j=0;j<7;j++){
                    var a=foot+x.Rotated(SZ,j*.898f)*1.31f+SZ*.16f;
                    var late=Brief(f.Ovoid("Spare grain",a,SZ,.217f,.371f,TwoGold,Surface.Mint),1.621f+.017f*j,.219f);
                    late.FadeOut=0;Arc(late,a,chest+face*.27f,.77f,8);late.SwingDegrees=340;
                }
                Brief(f.Light("Second measure",chest+face*.4f,3.39f,TwoCream,Surface.Starburst,.89f),1.861f,.329f);
                TwoMendLight(f,c,m,1.913f);
            }
            n++;
        }
        // The stroke itself: one long hooked blade of wind drawn along the ears.
        var start=x*(leftmost-1.4f)+face*(HcFoot(c,c.Marks[0]).Dot(face)-.31f)+SZ*1.79f;
        var stop=x*(leftmost+width+1.4f)+face*(HcFoot(c,c.Marks[^1]).Dot(face)-.31f)+SZ*1.79f;
        for(int j=0;j<3;j++){
            var sickle=f.Hub("Sweep",start);sickle.StartAt=1.283f+.021f*j;
            sickle.Path.AddRange([start,stop]);sickle.Duration=.243f;sickle.EndAtDuration=true;
            for(int i=0;i<6;i++){
                Vector3 Q(int k)=>start+x*(1.07f*MathF.Cos((k-3)*.391f)-1.07f-.33f*j)+face*(2.27f*MathF.Sin((k-3)*.391f));
                var cut=On(f.Streak("Threshing wind",Q(i),Q(i+1),1.13f-.19f*j,j==0?TwoCream:TwoStraw,.83f-.17f*j),sickle);
                cut.Duration=.243f;cut.EndAtDuration=true;cut.FadeOut=.07f;
            }
        }
        int kernels=0;
        foreach(var p in f.Pieces.Where(p=>p.Name is "Straw" or "Wheat leaf" or "Grain" or "Threshed grain" or "Spare grain").ToArray()){
            int part=p.Name=="Straw"?0:p.Name=="Wheat leaf"?1:2;bool loose=p.Parent==null;float seed=kernels++;
            TwoLiving(p,"two_wheat",p.Parent??p,(q,t)=>{
                q.SetShaderParameter("part",part);q.SetShaderParameter("seed",seed);
                q.SetShaderParameter("day",loose?9f:-.5f+3.7f*Ease(t,.781f,1.203f));
                q.SetShaderParameter("spent",Ease(t,1.431f,1.887f));
                q.SetShaderParameter("standing",Mathf.Lerp(3.3f,-.5f,Ease(t,2.253f,2.863f)));
            });
        }
        TwoStrip(f);
        return 1.123f;
    }

    // ── Heartseed. The seed is planted beside the body, beats three times and opens.
    float TwoHeartHusk(Casting c)
    {
        c.Beats(.689f,1.413f,1.981f,3.143f);
        var f=DrillFloor(c,3.143f);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0];var foot=HcFoot(c,m);var chest=HcChest(c,m);
        var palm=TwoSocket(c,22);var bed=foot-face*1.61f+x*.67f;
        SocketLight(f,palm,.004f,.329f,TwoCream);
        var toss=f.Hub("Planted seed",default);SpUntil(toss,.573f,0);
        toss.Animate=(p,t)=>{
            float u=Ease(t,.203f,.517f);
            p.Node.Position=palm().Lerp(bed-SZ*.29f,u)+SZ*(1.94f*Crest(u));
            p.Node.Basis=new Basis(face,5.7f*u).Scaled(Vector3.One*Math.Max(.001f,Ease(t,.021f,.187f)));
        };
        foreach(int s in new[]{-1,1}){var lobe=On(f.Ovoid("Seed lobe",x*s*.13f+SZ*.08f,SZ+x*s*.49f,.33f,.53f,TwoHusk,Surface.Bark),toss);SpUntil(lobe,.573f,0);}
        TwoGround(f,"two_ground_glade",5,bed,1.79f,1.57f,x,.387f,3.027f,TwoGold,TwoCream,9);
        var pod=f.Hub("Heart husk",bed);pod.StartAt=.531f;
        float L(float t)=>t-.531f;
        pod.Path.AddRange([bed-SZ*2.63f,bed+SZ*.23f,bed+SZ*.23f,bed-SZ*2.94f]);
        pod.PathAt.AddRange([0,L(.841f),L(2.309f),L(2.903f)]);
        // Two pushes for each beat, and a longer rest between beats.
        pod.Sizes.AddRange([(0,.93f),(L(.841f),1),(L(.883f),1.13f),(L(.931f),1.02f),(L(.977f),1.09f),(L(1.057f),1),
            (L(1.161f),1.16f),(L(1.207f),1.02f),(L(1.251f),1.11f),(L(1.311f),1),(L(1.371f),1.2f),(L(1.413f),1.04f)]);
        // Each beat climbs the husk from its root tip. The light is spent once the ally has it.
        float[] beats=[.883f,1.161f,1.371f];
        void Husk(Piece part,Piece frame)=>TwoLiving(part,"two_heart",frame,(q,t)=>{
            float since=9;foreach(float b in beats)if(t>=b-.047f)since=t-b+.047f;
            q.SetShaderParameter("across",x);
            q.SetShaderParameter("beat",since>8?-3f:-.2f+since*11.3f);
            q.SetShaderParameter("charge",(.53f+.47f*Ease(t,.661f,1.371f))*(1-.93f*Ease(t,1.673f,2.171f)));
            q.SetShaderParameter("knit",t<1.9f?Mathf.Lerp(-.4f,3.1f,Ease(t,.547f,.873f)):Mathf.Lerp(3.1f,-.5f,Ease(t,2.193f,2.847f)));
        });
        for(int s=-1;s<=1;s+=2){
            int side=s;
            var half=On(f.Hub("Husk half",bed),pod);half.StartAt=.531f;half.Hinge=face;
            half.Turn.AddRange([(0,0),(L(1.413f),0),(L(1.6f),side<0?27:-49),(L(2.127f),side<0?31:-54),(L(2.361f),-side*9)]);
            Vector3 P(float a,float b,float d=0)=>bed+x*side*a+SZ*b+face*d;
            // A round lobe over a long taper. The two tapers share one point at the soil.
            var crown=On(f.Ovoid("Husk lobe",P(.47f,1.47f),SZ+x*side*.31f,1.13f,1.21f,TwoEmberwood,Surface.Bark),half);
            crown.Segments=28;Husk(crown,half);
            Husk(TwoPart(f,half,"Husk taper",[P(.45f,1.51f),P(.38f,1.03f),P(.19f,.49f),P(-.01f,-.13f)],face,'F',.517f,TwoEmberwood,Surface.Bark),half);
            // Split bark plates follow the taper, wide at the shoulder and gathered at the root tip.
            for(int j=0;j<9;j++){
                float low=.03f+.15f*j-.07f*(j%2),high=Math.Min(low+.63f+.11f*(j%3),1.87f),w=(j%3-1)*.83f;
                float A(float h)=>.02f+.45f*Ease(h,-.1f,1.23f)+w*.51f*Ease(h,-.2f,1.31f)*(1-.41f*Ease(h,1.63f,2.21f));
                float D(float h)=>(.13f+.51f*Ease(h,-.1f,1.17f)*(1-.67f*Ease(h,1.59f,2.17f)))*MathF.Cos(w*.93f);
                float mid=(low+high)*.5f;
                Husk(TwoPart(f,half,"Bark plate",[P(A(low),low,D(low)),P(A(mid),mid,D(mid)+.09f),P(A(high),high,D(high)+.13f)],
                    (face+x*side*w*.7f+SZ*.2f).Normalized(),'Y',.13f+.05f*Ease(mid,.3f,1.4f),TwoEmberwood.Lightened(.07f*(j%3)),Surface.Bark),half);
            }
            for(int j=0;j<3;j++){
                float k=.23f+.29f*j;
                Husk(TwoPart(f,half,"Husk rib",[P(.03f,.13f,.17f),P(k*.41f+.05f,.61f,.39f),P(k*.87f+.09f,1.21f,.59f-.09f*j),P(k*.91f+.11f,1.83f,.41f-.05f*j)],
                    face,'V',.087f,TwoEmberwood,Surface.Bark),half);
            }
            // Root arteries, cut short. Their open ends show the light inside.
            foreach(var (seat,over,top,thick) in side>0
                ?new[]{(.13f,-.57f,2.71f,.193f),(.61f,.93f,2.37f,.117f)}:new[]{(.47f,.57f,2.47f,.147f)}){
                Husk(TwoPart(f,half,"Root artery",[P(seat,1.67f),P(seat+.03f,2.13f,.05f),P(seat+(over-seat)*.31f,top,.09f),P(over,top-.05f,.13f)],face,'J',thick,TwoEmberwood,Surface.Bark),half);
            }
        }
        foreach(float beat in new[]{.883f,1.161f,1.371f}){
            for(int r=-1;r<=1;r++)
                DenTrail(f,bed+SZ*.17f,foot+x*r*.79f+SZ*.17f,x*r*.51f,r==0?TwoCream:TwoGold,beat,.187f,.71f+.23f*(1-Math.Abs(r)));
            Brief(f.Floor("Pulse",bed+SZ*.13f,4.47f,TwoGold,Surface.Wave,.83f),beat,.419f,.23f);
        }
        // The kernel leaves the open husk and stays over the living fighter.
        var hold=HcCrown(c,m)+SZ*1.53f;var born=bed+SZ*1.09f;
        var core=f.Hub("Waiting heart",born);core.StartAt=1.421f;
        core.Path.AddRange([born,born+SZ*.93f,hold]);core.PathAt.AddRange([0,.271f,.673f]);
        core.Sizes.AddRange([(0,1),(.291f,1.08f),(.673f,.84f),(1.03f,.84f),(1.09f,.97f),(1.17f,.84f)]);
        void Kernel(Piece part)=>TwoLiving(part,"two_heart",core,(q,_)=>{q.SetShaderParameter("across",x);q.SetShaderParameter("kernel",true);});
        foreach(int s in new[]{-1,1}){
            Kernel(On(f.Ovoid("Heart lobe",born+x*s*.171f+SZ*.21f,SZ+x*s*.37f,.53f,.57f,TwoGold,Surface.Bark),core));
            Kernel(TwoPart(f,core,"Heart taper",[born+x*s*.187f+SZ*.27f,born+x*s*.131f-SZ*.07f,born-SZ*.51f],face,'F',.311f,TwoGold,Surface.Bark));
        }
        core.Sparks=(TwoGold,13,.43f,.71f);
        if(TwoStudy!.Awake)for(int j=0;j<3;j++){
            // The stronger husk clasps the kernel so that nothing can lift it.
            var clasp=On(f.Add("Bark clasp",Shape.Torus,born+SZ*(.33f*(j-1)+.05f),1.17f-.17f*Math.Abs(j-1),1.17f-.17f*Math.Abs(j-1),TwoBarkBrown,Surface.Bark),core);
            clasp.Thickness=.17f;clasp.Segments=20;clasp.StartAt=1.943f+.061f*j;clasp.Sizes.AddRange([(0,1.9f),(.143f,1)]);
        }
        Brief(f.Light("Breath returns",chest+face*.91f+SZ*.41f,2.67f,TwoCream,Surface.Corona,.86f),1.537f,.547f);
        Brief(f.Light("Husk light",bed+SZ*1.1f,3.17f,TwoGold,Surface.Starburst,.83f),1.431f,.391f);
        foreach(int s in new[]{-1,1}){
            var a=foot+x*s*.91f;var shoot=f.Hub("Raising shoot",a);shoot.StartAt=1.431f;
            shoot.Path.AddRange([a-SZ*1.81f,a-SZ*.09f,a-SZ*.09f,a-SZ*1.93f]);shoot.PathAt.AddRange([0,.169f,.827f,1.289f]);
            TwoGround(f,"two_ground_glade",6,a,.67f,.67f,x,1.353f,2.853f,TwoGold,TwoCream,3);
            // Three living roots of the husk lift the fallen body and wither with it.
            for(int j=0;j<3;j++){
                float h=1.61f-.31f*j,o=x.Dot(x)*s*(.09f+.13f*j);
                Husk(TwoPart(f,shoot,"Lifting root",[a+x*o*.3f,a+x*(o-s*.17f)+face*.13f*(j-1)+SZ*h*.4f,a+x*(o+s*.13f)-face*.11f*(j-1)+SZ*h*.77f,a+x*(o-s*.43f)+SZ*h],face,'V',.117f-.019f*j,TwoEmberwood,Surface.Bark),shoot);
            }
        }
        for(int j=0;j<5;j++){
            float a=2.231f+.087f*j;var from=bed+x*(.67f*(j%2*2-1)-.07f*j)+SZ*(1.93f-.37f*j);
            DenTrail(f,from,hold,x*.61f*(j%2*2-1),j%2==0?TwoGold:TwoCream,a,.311f,.37f);
        }
        TwoStrip(f);
        return 1.413f;
    }

    // ── Dream Ward. A moth hatches between the antlers, tents the sleepers and goes back to its silk.
    float TwoDreamMoth(Casting c)
    {
        c.Beats(.947f,1.271f,1.983f,3.153f);
        var f=DrillFloor(c,3.153f);var face=HcCam(c);var x=SZ.Cross(face);
        var nest=HcCrown(c,c.Who.Id)+SZ*.93f;
        var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();
        var middle=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;
        var roof=middle+SZ*3.79f-face*1.07f+x*.79f;
        for(int j=0;j<9;j++){
            float a=j*.698f;
            HaloLoop(f,nest+SZ*(.13f*(j-4)),(SZ+x*.31f*MathF.Cos(a)+face*.31f*MathF.Sin(a)).Normalized(),
                .43f+.37f*Crest((j+.7f)/9.4f),.071f,TwoSilk,.021f+.031f*j,3.013f-.021f*j);
        }
        SocketLight(f,TwoSocket(c,22),.003f,.373f,TwoFel);
        Brief(f.Light("Cocoon",nest,2.17f,TwoFel,Surface.Corona,.67f),.127f,.419f);
        for(int s=-1;s<=1;s+=2){
            int side=s;var shell=f.Hub("Cocoon shell",nest);shell.StartAt=.197f;
            shell.Sizes.AddRange([(0,.05f),(.137f,1)]);shell.Hinge=face;SpUntil(shell,2.961f,0);
            shell.Turn.AddRange([(0,0),(.213f,0),(.337f,-side*57),(2.367f,-side*57),(2.501f,0),(2.631f,0)]);
            TwoPart(f,shell,"Silk shell",[nest-SZ*.69f,nest+x*side*.41f-SZ*.21f,nest+x*side*.39f+SZ*.27f,nest+SZ*.71f],face,'M',.29f,TwoSilk,Surface.Bark);
            foreach(var part in f.Pieces.Where(p=>p.Parent==shell))SpUntil(part,2.961f,0);
        }
        Brief(f.Light("Silk drawn in",nest,2.39f,TwoFel,Surface.Starburst,.79f),2.827f,.251f);
        var moth=f.Hub("Dream moth",nest);
        float Aloft(float t)=>Ease(t,.411f,.947f)*(1-Ease(t,2.187f,2.717f));
        moth.StartAt=.219f;SpUntil(moth,2.801f,0);
        moth.Animate=(p,time)=>{
            float t=time+.219f,u=Aloft(t);
            p.Node.Position=nest.Lerp(roof,u)+SZ*(.61f*Crest(u)+.09f*MathF.Sin(t*8)*u-.67f*Ease(t,1.271f,1.6f)*(1-Ease(t,1.957f,2.163f)));
            // It is small enough for the cocoon only while its wings are furled.
            p.Node.Basis=new Basis(x,.87f*u).Scaled(Vector3.One*Mathf.Lerp(.39f,1,u));
        };
        Piece In(Piece p){On(p,moth);SpUntil(p,2.801f,0);return p;}
        // Wing parts stay on their own joint so that they beat and fold with it.
        void Wing(Piece p){SpUntil(p,2.801f,0);}
        void Fur(Piece p)=>Night(In(p),moth,3,2.3f);
        // The wings are woven outward from the body and come apart from the hem inward.
        void Night(Piece p,Piece frame,int part,float span)=>TwoLiving(p,"two_moth",frame,(q,t)=>{
            q.SetShaderParameter("part",part);q.SetShaderParameter("span",span);
            q.SetShaderParameter("weave",t<1.6f?Mathf.Lerp(.13f,span+.7f,Ease(t,.391f,.877f)):Mathf.Lerp(span+.7f,.05f,Ease(t,2.143f,2.683f)));
            float wave=t<1.257f?(t-.941f)/.316f:t<1.571f?(t-1.257f)/.314f:9;
            q.SetShaderParameter("surge",t<.941f||wave>8?-9f:-.3f+wave*(span+.9f));
            q.SetShaderParameter("gift",Ease(t,.941f,1.311f)*(1-Ease(t,1.671f,2.091f)));
        });
        Fur(f.Ovoid("Thorax",nest,face,.71f,.97f,TwoWing,Surface.Bark));
        for(int j=0;j<4;j++)Fur(f.Ovoid("Abdomen",nest+face*(.57f+.29f*j)-SZ*.05f*j,face,.57f-.09f*j,.41f,j%2==0?TwoWingDark:TwoFel.Darkened(.31f),Surface.Mint));
        Fur(f.Ovoid("Head",nest-face*.59f+SZ*.05f,face,.47f,.41f,TwoWingDark,Surface.Mint));
        foreach(int s in new[]{-1,1}){
            var brow=nest-face*.71f+x*s*.13f+SZ*.14f;
Vector3 F(float u)=>brow-face*(.93f*u-.11f*u*u)+x*s*(.23f*u+.61f*u*u)+SZ*(.43f*u-.13f*u*u);
            Night(In(TwoPart(f,moth,"Feeler",[F(0),F(.5f),F(1)],SZ,'V',.027f,TwoFel,Surface.Bark)),moth,1,9);
            for(int j=0;j<9;j++)foreach(int e in new[]{-1,1}){
                float u=.13f+.097f*j,plume=.31f*Crest(.17f+.8f*u);
                Night(In(TwoPart(f,moth,"Plume",[F(u),F(u+.07f)+x*e*plume*.6f,F(u+.17f)+x*e*plume],SZ,'V',.015f,TwoFel,Surface.Bark)),moth,1,9);
            }
            In(f.Ovoid("Eye",nest-face*.71f+x*s*.19f+SZ*.09f,face,.17f,.17f,TwoFel,Surface.Mint));
            for(int pair=0;pair<2;pair++){
                int hind=pair;var joint=nest+x*s*.23f+face*(.31f*hind-.15f);
                var wing=In(f.Hub("Wing",joint));int side=s;
                wing.Animate=(p,time)=>{
                    float t=time+.219f,open=Aloft(t);
                    float beat=.37f*MathF.Sin(t*17-hind*.8f)*(Ease(t,.41f,.6f)*(1-Ease(t,.87f,1.02f))+Ease(t,1.99f,2.13f)*(1-Ease(t,2.51f,2.7f)));
                    float tent=.71f*Ease(t,1.271f,1.571f)*(1-Ease(t,1.943f,2.121f));
                    // Furled wings lie along the back. They sweep out before the first beat.
                    p.Node.Basis=new Basis(SZ,-side*1.27f*(1-open))*new Basis(face,-side*(tent-beat));
                };
                Vector3 T(float a,float b)=>joint+x*side*a+face*b;
                float reach=hind==0?2.93f:2.07f;
                void Hem(Piece p,int part){Wing(p);Night(p,wing,part,reach);}
                for(int j=0;j<4;j++){
                    float sweep=(hind==0?-.91f:.23f)+j*(hind==0?.35f:.39f),length=reach*(1-.13f*j*(hind==0?1:.5f));
                    Vector3 R(float u)=>T(.11f+length*u*MathF.Cos(sweep*(.51f+.49f*u)),length*u*MathF.Sin(sweep*(.51f+.49f*u)));
                    Hem(TwoPart(f,wing,"Wing pane",[R(0),R(.37f),R(.71f),R(1)],SZ,'Y',hind==0?.51f:.47f,(j+hind)%2==0?TwoWing:TwoWingDark.Lightened(.09f),Surface.Bark),0);
                    Hem(TwoPart(f,wing,"Wing vein",[R(0)+SZ*.11f,R(.47f)+SZ*.12f,R(.94f)+SZ*.07f],SZ,'V',.037f,TwoFel,Surface.Bark),1);
                }
                var iris=T(reach*.61f,hind==0?-.41f:.73f)+SZ*.24f;
                // The eyes stay shut until the wings are whole. They open for the ward and close before it leaves.
                foreach(var (name,wide,up,ink) in new[]{("Eyespot",.61f,0f,TwoFel),("Pupil",.29f,.05f,TwoWingDark)}){
                    var eye=On(f.Ovoid(name,iris+SZ*up,SZ,wide,.09f,ink,Surface.Bark),wing);SpUntil(eye,2.801f,0);
                    var spot=On(f.Hub("Eye turn",iris),wing);
                    if(name=="Eyespot")Night(eye,spot,2,reach);
                    eye.Sizes.AddRange([(0,0),(.897f+.041f*hind,0),(1.129f+.041f*hind,1),(1.997f,1),(2.171f,0)]);
                }
            }
        }
        var shade=f.Floor("Wing shade",middle+SZ*.07f,6.9f,TwoWingDark,Surface.Veil,.57f);shade.Blend=Blend.Alpha;HcSpan(shade,.671f,2.471f,.31f);shade.FadeIn=.29f;
        int n=0;
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);
            for(int j=0;j<7;j++){
                var a=roof+(foot-middle)*.81f+x.Rotated(SZ,j*.898f)*.41f-SZ*.93f;
                var dust=Brief(f.Ovoid("Dream scale",a,face,.13f,.21f,j%2==0?TwoFel:TwoSilk,Surface.Mint),1.357f+.019f*j,.243f-.019f*j);
                dust.FadeOut=0;dust.Path.AddRange([a,chest+x*(.13f*(j-3))]);dust.SwingDegrees=230;
            }
            for(int k=0;k<2;k++){
                int near=(n+k)%2*2-1;
                DenTrail(f,roof+x*near*(1.71f-.47f*k)-SZ*(.71f+.53f*k),chest+x*near*.17f,x*near*.67f+SZ*.31f,k==0?TwoFel:TwoSilk,1.271f+.053f*k,.283f,.61f);
            }
            Brief(f.Floor("Hush",foot+SZ*.12f,3.27f,TwoFel,Surface.Accretion,.77f),1.567f,.843f,.29f).SpinDegreesPerSecond=-67;
            TwoMendLight(f,c,m,1.6f);
            n++;
        }
        TwoStrip(f);
        return .941f;
    }
}
