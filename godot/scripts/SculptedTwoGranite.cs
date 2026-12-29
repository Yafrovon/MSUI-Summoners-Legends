using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Granite Watcher. A body of worked stone with bare fists. It moves earth, so each cast is a different stone and
// each stone holds a different kind of light.
public partial class Valley
{
    static readonly Color TwoNightGlass=new("2a3350"),TwoGuardGlass=new("9fb4d6"),TwoBoulder=new("7d7468"),TwoAmber=new("ffab35"),
        TwoSlate=new("4b5160"),TwoRime=new("bfe9ff"),TwoSandstone=new("c9b48c"),TwoJade=new("7dffc6"),TwoPorphyry=new("8d6f63"),TwoBasalt=new("4a4454"),TwoBreath=new("c07bff");

    // ── Sunder. A square of night glass slides down the forearm and stamps a square hole through the guard.
    float TwoNightDrawer(Casting c)
    {
        c.Beats(.361f,.533f,1.017f,2.131f);
        var f=DrillFloor(c,2.131f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;
        var d=TwoToward(c);var side=SZ.Cross(d);var hand=TwoPalm(c);
        var q=HcChest(c,m)+SZ*.13f;var guard=q-d*.67f;var body=TwoBody(c);
        Vector3 Arm(float t){
            // Out of the chest, along the arm, and home by the same way.
            var rest=body().Lerp(hand()+d*.21f+SZ*.09f,Ease(t,.281f,.493f)*(1-Ease(t,1.231f,1.523f)));
            return rest;
        }
        SocketLight(f,hand,.277f,.541f,TwoAmber);
        var rails=f.Hub("Rails",default);SpUntil(rails,1.541f,0);
        rails.Animate=(p,t)=>{p.Node.Position=Arm(t);p.Node.Basis=Basis.Identity.Scaled(Vector3.One*Math.Max(.001f,Ease(t,.283f,.471f)*(1-Ease(t,1.371f,1.533f)*.7f)));};
        foreach(int a in new[]{-1,1})foreach(int b in new[]{-1,1}){
            var o=side*a*.49f+SZ*b*.49f;
            SpUntil(TwoBlock(f,rails,"Rail",o+d*.06f,d,SZ,.79f,.067f,.067f,TwoGold,Surface.Bronze),1.541f,0);
        }
        var block=f.Hub("Drawer",default);
        block.Animate=(p,t)=>{
            float hit=Ease(t,.637f,.78f)*(1-Ease(t,.947f,1.231f));
            p.Node.Position=Arm(t).Lerp(guard-d*.61f,hit)-d*.27f*Ease(t,.431f,.611f)*(1-Ease(t,.637f,.701f));
            p.Node.Basis=Basis.Identity.Scaled(Vector3.One*Math.Max(.001f,Ease(t,.279f,.463f)*(1-Ease(t,1.371f,1.533f)*.7f)));
        };
        SpUntil(TwoBlock(f,block,"Block",default,d,SZ,.67f,.39f,.39f,TwoNightGlass,Surface.Masonry),1.541f,0);
        foreach(float u in new[]{-.41f,.37f})foreach(int s in new[]{-1,1})
            SpUntil(TwoBlock(f,block,"Strap",d*u+SZ*s*.41f,side,SZ,.45f,.071f,.051f,TwoGold,Surface.Bronze),1.541f,0);
        // The guard is four panes. They open out of the chest, and only a landed break parts them.
        for(int k=0;k<4;k++){
            int a=k%2*2-1,b=k/2*2-1,n=k;var seat=side*a*.42f+SZ*b*.42f;
            var pane=f.Hub("Pane",default);
            var ground=(guard+side*a*(1.07f+.31f*(k/2))-d*.29f*k) with{Z=.11f};
            pane.Animate=(p,t)=>{
                float grow=Ease(t,.391f,.601f);
                var at=q.Lerp(guard+seat,grow)+d*.13f*Crest((t-.773f)/.19f);
                float loose=held?Ease(t,.871f+.017f*n,1.247f+.031f*n):0;
                at=at.Lerp(ground,loose)+SZ*(.71f*Crest(loose)-.97f*(held?Ease(t,1.619f+.041f*n,1.963f+.027f*n):0));
                if(!held)at=at.Lerp(q,Ease(t,1.391f,1.721f));
                p.Node.Position=at;
                p.Node.Basis=new Basis((side*b-SZ*a*.3f).Normalized(),loose*1.71f).Scaled(Vector3.One*Math.Max(.001f,grow*(held?1:1-Ease(t,1.391f,1.721f))));
            };
            TwoBlock(f,pane,"Pane "+k,default,SZ,d,.41f,.41f,.083f,TwoGuardGlass,Surface.Masonry);
            if(held)TwoGround(f,"two_ground_granite",0,ground,.79f,.79f,d+side*.4f,1.113f+.031f*k,2.097f,TwoAmber,TwoCream,4);
        }
        FuryReaction(c,m,.78f,held?.051f:.027f);HcBurst(c,HcWorld(m),.78f,held?3.4f:1.9f,held?11:4);
        Brief(f.Light("Stamp",guard-d*.1f,2.93f,held?TwoAmber:TwoGuardGlass,Surface.Starburst,.89f),.751f,.243f,.3f);
        Slivers(f,guard,side,1.71f,held?13:5,held?TwoGuardGlass:TwoNightGlass,.787f,.13f);
        TwoCoat(f,"two_drawer",p=>p.Name=="Block"?0:p.Name.StartsWith("Pane ")?1:-1,(p,s,t)=>{
            s.SetShaderParameter("way",d);s.SetShaderParameter("heat",Ease(t,.431f,.771f)*(1-Ease(t,1.031f,1.513f)));
            s.SetShaderParameter("hurt",held?Ease(t,.771f,.931f):0);
            if(p.Name!="Block"){int k=p.Name[^1]-'0';s.SetShaderParameter("seat",side*(k%2*2-1)*.42f+SZ*(k/2*2-1)*.42f);}
        });
        TwoStrip(f);
        return .533f;
    }

    // ── Stone Glare. A boulder opens one lid on a geode. What it looks at grows a skin of stone.
    float TwoGeodeStare(Casting c)
    {
        c.Beats(.583f,.791f,1.373f,2.713f);
        var f=DrillFloor(c,2.713f);var face=HcCam(c);var x=SZ.Cross(face);var d=TwoToward(c);
        var front=(face*.83f+d*.31f+SZ*.43f).Normalized();var wide=SZ.Cross(front).Normalized();var rise=front.Cross(wide);
        var foot=HcFoot(c,c.Who.Id)+d*2.73f;var mid=foot+SZ*1.47f;
        SocketLight(f,TwoPalm(c),.007f,.391f,TwoAmber);
        DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.16f,foot+SZ*.16f,face*.2f,TwoAmber,.029f,.107f,.9f);
        TwoGround(f,"two_ground_granite",1,foot,1.87f,1.87f,front,.137f,2.601f,TwoAmber,TwoCream,11);
        var rock=f.Hub("Watch stone",mid);rock.StartAt=.147f;
        rock.Path.AddRange([mid-SZ*3.31f,mid+SZ*.13f,mid,mid,mid-SZ*3.43f]);rock.PathAt.AddRange([0,.337f,.431f,1.771f,2.421f]);
        var skin=new Vector3[11][];
        for(int j=0;j<11;j++){
            float v=-1.5f+3f*j/10;var ringed=TwoRing(mid+SZ*1.31f*MathF.Sin(v),SX,SY,1,1,14,.11f*(j%2));
            skin[j]=ringed.Select((p,k)=>{var flat=p-mid;flat.Z=0;return mid+SZ*1.33f*MathF.Sin(v)+flat*MathF.Cos(v)*(1.29f+.047f*MathF.Sin(k*2.3f+j*1.7f)+.031f*MathF.Cos(k*4.1f-j));}).ToArray();
        }
        TwoSolid(f,rock,"Lid",skin,TwoBoulder,Surface.Masonry);
        On(f.Ovoid("Iris",mid+front*.09f,SZ,1.99f,2.01f,TwoAmber,Surface.Mint),rock);
        // A brow and a cheek of cut stone frame the seam. They ride up and down with the lids.
        foreach(int s in new[]{-1,1}){
            var lid=On(f.Hub("Fold",mid),rock);
            lid.Animate=(p,t)=>{t+=p.StartAt;p.Node.Position+=rise*s*.47f*Ease(t,.547f,.823f)*(1-Ease(t,1.397f,1.647f));};
            for(int i=-2;i<=2;i++){
                // Five squared stones to a lid, stepped back toward the corners of the eye.
                float w=i*.47f;var seat=mid+wide*w+front*(MathF.Sqrt(1.49f*1.49f-w*w)-.31f)+rise*s*(.27f-.057f*i*i);
                var outer=(front*1.41f+wide*w*.9f).Normalized();
                TwoBlock(f,lid,"Fold",seat,rise.Cross(outer),outer,.227f,.153f+.03f*(i&1),.171f,TwoBoulder.Darkened(.09f*Math.Abs(i%2)),Surface.Masonry,.17f);
            }
        }
        Brief(f.Light("Look",mid+front*1.51f,3.37f,TwoAmber,Surface.Corona,.61f),.753f,.531f,.4f);
        int i0=0;
        foreach(int m in c.Marks){
            bool held=!TwoStudy!.Miss||m==c.Marks[0];int n=i0++;
            var q=HcChest(c,m);var go=.811f+.023f*n;
            // The look is a hoop of the same crystal. It lands on the weapon arm.
            var arm=q+x*.47f+face*.17f;
            var hoop=f.Hub("Look",default);SpUntil(hoop,held?1.071f:1.061f,0);
            hoop.Animate=(p,t)=>{
                float u=Ease(t,go,1.05f);
                p.Node.Position=(mid+front*.93f).Lerp(arm,u)+SZ*.67f*Crest(u);
                p.Node.Basis=new Basis(front,t*11)*Basis.Identity.Scaled(Vector3.One*Math.Max(.001f,Ease(t,go-.059f,go+.061f)*(1.23f-.61f*u)));
            };
            for(int k=0;k<6;k++){
                float a=k*1.0472f;var r=wide*MathF.Cos(a)+rise*MathF.Sin(a);var t0=wide*-MathF.Sin(a)+rise*MathF.Cos(a);
                SpUntil(TwoShard(f,hoop,"Look shard",r*.71f-t0*.37f,r*.71f+t0*.41f,.117f,5,TwoAmber,Surface.Mint),1.067f,0);
            }
            for(int k=1;k<6;k++){
                var spot=(mid+front*.93f).Lerp(arm,k/6f)+SZ*.67f*Crest(k/6f);
                Brief(f.Light("Glance",spot,.67f,TwoAmber,Surface.Spark,.87f),go+(1.05f-go)*k/6f,.281f,.6f);
            }
            FuryReaction(c,m,1.05f,.031f);HcBurst(c,HcWorld(m),1.05f,2.9f,6);
            Brief(f.Light("Seen",q+face*.5f,2.31f,TwoAmber,Surface.Starburst,.83f),1.027f,.217f,.3f);
            Slivers(f,arm,x,1.37f,held?6:13,held?TwoBoulder:TwoAmber,1.059f,.13f);
            if(!held)continue;
            var crust=f.Hub("Crust",q);crust.StartAt=1.051f;
            var fall=q+x*.33f;
            crust.Path.AddRange([q,q,q-SZ*2.47f]);crust.PathAt.AddRange([0,1.069f,1.473f]);
            TwoPart(f,crust,"Sleeve",[q+x*.29f+SZ*.41f,q+x*.61f+SZ*.09f+face*.07f,q+x*.59f-SZ*.43f+face*.31f],face,'J',.267f,TwoBoulder,Surface.Masonry);
            TwoShard(f,crust,"Weighed blade",q+x*.59f-SZ*.31f+face*.33f,q+x*.83f-SZ*1.21f+face*.87f,.237f,5,TwoBoulder,Surface.Masonry,.71f);
            foreach(int s in new[]{-1,1})TwoPart(f,crust,"Shoulder crust",[q+x*s*.17f+SZ*.47f+face*.2f,q+x*s*.43f+SZ*.63f,q+x*s*.63f+SZ*.37f],face,'M',.197f,TwoBoulder.Lightened(.07f),Surface.Masonry);
            TwoGround(f,"two_ground_granite",1,HcFoot(c,m)+x*.4f+face*.3f,.93f,.93f,front,1.981f,2.601f,TwoAmber,TwoCream,5);
        }
        TwoCoat(f,"two_geode",p=>p.Name switch{"Lid" or "Fold"=>0,"Iris" or "Look shard"=>1,"Sleeve" or "Weighed blade" or "Shoulder crust"=>2,_=>-1},(p,s,t)=>{
            s.SetShaderParameter("front",front);
            s.SetShaderParameter("open",p.Name=="Fold"?0:Ease(t,.547f,.823f)*(1-Ease(t,1.397f,1.647f))+(p.Name is "Look shard"?.7f:0));
            s.SetShaderParameter("look",MathF.Sin(Mathf.Pi*2*Ease(t,.671f,1.313f)));
            s.SetShaderParameter("grown",Mathf.Lerp(-1.6f,1.4f,Ease(t,1.057f,1.389f)));
        });
        TwoStrip(f);
        return .791f;
    }

    // ── Dig. A post of glowing strata is pulled up and driven in. The shock comes up again under each foe.
    float TwoStrataPost(Casting c)
    {
        c.Beats(.443f,.707f,1.337f,2.687f);
        var f=DrillFloor(c,2.687f);var face=HcCam(c);var x=SZ.Cross(face);var d=TwoToward(c);
        var foot=HcFoot(c,c.Who.Id)+d*2.13f+x*.17f;
        SocketLight(f,TwoPalm(c),.009f,.443f,TwoLime);
        TwoGround(f,"two_ground_granite",2,foot,1.37f,1.37f,face,.02f,2.573f,TwoSprout,TwoIce,9);
        var post=f.Hub("Post",foot);
        post.Path.AddRange([foot-SZ*3.93f,foot+SZ*.91f,foot+SZ*1.03f,foot-SZ*1.19f,foot-SZ*1.13f,foot-SZ*4.07f]);post.PathAt.AddRange([.041f,.401f,.571f,.707f,1.787f,2.449f]);
        var turned=(face+x*.47f).Normalized();
        var flank=SZ.Cross(turned);
        // A four-sided shaft that narrows upward, with a cut waist, a proud cap and a point at each end.
        TwoSolid(f,post,"Post",new[]{(-.91f,.03f),(-.03f,.71f),(1.31f,.63f),(1.37f,.53f),(1.63f,.53f),(1.69f,.61f),(3.13f,.51f),(3.17f,.67f),(3.41f,.67f),(3.47f,.49f),(4.13f,.03f)}
            .Select(q=>TwoRing(foot+SZ*q.Item1,turned,flank,q.Item2,q.Item2,4,.785f)).ToArray(),TwoSlate,Surface.Masonry);
        foreach(int s in new[]{0,1,2,3}){
            var way=turned.Rotated(SZ,s*1.5708f);
            TwoShard(f,post,"Collar",foot+SZ*1.33f+way*.47f,foot+SZ*1.93f+way*.83f,.121f,5,TwoSlate.Lightened(.13f),Surface.Masonry);
        }
        Quake(c,.707f,.081f,.21f);
        Brief(f.Floor("Driven",foot+SZ*.11f,5.13f,TwoLime,Surface.Fracture,.77f),.697f,.511f,.23f);
        Slivers(f,foot+SZ*.2f,x,1.93f,11,TwoLoam,.711f,.17f);
        int n=0;
        foreach(int m in c.Marks){
            bool held=!TwoStudy!.Miss||m==c.Marks[0];int k0=n++;var goal=HcFoot(c,m);var run=goal-foot;var across=SZ.Cross(run).Normalized();
            // The shock splits the lawn before each pair of stones and the split heals behind them.
            TwoGround(f,"two_ground_granite",3,foot+run*.5f,run.Length()*.43f,.67f,run,.697f,1.581f,TwoSprout,TwoIce,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.683f,.973f)));
            for(int k=0;k<7;k++){
                float u=.15f+.113f*k;float at=.719f+.043f*k;
                for(int s=-1;s<=1;s+=2){
                    var p=foot+run*u+across*s*(.19f+.05f*(k%3));float h=.49f+.071f*k+(s>0?.13f:0);
                    var stub=f.Hub("Ripple stone",p);stub.StartAt=at;SpUntil(stub,at+.517f,0);
                    stub.Path.AddRange([p-SZ*(h+.21f),p,p-SZ*.05f,p-SZ*(h+.27f)]);stub.PathAt.AddRange([0,.091f,.253f,.503f]);
                    SpUntil(TwoSolid(f,stub,"Stub",[TwoRing(p-SZ*.17f,run.Normalized(),across,.21f,.19f,6),TwoRing(p+SZ*h,run.Normalized(),across,.19f,.17f,6).Select((v,i)=>v+SZ*.13f*MathF.Cos(i*1.047f)).ToArray()],TwoSlate,Surface.Masonry),at+.511f,0);
                }
            }
            float end=held?2.371f:1.593f;
            TwoGround(f,"two_ground_granite",2,goal,1.51f,1.51f,face,1.003f,end+.183f,TwoSprout,TwoIce,8);
            for(int k=0;k<7;k++){
                float a=k*.8976f+.4f;var way=x*MathF.Cos(a)+face*MathF.Sin(a);bool near=MathF.Sin(a)>.2f;
                var p=goal+way*.93f;float h=near?.67f+.09f*(k%2):1.63f-.13f*(k%3);
                var fang=f.Hub("Fang stone",p);fang.StartAt=1.019f+.009f*k;
                fang.Path.AddRange([p-SZ*(h+.41f),p+SZ*.09f,p,p,p-SZ*(h+.53f)]);fang.PathAt.AddRange([0,.047f,.113f,end-1.33f,end-1.03f]);
                // The ring leans toward the watcher. The provoked foe is pulled round with it.
                fang.Hinge=SZ.Cross(-run).Normalized();fang.Turn.AddRange([(0,0),(.171f,held?0:-9),(.351f,held?13:-21)]);
                var tilt=SZ.Cross(way);TwoSolid(f,fang,"Fang stone",[TwoRing(p-SZ*.21f,way,tilt,.31f,.27f,6),TwoRing(p+SZ*h*.53f-way*.05f,way,tilt,.27f,.25f,6),TwoRing(p+SZ*h-way*.13f,way,tilt,.21f,.21f,6).Select((v,i)=>v+SZ*.31f*MathF.Cos(i*1.047f)).ToArray()],TwoSlate.Lightened(.05f*(k%3)),Surface.Masonry);
            }
            FuryReaction(c,m,1.05f,.043f);HcBurst(c,HcWorld(m),1.05f,3.1f,9);
            Brief(f.Light("Upheaval",HcChest(c,m),2.53f,k0==0?TwoLime:TwoAmber,Surface.Starburst,.81f),1.027f,.223f,.3f);
            Slivers(f,goal+SZ*.4f,x,1.57f,held?8:15,TwoSlate,1.057f,.15f);
        }
        TwoCoat(f,"two_strata",p=>p.Name is "Post" or "Collar" or "Stub" or "Fang stone"&&!p.Unseen?0:-1,(p,s,t)=>{
            bool tall=p.Name is not ("Stub" or "Fang stone");
            s.SetShaderParameter("seed",tall?0:p.Parent!.Origin.X*.7f);
            s.SetShaderParameter("pulse",tall?t<.69f?Mathf.Lerp(-1,4.3f,Ease(t,.093f,.557f)):Mathf.Lerp(4.3f,-1.1f,Ease(t,.697f,.913f)):Mathf.Lerp(-.4f,2.3f,(t-p.StartAt)/.41f));
            s.SetShaderParameter("hold",tall?.23f*Ease(t,.137f,.511f)*(1-Ease(t,1.513f,2.029f)):.43f*(1-Ease(t,1.643f,2.171f)));
        });
        TwoStrip(f);
        return .707f;
    }

    // ── Cold Front. Fire that froze as it burned. It rolls over the lawn as low surf and closes on the chosen foe.
    float TwoFrozenBlaze(Casting c)
    {
        c.Beats(.617f,1.163f,2.029f,3.137f);
        var f=DrillFloor(c,3.137f);var face=HcCam(c);var x=SZ.Cross(face);
        var from=HcFoot(c,c.Who.Id);var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();
        var goal=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;var run=goal-from;float far=run.Length();var d=run/far;var side=SZ.Cross(d);
        SocketLight(f,TwoPalm(c),.011f,.617f,TwoBloom);SocketLight(f,TwoPalm(c,2,21),.011f,.617f,TwoIce);
        Brief(f.Floor("Struck lawn",from+SZ*.1f,4.73f,TwoIce,Surface.Wave,.73f),.553f,.471f,.21f);
        Quake(c,.589f,.047f,.17f);
        // Nine rows of tongues. Each stands only while the front is passing, so the surf appears to roll.
        for(int r=0;r<9;r++){
            float u=.13f+.097f*r;float at=.601f+.107f*r;int n=3+r/2;
            for(int k=0;k<n;k++){
                float w=(k-(n-1)*.5f)*(.73f+.057f*r)+.27f*(r%2);
                var p=from+d*(far*u-.17f*MathF.Abs(w))+side*w;float h=.77f+.067f*r+.31f*((k+r)%3);
                var tongue=f.Hub("Tongue",p);tongue.StartAt=at+.013f*Math.Abs(k-n/2);SpUntil(tongue,at+.611f,0);
                tongue.Path.AddRange([p-SZ*(h+.43f)-d*.31f,p,p+d*.11f,p+d*.23f-SZ*(h+.47f)]);tongue.PathAt.AddRange([0,.143f,.291f,.573f]);
                tongue.Hinge=side;tongue.Turn.AddRange([(0,-31),(.147f,0),(.571f,37)]);
                // A tongue of flame cut in ice: five flat sides, bent forward at the top like breaking surf.
                float w0=.31f+.07f*(k%2);
                SpUntil(TwoSolid(f,tongue,"Surf",[TwoRing(p-SZ*.27f,side,d,w0,w0*.71f,5,.3f),TwoRing(p+SZ*h*.31f-d*.13f,side,d,w0*.93f,w0*.67f,5,.3f),
                    TwoRing(p+SZ*h*.69f-d*.03f,side,d,w0*.61f,w0*.43f,5,.3f),TwoRing(p+SZ*h+d*.43f,side,d,.02f,.02f,5,.3f)],TwoRime,Surface.Mint),at+.607f,0);
                for(int s=-1;s<=1;s+=2)SpUntil(TwoShard(f,tongue,"Surf",p+side*s*w0*.81f-SZ*.17f,p+side*s*w0*1.37f+SZ*h*.47f+d*.17f,.13f,4,TwoRime,Surface.Mint),at+.607f,0);
            }
        }
        // The rime crosses first. The flames only ever stand on frozen ground.
        TwoGround(f,"two_ground_granite",4,from+run*.53f,far*.59f,3.13f,d,.553f,2.013f,TwoIce,TwoCream,0,(s,t)=>s.SetShaderParameter("run",Mathf.Lerp(0,1.31f,(t-.513f)/1.231f)));
        foreach(int m in c.Marks){
            // A foe that resists the freeze throws the prison open before it can set.
            bool chosen=m==c.Marks[0],held=!chosen||!TwoStudy!.Miss;var p=HcFoot(c,m);
            FuryReaction(c,m,1.6f,chosen?.067f:.031f);HcBurst(c,HcWorld(m),1.6f,chosen?3.7f:2.5f,chosen?12:6);
            Brief(f.Light("Quench",HcChest(c,m)+face*.4f,chosen?3.71f:2.27f,TwoIce,Surface.Starburst,.87f),1.573f,.267f,.3f);
            TwoGround(f,"two_ground_granite",5,p,chosen?1.61f:1.07f,chosen?1.61f:1.07f,face,1.471f,held?3.001f:2.371f,TwoIce,TwoCream,chosen?9:5);
            int n=chosen?8:6;
            for(int k=0;k<n;k++){
                float a=k*Mathf.Tau/n+.21f;var way=x*MathF.Cos(a)+face*MathF.Sin(a);bool near=MathF.Sin(a)>.1f;
                float h=chosen?near?1.21f+.17f*(k%2):2.57f-.23f*(k%3):.53f+.11f*(k%2);float r=chosen?.87f:.57f;
                var root=p+way*r;var ice=f.Hub("Hold",root);ice.StartAt=1.543f+.007f*k;
                ice.Path.AddRange([root-SZ*(h+.37f),root+SZ*.07f,root,root,root-SZ*(h+.51f)]);ice.PathAt.AddRange([0,.063f,.131f,(!held?1.871f:chosen?2.471f:2.307f)-1.543f,(held?1.413f:.683f)-.007f*k]);
                if(!held){ice.Hinge=SZ.Cross(way);ice.Turn.AddRange([(.171f,0),(.337f,57),(.671f,83)]);}
                TwoShard(f,ice,chosen?"Prison":"Fetter",root-SZ*.21f,root+SZ*h-way*(chosen?.37f:.15f),chosen?.351f:.197f,6,TwoRime,Surface.Mint,.71f);
            }
            if(chosen){if(!held)Slivers(f,HcChest(c,m),x,2.07f,15,TwoRime,1.713f,.17f);}
        }
        TwoCoat(f,"two_coldfire",p=>p.Name is "Surf" or "Prison" or "Fetter"?0:-1,(p,s,t)=>{
            s.SetShaderParameter("bite",p.Name=="Surf"?0:Ease(t,1.571f,1.613f)*(1-Ease(t,1.671f,1.987f)));
            s.SetShaderParameter("foot",0f);
        });
        TwoStrip(f);
        return 1.163f;
    }

    // ── Frost Mantle. A blow wakes the frost. It feathers over the back, then one feather goes back to its sender.
    float TwoHoarFeathers(Casting c)
    {
        c.Beats(.947f,1.257f,2.053f,3.129f);
        var f=DrillFloor(c,3.129f);var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0],own=c.Who.Id;
        var body=HcChest(c,own);var foe=HcChest(c,m);var d=(foe-body) with{Z=0};d=d.Normalized();
        bool awake=TwoStudy!.Awake;
        // The blow that sets it off comes from the foe who will be answered.
        DenTrail(f,foe,body+d*.63f,SZ*.41f,TwoCream,.067f,.283f,.91f);
        FuryReaction(c,own,.35f,.029f);
        Brief(f.Light("Blow",body+d*.7f,2.41f,TwoCream,Surface.Starburst,.87f),.331f,.213f,.3f);
        if(awake){
            // The broken guard is on the watcher from the start. The frost lifts it off before it answers.
            var scab=f.Hub("Rotten plate",body);scab.Path.AddRange([body,body,(body+face*1.27f-x*.4f) with{Z=.13f},(body+face*1.27f-x*.4f) with{Z=.13f},(body+face*1.27f-x*.4f) with{Z=-.71f}]);
            scab.PathAt.AddRange([0,.697f,.987f,1.431f,1.747f]);scab.Hinge=x;scab.Turn.AddRange([(.697f,0),(.987f,83)]);SpUntil(scab,1.761f,0);
            for(int s=-1;s<=1;s+=2)SpUntil(TwoPart(f,scab,"Rot",[body+face*.91f+x*s*.07f-SZ*.43f,body+face*1.01f+x*s*.29f,body+face*.87f+x*s*.15f+SZ*.49f],face,'Y',.337f,TwoInk,Surface.Masonry),1.757f,0);
            TwoGround(f,"two_ground_granite",6,body+face*1.27f-x*.4f,.91f,.91f,x,.913f,1.823f,TwoHarm,TwoCream,4);
        }
        // Four rows of feathers from the hips to the shoulders. Each row overlaps the one below.
        for(int r=0;r<4;r++)for(int k=0;k<9-r;k++){
            float a=(k-(8-r)*.5f)*.47f+.6f;var way=(face*MathF.Cos(a)-d*MathF.Sin(a)*.4f+x*MathF.Sin(a)*.93f).Normalized();
            float rad=.87f+.13f*MathF.Sin(1.1f*r);var p=body+way*rad+SZ*(-.71f+.43f*r);
            var plume=f.Hub("Feather",p);float off=2.171f+.029f*k+.083f*(3-r);
            plume.StartAt=.381f+.089f*r+.017f*k;
            var drop=(p+way*.61f) with{Z=-.79f};
            plume.Path.AddRange([p,p,p+way*.31f,drop]);plume.PathAt.AddRange([0,off-plume.StartAt,off+.083f-plume.StartAt,off+.421f-plume.StartAt]);
            plume.Hinge=SZ.Cross(way);plume.Turn.AddRange([(0,19),(.231f,0),(off-plume.StartAt,0),(off+.421f-plume.StartAt,71)]);
            TwoPart(f,plume,"Feather",[p,p+SZ*.37f+way*.17f,p+SZ*.83f+way*.09f],way,'Y',.283f,TwoRime,Surface.Mint);
        }
        TwoGround(f,"two_ground_granite",6,HcFoot(c,own),2.57f,2.57f,x,.391f,2.957f,TwoIce,TwoCream,9);
        // The answer: five feathers fold along one quill.
        var bow=body+SZ*1.53f+d*.41f+x*.2f;var quill=f.Hub("Quill",default);SpUntil(quill,1.627f,0);
        quill.Animate=(p,t)=>{
            float u=Ease(t,1.257f,1.6f);u*=u;p.Node.Position=bow.Lerp(foe,u)-d*.33f*Crest((t-1.071f)/.301f)+SZ*.27f*Crest(u);
            p.Node.Basis=new Basis(d,t<1.257f?0:(t-1.257f)*15).Scaled(Vector3.One*Math.Max(.001f,Ease(t,.857f,1.171f)));
        };
        SpUntil(TwoPart(f,quill,"Quill",[-d*.91f,d*.1f,d*1.13f],SZ,'F',.117f,TwoRime,Surface.Mint),1.623f,0);
        for(int k=0;k<6;k++){
            var r=side_(k);Vector3 side_(int i)=>SZ.Rotated(d,i*1.0472f);
            SpUntil(TwoPart(f,quill,"Barb",[-d*.83f+r*.07f,-d*.31f+r*.41f,d*.71f+r*.06f],r,'Y',.227f,TwoRime,Surface.Mint),1.623f,0);
        }
        for(int k=1;k<7;k++)Brief(f.Light("Cold wake",bow.Lerp(foe,k/7f)+SZ*.27f*Crest(k/7f),.71f,TwoIce,Surface.Spark,.83f),1.257f+.343f*MathF.Sqrt(k/7f),.337f,.5f);
        FuryReaction(c,m,1.6f,.053f);HcBurst(c,HcWorld(m),1.6f,3.5f,11);
        Brief(f.Light("Answer",foe+face*.4f,3.17f,TwoIce,Surface.Starburst,.89f),1.571f,.253f,.3f);
        Slivers(f,foe,x,1.83f,15,TwoRime,1.607f,.16f);
        TwoCoat(f,"two_hoar",p=>p.Unseen?-1:p.Name is "Feather" or "Quill" or "Barb" or "Rot"?0:-1,(p,s,t)=>{
            s.SetShaderParameter("rot",p.Name=="Rot"?1f:0);
            s.SetShaderParameter("grown",p.Name=="Rot"?1:p.Name=="Feather"?Ease(t,p.StartAt,p.StartAt+.383f):Ease(t,.871f,1.219f));
            s.SetShaderParameter("ring",Ease(t,.337f,.391f)*(1-Ease(t,.431f,.811f))+Ease(t,1.217f,1.267f)*(1-Ease(t,1.317f,1.697f)));
        });
        TwoStrip(f);
        return 1.257f;
    }

    // ── Granite Arch. Loose stones climb both sides of a curve. The keystone lands and the weight lights them all.
    float TwoWeighedArch(Casting c)
    {
        c.Beats(.927f,1.213f,2.039f,3.153f);
        var f=DrillFloor(c,3.153f);var face=HcCam(c);var x=SZ.Cross(face);int own=c.Who.Id;
        var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();
        float left=feet.Min(p=>p.Dot(x)),right=feet.Max(p=>p.Dot(x)),back=feet.Min(p=>p.Dot(face));
        var root=x*(left+right)*.5f+face*(back-.67f);float rx=(right-left)*.5f+1.63f,rz=4.37f;
        SocketLight(f,TwoPalm(c),.011f,1.223f,TwoJade);
        Vector3 On_(float a)=>root+x*rx*MathF.Cos(a)+SZ*(a<0?a*3.1f:rz*MathF.Sin(a));
        var hold=TwoPalm(c);
        TwoGround(f,"two_ground_granite",7,On_(0),1.41f,1.17f,x,.127f,3.041f,TwoJade,TwoJade,8);TwoGround(f,"two_ground_granite",7,root-x*rx,1.41f,1.17f,x,.127f,3.041f,TwoJade,TwoJade,8);
        for(int s=0;s<2;s++)for(int k=0;k<5;k++){
            float rest=.157f+.283f*k;int id=k+5*s;bool r=s==0;float go=.137f+.093f*(4-k);
            var stone=f.Hub("Voussoir",default);
            stone.Animate=(p,t)=>{
                float a=Mathf.Lerp(-.43f-.1f*k,rest,Ease(t,go,go+.531f+.071f*k));
                a=Mathf.Lerp(a,-.57f,Ease(t,2.187f+.071f*k,2.561f+.071f*k));
                // Loose until the keystone lands, then dead still.
                float loose=(1-Ease(t,1.563f,1.613f))*(.021f+.004f*k)*MathF.Sin(t*13+k*2.1f);
                float th=r?a:Mathf.Pi-a;p.Node.Position=On_(a)*1+(r?Vector3.Zero:-x*2*rx*MathF.Cos(a))+face*loose*3+SZ*(1-Ease(t,1.587f,1.623f))*.057f*k*.5f;
                p.Node.Basis=new Basis(face,Math.Max(0,a)*(r?1:-1)+loose);
            };
            // A wedge: longer on the outside of the curve than on the inside. Its outer side is always away from the middle.
            float wide=.51f-.017f*k,outer=.71f,inner=.55f;var o=r?x:-x;
            TwoCut(f,stone,"Stone "+id,[o*wide+SZ*outer,-o*wide+SZ*inner,-o*wide-SZ*inner,o*wide-SZ*outer],face*(.51f+.03f*(k%2)),TwoSandstone.Darkened(.07f*(id%3)),Surface.Masonry,.09f);
        }
        // The watcher lifts the keystone and throws it. It drops into the gap from above.
        var top=root+SZ*(rz+.13f);var key=f.Hub("Keystone",default);
        key.Animate=(p,t)=>{
            float lift=Ease(t,.093f,.517f);float u=Ease(t,1.213f,1.6f);
            var held=(HcFoot(c,own)+face*1.07f-SZ*.9f).Lerp(hold()+SZ*.93f,lift);
            // It leaves last, down the left side after the others.
            float a=Mathf.Lerp(Mathf.Pi*.5f,-.57f,Ease(t,2.613f,2.979f));
            p.Node.Position=held.Lerp(top,u)+SZ*(2.13f*Crest(u));
            if(t>2.6f)p.Node.Position=On_(a)-x*2*rx*MathF.Cos(a)+SZ*.13f*MathF.Sin(Math.Max(0,a));
            p.Node.Basis=new Basis(face,t>2.6f?Mathf.Pi*.5f-Math.Max(0,a):(1-u)*2.7f*Ease(t,1.213f,1.3f));
        };
        TwoGround(f,"two_ground_granite",7,HcFoot(c,own)+face*1.07f,1.03f,.87f,x,.02f,.713f,TwoJade,TwoJade,6);
        TwoCut(f,key,"Stone 10",[x*.67f+SZ*.71f,x*.41f-SZ*.67f,-x*.41f-SZ*.67f,-x*.67f+SZ*.71f],face*.63f,TwoSandstone.Lightened(.17f),Surface.Masonry,.09f);
        Quake(c,1.6f,.087f,.23f);
        Brief(f.Light("Locked",top+face*.5f,4.51f,TwoJade,Surface.Starburst,.79f),1.569f,.327f,.31f);
        Slivers(f,top,x,2.13f,10,TwoSandstone,1.603f,.15f);
        foreach(int s in new[]{-1,1})Brief(f.Floor("Bearing",root+x*s*rx+SZ*.12f,3.33f,TwoJade,Surface.Sundial,.81f),1.677f,.531f,.27f);
        foreach(int m in c.Marks){
            var p=HcFoot(c,m);
            var ward=HcGrow(f.Ovoid("Pressed ward",p+SZ*.97f,SZ,2.31f,2.67f,TwoJade,Surface.Plasma,.27f),1.667f,.131f,2.831f,.171f);ward.UvScroll=new(-.23f,.61f);
            Brief(f.Floor("Ward ground",p+SZ*.11f,2.97f,TwoJade,Surface.Sundial,.73f),1.653f,1.171f,.31f);
        }
        TwoCoat(f,"two_press",p=>p.Name.StartsWith("Stone ")?0:-1,(p,s,t)=>{
            int id=int.Parse(p.Name[6..]);int up=id>9?5:id%5;
            s.SetShaderParameter("front",face);s.SetShaderParameter("id",(float)id);s.SetShaderParameter("flow",t*1.9f);
            s.SetShaderParameter("weight",Ease(t,1.593f+.029f*(5-up),1.641f+.029f*(5-up))*(1-Ease(t,2.187f,2.471f)));
        });
        TwoStrip(f);
        return 1.213f;
    }

    // ── Quarry Gate. A wheel with a labyrinth in its face rolls once round the ward and is the key to every bar.
    float TwoKeyWheel(Casting c)
    {
        c.Beats(.687f,1.031f,2.093f,3.147f);
        var f=DrillFloor(c,3.147f);var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0];bool low=TwoStudy!.Low.Contains(m);
        var ward=HcFoot(c,m);const float ring=1.57f,rad=.97f;
        var start=HcFoot(c,c.Who.Id)+face*1.31f;var gate=ward+face*ring;
        SocketLight(f,TwoPalm(c),.007f,.431f,TwoGold);
        TwoGround(f,"two_ground_granite",9,start,1.37f,.61f,x,.02f,.913f,TwoGold,TwoCream,7);TwoGround(f,"two_ground_granite",9,ward-face*ring,1.37f,.61f,x,2.113f,3.031f,TwoGold,TwoCream,7);
        float line=(gate-start).Length(),arc=ring*Mathf.Pi;float whole=line+arc;
        Vector3 Where(float s){
            if(s<line)return start.Lerp(gate,s/line);
            float a=(s-line)/ring;return ward+(face*MathF.Cos(a)+x*MathF.Sin(a))*ring;
        }
        float Run(float t)=>whole*Ease(t,.397f,1.583f);
        TwoGround(f,"two_ground_granite",8,ward,ring*1.17f,ring*1.17f,face,.571f,2.991f,TwoGold,low?TwoLife:TwoCream,0,(s,t)=>{float a=Math.Max(0,(Run(t)-(gate-start).Length())/ring)/Mathf.Tau;s.SetShaderParameter("run",a*2.03f);});
        var wheel=f.Hub("Wheel",default);
        wheel.Animate=(p,t)=>{
            float s=Run(t);var at=Where(s);var way=(Where(Math.Min(whole-.001f,s+.03f))-Where(Math.Max(0,Math.Min(whole-.001f,s+.03f)-.06f)));
            var axle=(way.LengthSquared()<1e-7f?x:way.Normalized()).Cross(SZ).Normalized();
            p.Node.Position=at+SZ*(rad+.03f-2.31f*(1-Ease(t,.047f,.353f))-2.37f*Ease(t,2.273f,2.761f));
            p.Node.Basis=new Basis(axle,-s/rad)*HcTurnTo(face,axle);
        };
        var disc=On(f.Add("Wheel",Shape.Cylinder,default,rad*2,.37f,TwoPorphyry,Surface.Masonry,Aim(face)),wheel);disc.Segments=36;
        var hoop=On(f.Add("Tyre",Shape.Torus,default,rad*2.03f,rad*2.03f,TwoPorphyry.Lightened(.11f),Surface.Masonry,Aim(face)),wheel);hoop.Thickness=.171f;hoop.Segments=36;
        for(int s=-1;s<=1;s+=2)On(f.Ovoid("Boss",face*s*.19f,face,.43f,.27f,TwoGold,Surface.Bronze),wheel);
        // Low bars in front so that the ward is always seen, tall ones at the sides and behind.
        for(int k=0;k<11;k++){
            float a=.13f+k*.571f;if(a>2.79f&&a<3.53f)continue;
            var way=face*MathF.Cos(a)+x*MathF.Sin(a);var p=ward+way*(ring-.09f);float h=1.07f+.79f*(1-MathF.Cos(a))*.5f+.23f*(k%2);if(MathF.Cos(a)>.3f)h=.71f;
            // The far half of the ring rises as an echo of the near half.
            float pass=line+ring*(a<Mathf.Pi?a:Mathf.Tau-a);float at=.4f;while(at<1.6f&&Run(at)<pass)at+=.01f;at+=.037f;
            float sink=2.301f+.031f*(k%4);
            var bar=f.Hub("Bar",p);bar.StartAt=at;bar.Path.AddRange([p-SZ*(h+.41f),p+SZ*.07f,p,p,p-SZ*(h+.47f)]);bar.PathAt.AddRange([0,.109f,.163f,sink-at,sink+.397f-at]);
            TwoBlock(f,bar,"Bar",p+SZ*(h*.5f-.11f),SZ,way,h*.5f+.13f,.187f,.143f,TwoPorphyry.Darkened(.06f*(k%3)),Surface.Masonry);
            TwoShard(f,bar,"Bar head",p+SZ*(h-.03f),p+SZ*(h+.41f),.187f,4,TwoGold,Surface.Bronze,.27f,0);
            foreach(int s in new[]{0,1}){
                var lump=Brief(f.Add("Clod",Shape.BevelBlock,p,.19f,.17f,TwoLoam,Surface.Masonry),at,.41f);
                Arc(lump,p,p+way.Rotated(SZ,s*2-1)*.41f-SZ*.1f,.31f,6);
            }
        }
        var eye=ward-face*ring+SZ*rad;
        Brief(f.Light("Unlocked",eye+face*.3f,3.41f,low?TwoLife:TwoGold,Surface.Corona,.71f),1.561f,.571f,.35f);
        Quake(c,1.6f,.037f,.17f);
        if(low){
            for(int k=0;k<7;k++){
                float a=k*.8976f;var a0=eye+(x*MathF.Cos(a)+SZ*MathF.Sin(a))*.51f;
                var mote=Brief(f.Ovoid("Given light",a0,SZ,.171f,.261f,TwoLife,Surface.Mint),1.441f+.011f*k,.171f);mote.FadeOut=0;Arc(mote,a0,HcChest(c,m),.37f,7);
            }
            TwoMendLight(f,c,m,1.6f);
        }
        TwoCoat(f,"two_maze",p=>p.Unseen?-1:p.Name is "Wheel" or "Tyre"?0:p.Name=="Bar"?1:-1,(p,s,t)=>{
            s.SetShaderParameter("front",p.Name=="Bar"?(p.Parent!.Origin-ward).Normalized():face);
            s.SetShaderParameter("walk",p.Name=="Bar"?Ease(t,p.StartAt+.017f,p.StartAt+.271f)*(1-Ease(t,2.183f,2.401f)):Ease(t,.371f,1.591f)*(1-Ease(t,2.137f,2.419f)));
            s.SetShaderParameter("gift",low?Ease(t,1.513f,1.633f):0);
        });
        TwoStrip(f);
        return 1.031f;
    }

    // ── Crushing Silence. A face of dark granite rises round the foe, draws the voice out and shuts its mouth.
    float TwoVoiceMaw(Casting c)
    {
        c.Beats(.823f,1.309f,2.077f,3.163f);
        var f=DrillFloor(c,3.163f);var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0];var p=HcFoot(c,m);var q=HcChest(c,m);
        SocketLight(f,TwoPalm(c),.009f,.451f,TwoBreath);
        DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.17f,p+SZ*.17f,x*.61f,TwoBreath,.213f,.317f,1.03f);
        TwoGround(f,"two_ground_granite",10,p-face*.71f,2.47f,2.07f,x,.491f,3.051f,TwoBreath,TwoCream,13);
        Vector3 V(float a,float up,float fore)=>p+x*a*.89f+SZ*up*.81f+face*fore;
        var head=f.Hub("Face",p);head.StartAt=.523f;
        head.Path.AddRange([p-SZ*5.67f,p+SZ*.31f,p+SZ*.23f,p+SZ*.37f,p-SZ*.73f,p-SZ*.69f,p-SZ*6.13f]);
        head.PathAt.AddRange([0,.431f,.611f,.971f,1.077f,1.587f,2.341f]);
        var dark=TwoBasalt;
        Piece T(string n,Vector3[] g,char s,float r,float shade=0)=>TwoPart(f,head,n,g,face,s,r,shade>=0?dark.Lightened(shade):dark.Darkened(-shade),Surface.Masonry);
        T("Skull",[V(0,1.71f,-1.37f),V(0,3.31f,-1.23f),V(0,4.97f,-1.47f)],'M',1.49f,-.07f);
        foreach(int s in new[]{-1,1}){
            T("Temple",[V(s*1.29f,1.97f,-.93f),V(s*1.47f,3.17f,-.79f),V(s*1.03f,4.33f,-.97f)],'J',.391f,-.03f);
            T("Brow",[V(s*.13f,3.61f,.03f),V(s*.67f,3.89f,-.03f),V(s*1.33f,3.51f,-.43f)],'J',.237f,.09f);
            T("Cheek",[V(s*.47f,2.59f,-.01f),V(s*.97f,2.83f,-.21f),V(s*1.31f,2.31f,-.53f)],'M',.341f,.05f);
            T("Socket",[V(s*.31f,3.33f,-.17f),V(s*.71f,3.41f,-.13f),V(s*1.09f,3.23f,-.37f)],'M',.173f);
            T("Lower lid",[V(s*.27f,3.13f,-.03f),V(s*.69f,3.09f,.01f),V(s*1.13f,3.07f,-.29f)],'J',.107f,.07f);
            T("Crown stone",[V(s*.57f,4.43f,-.61f),V(s*.71f,4.97f,-.67f),V(s*.61f,5.61f,-.77f)],'X',.313f,.04f);
        }
        T("Crown stone",[V(0,4.51f,-.41f),V(0,5.17f,-.49f),V(0,5.97f,-.63f)],'X',.351f,.07f);
        T("Nose",[V(0,3.67f,-.07f),V(0,3.13f,.23f),V(0,2.71f,.33f)],'J',.219f,.11f);
        T("Upper lip",[V(-1.17f,2.13f,-.31f),V(-.57f,2.43f,.29f),V(0,2.31f,.43f),V(.57f,2.43f,.29f),V(1.17f,2.13f,-.31f)],'J',.241f,.13f);
        // The jaw comes up as the face comes down. They meet at the moment of the hit.
        var jaw=f.Hub("Jaw",p);jaw.StartAt=.571f;
        jaw.Path.AddRange([p-SZ*1.93f,p-SZ*.27f,p-SZ*.31f,p+SZ*.31f,p+SZ*.27f,p-SZ*2.51f]);jaw.PathAt.AddRange([0,.367f,.911f,1.029f,1.539f,2.029f]);
        Piece J(string n,Vector3[] g,char s,float r,float shade)=>TwoPart(f,jaw,n,g,face,s,r,dark.Lightened(shade),Surface.Masonry);
        J("Lower lip",[V(-1.13f,.81f,-.27f),V(-.53f,.67f,.41f),V(0,.71f,.57f),V(.53f,.67f,.41f),V(1.13f,.81f,-.27f)],'J',.261f,.13f);
        J("Chin",[V(-.79f,.13f,.21f),V(0,.03f,.57f),V(.79f,.13f,.21f)],'J',.371f,.03f);
        foreach(int s in new[]{-1,1})J("Jowl",[V(s*1.19f,-.07f,-.31f),V(s*1.33f,.71f,-.53f),V(s*1.27f,1.31f,-.71f)],'J',.317f,.01f);
        // The voice: cut letters that leave the foe's throat and go in between the lips.
        for(int k=0;k<9;k++){
            var a=q+SZ*.41f+face*.31f;float at=.977f+.047f*k;
            var word=f.Hub("Voice",a);word.StartAt=at;SpUntil(word,at+.311f,0);
            var turn=x.Rotated(face,k*.7f);Vector3 mid=a+face*.63f+x*.57f*MathF.Sin(k*2.1f)+SZ*.47f;
            word.Path.AddRange([a,mid,q+SZ*.57f-face*1.03f]);word.PathAt.AddRange([0,.147f,.297f]);word.Hinge=face;word.Turn.AddRange([(0,0),(.297f,k%2==0?170:-190)]);
            SpUntil(TwoPart(f,word,"Letter",[a-turn*.37f,a+turn*.37f],face,'S',.091f,TwoBreath,Surface.Mint),at+.307f,0);
            var hook=turn.Rotated(face,1.57f);
            SpUntil(TwoPart(f,word,"Letter",[a+turn*.17f*(k%3-1),a+turn*.17f*(k%3-1)+hook*.41f],face,'S',.083f,TwoBreath,Surface.Mint),at+.307f,0);
        }
        FuryReaction(c,m,1.6f,.131f);HcBurst(c,HcWorld(m),1.6f,5.1f,17);
        Brief(f.Light("Shut",q+face*.9f,4.67f,TwoBreath,Surface.Starburst,.89f),1.567f,.297f,.3f);
        Brief(f.Floor("Shut ground",p+SZ*.12f,5.41f,TwoBreath,Surface.Fracture,.79f),1.591f,.547f,.27f);
        Slivers(f,q+face*.5f,x,2.27f,17,TwoBasalt.Lightened(.1f),1.607f,.19f);
        TwoCoat(f,"two_hush",p=>p.Unseen?-1:p.Name is "Socket" or "Letter"?1:p.Name is "Skull" or "Temple" or "Brow" or "Cheek" or "Lower lid" or "Crown stone" or "Nose" or "Upper lip" or "Lower lip" or "Chin" or "Jowl"?0:-1,(p,s,t)=>{
            s.SetShaderParameter("full",Ease(t,1.027f,1.577f)*(1-Ease(t,2.263f,2.671f)));
            s.SetShaderParameter("anger",Ease(t,1.571f,1.607f)*(1-Ease(t,1.671f,2.013f)));
        });
        TwoStrip(f);
        return 1.309f;
    }
}
