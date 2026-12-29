using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Quality rule 1. Whatever rises from the lawn or sinks into it has a ground of its own. This places and times that
// ground: it opens before the subject, reaches past it and closes after it. What the opening looks like is written by
// the cast in its family's own shader, one pattern for each cast.
public partial class Valley
{
    static Piece TwoGround(Sculpt f,string shader,int kind,Vector3 p,float half,float wide,Vector3 axis,float from,float until,Color main,Color light,int rim=7,Action<ShaderMaterial,float>? drive=null)
    {
        p.Z=0;axis.Z=0;axis=axis.LengthSquared()<1e-6f?SX:axis.Normalized();var side=SZ.Cross(axis);
        from=Math.Max(0,from-.11f);until+=.11f;
        var hub=f.Hub("Ground",p);
        var sheet=f.Floor("Opening",p+SZ*.075f,Math.Max(half,wide)*2.9f,main,Surface.Veil,1);
        On(sheet,hub);sheet.Blend=Blend.Alpha;sheet.StartAt=from;SpUntil(sheet,until,0);
        TwoLiving(sheet,shader,hub,(m,t)=>{
            m.SetShaderParameter("kind",kind);m.SetShaderParameter("axis",axis);m.SetShaderParameter("size",new Vector2(half,wide));
            m.SetShaderParameter("open",Ease(t,from,from+.21f)*(1-Ease(t,until-.27f,until)));
            m.SetShaderParameter("life",Math.Clamp((t-from)/(until-from),0,1));
            m.SetShaderParameter("light",light);drive?.Invoke(m,t);
        });
        // A path that runs across the lawn is its own light. Only an opening spills light round itself.
        if(rim==0)return hub;
        var spill=f.Floor("Spill",p+SZ*.09f,1,main,Surface.Corona,.31f);
        spill.Width=half*3.1f;spill.Height=wide*3.1f;spill.Euler=new(0,0,Mathf.RadToDeg(MathF.Atan2(axis.Y,axis.X)));
        spill.StartAt=from+.05f;SpUntil(spill,until-.05f,.19f);spill.FadeIn=.17f;
        // Pieces of the lip lift clear while the way is open and settle back as it shuts.
        for(int i=0;i<rim;i++){
            float a=i*Mathf.Tau/rim+.31f*(i%3);var way=axis*MathF.Cos(a)*half+side*MathF.Sin(a)*wide;
            var seat=p+way*(1.07f+.05f*(i%2));var chip=f.Hub("Lip",seat);chip.StartAt=from+.03f+.011f*i;SpUntil(chip,until-.03f,0);
            float up=.21f+.13f*(i%3),size=Math.Min(.17f,.07f+.05f*Math.Min(half,wide))*(1+.3f*(i%2));int k=i;float at=chip.StartAt;
            chip.Animate=(q,t)=>{t+=at;
                float lift=Ease(t,at,at+.17f)*(1-Ease(t,until-.23f,until-.03f));
                q.Node.Position=seat+SZ*(-.21f+(up+.21f+.05f*MathF.Sin(t*4+k))*lift);q.Node.Basis=new Basis((side+SZ*.4f*(k%3)).Normalized(),t*(1.1f+.3f*k)*lift+k);
            };
            SpUntil(TwoShard(f,chip,"Lip",seat-SZ*size,seat+SZ*size*(1.1f+.3f*(i%3))+axis*size*.4f,size,5,main.Lerp(TwoLoam,.37f),Surface.Masonry,.6f),until-.03f,0);
        }
        return hub;
    }
}
