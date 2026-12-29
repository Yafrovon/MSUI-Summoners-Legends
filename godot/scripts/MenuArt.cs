using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    bool StyledMenu=>page is "opening" or "call-skills" or "regional" or "path" or "home" or "member-filters" or "collection" or "glyphs" or "glyph-types" or "journal" or "roster" or "summon" or "ritual" or "calls" or "growth" or "ascend" or "enhancement"
        or "shop" or "offer" or "chronicle" or "map" or "atlas" or "raids" or "challenges" or "sanctuaries" or "floors" or "party" or "gallery"
        or "settings" or "markers" or "buildings" or "arena" or "workshop" or "drop" or "glyph-slot";

    void Trim(float x,float y,float w,float h,float size,bool rare=false)
    {
        Drawing(x,y,c=>{
            foreach(int sx in new[]{1,-1})foreach(int sy in new[]{1,-1}){
                if(rare&&sx!=sy)continue;
                Vector2 Pt(float u,float v)=>new((sx>0?0:w)+u*sx,(sy>0?0:h)+v*sy);
                c.DrawColoredPolygon([Pt(0,0),Pt(size,0),Pt(size*.4f,2),Pt(2,size*.4f),Pt(0,size)],
                    rare?Gold:new("d3a263"));
                if(size>14){
                    c.DrawLine(Pt(0,size*.54f),Pt(size*.54f,0),Amber,1,true);
                    Diamond(c,Pt(4,4),1.8f,1.8f,Cream);
                }
            }
        });
    }
    void MenuBar()
    {
        Fill(0,0,1280,80,new("071523f9"));
        Wash(0,0,1280,78,"284961cd","10212f00");
        Fill(0,77,1280,1,new("bb9053"));
        Fill(0,80,1280,2,new("281d14"));
        Drawing(0,78,c=>{
            foreach(int x in new[]{18,168,746,1262})Diamond(c,new(x,0),6,4,Gold);
        });
    }
    void MenuPaper()
    {
        Fill(0,0,1280,720,new("060e19"));
        if(media.Texture("azeroth") is {} atlas)
            Put(new TextureRect{Texture=atlas,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
                MouseFilter=MouseFilterEnum.Ignore,Modulate=new("84a6c133")},0,0,1280,800);
        Wash(0,0,1280,720,"15325265","030915d1");
        MenuBar();
    }
    void RareSeal(float x,float y,float w,float h)
    {
        Trim(x-1,y-1,w+2,h+2,Math.Min(w*.54f,31),true);
        Drawing(x+w-1,y+1,c=>{
            float reach=Math.Clamp(w*.27f,7,19);
            c.DrawColoredPolygon([new(-reach,0),new(0,0),new(0,reach)],new("ffcf68"));
            c.DrawLine(new(-reach,0),new(0,reach),new("fff6b4"),1.4f,true);
            Diamond(c,new(-reach*.28f,reach*.28f),reach*.12f,reach*.22f,new("753c15"));
        });
    }

    // Main navigation never changes the selected unit when browsing the catalog.
    Action? cancelDialog;
    bool MenuBack()
    {
        if(cancelDialog!=null){cancelDialog();return true;}
        switch(page){
            case "markers":LeaveMarks();return true;
            case "growth":Roster();return true;
            case "ascend":SkipGrowth(Roster);return true;
            case "enhancement":SkipGrowth(Glyphs);return true;
            case "ritual":EndRitual();return true;
            case "calls":Summon();return true;
            case "regional":case "path":Chronicle();return true;
            case "match":case "member-filters":Collection();return true;
            case "offer":ShowShop();return true;
            case "shop":ExitMarket();return true;
            case "glyph-types":Glyphs();return true;
            case "glyph-slot":InspectDrop(inspected,wearer);return true;
            case "journal" when !comparing&&fromCollection:Collection();return true;
            case "roster" when fromCollection:Collection();return true;
            case "glyphs" when glyphBack!=null:glyphBack();return true;
            case "atlas":Map();return true;
            case "arena":Challenges();return true;
            case "party":ReturnToDestination();return true;
            default:return false;
        }
    }
}
