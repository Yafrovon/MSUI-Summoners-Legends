using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Scarlet Inquisitor. The offices of her court, each with its own instrument: a pen of black iron that strikes
// a line through a fighter, a chained ledger that takes his blessing for evidence, and a silver ewer.
public partial class Valley
{
    public MarshalCase? TribunalStudy;
    static readonly Color InkHot=new("ffdc80"),InkRed=new("f0202c"),InkDry=new("4a0713"),PenIron=new("34303d"),PenGilt=new("e9b553"),
        Parchment=new("ffe6b4"),CoverRed=new("7d1226"),CoverDark=new("3c0c18"),EwerSilver=new("a9bcd8"),EwerLapis=new("2d63d8"),FontPale=new("d6fbff"),FontDeep=new("1560d6");

    // A stroke of molten ink along a pen's own road. The window is the stretch of road, in seconds, still written.
    // Its width comes from the way a broad pen is held, so it swells on one diagonal and thins on the other.
    static Piece InkStroke(Sculpt f,string name,Func<float,Vector3> road,Func<float,(float Low,float High)> window,Vector3 view,Vector3 broad,float width,float drying,float from,float until,(Color Hot,Color Wet,Color Dry)? dye=null)
    {
        var hub=f.Hub(name,default);HcSpan(hub,from,until,.02f);ImmediateMesh? mesh=null;ShaderMaterial? paint=null;view=view.Normalized();
        hub.Animate=(p,l)=>{
            float t=l+hub.StartAt;
            if(mesh==null){
                mesh=new();paint=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/living_ink.gdshader")}.Worn();
                if(dye is var (h,w,d)){paint.SetShaderParameter("hot",h);paint.SetShaderParameter("wet",w);paint.SetShaderParameter("dry",d);}
                p.Node.AddChild(new MeshInstance3D{Mesh=mesh,MaterialOverride=paint,ExtraCullMargin=6});
            }
            mesh.ClearSurfaces();paint!.SetShaderParameter("clock",t);var (low,high)=window(t);if(high-low<.004f)return;
            const int n=44,sides=10;float run=0;Vector3 last=road(low);var rings=new (Vector3 At,Vector3 Wide,Vector3 Deep,float Run,float Heat)[n+1];
            for(int j=0;j<=n;j++){
                float u=j/(float)n,s=Mathf.Lerp(low,high,u);var at=road(s);run+=(at-last).Length();last=at;
                var way=(road(s+.004f)-road(s-.004f)).Normalized();var wide=view.Cross(way).Normalized();
                float held=.34f+.66f*MathF.Abs(wide.Dot(broad)),ends=MathF.Pow(MathF.Max(.0004f,MathF.Sin(MathF.PI*MathF.Pow(u,.72f))),1.5f);
                float r=width*held*ends*(1+.07f*MathF.Sin(run*7));
                rings[j]=(at,wide*r,view*(r*.3f),run,Math.Clamp(1-(t-s)/drying,0,1));
            }
            mesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);
            void Put(int j,int k){
                var q=rings[j];float a=k*MathF.Tau/sides;var o=q.Wide*MathF.Cos(a)+q.Deep*MathF.Sin(a);var normal=(q.Wide.Normalized()*(MathF.Cos(a)*.42f)+view*MathF.Sin(a)).Normalized();
                mesh.SurfaceSetColor(new Color(q.Heat,0,0));mesh.SurfaceSetUV(new(q.Run,k/(float)sides));mesh.SurfaceSetNormal(normal);mesh.SurfaceAddVertex(q.At+o);
            }
            for(int j=0;j<n;j++)for(int k=0;k<sides;k++){Put(j,k);Put(j+1,k);Put(j+1,k+1);Put(j,k);Put(j+1,k+1);Put(j,k+1);}
            mesh.SurfaceEnd();
        };
        return hub;
    }
    // Water over a made surface. The feed says how far it has fallen and how clear it is.
    static Piece Fluid(Sculpt f,Piece? mount,string name,Vector3 at,Func<ArrayMesh> build,float from,float until,Action<ShaderMaterial,float> feed)
    {
        var hub=f.Hub(name,at);if(mount!=null)On(hub,mount);HcSpan(hub,from,until,.02f);ShaderMaterial? paint=null;
        hub.Animate=(p,l)=>{
            if(paint==null){
                paint=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/living_water.gdshader")}.Worn();paint.SetShaderParameter("deep",FontDeep);paint.SetShaderParameter("pale",FontPale);
                p.Node.AddChild(new MeshInstance3D{Mesh=build(),MaterialOverride=paint,ExtraCullMargin=6});
            }
            float t=l+hub.StartAt;paint.SetShaderParameter("clock",t);feed(paint,t);
        };
        return hub;
    }
    // A surface turned from a profile about SZ. UV.x runs round it and UV.y down the profile.
    static ArrayMesh Turnery((float R,float Z)[] line,int turns=40,float flute=0,int lobes=0)
    {
        var tool=new SurfaceTool();tool.Begin(Mesh.PrimitiveType.Triangles);tool.SetSmoothGroup(0);
        for(int j=0;j<line.Length;j++)for(int i=0;i<=turns;i++){
            float a=i*MathF.Tau/turns,r=line[j].R*(1+flute*MathF.Cos(a*lobes));tool.SetUV(new(i/(float)turns,j/(float)(line.Length-1)));
            tool.AddVertex(new(r*MathF.Cos(a),r*MathF.Sin(a),line[j].Z));
        }
        for(int j=0;j+1<line.Length;j++)for(int i=0;i<turns;i++){int b=j*(turns+1)+i,d=b+turns+1;foreach(int k in new[]{b,d,d+1,b,d+1,b+1})tool.AddIndex(k);}
        tool.GenerateNormals();return tool.Commit();
    }
    // Half of a split pen nib. X runs to the point, which is the origin. The slit opens into a breather hole.
    static ArrayMesh NibHalf(int side)
    {
        const int along=46,across=9;var tool=new SurfaceTool();tool.Begin(Mesh.PrimitiveType.Triangles);tool.SetSmoothGroup(0);int ring=2*across+2;
        for(int j=0;j<=along;j++){
            float u=j/(float)along,s=Math.Clamp((u-.42f)/.58f,0,1);
            float w=u<.42f?.2f+.24f*Mathf.SmoothStep(0,1,u/.42f):.44f*MathF.Pow(1-s,1.35f)+.022f*(1-s*.5f);
            float gap=(u>.3f?.014f*(1-s):0)+.085f*MathF.Exp(-MathF.Pow((u-.44f)/.045f,2)),camber=.27f*(1-.72f*u);
            for(int k=0;k<ring;k++){
                bool under=k>across;float v=under?(ring-1-k)/(float)across:k/(float)across;float y=MathF.Min(w,gap+(w-gap)*v),a=y/MathF.Max(.02f,w);
                tool.SetUV(new(u*1.6f,v*.6f));tool.AddVertex(new(-1.3f+1.3f*u,side*y,camber*(MathF.Sqrt(MathF.Max(0,1-.92f*a*a))-.5f)-(under?.045f*(1-.6f*u):0)));
            }
        }
        for(int j=0;j<along;j++)for(int k=0;k<ring;k++){int k2=(k+1)%ring,b=j*ring+k,b2=j*ring+k2;int[] tri=side>0?[b,b+ring,b2+ring,b,b2+ring,b2]:[b,b2+ring,b+ring,b,b2,b2+ring];foreach(int i in tri)tool.AddIndex(i);}
        tool.GenerateNormals();return tool.Commit();
    }
    // The same sweep, given in the stage's own places instead of from the mount.
    static Piece Wrought(Sculpt f,Piece mount,string name,Vector3[] points,Vector3 normal,char section,float radius,Color tint,Surface finish)=>Forged(f,mount,name,points.Select(q=>q-mount.Origin).ToArray(),normal,section,radius,tint,finish);
    static Piece Lofted(Sculpt f,Piece mount,string name,ArrayMesh mesh,Color tint,Surface finish){var p=On(f.Add(name,Shape.Sphere,mount.Origin,1,1,tint,finish),mount);p.Loft=mesh;p.Natural=true;return p;}
    // A run of links between two ends that both move. Links are paid out as the distance grows.
    static void Tether(Sculpt f,string name,Func<float,(Vector3 A,Vector3 B)> ends,Vector3 view,int most,float gauge,Color bright,Color dim,float from,float until)
    {
        for(int j=0;j<most;j++){
            int k=j;var link=f.Add(name,Shape.Torus,default,gauge,gauge,j%2==0?bright:dim,Surface.Bronze);link.Thickness=.3f;link.Segments=14;HcSpan(link,from,until,.02f);
            link.Animate=(p,l)=>{
                var (a,b)=ends(l+from);var way=a-b;float reach=way.Length(),at=(k+.4f)*gauge*.66f;bool paid=reach>.02f&&at<reach;way=reach>.02f?way/reach:SZ;
                p.Node.Position=b+way*Math.Min(at,reach);var side=way.Cross(view).Normalized();var axis=(k%2==0?view:side);
                p.Node.Basis=new Basis(way*1.35f,axis.Cross(way).Normalized(),axis).Scaled(Vector3.One*(paid?1:.0001f));
            };
        }
    }

    // ── Censure · the iron pen ───────────────────────────────────────────────
    float CensorsPen(Casting c)
    {
        c.Beats(.36f,.5f,1f,1.66f);
        const float hit=.72f,touch=.6f,off=.85f;
        var f=WakeRoom(c,1.76f);var s=TribunalStudy!;int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,m);var d=GunWay(c,chest);var own=HcCrown(c,c.Who.Id);
        var n=(face*.86f+SZ*.3f-d*.25f).Normalized();var seat=chest+n*.62f+SZ*.06f;
        if(x.Dot(d)<0)x=-x;
        var a=seat-x*1.5f+SZ*1.02f;var b=seat+x*1.5f-SZ*.86f;var well=own+SZ*.95f+d*.75f;
        // One road: a loop over her own head, a flight, the line through the chest, a flick away.
        Vector3 Road(float t){
            if(t<.36f){float u=Math.Clamp((t-.04f)/.32f,0,1),q=-1.9f+u*7.1f;return well+(x*MathF.Cos(q)+SZ*(.8f*MathF.Sin(q)))*(.62f*(1-.25f*u));}
            var leave=well+(x*MathF.Cos(5.2f)+SZ*(.8f*MathF.Sin(5.2f)))*.465f;
            if(t<touch){float u=(t-.36f)/(touch-.36f);u=u*u*(2.2f-1.2f*u);return leave.Lerp(a,u)+SZ*(.95f*Crest(u))+n*(.4f*Crest(u));}
            if(t<off){float u=(t-touch)/(off-touch);u=Mathf.Lerp(u,Mathf.SmoothStep(0,1,u),.5f);return a.Lerp(b,u)+(x+SZ).Normalized()*(.27f*MathF.Sin(u*MathF.Tau))+n*(.12f*Crest(u));}
            float v=Math.Clamp((t-off)/.42f,0,1);return b+x*(.9f*v)+SZ*(2.1f*v*v-.22f*Crest(Math.Min(1,v*2)))+n*(.5f*v);
        }
        var pen=f.Hub("Pen",default);HcSpan(pen,.05f,1.24f,.02f);
        pen.Animate=(p,l)=>{
            float t=l+.05f;var to=(-n*.42f-SZ*.72f+x*(t<touch?.45f:-.35f)).Normalized();
            if(t>.36f&&t<touch)to=to.Lerp((d-SZ*.25f).Normalized(),.7f*Crest((t-.36f)/(touch-.36f))).Normalized();
            to=to.Lerp((-SZ*.4f-x*.8f-n*.2f).Normalized(),Ease(t,off-.03f,off+.2f)).Normalized();
            var z=(n-to*n.Dot(to)).Normalized();float size=1.05f*Ease(t,.05f,.24f)*(1-Ease(t,1f,1.22f));
            p.Node.Position=Road(t);p.Node.Basis=Turned(p,new Basis(to,z.Cross(to),z)).Scaled(Vector3.One*Math.Max(.01f,size));
        };
        void P(Piece q)=>HcSpan(On(q,pen),.05f,1.24f,.02f);
        foreach(int k in new[]{-1,1})P(Lofted(f,pen,"Nib",NibHalf(k),PenIron.Lightened(.18f),Surface.Bronze));
        foreach(int k in new[]{-1,1})P(Forged(f,pen,"Nib edge",[new(-1.24f,k*.2f,.05f),new(-.95f,k*.36f,.02f),new(-.74f,k*.44f,-.03f),new(-.42f,k*.2f,-.02f),new(-.06f,k*.03f,0)],SZ,'J',.028f,PenGilt,Surface.Bronze));
        P(Lit(f.Limb("Fed slit",new(-.74f,0,.06f),new(-.03f,0,.0f),.05f,InkHot,Surface.Plain,kind:Shape.Cone),1.5f));P(Lit(f.Ovoid("Breather",new(-.73f,0,.06f),SX,.15f,.2f,InkRed,Surface.Plain),1.4f));
        foreach(int k in new[]{-1,1})P(Lit(Forged(f,pen,"Engraved flame",[new(-1.12f,k*.08f,.15f),new(-.98f,k*.19f,.12f),new(-.82f,k*.17f,.12f),new(-.68f,k*.24f,.04f)],SZ,'F',.03f,InkRed,Surface.Plain),1.2f));
        for(int j=0;j<3;j++){var ring=f.Add("Ferrule",Shape.Torus,new(-1.26f-.13f*j,0,0),.5f-.02f*j,.5f-.02f*j,j==1?InkRed.Darkened(.25f):PenGilt,Surface.Bronze,Aim(SX));ring.Thickness=.3f;ring.Segments=24;P(ring);}
        P(Forged(f,pen,"Holder",[new(-1.24f,0,0),new(-1.8f,0,0),new(-2.4f,0,0),new(-3f,0,0)],SZ,'V',.21f,CoverDark.Lightened(.1f),Surface.Ivory));
        var twist=Enumerable.Range(0,25).Select(j=>{float u=j/24f,q=j*.9f,r=.215f-.085f*u;return new Vector3(-1.62f-1.05f*u,r*MathF.Cos(q),r*MathF.Sin(q));}).ToArray();
        P(Lit(Forged(f,pen,"Wound fire",twist,SX,'J',.032f,InkRed.Lerp(InkHot,.35f),Surface.Plain),1.1f));
        // The far end burns. Five tongues stream back from it instead of a feather.
        for(int j=0;j<6;j++){
            float q=j*MathF.Tau/6;var o=new Vector3(0,MathF.Cos(q),MathF.Sin(q));int jj=j;var tongue=Lit(Forged(f,pen,"Tail fire",[new Vector3(-2.75f,0,0)+o*.06f,new Vector3(-3.1f,0,0)+o*.2f,new Vector3(-3.5f,0,0)+o*.12f,new Vector3(-3.85f-.2f*(j%2),0,0)+o*.22f],o,'F',.12f,j%2==0?InkHot:InkRed,Surface.Plain),.95f);P(tongue);
            var burn=tongue.Animate;tongue.Animate=(p,t)=>{burn!(p,t);p.Node.Basis=p.Node.Basis.Scaled(new(1+.05f*MathF.Sin(t*31+jj*2),1+.25f*MathF.Sin(t*27+jj*1.9f),1));};
        }
        HcLamp(pen,c,InkRed,3.4f,1.7f,.08f,1.1f);
        // A bead of ink is raised first and the pen drinks it.
        var bead=Lit(f.Ovoid("Ink bead",well-SZ*.1f,SZ,.46f,.56f,InkRed,Surface.Plain),.8f);HcGrow(bead,.0f,.14f,.3f,.1f);
        for(int j=0;j<6;j++){var drop=Lit(f.Ovoid("Rising ink",own,SZ,.09f,.2f,j%2==0?InkHot:InkRed,Surface.Plain),1f);var from=HcFrame(c).Hand+x.Rotated(SZ,j)*.3f;drop.Path.AddRange([from,from.Lerp(well,.5f)+x.Rotated(SZ,j*1.7f)*.35f,well]);Brief(drop,.015f*j,.2f);drop.FadeOut=.03f;}
        InkStroke(f,"Flourish",Road,t=>(Math.Max(.05f,t-.24f),Math.Min(t,touch)),n,(x+SZ).Normalized(),.12f,.3f,.06f,touch+.24f);
        // The line itself. Landed, it dries black over the heart and burns down into it. Resisted, it runs.
        float keep=s.Resisted?.9f:1.02f;
        InkStroke(f,"Struck line",Road,t=>{float hi=Math.Min(t,off);if(t<=keep)return(touch,hi);float g=Ease(t,keep,s.Resisted?1.04f:1.34f);return(Mathf.Lerp(touch,hit-.012f,g),Mathf.Lerp(off,hit+.012f,g));},n,(x+SZ).Normalized(),s.Resisted?.15f:.175f,.5f,touch,s.Resisted?1.05f:1.35f);
        for(int j=0;j<(s.Resisted?15:7);j++){
            float u=(j+.5f)/(s.Resisted?15f:7f),at=touch+u*(off-touch);var start=Road(at)-SZ*.08f;var land=(start+n*(.12f+.1f*(j%3))) with{Z=.05f};float t0=s.Resisted?.8f+.016f*j:at+.09f+.03f*(j%3);
            var drop=Lit(f.Ovoid("Run ink",start,SZ,s.Resisted?.15f:.1f,s.Resisted?.34f:.24f,j%3==0?InkHot:InkRed,Surface.Plain),.85f);drop.Path.AddRange([start,start.Lerp(land,.2f),start.Lerp(land,.55f),land]);Brief(drop,t0,.26f);drop.FadeOut=.02f;
            HcGrow(Lit(f.Ovoid("Blot",land with{Z=.02f},SX,.2f+.07f*(j%3),.3f+.09f*(j%2),InkRed.Darkened(.35f),Surface.Plain),.35f),t0+.25f,.05f,1.5f,.2f).Animate=(p,_)=>p.Node.Basis=p.Node.Basis.Scaled(new(1,1,.12f));
        }
        HcBurst(c,HcWorld(m),hit,s.Resisted?1.5f:2.6f,s.Resisted?2:6);
        Pop(f.Light("Struck",seat+n*.25f,s.Resisted?1.8f:3.1f,InkHot,Surface.Starburst,1),hit-.01f,.18f);Slivers(f,seat+n*.15f,(x-SZ*.5f).Normalized(),1.4f,s.Resisted?5:10,InkRed,hit,.09f);
        Stagger(c,m,hit,(d+x*.3f-SZ*.0f).Normalized(),s.Resisted?.1f:.32f,s.Resisted?-.04f:-.12f,.5f);
        if(!s.Resisted){
            Pop(f.Light("Burned in",seat+n*.1f,1.5f,InkRed,Surface.Corona,.95f),1.3f,.24f);
            for(int j=0;j<7;j++){var ash=Lit(f.Ovoid("Ink ash",seat,SZ,.07f,.12f,j%2==0?InkRed:InkDry,Surface.Plain),.7f);Brief(ash,1.3f+.01f*j,.3f,.4f).Travel=(x.Rotated(n,j*.9f)*.7f+SZ*.5f);}
        }
        return 0;
    }

    // ── Accuse · the chained ledger ──────────────────────────────────────────
    float ChainedLedger(Casting c)
    {
        c.Beats(.5f,.7f,1.18f,1.86f);
        const float hit=1.05f,W0=1.62f,H0=2.05f;
        var f=WakeRoom(c,1.98f);var s=TribunalStudy!;int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var d=GunWay(c,HcChest(c,m));
        var nrm=(face*.92f+SZ*.38f).Normalized();var wide=x;var up=nrm.Cross(wide).Normalized();if(up.Z<0){up=-up;}wide=up.Cross(nrm).Normalized();
        bool empty=s.Clean,held=s.Resisted;float over=s.Improved?1.44f:hit;
        var spine=crown+SZ*1.86f-face*.35f;
        // Lid angle in radians: open is far round to the left, shut is zero.
        float Open(float t){
            float o=2.75f*Ease(t,.2f,.52f);
            if(t>.97f){float u=Math.Clamp((t-.97f)/(hit-.97f),0,1);o=2.75f*(1-u*u);}
            if(s.Improved&&t>hit){float r=Ease(t,1.12f,1.22f)*1.5f;if(t>1.37f){float u=Math.Clamp((t-1.37f)/(over-1.37f),0,1);r=1.5f*(1-u*u);}o=r;}
            return o;
        }
        var book=f.Hub("Ledger",default);HcSpan(book,.08f,1.92f,.02f);
        book.Animate=(p,l)=>{
            float t=l+.08f,half=Open(t)/2.75f,kick=0;foreach(float z in new[]{hit,over})if(t>z)kick=.11f*MathF.Sin((t-z)*44)*MathF.Exp(-11*(t-z));
            float size=Ease(t,.08f,.3f)*(1-Ease(t,1.66f,1.9f));
            p.Node.Position=spine-wide*(W0*.5f*(1-half))+SZ*(.06f*MathF.Sin(t*4.2f)+kick-.5f*(1-Ease(t,.08f,.34f))+.55f*Ease(t,1.6f,1.9f));p.Node.Basis=Turned(p,new Basis(nrm,.04f*MathF.Sin(t*3))).Scaled(Vector3.One*Math.Max(.01f,size));
        };
        var lid=On(f.Hub("Lid",nrm*.25f),book);HcSpan(lid,.08f,1.92f,.02f);lid.Animate=(p,l)=>p.Node.Basis=Turned(p,new Basis(up,-Open(l+.08f)));
        void Bind(Piece q,Piece on)=>HcSpan(On(q,on),.08f,1.92f,.02f);
        for(int side=0;side<2;side++){
            var on=side==0?book:lid;float z=side==0?0:.5f,o=side==0?-1:1;Vector3 At(float u,float v,float h)=>wide*u+up*v+nrm*h;
            // Boards are built of planks of hide with a sunk panel and iron straps, never one plain slab.
            Bind(Board(f,"Cover",At(W0*.5f+.03f,0,z),wide,up,W0+.06f,H0,.1f,CoverRed,Surface.Bark),on);
            Bind(Board(f,"Cover panel",At(W0*.5f+.04f,0,z+o*.045f),wide,up,W0*.62f,H0*.66f,.06f,CoverDark,Surface.Bark),on);
            foreach(int v in new[]{-1,1}){
                Bind(Board(f,"Iron strap",At(W0*.5f+.03f,v*H0*.36f,z+o*.05f),wide,up,W0+.12f,.2f,.07f,PenIron.Lightened(.2f),Surface.Bronze),on);
                for(int j=0;j<4;j++)Bind(f.Ovoid("Strap stud",At(.25f+.4f*j,v*H0*.36f,z+o*.1f),nrm,.12f,.1f,PenGilt,Surface.Bronze),on);
                foreach(var (u,k) in new[]{(W0+.02f,1)}){Bind(Wrought(f,on,"Corner horn",[At(u-.42f,v*H0*.5f,z+o*.05f),At(u+.02f,v*H0*.52f,z+o*.06f),At(u+.03f,v*H0*.3f,z+o*.05f)],nrm,'A',.13f,PenGilt,Surface.Bronze),on);}
            }
            for(int j=0;j<4;j++){float q=j*MathF.PI/2;Bind(Wrought(f,on,"Panel scroll",[At(W0*.5f+.03f,0,z+o*.08f)+(wide*MathF.Cos(q)+up*MathF.Sin(q))*.16f,At(W0*.5f+.03f,0,z+o*.09f)+(wide*MathF.Cos(q+.5f)+up*MathF.Sin(q+.5f))*.36f,At(W0*.5f+.03f,0,z+o*.08f)+(wide*MathF.Cos(q+.15f)+up*MathF.Sin(q+.15f))*.56f],nrm,'F',.07f,PenGilt,Surface.Bronze),on);}
            // Leaves: a stepped block whose edges glow, and on its inner face the charges burning in.
            float page=side==0?.13f:.37f;
            for(int j=0;j<3;j++)Bind(Lit(Board(f,"Leaves",At(W0*.5f-.03f*j,0,page+(side==0?-.03f:.03f)*(1-j)),wide,up,W0-.14f-.05f*j,H0-.16f-.05f*j,.055f,j%2==0?Parchment:Parchment.Darkened(.16f),Surface.Ivory),.42f),on);
            float inner=side==0?.215f:.285f;
            for(int j=0;j<6;j++){float v=H0*(.33f-.128f*j);float u=.2f;int w=0;while(u<W0-.34f){float len=.1f+.085f*((j*5+w*3+side)%4);if(u+len>W0-.2f)break;var word=Lit(Wrought(f,on,"Charge",[At(u,v+.03f*((w+j)%2),inner),At(u+len*.4f,v-.035f,inner),At(u+len,v+.03f*(w%2),inner)],nrm,'J',.055f,(w+j)%4==0?InkHot:InkRed,Surface.Plain),.95f);HcGrow(On(word,on),.3f+.05f*j+.018f*w,.05f,1.9f,.03f);u+=len+.09f;w++;}}
        }
        // The back is ribbed and holds the two boards.
        var back=On(f.Hub("Back",nrm*.25f),book);HcSpan(back,.08f,1.92f,.02f);back.Animate=(p,l)=>p.Node.Basis=Turned(p,new Basis(up,-.5f*Open(l+.08f)));
        for(int j=0;j<5;j++)Bind(Wrought(f,back,"Spine rib",[up*(H0*(.4f-.2f*j))-nrm*.05f-wide*.08f,up*(H0*(.4f-.2f*j))-wide*.2f+nrm*.25f,up*(H0*(.4f-.2f*j))+nrm*.55f-wide*.08f],up,'J',.09f,PenGilt,Surface.Bronze),back);
        Bind(Board(f,"Spine",nrm*.25f-wide*.1f,up,nrm,H0,.56f,.12f,CoverRed.Darkened(.2f),Surface.Bark),back);
        // Loose leaves keep turning until the lid takes them.
        for(int j=0;j<4;j++){
            float from=.34f+.05f*j;var leaf=On(f.Hub("Leaf",nrm*(.27f-.01f*j)),book);HcSpan(leaf,.24f,from+.2f,.02f);leaf.Animate=(p,l)=>{float t=l+.24f;p.Node.Basis=Turned(p,new Basis(up,-Open(t)*(1-.97f*Ease(t,from-.02f,from+.18f))));};
            var sheet=On(Board(f,"Turning leaf",nrm*(.27f-.01f*j)+wide*(W0*.46f),wide,up,W0-.24f,H0-.26f,.018f,Parchment,Surface.Ivory),leaf);HcSpan(sheet,.24f,from+.2f,.02f);
        }
        Bind(f.Light("Gutter light",nrm*.5f,1.3f,InkRed,Surface.Spark,.5f),book);HcLamp(book,c,InkRed,3.4f,1.5f,.2f,1.7f);
        // The clasp swings over as the lid meets the leaves.
        var hasp=On(f.Hub("Hasp",wide*(W0+.06f)),book);HcSpan(hasp,.08f,1.92f,.02f);hasp.Animate=(p,l)=>p.Node.Basis=Turned(p,new Basis(up,2.1f*(1-Ease(l+.08f,over-.03f,over+.07f))));
        HcSpan(On(Wrought(f,hasp,"Hasp tongue",[wide*(W0+.06f),wide*(W0+.14f)+nrm*.3f,wide*(W0-.08f)+nrm*.62f,wide*(W0-.34f)+nrm*.6f],up,'J',.11f,PenGilt,Surface.Bronze),hasp),.08f,1.92f,.02f);
        HcSpan(On(Lit(f.Ovoid("Hasp stone",wide*(W0-.3f)+nrm*.68f,nrm,.26f,.2f,InkRed,Surface.Plain),.9f),hasp),.08f,1.92f,.02f);
        // A blessing on the foe is hooked out of his chest and shut in with the evidence.
        void Seize(float go,float catches,float home,Vector3 perch,bool shield,bool slips,bool nothing,int seed){
            var gutter=spine+nrm*.4f;Vector3 HookAt(float t){float u=Ease(t,go,catches);var far=gutter.Lerp(perch,u)+x*(.45f*Crest(u));if(t<=catches+.04f)return far;float v=Math.Clamp((t-catches-.04f)/(home-catches-.04f),0,1);return perch.Lerp(gutter,v*v*(3-2*v))+(slips||nothing?-x*(.6f*Crest(v))-SZ*(.25f*Crest(v)):SZ*0);}
            Tether(f,"Ledger chain",t=>(gutter,HookAt(t)+SZ*.3f),face,16,.27f,PenGilt,PenIron.Lightened(.3f),go,home+.01f);
            var hook=f.Hub("Hook",default);HcSpan(hook,go,home+.01f,.02f);hook.Animate=(p,l)=>p.Node.Position=HookAt(l+go)+nrm*.16f;
            HcSpan(On(Forged(f,hook,"Hook iron",[SZ*.34f,SZ*.05f+x*.05f,-SZ*.22f+x*.2f,-SZ*.14f+x*.46f,SZ*.12f+x*.5f],face,'F',.14f,PenIron.Lightened(.32f),Surface.Bronze),hook),go,home+.01f,.02f);
            HcSpan(On(Lit(f.Ovoid("Hook ember",SZ*.3f,SZ,.17f,.2f,InkRed,Surface.Plain),1f),hook),go,home+.01f,.02f);
            Pop(f.Light("Caught",perch+face*.3f,nothing?.9f:1.7f,slips?WhiteEdge:InkHot,Surface.Starburst,.95f),catches,.16f);
            if(nothing)return;
            var crest=f.Hub("Blessing",default);float gone=slips?1.92f:home+.005f;HcSpan(crest,.02f,gone,.02f);
            crest.Animate=(p,l)=>{float t=l+.02f;bool taken=!slips&&t>catches+.03f;var at=taken?HookAt(t):perch;float ring=slips&&t>catches?.35f*MathF.Sin((t-catches)*34)*MathF.Exp(-7*(t-catches)):0;float u=taken?Math.Clamp((t-catches)/(home-catches),0,1):0;
                p.Node.Position=at+SZ*(taken?0:.05f*MathF.Sin(t*5+seed));p.Node.Basis=Turned(p,new Basis(face,ring+.5f*u)).Scaled(Vector3.One*(1-.35f*u));};
            void C(Piece q)=>HcSpan(On(q,crest),.02f,gone,.02f);
            C(f.Light("Blessing glow",default,1.83f,shield?GorgetBlue:LionGold,Surface.Corona,.94f));C(Lit(f.Ovoid("Blessing seed",default,SZ,.29f,.37f,shield?AquaEdge:EmberHot,Surface.Plain),.85f));
        }
        var perch=HcChest(c,m)+face*.45f;
        Seize(.6f,.76f,1.0f,s.Improved?perch-x*.34f:perch,true,held,empty,0);
        if(s.Improved)Seize(1.14f,1.25f,1.4f,perch+x*.34f,false,false,false,2);
        // The charge falls on him as a turning ring of the same script, drawn tight when the lid shuts.
        for(int j=0;j<13;j++){
            float q=j*MathF.Tau/13,born=.42f+.02f*j;int jj=j;var ink=j%4==0?InkHot:InkRed;var word=f.Hub("Read charge",default);HcSpan(word,born,(held||empty)?hit+.05f:hit+.3f,.04f);
            word.Animate=(p,l)=>{float t=l+born,r=1.5f-.62f*Ease(t,hit-.12f,hit),a=q+t*2.1f;var o=SX.Rotated(SZ,a);p.Node.Position=foot+o*r+SZ*(1.05f+.14f*MathF.Sin(a*2+t*3)+(1-Ease(t,born,born+.3f))*1.8f);p.Node.Basis=Turned(p,new Basis(SZ.Cross(o),SZ,o)).Scaled(Vector3.One*Ease(t,born,born+.14f));};
            // Each word is a stem, a bowl and a stroke over them, never twice the same.
            float tall=.2f+.06f*(j%3),turn=j%2==0?1:-1;
            foreach(var line in new[]{new Vector3[]{new(-.12f*turn,tall,0),new(-.09f*turn,0,.03f),new(-.15f*turn,-tall,0)},[new(-.1f*turn,tall*.5f,0),new(.16f*turn,tall*.35f,.04f),new(.13f*turn,-tall*.5f,.03f),new(-.1f*turn,-tall*.35f,0)],[new(-.24f,tall*(j%2==0?.95f:-1.1f),0),new(0,tall*(j%2==0?1.2f:-1.3f),.03f),new(.25f,tall*(j%2==0?1f:-1.05f),0)]})
                HcSpan(On(Lit(Forged(f,word,"Charge stroke",line.Select(v=>v*1.2f).ToArray(),SZ,'Z',.085f,ink,Surface.Plain),.95f),word),born,(held||empty)?hit+.05f:hit+.3f,.04f);
        }
        foreach(float z in s.Improved?new[]{hit,over}:new[]{hit}){
            float power=empty?.55f:held?.7f:1;Pop(f.Light("Shut",spine+nrm*.7f,3.4f*power,InkHot,Surface.Starburst,.95f),z-.01f,.2f);
            for(int j=0;j<10;j++){var o=(wide*MathF.Cos(j*.628f)+up*MathF.Sin(j*.628f));var puff=f.Limb("Shut spark",spine+nrm*.3f+o*.9f,spine+nrm*.35f+o*(1.35f+.15f*(j%3)),.07f,!empty&&!held&&j%2==0?AquaEdge:InkHot,Surface.Plain,.95f,Shape.Cone);Brief(puff,z,.17f*power,.3f);}
        }
        if(!empty&&!held)for(int j=0;j<7;j++){
            // What it swallowed still shines between the leaves.
            var leak=Lit(f.Limb("Shut-in light",wide*(W0-.05f)+up*(H0*(-.38f+.127f*j))+nrm*.25f,wide*(W0+.36f+.16f*(j%2))+up*(H0*(-.4f+.133f*j))+nrm*.27f,.17f,AquaEdge,Surface.Plain,kind:Shape.Cone),1f);HcGrow(On(leak,book),hit+.02f*j,.06f,1.88f,.05f);
        }
        Pop(f.Light("Charge struck",HcChest(c,m)+face*.5f,(held||empty)?1.1f:2f,InkRed,Surface.Corona,.9f),hit,.24f);
        Stagger(c,m,hit,d,(held||empty)?.03f:.12f,(held||empty)?-.02f:-.07f,.45f);
        for(int j=0;j<14;j++){var from=spine+wide*(-.6f+.1f*j)+nrm*.4f;var e=Lit(f.Ovoid("Cover ember",from,SZ,.07f,.15f,j%2==0?InkHot:InkRed,Surface.Plain),1f);Brief(e,1.62f+.012f*j,.3f,.3f).Travel=SZ*(.9f+.2f*(j%3))+wide*(.12f*(j-7));}
        return 0;
    }

    // ── Absolution · the silver ewer ─────────────────────────────────────────
    float SilverEwer(Casting c)
    {
        c.Beats(.44f,.7f,1.2f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,1.98f);var s=TribunalStudy!;int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);var home=HcFoot(c,c.Who.Id);if(x.Dot(foot-home)<0)x=-x;
        var top=crown+SZ*.5f;float tall=top.Z;float broad=1.5f;
        var seat=top+SZ*1.02f-x*1.45f-face*.1f;
        (float R,float Z)[] line=[(.34f,-.86f),(.3f,-.8f),(.12f,-.7f),(.11f,-.6f),(.3f,-.48f),(.52f,-.26f),(.6f,0),(.55f,.24f),(.38f,.48f),(.21f,.66f),(.17f,.8f),(.23f,.95f),(.36f,1.06f)];
        // It rides from her side to the ward, then bows.
        float Tilt(float t)=>1.95f*Ease(t,.5f,.74f)-1.95f*Ease(t,1.26f,1.52f);
        var jug=f.Hub("Ewer",default);HcSpan(jug,.06f,1.92f,.02f);var born=HcCrown(c,c.Who.Id)+SZ*1.1f;
        Vector3 Jug(float t){float u=Ease(t,.12f,.5f);return born.Lerp(seat,u)+SZ*(.8f*Crest(u)+.05f*MathF.Sin(t*5)+.7f*Ease(t,1.55f,1.9f));}
        var lean=x;Basis Hold(float t)=>new Basis(SZ.Cross(lean).Normalized(),Tilt(t));
        jug.Animate=(p,l)=>{float t=l+.06f,size=Ease(t,.06f,.32f)*(1-Ease(t,1.66f,1.9f));p.Node.Position=Jug(t);p.Node.Basis=Turned(p,Hold(t)).Scaled(Vector3.One*Math.Max(.01f,1.12f*size));};
        void J(Piece q)=>HcSpan(On(q,jug),.06f,1.92f,.02f);
        // Light water in a cage of silver. The body is the water itself.
        Fluid(f,jug,"Held water",default,()=>Turnery(line.Select(q=>(q.R*.9f,q.Z)).Skip(3).Take(9).Reverse().ToArray()),.06f,1.92f,(q,t)=>{q.SetShaderParameter("body",.72f);q.SetShaderParameter("grain",new Vector2(9,3));q.SetShaderParameter("speed",1.1f+2.5f*Ease(t,.5f,.8f));q.SetShaderParameter("lift",.42f*Ease(t,.7f,1.3f));});
        J(f.Light("Water heart",SZ*-.05f,1.7f,FontDeep,Surface.Corona,.6f));HcLamp(jug,c,GorgetBlue,3.6f,1.7f,.12f,1.7f);
        J(Lofted(f,jug,"Foot",Turnery([(0,-.9f),(.4f,-.9f),(.42f,-.84f),(.3f,-.77f),(.15f,-.7f),(.12f,-.62f),(.2f,-.54f),(.34f,-.47f)]),EwerSilver,Surface.Bronze));
        for(int j=0;j<9;j++){
            float a=j*MathF.Tau/9;Vector3 R(float r,float z,float turn=0)=>new(r*MathF.Cos(a+turn),r*MathF.Sin(a+turn),z);
            J(Forged(f,jug,"Silver rib",[R(.3f,-.5f),R(.56f,-.24f,.12f),R(.64f,.02f,.24f),R(.58f,.26f,.36f),R(.39f,.5f,.48f),R(.22f,.68f,.6f)],SZ,'J',.05f,j%3==0?PenGilt:EwerSilver,Surface.Bronze));
            J(Forged(f,jug,"Silver leaf",[R(.3f,-.48f,.35f),R(.55f,-.28f,.35f),R(.66f,-.02f,.35f)],R(1,0,.35f),'A',.085f,EwerSilver,Surface.Bronze));
        }
        foreach(var (r,z,g) in new[]{(1.3f,.02f,.07f),(.5f,.66f,.2f),(.43f,.8f,.2f)}){var ring=f.Add("Silver band",Shape.Torus,SZ*z,r,r,z<.1f?PenGilt:EwerSilver,Surface.Bronze,Aim(SZ));ring.Thickness=g;ring.Segments=34;J(ring);}
        for(int j=0;j<6;j++){float a=j*MathF.Tau/6;J(Lit(f.Ovoid("Lapis",new(.67f*MathF.Cos(a),.67f*MathF.Sin(a),.02f),new(MathF.Cos(a),MathF.Sin(a),0),.17f,.12f,EwerLapis,Surface.Plain),.6f));}
        J(Lofted(f,jug,"Lip",Turnery([(.19f,.74f),(.2f,.86f),(.29f,.99f),(.42f,1.08f),(.4f,1.1f),(.26f,1.02f),(.16f,.88f)],40,.0f),EwerSilver,Surface.Bronze));
        J(Forged(f,jug,"Spout",[lean*.2f+SZ*.84f,lean*.42f+SZ*1.02f,lean*.66f+SZ*1.13f],SZ,'V',.2f,EwerSilver,Surface.Bronze));
        J(Forged(f,jug,"Swan handle",[-lean*.2f+SZ*.96f,-lean*.55f+SZ*1.28f,-lean*1.0f+SZ*1.02f,-lean*1.02f+SZ*.45f,-lean*.6f+SZ*.02f],SZ.Cross(lean),'J',.085f,PenGilt,Surface.Bronze));
        // The fall: out of the lip, over in a short arc, down on the crown.
        Vector3 Lip(float t)=>Jug(t)+Hold(t)*((lean*.62f+SZ*1.12f)*1.12f);
        var stream=f.Hub("Poured water",default);HcSpan(stream,.68f,1.42f,.02f);ImmediateMesh? run=null;ShaderMaterial? wet=null;
        stream.Animate=(p,l)=>{
            float t=l+.68f;if(run==null){run=new();wet=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/living_water.gdshader")}.Worn();wet.SetShaderParameter("deep",FontDeep.Lightened(.2f));wet.SetShaderParameter("pale",FontPale);wet.SetShaderParameter("body",.78f);wet.SetShaderParameter("grain",new Vector2(4,2));wet.SetShaderParameter("speed",5f);p.Node.AddChild(new MeshInstance3D{Mesh=run,MaterialOverride=wet,ExtraCullMargin=6});}
            wet!.SetShaderParameter("clock",t);wet.SetShaderParameter("fall",t<.84f?(t-.68f)/.16f:1);wet.SetShaderParameter("lift",t>1.24f?(t-1.24f)/.16f:0);run.ClearSurfaces();run.SurfaceBegin(Mesh.PrimitiveType.Triangles);
            var from=Lip(Math.Min(t,1.3f));var to=top+SZ*.02f;const int n=22,sides=14;
            Vector3 At(float u)=>new(Mathf.Lerp(from.X,to.X,1-(1-u)*(1-u)*.5f-.5f*(1-u)),Mathf.Lerp(from.Y,to.Y,1-(1-u)*(1-u)*.5f-.5f*(1-u)),Mathf.Lerp(from.Z,to.Z,u*u*.65f+.35f*u));
            (Vector3 V,Vector3 N) Q(int j,int k){float u=j/(float)n,a=k*MathF.Tau/sides;var way=(At(Math.Min(1,u+.03f))-At(Math.Max(0,u-.03f))).Normalized();var s1=way.Cross(face).Normalized();var s2=way.Cross(s1);var o=s1*MathF.Cos(a)+s2*MathF.Sin(a);float r=(.27f-.07f*u+.3f*MathF.Pow(u,9))*(1+.16f*MathF.Sin(a*3+u*7-t*15));return(At(u)+o*r,o);}
            for(int j=0;j<n;j++)for(int k=0;k<sides;k++)foreach(var (dj,dk) in new[]{(0,0),(1,0),(1,1),(0,0),(1,1),(0,1)}){var (v,o)=Q(j+dj,k+dk);run.SurfaceSetUV(new((k+dk)/(float)sides,(j+dj)/(float)n));run.SurfaceSetNormal(o);run.SurfaceAddVertex(v);}
            run.SurfaceEnd();
        };
        // It sheets down round the ward and shuts on the turf at contact. The bell that is left is the shield.
        var bell=Enumerable.Range(0,19).Select(j=>{float u=j/18f,a=u*MathF.PI*.5f;return(R:broad*MathF.Pow(MathF.Sin(a),.72f)+(u>.9f?(u-.9f)*2.4f:0),Z:tall*MathF.Pow(MathF.Max(0,MathF.Cos(a)),.8f)+.03f);}).ToArray();
        Fluid(f,null,"Water bell",foot,()=>Turnery(bell,56,.022f,9),.8f,1.93f,(q,t)=>{q.SetShaderParameter("fall",t<hit?.03f+.97f*MathF.Pow((t-.8f)/(hit-.8f),1.25f):1);q.SetShaderParameter("grain",new Vector2(14,3));q.SetShaderParameter("speed",t<1.4f?3f:3f-1.6f*Ease(t,1.4f,1.7f));q.SetShaderParameter("body",.34f-.18f*Ease(t,1.15f,1.4f));q.SetShaderParameter("fade",1-.45f*Ease(t,1.2f,1.45f)-.5f*Ease(t,1.8f,1.92f));});
        // The hem breaks: a crown of drops and one ring.
        for(int j=0;j<22;j++){float a=j*MathF.Tau/22;var o=SX.Rotated(SZ,a);var from=foot+o*(broad+.15f)+SZ*.08f;var drop=Lit(f.Ovoid("Thrown water",from,o+SZ*1.4f,.1f+.03f*(j%3),.26f+.08f*(j%2),j%3==0?FontPale:GorgetBlue.Lightened(.2f),Surface.Plain),.7f);Arc(drop,from,foot+o*(broad+.8f+.2f*(j%3))+SZ*.04f,.55f+.2f*(j%4),10);Brief(drop,hit+.006f*(j%4),.36f+.04f*(j%3));drop.FadeOut=.04f;}
        Brief(f.Floor("Shut ring",foot+SZ*.06f,6f,FontPale,Surface.Wave,.9f),hit,.55f,.35f);HcGrow(f.Floor("Wet turf",foot+SZ*.04f,3.9f,GorgetBlue,Surface.Corona,.5f),hit-.08f,.15f,1.9f,.25f);
        Pop(f.Light("Clean",crown+face*.4f,2.6f,FontPale,Surface.Starburst,.9f),hit-.01f,.22f);Stagger(c,m,hit,x,.0f,.04f,.4f);
        // The penalty is carried down the outside, across the turf and away.
        int stains=s.Clean?0:s.Improved?2:1;var night=new Color("7a35b8");
        for(int k=0;k<stains;k++){
            int kk=k;float side=stains==1?0:k==0?-1:1;float loosens=.84f+.05f*k;var perch=HcChest(c,m)+x*(side*.36f)+face*.45f;var way=face.Rotated(SZ,.42f+side*.62f);
            Vector3 Slide(float t){float u=Math.Clamp((t-loosens)/(hit+.02f-loosens),0,1),v=Math.Clamp((t-hit-.02f)/.34f,0,1);var (r,z)=bell[(int)(u*18)];var (r2,z2)=bell[Math.Min(18,(int)(u*18)+1)];float w=u*18-(int)(u*18);var on=foot+way*(Mathf.Lerp(r,r2,w)+.14f)+SZ*(Mathf.Lerp(z,z2,w)+.05f);if(u<.12f)on=perch.Lerp(on,u/.12f);return on+way*(1.9f*v)+way.Cross(SZ)*(.45f*MathF.Sin(v*5)*v);}
            var mark=GrudgeMark(f,default,face,x,.02f,1.36f);mark.Animate=(p,l)=>{float t=l+.02f;float melt=Ease(t,hit-.02f,1.34f);p.Node.Position=t<loosens?perch+SZ*(.04f*MathF.Sin(t*6+kk)):Slide(t);p.Node.Basis=Turned(p,new Basis(face,t>loosens?(t-loosens)*7:0)).Scaled(new Vector3(1,1,1-.75f*melt)*(1-.8f*melt));};
            for(int j=0;j<6;j++){var at=Slide(1.12f+.045f*j)+SZ*.08f;var steam=f.Light("Curse steam",at,.62f+.1f*(j%3),night,Surface.Smoke,.6f);Brief(steam,1.16f+.045f*j,.42f,.3f).Travel=SZ*(.8f+.2f*(j%2));}
        }
        for(int j=0;j<8;j++){var o=face.Rotated(SZ,-1.4f+.4f*j);Brief(Lit(f.Ovoid("Clean light",foot+o*(broad*.7f)+SZ*.2f,SZ,.07f,.24f,FontPale,Surface.Plain),1.1f),1.14f+.03f*j,.5f,.2f).Travel=SZ*(1.3f+.2f*(j%3));}
        // One small shield on the bar and two turns of it.
        return 0;
    }
}
