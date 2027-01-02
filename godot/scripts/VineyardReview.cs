using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    void ReviewResults(Report result)
    {
        Fill(0,0,1280,720,new("07121c92"));
        Box(204,56,872,606,"091625f5","e3b567",13);
        Text(trip.Title.ToUpperInvariant(),295,77,690,32,19,Dim,true);
        Text(result.Win?"Victory":"Defeat",285,111,710,75,56,Gold,true);
        Text($"{lastTurns} actions"+(result.Win?$"     •     {result.Stars} / 3 stars":""),330,185,620,35,20,Cream,true);
        Fill(280,235,720,1,new("a28555"));
        if(result.Win){
            var g=p.Item(result.GlyphId);
            Box(258,257,764,142,"15293a",Rarity[(int)g.Grade]);
            Box(279,279,96,96,"0c1725",Rarity[(int)g.Grade]);
            ImageAt(GlyphIcon(g.Set),285,285,84,84);
            Text($"{g.Grade} {g.Set}    /    Slot {g.Slot}    •    {g.Stars} star"+(g.Stars==1?"":"s"),400,268,587,40,25,Quality(g));
            Text($"{g.Main.Label()} +{g.Value}     •     {g.Set.Pieces()} pieces grant {Book.SetBenefits[(int)g.Set]}",400,309,595,36,19,Cream);
            string extra=string.Join("     ",g.Lines.Select(s=>s.ToString()).Prepend(g.Innate?.ToString()).Where(s=>s!=null));
            Text(extra==""?"No secondary stats":extra,400,350,598,32,17,Dim);
            ImageAt("mark-gold",293,419,45,45);Text($"+{result.Gold:N0} gold",351,419,251,45,24,Gold);
            ImageAt("mark-xp",654,419,45,45);Text($"+{result.Xp:N0} XP per ally",711,419,302,45,24,Green);
            var items=result.Items;
            for(int i=0;i<items.Length;i++){
                int x=282+i*716/items.Length;
                RewardArt(items[i],x,477,40);
                Text(items[i].Label,x+48,477,716/items.Length-50,40,18,Dim);
            }
        }else{
            Text(previewMode switch{
                "solo"=>"Try Worldsplitter before the bandits can stun you.",
                "ward"=>"Bring the protector back with Life Current.",
                _=>"Try Howl before Worldsplitter to raise the party’s critical rate."
            },249,319,782,60,22,Cream,true);
        }
        Button("Menu",258,549,122,61,ReviewMenu,size:18);
        Button("Battle stats",393,549,173,61,Breakdown,size:18);
        Button("Replay",579,549,158,61,StartPreview,size:18);
        Button(previewMode=="boss"?"Vineyards   ›":"Face the boss   ›",750,549,271,61,()=>{
            previewMode=previewMode=="boss"?"play":"boss";StartPreview();
        },true);
        Text("Preview   •   Rewards are not saved",278,616,724,30,16,Dim,true);
    }

    void RewardReveal()
    {
        if(Pilot)OutdoorSound(false);
        if(!StartResultAudio(p.Last!)&&p.Last!.Win&&Pilot)SoundAt("victory");
        foreach(var node in ui.GetChildren().OfType<Control>()){
            double wait=node.Position.Y switch{>=410 and <525=>.55,>=250 and <410=>.31,_=>0};
            node.Modulate=new(1,1,1,0);
            var t=node.CreateTween().SetParallel().SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
            t.TweenProperty(node,"modulate:a",1,.35).SetDelay(wait);
            if(wait>0)t.TweenProperty(node,"position:y",node.Position.Y,.39).From(node.Position.Y+17).SetDelay(wait);
        }
    }

    int reviewTick,resultsFrames,turnBeforeSelection;
    bool checkedInput;
    float combatMusicLevel;
    bool measurePreview;
    void MeasurePreview()
    {
        ulong tick=Time.GetTicksUsec();
        if(previousTick!=0){
            double elapsed=(tick-previousTick)/1000.0;
            intervals.Add(elapsed);
            if(elapsed>33)GD.Print($"FRAME {frames} {elapsed:F2} ms, turn {fight?.Turns}, move {pending?.Name}, travel {crossing:F2}");
        }
        previousTick=tick;
        if(page!="results")return;
        intervals.Sort();
        double P(double percentile)=>intervals[(int)((intervals.Count-1)*percentile)];
        GD.Print($"VINEYARD TIMING n={intervals.Count} p50={P(.5):F2} p95={P(.95):F2} p99={P(.99):F2} above33={intervals.Count(d=>d>33)} above50={intervals.Count(d=>d>50)} max={intervals.Last():F2} ms");
        if(OperatingSystem.IsWindows()){
            using var process=System.Diagnostics.Process.GetCurrentProcess();
            GD.Print($"Peak working set {process.PeakWorkingSet64} bytes");
        }
        measurePreview=false;
    }
    // Drive the actual campaign controls, without loading a real profile.
    // Later regions have a strong QA party so a coverage check can reach
    // the final room. These runs aren't balance measurements.
    void CombatTour()
    {
        string route=Arg("route","opening");
        if(frames==1){
            p.Speed=Math.Clamp(int.Parse(Arg("speed","1")),1,3);
            p.Cinema=Arg("cuts")!="off";
            p.Sound=Arg("sound")!="off";
            p.Music=Arg("music")=="on";
            // Silent tours have no music stream and use the player default volume.
            combatMusicLevel=music.VolumeDb;
            if(p.Music&&music.Stream!=null)music.Play();
            trip=route switch{
                "opening"=>new(),
                "boss"=>new(Stage:7),
                "forest"=>new(Mode.Campaign,3,3),
                "keep"=>new(Mode.Dungeon,3),
                "raid"=>new(Mode.Raid,20),
                "tower"=>new(Mode.Tower),
                _=>throw new InvalidDataException(route)
            };
            if(route!="opening"){
                p.Progress[0]=280;
                while(p.Units.Count<trip.Count)p.Recruit(p.Units.Count,School.Wind);
                foreach(var ally in p.Units){
                    ally.Stars=6;ally.Level=60;ally.Awakened=true;
                }
            }
            if(Arg("clear")=="repeat")p.Wins.Add(trip.Key);
            StartFight();
            if(route=="raid"){
                foreach(var ally in fight!.Party){ally.Speed+=250;ally.Atk*=12;ally.Max*=8;ally.Hp=ally.Max;}
            }
            return;
        }
        if(page=="results"){
            if(Arg("clear")=="skip"&&resultsFrames==4){
                Tap("results",924,226);
                if(revealing||resultMusicLevel!=null||Math.Abs(music.VolumeDb-combatMusicLevel)>.1f)
                    throw new InvalidDataException("Result audio survived skip");
            }
            if(++resultsFrames==(Engine.GetWriteMoviePath()==""?55:130)){
                if(!checkedInput||!p.Last!.Win||p.Battles!=1)throw new InvalidDataException($"Failed {route} after {lastTurns} actions");
                GD.Print($"COMBAT PASS {route} waves={trip.Waves} actions={lastTurns} frames={frames}");
                CloseGame();
            }
            return;
        }
        if(crossing>0||intro>0){
            if(CanAim||pending!=null)throw new InvalidDataException("Input during approach");
            return;
        }
        if(pending!=null&&contact>0){
            foreach(var m in meters.Values)
                if(Math.Abs(m.Hp.Size.X-m.Trail.Size.X)>.5f)throw new InvalidDataException("Early HP drain");
        }
        VineyardTour();
    }
    void VineyardTour()
    {
        if(frames==1)measurePreview=Arg("measure")=="on";
        if(measurePreview)MeasurePreview();
        if(frames>6000)throw new TimeoutException($"Preview stalled on {page}, turn {fight?.Turns}");
        if(previewMode=="auto"&&!checkedInput){
            if(frames==2)Tap("battle",1180,649);
            if(frames==5){
                var active=pending;
                if(!p.Auto||active==null)throw new InvalidDataException("Auto did not start");
                Tap("battle",1180,649);
                if(p.Auto||active!=pending)throw new InvalidDataException("Auto interrupted cast or remained enabled");
                checkedInput=true;
            }
            return;
        }
        if(previewMode=="menu"){
            if(frames==30)Tap("preview-menu",886,623);
            if(HasReviews&&frames is 33 or 40)Tap("audition",787,62);
            if(frames is 45 or 109 or 173 or 237)Tap("audition",148+(frames-45)/64*(HasReviews?236:296),148);
            if(frames is 50 or 114 or 178 or 242)Tap("audition",160,267);
            if(frames==303)Tap("audition",1060,69);
            if(frames==319)Tap("preview-menu",900,207);
            if(frames==319&&page!="battle")throw new InvalidDataException("Menu launch");
            return;
        }
        if(page=="results"){
            if(++resultsFrames==65){
                if(!checkedInput||p.Last!.Win!=(previewMode!="solo")||p.Bag.Count!=(p.Last.Win?1:0))throw new InvalidDataException("Unexpected preview result");
                GD.Print($"VINEYARD PASS mode={previewMode} frames={frames} win={p.Last!.Win} actions={lastTurns} drops={p.Bag.Count} gold={p.Last.Gold}");
                CloseGame();
            }
            return;
        }
        if(!CanAim)return;
        var b=fight!;
        var a=b.Actor;
        void ChooseSlot(int k){
            var (left,width)=SkillBox(a,k);
            Tap("battle",left+width/2,646);
            if(selectedSlot!=k||pending!=null)throw new InvalidDataException("Skill tap committed or failed to select");
        }
        void Model(Fighter f){
            var at=valley.Camera.UnprojectPosition(valley.Places[f.Id]+Vector3.Up*valley.HeadHeight[f.Id]*.46f);
            Tap("battle",at.X,at.Y);
        }
        int pick=b.Suggest();
        if((previewMode=="play"||tour=="combat"&&Arg("route","opening")=="opening")&&a.Actions==0)pick=a.Kind==4?1:a.Kind==6?0:2;
        if(previewMode=="ward"&&a.Kind==6&&!b.Fighters[0].Alive&&a.Can(2))pick=2;
        if(previewMode=="solo"&&a.Actions==0)pick=1;
        int settle=p.Speed==1?16:5;
        if(++reviewTick<settle)return;
        if(tour=="combat"&&reviewTick==settle){
            for(int slot=0;slot<a.Slots;slot++){
                var (left,_)=SkillBox(a,slot);
                var count=ui.GetChildren().OfType<Label>().SingleOrDefault(l=>l.Position==new Vector2(left+12,621));
                int turns=a.Cool[slot];
                if(count?.Text!=(turns>0?turns.ToString():null))
                    throw new InvalidDataException($"Wrong cooldown for {a.Name} slot {slot+1}");
                if(turns==0)continue;
                int beforeTap=b.Turns;
                Tap("battle",left+41,650);
                if(selectedSlot!=-1||pending!=null||b.Turns!=beforeTap)
                    throw new InvalidDataException("Cooldown tap selected or cast a skill");
            }
            if(Arg("evidence")!=""&&a.Cool.Any(t=>t>0))
                RewardCapture($"Cooldown-{Arg("route","opening")}-{b.Turns}");
        }
        if(!checkedInput){
            if(reviewTick==settle){
                turnBeforeSelection=b.Turns;
                Model(b.Fighters.First(f=>f.Enemy));
                if(pending!=null||selectedSlot!=-1)throw new InvalidDataException("Target first");
                ChooseSlot(0);
                return;
            }
            if(reviewTick<settle*2)return;
            Model(a);
            if(selectedSlot!=0||b.Turns!=turnBeforeSelection)throw new InvalidDataException("Wrong side");
            ChooseSlot(1);
            if(tour=="combat"){
                Back();
                if(selectedSlot!=-1||paused||b.Turns!=turnBeforeSelection)throw new InvalidDataException("Back must only clear aim");
                ChooseSlot(1);
            }
            Tap("battle",1168,645);
            if(selectedSlot!=-1||b.Turns!=turnBeforeSelection)throw new InvalidDataException("Cancel");
            checkedInput=true;
            reviewTick=settle;
        }
        if(selectedSlot<0){ChooseSlot(pick);return;}
        if(reviewTick<settle*2)return;
        var (scope,targets)=b.Preview(selectedSlot);
        var target=targets.MinBy(f=>f.Hp)!;
        int before=b.Turns;
        GD.Print($"AIM {frames} {scope} ids={string.Join(',',targets.Select(f=>f.Id))} tap={target.Id}");
        if(before%2==1&&meters.TryGetValue(target.Id,out var meter)){
            var bar=meter.Parts[0].Node;
            var pt=bar.Position+bar.Size/2;Tap("battle",pt.X,pt.Y);
        }else Model(target);
        if(pending==null||b.Turns!=before+1||pending.Actor!=a.Id||pending.Skill!=pick)
            throw new InvalidDataException($"Confirm failed for {a.Name} {pick} on {target.Name}");
        if(scope is Aim.Enemy or Aim.Ally&&!pending.Hits.Any(h=>h.Target==target.Id))
            throw new InvalidDataException("Selected model did not receive the action");
        reviewTick=0;
    }
}
