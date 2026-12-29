using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record AlpineOutcome(int Source,int Friend,bool Success,int EnemyBar,bool Awakened);
    public AlpineOutcome? AlpineStudy;

    float HookClaws(Casting c)
    {
        c.Beats(.341f,.504f,.88f,1.61f);
        int m=c.Marks[0];
        var cold=new Color("a9f7ff");var horn=new Color("d6934b");var shade=new Color("285689");
        var d=K9Dir(c);var side=d.Cross(Vector3.Up);var to=HcWorld(m);
        var claw=QuarryGrip(c,1.69f,(t,hand)=>{
            var fan=hand+side*1.46f+Vector3.Up*.81f+d*.84f;
            var follow=hand-side*1.46f+d*.87f;
            return fan.Lerp(to,Ease(t,.504f,.778f)).Lerp(follow,Ease(t,.78f,.975f));
        });
        claw.Tone=null;
        var mist=Brief(claw.Light("Rime",SZ*.14f,2.4f,cold,Surface.Smoke,.93f),.015f,.57f);
        mist.Sparks=(cold,19,1.47f,.93f);
        for(int i=0;i<4;i++){
            var o=SY*((i-1.5f)*.33f);
            var scale=claw.Hub("Hook",o);
            scale.Sizes.AddRange([(0,.001f),(.073f+.026f*i,.001f),(.341f,1),(.778f,1),(.973f,.001f)]);
            var joint=o+SZ*(1.04f+.121f*MathF.Sin(i*1.12f));
            On(claw.Limb("Horn",o,joint,.286f,horn,Surface.Ivory),scale);
            Forged(claw,scale,"Ice nail",[joint-o,joint-o+SZ*.43f-SX*.14f,joint-o+SZ*.56f-SX*.651f],SY,'V',.184f,cold,Surface.Mint);
            On(claw.Ovoid("Blue joint",joint,SZ,.36f,.193f,shade,Surface.Runestone),scale);
        }
        Brief(claw.Light("Thaw",SZ*.34f,1.78f,cold,Surface.Spark,.94f),.777f,.397f);
        var f=c.Stage(0,c.Centre,0,1/BasicScale);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,m)+face*.54f;
        for(int i=0;i<4;i++){
            var q=p+SZ*(i-1.5f)*.229f;
            Brief(f.Streak("Rake",q-x*.76f+SZ*.31f,q+x*1.08f-SZ*.47f,.34f,cold,.93f),.737f+i*.007f,.243f);
        }
        Slivers(f,p,x,1.28f,11,cold,.779f,.173f);
        HcBurst(c,to,.78f,1.14f,5);
        return .504f;
    }

    float HornWatch(Casting c)
    {
        c.Beats(.711f,.879f,1.18f,2.23f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var dark=new Color("3c3943");var slate=new Color("7f8796");var horn=new Color("cb8839");var rim=new Color("fff1c5");
        var d=c.Facing.Normalized();
        var baseAt=W(K9Open(c.Centre+d*2.44f,1.06f,d)-c.Centre);
        Ground(f,baseAt,3.86f,dark,rim,false,2.23f);
        f.Lasts(2.23f);
        var start=HcChest(c,c.Who.Id);
        HcWake(f,"Breath",HcBend(start,baseAt,SZ*.73f),.034f,.296f,11,.98f,rim,slate);
        for(int i=0;i<13;i++){
            float phi=i*2.37f;
            var chip=Brief(f.Add("Loose stone",Shape.BevelBlock,baseAt,.191f,.123f,slate,Surface.Masonry),.078f+i*.013f,.54f);
            for(int j=0;j<=9;j++){
                float u=j/9f;
                chip.Path.Add(baseAt+new Vector3(MathF.Cos(phi+u*4),MathF.Sin(phi+u*4),0)*(1.4f-.91f*u)+SZ*(.64f*Crest(u)-.19f+.45f*u));
            }
        }
        for(int i=0;i<5;i++){
            var at=baseAt+x*(.047f*(i%2==0?-1:1))+SZ*(.183f+.344f*i);
            var lift=K9Rise(f,"Cairn",at,2.12f,.27f+.047f*i,.247f,1.31f+.037f*i,.347f);
            var rock=On(f.Ovoid("Granite",at,SZ,1.87f-.224f*i,.536f,1==i%2?slate:dark,Surface.Runestone),lift);
            rock.Hinge=face;rock.Turn.AddRange([(0,i%2==0?12:-8),(.683f,i%2==0?4:-4)]);
            On(f.Ovoid("Binding",at+SZ*.154f,SZ,1.498f-.19f*i,.107f,horn,Surface.Bronze),lift);
        }
        var high=baseAt+SZ*1.746f;
        var pair=K9Rise(f,"Ram horns",high,3.86f,.273f,.454f,1.478f,.421f);
        foreach(int i in new[]{-1,1}){
            Vector3 P(int j){
                float a=j*.641f-1.54f;
                return high+x*i*(.61f+.774f*MathF.Cos(a))+SZ*(.696f+.748f*MathF.Sin(a));
            }
            for(int j=0;j<7;j++){
                var v=P(j);var next=P(j+1);
                On(f.Limb("Ram",v,next,.392f-.036f*j,horn,Surface.Ivory,kind:j==6?Shape.Cone:Shape.Cylinder),pair);
                On(f.Ovoid("Rib",v,next-v,.435f-.038f*j,.133f,rim,Surface.Bronze),pair);
            }
        }
        Brief(f.Light("Knock",high,2.49f,rim,Surface.Starburst,.95f),.838f,.294f);
        foreach(int m in c.Marks){
            var target=HcChest(c,m)+face*(m==c.Who.Id?1.37f:.87f)+SZ*.461f;
            HcWake(f,"Brace",HcLob(high,target,.264f),.879f,.171f,8,.713f,rim,horn);
            var plate=Brief(f.Add("Guard plate",Shape.Cylinder,target,1.81f,.134f,horn,Surface.Plasma,Aim(face),.86f),1.029f,.741f,.27f);
            plate.Segments=6;
            for(int j=-1;j<=1;j++)
                Brief(f.Streak("Brace",target+x*.302f*j-SZ*.51f,target+x*.302f*j+SZ*.51f,.364f,rim,.97f),1.047f,.846f,.79f);
            if(AlpineStudy?.Awakened==true)
                Brief(f.Ovoid("Extra shield",HcChest(c,m),SZ,2.41f,2.81f,rim,Surface.Plasma,.255f),1.06f,1.087f,.44f);
        }
        return .711f;
    }

    float SnowHowl(Casting c)
    {
        c.Beats(.414f,.55f,1.17f,2.1f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var pale=new Color("f3ffff");var ice=new Color("80dffe");var blue=new Color("3b7094");
        var mouth=SpMouth(c)+face*.32f;
        var breath=mouth+W(c.Facing)*.74f+SZ*.34f;
        var puff=Brief(f.Light("Breath",mouth,2.96f,ice,Surface.Smoke,.96f),.067f,.714f);
        puff.Travel=breath-mouth;puff.Sparks=(pale,24,1.39f,.96f);
        for(int j=0;j<3;j++){
            var ring=Brief(f.Add("Voice",Shape.Torus,mouth,.62f,.62f,pale,Surface.Plain,Aim(breath-mouth),.86f),.134f+.093f*j,.48f);
            ring.Thickness=.068f;ring.Travel=breath-mouth;ring.GrowTo=4.27f;
        }
        int lane=-1;
        foreach(int m in c.Marks){
            var to=HcChest(c,m)+face*.339f+SZ*.24f;
            var fall=HcBend(breath,to,x*lane*1.35f+SZ*(1.268f+.12f*lane));
            var star=HcRide(f,"Snow crystal",fall,0,.55f,.5f);
            star.Sizes.AddRange([(0,.001f),(.19f,.001f),(.414f,.98f),(1.05f,1.22f),(1.171f,.001f)]);
            HcSpin(star,(face+SZ*.42f).Normalized(),4.51f+lane);
            HcLamp(star,c,ice,4.41f,1.97f,.264f,1.174f);
            On(f.Ovoid("Seed",breath,face,.42f,.33f,blue,Surface.Mint),star);
            for(int j=0;j<6;j++){
                var dir=x.Rotated(face,Mathf.Tau*j/6);
                On(f.Limb("Arm",breath,breath+dir*.924f,.124f,ice,Surface.Mint),star);
                for(int i=-1;i<=1;i+=2)
                    On(f.Limb("Branch",breath+dir*.39f,breath+dir*.718f+face.Cross(dir)*i*.241f,.109f,pale,Surface.Ivory,kind:Shape.Cone),star);
            }
            HcWake(f,"Flurry",fall,.55f,.5f,7,.718f,pale,ice);
            Brief(f.Light("Lift",to,2.74f,pale,Surface.Spark,.93f),1.004f,.47f).Sparks=(ice,39,2.61f,1.32f);
            for(int j=0;j<8;j++){
                var r=x.Rotated(SZ,.785f*j);
                var hair=Brief(f.Limb("Ruff",to+r*.32f,to+r*.731f+SZ*.327f,.328f,pale,Surface.Ivory,kind:Shape.Cone),1.057f+j*.008f,.553f,.28f);
                hair.Travel=r*.717f+SZ*(.45f+.14f*(j%3));hair.GrowTo=.015f;
            }
            Brief(f.Floor("Advance",HcFoot(c,m)+SZ*.112f,AlpineStudy?.Awakened==true?3.39f:2.76f,pale,Surface.Wave,.93f),1.1f,.591f).GrowTo=.11f;
            lane++;
        }
        return .55f;
    }

    float DriftWall(Casting c)
    {
        c.Beats(.94f,1.27f,1.78f,2.84f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);var d=W(c.Facing).Normalized();
        var white=new Color("f4fdff");var ice=new Color("7eaecd");var amber=new Color("ffb051");
        var a=HcChest(c,c.Who.Id);
        Brief(f.Light("Throw",a+face*.34f,3.28f,white,Surface.Smoke,.97f),.052f,.751f).Sparks=(ice,38,2.7f,1.25f);
        var centres=c.Marks.Select(m=>HcFoot(c,m)+d*2.57f).ToArray();
        int index=0;
        foreach(int m in c.Marks){
            int i=index++;var p=centres[i];
            float go=.23f+.11f*i;
            var push=HcBend(a,p,SZ*1.39f);
            HcWake(f,"Front",push,.108f,go+.116f,11,1.54f,white,ice);
            var baseFx=c.Stage(go-.111f,c.Centre);baseFx.Tone=null;
            Ground(baseFx,p,3.81f,ice,white,false,2.8f-go);baseFx.Lasts(2.84f-go);
            Brief(f.Light("Loose powder",p+SZ*.38f,3.98f,white,Surface.Smoke,.97f),go,.877f);
            for(int j=0;j<3;j++){
                var q=p+SZ*(.326f+.617f*j)-d*(.077f*j);
                var row=K9Rise(f,"Packed block",q,2.571f,go+.089f*j,.291f,1.826f+.067f*(2-j)+.074f*i,.401f);
                for(int k=-1;k<=1;k++){
                    var origin=q+x.Rotated(SZ,-.39f)*(.821f*k+.121f*(j%2));
                    On(f.Add("Snow brick",Shape.BevelBlock,origin,1.02f,.686f,(k+j)%2==0?ice:white,Surface.Masonry,new(0,3*k,-18)),row);
                    On(f.Ovoid("Snowcap",origin+SZ*.299f,SZ,1.17f,.274f,white,Surface.Ivory),row);
                }
                if(j==2){
                    Slivers(f,q,x,1.24f,7,white,1.839f+.056f*i,.18f);
                    Brief(f.Light("Break",p+SZ*.73f,3.59f,white,Surface.Smoke,.96f),1.838f+.071f*i,.773f);
                }
            }
            if(i>0){
                var q=p.Lerp(centres[i-1],.5f);
                var column=K9Rise(f,"Ice buttress",q,3.22f,.716f,.443f,1.953f,.402f);
                On(f.Limb("Buttress",q-SZ*.64f,q+SZ*2.66f,1.06f,ice,Surface.Mint,kind:Shape.FacetedBlade),column);
                On(f.Streak("Edge",q+face*.19f,q+SZ*2.64f,.46f,white,.91f),column);
            }
            var chest=HcChest(c,m);
            HcWake(f,"Backlight",HcLob(p+SZ*1.81f,chest,.4f),1.27f,.33f,8,1.27f,white,ice);
            var glow=Brief(f.Light("Armor",chest+face*.63f,2.87f,amber,Surface.Starburst,.96f),1.556f,.553f);glow.Natural=true;
            var dome=Brief(f.Ovoid("Shield",chest,SZ,2.87f,3.33f,ice,Surface.Plasma,.52f),1.586f,1.193f,.71f);
            dome.UvScroll=new(.12f,.32f);
            for(int j=0;j<12;j++){
                var ray=SZ.Rotated(face,j*Mathf.Tau/12);
                var next=SZ.Rotated(face,(j+1)*Mathf.Tau/12);
                var centre=chest+face*.48f;
                var rim=Brief(f.Limb("Ward edge",centre+ray*1.49f,centre+next*1.49f,.094f,ice,Surface.Mint,.93f),1.618f,1.161f);
                rim.FadeIn=.167f;rim.Blend=Blend.Alpha;
            }
            Brief(f.Floor("Hold",HcFoot(c,m)+SZ*.118f,2.71f,white,Surface.Wave,.96f),1.602f,1.108f);
        }
        return .61f;
    }

    float GlacialHaul(Casting c)
    {
        c.Beats(.71f,.927f,1.82f,2.74f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);
        var d=W(K9Dir(c));var side=d.Cross(SZ);var face=HcCam(c);var x=SZ.Cross(face);
        var blue=new Color("387aaa");var bright=new Color("aeefff");var dark=new Color("203451");
        var origin=HcFoot(c,c.Who.Id)+d*1.43f;
        FurnaceShot(c,Places[m],6.74f,12.39f,.957f,.916f);
        bool frozen=AlpineStudy?.Success==true;
        for(int i=-1;i<=1;i+=2){
            var q=origin+side*.982f*i;
            var p=side*.581f*i;
            var course=HcBend(q,p,side*i*.477f);
            var dust=Brief(f.Light("Churn",q+SZ*.39f,2.71f,bright,Surface.Smoke,.94f),.028f,.746f);
            dust.Sparks=(bright,27,1.83f,.92f);
            for(int j=0;j<16;j++){
                float u=j/15f;
                var at=course(u)+SZ*.094f;
                float t=.297f+.706f*u;
                var rut=Brief(f.Floor("Skate",at,1.339f,blue,Surface.Fracture,.94f),t,1.937f-t+.16f*u);
                rut.SpinDegreesPerSecond=16*i;
                Brief(f.Streak("Scar",at-d*.5f,at+d*.49f,.366f,bright,.96f),t,1.916f-t);
            }
            var hub=HcRide(f,"Cuff",course,0,.927f,.673f);
            hub.Sizes.AddRange([(0,.001f),(.181f,.001f),(.71f,1),(1.628f,1),(1.903f,.001f)]);
            var baseAt=q+SZ*.54f;
            On(f.Limb("Runner",q-d*.92f+SZ*.13f,q+d*.86f+SZ*.13f,.223f,dark,Surface.Bronze),hub);
            Vector3 Cuff(float angle)=>baseAt+side*i*(MathF.Cos(angle)-.66f)+d*MathF.Sin(angle);
            var curve=Enumerable.Range(-4,9).Select(j=>Cuff(.377f*j)-q).ToArray();
            Forged(f,hub,"Cuff",curve,SZ,'J',.342f,blue,Surface.Mint);
            for(int j=-2;j<=2;j++){
                var r=Cuff(.49f*j);
                On(f.Limb("Clasp",r,r+SZ*(.638f-.06f*j),.25f,bright,Surface.Mint,kind:Shape.Cone),hub);
            }
            for(int j=1;j<=5;j++){
                var link=On(f.Add("Link",Shape.Torus,q-d*(.32f*j)+SZ*.223f,.464f,.464f,bright,Surface.Bronze,new(j%2*66,0,0)),hub);
                link.Thickness=.087f;
                link.Path.AddRange([link.Origin,link.Origin,link.Origin-d*(.16f*j)-SZ*.46f]);
                link.PathAt.AddRange([0,1.573f,1.863f]);
            }
            HcLamp(hub,c,blue,4.53f,2.06f,.213f,1.84f);
            Slivers(f,p+SZ*.339f,side*i,.917f,9,bright,1.61f,.17f);
        }
        HcBurst(c,Places[m]+Vector3.Up*.63f,1.6f,1.4f,7);
        Brief(f.Light("Lock",SZ*.84f,3.78f,bright,Surface.Starburst,.97f),1.547f,.437f);
        Brief(f.Floor("Melt",SZ*.069f,3.01f,blue,Surface.Fracture,.87f),1.474f,1.217f);
        if(frozen){
            Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up*.69f,c.Clock.Real(1.6f),c.K,c.Tone);
            for(int j=0;j<7;j++){
                var r=face.Rotated(SZ,.898f*j);
                var q=r*.54f;
                var ice=K9Rise(f,"Prison",q,2.83f,1.61f+.006f*j,.203f,2.167f,.256f);
                var high=q+SZ*(1.784f-.582f*face.Dot(r))+r*.33f;
                On(f.Limb("Ice",q-SZ*.23f,high,.837f,blue,Surface.Mint,kind:Shape.FacetedBlade),ice);
                On(f.Streak("Crack",q+face*.23f,high,.371f,bright,.96f),ice);
            }
        }
        int drains=frozen&&AlpineStudy?.Awakened==true?3:2;
        for(int j=0;j<drains;j++){
            var q=HcChest(c,m)+face*1.29f+x*(1.48f+.285f*j);
            Brief(f.Streak("Drain",q+SZ*.98f,q,.64f,bright,.98f),1.691f,.849f).Travel=-SZ*.962f;
        }
        return .927f;
    }

    float PowderFront(Casting c)
    {
        c.Beats(.72f,1.01f,1.78f,2.81f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var a=HcFoot(c,c.Who.Id);var d=W(K9Dir(c));var face=HcCam(c);var x=SZ.Cross(face);
        var ice=new Color("acd5eb");var white=new Color("f8fcff");var core=new Color("316793");
        var left=HcFoot(c,c.Marks[^1]);var right=HcFoot(c,c.Marks[0]);
        FurnaceShot(c,c.Centre,8.32f,14.39f,1.06f,.974f);
        var wind=Brief(f.Light("Sweep",a+SZ*.94f,3.86f,ice,Surface.Smoke,.91f),.029f,.843f);
        wind.Travel=d*1.36f;
        for(int j=0;j<13;j++){
            float n=j/12f;
            var end=left.Lerp(right,n*1.41f-.205f);
            var start=a+d*(1.34f+.14f*MathF.Cos(j))+end*.631f;
            var landing=end+d*(1.38f+.315f*MathF.Cos(j*2.14f));
            var startAt=.172f+Math.Abs(j-6)*.044f;
            Brief(f.Floor("Lift",start+SZ*.071f,2.37f,core,Surface.Fracture,.9f),startAt-.11f,1.134f);
            float height=1.03f+.381f*MathF.Sin(j*2.34f);
            Vector3 Roll(float t){
                var baseAt=start.Lerp(end,Math.Clamp((t-1.01f)/.59f,0,1));
                return baseAt.Lerp(landing,Ease(t,1.6f,1.94f))+SZ*(height*Ease(t,startAt,.766f)-1.12f*(1-Ease(t,startAt,.69f))-2.85f*Ease(t,1.612f,2.07f));
            }
            var wave=HcTour(f,"Curl",Roll,0,2.21f);
            wave.Hinge=d.Cross(SZ);wave.Turn.AddRange([(.628f,0),(1.01f,-72),(1.617f,-334)]);
            var q=wave.Origin;
            On(f.Ovoid("Core",q,x,1.21f,1.31f,core,Surface.Mint),wave);
            for(int k=0;k<3;k++){
                var r=SZ.Rotated(d.Cross(SZ),k*1.61f+j*.69f);
                On(f.Ovoid("Snow",q+r*.552f,x,.746f+.14f*MathF.Sin(j),1.287f,k==0?ice:white,Surface.Ivory),wave);
            }
            Brief(f.Light("Spindrift",start+SZ*.63f,2.47f,ice,Surface.Smoke,.76f),startAt,.893f).Blend=Blend.Alpha;
            var front=Brief(f.Light("Blown snow",start+SZ*height,2.36f,white,Surface.Smoke,.98f),1.013f,.593f);
            front.Path.AddRange([start+SZ*height,end+SZ*(height+.22f)]);
            front.Blend=Blend.Alpha;front.Sparks=(ice,10,1.76f,.764f);
            var spray=Brief(f.Light("Powder",end+SZ*height,1.95f,ice,Surface.Smoke,.65f),1.56f+.04f*MathF.Sin(j),.54f+.07f*(j%3));
            spray.Blend=Blend.Alpha;spray.Travel=d*(1.78f+.49f*MathF.Sin(j))+SZ*(.53f+.89f*MathF.Cos(j*1.7f));
            Brief(f.Floor("Drift",landing+SZ*.082f,2.27f,ice,Surface.Veil,.43f),1.417f,1.154f).Blend=Blend.Alpha;
            if(j%2==0)Slivers(f,end+SZ*.17f,d,1.19f,5,white,1.631f,.148f);
        }
        foreach(int m in c.Marks){
            HcBurst(c,HcWorld(m),1.6f,1.29f,7);
            if(AlpineStudy?.Success==true&&m==c.Marks[0]){
                var slow=Brief(f.Floor("Slow",HcFoot(c,m)+SZ*.121f,3.14f,core,Surface.Accretion,.963f),1.841f,.938f);
                slow.SpinDegreesPerSecond=-81;
                Brief(f.Floor("Rim",HcFoot(c,m)+SZ*.114f,3.14f,white,Surface.Wave,.82f),1.824f,.896f);
            }
        }
        return .718f;
    }

    float PeakHammer(Casting c)
    {
        c.Beats(.68f,.878f,1.734f,2.731f);
        int m=c.Marks[0];int id=c.Who.Id;
        var f=c.Stage(0,c.Centre);var d=K9Dir(c);var side=d.Cross(Vector3.Up);
        var face=HcCam(c);var x=SZ.Cross(face);
        var stone=new Color("66547d");var gold=new Color("f4b653");var sun=new Color("fffcb5");
        bool crit=AlpineStudy!=null&&AlpineStudy.EnemyBar>c.Who.Bar;
        foreach(int actor in new[]{id,m}){
            var toe=HcFoot(c,actor)+face*.72f+SZ*.18f;
            float length=(actor==m?AlpineStudy?.EnemyBar??0:c.Who.Bar)*.024f;
            Brief(f.Streak("Bar",toe-x*.97f,toe+x*1.43f,.38f,stone,.76f),.017f,.655f);
            Brief(f.Streak("Lead",toe-x*.97f,toe+x*(length-.97f),.489f,sun,.98f),.036f,.656f);
        }
        FurnaceShot(c,Places[m]-d*.91f,7.7f,13.87f,2.11f,.84f);
        Vector3 Body(float t){
            var u=Math.Clamp((t-.817f)/.783f,0,1);
            var v=Math.Clamp((t-1.704f)/.749f,0,1);
            var target=Places[m]-d*2.36f;
            return c.Source.Lerp(target,u).Lerp(c.Source,v)+Vector3.Up*(2.17f*4*u*(1-u)-.273f*Crest(t/.804f)+1.128f*4*v*(1-v));
        }
        Perform(c,2.58f,Body,t=>new Basis(side,-.49f*Crest((t-.77f)/.679f)+.37f*Crest((t-1.393f)/.499f)));
        var aim=HcWorld(m,.42f);
        var glove=QuarryGrip(c,2.33f,(t,hand)=>{
            var lift=hand+Vector3.Up*1.22f+d*1.51f;
            return lift.Lerp(aim,Ease(t,1.276f,1.598f));
        });
        if(crit)Brief(glove.Light("Critical",SZ*.47f,3.21f,sun,Surface.Starburst,.97f),.244f,.536f).SpinDegreesPerSecond=136;
        Brief(glove.Light("Dust",SZ*.6f,2.44f,gold,Surface.Smoke,.96f),.086f,.681f);
        glove.Lasts(1.934f);var summit=glove.Hub("Summit",default);
        summit.Sizes.AddRange([(0,.001f),(.278f,.001f),(.682f,1),(1.604f,1),(1.73f,.001f)]);
        On(glove.Ovoid("Base",SZ*.65f,SZ,1.89f,.813f,stone,Surface.Runestone),summit);
        On(glove.Ovoid("Cuff",SZ*.704f,SZ,2.03f,.29f,gold,Surface.Bronze),summit).Natural=true;
        On(glove.Limb("Crown",SZ*1.526f,SZ*2.573f,.946f,sun,Surface.Mint,kind:Shape.FacetedBlade),summit).Natural=true;
        HcLamp(summit,c,gold,3.8f,2.174f,.392f,1.692f);
        On(glove.Limb("Peak",SZ*.764f,SZ*2.525f,1.54f,stone,Surface.Masonry,kind:Shape.FacetedBlade),summit);
        for(int j=0;j<6;j++){
            var r=SX.Rotated(SZ,j*1.0472f);
            var q=r*.823f+SZ*.812f;
            var tooth=On(glove.Limb("Spur",q,q+r*.42f+SZ*(.886f+.324f*(j%2)),.627f,gold,Surface.Bronze,kind:Shape.FacetedBlade),summit);
            HcSprout(tooth,.312f+j*.029f,.164f);
            On(glove.Streak("Ridge",q+r*.16f,SZ*2.46f,.485f,sun,.99f),summit);
        }
        Brief(f.Floor("Spring",HcFoot(c,id)+SZ*.122f,3.56f,gold,Surface.Wave,.842f),.771f,.56f);
        for(int j=0;j<12;j++){
            float t=.815f+.059f*j;
            var at=W(Body(t)-c.Centre)+SZ*.274f;
            var flecks=Brief(f.Light("Fall",at,1.58f,gold,Surface.Spark,.74f),t,.366f);
            flecks.Travel=-SZ*.642f-d.X*SX*.248f;
        }
        var p=HcChest(c,m)+face*.457f;
        Brief(f.Light("Crush",p,4.67f,sun,Surface.Starburst,.97f),1.567f,.319f);
        Brief(f.Floor("Split",SZ*.114f,4.382f,gold,Surface.Fracture,.94f),1.561f,.917f);
        Slivers(f,p,x,1.71f,16,stone,1.602f,.286f);
        HcBurst(c,HcWorld(m),1.6f,1.73f,9);
        Brief(f.Light("Land",HcFoot(c,id)+SZ*.29f,3.44f,gold,Surface.Smoke,.76f),2.365f,.358f);
        return 1.6f;
    }

    float GrendelFault(Casting c)
    {
        c.Beats(.758f,1.01f,1.78f,2.81f);
        if(AlpineStudy is not {Success:true} state||state.Friend==c.Who.Id)return 0;
        int actor=state.Source;int ally=state.Friend;
        var f=c.Stage(0,c.Centre);
        var shadow=new Color("271a33");var purple=new Color("a05ee2");var gold=new Color("ffcc65");
        var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcChest(c,actor);var b=HcChest(c,ally);var root=HcFoot(c,ally);var end=HcFoot(c,actor);
        var d=(end-root).Normalized();var side=d.Cross(SZ);
        var incoming=HcLob(a,b,1.16f);
        var seed=HcRide(f,"Daze",incoming,0,.053f,.321f);
        seed.Sizes.AddRange([(0,.001f),(.074f,1),(.384f,1),(.426f,.001f)]);
        On(f.Ovoid("Stone",a,SZ,.543f,.521f,gold,Surface.Bronze),seed).Natural=true;
        Brief(f.Light("Throw",a,2.19f,gold,Surface.Spark,.96f),0,.257f).Natural=true;
        HcWake(f,"Whistle",incoming,.053f,.321f,9,.769f,gold,purple);
        Play(actor,"AttackUnarmed",1.74f,.028f);
        var react=Figures[ally].CreateTween();
        react.TweenInterval(c.Clock.Real(.374f));
        react.TweenCallback(Callable.From(()=>{Reel(ally,false);Play(actor,"Stand");Play(c.Who.Id,"AttackUnarmed",1.56f,.032f);}));
        react.TweenInterval(c.Clock.Real(1.58f)-c.Clock.Real(.374f));
        react.TweenCallback(Callable.From(()=>Play(c.Who.Id,"Stand")));
        Brief(f.Light("Stun",b,2.81f,gold,Surface.Starburst,.98f),.349f,.283f).Natural=true;
        var start=root+d*1.54f;
        HcWake(f,"Cut",HcBend(HcChest(c,c.Who.Id),start,face*1.41f),.458f,.271f,11,1.09f,purple,shadow);
        Vector3 Crack(int j)=>start.Lerp(end,j/12f)+side*(j==12?0:.267f*MathF.Sin(j*2.24f));
        for(int j=0;j<=12;j++){
            float t=j==0?.63f:.921f+.053f*j;
            var q=Crack(j);
            float sink=1.867f+(12-j)*.033f;
            Brief(f.Floor("Fissure",q+SZ*.074f,j==12?3.43f:2.067f,shadow,Surface.Veil,.99f),t-.146f,sink-t+.54f).Blend=Blend.Alpha;
            Brief(f.Floor("Fracture",q+SZ*.118f,j==12?3.56f:2.39f,purple,Surface.Fracture,.99f),t-.104f,sink-t+.517f);
            if(j<12)Brief(f.Streak("Fault",q+SZ*.128f,Crack(j+1)+SZ*.128f,.79f,purple,.947f),t-.09f,sink-t+.436f);
            var ridge=K9Rise(f,"Obsidian",q,3.38f,t-.037f,.128f,sink,.221f);
            var high=q+SZ*(j==12?2.65f:.548f+.529f*(j%2))+side*(j%2==0?.46f:-.39f);
            On(f.Limb("Shard",q-SZ*.36f,high,j==12?1.15f:.674f,shadow,Surface.Runestone,kind:Shape.FacetedBlade),ridge);
            On(f.Streak("Lode",q+face*.31f,high,.285f,purple,.956f),ridge);
        }
        HcBurst(c,HcWorld(actor),1.6f,1.38f,9);
        Brief(f.Light("Crack",a+face*.51f,3.36f,purple,Surface.Starburst,.94f),1.571f,.253f);
        Slivers(f,a,x,1.33f,8,shadow,1.611f,.147f);
        Challenge(c,f,actor,1.739f,new Color("ff4d2b"));
        f.Lasts(2.81f);
        return 1.01f;
    }
}
