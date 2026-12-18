using Arpg.Formats;
using SkiaSharp;
internal static class MapArtwork
{
    public static void Export(string output,MpqMount mount)
    {
        Directory.CreateDirectory(output);
        var table=WorldMapAreaTable.Parse(mount.ReadFile(WorldMapAreaTable.MpqPath)!);
        var overlay=DbcFile.Parse(mount.ReadFile(@"DBFilesClient\WorldMapOverlay.dbc")!,"WorldMapOverlay");
        foreach(var area in table.Continents.Concat(table.Areas).Where(a=>a.MapId is 0 or 1))
        {
            using var canvas=new SKBitmap(1024,768);using var painter=new SKCanvas(canvas);painter.Clear(SKColors.Black);
            int index=0;bool complete=true;
            foreach(string source in WorldMapAreaTable.TilePaths(area.Directory))
            {
                var data=mount.ReadFile(source);var png=data is null?null:TextureDecoding.TryDecodePng(data);
                if(png is null){complete=false;break;}
                using var tile=SKBitmap.Decode(png);painter.DrawBitmap(tile,index%4*256,index/4*256);index++;
            }
            if(!complete)continue;
            for(int r=0;r<overlay.RecordCount;r++)if(overlay.GetUInt(r,1)==area.Id)
            {
                string name=overlay.GetString(r,8).Replace('/', '\\');if(name.EndsWith(".blp",StringComparison.OrdinalIgnoreCase))name=name[..^4];
                string prefix=name.Contains('\\')?name:$@"Interface\WorldMap\{area.Directory}\{name}";
                int width=(int)overlay.GetUInt(r,9),height=(int)overlay.GetUInt(r,10),ox=(int)overlay.GetUInt(r,11),oy=(int)overlay.GetUInt(r,12),cols=(width+255)/256;
                for(int y=0;y<(height+255)/256;y++)for(int x=0;x<cols;x++)
                {
                    var bytes=mount.ReadFile(prefix+(y*cols+x+1)+".blp");var png=bytes is null?null:TextureDecoding.TryDecodePng(bytes);if(png is null)continue;
                    using var tile=SKBitmap.Decode(png);int w=Math.Min(256,width-x*256),h=Math.Min(256,height-y*256);
                    painter.DrawBitmap(tile,new SKRect(0,0,w,h),new SKRect(ox+x*256,oy+y*256,ox+x*256+w,oy+y*256+h));
                }
            }
            using var cropped=new SKBitmap();canvas.ExtractSubset(cropped,new SKRectI(0,0,1002,668));
            string file=area.Directory.ToLowerInvariant()+".png";using var image=cropped.Encode(SKEncodedImageFormat.Png,100);File.WriteAllBytes(Path.Combine(output,file),image.ToArray());
        }
    }
}
