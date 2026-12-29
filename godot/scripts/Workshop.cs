using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    float previewClock,previewDuration,previewContact;
    int previewHitFrame;
    bool previewHit,previewCast;
    Fighter performer=null!;
    int previewSlot,recipient;

    // A stage for one cast. It doesn't change the active run, profile or RNG.
    void Workshop(Fighter f,int slot,bool slow=false){
        Reset("workshop");Scene(3);
        performer=f;previewSlot=slot;previewClock=0;
        previewHit=previewCast=false;
        bool helps=Valley.Support(f,slot);
        recipient=helps?int.MaxValue:-Math.Sign(f.Id);
        Pace(slow?2:1);
        valley.Camera.Position=new(0,4.28f,f.MidBoss?10.57f:9.51f);
        valley.Camera.LookAt(new(0,1.65f,0));
        valley.AddUnit(f.Id,f.Model,f.School,new(-2.69f,0,.47f),3.23f,f.Model==12110?2.42f:f.Boss||f.MidBoss?3.14f:2.27f,f.Boss||f.MidBoss);
        valley.AddUnit(recipient,helps?10291:1019,helps?School.Fire:School.Dark,new(2.41f,0,-.35f),.03f,2.1f);
        Fill(0,0,1280,84,new("081320eb"));
        Fill(0,83,1280,2,Tint(f.School));
        Ability(f,slot,26,10,64);
        Text(f.Skill(slot),110,4,670,44,30,Gold);
        Text($"{f.School}   /   {(f.Boss||f.MidBoss?f.Name:f.Family.Name)}",111,46,649,29,18,Tint(f.School));
        if(tour=="showcase"){
            Text(new[]{"BASIC","SKILL II","SIGNATURE"}[slot],1020,20,225,43,20,Dim,true);
            return;
        }
        Button(reviewFromJournal?"‹  Journal":"‹  Roster",1076,14,175,54,LeaveWorkshop);
        Button(slow?"½ speed":"1× speed",872,14,182,54,()=>Workshop(f,slot,!slow));
        int at=Array.FindIndex(kits,k=>k.kind==f.Kind&&k.model==(f.MidBoss||f.Boss?f.Model:0));
        void Browse(int direction){
            int index=at<0?(direction>0?0:kits.Length-1):(at+direction+kits.Length)%kits.Length;
            var next=StudyActor(index,true);
            if(!next.IndependentBoss)next.School=f.School;
            Workshop(next,slot,slow);
        }
        Button("‹",475,14,63,54,()=>Browse(-1),size:30);
        Text(at<0?"Review casts":$"Review  {at+1} / {kits.Length}",542,15,238,51,20,Dim,true);
        Button("›",786,14,63,54,()=>Browse(1),size:30);
        Fill(0,605,1280,115,new("081320eb"));
        Fill(0,561,1280,44,new("081320d9"));
        if(!f.Boss&&!f.MidBoss){
            var line=$"{f.Category}   /   {f.Job}     •     {f.Formula(slot)}";
            if(f.Awakened&&slot==f.Gift.Slot)line+="     •     "+f.Gift.Change;
            if(slot==2&&f.Build==Build.Protector)line+="     •     Team shield equal to DEF";
            if(slot==2&&f.Signature==Technique.Haven)line+="     •     Shield 14% of support power";
            Fill(0,478,1280,42,new("081320d9"));Text(line,16,478,1248,42,19,Cream,true);
        }
        if(!f.IndependentBoss){
            Fill(0,520,1280,41,new("081320d9"));
            Text(f.Describe(slot)+(slot==2&&f.Bonus.Length>0?"    /    "+f.Bonus:""),22,520,1236,41,18,Gold,true);
        }
        Text(f.Motion(slot),18,561,1244,44,18,Dim,true);
        for(int i=0;i<3;i++){
            int n=i;
            Button("",22+i*344,626,330,72,()=>Workshop(f,n,slow),i==slot);
            Ability(f,i,31+i*344,635,54);
            Text(f.Skill(i),94+i*344,636,246,50,19,i==slot?Gold:Cream);
        }
        Button("Replay",1056,626,194,72,()=>Workshop(f,slot,slow),true);
    }
    ActionLog PreviewAction(){
        bool helps=Valley.Support(performer,previewSlot);
        return new(performer.Id,previewSlot,performer.Skill(previewSlot),[new Hit(recipient,helps?-100:100,helps?"Cleanse":"")]);
    }
    // The preview plays the same beat as a fight at 1x, stretched by scale.
    void Pace(float scale){
        var beat=Valley.Timing(performer,PreviewAction(),false);
        previewDuration=beat.Length*scale;previewContact=beat.Contact*scale;
    }
    void UpdatePreview(float delta){
        previewClock+=delta;
        if(previewClock<.21f)return;
        var f=performer;
        bool helps=Valley.Support(f,previewSlot);
        if(!previewCast){
            previewCast=true;
            valley.Strike(f,PreviewAction(),previewDuration,false);
            CastSound(f,PreviewAction(),previewDuration<1.2f?3:1,false,lead:previewContact);
        }
        if(!previewHit&&previewClock>=.21f+previewContact){
            previewHit=true;previewHitFrame=frames;
            if(!helps){valley.Play(recipient,"CombatWound");float jolt=Valley.Weight(f,previewSlot)??(previewSlot==2?.2f:previewSlot==1?.11f:.06f);valley.Shake(jolt,Tremor(jolt));}
            if(!CastSound(f,PreviewAction(),previewDuration<1.2f?3:1,true))Cue(helps?5:(int)f.School,previewSlot==2);
        }
        if(previewClock>=previewDuration+.21f&&previewClock<previewDuration+.21f+delta)
            valley.Play(recipient,"Stand");
    }

    static readonly (int kind,School school,int slot,int model,string name)[] studies=[
        (0,School.Fire,0,0,""),(0,School.Fire,2,0,""),(6,School.Water,2,0,""),(4,School.Wind,2,0,""),
        (22,School.Fire,2,0,""),(3,School.Dark,2,0,""),(1,School.Water,1,0,""),(1,School.Water,2,0,""),
        (9,School.Water,2,0,""),(13,School.Light,2,0,""),(10,School.Wind,2,0,""),(2,School.Dark,2,0,""),
        (12,School.Dark,2,0,""),(11,School.Water,2,0,""),(15,School.Dark,2,3222,"Baron Silverlaine"),
        (12,School.Dark,1,2353,"Archmage Arugal"),(12,School.Dark,2,2353,"Archmage Arugal"),
        (17,School.Light,2,0,""),(16,School.Fire,2,0,""),(19,School.Fire,2,0,""),
        (19,School.Fire,2,12110,"Garr"),(16,School.Fire,2,11121,"Ragnaros"),
        (5,School.Fire,2,0,""),(7,School.Wind,2,0,""),(8,School.Dark,2,0,""),
        (14,School.Fire,2,0,""),(15,School.Dark,2,0,""),(18,School.Water,2,0,""),
        (20,School.Wind,2,0,""),(21,School.Light,2,0,""),(23,School.Fire,2,0,""),
        ..Enumerable.Range(0,Book.Families.Length).Where(i=>Book.Variants[i]!=null)
            .Select(i=>(i,(School)((i*3+1)%5),2,0,""))];
    static readonly (int kind,School school,int slot,int model,string name)[] kits=
        studies.DistinctBy(x=>(x.kind,x.model)).ToArray();
    static Fighter StudyActor(int index,bool awakened){
        var (kind,school,_,model,name)=kits[index];
        return new Fighter{Id=model==0?1:-1,Hp=1,Kind=kind,School=school,Name=name,
            Model=model==0?Book.Families[kind].Models[awakened?1:0]:model,
            Boss=model is 2353 or 11121,MidBoss=model is 3222 or 12110};
    }
    static IEnumerable<(Fighter actor,int slot)> UniqueCasts(){
        var seen=new HashSet<string>();
        for(int i=0;i<kits.Length;i++)foreach(var school in Enum.GetValues<School>()){
            var f=StudyActor(i,true);
            if(!f.IndependentBoss)f.School=school;
            for(int slot=0;slot<3;slot++)
                if(seen.Add(f.Icon(slot)))yield return (f,slot);
        }
    }
    (Fighter actor,int slot)[]? checksByIcon;
    int unpainted;
    void TourKits(){
        // Render each reviewed kit through the same controls used by the
        // roster, then exercise combat timing at triple speed (fixed 30 Hz).
        const int length=36;
        if(frames<=36){
            switch(frames){
                case 1:Roster();break;
                case 6:Tap("roster",827,441);break;
                case 10:if(previewSlot!=2)throw new InvalidOperationException("Wrong preview slot");
                    Tap("workshop",821,42);break;
                case 15:Tap("workshop",972,39);break;
                case 20:if(previewDuration<3)throw new InvalidOperationException("Slow motion failed");
                    Tap("workshop",1142,661);break;
                case 29:
                    using(var shot=GetViewport().GetTexture().GetImage())
                        shot.SavePng(Path.Combine(Arg("evidence"),"Workshop-controls.png"));
                    Tap("workshop",1189,46);break;
                case 36:if(page!="roster")throw new InvalidOperationException("Back to roster failed");break;
            }
            return;
        }
        int tick=(frames-37)%length,n=(frames-37)/length;
        checksByIcon??=UniqueCasts().ToArray();
        if(n==checksByIcon.Length){GD.Print("KITS PASS ",n,unpainted>0?$" unpainted={unpainted}":"");CloseGame();return;}
        if(tick==0){
            var (f,slot)=checksByIcon[n];
            Workshop(f,slot);
            Pace(1/3f);
            // A support-package move may still be waiting for its painting. Any other move must have one.
            if(media.Texture(f.Icon(previewSlot))==null){
                if(Book.Artwork[f.Icon(previewSlot)].Tile<Book.AddedTiles)throw new InvalidDataException(f.Skill(previewSlot));
                unpainted++;
            }
        }
        if(tick==14&&!valley.GetChildren().Any(n=>n is Arpg.Client.Vfx.VfxNode or Sculpt))
            throw new InvalidDataException($"No effects for {performer.Skill(previewSlot)}");
        if(tick==35&&(!previewHit||valley.Infused||valley.Figures[performer.Id].Position.DistanceTo(valley.Places[performer.Id])>.01f))
            throw new InvalidDataException($"No recovery for {performer.Skill(previewSlot)}");
    }
    void TourWorkshop(){
        const int length=128;
        int tick=(frames-1)%length,n=(frames-1)/length;
        if(n==studies.Length){GD.Print("SHOWCASE PASS ",n);GetTree().Quit();return;}
        if(tick==0){
            var (kind,school,slot,model,name)=studies[n];
            var f=new Fighter{Id=model==0?1:-1,Hp=1,Kind=kind,School=school,Name=name,
                Model=model==0?Book.Families[kind].Models[1]:model,
                Boss=model is 2353 or 11121,MidBoss=model is 3222 or 12110};
            Workshop(f,slot);
        }
        if(tick==121&&(!previewHit||valley.Infused))throw new InvalidDataException($"Cast {n} failed");
        // Frame the stills on the hit itself and its aftermath.
        int since=previewHit?frames-previewHitFrame:-1;
        if(Arg("evidence")!=""&&since is 4 or 18){
            using var shot=GetViewport().GetTexture().GetImage();
            if(shot.SavePng(Path.Combine(Arg("evidence"),$"review-{n*2+(since==4?0:1)}.png"))!=Error.Ok)
                throw new IOException("Could not save spell review");
        }
    }
}
