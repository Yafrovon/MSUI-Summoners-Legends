using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    void ReviewMenu()
    {
        previewMode="menu";fight=null;pending=null;paused=false;
        bank?.Stop();
        selectedSlot=-1;intro=crossing=0;meters.Clear();
        foreach(var voice in voices)voice.Stop();
        OutdoorSound(true);
        Reset("preview-menu");
        valley=new Valley{Vineyard=true};AddChild(valley);valley.Setup(media,0);
        valley.Camera.Position=new(-1.4f,3.88f,8.1f);
        valley.Camera.LookAt(new Vector3(-.47f,1.08f,0));
        void Pose(int kind,School school,Vector3 where,float yaw,float height){
            valley.AddUnit(kind+1,Book.Families[kind].Models[0],school,where,yaw,height);
            valley.Figures[kind+1].GetChild<Node3D>(1).Visible=false;
        }
        Pose(0,School.Fire,new(-2.43f,0,-.34f),1.86f,2.86f);
        Pose(6,School.Water,new(-.72f,0,.38f),1.56f,1.76f);
        Pose(4,School.Wind,new(-3.94f,0,.16f),2.23f,1.94f);
        Box(739,0,541,720,"091625f6","b89155",0);
        Text("ELWYNN FOREST",779,38,290,36,17,Gold);
        Button("Exit",1120,34,118,48,CloseGame,size:17);
        Text("Encounters",777,83,449,67,42,Cream);
        void Entry(int row,string mode,string title,string caption,int kind,int slot,School school){
            int y=167+row*100;
            Button("",776,y,464,88,()=>{previewMode=mode;StartPreview();},row==0);
            Box(788,y+12,64,64,"091523","d0b281",5);
            Ability(new Fighter{Kind=kind,School=school},slot,791,y+15,58);
            Text(title,867,y+10,339,35,22,Cream);
            Text(caption,867,y+45,349,28,16,row==0?Gold:Dim);
            Text("›",1203,y+15,27,51,32,Gold,true);
        }
        Entry(0,"play","Northshire Vineyards","Starter party   •   Three waves",0,2,School.Fire);
        Entry(1,"boss","Riverpaw camp","Level 7 party   •   Boss and escorts",3,2,School.Water);
        Entry(2,"ward","The fallen protector","Revive an ally and choose a ward",6,2,School.Light);
        Entry(3,"solo","Lone warrior","Confirm a buff on yourself",0,1,School.Fire);
        Button("Spell sounds",776,590,254,62,()=>Audition(HasReviews?4:0),size:21);
        Button(p.Sound?"Sound on":"Sound off",1044,590,196,62,()=>{p.Sound=!p.Sound;ReviewMenu();},size:19);
        Text("Preview only   •   Your save is unchanged",774,662,471,36,16,Dim,true);
        Box(36,559,657,124,"071523e9","bc975d");
        Text("Summoner’s Legends",63,571,620,58,40,Gold);
        Text("Choose a skill, then tap a marked unit to cast.",65,633,600,34,21,Cream);
    }

    // Use the same identities, timings and rendered voices as combat.
    void Audition(int group=0)
    {
        OutdoorSound(false);
        bank?.Stop();
        foreach(var voice in voices)voice.Stop();
        Reset("audition",true);
        Fill(0,0,1280,720,new("05111ced"));
        Text("Spell sounds",53,34,548,60,39,Gold);
        if(HasReviews){
            Button(useRecordings?"Mix    •    ElevenLabs":"Mix    •    Original",664,35,290,60,()=>{
                useRecordings=!useRecordings;Audition(group);
            },useRecordings,size:20);
        }
        Button("Encounters",978,35,245,60,ReviewMenu);
        string[] sections=!HasReviews?["Starter party","Bandits","Support","Riverpaw"]:
            ["Starter party","Bandits","Support","Riverpaw","Five spells"];
        int step=1184/sections.Length;
        for(int i=0;i<sections.Length;i++){
            int tab=i;
            Button(sections[i],53+step*i,122,step-15,58,()=>Audition(tab),i==group);
        }
        int ancient=Array.FindIndex(Book.Families,f=>f.Name=="Ancient Protector");
        (int Kind,School School,int[] Slots)[] rows=group switch{
            1=>[(22,School.Water,[0,1,2]),(22,School.Dark,[1,2]),(22,School.Wind,[1]),(22,School.Light,[2])],
            2=>[(ancient,School.Dark,[0,1,2,3]),(6,School.Light,[1,2])],
            3=>[(3,School.Water,[0,1,2]),(3,School.Wind,[1]),(4,School.Light,[1,2])],
            4=>[(0,School.Fire,[2]),(4,School.Wind,[1]),(6,School.Water,[0]),(6,School.Light,[2]),(4,School.Wind,[2])],
            _=>[(0,School.Fire,[0,1,2]),(6,School.Water,[0,1,2]),(4,School.Wind,[0,1,2])]
        };
        int index=0;
        Tween? playback=null;
        if(group==4){
            Text("Switch mixes above to compare the same spell.",54,494,1168,42,23,Cream,true);
            Text("Your choice carries into battle.",54,539,1168,36,19,Dim,true);
        }
        var now=Text(p.Sound?"Tap a skill to hear the buildup and the hit.":"Sound is off. Enable it in Encounters.",61,612,1152,64,21,Dim,true);
        foreach(var (kind,element,slots) in rows)
        foreach(int slot in slots){
            var a=new Fighter{Kind=kind,School=element};
            var action=new ActionLog(1,slot,a.Skill(slot),[]);
            var key=VoiceKey(a,action)!;
            if(!score.ContainsKey(key+".rise")||!score.ContainsKey(key+".hit"))throw new InvalidDataException(key);
            int x=53+index%3*395+(group==4&&index>=3?198:0),y=210+index/3*129;
            index++;
            Button("",x,y,378,113,()=>{
                if(!p.Sound)return;
                playback?.Kill();
                bank?.Stop();
                foreach(var v in voices)v.Stop();
                bool wide=slot==2&&p.Cinema&&(bank!=null||recordings.ContainsKey((key+".rise",1,true)));
                float lead=Valley.Timing(a,action,wide).Contact;
                now.Text=a.Skill(slot)+"    /    Buildup";
                if(!CastSound(a,action,1,false,wide,lead))SpellSound(key+".rise",1,wide,lead);
                playback=ui.CreateTween();
                playback.TweenInterval(lead);
                playback.TweenCallback(Callable.From(()=>{
                    if(!CastSound(a,action,1,true))SpellSound(key+".hit",1);
                    now.Text=a.Skill(slot)+"    /    Impact";
                }));
                playback.TweenInterval(group==4?1.7:1.15);
                playback.TweenCallback(Callable.From(()=>now.Text="Tap a skill to play it again."));
            },enabled:p.Sound);
            Box(x+14,y+16,80,80,"0a1723","c8a568",6);
            if(slot<3)Ability(a,slot,x+18,y+20,72);
            else ImageAt(a.FourthIcon,x+18,y+20,72,72);
            Text(action.Name,x+112,y+19,257,39,23,Cream);
            Text(a.Family.Name,x+112,y+58,252,36,18,Tint(a.School));
        }
    }
}
