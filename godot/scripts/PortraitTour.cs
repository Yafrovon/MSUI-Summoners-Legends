using Godot;
using War;
namespace ScrollsAndSlots;

public partial class Valley
{
    public float FigureHeight(int id)=>bodies[id];
    public void PortraitLighting(){
        var key=GetChildren().OfType<DirectionalLight3D>().Single();
        key.LightEnergy=.94f;
        key.LightColor=new("fff0dc");
        AddChild(new DirectionalLight3D{RotationDegrees=new(-23,143,0),LightColor=new("9adcff"),LightEnergy=1.2f});
    }
}

public partial class WarGame
{
    const int PortraitSize=128,PortraitColumns=10;
    Image? headshots;
    void ModelTour(){
        const int w=132,h=104;
        int index=(frames-1)/4,tick=(frames-1)%4;
        if(index==Book.Families.Length*3){
            GD.Print("MODELS PASS ",index);CloseGame();return;
        }
        if(tick==0){
            journalKind=index%Book.Families.Length;
            journalForm=index/Book.Families.Length;
            schoolIndex=index%5;
            if(journalKind==0)headshots=Image.CreateEmpty(10*w,10*h,false,Image.Format.Rgb8);
            Journal();
        }
        if(tick!=3)return;
        using var view=GetViewport().GetTexture().GetImage();
        using var crop=view.GetRegion(new Rect2I(310,162,500,391));
        crop.Convert(Image.Format.Rgb8);
        crop.Resize(w,h,Image.Interpolation.Lanczos);
        headshots!.BlitRect(crop,new Rect2I(0,0,w,h),new Vector2I(journalKind%10*w,journalKind/10*h));
        if(journalKind==Book.Families.Length-1){
            string file=Path.Combine(Arg("evidence"),$"Models-{journalForm}.png");
            if(headshots.SavePng(file)!=Error.Ok)throw new IOException(file);
            headshots.Dispose();headshots=null;
        }
    }
    // Every family's awakened form in each of the five elements, twenty families a sheet, to review the element colours.
    void SkinTour(){
        const int w=132,h=104,perSheet=20;
        int index=(frames-1)/4,tick=(frames-1)%4;
        int from=int.TryParse(Arg("from"),out int first)?first:0,count=int.TryParse(Arg("count"),out int some)?some:Book.Families.Length;
        count=Math.Min(count,Book.Families.Length-from);
        if(index==count*5){
            GD.Print("SKINS PASS ",count," bakes=",ElementSkins.Bakes);CloseGame();return;
        }
        int slot=index/5,at=slot%perSheet;
        if(tick==0){
            journalKind=from+slot;journalForm=1;schoolIndex=index%5;
            if(at==0&&schoolIndex==0)headshots=Image.CreateEmpty(10*w,perSheet/2*h,false,Image.Format.Rgb8);
            Journal();
        }
        if(tick!=3)return;
        using var view=GetViewport().GetTexture().GetImage();
        using var crop=view.GetRegion(new Rect2I(310,162,500,391));
        crop.Convert(Image.Format.Rgb8);
        crop.Resize(w,h,Image.Interpolation.Lanczos);
        headshots!.BlitRect(crop,new Rect2I(0,0,w,h),new Vector2I((at%2*5+index%5)*w,at/2*h));
        if(index%5==4&&(at==perSheet-1||slot==count-1)){
            string file=Path.Combine(Arg("evidence"),$"Skins-{from+slot-at:000}.png");
            if(headshots.SavePng(file)!=Error.Ok)throw new IOException(file);
            headshots.Dispose();headshots=null;
        }
    }
    void PortraitTour(){
        int frame=(frames-1)%6,number=(frames-1)/6;
        int count=Book.Families.Length,kind=number%count,index=number/count;
        int schools=Enum.GetValues<School>().Length,school=index%schools;
        if(frame==0&&kind==0&&number>0){
            string path=Path.Combine(Arg("evidence"),PortraitSheet((School)((index-1)%schools),index<=schools)+".png");
            if(headshots!.SavePng(path)!=Error.Ok)throw new IOException(path);
            headshots.Dispose();headshots=null;
            if(index==schools*2){
                GD.Print($"PORTRAITS PASS {count} families, {number} elemental portraits");
                CloseGame();return;
            }
        }
        if(number==0&&frame==0){
            Reset("portraits");Scene(0,portrait:true);
            valley.PortraitLighting();
            valley.Camera.Environment=new Godot.Environment{
                BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new("253c53"),
                AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=new("c9e0ff"),AmbientLightEnergy=.38f};
            foreach(var child in valley.GetChildren().OfType<Node3D>())if(child is not (Camera3D or Light3D))child.Hide();
        }
        if(frame==0){
            if(kind==0)headshots=Image.CreateEmpty(PortraitColumns*PortraitSize,((count+9)/10)*PortraitSize,false,Image.Format.Rgb8);
            if(number!=0)valley.ClearActors(false);
            // Some alternate displays share a face. Show more of the recruit's silhouette.
            bool wide=index>=schools&&kind is 10 or 14 or 15 or 18 or 19;
            valley.AddUnit(1,Book.Families[kind].Models[index<schools?1:0],(School)school,Vector3.Zero,wide?1.93f:1.43f,2.6f);
            valley.Figures[1].GetChild<Node3D>(1).Hide();
            var camera=valley.Camera;
            var target=Vector3.Up*(kind==10?2.45f:1.55f);
            camera.Position=target+new Vector3(0,kind is 8 or 25 or 26 or 29 or 44 or 59?2f:.18f,6f);
            camera.LookAt(target);
            camera.SetOrthogonal(4.1f,.1f,80);
        }
        if(frame==5){
            using var view=GetViewport().GetTexture().GetImage();
            var bg=view.GetPixel(1,1);
            int top=720,left=1280,right=0,bottom=0;
            for(int y=0;y<720;y+=2)for(int x=240;x<1040;x+=2){
                var c=view.GetPixel(x,y);
                if(Math.Abs(c.R-bg.R)+Math.Abs(c.G-bg.G)+Math.Abs(c.B-bg.B)<.16f)continue;
                left=Math.Min(left,x);right=Math.Max(right,x);
                top=Math.Min(top,y);bottom=Math.Max(bottom,y);
            }
            if(bottom-top<15)throw new InvalidDataException($"Missing portrait {kind}");
            // The height of folded wings, antlers and shells can exceed the head.
            float crop=kind switch{
                8 or 25 or 26 or 29 or 34 or 38 or 44 or 49 or 55 or 56 or 59 or 63 or 74 or 75 or 85=>1.06f,
                6 or 7 or 16 or 27 or 46 or 57 or 77 or 80 or 89=>.86f,
                10 or 28 or 30 or 43 or 47 or 53 or 54 or 60 or 62 or 66 or 84=>.42f,
                _=>.55f};
            if(index>=schools&&kind is 10 or 14 or 15 or 18 or 19)crop=.86f;
            int side=Math.Min(720,(int)((bottom-top)*crop));
            int cx=kind is 34 or 77 or 84?640:(left+right)/2;
            if(kind is 16 or 27 or 38 or 44 or 46 or 57 or 63 or 74 or 75 or 85)top+=(bottom-top)/5;
            using var portrait=view.GetRegion(new Rect2I(cx-side/2,Math.Clamp(top-side/10,0,720-side),side,side));
            portrait.Convert(Image.Format.Rgb8);
            portrait.Resize(PortraitSize,PortraitSize,Image.Interpolation.Lanczos);
            headshots!.BlitRect(portrait,new Rect2I(0,0,PortraitSize,PortraitSize),
                new Vector2I(kind%PortraitColumns,kind/PortraitColumns)*PortraitSize);
        }
    }
}
