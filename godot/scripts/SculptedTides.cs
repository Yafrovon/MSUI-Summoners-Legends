using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    // Coral Chorus. A single reef blossoms from its middle. Each pipe
    // answers the last one, then the party hears a single sustained chord.
    float CoralChorus(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.89f,hit-.52f,hit+.16f,hit+1.02f);
        var near=HcCam(c);var side=SZ.Cross(near);
        var (hand,_,_)=HcFrame(c);
        var f=c.Stage(0,c.Centre);
        var upstage=new Vector3(-near.X,0,near.Y);
        var mid=W(K9Open(c.Centre+upstage*3.43f,1.67f,upstage)-c.Centre);
        var rose=new Color("ce2b38");var peach=new Color("fb8854");var amber=new Color("ffc474");
        var tide=new Color("064253");var foam=new Color("67e6e7");
        HcCharge(f,c,hand,rose,amber,.51f);
        HcWake(f,"Bringing the reef",HcLob(hand,mid+SZ*.16f,.65f),.22f,.32f,12,.52f,amber,tide);
        Ground(f,mid,5.02f,tide,foam,true,2.62f);
        // Only the coral and the dark holes keep their colour. The sound
        // waves, highlights and motes pick up the caster's element.
        for(int i=-4;i<=4;i++){
            int n=Math.Abs(i);
            float start=.28f+n*.062f+(i<0?.04f:0),note=.81f+.044f*(i+4);
            float h=2.92f-.39f*n+.17f*MathF.Cos(5*i);
            var stem=mid+side*(i*.38f)+near*(.09f*n*n-.42f);
            var pipe=f.Hub("Organ coral",stem);
            float sway=i*.066f;
            pipe.Animate=(p,t)=>{
                float rise=Mathf.SmoothStep(start,start+.34f,t);
                float drain=Mathf.SmoothStep(1.82f+start*.26f,2.31f,t);
                float sing=MathF.Sin(Mathf.SmoothStep(note,note+.29f,t)*MathF.PI);
                float height=Math.Max(.001f,rise*(1-drain));
                p.Node.Basis=new Basis(near,sway*(.6f+.41f*rise)+sing*.091f)
                    .Scaled(new Vector3(.81f+height*.19f,.81f+height*.19f,height*(1+.16f*sing)));
                p.Node.Position-=SZ*((1-rise)*.32f+drain*.41f);
            };
            var tip=SZ*h;
            var body=new[]{-SZ*.21f,SZ*(h*.23f)-near*.12f,SZ*(h*.55f)+side*.11f,tip};
            Forged(f,pipe,"Fluted column",body,near,'J',.28f,rose.Lerp(peach,n*.16f),Surface.Mint);
            for(int s=-1;s<=1;s+=2){
                var fork=SZ*(h*.37f);
                var reach=side*(.31f*s)+near*.26f;
                Forged(f,pipe,"Polyp",[fork,fork+reach,fork+reach*1.06f+SZ*.42f],near,'V',.118f,peach,Surface.Ivory);
                var pearl=On(f.Ovoid("Pearl",stem+fork+reach*1.06f+SZ*.42f,SZ,.169f,.22f,amber,Surface.Ivory),pipe);
                pearl.Natural=true;
            }
            var lip=On(f.Add("Lip",Shape.Torus,stem+tip,.53f,.53f,peach,Surface.Ivory),pipe);
            lip.Thickness=.38f;lip.Natural=true;
            On(f.Ovoid("Bore",stem+tip-SZ*.04f,SZ,.38f,.092f,tide,Surface.Plain),pipe).Natural=true;
            var air=Brief(On(f.Light("Breath",stem+tip+SZ*.16f,1.13f,amber,Surface.Plasma,.86f),pipe),note,.48f,.25f);
            air.Sparks=(amber,12,.94f,.96f);
            var ring=Brief(On(f.Add("Overtone",Shape.Torus,stem+tip,.46f,.46f,amber,Surface.Plain,default,.86f),pipe),note,.57f);
            ring.Thickness=.063f;ring.Travel=SZ*.71f;ring.GrowTo=2.16f;
        }
        HcLamp(f.Hub("Reef glow",mid+SZ*1.7f),c,peach,5.5f,3.5f,.39f,2.05f);
        foreach(var m in c.Marks){
            var target=HcChest(c,m);var origin=mid+SZ*1.68f;
            var path=HcBend(origin,target,SZ*.71f+side*((target-mid).Dot(side)*.31f));
            var wave=HcRide(f,"Resonance",path,0,hit-.47f,.47f,SX);
            for(int j=0;j<3;j++){
                var echo=On(f.Add("Chord",Shape.Torus,origin-SX*(j*.23f),1.13f-.17f*j,1.13f-.17f*j,
                    j==0?amber:peach,Surface.Plain,Aim(SX),.92f),wave);
                echo.Thickness=.088f;
                HcGrow(echo,hit-.49f+j*.031f,.15f,hit+.16f);
            }
            HcWake(f,"Harmonics",path,hit-.47f,.47f,8,.42f,amber,rose);
            HcLamp(wave,c,amber,2.93f,1.76f,hit-.42f,hit+.31f);
            var top=target+SZ*.72f;
            for(int j=0;j<6;j++){
                var r=side.Rotated(SZ,j*MathF.Tau/6);
                var p=f.Ovoid("Reef spark",target+r*.64f-SZ*.36f,SZ,.137f,.26f,amber,Surface.Ivory);
                Arc(p,p.Origin,top+r*.29f,.26f);
                Brief(p,hit+.028f*j,.59f,.34f);
            }
        }
        return .55f;
    }

    // Moonlit Spring. The crescent travels across the clearing. Its reflection
    // washes every ally. A closed bud owes a heal and an open flower pays now.
    float MoonlitSpring(Casting c,int[]? cleansed)
    {
        float hit=c.Contact;
        c.Beats(.72f,hit-.47f,hit+.15f,hit+1.03f);
        var near=HcCam(c);var side=SZ.Cross(near);
        var (hand,_,_)=HcFrame(c);
        var f=c.Stage(0,c.Centre);
        var silver=new Color("bcecff");var indigo=new Color("392886");var lake=new Color("227ca0");
        var iris=new Color("8c73ed");var mint=new Color("79ffbd");
        HcCharge(f,c,hand,indigo,silver,.57f);
        var span=c.Marks.Select(m=>W(Places[m]-c.Centre).Dot(side)).ToArray();
        var upstage=new Vector3(-near.X,0,near.Y);
        var mid=W(K9Open(c.Centre+upstage*2.57f,1.73f,upstage)-c.Centre)+SZ*2.49f;
        var arc=HcBend(hand,mid,side*-1.36f+SZ*1.07f);
        var moon=HcRide(f,"Waxing moon",arc,0,.22f,.59f);
        moon.Animate=(p,t)=>{
            float size=Math.Max(.001f,Mathf.SmoothStep(.27f,.74f,t)*(1-Mathf.SmoothStep(1.62f,2.03f,t)));
            p.Node.Basis=(new Basis(side,-.48f)*new Basis(near,-.69f+t*.49f)).Scaled(Vector3.One*size);
        };
        Vector3 Crescent(float a)=>side*(-MathF.Cos(a)*1.12f)+SZ*MathF.Sin(a)*1.12f;
        var guide=Enumerable.Range(0,19).Select(i=>Crescent(-2.03f+i*4.06f/18)).ToArray();
        Forged(f,moon,"Lunar silver",guide,near,'A',.386f,silver,Surface.Mint);
        Forged(f,moon,"Inner shadow",guide.Select(v=>v*.79f+near*.094f).ToArray(),near,'Y',.18f,iris,Surface.Ivory);
        for(int i=0;i<9;i++){
            var at=hand+side*.69f+SZ*.16f+side.Rotated(near,i*MathF.Tau/9)*.61f;
            var star=On(f.Ovoid("Moonstone",at,SZ,.122f,.27f,silver,Surface.Ivory),moon);
            star.Sparks=(silver,4,.23f,.58f);
        }
        On(f.Ovoid("Full phase",hand+side*.69f+SZ*.16f,near,.73f,.62f,lake,Surface.Mint),moon);
        HcLamp(moon,c,silver,6,3.41f,.4f,1.98f);
        HcWake(f,"Moonrise",arc,.22f,.59f,18,.64f,silver,indigo);
        for(int i=0;i<32;i++){
            float u=i/31f;
            var dest=side*Mathf.Lerp(span.Min()-.83f,span.Max()+.83f,u)+near*MathF.Sin(i*2.4f)*.54f+SZ*.13f;
            var drop=f.Ovoid("Silver rain",mid+side*(u-.5f),SZ,.071f,.42f,silver,Surface.Plain,.79f);
            drop.Path.AddRange([drop.Origin,drop.Origin.Lerp(dest,.5f)+SZ*.83f,dest]);
            float born=.77f+.22f*MathF.Sin(u*MathF.PI);
            Brief(drop,born,.47f+.031f*(i%5),.49f).FadeOut=.071f;
            var puddle=Brief(f.Floor("Reflection",dest,1.79f,lake,Surface.Smoke,.38f),born+.42f,.91f,.33f);
            puddle.Travel=near*.48f;
        }
        foreach(int m in c.Marks){
            bool later=cleansed?.Contains(m)==true;
            var heart=HcChest(c,m);
            var at=W(Places[m]-c.Centre)+SZ*.18f+near*.84f+side*.48f;
            var bud=f.Hub(later?"Next turn":"Bloom",at);
            HcGrow(bud,hit-.24f,.31f,hit+.98f);
            if(later){
                var stain=f.Ovoid("Washed away",heart,SZ,.53f,.67f,indigo,Surface.Plasma);
                stain.Travel=SZ*1.42f+side*.36f;
                Brief(stain,hit-.25f,.59f).GrowTo=.032f;
            }
            for(int i=0;i<8;i++){
                var r=side.Rotated(SZ,MathF.Tau*i/8);
                var petal=f.Hub("Opening petal",at);
                On(petal,bud);
                petal.Hinge=SZ.Cross(r);
                // On() inherits the parent's start. Turn keys are local to that pivot.
                petal.Turn.AddRange([(.01f,8),(.5f,later?13:74)]);
                Forged(f,petal,"Water lily",[Vector3.Zero,SZ*.43f+r*.15f,SZ*(later?.83f:1.13f)],SZ.Cross(r),'A',.207f,
                    later?(i%2==0?silver:iris):(i%2==0?silver:mint),Surface.Ivory);
            }
            HcLamp(bud,c,mint,2.87f,later?.87f:2.3f,.11f,.86f);
            if(!later){
                var breath=Brief(f.Light("Instant heal",heart,1.86f,mint,Surface.Corona,.81f),hit,.58f,.13f);
                breath.Sparks=(mint,19,.94f,.84f);
            }
        }
        return .43f;
    }
}
