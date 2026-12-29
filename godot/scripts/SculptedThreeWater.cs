using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Water Elemental. Water as a body with weight: each cast is one named shape of it.
public partial class Valley
{
    static readonly Color ThreeDeep=new("0b3a70"),ThreeSurge=new("35b4ea"),ThreeFoam=new("f2ffff"),ThreeScald=new("ffb27a"),ThreeSteam=new("dff0f2"),
        ThreeBasinStone=new("8d7f72"),ThreeBasinLip=new("d8c39a"),ThreeClear=new("bdf1ff"),ThreeAbyss=new("1b0f3f"),ThreeAbyssRim=new("8d6bff"),ThreeBurr=new("3a2433");

    static void ThreeCastsWater(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Water Elemental:1:Droplet"]=((v,c)=>v.ThreeDroplet(c),.06f,CastMode.Stand);
        t["catalog:Water Elemental:2:Rainfall"]=((v,c)=>v.ThreeRainfall(c),0,CastMode.Stand);
        t["catalog:Water Elemental:2:Tidal Wash"]=((v,c)=>v.ThreeTidalWash(c),0,CastMode.Stand);
        t["book:Etris"]=((v,c)=>v.ThreeBoilingPoint(c),0,CastMode.Stand);
        t["book:Rill"]=((v,c)=>v.ThreeDeepReservoir(c),0,CastMode.Stand);
        t["book:Soro"]=((v,c)=>v.ThreeRapidCurrent(c),0,CastMode.Stand);
        t["book:Liria"]=((v,c)=>v.ThreeClearIce(c),0,CastMode.Stand);
        t["book:Neru"]=((v,c)=>v.ThreeUndertowSpring(c),0,CastMode.Stand);
    }
    static ShaderMaterial ThreeFlood(float body=.86f,float gx=5,float gy=5,float fy=1.6f,float foaming=.66f,float edgeV=0,float edgeU=0)
        =>ThreeMatter(ThreeDeep,ThreeSurge,ThreeFoam,body,.3f,new(gx,gy),new(.2f,fy),foaming,edgeU,edgeV);
    // The line the party stands along, its middle, and the allies in order along it.
    (Vector3 Mid,Vector3 Along,int[] Order) ThreeRank(Casting c,int[] who)
    {
        var a=HcFoot(c,who[0]);var b=who.Select(m=>HcFoot(c,m)).MaxBy(p=>p.DistanceSquaredTo(a));
        var way=who.Length>1?(b-a).Normalized():SZ.Cross(HcCam(c));if(way.Dot(SZ.Cross(HcCam(c)))<0)way=-way;
        var order=who.OrderBy(m=>HcFoot(c,m).Dot(way)).ToArray();
        return ((HcFoot(c,order[0])+HcFoot(c,order[^1]))*.5f,way,order);
    }

    // ── Droplet · one heavy drop ─────────────────────────────────────────────
    float ThreeDroplet(Casting c)
    {
        c.Beats(.36f,.44f,0.86f,1.72f);
        var f=DrillFloor(c,1.72f);int m=c.Marks[0];bool miss=ThreeStudy!.Miss;
        var ahead=W(K9Dir(c));var home=HcFoot(c,c.Who.Id);var palm=home+ahead*1.7f+SZ*2.9f;var hit=HcChest(c,m)+SZ*.25f;
        // It is wrung out of the ground in three strings that climb to one point.
        for(int i=0;i<3;i++){
            float a=i*2.1f+.6f;var foot=palm+new Vector3(MathF.Cos(a)*1.25f,MathF.Sin(a)*1.25f,-palm.Z+.05f);
            ThreeTube(f,"Rising string",12,8,(u,t)=>{float tail=Ease(t,.2f,.42f);float k=Mathf.Lerp(tail,Ease(t,.0f,.2f),u);
                    return foot.Lerp(palm,k)+new Vector3(MathF.Cos(a+k*5),MathF.Sin(a+k*5),0)*(.55f*Crest(k));},
                (u,t)=>.1f*Crest(.06f+u*.9f),ThreeFlood(),.0f,.44f);
        }
        var fly=HcLob(palm,hit,1.5f);
        Vector3 Where(float t)=>t<.44f?palm+SZ*(.08f*MathF.Sin(t*22)):fly(Math.Clamp((t-.44f)/.28f,0,1));
        ThreeTurn(f,"Heavy drop",18,14,Where,t=>{var v=t<.45f?-SZ:Where(Math.Min(.719f,t+.01f))-Where(Math.Min(.719f,t+.01f)-.02f);return HcTurnTo(SZ,-v);},
            (u,v,t)=>{
                float R=.68f*Ease(t,.08f,.4f),stretch=1+1.1f*Ease(t,.46f,.6f),q=v*MathF.PI;
                float r=R*MathF.Sin(q)*(1-.42f*v)*(1+.06f*MathF.Sin(3*u*MathF.Tau+t*24)*(1-v));
                return (r,R*(-MathF.Cos(q)*.95f+1.25f*stretch*MathF.Pow(v,5)));
            },ThreeFlood(.8f,4,5,2.4f,.72f),.08f,.735f,0,0);
        Brief(f.Light("Inner light",palm,1.5f,ThreeSurge,Surface.Corona,.5f),.18f,.3f);
        // The crown: a wall thrown up in nine points that lean out and break off as beads.
        var foot1=HcFoot(c,m)+SZ*.04f;
        ThreeTurn(f,"Crown",45,6,_=>foot1,_=>Basis.Identity,(u,v,t)=>{
                float k=Math.Clamp((t-.72f)/.46f,0,1),tall=1.55f*MathF.Sin(MathF.PI*MathF.Pow(k,.7f));
                float point=.72f+.42f*MathF.Pow(.5f+.5f*MathF.Cos(9*u*MathF.Tau),2);
                return (.45f+1.15f*MathF.Pow(k,.6f)+.55f*v*v*k,Math.Max(.01f,tall*point)*v);
            },ThreeFlood(.78f,18,2.5f,-1.4f,.62f,.7f),.72f,1.18f,0,.1f);
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var bead=f.Ovoid("Crown bead",foot1,SZ,.26f+.07f*(i%3),.3f+.07f*(i%2),ThreeSurge,Surface.Mint);
            Arc(bead,foot1+r*1.35f+SZ*1.35f,foot1+r*(2.1f+.35f*(i%3))+SZ*.08f,.55f+.12f*(i%4));Brief(bead,.86f+.01f*i,.42f);bead.FadeOut=.05f;
        }
        HcBurst(c,HcWorld(m),.72f,2.6f,0);
        Brief(f.Floor("Wet ring",foot1+SZ*.05f,4.4f,ThreeSurge,Surface.Wave,.8f),.72f,.5f,.25f);
        // Some of it clings. Resisted, it simply runs off.
        float gone=miss?1.18f:1.64f;
        ThreeTurn(f,"Clinging film",22,8,_=>foot1,_=>Basis.Identity,(u,v,t)=>{
                float grip=Ease(t,.76f,.92f),slip=miss?Ease(t,.92f,1.16f):Ease(t,1.42f,1.64f);
                float sag=.07f*MathF.Sin(5*u*MathF.Tau+t*4)+.1f*MathF.Sin(v*9-t*7);
                return ((.66f+.26f*(1-v)+sag)*(.6f+.4f*grip)+slip*.7f*(1-v),(1.35f+.16f*MathF.Sin(4*u*MathF.Tau))*v*grip*(1-.96f*slip));
            },ThreeFlood(.42f,7,4,.7f,.8f),.76f,gone,.06f,.14f);
        if(miss)ThreeShrug(f,c,m,.98f,1.7f);
        return .5f;
    }

    // ── Rainfall · the low cloud ─────────────────────────────────────────────
    float ThreeRainfall(Casting c)
    {
        c.Beats(.62f,.78f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var (mid,along,order)=ThreeRank(c,c.Marks);var deep=SZ.Cross(along);
        float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.1f;var sky=mid+SZ*3.75f+HcCam(c)*.5f;
        // Twenty one billows on one flat keel, big in the middle and small at the ends. They roll in one behind
        // another, press together into a bank, let their rain go, and are blown on in the same order.
        for(int i=0;i<21;i++){
            float a=(i*.618034f)%1f*2-1,row=(i%3-1)*.52f,big=(1.16f-.52f*a*a)*(.82f+.16f*(i*7%4));float lift=(1-a*a)*(.34f+.3f*(i%3==1?1:0));int me=i;float seed=i*1.7f;
            var seat=sky+along*(a*half)+deep*(row*1.25f)+SZ*(lift+.1f*(i%2));float late=.05f*(i%5)+.12f*(1-a)*.5f;
            ThreeLoft(f,"Billow",30,18,(u,v,t)=>{
                float p=u*MathF.Tau,q=(v-.5f)*MathF.PI,k=Ease(t,.02f+late,.44f+late),spent=Ease(t,.95f,1.75f),gust=MathF.Pow(Ease(t,1.6f+late,2.14f+late*.5f),1.8f);
                float knob=1+.11f*MathF.Sin(p*3+seed+t*.8f)*MathF.Cos(q*3+seed)*MathF.Cos(q);
                float r=big*knob*(1-.26f*spent),z=MathF.Sin(q);z=z<0?z*.34f:z*.92f;
                return seat-along*(9.5f*(1-k))-along*(17f*gust)+SZ*(.35f*spent+.05f*MathF.Sin(t*2+seed))+new Vector3(MathF.Cos(p)*MathF.Cos(q),MathF.Sin(p)*MathF.Cos(q),0)*r+SZ*(z*r);
            },ThreeMatter(new("22405c"),new("6f93ab"),new("a9cbd6"),1,.05f,new(7,5),new(.14f,.05f),.8f,0,.2f,wet:0),.02f,2.26f,0,0);
            // Vapour spills over the seams, so the lobes read as one soft bank.
            for(int j=0;j<2;j++){int side=j;ThreeLoft(f,"Seam vapour",12,8,(u,v,t)=>{
                float p=u*MathF.Tau,q=(v-.5f)*MathF.PI,k=Ease(t,.02f+late,.44f+late),spent=Ease(t,.95f,1.75f),gust=MathF.Pow(Ease(t,1.6f+late,2.14f+late*.5f),1.8f);
                float r=big*(1.02f+.1f*side)*(1-.22f*spent)*(1+.1f*MathF.Sin(p*3+seed-t*1.3f));
                return seat+along*(big*(side==0?.62f:-.55f))+HcCam(c)*(big*.42f)-along*(9.5f*(1-k))-along*(17f*gust)+SZ*(.35f*spent-.12f*side)+new Vector3(MathF.Cos(p)*MathF.Cos(q),MathF.Sin(p)*MathF.Cos(q),MathF.Sin(q)*.72f)*r;
            },ThreeMatter(new("3f6480"),new("86a9bd"),new("bcdbe2"),.55f,.03f,new(4,3),new(.2f,.1f),.7f,soft:1,wet:0),.02f,2.26f,.12f,.1f);}
        }
        // Slow light moves about inside it while it works.
        for(int i=0;i<5;i++)Brief(f.Light("Inner light",sky+along*((i*37%5-2)*.42f*half)+HcCam(c)*1.05f-SZ*.1f,1.5f+.3f*(i%2),i%2==0?ThreeSurge:new Color("84f2c8"),Surface.Corona,.55f),.5f+.21f*i,.42f,.5f);
        for(int k=0;k<order.Length;k++){
            int m=order[k];var foot=HcFoot(c,m)+SZ*.05f;
            for(int i=0;i<13;i++){
                float a=i*2.4f,r=.25f+.95f*MathF.Sqrt((i+.5f)/13);var at=foot+along*(r*MathF.Cos(a))+deep*(r*MathF.Sin(a)*.8f);
                for(int wave=0;wave<2;wave++){
                    float go=.76f+.055f*i+.44f*wave+.03f*k;
                    var drop=f.Ovoid("Rain",at+SZ*3.7f,SZ,.13f,.72f,i%3==0?ThreeFoam:ThreeSurge,Surface.Mint);
                    drop.Path.AddRange([at+SZ*3.2f,at+SZ*.18f]);Brief(drop,go,.25f);drop.FadeOut=.02f;drop.Lavish=wave==1&&i%2==0;
                    var ring=Brief(f.Floor("Rain ring",at+SZ*.03f,.9f,ThreeFoam,Surface.Wave,.6f),go+.24f,.3f,.2f);ring.Lavish=i%2==1;
                }
            }
            // What falls gathers under them as a bright shallow pool, and its rim stands up as it is drunk in.
            ThreeTurn(f,"Drunk pool",26,5,_=>foot,_=>Basis.Identity,(u,v,t)=>{
                float g=Ease(t,.86f,1.3f),up=Ease(t,1.42f,1.86f);
                return (1.35f*g*(.2f+.8f*v)*(1-.55f*up),.05f+.03f*MathF.Sin(v*14-t*16)+up*2.1f*v*v);
            },ThreeMatter(new("1f8f86"),new("84f2c8"),ThreeFoam,.6f,.35f,new(6,5),new(0,-1.2f),.78f,0,.5f),.86f,1.98f,.05f,.18f);
        }
        return .78f;
    }

    // ── Tidal Wash · a tide line ─────────────────────────────────────────────
    float ThreeTidalWash(Casting c)
    {
        c.Beats(.5f,.66f,1.2f,2.36f);
        var f=DrillFloor(c,2.36f);var (mid,along,order)=ThreeRank(c,c.Marks);var side=SZ.Cross(along);
        float reach=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+2.7f;var from=mid-along*reach;
        float Front(float t)=>2*reach*(.06f*Ease(t,.05f,.5f)+.94f*MathF.Pow(Math.Clamp((t-.5f)/1.06f,0,1),1.12f));
        float Tall(float t)=>2.15f*Ease(t,.08f,.52f)*(1-Ease(t,1.5f,1.94f));
        float Pass(int m)=>Enumerable.Range(0,110).Select(i=>.5f+i*.01f).First(t=>Front(t)>=(HcFoot(c,m)-from).Dot(along)||t>1.58f);
        // Back slope, crest and a lip that hangs over ahead of it, in one skin.
        ThreeLoft(f,"Tide",20,16,(u,v,t)=>{
            float h=Tall(t),w=(u-.5f)*2,edge=1-MathF.Pow(MathF.Abs(w),4)*.75f;
            float x,z;if(v<.62f){float q=v/.62f;x=-2.1f*(1-q);z=MathF.Pow(q,1.8f);}
            else{float q=(v-.62f)/.38f,a=q*2.7f;x=.52f*MathF.Sin(a)+.1f*q;z=1-.36f*(1-MathF.Cos(a));}
            h*=edge*(1+.06f*MathF.Sin(w*7+t*9));
            return from+along*(Front(t)+x*(.55f+.3f*h)-.35f*w*w)+side*(w*2.05f)+SZ*(.03f+z*h);
        },ThreeFlood(.82f,5,9,-3.2f,.6f,.85f,.3f),.06f,1.98f,.1f,.1f);
        for(int i=0;i<12;i++){
            float t0=.52f+.085f*i;var at=from+along*Front(t0)+side*(((i*37)%10-4.5f)*.38f)+SZ*.09f;
            Brief(f.Light("Spume",at,1.15f,ThreeFoam,Surface.Smoke,.55f),t0,.6f,.4f).Travel=SZ*.4f;
        }
        for(int k=0;k<order.Length;k++){
            int m=order[k];float hit=Pass(m);var body=HcChest(c,m);
            // Three burrs of filth let go of each ally, ride the crest and go down with it.
            for(int i=0;i<3;i++){
                float off=(i-1)*.62f;var start=body+side*(off*.8f)+SZ*(.3f*(i%2)-.1f)+HcCam(c)*.5f;var burr=f.Hub("Burr",start);int me=i;
                ThreeMove(burr,t=>{
                        if(t<hit)return start;float g=Ease(t,hit,hit+.12f);
                        var ride=from+along*(Front(t)+.1f-.3f*me)+side*(off*1.5f)+SZ*(Tall(t)*1.02f+.12f*MathF.Sin(t*17+me)-.25f*Ease(t,1.6f,1.95f));
                        return start.Lerp(ride,g);},
                    t=>new Basis(new Vector3(.3f,.8f,.5f).Normalized(),me*2+(t<hit?0:9*(t-hit))),t=>Ease(t,.1f+.05f*me,.36f+.05f*me)*(1-Ease(t,1.78f,1.95f)));
                On(f.Ovoid("Burr core",start,SZ,.34f,.34f,ThreeBurr,Surface.Bark),burr);
                for(int j=0;j<7;j++){float a=j*2.4f,z=1-2*(j+.5f)/7;var d=new Vector3(MathF.Cos(a)*MathF.Sqrt(1-z*z),MathF.Sin(a)*MathF.Sqrt(1-z*z),z);
                    On(f.Limb("Burr hook",start+d*.12f,start+d*.42f,.13f,j%3==0?ThreeVenom:ThreeBurr,Surface.Bark,kind:Shape.Cone),burr);}
            }
            ThreeLifted(f,c,m,"poison",hit);
            Brief(f.Floor("Washed",HcFoot(c,m)+SZ*.07f,3.4f,ThreeFoam,Surface.Wave,.7f),hit,.5f,.3f);
        }
        return .66f;
    }

    // ── Boiling Point · hot spring and steam ─────────────────────────────────
    float ThreeBoilingPoint(Casting c)
    {
        c.Beats(.72f,1.05f,1.74f,3f);
        var f=DrillFloor(c,3f);var s=ThreeStudy!;var cam=HcCam(c);
        int k=0;
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m)+SZ*.04f;float d=.07f*k++;
            // A pan of rust red stones, no two set alike.
            for(int i=0;i<9;i++){
                float a=i*MathF.Tau/9+.2f;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var at=foot+r*(1.42f+.08f*(i%3));
                var stone=f.Add("Pan stone",Shape.BevelBlock,at+SZ*.12f,.72f+.12f*(i%3),.42f+.1f*(i%2),i%3==0?new Color("c46b43"):new Color("8b5a4a"),Surface.Masonry,new(0,(i%2)*9-4,Mathf.RadToDeg(a)+90));
                stone.Path.AddRange([at-SZ*.6f,at+SZ*.12f,at+SZ*.12f,at-SZ*.7f]);stone.PathAt.AddRange([0,.24f,2.28f,2.62f]);HcSpan(stone,.05f+d+.02f*i,2.9f);
            }
            ThreeTurn(f,"Boil",24,9,_=>foot,_=>Basis.Identity,(u,v,t)=>{
                float g=Ease(t,.2f+d,.6f+d)*(1-Ease(t,2.3f,2.66f)),heat=Ease(t,.6f,1.2f)*(1-Ease(t,1.9f,2.3f));
                float blob=MathF.Max(0,MathF.Sin(u*MathF.Tau*3+t*13+v*5))*MathF.Max(0,MathF.Sin(v*11-t*9));
                return (1.34f*v*g,.1f+.36f*heat*blob*(1-v*v));
            },ThreeMatter(new("a8432a"),ThreeScald,new("fff4dc"),.85f,.35f,new(8,6),new(.3f,1.4f),.62f,0,.5f),.2f+d,2.68f,.08f,.1f);
            // Steam climbs around the ally in one slow twist, wide at the shoulders, open at the top.
            ThreeTurn(f,"Steam",26,16,_=>foot,_=>Basis.Identity,(u,v,t)=>{
                float up=Ease(t,.95f+d,1.5f+d),off=Ease(t,1.75f,2.3f);
                float w=.85f+.45f*MathF.Sin(v*3.1f)+.17f*MathF.Sin(3*u*MathF.Tau+v*7-t*7)+.1f*MathF.Sin(5*u*MathF.Tau-v*9);
                return (w*(1+.5f*off*v),(.15f+3.1f*v)*up+1.2f*off*v);
            },ThreeMatter(new("cfdcdf"),ThreeSteam,Colors.White,.62f,.35f,new(9,4),new(.25f,2.1f),.6f,0,.9f,.7f,1),.95f+d,2.3f,.12f,.45f);
            // Poison beads are drawn out of the body, wound up in the steam, and burst at the top of it.
            for(int i=0;i<6;i++){
                float a0=i*1.05f,go=1.1f+d+.07f*i,over=go+.52f;var from=HcChest(c,m);
                Vector3 Rise(float t){float u=Ease(t,go,over);float a=a0+5.5f*u;return from.Lerp(foot+SZ*3.05f,u)+(new Vector3(MathF.Cos(a),MathF.Sin(a),0))*(.3f+.8f*Crest(.15f+u*.7f));}
                var bead=f.Hub("Venom bead",from);ThreeMove(bead,Rise,null,t=>ThreeHeld(t,go-.08f,go+.08f,over,over+.05f));
                On(f.Ovoid("Bead",from,SZ,.31f,.37f,ThreeVenom,Surface.Mint),bead);On(f.Ovoid("Bead heart",from+cam*.1f,SZ,.15f,.18f,ThreeBurr,Surface.Mint),bead);
                var pop=Rise(over);Brief(f.Light("Bead burst",pop,.95f,ThreeVenom,Surface.Starburst,.8f),over,.17f);
            }
            ThreeLifted(f,c,m,"poison",1.2f+d,s.Improved?-.75f:0);
            if(s.Improved)ThreeLifted(f,c,m,"healblock",1.34f+d,.75f);
            if(s.Off)continue;
            // The excess condenses: beads run together over a clear cap and it holds as a shield.
            ThreeTurn(f,"Condensed shell",26,10,_=>foot,_=>Basis.Identity,(u,v,t)=>{
                float g=Ease(t,1.92f+d,2.2f+d)*(1-Ease(t,2.68f,2.92f)),q=v*MathF.PI*.5f;return (1.25f*MathF.Cos(q)*(.85f+.15f*g),2.75f*MathF.Sin(q)*g);
            },ThreeMatter(new("3d7f93"),ThreeClear,ThreeFoam,.16f,.3f,new(12,9),new(0,-.35f),.74f),1.92f+d,2.92f,.08f,.16f);
            for(int i=0;i<14;i++){
                float z=(i+.5f)/14,a=i*2.4f;var at=foot+new Vector3(MathF.Cos(a)*1.27f*MathF.Sqrt(1-z*z),MathF.Sin(a)*1.27f*MathF.Sqrt(1-z*z),2.75f*z);float born=1.86f+d+.014f*i;
                var bead=f.Ovoid("Condensed bead",at,at-foot,.17f+.05f*(i%3),.11f,ThreeFoam,Surface.Mint);
                bead.Path.AddRange([at,at,new Vector3(at.X,at.Y,-.3f)]);bead.PathAt.AddRange([0,2.66f-born,2.9f-born]);HcGrow(bead,born,.1f,2.92f,.02f);
            }
        }
        return 1.05f;
    }

    // ── Deep Reservoir · two basins ──────────────────────────────────────────
    float ThreeDeepReservoir(Casting c)
    {
        c.Beats(.86f,1.28f,1.74f,3.1f);
        var f=DrillFloor(c,3.1f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);bool spill=!s.Off&&s.Pick>=0;
        // A carved bowl, thick at the lip, on a short boss. Level is how full it stands, tip how far it has rolled.
        void Bowl(int who,float rise,float full,float pour,float away,float size,float strength)
        {
            var seat=HcCrown(c,who)+SZ*1.55f;var x=SZ.Cross(cam);
            // Up out of the ground behind them, over their head, and back down the same way.
            Vector3 Seat0(float t){float u=Ease(t,rise,rise+.42f)*(1-Ease(t,away,away+.4f));return seat+(-cam*1.7f-SZ*(seat.Z+1.1f))*(1-u)-cam*(.9f*Crest(u));}
            Basis Tip(float t)=>new Basis(x,.95f*Ease(t,pour-.2f,pour+.06f)*(1-Ease(t,pour+.34f,pour+.6f)));
            float Grow(float t)=>size;
            ThreeTurn(f,"Basin",30,14,Seat0,Tip,(u,v,t)=>{
                float g=Grow(t),flute=1+.035f*MathF.Cos(u*MathF.Tau*12);
                if(v<.62f){float q=v/.62f;return (g*(.22f+1.1f*MathF.Pow(MathF.Sin(q*1.57f),.8f))*flute,g*(-.62f+.95f*q*q));}
                float w=(v-.62f)/.38f;return w<.35f?(g*(1.32f+.1f*MathF.Sin(w*9)),g*(.33f+.12f*w/.35f)):(g*Mathf.Lerp(1.2f,.05f,(w-.35f)/.65f),g*(.42f-.6f*MathF.Sin((w-.35f)/.65f*1.57f)));
            },ThreeMatter(new("1c4a63"),new("5fa8b8"),new("d9fff6"),1,.16f,new(14,7),new(.1f,-.35f),.72f),rise,away+.42f,0,0);
            // Gold on the lip, and river pearls let into the belly that light as the level passes them.
            var trim=f.Hub("Basin trim",seat);ThreeMove(trim,Seat0,Tip,t=>t<away+.4f?1:.001f);
            for(int i=0;i<20;i++){float a0=i*MathF.Tau/20,a1=(i+1)*MathF.Tau/20;Vector3 P(float a)=>seat+(new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.36f+SZ*.42f)*size;
                On(f.Limb("Gold lip",P(a0),P(a1),.17f*size,LionGold,Surface.Bronze),trim).Natural=true;}
            for(int i=0;i<10;i++){float a=(i+.5f)*MathF.Tau/10;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var at=seat+(o*1.22f-SZ*.02f)*size;
                On(f.Ovoid("Pearl",at,o,.26f*size,.15f*size,ThreeClear,Surface.Mint),trim).Natural=true;
                Late(On(f.Light("Pearl light",at+o*(.12f*size),.62f*size,ThreeSurge,Surface.Corona,.8f),trim),rise+.3f+.03f*i);}
            ThreeTurn(f,"Basin water",26,6,Seat0,Tip,(u,v,t)=>{
                float g=Grow(t),lvl=Ease(t,rise+.18f,full)*(1-Ease(t,pour,pour+.42f));
                return (g*(.35f+.85f*lvl)*v,g*(-.2f+.6f*lvl+.045f*MathF.Sin(v*10-t*15)));
            },ThreeFlood(.92f,5,5,1.1f,.7f,.35f),rise+.18f,Math.Min(away,pour+.46f),.05f,.08f);
            // The pour: one thick rope from the lip that thins as the bowl empties, and breaks over the shoulders.
            Vector3 Lip(float t)=>Seat0(t)+Tip(t)*(cam*(1.28f*size))+SZ*(.3f*size);
            var head=HcChest(c,who)+SZ*.5f;
            ThreeTube(f,"Pour",14,12,(u,t)=>{float a=Ease(t,pour+.28f,pour+.5f),b=Ease(t,pour-.06f,pour+.1f);float q=Mathf.Lerp(a,b,u);
                    var p=Lip(t);return p.Lerp(head,q)+cam*(.42f*Crest(q))+SZ*(.2f*Crest(q));},
                (u,t)=>strength*(.27f-.1f*u+.03f*MathF.Sin(u*16-t*30))*(1-.5f*Ease(t,pour+.2f,pour+.5f)),ThreeFlood(.88f,4,9,-4.5f,.6f),pour-.06f,pour+.5f,0,.05f);
            ThreeTurn(f,"Shoulder splash",30,5,_=>head,_=>Basis.Identity,(u,v,t)=>{
                float q=Math.Clamp((t-pour-.08f)/.5f,0,1);return (.3f+(.6f+1.15f*q)*v,.42f*MathF.Sin(v*2.6f)*(1-q)*(1+.3f*MathF.Cos(7*u*MathF.Tau))-1.7f*q*v*v);
            },ThreeFlood(.7f,14,3,-2,.6f,.7f),pour+.08f,pour+.58f,0,.16f);
            Brief(f.Floor("Poured ring",HcFoot(c,who)+SZ*.07f,3.6f*size,ThreeSurge,Surface.Wave,.8f),pour+.14f,.55f,.3f);
        }
        Bowl(m,.08f,.95f,1.5f,2.3f,1,1);
        // Fed from the elemental's own body: a long stream arches up and keeps the bowl rising.
        var well=HcChest(c,c.Who.Id)+SZ*.4f;var top=HcCrown(c,m)+SZ*1.75f;
        if(well.DistanceTo(top)<1.4f)well+=cam*1.2f;
        ThreeTube(f,"Feed",18,10,(u,t)=>{float q=Mathf.Lerp(Ease(t,.86f,1.16f),Ease(t,.24f,.5f),u);return well.Lerp(top,q)+SZ*(1.5f*Crest(q));},
            (u,t)=>.17f+.04f*MathF.Sin(u*18-t*26),ThreeFlood(.88f,4,9,-4,.62f),.24f,1.16f,0,.05f);
        if(spill){
            var a=HcCrown(c,m)+SZ*1.85f;var b=HcCrown(c,s.Pick)+SZ*1.75f;
            ThreeTube(f,"Overflow",20,10,(u,t)=>{float q=Mathf.Lerp(Ease(t,2.0f,2.22f),Ease(t,1.62f,1.88f),u);return a.Lerp(b,q)+SZ*(1.35f*Crest(q));},
                (u,t)=>.2f+.04f*MathF.Sin(u*18-t*26),ThreeFlood(.88f,4,9,-4,.6f),1.62f,2.22f,0,.05f);
            Bowl(s.Pick,1.36f,2.02f,2.16f,2.68f,.72f,.8f);
        }
        return 1.28f;
    }

    // ── Rapid Current · the running brook ────────────────────────────────────
    float ThreeRapidCurrent(Casting c)
    {
        c.Beats(.58f,.94f,1.74f,2.86f);
        var f=DrillFloor(c,2.86f);var s=ThreeStudy!;var (mid,along,order)=ThreeRank(c,c.Marks);var side=SZ.Cross(along);
        float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+2.6f;
        // Through every pair of feet: the bed bends to each ally in turn.
        Vector3 Bed(float u){
            var p=mid+along*Mathf.Lerp(-half,half,u);float sum=0,w=0;
            foreach(int m in order){var q=HcFoot(c,m);float d=(p-q).Dot(along);float k=MathF.Exp(-d*d*.55f);sum+=k*(q-mid).Dot(side);w+=k;}
            return p+side*(sum/Math.Max(.25f,w)+.28f*MathF.Sin(u*9))+SZ*.05f;}
        float Head(float t)=>Ease(t,.1f,1.25f);float Tail(float t)=>Ease(t,1.62f,2.5f);
        ThreeLoft(f,"Brook",12,46,(u,v,t)=>{
            float q=Mathf.Lerp(Tail(t),Head(t),v);var p=Bed(q);var way=(Bed(Math.Min(1,q+.02f))-Bed(Math.Max(0,q-.02f))).Normalized();var across=SZ.Cross(way);
            float w=(u-.5f)*2,wide=.92f*MathF.Pow(Crest(.03f+.94f*v),.3f);
            float chop=.13f*MathF.Sin(q*44-t*26+w*2)+.08f*MathF.Sin(q*71-t*37);
            return p+across*(w*wide)+SZ*(.3f*(1-w*w)*(.7f+chop*2)+.42f*MathF.Exp(-MathF.Pow((1-v)*9,2))*(1-w*w));
        },ThreeMatter(new("0e5f5a"),new("52e3c2"),ThreeFoam,.84f,.3f,new(5,26),new(0,-7),.6f,.6f),.1f,2.52f,.06f,.12f);
        // Stones it has rolled bare, so the speed has something to break against.
        for(int i=0;i<9;i++){
            float q=.1f+.095f*i;var at=Bed(q)+side*((i%2==0?1:-1)*(1.02f+.1f*(i%3)));
            var pebble=f.Ovoid("Brook stone",at+SZ*.08f,new Vector3(.4f,.7f,.2f),.42f+.12f*(i%3),.62f+.1f*(i%2),i%2==0?ThreeBasinStone:new Color("6a7a78"),Surface.Masonry);
            float born=.16f+.11f*i;pebble.Path.AddRange([at-SZ*.6f,at+SZ*.08f,at+SZ*.08f,at-SZ*.8f]);pebble.PathAt.AddRange([0,.16f,2.44f-born,2.72f-born]);HcSpan(pebble,born,2.74f,.01f);
        }
        for(int k=0;k<order.Length;k++){
            int m=order[k];var foot=HcFoot(c,m)+SZ*.1f;float reach=.45f+.3f*k;bool over=!s.Off&&m!=s.Pick;
            Brief(f.Floor("Step ring",foot+SZ*.2f,2.7f,ThreeFoam,Surface.Wave,.75f),reach,.5f,.3f);
            if(!over)continue;
            // Uninjured feet are lifted: two curling wings of current stand up from the heels.
            foreach(int e in new[]{-1,1})for(int j=0;j<2;j++){
                float t0=1.5f+.05f*k+.05f*j;int me=j;var root=foot+along*(-.12f-.1f*j)+side*(.42f*e);
                ThreeLoft(f,"Heel wing",6,10,(u,v,t)=>{
                    float g=Ease(t,t0,t0+.2f)*(1-Ease(t,2.3f,2.62f)),a=v*(1.9f-.3f*me);float w=.34f*Crest(.1f+.85f*v)*(1-.25f*me);
                    float beat=.16f*MathF.Sin(t*19+me);
                    return root+(along*(-(1.15f-.2f*me)*MathF.Sin(a)*1.1f)+SZ*((1.55f-.55f*me)*(1-MathF.Cos(a))*.75f+(u-.5f)*w*2)+side*(e*(.35f+beat)*v))*g;
                },ThreeMatter(new("0e7f86"),new("8ff7e2"),ThreeFoam,.8f,.35f,new(3,8),new(0,-4),.62f,.4f,.5f),t0,2.64f,0,.08f);
            }
        }
        return .94f;
    }

    // ── Clear Ice · the keyed arch ───────────────────────────────────────────
    float ThreeClearIce(Casting c)
    {
        c.Beats(.78f,1.24f,1.74f,3.14f);
        var f=DrillFloor(c,3.14f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);
        var foot=HcFoot(c,m)+SZ*.05f;var over=HcCrown(c,m)+SZ*1.7f;
        // A round melt drop hangs over the ally and lets go in one sheet: the heal.
        ThreeTurn(f,"Melt drop",22,14,_=>over,_=>Basis.Identity,(u,v,t)=>{
            float R=.78f*Ease(t,.12f,.78f),q=v*MathF.PI,fall=Ease(t,1.34f,1.6f);
            return (R*MathF.Sin(q)*(1-.35f*v)*(1+.05f*MathF.Sin(4*u*MathF.Tau+t*9)),R*(-MathF.Cos(q)+.7f*MathF.Pow(v,4))-(3.1f*(1-v*.8f))*fall);
        },ThreeMatter(new("2c7fa6"),ThreeClear,Colors.White,.62f,.35f,new(4,5),new(0,1),.76f),.12f,1.66f,0,.06f);
        ThreeTurn(f,"Heal bell",28,9,_=>foot,_=>Basis.Identity,(u,v,t)=>{
            float q=Math.Clamp((t-1.5f)/.5f,0,1);return ((.5f+1.35f*q)*(.25f+.75f*MathF.Sin(v*1.57f)),2.5f*(1-v)*(1-q)+.12f*MathF.Sin(9*u*MathF.Tau)*v*(1-q));
        },ThreeMatter(new("3f9ec2"),ThreeClear,Colors.White,.5f,.35f,new(9,4),new(0,2),.66f,0,.7f),1.5f,2.02f,.04f,.2f);
        if(s.Off)return 1.24f;
        // The overflow runs both ways along the ground and freezes upward, block by block, until the key drops in.
        var (mid,along,order)=ThreeRank(c,s.Allies);var side=SZ.Cross(along);
        float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.45f,tall=4.6f;
        var base0=mid-cam*1.1f;
        Vector3 Curve(float a)=>base0+along*(half*MathF.Cos(a))+SZ*(tall*MathF.Sin(a));
        foreach(int e in new[]{-1,1})
            ThreeTube(f,"Runnel",12,8,(u,t)=>{float q=Mathf.Lerp(Ease(t,1.8f,2.05f),Ease(t,1.58f,1.78f),u);return foot.Lerp(base0+along*(half*e),q)+SZ*.12f;},(u,t)=>.16f,ThreeFlood(.85f,4,8,-4,.6f),1.58f,2.05f);
        const int blocks=13;
        for(int i=0;i<blocks;i++){
            float a0=MathF.PI*i/blocks,a1=MathF.PI*(i+1)/blocks;int rank=Math.Min(i,blocks-1-i);bool key=rank==blocks/2;
            float born=key?2.12f:1.72f+.065f*rank;var p=Curve((a0+a1)*.5f);var tangent=(Curve(a1)-Curve(a0));var q0=p;
            float size=tangent.Length()*.96f;
            var block=f.Hub("Ice block",p);
            ThreeMove(block,t=>q0+SZ*((key?1.9f:.0f)*(1-Ease(t,born,born+.12f))-6.6f*MathF.Pow(Ease(t,2.62f+.02f*rank,3.04f),2)),null,t=>Ease(t,born,born+.1f));
            float ang=Mathf.RadToDeg(MathF.Atan2(along.Y,along.X));
            float tilt=Mathf.RadToDeg(MathF.Atan2(tangent.Z,tangent.Dot(along)));
            var body=On(f.Add("Voussoir",Shape.BevelBlock,p,size,key?1.02f:.74f,key?new Color("eafcff"):i%2==0?new Color("8fdcf2"):new Color("6fc4e6"),Surface.Ivory,new(0,-tilt,ang)),block);body.Natural=true;
            var vein=On(f.Limb("Frozen vein",p-tangent.Normalized()*(size*.3f)+cam*.42f,p+tangent.Normalized()*(size*.24f)+cam*.42f+SZ*.12f,.07f,Colors.White,Surface.Mint),block);vein.Natural=true;
        }
        var crown=Curve(MathF.PI*.5f);
        Brief(f.Light("Keyed",crown+cam*.5f,3.4f,ThreeClear,Surface.Starburst,.9f),2.22f,.26f);
        Slivers(f,crown,along,2.1f,12,ThreeClear,2.23f,.13f);
        foreach(int a in s.Allies){
            // Each ally stands behind a clear pane let down from the arch.
            var pane=HcFoot(c,a)+cam*1.1f+SZ*1.35f;var x=SZ.Cross(cam);
            ThreeLoft(f,"Pane",8,8,(u,v,t)=>{float g=Ease(t,2.24f,2.46f);float w=(u-.5f)*2;return pane+x*(w*.98f)+SZ*(1.35f-2.6f*v*g-3.2f*Ease(t,2.74f,3.02f))+cam*(.24f*(1-w*w));},
                ThreeMatter(new("5fb6d6"),ThreeClear,Colors.White,.3f,.3f,new(5,7),Vector2.Zero,.72f,.8f,.6f),2.24f,3.04f,.05f,.16f);
        }
        return 1.24f;
    }

    // ── Undertow Spring · the dark well ──────────────────────────────────────
    float ThreeUndertowSpring(Casting c)
    {
        c.Beats(.8f,1.3f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);var foot=HcFoot(c,m)+SZ*.05f;
        ThreeLifted(f,c,m,"brand",1.62f,.62f);
        // The undertow first: a black mouth turning inward, with three pale arms drawn down it.
        ThreeTurn(f,"Mouth",40,12,_=>foot,_=>Basis.Identity,(u,v,t)=>{
            float g=Ease(t,.1f,.7f)*(1-Ease(t,2.3f,2.72f)),turn=u*MathF.Tau+v*2.4f-t*7;
            float arm=MathF.Pow(.5f+.5f*MathF.Cos(3*turn),3);return (1.95f*v*g,.06f+.34f*arm*v*v*g+.22f*MathF.Exp(-MathF.Pow((v-.93f)*9,2))*g);
        },ThreeMatter(ThreeAbyss,ThreeAbyssRim,new("b9a6ff"),.97f,.34f,new(12,7),new(-1.6f,2.6f),.86f,0,.2f),.1f,2.74f,.06f,.1f);
        if(!s.Off){
            // Endure comes first, while they are still under: a held breath closes round the ally.
            var chest=HcChest(c,m)+SZ*.12f;float last=s.Improved?2.44f:3f;
            ThreeTurn(f,"Held breath",26,14,_=>chest,_=>Basis.Identity,(u,v,t)=>{
                float g=Ease(t,.86f,1.16f),q=v*MathF.PI;float b=(s.Improved?1:1-.72f*Ease(t,2.72f,3f))+.035f*MathF.Sin(3*u*MathF.Tau+t*8)+.12f*MathF.Exp(-MathF.Pow((t-1.62f)*9,2));
                return (1.22f*MathF.Sin(q)*g*b,-1.52f*MathF.Cos(q)*g*b);
            },ThreeMatter(new("4c3aa8"),new("d8ccff"),Colors.White,.12f,.32f,new(5,5),new(.4f,.5f),.8f),.86f,last,.04f,.12f);
            for(int i=0;i<8;i++){float a=i*2.4f;var from=foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.5f;
                var bubble=f.Ovoid("Breath bubble",from,SZ,.18f+.05f*(i%3),.18f+.05f*(i%3),new Color("cfc4ff"),Surface.Mint);Arc(bubble,from,chest+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.05f,.5f);Brief(bubble,.7f+.03f*i,.34f);}
            if(s.Improved){
                // The fatal blow falls on the breath instead. It bursts, and the ally is thrown forward in the order.
                var at=chest+cam*1.1f+SZ*.3f;
                foreach(int e in new[]{-1,1})HcSpan(f.Limb("Fatal cut",at+x*(1.25f*e)+SZ*1.05f,at-x*(.9f*e)-SZ*.8f,.3f,ThreeBad,Surface.Ivory,kind:Shape.FacetedBlade),2.3f+(e>0?.05f:0),2.5f,.08f);
                Slivers(f,chest,x,2.3f,16,new Color("cfc4ff"),2.44f,.13f);
                Brief(f.Light("Breath burst",chest,3.6f,new("cfc4ff"),Surface.Starburst,.9f),2.42f,.26f);
            }
        }
        // Then the same water comes back up from beneath, all at once.
        ThreeTurn(f,"Spring",64,20,_=>foot,_=>Basis.Identity,(u,v,t)=>{
            float up=Ease(t,1.32f,1.6f),down=Ease(t,1.9f,2.3f);float w=.62f+.5f*MathF.Pow(1-v,2)+1.05f*MathF.Pow(v,6);
            float strand=MathF.Sin(8*u*MathF.Tau+v*5-t*9);w*=1+(.1f+.12f*v*v)*strand;
            return (w*(1+.35f*down),(4.0f*v-1.35f*MathF.Pow(v,7)*(1+.45f*strand))*up*(1-down));
        },ThreeMatter(new("2a1c74"),new("8f8bff"),new("dcd4ff"),.62f,.4f,new(14,8),new(.3f,-4.2f),.82f,0,.24f),1.32f,2.32f,.03f,.08f);
        for(int i=0;i<14;i++){
            float a=i*2.4f;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var top=foot+SZ*3.7f+r*.8f;
            var bead=f.Ovoid("Spring bead",top,SZ,.2f+.06f*(i%3),.26f+.05f*(i%2),i%3==0?Colors.White:new Color("a69cff"),Surface.Mint);
            Arc(bead,top,foot+r*(2f+.25f*(i%4))+SZ*.08f,.7f+.15f*(i%3));Brief(bead,1.58f+.02f*i,.6f);bead.FadeOut=.04f;
        }
        Brief(f.Floor("Upwelling",foot+SZ*.06f,4.6f,ThreeAbyssRim,Surface.Wave,.85f),1.56f,.6f,.25f);
        if(s.Off){
            // Excess stays standing as a low ring wall around the ally.
            ThreeTurn(f,"Standing wall",34,8,_=>foot,_=>Basis.Identity,(u,v,t)=>{
                float g=Ease(t,2.02f,2.34f);return (1.42f+.09f*MathF.Sin(6*u*MathF.Tau+t*3)-.12f*v,(1.7f+.2f*MathF.Cos(6*u*MathF.Tau+t*3))*v*g*(1-Ease(t,2.78f,3f)));
            },ThreeMatter(new("2a1c74"),new("a79cff"),Colors.White,.4f,.3f,new(12,4),new(.25f,-.8f),.68f,0,.8f),2.02f,3.02f,.04f,.14f);
        }
        return 1.3f;
    }
}
