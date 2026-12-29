using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // Shared by the pointer test and the disposable desktop preview only.
    void MenuFixture()
    {
        p.Progress[0]=72;p.Gold=84000;p.Moon=4;p.ArcaneScrolls=12;p.Trainers=3;p.Essence=13;
        for(int i=0;i<5;i++)p.Shards[i]=7;
        for(int i=1;i<26;i++){
            var a=p.Recruit(i,(School)(i%5));
            a.Awakened=i%4==0;a.Level=Math.Min(i+1,a.Stars*10);
        }
        p.Unit(1).Level=20;p.Unit(1).Locked=true;
        for(int i=0;i<68;i++){
            var g=Glyph.Drop(new Trip(Mode.Dungeon,i%20,Tier:10),p.NextId++,(ulong)(36+i));
            p.Bag.Add(g);
            if(i<6){
                g.Slot=i+1;g.Main=Glyph.Allowed[i][0];g.Set=i<2?War.Set.Fortitude:War.Set.Wrath;
                g.Lines.RemoveAll(l=>l.Stat==g.Main);
                if(g.Innate?.Stat==g.Main)g.Innate=null;
                int free=100000;g.Enhance(i%2==0?12:9,ref free);p.Equip(g.Id,1);
            }
        }
        p.Bag[0].Favorite=true;p.Bag[1].Locked=true;
    }
    int menuStep,menuGold,menuFocus,menuPosition;
    void WheelCards(float x,float y,float amount=1){
        using var ev=new InputEventMouseButton{Position=new(x,y),ButtonIndex=amount>0?MouseButton.WheelDown:MouseButton.WheelUp,
            Factor=Math.Abs(amount),Pressed=true};
        GetViewport().PushInput(ev,true);
    }
    void DragCards(float x,float y,float end){
        using var press=new InputEventMouseButton{Position=new(x,y),ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true};
        GetViewport().PushInput(press,true);
        using var motion=new InputEventMouseMotion{Position=new(x,end),Relative=new(0,end-y),ButtonMask=MouseButtonMask.Left};
        GetViewport().PushInput(motion,true);
        using var release=new InputEventMouseButton{Position=new(x,end),ButtonIndex=MouseButton.Left};
        GetViewport().PushInput(release,true);
    }
    // Short capture route at 30 fps. Exercise wheel bursts across multiple frames.
    void BrowseTour(){
        switch(frames){
            case 10:Tap("home",232,661);break;
            case 38 or 43 or 48 or 53 or 58 or 63:
            case 88 or 93 or 98 or 103 or 108 or 113 or 118 or 123:WheelCards(615,326);break;
            case 146:
                if(collectionOffset!=cardScroll!.Limit)throw new InvalidDataException("Wheel burst lost rows");
                Tap("collection",474,535);menuFocus=focused;break;
            case 174:Tap("collection",168,653);break;
            case 201 or 206 or 211:WheelCards(95,391,-1);break;
            case 239:Back();break;
            case 270:
                if(page!="collection"||collectionOffset!=cardScroll!.Limit||menuFocus!=focused||Book.Families[focused].Stars!=5)
                    throw new InvalidDataException("Lost the last row after inspection");
                GD.Print("BROWSE PASS");CloseGame();break;
        }
    }
    string menuBefore="";
    void MenuTour()
    {
        if(Arg("browse")=="yes"){BrowseTour();return;}
        if(frames%12!=0)return;
        void Shot(string key)=>RewardCapture($"Menu-{key}");
        void Check(bool ok){if(!ok)throw new InvalidDataException($"Menu step {menuStep} on {page}");}
        switch(menuStep){
            case 0:Shot("camp");Tap("home",591,662);break;
            case 1:Shot("wheel");Tap("glyphs",226,216);break;
            case 2:Check(slotFilter==1&&glyph==p.Bag[0].Id);Shot("slot");Tap("glyphs",542,132);break;
            case 3:Shot("types");Tap("glyph-types",152,128);break;
            case 4:Check(typeFilter==0);Shot("fortitude");Tap("glyphs",746,189);break;
            case 5:Tap("glyphs",110,603);break;
            case 6:Check(p.Builds.ContainsKey(unit));Tap("glyphs",315,605);Back();break;
            case 7:Tap("glyphs",80,39);break;
            case 8:Tap("home",403,650);break;
            case 9:Check(elementFilter==-1&&MemberPool().Count()==p.Units.Count);Shot("owned");WheelCards(605,352);break;
            case 10:Check(collectionOffset>100);menuPosition=collectionOffset;
                Tap("collection",506,252);Tap("collection",105,655);break;
            case 11:Check(page=="roster");Shot("ally");Back();break;
            case 12:Check(collectionOffset==menuPosition);Tap("collection",651,39);break;
            case 13:Shot("catalog");Tap("collection",638,138);break;
            case 14:Check(elementFilter==1);Shot("water");Tap("collection",1112,252);break;
            case 15:Tap("collection",180,650);break;
            case 16:Check(schoolIndex==1);Shot("journal");Back();break;
            case 17:Check(elementFilter==1);Tap("collection",70,30);break;
            case 18:menuBefore=Profiles.Encode(p);Tap("home",679,43);break;
            case 19:Shot("hourly");Tap("shop",212,267);break;
            case 20:Shot("shop-glyph");Back();break;
            case 21:Check(menuBefore==Profiles.Encode(p));Tap("shop",342,123);break;
            case 22:Shot("weekly");Tap("shop",233,263);break;
            case 23:menuGold=p.Gold;Tap("offer",741,595);break;
            case 24:Check(p.Moon==5&&p.Gold==menuGold-8500);Tap("shop",227,295);break;
            case 25:Tap("offer",743,601);break;
            case 26:Check(p.Moon==5&&p.Gold==menuGold-8500);Back();break;
            case 27:Tap("shop",590,130);break;
            case 28:Shot("packs");Tap("shop",1004,283);break;
            case 29:Shot("pack");Tap("offer",711,588);break;
            case 30:Check(p.ArcaneScrolls==14&&p.Trainers==4&&p.Moon==6);Back();break;
            case 31:Summon();break;
            case 32:Shot("summon");Tap("summon",1146,87);break;
            case 33:Back();break;
            case 34:Check(page=="summon");Chronicle();break;
            case 35:Shot("chronicle");area=tier=0;Map();break;
            case 36:Shot("map");Modes();break;
            case 37:Shot("expeditions");Floors(3);break;
            case 38:Shot("floors");Choose(new Trip());break;
            case 39:Shot("party");Settings();break;
            case 40:Shot("settings");Buildings();break;
            case 41:Shot("buildings");Arena();break;
            case 42:Shot("arena");Atlas(false,0);break;
            case 43:Shot("atlas");Choose(new Trip(Mode.Raid,20));break;
            case 44:Shot("squads");OpenCollection(false);break;
            case 45:
                Check(Enum.GetValues<School>().All(s=>media.Texture(PortraitSheet(s))!=null));
                menuFocus=focused;Tap("collection",1192,136);break;
            case 46:Check(elementFilter==4&&focused==menuFocus);Shot("dark");DragCards(638,555,228);break;
            case 47:Check(collectionOffset>327&&focused==menuFocus);Shot("scroll");Tap("collection",501,647);break;
            case 48:Check(collectionFilter==1);Tap("collection",501,647);break;
            case 49:Check(collectionFilter==2);Shot("missing");Tap("collection",445,34);break;
            case 50:Check(ownedView&&collectionOffset==0);
                cardScroll!.Move(Array.IndexOf(memberKeys,1)/FamilyColumns*FamilyStride);break;
            case 51:
                int warrior=Array.IndexOf(memberKeys,1);
                Check(warrior>=0);
                if(focused!=1)Tap("collection",460+warrior%6*136,233+warrior/6*FamilyStride-collectionOffset);
                Check(focused==1);Tap("collection",255,647);break;
            case 52:Check(unit==1);Tap("glyphs",338,281);break;
            case 53:Check(slotFilter==2&&p.Item(glyph).Slot==2&&p.Item(glyph).Owner==unit);Tap("glyphs",1023,451);break;
            case 54:Check(!p.Worn(1).Any(g=>g.Slot==2));Tap("glyphs",1034,448);break;
            case 55:Check(p.Worn(1).Single(g=>g.Slot==2).Id==glyph);Shot("restored");Back();break;
            case 56:Check(page=="collection"&&ownedView&&focused==1);Tap("collection",289,641);break;
            case 57:Tap("glyphs",382,130);break;
            case 58:Check(unit!=1&&p.Item(glyph).Owner==1);Tap("glyphs",982,450);break;
            case 59:Check(cancelDialog!=null);Shot("move");Back();break;
            case 60:Check(p.Item(glyph).Owner==1);p=Profile.Start(173);unit=1;OpenGear(null);break;
            case 61:Shot("first");Tap("glyphs",338,281);break;
            case 62:Check(slotFilter==2&&glyph==0);Shot("empty");Tap("glyphs",1043,621);break;
            case 63:Check(page=="map"&&area==0);OpenGear(null);break;
            case 64:Tap("glyphs",1043,621);break;
            case 65:Check(page=="party"&&trip==new Trip());schoolIndex=1;OpenCollection(false);break;
            case 66:Tap("collection",711,650);break;
            case 67:Tap("member-filters",246,272);break;
            case 68:Shot("filters");Tap("member-filters",1012,648);break;
            case 69:Check(memberEffect==1&&memberKeys.Length>0&&memberKeys.All(k=>new Fighter{Kind=k,School=School.Water}.MatchSlot("Heal")>=0));Shot("healers");Tap("collection",251,566);break;
            case 70:Check(catalogAwake);Shot("awakened");Tap("collection",731,647);break;
            case 71:Tap("member-filters",808,113);break;
            case 72:Tap("member-filters",1008,647);break;
            case 73:Check(memberType==5&&memberKeys.Length>0);Tap("collection",474,131);break;
            case 74:Check(elementFilter==0&&memberKeys.Length>0&&MemberPool().All(a=>a.School==School.Fire));Shot("fire-healers");Tap("collection",158,413);break;
            case 75:Check(page=="match");Shot("match");Back();break;
            case 76:Check(page=="collection"&&memberEffect==1);OpenCollection(false);break;
            case >=77 and <=81:
                int school=menuStep-77;
                Tap("collection",492+165*school,136);
                var entries=MemberPool().ToArray();
                Check(elementFilter==school&&entries.Length==Book.Families.Length&&
                    entries.All(a=>(int)a.School==school)&&entries.DistinctBy(a=>a.Kind).Count()==entries.Length);
                break;
            case 82:menuFocus=focused;Tap("collection",169,649);break;
            case >=83 and <=87:
                int color=menuStep-83;
                Tap("journal",384+142*color,35);
                Check(journalKind==menuFocus&&schoolIndex==color);
                break;
            case 88:Back();break;
            case 89:Check(page=="collection"&&elementFilter==4&&focused==menuFocus);
                Check(Book.Families[memberKeys[0]].Stars==1);
                DragCards(1238,199,605);break;
            case 90:Check(collectionOffset==cardScroll!.Limit);Shot("last");
                Tap("collection",490,135);
                Check(elementFilter==0&&collectionOffset==cardScroll!.Limit&&menuFocus==focused);
                Tap("collection",470,534);menuFocus=focused;menuPosition=collectionOffset;
                Check(Book.Families[focused].Stars==5);Tap("collection",146,646);break;
            case 91:Check(page=="journal"&&journalKind==menuFocus&&journalScroll>0);
                Shot("journal-last");WheelCards(96,391,-2);break;
            case 92:Check(journalScroll<cardScroll!.Limit-100&&journalKind==menuFocus);Back();break;
            case 93:Check(collectionOffset==menuPosition&&focused==menuFocus);
                Tap("collection",1150,644);break;
            case 94:Check(collectionOffset==0);WheelCards(634,380);WheelCards(634,380);WheelCards(634,380);break;
            case 95:Check(collectionOffset>FamilyStride*2);break;
            case 96:Check(collectionOffset==FamilyStride*3);Tap("collection",260,571);break;
            case 97:Check(catalogAwake&&collectionOffset==FamilyStride*3);p=Profile.Start(173);MenuFixture();Choose(new Trip());break;
            case 98:DragCards(88,586,446);break;
            case 99:Check(teamOffset>140&&editTeam!.Length==3);Shot("party-scroll");
                GD.Print("MENUS PASS scroll, drag, scrub, restore, five single-element catalogs, family switching, owned copies, filters, glyphs and shops");CloseGame();break;
        }
        menuStep++;
    }
}
