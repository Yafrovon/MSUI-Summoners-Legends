using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Agent Two's shared colours, paint handles and ways to find a palm.
public partial class Valley
{
    static readonly Color TwoHarm=new("ff5140"),TwoIce=new("8fe4ff"),TwoGood=new("ffd257"),TwoRot=new("a6d94a"),TwoHex=new("c98bff");
    // Hand the caster's own shader to every part it names. A negative number leaves a part alone.
    static void TwoCoat(Sculpt f,string shader,Func<Piece,int> part,Action<Piece,ShaderMaterial,float> drive)
    {
        foreach(var p in f.Pieces.ToArray()){
            int n=part(p);if(n<0)continue;
            TwoLiving(p,shader,p.Parent??p,(m,t)=>{m.SetShaderParameter("part",n);drive(p,m,t);});
        }
    }
    // A palm on the animated body. Bodies carry different sockets, so take the first of the list it has.
    Func<Vector3> TwoPalm(Casting c,params int[] ids)
    {
        var body=Figures[c.Who.Id].GetChild<Node3D>(0);
        foreach(int id in ids.Length>0?ids:[1,22,2,21])
            if(body.FindChild("Attachment_"+id,true,false) is Node3D n)return ()=>W(n.GlobalPosition-c.Centre);
        throw new InvalidDataException(c.Who.Name+" has no palm");
    }
    Vector3 TwoToward(Casting c)
    {
        var d=W(K9Dir(c));d.Z=0;return d.Normalized();
    }
}
