using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record RogueCase(string Mode,bool Awake){
        public bool Off=>Mode=="off";
        public bool Resist=>Mode=="resist";
    }
    public RogueCase? RogueStudy;

    // Keep the belt kit and the sword for every pose. In melee only,
    // exchange the right-hand weapon inside the two short grip flares.
    void RogueExchange(Sculpt f,Casting c,float draw,float replace)
    {
        if(!weapons.TryGetValue(c.Who.Id,out var weapon))
            throw new InvalidDataException("Bandit is missing the equipped main hand");
        var pose=f.Rig!;
        bool armed=weapon.Visible;
        var scale=weapon.Scale;
        void Restore(){
            if(!GodotObject.IsInstanceValid(weapon))return;
            weapon.Scale=scale;weapon.Visible=armed;
        }
        f.TreeExiting+=Restore;
        f.Rig=(stage,t)=>{
            pose(stage,t);
            if(!GodotObject.IsInstanceValid(weapon))return;
            float k=1-Ease(t,.003f,draw)+Ease(t,replace,replace+.149f);
            weapon.Scale=scale*Math.Max(.001f,k);
            weapon.Visible=armed&&k>.01f;
        };
    }

    // Span two moving points. Split curves into short spans so neither end
    // skates away from the animated hand, even while it changes direction.
    static void Lanyard(Sculpt f,string name,Func<float,Vector3> start,Func<float,Vector3> tip,
        float width,Color ink,Surface mat,float born,float held,float fade,float end,Shape form=Shape.Cylinder)
    {
        var cord=f.Limb(name,default,SZ,width,ink,mat,kind:form);
        cord.Animate=(p,t)=>{
            var a=start(t);var v=tip(t)-a;
            p.Node.Position=a;
            Seat(p,t,born,held,fade,end,HcTurnTo(SZ,v).ScaledLocal(new(1,1,Math.Max(.0001f,v.Length()))));
        };
    }

    float HiltFan(Casting c)
    {
        c.Beats(.298f,.524f,.931f,1.732f);
        var f=DrillFloor(c,1.732f);int m=c.Marks[0];var hand=MoonSocket(f,c,1);
        var face=HcCam(c);var x=SZ.Cross(face);var v=(x-SZ).Normalized();
        var q=HcChest(c,m)+face*.336f;
        RogueExchange(f,c,.145f,1.268f);
        SocketLight(f,hand,0,.324f,WhiteEdge);SocketLight(f,hand,1.19f,1.568f,LionGold);
        Vector3 Tip(float t,int blade){
            var open=Ease(t,.179f,.397f)*(1-Ease(t,.949f,1.228f));
            var u=Ease(t,.454f,.746f)*(1-Ease(t,.885f,1.21f));
            var raised=(SZ*.92f+x*.23f).Normalized();
            var sweep=q+v*(Ease(t,.642f,.907f)*2.031f-.959f);
            var ray=(raised*1.943f).Lerp(sweep-hand(),u);
            return hand()+ray.Rotated(face,blade*open*(.64f-.35f*Ease(t,.608f,.781f)));
        }
        var hinge=f.Hub("Hinge",default);
        hinge.Animate=(p,t)=>{
            p.Node.Position=hand();
            Seat(p,t,.006f,.169f,1.241f,1.507f,HcTurnTo(SZ,Tip(t,0)-hand()));
        };
        On(f.Limb("Leather",-SZ*.617f,default,.178f,RedWool,Surface.Bark),hinge);
        On(f.Ovoid("Rivet",default,SZ,.535f,.411f,LionGold,Surface.Bronze),hinge);
        for(int j=-1;j<=1;j++){
            int k=j;
            Lanyard(f,"Edge",_=>hand(),t=>Tip(t,k),.359f,SteelBlue,Surface.Bronze,.039f,.217f,1.22f,1.439f,Shape.Cone);
            Lanyard(f,"Shine",_=>hand()+face*.183f,t=>Tip(t,k)+face*.061f,.105f,WhiteEdge,Surface.Mint,.08f,.244f,1.159f,1.329f);
        }
        MoonCut(f,c,m,.78f,v,WhiteEdge,false);
        return c.Contact;
    }

    float CopperHook(Casting c)
    {
        c.Beats(.367f,.68f,1.234f,2.147f);
        var f=DrillFloor(c,2.147f);var m=c.Marks[0];var hand=DrillHand(c,0);
        var face=HcCam(c);var x=SZ.Cross(face);var s=RogueStudy!;
        var belt=HcChest(c,m)+face*.611f-x*.631f+SZ*.553f;
        Brief(f.Light("Gather",belt,2.857f,MoonViolet,Surface.Corona,.818f),.031f,.46f);
        SocketLight(f,hand,.007f,.366f,LionGold);SocketLight(f,hand,1.447f,1.923f,LionGold);
        Vector3 Catch(float t){
            float u=Ease(t,.862f,1.711f);
            return belt.Lerp(hand(),u)+SZ*Crest(u)*1.642f;
        }
        Vector3 Hook(float t){
            float u=Ease(t,.136f,.734f);
            return hand().Lerp(Catch(t),u)+SZ*Crest(u)*1.803f+x*(s.Resist?u*.88f:0);
        }
        Lanyard(f,"Twine",_=>hand(),Hook,.089f,WhiteEdge,Surface.Ivory,.098f,.289f,1.556f,1.712f);
        var hook=f.Hub("Barb",default);
        hook.Animate=(p,t)=>{
            p.Node.Position=Hook(t);
            Seat(p,t,.112f,.323f,1.598f,1.761f,new Basis(face,-1.57f*Ease(t,.616f,.834f)));
        };
        On(f.Limb("Hook",-x*.671f,x*.198f,.135f,LionGold,Surface.Mint),hook);
        On(f.Limb("Tip",x*.198f,SZ*.418f,.196f,LionGold,Surface.Mint,kind:Shape.Cone),hook);
        var bag=f.Hub("Velvet",default);
        bag.Animate=(p,t)=>{
            p.Node.Position=s.Resist?belt:Catch(t);
            Seat(p,t,.068f,.342f,s.Resist?1.196f:1.518f,s.Resist?1.741f:1.789f,new Basis(face,.759f*Crest(Ease(t,.872f,1.706f))));
        };
        var loop=On(f.Add("Loop",Shape.Torus,default,.944f,.944f,LionGold,Surface.Bronze,Aim(face)),bag);loop.Thickness=.121f;
        On(f.Ovoid("Purse",-SZ*1.051f,SZ,1.375f,1.473f,new Color("8b2577"),Surface.Bark),bag);
        On(f.Ovoid("Knot",-SZ*.395f,SZ,.835f,.237f,LionGold,Surface.Bronze),bag);
        foreach(int j in new[]{-1,0,1})
            On(f.Limb("Pleat",-SZ*.509f+x*(.157f*j)+face*.384f,-SZ*1.365f+x*(.457f*j)+face*.496f,.097f,MoonViolet,Surface.Ivory),bag);
        if(!s.Resist){
            DrillBrand(f,c,belt,x,.796f,false);
            for(int i=0;i<9;i++){
                float a=.947f+i*.081f;var start=Catch(a);var ground=start-SZ*(start.Z-HcFoot(c,m).Z-.128f);
                var coin=f.Ovoid("Spill",start,face,.383f,.106f,LionGold,Surface.Mint);
                Arc(coin,start,ground+x*((i%3-1)*.846f),.354f+.14f*(i%3),7);
                Brief(coin,a,.516f);coin.FadeOut=.139f;
            }
        }else Brief(f.Light("Slack",belt,2.382f,MoonViolet,Surface.Smoke,.768f),1.214f,.62f);
        HcBurst(c,HcWorld(m),1.05f,3.258f,8);
        return c.Contact;
    }

    void StolenPace(Sculpt f,Casting c,int m,float at,float end,float fraction)
    {
        var target=HcChest(c,m);var home=HcChest(c,c.Who.Id);
        if(fraction>0)DenTrail(f,target,home,SZ*1.33f,MoonIce,at+.029f,.441f);
    }

    float SackShot(Casting c)
    {
        c.Beats(.378f,.638f,1.154f,2.149f);
        var f=DrillFloor(c,2.149f);int m=c.Marks[0];var hand=MoonSocket(f,c,1);var s=RogueStudy!;
        var face=HcCam(c);var x=SZ.Cross(face);var d=W(K9Dir(c));
        var q=HcCrown(c,m)+face*.148f;
        RogueExchange(f,c,.189f,1.408f);
        SocketLight(f,hand,0,.248f,WhiteEdge);SocketLight(f,hand,1.396f,1.811f,LionGold);
        Vector3 Head(float t){
            var u=Ease(t,.136f,.779f);var v=Ease(t,.757f,.98f)*(1-Ease(t,1.039f,1.363f));
            var high=hand()+(SZ*.219f-d*.82f).Lerp(SZ*2.179f+d*.939f,u)-x*1.19f*Crest(u);
            return high.Lerp(q,v).Lerp(hand()-SZ*.58f,Ease(t,1.098f,1.518f));
        }
        Lanyard(f,"Strap",_=>hand(),Head,.162f,RedWool,Surface.Bark,.018f,.22f,1.334f,1.622f);
        var cosh=f.Hub("ShotBag",default);
        cosh.Animate=(p,t)=>{
            p.Node.Position=Head(t);
            var k=1-.604f*Ease(t,.992f,1.218f);
            Seat(p,t,.083f,.302f,1.377f,1.637f,HcTurnTo(SZ,Head(t)-hand()).ScaledLocal(new(k,k,1)));
        };
        On(f.Ovoid("Leather",default,SZ,.998f,1.552f,BrassLug,Surface.Bark),cosh);
        for(int i=-1;i<=1;i++){
            var ring=On(f.Add("Seam",Shape.Torus,SZ*i*.359f,1-.12f*Math.Abs(i),1,WhiteEdge,Surface.Ivory),cosh);
            ring.Thickness=.092f;
        }
        DrillBrand(f,c,q,x,.98f,true);
        for(int i=0;i<14;i++){
            var to=HcFoot(c,m)+SX.Rotated(SZ,i*2.4f)*(1.314f+i%4*.512f)+SZ*.119f;
            var slug=f.Ovoid("Shot",q,SZ,.226f,.244f,SteelBlue,Surface.Bronze);
            Arc(slug,q,to,.377f+i%3*.317f,8);
            slug.Path.AddRange([to+SZ*.452f+(to-q).Slide(SZ)*.117f,to+(to-q).Slide(SZ)*.21f]);
            Brief(slug,.98f+i*.005f,.598f+i%4*.051f);slug.FadeOut=.142f;
        }
        if(s.Awake)StolenPace(f,c,m,1.039f,2.067f,s.Off?.1f:.2f);
        return c.Contact;
    }

    float BottleKnives(Casting c)
    {
        c.Beats(.291f,.483f,1.163f,2.147f);
        var f=DrillFloor(c,2.147f);var m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m)+face*.434f;
        RogueExchange(f,c,.217f,1.076f);
        foreach(int i in new[]{1,-1}){
            var hand=i>0?MoonSocket(f,c,1):DrillHand(c,0);
            float at=i>0?.63f:.98f;
            var entry=q+x*.421f*i;var reach=(SZ*.614f-x*i*.978f+face*.312f);
            SocketLight(f,hand,.02f,.447f,MoonHeal);
            var blade=f.Hub("Shiv",default);
            blade.Animate=(p,t)=>{
                var tip=hand()+SZ*1.545f+x*.918f*i;
                float u=Ease(t,at-.217f,at),v=Ease(t,at-.053f,at+.04f);
                var point=tip.Lerp(entry,u);
                var h=hand().Lerp(entry+reach,v);
                var axis=point-h;
                p.Node.Position=h;
                Seat(p,t,i>0?.04f:.092f,.288f,1.052f,1.167f,HcTurnTo(SZ,axis).ScaledLocal(new(1,1,axis.Length()/1.713f)));
            };
            On(f.Limb("Glass",default,SZ*1.788f,.588f,new Color("248f71"),Surface.Plasma,kind:Shape.Cone),blade);
            On(f.Limb("Glint",SY*.251f,SZ*1.714f,.132f,MoonHeal,Surface.Mint),blade);
            On(f.Limb("Chip",-SX*.21f,SZ*1.236f-SX*.319f,.319f,MoonHeal,Surface.Ivory,kind:Shape.Cone),blade);
            for(int j=-2;j<3;j++)On(f.Ovoid("Straw",SZ*j*.119f,SZ,.48f,.146f,j%2==0?LionGold:BrassLug,Surface.Bark),blade);
            DrillBrand(f,c,entry,-reach,at,false);
            if(i==1)FuryReaction(c,m,at,.068f);
            Slivers(f,entry,reach,1.614f,12,MoonHeal,1.067f,.224f);
        }
        var pool=Brief(f.Floor("Stain",HcFoot(c,m)+SZ*.088f,3.311f,new Color("479623"),Surface.Smoke,.868f),1.011f,.927f,.166f);
        return c.Contact;
    }

    float RedSash(Casting c)
    {
        c.Beats(.526f,.674f,1.779f,2.842f);
        var f=DrillFloor(c,2.842f);int m=c.Marks[0];var x=SZ.Cross(HcCam(c));var hand=DrillHand(c,0);
        var q=HcChest(c,m)-SZ*.236f;var face=HcCam(c);var d=W(K9Dir(c));
        SocketLight(f,hand,.003f,.327f,TornSeal);SocketLight(f,hand,2.108f,2.611f,TornSeal);
        float Tug(float t)=>Crest(Ease(t,.654f,.951f))+Crest(Ease(t,1.061f,1.359f))+Crest(Ease(t,1.466f,1.782f));
        // Feed out from the hand, taking up the slack on each yank.
        Vector3 Fold(float u,float t){
            float a=u*Ease(t,.016f,.597f)*(1-Ease(t,1.814f,2.478f));
            var belt=q-d*.417f*Tug(t);
            if(a<.514f){
                float r=a/.514f;
                return hand().Lerp(belt-x*.998f,r)+SZ*Crest(r)*(1-Tug(t))*(.312f+.719f*MathF.Sin(t*14-r*5));
            }
            float k=(a-.514f)/.486f;
            return belt-x*MathF.Cos(k*7.991f)*.998f+face*MathF.Sin(k*7.991f)*.992f+SZ*k*.312f;
        }
        for(int i=0;i<32;i++){
            float u=i/32f,v=(i+1)/32f;
            Lanyard(f,"Sash",t=>Fold(u,t),t=>Fold(v,t),.322f,RedWool,Surface.Bark,.028f,.267f,2.226f,2.483f);
            Lanyard(f,"Hem",t=>Fold(u,t)+SZ*.199f,t=>Fold(v,t)+SZ*.199f,.071f,LionGold,Surface.Mint,.104f,.311f,2.168f,2.428f);
        }
        for(int j=-2;j<=2;j++){
            int k=j;var shell=f.Hub("Mail",default);
            shell.Animate=(p,t)=>{
                float u=Ease(t,1.194f,1.427f)*(1-Ease(t,1.778f,2.106f));
                bool opened=k==0||k==1;
                p.Node.Position=q+x*.541f*k+SZ*.414f+face*1.206f+(opened?SZ*u*1.239f:default);
                Seat(p,t,.138f+(k+2)*.048f,.501f,2.108f,2.424f,new Basis(face,opened?u*(k==0?.389f:-.389f):0));
            };
            On(f.Limb("Scale",-SZ*.374f,SZ*.362f,.417f,SteelBlue,Surface.Bronze),shell);
            On(f.Ovoid("Stud",face*.216f+SZ*.117f,face,.209f,.115f,LionGold,Surface.Mint),shell);
        }
        foreach(float t in new[]{.77f,1.19f,1.6f}){
            bool last=t>1.4f;
            if(!last)FuryReaction(c,m,t,.071f);
            var point=q+face*1.077f+SZ*.552f;
            DrillBrand(f,c,point,x,t,last);
            if(last){
                DenTrail(f,HcChest(c,c.Who.Id),point,-SZ*.269f,TornSeal,1.339f,.261f,1.483f);
                HcBurst(c,HcWorld(m),t,3.958f,11);
            }
        }
        Brief(f.Light("Rejoin",q,3.135f,SteelBlue,Surface.Corona,.652f),2.007f,.513f);
        return c.Contact;
    }

    float CutPouch(Casting c)
    {
        c.Beats(.419f,.717f,1.79f,2.977f);var f=DrillFloor(c,2.977f);int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var s=RogueStudy!;var q=HcChest(c,m)+face*.973f;
        var hand=DrillHand(c,0);bool take=!s.Off&&!s.Resist;
        SocketLight(f,hand,0,.304f,LionGold);
        Brief(f.Light("Gather",q,3.893f,BrassLug,Surface.Corona,.891f),.092f,.524f);
        foreach(int i in new[]{-1,1}){
            var bag=f.Hub("Half",default);
            bag.Animate=(p,t)=>{
                float u=Ease(t,.539f,.931f);float fall=Ease(t,1.463f,1.964f);
                p.Node.Position=q+x*i*(.438f+.643f*u)+SZ*(u*.254f-1.296f*fall);
                Seat(p,t,.038f,.281f,1.707f,2.057f,new Basis(face,-i*(u*.462f+fall*.891f)));
            };
            On(f.Ovoid("Leather",default,SZ,1.176f,1.932f,BrassLug,Surface.Bark),bag);
            On(f.Limb("Cord",SZ*.79f,SZ*1.268f-x*i*.43f,.151f,FlagInk,Surface.Bark),bag);
            for(int j=-2;j<3;j++)
                On(f.Limb("Thread",SZ*j*.232f+face*.52f-x*i*.122f,SZ*j*.232f+face*.52f+x*i*.133f,.067f,Wick,Surface.Ivory),bag);
        }
        var blade=Brief(f.Limb("Cutter",q+SZ*.486f,q+SZ*1.868f,.286f,WhiteEdge,Surface.Mint,kind:Shape.Cone),.061f,.658f);
        Arc(blade,hand(),q+SZ*.711f,.782f,9);
        if(take){
            var home=HcCrown(c,c.Who.Id)+SZ*.867f;
            DenTrail(f,q,home,SZ*1.262f,LionGold,.54f,.422f);
            SocketLight(f,hand,.872f,1.327f,LionGold);
        }
        for(int i=0;i<13;i++){
            float a=.548f+.013f*i;
            var coin=f.Ovoid("Coin",q,face,.425f,.127f,LionGold,Surface.Mint);
            Arc(coin,q,take?hand():HcFoot(c,m)+SX.Rotated(SZ,i*2.387f)*1.437f+SZ*.137f,.457f+(i%5)*.319f);
            Brief(coin,a,take?.403f:.871f);coin.FadeOut=.108f;
        }
        foreach(float t in new[]{1.13f,1.6f}){
            bool first=t<1.4f;var v=SZ+x*(first?1:-1);
            Brief(f.Streak("Slash",q-v*1.354f,q+v*1.538f,1.329f,LionGold,.973f),t-.052f,.271f);
            DrillBrand(f,c,q,v,t,!first);
            if(first)FuryReaction(c,m,t,.077f);
        }
        Slivers(f,HcFoot(c,m)+SZ*.313f,x,1.931f,9,BrassLug,1.821f);
        return c.Contact;
    }

    float TripGate(Casting c)
    {
        c.Beats(.748f,1.161f,1.74f,2.993f);var f=DrillFloor(c,2.993f);int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var s=RogueStudy!;
        var ground=HcFoot(c,m)+face*.832f+SZ*.11f;
        var hand=DrillHand(c,0);
        SocketLight(f,hand,.002f,.316f,LionGold);
        var pin=Brief(f.Limb("Pin",default,SZ*.81f,.241f,LionGold,Surface.Bronze),.048f,.518f);
        Arc(pin,hand(),ground,1.343f);
        Brief(f.Floor("Rift",ground+SZ*.047f,5.327f,new Color("411d1a"),Surface.Smoke,.949f),.343f,2.643f,.174f);
        Brief(f.Floor("Dust",ground+SZ*.076f,5.651f,BrassLug,Surface.Wave,.821f),.417f,.667f,.314f);
        float Open(float t)=>Ease(t,.589f,.982f)*(1-Ease(t,1.967f,2.361f));
        Vector3 Bed(float t)=>ground-SZ*(1-Ease(t,.453f,.746f)+Ease(t,2.327f,2.606f))*.931f;
        foreach(int j in new[]{-1,1}){
            int i=j;
            Vector3 End(float t)=>Bed(t)+x*(1.761f*i)+SZ*(.361f+Open(t)*1.316f);
            Lanyard(f,"Treble",t=>Bed(t)-x*i*1.697f,t=>End(t),.257f,BrassLug,Surface.Bark,.48f,.694f,2.385f,2.617f);
            var joint=f.Ovoid("Bearing",default,face,.554f,.424f,LionGold,Surface.Bronze);
            joint.Animate=(p,t)=>{
                p.Node.Position=End(t);
                Seat(p,t,.467f,.703f,2.408f,2.594f,HcTurnTo(SZ,face));
            };
        }
        var rail=f.Hub("Boom",default);
        rail.Animate=(p,t)=>{
            var a=Ease(t,1.276f,1.602f)*(1-Ease(t,1.763f,2.051f));
            p.Node.Position=Bed(t)-x*1.769f+SZ*(.361f+Open(t)*1.316f);
            Seat(p,t,.476f,.714f,2.419f,2.59f,new Basis(face,Open(t)*(.682f-a*.98f)));
        };
        On(f.Limb("Rail",default,x*3.651f,.478f,new Color("953b19"),Surface.Bark),rail);
        for(int j=1;j<=6;j++)On(f.Limb("Stripe",x*j*.541f-SZ*.212f+face*.244f,x*(j*.541f+.17f)+SZ*.212f+face*.244f,.157f,WhiteEdge,Surface.Ivory),rail);
        DrillBrand(f,c,HcChest(c,m)+face*.766f,x,1.6f,true);
        StolenPace(f,c,m,1.628f,2.913f,s.Off?0:s.Resist?.1f:.25f);
        Slivers(f,ground,x,2.186f,11,BrassLug,2.405f);
        return c.Contact;
    }

    float ChalkCross(Casting c)
    {
        c.Beats(.448f,.747f,1.793f,2.816f);var f=DrillFloor(c,2.816f);int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var s=RogueStudy!;var hand=DrillHand(c,0);
        var q=HcChest(c,m)+face*.647f;
        SocketLight(f,hand,.001f,.354f,WhiteEdge);
        var chalk=f.Hub("Chalk",default);
        var a=q-(x-SZ)*1.119f;var b=q+(x-SZ)*1.119f;
        var y=q+(x+SZ)*1.119f;var z=q-(x+SZ)*1.119f;
        Vector3 At(float t){
            float u=Ease(t,.134f,.638f);
            return (hand().Lerp(a,u)+SZ*Crest(u)*1.447f).Lerp(b,Ease(t,.68f,1.003f))
                .Lerp(y,Ease(t,1.025f,1.188f)).Lerp(z,Ease(t,1.188f,1.463f));
        }
        chalk.Animate=(p,t)=>{
            p.Node.Position=At(t);
            Seat(p,t,.041f,.212f,1.474f,1.698f,new Basis(face,t*5.97f));
        };
        On(f.Limb("Stick",default,SZ*.97f,.429f,WhiteEdge,Surface.Ivory),chalk);
        On(f.Limb("Wrapper",SZ*.419f,SZ*.791f,.468f,RedWool,Surface.Bark),chalk);
        for(int k=0;k<2;k++){
            var from=k==0?a:y;var to=k==0?b:z;
            float at=k==0?.687f:1.184f;
            for(int i=0;i<14;i++){
                float start=at+.019f*i;var p=from.Lerp(to,i/14f);var end=from.Lerp(to,(i+1)/14f);
                HcGrow(f.Limb("Line",p,end,.177f,new Color("dacbab"),Surface.Ivory),start,.044f,1.856f+.017f*i,.27f);
                var grit=Brief(f.Light("Dust",p,.893f,WhiteEdge,Surface.Smoke,.661f),start,.458f);
                grit.Travel=-SZ*.521f+x*.169f;
            }
        }
        for(int j=0;j<7;j++)Brief(f.Light("Cloud",At(.19f+j*.055f),1.117f,WhiteEdge,Surface.Smoke,.571f),.191f+j*.055f,.383f);
        DrillBrand(f,c,q,x,.93f,false);FuryReaction(c,m,.93f,.074f);
        if(!s.Off&&!s.Resist){
            if(s.Awake){
                DenTrail(f,q,HcChest(c,c.Who.Id),SZ*.969f,MoonIce,1.511f,.468f);
            }
        }
        Slivers(f,z,x,1.419f,8,WhiteEdge,1.476f);
        HcBurst(c,HcWorld(m),1.6f,3.887f,11);
        for(int j=0;j<12;j++)Brief(f.Light("Powder",a.Lerp(b,j/11f),1.092f,new Color("b0a597"),Surface.Smoke,.407f),1.673f+j*.023f,.557f).Travel=-SZ*.801f;
        return c.Contact;
    }

    float RedWake(Casting c)
    {
        c.Beats(.536f,.889f,1.397f,2.647f);
        var f=DrillFloor(c,2.647f);int m=c.Marks[0];var hand=MoonSocket(f,c,1);
        var face=HcCam(c);var x=SZ.Cross(face);var d=W(K9Dir(c));var s=RogueStudy!;
        var q=HcChest(c,m)+face*.283f-SZ*.142f;
        bool bonus=!s.Off&&!s.Resist;
        RogueExchange(f,c,.196f,1.758f);
        SocketLight(f,hand,0,.368f,WhiteEdge);SocketLight(f,hand,1.673f,2.093f,TornSeal);
        Vector3 Point(float t){
            var a=hand()+d*1.076f+SZ*.647f;
            return a.Lerp(q+x*(.776f-Ease(t,1.089f,1.332f)*1.547f),Ease(t,.821f,1.12f)*(1-Ease(t,1.252f,1.549f)));
        }
        Lanyard(f,"Stiletto",_=>hand(),Point,.351f,GuardSteel,Surface.Bronze,.067f,.276f,1.759f,2.042f,Shape.Cone);
        Lanyard(f,"Channel",_=>hand()+face*.17f,t=>Point(t)+face*.058f,.096f,RedWool,Surface.Mint,.142f,.403f,1.583f,1.861f);
        DrillBrand(f,c,q,x,1.2f,bonus);
        if(bonus){
            HcBurst(c,HcWorld(m),1.201f,4.014f,12);
            Brief(f.Light("Surge",q,4.217f,MoonRed,Surface.Corona,.977f),1.169f,.354f);
        }
        Vector3 Draw(float u,float t){
            float v=u*(1-Ease(t,1.539f,1.927f));
            return hand().Lerp(q,v)+SZ*Crest(v)*.884f;
        }
        for(int i=0;i<16;i++){
            float u=i/16f;
            Lanyard(f,"Blood",t=>Draw(u,t),t=>Draw(u+.0625f,t),.164f*(1-u*.64f),TornSeal,Surface.Mint,1.19f,1.316f,1.649f,1.928f);
        }
        return c.Contact;
    }
}
