using Godot;
using Arpg.Client.Vfx;
using War;

namespace ScrollsAndSlots;

public partial class Valley
{
    // Restage the actors still in this room. Raid members from earlier squads
    // keep their XP lines even though they are no longer on this battlefield.
    public void CurtainCall(Fighter[] party,bool win,bool move)
    {
        Discharge();focus=0;
        foreach(var id in Figures.Keys)Mark(id,0);
        foreach(var effect in GetChildren().OfType<VfxNode>())effect.QueueFree();
        foreach(var stage in GetChildren().OfType<Sculpt>())stage.QueueFree();
        var living=party.Where(f=>f.Alive&&Figures.ContainsKey(f.Id)).Select(f=>f.Id).ToArray();
        var cast=win?living:Figures.Keys.Where(id=>id<0&&Figures[id].Visible).OrderByDescending(id=>bodies[id]).Take(3).ToArray();
        foreach(var (id,n) in Figures)n.Visible=cast.Contains(id);
        int count=cast.Length;
        for(int i=0;i<count;i++){
            int id=cast[i];
            var actor=Figures[id];
            float rank=i==0?0:(i%2==1?-1:1)*((i+1)/2);
            if(count%2==0)rank+=.5f;
            float x=rank*(count<=3?1.82f:1.25f);
            float back=Math.Abs(rank)*(count<=3?.45f:.83f);
            Vector3 end=new(x-back*.28f,0,-back);
            actor.GetChild<Node3D>(1).Visible=false;
            var body=actor.GetChild<Node3D>(0);
            body.Rotation=new(0,Heading(new Vector3(1.55f-x,0,7.5f)),0);
            actor.Scale=Vector3.One*Math.Min(count>=4?.86f:1,(win?1.76f:2.05f)/Math.Max(.1f,bodies[id]));
            actor.Position=end;
            if(win&&move){
                actor.Position-=Vector3.Back*.67f;
                Play(id,"Walk",1.1f);
                var entry=actor.CreateTween();
                entry.TweenProperty(actor,"position",end,.47+i*.045).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Sine);
                entry.TweenCallback(Callable.From(()=>Play(id,"Stand",1,.16f)));
            }else Play(id,"Stand");
        }
        Camera.Fov=38;
        look=new(2.40f,win?.38f:.75f,0);
        eye=new(2.40f,2.34f,8.47f);
        void Frame(float zoom){Camera.Position=eye+new Vector3(.32f,.86f,1.4f)*zoom;Camera.LookAt(look);}
        Frame(move?1:0);
        if(move)CreateTween().TweenMethod(Callable.From<float>(Frame),1f,0f,.86)
            .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        AddChild(new OmniLight3D{Position=new(-.6f,2.8f,1.8f),OmniRange=6,
            LightColor=new(win?"ffdeaa":"ff8870"),LightEnergy=win?1.05f:.62f});
    }
}

public partial class WarGame
{
    static readonly Color Amber=new("edb967"),Aqua=new("8ce4d6");
    void Wash(int x,int y,int w,int h,string top,string bottom,bool horizontal=false)
    {
        var ramp=new GradientTexture2D{Width=horizontal?256:2,Height=horizontal?2:256,
            FillFrom=Vector2.Zero,FillTo=horizontal?Vector2.Right:Vector2.Down,
            Gradient=new Gradient{Colors=[new(top),new(bottom)]}};
        Put(new TextureRect{Texture=ramp,MouseFilter=MouseFilterEnum.Ignore,
            ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize},x,y,w,h);
    }
    Control Drawing(float x,float y,Action<Control> paint)
    {
        var c=Put(new Control{MouseFilter=MouseFilterEnum.Ignore},x,y,1,1);
        c.Draw+=()=>paint(c);
        return c;
    }
    static void Diamond(Control c,Vector2 p,float w,float h,Color color)=>
        c.DrawColoredPolygon([p+Vector2.Up*h,p+Vector2.Right*w,p+Vector2.Down*h,p+Vector2.Left*w],color);
    void JewelLine(int x,int y,int span)
    {
        Drawing(x,y,c=>{
            foreach(int d in new[]{-1,1}){
                c.DrawLine(new(12*d,0),new(span*d,0),new("b78c51"),1,true);
                Diamond(c,new(17*d,0),3,3,Gold);
            }
            Diamond(c,Vector2.Zero,9,5,Amber);
            Diamond(c,Vector2.Zero,5,3,new("fff5c2"));
        });
    }
    void Inlay(int x,int y,int w,int h)
    {
        Box(x,y,w,h,"071421f9","bf9358",6);
        Wash(x+2,y+2,w-4,180,"274961aa","11253500");
        Drawing(x,y,c=>{
            c.DrawRect(new(6,6,w-12,h-12),new("b2895055"),false,1);
            foreach(int sx in new[]{-1,1})foreach(int sy in new[]{-1,1}){
                Vector2 p=new(sx==1?6:w-6,sy==1?6:h-6);
                c.DrawColoredPolygon([p,p+new Vector2(sx*44,0),p+new Vector2(8*sx,4*sy),
                    p+new Vector2(4*sx,8*sy),p+new Vector2(0,44*sy)],Amber);
                Diamond(c,p+new Vector2(10*sx,10*sy),2.5f,2.5f,Gold);
            }
        });
    }
    // Draw the facets individually so even the small equipment stars survive
    // scale changes and do not depend on the installed font's Unicode coverage.
    Control Medal(float x,float y,float radius,bool lit)
    {
        return Drawing(x,y,c=>{
            Vector2[] ring=Enumerable.Range(0,10).Select(i=>Vector2.Up.Rotated(Mathf.Pi*i/5)*(i%2==0?radius:radius*.48f)).ToArray();
            if(lit&&radius>15)
                for(int i=1;i<=7;i++)c.DrawCircle(Vector2.Zero,radius*(.75f+i*.15f),new("ffb5230a"));
            c.DrawColoredPolygon(ring.Select(v=>v*1.12f+Vector2.Down*1.5f).ToArray(),new("321906"));
            for(int i=0;i<10;i++){
                Color shade=lit?new(new[]{"fffac7","ffdf74","fff3ad","ed9624","da7013","ffb839","ee8b16","ffc849","ffe88b","ffb434"}[i]):
                    new(i%2==0?"25313c":"101923");
                c.DrawColoredPolygon([Vector2.Zero,ring[i],ring[(i+1)%10]],shade);
                c.DrawLine(ring[i],ring[(i+1)%10],lit?new("fff1a4"):new("937d5b"),radius>15?1.35f:.65f,true);
            }
        });
    }
    void StarRow(float x,float y,int n,float radius=9)
    {
        for(int i=0;i<n;i++)Medal(x+i*(radius*2+3),y,radius,true);
    }
    void Acclaim(Report r,bool animate)
    {
        Wash(0,0,1280,294,"030916f4","03091200");
        Wash(0,380,1280,340,"03091200","031120ff");
        Wash(547,0,733,720,"03091300","040b15d9",true);
        if(!r.Win)Fill(0,0,1280,720,new("32090a52"));
        int center=346;
        Color accent=r.Win?Gold:new("ff987a");
        string title=r.Win?"VICTORY":"DEFEAT";
        int first=ui.GetChildCount();
        Text(r.Name,27,13,638,37,25,Cream,true);
        Text(title,29,48,638,91,73,new("4a240a"),true);
        Text(title,27,44,638,91,73,accent,true);
        Drawing(center,90,c=>{
            foreach(int d in new[]{1,-1}){
                Vector2 Pt(float x,float y)=>new(x*d,y);
                int start=r.Win?175:151;
                for(int i=0;i<4;i++){
                    int left=start+i*3,top=-14+i*12,right=311-i*26;
                    c.DrawColoredPolygon([Pt(left,top),Pt(right,top-21+i*2),Pt(right-18,top-10+i),Pt(left+6,top+8)],
                        accent.Darkened(i*.115f));
                    c.DrawLine(Pt(left,top),Pt(right,top-21+i*2),Cream,1.4f,true);
                }
            }
        });
        if(animate)Arrive(first,0,.42f,14);
        if(r.Win&&trip.Scenario){
            for(int i=0;i<3;i++){
                int x=center+(i-1)*85,y=i==1?156:164,rad=i==1?32:27;
                Medal(x,y,rad,false);
                if(i>=r.Stars)continue;
                var star=Medal(x,y,rad,true);
                if(!animate)continue;
                star.Scale=Vector2.Zero;
                var t=star.CreateTween();
                int earned=i+1;
                t.TweenInterval(.25+i*.18);
                t.TweenCallback(Callable.From(()=>ResultCue($"star{earned}",-3)));
                t.TweenProperty(star,"scale",Vector2.One,.32).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            }
        }else JewelLine(center,143,207);
        if(r.Win){
            var glints=Drawing(0,0,c=>{
                for(int i=0;i<48;i++){
                    float x=24+(i*197)%643,y=205+i*53%336;
                    Diamond(c,new(x,y),i%3==0?2:1,2+i%3,new("ffda8799"));
                }
            });
            var drift=glints.CreateTween().SetLoops();
            drift.TweenProperty(glints,"position:y",-120,5).From(0);
            drift.Parallel().TweenProperty(glints,"modulate:a",.95,.9).From(0);
            drift.Parallel().TweenProperty(glints,"modulate:a",0,2).SetDelay(3);
        }
    }
    void Arrive(int start,double delay,double duration,float rise=9)
    {
        for(int i=start;i<ui.GetChildCount();i++){
            var node=ui.GetChild<Control>(i);
            node.Modulate=new(1,1,1,0);
            var t=node.CreateTween().SetParallel().SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
            t.TweenProperty(node,"modulate:a",1,duration).SetDelay(delay);
            t.TweenProperty(node,"position:y",node.Position.Y,duration).From(node.Position.Y+rise).SetDelay(delay);
        }
    }
}
