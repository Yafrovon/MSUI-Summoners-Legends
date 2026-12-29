using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    Action? finishScene;
    float[] chapterMarks=[];
    bool PlayCampaign=>!Pilot&&(!qa||Arg("first-call")=="preview"||tour is "chapters" or "opening")&&p.Repeat==null;
    static bool HasStory(Trip t)=>t.Scenario&&t.Tier==0&&t.Area>=0&&t.Area<Book.StoryCount;
    bool BeforeBattle(){
        var t=trip;
        if(!PlayCampaign||!HasStory(t)||t.Stage!=1||p.ClearedAt(t.Area,0)>0||
           p.Wins.Contains(t.Key)||p.SeenScenes.Contains(t.SourceIndex))return false;
        RoadScene(t,false,()=>{
            p.SeenScenes.Add(t.SourceIndex);
            StartFight();
        });
        return true;
    }
    void AfterBoss(Report r){
        if(!PlayCampaign||!HasStory(trip)||trip.Stage!=7||!r.First||!r.Win){BeginRewards(r);return;}
        // Boss settlement is already saved. Retain the actual victorious party.
        RoadScene(trip,true,()=>BeginRewards(r),true);
    }

    // Disposable Windows story viewer only. Back exits the sequence at
    // the current region. Each next scene starts after the last one ends.
    bool watchingRoad;
    void WatchRoad(int region,bool ending=false){
        watchingRoad=true;
        area=region;
        RoadScene(new Trip(Mode.Campaign,region,ending?7:1),ending,()=>{
            int next=region+(ending?1:0);
            if(watchingRoad&&next<Book.StoryCount)WatchRoad(next,!ending);
            else{
                watchingRoad=false;
                RoadBook(region);
            }
        },review:true);
    }

    void RoadBook(int region,int note=-1){
        area=region;
        Reset("story-book");Header("Campaign stories",Map);
        var book=CampaignStories[region];
        int cleared=p.ClearedAt(region,0);
        var zone=Book.Regions[region];
        Inlay(30,108,508,578);
        ImageAt(zone.Map,48,129,470,315);
        if(qa&&Arg("tour")=="storybook")Button("Watch from here",65,146,222,58,()=>WatchRoad(region),true);
        Wash(48,318,470,126,"0b132200","09121af7");
        Text(zone.Name,60,370,447,61,30,Cream,true);
        Text(book.Title,52,459,465,57,26,Gold,true);
        Text($"{region+1} / {Book.StoryCount}     •     {cleared} / 7 cleared",51,517,466,43,19,Dim,true);
        Button("‹",54,591,70,61,()=>RoadBook(region-1),false,region>0,29);
        Button("Region map",141,591,285,61,()=>{tier=0;Map();},true);
        Button("›",443,591,70,61,()=>RoadBook(region+1),false,region+1<Book.StoryCount&&cleared==7,29);
        bool started=cleared>0||p.SeenScenes.Contains(Book.SourceArea(region)*7);
        for(int j=0;j<2;j++){
            bool ending=j==1,open=ending?cleared==7:started;
            int y=108+j*88;
            var route=new Trip(Mode.Campaign,region,ending?7:1);
            Button("",565,y,682,77,()=>RoadScene(route,ending,()=>RoadBook(region,note),review:true),false,open);
            Text(ending?"II":"I",578,y+9,68,55,24,Gold,true);
            Text(ending?"After "+route.Title:Book.Locations[region],656,y+6,410,63,23,open?Cream:Dim);
            Text(open?"Replay   ›":"Locked",1086,y+9,131,55,19,open?Gold:Dim,true);
        }
        Inlay(565,298,682,388);
        Text("Field notes",598,317,320,41,25,Gold);
        Text("Optional   /   "+zone.Name,876,320,354,36,17,Dim,true);
        note=note<0?Math.Min(6,cleared):note;
        for(int i=0;i<7;i++){
            int n=i;
            Button((n+1).ToString(),598+89*i,373,78,55,()=>RoadBook(region,n),n==note,started&&n<=cleared,21);
        }
        Text(zone.Stages[note],598,450,604,41,22,Gold);
        var entry=book.Notes[note];
        string hint=started?book.Visitor+"    “"+entry.Local+"”\n\nMara    “"+entry.Mara+"”":"Start the region to open the first entry.";
        Text(hint,598,491,616,175,20,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
    }

    void RoadScene(Trip t,bool ending,Action done,bool inPlace=false,bool review=false){
        Reset("chapter",inPlace);
        storyTime=0;
        var chapter=CampaignStories[t.Area];
        var lines=Book.Chapters[t.Area];
        string motif=lines[0];
        string[] dialogue=ending?[lines[5],lines[6],lines[7],chapter.Coda]:lines[1..5];
        // The field stays alive under the cutaway. Removing it from the tree
        // would dispose the terrain bindings and invalidate the reward pose.
        var previous=inPlace?valley:null;
        var environment=previous?.GetChildren().OfType<WorldEnvironment>().FirstOrDefault();
        var oldSky=environment?.Environment;
        if(previous!=null){
            previous.Discharge();
            previous.Hide();
            previous.ProcessMode=ProcessModeEnum.Disabled;
            if(environment!=null)environment.Environment=null;
        }
        valley=new Valley();
        AddChild(valley);
        valley.Setup(media,t.Area,route:t);
        var cam=valley.Camera;
        cam.MakeCurrent();
        float previousVolume=music.VolumeDb;
        bool finished=false;
        void Finish(){
            if(finished)return;
            finished=true;
            music.VolumeDb=previousVolume;
            finishScene=null;
            if(previous!=null){
                RemoveChild(valley);valley.QueueFree();
                valley=previous;
                if(environment!=null)environment.Environment=oldSky;
                valley.ProcessMode=ProcessModeEnum.Inherit;
                valley.Show();valley.Camera.MakeCurrent();
            }
            done();
        }
        finishScene=Finish;
        const int Guide=901,Guest=902,Passer=903;
        Vector3 Ground(float x,float z,float h=0)=>valley.OnRoad(x,z,h);
        Node3D Actor(int id,int model,float x,float z,float yaw,float size){
            valley.AddUnit(id,model,School.Light,Ground(x,z),yaw-Mathf.Pi,size,true,performance:true);
            valley.LowerWeapon(id);
            var actor=valley.Figures[id];
            actor.GetChild<Node3D>(1).Hide();
            return actor;
        }
        static void Turn(Node3D actor,float yaw)=>actor.GetChild<Node3D>(0).Rotation=new(0,yaw,0);
        static FilmSpeech Face(Node3D actor){
            var face=new FilmSpeech();
            if(actor.FindChildren("*","Skeleton3D",true,false).OfType<Skeleton3D>().FirstOrDefault() is {} bones)
                bones.AddChild(face);
            else face.Free();
            return face;
        }
        int place=Book.SourceArea(t.Area);
        float sign=(place%2==0?1:-1)*(ending?-1:1);
        float left=-1.25f*sign,right=1.25f*sign;
        float towardGuest=sign>0?-.12f:-3.02f,towardMara=sign>0?-2.93f:-.21f;
        var guide=Actor(Guide,10129,left,.52f,towardGuest,2.06f);
        DressMara(guide);
        // They need to see each other's hands. The drawn staff also
        // crossed Mara's face when she questioned Voss at the tower.
        bool voss=chapter.Visitor=="Voss";
        if(!voss)valley.Carry(Guide,"db-19356-0");
        float stature=chapter.Model switch{1598 or 1569 or 9550=>1.58f,7110=>1.32f,3826=>2.46f,4173 or 4849=>2.25f,_=>2.09f};
        var guest=Actor(Guest,chapter.Model,right,.04f,towardMara,stature);
        bool surrender=ending&&motif=="Answer";
        var rig=Face(guide);
        var local=Face(guest);
        bool arrives=!ending&&motif is "Forge" or "Berth" or "Truce" or "Saw" or "Lift" or "Tracks" or "Burns" or "Snow" or "Convoy" or "Mould" or "Flight";
        bool tracks=motif=="Scent"&&!ending;
        bool grave=motif=="Grave",finale=motif=="Bargain"&&ending;
        bool whistle=motif=="Home"&&ending;
        bool bound=motif is "Brother" or "Bait" or "Iron" or "Lesson" or "Relay" or "Answer";
        bool captive=finale||ending&&grave||bound;
        bool frees=captive&&ending;
        bool horse=motif=="Purse"&&!ending||motif=="Convoy"&&!ending||motif=="Ore"&&ending||motif=="Thirst"&&ending;
        Node3D? passer=tracks?Actor(Passer,Book.Families[4].Models[0],.29f,1.73f,2.14f,1.16f):
            captive?Actor(Passer,motif=="Brother"?10186:motif is "Answer" or "Relay"?8489:1943,0,-4,-1.57f,1.87f):
            horse?Actor(Passer,2405,-4,-5,0,2.56f):null;
        bool walkHome=ending&&motif is "Scent" or "Purse" or "Wheel" or "Forge" or "Seal" or "Saw" or "Lift" or "Dust" or "Thirst" or "Causeway" or "Tide" or "Burns" or "Tracks" or "Snow" or "Pilot" or "Reeds" or "Convoy" or "Mould" or "Ore" or "Flight";
        bool survivor=ending&&motif is "Truce" or "Home";
        const int Second=904,Father=905,Stranger=906;
        int model=motif switch{"Purse" or "Truce" or "Tide" or "Tracks" or "Snow" or "Pilot"=>1943,
            "Seal" or "Saw" or "Mould" or "Ore"=>1569,"Lift"=>7110,"Flight"=>4849,_=>8489};
        var background=walkHome||survivor?Actor(Second,model,-3,-3.15f,0,motif=="Forge"?1.25f:model==1569?1.57f:1.89f):null;
        var smith=ending&&motif is "Forge" or "Saw" or "Dust" or "Reeds" or "Mould"?Actor(Father,
            motif=="Dust"?8489:motif=="Reeds"?10151:motif=="Saw"?7110:1569,-3,-3.5f,0,motif=="Saw"?1.32f:1.59f):null;
        var stranger=finale?Actor(Stranger,10151,1.8f,-7,1.57f,2.29f):null;
        if(stranger!=null){OnTheRidge(stranger);valley.Carry(Stranger,"db-19356-0");}
        if(motif=="Truce"&&!ending)for(int i=0;i<2;i++){
            Actor(910+i,10151,i==0?-3.2f:3.2f,-4,1.57f,2.1f);
            valley.Carry(910+i,"elwynn-main-hand-01");
        }
        if(motif is "Forge" or "Truce" or "Bargain")valley.Carry(Guest,"elwynn-main-hand-01");
        var keyLight=new OmniLight3D{Position=Ground(0,2,2.1f),LightEnergy=place==2?.39f:.55f,OmniRange=6,LightColor=new("ffdea7")};
        valley.AddChild(keyLight);
        var cues=new List<(float Start,Action Run,bool Pose)>();
        void At(float when,Action run)=>cues.Add((when,run,false));
        void Act(float when,int id,string clip,float speed=1)=>cues.Add((when,()=>valley.Play(id,clip,speed,.13f),true));
        AudioStreamPlayer? speaking=null;
        var mouths=new float[4][];
        var voices=new float[4];
        // Keep one performance per line. A jump stops the previous speaker
        // and resumes the room tone at the destination.
        var beds=new List<(AudioStreamPlayer Player,float Start,float Length)>();
        float Audio(string name,float when,float gain,int line=-1,bool ambience=false){
            var path=media.FileName($"road-{name}.wav");
            if(!File.Exists(path)){
                if(tour=="chapters"&&Arg("film")!="boards")throw new FileNotFoundException(path);
                return 0;
            }
            var wav=AudioStreamWav.LoadFromFile(path);
            float length=(float)wav.GetLength();
            if(line>=0)mouths[line]=FilmSpeech.Envelope(wav);
            if(p.Sound&&!quietOutput){
                var player=new AudioStreamPlayer{Stream=wav,VolumeDb=gain};
                ui.AddChild(player);
                filmTracks.Add(player);
                if(ambience)beds.Add((player,when,length));
                At(when,()=>{
                    if(line>=0){
                        speaking?.Stop();
                        speaking=player;
                        if(tour=="chapters")roadStarts++;
                    }
                    player.Play();
                });
            }else wav.Dispose();
            return length;
        }
        float[] marks=new float[5];
        marks[0]=ending?2.42f:arrives?3.7f:3.17f;
        const float lead=.10f;
        for(int i=0;i<4;i++){
            // The retired route also used road-11 through road-20. Never
            // play those recordings under a different conversation.
            string take=t.Area>=10?$"home-{t.Area+1}-{(ending?4:0)+i}":
                ending&&i==3?$"{t.Area+1}":$"{t.Area+1}-{(ending?4:0)+i}";
            voices[i]=Audio(take,marks[i]+lead,-1,i);
            float breath=(motif,ending,i) switch{
                ("Home",true,0)=>2.93f,
                ("Grave",true,1) or ("Bargain",true,1) or ("Berth",true,0)=>.95f,
                (_,_,3)=>.63f,
                _=>.35f
            };
            float reading=Math.Max(2.55f,dialogue[i].Length/17.5f+.28f);
            marks[i+1]=marks[i]+Math.Max(reading,lead+voices[i]+breath);
            if(tour=="chapters"&&Arg("film")!="boards"&&(voices[i]<.4f||mouths[i] is not {Length:>0}||!mouths[i].Any(x=>x>.08f)))
                throw new InvalidDataException($"Invalid dialogue take {take}");
        }
        float duration=voices.Sum();
        float echo=marks[4];
        float end=echo+(surrender?6.7f:finale?2.84f:tracks?2.32f:1.19f);
        chapterMarks=marks;
        if(tour=="chapters")GD.Print($"REGION {t.Area+1} {(ending?"return":"arrival")} {motif} {end:F2} {duration:F2}");
        string bed=place switch{7 or 11 or 15 or 16 or 21 or 22 or 25 or 29 or 36=>"muster-quay",
            1 or 8 or 12 or 17 or 18 or 20 or 23 or 26 or 27 or 35 or 37 or 38=>"gust-1",
            2 or 5 or 9 or 10 or 13 or 28 or 30 or 33 or 34 or 39=>"fire-3",_=>"leaf-1"};
        Audio(bed,0,-11,ambience:true);
        Audio(bed,marks[2]-.36f,-19,ambience:true);
        for(int i=0;i<4;i++){
            int actor=i%2==0?Guest:Guide;
            string gesture=dialogue[i].EndsWith('?')?"Question":(motif,i,ending) switch{
                ("Lift" or "Thirst" or "Tide" or "Pride",0,true)=>"Laugh",
                ("Watcher" or "Nest" or "Bait" or "Tracks" or "Rookery",2,false)=>"Point",
                ("Answer" or "Door" or "Sleep",0,true)=>"Bow",
                ("Watcher",0,true) or ("Lesson",1,true)=>"Wave",
                ("Convoy" or "Mould" or "Die" or "Ore",2,false)=>"Exclaim",
                ("Iron" or "Well" or "Seed",0,false)=>"UseStanding",
                ("Purse",0,true) or ("Wheel",0,true)=>"Laugh",
                ("Scent",3,false) or ("Wheel",0,false) or ("Truce",2,true) or ("Bargain",0,true)=>"Point",
                ("Bargain",1,true) or ("Grave",1,true)=>"SpellCast",
                ("Seal",0,false)=>"UseStanding",("Bargain",1,false)=>"Bow",
                ("Forge",2,false)=>"Exclaim",
                ("Home",3,true) or ("Grave",3,true)=>"Bow",_=>"Talk"};
            Act(marks[i],actor,gesture,.92f);
            Act(marks[i]+Math.Clamp(voices[i],1.75f,3.1f),actor,"Stand");
            if(i==1&&motif is "Wheel" or "Seal")Act(marks[i]+1.28f,Guest,"Nod");
            if(i==1||i==3)Audio("cloth-1",marks[i]-.19f,-15);
        }
        if(walkHome){
            Act(0,Second,"Walk");
            if(smith!=null&&motif!="Forge")Act(0,Father,"Walk");
        }
        if(tracks){
            Actor(Second,8489,-1.22f,-20.76f,-1.5f,1.6f);
            Act(0,Second,"Kneel");
            Act(marks[3]+3.27f,Second,"Wave");
            Act(marks[3]+4.14f,Passer,"Stand");
        }
        if(survivor)Act(marks[2],Second,"Nod");
        if(arrives){
            Act(0,Guest,"Run",.84f);
            for(int i=0;i<8;i++)Audio(i%2==0?"foot-1":"foot-3",.64f+i*.34f,-8);
        }else if(motif is "Seal" or "Bargain")Act(.3f,Guest,"UseStanding");
        else if(ending&&walkHome)Act(.4f,Guest,"Wave");
        if(tracks){
            Act(.12f,Guest,"Kneel");
            Act(marks[3]-.29f,Passer,"Run");
            Audio("leaf-1",marks[3]-.27f,-10);
        }
        if(horse){
            Act(0,Passer,"Walk");
            Act(5,Passer,"Stand");
            Audio("foot-3",.63f,-8);
        }
        float release=finale?marks[3]+.68f:surrender?marks[2]-1.45f:bound?marks[1]+1.13f:marks[0]+.84f;
        if(captive)Act(.1f,Passer,bound?"KneelLoop":"Kneel");
        if(frees){
            Act(release,Passer,"Walk");
            Audio("ward-2",release-.27f,-6);
            if(bound){
                Act(release-.56f,surrender?Guest:Guide,"UseStanding");
                Act(release+3.35f,Passer,"Stand");
                for(int i=0;i<6;i++)Audio(i%2==0?"foot-1":"foot-3",release+.31f+.47f*i,-12);
            }
        }
        if(grave&&!ending){
            for(int i=0;i<5;i++)Audio("knock",marks[0]+1.99f+i*.28f+(i>=3?.42f:0),-2);
        }
        if(motif=="Forge"){
            Audio("mail-1",.3f,-5);Audio("mail-1",1.36f,-6);
            if(smith!=null)Act(0,Father,"Walk");
        }
        if(whistle)Audio("reply",marks[1]-2.7f,-6);
        if(surrender){
            Audio("reply",echo,-7);
            Audio("reply",echo+2.79f,-12);
        }
        if(motif is "Saw" or "Lift" or "Die" or "Mould" or "Iron"){
            if(motif!="Mould"||ending){
                Audio("mail-1",.54f,-5);
                Audio("mail-1",1.39f,-7);
            }
            if(!ending&&motif!="Iron")Audio("edge-3",marks[2]-.18f,-10);
        }
        if(motif is "Pride" or "Well")for(int i=0;i<7;i++)Audio("foot-3",.24f+i*.53f,-13);
        if(motif is "Seed" or "Burns"&&ending)Audio("leaf-1",marks[0]-.21f,-9);
        if(motif is "Watcher" or "Rookery" or "Flight" or "Nest")Audio("gust-1",marks[0]-.42f,-7);
        if(finale){
            Act(marks[1],Stranger,"SpellCast");
            Act(marks[1]+2.4f,Stranger,"Stand");
            Act(marks[2]-.65f,Stranger,"Walk");
            Audio("ward-2",marks[1]+.35f,-12);
            Audio("gust-1",marks[2]-.65f,-8);
            Act(release,Guide,"Kneel");Act(release+4.78f,Passer,"Stand");
        }
        if(!ending)Act(echo-.28f,Guide,"Walk");
        cues.Sort((a,b)=>a.Start.CompareTo(b.Start));
        int cue=0;
        var evidence=RoadEvidence(motif,ending);
        var evidenceAt=Ground(0,1.18f);
        evidence.Position=evidenceAt;
        var circle=RoadBinding(captive||grave);
        var memory=RoadMemory(motif,ending,marks,release,end);
        var business=RoadBusiness(motif,ending,marks,end,Actor);
        Fill(0,0,1280,58,Colors.Black);
        Fill(0,610,1280,110,Colors.Black);
        Wash(0,493,1280,117,"05060800","050608e0");
        Text(Book.Locations[t.Area]+"     /     "+chapter.Title,43,0,1048,58,21,Cream);
        var speaker=Text("",95,568,1090,41,22,Gold,true);
        var caption=Text("",80,616,1028,93,24,Cream,true);
        caption.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        caption.ClipText=false;
        if(watchingRoad)FilmButton("Stories",959,0,130,Back);
        FilmButton("Skip   »",1098,0,158,Finish);
        var next=FilmButton("Next   ›",1125,643,138,()=>{
            int jump=Array.FindIndex(marks,m=>m>storyTime+.07f);
            if(jump<0||jump==4){Finish();return;}
            foreach(var track in filmTracks)track.Stop();
            storyTime=marks[jump];
            while(cue<cues.Count&&cues[cue].Start<storyTime-.01f){
                var missed=cues[cue++];
                if(missed.Pose)missed.Run();
            }
            foreach(var bedTrack in beds)
                if(storyTime>bedTrack.Start&&storyTime<bedTrack.Start+bedTrack.Length)
                    bedTrack.Player.Play(storyTime-bedTrack.Start);
            valley.Play(Guest,"Stand");
            valley.Play(Guide,"Stand");
        });
        var fade=Put(new ColorRect{Color=Colors.Black,MouseFilter=MouseFilterEnum.Ignore},0,0,1280,720);
        void Aim(Vector3 eye,Vector3 target,float lens){
            cam.Position=eye;cam.Fov=lens;cam.LookAt(target);
        }
        void Direct(float now){
            if(now>=end){Finish();return;}
            while(cue<cues.Count&&cues[cue].Start<=now)cues[cue++].Run();
            float Move(float a,float b)=>Mathf.SmoothStep(a,b,now);
            if(p.Sound&&!quietOutput&&duration>0){
                float underSpeech=Move(marks[0]-.75f,marks[0])*(1-Move(end-.93f,end));
                music.VolumeDb=previousVolume-5.5f*underSpeech;
            }
            int line=Array.FindLastIndex(marks,m=>now>=m);
            float age=line>=0?now-marks[line]:now;
            bool listening=whistle&&line==0&&age>voices[0]+lead;
            bool reply=surrender&&line==4&&age<5.15f;
            bool mara=line is 1 or 3;
            string words=reply?age<2.67f?"[Mara whistles two notes]":"[A pupil whistles back]":
                listening?"[Two familiar notes]":line is >=0 and <4?dialogue[line]:"";
            if(caption.Text!=words){
                caption.Text=words;
                speaker.Text=listening||line is <0 or 4?"":mara?"Mara":chapter.Visitor;
            }
            float alpha=line<0?0:Move(marks[line],marks[line]+.17f)*(line<4?1-Move(marks[line+1]-.25f,marks[line+1]):1);
            if(reply)alpha*=1-Move(echo+4.81f,echo+5.15f);
            memory?.Invoke(now);
            business?.Invoke(now);
            speaker.Modulate=caption.Modulate=new(1,1,1,alpha);
            next.Text=line>=3?ending||review?"Continue":"Fight   ›":"Next   ›";
            fade.Modulate=new(1,1,1,1-Move(0,.35f)+Move(end-.53f,end));
            int letter=(int)(age*15),frame=(int)((age-lead)*30);
            float mouth=0;
            if(line is >=0 and <4){
                if(mouths[line] is {Length:>0} envelope)
                    mouth=frame>=0&&frame<envelope.Length?envelope[frame]:0;
                else if(letter<words.Length&&char.IsLetter(words[letter]))
                    mouth=.34f+.27f*Mathf.Sin(now*28);
            }
            local.Open=mara||line==4?0:mouth;
            local.Pitch=.034f*Mathf.Sin(now*2.67f)+.05f*local.Open;
            local.Yaw=.055f*Mathf.Sin(1.43f*now);
            rig.Open=mara?mouth:0;
            rig.Yaw=.042f*Mathf.Sin(now*2.1f);
            rig.Pitch=.035f*Mathf.Sin(now*3.2f)+.055f*rig.Open;
            float depart=!ending&&!tracks?Move(echo-.31f,end):0;
            float turn=finale?Move(marks[0]+1.52f,marks[1]):depart;
            Turn(guide,Mathf.LerpAngle(towardGuest,1.57f,turn));
            guide.Position=Ground(left,.52f-depart*2);
            if(stranger!=null){
                float escape=Move(marks[2]-.65f,marks[3]+1.45f);
                stranger.Position=Ground(1.8f-escape*3,-7-escape*9);
                Turn(stranger,Mathf.LerpAngle(1.2f,1.88f,Move(marks[1]+1,marks[2]-.64f)));
            }
            if(arrives){
                float approach=Math.Clamp((now-.27f)/(marks[0]-.41f),0,1);
                guest.Position=Ground(right+.82f*sign*(1-approach),.04f-9*(1-approach));
                Turn(guest,Mathf.LerpAngle(-1.57f,towardMara,Move(marks[0]-.65f,marks[0])));
            }
            if(background!=null){
                if(walkHome){
                    if(now>=8){background.Hide();smith?.Hide();}
                    background.Position=Ground(-4.6f+Mathf.Min(now,8)*1.28f,-3.45f);
                    if(smith!=null)smith.Position=Ground(background.Position.X-1.13f,-3.72f);
                }else {
                    background.Position=Ground(right*.25f,-1.72f);
                    Turn(background,-1.54f);
                }
            }
            if(passer!=null){
                if(tracks){
                    float run=Mathf.Clamp((now-marks[3]+.29f)/4.4f,0,1);
                    passer.Position=Ground(.31f*(1-run)-1.08f*Mathf.Sin(run*Mathf.Pi),1.72f-run*20.3f);
                    Turn(passer,2.14f-.57f*Move(marks[3]-.64f,marks[3]));
                }else if(horse)passer.Position=Ground(-5+Math.Min(now,5)*1.63f,-5.2f);
                else if(ending){
                    float go=Math.Clamp((now-release)/(bound?3.35f:4.75f),0,1);
                    passer.Position=bound?Ground(.19f*sign*go,-4+go*3.42f):
                        finale?Ground(.54f*go,-4+go*3.81f):Ground(go*7,-4-go*2.3f);
                    Turn(passer,Mathf.LerpAngle(-1.57f,bound?towardGuest:finale?-1.37f:.28f,
                        bound?Move(release+2.96f,release+3.55f):Move(release-.3f,release+.24f)));
                }
            }
            if(circle!=null){
                float shrink=frees?Move(release-.32f,release+.22f):0;
                circle.Visible=shrink<1;
                var ink=(ShaderMaterial)circle.GetChild<MeshInstance3D>(0).MaterialOverride;
                ink.SetShaderParameter("clock",now*1.8f);
                ink.SetShaderParameter("power",(1-shrink)*(.96f+.14f*Mathf.Sin(now*4)+.85f*Mathf.Sin(shrink*Mathf.Pi)));
            }
            float y=(guest.Position.Y+guide.Position.Y)*.5f;
            Vector3 center=new(0,y+1.07f,.23f);
            bool insert=p.Cinema&&line==0&&evidence.Visible&&age<2.28f;
            valley.WeaponVisible(Guide,!insert&&!(finale&&line>=3)&&
                !(t.Area>=10&&bound)&&!(t.Area>=10&&chapter.Model==7110&&line==0));
            valley.WeaponVisible(Guest,!insert);
            if(!p.Cinema){
                if(tracks&&line>=3)Aim(Ground(2.6f,-9.8f,2.75f),Ground(0,-19,1.1f),44);
                else if(finale||bound)Aim(Ground(2.6f,6.4f,3.6f),Ground(0,-3.3f,1.12f),39);
                else Aim(new(0,y+2.18f,7.12f),center,36);
            }
            else if(tracks&&line>=3){
                float chase=Move(marks[3],marks[3]+3.92f);
                Aim(new(.04f+chase*.24f,1.32f+chase*.32f,passer!.Position.Z+4.71f-chase*1.23f),
                    passer.Position+new Vector3(.24f-chase*.96f,.91f,-1.51f),42-6*chase);
            }
            else if(bound&&(ending&&line is 1 or 2||!ending&&line==2)){
                var focus=passer!.Position;
                float step=ending?Move(release,release+3.35f):0;
                float stand=ending?Move(release-.25f,release+.26f):0;
                Aim(focus+new Vector3(sign*(1.42f-step*1.24f),1.79f+stand*.23f,3.06f+step*1.32f),
                    focus+Vector3.Up*(.76f+stand*.55f),46-9*step);
            }else if(finale&&line is 0 or 1){
                float push=Move(marks[0],marks[2]);
                Aim(Ground(3.55f-push*.47f,-1.11f-2.67f*push,1.46f+push*.39f),
                    stranger!.Position+Vector3.Up*1.38f,36-9*push);
            }else if(finale&&line>=3){
                float pull=Move(marks[3],end);
                Aim(Ground(5.19f-pull*.89f,-1.46f,1.73f+pull*.07f),
                    Ground(.9f,-1.63f+pull*1.77f,1.2f),47-14*pull);
            }else if(grave&&line==0){
                float push=Move(marks[0],marks[1]);
                Aim(Ground(2.5f-push*1.4f,-1,3.24f-push),Ground(0,-4,ending?.9f:.17f),46);
            }else if(whistle&&line==0&&age>voices[0]-.17f){
                Aim(background!.Position+new Vector3(.18f,1.64f,1.83f),background.Position+Vector3.Up*1.49f,35);
            }else if(smith!=null&&line==0&&motif=="Forge"){
                Aim(background!.Position+new Vector3(1.66f,1.48f,2.93f),background.Position+new Vector3(-.68f,.98f,0),38);
            }else if(line<0){
                float dolly=Move(0,marks[0]);
                float side=(place%3-1)*1.34f*sign;
                float elevation=place switch{0 or 1 or 4 or 8 or 14 or 19=>3.9f,7 or 16 or 17=>2.9f,_=>2.4f};
                if(ending)
                    Aim(new(sign*(2.26f-1.64f*dolly),y+1.68f+dolly*.6f,7.6f+.93f*dolly),
                        new(0,y+1.49f,-2+1.65f*dolly),34+3*dolly);
                else Aim(new(side*(1.5f-dolly),y+elevation+1.15f-dolly*(elevation-1),11.5f-dolly*3.9f),
                    new(0,y+2.68f-dolly*1.28f,-4+dolly*3),50-13*dolly);
            }else if(insert){
                float push=Move(marks[line],marks[line]+2.28f);
                if(tracks)Aim(evidenceAt+new Vector3(-.93f,.5f+push*.26f,.88f),evidenceAt+new Vector3(.03f,.18f,0),34);
                else Aim(evidenceAt+new Vector3(-.36f*sign,1.89f-.18f*push,1.18f-.23f*push),
                    evidenceAt+new Vector3(0,.76f,.06f),32);
            }else if(motif=="Mould"&&ending&&line==0&&age<3.4f){
                Aim(background!.Position+new Vector3(1.06f,1.86f,3.28f),
                    background.Position+new Vector3(-.52f,1.15f,0),42);
            }else if(motif=="Bait"&&!ending&&line==1){
                float push=Move(marks[1],marks[2]);
                Aim(Ground(-4.3f,-4.4f,1.51f),valley.Figures[919].Position+Vector3.Up*1.25f,35-7*push);
            }else if(motif=="Pride"&&line==2||motif=="Well"&&!ending&&line==1){
                float push=Move(marks[line],marks[line+1]);
                var herd=valley.Figures[919].Position.Lerp(valley.Figures[920].Position,.48f);
                Aim(Ground(2.94f,-1.05f,1.3f),herd+Vector3.Up*.56f,35-3*push);
            }else if(motif=="Watcher"&&line==0||motif=="Flight"&&ending&&line==0){
                var bird=valley.Figures[919];
                float fly=ending?Move(marks[0],marks[0]+3.62f):0;
                float height=motif=="Watcher"?.91f:1.28f;
                Aim(Ground(-.1f,-1.24f,1.21f),bird.Position+Vector3.Up*height,
                    motif=="Watcher"?49-25*fly:38);
            }else if(survivor&&line==2){
                Aim(background!.Position+new Vector3(-sign*.23f,1.82f,2.91f),background.Position+Vector3.Up*1.51f,29);
            }else if(line==4||line==2||line==0&&(arrives||captive||horse)){
                float slide=Move(marks[line],line<4?marks[line+1]:end);
                Aim(new(sign*(.81f-slide*1.42f),y+1.96f+.48f*slide,6.71f+slide*.7f),
                    center+Vector3.Forward*(captive||tracks?1.33f:.26f),34);
            }else{
                // Reverse across the same side of the eyeline. Frame the face
                // above the subtitle mat and leave room toward the other actor.
                float face=mara?-sign:sign;
                float drift=Move(marks[line],marks[line+1]);
                var subject=mara?guide:guest;
                float eye=mara?1.64f:chapter.Model switch{7110=>1.05f,4849 or 4173=>1.92f,3826=>1.76f,_=>Math.Clamp(valley.HeadHeight[Guest]*.83f,.72f,1.98f)};
                float distance=line==3?2.5f:2.93f;
                Aim(subject.Position+new Vector3(-face*(1.87f-.22f*drift),eye+.11f,distance-.35f*drift),
                    subject.Position+new Vector3(-face*.23f,eye-.09f,0),line==3?27:31);
            }
        }
        storyMotion=Direct;
        Direct(0);
    }
}
