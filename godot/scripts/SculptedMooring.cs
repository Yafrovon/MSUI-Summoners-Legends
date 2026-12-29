using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    float Mooring(Casting c,string drawing)
    {
        float hit=c.Contact,start=hit-1.44f;
        c.Beats(start+.38f,hit-.7f,hit+.15f,hit+.96f);
        var f=c.Stage(start,c.Centre);
        var (hand,d,left)=HcFrame(c);
        var near=HcCam(c);var side=SZ.Cross(near);
        var centre=HcChest(c,c.Marks[0]);
        var pitch=new Color("122538");var rope=new Color("ffa239");var spray=new Color("96fffc");
        var sea=new Color("0c5173");var crest=new Color("28bbcc");
        var foot=W(c.Source-c.Centre);
        // The draw comes from the giant's feet. Split the bow wave into
        // opposing breakers, with an open lane between them for the target.
        f.Tone=null;
        GiantLens(c,true);
        Abyss(c,f,near,side);
        var charge=c.Stage(0,c.Centre);
        charge.Tone=null;
        HcCharge(charge,c,hand,sea,spray,start+.41f);
        // Draw the first links out of the earth in a rising spiral. The
        // free end pours through the fist into the outbound cable.
        for(int j=0;j<16;j++){
            float u=j/16f;
            var axis=charge.Hub("Weighing chain",Vector3.Zero);
            var across=j%2==0?SX:SY;
            var pathLink=Enumerable.Range(0,13).Select(i=>SZ*(.287f*MathF.Cos(i*MathF.Tau/12))
                +across*(.132f*MathF.Sin(i*MathF.Tau/12))).ToArray();
            Forged(charge,axis,"Brass eye",pathLink,SZ.Cross(across),'J',.064f,j%3==0?rope:pitch,Surface.Bronze);
            Vector3 Spool(float x,float t){
                float radius=1.31f-.47f*x;
                var v=near.Rotated(SZ,4.94f*x+2.52f*t);
                var pos=foot+radius*v+SZ*(.23f+2.36f*x);
                return pos.Lerp(hand,Mathf.SmoothStep(.64f,1.18f,t+x*.15f));
            }
            axis.Animate=(p,t)=>{
                float size=Mathf.SmoothStep(.09f,.29f,t-u*.32f)*(1-Mathf.SmoothStep(.83f,1.17f,t+u*.14f));
                p.Node.Position=Spool(u,t);
                var tangent=Spool(u+.02f,t)-Spool(u-.02f,t);
                p.Node.Basis=(tangent.LengthSquared()<.00001f?Basis.Identity:HcTurnTo(SZ,tangent)).Scaled(Vector3.One*Math.Max(.001f,size));
            };
        }
        var heart=charge.Hub("Burning link",hand+near*.29f);
        HcLamp(heart,c,rope,4.12f,3.71f,.43f,1.18f);
        var spark=Brief(charge.Light("Flash at release",heart.Origin,1.62f,rope,Surface.Plasma,.96f),.58f,.66f,.14f);
        spark.Sparks=(rope,23,1.36f,1.27f);
        Brief(f.Floor("Rip current",foot+SZ*.14f,5.21f,crest,Surface.Wave,1.1f),0,.97f,.24f);
        for(int sign=-1;sign<=1;sign+=2){
            var outboard=side*sign;
            var hull=foot+d*.41f;
            var rim=outboard*2.44f+near*.39f;
            var swell=f.Hub("Bow wave",Vector3.Zero);
            float lag=sign<0?0:.07f;
            swell.Animate=(p,t)=>{
                float u=Math.Clamp((t-.23f-lag)/.91f,0,1);
                float curl=Math.Clamp((t-1.08f-lag)/(.36f-lag),0,1);
                float crash=curl*curl;
                float sink=Mathf.SmoothStep(.91f,1.26f,t);
                var flank=left*(sign*1.34f*MathF.Sin(MathF.PI*u));
                p.Node.Position=hull.Lerp(rim,u)+flank-outboard*(crash*1.19f)-SZ*(sink*3.5f);
                float width=Math.Clamp((t-.21f-lag)/.35f,.001f,1);
                float height=width*(.22f+.17f*u-.23f*crash);
                p.Node.Basis=new Basis(near,sign*.59f*crash).Scaled(new Vector3(width,width,height));
            };
            // A convex dark back and a translucent-looking lip. The separate
            // ribs fold at different heights, leaving a hollow under the crest.
            for(int j=0;j<7;j++){
                float v=(j-3)/3f;
                var offset=near*v*1.21f+outboard*(v*v*.29f);
                float h=2.73f-.86f*v*v+.29f*MathF.Sin(4*j+sign);
                Vector3[] curl=[
                    offset+outboard*.58f-SZ*.37f,
                    offset+outboard*.43f+SZ*.52f,
                    offset+outboard*.53f+SZ*(h*.71f),
                    offset+outboard*.12f+SZ*h,
                    offset-outboard*.64f+SZ*(h+.18f),
                    offset-outboard*1.06f+SZ*(h-.38f)];
                Forged(f,swell,"Undertow",curl,near,'V',.56f,sea.Lerp(crest,.063f*j),Surface.Mint);
                Forged(f,swell,"Curl",curl.Skip(2).Select(x=>x+near*.17f+SZ*.12f).ToArray(),
                    near,'J',.236f,crest.Lerp(spray,.11f*(j%4)),Surface.Ivory);
                Forged(f,swell,"Whitecap",curl.Skip(3).Select(x=>x+near*.27f+SZ*.24f).ToArray(),
                    near,'Q',.18f,spray,Surface.Plain);
                var plume=On(f.Ovoid("Sea froth",curl[4]+SZ*.23f,outboard,.263f,.71f,spray,Surface.Ivory),swell);
                plume.Travel=SZ*.2f;
                plume.Sparks=(spray,13,.67f,1.17f);
            }
            for(int j=0;j<12;j++){
                float u=(j+.5f)/12;
                var at=hull.Lerp(rim,u)+left*(sign*1.34f*MathF.Sin(MathF.PI*u))+SZ*.12f;
                float atTime=.24f+lag+u*.91f;
                var wash=f.Floor("Wash",at,2.49f+u,sea,Surface.Smoke,.52f);
                wash.Travel=-d*.74f;
                Brief(wash,atTime,.78f,.31f);
                var eddy=f.Streak("Surface shear",at-d*1.36f+outboard*.46f,at+SZ*.19f,.78f,
                    j%3==0?spray:crest,.87f);
                eddy.Travel=outboard*.49f-d*.65f;
                Brief(eddy,atTime,.54f,.4f);
            }
        }
        Brief(f.Floor("Tide pool",SZ*.11f,6.18f,sea,Surface.Accretion,1.16f),.82f,1.49f,.33f);
        Brief(f.Floor("Spilling crest",SZ*.19f,7.51f,spray,Surface.Wave,1.36f),1.39f,.86f,.31f);
        var path=HcBend(hand,centre+near*.58f,left*1.23f+SZ*.71f);
        var knot=HcRide(f,"Heaving knot",path,0,.52f,.72f);
        DrawForms(f,knot,drawing,near,side,pitch,rope,spray,.39f,1.16f,1.37f,.81f);
        HcLamp(knot,c,spray,3.2f,1.7f,.38f,1.55f);
        HcWake(f,"Salt mist",path,.52f,.72f,18,.46f,spray,pitch);
        // A bowed line under its own weight. Its slack is drawn in before
        // tension peaks, then the loose end whips home.
        Vector3 Line(float t,float u){
            float eased=Math.Clamp((t-.52f)/.72f,0,1);
            float taut=Math.Clamp((t-1.11f)/.31f,0,1);
            float back=Math.Clamp((t-1.51f)/.38f,0,1);
            var end=path(eased);
            var pos=(hand-d*.58f).Lerp(end,u*(1-back));
            return pos+MathF.Sin(u*MathF.PI)*(1-taut)*eased*(left*.84f-SZ*.76f)
                +SZ*(.52f*MathF.Sin(back*MathF.PI)*u);
        }
        for(int i=0;i<19;i++){
            float u=i/19f,v=(i+1)/19f;
            var axle=f.Hub("Cable",Vector3.Zero);
            var cross=i%2==0?SX:SY;
            var loop=Enumerable.Range(0,13).Select(k=>SZ*(.5f+.681f*MathF.Cos(k*MathF.Tau/12))+cross*(.285f*MathF.Sin(k*MathF.Tau/12))).ToArray();
            Forged(f,axle,"Fire iron",loop,SZ.Cross(cross),'J',.097f,i%2==0?rope:pitch,Surface.Bronze);
            Brief(axle,.54f,1.34f);
            axle.Animate=(p,t)=>{
                var a=Line(t+.54f,u);var delta=Line(t+.54f,v)-a;
                p.Node.Position=a;
                float len=delta.Length();
                p.Node.Basis=len<.001f?Basis.Identity.Scaled(Vector3.One*.001f):
                    HcTurnTo(SZ,delta/len).ScaledLocal(new(Math.Min(.82f,len*1.64f),Math.Min(.82f,len*1.64f),len));
            };
        }
        var binding=f.Hub("Running hitch",centre);
        binding.Animate=(p,t)=>{
            float snap=Math.Clamp((t-1.16f)/.284f,0,1);
            float size=1.55f-.89f*snap*snap;
            p.Node.Basis=Basis.Identity.Scaled(new Vector3(size,size,1));
            p.Node.Position-=d*.34f*MathF.Sin(Math.Clamp((t-1.36f)/.39f,0,1)*MathF.PI);
        };
        Vector3 Coil(int i)=>centre+side*(.95f*MathF.Cos(i*.44f))+near*(.95f*MathF.Sin(i*.44f))+SZ*(i*.022f-.35f);
        for(int i=0;i<32;i++){
            float at=.87f+i*.012f;
            var link=On(f.Limb("Cable lock",Coil(i),Coil(i+1),.205f,i%4==0?pitch:rope,Surface.Bronze),binding);
            HcGrow(link,at,.076f,2.26f);
        }
        for(int i=0;i<52;i++){
            var r=side.Rotated(SZ,i*2.4f);
            float at=1.37f+.031f*(i%5),range=1.45f+.38f*(i%7);
            float height=.69f+.31f*(i%6);
            var bead=f.Ovoid("Spindrift",r*.54f+SZ*.48f,r+SZ,.065f+.028f*(i%4),.22f+.056f*(i%5),
                i%3==0?crest:spray,Surface.Ivory);
            Arc(bead,bead.Origin,r*range+SZ*.07f,height);
            bead.SpinDegreesPerSecond=221;
            Brief(bead,at,.38f+.167f*height);
        }
        Brief(f.Light("Tempering flash",centre+near*.82f,4.71f,rope,Surface.Starburst,1.44f),1.42f,.31f);
        HcLamp(f.Hub("Furnace",centre+near*.7f),c,rope,5.6f,4.1f,1.32f,1.71f);
        HcBurst(c,c.Centre+Vector3.Up,hit,1.61f,17);
        return start+.52f;
    }

    float MudTrap(Casting c,string drawing)
    {
        float hit=c.Contact,start=hit-1.33f;
        c.Beats(start+.33f,hit-.54f,hit+.19f,hit+.99f);
        var f=c.Stage(start,c.Centre);
        var dark=Rgb(.114f,.071f,.041f);var peat=Rgb(.56f,.31f,.094f);var gas=Rgb(.76f,.89f,.47f);
        f.Tone=null;
        var (snout,_,_)=HcFrame(c);
        HcWake(f,"Swamp gas",HcBend(snout,SZ*.16f,SZ*.52f),0,.39f,19,.82f,gas,dark);
        Ground(f,Vector3.Zero,4.55f,dark,peat,false,2.48f);
        for(int j=0;j<10;j++){
            var dir=HcCam(c).Rotated(SZ,j*Mathf.Tau/10);
            float h=1.23f-.62f*dir.Dot(HcCam(c));
            var at=dir*1.18f;
            var plug=K9Rise(f,"Surging clay",at,h+.59f,.43f+j*.055f,.32f,1.69f+j*.023f,.38f);
            Forged(f,plug,"Wet peat",[dir*.32f-SZ*.25f,SZ*.31f,-dir*.26f+SZ*h*.74f,-dir*.67f+SZ*h],
                SZ.Cross(dir),'J',.36f,peat.Lerp(dark,(j%4)*.19f),Surface.Bark);
            var film=Brief(On(f.Light("Bog bubbles",at-dir*.49f+SZ*h,1.08f,gas,Surface.Spark,.81f),plug),.83f+j*.047f,.48f,.16f);
            film.Sparks=(gas,9,.82f,.56f);
        }
        var trap=f.Hub("Sinking bog",SZ*.21f);
        trap.Animate=(p,t)=>{
            float sink=Math.Clamp((t-.78f)/.54f,0,1);
            var flatten=new Basis(SX,MathF.PI*.5f);
            p.Node.Basis=new Basis(SZ,-1.53f*sink)*flatten.Scaled(new Vector3(1.16f-.44f*sink,1.16f-.44f*sink,.46f));
        };
        DrawForms(f,trap,drawing,SY,SX,dark,peat,gas,.78f,1.33f,2.15f,.99f);
        for(int i=0;i<18;i++){
            float angle=i*2.39f;
            var r=SX*MathF.Cos(angle)+SY*MathF.Sin(angle);
            var lip=r*1.18f+SZ*.19f;
            var mud=f.Ovoid("Sod",lip,SZ,.42f,.318f,peat.Lerp(dark,.16f*(i%5)),Surface.Masonry);
            mud.Travel=-r*.71f;
            Brief(mud,.63f+i*.028f,1.07f,.23f);
            var sap=f.Ovoid("Mud spatter",r*.46f+SZ*.32f,SZ,.149f,.234f,dark,Surface.Bark);
            Arc(sap,sap.Origin,r*(1.13f+i%4*.151f)+SZ*.14f,.41f+.18f*(i%3));
            Brief(sap,1.29f+.021f*(i%4),.59f);
        }
        Brief(f.Floor("Snared",SZ*.17f,2.67f,gas,Surface.Web,.68f),1.31f,.76f,.22f);
        HcLamp(f.Hub("Bog light",SZ*.39f),c,gas,3.61f,2.06f,1.13f,1.81f);
        return start+.64f;
    }
}
