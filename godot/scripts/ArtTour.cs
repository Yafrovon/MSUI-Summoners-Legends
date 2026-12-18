using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    int artChecks;
    void ArtTour(){
        int step=(frames-1)%5,sheet=(frames-1)/5;
        if(step is not (0 or 4))return;
        var list=Book.Artwork.OrderBy(x=>x.Value.Tile).Skip(18*sheet).Take(18).ToArray();
        if(list.Length==0){
            if(artChecks!=Book.Artwork.Count*5)throw new InvalidDataException($"Incomplete artwork {artChecks}");
            GD.Print($"COLORS PASS {Book.Artwork.Count} tiles, {artChecks} renders");
            CloseGame();return;
        }
        if(step==0){
            Reset("art");
            Fill(0,0,1280,720,new("071423"));
            Text("ABILITY ART     /     "+(sheet+1)+" of "+((Book.Artwork.Count+17)/18),46,8,1180,42,19,Gold);
            for(int i=0;i<15;i++)Text(((School)(i%5)).ToString(),42+i*80,48,78,35,16,Tint((School)(i%5)),true);
        }
        using var shot=step==4?GetViewport().GetTexture().GetImage():null;
        for(int n=0;n<list.Length;n++){
            var (key,painting)=list[n];
            var art=media.AbilityArt(key)??throw new InvalidDataException("Missing art "+key);
            int y=87+n/3*105;
            for(int j=0;j<5;j++){
                int x=48+(n%3*5+j)*80;
                if(shot==null){
                    Put(new TextureRect{Texture=art,Material=media.SchoolArt((School)j),
                        TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps,
                        ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize},x,y,67,67);
                    if(j==0)Text(painting.Family+"   /   "+painting.Skill,x,y+68,380,27,15,Dim,true);
                }else{
                    Vector3 total=default;
                    for(int u=3;u<65;u+=2)for(int v=3;v<65;v+=2){
                        var p=shot.GetPixel(x+u,y+v);total+=new Vector3(p.R,p.G,p.B);
                    }
                    float r=total.X,g=total.Y,b=total.Z;
                    if(!(j switch{
                        0=>r>g&&r>b,1=>b>g&&b>r,2=>g>r&&g>b,
                        3=>r>g&&g>b,_=>b>r&&r>g
                    }))throw new InvalidDataException($"Unexpected tint {key} {(School)j} {total}");
                    artChecks++;
                }
            }
        }
        if(shot!=null){
            var dest=Path.Combine(Arg("evidence"),"abilities");
            Directory.CreateDirectory(dest);
            if(shot.SavePng(Path.Combine(dest,$"abilities-{sheet:D2}.png"))!=Error.Ok)
                throw new IOException(dest);
        }
    }
}
