using System.Linq;
using System.Reflection;
using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Quality rule 58 for films 1053 to 1308. The working is EnchantedMatter.cs. Each design is written by hand, family by family,
// in the SculptedThreeMatter files: which body holds the power, what it runs along, where it enters and when it is spent.
public partial class Valley
{
    static void ThreeWorks()
    {
        foreach(var part in typeof(Valley).GetMethods(BindingFlags.Static|BindingFlags.NonPublic).Where(m=>m.Name.StartsWith("ThreeMatterOf")&&m.GetParameters().Length==0))part.Invoke(null,null);
        ThreeBalance();
    }

    // Sets each design's balance and adds the standing edge of its ground. The edge is kept quieter than the subject that comes out of it, and takes its two colours from its bed.
    static void ThreeBalance()
    {
        foreach(var (key,bed) in ThreeBedOf){
            if(!Worked.TryGetValue(key,out var parts))continue;
            // The first body a design names is where the spell lives. The others answer it, each a little quieter, so the shape still reads.
            // Gems, stars and storms are small and stay as they are.
            parts=[..parts.Select((m,i)=>i==0||m.Craft is Craft.Stars or Craft.Storm or Craft.Crystal?m:m with{Power=m.Power*(i==1?.7f:.5f)})];
            Matter Edge(string part,Craft craft,float cells,Vector3 way=default,float gap=0,float width=.05f)=>new(part,craft,bed.Main,bed.Light){Cells=cells,Way=way,Gap=gap,Width=width,Power=.42f,Inner=.15f,Keeps=true,Base=new Color(bed.Main).Darkened(.72f).ToHtml(false)};
            Matter[] edge=bed.Kind switch{
                ThreeBed.Fissure=>[Edge("Clod earth",Craft.Fissure,3,gap:.02f)],
                ThreeBed.Frost=>[Edge("Rime crystal",Craft.Frost,3,SZ)],
                ThreeBed.Runes=>[Edge("Ring band",Craft.Runes,12,width:.1f)],
                ThreeBed.Hatch=>[Edge("Hatch leaf",Craft.Traces,5),Edge("Hatch rim",Craft.Runes,12,width:.1f)],
                ThreeBed.Hive=>[Edge("Chitin plate",Craft.Scales,4,SZ,0),Edge("Lip spike",Craft.Stream,2,SZ)],
                ThreeBed.Ossuary=>[Edge("Rib bone",Craft.Stream,3,SZ),Edge("Rib knuckle",Craft.Fissure,2)],
                ThreeBed.Fairy=>[Edge("Mushroom cap",Craft.Vines,3)],
                ThreeBed.Ember=>[Edge("Ring coal",Craft.Char,2,gap:.03f)],
                ThreeBed.Chalk=>[Edge("Candle wax",Craft.Grain,3,-SZ)],
                _=>[]};
            Worked[key]=[..parts,..edge];
        }
    }
    // One power: its light and its hottest part. It places nothing and chooses nothing, it only shortens the designs.
    readonly record struct ThreePower(string Glow,string Core)
    {
        // Patterns made of closed cells are drawn finer than the design says: as wide as a rune they turn a body into a spotted hide.
        public Matter In(string part,Craft craft,string? stuff,float cells=4,Vector3 way=default,float gap=0,float width=.07f,float inner=.3f,bool keeps=false,float power=1)
        {
            bool closed=craft is Craft.Fissure or Craft.Char or Craft.Scales or Craft.Crystal or Craft.Comb;
            return new(part,craft,Glow,Core){Cells=cells,Way=way,Gap=closed?gap*.42f:gap*.6f,Width=closed?width*.52f:craft is Craft.Vines or Craft.Frost or Craft.Grain?width*.62f:craft is Craft.Stream or Craft.Weave?width*.7f:width*.78f,Inner=inner*(inner>.5f?1:closed?.6f:.7f),Keeps=keeps,Power=power,Base=stuff};
        }
    }
    // Moving skins cannot carry a pattern in their own space, because they have none that stays still. Theirs runs along the skin:
    // SZ is along it, SX is round it. Everything else a design says means the same as it does for a solid.
    static void ThreeSkins(Casting c,string key)
    {
        if(!Worked.TryGetValue(key,out var parts))return;float hit=ContactOf(key);int seed=0;
        foreach(var stage in c.Stages)foreach(var p in stage.Pieces.ToArray()){
            if(!ThreePaths.TryGetValue(p,out var path)||path.Skin is not {} at)continue;
            var m=parts.FirstOrDefault(x=>p.Name.StartsWith(x.Part,StringComparison.Ordinal));if(m==null)continue;
            float born=path.Start,ends=path.End,mid=Math.Clamp(hit-.1f,born+(ends-born)*.35f,born+(ends-born)*.75f);seed++;float own=seed*3.7f;
            float Length(Func<float,Vector3> line){float sum=0;for(int i=0;i<24;i++)sum+=line(i/24f).DistanceTo(line((i+1)/24f));return sum;}
            float round=Math.Max(Length(u=>at(u,.5f,mid)),Length(u=>at(u,.3f,mid))),along=Math.Max(Length(v=>at(0,v,mid)),Length(v=>at(.5f,v,mid)));
            bool closed=at(0,.5f,mid).DistanceTo(at(1,.5f,mid))<.02f;float size=m.Cells/Math.Max(.05f,Math.Max(round,along));var cover=new Vector2(Math.Max(1,round*size),Math.Max(.6f,along*size));
            bool early=ends<hit+.2f;var gather=m.Gather??(born+.05f,early?born+Math.Max(.15f,(ends-born)*.55f):Math.Max(born+.2f,hit-.05f));var spend=m.Spend??(early?(ends+1,ends+2):(hit+.12f,Math.Max(hit+.4f,ends)));
            var before=p.Animate;ShaderMaterial? paint=null;
            p.Animate=(q,l)=>{
                before?.Invoke(q,l);
                if(paint==null){
                    var body=q.Node.GetChildren().OfType<MeshInstance3D>().FirstOrDefault(x=>x.GetSurfaceOverrideMaterialCount()>0&&x.GetSurfaceOverrideMaterial(0) is ShaderMaterial);if(body==null)return;
                    paint=(ShaderMaterial)body.GetSurfaceOverrideMaterial(0);var under=paint.GetShaderParameter("deep");var lit=paint.GetShaderParameter("crest");var foam=paint.GetShaderParameter("foam");var light=paint.GetShaderParameter("glow");var tear=paint.GetShaderParameter("fray");var vapour=paint.GetShaderParameter("soft");
                    paint.Shader=ThreeShaderOf("three_worked");paint.Worn();
                    paint.SetShaderParameter("under_skin",m.Base!=null?new Color(m.Base):under);paint.SetShaderParameter("lit_skin",m.Base!=null?new Color(m.Base).Lerp(lit.AsColor(),.3f):lit);paint.SetShaderParameter("froth",foam);paint.SetShaderParameter("own_light",light);paint.SetShaderParameter("tear_at",tear);paint.SetShaderParameter("vapour",vapour);paint.SetShaderParameter("fray",new Vector4(0,0,1,99));
                    paint.SetShaderParameter("craft",(int)m.Craft);paint.SetShaderParameter("glow",new Color(m.Glow));paint.SetShaderParameter("core",new Color(m.Core));
                    paint.SetShaderParameter("scale",1f);paint.SetShaderParameter("width",m.Width);paint.SetShaderParameter("power",m.Power);paint.SetShaderParameter("deep",m.Deep*3);paint.SetShaderParameter("inner",m.Inner);
                    paint.SetShaderParameter("gap",m.Gap);paint.SetShaderParameter("relief",m.Relief);paint.SetShaderParameter("dull",m.Dull);paint.SetShaderParameter("beat",m.Beat);paint.SetShaderParameter("seed",own);
                    paint.SetShaderParameter("cover",cover);paint.SetShaderParameter("closed",closed);
                    var way=m.Way.LengthSquared()>.01f?m.Way.Normalized():SZ;float wide=closed?cover.X/MathF.PI:cover.X;float span=Math.Abs(way.Z)>.5f?cover.Y:wide;
                    var middle=new Vector3(closed?0:cover.X*.5f,0,cover.Y*.5f);paint.SetShaderParameter("way",way);paint.SetShaderParameter("source",m.From??middle-way*(span*.5f));paint.SetShaderParameter("span",span);
                }
                float now=l+q.StartAt;paint.SetShaderParameter("beatclock",now);
                paint.SetShaderParameter("charge",Ease(now,gather.From,gather.To)*1.3f);paint.SetShaderParameter("spend",m.Keeps?0:Ease(now,spend.From,spend.To)*1.3f);
            };
        }
    }
}
