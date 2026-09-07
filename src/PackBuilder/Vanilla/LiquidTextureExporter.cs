using SkiaSharp;
using ScrollsAndSlots.WowFormats;
namespace ScrollsAndSlots.PackBuilder.Vanilla;
public static class LiquidTextureExporter
{
    public sealed record Atlas(int Type,byte[] Png,int Frames,int Columns,int Rows);
    public static Atlas Build(MpqMount mount,int type)
    {
        string path=type switch{1=>@"XTextures\ocean\ocean_h",3=>@"XTextures\slime\slime",6=>@"XTextures\lava\lava",_=>@"XTextures\river\lake_a"};
        var frames=new List<SKBitmap>();
        try
        {
            for(int i=1;i<=60;i++) {byte[]? bytes=mount.ReadFile(path+"."+i+".blp");if(bytes is null)break;frames.Add(SKBitmap.Decode(BlpDecoder.DecodePng(bytes)));}
            if(frames.Count==0) throw new InvalidDataException("Missing source liquid texture: "+path);
            int columns=8,rows=(frames.Count+7)/8,w=frames[0].Width,h=frames[0].Height;
            using var atlas=new SKBitmap(w*columns,h*rows);using var canvas=new SKCanvas(atlas);canvas.Clear(SKColors.Transparent);
            for(int i=0;i<frames.Count;i++)canvas.DrawBitmap(frames[i],(i%columns)*w,(i/columns)*h);
            using var image=SKImage.FromBitmap(atlas);using var png=image.Encode(SKEncodedImageFormat.Png,100);
            return new(type,png.ToArray(),frames.Count,columns,rows);
        }
        finally {foreach(var frame in frames)frame.Dispose();}
    }
}
