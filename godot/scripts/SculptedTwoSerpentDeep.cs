using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Sea Serpent, the deep water: the double volley and the five signatures. They stand as tall as the frame allows.
public partial class Valley
{
    // ── Sea Spears. Two shoals of marlin cross through the line, one going out and one coming back.
    float TwoMarlinShoals(Casting c)
    {
        c.Beats(.671f,.893f,1.771f,2.713f);
        var f=DrillFloor(c,2.713f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var body=TwoBody(c);var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();
        SocketLight(f,()=>body()+SZ*.31f,.007f,.293f,TwoMarlinBlue);const float second=1.331f;
        var near=mid+flat*2.07f-x*.31f;var far=mid-flat*2.03f+x*.13f;
        TwoGround(f,"two_ground_brine",2,near,2.13f,.81f,x,.091f,2.371f,TwoMarlinBlue,TwoStarSpot,0,(s,t)=>s.SetShaderParameter("run",Math.Max(Crest((t-.571f)/.51f),Crest((t-1.431f)/.51f))));
        TwoGround(f,"two_ground_brine",2,far,2.07f,.71f,x,.491f,2.571f,TwoMarlinBlue,TwoStarSpot,0,(s,t)=>s.SetShaderParameter("run",Math.Max(Crest((t-.951f)/.51f),Crest((t-1.151f)/.51f))));
        for(int k=0;k<8;k++){
            bool back=k>=4;int i=k%4;float hit=(back?second:1.05f)+(i<2?0:.047f*(i-1));int m=order[(i+(back?1:0))%order.Length];var heart=HcChest(c,m);var lane=x*((i<2?0:(i==2?-.67f:.71f))+(i<2?.07f*(back?-1:1):0));
            var goal=new Vector3(heart.X,heart.Y,heart.Z+(i<2?.03f:.41f))+lane;var a=(back?far:near)+lane*.6f+(goal-mid-SZ*goal.Z)*.7f;a.Z=0;var b=(back?near:far)+lane*.4f+(goal-mid-SZ*goal.Z)*.7f;b.Z=0;float fly=.31f,start=hit-fly;
            Vector3 Way(float u){float h=goal.Z;return a.Lerp(b,u)+SZ*(-.71f+(h+.71f)*(1-MathF.Pow(Math.Abs(2*u-1),2.3f)));}
            // The aim point lies on the arc, so every bill passes through a chest.
            Vector3 Fix(float u)=>Way(u)+(goal-Way(.5f))*Math.Max(0,Crest(u));float Go(float t)=>.5f*(t-start)/fly;
            var fish=f.Hub("Marlin",default);fish.StartAt=start-.03f;SpUntil(fish,hit+fly+.03f,0);fish.Animate=(p,t)=>{t+=start-.03f;float u=Go(t);var d=Fix(u+.021f)-Fix(u-.021f);p.Node.Position=Fix(u-.031f);p.Node.Basis=TwoAlong(d.Normalized(),SZ)*new Basis(SX,.21f*MathF.Sin(t*17));p.Node.Scale=Vector3.One*(back?2.03f:1.83f);};
            Vector3[] B(float v,float wide,float high,float z=0)=>TwoRing(SX*v+SZ*z,SY,SZ,wide,high,12);
            TwoSolid(f,fish,"Marlin skin",[B(-.77f,.03f,.05f),B(-.53f,.07f,.11f),B(-.1f,.13f,.2f),B(.23f,.15f,.21f),B(.47f,.11f,.15f),B(.63f,.06f,.07f)],TwoMarlinBlue,Surface.Mint,true);TwoShard(f,fish,"Marlin bill",SX*.57f+SZ*.01f,SX*1.41f+SZ*.03f,.047f,6,TwoSprayWhite,Surface.Mint,.1f,0);
            foreach(int s in new[]{-1,1}){On(f.Ovoid("Marlin eye",SX*.49f+SY*s*.1f+SZ*.03f,SY*s,.09f,.07f,TwoLure,Surface.Mint),fish);TwoPlate(f,fish,"Marlin fin",TwoSmooth(4,SX*.27f+SY*s*.11f-SZ*.05f,SX*.07f+SY*s*.29f-SZ*.17f,-SX*.17f+SY*s*.41f-SZ*.27f),[.07f,.06f,.05f,.03f,.01f],SZ,.011f,TwoMarlinBlue,Surface.Mint);}
            // The sail is folded in the water and springs up at the top of the leap.
            var sail=f.Hub("Marlin sail",default);sail.StartAt=start-.03f;SpUntil(sail,hit+fly+.03f,0);sail.Animate=(p,t)=>{t+=start-.03f;p.Node.Position=fish.Node.Position;p.Node.Basis=fish.Node.Basis;float o=.13f+.87f*Math.Max(0,Crest(Math.Clamp(Go(t),0,1)));p.Node.Scale=new Vector3(fish.Node.Scale.X,fish.Node.Scale.Y,fish.Node.Scale.Z*o);};
            TwoPlate(f,sail,"Marlin fin",TwoSmooth(8,SX*.43f+SZ*.17f,SX*.21f+SZ*.47f,-SX*.17f+SZ*.41f,-SX*.51f+SZ*.17f),[.03f,.13f,.21f,.25f,.25f,.22f,.17f,.1f,.02f],SY,.013f,TwoMarlinBlue,Surface.Mint);
            var tail=f.Hub("Marlin tail",default);tail.StartAt=start-.03f;SpUntil(tail,hit+fly+.03f,0);tail.Animate=(p,t)=>{t+=start-.03f;p.Node.Position=fish.Node.Position-fish.Node.Basis*(SX*.75f);p.Node.Basis=fish.Node.Basis*new Basis(SZ,.37f*MathF.Sin(t*41));p.Node.Scale=fish.Node.Scale;};foreach(int s in new[]{-1,1})TwoPlate(f,tail,"Marlin fin",TwoSmooth(4,default,-SX*.13f+SZ*s*.21f,-SX*.37f+SZ*s*.41f),[.05f,.06f,.05f,.03f,.01f],SY,.013f,TwoMarlinBlue,Surface.Mint);
            // Water comes out with it and closes after it.
            foreach(var (at,w) in new[]{(start+.031f,a),(hit+fly-.031f,b)})for(int j=0;j<4;j++){float an=j*1.5708f+k;var o=x*MathF.Cos(an)+flat*MathF.Sin(an);var jet=f.Hub("Marlin spray",default);jet.StartAt=at;SpUntil(jet,at+.331f,0);jet.Animate=(p,t)=>{p.Node.Position=w+o*(.11f+.9f*t)+SZ*(1.9f*t-5.7f*t*t);p.Node.Basis=TwoAlong((o*.4f+SZ*(1-3.7f*t)).Normalized(),face);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.05f)*(1-Ease(t,.211f,.321f)));};TwoShard(f,jet,"Marlin spray",-SX*.13f,SX*.31f,.065f,6,TwoStarSpot,Surface.Mint,.3f,0);}
        }
        foreach(int m in c.Marks){var h=HcChest(c,m);
            foreach(float at in new[]{1.05f,second}){FuryReaction(c,m,at,.051f);HcBurst(c,HcWorld(m),at,2.7f,9);Slivers(f,h,at==second?flat:-flat,1.67f,11,TwoStarSpot,at+.003f,.13f);Brief(f.Light("Spear passes",h+face*.4f,2.41f,TwoMarlinBlue,Surface.Starburst,.83f),at-.029f,.171f,.3f);}
            }
        Quake(c,1.05f,.037f,.11f);Quake(c,second,.041f,.11f);
        TwoCoat(f,"two_marlin",p=>p.Name=="Marlin skin"?0:p.Name=="Marlin fin"?1:p.Name=="Marlin bill"?2:p.Name=="Marlin eye"?3:p.Name=="Marlin spray"?4:-1,(p,s,t)=>s.SetShaderParameter("wake",Ease(t,.671f,.931f)*(1-Ease(t,1.471f,1.671f))));
        TwoStrip(f);
        return .893f;
    }

    // ── Thalos. The gorgon of the ice shelf. She rises behind the line with her eyes shut, and then she looks at them.
    float TwoIceGorgon(Casting c)
    {
        c.Beats(.971f,1.387f,2.391f,3.413f);
        var f=DrillFloor(c,3.413f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var body=TwoBody(c);var stand=mid-flat*1.87f;int pick=TwoStudy!.Pick;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoGorgonIce);
        TwoGround(f,"two_ground_brine",3,stand+flat*.17f,2.91f,1.47f,x,.171f,3.311f,TwoGorgonIce,TwoStarSpot,0,(s,t)=>s.SetShaderParameter("run",Ease(t,1.371f,1.6f)*(1-Ease(t,2.471f,2.771f))));
        float Up(float t)=>Ease(t,.371f,.971f)-Ease(t,2.471f,3.071f);const float big=1.41f;float Look(float t)=>Ease(t,1.497f,1.6f)*(1-Ease(t,2.071f,2.231f));
        Vector3 At(float t)=>stand-SZ*(3.7f*(1-Up(t)))+SZ*(.05f*MathF.Sin(t*2));Basis Lie(float t)=>TwoAlong(flat,SZ)*new Basis(SY,.31f-.19f*Look(t)-.17f*(Ease(t,1.171f,1.431f)-Ease(t,1.501f,1.6f)));
        var head=f.Hub("Gorgon",default);head.Animate=(p,t)=>{p.Node.Position=At(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*big;};
        Vector3[] H(float z,float fwd,float deep,float wide)=>TwoRing(SX*fwd+SZ*z,SX,SY,deep,wide,22);
        TwoSolid(f,head,"Gorgon ice",[H(-.41f,-.05f,.61f,.87f),H(-.07f,-.05f,.31f,.41f),H(.17f,-.03f,.23f,.27f),H(.41f,0,.22f,.25f),H(.53f,.09f,.27f,.21f),H(.67f,.07f,.35f,.33f),H(.93f,.03f,.41f,.43f),H(1.21f,0,.44f,.47f),H(1.47f,-.03f,.43f,.45f),H(1.71f,-.07f,.33f,.35f),H(1.87f,-.09f,.13f,.15f)],TwoGorgonIce,Surface.Mint,true);
        // Brow, nose, mouth and cheek are separate cut pieces, so the face still reads from across the field.
        TwoShard(f,head,"Gorgon feature",SX*.4f+SZ*1.27f,SX*.55f+SZ*.93f,.083f,4,TwoGorgonIce,Surface.Mint,.8f,0);foreach(int s in new[]{-1,1}){TwoPlate(f,head,"Gorgon feature",TwoSmooth(5,SX*.43f+SY*s*.07f+SZ*1.31f,SX*.41f+SY*s*.23f+SZ*1.37f,SX*.29f+SY*s*.41f+SZ*1.27f),[.03f,.05f,.055f,.05f,.035f,.01f],SX,.041f,TwoGorgonIce,Surface.Mint);TwoPlate(f,head,"Gorgon feature",TwoSmooth(4,SX*.37f+SY*s*.41f+SZ*1.03f,SX*.43f+SY*s*.27f+SZ*.87f,SX*.45f+SY*s*.17f+SZ*.73f),[.02f,.06f,.07f,.05f,.01f],SX,.031f,TwoGorgonIce,Surface.Mint);
            On(f.Ovoid("Gorgon eye",SX*.4f+SY*s*.21f+SZ*1.17f,SX+SY*s*.3f,.27f,.13f,TwoStarSpot,Surface.Mint),head);
            var lid=f.Hub("Gorgon lid",default);lid.Animate=(p,t)=>{p.Node.Position=At(t)+Lie(t)*(SX*.35f+SY*s*.21f+SZ*(1.19f+.13f*Look(t)))*big;p.Node.Basis=Lie(t)*new Basis(SY,-.93f*Look(t));p.Node.Scale=Vector3.One*big;};TwoCut(f,lid,"Gorgon feature",[SY*.17f+SX*.09f+SZ*.05f,SX*.13f+SZ*.09f,-SY*.17f+SX*.09f+SZ*.05f,-SY*.16f+SX*.11f-SZ*.07f,SX*.13f-SZ*.11f,SY*.16f+SX*.11f-SZ*.07f],SX*.029f,TwoGorgonIce,Surface.Mint,.017f);}
        TwoCut(f,head,"Gorgon mouth",[SY*.15f+SZ*.77f+SX*.42f,SY*.05f+SZ*.8f+SX*.45f,-SY*.05f+SZ*.8f+SX*.45f,-SY*.15f+SZ*.77f+SX*.42f,SZ*.71f+SX*.44f],SX*.031f,TwoMarlinBlue,Surface.Mint,.019f);
        // Thirteen snakes. They sleep along her neck, wake one after another and all of them turn to look when she does.
        const int snakes=13,joints=9;
        for(int k=0;k<snakes;k++){int id=k;float a0=(k-6)/6f*1.67f;bool rear=k%2==1;
            Vector3 P(float v,float t){float wake=Ease(t,.931f+.027f*Math.Abs(id-6),1.291f+.027f*Math.Abs(id-6))*(1-Ease(t,2.231f,2.571f));var o=SY*MathF.Sin(a0)+SZ*MathF.Cos(a0);var root=SX*(rear?-.23f:-.03f)+SZ*1.35f+o*.37f;
                var sleep=root+o*(.31f*v)-SZ*(1.07f*v*v)+SY*(MathF.Sign(a0==0?1:a0)*.43f*v)+SX*(.05f*MathF.Sin(v*7));var awake_=root+o*((1.01f+(rear?.27f:0))*v)+(SY*MathF.Cos(a0)-SZ*MathF.Sin(a0))*(.17f*MathF.Sin(v*6.5f-t*4.7f+id*1.1f)*v)+SX*(.71f*v*v*v*(.45f+.55f*Look(t)));return sleep.Lerp(awake_,wake);}
            for(int j=0;j<=joints;j++){int n=j;bool skull=j==joints;var bone=f.Hub(skull?"Snake head":$"Snake {j}",default);
                bone.Animate=(p,t)=>{var b=Lie(t);var a=P(Math.Min(n,joints-1)/(float)joints,t);var e=P(Math.Min(n+1f,joints)/joints,t);var w=(e-a).Normalized();if(skull){p.Node.Position=At(t)+b*e*big;p.Node.Basis=b*TwoAlong(w.Lerp(SX,.61f*Look(t)).Normalized(),SZ);p.Node.Scale=Vector3.One*big;}else{p.Node.Position=At(t)+b*((a+e)*.5f)*big;p.Node.Basis=b*TwoAlong(e-a,SX+SZ*.01f);p.Node.Scale=new Vector3(a.DistanceTo(e)*1.13f,1,1)*big;}};
                if(!skull){float g=.077f*(1-.35f*(j+.5f)/joints);TwoSolid(f,bone,"Snake ice",[TwoRing(-SX*.5f,SY,SZ,g*1.03f,g*1.03f,9),TwoRing(SX*.5f,SY,SZ,g*.97f,g*.97f,9)],TwoGorgonIce,Surface.Mint,true);}
                else{TwoSolid(f,bone,"Snake ice",[TwoRing(-SX*.05f,SY,SZ,.05f,.047f,10),TwoRing(SX*.05f,SY,SZ,.103f,.063f,10),TwoRing(SX*.15f,SY,SZ,.087f,.051f,10),TwoRing(SX*.25f,SY,SZ,.037f,.025f,10)],TwoGorgonIce,Surface.Mint,true);foreach(int s in new[]{-1,1})On(f.Ovoid("Gorgon eye",SX*.11f+SY*s*.067f+SZ*.047f,SY*s+SZ,.047f,.035f,TwoStarSpot,Surface.Mint),bone);}}}
        // The look itself: two long cut beams of cold, and what they leave.
        foreach(int m in c.Marks){
            var h=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;bool chosen=m==pick,ice=chosen&&!TwoStudy.Off&&!TwoStudy.Miss,crack=chosen&&!TwoStudy.Off&&TwoStudy.Miss;int s=h.Dot(x)>mid.Dot(x)?1:-1;
            var beam=f.Hub("Cold beam",default);beam.StartAt=1.531f;SpUntil(beam,2.017f,0);beam.Animate=(p,t)=>{t+=1.531f;var a=At(t)+Lie(t)*(SX*.47f+SY*s*-.21f+SZ*1.17f)*big;float u=Ease(t,1.531f,1.6f);p.Node.Position=a.Lerp(h,.5f*u);p.Node.Basis=TwoAlong(h-a,SZ)*new Basis(SX,t*5);float g=1-Ease(t,1.831f,2.003f);p.Node.Scale=new Vector3(a.DistanceTo(h)*Math.Max(.05f,u),Math.Max(.03f,g),Math.Max(.03f,g));};TwoSolid(f,beam,"Cold beam",[TwoRing(-SX*.5f,SY,SZ,.05f,.05f,6),TwoRing(-SX*.2f,SY,SZ,.13f,.09f,6,.3f),TwoRing(SX*.2f,SY,SZ,.1f,.15f,6,.6f),TwoRing(SX*.5f,SY,SZ,.21f,.21f,6,.9f)],TwoStarSpot,Surface.Mint);
            if(ice||crack)for(int k=0;k<11;k++){int n=k;float a=k*.5712f+.2f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);float tall=(1.13f+.61f*((k*5%7)/7f));float end=crack?2.031f+.013f*k:3.031f+.017f*k;var pillar=f.Hub("Gorgon block",default);pillar.StartAt=1.603f+.007f*k;SpUntil(pillar,end,0);float go=pillar.StartAt;pillar.Animate=(p,t)=>{t+=go;float v=crack?Math.Max(0,t-1.771f):0;p.Node.Position=foot+o*(.47f+2.1f*v)+SZ*(1.3f*v-4.9f*v*v);if(p.Node.Position.Z<0)p.Node.Position=p.Node.Position with{Z=0};p.Node.Basis=new Basis(o.Cross(SZ).Normalized(),-.17f-1.7f*v);p.Node.Scale=new Vector3(1,1,Math.Max(.03f,Ease(t,go,go+.091f)*(1-Ease(t,end-.211f,end-.013f))));};TwoShard(f,pillar,"Gorgon ice",-SZ*.05f,SZ*tall+o*.09f,.23f,6,TwoGorgonIce,Surface.Mint,.61f,.3f);}
            FuryReaction(c,m,1.6f,.077f);HcBurst(c,HcWorld(m),1.6f,3.7f,14);Slivers(f,h,-SZ+flat,1.91f,17,TwoStarSpot,1.605f,.15f);Brief(f.Light("She looks",h+face*.5f,2.91f,TwoGorgonIce,Surface.Starburst,.87f),1.571f,.231f,.3f);
        }
        Quake(c,.951f,.031f,.13f);Quake(c,1.6f,.071f,.15f);
        TwoCoat(f,"two_icegorgon",p=>p.Name=="Gorgon ice"?0:p.Name=="Gorgon feature"?1:p.Name=="Gorgon eye"?2:p.Name=="Snake ice"?3:p.Name=="Cold beam"?4:p.Name=="Gorgon mouth"?5:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Snake ")&&int.TryParse(p.Parent.Name["Snake ".Length..],out int no)?no:9);s.SetShaderParameter("wake",Ease(t,.931f,1.387f)*(1-Ease(t,2.231f,2.671f)));s.SetShaderParameter("look",Look(t));});
        TwoStrip(f);
        return 1.387f;
    }

    // ── Nymor. A hammerhead older than the reef. It comes up out of the undertow beside the foe and brings its head down.
    float TwoHammerhead(Casting c)
    {
        c.Beats(.991f,1.371f,2.271f,3.313f);
        var f=DrillFloor(c,3.313f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var go=(x*.71f+flat*.71f).Normalized();var hole=foot-go*2.03f;
        TwoGround(f,"two_ground_brine",4,hole+go*.31f,2.03f,1.53f,go,.591f,3.031f,TwoHammerSteel,TwoTideGlass,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.371f)*(1-Ease(t,2.071f,2.471f))));
        const float big=1.47f;float Rise(float t)=>Ease(t,.891f,1.271f);float Fall(float t)=>Ease(t,1.451f,1.6f);float Sink(float t)=>Ease(t,2.013f,2.551f);
        // Straight up out of the water to half its length, a slow look from side to side, and then the whole weight goes over.
        float Tip(float t)=>1.47f-.17f*Ease(t,1.271f,1.451f)*-1-1.51f*Fall(t)+.23f*Crest((t-1.6f)/.31f);
        Vector3 Root(float t)=>hole-SZ*(4.7f*(1-Rise(t))+.71f*Fall(t)+3.9f*Sink(t))-go*(.41f*Ease(t,1.271f,1.451f)*(1-Fall(t))+1.7f*Sink(t));
        Vector3 P(float v,float t){float a=Tip(t),r=0,h=0;const int n=7;for(int i=0;i<n;i++){float w=v*(i+.5f)/n;float b=a+(.41f-.55f*w)*Fall(t)*(1-Sink(t)*.5f);r+=MathF.Cos(b);h+=MathF.Sin(b);}return Root(t)+(go*r+SZ*h)*(3.31f*v/n)+go.Cross(SZ)*(.11f*MathF.Sin(t*7-v*4)*(1-v));}
        const int parts=10;float[] fat=[.21f,.33f,.43f,.49f,.51f,.49f,.43f,.36f,.29f,.23f,.19f];
        for(int k=0;k<parts;k++){int n=k;var bone=f.Hub($"Hammer {k}",default);bone.StartAt=.871f;SpUntil(bone,2.571f,0);bone.Animate=(p,t)=>{t+=.871f;var a=P(n/(float)parts,t);var b=P((n+1f)/parts,t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(b-a,(SZ*MathF.Cos(Tip(t))-go*MathF.Sin(Tip(t))).Normalized());p.Node.Scale=new Vector3(a.DistanceTo(b)*1.03f,big,big);};
            TwoSolid(f,bone,"Hammer skin",[TwoRing(-SX*.5f,SY,SZ,fat[k]*.83f,fat[k]*.77f,18),TwoRing(default,SY,SZ,(fat[k]+fat[k+1])*.415f,(fat[k]+fat[k+1])*.385f,18),TwoRing(SX*.5f,SY,SZ,fat[k+1]*.83f,fat[k+1]*.77f,18)],TwoHammerSteel,Surface.Mint,true);
            if(k==5)TwoPlate(f,bone,"Hammer fin",TwoSmooth(6,SX*.5f+SZ*.27f,-SX*.1f+SZ*.71f,-SX*1.1f+SZ*1.07f),[.61f,.57f,.49f,.39f,.27f,.15f,.03f],SY,.043f,TwoHammerSteel,Surface.Mint);
            if(k==6)foreach(int s in new[]{-1,1}){TwoPlate(f,bone,"Hammer fin",TwoSmooth(6,SY*s*.29f-SZ*.13f,-SX*.5f+SY*s*.71f-SZ*.21f,-SX*1.7f+SY*s*1.13f-SZ*.27f),[.43f,.41f,.37f,.31f,.23f,.13f,.02f],SZ,.041f,TwoHammerSteel,Surface.Mint);for(int g=0;g<4;g++)TwoPlate(f,bone,"Hammer gill",[SX*(.45f-.23f*g)+SY*s*.31f+SZ*.13f,SX*(.41f-.23f*g)+SY*s*.33f,SX*(.45f-.23f*g)+SY*s*.27f-SZ*.17f],[.01f,.05f,.01f],SY,.013f,TwoTideGlass,Surface.Mint);}}
        var head=f.Hub("Hammer head",default);head.StartAt=.871f;SpUntil(head,2.571f,0);head.Animate=(p,t)=>{t+=.871f;var a=P(.9f,t);var b=P(1,t);p.Node.Position=b;p.Node.Basis=TwoAlong(b-a,(SZ*MathF.Cos(Tip(t))-go*MathF.Sin(Tip(t))).Normalized())*new Basis(SX,.31f*MathF.Sin((t-.971f)*6)*Ease(t,1.071f,1.271f)*(1-Ease(t,1.371f,1.501f)));p.Node.Scale=Vector3.One*big;};
        // The hammer: one broad wing of a skull with an eye at each end and a square of teeth under it.
        TwoSolid(f,head,"Hammer skin",Enumerable.Range(0,17).Select(j=>{float v=(j-8)/8f;float w=MathF.Abs(v);float deep=.23f-.05f*w+.07f*MathF.Max(0,w-.7f)/.3f,high=.15f-.03f*w;return TwoRing(SY*(.93f*v)+SX*(.27f-.21f*w*w+.03f*MathF.Cos(v*15)),SX,SZ,Math.Max(.03f,deep*(j is 0 or 16?.5f:1)),high*(j is 0 or 16?.5f:1),14);}).ToArray(),TwoHammerSteel,Surface.Mint,true);
        TwoSolid(f,head,"Hammer skin",[TwoRing(-SX*.21f,SY,SZ,.3f,.27f,16),TwoRing(SX*.05f,SY,SZ,.27f,.19f,16),TwoRing(SX*.31f,SY,SZ,.21f,.12f,16)],TwoHammerSteel,Surface.Mint,true);
        foreach(int s in new[]{-1,1})On(f.Ovoid("Hammer eye",SY*s*.93f+SX*.09f,SY*s+SX*.3f+SZ*.3f,.21f,.15f,TwoLure,Surface.Mint),head);
        var jaw=f.Hub("Hammer jaw",default);jaw.StartAt=.871f;SpUntil(jaw,2.571f,0);jaw.Animate=(p,t)=>{t+=.871f;p.Node.Position=head.Node.Position-head.Node.Basis*(SX*.13f+SZ*.15f);p.Node.Basis=head.Node.Basis.Orthonormalized()*new Basis(SY,.17f+.83f*Ease(t,1.231f,1.451f)*(1-Ease(t,1.561f,1.61f)));p.Node.Scale=Vector3.One*big;};TwoSolid(f,jaw,"Hammer skin",[TwoRing(-SX*.05f,SY,SZ,.19f,.09f,12),TwoRing(SX*.17f,SY,SZ,.2f,.07f,12),TwoRing(SX*.33f,SY,SZ,.11f,.045f,12)],TwoHammerSteel,Surface.Mint,true);
        for(int k=0;k<9;k++){float a=(k-4)*.33f;var r=SX*(.13f+.17f*MathF.Cos(a))+SY*(.18f*MathF.Sin(a));TwoShard(f,jaw,"Hammer tooth",r+SZ*.04f,r+SZ*.19f,.031f,4,TwoSprayWhite,Surface.Mint,.2f,0);TwoShard(f,head,"Hammer tooth",r-SZ*.09f-SX*.07f,r-SZ*.23f-SX*.07f,.031f,4,TwoSprayWhite,Surface.Mint,.2f,0);}
        // The undertow: four long hooks of water that run back into the hole and take the turn with them.
        for(int k=0;k<4;k++){int n=k;float a=(k-1.5f)*.51f;float at=1.631f+.047f*k;var hook=f.Hub("Undertow",default);hook.StartAt=at;SpUntil(hook,at+.571f,0);hook.Animate=(p,t)=>{float u=t/.571f;var s0=foot+go.Rotated(SZ,a)*.91f;p.Node.Position=s0.Lerp(hole+go.Rotated(SZ,a)*.5f,u*u)+SZ*(.05f+.31f*(1-u));p.Node.Basis=TwoAlong(-go.Rotated(SZ,a*.5f),SZ);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(u,0,.19f)*(1-Ease(u,.79f,.97f)));};TwoPlate(f,hook,"Undertow",TwoSmooth(8,-SX*.91f,-SX*.41f+SZ*.09f,SX*.13f+SZ*.47f,SX*.61f+SZ*.31f),[.01f,.07f,.13f,.17f,.19f,.18f,.14f,.09f,.01f],SY,.053f,TwoTideGlass,Surface.Mint);}
        FuryReaction(c,m,1.6f,.103f);HcBurst(c,HcWorld(m),1.6f,4.7f,21);Quake(c,1.231f,.029f,.11f);Quake(c,1.6f,.091f,.17f);Slivers(f,q,go,2.41f,23,TwoTideGlass,1.605f,.16f);Brief(f.Light("Hammer lands",q+face*.6f,3.61f,TwoTideGlass,Surface.Starburst,.89f),1.571f,.241f,.3f);
        TwoCoat(f,"two_hammerhead",p=>p.Name=="Hammer skin"?0:p.Name=="Hammer fin"?1:p.Name=="Hammer eye"?2:p.Name=="Hammer tooth"?3:p.Name=="Hammer gill"?4:p.Name=="Undertow"?5:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Hammer ")&&int.TryParse(p.Parent.Name["Hammer ".Length..],out int no)?no:10);s.SetShaderParameter("wake",Ease(t,.971f,1.371f)*(1-Ease(t,2.071f,2.471f)));s.SetShaderParameter("hit",Ease(t,1.571f,1.6f)*(1-Ease(t,1.671f,2.071f)));});
        TwoStrip(f);
        return 1.371f;
    }

    // ── Rassik. An oarfish. Sailors have seen one in a lifetime and called it the end of the world. It goes round the line twice and pulls.
    float TwoOarfish(Casting c)
    {
        c.Beats(1.031f,1.391f,2.231f,3.391f);
        var f=DrillFloor(c,3.391f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var feet=c.Marks.Select(i=>HcFoot(c,i) with{Z=0}).ToArray();var mid=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;var ax=feet.Length>1?(feet[1]-feet[0]).Normalized():x;if(ax.Dot(x)<0)ax=-ax;var ay=SZ.Cross(ax);float half=feet.Length>1?feet[0].DistanceTo(feet[1])*.5f:0;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoOarSilver);var hole=mid-flat*2.13f-x*1.51f;
        TwoGround(f,"two_ground_brine",5,hole,1.61f,1.07f,x,.131f,3.291f,TwoOarSilver,TwoOarCrest,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.371f,.871f)*(1-Ease(t,2.671f,3.071f))));
        const int parts=34;const float link=.0221f;
        float Pull(float t)=>Ease(t,1.451f,1.6f)*(1-Ease(t,1.971f,2.271f));
        // One long line: out of the hole, twice round both foes, over the top and home again.
        Vector3 Way(float u,float t){float turn=Math.Clamp((u-.17f)/.61f,0,1);float an=2.31f+turn*Mathf.Tau*1.93f;float grip=1-.27f*Pull(t);var round=mid+ax*(MathF.Cos(an)*(half+1.07f)*grip)+ay*(MathF.Sin(an)*1.19f*grip)+SZ*(.31f+1.97f*turn+.11f*MathF.Sin(an*3+t*2));
            var start=hole-SZ*1.3f;if(u<.17f){float v=Math.Max(-.4f,u/.17f);var b=hole+SZ*1.9f;var e=round;return v<0?start+SZ*(v*2.1f):start*((1-v)*(1-v))+b*(2*v*(1-v))+e*(v*v);}
            if(u>.78f){float v=(u-.78f)/.22f;var b=hole+SZ*3.3f+x*.3f;if(v>1)return start-SZ*((v-1)*2.3f);return round*((1-v)*(1-v))+b*(2*v*(1-v))+start*(v*v);}return round;}
        float Go(float t)=>.83f*Ease(t,.411f,1.451f)+.04f*Ease(t,1.451f,2.031f)+1.03f*Ease(t,2.031f,3.131f);
        for(int k=0;k<parts;k++){int n=k;var bone=f.Hub($"Oarfish {k}",default);bone.StartAt=.391f;SpUntil(bone,3.151f,0);
            bone.Animate=(p,t)=>{t+=.391f;float u=Go(t)-link*(n+1);var a=Way(u+link*.5f,t);var b=Way(u-link*.5f,t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong((a-b).LengthSquared()<1e-6f?SZ:a-b,SZ+flat*.03f);p.Node.Scale=new Vector3(Math.Max(.05f,a.DistanceTo(b)*1.05f),1,1);p.Node.Visible=u>-.05f&&u<1.03f;};
            float G(float v)=>.217f*MathF.Sqrt(Math.Max(.02f,1-MathF.Pow(v,2.3f)))*(.67f+.33f*Ease(v,0,.07f));float g0=G(k/(float)parts),g1=G((k+1f)/parts);TwoSolid(f,bone,"Oarfish skin",[TwoRing(SX*.5f,SY,SZ,g0*.43f,g0,14),TwoRing(-SX*.5f,SY,SZ,g1*.43f,g1,14)],TwoOarSilver,Surface.Mint,true);
            TwoPlate(f,bone,"Oarfish crest",[SX*.57f+SZ*(g0*.93f+.07f),SZ*(g0+.11f+.03f*(k%2)),-SX*.57f+SZ*(g1*.93f+.07f)],[.11f,.15f,.11f],SY,.013f,TwoOarCrest,Surface.Mint);}
        var head=f.Hub("Oarfish head",default);head.StartAt=.391f;SpUntil(head,3.151f,0);head.Animate=(p,t)=>{t+=.391f;float u=Go(t);var a=Way(u,t);var b=Way(u-link,t);p.Node.Position=a;p.Node.Basis=TwoAlong((a-b).LengthSquared()<1e-6f?SZ:a-b,SZ+flat*.03f);p.Node.Visible=u>-.05f&&u<1.03f;p.Node.Scale=Vector3.One*1.17f;};
        TwoSolid(f,head,"Oarfish skin",[TwoRing(-SX*.27f,SY,SZ,.083f,.25f,14),TwoRing(-SX*.05f,SY,SZ,.13f,.29f,14),TwoRing(SX*.17f+SZ*.02f,SY,SZ,.12f,.23f,14),TwoRing(SX*.35f+SZ*.05f,SY,SZ,.07f,.11f,14)],TwoOarSilver,Surface.Mint,true);foreach(int s in new[]{-1,1})On(f.Ovoid("Oarfish eye",SX*.13f+SY*s*.11f+SZ*.07f,SY*s,.17f,.15f,TwoLure,Surface.Mint),head);
        // The crown: nine long plumes that stream back over its neck.
        for(int k=0;k<9;k++){int n=k;var plume=f.Hub("Oarfish plume",default);plume.StartAt=.391f;SpUntil(plume,3.151f,0);plume.Animate=(p,t)=>{t+=.391f;var b=head.Node.Basis.Orthonormalized();p.Node.Position=head.Node.Position+b*(SX*(.11f-.05f*n)+SZ*.25f)*1.17f;p.Node.Basis=b*new Basis(SY,-.17f*n*.5f-.11f*MathF.Sin(t*7-n*.6f))*new Basis(SX,.17f*MathF.Sin(t*5+n));p.Node.Visible=head.Node.Visible;};TwoPart(f,plume,"Oarfish crest",TwoSmooth(8,default,SZ*.47f-SX*.13f,SZ*(.93f-.03f*k)-SX*.51f,SZ*(1.03f-.07f*k)-SX*1.13f),SY,'F',.031f,TwoOarCrest,Surface.Mint);TwoPlate(f,plume,"Oarfish crest",TwoSmooth(3,SZ*(.93f-.04f*k)-SX*.51f,SZ*(1.03f-.06f*k)-SX*.83f,SZ*(1.03f-.07f*k)-SX*1.23f),[.01f,.07f,.08f,.01f],SY,.013f,TwoOarCrest,Surface.Mint);}
        foreach(int m in c.Marks){var h=HcChest(c,m);FuryReaction(c,m,1.6f,.077f);HcBurst(c,HcWorld(m),1.6f,3.7f,14);Slivers(f,h,ax,1.97f,15,TwoOarSilver,1.605f,.15f);Brief(f.Light("Coil closes",h+face*.4f,2.87f,TwoOarCrest,Surface.Starburst,.86f),1.571f,.231f,.3f);TwoDrawn(f,c,m,1.731f,.6f,.4f,TwoTide,()=>body()+SZ*.6f,.57f);}
        Quake(c,1.6f,.073f,.16f);
        TwoCoat(f,"two_oarfish",p=>p.Name=="Oarfish skin"?0:p.Name=="Oarfish crest"?1:p.Name=="Oarfish eye"?2:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Oarfish ")&&int.TryParse(p.Parent.Name["Oarfish ".Length..],out int no)?no:-1);s.SetShaderParameter("wake",Ease(t,.671f,1.071f)*(1-Ease(t,2.471f,2.971f)));s.SetShaderParameter("pull",Pull(t));});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Illyra. A black figured jar from a wreck. The figures on it still run. Whatever the foes were proud of is painted on it next.
    float TwoPaintedAmphora(Casting c)
    {
        c.Beats(.971f,1.391f,2.471f,3.451f);
        var f=DrillFloor(c,3.451f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var body=TwoBody(c);var stand=mid-flat*1.91f;bool boons=!TwoStudy!.Off;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoUrnClay);
        TwoGround(f,"two_ground_brine",6,stand,2.07f,1.27f,x,.171f,3.351f,TwoUrnClay,TwoPearl,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.471f)*(1-Ease(t,2.471f,2.871f))));
        float Up(float t)=>Ease(t,.351f,.971f)-Ease(t,2.571f,3.131f);float Lean(float t)=>.93f*Ease(t,1.031f,1.391f)*(1-Ease(t,2.231f,2.531f));const float big=1.31f;
        Vector3 At(float t)=>stand-SZ*(4.9f*(1-Up(t)))+SZ*(.61f+.31f*Lean(t)+.05f*MathF.Sin(t*2.3f));Basis Lie(float t)=>TwoAlong(flat,SZ)*new Basis(SY,Lean(t))*new Basis(SZ,.71f*t);
        var jar=f.Hub("Amphora",default);jar.Animate=(p,t)=>{p.Node.Position=At(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*big;};
        Vector3[] R(float z,float r)=>TwoRing(SZ*z,SX,SY,r,r,28);
        TwoSolid(f,jar,"Amphora clay",[R(0,.17f),R(.07f,.19f),R(.13f,.13f),R(.31f,.27f),R(.57f,.45f),R(.87f,.59f),R(1.17f,.63f),R(1.41f,.55f),R(1.59f,.37f),R(1.69f,.23f),R(1.89f,.17f),R(2.09f,.18f),R(2.17f,.29f),R(2.25f,.31f),R(2.27f,.23f),R(2.13f,.13f)],TwoUrnClay,Surface.Mint,true);
        foreach(int s in new[]{-1,1})TwoPart(f,jar,"Amphora handle",TwoSmooth(12,SY*s*.17f+SZ*2.07f,SY*s*.53f+SZ*2.11f,SY*s*.63f+SZ*1.77f,SY*s*.49f+SZ*1.47f),SX,'V',.071f,TwoUrnBlack,Surface.Mint);
        On(f.Ovoid("Amphora mouth",SZ*2.23f,SZ,.41f,.41f,TwoPearl,Surface.Mint),jar);Vector3 Mouth(float t)=>At(t)+Lie(t)*(SZ*2.31f)*big;
        foreach(int m in c.Marks){
            int who=m;var h=HcChest(c,m);var crown=HcCrown(c,m);bool held=!(TwoStudy.Miss&&m==TwoStudy.Pick);var foot=HcFoot(c,m);foot.Z=0;
            if(boons){
                // The two boons as things: a winged sandal of gold and a ring of white glass. Both come off at the hit.
                for(int b=0;b<2;b++){int kind=b;float go=1.6f+.031f*b;var gift=f.Hub("Taken boon",default);gift.StartAt=.971f;SpUntil(gift,2.213f,0);gift.Animate=(p,t)=>{t+=.971f;float u=Ease(t,go,2.171f);var a=h+face*.43f+x*(kind==0?-.47f:.47f)+SZ*.1f;var way=a.Lerp(Mouth(t),u)+SZ*(1.07f*Crest(u))+x*(MathF.Sin(u*9+kind*3)*.31f*(1-u));p.Node.Position=way;p.Node.Basis=new Basis(SZ,u*9)*new Basis(face,u*5);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.971f,1.171f)*(1-.77f*Ease(t,1.971f,2.193f)));};
                    if(b==0){TwoPart(f,gift,"Boon gold",TwoSmooth(6,-x*.23f-SZ*.05f,x*.05f-SZ*.09f,x*.27f-SZ*.03f),SZ,'J',.061f,TwoGold,Surface.Mint);for(int w=0;w<4;w++)TwoPlate(f,gift,"Boon gold",TwoSmooth(4,-x*.17f+SZ*(.03f+.03f*w),-x*(.27f+.03f*w)+SZ*(.17f+.07f*w),-x*(.51f-.05f*w)+SZ*(.23f+.11f*w)),[.03f,.05f,.055f,.04f,.01f],face,.011f,TwoGold,Surface.Mint);}
                    else TwoPart(f,gift,"Boon glass",Enumerable.Range(0,25).Select(j=>x*(.27f*MathF.Cos(j*.2618f))+SZ*(.27f*MathF.Sin(j*.2618f))).ToArray(),face,'J',.057f,TwoCream,Surface.Mint);}
            }
            // The jar pours before it drinks: a slow current of pearls that settles round the feet.
            for(int k=0;k<11;k++){int n=k;float a=k*.5712f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);float go=1.271f+.019f*k;bool stay=held;var pearl=f.Hub("Pearl",default);pearl.StartAt=go;SpUntil(pearl,stay?3.051f+.013f*k:2.071f+.013f*k,0);float end=stay?3.051f+.013f*k:2.071f+.013f*k;pearl.Animate=(p,t)=>{t+=go;float u=Ease(t,go,1.6f+.013f*n);float w=a+(stay?.57f:1.9f)*(t-1.6f);var ring=foot+(x*MathF.Cos(w)+flat*MathF.Sin(w))*((n%2==0?.61f:.83f)+(stay?0:1.3f*Ease(t,1.671f,2.071f)))+SZ*(.13f+.07f*MathF.Sin(t*3+n));p.Node.Position=Mouth(t).Lerp(ring,u)+SZ*(.83f*Crest(u));p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,go,go+.07f)*(1-Ease(t,end-.191f,end-.013f)));};On(f.Ovoid("Pearl",default,SZ,.17f+.05f*(k%3),.17f+.05f*(k%3),TwoPearl,Surface.Mint),pearl);}
            Brief(f.Light("Boons go",h+face*.4f,2.23f,TwoPearl,Surface.Corona,.7f),1.571f,.451f,.4f);
        }
        Quake(c,1.6f,.021f,.11f);
        TwoCoat(f,"two_amphora",p=>p.Name=="Amphora clay"?0:p.Name=="Amphora handle"?1:p.Name=="Amphora mouth"?2:p.Name=="Pearl"?3:p.Name=="Boon gold"?4:p.Name=="Boon glass"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.871f,1.391f)*(1-Ease(t,2.471f,2.871f)));s.SetShaderParameter("gain",boons?Ease(t,2.071f,2.231f):0);});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Ulmar. A narwhal of black ice. It has been waiting under the foe that wanted two turns.
    float TwoBlackNarwhal(Casting c)
    {
        c.Beats(.991f,1.383f,2.371f,3.371f);
        var f=DrillFloor(c,3.371f);int m=c.Marks[0];if(!TwoStudy!.Foes.Contains(m))m=TwoStudy.Foes[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var others=TwoStudy.Foes.Where(i=>i!=m).ToArray();
        // The foe is given a second turn. That is the trespass.
        Brief(f.Light("Second turn",q+face*.4f,1.87f,TwoGold,Surface.Corona,.7f),.171f,.411f,.4f);
        var go=(-flat*.31f-x).Normalized();var hole=foot+flat*.37f-go*.21f;
        TwoGround(f,"two_ground_brine",7,foot+go*.93f,2.41f,1.43f,x,.371f,3.271f,TwoBlackIce,TwoStarSpot,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.571f)*(1-Ease(t,2.371f,2.771f))));
        // Rises beside the foe at a slant, tusk first, and hangs there half out of the ice.
        float Rise(float t)=>Ease(t,1.271f,1.6f)-Ease(t,2.271f,2.831f);var up=(SZ*.93f-go*.41f).Normalized();var back=foot+go*1.47f-flat*.47f;const float big=1.37f;
        Vector3 P(float v,float t)=>back+up*(-4.3f+5.13f*Rise(t)+.05f*MathF.Sin(t*3)+1.97f*v)+go*(.31f*MathF.Sin(v*1.9f));
        const int parts=9;float[] fat=[.23f,.37f,.49f,.55f,.57f,.55f,.51f,.43f,.33f,.17f];
        for(int k=0;k<parts;k++){int n=k;var bone=f.Hub($"Narwhal {k}",default);bone.StartAt=1.251f;SpUntil(bone,2.851f,0);bone.Animate=(p,t)=>{t+=1.251f;var a=P(n/(float)parts,t);var b=P((n+1f)/parts,t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(b-a,flat);p.Node.Scale=new Vector3(a.DistanceTo(b)*1.03f,big*.97f,big*.97f);};TwoSolid(f,bone,"Narwhal ice",[TwoRing(-SX*.5f,SY,SZ,fat[k]*.8f,fat[k]*.8f,14),TwoRing(default,SY,SZ,(fat[k]+fat[k+1])*.402f,(fat[k]+fat[k+1])*.402f,14),TwoRing(SX*.5f,SY,SZ,fat[k+1]*.8f,fat[k+1]*.8f,14)],TwoBlackIce,Surface.Mint,true);
            if(k==7)foreach(int s in new[]{-1,1})On(f.Ovoid("Narwhal eye",SZ*.27f+SY*s*.23f,SZ+SY*s*.6f,.15f,.1f,TwoLure,Surface.Mint),bone);if(k==4)foreach(int s in new[]{-1,1})TwoPlate(f,bone,"Narwhal fin",TwoSmooth(5,SY*s*.37f+SZ*.13f,-SX*1.1f+SY*s*.81f+SZ*.27f,-SX*2.9f+SY*s*1.07f+SZ*.31f),[.87f,.97f,.91f,.71f,.41f,.05f],SZ,.047f,TwoBlackIce,Surface.Mint);}
        // The tusk is cut like a rope and it is longer than a man.
        var tusk=f.Hub("Narwhal tusk",default);tusk.StartAt=1.251f;SpUntil(tusk,2.851f,0);tusk.Animate=(p,t)=>{t+=1.251f;var a=P(.95f,t);var b=P(1.05f,t);p.Node.Position=b;p.Node.Basis=TwoAlong((b-a).Lerp(-go*.13f+SZ*.2f,.3f),flat)*new Basis(SX,2.7f*Rise(t));p.Node.Scale=Vector3.One*big;};
        TwoSolid(f,tusk,"Tusk",Enumerable.Range(0,25).Select(j=>{float v=j/24f;float r=.115f*(1-.93f*v);return TwoRing(SX*(1.61f*v-.07f),SY,SZ,r*1.27f,r*.79f,8,v*13);}).ToArray(),TwoStarSpot,Surface.Mint);
        // Ice shuts on the trespasser from the feet up, in six slabs that fit each other.
        for(int k=0;k<6;k++){int n=k;float a=k*1.0472f+.3f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);float at=1.591f+.007f*k,end=3.031f+.021f*k;var slab=f.Hub("Cold slab",default);slab.StartAt=at;SpUntil(slab,end,0);slab.Animate=(p,t)=>{t+=at;p.Node.Position=foot+o*.49f+SZ*.01f;p.Node.Basis=TwoAlong(o,SZ)*new Basis(SY,-.05f);p.Node.Scale=new Vector3(1,1,Math.Max(.03f,Ease(t,at,at+.087f)*(1-Ease(t,end-.231f,end-.013f))));};float tall=1.51f+.37f*((k*3%5)/5f);TwoCut(f,slab,"Narwhal ice",[SY*.33f,SY*.29f+SZ*tall*.8f,SY*.05f+SZ*tall,-SY*.27f+SZ*tall*.71f,-SY*.33f],SX*.067f,TwoBlackIce,Surface.Mint,.041f);}
        FuryReaction(c,m,1.6f,.067f);HcBurst(c,HcWorld(m),1.6f,3.7f,15);Brief(f.Light("Ice shuts",q+face*.5f,3.07f,TwoBlackIce,Surface.Starburst,.87f),1.571f,.241f,.3f);
        // The floe breaks as it comes up and the pieces go into everybody else.
        foreach(int e in others){var h=HcChest(c,e);for(int k=0;k<5;k++){int n=k;float a=k*1.2566f;var o=SZ*(.27f*MathF.Sin(a))+flat*(.21f*MathF.Cos(a));float at=1.371f+.011f*k;var chunk=f.Hub("Thrown floe",default);chunk.StartAt=at;SpUntil(chunk,2.171f+.031f*k,0);var s0=back+go*.4f+o*2f;s0.Z=.1f;var dir=(h-s0).Normalized();chunk.Animate=(p,t)=>{t+=at;float u=Math.Clamp((t-at)/(1.6f-at),0,1),v=Math.Max(0,t-1.603f);p.Node.Position=s0.Lerp(h+o-dir*.2f,u)+SZ*(.83f*Crest(u))+(o*3.1f-dir*1.3f)*v-SZ*(4.9f*v*v);if(v>0&&p.Node.Position.Z<.09f)p.Node.Position=p.Node.Position with{Z=.09f};p.Node.Basis=new Basis((o+dir).Normalized(),t*9+n);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,at,at+.05f)*(1-Ease(t,1.971f+.031f*n,2.157f+.031f*n)));};TwoShard(f,chunk,"Narwhal ice",-SX*.27f,SX*.31f,.21f,5,TwoBlackIce,Surface.Mint,.41f,.4f);}
            FuryReaction(c,e,1.6f,.077f);HcBurst(c,HcWorld(e),1.6f,3.5f,14);Slivers(f,h,(h-foot).Normalized(),1.87f,15,TwoStarSpot,1.605f,.15f);Brief(f.Light("Floe lands",h+face*.4f,2.73f,TwoStarSpot,Surface.Starburst,.85f),1.571f,.211f,.3f);}
        Quake(c,1.6f,.081f,.17f);
        TwoCoat(f,"two_blacknarwhal",p=>p.Name=="Narwhal ice"?0:p.Name=="Narwhal fin"?1:p.Name=="Tusk"?2:p.Name=="Narwhal eye"?3:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Narwhal ")&&int.TryParse(p.Parent.Name["Narwhal ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,1.271f,1.6f)*(1-Ease(t,2.271f,2.671f)));s.SetShaderParameter("hit",Ease(t,1.571f,1.6f)*(1-Ease(t,1.671f,2.071f)));});
        TwoStrip(f);
        return 1.383f;
    }
}
