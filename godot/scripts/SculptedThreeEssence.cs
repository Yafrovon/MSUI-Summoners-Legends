using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// An effect that visibly changes hands is a small piece of living magic. It is drawn out of one body and goes
// into another, or falls apart. Nothing here hangs over a head: the fight display reports what each unit carries.
public partial class Valley
{
    static readonly Color ThreeGood=new("6fe08a"),ThreeCool=new("6ed8ff"),ThreeWarm=new("ffc64a"),ThreeBad=new("ff5145"),ThreePale=new("fff6d6"),ThreeHex=new("c77dff"),ThreeVenom=new("a5e238");
    // Dark side, body and hottest part of each kind, and the turned outline of the hard pieces that ride in it.
    static (Color Deep,Color Body,Color Hot,int Pieces,int Sides,(float R,float Z)[] Cut) ThreeSubstance(string kind)=>kind switch{
        "poison"=>(new("1f4a12"),ThreeVenom,new("f4ffb8"),5,12,[(0,-.17f),(.085f,-.13f),(.1f,-.05f),(.05f,.08f),(0,.24f)]), // drops
        "slow" or "freeze"=>(new("14406e"),ThreeCool,new("f2fdff"),5,6,[(0,-.24f),(.085f,-.09f),(.085f,.09f),(0,.27f)]), // frost
        "burn"=>(new("6a1410"),new("ff7a22"),new("ffe07a"),4,5,[(0,-.12f),(.1f,-.06f),(.11f,.03f),(0,.13f)]), // coals
        "brand"=>(new("4a0d12"),ThreeBad,new("ffd0a0"),5,4,[(0,-.2f),(.07f,-.12f),(.05f,.1f),(0,.2f)]), // hot iron
        "defdown"=>(new("3a2030"),new("d8705a"),new("ffe2c8"),4,3,[(0,-.05f),(.21f,-.04f),(.19f,.04f),(0,.05f)]), // plate
        "healblock" or "curse"=>(new("24103a"),ThreeHex,new("f4dcff"),5,7,[(0,-.1f),(.09f,-.08f),(.04f,.08f),(0,.32f)]), // thorns
        "blind"=>(new("1a1430"),new("6a55a0"),new("d8c8ff"),3,8,[(0,-.08f),(.12f,0),(0,.08f)]), // soot
        "haste"=>(new("165a7a"),ThreeCool,new("ffffff"),4,3,[(0,-.3f),(.06f,-.05f),(.045f,.08f),(0,.3f)]), // splinters of wind
        "rest" or "restlong"=>(new("6a4410"),ThreeWarm,new("fff8d8"),7,8,[(0,-.07f),(.065f,0),(0,.07f)]), // sand
        "heal"=>(new("1c5a34"),ThreeGood,new("f0fff0"),4,10,[(0,-.15f),(.1f,-.04f),(.06f,.09f),(0,.2f)]), // seeds
        _=>(new("7a4210"),ThreeWarm,new("fffbe0"),5,4,[(0,-.2f),(.1f,0),(0,.2f)])}; // gold sparks
    // The body itself: a bright heart in a flame of its own colour, with hard pieces going round inside the glow.
    static void ThreeWisp(Sculpt f,string kind,Func<float,Vector3> way,Func<float,float> size,Func<float,float> apart,float start,float end)
    {
        var (deep,body,hot,pieces,sides,cut)=ThreeSubstance(kind);float seed=kind.Length*1.7f+start*5;
        // Tongues of light. While the wisp waits they lick upward, and once it moves they stream out behind it.
        for(int i=0;i<3;i++){
            int k=i;float thick=k==0?.27f:.19f;var aside=new Vector3(MathF.Cos(seed+k*2.1f),MathF.Sin(seed+k*2.1f),0);
            ThreeTube(f,"Drawn tongue",18,9,(u,t)=>way(MathF.Max(start,t-.17f*u))+(SZ*(.62f*u)+aside*(.17f*MathF.Sin(u*5-t*11+k)*u+.05f*k)+aside.Cross(SZ)*(.13f*MathF.Cos(u*6-t*9+k*2)*u))*size(t),
                (u,t)=>.003f+thick*size(t)*MathF.Sqrt(Math.Min(1,u*7+.02f))*MathF.Pow(1-u,.85f)*(1+.12f*MathF.Sin(t*17+k*2-u*8)),
                ThreeMatter(k==0?deep:body.Darkened(.2f),k==2?hot:body,hot,1,k==2?1f:.62f,new(3,5),new(.4f,-3.2f),.62f,0,0,.35f,k==0?.6f:.35f,0),start,end,0,.06f);
        }
        var hub=HcSpan(f.Hub("Drawn magic",way(start)),start,end,0);
        hub.Animate=(p,local)=>{float t=start+local;p.Node.Position=way(t);p.Node.Basis=(new Basis(SZ,t*4.6f)*new Basis(SX,.5f)).Scaled(Vector3.One*Math.Max(.001f,size(t)));};
        On(f.Light("Drawn glow",way(start),1.7f,body,Surface.Corona,.75f),hub);On(f.Ovoid("Drawn heart",way(start),SZ,.27f,.27f,hot,Surface.Mint),hub).Natural=true;
        for(int i=0;i<pieces;i++){
            float a=i*MathF.Tau/pieces,tilt=.35f*MathF.Sin(i*2.1f);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),tilt);var seat=On(f.Hub("Drawn seat",default),hub);int k=i;
            seat.Animate=(p,local)=>{float t=start+local;p.Node.Position=o*(.36f+.05f*MathF.Sin(t*7+k)+apart(t));p.Node.Basis=new Basis(o.Normalized(),t*(2+k*.4f))*HcTurnTo(SZ,(o.Cross(SZ)+SZ*.7f).Normalized());};
            On(ThreeSpun(f,"Drawn piece",default,SZ,cut,sides,k%2==0?body:hot,Surface.Mint,.45f),seat).Natural=true;
        }
    }
    // Follows `course` from the moment it leaves its bearer. If the course begins or ends above someone, the wisp
    // comes out of that body and goes into it. A course that never leaves its place draws nothing.
    void ThreeEssence(Sculpt f,Casting c,string kind,float start,float end,Func<float,Vector3> course,Func<float,float> size)
    {
        var home=course(start);var stay=course(end);float first=end,last=start;
        for(float t=start;t<=end;t+=.02f){if(first>=end&&course(t).DistanceTo(home)>.3f)first=t;if(course(t).DistanceTo(stay)>.3f)last=t;}
        if(first>=end)return;
        Vector3 Body(int m)=>HcChest(c,m)+HcCam(c)*.45f;
        int? Bearer(Vector3 p){
            var near=Places.Keys.Select(m=>(m,d:HcCrown(c,m)-p)).Where(v=>v.d.Z<.3f&&new Vector2(v.d.X,v.d.Y).Length()<1.5f).OrderBy(v=>new Vector2(v.d.X,v.d.Y).Length()).ToArray();
            return near.Length>0?near[0].m:null;
        }
        int? from=Bearer(home),to=end-last>.3f?Bearer(stay):null;float show=from==null?start:Math.Max(start,first-.24f),gone=to==null?end:Math.Min(end,last+.36f);
        Vector3 Way(float t){
            var p=course(t);if(from is int a)p=Body(a).Lerp(p,Ease(t,show,first+.1f));
            return to is int b?p.Lerp(Body(b),Ease(t,last-.04f,gone)):p;}
        var (_,tint,_,_,_,_)=ThreeSubstance(kind);
        ThreeWisp(f,kind,Way,t=>1.15f*(from==null?size(t):Math.Max(size(t),size(first)*.9f)*Ease(t,show,show+.14f))*(to==null?1:1-.75f*Ease(t,gone-.14f,gone)),_=>0,show,gone);
        if(from is int giver)Brief(f.Light("Drawn out",Body(giver),1.9f,tint,Surface.Starburst,.8f),show,.22f);
        if(to is int taker)Brief(f.Light("Taken in",Body(taker),2.3f,tint,Surface.Starburst,.85f),gone-.08f,.26f);
    }
    // Something harmful pulled off a body: it comes loose, rises a little and falls apart in the air.
    void ThreeLifted(Sculpt f,Casting c,int m,string kind,float go,float shift=0)
    {
        var x=SZ.Cross(HcCam(c));var body=HcChest(c,m)+HcCam(c)*.45f+x*(shift*.4f);float side=shift<0?-1:1,show=Math.Max(.02f,go-.22f),end=go+.5f;
        ThreeWisp(f,kind,t=>{float u=Ease(t,go-.1f,end);return body+x*(side*.95f*u)+SZ*(.25f*Ease(t,show,go)+1.15f*u);},t=>.8f*Ease(t,show,show+.16f)*(1-Ease(t,go+.18f,end)),t=>.9f*Ease(t,go+.05f,end),show,end);
    }
}
