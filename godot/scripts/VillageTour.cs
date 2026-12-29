using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    Vector2 dragAt;
    int originalSite;
    string beforeJournal="";
    void LibraryTour(){
        void SelectFamily(int kind){
            int index=Array.IndexOf(CollectionIndex.Families,kind);
            cardScroll!.Stop();
            cardScroll.Move(Math.Max(0,index/3-2)*JournalStride);
            Tap("journal",53+index%3*94,132+index/3*JournalStride-journalScroll);
            if(journalKind!=kind)throw new InvalidDataException("Journal scroll selection");
        }
        void Record(string key){
            using var image=GetViewport().GetTexture().GetImage();
            image.SavePng(Path.Combine(Arg("evidence"),key+".png"));
        }
        if(frames>48&&frames<=92){
            using var drag=new InputEventMouseMotion{Position=new(370+5*(frames-48),299),Relative=new(5,0),ButtonMask=MouseButtonMask.Left};
            GetViewport().PushInput(drag,true);
        }
        switch(frames){
            case 6:beforeJournal=Profiles.Encode(p);Tap("home",234,661);break;
            case 18:Tap("collection",178,647);break;
            case 28:SelectFamily(0);break;
            case 40:Record("Journal-Warrior");break;
            case 48:
                using(var press=new InputEventMouseButton{Position=new(370,299),ButtonIndex=MouseButton.Left,Pressed=true})
                    GetViewport().PushInput(press,true);
                break;
            case 93:
                using(var release=new InputEventMouseButton{Position=new(590,299),ButtonIndex=MouseButton.Left})
                    GetViewport().PushInput(release,true);
                if(facing<2.5f)throw new InvalidDataException("Journal turntable");
                Record("Journal-Rotation");break;
            case 106:SelectFamily(0);break;
            case 119:Tap("journal",1152,38);break;
            case 156:Record("Journal-Compare");break;
            case 198:Tap("journal",631,332);break;
            case 245:Record("Journal-Water");Tap("journal",930,270);break;
            case 276:
                if(performer.School!=School.Water||previewSlot!=1||performer.Skill(1)!="Shield Bash")throw new InvalidDataException("Water move");
                Record("Journal-Bash");break;
            case 305:Tap("workshop",1145,44);break;
            case 318:if(schoolIndex!=1||comparing)throw new InvalidDataException("Journal return");
                Tap("journal",698,616);break;
            case 354:if(journalForm!=2)throw new InvalidDataException("Raid look");
                Record("Journal-Raid");Tap("journal",398,619);break;
            case 394:Record("Journal-Recruit");Tap("journal",568,619);break;
            case 405:Tap("journal",668,44);break;
            case 420:SelectFamily(4);break;
            case 463:if(journalKind!=4||schoolIndex!=2)throw new InvalidDataException("Wind wolf");
                Record("Journal-Wolf");break;
            case 480:SelectFamily(11);break;
            case 520:Record("Journal-Bone");SelectFamily(10);break;
            case 563:Record("Journal-Harpy");break;
            case 674:SelectFamily(99);break;
            case 709:
                if(journalKind!=99)throw new InvalidDataException("Last family");
                Record("Last-family");Tap("journal",1089,368);break;
            case 742:
                if(performer.Kind!=99||previewSlot!=2)throw new InvalidDataException("Signature");
                Record("Last-signature");break;
            case 774:Tap("workshop",1145,44);break;
            case 790:
                if(page!="journal"||beforeJournal!=Profiles.Encode(p))throw new InvalidDataException("Read-only journal");
                p.Progress=[280,280,280];Choose(new Trip(Mode.Raid,26));break;
            case 796:Tap(page,1002,327);break;
            case 802:Record("Raid-collection");Tap("gallery",127,51);break;
            case 806:
                if(page=="gallery")throw new InvalidDataException("Squads");
                GD.Print("LIBRARY PASS");CloseGame();break;
        }
    }
    void VillageTour(){
        void Capture(string name){
            using var image=GetViewport().GetTexture().GetImage();
            if(image.SavePng(Path.Combine(Arg("evidence"),"Village-"+name+".png"))!=Error.Ok)throw new IOException(name);
        }
        void Pointer(bool down){
            using var press=new InputEventMouseButton{Position=dragAt,GlobalPosition=dragAt,ButtonIndex=MouseButton.Left,Pressed=down,ButtonMask=down?MouseButtonMask.Left:0};
            GetViewport().PushInput(press,true);
        }
        void Finger(int id,float x,bool down){
            using var touch=new InputEventScreenTouch{Position=new(x,394),Index=id,Pressed=down};
            GetViewport().PushInput(touch,true);
        }
        void ChooseLabel(Button button){
            var point=button.Position+button.Size*.5f;
            if(!button.Visible)throw new InvalidOperationException("Hidden site");
            Tap("home",point.X,point.Y);
        }
        if(frames==1){
            p.Progress=[280,280,280];
            while(p.Units.Count<40)p.Recruit(p.Units.Count%Book.Families.Length,(School)(p.Units.Count%5));
            for(int i=0;i<40;i+=3)p.Units[i].Awakened=true;
            p.Buildings=[2,3,1,2,1];Home();
            GD.Print($"WALK SPACE {valley.OpenCells}");
        }
        if(tour=="homes"){
            int t=frames-1,n=t/42;
            if(n==Book.Camps.Length){GD.Print("HOMES PASS");GetTree().Quit();return;}
            if(t%42==0){p.Camp=n;move=-1;Home();GD.Print($"MAP {n} {valley.OpenCells}");}
            if(t%42==7){Capture($"home-{n:D2}");valley.CheckPan();valley.RestoreView(Valley.Overview);}
            if(t%42==14){Capture($"map-{n:D2}");move=0;Home();}
            if(t%42==20){
                Capture($"sites-{n:D2}");
                var labels=homeLabels.Select(b=>b.button).Concat(emptySites.Select(b=>b.button)).ToList();
                if(labels.Count!=Profile.SiteCount||labels.Any(b=>!b.Visible))throw new InvalidDataException("Hidden plot");
                for(int i=0;i<labels.Count;i++){
                    var rect=labels[i].GetRect();
                    if(rect.Position.Y<89||rect.End.Y>547||labels.Take(i).Any(b=>rect.Intersects(b.GetRect())))
                        throw new InvalidDataException($"Overlapping site {i} in {n}");
                }
                ChooseLabel(emptySites[n].button);
            }
            if(t%42==28){
                if(move!=5||p.Layout()[0].Position!=n+5)throw new InvalidDataException($"Move in {n}");
                valley.CheckVillage();Tap("home",643,655);
            }
            if(t%42==36){
                if(p.Layout()[0].Position!=0)throw new InvalidDataException($"Undo in {n}");
                valley.CheckVillage();
            }
            return;
        }
        if(page=="home"&&frames%10==0)valley.CheckVillage();
        if(frames is >=46 and <=104){
            var delta=new Vector2(-5f,2.35f);
            dragAt+=delta;
            using var m=new InputEventMouseMotion{Position=dragAt,GlobalPosition=dragAt,Relative=delta,ButtonMask=MouseButtonMask.Left};
            GetViewport().PushInput(m,true);
        }
        if(frames is >=141 and <=174){
            using var drag=new InputEventScreenDrag{Position=new(723+4*(frames-140),394),Index=1,Relative=new(4,0)};
            GetViewport().PushInput(drag,true);
        }
        switch(frames){
            case 32:Capture("square");break;
            case 45:dragAt=new(814,381);Pointer(true);break;
            case 105:Pointer(false);break;
            case 122:
                if(valley.CurrentView.X<6||valley.CurrentView.Z>-3)throw new InvalidDataException("Pan failed");
                Capture("east");break;
            case 140:Finger(0,516,true);Finger(1,723,true);break;
            case 175:Finger(1,859,false);Finger(0,516,false);break;
            case 192:
                if(valley.CurrentView.Zoom>.71f)throw new InvalidDataException("Pinch failed");
                Capture("close");break;
            case 211:Tap("home",721,558);break;
            case 248:Tap("home",835,559);break;
            case 278:
                if(valley.CurrentView.Zoom<2.6f)throw new InvalidDataException("Overview failed");
                Capture("overview");break;
            case 303:Tap("home",90,653);break;
            case 323:Tap("settings",198,608);break;
            case 341:ChooseLabel(homeLabels[0].button);break;
            case 361:
                if(move!=0||emptySites.Count!=13)throw new InvalidDataException("Plot count");
                Capture("plots");
                originalSite=p.Layout()[0].Position;
                break;
            case 388:ChooseLabel(emptySites[7].button);break;
            case 412:
                if(p.Layout()[0].Position==originalSite)throw new InvalidDataException("Move failed");
                Capture("relocated");break;
            case 435:Tap("home",643,655);break;
            case 451:
                if(p.Layout()[0].Position!=originalSite)throw new InvalidDataException("Undo failed");
                Tap("home",1140,654);break;
            case 477:Tap("home",838,556);break;
            case 510:
                if(page!="home"||valley.CurrentView.Zoom>=1.81f)throw new InvalidDataException("Return failed");
                GD.Print("VILLAGE PASS");GetTree().Quit();break;
        }
    }
}
