using Godot;
namespace ScrollsAndSlots;

public partial class WarGame
{
    const float BreakAt=151.98f, DawnAt=209.53f;
    readonly record struct Plate(string Name,float Start,float Paint,Vector3 From,Vector3 To,int Panel=-1);
    static readonly Plate[] PassPlates=[
        new("harbor",0,1.66f,new(.583f,.367f,.725f),new(.503f,.433f,.986f)),
        new("meeting",7.49f,1.12f,new(.498f,.426f,.97f),new(.671f,.307f,.64f)),
        new("point",11.54f,.79f,new(.401f,.447f,.785f),new(.498f,.42f,.977f)),
        new("skiff",15.48f,1.17f,new(.579f,.451f,.822f),new(.467f,.499f,.903f)),
        new("rescued",24.98f,1.37f,new(.497f,.464f,.975f),new(.46f,.429f,.789f)),
        new("invite",30.26f,1.12f,new(.52f,.46f,.94f),new(.613f,.428f,.769f)),
        new("threshold",40.75f,1.35f,new(.45f,.54f,.70f),new(.50f,.48f,.965f),0),
        new("threshold",52.34f,1.31f,new(.51f,.505f,.958f),new(.54f,.414f,.77f),1),
        new("lesson",59.12f,1.28f,new(.458f,.397f,.767f),new(.51f,.519f,.962f)),
        new("threshold",68.18f,1.11f,new(.37f,.58f,.70f),new(.5f,.48f,.964f),2),
        new("threshold",73.48f,.98f,new(.50f,.48f,.96f),new(.589f,.415f,.74f),3),
        new("waitpath",78.45f,1.6f,new(.505f,.479f,.984f),new(.624f,.394f,.719f)),
        new("friends",87.21f,1.3f,new(.416f,.375f,.755f),new(.5f,.437f,.994f)),
        new("refugees",95.77f,1.47f,new(.603f,.435f,.765f),new(.432f,.408f,.861f)),
        new("plague",102.89f,1.56f,new(.677f,.478f,.62f),new(.501f,.443f,.989f)),
        new("ruin",113.93f,1.05f,new(.501f,.478f,.977f),new(.53f,.54f,.839f)),
        new("flight",116.71f,1.27f,new(.69f,.42f,.606f),new(.5f,.495f,.982f)),
        new("legion",123.39f,.91f,new(.498f,.462f,.982f),new(.702f,.46f,.582f)),
        new("pass",129.16f,1.32f,new(.61f,.395f,.76f),new(.485f,.51f,.966f)),
        new("watcher",135.89f,.83f,new(.32f,.535f,.60f),new(.50f,.48f,.96f),1),
        new("stand",145.35f,.5f,new(.51f,.47f,.973f),new(.628f,.34f,.68f)),
        new("slide",BreakAt,.48f,new(.451f,.42f,.609f),new(.512f,.49f,.911f)),
        new("watcher",156.43f,.83f,new(.50f,.48f,.958f),new(.53f,.49f,.835f),0),
        new("watcher",158.64f,.65f,new(.38f,.46f,.71f),new(.502f,.48f,.96f),2),
        new("watcher",163.87f,.56f,new(.5f,.51f,.968f),new(.357f,.42f,.659f),3),
        new("price",168.51f,.54f,new(.53f,.36f,.634f),new(.5f,.51f,.96f),0),
        new("price",175.65f,.8f,new(.51f,.44f,.76f),new(.50f,.495f,.977f),1),
        new("price",189.15f,.29f,new(.5f,.497f,.96f),new(.505f,.35f,.675f),2),
        new("silence",196.52f,.39f,new(.5f,.5f,.956f),new(.536f,.436f,.84f),0),
        new("silence",200.15f,.26f,new(.536f,.436f,.84f),new(.527f,.43f,.738f),1),
        new("price",203.36f,.45f,new(.5f,.5f,.962f),new(.44f,.48f,.694f),3),
        new("silence",209.53f,1.65f,new(.5f,.5f,.971f),new(.427f,.478f,.742f),2),
        new("silence",222.87f,1.53f,new(.5f,.51f,.963f),new(.47f,.41f,.753f),3),
        new("solitude",233.58f,1.79f,new(.5f,.46f,.90f),new(.613f,.414f,.76f))
    ];

    // Decode just ahead of the camera. Only the next image is prepared off
    // thread. Textures, shader bindings and their release stay on the main thread.
    sealed class PaperImage(string path):IDisposable
    {
        Task<Image>? loading;
        ImageTexture? texture;
        public void Warm(){
            if(loading==null&&texture==null)
                loading=Task.Run(()=>{
                    var image=Image.LoadFromFile(path);
                    image.GenerateMipmaps();
                    return image;
                });
        }
        public ImageTexture Texture(){
            if(texture!=null)return texture;
            Warm();
            using var image=loading!.GetAwaiter().GetResult();
            loading=null;
            texture=ImageTexture.CreateFromImage(image);
            return texture;
        }
        public void Dispose(){
            if(loading!=null)loading.GetAwaiter().GetResult().Dispose();
            loading=null;
            texture?.Dispose();texture=null;
        }
    }
    static Vector4 MatFrame(Vector3 shot,Texture2D texture)
        =>new(shot.X,shot.Y,shot.Z,shot.Z*texture.GetWidth()/texture.GetHeight()*9/16);
    Action<float> PaintedPass(){
        Fill(0,0,1280,720,new("0c1219"));
        string PathFor(string name)=>media.FileName("muster-"+name+".png");
        if(PassPlates.Any(shot=>!File.Exists(PathFor(shot.Name)))){
            Wash(0,0,1280,720,"172536","421d17");
            if(media.Texture("kalimdor") is {} map)
                Put(new TextureRect{Texture=map,Modulate=new(1,1,1,.19f),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize},0,-200,1280,1100);
            Text("The Open Hand",0,263,1280,100,55,Gold,true);
            JewelLine(640,382,190);
            var motes=Drawing(0,0,c=>MusterWind(c,storyTime));
            return _=>motes.QueueRedraw();
        }
        var shader=GD.Load<Shader>("res://shaders/muster.gdshader");
        var art=new List<(ColorRect plane,ShaderMaterial material,PaperImage paper)>();
        foreach(var shot in PassPlates){
            var bg=new PaperImage(PathFor(shot.Name));
            var mat=new ShaderMaterial{Shader=shader};
            mat.SetShaderParameter("reverse",art.Count%2==1);
            mat.SetShaderParameter("sparrow",shot.Name=="lesson");
            mat.SetShaderParameter("water",shot.Name is "flight" or "skiff");
            mat.SetShaderParameter("rockslide",shot.Name=="slide");
            mat.SetShaderParameter("warmMist",shot.Start>=DawnAt);
            mat.SetShaderParameter("leftMist",shot.Name is "reply" or "watch");
            mat.SetShaderParameter("haze",shot.Name switch{
                "ashes"=>.49f,"road" or "father" or "reunion" or "wolfpact"=>.06f,
                _ when shot.Start<96=>.06f,_=>.25f});

            float burn=shot.Name switch{
                "harbor" or "meeting" or "friends" or "dawn" or "father" or "ashes"=>0,
                "stand" or "legion" or "breach"=>1.45f,"lesson" or "refugees" or "reply"=>.42f,_ when shot.Start<96||shot.Start>206=>0,_=>.89f};
            mat.SetShaderParameter("burn",burn);
            var plane=Put(new ColorRect{Material=mat,MouseFilter=MouseFilterEnum.Ignore,Visible=false},0,0,1280,720);
            art.Add((plane,mat,bg));
        }
        void Drop(int i){
            var (plane,mat,background)=art[i];
            plane.Visible=false;
            mat.SetShaderParameter("landscape",default);
            mat.SetShaderParameter("cutout",default);
            background.Dispose();
        }
        ui.TreeExiting+=()=>{for(int i=0;i<art.Count;i++)Drop(i);};
        var wind=Drawing(0,0,c=>MusterWind(c,storyTime));
        var title=Text("The Open Hand",50,321,620,90,58,new Color("fff3cd"),true);
        title.AddThemeColorOverride("font_shadow_color",new Color("31190ce8"));
        return t=>{
            for(int i=0;i<art.Count;i++){
                var (plane,mat,background)=art[i];
                var shot=PassPlates[i];
                float stop=i+1==art.Count?MemoryEnd:PassPlates[i+1].Start+PassPlates[i+1].Paint;
                if(t>=stop){if(plane.Visible)Drop(i);continue;}
                if(t<shot.Start-2)break;
                if(t<shot.Start){background.Warm();continue;}
                var texture=background.Texture();
                if(!plane.Visible){
                    mat.SetShaderParameter("landscape",texture);
                    mat.SetShaderParameter("cutout",texture);
                    plane.Visible=true;
                }
                float s=t-shot.Start,u=Mathf.SmoothStep(0,1,s/(stop-shot.Start));
                if(!p.Cinema)u=.5f;
                var frame=shot.From.Lerp(shot.To,u);
                if(shot.Panel>=0)frame=(frame+new Vector3(shot.Panel%2,shot.Panel/2,0))*.5f;
                if(shot.Name=="slide"&&p.Shake&&p.Cinema){
                    float shock=.008f*(MathF.Exp(-1.6f*s)+.67f*MathF.Exp(-2.3f*Mathf.Abs(s-2.28f)));
                    frame+=new Vector3(Mathf.Sin(53*s),1.7f*Mathf.Cos(41*s),0)*shock;
                }
                mat.SetShaderParameter("seconds",t);
                mat.SetShaderParameter("age",s);
                mat.SetShaderParameter("sweep",Math.Min(1,s/shot.Paint));
                mat.SetShaderParameter("window",MatFrame(frame,texture));
            }
            wind.QueueRedraw();
            float alpha=Mathf.SmoothStep(247.7f,248.6f,t);
            title.Modulate=new(1,1,1,alpha);
        };
    }
    void MusterWind(Control c,float t){
        float dawn=Mathf.SmoothStep(205,211,t);
        float war=Mathf.SmoothStep(102,104.5f,t)*(1-Mathf.SmoothStep(232,234,t));
        float Window(float a,float b)=>Mathf.SmoothStep(a,a+1.2f,t)*(1-Mathf.SmoothStep(b-1.2f,b,t));
        if(t>13&&t<25.78f)RescueFlight(c,t);
        if(t>BreakAt&&t<BreakAt+5.4f)Rockfall(c,t-BreakAt);
        if(t<96||t>=234)Summer(c,t);
        float inferno=Window(144.5f,151.85f);
        // Small flecks of light fly off the hawk. At the height of the rite
        // the motion reverses and life converges on Voss from all directions.
        if(t>69&&t<74||t>159&&t<164.5f){
            float s=t>159?t-159:t-69;
            for(int i=1;i<118;i++){
                float u=Mathf.PosMod(s*.52f+i*.372f,1);
                var at=new Vector2(544+u*684+64*Mathf.Sin(i),371-u*246+Mathf.Sin(i*11+u*4)*92);
                float l=Mathf.Sin(u*Mathf.Pi)*Window(t>159?159:69,t>159?164.5f:74);
                c.DrawLine(at,at+new Vector2(5+l*9,-5),new Color(.64f,.88f,1,l*.74f),1.7f,true);
            }
        }
        if(t>176&&t<189.55f){
            var center=new Vector2(640,301);
            float a=Window(176,189.52f);
            for(int i=0;i<170;i++){
                float phase=Mathf.PosMod(t*(.36f+i%7*.03f)+i*.17f,1);
                Vector2 Trail(float u)=>center+Vector2.Right.Rotated(i*2.4f+u*1.47f+t*.19f)*new Vector2(815,508)*(1-u*u);
                for(int j=0;j<5;j++){
                    float u=phase-j*.015f;
                    if(u<.025f)break;
                    var p=Trail(u);
                    c.DrawLine(p,Trail(u-.015f),new Color(1,.16f+.21f*u,.035f,a*(5-j)*.12f),2.2f-j*.35f,true);
                }
            }
        }
        if(t>206.82f&&t<212){
            float f=Mathf.SmoothStep(206.83f,207.17f,t);
            c.DrawRect(new(0,0,1280,720),new Color(1,.93f,.75f,MathF.Exp(-Mathf.Abs(t-206.83f)*13)));
            c.DrawRect(new(0,0,1280,720),new Color(.01f,.015f,.022f,f*(1-Mathf.SmoothStep(209.66f,211.94f,t))));
        }
        // A flock lifts from the far crest. The volley crosses the pass in
        // successive ranks and vanishes before the cut to the empty morning.
        for(int i=0;i<13&&t>129.9f&&t<134.8f;i++){
            float q=t-129.9f,wing=Mathf.Sin(i+q*9)*4;
            var p=new Vector2(960-q*(88+i*1.9f)+28*Mathf.Sin(i*17),262-31*q+i*5+19*Mathf.Sin(i));
            var col=new Color(.033f,.046f,.071f,.83f*Mathf.SmoothStep(0,1,q)*(1-Mathf.SmoothStep(4,4.9f,q)));
            c.DrawLine(p,p+new Vector2(-6,wing),col,1.6f,true);
            c.DrawLine(p,p+new Vector2(5,wing+1),col,1.5f,true);
        }
        if(inferno>0)for(int i=0;i<36;i++){
            float v=(t-145.7f-(i%12)*.06f-i/12*1.14f)/1.07f;
            if(v<0||v>1)continue;
            float lift=310+Mathf.Sin(i*1.87f)*116;
            var tip=new Vector2(v*1480-45,414+Mathf.Sin(47*i)*70-lift*v*(1-v)*4);
            var tail=tip-new Vector2(1,4*lift*(2*v-1)/1480)*(42+i%5*12);
            c.DrawLine(tail,tip,new Color("3e211b"),2,true);
            c.DrawLine(tail.Lerp(tip,.38f),tip,new Color("ffb24d"),2,true);
            c.DrawCircle(tip,3,new Color("fff7bf"));
        }
        if(war<=0)return;
        float time=t-2.65f*Mathf.Max(0,t-DawnAt)/4;
        for(int i=0;i<195;i++){
            float z=.38f+1.65f*Mathf.Pow(Mathf.Abs(Mathf.Sin(i*71.4f)),6);
            float flight=time*z;
            float x=Mathf.PosMod(1567*i+67*flight+Mathf.Sin(flight*1.6f+i)*36,1400)-60;
            float y=Mathf.PosMod(347*i-flight*(56+19*Mathf.Cos(i))+Mathf.Sin(i+flight*2)*15,826)-50;
            float intensity=(.6f+.36f*Mathf.Sin(t*3+i))*war;
            float radius=z*(1.05f+.48f*Mathf.Sin(t*4+i)+inferno*.8f);
            Vector2 at=new(x,y);
            float glow=i%4!=0?1-dawn:0;
            Color tint=new Color(.15f,.096f,.07f,intensity*.71f).Lerp(new(1,.45f+.3f*Mathf.Sin(i),.1f,intensity),glow);
            if(glow>0&&z>1)c.DrawCircle(at,4*radius,new Color(1,.22f,.04f,intensity*.117f*glow));
            var end=at+Vector2.Right.Rotated(-.9f+Mathf.Sin(t+i))*(radius*2.7f);
            c.DrawLine(at,end,tint,radius,true);
        }
    }
}
