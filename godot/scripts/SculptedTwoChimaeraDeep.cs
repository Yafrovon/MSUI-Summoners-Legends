using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Chimaera, the signatures: a feast for two mouths, a beast that divides, and the last thing on the horizon.
public partial class Valley
{
    // ── Zephra. A crocodile of old jade for each foe. They come up sideways out of green water, bite, and roll.
    float TwoJadeCrocodiles(Casting c)
    {
        c.Beats(.971f,1.381f,2.331f,3.391f);
        var f=DrillFloor(c,3.391f);int own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;bool sick=!TwoStudy!.Off;int fed=0;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoCrocJade);
        foreach(int m in c.Marks){
            var q=HcChest(c,m);var foot=HcFoot(c,m) with{Z=0};int side=q.Dot(x)>mid.Dot(x)?1:-1;if(c.Marks.Length<2)side=1;
            // Each comes from the inside of the line and lies across its own foe, so neither covers the other.
            var go=(x*side*.91f+flat*.29f).Normalized();var pool=foot-go*1.61f+flat*.13f;const float big=1.47f;
            if(sick){fed++;}
            TwoGround(f,"two_ground_fork",2,pool+go*.17f,1.53f,.97f,x,.371f+.05f*(side>0?0:1),3.171f,TwoCrocJade,TwoCrocGold,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.571f)*(1-Ease(t,2.271f,2.671f))));
            float Out(float t)=>Ease(t,1.271f,1.6f)-Ease(t,2.231f,2.813f);float Peek(float t)=>Ease(t,.731f,.971f);float Roll(float t)=>side*Mathf.Tau*Ease(t,1.671f,2.131f);
            // First only the eyes and the ridge of the back show above the water. Then all of it goes over the foe at chest height.
            Vector3 P(float v,float t){float o=Out(t);var low=pool+go*(-2.31f+2.71f*v)-SZ*(1.91f*(1-Peek(t))+.11f+.43f*(1-v))+go.Cross(SZ)*(.13f*MathF.Sin(v*5-t*6)*(1-v));var high=pool+go*(-1.17f+2.93f*v)+SZ*(-.71f+2.17f*MathF.Sin(Math.Min(1.57f,v*1.93f))-.31f*v)+go.Cross(SZ)*(.11f*MathF.Sin(v*5-t*9)*(1-v));var down=low-SZ*(2.6f*Ease(t,2.471f,2.813f));return (t<1.9f?low:down).Lerp(high,o);}
            const int parts=11;float[] fat=[.05f,.11f,.17f,.23f,.31f,.37f,.39f,.37f,.31f,.27f,.25f,.23f];
            for(int k=0;k<parts;k++){int n=k;var bone=f.Hub($"Croc {k}",default);bone.StartAt=.711f;SpUntil(bone,2.823f,0);
                bone.Animate=(p,t)=>{t+=.711f;var a=P(n/(float)parts*.79f,t);var b=P((n+1f)/parts*.79f,t);var d=(b-a).Normalized();p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(d,SZ)*new Basis(SX,Roll(t));p.Node.Scale=new Vector3(a.DistanceTo(b)*1.05f,big,big);};
                TwoSolid(f,bone,"Croc hide",[TwoRing(-SX*.5f,SY,SZ,fat[k],fat[k]*.77f,16),TwoRing(default,SY,SZ,(fat[k]+fat[k+1])*.5f,(fat[k]+fat[k+1])*.385f,16),TwoRing(SX*.5f,SY,SZ,fat[k+1],fat[k+1]*.77f,16)],TwoCrocJade,Surface.Mint,true);
                foreach(int s in new[]{-1,1})for(int j=0;j<2;j++){float u=-.25f+.5f*j,g=fat[k]*.77f;TwoShard(f,bone,"Croc plate",SX*u+SY*s*g*.41f+SZ*g*.83f,SX*(u-.13f)+SY*s*g*.5f+SZ*(g+.07f),.093f,4,TwoCrocGold,Surface.Mint,.3f,0);}
                if(k is 5 or 8)foreach(int s in new[]{-1,1}){var leg=f.Hub("Croc leg",default);leg.StartAt=.711f;SpUntil(leg,2.823f,0);leg.Animate=(p,t)=>{t+=.711f;var b=bone.Node.Basis.Orthonormalized();p.Node.Position=bone.Node.Position+b*(SY*s*fat[n]*.8f-SZ*.07f)*big;p.Node.Basis=b*new Basis(SZ,s*.5f*MathF.Sin(t*11+n));p.Node.Scale=Vector3.One*big;};TwoPart(f,leg,"Croc hide",TwoSmooth(4,default,SY*s*.21f-SZ*.07f,SY*s*.27f+SX*.09f-SZ*.25f),SX,'F',.075f,TwoCrocJade,Surface.Mint);for(int g=0;g<3;g++)TwoShard(f,leg,"Croc plate",SY*s*.27f+SX*.09f-SZ*.23f,SY*s*(.27f+.05f*(g-1))+SX*(.25f)-SZ*.31f,.027f,4,TwoCrocGold,Surface.Mint,.2f,0);}}
            // Two long halves of a head, forty teeth, and a bite that shuts on the instant.
            float Gape(float t)=>.07f+.71f*(Ease(t,1.231f,1.471f)-Ease(t,1.551f,1.6f))+.23f*Crest((t-2.171f)/.31f);
            foreach(int jaw in new[]{1,-1}){var head=f.Hub("Croc jaw",default);head.StartAt=.711f;SpUntil(head,2.823f,0);head.Animate=(p,t)=>{t+=.711f;var a=P(.77f,t);var b=P(.81f,t);var d=(b-a).Normalized();var ln=TwoAlong(d.Lerp((q-b).Normalized(),.71f*Out(t)).Normalized(),SZ);p.Node.Position=b;p.Node.Basis=ln*new Basis(SX,Roll(t))*new Basis(SY,-jaw*Gape(t)*(jaw>0?1:.61f));p.Node.Scale=Vector3.One*big;};
                TwoFlesh(f,head,"Croc hide",[TwoRing(-SX*.13f+SZ*jaw*.03f,SY,SZ,.24f,jaw>0?.17f:.13f,16),TwoRing(SX*.07f+SZ*jaw*.05f,SY,SZ,.23f,jaw>0?.16f:.09f,16),TwoRing(SX*.31f+SZ*jaw*.03f,SY,SZ,.15f,.08f,16),TwoRing(SX*.61f+SZ*jaw*.03f,SY,SZ,.11f,.065f,16),TwoRing(SX*.79f+SZ*jaw*.04f,SY,SZ,.13f,.075f,16),TwoRing(SX*.91f+SZ*jaw*.03f,SY,SZ,.06f,.04f,16)],TwoCrocJade,Surface.Mint);
                for(int k=0;k<9;k++)foreach(int s in new[]{-1,1}){float u=.19f+.08f*k;float w=k>6?.1f:.13f-.003f*k;TwoShard(f,head,"Croc tooth",SX*u+SY*s*w-SZ*jaw*.01f,SX*u+SY*s*(w+.01f)-SZ*jaw*(k is 2 or 6?.17f:.11f),.023f,4,TwoCrocGold,Surface.Mint,.1f,0);}
                if(jaw>0)foreach(int s in new[]{-1,1}){TwoFlesh(f,head,"Croc hide",[TwoRing(-SX*.03f+SY*s*.13f+SZ*.17f,SX,SY,.09f,.075f,12),TwoRing(-SX*.03f+SY*s*.14f+SZ*.25f,SX,SY,.08f,.065f,12),TwoRing(-SX*.03f+SY*s*.14f+SZ*.29f,SX,SY,.03f,.025f,12)],TwoCrocJade,Surface.Mint);On(f.Ovoid("Croc eye",SX*.03f+SY*s*.17f+SZ*.23f,SX*.5f+SY*s,.11f,.09f,TwoLure,Surface.Mint),head);TwoShard(f,head,"Croc plate",SX*.83f+SY*s*.05f+SZ*.1f,SX*.81f+SY*s*.07f+SZ*.17f,.035f,6,TwoCrocGold,Surface.Mint,.4f,0);}}
            // Water leaves the pool with it, in sheets that stay whole until they land.
            foreach(float at in new[]{1.301f,2.531f})for(int j=0;j<7;j++){int i=j;float an=j*.8976f+side;var o=x*MathF.Cos(an)+flat*MathF.Sin(an)*.7f;var jet=f.Hub("Croc water",default);jet.StartAt=at+.011f*j;SpUntil(jet,at+.471f,0);jet.Animate=(p,t)=>{p.Node.Position=pool+o*(.51f+1.13f*t)+SZ*(2.3f*t-5.9f*t*t);p.Node.Basis=TwoAlong((o*.5f+SZ*(1-3.7f*t)).Normalized(),o.Cross(SZ));p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.07f)*(1-Ease(t,.331f,.451f)));};TwoPlate(f,jet,"Croc water",TwoSmooth(5,-SX*.27f,SX*.05f+SY*.05f,SX*.41f),[.03f,.11f,.15f,.13f,.09f,.01f],SY,.035f,TwoCrocJade,Surface.Mint);}
            FuryReaction(c,m,1.6f,.087f);HcBurst(c,HcWorld(m),1.6f,4.1f,17);Slivers(f,q,go,2.13f,19,TwoCrocGold,1.605f,.16f);Brief(f.Light("Jaws shut",q+face*.5f,3.11f,TwoCrocJade,Surface.Starburst,.87f),1.571f,.231f,.3f);
            // The sickness is what it came for. It is rolled out of the foe and flies home clean.
            if(sick)for(int k=0;k<5;k++){int n=k;float at=1.971f+.053f*k+.031f*side;var drop=f.Hub("Croc pearl",default);drop.StartAt=at;SpUntil(drop,at+.491f,0);drop.Animate=(p,t)=>{float u=Math.Clamp(t/.483f,0,1);var a=q+SZ*(.31f-.13f*n);p.Node.Position=a.Lerp(body()+SZ*.31f,u*u*(3-2*u))+SZ*(1.07f+.13f*n)*Crest(u)+flat*(.31f*Crest(u)*((n%2)*2-1));p.Node.Basis=new Basis(SZ,t*13);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(u,0,.17f));};TwoSolid(f,drop,"Croc pearl",[TwoRing(-SZ*.15f,SX,SY,.02f,.02f,10),TwoRing(-SZ*.05f,SX,SY,.12f,.12f,10),TwoRing(SZ*.05f,SX,SY,.11f,.11f,10),TwoRing(SZ*.21f,SX,SY,.02f,.02f,10)],TwoCrocJade,Surface.Mint,true);}
        }
        Quake(c,1.6f,.089f,.17f);Quake(c,1.871f,.041f,.13f);
        TwoCoat(f,"two_jadecroc",p=>p.Name=="Croc hide"?0:p.Name=="Croc plate"?1:p.Name=="Croc tooth"?2:p.Name=="Croc eye"?3:p.Name=="Croc water"?4:p.Name=="Croc pearl"?5:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Croc ")&&int.TryParse(p.Parent.Name["Croc ".Length..],out int no)?no:11);s.SetShaderParameter("wake",Ease(t,.971f,1.571f)*(1-Ease(t,2.271f,2.671f)));s.SetShaderParameter("fed",sick?Ease(t,1.731f,2.071f)*(1-Ease(t,2.231f,2.571f)):0);});
        TwoStrip(f);
        return 1.381f;
    }

    // ── Auril. A griffin made of a day and a night. Over the line it comes apart, and each half has its own prey.
    float TwoGriffin(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.351f);
        var f=DrillFloor(c,3.351f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var q=HcChest(c,m);bool pair=!TwoStudy!.Off&&!TwoStudy.Solo&&TwoStudy.Foes.Any(i=>i!=m);int other=pair?TwoStudy.Foes.First(i=>i!=m):int.MinValue;var r=pair?HcChest(c,other):q;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.371f,TwoGriffDay);const float part_=1.271f;
        // One road for both until the line. The lion leaps down on the chosen foe, the eagle turns away for the foe that is furthest along.
        Vector3 Sky(float t){float u=Ease(t,.171f,1.071f);var a=body()+SZ*.5f;var b=(q+r)*.5f-x*1.7f+flat*1.51f+SZ*.87f;return a.Lerp(b,u)+SZ*(.71f*Crest(u))-x*(.3f*Ease(t,1.071f,part_));}
        Vector3 Lion(float t){var a=Sky(part_);var prey=q-x*.97f+flat*.17f-SZ*.13f;if(t<part_)return Sky(t);float u=(t-part_)/(1.6f-part_);if(u<1)return a.Lerp(prey,u*u*.6f+u*.4f)+SZ*(.41f*Crest(u));float v=Ease(t,1.871f,2.931f);return (prey+SZ*.05f).Lerp(body()+SZ*.5f,v)+SZ*(1.31f*Crest(v))-SZ*(.17f*Crest((t-1.6f)/.27f));}
        Vector3 Bird(float t){if(!pair)return Lion(t)+LionLie(t)*(SX*.41f+SZ*.41f)*Grow(t);var seat=Lion(Math.Min(t,part_))+LionLie(Math.Min(t,part_))*(SX*.41f+SZ*.41f)*Grow(Math.Min(t,part_));if(t<part_)return seat;var prey=r+SZ*.57f-x*.13f;float u=(t-part_)/(1.6f-part_);if(u<1)return seat.Lerp(prey,u*(.5f+.5f*u))+SZ*(.71f*Crest(u))-flat*(.61f*Crest(u));float v=Ease(t,1.671f,2.931f);return prey.Lerp(body()+SZ*.77f,v)+SZ*(1.57f*Crest(v))-flat*(.9f*Crest(v));}
        float Grow(float t)=>Math.Max(.04f,Ease(t,.131f,.671f)*(1-Ease(t,2.671f,3.091f)))*1.27f;
        Basis Head(Func<float,Vector3> w,float t,Vector3 rest){var d=w(t+.013f)-w(t-.013f);if(d.LengthSquared()<1e-5f)d=rest;d=d.Normalized();d.Z=Math.Clamp(d.Z,-.71f,.71f);return TwoAlong(d.Lerp(rest,.35f).Normalized(),SZ);}
        Basis LionLie(float t){var b=Head(Lion,Math.Clamp(t,.2f,3f),(x-flat*.2f).Normalized());return t<1.55f?b:t<1.9f?TwoAlong((x-flat*.2f).Normalized(),SZ)*new Basis(SY,-.31f*Crest((t-1.55f)/.35f)):b;}
        Basis BirdLie(float t)=>!pair||t<part_?LionLie(t):t is>1.57f and<1.69f?TwoAlong((x-flat*.3f).Normalized(),SZ)*new Basis(SY,-.5f):Head(Bird,Math.Clamp(t,.2f,3f),(x-flat*.3f).Normalized());
        float Loose(float t)=>pair?Ease(t,part_-.051f,part_+.091f):0;
        Piece Seat(string name,Func<float,Vector3> at,Func<float,Basis> lie,Vector3 spot,Func<float,Basis>? turn=null,Func<float,float>? size=null){var h=f.Hub(name,default);h.StartAt=.131f;SpUntil(h,3.093f,0);h.Animate=(p,t)=>{t+=.131f;var b=lie(t);p.Node.Position=at(t)+b*spot*Grow(t);p.Node.Basis=turn==null?b:b*turn(t);p.Node.Scale=Vector3.One*Grow(t)*(size?.Invoke(t)??1);};return h;}
        // The lion: day. Barrel, hips, four legs that run on the air, a tail with a lamp in it, and a mane that opens when the eagle lets go.
        var barrel=Seat("Griffin lion",Lion,LionLie,default);Vector3[] B(float u,float w,float h,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,18);
        TwoFlesh(f,barrel,"Lion hide",[B(-.73f,.09f,.13f,.02f),B(-.59f,.21f,.27f),B(-.31f,.2f,.23f),B(.0f,.21f,.25f),B(.27f,.25f,.33f,.05f),B(.47f,.21f,.29f,.13f),B(.61f,.13f,.17f,.21f)],TwoGriffDay,Surface.Mint);
        var mane=Seat("Griffin mane",Lion,LionLie,SX*.61f+SZ*.27f,null,t=>.77f+.35f*Loose(t));for(int ring=0;ring<2;ring++)for(int k=0;k<13;k++){float a=k*.4833f+ring*.24f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoPlate(f,mane,"Lion mane",TwoSmooth(4,o*.11f-SX*.05f*ring,o*.31f-SX*(.05f+.09f*ring),o*(.47f-.07f*ring)-SX*(.21f+.13f*ring)),[.03f,.08f,.09f,.06f,.01f],SX+o*.3f,.019f,TwoGriffDay,Surface.Mint);}
        var skull=Seat("Griffin skull",Lion,LionLie,SX*.73f+SZ*.31f,t=>new Basis(SY,-.13f*MathF.Sin(t*5)),t=>.83f+.27f*Loose(t));TwoFlesh(f,skull,"Lion hide",[B(-.13f,.13f,.15f),B(.03f,.17f,.18f,.01f),B(.15f,.13f,.13f,-.01f),B(.27f,.09f,.08f,-.03f),B(.33f,.05f,.045f,-.03f)],TwoGriffDay,Surface.Mint);foreach(int s in new[]{-1,1}){On(f.Ovoid("Griffin eye",SX*.15f+SY*s*.1f+SZ*.07f,SX+SY*s,.09f,.07f,TwoLure,Surface.Mint),skull);TwoShard(f,skull,"Lion hide",SX*-.01f+SY*s*.12f+SZ*.13f,-SX*.05f+SY*s*.19f+SZ*.25f,.055f,6,TwoGriffDay,Surface.Mint,.5f,0);TwoShard(f,skull,"Griffin claw",SX*.27f+SY*s*.05f-SZ*.07f,SX*.28f+SY*s*.05f-SZ*.19f,.019f,4,TwoSprayWhite,Surface.Mint,.1f,0);}
        for(int e=0;e<4;e++){int i=e,s=e%2==0?1:-1;bool fore=e<2;float Swing(float t)=>t is>1.43f and<1.87f?(fore?-1.27f+.9f*Ease(t,1.57f,1.63f):.71f):.81f*MathF.Sin(t*15+(fore?0:2.1f)+(s>0?0:.5f));var hip=SX*(fore?.31f:-.53f)+SY*s*.17f-SZ*.11f;var leg=Seat("Griffin leg",Lion,LionLie,hip,t=>new Basis(SY,Swing(t)));TwoPart(f,leg,"Lion hide",TwoSmooth(6,SZ*.07f,SX*(fore?.05f:-.11f)-SZ*.23f,SX*(fore?.0f:.03f)-SZ*.45f,SX*.07f-SZ*.59f),SY,'F',fore?.073f:.087f,TwoGriffDay,Surface.Mint);TwoFlesh(f,leg,"Lion hide",[TwoRing(SX*-.03f-SZ*.6f,SY,SZ,.05f,.05f,10),TwoRing(SX*.07f-SZ*.6f,SY,SZ,.09f,.065f,10),TwoRing(SX*.17f-SZ*.61f,SY,SZ,.05f,.035f,10)],TwoGriffDay,Surface.Mint);for(int g=0;g<4;g++)TwoShard(f,leg,"Griffin claw",SX*.13f+SY*(.045f*(g-1.5f))-SZ*.61f,SX*.27f+SY*(.053f*(g-1.5f))-SZ*.66f,.019f,4,TwoSprayWhite,Surface.Mint,.2f,0);}
        var tail=Seat("Griffin tail",Lion,LionLie,-SX*.69f+SZ*.05f,t=>new Basis(SY,.31f+.21f*MathF.Sin(t*5))*new Basis(SZ,.37f*MathF.Sin(t*7)));TwoPart(f,tail,"Lion hide",TwoSmooth(9,default,-SX*.31f+SZ*.07f,-SX*.57f+SZ*.31f,-SX*.77f+SZ*.61f),SY,'F',.037f,TwoGriffDay,Surface.Mint);for(int k=0;k<5;k++){float a=k*1.2566f;TwoShard(f,tail,"Lion mane",-SX*.75f+SZ*.57f,-SX*(.87f)+SZ*.83f+SY*.1f*MathF.Cos(a)+SX*.1f*MathF.Sin(a),.045f,5,TwoGriffDay,Surface.Mint,.4f,0);}
        // The eagle: night. While they are one beast its head is the head and its wings are the wings.
        var trunk=Seat("Griffin eagle",Bird,BirdLie,default);TwoFlesh(f,trunk,"Eagle down",[B(-.47f,.05f,.05f),B(-.29f,.14f,.13f),B(-.03f,.19f,.18f),B(.19f,.17f,.17f,.03f),B(.37f,.11f,.12f,.11f),B(.47f,.12f,.13f,.17f),B(.61f,.09f,.1f,.17f),B(.67f,.04f,.05f,.15f)],TwoGriffNight,Surface.Mint);TwoPart(f,trunk,"Griffin beak",TwoSmooth(5,SX*.61f+SZ*.17f,SX*.75f+SZ*.17f,SX*.81f+SZ*.05f),SY,'F',.043f,TwoGriffDay,Surface.Mint);foreach(int s in new[]{-1,1}){On(f.Ovoid("Griffin eye",SX*.55f+SY*s*.09f+SZ*.21f,SX*.4f+SY*s,.08f,.06f,TwoLure,Surface.Mint),trunk);TwoShard(f,trunk,"Eagle quill",SX*.47f+SY*s*.08f+SZ*.25f,SX*.29f+SY*s*.15f+SZ*.43f,.037f,5,TwoGriffNight,Surface.Mint,.3f,0);
            foreach(int g in new[]{0,1,2})TwoShard(f,trunk,"Griffin claw",-SX*.05f+SY*s*.11f-SZ*.15f,SX*(.05f+.07f*g)+SY*s*(.13f+.03f*(g-1))-SZ*.33f,.027f,4,TwoGriffDay,Surface.Mint,.3f,0);}
        for(int k=0;k<7;k++){float a=(k-3)*.17f;TwoPlate(f,trunk,"Eagle quill",TwoSmooth(4,-SX*.41f,-SX*(.71f*MathF.Cos(a))+SY*(.6f*MathF.Sin(a)),-SX*(1.03f*MathF.Cos(a))+SY*(1.05f*MathF.Sin(a))),[.03f,.07f,.09f,.08f,.02f],SZ,.015f,TwoGriffNight,Surface.Mint);}
        foreach(int s in new[]{-1,1}){
            float Beat(float t)=>.37f+.63f*MathF.Sin(t*13)*(1-Ease(t,1.131f,1.231f)*(1-Ease(t,1.671f,1.771f)))+(t is>1.131f and<1.72f?.47f*Ease(t,1.131f,1.271f)-.9f*Ease(t,1.541f,1.6f):0);
            var inner=Seat("Griffin wing",Bird,BirdLie,SX*.11f+SY*s*.13f+SZ*.09f,t=>new Basis(SX,s*Beat(t)));TwoPart(f,inner,"Eagle down",TwoSmooth(5,default,SY*s*.31f+SX*.13f+SZ*.03f,SY*s*.71f+SX*.11f),SX,'F',.067f,TwoGriffNight,Surface.Mint);
            for(int k=0;k<8;k++){float u=.09f+.083f*k;TwoPlate(f,inner,"Eagle quill",TwoSmooth(4,SY*s*u+SX*.13f,SY*s*(u+.03f)-SX*.27f,SY*s*(u+.07f)-SX*(.61f+.02f*k)),[.05f,.08f,.085f,.07f,.015f],SZ,.013f,TwoGriffNight,Surface.Mint);TwoPlate(f,inner,"Eagle down",TwoSmooth(3,SY*s*u+SX*.13f+SZ*.02f,SY*s*(u+.02f)-SX*.05f+SZ*.03f,SY*s*(u+.04f)-SX*.27f+SZ*.02f),[.05f,.065f,.055f,.01f],SZ,.015f,TwoGriffNight,Surface.Mint);}
            // The hand of the wing folds one beat late.
            var hand=f.Hub("Griffin wing",default);hand.StartAt=.131f;SpUntil(hand,3.093f,0);hand.Animate=(p,t)=>{t+=.131f;var b=BirdLie(t);var w=b*new Basis(SX,s*Beat(t));p.Node.Position=Bird(t)+b*(SX*.11f+SY*s*.13f+SZ*.09f)*Grow(t)+w*(SY*s*.69f+SX*.11f)*Grow(t);p.Node.Basis=w*new Basis(SX,s*(-.21f+.5f*(Beat(t-.05f)-.37f)));p.Node.Scale=Vector3.One*Grow(t);};TwoPart(f,hand,"Eagle down",TwoSmooth(4,default,SY*s*.27f-SX*.03f,SY*s*.5f-SX*.17f),SX,'F',.047f,TwoGriffNight,Surface.Mint);for(int k=0;k<9;k++){float a=-1.41f+.19f*k;var d=SY*s*MathF.Cos(a)+SX*MathF.Sin(a);var o=SY*s*(.05f*k)-SX*.02f*k;TwoPlate(f,hand,"Eagle quill",TwoSmooth(4,o,o+d*.43f,o+d*(.77f+.023f*k)),[.03f,.06f,.065f,.05f,.01f],SZ,.012f,TwoGriffNight,Surface.Mint);}}
        // Where they part there is a seam of light, and it goes out with the two of them.
        if(pair)for(int k=0;k<9;k++){int n=k;float a=k*.698f;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var chip=f.Hub("Griffin chip",default);chip.StartAt=part_-.031f;SpUntil(chip,part_+.391f,0);chip.Animate=(p,t)=>{float u=t/.42f;p.Node.Position=Sky(part_)+SZ*.31f+o*(.31f+1.31f*u)-SZ*(1.1f*u*u);p.Node.Basis=TwoAlong(o,face)*new Basis(SX,t*9);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(u,0,.13f)*(1-Ease(u,.61f,.97f)));};TwoShard(f,chip,n%2==0?"Lion mane":"Eagle quill",-SX*.17f,SX*.31f,.047f,4,n%2==0?TwoGriffDay:TwoGriffNight,Surface.Mint,.3f,0);}
        FuryReaction(c,m,1.6f,.101f);HcBurst(c,HcWorld(m),1.6f,4.5f,20);Slivers(f,q,x,2.31f,21,TwoGriffDay,1.605f,.16f);Brief(f.Light("Lion lands",q+face*.6f,3.41f,TwoGriffDay,Surface.Starburst,.88f),1.571f,.241f,.3f);
        var claws=f.Hub("Griffin rake",default);for(int k=0;k<4;k++){float w=(k-1.5f)*.17f;var rake=TwoPlate(f,claws,"Lion rake",TwoSmooth(6,q+face*.37f+x*(w-.27f)+SZ*.61f,q+face*.45f+x*w,q+face*.37f+x*(w+.31f)-SZ*.57f),[.01f,.04f,.057f,.06f,.047f,.03f,.005f],face,.013f,TwoGriffDay,Surface.Mint);Brief(rake,1.601f+.009f*k,.371f,.2f);}
        if(pair){FuryReaction(c,other,1.6f,.053f);HcBurst(c,HcWorld(other),1.6f,2.9f,11);Slivers(f,r,-SZ,1.61f,13,TwoGriffNight,1.605f,.14f);Brief(f.Light("Eagle strikes",r+face*.5f,2.61f,TwoStarSpot,Surface.Starburst,.83f),1.571f,.211f,.3f);TwoDrawn(f,c,other,1.671f,.9f,.6f,TwoTide,()=>Bird(2.1f),.47f);}

        Quake(c,1.6f,.083f,.16f);
        TwoCoat(f,"two_griffin",p=>p.Name=="Lion hide"?0:p.Name=="Lion mane"?1:p.Name is "Eagle quill"?2:p.Name=="Eagle down"?3:p.Name=="Griffin eye"?4:p.Name is "Griffin claw" or "Griffin beak"?5:p.Name=="Lion rake"?6:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.671f,1.271f)*(1-Ease(t,2.271f,2.771f)));s.SetShaderParameter("loose",Loose(t)*(1-Ease(t,1.731f,2.131f)));});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Nyxar. A range of mountains stands up behind the foe with the evening on it. Then the horizon shuts.
    float TwoMountainJaws(Casting c)
    {
        c.Beats(1.011f,1.383f,2.411f,3.391f);
        var f=DrillFloor(c,3.391f);int m=c.Marks[0];bool alone=!TwoStudy!.Foes.Any(i=>i!=m),worse=alone&&TwoStudy.Awake;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m) with{Z=0};var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoPeakDusk);const float second=1.971f;var hinge=foot-flat*1.03f-x*.31f;
        TwoGround(f,"two_ground_fork",3,foot-x*.11f-flat*.07f,2.23f,1.71f,x,.131f,3.351f,TwoPeakDusk,TwoGriffDay,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.571f)*(1-Ease(t,2.371f,2.771f))));
        float Up(float t)=>Ease(t,.251f,.911f)-Ease(t,2.471f,3.171f);
        // Shut: one means the peaks of the two ranges have gone between each other.
        float Shut(float t){float a=Ease(t,1.431f,1.6f)-(alone?.83f:.61f)*Ease(t,1.671f,alone?1.831f:2.031f);if(alone)a+=.83f*Ease(t,1.871f,second)-.61f*Ease(t,second+.071f,2.371f);return a;}
        for(int jaw=0;jaw<2;jaw++){
            bool high=jaw==0;var range=f.Hub("Peak range",default);range.Animate=(p,t)=>{float s=Shut(t);p.Node.Position=hinge-SZ*(3.3f*(1-Up(t)));
                // The far range begins as a skyline and comes over like a lid. The near one lies in the grass and lifts to meet it.
                p.Node.Basis=TwoAlong(flat,SZ)*new Basis(SY,high?-1.503f-.17f*Crest((t-1.231f)/.29f)+.67f*s:.21f-.71f*s);p.Node.Scale=Vector3.One*(worse&&t>1.831f?1.11f:1.0f);};
            // Seven mountains behind, six in front. Each is one great shape with a lit side, a dark side and its own cap.
            int peaks=high?7:6;for(int k=0;k<peaks;k++){
                float a=(k-(peaks-1)*.5f)/((peaks-1)*.5f);float tall=high?(2.11f+.97f*(((k*3+1)%4)/3f))*(1-.31f*a*a):(1.07f+.37f*(k%2))*(1-.17f*a*a);float fat=high?.59f:.43f;
                // Far peaks grow out of the edge and lean inward, so they stand against the sky and later point down over the foe.
                var seat=high?SX*(.31f-.13f*a*a)+SY*(1.53f*a):SX*(1.71f-.61f*a*a)+SY*(1.37f*a);var up=high?(SX*.97f-SZ*(.31f+.27f*(1-a*a))).Normalized():(SZ*.93f-SX*.27f).Normalized();var across=up.Cross(SY).Normalized();
                Vector3[] P(float h,float r,float turn)=>Enumerable.Range(0,7).Select(j=>{float an=j*Mathf.Tau/7+turn;float jag=1+.21f*MathF.Sin(j*2.7f+k*1.9f);return seat+up*(tall*h)+(SY*MathF.Cos(an)+across*MathF.Sin(an)*.71f)*(fat*r*jag)+SY*(.07f*h*MathF.Sin(k*2.3f));}).ToArray();
                TwoSolid(f,range,"Peak rock",[P(-.17f,1.13f,0),P(.13f,.97f,.05f),P(.37f,.69f,.09f),P(.61f,.41f,.05f)],TwoPeakDusk,Surface.Mint);TwoSolid(f,range,"Peak snow",[P(.57f,.51f,.05f),P(.65f,.41f,.05f),P(.81f,.21f,.1f),P(1f,.02f,.1f)],TwoPeakSnow,Surface.Mint);
            }
            if(high)TwoPlate(f,range,"Peak land",TwoSmooth(10,SX*.19f-SY*1.83f,SX*.29f,SX*.19f+SY*1.83f),[.13f,.27f,.35f,.39f,.41f,.43f,.41f,.39f,.35f,.27f,.13f],SZ,.19f,TwoPeakDusk,Surface.Mint);else TwoPlate(f,range,"Peak land",TwoSmooth(10,SX*.71f-SY*1.61f,SX*1.61f-SY*.83f,SX*1.73f,SX*1.61f+SY*.83f,SX*.71f+SY*1.61f),[.05f,.19f,.27f,.31f,.33f,.35f,.33f,.31f,.27f,.19f,.05f],SZ,.13f,TwoPeakDusk,Surface.Mint);
        }
        // A small sun goes down behind them. It is the last light there is, and the jaws put it out.
        var sun=f.Hub("Peak sun",default);sun.StartAt=.511f;SpUntil(sun,1.631f,0);sun.Animate=(p,t)=>{t+=.511f;p.Node.Position=hinge-flat*.71f+SZ*(.41f+2.91f*Ease(t,.511f,1.071f)-2.31f*Ease(t,1.171f,1.6f))-x*.21f;p.Node.Basis=TwoAlong(flat,SZ);p.Node.Scale=Vector3.One*Math.Max(.03f,1-Ease(t,1.571f,1.621f));};TwoSolid(f,sun,"Peak sun",[TwoRing(-SX*.47f,SY,SZ,.07f,.07f,24),TwoRing(-SX*.31f,SY,SZ,.41f,.41f,24),TwoRing(default,SY,SZ,.53f,.53f,24),TwoRing(SX*.31f,SY,SZ,.41f,.41f,24),TwoRing(SX*.47f,SY,SZ,.07f,.07f,24)],TwoGriffDay,Surface.Mint,true);
        // Long and short tongues stand round its edge. They are the first thing the peaks cut off.
        for(int k=0;k<18;k++){float a=k*.34907f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);float far=k%2==0?.41f:.21f;TwoFlesh(f,sun,"Peak flare",Enumerable.Range(0,5).Select(j=>{float v=j/4f;var bend=o.Cross(SX)*(.17f*v*v);return TwoRing(o*(.49f+far*v)+bend,o.Cross(SX),SX,.085f*(1-v)+.004f,.05f*(1-v)+.004f,8);}).ToArray(),TwoGriffDay,Surface.Mint);}
        foreach(float at in alone?new[]{1.6f,second}:new[]{1.6f}){bool big=at==1.6f;FuryReaction(c,m,at,big?.097f:.071f);HcBurst(c,HcWorld(m),at,big?4.5f:3.7f,big?20:15);Quake(c,at,big?.091f:.071f,.17f);Slivers(f,q,big?SZ:-flat,2.27f,21,TwoPeakSnow,at+.005f,.16f);Brief(f.Light("Horizon shuts",q+face*.6f,3.37f,big?TwoPeakSnow:TwoGriffDay,Surface.Starburst,.87f),at-.029f,.231f,.3f);
            // Snow comes down off both ranges when they meet.
            for(int k=0;k<11;k++){int n=k;float a=k*.5712f+at;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);var lump=f.Hub("Peak fall",default);lump.StartAt=at+.007f*k;SpUntil(lump,at+.671f,0);lump.Animate=(p,t)=>{var w=q+SZ*.31f+o*(.61f+2.1f*t)+SZ*(1.3f*t-5.3f*t*t);if(w.Z<.07f)w.Z=.07f;p.Node.Position=w;p.Node.Basis=new Basis((o.Cross(SZ)+SZ*.2f).Normalized(),-t*9);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.05f)*(1-Ease(t,.471f,.651f)))*(.7f+.4f*(n%3)*.5f);};TwoShard(f,lump,"Peak snow",-SZ*.09f,SZ*.13f,.13f,5,TwoPeakSnow,Surface.Mint,.5f,k);}}
        TwoCoat(f,"two_mountainjaws",p=>p.Name=="Peak rock"?0:p.Name=="Peak snow"?1:p.Name=="Peak land"?2:p.Name=="Peak sun"?3:p.Name=="Peak flare"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.911f,1.383f)*(1-Ease(t,2.331f,2.671f)));s.SetShaderParameter("night",Ease(t,1.171f,1.6f)*(1-.6f*Ease(t,2.471f,2.971f)));s.SetShaderParameter("hit",Math.Max(Crest((t-1.571f)/.21f),alone?Crest((t-second+.03f)/.21f):0));});
        TwoStrip(f);
        return 1.383f;
    }
}
