using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Farstrider, the signatures: noon on a sundial, a music box with a hunt in it, a rose that knows the way,
// a huntress who only stands up for moonlight, and a painted screen with a door that is not painted.
public partial class Valley
{
    static readonly Color TwoNoonGold=new("ffce52"),TwoDialStone=new("8b6f9c"),TwoWardSteel=new("9fb4d8"),TwoBoxTeal=new("1c7f93"),TwoBoxSilver=new("dfe9f5"),TwoRoseJade=new("37c98f"),TwoRoseCream=new("eafff0"),TwoNeedleRed=new("ff5a4e"),TwoHuntSilver=new("dfe6ff"),TwoHuntHair=new("8ea6ff"),TwoLacquer=new("3d1430"),TwoScreenGold=new("e8b65a"),TwoInkViolet=new("5b2fa8");

    // ── Dathen. Piercing Flight. A sundial opens round the foe and the hours begin to run. At noon a shadow has no length, and nothing has a back to hide behind.
    float TwoNoonArrows(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m) with{Z=0};var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoNoonGold);
        float Hour(float t)=>Ease(t,.431f,1.411f);var back=flat.Cross(SZ);
        TwoGround(f,"two_ground_trail",3,foot,1.91f,1.91f,x,.131f,3.331f,TwoDialStone,TwoNoonGold,0,(s,t)=>s.SetShaderParameter("run",Hour(t)*(1-.0f)));
        // Twelve hour stones. Each comes up a hand's breadth when its hour is reached, and all go down together.
        for(int k=0;k<12;k++){int n=k;float a=k*Mathf.Tau/12;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);float at=.391f+.079f*k;var stone=f.Hub("Dial stone",default);stone.StartAt=at;SpUntil(stone,2.971f,0);stone.Animate=(p,t)=>{t+=at;float up=Ease(t,at,at+.151f)-Ease(t,2.571f+.019f*n,2.871f);p.Node.Position=foot+o*1.67f-SZ*(.67f*(1-up));p.Node.Basis=TwoAlong(o,SZ);p.Node.Scale=TwoKeep(Vector3.One);};
            TwoSolid(f,stone,"Dial stone",[TwoRing(-SZ*.1f,SX,SY,.13f,.17f,4,.785f),TwoRing(SZ*(n%3==0?.37f:.21f),SX,SY,.1f,.14f,4,.785f),TwoRing(SZ*(n%3==0?.45f:.27f),SX,SY,.03f,.05f,4,.785f)],TwoDialStone,Surface.Mint);}
        // The sun of this dial is a wheel of twelve arrows with their feathers in the middle. It climbs from the edge of the stone to straight overhead.
        Vector3 Wheel(float t){float a=Mathf.Lerp(2.61f,1.571f,Hour(t));return foot+SZ*.13f+x*(2.93f*MathF.Cos(a))+SZ*(2.93f*MathF.Sin(a))-flat*.31f;}
        float Bundle(float t)=>Ease(t,1.391f,1.511f);
        for(int k=0;k<12;k++){int n=k;float a=k*Mathf.Tau/12;float late=k<4?0:.017f*(k-3);float hit=1.6f+late;var arrow=f.Hub("Dial arrow",default);arrow.StartAt=.411f;SpUntil(arrow,k<4?hit+.171f:2.491f+.023f*k,0);
            arrow.Animate=(p,t)=>{t+=.411f;float spin=a+t*1.7f;var o=x*MathF.Cos(spin)+SZ*MathF.Sin(spin);float b=Bundle(t);float fall=Math.Clamp((t-1.511f)/(hit-1.511f),0,1);var c0=Wheel(t);var ring=x*MathF.Cos(a)+flat*MathF.Sin(a);var way=(o*(1-b)-SZ*b+SX*.001f).Normalized();var on=c0+o*(.21f*(1-b))+ring*((n<4?.09f:.23f)*b)+SZ*(.43f*b);
                var goal=foot+ring*(n<4?.09f:.71f)+SZ*(n<4?-.31f:1.17f);p.Node.Position=on.Lerp(goal,fall*fall)-SZ*(n<4?6.9f*Math.Max(0,t-hit):1.9f*Ease(t,2.111f+.023f*n,2.471f+.023f*n));p.Node.Basis=TwoAlong(way,MathF.Abs(way.Z)>.95f?x:SZ)*new Basis(SX,Math.Min(t,hit)*7*b);p.Node.Scale=TwoKeep(Vector3.One*Ease(t,.411f+.013f*n,.571f+.013f*n)*1.13f);};
            TwoPart(f,arrow,"Dial shaft",[-SX*.05f,SX*.41f,SX*.87f],SY,'F',.027f,TwoNoonGold,Surface.Mint);TwoShard(f,arrow,"Dial point",SX*.79f,SX*1.31f,.093f,4,TwoNoonGold,Surface.Mint,.31f,0);
            foreach(int s in new[]{-1,1}){TwoPlate(f,arrow,"Dial barb",TwoSmooth(3,SX*.87f+SY*s*.05f,SX*.76f+SY*s*.15f,SX*.63f+SY*s*.19f),[.03f,.045f,.03f,.004f],SZ,.021f,TwoNoonGold,Surface.Mint);for(int j=0;j<2;j++){var o=(j==0?SY:SZ)*s;TwoPlate(f,arrow,"Dial vane",TwoSmooth(3,SX*.27f+o*.03f,SX*.13f+o*.11f,-SX*.07f+o*.13f),[.007f,.05f,.055f,.01f],o.Cross(SX),.011f,TwoNoonGold,Surface.Mint);}}}
        var hub=f.Hub("Dial heart",default);hub.StartAt=.351f;SpUntil(hub,1.541f,0);hub.Animate=(p,t)=>{t+=.351f;p.Node.Position=Wheel(t)+SZ*(.43f*Bundle(t));p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,-t*2.3f);p.Node.Scale=TwoKeep(Vector3.One*Math.Max(.03f,Ease(t,.351f,.531f)*(1-Ease(t,1.451f,1.531f))));};
        TwoSolid(f,hub,"Dial heart",[TwoRing(-SX*.09f,SY,SZ,.11f,.11f,24),TwoRing(-SX*.03f,SY,SZ,.29f,.29f,24),TwoRing(SX*.05f,SY,SZ,.27f,.27f,24),TwoRing(SX*.11f,SY,SZ,.13f,.13f,24),TwoRing(SX*.13f,SY,SZ,.01f,.01f,24)],TwoNoonGold,Surface.Mint,true);
        // The foe keeps its plates. They ring as the arrows go by between them, and not one of them is any use.
        for(int k=0;k<3;k++){int n=k;var plate=f.Hub("Dial ward",default);plate.StartAt=.871f;SpUntil(plate,2.671f,0);plate.Animate=(p,t)=>{t+=.871f;float a=n*2.0944f+t*.83f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);float ring=MathF.Exp(-Math.Max(0,t-1.6f)*4)*(t>1.6f?.13f:0);p.Node.Position=q+o*.77f+SZ*(-.07f+.04f*MathF.Sin(t*3+n)-1.51f*Ease(t,2.311f,2.651f)*0);p.Node.Basis=TwoAlong(o,SZ)*new Basis(SX,ring*MathF.Sin(t*83+n));p.Node.Scale=TwoKeep(Vector3.One*Math.Max(.03f,Ease(t,.871f+.041f*n,1.071f+.041f*n)));};
            TwoCut(f,plate,"Dial ward",[SY*.0f+SZ*.45f,SY*.27f+SZ*.33f,SY*.25f-SZ*.13f,-SZ*.43f,-SY*.25f-SZ*.13f,-SY*.27f+SZ*.33f],SX*.031f,TwoWardSteel,Surface.Mint,.13f);TwoPart(f,plate,"Dial ward",[SX*.04f+SZ*.37f,SX*.07f,SX*.04f-SZ*.33f],SY,'F',.021f,TwoWardSteel,Surface.Mint);}
        FuryReaction(c,m,1.6f,.107f);HcBurst(c,HcWorld(m),1.6f,4.7f,21);Quake(c,1.6f,.093f,.17f);Slivers(f,q,SZ,2.61f,23,TwoNoonGold,1.605f,.17f);Brief(f.Light("Noon",q+face*.6f,3.71f,TwoNoonGold,Surface.Starburst,.89f),1.571f,.251f,.31f);
        var column=f.Hub("Dial noon",default);for(int k=0;k<5;k++){float a=k*1.2566f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);var bar=TwoPlate(f,column,"Dial noon",TwoSmooth(4,foot+o*.17f+SZ*.05f,foot+o*.21f+SZ*1.3f,foot+o*.13f+SZ*2.7f),[.01f,.05f,.055f,.03f,.003f],o.Cross(SZ),.021f,TwoNoonGold,Surface.Mint);Brief(bar,1.591f+.011f*k,.351f,.2f);}
        TwoCoat(f,"two_noon",p=>p.Name=="Dial stone"?0:p.Name is "Dial shaft"?1:p.Name is "Dial point" or "Dial barb"?2:p.Name=="Dial vane"?3:p.Name=="Dial heart"?4:p.Name=="Dial ward"?5:p.Name=="Dial noon"?6:-1,(p,s,t)=>{s.SetShaderParameter("hour",Hour(t));s.SetShaderParameter("gone",p.Name=="Dial ward"?Ease(t,2.311f,2.661f):0f);s.SetShaderParameter("wake",Ease(t,.971f,1.571f)*(1-Ease(t,2.071f,2.671f)));});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Caelis. Hunter's Call. A music box with a small hunt on it. The hounds run their circle until the tune reaches the part they know.
    float TwoHuntBox(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;bool one=!TwoStudy!.Off;int fierce=one?c.Marks[^1]:int.MinValue;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoBoxTeal);var seat=mid-flat*2.17f+x*.93f;seat.Z=0;const float big=1.47f;
        TwoGround(f,"two_ground_trail",6,seat,1.61f,1.27f,x,.131f,3.351f,TwoBoxTeal,TwoBoxSilver,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.571f)*(1-Ease(t,2.471f,2.871f))));
        float Up(float t)=>Ease(t,.331f,.711f)-Ease(t,2.791f,3.231f);float Lid(float t)=>Ease(t,.711f,1.011f)-Ease(t,2.591f,2.831f);var ahead=(flat*.93f+x*.21f).Normalized();float Turn(float t)=>4.7f*Ease(t,.831f,1.6f)*(1+.0f)+2.1f*Ease(t,2.271f,2.791f);
        var rig=new TwoRig(f,.331f,3.237f,t=>TwoPose(seat-SZ*(1.91f*(1-Up(t))),TwoAlong(ahead,SZ),big));var box=rig.Add("Tune box");
        TwoSolid(f,box.Hub,"Tune box",[TwoRing(-SZ*.05f,SX,SY,.47f,.63f,8,.393f),TwoRing(SZ*.05f,SX,SY,.53f,.71f,8,.393f),TwoRing(SZ*.11f,SX,SY,.45f,.61f,8,.393f),TwoRing(SZ*.43f,SX,SY,.45f,.61f,8,.393f),TwoRing(SZ*.51f,SX,SY,.52f,.69f,8,.393f),TwoRing(SZ*.55f,SX,SY,.47f,.63f,8,.393f)],TwoBoxTeal,Surface.Mint);
        for(int k=0;k<8;k++){float a=k*MathF.PI/4+.393f;var o=SX*(.47f*MathF.Cos(a))+SY*(.63f*MathF.Sin(a));TwoPart(f,box.Hub,"Tune silver",TwoSmooth(4,o*1.07f-SZ*.09f,o*1.01f+SZ*.13f,o*1.03f+SZ*.37f,o*1.13f+SZ*.53f),SZ.Cross(o).Normalized(),'F',.035f,TwoBoxSilver,Surface.Mint);}
        var lid=rig.Add("Tune lid",box,-SX*.47f+SZ*.55f,t=>new Basis(SY,-1.83f*Lid(t)));TwoSolid(f,lid.Hub,"Tune box",[TwoRing(SX*.47f+SZ*.01f,SX,SY,.5f,.66f,8,.393f),TwoRing(SX*.47f+SZ*.09f,SX,SY,.45f,.6f,8,.393f),TwoRing(SX*.47f+SZ*.15f,SX,SY,.25f,.35f,8,.393f),TwoRing(SX*.47f+SZ*.17f,SX,SY,.03f,.05f,8,.393f)],TwoBoxTeal,Surface.Mint);TwoSolid(f,lid.Hub,"Tune sky",[TwoRing(SX*.47f-SZ*.005f,SX,SY,.43f,.58f,8,.393f),TwoRing(SX*.47f-SZ*.03f,SX,SY,.41f,.56f,8,.393f),TwoRing(SX*.47f-SZ*.031f,SX,SY,.02f,.02f,8,.393f)],TwoBoxTeal,Surface.Mint);
        // Inside: a barrel set with pins, a comb of eleven teeth that each jump once, and a round of silver grass for the hounds.
        var barrel=rig.Add("Tune barrel",box,SX*.31f+SZ*.57f,t=>new Basis(SY,Turn(t)*2.3f));TwoSolid(f,barrel.Hub,"Tune silver",[TwoRing(-SY*.41f,SX,SZ,.02f,.02f,16),TwoRing(-SY*.4f,SX,SZ,.105f,.105f,16),TwoRing(SY*.4f,SX,SZ,.105f,.105f,16),TwoRing(SY*.41f,SX,SZ,.02f,.02f,16)],TwoBoxSilver,Surface.Mint,true);
        for(int k=0;k<22;k++){float a=k*2.4f,y=-.36f+.0343f*k;var o=SX*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,barrel.Hub,"Tune pin",SY*y+o*.1f,SY*y+o*.145f,.013f,5,TwoNoonGold,Surface.Mint,.7f,0);}
        var green=rig.Add("Tune green",box,-SX*.07f+SZ*.57f,t=>new Basis(SZ,Turn(t)));TwoSolid(f,green.Hub,"Tune silver",[TwoRing(default,SX,SY,.33f,.33f,28),TwoRing(SZ*.05f,SX,SY,.33f,.33f,28),TwoRing(SZ*.07f,SX,SY,.27f,.27f,28),TwoRing(SZ*.071f,SX,SY,.02f,.02f,28)],TwoBoxSilver,Surface.Mint,true);for(int k=0;k<17;k++){float a=k*.7f,r=.09f+.013f*k;var o=SX.Rotated(SZ,a);TwoPlate(f,green.Hub,"Tune grass",TwoSmooth(3,o*r+SZ*.07f,o*(r+.02f)+SZ*.15f,o*(r+.06f)+SZ*.21f),[.013f,.013f,.009f,.003f],o,.007f,TwoRoseJade,Surface.Mint);}
        // Each hound belongs to one friend. The one for the friend already raised is gold and has its teeth out.
        for(int i=0;i<c.Marks.Length;i++){int m=c.Marks[i],w=i;bool gold=m==fierce;var h=HcChest(c,m);var by=HcFoot(c,m)+flat*.83f+x*(m==c.Who.Id?-.41f:.47f);by.Z=0;string coat=gold?"Hound gold":"Hound silver";Color hue=gold?TwoNoonGold:TwoBoxSilver;float off=1.231f+.029f*i,land=1.6f+.013f*i,home=2.351f+.037f*i;
            Vector3 Ride(float t){var p=green.Pose(t);float a=w*2.0944f;return p*(SX.Rotated(SZ,a)*.31f+SZ*.29f);}
            Vector3 At(float t){float u=Ease(t,off,land),v=Ease(t,home,home+.371f);var stand=by+SZ*.61f;return Ride(t).Lerp(stand,u*(1-v))+SZ*(.71f*Crest(u)+.61f*Crest(v));}
            Basis Lie(float t){float a=w*2.0944f;var run=(green.Pose(t).Basis.Orthonormalized()*SY.Rotated(SZ,a));var d=run;if(t>off)d=TwoHeading(At,Math.Min(t,home+.36f),x,.7f);if(t>land&&t<home)d=(x*.89f-flat*.31f).Normalized();return TwoAlong(d,SZ);}
            float Free(float t)=>Ease(t,off,land)*(1-Ease(t,home,home+.371f));float Point(float t)=>Ease(t,land,land+.071f)*(1-Ease(t,home-.05f,home+.05f));
            var hound=new TwoRig(f,.711f,2.831f,t=>TwoPose(At(t),Lie(t),Ease(t,.711f,.851f)*(.71f+.65f*Free(t))*(1-.9f*Ease(t,2.751f,2.831f))));Vector3[] R(float u,float a,float b,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,a,b,14);
            var trunk=hound.Add("Hound trunk",null,default,t=>new Basis(SY,.11f*MathF.Sin(t*23)*(1-Point(t))));TwoFlesh(f,trunk.Hub,coat,[R(-.43f,.05f,.07f,.03f),R(-.33f,.11f,.13f,.02f),R(-.11f,.085f,.1f,.03f),R(.13f,.12f,.17f),R(.29f,.11f,.15f,.03f),R(.37f,.06f,.08f,.08f)],hue,Surface.Mint);
            var skull=hound.Add("Hound head",trunk,SX*.35f+SZ*.13f,t=>new Basis(SY,.11f-.31f*Point(t)-.41f*Crest((t-land)/.21f)));TwoFlesh(f,skull.Hub,coat,[TwoRing(-SX*.07f-SZ*.07f,SX,SY,.075f,.06f,12),TwoRing(SX*.01f+SZ*.09f,SX,SY,.06f,.05f,12)],hue,Surface.Mint);TwoFlesh(f,skull.Hub,coat,[R(-.05f,.05f,.055f,.15f),R(.05f,.075f,.075f,.15f),R(.15f,.05f,.05f,.13f),R(.31f,.035f,.035f,.11f),R(.35f,.015f,.015f,.11f)],hue,Surface.Mint);
            foreach(int s in new[]{-1,1}){int sd=s;var ear=hound.Add("Hound ear",skull,SX*.01f+SY*s*.06f+SZ*.19f,t=>new Basis(SX,sd*(.2f+.9f*MathF.Abs(MathF.Sin(t*11.5f))*(1-Point(t)))));TwoPlate(f,ear.Hub,coat,TwoSmooth(3,default,SY*s*.05f-SZ*.09f-SX*.03f,SY*s*.03f-SZ*.19f-SX*.03f),[.03f,.055f,.05f,.01f],SY,.017f,hue,Surface.Mint);On(f.Ovoid("Hound eye",SX*.11f+SY*s*.05f+SZ*.17f,SX+SY*s,.045f,.037f,gold?TwoNeedleRed:TwoBoxTeal,Surface.Mint),skull.Hub);if(gold)TwoShard(f,skull.Hub,"Hound tooth",SX*.27f+SY*s*.02f+SZ*.09f,SX*.28f+SY*s*.02f-SZ*.01f,.013f,4,TwoBoxSilver,Surface.Mint,.1f,0);
                foreach(int e in new[]{1,-1}){int en=e;float ph=(e>0?0:2.3f)+(s>0?0:.5f);bool lift=e>0&&s<0;var leg=hound.Add("Hound leg",trunk,SX*(e>0?.21f:-.31f)+SY*s*.075f-SZ*.05f,t=>new Basis(SY,.87f*MathF.Sin(t*23+ph)*(1-Point(t))+(lift?-1.1f*Point(t):0)));TwoPart(f,leg.Hub,coat,TwoSmooth(5,SZ*.05f,SX*(e>0?-.02f:-.06f)-SZ*.15f,SX*(e>0?.0f:.03f)-SZ*.31f,SX*.03f-SZ*.41f),SY,'F',.035f,hue,Surface.Mint);
                    if(lift){}}}
            var tail=hound.Add("Hound tail",trunk,-SX*.41f+SZ*.07f,t=>new Basis(SY,.31f+.4f*(1-Point(t))*MathF.Sin(t*17)));TwoPart(f,tail.Hub,coat,TwoSmooth(5,default,-SX*.19f+SZ*.05f,-SX*.37f+SZ*.19f),SY,'F',.023f,hue,Surface.Mint);
            Brief(f.Light("Hound calls",by+SZ*.9f+face*.3f,1.71f,hue,Surface.Corona,.67f),1.571f+.013f*i,.351f,.3f);HcBurst(c,HcWorld(m),1.6f,1.7f,7);
            // The call can be seen: three hoops of silver leave its mouth and go up round the friend.
            for(int k=0;k<3;k++){int n=k;float at=1.591f+.083f*k+.013f*i;var hoop=f.Hub("Hound call",default);hoop.StartAt=at;SpUntil(hoop,at+.571f,0);hoop.Animate=(p,t)=>{float u=t/.571f;p.Node.Position=h+SZ*(-.51f+1.31f*u);p.Node.Basis=new Basis(x,.17f*MathF.Sin(n*2f+t*7));p.Node.Scale=TwoKeep(Vector3.One*(.47f+.31f*Crest(u))*Ease(t,0,.09f));};TwoPart(f,hoop,"Hound call",Enumerable.Range(0,49).Select(j=>SX.Rotated(SZ,j*Mathf.Tau/48)*(1+.05f*MathF.Sin(j*Mathf.Tau/48*7))+SZ*(.05f*MathF.Sin(j*Mathf.Tau/48*5))).ToArray(),SZ,'F',.047f,hue,Surface.Mint);}
        }
        Quake(c,1.6f,.019f,.09f);
        TwoCoat(f,"two_huntbox",p=>p.Name=="Tune box"?0:p.Name=="Tune silver"?1:p.Name=="Tune sky"?2:p.Name is "Tune pin"?3:p.Name=="Tune grass"?4:p.Name=="Hound silver"?5:p.Name=="Hound gold"?6:p.Name=="Hound call"?7:p.Name=="Hound eye"?8:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.971f,1.6f)*(1-Ease(t,2.471f,2.871f)));s.SetShaderParameter("call",Crest((t-1.571f)/.51f));if(p.Name=="Hound call"){s.SetShaderParameter("gone",Ease(t-p.Parent!.StartAt,.251f,.561f));}});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Talior. Trail Guide. A rose whose petals are the points of a compass. When its needle has found the way it gives the petals away.
    float TwoWindRose(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcChest(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;bool late=!TwoStudy!.Off;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoRoseJade);var hang=mid+SZ*2.61f-flat*.91f;
        Vector3 At(float t){float u=Ease(t,.111f,.611f);return (body()+SZ*.31f).Lerp(hang,u)+SZ*(.31f*Crest(u)+.03f*MathF.Sin(t*3));}
        // It leans back so that its whole face is seen, and settles as a compass does.
        var dial=TwoAlong((flat*.61f+SZ*.79f).Normalized(),-flat*.79f+SZ*.61f);float Sway(float t)=>.31f*MathF.Sin(t*5.3f)*MathF.Exp(-Math.Max(0,t-.6f)*1.7f);
        var rig=new TwoRig(f,.111f,3.171f,t=>TwoPose(At(t),dial*new Basis(SY,Sway(t))*new Basis(SZ,.7f*Sway(t+.4f)),1.37f*Ease(t,.111f,.471f)));
        // Four rings of petals. North, south, east and west are long, the winds between them shorter. The heart is still a rosebud.
        int leaf=0;for(int ring=0;ring<3;ring++){int many=ring==0?8:ring==1?8:5;for(int k=0;k<many;k++){int n=leaf++,rg=ring;float a=k*Mathf.Tau/many+(ring==1?MathF.PI/8:ring==2?.3f:0);bool main=ring==0&&k%2==0;float len=ring==0?(main?1.13f:.77f):ring==1?.47f:.27f;int who=n%c.Marks.Length;bool gives=ring==0;var h=HcChest(c,c.Marks[who]);float go=1.451f+.007f*k,there=1.6f+.021f*who+.007f*k;
            var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);
            Transform3D Seat(float t){float open=Ease(t,.531f+.05f*(2-rg),.931f+.07f*(2-rg));var lean=(o*MathF.Sin(.21f+1.29f*open)+SX*MathF.Cos(.21f+1.29f*open)).Normalized();return rig.Root(t)*new Transform3D(TwoAlong(lean,SX+o*.01f),o*(.09f-.02f*rg)+SX*(.05f*rg));}
            var petal=f.Hub("Rose petal",default);petal.StartAt=.111f;SpUntil(petal,3.171f,0);petal.Animate=(p,t)=>{t+=.111f;var at=Seat(t);if(!gives||t<go){float fold=1-.71f*Ease(t,2.671f,3.111f);p.Node.Transform=at;p.Node.Scale=TwoKeep(Vector3.One*(at.Basis.Scale.X*fold));return;}
                // Given petals circle their friend low down and fast, like a wheel under the feet, then blow away forward along the path.
                float u=Ease(t,go,there);float an=k*2.4f+(t-go)*9.7f*(1-.45f*Ease(t,1.871f,2.471f));var w=x*MathF.Cos(an)+flat*MathF.Sin(an);var orbit=h+w*(.79f)-SZ*(.67f-.13f*MathF.Sin(an*2+n));var way=(-x*MathF.Sin(an)+flat*MathF.Cos(an));float off=Ease(t,2.531f+.021f*k,3.071f);var trail=orbit+x*(2.9f*off*off)+SZ*(.71f*off);
                p.Node.Position=at.Origin.Lerp(trail,u)+SZ*(.43f*Crest(u));p.Node.Basis=TwoAlong((way*(1-off)+x*off+SZ*.05f).Normalized(),SZ+w*.71f);p.Node.Scale=TwoKeep(Vector3.One*(1.37f*(1-.31f*u)));};
            TwoPlate(f,petal,main?"Rose point":rg==2?"Rose bud":"Rose petal",TwoSmooth(7,default,SX*(len*.35f)+SY*.02f,SX*(len*.7f)-SY*.03f,SX*len),main?[.03f,.11f,.17f,.19f,.17f,.12f,.055f,.004f]:[.03f,.1f,.15f,.17f,.155f,.12f,.07f,.01f],SZ,.021f,main?TwoRoseJade:TwoRoseCream,Surface.Mint);
            if(ring==0)TwoPart(f,petal,"Rose rib",TwoSmooth(5,SZ*.02f,SX*(len*.5f)+SZ*.03f,SX*(len*.97f)+SZ*.01f),SY,'F',main?.021f:.013f,TwoNoonGold,Surface.Mint);}}
        var bezel=rig.Add("Rose bezel",null,SX*.13f);TwoPart(f,bezel.Hub,"Rose rib",Enumerable.Range(0,33).Select(j=>{float a=j*Mathf.Tau/32;return SY*(.37f*MathF.Cos(a))+SZ*(.37f*MathF.Sin(a));}).ToArray(),SX,'F',.027f,TwoNoonGold,Surface.Mint);for(int k=0;k<16;k++){float a=k*.3927f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,bezel.Hub,"Rose rib",o*.37f,o*(k%4==0?.51f:.43f),.017f,4,TwoNoonGold,Surface.Mint,.3f,0);}
        // The needle hunts, swings past, comes back, and stops dead at 1.6 on the road ahead.
        float North(float t){float still=Ease(t,1.391f,1.6f);return (1-still)*(3.1f+7.9f*Ease(t,.671f,1.471f)+.9f*MathF.Sin(t*11))+still*-.35f+.13f*MathF.Exp(-Math.Max(0,t-1.6f)*5)*(t>1.6f?MathF.Sin((t-1.6f)*37):0);}
        var needle=rig.Add("Rose needle",null,SX*.23f,t=>new Basis(SX,North(t)),t=>Ease(t,.571f,.771f));foreach(int s in new[]{-1,1}){TwoCut(f,needle.Hub,s>0?"Rose north":"Rose south",[SZ*s*.61f,SY*.083f,-SY*.083f],SX*.027f,s>0?TwoNeedleRed:TwoRoseCream,Surface.Mint,.2f);}On(f.Ovoid("Rose jewel",SX*.05f,SX,.15f,.13f,TwoRoseJade,Surface.Mint),needle.Hub);
        for(int i=0;i<c.Marks.Length;i++){int m=c.Marks[i];var h=HcChest(c,m);float lag=.021f*i;if(late){Slivers(f,HcCrown(c,m)+SZ*1.0f,x,1.61f,11,TwoIce,1.613f+lag,.13f);}
            HcBurst(c,HcWorld(m),1.6f,1.9f,8);Brief(f.Light("Wind takes hold",h-SZ*.3f+face*.4f,1.91f,TwoRoseJade,Surface.Corona,.67f),1.571f+lag,.371f,.3f);
            // Behind each friend the wind can be seen for as long as the petals run.
            for(int k=0;k<4;k++){int n=k;float at=1.671f+.171f*k+lag;var gust=f.Hub("Rose gust",default);gust.StartAt=at;SpUntil(gust,at+.711f,0);gust.Animate=(p,t)=>{float u=t/.711f;p.Node.Position=h-SZ*(.61f-.29f*n)+x*(-1.31f+1.9f*u)+flat*(.31f*(n%2*2-1));p.Node.Basis=TwoAlong(x,SZ);p.Node.Scale=TwoKeep(new Vector3(.4f+.9f*Crest(u),1,1)*Math.Max(.05f,Ease(u,0,.2f)*(1-Ease(u,.75f,1))));};TwoPart(f,gust,"Rose gust",TwoSmooth(9,-SX*.51f,SX*.11f+SZ*.03f,SX*.41f+SZ*.11f,SX*.47f+SZ*.27f,SX*.33f+SZ*.31f,SX*.27f+SZ*.21f),SY,'F',.025f,TwoRoseCream,Surface.Mint);}}
        Quake(c,1.6f,.017f,.09f);
        TwoCoat(f,"two_windrose",p=>p.Name=="Rose point"?0:p.Name=="Rose petal"?1:p.Name=="Rose bud"?2:p.Name=="Rose rib"?3:p.Name=="Rose north"?4:p.Name=="Rose south"?5:p.Name=="Rose jewel"?6:p.Name=="Rose gust"?7:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.971f,1.571f)*(1-Ease(t,2.271f,2.771f)));s.SetShaderParameter("gone",p.Name=="Rose gust"?0f:p.Parent!.Name=="Rose petal"&&p.Name!="Rose bud"?Ease(t,2.771f,3.111f):Ease(t,2.771f,3.161f));});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Arannis. Silver Arrow. She is as tall as the trees and she is not made of anything but moonlight. She draws when the strider draws.
    float TwoMoonHuntress(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);int m=c.Marks[0],own=c.Who.Id;bool weak=!TwoStudy!.Off,kill=TwoStudy.Solo;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoHuntSilver);var seat=HcFoot(c,own).Lerp(HcFoot(c,m),.27f)-flat*1.13f;seat.Z=0;var go=((q-seat) with{Z=0}).Normalized();const float big=1.27f;
        TwoGround(f,"two_ground_trail",4,seat+go*.05f,1.87f,1.23f,x,.131f,3.331f,TwoHuntHair,TwoHuntSilver,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.571f)*(1-Ease(t,2.371f,2.771f))));
        float Up(float t)=>Ease(t,.331f,.891f)-Ease(t,2.471f,3.131f);float Draw(float t)=>Ease(t,1.011f,1.431f)*(1-Ease(t,1.511f,1.527f));const float loose=1.511f;
        var rig=new TwoRig(f,.331f,3.137f,t=>TwoPose(seat-SZ*(2.71f*(1-Up(t))+.03f),TwoAlong(go,SZ)*new Basis(SY,-.05f*Draw(t)+.09f*Crest((t-loose)/.31f)),big));
        // She stands side on, as an archer does. Her left arm is toward the foe.
        var trunk=rig.Add("Hunt trunk",null,default,t=>new Basis(SZ,-1.03f+.17f*Draw(t)));TwoFlesh(f,trunk.Hub,"Hunt silver",[TwoRing(-SZ*.21f,SX,SY,.41f,.47f,22),TwoRing(SZ*.07f,SX,SY,.29f,.35f,22),TwoRing(SZ*.33f,SX,SY,.17f,.22f,22),TwoRing(SZ*.57f,SX,SY,.17f,.24f,22),TwoRing(SZ*.83f,SX,SY,.2f,.31f,22),TwoRing(SZ*1.01f,SX,SY,.15f,.33f,22),TwoRing(SZ*1.11f,SX,SY,.09f,.15f,22),TwoRing(SX*.01f+SZ*1.25f,SX,SY,.065f,.07f,22)],TwoHuntSilver,Surface.Mint);
        // A skirt of water that never finishes falling, a belt of small moons and a mantle.
        for(int k=0;k<13;k++){float a=k*.4833f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoPlate(f,trunk.Hub,"Hunt veil",TwoSmooth(5,o*.2f+SZ*.27f,o*.37f+SZ*.03f,o*(.51f+.05f*(k%2))-SZ*.29f),[.03f,.08f,.12f,.14f,.13f,.05f],o,.021f,TwoHuntHair,Surface.Mint);On(f.Ovoid("Hunt moon",o*(.19f+.03f*MathF.Abs(MathF.Sin(a)))+SZ*.31f,o,.055f,.05f,TwoHuntSilver,Surface.Mint),trunk.Hub);}
        var head=rig.Add("Hunt head",trunk,SZ*1.33f,t=>new Basis(SZ,.93f-.17f*Draw(t)));TwoFlesh(f,head.Hub,"Hunt silver",[TwoRing(-SZ*.07f+SX*.05f,SX,SY,.05f,.05f,18),TwoRing(-SZ*.01f+SX*.04f,SX,SY,.095f,.085f,18),TwoRing(SZ*.09f+SX*.02f,SX,SY,.125f,.11f,18),TwoRing(SZ*.2f,SX,SY,.13f,.12f,18),TwoRing(SZ*.3f-SX*.02f,SX,SY,.09f,.085f,18),TwoRing(SZ*.34f-SX*.03f,SX,SY,.02f,.02f,18)],TwoHuntSilver,Surface.Mint);
        TwoShard(f,head.Hub,"Hunt silver",SX*.12f+SZ*.15f,SX*.17f+SZ*.09f,.025f,5,TwoHuntSilver,Surface.Mint,.5f,0);foreach(int s in new[]{-1,1}){TwoPlate(f,head.Hub,"Hunt silver",TwoSmooth(3,-SX*.01f+SY*s*.11f+SZ*.14f,-SX*.09f+SY*s*.19f+SZ*.21f,-SX*.23f+SY*s*.27f+SZ*.31f),[.03f,.045f,.03f,.004f],SX,.015f,TwoHuntSilver,Surface.Mint);On(f.Ovoid("Hunt eye",SX*.115f+SY*s*.05f+SZ*.155f,SX+SY*s*.4f,.05f,.021f,TwoHuntHair,Surface.Mint),head.Hub);}
        TwoPart(f,head.Hub,"Hunt moon",Enumerable.Range(0,13).Select(j=>{float a=-2.3f+j*.3833f;return SY*(.19f*MathF.Sin(a))+SZ*(.41f-.17f*MathF.Cos(a))+SX*.09f;}).ToArray(),SX,'F',.023f,TwoHuntSilver,Surface.Mint);
        for(int k=0;k<11;k++){int n=k;float a=(k-5)*.27f;var lock_=rig.Add("Hunt hair",head,-SX*.05f+SZ*.25f,t=>new Basis(SZ,a+.09f*MathF.Sin(t*2.7f+n)-.5f*Crest((t-loose)/.41f)*MathF.Sin(a+.3f)));TwoPlate(f,lock_.Hub,"Hunt hair",TwoSmooth(8,default,-SX*.17f-SZ*.05f,-SX*(.31f)-SZ*(.41f),-SX*(.53f+.03f*(k%3))-SZ*(.77f+.05f*(k%4)),-SX*(.79f)-SZ*(.97f+.07f*(k%3))),[.02f,.05f,.065f,.07f,.07f,.06f,.047f,.03f,.004f],SY,.021f,TwoHuntHair,Surface.Mint);}
        // The bow is the moon on its third night. The string is one hair of hers.
        Vector3 Grip(float t)=>rig.Root(t)*(SX*.87f+SZ*(1.03f));Vector3 Nock(float t)=>rig.Root(t)*(SX*(.65f-.71f*Draw(t))+SZ*(1.07f));
        Transform3D Bow(float t)=>TwoPose(Grip(t),TwoAlong(go,SZ)*new Basis(SX,.31f),big*Ease(t,.711f,.971f));float Flex(float t)=>.19f*Draw(t);
        foreach(int s in new[]{-1,1}){int sd=s;var limb=f.Hub("Hunt bow",default);limb.StartAt=.711f;SpUntil(limb,3.137f,0);limb.Animate=(p,t)=>{t+=.711f;p.Node.Transform=Bow(t)*new Transform3D(new Basis(SY,sd*-Flex(t)),default);};TwoFlesh(f,limb,"Hunt moon",Enumerable.Range(0,9).Select(j=>{float v=j/8f;float a=v*1.17f;return TwoRing(SX*(.07f-.63f*(1-MathF.Cos(a))*1.17f)+SZ*(s*.97f*MathF.Sin(a)*1.07f),SX*MathF.Cos(a)+SZ*(s*MathF.Sin(a)),SY,.105f*(1-v*.93f)+.007f,.05f*(1-v*.8f)+.005f,12);}).ToArray(),TwoHuntSilver,Surface.Mint);
            Vector3 Tip(float t)=>Bow(t)*(new Basis(SY,sd*-Flex(t))*(SX*-.38f+SZ*(sd*.95f)));TwoPart(f,TwoCord(f,"Hunt string",.971f,3.137f,Tip,t=>t<loose?Nock(t):(Tip(t)+Bow(t)*(SX*-.38f-SZ*(sd*.95f)))*.5f),"Hunt string",[-SX*.5f,default,SX*.5f],SY,'F',.013f,TwoHuntSilver,Surface.Mint);}
        // Arms: from the shoulder to the elbow, from the elbow to the hand. The hand that draws opens as the string goes.
        foreach(int s in new[]{1,-1}){int sd=s;Vector3 Shoulder(float t)=>trunk.Pose(t)*(SY*(sd*.31f)+SZ*1.01f);Vector3 Hand(float t)=>sd>0?Grip(t):Nock(Math.Min(t,loose))-go*(.21f*Ease(t,loose,loose+.13f)*(1-Ease(t,1.871f,2.171f)));Vector3 Elbow(float t){var a=Shoulder(t);var b=Hand(t);var d=b-a;float len=.51f*big;float hlf=d.Length()*.5f;float out_=MathF.Sqrt(Math.Max(.0004f,len*len-hlf*hlf));var bend=sd>0?(-SZ-go*.1f):(-go*.73f+SZ*.31f);bend=(bend-d.Normalized()*bend.Dot(d.Normalized()));return (a+b)*.5f+bend.Normalized()*Math.Min(out_,.6f);}
            TwoFlesh(f,TwoCord(f,"Hunt arm",.331f,3.137f,Shoulder,Elbow),"Hunt silver",[TwoRing(-SX*.53f,SY,SZ,.05f,.05f,12),TwoRing(-SX*.4f,SY,SZ,.105f,.105f,12),TwoRing(SX*.1f,SY,SZ,.087f,.087f,12),TwoRing(SX*.51f,SY,SZ,.067f,.067f,12)],TwoHuntSilver,Surface.Mint);TwoFlesh(f,TwoCord(f,"Hunt arm",.331f,3.137f,Elbow,Hand),"Hunt silver",[TwoRing(-SX*.52f,SY,SZ,.067f,.067f,12),TwoRing(-SX*.2f,SY,SZ,.08f,.08f,12),TwoRing(SX*.35f,SY,SZ,.05f,.05f,12),TwoRing(SX*.45f,SY,SZ,.07f,.05f,12),TwoRing(SX*.55f,SY,SZ,.03f,.03f,12)],TwoHuntSilver,Surface.Mint);}
        // One arrow. Against a foe that is nearly done it is lit from end to end and carries two smaller ones in its wake.
        for(int k=0;k<(weak?3:1);k++){int n=k;float hit=1.6f+.031f*k,size=k==0?(weak?1.57f:1.13f):.83f;Vector3 Fly(float t){var a=Nock(Math.Min(t,loose))+go*(.71f*big);float u=Math.Clamp((t-loose-.013f*n)/(hit-loose-.013f*n),0,1.23f);var off=(go.Cross(SZ)*(n==1?.31f:-.31f)+SZ*.13f)*(n==0?0:1);return a+(q-go*.2f-a)*u+off*Crest(Math.Min(u,1));}
            float born=n==0?.971f:loose;var arrow=f.Hub("Hunt arrow",default);arrow.StartAt=born;SpUntil(arrow,hit+.077f,0);arrow.Animate=(p,t)=>{t+=born;var d=t<loose?(q-Nock(t)).Normalized():(q-Fly(loose)).Normalized();if(t<loose)d=(go*.93f+d*.07f).Normalized();p.Node.Position=Fly(t);p.Node.Basis=TwoAlong(d,SZ)*new Basis(SX,(t-born)*11*(t>loose?1:0));p.Node.Scale=TwoKeep(Vector3.One*(size*Ease(t,born,born+(n==0?.23f:.03f))));};
            TwoPart(f,arrow,"Hunt shaft",[-SX*.81f,-SX*.2f,SX*.43f],SY,'F',.037f,TwoHuntSilver,Surface.Mint);TwoCut(f,arrow,"Hunt point",[SX*.83f,SX*.41f+SY*.13f,SX*.49f,SX*.41f-SY*.13f],SZ*.027f,TwoHuntSilver,Surface.Mint,.2f);TwoCut(f,arrow,"Hunt point",[SX*.8f,SX*.45f+SZ*.09f,SX*.49f,SX*.45f-SZ*.09f],SY*.021f,TwoHuntSilver,Surface.Mint,.2f);for(int j=0;j<3;j++){float a=j*2.0944f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoPlate(f,arrow,"Hunt vane",TwoSmooth(4,-SX*.43f+o*.02f,-SX*.63f+o*.09f,-SX*.89f+o*.11f),[.007f,.045f,.055f,.05f,.01f],o.Cross(SX),.011f,TwoHuntHair,Surface.Mint);}}
        FuryReaction(c,m,1.6f,weak?.117f:.083f);HcBurst(c,HcWorld(m),1.6f,weak?5.1f:3.9f,weak?23:16);Quake(c,1.6f,weak?.101f:.071f,.17f);Slivers(f,q,go,weak?2.91f:2.1f,weak?27:17,TwoHuntSilver,1.605f,.17f);Brief(f.Light("Silver arrives",q+face*.6f,weak?4.1f:3.1f,TwoHuntSilver,Surface.Starburst,.89f),1.571f,.251f,.31f);
        // A moon opens behind the foe where the arrow came out. It is full only when the foe was half gone.
        var moon=f.Hub("Hunt disc",default);moon.StartAt=1.6f;SpUntil(moon,2.431f,0);moon.Animate=(p,t)=>{p.Node.Position=q+go*(.31f+.5f*Ease(t,0,.2f))+SZ*.21f;p.Node.Basis=TwoAlong(-face,SZ);p.Node.Scale=TwoKeep(Vector3.One*Math.Max(.03f,Ease(t,0,.13f)*(weak?1.09f:.71f)));};TwoSolid(f,moon,"Hunt disc",[TwoRing(-SX*.03f,SY,SZ,.79f,.79f,30),TwoRing(SX*.05f,SY,SZ,.71f,.71f,30),TwoRing(SX*.07f,SY,SZ,.03f,.03f,30)],TwoHuntSilver,Surface.Mint,true);
        TwoCoat(f,"two_huntress",p=>p.Name=="Hunt silver"?0:p.Name=="Hunt veil"?1:p.Name=="Hunt hair"?2:p.Name=="Hunt moon"?3:p.Name=="Hunt eye"?4:p.Name is "Hunt string" or "Hunt shaft"?5:p.Name=="Hunt point"?6:p.Name=="Hunt vane"?7:p.Name=="Hunt disc"?8:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.971f,1.511f)*(1-Ease(t,1.871f,2.571f)));s.SetShaderParameter("full",weak?1f:.31f);s.SetShaderParameter("gone",p.Name=="Hunt disc"?Ease(t,1.971f,2.421f):0f);});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Voren. Blindside. The foe struck at somebody else and missed. Behind it stands a painted night, folded like a screen, and the painting has archers in it.
    float TwoPaintedScreen(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);int m=c.Marks[0],own=c.Who.Id;int friend=TwoStudy!.Team.FirstOrDefault(i=>i!=own,own);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m) with{Z=0};var ally=HcChest(c,friend);
        // First the thing that called it: a red cut goes at the friend, touches, and slides off sideways.
        for(int k=0;k<3;k++){int n=k;var cut=f.Hub("Glance cut",default);cut.StartAt=.031f+.027f*k;SpUntil(cut,.571f,0);cut.Animate=(p,t)=>{t+=.031f+.027f*n;float u=Ease(t,.031f+.027f*n,.291f),v=Math.Max(0,(t-.291f)/.28f);var way=(ally-q).Normalized();p.Node.Position=q.Lerp(ally-way*.47f+SZ*(.13f*(n-1)),u*u)+(flat*1.9f+SZ*.9f)*v;p.Node.Basis=TwoAlong((way*(1-v)+flat*v).Normalized(),SZ)*new Basis(SX,.4f*(n-1));p.Node.Scale=TwoKeep(Vector3.One*Math.Max(.03f,(1-.31f*n)*(1-Ease(t,.451f,.561f))));};TwoCut(f,cut,"Glance cut",[SX*.47f,SX*.1f+SY*.13f,-SX*.41f+SY*.05f,-SX*.13f,-SX*.41f-SY*.05f,SX*.1f-SY*.13f],SZ*.021f,TwoHarm,Surface.Mint,.2f);}
        Slivers(f,ally-x*0+face*.3f,flat,1.51f,9,TwoWardSteel,.293f,.11f);
        // The screen stands behind the foe as the camera sees it, folded shut at first. Six leaves, hinged, and all six are one picture.
        var line=(x*.97f-flat*.19f).Normalized();var back=foot-flat*1.13f;const int leaves=6;const float wide=.57f,tall=2.03f;float Up(float t)=>Ease(t,.471f,.831f)-Ease(t,2.571f,3.051f);float Open(float t)=>Ease(t,.811f,1.171f)-Ease(t,2.231f,2.531f);
        TwoGround(f,"two_ground_trail",5,back,2.17f,.81f,line,.231f,3.291f,TwoLacquer,TwoScreenGold,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.471f)*(1-Ease(t,2.271f,2.671f))));
        for(int k=0;k<leaves;k++){int n=k;var leaf=f.Hub($"Screen leaf {k}",default);leaf.StartAt=.471f;SpUntil(leaf,3.057f,0);
            Transform3D Seat(float t){float open=Open(t);float zig=Mathf.Lerp(1.52f,.37f,open);float step=wide*MathF.Cos(zig);float start=-(leaves*step)*.5f;var at=back+line*(start+step*(n+.5f))-SZ*((tall+.4f)*(1-Up(t)))+SZ*.05f;var d=(line*MathF.Cos(zig)+line.Cross(SZ)*(MathF.Sin(zig)*(n%2==0?1:-1))).Normalized();return new(TwoAlong(d,SZ),at);}
            leaf.Animate=(p,t)=>p.Node.Transform=Seat(t+.471f);
            TwoBlock(f,leaf,"Screen paint",SZ*(tall*.5f+.09f),SX,SY,wide*.46f,tall*.47f,.021f,TwoLacquer,Surface.Mint,.01f);
            foreach(float z in new[]{.07f,tall+.09f})TwoBlock(f,leaf,"Screen frame",SZ*z,SX,SY,wide*.5f,.043f,.039f,TwoScreenGold,Surface.Mint,.02f);foreach(int s in new[]{-1,1}){TwoBlock(f,leaf,"Screen frame",SX*(s*wide*.475f)+SZ*(tall*.5f+.08f),SZ,SY,tall*.51f,.027f,.035f,TwoScreenGold,Surface.Mint,.02f);TwoShard(f,leaf,"Screen frame",SX*(s*wide*.475f)+SZ*(tall+.1f),SX*(s*wide*.475f)+SZ*(tall+.27f),.045f,6,TwoScreenGold,Surface.Mint,.4f,0);TwoBlock(f,leaf,"Screen frame",SX*(s*wide*.41f)+SZ*.01f,SZ,SY,.07f,.05f,.05f,TwoScreenGold,Surface.Mint,.02f);}}
        // Five arrows of wet ink come out of the painting. They are flat until they leave it and thick by the time they land.
        for(int k=0;k<5;k++){int n=k;float leave=1.371f+.017f*k,hit=1.6f+.019f*k;var a=back+line*((k-2)*.53f)+SZ*(.83f+.31f*((k*2)%5)*.7f);var to=q+SZ*(.23f*((k*3%5)-2)*.7f)+x*(.09f*(k-2));var bolt=f.Hub("Screen ink",default);bolt.StartAt=leave;SpUntil(bolt,hit+.291f,0);bolt.Animate=(p,t)=>{t+=leave;float u=Math.Clamp((t-leave)/(hit-leave),0,1);var d=(to-a).Normalized();p.Node.Position=a.Lerp(to,u*u)+SZ*(.17f*Crest(u));p.Node.Basis=TwoAlong(d,SZ)*new Basis(SX,n);p.Node.Scale=TwoKeep(new Vector3(1.07f,Mathf.Lerp(.15f,1,u),Mathf.Lerp(.15f,1,u)));};
            TwoFlesh(f,bolt,"Screen ink",[TwoRing(-SX*.61f,SY,SZ,.07f,.02f,10),TwoRing(-SX*.41f,SY,SZ,.05f,.03f,10),TwoRing(-SX*.05f,SY,SZ,.03f,.03f,10),TwoRing(SX*.21f,SY,SZ,.043f,.043f,10),TwoRing(SX*.31f,SY,SZ,.093f,.05f,10),TwoRing(SX*.57f,SY,SZ,.003f,.003f,10)],TwoInkViolet,Surface.Mint);
            for(int j=0;j<3;j++){int g=j;float at=hit+.007f*j;var drop=f.Hub("Screen drop",default);drop.StartAt=at;SpUntil(drop,at+.671f,0);float an=(n*3+j)*2.4f;var o=x*MathF.Cos(an)+SZ*(.4f+.6f*MathF.Abs(MathF.Sin(an)))+flat*.7f;drop.Animate=(p,t)=>{var w=q+o*(.31f+1.9f*t)-SZ*(4.3f*t*t);bool down=w.Z<.06f;if(down)w.Z=.06f;p.Node.Position=w;p.Node.Basis=Basis.Identity;p.Node.Scale=TwoKeep((down?new Vector3(1.9f,1.9f,.2f):Vector3.One)*(1.1f-.3f*g));};On(f.Ovoid("Screen ink",default,SX,.15f,.11f,TwoInkViolet,Surface.Mint),drop);}}
        FuryReaction(c,m,1.6f,.097f);HcBurst(c,HcWorld(m),1.6f,4.3f,18);Quake(c,1.6f,.079f,.16f);Slivers(f,q,flat,2.27f,19,TwoScreenGold,1.605f,.16f);Brief(f.Light("Ink lands",q+face*.6f,3.31f,TwoHex,Surface.Starburst,.87f),1.571f,.241f,.3f);
        TwoCoat(f,"two_paintscreen",p=>p.Name=="Screen paint"?0:p.Name=="Screen frame"?1:p.Name=="Screen ink"?2:p.Name=="Glance cut"?3:-1,(p,s,t)=>{s.SetShaderParameter("leaf",p.Parent!.Name.StartsWith("Screen leaf ")&&int.TryParse(p.Parent.Name["Screen leaf ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,.971f,1.391f)*(1-Ease(t,2.071f,2.471f)));s.SetShaderParameter("draw",Ease(t,1.071f,1.351f)*(1-Ease(t,1.391f,1.411f)));s.SetShaderParameter("gone",p.Parent.Name=="Screen drop"?Ease(t-p.Parent.StartAt,.371f,.661f):0f);});
        TwoStrip(f);
        return 1.391f;
    }
}
