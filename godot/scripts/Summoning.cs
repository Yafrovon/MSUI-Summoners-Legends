using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    ScrollKind chosenScroll=ScrollKind.Arcane;
    bool circlePreview,settledCall;
    Calling[] calls=[];
    int callIndex;
    void Summon(){
        Reset("summon");fromCollection=false;Scene(p.Camp,portrait:true);
        Button("‹  Camp",26,23,146,56,Home);
        var a=p.Unit(unit);
        valley.AddUnit(unit,a.Model,a.School,new(-1.8f,0,0),1.6f,2.55f);
        valley.Figures[unit].GetChild<Node3D>(1).Hide();
        var ring=new ArcaneCircle(valley,chosenScroll);
        ring.Rest(new(-1.8f,0,0),a);
        Wash(0,431,680,289,"04112500","030a16fa");
        Text(a.Name,28,498,600,49,33,Gold,true);
        Text($"{a.School}     •     {a.Role}",28,547,600,36,21,Tint(a.School),true);
        Button("Inspect ally",212,592,230,54,Roster,size:19);
        if(circlePreview){
            Text("PREVIEW",193,26,105,47,16,Gold,true);
            Button("Awaken",47,656,172,49,()=>PreviewGrowth(0),size:17);
            Button("Evolve",236,656,172,49,()=>PreviewGrowth(1),size:17);
            Button("Enhance",425,656,172,49,()=>PreviewGrowth(2),size:17);
            for(int j=0;j<3;j++){
                int stars=j+3;
                Button(stars+" star",308+j*109,25,101,50,()=>PreviewCall(ScrollKind.Arcane,stars),size:18);
            }
        }
        Inlay(661,27,587,666);
        Text("Summoning circle",697,48,354,57,32,Gold);
        Button("Shop",1061,49,148,53,()=>OpenMarket(true),size:18);
        foreach(var kind in Enum.GetValues<ScrollKind>()){
            int y=122+105*(int)kind;
            bool active=chosenScroll==kind;
            var r=new Reward(kind.Reward());
            var card=Button("",689,y,531,94,()=>{chosenScroll=kind;Summon();});
            Color glow=new(kind switch{ScrollKind.Normal=>"92e5ab",ScrollKind.Arcane=>"92d3ff",_=>"d6abff"});
            var field=new Color(kind switch{ScrollKind.Normal=>"133032",ScrollKind.Arcane=>"142c51",_=>"251c3e"});
            card.AddThemeStyleboxOverride("normal",Style(field,active?Gold:glow.Darkened(.57f),active?3:1));
            if(active)Wash(693,y+4,512,86,"d291361f","fdb23d00",true);
            RewardArt(r,706,y+13,68);
            Text(r.Name,792,y+9,303,39,25,active?Gold:glow);
            Text(kind==ScrollKind.Lunar?"Light   •   Dark":"Fire   •   Water   •   Wind",793,y+49,295,32,18,Dim);
            Text("× "+p.Held(kind).ToString("N0"),1084,y+7,117,41,22,Cream,true);
            Text(kind==ScrollKind.Normal?"1–3 stars":"3–5 stars",1084,y+48,117,32,17,glow,true);
            if(kind!=ScrollKind.Normal)Trim(694,y+5,521,84,24,true);
        }
        Text("Odds",698,444,92,43,19,Dim);
        for(int i=0;i<3;i++){
            int stars=chosenScroll.Minimum()+i,x=780+i*146;
            StarRow(x+39-(stars-1)*6,465,stars,4.5f);
            Text(chosenScroll.Odds()[i]+"%",x+76,445,68,41,19,Cream,true);
        }
        int left=p.Held(chosenScroll);
        Button("Summon ×1",689,501,258,64,()=>OpenScroll(1),left>0,left>0,23);
        Button("Summon ×10",962,501,258,64,()=>OpenScroll(10),false,left>=10,22);
        JewelLine(954,586,244);
        Text("Light Wind Spirit",697,599,300,35,21,Gold);
        Text("3 of each shard  •  10 growth stones",697,636,351,31,16,Dim);
        IconButton("mark-fusion","Fuse",1035,606,181,56,()=>{unit=p.Fuse().Id;Save();Roster();EventSound("summon");},false,p.Shards.All(x=>x>=3)&&p.Essence>=10);
    }
    void OpenScroll(int count){
        calls=p.Call(chosenScroll,count);
        Save(); // The entire batch is settled before any animation or skip input.
        ShowCall(0);
    }
    void ShowCall(int index){
        callIndex=index;settledCall=false;
        var call=calls[index];
        var a=call.Ally;unit=a.Id;
        Reset("ritual");Scene(p.Camp,portrait:true);
        var stage=new ArcaneCircle(valley,chosenScroll);
        var ritual=new RitualTiming(chosenScroll,a.Stars);
        stage.Prepare(a,ritual);
        float musicLevel=music.VolumeDb;
        var flash=Put(new ColorRect{Color=new Color(1,1,1,0),MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        var skip=Button("Skip   ›",1096,23,150,51,EndRitual,size:19);
        if(calls.Length>1){
            Text($"{index+1} / {calls.Length}",31,23,110,51,20,Gold,true);
            Button("Reveal all",924,23,158,51,CallSummary,size:19);
        }
        Action<float>? showTitle=null;
        float prev=-1;
        storyTime=0;
        storyMotion=t=>{
            bool Cross(float mark)=>prev<mark&&t>=mark;
            if(Cross(0))EventSound("unseal");
            if(Cross(1.2f)){
                if(!EventSound(ritual.Surge?"surge":"veil"))EventSound("summon");
            }
            if(ritual.Five&&Cross(RitualTiming.Break))EventSound("breach");
            if(Cross(ritual.Reveal)){
                if(!EventSound(ritual.Five?"dawn":"arrival"))EventSound("rank");
                if(p.Shake)valley.Shake(ritual.Five?.14f:ritual.Surge?.065f:.025f,.34f);
            }
            // Duck the shared buildup equally. Let the golden surge carry the five-star branch.
            float duck=Mathf.SmoothStep(0,1,Math.Clamp((t-3.8f)/.4f,0,1));
            if(ritual.Surge)music.VolumeDb=musicLevel-38*duck*(1-Mathf.SmoothStep(0,1,Math.Clamp((t-ritual.Reveal)/.75f,0,1)));
            stage.Frame(t);
            flash.Color=new Color(1,.95f,.86f,ritual.Flash(t));
            if(Cross(ritual.Reveal+.32f))showTitle=CallResult(call,ritual);
            showTitle?.Invoke(t);
            if(settledCall){skip.Hide();storyMotion=null;}
            prev=t;
        };
        storyMotion(0);
    }
    void EndRitual(){
        if(settledCall){if(calls.Length>1)CallSummary();else Summon();return;}
        bank?.Stop();
        var timing=new RitualTiming(chosenScroll,calls[callIndex].Ally.Stars);
        storyTime=timing.End+1;
        storyMotion?.Invoke(storyTime);
        bank?.Stop();
        EventSound("rank",-8);
    }
    // Large minted stars belong only to the single-ally result. The center sits
    // higher and closer to the player, with the outer points following the arch.
    Control SummonStar(int grade,int slot){
        float offset=slot-(grade-1)*.5f;
        float radius=(grade==5?48:44)-8*Math.Abs(offset);
        float x=640+offset*(grade==5?86:87);
        float y=124+offset*offset*7;
        var edge=new Vector2[10];
        for(int j=0;j<10;j++)edge[j]=Vector2.Up.Rotated(Mathf.Pi*j/5)*radius*(j%2==0?1:.485f);
        Color[] face=[new("ffef93"),new("ffc03e"),new("e17d0c"),new("ffba2c"),new("d76a06"),
            new("ffa412"),new("ffc83e"),new("ffe784"),new("ffffd9"),new("fff7b3")];
        var medal=Drawing(x,y,c=>{
            for(int i=0;i<8;i++)c.DrawCircle(Vector2.Zero,radius*(1.51f-i*.104f),new("ffb21b08"));
            // Cast shadow, back plate, then the bevel and facets of the polished face.
            c.DrawColoredPolygon(edge.Select(v=>v*1.12f+Vector2.Down*4).ToArray(),new("140b08de"));
            c.DrawColoredPolygon(edge.Select(v=>v*1.065f+Vector2.Down*2.7f).ToArray(),new("924006"));
            for(int j=0;j<10;j++){
                var a=edge[j];var b=edge[(j+1)%10];
                var bevel=(a.Y+b.Y<0)?new Color("fffed2"):new Color("ffcd57");
                c.DrawColoredPolygon([a*1.045f,b*1.045f,b*.84f,a*.84f],bevel);
                c.DrawColoredPolygon([new Vector2(-.055f,-.09f)*radius,a*.87f,b*.87f],face[j]);
                c.DrawLine(a*1.045f,b*1.045f,new("fff1a4"),1.45f,true);
                c.DrawLine(a*.87f,b*.87f,new("be5b0e9c"),1,true);
            }
        });
        medal.Rotation=offset*.112f;
        var shine=new Control{MouseFilter=MouseFilterEnum.Ignore,Position=new(-radius*.28f,-radius*.36f)};
        medal.AddChild(shine);
        shine.Draw+=()=>{
            Diamond(shine,Vector2.Zero,radius*.53f,radius*.067f,new("fffde8"));
            Diamond(shine,Vector2.Zero,radius*.064f,radius*.52f,Colors.White);
            shine.DrawCircle(Vector2.Zero,radius*.14f,new("ffffe591"));
        };
        return medal;
    }
    Action<float> CallResult(Calling call,RitualTiming timing){
        var a=call.Ally;
        var f=Fighter.Create(a,[]);
        bool last=callIndex==calls.Length-1;
        int first=ui.GetChildCount();
        Wash(0,0,1280,167,"020919e6","030b1600");
        Wash(0,395,1280,190,"02091900","020919d4");
        Wash(0,585,1280,135,"020919d4","020919fc");
        Text(call.Discovery?"N E W    D I S C O V E R Y":"A L R E A D Y    D I S C O V E R E D",340,23,600,39,18,call.Discovery?Gold:Dim,true);
        JewelLine(640,73,162);
        Text(a.Name,155,501,970,63,43,Gold,true);
        Text($"{a.School}    •    {f.Job}    •    {a.Role}",242,565,796,40,23,Tint(a.School),true);
        var stars=new Control[a.Stars];
        for(int i=0;i<a.Stars;i++)stars[i]=a.Stars>=4?SummonStar(a.Stars,i):Medal(640+(i-(a.Stars-1)*.5f)*53,119,21,true);
        var details=Put(new Control{MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        while(ui.GetChild(first)!=details)ui.GetChild(first).Reparent(details,false);
        int soundCount=0;
        return t=>{
            float u=t-timing.Reveal;
            details.Modulate=new Color(1,1,1,Mathf.SmoothStep(.32f,.62f,u));
            for(int i=0;i<a.Stars;i++){
                float start=.39f+i*(timing.Five?.245f:.19f)+(timing.Five&&i==4?.22f:0);
                float age=u-start;
                var star=stars[i];star.Visible=age>=0;
                if(age<0)continue;
                if(a.Stars>=4){
                    // Stamp down with the low hit. Let the reflection carry the ring.
                    float strike=Mathf.SmoothStep(0,1,Math.Clamp(age/.074f,0,1));
                    float rebound=.11f*Mathf.Sin(27*age)*Mathf.Exp(-7*age);
                    float scale=1+.63f*(1-strike)+rebound;
                    star.Scale=new(scale*(.66f+.34f*strike),scale);
                    var shine=star.GetChild<Control>(0);
                    float gleam=Mathf.Exp(-7*Math.Abs(age-.12f));
                    shine.Scale=Vector2.One*(.18f+gleam);
                    shine.Modulate=new Color(1,1,1,gleam);
                    star.Modulate=new Color(1,1,1,Math.Clamp(age*25,0,1));
                }else{
                    star.Scale=Vector2.One*(1+1.27f*Mathf.Pow(1-Math.Clamp(age/.22f,0,1),2));
                    star.Modulate=new Color(1,1,1,Math.Clamp(age*12,0,1));
                }
                if(soundCount<=i){
                    if(t<timing.End){
                        if(!EventSound(i==a.Stars-1?"star-final":"star"))
                            EventSound("twinkle",-8);
                        if(timing.Five&&i==4&&p.Shake)valley.Shake(.06f,.18f);
                    }
                    soundCount=i+1;
                }
            }
            if(t<timing.End||settledCall)return;
            settledCall=true;
            if(calls.Length==1){
                Button("Inspect ally",185,627,258,62,Roster,size:21);
                Button("Circle",469,627,242,62,Summon,size:21);
                int left=p.Held(chosenScroll);
                Button($"Summon again   •   {left}",737,627,355,62,()=>OpenScroll(1),true,left>0,21);
            }else{
                Button("All results",342,627,276,62,CallSummary);
                Button(last?"Done":"Next   ›",649,627,283,62,()=>{if(last)CallSummary();else ShowCall(callIndex+1);},true);
            }
        };

    }
    void CallSummary(){
        Reset("calls");Header("Summoned allies",Summon);
        for(int i=0;i<calls.Length;i++){
            var call=calls[i];var a=call.Ally;
            int x=49+i%5*239,y=114+i/5*239;
            Button("",x,y,223,224,()=>{unit=a.Id;Roster();},a.Stars==5);
            Portrait(a.Kind,x+50,y+12,123,a.School,false);
            StarRow(x+111-(a.Stars-1)*10,y+147,a.Stars,8.5f);
            Text(a.Name,x+4,y+161,215,32,a.Name.Length>17?16:19,Tint(a.School),true);
            Text(call.Discovery?"NEW":"Owned",x+4,y+190,215,27,15,call.Discovery?Gold:Dim,true);
        }
        Button("Return to circle",460,616,360,68,Summon,true);
    }
}
