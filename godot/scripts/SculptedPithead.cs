using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record MineCase(string Mode,bool Awake,int Blue){
        public bool Off=>Mode=="off";
        public bool Resist=>Mode=="resist";
    }
    public MineCase? MineStudy;
    static readonly Color SeamGold=new("ffcf56"),PitStone=new("49383b"),PitTimber=new("865331"),CandleFat=new("e5bc69");

    void MinePick(Sculpt f,Casting c,Vector3 point,float hit)
    {
        var hand=MoonSocket(f,c,1);var face=HcCam(c);var x=SZ.Cross(face);
        RogueExchange(f,c,.127f,hit+.248f);
        SocketLight(f,hand,0,.298f,SeamGold);SocketLight(f,hand,hit+.193f,hit+.517f,SeamGold);
        var pick=f.Hub("Mining pick",default);
        pick.Animate=(p,t)=>{
            var a=hand();float u=Ease(t,hit-.296f,hit)*(1-Ease(t,hit+.051f,hit+.252f));
            var ray=(SZ*1.487f-x*.369f).Lerp(point-a,u);
            p.Node.Position=a;
            Seat(p,t,.022f,.187f,hit+.231f,hit+.396f,HcTurnTo(SZ,ray).ScaledLocal(new(1,1,ray.Length()/1.518f)));
        };
        On(f.Limb("Shaft",-SZ*.374f,SZ*1.55f,.147f,PitTimber,Surface.Bark),pick);
        On(f.Limb("Grip",-SZ*.262f,SZ*.361f,.186f,RedWool,Surface.Bark),pick);
        var q=SZ*1.514f;
        On(f.Ovoid("Head",q,SX,.418f,.694f,SteelBlue,Surface.Bronze),pick);
        foreach(int s in new[]{1,-1}){
            var side=SX*s;
            On(f.Limb("Peen",q+side*.199f,q+side*1.036f-SZ*.213f,.334f,WhiteEdge,Surface.Bronze,kind:Shape.Cone),pick);
            On(f.Ovoid("Pin",q+SY*s*.212f,SY,.179f,.077f,SeamGold,Surface.Mint),pick);
        }
    }
    float WedgeDriver(Casting c)
    {
        c.Beats(.327f,.532f,.935f,1.814f);
        int m=c.Marks[0];var f=DrillFloor(c,1.814f);
        var d=W(K9Dir(c));var face=HcCam(c);var q=HcChest(c,m)+face*.215f;
        var seat=q-d*.912f+face*.189f;
        MinePick(f,c,seat,.78f);
        DenTrail(f,HcChest(c,c.Who.Id),seat,SZ*1.236f,SeamGold,.067f,.322f);
        var wedge=f.Hub("Iron",default);
        wedge.Animate=(p,t)=>{
            float u=Ease(t,.747f,.824f);float fall=Ease(t,.918f,1.263f);
            p.Node.Position=(seat-d*.413f*(1-u)).Lerp(HcFoot(c,m)-d*.591f+SZ*.192f,fall);
            Seat(p,t,.299f,.484f,1.292f,1.578f,new Basis(face,fall*1.436f));
        };
        On(f.Ovoid("Butt",default,d,.815f,.257f,SeamGold,Surface.Mint),wedge);
        On(f.Limb("Taper",default,d*1.034f,.685f,new Color("a85e32"),Surface.Ivory,kind:Shape.Cone),wedge);
        On(f.Limb("Spine",face*.328f,d*.961f+face*.073f,.137f,WhiteEdge,Surface.Mint),wedge);
        var lip=On(f.Limb("Hot point",d*.409f+face*.226f,d*1.041f+face*.211f,.269f,SeamGold,Surface.Mint,kind:Shape.Cone),wedge);
        lip.Hinge=face;lip.Turn.AddRange([(0,0),(.791f,0),(.933f,43)]);
        DrillBrand(f,c,seat,d,.78f,true);HcBurst(c,HcWorld(m),.781f,2.411f,6);
        Brief(f.Floor("Cool",HcFoot(c,m)-d*.602f+SZ*.096f,2.259f,BrassLug,Surface.Smoke,.762f),1.137f,.637f);
        Slivers(f,HcFoot(c,m)-d*.624f+SZ*.132f,d,1.066f,8,SeamGold,1.238f);
        return c.Contact;
    }

    float TunnelCall(Casting c)
    {
        F5TunnelTaunt(c);
        var gate=c.Stages[0];var face=HcCam(c);
        // Turn the entrance toward the camera, then aim the rings in world space.
        var dir=new Vector3(c.Centre.X-gate.Position.X,0,c.Centre.Z-gate.Position.Z);
        var toward=new Vector3(face.X,0,-face.Y);
        gate.Rotation=new(0,Heading(toward.Normalized().Lerp(dir.Normalized(),.29f)),0);
        gate.Tone=null;
        foreach(var p in gate.Pieces){
            if(p.Name.StartsWith("Clang "))p.Unseen=true;
            if(p.Name=="Bell")p.Scale*=1.511f;
            if(p.Name=="Bell cup")p.Colour=SeamGold;
            if(p.Name.StartsWith("Post "))p.Colour=BrassLug;
            if(p.Name=="Hill")p.Colour=PitStone;
        }
        var f=DrillFloor(c,2.137f);var start=W(gate.Position-c.Centre)+SZ*1.412f;
        foreach(int m in c.Marks){
            var q=HcChest(c,m);
            for(int i=0;i<3;i++){
                float a=.45f+i*.2f;
                var ring=f.Add("Pulse",Shape.Torus,start,.954f,.954f,i==1?MoonIce:SeamGold,Surface.Plain,Aim(q-start),.857f);
                ring.Thickness=.092f;
                Brief(ring,a,.248f,.691f);ring.Travel=q-start;ring.GrowTo=2.176f;
            }
        }
        Slivers(f,start-SZ*.954f,SX,1.984f,12,PitTimber,1.433f);
        return c.Contact;
    }

    float TippingSkip(Casting c)
    {
        c.Beats(.532f,.736f,1.151f,2.221f);
        var f=DrillFloor(c,2.221f);int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);
        var stop=foot+x*.812f+face*.232f;var start=stop+x*2.644f;
        MinePick(f,c,stop+SZ*1.223f,.98f);
        Brief(f.Floor("Source",start+SZ*.071f,3.726f,DeepSea,Surface.Smoke,.995f),.009f,2.18f,.175f);
        Brief(f.Floor("Eddy",start+SZ*.095f,3.374f,MoonIce,Surface.Wave,.773f),.027f,1.98f,.341f);
        var rails=K9Rise(f,"Track",start,.58f,.102f,.213f,1.801f,.241f);
        foreach(int i in new[]{1,-1}){
            var rail=start+face*i*.447f+SZ*.112f;
            On(f.Limb("Rail",rail,rail-x*3.248f,.123f,SteelBlue,Surface.Bronze),rails);
        }
        for(int j=0;j<5;j++){
            var tie=start-x*.681f*j+SZ*.053f;
            On(f.Limb("Tie",tie-face*.657f,tie+face*.657f,.16f,PitTimber,Surface.Bark),rails);
        }
        var axis=f.Hub("Axle",default);
        axis.Animate=(p,t)=>{
            float u=Ease(t,.496f,.977f)*(1-Ease(t,1.339f,1.762f));
            p.Node.Position=start.Lerp(stop,u)+SZ*(.464f-2.046f*(1-Ease(t,.184f,.48f)+Ease(t,1.678f,1.942f)));
        };
        foreach(int i in new[]{-1,1}){
            var wheel=On(f.Add("Wheel",Shape.Torus,face*.486f*i,.679f,.679f,SteelBlue,Surface.Bronze,Aim(face)),axis);
            wheel.Thickness=.269f;
            On(f.Ovoid("Bolt",face*.516f*i,face,.282f,.161f,LionGold,Surface.Mint),axis);
        }
        var bin=On(f.Hub("Hopper",default),axis);
        bin.Hinge=face;bin.Turn.AddRange([(0,0),(.962f,0),(1.147f,68),(1.248f,68),(1.393f,0)]);
        On(f.Add("Tub",Shape.BevelBlock,SZ*.598f,1.498f,.964f,new Color("217381"),Surface.Runestone),bin);
        On(f.Limb("Lip",SZ*1.059f-x*.866f,SZ*1.059f+x*.866f,.159f,WhiteEdge,Surface.Bronze),bin);
        for(int j=0;j<8;j++){
            var lump=SZ*(1.166f+.229f*(j%2))+x*((j%4)-1.5f)*.332f+face*(j/4-.5f)*.415f;
            var ore=On(f.Ovoid("Ore",lump,SZ,.482f,.611f,MoonIce,Surface.Mint),bin);
            Brief(ore,.258f,.846f+j*.011f);ore.FadeOut=.081f;
            var debris=f.Ovoid("Spill",default,SZ,.431f,.512f,MoonIce,Surface.Mint);
            Arc(debris,stop+SZ*1.257f-x*.62f,foot+SX.Rotated(SZ,j*2.399f)*1.391f+SZ*.083f,.763f+.253f*(j%3));
            Brief(debris,1.057f+j*.012f,.559f);
        }
        HcBurst(c,HcWorld(m),.98f,3.012f,7);
        Brief(f.Floor("Slurry",foot+SZ*.091f,3.432f,MoonIce,Surface.Wave,.887f),1.064f,.812f,.273f);
        return c.Contact;
    }
    float WickCage(Casting c)
    {
        F5CandleWard(c);
        var f=DrillFloor(c,2.161f);
        foreach(var p in c.Stages[0].Pieces){
            if(p.Name.StartsWith("Rib ")&&p.Name.EndsWith("stave"))p.Width=.173f;
            if(p.Name=="Rise")p.Scale*=1.164f;
            if(p.Name.StartsWith("Rib ")&&p.Unseen)p.Turn.AddRange([(1.066f,0),(1.373f,84)]);
        }
        return c.Contact;
    }

    float SplitRoof(Casting c)
    {
        c.Beats(.747f,1.178f,1.747f,2.928f);
        var f=DrillFloor(c,2.928f);var m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var q=HcFoot(c,m);
        DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.213f,q+SZ*.146f,SZ*.297f,BrassLug,.018f,.262f);
        Brief(f.Floor("Footprint",q+SZ*.071f,5.258f,PitStone,Surface.Smoke,.916f),.197f,2.722f,.213f);
        foreach(int s in new[]{-1,1}){
            var p=f.Hub("Prop",default);
            var foot=q+x*1.476f*s;
            p.Animate=(part,t)=>{
                float u=Ease(t,1.156f+s*.092f,1.557f);
                part.Node.Position=foot-SZ*(2.841f*(1-Ease(t,.268f,.594f))+Ease(t,1.786f,2.353f)*.912f);
                Seat(part,t,.207f,.313f,1.924f,2.292f,new Basis(face,-s*u*1.393f));
            };
            On(f.Limb("Post",default,SZ*2.536f,.261f,PitTimber,Surface.Bark),p);
            On(f.Limb("Braces",SZ*1.748f,SZ*2.516f-x*s*.73f,.169f,BrassLug,Surface.Bark),p);
            On(f.Limb("Cap",SZ*2.35f,SZ*2.612f,.367f,LionGold,Surface.Bronze),p);
            Slivers(f,foot+SZ*1.277f,SZ,1.27f,7,BrassLug,1.18f+s*.092f);
        }
        for(int i=0;i<12;i++){
            int k=i,j=k%4;
            var a=q+x*(j-1.5f)*.977f+SZ*(2.842f+.514f*(k/4))-face*.36f;
            var rock=f.Hub("Roof",default);
            rock.Animate=(p,t)=>{
                float buckle=Ease(t,1.017f+j*.088f,1.479f)*(.142f+.107f*(3-j));
                float u=Ease(t,1.36f+.023f*(k/4),1.604f+.009f*(k/4));
                float clear=Ease(t,1.614f,2.136f+k%3*.086f);
                var land=q+x*(j-1.5f)*.794f+SZ*(.318f+.417f*(k/4));
                var loose=q+SX.Rotated(SZ,k*2.399f)*(1.273f+.316f*(k%4))+SZ*.162f;
                p.Node.Position=(a-SZ*buckle).Lerp(land,u).Lerp(loose,clear)+SZ*Crest(clear)*.601f-SZ*Ease(t,2.219f,2.597f);
                Seat(p,t,.391f+k*.021f,.613f+k*.021f,2.287f,2.645f,new Basis(face,buckle*.67f+clear*(k%5+1)));
            };
            On(f.Add("Stone",Shape.BevelBlock,default,.974f,.612f,k%3==0?SteelBlue:PitStone,Surface.Runestone),rock);
            On(f.Limb("Ore",face*.313f-x*.332f-SZ*.131f,face*.313f+x*.234f+SZ*.121f,.063f,k%3==0?SeamGold:BrassLug,Surface.Mint),rock);
        }
        Brief(f.Light("Lamp",q+SZ*2.353f+face*.578f,2.241f,SeamGold,Surface.Corona,.756f),.44f,1.092f);
        HcBurst(c,HcWorld(m),1.6f,4.488f,13);
        Brief(f.Light("Dust",q+SZ*.669f,4.437f,BrassLug,Surface.Smoke,.872f),1.592f,1.126f);
        return c.Contact;
    }

    float OreSeam(Casting c)
    {
        c.Beats(.832f,1.247f,1.794f,2.913f);
        var f=DrillFloor(c,2.913f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var q=HcFoot(c,m);var a=HcFoot(c,c.Who.Id);var d=W(K9Dir(c));
        Vector3 Vein(int j)=>a.Lerp(q,j/16f)+SZ*.122f+x*((j==0||j==16)?0:j%2==0?.414f:-.417f);
        for(int j=0;j<16;j++){
            var start=Vein(j);var stop=Vein(j+1);
            HcGrow(f.Limb("Fault",start,stop,.307f,DeepSea,Surface.Runestone),.028f*j,.088f,2.844f-j*.043f);
            HcGrow(f.Limb("Mica",start+SZ*.114f,stop+SZ*.114f,.14f,MoonIce,Surface.Mint),.042f+.028f*j,.067f,2.801f-j*.043f);
        }
        Brief(f.Floor("Split",q+SZ*.083f,6.113f,DeepSea,Surface.Smoke,.862f),.327f,2.421f,.246f);
        foreach(int side in new[]{-1,1})for(int i=-2;i<=2;i++){
            int j=i;var block=f.Hub("Jaw",default);
            var h=1.377f+.676f*MathF.Cos(i*2.8f);
            block.Animate=(p,t)=>{
                float up=Ease(t,.429f+j*.047f,.896f+j*.047f)*(1-Ease(t,1.879f+j*.058f,2.291f+j*.058f));
                float gap=1.547f+1.015f*Ease(t,.845f,1.299f)-1.987f*Ease(t,1.316f,1.603f)+.462f*Ease(t,1.672f,1.927f);
                p.Node.Position=q+x*gap*side+face*j*.502f-SZ*(1-up)*2.727f;
                p.Node.Basis=new Basis(face,side*.174f*up);
            };
            On(f.Ovoid("Shale",SZ*h*.461f,SZ,.873f,h,PitStone,Surface.Runestone),block);
            On(f.Limb("Tooth",SZ*h*.589f,SZ*(h+.391f)-x*side*.694f,.707f,j%2==0?MoonIce:SteelBlue,Surface.Runestone,kind:Shape.Cone),block);
            On(f.Limb("Edge",SZ*h*.728f+face*.264f,SZ*(h+.367f)-x*side*.691f,.1f,WhiteEdge,Surface.Mint),block);
        }
        HcBurst(c,HcWorld(m),1.6f,4.427f,12);
        Slivers(f,q+SZ*1.354f,d,2.637f,17,MoonIce,1.612f);
        return c.Contact;
    }

    float LostAxle(Casting c)
    {
        c.Beats(.657f,.904f,1.796f,2.952f);
        var f=DrillFloor(c,2.952f);int m=c.Marks[0];
        var d=W(K9Dir(c));var side=SZ.Cross(d);var face=HcCam(c);
        var a=HcFoot(c,c.Who.Id)+d*2.441f;var b=HcFoot(c,m)-d*.916f;
        Vector3 Track(float r)=>a.Lerp(b,r)+SZ*(.091f+1.042f*(1-r));
        Brief(f.Floor("Mouth",a+SZ*.089f,4.268f,PitStone,Surface.Smoke,.943f),.019f,2.774f,.134f);
        Brief(f.Floor("Crash",b+SZ*.086f,5.387f,PitStone,Surface.Smoke,.905f),1.369f,1.567f,.344f);
        DenTrail(f,HcChest(c,c.Who.Id),a+SZ*.415f,SZ*.542f,SeamGold,.018f,.209f);
        for(int i=0;i<10;i++){
            float r=i*.1f;
            var bridge=K9Rise(f,"Span",Track(r),1.557f,.074f+r*.476f,.262f,1.972f+.415f*(1-r),.247f);
            On(f.Limb("Sleeper",Track(r)-side*.921f,Track(r)+side*.921f,.176f,PitTimber,Surface.Bark),bridge);
            foreach(int j in new[]{-1,1}){
                var p=side*j*.632f+SZ*.147f;
                On(f.Limb("Rail",Track(r)+p,Track(r+.1f)+p,.123f,SteelBlue,Surface.Bronze),bridge);
                On(f.Limb("Brace",Track(r)+p,Track(r)+p-SZ*1.381f,.133f,BrassLug,Surface.Bark),bridge);
            }
        }
        Vector3 Cart(float t){
            float u=Math.Clamp((t-.769f)/.831f,0,1);
            return Track(u*u)+SZ*(.691f-4.718f*(1-Ease(t,.223f,.631f))+.058f*MathF.Sin(u*41));
        }
        var trolley=f.Hub("Trolley",default);
        trolley.Animate=(p,t)=>{
            p.Node.Position=Cart(t)-SZ*Ease(t,1.625f,2.121f)*2.907f;
            p.Node.Basis=new Basis(side,.149f+Ease(t,1.576f,1.925f)*1.286f);
        };
        On(f.Add("Box",Shape.BevelBlock,SZ*.629f,2.104f,1.34f,RedWool,Surface.Plank,new(0,0,Mathf.RadToDeg(MathF.Atan2(d.Y,d.X)))),trolley);
        foreach(int corner in new[]{1,-1}){
            var edge=d*corner*.96f+face*.685f;
            On(f.Limb("Corner",edge,edge+SZ*1.249f,.147f,LionGold,Surface.Bronze),trolley);
        }
        for(int j=0;j<=2;j++)
            On(f.Limb("Band",SZ*(.128f+j*.533f)-d*.931f+face*.762f,SZ*(.128f+j*.533f)+d*.931f+face*.762f,.136f,SeamGold,Surface.Bronze),trolley);
        On(f.Limb("Handle",-d*.966f,-d*1.281f+SZ*2.331f,.137f,PitTimber,Surface.Bark),trolley);
        On(f.Limb("Arm",-d*1.269f+SZ*2.259f,-d*.279f+SZ*2.259f,.124f,GuardSteel,Surface.Bronze),trolley);
        var top=-d*.352f+SZ*2.263f;
        var lamp=On(f.Hub("Lamp",top),trolley);
        lamp.Hinge=side;lamp.Turn.AddRange([(0,0),(.611f,-31),(.871f,12),(1.461f,55),(1.65f,-51)]);
        On(f.Limb("Chain",top,top-SZ*.49f,.071f,LionGold,Surface.Bronze),lamp);
        On(f.Ovoid("Glass",top-SZ*.485f,SZ,.447f,.616f,SeamGold,Surface.Mint),lamp);
        On(f.Light("Oil",top-SZ*.536f,1.611f,SeamGold,Surface.Corona,.823f),lamp);
        foreach(int j in new[]{-1,1}){
            var wh=f.Hub("Wheel",default);
            var axle=face*.863f+d*j*.681f;
            wh.Animate=(p,t)=>{
                float u=Ease(t,1.594f,2.527f);
                var end=b+side*j*1.926f-d*1.621f+SZ*.283f;
                p.Node.Position=(Cart(t)+axle).Lerp(end,u)+SZ*MathF.Abs(MathF.Sin(u*MathF.PI*2))*(1-u)*2.688f;
                Seat(p,t,.167f,.336f,2.302f,2.631f,new Basis(face,16*t*Ease(t,.69f,1.464f)));
            };
            var rim=On(f.Add("Rim",Shape.Torus,default,1.181f,1.181f,GuardSteel,Surface.Bronze,Aim(face)),wh);
            rim.Thickness=.254f;
            for(int k=0;k<3;k++){
                var v=SZ.Rotated(face,k*1.047f)*.547f;
                On(f.Limb("Spoke",-v,v,.117f,SeamGold,Surface.Bronze),wh);
            }
        }
        HcBurst(c,HcWorld(m),1.6f,4.16f,9);
        Slivers(f,b+SZ*.671f,d,2.926f,15,BrassLug,1.606f,.327f);
        Brief(f.Light("Sawdust",b+SZ*.671f,4.272f,CandleFat,Surface.Smoke,.861f),1.684f,.957f);
        return c.Contact;
    }

    float Votive(Casting c)
    {
        c.Beats(.67f,1.156f,1.762f,2.914f);
        var f=DrillFloor(c,2.914f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var foot=HcFoot(c,m)-x*1.511f+face*.273f;
        var crown=HcCrown(c,m)+SZ*.948f;
        DenTrail(f,HcChest(c,c.Who.Id),foot+SZ*.238f,SZ*1.315f,LionGold,.018f,.427f,1.22f);
        Brief(f.Floor("Wax",foot+SZ*.084f,2.526f,CandleFat,Surface.Stud,.819f),.337f,2.254f,.129f);
        var stub=f.Hub("Stub",foot);
        stub.Animate=(p,t)=>{
            float k=1-.978f*Ease(t,.793f,1.833f);
            Seat(p,t,.369f,.583f,1.744f,1.945f,Basis.FromScale(new(1,1,k)));
        };
        On(f.Limb("Tallow",foot,foot+SZ*1.254f,.891f,CandleFat,Surface.Ivory),stub);
        On(f.Limb("Bend",foot+SZ*1.172f,foot+SZ*1.562f+x*.187f,.11f,GuardSteel,Surface.Bark),stub);
        var fire=f.Light("Flame",foot,1.81f,LionGold,Surface.Flame,.95f);
        Brief(fire,.547f,1.169f,.031f);
        fire.Animate=(p,u)=>p.Node.Position=foot+x*.183f+SZ*(1.891f-1.492f*Ease(u,.246f,1.112f));
        foreach(int side in new[]{1,-1}){
            var edge=crown+x*side*.815f;
            var route=new[]{foot+SZ*.277f,crown-SZ*.928f,edge-SZ*.262f,edge+SZ*.597f,crown+SZ*.906f};
            Scored(f,"Wax channel",route,.181f,CandleFat,.846f,.747f,1.046f,Surface.Ivory);
            for(int j=0;j<4;j++)DenTrail(f,route[j],route[j+1],SZ*.074f,SeamGold,.855f+.181f*j,.184f,.621f);
        }
        Brief(f.Light("Kindle",crown,3.256f,MoonIce,Surface.Corona,.941f),1.547f,.619f);
        Brief(f.Light("Smoke",foot+SZ*.437f,1.76f,PitStone,Surface.Smoke,.684f),1.652f,.634f).Travel=SZ*.953f;
        DenTrail(f,foot+SZ*.318f,crown,SZ*.511f,LionGold,1.759f,.483f,.838f);
        return c.Contact;
    }

    float ClaimStamp(Casting c)
    {
        c.Beats(.893f,1.295f,1.775f,2.941f);
        var f=DrillFloor(c,2.941f);int m=c.Marks[0];int who=c.Who.Id;
        var face=HcCam(c);var x=SZ.Cross(face);var q=HcFoot(c,m)+face*.374f;
        DenTrail(f,HcChest(c,m),HcChest(c,who),SZ*.738f,MoonRed,.161f,.37f,1.43f);
        FuryReaction(c,who,.531f,.058f);
        Brief(f.Light("Hit",HcChest(c,who),2.971f,MoonRed,Surface.Starburst,.927f),.503f,.264f);
        DenTrail(f,HcChest(c,who),q+SZ*1.983f,SZ*1.49f,MoonViolet,.589f,.381f,1.251f);
        Brief(f.Floor("Gravel",q+SZ*.089f,4.436f,PitStone,Surface.Stud,.864f),.717f,2.181f,.164f);
        var boot=f.Hub("Boot",default);
        boot.Animate=(p,t)=>{
            float drop=Ease(t,1.264f,1.546f);float curl=Ease(t,1.791f,2.251f);
            p.Node.Position=q-x*.651f+SZ*(2.076f-1.739f*drop+1.347f*curl);
            Seat(p,t,.836f,1.114f,2.094f,2.412f,new Basis(face,.512f*(1-Ease(t,1.492f,1.618f))-.736f*curl));
        };
        On(f.Limb("Leather",default,SZ*1.697f,1.163f,new Color("552e24"),Surface.Runestone),boot);
        On(f.Ovoid("Toe",x*.746f+SZ*.377f,x,1.223f,2.779f,new Color("7b3924"),Surface.Runestone),boot);
        On(f.Limb("Sole",-x*.539f,x*2.221f,.456f,GuardSteel,Surface.Bark),boot);
        On(f.Limb("Strap",SZ*.751f,SZ*1.074f,1.213f,GuardSteel,Surface.Ivory),boot);
        On(f.Add("Buckle",Shape.BevelBlock,SZ*.879f+face*.611f,.417f,.372f,LionGold,Surface.Bronze),boot);
        On(f.Ovoid("Cuff",SZ*1.691f,SZ,1.428f,.381f,RedWool,Surface.Bark),boot);
        for(int j=0;j<6;j++){
            var p=x*(j*.438f-.25f);
            On(f.Ovoid("Stud",p+face*.352f-SZ*.076f,SZ,.266f,.298f,SeamGold,Surface.Bronze),boot);
            HcGrow(f.Limb("Print",q+p-x*.626f-face*.411f+SZ*.123f,q+p-x*.626f+face*.411f+SZ*.123f,.214f,MoonViolet,Surface.Mint),1.599f+j*.023f,.046f,2.836f,.326f);
        }
        HcBurst(c,HcWorld(m),1.6f,3.581f,11);
        Slivers(f,q+SZ*.171f,x,2.326f,14,PitTimber,1.611f,.273f);
        Brief(f.Light("Release",q+SZ*.938f,3.251f,MoonViolet,Surface.Smoke,.962f),1.942f,.674f);
        return c.Contact;
    }
}
