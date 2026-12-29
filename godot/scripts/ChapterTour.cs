using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    int roadShot,roadFrame,roadStarts;
    string roadSnapshot="";
    void ScoutLocations(){
        if(roadShot==Book.Locations.Length){GD.Print("SCOUT PASS");CloseGame();return;}
        if(roadFrame==0){
            Reset("scout");
            valley=new Valley();AddChild(valley);
            valley.Setup(media,roadShot,route:new Trip(Mode.Campaign,roadShot));
        }else if(roadFrame%2==0)RewardCapture($"Scout-{roadShot:00}-{roadFrame/2-1}");
        if(roadFrame==18){roadFrame=0;roadShot++;return;}
        if(roadFrame%2==0)valley.Survey(roadFrame/2);
        roadFrame++;
    }

    void ChapterTour(){
        if(Arg("scout")=="yes"){ScoutLocations();return;}
        int start=int.Parse(Arg("region","1"))-1;
        int count=int.Parse(Arg("count",(Book.StoryCount-start).ToString()));
        bool film=Arg("film") is "yes" or "cast" or "shire" or "firstten" or "south" or "north" or "reel";
        bool checkVoices=Arg("film")=="voices";
        int[] sample=Arg("film") switch{
            "south"=>Enumerable.Range(0,10).ToArray(),"north"=>Enumerable.Range(10,10).ToArray(),
            "reel"=>Enumerable.Range(2*start,2*count).ToArray(),
            "shire"=>[0,1],"cast"=>[0,1,2,4,6],"firstten"=>Enumerable.Range(0,20).ToArray(),
            _=>[0,4,7,10,13,16,19]};
        if(page=="story-book"){
            if(roadShot==0){
                if(frames<5)return;
                if(!film&&Arg("stills")!="off")RewardCapture("routine-Region-Book");
                roadSnapshot=Profiles.Encode(p);
                if(CampaignStories.Length!=Book.StoryCount||Book.Chapters.Length!=Book.StoryCount||Book.Locations.Length!=Book.Regions.Length||
                   Book.Chapters.Any(row=>row.Length!=8)||CampaignStories.Any(c=>c.Notes.Length!=7))
                    throw new InvalidDataException("Campaign length");
            }
            if(Profiles.Encode(p)!=roadSnapshot)throw new InvalidDataException("Story replay changed progress");
            if(roadShot==(film?sample.Length:2*count)){
                int expected=p.Sound?4*roadShot:0;
                if((checkVoices||film||!p.Sound)&&roadStarts!=expected)
                    throw new InvalidDataException($"Expected {expected} voice starts, got {roadStarts}");
                GD.Print($"REGION PASS {roadShot} scenes, {roadStarts} voice starts, unchanged progress");
                CloseGame();return;
            }
            int slot=film?sample[roadShot]:roadShot+start*2;
            var route=new Trip(Mode.Campaign,slot/2,slot%2==0?1:7);
            if(!film&&area<route.Area){
                int before=area;
                Tap("story-book",476,620);
                if(area!=before+1)throw new InvalidDataException("Story page navigation");
                return;
            }
            if(!File.Exists(media.FileName($"story-{Book.SourceArea(route.Area)}.json")))throw new InvalidDataException("Location missing");
            roadShot++;
            roadFrame=0;
            if(film)RoadScene(route,slot%2==1,()=>{RoadBook(route.Area);Fill(0,0,1280,720,Colors.Black);},review:true);
            else{
                Tap("story-book",1127,137+slot%2*88);
                if(page!="chapter"||area!=route.Area)throw new InvalidDataException($"Replay {slot}");
            }
            return;
        }
        if(page!="chapter")throw new InvalidDataException(page);
        if(film)return;
        if(roadFrame==0)storyTime=.77f;
        if(roadFrame%2==0&&roadFrame>=2){
            int view=roadFrame/2-1;
            if(Arg("stills")!="off")RewardCapture($"routine-{Arg("film")}-{roadShot+start*2:00}-{view}");
            if(checkVoices&&view<4){
                Tap("chapter",1192,669);
                storyTime+=.32f;
            }
            else if(view<5)storyTime=chapterMarks[view]+(view<4?1.42f:.64f);
            else if(roadShot%4==0)Tap("chapter",1187,25);
            else Back();
        }
        roadFrame++;
    }
}
