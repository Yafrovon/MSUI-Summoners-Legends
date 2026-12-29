using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// What a landed effect does to the body. The fight display reports which effect it is and for how long.
public partial class Valley
{
    // A body that is still on its way home takes its light with it. The flat hub stays on the turf under it.
    // The spell is built from the spot it is cast at, which may be a station out on the road, so the stray is measured from there.
    Vector3 Strayed(int who,Vector3 stand)=>Figures.TryGetValue(who,out var body)?W(body.GlobalPosition-stand):default;
    Piece Carried(Sculpt f,Casting c,int who,bool flat)
    {
        var hub=f.Hub("Carried",default);var stand=Places[who] with{Y=Figures[who].GlobalPosition.Y};float high=stand.Y-c.Centre.Y;
        hub.Animate=(p,_)=>{var o=Strayed(who,stand);p.Node.Position=flat?o with{Z=high>.5f?-high:0}:o;};
        return hub;
    }
    // Healing: a ring wakes in the turf, two ribbons of green light wind up from it and close in the chest.
    void GreenRise(Sculpt f,Casting c,int who,float at)
    {
        var face=HcCam(c);var fh=(face with{Z=0}).Normalized();var foot=HcFoot(c,who);var chest=HcChest(c,who)+face*.37f;
        float girth=Math.Clamp((chest.Z-foot.Z)*.62f,.62f,1.13f);
        bool goes=who==c.Who.Id;var stand=Places[who] with{Y=Figures[who].GlobalPosition.Y};var ride=goes?Carried(f,c,who,false):null;Piece With(Piece p)=>ride==null?p:On(p,ride);
        var ring=f.Floor("Turf wakes",foot+SZ*.08f,2.9f,Vow,Surface.Wave,.79f);Brief(goes?On(ring,Carried(f,c,who,true)):ring,at-.06f,.68f,.13f);
        foreach(int side in new[]{0,1}){
            float turn=side*MathF.PI,go=at+.028f*side;
            Vector3 Way(float t){float u=Math.Clamp((t-go)/.43f,0,1);var o=fh.Rotated(SZ,turn+u*5.2f);return (foot+SZ*.12f).Lerp(chest,Ease(u,0,.93f))+o*(girth*(1-Ease(u,.52f,1)))+(goes?Strayed(who,stand):default);}
            InkStroke(f,"Mending ribbon",Way,t=>(Math.Clamp(t-.19f,go,go+.426f),Math.Clamp(t,go+.004f,go+.43f)),face,SZ,.12f,.2f,go,go+.64f,(WhiteEdge,Vow,new("1d6a3d")));
        }
        for(int j=0;j<6;j++){
            var o=fh.Rotated(SZ,j*1.047f+.3f);var mote=With(Lit(f.Ovoid("Mending mote",foot,SZ,.1f,.19f,j%2==0?Wick:Vow,Surface.Plain),.9f));
            Brief(mote,at+.05f+.024f*j,.42f);mote.FadeOut=.1f;mote.Path.AddRange([foot+o*(girth*.9f)+SZ*.1f,foot.Lerp(chest,.55f)+o*(girth*.7f),chest]);
        }
        Brief(With(f.Light("Warmth",chest,2.76f,Vow,Surface.Corona,.72f)),at+.23f,.51f,.29f);
    }
    // Armour lost: curved plates spring off the chest, turn over and drop into the grass.
    void PlateLoss(Sculpt f,Casting c,int m,float time,Color edge)
    {
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m)+face*.41f;
        Brief(f.Light("Plates let go",chest+face*.2f,2.7f,edge,Surface.Starburst,.94f),time-.02f,.2f);
        for(int j=0;j<7;j++){
            float a=j*.898f+.4f;var o=(x*MathF.Cos(a)+SZ*MathF.Sin(a)).Normalized();var seat=chest+o*(.27f+.11f*(j%3));var land=(foot+x*(o.X*x.X+o.Y*x.Y)*1.5f+face*(.5f+.17f*(j%3)))with{Z=foot.Z+.09f};
            var plate=f.Hub("Lost plate",seat);plate.StartAt=time+.009f*j;SpUntil(plate,time+.62f+.03f*(j%3),.14f);
            plate.Path.AddRange([seat,seat+o*.62f+SZ*.34f,land+SZ*.36f,land]);plate.PathAt.AddRange([0,.13f,.38f,.46f]);
            plate.Hinge=j%2==0?face:x;plate.Turn.AddRange([(0,0),(.46f,(j%2==0?1:-1)*(230+31*j))]);
            On(f.Ovoid("Plate",seat,face,.41f-.03f*(j%3),.13f,edge.Darkened(.38f),Surface.Bronze),plate);
            On(f.Limb("Broken edge",seat-o.Cross(face)*.19f+face*.05f,seat+o.Cross(face)*.19f+face*.05f,.07f,edge,Surface.Mint),plate);
        }
    }
    // A ward: light runs out from a ring in the turf and closes as a thin shell round the whole body.
    void WardShell(Sculpt f,Casting c,int m,Color hue,float at,float end)
    {
        var chest=HcChest(c,m);var foot=HcFoot(c,m);
        bool goes=m==c.Who.Id;var ride=goes?Carried(f,c,m,false):null;Piece With(Piece p)=>ride==null?p:On(p,ride);
        var seat=f.Floor("Ward seat",foot+SZ*.07f,2.87f,hue,Surface.Wave,.83f);Brief(goes?On(seat,Carried(f,c,m,true)):seat,at-.06f,.62f,.17f);
        var shell=HcGrow(With(f.Ovoid("Ward shell",chest,SZ,2.51f,3.06f,hue,Surface.Plasma,.247f)),at-.03f,.131f,end,.176f);shell.UvScroll=new(.61f,-.387f);
        Brief(With(f.Light("Ward closes",chest+HcCam(c)*.6f,2.3f,hue,Surface.Starburst,.88f)),at+.07f,.21f);
    }
    // Stunned or frozen: the body gives way. The fight display says how long it lasts.
    void Reel(int m,bool frozen){if(Figures.ContainsKey(m))Play(m,"StandWound",frozen?.02f:.6f,.2f);}
}
