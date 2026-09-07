namespace ScrollsAndSlots.Game.Core;

/// <summary>Live, source-relative material recolor. No palette generator, grayscale tint or cumulative edits.</summary>
public static class EquipmentRecolor
{
    public static uint ElementRgb(string element) => element.ToLowerInvariant() switch
    { "fire" => 0xc6431e, "water" => 0x2264c4, "earth" => 0x6a7d2a, "light" => 0xa8862a, "dark" => 0x5b3d9c, _ => 0 };

    public static byte[] Rgba(ReadOnlySpan<byte> source, uint targetRgb)
    {
        if (source.Length % 4 != 0) throw new ArgumentException("RGBA pixels must be complete.", nameof(source));
        byte[] result = source.ToArray();
        if (targetRgb == 0) return result;
        const int bins = 36;
        Span<float> weights = stackalloc float[bins]; weights.Clear();
        for (int i = 0; i < source.Length; i += 4)
        {
            Hsl(source[i], source[i+1], source[i+2], out float h, out float s, out float l);
            if (source[i+3] < 16 || s < .14f || l < .06f || l > .94f) continue;
            int bin = (int)(h / 10) % bins;
            weights[bin] += source[i+3] / 255f * s;
        }
        int dominant = 0; float best = 0;
        for (int b = 0; b < bins; b++)
        {
            float score = weights[b] + .6f * (weights[(b+35)%bins] + weights[(b+1)%bins]) + .2f * (weights[(b+34)%bins] + weights[(b+2)%bins]);
            if (score > best) { best = score; dominant = b; }
        }
        if (best <= 0) return result;
        float sumX = 0, sumY = 0;
        for (int b = -2; b <= 2; b++)
        {
            int k = (dominant+b+bins)%bins; float angle = (k*10+5)*MathF.PI/180;
            sumX += MathF.Cos(angle)*weights[k]; sumY += MathF.Sin(angle)*weights[k];
        }
        float primary = Wrap(MathF.Atan2(sumY,sumX)*180/MathF.PI);
        Hsl((byte)(targetRgb>>16),(byte)(targetRgb>>8),(byte)targetRgb,out float target,out _,out _);
        float shift = Delta(target,primary);
        for (int i = 0; i < result.Length; i += 4)
        {
            Hsl(source[i],source[i+1],source[i+2],out float h,out float s,out float l);
            // Steel, white highlights, dark outlines and alpha remain source-exact.
            if (source[i+3] == 0 || s < .14f || l < .06f || l > .94f) continue;
            float distance = MathF.Abs(Delta(h,primary));
            float coverage = Math.Clamp((65-distance)/35,0,1);
            coverage = coverage*coverage*(3-2*coverage);
            if (coverage == 0) continue;
            Rgb(Wrap(h+shift*coverage),s,l,out result[i],out result[i+1],out result[i+2]);
        }
        return result;
    }
    private static float Wrap(float h) => (h%360+360)%360;
    private static float Delta(float a,float b) => (a-b+540)%360-180;
    private static void Hsl(byte r,byte g,byte b,out float h,out float s,out float l)
    {
        float x=r/255f,y=g/255f,z=b/255f,max=Math.Max(x,Math.Max(y,z)),min=Math.Min(x,Math.Min(y,z)),d=max-min;
        l=(max+min)/2; h=0;s=0;if(d<.00001f)return;
        s=d/(1-MathF.Abs(2*l-1));
        h=Wrap(60*(max==x?(y-z)/d:max==y?(z-x)/d+2:(x-y)/d+4));
    }
    private static void Rgb(float h,float s,float l,out byte r,out byte g,out byte b)
    {
        float c=(1-MathF.Abs(2*l-1))*s,x=c*(1-MathF.Abs(h/60%2-1)),m=l-c/2;
        (float R,float G,float B) p=h switch {<60=>(c,x,0),<120=>(x,c,0),<180=>(0,c,x),<240=>(0,x,c),<300=>(x,0,c),_=>(c,0,x)};
        r=(byte)Math.Clamp(MathF.Round((p.R+m)*255),0,255);g=(byte)Math.Clamp(MathF.Round((p.G+m)*255),0,255);b=(byte)Math.Clamp(MathF.Round((p.B+m)*255),0,255);
    }
}
