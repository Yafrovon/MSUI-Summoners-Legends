using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Hive Wasp. One small body and a whole hive behind it. Whatever it calls is made of what the hive makes: amber, paper,
// wax, venom and light kept in cells.
public partial class Valley
{
    static readonly Color TwoHiveAmber=new("e58a1a"),TwoWax=new("d8a13f"),TwoPaper=new("b5a88a"),TwoSmoke=new("8a5cff"),TwoHotGold=new("ffcf70"),TwoCold=new("6fd2ff"),TwoPane=new("4fe08a"),TwoRoyal=new("b45cff"),TwoWhiteHeat=new("ffb35a"),TwoDeadThread=new("6b645c");

    // ── Fang. Two teeth of old amber with a spark shut inside. The spark meets itself when they close.
    float TwoAmberTeeth(Casting c)
    {
        c.Beats(.431f,.571f,1.023f,2.223f);
        var f=DrillFloor(c,2.223f);int m=c.Marks[0],own=c.Who.Id;bool awake=TwoStudy!.Awake;
        var d=TwoToward(c);var side=SZ.Cross(d);var face=HcCam(c);var x=SZ.Cross(face);var body=TwoBody(c);var q=HcChest(c,m)+SZ*.13f;
        SocketLight(f,TwoPalm(c),.283f,.517f,TwoHiveAmber);
        float Gape(float t)=>.17f+.83f*Ease(t,.397f,.613f)-1.13f*Ease(t,.701f,.78f)+.31f*Ease(t,1.031f,1.253f);
        var jaw=f.Hub("Jaw",default);SpUntil(jaw,1.531f,0);
        jaw.Animate=(p,t)=>{
            p.Node.Position=(body()+d*.61f+SZ*.31f).Lerp(q-d*1.07f,Ease(t,.613f,.78f)*(1-Ease(t,1.073f,1.337f)));
            p.Node.Basis=new Basis(d,.47f)*new Basis(side,-.13f);p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.289f,.451f)*(1-Ease(t,1.347f,1.519f)));
        };
        TwoSolid(f,jaw,"Hinge",[TwoRing(-d*.21f,side,SZ,.17f,.17f,6),TwoRing(-d*.07f,side,SZ,.31f,.31f,6),TwoRing(d*.11f,side,SZ,.27f,.27f,6),TwoRing(d*.19f,side,SZ,.11f,.11f,6)],TwoGold,Surface.Bronze);
        foreach(int s in new[]{-1,1}){
            var arm=On(f.Hub("Tooth hinge",default),jaw);
            arm.Animate=(p,t)=>{p.Node.Position=side*s*.21f;p.Node.Basis=new Basis(SZ,s*.97f*Gape(t));};
            var line=TwoSmooth(16,-d*.05f,side*s*.51f+d*.33f,side*s*.67f+d*.93f,side*s*.37f+d*1.47f,-side*s*.13f+d*1.71f);
            TwoPart(f,arm,"Amber tooth",line,SZ,'F',.263f,TwoHiveAmber,Surface.Mint);
            for(int k=0;k<4;k++){
                // Small teeth stand on the inner edge.
                var at=line[4+k*3];var inw=(-side*s+d*.31f).Normalized();
                TwoShard(f,arm,"Amber barb",at+inw*.07f,at+inw*(.37f-.05f*k),.079f,5,TwoHiveAmber,Surface.Mint);
            }
        }
        FuryReaction(c,m,.78f,.051f);HcBurst(c,HcWorld(m),.78f,3.1f,9);
        Brief(f.Light("Bite",q+face*.3f,2.83f,TwoHotGold,Surface.Starburst,.87f),.751f,.233f,.3f);
        Slivers(f,q,x,1.63f,11,TwoHiveAmber,.787f,.11f);
        // What the bite takes runs back as drops of amber and fills the wasp's own bar.
        int gain=awake?7:4;var home=HcChest(c,own);
        for(int k=0;k<gain;k++){
            float go=.887f+.031f*k;var bead=f.Ovoid("Amber drop",q,d,.191f,.29f,TwoHotGold,Surface.Mint);bead.StartAt=go;SpUntil(bead,go+.413f,0);int n=k;
            bead.Animate=(p,t)=>{float u=Ease(t,0,.409f);p.Node.Position=q.Lerp(home,u)+SZ*(.83f*Crest(u))+x*(.21f*(n-gain*.5f)*Crest(u));};
        }
        Brief(f.Light("Amber home",home,1.51f,TwoHotGold,Surface.Corona,.67f),1.289f,.271f,.3f);
        TwoCoat(f,"two_ambertooth",p=>p.Name.StartsWith("Amber tooth")||p.Name=="Amber barb"?0:-1,(p,s,t)=>{
            s.SetShaderParameter("run",Mathf.Lerp(-.1f,1.02f,Ease(t,.431f,.773f))-.9f*Ease(t,.893f,1.257f));
            s.SetShaderParameter("bite",Ease(t,.751f,.78f)*(1-Ease(t,.823f,1.051f)));
        });
        TwoStrip(f);
        return .571f;
    }

    // ── Toxic Jab. A paper nest unfolds over the line. Its lower cells light and each foe is given three glass darts.
    float TwoWrittenNest(Casting c)
    {
        c.Beats(.613f,.843f,1.531f,2.723f);
        var f=DrillFloor(c,2.723f);var face=HcCam(c);var x=SZ.Cross(face);var home=HcChest(c,c.Who.Id);
        var goal=c.Marks.Select(m=>HcChest(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var hang=goal+SZ*1.87f-x*.31f+face*.61f;
        SocketLight(f,TwoPalm(c),.007f,.283f,TwoLime);
        var nest=f.Hub("Nest",default);SpUntil(nest,2.431f,0);
        float Bud(float t)=>.17f*Ease(t,.041f,.131f)+.83f*Ease(t,.353f,.631f)-.81f*Ease(t,1.871f,2.103f);
        nest.Animate=(p,t)=>{
            float u=Ease(t,.117f,.417f),b=Ease(t,2.011f,2.417f);
            p.Node.Position=(home+SZ*.37f).Lerp(hang,u).Lerp(home,b)+SZ*(.57f*Crest(u)+.41f*Crest(b)+.05f*MathF.Sin(t*4));
            p.Node.Basis=new Basis(SZ,3.7f*Ease(t,.117f,.731f)-.27f*Crest((t-.843f)/.31f)+5f*b).Scaled(Vector3.One*Math.Max(.001f,Bud(t)*(1-.8f*Ease(t,2.311f,2.427f))*(1+.07f*Crest((t-.83f)/.19f))));
        };
        TwoSolid(f,nest,"Paper body",[TwoRing(SZ*1.03f,SX,SY,.09f,.09f,16),TwoRing(SZ*.93f,SX,SY,.37f,.37f,16),TwoRing(SZ*.67f,SX,SY,.71f,.71f,16),TwoRing(SZ*.27f,SX,SY,.91f,.91f,16),TwoRing(-SZ*.11f,SX,SY,.87f,.87f,16),TwoRing(-SZ*.33f,SX,SY,.71f,.71f,16)],TwoPaper,Surface.Bark,true);
        TwoPart(f,nest,"Paper stalk",[SZ*.97f,SZ*1.33f+SX*.07f,SZ*1.71f],SX,'V',.097f,TwoPaper.Darkened(.2f),Surface.Bark);
        for(int k=0;k<7;k++){
            // Outer leaves of paper hinge up as the nest wakes and fold down when it has fired.
            float a=k*Mathf.Tau/7;var w=SX*MathF.Cos(a)+SY*MathF.Sin(a);var e=SZ.Cross(w);var leaf=On(f.Hub("Leaf hinge",default),nest);
            leaf.Animate=(p,t)=>{p.Node.Position=w*.51f+SZ*.87f;p.Node.Basis=new Basis(e,-1.27f*Ease(t,.531f+.013f*k,.787f+.013f*k)+1.27f*Ease(t,1.671f,1.867f)-.07f*MathF.Sin(t*5+k));};
            TwoSolid(f,leaf,"Paper leaf",[[-e*.21f,e*.21f,e*.21f+w*.05f,-e*.21f+w*.05f],[-e*.43f+w*.37f-SZ*.37f,e*.43f+w*.37f-SZ*.37f,e*.43f+w*.43f-SZ*.35f,-e*.43f+w*.43f-SZ*.35f],[-e*.39f+w*.51f-SZ*.87f,e*.39f+w*.51f-SZ*.87f,e*.39f+w*.57f-SZ*.87f,-e*.39f+w*.57f-SZ*.87f],[-e*.07f+w*.31f-SZ*1.33f,e*.07f+w*.31f-SZ*1.33f,e*.07f+w*.35f-SZ*1.33f,-e*.07f+w*.35f-SZ*1.33f]],TwoPaper.Lightened(.06f*(k%3)),Surface.Bark);
        }
        for(int k=0;k<7;k++){
            // Seven cells under the nest, one in the middle.
            var o=k==0?Vector3.Zero:(SX*MathF.Cos(k*1.0472f)+SY*MathF.Sin(k*1.0472f))*.43f;
            TwoSolid(f,nest,"Cell",[TwoRing(o-SZ*.23f,SX,SY,.23f,.23f,6),TwoRing(o-SZ*.57f,SX,SY,.237f,.237f,6),TwoRing(o-SZ*.61f,SX,SY,.17f,.17f,6),TwoRing(o-SZ*.47f,SX,SY,.13f,.13f,6)],TwoVenom,Surface.Mint);
        }
        foreach(int m in c.Marks){
            bool held=!TwoStudy!.Miss||m!=c.Marks[0];var q=HcChest(c,m);
            for(int k=0;k<3;k++){
                int n=k;var from=hang-SZ*.61f+x*(.23f*(k-1));var to=q+x*(.27f*(k-1))+SZ*(.31f-.27f*(k%2))+face*.23f;float go=.829f+.017f*k,hit=1.05f+.013f*k;var way=(to-from).Normalized();
                var dart=f.Hub("Dart",default);dart.StartAt=go;float end=held?1.733f+.031f*k:hit+.017f;SpUntil(dart,end,0);
                dart.Animate=(p,t)=>{float u=Math.Clamp(t/(hit-go),0,1);p.Node.Position=from.Lerp(to,u*u*(1.6f-.6f*u))+(held?SZ*-1.7f*MathF.Pow(Math.Max(0,t+go-1.561f),2)*3:default);p.Node.Basis=new Basis(way,t*3);};
                TwoShard(f,dart,"Glass dart",-way*.83f,way*.23f,.073f,6,TwoVenom,Surface.Mint,.83f,0);
                if(held)Slivers(f,to,x,.57f,4,TwoVenom,end-.007f,.07f);
            }
            FuryReaction(c,m,1.05f,.047f);HcBurst(c,HcWorld(m),1.05f,2.7f,8);
            Brief(f.Light("Jab",q+face*.37f,2.31f,TwoVenom,Surface.Starburst,.87f),1.023f,.227f,.3f);
            if(!held)Slivers(f,q+face*.2f,x,1.87f,17,TwoCream,1.057f,.13f);
        }
        TwoCoat(f,"two_papernest",p=>p.Name.StartsWith("Paper")?0:p.Name=="Cell"?1:p.Name=="Glass dart"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.497f,.823f)*(1-.8f*Ease(t,1.531f,1.871f)));s.SetShaderParameter("shot",Ease(t,.803f,.843f)*(1-Ease(t,.871f,1.043f)));
            s.SetShaderParameter("empty",1.05f*Ease(t,1.083f,1.513f));
        });
        TwoStrip(f);
        return .843f;
    }

    // ── Pounce. A lance strung from plates of black and honey glass comes down through a floor of comb, and wax shuts in.
    float TwoStrungLance(Casting c)
    {
        c.Beats(.537f,.773f,1.417f,2.741f);
        var f=DrillFloor(c,2.741f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;
        var face=HcCam(c);var x=SZ.Cross(face);var d=TwoToward(c);var foot=HcFoot(c,m);var q=HcChest(c,m);var body=TwoBody(c);
        SocketLight(f,TwoPalm(c),.283f,.541f,TwoHotGold);
        TwoGround(f,"two_ground_hive",0,foot,1.93f,1.93f,x,.367f,2.617f,TwoHiveAmber,TwoHotGold,8);
        var tip=(foot+x*(held?.47f:1.31f)+face*.57f) with{Z=-.37f};var lean=(SZ*2.7f-x*(held?.93f:1.9f)+face*.37f).Normalized();var high=tip+lean*2.9f;
        var lance=f.Hub("Lance",default);
        lance.Animate=(p,t)=>{
            var stand=(body()+SZ*1.77f).Lerp(high,Ease(t,.523f,.811f));p.Node.Position=stand.Lerp(tip,MathF.Pow(Math.Clamp((t-.831f)/.149f,0,1),2));
            p.Node.Basis=new Basis(face,.043f*MathF.Sin((t-.98f)*47)*MathF.Exp(-7*Math.Max(0,t-.98f))*(t>.98f?1:0))*HcTurnTo(SZ,lean)*new Basis(SZ,7f*(1-Ease(t,.331f,.98f)));
        };
        // Eleven plates threaded on one line of light. Each arrives on its own and later drops into a cell of its own.
        for(int k=0;k<11;k++){
            int n=k;float z0=.37f+.263f*k,r=.13f+.047f*Math.Min(k,5)-.013f*Math.Max(0,k-6);bool honey=k%2==0;float a0=k*2.4f;var from=(SX*MathF.Cos(a0)+SY*MathF.Sin(a0))*1.1f;
            var plate=On(f.Hub("Plate seat",default),lance);float go=2.031f+.031f*(10-k);var cell=(foot+x*(1.23f*MathF.Cos(a0))+face*(1.23f*MathF.Sin(a0))) with{Z=-.4f};
            plate.Animate=(p,t)=>{
                float u=Ease(t,.293f+.021f*n,.451f+.021f*n);p.Node.Position=(from+SZ*(z0+.7f)).Lerp(SZ*z0,u);p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.291f+.021f*n,.361f+.021f*n));
                if(t<=go)return;
                // Leaves the thread and falls to its own cell. The joint is upright by now, so its own frame can be undone.
                float v=Math.Clamp((t-go)/.311f,0,1);var world=(tip+lean*z0).Lerp(cell,v)+SZ*(.61f*Crest(v)-.31f*v);p.Node.Position=HcTurnTo(SZ,lean).Inverse()*(world-tip);
                p.Node.Basis=new Basis(SX,v*4.1f);
            };
            TwoSolid(f,plate,honey?"Honey plate":"Night plate",[TwoRing(-SZ*.113f,SX,SY,r*.71f,r*.71f,6),TwoRing(-SZ*.061f,SX,SY,r*1.13f,r*1.13f,6),TwoRing(SZ*.061f,SX,SY,r*1.17f,r*1.17f,6),TwoRing(SZ*.113f,SX,SY,r*.77f,r*.77f,6)],honey?TwoHiveAmber:TwoInk,Surface.Mint);
        }
        SpUntil(TwoShard(f,lance,"Honey tip",SZ*.31f,-SZ*.67f,.171f,6,TwoHiveAmber,Surface.Mint,.3f,0),2.491f,0);
        SpUntil(On(f.Limb("Thread",-SZ*.5f,SZ*3.2f,.071f,TwoCream,Surface.Plasma),lance),2.377f,.1f).StartAt=.391f;
        if(held)for(int k=0;k<6;k++){
            // Walls of one great cell stand up round the foe.
            float a=k*1.0472f+.52f;var w=x*MathF.Cos(a)+face*MathF.Sin(a);var e=SZ.Cross(w);int n=k;var wall=f.Hub("Wall",default);bool front=MathF.Sin(a)>.2f;float tall=front?.61f:1.27f;
            wall.Animate=(p,t)=>{p.Node.Position=foot+w*.97f-SZ*(tall+.11f)*(1-Ease(t,1.003f+.017f*n,1.171f+.017f*n)+Ease(t,2.131f+.013f*n,2.417f+.013f*n));};
            TwoSolid(f,wall,"Wax wall",[[-e*.55f-w*.09f,e*.55f-w*.09f,e*.55f+w*.09f,-e*.55f+w*.09f],[-e*.55f-w*.07f+SZ*tall*.6f,e*.55f-w*.07f+SZ*tall*.6f,e*.55f+w*.07f+SZ*tall*.6f,-e*.55f+w*.07f+SZ*tall*.6f],[-e*.51f-w*.03f+SZ*tall,e*.51f-w*.03f+SZ*(tall+.13f*(k%2)),e*.51f+w*.03f+SZ*(tall+.13f*(k%2)),-e*.51f+w*.03f+SZ*tall]],TwoWax,Surface.Bark);
        }
        FuryReaction(c,m,.98f,.079f);HcBurst(c,HcWorld(m),.98f,4.3f,13);Quake(c,.98f,.061f,.17f);
        Brief(f.Light("Pinned",q+face*.5f,3.53f,TwoHotGold,Surface.Starburst,.89f),.949f,.257f,.3f);
        Slivers(f,foot+SZ*.4f+x*.4f,x,1.97f,13,TwoHiveAmber,.987f,.14f);
        TwoCoat(f,"two_hivelance",p=>p.Name=="Night plate"?0:p.Name.StartsWith("Honey")?1:p.Name=="Wax wall"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("charge",Ease(t,.571f,.967f)*(1-.7f*Ease(t,1.071f,1.531f)));s.SetShaderParameter("hold",Ease(t,1.113f,1.371f)*(1-Ease(t,1.973f,2.231f)));
        });
        TwoStrip(f);
        return .773f;
    }

    // ── Drone Dart. A gate with a sky in it. Three drones of smoke come out, cross the line twice and go home through it.
    float TwoSmokeDrones(Casting c)
    {
        c.Beats(.537f,.787f,1.443f,2.647f);
        var f=DrillFloor(c,2.647f);var face=HcCam(c);var x=SZ.Cross(face);var home=HcChest(c,c.Who.Id);var goal=HcChest(c,c.Marks[0]);
        var d=((goal-home) with{Z=0}).Normalized();var side=SZ.Cross(d);var gateAt=home+SZ*1.21f+d*.47f+side*.61f;
        SocketLight(f,TwoPalm(c),.007f,.293f,TwoSmoke);
        var gate=f.Hub("Gate",default);SpUntil(gate,2.427f,0);var look=(d*.57f+face).Normalized();var gx=SZ.Cross(look).Normalized();var gz=look.Cross(gx);
        gate.Animate=(p,t)=>{p.Node.Position=(home+d*.3f).Lerp(gateAt,Ease(t,.041f,.271f))+SZ*.04f*MathF.Sin(t*4);p.Node.Basis=new Basis(look,1.0472f*Ease(t,.283f,.471f)-1.0472f*Ease(t,2.007f,2.213f));p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.031f,.283f)*(1-Ease(t,2.171f,2.413f)));};
        // One frame of six straight sides, with a small lit stone where two sides meet.
        Vector3[] Hexagon(float r,float z)=>Enumerable.Range(0,6).Select(k=>gx*(r*MathF.Cos(k*1.0472f+.5236f))+gz*(r*MathF.Sin(k*1.0472f+.5236f))+look*z).ToArray();
        for(int k=0;k<6;k++){
            int a=k,b=(k+1)%6;Vector3[] Cut(int i)=>[Hexagon(1.23f,-.17f)[i],Hexagon(1.29f,.03f)[i],Hexagon(1.17f,.21f)[i],Hexagon(.97f,.17f)[i],Hexagon(.91f,-.05f)[i],Hexagon(.99f,-.19f)[i]];TwoSolid(f,gate,"Black bar",[Cut(a),Cut(b)],TwoInk,Surface.Masonry);
            TwoShard(f,gate,"Gate stone",Hexagon(1.03f,.19f)[k],Hexagon(1.43f,.23f)[k],.131f,5,TwoVenom,Surface.Mint,.5f,0);
        }
        var sky=On(f.Hub("Sky",default),gate);sky.Animate=(p,t)=>p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.291f,.443f)*(1-Ease(t,1.983f,2.151f)));
        TwoCut(f,sky,"Sky pane",Enumerable.Range(0,6).Select(k=>gx*(.93f*MathF.Cos(k*1.0472f+.5236f))+gz*(.93f*MathF.Sin(k*1.0472f+.5236f))).ToArray(),look*.043f,TwoSmoke,Surface.Mint,.03f);
        for(int k=0;k<3;k++){
            int n=k,cnt=c.Marks.Length;float lag=.027f*k,go=.431f+.053f*k;
            Vector3 Over(int which)=>HcChest(c,c.Marks[which%cnt])+face*.41f+SZ*(.13f+.21f*(k-1));
            var one=Over(k);var two=Over(k+1);var out1=gateAt+look*.2f;var ready=gateAt+d*1.03f+side*(1.03f*(k-1))+SZ*(.71f+.23f*(k%2));var far=(one+two)*.5f+d*1.57f+SZ*(.87f+.17f*k)+side*.4f*(k-1);var back=gateAt+d*1.3f+SZ*(1.1f-.23f*k);
            Vector3 Fly(float t){
                if(t<.787f)return out1.Lerp(ready,Ease(t,go,.751f))+SZ*.05f*MathF.Sin(t*17+n);
                if(t<1.05f){float u=(t-.787f)/.263f;return ready.Lerp(one,u*u)+SZ*(.47f*Crest(u));}
                if(t<1.27f){float u=(t-1.05f)/.22f;return one.Lerp(far,u).Lerp(far.Lerp(two,u),u);}
                if(t<1.691f){float u=(t-1.27f)/.421f;return two.Lerp(two-d*.9f+SZ*1.2f,u).Lerp((two-d*.9f+SZ*1.2f).Lerp(back,u),u);}
                return back.Lerp(out1-look*.17f,Ease(t,1.691f,1.931f+lag));
            }
            var drone=f.Hub("Drone",default);drone.StartAt=go;SpUntil(drone,1.937f+lag,0);
            drone.Animate=(p,t)=>{t+=go;var at=Fly(t);var way=Fly(t+.021f)-Fly(t-.021f);if(way.LengthSquared()<1e-5f)way=d;way=way.Normalized();p.Node.Position=at;
                p.Node.Basis=HcTurnTo(SX,way);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,go,go+.147f)*(1-.8f*Ease(t,1.831f,1.931f+lag)));};
            TwoSolid(f,drone,"Smoke tail",[TwoRing(-SX*.93f,SY,SZ,.03f,.03f,10),TwoRing(-SX*.71f-SZ*.03f,SY,SZ,.171f,.171f,10),TwoRing(-SX*.43f,SY,SZ,.247f,.247f,10),TwoRing(-SX*.17f+SZ*.03f,SY,SZ,.171f,.171f,10),TwoRing(-SX*.05f+SZ*.03f,SY,SZ,.07f,.07f,10)],TwoSmoke,Surface.Mint,true);
            TwoSolid(f,drone,"Smoke chest",[TwoRing(-SX*.05f+SZ*.03f,SY,SZ,.07f,.07f,10),TwoRing(SX*.13f+SZ*.05f,SY,SZ,.211f,.223f,10),TwoRing(SX*.31f+SZ*.03f,SY,SZ,.13f,.14f,10)],TwoSmoke,Surface.Mint,true);
            On(f.Ovoid("Smoke head",SX*.43f,SX,.29f,.27f,TwoSmoke,Surface.Mint),drone);
            foreach(int s in new[]{-1,1}){
                On(f.Ovoid("Lit eye",SX*.49f+SY*s*.11f+SZ*.05f,SX,.11f,.17f,TwoVenom,Surface.Mint),drone);
                TwoPart(f,drone,"Smoke jaw",[SX*.51f+SY*s*.09f-SZ*.05f,SX*.71f+SY*s*.13f-SZ*.09f,SX*.83f+SY*s*.03f-SZ*.11f],SZ,'F',.057f,TwoSmoke,Surface.Mint);
                for(int j=0;j<2;j++){
                    var wing=On(f.Hub("Wing root",default),drone);float set=.41f+.53f*j;wing.Animate=(p,t)=>{p.Node.Position=SX*(.17f-.13f*j)+SY*s*.09f+SZ*.19f;p.Node.Basis=new Basis(SX,s*(.41f+.53f*MathF.Sin(t*61+j*1.9f)));};
                    var o=(SY*s*MathF.Cos(set)-SX*MathF.Sin(set));var w=SZ.Cross(o)*s;float len=1.03f-.27f*j;
                    TwoCut(f,wing,"Lattice wing",[default,o*len*.35f+w*.13f,o*len*.8f+w*.15f,o*len+w*.03f,o*len*.83f-w*.13f,o*len*.3f-w*.09f],SZ*.013f,TwoSmoke,Surface.Mint,.01f);
                }
            }
            TwoShard(f,drone,"Lit sting",-SX*.89f,-SX*1.43f,.071f,5,TwoVenom,Surface.Mint,.3f,0);
            for(int j=0;j<9;j++){float at=.831f+.079f*j;Brief(f.Light("Wake",Fly(at),.67f,TwoSmoke,Surface.Smoke,.57f),at+.01f,.337f,.27f);}
        }
        foreach(int m in c.Marks){
            var q=HcChest(c,m);
            for(int h=0;h<2;h++){float at=h==0?1.05f:1.27f;FuryReaction(c,m,at,.041f);HcBurst(c,HcWorld(m),at,2.5f,7);Brief(f.Light("Sting",q+face*.4f,2.27f,h==0?TwoSmoke:TwoVenom,Surface.Starburst,.87f),at-.027f,.211f,.3f);Slivers(f,q,x,1.1f,5,TwoHex,at+.007f,.09f);}
        }
        TwoCoat(f,"two_smokedrone",p=>p.Name.StartsWith("Smoke ")&&p.Parent?.Name=="Drone"?0:p.Name=="Lattice wing"?1:p.Name=="Sky pane"?2:p.Name=="Black bar"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("beat",.5f+.5f*MathF.Sin(t*31));s.SetShaderParameter("spent",Ease(t,1.283f,1.531f));
        });
        TwoStrip(f);
        return .787f;
    }

    // ── Hot Needle. A needle at white heat goes through the foe, round it and out. The thread behind it is drawn tight.
    float TwoWhiteNeedle(Casting c)
    {
        c.Beats(.731f,1.021f,1.697f,2.831f);
        var f=DrillFloor(c,2.831f);int m=c.Marks[0],own=c.Who.Id;bool held=!TwoStudy!.Miss;
        var d=TwoToward(c);var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m)+SZ*.09f;var home=HcChest(c,own);var body=TwoBody(c);
        SocketLight(f,TwoPalm(c),.283f,.831f,TwoWhiteHeat);
        // One line for needle and thread: in from the left, through, behind, round the front and away.
        var line=TwoSmooth(54,q-x*1.71f+face*.93f+SZ*.83f,q-x*.91f+face*.47f+SZ*.37f,q,q+x*1.17f-face*.41f-SZ*.17f,q+x*.71f-face*1.07f+SZ*.11f,q-x*.67f-face*.83f+SZ*.27f,q-x*.93f+face*.31f+SZ*.07f,q+face*.89f-SZ*.17f,q+x*1.03f+face*.61f+SZ*.41f,q+x*1.71f+face*.43f+SZ*1.51f);
        const float through=2/9f;
        float Lead(float t)=>t<1.2f?through*MathF.Pow(Math.Clamp((t-1.021f)/.179f,0,1),1.7f):Mathf.Lerp(through,1f,Ease(t,1.2f,1.531f));
        Vector3 On1(float u){u=Math.Clamp(u,0,1)*(line.Length-1);int i=Math.Min((int)u,line.Length-2);return line[i].Lerp(line[i+1],u-i);}
        var needle=f.Hub("Needle",default);SpUntil(needle,1.813f,0);
        needle.Animate=(p,t)=>{
            float u=Lead(t);var at=On1(u);var way=(On1(u+.02f)-On1(u-.02f)).Normalized();if(u>=.98f)way=(line[^1]-line[^4]).Normalized();
            // It is drawn out of the wasp and swings to the start of its line.
            if(t<1.021f)at=(body()+SZ*.81f-d*.2f).Lerp(at,Ease(t,.691f,1.011f));
            p.Node.Position=at+way*(1.9f*MathF.Pow(Math.Max(0,t-1.531f),2)*9);p.Node.Basis=HcTurnTo(SX,way)*new Basis(SX,t*9);
            p.Node.Scale=new Vector3(Math.Max(.001f,Ease(t,.337f,.731f)),1,1)*(1-.0f*t);
        };
        TwoSolid(f,needle,"White needle",[TwoRing(-SX*1.51f,SY,SZ,.07f,.05f,8),TwoRing(-SX*1.17f,SY,SZ,.13f,.07f,8),TwoRing(-SX*.61f,SY,SZ,.111f,.111f,8),TwoRing(SX*.17f,SY,SZ,.093f,.093f,8),TwoRing(SX*.71f,SY,SZ,.011f,.011f,8)],TwoWhiteHeat,Surface.Mint);
        var eye=On(f.Add("Needle eye",Shape.Torus,-SX*1.67f,.41f,.41f,TwoWhiteHeat,Surface.Mint,Aim(SY)),needle);eye.Thickness=.27f;eye.Segments=20;
        var loop=f.Hub("Loop",q);loop.StartAt=1.031f;
        loop.Animate=(p,t)=>{t+=1.031f;float pull=held?1-.51f*Ease(t,1.531f,1.607f)+.07f*Ease(t,1.607f,1.731f):1;p.Node.Position=q-(held?default:SZ*1.7f*MathF.Pow(Math.Max(0,t-1.571f),2)*3);p.Node.Scale=Vector3.One*pull;};
        SpUntil(TwoPart(f,loop,"Venom thread",line,SZ,'V',.109f,TwoVenom,Surface.Mint),held?2.413f:1.971f,0);
        FuryReaction(c,m,1.2f,.083f);HcBurst(c,HcWorld(m),1.2f,4.1f,12);Quake(c,1.2f,.041f,.13f);
        Brief(f.Light("Pierced",q+face*.5f,3.31f,TwoHotGold,Surface.Starburst,.89f),1.171f,.247f,.3f);
        Slivers(f,q+x*.3f,x,1.97f,15,TwoWhiteHeat,1.207f,.13f);
        if(held){
            FuryReaction(c,m,1.6f,.031f);Brief(f.Light("Drawn tight",q+face*.6f,2.11f,TwoVenom,Surface.Starburst,.81f),1.587f,.211f,.3f);
            // The poison took, so the thread pays back along the way it came.
            for(int k=0;k<5;k++){float go=1.657f+.037f*k;var bead=f.Ovoid("Paid bead",q,d,.211f,.29f,TwoVenom.Lightened(.3f),Surface.Mint);bead.StartAt=go;SpUntil(bead,go+.401f,0);bead.Animate=(p,t)=>{float u=Ease(t,0,.397f);p.Node.Position=q.Lerp(home,u)+SZ*(.71f*Crest(u));};}
        }else Slivers(f,q+SZ*.2f,x,1.7f,13,TwoDeadThread,1.571f,.11f);
        TwoCoat(f,"two_hotneedle",p=>p.Name is "White needle" or "Needle eye"?0:p.Name=="Venom thread"?1:-1,(p,s,t)=>{
            s.SetShaderParameter("heat",.27f+.83f*Ease(t,.517f,.997f)-.47f*Ease(t,1.283f,1.771f));
            s.SetShaderParameter("run",Lead(t));s.SetShaderParameter("tail",held?1.02f*Ease(t,2.017f,2.397f):0);s.SetShaderParameter("cold",held?0:Ease(t,1.471f,1.613f));
        });
        TwoStrip(f);
        return 1.021f;
    }

    // ── Last Sting. A barbed sting of still water with a heart in it. It drinks the poison on the foe and breaks off there.
    float TwoWaterSting(Casting c)
    {
        c.Beats(.763f,1.027f,1.877f,2.943f);
        var f=DrillFloor(c,2.943f);int m=c.Marks[0],own=c.Who.Id;bool fed=!TwoStudy!.Off,kill=TwoStudy!.Awake;
        var d=TwoToward(c);var side=SZ.Cross(d);var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);var body=TwoBody(c);
        SocketLight(f,TwoPalm(c),.283f,.697f,TwoCold);float big=fed?1.37f:.87f;
        var into=(-x*.79f-SZ*.41f-face*.29f).Normalized();var u0=into.Cross(SZ).Normalized();var v0=u0.Cross(into);
        var sting=f.Hub("Sting",default);SpUntil(sting,kill?1.971f:2.117f,0);
        sting.Animate=(p,t)=>{
            var ready=q-into*2.31f+SZ*.37f;var at=(body()+SZ*.9f).Lerp(ready,Ease(t,.531f,.913f));at-=into*.47f*Ease(t,.937f,1.087f);
            p.Node.Position=at.Lerp(q+into*.23f,MathF.Pow(Math.Clamp((t-1.091f)/.109f,0,1),2));
            float grow=Ease(t,.301f,.577f)*(.67f+(big-.67f)*Ease(t,.571f,1.017f));p.Node.Scale=Vector3.One*Math.Max(.001f,grow);p.Node.Basis=new Basis(into,2.1f*(1-Ease(t,.301f,1.2f)));
        };
        TwoSolid(f,sting,"Water sting",[TwoRing(-into*1.21f,u0,v0,.09f,.09f,8),TwoRing(-into*1.03f,u0,v0,.21f,.21f,8),TwoRing(-into*.53f,u0,v0,.171f,.171f,8),TwoRing(into*.07f,u0,v0,.101f,.101f,8),TwoRing(into*.83f,u0,v0,.007f,.007f,8)],TwoCold,Surface.Mint);
        for(int k=0;k<9;k++){
            float a=k*2.0944f+.35f*(k/3);var w=u0*MathF.Cos(a)+v0*MathF.Sin(a);var root=into*(.31f-.41f*(k/3))+w*(.05f+.05f*(k/3));
            TwoPart(f,sting,"Water barb",[root,root+w*.23f-into*.13f,root+w*.37f-into*.47f],w.Cross(into),'F',.087f,TwoCold,Surface.Mint);
        }
        var heart=On(f.Hub("Heart seat",default),sting);float[] beats=[1.35f,1.55f,1.73f];
        float Pulse(float t)=>beats.Sum(b=>Crest((t-b)/.137f));heart.Animate=(p,t)=>{p.Node.Position=-into*1.37f;p.Node.Scale=Vector3.One*(1+.31f*Pulse(t)-.17f*Ease(t,1.3f,1.8f));};
        TwoSolid(f,heart,"Heart sac",[TwoRing(-into*.47f,u0,v0,.05f,.05f,12),TwoRing(-into*.33f,u0,v0,.251f,.251f,12),TwoRing(-into*.07f,u0,v0,.371f,.371f,12),TwoRing(into*.17f,u0,v0,.231f,.231f,12),TwoRing(into*.27f,u0,v0,.11f,.11f,12)],TwoCold,Surface.Mint,true);
        if(fed){
            // Poison already in the foe is called out of it into the point.
            for(int k=0;k<9;k++){
                float go=.517f+.047f*k;var a0=q+x*(.31f*((k%3)-1))+SZ*(.41f-.23f*(k%4))+face*.3f;var drop=f.Ovoid("Called poison",a0,SZ,.147f,.23f,TwoVenom,Surface.Mint);drop.StartAt=go;SpUntil(drop,go+.297f,0);
                drop.Animate=(p,t)=>{float u=Ease(t,0,.291f);p.Node.Position=a0.Lerp(q-into*1.9f+SZ*.37f,u)+SZ*.41f*Crest(u);};
            }
        }
        FuryReaction(c,m,1.2f,fed?.113f:.077f);HcBurst(c,HcWorld(m),1.2f,fed?5.1f:3.9f,fed?16:11);Quake(c,1.2f,fed?.081f:.047f,.19f);
        Brief(f.Light("Stung",q+face*.6f,fed?4.3f:3.1f,fed?TwoVenom:TwoCold,Surface.Starburst,.89f),1.169f,.263f,.3f);
        Slivers(f,q-into*.3f,x,1.97f,fed?17:10,TwoCold,1.207f,.14f);
        foreach(float b in beats)Brief(f.Light("Heartbeat",q-into*1.4f,1.41f,fed?TwoVenom:TwoCold,Surface.Corona,.61f),b,.197f,.3f);
        if(kill){var fall=Figures[m].CreateTween();fall.TweenInterval(c.Clock.Real(1.571f));fall.TweenCallback(Callable.From(()=>Play(m,"Death",1.917f,.047f)));}
        // The heart stops, the sting cracks and its pieces run into one lit crack in the lawn.
        float over=kill?1.967f:2.113f;
        TwoGround(f,"two_ground_hive",3,foot+x*.53f+face*.47f,1.37f,1.03f,x,over-.283f,2.797f,TwoCold,TwoCream,5);
        for(int k=0;k<11;k++){
            float z=-1.5f+.19f*k;var a0=q+into*(.23f+z*big);var land=(foot+x*(.53f+.83f*MathF.Sin(k*2.1f)*.7f)+face*(.47f+.51f*MathF.Cos(k*1.7f))) with{Z=-.31f};int n=k;
            var bit=f.Hub("Broken",default);bit.StartAt=over;SpUntil(bit,over+.413f+.013f*k,0);bit.Animate=(p,t)=>{float u=Math.Clamp(t/(.407f+.013f*n),0,1);p.Node.Position=a0.Lerp(land,u)+SZ*(.67f*Crest(u)-.31f*u*u);p.Node.Basis=new Basis((face+x*(n%3-1)).Normalized(),t*7);};
            TwoShard(f,bit,"Water piece",-into*.23f,into*.31f,.13f*big*(1-.05f*k),5,TwoCold,Surface.Mint,.5f,.3f);
        }
        if(kill){
            // The debt is paid. One burden comes off the wasp.
            var crown=HcCrown(c,own)+SZ*1.03f;
            foreach(int s in new[]{-1,1}){var half=f.Hub("Lifted burden",default);half.StartAt=2.017f;SpUntil(half,2.437f,0);half.Animate=(p,t)=>{float u=t/.417f;p.Node.Position=crown+x*s*.9f*u+SZ*(1.1f*u);p.Node.Basis=new Basis(face,-s*2.3f*u).Scaled(Vector3.One*(1-.7f*u));};TwoShard(f,half,"Burden half",-SZ*.43f,SZ*.37f,.17f,5,TwoHarm,Surface.Mint);}
            Brief(f.Light("Freed",HcChest(c,own),2.07f,TwoCold,Surface.Corona,.71f),2.011f,.371f,.3f);
        }
        TwoCoat(f,"two_laststing",p=>p.Name is "Water sting" or "Water barb" or "Water piece"?0:p.Name=="Heart sac"?1:-1,(p,s,t)=>{
            s.SetShaderParameter("drink",fed?Ease(t,.637f,1.027f)*(1-.7f*Ease(t,1.351f,1.831f)):0);s.SetShaderParameter("beat",Pulse(t));s.SetShaderParameter("crack",Ease(t,over-.257f,over));
        });
        TwoStrip(f);
        return 1.027f;
    }

    // ── Quick Wings. Four window glass wings open behind the wasp, leave it and skim the whole line, and come back full.
    float TwoWindowWings(Casting c)
    {
        c.Beats(.813f,1.217f,2.031f,3.061f);
        var f=DrillFloor(c,3.061f);int own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var home=HcChest(c,own);
        var goal=c.Marks.Select(m=>HcChest(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var d=((goal-home) with{Z=0}).Normalized();var side=SZ.Cross(d);
        SocketLight(f,TwoPalm(c),.007f,.401f,TwoPane);
        Vector3 Fly(float t){
            var rest=home+SZ*.83f-d*.17f;var over=goal+SZ*.71f;var past=goal+d*2.03f+SZ*1.87f;
            if(t<1.217f)return rest-d*.31f*Ease(t,.971f,1.217f);
            if(t<1.6f){float u=(t-1.217f)/.383f;return (rest-d*.31f).Lerp(over,u*u*(1.4f-.4f*u))+SZ*(.61f*Crest(u));}
            if(t<1.891f){float u=(t-1.6f)/.291f;return over.Lerp(past,Ease(u,0,1));}
            return past.Lerp(rest,Ease(t,1.891f,2.303f))+SZ*(1.31f*Crest(Ease(t,1.891f,2.303f)));
        }
        var pair=f.Hub("Wing pair",default);SpUntil(pair,2.713f,0);
        pair.Animate=(p,t)=>{float turn=Ease(t,1.217f,1.411f)*(1-Ease(t,2.111f,2.317f));p.Node.Position=Fly(t);p.Node.Basis=new Basis(side,1.17f*turn-.37f*Crest((t-1.6f)/.4f))*new Basis(SZ,Mathf.Tau*Ease(t,1.871f,2.293f));};
        for(int s=-1;s<=1;s+=2)for(int j=0;j<2;j++){
            // A wing is cut from one sheet. The hinge lies along the body.
            float len=j==0?2.71f:1.83f,wide=j==0?.67f:.51f,set=j==0?.51f:-.21f;var o=(side*s*MathF.Cos(set)+SZ*MathF.Sin(set)).Normalized();var w=(SZ*MathF.Cos(set)-side*s*MathF.Sin(set)).Normalized();
            var hinge=On(f.Hub("Wing hinge",default),pair);int hs=s,hj=j;
            hinge.Animate=(p,t)=>{
                float open=Ease(t,.231f+.083f*hj,.697f+.083f*hj)*(1-Ease(t,2.351f+.041f*hj,2.671f));float beat=.41f*MathF.Sin(t*9.3f+hj*.7f)*Ease(t,1.217f,1.337f)*(1-Ease(t,2.217f,2.371f))+.61f*Crest((t-1.047f)/.29f);
                p.Node.Position=side*hs*.11f-SZ*.21f*hj;p.Node.Basis=new Basis(SZ,hs*(1.47f*(1-open)+beat));p.Node.Scale=Vector3.One*Math.Max(.001f,.13f*Ease(t,.053f,.171f)+.87f*open);
            };
            var rim=new List<Vector3>();
            for(int k=0;k<=9;k++){float u=k/9f;rim.Add(o*len*(.05f+.95f*u)+w*wide*(.13f+.87f*MathF.Pow(MathF.Sin(MathF.PI*Math.Min(.93f,.13f+.67f*u)),.8f))*.47f);}
            for(int k=9;k>=0;k--){float u=k/9f;rim.Add(o*len*(.05f+.93f*u)-w*wide*(.09f+.91f*MathF.Sin(MathF.PI*Math.Min(.97f,.05f+.77f*u)))*.83f);}
            TwoCut(f,hinge,"Window wing",rim.ToArray(),d*.047f,TwoPane,Surface.Mint,.03f);
            TwoPart(f,hinge,"Lead rib",TwoSmooth(10,default,o*len*.5f+w*wide*.43f,o*len*.93f+w*wide*.21f,o*len*1.01f-w*wide*.03f),d,'V',.071f,TwoInk,Surface.Bronze);
        }
        TwoSolid(f,pair,"Wing keel",[TwoRing(-SZ*.51f,side,d,.05f,.05f,8),TwoRing(-SZ*.23f,side,d,.171f,.151f,8),TwoRing(SZ*.17f,side,d,.191f,.171f,8),TwoRing(SZ*.47f,side,d,.03f,.03f,8)],TwoGold,Surface.Bronze);
        foreach(int m in c.Marks){
            var q=HcChest(c,m);FuryReaction(c,m,1.6f,.061f);HcBurst(c,HcWorld(m),1.6f,3.3f,10);
            Brief(f.Light("Skimmed",q+SZ*.31f+face*.4f,2.91f,TwoPane,Surface.Starburst,.87f),1.571f,.243f,.3f);Slivers(f,q+SZ*.3f,side,1.63f,9,TwoPane,1.607f,.13f);
            TwoDrawn(f,c,m,1.6f,.6f,.5f,TwoTide,()=>Fly(1.93f),.337f);
        }
        Brief(f.Light("Time home",home,1.97f,TwoTide,Surface.Corona,.71f),2.289f,.313f,.3f);
        TwoCoat(f,"two_waspwing",p=>p.Name=="Window wing"?0:-1,(p,s,t)=>{
            s.SetShaderParameter("dawn",1.4f*Ease(t,.397f,1.063f));s.SetShaderParameter("full",Ease(t,1.631f,1.913f)*(1-Ease(t,2.317f,2.571f)));
        });
        TwoStrip(f);
        return 1.217f;
    }

    // ── Nest Signal. An ally poisons a foe and the hive sees it. Cells light from the door to the lamp and the lamp strikes.
    float TwoWaxBeacon(Casting c)
    {
        c.Beats(.837f,1.291f,2.053f,3.097f);
        var f=DrillFloor(c,3.097f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var home=HcFoot(c,own);
        var d=((HcFoot(c,m)-home) with{Z=0}).Normalized();var side=SZ.Cross(d);var seat=home+d*2.03f+side*1.27f;seat.Z=0;
        // The ally's part comes first. Its venom lands and the foe carries the mark before the hive answers.
        int ally=TwoStudy!.Team.First(i=>i!=own);var hand=HcChest(c,ally);
        var glob=f.Hub("Ally venom",default);glob.StartAt=.031f;SpUntil(glob,.427f,0);glob.Animate=(p,t)=>{float u=Math.Clamp(t/.393f,0,1);p.Node.Position=hand.Lerp(q,u)+SZ*(.83f*Crest(u));p.Node.Basis=new Basis(x,t*11);p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,0,.083f));};
        TwoShard(f,glob,"Venom drop",-SZ*.29f,SZ*.31f,.187f,7,TwoVenom,Surface.Mint,.4f);
        Brief(f.Light("Ally strikes",q+face*.3f,1.67f,TwoVenom,Surface.Starburst,.83f),.411f,.213f,.3f);FuryReaction(c,m,.427f,.023f);
        TwoGround(f,"two_ground_hive",1,seat,1.61f,1.61f,x,.073f,2.973f,TwoHiveAmber,TwoHotGold,8);
        var hive=f.Hub("Hive",default);hive.Animate=(p,t)=>{p.Node.Position=seat-SZ*(4.03f*(1-Ease(t,.167f,.683f))+4.17f*Ease(t,2.347f,2.807f));};
        // Eight coils of wax rope, each one narrower than the last.
        var rings=new List<Vector3[]>();float[] wide=[1.07f,1.09f,1.05f,.97f,.85f,.69f,.51f];
        for(int k=0;k<7;k++){float z=.31f*k;rings.Add(TwoRing(SZ*(z-.02f),x,face,wide[k]*.89f,wide[k]*.89f,20));rings.Add(TwoRing(SZ*(z+.09f),x,face,wide[k],wide[k],20));rings.Add(TwoRing(SZ*(z+.21f),x,face,wide[k],wide[k],20));}
        rings.Insert(0,TwoRing(-SZ*.4f,x,face,1.0f,1.0f,20));rings.Add(TwoRing(SZ*2.17f,x,face,.37f,.37f,20));
        TwoSolid(f,hive,"Wax coil",rings.ToArray(),TwoWax,Surface.Bark,true);
        TwoCut(f,hive,"Cell door",Enumerable.Range(0,6).Select(k=>face*1.05f+SZ*.41f+x*(.33f*MathF.Cos(k*1.0472f+.5236f))+SZ*(.41f*MathF.Sin(k*1.0472f+.5236f))).ToArray(),face*.11f,TwoHotGold,Surface.Mint,.05f);
        for(int k=0;k<11;k++){
            float a=.37f+k*1.13f,z=.775f+.31f*(k/3),r=wide[2+k/3]+.01f;var w=(x*MathF.Cos(a)+face*MathF.Sin(a));if(w.Dot(face)<-.3f)continue;var e=SZ.Cross(w);
            TwoCut(f,hive,"Cell pane",Enumerable.Range(0,6).Select(i=>w*r+SZ*z+e*(.127f*MathF.Cos(i*1.0472f))+SZ*(.127f*MathF.Sin(i*1.0472f))).ToArray(),w*.07f,TwoHotGold,Surface.Mint,.03f);
        }
        // The lamp room: a six sided prism under a small roof.
        TwoSolid(f,hive,"Lamp glass",[TwoRing(SZ*2.23f,x,face,.27f,.27f,6),TwoRing(SZ*2.31f,x,face,.33f,.33f,6),TwoRing(SZ*2.73f,x,face,.33f,.33f,6),TwoRing(SZ*2.81f,x,face,.27f,.27f,6)],TwoHotGold,Surface.Mint);
        TwoSolid(f,hive,"Wax roof",[TwoRing(SZ*2.79f,x,face,.53f,.53f,12),TwoRing(SZ*2.87f,x,face,.51f,.51f,12),TwoRing(SZ*3.11f,x,face,.27f,.27f,12),TwoRing(SZ*3.37f,x,face,.04f,.04f,12)],TwoWax,Surface.Bark);
        var lamp=seat+SZ*2.52f;
        // The call for help goes from the foe to the door of the hive.
        for(int k=0;k<3;k++){float go=.531f+.057f*k;var call=f.Ovoid("Call",q,SZ,.23f-.04f*k,.23f-.04f*k,TwoVenom.Lightened(.4f),Surface.Mint);call.StartAt=go;SpUntil(call,go+.311f,0);call.Animate=(p,t)=>{float u=Ease(t,0,.307f);p.Node.Position=q.Lerp(seat+face*1.05f+SZ*.41f,u)+SZ*(1.13f*Crest(u));};}
        // The beam swings from the camera side onto the foe and stays on it.
        var aim=(q-lamp).Normalized();float far=q.DistanceTo(lamp);var beam=f.Hub("Beam",default);beam.StartAt=1.217f;SpUntil(beam,1.771f,0);
        beam.Animate=(p,t)=>{t+=1.217f;p.Node.Position=lamp;p.Node.Basis=new Basis(SZ,-1.37f*(1-Ease(t,1.217f,1.443f)))*HcTurnTo(SX,aim);p.Node.Scale=new Vector3(Math.Max(.001f,Ease(t,1.217f,1.303f)*(1-Ease(t,1.631f,1.767f))),1,1);};
        On(f.Streak("Lamp beam",SX*.3f,SX*far,1.13f,TwoHotGold,.71f,Surface.Wake),beam);On(f.Streak("Lamp core",SX*.3f,SX*far,.41f,TwoCream,.83f,Surface.Wake),beam);
        for(int k=1;k<9;k++){var glow=f.Light("Beam glow",default,.51f+.07f*k,TwoHotGold,Surface.Corona,.47f);On(glow,beam);glow.Animate=(p,t)=>p.Node.Position=SX*far*((k0(k)+t*.9f)%1f);}
        static float k0(int k)=>k/9f;
        var bolt=f.Hub("Lamp bolt",default);bolt.StartAt=1.441f;SpUntil(bolt,1.603f,0);bolt.Animate=(p,t)=>{p.Node.Position=lamp.Lerp(q,MathF.Pow(Math.Clamp(t/.159f,0,1),1.4f));p.Node.Basis=HcTurnTo(SX,aim)*new Basis(SX,t*31);};
        TwoSolid(f,bolt,"Lamp glass",[TwoRing(-SX*.71f,SY,SZ,.03f,.03f,6),TwoRing(-SX*.31f,SY,SZ,.27f,.27f,6),TwoRing(SX*.13f,SY,SZ,.31f,.31f,6),TwoRing(SX*.73f,SY,SZ,.01f,.01f,6)],TwoHotGold,Surface.Mint);
        FuryReaction(c,m,1.6f,.071f);HcBurst(c,HcWorld(m),1.6f,3.9f,13);Quake(c,1.6f,.043f,.15f);
        Brief(f.Light("Answered",q+face*.4f,3.43f,TwoHotGold,Surface.Starburst,.89f),1.571f,.257f,.3f);Slivers(f,q,x,1.83f,14,TwoHotGold,1.607f,.14f);
        var chest=HcChest(c,own);
        for(int k=0;k<4;k++){float go=1.703f+.037f*k;var bead=f.Ovoid("Thanks",lamp,SZ,.23f,.23f,TwoTide.Lightened(.2f),Surface.Mint);bead.StartAt=go;SpUntil(bead,go+.287f,0);bead.Animate=(p,t)=>{float u=Ease(t,0,.283f);p.Node.Position=lamp.Lerp(chest,u)+SZ*(.37f*Crest(u));};}
        TwoCoat(f,"two_skep",p=>p.Name.StartsWith("Wax ")?0:p.Name.StartsWith("Cell ")?1:p.Name=="Lamp glass"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("lit",Ease(t,.837f,1.217f)*(1-Ease(t,2.011f,2.347f)));s.SetShaderParameter("lamp",Ease(t,1.171f,1.291f)*(1-Ease(t,1.913f,2.231f)));
        });
        TwoStrip(f);
        return 1.291f;
    }

    // ── Queen's Mark. The mother of the hive sits up out of a royal cell, lays one hand on the foe and leaves her seal.
    float TwoCellQueen(Casting c)
    {
        c.Beats(.917f,1.273f,2.137f,3.171f);
        var f=DrillFloor(c,3.171f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var q=HcChest(c,m);
        var seat=foot-x*2.17f-face*.31f;seat.Z=0;
        SocketLight(f,TwoPalm(c),.007f,.391f,TwoRoyal);DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.16f,seat+SZ*.16f,x*.53f,TwoRoyal,.133f,.241f,.93f);
        TwoGround(f,"two_ground_hive",2,seat,1.83f,1.83f,x,.317f,3.061f,TwoRoyal,TwoHotGold,9);
        // She faces the foe, turned a little to the camera.
        var fore=(x*.79f+face*.61f).Normalized();var wide=SZ.Cross(fore);Vector3 V(float a,float up,float b)=>fore*a+SZ*up+wide*b;
        var queen=f.Hub("Queen",default);
        queen.Animate=(p,t)=>{p.Node.Position=seat-SZ*(4.31f*(1-Ease(t,.437f,.989f))+4.47f*Ease(t,2.407f,2.917f));p.Node.Basis=new Basis(wide,.05f*MathF.Sin(t*2.7f)+.17f*Ease(t,1.273f,1.6f)*(1-Ease(t,1.871f,2.207f))-.11f*Crest((t-1.27f)/.3f));};
        // Body: a long banded gown of plates, a waist, a chest.
        Vector3[] Hoop(float a,float up,float rx,float ry)=>TwoRing(V(a,up,0),fore,wide,rx,ry,14);
        TwoSolid(f,queen,"Plate gown",[Hoop(-.53f,-.4f,.71f,.71f),Hoop(-.47f,.17f,.79f,.77f),Hoop(-.41f,.47f,.67f,.67f),Hoop(-.37f,.53f,.73f,.71f),Hoop(-.29f,.91f,.57f,.57f),Hoop(-.25f,.97f,.61f,.6f),Hoop(-.17f,1.31f,.41f,.41f),Hoop(-.13f,1.37f,.43f,.43f),Hoop(-.05f,1.67f,.21f,.21f),Hoop(0,1.79f,.13f,.13f)],TwoRoyal,Surface.Mint,true);
        TwoSolid(f,queen,"Plate chest",[Hoop(0,1.77f,.13f,.13f),Hoop(.03f,1.97f,.31f,.37f),Hoop(.07f,2.21f,.36f,.43f),Hoop(.09f,2.41f,.23f,.27f),Hoop(.11f,2.51f,.11f,.11f)],TwoRoyal,Surface.Mint,true);
        TwoSolid(f,queen,"Plate head",[TwoRing(V(.05f,2.53f,0),fore,wide,.09f,.11f,12),TwoRing(V(.17f,2.67f,0),fore,wide,.25f,.23f,12),TwoRing(V(.19f,2.87f,0),fore,wide,.29f,.31f,12),TwoRing(V(.13f,3.05f,0),fore,wide,.23f,.25f,12),TwoRing(V(.09f,3.13f,0),fore,wide,.07f,.07f,12)],TwoRoyal,Surface.Mint,true);
        foreach(int s in new[]{-1,1}){
            On(f.Ovoid("Royal eye",V(.33f,2.83f,.19f*s),V(.5f,.3f,0).Normalized(),.35f,.23f,TwoHotGold,Surface.Mint),queen);
            TwoPart(f,queen,"Plate jaw",[V(.33f,2.65f,.11f*s),V(.51f,2.55f,.13f*s),V(.57f,2.41f,.03f*s)],wide,'F',.073f,TwoRoyal,Surface.Mint);
            TwoPart(f,queen,"Crown feeler",TwoSmooth(9,V(.23f,3.05f,.11f*s),V(.47f,3.41f,.23f*s),V(.91f,3.47f,.37f*s),V(1.17f,3.23f,.43f*s)),wide,'V',.037f,TwoGold,Surface.Bronze);
            // Wings worn as a robe.
            for(int j=0;j<2;j++){
                var wing=On(f.Hub("Robe hinge",default),queen);wing.Animate=(p,t)=>{p.Node.Position=V(-.11f,2.31f,.27f*s);p.Node.Basis=new Basis(SZ,s*(.11f+.47f*Ease(t,.997f,1.273f)*(1-Ease(t,2.091f,2.371f))+.04f*MathF.Sin(t*5+j)));};
                var o=(V(-.71f-.21f*j,-.83f+.27f*j,.29f*s)).Normalized();var w=wide.Cross(o).Normalized();float len=2.27f-.31f*j;
                TwoCut(f,wing,"Robe wing",[default,o*len*.3f+w*.27f,o*len*.7f+w*.41f,o*len+w*.17f,o*len*.97f-w*.13f,o*len*.6f-w*.21f,o*len*.2f-w*.09f],wide*.027f,TwoRoyal,Surface.Mint,.02f);
            }
            // The resting arm is folded over the gown.
            if(s>0){TwoPart(f,queen,"Plate arm",[V(.11f,2.27f,.37f),V(.31f,1.83f,.53f),V(.47f,1.61f,.31f)],wide,'V',.083f,TwoRoyal,Surface.Mint);TwoPart(f,queen,"Plate arm",[V(.47f,1.61f,.31f),V(.53f,1.63f,.05f),V(.51f,1.71f,-.13f)],SZ,'F',.071f,TwoRoyal,Surface.Mint);}
        }
        for(int k=0;k<7;k++){float a=k*Mathf.Tau/7;var w=fore*MathF.Cos(a)+wide*MathF.Sin(a);var root=V(.11f,3.05f,0)+w*.21f;TwoShard(f,queen,"Crown point",root,root+w*.17f+SZ*(k==0?.67f:.41f),.077f,5,TwoGold,Surface.Bronze,.3f,.1f);}
        // The reaching arm is measured from her shoulder to the chest of the foe.
        var shoulder=V(.13f,2.27f,-.33f);var reach=q-face*.0f+SZ*.09f-(seat+shoulder);float half=reach.Length()*.5f;var arm=On(f.Hub("Reach shoulder",default),queen);var dirn=reach.Normalized();
        arm.Animate=(p,t)=>{p.Node.Position=shoulder;p.Node.Basis=new Basis(wide,-1.31f*(1-Ease(t,1.273f,1.6f)*(1-Ease(t,1.913f,2.191f)))*-1);};
        TwoPart(f,arm,"Plate arm",[default,dirn*half*.5f+SZ*.23f,dirn*half+SZ*.31f],wide,'V',.111f,TwoRoyal,Surface.Mint);
        var fore1=On(f.Hub("Reach elbow",default),arm);fore1.Animate=(p,t)=>{p.Node.Position=dirn*half+SZ*.31f;p.Node.Basis=new Basis(wide,1.73f*(1-Ease(t,1.297f,1.6f)*(1-Ease(t,1.887f,2.171f)))*-1);};
        var rest=dirn*half-SZ*.31f;TwoPart(f,fore1,"Plate arm",[default,rest*.5f+SZ*.09f,rest*.86f],wide,'V',.091f,TwoRoyal,Surface.Mint);
        for(int k=0;k<3;k++)TwoPart(f,fore1,"Crown claw",[rest*.83f,rest*.94f+face*(.17f*(k-1))+SZ*.09f,rest*1.0f+face*(.13f*(k-1))],SZ,'F',.057f,TwoGold,Surface.Bronze);
        // Her seal stays on the chest of the foe.
        var seal=f.Hub("Seal",default);seal.StartAt=1.6f;SpUntil(seal,held?2.763f:1.913f,0);var on=q+face*.71f;
        seal.Animate=(p,t)=>{p.Node.Position=on+(held?default:SZ*-2.3f*t*t*3);p.Node.Basis=new Basis(face,.21f*MathF.Sin(t*2)+(held?0:t*3));p.Node.Scale=Vector3.One*(.71f+.29f*Ease(t,0,.083f))*(held?1-Ease(t,1.041f,1.161f):1);};
        TwoCut(f,seal,"Seal wax",Enumerable.Range(0,6).Select(k=>x*(.47f*MathF.Cos(k*1.0472f+.5236f))+SZ*(.47f*MathF.Sin(k*1.0472f+.5236f))).ToArray(),face*.11f,TwoRoyal,Surface.Mint,.07f);
        for(int k=0;k<3;k++)TwoPart(f,seal,"Crown mark",[x*(.23f*(k-1))-SZ*.17f+face*.13f,x*(.27f*(k-1))+SZ*(k==1?.31f:.19f)+face*.13f],face,'F',.071f,TwoGold,Surface.Mint);
        FuryReaction(c,m,1.6f,.091f);HcBurst(c,HcWorld(m),1.6f,4.5f,14);Quake(c,1.6f,.053f,.17f);
        Brief(f.Light("Touched",q+face*.6f,3.91f,TwoRoyal,Surface.Starburst,.89f),1.569f,.267f,.3f);Slivers(f,q+face*.3f,x,1.93f,held?13:21,TwoHex,1.607f,.14f);
        TwoDrawn(f,c,m,1.6f,.6f,.4f,TwoTide,()=>seat+V(.11f,3.31f,0),.413f);
        TwoCoat(f,"two_queen",p=>p.Name.StartsWith("Plate")?0:p.Name=="Robe wing"?1:p.Name.StartsWith("Crown")?2:p.Name=="Seal wax"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.731f,1.217f)*(1-Ease(t,2.171f,2.573f)));s.SetShaderParameter("gift",Ease(t,1.871f,2.077f)*(1-Ease(t,2.307f,2.631f)));
        });
        TwoStrip(f);
        return 1.273f;
    }
}
