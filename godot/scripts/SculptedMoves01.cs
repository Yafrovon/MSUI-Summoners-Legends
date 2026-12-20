using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves of the Riverpaw Gnoll (3), the Dire Wolf (4) and the Kobold Miner (5).
// The gnoll works in rawhide, bone and rusty iron. The wolf in fang, snow, pale stone
// and kennel iron. The kobold in candles, timber, kegs and ore. Each subject carries
// three colours of its own and the caster's element regrades them. A move that only
// one element owns is drawn for that element and sets no regrade.
public partial class Valley
{
    static Sculptor[] Moves01Table()=>[
        new("kind:3:0","flint claw glove",(v,c)=>v.F3FlintRake(c),.06f,CastMode.Close),
        new("kind:3:1:Pounce","pegged hide",(v,c)=>v.F3HyenaLeap(c),.12f,CastMode.Close),
        new("kind:3:1:Rip","rusty hand axe",(v,c)=>v.F3Hamstring(c),.1f,CastMode.Close),
        new("shelf:kind:3:1:Roar","bone chime pole",(v,c)=>v.F3WarYip(c),0),
        new("kind:3:2:Execute","jawbone clamp",(v,c)=>v.F3BonePicker(c),.22f,CastMode.Close),
        new("shelf:kind:4:1:Howl","fang cord",(v,c)=>v.F4MoonHowl(c),0),
        new("kind:4:1:Rip","spiked collar",(v,c)=>v.F4ThroatGrip(c),.1f,CastMode.Close),
        new("kind:4:1:Mark","cairn",(v,c)=>v.F4AlphaCall(c),.06f),
        new("kind:4:2:Ambush","snow dens",(v,c)=>v.F4PackAmbush(c),.2f,CastMode.Close),
        new("kind:4:2:DrainLife","kill stone",(v,c)=>v.F4NightFeast(c),.18f),
        new("kind:5:0","splitting wedge",(v,c)=>v.F5PickSpark(c),.07f,CastMode.Close),
        new("kind:5:1:Dig","timber adit",(v,c)=>v.F5TunnelTaunt(c),.08f),
        new("kind:5:1:Bash","ore cart",(v,c)=>v.F5PickBlow(c),.13f,CastMode.Close),
        new("kind:5:1:Shield","tallow candle",(v,c)=>v.F5CandleWard(c),0),
        new("kind:5:2:Meteor","powder keg",(v,c)=>v.F5RockToss(c),.26f),
        new("kind:5:2:Prison","quarry blocks",(v,c)=>v.F5BuriedAlive(c),.2f)];

    // ── Riverpaw Gnoll · Flint Rake · flint claw glove ───────────────────────
    // A rawhide glove with three flint claws forms over the paw, rakes once
    // through the target, sheds a chip, unlaces and drops.
    float F3FlintRake(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.56f,.4f,.24f),flint=Rgb(.36f,.39f,.44f),blood=Rgb(.72f,.1f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),rake=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var start=new Vector3(-1.05f,.5f,1.5f);
            var glove=s.Hub("Glove",start);
            glove.Path.AddRange([start,start,new(.55f,-.35f,.85f),new(.75f,-.45f,.16f)]);
            glove.PathAt.AddRange([0,rake-.07f,rake+.05f,rake+.42f]);
            glove.GrowFrom=.3f;glove.Duration=.16f;
            // The claws lift, come down through the target, and the glove falls on its back.
            glove.Hinge=SY;glove.Turn.AddRange([(0,-18),(rake-.07f,-18),(rake+.05f,24),(rake+.42f,95)]);
            Piece G(Piece p)=>On(p,glove);
            G(s.Ovoid("Mitt",start,SX,.5f,.74f,hide,Surface.Ivory));
            var cuff=G(s.Add("Cuff",Shape.Torus,start-SX*.34f,.5f,.5f,blood,Surface.Ivory,Aim(SX)));
            cuff.Thickness=.22f;cuff.Segments=14;
            for(int i=-1;i<=1;i++){
                var root=start+new Vector3(.3f,.17f*i,-.02f);
                var claw=G(s.Limb($"Claw {i}",root,root+new Vector3(.62f,.05f*i,-.12f),.2f,flint,Surface.Runestone,kind:Shape.FacetedBlade));
                claw.StartAt=.03f*(i+1);
                var lace=G(s.Limb($"Lace {i}",start+new Vector3(-.3f,.15f*i,.2f),start+new Vector3(.05f,.15f*i,.27f),.05f,blood,Surface.Ivory));
                Brief(lace,.02f*(i+1),rake+.1f);lace.FadeOut=.06f;
            }
            for(int i=-1;i<=1;i++)
                Brief(s.Streak($"Rake {i}",new(-.8f,.3f+.2f*i,1.5f+.06f*i),new(.75f,-.3f+.2f*i,.6f),.42f,i==0?light:main,.9f),rake-.02f+.015f*(i+1),.26f,.5f);
            Brief(s.Light("Blow",new(0,0,1),2.1f,light,Surface.Starburst,.9f),rake-.02f,.2f,.3f);
            Brief(s.Floor("Furrows",new(.2f,0,.07f),2.4f,main,Surface.Fracture,.8f),rake,.5f);
            var chip=s.Add("Flint chip",Shape.FacetedBlade,default,.14f,.3f,flint,Surface.Runestone,new(20,40,10));
            Arc(chip,new(.2f,-.1f,1),new(1.3f,-1,.1f),.9f,8);
            Brief(chip,rake,.42f);chip.SwingDegrees=420;
            var glint=s.Light("Chip spark",default,.5f,light,Surface.Spark,.9f);
            glint.Path.AddRange(chip.Path);Brief(glint,rake,.42f);glint.Lavish=true;
            s.Lasts(rake+.5f);
        }
        return hit;
    }

    // ── Riverpaw Gnoll · Hyena Leap · pegged hide ────────────────────────────
    // A spotted hide is flung over the target as the gnoll lands and four bone
    // pegs hammer down at its corners one after another.
    float F3HyenaLeap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.6f,.46f,.26f),spot=Rgb(.2f,.13f,.08f),bone=Rgb(.6f,.57f,.48f),rust=Rgb(.62f,.2f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),land=hit-born;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.62f,.8f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),3.6f,Rgb(.03f,.02f,.02f),Surface.Veil,.65f).Blend=Blend.Alpha;
            var rest=new Vector3(0,0,tall);
            var sheet=s.Hub("Hide",rest);
            sheet.Path.AddRange([new(-1.9f,0,tall+1.5f),new(-.5f,0,tall+.9f),rest,rest-SZ*.12f,rest-SZ*.12f,rest+SZ*.5f]);
            sheet.PathAt.AddRange([0,land-.1f,land,land+.25f,land+.8f,land+1]);
            sheet.Hinge=SY;sheet.Turn.AddRange([(0,-50),(land-.1f,-30),(land,0)]);
            sheet.GrowFrom=.4f;sheet.Duration=.2f;
            Piece H(Piece p)=>On(p,sheet);
            H(s.Ovoid("Pelt",rest,SZ,2.5f,.2f,hide,Surface.Ivory));
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+MathF.PI/4;
                var out2=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                H(s.Ovoid($"Leg flap {i}",rest+out2*1.15f-SZ*.02f,out2,.36f,.8f,hide,Surface.Ivory));
            }
            for(int i=0;i<6;i++){
                float a=i*2.4f,r=.35f+.14f*(i%3);
                var dot=H(s.Ovoid($"Spot {i}",rest+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.085f),SZ,.3f+.06f*(i%2),.08f,spot,Surface.Ivory));
                dot.Lavish=i>3;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+MathF.PI/4,at=land+.07f*i;
                var foot=new Vector3(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.04f);
                var head=foot+SZ*.85f;
                var peg=s.Limb($"Peg {i}",head,foot,.2f,bone,Surface.Ivory,kind:Shape.Cone);
                Sculpt.Arrive(peg,SZ*2.2f,at-.07f,.07f);
                var knob=s.Ovoid($"Peg head {i}",head,SZ,.3f,.24f,bone,Surface.Ivory);
                Sculpt.Arrive(knob,SZ*2.2f,at-.07f,.07f);
                var corner=rest+new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),-.14f);
                var cord=s.Limb($"Cord {i}",corner,head,.06f,rust,Surface.Ivory);
                Brief(cord,at,land+.8f-at);cord.FadeOut=.06f;
                Brief(s.Floor($"Thud {i}",foot+SZ*.04f,1.5f,i%2==0?main:light,Surface.Wave,.8f),at,.35f,.2f).Lavish=i>0;
                Brief(s.Light($"Knock {i}",head,1.1f,light,Surface.Starburst,.9f),at-.01f,.16f,.4f);
                var dust=s.Light($"Dust {i}",foot+SZ*.3f,1.2f,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
                Brief(dust,at,.6f,.5f);dust.Travel=SZ*.5f;dust.Lavish=i%2==1;
            }
            Brief(s.Light("Landing",new(0,0,tall),3,light,Surface.Starburst,.95f),land-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),3.8f,main,Surface.Wave,.85f),land,.45f,.15f);
            s.Lasts(land+1.05f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Quake(c,hit+.21f,.05f,.15f);
        return hit;
    }

    // ── Riverpaw Gnoll · Hamstring · rusty hand axe ──────────────────────────
    // A serrated axe twice the gnoll's size chops low from the left, a second
    // swings in from the right, and each leaves a torn rag on the leg.
    float F3Hamstring(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.72f,.34f,.1f),verdigris=Rgb(.2f,.6f,.48f),linen=Rgb(.58f,.54f,.42f),wood=Rgb(.3f,.2f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.32f),chop=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),3.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            for(int n=0;n<2;n++){
                int side=n==0?1:-1;
                float at=chop+.22f*n,low=.5f+.12f*n;
                var pivot=new Vector3(.15f,side*1.9f,low);
                var axe=s.Hub($"Axe {side}",pivot);
                axe.StartAt=Math.Max(0,at-.3f);
                float swing=at-axe.StartAt;
                // Built pointing forward. It sweeps round the upright axis until the bit meets the leg.
                axe.Hinge=SZ;
                axe.Turn.AddRange([(0,side*30),(swing-.09f,side*30),(swing,-side*90),(swing+.06f,-side*98),(swing+.16f,-side*84)]);
                axe.GrowFrom=.3f;axe.Duration=.14f;
                Piece A(Piece p){On(p,axe);p.EndAtDuration=true;p.Duration=swing+.34f;p.FadeOut=.12f;return p;}
                var head=pivot+SX*1.75f;
                var lead=new Vector3(0,-side,0);
                A(s.Limb($"Haft {side}",pivot-SX*.35f,pivot+SX*1.95f,.16f,wood,Surface.Bark));
                A(s.Limb($"Wrap {side}",pivot-SX*.3f,pivot+SX*.35f,.2f,linen,Surface.Ivory));
                A(s.Add($"Eye {side}",Shape.BevelBlock,head,.5f,.36f,rust,Surface.Runestone));
                A(s.Limb($"Bit {side}",head,head+lead*.85f,1.05f,rust,Surface.Runestone,kind:Shape.FacetedBlade));
                for(int k=-1;k<=1;k++){
                    var tooth=head+lead*.62f+SX*(.3f*k);
                    A(s.Limb($"Tooth {side}/{k}",tooth,tooth+lead*.3f,.16f,verdigris,Surface.Runestone,kind:Shape.Cone)).Lavish=k==0;
                }
                A(s.Ovoid($"Patina {side}",head+lead*.3f+SZ*.14f,SZ,.4f,.1f,verdigris,Surface.Runestone));
                var band=A(s.Add($"Binding {side}",Shape.Torus,head-SX*.36f,.3f,.3f,verdigris,Surface.Runestone,Aim(SX)));
                band.Thickness=.3f;band.Segments=12;
                Brief(s.Streak($"Chop {side}",new(.5f,side*1.3f,low),new(0,-side*.5f,low),.8f,n==0?light:main,.9f),at-.05f,.22f,.5f);
                Brief(s.Light($"Bite {side}",new(0,0,low+.1f),2,light,Surface.Starburst,.9f),at-.02f,.2f,.3f);
                Brief(s.Floor($"Ring {side}",new(0,0,.09f),3,main,Surface.Wave,.8f),at,.4f,.2f).Lavish=n==1;
                // A torn rag is left fluttering on the leg.
                var knot=new Vector3(0,-side*.22f,low+.15f);
                var mid=knot+new Vector3(.05f,-side*.12f,-.5f);
                var flutter=s.Hub($"Rag knot {side}",knot);
                flutter.StartAt=at;flutter.Hinge=SX;
                flutter.Turn.AddRange([(0,-side*40),(.1f,side*30),(.22f,-side*22),(.34f,side*14),(.46f,0)]);
                var rag=On(s.Limb($"Rag {side}",knot,mid,.16f,linen,Surface.Ivory),flutter);
                rag.GrowFrom=.3f;rag.Duration=.1f;
                On(s.Limb($"Rag end {side}",mid,knot+new Vector3(.12f,-side*.3f,-.72f),.11f,linen,Surface.Ivory),flutter);
            }
            s.Lasts(chop+.95f);
        }
        Quake(c,hit+.22f,.06f,.15f);
        return hit;
    }

    // ── Riverpaw Gnoll · War Yip · bone chime pole ───────────────────────────
    // Light only. A reed pole hung with sun-bleached bones, gold rings and sky
    // ribbons is planted beside the gnoll. It shakes three times and each shake
    // sends a ring across the party.
    float F3WarYip(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.58f,.53f),gold=Rgb(1,.78f,.25f),sky=Rgb(.6f,.82f,1),reed=Rgb(.62f,.5f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.36f,settle:hit+.1f,end:hit+.9f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+new Vector3(0,0,-1.7f)+dir*.3f,1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(dir));
        s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.05f,.04f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        Brief(s.Floor("Planted",new(0,0,.08f),2.6f,gold,Surface.Wave,.8f),.14f,.4f,.2f);
        var pole=s.Hub("Pole",default);
        pole.Path.AddRange([SZ*2.4f,Vector3.Zero]);pole.PathAt.AddRange([0,.14f]);
        pole.Hinge=SY;
        float[] shakes=[last-.36f,last-.18f,last];
        pole.Turn.Add((0,0));
        foreach(float t in shakes)pole.Turn.AddRange([(t-.06f,0),(t-.02f,9),(t+.04f,-6),(t+.09f,0)]);
        Piece P(Piece p)=>On(p,pole);
        P(s.Limb("Reed",new(0,0,-.3f),new(0,0,3.1f),.13f,reed,Surface.Bark));
        for(int i=0;i<3;i++)P(s.Ovoid($"Node {i}",new(0,0,.7f+.8f*i),SZ,.19f,.12f,gold,Surface.Mint));
        P(s.Limb("Yard",new(0,-.8f,2.85f),new(0,.8f,2.85f),.09f,reed,Surface.Bark));
        P(s.Ovoid("Finial",new(0,0,3.15f),SZ,.26f,.34f,gold,Surface.Mint));
        for(int i=0;i<5;i++){
            float y=-.72f+.36f*i,drop=.5f+.16f*(i%2),sway=i%2==0?26:-26;
            var hook=new Vector3(0,y,2.85f);
            var hang=P(s.Hub($"Hang {i}",hook));
            hang.Hinge=SY;
            hang.Turn.Add((0,0));
            foreach(float t in shakes)hang.Turn.AddRange([(t-.05f,0),(t,sway),(t+.06f,-.7f*sway),(t+.11f,0)]);
            if(i%2==0){
                // A bleached bone on a thong.
                On(s.Limb($"Thong {i}",hook,hook-SZ*(drop-.3f),.03f,sky,Surface.Ivory),hang);
                On(s.Limb($"Bone {i}",hook-SZ*(drop-.3f),hook-SZ*(drop+.3f),.1f,marble,Surface.Ivory),hang);
                On(s.Ovoid($"Knuckle {i}a",hook-SZ*(drop-.3f),SY,.14f,.2f,marble,Surface.Ivory),hang);
                On(s.Ovoid($"Knuckle {i}b",hook-SZ*(drop+.3f),SY,.14f,.2f,marble,Surface.Ivory),hang);
            }else{
                // A gold ring on a ribbon.
                On(s.Limb($"Ribbon {i}",hook,hook-SZ*(drop+.25f),.07f,sky,Surface.Ivory),hang);
                var ring=On(s.Add($"Ring {i}",Shape.Torus,hook-SZ*(drop+.4f),.34f,.34f,gold,Surface.Mint,Aim(SX)),hang);
                ring.Thickness=.2f;ring.Segments=14;
            }
        }
        float reach=Math.Max(4,2*(c.Centre-seat).Length()+3);
        for(int i=0;i<3;i++){
            Brief(s.Floor($"Yip {i}",new(0,0,.09f),reach,i==1?sky:gold,Surface.Wave,.75f),shakes[i],.5f,.12f);
            Brief(s.Light($"Clatter {i}",new(0,0,2.5f),1.8f,gold,Surface.Starburst,.8f),shakes[i]-.02f,.2f,.4f).Lavish=i<2;
        }
        s.Lasts(last+.85f);
        foreach(int m in c.Marks){
            var cheer=c.Stage(hit,Places[m]);
            Brief(cheer.Floor("Haste",new(0,0,.08f),2.4f,gold,Surface.Wave,.8f),0,.5f,.3f);
            Brief(cheer.Light("Glint",new(0,0,1.3f),1.6f,sky,Surface.Starburst,.8f),0,.3f,.4f);
            for(int i=0;i<3;i++){
                var foot=new Vector3(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),.2f);
                var lift=cheer.Streak($"Lift {i}",foot,foot+SZ*1.1f,.3f,i==1?sky:gold,.8f);
                Brief(lift,.04f*i,.4f);lift.Travel=SZ*.6f;lift.Lavish=i==2;
            }
            cheer.Lasts(.6f);
        }
        return hit-.36f;
    }

    // ── Riverpaw Gnoll · Bone Picker · jawbone clamp ─────────────────────────
    // Two great toothed jawbones lashed at one end rise from the ground with an
    // arm either side of the target. The blow slams the upper one down like a
    // lever, they crunch shut and spring open cracked.
    float F3BonePicker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.56f,.44f),hide=Rgb(.55f,.36f,.2f),teal=Rgb(.14f,.56f,.56f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),shut=hit-born;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.6f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,3.6f,main,light,false,shut+1.1f);
            var rise=K9Rise(s,"Rise",Vector3.Zero,1.8f,.03f,.3f,shut+.7f,.3f);
            var hinge=new Vector3(1.5f,0,.32f);
            for(int n=0;n<2;n++){
                bool upper=n==1;
                float z=upper?1.1f:.32f,point=upper?-1:1;
                var jaw=On(s.Hub(upper?"Upper jaw":"Lower jaw",hinge),rise);
                jaw.Hinge=SY;
                if(upper)jaw.Turn.AddRange([(0,58),(shut-.07f,58),(shut,2),(shut+.05f,7),(shut+.12f,2),(shut+.3f,34)]);
                else jaw.Turn.AddRange([(0,0),(shut,0),(shut+.05f,-4),(shut+.14f,0)]);
                Piece J(Piece p)=>On(p,jaw);
                J(s.Ovoid($"Chin {n}",new(1.45f,0,z),SY,.5f,.9f,ivory,Surface.Ivory));
                for(int side=-1;side<=1;side+=2){
                    Vector3 a=new(1.4f,side*.34f,z),b=new(.6f,side*.78f,z),e=new(-1.35f,side*.84f,z);
                    J(s.Limb($"Ramus {n}/{side}",a,b,.34f,ivory,Surface.Ivory));
                    J(s.Ovoid($"Angle {n}/{side}",b,SZ,.4f,.36f,ivory,Surface.Ivory));
                    J(s.Limb($"Arm {n}/{side}",b,e,.28f,ivory,Surface.Ivory));
                    J(s.Ovoid($"Tip {n}/{side}",e,SX,.3f,.4f,ivory,Surface.Ivory));
                    for(int k=0;k<5;k++){
                        var root=b.Lerp(e,(k+.6f)/5.4f);
                        var tooth=J(s.Limb($"Tooth {n}/{side}/{k}",root,root+SZ*(point*(.42f-.04f*k)),.17f,ivory,Surface.Ivory,kind:Shape.Cone));
                        tooth.StartAt=.02f*k;tooth.Lavish=k%2==1;
                    }
                    var weed=J(s.Add($"Weed {n}/{side}",Shape.Torus,b.Lerp(e,.42f),.4f,.4f,teal,Surface.Ivory,Aim(e-b)));
                    weed.Thickness=.25f;weed.Segments=12;
                }
            }
            for(int k=0;k<3;k++){
                var lash=On(s.Add($"Lashing {k}",Shape.Torus,hinge+new Vector3(.02f,(k-1)*.22f,.38f),.95f,.95f,k==1?teal:hide,Surface.Ivory,Aim(SY)),rise);
                lash.Thickness=.14f;lash.Segments=16;
            }
            Brief(s.Light("Crunch",new(0,0,.8f),3.4f,light,Surface.Starburst,1),shut-.02f,.3f,.3f);
            Brief(s.Floor("Shock",new(0,0,.13f),4.2f,main,Surface.Wave,.9f),shut,.5f,.15f);
            for(int side=-1;side<=1;side+=2){
                Brief(s.Streak($"Crack {side}",new(.9f,side*.8f,.7f),new(-1.2f,side*.84f,.75f),.4f,light,.9f),shut,.34f,.5f);
                for(int k=0;k<3;k++){
                    var chip=s.Add($"Tooth chip {side}/{k}",Shape.Cone,default,.15f,.3f,ivory,Surface.Ivory,new(k*50,30,k*90));
                    Arc(chip,new(-.2f-.4f*k,side*.8f,.7f),new(-.4f-.6f*k,side*(1.7f+.3f*k),.1f),.8f+.2f*k,8);
                    Brief(chip,shut+.02f*k,.46f);chip.SwingDegrees=380;chip.Lavish=k>0;
                }
            }
            s.Lasts(shut+1.1f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,30,true);
        Quake(c,born+.03f,.05f,.3f);
        return hit;
    }

    // ── Dire Wolf · Moon Howl · fang cord ────────────────────────────────────
    // A cord strung with long fangs loops out from the wolf round the whole party
    // at shoulder height and pulls taut on the howl. Every fang flashes and one
    // drops to each ally as a glint.
    float F4MoonHowl(Casting c)
    {
        Color light=c.Light;
        Color ivory=Rgb(.6f,.57f,.47f),slate=Rgb(.3f,.4f,.58f),amber=Rgb(.95f,.6f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),taut=hit-born;
        c.Beats(formed:born+.45f,act:hit-.16f,settle:hit+.1f,end:hit+.85f);
        var s=c.Stage(born,Vector3.Zero);
        // The party stands near the bottom edge, so the loop is an oval: as wide as the party, shallow from
        // upstage to downstage and centred a little upstage. Its slack near side then stays inside the view.
        float wide=1.7f,deep=1.2f;
        foreach(int m in c.Marks){
            var apart=W(Places[m])-W(c.Centre);
            wide=Math.Max(wide,Math.Abs(apart.X)+1);deep=Math.Max(deep,Math.Abs(apart.Y)+.8f);
        }
        deep=Math.Min(deep,1.9f);
        var mid=W(c.Centre)+SY*.3f+SZ*1.35f;
        var away=W(c.Source)-mid;
        float begin=MathF.Atan2(away.Y/deep,away.X/wide);
        var loop=s.Hub("Loop",mid);
        loop.Sizes.AddRange([(0,1.14f),(taut-.12f,1.14f),(taut,1),(taut+.06f,1.04f),(taut+.14f,1)]);
        const int count=10;
        Vector3 Knot(int i)=>mid+new Vector3(wide*MathF.Cos(begin+i*MathF.Tau/count),deep*MathF.Sin(begin+i*MathF.Tau/count),.08f*(i%2));
        for(int i=0;i<count;i++){
            // The cord runs out both ways from the wolf and closes on the far side.
            float at=.045f*Math.Min(i,count-i);
            On(Late(s.Limb($"Cord {i}",Knot(i),Knot(i+1),.12f,slate,Surface.Ivory),at),loop);
            var fang=On(Late(s.Limb($"Fang {i}",Knot(i)-SZ*.02f,Knot(i)-SZ*(.5f+.1f*(i%3)),.17f,ivory,Surface.Ivory,kind:Shape.Cone),at+.03f),loop);
            fang.Lavish=i%2==1;
            if(i%2==0)On(Late(s.Ovoid($"Bead {i}",(Knot(i)+Knot(i+1))*.5f,SZ,.2f,.2f,amber,Surface.Mint),at+.03f),loop);
            var flash=On(s.Light($"Flash {i}",Knot(i)-SZ*.3f,.9f,i%2==0?light:amber,Surface.Starburst,.9f),loop);
            Brief(flash,taut-.02f+.01f*i,.24f,.4f);flash.Lavish=i%2==1;
        }
        var muzzle=W(c.Source)+SZ*Math.Min(2.2f,bodies.GetValueOrDefault(c.Who.Id,1.6f)*.9f);
        for(int i=0;i<2;i++){
            var call=s.Add($"Howl {i}",Shape.Torus,muzzle,.8f,.8f,i==0?light:slate,Surface.Plain,default,.5f);
            call.Thickness=.06f;call.Segments=24;
            Brief(call,taut-.2f+.1f*i,.5f,.5f);call.GrowTo=3;call.Travel=SZ*1.4f;call.Lavish=i==1;
        }
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.15f;
            var d=chest-mid;
            float a=MathF.Atan2(d.Y/deep,d.X/wide);
            var drop=mid+new Vector3(wide*MathF.Cos(a),deep*MathF.Sin(a),-.3f);
            var glint=s.Light($"Glint {m}",drop,.8f,amber,Surface.Spark,1);
            glint.Path.AddRange([drop,chest]);
            Brief(glint,taut+.02f*n,.2f);
            Brief(s.Light($"Keen {m}",chest,1.7f,light,Surface.Starburst,.85f),taut+.2f+.02f*n,.3f,.4f);
            Brief(s.Floor($"Mark {m}",W(Places[m])+SZ*.08f,2.4f,amber,Surface.Wave,.75f),taut+.2f+.02f*n,.45f,.3f).Lavish=n>2;
            n++;
        }
        s.Lasts(taut+.8f);
        return hit-.22f;
    }

    // ── Dire Wolf · Throat Grip · spiked collar ──────────────────────────────
    // A spiked iron collar with a broken chain snaps shut round the neck as the
    // wolf bites, wrenches left, wrenches right and tears open, scattering links.
    float F4ThroatGrip(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.32f,.34f,.4f),rust=Rgb(.62f,.2f,.12f),brass=Rgb(.85f,.62f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.26f),snap=hit-born,tear=snap+.36f;
        foreach(int m in c.Marks){
            float tall=bodies.GetValueOrDefault(m,1.7f),neck=Math.Clamp(tall*.72f,.8f,2.3f),girth=Math.Clamp(tall*.3f,.42f,.75f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.8f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var centre=new Vector3(0,0,neck);
            var wrench=s.Hub("Wrench",centre);
            wrench.Hinge=SZ;
            wrench.Turn.AddRange([(0,0),(snap,0),(snap+.08f,-30),(snap+.2f,28),(snap+.3f,0)]);
            wrench.GrowFrom=.5f;wrench.Duration=.14f;
            var hinge=new Vector3(girth,0,neck);
            for(int side=-1;side<=1;side+=2){
                var half=On(s.Hub($"Half {side}",hinge),wrench);
                half.Hinge=SZ;
                half.Turn.AddRange([(0,-side*62),(snap-.06f,-side*62),(snap,0),(tear,0),(tear+.1f,-side*85)]);
                Vector3 At(float phi)=>new(girth*MathF.Cos(phi),side*girth*MathF.Sin(phi),neck);
                for(int j=0;j<5;j++){
                    float a=j*MathF.PI/5,b=(j+1)*MathF.PI/5;
                    On(s.Limb($"Band {side}/{j}",At(a),At(b),.22f,iron,Surface.Runestone),half);
                    if(j<4){
                        var outward=new Vector3(MathF.Cos(b),side*MathF.Sin(b),0);
                        var spike=On(s.Limb($"Spike {side}/{j}",At(b)+outward*.08f,At(b)+outward*.42f,.16f,rust,Surface.Runestone,kind:Shape.Cone),half);
                        spike.Lavish=j%2==1;
                    }
                    On(s.Ovoid($"Stud {side}/{j}",(At(a)+At(b))*.5f+SZ*.1f,SZ,.13f,.13f,brass,Surface.Mint),half);
                }
            }
            // The broken chain hangs from the clasp until the collar tears.
            var clasp=new Vector3(-girth-.06f,0,neck);
            for(int k=0;k<3;k++){
                var hung=On(s.Add($"Chain {k}",Shape.Torus,clasp-SZ*(.2f+.26f*k),.3f,.3f,k%2==0?rust:iron,Surface.Runestone,k%2==0?new(90,0,0):new(90,0,90)),wrench);
                hung.Thickness=.28f;hung.Segments=12;
                Brief(hung,.02f*k,tear-.02f*k);hung.FadeOut=.05f;
            }
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+.4f;
                var link=s.Add($"Link {k}",Shape.Torus,default,.28f,.28f,k%2==0?rust:iron,Surface.Runestone,new(k*40,20,k*70));
                link.Thickness=.28f;link.Segments=10;
                Arc(link,clasp-SZ*.2f,new(1.5f*MathF.Cos(a)-.3f,1.5f*MathF.Sin(a),.08f),.7f+.2f*(k%3),8);
                Brief(link,tear+.015f*k,.5f);link.SwingDegrees=400;link.Lavish=k>2;
            }
            Brief(s.Light("Snap",centre,2.2f,light,Surface.Starburst,.95f),snap-.02f,.2f,.3f);
            Brief(s.Light("Wrench flash",centre,1.8f,main,Surface.Starburst,.85f),snap+.19f,.2f,.3f);
            Brief(s.Light("Torn",centre,2.4f,light,Surface.Starburst,.9f),tear,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),3,main,Surface.Wave,.8f),snap,.4f,.2f);
            s.Lasts(tear+.55f);
        }
        Quake(c,hit+.2f,.06f,.15f);
        return hit;
    }

    // ── Dire Wolf · Alpha Call · cairn ───────────────────────────────────────
    // Light only. Flat pale stones stack one by one into a cairn beside the wolf,
    // the top stone lights like a small sun, and a ring with a paw mark burns in
    // under each foe.
    float F4AlphaCall(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.58f,.54f),shade=Rgb(.46f,.45f,.44f),gold=Rgb(.95f,.72f,.2f),sky=Rgb(.62f,.84f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),call=hit-born;
        c.Beats(formed:born+.56f,act:hit-.2f,settle:hit+.1f,end:hit+.9f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+new Vector3(0,0,-1.6f)+dir*.5f,1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(dir));
        s.Floor("Stain",new(0,0,.05f),2.6f,Rgb(.05f,.05f,.04f),Surface.Veil,.6f).Blend=Blend.Alpha;
        float top=0;
        for(int i=0;i<6;i++){
            float wide=1.25f-.15f*i,thick=.3f-.02f*i,at=.08f*i;
            var centre=new Vector3(.05f*(i%2==0?1:-1),.06f*(i%3-1),top+thick*.5f);
            var stone=s.Ovoid($"Stone {i}",centre,SZ,wide,thick,i%2==0?marble:shade,Surface.Runestone);
            Sculpt.Arrive(stone,SZ*1.8f,at,.1f);
            Brief(s.Floor($"Clack {i}",new(0,0,.07f),1.6f+.2f*i,gold,Surface.Wave,.6f),at+.1f,.3f,.3f).Lavish=i%2==1;
            if(i<5&&i%2==0){
                var lichen=s.Ovoid($"Lichen {i}",centre+new Vector3(wide*.3f,-wide*.22f,thick*.3f),SZ,wide*.34f,.08f,gold,Surface.Runestone);
                Sculpt.Arrive(lichen,SZ*1.8f,at,.1f);
            }
            top+=thick*.86f;
        }
        var crown=new Vector3(0,0,top+.2f);
        var sun=s.Light("Sun",crown,2.6f,sky,Surface.Corona,.85f);
        sun.StartAt=call-.25f;sun.FadeIn=.15f;
        sun.Sizes.AddRange([(0,.5f),(.2f,1),(.25f,1.5f),(.5f,1)]);
        Late(s.Light("Sun core",crown,.9f,Colors.White,Surface.Spark,.9f),call-.25f).FadeIn=.1f;
        Brief(s.Light("Dawn",crown,5,gold,Surface.Starburst,.9f),call-.03f,.34f,.4f);
        Brief(s.Floor("Call",new(0,0,.09f),7,gold,Surface.Wave,.7f),call-.02f,.5f,.15f);
        s.Lasts(call+.85f);
        foreach(int m in c.Marks){
            var mark=c.Stage(hit,Places[m],Heading(dir));
            mark.Floor("Scorch",new(0,0,.05f),2.8f,Rgb(.06f,.05f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var paw=mark.Floor("Paw",new(0,0,.09f),2.2f,gold,Surface.Pawprint,.95f);
            paw.FadeIn=.08f;paw.GrowFrom=1.4f;paw.Duration=.14f;
            var ring=mark.Floor("Ring",new(0,0,.08f),3,sky,Surface.Corona,.8f);
            ring.FadeIn=.08f;ring.SpinDegreesPerSecond=50;
            Brief(mark.Light("Marked",new(0,0,1),2.2f,gold,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(mark.Streak("Ray",new(0,0,3.2f),new(0,0,.3f),.7f,sky,.8f),0,.3f,.5f).Lavish=true;
            mark.Lasts(.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        return hit-.25f;
    }

    // ── Dire Wolf · Pack Ambush · snow dens ──────────────────────────────────
    // Three snow mounds heave up around the target. The first bursts and knocks
    // its guard plate away, the wolf's own bite lands, then the other two burst
    // in turn with a grey muzzle lunging from each.
    float F4PackAmbush(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color snow=Rgb(.58f,.6f,.63f),slate=Rgb(.32f,.4f,.56f),fur=Rgb(.36f,.4f,.47f),amber=Rgb(1,.62f,.12f),dark=Rgb(.1f,.11f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),bite=hit-born;
        float[] bursts=[bite-.3f,bite+.18f,bite+.36f];
        Vector3[] dens=[new(.5f,1.75f,0),new(.6f,-1.75f,0),new(1.9f,0,0)];
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.6f,.7f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Snowfield",new(0,0,.05f),5.4f,Rgb(.04f,.06f,.1f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var frost=s.Floor("Hoarfrost",new(0,0,.07f),5.6f,light,Surface.Fracture,.6f);
            frost.FadeIn=.2f;frost.GrowFrom=.4f;frost.Duration=.3f;
            // Its guard plate, knocked away by the first lunge.
            var guard=new Vector3(.1f,.55f,chest);
            var plate=s.Ovoid("Guard plate",guard,SY,1,.16f,slate,Surface.Runestone);
            plate.FadeIn=.15f;
            plate.Path.AddRange([guard,guard,new(-.2f,-.6f,chest+.9f),new(-.5f,-1.9f,.12f)]);
            plate.PathAt.AddRange([0,bursts[0]+.08f,bursts[0]+.26f,bursts[0]+.5f]);
            plate.EndAtDuration=true;plate.Duration=bursts[0]+.62f;plate.FadeOut=.12f;
            for(int i=0;i<3;i++){
                var den=dens[i];
                float at=bursts[i],heave=.03f+.06f*i;
                var mound=s.Ovoid($"Mound {i}",den+SZ*.1f,SZ,1.7f,1.15f,snow,Surface.Runestone);
                mound.Path.AddRange([den-SZ*.9f,den+SZ*.1f]);mound.PathAt.AddRange([heave,heave+.27f]);
                mound.EndAtDuration=true;mound.Duration=at+.04f;mound.FadeOut=.04f;
                var skirt=den+new Vector3(.15f,-.2f,.02f);
                var drift=s.Ovoid($"Drift {i}",skirt,SZ,2.1f,.5f,slate,Surface.Runestone);
                drift.Path.AddRange([skirt-SZ*.5f,skirt]);drift.PathAt.AddRange([heave,heave+.27f]);
                drift.EndAtDuration=true;drift.Duration=at+.7f;drift.FadeOut=.2f;
                Brief(s.Floor($"Heave {i}",den+SZ*.08f,2.6f,main,Surface.Wave,.7f),heave,.4f,.3f).Lavish=true;
                Brief(s.Light($"Burst {i}",den+SZ*.6f,2.6f,light,Surface.Starburst,.95f),at-.02f,.22f,.3f);
                for(int k=0;k<4;k++){
                    float a=k*MathF.Tau/4+i;
                    var clod=s.Ovoid($"Clod {i}/{k}",den,SZ,.34f,.28f,k%2==0?snow:slate,Surface.Runestone);
                    Arc(clod,den+SZ*.5f,den+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.9f+.2f*(k%2),8);
                    Brief(clod,at+.01f*k,.45f);clod.Lavish=k>1;
                }
                var powder=s.Light($"Powder {i}",den+SZ*.5f,2.2f,Rgb(.8f,.86f,.95f),Surface.Smoke,.5f);
                Brief(powder,at,.7f,.5f);powder.Travel=SZ*.8f;
                // A grey muzzle lunges from the den at the target and draws back.
                var toward=new Vector3(-den.X,-den.Y,0).Normalized();
                var lair=den+SZ*.55f;
                var bitten=new Vector3(0,0,chest)-toward*.55f;
                var head=s.Hub($"Muzzle {i}",lair);
                head.StartAt=at-.03f;
                head.Facing=Facing.Custom;head.Euler=new(0,0,Mathf.RadToDeg(MathF.Atan2(toward.Y,toward.X)));
                head.Path.AddRange([lair,bitten,bitten,lair]);head.PathAt.AddRange([0,.1f,.18f,.4f]);
                head.GrowFrom=.4f;head.Duration=.1f;
                Piece M(Piece p){On(p,head);p.EndAtDuration=true;p.Duration=.42f;p.FadeOut=.1f;return p;}
                M(s.Ovoid($"Skull {i}",lair,SX,.62f,.86f,fur,Surface.Ivory));
                M(s.Limb($"Snout {i}",lair+new Vector3(.25f,0,-.04f),lair+new Vector3(.85f,0,-.14f),.34f,fur,Surface.Ivory));
                M(s.Ovoid($"Nose {i}",lair+new Vector3(.88f,0,-.14f),SZ,.18f,.18f,dark,Surface.Runestone));
                M(s.Ovoid($"Ruff {i}",lair-SX*.4f,SX,.9f,.7f,slate,Surface.Ivory));
                for(int side=-1;side<=1;side+=2){
                    M(s.Limb($"Ear {i}/{side}",lair+new Vector3(-.1f,side*.2f,.22f),lair+new Vector3(-.26f,side*.3f,.62f),.26f,slate,Surface.Ivory,kind:Shape.Cone));
                    M(s.Limb($"Fang {i}/{side}",lair+new Vector3(.72f,side*.1f,-.2f),lair+new Vector3(.76f,side*.1f,-.44f),.1f,snow,Surface.Ivory,kind:Shape.Cone)).Lavish=true;
                    M(s.Light($"Eye {i}/{side}",lair+new Vector3(.22f,side*.2f,.14f),.4f,amber,Surface.Spark,1));
                }
                Brief(s.Streak($"Lunge {i}",lair,bitten,.7f,i==0?light:main,.8f),at,.22f,.5f);
                Brief(s.Light($"Snap {i}",new(0,0,chest),2.2f,i==0?main:light,Surface.Starburst,.9f),at+.09f,.2f,.3f);
            }
            Brief(s.Light("Bite",new(0,0,chest),2.6f,light,Surface.Starburst,.95f),bite-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),3.6f,main,Surface.Wave,.85f),bite,.45f,.15f);
            s.Lasts(bite+1.16f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.4f,0,.7f,26);
        Quake(c,hit-.3f,.05f,.15f);Quake(c,hit+.18f,.07f,.15f);Quake(c,hit+.36f,.07f,.15f);
        return hit;
    }

    // ── Dire Wolf · Night Feast · kill stone ─────────────────────────────────
    // Dark only. A tilted slab of black stone rises before the wolf. A red rivulet
    // runs from under each foe along cracks in the floor and up a channel in the
    // slab, and the wolf drinks as green lights open along its edge.
    float F4NightFeast(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color obsidian=Rgb(.15f,.13f,.19f),edge=Rgb(.26f,.2f,.34f),wine=Rgb(.66f,.06f,.16f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),feast=hit-born;
        c.Beats(formed:born+.5f,act:hit-.1f,settle:hit+.12f,end:hit+1.3f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2.3f,1.2f,dir);
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,3.6f,main,light,false,feast+1.25f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.4f,.05f,.4f,feast+.95f,.3f);
        // The foot of the slab points at the enemy and its head lifts toward the wolf.
        var foot=new Vector3(1.2f,0,.2f);
        var slab=On(s.Hub("Slab",foot),rise);
        slab.Facing=Facing.Custom;slab.Euler=new(0,26,0);
        Piece S(Piece p)=>On(p,slab);
        for(int i=-1;i<=1;i++)
            S(s.Add($"Stone {i}",Shape.BevelBlock,foot+new Vector3(-1.3f,.5f*i,.25f),i==0?2.8f:2.6f,.52f,i==0?obsidian:edge,Surface.Runestone)).StartAt=.03f*(i+1);
        for(int i=-1;i<=1;i+=2)
            S(s.Limb($"Spur {i}",foot+new Vector3(-2.5f,.45f*i,.3f),foot+new Vector3(-3,.5f*i,.5f),.4f,edge,Surface.Runestone,kind:Shape.Cone));
        var channel=S(s.Limb("Channel",foot+new Vector3(-.1f,0,.53f),foot+new Vector3(-2.5f,0,.53f),.14f,wine,Surface.Plasma,.9f));
        Sculpt.Sprout(channel,feast+.42f,.25f);
        var cup=S(s.Ovoid("Cup",foot+new Vector3(-2.45f,0,.55f),SZ,.7f,.12f,wine,Surface.Plasma,.9f));
        cup.StartAt=feast+.62f;cup.FadeIn=.1f;
        for(int i=0;i<6;i++){
            var eye=S(s.Light($"Fel light {i}",foot+new Vector3(-.4f-.42f*(i/2),(i%2==0?1:-1)*.78f,.5f),.55f,fel,Surface.Spark,1));
            eye.StartAt=feast+.5f+.05f*i;eye.FadeIn=.1f;eye.Lavish=i>3;
        }
        s.Lasts(feast+1.25f);

        // The rivulets, in world axes: from each foe to the foot of the slab.
        var flow=c.Stage(hit,Vector3.Zero);
        var lip=W(seat+dir*(1.2f*size))+SZ*.12f;
        int n=0;
        foreach(int m in c.Marks){
            var spring=W(Places[m])+SZ*.12f;
            var across=new Vector3(-(lip-spring).Y,(lip-spring).X,0).Normalized();
            Vector3[] run=[spring,spring.Lerp(lip,.34f)+across*.5f,spring.Lerp(lip,.68f)-across*.4f,lip];
            for(int k=0;k<3;k++){
                var seg=flow.Streak($"Rivulet {m}/{k}",run[k],run[k+1],.34f,wine,.95f);
                seg.StartAt=.04f+.12f*k+.03f*n;seg.FadeIn=.08f;
                seg.EndAtDuration=true;seg.Duration=.95f-.12f*k;seg.FadeOut=.3f;
            }
            var bead=flow.Light($"Blood {m}",spring,.8f,wine,Surface.Spark,1);
            bead.Path.AddRange(run);
            Brief(bead,.04f+.03f*n,.42f);
            Brief(flow.Light($"Wound {m}",spring+SZ*.9f,2.4f,wine,Surface.Starburst,.95f),0,.28f,.3f);
            Brief(flow.Floor($"Pallor {m}",spring,3,main,Surface.Wave,.8f),0,.45f,.15f).Lavish=n>1;
            n++;
        }
        // The wolf drinks from the head of the slab.
        var maw=W(c.Source)+SZ*1.1f;
        var gulp=flow.Light("Draught",maw,.9f,wine,Surface.Spark,1);
        gulp.Path.AddRange([W(seat-dir*1.4f)+SZ*1.5f,maw]);
        Brief(gulp,.68f,.22f);
        Brief(flow.Light("Fed",maw,2.6f,fel,Surface.Starburst,.85f),.88f,.34f,.4f);
        Brief(flow.Floor("Sated",W(c.Source)+SZ*.08f,2.8f,fel,Surface.Wave,.8f),.88f,.5f,.3f);
        flow.Lasts(1.25f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Quake(c,born+.05f,.05f,.35f);
        return hit-.2f;
    }

    // ── Kobold Miner · Pick Spark · splitting wedge ──────────────────────────
    // An iron wedge appears point-first against the target's guard, the pick
    // drives it home in a spray of sparks and the wedge drops out.
    float F5PickSpark(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.4f,.42f,.48f),gold=Rgb(1,.8f,.3f),orange=Rgb(.95f,.5f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),drive=hit-born;
        foreach(int m in c.Marks){
            float guard=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.6f,.7f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var poised=new Vector3(-.95f,0,guard);
            var bite=new Vector3(-.2f,0,guard);
            var wedge=s.Hub("Wedge",poised);
            wedge.Path.AddRange([poised,poised,poised+SX*.42f,poised+SX*.38f,new(-.5f,.35f,.12f)]);
            wedge.PathAt.AddRange([0,drive-.04f,drive,drive+.1f,drive+.42f]);
            wedge.GrowFrom=.3f;wedge.Duration=.14f;
            wedge.Hinge=SY;wedge.Turn.AddRange([(0,0),(drive+.1f,0),(drive+.42f,70)]);
            Piece Wd(Piece p)=>On(p,wedge);
            Wd(s.Limb("Taper",poised,poised+SX*.75f,.36f,iron,Surface.Runestone,kind:Shape.Cone));
            Wd(s.Add("Butt",Shape.BevelBlock,poised-SX*.1f,.26f,.4f,orange,Surface.Runestone));
            Wd(s.Limb("Heat",poised+SX*.3f,poised+SX*.8f,.3f,orange,Surface.Plasma,.6f,Shape.Cone)).StartAt=drive-.02f;
            var spray=s.Light("Spark burst",bite,1.3f,gold,Surface.Starburst,.95f);
            Brief(spray,drive-.02f,.26f,.3f);spray.Sparks=(gold,40,2.6f,1.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var ray=s.Streak($"Spark {i}",bite,bite+new Vector3(-.3f-.5f*MathF.Abs(MathF.Cos(a)),.9f*MathF.Sin(a),.8f*MathF.Cos(a)),.2f,i%2==0?gold:orange,.95f);
                Brief(ray,drive+.01f*i,.2f,.3f);ray.Lavish=i>2;
            }
            Brief(s.Light("Blow",new(0,0,guard),2,light,Surface.Starburst,.9f),drive-.02f,.2f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),drive,.4f,.2f);
            for(int i=0;i<3;i++){
                var ember=s.Light($"Ember {i}",default,.34f,orange,Surface.Spark,1);
                Arc(ember,bite,new(-.9f-.3f*i,(i-1)*.8f,.1f),.6f+.2f*i,8);
                Brief(ember,drive+.02f*i,.45f);ember.Lavish=i==2;
            }
            s.Lasts(drive+.5f);
        }
        return hit;
    }

    // ── Kobold Miner · Tunnel Taunt · timber adit ────────────────────────────
    // A timber-framed tunnel mouth breaks up through the floor beside the kobold.
    // The tin bell on its lintel clangs three times and each clang sends a ring
    // out of the dark mouth over every foe. The props fold and the mouth caves shut.
    float F5TunnelTaunt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.42f,.27f,.14f),dark=Rgb(.24f,.15f,.08f),candle=Rgb(1,.82f,.3f),ore=Rgb(.2f,.42f,.9f),rock=Rgb(.3f,.3f,.34f),tin=Rgb(.5f,.55f,.58f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.6f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        // Well upstage of a party kobold, on open floor above its name plate, so the hill never stands behind
        // or over it. An enemy kobold has no room upstage, so its adit stands downstage and to the left of it.
        var aside=c.Who.Enemy?new Vector3(-1.7f,0,2.4f):new Vector3(0,0,-3.3f)+dir*.7f;
        var seat=K9Open(c.Source+aside,1.2f,aside.Normalized());
        var toward=new Vector3(c.Centre.X-seat.X,0,c.Centre.Z-seat.Z);
        float far=Math.Max(2,toward.Length());
        var s=c.Stage(born,seat,Heading(toward));
        Ground(s,Vector3.Zero,3.2f,main,light,false,last+.9f);
        float fold=last+.3f;
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.03f,.26f,fold+.2f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Hill",new(-.9f,0,.7f),SX,2.6f,2.2f,rock,Surface.Runestone));
        var mouth=R(s.Ovoid("Dark",new(-.15f,0,1),SX,1.75f,.3f,Rgb(.03f,.02f,.03f),Surface.Runestone));
        mouth.EndAtDuration=true;mouth.Duration=fold+.12f;
        R(s.Limb("Ore crown",new(-.9f,.3f,1.75f),new(-.8f,.45f,2.3f),.3f,ore,Surface.Runestone,kind:Shape.FacetedBlade)).StartAt=.14f;
        for(int side=-1;side<=1;side+=2){
            var foot=new Vector3(0,side*.85f,0);
            var prop=R(s.Hub($"Prop {side}",foot));
            // At the end the props fold inward and the mouth caves.
            prop.Hinge=SX;prop.Turn.AddRange([(0,0),(fold,0),(fold+.22f,side*38)]);
            On(s.Limb($"Post {side}",foot-SZ*.2f,foot+SZ*1.95f,.3f,timber,Surface.Bark),prop);
            On(s.Limb($"Brace {side}",foot+new Vector3(0,-side*.05f,1.25f),foot+new Vector3(0,-side*.6f,1.9f),.18f,dark,Surface.Bark),prop);
            R(s.Ovoid($"Spoil {side}",new(-.5f,side*1.2f,.2f),SX,1.1f,1.5f,rock,Surface.Runestone)).StartAt=.05f;
            R(s.Limb($"Ore {side}",new(-.3f,side*1.25f,.4f),new(-.2f,side*1.5f,.95f),.3f,ore,Surface.Runestone,kind:Shape.FacetedBlade)).StartAt=.12f;
        }
        var beam=new Vector3(0,-1.1f,2.05f);
        var lintel=R(s.Limb("Lintel",beam,new(0,1.1f,2.05f),.34f,timber,Surface.Bark));
        lintel.Path.AddRange([beam,beam,beam-SZ*.85f]);lintel.PathAt.AddRange([0,fold+.05f,fold+.25f]);
        var taper=R(s.Limb("Candle",new(.1f,.5f,2.2f),new(.1f,.5f,2.5f),.12f,candle*.6f,Surface.Ivory));
        Brief(taper,.2f,fold-.2f);taper.FadeOut=.06f;
        var wick=R(s.Light("Candle flame",new(.1f,.5f,2.64f),.6f,candle,Surface.Flame,.95f));
        Brief(wick,.24f,fold-.24f);wick.FadeOut=.06f;
        // The bell hangs from the lintel and swings toward the enemy on each clang.
        float[] clangs=[last-.6f,last-.4f,last-.2f];
        var bell=R(s.Hub("Bell",new(.22f,0,1.9f)));
        bell.Hinge=SY;bell.Turn.Add((0,0));
        foreach(float t in clangs)bell.Turn.AddRange([(t-.07f,0),(t,26),(t+.06f,-16),(t+.11f,0)]);
        var cup=On(s.Limb("Bell cup",new(.22f,0,1.38f),new(.22f,0,1.86f),.5f,tin,Surface.Bronze,kind:Shape.Cone),bell);
        Brief(cup,.2f,fold-.15f);cup.FadeOut=.06f;
        var lip=On(s.Add("Bell lip",Shape.Torus,new(.22f,0,1.4f),.5f,.5f,candle,Surface.Mint),bell);
        lip.Thickness=.14f;lip.Segments=16;Brief(lip,.2f,fold-.15f);lip.FadeOut=.06f;
        var clapper=On(s.Ovoid("Clapper",new(.22f,0,1.3f),SZ,.14f,.14f,ore,Surface.Runestone),bell);
        Brief(clapper,.2f,fold-.15f);clapper.FadeOut=.06f;
        for(int i=0;i<3;i++){
            var ring=s.Add($"Clang {i}",Shape.Torus,new(.3f,0,1.1f),1.3f,1.3f,i==1?ore:candle,Surface.Plain,Aim(SX),.55f);
            ring.Thickness=.06f;ring.Segments=28;
            Brief(ring,clangs[i],.24f,.6f);ring.GrowTo=3.2f;ring.Travel=SX*far;
            Brief(s.Light($"Toll {i}",new(.22f,0,1.6f),1.5f,candle,Surface.Starburst,.85f),clangs[i]-.02f,.18f,.4f).Lavish=i<2;
        }
        s.Lasts(last+.9f);
        foreach(int m in c.Marks){
            var goad=c.Stage(hit,Places[m]);
            Brief(goad.Floor("Taunt",new(0,0,.08f),2.8f,candle,Surface.Wave,.85f),0,.5f,.2f);
            Brief(goad.Light("Rung",new(0,0,1.1f),2.2f,light,Surface.Starburst,.9f),0,.24f,.3f);
            Brief(goad.Floor("Echo",new(0,0,.1f),3.4f,main,Surface.Wave,.6f),.14f,.45f,.3f).Lavish=true;
            goad.Lasts(.65f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Quake(c,born+.03f,.05f,.25f);
        return hit-.3f;
    }

    // ── Kobold Miner · Pick Blow · ore cart ──────────────────────────────────
    // Water only. An ore cart on a short run of rail rolls out of the ground and
    // slams into the target as the pick lands, tips on its axle and dumps its wet
    // load over it.
    float F5PickBlow(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color oreBlue=Rgb(.1f,.26f,.78f),pearl=Rgb(.6f,.62f,.64f),kelp=Rgb(.2f,.44f,.3f),wet=Rgb(.5f,.8f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),slam=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            // The rail runs in from the left so the cart never crosses the kobold's own path.
            Ground(s,new(.1f,2.7f,0),2.4f,main,light,true,slam+1);
            for(int side=-1;side<=1;side+=2){
                var rail=s.Limb($"Rail {side}",new(.1f+side*.36f,2.9f,.12f),new(.1f+side*.36f,.5f,.12f),.1f,pearl,Surface.Runestone);
                Sculpt.Sprout(rail,0,.2f);
            }
            for(int i=0;i<4;i++){
                var tie=s.Add($"Sleeper {i}",Shape.BevelBlock,new(.1f,2.6f-.6f*i,.07f),1.05f,.16f,kelp,Surface.Runestone);
                tie.StartAt=.04f*i;tie.Lavish=i%2==1;
            }
            var bed=new Vector3(.1f,2.7f,.62f);
            var stop=new Vector3(.1f,.95f,.62f);
            var cart=s.Hub("Cart",bed);
            cart.Path.AddRange([bed-SZ*1.7f,bed,stop,stop+SY*.1f,stop+SY*.1f]);
            cart.PathAt.AddRange([.02f,.24f,slam,slam+.08f,slam+.9f]);
            // It tips its load toward the target, holds, and rocks back.
            cart.Hinge=SX;cart.Turn.AddRange([(0,0),(slam,0),(slam+.12f,52),(slam+.55f,52),(slam+.75f,0)]);
            Piece Ct(Piece p)=>On(p,cart);
            Ct(s.Add("Tub",Shape.BevelBlock,bed,1.15f,.85f,kelp,Surface.Runestone,new(0,0,90)));
            for(int side=-1;side<=1;side+=2)
                Ct(s.Limb($"Lip {side}",bed+new Vector3(side*.45f,-.6f,.42f),bed+new Vector3(side*.45f,.6f,.42f),.1f,pearl,Surface.Runestone));
            for(int i=0;i<4;i++){
                var wheel=Ct(s.Add($"Wheel {i}",Shape.Cylinder,bed+new Vector3(i%2==0?.5f:-.5f,i<2?.36f:-.36f,-.42f),.44f,.12f,pearl,Surface.Runestone,Aim(SX)));
                wheel.Segments=12;
            }
            for(int i=0;i<4;i++){
                var heap=Ct(s.Add($"Load {i}",Shape.FacetedBlade,bed+new Vector3(.2f*(i%2==0?1:-1),.25f*(i-1.5f),.52f),.44f,.6f,oreBlue,Surface.Runestone,new(i*30-40,20*i,i*60)));
                Brief(heap,0,slam+.1f);heap.FadeOut=.04f;
            }
            Ct(s.Ovoid("Slurry",bed+SZ*.42f,SZ,.8f,.2f,wet,Surface.Plasma,.5f));
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.5f;
                var lump=s.Add($"Ore {i}",Shape.FacetedBlade,default,.4f,.55f,oreBlue,Surface.Runestone,new(i*40,30,i*70));
                Arc(lump,new(.1f,.8f,1.25f),new(.55f*MathF.Cos(a),.55f*MathF.Sin(a)-.1f,.15f),.5f+.15f*(i%3),8);
                Brief(lump,slam+.1f+.02f*i,.42f);lump.SwingDegrees=300;lump.Lavish=i>3;
            }
            Brief(s.Streak("Spill",new(.1f,.85f,1.2f),new(0,0,.3f),1.1f,wet,.8f),slam+.1f,.4f,.5f);
            Brief(s.Floor("Splash",new(0,0,.09f),3,wet,Surface.Wave,.85f),slam+.18f,.5f,.2f);
            Brief(s.Floor("Puddle",new(0,0,.07f),2.6f,oreBlue,Surface.Stud,.5f),slam+.18f,.7f,.4f).Lavish=true;
            Brief(s.Light("Slam",new(0,.3f,.9f),2.6f,light,Surface.Starburst,.95f),slam-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),3.4f,main,Surface.Wave,.85f),slam,.45f,.15f);
            s.Lasts(slam+1);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Quake(c,hit,.05f,.15f);
        return hit;
    }

    // ── Kobold Miner · Candle Ward · tallow candle ───────────────────────────
    // Wind only. A fat candle as tall as the kobold rises from a wax pool in the
    // middle of the party and iron hoops fold up round it rib by rib. The wick
    // catches and a small flame settles over each ally's head.
    float F5CandleWard(Casting c)
    {
        c.Tone=null;
        Color tallow=Rgb(.6f,.56f,.38f),drip=Rgb(.52f,.47f,.3f),jade=Rgb(.18f,.58f,.44f),leaf=Rgb(.5f,1,.35f),soot=Rgb(.12f,.1f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),ward=hit-born;
        c.Beats(formed:born+.62f,act:hit-.25f,settle:hit+.1f,end:hit+.9f);
        var seat=K9Open(c.Centre,1.8f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat);
        s.Floor("Shade",new(0,0,.04f),3.2f,Rgb(.05f,.05f,.02f),Surface.Veil,.7f).Blend=Blend.Alpha;
        var pool=s.Floor("Wax pool",new(0,0,.06f),2.6f,tallow,Surface.Stud,.7f);
        pool.FadeIn=.15f;pool.GrowFrom=.3f;pool.Duration=.3f;
        var rim=s.Floor("Pool rim",new(0,0,.08f),3,leaf,Surface.Wave,.6f);
        rim.FadeIn=.2f;rim.SpinDegreesPerSecond=20;
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.2f,.05f,.3f,ward+.55f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Candle",Shape.Cylinder,new(0,0,.8f),.85f,1.6f,tallow,Surface.Ivory)).Segments=18;
        R(s.Ovoid("Shoulder",new(0,0,1.6f),SZ,.9f,.26f,drip,Surface.Ivory));
        for(int i=0;i<3;i++){
            float a=i*2.2f+.4f;
            R(s.Limb($"Drip {i}",new(.42f*MathF.Cos(a),.42f*MathF.Sin(a),1.62f),new(.45f*MathF.Cos(a),.45f*MathF.Sin(a),1.05f-.18f*i),.16f,drip,Surface.Ivory)).Lavish=i==2;
        }
        R(s.Limb("Wick",new(0,0,1.65f),new(.03f,0,1.92f),.05f,soot,Surface.Runestone));
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+MathF.PI/4;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var root=radial*.62f+SZ*.1f;
            // Each rib lies flat on the wax and folds up against the candle in turn.
            var rib=R(s.Hub($"Rib {i}",root));
            rib.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            rib.Turn.AddRange([(0,84),(.3f+.07f*i,84),(.46f+.07f*i,-4),(.52f+.07f*i,0)]);
            On(s.Limb($"Rib {i} stave",root,root+SZ*1.75f,.1f,jade,Surface.Runestone),rib);
            On(s.Limb($"Rib {i} hook",root+SZ*1.75f,root+SZ*1.9f-radial*.3f,.09f,jade,Surface.Runestone),rib);
            On(s.Ovoid($"Rib {i} rivet",root+SZ*.9f,SZ,.16f,.16f,leaf*.6f,Surface.Mint),rib);
        }
        for(int i=0;i<2;i++){
            var hoop=R(s.Add($"Hoop {i}",Shape.Torus,new(0,0,.55f+.75f*i),1.3f,1.3f,jade,Surface.Runestone));
            hoop.Thickness=.07f;hoop.Segments=24;
            Sculpt.Sprout(hoop,.62f+.06f*i,.14f,.6f);
        }
        float lit=ward-.28f;
        var tip=new Vector3(.03f,0,2.05f);
        var flame=R(s.Light("Flame",tip,1,leaf,Surface.Flame,.95f));
        flame.StartAt=lit;flame.FadeIn=.1f;
        var halo=R(s.Light("Halo",tip,2.6f,leaf,Surface.Corona,.6f));
        halo.StartAt=lit;halo.FadeIn=.2f;
        Brief(s.Light("Caught",tip,3.2f,Rgb(.85f,1,.6f),Surface.Starburst,.9f),lit-.02f,.26f,.3f);
        s.Lasts(ward+.9f);

        // A mote leaves the wick for each ally and settles over its head as a small flame.
        var air=c.Stage(born,Vector3.Zero);
        var wickTop=W(seat)+tip;
        int n=0;
        foreach(int m in c.Marks){
            var crown=W(Places[m])+SZ*(bodies.GetValueOrDefault(m,1.7f)+.35f);
            var mote=air.Light($"Mote {m}",wickTop,.7f,leaf,Surface.Spark,1);
            Arc(mote,wickTop,crown,.9f,10);
            Brief(mote,ward-.2f+.01f*n,.2f);
            var small=air.Light($"Ward flame {m}",crown,.8f,leaf,Surface.Flame,.95f);
            Brief(small,ward,.85f,.4f);small.FadeOut=.3f;
            Brief(air.Light($"Warded {m}",crown-SZ*.4f,1.8f,Rgb(.85f,1,.6f),Surface.Starburst,.8f),ward-.02f,.28f,.4f);
            Brief(air.Floor($"Guard {m}",W(Places[m])+SZ*.08f,2.4f,jade,Surface.Wave,.8f),ward,.5f,.3f).Lavish=n>2;
            n++;
        }
        air.Lasts(ward+.9f);
        return hit-.3f;
    }

    // ── Kobold Miner · Rock Toss · powder keg ────────────────────────────────
    // A banded keg with a sparking fuse is flipped off a see-saw plank, lands
    // among the enemy and sits fizzing for a beat. It bursts into flying staves
    // and ore chunks and leaves a scorched ring.
    float F5RockToss(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color oak=Rgb(.46f,.29f,.14f),hoopBlue=Rgb(.22f,.34f,.62f),fuse=Rgb(1,.5f,.1f),ore=Rgb(.3f,.4f,.7f),board=Rgb(.36f,.24f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.5f),burst=hit-born,toss=burst-.78f,land=burst-.32f;
        c.Beats(formed:born+.4f,act:hit-.8f,settle:hit+.12f,end:hit+1.15f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.5f+new Vector3(0,0,-.9f),1.1f,dir);
        var aim=new Vector3(c.Centre.X-seat.X,0,c.Centre.Z-seat.Z);
        float far=Math.Max(2.5f,aim.Length());
        var s=c.Stage(born,seat,Heading(aim));
        s.Floor("Stain",new(0,0,.05f),3,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var log=s.Add("Fulcrum",Shape.Cylinder,new(0,0,.2f),.42f,.9f,oak,Surface.Bark,Aim(SY));
        Sculpt.Sprout(log,0,.14f,.3f);
        // The far end carries the keg low. The near end is stamped down and the keg flies.
        var pivot=new Vector3(0,0,.44f);
        var beam=s.Hub("See-saw",pivot);
        beam.Hinge=SY;beam.Turn.AddRange([(0,17),(toss-.06f,17),(toss,-20),(toss+.07f,-15),(toss+.14f,-20)]);
        beam.GrowFrom=.3f;beam.Duration=.16f;
        for(int i=-1;i<=1;i+=2)
            On(s.Add($"Plank {i}",Shape.BevelBlock,pivot+new Vector3(0,.2f*i,.06f),2.5f,.2f,board,Surface.Bark),beam);
        On(s.Add("Cleat",Shape.BevelBlock,pivot+new Vector3(1.3f,0,.2f),.12f,.3f,hoopBlue,Surface.Runestone,new(0,0,90)),beam);
        Brief(s.Light("Stamp",new(-1.1f,0,.3f),1.8f,light,Surface.Starburst,.85f),toss-.03f,.2f,.3f);

        var rest=new Vector3(.95f,0,.74f);
        var crater=new Vector3(far,0,.5f);
        const float wake=.1f;
        var keg=s.Hub("Keg",rest);
        keg.StartAt=wake;
        keg.Path.Add(rest);keg.PathAt.Add(0);
        keg.Path.Add(rest);keg.PathAt.Add(toss-wake);
        for(int k=1;k<=10;k++){
            float t=k/10f;
            keg.Path.Add(rest.Lerp(crater,t)+SZ*(4*t*(1-t)*(2.2f+.2f*far)));
            keg.PathAt.Add(toss-wake+(land-toss)*t);
        }
        keg.Path.Add(crater);keg.PathAt.Add(burst);
        // It tumbles twice in the air and lands upright.
        keg.Hinge=SY;keg.Turn.AddRange([(0,0),(toss-wake,0),(land-wake,720),(land-wake+.06f,712),(land-wake+.12f,720)]);
        keg.GrowFrom=.3f;keg.Duration=.16f;
        Piece K(Piece p){On(p,keg);p.EndAtDuration=true;p.Duration=burst-wake;p.FadeOut=0;return p;}
        K(s.Add("Staves",Shape.Cylinder,rest,.78f,1,oak,Surface.Bark)).Segments=14;
        K(s.Ovoid("Belly",rest,SZ,.92f,.8f,oak,Surface.Bark));
        for(int i=-1;i<=1;i++){
            var hoop=K(s.Add($"Hoop {i}",Shape.Torus,rest+SZ*(.34f*i),i==0?.94f:.82f,i==0?.94f:.82f,hoopBlue,Surface.Runestone));
            hoop.Thickness=.09f;hoop.Segments=18;
        }
        K(s.Add("Lid",Shape.Cylinder,rest+SZ*.5f,.7f,.06f,board,Surface.Bark)).Segments=14;
        var match=rest+new Vector3(.22f,.05f,.9f);
        K(s.Limb("Fuse",rest+new Vector3(.1f,0,.52f),match-SZ*.04f,.05f,board,Surface.Runestone));
        var fizz=K(s.Light("Fizz",match,.7f,fuse,Surface.Starburst,1));
        fizz.Sparks=(fuse,30,1.6f,1.1f);fizz.FlashEvery=.09f;fizz.FlashOn=.06f;
        K(s.Light("Fuse glow",match,1.4f,fuse,Surface.Corona,.6f));
        var warn=s.Floor("Warning",new(far,0,.08f),Math.Max(4,2*c.Spread),fuse,Surface.Corona,.7f);
        Brief(warn,toss,burst-toss,.6f);warn.SpinDegreesPerSecond=60;warn.FadeOut=.1f;
        Brief(s.Floor("Thump",new(far,0,.1f),3,main,Surface.Wave,.8f),land,.4f,.2f);
        s.Lasts(burst+.3f);

        // The burst: broken ground, a fireball, flying staves and hoops.
        var ground=c.Stage(hit,c.Centre,Heading(aim),c.Spread/3.2f);
        Fissures(ground,main,light);
        ground.Lasts(1.15f);
        var blast=c.Stage(hit,c.Centre,Heading(aim));
        Brief(blast.Light("Blast",new(0,0,.9f),7,Colors.White.Lerp(fuse,.4f),Surface.Starburst,1),0,.36f,.3f);
        for(int i=0;i<2;i++)Brief(blast.Light($"Fireball {i}",new(0,0,.9f+.9f*i),4.2f-.8f*i,fuse,Surface.Flame,.95f),.03f*i,.5f,.4f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f,reach=1.6f+.5f*(i%3);
            var stave=blast.Add($"Stave {i}",Shape.BevelBlock,default,.85f,.14f,oak,Surface.Bark,new(i*35,40,i*80));
            Arc(stave,new(0,0,.7f),new(reach*MathF.Cos(a),reach*MathF.Sin(a),.1f),1.6f+.4f*(i%4),8);
            Brief(stave,.01f*i,.6f+.05f*(i%3));stave.SwingDegrees=460;stave.Lavish=i>4;
        }
        for(int i=0;i<3;i++){
            var band=blast.Add($"Flung hoop {i}",Shape.Torus,default,.8f,.8f,hoopBlue,Surface.Runestone,new(40*i,30,0));
            band.Thickness=.09f;band.Segments=16;
            Arc(band,new(0,0,.8f),new(1.2f*MathF.Cos(2.1f*i+1),1.2f*MathF.Sin(2.1f*i+1),.1f),2.4f+.3f*i,8);
            Brief(band,.02f*i,.7f);band.SwingDegrees=300;band.Lavish=i==2;
        }
        var smoke=blast.Light("Powder smoke",new(0,0,1.6f),5,Rgb(.14f,.11f,.1f),Surface.Smoke,.7f);
        smoke.Blend=Blend.Alpha;Brief(smoke,.1f,1,.6f);smoke.Travel=SZ*1.4f;
        blast.Lasts(1.15f);

        // An ore chunk for each foe, in world axes.
        var hail=c.Stage(hit,Vector3.Zero);
        var heart=W(c.Centre)+SZ*.8f;
        int n=0;
        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            var chunk=hail.Add($"Ore {m}",Shape.FacetedBlade,default,.44f,.6f,ore,Surface.Runestone,new(30+n*50,20,n*70));
            Arc(chunk,heart,foe+SZ*.8f,1.3f+.2f*(n%3),8);
            Brief(chunk,.02f,.2f+.02f*(n%3));chunk.SwingDegrees=300;
            Brief(hail.Light($"Struck {m}",foe+SZ*.9f,2.4f,light,Surface.Starburst,.9f),.2f,.26f,.3f);
            Brief(hail.Floor($"Scorch {m}",foe+SZ*.09f,3,fuse,Surface.Fracture,.9f),.2f,.8f).Lavish=n>1;
            n++;
        }
        hail.Lasts(1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,born+land,.05f,.15f);
        return born+toss-.12f;
    }

    // ── Kobold Miner · Buried Alive · quarry blocks ──────────────────────────
    // Light only. Four pale quarry blocks drop round each foe in turn and lock
    // corner to corner, then a veined capstone slams down on each and leaves
    // only a slit.
    float F5BuriedAlive(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.58f,.54f),shade=Rgb(.5f,.48f,.46f),gold=Rgb(.95f,.72f,.2f),sky=Rgb(.7f,.86f,1),gap=Rgb(.05f,.04f,.04f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),slam=hit-born;
        c.Beats(formed:hit-.3f,act:hit-.12f,settle:hit+.1f,end:hit+1.1f);
        int n=0;
        foreach(int m in c.Marks){
            float body=bodies.GetValueOrDefault(m,1.7f),tall=Math.Clamp(body*1.05f,1.5f,2.7f),wide=Math.Clamp(body*.55f,.9f,1.3f);
            float first=.08f*n,cap=slam+.05f*n;
            var s=c.Stage(born,Places[m]);
            s.Floor("Shadow",new(0,0,.05f),wide*3.4f,Rgb(.05f,.05f,.04f),Surface.Veil,.65f).Blend=Blend.Alpha;
            for(int i=0;i<4;i++){
                float sx=i%2==0?1:-1,sy=i<2?1:-1,at=first+.09f*i;
                var seat=new Vector3(sx*wide*.5f,sy*wide*.5f,tall*.5f);
                // A block stands on end: its length runs up.
                var block=s.Add($"Block {i}",Shape.BevelBlock,seat,tall,wide,i%3==0?marble:shade,Surface.Masonry,new(0,-90,0));
                Sculpt.Arrive(block,SZ*3.4f,at,.12f);
                Brief(s.Floor($"Thud {i}",new(seat.X,seat.Y,.08f),wide*2.2f,sky,Surface.Wave,.7f),at+.12f,.35f,.3f).Lavish=i>0;
                var vein=s.Limb($"Vein {i}",seat+new Vector3(sx*wide*.51f,sy*wide*.1f,-tall*.4f),seat+new Vector3(sx*wide*.51f,-sy*wide*.3f,tall*.42f),.07f,gold,Surface.Mint);
                Sculpt.Arrive(vein,SZ*3.4f,at,.12f);vein.Lavish=i%2==1;
                var dust=s.Light($"Dust {i}",new(seat.X*1.6f,seat.Y*1.6f,.4f),wide*1.6f,sky,Surface.Smoke,.5f);
                Brief(dust,at+.12f,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i%2==0;
            }
            var top=new Vector3(0,0,tall+wide*.32f);
            var lid=s.Hub("Capstone",top);
            lid.StartAt=cap-.14f;
            lid.Path.AddRange([top+SZ*3.6f,top,top+SZ*.06f,top]);lid.PathAt.AddRange([0,.14f,.19f,.25f]);
            for(int i=-1;i<=1;i++)
                On(s.Add($"Cap {i}",Shape.BevelBlock,top+new Vector3(0,i*wide*.74f,0),wide*2.3f,wide*.76f,i==0?marble:shade,Surface.Masonry),lid);
            for(int i=-1;i<=1;i+=2)
                On(s.Limb($"Cap vein {i}",top+new Vector3(-wide*1.1f,i*wide*.3f,wide*.39f),top+new Vector3(wide*1.1f,-i*wide*.5f,wide*.39f),.08f,gold,Surface.Mint),lid);
            // The slit is on the face toward the camera.
            var face=new Vector3(0,-wide*1.02f,tall*.72f);
            Late(s.Add("Slit",Shape.BevelBlock,face,wide*.7f,.14f,gap,Surface.Runestone),cap);
            for(int i=-1;i<=1;i+=2){
                var eye=s.Light($"Eye {i}",face+new Vector3(i*wide*.14f,-.1f,0),.3f,gold,Surface.Spark,1);
                eye.StartAt=cap+.08f;eye.FlashEvery=.5f;eye.FlashOn=.42f;eye.Lavish=true;
            }
            Brief(s.Light("Sealed",top,wide*4,light,Surface.Starburst,1),cap-.02f,.3f,.3f);
            Brief(s.Floor("Shock",new(0,0,.1f),wide*4.2f,main,Surface.Wave,.9f),cap,.5f,.15f);
            var settle=s.Light("Settling dust",top,wide*2.6f,sky,Surface.Smoke,.5f);
            Brief(settle,cap+.02f,.8f,.5f);settle.Travel=SZ*.7f;settle.Lavish=n>1;
            s.Lasts(slam+1.05f);
            n++;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.5f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.5f,0,.8f,36,true);
        Quake(c,born+.2f,.05f,.5f);
        return hit-.3f;
    }
}
