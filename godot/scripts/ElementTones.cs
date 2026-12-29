using Godot;
using War;
namespace ScrollsAndSlots;

// The palette of each element, applied to every authored colour of a sculpted
// cast. A cast is written once in the colours of its subject. The caster's
// element then changes the whole mix. Each element has a ramp of twelve colours,
// one for every 30 degrees of the wheel, so a subject with three colours of its
// own keeps three different colours in every element: a Dark cast is violet and
// indigo with wine reds and fel-green fire, never one flat purple. Rock, iron,
// bone and smoke keep little colour and take a dark and a light neutral of the
// element, which leaves them as the contrast. Provisional tuning.
public static class ElementTones
{
    /// <param name="Glow">What a vivid light becomes, by its hue: red, orange, yellow, lime, green, spring, cyan,
    /// azure, blue, violet, magenta, rose. Blended between neighbours as colours, so a far jump passes through a
    /// dull tone and never through a hue that is not in the palette. The element's second colour lives here.</param>
    /// <param name="Body">The same for lit parts. These stay nearer home, so the second colour is carried by light
    /// and a gold temple cast by a Dark member is pewter under fel fire and not a green temple.</param>
    /// <param name="Shade">Hue that dark lit parts lean to.</param>
    /// <param name="Shine">Hue that bright lit parts lean to. With Shade it gives a one-colour subject two tones.</param>
    /// <param name="Deep">Hue of dark neutrals: rock, iron, shadow.</param>
    /// <param name="Pale">Hue of light neutrals: bone, shell, smoke.</param>
    /// <param name="DeepCast">Saturation dark neutrals are raised to.</param>
    /// <param name="PaleCast">Saturation light neutrals are raised to.</param>
    /// <param name="Rich">Power on saturation. Below 1 deepens washed colours so they do not turn pastel.</param>
    /// <param name="Solid">Gain on the value of lit parts.</param>
    sealed record Tone(Color[] Glow,Color[] Body,float Shade,float Shine,float Deep,float Pale,float DeepCast,float PaleCast,float Rich,float Solid);
    static Color H(float hue,float saturation,float value)=>Color.FromHsv(hue/360,saturation,value);
    // In the order of School.
    static readonly Tone[] Tones=[
        // Fire: crimson, red, orange and gold. Cold lights turn to white heat. Cold parts turn to dark ember red.
        new([H(2,1,1),H(28,1,1),H(50,.9f,1),H(44,1,1),H(36,1,1),H(46,.75f,1),H(50,.45f,1),H(8,1,.95f),H(356,1,.85f),H(345,1,.8f),H(340,.9f,.9f),H(350,1,1)],
            [H(2,1,1),H(26,1,1),H(46,.85f,1),H(40,.9f,1),H(30,.9f,.9f),H(24,.8f,.8f),H(16,.75f,.7f),H(8,.85f,.7f),H(356,.9f,.65f),H(345,.9f,.65f),H(340,.85f,.75f),H(350,.95f,.9f)],
            352,46,8,36,.4f,.16f,.8f,.97f),
        // Water: royal blue, azure, teal and aqua. Warm lights turn to sea foam. Warm parts turn to pearl and driftwood.
        new([H(228,.85f,.95f),H(172,.7f,1),H(165,.45f,1),H(160,.7f,1),H(168,.9f,.95f),H(176,.9f,1),H(186,.9f,1),H(204,1,1),H(222,1,1),H(238,.9f,1),H(246,.8f,1),H(236,.8f,1)],
            [H(228,.8f,.8f),H(208,.4f,.72f),H(180,.3f,.95f),H(170,.5f,.9f),H(168,.85f,.85f),H(176,.85f,.9f),H(186,.85f,.95f),H(204,.95f,.95f),H(222,.95f,.9f),H(238,.85f,.85f),H(246,.75f,.85f),H(236,.75f,.85f)],
            234,180,226,192,.38f,.16f,.9f,1),
        // Wind: leaf green, lime and jade. Warm lights turn to pollen yellow. Warm parts turn to straw, cold ones to mint.
        new([H(64,.9f,1),H(54,.9f,1),H(60,.75f,1),H(86,.9f,1),H(112,.9f,1),H(140,.8f,1),H(158,.6f,1),H(165,.55f,1),H(150,.85f,.9f),H(130,.9f,.85f),H(96,.85f,.95f),H(74,.85f,1)],
            [H(62,.7f,.8f),H(46,.6f,.82f),H(58,.7f,.95f),H(86,.85f,.95f),H(112,.85f,.9f),H(140,.75f,.85f),H(158,.5f,.9f),H(160,.45f,.85f),H(150,.75f,.7f),H(130,.8f,.65f),H(96,.75f,.8f),H(74,.75f,.85f)],
            152,70,140,76,.34f,.15f,.9f,1),
        // Light: amber, gold and ivory. Cold lights turn to pale sky. Cold parts turn to white marble, purples to peach.
        new([H(24,.85f,1),H(38,.85f,1),H(52,.6f,1),H(56,.4f,1),H(58,.35f,1),H(190,.25f,1),H(198,.4f,1),H(205,.5f,1),H(212,.5f,1),H(20,.45f,1),H(15,.5f,1),H(18,.7f,1)],
            [H(24,.75f,.95f),H(38,.75f,1),H(50,.5f,1),H(54,.3f,1),H(56,.25f,1),H(195,.15f,1),H(200,.22f,1),H(205,.3f,1),H(210,.32f,.95f),H(25,.3f,.95f),H(18,.4f,.95f),H(18,.6f,.95f)],
            24,54,30,48,.3f,.12f,1.1f,1.06f),
        // Dark: indigo, violet and purple. Red turns to wine. Fire-coloured lights turn to fel green, and gold and
        // wooden parts to pewter and plum.
        new([H(338,.95f,.8f),H(112,.9f,.95f),H(100,.9f,1),H(118,.9f,.9f),H(135,.85f,.8f),H(200,.6f,.7f),H(245,.7f,.9f),H(255,.85f,.95f),H(262,.9f,1),H(275,.9f,1),H(292,.85f,1),H(318,.85f,.9f)],
            [H(338,.9f,.6f),H(290,.4f,.5f),H(268,.3f,.7f),H(140,.5f,.5f),H(140,.7f,.5f),H(205,.6f,.5f),H(245,.65f,.7f),H(255,.8f,.75f),H(262,.85f,.8f),H(275,.85f,.8f),H(292,.8f,.8f),H(318,.8f,.7f)],
            244,302,258,268,.45f,.14f,.8f,.92f)];
    public static bool Enabled=true;

    static Color Tint(Tone t,float hue,float v,bool solid)
    {
        float turn=hue*12;
        int from=(int)turn%12;
        var ramp=solid?t.Body:t.Glow;
        var tint=ramp[from].Lerp(ramp[(from+1)%12],turn-MathF.Floor(turn));
        return solid?Lean(t,tint,v):tint;
    }
    // Dark parts lean one way round the element and bright parts the other.
    static Color Lean(Tone t,Color tint,float v)
    {
        float lift=Mathf.SmoothStep(.25f,.85f,v)*2-1;
        return tint.Lerp(H(lift<0?t.Shade:t.Shine,tint.S,tint.V),.45f*Math.Abs(lift));
    }
    internal static Color Lean(School school,Color tint,float v)=>Lean(Tones[(int)school],tint,v);
    /// <summary>What a hue from 0 to 1 becomes at a brightness, the power on its saturation and the hue of stone there.</summary>
    internal static (Color Tint,float Rich,Color Stone) Ramp(School school,float hue,float v,bool solid)
    {
        var t=Tones[(int)school];
        return (Tint(t,hue,v,solid),t.Rich,H(Mathf.Lerp(t.Deep,t.Pale,Mathf.SmoothStep(.15f,.8f,v)),1,1));
    }

    /// <param name="solid">A lit part, as opposed to a light, a streak or a floor mark.</param>
    public static Color Apply(School school,Color c,bool solid)
    {
        float s=c.S,v=c.V;
        if(!Enabled||v<.004f)return c;
        var t=Tones[(int)school];
        var tint=Tint(t,c.H,v,solid);
        var vivid=Colors.White.Lerp(tint,MathF.Pow(s,t.Rich))*v;
        // Darks and lights take different ends of the element. Whites stay nearly white.
        float lightness=Mathf.SmoothStep(.15f,.8f,v);
        var stone=H(Mathf.Lerp(t.Deep,t.Pale,lightness),Math.Clamp(Math.Max(s,Mathf.Lerp(t.DeepCast,t.PaleCast,lightness)),0,1),v);
        var result=vivid.Lerp(stone,1-Mathf.SmoothStep(.08f,.3f,s))*(solid?t.Solid:1);
        return new(Math.Min(result.R,1),Math.Min(result.G,1),Math.Min(result.B,1),c.A);
    }
}
