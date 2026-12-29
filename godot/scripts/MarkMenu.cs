using Godot;
using War;
namespace ScrollsAndSlots;

// Options for the light on the ground under each unit. The field on the left is the real one, seen from where a fight
// is seen, so every change shows at once at its true size.
public partial class WarGame
{
    static readonly (int Id,int Kind,School School)[] MarkCast=
        [(1,0,School.Fire),(2,6,School.Water),(3,4,School.Wind),(-1,3,School.Light),(-2,3,School.Dark)];
    static readonly string[] MarkParts=["Waiting units","Whose turn it is","Targets"];
    static ImageTexture? knob;
    int markTurn=3;
    bool markDirty;

    void Marks()
    {
        bool reuse=page=="markers"&&valley!=null;
        Reset("markers",reuse);
        if(!reuse){
            Scene();
            foreach(var (id,kind,school) in MarkCast){
                bool enemy=id<0;
                // The foes stand nearer than in a fight, in front of the fence.
                var spot=enemy?new Vector3(id==-1?-1.15f:2.15f,0,id==-1?-4.1f:-2.9f):Formation(false,3,id-1,false,false);
                valley!.AddUnit(id,Book.Families[kind].Models[0],school,spot,(enemy?.16f:3.0f)+.87f,enemy?2.1f:1.86f);
            }
        }
        // The unit in turn is choosing among the units across from it.
        foreach(var (id,_,_) in MarkCast)
            FootMark.Of(valley!.Figures[id]).Show(id==markTurn,Math.Sign(id)!=Math.Sign(markTurn)?1:0);
        foreach(var (id,_,_) in MarkCast){
            var feet=valley!.Camera.UnprojectPosition(valley.Places[id]);
            var head=valley.Camera.UnprojectPosition(valley.Places[id]+Vector3.Up*valley.HeadHeight[id]);
            var tap=Put(new Button{Flat=true,FocusMode=FocusModeEnum.None,MouseDefaultCursorShape=CursorShape.PointingHand},
                feet.X-60,head.Y-6,120,feet.Y-head.Y+46);
            foreach(string state in new[]{"hover","pressed","normal"})tap.AddThemeStyleboxOverride(state,new StyleBoxEmpty());
            tap.Pressed+=()=>{markTurn=id;Marks();};
        }
        MenuBar();
        Button("‹  Back",22,14,132,50,LeaveMarks);
        Text("Ground markers",178,12,580,55,32,Gold);
        Box(24,640,500,50,"081322e8");
        Text("Tap a unit to give it the turn",38,640,472,50,20,Cream);

        Box(860,98,396,602);
        Text("STYLE",884,108,348,28,16,Dim);
        for(int i=0;i<FootMark.Styles.Length;i++){
            int k=i;
            Button(FootMark.Styles[i],882,138+i*59,352,53,()=>{p.MarkStyle=k;Save();ShowMarks();Marks();},p.MarkStyle==i);
        }
        Text("STRENGTH OF "+FootMark.Styles[p.MarkStyle].ToUpperInvariant(),884,322,348,28,16,Dim);
        for(int i=0;i<MarkParts.Length;i++){
            int part=i;float y=352+i*84;
            Text(MarkParts[i],884,y,240,32,20,Cream);
            var percent=Text(p.MarkStrength(i)+"%",1134,y,98,32,20,Gold);
            percent.HorizontalAlignment=HorizontalAlignment.Right;
            var slider=Slider(p.MarkStrength(i),884,y+31,348,46,value=>{
                p.SetMarkStrength(part,value);percent.Text=value+"%";markDirty=true;ShowMarks();
            });
            slider.DragEnded+=_=>SaveMarks();
        }
        Button("Restore this style",882,618,352,58,()=>{p.RestoreMarks();Save();ShowMarks();Marks();});
    }
    void ShowMarks()
    {
        FootMark.Use(p);
        if(valley!=null)foreach(var figure in valley.Figures.Values)FootMark.Of(figure).Refresh();
    }
    // A drag changes the picture on every step and the save once, when it ends.
    void SaveMarks(){if(markDirty){markDirty=false;Save();}}
    void LeaveMarks(){SaveMarks();Settings();}

    // A slider made for a thumb: the whole strip takes the touch and the knob is 38 wide.
    HSlider Slider(int value,float x,float y,float w,float h,Action<int> changed)
    {
        if(knob==null){
            const int size=38;
            var disc=Image.CreateEmpty(size,size,false,Image.Format.Rgba8);
            for(int v=0;v<size;v++)for(int u=0;u<size;u++){
                float r=new Vector2(u-size/2f+.5f,v-size/2f+.5f).Length();
                var tone=r<6?new Color("fff2c4"):r<13?new Color("ffd17b"):new Color("6e3517");
                if(r>=15)tone=new Color("e8bd70");
                tone.A=Math.Clamp(size/2f-.5f-r,0,1);
                disc.SetPixel(u,v,tone);
            }
            knob=ImageTexture.CreateFromImage(disc);
        }
        var slider=new HSlider{MinValue=0,MaxValue=Profile.MarkLimit,Step=5,Value=value,FocusMode=FocusModeEnum.None,Scrollable=false};
        StyleBoxFlat Track(string fill,string edge){
            var box=Style(new(fill),new(edge),1,6);box.ShadowSize=0;
            box.ContentMarginTop=box.ContentMarginBottom=6;return box;
        }
        slider.AddThemeStyleboxOverride("slider",Track("0a1522","6b5a3d"));
        slider.AddThemeStyleboxOverride("grabber_area",Track("9c5a24","ffd17b"));
        slider.AddThemeStyleboxOverride("grabber_area_highlight",Track("b56a2b","ffe2a0"));
        foreach(string part in new[]{"grabber","grabber_highlight","grabber_disabled"})slider.AddThemeIconOverride(part,knob);
        Put(slider,x,y,w,h);
        slider.ValueChanged+=v=>changed((int)Math.Round(v));
        return slider;
    }
}
