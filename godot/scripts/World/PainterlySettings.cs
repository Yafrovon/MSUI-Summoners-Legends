namespace ScrollsAndSlots.M0.World;
public sealed class PainterlySettings
{
    public bool Enabled { get; set; }
    public bool SquareUi { get; set; }
    public bool AwakeningGlow { get; set; } = true;
    public Dictionary<string,float> Values { get; set; } = Specs.ToDictionary(s=>s.Key,s=>s.Default);
    public sealed record Spec(string Key,string Label,float Min,float Max,float Step,float Default);
    public static readonly Spec[] Specs = [
        new("bands","Value bands",3,24,1,18), new("band_strength","Band strength",0,1,.01f,.30f),
        new("detail","Texture detail",0,2,.01f,1), new("ink","Boundary ink",0,1,.01f,.10f),
        new("ink_threshold","Ink threshold",.01f,.5f,.01f,.19f),new("silhouette","Silhouette ink",0,1,.01f,.22f),
        new("depth_fade","Distance softness",0,1,.01f,.35f),new("calm_start","Distance start (yards)",0,300,1,60),
        new("calm_end","Distance end (yards)",1,1000,1,240),new("saturation","Saturation",0,2,.01f,1.07f),
        new("contrast","Contrast",0,1,.01f,.18f),new("lift","Midtone lift",.5f,2,.01f,1.01f),
        new("warmth","Warm light / cool shade",0,1,.01f,.08f),new("grain","Canvas grain",0,1,.01f,0),
        new("dither","Band dither",0,1,.01f,.04f),new("canvas_height","Canvas height (0 = native)",0,2160,180,1440)
    ];
    public void Normalize()
    {
        Values ??= new();
        foreach(var s in Specs) Values[s.Key]=Values.TryGetValue(s.Key,out float v)&&float.IsFinite(v) ? Math.Clamp(v,s.Min,s.Max) : s.Default;
    }
}
