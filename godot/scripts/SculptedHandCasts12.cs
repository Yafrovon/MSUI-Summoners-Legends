using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Wandering Shade's cupped hands, the
// Restless Spirit's plaited orb, circling wisps and walking footprints, the Plague Walker's rolling head and bone
// arm, and the Hatchling's flame dragonet and egg.
public partial class Valley
{
    static Sculptor[] HandCasts12Table()=>[
        new("shelf:hand:kind:68:2:DrainLife","moth in cupped hands",(v,c)=>v.F68HcEssenceTheft(c),.12f),
        new("kind:69:0","plaited orb",(v,c)=>v.F69HcPlait(c),.05f),
        new("kind:69:1:Mend","circling wisps",(v,c)=>v.F69HcMend(c),0),
        new("kind:69:1:Pulse","walking footprints",(v,c)=>v.F69HcSpiritWalk(c),0),
        new("kind:72:1:Blight","rolling head",(v,c)=>v.F72HcBlight(c),.08f),
        new("kind:72:1:Drain","unfolding bone arm",(v,c)=>v.F72HcSepticTouch(c),.1f),
        new("kind:74:0","flame dragonet",(v,c)=>v.F74HcDragonet(c),.05f),
        new("shelf:hand:kind:74:1:Nova","hatching egg",(v,c)=>v.F74HcEgg(c),.16f)];

    // ── Wandering Shade · Essence Theft · moth in cupped hands ───────────────
    // A white moth of light is shaken out of the target and flutters up.
    // Two black hands come out of the shadow on either side of it, close
    // on it like a child's round a butterfly, and carry it back cupped
    // between them to the shade.
    float F68HcEssenceTheft(Casting c)
    {
        Color shade=Rgb(.05f,.04f,.07f),joint=Rgb(.2f,.13f,.26f),moth=Rgb(.66f,.66f,.7f),glow=Rgb(.95f,.95f,1),violet=Rgb(.65f,.4f,1),murk=Rgb(.12f,.06f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,flutter=.3f,caught=last+flutter,home=caught+.5f,gone=home+.15f;
        c.Beats(formed:born+.4f,act:hit-.3f,settle:hit+.15f,end:hit+1.2f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var over=foot+SZ*(SpEyes(m)+.7f)+cam*.4f;
        HcCharge(f,c,hand,violet,glow,last-.3f);
        // The shaking loose: three hooked pulls from the shade to the foe.
        for(int i=0;i<3;i++){var pull=f.Streak($"Pull {i}",hand,chest+SpScatter(i,.2f),.14f,violet,.55f,Surface.Slipstream);Brief(pull,last-.3f+.08f*i,.4f,.5f);pull.Lavish=i!=1;}
        HcBurst(c,HcWorld(m),born+last,6,16);
        Brief(f.Light("Shaken out",chest,3.2f,Colors.White.Lerp(violet,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var shadow=f.Floor("Shadow",foot+SZ*.09f,3,shade,Surface.Veil,.6f);shadow.Blend=Blend.Alpha;HcSpan(shadow,last-.2f,caught+.2f,.25f);
        // The moth: a body, feelers and four wings that beat. Free at first, then inside the hands.
        Vector3 Flight(float t)=>t<flutter?chest.Lerp(over,t/flutter)+across*(.4f*MathF.Sin(t*26))+SZ*(.15f*MathF.Sin(t*33)):over.Lerp(hand+SZ*.3f,Math.Min(1,(t-flutter)/(home-caught)))+SZ*(.5f*MathF.Sin(Math.Min(1,(t-flutter)/(home-caught))*MathF.PI));
        var bug=HcTour(f,"Moth",Flight,last,gone);
        bug.Sizes.AddRange([(0,.3f),(.1f,1.4f),(flutter,1.2f),(home-last,1),(gone-last,.2f)]);
        HcLamp(bug,c,glow,5.5f,3.4f,.02f,gone-last);
        Piece Mt(Piece p)=>HcSpan(On(p,bug),last,gone,.08f);
        Mt(f.Ovoid("Moth body",chest,SZ,.14f,.4f,moth,Surface.Ivory));
        for(int k=-1;k<=1;k+=2){
            Mt(f.Limb($"Feeler {k}",chest+SZ*.18f,chest+SZ*.42f+across*(k*.14f),.025f,moth,Surface.Ivory)).Lavish=true;
            for(int e=0;e<2;e++){
                var beat=On(f.Hub($"Moth wing {k}/{e}",chest+SZ*(.06f-.12f*e)),bug);beat.StartAt=last;beat.Hinge=SZ;
                for(int j=0;j<=24;j++)beat.Turn.Add((j*.045f,k*(j%2==0?55:-25)));
                var pane=HcSpan(On(f.Ovoid($"Moth pane {k}/{e}",chest+across*(k*(.3f-.06f*e))+SZ*(.12f-.24f*e),cam,.5f-.14f*e,.03f,e==0?glow:moth,Surface.Plasma,.85f),beat),last,gone,.08f);
                if(k>0&&e==0)pane.Sparks=(glow,36,1.2f,1.1f);
            }
        }
        // The hands: a palm, four fingers and a thumb each, hinged at the wrist. They rise open and clap shut.
        Vector3 Cup(float t)=>t<flutter?over-SZ*(1.2f*(1-t/flutter)):Flight(t);
        var pair=HcTour(f,"Hands",Cup,last+.1f-.1f,gone);
        pair.Sizes.AddRange([(0,.2f),(flutter*.6f,1.2f),(home-last,1.1f),(gone-last,.3f)]);
        for(int k=-1;k<=1;k+=2){
            var wrist=chest+across*(k*.2f)-SZ*.4f;
            var palm=On(f.Hub($"Hand {k}",wrist),pair);palm.StartAt=last;palm.Hinge=cam;
            palm.Turn.AddRange([(0,-k*75),(flutter-.1f,-k*62),(flutter,-k*4),(home-last,-k*4),(gone-last,-k*50)]);
            Piece Hn(Piece p)=>HcSpan(On(p,palm),last+.06f,gone,.12f);
            Hn(f.Ovoid($"Palm {k}",wrist+SZ*.3f,across,.5f,.14f,shade,Surface.Runestone));
            Hn(f.Limb($"Wrist {k}",wrist-SZ*.5f,wrist+SZ*.1f,.2f,shade,Surface.Runestone));
            for(int i=0;i<4;i++){
                var from=wrist+SZ*.52f+cam*(.14f*(i-1.5f));var mid=from+SZ*.3f-across*(k*.08f);
                Hn(f.Limb($"Finger {k}/{i}",from,mid,.09f,shade,Surface.Runestone));
                Hn(f.Limb($"Finger end {k}/{i}",mid,mid+SZ*.24f-across*(k*.2f),.08f,joint,Surface.Runestone,kind:Shape.Cone)).Lavish=i%2==1;
            }
            Hn(f.Limb($"Thumb {k}",wrist+SZ*.2f+cam*.3f,wrist+SZ*.5f+cam*.36f-across*(k*.14f),.1f,shade,Surface.Runestone,kind:Shape.Cone));
        }
        Brief(f.Light("Caught",over,2.8f,Colors.White.Lerp(glow,.4f),Surface.Starburst,.9f),caught-.02f,.26f,.3f);
        HcWake(f,"Carried",u=>Flight(flutter+u*(home-caught)),caught,home-caught,6,.9f,glow,murk);
        Brief(f.Floor("Hollowed",foot+SZ*.1f,2.5f,violet,Surface.Accretion,.75f),last,1,.3f).SpinDegreesPerSecond=-150;
        Brief(f.Light("Taken in",hand+SZ*.3f,2.6f,Colors.White.Lerp(violet,.4f),Surface.Starburst,.85f),home-.02f,.28f,.3f);
        var fed=f.Light("Fed",W(c.Source-c.Centre)+SZ*1,2,violet,Surface.Corona,.55f);Brief(fed,home,.6f,.6f);fed.Travel=SZ*.6f;fed.Sparks=(glow,30,.9f,1.1f);
        f.Lasts(last+1.3f);
        return born+last-.3f;
    }

    // ── Restless Spirit · Spark · plaited orb ────────────────────────────────
    // A pale orb is thrown with three long tails plaited together behind
    // it. The plait comes undone on the target: the three tails whip round
    // the foe and the orb goes out in a white flash.
    float F69HcPlait(Casting c)
    {
        Color orbc=Rgb(.64f,.66f,.7f),tailA=Rgb(.6f,.85f,1),tailB=Rgb(.85f,.75f,1),tailC=Rgb(.7f,1,.9f),glow=Rgb(.95f,.97f,1),deep=Rgb(.14f,.2f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.6f-left*.4f);
        HcCharge(f,c,hand,tailA,glow,go);
        var orb=HcRide(f,"Orb",course,.05f,go,fly,ahead,9);
        orb.Sizes.AddRange([(0,.1f),(.2f,1.1f),(go-.05f,1.2f),(last-.05f,1.45f)]);
        HcLamp(orb,c,glow,5.5f,3.4f,.08f,last-.05f);
        Piece Ob(Piece p,float from=.05f)=>HcSpan(On(p,orb),from,last,.03f);
        Ob(f.Ovoid("Orb body",hand,ahead,.56f,.6f,orbc,Surface.Ivory));
        var sheen=Ob(f.Ovoid("Orb sheen",hand,ahead,.68f,.72f,glow,Surface.Plasma,.4f),.08f);sheen.UvScroll=new(.3f,.5f);sheen.Sparks=(glow,36,1.5f,1.1f);
        Ob(f.Light("Orb halo",hand,1.9f,glow,Surface.Corona,.55f),.1f);
        // The plait: three strands that cross over one another six times, each in six tapering lengths.
        Color[] strand=[tailA,tailB,tailC];
        for(int s=0;s<3;s++){
            Vector3 At(int j){float u=j/6f,phase=u*MathF.Tau*1.5f+s*MathF.Tau/3;return hand-ahead*(.3f+1.5f*u)+(SZ*MathF.Cos(phase)+left*MathF.Sin(phase))*(.2f*(1-.4f*u));}
            for(int j=0;j<6;j++)Ob(f.Limb($"Strand {s}/{j}",At(j),At(j+1),.14f-.015f*j,strand[s],Surface.Mint,kind:j==5?Shape.Cone:Shape.Cylinder),.08f+.015f*j).Lavish=j%2==1&&s==2;
        }
        HcWake(f,"Pale wake",course,go,fly,6,.9f,glow,deep);
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Goes out",chest,3.2f,Colors.White.Lerp(tailA,.3f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var ring=f.Add("Pale ring",Shape.Torus,chest,.45f,.45f,glow,Surface.Plain,default,.85f);ring.Thickness=.05f;ring.Segments=28;Brief(ring,last,.34f);ring.GrowTo=3.4f;
        // Undone: each strand goes its own way round the foe, one high, one middling, one low.
        for(int s=0;s<3;s++){
            float height=.5f-.5f*s,turnWay=s%2==0?1:-1;
            for(int j=0;j<5;j++){
                float lag=.02f*j;var piece=f.Ovoid($"Loose strand {s}/{j}",chest,SZ,.2f-.025f*j,.24f-.03f*j,strand[s],Surface.Mint);
                for(int k=0;k<=10;k++){float v=k/10f,b=turnWay*v*MathF.Tau*1.2f+s*2.1f;piece.Path.Add(chest+new Vector3((.5f+.5f*v)*MathF.Cos(b),(.5f+.5f*v)*MathF.Sin(b),height+.3f*v));}
                Brief(piece,last+lag,.5f);piece.Lavish=j>=3||s==2&&j>0;
            }
        }
        for(int i=0;i<3;i++){var chill=f.Light($"Grave chill {i}",chest+SpScatter(i,.35f),1.4f,i==1?glow:tailA,Surface.Smoke,.5f);Brief(chill,last+.05f*i,.75f,.5f);chill.Travel=SZ*.7f;chill.GrowTo=1.8f;chill.Lavish=i==2;}
        Brief(f.Floor("Haunted",foot+SZ*.1f,2.4f,tailA,Surface.Sundial,.8f),last,.85f,.3f).SpinDegreesPerSecond=90;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Restless Spirit · Mend · circling wisps ──────────────────────────────
    // Three green wisps, each a bright head on a long tail, are sent to
    // every ally. They circle it at three heights, drawing in, and go into
    // its chest one after another.
    float F69HcMend(Casting c)
    {
        Color green=Rgb(.4f,.95f,.55f),pale=Rgb(.85f,1,.9f),gold=Rgb(1,.92f,.55f),deep=Rgb(.06f,.3f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        HcCharge(f,c,hand,green,pale,last-.55f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float tall=SpEyes(m);
            for(int w=0;w<3;w++){
                int lane=w;float go=last-.55f+.05f*w+.03f*n,reach=.2f,orbit=.3f,dive=.1f,inAt=go+reach+orbit+dive,big=w==1?1.2f:1;
                float height=tall*(.25f+.3f*w),phase=w*2.1f+n;
                Vector3 Ring(float v)=>foot+new Vector3((.95f-.4f*v)*MathF.Cos(phase+v*MathF.Tau*1.3f),(.95f-.4f*v)*MathF.Sin(phase+v*MathF.Tau*1.3f),height);
                Vector3 Where(float t)=>t<reach?hand.Lerp(Ring(0),t/reach)+SZ*(.6f*MathF.Sin(t/reach*MathF.PI)):t<reach+orbit?Ring((t-reach)/orbit):Ring(1).Lerp(chest,Math.Min(1,(t-reach-orbit)/dive));
                var wisp=HcTour(f,$"Wisp {m}/{w}",Where,go,inAt+.03f,ahead);
                wisp.Sizes.AddRange([(0,.3f*big),(.08f,big),(reach+orbit,big),(reach+orbit+dive+.03f,.2f)]);
                Piece Wp(Piece p)=>HcSpan(On(p,wisp),go,inAt+.03f,.04f);
                var head=Wp(f.Ovoid($"Wisp head {m}/{w}",hand,ahead,.3f,.38f,w==1?pale:green,Surface.Plasma,.95f));if(w==0)head.Sparks=(pale,36,1.1f,1.1f);
                Wp(f.Limb($"Wisp tail {m}/{w}",hand-ahead*.1f,hand-ahead*1.05f,.26f,green,Surface.Plasma,.7f,Shape.Cone)).UvScroll=new(0,3);
                Wp(f.Light($"Wisp glow {m}/{w}",hand,1.1f,green,Surface.Corona,.55f)).Lavish=w==2;
                if(w==1)HcLamp(wisp,c,green,4.5f,2.4f,.03f,reach+orbit+dive);
                HcWake(f,$"Wisp trail {m}/{w}",u=>Where(reach+u*orbit),go+reach,orbit,4,.5f,pale,deep);
                Brief(f.Light($"Taken in {m}/{w}",chest,1.6f,Colors.White.Lerp(green,.4f),Surface.Starburst,.85f),inAt-.02f,.2f,.3f).Lavish=w!=2;
            }
            HcBurst(c,HcWorld(m),born+last,2,0);
            Brief(f.Floor($"Mend ground {m}",foot+SZ*.1f,2.2f,green,Surface.Accretion,.75f),last-.2f,.9f,.3f).SpinDegreesPerSecond=140;
            var mend=f.Light($"Mended {m}",foot+SZ*1,1.8f,gold,Surface.Corona,.6f);Brief(mend,last+.05f,.6f,.6f);mend.Travel=SZ*.6f;mend.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+last-.55f;
    }

    // ── Restless Spirit · Spirit Walk · walking footprints ───────────────────
    // Glowing blue footprints, a sole, a heel and five toes each, come up
    // in the grass one after another, left and right, as if someone unseen
    // were walking from the spirit to every ally. Two faint shins stride
    // above the newest print, and the walker steps into the ally.
    float F69HcSpiritWalk(Casting c)
    {
        Color blue=Rgb(.35f,.7f,1),pale=Rgb(.8f,.92f,1),leg=Rgb(.6f,.8f,1),deep=Rgb(.08f,.2f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.55f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var self=W(c.Source-c.Centre);
        HcCharge(f,c,hand,blue,pale,last-.6f);
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var foot=HcFoot(c,m);
            var flat=foot-self;flat.Z=0;float far=flat.Length();bool same=far<.6f;
            var d=same?ahead:flat.Normalized();var from=same?self-d*2.2f:self+d*.7f;var to=foot-d*.35f;var side=new Vector3(-d.Y,d.X,0);
            int steps=Math.Clamp((int)MathF.Round((to-from).Length()/.75f),3,7);float pace=.5f/steps,first=last-.56f+.03f*n;
            var prints=new Vector3[steps+1];
            for(int i=0;i<=steps;i++)prints[i]=from.Lerp(to,i/(float)steps)+side*(.2f*(i%2*2-1))+SZ*.07f;
            for(int i=0;i<=steps;i++){
                float when=first+pace*i,until=when+.55f;var at=prints[i];int footSide=i%2*2-1;
                // The print.
                HcGrow(f.Ovoid($"Sole {m}/{i}",at+d*.08f,SZ,.3f,.05f,blue,Surface.Plasma,.9f),when,.05f,until,.3f).Lavish=i%2==1&&i<steps;
                HcGrow(f.Ovoid($"Heel {m}/{i}",at-d*.16f,SZ,.2f,.05f,blue,Surface.Plasma,.9f),when,.05f,until,.3f).Lavish=i%2==1&&i<steps;
                for(int t=0;t<5;t++){
                    var toe=f.Ovoid($"Toe {m}/{i}/{t}",at+d*(.27f-.02f*MathF.Abs(t-1))+side*(footSide*(.11f-.055f*t)),SZ,.09f-.01f*t,.05f,pale,Surface.Plasma,.9f);
                    HcGrow(toe,when+.01f*t,.04f,until,.3f);toe.Lavish=t>=3||i%2==1&&i<steps;
                }
                var flare=f.Floor($"Step {m}/{i}",at+SZ*.03f,.7f,pale,Surface.Wave,.8f);Brief(flare,when,.35f,.4f);flare.GrowTo=2;flare.Lavish=i%2==0;
            }
            // The shins: two tapering legs that take turns to stand over the newest print.
            for(int k=0;k<2;k++){
                int mine=k;
                Vector3 Stride(float t){
                    float step=t/pace;int index=Math.Clamp((int)MathF.Floor(step),0,steps);int on=index-((index+mine)%2);on=Math.Clamp(on,0,steps);int next=Math.Clamp(on+2,0,steps);
                    float u=Math.Clamp((step-on)/2,0,1);return prints[on].Lerp(prints[next],u)+SZ*(.3f*MathF.Sin(u*MathF.PI));
                }
                var shin=HcTour(f,$"Shin {m}/{k}",Stride,first,first+pace*steps+.12f);
                shin.Sizes.AddRange([(0,.3f),(.08f,1),(pace*steps,1),(pace*steps+.12f,.3f)]);
                var o=Stride(0);
                HcSpan(On(f.Limb($"Shin bone {m}/{k}",o+SZ*.95f,o+SZ*.08f,.3f,leg,Surface.Plasma,.5f,Shape.Cone),shin),first,first+pace*steps+.12f,.1f);
                HcSpan(On(f.Ovoid($"Foot {m}/{k}",o+d*.1f+SZ*.07f,d,.2f,.4f,leg,Surface.Plasma,.6f),shin),first,first+pace*steps+.12f,.1f).Lavish=k==1;
                if(k==0)HcLamp(shin,c,blue,4,2.2f,.03f,pace*steps);
            }
            HcWake(f,$"Walker {m}",u=>from.Lerp(to,u)+SZ*.7f,first,pace*steps,4,.8f,pale,deep);
            float arrive=first+pace*steps;
            HcBurst(c,Places[m]+Vector3.Up*.6f,born+arrive,2,0);
            Brief(f.Light($"Stepped in {m}",foot+SZ*.8f,2.2f,Colors.White.Lerp(blue,.4f),Surface.Starburst,.85f),arrive-.02f,.24f,.3f);
            Brief(f.Streak($"Risen {m}",foot+SZ*.2f,foot+SZ*(SpEyes(m)+.9f),.8f,pale,.5f,Surface.Slipstream),arrive,.45f,.5f);
            var swift=f.Light($"Fleet {m}",foot+SZ*1,1.8f,blue,Surface.Corona,.55f);Brief(swift,arrive+.1f,.6f,.6f);swift.Travel=SZ*.6f;swift.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+last-.6f;
    }

    // ── Plague Walker · Blight · rolling head ────────────────────────────────
    // A rotten head with a few tufts of hair, one eye and a slack jaw is
    // bowled along the ground at the enemy, green gas pouring from its
    // neck as it rolls. It fetches up among them and bursts, and the gas
    // settles on every foe.
    float F72HcBlight(Casting c)
    {
        Color flesh=Rgb(.45f,.6f,.35f),rot=Rgb(.28f,.36f,.2f),bone=Rgb(.62f,.6f,.5f),hair=Rgb(.14f,.12f,.1f),gas=Rgb(.5f,.9f,.25f),pale=Rgb(.8f,1,.5f),murk=Rgb(.14f,.26f,.08f),eyec=Rgb(.9f,.9f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,roll=.4f,go=last-roll-.12f,stop=go+roll,burst=last-.08f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var self=W(c.Source-c.Centre);
        var start=self+ahead*1+SZ*.45f;var end=-ahead*.5f+SZ*.45f;
        Vector3 Bowl(float u)=>start.Lerp(end,u)+SZ*(.25f*MathF.Abs(MathF.Sin(u*MathF.PI*3))*(1-u))+left*(.3f*MathF.Sin(u*MathF.PI));
        HcCharge(f,c,hand,gas,pale,go);
        var head=HcRide(f,"Head",Bowl,.05f,go,roll);
        // It rolls forward over and over, and stops.
        head.Animate=(p,t)=>{float u=Math.Clamp((t-(go-.05f))/roll,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(left,u*MathF.Tau*2.5f);p.Node.Scale=size;};
        head.Sizes.AddRange([(0,.1f),(.2f,1.1f),(stop-.05f,1.2f),(burst-.05f-.06f,1.35f),(burst-.05f,.1f)]);
        HcLamp(head,c,gas,6,3,.08f,burst-.05f);
        Piece Hd(Piece p,float from=.05f)=>HcSpan(On(p,head),from,burst,.02f);
        Hd(f.Ovoid("Skull",start,ahead,.8f,.85f,flesh,Surface.Runestone));
        Hd(f.Ovoid("Brow",start+ahead*.28f+SZ*.14f,left,.3f,.7f,rot,Surface.Runestone),.07f);
        Hd(f.Ovoid("Good eye",start+ahead*.36f+left*.17f+SZ*.06f,ahead,.18f,.1f,eyec,Surface.Ivory),.08f);
        Hd(f.Ovoid("Empty socket",start+ahead*.36f-left*.17f+SZ*.06f,ahead,.2f,.1f,hair,Surface.Runestone),.08f);
        Hd(f.Limb("Nose hole",start+ahead*.42f-SZ*.04f,start+ahead*.38f-SZ*.16f,.1f,hair,Surface.Runestone,kind:Shape.Cone),.08f);
        var jaw=On(f.Hub("Jaw",start-ahead*.05f-SZ*.2f),head);jaw.Hinge=left;for(int j=0;j<=10;j++)jaw.Turn.Add((go-.05f+j*.045f,j%2==0?6:30));
        HcSpan(On(f.Ovoid("Jawbone",start+ahead*.22f-SZ*.36f,ahead,.5f,.6f,rot,Surface.Runestone),jaw),.07f,burst,.02f);
        for(int i=-1;i<=1;i++)HcSpan(On(f.Limb($"Tooth {i}",start+ahead*.4f+left*(i*.12f)-SZ*.3f,start+ahead*.42f+left*(i*.12f)-SZ*.16f,.08f,bone,Surface.Ivory,kind:Shape.Cone),jaw),.09f,burst,.02f).Lavish=i!=0;
        for(int i=0;i<4;i++){float a=-1+.6f*i;Hd(f.Limb($"Hair {i}",start+SZ*.36f+left*(.3f*MathF.Sin(a))-ahead*.1f,start+SZ*.75f+left*(.5f*MathF.Sin(a))-ahead*(.3f+.1f*i),.1f,hair,Surface.Runestone,kind:Shape.Cone),.09f).Lavish=i%2==1;}
        Hd(f.Ovoid("Neck stump",start-ahead*.4f-SZ*.1f,ahead,.44f,.2f,rot*.6f,Surface.Runestone),.07f);
        var vent=Hd(f.Light("Neck gas",start-ahead*.5f,1.2f,gas,Surface.Corona,.6f),.1f);vent.Sparks=(pale,36,1.4f,1.1f);
        HcWake(f,"Gas behind",Bowl,go,roll,8,1.2f,pale,murk);
        for(int i=0;i<3;i++){
            float u=.17f+.33f*i;var at=Bowl(u);at.Z=.09f;
            var bump=f.Floor($"Bounce {i}",at,.9f,gas,Surface.Wave,.75f);Brief(bump,go+roll*u,.4f,.4f);bump.GrowTo=2;bump.Lavish=i==1;
        }
        HcBurst(c,c.Centre+Vector3.Up*.5f,born+burst,7,28);
        Brief(f.Light("Burst",end,4.2f,Colors.White.Lerp(gas,.4f),Surface.Starburst,.95f),burst-.02f,.3f,.3f);
        var wave=f.Add("Gas front",Shape.Torus,end-SZ*.3f,.6f,.6f,pale,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,burst,.45f);wave.GrowTo=(c.Spread+1.6f)/.6f;
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var bit=f.Limb($"Bit {i}",end,end+SZ*.2f,.22f-.02f*i,i%2==0?flesh:bone,Surface.Runestone,kind:Shape.FacetedBlade);
            Arc(bit,end,new Vector3(1.6f*MathF.Cos(a),1.6f*MathF.Sin(a),.08f)+end*.3f,.9f,7);Brief(bit,burst,.5f);bit.SwingDegrees=360;bit.Lavish=i%2==1;
        }
        HcLamp(f.Hub("Gas lamp",end+SZ*.6f),c,gas,9,3,burst,last+.5f);
        Brief(f.Floor("Gassed ground",SZ*.09f,c.Spread*2+2.4f,gas,Surface.Accretion,.6f),burst+.04f,1,.3f).SpinDegreesPerSecond=40;
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            var drift=HcLob(end+SZ*.4f,chest,.5f);
            HcWake(f,$"Drift {m}",drift,burst,last-burst+.1f,4,1,pale,murk);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Gassed {m}",chest,2.4f,Colors.White.Lerp(gas,.4f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var cling=f.Light($"Settling {m}/{i}",chest+SpScatter(i+n,.4f)+SZ*.4f,1.4f,i==1?pale:gas,Surface.Smoke,.5f);Brief(cling,last+.05f*i,.8f,.5f);cling.Travel=-SZ*.4f;cling.GrowTo=1.9f;cling.Lavish=i==2;}
            for(int i=0;i<2;i++){var pock=f.Ovoid($"Boil {m}/{i}",chest+cam_(c)*.4f+SpScatter(i+n,.2f),cam_(c),.16f,.08f,gas,Surface.Plasma,.9f);HcGrow(pock,last+.1f+.1f*i,.08f,last+.7f,.25f);pock.Lavish=i==1;}
            Brief(f.Floor($"Blighted {m}",foot+SZ*.1f,2.3f,gas,Surface.Fracture,.7f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }
    Vector3 cam_(Casting c)=>HcCam(c);

    // ── Plague Walker · Septic Touch · unfolding bone arm ────────────────────
    // A skeleton's arm as long as the field unfolds from the walker: the
    // upper bone swings down, the two bones of the forearm swing out from
    // it, and four bony fingers open at the end. The fingertips touch the
    // target, and a light runs back up the arm bone by bone.
    float F72HcSepticTouch(Casting c)
    {
        Color bone=Rgb(.62f,.6f,.5f),old=Rgb(.42f,.4f,.3f),sick=Rgb(.5f,.95f,.3f),pale=Rgb(.85f,1,.55f),murk=Rgb(.14f,.26f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,unfold=.34f,go=last-unfold,draw=last+.1f,home=last+.55f,gone=home+.25f;
        c.Beats(formed:born+.3f,act:hit-unfold,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var shoulder=hand+SZ*.5f;var touch=chest-ahead*.3f;var way=(touch-shoulder).Normalized();float span=(touch-shoulder).Length();
        var hingeAxis=way.Cross(SZ).Normalized();float upper=span*.45f,fore=span*.4f,handLength=span*.15f;
        var elbow=shoulder+way*upper;var wrist=elbow+way*fore;
        HcCharge(f,c,hand,sick,pale,go);
        HcLamp(f.Hub("Shoulder lamp",shoulder),c,sick,5,2.6f,.1f,gone);
        // Built straight along the reach; the hinges hold it folded until the moment.
        var arm=f.Hub("Upper arm",shoulder);arm.Hinge=hingeAxis;arm.Turn.AddRange([(0,-80),(go,-78),(go+unfold*.6f,-8),(last,0),(home,0),(gone,-70)]);
        arm.Sizes.AddRange([(0,.1f),(.26f,1),(gone-.1f,1),(gone,.3f)]);
        Piece Ar(Piece p,float from)=>HcSpan(On(p,arm),from,gone,.12f);
        Ar(f.Limb("Humerus",shoulder,elbow,.2f,bone,Surface.Ivory),.05f);
        Ar(f.Ovoid("Shoulder ball",shoulder,SZ,.34f,.34f,old,Surface.Ivory),.04f);
        Ar(f.Ovoid("Elbow knob",elbow,SZ,.3f,.3f,old,Surface.Ivory),.08f);
        var lower=On(f.Hub("Forearm",elbow),arm);lower.Hinge=hingeAxis;lower.Turn.AddRange([(0,150),(go+unfold*.3f,146),(last-.03f,6),(last,0),(home,0),(gone,120)]);
        Piece Fa(Piece p,float from)=>HcSpan(On(p,lower),from,gone,.12f);
        var twin=hingeAxis*.09f;
        Fa(f.Limb("Radius",elbow+twin,wrist+twin*.6f,.11f,bone,Surface.Ivory),.1f);
        Fa(f.Limb("Ulna",elbow-twin,wrist-twin*.6f,.1f,old,Surface.Ivory),.11f);
        Fa(f.Ovoid("Wrist bones",wrist,way,.26f,.2f,old,Surface.Ivory),.12f);
        // Four fingers of three bones each, and a thumb of two, that open as the arm comes straight.
        for(int i=0;i<5;i++){
            bool thumb=i==4;var spread=thumb?hingeAxis*.2f-SZ*.1f:hingeAxis*((i-1.5f)*.1f)+SZ*.02f;var along=thumb?(way+hingeAxis*.8f).Normalized():(way+hingeAxis*((i-1.5f)*.12f)).Normalized();
            var knuckle=wrist+way*.12f+spread;
            var digit=On(f.Hub($"Digit {i}",knuckle),lower);digit.Hinge=along.Cross(SZ).Normalized();digit.Turn.AddRange([(0,70),(last-.1f,64),(last,-6),(home,0)]);
            int bones=thumb?2:3;float each=handLength*(thumb?.3f:.33f);
            for(int j=0;j<bones;j++){
                var from=knuckle+along*(each*j);var to=knuckle+along*(each*(j+1)-.02f);
                HcSpan(On(f.Limb($"Phalanx {i}/{j}",from,to,.07f-.01f*j,j%2==0?bone:old,Surface.Ivory,kind:j==bones-1?Shape.Cone:Shape.Cylinder),digit),.12f,gone,.12f).Lavish=i%2==1&&j==1;
            }
        }
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Touched",touch,3,Colors.White.Lerp(sick,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var stain=f.Floor("Infected",foot+SZ*.1f,2.4f,sick,Surface.Accretion,.75f);Brief(stain,last,.9f,.3f);stain.SpinDegreesPerSecond=-170;
        for(int i=0;i<3;i++){var fume=f.Light($"Septic fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:murk,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        // The light that runs back: wrist, forearm, elbow, upper arm, shoulder, each lit in turn.
        Vector3[] stations=[touch,wrist,elbow.Lerp(wrist,.5f),elbow,shoulder.Lerp(elbow,.5f),shoulder];
        for(int i=0;i<stations.Length-1;i++){
            float when=draw+(home-draw)*i/(stations.Length-1f);
            var lit=f.Limb($"Lit bone {i}",stations[i],stations[i+1],.3f,sick,Surface.Plasma,.6f);Brief(lit,when,.22f,.6f);lit.Lavish=i%2==1;
        }
        var mote=f.Ovoid("Stolen mote",touch,SZ,.32f,.36f,pale,Surface.Plasma,.95f);mote.Path.AddRange(stations);mote.Duration=home-draw;HcSpan(mote,draw,home,.05f);mote.Sparks=(pale,36,1.3f,1.1f);
        var carried=f.Hub("Mote lamp",touch);carried.StartAt=draw;carried.Path.AddRange([touch,shoulder]);carried.PathAt.AddRange([0,home-draw]);HcLamp(carried,c,sick,5,3,0,home-draw);
        HcWake(f,"Drawn back",u=>touch.Lerp(shoulder,u),draw,home-draw,6,.7f,pale,murk);
        Brief(f.Light("Taken",shoulder,2.6f,Colors.White.Lerp(sick,.4f),Surface.Starburst,.85f),home-.02f,.28f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Hatchling · Spark · flame dragonet ───────────────────────────────────
    // The hatchling coughs and a dragon no bigger than a hand, made of
    // flame, comes out: a body, a horned head, two beating wings and a
    // curl of tail. It flutters across in a wobbling line, nips the target
    // and is gone in a puff of fire.
    float F74HcDragonet(Casting c)
    {
        Color flame=Rgb(1,.35f,.1f),orange=Rgb(1,.6f,.15f),yolk=Rgb(1,.9f,.45f),hornc=Rgb(.3f,.12f,.08f),ash=Rgb(.3f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.3f,go=last-fly;
        c.Beats(formed:born+.26f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c)+ahead*.4f;
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        Vector3 Road(float u)=>mouth.Lerp(chest,u)+SZ*(.5f*MathF.Sin(u*MathF.PI)+.2f*MathF.Sin(u*MathF.Tau*3)*(1-u))+left*(.3f*MathF.Sin(u*MathF.Tau*2)*(1-u));
        HcCharge(f,c,hand,flame,yolk,go);
        Brief(f.Light("Cough",mouth,1.8f,Colors.White.Lerp(flame,.4f),Surface.Starburst,.9f),go-.03f,.22f,.3f);
        var wyrm=HcRide(f,"Dragonet",Road,.06f,go,fly,ahead);
        wyrm.Sizes.AddRange([(0,.1f),(.16f,1.5f),(go-.06f,1.6f),(last-.06f,2)]);
        HcLamp(wyrm,c,flame,5.5f,3.6f,.08f,last-.06f);
        Piece Dg(Piece p,float from=.06f)=>HcSpan(On(p,wyrm),from,last,.03f);
        var body=Dg(f.Ovoid("Body",mouth,ahead,.26f,.5f,flame,Surface.Plasma,.9f));body.Sparks=(yolk,36,1.5f,1.1f);
        Dg(f.Ovoid("Belly",mouth-SZ*.05f,ahead,.2f,.4f,yolk,Surface.Plasma,.95f),.08f);
        Dg(f.Limb("Neck",mouth+ahead*.2f,mouth+ahead*.4f+SZ*.12f,.14f,orange,Surface.Plasma,.9f),.08f);
        Dg(f.Ovoid("Head",mouth+ahead*.5f+SZ*.14f,ahead,.18f,.26f,flame,Surface.Plasma,.95f),.09f);
        for(int k=-1;k<=1;k+=2){
            Dg(f.Limb($"Horn {k}",mouth+ahead*.42f+left*(k*.05f)+SZ*.2f,mouth+ahead*.28f+left*(k*.1f)+SZ*.36f,.05f,hornc,Surface.Runestone,kind:Shape.Cone),.1f);
            var flap=On(f.Hub($"Wing {k}",mouth+ahead*.08f+SZ*.08f),wyrm);flap.Hinge=ahead;
            for(int j=0;j<=14;j++)flap.Turn.Add((j*.045f,k*(j%2==0?50:-30)));
            HcSpan(On(f.Limb($"Wing spar {k}",mouth+ahead*.08f+SZ*.08f,mouth+left*(k*.5f)+SZ*.2f,.05f,hornc,Surface.Runestone,kind:Shape.Cone),flap),.1f,last,.03f);
            HcSpan(On(f.Ovoid($"Wing skin {k}",mouth+left*(k*.28f)-ahead*.06f+SZ*.12f,SZ,.44f,.03f,orange,Surface.Plasma,.8f),flap),.1f,last,.03f);
        }
        Vector3[] curl=[mouth-ahead*.22f,mouth-ahead*.5f-SZ*.04f,mouth-ahead*.7f+SZ*.1f,mouth-ahead*.72f+SZ*.3f];
        for(int i=0;i<3;i++)Dg(f.Limb($"Tail {i}",curl[i],curl[i+1],.12f-.03f*i,i==2?yolk:orange,Surface.Plasma,.9f,i==2?Shape.Cone:Shape.Cylinder),.09f+.02f*i);
        Dg(f.Light("Dragonet glow",mouth,1.5f,flame,Surface.Corona,.55f),.1f);
        HcWake(f,"Smoke trail",Road,go,fly,7,.7f,yolk,ash);
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Nip",chest,3,Colors.White.Lerp(flame,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The puff: a ball of fire that swells and thins, and five tongues off it.
        var puff=f.Ovoid("Puff",chest,SZ,.6f,.6f,orange,Surface.Plasma,.7f);Brief(puff,last,.34f,.4f);puff.GrowTo=2.4f;puff.UvScroll=new(.5f,1);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var out_=SZ*MathF.Cos(a)+left*MathF.Sin(a);
            var tongue=f.Limb($"Tongue {i}",chest+out_*.2f,chest+out_*(.9f+.2f*(i%2)),.3f,i%2==0?flame:yolk,Surface.Plasma,.8f,Shape.Cone);Brief(tongue,last,.34f,.3f);tongue.UvScroll=new(0,3);tongue.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var smoke=f.Light($"Smoke {i}",chest+SpScatter(i,.3f),1.3f,ash,Surface.Smoke,.5f);Brief(smoke,last+.1f+.06f*i,.7f,.5f);smoke.Travel=SZ*.7f;smoke.GrowTo=1.8f;smoke.Blend=Blend.Alpha;smoke.Lavish=i==1;}
        Brief(f.Floor("Singed",foot+SZ*.1f,2.3f,flame,Surface.Fracture,.8f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Hatchling · Nova · hatching egg ──────────────────────────────────────
    // A speckled egg is lobbed into the middle of the enemy and stands
    // rocking on its end. Cracks run round it and show fire inside, and it
    // hatches in a burst: pieces of shell fly into every foe and a ball of
    // flame goes up where it stood.
    float F74HcEgg(Casting c)
    {
        Color shell=Rgb(.66f,.62f,.52f),speck=Rgb(.5f,.25f,.15f),flame=Rgb(1,.4f,.1f),yolk=Rgb(1,.9f,.45f),ash=Rgb(.3f,.18f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.28f,go=last-.58f,land=go+fly,hatch=last-.1f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var seat=SZ*.62f;var course=HcLob(hand,seat,1.5f);
        HcCharge(f,c,hand,flame,yolk,go);
        var egg=HcRide(f,"Egg",course,.04f,go,fly);
        // It tumbles in the air and rocks on the ground.
        egg.Animate=(p,t)=>{float local=t+.04f;var size=p.Node.Scale;p.Node.Basis=local<land?new Basis(left,(local-go)*9):new Basis(left,.25f*MathF.Sin((local-land)*34)*(1+2*(local-land)));p.Node.Scale=size;};
        egg.Sizes.AddRange([(0,.1f),(.22f,1),(land-.04f,1.3f),(hatch-.04f-.05f,1.4f),(hatch-.04f,.1f)]);
        HcLamp(egg,c,flame,7,3.2f,land-.04f,hatch-.04f);
        Piece Eg(Piece p,float from=.04f)=>HcSpan(On(p,egg),from,hatch,.02f);
        Eg(f.Ovoid("Shell",hand,SZ,.85f,1.15f,shell,Surface.Ivory)).Segments=24;
        for(int i=0;i<7;i++){
            float z=.4f-.13f*i,r=MathF.Sqrt(Math.Max(.02f,.18f-z*z*.5f)),a=i*2.4f;
            Eg(f.Ovoid($"Speckle {i}",hand+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z),new Vector3(MathF.Cos(a),MathF.Sin(a),z*.5f).Normalized(),.14f+.05f*(i%3),.05f,speck,Surface.Ivory),.08f).Lavish=i%2==1;
        }
        // The cracks: a crooked line round the middle that shows fire, a length at a time.
        for(int i=0;i<8;i++){
            float a0=i*MathF.Tau/8,a1=(i+1)*MathF.Tau/8;
            Vector3 Rim(float a,int k)=>hand+new Vector3(.44f*MathF.Cos(a),.44f*MathF.Sin(a),.05f+.1f*(k%2*2-1));
            var crack=Eg(f.Limb($"Crack {i}",Rim(a0,i),Rim(a1,i+1),.05f,yolk,Surface.Plasma,.95f),land+.02f+.025f*i);crack.Lavish=i%2==1;
        }
        var within=Eg(f.Light("Fire within",hand,1.6f,flame,Surface.Corona,.6f),land+.05f);within.FlashEvery=.12f;within.FlashOn=.09f;within.Sparks=(yolk,36,1.4f,1.1f);
        HcWake(f,"Egg wake",course,go,fly,5,.9f,yolk,ash);
        HcBurst(c,c.Centre+Vector3.Up*.3f,born+land,3,8);
        var nest=f.Floor("Dent",SZ*.09f,1.4f,ash,Surface.Fracture,.8f);nest.Blend=Blend.Alpha;HcSpan(nest,land,last+.6f,.3f);
        // The hatching.
        HcBurst(c,c.Centre+Vector3.Up*.7f,born+hatch,8,34);
        Brief(f.Light("Hatched",seat,4.6f,Colors.White.Lerp(flame,.3f),Surface.Starburst,.95f),hatch-.02f,.3f,.3f);
        var wave=f.Add("Fire front",Shape.Torus,seat-SZ*.4f,.6f,.6f,yolk,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,hatch,.45f);wave.GrowTo=(c.Spread+1.6f)/.6f;
        var ball=f.Ovoid("Fireball",seat,SZ,1,1,flame,Surface.Plasma,.75f);Brief(ball,hatch,.45f,.4f);ball.GrowTo=2.6f;ball.Travel=SZ*1;ball.UvScroll=new(.4f,1.2f);
        var heart=f.Ovoid("Fireball heart",seat,SZ,.6f,.6f,yolk,Surface.Plasma,.9f);Brief(heart,hatch,.36f,.4f);heart.GrowTo=2.2f;heart.Travel=SZ*1.1f;
        HcLamp(f.Hub("Fireball lamp",seat+SZ*.8f),c,flame,10,3.8f,hatch,last+.4f);
        Brief(f.Floor("Burnt ground",SZ*.1f,c.Spread*2+2.4f,flame,Surface.Fracture,.6f),hatch+.04f,.95f,.3f);
        // Two cups of shell left rocking where it stood, and the pieces that fly.
        for(int k=-1;k<=1;k+=2){
            var cup=f.Ovoid($"Shell cup {k}",SZ*.2f+left*(k*.5f),(SZ+left*(k*.5f)).Normalized(),.7f,.3f,shell,Surface.Ivory);cup.Path.AddRange([seat,SZ*.2f+left*(k*.5f),SZ*.2f+left*(k*.5f)]);cup.PathAt.AddRange([0,.14f,.7f]);cup.SwingDegrees=k*60;HcSpan(cup,hatch,last+.6f,.25f);
        }
        int pieces=Math.Max(6,c.Marks.Length*2);
        for(int i=0;i<pieces;i++){
            bool aimed=i<c.Marks.Length;float a=i*MathF.Tau/pieces+.3f;
            var to=aimed?HcChest(c,c.Marks[i]):new Vector3((c.Spread+.6f)*MathF.Cos(a),(c.Spread+.6f)*MathF.Sin(a),.1f);
            var piece=f.Ovoid($"Shell piece {i}",seat,(SZ+SX*.6f).Normalized(),.4f-.03f*(i%4),.06f,i%3==0?speck:shell,Surface.Ivory);
            Arc(piece,seat,to,aimed?.4f:.9f,7);piece.Duration=aimed?last-hatch:.34f;HcSpan(piece,hatch,hatch+piece.Duration+.02f,.04f);piece.SwingDegrees=400;piece.Lavish=!aimed&&i%2==1;
            var fire=f.Streak($"Shell fire {i}",seat,to,.26f,i%2==0?flame:yolk,.55f,Surface.Slipstream);Brief(fire,hatch+.03f,.3f,.5f);fire.Lavish=!aimed;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Struck {m}",chest,2.6f,Colors.White.Lerp(flame,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            for(int i=0;i<2;i++){
                var lick=f.Limb($"Alight {m}/{i}",chest+SpScatter(i+n,.3f)-SZ*.3f,chest+SpScatter(i+n,.3f)+SZ*(.6f+.2f*i),.34f,i==1?yolk:flame,Surface.Plasma,.7f,Shape.Cone);
                HcGrow(lick,last+.05f*i,.1f,last+.7f,.3f);lick.UvScroll=new(0,3);lick.FlashEvery=.14f;lick.FlashOn=.11f;lick.Lavish=i==1;
            }
            Brief(f.Floor($"Seared {m}",foot+SZ*.11f,2.2f,flame,Surface.Corona,.6f),last,.75f,.4f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }
}
