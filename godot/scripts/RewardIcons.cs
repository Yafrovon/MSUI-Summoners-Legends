using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    static string GlyphIcon(Set set)=>"mark-set-"+set.ToString().ToLowerInvariant();
    static string LandmarkIcon(int i)=>"mark-"+new[]{"circle","chronicle","glyphs","allies","expeditions"}[i];
    static string RewardIcon(Reward r)=>"mark-"+(r.Kind switch {
        RewardKind.Shard=>"shard-"+r.School.ToString().ToLowerInvariant(),
        RewardKind.Arcane=>"scroll",RewardKind.Rating=>"trophy",_=>r.Kind.ToString().ToLowerInvariant()
    });

    static string PortraitSheet(School e,bool awakened=true)=>
        (awakened?"family-portraits":"recruit-portraits")+(e==School.Water?"":"-"+e.ToString().ToLowerInvariant());
    Texture2D? PortraitAtlas(School e,bool awakened=true)=>media.Texture(PortraitSheet(e,awakened))??media.Texture(PortraitSheet(e))??media.Texture("family-portraits");
    void Portrait(int kind,float x,float y,float size,School school=School.Water,bool awakened=true)
    {
        if(PortraitAtlas(school,awakened) is not {} atlas){ImageAt("mark-recruit",x,y,size,size);return;}
        var face=new AtlasTexture{Atlas=atlas,Region=new Rect2(kind%PortraitColumns*PortraitSize+1,
            kind/PortraitColumns*PortraitSize+1,PortraitSize-2,PortraitSize-2)};
        Put(new TextureRect{Texture=face,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter=MouseFilterEnum.Ignore},x,y,size,size);
    }
    void RewardArt(Reward r,float x,float y,float size)
    {
        if(r.Kind==RewardKind.Recruit)Portrait(r.Family,x,y,size,r.School,false);
        else ImageAt(RewardIcon(r),x,y,size,size);
    }
    void IconButton(string icon,string title,float x,float y,float w,float h,Action action,bool hot=false,bool enabled=true,int size=21)
    {
        var b=Button(title,x,y,w,h,action,hot,enabled,size);
        b.Icon=media.Texture(icon);b.ExpandIcon=true;
        b.AddThemeConstantOverride("icon_max_width",30);
        b.AddThemeConstantOverride("h_separation",5);
        if(icon=="mark-lunar")Trim(x+4,y+4,w-8,h-8,18,true);
    }
}
