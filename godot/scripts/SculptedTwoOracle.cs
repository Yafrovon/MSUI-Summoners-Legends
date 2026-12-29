using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Hive Oracle. It sees what has not happened yet, and it can reach there. What it brings back are things a mind would
// make: light with its colours pulled apart, a page that folds itself, a sky small enough to stand round a head.
public partial class Valley
{
    static readonly Color TwoMindGlass=new("c9b4ff"),TwoThought=new("a86bff"),TwoNightPage=new("5a4bd6"),TwoPageGold=new("ffd98a"),TwoOrbitBrass=new("d9a24a"),TwoChipRose=new("ff8fc8"),TwoDeepShell=new("4fb8e8"),TwoPearl=new("f4e9ff"),TwoChoirGold=new("ffe3a0"),TwoHush=new("3b2470"),TwoEnvy=new("7dff9a"),TwoChestWood=new("4a2a78");

    // ── Hex. One white thought goes into the prism and seven come out. Only the green one stays in the foe.
    float TwoMindPrism(Casting c)
    {
        c.Beats(.573f,.887f,1.531f,2.431f);
        var f=DrillFloor(c,2.431f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var home=HcChest(c,c.Who.Id)+SZ*.43f;var hang=home.Lerp(q,.53f)+SZ*.97f;var way=(q-hang).Normalized();
        SocketLight(f,()=>home,.007f,.271f,TwoMindGlass);
        float Out(float t)=>Ease(t,.093f,.531f)-Ease(t,1.671f,2.213f);
        Vector3 At(float t)=>home.Lerp(hang,Out(t))+SZ*(.71f*Crest(Out(t))+.05f*MathF.Sin(t*4));
        float Big(float t)=>Math.Max(.05f,.13f+.87f*Ease(t,.131f,.531f)-.87f*Ease(t,1.671f,2.131f))*(1-Ease(t,2.171f,2.271f)*.95f);
        var prism=f.Hub("Prism",default);prism.StartAt=.071f;SpUntil(prism,2.283f,0);
        // It tumbles on the way in, then stands on its end and holds still for the thought.
        prism.Animate=(p,t)=>{t+=.071f;float set=Ease(t,.431f,.671f)-Ease(t,1.571f,1.913f);p.Node.Position=At(t);p.Node.Basis=new Basis((x+SZ*.7f).Normalized(),(1-set)*5.3f*t)*new Basis(SZ,.37f+.11f*MathF.Sin(t*3)+(1-set)*3*t);p.Node.Scale=Vector3.One*Big(t);};
        Vector3[] T(float z,float r)=>[.. TwoRing(SZ*z,x,face with{Z=0},r,r,3,.52f).SelectMany((v,i)=>{var w=TwoRing(SZ*z,x,face with{Z=0},r,r,3,.52f);return new[]{v.Lerp(w[(i+1)%3],.07f),v.Lerp(w[(i+1)%3],.93f)};})];
        TwoSolid(f,prism,"Mind prism",[T(-1.03f,.61f),T(-.93f,.73f),T(.93f,.73f),T(1.03f,.61f)],TwoMindGlass,Surface.Mint);
        foreach(int s in new[]{-1,1}){TwoSolid(f,prism,"Prism cap",[T(s*1.05f,.67f),T(s*1.13f,.57f),T(s*1.27f,.31f),T(s*1.61f,.04f)],TwoThought,Surface.Bronze);}
        for(int k=0;k<6;k++){float a=k*1.0472f;int n=k;var chip=f.Hub("Prism moon",default);chip.StartAt=.311f;SpUntil(chip,2.031f,0);chip.Animate=(p,t)=>{t+=.311f;float g=Ease(t,.311f+.02f*n,.571f+.02f*n)*(1-Ease(t,1.771f,2.021f));float w=a+t*2.1f;p.Node.Position=At(t)+(x*MathF.Cos(w)+(face with{Z=0})*MathF.Sin(w))*(1.07f*g)+SZ*(.31f*MathF.Sin(w*2));p.Node.Basis=new Basis((SZ+x).Normalized(),t*5+n);p.Node.Scale=Vector3.One*Math.Max(.03f,g);};TwoShard(f,chip,"Prism cap",-SZ*.09f,SZ*.17f,.071f,5,TwoThought,Surface.Bronze,.5f,0);}
        // The white thought.
        var beam=f.Hub("White thought",default);beam.StartAt=.803f;SpUntil(beam,1.131f,0);beam.Animate=(p,t)=>{t+=.803f;float go=Ease(t,.803f,.903f),end=Ease(t,.971f,1.121f);p.Node.Position=home.Lerp(hang,end);p.Node.Basis=TwoAlong(hang-home,face);p.Node.Scale=new Vector3(Math.Max(.03f,(go-end)*home.DistanceTo(hang)),1,1);};
        TwoSolid(f,beam,"White ray",[TwoRing(default,SY,SZ,.031f,.031f,8),TwoRing(SX*.13f,SY,SZ,.061f,.061f,8),TwoRing(SX*.87f,SY,SZ,.061f,.061f,8),TwoRing(SX,SY,SZ,.031f,.031f,8)],TwoPearl,Surface.Mint,true);
        // Seven blades leave the far face as a fan and bend back together on the foe.
        const int hues=7;
        for(int k=0;k<hues;k++){
            int n=k;float fan=(k-3)/3f;bool green=k==3;float go=.887f+.004f*Math.Abs(k-3);var tip=q+x*(.13f*fan)+SZ*(.21f*fan)+face*.27f;var bow=hang.Lerp(q,.51f)+(SZ*1.47f+x*.31f)*fan+face*.31f*(1-fan*fan);
            Vector3 Path(float u)=>hang*((1-u)*(1-u))+bow*(2*u*(1-u))+tip*(u*u);
            float over=green&&held?2.031f:1.197f+.031f*k;var ray=f.Hub($"Ray {k}",default);ray.StartAt=go;SpUntil(ray,over+.313f,0);
            ray.Animate=(p,t)=>{t+=go;float u=Math.Clamp((t-go)/(1.05f-go),0,1),v=Math.Max(0,t-over);u*=.5f+.5f*u;var out_=(SZ*fan+x*.4f*fan+face*.5f).Normalized();p.Node.Position=Path(u)+out_*(1.9f*v)-SZ*(4.7f*v*v);p.Node.Basis=TwoAlong(Path(Math.Min(1,u+.05f))-Path(u-.05f),face)*new Basis(SX,v*11);float size=Ease(t,go,go+.03f)*(1-.9f*Ease(v,.171f,.307f));p.Node.Scale=new Vector3(1+.6f*(1-u),1,1)*Math.Max(.03f,size);};
            TwoCut(f,ray,"Ray blade",[-SX*.83f,-SX*.31f-SY*.097f,SX*.21f-SY*.117f,SX*.47f,SX*.21f+SY*.117f,-SX*.31f+SY*.097f],SZ*.053f,TwoMindGlass,Surface.Mint,.03f);
        }
        FuryReaction(c,m,1.05f,.067f);HcBurst(c,HcWorld(m),1.05f,3.6f,12);Quake(c,1.05f,.037f,.13f);Slivers(f,q+face*.3f,x,1.77f,14,TwoMindGlass,1.053f,.13f);Brief(f.Light("Colours meet",q+face*.5f,2.93f,TwoPearl,Surface.Starburst,.87f),1.021f,.231f,.3f);
        TwoCoat(f,"two_mindprism",p=>p.Name=="Mind prism"?0:p.Name=="Prism cap"?1:p.Name=="White ray"?2:p.Name=="Ray blade"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("hue",p.Parent!.Name.StartsWith("Ray ")&&int.TryParse(p.Parent.Name["Ray ".Length..],out int no)?no/6f:0);s.SetShaderParameter("wake",Ease(t,.571f,.871f)*(1-Ease(t,1.571f,1.971f)));s.SetShaderParameter("split",Ease(t,.861f,.893f)*(1-Ease(t,1.021f,1.291f)));
        });
        TwoStrip(f);
        return .887f;
    }

    // ── Blight. A page of the oracle's book folds itself into a crane for every foe. On the foe it opens again and seals it.
    float TwoPageCranes(Casting c)
    {
        c.Beats(.631f,.891f,1.871f,2.713f);
        var f=DrillFloor(c,2.713f);var face=HcCam(c);var x=SZ.Cross(face);int proof=TwoStudy!.Miss?c.Marks[0]:int.MinValue;var home=HcChest(c,c.Who.Id);var palm=TwoPalm(c);var from=home+SZ*1.61f+x*.51f;
        SocketLight(f,palm,.007f,.291f,TwoNightPage);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i],no=i;bool seal=m!=proof;var q=HcChest(c,m);var way=((q-from) with{Z=0}).Normalized();var rest=from+x*((i-(c.Marks.Length-1)*.5f)*2.03f)+SZ*(.17f*i)+face*(.31f*(i%2));float lag=.037f*i;
            Vector3 Fly(float t){
                float go=.791f,u=Math.Clamp((t-go)/(1.05f-go),0,1);u=u*u*(1.7f-.7f*u);var lift=Ease(t,.071f+lag,.371f+lag);var a=palm().Lerp(rest,lift)+SZ*(.09f*MathF.Sin(t*5+no));var land=q+face*.39f;
                return a.Lerp(land,u)+SZ*(.91f*Crest(u))-way*(.37f*Crest((t-.651f)/.31f));
            }
            // Flat at first, then up on its folds, then flat again against the chest.
            float Fold(float t)=>Ease(t,.411f+lag,.691f+lag)-(seal?Ease(t,1.053f,1.193f):0);
            Basis Turn(float t){float u=Ease(t,.671f,.931f),on=seal?Ease(t,1.041f,1.171f):0,sit=1-Ease(t,.311f+lag,.591f+lag);var fly=TwoAlong((way-SZ*(.71f*Ease(t,.891f,1.05f)-.3f*(1-u))).Normalized(),SZ);var show=TwoAlong((SZ*.77f+x*.63f).Normalized(),face);return new Basis(fly.GetRotationQuaternion().Slerp(show.GetRotationQuaternion(),Math.Max(on,sit)));}
            float over=seal?2.071f+.043f*i:1.097f;
            Vector3 Fall(float t){float v=Math.Max(0,t-over);return seal?default:(x*1.3f+face*.9f)*v-SZ*(3.3f*v*v);}
            float Size(float t)=>Math.Max(.04f,Ease(t,.061f+lag,.331f+lag))*1.13f*(seal?1-.31f*Ease(t,1.053f,1.193f):1);
            var land=q+face*.39f;
            Piece Seat(string name,Func<float,Basis> bend){var h=f.Hub(name,default);h.StartAt=.061f+lag;float at=h.StartAt;SpUntil(h,over+.471f,0);h.Animate=(p,t)=>{t+=at;p.Node.Position=Fly(t)+Fall(t);p.Node.Basis=Turn(t)*new Basis(SX,(seal?0:7)*Math.Max(0,t-over))*bend(t)*Basis.FromScale(Vector3.One*Size(t));};return h;}
            float Beat(float t)=>.61f*Fold(t)+.53f*Fold(t)*MathF.Sin(t*19+no)*(1-Ease(t,.931f,1.05f))-.71f*Ease(t,.951f,1.05f)*(1-Ease(t,1.06f,1.19f));
            foreach(int s in new[]{-1,1}){
                var wing=Seat($"Page {i}",t=>new Basis(SX,s*Beat(t)));
                TwoCut(f,wing,"Page wing",[SX*.47f,SX*.31f+SY*s*.61f,-SX*.03f+SY*s*1.23f,-SX*.17f+SY*s*.67f,-SX*.47f],SZ*.023f,TwoNightPage,Surface.Bark,.02f);
                TwoPart(f,wing,"Page crease",[SX*.05f+SZ*.03f,-SX*.01f+SY*s*1.13f+SZ*.03f],SZ,'J',.021f,TwoPageGold,Surface.Mint);
            }
            var neck=Seat($"Page {i}",t=>new Basis(SY,-.91f*Fold(t))*Basis.FromScale(new Vector3(1,1-.63f*Fold(t),1+3.1f*Fold(t))));
            TwoCut(f,neck,"Page wing",[-SY*.47f,SX*.61f-SY*.23f,SX*1.19f,SX*.61f+SY*.23f,SY*.47f],SZ*.023f,TwoNightPage,Surface.Bark,.02f);
            var bill=f.Hub($"Page {i}",default);bill.StartAt=.411f+lag;float bs=bill.StartAt;SpUntil(bill,seal?1.151f:over+.471f,0);bill.Animate=(p,t)=>{t+=bs;var b=Turn(t)*new Basis(SX,(seal?0:7)*Math.Max(0,t-over));float g=Fold(t);p.Node.Position=Fly(t)+Fall(t)+b*(new Basis(SY,-.91f*g)*(SX*1.13f))*Size(t);p.Node.Basis=b*new Basis(SY,.37f);p.Node.Scale=Vector3.One*Math.Max(.03f,g)*Size(t);};
            TwoShard(f,bill,"Page beak",-SX*.07f,SX*.47f,.087f,4,TwoPageGold,Surface.Bronze,.2f,0);
            var tail=Seat($"Page {i}",t=>new Basis(SY,.67f*Fold(t))*Basis.FromScale(new Vector3(1,1-.57f*Fold(t),1+2.7f*Fold(t))));
            TwoCut(f,tail,"Page wing",[SY*.47f,-SX*.61f+SY*.23f,-SX*1.19f,-SX*.61f-SY*.23f,-SY*.47f],SZ*.023f,TwoNightPage,Surface.Bark,.02f);
            var keel=Seat($"Page {i}",t=>Basis.FromScale(new Vector3(1,1,Math.Max(.05f,Fold(t)))));
            TwoSolid(f,keel,"Page wing",[TwoRing(-SX*.47f,SY,SZ,.02f,.02f,4),TwoRing(-SX*.05f-SZ*.05f,SY,SZ,.19f,.23f,4),TwoRing(SX*.47f,SY,SZ,.02f,.02f,4)],TwoNightPage,Surface.Bark);
            FuryReaction(c,m,1.05f,.049f);HcBurst(c,HcWorld(m),1.05f,3.2f,10);Slivers(f,q+face*.3f,x,1.43f,11,TwoPageGold,1.053f,.12f);Brief(f.Light("Beak strikes",q+face*.5f,2.57f,TwoNightPage,Surface.Starburst,.85f),1.021f,.231f,.3f);
            if(seal){
                // The word on the seal stands up from the page.
                var word=f.Hub("Page word",default);word.StartAt=1.131f;SpUntil(word,over+.271f,0);word.Animate=(p,t)=>{t+=1.131f;float g=Ease(t,1.131f,1.271f)*(1-Ease(t,over,over+.261f));p.Node.Position=land+face*(.05f+.07f*g);p.Node.Basis=TwoAlong(x,face);p.Node.Scale=Vector3.One*Math.Max(.03f,g);};
                TwoPart(f,word,"Page crease",Enumerable.Range(0,25).Select(k=>SX*(.37f*MathF.Cos(k*.2618f))+SY*(.37f*MathF.Sin(k*.2618f))).ToArray(),SZ,'V',.047f,TwoPageGold,Surface.Bronze);foreach(int s in new[]{-1,1})TwoPart(f,word,"Page crease",[-SX*.23f-SY*s*.23f,SX*.23f+SY*s*.23f],SZ,'V',.057f,TwoPageGold,Surface.Bronze);
            }
        }
        Quake(c,1.05f,.037f,.12f);
        TwoCoat(f,"two_nightpage",p=>p.Name=="Page wing"?0:p.Name is "Page crease" or "Page beak"?1:-1,(p,s,t)=>{int no=p.Parent!.Name.StartsWith("Page ")&&int.TryParse(p.Parent.Name["Page ".Length..],out int h)?h:0;bool ok=c.Marks[no]!=proof;float o=ok?2.071f+.043f*no:1.131f;s.SetShaderParameter("wake",Ease(t,.231f,.691f));s.SetShaderParameter("burn",Ease(t,o,o+.451f));s.SetShaderParameter("hold",ok?Ease(t,1.097f,1.231f):0);});
        TwoStrip(f);
        return .891f;
    }

    // ── Mind Tap. A small sky stands round the foe's head. When its worlds fall into line they close, and the hours go to the oracle.
    float TwoMindOrrery(Casting c)
    {
        c.Beats(.671f,.889f,1.671f,2.771f);
        var f=DrillFloor(c,2.771f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,own);
        SocketLight(f,()=>home,.007f,.217f,TwoOrbitBrass);DenTrail(f,home,foot+SZ*.1f,SZ*1.9f,TwoOrbitBrass,.051f,.177f,.87f);
        TwoGround(f,"two_ground_mind",0,foot,2.23f,1.61f,x,.193f,2.651f,TwoThought,TwoPageGold,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.05f)*(1-Ease(t,1.971f,2.271f))));
        float Up(float t)=>Ease(t,.271f,.631f)-Ease(t,1.991f,2.471f);
        // A mast behind the foe carries the wheelwork over its head.
        var mast=f.Hub("Orrery mast",default);mast.Animate=(p,t)=>{p.Node.Position=foot-SZ*(3.9f*(1-Up(t)));};
        var axle=HcCrown(c,m)+SZ*.47f;axle.X=foot.X;axle.Y=foot.Y;float high=axle.Z;
        TwoPart(f,mast,"Orrery brass",TwoSmooth(18,-flat*1.13f-SZ*.3f,-flat*1.21f+SZ*.9f,-flat*1.03f+SZ*(high-.1f),-flat*.47f+SZ*(high+.41f),SZ*(high+.23f)),x,'J',.107f,TwoOrbitBrass,Surface.Bronze);
        foreach(int s in new[]{-1,0,1})TwoPart(f,mast,"Orrery brass",TwoSmooth(10,-flat*1.17f+SZ*.71f,-flat*(1.27f+.2f*(1-Math.Abs(s)))+x*s*.41f+SZ*.31f,-flat*(1.31f+.37f*(1-Math.Abs(s)))+x*s*.67f-SZ*.2f),SZ,'J',.083f,TwoOrbitBrass,Surface.Bronze);
        var sun=f.Hub("Orrery sun",default);sun.Animate=(p,t)=>{p.Node.Position=axle-SZ*(3.9f*(1-Up(t)));p.Node.Basis=new Basis(SZ,t*2.3f);};
        TwoShard(f,sun,"Orrery heart",-SZ*.21f,SZ*.31f,.23f,8,TwoPageGold,Surface.Mint,.5f,0);for(int k=0;k<12;k++){float a=k*.5236f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoShard(f,sun,"Orrery brass",o*.23f,o*(k%2==0?.53f:.41f),.047f,4,TwoOrbitBrass,Surface.Bronze,.4f,0);}
        float line=MathF.Atan2((x*-1+face*.35f).Dot(flat),(x*-1+face*.35f).Dot(x));
        for(int k=0;k<4;k++){
            int n=k;float reach=.93f+.43f*k,lag=.023f*k,drop=high-q.Z-.41f+.17f*k,size=new[]{.27f,.41f,.35f,.55f}[k];
            float Way(float t)=>line+(1.05f-Math.Min(t,1.05f))*(9.7f-1.9f*n)+(t>1.05f?(t-1.05f)*(.7f+.2f*n):0);
            float Reach(float t)=>reach-(reach-.31f)*(Ease(t,.971f,1.05f)-Ease(t,1.171f,1.531f));
            var arm=f.Hub($"Orbit {k}",default);arm.Animate=(p,t)=>{p.Node.Position=axle-SZ*(.05f+.07f*n+3.9f*(1-Up(t-lag)));p.Node.Basis=TwoAlong(x*MathF.Cos(Way(t))+flat*MathF.Sin(Way(t)),SZ);p.Node.Scale=new Vector3(Reach(t)*Math.Max(.05f,Ease(t,.471f+lag,.731f+lag)),1,1);};
            TwoPart(f,arm,"Orrery brass",[-SX*.23f,SX],SZ,'J',.047f,TwoOrbitBrass,Surface.Bronze);
            var ball=f.Hub($"World {k}",default);ball.Animate=(p,t)=>{var o=x*MathF.Cos(Way(t))+flat*MathF.Sin(Way(t));p.Node.Position=axle+o*(Reach(t)*Math.Max(.05f,Ease(t,.471f+lag,.731f+lag)))-SZ*(drop+3.9f*(1-Up(t-lag)));p.Node.Basis=new Basis((SZ+x*.3f).Normalized(),t*(3+n));};
            var stem=f.Hub($"Orbit {k}",default);stem.Animate=(p,t)=>p.Node.Position=ball.Node.Position;TwoPart(f,stem,"Orrery brass",[SZ*(size*.8f),SZ*drop],SX,'J',.029f,TwoOrbitBrass,Surface.Bronze);
            On(f.Ovoid("Orrery world",default,SZ,size*2,size*2,TwoThought,Surface.Mint),ball);
            if(k==1)TwoPart(f,ball,"Orrery brass",Enumerable.Range(0,33).Select(j=>SX*(.71f*MathF.Cos(j*.19635f))+SY*(.71f*MathF.Sin(j*.19635f))+SZ*(.19f*MathF.Cos(j*.19635f))).ToArray(),SZ,'V',.071f,TwoOrbitBrass,Surface.Bronze);
            if(k==3)for(int j=0;j<2;j++){float a=j*3.14f;TwoShard(f,ball,"Orrery heart",SX*.73f*MathF.Cos(a)+SY*.1f,SX*.91f*MathF.Cos(a)+SZ*.17f,.091f,6,TwoPageGold,Surface.Mint,.5f,0);}
        }
        FuryReaction(c,m,1.05f,.077f);HcBurst(c,HcWorld(m),1.05f,3.9f,13);Quake(c,1.05f,.053f,.16f);Slivers(f,q,x,1.87f,15,TwoThought,1.053f,.13f);Brief(f.Light("Worlds close",q+face*.5f,3.11f,TwoThought,Surface.Starburst,.89f),1.021f,.241f,.3f);
        float take=TwoStudy!.Awake?.55f:.45f;
        TwoDrawn(f,c,m,1.063f,.75f,.75f-take,TwoThought,()=>HcChest(c,own),.427f);
        TwoCoat(f,"two_orrery",p=>p.Name=="Orrery brass"?0:p.Name=="Orrery heart"?1:p.Name=="Orrery world"?2:-1,(p,s,t)=>{s.SetShaderParameter("world",p.Parent!.Name.StartsWith("World ")&&int.TryParse(p.Parent.Name["World ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,.571f,.931f)*(1-Ease(t,2.071f,2.391f)));s.SetShaderParameter("line",Ease(t,.971f,1.05f)*(1-Ease(t,1.171f,1.591f)));});
        TwoStrip(f);
        return .889f;
    }

    // ── False Vision. A brass tube that shows a foe itself in pieces. First its blessing falls into the pattern, then its armour.
    float TwoFalsePattern(Casting c)
    {
        c.Beats(.571f,.893f,1.571f,2.513f);
        var f=DrillFloor(c,2.513f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var home=HcChest(c,c.Who.Id)+SZ*.37f;var hang=q-x*2.27f+SZ*.91f+face*.37f;
        SocketLight(f,()=>home,.007f,.271f,TwoChipRose);
        float Out(float t)=>Ease(t,.093f,.487f)-Ease(t,1.731f,2.291f);
        Vector3 At(float t)=>home.Lerp(hang,Out(t))+SZ*(.83f*Crest(Out(t))+.04f*MathF.Sin(t*4))-(q-hang).Normalized()*(.37f*Crest((t-1.021f)/.31f));
        var aim=((q-hang).Normalized()*.67f+face*.83f).Normalized();
        Basis Lie(float t){var a=TwoAlong(x+SZ*.3f,face).GetRotationQuaternion();var b=TwoAlong(aim,SZ).GetRotationQuaternion();return new Basis(a.Slerp(b,Ease(t,.271f,.571f)-Ease(t,1.671f,1.971f)));}
        // Two clicks: one when the blessing falls in, one when the pattern is let go.
        float Click(float t)=>.17f*t+1.0472f*(Ease(t,.771f,.861f)+Ease(t,.951f,1.031f)+Ease(t,1.571f,1.771f));
        float Size(float t)=>Math.Max(.05f,.17f+.83f*Ease(t,.131f,.487f)-.83f*Ease(t,1.731f,2.213f))*(1-.95f*Ease(t,2.271f,2.371f));
        for(int k=0;k<3;k++){
            int n=k;float r=.53f+.17f*k;var tube=f.Hub($"Tube {k}",default);tube.StartAt=.071f;SpUntil(tube,2.383f,0);
            tube.Animate=(p,t)=>{t+=.071f;float pull=Ease(t,.311f,.571f)-Ease(t,1.671f,1.913f);p.Node.Position=At(t)+Lie(t)*(SX*(.57f*(n-1)*(.13f+.87f*pull)))*Size(t);p.Node.Basis=Lie(t)*new Basis(SX,(n==1?-1:1)*Click(t))*Basis.FromScale(Vector3.One*Size(t));};
            Vector3[] H(float o,float g)=>TwoRing(SX*o,SY,SZ,g,g,12,.26f);
            // Open at the mouth. The inner wall is a mirror.
            TwoSolid(f,tube,"Pattern tube",n==2?[H(.31f,r*.87f),H(.39f,r*1.09f),H(.29f,r*1.13f),H(.17f,r),H(-.31f,r*.93f),H(-.33f,r*.8f),H(-.05f,r*.79f)]:[H(-.37f,n==0?.05f:r*.8f),H(-.35f,r*.89f),H(-.21f,r*.97f),H(.31f,r*.93f),H(.33f,r*.8f),H(.05f,r*.79f)],TwoOrbitBrass,Surface.Bronze);
            for(int j=0;j<6;j++){float a=j*1.0472f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,tube,"Pattern stud",o*r*.93f,o*(r+.17f),.071f,5,TwoChipRose,Surface.Mint,.4f,0);}
        }
        var pane=f.Hub("Pattern pane",default);pane.StartAt=.311f;SpUntil(pane,2.013f,0);pane.Animate=(p,t)=>{t+=.311f;float pull=Ease(t,.311f,.571f)-Ease(t,1.671f,1.913f);p.Node.Position=At(t)+Lie(t)*(SX*(.921f*pull))*Size(t);p.Node.Basis=Lie(t)*new Basis(SX,Click(t));p.Node.Scale=Vector3.One*Size(t)*Math.Max(.03f,pull);};
        TwoSolid(f,pane,"Pattern glass",[TwoRing(-SX*.05f,SY,SZ,.77f,.77f,24),TwoRing(SX*.01f,SY,SZ,.77f,.77f,24)],TwoChipRose,Surface.Mint);
        // Eighteen loose pieces, six of a kind, always mirrored.
        for(int k=0;k<18;k++){
            int n=k;int kind=k/6;float a=(k%6)*1.0472f+(k%2==0?1:-1)*.19f*kind;float go=1.019f+.003f*(k%6)-.004f*kind,over=1.131f+.017f*k;var tip=q+(x*MathF.Cos(k*2.399f)+SZ*MathF.Sin(k*2.399f))*(.13f+.021f*k)+face*.21f;
            var chip=f.Hub($"Chip {kind}",default);chip.StartAt=.451f+.011f*k;float at=chip.StartAt;SpUntil(chip,over+.331f,0);
            Vector3 Rest(float t){float r=(kind==0?.23f:kind==1?.47f:.63f)+.09f*MathF.Sin(t*3.1f+kind*2);var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);return At(t)+Lie(t)*(new Basis(SX,Click(t))*(o*r)+SX*(.99f+.03f*kind))*Size(t);}
            chip.Animate=(p,t)=>{t+=at;float u=Math.Clamp((t-go)/(1.05f+.001f*n-go),0,1),v=Math.Max(0,t-over);var o0=Rest(Math.Min(t,go));p.Node.Position=o0.Lerp(tip,u*u)+(tip-q)*(3.1f*v)-SZ*(5.1f*v*v);p.Node.Basis=Lie(t)*new Basis(SX,Click(Math.Min(t,go))+a+v*7)*new Basis(SY,.3f*MathF.Sin(t*5+n)+v*9);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,at,at+.13f)*(1-Ease(v,.181f,.325f)));};
            TwoCut(f,chip,"Pattern chip",kind==0?[SY*.23f,SZ*.11f,-SY*.11f,-SZ*.11f]:kind==1?[SY*.19f+SZ*.05f,SY*.03f+SZ*.17f,-SY*.19f+SZ*.03f,-SY*.05f-SZ*.15f,SY*.13f-SZ*.11f]:[SY*.17f-SZ*.1f,SZ*.19f,-SY*.17f-SZ*.1f],SX*.043f,TwoChipRose,Surface.Mint,.03f);
        }
        // The blessing is on the foe until the first click. Its six pieces go into the tube.
        for(int k=0;k<6;k++){float a=k*1.0472f,go=.641f+.011f*k;int n=k;var bit=f.Hub("Blessing bit",default);bit.StartAt=.391f;SpUntil(bit,go+.231f,0);bit.Animate=(p,t)=>{t+=.391f;float u=Ease(t,go,go+.223f);var ring=q+(x*MathF.Cos(a+t*3)+SZ*MathF.Sin(a+t*3))*.71f+face*.31f;p.Node.Position=ring.Lerp(At(t)+aim*.8f,u)+face*(.31f*Crest(u));p.Node.Basis=TwoAlong(x*MathF.Cos(a+t*3)+SZ*MathF.Sin(a+t*3),face)*new Basis(SX,u*7);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.391f,.531f)*(1-.7f*Ease(u,.6f,1)));};TwoCut(f,bit,"Blessing piece",[-SX*.13f-SY*.31f,SX*.09f-SY*.27f,SX*.17f,SX*.09f+SY*.27f,-SX*.13f+SY*.31f,-SX*.03f],SZ*.047f,TwoPageGold,Surface.Bronze,.03f);}
        FuryReaction(c,m,1.05f,.073f);HcBurst(c,HcWorld(m),1.05f,3.8f,13);Quake(c,1.05f,.047f,.14f);Slivers(f,q+face*.3f,x,1.81f,14,TwoChipRose,1.053f,.13f);Brief(f.Light("Pattern lands",q+face*.5f,3.01f,TwoChipRose,Surface.Starburst,.87f),1.021f,.241f,.3f);
        if(held){
            // What is left of the armour hangs in mirrored halves that no longer meet.
            for(int k=0;k<6;k++){int n=k,s=k%2==0?1:-1;float go=1.073f+.013f*k,over=1.971f+.029f*k;var half=f.Hub("Broken plate",default);half.StartAt=go;SpUntil(half,over+.361f,0);var seat=q+x*(s*(.31f+.07f*(k/2)))+SZ*(.31f-.33f*(k/2))+face*.29f;half.Animate=(p,t)=>{t+=go;float g=Ease(t,go,go+.13f),v=Math.Max(0,t-over);p.Node.Position=seat+x*(s*(.19f*g+.9f*v))-SZ*(4.3f*v*v);p.Node.Basis=TwoAlong(x*s,face)*new Basis(SZ,s*.21f*g+v*4)*new Basis(SX,v*5);p.Node.Scale=Vector3.One*Math.Max(.03f,g*(1-Ease(v,.211f,.353f)));};TwoCut(f,half,"Broken plate",[-SX*.19f-SY*.13f,-SX*.05f-SY*.19f,SX*.23f-SY*.15f,SX*.31f+SY*.03f,SX*.15f+SY*.17f,-SX*.13f+SY*.11f,-SX*.07f],SZ*.053f,TwoChipRose,Surface.Bronze,.04f);}
        }
        TwoCoat(f,"two_falsepattern",p=>p.Name=="Pattern tube"?0:p.Name is "Pattern stud" or "Pattern chip"?1:p.Name=="Pattern glass"?2:p.Name=="Blessing piece"?3:p.Name=="Broken plate"?4:-1,(p,s,t)=>{s.SetShaderParameter("sort",p.Parent!.Name.StartsWith("Chip ")&&int.TryParse(p.Parent.Name["Chip ".Length..],out int no)?no:3);s.SetShaderParameter("wake",Ease(t,.471f,.771f)*(1-Ease(t,1.671f,2.013f)));s.SetShaderParameter("click",Crest((t-.771f)/.19f)+Crest((t-.971f)/.17f));});
        TwoStrip(f);
        return .893f;
    }

    // ── Foresight. An octopus that sees what comes next. The foe's coming turns run over its skin, and it runs two of them back.
    float TwoSeerOctopus(Casting c)
    {
        c.Beats(.931f,1.391f,2.391f,3.391f);
        var f=DrillFloor(c,3.391f);int m=c.Marks[0],own=c.Who.Id;bool got=!TwoStudy!.Miss&&!TwoStudy.Off;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,own);var pool=foot-x*2.13f+flat*.47f;
        SocketLight(f,()=>home,.007f,.287f,TwoDeepShell);DenTrail(f,home,pool+SZ*.1f,SZ*1.7f,TwoDeepShell,.071f,.231f,.91f);
        TwoGround(f,"two_ground_mind",1,pool,2.03f,1.47f,x,.263f,3.271f,TwoDeepShell,TwoPearl,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.571f,1.171f)*(1-Ease(t,2.571f,2.871f))));
        float Up(float t)=>Ease(t,.371f,.931f)-Ease(t,2.471f,3.071f);
        Vector3 At(float t)=>pool+SZ*(.43f+.07f*MathF.Sin(t*2.9f)-3.9f*(1-Up(t)))+x*(.17f*Ease(t,1.271f,1.6f)-.31f*Ease(t,1.6f,1.831f));
        // It leans to the foe to look, then draws itself up and back with what it took.
        Basis Lie(float t)=>TwoAlong(x+flat*.93f,SZ)*new Basis(SY,.19f*Ease(t,.931f,1.391f)-.37f*Ease(t,1.6f,1.831f)+.18f*Ease(t,2.231f,2.571f))*new Basis(SX,.07f*MathF.Sin(t*2.1f));
        var seer=f.Hub("Seer",default);seer.Animate=(p,t)=>{float breath=1+.05f*MathF.Sin(t*5)+.09f*Crest((t-1.6f)/.37f);p.Node.Position=At(t);p.Node.Basis=Lie(t)*Basis.FromScale(new Vector3(breath,breath,2-breath)*.89f);};
        Vector3[] M(float back,float z,float w,float d)=>TwoRing(SX*-back+SZ*z,SX,SY,d,w,20);
        TwoSolid(f,seer,"Seer skin",[M(0,-.31f,.31f,.31f),M(0,-.13f,.47f,.43f),M(.01f,.09f,.49f,.43f),M(.05f,.27f,.37f,.35f),M(.13f,.41f,.43f,.41f),M(.27f,.67f,.67f,.63f),M(.41f,.97f,.79f,.73f),M(.57f,1.31f,.71f,.67f),M(.71f,1.59f,.47f,.45f),M(.79f,1.75f,.21f,.2f),M(.81f,1.79f,.03f,.03f)],TwoDeepShell,Surface.Bark,true);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Seer skin",SX*.27f+SY*s*.33f+SZ*.21f,SX+SY*s*.4f,.43f,.41f,TwoDeepShell,Surface.Bark),seer);On(f.Ovoid("Seer eye",SX*.45f+SY*s*.39f+SZ*.25f,SX+SY*s*.41f,.31f,.17f,TwoPageGold,Surface.Mint),seer);TwoPart(f,seer,"Seer brow",TwoSmooth(8,SX*.53f+SY*s*.17f+SZ*.37f,SX*.51f+SY*s*.39f+SZ*.49f,SX*.33f+SY*s*.61f+SZ*.41f,SX*.13f+SY*s*.77f+SZ*.59f),SX,'J',.061f,TwoPearl,Surface.Bark);}
        for(int k=0;k<5;k++)TwoShard(f,seer,"Seer brow",SX*(-.13f-.13f*k)+SZ*(.61f+.27f*k)+SX*(.55f-.02f*k),SX*(-.13f-.13f*k)+SZ*(.71f+.27f*k)+SX*(.77f-.03f*k),.061f,6,TwoPearl,Surface.Bark,.3f,0);
        Vector3 Mouth(float t)=>At(t)+Lie(t)*(SX*.23f-SZ*.17f);
        // Eight arms. Two reach for the foe and six hold on to the edge of the water.
        for(int k=0;k<8;k++){
            int n=k;bool longer=k<2;int links=longer?14:11;var prize=q+x*(k==0?-.41f:.37f)+SZ*(k==0?.79f:.21f)+face*.37f;float turn=(k-2)*1.0472f+.61f;var dir=x*MathF.Cos(turn)+flat*MathF.Sin(turn)*.71f;var side=SZ.Cross(dir);
            Vector3 Arm(float u,float t){
                var a=Mouth(t);var ease=Up(t);if(!longer){float w=t*2.7f+n*1.7f;return At(t)-SZ*.21f+dir*(.27f+1.83f*u*(.5f+.5f*ease))+SZ*(.57f*MathF.Sin(3.1f*Math.Min(1,u*1.2f))-.31f*u+.91f*u*u*u*u)+side*(.37f*MathF.Sin(w+u*4)*u);}
                float reach=Ease(t,1.131f,1.6f)-Ease(t,1.631f,2.013f);var rest=a+x*.61f+SZ*((n==0?.71f:-.17f)+.17f*MathF.Sin(t*3+n))+flat*.31f;var end=rest.Lerp(prize,reach);var mid=a.Lerp(end,.5f)+SZ*((n==0?.67f:-.23f)*(1-.7f*reach)+.13f*MathF.Sin(t*5+u*3))+flat*(.31f*(1-reach));
                float v=1-u;return a*(v*v)+mid*(2*v*u)+end*(u*u);
            }
            for(int j=0;j<links;j++){int no=j;float u=(j+.5f)/links,g=(longer?.167f:.179f)*(1.13f-.87f*u);var link=f.Hub($"Arm {k}",default);link.Animate=(p,t)=>{var a=Arm(u-.5f/links,t);var b=Arm(Math.Min(1,u+.5f/links),t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(b-a,face);p.Node.Scale=new Vector3(Math.Max(.05f,a.DistanceTo(b)*1.13f),1,1);};
                TwoSolid(f,link,"Seer arm",[TwoRing(-SX*.5f,SY,SZ,g*1.07f,g*1.07f,10),TwoRing(SX*.5f,SY,SZ,g*.93f,g*.93f,10)],TwoPearl,Surface.Bark,true);}
            if(longer){
                // A blessing comes away on the tip of the arm and is passed on to the oracle.
                var gem=f.Hub($"Blessing {k}",default);gem.StartAt=.231f;SpUntil(gem,got?2.531f:2.371f,0);var perch=prize;gem.Animate=(p,t)=>{t+=.231f;float take=got?Ease(t,1.6f,1.61f):0,send=Ease(t,2.013f+.05f*n,2.457f+.05f*n);var held=take>0?Arm(1,t):perch+SZ*(.05f*MathF.Sin(t*4+n));p.Node.Position=held.Lerp(HcChest(c,own),send*take)+SZ*(1.31f*Crest(send)*take);p.Node.Basis=new Basis(SZ,t*3+n)*new Basis(SX,.4f);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.231f,.431f)*(1-Ease(t,got?2.431f+.05f*n:2.171f,got?2.525f:2.365f))*(1+.21f*Crest((t-1.571f)/.21f)));};
                TwoShard(f,gem,"Blessing",-SZ*.21f,SZ*.27f,.177f,6,TwoPageGold,Surface.Mint,.5f,0);for(int j=0;j<4;j++){float a=j*1.5708f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoShard(f,gem,"Blessing",o*.17f,o*.31f,.047f,4,TwoPageGold,Surface.Mint,.4f,0);}
            }
        }
        Quake(c,1.6f,.029f,.13f);Brief(f.Light("Turn taken",q+face*.4f,got?3.07f:1.91f,TwoDeepShell,Surface.Starburst,.87f),1.571f,.271f,.3f);Slivers(f,q+face*.3f,x*-1,1.61f,got?14:5,TwoDeepShell,1.607f,.14f);
        // The turns it takes: two rings of the same dark water close round the foe and run the wrong way.
        for(int k=0;k<(TwoStudy.Miss?0:2);k++){int n=k;float go=1.667f+.113f*k;var ring=f.Hub("Shut turn",default);ring.StartAt=go;SpUntil(ring,3.007f,0);ring.Animate=(p,t)=>{t+=go;float g=Ease(t,go,go+.271f),v=Ease(t,2.671f+.05f*n,2.997f);p.Node.Position=(foot+SZ*(.61f+.67f*n)).Lerp(Mouth(t),v);p.Node.Basis=new Basis(x,.21f*(n==0?1:-1))*new Basis(SZ,(n==0?-1:1)*(.9f*t+4*(1-g)));p.Node.Scale=Vector3.One*Math.Max(.03f,(1.9f-.9f*g)*(1-.93f*v));};
            TwoPart(f,ring,"Lost turn",Enumerable.Range(0,41).Select(j=>{float a=j*.1571f,r=.93f-.13f*j/40f;return SX*(r*MathF.Cos(a))+SY*(r*MathF.Sin(a))+SZ*(.13f*j/40f);}).ToArray(),SZ,'V',.093f,TwoPearl,Surface.Bronze);}
        TwoCoat(f,"two_seeroctopus",p=>p.Name=="Seer skin"?0:p.Name=="Seer arm"?1:p.Name=="Seer eye"?2:p.Name=="Lost turn"?3:p.Name=="Blessing"?4:p.Name=="Seer brow"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.671f,1.171f)*(1-Ease(t,2.471f,2.871f)));s.SetShaderParameter("back",Ease(t,1.571f,1.931f)*(1-Ease(t,2.171f,2.571f)));});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Severed Choir. An organ taller than the foes sings one chord. Halfway through it the pipes are cut, and so are the voices.
    float TwoSilencedOrgan(Casting c)
    {
        c.Beats(.971f,1.397f,2.431f,3.397f);
        var f=DrillFloor(c,3.397f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();int proof=TwoStudy!.Miss?c.Marks[0]:int.MinValue;var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var loft=mid-flat*1.37f;var home=HcChest(c,c.Who.Id);
        SocketLight(f,()=>home,.007f,.317f,TwoChoirGold);DenTrail(f,home,loft+SZ*.1f,SZ*2.1f,TwoChoirGold,.071f,.231f,.91f);
        TwoGround(f,"two_ground_mind",2,loft,2.71f,1.27f,x,.263f,3.283f,TwoChoirGold,TwoThought,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.271f)*(1-Ease(t,1.597f,1.631f))));
        float Up(float t)=>Ease(t,.371f,.931f)-Ease(t,2.571f,3.091f);
        var case_=f.Hub("Organ case",default);case_.Animate=(p,t)=>{p.Node.Position=loft-SZ*(3.7f*(1-Up(t)))+x*(.021f*MathF.Sin(t*47)*Ease(t,1.031f,1.397f)*(1-Ease(t,1.597f,1.611f)));p.Node.Basis=new Basis(x.Cross(flat*-1).Dot(SZ)>0?new Basis(x,flat*-1,SZ).GetRotationQuaternion():new Basis(x,flat,SZ*1).GetRotationQuaternion());};
        // The case's own space: X across, Z up, and Front is the side we see.
        var front=(new Basis(x.Cross(flat*-1).Dot(SZ)>0?new Basis(x,flat*-1,SZ).GetRotationQuaternion():new Basis(x,flat,SZ).GetRotationQuaternion()).Inverse()*flat).Normalized();
        TwoBlock(f,case_,"Organ case",SZ*.31f,SX,front,2.21f,.47f,.41f,TwoChoirGold,Surface.Masonry,.07f);TwoBlock(f,case_,"Organ case",SZ*.87f+front*.05f,SX,front,2.03f,.13f,.51f,TwoChoirGold,Surface.Masonry,.2f);TwoBlock(f,case_,"Organ case",SZ*.51f+front*.57f,SX,SZ,.71f,.17f,.07f,TwoChoirGold,Surface.Masonry,.1f);
        for(int k=0;k<11;k++)TwoBlock(f,case_,k%5 is 1 or 3?"Organ dark":"Organ key",SX*((k-5)*.121f)+front*.61f+SZ*(.6f+(k%5 is 1 or 3?.03f:0)),front,SZ,.13f,.049f,.031f,TwoPearl,Surface.Ivory,.1f);
        foreach(int s in new[]{-1,1}){
            // Carved wings close the case at both ends.
            TwoCut(f,case_,"Organ case",[SX*s*2.03f+SZ*.71f,SX*s*2.41f+SZ*.77f,SX*s*2.67f+SZ*1.31f,SX*s*2.53f+SZ*1.87f,SX*s*2.71f+SZ*2.31f,SX*s*2.31f+SZ*2.07f,SX*s*2.19f+SZ*1.57f,SX*s*2.03f+SZ*1.27f],front*.13f,TwoChoirGold,Surface.Masonry,.09f);
            TwoPart(f,case_,"Organ gilt",TwoSmooth(16,SX*s*2.13f+SZ*.87f+front*.17f,SX*s*2.51f+SZ*1.31f+front*.17f,SX*s*2.31f+SZ*1.77f+front*.17f,SX*s*2.57f+SZ*2.17f+front*.17f),front,'V',.057f,TwoPageGold,Surface.Bronze);
        }
        const int pipes=13;
        for(int k=0;k<pipes;k++){
            int n=k;float y=(k-6)*.323f,far=Math.Abs(k-6)/6f;float top=2.93f-.91f*MathF.Pow(far,.8f)-(k%2==0?0:.27f),r=.147f+.013f*(k%2==0?1:-1);float cut=1.67f+.091f*(k-6);bool whole=cut>top-.17f;
            Vector3[] P(float z,float g,float tilt=0)=>Enumerable.Range(0,14).Select(j=>{float a=j*Mathf.Tau/14;return SX*(y+g*MathF.Cos(a))+front*(g*MathF.Sin(a)+.05f)+SZ*(z+tilt*g*MathF.Cos(a));}).ToArray();
            TwoSolid(f,case_,"Organ pipe "+n,[P(.93f,r*.41f),P(1.13f,r),P(cut-.01f,r,.28f)],TwoPearl,Surface.Bronze,true);
            TwoCut(f,case_,"Organ mouth "+n,[SX*(y-.071f)+SZ*1.17f,SX*(y+.071f)+SZ*1.17f,SX*(y+.047f)+SZ*1.33f,SX*y+SZ*1.41f,SX*(y-.047f)+SZ*1.33f],front*(r*1.09f+.05f),TwoPageGold,Surface.Mint,.02f);
            float slip=1.6f+.013f*k;var upper=f.Hub($"Cut {k}",default);upper.Animate=(p,t)=>{float v=Math.Max(0,t-slip),slide=.23f*Ease(v,0,.17f);var o=case_.Node.Basis;var axis=(SX*-1-SZ*.28f).Normalized();float drop=Math.Max(0,v-.13f);var spin=new Basis(front,-1.9f*drop*(1+.1f*(n%3)));var pivot=SX*y+SZ*cut;
                p.Node.Position=case_.Node.Position+o*(pivot+axis*slide+front*(.71f*drop+.1f*(n%3)*drop)-SZ*(4.9f*drop*drop));p.Node.Basis=o*spin;};
            SpUntil(upper,slip+1.03f,0);Vector3 L(Vector3 v)=>v-(SX*y+SZ*cut);
            Vector3[][] U=[P(cut+.01f,r,.28f),P(top,r),P(top+.05f,r*1.17f),P(top+.09f,r*1.13f),P(top+.05f,r*.71f)];TwoSolid(f,upper,"Organ pipe "+n,U.Select(g=>g.Select(L).ToArray()).ToArray(),TwoPearl,Surface.Bronze,true);
        }
        // Silence is a thin black moon that crosses once.
        var blade=f.Hub("Hush blade",default);blade.StartAt=1.271f;SpUntil(blade,1.913f,0);blade.Animate=(p,t)=>{t+=1.271f;float u=Ease(t,1.271f,1.471f),go=Math.Clamp((t-1.513f)/.191f,0,1),v=Ease(t,1.697f,1.903f);float y=-3.1f+6.2f*go;p.Node.Position=case_.Node.Position+x*y+SZ*(1.67f+.28f*y+.5f*(1-u)+1.7f*v)+flat*.17f;p.Node.Basis=new Basis(flat*1,0)*TwoAlong(x+SZ*.28f,flat)*new Basis(SZ,-.7f*(1-go)*0);p.Node.Scale=Vector3.One*Math.Max(.03f,u*(1-v))*1.21f;};
        TwoCut(f,blade,"Hush moon",[SX*.91f,SX*.51f+SY*.51f,-SX*.13f+SY*.77f,-SX*.77f+SY*.71f,-SX*.17f+SY*.41f,SX*.11f,-SX*.17f-SY*.41f,-SX*.77f-SY*.71f,-SX*.13f-SY*.77f,SX*.51f-SY*.51f],SZ*.047f,TwoHush,Surface.Bronze,.02f);
        // Three rings of the chord go out over the foes. The third never arrives.
        for(int k=0;k<3;k++){int n=k;float go=1.013f+.147f*k,over=Math.Min(go+.41f,1.6f);var ring=f.Hub("Sung ring",default);ring.StartAt=go;SpUntil(ring,over+.17f,0);ring.Animate=(p,t)=>{t+=go;float u=(t-go)/.41f,v=Ease(t,over,over+.16f);p.Node.Position=loft+SZ*(1.57f+.1f*n)+flat*(.4f+1.3f*u);p.Node.Basis=new Basis(x,.61f);p.Node.Scale=new Vector3(1,.7f,1)*Math.Max(.05f,.5f+1.9f*u)*(1-.9f*v);};
            var perp=TwoAlong(flat,SZ);TwoPart(f,ring,"Sung ring",Enumerable.Range(0,49).Select(j=>perp*(SY*(MathF.Cos(j*.1309f)*(1+.05f*MathF.Sin(j*1.309f)))+SZ*(MathF.Sin(j*.1309f)*(1+.05f*MathF.Sin(j*1.309f))))).ToArray(),flat,'V',.041f,TwoChoirGold,Surface.Mint);}
        foreach(int m in c.Marks){
            bool hush=m!=proof;var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var lips=HcCrown(c,m)-SZ*.51f+face*.23f;
            // Immunity is a bell of clear gold. The cut goes through it too.
            for(int half=0;half<2;half++){int s=half==0?-1:1;var bell=f.Hub("Ward half",default);bell.StartAt=.171f;SpUntil(bell,hush?2.031f:3.071f,0);bell.Animate=(p,t)=>{t+=.171f;float g=Ease(t,.171f,.471f)*(hush?1:1-Ease(t,2.771f,3.061f)),v=hush?Math.Max(0,t-1.613f):0;p.Node.Position=foot+SZ*1.13f+x*(s*(.9f*v))-SZ*(3.7f*v*v);p.Node.Basis=new Basis(flat,s*2.3f*v)*new Basis(SZ,.2f*t);p.Node.Scale=Vector3.One*Math.Max(.03f,g*(1-.9f*Ease(v,.271f,.411f)));};
                for(int j=0;j<3;j++){float lean=.35f+j*.53f;TwoPart(f,bell,"Ward gold",Enumerable.Range(0,13).Select(i=>{float a=i*Mathf.Pi/12-.5f*Mathf.Pi;float w=MathF.Cos(a),h=MathF.Sin(a);var o=x*s*MathF.Cos(lean)+flat*MathF.Sin(lean)*(j%2==0?1:-1);return o*(.83f*w)+SZ*(1.03f*h);}).ToArray(),SZ,'V',.043f,TwoChoirGold,Surface.Bronze);}}
            Brief(f.Light("Chord cut",q+face*.4f,2.77f,hush?TwoThought:TwoChoirGold,Surface.Starburst,.83f),1.571f,.251f,.3f);Slivers(f,q+face*.3f,x,1.41f,hush?11:4,TwoChoirGold,1.607f,.13f);
            if(!hush)continue;
            // A stopper of the same dark goes into the mouth and turns to lock.
            var plug=f.Hub("Hush plug",default);plug.StartAt=1.631f;SpUntil(plug,2.913f,0);plug.Animate=(p,t)=>{t+=1.631f;float g=Ease(t,1.631f,1.791f),v=Math.Max(0,t-2.571f);p.Node.Position=lips+face*(.71f*(1-g)+1.1f*v)-SZ*(3.7f*v*v);p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,1.5708f*Ease(t,1.771f,1.891f)+4*v);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,1.631f,1.697f)*(1-Ease(v,.211f,.331f)));};
            TwoSolid(f,plug,"Hush moon",[TwoRing(-SX*.13f,SY,SZ,.13f,.13f,12),TwoRing(SX*.05f,SY,SZ,.19f,.19f,12),TwoRing(SX*.09f,SY,SZ,.27f,.27f,12),TwoRing(SX*.15f,SY,SZ,.23f,.23f,12)],TwoHush,Surface.Bronze);TwoBlock(f,plug,"Hush edge",SX*.19f,SY,SX,.23f,.053f,.047f,TwoThought,Surface.Mint,.1f);
        }
        Quake(c,1.6f,.061f,.19f);Quake(c,2.07f,.031f,.21f);
        TwoCoat(f,"two_severedorgan",p=>p.Name=="Organ case"?0:p.Name.StartsWith("Organ pipe")?1:p.Name.StartsWith("Organ mouth")||p.Name is "Organ gilt" or "Sung ring" or "Ward gold"?2:p.Name is "Organ key"?3:p.Name is "Organ dark" or "Hush moon"?4:p.Name=="Hush edge"?5:-1,(p,s,t)=>{
            int no=int.TryParse(p.Name[(p.Name.LastIndexOf(' ')+1)..],out int h)?h:6;float first=.931f+.031f*Math.Abs(no-6);
            // The dark runs along the pipes with the blade.
            float dead=1.523f+.0123f*no;s.SetShaderParameter("sing",Ease(t,first,first+.131f)*(1-Ease(t,dead,dead+.021f)));s.SetShaderParameter("wake",Ease(t,.671f,1.071f)*(1-.8f*Ease(t,1.6f,1.697f)));s.SetShaderParameter("voice",no);s.SetShaderParameter("cutglow",Ease(t,dead,dead+.03f)*(1-Ease(t,dead+.21f,dead+.61f)));
        });
        TwoStrip(f);
        return 1.397f;
    }

    // ── Covet. A chest that is not a chest. It cannot bear to see a gift go to anyone else.
    float TwoJealousMimic(Casting c)
    {
        c.Beats(.971f,1.393f,2.313f,3.413f);
        var f=DrillFloor(c,3.413f);int own=c.Who.Id,foe=TwoStudy!.Foes[0];int weak=TwoStudy!.Low.Concat(TwoStudy!.Team).First(i=>i!=own);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,foe);var home=HcFoot(c,own);home.Z=0;var way=((q-home) with{Z=0}).Normalized();var side=SZ.Cross(way);var stand=home+way*1.31f+flat*-.97f;var gift=HcChest(c,weak);
        // First the reason: the foe blesses its whole side.
        for(int k=0;k<TwoStudy.Foes.Length;k++){int m=TwoStudy.Foes[k];var p0=HcFoot(c,m);p0.Z=0;var hoop=f.Hub("Foe gift",default);hoop.StartAt=.021f+.05f*k;SpUntil(hoop,.571f+.05f*k,0);hoop.Animate=(p,t)=>{p.Node.Position=p0+SZ*(.2f+3.7f*t);p.Node.Basis=new Basis(SZ,t*3);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.13f)*(1-Ease(t,.331f,.54f)));};TwoPart(f,hoop,"Coveted",Enumerable.Range(0,33).Select(j=>SX*(.67f*MathF.Cos(j*.19635f))+SY*(.67f*MathF.Sin(j*.19635f))+SZ*(.07f*MathF.Sin(j*1.178f))).ToArray(),SZ,'V',.071f,TwoPageGold,Surface.Mint);}
        SocketLight(f,()=>HcChest(c,own),.311f,.591f,TwoEnvy);
        TwoGround(f,"two_ground_mind",3,stand,1.53f,1.21f,x,.371f,3.301f,TwoThought,TwoEnvy,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.171f)*(1-Ease(t,2.671f,2.971f))));
        float Up(float t)=>Ease(t,.471f,.871f)-Ease(t,2.697f,3.131f);
        // It hops when it lands, leans back before the tongue goes, and swallows with its whole body.
        float Hop(float t)=>.31f*Crest((t-.831f)/.23f)+.19f*Crest((t-2.071f)/.25f);
        float Open(float t)=>1.19f*(Ease(t,.971f,1.213f)-Ease(t,1.953f,2.031f)+Ease(t,2.231f,2.331f)-Ease(t,2.571f,2.697f))+.09f*MathF.Sin(t*23)*Ease(t,.671f,.871f)*(1-Ease(t,.931f,1.0f));
        float Lean(float t)=>-.31f*Ease(t,1.171f,1.393f)+.61f*Ease(t,1.397f,1.531f)-.47f*Ease(t,1.671f,1.913f)+.17f*Ease(t,1.953f,2.071f);
        Vector3 At(float t)=>stand+SZ*(.07f+Hop(t)-2.3f*(1-Up(t)));
        Basis Face(float t){var to=way.Lerp(((gift-stand) with{Z=0}).Normalized(),Ease(t,2.071f,2.231f)).Normalized();return TwoAlong(to,SZ)*new Basis(SY,Lean(t))*new Basis(SX,.05f*MathF.Sin(t*31)*Ease(t,1.031f,1.171f)*(1-Ease(t,1.397f,1.471f)));}
        var body=f.Hub("Mimic",default);body.Animate=(p,t)=>{float g=1+.13f*Crest((t-1.971f)/.31f);p.Node.Position=At(t);p.Node.Basis=Face(t)*Basis.FromScale(new Vector3(g,g,2-g));};
        const float half=.83f,deep=.53f,tall=.71f;
        // Planks with gaps between them, and dark behind the gaps.
        for(int k=0;k<4;k++){float z=.13f+k*.171f;foreach(int s in new[]{-1,1}){TwoBlock(f,body,"Mimic wood",SX*s*deep+SZ*z,SY,SX,half*(1.0f-.02f*(3-k)),.075f,.061f,TwoChestWood,Surface.Bark,.17f);TwoBlock(f,body,"Mimic wood",SY*s*half+SZ*z,SX,SY,deep*(1-.02f*(3-k)),.075f,.061f,TwoChestWood,Surface.Bark,.17f);}}
        TwoBlock(f,body,"Mimic gullet",SZ*.37f,SX,SZ,deep*.93f,half*.93f,.31f,TwoHush,Surface.Mint,.05f);
        foreach(int s in new[]{-1,1})foreach(int d in new[]{-1,1})TwoPart(f,body,"Mimic gold",[SX*d*(deep+.05f)+SY*s*(half+.03f)+SZ*.03f,SX*d*(deep+.05f)+SY*s*(half+.03f)+SZ*tall],SX*d,'J',.077f,TwoOrbitBrass,Surface.Bronze);
        foreach(int s in new[]{-1,1})foreach(int d in new[]{-1,1})TwoShard(f,body,"Mimic claw",SX*d*(deep-.05f)+SY*s*(half-.1f)+SZ*.11f,SX*d*(deep+.31f)+SY*s*(half+.13f)-SZ*.05f,.097f,6,TwoOrbitBrass,Surface.Bronze,.3f,0);
        var lid=f.Hub("Mimic lid",default);lid.Animate=(p,t)=>{var b=Face(t);p.Node.Position=At(t)+b*(-SX*deep+SZ*tall);p.Node.Basis=b*new Basis(SY,-Open(t));};
        Vector3[] Arch(float y,float g)=>[.. Enumerable.Range(0,11).Select(j=>{float a=j*Mathf.Pi/10;return SX*(deep-(deep*g)*MathF.Cos(a))+SY*y+SZ*(.03f+.43f*g*MathF.Sin(a));}),SX*(deep+deep*.8f*g)+SY*y+SZ*.02f,SX*(deep-deep*.8f*g)+SY*y+SZ*.02f];
        for(int k=0;k<5;k++){float a=-half+k*half*.4f+.015f,b=a+half*.4f-.03f;TwoSolid(f,lid,"Mimic wood",[Arch(a,.97f),Arch(a+.03f,1.05f),Arch(b-.03f,1.05f),Arch(b,.97f)],TwoChestWood,Surface.Bark);}
        foreach(int s in new[]{-1,1})TwoPart(f,lid,"Mimic gold",Enumerable.Range(0,13).Select(j=>{float a=j*Mathf.Pi/12;return SX*(deep-deep*1.11f*MathF.Cos(a))+SY*s*(half*.6f)+SZ*(.03f+.49f*MathF.Sin(a));}).ToArray(),SY,'J',.071f,TwoOrbitBrass,Surface.Bronze);
        // Teeth of moon bone, more than a mouth has room for.
        for(int k=0;k<9;k++){float y=-half*.87f+k*half*.2175f;float l=.23f+.09f*(k%3==1?1:0)+.05f*(k%2);TwoShard(f,body,"Mimic tooth",SX*(deep-.01f)+SY*y+SZ*(tall-.07f),SX*(deep+.11f)+SY*(y+.03f)+SZ*(tall+l*.83f),.079f,5,TwoPearl,Surface.Ivory,.3f,.2f);TwoShard(f,lid,"Mimic tooth",SX*(deep*2+.02f)+SY*(y+.07f)+SZ*.05f,SX*(deep*2+.13f)+SY*(y+.09f)-SZ*l,.079f,5,TwoPearl,Surface.Ivory,.3f,.2f);}
        foreach(int s in new[]{-1,1})foreach(int d in new[]{0,1})On(f.Ovoid("Mimic eye",SX*(deep*1.71f-.27f*d)+SY*s*(.37f+.21f*d)+SZ*(.37f+.09f*d),SX+SZ*.7f,.27f-.09f*d,.17f,TwoEnvy,Surface.Mint),lid);
        On(f.Ovoid("Mimic eye",SX*(deep+.07f)+SZ*.31f,SX,.23f,.13f,TwoEnvy,Surface.Mint),body);TwoPart(f,body,"Mimic gold",Enumerable.Range(0,17).Select(j=>SX*(deep+.09f)+SY*(.19f*MathF.Cos(j*.3927f))+SZ*(.31f+.23f*MathF.Sin(j*.3927f))).ToArray(),SX,'V',.053f,TwoOrbitBrass,Surface.Bronze);
        // The tongue. Out in a fifth of a second, back more slowly because it is carrying something.
        const int links=26;var prize=HcCrown(c,foe)+SZ*.31f+face*.11f;
        Vector3 Root(float t)=>At(t)+Face(t)*(SX*.11f+SZ*(tall+.07f));
        Vector3 Tongue(float u,float t){float go=Math.Clamp((t-1.393f)/.207f,0,1);go=go*go*(3-2*go);float back=Ease(t,1.631f,1.971f);var a=Root(t);var rest=a+Face(t)*(SX*.57f+SZ*.09f);var end=rest.Lerp(prize,go*(1-back));float d=a.DistanceTo(end);var mid=a.Lerp(end,.5f)+SZ*(.21f*d*(1-.6f*go)+.7f*back*(1-back)*4*.3f);float v=1-u;return a*(v*v)+mid*(2*v*u)+end*(u*u)+side*(.17f*MathF.Sin(u*9-t*21)*u*(1-u)*4*(.3f+go*(1-back)));}
        for(int k=0;k<links;k++){int n=k;float u=(k+.5f)/links,g=.171f*(1-.45f*u)+(k>links-4?.05f*(k-links+4):0);var link=f.Hub($"Tongue {k}",default);link.StartAt=1.071f;SpUntil(link,2.013f,0);link.Animate=(p,t)=>{t+=1.071f;var a=Tongue(u-.5f/links,t);var b=Tongue(Math.Min(1,u+.5f/links),t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(b-a,SZ);float w=Ease(t,1.071f,1.193f)*(1-Ease(t,1.931f,2.007f));p.Node.Scale=new Vector3(Math.Max(.03f,a.DistanceTo(b)*1.17f),Math.Max(.05f,w),Math.Max(.05f,w));};
            TwoSolid(f,link,"Mimic tongue",[TwoRing(-SX*.5f,SY,SZ,g*1.13f,g*.67f,12),TwoRing(SX*.5f,SY,SZ,g*1.07f,g*.63f,12)],TwoThought,Surface.Bark,true);}
        // The gift itself: taken off the foe, swallowed, and handed over.
        var gem=f.Hub("Gift",default);gem.StartAt=.231f;SpUntil(gem,2.671f,0);gem.Animate=(p,t)=>{t+=.231f;float inside=Ease(t,1.913f,1.953f)*(1-Ease(t,2.271f,2.291f));float u=Ease(t,2.291f,2.571f);var pos=t<1.6f?prize+SZ*(.05f*MathF.Sin(t*5)):t<2.1f?Tongue(1,t)+SZ*.07f:Root(t).Lerp(gift+face*.31f,u)+SZ*(1.03f*Crest(u));p.Node.Position=pos;p.Node.Basis=new Basis(SZ,t*3)*new Basis(SX,.3f);p.Node.Scale=Vector3.One*Math.Max(.02f,Ease(t,.231f,.431f)*(1-inside)*(1-.7f*Ease(t,2.571f,2.665f)));};
        TwoShard(f,gem,"Coveted",-SZ*.23f,SZ*.31f,.197f,5,TwoPageGold,Surface.Mint,.5f,0);for(int j=0;j<5;j++){float a=j*1.2566f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoShard(f,gem,"Coveted",o*.17f,o*.39f+SZ*.07f,.061f,4,TwoPageGold,Surface.Mint,.4f,0);}
        Quake(c,.947f,.031f,.11f);Quake(c,1.6f,.037f,.13f);Slivers(f,prize,way*-1,1.47f,12,TwoPageGold,1.607f,.13f);Brief(f.Light("Gift torn off",prize+face*.3f,2.47f,TwoEnvy,Surface.Starburst,.85f),1.571f,.261f,.3f);Brief(f.Light("Gift given",gift+face*.3f,2.31f,TwoPageGold,Surface.Corona,.8f),2.551f,.311f,.4f);
        TwoCoat(f,"two_mimic",p=>p.Name=="Mimic wood"?0:p.Name is "Mimic gold" or "Mimic claw"?1:p.Name=="Mimic gullet"?2:p.Name=="Mimic tooth"?3:p.Name=="Mimic eye"?4:p.Name=="Mimic tongue"?5:p.Name=="Coveted"?6:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Tongue ")&&int.TryParse(p.Parent.Name["Tongue ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,.671f,1.071f)*(1-Ease(t,2.671f,2.971f)));s.SetShaderParameter("gulp",Crest((t-1.921f)/.37f));s.SetShaderParameter("look",Ease(t,2.071f,2.231f));});
        TwoStrip(f);
        return 1.393f;
    }
}
