using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{

    // Book effects run from an explicit cast event. Keep the old combat kit intact until
    // it can emit that event. In particular, Judgement deals damage and Hush does not.
    public sealed record BookStudy(int Kind,School Element,string Title,string Caption,bool Allied=false,int Limit=99,int State=0,bool Passive=false,int Flags=0,int Slot=3,int Hits=1);
    public static readonly Dictionary<string,BookStudy> BookStudies=new(){
        ["book:Agatha"]=new(23,School.Wind,"Hush the Cathedral","Agatha   /   Scarlet Inquisitor     •     Sleep roll per target",State:3),
        ["book:Isolde"]=new(23,School.Fire,"Sentence of Flame","Isolde   /   Scarlet Inquisitor     •     Single target",Limit:1),
        ["book:Beatrice"]=new(23,School.Water,"Sanctuary","Beatrice   /   Scarlet Inquisitor     •     Party cleanse",true),
        ["book:Severine"]=new(23,School.Dark,"Private Confession","Severine   /   Scarlet Inquisitor     •     Isolate one enemy",Limit:1,State:3),
        ["book:Lucienne"]=new(23,School.Light,"Arise","Lucienne   /   Scarlet Inquisitor     •     Channel and return",true,1),
    };
    static readonly Dictionary<string,Sculptor> BookEffects=new Sculptor[]{
        new("shelf:book:Agatha","cathedral pipe organ",(v,c)=>v.Cathedral(c),0),
        new("book:Agatha","rose window",(v,c)=>v.RoseWindow(c),0),
        new("book:Isolde","cautery helix",(v,c)=>v.Cautery(c),.151f),
        new("book:Beatrice","absolving tesserae",(v,c)=>v.SanctuaryMosaic(c),0),
        new("book:Severine","knotted whisper",(v,c)=>v.Confession(c),0),
        new("book:Lucienne","sun suture",(v,c)=>v.AriseLight(c),0),
    }.ToDictionary(x=>x.Key);

    BookKits? sourceKits;
    BookKits Kits=>sourceKits??=new BookKits();
    public void UseStudyMix(bool playing)=>Kits.StudyMixPlaying=playing;
    public static float BookWeight(string key)=>BookEffects[key].Weight;
    public static Beat BookTiming(string key){
        if(key=="catalog:Sea Giant:1:Anchor Blow")return new(2.01f,1.11f,true);
        if(key=="book:Khasar")return new(2.7f,1.6f,true);
        if(key=="book:Balmar")return new(3.14f,2.08f,false);
        bool rush=BookEffects[key].Mode==CastMode.Close;
        return (BookStudies[key].Slot,rush) switch{
            (1,true)=>new(1.65f,.78f,true),(1,false)=>new(1.3f,.72f,false),
            (2,true)=>new(1.95f,.98f,true),(2,false)=>new(1.9f,1.05f,false),
            (_,true)=>new(2.4f,1.2f,true),_=>new(2.7f,1.6f,false)};
    }
    public void BookEffect(string key,Fighter actor,int[] marks,Beat timing,float rate,bool passive=false,bool interrupted=false,int[]? cleansed=null,int charges=3,IReadOnlyDictionary<int,int>? poisons=null,int? repeat=null,int? patient=null,int? affected=null)
    {
        if(marks.Length==0||!Places.ContainsKey(actor.Id))return;
        var effect=BookEffects[key];
        int tracks=Math.Clamp(charges,0,3);
        if(key=="book:Gorak")effect=effect with{Build=(v,c)=>v.ApexHunt(c,tracks)};
        if(key=="book:Noxis")effect=effect with{Build=(v,c)=>v.JawAges(c,tracks)};
        if(key=="book:Razan")effect=effect with{Build=(v,c)=>v.RaceBeast(c,tracks)};
        if(key=="book:Grond")effect=effect with{Build=(v,c)=>v.Territory(c,tracks)};
        if(key=="book:Lucienne"&&interrupted)effect=effect with{Build=(v,c)=>v.AriseLight(c,true)};
        if(key=="book:Beatrice")effect=effect with{Build=(v,c)=>v.SanctuaryMosaic(c,cleansed)};
        if(key=="book:Ilyen")effect=effect with{Build=(v,c)=>v.MoonlitSpring(c,cleansed)};
        if(key=="book:Vidar")effect=effect with{Build=(v,c)=>v.Lifeboat(c,patient)};
        if(key=="book:Elya")effect=effect with{Build=(v,c)=>v.SootRain(c,poisons)};
        if(key=="book:Amelith")effect=effect with{Build=(v,c)=>v.Sunwell(c,wellDrawing,poisons)};
        if(key=="book:Gorum")effect=effect with{Build=(v,c)=>v.SteppingBolt(c,repeat)};
        if(key=="book:Zareth")effect=effect with{Build=(v,c)=>v.BlindingEye(c,affected)};
        if(key=="book:Khuun")effect=effect with{Build=(v,c)=>v.RoyalDecree(c,affected)};
        if(key=="book:Tharn")effect=effect with{Build=(v,c)=>v.WinterLock(c,affected)};
        if(key=="book:Rime")effect=effect with{Build=(v,c)=>v.ShelfIce(c,affected)};
        if(key=="book:Vaeros")effect=effect with{Build=(v,c)=>v.JaggedRidge(c,affected)};
        effect=Dressed(key,effect);
        if(key=="book:Kalar"){
            var initial=effect.Build;
            effect=effect with{Build=(v,c)=>{
                float release=initial(v,c);
                v.BasaltVolley(c,Math.Clamp(charges,0,3));
                return release;
            }};
        }
        if(timing.Runs){
            var move=new ActionLog(actor.Id,BookStudies[key].Slot-1,BookStudies[key].Title,marks.Select(m=>new Hit(m,1,"")).ToList());
            Strike(actor,move,timing.Length*rate,false,key);
        }
        else if(!passive)SculptedStrike(effect,actor,marks,timing,rate,false,effect.Weight==0);
        else{
            var scene=NewCasting(actor,marks,timing,rate,key);
            effect.Build(this,scene);
            Stage(effect,scene);
        }
    }

    // Hush the Cathedral. The last chord is taken OUT of the air. Shutters seal
    // the mouths together and the last breaths of the music run down into the grass.
    float Cathedral(Casting c)
    {
        float hit=c.Contact,begin=hit-1.36f,t=hit-begin;
        c.Beats(begin+.76f,hit-.31f,hit+.07f,hit+1.04f);
        var seat=K9Open(c.Centre-K9Dir(c)*1.9f,1.5f,-K9Dir(c));
        var f=c.Stage(begin,seat);
        var face=HcCam(c);var across=new Vector3(-face.Y,face.X,0);
        var box=Rgb(.22f,.043f,.035f);var bronze=Rgb(.73f,.36f,.1f);
        var ivory=Rgb(.52f,.56f,.47f);var night=Rgb(.06f,.035f,.105f);
        var sky=Rgb(.2f,.78f,1);var fire=Rgb(1,.66f,.22f);
        Ground(f,Vector3.Zero,3.4f,sky,fire,false,t+1.02f);
        var rail=K9Rise(f,"Walnut wind chest",Vector3.Zero,1.1f,.05f,.32f,t+.31f,.33f);
        for(int i=0;i<4;i++){
            var a=across*(1.26f-.04f*i);
            var z=SZ*(.18f+.19f*i);
            On(f.Limb("Carved sounding board",z-a,z+a,i==0?.42f:.31f,i==3?bronze:box,Surface.Carving),rail);
        }
        for(int i=-5;i<=5;i++){
            float order=5-Math.Abs(i),h=1.02f+order*.235f;
            var foot=across*(i*.217f)+SZ*.72f;
            var pipe=K9Rise(f,"Stopped diapason",foot,h+.85f,.14f+order*.044f,.36f,t+.12f+order*.024f,.41f);
            var crown=foot+SZ*h;
            On(f.Limb("Fluted pewter",foot,crown,.21f,ivory,Surface.Flute),pipe);
            On(f.Limb("Rolled lip",crown-SZ*.079f,crown,.252f,bronze,Surface.Bronze),pipe);
            On(f.Limb("Bore",crown,crown+SZ*.012f,.174f,night,Surface.Plain),pipe);
            var mouth=foot+face*.09f+SZ*.36f;
            On(f.Ovoid("Embouchure",mouth,SZ,.115f,.245f,night,Surface.Plain),pipe);
            var cap=On(f.Hub("Mute",mouth+face*.036f),pipe);
            cap.Path.AddRange([cap.Origin+SZ*.25f,cap.Origin+SZ*.25f,cap.Origin]);
            cap.PathAt.AddRange([0,t-.27f+order*.021f,t-.1f+order*.02f]);
            On(f.Limb("Gilt shutter",cap.Origin-SZ*.115f,cap.Origin+SZ*.115f,.135f,bronze,Surface.Bronze),cap);
            var root=foot+face*.16f-SZ*.1f;
            var key=On(f.Limb("Ivory key",root,root+face*.34f,.118f,ivory,Surface.Ivory),rail);
            key.Path.AddRange([root,root,root-SZ*.145f,root]);
            float press=.64f+(i+5)*.044f;
            key.PathAt.AddRange([0,press,press+.08f,press+.19f]);
            var breath=f.Light("Sounding pipe",crown+SZ*.06f,.43f,fire,Surface.Spark,.74f);
            Brief(breath,press,.23f,.2f);
        }
        var lamp=f.Hub("Breathed gold",SZ*1.5f+face*.55f);
        HcLamp(lamp,c,fire,4.1f,2.4f,.27f,t);
        foreach(int m in c.Marks){
            var p=W(Places[m]-seat);
            for(int j=0;j<3;j++){
                float a=(j-1)*.36f;
                var thread=f.Light("Dying overtone",SZ*1.48f,.42f,j==1?fire:sky,Surface.Smoke,.64f);
                for(int i=0;i<=16;i++){
                    float u=i/16f;
                    thread.Path.Add((SZ*1.48f+across*a).Lerp(p+SZ*.18f,u)+
                        (SZ*.94f+across*(a*2))*MathF.Sin(MathF.PI*u));
                }
                Brief(thread,t-.56f+j*.042f,.62f,.35f);
            }
            var hush=f.Floor("Absorbed note",p+SZ*.14f,2.6f,sky,Surface.Wave,.87f);
            Brief(hush,t-.21f,.42f,1);hush.GrowTo=.04f;
        }
        return hit-.32f;
    }

    // The enemies lose their voices to the glass. Each of the twelve lancets folds
    // in through the frame at the last syllable. The stone circle is left hollow.
    public string ChoirTest="";
    public bool ChoirSleeps(int m,int selected)=>ChoirTest!="resist"&&(ChoirTest!="off"||m!=selected);

    float RoseWindow(Casting c)
    {
        float hit=c.Contact,begin=hit-1.42f,t=hit-begin;
        c.Beats(begin+.68f,hit-.38f,hit+.12f,hit+.97f);
        var seat=K9Open(c.Source.Lerp(c.Centre,.39f),.92f,-K9Dir(c));
        Kits.Sound(this,15487,"precast",c.Clock.Real(begin),-14);
        Kits.Sound(this,2637,"aura",c.Clock.Real(hit),-10);
        var f=c.Stage(begin,seat);
        var face=HcCam(c);var side=new Vector3(-face.Y,face.X,0);
        var lead=Rgb(.14f,.115f,.17f);var gilt=Rgb(.68f,.4f,.12f);
        Color[] panes=[Rgb(.14f,.53f,.74f),Rgb(.72f,.08f,.18f),Rgb(.91f,.52f,.13f)];
        var b=SZ*1.64f;
        var sky=Rgb(.45f,.95f,1);var hot=Rgb(1,.63f,.25f);
        Vector3 Rad(float angle)=>SZ*MathF.Cos(angle)+side*MathF.Sin(angle);
        Ground(f,Vector3.Zero,2.98f,panes[0],hot,false,t+.93f);
        var frame=K9Rise(f,"Lost transept",Vector3.Zero,3.25f,.02f,.46f,t+.22f,.41f);
        for(int j=-1;j<=1;j+=2){
            var pillar=side*j*.82f;
            On(f.Limb("Buttress",pillar,pillar+SZ*.81f,.26f,lead,Surface.Masonry),frame);
            On(f.Limb("Foot",pillar,pillar+SZ*.27f,.41f,gilt,Surface.Carving),frame);
        }
        for(int i=0;i<24;i++){
            float a=i*MathF.Tau/24;
            var u=Rad(a);var v=Rad(a+MathF.Tau/24);
            On(f.Limb("Voussoir",b+u*1.31f,b+v*1.31f,.18f,lead,Surface.Masonry),frame);
            On(f.Limb("Gilt fillet",b+u*1.225f+face*.056f,b+v*1.225f+face*.056f,.055f,gilt,Surface.Bronze),frame);
            if(i%2==1)continue;
            float start=.31f+i*.014f;
            var hinge=b+u*1.2f;
            var panel=On(f.Hub("Hinged lancet",hinge),frame);
            var axis=u.Cross(face).Normalized();
            panel.Animate=(p,seconds)=>{
                float close=Mathf.SmoothStep(0,1,Math.Clamp((seconds-t+.32f)/.32f,0,1));
                p.Node.Basis=new Basis(axis,close*MathF.PI*.5f);
            };
            var colour=panes[(i/2)%3];
            HcGrow(On(f.Ovoid("Leaded outline",b+u*.756f,u,.395f,.998f,lead,Surface.Plain),panel),start,.16f,t+.12f);
            HcGrow(On(f.Ovoid("Blown glass",b+u*.756f+face*.061f,u,.325f,.88f,colour,Surface.Mint),panel),start+.04f,.15f,t+.11f);
            HcGrow(On(f.Ovoid("Light through glass",b+u*.74f+face*.16f,u,.123f,.59f,colour,Surface.Plain,.55f),panel),start+.13f,.14f,t);
            On(f.Ovoid("Bronze stud",hinge+face*.075f,face,.15f,.18f,gilt,Surface.Stud),frame);
        }
        HcGrow(On(f.Ovoid("Rose boss",b,face,.59f,.43f,gilt,Surface.Carving),frame),.49f,.16f,t+.035f);
        var heart=On(f.Hub("Stolen voices",b+face*.25f),frame);
        HcLamp(heart,c,sky,4.4f,2.35f,.35f,t+.03f);
        Brief(f.Light("White breath",b+face*.3f,1.21f,hot,Surface.Starburst,.9f),t-.1f,.24f,.1f);
        foreach(int m in c.Marks){
            Kits.Particles(this,15487,"aura",8,5,Places[m]+Vector3.Up*SpEyes(m)*.76f,c.Clock.Real(hit-.63f),c.K,c.Tone);
            var chest=W(Places[m]-seat)+SZ*SpEyes(m)*.76f;
            for(int i=0;i<3;i++){
                float phase=i*MathF.Tau/3;
                Vector3 Course(float u)=>chest.Lerp(b+face*.19f,u)+Rad(phase+u*5f)*(.42f*MathF.Sin(u*MathF.PI));
                var voice=f.Light("Unspoken syllable",chest,.46f,sky,Surface.Spark,.85f);
                for(int j=0;j<=14;j++)voice.Path.Add(Course(j/14f));
                Brief(voice,t-.68f+i*.065f,.55f,.22f);
                HcWake(f,"Drawn breath",Course,t-.68f+i*.065f,.55f,8,.215f,sky,panes[i]);
            }
            var echo=f.Floor("Silence",W(Places[m]-seat)+SZ*.135f,2.72f,sky,Surface.Wave,.9f);
            Brief(echo,t-.27f,.35f,1);echo.GrowTo=.04f;
        }
        var score=DrillFloor(c,2.613f);
        int selected=c.Marks[0];
        bool debit=ChoirSleeps(selected,selected);
        return hit-.66f;
    }

    // No conjured object. Two tongues eat their way through a charcoal helix,
    // straighten down the line of sight, and pinch into the same cautery point.
    float Cautery(Casting c)
    {
        float hit=c.Contact,begin=hit-1.37f,last=hit-begin,go=last-.48f;
        c.Beats(begin+.55f,hit-.48f,hit+.07f,hit+.9f);
        int target=c.Marks[0];
        var f=c.Stage(begin,c.Centre);
        var (p,d,left)=HcFrame(c);
        var hand=p+d*.85f;
        var end=HcChest(c,target);
        var charred=Rgb(.21f,.048f,.08f);
        var brass=Rgb(.78f,.29f,.06f);
        var hearth=Rgb(1,.52f,.13f);
        var gold=Rgb(1,.84f,.41f);
        HcCharge(f,c,hand,brass,gold,go);
        Kits.Sound(this,585,"precast",c.Clock.Real(begin),-12);
        Kits.Sound(this,585,"cast",c.Clock.Real(hit-.48f),-10);
        Kits.Sound(this,585,"impact",c.Clock.Real(hit),-7);
        for(int i=0;i<2;i++){
            float phase=i*MathF.PI;
            Vector3 Twist(float a,float r)=>(left*MathF.Cos(a+phase)+SZ*MathF.Sin(a+phase))*r;
            Vector3 PathAt(float time){
                float u=Math.Clamp((time-go)/.48f,0,1);
                return hand.Lerp(end,u*u)+Twist(9*time,.54f*(1-u*u))+SZ*(.86f*MathF.Sin(u*3.14159f));
            }
            var body=HcTour(f,"Rolling coal",PathAt,0,last);
            HcLamp(body,c,hearth,3.9f,1.7f,.13f,last);
            var tip=PathAt(0);
            var ember=HcGrow(On(f.Ovoid("Ember",tip,d,.43f,.7f,brass,Surface.Mint),body),.06f,.27f,last);
            ember.Sparks=(hearth,42,.68f,1.25f);
            HcGrow(On(f.Ovoid("Searing point",tip+d*.2f,d,.31f,.87f,gold,Surface.Plain,.69f),body),.12f,.3f,last);
            for(int j=0;j<7;j++){
                float delay=.014f*j;
                Vector3 Tail(float t)=>PathAt(Math.Max(0,t-delay))-d*(delay*3);
                var ash=HcTour(f,"Turning ash",Tail,0,last+.025f);
                var q=Tail(0);
                HcGrow(On(f.Ovoid("Incandescent spine",q,d,.365f-j*.036f,.81f,brass,Surface.Masonry),ash),.16f+delay,.22f,last);
                HcGrow(On(f.Ovoid("Licking flame",q,d,.5f-j*.038f,.98f,hearth,Surface.Flame,.6f),ash),.19f+delay,.24f,last);
            }
            HcWake(f,"Cautery wake",u=>PathAt(go+.48f*u),go,.48f,19,.64f,hearth,charred);
            for(int j=0;j<12;j++){
                float at=.3f+j*.076f;
                var x=PathAt(at);var y=x+Twist(at*18,.67f);y.Z=.09f;
                var coal=f.Ovoid("Falling clinker",x,d,.071f,.14f,j%2==0?charred:brass,Surface.Masonry);
                Arc(coal,x,y,.24f);Brief(coal,at,.59f);
                Brief(f.Light("Cinder bed",y,.22f,hearth,Surface.Spark,.75f),at+.54f,.45f);
            }
        }
        var world=Places[target]+Vector3.Up*SpEyes(target)*.62f;
        var verdict=DrillFloor(c,2.558f);
        bool guarded=ChoirTest=="off";
        HcBurst(c,world,hit,guarded?1.35f:3.268f,guarded?15:23);
        var facing=(Camera.Position-world).Normalized();
        var flash=c.Stage(hit-.045f,world+facing*.59f);
        Brief(flash.Light("Fusing flare",Vector3.Zero,4.15f,gold,Surface.Starburst,1),0,.45f,.67f);
        Brief(flash.Ovoid("Flash core",Vector3.Zero,SZ,.93f,1.29f,gold,Surface.Plain,1),.018f,.24f,.67f);
        HcLamp(flash.Hub("Ignition",SZ*.15f),c,hearth,5,4.8f,0,.34f);
        var across=HcCam(c).Cross(SZ).Normalized();
        for(int j=0;j<13;j++){
            float a=2.4f*j;
            var direction=across*MathF.Cos(a)+SZ*MathF.Sin(a);
            var travel=direction*(.74f+(j%4)*.31f);
            var ray=flash.Limb("Hot splinter",Vector3.Zero,direction*.96f,.139f,hearth,Surface.Plain,.98f,Shape.Cone);
            ray.Travel=travel;
            Brief(ray,.04f,.25f+.035f*(j%5),.24f);
        }
        Kits.Particles(this,585,"impact",0,4,world+facing*.65f,c.Clock.Real(hit),c.K,c.Tone);
        Kits.Particles(this,585,"impact",5,8,world,c.Clock.Real(hit),c.K,c.Tone);
        Brief(f.Floor("Scorched verdict",W(Places[target]-c.Centre)+SZ*.12f,2.55f,brass,Surface.Fracture,.91f),last,.89f,.14f);
        return hit-.48f;
    }

    // Consecrated paving. Coal-black enamel lifts only from the two marked
    // allies in the study. The clean stone stays cool under the third.
    float SanctuaryMosaic(Casting c,int[]? removed=null)
    {
        float hit=c.Contact,born=hit-1.29f,t=hit-born;
        c.Beats(born+.66f,hit-.34f,hit+.14f,hit+1.04f);
        var ivory=Rgb(.56f,.47f,.36f);var cobalt=Rgb(.083f,.19f,.47f);
        var mint=Rgb(.22f,.96f,.76f);var soot=Rgb(.095f,.031f,.15f);
        Kits.Sound(this,475,"cast",c.Clock.Real(born+.18f),-11);
        Kits.Sound(this,475,"impact",c.Clock.Real(hit),-9);
        var lift=DrillFloor(c,2.687f);
        foreach(int m in c.Marks){
            var f=c.Stage(born,Places[m]);bool cleansed=removed?.Contains(m)==true;
            Ground(f,Vector3.Zero,2.32f,cobalt,mint,true,t+.99f);
            for(int j=0;j<14;j++){
                float a=j*MathF.Tau/14;
                var rad=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var edge=rad*1.02f+SZ*.13f;
                float start=.06f+j*.031f;
                var tile=f.Limb("Set tessera",edge-rad*.36f,edge+rad*.22f,.32f,j%2==0?ivory:cobalt,Surface.Carving,kind:Shape.BevelBlock);
                tile.Path.AddRange([tile.Origin-SZ*.52f, tile.Origin, tile.Origin, tile.Origin-SZ*.48f]);
                tile.PathAt.AddRange([0,.17f,t+.39f-start,t+.68f-start]);
                HcSpan(tile,start,t+.71f);
                if(!cleansed||j%2==1)continue;
                var glaze=f.Ovoid("Tarnish",edge+SZ*.13f,rad,.17f,.38f,soot,Surface.Mint);
                for(int k=0;k<=14;k++){
                    float u=k/14f;
                    glaze.Path.Add(rad.Rotated(SZ,u*1.7f)*(1-u*.7f)+SZ*(.27f+1.55f*u));
                }
                Brief(glaze,t-.34f+j*.012f,.52f);
                Brief(f.Light("Vaporized curse",glaze.Path[^1],.67f,mint,Surface.Smoke,.63f),t+.05f+j*.012f,.47f,.21f);
                Brief(f.Streak("Washed joint",edge-rad*.28f+SZ*.165f,edge+rad*.25f+SZ*.165f,.13f,mint,.8f),t,.46f);
            }
            if(!cleansed)continue;
            SutureHeal(lift,HcChest(c,m)+HcCam(c)*.35f,HcCam(c),1.703f);
            HcLamp(f.Hub("Reclaimed light",SZ*.82f),c,mint,3.2f,2.6f,t-.08f,t+.52f);
            Kits.Particles(this,475,"impact",1,9,Places[m]+Vector3.Up*.25f,c.Clock.Real(hit),c.K,c.Tone);
            Kits.Particles(this,139,"impact",0,6,Places[m]+Vector3.Up*.88f,c.Clock.Real(hit+.1f),c.K,c.Tone);
        }
        return hit-.34f;
    }

    // Arise is shown here as an uninterrupted channel, then a separate release.
    float AriseLight(Casting c,bool interrupted=false)
    {
        float hit=c.Contact,born=hit-1.49f,t=hit-born;
        c.Beats(born+.7f,hit-.39f,hit+.15f,hit+1.07f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,side)=HcFrame(c);
        var honey=Rgb(.98f,.58f,.12f);var pale=Rgb(.97f,.92f,.62f);
        var plum=Rgb(.24f,.05f,.14f);
        var axis=HcCam(c).Cross(SZ).Normalized();
        HcCharge(f,c,hand,honey,pale,t-.27f);
        Kits.Sound(this,2006,"precast",c.Clock.Real(born),-13);
        var root=Vector3.Zero;
        var halo=f.Floor("Unfinished seal",SZ*.13f,3.38f,honey,Surface.Sundial,.78f);
        Brief(halo,.27f,t+.49f,.09f);halo.SpinDegreesPerSecond=-62;
        for(int i=0;i<10;i++){
            float sideSign=i%2==0?1:-1;
            float height=.22f+i*.161f;
            float wide=.19f+.44f*MathF.Sin(i*.32f);
            var start=hand+side*(sideSign*.32f);
            var hem=axis*sideSign*wide+SZ*height;
            float fly=.4f+i*.036f;
            var course=HcBend(start,hem,side*sideSign*.91f+SZ*.92f);
            var hub=HcRide(f,"Needle of sunlight",course,.02f,fly,.47f);
            var needle=HcGrow(On(f.Ovoid("Rejoining filament",start,SZ,.105f,.43f,i%2==0?honey:pale,Surface.Mint),hub),.03f*i+.03f,.11f,t);
            needle.Sparks=(honey,14,.52f,.94f);
            HcWake(f,"Spun gold",course,fly,.47f,9,.23f,honey,plum);
            var stitch=hem-axis*sideSign*(2*wide)+SZ*.14f;
            HcGrow(f.Limb("Soul seam",hem,stitch,.085f,pale,Surface.Plain,.82f),fly+.46f,.16f,t+.045f);
            if(i%2==0)Brief(f.Light("Spark in seam",hem,.58f,honey,Surface.Spark,.9f),fly+.46f,.46f);
        }
        if(interrupted){
            // Break the stitches in mid-air. No seal, flash, impact sound or return.
            const float cut=1.07f;
            foreach(var piece in f.Pieces){
                piece.Duration=Math.Min(Math.Max(.01f,cut-piece.StartAt),piece.Duration);
                piece.EndAtDuration=true;
                piece.FadeOut=Math.Min(.105f,piece.Duration);
                if(piece.StartAt>=cut)piece.Unseen=true;
            }
            for(int i=0;i<13;i++){
                float x=(i%2==0?1:-1)*(.19f+.09f*(i%5));
                var w=f.Limb("Frayed end",axis*x+SZ*.9f,axis*x*1.3f+SZ*1.03f,.046f,honey,Surface.Plain,.88f);
                w.Travel=axis*x*.92f-SZ*.84f;
                Brief(w,cut-.09f,.35f+i*.018f,.22f);
            }
            return born+cut-.24f;
        }
        var returnState=DrillFloor(c,2.731f);
        int before=returnState.Pieces.Count;
        foreach(var part in returnState.Pieces.Skip(before))part.Origin+=SZ*.41f;
        HcLamp(f.Hub("First breath",root+SZ*.9f),c,honey,4,3.1f,t-.16f,t+.56f);
        Brief(f.Light("Soul returns",SZ*.95f,3.45f,pale,Surface.Starburst,.78f),t-.065f,.43f,.36f);
        for(int i=0;i<12;i++){
            float a=i*2.4f;
            var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var sliver=f.Limb("Rising sunray",r*.82f+SZ*.16f,r*.74f+SZ*(.87f+(i%3)*.36f),.07f,honey,Surface.Plain,.9f,Shape.Cone);
            sliver.Travel=SZ*1.09f+r*.32f;
            Brief(sliver,t+.026f*(i%4),.73f,.32f);
        }
        Kits.Sound(this,2006,"impact",c.Clock.Real(hit),-9);
        Kits.Particles(this,2006,"impact",0,11,c.Centre+Vector3.Up*.12f,c.Clock.Real(hit),c.K,c.Tone);
        Kits.Particles(this,2006,"impact",3,5,c.Centre+Vector3.Up*.21f,c.Clock.Real(hit+.13f),c.K,c.Tone);
        return hit-.61f;
    }

    // A whispered vow is sewn to one shadow. The two strands leave in opposite
    // directions but finish in a single knot below the victim's chin.
    float Confession(Casting c)
    {
        float hit=c.Contact,born=hit-1.27f,t=hit-born;
        c.Beats(born+.46f,hit-.55f,hit+.11f,hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,d,left)=HcFrame(c);
        var wine=Rgb(.36f,.035f,.19f);var blue=Rgb(.23f,.39f,.9f);var silver=Rgb(.79f,.71f,1);
        var near=HcCam(c);
        var chin=HcChest(c,c.Marks[0])+near*.42f+SZ*.26f;
        var voice=hand+d*.82f;
        HcCharge(f,c,voice,wine,silver,.67f);
        Kits.Sound(this,2637,"precast",c.Clock.Real(born),-13);
        Kits.Sound(this,15487,"aura",c.Clock.Real(hit),-11);
        for(int i=0;i<2;i++){
            float phase=MathF.PI*i;
            Vector3 Line(float u){
                float a=phase+u*9.7f;
                return voice.Lerp(chin,u)+(left*MathF.Cos(a)+SZ*MathF.Sin(a))*(.13f+.58f*MathF.Sin(u*MathF.PI));
            }
            for(int j=0;j<19;j++){
                float u=j/19f;
                float go=.42f+u*.68f;
                var ribbon=f.Limb("Whisper edge",Line(u),Line(u+1.04f/19),.17f,i==0?blue:wine,Surface.Mint);
                HcGrow(ribbon,go,.078f,go+.48f,.16f);
                Brief(f.Limb("Silver selvedge",Line(u)+SZ*.083f,Line(u+1f/19)+SZ*.083f,.076f,silver,Surface.Plain,.91f),go,.42f,.36f);
            }
            var carrier=HcRide(f,"Quiet word",Line,.05f,.42f,.7f);
            var drop=HcGrow(On(f.Ovoid("Sealed syllable",Line(0),d,.24f,.48f,blue,Surface.Mint),carrier),.08f,.21f,t);
            drop.Sparks=(silver,18,.4f,.72f);
            HcLamp(carrier,c,blue,2.6f,1.3f,.2f,1.08f);
            HcWake(f,"Whisper",Line,.42f,.7f,14,.32f,silver,wine);
        }
        for(int j=0;j<26;j++){
            float a=j*.47f;
            Vector3 Coil(float u)=>new Vector3(MathF.Cos(u),MathF.Sin(u),0)*(.64f-u*.019f)+SZ*(1.24f-u*.088f);
            HcGrow(f.Limb("Sealed knot",Coil(a),Coil(a+.5f),.082f,j%2==0?blue:wine,Surface.Silk),t-.19f+j*.013f,.09f,t+.62f,.24f);
        }
        Brief(f.Floor("Pinned shadow",SZ*.1f,2.45f,blue,Surface.Helix,.81f),t,.74f,.12f);
        return hit-.8f;
    }
}
