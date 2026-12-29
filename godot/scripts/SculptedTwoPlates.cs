using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// More of Agent Two's staging tools. A plate follows a line the cast draws. A drained bar loses cells to a place.
public partial class Valley
{
    // A ground blade along a spine: one sharp side, a bevel and a flat back. Widths belong to the caller.
    static Piece TwoPlate(Sculpt f,Piece hub,string name,Vector3[] spine,float[] wide,Vector3 up,float thick,Color tint,Surface finish)
    {
        up=up.Normalized();int last=spine.Length-1;
        var rings=spine.Select((p,i)=>{
            var along=(spine[Math.Min(i+1,last)]-spine[Math.Max(i-1,0)]).Normalized();var edge=up.Cross(along).Normalized();
            float w=wide[i],h=Math.Min(thick,w*.7f);
            return new[]{p+edge*w,p+edge*w*.37f+up*h,p-edge*w*.53f+up*h,p-edge*w*.53f-up*h,p+edge*w*.37f-up*h};
        }).ToArray();
        return TwoSolid(f,hub,name,rings,tint,finish);
    }
    // Points on a smooth line through the caller's own marks.
    static Vector3[] TwoSmooth(int steps,params Vector3[] marks)
    {
        Vector3 G(int i)=>marks[Math.Clamp(i,0,marks.Length-1)];
        return Enumerable.Range(0,steps+1).Select(k=>{
            float u=k/(float)steps*(marks.Length-1);int i=Math.Min((int)u,marks.Length-2);u-=i;
            Vector3 a=G(i-1),b=G(i),c=G(i+1),d=G(i+2);
            return .5f*(2*b+(c-a)*u+(2*a-5*b+4*c-d)*u*u+(3*b-a-3*c+d)*u*u*u);
        }).ToArray();
    }
    // Strength drawn off a body. Every twentieth of the loss is one drop of light that leaves the chest and
    // goes where the cast takes it, thin at the tail and round at the head.
    void TwoDrawn(Sculpt f,Casting c,int m,float hit,float before,float after,Color ink,Func<Vector3> to,float flight=.37f)
    {
        var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m)+face*.37f;int lost=(int)MathF.Round(before*20)-(int)MathF.Round(after*20);
        Brief(f.Light("Strength goes",chest+face*.2f,2.1f,ink,Surface.Corona,.8f),hit-.03f,.3f,.4f);
        for(int i=0;i<lost;i++){
            float a=i*2.4f,go=hit+.023f*i;var from=chest+(x*MathF.Cos(a)+SZ*MathF.Sin(a))*(.17f+.05f*(i%4));var bow=(x*MathF.Cos(a)*.41f+SZ*(.57f+.13f*(i%3)));
            Vector3 Way(float t){float u=Ease(t,0,flight);return from.Lerp(to(),u)+bow*Crest(u);}
            var drop=f.Hub("Drawn drop",from);drop.StartAt=go;SpUntil(drop,go+flight,0);
            drop.Animate=(q,t)=>{var p=Way(t);var d=p-Way(Math.Max(0,t-.03f));q.Node.Position=p;q.Node.Basis=TwoAlong(d.LengthSquared()<1e-6f?SZ:d.Normalized(),face);q.Node.Scale=new Vector3(1+Math.Min(1.7f,d.Length()*3.1f),1,1)*Math.Max(.03f,Ease(t,0,.06f)*(1-.6f*Ease(t,flight*.75f,flight)));};
            Sculpt.On(f.Ovoid("Drop light",default,SX,.151f,.257f,ink.Lightened(.41f),Surface.Mint),drop).Natural=true;Sculpt.On(f.Light("Drop glow",default,.61f,ink,Surface.Corona,.71f),drop);
        }
    }
}
