using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Frost Wyrm. Breath that has turned to matter: drawn, cast, hollow, feathered or coiled.
public partial class Valley
{
    static readonly Color ThreeIceDeep=new("1d4f86"),ThreeIce=new("7fd4ff"),ThreeRime=new("f4fdff"),ThreeEmberHeart=new("ff9a3c"),ThreeIceShade=new("3f86b8");

    static void ThreeCastsWyrm(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Frost Wyrm:1:Frost Needle"]=((v,c)=>v.ThreeFrostNeedle(c),.07f,CastMode.Stand);
        t["catalog:Frost Wyrm:2:Sleet"]=((v,c)=>v.ThreeSleet(c),.06f,CastMode.Stand);
        t["book:Skeld"]=((v,c)=>v.ThreeHoarfrost(c),.06f,CastMode.Stand);
        t["book:Lysra"]=((v,c)=>v.ThreeTwinExhale(c),.09f,CastMode.Stand);
        t["book:Vorga"]=((v,c)=>v.ThreeColdSpiral(c),.07f,CastMode.Stand);
    }
    // Where breath leaves a long necked beast: forward of the crown, a little below it.
    Vector3 ThreeJaws(Casting c)=>HcCrown(c,c.Who.Id)+W(K9Dir(c))*1.5f-SZ*.35f;
    static ShaderMaterial ThreeGlacier(float body=.9f,float gx=5,float gy=6,float foaming=.72f,float edgeV=0,float flow=0)
        =>ThreeMatter(ThreeIceDeep,ThreeIce,ThreeRime,body,.3f,new(gx,gy),new(0,flow),foaming,0,edgeV);

    // ── Frost Needle · the hollow spine ──────────────────────────────────────
    float ThreeFrostNeedle(Casting c)
    {
        c.Beats(.34f,.46f,0.86f,1.76f);
        var f=DrillFloor(c,1.76f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);
        var mouth=ThreeJaws(c);var hit=HcChest(c,m)+SZ*.05f;var dir=(hit-mouth).Normalized();var up=dir.Cross(cam).Normalized();if(up.Z<0)up=-up;var side=dir.Cross(up);
        const float len=3.6f;float wide=.34f;
        // Drawn out of the mouth like glass: it lengthens from the point back while it twists.
        float Made(float t)=>Ease(t,.02f,.4f);
        Vector3 Point(float t)=>t<.46f?mouth+dir*(len*Made(t)*.92f):t<.72f?(mouth+dir*len*.92f).Lerp(hit+dir*.55f,(t-.46f)/.26f):hit+dir*(.55f+.12f*Ease(t,.72f,.8f));
        float give=s.Miss?1.0f:1.24f;
        Vector3 Fallen(float v,float t){float g=Math.Clamp((t-give)/.46f,0,1);return -SZ*(3.6f*g*g)+dir*(-.7f*g)-SZ*(1.2f*g*(1-v));}
        ThreeLoft(f,"Hollow spine",20,30,(u,v,t)=>{
            float q=v,back=(1-q)*len*(t<.46f?Made(t):1);float a=u*MathF.Tau+q*15-t*9*(t<.72f?1:0);
            float rib=.76f+.24f*MathF.Pow(.5f+.5f*MathF.Cos(3*(a+q*2)),.6f);float r=wide*MathF.Pow(1-q,.72f)*rib*(1+.18f*MathF.Exp(-q*22));
            float shiver=t>.72f?.05f*MathF.Sin(q*9+t*90)*(1-Ease(t,.72f,1f)):0;
            return Point(t)-dir*back+up*(MathF.Cos(a)*r+shiver)+side*(MathF.Sin(a)*r)+Fallen(q,t);
        },ThreeMatter(ThreeIceDeep,ThreeIce,ThreeRime,.95f,.4f,new(3,14),new(0,-.4f),.72f),.02f,give+.46f,0,0);
        // It is hollow and sings: three lit stops along its back, and rings of cold thrown off them in flight.
        for(int i=0;i<3;i++){float q=.18f+.2f*i;int me=i;
            var stop=f.Ovoid("Stop",mouth,dir,.17f,.26f,ThreeRime,Surface.Mint);HcSpan(stop,.24f+.05f*i,give+.3f,0);stop.Animate=(p,l)=>{float t=.24f+.05f*me+l;p.Node.Position=Point(t)-dir*((1-q)*len)+up*(wide*MathF.Pow(1-q,.72f)*.9f)+Fallen(q,t);};
            var ring=f.Add("Whistle ring",Shape.Torus,mouth,1.1f+.25f*i,1.1f+.25f*i,ThreeIce,Surface.Wave,Aim(dir),.75f);ring.Thickness=.16f;Brief(ring,.5f+.07f*i,.34f,.3f);ring.Origin=mouth.Lerp(hit,.25f+.27f*i);}
        HcBurst(c,HcWorld(m),.72f,2.8f,2);
        // Where it stands in the wound, frost flowers push out round it, one petal at a time.
        for(int i=0;i<9;i++){
            float a=i*2.4f;var o=(up*MathF.Cos(a)+side*MathF.Sin(a)).Normalized();var root=hit-dir*.28f+o*.12f;var way=(o-dir*.35f).Normalized();
            var petal=ThreeSlab(f,"Frost petal",root,way,dir.Cross(way),[new(0,-.05f),new(.3f,-.15f),new(.42f,-.06f),new(.66f+.1f*(i%3),0),new(.42f,.06f),new(.3f,.15f),new(0,.05f)],.05f,i%2==0?ThreeRime:ThreeIce,Surface.Mint,.015f);
            petal.Path.AddRange([root,root,root+o*.8f-SZ*3.2f]);petal.PathAt.AddRange([0,give-.74f-.012f*i,give-.3f]);HcGrow(petal,.74f+.012f*i,.12f,give+.46f,0);
        }
        if(s.Miss)ThreeShrug(f,c,m,.98f,1.72f);
        return .46f;
    }

    // ── Sleet · a pane shaken to pieces ──────────────────────────────────────
    float ThreeSleet(Casting c)
    {
        c.Beats(.6f,.78f,1.2f,2.44f);
        var f=DrillFloor(c,2.44f);var s=ThreeStudy!;var cam=HcCam(c);var (mid,along,order)=ThreeRank(c,c.Marks);
        // The sheet leans toward us, so its cracks and its thickness are both seen.
        var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var deep=(SZ*.62f-flat*.78f).Normalized();
        float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.4f;var roof=mid+SZ*2.95f+flat*.3f;var mouth=ThreeJaws(c);
        float[] fall=[.86f,1.23f],land=[1.05f,1.42f];
        // One ragged sheet of pond ice, already starred by its own cracks. The breath lays it shard by shard over
        // the whole line. The heart of it drops first, then the ring that is left round the hole.
        Vector2 Rim(int i,float r){float a=i*MathF.Tau/14+.13f*MathF.Sin(i*5.1f);return new(half*1.06f*r*MathF.Cos(a)*(1+.07f*MathF.Sin(i*3.7f)),1.2f*r*MathF.Sin(a)*(1+.1f*MathF.Sin(i*2.3f)));}
        for(int i=0;i<14;i++){
            int wave=i%2==0?0:1;var plates=new List<Vector2[]>();
            if(i%2==0)plates.Add([Vector2.Zero,Rim(i,.62f),Rim(i+1,.5f),Rim(i+2,.62f)]);
            plates.Add([Rim(i,i%2==0?.62f:.5f),Rim(i,1),Rim(i+1,i%3==0?1.1f:.97f),Rim(i+1,i%2==0?.5f:.62f)]);
            for(int j=0;j<plates.Count;j++){
                int drop=plates.Count==2&&j==0?0:1;float go=fall[drop];var shape=plates[j];var mean=Vector2.Zero;foreach(var o in shape)mean+=o/shape.Length;var own=shape.Select(o=>(o-mean)*.985f).ToArray();
                var centre=roof+along*mean.X+deep*mean.Y+SZ*(.06f*MathF.Sin(i*2.9f));int nr=i;float lag=.012f*((i*5)%7),born=.05f+.022f*((i*3)%14);float hitAt=go+lag+MathF.Sqrt((centre.Z-HcFoot(c,order[0]).Z-.5f)/15f)*.72f;
                float spin=nr%2==0?1:-1;var hinge=(along*MathF.Sin(i*1.9f)+deep*MathF.Cos(i*1.9f)).Normalized();
                (Vector3,Basis) At(float t){
                    float k=Ease(t,born,born+.26f),g=Math.Max(0,t-go-lag);float shake=t>.62f&&t<go?.05f*MathF.Sin(t*75+nr):0;
                    var p=mouth.Lerp(centre,k)+SZ*(.8f*Crest(k)+shake-15f*g*g)+along*(.3f*g*(nr%3-1));
                    var b=new Basis(hinge,spin*(3.4f*g+2.6f*(1-k)))*new Basis(along,deep,along.Cross(deep));return (p,b.Scaled(Vector3.One*Math.Max(.02f,k)));}
                ThreePane(f,"Pond ice",own,.24f,At,ThreeMatter(new("1c5a94"),new("86d6f7"),ThreeRime,.8f,.34f,new(3,5),new(.02f,.03f),.66f,0,0),born,hitAt);
                // Each shard goes to pellets shoulder high. They strike, skip twice and roll out under the grass.
                var burst=At(hitAt).Item1;
                for(int q=0;q<4;q++){
                    float a=(nr*5+q)*2.4f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var first=burst+o*(.35f+.12f*q);first.Z=HcFoot(c,order[0]).Z+.12f;var second=first+o*(.7f+.1f*(q%3));var third=second+o*.42f-SZ*.35f;
                    var pellet=f.Ovoid("Pellet",burst,SZ,.19f+.07f*(q%3),.21f+.05f*(q%2),q%2==0?ThreeRime:ThreeIce,Surface.Mint);
                    pellet.Path.AddRange([burst,first,first.Lerp(second,.5f)+SZ*(.75f-.1f*(q%3)),second,second.Lerp(third,.5f)+SZ*.2f,third]);pellet.PathAt.AddRange([0,.09f,.2f,.32f,.4f,.5f]);HcSpan(pellet,hitAt,hitAt+.5f,.02f);pellet.Lavish=q>1;
                }
            }
        }
        for(int hit=0;hit<2;hit++)foreach(int m in c.Marks){
            HcBurst(c,HcWorld(m),land[hit],2.1f,0);if(hit==1)ThreeFlinch(c,m,land[hit],.08f);
            Brief(f.Floor("Sleet ring",HcFoot(c,m)+SZ*.06f,2.6f+.5f*hit,ThreeRime,Surface.Wave,.75f),land[hit],.36f,.3f);
        }
        ThreeTube(f,"Cold breath",16,10,(u,t)=>{float q=Mathf.Lerp(Ease(t,.32f,.62f),Ease(t,.02f,.3f),u);return mouth.Lerp(roof,q)+SZ*(.8f*Crest(q));},(u,t)=>.16f+.42f*u+.05f*MathF.Sin(u*13-t*20),ThreeMatter(new("7fb8d8"),new("d8f3ff"),Colors.White,.5f,.4f,new(4,5),new(0,-3),.62f,soft:1),.02f,.62f,.05f,.1f);
        foreach(int m in c.Marks){bool slip=s.Miss&&m==c.Marks[^1];if(slip)ThreeShrug(f,c,m,1.62f,2.4f);}
        return .78f;
    }

    // ── Hoarfrost · the sweeping frond ───────────────────────────────────────
    float ThreeHoarfrost(Casting c)
    {
        c.Beats(.9f,1.3f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);
        float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f;const float tall=4.7f;
        // A single fern of hoarfrost roots in front of the line, uncurls, bends over and is drawn across it like a hand across a table.
        var root0=mid-along*(half+2.5f)+flat*1.5f;var root1=mid+along*(half-.9f)+flat*1.5f;
        float Cross(float t)=>MathF.Pow(Math.Clamp((t-1.36f)/.5f,0,1),1.15f);
        Vector3 Root(float t)=>root0.Lerp(root1,Cross(t))-SZ*(5.2f*Ease(t,2.34f,2.86f));
        // Stem: curled tight like a crozier, then laid back away from the foes, then whipped over so that its long
        // soft tip trails and strokes each head in turn. It bends in the plane we see.
        float Lay(float w,float t)
        {
            float open=Ease(t,.1f,.86f),back=Ease(t,.7f,1.26f),over=Ease(t,1.34f,1.9f),rest=Ease(t,1.95f,2.3f);
            float lean=-.52f*back*(1-over)+(1.0f-.35f*rest)*over;float lag=-1.5f*Cross(t)*(1-Cross(t))*4*w*w;
            return lean*(.25f+1.15f*w)+lag*.55f+(1-open)*6.2f*w*w+.05f*MathF.Sin(t*4+w*3);
        }
        Vector3 Stem(float v,float t)
        {
            float grown=Ease(t,.04f,.7f);var p=Root(t);const int n=16;int steps=Math.Max(1,(int)MathF.Ceiling(v*n));
            for(int i=0;i<steps;i++){float d=(i==steps-1?v*n-i:1)/n,w=(i+.5f)/n,g=Lay(w,t);p+=(along*MathF.Sin(g)+SZ*MathF.Cos(g))*(d*tall*grown)-flat*(d*tall*grown*.42f*w);}
            return p;
        }
        ThreeTube(f,"Frond stem",24,8,Stem,(u,t)=>.12f*(1-.86f*u)*Ease(t,.04f,.3f),ThreeGlacier(1,3,14,.62f),.04f,2.88f,0,0);
        // A feather, not a tree: pinnae lie close along the stem, longest past the middle, and every one hooks forward.
        for(int e=-1;e<=1;e+=2)for(int i=0;i<19;i++){
            float v0=.1f+.047f*i;float swell=MathF.Pow(MathF.Sin(MathF.PI*Math.Clamp((v0+.12f)/1.16f,0,1)),.7f);float len=1.5f*swell*(.9f+.1f*MathF.Sin(i*2.1f+e));int k=e,me=i;float born=.28f+.03f*i;float shed=2.0f+.017f*((i*7)%19);
            Vector3 Leaf(float w,float t){
                var a=Stem(v0,t);float an=Lay(v0,t);var way=along*MathF.Sin(an)+SZ*MathF.Cos(an);var o=(along*MathF.Cos(an)-SZ*MathF.Sin(an))*k;float g=Ease(t,born,born+.24f);
                float hook=.62f+.75f*w;return a+(o*MathF.Cos(hook)+way*MathF.Sin(hook))*(w*len*g)-along*(.5f*Cross(t)*(1-Cross(t))*4*w*w)+flat*(.22f*w*(1-w)*4);}
            ThreeLoft(f,"Hoar pinna",6,10,(u,v,t)=>{
                var p=Leaf(v,t);var n=Leaf(Math.Min(1,v+.06f),t)-Leaf(Math.Max(0,v-.06f),t);n=n.LengthSquared()>1e-7f?n.Normalized():along;var wide=n.Cross(cam).Normalized();
                float tooth=.7f+.3f*MathF.Abs(MathF.Sin(v*17));float w=.19f*MathF.Pow(MathF.Sin(MathF.PI*Math.Clamp(.12f+.86f*v,0,1)),.6f)*tooth*Ease(t,born,born+.24f);
                float g=Math.Max(0,t-shed);return p+wide*((u-.5f)*2*w)+cam*(.08f*(1-MathF.Abs(u-.5f)*2))-SZ*(7.5f*g*g)+along*(.4f*k*g);
            },ThreeMatter(new("5c9cc8"),new("c4ecff"),Colors.White,1,.36f,new(3,9),Vector2.Zero,.62f,.35f,.5f,wet:.4f),born,shed+.56f,0,0);
        }
        // What it passes over is wiped: each foe's gain goes with it, then the blow lands, both inside the one sweep.
        foreach(int m in c.Marks){
            float reach=Math.Clamp(((HcFoot(c,m)-root0).Dot(along)+.5f)/((root1-root0).Dot(along)),0,1);float at=1.36f+.5f*MathF.Pow(reach,1/1.15f);
            var own=HcCrown(c,m)+SZ*1.2f;
            ThreeEssence(f,c,"buff",.12f,2.2f,t=>{float g=Math.Max(0,t-at+.1f);return own+along*(3.6f*g)+SZ*(1.6f*g-6.4f*g*g);},t=>.78f*Ease(t,.12f,.24f));
            HcBurst(c,HcWorld(m),1.6f,2.4f,0);
            ThreeTurn(f,"Rime coat",18,8,_=>HcFoot(c,m)+SZ*.04f,_=>Basis.Identity,(u,v,t)=>{float g=Ease(t,at,at+.14f),slip=Ease(t,2.5f,2.8f);return ((.74f+.07f*MathF.Sin(u*MathF.Tau*7+v*9))*(1.1f-.35f*v)+.35f*slip*(1-v),1.45f*v*g*(1-slip)*(1+.12f*MathF.Sin(u*MathF.Tau*5)));},
                ThreeMatter(ThreeIceShade,new("bfeaff"),ThreeRime,.5f,.3f,new(9,7),Vector2.Zero,.6f,0,1f,wet:.3f),at,2.82f,.04f,.04f);
            if(s.Off)continue;
        }
        for(int i=0;i<10;i++)Brief(f.Light("Loose rime",root0.Lerp(root1,(i+.5f)/10)-flat*1.7f+SZ*(1f+.4f*(i%3)),1.2f,ThreeRime,Surface.Smoke,.5f),1.4f+.045f*i,.5f,.4f).Travel=along*.6f-SZ*.5f;
        return 1.3f;
    }

    // ── Twin Exhale · the frozen barrel ──────────────────────────────────────
    float ThreeTwinExhale(Casting c)
    {
        c.Beats(.8f,1.18f,1.74f,3.04f);
        var f=DrillFloor(c,3.04f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);
        var mouth=ThreeJaws(c);var hit=HcChest(c,m)+SZ*.05f;var dir=(hit-mouth).Normalized();float run=mouth.DistanceTo(hit);var up=dir.Cross(cam).Normalized();if(up.Z<0)up=-up;var side=dir.Cross(up);
        const float second=2.06f;float drop=s.Off?2.0f:2.24f;
        // First breath: it goes out as a flared trumpet of air and freezes solid from the far end home.
        float Front(float t)=>.16f*Ease(t,.1f,1.05f)+.84f*Math.Clamp((t-1.18f)/.42f,0,1);
        Vector3 Sag(float v,float t){float g=Math.Max(0,t-drop-.05f*MathF.Abs(MathF.Floor(v*6)-2.5f));return -SZ*(7.6f*g*g);}
        float Bore(float v,float t)=>(.24f+.62f*MathF.Pow(1-v,2.2f)+.05f*MathF.Sin(v*31))*(1+.05f*MathF.Sin(t*26-v*16)*(1-Ease(t,1.6f,1.8f)));
        // Six drums butted end to end, so that the thing can break the way ice breaks.
        for(int d=0;d<6;d++){
            float a=d/6f,b=(d+1)/6f;int me=d;
            ThreeLoft(f,"Breath barrel",26,8,(u,v,t)=>{
                float q=Mathf.Lerp(a,b,v),at=Math.Min(q,Front(t));float r=q>Front(t)?0:Bore(at,t)*Ease(t,.1f,.6f);float ang=u*MathF.Tau+at*2.2f-t*1.3f*(1-Ease(t,1.6f,1.7f));
                float fl=1+.09f*MathF.Cos(9*ang);float jag=t>drop?.05f*MathF.Sin(u*40+me):0;
                return mouth+dir*(at*run+jag*(v-.5f))+(up*MathF.Cos(ang)+side*MathF.Sin(ang))*(r*fl)+Sag((me+.5f)/6,t);
            },ThreeMatter(ThreeIceDeep,ThreeIce,ThreeRime,.44f,.42f,new(9,2.5f),new(0,-1.6f),.66f),.1f,drop+.62f,.08f,0);
            float seam=a;if(d==0)continue;
            ThreeTube(f,"Ice collar",26,6,(u,t)=>{float ang=u*MathF.Tau;float r=Front(t)<seam?0:Bore(seam,t)*1.12f;return mouth+dir*(Math.Min(seam,Front(t))*run)+(up*MathF.Cos(ang)+side*MathF.Sin(ang))*r+Sag((me+.5f)/6,t);},(u,t)=>Front(t)<seam?.001f:.055f+.03f*MathF.Abs(MathF.Sin(u*19)),ThreeGlacier(1,18,3,.55f),.6f,drop+.62f,0,0);
        }
        HcBurst(c,HcWorld(m),1.6f,3.4f,2);
        ThreeTurn(f,"First breath out",24,6,_=>hit+dir*.3f,_=>HcTurnTo(SZ,dir),(u,v,t)=>{float k=Math.Clamp((t-1.6f)/.42f,0,1);return ((.3f+1.5f*k*v)*(1+.18f*MathF.Cos(6*u*MathF.Tau)),1.7f*v*MathF.Sin(MathF.PI*.5f*k)*(1-.5f*v*k)-2.2f*k*k*k*v);},ThreeMatter(new("7fb8d8"),new("d8f3ff"),Colors.White,.62f,.4f,new(9,3),new(0,-3),.6f,0,.8f,.75f),1.6f,2.02f,0,.1f);
        if(s.Off)return 1.18f;
        // The second is a shot of solid ice sent down the hollow of the first.
        float Slug(float t)=>MathF.Pow(Math.Clamp((t-1.7f)/(second-1.7f),0,1),1.35f);
        var slug=f.Hub("Ice shot",mouth);
        ThreeMove(slug,t=>t<second?mouth+dir*(run*Slug(t)):hit+dir*(2.6f*(t-second))+SZ*(.9f*(t-second)-9f*(t-second)*(t-second)),t=>HcTurnTo(SX,dir)*new Basis(SX,t*16),t=>Ease(t,1.5f,1.7f)*(t>2.8f?.001f:1));
        On(ThreeSpun(f,"Shot body",mouth,SX,[(0,-.85f),(.2f,-.7f),(.3f,-.2f),(.27f,.2f),(.12f,.72f),(0,1.02f)],7,ThreeRime,Surface.Mint),slug);
        for(int i=0;i<3;i++){float a=i*MathF.Tau/3;var o=new Vector3(0,MathF.Cos(a),MathF.Sin(a));On(ThreeSlab(f,"Shot fin",mouth-SX*.5f,SX,o,[new(-.5f,.1f),new(-.62f,.5f),new(-.2f,.42f),new(.35f,.14f)],.07f,ThreeIce,Surface.Mint,.02f),slug);}
        HcWake(f,"Shot wake",u=>mouth+dir*(run*MathF.Pow(u,1.35f)),1.7f,second-1.7f,9,.5f,ThreeRime,ThreeIce);
        HcBurst(c,HcWorld(m),second,s.Improved?4.4f:3.2f,3);ThreeFlinch(c,m,second,.12f);
        Slivers(f,hit,dir,s.Improved?3f:2f,s.Improved?20:12,ThreeRime,second,.15f);
        if(s.Improved){
            for(int i=0;i<7;i++){float a=i*MathF.Tau/7;var o=up*MathF.Cos(a)+side*MathF.Sin(a);var way=(dir*.7f+o).Normalized();var spike=ThreeSlab(f,"Exit spike",hit+dir*.25f,way,way.Cross(cam),[new(0,-.13f),new(1.5f+.4f*(i%3),0),new(0,.13f)],.16f,i%2==0?ThreeRime:ThreeIce,Surface.Mint,.03f);
                spike.Path.AddRange([hit+dir*.25f,hit+dir*.25f,hit+dir*.7f+o*.9f-SZ*3.4f]);spike.PathAt.AddRange([0,.42f,.84f]);HcGrow(spike,second,.07f,2.96f,0);}}
        return 1.18f;
    }

    // ── Cold Spiral · heat taken by the turn ─────────────────────────────────
    float ThreeColdSpiral(Casting c)
    {
        c.Beats(.86f,1.24f,1.74f,3.08f);
        var f=DrillFloor(c,3.08f);var s=ThreeStudy!;var cam=HcCam(c);var chest=HcChest(c,c.Who.Id)+W(K9Dir(c))*.7f+SZ*.2f;int n=0;
        foreach(int m in c.Marks){
            float d=.06f*n++;var foot=HcFoot(c,m)+SZ*.04f;var body=HcChest(c,m);
            // A flat ribbon of blue ice climbs the foe in three turns like a stair, tightens on the blow, then unscrews into the ground.
            float Grip(float t)=>1.32f-.42f*Ease(t,1.46f+d,1.6f+d)+.5f*Ease(t,2.5f,2.9f);
            Vector3 Stair(float q,float t,float r){float a=q*MathF.Tau*3+t*(1.5f)+4*Ease(t,2.42f,3f);return foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(r*Grip(t)*(1-.22f*q))+SZ*(.08f+2.75f*q-3.4f*Ease(t,2.42f,3f));}
            float Climb(float t)=>Ease(t,.1f+d,1.2f+d);
            ThreeLoft(f,"Cold stair",6,64,(u,v,t)=>{float q=v*Climb(t);float w=(u-.5f)*2;float wide=.27f*Ease(q,0,.08f)*(1-.7f*Ease(q,.8f,1));return Stair(q,t,1+.1f*(1-w*w))+SZ*(wide*w*(1+.13f*MathF.Sin(q*83)));},
                ThreeMatter(new("0f3f86"),ThreeIce,ThreeRime,.96f,.34f,new(3,26),new(0,-.5f),.68f,.8f),.1f+d,3.02f,0,0);
            ThreeTube(f,"Stair rail",80,6,(u,t)=>{float q=u*Climb(t);return Stair(q,t,1.02f)+SZ*(.28f*Ease(q,0,.08f)*(1-.7f*Ease(q,.8f,1)));},(u,t)=>.03f+.025f*MathF.Abs(MathF.Sin(u*61)),ThreeMatter(ThreeIce,ThreeRime,Colors.White,1,.5f,new(2,40),new(0,2),.55f),.1f+d,3.02f,0,0);
            HcBurst(c,HcWorld(m),1.6f,2.7f,0);
            Slivers(f,body,SX+SZ*.5f,1.7f,9,ThreeRime,1.6f,.13f);
            if(s.Off)continue;
            // Heat: a coal of living warmth is wound up the stair, out of the top, and across to the wyrm.
            float lift=1.62f+d,go=1.98f+d,home=2.42f+d;var top=foot+SZ*3.3f;var over=HcLob(top,chest,1.5f);
            Vector3 Coal(float t){if(t<go){float q=Ease(t,lift,go);var w=Stair(q,t,.45f*(1-q)+.1f);return body.Lerp(w+SZ*.35f,Ease(t,lift,lift+.1f));}return over(Math.Clamp((t-go)/(home-go),0,1));}
            var coal=f.Hub("Taken heat",body);ThreeMove(coal,Coal,t=>new Basis(SZ,t*6),t=>Ease(t,lift-.06f,lift+.1f)*(1-.999f*Ease(t,home,home+.05f)));
            var core=On(ThreeSpun(f,"Coal",body,SZ,[(0,-.36f),(.26f,-.22f),(.36f,.02f),(.24f,.25f),(0,.38f)],6,ThreeEmberHeart,Surface.Mint),coal);core.Natural=true;
            for(int i=0;i<5;i++){float a=i*2.4f,z=1-2*(i+.5f)/5;var o=new Vector3(MathF.Cos(a)*MathF.Sqrt(1-z*z),MathF.Sin(a)*MathF.Sqrt(1-z*z),z);On(ThreeSlab(f,"Frost crust",body+o*.3f,o.Cross(SX+SZ*.3f),o.Cross(o.Cross(SX+SZ*.3f)),[new(-.2f,-.12f),new(.1f,-.2f),new(.22f,.06f),new(-.02f,.2f)],.07f,ThreeIce,Surface.Mint,.02f),coal).Natural=true;}
            for(int i=0;i<12;i++){float at=lift+.06f+(home-lift-.06f)*i/12;Brief(f.Light("Heat trail",Coal(at),.62f,ThreeEmberHeart,Surface.Corona,.75f),at,.3f,.6f).Natural=true;}
            Brief(f.Light("Heat home",chest+cam*.5f,2.4f,ThreeEmberHeart,Surface.Starburst,.85f),home,.24f).Natural=true;
        }
        return 1.24f;
    }
}
