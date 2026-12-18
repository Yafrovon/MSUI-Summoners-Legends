using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    void Frontier(){
        paused=true;
        if(frames==1){
            p.Progress=[280,280,280];
            while(p.Units.Count<40)p.Recruit(p.Units.Count%Book.Families.Length,(School)(p.Units.Count%5));
            for(int i=1;i<40;i+=2)p.Units[i].Awakened=true;
            p.Buildings=[1,2,3,1,2];
        }
        void Record(string key){
            checks+=valley.CheckSightLines();
            string folder=Path.Combine(Arg("evidence"),"frontier");
            Directory.CreateDirectory(folder);
            using var image=GetViewport().GetTexture().GetImage();
            image.Resize(640,360);
            if(image.SavePng(Path.Combine(folder,key+".png"))!=Error.Ok)throw new IOException(key);
            GD.Print($"Scene {key}");
        }
        int t=frames-1;
        if(t<Book.Camps.Length*120){
            int n=t/120;
            if(t%120==0){p.Camp=n;Home();GD.Print($"MAP {Book.Camps[n]} {valley.OpenCells} connected spaces");}
            if(t%120==95){Record($"camp-{n:D2}");valley.RestoreView(Valley.Overview);}
            var places=valley.Places.Values.ToArray();
            if(places.Length!=40)throw new InvalidDataException("Missing residents");
            for(int i=1;i<40;i++)for(int j=0;j<i;j++)
                if(places[i].DistanceTo(places[j])<1.15f)throw new InvalidDataException("Collision");
            if(t%120==119){
                if(valley.Walks==0)throw new InvalidDataException("Stationary camp");
                Record($"map-{n:D2}");valley.ViewHome(0,0,reset:true);
            }
            return;
        }
        t-=Book.Camps.Length*120;
        if(t<48){
            switch(t){
                case 0:
                    Tap("home",661,552);
                    break;
                case 4:
                    var pos=valley.Figures.OrderBy(r=>r.Value.Position.Length()).First().Value.Position;
                    var pt=valley.Camera.UnprojectPosition(pos+Vector3.Up*.63f);
                    Tap("home",pt.X,pt.Y);
                    break;
                case 8:Tap("roster",483,49);break;
                case 12:
                    if(!p.Residents[p.Camp].Contains(unit))throw new InvalidDataException("Missing pin");
                    p.CampMinute=900;
                    Tap("roster",97,44);break;
                case 16:Tap("home",1088,554);break;
                case 20:Tap("buildings",1111,144);break;
                case 25:Tap("buildings",782,458);break;
                case 30:
                    if(p.Buildings[0]!=2||p.BankedGold!=1100)throw new InvalidDataException("Upgrade");
                    Tap("buildings",1099,605);break;
                case 35:
                    if(p.BankedGold!=0||p.BankedExperience!=0)throw new InvalidDataException("Missing payout");
                    Home();break;
                case 39:Tap("home",89,646);break;
                case 43:Tap("settings",121,147);break;
                case 47:if(p.Camp!=0||page!="home")throw new InvalidDataException("Switch camp");break;
            }
            return;
        }
        t-=48;
        if(t%7==0){
            if(audited>=Book.Instances.Length+Book.Regions.Length){
                GD.Print($"FRONTIER PASS {formations} waves, {checks} checks");
                CloseGame();return;
            }
            if(fight==null){
                trip=audited<Book.Instances.Length?new Trip(Book.Instances[audited].Mode,audited):new Trip(Mode.Campaign,audited-Book.Instances.Length,1,0);
                fight=p.Begin(trip,p.Party(trip));
            }else{
                foreach(var f in fight.Fighters.Where(x=>x.Enemy))f.Hp=0;
                fight.NextWave();
            }
            ShowWave();
        }
        if(t%7==6){
            Record($"route-{audited:D2}-{fight!.Wave}");
            formations++;
            if(fight.Wave==trip.Waves){audited++;fight=null;}
        }
    }
}
