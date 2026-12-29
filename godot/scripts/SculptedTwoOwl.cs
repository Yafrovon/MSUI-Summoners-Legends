using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Moon Owl. It keeps the night for those who sleep in it. Everything it lends is a thing of the night: a small winter
// under glass, a flower that opens for the moon, a rabbit that lives there, a horse drawn between the stars.
public partial class Valley
{
    static readonly Color TwoMoonMilk=new("eef4ff"),TwoMoonBlue=new("8fb8ff"),TwoNightDeep=new("2b3f8f"),TwoMoonLeaf=new("5fd6b0"),TwoMoonSilver=new("c4d0ea"),TwoDreamRose=new("e7a6ff"),TwoCakeGold=new("ffe29a"),TwoBurr=new("7a2438"),TwoCoalGlass=new("3a2f5c"),TwoGateStone=new("b9b4d8");

    // ── Spark. The owl carries a little winter under glass across the field and lets it fall over a foe. Inside it time
    // comes down as slowly as snow.
    float TwoWinterGlobe(Casting c)
    {
        c.Beats(.571f,.879f,1.671f,2.437f);
        var f=DrillFloor(c,2.437f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);var body=TwoBody(c);Vector3 Talons()=>body()-SZ*.37f;var over=foot+SZ*3.13f;
        SocketLight(f,Talons,.007f,.271f,TwoMoonBlue);
        float Size(float t)=>Math.Max(.05f,.09f+.31f*Ease(t,.071f,.311f)+.6f*Ease(t,.571f,.871f))*(held?1-.87f*Ease(t,1.871f,2.297f):1);
        Vector3 At(float t){float u=Ease(t,.611f,.871f);var home=Talons();var a=home.Lerp(over,u)+SZ*(.31f*Crest(u));float drop=Ease(t,.879f,1.05f);a=a.Lerp(foot+SZ*.05f,drop*drop)+SZ*(.17f*Crest((t-1.053f)/.17f));return held?a.Lerp(home,Ease(t,1.891f,2.341f))+SZ*(1.7f*Crest(Ease(t,1.891f,2.341f))):a;}
        Basis Turn(float t)=>new Basis(SZ,t*1.3f+2.7f*(1-Ease(t,.091f,.871f)))*new Basis(SX,.61f*(1-Ease(t,.471f,.831f))+(held?.7f*Ease(t,1.871f,2.171f):0));
        var globe=f.Hub("Winter globe",default);globe.StartAt=.071f;SpUntil(globe,held?2.347f:1.213f,0);globe.Animate=(p,t)=>{t+=.071f;p.Node.Position=At(t);p.Node.Basis=Turn(t);p.Node.Scale=Vector3.One*Size(t);};
        // The dome is openwork: frost ferns and stars with clear night between them, so that the foe is seen inside.
        Vector3[] D(float z,float r)=>TwoRing(SZ*z,SX,SY,r,r,24);
        TwoSolid(f,globe,"Globe glass",[D(.19f,.91f),D(.53f,1.11f),D(.93f,1.19f),D(1.37f,1.13f),D(1.77f,.91f),D(2.07f,.57f),D(2.21f,.13f)],TwoMoonBlue,Surface.Mint,true);
        // An open silver foot, turned in three steps, with owls' eyes let into it.
        foreach(var (z,r,g) in new[]{(.03f,1.17f,.093f),(.13f,1.03f,.071f),(.23f,.95f,.053f)})TwoPart(f,globe,"Globe silver",Enumerable.Range(0,41).Select(j=>SX*(r*MathF.Cos(j*.15708f))+SY*(r*MathF.Sin(j*.15708f))+SZ*z).ToArray(),SZ,'J',g,TwoMoonSilver,Surface.Bronze);
        for(int k=0;k<8;k++){float a=k*.7854f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);On(f.Ovoid("Globe eye",o*1.19f+SZ*.09f,o,.17f,.13f,TwoCakeGold,Surface.Mint),globe);}
        TwoShard(f,globe,"Globe silver",SZ*2.17f,SZ*2.53f,.11f,8,TwoMoonSilver,Surface.Bronze,.3f,0);
        // The snow. It whirls when the glass lands and then almost stops.
        float Still(float t)=>t<1.05f?t*1.9f:1.995f+1.31f*(1-MathF.Exp(-(t-1.05f)*5.1f))+.13f*(t-1.05f);
        for(int k=0;k<19;k++){
            int n=k;float a0=k*2.399f,r0=.27f+.59f*((k*7%19)/19f);var flake=f.Hub("Flake",default);flake.StartAt=.311f;SpUntil(flake,held?2.171f:1.213f,0);
            flake.Animate=(p,t)=>{t+=.311f;float s=Still(t);float a=a0+s*2.3f,z=.37f+1.61f*(1-(((n*.271f)+s*.31f)%1f));p.Node.Position=At(t)+Turn(t)*(SX*(r0*MathF.Cos(a))+SY*(r0*MathF.Sin(a))+SZ*z)*Size(t);p.Node.Basis=new Basis((SX+SZ*.5f).Normalized(),s*3+n);p.Node.Scale=Vector3.One*Size(t)*Math.Max(.03f,Ease(t,.311f,.571f));};
            for(int j=0;j<3;j++){float b=j*1.0472f;var o=SX*MathF.Cos(b)+SY*MathF.Sin(b);TwoShard(f,flake,"Snow",-o*.093f,o*.093f,.023f,4,TwoMoonMilk,Surface.Mint,.5f,0);}
        }
        FuryReaction(c,m,1.05f,.053f);HcBurst(c,HcWorld(m),1.05f,3.1f,10);Quake(c,1.05f,.031f,.11f);Slivers(f,q+face*.3f,x,1.61f,held?9:22,TwoMoonMilk,1.053f,.13f);Brief(f.Light("Globe lands",q+face*.9f,3.07f,TwoMoonBlue,Surface.Starburst,.83f),1.021f,.231f,.3f);
        if(!held)for(int k=0;k<11;k++){
            // It does not take. The glass breaks outward and the pieces fall away from the foe.
            int n=k;float a=k*.5712f;var o=x*MathF.Cos(a)+(face with{Z=0}).Normalized()*MathF.Sin(a);var bit=f.Hub("Broken glass",default);bit.StartAt=1.187f;SpUntil(bit,1.871f+.021f*k,0);float life=.684f+.021f*k;
            bit.Animate=(p,t)=>{p.Node.Position=foot+o*(1.11f+2.1f*t)+SZ*Math.Max(.07f,.43f+.17f*(n%5)+2.3f*t-5.1f*t*t);p.Node.Basis=new Basis((o+SZ*.3f).Normalized(),t*7+n);p.Node.Scale=Vector3.One*Math.Max(.03f,1-Ease(t,life-.21f,life-.02f));};
            TwoCut(f,bit,"Globe pane",[SX*.31f,SX*.07f+SZ*.27f,-SX*.23f+SZ*.09f,-SX*.17f-SZ*.21f,SX*.13f-SZ*.17f],SY*.031f,TwoMoonBlue,Surface.Mint,.03f);
        }
        TwoCoat(f,"two_winterglobe",p=>p.Name=="Globe glass"?0:p.Name=="Globe silver"?1:p.Name=="Globe eye"?2:p.Name=="Snow"?3:p.Name=="Globe pane"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.371f,.771f)*(1-Ease(t,1.871f,2.271f)));s.SetShaderParameter("cold",Ease(t,1.021f,1.271f));});
        TwoStrip(f);
        return .879f;
    }

    // ── Moonlit Watch. A flower that opens only for the moon. One vine stitches the whole party into the night.
    float TwoMoonflowers(Casting c)
    {
        c.Beats(.691f,.887f,1.731f,2.751f);
        var f=DrillFloor(c,2.751f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();int own=c.Who.Id;var home=HcChest(c,own);
        Vector3 Ground(int i){var p=HcFoot(c,order[i]);p.Z=0;return p-flat*.57f;}
        int many=order.Length;var pits=Enumerable.Range(0,many+1).Select(i=>i==0?Ground(0)-x*1.47f:i==many?Ground(many-1)+x*1.47f:(Ground(i-1)+Ground(i))*.5f).ToArray();
        SocketLight(f,()=>home,.007f,.217f,TwoMoonLeaf);
        // One opening for each place where the vine goes through the lawn.
        for(int i=0;i<=many;i++)TwoGround(f,"two_ground_moon",0,pits[i],.73f,.59f,x,.151f+.107f*i,2.271f+.107f*i,TwoMoonLeaf,TwoMoonMilk,5,(s,t)=>s.SetShaderParameter("run",Ease(t,.571f,1.05f)*(1-Ease(t,1.971f,2.271f))));
        Vector3 Way(int i,float u){var a=pits[i];var b=pits[i+1];float high=HcCrown(c,order[i]).Z+.93f;return a.Lerp(b,u)+SZ*(high*MathF.Pow(MathF.Max(0,MathF.Sin(MathF.PI*u)),.61f)-.11f)-flat*(.31f*MathF.Sin(MathF.PI*u))+x*(.09f*MathF.Sin(u*19));}
        const int links=15;
        for(int i=0;i<many;i++){
            int no=i;float lag=.107f*i;
            // The vine runs through from the owl's end to the far end, and leaves the same way.
            float Has(float u,float t)=>Ease(t,.231f+lag+.271f*u,.311f+lag+.271f*u)*(1-Ease(t,2.031f+lag+.171f*u,2.111f+lag+.171f*u));
            for(int k=0;k<links;k++){
                int n=k;float u=(k+.5f)/links,g=.083f*(1.17f-.4f*MathF.Sin(MathF.PI*u));var link=f.Hub($"Vine link {k}",default);link.Animate=(p,t)=>{var a=Way(no,u-.5f/links);var b=Way(no,u+.5f/links);var sway=x*(.05f*MathF.Sin(t*2.1f+u*5))*MathF.Sin(MathF.PI*u);p.Node.Position=(a+b)*.5f+sway;p.Node.Basis=TwoAlong(b-a,flat)*new Basis(SX,n*.9f);float h=Math.Max(.02f,Has(u,t));p.Node.Scale=new Vector3(a.DistanceTo(b)*1.13f*Math.Max(.05f,h),h,h);};
                TwoSolid(f,link,"Night vine",[TwoRing(-SX*.5f,SY,SZ,g,g*.83f,7),TwoRing(default,SY,SZ,g*1.13f,g*.93f,7,.2f),TwoRing(SX*.5f,SY,SZ,g,g*.83f,7,.4f)],TwoMoonLeaf,Surface.Bark,true);
                if(k%2==1&&k!=7){float s=k%4==1?1:-1;TwoPlate(f,link,"Night leaf",TwoSmooth(6,SY*s*g*.7f,SY*s*.27f+SZ*.09f,SY*s*.53f+SZ*.03f,SY*s*.71f-SZ*.13f),[.02f,.09f,.14f,.15f,.12f,.07f,.01f],SX,.019f,TwoMoonLeaf,Surface.Mint);}
            }
            // The bell hangs from the crown of the arch. Shut it is a twist of silver, open it is as wide as a head.
            var top=Way(i,.5f)-SZ*.11f;float bloom0=.671f+lag*.5f;
            float Open(float t)=>Ease(t,bloom0,1.03f)-Ease(t,1.831f,2.071f);
            var bell=f.Hub("Moon bell",default);bell.Animate=(p,t)=>{p.Node.Position=top-SZ*.13f+x*(.05f*MathF.Sin(t*2.1f+2.5f));p.Node.Basis=TwoAlong(SX,SZ)*new Basis(SX,.13f*MathF.Sin(t*3+no))*new Basis(SZ,(1-Open(t))*1.9f);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.471f+lag,.711f+lag)*(1-Ease(t,2.031f+lag,2.171f+lag)));};
            TwoShard(f,bell,"Moon pistil",default,-SZ*.67f,.071f,7,TwoCakeGold,Surface.Mint,.8f,0);TwoShard(f,bell,"Night vine",SZ*.19f,-SZ*.17f,.15f,7,TwoMoonLeaf,Surface.Bark,.5f,0);
            for(int k=0;k<7;k++){
                float a=k*.8976f;var petal=f.Hub("Moon petal",default);petal.Animate=(p,t)=>{var b=bell.Node.Basis.Orthonormalized();p.Node.Position=bell.Node.Position;p.Node.Basis=b*new Basis(SZ,a)*new Basis(SY,.13f-1.01f*Open(t));p.Node.Scale=bell.Node.Scale;};
                TwoPlate(f,petal,"Moon petal",TwoSmooth(7,-SZ*.05f,-SZ*.31f+SX*.03f,-SZ*.61f+SX*.09f,-SZ*.83f+SX*.27f),[.06f,.13f,.19f,.24f,.25f,.21f,.13f,.02f],SX,.017f,TwoMoonMilk,Surface.Mint);
            }
            // Three drops of moonlight fall from each bell.
            int m=order[i];var head=HcCrown(c,m);
            for(int k=0;k<3;k++){float go=.941f+.143f*k;int n=k;var drop=f.Hub("Moon drop",default);drop.StartAt=go;SpUntil(drop,go+.211f,0);var from=top-SZ*.71f;drop.Animate=(p,t)=>{float u=t/.109f;p.Node.Position=from.Lerp(head+x*(.11f*(n-1)),Math.Min(1,u*u));p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.03f)*(1-Ease(t,.121f,.205f)));};TwoShard(f,drop,"Moon drop",-SZ*.13f,SZ*.29f,.107f,8,TwoMoonMilk,Surface.Mint,.2f,0);}
            Brief(f.Light("Moonlight",HcChest(c,m)+face*.4f,2.37f,TwoMoonMilk,Surface.Corona,.67f),1.041f,.471f,.4f);
        }
        TwoCoat(f,"two_moonflower",p=>p.Name=="Night vine"?0:p.Name=="Night leaf"?1:p.Name=="Moon petal"?2:p.Name is "Moon pistil" or "Moon drop"?3:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Vine link ")&&int.TryParse(p.Parent.Name["Vine link ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,.571f,1.05f)*(1-Ease(t,1.871f,2.171f)));});
        TwoStrip(f);
        return .887f;
    }

    // ── Night Flight. Seven strings of moonlight between two horns. One feather is drawn over them, and everyone is awake.
    float TwoMoonLyre(Casting c)
    {
        c.Beats(.631f,.791f,1.671f,2.731f);
        var f=DrillFloor(c,2.731f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcChest(c,c.Who.Id);var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var stand=mid-flat*2.07f;
        SocketLight(f,()=>home,.007f,.217f,TwoMoonBlue);DenTrail(f,home,stand+SZ*.1f,SZ*1.3f,TwoMoonBlue,.051f,.171f,.87f);
        TwoGround(f,"two_ground_moon",1,stand,2.31f,1.27f,x,.171f,2.631f,TwoMoonBlue,TwoMoonMilk,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.791f,1.05f)*(1-Ease(t,1.871f,2.271f))));
        float Up(float t)=>Ease(t,.251f,.631f)-Ease(t,2.031f,2.471f);
        var lyre=f.Hub("Lyre",default);lyre.Animate=(p,t)=>{p.Node.Position=stand-SZ*(5.1f*(1-Up(t)))+SZ*(.93f+.05f*MathF.Sin(t*2.3f));p.Node.Basis=new Basis(x.Cross(SZ).Normalized(),.031f*MathF.Sin(t*17)*Ease(t,.931f,1.05f)*(1-Ease(t,1.171f,1.571f)));};
        // The bowl is an owl's face cut in moonstone. The horns are its brows, carried up.
        Vector3 E(float a,float b,float o=0)=>x*a+SZ*b+flat*o;
        TwoSolid(f,lyre,"Lyre bowl",[TwoRing(SZ*.11f,x,flat,.61f,.31f,18),TwoRing(SZ*.37f,x,flat,1.07f,.47f,18),TwoRing(SZ*.79f,x,flat,1.27f,.53f,18),TwoRing(SZ*1.13f,x,flat,1.13f,.43f,18),TwoRing(SZ*1.31f,x,flat,.77f,.27f,18)],TwoMoonSilver,Surface.Mint,true);
        foreach(int s in new[]{-1,1}){
            TwoPart(f,lyre,"Lyre horn",TwoSmooth(26,E(s*.81f,1.07f),E(s*1.37f,1.51f),E(s*1.53f,2.27f),E(s*1.17f,2.97f),E(s*1.13f,3.53f),E(s*1.57f,3.93f)),flat,'F',.151f,TwoMoonSilver,Surface.Mint);
            On(f.Ovoid("Lyre eye",E(s*.49f,.77f,.47f),flat,.57f,.21f,TwoCakeGold,Surface.Mint),lyre);
            TwoPart(f,lyre,"Lyre gilt",Enumerable.Range(0,25).Select(j=>E(s*.49f+.37f*MathF.Cos(j*.2618f),.77f+.37f*MathF.Sin(j*.2618f),.5f)).ToArray(),flat,'V',.057f,TwoCakeGold,Surface.Bronze);
            for(int k=0;k<5;k++)TwoShard(f,lyre,"Lyre horn",E(s*(1.47f-.05f*k),1.77f+.29f*k),E(s*(1.83f-.03f*k),2.03f+.33f*k),.077f,5,TwoMoonSilver,Surface.Mint,.3f,0);
        }
        TwoShard(f,lyre,"Lyre gilt",E(0,.67f,.53f),E(0,.37f,.67f),.093f,6,TwoCakeGold,Surface.Bronze,.3f,0);
        TwoPart(f,lyre,"Lyre horn",TwoSmooth(12,E(-1.21f,3.13f),E(-.5f,3.25f),E(.5f,3.25f),E(1.21f,3.13f)),flat,'J',.111f,TwoMoonSilver,Surface.Mint);
        const int strings=7;
        for(int k=0;k<strings;k++){
            int n=k;float y=(k-3)*.271f,pluck=.811f+.031f*k;var cord=f.Hub($"String {k}",default);
            cord.Animate=(p,t)=>{float v=Math.Max(0,t-pluck),shake=t<pluck?0:MathF.Exp(-v*3.1f)*MathF.Sin(v*(61+5*n));p.Node.Position=lyre.Node.Position+SZ*2.19f+x*(y+.063f*shake);p.Node.Basis=TwoAlong(SZ,flat);p.Node.Scale=new Vector3(1,1+2.1f*Math.Abs(shake),1);};
            TwoSolid(f,cord,"Lyre string",[TwoRing(-SX*1.03f,SY,SZ,.027f,.027f,6),TwoRing(default,SY,SZ,.037f,.037f,6),TwoRing(SX*1.03f,SY,SZ,.027f,.027f,6)],TwoMoonMilk,Surface.Mint,true);
        }
        // One of the owl's own feathers plays it.
        var quill=f.Hub("Quill",default);quill.StartAt=.391f;SpUntil(quill,1.891f,0);quill.Animate=(p,t)=>{t+=.391f;float u=Ease(t,.391f,.771f),v=Ease(t,.791f,1.031f),w=Ease(t,1.371f,1.871f);var start=stand+E(-1.03f,3.23f,.47f);var end=stand+E(1.13f,2.89f,.47f);var a=home.Lerp(start,u)+SZ*(1.3f*Crest(u));p.Node.Position=(t<.79f?a:start.Lerp(end,v)).Lerp(home,w)+SZ*(1.7f*Crest(w));p.Node.Basis=TwoAlong(SZ*.9f-x*(.5f-.9f*v)+flat*.3f,flat);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.391f,.551f)*(1-Ease(t,1.731f,1.883f)));};
        TwoPlate(f,quill,"Quill",TwoSmooth(9,-SX*.41f,SX*.11f,SX*.67f+SY*.05f,SX*1.13f+SY*.17f),[.02f,.03f,.11f,.17f,.2f,.21f,.19f,.15f,.09f,.01f],SZ,.021f,TwoMoonMilk,Surface.Mint);
        int i=0;foreach(int m in c.Marks.OrderBy(q=>HcFoot(c,q).Dot(x))){
            // A chord is three solid rings, one inside the other, that open as they go.
            int n=i++;var to=HcChest(c,m);var from=stand+E((n-1)*.71f,3.03f,.5f);
            for(int k=0;k<3;k++){float go=.861f+.027f*k,land=1.05f+.071f*k;int r=k;var note=f.Hub("Chord",default);note.StartAt=go;SpUntil(note,land+.291f,0);var way=(to-from).Normalized();note.Animate=(p,t)=>{t+=go;float u=Math.Clamp((t-go)/(land-go),0,1),v=Math.Max(0,t-land);p.Node.Position=from.Lerp(to,u)-SZ*(.51f*Ease(v,0,.27f));p.Node.Basis=TwoAlong(way.Lerp(SZ,Ease(t,land-.05f,land+.05f)),x+flat*.1f);p.Node.Scale=new Vector3(1,1,1)*Math.Max(.03f,(.27f+.73f*u+.7f*v)*(1-Ease(v,.171f,.285f)));};
                float rr=.41f+.17f*k;TwoPart(f,note,"Chord",Enumerable.Range(0,33).Select(j=>SY*(rr*MathF.Cos(j*.19635f))+SZ*(rr*MathF.Sin(j*.19635f))+SX*(.05f*MathF.Sin(j*.19635f*(3+r)))).ToArray(),SX,'V',.053f,TwoMoonBlue,Surface.Mint);}
            Brief(f.Light("Chord lands",to+face*.4f,2.31f,TwoMoonBlue,Surface.Corona,.7f),1.041f,.431f,.4f);
        }
        Quake(c,1.05f,.019f,.1f);
        TwoCoat(f,"two_moonlyre",p=>p.Name=="Lyre bowl"?0:p.Name=="Lyre horn"?1:p.Name=="Lyre string"?2:p.Name is "Lyre eye" or "Lyre gilt"?3:p.Name=="Quill"?4:p.Name=="Chord"?5:-1,(p,s,t)=>{int no=p.Parent!.Name.StartsWith("String ")&&int.TryParse(p.Parent.Name["String ".Length..],out int k)?k:0;s.SetShaderParameter("wake",Ease(t,.591f,.931f)*(1-Ease(t,1.971f,2.271f)));s.SetShaderParameter("pluck",t<.811f+.031f*no?0:MathF.Exp(-(t-.811f-.031f*no)*2.3f));s.SetShaderParameter("hue",no/6f);});
        TwoStrip(f);
        return .791f;
    }

    // ── Mend. A quilt sewn out of good nights. It is big enough for everyone, and nothing gets under it.
    float TwoNightQuilt(Casting c)
    {
        c.Beats(.691f,.873f,1.771f,2.771f);
        var f=DrillFloor(c,2.771f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();int own=c.Who.Id;var home=HcChest(c,own)+SZ*.5f;var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();var mid=order.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/order.Length;mid.Z=0;
        SocketLight(f,()=>home,.007f,.311f,TwoDreamRose);
        const int rows=4;int each=4,cols=each*order.Length;const float w=.57f;
        for(int i=0;i<cols;i++)for(int j=0;j<rows;j++){
            int a=i,b=j,who=i/each,col=i%each;int m=order[who];var q=HcFoot(c,m);q.Z=0;float tall=HcCrown(c,m).Z;float lag=.011f*(a+b);
            // Spread out in the air: a slow sea of squares, a little higher in the middle.
            Vector3 Sheet(float t){float u=a-(cols-1)*.5f,v=b-(rows-1)*.5f;return mid-flat*.71f+x*(u*w)+(SZ*.73f-flat*.67f).Normalized()*(-v*w)+SZ*(3.37f+.19f*MathF.Sin(u*.7f+t*4.1f)+.11f*MathF.Sin(v*1.7f-t*5.3f));}
            // Round one friend: from the shoulders down the back and sides, open in front.
            Vector3 Wrap(float t){float th=(col-1.5f)*.83f;var o=(-flat*MathF.Cos(th)+x*MathF.Sin(th));float r=.61f+.13f*b+.03f*MathF.Sin(t*3+a);return q+o*r+SZ*Math.Max(.17f,tall*.93f-b*tall*.27f);}
            Basis Lay(float t){float u=a-(cols-1)*.5f;var along=(x+SZ*(.13f*MathF.Cos(u*.7f+t*4.1f))).Normalized();var n=(flat*.73f+SZ*.67f).Normalized();return new Basis(along,n.Cross(along).Normalized(),n);}
            Basis Hug(float t){float th=(col-1.5f)*.83f;var o=(-flat*MathF.Cos(th)+x*MathF.Sin(th)).Normalized();var side=SZ.Cross(o).Normalized();var n=(o+SZ*.21f).Normalized();return new Basis(side,n.Cross(side).Normalized(),n);}
            var patch=f.Hub($"Patch {(a*5+b*3)%7}",default);patch.StartAt=.091f;SpUntil(patch,2.671f,0);
            patch.Animate=(p,t)=>{t+=.091f;float go=Ease(t,.091f+lag,.531f+lag),wrap=Ease(t,.853f+.011f*b,1.05f+.017f*b),off=Ease(t,1.931f+lag,2.391f+lag),flight=Ease(t,2.231f+lag*.5f,2.631f);
                var pos=home.Lerp(Sheet(t),go)+SZ*(.5f*Crest(go));pos=pos.Lerp(Wrap(t),wrap);pos=pos.Lerp(Sheet(t),off).Lerp(home,flight);p.Node.Position=pos;
                var qa=Lay(t).GetRotationQuaternion();var qb=Hug(t).GetRotationQuaternion();p.Node.Basis=new Basis(qa.Slerp(qb,Math.Clamp(wrap-off,0,1)))*new Basis(SX,(1-go)*4.1f+flight*5.3f);p.Node.Scale=Vector3.One*Math.Max(.03f,(.17f+.83f*go)*(1-.9f*flight));};
            float h=w*.49f;TwoCut(f,patch,"Quilt patch",[SX*h+SY*(h-.05f),SX*(h-.05f)+SY*h,-SX*(h-.05f)+SY*h,-SX*h+SY*(h-.05f),-SX*h-SY*(h-.05f),-SX*(h-.05f)-SY*h,SX*(h-.05f)-SY*h,SX*h-SY*(h-.05f)],SZ*.047f,TwoDreamRose,Surface.Mint,.13f);
            // Silver stitches at each corner, left a little long.
            if((a+b)%2==0)TwoPart(f,patch,"Quilt stitch",TwoSmooth(6,SX*h*.7f+SY*h+SZ*.05f,SX*h+SY*h+SZ*.11f,SX*h+SY*h*.7f+SZ*.05f),SZ,'J',.021f,TwoMoonMilk,Surface.Mint);
        }
        int no=0;foreach(int m in order){
            int n=no++;var heart=HcChest(c,m);
            if(TwoStudy!.Awake)for(int k=0;k<5;k++){float a=k*1.2566f;float go=1.071f+.031f*k;var burr=f.Hub("Shed burr",default);burr.StartAt=.231f;SpUntil(burr,go+.531f,0);var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);burr.Animate=(p,t)=>{t+=.231f;float v=Math.Max(0,t-go);p.Node.Position=heart+face*.47f+o*(.31f+2.1f*v)-SZ*(4.7f*v*v);p.Node.Basis=TwoAlong(o,face)*new Basis(SX,v*9);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.231f,.431f)*(1-Ease(v,.331f,.521f)));};TwoShard(f,burr,"Burr",-SX*.09f,SX*.29f,.079f,5,TwoBurr,Surface.Mint,.4f,.2f);}
            Brief(f.Light("Tucked in",heart+face*.4f,2.37f,TwoDreamRose,Surface.Corona,.67f),1.041f,.531f,.4f);
        }
        TwoCoat(f,"two_nightquilt",p=>p.Name=="Quilt patch"?0:p.Name=="Quilt stitch"?1:p.Name=="Burr"?2:-1,(p,s,t)=>{s.SetShaderParameter("sort",p.Parent!.Name.StartsWith("Patch ")&&int.TryParse(p.Parent.Name["Patch ".Length..],out int k)?k:0);s.SetShaderParameter("wake",Ease(t,.471f,.891f)*(1-Ease(t,2.071f,2.471f)));s.SetShaderParameter("warm",Ease(t,1.021f,1.171f)*(1-Ease(t,1.731f,2.071f)));});
        TwoStrip(f);
        return .873f;
    }

    // ── Moon Bath. A swan made of moonwater comes by on its own road of light. What it finds on the feathers of a friend it pulls out.
    float TwoWaterSwan(Casting c)
    {
        c.Beats(.571f,.861f,1.771f,2.771f);
        var f=DrillFloor(c,2.771f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();int own=c.Who.Id;var home=HcChest(c,own);var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();
        var line=order.Select(i=>{var p=HcFoot(c,i);p.Z=0;return p-flat*1.21f;}).ToArray();var a0=line[0]-x*1.27f;var a1=line[^1]+x*1.51f;var run=(a1-a0).Normalized();float length=a0.DistanceTo(a1);var mid=(a0+a1)*.5f;
        SocketLight(f,()=>home,.007f,.217f,TwoMoonBlue);DenTrail(f,home,a0+SZ*.1f,SZ*.7f,TwoMoonBlue,.041f,.151f,.8f);
        TwoGround(f,"two_ground_moon",2,mid,length*.56f,.93f,run,.131f,2.667f,TwoMoonBlue,TwoMoonMilk,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.331f,1.171f)*(1-Ease(t,2.171f,2.471f))));
        // Up at the owl's end, past all three, a turn with open wings, and down at the far end.
        float Along(float t)=>.07f+.81f*Ease(t,.231f,1.05f)+.05f*Ease(t,1.05f,2.071f);
        Vector3 At(float t)=>a0+run*(length*Along(t))+SZ*(.05f+.05f*MathF.Sin(t*5)-2.1f*(1-Ease(t,.191f,.471f))-2.7f*Ease(t,2.071f,2.471f));
        Basis Lie(float t)=>TwoAlong((run+flat*(.19f*MathF.Sin(t*4)+.9f*Ease(t,1.05f,1.371f))).Normalized(),SZ)*new Basis(SY,-.31f*Ease(t,1.031f,1.171f)*(1-Ease(t,1.571f,1.871f))+.8f*Ease(t,2.031f,2.331f));
        const float big=1.37f;
        var swan=f.Hub("Swan",default);swan.StartAt=.171f;SpUntil(swan,2.511f,0);swan.Animate=(p,t)=>{t+=.171f;p.Node.Position=At(t);p.Node.Basis=Lie(t)*Basis.FromScale(Vector3.One*big);};
        Vector3[] B(float u,float z,float wide,float high)=>TwoRing(SX*u+SZ*z,SY,SZ,wide,high,16);
        TwoSolid(f,swan,"Swan body",[B(-1.03f,.71f,.03f,.03f),B(-.83f,.61f,.19f,.11f),B(-.53f,.47f,.41f,.29f),B(-.1f,.39f,.53f,.41f),B(.31f,.41f,.47f,.41f),B(.61f,.51f,.29f,.31f),B(.77f,.61f,.11f,.13f)],TwoMoonMilk,Surface.Mint,true);
        for(int k=0;k<5;k++)TwoPlate(f,swan,"Swan plume",TwoSmooth(6,-SX*.71f+SZ*.57f+SY*((k-2)*.07f),-SX*.97f+SZ*.77f+SY*((k-2)*.13f),-SX*1.21f+SZ*(1.03f-.05f*Math.Abs(k-2))+SY*((k-2)*.21f)),[.05f,.09f,.12f,.13f,.11f,.07f,.01f],SZ,.015f,TwoMoonMilk,Surface.Mint);
        // The neck is links, so that it can strike.
        const int bones=11;float Dip(float t){float d=0;for(int i=0;i<order.Length;i++){float w=.231f+.819f*(i+.71f)/(order.Length+.31f);d+=Crest((t-w+.09f)/.21f);}return Math.Min(1,d)*(1-Ease(t,1.02f,1.06f));}
        Vector3 Neck(float u,float t){float d=Dip(t);var up_=TwoSmooth(4,default,default)[0];Vector3 p0=SX*.67f+SZ*.55f,p1=SX*(1.03f+.2f*d)+SZ*(.83f+.1f*d),p2=SX*(.57f+.7f*d)+SZ*(1.43f+.0f*d),p3=SX*(1.07f+.57f*d)+SZ*(1.81f-.57f*d)+SY*(-.67f*d);float v=1-u;return p0*(v*v*v)+p1*(3*v*v*u)+p2*(3*v*u*u)+p3*(u*u*u)+up_;}
        for(int k=0;k<bones;k++){float u=(k+.5f)/bones,g=.171f*(1-.47f*u);var bone=f.Hub("Swan bone",default);bone.StartAt=.171f;SpUntil(bone,2.511f,0);bone.Animate=(p,t)=>{t+=.171f;var b=Lie(t);var a=At(t)+b*Neck(u-.5f/bones,t)*big;var e=At(t)+b*Neck(u+.5f/bones,t)*big;p.Node.Position=(a+e)*.5f;p.Node.Basis=TwoAlong(e-a,b*SY);p.Node.Scale=new Vector3(a.DistanceTo(e)*1.15f,big,big);};TwoSolid(f,bone,"Swan body",[TwoRing(-SX*.5f,SY,SZ,g*1.03f,g*1.03f,12),TwoRing(SX*.5f,SY,SZ,g*.97f,g*.97f,12)],TwoMoonMilk,Surface.Mint,true);}
        var head=f.Hub("Swan head",default);head.StartAt=.171f;SpUntil(head,2.511f,0);head.Animate=(p,t)=>{t+=.171f;var b=Lie(t);p.Node.Position=At(t)+b*Neck(1,t)*big;p.Node.Basis=TwoAlong(b*(SX*.97f-SZ*(.31f+.4f*Dip(t))-SY*(.7f*Dip(t))),SZ);p.Node.Scale=Vector3.One*big;};
        TwoSolid(f,head,"Swan body",[B(-.17f,0,.07f,.07f),B(-.05f,.03f,.15f,.14f),B(.11f,.02f,.14f,.12f),B(.23f,-.01f,.07f,.07f)],TwoMoonMilk,Surface.Mint,true);TwoShard(f,head,"Swan bill",SX*.17f,SX*.49f-SZ*.05f,.071f,6,TwoCakeGold,Surface.Mint,.3f,0);foreach(int s in new[]{-1,1})On(f.Ovoid("Swan eye",SX*.09f+SY*s*.13f+SZ*.05f,SY*s,.071f,.05f,TwoNightDeep,Surface.Mint),head);
        // Two wings of nine feathers. Folded they lie on the back, open they are wider than the party.
        foreach(int s in new[]{-1,1})for(int k=0;k<9;k++){
            int n=k;var wing=f.Hub("Swan wing",default);wing.StartAt=.171f;SpUntil(wing,2.511f,0);
            wing.Animate=(p,t)=>{t+=.171f;float o=Ease(t,.931f,1.09f)*(1-Ease(t,1.871f,2.131f));float beat=o*.21f*MathF.Sin((t-1.05f)*9);var b=Lie(t);p.Node.Position=At(t)+b*(SX*(.31f-.09f*n)+SY*s*.37f+SZ*.71f)*big;var fold=(-SX*.93f+SY*s*.13f+SZ*(.23f+.03f*n)).Normalized();var spread=(SY*s*MathF.Cos(.19f*n)-SX*(.23f+.11f*n)+SZ*(.97f-.13f*n+beat)).Normalized();p.Node.Basis=TwoAlong(b*fold.Lerp(spread,o),b*SZ);p.Node.Scale=Vector3.One*big*(.71f+.45f*o);};
            float l=1.31f-.05f*k;TwoPlate(f,wing,"Swan plume",TwoSmooth(7,default,SX*l*.4f+SZ*.09f,SX*l*.8f+SZ*.07f,SX*l-SZ*.03f),[.09f,.13f,.16f,.17f,.17f,.15f,.1f,.01f],SZ,.017f,TwoMoonMilk,Surface.Mint);
        }
        for(int i=0;i<order.Length;i++){
            int m=order[i];var heart=HcChest(c,m);float pull=.231f+.819f*(i+.71f)/(order.Length+.31f);int lane=i;
            if(!TwoStudy!.Off)for(int k=0;k<6;k++){float a=k*1.0472f+.4f;int n=k;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var burr=f.Hub("Burr",default);burr.StartAt=.031f;SpUntil(burr,pull+.391f,0);burr.Animate=(p,t)=>{t+=.031f;float v=Ease(t,pull,pull+.151f),w=Ease(t,pull+.151f,pull+.381f);var rest=heart+face*.31f+o*(.43f+.03f*MathF.Sin(t*7+n));p.Node.Position=rest.Lerp(heart-flat*.7f+SZ*.7f,v)-SZ*(1.9f*w*w)-flat*.4f*w;p.Node.Basis=TwoAlong(o,face)*new Basis(SX,v*5+w*7);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.031f,.171f)*(1-.9f*w));};TwoShard(f,burr,"Burr",-SX*.09f,SX*.31f,.083f,5,TwoBurr,Surface.Mint,.4f,.2f);}
            // One feather of water comes down on each friend.
            var plume=f.Hub("Gift plume",default);plume.StartAt=.971f;SpUntil(plume,1.771f+.05f*i,0);var crown=HcCrown(c,m);plume.Animate=(p,t)=>{t+=.971f;float u=Ease(t,.971f,1.081f);p.Node.Position=(At(t)+SZ*2.3f).Lerp(crown+SZ*.53f,u)-SZ*(1.31f*Ease(t,1.081f,1.671f))+x*(.23f*MathF.Sin((t-1.08f)*7)*Ease(t,1.081f,1.271f));p.Node.Basis=TwoAlong(x+SZ*(.4f*MathF.Cos((t-1.08f)*7)),face);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.971f,1.041f)*(1-Ease(t,1.571f+.05f*lane,1.761f+.05f*lane)));};
            TwoPlate(f,plume,"Swan plume",TwoSmooth(7,-SX*.41f,SX*.0f+SZ*.07f,SX*.41f),[.02f,.1f,.15f,.17f,.16f,.13f,.09f,.01f],SZ,.017f,TwoMoonMilk,Surface.Mint);
            Brief(f.Light("Washed",heart+face*.4f,2.47f,TwoMoonMilk,Surface.Corona,.67f),1.041f,.491f,.4f);
        }
        TwoCoat(f,"two_waterswan",p=>p.Name=="Swan body"?0:p.Name=="Swan plume"?1:p.Name is "Swan bill"?2:p.Name=="Swan eye"?3:p.Name=="Burr"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.471f,1.05f)*(1-Ease(t,2.071f,2.371f)));s.SetShaderParameter("flash",Ease(t,1.021f,1.061f)*(1-Ease(t,1.091f,1.571f)));});
        TwoStrip(f);
        return .861f;
    }

    // ── Ketta. A round gate that stands where the moon does. Whoever fell on this side is let back in through it.
    float TwoMoonGate(Casting c)
    {
        c.Beats(.931f,1.387f,2.391f,3.401f);
        var f=DrillFloor(c,3.401f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcChest(c,c.Who.Id);var foot=HcFoot(c,m);foot.Z=0;var stand=foot-flat*.93f;const float big=1.83f;
        SocketLight(f,()=>home,.007f,.287f,TwoMoonMilk);DenTrail(f,home,stand+SZ*.1f,SZ*1.1f,TwoMoonBlue,.071f,.231f,.9f);
        TwoGround(f,"two_ground_moon",3,stand+flat*.41f,2.27f,1.51f,x,.231f,3.291f,TwoGateStone,TwoMoonMilk,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.6f)*(1-Ease(t,2.371f,2.671f))));
        float Up(float t)=>Ease(t,.351f,.931f)-Ease(t,2.531f,3.111f);
        float Moon(float t)=>Ease(t,.931f,1.571f)-Ease(t,2.071f,2.491f);
        Vector3 At(float t)=>stand+SZ*(big+.13f-4.31f*(1-Up(t)));
        var gate=f.Hub("Gate",default);gate.Animate=(p,t)=>p.Node.Position=At(t);
        // Twenty stones on a round, each with its own small moon, and the seat of the gate in three steps.
        for(int k=0;k<20;k++){float a=k*.31416f+.157f;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var t0=SZ*MathF.Cos(a)-x*MathF.Sin(a);TwoBlock(f,gate,"Gate stone",o*(big+.03f*(k%2)),o,flat,.231f,.277f,.291f+.03f*(k%2),TwoGateStone,Surface.Masonry,.13f);On(f.Ovoid($"Gate moon {k}",o*(big+.03f*(k%2))+flat*.31f,flat,.21f,.13f,TwoMoonMilk,Surface.Mint),gate);}
        TwoPart(f,gate,"Gate rail",Enumerable.Range(0,49).Select(j=>x*((big-.29f)*MathF.Cos(j*.1309f))+SZ*((big-.29f)*MathF.Sin(j*.1309f))+flat*.13f).ToArray(),flat,'V',.079f,TwoMoonSilver,Surface.Bronze);
        for(int k=0;k<3;k++)TwoBlock(f,gate,"Gate stone",-SZ*(big-.05f+.0f*k)+SZ*(-.0f)+flat*(.31f+.31f*k)-SZ*(.03f*k),x,SZ,1.03f-.13f*k,.17f,.11f-.03f*k,TwoGateStone,Surface.Masonry,.1f);
        // Behind it is not the vineyard. A moon waxes there from nothing to full.
        TwoSolid(f,gate,"Gate sky",[TwoRing(-flat*.05f,x,SZ,big-.31f,big-.31f,36),TwoRing(flat*.01f,x,SZ,big-.31f,big-.31f,36)],TwoNightDeep,Surface.Mint);
        // Seven motes come out of the gate and go into the one who fell.
        var heart=HcChest(c,m);
        for(int k=0;k<7;k++){int n=k;float go=1.237f+.027f*k;var o=x*MathF.Cos(k*.8976f)+SZ*MathF.Sin(k*.8976f);var moth=f.Hub("Soul mote",default);moth.StartAt=go;SpUntil(moth,1.641f+.013f*k,0);moth.Animate=(p,t)=>{t+=go;float u=Ease(t,go,1.6f+.007f*n);p.Node.Position=(At(t)+o*(big*.6f)+flat*.17f).Lerp(heart,u)+flat*(.71f*Crest(u))+o*(.3f*Crest(u));p.Node.Basis=new Basis(SZ,t*7+n);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,go,go+.07f)*(1-Ease(t,1.587f,1.637f)));};TwoShard(f,moth,"Soul mote",-SZ*.13f,SZ*.23f,.097f,6,TwoMoonMilk,Surface.Mint,.4f,0);}
        Quake(c,.931f,.023f,.11f);Quake(c,1.6f,.031f,.13f);Brief(f.Light("Comes back",heart+face*.4f,3.31f,TwoMoonMilk,Surface.Starburst,.89f),1.561f,.331f,.3f);Slivers(f,heart,SZ,1.61f,15,TwoMoonMilk,1.607f,.15f);
        if(TwoStudy is { Awake: true }){
            // Awakened: the full moon comes off the sky and stays in front as a guard.
            var guard=f.Hub("Moon guard",default);guard.StartAt=1.731f;SpUntil(guard,3.071f,0);guard.Animate=(p,t)=>{t+=1.731f;float u=Ease(t,1.731f,1.991f),v=Ease(t,2.671f,3.031f);p.Node.Position=(stand+SZ*big).Lerp(heart+face*.67f-SZ*.05f,u).Lerp(stand+SZ*.1f,v);p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,t*.7f);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,1.731f,1.931f)*(1-Ease(t,2.771f,3.061f)));};
            TwoPart(f,guard,"Gate rail",Enumerable.Range(0,41).Select(j=>SY*(.93f*MathF.Cos(j*.15708f))+SZ*(.93f*MathF.Sin(j*.15708f))).ToArray(),SX,'V',.087f,TwoMoonMilk,Surface.Mint);for(int k=0;k<8;k++){float a=k*.7854f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,guard,"Soul mote",o*.93f,o*1.23f,.083f,5,TwoMoonMilk,Surface.Mint,.3f,0);}
        }
        TwoCoat(f,"two_moongate",p=>p.Name=="Gate stone"?0:p.Name.StartsWith("Gate moon")?1:p.Name=="Gate sky"?2:p.Name is "Gate rail"?3:p.Name=="Soul mote"?4:-1,(p,s,t)=>{int k=p.Name.StartsWith("Gate moon ")&&int.TryParse(p.Name["Gate moon ".Length..],out int no)?no:0;s.SetShaderParameter("wake",Moon(t));s.SetShaderParameter("lit",Ease(t,.871f+.033f*k,.971f+.033f*k)*(1-Ease(t,2.271f+.011f*k,2.471f+.011f*k)));s.SetShaderParameter("across",x);s.SetShaderParameter("flash",Crest((t-1.561f)/.4f));});
        TwoStrip(f);
        return 1.387f;
    }

    // ── Ondine. The rabbit in the moon has a mortar. Three blows, three cakes, and each of them is a shield.
    float TwoMoonRabbit(Casting c)
    {
        c.Beats(.831f,1.341f,2.471f,3.397f);
        var f=DrillFloor(c,3.397f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcChest(c,c.Who.Id);var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();var mid=order.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/order.Length;mid.Z=0;var bowl=mid-flat*1.93f-x*.11f;var seat=bowl+x*1.67f-flat*.13f;const float tall=1.37f;
        SocketLight(f,()=>home,.007f,.287f,TwoCakeGold);DenTrail(f,home,bowl+x*.6f+SZ*.1f,SZ*1.1f,TwoMoonMilk,.061f,.217f,.9f);
        TwoGround(f,"two_ground_moon",4,bowl+x*.71f,2.37f,1.37f,x,.211f,3.287f,TwoMoonMilk,TwoCakeGold,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.771f,1.371f)*(1-Ease(t,2.371f,2.671f))));
        float Up(float t)=>Ease(t,.311f,.771f)-Ease(t,2.571f,3.071f);float[] blow=[.871f,1.107f,1.343f];
        // How far the pestle is down. It is lifted slowly and falls fast.
        float Down(float t){float d=0;foreach(float b in blow)d=Math.Max(d,t<b?MathF.Pow(Math.Clamp(1-(b-t)/.077f,0,1),2):1-Ease(t,b+.021f,b+.151f));return d;}
        var mortar=f.Hub("Mortar",default);mortar.Animate=(p,t)=>{p.Node.Position=bowl-SZ*(3.7f*(1-Up(t)))-SZ*(.05f*Down(t));float g=1+.05f*Down(t);p.Node.Scale=new Vector3(g,g,2-g);};
        TwoSolid(f,mortar,"Mortar",[TwoRing(SZ*.05f,SX,SY,.67f,.67f,18),TwoRing(SZ*.17f,SX,SY,.63f,.63f,18),TwoRing(SZ*.37f,SX,SY,.37f,.37f,18),TwoRing(SZ*.67f,SX,SY,.71f,.71f,18),TwoRing(SZ*1.17f,SX,SY,.87f,.87f,18),TwoRing(SZ*1.27f,SX,SY,.83f,.83f,18),TwoRing(SZ*1.23f,SX,SY,.71f,.71f,18),TwoRing(SZ*1.03f,SX,SY,.63f,.63f,18)],TwoMoonSilver,Surface.Mint,true);
        On(f.Ovoid("Moon dough",SZ*1.09f,SZ,1.29f,.41f,TwoCakeGold,Surface.Mint),mortar);
        for(int k=0;k<8;k++){float a=k*.7854f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);On(f.Ovoid("Mortar gem",o*.83f+SZ*.93f,o,.17f,.11f,TwoMoonBlue,Surface.Mint),mortar);}
        // The rabbit stands on its hind legs, as tall as a man.
        Vector3 Feet(float t)=>seat-SZ*(3.9f*(1-Up(t)))+SZ*(.11f*(1-Down(t)));
        Basis Lean(float t)=>TwoAlong(-x+flat*.47f,SZ)*new Basis(SY,-.17f+.41f*Down(t));
        var hare=f.Hub("Moon hare",default);hare.Animate=(p,t)=>{p.Node.Position=Feet(t);p.Node.Basis=Lean(t)*Basis.FromScale(Vector3.One*tall);};
        Vector3[] R(float u,float z,float d,float wide)=>TwoRing(SX*u+SZ*z,SX,SY,d,wide,16);
        TwoSolid(f,hare,"Hare fur",[R(-.09f,.05f,.31f,.37f),R(-.11f,.31f,.49f,.53f),R(-.07f,.71f,.47f,.49f),R(.03f,1.11f,.37f,.39f),R(.09f,1.39f,.27f,.31f),R(.11f,1.51f,.15f,.17f)],TwoMoonMilk,Surface.Mint,true);
        TwoSolid(f,hare,"Hare fur",[TwoRing(-SX*.17f+SZ*1.77f,SY,SZ,.13f,.13f,14),TwoRing(SX*.0f+SZ*1.79f,SY,SZ,.33f,.31f,14),TwoRing(SX*.21f+SZ*1.75f,SY,SZ,.33f,.3f,14),TwoRing(SX*.43f+SZ*1.67f,SY,SZ,.21f,.19f,14),TwoRing(SX*.53f+SZ*1.64f,SY,SZ,.07f,.07f,14)],TwoMoonMilk,Surface.Mint,true);
        On(f.Ovoid("Hare fur",-SX*.53f+SZ*.41f,SX,.41f,.41f,TwoMoonMilk,Surface.Mint),hare);
        foreach(int s in new[]{-1,1}){
            On(f.Ovoid("Hare eye",SX*.27f+SY*s*.29f+SZ*1.83f,SY*s+SX*.5f,.13f,.09f,TwoDreamRose,Surface.Mint),hare);TwoSolid(f,hare,"Hare fur",[TwoRing(-SX*.13f+SY*s*.31f+SZ*.05f,SX,SZ,.21f,.05f,10),TwoRing(SX*.17f+SY*s*.33f+SZ*.09f,SX,SZ,.31f,.13f,10),TwoRing(SX*.2f+SY*s*.43f+SZ*.07f,SX,SZ,.29f,.07f,10)],TwoMoonMilk,Surface.Mint,true);
            // Ears that fly up with every blow.
            var ear=f.Hub("Hare ear",default);ear.Animate=(p,t)=>{var b=Lean(t);p.Node.Position=Feet(t)+b*(SY*s*.15f+SZ*2.01f)*tall;p.Node.Basis=b*new Basis(SY,-.37f-.71f*(1-Down(t))*(.6f+.4f*MathF.Sin(t*11+s)))*new Basis(SX,-s*.21f)*Basis.FromScale(Vector3.One*tall);};
            TwoPlate(f,ear,"Hare fur",TwoSmooth(8,default,SZ*.41f-SX*.05f,SZ*.83f-SX*.03f,SZ*1.13f+SX*.09f),[.07f,.13f,.17f,.19f,.19f,.17f,.13f,.08f,.01f],SX,.071f,TwoMoonMilk,Surface.Mint);TwoPlate(f,ear,"Hare lining",TwoSmooth(8,SX*.05f+SZ*.09f,SZ*.41f+SX*.02f,SZ*.83f+SX*.04f,SZ*1.01f+SX*.12f),[.03f,.07f,.1f,.11f,.11f,.1f,.07f,.04f,.01f],SX,.031f,TwoDreamRose,Surface.Mint);
        }
        // The pestle goes straight up and down. The arms follow it.
        float Lift(float t)=>1.13f+1.19f*(1-Down(t));
        Vector3 Head(float t)=>bowl+SZ*(Lift(t)-3.7f*(1-Up(t)));
        var pestle=f.Hub("Pestle",default);pestle.Animate=(p,t)=>{p.Node.Position=Head(t);p.Node.Basis=new Basis(flat,.13f*(1-Down(t)));};
        TwoSolid(f,pestle,"Pestle",[TwoRing(-SZ*.05f,SX,SY,.21f,.21f,12),TwoRing(SZ*.11f,SX,SY,.31f,.31f,12),TwoRing(SZ*.43f,SX,SY,.29f,.29f,12),TwoRing(SZ*.61f,SX,SY,.11f,.11f,12),TwoRing(SZ*1.31f,SX,SY,.09f,.09f,12),TwoRing(SZ*1.43f,SX,SY,.27f,.27f,12),TwoRing(SZ*1.67f,SX,SY,.25f,.25f,12),TwoRing(SZ*1.77f,SX,SY,.13f,.13f,12)],TwoCakeGold,Surface.Bronze,true);
        foreach(int s in new[]{-1,1}){var arm=f.Hub("Hare arm",default);arm.Animate=(p,t)=>{var a=Feet(t)+Lean(t)*(SX*.17f+SY*s*.33f+SZ*1.31f)*tall;var b=Head(t)+SZ*(.83f+.17f*s);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(b-a,SZ);p.Node.Scale=new Vector3(a.DistanceTo(b),1,1);};TwoSolid(f,arm,"Hare fur",[TwoRing(-SX*.55f,SY,SZ,.15f,.15f,10),TwoRing(SX*.1f,SY,SZ,.12f,.12f,10),TwoRing(SX*.5f,SY,SZ,.15f,.15f,10),TwoRing(SX*.57f,SY,SZ,.07f,.07f,10)],TwoMoonMilk,Surface.Mint,true);}
        foreach(float b in blow){Quake(c,b,.021f,.08f);Slivers(f,bowl+SZ*1.3f,SZ,1.07f,7,TwoCakeGold,b+.003f,.11f);}
        for(int i=0;i<order.Length;i++){
            // Each blow throws up one cake. In the air it opens to a disc with the rabbit's print on it.
            int m=order[i];float go=blow[i%3]+.013f;var heart=HcChest(c,m);var top=bowl+SZ*1.31f;int n=i;var cake=f.Hub("Cake",default);cake.StartAt=go;SpUntil(cake,2.891f+.037f*i,0);
            cake.Animate=(p,t)=>{t+=go;float u=Math.Clamp((t-go)/(1.6f-go),0,1),v=Ease(t,2.531f+.037f*n,2.881f+.037f*n);u=u*u*(3-2*u);var spot=heart+face*.73f;p.Node.Position=top.Lerp(spot,u)+SZ*((2.31f-.4f*n)*Crest(u))+SZ*(.03f*MathF.Sin(t*4+n)*u)+(SZ*1.3f)*v*v;p.Node.Basis=TwoAlong(face,SZ)*new Basis(SY,(1-u)*(7-n))*new Basis(SX,.3f*MathF.Sin(t*1.3f+n)+v*4);p.Node.Scale=Vector3.One*Math.Max(.03f,(.37f+.63f*Ease(t,1.371f,1.6f)+.17f*Crest((t-1.6f)/.21f))*(1-v));};
            Vector3[] D(float o,float r)=>TwoRing(SX*o,SY,SZ,r,r,24);
            TwoSolid(f,cake,"Moon cake",[D(-.07f,.61f),D(-.05f,.75f),D(.05f,.75f),D(.07f,.67f),D(.03f,.61f)],TwoCakeGold,Surface.Mint);
            for(int k=0;k<12;k++){float a=k*.5236f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);On(f.Ovoid("Cake rim",o*.75f,SX,.23f,.17f,TwoCakeGold,Surface.Mint),cake);}
            Brief(f.Light("Cake lands",heart+face*.5f,2.61f,TwoCakeGold,Surface.Corona,.73f),1.581f,.531f,.4f);
        }
        TwoCoat(f,"two_moonrabbit",p=>p.Name=="Hare fur"?0:p.Name is "Hare lining"?1:p.Name=="Hare eye"?2:p.Name is "Mortar" or "Mortar gem"?3:p.Name is "Moon dough"?4:p.Name=="Pestle"?5:p.Name is "Moon cake" or "Cake rim"?6:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.571f,.931f)*(1-Ease(t,2.571f,2.871f)));s.SetShaderParameter("blow",blow.Max(b=>t<b?0:MathF.Exp(-(t-b)*9)));});
        TwoStrip(f);
        return 1.341f;
    }

    // ── Tulla. A horse the old watchers drew between the stars. It gallops past a friend and the wind of it takes everything bad along.
    float TwoStarPegasus(Casting c)
    {
        c.Beats(.871f,1.361f,2.171f,3.271f);
        var f=DrillFloor(c,3.271f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcChest(c,own);var heart=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;
        SocketLight(f,()=>home,.007f,.311f,TwoMoonLeaf);
        // Up out of the owl to the left, a wide turn behind the party, past the friend, and back up into the night over the owl.
        var road=TwoSmooth(40,home,home+SZ*1.9f-x*.9f-flat*1.1f,foot-x*5.1f-flat*3.3f+SZ*2.3f,foot-x*2.3f-flat*2.5f+SZ*1.17f,foot+x*.71f-flat*1.31f+SZ*.87f,foot+x*3.5f-flat*2.1f+SZ*1.7f,foot+x*2.3f-flat*4.7f+SZ*3.1f,foot-x*1.7f-flat*4.1f+SZ*3.3f,home+SZ*1.1f-flat*.5f,home);
        float Way(float t)=>t<.871f?.271f*Ease(t,.131f,.871f):t<1.6f?.271f+.171f*Math.Clamp((t-.871f)/.729f,0,1)*Math.Clamp((t-.871f)/.729f,0,1)+.0f:.442f+.558f*Ease(t,1.45f,3.05f)*1.0f-.558f*Ease(1.6f,1.45f,3.05f)*(1-Ease(t,1.6f,3.05f));
        Vector3 Road(float u){u=Math.Clamp(u,0,1)*40;int i=Math.Min(39,(int)u);return road[i].Lerp(road[i+1],u-i);}
        const float big=1.13f;float Size(float t)=>big*Math.Max(.04f,Ease(t,.131f,.671f)*(1-Ease(t,2.671f,3.051f)));
        Vector3 At(float t)=>Road(Way(t))+SZ*(.11f*MathF.Sin(t*17));
        Basis Lie(float t){float u=Way(t);var d=Road(u+.03f)-Road(u-.03f);var way=(d with{Z=d.Z*.6f}).Normalized();return TwoAlong(way,SZ)*new Basis(SY,.09f*MathF.Sin(t*17+1));}
        Piece Join(string name,Func<float,Vector3> spot,Func<float,Basis> turn){var h=f.Hub(name,default);h.StartAt=.131f;SpUntil(h,3.061f,0);h.Animate=(p,t)=>{t+=.131f;var b=Lie(t);float s=Size(t);p.Node.Position=At(t)+b*spot(t)*s;p.Node.Basis=b*turn(t);p.Node.Scale=Vector3.One*s;};return h;}
        var body=Join("Star horse",t=>default,t=>Basis.Identity);
        Vector3[] B(float u,float z,float wide,float high)=>TwoRing(SX*u+SZ*z,SY,SZ,wide,high,14);
        TwoSolid(f,body,"Star hide",[B(-.97f,.05f,.09f,.11f),B(-.83f,.05f,.31f,.35f),B(-.51f,.03f,.39f,.43f),B(-.05f,-.03f,.35f,.37f),B(.41f,.0f,.37f,.43f),B(.71f,.11f,.27f,.35f),B(.87f,.21f,.11f,.17f)],TwoNightDeep,Surface.Mint,true);
        // Neck, long head and pricked ears.
        var neck=Join("Star horse",t=>SX*.61f+SZ*.21f,t=>new Basis(SY,.13f*MathF.Sin(t*17+.5f)));
        TwoSolid(f,neck,"Star hide",[TwoRing(-SX*.13f-SZ*.1f,(SX-SZ*.5f).Normalized(),SY,.39f,.25f,12),TwoRing(SX*.23f+SZ*.37f,(SX-SZ*.7f).Normalized(),SY,.27f,.17f,12),TwoRing(SX*.53f+SZ*.79f,(SX-SZ).Normalized(),SY,.21f,.14f,12),TwoRing(SX*.63f+SZ*.97f,(SX-SZ).Normalized(),SY,.13f,.1f,12)],TwoNightDeep,Surface.Mint,true);
        TwoSolid(f,neck,"Star hide",[TwoRing(SX*.45f+SZ*1.03f,(SX*.5f+SZ).Normalized(),SY,.13f,.11f,12),TwoRing(SX*.61f+SZ*.99f,(SX*.5f+SZ).Normalized(),SY,.21f,.15f,12),TwoRing(SX*.91f+SZ*.8f,(SX*.5f+SZ).Normalized(),SY,.14f,.11f,12),TwoRing(SX*1.17f+SZ*.63f,(SX*.5f+SZ).Normalized(),SY,.11f,.09f,12),TwoRing(SX*1.23f+SZ*.58f,(SX*.5f+SZ).Normalized(),SY,.05f,.05f,12)],TwoNightDeep,Surface.Mint,true);
        foreach(int s in new[]{-1,1}){TwoShard(f,neck,"Star hide",SX*.49f+SY*s*.09f+SZ*1.09f,SX*.45f+SY*s*.13f+SZ*1.37f,.061f,5,TwoNightDeep,Surface.Mint,.4f,0);On(f.Ovoid("Star eye",SX*.67f+SY*s*.13f+SZ*.99f,SY*s,.093f,.07f,TwoCakeGold,Surface.Mint),neck);}
        for(int k=0;k<9;k++){float u=k/8f;int n=k;var lock_=Join("Star horse",t=>SX*(.43f+.61f*u-.13f)+SZ*(.43f+.83f*u),t=>new Basis(SY,.19f*MathF.Sin(t*13-n*.7f))*new Basis(SZ,.13f*MathF.Sin(t*11-n)));TwoPlate(f,lock_,"Star mane",TwoSmooth(6,default,-SX*.31f+SZ*.09f,-SX*(.61f+.07f*(n%3))+SZ*.03f),[.05f,.08f,.09f,.08f,.06f,.04f,.005f],SY,.021f,TwoMoonLeaf,Surface.Mint);}
        for(int k=0;k<7;k++){int n=k;var tail=Join("Star horse",t=>-SX*.93f+SZ*.13f,t=>new Basis(SY,-.1f+.13f*(n-3)+.17f*MathF.Sin(t*9-n))*new Basis(SZ,.09f*(n-3)));TwoPlate(f,tail,"Star mane",TwoSmooth(8,default,-SX*.43f+SZ*.17f,-SX*.97f+SZ*.05f,-SX*(1.43f+.1f*(n%2))-SZ*.13f),[.05f,.07f,.09f,.1f,.1f,.08f,.06f,.03f,.005f],SY,.021f,TwoMoonLeaf,Surface.Mint);}
        // Four legs in a gallop, each with a knee.
        foreach(int fore in new[]{0,1})foreach(int s in new[]{-1,1}){
            float ph=fore*2.3f+(s>0?.7f:0);Vector3 hip=SX*(fore==1?.57f:-.67f)+SY*s*.21f-SZ*.21f;
            Basis Thigh(float t)=>new Basis(SY,.83f*MathF.Sin(t*17+ph));Basis Shin(float t)=>Thigh(t)*new Basis(SY,(fore==1?1:-1)*(.67f+.61f*MathF.Cos(t*17+ph)));
            var up_=Join("Star horse",t=>hip,Thigh);TwoSolid(f,up_,"Star hide",[TwoRing(SZ*.13f,SX,SY,.21f,.15f,10),TwoRing(-SZ*.23f,SX,SY,.15f,.11f,10),TwoRing(-SZ*.57f,SX,SY,.09f,.08f,10)],TwoNightDeep,Surface.Mint,true);
            var low=Join("Star horse",t=>hip+Thigh(t)*(-SZ*.55f),Shin);TwoSolid(f,low,"Star hide",[TwoRing(SZ*.03f,SX,SY,.09f,.08f,10),TwoRing(-SZ*.41f,SX,SY,.06f,.055f,10),TwoRing(-SZ*.49f,SX,SY,.08f,.07f,10)],TwoNightDeep,Surface.Mint,true);TwoSolid(f,low,"Star hoof",[TwoRing(-SZ*.49f,SX,SY,.09f,.08f,8),TwoRing(-SZ*.64f+SX*.03f,SX,SY,.12f,.1f,8)],TwoCakeGold,Surface.Mint);
        }
        // Wings. Seven long feathers each, one strong beat as it passes the friend.
        foreach(int s in new[]{-1,1})for(int k=0;k<7;k++){int n=k;var wing=Join("Star horse",t=>SX*(.37f-.09f*n)+SY*s*.27f+SZ*.27f,t=>{float beat=t<1.31f?.55f+.45f*MathF.Sin(t*8.5f):1-1.31f*Ease(t,1.451f,1.631f)+1.1f*Ease(t,1.711f,1.971f)+.31f*MathF.Sin((t-1.971f)*8.5f)*Ease(t,1.971f,2.1f);var d=(SY*s*(.83f-.05f*n)-SX*(.23f+.15f*n)+SZ*(1.03f*beat-.03f*n)).Normalized();return TwoAlong(d,SX+SZ*.7f);});float l=1.61f-.13f*k;TwoPlate(f,wing,"Star plume",TwoSmooth(7,default,SX*l*.4f+SZ*.07f,SX*l*.8f+SZ*.09f,SX*l),[.07f,.12f,.15f,.16f,.15f,.13f,.09f,.01f],SZ,.019f,TwoMoonLeaf,Surface.Mint);}
        // Every hoof leaves a star in the air behind it.
        for(int k=0;k<14;k++){float at=.571f+.121f*k;int n=k;var p0=Road(Way(at));var star=f.Hub("Hoof star",default);star.StartAt=at;SpUntil(star,at+.471f,0);star.Animate=(p,t)=>{p.Node.Position=p0-SZ*(1.05f+.3f*t)+flat*(.2f*(n%2==0?1:-1));p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,t*2+n);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.07f)*(1-Ease(t,.171f,.461f)));};for(int j=0;j<4;j++){float a=j*.7854f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);float r=j%2==0?.31f:.17f;TwoShard(f,star,"Hoof star",-o*r,o*r,.037f,4,TwoCakeGold,Surface.Mint,.5f,0);}}
        // What was stuck to the friend goes with the wind.
        if(!TwoStudy!.Off){
            for(int k=0;k<8;k++){float a=k*.7854f;int n=k;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);float go=1.571f+.013f*k;var burr=f.Hub("Burr",default);burr.StartAt=.051f;SpUntil(burr,go+.571f,0);burr.Animate=(p,t)=>{t+=.051f;float v=Math.Max(0,t-go);p.Node.Position=heart+face*.31f+o*(.47f+.03f*MathF.Sin(t*7+n))+(x*5.1f-flat*2.3f)*v+SZ*(1.7f*v+.4f*MathF.Sin(v*13+n)*v);p.Node.Basis=TwoAlong(o,face)*new Basis(SY,v*11);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.051f,.231f)*(1-Ease(v,.271f,.561f)));};TwoShard(f,burr,"Burr",-SX*.09f,SX*.31f,.087f,5,TwoBurr,Surface.Mint,.4f,.2f);}
        }
        // The wind itself: four solid ribbons that go once round the friend.
        for(int k=0;k<4;k++){int n=k;float go=1.511f+.041f*k;var gust=f.Hub("Gust",default);gust.StartAt=go;SpUntil(gust,go+.571f,0);gust.Animate=(p,t)=>{float u=Ease(t,0,.551f);p.Node.Position=foot+SZ*(.31f+.47f*n+.5f*u);p.Node.Basis=new Basis(SZ,-2.1f+7.3f*u+n);float g=Math.Max(.03f,Ease(t,0,.11f)*(1-Ease(t,.371f,.561f)));p.Node.Scale=new Vector3(g,g,g);};TwoPlate(f,gust,"Gust",Enumerable.Range(0,19).Select(j=>{float a=j*.171f;return SX*(1.03f*MathF.Cos(a))+SY*(1.03f*MathF.Sin(a))+SZ*(.05f*j/18f);}).ToArray(),Enumerable.Range(0,19).Select(j=>.01f+.11f*MathF.Sin(j/18f*3.1f)).ToArray(),SX*.1f+SZ*.2f+SY*.1f,.017f,TwoMoonLeaf,Surface.Mint);}
        Quake(c,1.6f,.027f,.12f);Brief(f.Light("Swept clean",heart+face*.4f,2.87f,TwoMoonLeaf,Surface.Corona,.8f),1.571f,.491f,.4f);
        TwoCoat(f,"two_starpegasus",p=>p.Name=="Star hide"?0:p.Name=="Star mane"?1:p.Name=="Star plume"?2:p.Name is "Star eye" or "Star hoof" or "Hoof star"?3:p.Name=="Burr"?4:p.Name=="Gust"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.471f,.971f)*(1-Ease(t,2.671f,2.971f)));s.SetShaderParameter("flash",Crest((t-1.531f)/.47f));});
        TwoStrip(f);
        return 1.361f;
    }

    // ── Selene. A blow gets through and the owl is there at once. Its hoop hangs in the way, and the next bad dream will stay in the web.
    float TwoDreamCatcher(Casting c)
    {
        c.Beats(.971f,1.383f,2.471f,3.391f);
        var f=DrillFloor(c,3.391f);int own=c.Who.Id,foe=TwoStudy!.Foes[0];int weak=TwoStudy.Low.Concat(TwoStudy.Team).First(i=>i!=own);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcChest(c,own)+SZ*.31f;var heart=HcChest(c,weak);var blade=HcChest(c,foe);var spot=heart+face*.83f+SZ*.27f;
        // The reason: a red cut comes from the foe and the friend nearly falls.
        var cut=f.Hub("Red cut",default);cut.StartAt=.031f;SpUntil(cut,.471f,0);var line=(heart-blade).Normalized();cut.Animate=(p,t)=>{t+=.031f;float u=Math.Clamp((t-.031f)/.36f,0,1);p.Node.Position=blade.Lerp(heart,u*u)+SZ*(.31f*Crest(u));p.Node.Basis=TwoAlong(line,SZ)*new Basis(SX,u*7);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.031f,.091f)*(1-Ease(t,.391f,.463f)));};
        TwoPlate(f,cut,"Red cut",TwoSmooth(10,-SY*.83f-SX*.31f,SX*.31f,SY*.83f-SX*.31f),[.01f,.07f,.13f,.17f,.19f,.2f,.19f,.17f,.13f,.07f,.01f],SZ,.041f,TwoHarm,Surface.Mint);
        FuryReaction(c,weak,.391f,.061f);HcBurst(c,HcWorld(weak),.391f,2.9f,9);
        SocketLight(f,()=>home,.411f,.691f,TwoDreamRose);
        const float big=1.03f;float Size(float t)=>Math.Max(.04f,.13f+.87f*Ease(t,.571f,.971f)-.0f)*(1-.93f*Ease(t,2.771f,3.211f));
        Vector3 At(float t){float u=Ease(t,.531f,1.171f),v=Ease(t,2.731f,3.211f);return home.Lerp(spot,u).Lerp(home,v)+SZ*(1.41f*Crest(u)+1.7f*Crest(v)+.05f*MathF.Sin(t*2.7f));}
        Basis Lie(float t)=>TwoAlong(face,SZ)*new Basis(SZ,.19f*MathF.Sin(t*1.9f)+9.4f*(1-Ease(t,.571f,1.231f))+7*Ease(t,2.771f,3.211f));
        var hoop=f.Hub("Dream hoop",default);hoop.StartAt=.511f;SpUntil(hoop,3.217f,0);hoop.Animate=(p,t)=>{t+=.511f;p.Node.Position=At(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Size(t);};
        Vector3 E(float a,float r,float o=0)=>SY*(r*MathF.Cos(a))+SZ*(r*MathF.Sin(a))+SX*o;
        // Two withies twisted round each other, bound with thread.
        for(int s=0;s<2;s++){int n=s;TwoPart(f,hoop,"Dream withy",Enumerable.Range(0,73).Select(j=>{float a=j*Mathf.Tau/72;return E(a,big+.047f*MathF.Cos(a*9+n*3.1416f),.047f*MathF.Sin(a*9+n*3.1416f));}).ToArray(),SX,'J',.059f,TwoCoalGlass,Surface.Bark);}
        for(int k=0;k<9;k++){float a=k*.6981f+.35f;TwoPart(f,hoop,"Dream silver",Enumerable.Range(0,13).Select(j=>E(a+.03f*(j-6)/6f,big+.11f*MathF.Cos(j*.5236f),.11f*MathF.Sin(j*.5236f))).ToArray(),E(a+1.57f,1),'J',.027f,TwoMoonSilver,Surface.Bronze);}
        // The web is spun turn by turn once the hoop hangs still: four rounds, each caught on the one before.
        const int points=9;float[] ring=[big-.05f,.77f,.53f,.31f,.15f];
        for(int r=0;r<4;r++)for(int k=0;k<points;k++){
            float half=Mathf.Pi/points;float a=k*2*half+r*half+.35f;float go=1.031f+.111f*r+.0117f*k;int round=r;var strand=f.Hub($"Web {r}",default);var p0=E(a,ring[r]);var p1=E(a+half,ring[r+1]);var p2=E(a+2*half,ring[r]);strand.StartAt=go;SpUntil(strand,3.187f,0);
            strand.Animate=(p,t)=>{t+=go;float g=Ease(t,go,go+.051f);float hum=.031f*MathF.Sin(t*47+round*2)*MathF.Exp(-Math.Max(0,t-1.6f)*4.1f)*Ease(t,1.571f,1.6f);p.Node.Position=At(t)+Lie(t)*(p0*(1-g)+SX*hum*(4-round))*Size(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Size(t)*Math.Max(.03f,g);};
            TwoPart(f,strand,"Dream thread",TwoSmooth(6,p0,p0.Lerp(p1,.5f)-p0.Normalized()*.03f,p1,p2.Lerp(p1,.5f)-p2.Normalized()*.03f,p2),SX,'J',.027f,TwoDreamRose,Surface.Mint);
        }
        for(int k=0;k<6;k++){float a=k*2.39f+.6f,r=.31f+.09f*k;float go=1.311f+.031f*k;var bead=f.Hub("Dream bead",default);bead.StartAt=go;SpUntil(bead,3.187f,0);var at0=E(a,r,.03f);bead.Animate=(p,t)=>{t+=go;p.Node.Position=At(t)+Lie(t)*at0*Size(t);p.Node.Scale=Vector3.One*Size(t)*Math.Max(.03f,Ease(t,go,go+.07f));};On(f.Ovoid("Dream bead",default,SX,.15f,.13f,TwoCakeGold,Surface.Mint),bead);}
        var eye=f.Hub("Dream bead",default);eye.StartAt=1.511f;SpUntil(eye,3.187f,0);eye.Animate=(p,t)=>{t+=1.511f;p.Node.Position=At(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Size(t)*Math.Max(.03f,Ease(t,1.511f,1.6f)*(1+.5f*Crest((t-1.6f)/.27f)));};TwoShard(f,eye,"Dream bead",-SX*.09f,SX*.17f,.13f,8,TwoCakeGold,Surface.Mint,.4f,0);
        // Three of the owl's feathers hang from it on threads and swing late.
        for(int k=0;k<3;k++){int n=k;float a=-1.5708f+(k-1)*.47f;var plume=f.Hub("Dream plume",default);plume.StartAt=.511f;SpUntil(plume,3.217f,0);plume.Animate=(p,t)=>{t+=.511f;p.Node.Position=At(t)+Lie(t)*E(a,big+.05f)*Size(t);p.Node.Basis=TwoAlong((-SZ+x*(.23f*MathF.Sin(t*1.9f-.7f-n*.4f)+.9f*(1-Ease(t,.971f,1.371f)))).Normalized(),face);p.Node.Scale=Vector3.One*Size(t);};
            TwoPart(f,plume,"Dream silver",[default,SX*.27f],SY,'J',.023f,TwoMoonSilver,Surface.Bronze);On(f.Ovoid("Dream bead",SX*.27f,SX,.11f,.13f,TwoCakeGold,Surface.Mint),plume);float l=k==1?1.03f:.81f;TwoPlate(f,plume,"Dream plume",TwoSmooth(8,SX*.31f,SX*(.31f+l*.35f)+SY*.03f,SX*(.31f+l*.75f)+SY*.02f,SX*(.31f+l)-SY*.07f),[.02f,.09f,.14f,.16f,.17f,.16f,.13f,.08f,.01f],SZ,.017f,TwoMoonMilk,Surface.Mint);}
        Quake(c,.391f,.037f,.12f);Quake(c,1.6f,.021f,.11f);Brief(f.Light("Web shuts",spot,2.71f,TwoDreamRose,Surface.Starburst,.83f),1.571f,.291f,.3f);
        TwoCoat(f,"two_dreamcatcher",p=>p.Name=="Dream withy"?0:p.Name=="Dream silver"?1:p.Name=="Dream thread"?2:p.Name=="Dream bead"?3:p.Name=="Dream plume"?4:p.Name=="Red cut"?5:-1,(p,s,t)=>{int no=p.Parent!.Name.StartsWith("Web ")&&int.TryParse(p.Parent.Name["Web ".Length..],out int k)?k:0;s.SetShaderParameter("wake",Ease(t,.871f,1.371f)*(1-Ease(t,2.771f,3.071f)));s.SetShaderParameter("hum",Ease(t,1.561f+.03f*no,1.6f+.03f*no)*MathF.Exp(-Math.Max(0,t-1.6f)*2.3f));});
        TwoStrip(f);
        return 1.383f;
    }

    // ── Noctua. A light let down out of the night on a chain. One flame for each of them, and for the fallen one a brighter flame.
    float TwoNightChandelier(Casting c)
    {
        c.Beats(.971f,1.391f,2.491f,3.451f);
        var f=DrillFloor(c,3.451f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();int own=c.Who.Id;var home=HcChest(c,own);bool grief=TwoStudy!.Solo;var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();var mid=TwoStudy.Team.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/TwoStudy.Team.Length;mid.Z=0;var gap=mid-flat*.97f+SZ*6.31f;
        SocketLight(f,()=>home,.007f,.287f,TwoDreamRose);DenTrail(f,home,gap,x*-.7f,TwoDreamRose,.061f,.231f,.9f);
        // The night opens above, as the lawn would below: a round lip of slate cloud with stars inside, first to come and last to go.
        float Gap(float t)=>Ease(t,.151f,.431f)-Ease(t,3.071f,3.371f);
        var sky=f.Hub("Night gap",default);sky.StartAt=.111f;SpUntil(sky,3.397f,0);sky.Animate=(p,t)=>{t+=.111f;p.Node.Position=gap;p.Node.Basis=new Basis(SZ,t*.31f);p.Node.Scale=new Vector3(1,1,1)*Math.Max(.03f,Gap(t));};
        TwoSolid(f,sky,"Gap sky",[TwoRing(-SZ*.03f,SX,SY,1.31f,1.31f,30),TwoRing(SZ*.03f,SX,SY,1.31f,1.31f,30)],TwoCoalGlass,Surface.Mint);
        for(int k=0;k<17;k++){float a=k*.3696f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoShard(f,sky,"Gap lip",o*1.21f-SZ*.07f+o.Cross(SZ)*.21f,o*(1.47f+.11f*(k%3))+SZ*.05f-o.Cross(SZ)*.23f,.171f+.03f*(k%2),6,TwoCoalGlass,Surface.Mint,.5f,.3f);}
        float Low(float t)=>Ease(t,.351f,.951f)-Ease(t,2.571f,3.131f);
        Vector3 At(float t)=>gap-SZ*(.31f+2.67f*Low(t))+x*(.13f*MathF.Sin(t*2.3f)*Low(t));
        Basis Lie(float t)=>new Basis(flat,.05f*MathF.Sin(t*2.3f+.7f))*new Basis(SZ,.27f*t);
        float Fold(float t)=>Ease(t,.571f,.971f)-Ease(t,2.471f,2.771f);
        for(int k=0;k<11;k++){int n=k;var link=f.Hub("Chain link",default);link.StartAt=.351f;SpUntil(link,3.151f,0);link.Animate=(p,t)=>{t+=.351f;var a=At(t)+SZ*.53f;var d=gap-a;float u=(n+.5f)/11;p.Node.Position=a+d*u;p.Node.Basis=new Basis(SZ,n%2*1.5708f);p.Node.Scale=new Vector3(1,1,Math.Max(.05f,d.Length()/2.47f));};TwoPart(f,link,"Night iron",Enumerable.Range(0,17).Select(j=>SX*(.071f*MathF.Cos(j*.3927f))+SZ*(.143f*MathF.Sin(j*.3927f))).ToArray(),SY,'J',.033f,TwoCoalGlass,Surface.Bronze);}
        var stem=f.Hub("Night stem",default);stem.StartAt=.351f;SpUntil(stem,3.151f,0);stem.Animate=(p,t)=>{t+=.351f;p.Node.Position=At(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Math.Max(.05f,Low(t)*.3f+.7f);};
        Vector3[] S(float z,float r)=>TwoRing(SZ*z,SX,SY,r,r,12);
        TwoSolid(f,stem,"Night glass",[S(.57f,.05f),S(.47f,.17f),S(.37f,.07f),S(.21f,.11f),S(.03f,.33f),S(-.17f,.37f),S(-.31f,.21f),S(-.39f,.09f),S(-.57f,.17f),S(-.71f,.11f),S(-.93f,.01f)],TwoCoalGlass,Surface.Mint,true);
        // Six arms that open like a hand. Three carry a flame each, and between them hang drops of black glass.
        for(int k=0;k<6;k++){
            int n=k;float a=k*1.0472f+.3f;bool lamp=k%2==0;int who=k/2;Basis Arm(float t)=>Lie(t)*new Basis(SZ,a)*new Basis(SY,-1.13f*(1-Fold(t)));
            var arm=f.Hub("Night arm",default);arm.StartAt=.351f;SpUntil(arm,3.151f,0);arm.Animate=(p,t)=>{t+=.351f;p.Node.Position=At(t)+Lie(t)*(-SZ*.05f);p.Node.Basis=Arm(t);p.Node.Scale=Vector3.One*Math.Max(.05f,Low(t)*.3f+.7f);};
            float reach=lamp?1.47f:1.07f;TwoPart(f,arm,"Night iron",TwoSmooth(16,SX*.21f,SX*reach*.4f-SZ*.37f,SX*reach*.8f-SZ*.41f,SX*reach-SZ*.05f,SX*reach+SZ*.17f),SY,'F',.083f,TwoCoalGlass,Surface.Bronze);TwoPart(f,arm,"Night iron",TwoSmooth(10,SX*reach*.5f-SZ*.38f,SX*reach*.63f-SZ*.11f,SX*reach*.43f+SZ*.03f,SX*reach*.37f-SZ*.15f),SY,'J',.043f,TwoCoalGlass,Surface.Bronze);
            for(int j=0;j<(lamp?2:3);j++){float u=.41f+.23f*j;TwoShard(f,arm,"Night drop",SX*reach*u-SZ*.43f,SX*reach*u-SZ*(.77f+.07f*(j%2)),.071f,6,TwoCoalGlass,Surface.Mint,.75f,0);}
            if(!lamp)continue;
            TwoSolid(f,arm,"Night glass",[TwoRing(SX*reach+SZ*.17f,SX,SY,.09f,.09f,10),TwoRing(SX*reach+SZ*.23f,SX,SY,.25f,.25f,10),TwoRing(SX*reach+SZ*.31f,SX,SY,.27f,.27f,10),TwoRing(SX*reach+SZ*.29f,SX,SY,.15f,.15f,10)],TwoCoalGlass,Surface.Mint,true);
            // The flame. It stands, then a part of it steps off and goes down to its friend.
            bool dead=grief&&who>=order.Length;float bright=grief?1.57f:1;
            Vector3 Wick(float t)=>At(t)+Lie(t)*(-SZ*.05f)+Arm(t)*(SX*reach+SZ*.33f);
            var flame=f.Hub(dead?"Pale flame":"Flame",default);flame.StartAt=.931f;SpUntil(flame,2.731f,0);flame.Animate=(p,t)=>{t+=.931f;float g=Ease(t,.931f+.05f*who,1.131f+.05f*who)*(1-Ease(t,2.471f+.05f*who,2.711f));float flick=1+.13f*MathF.Sin(t*19+n)+.07f*MathF.Sin(t*37+n);p.Node.Position=Wick(t);p.Node.Basis=new Basis(x,.09f*MathF.Sin(t*11+n));float s=g*(dead?1.71f:grief?1+.57f*Ease(t,1.271f,1.471f):1);p.Node.Scale=new Vector3(s,s,s*flick)*1.0f;if(s<.03f)p.Node.Scale=Vector3.One*.03f;};
            TwoSolid(f,flame,dead?"Pale fire":"Night fire",[TwoRing(default,SX,SY,.05f,.05f,10),TwoRing(SZ*.13f,SX,SY,.17f,.17f,10),TwoRing(SZ*.31f+SX*.02f,SX,SY,.13f,.13f,10),TwoRing(SZ*.51f-SX*.02f,SX,SY,.06f,.06f,10),TwoRing(SZ*.69f,SX,SY,.005f,.005f,10)],dead?TwoMoonMilk:TwoDreamRose,Surface.Mint,true);
            if(who>=order.Length)continue;
            int m=order[who];var heart=HcChest(c,m);
            for(int j=0;j<(grief?2:1);j++){int e=j;float go=1.331f+.031f*j,land=1.6f+.041f*j;var walk=f.Hub("Given flame",default);walk.StartAt=go;SpUntil(walk,2.691f+.05f*who,0);walk.Animate=(p,t)=>{t+=go;float u=Math.Clamp((t-go)/(land-go),0,1);u=u*u*(3-2*u);float w=t*2.7f+e*3.1416f+who;var stay=heart+(x*MathF.Cos(w)+flat*MathF.Sin(w))*.71f+SZ*(.13f*MathF.Sin(t*5+e));p.Node.Position=Wick(t).Lerp(stay,u)+(flat*.9f)*Crest(u);p.Node.Basis=new Basis(x,.2f*MathF.Sin(t*13));p.Node.Scale=new Vector3(1,1,1+.17f*MathF.Sin(t*23+e))*Math.Max(.03f,.83f*Ease(t,go,go+.07f)*(1-Ease(t,2.371f+.05f*who,2.681f+.05f*who)));};
                TwoSolid(f,walk,j==1?"Pale fire":"Night fire",[TwoRing(-SZ*.23f,SX,SY,.04f,.04f,10),TwoRing(-SZ*.1f,SX,SY,.17f,.17f,10),TwoRing(SZ*.09f,SX,SY,.12f,.12f,10),TwoRing(SZ*.29f,SX,SY,.05f,.05f,10),TwoRing(SZ*.45f,SX,SY,.005f,.005f,10)],j==1?TwoMoonMilk:TwoDreamRose,Surface.Mint,true);}
            Brief(f.Light("Flame taken",heart+face*.4f,2.47f*bright,grief?TwoMoonMilk:TwoDreamRose,Surface.Corona,.71f),1.581f,.531f,.4f);
        }
        Quake(c,.951f,.017f,.1f);
        TwoCoat(f,"two_chandelier",p=>p.Name=="Gap sky"?0:p.Name=="Gap lip"?1:p.Name=="Night iron"?2:p.Name is "Night glass" or "Night drop"?3:p.Name=="Night fire"?4:p.Name=="Pale fire"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.931f,1.331f)*(1-Ease(t,2.471f,2.771f)));s.SetShaderParameter("grief",grief?Ease(t,1.171f,1.471f):0);});
        TwoStrip(f);
        return 1.391f;
    }
}
