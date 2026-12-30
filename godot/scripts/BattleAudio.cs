using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    float? resultMusicLevel;
    bool StartResultAudio(Report report)
    {
        if(bank==null||!bank.Has("event:triumph"))
            return EventSound(report.Win?"victory":"defeat",-8);

        // The report already distinguishes a first clear from a later improvement.
        // No new unlock state and no audio is replayed when opening saved loot.
        if(tour!="")GD.Print($"RESULT {frames} win={report.Win} first={report.First} stars={report.Stars} scenario={trip.Scenario}");
        bool celebration=report.Win&&report.First;
        bool fanfare=report.Win&&p.Music;
        if(p.Music&&(p.Sound||fanfare)&&music.Playing){
            float before=music.VolumeDb;
            resultMusicLevel=before;
            var duck=ui.CreateTween();
            // Leave the melody alone through the last chord, then bring back
            // the background score as the room sound dies away.
            duck.TweenProperty(music,"volume_db",before-(fanfare?19:6),.09);
            duck.TweenInterval(fanfare?2.44:report.Win?.69:1.55);
            duck.TweenProperty(music,"volume_db",before,fanfare?1.06:.81);
        }
        ResultCue(!report.Win?"defeat":celebration?"victory":"encore",-2);
        if(fanfare&&!quietOutput&&!suspended&&page=="results"){
            bank.Play("event:triumph",celebration?-1:-3,0);
            if(tour!="")GD.Print($"RESULT AUDIO {frames} triumph");
        }
        return true;
    }
    void ResultCue(string cue,float db)
    {
        if(page!="results"||suspended||!p.Sound)return;
        if(EventSound(cue,db)&&tour!="")GD.Print($"RESULT AUDIO {frames} {cue}");
    }
    void EndResultAudio()
    {
        // Reset also runs on skip. All delayed cues are bound to the old UI.
        bank?.Stop();
        if(resultMusicLevel is float before)music.VolumeDb=before;
        resultMusicLevel=null;
    }
}
