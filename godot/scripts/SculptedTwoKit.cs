using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Agent Two's staging tools. They place, time and label things. The subject of
// every cast is written in the cast itself.
public partial class Valley
{
    // One staged condition. Pick is the chosen fighter, Low those under half health.
    public sealed record TwoCase(string State,bool Awake,int[] Team,int[] Foes,int Pick,int[] Low)
    {
        public bool Off=>State=="off";
        public bool Miss=>State=="resist";
        public bool Solo=>State=="single";
    }
    public TwoCase? TwoStudy;
    static readonly Color TwoLoam=new("4a2d1c"),TwoPit=new("2b1a0f"),TwoLeafGreen=new("4f9a35"),TwoLime=new("b9e65a"),
        TwoGold=new("ffc64a"),TwoCream=new("fff1c4"),TwoLife=new("73ffa5"),TwoTide=new("66d8ff"),TwoRed=new("ff4b3c"),TwoInk=new("1c1a33");

    // A solid shape drawn in stage space and carried by a hub. The guide is measured from the hub it rides.
    static Piece TwoPart(Sculpt f,Piece hub,string name,Vector3[] guide,Vector3 normal,char section,float radius,Color tint,Surface finish)=>
        Forged(f,hub,name,guide.Select(p=>p-hub.Origin).ToArray(),normal,section,radius,tint,finish);
    // The turf parts before a solid comes up and closes only once it is under again.
    static void TwoTurf(Sculpt f,Vector3 p,float radius,float from,float until,int clods=11)
    {
        float span=until-from;
        var pit=f.Floor("Open turf",p+SZ*.06f,radius*2.31f,TwoPit,Surface.Veil,.83f);
        pit.Blend=Blend.Alpha;pit.StartAt=from;SpUntil(pit,until,.09f);
        pit.Sizes.AddRange([(0,.05f),(.13f,1),(span-.19f,1),(span,.06f)]);
        for(int i=0;i<clods;i++){
            var way=SX.Rotated(SZ,i*Mathf.Tau/clods+.23f*(i%3));
            var seat=p+way*radius*(.93f+.13f*(i%2));
            float lump=Math.Min(1,.31f+.59f*radius);
            var clod=f.Add("Clod",Shape.BevelBlock,seat,(.27f+.09f*(i%3))*lump,(.21f+.07f*(i%2))*lump,i%3==0?TwoLeafGreen.Darkened(.35f):TwoLoam,Surface.Masonry,new(24*(i%3)-20,31*(i%2),i*47));
            clod.StartAt=from;SpUntil(clod,until,0);
            clod.Path.AddRange([seat-way*radius*.5f-SZ*.52f,seat+SZ*.11f,seat+SZ*.07f,seat-way*radius*.42f-SZ*.56f]);
            clod.PathAt.AddRange([.01f*i,.15f+.01f*i,span-.21f,span-.03f]);
        }
    }
    // Change a solid's colour while it stands, for ripening and scorching.
    static void TwoRipen(Piece p,Color from,Color to,float a,float b)
    {
        var before=p.Animate;
        p.Animate=(q,t)=>{
            before?.Invoke(q,t);
            q.Material?.SetShaderParameter("tint",from.Lerp(to,Ease(t+q.StartAt,a,b)));
        };
    }
    // The palm and the glow both come from the animated body.
    Func<Vector3> TwoSocket(Casting c,int id)
    {
        var joint=Figures[c.Who.Id].GetChild<Node3D>(0).FindChild("Attachment_"+id,true,false) as Node3D
            ??throw new InvalidDataException(c.Who.Name+" lacks attachment "+id);
        return ()=>W(joint.GlobalPosition-c.Centre);
    }
    // A blade with a cupped rib and side veins. The guide and proportions belong to the caller.
    static void TwoBlade(Sculpt f,Piece hub,Vector3[] rib,Vector3 broad,float half,Color leaf,Color vein,int veins)
    {
        var along=(rib[^1]-rib[0]).Normalized();
        TwoPart(f,hub,"Blade",rib,along.Cross(broad).Normalized(),'Y',half,leaf,Surface.Mint);
        var outer=along.Cross(broad).Normalized()*half*.21f;
        TwoPart(f,hub,"Rib",rib.Select(p=>p+outer).ToArray(),along.Cross(broad).Normalized(),'V',half*.13f,vein,Surface.Bark);
        for(int i=0;i<veins;i++){
            float u=(i+1f)/(veins+1.4f);int k=Math.Min(rib.Length-2,(int)(u*(rib.Length-1)));
            var a=rib[k].Lerp(rib[k+1],u*(rib.Length-1)-k)+outer;
            foreach(int s in new[]{-1,1})
                On(f.Limb("Vein",a,a+broad*s*half*.71f*(1-.45f*u)+along*half*.47f,half*.085f,vein,Surface.Bark),hub);
        }
    }
    static readonly HashSet<string> TwoPassives=[];
}
