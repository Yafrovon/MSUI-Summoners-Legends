using Godot;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // A memory shares the current dialogue clock, captions, Next and Skip.
    // A missing private painting simply leaves the live camera in charge.
    Action<float>? RoadMemory(string motif,bool ending,float[] m,float release,float end){
        Plate[] shots=(motif,ending) switch{
            ("Bait",true)=>[
                new("price",m[1],.78f,new(.48f,.48f,.94f),new(.51f,.53f,.76f),0),
                new("price",m[2],.72f,new(.49f,.51f,.68f),new(.5f,.5f,.97f),1)],
            ("Sleep",true)=>[
                new("watcher",m[0],.84f,new(.49f,.48f,.94f),new(.4f,.48f,.75f),3),
                new("price",m[0]+(m[1]-m[0])*.44f,.69f,new(.5f,.5f,.94f),new(.5f,.57f,.76f),0),
                new("silence",m[2],.51f,new(.5f,.5f,.97f),new(.46f,.48f,.87f),0),
                new("silence",m[2]+(m[3]-m[2])*.49f,.36f,new(.48f,.48f,.94f),new(.4f,.55f,.77f),1)],
            ("Door",false)=>[
                new("threshold",.12f,1,new(.47f,.56f,.71f),new(.5f,.5f,.97f),0),
                new("threshold",m[0]+.4f,.73f,new(.51f,.51f,.96f),new(.51f,.42f,.79f),1)],
            ("Answer",true)=>[
                new("homecoming",m[0],.85f,new(.5f,.5f,.97f),new(.42f,.55f,.83f),0),
                new("homecoming",release-.23f,.48f,new(.44f,.58f,.78f),new(.5f,.5f,.975f),1),
                new("homecoming",m[2],.82f,new(.5f,.5f,.975f),new(.55f,.47f,.85f),2),
                new("homecoming",m[3],1.13f,new(.41f,.45f,.81f),new(.5f,.5f,.97f),3)],
            _=>[]
        };
        if(shots.Length==0)return null;
        string PathFor(string name)=>media.FileName("muster-"+name+".png");
        if(shots.Any(shot=>!File.Exists(PathFor(shot.Name))))return null;
        var papers=shots.Select(s=>s.Name).Distinct().ToDictionary(n=>n,n=>new PaperImage(PathFor(n)));
        foreach(var page in papers.Values)page.Warm();
        var shader=GD.Load<Shader>("res://shaders/muster.gdshader");
        var layers=shots.Select((s,i)=>{
            var ink=new ShaderMaterial{Shader=shader};
            ink.SetShaderParameter("reverse",i%2!=0);
            ink.SetShaderParameter("haze",s.Name=="homecoming"?.065f:.18f);
            ink.SetShaderParameter("burn",s.Name is "price" or "silence"?.85f:0f);
            ink.SetShaderParameter("warmMist",s.Name=="homecoming");
            var plane=Put(new ColorRect{Material=ink,MouseFilter=MouseFilterEnum.Ignore,Visible=false},0,0,1280,720);
            return (plane,ink);
        }).ToArray();
        ui.TreeExiting+=()=>{
            foreach(var (_,ink) in layers){
                ink.SetShaderParameter("landscape",default);
                ink.SetShaderParameter("cutout",default);
            }
            foreach(var paper in papers.Values)paper.Dispose();
        };
        float now=0;
        var sparks=Drawing(0,0,c=>{
            if(motif!="Answer")return;
            // Stretched threads spring apart at the same instant as the live
            // seal. The travelling sparks lead up the road toward the escape.
            float t=now-release;
            if(t<-.17f||t>4.4f)return;
            for(int k=0;k<92;k++){
                float u=(t-k%13*.067f)/(1.55f+k%9*.24f);
                if(u is <=0 or >=1)continue;
                float phase=k*4.16f;
                Vector2 PathAt(float v)=>new(505+58*Mathf.Sin(phase)+v*(300+k%6*93),
                    460+46*Mathf.Cos(phase)-v*(173+k%9*20)-Mathf.Sin(v*Mathf.Pi)*(38+k%8*11)+13*Mathf.Sin(phase+v*9));
                var at=PathAt(u);
                float a=Mathf.Sin(u*Mathf.Pi);
                var tint=new Color(1,.5f+u*.44f,.19f+u*.44f,a);
                c.DrawLine(PathAt(u-.049f),at,tint,1.1f,true);
                c.DrawCircle(at,3+k%7,new Color(1,.62f,.19f,a*.13f));
                c.DrawCircle(at,1+k%3,tint);
            }
        });
        return t=>{
            now=t;sparks.QueueRedraw();
            for(int i=0;i<shots.Length;i++){
                var shot=shots[i];
                var (plane,ink)=layers[i];
                float stop=i+1<shots.Length?shots[i+1].Start+shots[i+1].Paint:motif switch{
                    "Door"=>m[1],"Answer"=>end,_=>m[3]};
                // Leave the live exchange with Mara between two private memories.
                bool live=motif=="Sleep"&&i==1;
                if(live)stop=m[1];
                bool dissolve=live||i==shots.Length-1&&motif!="Answer";
                float age=t-shot.Start;
                plane.Visible=age>=0&&t<stop;
                if(!plane.Visible)continue;
                var texture=papers[shot.Name].Texture();
                ink.SetShaderParameter("landscape",texture);
                ink.SetShaderParameter("cutout",texture);
                float u=p.Cinema?Mathf.SmoothStep(shot.Start,stop,t):.5f;
                var crop=(shot.From.Lerp(shot.To,u)+new Vector3(shot.Panel%2,shot.Panel/2,0))*.5f;
                ink.SetShaderParameter("window",MatFrame(crop,texture));
                ink.SetShaderParameter("seconds",t);
                ink.SetShaderParameter("age",age);
                ink.SetShaderParameter("sweep",Math.Min(1,age/shot.Paint));
                ink.SetShaderParameter("opacity",dissolve?1-Mathf.SmoothStep(stop-.57f,stop,t):1f);
            }
        };
    }
}
