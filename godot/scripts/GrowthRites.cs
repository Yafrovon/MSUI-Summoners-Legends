using Godot;
using War;
using static Godot.Mathf;

namespace ScrollsAndSlots;

public partial class WarGame
{
    internal static Color RiteColor(Investment kind,School school)=>kind switch{
        Investment.Evolution=>new("ffab37"),Investment.Training=>new("55d1f4"),
        _=>new(new[]{"ff6225","329afa","4cf196","ffce48","b267ff"}[(int)school])};
    static string RiteName(GrowthPreview plan,bool complete)=>plan.Kind switch{
        Investment.Awakening=>complete?"Awakened":"Awakening",
        Investment.Evolution=>complete?plan.FinalStar?"Six stars":"Evolved":"Evolution",
        _=>complete?plan.After.Training==6?"Fully trained":"Skill trained":"Skill training"};
    void StudyGrowth(Ally a,Investment kind,bool future=true,Ally? copy=null){
        var plan=p.PreviewInvestment(a,kind,copy);
        var beat=new GrowthTiming(plan);
        var shown=future?plan.After:a;
        Reset("growth");Scene(p.Camp,portrait:true);
        var stage=new ArcaneCircle(valley,ScrollKind.Arcane,growth:true);
        stage.Study(shown,RiteColor(kind,a.School));
        Button("‹  Ally",28,24,137,55,Roster,size:20);
        Text(a.Family.Name,166,22,384,46,23,Gold,true);
        Wash(0,486,721,234,"06111e00","050c15ff");
        Text(shown.Name,39,528,628,58,33,Cream,true);
        if(beat.Awakens){
            StarRow(357-(a.Stars-1)*15,85,a.Stars,12);
            Button("Current form",108,605,238,59,()=>StudyGrowth(a,kind,false),!future);
            Button("Awakened form",357,605,246,59,()=>StudyGrowth(a,kind,true),future);
        }else{
            StarRow(353-(a.Stars-1)*19,618,a.Stars,15);
            Text($"Level {a.Level}    /    {a.Stars*10}     •     Skill +{a.Training}",69,647,568,39,20,Dim,true);
        }
        GrowthPanel(plan,false);
        if(beat.Trains){
            var copies=p.Units.Where(b=>b!=a&&b.Kind==a.Kind&&!p.Protected(b))
                .OrderBy(b=>b.Awakened).ThenBy(b=>b.Stars).ThenBy(b=>b.Level).ThenBy(b=>b.Id).ToList();
            int index=copy==null?0:copies.IndexOf(copy)+1;
            void Select(int delta){
                int n=(index+delta+copies.Count+1)%(copies.Count+1);
                StudyGrowth(a,kind,true,n==0?null:copies[n-1]);
            }
            Button("‹",748,473,55,58,()=>Select(-1),false,copies.Count>0,28);
            Button("›",1159,473,55,58,()=>Select(1),false,copies.Count>0,28);
            if(copy==null)RewardArt(new(RewardKind.Trainer),817,477,48);
            else Portrait(copy.Kind,817,477,48,copy.School,copy.Awakened);
            Text(copy==null?"Universal trainer":$"{copy.School}   •   {copy.Name}",878,471,279,30,17,Gold);
            Text(copy==null?$"{p.Trainers} held   •   {copies.Count} eligible copies":
                $"Lv. {copy.Level}    •    {copy.Stars} stars    •    Skill +{copy.Training}    •    #{copy.Id}",878,501,276,31,15,Cream);
        }else{
            RewardArt(beat.Awakens?new(RewardKind.Shard,5,a.School):new(RewardKind.Stone,plan.Cost),768,474,54);
            Text(beat.Awakens?$"5 {a.School} shards":$"{plan.Cost} growth stones",834,476,266,47,22,Cream);
            Text($"{plan.Available} held",1074,477,133,46,19,plan.Available<plan.Cost?Amber:Green,true);
        }
        var sanctuary=new Trip(Mode.Sanctuary,(int)a.School);
        var hint=plan.Ready?copy!=null?"This copy will be permanently consumed.":
            $"{plan.Available-plan.Cost} remaining after use":plan.Requirement;
        if(beat.Awakens&&plan.Ready)hint+=$"    •    Keeps level {a.Level} and skill +{a.Training}";
        Text(hint,742,539,479,39,18,copy==null&&plan.Ready?Dim:Amber,true);
        if(plan.Ready){
            string verb=beat.Awakens?"Awaken":beat.Trains?copy==null?"Use one trainer":"Use this copy":"Evolve";
            bool spent=false;
            Button(verb,753,595,455,64,()=>{
                if(spent||page!="growth")return;
                void Commit(){
                    if(spent)return;
                    var paid=p.Invest(a,kind,copy);
                    spent=true;Save();Celebrate(paid);
                }
                if(copy==null){Commit();return;}
                Confirm("Consume this copy?",$"{copy.School} {copy.Name}   •   Level {copy.Level}   •   #{copy.Id}\nThis permanently removes the selected ally to train {a.Name}.",
                    Commit,()=>StudyGrowth(a,kind,true,copy),saveAfter:false);
            },true);
        }else if(beat.Awakens&&sanctuary.Open(p))
            Button($"Visit {a.School} Sanctuary   ›",753,595,455,64,()=>Choose(sanctuary),true);
        else if(beat.Awakens||!beat.Trains&&a.Level<a.Stars*10)
            Button(beat.Awakens?"Defeat Hogger to open sanctuaries   ›":"Earn XP in Adventure   ›",753,595,455,64,()=>{
                tier=0;area=Math.Min(Book.Regions.Length-1,p.Frontier(0)/7);Map();
            },true,size:18);
        else Button("View Chronicle rewards   ›",753,595,455,64,()=>{chapter=0;Chronicle();},true);
    }

    void GrowthPanel(GrowthPreview plan,bool complete){
        var a=plan.After;var before=plan.Before;
        var f=plan.Was;var now=plan.Now;
        bool train=plan.Kind==Investment.Training,awakening=plan.Kind==Investment.Awakening;
        Inlay(713,29,535,664);
        Text(RiteName(plan,complete),744,50,472,57,34,Gold,true);
        Text($"{a.School}   /   {a.Name}",730,106,500,41,22,Tint(a.School),true);
        JewelLine(980,161,214);
        void Row(int y,string label,int was,int value,string prefix=""){
            Text(label,760,y,139,39,19,Dim);
            Text($"{prefix}{was:N0}",902,y,88,39,20,Cream,true);
            Text("›",992,y,30,39,25,Gold,true);
            Text($"{prefix}{value:N0}",1024,y,88,39,20,Cream,true);
            Text($"{value-was:+#,0;-#,0;0}",1115,y,90,39,20,Green,true);
        }
        if(train){
            Row(182,"Skill rank",before.Training,a.Training,"+");
            Row(226,"ATK",f.Atk,now.Atk);
            Row(270,"Basic power",(int)f.Strength(0),(int)now.Strength(0));
        }else{
            Row(182,"HP",f.Max,now.Max);
            Row(226,"ATK",f.Atk,now.Atk);
            Row(270,"DEF",f.Def,now.Def);
        }
        Box(746,329,467,126,"0d2131","675438");
        if(awakening||train){
            int slot=plan.Slot;
            Ability(now,slot,761,359,64);
            Text(now.Skill(slot)+(awakening?"   +":""),841,341,356,36,21,Gold);
            Text(awakening?now.Gift.Change:"Basic power uses "+now.StatLabel(0)+" before damage modifiers.",841,376,351,66,17,Cream)
                .AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }else{
            Text($"Level cap     {before.Stars*10}   ›   {a.Stars*10}",759,343,442,42,24,Gold,true);
            Text($"Keeps level {a.Level} and skill rank +{a.Training}",754,389,452,44,19,Cream,true);
        }
    }

    void SkipGrowth(Action resume){
        if(storyMotion==null){resume();return;}
        if(page=="ascend"){StopFilm("ascend");bank?.Stop();}
        storyTime=9;storyMotion(9);
    }

    void GrowthScore(GrowthTiming beat){
        if(!p.Sound||quietOutput)return;
        var path=media.FileName("growth-"+beat.Sound+".wav");
        if(!File.Exists(path)){
            if(tour=="growth")throw new FileNotFoundException(path);
            EventSound("veil");return;
        }
        var voice=new AudioStreamPlayer{Stream=AudioStreamWav.LoadFromFile(path),VolumeDb=-1.5f};
        ui.AddChild(voice);filmTracks.Add(voice);voice.Play();
    }

    void Celebrate(GrowthPreview plan){
        var a=plan.After;
        var beat=new GrowthTiming(plan);
        Reset("ascend");Scene(p.Camp,portrait:true);
        var stage=new ArcaneCircle(valley,ScrollKind.Arcane,growth:true);
        var frame=stage.Grow(beat,RiteColor(plan.Kind,a.School),p.Cinema);
        var flash=Put(new ColorRect{Color=new Color(1,1,1,0),MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        var skip=Button("Skip   ›",1100,24,150,53,()=>SkipGrowth(Roster),size:18);
        Wash(0,520,1280,200,"02091900","020919ed");
        var occasion=Text("",0,569,720,42,19,Gold,true);
        var name=Text("",0,610,720,65,37,Cream,true);
        int start=ui.GetChildCount();
        GrowthPanel(plan,true);
        if(beat.Trains||beat.Awakens)
            Button("Try "+plan.Now.Skill(plan.Slot)+"   ›",752,478,457,55,()=>{
                reviewFromJournal=false;Workshop(plan.Now,plan.Slot);
            },size:19);
        else Text(plan.FinalStar?"Highest grade reached":"One star gained",739,476,482,52,21,Green,true);
        Button("Replay",753,583,160,63,()=>Celebrate(plan),size:19);
        Button("View ally",925,583,285,63,Roster,true);
        var panel=Put(new Control{MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        while(ui.GetChild(start)!=panel)ui.GetChild(start).Reparent(panel,false);
        bool promotion=!beat.Trains&&!beat.Awakens;
        int count=beat.Trains?6:a.Stars;
        var marks=new Control[count];
        Control? socket=null;
        Control Rank(bool lit)=>Drawing(0,0,c=>{
            Diamond(c,Vector2.Zero,22,25,new("131426"));
            Diamond(c,Vector2.Zero,20,23,lit?Gold:new("d6bd8c"));
            Diamond(c,Vector2.Zero,16,19,lit?new("20cfff"):new("162436"));
            if(lit){
                Diamond(c,new(0,-3),12,14,new("8affff"));
                Diamond(c,new(-3,-5),6,9,Colors.White);
            }
        });
        if(beat.Trains)socket=Rank(false);
        for(int i=0;i<count;i++)
            marks[i]=beat.Trains?Rank(i<a.Training):SummonStar(a.Stars,i);
        storyTime=0;bool hit=false;
        GrowthScore(beat);
        if(p.Music)music.VolumeDb=-25;
        storyMotion=t=>{
            frame(t);
            float u=t-beat.Impact;
            float show=SmoothStep(0,1,Clamp((t-beat.Show)/.52f,0,1));
            panel.Visible=show>0;
            panel.Modulate=new(1,1,1,show);
            panel.Position=Vector2.Right*52*(1-show);
            panel.MouseFilter=MouseFilterEnum.Ignore;
            float center=Lerp(640,354,show);
            name.Position=new(center-360,610);occasion.Position=new(center-360,569);
            name.Text=u<0?plan.Before.Name:a.Name;
            occasion.Text=u<0?RiteName(plan,false):beat.Trains?$"Skill rank   +{a.Training} / 6":
                beat.Awakens?a.School+"   •   "+a.Family.Name:$"Level cap   {a.Stars*10}";
            float pulse=u<0?0:Exp(-u*9);
            flash.Color=new(1,.965f,.84f,pulse*(beat.Trains?.12f:beat.Awakens?.66f:.31f));
            if(u>=0&&!hit){
                hit=true;
                if(t<beat.Impact+.13f&&p.Shake)valley.Shake(beat.Trains?.029f:.072f,.31f);
            }
            for(int i=0;i<count;i++){
                float offset=i-(count-1)*.5f;
                bool gain=promotion&&i==count-1||beat.Trains&&i==a.Training-1;
                float strength= gain ? 1-Clamp(u/.31f,0,1):0;
                var icon=marks[i];
                float appear=beat.Awakens?Ramp((u-.44f)/.32f):Ramp(t/.34f);
                if(gain)appear*=Ramp((u+.32f)/.3f);
                icon.Visible=appear>0;
                icon.Modulate=new(1,1,1,appear);
                float scale=beat.Trains?1:beat.Awakens?.64f:1;
                icon.Scale=Vector2.One*scale*(1-.25f*show)*(1+strength*strength*.81f+.09f*pulse);
                float spacing=beat.Trains?58:beat.Awakens?59:84;
                if(gain&&socket!=null){
                    socket.Visible=u<0;
                    socket.Modulate=new(1,1,1,Ramp(t/.34f));
                    socket.Position=new(center+offset*spacing,101);
                }
                icon.Position=new(center+offset*spacing*(1-.24f*show),
                    101+offset*offset*(beat.Trains?0:5)-(gain?95*Pow(Clamp(-u/.31f,0,1),2):0)+pulse*6);
            }
            if(p.Music)music.VolumeDb=-25+8*show;
            if(t>=beat.End){skip.Hide();storyMotion=null;}
        };
        storyMotion(0);
        static float Ramp(float x)=>SmoothStep(0,1,Clamp(x,0,1));
    }
    void EnhanceGlyph(Glyph g,int goal){
        var old=g.Lines.ToDictionary(line=>line.Stat,line=>line.Value);
        int from=g.Level,main=g.Value;
        var changes=g.Enhance(goal,ref p.Gold);
        p.Upgrades++;Save();
        Reset("enhancement");MenuPaper();
        Text("Glyph enhanced",34,8,526,60,32,Gold);
        Resources();
        Inlay(226,81,828,557);
        Text($"{g.Set}    •    Slot {g.Slot}",282,116,716,52,32,Quality(g),true);
        JewelLine(640,186,302);
        Box(306,236,175,175,"0a1424","b98540");
        ImageAt(GlyphIcon(g.Set),319,249,149,149);
        StarRow(393-(g.Stars-1)*13,434,g.Stars,11.5f);
        Text($"+{from}    ›    +{g.Level}",265,458,256,56,30,Gold,true);
        string pct=g.Main is Stat.ATK or Stat.DEF or Stat.HP or Stat.Speed?"":"%";
        Text($"{g.Main.Label().TrimEnd('%')}    +{main}{pct}   ›   +{g.Value}{pct}",542,210,453,52,24,Gold);
        List<Label> lines=[];
        for(int i=0;i<changes.Count;i++){
            var roll=changes[i];int prior=old.GetValueOrDefault(roll.Stat);
            old[roll.Stat]=prior+roll.Value;
            string suffix=roll.Stat==Stat.Speed?"":"%";
            string prefix=prior==0?"New":$"{prior}{suffix}  ›";
            string level="+"+(3*(from/3+1+i));
            lines.Add(Text($"{level}     {roll.Stat.Label().TrimEnd('%')}    {prefix}   {prior+roll.Value}{suffix}    (+{roll.Value}{suffix})",
                542,272+i*56,462,52,20,prior==0?Aqua:Green));
        }
        if(lines.Count==0)Text(goal==15?"Main stat at maximum":"Main stat improved",542,297,447,58,21,Aqua);
        var next=Button("Skip",444,543,392,61,()=>SkipGrowth(Glyphs),true);
        EventSound("forge",-6);storyTime=0;
        int revealed=0;
        storyMotion=t=>{
            for(int i=0;i<lines.Count;i++){
                float u=Clamp((t-.3f-i*.35f)*5,0,1);
                if(u>0&&revealed<=i){if(t<4)EventSound("twinkle");revealed=i+1;}
                var line=lines[i];line.Modulate=new Color(1,1,1,u);
                line.Position=new(542+30*(1-u),line.Position.Y);
            }
            if(t>=.4f+lines.Count*.35f){next.Text="Return to glyph";storyMotion=null;}
        };
        storyMotion(0);
    }
}
