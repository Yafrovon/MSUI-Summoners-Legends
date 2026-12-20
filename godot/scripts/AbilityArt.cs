using Godot;
using War;

namespace ScrollsAndSlots;

public sealed partial class Media
{
    readonly Dictionary<int,AtlasTexture> abilityTiles=[];
    readonly Dictionary<int,Texture2D> sheets=[];
    readonly Dictionary<School,ShaderMaterial> schools=[];
    public Texture2D? AbilityArt(string key){
        if(!Book.Artwork.TryGetValue(key,out var painting))return null;
        int index=painting.Tile;
        if(abilityTiles.TryGetValue(index,out var existing))return existing;
        int sheet=index/36,slot=index%36;
        if(!sheets.TryGetValue(sheet,out var atlas)){
            string file=$"res://art/abilities/abilities-{sheet:D2}.png";
            if(!ResourceLoader.Exists(file))return null;
            sheets[sheet]=atlas=GD.Load<Texture2D>(file);
        }
        var size=atlas.GetSize()/6;
        // Keep the black seam and texture filtering away from neighbouring panels.
        var tile=new Rect2(new Vector2(slot%6,slot/6)*size,size).Grow(-size.X*.044f);
        return abilityTiles[index]=new AtlasTexture{Atlas=atlas,Region=tile,FilterClip=true};
    }
    public ShaderMaterial SchoolArt(School school){
        if(schools.TryGetValue(school,out var result))return result;
        var (shadow,core,glow)=school switch{
            School.Fire=>("3b030c","ff3215","ffcb51"),
            School.Water=>("001643","0076fa","80f5ff"),
            School.Wind=>("052b23","25d654","d6ff73"),
            School.Light=>("502811","ffc651","fffce2"),
            School.Dark=>("200339","9221ef","ff9cff"),
            _=>throw new ArgumentOutOfRangeException(nameof(school))};
        result=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/ability.gdshader")};
        foreach(var (key,hex) in new[]{("shadow",shadow),("core",core),("glow",glow)}){
            var c=new Color(hex);
            result.SetShaderParameter(key,new Vector3(c.R,c.G,c.B));
        }
        return schools[school]=result;
    }
    void ReleaseArtwork(){
        foreach(var icon in abilityTiles.Values)icon.Dispose();
        foreach(var mat in schools.Values)mat.Dispose();
        foreach(var atlas in sheets.Values)atlas.Dispose();
        abilityTiles.Clear();schools.Clear();sheets.Clear();
    }
}
public partial class WarGame
{
    void Ability(Fighter actor,int slot,float x,float y,float size){
        // A move whose painting has not arrived shows the family's first move in that slot.
        if((media.Texture(actor.Icon(slot))??(slot is 1 or 2?media.Texture(Book.SkillIcon(actor.Kind,slot)):null)) is not {} texture)return;
        Put(new TextureRect{Texture=texture,TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps,Material=media.SchoolArt(actor.School),
            ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=MouseFilterEnum.Ignore},x,y,size,size);
    }
}
