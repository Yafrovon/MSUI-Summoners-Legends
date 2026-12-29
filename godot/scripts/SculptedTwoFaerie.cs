using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Faerie Dragon. Nothing it owns is quite serious. A bird made of split light, a hedgehog with a cold, a butterfly that is
// mostly other butterflies, and a box that has been waiting for somebody to be rude.
public partial class Valley
{
    static readonly Color TwoPrismWhite=new("f4fbff"),TwoPrismRose=new("ff6fb1"),TwoPrismLime=new("a8ff7a"),TwoPrismSky=new("63d3ff"),TwoPrismViolet=new("a779ff"),TwoToyRed=new("e2335a"),TwoToyCream=new("ffeccb"),TwoToyGold=new("ffc65a"),TwoToyTeal=new("1fb6a6"),TwoDustPeach=new("ffb27a"),TwoCurse=new("7b2f9e");

    // ── Glimmer Dart. A hummingbird cut from a prism. It drinks through a needle, and what it drinks from a foe is haste.
    float TwoPrismBird(Casting c)
    {
        c.Beats(.571f,.871f,1.671f,2.437f);
        var f=DrillFloor(c,2.437f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.271f,TwoPrismWhite);
        Vector3 Nest(float t)=>body()+SZ*.91f+x*.47f+SZ*(.07f*MathF.Sin(t*11));var wait=q-x*1.61f+flat*.61f+SZ*.71f;var sting=q-x*.83f+flat*.27f+SZ*.21f;var hang=q-x*1.13f+flat*.53f+SZ*.61f;
        Vector3 At(float t){var a=Nest(t).Lerp(wait+SZ*(.05f*MathF.Sin(t*17)),Ease(t,.411f,.831f))+SZ*(.61f*Crest(Ease(t,.411f,.831f)));a=a.Lerp(sting,Ease(t,.911f,1.043f));a=a.Lerp(hang+x*(.19f*MathF.Sin(t*6))+SZ*(.07f*MathF.Sin(t*9)),Ease(t,held?1.371f:1.081f,held?1.571f:1.231f));return a.Lerp(Nest(t),Ease(t,1.871f,2.251f))+SZ*(.81f*Crest(Ease(t,1.871f,2.251f)));}
        Basis Lie(float t){var look=(q-At(t)).Normalized();var go=(At(Math.Min(2.24f,t+.03f))-At(t-.03f));if(go.LengthSquared()<1e-4f)go=look;float free=1-Ease(t,.671f,.831f)*(1-Ease(t,1.871f,1.971f));var d=look.Lerp(go.Normalized(),free*.8f);if(d.LengthSquared()<.05f)d=x;return TwoAlong(d.Normalized(),SZ)*new Basis(SY,-.31f*(1-Ease(t,.871f,.951f))*(1-free)-.23f*Ease(t,1.371f,1.571f)*(1-free));}
        const float big=1.91f;float Grow(float t)=>Math.Max(.03f,Ease(t,.071f,.371f)*(1-Ease(t,2.171f,2.331f)))*big;
        Piece Seat(string name,Vector3 spot,Func<float,Basis>? turn=null){var h=f.Hub(name,default);h.StartAt=.071f;SpUntil(h,2.341f,0);h.Animate=(p,t)=>{t+=.071f;var b=Lie(t);p.Node.Position=At(t)+b*spot*Grow(t);p.Node.Basis=turn==null?b:b*turn(t);p.Node.Scale=Vector3.One*Grow(t);};return h;}
        Vector3[] R(float u,float w,float h,float z)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,16);
        var bird=Seat("Prism bird",default);
        TwoFlesh(f,bird,"Prism body",[R(-.31f,.03f,.02f,-.11f),R(-.19f,.09f,.08f,-.07f),R(0,.135f,.14f,0),R(.15f,.12f,.12f,.07f),R(.23f,.085f,.085f,.13f),R(.31f,.1f,.1f,.17f),R(.39f,.075f,.07f,.17f),R(.43f,.03f,.03f,.16f)],TwoPrismWhite,Surface.Mint);
        // The needle is longer than the head. It is the only thing about the bird that is sharp.
        TwoFlesh(f,bird,"Prism needle",[TwoRing(SX*.41f+SZ*.16f,SY,SZ,.026f,.026f,10),TwoRing(SX*.63f+SZ*.15f,SY,SZ,.017f,.017f,10),TwoRing(SX*.89f+SZ*.12f,SY,SZ,.004f,.004f,10)],TwoNightDeep,Surface.Mint);
        foreach(int s in new[]{-1,1})On(f.Ovoid("Prism eye",SX*.34f+SY*s*.085f+SZ*.19f,SY*s,.05f,.045f,TwoNightDeep,Surface.Mint),bird);
        // The throat is a bib of nine small plates. They are clear until it drinks.
        for(int k=0;k<9;k++){float a=-.9f+.225f*k;var o=SY*MathF.Sin(a)-SZ*MathF.Cos(a);TwoShard(f,bird,"Prism throat",SX*(.29f-.03f*(k%2))+SZ*.13f+o*.07f,SX*(.17f-.05f*(k%2))+SZ*.09f+o*.17f,.037f,4,TwoPrismRose,Surface.Mint,.5f,0);}
        // Seven long tail plumes, each one colour out of the white.
        for(int k=0;k<7;k++){int n=k;float a=(k-3)*.21f;var plume=Seat("Prism plume",-SX*.27f-SZ*.1f,t=>new Basis(SZ,a*(1+.7f*Ease(t,.831f,.951f)*(1-Ease(t,1.6f,1.871f)))+.07f*MathF.Sin(t*13+n))*new Basis(SY,.13f*MathF.Sin(t*9+n*.7f)+.2f));TwoPlate(f,plume,$"Prism plume {k}",TwoSmooth(6,default,-SX*.27f-SZ*.03f,-SX*(.67f-.05f*Math.Abs(k-3))-SZ*.17f),[.019f,.035f,.043f,.047f,.049f,.04f,.01f],SZ,.011f,Color.FromHsv(k/7f,.7f,1),Surface.Mint);}
        // Wings. They beat too fast to see, so each is drawn where it is and also in three places where it has just been.
        foreach(int s in new[]{-1,1})for(int g=0;g<4;g++){int n=g;var wing=Seat("Prism wing",SX*.07f+SY*s*.1f+SZ*.13f,t=>{float a=(t-.0061f*n)*61;return new Basis(SX,s*(.31f+.87f*MathF.Sin(a)))*new Basis(SY,.47f*MathF.Cos(a));});for(int j=0;j<5;j++){float v=j/4f;TwoPlate(f,wing,n==0?"Prism vane":"Prism ghost",TwoSmooth(4,SY*s*.03f-SX*.03f*j,SY*s*(.37f-.05f*j)+SX*(.09f-.09f*j),SY*s*(.79f-.13f*j)+SX*(.03f-.17f*j)),[.03f,.055f,.06f,.047f,.01f],SZ,.009f,TwoPrismSky.Lerp(TwoPrismViolet,v),Surface.Mint);}}
        // It drinks: beads run back up the needle.
        if(held){for(int k=0;k<7;k++){int n=k;float at=1.063f+.041f*k;var bead=f.Hub("Prism bead",default);bead.StartAt=at;SpUntil(bead,at+.141f,0);bead.Animate=(p,t)=>{float u=t/.137f;var b=Lie(at+t);p.Node.Position=At(at+t)+b*(SX*(1.01f-.71f*u)+SZ*(.12f+.03f*u))*Grow(at+t);p.Node.Basis=b;p.Node.Scale=Vector3.One*Math.Max(.05f,Crest(u))*1.3f;};On(f.Ovoid("Prism bead",default,SX,.17f,.14f,TwoPrismRose,Surface.Mint),bead);}
            // What is left of the foe's hurry hangs round it in seven flat arcs that turn slower and slower.
            for(int k=0;k<7;k++){int n=k;float end=2.011f+.031f*k;var arc=f.Hub("Prism arc",default);arc.StartAt=1.111f+.021f*k;SpUntil(arc,end,0);arc.Animate=(p,t)=>{t+=1.111f+.021f*n;float a=n*.8976f+4.1f*(1-MathF.Exp(-(t-1.1f)*2.7f));float drop=.53f*Ease(t,1.671f,end);var o=x*MathF.Cos(a)+flat*MathF.Sin(a);p.Node.Position=q-SZ*(.17f+drop+.05f*(n%3))+o*.67f;p.Node.Basis=TwoAlong(-x*MathF.Sin(a)+flat*MathF.Cos(a),o);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,1.111f+.021f*n,1.231f+.021f*n)*(1-Ease(t,end-.231f,end-.013f)));};TwoPlate(f,arc,$"Prism plume {k}",TwoSmooth(5,-SX*.27f-SZ*.07f,default,SX*.27f-SZ*.07f),[.013f,.05f,.07f,.07f,.05f,.013f],SZ,.021f,Color.FromHsv(k/7f,.7f,1),Surface.Mint);}
            }
        else for(int k=0;k<7;k++){int n=k;float a=k*.8976f;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var bit=f.Hub("Prism chip",default);bit.StartAt=1.053f;SpUntil(bit,1.571f,0);bit.Animate=(p,t)=>{p.Node.Position=q+flat*.4f+o*(.31f+1.7f*t)-SZ*(3.1f*t*t);p.Node.Basis=TwoAlong(o,face)*new Basis(SX,t*17+n);p.Node.Scale=Vector3.One*Math.Max(.03f,1-Ease(t,.311f,.509f));};TwoShard(f,bit,$"Prism plume {k}",-SX*.13f,SX*.13f,.047f,3,Color.FromHsv(n/7f,.7f,1),Surface.Mint,.5f,.4f);}
        FuryReaction(c,m,1.05f,.049f);HcBurst(c,HcWorld(m),1.05f,3.0f,11);Quake(c,1.05f,.027f,.1f);Slivers(f,q+face*.3f,x,1.71f,14,TwoPrismWhite,1.053f,.13f);Brief(f.Light("Needle goes in",q+face*.7f,2.61f,TwoPrismWhite,Surface.Starburst,.85f),1.021f,.211f,.3f);
        TwoCoat(f,"two_prismbird",p=>p.Name=="Prism body"?0:p.Name.StartsWith("Prism plume")?1:p.Name=="Prism throat"?2:p.Name=="Prism vane"?3:p.Name=="Prism ghost"?4:p.Name=="Prism needle"?5:p.Name=="Prism eye"?6:p.Name=="Prism bead"?7:-1,(p,s,t)=>{s.SetShaderParameter("hue",p.Name.StartsWith("Prism plume ")?(p.Name[^1]-'0')/7f:0f);s.SetShaderParameter("wake",Ease(t,.571f,.931f)*(1-Ease(t,1.871f,2.171f)));s.SetShaderParameter("drunk",held?Ease(t,1.091f,1.411f):0f);});
        TwoStrip(f);
        return .871f;
    }

    // ── Dust Veil. A hedgehog of opal needles rolls up over the party, sneezes, and is suddenly not wearing any.
    float TwoDustHog(Casting c)
    {
        c.Beats(.671f,.887f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcChest(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.271f,TwoPrismViolet);const float sneeze=.957f;
        // It bowls up through the air as a ball, opens over the middle of the party, and goes home the same way.
        float Ball(float t)=>1-Ease(t,.471f,.651f)+Ease(t,2.331f,2.431f);
        Vector3 At(float t){var hang=mid+SZ*1.51f-flat*.31f;float up=Ease(t,.091f,.531f),home=Ease(t,2.371f,2.671f);return (body()+SZ*.4f).Lerp(hang,up).Lerp(body()+SZ*.4f,home)+SZ*(.83f*Crest(up)+.6f*Crest(home)+.05f*MathF.Sin(t*5)-.09f*Ease(t,.771f,.931f)+.31f*Crest((t-sneeze)/.37f))-flat*(.23f*Crest((t-sneeze)/.31f));}
        Basis Lie(float t){var front=TwoAlong((flat*.71f+x*.61f+SZ*.09f).Normalized(),SZ);float roll=11.3f*(1-Ease(t,.091f,.611f))-9.4f*Ease(t,2.351f,2.671f);float look=.41f*MathF.Sin((t-1.3f)*7)*Ease(t,1.371f,1.471f)*(1-Ease(t,2.011f,2.111f));
            return front*new Basis(SZ,look)*new Basis(SY,roll+.37f*Ease(t,.711f,.931f)*(1-Ease(t,.937f,.967f))-.51f*Crest((t-sneeze)/.27f))*new Basis(SX,.05f*MathF.Sin(t*71)*Ease(t,1.171f,1.271f)*(1-Ease(t,1.971f,2.071f)));}
        float Grow(float t)=>Math.Max(.03f,Ease(t,.071f,.371f)*(1-.93f*Ease(t,2.511f,2.691f)))*1.57f;float Swell(float t)=>1+.21f*Ease(t,.711f,.941f)*(1-Ease(t,.951f,.991f));
        Piece Seat(string name,Vector3 spot,Vector3 tuck,Func<float,Basis>? turn=null){var h=f.Hub(name,default);h.StartAt=.071f;SpUntil(h,2.697f,0);h.Animate=(p,t)=>{t+=.071f;var b=Lie(t);p.Node.Position=At(t)+b*spot.Lerp(tuck,Ball(t))*Grow(t);p.Node.Basis=turn==null?b:b*turn(t);p.Node.Scale=Vector3.One*Grow(t)*(name=="Hog body"?Swell(t):1);};return h;}
        Vector3[] R(float u,float w,float h,float z)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,18);
        var trunk=Seat("Hog body",default,default);TwoFlesh(f,trunk,"Hog velvet",[R(-.37f,.03f,.03f,0),R(-.33f,.15f,.15f,.01f),R(-.21f,.27f,.26f,.02f),R(-.03f,.32f,.31f,.03f),R(.15f,.28f,.27f,.02f),R(.27f,.17f,.17f,0),R(.33f,.04f,.04f,0)],TwoPrismViolet,Surface.Mint);
        var head=Seat("Hog head",SX*.29f+SZ*.03f,SX*.03f-SZ*.03f,t=>new Basis(SY,-.31f*Ease(t,.711f,.931f)*(1-Ease(t,.937f,.963f))+.41f*Crest((t-sneeze)/.23f)));
        TwoFlesh(f,head,"Hog face",[R(-.09f,.05f,.05f,.01f),R(-.05f,.17f,.17f,.01f),R(.05f,.19f,.18f,0),R(.15f,.13f,.12f,-.02f),R(.25f,.07f,.065f,-.03f),R(.33f,.043f,.04f,-.01f),R(.36f,.015f,.015f,0)],TwoToyCream,Surface.Mint);
        On(f.Ovoid("Hog bead",SX*.37f,SX,.06f,.055f,TwoNightDeep,Surface.Mint),head);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Hog bead",SX*.17f+SY*s*.115f+SZ*.07f,SY*s+SX*.5f,.05f,.047f,TwoNightDeep,Surface.Mint),head);TwoFlesh(f,head,"Hog face",[TwoRing(SX*.01f+SY*s*.13f+SZ*.11f,SY,SX,.03f,.02f,12),TwoRing(SX*.02f+SY*s*.17f+SZ*.19f,SY,SX,.07f,.025f,12),TwoRing(SX*.03f+SY*s*.19f+SZ*.26f,SY,SX,.05f,.02f,12),TwoRing(SX*.03f+SY*s*.2f+SZ*.3f,SY,SX,.01f,.008f,12)],TwoToyCream,Surface.Mint);
            foreach(int e in new[]{-1,1}){int n=e,g=s;var paw=Seat("Hog paw",SX*(.17f*e)+SY*s*.19f-SZ*.27f,SX*(.09f*e)+SY*s*.1f-SZ*.17f,t=>new Basis(SY,.71f*MathF.Sin(t*17+n*1.5f+g)*(1-Ball(t))));TwoFlesh(f,paw,"Hog face",[TwoRing(SZ*.05f,SX,SY,.05f,.05f,12),TwoRing(-SZ*.05f,SX,SY,.055f,.05f,12),TwoRing(SX*.03f-SZ*.11f,SX,SY,.085f,.055f,12),TwoRing(SX*.04f-SZ*.15f,SX,SY,.05f,.035f,12)],TwoToyCream,Surface.Mint);}}
        // Each friend has their own circle open in the lawn before a single needle arrives.
        for(int i=0;i<c.Marks.Length;i++){int m=c.Marks[i];var h=HcChest(c,m);var foot=HcFoot(c,m) with{Z=0};float lag=.031f*i;
            TwoGround(f,"two_ground_fae",0,foot,1.21f,1.21f,x,.671f+lag,2.571f+lag,Color.FromHsv(.77f+.17f*i,.6f,1),TwoPrismWhite,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.831f,1.231f)*(1-Ease(t,1.971f,2.371f))));
            Brief(f.Light("Needles set",h+face*.4f,1.71f,Color.FromHsv(.77f+.17f*i,.5f,1),Surface.Corona,.67f),1.031f+lag,.371f,.3f);}
        // The coat. Fifty-four needles. Fourteen fly to each friend, root down and point out, and the same ones fly back.
        const int coat=54;for(int k=0;k<coat;k++){
            int n=k;float v=(k+.5f)/coat;float az=k*2.39996f;float lift=1-1.27f*v;float flatR=MathF.Sqrt(Math.Max(0,1-lift*lift));
            var way=new Vector3(flatR*MathF.Cos(az)*1.0f-.13f,flatR*MathF.Sin(az),lift).Normalized();if(way.X>.71f)way=new Vector3(.55f,way.Y,Math.Max(.6f,way.Z)).Normalized();var root=new Vector3(way.X*.31f-.03f,way.Y*.27f,way.Z*.27f+.02f);
            int who=k%c.Marks.Length,slot=k/c.Marks.Length;bool goes=slot<14;int mk=c.Marks[who];var foot=HcFoot(c,mk) with{Z=0};float a=slot*.4488f+who*.2f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);bool tall=slot%2==0;
            var bed=foot+o*(tall?.87f:.69f)-SZ*.07f;var stand=(o*(tall?.47f:.71f)+SZ*(tall?.89f:.61f)).Normalized();float go=sneeze+.0021f*slot,land=1.05f+.031f*who+.004f*slot,back=2.031f+.013f*slot+.011f*who,there=back+.231f;
            var needle=f.Hub("Hog needle",default);needle.StartAt=.071f;SpUntil(needle,2.697f,0);
            needle.Animate=(p,t)=>{t+=.071f;var b=Lie(t);float big=Grow(t);var on=At(t)+b*root*big*Swell(t);var aim=(b*way).Normalized();float size=big*(.71f+.29f*(n%3)*.5f);
                if(goes){float u=Ease(t,go,land)*(1-Ease(t,back,there));if(u>0){float hop=t<1.5f?.31f:.83f;var to=(aim*(1-u)+stand*u+SZ*.03f).Normalized();float hum=Ease(t,land,land+.02f)*MathF.Exp(-Math.Max(0,t-land)*7)*.17f*MathF.Sin((t-land)*67);aim=(to+x*hum).Normalized();on=on.Lerp(bed,u)+SZ*(hop*Crest(u));size=Mathf.Lerp(size,tall?2.03f:1.51f,u);}}
                p.Node.Position=on;p.Node.Basis=TwoAlong(aim,MathF.Abs(aim.Z)>.97f?x:SZ);p.Node.Scale=Vector3.One*size;};
            TwoShard(f,needle,$"Hog needle {n}",-SX*.03f,SX*.41f,.041f,6,TwoPrismWhite,Surface.Mint,.27f,0);
        }
        // What it sneezed: grains of cut glass, thrown in front of the needles. They drop, bounce once and go out in the grass.
        for(int k=0;k<27;k++){int n=k;float a=k*2.39996f;float w=.7f+.6f*((k*7%27)/27f);var push=x*(MathF.Cos(a)*1.9f)+flat*(.7f+MathF.Sin(a)*.9f)+SZ*(.9f*MathF.Sin(a*1.7f));var grain=f.Hub("Hog grain",default);grain.StartAt=sneeze;SpUntil(grain,sneeze+.971f,0);Vector3 nose=default;
            grain.Animate=(p,t)=>{if(t<.02f)nose=At(sneeze)+Lie(sneeze)*(SX*.61f)*Grow(sneeze);float slow=(1-MathF.Exp(-t*3.1f))/3.1f;var at=nose+push*w*slow*2.1f-SZ*(1.7f*t*t);if(at.Z<.05f)at.Z=.05f+.13f*MathF.Abs(MathF.Sin(t*11+n))*(1-t);p.Node.Position=at;p.Node.Basis=new Basis(SZ,t*9+n)*new Basis(SX,t*7);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.031f)*(1-Ease(t,.671f,.951f)))*(.7f+.5f*(n%3));};
            TwoShard(f,grain,$"Hog grain {n}",-SZ*.035f,SZ*.045f,.029f,4,TwoPrismWhite,Surface.Mint,.5f,0);}
        TwoCoat(f,"two_hedgehog",p=>p.Name.StartsWith("Hog needle ")?0:p.Name=="Hog velvet"?1:p.Name=="Hog face"?2:p.Name=="Hog bead"?3:p.Name.StartsWith("Hog grain ")?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.571f,.931f)*(1-Ease(t,1.971f,2.371f)));s.SetShaderParameter("set_",Crest((t-1.05f)/.41f)+.35f*Ease(t,1.071f,1.271f)*(1-Ease(t,1.971f,2.071f)));int gap=p.Name.LastIndexOf(' ');if(int.TryParse(p.Name[(gap+1)..],out int no))s.SetShaderParameter("order",(float)no);});
        TwoStrip(f);
        return .887f;
    }

    // ── Scatterwing. A butterfly as wide as the party. One shake, and it turns out to have been made of small ones.
    float TwoDustwing(Casting c)
    {
        c.Beats(.691f,.891f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcChest(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var place=mid-flat*1.01f+SZ*1.13f;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.271f,TwoDustPeach);
        float Beat(float t)=>t<.931f?.17f+.71f*MathF.Sin((t-.31f)*7)*Ease(t,.471f,.571f):.31f*MathF.Sin((t-.93f)*47)*MathF.Exp(-(t-.93f)*5)+.27f+.93f*Ease(t,1.671f,2.071f);
        Vector3 At(float t)=>(body()+SZ*.6f).Lerp(place,Ease(t,.071f,.491f))+SZ*(.09f*MathF.Sin(t*7)+1.7f*Ease(t,2.011f,2.571f)*Ease(t,2.011f,2.571f));Basis Lie(float t)=>TwoAlong((SZ*.93f+face*-.13f).Normalized(),face)*new Basis(SZ,.05f*MathF.Sin(t*5));float Grow(float t)=>Math.Max(.03f,Ease(t,.071f,.511f)*(1-Ease(t,2.271f,2.571f)))*1.37f;
        Piece Seat(string name,Func<float,Basis>? turn=null){var h=f.Hub(name,default);h.StartAt=.071f;SpUntil(h,2.581f,0);h.Animate=(p,t)=>{t+=.071f;var b=Lie(t);p.Node.Position=At(t);p.Node.Basis=turn==null?b:b*turn(t);p.Node.Scale=Vector3.One*Grow(t);};return h;}
        var trunk=Seat("Dust body");Vector3[] R(float u,float w,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,w,14);TwoFlesh(f,trunk,"Dust fur",[R(-.61f,.02f),R(-.47f,.06f),R(-.27f,.075f),R(-.09f,.05f),R(.05f,.105f),R(.19f,.1f),R(.27f,.055f),R(.35f,.085f,.01f),R(.43f,.06f,.02f),R(.46f,.02f,.02f)],TwoToyCream,Surface.Mint);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Dust eye",SX*.37f+SY*s*.07f+SZ*.05f,SY*s+SZ,.06f,.05f,TwoNightDeep,Surface.Mint),trunk);TwoPart(f,trunk,"Dust vein",TwoSmooth(9,SX*.43f+SY*s*.03f+SZ*.03f,SX*.71f+SY*s*.17f+SZ*.07f,SX*.93f+SY*s*.41f+SZ*.05f,SX*.89f+SY*s*.51f),SZ,'F',.013f,TwoToyGold,Surface.Mint);On(f.Ovoid("Dust vein",SX*.89f+SY*s*.51f,SX,.05f,.05f,TwoToyGold,Surface.Mint),trunk);
            // Upper and lower wing. The skin is one piece with a raised border; the veins and eyes stand on it.
            for(int w=0;w<2;w++){bool top=w==0;float sg=s;var wing=Seat("Dust wing",t=>new Basis(SX,-sg*(Beat(t-.031f*(top?0:1))-.07f)));Vector3 P(float u,float v)=>SX*u+SY*(s*v);
                Vector3[] edge=top?[P(.13f,.07f),P(.47f,.31f),P(.83f,.67f),P(1.05f,1.03f),P(1.03f,1.23f),P(.83f,1.21f),P(.61f,1.11f),P(.41f,1.07f),P(.17f,.97f),P(.03f,.71f),P(-.01f,.37f)]:[P(.05f,.07f),P(.07f,.43f),P(.01f,.77f),P(-.17f,.91f),P(-.41f,.87f),P(-.53f,.71f),P(-.71f,.73f),P(-1.03f,.79f),P(-.91f,.57f),P(-.59f,.37f),P(-.31f,.13f)];
                TwoCut(f,wing,top?"Dust skin":"Dust low skin",edge,SZ*.017f,TwoDustPeach,Surface.Mint,.03f);var hub=top?P(.13f,.09f):P(.0f,.09f);for(int k=1;k<edge.Length-1;k++)TwoPart(f,wing,"Dust vein",TwoSmooth(4,hub+SZ*.02f,hub.Lerp(edge[k],.5f)+SZ*.035f+SX*.02f,edge[k]*.97f+SZ*.02f),SZ,'F',.013f,TwoNightDeep,Surface.Mint);
                TwoPart(f,wing,"Dust hem",edge.Append(edge[0]).Select(v=>v+SZ*.01f).ToArray(),SZ,'F',.027f,TwoNightDeep,Surface.Mint);
                foreach(var (u,v,r) in top?new[]{(.71f,.89f,.15f),(.37f,.75f,.1f)}:new[]{(-.29f,.59f,.17f)}){for(int j=0;j<3;j++){float g=r*(1-.31f*j);var o=P(u,v)+SZ*(.02f+.013f*j);TwoSolid(f,wing,$"Dust ring {j}",[TwoRing(o,SX,SY,g,g,18),TwoRing(o+SZ*.011f,SX,SY,g*.9f,g*.9f,18)],TwoToyTeal,Surface.Mint,true);}}}}
        // The shake lets them go. Seven small ones for each friend, off the wing, down, and round from the heel to the head.
        for(int i=0;i<c.Marks.Length;i++){int m=c.Marks[i];var foot=HcFoot(c,m) with{Z=0};var h=HcChest(c,m);float high=HcCrown(c,m).Z;
            for(int k=0;k<7;k++){int n=k,no=i;float at=.931f+.013f*k+.02f*i,land=1.13f+.017f*k,end=2.071f+.047f*k;float side=(k%2==0?1:-1);Vector3 from=default;var small=new Piece[2];
                Vector3 Path(float t){if(t<=at+.02f)from=At(at)+Lie(at)*(SX*(.1f+.13f*n)+SY*side*(.5f+.1f*n))*Grow(at);float u=Ease(t,at,land+.05f);float a=n*.8976f+t*4.7f;float z=.21f+(high-.1f)*Ease(t,land,end-.1f)*(.6f+.4f*n/7f);var orb=foot+(x*MathF.Cos(a)+flat*MathF.Sin(a))*(.71f-.09f*(n%3))+SZ*z;return from.Lerp(orb,u)+SZ*(.41f*Crest(u));}
                float Fit(float t)=>Math.Max(.03f,Ease(t,at,at+.071f)*(1-Ease(t,end-.191f,end-.013f)))*.91f;Basis Go(float t){var d=Path(t+.02f)-Path(t-.02f);if(d.LengthSquared()<1e-5f)d=x;return TwoAlong(d.Normalized(),(SZ+face*.5f).Normalized());}
                foreach(int s in new[]{-1,1}){int sg=s;var leaf=f.Hub("Dust small",default);leaf.StartAt=at;SpUntil(leaf,end,0);leaf.Animate=(p,t)=>{t+=at;p.Node.Position=Path(t);p.Node.Basis=Go(t)*new Basis(SX,-sg*(.41f+.71f*MathF.Sin(t*31+n)));p.Node.Scale=Vector3.One*Fit(t);};TwoCut(f,leaf,"Dust skin",[SY*s*.01f+SX*.05f,SX*.19f+SY*s*.19f,SX*.13f+SY*s*.31f,SX*.01f+SY*s*.23f,-SX*.13f+SY*s*.23f,-SX*.17f+SY*s*.11f,-SX*.05f+SY*s*.01f],SZ*.009f,Color.FromHsv(.03f+.05f*(n%4),.6f,1),Surface.Mint,.09f);TwoPart(f,leaf,"Dust hem",[SX*.05f,SX*.19f+SY*s*.19f,SX*.13f+SY*s*.31f],SZ,'F',.012f,TwoNightDeep,Surface.Mint);}}
            Brief(f.Light("Small wings",h+face*.4f,1.61f,TwoDustPeach,Surface.Corona,.65f),1.091f,.371f,.3f);}
        TwoCoat(f,"two_dustwing",p=>p.Name=="Dust skin"?0:p.Name=="Dust low skin"?1:p.Name is "Dust vein" or "Dust hem"?2:p.Name=="Dust fur"?3:p.Name.StartsWith("Dust ring")?4:p.Name=="Dust eye"?5:-1,(p,s,t)=>{s.SetShaderParameter("ring",p.Name.StartsWith("Dust ring ")?p.Name[^1]-'0':0);s.SetShaderParameter("wake",Ease(t,.571f,.931f)*(1-Ease(t,2.071f,2.471f)));s.SetShaderParameter("bare",p.Parent!.Name=="Dust small"?0f:Ease(t,.931f,1.531f));});
        TwoStrip(f);
        return .891f;
    }

    // ── Fira. Slipstream. The curse arrives and there is a box where the dragon was. The box has manners. It returns things.
    float TwoJackBox(Casting c)
    {
        c.Beats(.971f,1.371f,2.371f,3.371f);
        var f=DrillFloor(c,3.371f);int own=c.Who.Id;int m=c.Marks[0];if(!TwoStudy!.Foes.Contains(m))m=TwoStudy.Foes[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var spot=HcFoot(c,own) with{Z=0};var body=TwoBody(c);var aim=((HcFoot(c,m) with{Z=0})-spot).Normalized();var across=SZ.Cross(aim);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoToyGold);
        TwoGround(f,"two_ground_fae",1,spot,1.27f,1.27f,aim,.331f,3.271f,TwoToyRed,TwoToyCream,5,(s,t)=>s.SetShaderParameter("run",Ease(t,.831f,1.371f)*(1-Ease(t,2.271f,2.671f))));
        // The rude thing: a knot of three thorned curls, thrown from the foe's own hand.
        var hex=f.Hub("Jack curse",default);hex.StartAt=.171f;SpUntil(hex,1.071f,0);hex.Animate=(p,t)=>{t+=.171f;float u=Ease(t,.331f,.991f);p.Node.Position=(q+SZ*.31f-aim*.5f).Lerp(spot+SZ*1.51f,u*u*.4f+u*.6f).Lerp(spot+SZ*.71f,Ease(t,.931f,1.031f))+SZ*(.71f*Crest(u));p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,-t*11);p.Node.Scale=Vector3.One*1.21f*Math.Max(.03f,Ease(t,.171f,.351f)*(1-Ease(t,1.001f,1.063f)));};
        for(int k=0;k<3;k++){float a=k*2.0944f;Vector3 O(float b,float r)=>SY*(r*MathF.Cos(a+b))+SZ*(r*MathF.Sin(a+b));TwoFlesh(f,hex,"Jack curse",Enumerable.Range(0,7).Select(j=>{float v=j/6f;var o=O(v*2.3f,.07f+.35f*v);var n=O(v*2.3f,1);return TwoRing(o,n.Normalized(),SX,.085f*(1-v)+.006f,.085f*(1-v)+.006f,9);}).ToArray(),TwoCurse,Surface.Mint);TwoShard(f,hex,"Jack curse",O(1.1f,.23f),O(.9f,.43f),.035f,4,TwoCurse,Surface.Mint,.2f,0);}
        // The box. It rises folded flat, stands up, opens, swallows, shuts and winds itself.
        const float size=.53f;float Up(float t)=>Ease(t,.571f,.871f)-Ease(t,2.771f,3.151f);float Rattle(float t)=>Ease(t,1.041f,1.071f)*(1-Ease(t,1.371f,1.391f))*MathF.Sin(t*83)*.07f;float Lid(float t)=>2.03f*Ease(t,.791f,.911f)-1.97f*Ease(t,1.021f,1.071f)+2.27f*Ease(t,1.381f,1.421f)-2.27f*Ease(t,2.371f,2.531f);
        Vector3 Base(float t)=>spot-SZ*(1.31f*(1-Up(t)))+SZ*(.09f*Crest((t-1.071f)/.11f)*Ease(t,1.07f,1.08f));Basis Sit(float t)=>TwoAlong(aim,SZ)*new Basis(SX,Rattle(t))*new Basis(SY,Rattle(t+.03f)-.17f*Crest((t-1.4f)/.23f));
        Piece Seat(string name,Vector3 at,Func<float,Basis>? turn=null){var h=f.Hub(name,default);h.StartAt=.571f;SpUntil(h,3.161f,0);h.Animate=(p,t)=>{t+=.571f;var b=Sit(t);p.Node.Position=Base(t)+b*at;p.Node.Basis=turn==null?b:b*turn(t);};return h;}
        var box=Seat("Jack box",default);foreach(var (o,w) in new[]{(SX,0),(-SX,1),(SY,2),(-SY,3)}){var side=SZ.Cross(o);TwoBlock(f,box,"Jack panel",o*size+SZ*(size+.03f),SZ,o,size,size*.97f,.035f,w<2?TwoToyRed:TwoToyTeal,Surface.Mint,.03f);foreach(int s in new[]{-1,1}){TwoBlock(f,box,"Jack brass",o*(size+.02f)+side*s*size*.95f+SZ*(size+.03f),SZ,o,size*1.05f,.055f,.045f,TwoToyGold,Surface.Mint,.2f);TwoBlock(f,box,"Jack brass",o*(size+.02f)+SZ*(size+.03f+s*size*.96f),side,o,size,.055f,.045f,TwoToyGold,Surface.Mint,.2f);}
            // A laughing moon is set in the middle of every side.
            var mid=o*(size+.05f)+SZ*(size+.03f);TwoSolid(f,box,"Jack moon",[TwoRing(mid,side,SZ,.27f,.27f,24),TwoRing(mid+o*.035f,side,SZ,.23f,.23f,24)],TwoToyCream,Surface.Mint,true);}
        TwoBlock(f,box,"Jack brass",SZ*.05f,SX,SZ,size*1.1f,size*1.1f,.05f,TwoToyGold,Surface.Mint,.05f);
        var lid=Seat("Jack lid",-SX*size+SZ*(size*2+.07f),t=>new Basis(SY,-Lid(t)));TwoBlock(f,lid,"Jack panel",SX*size+SZ*.03f,SX,SZ,size*1.05f,size*1.05f,.037f,TwoToyRed,Surface.Mint,.05f);TwoSolid(f,lid,"Jack moon",[TwoRing(SX*size+SZ*.07f,SX,SY,.31f,.31f,24),TwoRing(SX*size+SZ*.11f,SX,SY,.27f,.27f,24)],TwoToyCream,Surface.Mint,true);
        var crank=Seat("Jack crank",-SY*(size+.07f)+SZ*size,t=>new Basis(SY,-21*Ease(t,1.071f,1.361f)));TwoPart(f,crank,"Jack brass",[default,-SY*.13f,-SY*.15f+SZ*.27f,-SY*.31f+SZ*.27f],SX,'F',.031f,TwoToyGold,Surface.Mint);On(f.Ovoid("Jack ball",-SY*.33f+SZ*.27f,SY,.13f,.13f,TwoToyTeal,Surface.Mint),crank);
        // Out he comes on the whole length of the lawn. The coil keeps its round wire however far it is drawn.
        Vector3 Head(float t){var low=Base(t)+SZ*.61f;var hit=q-aim*.47f+SZ*.13f;float u=Ease(t,1.391f,1.6f)*Ease(t,1.391f,1.6f);var a=low.Lerp(hit,u)+SZ*(.91f*Crest(u));float r=Ease(t,1.771f,2.371f);float bob=MathF.Exp(-(t-1.6f)*4.1f)*MathF.Sin((t-1.6f)*37)*Ease(t,1.6f,1.63f);return a.Lerp(low,r)+SZ*(.71f*Crest(r))-aim*(.31f*bob);}
        const int coils=57;for(int k=0;k<coils;k++){int n=k;var wire=f.Hub("Jack coil",default);wire.StartAt=1.371f;SpUntil(wire,2.451f,0);Vector3 W0(float v,float t){var a=Base(t)+SZ*.31f;var b=Head(t);var bow=(a+b)*.5f+SZ*(.31f*a.DistanceTo(b)*.5f);var d=(b-a);float l=Math.Max(.2f,d.Length());d=d.Normalized();var s=d.Cross(SZ);if(s.LengthSquared()<.02f)s=x;s=s.Normalized();var z=s.Cross(d);var o=a*((1-v)*(1-v))+bow*(2*v*(1-v))+b*(v*v);float g=v*Mathf.Tau*9.5f;return o+(s*MathF.Cos(g)+z*MathF.Sin(g))*(.27f-.09f*v);}
            wire.Animate=(p,t)=>{t+=1.371f;var a=W0(n/(float)coils,t);var b=W0((n+1f)/coils,t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong((b-a).LengthSquared()<1e-6f?x:b-a,SZ);p.Node.Scale=new Vector3(Math.Max(.02f,a.DistanceTo(b)*1.13f),1,1);};TwoSolid(f,wire,"Jack wire",[TwoRing(-SX*.5f,SY,SZ,.029f,.029f,8),TwoRing(SX*.5f,SY,SZ,.029f,.029f,8)],TwoToyGold,Surface.Mint,true);}
        var head=f.Hub("Jack head",default);head.StartAt=1.371f;SpUntil(head,2.451f,0);head.Animate=(p,t)=>{t+=1.371f;p.Node.Position=Head(t);p.Node.Basis=TwoAlong(aim,SZ)*new Basis(SY,-.7f*(1-Ease(t,1.391f,1.531f))+.4f*Ease(t,1.771f,2.1f))*new Basis(SX,.17f*MathF.Sin(t*19));p.Node.Scale=Vector3.One*1.27f*Math.Max(.03f,Ease(t,1.371f,1.431f)*(1-Ease(t,2.371f,2.443f)));};
        Vector3[] J(float u,float w,float h,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,18);TwoFlesh(f,head,"Jack face",[J(-.25f,.05f,.05f),J(-.19f,.19f,.2f),J(0,.25f,.27f),J(.15f,.22f,.23f),J(.27f,.12f,.13f,-.02f),J(.31f,.03f,.03f,-.02f)],TwoToyCream,Surface.Mint);On(f.Ovoid("Jack ball",SX*.35f,SX,.13f,.13f,TwoToyRed,Surface.Mint),head);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Jack eye",SX*.19f+SY*s*.105f+SZ*.09f,SX+SY*s*.4f,.11f,.13f,TwoNightDeep,Surface.Mint),head);TwoPlate(f,head,"Jack red",TwoSmooth(4,SX*.19f+SY*s*.05f+SZ*.2f,SX*.18f+SY*s*.12f+SZ*.25f,SX*.11f+SY*s*.19f+SZ*.2f),[.013f,.021f,.023f,.02f,.008f],SX,.021f,TwoToyRed,Surface.Mint);}TwoPart(f,head,"Jack red",TwoSmooth(8,SX*.15f-SY*.2f-SZ*.05f,SX*.25f-SY*.1f-SZ*.15f,SX*.27f-SZ*.17f,SX*.25f+SY*.1f-SZ*.15f,SX*.15f+SY*.2f-SZ*.05f),SX,'F',.031f,TwoToyRed,Surface.Mint);
        // Three horns of a fool's cap with a bell on each, and a ruff of twelve starched points.
        for(int k=0;k<3;k++){float a=(k-1)*1.31f;var o=(SZ*MathF.Cos(a)+SY*MathF.Sin(a)-SX*.31f).Normalized();var end=o*.71f-SZ*(k==1?.0f:.21f)-SX*(k==1?.31f:.05f);TwoFlesh(f,head,k==1?"Jack red":"Jack teal",[TwoRing(o*.15f-SX*.03f,SX,o.Cross(SX).Normalized(),.19f,.17f,12),TwoRing(o*.35f-SX*.05f,SX,o.Cross(SX).Normalized(),.13f,.11f,12),TwoRing(o*.55f-SX*.09f,SX,o.Cross(SX).Normalized(),.075f,.065f,12),TwoRing(end,SX,o.Cross(SX).Normalized(),.02f,.02f,12)],TwoToyRed,Surface.Mint);On(f.Ovoid("Jack bell",end,o,.13f,.13f,TwoToyGold,Surface.Mint),head);}
        for(int k=0;k<12;k++){float a=k*.5236f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,head,k%2==0?"Jack red":"Jack teal",-SX*.17f+o*.15f,-SX*.25f+o*.43f,.071f,4,TwoToyRed,Surface.Mint,.3f,0);}
        // He hands the foe its own knot, tied to nothing, and it goes off in its face.
        FuryReaction(c,m,1.6f,.091f);HcBurst(c,HcWorld(m),1.6f,4.0f,17);Quake(c,1.071f,.021f,.09f);Quake(c,1.391f,.037f,.09f);Quake(c,1.6f,.071f,.16f);Slivers(f,q,aim,2.13f,18,TwoToyGold,1.605f,.16f);Brief(f.Light("Jack strikes",q+face*.6f,3.01f,TwoToyGold,Surface.Starburst,.87f),1.571f,.231f,.3f);
        for(int k=0;k<15;k++){int n=k;float a=k*.4189f;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);float end=2.171f+.031f*(k%5);var bit=f.Hub("Jack paper",default);bit.StartAt=1.6f;SpUntil(bit,end,0);bit.Animate=(p,t)=>{float v=1-MathF.Exp(-t*5);p.Node.Position=q+aim*.1f+o*(.23f+.91f*v)+flat*(.4f*v)-SZ*(.71f*t*t);if(p.Node.Position.Z<.05f)p.Node.Position=p.Node.Position with{Z=.05f};p.Node.Basis=TwoAlong(o,face)*new Basis(SX,t*9+n)*new Basis(SY,t*7);p.Node.Scale=Vector3.One*Math.Max(.03f,1-Ease(t,end-1.6f-.211f,end-1.6f-.013f));};TwoBlock(f,bit,n%3==0?"Jack red":n%3==1?"Jack teal":"Jack bell",default,SX,SZ,.071f,.041f,.007f,TwoToyRed,Surface.Mint,.2f);}
        if(TwoStudy.Awake){Brief(f.Light("Boon lengthened",HcChest(c,own)+face*.4f,1.91f,TwoToyGold,Surface.Corona,.67f),1.911f,.371f,.3f);}
        TwoCoat(f,"two_jackbox",p=>p.Name=="Jack panel"?0:p.Name is "Jack brass" or "Jack wire" or "Jack bell"?1:p.Name=="Jack moon"?2:p.Name=="Jack face"?3:p.Name is "Jack red" or "Jack ball"?4:p.Name=="Jack teal"?5:p.Name=="Jack curse"?6:p.Name=="Jack eye"?7:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.831f,1.371f)*(1-Ease(t,2.271f,2.771f)));s.SetShaderParameter("fed",Ease(t,1.041f,1.111f)*(1-Ease(t,1.391f,1.6f)));});
        TwoStrip(f);
        return 1.371f;
    }
}
